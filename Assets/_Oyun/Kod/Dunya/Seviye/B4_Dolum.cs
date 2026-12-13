using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sv30 "Ters Gün: Çiçek Sulama" (2026-12-14): dönen fıskiyenin yanındaki dolum yeri. Su açıkken (musluk "acik")
    /// buraya bir kap konursa fıskiyenin suyu onu doldurur: damlalar sıçrar, kabın "Su" parçası yükselir, kap dolu kimliğe geçer
    /// (sulama kabı → "doluKap", oyuncak kova → "doluKova"). Kap konduğunda su kapalıysa su açılınca dolar; dolmadan alınırsa durur.
    /// Update yok; olayla ve tek bir gecikmeyle çalışır.
    /// </summary>
    public class B4_Dolum : MonoBehaviour
    {
        public Yuva yuva;
        public string musluk = "musluk";
        [Tooltip("Dolabilen kaplar ve dolunca alacakları kimlikler (aynı sırada)")]
        public string[] kaplar = { "sulamaKabi", "kova" };
        public string[] doluAdlar = { "doluKap", "doluKova" };
        public float sure = 1.6f;
        public Color suRengi = new(0.58f, 0.80f, 0.96f);

        SurukleEsya bekleyen; Tween dolum; Sequence serpinti;

        bool SuAcik => Etkilesimli.Bul(musluk) is DokunEsya m && m.acik;

        void OnEnable() => Olaylar.Oldu += OlayGeldi;

        void OnDisable() { Olaylar.Oldu -= OlayGeldi; dolum.Stop(); serpinti.Stop(); }

        void OlayGeldi(Olay o)
        {
            if (o.tur == OlayTuru.Konuldu && yuva != null && o.yer == yuva.kimlik && System.Array.IndexOf(kaplar, o.esya) >= 0)
            {
                bekleyen = Etkilesimli.Bul(o.esya) as SurukleEsya;
                Dene();
            }
            else if (o.tur == OlayTuru.Alindi && bekleyen != null && o.esya == bekleyen.kimlik)
            {
                bekleyen = null; dolum.Stop(); serpinti.Stop();
            }
            else if (o.tur == OlayTuru.Dokunuldu && o.esya == musluk && o.yer == "acik") Dene();
        }

        void Dene()
        {
            if (bekleyen == null || !SuAcik || dolum.isAlive) return;
            var e = bekleyen;
            // dolarken kabın ağzına su serpilir (fıskiye yayı her turda üstünden geçer)
            serpinti.Stop();
            serpinti = Sequence.Create(-1).ChainDelay(0.25f).ChainCallback(this, d =>
            {
                if (d.bekleyen != null) Parcacik.Sac(d.bekleyen.transform.position + Vector3.up * (d.bekleyen.boy + 0.05f), d.suRengi, 2, 0.25f);
            });
            Ses.Cal3B(Ses.Tur.Sur, e.transform.position, 0.45f, 0.75f, 8f);
            dolum = Tween.Delay(this, sure, d => d.Doldur(e));
        }

        void Doldur(SurukleEsya e)
        {
            serpinti.Stop();
            if (e == null || e != bekleyen || e.Tutuluyor) return;
            int i = System.Array.IndexOf(kaplar, e.kimlik);
            if (i < 0 || i >= doluAdlar.Length) return;
            bekleyen = null;
            var su = e.transform.Find("Su");
            if (su != null)
            {
                var s = su.localScale;
                su.gameObject.SetActive(true);
                su.localScale = new Vector3(s.x, s.y * 0.1f, s.z);
                Tween.Scale(su, s, 0.5f, Ease.OutQuad);
            }
            e.KimlikAyarla(doluAdlar[i]);
            Parcacik.Sac(e.transform.position + Vector3.up * (e.boy + 0.05f), suRengi, 8, 0.45f);
            Ses.Cal3B(Ses.Tur.Isilti, e.transform.position, 0.6f, 1.1f, 9f);
            Tween.PunchScale(e.transform, e.transform.localScale * 0.12f, 0.35f, 6);
        }
    }
}
