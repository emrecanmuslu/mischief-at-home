using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Işık yansıması ve dev gölge tiyatrosu (Dünya 3, M3-4, 2026-12-19). Gerçek zamanlı gölge/ışın izleme yok: hazır görseller.
    /// Ayna: dokundukça ayna 4 açıda (-45, -15, +15, +45) tık diye döner; yansıyan ışık lekesi yerde o açının noktasına kayar.
    /// Doğru açıda leke güvenli alana düşer, kedi ışığa sıçrar ("yansidi"); tuzak açıda göz kamaşır ("yanlisAci").
    /// D3-25 (kullanıcı kararı 2026-12-22): dokunuşlar ayna bir açıda DURUNCA değerlendirilir. Döndürme sırasında tuzak açısı doğru
    /// açıdan önce gelir (bölüm verisi: "dogru=2;tuzak=1", gerekirse "bas=" başlangıç açısı); tuzakta leke kızarıp titrer (uyarı),
    /// ayna orada <see cref="TuzakBekle"/> sn kalırsa göz kamaşır. Karar: oyuncu lekenin nereye düştüğüne bakıp tuzakta durmaz.
    /// Gölge: lambanın önündeki yuvaya oyuncak konunca karşı duvardaki görselde o oyuncağın dev, yumuşak kenarlı gölgesi açılır,
    /// hafifçe sallanır ("golgeAcik"); dikenli eşya ürkütücü gölge verir ("kotuGolge"). Update yok.
    /// </summary>
    public class IsikYansima : Etkilesimli, IDokunulur, ITestCozum, IBaslangicDurumu
    {
        public enum Kip { Ayna, Golge }
        public Kip kip;
        [Header("Ayna")]
        [Tooltip("Dönen ayna parçası")] public Transform ayna;
        [Tooltip("Yerdeki/duvardaki ışık lekesi")] public Transform leke;
        [Tooltip("Her açıda lekenin dünya noktası (4 tane; ayna nesnesine göre yerel)")] public Vector3[] lekeYerleri = new Vector3[4];
        public int dogruAci = 2, tuzakAci = -1, basAci;
        /// Tuzak açısında bu kadar durursa göz kamaşır (sn); daha önce dokunulursa geçilir.
        const float TuzakBekle = 0.9f;
        [Header("Gölge")]
        public string lambaOnu = "lambaOnu";
        [Tooltip("İyi gölge veren eşya kimlikleri ve görsel adları (Resources/Golgeler/Golge_<ad>)")] public string[] iyiler = { "tavsan", "balina", "dinozor" };
        public string[] kotuler = { "kaktus", "tirmik" };
        [Tooltip("Karşı duvardaki gölge görseli (Quad)")] public Renderer golgePerde;
        [Tooltip("Doğru yansımada hedefin arkasındaki duvarda/çitte açılan gökkuşağı (Quad; bölüm verisi \"gokkusagi=1\")")] public Renderer gokkusagi;
        /// Bölüm verisi "hedef=kimlik": doğru açının lekesi o eşyanın üstüne düşer (D3-10, A3b); öbür açılar aynı yönde sıralanır.
        string hedefKimlik; bool gokkusagiAcik;
        static readonly float[] Acilar = { -45f, -15f, 15f, 45f };
        int aci, dokunus; bool bitti, perdeOturdu; MaterialPropertyBlock mpb; Vector3 perdeOlcek;
        // lekenin temel ölçeği ve ölçek tweeni (B8, 2026-12-22): hızlı çift dokunuşta punch sürerken yoyo bozuk tabandan kuruluyordu
        Vector3 lekeTaban; bool lekeTabanVar; Tween lekeOlcek;

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Dinle; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Dinle; }

        void Start()
        {
            LekeOlcekSifirla();
            if (kip == Kip.Ayna) { HedefeYonelt(); Ayarla(Mathf.Clamp(basAci, 0, 3), true); }
            if (gokkusagi != null) gokkusagi.gameObject.SetActive(false);
            if (golgePerde != null) { perdeOlcek = golgePerde.transform.localScale; golgePerde.transform.localScale = Vector3.zero; golgePerde.gameObject.SetActive(false); }
        }

        /// Hedef verildiyse leke noktaları hedefe göre yeniden kurulur: doğru açı hedefin yüzeyine, öbürleri aynayla aynı açı
        /// farkıyla o yöne (en çok bugünkü uzaklıkta). Bölüm başında bir kez; ışın yalnız hedefin yüzeyini bulmak için.
        void HedefeYonelt()
        {
            if (string.IsNullOrEmpty(hedefKimlik) || lekeYerleri == null || lekeYerleri.Length < 4) return;
            var h = Etkilesimli.Bul(hedefKimlik);
            if (h == null) { Debug.LogWarning($"[IsikYansima] hedef '{hedefKimlik}' bulunamadı"); return; }
            var hp = h.transform.position;
            float yuzey = hp.y;
            var isin = Physics.RaycastAll(hp + Vector3.up * 1.5f, Vector3.down, 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            foreach (var x in isin) if (x.collider.transform.IsChildOf(h.transform) && x.point.y > yuzey) yuzey = x.point.y;
            var hy = transform.InverseTransformPoint(new Vector3(hp.x, yuzey + 0.006f, hp.z));
            float r = new Vector2(hy.x, hy.z).magnitude, th = Mathf.Atan2(hy.x, -hy.z);
            int d = Mathf.Clamp(dogruAci, 0, 3);
            for (int i = 0; i < 4; i++)
            {
                if (i == d) { lekeYerleri[i] = hy; continue; }
                var eski = lekeYerleri[i]; float u = Mathf.Min(r, new Vector2(eski.x, eski.z).magnitude);
                float a = th + (Acilar[i] - Acilar[d]) * Mathf.Deg2Rad;
                lekeYerleri[i] = new Vector3(Mathf.Sin(a) * u, eski.y, -Mathf.Cos(a) * u);
            }
        }

        /// Görseli verilen noktadan verilen yönde ilk duvara/çite oturtur (D3-5, A3b): kendi parçaları, serbest eşyalar ve
        /// tetikler sayılmaz. Bulamazsa yerinde kalır. Yalnız gölge/gökkuşağı açılırken bir kez çağrılır.
        bool DuvaraOturt(Transform t, Vector3 bas, Vector3 yon, float enCok)
        {
            yon.y = 0f; if (yon.sqrMagnitude < 1e-6f) return false; yon.Normalize();
            var isin = Physics.RaycastAll(bas, yon, enCok, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float en = float.MaxValue; RaycastHit sec = default;
            foreach (var x in isin)
            {
                if (x.collider.transform.IsChildOf(transform) || x.collider.attachedRigidbody != null) continue;
                if (x.distance < en) { en = x.distance; sec = x; }
            }
            if (en == float.MaxValue) return false;
            var n = sec.normal; n.y = 0f; if (n.sqrMagnitude < 1e-6f) n = -yon; n.Normalize();
            t.position = sec.point + n * 0.03f;
            t.rotation = Quaternion.LookRotation(n);
            return true;
        }

        /// Lekenin ölçek tweeni durur, ölçek tabana döner (yer tweenine dokunulmaz); taban ilk çağrıda saklanır.
        void LekeOlcekSifirla()
        {
            if (leke == null) return;
            if (!lekeTabanVar) { lekeTaban = leke.localScale; lekeTabanVar = true; }
            lekeOlcek.Stop();
            leke.localScale = lekeTaban;
        }

        Vector3 LekeYeri(int i) => transform.TransformPoint(lekeYerleri != null && i < lekeYerleri.Length ? lekeYerleri[i] : Vector3.forward);

        static readonly RaycastHit[] yuzeyTampon = new RaycastHit[8];
        /// Leke altındaki yüzeyin hemen üstünde durur (2026-12-27: halının altında kalıp görünmüyordu). Kendi parçaları ve serbest eşyalar sayılmaz.
        Vector3 Yuzeye(Vector3 p)
        {
            int n = Physics.RaycastNonAlloc(new Vector3(p.x, p.y + 0.4f, p.z), Vector3.down, yuzeyTampon, 0.6f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            float y = p.y;
            for (int i = 0; i < n; i++)
            {
                var c = yuzeyTampon[i].collider;
                if (c.transform.IsChildOf(transform) || c.attachedRigidbody != null || yuzeyTampon[i].point.y > p.y + 0.12f) continue;
                y = Mathf.Max(y, yuzeyTampon[i].point.y + 0.006f);
            }
            return new Vector3(p.x, y, p.z);
        }

        void Ayarla(int i, bool hemen)
        {
            aci = i;
            if (ayna != null) { var e = new Vector3(0, Acilar[i], 0); if (hemen) ayna.localEulerAngles = e; else Tween.LocalEulerAngles(ayna, ayna.localEulerAngles, e, 0.18f, Ease.OutBack); }
            if (leke != null) { var lp = Yuzeye(LekeYeri(i)); if (hemen) leke.position = lp; else Tween.Position(leke, lp, 0.25f, Ease.OutQuad); }
        }

        public void Dokun()
        {
            if (kip != Kip.Ayna || bitti) { Tween.PunchScale(transform, Vector3.one * 0.05f, 0.25f, 6); return; }
            // 2026-12-27 (kullanıcı kuralı: fiziksel iş mini oyunla): ayna keçe pencerede yana sürüklenerek ayarlanır; dünyadaki ayna ve
            // ışık lekesi parmakla canlı kayar, tuzak açısına yaklaşınca leke büyüyüp uyarır. Bırakınca en yakın çentikte değerlendirilir.
            if (KecePopUp.Acik) return;
            ++dokunus; // bekleyen tuzak/doğru değerlendirmesi düşer (eski "yeniden dokun" kuralı)
            LekeOlcekSifirla();
            var ayar = new PopUpAyar { aynaBas = aci, aynaOnizle = Onizle, kucukUstte = LekeAltta() };
            KecePopUp.Ac(PopUpModu.Ayna, ayar, s =>
            {
                if (this == null) return;
                if (s > 0 && int.TryParse(ayar.ek, out var i)) Sec(Mathf.Clamp(i, 0, 3));
                else { LekeOlcekSifirla(); Ayarla(aci, true); } // vazgeçti: ayna eski açısına
            });
        }

        /// Işık lekesinin yolu ekranın alt yarısında mı (küçük pencere onu örtmesin diye üste geçer)?
        bool LekeAltta()
        {
            var kam = Camera.main; if (kam == null || lekeYerleri == null) return false;
            float y = 0f; int n = 0;
            for (int i = 0; i < lekeYerleri.Length && i < 4; i++) { var v = kam.WorldToViewportPoint(LekeYeri(i)); if (v.z > 0f) { y += v.y; n++; } }
            return n > 0 && y / n < 0.45f;
        }

        /// Sürüklerken (pencere açık, zaman durmuş): ayna ve leke 0..3 arası sürekli konumda; tuzağa yakınsa leke büyür (uyarı).
        void Onizle(float u)
        {
            if (this == null) return;
            u = Mathf.Clamp(u, 0f, 3f); int i = Mathf.Min(Mathf.FloorToInt(u), 2); float f = u - i;
            if (ayna != null) ayna.localEulerAngles = new Vector3(0, Mathf.Lerp(Acilar[i], Acilar[i + 1], f), 0);
            if (leke != null)
            {
                leke.position = Yuzeye(Vector3.Lerp(LekeYeri(i), LekeYeri(i + 1), f));
                if (lekeTabanVar) leke.localScale = tuzakAci >= 0 && Mathf.Abs(u - tuzakAci) < 0.4f ? lekeTaban * 1.35f : lekeTaban;
            }
        }

        /// Pencerede seçilen açı: eski dokunuşla aynı değerlendirme (ayna durunca; doğru → yansıdı, tuzakta kalırsa göz kamaşır).
        void Sec(int yeni)
        {
            LekeOlcekSifirla(); // önceki uyarının titremesi yarıda kalsa da leke kendi boyunda
            Ayarla(yeni, true);
            int no = ++dokunus;
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.7f, 1.2f, 8f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            // değerlendirme ayna durunca: araya dokunuş girerse eski açının sonucu düşer
            if (aci == dogruAci) Tween.Delay(this, 0.3f, k => { if (k.dokunus == no && !k.bitti) k.Yansidi(); });
            else if (aci == tuzakAci)
            {
                // uyarı: leke parlar ve titrer (göz hizasına gidiyor); oyuncu yine dokunursa geçer
                if (leke != null) lekeOlcek = Tween.PunchScale(leke, lekeTaban * 0.35f, TuzakBekle * 0.8f, 14);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.5f, 1.6f, 8f);
                Tween.Delay(this, TuzakBekle, k => { if (k.dokunus == no && !k.bitti) k.Kamasti(); });
            }
        }

        void Kamasti()
        {
            LekeOlcekSifirla();
            if (leke != null) lekeOlcek = Tween.PunchScale(leke, lekeTaban * 0.6f, 0.4f, 10);
            Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.7f, 1.2f, 10f); Titresim.Cal(Titresim.Tur.Uyari);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "yanlisAci");
        }

        void Yansidi()
        {
            bitti = true;
            var p = LekeYeri(dogruAci);
            Parcacik.Tutam(p + Vector3.up * 0.05f, new Color(1f, 0.92f, 0.55f), 6, 0.3f, 0.15f, 0.04f, 0.8f);
            LekeOlcekSifirla();
            if (leke != null) lekeOlcek = Tween.Scale(leke, lekeTaban * 0.85f, lekeTaban * 1.15f, 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo);
            Ses.Cal3B(Ses.Tur.Isilti, p, 0.8f, 1f, 12f); Titresim.Cal(Titresim.Tur.Orta);
            var kedi = FindFirstObjectByType<Hayvan>();
            if (kedi != null && leke != null) kedi.Kovala(leke);
            if (gokkusagiAcik) Gokkusagi(p);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "yansidi");
        }

        /// Gökkuşağı (D3-10, A3b): ışığın düştüğü noktanın arkasındaki duvarda/çitte (kameranın baktığı yönde) yavaşça belirir.
        void Gokkusagi(Vector3 p)
        {
            if (gokkusagi == null) return;
            var t = gokkusagi.transform; var olcek = t.localScale;
            var kam = Camera.main != null ? Camera.main.transform.forward : Vector3.forward;
            if (!DuvaraOturt(t, new Vector3(p.x, p.y + 0.7f, p.z), kam, 3f))
            { var y = kam; y.y = 0f; t.position = p + y.normalized * 0.6f + Vector3.up * 0.7f; t.rotation = Quaternion.LookRotation(-y.normalized); }
            else t.position = new Vector3(t.position.x, p.y + 0.55f, t.position.z);
            t.gameObject.SetActive(true);
            Tween.Scale(t, new Vector3(olcek.x * 0.2f, 0f, olcek.z), olcek, 0.9f, Ease.OutBack);
            Parcacik.Tutam(t.position, new Color(0.95f, 0.88f, 0.70f), 8, 0.5f, 0.2f, 0.05f, 1f);
        }

        void Dinle(Olay o)
        {
            if (kip != Kip.Golge || o.tur != OlayTuru.Konuldu || o.yer != lambaOnu) return;
            bool iyi = System.Array.IndexOf(iyiler, o.esya) >= 0, kotu = System.Array.IndexOf(kotuler, o.esya) >= 0;
            if (!iyi && !kotu) return;
            Golge(o.esya, iyi);
        }

        void Golge(string ad, bool iyi)
        {
            if (golgePerde == null) { if (iyi) bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, iyi ? "golgeAcik" : "kotuGolge"); return; } // perdesiz kurulumda da adım ilerler
            var tex = Resources.Load<Texture2D>("Golgeler/Golge_" + char.ToUpperInvariant(ad[0]) + ad.Substring(1));
            mpb ??= new MaterialPropertyBlock();
            golgePerde.GetPropertyBlock(mpb);
            if (tex != null) mpb.SetTexture("_BaseMap", tex);
            golgePerde.SetPropertyBlock(mpb);
            var t = golgePerde.transform;
            Tween.StopAll(t);
            if (!perdeOturdu)
            {
                // perde lambanın baktığı yöndeki ilk duvara oturur (D3-5: S120'de duvarın arkasında kalıyordu; 106, 115)
                perdeOturdu = true;
                var bas = transform.position + Vector3.up * (t.position.y - transform.position.y);
                var yon = t.position - transform.position;
                DuvaraOturt(t, bas, yon, 4f);
            }
            t.gameObject.SetActive(true);
            Tween.Scale(t, Vector3.zero, perdeOlcek, 0.6f, Ease.OutBack);
            // sonsuz salınım dizide olamaz (PrimeTween hatası): açılış bitince ayrı tween olarak başlar
            Tween.LocalEulerAngles(t, t.localEulerAngles + new Vector3(0, 0, -3f), t.localEulerAngles + new Vector3(0, 0, 3f), 1.4f, Ease.InOutSine, -1, CycleMode.Yoyo, startDelay: 0.6f);
            if (iyi) { bitti = true; Ses.Cal3B(Ses.Tur.Isilti, t.position, 0.8f, 1f, 12f); Titresim.Cal(Titresim.Tur.Orta); }
            else { Ses.Cal3B(Ses.Tur.Sasir, t.position, 0.8f, 0.8f, 12f); Titresim.Cal(Titresim.Tur.Uyari); }
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, iyi ? "golgeAcik" : "kotuGolge");
        }

        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum)) return;
            foreach (var parca in durum.Split(';'))
            {
                var kv = parca.Split('='); if (kv.Length != 2) continue;
                if (kv[0] == "dogru" && int.TryParse(kv[1], out var d)) dogruAci = Mathf.Clamp(d, 0, 3);
                if (kv[0] == "tuzak" && int.TryParse(kv[1], out var z)) tuzakAci = z;
                if (kv[0] == "bas" && int.TryParse(kv[1], out var b)) basAci = Mathf.Clamp(b, 0, 3);
                if (kv[0] == "kip") kip = kv[1] == "golge" ? Kip.Golge : Kip.Ayna;
                if (kv[0] == "hedef") hedefKimlik = kv[1];
                if (kv[0] == "gokkusagi") gokkusagiAcik = kv[1] == "1";
            }
        }

        public void TestCoz()
        {
            if (kip == Kip.Ayna) { Ayarla(dogruAci, true); Yansidi(); }
            else if (iyiler.Length > 0) Golge(iyiler[0], true);
        }
    }
}
