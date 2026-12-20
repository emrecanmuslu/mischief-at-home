using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// İpucu göstergesi üstte (Revize 6, kullanıcı bulgusu 2026-12-20): hedef yer işareti ya da ipucu noktaları çocuğun/mobilyanın
    /// arkasında kalınca da görünsün. Verilen nesnenin her ağına bir "röntgen" kopyası eklenir (aynı ağ, Yaramaz/UstteIsaret:
    /// yalnız örtülen kısmı yarı saydam çizer). Kopya nesnenin çocuğudur (ölçek/nabız tween'ini izler), nesneyle açılıp kapanır.
    /// Bir nesneye bir kez eklenir; Update yok.
    /// </summary>
    public static class UstteCizim
    {
        static Shader golge; static readonly Dictionary<Color, Material> malzemeler = new();
        static readonly List<MeshFilter> tampon = new();
        const string Ad = "UstteKopya";

        public static void Ekle(Transform kok, Color renk)
        {
            if (kok == null) return;
            if (golge == null) golge = Resources.Load<Shader>("Efekt/UstteIsaret");
            if (golge == null) return;
            kok.GetComponentsInChildren(true, tampon);
            foreach (var mf in tampon)
            {
                if (mf == null || mf.sharedMesh == null || mf.name == Ad) continue;
                bool var = false;
                for (int i = 0; i < mf.transform.childCount; i++) if (mf.transform.GetChild(i).name == Ad) { var = true; break; }
                if (var) continue;
                var g = new GameObject(Ad, typeof(MeshFilter), typeof(MeshRenderer));
                g.layer = mf.gameObject.layer;
                g.transform.SetParent(mf.transform, false);
                g.GetComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                var r = g.GetComponent<MeshRenderer>();
                r.sharedMaterial = Malzeme(renk);
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            }
            tampon.Clear();
        }

        static Material Malzeme(Color renk)
        {
            if (malzemeler.TryGetValue(renk, out var m) && m != null) return m;
            m = new Material(golge) { name = "UstteIsaret" }; m.SetColor("_BaseColor", renk);
            return malzemeler[renk] = m;
        }
    }
}
