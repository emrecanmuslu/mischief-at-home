using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Bantlanacak delik dünyada görünür (D2-15, A3b; Seviye 67 hortum deliği): delikten küçük su tutamları sızar, yerde damla sesi
    /// o noktadan (3B) gelir. Bantlama olayı ("olayEsya olayYer", ör. hortumEki bantlandi) gelince sızıntı durur ve deliğin üstünde
    /// kahverengi bant parçası belirir. Update yok: 0,2 sn'lik seyrek döngü, yalnız bölüm oynanırken. Bölümle birlikte silinir.
    /// </summary>
    public class SizintiSuyu : MonoBehaviour
    {
        static readonly Color Su = new(0.62f, 0.80f, 0.92f);
        static readonly Color Bant = new(0.50f, 0.35f, 0.21f);
        string esya, olay; Sequence dongu; DonguSesi ses; Material malzeme;

        public static SizintiSuyu Kur(Transform ust, Vector3 yer, string olayEsya, string olayYer, Material m)
        {
            var g = new GameObject("Sizinti"); g.transform.SetParent(ust, true); g.transform.position = yer;
            var s = g.AddComponent<SizintiSuyu>(); s.esya = olayEsya; s.olay = olayYer; s.malzeme = m;
            s.dongu = Sequence.Create(-1).ChainDelay(0.2f).ChainCallback(s, x => x.Sac());
            s.ses = new DonguSesi(g.transform, "Sesler/Fiskiye", 0.18f, 0.6f, 6f); s.ses.Ac(0.4f);
            return s;
        }

        void OnEnable() => Olaylar.Oldu += Duy;
        void OnDisable() => Olaylar.Oldu -= Duy;

        void Sac()
        {
            var y = BolumYoneticisi.Etkin;
            if (y != null && !y.Oynaniyor) return;
            Parcacik.Tutam(transform.position + Vector3.up * 0.02f, Su, 2, 0.22f, 0.22f, 0.025f, 0.55f);
        }

        void Duy(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu || o.esya != esya || o.yer != olay) return;
            dongu.Stop(); ses?.Kapa(0.4f);
            // deliğin üstüne bant parçası (ince şerit; yassı disk değil)
            var p = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(p.GetComponent<Collider>());
            p.name = "BantParcasi"; p.transform.SetParent(transform, false);
            p.transform.localPosition = new Vector3(0f, 0.012f, 0f); p.transform.localRotation = Quaternion.Euler(0f, 35f, 0f);
            var r = p.GetComponent<MeshRenderer>(); if (malzeme != null) r.sharedMaterial = malzeme;
            var mpb = new MaterialPropertyBlock(); mpb.SetColor("_BaseColor", Bant); r.SetPropertyBlock(mpb);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var son = new Vector3(0.07f, 0.008f, 0.035f);
            Tween.Scale(p.transform, Vector3.zero, son, 0.3f, Ease.OutBack);
            Parcacik.Tutam(transform.position, Su, 3, 0.12f, 0.15f, 0.02f, 0.4f); // son damlalar
        }

        void OnDestroy() { dongu.Stop(); ses?.Durdur(); }
    }
}
