using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Doldurulup paketlenen kutu (birleştir, Bölüm 2 · Seviye 12, 2026-12-14): boş ayakkabı kutusunun içine bir oyuncak (küp)
    /// konunca oyuncak kutuya girer, açık kapak kapanır, kurdele belirir; kutunun kimliği 'hazirKimlik' olur ("sahteHediye") ve
    /// "Dokunuldu hazirKimlik hazir" yayınlanır. Çocuğa verilince PaketAcilir ile açılır (içindeki küp görünür). Update yok.
    /// </summary>
    public class KutuDoldur : MonoBehaviour
    {
        public Yuva yuva;
        public string hazirKimlik = "sahteHediye";
        [Tooltip("Açık duran kapak (menteşesi kutunun arka kenarında); dolunca kapanır")]
        public Transform kapak;
        [Tooltip("Dolunca beliren kurdele")]
        public GameObject kurdele;
        [Tooltip("Kutunun içindeki küp görüntüsü (açılınca görünür; PaketAcilir.icerik)")]
        public GameObject icGorunum;

        bool doldu;

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            if (doldu || o.tur != OlayTuru.Konuldu || yuva == null || o.yer != yuva.kimlik) return;
            if (!(Etkilesimli.Bul(o.esya) is SurukleEsya ic)) return;
            doldu = true;
            // oyuncak kutuya girer (görüntüsü kutunun içindeki eşine geçer), kapak kapanır, kurdele bağlanır
            Tween.Delay(this, 0.35f, k =>
            {
                ic.gameObject.SetActive(false);
                if (k.icGorunum != null) k.icGorunum.SetActive(true);
                if (k.kapak != null) Tween.LocalRotation(k.kapak, Quaternion.identity, 0.35f, Ease.OutBounce);
                Ses.Cal3B(Ses.Tur.Kapak, k.transform.position, 0.7f, 1.15f, 10f);
            });
            Tween.Delay(this, 0.8f, k =>
            {
                if (k.kurdele != null)
                {
                    k.kurdele.SetActive(true);
                    var s = k.kurdele.transform.localScale; k.kurdele.transform.localScale = s * 0.2f;
                    Tween.Scale(k.kurdele.transform, s, 0.4f, Ease.OutBack);
                }
                Ses.Cal3B(Ses.Tur.Isilti, k.transform.position, 0.5f, 1f, 8f);
                if (k.TryGetComponent<SurukleEsya>(out var e)) { e.KimlikAyarla(k.hazirKimlik); Olaylar.Yayinla(OlayTuru.Dokunuldu, k.hazirKimlik, "hazir"); }
            });
        }
    }
}
