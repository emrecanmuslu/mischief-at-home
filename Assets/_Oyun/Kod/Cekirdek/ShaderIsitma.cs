using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// <summary>
    /// Gölgelendirici ısıtma (performans paketi 2, 2026-12-21; paket kopyaları A3 9, 2026-12-22).
    /// 1) Oyunun kullandığı gölgelendirici çeşitlemeleri (Resources/Performans/ShaderIsitma.shadervariants; editörde
    ///    Yaramaz/Performans menüsüyle 120 seviye oynatılarak kaydedilir) yükleme örtüsü açıkken her karede birkaç tane derlenir.
    /// 2) Bölüm paketleri (Addressables) gölgelendiricilerin KENDİ kopyalarını taşır: Resources listesi oyuncu derlemesindeki
    ///    kopyayı ısıtır, paketteki kopyayı değil (eski cihaz analizi 2026-12-22). Paket yüklenince prefabları/malzemeleri
    ///    PaketEkle ile sıraya girer; örtü altında her birinin gölgelendirici kopyası bulunur ve aynı ada kayıtlı çeşitlemeler
    ///    (Resources/Performans/ShaderIsitmaListe.txt, aynı menü üretir) o kopya üstünde ısıtılır. Bir kopya (aynı nesne) bir kez ısıtılır.
    /// Örtü erken kalkarsa kalan bir sonraki yüklemede sürer. Liste yoksa hiçbir şey yapmaz. Update yok.
    /// D4 (2026-12-22): bir karede en çok 'adet' çeşitleme ve süre bütçesi kadar ısıtılır (Düşük kademe 2 çeşitleme / 8 ms, öbürleri
    /// 12 / 16 ms); paket listesi bir gölgelendiricinin bütün çeşitlemelerini taşısa da tek karede derlenmez (zayıf GLES cihazda
    /// yüzlerce ms'lik tek kare olmasın). Isıtma örtü tam kapandıktan sonra başlar (YuklemeEkrani.Isit).
    /// Not: Vulkan/Metal'de çeşitleme ısıtma tam boru hattı (PSO) kurmaz; o iş GraphicsStateCollection kaydı ister (cihazda, ayrı iş).
    /// </summary>
    public static class ShaderIsitma
    {
        public const string Yol = "Performans/ShaderIsitma";
        /// Çeşitleme metin listesi: her satır "gölgelendirici adı \t PassType sayısı \t anahtar sözcükler (boşlukla)".
        public const string ListeYol = "Performans/ShaderIsitmaListe";
        static ShaderVariantCollection liste; static bool yuklendi, anaBitti;

        struct Cesit { public PassType tur; public string[] kelimeler; }
        static Dictionary<string, List<Cesit>> cesitler;
        static readonly Queue<Object> kokler = new();          // ısıtılacak paket prefabı / malzemesi (örtü altında taranır)
        static readonly Queue<Shader> bekleyen = new();        // taranmış, ısıtılmayı bekleyen paket gölgelendiricileri
        static readonly HashSet<Shader> gorulen = new();       // sıraya girmiş/ısıtılmış kopyalar (aynı nesne bir kez)
        static readonly List<Renderer> rGecici = new();
        static readonly List<Material> mGecici = new();
        static ShaderVariantCollection paketListe; static Shader paketShader;

        /// Isıtılacak bir şey kalmadı mı (Resources listesi bitti, paket sırası boş).
        public static bool Bitti => anaBitti && paketListe == null && bekleyen.Count == 0 && kokler.Count == 0;

        /// Yüklenen paket varlığını (prefab ya da malzeme) ısıtma sırasına koyar; tarama ve ısıtma örtü altında Adim'da yapılır.
        public static void PaketEkle(Object varlik)
        {
            if (varlik == null) return;
            if (!(varlik is GameObject) && !(varlik is Material)) return;
            kokler.Enqueue(varlik);
        }

        /// Bir kare kadar ısıtır (yükleme örtüsü altında çağrılır). adet &lt;= 0: kademeye göre (Düşük 2, öbürleri 12); süre bütçesi
        /// dolunca kalan çeşitlemeler sonraki kareye kalır (her çeşitleme ayrı WarmUpProgressively(1) çağrısı; bellek ayırmaz).
        public static void Adim(int adet = 0)
        {
            if (adet <= 0) adet = Performans.Dusuk ? 2 : 12;
            if (!anaBitti)
            {
                if (!yuklendi)
                {
                    yuklendi = true;
                    liste = Resources.Load<ShaderVariantCollection>(Yol);
                    if (liste == null) anaBitti = true;
                }
                if (liste != null && Isit(liste, adet)) { anaBitti = true; liste = null; }
                return;
            }
            // paket kopyaları: önce süren liste, yoksa sıradaki gölgelendirici, o da yoksa sıradaki varlığın taranması (karede bir iş)
            if (paketListe != null)
            {
                if (paketShader == null) { Object.Destroy(paketListe); paketListe = null; return; } // paket bu arada bırakıldı
                if (Isit(paketListe, adet)) { Object.Destroy(paketListe); paketListe = null; paketShader = null; }
                return;
            }
            while (bekleyen.Count > 0 && paketListe == null) paketListe = PaketListesi(bekleyen.Dequeue());
            if (paketListe != null || kokler.Count == 0) return;
            Tara(kokler.Dequeue());
        }

        /// Listeden en çok adet çeşitleme ısıtır; süre bütçesi (Düşük 8 ms, öbürleri 16 ms) dolunca durur. Liste bittiyse true.
        static bool Isit(ShaderVariantCollection l, int adet)
        {
            long bas = System.Diagnostics.Stopwatch.GetTimestamp();
            long butce = System.Diagnostics.Stopwatch.Frequency / (Performans.Dusuk ? 125 : 62); // 8 ms / 16 ms
            for (int i = 0; i < adet; i++)
            {
                if (l.WarmUpProgressively(1)) return true;
                if (System.Diagnostics.Stopwatch.GetTimestamp() - bas >= butce) break;
            }
            return false;
        }

        /// Varlığın malzemelerindeki gölgelendirici kopyalarını sıraya koyar (yeni görülenleri).
        static void Tara(Object varlik)
        {
            if (varlik == null) return; // paket bırakıldı
            gorulen.RemoveWhere(yokOldu); // bırakılmış paketlerin kopyaları birikmesin
            if (varlik is Material m) { Ekle(m); return; }
            if (!(varlik is GameObject go)) return;
            go.GetComponentsInChildren(true, rGecici);
            foreach (var r in rGecici)
            {
                if (r == null) continue;
                r.GetSharedMaterials(mGecici);
                foreach (var mm in mGecici) Ekle(mm);
            }
            rGecici.Clear(); mGecici.Clear();
        }

        static readonly System.Predicate<Shader> yokOldu = s => s == null;

        static void Ekle(Material m)
        {
            if (m == null) return;
            var sh = m.shader;
            if (sh == null || !gorulen.Add(sh)) return;
            bekleyen.Enqueue(sh);
        }

        /// Paketteki gölgelendirici kopyası için, aynı adla kayıtlı çeşitlemelerden geçici bir ısıtma listesi kurar (yoksa null).
        static ShaderVariantCollection PaketListesi(Shader sh)
        {
            if (sh == null) return null;
            CesitleriYukle();
            if (!cesitler.TryGetValue(sh.name, out var l) || l.Count == 0) return null;
            var svc = new ShaderVariantCollection();
            foreach (var c in l)
            {
                try { svc.Add(new ShaderVariantCollection.ShaderVariant(sh, c.tur, c.kelimeler)); }
                catch (System.Exception) { } // bu kopyada olmayan çeşitleme: atlanır
            }
            if (svc.variantCount == 0) { Object.Destroy(svc); return null; }
            paketShader = sh;
            return svc;
        }

        static void CesitleriYukle()
        {
            if (cesitler != null) return;
            cesitler = new Dictionary<string, List<Cesit>>();
            var t = Resources.Load<TextAsset>(ListeYol);
            if (t == null) return;
            var satirlar = t.text.Split('\n');
            foreach (var ham in satirlar)
            {
                var s = ham.TrimEnd('\r');
                if (s.Length == 0 || s[0] == '#') continue;
                var p = s.Split('\t');
                if (p.Length < 2 || p[0].Length == 0 || !int.TryParse(p[1], out int tur)) continue;
                var kelimeler = p.Length > 2 && p[2].Length > 0 ? p[2].Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries) : new string[0];
                if (!cesitler.TryGetValue(p[0], out var l)) cesitler[p[0]] = l = new List<Cesit>();
                l.Add(new Cesit { tur = (PassType)tur, kelimeler = kelimeler });
            }
            Resources.UnloadAsset(t);
        }
    }
}
