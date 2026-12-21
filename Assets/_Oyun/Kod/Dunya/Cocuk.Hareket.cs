using PrimeTween;
using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çocuğun gerçekçi hareketi (revize 3, 2026-12-20; kullanıcı: "robotsu; GTA / Sims karakteri gibi dönsün, eğilsin").
    /// Bütün ayarlar tek yerde: <see cref="HareketProfili"/> (Cocuk bileşeninde "Hareket profili").
    ///  - Yol: köşeler yay çizerek dönülür (köşe yuvarlama; yay yürünebilir alanda kalır), yola yandan çıkarken kısa bir yayla döner.
    ///  - Hız: kalkışta yumuşak hızlanma, varışta fren (toplam süre değişmez: planın zamanlaması ve kaza anı aynı kalır).
    ///  - Gövde yol yönüne hıza bağlı bir dönüş hızıyla döner (yavaşken çevik, koşarken geniş).
    ///  - Yürürken/koşarken dönüş: karışım ağacı 2B (Hiz × DonusAcisi): Mixamo yürüyüş/koşu dönüş klipleri adım açısını ve yatmayı verir.
    ///  - Eğilme: dönüşe doğru yatma, koşu/hızlanmada öne, frende geriye; durunca yay gibi hafif aşıp oturur (omurga kemikleri, LateUpdate).
    ///  - Bakış: baş dönüşü önceden görür (yolun ilerisine bakar), gövde sonra döner.
    ///  - Ayak: adım hızı gerçek hıza eşlenir (Hiz parametresi karışım ağacında boşta/yürü/koş arasında geçirir); kayma azalır.
    ///  - Boşta: hafif nefes ve ağırlık salınımı.
    /// Kritik davranış (yol, süre, kaza) deterministiktir; burada rastgelelik yok.
    /// </summary>
    [System.Serializable]
    public class HareketProfili
    {
        [Header("Hızlanma / fren")]
        [Tooltip("Durarak başlayan yürüyüşte tam hıza çıkış süresi (sn)")] public float kalkisSure = 0.35f;
        [Tooltip("Varışta duruş (fren) süresi (sn)")] public float frenSure = 0.42f;
        [Tooltip("Kısa yolda kalkış en çok toplam sürenin bu payı (kalkış+fren payı 0,4: tepe hız ortalamanın en çok 1,25 katı)")] [Range(0.05f, 0.45f)] public float kalkisPayi = 0.17f;
        [Tooltip("Kısa yolda fren en çok toplam sürenin bu payı")] [Range(0.05f, 0.45f)] public float frenPayi = 0.23f;
        [Tooltip("Koşunun tepe hızı (m/sn): süre verilmeyen koşuda yol süresi tepe hız bunu aşmayacak biçimde hesaplanır. Mobil test 2 " +
            "(2026-12-21): ortalama 2,3 m/sn'den kurulan süre kalkış/frende tepeyi 2,9 m/sn'ye çıkarıyordu; adım animasyonu 2,2 kat sınırına " +
            "dayanıp çocuk 'normalden hızlı' koşuyor, ayak kayıyordu. 2,0 m/sn: koşu klibi ~1,75 katla, ayak kilitli")] public float kosuTepe = 2.0f;

        [Header("Dönüş")]
        [Tooltip("Yürürken köşe yayının yarıçapı (m)")] public float yayYaricapi = 0.32f;
        [Tooltip("Koşarken köşe yayının yarıçapı (m)")] public float kosuYayYaricapi = 0.5f;
        [Tooltip("Köşe yayının köşeden en çok içeri kesmesi (m); ajan yarıçapı 0,28 m'nin altında kalmalı")] public float yayKesme = 0.08f;
        [Tooltip("Yola çıkarken bu açıdan büyükse yerinde ayakla döner (pivot), küçükse yay çizerek döner (derece)")] public float pivotEsigi = 120f;
        [Tooltip("Yavaşken gövdenin en çok dönüş hızı (derece/sn)")] public float donusHiziYavas = 520f;
        [Tooltip("Koşarken gövdenin en çok dönüş hızı (derece/sn)")] public float donusHiziHizli = 320f;

        [Header("Eğilme")]
        [Tooltip("Dönüşe yatma: fiziksel yatma açısının bu payı")] [Range(0f, 1f)] public float yatmaOrani = 0.55f;
        [Tooltip("En çok yana yatma (derece)")] public float yatmaEnCok = 10f;
        [Tooltip("Koşu dönüş klibi (Running Turn, ~11° içe yatar) tam ağırlıktayken kod yatmasından düşülen pay (çift yatma olmasın)")] [Range(0f, 1f)] public float klipYatmaPayi = 0.8f;
        [Tooltip("Yürürken/koşarken dönüş klibinin tam ağırlık aldığı dönüş hızı (derece/sn; karışım ağacındaki değerle aynı: SahneKurucu.KlipDonusHizi)")] public float klipDonusHizi = 100f;
        [Tooltip("Tam koşuda öne eğilme (derece)")] public float kosuEgilme = 7f;
        [Tooltip("Tam yürüyüşte öne eğilme (derece)")] public float yuruEgilme = 2f;
        [Tooltip("Hızlanma/frende eğilme: fiziksel açının bu payı")] [Range(0f, 1f)] public float ivmeOrani = 0.4f;
        [Tooltip("En çok öne/arkaya eğilme (derece)")] public float egilmeEnCok = 9f;
        [Tooltip("Eğilme yayının sertliği (büyük: hızlı toparlanır)")] public float yaySertlik = 70f;
        [Tooltip("Eğilme yayının sönümü (küçük: durunca daha çok aşar)")] public float yaySonum = 9f;

        [Header("Bakış")]
        [Tooltip("Baş yolun kaç saniye ilerisine bakar")] public float basOnBakis = 0.6f;
        [Tooltip("Yol bakışının baş ağırlığı")] [Range(0f, 1f)] public float basAgirlik = 0.75f;
        [Tooltip("Yol bakışında gövdenin payı (önce baş, sonra gövde)")] [Range(0f, 0.5f)] public float govdeAgirlik = 0.15f;

        [Header("Ayak / adım")]
        // Ayak kayması denetimi (2026-12-21, "ayak yere tam basar"; Yaramaz/Denetim/Ayak kayması ölç): doğal hız = basan ayağın gövdeye göre
        // ölçülen yatay hızı (bilek + parmak kemiği, durumun oynatma hızı dahil). Karışım ağacı eşikleri de bu değerlerdir (SahneKurucu).
        [Tooltip("Yürüyüş klibinin doğal hızı (m/sn; ölçüldü: basan ayak gövdeye göre, Yuru 1,15 hızla)")] public float yuruDogalHiz = 0.79f;
        [Tooltip("Koşu klibinin doğal hızı (m/sn; ölçüldü)")] public float kosuDogalHiz = 1.15f;
        [Tooltip("Sinsi yürüyüşün doğal hızı (m/sn; ölçüldü, durum hızı 1,06 dahil)")] public float sinsiDogalHiz = 1.054f;
        [Tooltip("Adım hızının gerçek hıza eşlenme payı (1: tam eşleşme, kayma yok)")] [Range(0f, 1f)] public float ayakEslesme = 1f;
        [Tooltip("Adım animasyonunun en çok hızlanması (koşu 2,3 m/sn ÷ 1,15 = 2)")] public float animHizEnCok = 2.2f;
        [Tooltip("Ayak IK'sı: ayaklar basamağa/zemine oturur")] public bool ayakZemin = true;
        [Tooltip("Ayak kilidi: basan ayak zeminde kaymaz (dönüşte, kalkış/duruşta, ağır çekimde de)")] public bool ayakKilidi = true;

        [Header("Boşta")]
        [Tooltip("Nefes sıklığı (Hz)")] public float nefesHiz = 0.3f;
        [Tooltip("Nefeste göğüs açısı (derece)")] public float nefesAci = 1.1f;
        [Tooltip("Ağırlık salınımı (derece)")] public float salinimAci = 0.8f;

        [Header("Eşyaya uzanma")]
        [Tooltip("Uzanırken elin eşyaya IK ağırlığı")] [Range(0f, 1f)] public float uzanmaAgirlik = 0.8f;
    }

    public partial class Cocuk
    {
        [Tooltip("Gerçekçi hareket ayarları (hızlanma, yay dönüş, eğilme, bakış, adım eşleşmesi, nefes)")]
        public HareketProfili profil = new();

        static readonly int P_Hiz = Animator.StringToHash("Hiz"), P_DonusAcisi = Animator.StringToHash("DonusAcisi");
        bool hizParamVar;

        // ---------------- yol: köşe yayları + hız profili ----------------
        readonly List<Vector3> yolP = new();
        readonly List<float> yolS = new();
        int yolI;
        float yolBoy, yolT, yolTa, yolTd, yolVmax, yolSonT, yolYaw;
        bool yolda;

        /// Köşeleri yay yapılmış yoğun yol (bas + noktalar). yuz: çocuğun şimdiki bakış yönü (yayla yola çıkış için). Uzunluğu döner.
        float YolKur(Vector3 bas, List<Vector3> kose, Vector3 yuz, float yaricap)
        {
            yolP.Clear(); yolS.Clear(); yolI = 0;
            var p = ListeHavuzu; p.Clear(); p.Add(bas);
            foreach (var n in kose) { var d = n - p[p.Count - 1]; d.y = 0f; if (d.sqrMagnitude > 0.0001f) p.Add(new Vector3(n.x, bas.y, n.z)); }
            yolP.Add(bas);
            // yola çıkış: ilk yön bakışa göre 20°–pivot eşiği arasında sapıyorsa kısa bir yay (gövdeyle birlikte döner, yerinde dönmez)
            int bas1 = 1;
            if (p.Count > 1)
            {
                var ilk = p[1] - bas; ilk.y = 0f; float ilkBoy = ilk.magnitude; ilk /= Mathf.Max(ilkBoy, 0.0001f);
                yuz.y = 0f; yuz = yuz.sqrMagnitude > 0.0001f ? yuz.normalized : ilk;
                float a = Vector3.Angle(yuz, ilk);
                if (a > 20f && a < profil.pivotEsigi && ilkBoy > 0.5f)
                {
                    float d = Mathf.Min(0.3f, ilkBoy * 0.3f);
                    var kontrol = bas + yuz * d * Mathf.Lerp(1f, 0.5f, a / 120f);
                    var ulas = bas + ilk * d * 2f;
                    if (YolBulucu.AcikMi(bas, kontrol) && YolBulucu.AcikMi(kontrol, ulas))
                    {
                        for (int k = 1; k <= 6; k++) { float u = k / 6f; yolP.Add(Bezier(bas, kontrol, ulas, u)); }
                        p[0] = ulas; // ilk parça yayın ucundan sürer
                    }
                }
            }
            for (int i = bas1; i < p.Count; i++)
            {
                var P = p[i];
                if (i == p.Count - 1) { yolP.Add(P); break; }
                var A = p[i - 1]; var B = p[i + 1];
                var dIn = P - A; dIn.y = 0f; float lIn = dIn.magnitude; dIn /= Mathf.Max(lIn, 0.0001f);
                var dOut = B - P; dOut.y = 0f; float lOut = dOut.magnitude; dOut /= Mathf.Max(lOut, 0.0001f);
                float teta = Vector3.Angle(dIn, dOut);
                float t = teta < 5f ? 0f : Mathf.Min(yaricap * Mathf.Tan(teta * 0.5f * Mathf.Deg2Rad), lIn * 0.45f, lOut * 0.45f);
                // yay mobilyaya girmesin: köşe noktaları yol haritasının kenarında (mobilyadan ajan yarıçapı 0,28 m uzakta); yay köşeyi
                // en çok 'yayKesme' kadar keser (yayın ortası köşeden 0,5·t·sin(θ/2) içeride), çocuğun gövdesi mobilyaya değmez
                float sinY = Mathf.Sin(teta * 0.5f * Mathf.Deg2Rad);
                if (sinY > 0.01f) t = Mathf.Min(t, 2f * profil.yayKesme / sinY);
                if (t <= 0.02f) { yolP.Add(P); continue; }
                var t1 = P - dIn * t; var t2 = P + dOut * t;
                int parca = Mathf.Clamp(Mathf.CeilToInt(teta / 15f), 3, 10);
                for (int k = 0; k <= parca; k++) yolP.Add(Bezier(t1, P, t2, k / (float)parca));
            }
            float s = 0f; yolS.Add(0f);
            for (int i = 1; i < yolP.Count; i++) { s += Vector3.Distance(yolP[i - 1], yolP[i]); yolS.Add(s); }
            return s;
        }

        static readonly List<Vector3> ListeHavuzu = new();
        static Vector3 Bezier(Vector3 a, Vector3 b, Vector3 c, float u) { float v = 1f - u; return v * v * a + 2f * v * u * b + u * u * c; }

        /// Yoldaki s noktası ve yönü (önbellekli indeksle; s hep artar).
        Vector3 YolNokta(float s, out Vector3 yon)
        {
            int n = yolP.Count;
            if (n < 2) { yon = -transform.forward; return n == 1 ? yolP[0] : transform.position; }
            if (s <= 0f) yolI = 0;
            while (yolI < n - 2 && yolS[yolI + 1] < s) yolI++;
            while (yolI > 0 && yolS[yolI] > s) yolI--;
            float bl = yolS[yolI + 1] - yolS[yolI];
            float u = bl > 0.0001f ? Mathf.Clamp01((s - yolS[yolI]) / bl) : 1f;
            yon = yolP[yolI + 1] - yolP[yolI]; yon.y = 0f;
            yon = yon.sqrMagnitude > 0.000001f ? yon.normalized : -transform.forward;
            return Vector3.LerpUnclamped(yolP[yolI], yolP[yolI + 1], u);
        }

        /// Toplam süre T'de, yumuşak kalkış ve frenle yol boyunca ilerleme. Tepe hız toplam süreyi korur.
        void ProfilKur(float T, float L)
        {
            yolT = Mathf.Max(0.05f, T); yolBoy = L;
            yolTa = Mathf.Min(profil.kalkisSure, yolT * profil.kalkisPayi);
            yolTd = Mathf.Min(profil.frenSure, yolT * profil.frenPayi);
            yolVmax = L / Mathf.Max(0.05f, yolT - 0.5f * (yolTa + yolTd));
        }

        // smoothstep rampası: hız v = vmax·S(x), yol = vmax·ta·I(x); I(x) = x³ − x⁴/2 (I(1) = 1/2)
        static float RampaYol(float x) { x = Mathf.Clamp01(x); return x * x * x - 0.5f * x * x * x * x; }
        static float RampaHiz(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
        static float RampaIvme(float x) { x = Mathf.Clamp01(x); return 6f * x * (1f - x); }

        void ProfilAn(float t, out float s, out float v, out float a)
        {
            t = Mathf.Clamp(t, 0f, yolT);
            if (yolTa > 0f && t < yolTa) { float x = t / yolTa; s = yolVmax * yolTa * RampaYol(x); v = yolVmax * RampaHiz(x); a = yolVmax / yolTa * RampaIvme(x); return; }
            float kalan = yolT - t;
            if (yolTd > 0f && kalan < yolTd) { float x = kalan / yolTd; s = yolBoy - yolVmax * yolTd * RampaYol(x); v = yolVmax * RampaHiz(x); a = -yolVmax / yolTd * RampaIvme(x); return; }
            s = yolVmax * yolTa * 0.5f + yolVmax * (t - yolTa); v = yolVmax; a = 0f;
        }

        /// Yürüyüş karesi (tween zamanında t sn): yer, yön (hıza bağlı dönüş hızıyla), adım hızı, eğilme girdileri, yol bakışı.
        void YolAdim(float t)
        {
            float dt = t - yolSonT; yolSonT = t;
            if (dt < 0f) dt = 0f;
            ProfilAn(t, out float s, out float v, out float a);
            var p = YolNokta(Mathf.Min(s, yolBoy), out var yon);
            transform.position = p;
            // gövde yol yönüne (biraz ilerisine) döner; dönüş hızı hıza bağlı
            YolNokta(Mathf.Min(s + 0.08f, yolBoy), out var ileriYon);
            YolNokta(Mathf.Min(s, yolBoy), out _); // indeks geri
            float hedefYaw = Quaternion.LookRotation(-ileriYon).eulerAngles.y;
            float k = Mathf.Clamp01(v / Mathf.Max(0.1f, kosu));
            float enCok = Mathf.Lerp(profil.donusHiziYavas, profil.donusHiziHizli, k);
            float onceki = yolYaw;
            yolYaw = Mathf.MoveTowardsAngle(yolYaw, hedefYaw, enCok * dt);
            // köşeden yayla da hafif gecikmeli izler (yumuşak): yaklaşım
            transform.rotation = Quaternion.Euler(0f, yolYaw, 0f);
            float yawHiz = dt > 0.0001f ? Mathf.DeltaAngle(onceki, yolYaw) / dt : 0f;
            // eğilme girdileri (LateUpdate yayı yumuşatır)
            egHiz = v; egIvme = a; egYaw = Mathf.Lerp(egYaw, yawHiz, dt > 0f ? 1f - Mathf.Exp(-dt * 12f) : 0f);
            // adım hızı ve karışım
            HizAnimasyonu(v);
            if (animator != null && hizParamVar) animator.SetFloat(P_DonusAcisi, egYaw);
            // önce baş: yolun ilerisi bakıştan sapıyorsa baş oraya döner
            if (eller != null && !kucakta)
            {
                float ileri = Mathf.Max(0.35f, v * profil.basOnBakis + 0.25f);
                var hedef = YolNokta(Mathf.Min(s + ileri, yolBoy), out _);
                YolNokta(Mathf.Min(s, yolBoy), out _);
                var d = hedef - p; d.y = 0f;
                if (d.sqrMagnitude > 0.01f && Vector3.Angle(-transform.forward, d) > 12f && s + 0.15f < yolBoy)
                {
                    yolBakis = 0.3f;
                    eller.Ilgi(hedef + Vector3.up * (bas != null ? bas.position.y - transform.position.y : 0.8f), profil.basAgirlik, profil.govdeAgirlik);
                }
            }
        }

        /// Yürüyüş/koşu klibinin karışımını ve adım hızını gerçek hıza eşler (2026-12-21: tam eşleşme). Karışım ağacının Hiz parametresi
        /// gerçek hız (tepe eşiğe kadar); animatör hızı = gerçek hız / o karışımda basan ayağın doğal hızı. Böylece kalkışta, frende,
        /// ağır çekimde ve hız ölçeği değişince de ayak yerde hızla birlikte ilerler (kalan küçük farkı ayak kilidi alır).
        void HizAnimasyonu(float v)
        {
            if (animator == null) return;
            float ust = yuruSinsi ? 0f : yuruKos ? profil.kosuDogalHiz : profil.yuruDogalHiz;
            float h = ust > 0f ? Mathf.Min(v, ust) : 0f;
            if (hizParamVar && ust > 0f) animator.SetFloat(P_Hiz, h);
            float f = yuruSinsi ? profil.sinsiDogalHiz : AyakHizi(h);
            float tam = f > 0.005f ? v / f : (v > 0.001f ? profil.animHizEnCok : 0f);
            float oran = Mathf.Lerp(1f, tam, profil.ayakEslesme);
            animHiz = Mathf.Clamp(oran, 0f, profil.animHizEnCok);
            animator.speed = animHiz * hizOlcek; // ağır çekimde adım da aynı oranda yavaşlar: ayak yere basılı kalır (2026-12-21, moonwalk)
        }

        // Karışım ağacında (Bosta → Yuru 0,79 → Kos 1,15) Hiz değerine göre basan ayağın doğal hızı (m/sn; animatör hızı 1, düz yön).
        // Ölçüldü 2026-12-21 (editörde örnekleme, iki ayak, bilek + parmak, ortanca). Eşiğin altında boşta pozu karıştığı için adım kısalır.
        static readonly float[] TabloH = { 0f, 0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.79f, 0.9f, 1f, 1.1f, 1.15f };
        static readonly float[] TabloF = { 0f, 0.053f, 0.112f, 0.181f, 0.261f, 0.353f, 0.471f, 0.614f, 0.795f, 0.855f, 0.976f, 1.088f, 1.143f };

        static float AyakHizi(float h)
        {
            if (h <= 0f) return 0f;
            for (int i = 1; i < TabloH.Length; i++)
                if (h <= TabloH[i]) return Mathf.Lerp(TabloF[i - 1], TabloF[i], (h - TabloH[i - 1]) / (TabloH[i] - TabloH[i - 1]));
            return TabloF[TabloF.Length - 1] * h / TabloH[TabloH.Length - 1];
        }

        /// Tepe hızı v olan yolun süresi: T = L / v + (kalkış + fren) / 2 (kalkış ve fren süresi T'ye bağlı: birkaç yinelemede oturur).
        float TepeSure(float L, float v)
        {
            float T = L / Mathf.Max(0.1f, v);
            for (int i = 0; i < 5; i++)
            {
                float ta = Mathf.Min(profil.kalkisSure, T * profil.kalkisPayi), td = Mathf.Min(profil.frenSure, T * profil.frenPayi);
                T = L / Mathf.Max(0.1f, v) + 0.5f * (ta + td);
            }
            return T;
        }

        /// Kısa düz adım (eşyaya yaklaşma): yeri yumuşakça taşır, yürüyüş karışımını ve adım hızını her karede gerçek hıza eşler.
        Tween AdimTween(Vector3 hedef, float sure)
        {
            var bas = transform.position; var onceki = bas;
            return Tween.Custom(this, 0f, 1f, sure, (c, u) =>
            {
                float e = 0.5f - 0.5f * Mathf.Cos(u * Mathf.PI);
                var p = Vector3.LerpUnclamped(bas, hedef, e);
                float dt = Time.deltaTime * Mathf.Max(0.0001f, c.hizOlcek);
                float v = dt > 0f ? Vector3.Distance(p, c.transform.position) / dt : 0f;
                c.transform.position = p;
                bool k = c.yuruKos, s0 = c.yuruSinsi; c.yuruKos = false; c.yuruSinsi = false;
                c.HizAnimasyonu(v);
                c.yuruKos = k; c.yuruSinsi = s0;
            });
        }

        // ---------------- ayak kilidi (2026-12-21) ----------------
        bool tirmaniyor;

        /// Ayak kilidi kullanılabilir mi (CocukElleri IK'sı sorar): yerde duran, yürüyen, koşan ve dönen durumlarda. Zıplama, oturma,
        /// eğilme, tırmanma gibi kliplerde ayaklar klibe bırakılır.
        internal bool AyakKilitUygun
        {
            get
            {
                if (!profil.ayakKilidi || tirmaniyor || animator == null || !animator.isActiveAndEnabled) return false;
                if (!KilitDurumu(animator.GetCurrentAnimatorStateInfo(0).shortNameHash)) return false;
                return !animator.IsInTransition(0) || KilitDurumu(animator.GetNextAnimatorStateInfo(0).shortNameHash);
            }
        }

        /// Yerinde duruyor (boşta, yürümüyor, dönmüyor): kilitli ayak duruş pozundan ayrıksa küçük bir adımla yerleşir.
        internal bool AyakYerles => !hareket.isAlive && !donus.isAlive && !alma.isAlive && animator != null
            && animator.GetCurrentAnimatorStateInfo(0).shortNameHash == H_Bosta && !animator.IsInTransition(0);

        static bool KilitDurumu(int h) => h == H_Bosta || h == H_Yuru || h == H_Kos || h == H_Sinsi || h == H_Uzan || h == H_Kucak
            || h == H_DonSag || h == H_DonSol || h == H_Don180 || h == H_Don180Sol;

        /// Karışım ağacının hız parametresi (yürüyüş dışı kısa adımlar için: ör. eşyaya bir adım).
        void HizParam(float v) { if (animator != null && hizParamVar) animator.SetFloat(P_Hiz, v); }

        /// Yürüyüş parçası başlar (varsa yerinde dönüşün ardından): gövde yönü şimdiki bakıştan sürer.
        void YolBasla()
        {
            yolda = true; yolSonT = 0f; yolI = 0; yolYaw = transform.eulerAngles.y;
            egYaw = 0f; donBakis = false;
        }

        // ---------------- önce baş: dönüşte baş hedefe önden gider ----------------
        bool donBakis;
        /// Yerinde dönüşte baş (ve azıcık gövde) hedefe önden döner; dönüş bitince seyrek canlılık döngüsü bakışı yeniden alır.
        void DonBak(Vector3 nokta)
        {
            if (eller == null || kucakta) return;
            donBakis = true;
            float boy = bas != null ? bas.position.y - transform.position.y : 0.8f;
            eller.Ilgi(new Vector3(nokta.x, transform.position.y + boy, nokta.z), 0.85f, 0.1f);
        }

        void YolBitti()
        {
            yolda = false; egHiz = 0f; egIvme = 0f; egYaw = 0f;
            HizParam(profil.yuruDogalHiz); // başka yerde "Yuru" oynarsa düz yürüyüş görünsün
            if (animator != null && hizParamVar) animator.SetFloat(P_DonusAcisi, 0f);
        }

        // ---------------- eğilme, nefes (LateUpdate; omurga kemikleri) ----------------
        Transform omurga, gogus, ustGogus, basK;
        float egHiz, egIvme, egYaw, egPitch, egPitchHiz, egRoll, yolBakis, bostaW;
        bool bostaDurum;

        void HareketKemikleri()
        {
            if (animator == null || !animator.isHuman) return;
            omurga = animator.GetBoneTransform(HumanBodyBones.Spine);
            gogus = animator.GetBoneTransform(HumanBodyBones.Chest);
            ustGogus = animator.GetBoneTransform(HumanBodyBones.UpperChest);
            basK = animator.GetBoneTransform(HumanBodyBones.Head);
            foreach (var p in animator.parameters) if (p.nameHash == P_Hiz) hizParamVar = true;
        }

        void EgilmeUygula()
        {
            if (omurga == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (yolBakis > 0f) yolBakis -= dt;
            const float g = 9.81f;
            float hedefRoll = 0f, hedefPitch = 0f;
            if (yolda && hareket.isAlive)
            {
                // dönüşe yatma: merkezcil ivmenin açısı (sağa dönüşte sağa); hızla birlikte artar
                float yanal = egHiz * egYaw * Mathf.Deg2Rad;
                hedefRoll = Mathf.Clamp(-Mathf.Atan2(yanal, g) * Mathf.Rad2Deg * profil.yatmaOrani, -profil.yatmaEnCok, profil.yatmaEnCok);
                // koşu dönüş klibi kendi yatmasını veriyor: ağırlığı oranında kod yatması azalır (karışım ağacı: Hiz 0,69→1,23 ve |DonusAcisi|)
                if (yuruKos && !yuruSinsi)
                {
                    float kosW = Mathf.Clamp01((Mathf.Min(egHiz, profil.kosuDogalHiz) - profil.yuruDogalHiz) / Mathf.Max(0.01f, profil.kosuDogalHiz - profil.yuruDogalHiz));
                    float donW = Mathf.Clamp01(Mathf.Abs(egYaw) / Mathf.Max(1f, profil.klipDonusHizi));
                    hedefRoll *= 1f - kosW * donW * profil.klipYatmaPayi;
                }
                float hizPay = yuruKos ? Mathf.Clamp01(egHiz / Mathf.Max(0.1f, kosu)) * profil.kosuEgilme : Mathf.Clamp01(egHiz / Mathf.Max(0.1f, hiz)) * profil.yuruEgilme;
                float ivmePay = Mathf.Atan2(egIvme, g) * Mathf.Rad2Deg * profil.ivmeOrani;
                hedefPitch = Mathf.Clamp(hizPay + ivmePay, -profil.egilmeEnCok, profil.egilmeEnCok);
                if (kucakta) { hedefRoll *= 0.3f; hedefPitch *= 0.3f; }
            }
            // öne/arkaya eğilme yay gibi: durunca hafif aşar, oturur
            egPitchHiz += ((hedefPitch - egPitch) * profil.yaySertlik - egPitchHiz * profil.yaySonum) * dt;
            egPitch += egPitchHiz * dt;
            egRoll = Mathf.Lerp(egRoll, hedefRoll, 1f - Mathf.Exp(-dt * 8f));
            // boşta nefes ve ağırlık salınımı (yalnız boşta durumunda; seyrek döngü bayrağı)
            bostaW = Mathf.MoveTowards(bostaW, bostaDurum && !hareket.isAlive && !alma.isAlive ? 1f : 0f, dt * 1.5f);
            float nefes = 0f, salinim = 0f;
            if (bostaW > 0.001f)
            {
                float zt = Time.time;
                nefes = Mathf.Sin(zt * profil.nefesHiz * 2f * Mathf.PI) * profil.nefesAci * bostaW;
                salinim = Mathf.Sin(zt * 0.37f + 1.3f) * profil.salinimAci * bostaW;
            }
            if (Mathf.Abs(egPitch) < 0.02f && Mathf.Abs(egRoll) < 0.02f && bostaW <= 0.001f) return;
            var ileri = -transform.forward; var sag = Vector3.Cross(Vector3.up, ileri);
            // omurga boyunca dağıtılır (ayaklar yerinde kalır); baş yatmanın yarısını geri alır (bakış düz kalsın)
            Dondur(omurga, 0.3f, sag, ileri, egPitch, egRoll + salinim * 0.5f, 0f);
            Dondur(gogus, 0.35f, sag, ileri, egPitch, egRoll + salinim * 0.5f, nefes * 0.4f);
            Dondur(ustGogus, 0.35f, sag, ileri, egPitch, egRoll, nefes * 0.6f);
            if (basK != null) basK.rotation = Quaternion.AngleAxis(-egRoll * 0.5f, ileri) * Quaternion.AngleAxis(-egPitch * 0.4f - nefes * 0.6f, sag) * basK.rotation;
        }

        static void Dondur(Transform k, float pay, Vector3 sag, Vector3 ileri, float pitch, float roll, float ek)
        {
            if (k == null) return;
            k.rotation = Quaternion.AngleAxis(roll * pay, ileri) * Quaternion.AngleAxis(pitch * pay - ek, sag) * k.rotation;
        }
    }
}
