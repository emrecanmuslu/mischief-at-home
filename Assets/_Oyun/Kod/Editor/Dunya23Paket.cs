using System.IO;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 2/3 varlık paketi (Aşama 6, 2026-12-19): ses efektleri Addressables grubu "Dunya23" (etiket "dunya23", adres = dosya adı).
    /// Dünya 1 oynanırken yüklenmez; Dunya23Ses.Hazirla() ilk kullanımda eşzamansız yükler. Tekrar çalıştırmak güvenlidir.
    /// </summary>
    public static class Dunya23Paket
    {
        const string Grup = "Dunya23", Klasor = "Assets/_Oyun/Dunya23/Sesler";

        [MenuItem("Yaramaz/Entegrasyon/Dünya 2-3 ses paketini kur")]
        public static string Kur()
        {
            var s = AddressableAssetSettingsDefaultObject.Settings;
            if (s == null) return "Addressables ayarı yok";
            var g = s.FindGroup(Grup);
            if (g == null) g = s.CreateGroup(Grup, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            var b = g.GetSchema<BundledAssetGroupSchema>();
            if (b != null) { b.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether; b.IncludeInBuild = true; EditorUtility.SetDirty(b); }
            s.AddLabel(Dunya23Ses.Etiket);
            int n = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:AudioClip", new[] { Klasor }))
            {
                var yol = AssetDatabase.GUIDToAssetPath(guid);
                var e = s.CreateOrMoveEntry(guid, g, false, false);
                e.address = Path.GetFileNameWithoutExtension(yol);
                e.SetLabel(Dunya23Ses.Etiket, true, false, false);
                n++;
            }
            s.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();
            return $"Dunya23 grubu: {n} ses";
        }
    }
}
