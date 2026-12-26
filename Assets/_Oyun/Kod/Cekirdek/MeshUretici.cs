using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Tombul oyuncak biçimlerini kodla üretir: yuvarlak köşeli kutu, pul (disk), yıldız, kalp, çanak (vazo).
    /// Aynı ölçüde istenen mesh önbellekten döner; her çağrıda yeni mesh üretilmez.
    /// Ön yüz -Z yönüne bakar (kamera +Z'ye bakar).
    /// </summary>
    public static class MeshUretici
    {
        static readonly Dictionary<string, Mesh> onbellek = new();
        // en sık istenen biçim (Kutu3B her OnEnable'da ister): sayı anahtarlı, çağrıda metin/kapanış tahsisi yok (performans paketi 2)
        static readonly Dictionary<(int, int, int, int, int), Mesh> kutular = new();
        static int Q(float f) => Mathf.RoundToInt(f * 1000f);

        /// Önbellek büyüdüyse (bölüm geçişinde, yükleme örtüsü altında) sahnede hiçbir çizici/çarpıştırıcının kullanmadığı
        /// üretilmiş ağları yok eder. Kullananlar (Kutu3B, Canak3B, Sekil3B, EvOda) ağı OnEnable/kurulumda yeniden ister.
        public static void Temizle(int esik = 256)
        {
            if (onbellek.Count + kutular.Count < esik) return;
            var kullanilan = new HashSet<Mesh>();
            foreach (var mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (mf.sharedMesh != null) kullanilan.Add(mf.sharedMesh);
            foreach (var mc in Object.FindObjectsByType<MeshCollider>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (mc.sharedMesh != null) kullanilan.Add(mc.sharedMesh);
            foreach (var sm in Object.FindObjectsByType<SkinnedMeshRenderer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (sm.sharedMesh != null) kullanilan.Add(sm.sharedMesh);
            Sil(onbellek, kullanilan); Sil(kutular, kullanilan);
        }

        static void Sil<T>(Dictionary<T, Mesh> d, HashSet<Mesh> kullanilan)
        {
            var silinecek = new List<T>();
            foreach (var kv in d) if (kv.Value == null || !kullanilan.Contains(kv.Value)) silinecek.Add(kv.Key);
            foreach (var k in silinecek) { var m = d[k]; d.Remove(k); if (m != null) Object.Destroy(m); }
        }

        static Mesh Al(string anahtar, System.Func<Mesh> uret)
        {
            if (onbellek.TryGetValue(anahtar, out var m) && m != null) return m;
            m = uret();
            m.name = anahtar;
            m.hideFlags = HideFlags.DontSave;
            onbellek[anahtar] = m;
            return m;
        }

        // ---------------- Yuvarlak köşeli kutu ----------------
        public static Mesh YuvarlakKutu(Vector3 boyut, float yaricap, int kose = 4)
        {
            float r = Mathf.Max(0.0001f, Mathf.Min(yaricap, Mathf.Min(boyut.x, Mathf.Min(boyut.y, boyut.z)) * 0.5f - 0.0001f));
            var a = (Q(boyut.x), Q(boyut.y), Q(boyut.z), Q(r), kose);
            if (kutular.TryGetValue(a, out var m) && m != null) return m;
            m = KutuUret(boyut, r, kose);
            m.name = $"kutu_{boyut.x:F3}_{boyut.y:F3}_{boyut.z:F3}_{r:F3}_{kose}";
            m.hideFlags = HideFlags.DontSave;
            kutular[a] = m;
            return m;
        }

        static List<float> Eksen(float L, float r, int k)
        {
            var l = new List<float>();
            for (int i = 0; i <= k; i++) l.Add(-L / 2 + r * i / k);
            for (int i = 0; i <= k; i++) l.Add(L / 2 - r + r * i / k);
            return l;
        }

        static Mesh KutuUret(Vector3 L, float r, int k)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
            Vector3 ic = new Vector3(L.x / 2 - r, L.y / 2 - r, L.z / 2 - r);
            for (int eks = 0; eks < 3; eks++)
                for (int isaret = -1; isaret <= 1; isaret += 2)
                {
                    int b = (eks + 1) % 3, c = (eks + 2) % 3;
                    var ub = Eksen(L[b], r, k); var vc = Eksen(L[c], r, k);
                    int bas = v.Count;
                    Vector3 yuzNormal = Vector3.zero; yuzNormal[eks] = isaret;
                    for (int j = 0; j < vc.Count; j++)
                        for (int i = 0; i < ub.Count; i++)
                        {
                            Vector3 p = Vector3.zero; p[eks] = isaret * L[eks] / 2; p[b] = ub[i]; p[c] = vc[j];
                            Vector3 ici = new Vector3(Mathf.Clamp(p.x, -ic.x, ic.x), Mathf.Clamp(p.y, -ic.y, ic.y), Mathf.Clamp(p.z, -ic.z, ic.z));
                            Vector3 d = p - ici;
                            Vector3 nn = d.sqrMagnitude < 1e-10f ? yuzNormal : d.normalized;
                            v.Add(ici + nn * r); n.Add(nn);
                            uv.Add(new Vector2(ub[i] / L[b] + .5f, vc[j] / L[c] + .5f));
                        }
                    int sat = ub.Count;
                    for (int j = 0; j < vc.Count - 1; j++)
                        for (int i = 0; i < sat - 1; i++)
                        {
                            int a0 = bas + j * sat + i, a1 = a0 + 1, a2 = a0 + sat, a3 = a2 + 1;
                            Ucgen(t, v, a0, a2, a1, yuzNormal);
                            Ucgen(t, v, a1, a2, a3, yuzNormal);
                        }
                }
            var m = new Mesh { indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 };
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateBounds(); m.RecalculateTangents();
            return m;
        }

        /// Üçgeni istenen yöne bakacak sırayla ekler (Unity: cross(b-a, c-a) ön yüz).
        static void Ucgen(List<int> t, List<Vector3> v, int a, int b, int c, Vector3 istenen)
        {
            Vector3 cr = Vector3.Cross(v[b] - v[a], v[c] - v[a]);
            if (cr.sqrMagnitude < 1e-14f) { t.Add(a); t.Add(b); t.Add(c); return; }
            if (Vector3.Dot(cr, istenen) >= 0) { t.Add(a); t.Add(b); t.Add(c); }
            else { t.Add(a); t.Add(c); t.Add(b); }
        }

        // ---------------- Pul (yuvarlak kenarlı disk) ----------------
        public static Mesh Pul(float yaricap, float kalinlik, float kenar, int dilim = 40)
        {
            kenar = Mathf.Min(kenar, kalinlik / 2 - 0.0001f, yaricap - 0.0001f);
            string a = $"pul_{yaricap:F3}_{kalinlik:F3}_{kenar:F3}_{dilim}";
            return Al(a, () =>
            {
                var cevre = new List<Vector2>();
                for (int i = 0; i < dilim; i++) { float aci = i * Mathf.PI * 2 / dilim; cevre.Add(new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * yaricap); }
                return Kabart(cevre, Vector2.zero, kalinlik, kenar, 5);
            });
        }

        // ---------------- Yıldız ----------------
        public static Mesh Yildiz(float dis, float ic, float kalinlik, float kenar)
        {
            string a = $"yildiz_{dis:F3}_{ic:F3}_{kalinlik:F3}_{kenar:F3}";
            return Al(a, () =>
            {
                var cevre = new List<Vector2>();
                // uçlar tek nokta: kenar yuvarlatması uçları zaten yumuşatır (çok noktalı uç çevreyi kendine kestirir)
                for (int i = 0; i < 10; i++)
                {
                    float aci = Mathf.PI / 2 + i * Mathf.PI / 5;
                    cevre.Add(new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * (i % 2 == 0 ? dis : ic));
                }
                return Kabart(cevre, Vector2.zero, kalinlik, kenar, 4);
            });
        }

        // ---------------- Kalp ----------------
        public static Mesh Kalp(float boy, float kalinlik, float kenar)
        {
            string a = $"kalp_{boy:F3}_{kalinlik:F3}_{kenar:F3}";
            return Al(a, () =>
            {
                var cevre = new List<Vector2>();
                int N = 64;
                for (int i = 0; i < N; i++)
                {
                    float tt = -i * Mathf.PI * 2 / N; // saat yönünün tersi
                    float x = 16 * Mathf.Pow(Mathf.Sin(tt), 3);
                    float y = 13 * Mathf.Cos(tt) - 5 * Mathf.Cos(2 * tt) - 2 * Mathf.Cos(3 * tt) - Mathf.Cos(4 * tt);
                    cevre.Add(new Vector2(x, y + 2f) * (boy / 34f));
                }
                return Kabart(cevre, new Vector2(0, -1f * boy / 34f), kalinlik, kenar, 5);
            });
        }

        /// <summary>
        /// 2B çevreyi (saat yönünün tersi) kalınlık ve yuvarlak kenarla 3B'ye kabartır.
        /// Kapaklar merkezden yelpaze ile örülür (yıldız biçimli çevreler için).
        /// </summary>
        public static Mesh Kabart(List<Vector2> cevre, Vector2 merkez, float kalinlik, float kenar, int adim)
        {
            int N = cevre.Count;
            var nrm = new Vector2[N];
            for (int i = 0; i < N; i++)
            {
                Vector2 a = cevre[(i - 1 + N) % N], b = cevre[i], c = cevre[(i + 1) % N];
                Vector2 e1 = (b - a).normalized, e2 = (c - b).normalized;
                Vector2 n1 = new Vector2(e1.y, -e1.x), n2 = new Vector2(e2.y, -e2.x);
                nrm[i] = (n1 + n2).normalized;
            }
            var v = new List<Vector3>(); var t = new List<int>(); var uv = new List<Vector2>();
            float yarim = kalinlik / 2;
            // halkalar: ön kenar (z=-yarim) → arka kenar (z=+yarim)
            var halkalar = new List<(float z, float iceri)>();
            for (int j = 0; j <= adim; j++) { float f = j * Mathf.PI / 2 / adim; halkalar.Add((-yarim + kenar * (1 - Mathf.Cos(f)), kenar * (1 - Mathf.Sin(f)))); }
            for (int j = 0; j <= adim; j++) { float f = j * Mathf.PI / 2 / adim; halkalar.Add((yarim - kenar * (1 - Mathf.Sin(f)), kenar * (1 - Mathf.Cos(f)))); }
            int H = halkalar.Count;
            for (int h = 0; h < H; h++)
                for (int i = 0; i < N; i++)
                {
                    Vector2 p = cevre[i] - nrm[i] * halkalar[h].iceri;
                    v.Add(new Vector3(p.x, p.y, halkalar[h].z));
                    uv.Add(new Vector2(p.x, p.y));
                }
            for (int h = 0; h < H - 1; h++)
                for (int i = 0; i < N; i++)
                {
                    int a0 = h * N + i, a1 = h * N + (i + 1) % N, b0 = a0 + N, b1 = a1 + N;
                    Vector3 dis = new Vector3(nrm[i].x, nrm[i].y, 0);
                    Ucgen(t, v, a0, b0, a1, dis); Ucgen(t, v, a1, b0, b1, dis);
                }
            // kapaklar (ayrı köşeler: keskin normal); kulak kırpma ile örülür, içbükey çevreler de olur
            var on = new List<Vector2>(N);
            for (int i = 0; i < N; i++) { Vector3 q = v[i]; on.Add(new Vector2(q.x, q.y)); }
            var ucgenler = KulakKirp(on);
            for (int yon = -1; yon <= 1; yon += 2)
            {
                int halka = yon < 0 ? 0 : H - 1;
                int bas = v.Count;
                for (int i = 0; i < N; i++) { v.Add(v[halka * N + i]); uv.Add(uv[halka * N + i]); }
                Vector3 ist = new Vector3(0, 0, yon);
                for (int i = 0; i < ucgenler.Count; i += 3) Ucgen(t, v, bas + ucgenler[i], bas + ucgenler[i + 1], bas + ucgenler[i + 2], ist);
            }
            var m = new Mesh();
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(t, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        /// Basit çokgeni (delik yok) üçgenlere böler. Dönüş: çevre indeksleri üçlüleri.
        public static List<int> KulakKirp(List<Vector2> p)
        {
            var sonuc = new List<int>();
            int n = p.Count; if (n < 3) return sonuc;
            float alan = 0; for (int i = 0; i < n; i++) { var a = p[i]; var b = p[(i + 1) % n]; alan += a.x * b.y - b.x * a.y; }
            var idx = new List<int>(n);
            if (alan > 0) for (int i = 0; i < n; i++) idx.Add(i); else for (int i = n - 1; i >= 0; i--) idx.Add(i);
            int guvenlik = n * n + 10;
            while (idx.Count > 3 && guvenlik-- > 0)
            {
                bool kesti = false;
                for (int i = 0; i < idx.Count; i++)
                {
                    int i0 = idx[(i - 1 + idx.Count) % idx.Count], i1 = idx[i], i2 = idx[(i + 1) % idx.Count];
                    Vector2 a = p[i0], b = p[i1], c = p[i2];
                    if ((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) <= 1e-9f) continue; // içbükey köşe
                    bool icerde = false;
                    for (int j = 0; j < idx.Count && !icerde; j++)
                    {
                        int k = idx[j]; if (k == i0 || k == i1 || k == i2) continue;
                        icerde = UcgenIcinde(p[k], a, b, c);
                    }
                    if (icerde) continue;
                    sonuc.Add(i0); sonuc.Add(i1); sonuc.Add(i2); idx.RemoveAt(i); kesti = true; break;
                }
                if (!kesti) break;
            }
            if (idx.Count == 3) { sonuc.Add(idx[0]); sonuc.Add(idx[1]); sonuc.Add(idx[2]); }
            return sonuc;
        }

        static bool UcgenIcinde(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = (p.x - b.x) * (a.y - b.y) - (a.x - b.x) * (p.y - b.y);
            float d2 = (p.x - c.x) * (b.y - c.y) - (b.x - c.x) * (p.y - c.y);
            float d3 = (p.x - a.x) * (c.y - a.y) - (c.x - a.x) * (p.y - a.y);
            bool neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
            return !(neg && pos);
        }

        /// Çevre listesini (birim boyutta) önbellek anahtarıyla kabartır.
        public static Mesh KabartOnbellekli(string ad, List<Vector2> cevre, float kalinlik, float kenar, int adim = 3)
            => Al($"kabart_{ad}_{kalinlik:F3}_{kenar:F3}", () => Kabart(cevre, Vector2.zero, kalinlik, kenar, adim));

        // ---------------- Çanak (döndürme yüzeyi: vazo, saksı, bardak) ----------------
        // Yüz yönü (TestFlight 1.0.0 (32) bulgusu, 2026-12-27, Seviye 29: bardağın içi dışarıyı gösteriyordu): eskiden her üçgen
        // eksenden dışa (radyal) bakacak biçimde çevriliyordu; kalın profilli kapta (dış duvar → ağız → iç duvar → iç taban) iç duvar
        // ve iç taban da dışa/yana çevrilip arka yüz olarak atılıyordu. Artık yön profilin kendi normalinden gelir (profil + eksen
        // kapalı çokgen sayılır, dönüş yönü alanın işaretinden): iç duvar içe, iç taban yukarı bakar. Ağzı açık tek duvarlı profil
        // (son ya da ilk nokta eksende değil: saksı, kova) iki yüzlü üretilir, içi de görünür.
        public static Mesh Canak(Vector2[] profil, int dilim = 24)
        {
            string a = "canak2_" + profil.Length + "_" + profil[profil.Length - 1].ToString("F3") + "_" + profil[profil.Length / 2].ToString("F3") + "_" + dilim;
            return Al(a, () =>
            {
                var v = new List<Vector3>(); var t = new List<int>();
                int P = profil.Length;
                // profil + eksen (son → eksen → ilk) kapalı çokgeninin işaretli alanı: pozitifse (r, y) düzleminde dışa normal (dy, -dx)
                float alan = 0f;
                var kapali = new List<Vector2>(profil) { new Vector2(0f, profil[P - 1].y), new Vector2(0f, profil[0].y) };
                for (int i = 0; i < kapali.Count; i++) { var p0 = kapali[i]; var p1 = kapali[(i + 1) % kapali.Count]; alan += p0.x * p1.y - p1.x * p0.y; }
                float isaret = alan >= 0f ? 1f : -1f;
                bool ikiYuz = profil[0].x > 1e-4f || profil[P - 1].x > 1e-4f;
                for (int kat = 0; kat < (ikiYuz ? 2 : 1); kat++)
                {
                    int taban = v.Count; float yon = kat == 0 ? isaret : -isaret;
                    for (int s = 0; s <= dilim; s++)
                    {
                        float aci = s * Mathf.PI * 2 / dilim;
                        for (int i = 0; i < P; i++) v.Add(new Vector3(Mathf.Cos(aci) * profil[i].x, profil[i].y, Mathf.Sin(aci) * profil[i].x));
                    }
                    for (int s = 0; s < dilim; s++)
                    {
                        float aci = (s + 0.5f) * Mathf.PI * 2 / dilim; var radyal = new Vector3(Mathf.Cos(aci), 0f, Mathf.Sin(aci));
                        for (int i = 0; i < P - 1; i++)
                        {
                            int a0 = taban + s * P + i, a1 = a0 + 1, b0 = a0 + P, b1 = b0 + 1;
                            var d = profil[i + 1] - profil[i];
                            var n2 = new Vector2(d.y, -d.x) * yon; // (r, y) düzleminde istenen yüz normali
                            var istenen = radyal * n2.x + Vector3.up * n2.y;
                            if (istenen.sqrMagnitude < 1e-12f) istenen = radyal * yon;
                            Ucgen(t, v, a0, a1, b0, istenen); Ucgen(t, v, a1, b1, b0, istenen);
                        }
                    }
                }
                var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
                return m;
            });
        }

        // ---------------- Halka (simit, istenirse yay) ----------------
        /// XY düzleminde, merkez (0,0); R = halka yarıçapı, r = boru yarıçapı, yay = derece (360 tam halka; daha azı uçları yuvarlak kapalı yay).
        public static Mesh Halka(float R, float r, float yay = 360f, int dilim = 32, int boru = 10)
        {
            return Al($"halka_{R:F4}_{r:F4}_{yay:F1}_{dilim}_{boru}", () =>
            {
                var v = new List<Vector3>(); var n = new List<Vector3>(); var t = new List<int>();
                bool tam = yay >= 359.9f;
                float y = Mathf.Min(yay, 360f) * Mathf.Deg2Rad, bas = -y / 2f + Mathf.PI / 2f; // yay tepeden simetrik
                int D = Mathf.Max(4, Mathf.CeilToInt(dilim * Mathf.Min(yay, 360f) / 360f));
                for (int s = 0; s <= D; s++)
                {
                    float a = bas + y * s / D; var mrk = new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R, 0); var dis = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0);
                    for (int i = 0; i <= boru; i++)
                    {
                        float b = i * Mathf.PI * 2 / boru; var nn = dis * Mathf.Cos(b) + Vector3.forward * Mathf.Sin(b);
                        v.Add(mrk + nn * r); n.Add(nn);
                    }
                }
                int B = boru + 1;
                for (int s = 0; s < D; s++)
                    for (int i = 0; i < boru; i++)
                    {
                        int a0 = s * B + i, a1 = a0 + 1, b0 = a0 + B, b1 = b0 + 1;
                        t.Add(a0); t.Add(b0); t.Add(a1); t.Add(a1); t.Add(b0); t.Add(b1);
                    }
                if (!tam) // uçlara yarım küre kapak
                    for (int u = 0; u < 2; u++)
                    {
                        float a = u == 0 ? bas : bas + y; var mrk = new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R, 0);
                        var tan = new Vector3(-Mathf.Sin(a), Mathf.Cos(a), 0) * (u == 0 ? -1 : 1); var dis = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0);
                        int k0 = v.Count; const int H = 4;
                        for (int h = 0; h <= H; h++)
                        {
                            float e = h * Mathf.PI / 2 / H;
                            for (int i = 0; i <= boru; i++)
                            {
                                float b = i * Mathf.PI * 2 / boru; var halk = dis * Mathf.Cos(b) + Vector3.forward * Mathf.Sin(b);
                                var nn = (halk * Mathf.Cos(e) + tan * Mathf.Sin(e)).normalized; v.Add(mrk + nn * r); n.Add(nn);
                            }
                        }
                        for (int h = 0; h < H; h++)
                            for (int i = 0; i < boru; i++)
                            {
                                int a0 = k0 + h * B + i, a1 = a0 + 1, b0 = a0 + B, b1 = b0 + 1;
                                if (u == 0) { t.Add(a0); t.Add(a1); t.Add(b0); t.Add(a1); t.Add(b1); t.Add(b0); }
                                else { t.Add(a0); t.Add(b0); t.Add(a1); t.Add(a1); t.Add(b0); t.Add(b1); }
                            }
                    }
                var m = new Mesh(); m.SetVertices(v); m.SetNormals(n); m.SetTriangles(t, 0); m.RecalculateBounds();
                return m;
            });
        }

        // ---------------- Küre dilimi (plaj topu paneli) ----------------
        /// Merkez (0,0,0), yarıçap r; y ekseni etrafında a0..a1 derece arası dilim (kutuptan kutba).
        public static Mesh KureDilim(float r, float a0, float a1, int enlem = 16)
        {
            return Al($"kdilim_{r:F4}_{a0:F1}_{a1:F1}_{enlem}", () =>
            {
                var v = new List<Vector3>(); var t = new List<int>();
                int D = Mathf.Max(2, Mathf.CeilToInt((a1 - a0) / 7.5f));
                for (int s = 0; s <= D; s++)
                {
                    float a = (a0 + (a1 - a0) * s / D) * Mathf.Deg2Rad;
                    for (int i = 0; i <= enlem; i++)
                    {
                        float e = i * Mathf.PI / enlem;
                        v.Add(new Vector3(Mathf.Sin(e) * Mathf.Cos(a), Mathf.Cos(e), Mathf.Sin(e) * Mathf.Sin(a)) * r);
                    }
                }
                int E = enlem + 1;
                for (int s = 0; s < D; s++)
                    for (int i = 0; i < enlem; i++)
                    {
                        int p0 = s * E + i, p1 = p0 + 1, q0 = p0 + E, q1 = q0 + 1;
                        t.Add(p0); t.Add(q0); t.Add(p1); t.Add(p1); t.Add(q0); t.Add(q1);
                    }
                var m = new Mesh(); m.SetVertices(v); m.SetTriangles(t, 0);
                var nn = new Vector3[v.Count]; for (int i = 0; i < v.Count; i++) nn[i] = v[i].normalized; m.normals = nn; m.RecalculateBounds();
                return m;
            });
        }
    }
}
