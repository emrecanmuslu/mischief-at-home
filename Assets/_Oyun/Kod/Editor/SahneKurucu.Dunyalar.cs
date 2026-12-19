using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya altyapısı (Aşama 6, 2026-12-19): açık sahnede yalnız Bölümler (harita) ekranını yeniden kurar — bütün sahneyi
    /// yeniden kurmadan dünya sekmeleri ve yeni bölüm grupları gelir. Albüm rozeti yeni haritaya taşınır, OyunAkisi bağlantısı
    /// ve alt tuvaller yenilenir. Yeni seviye paketi eklenince de çalıştırılır (haritadaki düğümler bölüm listesinden dizilir).
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Entegrasyon/Haritayı yeniden kur (dünyalar)")]
        public static string HaritayiYenidenKur()
        {
            if (EditorApplication.isPlaying) return "Play modunda olmaz";
            var akis = Object.FindFirstObjectByType<OyunAkisi>(FindObjectsInactive.Include);
            var eski = Object.FindFirstObjectByType<HaritaEkrani>(FindObjectsInactive.Include);
            if (akis == null || eski == null) return "OyunAkisi/HaritaEkrani bulunamadı";
            var guvenli = (RectTransform)eski.transform.parent;
            int sira = eski.transform.GetSiblingIndex(); bool acik = eski.gameObject.activeSelf;
            var liste = AssetDatabase.LoadAssetAtPath<BolumListesi>(Kok + "/Resources/BolumListesi.asset");
            var yeni = HaritaKur(guvenli, liste);
            yeni.transform.SetSiblingIndex(sira);
            // albüm rozeti ve haritaya eklenmiş öbür parçalar (kurucunun HaritaKur dışında eklediği) yeni haritaya taşınır
            var tasinan = new System.Collections.Generic.List<Transform>();
            foreach (Transform t in eski.transform)
                if (t.name != "Kaydirma" && t.name != "GeriDugmesi" && t.name != "Baslik" && t.name != "Yildizlar" && !t.name.StartsWith("Dunya")) tasinan.Add(t);
            foreach (var t in tasinan) t.SetParent(yeni.transform, false);
            Object.DestroyImmediate(eski.gameObject);
            yeni.gameObject.SetActive(acik);
            akis.harita = yeni; EditorUtility.SetDirty(akis);
            AltTuval(yeni.transform);
            foreach (var d in yeni.GetComponentsInChildren<KeceDugme>(true)) if (d.nabiz) AltTuval(d.transform);
            if (yeni.isaret != null) AltTuval(yeni.isaret);
            EditorSceneManager.MarkSceneDirty(yeni.gameObject.scene);
            return $"harita kuruldu: {yeni.dugmeler.Length} seviye, {yeni.dunyaIcerik.Length} dünya, taşınan {tasinan.Count}";
        }
    }
}
