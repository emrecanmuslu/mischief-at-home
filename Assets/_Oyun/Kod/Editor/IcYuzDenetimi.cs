using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Açık kap iç yüz denetimi (2026-12-21, mobil test: "kovanın içinden duvar görünüyor"). Her FBX modeli tavan kamerasına benzer
    /// açılardan (yukarıdan 35°, 60°, 85°; 12 yön) ışınla taranır; ışının ilk çarptığı üçgen arka yüzse (tek yüzlü kabuğun içi,
    /// arka yüz kırpıldığı için görünmez) o nokta "içinden dışarısı görünüyor" sayılır. Hem modelin tamamı (dinlenme pozu) hem
    /// her parça tek başına (kapak/çekmece açılınca) ölçülür; açık kenar sayısı da yazılır. Sonuç Loglar/IcYuzDenetimi.txt.
    /// Karakterler (iskeletli) taranmaz.
    /// </summary>
    public static class IcYuzDenetimi
    {
        const string Rapor = "Loglar/IcYuzDenetimi.txt";
        static readonly string[] Atla = { "/Modeller/Anne/", "/Modeller/Baba/", "/Modeller/Cocuk/", "/Modeller/KediOreo/" };

        class Parca
        {
            public string ad; public Vector3[] v; public int[] t; public Bounds b; public int acikKenar;
            public int vurus, arka, tekVurus, tekArka;
        }

        [MenuItem("Yaramaz/Denetim/Açık kap iç yüz taraması")]
        public static void Tara() => Debug.Log(TaraYaz(null));

        /// filtre: yalnız adında bu parçalardan biri geçen modeller (null: hepsi).
        public static string TaraYaz(string[] filtre)
        {
            var yollar = AssetDatabase.FindAssets("t:Model", new[] { "Assets/_Oyun" }).Select(AssetDatabase.GUIDToAssetPath)
                .Where(p => p.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase) && !Atla.Any(a => p.Contains(a)))
                .Where(p => filtre == null || filtre.Any(f => System.IO.Path.GetFileNameWithoutExtension(p).Contains(f)))
                .OrderBy(p => p).ToList();
            var satirlar = new List<(float oran, string satir)>();
            int i = 0;
            foreach (var yol in yollar)
            {
                i++;
                if (EditorUtility.DisplayCancelableProgressBar("İç yüz denetimi", yol, i / (float)yollar.Count)) break;
                var kok = AssetDatabase.LoadAssetAtPath<GameObject>(yol); if (kok == null) continue;
                var parcalar = new List<Parca>();
                foreach (var mf in kok.GetComponentsInChildren<MeshFilter>(true))
                {
                    var m = mf.sharedMesh; if (m == null || !m.isReadable && m.vertexCount == 0) continue;
                    var mat = kok.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                    var v = m.vertices; for (int k = 0; k < v.Length; k++) v[k] = mat.MultiplyPoint3x4(v[k]);
                    var t = m.triangles; if (t.Length == 0) continue;
                    var p = new Parca { ad = mf.name, v = v, t = t };
                    p.b = new Bounds(v[0], Vector3.zero); foreach (var x in v) p.b.Encapsulate(x);
                    p.b.Expand(0.0005f);
                    p.acikKenar = AcikKenar(v, t);
                    parcalar.Add(p);
                }
                if (parcalar.Count == 0) continue;
                var tum = parcalar[0].b; foreach (var p in parcalar) tum.Encapsulate(p.b);
                int vurus = 0, arka = 0, hVurus = 0, hArka = 0;
                // her yönden (alttan dahil): yuvarlanan/devrilen fizik eşyası için yalnız bilgi
                Isinla(tum, (o, d) =>
                {
                    float en = float.MaxValue; bool bul = false, earka = false;
                    foreach (var p in parcalar)
                    {
                        if (!KutuKes(o, d, p.b, en)) continue;
                        if (Carp(o, d, p, ref en, out bool a)) { bul = true; earka = a; }
                    }
                    if (bul) { hVurus++; if (earka) hArka++; }
                }, new[] { -60f, -20f, 10f });
                Isinla(tum, (o, d) =>
                {
                    // birleşik: en yakın çarpma
                    float en = float.MaxValue; Parca ep = null; bool earka = false;
                    foreach (var p in parcalar)
                    {
                        if (!KutuKes(o, d, p.b, en)) continue;
                        if (Carp(o, d, p, ref en, out bool a)) { ep = p; earka = a; }
                    }
                    if (ep != null) { vurus++; ep.vurus++; if (earka) { arka++; ep.arka++; } }
                    // tek başına
                    foreach (var p in parcalar)
                    {
                        float e2 = float.MaxValue;
                        if (!KutuKes(o, d, p.b, e2)) continue;
                        if (Carp(o, d, p, ref e2, out bool a2)) { p.tekVurus++; if (a2) p.tekArka++; }
                    }
                }, new[] { 35f, 60f, 85f });
                float oran = vurus > 0 ? arka / (float)vurus : 0f;
                float tekEn = parcalar.Max(p => p.tekVurus > 20 ? p.tekArka / (float)p.tekVurus : 0f);
                int ucgen = parcalar.Sum(p => p.t.Length / 3);
                var sb = new StringBuilder();
                sb.Append($"{System.IO.Path.GetFileNameWithoutExtension(yol),-34} birlesik %{oran * 100f,5:0.0}  alttan %{(hVurus > 0 ? hArka * 100f / hVurus : 0f),5:0.0}  parca-en %{tekEn * 100f,5:0.0}  ucgen {ucgen}");
                foreach (var p in parcalar.OrderByDescending(p => p.tekVurus > 0 ? p.tekArka / (float)p.tekVurus : 0f).Take(4))
                {
                    if (p.tekArka == 0 && p.arka == 0) continue;
                    sb.Append($"\n      {p.ad,-22} birlesik %{(p.vurus > 0 ? p.arka * 100f / p.vurus : 0f),5:0.0} ({p.arka}/{p.vurus})  tek %{(p.tekVurus > 0 ? p.tekArka * 100f / p.tekVurus : 0f),5:0.0}  acik kenar {p.acikKenar}");
                }
                satirlar.Add((Mathf.Max(oran, tekEn * 0.5f), sb.ToString()));
            }
            EditorUtility.ClearProgressBar();
            var cikti = new StringBuilder();
            cikti.AppendLine($"Acik kap ic yuz denetimi ({System.DateTime.Now:yyyy-MM-dd HH:mm}) - {satirlar.Count} model");
            cikti.AppendLine("alttan: yandan/alttan bakis (devrilen fizik esyasi icin bilgi).");
            cikti.AppendLine("birlesik: modelin tamami, ilk carpmasi arka yuz olan isin orani (icinden disarisi gorunuyor). parca-en: tek basina en kotu parca.");
            cikti.AppendLine();
            foreach (var s in satirlar.OrderByDescending(s => s.oran)) cikti.AppendLine(s.satir);
            System.IO.Directory.CreateDirectory("Loglar");
            System.IO.File.WriteAllText(Rapor, cikti.ToString());
            return $"[IcYuz] {satirlar.Count} model tarandi, {satirlar.Count(s => s.oran > 0.02f)} model %2 ustu. Rapor: {Rapor}";
        }

        /// Işın demeti: verilen yükseklik açıları (pozitif: yukarıdan aşağı bakar) × 12 yön, her yönde 9×9 ızgara (modelin sınır küresi).
        static void Isinla(Bounds b, System.Action<Vector3, Vector3> isin, float[] yukseklikler)
        {
            float r = b.extents.magnitude; var c = b.center;
            foreach (float yuk in yukseklikler)
                for (int az = 0; az < 12; az++)
                {
                    var d = Quaternion.Euler(yuk, az * 30f, 0f) * Vector3.forward; // aşağı bakan
                    var u = Vector3.Cross(d, Vector3.up).normalized; if (u.sqrMagnitude < 0.01f) u = Vector3.right;
                    var w = Vector3.Cross(u, d).normalized;
                    for (int gx = 0; gx < 9; gx++)
                        for (int gy = 0; gy < 9; gy++)
                        {
                            float a = (gx / 8f * 2f - 1f) * r, e = (gy / 8f * 2f - 1f) * r;
                            isin(c - d * (r * 3f) + u * a + w * e, d);
                        }
                }
        }

        static bool KutuKes(Vector3 o, Vector3 d, Bounds b, float en)
        {
            var r = new Ray(o, d);
            return b.IntersectRay(r, out float t) && t < en;
        }

        /// Möller–Trumbore; arka yüz: ışın üçgenin ön yüzüne (Unity: saat yönü sarım, Cross(b-a, c-a) yönü) değil arkasına çarpar.
        static bool Carp(Vector3 o, Vector3 d, Parca p, ref float en, out bool arka)
        {
            arka = false; bool bulundu = false; var v = p.v; var t = p.t;
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]];
                Vector3 e1 = b - a, e2 = c - a, h = Vector3.Cross(d, e2);
                float det = Vector3.Dot(e1, h);
                if (det > -1e-9f && det < 1e-9f) continue;
                float f = 1f / det; var s = o - a; float uu = f * Vector3.Dot(s, h); if (uu < -1e-4f || uu > 1f + 1e-4f) continue; // kenardan sızmasın (komşu iki ön yüzün arasından arka yüze kaçan ışın)
                var q = Vector3.Cross(s, e1); float vv = f * Vector3.Dot(d, q); if (vv < -1e-4f || uu + vv > 1f + 1e-4f) continue;
                float tt = f * Vector3.Dot(e2, q);
                if (tt > 1e-5f && tt < en)
                {
                    en = tt; bulundu = true;
                    arka = Vector3.Dot(d, Vector3.Cross(e1, e2)) > 0f;
                }
            }
            return bulundu;
        }

        /// Tek üçgene ait kenar sayısı (konumla kaynaşmış köşeler; dikiş/UV ayrımı sayılmaz).
        static int AcikKenar(Vector3[] v, int[] t)
        {
            var kimlik = new Dictionary<Vector3Int, int>(); var id = new int[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                var k = new Vector3Int(Mathf.RoundToInt(v[i].x * 10000f), Mathf.RoundToInt(v[i].y * 10000f), Mathf.RoundToInt(v[i].z * 10000f));
                if (!kimlik.TryGetValue(k, out int x)) { x = kimlik.Count; kimlik[k] = x; }
                id[i] = x;
            }
            var say = new Dictionary<long, int>();
            for (int i = 0; i < t.Length; i += 3)
                for (int j = 0; j < 3; j++)
                {
                    int a = id[t[i + j]], b = id[t[i + (j + 1) % 3]]; if (a == b) continue;
                    long k = a < b ? ((long)a << 32) | (uint)b : ((long)b << 32) | (uint)a;
                    say[k] = say.TryGetValue(k, out int n) ? n + 1 : 1;
                }
            return say.Values.Count(n => n == 1);
        }
    }
}
