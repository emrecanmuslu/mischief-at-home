using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Evcil hayvan (kedi): boşta kuyruk sallar; ürkünce tüyleri kabarır, zıplar ve kaçar.
    /// Yerde yol bularak koşar; hedef yüksekteyse (yatak) son adımda üstüne sıçrar.
    /// Hareketler tween (Update yok); Animator durumları: Bosta, Yuru (koşarken hızlanır). Yüzü yerel +z yönündedir.
    /// </summary>
    public class Hayvan : Etkilesimli
    {
        public Animator animator;
        [Tooltip("Kaçma hızı (metre/sn)")]
        public float hiz = 2.6f;
        [Tooltip("Gövde (kabarma için ölçeklenir)")]
        public Transform govde;

        static readonly int Bosta = Animator.StringToHash("Bosta"), Yuru = Animator.StringToHash("Yuru");
        Sequence hareket; readonly List<Vector3> noktalar = new();
        Vector3 govdeOlcek;

        void Awake() { if (govde != null) govdeOlcek = govde.localScale; Oynat(Bosta, 1f); }

        void Oynat(int durum, float hizCarpani)
        {
            if (animator == null) return;
            animator.speed = hizCarpani;
            animator.CrossFadeInFixedTime(durum, 0.15f, 0);
        }

        /// Ürker: tüyleri kabarır, zıplar, tıslar.
        public void Kabar()
        {
            if (govde != null)
            {
                Tween.StopAll(govde); govde.localScale = govdeOlcek;
                Tween.PunchScale(govde, govdeOlcek * 0.35f, 0.6f, 5);
            }
            Tween.PunchLocalPosition(transform, Vector3.up * 0.18f, 0.45f, 2);
            Ses.Cal3B(Ses.Tur.KediTisla, transform.position + Vector3.up * 0.2f, 0.9f, 1f, 12f);
        }

        /// Verilen noktaya kaçar (yüksekse üstüne sıçrar). Bitince boşta.
        public Sequence Kac(Vector3 nokta)
        {
            hareket.Stop();
            Kabar();
            var bas = transform.position;
            bool yuksek = nokta.y > bas.y + 0.15f;
            float uzunluk = YolBulucu.Bul(bas, nokta, noktalar);
            hareket = Sequence.Create().Chain(Tween.Delay(0.25f)); // önce ürker, sonra fırlar
            var onceki = bas;
            foreach (var n in noktalar)
            {
                var d = n - onceki; d.y = 0; float m = d.magnitude;
                if (m < 0.01f) continue;
                hareket.Chain(Tween.Position(transform, n, m / hiz, Ease.Linear))
                       .Group(Tween.Rotation(transform, Quaternion.LookRotation(d), 0.15f, Ease.OutQuad));
                onceki = n;
            }
            if (yuksek)
            {
                // son adım: yatağın üstüne sıçrar
                hareket.Chain(Tween.Custom(this, 0f, 1f, 0.35f, (h, t) =>
                {
                    var p = Vector3.Lerp(onceki, nokta, t); p.y += Mathf.Sin(t * Mathf.PI) * 0.35f;
                    h.transform.position = p;
                }));
            }
            Oynat(Yuru, uzunluk > 0.05f ? 2.2f : 1f);
            hareket.ChainCallback(this, h => { h.Oynat(Bosta, 1f); Ses.Cal3B(Ses.Tur.Kedi, h.transform.position + Vector3.up * 0.2f, 0.5f, 1.25f, 10f); });
            return hareket;
        }

        protected override void OnDisable() { base.OnDisable(); hareket.Stop(); }
    }
}
