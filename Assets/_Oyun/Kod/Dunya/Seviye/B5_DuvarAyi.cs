using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Duvara düşen ay (Dünya 1 · Sv36 "Ay Işığı", 2026-12-14). Arka duvarda (yatağın üstünde) görünmez durur. Fener yanınca
    /// huzme buraya döner: fenerde ay kapağı takılıysa duvarda yavaşça hilal bir ay belirir, yanında küçük yıldız zerreleri
    /// ("Dokunuldu duvarAyi → ay"); kapaksız fener ise yalnız yuvarlak sarı bir ışık lekesi düşürür ("Dokunuldu duvarAyi → isik":
    /// çocuk onu güneş sanar). Kapak, fener yanarken sonradan takılırsa leke aya döner. Çocuğun bakacağı hedef de budur.
    /// Update yok: olay dinler, tween ile belirir.
    /// </summary>
    public class B5_DuvarAyi : Etkilesimli
    {
        [Tooltip("Ayı düşüren fenerin kimliği")]
        public string fener = "fener";
        [Tooltip("Hilal ay görseli (sprite, başta saydam)")]
        public SpriteRenderer ay;
        [Tooltip("Yuvarlak ışık lekesi (kapaksız fener; ay belirince de altında hafif hale)")]
        public SpriteRenderer hale;
        [Tooltip("Ay belirince yanan yumuşak ışık (başta kapalı)")]
        public Light isik;
        public float isikGucu = 0.8f;

        enum Hal { Yok, Isik, Ay }
        Hal hal;
        Color ayRenk, haleRenk; Vector3 ayOlcek;

        void Awake()
        {
            if (ay != null) { ayRenk = ay.color; ayOlcek = ay.transform.localScale; }
            if (hale != null) haleRenk = hale.color;
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            hal = Hal.Yok;
            Saydam(ay); Saydam(hale);
            if (isik != null) { isik.enabled = false; isik.intensity = 0f; }
            Olaylar.Oldu += OlayGeldi;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Olaylar.Oldu -= OlayGeldi;
            Tween.StopAll(this);
            if (ay != null) Tween.StopAll(ay.transform);
            if (isik != null) Tween.StopAll(isik);
        }

        static void Saydam(SpriteRenderer sr) { if (sr == null) return; var c = sr.color; c.a = 0f; sr.color = c; }

        void OlayGeldi(Olay o)
        {
            if (hal == Hal.Ay) return;
            bool yandi = o.tur == OlayTuru.Dokunuldu && o.esya == fener && o.yer == "calisti";
            bool kapak = o.tur == OlayTuru.Konuldu && o.esya == "ayKapagi";
            if (!yandi && !kapak) return;
            // fenerin bileşeni bu olayı aynı anda işler: bir sonraki karede bak (ışık yandı mı, kapak takıldı mı)
            Tween.Delay(this, 0.05f, d => d.Bak());
        }

        void Bak()
        {
            if (hal == Hal.Ay || !(Etkilesimli.Bul(fener) is Etkilesimli f) || !f.TryGetComponent<B5_FenerIsigi>(out var fi) || !fi.Yanik) return;
            fi.Yonelt(transform.position);
            if (fi.Kapakli) AyDogsun(); else if (hal == Hal.Yok) Leke();
        }

        /// Kapaksız fener: yuvarlak sarı leke (güneş gibi).
        void Leke()
        {
            hal = Hal.Isik;
            if (hale != null) { hale.color = new Color(haleRenk.r, haleRenk.g, haleRenk.b, 0f); Tween.Alpha(hale, 0.85f, 0.5f, Ease.OutQuad); }
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.5f, 0.8f, 8f);
            Tween.Delay(this, 0.7f, d => Olaylar.Yayinla(OlayTuru.Dokunuldu, d.kimlik, "isik"));
        }

        /// Ay kapaklı fener: hilal ay yavaşça belirir, büyür; leke hafif haleye iner; yıldız zerreleri.
        void AyDogsun()
        {
            hal = Hal.Ay;
            var p = transform.position;
            if (hale != null) Tween.Alpha(hale, 0.35f, 0.6f, Ease.OutQuad);
            if (ay != null)
            {
                ay.color = new Color(ayRenk.r, ayRenk.g, ayRenk.b, 0f);
                ay.transform.localScale = ayOlcek * 0.6f;
                Tween.Alpha(ay, 1f, 0.9f, Ease.OutQuad);
                Tween.Scale(ay.transform, ayOlcek, 1.1f, Ease.OutBack);
            }
            if (isik != null) { isik.enabled = true; Tween.LightIntensity(isik, 0f, isikGucu, 1f, Ease.OutQuad); }
            Ses.Cal3B(Ses.Tur.Isilti, p, 0.8f, 0.8f, 10f);
            Parcacik.Sac(p, new Color(1f, 0.93f, 0.62f), 8, 0.35f);
            Tween.Delay(this, 0.9f, d => Olaylar.Yayinla(OlayTuru.Dokunuldu, d.kimlik, "ay"));
        }
    }
}
