using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Geliştirici aracı (2026-12-15): bir prefabı Play'e girmeden, sahnenin uzağında geçici kamera ve ışıkla fotoğraflar
    /// (model onayı için ekran görüntüsü). MCP execute_code: Onizleme.Cek("Esya/Vazo", "vazo", 30f, 20f).
    /// </summary>
    public static class Onizleme
    {
        const string Klasor = "C:/Users/User/Desktop/development/MischiefAtHome_Derleme/Kontrol/";

        /// yaw: kameranın model çevresindeki açısı (0 = modelin önünden, +z'ye bakan yüze), egim: yukarıdan bakış açısı.
        public static string Cek(string prefab, string ad, float yaw = 30f, float egim = 20f, int boy = 768, bool acik = false)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Oyun/Prefablar/" + prefab + ".prefab");
            if (p == null) return "prefab yok: " + prefab;
            var kok = new GameObject("_Onizleme") { hideFlags = HideFlags.DontSave };
            kok.transform.position = new Vector3(500, 0, 500);
            var g = (GameObject)PrefabUtility.InstantiatePrefab(p); g.transform.SetParent(kok.transform, false);
            if (acik)
                foreach (var a in g.GetComponentsInChildren<Acilir>(true))
                {
                    var pr = a.parca != null ? a.parca : a.transform;
                    if (a.tur == Acilir.Tur.Kapak) pr.localRotation *= Quaternion.Euler(a.acikDonus); else pr.localPosition += a.acikKayma;
                }
            var b = new Bounds(g.transform.position, Vector3.zero); bool ilk = true;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            // zemin
            var z = GameObject.CreatePrimitive(PrimitiveType.Quad); z.transform.SetParent(kok.transform, false);
            z.transform.position = new Vector3(b.center.x, g.transform.position.y - 0.001f, b.center.z); z.transform.rotation = Quaternion.Euler(90, 0, 0);
            z.transform.localScale = Vector3.one * Mathf.Max(2f, b.size.magnitude * 3f);
            var zm = new Material(Shader.Find("Universal Render Pipeline/Lit")); zm.color = new Color(0.86f, 0.82f, 0.76f); z.GetComponent<Renderer>().sharedMaterial = zm;
            var isik = new GameObject("Isik").AddComponent<Light>(); isik.transform.SetParent(kok.transform, false);
            isik.type = LightType.Directional; isik.intensity = 1.3f; isik.shadows = LightShadows.Soft; isik.transform.rotation = Quaternion.Euler(50, yaw + 150f, 0);
            var kam = new GameObject("Kam").AddComponent<Camera>(); kam.transform.SetParent(kok.transform, false);
            kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0.93f, 0.90f, 0.85f); kam.fieldOfView = 30f;
            float uz = b.extents.magnitude / Mathf.Sin(kam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 1.05f;
            var yon = Quaternion.Euler(egim, yaw + 180f, 0) * Vector3.forward;
            kam.transform.position = b.center - yon * uz; kam.transform.rotation = Quaternion.LookRotation(yon);
            kam.nearClipPlane = 0.01f; kam.farClipPlane = uz * 4f;
            var rt = new RenderTexture(boy, boy, 24) { antiAliasing = 4 };
            kam.targetTexture = rt; kam.Render();
            RenderTexture.active = rt;
            var tx = new Texture2D(boy, boy, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, boy, boy), 0, 0); tx.Apply();
            RenderTexture.active = null; kam.targetTexture = null;
            System.IO.Directory.CreateDirectory(Klasor);
            System.IO.File.WriteAllBytes(Klasor + ad + ".png", tx.EncodeToPNG());
            Object.DestroyImmediate(tx); rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(zm);
            Object.DestroyImmediate(kok);
            return Klasor + ad + ".png  boyut=" + b.size.ToString("F2");
        }

        /// Play'de oyun ekranını arayüzüyle birlikte fotoğraflar (editör odakta değilken oyun döngüsü ilerlemediği için): açık
        /// tweenler bitirilir, ekran üstü tuvaller geçici olarak kamera tuvaline çevrilip kameraya çizdirilir.
        public static string Ekran(string ad, int w = 1080, int h = 1920)
        {
            PrimeTween.Tween.CompleteAll();
            var cam = Camera.main; if (cam == null) return "kamera yok";
            var tuvaller = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
            var eski = new System.Collections.Generic.List<(Canvas, RenderMode, Camera, float)>();
            foreach (var c in tuvaller)
            {
                if (!c.isRootCanvas || c.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                eski.Add((c, c.renderMode, c.worldCamera, c.planeDistance));
                c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = cam.nearClipPlane + 0.05f + c.sortingOrder * 0.0001f;
            }
            eski.Sort((a, b) => b.Item1.sortingOrder.CompareTo(a.Item1.sortingOrder));
            for (int i = 0; i < eski.Count; i++) eski[i].Item1.planeDistance = cam.nearClipPlane + 0.02f + i * 0.01f;
            Canvas.ForceUpdateCanvases();
            var rt = new RenderTexture(w, h, 24) { antiAliasing = 2 };
            var et = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = et;
            RenderTexture.active = rt;
            var tx = new Texture2D(w, h, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, w, h), 0, 0); tx.Apply();
            RenderTexture.active = null;
            foreach (var e in eski) { e.Item1.renderMode = e.Item2; e.Item1.worldCamera = e.Item3; e.Item1.planeDistance = e.Item4; }
            System.IO.Directory.CreateDirectory(Klasor);
            System.IO.File.WriteAllBytes(Klasor + ad + ".png", tx.EncodeToPNG());
            Object.DestroyImmediate(tx); rt.Release(); Object.DestroyImmediate(rt);
            return Klasor + ad + ".png ekran=" + Screen.width + "x" + Screen.height;
        }
    }
}
