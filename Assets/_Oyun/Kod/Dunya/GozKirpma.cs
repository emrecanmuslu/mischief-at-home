using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çocuğun doğal göz kırpması (mobil test 3, 2026-12-22): 3–6 sn'de bir, bazen çift kırpma. Update yok; tek gecikme tween'i
    /// ve kırpma anında kısa bir sıra. Kapak, göz ağına pişirilmiş "Kirp" karışım şeklidir (SahneKurucu.CocukGoz).
    /// Bekleme oyun saatiyle (mola/kayıtta durur), kırpmanın kendisi gerçek saatle (ağır çekimde de doğal hızda).
    /// </summary>
    public class GozKirpma : MonoBehaviour
    {
        public SkinnedMeshRenderer ag;
        public int sekil = -1;
        public float enAz = 3f, enCok = 6f;

        Tween bekle; Sequence kirp;

        void OnEnable() { if (ag != null && sekil >= 0) Planla(Random.Range(0.8f, enCok)); }

        void OnDisable() { bekle.Stop(); kirp.Stop(); if (ag != null && sekil >= 0) ag.SetBlendShapeWeight(sekil, 0f); }

        void Planla(float sn) => bekle = Tween.Delay(this, sn, t => t.Kirp());

        void Kirp()
        {
            if (!ag.isVisible) { Planla(Random.Range(enAz, enCok)); return; } // görünmüyorsa iş yok
            kirp = Sequence.Create(useUnscaledTime: true);
            int kez = Random.value < 0.18f ? 2 : 1;
            for (int i = 0; i < kez; i++)
            {
                if (i > 0) kirp.ChainDelay(0.08f);
                kirp.Chain(Tween.Custom(this, 0f, 100f, 0.075f, (t, v) => t.ag.SetBlendShapeWeight(t.sekil, v), Ease.InQuad, useUnscaledTime: true))
                    .ChainDelay(0.035f)
                    .Chain(Tween.Custom(this, 100f, 0f, 0.13f, (t, v) => t.ag.SetBlendShapeWeight(t.sekil, v), Ease.OutQuad, useUnscaledTime: true));
            }
            kirp.ChainCallback(this, t => t.Planla(Random.Range(t.enAz, t.enCok)));
        }

        /// Uyku (2026-12-28, Cocuk.Uyu): gözler yavaşça kapanır ve kapalı kalır (kırpma durur); uyanınca açılır, kırpma sürer.
        public bool Uyuyor { get; private set; }
        public void Uyu(bool uyu)
        {
            if (ag == null || sekil < 0 || Uyuyor == uyu) return;
            Uyuyor = uyu; bekle.Stop(); kirp.Stop();
            if (uyu) kirp = Sequence.Create().Chain(Tween.Custom(this, ag.GetBlendShapeWeight(sekil), 100f, 0.7f, (t, v) => t.ag.SetBlendShapeWeight(t.sekil, v), Ease.InOutSine));
            else { ag.SetBlendShapeWeight(sekil, 0f); Planla(Random.Range(enAz, enCok)); }
        }

        /// Şaşkınlık/irkilme anında hemen bir kez kırpar (isteğe bağlı çağrı).
        public void SimdiKirp() { if (!isActiveAndEnabled || ag == null || sekil < 0 || Uyuyor) return; bekle.Stop(); kirp.Stop(); Kirp(); }
    }
}
