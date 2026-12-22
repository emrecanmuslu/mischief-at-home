using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Çocuğun hareket ayarları: hızlanma/fren, köşe yayları, eğilme, bakış, nefes (Cocuk bileşeninde "Hareket profili").</summary>
    [System.Serializable]
    public class HareketProfili
    {
        [Header("Hızlanma / fren")]
        [Tooltip("Durarak başlayan yürüyüşte tam hıza çıkış süresi (sn)")] public float kalkisSure = 0.5f;
        [Tooltip("Varışta duruş (fren) süresi (sn)")] public float frenSure = 0.42f;
        [Tooltip("Kısa yolda kalkış en çok toplam sürenin bu payı (kalkış+fren payı 0,4: tepe hız ortalamanın en çok 1,25 katı)")] [Range(0.05f, 0.45f)] public float kalkisPayi = 0.17f;
        [Tooltip("Kısa yolda fren en çok toplam sürenin bu payı")] [Range(0.05f, 0.45f)] public float frenPayi = 0.23f;
        [Tooltip("Koşunun tepe hızı (m/sn): süre verilmeyen koşuda yol süresi tepe hız bunu aşmayacak biçimde hesaplanır (mobil test 3, 2026-12-22: 1,5)")] public float kosuTepe = 1.5f;
        [Tooltip("Çocuğun en yüksek gerçek hızı (m/sn): süresi verilmiş yürüyüş/koşu da bunu aşmaz (gerekirse süre uzar)")] public float hizEnCok = 1.5f;
        [Tooltip("Süresi verilen yolda ortalama hız bunu aşarsa koşar (m/sn)")] public float kosmaEsigi = 1.25f;

        [Header("Dönüş")]
        [Tooltip("Yürürken köşe yayının yarıçapı (m)")] public float yayYaricapi = 0.6f;
        [Tooltip("Koşarken köşe yayının yarıçapı (m)")] public float kosuYayYaricapi = 0.85f;
        [Tooltip("Yol köşesinin dönüşün dışına en çok itilmesi (m; yol haritasında boşsa): yay bu kadar fazla içeri keser")] public float koseItme = 0.22f;
        [Tooltip("Virajda en çok yanal ivme (m/sn²): yay dar ve hız yüksekse çocuk köşeye girmeden yavaşlar")] public float yanalIvme = 2.2f;
        [Tooltip("Virajda en çok yavaşlama katı (hız en az 1/bu)")] public float virajEnCok = 2.2f;
        [Tooltip("Viraj yavaşlamasının yayılması (ağırlık/m): küçük → daha erken yavaşlar, daha geç açar")] public float virajYumusak = 1.6f;
        [Tooltip("Köşe yayının köşeden en çok içeri kesmesi (m); ajan yarıçapı 0,28 m'nin altında kalmalı")] public float yayKesme = 0.08f;
        [Tooltip("Yola çıkarken bu açıdan büyükse önce yerinde adımla döner, küçükse yay çizerek döner (derece)")] public float pivotEsigi = 120f;
        [Tooltip("Yavaşken gövdenin en çok dönüş hızı (derece/sn)")] public float donusHiziYavas = 520f;
        [Tooltip("Koşarken gövdenin en çok dönüş hızı (derece/sn)")] public float donusHiziHizli = 320f;

        [Header("Eğilme")]
        [Tooltip("Dönüşe yatma: fiziksel yatma açısının bu payı")] [Range(0f, 1f)] public float yatmaOrani = 0.55f;
        [Tooltip("En çok yana yatma (derece)")] public float yatmaEnCok = 10f;
        [Tooltip("Tam koşuda kodun eklediği öne eğilme (derece). Koşu klibi zaten ~15° öne eğik; eksi: klibin eğimini biraz geri alır")] public float kosuEgilme = -3f;
        [Tooltip("Tam yürüyüşte öne eğilme (derece)")] public float yuruEgilme = 2f;
        [Tooltip("Hızlanma/frende eğilme: fiziksel açının bu payı")] [Range(0f, 1f)] public float ivmeOrani = 0.18f;
        [Tooltip("En çok öne/arkaya eğilme (derece)")] public float egilmeEnCok = 4f;
        [Tooltip("Eğilme yayının sertliği (büyük: hızlı toparlanır)")] public float yaySertlik = 70f;
        [Tooltip("Eğilme yayının sönümü (küçük: durunca daha çok aşar)")] public float yaySonum = 9f;

        [Header("Bakış")]
        [Tooltip("Baş yolun kaç saniye ilerisine bakar")] public float basOnBakis = 0.6f;
        [Tooltip("Yol bakışının baş ağırlığı")] [Range(0f, 1f)] public float basAgirlik = 0.75f;
        [Tooltip("Yol bakışında gövdenin payı (önce baş, sonra gövde)")] [Range(0f, 0.5f)] public float govdeAgirlik = 0.15f;

        [Header("Boşta")]
        [Tooltip("Nefes sıklığı (Hz)")] public float nefesHiz = 0.3f;
        [Tooltip("Nefeste göğüs açısı (derece)")] public float nefesAci = 1.1f;
        [Tooltip("Ağırlık salınımı (derece)")] public float salinimAci = 0.8f;

        [Header("Eşyaya uzanma")]
        [Tooltip("Uzanırken elin eşyaya IK ağırlığı")] [Range(0f, 1f)] public float uzanmaAgirlik = 0.8f;
    }

    /// <summary>
    /// Çocuğun yürüyüşü (2026-12-22, hareket sistemi sıfırdan; bkz. YuruyusPlani, CocukAyak).
    /// Her yer değiştirme ve dönüş bir plandır: yürüyüş/koşu/sinsi (Yuru), yerinde dönüş (BakDon), fren (Dur), eşyaya yaklaşma (Al),
    /// geçitten çıkış. Plan önceden kurulur; bir tween plan zamanını ilerletir (PlanAdim): kök yere ve yöne oturur, animatörün yürüyüş
    /// katmanı adım evresini ve ağırlığını alır, ayak IK'sı izleri, ayak sesi basış anını plandan okur. Ağır çekim tween'in zaman
    /// ölçeğidir: her şey aynı oranda yavaşlar, ayak kaymaz. Yürürken yeni hedef verilirse plan şimdiki hız ve adımdan sürer.
    /// Süre sözleşmesi: Yuru'nun döndürdüğü dizinin süresi yol uzunluğundan ve tepe hızdan (TepeSure) ya da verilen süreden kurulur.
    /// </summary>
    public partial class Cocuk
    {
        [Tooltip("Hareket ayarları (hızlanma, yay dönüş, eğilme, bakış, nefes)")]
        public HareketProfili profil = new();

        readonly YuruyusPlani plan = new();
        CocukAyak ayak;
        /// hareket: yürüyüş (ve tırmanma) dizisi; donus: yerinde dönüş; ekSur: yürüyüş sayılmayan plan (fren, yaklaşma, geçitten çıkış).
        Sequence hareket; Tween donus, ekSur, katmanTw;
        bool planda, planYurume, cikista, tirmaniyor;
        float planT, katmanW, adimSes = 0.65f;
        int yuruDurum, adimKalan, sonraOyna;
        float sonraGecis, sonraBas, donBekleyenYaw;
        bool donBekleyen, donBekleyenAdimli;
        readonly int[] adimNo = new int[2];
        readonly List<Vector3> ekYol = new(), tahminYol = new();
        static readonly int P_Faz = Animator.StringToHash("Faz"), P_FazSinsi = Animator.StringToHash("FazSinsi");
        /// Bundan küçük dönüş hızlıdır (0,3 sn), süresi sayılmaz (derece).
        const float DonEsik = 35f;

        Quaternion Yuzu(Vector3 nokta)
        {
            var d = nokta - transform.position; d.y = 0;
            return d.sqrMagnitude < 0.0001f ? transform.rotation : Quaternion.LookRotation(-d);
        }

        // ---------------- yürüyüş ----------------
        /// Hedefe yürür; süre 0 ise normal hızla (kosarak: koşu hızıyla). Bitince geriye dönen dizi tamamlanır.
        /// sinsi: planına sokulurken (bölüm yöneticisi) yürüyüş yerine "Sinsi" (sneak walk); koşu değişmez.
        public Sequence Yuru(Vector3 hedef, float sure = 0f, bool kosarak = false, float hizCarpani = 1f, bool sinsi = false)
        {
            PlanDurumu(out var q); // süren hareketin hızı, adım evresi, ayakları
            HareketKes(); YeniHareket();
            float uzunluk = YolBulucu.Bul(q.bas, hedef, noktalar, gecit: true);
            bool sureVerildi = sure > 0f;
            // süre tepe hızdan kurulur, ortalamadan değil (kalkış/frende tepe aşmasın): koşu kosuTepe, yürüyüş/sinsi 'hiz' (A4 2026-12-22:
            // yürüyüş de tepe hızla; önce ortalama 1,1 idi → tepe ~1,36 m/sn, kullanıcı "biraz yavaşlat": tepe 1,1)
            if (sure <= 0f) sure = Mathf.Max(0.2f, YuruyusPlani.TepeSure(uzunluk, (kosarak ? profil.kosuTepe : hiz) * hizCarpani, profil));
            hareket = Sequence.Create();
            Oynat("Bosta", 0.2f);
            if (uzunluk < 0.02f)
            {
                if (q.basHiz > 0.2f) FrenBaslat(q); else PlandanCik();
                hareket.Chain(Tween.Delay(0.05f));
                return hareket;
            }
            // koşu/yürüyüş seçimi; süre verilmişse ortalama hız eşiği
            bool kos = sureVerildi ? uzunluk / sure > Mathf.Min(kosmaHizi, profil.kosmaEsigi) : (kosarak ? kosu : hiz) * hizCarpani > kosmaHizi;
            q.koseler = noktalar; q.tur = kos ? YuruyusTuru.Kos : sinsi ? YuruyusTuru.Sinsi : YuruyusTuru.Yuru;
            q.sure = sure; q.sureVerildi = sureVerildi; q.hizCarpani = hizCarpani;
            float T = plan.YuruKur(q);
            // ayak sesi: zemine göre, basan ayağın yerinden (3B). Telefonda duyulsun: yürüyüş 0,65, koşu 0,8, sinsi 0,3 (parmak ucu)
            adimSes = kos ? 0.8f : q.tur == YuruyusTuru.Sinsi ? 0.3f : Mathf.Lerp(0.5f, 0.65f, Mathf.Clamp01(hizCarpani));
            adimKalan = int.MaxValue;
            PlanBasla(true);
            hareket.Chain(Tween.Custom(this, 0f, T, T, (c, t) => c.PlanAdim(t), Ease.Linear));
            hareket.ChainCallback(this, c => c.PlanTamam());
            return hareket;
        }

        /// Hedefe varış süresi tahmini: yol uzunluğu (köşelerle) ve tepe hız tavanıyla, Yuru'nun süreyi kurduğu gibi (kaza anına bağlı
        /// efektler için). Viraj yavaşlaması sayılmaz: en fazla birkaç onda bir erken. Yürüyüşün kendi yol listesine dokunmaz.
        public float VarisTahmini(Vector3 hedef, bool kosarak = true)
        {
            float L = YolBulucu.Bul(transform.position, hedef, tahminYol, gecit: true);
            return Mathf.Max(0.2f, YuruyusPlani.TepeSure(L, Mathf.Min(kosarak ? profil.kosuTepe : hiz, profil.hizEnCok), profil));
        }

        /// Kalan yol (metre, düz çizgi değil köşelerle).
        public float KalanYol(Vector3 hedef) => YolBulucu.Bul(transform.position, hedef, tahminYol, gecit: true);

        // ---------------- yerinde dönüş ----------------
        /// Hedefe döner; döndüğü süreyi verir (hızlı dönüşte 0). Ayaklar adım atarak döner (kaymaz). adimli: false ise hep hızlı
        /// (0,3 sn; eylemin kendi zamanlaması varsa). Yürürken çağrılırsa bir şey yapmaz (yön yolundur); fren sürerken çağrılırsa
        /// dönüş fren bitince başlar (süre ona göre).
        public float BakDon(Vector3 nokta, bool adimli = true)
        {
            if (hareket.isAlive) return 0f;
            var d = nokta - transform.position; d.y = 0f;
            if (d.sqrMagnitude < 0.0001f) return 0f;
            float hedefYaw = Quaternion.LookRotation(-d).eulerAngles.y;
            if (ekSur.isAlive)
            {
                donBekleyen = true; donBekleyenYaw = hedefYaw; donBekleyenAdimli = adimli;
                float m0 = Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.y, hedefYaw));
                return adimli && m0 >= DonEsik ? Mathf.Max(0f, ekSur.duration - ekSur.elapsedTime) + YuruyusPlani.DonusSure(m0) : 0f;
            }
            return Don(hedefYaw, adimli, nokta);
        }

        float Don(float hedefYaw, bool adimli, Vector3 nokta)
        {
            float a = Mathf.DeltaAngle(transform.eulerAngles.y, hedefYaw), m = Mathf.Abs(a);
            if (m < 0.5f) return 0f;
            bool hizli = !adimli || m < DonEsik;
            float sure = hizli ? 0.3f : YuruyusPlani.DonusSure(m);
            DonBaslat(hedefYaw, sure);
            if (!hizli) DonBak(nokta);                                                                        // önce baş hedefe döner
            else if (m > 8f && animator != null) { basOnculuk = 0.32f; basOnculukAci = Mathf.Sign(a) * Mathf.Min(m, 35f) * 0.6f; }
            return hizli ? 0f : sure;
        }

        /// Olduğu yerde 'aci' derece döner (dans).
        void DonAci(float aci, float sure)
        {
            if (hareket.isAlive) return;
            DonBaslat(transform.eulerAngles.y + Mathf.Clamp(aci, -179.5f, 179.5f), sure);
        }

        void DonBaslat(float hedefYaw, float sure)
        {
            PlanDurumu(out var q);
            HareketKes();
            plan.DonKur(q.bas, q.yaw, hedefYaw, sure, q.sol, q.sag);
            adimSes = 0.32f; adimKalan = 3; // yerinde dönüşte en çok üç yumuşak adım sesi
            PlanBasla(false);
            donus = Tween.Custom(this, 0f, sure, sure, (c, t) => c.PlanAdim(t), Ease.Linear).OnComplete(this, c => c.DonBitti());
            donus.timeScale = hizOlcek;
        }

        void DonBitti()
        {
            planda = false; donBakis = false; egYaw = 0f;
            if (ayak != null) ayak.PlanBitti();
            KatmanSondur();
        }

        // baş dönüşe önden gider (küçük dönüş): LateUpdate'te animatörün üstüne eklenir, yalnız o kısa anda iş yapar
        float basOnculuk, basOnculukAci;
        bool donBakis;

        /// Yerinde dönüşte baş (ve azıcık gövde) hedefe önden döner; dönüş bitince seyrek canlılık döngüsü bakışı yeniden alır.
        void DonBak(Vector3 nokta)
        {
            if (eller == null || kucakta) return;
            donBakis = true;
            float boy = bas != null ? bas.position.y - transform.position.y : 0.8f;
            eller.Ilgi(new Vector3(nokta.x, transform.position.y + boy, nokta.z), 0.85f, 0.1f);
        }

        // ---------------- durma: fren, geçitten çıkış ----------------
        /// Yürüyüş durdurulur (Dur): hız varsa kısa fren planı; görünmez geçitteyse en yakın odaya yürür, orada durur.
        void YuruyusuDurdur()
        {
            if (!planda) { hareket.Stop(); return; } // tırmanma dizisi: olduğu yerde kesilir
            PlanDurumu(out var q);
            hareket.Stop();
            // görünmez geçitteyse — ya da eşikte görünürken durdurulup freni onu geçide taşıyacaksa — orada durmaz, odaya çıkar
            float frenT = Mathf.Clamp(q.basHiz * 0.22f, 0.16f, 0.32f);
            if (YolBulucu.GecitVar && (!gorunur || (YolBulucu.Gecitte != null && YolBulucu.Gecitte(q.bas + q.basYon * (q.basHiz * frenT * 0.5f + 0.1f)))))
            {
                float L = YolBulucu.GecittenCik(q.bas, ekYol);
                if (L > 0.05f)
                {
                    q.koseler = ekYol; q.tur = plan.Tur;
                    q.sure = Mathf.Max(0.2f, YuruyusPlani.TepeSure(L, plan.Tur == YuruyusTuru.Kos ? profil.kosuTepe : hiz, profil));
                    float sure = plan.YuruKur(q);
                    cikista = true;
                    PlanBasla(true);
                    ekSur = Tween.Custom(this, 0f, sure, sure, (c, t) => c.PlanAdim(t), Ease.Linear).OnComplete(this, c => c.EkSurBitti());
                    return;
                }
            }
            if (q.basHiz > 0.2f) FrenBaslat(q); else PlandanCik();
        }

        /// Şimdiki hızdan yumuşakça durur: hıza göre 0,16–0,32 sn, gidiş yönünde kısa bir yol (mobilyaya girmez); ayaklar adımını
        /// tamamlar, geride kalan ayak durunca öbürünün yanına gelir (CocukAyak düzeltme adımı).
        void FrenBaslat(YuruyusIstegi q)
        {
            float T = Mathf.Clamp(q.basHiz * 0.22f, 0.16f, 0.32f);
            ekYol.Clear(); ekYol.Add(YolBulucu.Kirp(q.bas, q.bas + q.basYon * (q.basHiz * T * 0.5f)));
            q.koseler = ekYol; q.fren = true; q.sure = T; q.sureVerildi = true; q.tur = plan.Tur;
            float sure = plan.YuruKur(q);
            PlanBasla(true);
            ekSur = Tween.Custom(this, 0f, sure, sure, (c, t) => c.PlanAdim(t), Ease.Linear).OnComplete(this, c => c.EkSurBitti());
        }

        /// Eşyaya yaklaşma (Al): eşyaya döner ve dibine yürür; süresini verir. Yerindeyse yalnız döner.
        float Yaklas(YuruyusIstegi q, Vector3 durak, Vector3 yon, float adim)
        {
            float sure;
            if (adim > 0.03f || q.basHiz > 0.2f)
            {
                ekYol.Clear(); ekYol.Add(durak);
                q.koseler = ekYol; q.tur = YuruyusTuru.Yuru; q.sure = Mathf.Clamp(adim / (hiz * 0.6f), 0.35f, 0.9f);
                sure = plan.YuruKur(q);
                adimSes = 0.45f; adimKalan = int.MaxValue;
                PlanBasla(true);
            }
            else
            {
                float hedefYaw = Quaternion.LookRotation(-yon).eulerAngles.y;
                if (Mathf.Abs(Mathf.DeltaAngle(q.yaw, hedefYaw)) < 1f) { PlandanCik(); return 0f; }
                sure = 0.3f;
                plan.DonKur(q.bas, q.yaw, hedefYaw, sure, q.sol, q.sag);
                adimSes = 0.3f; adimKalan = 2;
                PlanBasla(false);
            }
            ekSur = Tween.Custom(this, 0f, sure, sure, (c, t) => c.PlanAdim(t), Ease.Linear).OnComplete(this, c => c.EkSurBitti());
            return sure;
        }

        void EkSurBitti()
        {
            planda = false; cikista = false; egHiz = 0f; egIvme = 0f; egYaw = 0f;
            if (ayak != null) ayak.PlanBitti();
            KatmanSondur();
            // ertelenenler: geçitten çıkınca oynayacak tepki, fren bitince başlayacak dönüş
            if (sonraOyna != 0) { int h = sonraOyna; sonraOyna = 0; Oynat(h, sonraGecis, sonraBas); }
            if (donBekleyen) { donBekleyen = false; Don(donBekleyenYaw, donBekleyenAdimli, transform.position - Quaternion.Euler(0f, donBekleyenYaw, 0f) * Vector3.forward); }
        }

        // ---------------- plan ----------------
        /// Süren hareketin durumu (yeni planın başlangıcı): yer, yön, hız, adım evresi ve iki ayak.
        void PlanDurumu(out YuruyusIstegi q)
        {
            q = new YuruyusIstegi { bas = transform.position, yaw = transform.eulerAngles.y, profil = profil, yuruHiz = hiz, kosuHiz = kosu, hizCarpani = 1f };
            if (planda && plan.Gecerli)
            {
                plan.Kok(planT, out _, out _, out float v, out _, out _, out float fz, out _);
                q.faz = fz;
                var d = plan.Yer(planT + 0.04f) - plan.Yer(planT - 0.02f); d.y = 0f;
                if (v > 0.2f && d.sqrMagnitude > 1e-8f) { q.basHiz = v; q.basYon = d.normalized; }
                q.sol = PlanAyak(0); q.sag = PlanAyak(1);
            }
            else if (ayak != null) { q.sol = ayak.Durum(0); q.sag = ayak.Durum(1); }
            else
            {
                // yer tutucu beden (ayak yok): izler kökün iki yanında sayılır
                var r = transform.rotation;
                q.sol = new AyakBas { yer = q.bas + r * new Vector3(YuruyusPlani.Yan, 0f, 0f), yaw = q.yaw };
                q.sag = new AyakBas { yer = q.bas + r * new Vector3(-YuruyusPlani.Yan, 0f, 0f), yaw = q.yaw };
            }
        }

        AyakBas PlanAyak(int k)
        {
            plan.Ayak(k, planT, out var p, out float y, out float u, out _, out _);
            var d = new AyakBas { yer = p, yaw = y };
            if (u >= 0f && plan.SimdikiAdim(k, planT, out var ad)) { d.havada = true; d.u = u; d.hedef = ad.nereye; d.hedefYaw = ad.yawNereye; d.hiz = YuruyusPlani.SalinimHizi(ad, planT); }
            return d;
        }

        /// Sürenleri keser (yeni plan kurulmadan hemen önce; ayaklar ve katman yeni planla sürer).
        void HareketKes()
        {
            hareket.Stop(); ekSur.Stop(); donus.Stop();
            cikista = false; donBekleyen = false; donBakis = false; sonraOyna = 0;
        }

        /// Her şeyi olduğu yerde keser (ışınlama, tırmanma): fren yok.
        void PlanKes() { HareketKes(); PlandanCik(); }

        /// Yeni kurulan plan başlar: yürüyüşse katmanda doğru klip (yürü/koş/sinsi; katman açıksa yumuşak geçiş), ilk kare hemen.
        void PlanBasla(bool yurume)
        {
            planda = true; planYurume = yurume; adimNo[0] = adimNo[1] = 0;
            katmanTw.Stop();
            if (yurume && animator != null && katYuru >= 0)
            {
                int h = plan.Tur == YuruyusTuru.Kos ? H_Kos : plan.Tur == YuruyusTuru.Sinsi ? H_Sinsi : H_Yuru;
                if (h != yuruDurum)
                {
                    if (katmanW > 0.05f) animator.CrossFadeInFixedTime(h, 0.2f, katYuru); else animator.Play(h, katYuru);
                    yuruDurum = h;
                }
            }
            PlanAdim(0f);
        }

        /// Plan karesi (tween zamanı t sn): kök, yürüyüş katmanı, ayak izleri (IK aynı karede okur), ayak sesi, yol bakışı.
        void PlanAdim(float t)
        {
            planT = t;
            plan.Kok(t, out var p, out float yaw, out float v, out float iv, out float donusHizi, out float fz, out float w);
            transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f));
            egHiz = v; egIvme = iv; egYaw = donusHizi;
            if (animator != null && katYuru >= 0)
            {
                KatmanAgirlik(Mathf.MoveTowards(katmanW, w, Time.deltaTime * 6f));
                animator.SetFloat(P_Faz, Mathf.Repeat(fz, 1f)); animator.SetFloat(P_FazSinsi, Mathf.Repeat(fz * 0.5f, 1f));
            }
            float bosluk = plan.Olcu.bosluk;
            for (int k = 0; k < 2; k++)
            {
                plan.Ayak(k, t, out var ap, out float ay, out float u, out float s, out int sonraki);
                if (ayak != null) ayak.PlanGir(k, ap, ay, u, s, bosluk, !planYurume);
                if (sonraki <= adimNo[k]) continue;
                adimNo[k] = sonraki; // ayak yere bastı
                if (adimKalan > 0) { adimKalan--; AdimCal(plan.Adimlar(k)[sonraki - 1].nereye, adimSes); }
            }
            // önce baş: yolun ilerisi bakıştan sapıyorsa baş oraya döner
            if (eller == null || kucakta || v < 0.05f) return;
            float ileriT = t + profil.basOnBakis + 0.2f;
            if (ileriT >= plan.Sure - 0.05f) return;
            var hedef = plan.Yer(ileriT); var d = hedef - p; d.y = 0f;
            if (d.sqrMagnitude < 0.04f || Vector3.Angle(-transform.forward, d) <= 12f) return;
            yolBakis = 0.3f;
            eller.Ilgi(hedef + Vector3.up * (bas != null ? bas.position.y - transform.position.y : 0.8f), profil.basAgirlik, profil.govdeAgirlik);
        }

        /// Yürüyüş tamamlandı (vardı): ayaklar son izlerinde, beden boşta.
        void PlanTamam()
        {
            planda = false; egHiz = 0f; egIvme = 0f; egYaw = 0f;
            if (ayak != null) ayak.PlanBitti();
            KatmanSondur();
            animHiz = 1f; if (animator != null) animator.speed = 1f;
            Oynat("Bosta", 0.25f);
        }

        /// Plan yarıda bırakılır: kök olduğu yerde kalır, havadaki ayak adımını tamamlar.
        void PlandanCik()
        {
            if (!planda) return;
            planda = false; egHiz = 0f; egIvme = 0f; egYaw = 0f;
            if (ayak != null) ayak.PlandanCik(plan, planT);
            KatmanSondur();
        }

        void KatmanAgirlik(float w)
        {
            if (w == katmanW) return;
            katmanW = w;
            if (animator != null && katYuru >= 0) animator.SetLayerWeight(katYuru, w);
        }

        void KatmanSondur()
        {
            katmanTw.Stop();
            if (katmanW <= 0.01f) { KatmanAgirlik(0f); return; }
            katmanTw = Tween.Custom(this, katmanW, 0f, 0.2f, (c, x) => c.KatmanAgirlik(x), Ease.OutQuad);
        }

        /// Ayak IK'sı (CocukElleri.OnAnimatorIK çağırır). Ayak yoksa (insansı değil) false.
        internal bool AyakIK()
        {
            if (ayak == null) return false;
            ayak.Uygula(Time.deltaTime * hizOlcek, tirmaniyor);
            return true;
        }

        // ---------------- ayak sesi ----------------
        /// Ayak sesinin duyulduğu en uzak mesafe (m): oda ölçeği, tavandaki kameradan rahat duyulur.
        const float AdimErisim = 13f;
        /// Geliştirici: her adımı konsola yazar (zemin, klip); Play testinde MCP ile açılır.
        public static bool AdimGunlugu;

        /// Zemine göre adım sesi (halı/parke/fayans/çim), basan ayağın yerinden; perde çocuk ayağına göre hafif, ağır çekimde kalınlaşır.
        void AdimCal(Vector3 p, float ses)
        {
            var tur = Zemin.AdimSesi(p);
            Ses.Cal3B(tur, p, ses, 1.1f * Mathf.Lerp(0.8f, 1f, hizOlcek), AdimErisim);
            if (AdimGunlugu) Debug.Log($"[Adım] {name} zemin={Zemin.Bul(p)} klip={(Ses.SonKlip != null ? Ses.SonKlip.name : "-")} ses={ses:0.00} t={Time.time:0.00}");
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
        }

        /// Dönüşe doğru yatma, koşu/hızlanmada öne, frende geriye eğilme (durunca yay gibi hafif aşıp oturur); boşta nefes ve salınım.
        /// Girdiler plandan gelir (hız, ivme, dönüş hızı); omurga boyunca dağıtılır, ayaklar yerinde kalır.
        void EgilmeUygula()
        {
            if (omurga == null) return;
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            if (yolBakis > 0f) yolBakis -= dt;
            const float g = 9.81f;
            float hedefRoll = 0f, hedefPitch = 0f;
            if (planda)
            {
                bool kos = plan.Tur == YuruyusTuru.Kos;
                // dönüşe yatma: merkezcil ivmenin açısı (sağa dönüşte sağa); hızla birlikte artar
                float yanal = egHiz * egYaw * Mathf.Deg2Rad;
                hedefRoll = Mathf.Clamp(-Mathf.Atan2(yanal, g) * Mathf.Rad2Deg * profil.yatmaOrani, -profil.yatmaEnCok, profil.yatmaEnCok);
                float hizPay = kos ? Mathf.Clamp01(egHiz / Mathf.Max(0.1f, kosu)) * profil.kosuEgilme : Mathf.Clamp01(egHiz / Mathf.Max(0.1f, hiz)) * profil.yuruEgilme;
                float ivmePay = Mathf.Atan2(egIvme, g) * Mathf.Rad2Deg * profil.ivmeOrani;
                hedefPitch = Mathf.Clamp(hizPay + ivmePay, -profil.egilmeEnCok, profil.egilmeEnCok);
                if (kucakta) { hedefRoll *= 0.3f; hedefPitch *= 0.3f; }
            }
            // öne/arkaya eğilme yay gibi: durunca hafif aşar, oturur
            egPitchHiz += ((hedefPitch - egPitch) * profil.yaySertlik - egPitchHiz * profil.yaySonum) * dt;
            egPitch += egPitchHiz * dt;
            egRoll = Mathf.Lerp(egRoll, hedefRoll, 1f - Mathf.Exp(-dt * 8f));
            // boşta nefes ve ağırlık salınımı (yalnız boşta durumunda; seyrek döngü bayrağı)
            bostaW = Mathf.MoveTowards(bostaW, bostaDurum && !planda && !hareket.isAlive && !alma.isAlive ? 1f : 0f, dt * 1.5f);
            float nefes = 0f, salinim = 0f;
            if (bostaW > 0.001f)
            {
                float zt = Time.time;
                nefes = Mathf.Sin(zt * profil.nefesHiz * 2f * Mathf.PI) * profil.nefesAci * bostaW;
                salinim = Mathf.Sin(zt * 0.37f + 1.3f) * profil.salinimAci * bostaW;
            }
            if (Mathf.Abs(egPitch) < 0.02f && Mathf.Abs(egRoll) < 0.02f && bostaW <= 0.001f) return;
            var ileri = -transform.forward; var sag = Vector3.Cross(Vector3.up, ileri);
            // omurga boyunca dağıtılır; baş yatmanın yarısını geri alır (bakış düz kalsın)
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
