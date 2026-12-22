using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;
using PrimeTween;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Çocuk hareketi kanıtı (geliştirici aracı, 2026-12-22; kullanıcı: "her koşulda GIF ile göster"). Play'de bir seviye açar, bölüm
    /// planını durdurur ve çocuğa sabit koşullar oynatır (kısa/orta/uzun yürüyüş, koşu, sinsi, yerinde ve yürürken dönüş, köşe,
    /// kalkış/duruş, hız geçişi, ağır çekime giriş/çıkış, kapı geçidi, tırmanma, uzanma, alma, zıplama, eğilme, tepkiler).
    /// Oyun zamanı sabit adımla ilerler (Time.captureFramerate): ölçüm ve kareler tekrarlanabilir. Her koşul için:
    ///  - ayak ölçümü (her karede, IK ve LateUpdate bittikten sonra): basan kemiğin (bilek + parmak, iki ayak) zemindeki kayması
    ///    (ortalama / en kötü), zemine gömülme, duruşta havada kalma, bacak gerilmesi, kare arası sıçrama;
    ///  - iki açıdan kare dizisi: oyun kamerası (oyun_NNNN.jpg) ve yakın yan açı (yan_NNNN.jpg; basan ayağın parmak hizasına zemine
    ///    çizgi konur: ayak çizgiden ayrılıyorsa kayıyor demektir).
    /// Çıktı: Captures/&lt;tarih&gt;_CocukHareket/&lt;etiket&gt;/&lt;koşul&gt;/… ve olcum.jsonl (koşul başına satır). GIF'i ffmpeg kurar
    /// (Araclar/Hareket/kanit_gif.py). Yalnız editörde; oyun bu kodu kullanmaz.
    /// </summary>
    [InitializeOnLoad]
    public static partial class HareketKanit
    {
        const string A_Bekle = "HareketKanit.Bekle", A_Etiket = "HareketKanit.Etiket", A_Seviye = "HareketKanit.Seviye", A_Grup = "HareketKanit.Grup",
            A_Sadece = "HareketKanit.Sadece", A_Kare = "HareketKanit.Kare";
        /// Oyun zamanı adımı (kare/sn) ve kaç karede bir görüntü (60 / 3 = 20 kare/sn GIF).
        public const int Hz = 60, KareAdimi = 3;
        const float Esik = 0.012f, DikeyHiz = 0.25f;
        public const float HedefOrt = 1.5f, HedefEnCok = 3f;

        public static bool Suruyor { get; private set; }
        public static string Durum { get; private set; } = "";
        public static string Klasor { get; private set; } = "";

        static HareketKanit()
        {
            if (SessionState.GetBool(A_Bekle, false)) { EditorApplication.update -= AcilisBekle; EditorApplication.update += AcilisBekle; }
        }

        /// Koşulları başlatır. grup: "genel" (yürüyüş, dönüş, ağır çekim, tepkiler), "esya" (alma, tırmanma), "kapi" (iki odalı seviyede geçit). sadece: virgüllü koşul adları (boş: hepsi).
        /// kare: görüntü de çekilsin mi (false: yalnız ölçüm). Play değilse Play'e girer.
        public static string Baslat(string etiket, int seviye, string grup = "genel", string sadece = "", bool kare = true)
        {
            if (Suruyor) return "zaten sürüyor";
            SessionState.SetString(A_Etiket, etiket); SessionState.SetInt(A_Seviye, seviye); SessionState.SetString(A_Grup, grup);
            SessionState.SetString(A_Sadece, sadece ?? ""); SessionState.SetBool(A_Kare, kare);
            SessionState.SetBool(A_Bekle, true);
            acildi = false; menuZamani = 0;
            Durum = "açılış bekleniyor";
            if (!EditorApplication.isPlaying) { EditorApplication.isPlaying = true; return "Play açılıyor"; }
            EditorApplication.update -= AcilisBekle; EditorApplication.update += AcilisBekle;
            return "başladı";
        }

        /// Play'de editör arka plandayken oyun döngüsünü sürer (ölçüm dışı beklemeler için).
        public static void Pompa(bool ac) { EditorApplication.update -= PompaAdim; if (ac) EditorApplication.update += PompaAdim; }
        static void PompaAdim() { if (EditorApplication.isPlaying) EditorApplication.QueuePlayerLoopUpdate(); }

        // ---------------- açılış: ana menü → seviye ----------------
        static double menuZamani, acZamani; static bool acildi;
        static BolumYoneticisi Y => BolumYoneticisi.Etkin;

        static void AcilisBekle()
        {
            if (!EditorApplication.isPlaying)
            {
                if (!EditorApplication.isPlayingOrWillChangePlaymode) { EditorApplication.update -= AcilisBekle; SessionState.SetBool(A_Bekle, false); }
                return;
            }
            EditorApplication.QueuePlayerLoopUpdate();
            Application.runInBackground = true;
            double t = EditorApplication.timeSinceStartup;
            int no = SessionState.GetInt(A_Seviye, 2);
            if (!acildi)
            {
                var oa = Object.FindFirstObjectByType<OyunAkisi>();
                // ana menü açık (ilk açılış) ya da bir seviye zaten oynanıyor (aynı Play'de ikinci çağrı)
                bool seviyede = Y != null && Y.cocuk != null && Y.Veri != null;
                if (oa == null || Object.FindFirstObjectByType<StudyoAcilisi>() != null || !(oa.anaEkran.gameObject.activeSelf || seviyede)) { menuZamani = 0; return; }
                if (menuZamani == 0) menuZamani = t;
                if (t - menuZamani < 1.6) return;
                Time.timeScale = 1f;
                SeviyeTest.Ac(no);
                acildi = true; acZamani = t;
                return;
            }
            var y = Y; var bl = BolumListesi.Ornek;
            string beklenen = bl != null && no - 1 < bl.bolumler.Length ? bl.bolumler[no - 1].name : null;
            if (y == null || y.cocuk == null || y.Veri == null || (beklenen != null && y.Veri.name != beklenen)) { acZamani = t; return; }
            if (t - acZamani < 2.5) return;
            EditorApplication.update -= AcilisBekle;
            SessionState.SetBool(A_Bekle, false);
            acildi = false; menuZamani = 0;
            try { Kur(); }
            catch (System.Exception e) { Debug.LogException(e); Durum = "başlatılamadı: " + e.Message; Suruyor = true; Bitir(); }
        }

        // ---------------- koşul ----------------
        class Kosul
        {
            public string ad;
            public System.Action kur, basla;
            public System.Func<bool> bitti;
            public System.Action<float> zaman;
            public float enCok = 9f, sonBekle = 0.8f, kurBekle = 0.9f;
            /// Yan kameranın baktığı yönün tersi (kamera odak + yanYon*uzak'ta durur); sıfırsa hareket yönüne dik seçilir.
            public Vector3 yanYon;
            /// Yan kameranın çocuğa uzaklığı (m).
            public float uzak = 2.1f;
        }

        class Kemik
        {
            public string ad; public Transform t; public bool parmak, sol;
            public float taban = float.MaxValue, oncekiY, refY; public bool ilk = true;
            public bool basiyor; public Vector3 p0, kok0, onceki, oncekiV; public float enCok, t0; public int kare; public bool vVar;
            public GameObject cizgi;
        }

        struct Basma { public string kemik; public float kayma, govde, t0, t1; }

        static List<Kosul> liste; static Kosul simdiki;
        static readonly List<Kemik> kemikler = new();
        static readonly List<Basma> basmalar = new();
        static readonly List<string> olaylar = new();
        static int sira, evre, sonKare, kareNo, kareSay; static float evreT, t0, bitisT, sonS;
        static string etiket, grup; static bool kareCek;
        static Cocuk c; static Animator an;
        static Transform kalca, solUst, solAlt, solAyak, sagUst, sagAlt, sagAyak;
        static float gomulme, havada, sicrama, gergin, yol, vMax, yawMax; static int gerginKare, olcumKare;
        static Vector3 oncekiKok; static float oncekiYaw; static bool kokIlk;
        static AnimatorCullingMode eskiKip; static int eskiCapture; static float eskiZaman;
        static Camera kamOyun, kamYan; static RenderTexture rtOyun, rtYan; static Texture2D txOyun, txYan;
        static Transform cizgiKok; static Material cizgiSol, cizgiSag;
        static readonly StringBuilder kareMeta = new(), ayakGunluk = new();
        static readonly List<GameObject> gecici = new();
        static FieldInfo fOlcek; static PropertyInfo pOlcek; static MethodInfo mGecit;

        static NavMeshQueryFilter Suzgec => new() { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };
        static float A(Vector3 d) => Quaternion.LookRotation(-d).eulerAngles.y; // çocuğun yüzü -z
        static Vector3 Yatay(Vector3 v) { v.y = 0f; return v; }
        static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);

        static void Kur()
        {
            kutuVar = false;
            etiket = SessionState.GetString(A_Etiket, "deneme"); grup = SessionState.GetString(A_Grup, "genel"); kareCek = SessionState.GetBool(A_Kare, true);
            var y = Y; c = y.cocuk; an = c.animator;
            y.enabled = false; Tween.StopAll(y);
            Time.timeScale = 1f;
            Klasor = System.IO.Path.Combine(System.IO.Directory.GetParent(Application.dataPath).FullName, "Captures",
                System.DateTime.Now.ToString("yyyy-MM-dd") + "_CocukHareket", etiket).Replace('\\', '/');
            System.IO.Directory.CreateDirectory(Klasor);
            kemikler.Clear();
            foreach (var (b, n, parmak, sol) in new[] { (HumanBodyBones.LeftFoot, "SolAyak", false, true), (HumanBodyBones.RightFoot, "SagAyak", false, false),
                         (HumanBodyBones.LeftToes, "SolParmak", true, true), (HumanBodyBones.RightToes, "SagParmak", true, false) })
            {
                var t = an.GetBoneTransform(b); if (t != null) kemikler.Add(new Kemik { ad = n, t = t, parmak = parmak, sol = sol });
            }
            kalca = an.GetBoneTransform(HumanBodyBones.Hips);
            solUst = an.GetBoneTransform(HumanBodyBones.LeftUpperLeg); solAlt = an.GetBoneTransform(HumanBodyBones.LeftLowerLeg); solAyak = an.GetBoneTransform(HumanBodyBones.LeftFoot);
            sagUst = an.GetBoneTransform(HumanBodyBones.RightUpperLeg); sagAlt = an.GetBoneTransform(HumanBodyBones.RightLowerLeg); sagAyak = an.GetBoneTransform(HumanBodyBones.RightFoot);
            pOlcek = typeof(Cocuk).GetProperty("HizOlcegi", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            fOlcek = typeof(Cocuk).GetField("hizOlcek", BindingFlags.Instance | BindingFlags.NonPublic);
            mGecit = grup == "kapi" ? typeof(BolumYoneticisi).GetMethod("GecitGuncelle", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public) : null;
            eskiKip = an.cullingMode; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            if (EvKamerasi.Etkin != null) EvKamerasi.Etkin.SonucOdak(true); // oyun kamerası çocuğu kadrajda tutar (sonuç anındaki gibi)
            liste = grup == "kapi" ? KosullarKapi(y) : grup == "esya" ? KosullarEsya(y) : grup == "fener" ? KosullarFener(y) : grup == "tutus" ? KosullarTutus(y) : KosullarGenel(y);
            var sadece = SessionState.GetString(A_Sadece, "");
            if (!string.IsNullOrEmpty(sadece)) { var ad = new HashSet<string>(sadece.Split(',')); liste.RemoveAll(x => !ad.Contains(x.ad)); }
            if (kareCek) KameraKur();
            eskiCapture = Time.captureFramerate; Time.captureFramerate = Hz;
            sira = 0; evre = 0; sonKare = -1; Suruyor = true; Durum = $"0/{liste.Count}";
            EditorApplication.update -= Adim; EditorApplication.update += Adim;
            Debug.Log($"[HareketKanit] {liste.Count} koşul başladı ({etiket}/{grup}) → {Klasor}");
        }

        static float Olcek()
        {
            if (pOlcek != null) return (float)pOlcek.GetValue(c);
            return fOlcek != null ? (float)fOlcek.GetValue(c) : 1f;
        }

        static void KameraKur()
        {
            var ana = Camera.main;
            kamOyun = new GameObject("tmpKanitOyun").AddComponent<Camera>(); kamOyun.CopyFrom(ana); kamOyun.enabled = false;
            kamYan = new GameObject("tmpKanitYan").AddComponent<Camera>(); kamYan.CopyFrom(ana); kamYan.enabled = false;
            kamYan.fieldOfView = 34f; kamYan.nearClipPlane = 0.05f;
            rtOyun = new RenderTexture(360, 640, 24) { antiAliasing = 2 }; rtYan = new RenderTexture(480, 360, 24) { antiAliasing = 4 };
            txOyun = new Texture2D(360, 640, TextureFormat.RGB24, false); txYan = new Texture2D(480, 360, TextureFormat.RGB24, false);
            cizgiKok = new GameObject("tmpKanitCizgi").transform; cizgiKok.gameObject.SetActive(false);
            var sh = Shader.Find("Universal Render Pipeline/Unlit");
            cizgiSol = new Material(sh); cizgiSol.SetColor("_BaseColor", new Color(0.05f, 0.75f, 0.95f));
            cizgiSag = new Material(sh); cizgiSag.SetColor("_BaseColor", new Color(1f, 0.45f, 0.05f));
            foreach (var k in kemikler)
            {
                if (!k.parmak) continue;
                var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.Destroy(g.GetComponent<Collider>());
                g.name = "cizgi_" + k.ad; g.transform.SetParent(cizgiKok, false); g.transform.localScale = new Vector3(0.006f, 0.002f, 0.2f);
                g.GetComponent<Renderer>().sharedMaterial = k.sol ? cizgiSol : cizgiSag; g.SetActive(false);
                k.cizgi = g;
            }
        }

        // ---------------- koşul listeleri ----------------
        static bool Duz(Vector3 a, Vector3 b)
        {
            var n = new List<Vector3>();
            if (!NavMesh.SamplePosition(a, out _, 0.06f, Suzgec)) return false;
            float u = YolBulucu.Bul(a, b, n);
            return n.Count == 1 && Mathf.Abs(u - Vector3.Distance(a, b)) < 0.05f && (n[0] - b).sqrMagnitude < 0.01f;
        }

        static bool Donuyor()
        {
            var p = typeof(Cocuk).GetProperty("Donuyor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            if (p != null) return (bool)p.GetValue(c);
            var f = typeof(Cocuk).GetField("donus", BindingFlags.Instance | BindingFlags.NonPublic);
            return f != null && f.GetValue(c) is Tween t && t.isAlive;
        }

        static bool Durdu() => !c.Yuruyor && !Donuyor();
        static bool Gecti(float s, float esik) => sonS < esik && s >= esik;

        static Kosul S(string ad, System.Action kur, System.Action basla, System.Func<bool> bitti = null, System.Action<float> zaman = null, float enCok = 9f, float sonBekle = 0.8f)
            => new() { ad = ad, kur = kur, basla = basla, bitti = bitti ?? Durdu, zaman = zaman, enCok = enCok, sonBekle = sonBekle };

        static void GeciciTemizle()
        {
            foreach (var g in gecici) if (g != null) Object.Destroy(g);
            gecici.Clear();
        }

        /// Köşeli yol: yol haritasının köşe noktalarından (sabit tohum) uzunluğu [enAz, enCok] ve en az 'kose' noktalı, ana odadaki
        /// en uzun çift.
        static bool KoseliYol(float enAz, float enCok, int kose, int tohum, out Vector3 a, out Vector3 b, out Vector3 ilk)
        {
            a = b = ilk = default;
            var nk = new List<Vector3>(); var rs = new System.Random(tohum);
            var tri = NavMesh.CalculateTriangulation();
            float y = c.transform.position.y; float eniyi = -1f;
            var s4 = Y.Veri.odaSiniri;
            for (int i = 0; i < 8000 && tri.vertices.Length > 0; i++)
            {
                var p = tri.vertices[rs.Next(tri.vertices.Length)]; var q = tri.vertices[rs.Next(tri.vertices.Length)];
                if (!NavMesh.SamplePosition(p, out var hp, 0.3f, Suzgec) || !NavMesh.SamplePosition(q, out var hq, 0.3f, Suzgec)) continue;
                p = hp.position; q = hq.position; p.y = q.y = y;
                if (p.x < s4.x || p.x > s4.y || p.z < s4.z || p.z > s4.w || q.x < s4.x || q.x > s4.y || q.z < s4.z || q.z > s4.w) continue; // ana odada
                float u = YolBulucu.Bul(p, q, nk);
                if (nk.Count < kose || u < enAz || u > enCok) continue;
                if (u > eniyi) { eniyi = u; a = p; b = q; ilk = Yatay(nk[0] - p); }
            }
            return eniyi > 0f;
        }

        static Vector3 C, ileri, yan, solUc, sagUc; static float L, Li, D, yer;

        /// Koşulların oynadığı yer: oda ortasına en yakın, bütün düz çizgileri yürünebilir merkez (bulunmazsa çizgiler kısalır).
        static void MerkezBul(BolumYoneticisi y)
        {
            L = 1.1f; Li = 0.8f; D = 1.4f;
            yer = c.transform.position.y;
            var s4 = y.Veri.odaSiniri;
            var bas0 = new Vector3((s4.x + s4.y) * 0.5f, yer, (s4.z + s4.w) * 0.5f);
            // eksenler oyun kamerasının YERİNE göre (yeri seviyede sabit; açısı çocuğu izlediği için değişir)
            ileri = Yatay(bas0 - Camera.main.transform.position).normalized;
            yan = Vector3.Cross(Vector3.up, ileri).normalized;
            C = bas0; bool bulundu = false;
            for (int deneme = 0; deneme < 4 && !bulundu; deneme++)
            {
                float k = 1f - deneme * 0.15f;
                float l1 = L * k, li = Li * k, d1 = D * k;
                for (float r = 0f; r <= 2f && !bulundu; r += 0.1f)
                    for (int a = 0; a < 24 && !bulundu; a++)
                    {
                        var p = bas0 + Quaternion.Euler(0f, a * 15f, 0f) * Vector3.forward * r;
                        if (Duz(p - yan * l1, p + yan * l1) && Duz(p - ileri * li, p - ileri * li + yan * d1) && Duz(p + yan * l1 * 0.64f, p - yan * l1 * 0.82f)
                            && Duz(p - yan * l1, p) && Duz(p, p + yan * l1) && Duz(p, p + ileri * li) && Duz(p, p - ileri * li)) { C = p; bulundu = true; L = l1; Li = li; D = d1; }
                        if (r == 0f) break;
                    }
            }
            solUc = C - yan * L; sagUc = C + yan * L;
            olaylar.Add($"seviye={(y.Veri != null ? y.Veri.name : "?")} merkez={C} bulundu={bulundu} L={L:0.00} Li={Li:0.00}");
        }

        static List<Kosul> KosullarGenel(BolumYoneticisi y)
        {
            var l = new List<Kosul>();
            MerkezBul(y);

            // --- yürüyüş: kısa / orta / uzun, koşu, sinsi ---
            l.Add(S("yuru_kisa", () => c.Yerles(C - yan * 0.25f, A(yan)), () => c.Yuru(C + yan * 0.25f, 0f)));
            l.Add(S("yuru_orta", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f)));
            if (KoseliYol(5f, 9f, 2, 11, out var ua, out var ub, out var uilk) || KoseliYol(4.5f, 9f, 1, 11, out ua, out ub, out uilk))
            {
                l.Add(S("yuru_uzun", () => c.Yerles(ua, A(uilk)), () => c.Yuru(ub, 0f), enCok: 14f));
                l.Add(S("kosu_uzun", () => c.Yerles(ua, A(uilk)), () => c.Yuru(ub, 0f, true), enCok: 12f));
                olaylar.Add($"uzun yol a={ua} b={ub} boy={YolBulucu.Bul(ua, ub, new List<Vector3>()):0.00}");
            }
            else olaylar.Add("uzun yol bulunamadı");
            l.Add(S("kosu", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, true)));
            l.Add(S("sinsi", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, sinsi: true)));
            l.Add(S("yuru_yavas", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, false, 0.6f)));

            // --- kalkış / duruş, hız geçişi ---
            l.Add(S("baslama_durma", () => c.Yerles(solUc, A(yan)), () => c.Yuru(C, 0f).ChainDelay(0.6f).ChainCallback(c, u => u.Yuru(sagUc, 0f)),
                bitti: () => Time.time - t0 > 1.2f && Durdu()));
            l.Add(S("yuru_kos_gecis", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f),
                zaman: s => { if (Gecti(s, 0.9f)) c.Yuru(sagUc, 0f, true); }));
            l.Add(S("kos_yuru_gecis", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, true),
                zaman: s => { if (Gecti(s, 0.8f)) c.Yuru(sagUc, 0f); }));

            // --- yerinde dönüşler ---
            l.Add(S("yerinde_don90_sag", () => c.Yerles(C, A(yan)), () => c.BakDon(C - ileri * 1.5f), sonBekle: 1f));
            l.Add(S("yerinde_don90_sol", () => c.Yerles(C, A(yan)), () => c.BakDon(C + ileri * 1.5f), sonBekle: 1f));
            l.Add(S("yerinde_don180", () => c.Yerles(C, A(yan)), () => c.BakDon(C - yan * 1.5f), sonBekle: 1f));
            l.Add(S("yerinde_don45", () => c.Yerles(C, A(yan)), () => c.BakDon(C + yan * 1.5f + ileri * 1.5f), sonBekle: 1f));
            l.Add(S("hizli_don90", () => c.Yerles(C, A(yan)), () => c.BakDon(C + ileri * 1.5f, false), bitti: () => Time.time - t0 > 0.6f));

            // --- yürürken dönüşler ---
            l.Add(S("yola_cikis_90", () => c.Yerles(C - ileri * Li, A(-ileri)), () => c.Yuru(C - ileri * Li + yan * D, 0f)));
            l.Add(S("yola_cikis_180", () => c.Yerles(C + yan * L * 0.64f, A(yan)), () => c.Yuru(C - yan * L * 0.82f, 0f)));
            l.Add(S("yururken_keskin_90", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f),
                zaman: s => { if (Gecti(s, 1.1f)) c.Yuru(C + ileri * Li, 0f); }));
            l.Add(S("yururken_geri_180", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f),
                zaman: s => { if (Gecti(s, 1.2f)) c.Yuru(solUc, 0f); }));
            l.Add(S("kosarken_keskin_90", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, true),
                zaman: s => { if (Gecti(s, 0.9f)) c.Yuru(C + ileri * Li, 0f, true); }));
            if (KoseliYol(2.5f, 4.2f, 3, 7, out var ka, out var kb, out var kilk) || KoseliYol(2.2f, 4.5f, 2, 7, out ka, out kb, out kilk))
            {
                l.Add(S("kose_yurume", () => c.Yerles(ka, A(kilk)), () => c.Yuru(kb, 0f), enCok: 10f));
                l.Add(S("kose_kosu", () => c.Yerles(ka, A(kilk)), () => c.Yuru(kb, 0f, true), enCok: 10f));
            }

            // --- ağır çekim: giriş ve çıkış (bölümdeki gibi Yavasla) ---
            l.Add(S("agir_yuru", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f),
                zaman: s => { if (Gecti(s, 0.5f)) c.Yavasla(0.12f, 0.8f); if (Gecti(s, 3.4f)) c.Yavasla(1f, 0.25f); }, enCok: 14f));
            l.Add(S("agir_kos", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, true),
                zaman: s => { if (Gecti(s, 0.45f)) c.Yavasla(0.06f, 0.8f); if (Gecti(s, 3.6f)) c.Yavasla(1f, 0.25f); }, enCok: 14f));
            l.Add(S("agir_kos_derin_ani", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, true),
                zaman: s => { if (Gecti(s, 0.4f)) c.Yavasla(0.02f, 0.5f); if (Gecti(s, 3.2f)) c.Yavasla(1f, 0f); }, enCok: 14f));
            l.Add(S("hiz_olcegi", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f),
                zaman: s => { if (Gecti(s, 0.4f)) c.HareketHizi(0.5f); if (Gecti(s, 1.2f)) c.HareketHizi(0.75f); if (Gecti(s, 1.8f)) c.Yavasla(1f, 0.4f); }, enCok: 12f));

            // --- zıplama, eğilme, dans ---
            l.Add(S("zipla", () => c.Yerles(C, A(-ileri)), () => c.Zipla(0.5f), bitti: () => Time.time - t0 > 2.2f));
            l.Add(S("kos_zipla", () => c.Yerles(solUc, A(yan)), () => c.Yuru(C + yan * 0.3f, 0f, true).ChainCallback(c, u => u.Zipla(0.5f)), bitti: () => Time.time - t0 > 4f));
            l.Add(S("egil_ara", () => c.Yerles(C, A(yan)), () => c.Eylem("Ara", C + yan), bitti: () => Time.time - t0 > 4.6f));
            l.Add(S("egil_sev", () => c.Yerles(C, A(yan)), () => c.Eylem("Sev", C - ileri), bitti: () => Time.time - t0 > 5.2f));
            l.Add(S("dans", () => c.Yerles(C, A(-ileri)), () => c.Eylem("Dans", C - ileri), bitti: () => Time.time - t0 > 4.4f));

            // --- tepkiler ve yürüyüşle geçişleri ---
            l.Add(S("yururken_saskin_devam", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f),
                zaman: s => { if (Gecti(s, 1.0f)) c.Saskin(); if (Gecti(s, 2.6f)) c.Yuru(sagUc, 0f); }, bitti: () => Time.time - t0 > 2.8f && Durdu(), enCok: 9f));
            l.Add(S("kosarken_bozuldu_devam", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f, true),
                zaman: s => { if (Gecti(s, 0.8f)) c.Bozuldu(false, false); if (Gecti(s, 2.4f)) c.Yuru(solUc, 0f, true); }, bitti: () => Time.time - t0 > 2.6f && Durdu(), enCok: 9f));
            l.Add(S("tepki_sevin", () => c.Yerles(C, A(-ileri)), () => c.Sevin(), bitti: () => Time.time - t0 > 2.6f));
            l.Add(S("tepki_agla", () => c.Yerles(C, A(-ileri)), () => c.Hareket("Agla"), bitti: () => Time.time - t0 > 2.6f));
            l.Add(S("tepki_somurt_yuru", () => c.Yerles(C, A(-ileri)), () => c.Hareket("Somurt"),
                zaman: s => { if (Gecti(s, 1.5f)) c.Yuru(sagUc, 0f); }, bitti: () => Time.time - t0 > 1.7f && Durdu()));
            l.Add(S("tepki_heyecan_kos", () => c.Yerles(C, A(-ileri)), () => c.Heyecanlan(),
                zaman: s => { if (Gecti(s, 1.3f)) c.Yuru(solUc, 0f, true); }, bitti: () => Time.time - t0 > 1.5f && Durdu()));
            l.Add(S("tepki_kikir_niyet", () => c.Yerles(C, A(-ileri)), () => c.Niyetlen(sagUc),
                zaman: s => { if (Gecti(s, 1.6f)) c.Yuru(sagUc, 0f, false, 1f, true); }, bitti: () => Time.time - t0 > 1.8f && Durdu()));
            l.Add(S("yururken_reddet", () => c.Yerles(solUc, A(yan)), () => c.Yuru(sagUc, 0f),
                zaman: s => { if (Gecti(s, 0.9f)) c.Reddet(C - ileri); }));
            l.Add(S("dururken_reddet", () => c.Yerles(C, A(yan)), () => c.Reddet(C - ileri), bitti: () => Time.time - t0 > 3f));
            l.Add(S("dusun_don", () => c.Yerles(C, A(yan)), () => { c.Dusun(); c.BakDon(C - yan * 1.5f); }, bitti: () => Time.time - t0 > 3f));
            return l;
        }

        const string PfTop = "Assets/_Oyun/Prefablar/Oyuncak/KucukTop.prefab", PfAyi = "Assets/_Oyun/Prefablar/Oyuncak/Ayi.prefab",
            PfBardak = "Assets/_Oyun/Prefablar/Esya/PlastikBardak.prefab", PfTabure = "Assets/_Oyun/Prefablar/Esya/Tabure.prefab";

        /// Ortak kütüphaneden eşya üretir (seviyenin içeriğinden bağımsız, her koşuda aynı).
        static SurukleEsya Uret(string yol, Vector3 p)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            var g = Object.Instantiate(pf, Y.bolumKok); g.name = "tmpKanit_" + pf.name;
            g.transform.SetPositionAndRotation(p, Quaternion.identity);
            if (g.TryGetComponent<Rigidbody>(out var rb)) { rb.position = p; rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
            gecici.Add(g);
            return g.GetComponent<SurukleEsya>();
        }

        /// Geçici katı kutu (masa, basamak): yol haritasında oyulur (çocuk çevresinden dolaşır, içine girmez).
        static GameObject Kutu(string ad, Vector3 taban, Vector3 boyut, Color renk)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = ad; g.transform.SetParent(Y.bolumKok, true);
            g.transform.localScale = boyut; g.transform.position = taban + Vector3.up * boyut.y * 0.5f;
            g.GetComponent<Renderer>().material.color = renk;
            var o = g.AddComponent<NavMeshObstacle>(); o.shape = NavMeshObstacleShape.Box; o.carving = true; o.carveOnlyStationary = false;
            gecici.Add(g);
            return g;
        }

        /// Eşya koşulları (ortak kütüphaneden üretilen eşyalarla): uzanma, tek el yerden ×2 ve yüksekten, iki el, kucakta yürüme,
        /// düşen hedefi kapma, basamağa tırmanma, tabureyi taşıyıp tırmanma.
        static List<Kosul> KosullarEsya(BolumYoneticisi y)
        {
            var l = new List<Kosul>();
            MerkezBul(y);
            bool alBitti = false; SurukleEsya e = null;
            var ahsap = new Color(0.72f, 0.56f, 0.4f);
            void AlKos(SurukleEsya es, bool saril = true)
            {
                var n = es.Yaklasma(c.transform.position, es.yaricap + 0.2f);
                c.Yuru(n, 0f, true).ChainCallback(c, u => u.Al(es, () => alBitti = true, saril));
            }

            l.Add(S("uzanma", () => { e = Uret(PfTop, C + yan * 0.95f + Vector3.up * 0.1f); c.Yerles(solUc, A(yan)); },
                () => c.Yuru(C + yan * 0.5f, 0f).ChainCallback(c, u => u.Uzan(e.transform.position)), bitti: () => Time.time - t0 > 4.2f, enCok: 6f));
            for (int i = 0; i < 2; i++)
                l.Add(S(i == 0 ? "al_tek_yer_a" : "al_tek_yer_b", () => { alBitti = false; e = Uret(PfTop, C + yan * 0.6f + Vector3.up * 0.1f); c.Yerles(C - yan * 0.7f, A(yan)); },
                    () => AlKos(e), bitti: () => alBitti, enCok: 9f, sonBekle: 1.4f));
            l.Add(S("al_tek_yuksek", () =>
                {
                    alBitti = false;
                    Kutu("tmpKanitMasa", C + yan * 0.85f, new Vector3(0.4f, 0.5f, 0.5f), ahsap);
                    e = Uret(PfBardak, C + yan * 0.72f + Vector3.up * 0.52f); c.Yerles(C - yan * 0.8f, A(yan));
                },
                () => AlKos(e), bitti: () => alBitti, enCok: 9f, sonBekle: 1.4f));
            l.Add(S("al_iki_el", () => { alBitti = false; e = Uret(PfAyi, C + yan * 0.6f + Vector3.up * 0.05f); c.Yerles(C - yan * 0.7f, A(yan)); },
                () => AlKos(e), bitti: () => alBitti, enCok: 10f, sonBekle: 1.6f));
            // kucakta taşıyarak yürür, bırakır (alma kayıt dışı: kur sırasında)
            l.Add(new Kosul
            {
                ad = "kucak_yuru", kurBekle = 5.5f,
                kur = () => { alBitti = false; e = Uret(PfAyi, C + yan * 0.75f + Vector3.up * 0.05f); c.Yerles(C + yan * 0.2f, A(yan)); c.Al(e, () => alBitti = true, false); },
                basla = () => c.Yuru(solUc, 0f).ChainCallback(c, u => u.ElindekiniAt()), bitti = Durdu, enCok = 9f, sonBekle = 1.4f
            });
            // düşen hedefi kapma (BolumYoneticisi.DustuYakala sırası): heyecanlanır, hızlı döner, 0,7 sn sonra koşar, kapar
            l.Add(S("dusen_kap", () => { alBitti = false; e = null; c.Yerles(C - yan * 0.8f, A(-ileri)); },
                () =>
                {
                    e = Uret(PfTop, C + yan * 0.9f + ileri * 0.3f + Vector3.up * 1.3f);
                    Tween.Delay(c, 0.85f, u =>
                    {
                        u.Heyecanlan(); u.ilgiHedef = e.transform; u.BakDon(e.transform.position, adimli: false);
                        Tween.Delay(u, 0.7f, v => AlKos(e, false));
                    });
                }, bitti: () => alBitti, enCok: 10f, sonBekle: 1.4f));
            // basamağa tırmanma (Kaza.tirmanYeri gibi: koşar, üstüne çıkar, uzanır)
            l.Add(S("tirman", () => { Kutu("tmpKanitBasamak", C + yan * 0.75f, new Vector3(0.44f, 0.3f, 0.44f), ahsap); c.Yerles(solUc, A(yan)); },
                () =>
                {
                    var ust = C + yan * 0.75f + Vector3.up * 0.3f; var hp = ust + yan * 0.6f + Vector3.up * 0.9f;
                    var onu = YolBulucu.Kirp(c.transform.position, ust - Vector3.up * 0.3f);
                    c.Yuru(onu, 0f, true).ChainCallback(c, u => u.Tirman(ust, hp).ChainCallback(u, v => v.Uzan(hp)));
                }, bitti: () => Time.time - t0 > 5.5f, enCok: 7.5f));
            // tabureyi taşıyıp tırmanma (BolumYoneticisi.TasiVeTirman sırası)
            l.Add(S("tabure_tasi_tirman", () => { alBitti = false; e = Uret(PfTabure, C - yan * 0.2f + ileri * 0.5f + Vector3.up * 0.05f); c.Yerles(solUc, A(yan)); },
                () =>
                {
                    var tas = e;
                    var n = tas.Yaklasma(c.transform.position, tas.yaricap + 0.2f);
                    c.Yuru(n, 0f, true).ChainCallback(c, u => u.Al(tas, () =>
                    {
                        var koy = C + yan * 0.8f; var hp = koy + yan * 0.6f + Vector3.up * 1.2f;
                        var dur = koy - yan * (tas.yaricap + 0.32f);
                        u.Yuru(dur, 0f).ChainCallback(u, t =>
                        {
                            t.BakDon(koy); t.ElindekiniSal(); tas.YereKoy(koy, 0.4f);
                            Tween.Delay(t, 0.5f, v => v.Tirman(new Vector3(koy.x, tas.UstYukseklik(), koy.z), hp).ChainCallback(v, w => { w.Uzan(hp); alBitti = true; }));
                        });
                    }, false));
                }, bitti: () => alBitti, enCok: 16f, sonBekle: 1.5f));
            return l;
        }

        /// Yanan fener çocuğa verilir (A4, 2026-12-22: Sv36/Sv39'da fener ters tutuluyordu): seviyenin kendi feneri (yoksa B5_Fener) yakılır,
        /// huzmesi oyundaki gibi başka bir noktaya çevrilir (B5_Karanlik/B5_DuvarAyi Yonelt), çocuk alır, doğrulur, yürür ve döner.
        /// Fener camı (huzme) her karede çocuğun önüne bakmalı; olcum.jsonl'a huzme ile çocuğun önü arasındaki en büyük açı yazılır.
        static List<Kosul> KosullarFener(BolumYoneticisi y)
        {
            var l = new List<Kosul>();
            MerkezBul(y);
            bool alBitti = false, yuruBitti = false; SurukleEsya e = null; B5_FenerIsigi fi = null;
            void Hazirla(bool sapmis)
            {
                alBitti = false; yuruBitti = false;
                e = null;
                if (sapmis) { try { e = Etkilesimli.Bul("fener") as SurukleEsya; } catch (System.Exception) { e = null; } } // seviyenin kendi feneri
                if (e == null) e = Uret("Assets/_Oyun/Prefablar/Esya/B5_Fener.prefab", C); // ikinci koşul: yeni fener (öncekini çocuk aldı)
                var p = C + yan * 0.6f + Vector3.up * 0.06f;
                e.transform.SetParent(Y.bolumKok, true);
                e.transform.SetPositionAndRotation(p, Quaternion.LookRotation(-ileri));
                if (e.TryGetComponent<Rigidbody>(out var rb)) { rb.position = p; rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }
                fi = e.GetComponent<B5_FenerIsigi>();
                if (fi != null)
                {
                    typeof(B5_FenerIsigi).GetMethod("Yak", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(fi, null);
                    if (sapmis) fi.Yonelt(C - ileri * 2f - yan * 1.5f + Vector3.up * 1.8f); // sigorta kutusu / duvardaki ay gibi
                }
                c.Yerles(C - yan * 0.7f, A(yan));
            }
            void Basla()
            {
                var n = e.Yaklasma(c.transform.position, e.yaricap + 0.2f);
                c.Yuru(n, 0f, true).ChainCallback(c, u => u.Al(e, () =>
                {
                    alBitti = true;
                    u.Yuru(solUc, 0f).ChainCallback(u, v => v.Yuru(C + ileri * Li, 0f).ChainCallback(v, w => yuruBitti = true));
                }));
            }
            l.Add(S("fener_sapmis_huzme", () => Hazirla(true), Basla, bitti: () => yuruBitti && Durdu(), zaman: _ => FenerOlc(fi, alBitti), enCok: 18f, sonBekle: 1.2f));
            l.Add(S("fener_duz", () => Hazirla(false), Basla, bitti: () => yuruBitti && Durdu(), zaman: _ => FenerOlc(fi, alBitti), enCok: 18f, sonBekle: 1.2f));
            return l;
        }

        static float fenerEnKotu;
        /// Elde fener: huzme ekseni (gövde) ile çocuğun önü (hafif aşağı) arasındaki açı; alma bittikten sonra en kötüsü olaylara yazılır.
        static void FenerOlc(B5_FenerIsigi fi, bool elde)
        {
            if (fi == null || !elde) { fenerEnKotu = 0f; return; }
            var eksen = fi.transform.forward; // B5_Fener huzmesi kurulumda gövdenin +Z ekseninde (SahneKurucu.B5FenerKur)
            var on = (-c.transform.forward - Vector3.up * 0.25f).normalized; // yüz = kökün -z'si
            float a = Vector3.Angle(eksen, on);
            if (a > fenerEnKotu + 4f) { fenerEnKotu = a; olaylar.Add($"fener açı en kötü {a:0} derece (t={Time.time:0.00})"); }
        }

        /// İki odalı seviye: ana odadan yan odaya kapıdan geçer (yürüyerek gidiş, koşarak dönüş).
        static List<Kosul> KosullarKapi(BolumYoneticisi y)
        {
            var l = new List<Kosul>();
            if (!y.GecitUclari(out var ga, out var gb)) { olaylar.Add("geçit yok"); return l; }
            float yer = c.transform.position.y;
            Vector3 Nokta(Vector3 uc, Vector3 obur)
            {
                // kapı iç önünden odanın içine doğru ~1,6 m, yol haritasında
                var disari = Yatay(obur - uc).normalized; var best = uc; float en = 0f;
                for (int i = 0; i < 36; i++)
                {
                    var d = Quaternion.Euler(0f, i * 10f, 0f) * Vector3.forward;
                    if (Vector3.Dot(d, disari) > 0.2f) continue;
                    for (float m = 2.2f; m >= 1.0f; m -= 0.3f)
                    {
                        var p = uc + d * m;
                        if (!NavMesh.SamplePosition(p, out var h, 0.15f, Suzgec) || NavMesh.Raycast(uc, h.position, out _, Suzgec)) continue;
                        if (m > en) { en = m; best = h.position; }
                        break;
                    }
                }
                best.y = yer; return best;
            }
            var pa = Nokta(ga, gb); var pb = Nokta(gb, ga);
            olaylar.Add($"geçit ic0={ga} ic1={gb} a={pa} b={pb}");
            l.Add(new Kosul { ad = "kapi_gecit_yuru", kur = () => c.Yerles(pa, A(ga - pa)), basla = () => c.Yuru(pb, 0f), bitti = Durdu, enCok = 22f });
            l.Add(new Kosul { ad = "kapi_gecit_kos", kur = () => c.Yerles(pb, A(gb - pb)), basla = () => c.Yuru(pa, 0f, true), bitti = Durdu, enCok = 18f });
            // geçitteyken (iki oda arasında, görünmez) plan değişir: bölümdeki gibi önce Bozuldu, 1,4 sn sonra yeni hedefe (ilk odaya geri) yürür
            float gt = -1f;
            l.Add(new Kosul
            {
                ad = "kapi_gecitte_plan", kur = () => { gt = -1f; c.Yerles(pa, A(ga - pa)); }, basla = () => c.Yuru(pb, 0f), enCok = 24f, sonBekle = 1.2f,
                zaman = s =>
                {
                    if (gt < 0f && y.OdaDisinda(c.transform.position, 0.3f)) { gt = s; c.Bozuldu(false, false); }
                    if (gt >= 0f && Gecti(s, gt + 1.4f)) c.Yuru(pa, 0f);
                },
                bitti = () => gt >= 0f && Time.time - t0 > gt + 1.6f && Durdu()
            });
            // geçitteyken sonuç gelir (başarı): bölümdeki gibi Saskin, sonra sevinç
            l.Add(new Kosul
            {
                ad = "kapi_gecitte_tepki", kur = () => { gt = -1f; c.Yerles(pa, A(ga - pa)); }, basla = () => c.Yuru(pb, 0f), enCok = 24f, sonBekle = 1.2f,
                zaman = s =>
                {
                    if (gt < 0f && y.OdaDisinda(c.transform.position, 0.9f)) { gt = s; c.Saskin(); } // geçidin derininde (tam görünmezken)
                    if (gt >= 0f && Gecti(s, gt + 1.2f)) c.Sevin();
                },
                bitti = () => gt >= 0f && Time.time - t0 > gt + 4.5f && Durdu()
            });
            // elinde eşyayla geçit: eşya çocukla birlikte gizlenir ve görünür (geçitte havada süzülmez); gizliyken açık kalan parça sayılır
            int gizliKare = 0, acikParca = 0;
            l.Add(new Kosul
            {
                ad = "kapi_gecit_esyali", enCok = 22f,
                kur = () => { gizliKare = 0; acikParca = 0; c.Yerles(pa, A(ga - pa)); c.Tut(AssetDatabase.LoadAssetAtPath<GameObject>(PfTop)); },
                basla = () => c.Yuru(pb, 0f),
                zaman = s =>
                {
                    if (c.Gorunur) return;
                    gizliKare++;
                    foreach (var r in c.GetComponentsInChildren<Renderer>(true)) if (r.enabled && r.gameObject.activeInHierarchy) acikParca++;
                },
                bitti = () =>
                {
                    if (!Durdu()) return false;
                    olaylar.Add($"kapi_gecit_esyali: geçitte {gizliKare} kare gizli, o sırada açık kalan parça: {acikParca}");
                    return true;
                }
            });
            return l;
        }

        // ---------------- adım: her yeni oyun karesi ----------------
        static void Adim()
        {
            if (!EditorApplication.isPlaying || liste == null) { Bitir(); return; }
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount == sonKare) return;
            sonKare = Time.frameCount;
            if (sira >= liste.Count) { Bitir(); return; }
            var s = liste[sira];
            try
            {
                switch (evre)
                {
                    case 0:
                        Tween.StopAll();
                        GeciciTemizle();
                        c.ilgiHedef = null; c.BalonGizle(true); CocukIzi.Kaldir();
                        s.kur();
                        evre = 1; evreT = Time.time; return;
                    case 1:
                        if (Time.time - evreT < s.kurBekle) return;
                        simdiki = s; basmalar.Clear(); kareMeta.Clear(); ayakGunluk.Clear();
                        foreach (var k in kemikler) { k.basiyor = false; k.ilk = true; k.taban = float.MaxValue; k.vVar = false; k.refY = k.t.position.y - c.transform.position.y; if (k.cizgi != null) k.cizgi.SetActive(false); }
                        gomulme = havada = sicrama = gergin = yol = vMax = yawMax = 0f; gerginKare = olcumKare = 0; kokIlk = true;
                        kareNo = 0; kareSay = 0; kapaliKare = 0; kapaliSay = 0; kapatan = null;
                        if (kareCek)
                        {
                            var kl = Klasor + "/" + s.ad;
                            if (System.IO.Directory.Exists(kl)) System.IO.Directory.Delete(kl, true);
                            System.IO.Directory.CreateDirectory(kl);
                            YanYonSec(s);
                        }
                        // ön kayıt: başlamadan 0,3 sn duruş
                        evre = 2; evreT = Time.time; t0 = Time.time + 0.3f; return;
                    case 2:
                        if (Time.time < t0) { Olc(Time.time - t0); KareAl(s, Time.time - t0); return; }
                        sonS = -1f; bitisT = -1f;
                        s.basla();
                        evre = 3; Olc(0f); KareAl(s, 0f); return;
                    case 3:
                        float gecen = Time.time - t0;
                        if (mGecit != null) mGecit.Invoke(Y, null); // bölüm yöneticisi kapalı: geçit (kapılar, görünmezlik) elle sürülür
                        s.zaman?.Invoke(gecen); sonS = gecen;
                        if (KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.CocugaGec();
                        Olc(gecen); KareAl(s, gecen);
                        if (bitisT < 0f && gecen > 0.15f && s.bitti()) bitisT = Time.time;
                        if ((bitisT >= 0f && Time.time - bitisT > s.sonBekle) || gecen > s.enCok)
                        {
                            KosulBitir(s, gecen > s.enCok && bitisT < 0f);
                            sira++; evre = 0; Durum = $"{sira}/{liste.Count}";
                        }
                        return;
                }
            }
            catch (System.Exception e) { olaylar.Add("istisna " + s.ad + ": " + e.Message); Debug.LogException(e); simdiki = null; sira++; evre = 0; }
        }

        /// Yan kameranın yönü: hareket doğrultusuna dik iki yandan açık olanı (mobilya/duvar kapatmayan); sabit odak hesaplanır.
        static void YanYonSec(Kosul s)
        {
            var ana = Camera.main;
            var kamYon = Yatay(ana.transform.position - c.transform.position).normalized;
            var yuz = -c.transform.forward; // bakış
            var d1 = Vector3.Cross(Vector3.up, yuz).normalized; var d2 = -d1;
            if (Vector3.Dot(d1, kamYon) < Vector3.Dot(d2, kamYon)) { var g = d1; d1 = d2; d2 = g; }
            // oda içinde kalan (duvara sıkışmayan) ve önü açık olan yan; eşitse oyun kamerasına yakın yan
            var odak = c.transform.position + Vector3.up * 0.45f;
            float Puan(Vector3 d)
            {
                float m = Yatay(OdaIci(odak + d * s.uzak) - odak).magnitude;
                if (Physics.Raycast(odak, d, out var h, m, ~0, QueryTriggerInteraction.Ignore) && !h.collider.transform.IsChildOf(c.transform)) m = Mathf.Min(m, h.distance) * 0.5f;
                return m;
            }
            s.yanYon = Puan(d2) > Puan(d1) + 0.25f ? d2 : d1;
        }

        static Vector4 sonKutu; static bool kutuVar;
        /// Noktayı çocuğun bulunduğu odanın içine çeker (duvardan 0,18 m içeride); çocuk geçitteyse son oda.
        static Vector3 OdaIci(Vector3 p)
        {
            var y = Y; var cp = c.transform.position;
            if (!kutuVar || !y.OdaDisinda(cp)) { sonKutu = y.OdaKutusu(y.OdaNo(cp)); kutuVar = true; }
            const float pay = 0.18f;
            p.x = Mathf.Clamp(p.x, sonKutu.x + pay, sonKutu.y - pay); p.z = Mathf.Clamp(p.z, sonKutu.z + pay, sonKutu.w - pay);
            return p;
        }

        static Vector3 yanOdak; static float yanAci, yanUzak;

        /// Yan kameranın yeri: seçilen yanda, oda içinde; duvar yüzünden çocuğa 1,5 m'den yakın kalıyorsa öbür yan, o da olmazsa oda ortası yönü.
        static Vector3 YanYer(Kosul s)
        {
            var a = OdaIci(yanOdak + s.yanYon * s.uzak);
            if (Yatay(a - yanOdak).magnitude >= 1.5f) return a;
            var b = OdaIci(yanOdak - s.yanYon * s.uzak);
            if (Yatay(b - yanOdak).magnitude >= 1.5f) return b;
            var orta = new Vector3((sonKutu.x + sonKutu.y) * 0.5f, yanOdak.y, (sonKutu.z + sonKutu.w) * 0.5f);
            var d = Yatay(orta - yanOdak); d = d.sqrMagnitude > 0.01f ? d.normalized : s.yanYon;
            return OdaIci(yanOdak + d * s.uzak);
        }

        static void KareAl(Kosul s, float t)
        {
            if (!kareCek) return;
            if (kareNo++ % KareAdimi != 0) return;
            var ana = Camera.main; if (ana == null) return;
            // oyun kamerası
            kamOyun.CopyFrom(ana); kamOyun.enabled = false; kamOyun.targetTexture = rtOyun; kamOyun.aspect = 360f / 640f;
            kamOyun.Render(); kamOyun.targetTexture = null;
            Yaz(rtOyun, txOyun, $"{Klasor}/{s.ad}/oyun_{kareSay:0000}.jpg");
            // yan kamera: çocuğu izler (yumuşak), ayaklar görünür
            var hedef = c.transform.position + Vector3.up * 0.45f;
            yanOdak = kareSay == 0 ? hedef : Vector3.Lerp(yanOdak, hedef, 0.35f);
            // görüş kapanırsa (araya mobilya girdi) öbür yana geçer: ayaklar hep görünsün
            var yer = YanYer(s);
            if (!Kapali(yer)) kapaliKare = 0;
            else
            {
                kapaliSay++;
                if (++kapaliKare >= 3 || kareSay == 0)
                {
                    // sırayla öbür yan, çaprazlar, ön ve arka: ilk açık görüş
                    var eski = s.yanYon; bool bulundu = false;
                    foreach (float a in YanAdaylar)
                    {
                        s.yanYon = Quaternion.Euler(0f, a, 0f) * eski; var aday = YanYer(s);
                        if (Kapali(aday)) continue;
                        yer = aday; bulundu = true; break;
                    }
                    if (!bulundu) s.yanYon = eski;
                    kapaliKare = 0;
                }
            }
            var ky = Yatay(yer - yanOdak);
            float aci = Mathf.Atan2(ky.x, ky.z) * Mathf.Rad2Deg, uz = ky.magnitude;
            if (kareSay == 0) { yanAci = aci; yanUzak = uz; }
            else { yanAci = Mathf.LerpAngle(yanAci, aci, 0.12f); yanUzak = Mathf.Lerp(yanUzak, uz, 0.2f); }
            kamYan.transform.position = yanOdak + Quaternion.Euler(0f, yanAci, 0f) * Vector3.forward * yanUzak + Vector3.up * 0.1f; kamYan.transform.LookAt(yanOdak);
            cizgiKok.gameObject.SetActive(true);
            kamYan.targetTexture = rtYan; kamYan.aspect = 480f / 360f; kamYan.Render(); kamYan.targetTexture = null;
            cizgiKok.gameObject.SetActive(false);
            Yaz(rtYan, txYan, $"{Klasor}/{s.ad}/yan_{kareSay:0000}.jpg");
            kareMeta.Append(kareSay).Append('\t').Append(F(t)).Append('\t').Append(F(sonV)).Append('\t').Append(F(Olcek())).Append('\t').Append(F(an.speed)).Append('\n');
            kareSay++;
        }

        static int kapaliKare, kapaliSay; static string kapatan;
        static readonly float[] YanAdaylar = { 180f, 60f, -60f, 120f, -120f, 90f, -90f, 30f, -30f, 150f, -150f };
        /// Yan kameranın yerinden çocuğa (baş, gövde, ayak hizası) bakış kapalı mı: kalın ışın (masa ayağı gibi ince engeller de sayılır);
        /// çocuğun kendisi ve dibindeki şeyler (elindeki eşya, ayağının yanındaki top) sayılmaz.
        static bool Kapali(Vector3 yer)
        {
            var goz = yer + Vector3.up * 0.1f;
            for (int i = 0; i < 3; i++)
            {
                var hedef = yanOdak + Vector3.up * (0.4f - i * 0.375f);
                var d = hedef - goz; float m = d.magnitude - 0.45f;
                if (m <= 0.05f) continue;
                if (Physics.SphereCast(goz, 0.09f, d.normalized, out var h, m, ~0, QueryTriggerInteraction.Ignore) && !h.collider.transform.IsChildOf(c.transform))
                { kapatan = h.collider.name; return true; }
            }
            return false;
        }

        static void Yaz(RenderTexture rt, Texture2D tx, string yol)
        {
            var a = RenderTexture.active; RenderTexture.active = rt;
            tx.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); tx.Apply(); RenderTexture.active = a;
            System.IO.File.WriteAllBytes(yol, tx.EncodeToJPG(90));
        }

        static float sonV;

        // ---------------- ölçüm ----------------
        static void Olc(float t)
        {
            float dt = Time.deltaTime; if (dt <= 0f) return;
            var kok = c.transform; float zemin = kok.position.y;
            var kp = kok.position; float yaw = kok.eulerAngles.y;
            float v = 0f;
            if (!kokIlk)
            {
                v = Yatay(kp - oncekiKok).magnitude / dt; yol += Yatay(kp - oncekiKok).magnitude;
                vMax = Mathf.Max(vMax, v); yawMax = Mathf.Max(yawMax, Mathf.Abs(Mathf.DeltaAngle(oncekiYaw, yaw)) / dt);
            }
            oncekiKok = kp; oncekiYaw = yaw; kokIlk = false; sonV = v;
            olcumKare++;
            // bacak gerilmesi: kalça-bilek / (uyluk + baldır)
            float gs = Vector3.Distance(solUst.position, solAyak.position) / (Vector3.Distance(solUst.position, solAlt.position) + Vector3.Distance(solAlt.position, solAyak.position));
            float gr = Vector3.Distance(sagUst.position, sagAyak.position) / (Vector3.Distance(sagUst.position, sagAlt.position) + Vector3.Distance(sagAlt.position, sagAyak.position));
            float g = Mathf.Max(gs, gr); gergin = Mathf.Max(gergin, g); if (g > 0.9985f) gerginKare++;
            bool tirmanis = zemin > 0.15f || (simdiki != null && simdiki.ad.Contains("tirman"));
            // her karenin ayak günlüğü (ayak.tsv): t, kök x z, kalça yüksekliği, sonra her kemik x h z (m)
            ayakGunluk.Append(F(t)).Append('\t').Append(kp.x.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)).Append('\t').Append(kp.z.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)).Append('\t').Append((solUst.position.y - zemin).ToString("F3", System.Globalization.CultureInfo.InvariantCulture));
            foreach (var b in kemikler)
            {
                var p = b.t.position; float h = p.y - zemin;
                ayakGunluk.Append('\t').Append(p.x.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)).Append('\t').Append(h.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)).Append('\t').Append(p.z.ToString("F3", System.Globalization.CultureInfo.InvariantCulture));
                float vy = b.ilk ? 0f : (h - b.oncekiY) / dt; b.oncekiY = h;
                // kare arası sıçrama: kemiğin dünya hızındaki ani değişim (m/sn, kare başına)
                if (!b.ilk)
                {
                    var vel = (p - b.onceki) / dt;
                    if (b.vVar)
                    {
                        float dv = (vel - b.oncekiV).magnitude;
                        if (dv > sicrama) sicrama = dv;
                        if (dv > 2.2f && olaylar.Count < 400) olaylar.Add($"{simdiki.ad}: sıçrama {b.ad} t={t:0.00} dv={dv:0.00} m/sn");
                    }
                    b.oncekiV = vel; b.vVar = true;
                }
                b.onceki = p; b.ilk = false;
                if (h < b.taban) b.taban = h;
                if (!tirmanis) gomulme = Mathf.Max(gomulme, b.refY - h);
                bool temas = h < b.taban + Esik && Mathf.Abs(vy) < DikeyHiz;
                if (temas && !b.basiyor)
                {
                    b.basiyor = true; b.p0 = p; b.kok0 = kp; b.enCok = 0f; b.t0 = t; b.kare = 0;
                    if (b.cizgi != null)
                    {
                        // parmak hizasına, yan kameraya doğru uzanan çizgi (ayak kayarsa çizgiden ayrılır)
                        var yon = simdiki.yanYon.sqrMagnitude > 0.01f ? simdiki.yanYon : Vector3.right;
                        b.cizgi.transform.SetPositionAndRotation(new Vector3(p.x, zemin + 0.004f, p.z) + yon * 0.13f, Quaternion.LookRotation(yon));
                        b.cizgi.SetActive(true);
                    }
                }
                else if (temas) { b.enCok = Mathf.Max(b.enCok, Yatay(p - b.p0).magnitude); b.kare++; }
                else if (b.basiyor) BasmaBitir(b, t);
            }
            ayakGunluk.Append('\n');
        }

        static void BasmaBitir(Kemik b, float t)
        {
            b.basiyor = false;
            if (b.kare < 2) return;
            basmalar.Add(new Basma { kemik = b.ad, kayma = b.enCok * 100f, govde = Yatay(c.transform.position - b.kok0).magnitude * 100f, t0 = b.t0, t1 = t });
        }

        static void KosulBitir(Kosul s, bool zamanAsimi)
        {
            float t = Time.time - t0;
            foreach (var b in kemikler) if (b.basiyor) BasmaBitir(b, t);
            // duruşta havada kalma: son karede (durmuş) kemik yüksekliğinin duruş başvurusundan farkı
            float zemin = c.transform.position.y;
            bool tirmanis = zemin > 0.15f;
            if (!tirmanis && Durdu() && sonV < 0.02f)
                foreach (var b in kemikler) havada = Mathf.Max(havada, Mathf.Abs((b.t.position.y - zemin) - b.refY));
            float ort = basmalar.Count > 0 ? basmalar.Average(x => x.kayma) : 0f, en = basmalar.Count > 0 ? basmalar.Max(x => x.kayma) : 0f;
            var enKotu = basmalar.OrderByDescending(x => x.kayma).Take(4).Select(x => $"{x.kemik} t={F(x.t0)}-{F(x.t1)} {F(x.kayma)}cm govde={F(x.govde)}cm");
            var sb = new StringBuilder();
            sb.Append("{\"ad\":\"").Append(s.ad).Append("\",\"grup\":\"").Append(grup).Append("\",\"seviye\":\"").Append(Y.Veri != null ? Y.Veri.name : "?")
              .Append("\",\"n\":").Append(basmalar.Count).Append(",\"ort\":").Append(F(ort)).Append(",\"enCok\":").Append(F(en))
              .Append(",\"gomulme\":").Append(F(gomulme * 100f)).Append(",\"havada\":").Append(F(havada * 100f)).Append(",\"sicrama\":").Append(F(sicrama))
              .Append(",\"gergin\":").Append(F(gergin)).Append(",\"gerginKare\":").Append(gerginKare).Append(",\"kare\":").Append(olcumKare)
              .Append(",\"sure\":").Append(F(t)).Append(",\"yol\":").Append(F(yol)).Append(",\"vMax\":").Append(F(vMax)).Append(",\"yawMax\":").Append(F(yawMax))
              .Append(",\"zamanAsimi\":").Append(zamanAsimi ? "true" : "false").Append(",\"gif\":").Append(kareSay).Append(",\"yanKapali\":").Append(kapaliSay)
              .Append(",\"enKotu\":\"").Append(string.Join(" | ", enKotu)).Append("\"}\n");
            System.IO.File.AppendAllText(Klasor + "/olcum.jsonl", sb.ToString());
            if (kapaliSay > 0) olaylar.Add($"{s.ad}: yan görüş {kapaliSay} karede kapalı (son kapatan: {kapatan})");
            if (kareCek) System.IO.File.WriteAllText($"{Klasor}/{s.ad}/kare.tsv", kareMeta.ToString());
            if (kareCek) System.IO.File.WriteAllText($"{Klasor}/{s.ad}/ayak.tsv", ayakGunluk.ToString());
            simdiki = null;
        }

        static void Bitir()
        {
            EditorApplication.update -= Adim;
            if (!Suruyor) return;
            Suruyor = false;
            Time.captureFramerate = eskiCapture;
            if (an != null) an.cullingMode = eskiKip;
            GeciciTemizle();
            foreach (var o in new Object[] { kamOyun != null ? kamOyun.gameObject : null, kamYan != null ? kamYan.gameObject : null, cizgiKok != null ? cizgiKok.gameObject : null, rtOyun, rtYan, txOyun, txYan, cizgiSol, cizgiSag })
                if (o != null) Object.Destroy(o);
            kamOyun = kamYan = null; cizgiKok = null;
            if (!string.IsNullOrEmpty(Klasor)) System.IO.File.AppendAllLines(Klasor + "/not_" + grup + ".txt", olaylar);
            olaylar.Clear();
            if (EvKamerasi.Etkin != null) EvKamerasi.Etkin.SonucOdak(false);
            if (Y != null) Y.enabled = true;
            Durum = "bitti";
            Debug.Log("[HareketKanit] bitti → " + Klasor);
            Pompa(true); // Play açık kaldıkça oyun döngüsü sürsün (sonraki çağrı için)
        }
    }
}
