using System.Collections.Generic;
using System.Linq;
using System.Text;
using PrimeTween;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Ayak kayması denetimi (geliştirici aracı, 2026-12-21; kural "ayak yere tam basar"). Play'de bir seviye açar (Play değilse açar),
    /// bölüm planını durdurur ve yürüyen her karaktere (çocuk, anne, kedi) sabit senaryolar oynatır: düz yürüme, koşu, kalkış/duruş,
    /// yay ve yerinde dönüşler (90°/180°), hızlı dönüş, uzanma, sinsi yürüyüş, köşeli yol, ağır çekim ve hız ölçeği değişimi.
    /// Her karede (çizimden hemen önce, IK ve LateUpdate düzeltmeleri bittikten sonra) ayak kemikleri izlenir (Humanoid: LeftFoot,
    /// RightFoot, LeftToes, RightToes; kedi: pati kemikleri). Basma evresi: kemik zemine yakın (en alttaki seviyesinin 1,2 cm içinde)
    /// ve dikey hızı düşük. Her basmada kemiğin yataydaki kayması (temas noktasından en çok uzaklaşması, cm) ve aynı sürede gövdenin
    /// ilerlemesi kaydedilir. Sonuç: Loglar/AyakKaymasi.txt (karakter × senaryo ve karakter × evre: ortalama / en kötü).
    /// Yalnız editörde çalışır; oyun bu kodu kullanmaz.
    /// </summary>
    [InitializeOnLoad]
    public static class AyakDenetimi
    {
        const string BekleAnahtar = "AyakDenetimi.Bekliyor", EtiketAnahtar = "AyakDenetimi.Etiket", SeviyeAnahtar = "AyakDenetimi.Seviye", KapatAnahtar = "AyakDenetimi.Kapat";
        public static bool Suruyor { get; private set; }
        public static string Sonuc { get; private set; } = "";
        /// Basma esiği (m): kemik en alttaki seviyesinin bu kadar içinde. Dikey hız sınırı (m/sn, animasyon zamanıyla).
        const float Esik = 0.012f, KediEsik = 0.008f, DikeyHiz = 0.25f;

        static AyakDenetimi()
        {
            if (SessionState.GetBool(BekleAnahtar, false)) EditorApplication.update += AcilisBekle;
        }

        [MenuItem("Yaramaz/Denetim/Ayak kayması ölç")]
        static void Menu() => Baslat("olcum", 2);

        /// Ölçümü başlatır. Play değilse Play'e girer, ana menü gelince seviyeyi açar; bitince (Play'i kendi açtıysa) kapatır.
        public static string Baslat(string etiket = "olcum", int seviye = 2)
        {
            if (Suruyor) return "zaten sürüyor";
            SessionState.SetString(EtiketAnahtar, etiket); SessionState.SetInt(SeviyeAnahtar, seviye);
            if (!EditorApplication.isPlaying)
            {
                SessionState.SetBool(BekleAnahtar, true); SessionState.SetBool(KapatAnahtar, true);
                EditorApplication.isPlaying = true;
                return "Play açılıyor; ölçüm ana menüden sonra başlar";
            }
            SessionState.SetBool(KapatAnahtar, false);
            SessionState.SetBool(BekleAnahtar, true);
            EditorApplication.update -= AcilisBekle; EditorApplication.update += AcilisBekle;
            return "başladı";
        }

        // ---------------- açılış: ana menü → seviye → senaryolar ----------------
        static double menuZamani, acZamani;
        static bool acildi;

        static void AcilisBekle()
        {
            if (!EditorApplication.isPlaying) { if (!EditorApplication.isPlayingOrWillChangePlaymode) { EditorApplication.update -= AcilisBekle; SessionState.SetBool(BekleAnahtar, false); } return; }
            EditorApplication.QueuePlayerLoopUpdate();
            Application.runInBackground = true;
            double t = EditorApplication.timeSinceStartup;
            if (!acildi)
            {
                var oa = Object.FindFirstObjectByType<OyunAkisi>();
                if (oa == null || Object.FindFirstObjectByType<StudyoAcilisi>() != null || !oa.anaEkran.gameObject.activeSelf) { menuZamani = 0; return; }
                if (menuZamani == 0) menuZamani = t;
                if (t - menuZamani < 1.6) return;
                SeviyeTest.Ac(SessionState.GetInt(SeviyeAnahtar, 4));
                acildi = true; acZamani = t;
                return;
            }
            var y = BolumYoneticisi.Etkin;
            int no = SessionState.GetInt(SeviyeAnahtar, 4);
            var bl = BolumListesi.Ornek;
            string beklenen = bl != null && no - 1 < bl.bolumler.Length ? bl.bolumler[no - 1].name : null;
            if (y == null || y.cocuk == null || y.Veri == null || (beklenen != null && y.Veri.name != beklenen)) { acZamani = t; return; }
            if (t - acZamani < 2.5) return;
            EditorApplication.update -= AcilisBekle;
            SessionState.SetBool(BekleAnahtar, false);
            acildi = false; menuZamani = 0;
            try { SenaryolariBaslat(SessionState.GetString(EtiketAnahtar, "olcum")); }
            catch (System.Exception e) { Debug.LogException(e); not.AppendLine("başlatılamadı: " + e.Message); Suruyor = true; Bitir(); }
        }

        // ---------------- izlenen ayak kemikleri ----------------
        class Kemik
        {
            public string ad; public Transform t;
            public float taban = float.MaxValue, oncekiY; public bool ilk = true;
            public bool basiyor; public Vector3 p0, kok0; public float enCok, t0, yaw0; public int kare;
        }

        class Karakter
        {
            public string ad; public Transform kok; public readonly List<Kemik> kemikler = new(); public float esik;
            public Animator an;
        }

        struct Basma { public string karakter, senaryo, kemik; public float kayma, govde, t0, t1, hiz, donus; public string evre; }

        class Senaryo
        {
            public string karakter, ad;
            public System.Action kur, basla;
            public System.Func<bool> bitti;      // senaryo hareketi bitti mi (sonra kısa bekleme)
            public float enCok = 8f;
            public System.Action<float> zaman;   // basladıktan sonra her karede (geçen sn): ağır çekim / hız ölçeği değişimleri
        }

        static readonly List<Karakter> karakterler = new();
        static readonly List<Basma> basmalar = new();
        static readonly List<(float t, float v, float yaw)> govdeIz = new();
        static List<Senaryo> liste;
        static int sira, evre; static float t0, bitisT; static double bekle;
        static string etiket; static Senaryo simdiki;
        static readonly StringBuilder not = new();
        /// Geliştirici: bu senaryonun her karesini (kemik yüksekliği, yeri) Loglar/AyakIz.csv'ye yazar (boş: yazmaz).
        public static string IzSenaryo { get => SessionState.GetString("AyakDenetimi.Iz", ""); set => SessionState.SetString("AyakDenetimi.Iz", value ?? ""); }
        static string izAd = "";
        /// Geliştirici: bu senaryoların yakın çekim karelerini Captures/AyakKare/'ye yazar (virgülle; boş: çekmez).
        public static string Cek { get => SessionState.GetString("AyakDenetimi.Cek", ""); set => SessionState.SetString("AyakDenetimi.Cek", value ?? ""); }
        static readonly HashSet<string> cekAd = new();
        static int cekSay, cekKare; static float cekT;
        const float CekAra = 0.07f;

        /// Yandan, alçaktan, ayaklara yakın çekim (karakteri izler; zemin dokusu kaymayı gösterir).
        static void KareCek(Senaryo s)
        {
            var k = karakterler.Find(x => x.ad == s.karakter); var ana = Camera.main;
            if (k == null || k.kok == null || ana == null) return;
            float boy = s.karakter == "Anne" ? 1.7f : s.karakter == "Kedi" ? 0.9f : 1.25f;
            var g = new GameObject("tmpAyakKam"); var kam = g.AddComponent<Camera>();
            kam.CopyFrom(ana); kam.fieldOfView = 35f; kam.nearClipPlane = 0.02f;
            var odak = k.kok.position + Vector3.up * (boy * 0.12f);
            var yan = Quaternion.Euler(0f, k.kok.eulerAngles.y + 90f, 0f) * Vector3.forward;
            kam.transform.position = odak + yan * boy + Vector3.up * (boy * 0.22f); kam.transform.LookAt(odak);
            const int w = 320, h = 240;
            var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 };
            kam.targetTexture = rt; kam.aspect = (float)w / h; kam.Render(); kam.targetTexture = null;
            RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null;
            rt.Release(); UnityEngine.Object.DestroyImmediate(g);
            var kl = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Application.dataPath), "Captures", "AyakKare");
            System.IO.Directory.CreateDirectory(kl);
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(kl, $"{s.karakter}_{s.ad}_{cekSay:00}_{Time.time - t0:0.00}.png"), t.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(t); cekSay++;
        }
        /// Geliştirici: yalnız bu senaryolar (virgülle; boş: hepsi).
        public static string Sadece { get => SessionState.GetString("AyakDenetimi.Sadece", ""); set => SessionState.SetString("AyakDenetimi.Sadece", value ?? ""); }
        static readonly StringBuilder iz = new();

        static BolumYoneticisi Y => BolumYoneticisi.Etkin;
        static NavMeshQueryFilter Suzgec => new() { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };

        static void SenaryolariBaslat(string et)
        {
            etiket = et; basmalar.Clear(); not.Clear(); karakterler.Clear(); izAd = IzSenaryo; iz.Clear(); cekAd.Clear(); foreach (var a in Cek.Split(',')) if (a.Length > 0) cekAd.Add(a);
            var y = Y; y.enabled = false; Tween.StopAll(y);
            Time.timeScale = 1f;
            liste = Senaryolar(y);
            var sadece = Sadece;
            if (!string.IsNullOrEmpty(sadece)) { var ad = new HashSet<string>(sadece.Split(',')); liste.RemoveAll(x => !ad.Contains(x.ad)); not.AppendLine("yalnız: " + sadece); }
            sira = 0; evre = 0; Suruyor = true; bekle = EditorApplication.timeSinceStartup + 0.5;
            Application.onBeforeRender -= Kare; Application.onBeforeRender += Kare;
            EditorApplication.update -= Adim; EditorApplication.update += Adim;
            Debug.Log($"[AyakDenetimi] {liste.Count} senaryo başladı ({et})");
        }

        static readonly List<(Animator an, AnimatorCullingMode kip)> kullanim = new();
        /// Ölçülen animatör kamera dışında da oynasın (yoksa kemikler donar, ölçüm yanılır); bitince eski kipine döner.
        static void HepOynat(Animator an)
        {
            if (an == null || kullanim.Exists(x => x.an == an)) return;
            kullanim.Add((an, an.cullingMode)); an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        static Karakter Humanoid(string ad, Animator an, Transform kok)
        {
            HepOynat(an);
            var k = new Karakter { ad = ad, kok = kok, esik = Esik, an = an };
            foreach (var (b, n) in new[] { (HumanBodyBones.LeftFoot, "SolAyak"), (HumanBodyBones.RightFoot, "SagAyak"), (HumanBodyBones.LeftToes, "SolParmak"), (HumanBodyBones.RightToes, "SagParmak") })
            {
                var t = an.GetBoneTransform(b); if (t != null) k.kemikler.Add(new Kemik { ad = n, t = t });
            }
            return k;
        }

        static Karakter Kedi(Hayvan h)
        {
            HepOynat(h.animator);
            var k = new Karakter { ad = "Kedi", kok = h.transform, esik = KediEsik, an = h.animator };
            foreach (var t in h.GetComponentsInChildren<Transform>())
                if (t.name.EndsWith("_L_toe") || t.name.EndsWith("_R_toe") || t.name.EndsWith("_L_finger") || t.name.EndsWith("_R_finger"))
                    k.kemikler.Add(new Kemik { ad = t.name.Replace("cu_cat_", ""), t = t });
            return k;
        }

        /// a'dan b'ye yol düz (köşesiz) ve a yol haritasında.
        static bool Duz(Vector3 a, Vector3 b)
        {
            var n = new List<Vector3>();
            if (!NavMesh.SamplePosition(a, out _, 0.06f, Suzgec)) return false;
            float u = YolBulucu.Bul(a, b, n);
            return n.Count == 1 && Mathf.Abs(u - Vector3.Distance(a, b)) < 0.05f && (n[0] - b).sqrMagnitude < 0.01f;
        }

        static List<Senaryo> Senaryolar(BolumYoneticisi y)
        {
            var l = new List<Senaryo>();
            var c = y.cocuk;
            var cocukK = Humanoid("Cocuk", c.animator, c.transform);
            karakterler.Add(cocukK);
            var kam = Camera.main;
            var ileri = Vector3.ProjectOnPlane(kam.transform.forward, Vector3.up).normalized;
            var yan = Vector3.Cross(Vector3.up, ileri).normalized;
            float L = 1.1f, Li = 0.8f, D = 1.4f;
            float yer = c.transform.position.y;
            var bas0 = new Vector3(0f, yer, 0f);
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
            not.AppendLine($"seviye={(y.Veri != null ? y.Veri.name : "?")} merkez={C} bulundu={bulundu} L={L:0.00}");
            float A(Vector3 d) => Quaternion.LookRotation(-d).eulerAngles.y; // çocuğun yüzü -z
            bool Durdu() => !c.Yuruyor && !DonuyorMu(c);

            Senaryo S(string ad, System.Action kur, System.Action basla, System.Func<bool> bitti = null, System.Action<float> zaman = null, float enCok = 8f)
                => new() { karakter = "Cocuk", ad = ad, kur = kur, basla = basla, bitti = bitti ?? Durdu, zaman = zaman, enCok = enCok };

            l.Add(S("duz_yurume", () => c.Yerles(C - yan * L, A(yan)), () => c.Yuru(C + yan * L, 0f)));
            l.Add(S("kosu", () => c.Yerles(C - yan * L, A(yan)), () => c.Yuru(C + yan * L, 0f, true)));
            l.Add(S("sinsi", () => c.Yerles(C - yan * L, A(yan)), () => c.Yuru(C + yan * L, 0f, sinsi: true)));
            l.Add(S("dur_kalk", () => c.Yerles(C - yan * L, A(yan)), () => c.Yuru(C, 0f).ChainDelay(0.5f).ChainCallback(c, u => u.Yuru(C + yan * L, 0f)),
                bitti: () => Time.time - t0 > 1f && Durdu()));
            l.Add(S("yay_donus90", () => c.Yerles(C - ileri * Li, A(-ileri)), () => c.Yuru(C - ileri * Li + yan * D, 0f)));
            l.Add(S("donus180", () => c.Yerles(C + yan * L * 0.64f, A(yan)), () => c.Yuru(C - yan * L * 0.82f, 0f)));
            l.Add(S("yerinde_donus90", () => c.Yerles(C, A(yan)), () => c.BakDon(C + ileri * 1.5f)));
            l.Add(S("yerinde_donus180", () => c.Yerles(C, A(yan)), () => c.BakDon(C - yan * 1.5f)));
            l.Add(S("hizli_donus90", () => c.Yerles(C, A(yan)), () => c.BakDon(C + ileri * 1.5f, false), bitti: () => Time.time - t0 > 0.5f));
            // eşyaya uzanma: en yakın sürüklenebilir eşya; önünde 1,2 m'den yürüyüp uzanır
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
                var on = C - duz; on.y = 0; on = on.sqrMagnitude > 0.001f ? on.normalized : -ileri;
                var varis = YolBulucu.BosYer(duz + on * 0.45f, on, 0.1f);
                var bas = YolBulucu.BosYer(duz + on * 1.6f, on, 0.1f);
                l.Add(S("uzanma", () => c.Yerles(bas, A(varis - bas)), () => c.Yuru(varis, 0f).ChainCallback(c, u => u.Uzan(hp)),
                    bitti: () => Time.time - t0 > 3.5f, enCok: 5f));
            }
            // köşeli yol (sabit tohum): yürüyerek ve koşarak
            var nk = new List<Vector3>();
            var rs = new System.Random(7);
            var tri = NavMesh.CalculateTriangulation();
            for (int i = 0; i < 4000 && tri.vertices.Length > 0; i++)
            {
                var a = tri.vertices[rs.Next(tri.vertices.Length)]; var b = tri.vertices[rs.Next(tri.vertices.Length)];
                if (!NavMesh.SamplePosition(a, out var ha, 0.3f, Suzgec) || !NavMesh.SamplePosition(b, out var hb, 0.3f, Suzgec)) continue;
                a = ha.position; b = hb.position; a.y = b.y = C.y;
                if ((a - bas0).sqrMagnitude > 6.25f || (b - bas0).sqrMagnitude > 6.25f) continue;
                float u = YolBulucu.Bul(a, b, nk);
                if (nk.Count < 3 || u < 2.5f || u > 4.2f) continue;
                var ilk = nk[0] - a; ilk.y = 0;
                var aa = a; var bb = b;
                l.Add(S("kose_yurume", () => c.Yerles(aa, A(ilk)), () => c.Yuru(bb, 0f)));
                l.Add(S("kose_kosu", () => c.Yerles(aa, A(ilk)), () => c.Yuru(bb, 0f, true)));
                break;
            }
            // ağır çekim: yürürken yavaşlar (bölümdeki gibi Yavasla), bir süre ağır, sonra normale döner
            l.Add(S("agir_cekim", () => c.Yerles(C - yan * L, A(yan)), () => c.Yuru(C + yan * L, 0f),
                zaman: s => { if (Gecti(s, 0.45f)) c.Yavasla(0.12f, 0.8f); if (Gecti(s, 3.2f)) c.Yavasla(1f, 0.25f); }, enCok: 12f));
            l.Add(S("agir_cekim_derin", () => c.Yerles(C - yan * L, A(yan)), () => c.Yuru(C + yan * L, 0f, true),
                zaman: s => { if (Gecti(s, 0.3f)) c.Yavasla(0.02f, 0.5f); if (Gecti(s, 3.5f)) c.Yavasla(1f, 0.25f); }, enCok: 14f));
            // hız ölçeği: yürüyüşte hareket hızı yarıya iner, sonra kademeli geri gelir
            l.Add(S("hiz_olcegi", () => c.Yerles(C - yan * L, A(yan)), () => c.Yuru(C + yan * L, 0f),
                zaman: s => { if (Gecti(s, 0.4f)) c.HareketHizi(0.5f); if (Gecti(s, 1.2f)) c.HareketHizi(0.75f); if (Gecti(s, 1.8f)) c.Yavasla(1f, 0.4f); }, enCok: 10f));

            // ---- anne: kapıdan girer, çocuğa döner (bölüm sonundaki gibi) ----
            if (y.Veri != null)
            {
                var kapi = y.Veri.anneYeri;
                l.Add(new Senaryo
                {
                    karakter = "Anne", ad = "anne_giris",
                    kur = () => { AnneTemizle(y); c.Yerles(C, A(kapi - C)); },
                    basla = () =>
                    {
                        AnneGelisi.Baslat(y.bolumKok, kapi, c.transform.position, false);
                        var ag = y.bolumKok.GetComponentInChildren<AnneGelisi>();
                        var an = ag != null ? ag.GetComponentInChildren<Animator>() : null;
                        if (an != null) karakterler.Add(Humanoid("Anne", an, an.transform));
                    },
                    bitti = () => Time.time - t0 > 5.5f, enCok = 7f
                });
            }

            // ---- kedi (seviyede varsa): kaçar (yerinde dönüş + koşu), oyuncağa koşar, ağır çekimde koşar ----
            var hv = Object.FindFirstObjectByType<Hayvan>();
            if (hv != null && hv.animator != null)
            {
                var kedi = Kedi(hv);
                karakterler.Add(kedi);
                var k0 = hv.transform.position;
                Vector3 Uzak(float m)
                {
                    // kediden m metre uzakta, yolu düz bir yer
                    for (int i = 0; i < 24; i++)
                    {
                        var d = Quaternion.Euler(0f, i * 15f, 0f) * Vector3.forward;
                        var p = k0 + d * m;
                        if (NavMesh.SamplePosition(p, out var h, 0.2f, NavMesh.AllAreas) && Mathf.Abs(h.position.y - k0.y) < 0.05f) return h.position;
                    }
                    return k0 + Vector3.forward * m;
                }
                var u1 = Uzak(1.8f);
                bool KediDurdu() => !KediHareketli(hv);
                l.Add(new Senaryo { karakter = "Kedi", ad = "kedi_kac", kur = () => KediYerles(hv, k0, u1 - k0, true), basla = () => hv.Kac(u1), bitti = KediDurdu, enCok = 6f });
                l.Add(new Senaryo { karakter = "Kedi", ad = "kedi_kac_geri", kur = () => KediYerles(hv, u1, u1 - k0, false), basla = () => hv.Kac(k0), bitti = KediDurdu, enCok = 6f });
                l.Add(new Senaryo
                {
                    karakter = "Kedi", ad = "kedi_agir_cekim", kur = () => KediYerles(hv, k0, u1 - k0, false),
                    basla = () => { Hayvan.HepsiYavasla(Hayvan.AgirOlcek, 0f); hv.Kac(u1); },
                    bitti = KediDurdu, enCok = 12f,
                });
            }
            return l;
        }

        static void KediYerles(Hayvan h, Vector3 p, Vector3 yon, bool ters)
        {
            Tween.StopAll(h.transform); Hayvan.HepsiYavasla(1f, 0f);
            yon.y = 0f; if (ters) yon = -yon;
            h.transform.SetPositionAndRotation(p, Quaternion.LookRotation(yon.sqrMagnitude > 0.001f ? yon.normalized : Vector3.forward));
            h.Uyan();
        }

        static bool KediHareketli(Hayvan h)
        {
            var f = typeof(Hayvan).GetField("hareket", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return f != null && f.GetValue(h) is Sequence s && s.isAlive;
        }

        static bool DonuyorMu(Cocuk c)
        {
            var f = typeof(Cocuk).GetField("donus", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            return f != null && f.GetValue(c) is Tween t && t.isAlive;
        }

        static void AnneTemizle(BolumYoneticisi y)
        {
            foreach (var ag in y.bolumKok.GetComponentsInChildren<AnneGelisi>(true)) Object.Destroy(ag.gameObject);
            karakterler.RemoveAll(k => k.ad == "Anne");
        }

        static float sonS;
        /// Senaryo zamanı bu karede s eşiğini geçti mi.
        static bool Gecti(float s, float esik) => sonS < esik && s >= esik;

        static void Adim()
        {
            if (!EditorApplication.isPlaying || liste == null) { Bitir(); return; }
            EditorApplication.QueuePlayerLoopUpdate();
            if (EditorApplication.timeSinceStartup < bekle) return;
            if (sira >= liste.Count) { Bitir(); return; }
            var s = liste[sira];
            try
            {
                switch (evre)
                {
                    case 0:
                        Tween.StopAll();
                        if (Y != null && Y.cocuk != null) { Y.cocuk.ilgiHedef = null; Y.cocuk.BalonGizle(true); }
                        s.kur();
                        evre = 1; bekle = EditorApplication.timeSinceStartup + 1.0; return;
                    case 1:
                        simdiki = s; govdeIz.Clear();
                        foreach (var k in karakterler) foreach (var b in k.kemikler) { b.basiyor = false; b.ilk = true; b.taban = float.MaxValue; }
                        t0 = Time.time; sonS = -1f; bitisT = -1f; cekSay = 0; cekT = -9f;
                        s.basla();
                        evre = 2; return;
                    case 2:
                        float gecen = Time.time - t0;
                        s.zaman?.Invoke(gecen); sonS = gecen;
                        if (cekAd.Contains(s.ad) && Time.frameCount != cekKare && Time.time - cekT >= (s.karakter == "Anne" ? 0.15f : CekAra) && cekSay < 24) { cekKare = Time.frameCount; cekT = Time.time; KareCek(s); }
                        if (bitisT < 0f && gecen > 0.15f && s.bitti()) bitisT = Time.time;
                        if ((bitisT >= 0f && Time.time - bitisT > 0.6f) || gecen > s.enCok)
                        {
                            SenaryoBitir(s, gecen > s.enCok);
                            sira++; evre = 0; bekle = EditorApplication.timeSinceStartup + 0.2;
                        }
                        return;
                }
            }
            catch (System.Exception e) { not.AppendLine("istisna " + s.ad + ": " + e.Message); Debug.LogException(e); simdiki = null; sira++; evre = 0; }
        }

        // ---------------- her kare: basma evreleri ----------------
        static Vector3 oncekiKok; static float oncekiYaw; static bool kokIlk = true;

        static void Kare()
        {
            if (!Suruyor || simdiki == null || evre != 2 || Time.deltaTime <= 0f) return;
            float dt = Time.deltaTime, t = Time.time - t0;
            foreach (var k in karakterler)
            {
                if (k.kok == null || !k.kok.gameObject.activeInHierarchy) continue;
                if (k.ad != simdiki.karakter) continue;
                float zemin = k.kok.position.y;
                if (k == karakterler.Find(x => x.ad == simdiki.karakter))
                {
                    var kp = k.kok.position; float yaw = k.kok.eulerAngles.y;
                    if (!kokIlk) govdeIz.Add((t, Yatay(kp - oncekiKok).magnitude / dt, Mathf.DeltaAngle(oncekiYaw, yaw) / dt));
                    oncekiKok = kp; oncekiYaw = yaw; kokIlk = false;
                }
                foreach (var b in k.kemikler)
                {
                    var p = b.t.position; float h = p.y - zemin;
                    if (izAd == simdiki.ad) iz.AppendLine($"{t:0.000};{b.ad};{h:0.0000};{p.x:0.0000};{p.z:0.0000};{k.kok.eulerAngles.y:0.0};{(k.an != null ? k.an.speed : 0f):0.000};{(k.an != null ? k.an.GetCurrentAnimatorStateInfo(0).shortNameHash : 0)}");
                    float vy = b.ilk ? 0f : (h - b.oncekiY) / dt; b.oncekiY = h; b.ilk = false;
                    if (h < b.taban) b.taban = h;
                    bool temas = h < b.taban + k.esik && Mathf.Abs(vy) < DikeyHiz;
                    if (temas && !b.basiyor) { b.basiyor = true; b.p0 = p; b.kok0 = k.kok.position; b.enCok = 0f; b.t0 = t; b.kare = 0; b.yaw0 = k.kok.eulerAngles.y; }
                    else if (temas) { b.enCok = Mathf.Max(b.enCok, Yatay(p - b.p0).magnitude); b.kare++; }
                    else if (b.basiyor) BasmaBitir(k, b, t);
                }
            }
        }

        static void BasmaBitir(Karakter k, Kemik b, float t)
        {
            b.basiyor = false;
            if (b.kare < 2) return; // (koşan kedinin basması 3-4 kare sürer)
            basmalar.Add(new Basma
            {
                karakter = k.ad, senaryo = simdiki.ad, kemik = b.ad, kayma = b.enCok * 100f, govde = Yatay(k.kok.position - b.kok0).magnitude * 100f,
                t0 = b.t0, t1 = t, donus = Mathf.Abs(Mathf.DeltaAngle(b.yaw0, k.kok.eulerAngles.y))
            });
        }

        static void SenaryoBitir(Senaryo s, bool zamanAsimi)
        {
            float t = Time.time - t0;
            foreach (var k in karakterler) if (k.ad == s.karakter) foreach (var b in k.kemikler) if (b.basiyor) BasmaBitir(k, b, t);
            // evre: gövde hızının senaryodaki tepesine göre (kalkış/sabit/duruş), dönüş ve yerinde duruş
            float vmax = govdeIz.Count > 0 ? govdeIz.Max(x => x.v) : 0f;
            float tTepe = govdeIz.Count > 0 ? govdeIz.First(x => x.v >= vmax * 0.9f).t : 0f;
            for (int i = 0; i < basmalar.Count; i++)
            {
                var m = basmalar[i]; if (m.senaryo != s.ad || m.evre != null) continue;
                var ara = govdeIz.Where(x => x.t >= m.t0 && x.t <= m.t1).ToList();
                float v = ara.Count > 0 ? ara.Average(x => x.v) : 0f;
                m.hiz = v;
                if (m.donus > 25f && v < 0.15f) m.evre = "yerinde_donus";
                else if (v < 0.03f) m.evre = "duruyor";
                else if (s.ad.StartsWith("agir")) m.evre = v < vmax * 0.5f ? "agir_cekim" : "agir_gecis";
                else if (v < vmax * 0.7f) m.evre = m.t0 < tTepe ? "kalkis" : "durus";
                else m.evre = m.donus > 20f ? "donerek" : "sabit";
                basmalar[i] = m;
            }
            if (zamanAsimi) not.AppendLine($"{s.ad}: zaman aşımı ({s.enCok} sn)");
            simdiki = null; kokIlk = true;
        }

        static void Bitir()
        {
            EditorApplication.update -= Adim; Application.onBeforeRender -= Kare;
            if (!Suruyor) return;
            Suruyor = false;
            // ayak kilidinin ölçtüğü parmak noktaları (ayak çerçevesinde; sıfırsa parmak kilidi çalışmıyor)
            var el = Y != null && Y.cocuk != null ? Y.cocuk.GetComponentInChildren<CocukElleri>() : null;
            var kf = typeof(CocukElleri).GetField("kilit", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (el != null && kf != null && kf.GetValue(el) is HumanoidAyakKilidi hk) not.AppendLine($"cocuk parmak noktası sol={hk.sol.parmak:F3} sag={hk.sag.parmak:F3}");
            var ak = Y != null && Y.bolumKok != null ? Y.bolumKok.GetComponentInChildren<AyakKilidiIK>() : null;
            var akf = typeof(AyakKilidiIK).GetField("kilit", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (ak != null && akf != null && akf.GetValue(ak) is HumanoidAyakKilidi ah) not.AppendLine($"anne parmak noktası sol={ah.sol.parmak:F3} sag={ah.sag.parmak:F3}");
            foreach (var (an, kip) in kullanim) if (an != null) an.cullingMode = kip;
            kullanim.Clear();
            Sonuc = Rapor();
            var yol = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, "Loglar", "AyakKaymasi.txt");
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(yol));
            System.IO.File.WriteAllText(yol, Sonuc);
            if (iz.Length > 0) { System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(yol), "AyakIz.csv"), "t;kemik;h;x;z;yaw;animHiz;durum\n" + iz); iz.Clear(); }
            Debug.Log("[AyakDenetimi] bitti → " + yol);
            if (Y != null) Y.enabled = true;
            if (SessionState.GetBool(KapatAnahtar, false)) { SessionState.SetBool(KapatAnahtar, false); EditorApplication.isPlaying = false; }
        }

        const float HedefOrt = 1.5f, HedefEnCok = 3f;

        static string Rapor()
        {
            var r = new StringBuilder();
            r.AppendLine($"Ayak kayması denetimi — {etiket} — {System.DateTime.Now:yyyy-MM-dd HH:mm}");
            r.AppendLine("Basma: kemik zemine en alttaki seviyesinin 1,2 cm (kedi 0,8 cm) içinde ve dikey hızı < 0,25 m/sn; kayma = temas noktasından en çok yatay uzaklaşma.");
            r.AppendLine($"Hedef: basma başına ortalama ≤ {HedefOrt} cm, en kötü ≤ {HedefEnCok} cm.");
            r.Append(not);
            r.AppendLine();
            void Tablo(string baslik, System.Func<Basma, string> grup)
            {
                r.AppendLine("== " + baslik);
                r.AppendLine($"{"karakter",-8} {"grup",-18} {"n",4} {"ort cm",7} {"enCok cm",8} {"govde cm",8} {"hiz m/s",7}  durum");
                foreach (var g in basmalar.GroupBy(b => (b.karakter, grup(b))).OrderBy(g => g.Key.karakter).ThenBy(g => g.Key.Item2))
                {
                    float o = g.Average(x => x.kayma), e = g.Max(x => x.kayma);
                    bool tamam = o <= HedefOrt && e <= HedefEnCok;
                    r.AppendLine($"{g.Key.karakter,-8} {g.Key.Item2,-18} {g.Count(),4} {o,7:0.00} {e,8:0.00} {g.Average(x => x.govde),8:0.0} {g.Average(x => x.hiz),7:0.00}  {(tamam ? "TAMAM" : "AŞIYOR")}");
                }
                r.AppendLine();
            }
            Tablo("karakter × senaryo", b => b.senaryo);
            Tablo("karakter × evre", b => b.evre ?? "?");
            Tablo("karakter × kemik", b => b.kemik);
            r.AppendLine("== en kötü 25 basma");
            foreach (var b in basmalar.OrderByDescending(x => x.kayma).Take(25))
                r.AppendLine($"{b.karakter} {b.senaryo} {b.kemik} {b.evre} t={b.t0:0.00}-{b.t1:0.00} kayma={b.kayma:0.00}cm govde={b.govde:0.0}cm hiz={b.hiz:0.00} donus={b.donus:0}");
            return r.ToString();
        }

        static Vector3 Yatay(Vector3 v) { v.y = 0f; return v; }
    }
}
