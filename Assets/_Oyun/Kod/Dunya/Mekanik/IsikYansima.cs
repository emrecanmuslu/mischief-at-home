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
        static readonly float[] Acilar = { -45f, -15f, 15f, 45f };
        int aci, dokunus; bool bitti; MaterialPropertyBlock mpb; Vector3 perdeOlcek;

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Dinle; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Dinle; }

        void Start()
        {
            if (kip == Kip.Ayna) Ayarla(Mathf.Clamp(basAci, 0, 3), true);
            if (golgePerde != null) { perdeOlcek = golgePerde.transform.localScale; golgePerde.transform.localScale = Vector3.zero; golgePerde.gameObject.SetActive(false); }
        }

        Vector3 LekeYeri(int i) => transform.TransformPoint(lekeYerleri != null && i < lekeYerleri.Length ? lekeYerleri[i] : Vector3.forward);

        void Ayarla(int i, bool hemen)
        {
            aci = i;
            if (ayna != null) { var e = new Vector3(0, Acilar[i], 0); if (hemen) ayna.localEulerAngles = e; else Tween.LocalEulerAngles(ayna, ayna.localEulerAngles, e, 0.18f, Ease.OutBack); }
            if (leke != null) { if (hemen) leke.position = LekeYeri(i); else Tween.Position(leke, LekeYeri(i), 0.25f, Ease.OutQuad); }
        }

        public void Dokun()
        {
            if (kip != Kip.Ayna || bitti) { Tween.PunchScale(transform, Vector3.one * 0.05f, 0.25f, 6); return; }
            Ayarla((aci + 1) % 4, false);
            int no = ++dokunus;
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.7f, 1.2f, 8f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            // değerlendirme ayna durunca: araya dokunuş girerse eski açının sonucu düşer
            if (aci == dogruAci) Tween.Delay(this, 0.3f, k => { if (k.dokunus == no && !k.bitti) k.Yansidi(); });
            else if (aci == tuzakAci)
            {
                // uyarı: leke parlar ve titrer (göz hizasına gidiyor); oyuncu yine dokunursa geçer
                if (leke != null) Tween.PunchScale(leke, leke.localScale * 0.35f, TuzakBekle * 0.8f, 14);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.5f, 1.6f, 8f);
                Tween.Delay(this, TuzakBekle, k => { if (k.dokunus == no && !k.bitti) k.Kamasti(); });
            }
        }

        void Kamasti()
        {
            if (leke != null) Tween.PunchScale(leke, leke.localScale * 0.6f, 0.4f, 10);
            Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.7f, 1.2f, 10f); Titresim.Cal(Titresim.Tur.Uyari);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "yanlisAci");
        }

        void Yansidi()
        {
            bitti = true;
            var p = LekeYeri(dogruAci);
            Parcacik.Tutam(p + Vector3.up * 0.05f, new Color(1f, 0.92f, 0.55f), 6, 0.3f, 0.15f, 0.04f, 0.8f);
            if (leke != null) Tween.Scale(leke, leke.localScale * 0.85f, leke.localScale * 1.15f, 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo);
            Ses.Cal3B(Ses.Tur.Isilti, p, 0.8f, 1f, 12f); Titresim.Cal(Titresim.Tur.Orta);
            var kedi = FindFirstObjectByType<Hayvan>();
            if (kedi != null && leke != null) kedi.Kovala(leke);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "yansidi");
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
            t.gameObject.SetActive(true); Tween.StopAll(t);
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
            }
        }

        public void TestCoz()
        {
            if (kip == Kip.Ayna) { Ayarla(dogruAci, true); Yansidi(); }
            else if (iyiler.Length > 0) Golge(iyiler[0], true);
        }
    }
}
