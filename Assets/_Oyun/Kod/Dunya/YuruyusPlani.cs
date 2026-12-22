using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    public enum YuruyusTuru { Yuru, Kos, Sinsi }

    /// Bir yürüyüş türünün klipten ölçülen adım ölçüleri (2026-12-22; editörde klip örneklenerek, kök uzayında, ileri = yüz yönü).
    /// Evre bir tam döngüdür (sol + sağ adım); sağ ayak yarım döngü sonradır.
    public readonly struct AdimOlcusu
    {
        /// Döngü süresi (sn; klip kendi hızında) ve o hızda bir döngüde alınan yol (m). Yürüyüş ve sinsi yürüyüşte basış payı 0,5'in
        /// üstündedir (iki ayak birden havada kalmaz; sinsi klibinde 0,44 ölçüldü, plan 0,52 kullanır); koşuda uçuş evresi vardır.
        public readonly float dongu, adim;
        /// Sol ayağın yere bastığı evre; basılı kaldığı süre (döngü payı); bastıktan bileğin kalçanın altına gelişine kadar geçen pay.
        public readonly float bas, durus, orta;
        /// Adımın klibe göre en çok uzaması; salınımda ayağın yerden boşluğu (m); klipte kaç döngü var (Sinsi: 2 → evre yarıya iner).
        public readonly float uzama, bosluk, klipCarpan;
        /// Basan ayağın altından gövdenin en çok geçtiği yol (m): adım uzayınca ayak daha erken kalkar (bacak gerilip kopmaz).
        public readonly float durusYol;

        AdimOlcusu(float dongu, float adim, float bas, float durus, float orta, float uzama, float bosluk, float klipCarpan, float durusYol)
        { this.dongu = dongu; this.adim = adim; this.bas = bas; this.durus = durus; this.orta = orta; this.uzama = uzama; this.bosluk = bosluk; this.klipCarpan = klipCarpan; this.durusYol = durusYol; }

        public float DogalHiz => adim / dongu;

        static readonly AdimOlcusu yuru = new(1.1f, 0.745f, 0.245f, 0.53f, 0.25f, 1.06f, 0.035f, 1f, 0.42f);
        static readonly AdimOlcusu kos = new(0.8f, 0.93f, 0.25f, 0.24f, 0.08f, 1.1f, 0.05f, 1f, 0.3f);
        static readonly AdimOlcusu sinsi = new(0.8333f, 0.84f, 0.38f, 0.52f, 0.2f, 1.1f, 0.04f, 0.5f, 0.42f);
        /// Yürüyüş gibi basış süresi (koşu yavaşken buna yaklaşır; yerinde dönüş adımları da bununla).
        public const float YuruDurus = 0.53f;

        public static AdimOlcusu Al(YuruyusTuru t) => t == YuruyusTuru.Kos ? kos : t == YuruyusTuru.Sinsi ? sinsi : yuru;
    }

    /// Plan başında bir ayağın durumu: yerde (yer, yaw) ya da havada (u: salınım payı, eski hedefiyle).
    public struct AyakBas
    {
        public Vector3 yer; public float yaw;
        public bool havada; public float u; public Vector3 hedef; public float hedefYaw;
        /// Havadaki ayağın şimdiki hızı (m/sn): yeni plan salınımı aynı hızla sürdürür (ani yön değişimi olmaz).
        public Vector3 hiz;
    }

    public struct YuruyusIstegi
    {
        /// Başlangıç yeri ve kök açısı (derece; kökün ilerisi yüzün tersidir).
        public Vector3 bas; public float yaw;
        /// Yürürken yeniden plan: şimdiki hız (m/sn), yönü ve süren adım evresi. Duruyorsa hız 0.
        public float basHiz; public Vector3 basYon; public float faz;
        /// Yol köşeleri (YolBulucu; son nokta hedef).
        public List<Vector3> koseler;
        public YuruyusTuru tur; public float sure; public bool sureVerildi; public float hizCarpani;
        /// Yalnız fren: 'sure' içinde yumuşakça durur (yol kısa, kalkış yok).
        public bool fren;
        public HareketProfili profil; public float yuruHiz, kosuHiz;
        public AyakBas sol, sag;
    }

    /// <summary>
    /// Çocuğun yürüyüş planı (2026-12-22, hareket sistemi sıfırdan). Yürüyüş başlamadan bütünüyle kurulur ve plan zamanının (tween
    /// zamanı) saf işlevidir: ağır çekim, kare hızı ve duraklatma sonucu değiştirmez (deterministik; toplam süre planın sözleşmesi).
    ///  - Yol: köşeler dışa itilip yay yapılır, yola yandan çıkış kısa bir yayla, yürürken geri dönüş küçük bir yarım çemberle;
    ///    ilk yön çok arkadaysa önce yerinde adımlı dönüş.
    ///  - Hız: yumuşak kalkış / seyir / fren, virajda yanal ivme sınırı; yürürken yeniden planlanırsa şimdiki hızdan sürer.
    ///  - 60 Hz örnekler: yer, kök açısı, hız, ivme, dönüş hızı, adım evresi, yürüyüş karışım ağırlığı.
    ///  - Adımlar: evre hıza göre ilerler (adım boyu hızla uzar, sıklık ölçülü artar), toplam evre son ayak tam varışta basacak biçimde
    ///    ölçeklenir. Her adımın basacağı yer önceden bellidir: o ayağın duruşunun ortasında gövdenin olacağı yer + ayağın ev konumu.
    /// Çocuğun ayak IK'sı (CocukAyak) bu planı okur: basan ayak dünya noktasında kalır, salınan ayak izden ize gider.
    /// </summary>
    public sealed class YuruyusPlani
    {
        public const float Dt = 1f / 60f;
        /// Ayağın ev konumu (kök uzayı): yana açıklık ve boşta duruşta geriye pay (m).
        public const float Yan = 0.047f, Geri = 0.03f;
        /// Bacağın öne en çok uzanabildiği yatay mesafe (m; ölçüldü: kalça yürüyüş yüksekliğindeyken): adım bundan ileriye basmaz.
        const float OnMenzil = 0.16f;

        public struct Adim
        {
            public float tKalk, tBas, u0;
            public Vector3 nereden, nereye; public float yawNereden, yawNereye;
            /// Yön farkı (sarılmamış derece): salınımda yön = yawNereden + yawFark × ilerleme.
            public float yawFark;
            /// Yarıda devralınan salınım (u0 > 0): başlangıç hızı × kalan süre (m). Eğri bu hızla başlar, izine sıfır hızla varır.
            public Vector3 hiz0;
        }

        readonly List<Vector3> yer = new();
        readonly List<float> yaw = new(), hiz = new(), ivme = new(), donus = new(), faz = new(), agirlik = new();
        readonly List<Adim>[] adimlar = { new List<Adim>(), new List<Adim>() };
        readonly Vector3[] ilkYer = new Vector3[2]; readonly float[] ilkYaw = new float[2];
        readonly int[] isaret = new int[2];
        // adım kurulumunun geçici durumu (çöp üretmesin diye alan)
        readonly Vector3[] pin = new Vector3[2]; readonly float[] pinYaw = new float[2], sonBasis = new float[2];
        readonly bool[] havada = new bool[2], ozel = new bool[2]; readonly Adim[] bekleyen = new Adim[2];
        readonly float[] inisOzel = new float[2]; readonly Vector3[] hizBas = new Vector3[2];

        public float Sure { get; private set; }
        /// Baştaki yerinde dönüşün süresi (yürüyüş bundan sonra başlar).
        public float DonSure { get; private set; }
        public YuruyusTuru Tur { get; private set; }
        public AdimOlcusu Olcu { get; private set; }
        public float YolBoyu { get; private set; }
        public bool Gecerli => yer.Count > 1;
        public IReadOnlyList<Adim> Adimlar(int ayak) => adimlar[ayak];

        void Temizle()
        {
            yer.Clear(); yaw.Clear(); hiz.Clear(); ivme.Clear(); donus.Clear(); faz.Clear(); agirlik.Clear();
            adimlar[0].Clear(); adimlar[1].Clear(); isaret[0] = isaret[1] = 0;
            Sure = DonSure = YolBoyu = 0f;
        }

        static Vector3 Yuz(float kokYaw) => -(Quaternion.Euler(0f, kokYaw, 0f) * Vector3.forward);
        static float KokYaw(Vector3 yuz) => Quaternion.LookRotation(-yuz).eulerAngles.y;

        /// Yürüyüş başındaki yerinde dönüşün süresi (açıya göre).
        public static float PivotSure(float aci) => Mathf.Clamp(0.25f + aci / 180f * 0.6f, 0.38f, 0.85f);
        /// Yerinde (adımlı) dönüşün süresi.
        public static float DonusSure(float aci) => 0.38f + Mathf.Max(0f, aci - 35f) * 0.0068f;

        // =====================================================================================================================
        // yürüyüş planı
        // =====================================================================================================================
        public float YuruKur(in YuruyusIstegi q)
        {
            Temizle();
            Tur = q.tur; Olcu = AdimOlcusu.Al(q.tur);
            var P = q.profil;
            bool kos = q.tur == YuruyusTuru.Kos, suruyor = q.basHiz > 0.2f;
            var yuz = Yuz(q.yaw);
            var ilk = Vector3.zero; float ilkBoy = 0f;
            foreach (var n in q.koseler) { var d0 = n - q.bas; d0.y = 0f; if (d0.sqrMagnitude >= 0.0001f) { ilkBoy = d0.magnitude; ilk = d0 / ilkBoy; break; } }
            float a = ilk == Vector3.zero ? 0f : Vector3.SignedAngle(yuz, ilk, Vector3.up);
            float sure = q.sure;
            // ilk yön çok arkadaysa (pivot eşiği): önce yerinde adımlı dönüş. Süre verilmişse (planın zamanlaması) dönüş o sürenin içinden
            // düşülür: toplam süre ve kaza anı değişmez; sığmazsa yay çizerek çıkar. Koşarken ve yürürken yeniden planda hep yay.
            // (ilk parça yay çizemeyecek kadar kısaysa 50°'den büyük sapmada da yerinde döner: yürürken fırıl dönmez)
            if (!suruyor && !kos && !q.fren && Mathf.Abs(a) >= (ilkBoy <= 0.5f ? 50f : Mathf.Max(35f, P.pivotEsigi)))
            {
                float tahmin = PivotSure(Mathf.Abs(a));
                if (!q.sureVerildi || sure - tahmin >= sure * 0.6f) DonSure = tahmin;
            }
            float yurume = q.sureVerildi ? Mathf.Max(0.2f, sure - DonSure) : sure;
            var cikis = DonSure > 0f ? ilk : suruyor ? q.basYon : yuz;
            YolBoyu = EgriKur(q.bas, q.koseler, cikis, kos ? P.kosuYayYaricapi : P.yayYaricapi, P, suruyor);
            float eBoy = VirajAgirlik(YolBoyu / Mathf.Max(0.2f, yurume), P);
            if (!q.fren)
            {
                // en yüksek gerçek hız (düzlükte) 'hizEnCok'u aşmaz: gerekirse süre uzar (süresi verilmiş yolda da)
                float enAz = TepeSure(eBoy, P.hizEnCok, P);
                if (yurume < enAz) { yurume = enAz; eBoy = VirajAgirlik(YolBoyu / yurume, P); yurume = Mathf.Max(yurume, TepeSure(eBoy, P.hizEnCok, P)); }
            }
            yurume = ProfilKur(yurume, eBoy, suruyor ? q.basHiz : 0f, P, q.fren);

            // --- kök örnekleri ---
            float y0 = q.yaw;
            int nDon = DonSure > 0f ? Mathf.CeilToInt(DonSure / Dt) : 0;
            for (int i = 0; i < nDon; i++)
            {
                float x = i * Dt / DonSure, e = 0.5f - 0.5f * Mathf.Cos(x * Mathf.PI);
                Ekle(q.bas, y0 + a * e, 0f, 0f, a * 0.5f * Mathf.PI * Mathf.Sin(x * Mathf.PI) / DonSure, 0f);
            }
            float kokYaw = y0 + (DonSure > 0f ? a : 0f), egYaw = 0f;
            int nYuru = Mathf.Max(1, Mathf.CeilToInt(yurume / Dt));
            float v0 = Olcu.DogalHiz;
            for (int i = 0; i <= nYuru; i++)
            {
                float t = Mathf.Min(i * Dt, yurume);
                ProfilAn(t, out float e, out float v, out float iv);
                float s = EdenS(e, out float w);
                if (w > 1f) { v /= w; iv /= w; }
                var p = YolNokta(Mathf.Min(s, YolBoyu), out _);
                YolNokta(Mathf.Min(s + 0.08f, YolBoyu), out var ileriYon);
                float hedefYaw = KokYaw(ileriYon);
                float enCok = Mathf.Lerp(P.donusHiziYavas, P.donusHiziHizli, Mathf.Clamp01(v / Mathf.Max(0.1f, q.kosuHiz)));
                float onceki = kokYaw;
                if (i > 0) kokYaw = Mathf.MoveTowardsAngle(kokYaw, hedefYaw, enCok * Dt);
                egYaw = Mathf.Lerp(egYaw, Mathf.DeltaAngle(onceki, kokYaw) / Dt, 1f - Mathf.Exp(-Dt * 12f));
                float x = v / v0;
                Ekle(p, kokYaw, v, iv, egYaw, Mathf.Clamp01(Mathf.Pow(Mathf.Max(0f, x), 0.6f) * 1.2f));
            }
            Sure = DonSure + yurume;

            // --- adım evresi ---
            int N = yer.Count;
            float durus0 = kos ? AdimOlcusu.YuruDurus : Olcu.durus;
            bool sagIlk;
            float f0;
            if (suruyor) { f0 = q.faz; sagIlk = false; }
            else
            {
                // ilk adımı atan ayak: yerinde dönüşte dönülen yandaki; yürüyüşte gidiş yönüne göre daha geride kalan
                if (q.sol.havada || q.sag.havada) sagIlk = q.sag.havada; // adımı yarım kalan ayak önce
                else if (DonSure > 0f) sagIlk = a > 0f;
                else { var yon = ilk == Vector3.zero ? yuz : ilk; sagIlk = Vector3.Dot(q.sag.yer - q.sol.yer, yon) < -0.01f || (Mathf.Abs(Vector3.Dot(q.sag.yer - q.sol.yer, yon)) <= 0.01f && a > 0f); }
                f0 = Olcu.bas + (sagIlk ? 0.5f : 0f) + durus0;
            }
            for (int i = 0; i < N; i++) faz.Add(f0);
            float f = f0;
            if (nDon > 0)
            {
                int adimSay = Mathf.Abs(a) <= 150f ? 2 : 4;
                float toplam = adimSay * 0.5f;
                for (int i = 0; i < nDon; i++) { float x = i * Dt / DonSure; faz[i] = f0 + toplam * (0.5f - 0.5f * Mathf.Cos(x * Mathf.PI)); }
                f = f0 + toplam;
            }
            // yürüyüş parçası: doğal evre (hıza göre sıklık), sonra tam sayı adıma ölçek
            float vTepe = 0f;
            for (int i = nDon; i < N; i++) vTepe = Mathf.Max(vTepe, hiz[i]);
            float xt = vTepe / v0;
            sabitSiklik = xt < 1f ? Mathf.Lerp(0.8f, 1f, xt) : xt / Mathf.Min(Olcu.uzama, Mathf.Sqrt(xt));
            float dogal = 0f; faz[nDon] = 0f;
            for (int i = nDon + 1; i < N; i++) { dogal += 0.5f * (Siklik(hiz[i - 1], donus[i - 1]) + Siklik(hiz[i], donus[i])) / Olcu.dongu * Dt; faz[i] = dogal; }
            float salinim = 1f - durus0; // son adımın salınımı (duruşa yakın: yürüyüş gibi)
            float hedefFaz;
            if (q.fren) hedefFaz = dogal; // fren: adımlar kendi sıklığında; havadaki ayak iner, geride kalan durunca yanına gelir (CocukAyak)
            else if (suruyor)
            {
                // süren evreden en yakın "ayak basar" anına: bas + k/2
                float son = f + dogal, k = Mathf.Round((son - Olcu.bas) * 2f) / 2f + Olcu.bas;
                while (k < f + 0.12f) k += 0.5f;
                hedefFaz = k - f;
            }
            else
            {
                int adimSay = YolBoyu < 0.05f ? 0 : YolBoyu < 0.14f ? 1 : Mathf.Max(2, Mathf.CeilToInt((dogal - salinim) / 0.5f - 0.3f) + 1);
                hedefFaz = adimSay == 0 ? 0f : (adimSay - 1) * 0.5f + salinim;
            }
            float olcek = dogal > 0.0001f ? hedefFaz / dogal : 0f;
            for (int i = nDon; i < N; i++) faz[i] = dogal > 0.0001f ? f + faz[i] * olcek : f + hedefFaz * (i - nDon) / Mathf.Max(1f, N - 1 - nDon);

            AdimlariKur(q.sol, q.sag, !suruyor);
            return Sure;
        }

        void Ekle(Vector3 p, float kokYaw, float v, float iv, float donusHizi, float w)
        { yer.Add(p); yaw.Add(kokYaw); hiz.Add(v); ivme.Add(iv); donus.Add(donusHizi); agirlik.Add(w); }

        /// Adım sıklığı (klip hızının katı). İnsan yürümeye doğrudan kendi adım sıklığıyla başlar, hızı adım boyuyla ayarlar: sıklık
        /// yolun tepe hızından bir kez belirlenir (klibin hızına kadar ~1, üstünde adım √ gibi uzar, en çok 'uzama'; kalanı sıklık),
        /// kalkışta/frende/virajda adım kısalır. Yerinde/dar dönüş de adım attırır.
        float sabitSiklik = 1f;
        float Siklik(float v, float donusHizi)
        {
            return sabitSiklik * Mathf.Clamp01(v / 0.1f) + Mathf.Abs(donusHizi) / 400f;
        }

        // =====================================================================================================================
        // yerinde dönüş planı
        // =====================================================================================================================
        public float DonKur(Vector3 bas, float kokYaw, float hedefYaw, float sure, in AyakBas sol, in AyakBas sag)
        {
            Temizle();
            Tur = YuruyusTuru.Yuru; Olcu = AdimOlcusu.Al(Tur);
            float a = Mathf.DeltaAngle(kokYaw, hedefYaw), m = Mathf.Abs(a);
            sure = Mathf.Max(0.1f, sure);
            int n = Mathf.Max(1, Mathf.CeilToInt(sure / Dt));
            // küçük dönüşte ayak yerinde kalır (bel döner); büyüdükçe 2, 3, 4 adım
            int adimSay = m < 12f ? 0 : m <= 100f ? 2 : m <= 150f ? 3 : 4;
            if (sure < 0.34f) adimSay = Mathf.Min(adimSay, 2);
            bool sagIlk = sol.havada || sag.havada ? sag.havada : a > 0f;
            float f0 = Olcu.bas + (sagIlk ? 0.5f : 0f) + Olcu.durus;
            float toplam = adimSay == 0 ? 0f : (adimSay - 1) * 0.5f + (1f - Olcu.durus);
            for (int i = 0; i <= n; i++)
            {
                float x = Mathf.Min(1f, i * Dt / sure), e = 0.5f - 0.5f * Mathf.Cos(x * Mathf.PI);
                Ekle(bas, kokYaw + a * e, 0f, 0f, a * 0.5f * Mathf.PI * Mathf.Sin(x * Mathf.PI) / sure, 0f);
                faz.Add(f0 + toplam * e);
            }
            Sure = sure;
            AdimlariKur(sol, sag, true);
            return Sure;
        }

        // =====================================================================================================================
        // adımlar: evreden kalkış/basış anları ve ayak izleri
        // =====================================================================================================================
        void AdimlariKur(in AyakBas sol, in AyakBas sag, bool duran)
        {
            int N = yer.Count;
            float fazSon = faz[N - 1];
            bool kos = Tur == YuruyusTuru.Kos;
            float v0 = Olcu.DogalHiz;
            float durusBas = kos ? AdimOlcusu.YuruDurus : Olcu.durus;
            for (int k = 0; k < 2; k++)
            {
                var ab = k == 0 ? sol : sag; havada[k] = false; ozel[k] = false;
                float basF = Olcu.bas + (k == 1 ? 0.5f : 0f);
                sonBasis[k] = basF + Mathf.Floor(faz[0] - basF + 0.0001f);
                pin[k] = ab.yer; pinYaw[k] = ab.yaw; ilkYer[k] = ab.yer; ilkYaw[k] = ab.yaw;
                if (ab.havada)
                {
                    // havadaki ayak salınımını sürdürür (aynı hızla; sona yakınsa eski hedefine iner): kalan salınım kadar sonra basar
                    havada[k] = true; ozel[k] = true;
                    float u0 = Mathf.Clamp(ab.u, 0.001f, 0.97f);
                    inisOzel[k] = faz[0] + Mathf.Max(0.03f, (1f - u0) * (1f - durusBas));
                    hizBas[k] = ab.hiz;
                    bekleyen[k] = new Adim { tKalk = 0f, u0 = u0, nereden = ab.yer, yawNereden = ab.yaw, nereye = ab.hedef, yawNereye = ab.hedefYaw };
                }
            }
            // iki ayak da yerdeyken evrece "havada" görünen ayak (duruştan kalkış: öbür ayak ilk adımı atar) o salınımı atlar: sırası
            // öbür ayak bastıktan sonra gelir (yoksa inişi geçmiş bir adım tek karede atılırdı)
            if (duran && !havada[0] && !havada[1])
                for (int k = 0; k < 2; k++)
                    if (faz[0] - sonBasis[k] > durusBas + 0.02f && faz[0] - sonBasis[1 - k] <= durusBas + 0.02f) sonBasis[k] += 1f;
            for (int i = 0; i < N; i++)
            {
                float fz = faz[i], onc = i > 0 ? faz[i - 1] : fz;
                // koşu hızlandıkça basış kısalır (uçuş evresi); yavaşken yürüyüş gibi
                float g = kos ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.8f, hiz[i] / v0)) : 0f;
                float durus = kos ? Mathf.Lerp(AdimOlcusu.YuruDurus, Olcu.durus, g) : Olcu.durus;
                // adım uzadıkça basış kısalır: gövde basan ayağın üstünden en çok 'durusYol' kadar geçer
                float fazHiz = (fz - onc) / Dt;
                if (fazHiz > 0.01f && hiz[i] > 0.05f) durus = Mathf.Clamp(Olcu.durusYol * fazHiz / hiz[i], 0.2f, durus);
                for (int k = 0; k < 2; k++)
                {
                    float basF = Olcu.bas + (k == 1 ? 0.5f : 0f);
                    if (!havada[k])
                    {
                        float kalk = sonBasis[k] + durus, inisK = sonBasis[k] + 1f;
                        if (fz < kalk - 0.00001f) continue;                                  // sırası gelmedi
                        if (havada[1 - k] && g < 0.5f) continue;                             // yürürken iki ayak birden kalkmaz
                        // geç kalkan ayak (öbürünü bekledi, plan ortasında devralındı): salınım en az yarım boy sürer, inişi ona göre kayar
                        bool gec = inisK - fz < 0.6f * (1f - durus);
                        if (gec) inisK = fz + 0.6f * (1f - durus);
                        if (inisK > fazSon + 0.002f) continue;                               // inecek zaman yok: basılı kalır
                        havada[k] = true; ozel[k] = gec; inisOzel[k] = inisK;
                        bekleyen[k] = new Adim { tKalk = Kesisim(i, onc, fz, kalk), u0 = 0f, nereden = pin[k], yawNereden = pinYaw[k] };
                    }
                    float inis = ozel[k] ? inisOzel[k] : sonBasis[k] + 1f;
                    if (havada[k] && (fz >= inis || i == N - 1))
                    {
                        var ad = bekleyen[k];
                        ad.tBas = i == N - 1 && fz < inis ? Sure : Kesisim(i, onc, fz, inis);
                        if (ad.tBas <= ad.tKalk) ad.tBas = ad.tKalk + Dt;
                        if (ad.u0 < 0.75f) Iz(k, ad.tBas, inis, out ad.nereye, out ad.yawNereye); // sona yakın devralınan adım eski hedefine iner
                        ad.yawFark = Mathf.DeltaAngle(ad.yawNereden, ad.yawNereye);
                        if (ad.u0 > 0f) ad.hiz0 = hizBas[k] * (ad.tBas - ad.tKalk);
                        adimlar[k].Add(ad);
                        havada[k] = false; pin[k] = ad.nereye; pinYaw[k] = ad.yawNereye;
                        // sıradaki kalkış bu basışın evresinden: kayan iniş en yakın olağan basışa yuvarlanır
                        sonBasis[k] = ozel[k] ? basF + Mathf.Round(inis - basF) : inis; ozel[k] = false;
                    }
                }
            }
        }

        float Kesisim(int i, float onc, float fz, float esik)
        {
            if (i == 0 || fz - onc < 0.000001f) return i * Dt;
            return Mathf.Min(Sure, (i - 1 + Mathf.Clamp01((esik - onc) / (fz - onc))) * Dt);
        }

        /// Ayak izi: ayağın duruşunun ortasında (bilek kalçanın altındayken) kökün olacağı yer + ev konumu. Öne en çok 'OnMenzil'
        /// kadar basar; varış yeri erişimdeyse doğrudan oraya basar (durunca iki ayak yan yana kalır).
        void Iz(int ayak, float tBas, float fazBas, out Vector3 p, out float kokYaw)
        {
            int N = yer.Count;
            int ib = Mathf.Clamp(Mathf.RoundToInt(tBas / Dt), 0, N - 1);
            float hedef = fazBas + Olcu.orta;
            int im = ib; while (im < N - 1 && faz[im] < hedef) im++;
            // öne erişim sınırı: iz, basış anındaki kökten en çok OnMenzil ileride
            while (im > ib && Yatay(yer[im] - yer[ib]).magnitude > OnMenzil) im--;
            if (Yatay(yer[N - 1] - yer[ib]).magnitude <= OnMenzil + 0.05f && Mathf.Abs(Mathf.DeltaAngle(yaw[ib], yaw[N - 1])) <= 50f) im = N - 1;
            kokYaw = yaw[im];
            float geri = Geri * (1f - agirlik[im]);
            p = yer[im] + Quaternion.Euler(0f, kokYaw, 0f) * new Vector3(ayak == 0 ? Yan : -Yan, 0f, geri);
        }

        static Vector3 Yatay(Vector3 v) { v.y = 0f; return v; }

        // =====================================================================================================================
        // okuma (her kare)
        // =====================================================================================================================
        /// Plan zamanı t'de kök: yer, açı, hız, ivme, dönüş hızı (derece/sn), adım evresi, yürüyüş karışım ağırlığı.
        public void Kok(float t, out Vector3 p, out float kokYaw, out float v, out float iv, out float donusHizi, out float fz, out float w)
        {
            int N = yer.Count;
            float x = Mathf.Clamp(t / Dt, 0f, N - 1);
            int i = Mathf.Min((int)x, N - 2); float u = x - i;
            p = Vector3.LerpUnclamped(yer[i], yer[i + 1], u);
            kokYaw = Mathf.LerpAngle(yaw[i], yaw[i + 1], u);
            v = Mathf.Lerp(hiz[i], hiz[i + 1], u); iv = Mathf.Lerp(ivme[i], ivme[i + 1], u);
            donusHizi = Mathf.Lerp(donus[i], donus[i + 1], u); fz = Mathf.Lerp(faz[i], faz[i + 1], u); w = Mathf.Lerp(agirlik[i], agirlik[i + 1], u);
        }

        public Vector3 Yer(float t)
        {
            int N = yer.Count;
            float x = Mathf.Clamp(t / Dt, 0f, N - 1);
            int i = Mathf.Min((int)x, N - 2);
            return Vector3.LerpUnclamped(yer[i], yer[i + 1], x - i);
        }

        /// Ayağın plan zamanı t'deki düz taban yeri (yerde: izi; havada: izden ize) ve kök açısı.
        /// u: salınım payı (0-1), basılıyken -1. s: basış payı (0: yeni bastı, 1: kalkmak üzere; topuk/parmak eğimi buna göre sınırlanır).
        /// sonraki: bu ayağın basmamış ilk adımının sırası (ayak sesi için).
        public void Ayak(int ayak, float t, out Vector3 p, out float kokYaw, out float u, out float s, out int sonraki)
        {
            var l = adimlar[ayak];
            int j = isaret[ayak];
            if (j > l.Count) j = l.Count;
            while (j > 0 && l[j - 1].tBas > t) j--;
            while (j < l.Count && l[j].tBas <= t) j++;
            isaret[ayak] = j; sonraki = j;
            u = -1f;
            if (j >= l.Count)
            {
                // son basış: ayak düzleşir, bir daha kalkmaz
                if (l.Count == 0) { p = ilkYer[ayak]; kokYaw = ilkYaw[ayak]; s = 0.3f; }
                else { var son = l[l.Count - 1]; p = son.nereye; kokYaw = son.yawNereye; s = Mathf.Min(0.4f, (t - son.tBas) / 0.3f * 0.4f); }
                return;
            }
            var a = l[j];
            if (t < a.tKalk)
            {
                p = a.nereden; kokYaw = a.yawNereden;
                s = j > 0 ? (t - l[j - 1].tBas) / Mathf.Max(0.0001f, a.tKalk - l[j - 1].tBas) : 1f - Mathf.Min(1f, (a.tKalk - t) / 0.25f) * 0.55f;
                return;
            }
            s = 1f;
            u = a.u0 + (1f - a.u0) * Mathf.Clamp01((t - a.tKalk) / Mathf.Max(0.0001f, a.tBas - a.tKalk));
            Salinim(a, u, out p, out kokYaw);
        }

        /// Ayak şu an salınımdaysa o adım (Ayak çağrısının ardından).
        public bool SimdikiAdim(int ayak, float t, out Adim a)
        {
            var l = adimlar[ayak]; int j = isaret[ayak];
            if (j < l.Count && t >= l[j].tKalk) { a = l[j]; return true; }
            a = default; return false;
        }

        /// Salınan ayağın plan zamanı t'deki hızı (m/sn; yeni plan aynı hızla devralır).
        public static Vector3 SalinimHizi(in Adim a, float t)
        {
            float D = Mathf.Max(0.0001f, a.tBas - a.tKalk), h = Mathf.Min(Dt, D * 0.25f);
            float u1 = a.u0 + (1f - a.u0) * Mathf.Clamp01((t - a.tKalk) / D), u2 = a.u0 + (1f - a.u0) * Mathf.Clamp01((t + h - a.tKalk) / D);
            Salinim(a, u1, out var p1, out _); Salinim(a, u2, out var p2, out _);
            return (p2 - p1) / h;
        }

        /// Salınımda yatay ilerleme: ayak önce yerden kalkar, sonra ilerler, inmeden önce yerine varır (yerde sürtünmez).
        public static float Ilerleme(float u)
        {
            float x = Mathf.Clamp01((u - 0.08f) / 0.86f);
            return x * x * x * (x * (x * 6f - 15f) + 10f);
        }

        /// Salınımda yerden yükseklik payı (0-1): çabuk kalkar, yumuşak iner.
        public static float Kalkma(float u) => Mathf.SmoothStep(0f, 1f, u / 0.25f) * (1f - Mathf.SmoothStep(0f, 1f, (u - 0.7f) / 0.3f));

        public static void Salinim(in Adim a, float u, out Vector3 p, out float kokYaw)
        {
            if (a.u0 > 0f)
            {
                // yarıda devralınan salınım: şimdiki yer ve hızdan başlar, izine sıfır hızla varır (Hermite)
                float x = Mathf.Clamp01((u - a.u0) / (1f - a.u0)), x2 = x * x, x3 = x2 * x;
                p = (2f * x3 - 3f * x2 + 1f) * a.nereden + (x3 - 2f * x2 + x) * a.hiz0 + (3f * x2 - 2f * x3) * a.nereye;
                kokYaw = a.yawNereden + a.yawFark * (3f * x2 - 2f * x3);
                return;
            }
            float e = Ilerleme(u);
            p = Vector3.LerpUnclamped(a.nereden, a.nereye, e);
            kokYaw = a.yawNereden + a.yawFark * e;
        }

        // =====================================================================================================================
        // yol eğrisi: köşe yayları
        // =====================================================================================================================
        readonly List<Vector3> yolP = new();
        readonly List<float> yolS = new(), yolW = new(), yolE = new();
        static readonly List<Vector3> kose = new();
        static readonly List<float> itme = new();
        int yolI, yolJ;

        float EgriKur(Vector3 bas, List<Vector3> koseler, Vector3 yuz, float yaricap, HareketProfili P, bool suruyor)
        {
            yolP.Clear(); yolS.Clear(); yolI = 0;
            var p = kose; p.Clear(); p.Add(bas);
            foreach (var n in koseler) { var d = n - p[p.Count - 1]; d.y = 0f; if (d.sqrMagnitude > 0.0001f) p.Add(new Vector3(n.x, bas.y, n.z)); }
            // dış şeritten dönüş: yol haritasının köşe noktaları mobilyanın dibinden (ajan yarıçapı kadar) geçer; köşe noktası dönüşün
            // dışına (boş yere) itilir, yay o kadar içeri kesebilir: çocuk dış şeritten girip köşeyi yumuşakça alır. İtme yol
            // haritasında doğrulanır (mobilyaya girmez).
            itme.Clear();
            for (int i = 0; i < p.Count; i++) itme.Add(0f);
            for (int i = 1; i < p.Count - 1; i++)
            {
                var dI = p[i] - p[i - 1]; dI.y = 0f; var dO = p[i + 1] - p[i]; dO.y = 0f;
                if (dI.sqrMagnitude < 0.0004f || dO.sqrMagnitude < 0.0004f) continue;
                var ic = dO.normalized - dI.normalized;
                if (ic.sqrMagnitude < 0.01f) continue;
                var dis = -ic.normalized;
                for (float it = P.koseItme; it > 0.04f; it *= 0.5f)
                {
                    var q = p[i] + dis * it;
                    if (YolBulucu.AcikMi(p[i - 1], q) && YolBulucu.AcikMi(q, p[i + 1])) { p[i] = q; itme[i] = it; break; }
                }
            }
            yolP.Add(bas);
            // yola çıkış: ilk yön gidiş yönünden sapıyorsa gövdeyle birlikte dönen kısa bir yay (yerinde dönmez). Yürürken geri dönüşte
            // (sapma pivot eşiğinin üstünde) küçük bir çember yayı: durup dönmek yerine U çizer.
            if (p.Count > 1)
            {
                var ilk = p[1] - bas; ilk.y = 0f; float ilkBoy = ilk.magnitude; ilk /= Mathf.Max(ilkBoy, 0.0001f);
                yuz.y = 0f; yuz = yuz.sqrMagnitude > 0.0001f ? yuz.normalized : ilk;
                float a = Vector3.SignedAngle(yuz, ilk, Vector3.up), m = Mathf.Abs(a);
                if (m > 20f && m < P.pivotEsigi && ilkBoy > 0.5f)
                {
                    float d = Mathf.Min(0.3f, ilkBoy * 0.3f);
                    var kontrol = bas + yuz * d * Mathf.Lerp(1f, 0.5f, m / 120f);
                    var ulas = bas + ilk * d * 2f;
                    if (YolBulucu.AcikMi(bas, kontrol) && YolBulucu.AcikMi(kontrol, ulas))
                    {
                        for (int k = 1; k <= 6; k++) yolP.Add(Bezier(bas, kontrol, ulas, k / 6f));
                        p[0] = ulas;
                    }
                }
                else if (suruyor && m >= P.pivotEsigi && ilkBoy > 0.3f)
                {
                    const float R = 0.17f;
                    for (int yon = 0; yon < 2; yon++)
                    {
                        float isaretA = (yon == 0) == (a >= 0f) ? 1f : -1f; // önce hedefin yanına doğru, olmazsa öbür yandan
                        var yanV = Vector3.Cross(Vector3.up, yuz) * isaretA;
                        var merkez = bas + yanV * R;
                        float aci = isaretA * (isaretA * a > 0f ? m : 360f - m);
                        int parca = Mathf.Max(4, Mathf.CeilToInt(Mathf.Abs(aci) / 25f));
                        bool acik = true;
                        for (int k = 1; k <= parca && acik; k++)
                            acik = YolBulucu.AcikMi(bas, merkez + Quaternion.Euler(0f, aci * k / parca, 0f) * (-yanV * R));
                        if (!acik) continue;
                        for (int k = 1; k <= parca; k++) yolP.Add(merkez + Quaternion.Euler(0f, aci * k / parca, 0f) * (-yanV * R));
                        p[0] = yolP[yolP.Count - 1];
                        break;
                    }
                }
            }
            for (int i = 1; i < p.Count; i++)
            {
                var K = p[i];
                if (i == p.Count - 1) { yolP.Add(K); break; }
                var A = p[i - 1]; var B = p[i + 1];
                var dIn = K - A; dIn.y = 0f; float lIn = dIn.magnitude; dIn /= Mathf.Max(lIn, 0.0001f);
                var dOut = B - K; dOut.y = 0f; float lOut = dOut.magnitude; dOut /= Mathf.Max(lOut, 0.0001f);
                float teta = Vector3.Angle(dIn, dOut);
                float t = teta < 5f ? 0f : Mathf.Min(yaricap * Mathf.Tan(teta * 0.5f * Mathf.Deg2Rad), lIn * 0.45f, lOut * 0.45f);
                // yay mobilyaya girmesin: köşeyi en çok 'yayKesme' (+ itme) kadar keser
                float sinY = Mathf.Sin(teta * 0.5f * Mathf.Deg2Rad);
                if (sinY > 0.01f) t = Mathf.Min(t, 2f * (P.yayKesme + itme[i]) / sinY);
                if (t <= 0.02f) { yolP.Add(K); continue; }
                var t1 = K - dIn * t; var t2 = K + dOut * t;
                int parca = Mathf.Clamp(Mathf.CeilToInt(teta / 15f), 3, 10);
                for (int k = 0; k <= parca; k++) yolP.Add(Bezier(t1, K, t2, k / (float)parca));
            }
            float s = 0f; yolS.Add(0f);
            for (int i = 1; i < yolP.Count; i++) { s += Vector3.Distance(yolP[i - 1], yolP[i]); yolS.Add(s); }
            return s;
        }

        static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float u) { float v = 1f - u; return v * v * a + 2f * v * u * b + u * u * c; }

        // İnsan köşeye girerken yavaşlar, çıkınca açar: her yol noktasına bir ağırlık (≥1) verilir (yayın eğriliğinde yanal ivme sınırı).
        // Hız profili ağırlıklı uzunluk (E) üstünde kurulur; gerçek hız = profil hızı / ağırlık. Toplam süre aynı kalır.
        float yolEBoy;
        float VirajAgirlik(float vTahmin, HareketProfili P)
        {
            yolW.Clear(); yolE.Clear(); yolJ = 0;
            int n = yolP.Count;
            for (int i = 0; i < n; i++)
            {
                float w = 1f;
                if (i > 0 && i < n - 1)
                {
                    var a = yolP[i] - yolP[i - 1]; a.y = 0f; var b = yolP[i + 1] - yolP[i]; b.y = 0f;
                    float la = a.magnitude, lb = b.magnitude;
                    if (la > 0.001f && lb > 0.001f)
                    {
                        float kappa = Vector3.Angle(a, b) * Mathf.Deg2Rad / (0.5f * (la + lb));
                        if (kappa > 0.01f) w = Mathf.Max(1f, vTahmin / Mathf.Sqrt(P.yanalIvme / kappa));
                    }
                }
                yolW.Add(Mathf.Min(w, P.virajEnCok));
            }
            for (int i = 1; i < n; i++) yolW[i] = Mathf.Max(yolW[i], yolW[i - 1] - (yolS[i] - yolS[i - 1]) * P.virajYumusak);
            for (int i = n - 2; i >= 0; i--) yolW[i] = Mathf.Max(yolW[i], yolW[i + 1] - (yolS[i + 1] - yolS[i]) * P.virajYumusak);
            float e = 0f; yolE.Add(0f);
            for (int i = 1; i < n; i++) { e += (yolS[i] - yolS[i - 1]) * 0.5f * (yolW[i] + yolW[i - 1]); yolE.Add(e); }
            yolEBoy = n > 1 ? e : 0f;
            return yolEBoy;
        }

        float EdenS(float e, out float w)
        {
            int n = yolE.Count;
            if (n < 2) { w = 1f; return e; }
            if (e <= 0f) yolJ = 0;
            while (yolJ < n - 2 && yolE[yolJ + 1] < e) yolJ++;
            while (yolJ > 0 && yolE[yolJ] > e) yolJ--;
            float be = yolE[yolJ + 1] - yolE[yolJ];
            float u = be > 0.00001f ? Mathf.Clamp01((e - yolE[yolJ]) / be) : 1f;
            w = Mathf.Lerp(yolW[yolJ], yolW[yolJ + 1], u);
            return Mathf.Lerp(yolS[yolJ], yolS[yolJ + 1], u);
        }

        Vector3 YolNokta(float s, out Vector3 yon)
        {
            int n = yolP.Count;
            if (n < 2) { yon = Vector3.forward; return n == 1 ? yolP[0] : Vector3.zero; }
            if (s <= 0f) yolI = 0;
            while (yolI < n - 2 && yolS[yolI + 1] < s) yolI++;
            while (yolI > 0 && yolS[yolI] > s) yolI--;
            float bl = yolS[yolI + 1] - yolS[yolI];
            float u = bl > 0.0001f ? Mathf.Clamp01((s - yolS[yolI]) / bl) : 1f;
            yon = yolP[yolI + 1] - yolP[yolI]; yon.y = 0f;
            yon = yon.sqrMagnitude > 0.000001f ? yon.normalized : Vector3.forward;
            return Vector3.LerpUnclamped(yolP[yolI], yolP[yolI + 1], u);
        }

        // =====================================================================================================================
        // hız profili: (başlangıç hızından) kalkış → seyir → fren; smoothstep rampalar
        // =====================================================================================================================
        float pT, pTa, pTd, pVm, pVs, pL; bool pFren;

        /// Tepe hızı v olan yolun süresi: T = L / v + (kalkış + fren) / 2 (rampalar T'ye bağlı: birkaç yinelemede oturur).
        public static float TepeSure(float L, float v, HareketProfili P)
        {
            float T = L / Mathf.Max(0.1f, v);
            for (int i = 0; i < 5; i++)
            {
                float ta = Mathf.Min(P.kalkisSure, T * P.kalkisPayi), td = Mathf.Min(P.frenSure, T * P.frenPayi);
                T = L / Mathf.Max(0.1f, v) + 0.5f * (ta + td);
            }
            return T;
        }

        /// Profili kurar; gerçek toplam süreyi verir (başlangıç hızı varsa kalkış kısalır: süre de kısalır).
        float ProfilKur(float T, float L, float vs, HareketProfili P, bool fren)
        {
            pL = L; pVs = vs; pFren = fren;
            if (fren)
            {
                // yalnız fren: vs'den 0'a; yol = vs·T/2
                pT = Mathf.Max(0.05f, vs > 0.05f ? 2f * L / vs : T); pTa = 0f; pTd = pT; pVm = vs;
                return pT;
            }
            T = Mathf.Max(0.05f, T);
            float ta = Mathf.Min(P.kalkisSure, T * P.kalkisPayi), td = Mathf.Min(P.frenSure, T * P.frenPayi);
            float vm = L / Mathf.Max(0.05f, T - 0.5f * (ta + td));
            if (vs > 0.05f)
            {
                // şimdiki hızdan sürer: kalkış rampası hız farkı kadar; seyir yolu kalmıyorsa doğrudan frenler
                float ta2 = ta * Mathf.Clamp01(Mathf.Abs(vm - vs) / Mathf.Max(0.1f, vm));
                float seyir = L - 0.5f * (vs + vm) * ta2 - 0.5f * vm * td;
                if (seyir < 0f) { pFren = true; pT = Mathf.Max(0.05f, 2f * L / vs); pTa = 0f; pTd = pT; pVm = vs; return pT; }
                ta = ta2; T = ta + td + seyir / vm;
            }
            pT = T; pTa = ta; pTd = td; pVm = vm;
            return T;
        }

        static float RampaYol(float x) { x = Mathf.Clamp01(x); return x * x * x - 0.5f * x * x * x * x; }
        static float RampaHiz(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
        static float RampaIvme(float x) { x = Mathf.Clamp01(x); return 6f * x * (1f - x); }

        void ProfilAn(float t, out float s, out float v, out float a)
        {
            t = Mathf.Clamp(t, 0f, pT);
            if (pFren)
            {
                float x = t / pT;
                v = pVs * (1f - RampaHiz(x)); s = pVs * pT * (x - RampaYol(x)); a = -pVs / pT * RampaIvme(x);
                if (pVs <= 0.05f) { s = pL * RampaHiz(x); v = pL / pT * RampaIvme(x); a = 0f; }
                return;
            }
            if (pTa > 0f && t < pTa) { float x = t / pTa; float dv = pVm - pVs; s = pVs * t + dv * pTa * RampaYol(x); v = pVs + dv * RampaHiz(x); a = dv / pTa * RampaIvme(x); return; }
            float kalan = pT - t;
            if (pTd > 0f && kalan < pTd) { float x = kalan / pTd; s = pL - pVm * pTd * RampaYol(x); v = pVm * RampaHiz(x); a = -pVm / pTd * RampaIvme(x); return; }
            s = 0.5f * (pVs + pVm) * pTa + pVm * (t - pTa); v = pVm; a = 0f;
        }
    }
}
