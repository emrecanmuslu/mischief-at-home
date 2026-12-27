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
    /// Çekme (kullanıcı bildirimi 2026-12-27, Seviye 49: "su doğrudan parmağın gittiği yere geliyor"): basılı tutup sürükleyince tabanca
    /// makaradan kopup yerde parmağa doğru çekilir, hortum makaradan uzar (tambur döner, cırcır tıkırdar, sarılı hortum incelir); tabanca
    /// nişanın "puskurtme" kadar gerisinde durur, su tabancanın ağzından nişana yay çizer. Uzama sınırında (enCokCekme ya da önündeki
    /// mobilya) hortum gerilir: dümdüz olur, tabanca titrer, makara sarsılır, gerilme sesi ve titreşim. Bırakınca tabanca yerde sürünerek
    /// makaraya döner, hortum sarılır (kurma sesi, tambur ters döner). Nişan ve hedef vurma AkisKonisi'nde, değişmedi.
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

        [Header("Çekme (2026-12-27)")]
        [Tooltip("Tabancanın makaradan yerde en uzak gidebileceği yatay mesafe (m)")] public float enCokCekme = 2.1f;
        [Tooltip("Tabanca nişanın bu kadar gerisinde durur: su bu mesafeyi uçar")] public float puskurtme = 0.9f;
        [Tooltip("Çekiş hızı (m/sn)")] public float cekHiz = 2.6f;
        [Tooltip("Yerde duran tabancanın kök yüksekliği (sapı yere değer)")] public float yerYukseklik = 0.19f;
        Transform tambur, sargi; float oncekiBoy, sonTikBoy, sonGerSes; bool gergin;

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
            uzunluk = oncekiBoy = sonTikBoy = enAzUzunluk;
            TamburKur();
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

        /// Makaranın tamburu (çark, mil, kol, sarılı hortum) çalışırken tek pivotta döner; sarılı hortum ayrı pivotta incelir/kalınlaşır.
        /// Model parçalarının kökü yerde, tambur ekseni yerel z, 0,2 m yükseklikte (HortumMakara modeli).
        void TamburKur()
        {
            var model = transform.Find("Model"); if (model == null) return;
            var merkez = transform.TransformPoint(new Vector3(0f, 0.2f, 0f));
            tambur = new GameObject("Tambur").transform; tambur.SetParent(transform, false); tambur.position = merkez;
            sargi = new GameObject("Sargi").transform; sargi.SetParent(tambur, false);
            foreach (var ad in new[] { "Cark", "Mil", "Kol", "Hortum" })
            {
                var t = model.Find(ad); if (t == null) continue;
                t.SetParent(ad == "Hortum" ? sargi : tambur, true);
            }
        }

        /// Hortum boyu değişince tambur döner (çevre ~0,12 m yarıçap), sarılı hortum incelir, her 18 cm'de cırcır tıkırdar.
        void TamburDondur()
        {
            float fark = uzunluk - oncekiBoy; oncekiBoy = uzunluk;
            if (tambur != null && Mathf.Abs(fark) > 1e-5f) tambur.Rotate(0f, 0f, fark / 0.12f * Mathf.Rad2Deg, Space.Self);
            if (sargi != null) { float o = Mathf.Lerp(1f, 0.7f, Mathf.InverseLerp(enAzUzunluk, enCokUzunluk, uzunluk)); sargi.localScale = new Vector3(o, o, 1f); }
            if (Mathf.Abs(uzunluk - sonTikBoy) > 0.18f)
            {
                bool cikiyor = uzunluk > sonTikBoy; sonTikBoy = uzunluk;
                Ses.Cal3B(Ses.Tur.Tik, Cikis, 0.32f, cikiyor ? 1.35f : 1.05f, 5f);
            }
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
            TamburDondur();
            HortumYaz();
        }

        // ---------------- tabanca ----------------
        void TabancaYonet(bool ak, float dt)
        {
            if (tabanca == null) return;
            if (ak)
            {
                if (dinlende) { dinlende = false; Ses.Cal3B(Ses.Tur.Tik, tabanca.position, 0.6f, 1.2f, 6f); } // tabanca yuvasından kalktı
                var hedef = akis.GorselHedef;
                var kok = transform.position;
                var yon = hedef - kok; yon.y = 0f;
                float yatay = yon.magnitude;
                yon = yatay > 0.01f ? yon / yatay : transform.forward;
                // tabanca nişanın gerisinde, yerde; yakın nişanda makaradan biraz çıkar
                float ist = yatay - puskurtme;
                if (ist < 0.35f) ist = Mathf.Min(0.35f, yatay * 0.5f);
                float sinir = enCokCekme;
                // önündeki alçak mobilyanın içinden geçmez: hortum orada gerilir (yalnız çekerken, kare başına tek tarama)
                var bas = kok + Vector3.up * 0.15f + yon * 0.3f;
                int n = Physics.SphereCastNonAlloc(bas, 0.06f, yon, tarama, sinir, ~0, QueryTriggerInteraction.Ignore);
                for (int k = 0; k < n; k++)
                {
                    var h = tarama[k];
                    if (h.collider.transform.IsChildOf(transform) || h.distance <= 0f) continue;
                    sinir = Mathf.Min(sinir, h.distance + 0.3f - 0.15f);
                }
                sinir = Mathf.Max(0.3f, sinir);
                // gerginlik yalnız hortum boyu yetmeyince (mobilya önünde tabanca durur ama hortum gerilmez: su yine yetişir)
                bool ger = ist >= enCokCekme - 0.02f;
                ist = Mathf.Min(ist, sinir);
                var yer = kok + yon * ist; yer.y = kok.y + yerYukseklik;
                var v = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.Veri : null;
                if (v != null && v.odaSiniri != Vector4.zero)
                {
                    var s4 = v.odaSiniri; float x0 = yer.x, z0 = yer.z;
                    yer.x = Mathf.Clamp(yer.x, s4.x + 0.2f, s4.y - 0.2f); yer.z = Mathf.Clamp(yer.z, s4.z + 0.2f, s4.w - 0.2f);
                    if (Mathf.Abs(x0 - yer.x) + Mathf.Abs(z0 - yer.z) > 0.01f) ger = true;
                }
                Gerginlik(ger);
                tYer = Vector3.SmoothDamp(tYer, yer, ref tHiz, 0.16f, cekHiz, dt);
                // tepme: su basıncı tabancayı titretir; gerginken daha çok (hortum çekiştirir)
                tabanca.position = tYer + Random.insideUnitSphere * (gergin ? 0.009f : 0.003f);
                // ağız suyun çıkış yönüne bakar; yerde durduğundan en çok 45° yukarı kalkar
                var cikis = suHiz.sqrMagnitude > 0.01f ? suHiz.normalized : (hedef - tYer).normalized;
                var duz = new Vector3(cikis.x, 0f, cikis.z); duz = duz.sqrMagnitude > 1e-4f ? duz.normalized : yon;
                float egim = Mathf.Clamp(Mathf.Asin(Mathf.Clamp(cikis.y, -1f, 1f)) * Mathf.Rad2Deg, -10f, 45f);
                tAci = Quaternion.Slerp(tAci, Quaternion.LookRotation(duz, Vector3.up) * Quaternion.Euler(-egim, 0f, 0f), 1f - Mathf.Exp(-12f * dt));
                tabanca.rotation = tAci;
            }
            else if (!dinlende)
            {
                if (gergin) Gerginlik(false);
                // bırakıldı: tabanca yerde sürünerek makaraya döner, en son yuvasına kalkar; hortum sarılır
                if (!geriSariyor) { geriSariyor = true; Ses.Cal3B(Ses.Tur.Kurma, transform.TransformPoint(new Vector3(0f, 0.2f, 0f)), 0.6f, 1.15f, 8f); }
                var yuva = tabancaEbeveyn.TransformPoint(dinlenYer); var aci = tabancaEbeveyn.rotation * dinlenAci;
                var yatay = tYer - transform.position; yatay.y = 0f;
                // makaraya 35 cm'den uzaktaysa yerde kalır (sürünür), yakına gelince yuvasına kalkar
                var hedef = yatay.magnitude > 0.35f ? new Vector3(yuva.x, transform.position.y + yerYukseklik, yuva.z) : yuva;
                tYer = Vector3.SmoothDamp(tYer, hedef, ref tHiz, 0.2f, 2.4f, dt);
                tAci = Quaternion.Slerp(tAci, aci, 1f - Mathf.Exp(-8f * dt));
                tabanca.SetPositionAndRotation(tYer, tAci);
                uyanik = 2.5f;
                if ((tYer - yuva).sqrMagnitude < 0.0001f)
                {
                    dinlende = true; geriSariyor = false;
                    tabanca.localPosition = dinlenYer; tabanca.localRotation = dinlenAci;
                    Ses.Cal3B(Ses.Tur.Tik, tYer, 0.5f, 0.8f, 6f);
                    if (tambur != null) PrimeTween.Tween.PunchLocalRotation(tambur, new Vector3(0f, 0f, 8f), 0.25f, 6);
                }
            }
            else { tYer = tabanca.position; tAci = tabanca.rotation; tHiz = Vector3.zero; }
        }

        readonly RaycastHit[] tarama = new RaycastHit[8];
        bool geriSariyor;

        /// Uzama sınırı (boy ya da oda sınırı): hortum gerilir (dümdüz), makara sarsılır, tok gerilme sesi + orta titreşim; gergin kaldıkça hafif titreşim.
        void Gerginlik(bool ger)
        {
            if (ger && !gergin)
            {
                Ses.Cal3B(Ses.Tur.CarpmaPlastik, Cikis, 0.55f, 0.6f, 7f);
                Titresim.Cal(Titresim.Tur.Orta, 0.7f);
                if (tambur != null) PrimeTween.Tween.ShakeLocalRotation(tambur, new Vector3(0f, 0f, 10f), 0.25f, 18);
                sonGerSes = Time.time;
            }
            else if (ger && Time.time - sonGerSes > 0.45f)
            {
                sonGerSes = Time.time;
                Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                Ses.Cal3B(Ses.Tur.Tik, Cikis, 0.25f, 0.7f, 5f); // makara zorlanıyor
            }
            gergin = ger;
        }

        // ---------------- hortum (Verlet ip) ----------------
        void HortumAdim(float dt)
        {
            Vector3 a = Cikis, b = Giris;
            // makara uzaklığa göre hortum salar/toplar (gerilmesin, yerde biraz bolluk kalsın)
            // gerginken hortum dümdüz (boy = uzaklık); sarılırken daha hızlı toplanır
            float hedefBoy = Mathf.Clamp(Vector3.Distance(a, b) * (gergin ? 1.01f : sarkma), enAzUzunluk, enCokUzunluk);
            uzunluk = Mathf.MoveTowards(uzunluk, hedefBoy, dt * (geriSariyor ? 4f : 3f));
            float parca = uzunluk / (dugum - 1);
            float zemin = transform.position.y + kalinlik * 0.5f;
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
            // sınır kutusu da yenilenir: hortum makaradan uzaklaşınca (çekme) eski kutu kadraj dışında kalıp örgü görünmez oluyordu
            ag.RecalculateBounds();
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
            gergin = geriSariyor = false;
            suAcik = false; if (suR != null) suR.enabled = false;
        }

        void OnDestroy()
        {
            if (hortumAg != null) Destroy(hortumAg);
            if (suAg != null) Destroy(suAg);
        }
    }
}
