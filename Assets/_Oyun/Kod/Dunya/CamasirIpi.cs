using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çamaşır ipi (TestFlight, 2026-12-27, Seviye 32 "Yağmur Geliyor"): ipteki gömlek, elbise, mendil, çorap süs olarak duruyordu;
    /// oyuncu çarşafı toplayınca öbürlerinin de toplanması gerektiğini sanıyor, alamıyordu. Bölüm yerleşiminde durum "bos" verilirse
    /// süs çamaşırlar ve mandalları gizlenir: ipte yalnız bölümün eşyası (çarşaf) kalır. Update yok.
    /// </summary>
    public class CamasirIpi : MonoBehaviour, IBaslangicDurumu
    {
        static readonly string[] Susler = { "Gomlek", "GomlekYaka", "Elbise", "Mendil", "Corap", "MandalMavi", "MandalSari" };
        /// Sahnedeki çamaşır ipleri (çarşaf en yakınını bulur; Find yok).
        public static readonly System.Collections.Generic.List<CamasirIpi> Hepsi = new();
        void OnEnable() => Hepsi.Add(this);
        void OnDisable() => Hepsi.Remove(this);

        /// İki ipin birleşik görseli (model "Ip").
        public Renderer IpGorseli { get { var m = transform.Find("Model/Ip"); return m != null ? m.GetComponent<Renderer>() : null; } }
        bool kesildi;

        /// Makasla kesildi (Sv64, 2026-12-28): iki ipin birleşik ağı gizlenir, yerine iki ince ip kurulur; noktaya yakın olan kesim
        /// yerinden ikiye ayrılır, iki parçası direklerden aşağı sarkar (sönümlü salınım). Öbür ip yerinde kalır.
        public void Kes(Vector3 nokta)
        {
            var g = IpGorseli; if (kesildi || g == null) return;
            kesildi = true;
            var mat = g.sharedMaterial; var renk = new Color(0.92f, 0.90f, 0.85f);
            if (mat != null && mat.HasProperty("_BaseColor")) renk = mat.GetColor("_BaseColor");
            g.gameObject.SetActive(false);
            // ip uçları: kökün "Ip" boş nesneleri (x = ±0,14; y 1,79; z -1..1)
            Transform kesilen = null; float enD = float.MaxValue;
            var ipler = new System.Collections.Generic.List<Transform>();
            foreach (Transform c in transform) if (c.name == "Ip") ipler.Add(c);
            foreach (var c in ipler)
            {
                var a = c.TransformPoint(0, 0, -1f); var b = c.TransformPoint(0, 0, 1f);
                var p = a + Vector3.Project(nokta - a, b - a); float d = (p - nokta).sqrMagnitude;
                if (d < enD) { enD = d; kesilen = c; }
            }
            foreach (var c in ipler)
            {
                var a = c.TransformPoint(0, 0, -1f); var b = c.TransformPoint(0, 0, 1f);
                if (c != kesilen) { KesimSonucu.Ip(transform, a, b, 0.009f, mat, renk, g.gameObject.layer); continue; }
                float t = Mathf.Clamp(Vector3.Dot(nokta - a, b - a) / (b - a).sqrMagnitude, 0.15f, 0.85f);
                var k = Vector3.Lerp(a, b, t);
                var ma = KesimSonucu.Ip(transform, a, k, 0.009f, mat, renk, g.gameObject.layer);
                var mb = KesimSonucu.Ip(transform, b, k, 0.009f, mat, renk, g.gameObject.layer);
                KesimSonucu.Sarkit(ma, k, Vector3.down + (a - k).normalized * 0.08f, 1.1f);
                KesimSonucu.Sarkit(mb, k, Vector3.down + (b - k).normalized * 0.08f, 1.1f, 0.05f);
                Ses.Cal3B(Ses.Tur.Sur, k, 0.6f, 0.8f, 8f);
            }
        }

        public void BaslangicDurumu(string durum)
        {
            if (durum != "bos") return;
            var model = transform.Find("Model"); if (model == null) return;
            foreach (var ad in Susler) { var t = model.Find(ad); if (t != null) t.gameObject.SetActive(false); }
        }
    }
}
