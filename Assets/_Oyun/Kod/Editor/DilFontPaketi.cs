using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dil fontlarının isteğe bağlı paketleri (2026-12-16, boyut ≈ −35 MB). Android: Addressables grupları "Dil_&lt;kod&gt;"
    /// (Play Asset Delivery, isteğe bağlı) AAB'ye asset pack olarak girer. iOS: aynı fontlar AssetBundle olarak On-Demand
    /// Resources'a girer (etiket "dil_&lt;kod&gt;"); Addressables gruplarıysa iOS oyununa konmaz (iki kez taşınmasın).
    /// DerlemeAraci her derlemeden önce Hazirla çağırır.
    /// </summary>
    public static class DilFontPaketi
    {
        static readonly string[] Diller = { "ru", "ja", "ko", "zh-Hans" };
        const string Klasor = "Assets/_Oyun/DilFontlari", OdrKlasor = "Library/DilODR";

        static void GruplariAyarla(bool oyunaKonsun)
        {
            var s = AddressableAssetSettingsDefaultObject.Settings; if (s == null) return;
            foreach (var k in Diller)
            {
                var g = s.FindGroup("Dil_" + k); var b = g != null ? g.GetSchema<BundledAssetGroupSchema>() : null;
                if (b != null && b.IncludeInBuild != oyunaKonsun) { b.IncludeInBuild = oyunaKonsun; EditorUtility.SetDirty(b); }
            }
            AssetDatabase.SaveAssets();
        }

        public static void Hazirla(BuildTarget hedef)
        {
            if (hedef == BuildTarget.iOS)
            {
                GruplariAyarla(false);
                Directory.CreateDirectory(OdrKlasor);
                var liste = new AssetBundleBuild[Diller.Length];
                for (int i = 0; i < Diller.Length; i++)
                    liste[i] = new AssetBundleBuild { assetBundleName = "dil_" + Diller[i].ToLowerInvariant(), assetNames = new[] { $"{Klasor}/Dil_{Diller[i]}.asset" } };
                BuildPipeline.BuildAssetBundles(OdrKlasor, liste, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.iOS);
                PlayerSettings.iOS.useOnDemandResources = true;
            }
            else
            {
                GruplariAyarla(true);
                if (hedef == BuildTarget.Android) PlayerSettings.Android.splitApplicationBinary = true; // asset pack üretimi için gerekli
            }
            AddressableAssetSettings.BuildPlayerContent(out var sonuc);
            if (!string.IsNullOrEmpty(sonuc.Error)) Debug.LogError("[DilFontPaketi] Addressables: " + sonuc.Error);
        }

        /// iOS derlemesi: ODR kaynakları (Xcode'a etiketli kaynak olarak girer).
        [InitializeOnLoadMethod]
        static void Kur() { UnityEditor.iOS.BuildPipeline.collectResources -= Topla; UnityEditor.iOS.BuildPipeline.collectResources += Topla; }

        static UnityEditor.iOS.Resource[] Topla()
        {
            var r = new System.Collections.Generic.List<UnityEditor.iOS.Resource>();
            foreach (var k in Diller)
            {
                string ad = "dil_" + k.ToLowerInvariant(), yol = Path.Combine(OdrKlasor, ad);
                if (File.Exists(yol)) r.Add(new UnityEditor.iOS.Resource(ad, yol).AddOnDemandResourceTags(ad));
            }
            return r.ToArray();
        }
    }
}
