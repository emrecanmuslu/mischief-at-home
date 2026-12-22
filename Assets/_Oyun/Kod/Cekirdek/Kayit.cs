using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ortak ilerleme kaydı (2026-12-16, mimari adımı): oyuncunun ilerlemesi (seviye, yıldız, ipucu, takvim, sandık, mağaza,
    /// albüm, sıralama, meta ev…) yalnız buradan okunur/yazılır. Arkada PlayerPrefs durur; bu sınıf yazılan/okunan her
    /// anahtarı bir dizinde tutar, böylece bütün ilerleme tek paket olarak dışa verilebilir (bulut kaydı) ve geri alınabilir.
    /// Cihaza özgü ayarlar (ses, dil, performans kademesi, yaş kapısı) buraya girmez; doğrudan PlayerPrefs'te kalır.
    /// API PlayerPrefs'in aynısıdır (GetInt/SetInt/…); Save çağrısı diske yazar ve Degisti olayını tetikler.
    /// </summary>
    public static class Kayit
    {
        const string KDizin = "kayit.dizin", KDamga = "kayit.damga";
        public const int PaketSurum = 1;

        static HashSet<string> dizin; static bool dizinKirli, kirli;

        /// İlerleme diske yazıldı (bulut kaydı bunu dinler; sık gelir, dinleyen kendisi seyreltir).
        public static event Action Degisti;

        static HashSet<string> Dizin
        {
            get
            {
                if (dizin != null) return dizin;
                dizin = new HashSet<string>();
                var s = PlayerPrefs.GetString(KDizin, "");
                if (s.Length > 0) foreach (var k in s.Split('\n')) if (k.Length > 0) dizin.Add(k);
                return dizin;
            }
        }

        static void Isaretle(string k)
        {
            if (Dizin.Add(k)) dizinKirli = true;
        }

        /// Eski kayıtta (dizinden önce yazılmış) bulunan anahtar okunurken dizine katılır.
        static void OkurkenIsaretle(string k)
        {
            if (!Dizin.Contains(k) && PlayerPrefs.HasKey(k)) { dizin.Add(k); dizinKirli = true; }
        }

        public static int GetInt(string k, int v = 0) { OkurkenIsaretle(k); return PlayerPrefs.GetInt(k, v); }
        public static string GetString(string k, string v = "") { OkurkenIsaretle(k); return PlayerPrefs.GetString(k, v); }
        public static float GetFloat(string k, float v = 0f) { OkurkenIsaretle(k); return PlayerPrefs.GetFloat(k, v); }
        public static bool HasKey(string k) { OkurkenIsaretle(k); return PlayerPrefs.HasKey(k); }

        public static void SetInt(string k, int v) { Isaretle(k); PlayerPrefs.SetInt(k, v); kirli = true; }
        public static void SetString(string k, string v) { Isaretle(k); PlayerPrefs.SetString(k, v); kirli = true; }
        public static void SetFloat(string k, float v) { Isaretle(k); PlayerPrefs.SetFloat(k, v); kirli = true; }

        public static void DeleteKey(string k)
        {
            if (Dizin.Remove(k)) dizinKirli = true;
            PlayerPrefs.DeleteKey(k); kirli = true;
        }

        /// long değerler (zaman damgaları) metin olarak saklanır.
        public static long GetLong(string k, long v = 0) => long.TryParse(GetString(k, ""), out long r) ? r : v;
        public static void SetLong(string k, long v) => SetString(k, v.ToString());

        public static void Save()
        {
            if (dizinKirli) { PlayerPrefs.SetString(KDizin, string.Join("\n", Dizin)); dizinKirli = false; }
            if (kirli) PlayerPrefs.SetString(KDamga, DateTime.UtcNow.Ticks.ToString());
            PlayerPrefs.Save();
            bool d = kirli; kirli = false;
            if (d) Degisti?.Invoke();
        }

        /// Son ilerleme değişikliğinin zamanı (UTC tick); bulutla karşılaştırmada kullanılır.
        public static long Damga => long.TryParse(PlayerPrefs.GetString(KDamga, "0"), out long t) ? t : 0;

        // ---------------- paket (bulut kaydı) ----------------
        /// O3 (kod incelemesi 2026-12-22): mağaza işlem sayaçları cihaza (mağazanın anonim kullanıcısına) özgüdür; pakete girmez,
        /// başka cihazın paketi uygulanınca da silinmez/değişmez (yoksa tüketilmiş alım yeniden verilir ya da yarım alım verilmez).
        static bool CihazYerel(string k) => k == "magaza.taban" || k.StartsWith("magaza.verilen.", StringComparison.Ordinal)
                                             || k.StartsWith(KBulutDisi, StringComparison.Ordinal);

        // ---------------- O3: buluta henüz gitmemiş satın alımlar ----------------
        /// O3 (bağımsız inceleme 2026-12-22): bulut paketi uygulanınca (başka cihazın daha ileri ilerlemesi) bakiye anahtarları paketin
        /// değerine döner; paket okunmadan ÖNCE bu cihazda satın alınan yıldız/ipucu (magaza.verilen.* cihazda "verildi" kaldığı için
        /// mağaza bir daha vermez) kaybolurdu. Çözüm: satın alımla gelen miktar cihaza özgü bir defterde ("bulutdisi.&lt;anahtar&gt;",
        /// pakete girmez) tutulur; paket uygulanınca bakiyeye yeniden eklenir, bu cihazın paketi buluta başarıyla yazılınca defterden
        /// düşülür. Bakiye anahtarları (ev.ekyildiz, kayit.ipucu) aynı kaldı: eski kayıtlar olduğu gibi okunur, defter 0'dan başlar.
        /// Tek seferlik satın alma bayrakları (reklamsız, başlangıç paketi) birleştirilir: iki taraftan biri 1 ise 1 (iadeyi mağaza
        /// bilgisi zaten geri alır, Magaza.Isle).
        public const string EkYildizAnahtar = "ev.ekyildiz", IpucuAnahtar = "kayit.ipucu";
        const string KBulutDisi = "bulutdisi.";
        static readonly string[] BakiyeAnahtarlar = { EkYildizAnahtar, IpucuAnahtar };
        static readonly string[] BayrakAnahtarlar = { "magaza.reklamsiz", "magaza.baslangic" };

        /// Satın alımla bakiyeye eklenen miktar (yıldız: ev.ekyildiz, ipucu: kayit.ipucu) buluta gidene dek defterde tutulur.
        public static void BulutDisiEkle(string anahtar, int n)
        {
            if (n <= 0 || Array.IndexOf(BakiyeAnahtarlar, anahtar) < 0) return;
            PlayerPrefs.SetInt(KBulutDisi + anahtar, PlayerPrefs.GetInt(KBulutDisi + anahtar, 0) + n);
            PlayerPrefs.Save();
        }

        /// Gönderilecek paketin anındaki defter (gönderim başarılı olunca BulutDisiDus ile düşülür; arada yeni alım olursa o kalır).
        public static int[] BulutDisiAnlik()
        {
            var r = new int[BakiyeAnahtarlar.Length];
            for (int i = 0; i < r.Length; i++) r[i] = PlayerPrefs.GetInt(KBulutDisi + BakiyeAnahtarlar[i], 0);
            return r;
        }

        public static void BulutDisiDus(int[] anlik)
        {
            if (anlik == null) return;
            bool degisti = false;
            for (int i = 0; i < anlik.Length && i < BakiyeAnahtarlar.Length; i++)
            {
                if (anlik[i] <= 0) continue;
                string k = KBulutDisi + BakiyeAnahtarlar[i];
                int kalan = Mathf.Max(0, PlayerPrefs.GetInt(k, 0) - anlik[i]);
                if (kalan > 0) PlayerPrefs.SetInt(k, kalan); else PlayerPrefs.DeleteKey(k);
                degisti = true;
            }
            if (degisti) PlayerPrefs.Save();
        }

        [Serializable] class Paket { public int surum; public long damga; public List<Oge> ogeler = new(); }
        [Serializable] class Oge { public string k; public int t; public string v; } // t: 0 int, 1 string, 2 float

        /// Bütün ilerlemeyi tek JSON paketine çevirir.
        public static string Disari()
        {
            var p = new Paket { surum = PaketSurum, damga = Damga };
            foreach (var k in Dizin)
            {
                if (!PlayerPrefs.HasKey(k) || CihazYerel(k)) continue;
                // PlayerPrefs türü sormaya izin vermez: önce int, sonra float, sonra metin olarak denenir
                const int Yok = int.MinValue + 7;
                int i = PlayerPrefs.GetInt(k, Yok);
                if (i != Yok) { p.ogeler.Add(new Oge { k = k, t = 0, v = i.ToString() }); continue; }
                float f = PlayerPrefs.GetFloat(k, float.NaN);
                if (!float.IsNaN(f)) { p.ogeler.Add(new Oge { k = k, t = 2, v = f.ToString("R", System.Globalization.CultureInfo.InvariantCulture) }); continue; }
                p.ogeler.Add(new Oge { k = k, t = 1, v = PlayerPrefs.GetString(k, "") });
            }
            return JsonUtility.ToJson(p);
        }

        /// Paketi yerel kaydın yerine koyar (bulut kaydı seçildiğinde). Pakette olmayan ilerleme anahtarları silinir.
        /// O3: buluta gitmemiş satın alımlar bakiyeye yeniden eklenir, satın alma bayrakları birleştirilir (yukarıda).
        public static bool Iceri(string json)
        {
            Paket p;
            try { p = JsonUtility.FromJson<Paket>(json); } catch { return false; }
            if (p == null || p.ogeler == null || p.surum > PaketSurum) return false;
            var yeni = new HashSet<string>();
            foreach (var o in p.ogeler) if (!string.IsNullOrEmpty(o.k)) yeni.Add(o.k);
            // yerel değerler paket yazılmadan önce okunur (bakiye anahtarı pakette yoksa yerel değer korunur; bayrakta en büyüğü)
            var yerelBakiye = new int?[BakiyeAnahtarlar.Length];
            for (int i = 0; i < BakiyeAnahtarlar.Length; i++) if (PlayerPrefs.HasKey(BakiyeAnahtarlar[i])) yerelBakiye[i] = PlayerPrefs.GetInt(BakiyeAnahtarlar[i], 0);
            var yerelBayrak = new int[BayrakAnahtarlar.Length];
            for (int i = 0; i < BayrakAnahtarlar.Length; i++) yerelBayrak[i] = PlayerPrefs.GetInt(BayrakAnahtarlar[i], 0);
            var yerel = new List<string>();
            foreach (var k in new List<string>(Dizin))
            {
                if (CihazYerel(k)) { yerel.Add(k); continue; }
                if (!yeni.Contains(k)) PlayerPrefs.DeleteKey(k);
            }
            dizin = new HashSet<string>(yerel);
            foreach (var o in p.ogeler)
            {
                if (string.IsNullOrEmpty(o.k) || CihazYerel(o.k)) continue;
                dizin.Add(o.k);
                if (o.t == 0 && int.TryParse(o.v, out int i)) PlayerPrefs.SetInt(o.k, i);
                else if (o.t == 2 && float.TryParse(o.v, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float f)) PlayerPrefs.SetFloat(o.k, f);
                else PlayerPrefs.SetString(o.k, o.v ?? "");
            }
            for (int i = 0; i < BakiyeAnahtarlar.Length; i++)
            {
                string k = BakiyeAnahtarlar[i];
                int disi = PlayerPrefs.GetInt(KBulutDisi + k, 0);
                if (disi <= 0) continue;
                if (yeni.Contains(k)) PlayerPrefs.SetInt(k, PlayerPrefs.GetInt(k, 0) + disi); // paketin bakiyesi + bu cihazın alımı
                else if (yerelBakiye[i].HasValue) PlayerPrefs.SetInt(k, yerelBakiye[i].Value); // pakette yok: yerel (alımı içeren) kalır
                else continue;
                dizin.Add(k);
            }
            for (int i = 0; i < BayrakAnahtarlar.Length; i++)
            {
                if (yerelBayrak[i] <= 0) continue;
                string k = BayrakAnahtarlar[i];
                if (PlayerPrefs.GetInt(k, 0) < yerelBayrak[i]) { PlayerPrefs.SetInt(k, yerelBayrak[i]); dizin.Add(k); }
            }
            dizinKirli = true;
            PlayerPrefs.SetString(KDamga, p.damga.ToString());
            PlayerPrefs.SetString(KDizin, string.Join("\n", dizin)); dizinKirli = false;
            PlayerPrefs.Save();
            return true;
        }

        /// Paketteki ilerleme puanı (bulut karşılaştırması): yıldız toplamı × 1000 + açık seviye.
        public static int Ilerleme(string json)
        {
            Paket p;
            try { p = JsonUtility.FromJson<Paket>(json); } catch { return -1; }
            if (p == null || p.ogeler == null) return -1;
            int yildiz = 0, acik = 0;
            foreach (var o in p.ogeler)
            {
                if (o.t != 0 || !int.TryParse(o.v, out int v)) continue;
                if (o.k.StartsWith("kayit.yildiz.")) yildiz += Mathf.Clamp(v, 0, 3);
                else if (o.k == "kayit.acik") acik = v;
            }
            return yildiz * 1000 + acik;
        }

        /// Geliştirici dökümü: dizindeki anahtarlar (ekranda gösterilmez).
        public static string Dokum()
        {
            var sb = new StringBuilder();
            foreach (var k in Dizin) sb.Append(k).Append('\n');
            return sb.ToString();
        }
    }
}
