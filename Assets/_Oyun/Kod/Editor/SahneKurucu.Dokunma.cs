using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Performans paketi 4 (2026-12-21): açık sahnedeki keçeleri kaydedilmiş parçalarıyla yeniden kurar (oyunda etkinleşince
    /// yeniden kurulmasın), kaydırılan listelerdeki süs keçelerin dokunuş hedefini kapatır (Kece.DokunmaGerek) ve kapalı duran
    /// ışın atıcıları siler. Tam sahne kurulumunun sonunda da çalışır.
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Performans/Arayüz keçelerini ve dokunuş hedeflerini kaydet")]
        public static string ArayuzDokunmaSadele()
        {
            if (EditorApplication.isPlaying) return "Play modunda olmaz";
            int kece = 0, silinen = 0;
            foreach (var k in Object.FindObjectsByType<Kece>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                k.Kur(); EditorUtility.SetDirty(k); kece++;
                var d = k.GetComponent<KeceDugme>(); if (d != null && k.Govde != null) k.Govde.raycastTarget = true;
            }
            foreach (var gr in Object.FindObjectsByType<GraphicRaycaster>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (!gr.enabled) { Object.DestroyImmediate(gr); silinen++; }
            var sahne = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            EditorSceneManager.MarkSceneDirty(sahne);
            return $"{kece} keçe kaydedildi, {silinen} kapalı ışın atıcı silindi";
        }
    }
}
