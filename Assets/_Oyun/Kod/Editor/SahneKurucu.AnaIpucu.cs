using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Açık sahneye ana ekran ipucu rozetini ekler (2026-12-15): tam sahne kurulumu yüzlerce varlığı yeniden yazdığı için
    /// yalnız bu parça kurulur. "2 · Sahneyi Kur" da aynı rozeti kurar (SahneKurucu.cs).
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Ana ekran ipucu rozetini ekle")]
        public static void AnaIpucuRozetiEkle()
        {
            var akis = Object.FindFirstObjectByType<OyunAkisi>(FindObjectsInactive.Include);
            if (akis == null || akis.anaEkran == null) { Debug.LogWarning("[Kurucu] OyunAkisi/ana ekran yok"); return; }
            var eski = akis.anaEkran.Find("Ipucular"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var ay = ArayuzAyarlari.Ornek; Color beyaz = Color.white;
            var ipucuR = Kece(akis.anaEkran, "Ipucular", ay.hardal, new Vector2(210, 100), UstSag, new Vector2(-36 - 210 - 24 - 105, -80), 50);
            Simge(ipucuR, "Ampul", "ampul", 60, new Vector2(-48, 2), beyaz);
            akis.anaIpucuSayisi = Yazi(ipucuR, "Sayi", null, "3", 58, beyaz, true, new Vector2(30, 0), new Vector2(100, 80));
            akis.anaIpucuDugmesi = DugmeYap(ipucuR, false);
            EditorUtility.SetDirty(akis);
            EditorSceneManager.MarkSceneDirty(akis.gameObject.scene); EditorSceneManager.SaveScene(akis.gameObject.scene);
            Debug.Log("[Kurucu] Ana ekran ipucu rozeti eklendi.");
        }
    }
}
