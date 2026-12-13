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

        /// Sabit renk. Oyunda (performans, 2026-12-13): malzemenin o renkteki paylaşılan eşine geçer (aynı renk = aynı malzeme;
        /// MaterialPropertyBlock SRP Batcher'ı bozar). Editörde (prefab kurulurken) MaterialPropertyBlock.
        public static void Boya(Renderer r, Color renk)
        {
            if (Application.isPlaying && r.sharedMaterial != null && r.sharedMaterial.HasProperty(BaseColor))
            {
                var esas = Esas(r.sharedMaterial);
                var anahtar = (esas, (Color32)renk);
                if (!varyantlar.TryGetValue(anahtar, out var v) || v == null)
                {
                    v = new Material(esas) { name = esas.name + "_" + ColorUtility.ToHtmlStringRGBA(renk) };
                    v.SetColor(BaseColor, renk);
                    varyantlar[anahtar] = v; esaslar[v] = esas;
                }
                r.sharedMaterial = v;
                if (r.HasPropertyBlock()) r.SetPropertyBlock(null);
                return;
            }
            CanliBoya(r, renk);
        }

        /// Sürekli değişen renk (tween ile akan su, televizyon ışığı): MaterialPropertyBlock, malzeme üretmez.
        public static void CanliBoya(Renderer r, Color renk)
        {
            mpb ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(mpb);
            mpb.SetColor(BaseColor, renk);
            r.SetPropertyBlock(mpb);
        }

        /// Renk eşinin asıl malzemesi (ör. plastik_FFAA00 → plastik); renk eşi değilse kendisi.
        public static Material Esas(Material m) => m != null && esaslar.TryGetValue(m, out var e) ? e : m;

        static readonly System.Collections.Generic.Dictionary<(Material, Color32), Material> varyantlar = new();
        static readonly System.Collections.Generic.Dictionary<Material, Material> esaslar = new();

        public static void Sil(Transform ust, string ad)
        {
            var t = ust.Find(ad);
            if (t == null) return;
            if (Application.isPlaying) Object.Destroy(t.gameObject); else Object.DestroyImmediate(t.gameObject);
        }
    }
}
