using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Mobilya modelinin kendi minderleri ve yastıkları (kullanıcı kuralı 2026-12-13): modelde zaten olan minder ayrıca
    /// eklenmez; modelden ayrılır ve taşınabilir eşya yapılır. KayKit modelinde minderler ayrı, birbirine bağlı üçgen
    /// kümeleridir. Küme gövdeden silinir, kendi ağıyla eşya olur; bölümde mobilyanın içindeki tam eski yerine konur.
    /// </summary>
    public static partial class SahneKurucu
    {
        /// (mobilya modeli, eşya prefab adı, küme seçici: modelin yerel uzayında kümenin sınırları)
        static readonly (string model, string ad, System.Func<Bounds, bool> sec, Color renk)[] Minderler =
        {
            ("Kanepe", "KanepeMinderiSol", b => b.size.x < 0.6f && b.center.y > 0.4f && b.center.x < 0f, new Color(0.36f, 0.66f, 0.85f)),
            ("Kanepe", "KanepeMinderiSag", b => b.size.x < 0.6f && b.center.y > 0.4f && b.center.x > 0f, new Color(0.36f, 0.66f, 0.85f)),
            ("Koltuk", "KoltukMinderi", b => b.size.x < 0.6f && b.center.y > 0.4f, new Color(0.36f, 0.66f, 0.85f)),
            ("Yatak", "YatakYastigi", b => b.size.x > 0.5f && b.size.y < 0.25f && b.size.z > 0.3f && b.center.y > 0.38f && b.center.z > 0.3f, new Color(0.95f, 0.93f, 0.88f)),
        };

        static readonly Dictionary<string, Vector3> minderTabani = new();

        static Mesh ModelAgi(string model)
        {
            var g = AssetDatabase.LoadAssetAtPath<GameObject>($"{MobilyaKlasor}/{model}.fbx");
            return g != null ? g.GetComponentInChildren<MeshFilter>().sharedMesh : null;
        }

        /// Minderin mobilya yerel uzayındaki taban ortası (bölüm yerleşimi için).
        static Vector3 MinderTabani(string ad)
        {
            if (minderTabani.TryGetValue(ad, out var t)) return t;
            foreach (var m in Minderler)
                if (m.ad == ad) { var kaynak = ModelAgi(m.model); if (kaynak != null) { KumeAl(kaynak, m.sec, out t, out _); minderTabani[ad] = t; } return t; }
            return Vector3.zero;
        }

        /// Bölüm yerleşimi: minder, mobilyanın (konum, açı) içindeki asıl yerine. 'kalk' = altına bir şey saklanınca biraz yukarıdan konur.
        static Yerlesim Minder(string ad, string kimlik, Vector3 mobilya, float aci = 0f, float kalk = 0f) => new Yerlesim
        {
            prefab = Prefab("Esya/" + ad), kimlik = kimlik,
            konum = mobilya + Quaternion.Euler(0, aci, 0) * MinderTabani(ad) + Vector3.up * kalk, aci = aci,
        };

        /// Mobilya gövdesinden kendi minderlerini siler (ağ ayrı varlık olarak kaydedilir). Minder yoksa dokunmaz.
        static void MinderleriSil(Transform modelKok, string model)
        {
            var secenler = new List<System.Func<Bounds, bool>>();
            foreach (var m in Minderler) if (m.model == model) secenler.Add(m.sec);
            if (secenler.Count == 0 || modelKok == null) return;
            var mf = modelKok.GetComponentInChildren<MeshFilter>(); if (mf == null) return;
            var yeni = KumeSil(mf.sharedMesh, b => secenler.Exists(s => s(b)));
            yeni.name = model + "_minderiz";
            string yol = $"{MobilyaKlasor}/{yeni.name}.asset";
            AssetDatabase.DeleteAsset(yol); AssetDatabase.CreateAsset(yeni, yol);
            mf.sharedMesh = yeni;
            if (mf.TryGetComponent<MeshCollider>(out var mc)) mc.sharedMesh = yeni;
        }

        static void MinderleriKur()
        {
            minderTabani.Clear();
            foreach (var m in Minderler)
            {
                var kaynak = ModelAgi(m.model); if (kaynak == null) continue;
                var ag = KumeAl(kaynak, m.sec, out var taban, out var boyut);
                minderTabani[m.ad] = taban;
                ag.name = m.ad;
                string yol = $"{MobilyaKlasor}/{m.ad}.asset";
                AssetDatabase.DeleteAsset(yol); AssetDatabase.CreateAsset(ag, yol);

                var k = new GameObject(m.ad).transform;
                var g = new GameObject("Model"); g.transform.SetParent(k, false);
                g.AddComponent<MeshFilter>().sharedMesh = ag;
                g.AddComponent<MeshRenderer>().sharedMaterial = KayKitMalzeme();
                // çarpıştırıcı biraz küçük: mindere yaslanan kanepe arkalığına başta gömülüp sıçramasın
                var col = k.gameObject.AddComponent<BoxCollider>();
                col.center = new Vector3(0, boyut.y * 0.5f, 0); col.size = new Vector3(boyut.x * 0.88f, boyut.y * 0.9f, boyut.z * 0.88f);
                col.sharedMaterial = FizikMalzemesi("Kumas", 0.05f, 0.9f);
                var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = col.center;
                tut.radius = Mathf.Max(0.18f, Mathf.Max(boyut.x, boyut.z) * 0.55f);
                Govde(k, m.model == "Yatak" ? 0.45f : 0.3f);
                var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "yastik";
                s.yaricap = Mathf.Max(boyut.x, boyut.z) * 0.5f; s.boy = boyut.y; s.izBoyu = Mathf.Max(boyut.x, boyut.z) * 0.8f; s.kaldirma = 0.06f;
                s.parcaRengi = m.renk; s.yerindeSabit = true; // modeldeki gibi yaslanık durur, tutulana dek kaymaz
                Kaydet(k, "Esya/" + m.ad);
            }
        }

        /// Ağdaki seçilen bağlı üçgen kümelerinden yeni ağ: köşeler sıkıştırılır, taban ortası (x,z ortası, en alt y) sıfıra taşınır.
        static Mesh KumeAl(Mesh kaynak, System.Func<Bounds, bool> sec, out Vector3 taban, out Vector3 boyut)
        {
            var v = kaynak.vertices; var t = kaynak.triangles; var n = kaynak.normals; var uv = kaynak.uv;
            var anahtar = new Dictionary<Vector3Int, int>(); var no = new int[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                var q = Vector3Int.RoundToInt(v[i] * 10000f);
                if (!anahtar.TryGetValue(q, out int x)) { x = anahtar.Count; anahtar[q] = x; }
                no[i] = x;
            }
            var ata = new int[anahtar.Count]; for (int i = 0; i < ata.Length; i++) ata[i] = i;
            int Bul(int x) { while (ata[x] != x) { ata[x] = ata[ata[x]]; x = ata[x]; } return x; }
            for (int i = 0; i < t.Length; i += 3) { int a = Bul(no[t[i]]); ata[Bul(no[t[i + 1]])] = a; ata[Bul(no[t[i + 2]])] = a; }
            var kutular = new Dictionary<int, Bounds>();
            for (int i = 0; i < t.Length; i += 3)
            {
                int g = Bul(no[t[i]]);
                var b = kutular.TryGetValue(g, out var o) ? o : new Bounds(v[t[i]], Vector3.zero);
                b.Encapsulate(v[t[i]]); b.Encapsulate(v[t[i + 1]]); b.Encapsulate(v[t[i + 2]]); kutular[g] = b;
            }
            var eslem = new Dictionary<int, int>(); var yv = new List<Vector3>(); var yn = new List<Vector3>(); var yu = new List<Vector2>(); var yt = new List<int>();
            bool ilk = true; var sinir = new Bounds();
            for (int i = 0; i < t.Length; i += 3)
            {
                if (!sec(kutular[Bul(no[t[i]])])) continue;
                for (int j = 0; j < 3; j++)
                {
                    int e = t[i + j];
                    if (!eslem.TryGetValue(e, out int y))
                    {
                        y = yv.Count; eslem[e] = y; yv.Add(v[e]);
                        if (n.Length == v.Length) yn.Add(n[e]);
                        if (uv.Length == v.Length) yu.Add(uv[e]);
                        if (ilk) { sinir = new Bounds(v[e], Vector3.zero); ilk = false; } else sinir.Encapsulate(v[e]);
                    }
                    yt.Add(y);
                }
            }
            taban = new Vector3(sinir.center.x, sinir.min.y, sinir.center.z); boyut = sinir.size;
            for (int i = 0; i < yv.Count; i++) yv[i] -= taban;
            var m = new Mesh();
            m.SetVertices(yv); if (yn.Count == yv.Count) m.SetNormals(yn); if (yu.Count == yv.Count) m.SetUVs(0, yu);
            m.SetTriangles(yt, 0); m.RecalculateBounds();
            if (yn.Count != yv.Count) m.RecalculateNormals();
            return m;
        }
    }
}
