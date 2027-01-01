using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Şişme eşya (Dünya 2, M2-1, 2026-12-19): sönük başlar (yassı, buruşuk), pompa penceresi "sisirildi" deyince yaylanarak şişer;
    /// "patladi" deyince GÜM: söner, parçalar saçılır. Sönükken taşınamaz (isteğe bağlı). Update yok.
    /// </summary>
    public class SismeEsya : MonoBehaviour, IMekanikSonucu, IBaslangicDurumu, ITestCozum, IVarisTepkisi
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

        /// Kaza varışı (Kaza.tetik; S102 "dev havuz patladı", 2027-01-01): GÜM diye patlar, söner.
        public void CocukVardi() => MekanikBitti("patladi");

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
            if (!string.IsNullOrEmpty(durum) && durum.Contains("dolu=1")) SuDoldur();
        }

        /// "dolu=1" (gece denetimi 2, 2026-12-28, Seviye 112): şişik havuzun içi su dolu başlar; yarı saydam, yuvarlak su gövdesi
        /// (havuzun iç çapı kadar, profil döndürülerek; duvarın yarısından biraz yukarıda). YuzenOyuncak bu yüzeyin üstünde salınır.
        public float suYuksekligi = 0.15f, suYaricapi = 0.41f;
        public void SuDoldur()
        {
            if (transform.Find("HavuzSuyu") != null) return;
            var ay = ArayuzAyarlari.Ornek;
            var g = new GameObject("HavuzSuyu", typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(transform, false); g.transform.localPosition = new Vector3(0f, suYuksekligi, 0f);
            var c = g.AddComponent<Canak3B>(); c.golgeVer = false; c.dilim = 32; c.saydam = true;
            c.profil = new[] { new Vector2(0f, -0.11f), new Vector2(suYaricapi, -0.11f), new Vector2(suYaricapi, 0f), new Vector2(0.001f, 0f) };
            c.renk = new Color(0.42f, 0.70f, 0.90f, 0.62f);
            g.SetActive(true);
        }

        public void TestCoz() => Sis(true);
    }
}
