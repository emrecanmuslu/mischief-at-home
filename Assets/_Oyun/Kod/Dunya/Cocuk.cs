using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yaramaz çocuk: hedefe yürür/koşar, döner, uzanır, eşya alır, tırmanır, tepki verir. Yüzü yerel -z yönündedir.
    /// Dosyalar: Cocuk.cs (çekirdek: durma, hız, animatör, canlılık, görünürlük), Cocuk.Yuruyus.cs (yürüyüş, yerinde dönüş, fren, ayak
    /// sesi, eğilme, bakış), Cocuk.Eylem.cs (tepkiler, eşya alma/taşıma, tırmanma, uzanma), Cocuk.Balon.cs (balon).
    /// Hareket (2026-12-22, sıfırdan): kök bir plana göre yürür ve döner (YuruyusPlani: yol, hız, adım evresi, ayak izleri önceden
    /// bellidir), ayaklar IK ile plana göre basar (CocukAyak: basan ayak yerinde çivili, kaymaz). Yürüyüş klipleri animatörün
    /// "Yuruyus" katmanında, zamanı plandan gelir; taban katmanında boşta duruş ve tepkiler oynar (Bosta, Uzan, Zipla, Kikir...).
    /// Yer tutucu bedende (Animator yok) Canlilik tweenleri kullanılır.
    /// Yol bulma: mobilyanın etrafından dolaşır (YolBulucu). Gövdesi kinematik: eşyalar içinden geçemez; yürürken çarptığı küçük
    /// eşyayı tekmeler. Update yok; her hareket bir tween. Elinde bir şey tutabilir; başarıda yere bırakır.
    /// </summary>
    public partial class Cocuk : MonoBehaviour
    {
        public Canlilik beden;
        [Tooltip("Gerçek model: hareket durumları (Bosta, Yuru, Kos, Uzan, Zipla, Kikir, Saskin)")]
        public Animator animator;
        public Transform bas;
        /// Çocuğun sesinin çıktığı yer (2026-12-17): başı (kemik yoksa bedenin bir metre üstü). Bütün çocuk sesleri buradan, 3B.
        public Vector3 SesKonumu => bas != null ? bas.position : transform.position + Vector3.up;
        [Tooltip("Elinde tuttuğu şeyin bağlandığı kemik (sağ el)")]
        public Transform el;
        [Tooltip("Eşya alma / taşıma / sarılma IK'sı (Animator nesnesinde)")]
        public CocukElleri eller;
        [HideInInspector] public Vector3 tutmaKonum; [HideInInspector] public Quaternion tutmaAci = Quaternion.identity;
        [HideInInspector] public bool tutmaVar; // kurucu ölçtü: avuç içinin el kemiğine göre yeri
        [Tooltip("Bu hızın üstünde koşar (metre/sn)")]
        public float kosmaHizi = 1.6f;
        [Header("Balon")]
        public Transform balon;
        public SpriteRenderer balonSimge;
        public TMP_Text unlem, soru, sayac;
        [Tooltip("Balondaki simgenin boyu (metre)")]
        public float simgeBoyu = 0.2f;
        [Header("Hareket")]
        [Tooltip("Yürüme tepe hızı (metre/sn): süresi verilmeyen yürüyüşün süresi bu tepe hızdan kurulur (A4 2026-12-22: 1,1)")]
        public float hiz = 1.1f;
        [Tooltip("Koşma hızı (metre/sn)")]
        public float kosu = 2.3f;
        [Tooltip("Yürürken çarptığı eşyaya verdiği tekme (metre/sn)")]
        public float tekme = 2.2f;

        Vector3 balonOlcek; Tween uzanma, kolTw;
        float kolAgirlik, animHiz = 1f;
        int katYuru = -1, katKol = -1, katTut = -1; // animatör katmanları (adla bulunur): yürüyüş, kollar, tutma
        readonly List<Vector3> noktalar = new();
        GameObject elindeki;
        /// Çocuk boyundaki yol haritasının ajan türü (bölüm yöneticisi ayarlar).
        public static int AjanTuru;

        void Awake()
        {
            balonOlcek = balon.localScale;
            if (balon.TryGetComponent<KamerayaBak>(out var bak)) bak.kacin = true; // balon eşya kapatmasın: öbür yana geçer (2026-12-15)
            if (animator != null)
            {
                katYuru = animator.GetLayerIndex("Yuruyus"); katKol = animator.GetLayerIndex("Kollar"); katTut = animator.GetLayerIndex("Tut");
                if (animator.isHuman) { ayak = new CocukAyak(); ayak.Kur(animator, transform); boyun = animator.GetBoneTransform(HumanBodyBones.Neck); }
            }
            HareketKemikleri();
            CanlilikBaslat();
            balon.gameObject.SetActive(false);
            BalonIcerik(simge: false, unlemVar: false, soruVar: false, sayacVar: false);
        }

        public void Yerles(Vector3 p, float aci)
        {
            PlanKes(); Dur();
            Tween.StopAll(transform); // baştan başlarken (mola → Baştan) yarım kalan yürüyüş/dönüş tweenleri konumu geri çekmesin
            var r = Quaternion.Euler(0, aci, 0);
            transform.SetPositionAndRotation(p, r);
            // ara değerlemeli gövde de ışınlanır (2026-12-15, mola → Baştan): yalnız transform taşınınca gövde eski yerinde kalıyor,
            // birkaç kare sonra çocuğu yarıda kalan yürüyüşün yerine geri çekiyordu
            if (TryGetComponent<Rigidbody>(out var rb)) { rb.position = p; rb.rotation = r; }
            if (ayak != null) ayak.Sifirla(); // ayak izleri yeni yerde, klibin duruşundan alınır
            ilgiHedef = null; kameraBakis = 0f; bostaSure = 0f;
            CanlilikBaslat();
            BalonGizle(true);
            ElindekiniAt(hemen: true);
            if (basindaki != null) { Destroy(basindaki); basindaki = null; }
            if (yuzundeki != null) { Destroy(yuzundeki); yuzundeki = null; }
            if (ayagindaki != null) { Destroy(ayagindaki); ayagindaki = null; }
            KollariUzat(false, 0f);
        }

        /// O5 (kod incelemesi 2026-12-22): Eylem'in gecikmeli geri çağrıları bu sayaçla eskir; Dur() (her yeni hareket, yürüyüş,
        /// Yerles) sayacı artırır, eski eylemin "Bosta"sı sonraki koşunun ortasına düşmez.
        int eylemNo;
        /// Kanepede yatıyor (Eylem "Yat"): bitiş tepkileri (şaşırma, sevinç) onu ayağa kaldırmaz; yeni hareket sıfırlar.
        bool yatiyor;

        /// Her hareketi keser, bedeni boşta duruşa döndürür. Yürürken çağrılırsa çocuk olduğu yerde donmaz: kısa bir frenle (bir iki
        /// kapanış adımı) durur; yerinde dönüş sürerken kesilmez (ardından gelen tepki dönerken oynar). İki oda arasındaki görünmez
        /// geçitteyse önce en yakın odaya çıkar, tepki orada oynar.
        public void Dur()
        {
            YeniHareket();
            if (hareket.isAlive) YuruyusuDurdur();
            if (ekSur.isAlive) ekSur.timeScale = 1f;
            if (donus.isAlive) donus.timeScale = 1f;
            Oynat("Bosta");
        }

        /// Her yeni hareketin başı: eski eylemin gecikmeli çağrıları eskir, uzanma bırakılır, hız çarpanları sıfırlanır.
        void YeniHareket()
        {
            eylemNo++;
            uzanma.Stop(); hizTw.Stop(); hizOlcek = 1f;
            if (yatiyor && animator != null) animator.enabled = true; // yatış pozu elle tutuluyordu (Yat): animatör geri
            if (uyuyor) Uyandir();
            tirmaniyor = false; yatiyor = false; uyuyor = false; esneSure = 0f;
            UzanmaBirak();
            if (beden != null) beden.Sifirla();
            animHiz = 1f; if (animator != null) animator.speed = 1f;
        }

        /// İki kolunu omuz hizasında dümdüz öne uzatarak koşar (kol katmanları; yer tutucu bedende yok). Gerçek zamanla açılır/kapanır.
        public void KollariUzat(bool ac, float sure = 0.35f)
        {
            if (animator == null || katKol < 0) return;
            kolTw.Stop();
            float hedef = ac ? 1f : 0f;
            if (sure <= 0f) { KolAgirlik(hedef); return; }
            kolTw = Tween.Custom(this, kolAgirlik, hedef, sure, (c, w) => c.KolAgirlik(w), Ease.OutQuad, useUnscaledTime: true);
        }

        public bool KollarAcik => kolAgirlik > 0.5f;

        void KolAgirlik(float w) { kolAgirlik = w; if (animator != null && katKol >= 0) animator.SetLayerWeight(katKol, w); }

        /// Tutma katmanı: sağ kol gevşek ~30° öne, parmaklar sapı kavrar. Kollar uzansa da (katman 1) sağ el tutuşta kalır (katman 2 üstte).
        void TutmaPozu(bool ac) { if (animator != null && katTut >= 0) animator.SetLayerWeight(katTut, ac ? 1f : 0f); }

        /// Hareketin kendi hız çarpanı (ağır çekimde zaman normale dönse de çocuk yavaş sürsün diye). 1: normal.
        public void HareketHizi(float s)
        {
            hizOlcek = s;
            if (hareket.isAlive) hareket.timeScale = s;
            if (ekSur.isAlive) ekSur.timeScale = s;
            if (donus.isAlive) donus.timeScale = s;
            // yürüyüşün adımı plan zamanından gelir (plan yavaşlayınca adım da aynı oranda yavaşlar: ayak gövdeyle birlikte ilerler);
            // tepki ve eşya klipleri animatör hızıyla aynı oranda yavaşlar
            if (animator != null) animator.speed = animHiz * s;
        }

        public bool Yuruyor => hareket.isAlive;
        /// Yerinde dönüyor (adımlı ya da hızlı dönüş sürüyor).
        public bool Donuyor => donus.isAlive;
        /// Hareketin hız çarpanı (ağır çekimde 1'den küçük).
        public float HizOlcegi => hizOlcek;

        Tween hizTw; float hizOlcek = 1f;
        /// Yürüyüşün normal hızla kalan süresi (sn).
        public float KalanSure => hareket.isAlive ? Mathf.Max(0f, hareket.durationTotal - hareket.elapsedTimeTotal) : 0f;

        /// Ağır çekim: hareket hızını gerçek zamanla yumuşakça hedefe indirir/çıkarır (ani donma yok).
        public void Yavasla(float hedef, float sure)
        {
            hizTw.Stop();
            if (sure <= 0f) { HareketHizi(hedef); return; }
            hizTw = Tween.Custom(this, hizOlcek, hedef, sure, (c, v) => c.HareketHizi(v), Ease.OutCubic);
        }

        static int Durum(string ad) => Animator.StringToHash(ad);

        /// Animator durumuna (taban katmanı) yumuşak geçiş; aynı durumdaysa baştan başlatmaz.
        void Oynat(string ad, float gecis = 0.18f) => Oynat(Durum(ad), gecis);

        /// bas: klibin kaçıncı saniyesinden başlayacağı (verilirse aynı durumda da baştan oynar).
        /// Geçitten çıkarken (görünmez) hareket ertelenir: çocuk odaya çıkınca oynar.
        void Oynat(int h, float gecis, float bas = float.NegativeInfinity)
        {
            if (animator == null || !animator.isActiveAndEnabled) return;
            if (cikista) { sonraOyna = h; sonraGecis = gecis; sonraBas = bas; return; }
            if (float.IsNegativeInfinity(bas))
            {
                var su = animator.GetCurrentAnimatorStateInfo(0);
                if (su.shortNameHash == h && !animator.IsInTransition(0)) return;
                animator.CrossFadeInFixedTime(h, gecis, 0);
            }
            else animator.CrossFadeInFixedTime(h, gecis, 0, bas);
        }

        // ---------------- canlılık (2026-12-14, kullanıcı: "çocuk kaskatı; Sims gibi canlı olsun") ----------------
        // Tek seyrek döngü (0,35 sn, oyun zamanıyla: molada / yakından bakışta durur; Update yok, kare başı iş yok):
        //  - baş ilgi noktasına döner (CocukElleri IK'sı yumuşatır): oyuncunun tuttuğu yakındaki eşya > kameraya kısa bakış > planın hedefi;
        //  - boşta beklerken 4,5–8 sn'de bir çeşit: etrafa bakınma, düşünme, ağırlık değiştirme, kameraya bakış (art arda aynısı değil).
        // Süs hareketleridir (rastgele); kritik davranış (yol, süre, kaza) deterministik kalır.
        [Tooltip("Planın hedefi (bölüm yöneticisi verir): çocuk boşta ve yürürken başını ona çevirir")]
        [System.NonSerialized] public Transform ilgiHedef;
        Tween canlilikTw; float bostaSure, siradakiCesit = 5f, kameraBakis; int sonCesit = -1;
        const float CanlilikAdim = 0.35f;
        static readonly int H_Bosta = Animator.StringToHash("Bosta"), H_Yuru = Animator.StringToHash("Yuru"),
            H_Kos = Animator.StringToHash("Kos"), H_Uzan = Animator.StringToHash("Uzan"), H_Kucak = Animator.StringToHash("Kucak");

        void CanlilikBaslat()
        {
            canlilikTw.Stop();
            if (animator == null) return;
            canlilikTw = Tween.Delay(this, CanlilikAdim, c => c.Canlilik());
        }

        void Canlilik()
        {
            canlilikTw = Tween.Delay(this, CanlilikAdim, c => c.Canlilik());
            if (animator == null || !animator.isActiveAndEnabled || eller == null) return;
            var st = animator.GetCurrentAnimatorStateInfo(0);
            int h = st.shortNameHash;
            bool gecis = animator.IsInTransition(0);
            // baş: yalnız başı kendi oynamayan durumlarda (boşta ve üstünde yürüyüş, uzanma, kucak)
            bool basSerbest = !gecis && (h == H_Bosta || h == H_Uzan || h == H_Kucak) && basSallaSure <= 0f;
            float w = 0f; Vector3 nokta = default;
            if (basSerbest)
            {
                var tutulan = Saydamlastirici.Tutulan;
                var kam = Camera.main;
                if (tutulan != null && (tutulan.position - transform.position).sqrMagnitude < 6.25f) { nokta = tutulan.position + Vector3.up * 0.1f; w = 0.75f; }
                else if (kameraBakis > 0f && kam != null) { nokta = kam.transform.position; w = 0.6f; }
                else if (ilgiHedef != null && ilgiHedef.gameObject.activeInHierarchy) { nokta = ilgiHedef.position + Vector3.up * 0.15f; w = h == H_Bosta ? 0.6f : 0.4f; }
            }
            if (kameraBakis > 0f) kameraBakis -= CanlilikAdim;
            bostaDurum = h == H_Bosta && !gecis;
            if (yolBakis <= 0f && !donBakis) eller.Ilgi(nokta, w); // yürürken yol bakışı / dönüşte hedef bakışı öncelikli
            // boşta çeşitleri
            bool bosta = h == H_Bosta && !gecis && !planda && !hareket.isAlive && !alma.isAlive && !kucakta && Time.timeScale > 0.5f;
            if (!bosta) { bostaSure = 0f; return; }
            bostaSure += CanlilikAdim;
            if (bostaSure < siradakiCesit) return;
            bostaSure = 0f; siradakiCesit = Random.Range(4.5f, 8f);
            int i = Random.Range(0, 3); if (i >= sonCesit && sonCesit >= 0) i++; // 4 çeşit, art arda aynısı değil
            if (i > 3) i = 0;
            sonCesit = i;
            switch (i)
            {
                case 0: Oynat("EtrafaBak", 0.3f); break;
                case 1: Oynat(Durum("Dusun"), 0.3f, 0.4f); break;
                case 2: Oynat(H_Bosta, 0.6f, Random.Range(0.5f, 3f)); break; // ağırlık değiştirir (aynı klip başka anından)
                default: kameraBakis = 1.8f; break;
            }
        }

        // ---------------- görünürlük (iki oda arasındaki geçit) ----------------
        // Çocuk odaların dışında (duvarın ardında) yürürken görünmez (BolumYoneticisi.GecitGuncelle). Elindeki, kucağındaki, başındaki
        // eşya da onunla birlikte gizlenir; gizliyken aldığı eşya gizlenir, bıraktığı görünür olur (eşya havada süzülmez).
        bool gorunur = true;
        readonly List<Renderer> gizlenen = new();
        static readonly List<Renderer> gorselHavuzu = new();

        public bool Gorunur
        {
            get => gorunur;
            set
            {
                if (gorunur == value) return;
                gorunur = value;
                if (!value) { Gizle(gameObject); return; }
                foreach (var r in gizlenen) if (r != null) r.enabled = true;
                gizlenen.Clear();
            }
        }

        void Gizle(GameObject g)
        {
            g.GetComponentsInChildren(true, gorselHavuzu);
            foreach (var r in gorselHavuzu) if (r.enabled) { r.enabled = false; gizlenen.Add(r); }
            gorselHavuzu.Clear();
        }

        /// Çocuktan ayrılan eşya (bırakılan, yere konan) görünür olur.
        void Goster(GameObject g)
        {
            if (gorunur || g == null) return;
            for (int i = gizlenen.Count - 1; i >= 0; i--)
            {
                var r = gizlenen[i];
                if (r != null && !r.transform.IsChildOf(g.transform)) continue;
                if (r != null) r.enabled = true;
                gizlenen.RemoveAt(i);
            }
        }

        /// Yürürken çarptığı serbest eşyayı tekmeler (tutulanı değil).
        void OnCollisionEnter(Collision c)
        {
            if (!hareket.isAlive) return;
            var r = c.rigidbody; if (r == null || r.isKinematic) return;
            if (r.TryGetComponent<SurukleEsya>(out var e) && e.Tutuluyor) return;
            var ileri = -transform.forward;
            r.AddForce(ileri * tekme + Vector3.up * tekme * 0.6f, ForceMode.VelocityChange);
            r.AddTorque(Random.onUnitSphere * 4f, ForceMode.VelocityChange);
            Tween.PunchLocalRotation(bas, new Vector3(0, 0, 10), 0.3f, 6);
            Ses.Cal3B(Ses.Tur.Firlat, r.position, 0.8f);
        }

        // baş sallama "hayır": animatör kemikleri her karede yazdığı için LateUpdate'te üstüne eklenir; yalnız sallanırken iş yapar.
        // Baş boynun üstünde gövdenin dikey ekseni çevresinde sağa sola döner (2026-12-26 düzeltme): eskiden kemiğin yerel Y ekseninde
        // dönüyordu; bu modelde o eksen yana bakıyor, baş sallamak yerine eğiliyordu ("evet" gibi). Dönüşün bir payını boyun taşır.
        float basSallaSure, basSallaUzun = 0.9f;
        Transform boyun;

        /// "Hayır" baş sallaması (planı bozulunca, istemediği eşya verilince): bedenin duruşu değişmez, yalnız baş iki yana döner.
        public void BasSalla(float sure = 0.9f) { basSallaUzun = sure; basSallaSure = sure; }

        /// Başı (bir payını boyna vererek) gövdenin dikey ekseni çevresinde döndürür.
        void BasDondur(float aci)
        {
            var ek = transform.up;
            if (boyun != null && boyun != bas) { boyun.rotation = Quaternion.AngleAxis(aci * 0.35f, ek) * boyun.rotation; aci *= 0.65f; }
            bas.rotation = Quaternion.AngleAxis(aci, ek) * bas.rotation;
        }

        void LateUpdate()
        {
            if (planda && !hareket.isAlive && !ekSur.isAlive && !donus.isAlive) PlandanCik(); // sürücüsü dışarıdan kesilen plan
            if (ayak != null) ayak.KareSonu();
            EgilmeUygula();
            ElEsyaTut(); // yalnız tek elde dünya eşyası varken iş yapar (A4 tutuş)
            if (basOnculuk > 0f && bas != null)
            {
                basOnculuk -= Time.deltaTime;
                float u = 1f - Mathf.Clamp01(basOnculuk / 0.32f);
                BasDondur(Mathf.Sin(u * Mathf.PI) * basOnculukAci); // dönüşte baş önden gider (yaw)
            }
            if (koklaSure > 0f && bas != null) KoklaBasi(); // koku aldı: burnu havada (Kokla)
            if (esneSure > 0f && bas != null) EsneBasi(); // esniyor (Uyu öncesi)
            if (uyuyor) Nefes(); // uyuyor: göğüs ve baş iner kalkar
            if (basSallaSure <= 0f || bas == null) return;
            basSallaSure -= Time.deltaTime;
            // ~3 kez sağa sola (0,9 sn), başta ve sonda yumuşak
            float t = basSallaUzun - basSallaSure, guc = Mathf.Clamp01(basSallaSure / 0.25f) * Mathf.Clamp01(t / 0.12f);
            BasDondur(Mathf.Sin(t * 21f) * 26f * guc);
        }
    }
}
