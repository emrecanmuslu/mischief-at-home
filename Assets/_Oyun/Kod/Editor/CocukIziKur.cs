using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// Çocuğun kaza izi ağını pişirir (2026-12-16): çocuk ağının kopyası, tek alt ağ; bölge maskeleri tepe rengine ve uv3'e
    /// (bkz. Resources/Karakter/CocukIzi.shader). Bağ pozunda: yükseklik Z, yüz -Y yönünde. Çıktı: Resources/Karakter/CocukIzMesh.asset
    public static class CocukIziKur
    {
        [MenuItem("Yaramaz/Kur/Çocuk kaza izi ağı")]
        public static void Kur()
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Oyun/Prefablar/Karakter/Cocuk.prefab");
            var smr = p.GetComponentInChildren<SkinnedMeshRenderer>(true);
            var kaynak = smr.sharedMesh;
            var v = kaynak.vertices; var n = kaynak.normals; var bw = kaynak.boneWeights;
            var kemik = smr.bones;

            int Bul(string ad) { for (int i = 0; i < kemik.Length; i++) if (kemik[i].name == ad) return i; return -1; }
            var bp = kaynak.bindposes;
            Vector3 Kemik(string ad) { int i = Bul(ad); return i < 0 ? Vector3.zero : (Vector3)bp[i].inverse.GetColumn(3); }
            var bas = Kemik("Head");

            // her tepenin baskın kemik bölgesi
            int sacAlt = -1; for (int k = 0; k < kaynak.subMeshCount; k++) { var sm = kaynak.GetSubMesh(k); if (smr.sharedMaterials[k].name.EndsWith("lambert2")) sacAlt = k; }
            var sacMi = new bool[v.Length];
            if (sacAlt >= 0) foreach (var i in kaynak.GetIndices(sacAlt)) sacMi[i] = true;

            // göz merkezleri (göz alt ağları 3 ve 4): çevresi temiz kalır (unlu yüzde "rakun" gözler)
            var gozler = new System.Collections.Generic.List<Vector3>();
            foreach (int k in new[] { 3, 4 })
            {
                if (k >= kaynak.subMeshCount) continue;
                var ix = kaynak.GetIndices(k); if (ix.Length == 0) continue;
                // iki göz aynı alt ağda olabilir: x işaretine göre ayır
                Vector3 sol = Vector3.zero, sag = Vector3.zero; int ns = 0, nr = 0;
                foreach (var i in ix) { if (v[i].x < 0f) { sol += v[i]; ns++; } else { sag += v[i]; nr++; } }
                if (ns > 0) gozler.Add(sol / ns); if (nr > 0) gozler.Add(sag / nr);
            }
            var renk = new Color[v.Length]; var uv3 = new Vector4[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                string ad = KemikAdi(kemik, bw[i]);
                bool basta = ad.StartsWith("Head") || ad.StartsWith("head") || ad.StartsWith("jaw") || ad.StartsWith("hair") || ad.StartsWith("Neck") || ad.StartsWith("Face") || ad.StartsWith("tougne") || ad.StartsWith("Lower");
                bool el = ad.Contains("Hand") || ad.Contains("ForeArm") || ad.StartsWith("Cup") || ad.Contains("Cuff");
                bool bacak = ad.Contains("Leg") || ad.Contains("Foot") || ad.Contains("Toe") || ad.StartsWith("DK") || ad.Contains("pants") || ad.Contains("shorts") || ad.StartsWith("locator");
                float yuz = 0f, sac = 0f;
                if (basta)
                {
                    if (sacMi[i]) sac = 1f;
                    else
                    {
                        // yüz: başın önü (-Y), çene ile alın arası; arkası ve tepesi saç sayılır
                        float on = Mathf.InverseLerp(0.01f, -0.06f, v[i].y - bas.y);
                        float boy = v[i].z - bas.z;
                        yuz = on * Mathf.InverseLerp(-0.07f, -0.03f, boy) * Mathf.InverseLerp(0.16f, 0.11f, boy);
                        sac = Mathf.Clamp01(1f - on) * Mathf.InverseLerp(0.02f, 0.08f, boy);
                    }
                }
                foreach (var g in gozler) yuz *= Mathf.InverseLerp(0.022f, 0.034f, Vector2.Distance(new Vector2(v[i].x, v[i].z), new Vector2(g.x, g.z)) );
                float govde = (!basta && !el && !bacak) ? 1f : 0f;
                float ust = Mathf.Clamp01(n[i].z); // bağ pozunda Z yukarı
                renk[i] = new Color(yuz, sac, el ? 1f : 0f, bacak ? 1f : 0f);
                uv3[i] = new Vector4(Gurultu(v[i] * 95f) * 0.6f + Gurultu(v[i] * 40f + Vector3.one * 3.1f) * 0.4f, Gurultu(v[i] * 22f + Vector3.one * 7.3f), govde, ust);
            }

            var m = new Mesh { name = "CocukIzMesh", indexFormat = kaynak.indexFormat };
            m.vertices = v; m.normals = n; m.boneWeights = bw; m.bindposes = kaynak.bindposes;
            m.colors = renk; m.SetUVs(2, uv3);
            var tum = new System.Collections.Generic.List<int>();
            for (int k = 0; k < kaynak.subMeshCount; k++) if (k == 0 || k == 1 || k == 11) tum.AddRange(kaynak.GetIndices(k)); // yalnız ten, giysi, saç (göz, diş, kaş, kirpik dışarıda)
            m.subMeshCount = 1; m.SetTriangles(tum, 0);
            m.bounds = kaynak.bounds;
            m = Sadele(m, SadeLod, SadeSisir); // performans paketi 3 (2026-12-21): 13.108 → ~6.400 üçgen (saç tam kalır), sıkı tepe biçimi
            const string yol = "Assets/_Oyun/Resources/Karakter/CocukIzMesh.asset";
            var eski = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
            if (eski != null) { EditorUtility.CopySerialized(m, eski); EditorUtility.SetDirty(eski); }
            else AssetDatabase.CreateAsset(m, yol);
            AssetDatabase.SaveAssets();
            Debug.Log("CocukIzMesh pişirildi: " + v.Length + " tepe, göz " + gozler.Count);
        }

        // Sadeleştirme (performans paketi 3, 2026-12-21): Unity'nin ağ LOD üreticisiyle (tepe seçen sadeleştirme, yeni tepe üretmez)
        // istenen kademe alınır, kullanılmayan tepeler atılır. Sadeleşen yüzey çocuğun ağının biraz içine düşebildiği için tepeler
        // normalleri yönünde hafifçe şişirilir (iz katmanı çocuğun üstünde kalır). Renk 8 bit, uv3 16 bit (görünüş aynı, bellek yarı).
        public const int SadeLod = 4; public const float SadeSisir = 0.004f;
        public static Mesh Sadele(Mesh kaynak, int lod, float sisir)
        {
            // saç (ince kartlar; renk.g > 0,5 olan tepeye değen üçgenler) sadeleşince delik kalıyordu: saç ve yüz tam çözünürlükte kalır, yalnız gövde teni+giysi sadeleşir
            var kc = kaynak.colors; var tumIx = kaynak.GetTriangles(0);
            var govde = new System.Collections.Generic.List<int>(); var sac = new System.Collections.Generic.List<int>();
            for (int i = 0; i < tumIx.Length; i += 3)
            {
                // yüz de tam kalır (2027-01-01, S84 unlu yüz): sadeleşince göz boşluklarını kapatan üçgenler unu gözün üstüne film gibi seriyordu
                bool Tam(Color c) => c.g > 0.5f || c.r > 0.01f;
                bool s = Tam(kc[tumIx[i]]) || Tam(kc[tumIx[i + 1]]) || Tam(kc[tumIx[i + 2]]);
                var l = s ? sac : govde; l.Add(tumIx[i]); l.Add(tumIx[i + 1]); l.Add(tumIx[i + 2]);
            }
            var gecici = Object.Instantiate(kaynak);
            gecici.subMeshCount = 1; gecici.SetTriangles(govde, 0);
            MeshLodUtility.GenerateMeshLods(gecici, lod + 1);
            var aralik = gecici.GetLod(0, Mathf.Min(lod, gecici.lodCount - 1));
            int[] ix;
            using (var veri = Mesh.AcquireReadOnlyMeshData(gecici))
            {
                ix = new int[aralik.indexCount + sac.Count];
                if (gecici.indexFormat == UnityEngine.Rendering.IndexFormat.UInt16) { var d = veri[0].GetIndexData<ushort>(); for (int i = 0; i < aralik.indexCount; i++) ix[i] = d[(int)aralik.indexStart + i]; }
                else { var d = veri[0].GetIndexData<int>(); for (int i = 0; i < aralik.indexCount; i++) ix[i] = d[(int)aralik.indexStart + i]; }
            }
            for (int i = 0; i < sac.Count; i++) ix[aralik.indexCount + i] = sac[i];
            Object.DestroyImmediate(gecici);
            var v = kaynak.vertices; var n = kaynak.normals; var c = kaynak.colors; var bw = kaynak.boneWeights;
            var u3 = new System.Collections.Generic.List<Vector4>(); kaynak.GetUVs(2, u3);
            var yeniNo = new int[v.Length]; for (int i = 0; i < yeniNo.Length; i++) yeniNo[i] = -1;
            var nv = new System.Collections.Generic.List<Vector3>(); var nn = new System.Collections.Generic.List<Vector3>(); var nc = new System.Collections.Generic.List<Color>();
            var nu = new System.Collections.Generic.List<Vector4>(); var nb = new System.Collections.Generic.List<BoneWeight>();
            for (int i = 0; i < ix.Length; i++)
            {
                int k = ix[i];
                if (yeniNo[k] < 0) { yeniNo[k] = nv.Count; nv.Add(v[k] + n[k] * sisir); nn.Add(n[k]); nc.Add(c[k]); nu.Add(u3[k]); nb.Add(bw[k]); }
                ix[i] = yeniNo[k];
            }
            var m = new Mesh { name = kaynak.name, indexFormat = nv.Count > 65535 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(nv); m.SetNormals(nn); m.SetColors(nc); m.SetUVs(2, nu); m.boneWeights = nb.ToArray(); m.bindposes = kaynak.bindposes;
            m.SetTriangles(ix, 0);
            m.SetVertexBufferParams(nv.Count,
                new UnityEngine.Rendering.VertexAttributeDescriptor(UnityEngine.Rendering.VertexAttribute.Position),
                new UnityEngine.Rendering.VertexAttributeDescriptor(UnityEngine.Rendering.VertexAttribute.Normal),
                new UnityEngine.Rendering.VertexAttributeDescriptor(UnityEngine.Rendering.VertexAttribute.Color, UnityEngine.Rendering.VertexAttributeFormat.UNorm8, 4, 1),
                new UnityEngine.Rendering.VertexAttributeDescriptor(UnityEngine.Rendering.VertexAttribute.TexCoord2, UnityEngine.Rendering.VertexAttributeFormat.Float16, 4, 1),
                new UnityEngine.Rendering.VertexAttributeDescriptor(UnityEngine.Rendering.VertexAttribute.BlendWeight, UnityEngine.Rendering.VertexAttributeFormat.Float32, 4, 2),
                new UnityEngine.Rendering.VertexAttributeDescriptor(UnityEngine.Rendering.VertexAttribute.BlendIndices, UnityEngine.Rendering.VertexAttributeFormat.UInt32, 4, 2)); // deri: konum+normal akış 0, öbürleri 1, ağırlık 2 (GPU deri kuralı)
            m.bounds = kaynak.bounds;
            return m;
        }

        static string KemikAdi(Transform[] k, BoneWeight w)
        {
            int i = w.boneIndex0; float a = w.weight0;
            if (w.weight1 > a) { i = w.boneIndex1; a = w.weight1; }
            if (w.weight2 > a) { i = w.boneIndex2; a = w.weight2; }
            if (w.weight3 > a) { i = w.boneIndex3; }
            return i >= 0 && i < k.Length && k[i] != null ? k[i].name : "";
        }

        // değer gürültüsü (3B), 0..1
        static float Gurultu(Vector3 p)
        {
            var i = new Vector3(Mathf.Floor(p.x), Mathf.Floor(p.y), Mathf.Floor(p.z)); var f = p - i;
            f = new Vector3(f.x * f.x * (3 - 2 * f.x), f.y * f.y * (3 - 2 * f.y), f.z * f.z * (3 - 2 * f.z));
            float H(float x, float y, float z) { float h = Mathf.Sin(x * 127.1f + y * 311.7f + z * 74.7f) * 43758.5453f; return h - Mathf.Floor(h); }
            float a = Mathf.Lerp(H(i.x, i.y, i.z), H(i.x + 1, i.y, i.z), f.x), b = Mathf.Lerp(H(i.x, i.y + 1, i.z), H(i.x + 1, i.y + 1, i.z), f.x);
            float c = Mathf.Lerp(H(i.x, i.y, i.z + 1), H(i.x + 1, i.y, i.z + 1), f.x), d = Mathf.Lerp(H(i.x, i.y + 1, i.z + 1), H(i.x + 1, i.y + 1, i.z + 1), f.x);
            return Mathf.Lerp(Mathf.Lerp(a, b, f.y), Mathf.Lerp(c, d, f.y), f.z);
        }
    }
}
