using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Dış kapının menteşeli kanadı (Koridor, Bölüm 2 · Seviye 13, 2026-12-14; mobil test 3: gerçek kapı modeli, evin dış kapısı
    /// İÇERİ açılır). Başta kapalı; oda durumu "kapiAralik" ise odaya doğru hafif aralık durur (aralıktan merdiven boşluğu görünür). Kazada (Kaza.tetik / varincaTetik) çocuk kolu
    /// çekince gıcırdayarak ardına kadar açılır. Bölüm başarıyla bitince (annesi) kapıyı kapatır: tok kapanma sesi.
    /// Update yok.
    /// </summary>
    public class KapiKanadi : Etkilesimli, IBaslangicDurumu, IVarisTepkisi
    {
        [Tooltip("Aralıkken içeri açılma açısı (derece)")]
        public float aralik = 24f;
        [Tooltip("Ardına kadar açılınca açı (derece)")]
        public float acik = 82f;

        [Tooltip("Kanadın genişliği (m): çocuk kolu çekerken kanadın süpürdüğü yayın dışında durur")]
        public float genislik = 0.95f;

        Quaternion kapali; bool hazir;

        /// Çocuğun durduğu yer (mobil test 3): kanat odaya açıldığından menteşenin dibinde dursaydı kanat içinden geçerdi
        /// (çocuk menteşeden 0,70 m, kanat 0,95 m süpürüyor). Kol tarafında, kanadın ucunun yanında ve yayın dışında durur.
        public override Vector3 Yaklasma(Vector3 kimden, float mesafe)
        {
            if (!hazir) { kapali = transform.localRotation; hazir = true; }
            // kanat yönü: menteşeden kanadın ortasına (kapalı duruşta); açılış yönü: kanat +Y dönüşle odaya süpürür (aynalı üstte ters)
            var kok = transform.position; Vector3 orta = kok; bool ilk = true; Bounds b = default;
            foreach (var r in GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            if (!ilk) orta = b.center;
            var ustR = transform.parent != null ? transform.parent.rotation : Quaternion.identity;
            var boy = Quaternion.Inverse(transform.rotation * Quaternion.Inverse(ustR * kapali)) * (orta - kok); boy.y = 0f; // kapalı duruşa göre
            if (boy.sqrMagnitude < 1e-4f) return base.Yaklasma(kimden, mesafe);
            boy.Normalize();
            float ayna = transform.lossyScale.x < 0f ? -1f : 1f;
            var ic = Quaternion.Euler(0f, 90f * ayna, 0f) * boy;
            // menteşeden 1,2 m (yay 0,95 m + çocuk yarıçapı), kola ~0,4 m: elini uzatıp kolu tutar, kanat yanından geçer.
            // Köşe pahlı odada (Koridor C) o yer duvardaysa yay boyunca odaya doğru kayar (yayın dışında kalır).
            float R = genislik + 0.25f;
            var p = kok;
            for (float aci = 15f; aci <= 75f; aci += 10f)
            {
                float r = aci * Mathf.Deg2Rad;
                p = kok + (boy * Mathf.Cos(r) + ic * Mathf.Sin(r)) * R; p.y = 0f;
                if (!Engelli(p)) break;
            }
            return p;
        }
        Tween tw;

        void Awake() { kapali = transform.localRotation; hazir = true; }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.Basarildi += Basari;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.Basarildi -= Basari;
            tw.Stop(); kapanis.Stop(); // seviye sökülürken bekleyen çarpma sesi silinmiş kapıya düşmesin (2026-12-15)
        }

        Tween kapanis;

        public void BaslangicDurumu(string durum)
        {
            if (!hazir) { kapali = transform.localRotation; hazir = true; }
            tw.Stop();
            transform.localRotation = durum == "kapiAralik" ? kapali * Quaternion.Euler(0f, aralik, 0f) : kapali;
            // yönetici bileşen sonradan kurulduysa başarıya burada abone olur
            if (BolumYoneticisi.Etkin != null) { BolumYoneticisi.Etkin.Basarildi -= Basari; BolumYoneticisi.Etkin.Basarildi += Basari; }
        }

        static readonly Collider[] tampon = new Collider[8];

        /// Durak yerinde duvar ya da sabit mobilya var mı (hareketli eşya, çocuk, tetikler sayılmaz).
        static bool Engelli(Vector3 p)
        {
            int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * 0.3f, p + Vector3.up * 1.0f, 0.18f, tampon, ~(1 << 2), QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (tampon[i].attachedRigidbody == null) return true;
            return false;
        }

        /// Çocuk kolu çekti: kapı ardına kadar açılır (gıcırtı, hafif sallanma).
        public void CocukVardi()
        {
            tw.Stop();
            Ses.Cal3B(Ses.Tur.KapiAcilis, transform.position, 0.8f, 1f, 14f);
            tw = Tween.LocalRotation(transform, kapali * Quaternion.Euler(0f, acik, 0f), 0.9f, Ease.OutBack);
        }

        void Basari(int _)
        {
            if (Quaternion.Angle(transform.localRotation, kapali) < 1f) return;
            // annesi kapıyı kapatır: önce yavaş, sonda tok bir çarpma
            tw.Stop();
            tw = Tween.LocalRotation(transform, kapali, 0.7f, Ease.InQuad, startDelay: 0.6f);
            kapanis = Tween.Delay(this, 1.3f, k =>
            {
                Ses.Cal3B(Ses.Tur.KapiKapanma, k.transform.position, 1f, 1f, 16f);
                Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            });
        }
    }
}
