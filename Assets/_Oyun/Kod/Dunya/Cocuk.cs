using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yaramaz çocuk: niyetini keçe düşünce balonuyla gösterir, hedefe yürür/koşar, uzanır, şaşırır, kıkırdar.
    /// Kök yürür ve döner. Gerçek modelde hareketler Animator durumlarıyla oynar (Bosta, Yuru, Kos, Uzan, Zipla, Kikir, Saskin);
    /// yer tutucu bedende Canlilik tweenleri kullanılır. Yüzü yerel -z yönündedir.
    /// Yol bulma: mobilyanın etrafından dolaşır (YolBulucu, köşe köşe tween). Gövdesi kinematik:
    /// eşyalar içinden geçemez; yürürken çarptığı küçük eşyayı tekmeler. Update yok; her hareket bir tween.
    /// Ağır çekimde balon geri sayımı gösterir. Elinde bir şey tutabilir (çatal); başarıda yere bırakır.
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
        [Tooltip("Yürüme hızı (metre/sn)")]
        public float hiz = 1.1f;
        [Tooltip("Koşma hızı (metre/sn)")]
        public float kosu = 2.3f;
        [Tooltip("Yürürken çarptığı eşyaya verdiği tekme (metre/sn)")]
        public float tekme = 2.2f;

        Vector3 balonOlcek; Sequence hareket; Tween uzanma, donus, kolTw;
        float kolAgirlik, animHiz = 1f;
        readonly List<Vector3> noktalar = new();
        GameObject elindeki;
        /// Çocuk boyundaki yol haritasının ajan türü (bölüm yöneticisi ayarlar).
        public static int AjanTuru;

        void Awake()
        {
            balonOlcek = balon.localScale;
            if (balon.TryGetComponent<KamerayaBak>(out var bak)) bak.kacin = true; // balon eşya kapatmasın: öbür yana geçer (2026-12-15)
            if (animator != null && animator.isHuman)
            {
                ayakSol = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
                ayakSag = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            }
            ayakVar = ayakSol != null && ayakSag != null;
            HareketKemikleri();
            CanlilikBaslat();
            balon.gameObject.SetActive(false);
            BalonIcerik(simge: false, unlemVar: false, soruVar: false, sayacVar: false);
        }

        public void Yerles(Vector3 p, float aci)
        {
            DonusKes(); Dur();
            Tween.StopAll(transform); // baştan başlarken (mola → Baştan) yarım kalan yürüyüş/dönüş tweenleri konumu geri çekmesin
            var r = Quaternion.Euler(0, aci, 0);
            transform.SetPositionAndRotation(p, r);
            // ara değerlemeli gövde de ışınlanır (2026-12-15, mola → Baştan): yalnız transform taşınınca gövde eski yerinde kalıyor,
            // birkaç kare sonra çocuğu yarıda kalan yürüyüşün yerine geri çekiyordu
            if (TryGetComponent<Rigidbody>(out var rb)) { rb.position = p; rb.rotation = r; }
            ilgiHedef = null; kameraBakis = 0f; bostaSure = 0f;
            CanlilikBaslat();
            BalonGizle(true);
            ElindekiniAt(hemen: true);
            if (basindaki != null) { Destroy(basindaki); basindaki = null; }
            KollariUzat(false, 0f);
        }

        /// O5 (kod incelemesi 2026-12-22): Eylem'in gecikmeli geri çağrıları bu sayaçla eskir; Dur() (her yeni hareket, yürüyüş,
        /// Yerles) sayacı artırır, eski eylemin "Bosta"sı sonraki koşunun ortasına düşmez.
        int eylemNo;

        /// Her hareketi keser, bedeni boşta sallanmaya döndürür.
        public void Dur()
        {
            eylemNo++;
            // adımlı dönüş sürerken kesilmez (2026-12-16): ardından gelen hareket dönüş bitince oynar (Oynat erteler)
            hareket.Stop(); uzanma.Stop(); if (!DonuyorKlip) donus.Stop(); hizTw.Stop(); hizOlcek = 1f;
            tirmaniyor = false;
            if (yolda) YolBitti();
            UzanmaBirak();
            if (beden != null) beden.Sifirla();
            animHiz = 1f; if (animator != null) animator.speed = DonuyorKlip ? donHiz : 1f;
            Oynat("Bosta");
        }

        /// İki kolunu omuz hizasında dümdüz öne uzatarak koşar (kol katmanları; yer tutucu bedende yok). Gerçek zamanla açılır/kapanır.
        public void KollariUzat(bool ac, float sure = 0.35f)
        {
            if (animator == null || animator.layerCount < 2) return;
            kolTw.Stop();
            float hedef = ac ? 1f : 0f;
            if (sure <= 0f) { KolAgirlik(hedef); return; }
            kolTw = Tween.Custom(this, kolAgirlik, hedef, sure, (c, w) => c.KolAgirlik(w), Ease.OutQuad, useUnscaledTime: true);
        }

        public bool KollarAcik => kolAgirlik > 0.5f;

        void KolAgirlik(float w) { kolAgirlik = w; animator.SetLayerWeight(1, w); }

        /// Tutma katmanı (2): sağ kol gevşek ~30° öne, parmaklar sapı kavrar. Kollar uzansa da (katman 1) sağ el tutuşta kalır (katman 2 üstte).
        void TutmaPozu(bool ac) { if (animator != null && animator.layerCount > 2) animator.SetLayerWeight(2, ac ? 1f : 0f); }

        /// Hareketin kendi hız çarpanı (ağır çekimde zaman normale dönse de çocuk yavaş sürsün diye). 1: normal.
        public void HareketHizi(float s)
        {
            hizOlcek = s;
            if (hareket.isAlive) hareket.timeScale = s;
            // adım animasyonu yürüyüşle aynı oranda yavaşlar (mobil test 2026-12-21, "moonwalk"): eskiden yürürken en az 0,3'te tutuluyordu;
            // ağır çekimde gövde %2–10 hızla ilerlerken ayaklar %30 hızla koşuyordu, çocuk yerinde kayıyordu
            if (animator != null) animator.speed = animHiz * s;
        }

        public bool Yuruyor => hareket.isAlive;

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

        /// Animator durumuna yumuşak geçiş (aynı durumdaysa baştan başlatmaz).
        void Oynat(string ad, float gecis = 0.18f)
        {
            if (animator == null || !animator.isActiveAndEnabled) return;
            int h = Durum(ad);
            if (DonuyorKlip) { donSonra = h; donSonraGecis = gecis; return; } // dönüş adımları bitince
            var su = animator.GetCurrentAnimatorStateInfo(0);
            if (su.shortNameHash == h && !animator.IsInTransition(0)) return;
            animator.CrossFadeInFixedTime(h, gecis, 0);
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
        static readonly int H_Bosta = Animator.StringToHash("Bosta"), H_Yuru = Animator.StringToHash("Yuru"), H_Sinsi = Animator.StringToHash("Sinsi"),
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
            // baş: yalnız başı kendi oynamayan durumlarda (boşta, yürüyüş, uzanma, kucak)
            bool basSerbest = !gecis && (h == H_Bosta || h == H_Yuru || h == H_Sinsi || h == H_Uzan || h == H_Kucak) && basSallaSure <= 0f;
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
            bool bosta = h == H_Bosta && !gecis && !hareket.isAlive && !alma.isAlive && !kucakta && Time.timeScale > 0.5f;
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
                case 1: animator.CrossFadeInFixedTime(Durum("Dusun"), 0.3f, 0, 0.4f); break;
                case 2: animator.CrossFadeInFixedTime(H_Bosta, 0.6f, 0, Random.Range(0.5f, 3f)); break; // ağırlık değiştirir (aynı klip başka anından)
                default: kameraBakis = 1.8f; break;
            }
        }

        /// Plan adımı öncesi kısa düşünme ("şimdi ne yapsam?").
        public void Dusun()
        {
            if (animator == null || kucakta) return;
            Dur();
            animator.CrossFadeInFixedTime(Durum("Dusun"), 0.25f, 0, 0.5f);
        }

        /// Bir hareketi oynatır (Mixamo durum adı: Heyecan, Alkis, Sevinc, Somurt, EtrafaBak, Dusun, Egil...).
        public void Hareket(string ad, float gecis = 0.2f)
        {
            if (animator == null) { if (beden != null) beden.Zipla(0.3f); return; }
            if (DonuyorKlip) { KollariUzat(false, 0.15f); donSonra = Durum(ad); donSonraGecis = gecis; return; } // dönüş bitince oynar
            Dur(); KollariUzat(false, 0.15f);
            animator.speed = 1f;
            animator.CrossFadeInFixedTime(Durum(ad), gecis, 0);
        }

        /// Görünür eylem (Bölüm 2, 2026-12-14): planın son adımını bedeniyle yapar; süresini (sn) döndürür. Bitince boşta durur.
        ///  Dans: müziğe sevinçle zıplar, alkışlar, döner (3 vuruş). Sev: hayvanın yanına çömelip okşar (eğilir, bir an kalır).
        ///  Ara: eğilip altına bakar. Öbürleri: o hareketi bir kez oynar.
        public float Eylem(string ad, Vector3 bak)
        {
            if (string.IsNullOrEmpty(ad)) return 0f;
            BakDon(bak, adimli: false); // eylemlerin kendi zamanlaması var (dans, sevme, arama): hızlı dönüş
            BalonGizle();
            var c = transform.position + Vector3.up;
            switch (ad)
            {
                case "Dans":
                    {
                        Hareket("Heyecan", 0.15f);
                        int no = eylemNo; // kendi Hareket çağrıları sayacı artırır: ardından yeniden yazılır
                        Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.8f, 1f, 12f);
                        Tween.Delay(this, 0.9f, k => { if (k.eylemNo != no) return; k.Hareket("Alkis", 0.15f); k.eylemNo = no; k.Zipla(0.3f); });
                        Tween.Delay(this, 1.8f, k => { if (k.eylemNo != no) return; k.Hareket("Sevinc", 0.15f); k.eylemNo = no; Tween.Rotation(k.transform, k.transform.rotation * Quaternion.Euler(0f, 180f, 0f), 0.5f, Ease.InOutSine); });
                        Tween.Delay(this, 2.5f, k => { if (k.eylemNo != no) return; Tween.Rotation(k.transform, k.transform.rotation * Quaternion.Euler(0f, 180f, 0f), 0.5f, Ease.InOutSine); });
                        return 3.1f;
                    }
                case "Sev":
                case "Ara":
                    {
                        if (animator == null) { if (beden != null) beden.Zipla(0.2f); return 1.2f; }
                        // Egil: kalça en alçakta 0,25 (klip 9,57 sn); oraya iner, bir an kalır (okşar / altına bakar), sonra hızla kalkar
                        Dur(); KollariUzat(false, 0.1f);
                        int no = eylemNo;
                        const float boy = 9.57f, bas = 0.08f, dip = 0.25f, hizK = 1.7f;
                        animator.speed = hizK;
                        animator.CrossFadeInFixedTime(Durum("Egil"), 0.15f, 0, bas * boy);
                        float in_ = (dip - bas) * boy / hizK, kal = ad == "Sev" ? 1.6f : 1.1f;
                        Tween.Delay(this, in_, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 0.04f; if (ad == "Sev") Ses.Cal3B(Ses.Tur.Kedi, k.transform.position + Vector3.up * 0.3f, 0.45f, 0.8f, 8f); else Ses.Cal3B(Ses.Tur.Tepki, k.transform.position + Vector3.up * 0.5f, 0.5f, 1.2f, 9f); });
                        Tween.Delay(this, in_ + kal, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 2.2f; });
                        Tween.Delay(this, in_ + kal + 1.3f, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 1f; k.Oynat("Bosta", 0.3f); });
                        return in_ + kal + 1.4f;
                    }
                case "Uzan":
                    Uzan(bak);
                    Ses.Cal3B(Ses.Tur.Tepki, c, 0.5f, 1.2f, 9f);
                    return 1.3f;
                default:
                    Hareket(ad, 0.15f);
                    return 1.6f;
            }
        }

        /// Planı bozuldu (oyuncu engelledi): "?" balonu ve tepki. uzgun: hedefi elinden alındı (somurtur, bazen kısacık ağlar);
        /// verildi: eline bir şey geçti (heyecanlanır); yoksa başını iki yana sallar ("ıh-ıh"). Sonraki plan bu tepkiyi keser.
        public void Bozuldu(bool uzgun, bool verildi)
        {
            Dur(); KollariUzat(false, 0.2f);
            BalonIcerik(simge: false, unlemVar: false, soruVar: true, sayacVar: false);
            if (!balon.gameObject.activeSelf) BalonAc(); else Tween.PunchScale(balon, balonOlcek * 0.25f, 0.4f, 8, useUnscaledTime: true);
            var sk = SesKonumu;
            if (animator == null) { beden.Zipla(0.3f); Ses.Cal3B(Ses.Tur.Sasir, sk, 0.8f, 1f, 10f); return; }
            if (verildi) { Oynat("Heyecan", 0.15f); Ses.Cal3B(Ses.Tur.Kikir, sk, 0.8f, 1f, 12f); return; }
            if (uzgun)
            {
                // kısa ve sevimli: ağlama nadir (üçte bir), sonraki plan 1,4 sn'de keser
                if (Random.value < 0.33f) animator.CrossFadeInFixedTime(Durum("Agla"), 0.2f, 0, 0.6f); else Oynat("Somurt", 0.2f);
                Ses.Cal3B(Ses.Tur.CocukRet, sk, 0.7f, 0.98f, 10f);
                return;
            }
            Oynat("KafaSalla", 0.15f);
            Ses.Cal3B(Ses.Tur.CocukRet, sk, 0.8f, 1f, 10f);
        }

        /// Sevdiği eşya verildi: heyecanla zıplar gibi sevinir (kıkırdar).
        public void Heyecanlan()
        {
            Dur(); KollariUzat(false, 0.15f);
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.85f, 1f, 12f);
            if (animator != null) Oynat("Heyecan", 0.15f); else beden.Zipla(0.4f);
        }

        /// Bölüm kazanıldı, çocuk mutlu: sevinç (kucağında eşya varsa sarılıp kıkırdar).
        public void Sevin()
        {
            if (kucakta || animator == null) { Kikir(); return; }
            Dur(); KollariUzat(false, 0.2f);
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.9f, 1f, 12f);
            Oynat("Sevinc", 0.2f);
        }

        /// Yaramazlık oldu (kaza): alkışlar, heyecanla sallanır ya da kıkırdar (art arda aynısı değil).
        int sonKutlama = -1;
        public void Kutla()
        {
            if (kucakta || animator == null) { Kikir(); return; }
            int i = Random.Range(0, 2); if (i >= sonKutlama && sonKutlama >= 0) i++; if (i > 2) i = 0;
            sonKutlama = i;
            if (i == 2) { Kikir(); return; }
            Dur(); KollariUzat(false, 0.2f);
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.9f, 1f, 12f);
            Oynat(i == 0 ? "Alkis" : "Heyecan", 0.15f);
        }

        /// Sevinç/kaza zıplaması.
        public void Zipla(float boy = 0.5f)
        {
            Ses.Cal3B(Ses.Tur.Zipla, transform.position, 0.55f, 0.95f, 12f); // eğlenceli "boing" (kedi ve hoplayan eşya da kullanır)
            if (animator != null) { KollariUzat(false, 0.12f); Oynat("Zipla", 0.1f); return; }
            if (beden != null) beden.Zipla(boy);
        }

        // ---------------- elinde ----------------
        /// Eline bir şey alır (görsel; fizik yok).
        public void Tut(GameObject prefab)
        {
            ElindekiniAt(hemen: true);
            if (prefab == null) return;
            var ust = el != null ? el : transform;
            elindeki = Instantiate(prefab, ust, false);
            elindeki.transform.localPosition = tutmaVar ? tutmaKonum : Vector3.zero;
            elindeki.transform.localRotation = tutmaVar ? tutmaAci : Quaternion.identity;
            // eşyanın tutamak noktası (varsa) avuca oturur: sap yumruğun ortasından geçer
            var tutamak = elindeki.transform.Find("Tutamak");
            if (tutmaVar && tutamak != null) elindeki.transform.position += ust.TransformPoint(tutmaKonum) - tutamak.position;
            TutmaPozu(true);
            // kemik ölçeği ne olursa olsun gerçek boyunda kalsın
            var s = ust.lossyScale; elindeki.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
            foreach (var c in elindeki.GetComponentsInChildren<Collider>()) c.enabled = false;
        }

        /// Dünyadaki bir eşyayı alır (2026-12-13): fiziği kapanır; küçükse eline (tutma pozu), büyükse (ayı) kollarını uzatıp göğsüne kucaklar.
        bool kucakta; Sequence alma; static int yerdenSira;
        [Tooltip("Kucaktaki eşyanın ortasının kökten yüksekliği (Box Idle el hizası)")] public float kucakBoyu = 0.52f;

        /// Dünyadaki bir eşyayı gerçekten alır (kullanıcı isteği 2026-12-13, her eşyada aynı mekanik).
        /// Gövde hareketi hazır Mixamo kliplerinden gelir; IK (CocukElleri) yalnız elleri o eşyanın kendi tutuş noktalarına oturtur:
        ///  - büyük eşya (Kucak: ayı, yastık): "AlIkiEl" (Picking Up) → kavrar → "Kucak" (Box Idle), eller eşyanın sırtını sarar;
        ///  - küçük eşya yerde: "Incele" (Lifting) → sağ elle alır, kaldırıp bakar; masada/yüksekte: "AlTekEl" (Picking Up Object).
        /// Klip, en alçak anı (kavrama) tam zamanında gelecek hızda çalar; eller o ana doğru IK ile eşyaya yapışır.
        /// Bitince 'bitti' çağrılır. Yer tutucu bedende (Animator yok) eşya doğrudan önüne kalkar.
        public void Al(SurukleEsya e, System.Action bitti = null, bool saril = true)
        {
            ElindekiniAt(hemen: true);
            DonusKes(); Dur(); KolAgirlik(0f);
            alma.Stop();
            var t = e.transform;
            if (t.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            e.Vurgu(false);
            var sinir = CocukElleri.YerelSinir(t);
            var merkez = t.TransformPoint(sinir.center);
            var yon = merkez - transform.position; yon.y = 0; yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : -transform.forward;
            bool buyuk = e.Tutus == SurukleEsya.TutusTuru.Kucak;
            kucakta = buyuk;
            elindeki = e.gameObject;
            var ik = animator != null ? eller : null;
            if (ik != null) ik.Hedefle(t, buyuk ? CocukElleri.Tur.Kucak : CocukElleri.Tur.TekEl, yon); // ağırlıklar 0: henüz etkisiz

            // 1) eşyaya dön, kollarının yetişeceği yere (eşyanın dibine) bir adım at
            BakDon(transform.position + yon, adimli: false); // hemen ardından eşyaya adım atar
            float derin = ik != null ? ik.YariBoy(yon) : 0.1f;
            var duzMerkez = new Vector3(merkez.x, transform.position.y, merkez.z);
            var durak = duzMerkez - yon * (derin + (buyuk ? 0.12f : 0.1f)); // küçük eşyada klibin eli ayağın hemen önüne iner
            durak = YolBulucu.Kirp(transform.position, durak); // eşya mobilyanın içinde/üstündeyse adım mobilyanın kenarında biter (iç içe geçme yok)
            float adim = Vector3.Distance(transform.position, durak);
            alma = Sequence.Create();
            if (adim > 0.03f)
            {
                // yavaşlayıp hizalanır: kısa, yumuşak bir adım (karışım ağacında yarı yürüyüş; süre eskisi gibi)
                // adım hızı her karede gerçek hıza eşlenir (2026-12-21, ayak kaymaz)
                alma.ChainCallback(this, c => { c.HizParam(0f); c.Oynat("Yuru", 0.1f); });
                alma.Chain(AdimTween(durak, Mathf.Clamp(adim / hiz, 0.15f, 0.8f)));
            }

            // 2) alma klibi: en alçak an (kavrama) 'uzanma' sn sonra gelir
            float yer = merkez.y - transform.position.y;
            // yerdeki küçük eşya: bir "Lifting" (kaldırıp bakar), bir "Picking Up" (eğilip alır) — süs çeşitliliği (2026-12-14)
            string klip = buyuk ? "AlIkiEl" : (yer > 0.35f ? "AlTekEl" : (yerdenSira++ % 2 == 0 ? "Incele" : "Egil"));
            bool egil = klip == "Egil";
            float boy = buyuk || egil ? 9.57f : klip == "AlTekEl" ? 3.43f : 7.2f;      // klip süreleri (Mixamo)
            float dip = buyuk || egil ? 0.25f : klip == "AlTekEl" ? 0.8f : 0.2f;        // ellerin en alçak olduğu an (normalleştirilmiş; Egil: kalça en alçakta 0,25)
            float bas = buyuk || egil ? 0.08f : klip == "AlTekEl" ? 0.45f : 0.05f;      // klibin başından atlanan bekleme
            const float uzanma = 0.85f;
            float hizK = (dip - bas) * boy / uzanma;
            if (ik != null)
            {
                alma.ChainCallback(this, c =>
                {
                    c.eller.Hedefle(t, buyuk ? CocukElleri.Tur.Kucak : CocukElleri.Tur.TekEl, yon);
                    c.animator.speed = hizK;
                    c.animator.CrossFadeInFixedTime(Durum(klip), 0.15f * hizK, 0, bas * boy);
                });
                // kliple birlikte eğilir; son yarıda eller eşyaya yapışır (küçük eşya yerdeyse biraz da çömelir: klibin eli yere tam inmez)
                float cok = buyuk ? 0f : Mathf.Clamp(0.12f - yer, 0f, 0.07f);
                alma.Chain(Tween.Custom(this, 0f, 1f, uzanma, (c, x) =>
                {
                    float w = Mathf.InverseLerp(0.45f, 1f, x);
                    c.eller.agirlik = w * w * (3f - 2f * w); c.eller.bakis = Mathf.Min(1f, x * 1.5f) * 0.8f; c.eller.cokme = cok * Mathf.SmoothStep(0, 1, x);
                }));
            }
            else alma.ChainDelay(0.3f);

            // 3) kavra: fizik kapanır; büyük eşya göğse, küçük eşya sağ ele bağlanır (klibin eli artık eşyayı taşır)
            alma.ChainCallback(this, c =>
            {
                foreach (var col in e.GetComponentsInChildren<Collider>()) col.enabled = false;
                Ses.Cal3B(Ses.Tur.Sur, t.position, 0.7f);
                Transform ust = null;
                // büyük eşya çocuğun köküne bağlanır (eğik göğüs kemiğine bağlansa doğrulurken savrulur);
                // küçük eşya sağ elin tutma soketine (avuç) bağlanır ve hızla avuca oturur
                if (!buyuk) ust = c.el != null ? c.el : (c.animator != null ? c.animator.GetBoneTransform(HumanBodyBones.RightHand) : null);
                if (ust == null) ust = c.transform;
                var olcek = t.lossyScale; t.SetParent(ust, true);
                var us = ust.lossyScale; t.localScale = new Vector3(olcek.x / us.x, olcek.y / us.y, olcek.z / us.z);
                if (!buyuk && ust == c.el)
                {
                    var hedefP = c.tutmaVar ? c.tutmaKonum : Vector3.zero;
                    var hedefR = c.tutmaVar ? c.tutmaAci : Quaternion.identity;
                    // ışık tutan eşya (fener): huzmesi çocuğun baktığı yöne döner (telefon testi 2026-12-16: fener ters tutuluyordu)
                    if (HuzmeYonu(e, out var huzme))
                    {
                        var istenen = Quaternion.Inverse(ust.rotation) * (c.transform.forward - Vector3.up * 0.25f).normalized;
                        hedefR = Quaternion.FromToRotation(hedefR * huzme, istenen) * hedefR;
                    }
                    var tutamak = t.Find("Tutamak");
                    if (tutamak != null) hedefP -= hedefR * Vector3.Scale(tutamak.localPosition, t.localScale); // sap avucun ortasından geçer
                    Tween.LocalPosition(t, hedefP, 0.2f, Ease.OutQuad);
                    Tween.LocalRotation(t, hedefR, 0.2f, Ease.OutQuad);
                }
                else Tween.PunchScale(t, t.localScale * 0.08f, 0.25f, 6);
                if (c.animator != null) c.animator.speed = buyuk ? 1.4f : egil ? 2f : 1.1f; // Egil'in doğrulması uzun: hızlı kalkar
            });

            // 4) kalk: büyük eşya kucağa (Box Idle), eller sırtını sarar; küçük eşyayı klibin eli kaldırır, IK bırakılır
            alma.ChainCallback(this, c =>
            {
                if (buyuk)
                {
                    // ayakta kucak hizası (Box Idle'da eller kökten ~0,6 m yukarıda): eşyanın ortası ellerin biraz altında, göğsün önünde.
                    // Eşya dik durur, yüzü çocuğa dönük değil dışarı (sarılınca yüzü görünür).
                    // derinlik dik duruşa göre (eşya yerde yatıyor olabilir): yerel z yarısı
                    float derinlik = sinir.size.z * t.lossyScale.z * 0.5f;
                    float yukseklik = sinir.size.y * t.lossyScale.y;
                    var hedefR = Quaternion.LookRotation(-yon, Vector3.up);
                    var hedefMerkez = c.transform.position + Vector3.up * (c.kucakBoyu - yukseklik * 0.15f) + yon * (0.03f + derinlik);
                    var hedefP = hedefMerkez - hedefR * Vector3.Scale(sinir.center, t.lossyScale);
                    var ust = t.parent;
                    Tween.LocalPosition(t, ust.InverseTransformPoint(hedefP), 0.7f, Ease.InOutSine);
                    Tween.LocalRotation(t, Quaternion.Inverse(ust.rotation) * hedefR, 0.7f, Ease.InOutSine);
                    if (c.animator != null) c.animator.CrossFadeInFixedTime(Durum("Kucak"), 0.6f, 0);
                    if (c.eller != null) Tween.Custom(c, 0f, 1f, 0.7f, (k, x) => { k.eller.tasima = x; k.eller.bakis = 0.8f * (1f - x); }, Ease.InOutSine);
                }
                else if (c.eller != null)
                    Tween.Custom(c, 1f, 0f, 0.4f, (k, x) => { k.eller.agirlik = x; k.eller.cokme *= x; k.eller.bakis = 0.8f * x; }, Ease.InOutSine);
            });
            alma.ChainDelay(buyuk ? 0.8f : 1.3f); // küçük eşyada klip eşyayı yüzüne kaldırıp bakar

            // 5) sarılma: büyük eşyayı iki kez sağa sola sallar (sevinç); küçük eşya tutma pozuna geçer
            alma.ChainCallback(this, c =>
            {
                if (c.animator != null) c.animator.speed = 1f;
                if (buyuk) { if (saril) Tween.LocalRotation(t, t.localRotation * Quaternion.Euler(0, 0, 8f), 0.3f, Ease.InOutSine, 4, CycleMode.Yoyo); }
                else
                {
                    c.eller?.Birak();
                    c.Oynat("Bosta", 0.3f); c.TutmaPozu(true);
                }
                bitti?.Invoke();
            });
        }

        /// Elindeki dünya eşyasını bırakmadan çözer (taşıdığı tabureyi yere koymadan önce, 2026-12-14): IK ve tutma pozu kapanır,
        /// eşyanın kendisine dokunulmaz (SurukleEsya.YereKoy yerine taşır).
        public void ElindekiniSal()
        {
            alma.Stop();
            if (animator != null) animator.speed = 1f;
            if (eller != null) eller.Birak();
            kucakta = false; TutmaPozu(false);
            elindeki = null;
            Oynat("Bosta", 0.25f);
        }

        /// Önüne koyduğu taburenin/kutunun üstüne tırmanır (2026-12-14, Kaza.tasi): "Basamak" hareketiyle (Mixamo step up) çömelip
        /// adım atar, kavis çizerek üstüne çıkar, 'bak' noktasına döner ve orada durur. Hareket dizisi döner (bitince kaza oynar).
        /// Klibin kökü serbest (yeri tween sürer); çömelme 0,28–0,375, havada 0,375–0,675 (normalleştirilmiş, klip 2,87 sn).
        public Sequence Tirman(Vector3 ust, Vector3 bak)
        {
            DonusKes(); Dur(); KollariUzat(false, 0.1f);
            tirmaniyor = true; // ayak kilidi tırmanışta kapalı (kök yukarı kavis çizer, ayaklar klipten)
            var bas = transform.position;
            var don = Yuzu(bak);
            const float klip = 2.87f, hizB = 1.3f;
            float cokme = 0.12f, havada = 0.45f;
            if (animator != null)
            {
                animator.speed = animHiz = hizB;
                animator.CrossFadeInFixedTime(Durum("Basamak"), 0.12f, 0, 0.28f * klip);
                cokme = (0.375f - 0.28f) * klip / hizB; havada = (0.675f - 0.375f) * klip / hizB;
            }
            else Oynat("Zipla", 0.1f);
            Ses.Cal3B(Zemin.AdimSesi(transform.position), transform.position, 0.55f, 0.95f, AdimErisim);
            hareket = Sequence.Create()
                .ChainDelay(cokme) // çömelip güç alır
                .Chain(Tween.Custom(this, 0f, 1f, havada, (c, t) =>
                {
                    float e = t * t * (3f - 2f * t);
                    var p = Vector3.Lerp(bas, ust, e); p.y += Mathf.Sin(t * Mathf.PI) * 0.18f;
                    c.transform.position = p;
                    c.transform.rotation = Quaternion.Slerp(c.transform.rotation, don, 0.25f);
                }))
                .ChainCallback(this, c => { Ses.Cal3B(Ses.Tur.AdimAhsap, c.transform.position, 0.65f, 0.85f, AdimErisim); c.animHiz = 1f; if (c.animator != null) c.animator.speed = c.hizOlcek; c.tirmaniyor = false; c.Oynat("Bosta", 0.3f); });
            return hareket;
        }

        /// Elindekini bırakır: yere düşer (hemen: siler).
        GameObject basindaki;
        Transform basTepe;

        /// Başın tepesi (saçın içinde, şapka tabanının oturacağı yer). Baş kemiği boyun hizasında, saç tepesi ~25 cm yukarıda:
        /// başa konan/giyilen her şey buradan konumlanır (2026-12-21; eskiden kemik + 10–16 cm, kafanın içine gömülüyordu).
        public Vector3 BasTepesi
        {
            get
            {
                if (bas == null) return transform.position + Vector3.up * 1.05f * transform.lossyScale.y;
                if (basTepe == null) basTepe = TepeBul(bas);
                return basTepe != null
                    ? basTepe.position + (basTepe.position - bas.position).normalized * 0.01f * transform.lossyScale.y
                    : bas.position + Vector3.up * 0.21f * transform.lossyScale.y;
            }
        }

        static Transform TepeBul(Transform kok)
        {
            for (int i = 0; i < kok.childCount; i++)
            {
                var c = kok.GetChild(i);
                if (c.name == "HeadEnd_M") return c;
                var d = TepeBul(c); if (d != null) return d;
            }
            return null;
        }

        /// Elindeki eşyayı (şapka) başına giyer (2026-12-16, Seviye 17: şapka elde kalınca "almadı" sanılıyordu): eller serbest kalır,
        /// eşya başın üstüne kayıp oturur, başla birlikte hareket eder; yeni seviyede silinir.
        public void BasinaGiy(GameObject g, float olcek = 0.8f)
        {
            if (g == null || bas == null) return;
            if (elindeki == g)
            {
                alma.Stop();
                if (eller != null) eller.Birak();
                kucakta = false; TutmaPozu(false); elindeki = null;
            }
            if (basindaki != null && basindaki != g) Destroy(basindaki);
            basindaki = g;
            if (g.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
            var t = g.transform;
            Tween.StopAll(t);
            t.SetParent(bas, true);
            // Baş kemiği boyun hizasında (saç tepesi ~25 cm yukarıda): şapka tabanı başın tepe kemiğinin (HeadEnd_M) 1 cm
            // üstüne oturur; eskiden kemiğin 10 cm üstüne konup kafanın içine gömülüyordu (2026-12-21).
            var hedefYer = bas.InverseTransformPoint(BasTepesi);
            var hedefAci = Quaternion.Inverse(bas.rotation) * Quaternion.LookRotation(transform.forward, Vector3.up);
            var hedefOlcek = t.localScale * olcek;
            Tween.LocalPosition(t, hedefYer + Vector3.up * 0.25f, 0.2f, Ease.OutQuad)
                .Chain(Tween.LocalPosition(t, hedefYer, 0.22f, Ease.InQuad));
            Tween.LocalRotation(t, hedefAci, 0.35f, Ease.OutQuad);
            Tween.Scale(t, hedefOlcek, 0.42f, Ease.OutBack);
            Tween.Delay(this, 0.42f, c => { Ses.Cal3B(Ses.Tur.Tik, c.SesKonumu, 0.6f, 1.2f, 8f); Parcacik.Sac(c.SesKonumu + Vector3.up * 0.15f, new Color(0.62f, 0.45f, 0.86f), 6, 0.2f); });
        }

        public void ElindekiniAt(bool hemen = false)
        {
            if (elindeki == null) return;
            alma.Stop();
            if (animator != null) animator.speed = 1f;
            if (eller != null) eller.Birak();
            kucakta = false;
            TutmaPozu(false);
            var g = elindeki; elindeki = null;
            if (hemen) { g.SetActive(false); Destroy(g); return; } // yeni seviye / yeni eşya: elindeki silinir
            // dünya eşyası (aldığı kalem, baget...): silinmez, önüne yere konur (2026-12-14)
            if (g.TryGetComponent<SurukleEsya>(out var se))
            {
                var yer = transform.position + transform.forward * 0.3f + transform.right * 0.12f; yer.y = 0f;
                se.YereKoy(yer, 0.3f);
                return;
            }
            g.transform.SetParent(transform.parent, true);
            var olcek = g.transform.lossyScale; g.transform.localScale = olcek;
            foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = true;
            if (!g.TryGetComponent<Rigidbody>(out var rb)) rb = g.AddComponent<Rigidbody>();
            rb.isKinematic = false; rb.mass = 0.05f;
            rb.linearVelocity = -transform.forward * 0.6f + Vector3.up * 0.8f; rb.angularVelocity = Random.onUnitSphere * 5f;
            Tween.Delay(g, 2.5f, o => { if (o != null) Destroy(o); });
        }

        // ---------------- balon ----------------
        void BalonIcerik(bool simge, bool unlemVar, bool soruVar, bool sayacVar)
        {
            if (balonSimge != null) balonSimge.gameObject.SetActive(simge);
            if (unlem != null) unlem.gameObject.SetActive(unlemVar);
            if (soru != null) soru.gameObject.SetActive(soruVar);
            if (sayac != null) sayac.gameObject.SetActive(sayacVar);
        }

        public void Niyet(Sprite simge, Color renk)
        {
            if (balonSimge != null)
            {
                balonSimge.sprite = simge; balonSimge.color = renk;
                if (simge != null) balonSimge.transform.localScale = Vector3.one * (simgeBoyu / Mathf.Max(0.01f, simge.bounds.size.y) / balonOlcek.y);
            }
            BalonIcerik(simge: simge != null, unlemVar: true, soruVar: false, sayacVar: false);
            BalonAc();
        }

        /// Yanıltıcı balon (sistem 14, 2026-12-14): sandığı şey asıl şeye döner. Balon yeniden açılır, titrer, şaşkın bir ses.
        public void SimgeDegis(Sprite simge, Color renk)
        {
            Niyet(simge, renk);
            Tween.Delay(this, 0.4f, k =>
            {
                Tween.ShakeLocalRotation(k.balon, new Vector3(0f, 0f, 16f), 0.55f, 10);
                Ses.Cal3B(Ses.Tur.Sasir, k.SesKonumu, 0.6f, 1f, 9f); // sandığı şey başkası çıktı: şaşırır
            });
        }

        /// Mobil test 2026-12-21 (kullanıcı kararı): çocuğun başının üstünde hiç balon olmaz. Balon nesnesi sahnede durur (eski
        /// referanslar kırılmasın) ama açılmaz: niyet üstteki görev kartında, ağır çekim geri sayımı ekrandaki sayaç rozetinde
        /// (KadrajDisiSayac), "?"/"!" tepkileri çocuğun animasyonu ve sesiyle verilir.
        public static readonly bool BalonAcilir = false;

        void BalonAc()
        {
            if (!BalonAcilir) { balon.gameObject.SetActive(false); return; }
            Tween.StopAll(balon);
            balon.gameObject.SetActive(true); balon.localScale = Vector3.zero;
            Tween.Scale(balon, balonOlcek, 0.4f, Ease.OutBack, useUnscaledTime: true);
        }

        public void BalonGizle(bool hemen = false)
        {
            Tween.StopAll(balon);
            if (hemen || !balon.gameObject.activeSelf) { balon.gameObject.SetActive(false); return; }
            Tween.Scale(balon, Vector3.zero, 0.22f, Ease.InBack, useUnscaledTime: true).OnComplete(() => balon.gameObject.SetActive(false));
        }

        /// İpucu: balon dikkat çeksin diye zıplar.
        public void BalonSalla() { if (balon.gameObject.activeSelf) Tween.PunchScale(balon, balonOlcek * 0.3f, 0.5f, 8, useUnscaledTime: true); }

        /// Ağır çekim geri sayımı: balonda büyük rakam (0: gizle, simgeye dön).
        public void GeriSayim(int n)
        {
            if (sayac == null) return;
            if (n <= 0) { BalonIcerik(simge: balonSimge != null && balonSimge.sprite != null, unlemVar: true, soruVar: false, sayacVar: false); return; }
            if (!balon.gameObject.activeSelf) BalonAc();
            BalonIcerik(simge: false, unlemVar: false, soruVar: false, sayacVar: true);
            sayac.text = n.ToString();
            sayac.color = n <= 1 ? new Color(0.88f, 0.27f, 0.20f) : new Color(0.42f, 0.29f, 0.23f);
            Tween.StopAll(sayac.transform); sayac.transform.localScale = Vector3.one;
            Tween.PunchScale(sayac.transform, Vector3.one * 0.45f, 0.35f, 4, useUnscaledTime: true);
            Tween.PunchScale(balon, balonOlcek * 0.12f, 0.3f, 6, useUnscaledTime: true);
        }

        // ---------------- hareket ----------------
        Quaternion Yuzu(Vector3 nokta)
        {
            var d = nokta - transform.position; d.y = 0;
            return d.sqrMagnitude < 0.0001f ? transform.rotation : Quaternion.LookRotation(-d);
        }

        // ---------------- yerinde dönüş (2026-12-16) ----------------
        // 35°'den büyük dönüşte çocuk ayaklarıyla döner: Mixamo dönüş klibi (90° / 180°, sola dönüşler ayna) oynar, gövdeyi kod
        // klibin süresince döndürür (klibin kendi dönüşü poza gömülü değil, atılır: çift dönme yok). Küçük dönüş: hızlı tween + başın öncülüğü.
        const float DonEsik = 35f;
        static readonly int H_DonSol = Animator.StringToHash("DonSol"), H_DonSag = Animator.StringToHash("DonSag"),
            H_Don180 = Animator.StringToHash("Don180"), H_Don180Sol = Animator.StringToHash("Don180Sol");
        int donHash, donSonra, donOnce; float donSonraGecis, donHiz = 1f, donY0, donA;
        float don90Sure = -1f, don90Aci = 122f, don180Sure = 1.63f, don180Aci = 175f;

        /// Dönüş klibi oynuyor ve gövdeyi kod döndürüyor.
        bool DonuyorKlip => donHash != 0 && donus.isAlive;

        /// Klip süreleri ve klibin kendi dönüş açısı (ilk kullanımda bir kez; kök açısal hızından).
        void DonKlipleri()
        {
            if (don90Sure > 0f || animator == null || animator.runtimeAnimatorController == null) return;
            don90Sure = 0.93f;
            foreach (var k in animator.runtimeAnimatorController.animationClips)
            {
                if (k.name == "DonSag") { don90Sure = k.length; don90Aci = Mathf.Max(60f, Mathf.Abs(k.averageAngularSpeed) * k.length * Mathf.Rad2Deg); }
                else if (k.name == "Don180") { don180Sure = k.length; don180Aci = Mathf.Max(120f, Mathf.Abs(k.averageAngularSpeed) * k.length * Mathf.Rad2Deg); }
            }
        }

        bool KlipleDonebilir => animator != null && animator.isActiveAndEnabled && !kucakta && !hareket.isAlive && !alma.isAlive
            && animator.HasState(0, H_DonSag);

        /// Hedefe döner; döndüğü süreyi verir (hızlı dönüşte 0). adimli: false ise hep hızlı tween (eylemin kendi zamanlaması varsa).
        public float BakDon(Vector3 nokta, bool adimli = true)
        {
            DonusKes();
            var hedefR = Yuzu(nokta);
            float a = Vector3.SignedAngle(transform.forward, hedefR * Vector3.forward, Vector3.up), m = Mathf.Abs(a);
            if (!adimli || m < DonEsik || !KlipleDonebilir)
            {
                donus = Tween.Rotation(transform, hedefR, 0.3f, Ease.OutQuad);
                if (m > 8f && animator != null) { basOnculuk = 0.32f; basOnculukAci = Mathf.Sign(a) * Mathf.Min(m, 35f) * 0.6f; }
                return 0f;
            }
            float sure = DonKlibiBaslat(a, 1f, 0.12f);
            var st = animator.GetCurrentAnimatorStateInfo(0); donOnce = st.shortNameHash;
            DonBak(nokta);
            donus = Tween.Custom(this, 0f, 1f, sure, (c, t) => c.DonAdim(t), Ease.InOutSine).OnComplete(this, c => c.DonBitti());
            return sure;
        }

        /// Dönüş klibini seçip başlatır (sağ/sol işaretten, 90/180 büyüklükten), açıya göre hızlandırır; dönüş süresini verir.
        /// hizli: yürüyüş başındaki dönüşte daha çevik (>1).
        float DonKlibiBaslat(float a, float hizli, float gecis)
        {
            DonKlipleri();
            float m = Mathf.Abs(a);
            bool yarim = m > 145f;
            float klipSure = yarim ? don180Sure : don90Sure, klipAci = yarim ? don180Aci : don90Aci;
            float sure = Mathf.Max(0.38f, klipSure * Mathf.Clamp(m / klipAci, 0.55f, 1.1f) / (1.15f * hizli));
            donHash = yarim ? (a > 0f ? H_Don180 : H_Don180Sol) : (a > 0f ? H_DonSag : H_DonSol);
            donSonra = 0; donY0 = transform.eulerAngles.y; donA = a;
            donHiz = klipSure / sure;
            animator.speed = donHiz * hizOlcek;
            animator.CrossFadeInFixedTime(donHash, gecis, 0, 0f);
            return sure;
        }

        void DonAdim(float t) => transform.rotation = Quaternion.Euler(0f, donY0 + donA * t, 0f);

        /// Dönüş bitti: ertelenen hareket (yoksa önceki duruş ya da boşta) yumuşakça başlar. Bu arada başka biri durumu değiştirdiyse dokunmaz.
        void DonBitti()
        {
            int h = donHash; donHash = 0; donBakis = false;
            if (animator == null || h == 0) return;
            var su = animator.GetCurrentAnimatorStateInfo(0);
            bool hala = su.shortNameHash == h || (animator.IsInTransition(0) && animator.GetNextAnimatorStateInfo(0).shortNameHash == h);
            if (!hala) return;
            animator.speed = animHiz * hizOlcek;
            int sonra = donSonra != 0 ? donSonra : donOnce == H_Uzan || donOnce == Durum("Dusun") ? donOnce : H_Bosta;
            animator.CrossFadeInFixedTime(sonra, donSonra != 0 ? Mathf.Max(0.15f, donSonraGecis) : 0.25f, 0);
            donSonra = 0;
        }

        /// Süren dönüşü keser (ışınlama, tırmanma, eşya alma, yürüyüş kendi dönüşünü kurar).
        void DonusKes() { donus.Stop(); donHash = 0; donSonra = 0; donBakis = false; }

        // baş dönüşe önden gider (küçük dönüş): LateUpdate'te animatörün üstüne eklenir, yalnız o kısa anda iş yapar
        float basOnculuk, basOnculukAci;

        /// Hedefe yürür; süre 0 ise normal hızla (kosarak: koşu hızıyla). Bitince geriye dönen dizi tamamlanır.
        /// sinsi: planına sokulurken (bölüm yöneticisi) yürüyüş yerine "Sinsi" (sneak walk); koşu değişmez.
        public Sequence Yuru(Vector3 hedef, float sure = 0f, bool kosarak = false, float hizCarpani = 1f, bool sinsi = false)
        {
            DonusKes(); Dur();
            bool klipOlur = KlipleDonebilir; // (dizi kurulmadan: kurulunca 'yürüyor' sayılır)
            var bas = transform.position;
            float uzunluk = YolBulucu.Bul(bas, hedef, noktalar, gecit: true);
            bool sureVerildi = sure > 0f;
            // koşu (mobil test 2, 2026-12-21): süre tepe hızdan (kosuTepe) kurulur, ortalamadan değil (kalkış/frende tepe aşmasın)
            if (sure <= 0f) sure = Mathf.Max(0.2f, kosarak ? TepeSure(uzunluk, profil.kosuTepe * hizCarpani) : uzunluk / (hiz * hizCarpani));
            hareket = Sequence.Create();
            if (uzunluk < 0.02f) { hareket.Chain(Tween.Delay(0.05f)); return hareket; }
            // koşu/yürüyüş seçimi; süre verilmişse ortalama hız eşiği (mobil test 3, 2026-12-22: tepe 1,5'e indi, eşik 1,25)
            bool kos = sureVerildi ? uzunluk / sure > Mathf.Min(kosmaHizi, profil.kosmaEsigi) : (kosarak ? kosu : hiz) * hizCarpani > kosmaHizi;
            sinsi &= !kos;
            // ilk yön arkadaysa (2026-12-16; revize 3: yalnız pivot eşiğinin üstünde): önce yerinde adımlı dönüş, sonra yürüyüşe yumuşak
            // geçiş. Daha küçük sapmada yerinde dönmez: yola yay çizerek çıkar (YolKur). Süre verilmişse (planın zamanlaması) dönüş o
            // sürenin içinden düşülür: toplam süre ve kaza anı değişmez; sığmazsa yay.
            float donSure = 0f;
            if (!kos && klipOlur)
            {
                var ilk = Vector3.zero;
                foreach (var n in noktalar) { var d0 = n - bas; d0.y = 0f; if (d0.sqrMagnitude >= 0.0001f) { ilk = d0; break; } }
                float a = ilk == Vector3.zero ? 0f : Vector3.SignedAngle(transform.forward, -ilk, Vector3.up);
                if (Mathf.Abs(a) >= Mathf.Max(DonEsik, profil.pivotEsigi))
                {
                    float tahmin = Mathf.Clamp(Mathf.Abs(a) / 90f * 0.45f, 0.38f, 0.75f);
                    if (!sureVerildi || sure - tahmin >= sure * 0.6f)
                    {
                        donSure = DonKlibiBaslat(a, 1.8f, 0.12f);
                        donHash = 0; // yürüyüş dizisinin parçası: Oynat ertelemesi yok, dönüş adımlarını dizi sürer
                        DonBak(transform.position + ilk);
                        hareket.Chain(Tween.Custom(this, 0f, 1f, donSure, (c, t) => c.DonAdim(t), Ease.InOutSine));
                    }
                }
            }
            float yurume = sureVerildi ? Mathf.Max(0.2f, sure - donSure) : sure;
            yuruKos = kos; yuruSinsi = sinsi; yuruSinsiHiz = Mathf.Clamp(uzunluk / yurume / hiz, 0.5f, 1.4f); yuruCarpan = hizCarpani;
            // köşeleri yay yapılmış yol + yumuşak kalkış/fren; gövde yönü, adım hızı ve eğilme her karede (YolAdim). Pivotta yay yok:
            // yüz zaten yolda olacak (dönüş açısı kadar çevrilmiş bakış verilir)
            var yuzYon = donSure > 0f ? -(Quaternion.Euler(0f, donA, 0f) * transform.forward) : -transform.forward;
            yolBoy = YolKur(bas, noktalar, yuzYon, kos ? profil.kosuYayYaricapi : profil.yayYaricapi);
            // virajda yavaşlama (2026-12-22): profil ağırlıklı uzunlukta kurulur; en yüksek gerçek hız (düzlükte) 'hizEnCok'u aşmaz:
            // gerekirse yürüyüş süresi uzar (süresi verilmiş yolda da: plan biraz gecikir, çocuk hiçbir zaman 1,5 m/sn'yi geçmez)
            float eBoy = VirajAgirlik(yolBoy / Mathf.Max(0.2f, yurume));
            float enAz = TepeSure(eBoy, profil.hizEnCok);
            if (yurume < enAz) { yurume = enAz; eBoy = VirajAgirlik(yolBoy / yurume); yurume = Mathf.Max(yurume, TepeSure(eBoy, profil.hizEnCok)); }
            ProfilKur(yurume, eBoy);
            hareket.ChainCallback(this, c => c.YolBasla());
            hareket.Chain(Tween.Custom(this, 0f, yurume, yurume, (c, t) => c.YolAdim(t), Ease.Linear));
            if (donSure > 0f) hareket.InsertCallback(donSure, this, c => c.YuruBasla(0.18f));
            else YuruBasla(0.18f);
            // ayak sesleri (2026-12-16): gerçek modelde ayağın yere bastığı anda (LateUpdate, AyakIzle), yer tutucu bedende sabit arayla;
            // zemine göre (halı/parke/fayans/çim), çocuğun ayağından (3B). Telefonda duyulsun: yürüyüş 0,65, koşu 0,8, sinsi 0,3 (parmak ucu)
            sonAdim = 0f; adimArasi = kos ? 0.3f : sinsi ? 0.78f / Mathf.Clamp(uzunluk / yurume / hiz, 0.5f, 1.4f) : 0.42f / Mathf.Clamp(hizCarpani, 0.6f, 1.3f);
            adimSes = kos ? 0.8f : sinsi ? 0.3f : Mathf.Lerp(0.5f, 0.65f, Mathf.Clamp01(hizCarpani));
            float toplam = yurume + donSure;
            hareket.Insert(0f, Tween.Custom(this, 0f, toplam, toplam, (c, v) => c.AdimSay(v)));
            hareket.ChainCallback(this, c => { c.YolBitti(); c.animHiz = 1f; if (c.animator != null) c.animator.speed = 1f; c.Oynat("Bosta", 0.25f); });
            return hareket;
        }

        bool yuruKos, yuruSinsi; float yuruSinsiHiz = 1f, yuruCarpan = 1f;

        /// Yürüyüş/koşu klibine geçer ve adımı gerçek hıza eşitler (yürüyüş başında ya da yerinde dönüşün ardından).
        void YuruBasla(float gecis)
        {
            HizAnimasyonu(0f); // durarak başlar: karışım ağacı boşta pozundan yürüyüşe/koşuya hızla birlikte geçer (YolAdim)
            Oynat(yuruKos ? "Kos" : yuruSinsi ? "Sinsi" : "Yuru", gecis);
        }

        /// Hedefe varış süresi tahmini (mobil test 3, S14): yol uzunluğu (NavMesh, köşelerle) ve tepe hız tavanıyla, Yuru'nun süreyi
        /// kurduğu gibi. Kaza anına bağlı efektler (çizim, örtü, sulama) eskiden kuş uçuşu / 2,4 ile tahmin ediyordu: çocuk dolanarak
        /// ve tavan hızla daha geç vardığı için efekt erken başlıyordu. Yürüyüşün kendi yol listesine dokunmaz.
        public float VarisTahmini(Vector3 hedef, bool kosarak = true)
        {
            float L = YolBulucu.Bul(transform.position, hedef, tahminYol, gecit: true);
            float v = Mathf.Min(kosarak ? profil.kosuTepe : hiz, profil.hizEnCok);
            return Mathf.Max(0.2f, TepeSure(L, v)); // viraj yavaşlaması yok sayılır (yürüyüşün yol durumuna dokunmamak için): en fazla birkaç onda bir erken
        }
        readonly System.Collections.Generic.List<Vector3> tahminYol = new();

        /// Kalan yol (metre, düz çizgi değil köşelerle).
        public float KalanYol(Vector3 hedef) => YolBulucu.Bul(transform.position, hedef, noktalar, gecit: true);

        float sonAdim, adimArasi = 0.42f, adimSes = 0.65f;
        /// Yer tutucu beden (ayak kemiği yok): sabit aralıklı adım.
        void AdimSay(float v)
        {
            if (ayakVar || v - sonAdim < adimArasi) return;
            sonAdim = v;
            AdimCal(transform.position, adimSes);
        }

        // ---------------- ayak sesi: ayağın yere basışı (2026-12-16) ----------------
        // Yürürken / dönerken her karede iki ayak kemiğinin yüksekliğine bakılır (kökten, önbellekli kemik, çöp yok): inen ayak en alt
        // noktasına varıp durunca ve yere yakınsa o ayağın adım sesi çalar. Böylece adım klibin ayak temasına oturur (koşu, sinsi,
        // ağır çekim, hızlanan dönüş). Dönüş kliplerinde de yerinde 2-3 yumuşak adım. Durunca iş yapmaz.
        /// Ayak sesinin duyulduğu en uzak mesafe (m): oda ölçeği, tavandaki kameradan rahat duyulur.
        const float AdimErisim = 13f;
        /// Geliştirici: her adımı konsola yazar (zemin, klip); Play testinde MCP ile açılır.
        public static bool AdimGunlugu;
        Transform ayakSol, ayakSag; bool ayakVar, ayakIzliyor;
        float solY, sagY, solTepe, sagTepe, solT, sagT, sonAdimT, ayakTaban = 1f; bool solIniyor, sagIniyor;
        int donAdim, sonDurum;

        void AyakIzle()
        {
            bool yuruyor = hareket.isAlive;
            bool don = false;
            int h = 0;
            if (animator != null && animator.isActiveAndEnabled)
            {
                h = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
                don = h == H_DonSag || h == H_DonSol || h == H_Don180 || h == H_Don180Sol;
            }
            if ((!yuruyor && !DonuyorKlip) || kucakta || Time.deltaTime <= 0f)
            {
                ayakIzliyor = false; return;
            }
            float koky = transform.position.y, olcek = transform.lossyScale.y;
            float sy = (ayakSol.position.y - koky) / olcek, ry = (ayakSag.position.y - koky) / olcek;
            if (!ayakIzliyor) { ayakIzliyor = true; solY = solTepe = sy; sagY = sagTepe = ry; solIniyor = sagIniyor = false; }
            if (h != sonDurum) { sonDurum = h; if (don) donAdim = 0; }
            ayakTaban = Mathf.Min(ayakTaban, Mathf.Min(sy, ry));
            Ayak(sy, ref solY, ref solTepe, ref solIniyor, ref solT, don, ayakSol);
            Ayak(ry, ref sagY, ref sagTepe, ref sagIniyor, ref sagT, don, ayakSag);
        }

        // ölçüm (Yuru klibi, kök 1): basan ayak bileği 0,040-0,065 m, salınımda 0,08-0,11 m; aynı ayak yürüyüşte ~1 sn'de bir basar.
        // dönüş klibinde ayak yalnız 1,6-2 cm kalkar (yerinde sürüyerek adım).
        // Adım = ayak en az 2,5 cm kalkıp inmiş ve yere yakın (en alt ölçülenin 5 cm içinde); aynı ayak 0,38 sn, iki ayak 0,12 sn ara.
        void Ayak(float y, ref float onceki, ref float tepe, ref bool iniyor, ref float sonT, bool don, Transform kemik)
        {
            float dy = y - onceki; onceki = y;
            if (dy < -0.00002f) { iniyor = true; return; } // eşik çok küçük: ağır çekimde ayak çok yavaş iner
            if (dy < 0f) return;
            if (!iniyor) { if (y > tepe) tepe = y; return; } // kalkıyor
            iniyor = false; // en alt nokta
            // tepe yalnız sayılan adımda sıfırlanır: havadaki küçük duraksama (koşuda salınımın ortası) kalkışı bölmesin
            if (tepe - y < (don ? 0.01f : 0.025f) || y > ayakTaban + 0.05f || Time.time - sonT < 0.38f || Time.time - sonAdimT < 0.12f) return; // sürtünme, havada ya da çift temas
            tepe = y;
            sonT = sonAdimT = Time.time;
            if (don) { if (donAdim >= 3) return; donAdim++; }
            var p = kemik.position; p.y = transform.position.y;
            AdimCal(p, don ? 0.32f : adimSes);
        }

        /// Zemine göre adım sesi; perde çocuk ayağına göre hafif, ağır çekimde (hareket hızı düşükken) kalınlaşır.
        void AdimCal(Vector3 p, float ses)
        {
            var tur = Zemin.AdimSesi(p);
            Ses.Cal3B(tur, p, ses, 1.1f * Mathf.Lerp(0.8f, 1f, hizOlcek), AdimErisim);
            if (AdimGunlugu) Debug.Log($"[Adım] {name} zemin={Zemin.Bul(p)} klip={(Ses.SonKlip != null ? Ses.SonKlip.name : "-")} ses={ses:0.00} t={Time.time:0.00}");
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

        /// Hedefe uzanır (öne eğilip geri gelir, döngü).
        public void Uzan(Vector3 nokta)
        {
            uzanma.Stop();
            BakDon(nokta);
            if (animator != null)
            {
                Oynat("Uzan", 0.25f);
                // eli eşyaya uzanır (IK; klibin öne eğilmesiyle birlikte, yetişemezse kolu o yöne uzanık)
                if (eller != null) { eller.Uzan(nokta); uzanTw.Stop(); uzanTw = Tween.Custom(this, eller.uzanAgirlik, profil.uzanmaAgirlik, 0.55f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine); }
                return;
            }
            beden.enabled = false;
            uzanma = Tween.LocalEulerAngles(beden.transform, Vector3.zero, new Vector3(-16f, 0, 0), 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        Tween uzanTw;
        /// Uzanma IK'sı yumuşakça bırakılır (her yeni hareket).
        void UzanmaBirak()
        {
            if (eller == null || eller.uzanAgirlik <= 0.001f) return;
            uzanTw.Stop();
            uzanTw = Tween.Custom(this, eller.uzanAgirlik, 0f, 0.25f, (c, x) => c.eller.uzanAgirlik = x, Ease.OutQuad);
        }

        /// Kaza sonu anne yakalayınca (2026-12-16): balonsuz irkilme (fotoğraf karesi temiz kalsın).
        public void Yakalandi()
        {
            Dur(); KollariUzat(false, 0.2f);
            BalonGizle(true);
            // Saskin'de baş ~90° yana döner (fotoğrafta profil kalır); suçlu surat asma yüzü anneye dönük tutar
            if (animator != null) Oynat("Somurt", 0.12f); else beden.Zipla(0.3f);
            Ses.Cal3B(Ses.Tur.Sasir, SesKonumu, 0.8f, 1f, 10f);
        }

        /// Planı bozulunca: "?" balonu, şaşırma.
        public void Saskin()
        {
            Dur(); KollariUzat(false, 0.2f);
            BalonIcerik(simge: false, unlemVar: false, soruVar: true, sayacVar: false);
            if (!balon.gameObject.activeSelf) BalonAc(); else Tween.PunchScale(balon, balonOlcek * 0.25f, 0.4f, 8, useUnscaledTime: true);
            if (animator != null) Oynat("Saskin", 0.12f); else beden.Zipla(0.3f);
            Ses.Cal3B(Ses.Tur.Sasir, SesKonumu, 0.8f, 1f, 10f); // şaşırma: çocuğun kendi sesi (başından)
        }

        /// Yaramazlığa niyetlenir: hedefe bakar, kıkırdar (balon açık kalır).
        public void Niyetlen(Vector3 hedef)
        {
            Dur(); KollariUzat(false, 0f);
            BakDon(hedef);
            if (animator != null) Oynat("Kikir", 0.15f); else beden.Zipla(0.3f);
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.8f, 1f, 12f);
        }

        /// İstemediği eşya verildi (telefon testi 3, 2026-12-14): eşyaya bakar, "ıh-ıh" der, başını iki yana sallar.
        /// Yürüyorsa planını bozmaz (durmaz, dönmez); yalnız baş sallanır.
        public void Reddet(Vector3 esya, string kimlik = null)
        {
            int reddetOnce = animator != null && animator.isActiveAndEnabled ? animator.GetCurrentAnimatorStateInfo(0).shortNameHash : 0;
            float donSure = !hareket.isAlive ? BakDon(esya) : 0f;
            // eşyaya göre kendi tepkisi (2026-12-15, oda eşyaları): kitaba düşünüp vazgeçer, kaşığa/terliğe somurtur, topu iter
            string tepki = kimlik switch { "defter" => "Dusun", "kasik" => "Somurt", "babaTerlik" => "Somurt", _ => "KafaSalla" };
            // ses tek çocuk gibi kalsın (2026-12-17): eşyaya göre perde farkı yalnız ±%2 (Ses sıkıştırır), çeşit klip sayısından
            float perde = kimlik switch { "defter" => 0.98f, "kasik" => 1.02f, "babaTerlik" => 0.98f, "top" => 1.02f, _ => 1f };
            if (kimlik == "top") Itele();
            Ses.Cal3B(Ses.Tur.CocukRet, SesKonumu, 0.85f, perde, 10f);
            if (balon.gameObject.activeSelf) BalonSalla();
            // dururken (2026-12-14): bütün bedeniyle "hayır" (KafaSalla), sonra önceki duruşuna (uzanma/boşta) döner; yürürken yalnız baş sallanır
            if (!hareket.isAlive && !alma.isAlive && !kucakta && animator != null && animator.isActiveAndEnabled)
            {
                int once = reddetOnce;
                Oynat(tepki, 0.15f); // dönüyorsa dönüş bitince
                int th = Durum(tepki);
                Tween.Delay(this, donSure + 1.5f, c =>
                {
                    if (c.hareket.isAlive || c.alma.isAlive || c.animator.GetCurrentAnimatorStateInfo(0).shortNameHash != th) return;
                    c.animator.CrossFadeInFixedTime(once == H_Uzan ? H_Uzan : H_Bosta, 0.3f, 0);
                });
                return;
            }
            basSallaSure = 0.75f;
        }

        /// İsteğine uyan ama şimdi işe yaramayan eşya verildi (ilgi etiketi, 2026-12-14): merakla bakar ("?"), reddetmez.
        /// Yürüyorsa planını bozmaz; yalnız balon sallanır.
        public void Ilgilen(Vector3 esya)
        {
            BalonSalla();
            if (hareket.isAlive || alma.isAlive) return;
            BakDon(esya);
            if (animator != null && !kucakta) Oynat("Dusun", 0.2f);
            Ses.Cal3B(Ses.Tur.Tepki, transform.position + Vector3.up, 0.6f, 1.15f, 10f);
        }

        /// İki eliyle önündekini iter (istemediği eşyayı fırlatırken).
        public void Itele()
        {
            if (kucakta) return;
            KollariUzat(true, 0.1f);
            Tween.Delay(this, 0.35f, c => { if (!c.kucakta) c.KollariUzat(false, 0.3f); });
        }

        // baş sallama "hayır": animatör kemikleri her karede yazdığı için LateUpdate'te üstüne eklenir; yalnız sallanırken iş yapar
        float basSallaSure;
        void LateUpdate()
        {
            if (ayakVar) AyakIzle();
            EgilmeUygula();
            if (basOnculuk > 0f && bas != null)
            {
                basOnculuk -= Time.deltaTime;
                float u = 1f - Mathf.Clamp01(basOnculuk / 0.32f);
                bas.localRotation *= Quaternion.Euler(0f, Mathf.Sin(u * Mathf.PI) * basOnculukAci, 0f);
            }
            if (basSallaSure <= 0f || bas == null) return;
            basSallaSure -= Time.deltaTime;
            float t = 0.75f - basSallaSure, guc = Mathf.Clamp01(basSallaSure / 0.25f) * Mathf.Clamp01(t / 0.1f);
            bas.localRotation *= Quaternion.Euler(0f, Mathf.Sin(t * 24f) * 22f * guc, 0f);
        }

        /// Sevinç / kaza sonrası kıkırdama.
        public void Kikir()
        {
            Dur(); if (!kucakta) KollariUzat(false, 0.2f); // kucağında ayı varsa sarılmaya devam
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.9f, 1f, 12f);
            if (animator != null) { Oynat("Kikir", 0.15f); return; }
            beden.Zipla(0.4f);
            Tween.Delay(beden, 0.7f, b => b.Zipla(0.25f));
        }

        /// Eşyanın ışık yönü (kendi yerel ekseninde): spot ışığı varsa onun yönü, yoksa kimliği "fener" ise +Z (cam önde).
        static bool HuzmeYonu(Etkilesimli e, out Vector3 yon)
        {
            yon = Vector3.forward;
            foreach (var l in e.GetComponentsInChildren<Light>(true))
                if (l.type == LightType.Spot) { yon = Quaternion.Inverse(e.transform.rotation) * l.transform.forward; return true; }
            return e.kimlik != null && e.kimlik.Contains("fener");
        }
    }
}
