using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Görsel bütünlük: ortak malzeme geçişi (2026-12-16). Bütün URP Lit malzemeler aynı mat, keçeye yakın yüzeyi alır:
    /// düşük pürüzsüzlük, metal yok; dokusuz olanlara ortak ince lifli keçe normal haritası (Malzemeler/Doku/KeceNormal,
    /// döşenir). Dokulu malzemelerin (halı vb.) kendi deseni kalır, yalnız matlaşır. Su, cam ve göz parlak kalır.
    /// Yeniden çalıştırılabilir; yeni eşya malzemesi eklenince menüden bir kez daha çalıştırılır.
    /// </summary>
    public static class OrtakMalzeme
    {
        const string KeceYolu = "Assets/_Oyun/Malzemeler/Doku/KeceNormal.png";
        public static float Puruzsuz = 0.12f, KeceGucu = 0.35f, KeceDose = 3f;
        static readonly string[] Parlak = { "Su", "Cam", "lambert4", "Goz", "Göz" };

        [MenuItem("Yaramaz/Görsel/Ortak malzemeyi uygula")]
        public static string Uygula()
        {
            var ti = AssetImporter.GetAtPath(KeceYolu) as TextureImporter;
            if (ti != null && ti.textureType != TextureImporterType.NormalMap)
            { ti.textureType = TextureImporterType.NormalMap; ti.wrapMode = TextureWrapMode.Repeat; ti.maxTextureSize = 256; ti.SaveAndReimport(); }
            var kece = AssetDatabase.LoadAssetAtPath<Texture2D>(KeceYolu);
            int n = 0, k = 0;
            foreach (var g in AssetDatabase.FindAssets("t:Material", new[] { "Assets/_Oyun" }))
            {
                var yol = AssetDatabase.GUIDToAssetPath(g); var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
                if (m == null || m.shader.name != "Universal Render Pipeline/Lit") continue;
                bool parlak = false; foreach (var p in Parlak) if (m.name.Contains(p)) parlak = true;
                if (parlak) continue;
                m.SetFloat("_Smoothness", Puruzsuz); m.SetFloat("_Metallic", 0f);
                m.SetFloat("_SpecularHighlights", 0f); m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
                if (kece != null && m.GetTexture("_BaseMap") == null && (m.GetTexture("_BumpMap") == null || m.GetTexture("_BumpMap") == kece))
                {
                    m.SetTexture("_BumpMap", kece); m.SetFloat("_BumpScale", KeceGucu); m.EnableKeyword("_NORMALMAP");
                    m.SetTextureScale("_BaseMap", Vector2.one * KeceDose); k++;
                }
                EditorUtility.SetDirty(m); n++;
            }
            AssetDatabase.SaveAssets();
            return $"{n} malzeme matlaştı, {k} malzemeye keçe dokusu";
        }
    }
}
