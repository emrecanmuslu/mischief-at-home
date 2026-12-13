using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sv29 "Mama Kabı" (2026-12-14): kedinin boş mama kabı. Mama paketi kabın yuvasına konunca paket kabın üstünde eğilip
    /// dökülür (taneler sıçrar, hışırtı), kapta mama belirir, paket kabın yanına yatar; kedi kaba koşar ve başını eğip yer
    /// (birkaç kez, arada miyav). Update yok: tek dizi + kedinin varışını seyrek yoklayan kısa döngü.
    /// </summary>
    public class B4_MamaKabi : MonoBehaviour
    {
        public Yuva yuva;
        [Tooltip("Kapta beliren mama taneleri (başta kapalı)")]
        public GameObject mama;
        public string paket = "mama", kedi = "kedi";
        public Color taneRengi = new(0.60f, 0.40f, 0.24f);

        Sequence dizi, bekle, yeme, kovala; bool doldu;

        void OnEnable() => Olaylar.Oldu += OlayGeldi;

        void OnDisable() { Olaylar.Oldu -= OlayGeldi; dizi.Stop(); bekle.Stop(); yeme.Stop(); }

        void OlayGeldi(Olay o)
        {
            if (doldu || o.tur != OlayTuru.Konuldu || yuva == null || o.yer != yuva.kimlik || o.esya != paket) return;
            if (!(Etkilesimli.Bul(paket) is SurukleEsya e)) return;
            doldu = true;
            e.kilitli = true; // döküldü: paket artık alınmaz
            var t = e.transform;
            var kab = transform.position;
            var yan = kab + transform.right * 0.2f;
            dizi = Sequence.Create()
                .ChainDelay(0.35f) // yuvaya oturma bitsin
                .Chain(Tween.Position(t, kab + Vector3.up * 0.2f, 0.2f, Ease.OutQuad))
                .Chain(Tween.Rotation(t, Quaternion.LookRotation(transform.forward, Vector3.up) * Quaternion.Euler(0f, 0f, 115f), 0.3f, Ease.OutQuad))
                .ChainCallback(this, k =>
                {
                    Parcacik.Sac(kab + Vector3.up * 0.12f, k.taneRengi, 10, 0.35f);
                    Ses.Cal3B(Ses.Tur.Sur, kab, 0.5f, 1.4f, 8f);
                    if (k.mama != null)
                    {
                        k.mama.SetActive(true);
                        var s = k.mama.transform.localScale; k.mama.transform.localScale = new Vector3(s.x, s.y * 0.2f, s.z);
                        Tween.Scale(k.mama.transform, s, 0.45f, Ease.OutBack);
                    }
                })
                .Chain(Tween.ShakeLocalRotation(t, new Vector3(0f, 0f, 12f), 0.5f, 10))
                .Chain(Tween.Position(t, yan + Vector3.up * 0.05f, 0.25f, Ease.InOutQuad))
                .Group(Tween.Rotation(t, Quaternion.LookRotation(transform.forward, Vector3.up) * Quaternion.Euler(0f, 0f, 90f), 0.25f, Ease.OutQuad))
                .ChainCallback(this, k =>
                {
                    Ses.Cal3B(Ses.Tur.Birak, yan, 0.5f, 1f, 8f);
                    k.KediGelsin();
                });
        }

        /// Kedi kaba koşar; varınca başını eğip yer.
        void KediGelsin()
        {
            if (!(Etkilesimli.Bul(kedi) is Hayvan hv) || !hv.gameObject.activeInHierarchy) return;
            Ses.Cal3B(Ses.Tur.Kedi, hv.transform.position + Vector3.up * 0.2f, 0.7f, 1.1f, 12f);
            kovala = hv.Kovala(transform);
            bekle.Stop();
            bekle = Sequence.Create(-1).ChainDelay(0.2f).ChainCallback(this, k =>
            {
                if (k.kovala.isAlive) return;
                k.bekle.Stop();
                k.Ye(hv);
            });
        }

        void Ye(Hayvan hv)
        {
            if (hv == null) return;
            var t = hv.transform;
            var bak = transform.position - t.position; bak.y = 0f;
            yeme.Stop();
            yeme = Sequence.Create().ChainDelay(0.6f); // Hayvan'ın varış tepkisi (pati, miyav) bitsin
            if (bak.sqrMagnitude > 0.0001f) yeme.Chain(Tween.Rotation(t, Quaternion.LookRotation(bak), 0.2f, Ease.OutQuad));
            for (int i = 0; i < 4; i++)
            {
                yeme.Chain(Tween.PunchLocalPosition(t, Vector3.down * 0.03f + t.forward * 0.02f, 0.45f, 2));
                if (i == 1) yeme.ChainCallback(this, k => Ses.Cal3B(Ses.Tur.Kedi, k.transform.position + Vector3.up * 0.15f, 0.4f, 1.35f, 8f));
            }
        }
    }
}
