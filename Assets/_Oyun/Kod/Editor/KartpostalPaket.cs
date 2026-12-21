using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Kartpostal varlık paketi (performans paketi 3, 2026-12-21): bölüm geçişi kartpostal kareleri Resources dışında,
    /// Addressables grubu "Kartpostal" (adres "Kartpostal/b{grup}_{n}"). Yalnız kartpostal gösterilirken yüklenir, kapanınca bırakılır.
    /// Yeni kare eklenince (SeviyeTest.KartCek) yeniden çalıştırılır; tekrar çalıştırmak güvenlidir.
    /// </summary>
    public static class KartpostalPaket
    {
        const string Grup = "Kartpostal";
        public const string Klasor = "Assets/_Oyun/Kartpostal";

        [MenuItem("Yaramaz/Entegrasyon/Kartpostal paketini kur")]
        public static string Kur()
        {
            var s = AddressableAssetSettingsDefaultObject.Settings;
            if (s == null) return "Addressables ayarı yok";
            var g = s.FindGroup(Grup);
            if (g == null) g = s.CreateGroup(Grup, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            var b = g.GetSchema<BundledAssetGroupSchema>();
            if (b != null) { b.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackSeparately; b.IncludeInBuild = true; EditorUtility.SetDirty(b); }
            int n = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { Klasor }))
            {
                var yol = AssetDatabase.GUIDToAssetPath(guid);
                var e = s.CreateOrMoveEntry(guid, g, false, false);
                e.address = Kartpostal.Adres(Path.GetFileNameWithoutExtension(yol));
                n++;
            }
            s.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();
            return $"Kartpostal grubu: {n} kare";
        }
    }
}
