using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Gıcırtılı lastik oyuncak (Dünya 1 · Sv35 "Sessiz Gece", 2026-12-14). Oyuncu oyuncağı bıraktıktan (ya da kısa dokunuşla
    /// hoplattıktan, fırlattıktan) sonraki birkaç saniye içinde sert bir yere çarparsa "VİİİK" diye öter: ses,
    /// birkaç zerre ve "Dokunuldu kimlik → gicirdadi" olayı (bölüm verisi uyuyan kediyi uyandıran kazayı buna bağlar).
    /// Yavaşça konan oyuncak (sürüklenip yere ya da sandığa bırakılan) ötmez: sessiz taşıma çözümün kendisidir.
    /// Çocuğun yürürken tekmelediği oyuncak sayılmaz (oyuncunun suçu değil). Update yok: çarpışma geri çağrısı ve bırakma olayı.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class B5_Gicirti : MonoBehaviour
    {
        [Tooltip("Bu hızın üstündeki çarpma öter (m/sn). Sürükleyip bırakmak ~1, kısa dokunuş/fırlatma 2,5 üstü")]
        public float esik = 2.4f;
        [Tooltip("Oyuncunun bırakmasından sonra çarpmaların izlendiği süre (sn)")]
        public float izleme = 3f;
        SurukleEsya esya; float birakma = -99f, sonGicirti = -99f;
        static readonly Color ZerreRengi = new(0.98f, 0.92f, 0.70f);

        void Awake() => esya = GetComponent<SurukleEsya>();
        void OnEnable() { SurukleEsya.Birakildi += Birakildi; birakma = sonGicirti = -99f; }
        void OnDisable() { SurukleEsya.Birakildi -= Birakildi; Tween.StopAll(this); }

        void Birakildi(SurukleEsya e) { if (e == esya) birakma = Time.time; }

        void OnCollisionEnter(Collision c)
        {
            if (esya == null || esya.Tutuluyor || esya.kirikMi) return;
            if (Time.time - birakma > izleme || Time.time - sonGicirti < 0.6f) return;
            if (c.relativeVelocity.magnitude < esik) return;
            sonGicirti = Time.time;
            Gicirda();
        }

        /// VİİİK: tiz lastik ıslığı (iki nefes), birkaç zerre, olay yayınlanır.
        public void Gicirda()
        {
            var p = transform.position + Vector3.up * 0.06f;
            Ses.Cal3B(Ses.Tur.Ret, p, 1f, Random.Range(1.25f, 1.45f), 18f);
            Tween.Delay(this, 0.12f, g => Ses.Cal3B(Ses.Tur.Ret, g.transform.position, 0.7f, Random.Range(1.5f, 1.65f), 16f)); // ikinci, daha ince nefes
            // ezilme: SurukleEsya çarpmada zaten ölçek sarsar (ikinci bir ölçek tween'i üst üste binip ölçeği kaydırmasın)
            Parcacik.Sac(p, ZerreRengi, 4, 0.25f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "gicirdadi");
        }
    }
}
