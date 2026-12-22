using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Çocuğun gözleri (mobil test 3, 2026-12-22; kullanıcı: "pörtlek, bu hali korkunç"). Modelde göz kapağı, karışım şekli
    /// ve göz kemiği yok; göz küreleri baş kemiğine bağlı tam küreler. Bu yüzden Blender'a gidip iskeleti bozmadan ağın kopyası
    /// burada pişirilir: göz küresi biraz içeri, iris biraz iri; deri renginde üst (ve ince alt) göz kapağı eklenir, kirpik
    /// kapağın kenarına iner; "Kirp" karışım şekli kapağı kapatır (GozKirpma sürer). Bağ pozunda: yükseklik Z, yüz -Y.
    /// Kapak, derideki göz deliğinin kenarından (sınır kenarlar) çıkarılır: kenarın üstünde derinin altına girer, yalnız
    /// açıklıkta görünür. Çıktı: Modeller/Cocuk/Cocuk_GovdeGoz.asset (prefab kurulurken ağa takılır).
    /// </summary>
    public static partial class SahneKurucu
    {
        public class GozAyari
        {
            public float ustKapak = 0.2f;   // üst kapağın açıklığı örttüğü pay (açıklık yüksekliğine oranı)
            public float altKapak = 0.08f;   // alt kapak payı
            public float geri = 0.0015f;     // göz küresi göz yuvasına doğru (m)
            public float olcek = 0.98f;     // göz küresi ölçeği
            public float iris = 1.18f;       // iris büyütme (doku koordinatı)
            public float kapakYaricap = 1.045f; // kapak küresi / göz küresi
        }
        public static GozAyari GozVarsayilan = new();
        const string GozAgiYolu = CocukKlasor + "/Cocuk_GovdeGoz.asset";

        /// Prefab kurulurken: ağın göz kapaklı kopyasını pişirir, takar, kırpma bileşenini ekler.
        /// Kaynak her zaman FBX'teki özgün ağdır: takılı ağ zaten pişmiş göz ağıysa (Cocuk_GovdeGoz.asset) FBX'teki aynı adlı ağ
        /// alınır. (Görsel denetim 2026-12-22: Unity ana nesnenin adını dosya adına çevirdiği için "_Goz" ad denetimi kaçıyordu;
        /// pişmiş ağ ikinci kez pişmiş, iki kat kapak, iki kat geri itilmiş göz ve %39 iri iris → uykulu/katmanlı bakış.)
        static void CocukGozuTak(SkinnedMeshRenderer smr)
        {
            if (smr == null) return;
            var kaynak = CocukOzgunAg(smr.sharedMesh);
            if (kaynak == null) { Debug.LogWarning("Göz ağı: FBX'teki özgün çocuk ağı bulunamadı"); return; }
            foreach (var eski in smr.GetComponents<GozKirpma>()) Object.DestroyImmediate(eski);
            var ag = CocukGozAgi(kaynak, smr.sharedMaterials, GozVarsayilan, GozAgiYolu);
            if (ag == null) return;
            smr.sharedMesh = ag;
            var k = smr.gameObject.AddComponent<GozKirpma>();
            k.ag = smr; k.sekil = ag.GetBlendShapeIndex("Kirp");
        }

        /// Takılı ağın FBX'teki özgün hali (göz ağı değilse kendisi).
        static Mesh CocukOzgunAg(Mesh m)
        {
            if (m == null) return null;
            if (AssetDatabase.GetAssetPath(m) != GozAgiYolu) return m;
            Mesh tek = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(CocukKlasor + "/Cocuk.fbx"))
                if (o is Mesh f && f.subMeshCount == m.subMeshCount) { if (f.name == "Cocuk_Govde") return f; tek ??= f; }
            return tek;
        }

        /// Var olan çocuk prefabına göz kapaklarını takar (tam yeniden kurmadan; CocukModeli de aynı adımı yapar).
        [MenuItem("Yaramaz/Kur/Çocuk göz kapakları")]
        public static void CocukGozKapaklari()
        {
            string yol = PrefabKok + "/Karakter/Cocuk.prefab";
            CocukMalzeme("lambert6"); // göz akı rengi
            var kok = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                var smr = kok.GetComponentInChildren<SkinnedMeshRenderer>(true);
                CocukGozuTak(smr);
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        static float Az(Vector3 d) => Mathf.Atan2(d.x, -d.y) * Mathf.Rad2Deg;
        static float El(Vector3 d) => Mathf.Atan2(d.z, new Vector2(d.x, d.y).magnitude) * Mathf.Rad2Deg;
        static Vector3 Kure(float r, float az, float el)
        {
            float a = az * Mathf.Deg2Rad, e = el * Mathf.Deg2Rad;
            return new Vector3(r * Mathf.Cos(e) * Mathf.Sin(a), -r * Mathf.Cos(e) * Mathf.Cos(a), r * Mathf.Sin(e));
        }

        /// Açıya göre parçalı doğrusal eğri (göz açıklığının üst/alt kenarı).
        class Egri
        {
            readonly List<(float az, float el, Vector2 uv, BoneWeight bw)> n = new();
            public void Ekle(float az, float el, Vector2 uv, BoneWeight bw) => n.Add((az, el, uv, bw));
            /// Açıya göre sıralar; 5 derecelik dilimlerde açıklığa en yakın tepeyi tutar (üst kenarda en alçak, alt kenarda en yüksek).
            public void Sirala(bool ust)
            {
                n.Sort((a, b) => a.az.CompareTo(b.az));
                var d = new List<(float az, float el, Vector2 uv, BoneWeight bw)>();
                foreach (var x in n)
                {
                    if (d.Count > 0 && x.az - d[d.Count - 1].az < 5f)
                    {
                        var o = d[d.Count - 1];
                        if (ust ? x.el < o.el : x.el > o.el) d[d.Count - 1] = (o.az, x.el, x.uv, x.bw);
                        continue;
                    }
                    d.Add(x);
                }
                n.Clear(); n.AddRange(d);
            }
            public int Sayi => n.Count;
            int Bul(float az, out float t)
            {
                if (az <= n[0].az) { t = 0; return 0; }
                for (int i = 0; i < n.Count - 1; i++) if (az <= n[i + 1].az) { t = Mathf.InverseLerp(n[i].az, n[i + 1].az, az); return i; }
                t = 1; return n.Count - 2;
            }
            public float El(float az) { int i = Bul(az, out var t); return n.Count == 1 ? n[0].el : Mathf.Lerp(n[i].el, n[i + 1].el, t); }
            public Vector2 Uv(float az) { int i = Bul(az, out var t); return n.Count == 1 ? n[0].uv : Vector2.Lerp(n[i].uv, n[i + 1].uv, t); }
            public BoneWeight Bw(float az) { int i = Bul(az, out var t); return t < 0.5f || n.Count == 1 ? n[i].bw : n[i + 1].bw; }
        }

        public static Mesh CocukGozAgi(Mesh kaynak, Material[] mal, GozAyari a, string yol)
        {
            int Alt(string son) { for (int k = 0; k < mal.Length; k++) if (mal[k] != null && mal[k].name.EndsWith(son)) return k; return -1; }
            int deri = Alt("lambert3"), goz = Alt("lambert6"), kornea = Alt("lambert4"), parilti = Alt("lambert5"), kirpik = Alt("lambert7");
            if (deri < 0 || goz < 0) { Debug.LogWarning("Göz ağı: alt ağlar bulunamadı"); return null; }

            var v = new List<Vector3>(kaynak.vertices); var nr = new List<Vector3>(kaynak.normals);
            var tg = new List<Vector4>(kaynak.tangents); var uv = new List<Vector2>(kaynak.uv);
            var bw = new List<BoneWeight>(kaynak.boneWeights);
            bool tgVar = tg.Count == v.Count;
            int ilkSayi = v.Count;

            HashSet<int> Kume(int alt) { var s = new HashSet<int>(); if (alt >= 0) foreach (var i in kaynak.GetIndices(alt)) s.Add(i); return s; }
            var gozV = Kume(goz); var korV = Kume(kornea); var parV = Kume(parilti); var kirV = Kume(kirpik);

            // göz merkezleri ve yarıçap (iki göz aynı alt ağda: x işaretine göre)
            var merkez = new Vector3[2]; float R = 0;
            for (int s = 0; s < 2; s++)
            {
                var b = new Bounds(); bool ilk = true;
                foreach (var i in gozV) if ((v[i].x < 0) == (s == 0)) { if (ilk) { b = new Bounds(v[i], Vector3.zero); ilk = false; } else b.Encapsulate(v[i]); }
                merkez[s] = b.center; R += (b.extents.x + b.extents.y + b.extents.z) / 6f;
            }
            int Yan(Vector3 p) => p.x < 0 ? 0 : 1;

            // deri: göz açıklığının kenarı = göz küresine değen deri tepeleri (deri yuvaya içeri kıvrılır; delik arkada, sınır kenarı işe yaramaz)
            var deriIx = kaynak.GetIndices(deri);
            var kenarV = new HashSet<int>[] { new(), new() };
            foreach (var i in deriIx)
            {
                int s = Yan(v[i]); var d = v[i] - merkez[s];
                if (d.y < 0 && d.magnitude > R * 0.985f && d.magnitude < R * 1.09f && Mathf.Abs(Az(d)) < 85f) kenarV[s].Add(i);
            }

            // yeni ağ verisi
            var yeniUcgen = new List<int>(deriIx);
            var kirpOnce = new Dictionary<int, float>(); // kirpik tepesi -> açıklık oranı başına kayma (derece/oran)
            var sekilKare = 4;
            var delta = new Vector3[sekilKare][]; var deltaN = new Vector3[sekilKare][];
            var kapakTepe = new List<(int i, int s, float az, float elBas, float r, bool ust, int satir)>();
            var egriUst = new Egri[2]; var egriAlt = new Egri[2];
            var koseSol = new float[2]; var koseSag = new float[2];

            for (int s = 0; s < 2; s++)
            {
                var c = merkez[s];
                // köşeler: en küçük ve en büyük açı; orta çizginin üstü üst kenar, altı alt kenar
                float azMin = 999, azMax = -999, elMin = 0, elMax = 0;
                foreach (var i in kenarV[s]) { var d = v[i] - c; float az = Az(d); if (az < azMin) { azMin = az; elMin = El(d); } if (az > azMax) { azMax = az; elMax = El(d); } }
                koseSol[s] = azMin; koseSag[s] = azMax;
                var ust = new Egri(); var alt = new Egri();
                foreach (var i in kenarV[s])
                {
                    var d = v[i] - c; float az = Az(d), el = El(d);
                    float orta = Mathf.Lerp(elMin, elMax, Mathf.InverseLerp(azMin, azMax, az));
                    if (el >= orta) ust.Ekle(az, el, uv[i], bw[i]);
                    if (el <= orta) alt.Ekle(az, el, uv[i], bw[i]);
                }
                ust.Sirala(true); alt.Sirala(false);
                egriUst[s] = ust; egriAlt[s] = alt;
                if (ust.Sayi < 2 || alt.Sayi < 2) { Debug.LogWarning($"Göz ağı: göz {s} kenarı bulunamadı ({ust.Sayi}/{alt.Sayi})"); return null; }
            }

            // göz küresi: biraz içeri ve küçük; iris biraz iri (düz izdüşüm dokusu, merkez 0,5)
            for (int i = 0; i < ilkSayi; i++)
            {
                bool g = gozV.Contains(i), k = korV.Contains(i), p = parV.Contains(i);
                if (!g && !k && !p) continue;
                var c = merkez[Yan(v[i])];
                v[i] = c + (v[i] - c) * a.olcek + new Vector3(0, a.geri, 0);
                if (g) uv[i] = new Vector2(0.5f, 0.5f) + (uv[i] - new Vector2(0.5f, 0.5f)) / a.iris;
            }

            // kapak kenarı: açıklık payına göre (f=0 açık kenar, f=1 kapalı)
            float UstKenar(int s, float az, float f)
            {
                float u = egriUst[s].El(az), l = egriAlt[s].El(az), acik = Mathf.Max(0, u - l);
                float altKenar = l + a.altKapak * acik;
                float kapali = altKenar - 2.5f;
                return Mathf.Lerp(u - a.ustKapak * acik, kapali, f);
            }
            float[] kareF = { 0.25f, 0.5f, 0.75f, 1f };
            float Rk = R * a.kapakYaricap;

            int sutun = 22, satir = 7;
            for (int s = 0; s < 2; s++)
            {
                var c = merkez[s];
                float az0 = koseSol[s] - 3f, az1 = koseSag[s] + 3f;
                for (int ust = 1; ust >= 0; ust--)
                {
                    if (ust == 0 && a.altKapak <= 0f) continue;
                    var egri = ust == 1 ? egriUst[s] : egriAlt[s];
                    int bas = v.Count;
                    for (int j = 0; j <= sutun; j++)
                    {
                        float az = Mathf.Lerp(az0, az1, j / (float)sutun);
                        float kenarEl = egri.El(Mathf.Clamp(az, koseSol[s], koseSag[s]));
                        float uc = ust == 1 ? kenarEl + 16f : kenarEl - 16f; // derinin altına giren kök
                        for (int r = 0; r <= satir + 1; r++)
                        {
                            float el; float rr = Rk; float t = Mathf.Min(r, satir) / (float)satir;
                            float kenar0 = ust == 1 ? UstKenar(s, az, 0f) : (egriAlt[s].El(Mathf.Clamp(az, koseSol[s], koseSag[s])) + a.altKapak * Mathf.Max(0, egriUst[s].El(Mathf.Clamp(az, koseSol[s], koseSag[s])) - egriAlt[s].El(Mathf.Clamp(az, koseSol[s], koseSag[s]))));
                            el = Mathf.Lerp(uc, kenar0, t);
                            if (r == satir + 1) { el = kenar0 + (ust == 1 ? -0.6f : 0.6f); rr = R * 1.004f; } // kapak kalınlığı: kenar göze doğru kıvrılır
                            var d = Kure(rr, az, el);
                            v.Add(c + d);
                            var n = r == satir + 1 ? (d.normalized + (ust == 1 ? Vector3.back : Vector3.forward) * 0.0f + new Vector3(0, 0, ust == 1 ? -0.9f : 0.9f)).normalized : d.normalized;
                            nr.Add(n);
                            if (tgVar) tg.Add(new Vector4(Mathf.Cos(az * Mathf.Deg2Rad), Mathf.Sin(az * Mathf.Deg2Rad), 0, 1));
                            uv.Add(egri.Uv(Mathf.Clamp(az, koseSol[s], koseSag[s])));
                            bw.Add(egri.Bw(Mathf.Clamp(az, koseSol[s], koseSag[s])));
                            kapakTepe.Add((v.Count - 1, s, az, el, rr, ust == 1, r));
                        }
                    }
                    int sat = satir + 2;
                    for (int j = 0; j < sutun; j++)
                        for (int r = 0; r < sat - 1; r++)
                        {
                            int p0 = bas + j * sat + r, p1 = p0 + 1, q0 = p0 + sat, q1 = q0 + 1;
                            // dış yüz göze bakmaz: üst kapakta yukarıdan aşağı satır, soldan sağa sütun
                            if (ust == 1) { yeniUcgen.AddRange(new[] { p0, q0, p1, p1, q0, q1 }); }
                            else { yeniUcgen.AddRange(new[] { p0, p1, q0, p1, q1, q0 }); }
                        }
                }
            }

            // kirpik kapağın kenarına iner (açıya göre kenar kayması); kapakla birlikte kapanır
            for (int k = 0; k < sekilKare; k++) { delta[k] = new Vector3[v.Count]; deltaN[k] = new Vector3[v.Count]; }
            foreach (var i in kirV)
            {
                int s = Yan(v[i]); var c = merkez[s]; var d = v[i] - c; float az = Az(d), el = El(d), r = d.magnitude;
                float azK = Mathf.Clamp(az, koseSol[s], koseSag[s]);
                float u = egriUst[s].El(azK);
                // yalnız üst kirpik (orta çizginin üstü)
                if (el < egriAlt[s].El(azK) + 0.5f * (u - egriAlt[s].El(azK))) continue;
                float k0 = UstKenar(s, az, 0f) - u;
                float rYeni = Mathf.Max(r, Rk * 1.01f);
                var dYeni = Kure(rYeni, az, el + k0);
                var nYeni = Quaternion.FromToRotation(d, dYeni) * nr[i];
                for (int k = 0; k < sekilKare; k++)
                {
                    float kk = UstKenar(s, az, kareF[k]) - u;
                    var dk = Kure(rYeni, az, el + kk);
                    delta[k][i] = dk - dYeni; deltaN[k][i] = Quaternion.FromToRotation(dYeni, dk) * nYeni - nYeni;
                }
                v[i] = c + dYeni; nr[i] = nYeni;
            }
            // üst kapak kırpması
            foreach (var kt in kapakTepe)
            {
                if (!kt.ust) continue;
                var c = merkez[kt.s];
                float azK = Mathf.Clamp(kt.az, koseSol[kt.s], koseSag[kt.s]);
                float kenarEl = egriUst[kt.s].El(azK), uc = kenarEl + 16f;
                for (int k = 0; k < sekilKare; k++)
                {
                    float kenarK = UstKenar(kt.s, kt.az, kareF[k]);
                    float el; float t = Mathf.Min(kt.satir, satir) / (float)satir;
                    el = Mathf.Lerp(uc, kenarK, t);
                    if (kt.satir == satir + 1) el = kenarK - 0.6f;
                    var dk = Kure(kt.r, kt.az, el);
                    delta[k][kt.i] = (c + dk) - v[kt.i];
                    var nk = kt.satir == satir + 1 ? (dk.normalized + new Vector3(0, 0, -0.9f)).normalized : dk.normalized;
                    deltaN[k][kt.i] = nk - nr[kt.i];
                }
            }

            // sarım yönü: derinin kendi üçgenleriyle aynı kural (normal ile çapraz çarpım işareti)
            int arti = 0, eksi = 0;
            for (int t = 0; t < deriIx.Length; t += 3)
            {
                var cr = Vector3.Cross(v[deriIx[t + 1]] - v[deriIx[t]], v[deriIx[t + 2]] - v[deriIx[t]]);
                if (Vector3.Dot(cr, nr[deriIx[t]]) > 0) arti++; else eksi++;
            }
            bool isaret = arti >= eksi;
            for (int t = deriIx.Length; t < yeniUcgen.Count; t += 3)
            {
                var cr = Vector3.Cross(v[yeniUcgen[t + 1]] - v[yeniUcgen[t]], v[yeniUcgen[t + 2]] - v[yeniUcgen[t]]);
                if ((Vector3.Dot(cr, nr[yeniUcgen[t]]) > 0) != isaret) (yeniUcgen[t + 1], yeniUcgen[t + 2]) = (yeniUcgen[t + 2], yeniUcgen[t + 1]);
            }

            var m = Object.Instantiate(kaynak);
            m.name = System.IO.Path.GetFileNameWithoutExtension(string.IsNullOrEmpty(yol) ? kaynak.name + "_Goz" : yol); // varlık adıyla aynı
            m.ClearBlendShapes();
            m.SetVertices(v); m.SetNormals(nr); if (tgVar) m.SetTangents(tg); m.SetUVs(0, uv);
            m.boneWeights = bw.ToArray();
            // diğer uv kanalları ve renkler yeni tepelerde sıfır (kopyada uzunluk eşitlenir)
            for (int ch = 1; ch < 8; ch++)
            {
                var l = new List<Vector4>(); kaynak.GetUVs(ch, l);
                if (l.Count == 0) continue;
                while (l.Count < v.Count) l.Add(Vector4.zero);
                m.SetUVs(ch, l);
            }
            if (kaynak.colors.Length > 0) { var cl = new List<Color>(kaynak.colors); while (cl.Count < v.Count) cl.Add(Color.white); m.SetColors(cl); }
            m.SetTriangles(yeniUcgen, deri, false);
            for (int k = 0; k < sekilKare; k++) m.AddBlendShapeFrame("Kirp", kareF[k] * 100f, delta[k], deltaN[k], null);
            m.RecalculateBounds();

            if (string.IsNullOrEmpty(yol)) return m;
            var eski = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
            if (eski != null) { EditorUtility.CopySerialized(m, eski); Object.DestroyImmediate(m); m = eski; EditorUtility.SetDirty(m); }
            else AssetDatabase.CreateAsset(m, yol);
            AssetDatabase.SaveAssets();
            // yerinde değişen ağın bellekteki GPU tamponları eski tepe sayısında kalıyordu (çocuk Play'de görünmez oluyordu):
            // bellekten atılır, diskten taze yüklenir
            if (eski != null) { Resources.UnloadAsset(m); m = AssetDatabase.LoadAssetAtPath<Mesh>(yol); }
            return m;
        }
    }
}
