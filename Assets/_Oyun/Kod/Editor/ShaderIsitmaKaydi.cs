using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Gölgelendirici ısıtma listesi (performans paketi 2, 2026-12-21). Kullanım: Mobile kalite seviyesinde "Kaydı sıfırla" →
    /// Play'de SeviyeTest.Regresyon(1, 120) → "Listeyi kaydet". Editörün izlediği çeşitlemelerden yalnız oyunun gölgelendiricileri
    /// (URP, TextMeshPro, UI, Assets altı) alınır, "Hidden/" ve editör gölgelendiricileri atılır; sonuç
    /// Assets/_Oyun/Resources/Performans/ShaderIsitma.shadervariants (ShaderIsitma yükleme ekranında ısıtır).
    /// A3 9 (2026-12-22): aynı liste metin olarak da yazılır (ShaderIsitmaListe.txt): bölüm paketlerindeki gölgelendirici
    /// kopyaları oyunda bu adlara göre ısıtılır. Var olan listeden yalnız metni üretmek için "Isıtma listesini metne dök".
    /// </summary>
    public static class ShaderIsitmaKaydi
    {
        const string Hedef = "Assets/_Oyun/Resources/Performans/ShaderIsitma.shadervariants";
        const string Gecici = "Assets/_Oyun/Resources/Performans/_Ham.shadervariants";
        const string Metin = "Assets/_Oyun/Resources/Performans/ShaderIsitmaListe.txt";

        static MethodInfo M(string ad) => typeof(ShaderUtil).GetMethod(ad, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);

        [MenuItem("Yaramaz/Performans/Gölgelendirici kaydını sıfırla")]
        public static void Sifirla() => M("ClearCurrentShaderVariantCollection")?.Invoke(null, null);

        public static int Sayi => M("GetCurrentShaderVariantCollectionVariantCount")?.Invoke(null, null) is int n ? n : -1;

        [MenuItem("Yaramaz/Performans/Gölgelendirici ısıtma listesini kaydet")]
        public static string Kaydet()
        {
            System.IO.Directory.CreateDirectory("Assets/_Oyun/Resources/Performans");
            M("SaveCurrentShaderVariantCollection").Invoke(null, new object[] { Gecici });
            AssetDatabase.ImportAsset(Gecici, ImportAssetOptions.ForceSynchronousImport);
            var ham = AssetDatabase.LoadAssetAtPath<ShaderVariantCollection>(Gecici);
            var so = new SerializedObject(ham);
            var shaders = so.FindProperty("m_Shaders");
            var temiz = new ShaderVariantCollection();
            int alinan = 0, atilan = 0;
            for (int i = 0; i < shaders.arraySize; i++)
            {
                var e = shaders.GetArrayElementAtIndex(i);
                var sh = e.FindPropertyRelative("first").objectReferenceValue as Shader;
                var cesitler = e.FindPropertyRelative("second.variants");
                if (sh == null || !Oyunun(sh)) { atilan += cesitler.arraySize; continue; }
                for (int j = 0; j < cesitler.arraySize; j++)
                {
                    var c = cesitler.GetArrayElementAtIndex(j);
                    var kw = c.FindPropertyRelative("keywords").stringValue;
                    var pt = (PassType)c.FindPropertyRelative("passType").intValue;
                    try { if (temiz.Add(new ShaderVariantCollection.ShaderVariant(sh, pt, string.IsNullOrEmpty(kw) ? new string[0] : kw.Split(' ')))) alinan++; }
                    catch (System.Exception) { atilan++; }
                }
            }
            AssetDatabase.DeleteAsset(Gecici);
            if (AssetDatabase.LoadAssetAtPath<ShaderVariantCollection>(Hedef) != null) AssetDatabase.DeleteAsset(Hedef);
            AssetDatabase.CreateAsset(temiz, Hedef);
            AssetDatabase.SaveAssets();
            MetneDok();
            string s = $"ShaderIsitma: {temiz.shaderCount} gölgelendirici, {temiz.variantCount} çeşitleme (alınan {alinan}, atılan {atilan})";
            Debug.Log(s);
            return s;
        }

        /// Kayıtlı ısıtma listesini metin olarak yazar: satır başına "gölgelendirici adı \t PassType sayısı \t anahtar sözcükler".
        [MenuItem("Yaramaz/Performans/Isıtma listesini metne dök")]
        public static string MetneDok()
        {
            var svc = AssetDatabase.LoadAssetAtPath<ShaderVariantCollection>(Hedef);
            if (svc == null) { Debug.LogWarning("ShaderIsitma: liste yok (" + Hedef + ")"); return null; }
            var so = new SerializedObject(svc);
            var shaders = so.FindProperty("m_Shaders");
            var sb = new System.Text.StringBuilder("# ShaderIsitmaKaydi.MetneDok üretir; elle düzenlenmez\n");
            int n = 0;
            for (int i = 0; i < shaders.arraySize; i++)
            {
                var e = shaders.GetArrayElementAtIndex(i);
                var sh = e.FindPropertyRelative("first").objectReferenceValue as Shader;
                if (sh == null) continue;
                var cesitler = e.FindPropertyRelative("second.variants");
                for (int j = 0; j < cesitler.arraySize; j++)
                {
                    var c = cesitler.GetArrayElementAtIndex(j);
                    sb.Append(sh.name).Append('\t').Append(c.FindPropertyRelative("passType").intValue).Append('\t')
                      .Append(c.FindPropertyRelative("keywords").stringValue).Append('\n');
                    n++;
                }
            }
            System.IO.File.WriteAllText(Metin, sb.ToString(), new System.Text.UTF8Encoding(false));
            AssetDatabase.ImportAsset(Metin, ImportAssetOptions.ForceSynchronousImport);
            string s = $"ShaderIsitma metni: {n} çeşitleme → {Metin}";
            Debug.Log(s);
            return s;
        }

        static bool Oyunun(Shader sh)
        {
            if (sh.name.StartsWith("Hidden/")) return false;
            var yol = AssetDatabase.GetAssetPath(sh);
            if (string.IsNullOrEmpty(yol)) return false; // yerleşik / editör
            return yol.StartsWith("Assets/") || yol.StartsWith("Packages/com.unity.render-pipelines.universal/")
                || yol.StartsWith("Packages/com.unity.textmeshpro/") || yol.StartsWith("Packages/com.unity.ugui/");
        }
    }
}
