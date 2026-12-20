using System.Collections.Generic;
using PrimeTween;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Çocuk hareketi onay kareleri (geliştirici aracı, 2026-12-20, revize 3 "gerçekçi hareket"): açık seviyede bölüm planını durdurur,
    /// çocuğa sabit senaryolar oynatır (düz koşu, 90° dönüş, 180° dönüş, eşyaya uzanma, dur-kalk, köşeli yol, kaza izleri) ve her
    /// senaryodan belirli anlarda kare çeker: &lt;cikis&gt;/&lt;onek&gt;_&lt;senaryo&gt;_&lt;n&gt;.png. Önce/sonra karşılaştırması için aynı senaryolar.
    /// MCP execute_code ile Play'de çağrılır (Baslat); oyun kullanmaz. Bitince Suruyor false.
    /// </summary>
    public static class HareketOnay
    {
        public static bool Suruyor { get; private set; }
        public static string Rapor => rapor.ToString();

        class Senaryo
        {
            public string ad;
            public System.Action<Cocuk> kur, basla;
            public float[] kareler;
            public Vector3 odak;
            public float fov = 30f;
        }

        static readonly System.Text.StringBuilder rapor = new();
        static List<Senaryo> liste;
        static string cikis, onek;
        static int sira, kare, evre;
        static float t0;
        static double bekle;

        static BolumYoneticisi Y => BolumYoneticisi.Etkin;
        static NavMeshQueryFilter Suzgec => new() { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };

        /// Açık seviyede senaryoları başlatır. izler: kaza izi senaryoları da (koşarken/eğilirken).
        public static string Baslat(string cikisKlasoru, string onEk, bool izler = true)
        {
            if (!Application.isPlaying || Y == null || Y.cocuk == null) return "Play + seviye açık olmalı";
            cikis = cikisKlasoru; onek = onEk; rapor.Clear();
            System.IO.Directory.CreateDirectory(cikis);
            // bölüm planı dursun: çocuk yalnız senaryoyu oynar
            var y = Y; y.enabled = false; Tween.StopAll(y);
            Time.timeScale = 1f;
            liste = Senaryolar(y.cocuk, izler);
            sira = 0; evre = 0; Suruyor = true; bekle = EditorApplication.timeSinceStartup + 0.3;
            Application.runInBackground = true;
            EditorApplication.update -= Adim; EditorApplication.update += Adim;
            return "başladı " + liste.Count + " senaryo";
        }

        /// a'dan b'ye yol düz (köşesiz) ve a yol haritasında.
        static bool Duz(Vector3 a, Vector3 b)
        {
            var n = new List<Vector3>();
            if (!NavMesh.SamplePosition(a, out var h, 0.06f, Suzgec)) return false;
            float u = YolBulucu.Bul(a, b, n);
            return n.Count == 1 && Mathf.Abs(u - Vector3.Distance(a, b)) < 0.05f && (n[0] - b).sqrMagnitude < 0.01f;
        }

        static List<Senaryo> Senaryolar(Cocuk c, bool izler)
        {
            var l = new List<Senaryo>();
            var kam = Camera.main;
            // hareket yönü kameraya dik (yandan görünsün)
            var ileri = Vector3.ProjectOnPlane(kam.transform.forward, Vector3.up).normalized;
            var yan = Vector3.Cross(Vector3.up, ileri).normalized;
            float L = 1.1f, Li = 0.8f, D = 1.4f;
            // bütün senaryo çizgileri düz olan, çocuğun başlangıcına yakın (aynı odada) bir merkez; bulunmazsa çizgiler kısalır
            float yer = c.transform.position.y;
            var bas0 = new Vector3(0f, yer, 0f); // oda ortası (bölüm odaları kökte ortalı): her koşuda aynı senaryo yerleri
            var C = bas0; bool bulundu = false;
            for (int deneme = 0; deneme < 4 && !bulundu; deneme++)
            {
                float k = 1f - deneme * 0.15f;
                float l1 = L * k, li = Li * k, d1 = D * k;
                for (float x = -2f; x <= 2f && !bulundu; x += 0.1f)
                    for (float z = -2f; z <= 2f && !bulundu; z += 0.1f)
                    {
                        var p = new Vector3(bas0.x + x, yer, bas0.z + z);
                        if (Duz(p - yan * l1, p + yan * l1) && Duz(p - ileri * li, p - ileri * li + yan * d1) && Duz(p + yan * l1 * 0.64f, p - yan * l1 * 0.82f)
                            && Duz(p - yan * l1, p) && Duz(p, p + yan * l1)) { C = p; bulundu = true; L = l1; Li = li; D = d1; }
                    }
            }
            rapor.AppendLine($"merkez={C} bulundu={bulundu} L={L:0.00}");
            float A(Vector3 d) => Quaternion.LookRotation(-d).eulerAngles.y; // çocuğun yüzü -z: d yönüne bakış açısı

            l.Add(new Senaryo
            {
                ad = "1_kos", odak = C,
                kur = k => k.Yerles(C - yan * L, A(yan)),
                basla = k => k.Yuru(C + yan * L, 0f, true),
                kareler = new[] { 0.08f, 0.22f, 0.4f, 0.6f, 0.85f, 1.25f }
            });
            l.Add(new Senaryo
            {
                ad = "2_don90", odak = C,
                kur = k => k.Yerles(C - ileri * Li, A(-ileri)),
                basla = k => k.Yuru(C - ileri * Li + yan * D, 0f),
                kareler = new[] { 0.1f, 0.3f, 0.55f, 0.85f, 1.2f, 1.8f }
            });
            l.Add(new Senaryo
            {
                ad = "3_don180", odak = C,
                kur = k => k.Yerles(C + yan * L * 0.64f, A(yan)),
                basla = k => k.Yuru(C - yan * L * 0.82f, 0f),
                kareler = new[] { 0.1f, 0.3f, 0.55f, 0.85f, 1.25f, 1.9f }
            });
            // eşyaya uzanma: en yakın sürüklenebilir eşya; önünde 1,2 m'den yürüyüp uzanır (bölüm planındaki gibi Yuru + Uzan)
            SurukleEsya hedef = null; float en = 99f;
            foreach (var e in Object.FindObjectsByType<SurukleEsya>(FindObjectsSortMode.None))
            {
                if (!e.gameObject.activeInHierarchy) continue;
                float d = (e.transform.position - C).sqrMagnitude; if (d < en) { en = d; hedef = e; }
            }
            if (hedef != null)
            {
                var hp = hedef.transform.position;
                var duz = new Vector3(hp.x, C.y, hp.z);
                var on = (C - duz); on.y = 0; on = on.sqrMagnitude > 0.001f ? on.normalized : -ileri;
                var varis = YolBulucu.BosYer(duz + on * 0.45f, on, 0.1f);
                var bas = YolBulucu.BosYer(duz + on * 1.6f, on, 0.1f);
                l.Add(new Senaryo
                {
                    ad = "4_uzan", odak = (varis + duz) * 0.5f, fov = 30f,
                    kur = k => k.Yerles(bas, A(varis - bas)),
                    basla = k => k.Yuru(varis, 0f).ChainCallback(k, u => u.Uzan(hp)),
                    kareler = new[] { 0.15f, 0.5f, 0.85f, 1.25f, 1.7f, 2.4f }
                });
                rapor.AppendLine($"uzan hedef={hedef.kimlik} {hp}");
            }
            l.Add(new Senaryo
            {
                ad = "5_durkalk", odak = C,
                kur = k => k.Yerles(C - yan * L, A(yan)),
                basla = k => k.Yuru(C, 0f).ChainDelay(0.5f).ChainCallback(k, u => u.Yuru(C + yan * L, 0f)),
                kareler = new[] { 0.3f, 0.75f, 1.0f, 1.3f, 1.6f, 2.1f }
            });
            // köşeli yol: yolu en az 2 köşeli, 2,5-4 m olan bir çift (sabit tohum)
            var nk = new List<Vector3>();
            var rs = new System.Random(7);
            var tri = NavMesh.CalculateTriangulation();

            for (int i = 0; i < 4000; i++)
            {
                var a = tri.vertices[rs.Next(tri.vertices.Length)]; var b = tri.vertices[rs.Next(tri.vertices.Length)];
                if (!NavMesh.SamplePosition(a, out var ha, 0.3f, Suzgec) || !NavMesh.SamplePosition(b, out var hb, 0.3f, Suzgec)) continue;
                a = ha.position; b = hb.position; a.y = b.y = C.y;
                if ((a - bas0).sqrMagnitude > 6.25f || (b - bas0).sqrMagnitude > 6.25f) continue; // aynı odada

                float u = YolBulucu.Bul(a, b, nk);
                if (nk.Count < 3 || u < 2.5f || u > 4.2f) continue;
                var ilk = nk[0] - a; ilk.y = 0;
                l.Add(new Senaryo
                {
                    ad = "6_kose", odak = (a + b) * 0.5f, fov = 30f,
                    kur = k => k.Yerles(a, A(ilk)),
                    basla = k => k.Yuru(b, 0f),
                    kareler = new[] { 0.3f, 0.8f, 1.3f, 1.8f, 2.4f, 3.3f }
                });
                // aynı köşeli yol koşarak (koşarken dönüş klibi; 2026-12-20)
                l.Add(new Senaryo
                {
                    ad = "6b_kosKose", odak = (a + b) * 0.5f, fov = 30f,
                    kur = k => k.Yerles(a, A(ilk)),
                    basla = k => k.Yuru(b, 0f, true),
                    kareler = new[] { 0.25f, 0.55f, 0.85f, 1.15f, 1.5f, 2.0f }
                });
                rapor.AppendLine($"kose a={a} b={b} kose={nk.Count} uzunluk={u:0.00}");
                break;
            }
            if (izler)
                foreach (var tur in new[] { KazaHissi.Tur.Camur, KazaHissi.Tur.PatlakSimit, KazaHissi.Tur.Kopuk })
                {
                    var t = tur;
                    l.Add(new Senaryo
                    {
                        ad = "7_iz_" + t, odak = C, fov = 24f,
                        kur = k => { k.Yerles(C - yan * L, A(yan)); CocukIzi.Uygula(k, t, Color.clear); },
                        basla = k => k.Yuru(C, 0f, true).ChainCallback(k, u => u.Eylem("Ara", u.transform.position + yan)),
                        kareler = new[] { 0.25f, 0.5f, 1.0f, 1.5f }
                    });
                }
            return l;
        }

        static void Adim()
        {
            if (!EditorApplication.isPlaying || liste == null) { Bitir(); return; }
            EditorApplication.QueuePlayerLoopUpdate();
            if (EditorApplication.timeSinceStartup < bekle) return;
            if (sira >= liste.Count) { Bitir(); return; }
            var s = liste[sira]; var c = Y != null ? Y.cocuk : null;
            if (c == null) { Bitir(); return; }
            try
            {
                switch (evre)
                {
                    case 0: // kur, yerleşsin
                        Tween.StopAll(); // bölümün ertelenmiş plan adımları senaryoya karışmasın
                        CocukIzi.Kaldir();
                        s.kur(c); c.ilgiHedef = null; c.BalonGizle(true);
                        evre = 1; bekle = EditorApplication.timeSinceStartup + 1.2; return;
                    case 1:
                        s.basla(c); t0 = Time.time; kare = 0; evre = 2; return;
                    case 2:
                        if (kare >= s.kareler.Length) { sira++; evre = 0; bekle = EditorApplication.timeSinceStartup + 0.2; return; }
                        if (Time.time - t0 < s.kareler[kare]) return;
                        Cek(s, c, $"{onek}_{s.ad}_{kare}");
                        var tf = typeof(Cocuk); const System.Reflection.BindingFlags bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                        object Al(string ad) { var f = tf.GetField(ad, bf); return f != null ? f.GetValue(c) : "-"; }
                        float hz = c.animator != null && System.Array.Exists(c.animator.parameters, x => x.name == "Hiz") ? c.animator.GetFloat("Hiz") : -1f;
                        rapor.AppendLine($"{s.ad} kare{kare} t={Time.time - t0:0.00} p={c.transform.position} y={c.transform.eulerAngles.y:0} v={Al("egHiz")} egil={Al("egPitch")} yat={Al("egRoll")} anim={(c.animator != null ? c.animator.speed : 0f):0.00} Hiz={hz:0.00} Don={(hz >= 0f ? c.animator.GetFloat("DonusAcisi") : 0f):0}");
                        kare++;
                        return;
                }
            }
            catch (System.Exception e) { rapor.AppendLine("istisna " + s.ad + ": " + e.Message); sira++; evre = 0; }
        }

        static void Bitir()
        {
            EditorApplication.update -= Adim; Suruyor = false;
            if (cikis != null) System.IO.File.WriteAllText(System.IO.Path.Combine(cikis, onek + "_rapor.txt"), rapor.ToString());
        }

        static void Cek(Senaryo s, Cocuk c, string ad)
        {
            const int w = 360, h = 420;
            var ana = Camera.main;
            var g = new GameObject("tmpHareketKam"); var k = g.AddComponent<Camera>();
            k.CopyFrom(ana); k.fieldOfView = s.fov;
            var odak = c.transform.position + Vector3.up * 0.5f; // kamera çocuğu izler (her karede aynı boy)
            var yon = (ana.transform.position - odak); yon.y = 0; yon.Normalize();
            var yatay = ana.transform.position - odak; yatay.y = 0f;
            k.transform.position = odak + yon * Mathf.Min(2.6f, yatay.magnitude) + Vector3.up * 0.9f; k.transform.LookAt(odak);
            var balon = c.balon; bool ba = balon != null && balon.gameObject.activeSelf; if (ba) balon.gameObject.SetActive(false);
            var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 };
            k.targetTexture = rt; k.aspect = (float)w / h; k.Render(); k.targetTexture = null;
            RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null;
            rt.Release(); Object.DestroyImmediate(g);
            if (ba) balon.gameObject.SetActive(true);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(cikis, ad + ".png"), t.EncodeToPNG());
            Object.DestroyImmediate(t);
        }
    }
}
