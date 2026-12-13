using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Sahne süsü (kullanıcı isteği 2026-12-13): tablo çerçevelerinde pastel boya resimler, pencerelerin ardında
    /// çizilmiş dış manzara, pencere kayıtları ve iki yana perde. Çizimler Araclar/Sus/sus_ciz.py ile üretilir
    /// (Malzemeler/Sus/*.png). Hepsi statik, çarpışmasız, gölgesiz; Update yok.
    /// </summary>
    public static partial class SahneKurucu
    {
        const string SusKlasor = Kok + "/Malzemeler/Sus";

        static Material SusMalzeme(string ad, bool isik)
        {
            string dYol = $"{SusKlasor}/{ad}.png";
            if (AssetImporter.GetAtPath(dYol) is TextureImporter ti && (ti.wrapMode != TextureWrapMode.Clamp || ti.maxTextureSize != 1024))
            {
                ti.wrapMode = TextureWrapMode.Clamp; ti.maxTextureSize = 1024; ti.mipmapEnabled = true; ti.SaveAndReimport();
            }
            var doku = AssetDatabase.LoadAssetAtPath<Texture2D>(dYol);
            string yol = $"{SusKlasor}/{ad}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            var golgeci = Shader.Find(isik ? "Universal Render Pipeline/Lit" : "Universal Render Pipeline/Unlit");
            if (m == null) { m = new Material(golgeci); AssetDatabase.CreateAsset(m, yol); }
            m.shader = golgeci;
            m.SetTexture("_BaseMap", doku); m.SetColor("_BaseColor", Color.white);
            if (isik) { m.SetFloat("_Smoothness", 0.05f); m.SetFloat("_Metallic", 0f); }
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Duvara/çerçeveye yapışık resim: önü -z'ye bakar (oda içinden görünür).
        static void Resim(Transform ust, string ad, Vector3 yer, Vector2 boy, bool isik)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.name = "Resim_" + ad; q.transform.SetParent(ust, false);
            q.transform.localPosition = yer;
            q.transform.localScale = new Vector3(-boy.x, boy.y, 1f); // dörtgen -z'den bakınca aynalı görünür: x çevrilir
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = SusMalzeme(ad, isik); r.shadowCastingMode = ShadowCastingMode.Off;
            GameObjectUtility.SetStaticEditorFlags(q, StaticEditorFlags.BatchingStatic);
        }

        /// Pencere süsü: manzara + kayıt (artı biçimli tahta) + iki yanda perde ve korniş.
        /// on: pencere camının oda tarafındaki yüzünün ortası; boy: cam ölçüsü.
        static void PencereSusu(Transform oda, string manzara, Vector3 on, Vector2 boy, Color perde)
        {
            Resim(oda, manzara, on - new Vector3(0, 0, 0.003f), boy, false);
            var beyaz = new Color(0.97f, 0.96f, 0.93f);
            Kutu(oda, "PencereKayitDik", new Vector3(0.05f, boy.y, 0.03f), 0.2f, Kutu3B.Malzeme.Duz, beyaz, on - new Vector3(0, 0, 0.015f), false);
            Kutu(oda, "PencereKayitYatay", new Vector3(boy.x, 0.05f, 0.03f), 0.2f, Kutu3B.Malzeme.Duz, beyaz, on - new Vector3(0, 0, 0.016f), false);
            float ust = on.y + boy.y / 2f + 0.12f, alt = on.y - boy.y / 2f - 0.14f;
            float z = on.z - 0.05f;
            Kutu(oda, "Kornis", new Vector3(boy.x + 0.75f, 0.035f, 0.035f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.45f, 0.30f, 0.20f), new Vector3(on.x, ust + 0.02f, z - 0.01f), false);
            var ag = PerdeAgi();
            var mal = PerdeMalzeme(manzara, perde);
            foreach (int yon in new[] { -1, 1 })
            {
                var p = new GameObject(yon < 0 ? "PerdeSol" : "PerdeSag", typeof(MeshFilter), typeof(MeshRenderer));
                p.transform.SetParent(oda, false);
                p.transform.localPosition = new Vector3(on.x + yon * (boy.x / 2f + 0.07f), ust, z);
                p.transform.localScale = new Vector3(0.34f, ust - alt, 1f);
                p.GetComponent<MeshFilter>().sharedMesh = ag;
                var r = p.GetComponent<MeshRenderer>(); r.sharedMaterial = mal; r.shadowCastingMode = ShadowCastingMode.Off;
                GameObjectUtility.SetStaticEditorFlags(p, StaticEditorFlags.BatchingStatic);
            }
        }

        static Material PerdeMalzeme(string ad, Color c)
        {
            string yol = $"{SusKlasor}/Perde_{ad}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
            m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", 0.15f); m.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Kıvrımlı perde paneli: 1x1 (x -0,5..0,5, y 0..-1), kıvrımlar z'de; etek hafif dalgalı. Önü -z.
        static Mesh PerdeAgi()
        {
            string yol = $"{SusKlasor}/PerdeAgi.asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
            if (m != null) return m;
            const int nx = 32, ny = 8;
            var v = new Vector3[(nx + 1) * (ny + 1)]; var uv = new Vector2[v.Length];
            for (int j = 0; j <= ny; j++)
                for (int i = 0; i <= nx; i++)
                {
                    float u = i / (float)nx, t = j / (float)ny;
                    float kivrim = Mathf.Sin(u * Mathf.PI * 2f * 3.5f) * (0.03f + 0.02f * t); // aşağı doğru kıvrım açılır
                    float etek = t >= 1f ? Mathf.Sin(u * Mathf.PI * 7f) * 0.012f : 0f;
                    v[j * (nx + 1) + i] = new Vector3(u - 0.5f, -t + etek, kivrim);
                    uv[j * (nx + 1) + i] = new Vector2(u, 1f - t);
                }
            var tri = new int[nx * ny * 6]; int k = 0;
            for (int j = 0; j < ny; j++)
                for (int i = 0; i < nx; i++)
                {
                    int a = j * (nx + 1) + i, b = a + 1, c = a + nx + 1, d = c + 1;
                    // ön yüz -z: saat yönü (Unity) kameradan bakınca
                    tri[k++] = a; tri[k++] = b; tri[k++] = c;
                    tri[k++] = b; tri[k++] = d; tri[k++] = c;
                }
            m = new Mesh { name = "PerdeAgi", vertices = v, uv = uv, triangles = tri };
            m.RecalculateNormals(); m.RecalculateBounds();
            AssetDatabase.CreateAsset(m, yol);
            return m;
        }
    }
}
