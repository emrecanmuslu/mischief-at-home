using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Akışla dolan kabın suyu (2026-12-29, kullanıcı bulgusu S62: hortum şişme havuzu bir anda dolduruyordu, içindeki su da hiç
    /// yükselmiyordu). Kabın "Taban" parçasının ağı saydam mavi su gövdesi olarak kopyalanır (kabın biçimini alır, içine taşmaz);
    /// akış tuttukça (AkisHedefi.Ilerledi) su seviyesi yükselir, akış çekilince inmez. Bitince tam dolu. Update yok: yalnız akış
    /// hedefe değerken çağrılır. Yerleşim durumunda "suSeviye=1" ile eklenir (AkisHedefi.BaslangicDurumu).
    /// </summary>
    public class HavuzSuyu : MonoBehaviour
    {
        [Tooltip("Tam dolunca suyun yüksekliği (m)")] public float enYuksek = 0.2f;
        Transform su; MeshRenderer suR; float seviye, tabanBoy = 0.03f, tabanY;
        static readonly Color SuRengi = new(0.48f, 0.74f, 0.92f, 0.72f);

        public void Kur(AkisHedefi h)
        {
            Transform taban = null;
            foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == "Taban") { taban = t; break; }
            if (taban == null || !taban.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null) return;
            var g = new GameObject("Su"); su = g.transform; su.SetParent(taban.parent, false);
            su.localPosition = taban.localPosition + Vector3.up * 0.004f; su.localRotation = taban.localRotation;
            var ls = taban.localScale; su.localScale = new Vector3(ls.x * 0.97f, ls.y, ls.z * 0.97f);
            g.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
            suR = g.AddComponent<MeshRenderer>();
            var ay = ArayuzAyarlari.Ornek;
            if (ay != null) suR.sharedMaterial = ay.plastikSaydam != null ? ay.plastikSaydam : ay.duzRenk;
            suR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; suR.receiveShadows = false;
            Parca.CanliBoya(suR, SuRengi);
            var b = mf.sharedMesh.bounds; tabanBoy = Mathf.Max(0.005f, b.size.y * ls.y); tabanY = ls.y;
            suR.enabled = false;
            h.Ilerledi += Ilerle;
        }

        void Ilerle(float p)
        {
            if (su == null || p <= seviye) return;
            seviye = p;
            if (!suR.enabled) suR.enabled = true;
            float boy = Mathf.Lerp(tabanBoy * 1.1f, enYuksek, seviye);
            var s = su.localScale; su.localScale = new Vector3(s.x, tabanY * boy / tabanBoy, s.z);
        }
    }
}
