using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Fizikli bahçe hortumu + su jeti (Seviye 27, 2026-12-16; kullanıcı: "gerçek fizikle uzanan ve gerçek su fışkırtan bir hortum").
    /// AkisKonisi'nin nişanını kullanır, görseli kendisi çizer:
    ///  - Tabanca: basılı tutulunca makaradaki yuvasından azıcık kalkar, ağzı nişana döner (tepme titremesi, ağzı suyun çıkış yönünde);
    ///    havada süzülmez (2026-12-26, test 27-120: görünmez bir elle havada tutuluyordu). Bırakınca yuvasına oturur.
    ///  - Hortum: makaranın çıkışından tabancanın arkasına ip benzetimi (Verlet; düğümler arası uzunluk korunur, yere değer, sürüklenir,
    ///    sallanır). Makara uzaklığa göre hortum salar/toplar. Boru biçiminde örgü her karede yeniden yazılır (küçük: 20 halka x 8 köşe).
    ///  - Su: tabancadan hedefe balistik yay (yerçekimi), yay boyunca giderek genişleyen titrek bir su borusu; açılınca ucu ilerler,
    ///    kapanınca kuyruğu kopup düşer. Değdiği yerde sıçrama ve damlalar (Parcacik havuzu).
    /// Performans: hortum yalnız hareket ederken (akış ya da bırakıştan sonraki 2,5 sn) hesaplanır; durunca Update boş döner.
    /// </summary>
    [RequireComponent(typeof(AkisKonisi))]
    public class Hortum : MonoBehaviour
    {
        [Header("Parçalar")]
        public Transform tabanca;
        [Tooltip("Hortumun makaradan çıktığı yer (yerel, makara kökü)")] public Vector3 cikisYerel = new(0f, 0.2f, -0.05f);
        [Tooltip("Hortumun tabancaya girdiği yer (tabancanın yerelinde)")] public Vector3 girisYerel = new(0f, -0.02f, -0.06f);
        public Material hortumMalzeme, suMalzeme;

        [Header("Hortum")]
        public int dugum = 20;
        public float kalinlik = 0.022f, enAzUzunluk = 0.45f, enCokUzunluk = 2.6f, sarkma = 1.35f;

        [Header("Tutuş ve su")]
        [Tooltip("Eski: tabanca havada tutuluyordu (2026-12-26'dan beri kullanılmıyor; tabanca makaradaki yuvasında döner)")] public float tutOne = 0.75f, tutYukseklik = 0.75f;
        public float suKalinlik = 0.034f, suYayilma = 0.05f;

        AkisKonisi akis;
        Vector3 dinlenYer; Quaternion dinlenAci; Transform tabancaEbeveyn;
        Vector3 tYer, tHiz; Quaternion tAci; bool dinlende = true;
        Vector3[] d, dOnce; float uzunluk, uyanik;
        Mesh hortumAg, suAg; Vector3[] hk, sk; Vector3[] hn, sn;
        const int Kose = 8, SuHalka = 18;
        float suOn, suKuyruk; bool suAcik; Vector3 suBas, suHiz; float suT; float sonSicrama, sonDamla;
        static readonly Vector3 G = new(0f, -9.81f, 0f);

        void Awake()
        {
            akis = GetComponent<AkisKonisi>();
            akis.disGorsel = true; akis.donen = null; // tabancayı biz döndürürüz
            if (tabanca != null)
            {
                tabancaEbeveyn = tabanca.parent;
                dinlenYer = tabanca.localPosition; dinlenAci = tabanca.localRotation;
                tYer = tabanca.position; tAci = tabanca.rotation;
            }
            d = new Vector3[dugum]; dOnce = new Vector3[dugum];
            AgKur(ref hortumAg, "HortumAg", hortumMalzeme, dugum, out hk, out hn);
            AgKur(ref suAg, "SuAg", suMalzeme, SuHalka, out sk, out sn);
            uzunluk = enAzUzunluk;
            DugumleriSer();
            HortumYaz();
            uyanik = 0.5f;
        }

        void AgKur(ref Mesh ag, string ad, Material m, int halka, out Vector3[] k, out Vector3[] n)
        {
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(transform, false);
            // köşeler dünya konumunda yazılır: örgü nesnesi dünyanın başında, dönüşsüz
            g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            ag = new Mesh { name = ad }; ag.MarkDynamic();
            k = new Vector3[halka * Kose]; n = new Vector3[halka * Kose];
            var ucg = new int[(halka - 1) * Kose * 6]; int t = 0;
            for (int i = 0; i < halka - 1; i++)
                for (int j = 0; j < Kose; j++)
                {
                    int a = i * Kose + j, b = i * Kose + (j + 1) % Kose, c = a + Kose, e = b + Kose;
                    ucg[t++] = a; ucg[t++] = c; ucg[t++] = b; ucg[t++] = b; ucg[t++] = c; ucg[t++] = e;
                }
            ag.vertices = k; ag.normals = n; ag.triangles = ucg;
            g.GetComponent<MeshFilter>().sharedMesh = ag;
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (ad == "SuAg") { r.enabled = false; suR = r; }
        }

        Vector3 Cikis => transform.TransformPoint(cikisYerel);
        Vector3 Giris => tabanca != null ? tabanca.TransformPoint(girisYerel) : transform.position;

        /// Düğümler makaradan tabancaya yere sarkık dizilir (başlangıç ve sıçrama önleme).
        void DugumleriSer()
        {
            Vector3 a = Cikis, b = Giris;
            for (int i = 0; i < dugum; i++)
            {
                float t = i / (float)(dugum - 1);
                var p = Vector3.Lerp(a, b, t); p.y = Mathf.Max(kalinlik, p.y - Mathf.Sin(t * Mathf.PI) * 0.15f);
                d[i] = dOnce[i] = p;
            }
        }

        void Update()
        {
            bool ak = akis.Akiyor;
            float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
            if (ak) uyanik = 2.5f;
            TabancaYonet(ak, dt);
            SuYonet(ak, dt);
            if (uyanik <= 0f) return;
            uyanik -= dt;
            HortumAdim(dt);
            HortumYaz();
        }

        // ---------------- tabanca ----------------
        void TabancaYonet(bool ak, float dt)
        {
            if (tabanca == null) return;
            if (ak)
            {
                dinlende = false;
                var hedef = akis.GorselHedef;
                var kok = transform.position;
                var yon = hedef - kok; yon.y = 0f;
                float yatay = yon.magnitude;
                yon = yatay > 0.01f ? yon / yatay : transform.forward;
                // makaradaki yuvasında kalır: 4 cm kalkar, nişana doğru 5 cm eğilir (makaraya gömülmeden döner)
                var tut = tabancaEbeveyn.TransformPoint(dinlenYer) + Vector3.up * 0.04f + yon * 0.05f;
                tut += Random.insideUnitSphere * 0.004f; // tepme: su basıncı tabancayı hafif titretir
                tYer = Vector3.SmoothDamp(tYer, tut, ref tHiz, 0.12f, 6f, dt);
                tabanca.position = tYer;
                var cikis = suHiz.sqrMagnitude > 0.01f ? suHiz.normalized : (hedef - tYer).normalized;
                tAci = Quaternion.Slerp(tAci, Quaternion.LookRotation(cikis, Vector3.up), 1f - Mathf.Exp(-14f * dt));
                tabanca.rotation = tAci;
            }
            else if (!dinlende)
            {
                // makaraya geri döner
                var yer = tabancaEbeveyn.TransformPoint(dinlenYer); var aci = tabancaEbeveyn.rotation * dinlenAci;
                tYer = Vector3.SmoothDamp(tYer, yer, ref tHiz, 0.16f, 5f, dt);
                tAci = Quaternion.Slerp(tAci, aci, 1f - Mathf.Exp(-10f * dt));
                tabanca.SetPositionAndRotation(tYer, tAci);
                if ((tYer - yer).sqrMagnitude < 0.0001f)
                {
                    dinlende = true;
                    tabanca.localPosition = dinlenYer; tabanca.localRotation = dinlenAci;
                    Ses.Cal3B(Ses.Tur.Tik, tYer, 0.5f, 0.8f, 6f);
                }
            }
            else { tYer = tabanca.position; tAci = tabanca.rotation; tHiz = Vector3.zero; }
        }

        // ---------------- hortum (Verlet ip) ----------------
        void HortumAdim(float dt)
        {
            Vector3 a = Cikis, b = Giris;
            // makara uzaklığa göre hortum salar/toplar (gerilmesin, yerde biraz bolluk kalsın)
            float hedefBoy = Mathf.Clamp(Vector3.Distance(a, b) * sarkma, enAzUzunluk, enCokUzunluk);
            uzunluk = Mathf.MoveTowards(uzunluk, hedefBoy, dt * 3f);
            float parca = uzunluk / (dugum - 1);
            float zemin = kalinlik * 0.5f;
            var g = G * (dt * dt);
            for (int i = 1; i < dugum - 1; i++)
            {
                var p = d[i]; var v = (p - dOnce[i]) * 0.97f; // hava sürtünmesi
                if (p.y <= zemin + 0.002f) { v.x *= 0.8f; v.z *= 0.8f; } // yerde sürtünür, kayıp gitmez
                dOnce[i] = p; d[i] = p + v + g;
            }
            d[0] = a; d[dugum - 1] = b;
            for (int it = 0; it < 10; it++)
            {
                for (int i = 0; i < dugum - 1; i++)
                {
                    var f = d[i + 1] - d[i]; float m = f.magnitude; if (m < 1e-5f) continue;
                    var duz = f * ((m - parca) / m * 0.5f);
                    if (i != 0) d[i] += duz;
                    if (i + 1 != dugum - 1) d[i + 1] -= duz;
                }
                d[0] = a; d[dugum - 1] = b;
                for (int i = 1; i < dugum - 1; i++) if (d[i].y < zemin) d[i].y = zemin;
            }
        }

        void HortumYaz()
        {
            BoruYaz(hortumAg, hk, hn, d, dugum, i => kalinlik * 0.5f);
        }

        /// Noktalar boyunca boru: her halka teğete dik düzlemde, paralel taşınan çerçeveyle (bükülürken burulmaz).
        static void BoruYaz(Mesh ag, Vector3[] k, Vector3[] n, Vector3[] p, int sayi, System.Func<int, float> yaricap)
        {
            Vector3 onceki = Vector3.up;
            for (int i = 0; i < sayi; i++)
            {
                var t = (i < sayi - 1 ? p[i + 1] - p[i] : p[i] - p[i - 1]);
                if (i > 0 && i < sayi - 1) t = p[i + 1] - p[i - 1];
                if (t.sqrMagnitude < 1e-8f) t = Vector3.forward;
                t.Normalize();
                var yan = Vector3.Cross(t, onceki); if (yan.sqrMagnitude < 1e-6f) yan = Vector3.Cross(t, Vector3.right);
                yan.Normalize(); var ust = Vector3.Cross(yan, t); onceki = ust;
                float r = yaricap(i);
                for (int j = 0; j < Kose; j++)
                {
                    float a = j / (float)Kose * Mathf.PI * 2f;
                    var nn = yan * Mathf.Cos(a) + ust * Mathf.Sin(a);
                    k[i * Kose + j] = p[i] + nn * r; n[i * Kose + j] = nn;
                }
            }
            ag.vertices = k; ag.normals = n;
        }

        // ---------------- su ----------------
        readonly Vector3[] suN = new Vector3[SuHalka];

        void SuYonet(bool ak, float dt)
        {
            if (tabanca == null || suAg == null) return;
            var r = suR;
            if (ak)
            {
                var uc = akis.uc != null ? akis.uc.position : tabanca.position;
                var hedef = akis.GorselHedef;
                float mesafe = Vector3.Distance(uc, hedef);
                float T = 0.22f + mesafe * 0.11f; // uçuş süresi: uzaksa daha yüksek yay
                suBas = uc; suT = T;
                suHiz = (hedef - uc - 0.5f * G * T * T) / T;
                if (!suAcik) { suAcik = true; suOn = 0f; suKuyruk = 0f; }
                suOn = Mathf.Min(1f, suOn + dt / Mathf.Max(0.1f, T * 0.7f)); // ucu ilerler
                suKuyruk = 0f;
                if (suOn >= 1f && Time.time - sonSicrama > 0.07f)
                {
                    sonSicrama = Time.time;
                    Parcacik.Tutam(hedef, new Color(0.68f, 0.86f, 1f), 3, 0.45f, 0.22f, 0.03f, 0.5f);
                }
                if (Time.time - sonDamla > 0.11f)
                {
                    sonDamla = Time.time;
                    // yay boyunca kopan damla: yere düşer
                    float u = Random.Range(0.25f, 0.9f) * T;
                    var p = suBas + suHiz * u + 0.5f * G * u * u;
                    var yer = new Vector3(p.x + Random.Range(-0.08f, 0.08f), 0.01f, p.z + Random.Range(-0.08f, 0.08f));
                    Parcacik.Ucur(p, yer, new Color(0.62f, 0.84f, 1f), 0.022f, Mathf.Sqrt(2f * Mathf.Max(0.05f, p.y) / 9.81f), 0f);
                }
            }
            else if (suAcik)
            {
                // kapanınca kuyruk kopar, son su yayın sonuna doğru akıp biter
                suKuyruk = Mathf.Min(1f, suKuyruk + dt / 0.22f);
                if (suKuyruk >= 1f) suAcik = false;
            }
            if (r != null) r.enabled = suAcik && suOn > suKuyruk + 0.01f;
            if (!suAcik) return;

            float zaman = Time.time;
            for (int i = 0; i < SuHalka; i++)
            {
                float f = Mathf.Lerp(suKuyruk, suOn, i / (float)(SuHalka - 1));
                float u = f * suT;
                var p = suBas + suHiz * u + 0.5f * G * u * u;
                // titrek su: yay boyunca hafif dalga (uca doğru artar)
                p += new Vector3(Mathf.Sin(zaman * 23f + f * 17f), Mathf.Sin(zaman * 19f + f * 13f), Mathf.Cos(zaman * 21f + f * 11f)) * (0.006f * f);
                suN[i] = p;
            }
            BoruYaz(suAg, sk, sn, suN, SuHalka, i =>
            {
                float f = Mathf.Lerp(suKuyruk, suOn, i / (float)(SuHalka - 1));
                return suKalinlik * 0.5f + suYayilma * 0.5f * f * f + 0.002f * Mathf.Sin(zaman * 31f + i);
            });
        }

        MeshRenderer suR;

        void OnDisable()
        {
            if (tabanca != null && tabancaEbeveyn != null) { tabanca.localPosition = dinlenYer; tabanca.localRotation = dinlenAci; dinlende = true; }
            suAcik = false; if (suR != null) suR.enabled = false;
        }

        void OnDestroy()
        {
            if (hortumAg != null) Destroy(hortumAg);
            if (suAg != null) Destroy(suAg);
        }
    }
}
