using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Şişme eşya (Dünya 2, M2-1, 2026-12-19): sönük başlar (yassı, buruşuk), pompa penceresi "sisirildi" deyince yaylanarak şişer;
    /// "patladi" deyince GÜM: söner, parçalar saçılır. Sönükken taşınamaz (isteğe bağlı). Update yok.
    /// </summary>
    public class SismeEsya : MonoBehaviour, IMekanikSonucu, IBaslangicDurumu, ITestCozum
    {
        [Tooltip("Şişecek görünüm (boş: bu nesne)")] public Transform govde;
        [Tooltip("Sönükken ölçek çarpanı (x/z biraz geniş, y basık)")] public Vector3 sonuk = new(0.8f, 0.3f, 0.8f);
        [Tooltip("Sönükken eşya taşınamaz (şişince alınır)")] public bool sonukKilitli = true;
        public Color parcaRengi = new(0.40f, 0.66f, 0.80f);
        public bool Sisik { get; private set; }
        Vector3 tam; bool hazir;

        void Hazirla()
        {
            if (hazir) return; hazir = true;
            if (govde == null) govde = transform;
            tam = govde.localScale;
        }

        void Awake() { Hazirla(); Son(true); }

        void Son(bool hemen)
        {
            Hazirla();
            Sisik = false;
            var hedef = Vector3.Scale(tam, sonuk);
            Tween.StopAll(govde);
            if (hemen) govde.localScale = hedef; else Tween.Scale(govde, hedef, 0.35f, Ease.InBack);
            if (sonukKilitli && TryGetComponent<SurukleEsya>(out var s)) s.kilitli = true;
        }

        void Sis(bool hemen)
        {
            Hazirla();
            Sisik = true;
            Tween.StopAll(govde);
            if (hemen) govde.localScale = tam;
            else
            {
                // yaylanarak büyür: önce biraz fazla, sonra yerine oturur
                Sequence.Create()
                    .Chain(Tween.Scale(govde, Vector3.Scale(tam, new Vector3(1.08f, 1.12f, 1.08f)), 0.45f, Ease.OutQuad))
                    .Chain(Tween.Scale(govde, tam, 0.5f, Ease.OutElastic));
                Ses.Cal3B(Ses.Tur.Isilti, transform.position, 0.6f, 1.1f, 10f);
                Titresim.Cal(Titresim.Tur.Orta, 0.7f);
            }
            if (sonukKilitli && TryGetComponent<SurukleEsya>(out var s)) s.kilitli = false;
        }

        public void MekanikBitti(string olay)
        {
            if (olay == "sisirildi") Sis(false);
            else if (olay == "patladi")
            {
                var p = transform.position + Vector3.up * 0.1f;
                Parcacik.Sac(p, parcaRengi, 12, 1.1f);
                Dunya23Ses.Cal3B("pompa_patla", Ses.Tur.Kaza, p, 1f, 1f, 16f);
                Titresim.Cal(Titresim.Tur.Sert);
                Son(false);
            }
        }

        /// Yerleşim durumu: "sisik=1" şişik başlar (bölüm devamı, kalıcı durum).
        public void BaslangicDurumu(string durum)
        {
            if (!string.IsNullOrEmpty(durum) && (durum.Contains("sisik=1") || durum.Contains("sisirildi"))) Sis(true);
        }

        public void TestCoz() => Sis(true);
    }
}
