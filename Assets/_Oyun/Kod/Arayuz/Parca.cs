using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kodla kurulan nesnelerde tekrar eden işler: alt nesne bul/oluştur, mesh parçası, boyama, yazı.
    /// </summary>
    public static class Parca
    {
        static MaterialPropertyBlock mpb;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        public static Transform Cocuk(Transform ust, string ad)
        {
            var t = ust.Find(ad);
            if (t == null) { t = new GameObject(ad).transform; t.SetParent(ust, false); t.gameObject.layer = ust.gameObject.layer; }
            return t;
        }

        public static MeshRenderer Mesh(Transform ust, string ad, Mesh mesh, Material mat, Color renk, Vector3 yer = default, Vector3 aci = default, float olcek = 1f)
        {
            var t = Cocuk(ust, ad);
            t.localPosition = yer; t.localEulerAngles = aci; t.localScale = Vector3.one * olcek;
            var mf = Bilesen<MeshFilter>(t); var mr = Bilesen<MeshRenderer>(t);
            mf.sharedMesh = mesh; mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            Boya(mr, renk);
            return mr;
        }

        public static T Bilesen<T>(Transform t) where T : Component => t.TryGetComponent<T>(out var c) ? c : t.gameObject.AddComponent<T>();

        public static void Boya(Renderer r, Color renk)
        {
            mpb ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(mpb);
            mpb.SetColor(BaseColor, renk);
            r.SetPropertyBlock(mpb);
        }

        public static void Sil(Transform ust, string ad)
        {
            var t = ust.Find(ad);
            if (t == null) return;
            if (Application.isPlaying) Object.Destroy(t.gameObject); else Object.DestroyImmediate(t.gameObject);
        }
    }
}
