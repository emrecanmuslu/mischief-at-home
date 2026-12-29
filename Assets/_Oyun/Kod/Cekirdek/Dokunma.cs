using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Yaramaz
{
    /// <summary>Dünyada parmakla sürüklenebilen eşya (vazo vb.).</summary>
    public interface ISuruklenir
    {
        bool Suruklenebilir { get; }
        void Basla(Vector2 ekran);
        void Surukle(Vector2 ekran);
        void Birak(Vector2 ekran);
    }

    /// <summary>Dünyada dokunulan eşya (aç/kapa vb.).</summary>
    public interface IDokunulur { void Dokun(); }

    /// <summary>
    /// Parmağı bütünüyle yakalayan mod (Dünya 1 yeni plan, 2026-12-15): basılı tut-nişan al (saç kurutma, hortum), dinamik joystick
    /// (robot süpürge), sepet kaydırma. Nesnenin kendisinde ise basış o nesneye; Dokunma.Yakalayici'daysa her basış önce ona sorulur.
    /// Bas true dönerse parmak kalkana dek Surukle/Birak ona gider, eşya tutma ve kamera çevirme çalışmaz.
    /// </summary>
    public interface IGirisYakalayici { bool Bas(Vector2 ekran); void Surukle(Vector2 ekran); void Birak(Vector2 ekran); }

    /// <summary>
    /// Dünyaya dokunma (fare ve parmak). Arayüz (UGUI) olayları EventSystem'den gelir; parmak arayüzdeyse dünyaya geçmez.
    /// Eşyaya dokununca eşya taşınır; taşırken kamera iki yolla döner (2026-12-13 telefon testi): ikinci parmak boş yerde
    /// kaydırılır (eşya ilk parmağın altında kalır) ya da eşya ekranın kenar şeridine götürülür (kısa beklemeden sonra,
    /// kenara yaklaştıkça hızlanır; kenarda yön oku görünür). Dokunulan eşyaya kısa dokunuş onu çalıştırır; boş yere dokununca kamera çevrilir.
    /// </summary>
    public class Dokunma : MonoBehaviour
    {
        public Camera dunyaKamera;
        public LayerMask dunyaKatmani = ~0;
        [Tooltip("Varsa: boş yeri sürükleyince çevrilen ev kamerası")]
        public EvKamerasi evKamerasi;
        [Tooltip("Eşya taşırken kameranın dönmeye başladığı kenar payı (ekran oranı; yanlarda). Telefonda 0,12 dardı: parmak dibe gitmeden dönmüyordu")]
        public float kenarPayi = 0.2f;
        [Tooltip("Üst/alt kenar payı (ekran oranı)")]
        public float kenarPayiDikey = 0.13f;
        [Tooltip("Kenar şeridine girince dönmeden önce beklenen süre (sn): eşyayı kenara yakın bırakırken kazara dönmesin")]
        public float kenarBekleme = 0.12f;
        [Tooltip("Kenar dönüşünde görünen yön oku (arayüz)")]
        public UnityEngine.UI.Image kenarOku;

        /// Geçiş animasyonlarında dokunmayı kapatır (arayüz düğmeleri de dinler).
        public static bool Kilitli;
        /// "Yakından bak" isteği (2026-12-14, OyunAkisi bağlar): etkileşimli nesneye kısa dokunuş. true: yakın bakış açıldı
        /// (dokunuşun eski işi yapılmaz); false: açılmadı (oyun yok, ya da bu nesneye bu seviyede zaten bakıldı) → nesne çalışır.
        public static System.Func<Component, bool> YakindanIstegi;
        /// Yakın bakışa sayılan en uzun dokunuş (sn); daha uzun basıp bırakmak nesneyi doğrudan çalıştırır.
        public const float KisaDokunus = 0.3f;
        /// Karanlık oda (sistem 12, 2026-12-14): atanırsa yalnız true dönen (ışıktaki) nesneler tutulur/dokunulur; karanlıktaki
        /// nesneye basınca KaranlikDokunus çağrılır (boş tık), nesne yerinden oynamaz. KaranlikOda bağlar, kapanınca bırakır.
        public static System.Func<Component, bool> Gorunur;
        public static System.Action<Vector3> KaranlikDokunus;
        /// Genel yakalayıcı (joystick, sepet): atanmışsa her dünya basışı önce ona sorulur.
        public static IGirisYakalayici Yakalayici;
        IGirisYakalayici yakalayan;
        float basZaman; ISuruklenir suruklenenVardi;

        // basılan ama henüz sürüklenmeyen eşya (2026-12-14 telefon testi: basınca kalkış başlıyor, kısa dokunuşta eşya fırlıyor,
        // yakından bakış açılmıyordu). Basışta eşyaya HİÇ dokunulmaz; parmak DokunusPayi'ndan fazla kayınca tutuş başlar.
        ISuruklenir bekleyen;
        ISuruklenir suruklenen; IDokunulur dokunulacak; bool cevriliyor, kistirma; Vector2 sonYer, basYer; float kistirmaUzaklik;
        int ikinciParmak = -1; Vector2 ikinciSon; float kenarSure; // eşya tutarken kamerayı çeviren ikinci parmak
        const float DokunusPayi = 24f; // piksel: bundan az kayan basış dokunuş sayılır

        void Update()
        {
            var p = Pointer.current; if (p == null) return;
            if (YakinBakis.Acik) { dokunulacak = null; bekleyen = null; cevriliyor = false; return; } // yakın bakış açık: dünyaya dokunuş geçmez
            if (Yakinlastirma()) return;
            Vector2 yer = p.position.ReadValue();
            if (YakalamaIsle(p, yer)) return;
            if (p.press.wasPressedThisFrame && !Kilitli && !ArayuzUstunde() && dunyaKamera != null)
            {
                bekleyen = null;
                HedefBul(yer, out var s, out dokunulacak, true);
                if (s != null && s.Suruklenebilir)
                {
                    // aynı eşya dokunulabiliyorsa (kumanda: tutup taşınır, kısa dokunuşta kullanılır) dokunuş da beklenir
                    bool ayni = dokunulacak is Component dk && s is Component sk && dk.gameObject == sk.gameObject;
                    bekleyen = s; if (!ayni) dokunulacak = null;
                }
                else if (evKamerasi != null && evKamerasi.kontrol) { cevriliyor = true; evKamerasi.Ortala(); }
                sonYer = basYer = yer; basZaman = Time.unscaledTime;
            }
            if (p.press.isPressed)
            {
                if (bekleyen != null && (yer - basYer).magnitude >= DokunusPayi)
                {
                    // gerçek sürükleme başladı: eşya basılan noktadan tutulur, sonra parmağı izler
                    suruklenen = bekleyen; bekleyen = null; suruklenen.Basla(basYer); tutusBas = Time.unscaledTime;
                    if (evKamerasi != null) evKamerasi.esyaTutuluyor = true;
                }
                if (suruklenen != null)
                {
                    // KAM düğmesinin üstünde (iki oda taşıması bekleniyor) kenar kaydırma yok
                    bool kamUstu = KameraDegistirici.Etkin != null && KameraDegistirici.Etkin.TasimaDugmesinde(yer);
                    if (kamUstu) { kenarSure = 0f; OkGoster(Vector2.zero); }
                    if (evKamerasi != null) evKamerasi.KenarIt(ikinciParmak >= 0 || kamUstu ? Vector2.zero : KenarYonu(yer));
                    suruklenen.Surukle(yer + ParmakPayi() * PayGecisi());
                    // iki oda (A3b): eşya KAM düğmesine sürüklenirse öbür odaya taşınır
                    if (suruklenen is SurukleEsya se && KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.SurukleUstunde(se, yer);
                }
                else if (cevriliyor) evKamerasi.Surukle(yer - sonYer);
                sonYer = yer;
            }
            if (p.press.wasReleasedThisFrame)
            {
                suruklenenVardi = suruklenen;
                if (bekleyen != null)
                {
                    // dokunuş: eşya yerinden oynamaz. Önce yakından bakılır; açılmazsa dokunulabilir eşya (kumanda, araba) çalışır,
                    // öbürü yalnız hafifçe kıpırdar (yerinden kalkmaz)
                    var b = bekleyen as Component; bekleyen = null;
                    bool kisa = Time.unscaledTime - basZaman < KisaDokunus;
                    bool acildi = !Kilitli && !YakinBakis.Acik && (dokunulacak == null || kisa) && YakindanIstegi != null && YakindanIstegi(b);
                    if (!acildi && !Kilitli && !YakinBakis.Acik)
                    {
                        if (dokunulacak != null) dokunulacak.Dokun();
                        else if (b is SurukleEsya se) se.Kipirda();
                    }
                    dokunulacak = null;
                }
                if (suruklenen != null && KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.SurukleBitti();
                if (suruklenen != null) { var s = suruklenen; suruklenen = null; s.Birak(yer); IkinciBirak(); OkGoster(Vector2.zero); kenarSure = 0f; if (evKamerasi != null) evKamerasi.esyaTutuluyor = false; }
                if (cevriliyor) { cevriliyor = false; evKamerasi.Birak(); }
                if (dokunulacak != null && !Kilitli && !YakinBakis.Acik && (yer - basYer).magnitude < DokunusPayi)
                {
                    // kısa dokunuş önce yakından bakar (sürüklenen eşyada bunu eşyanın kendisi sorar: Birak)
                    bool kisa = suruklenenVardi == null && Time.unscaledTime - basZaman < KisaDokunus;
                    if (!(kisa && YakindanIstegi != null && YakindanIstegi(dokunulacak as Component))) dokunulacak.Dokun();
                }
                dokunulacak = null;
            }
        }

        // ---- dokunuş ışını: geçirgen gövdeler (TestFlight 1.0.0 (32) bulgusu, 2026-12-27, Seviye 21 çamaşır makinesi) ----
        // Çocuk, kedi gövdesi, tutulan eşya, görünmez sınırlar ve statik süsler "Ignore Raycast" katmanındadır: tasarım gereği ışına
        // görünmezler. Ama dokunuş maskesi "Everything" olduğundan bu katman da ışına giriyordu: ağır çekimde makinenin önünde duran
        // çocuğun gövdesi kapağa giden her ışını yutuyor, kapak kapatılamıyordu. Artık bu katmandaki çarpıştırıcı yalnız kendisi
        // etkileşimliyse (dokunma alanı, sürüklenir, yakalayıcı) dokunuşu alır; değilse ışın onun arkasındaki ilk nesneye geçer.
        // Yalnız basış anında çalışır (her kare değil); tampon önbellekli.
        const int GecirgenKatman = 2; // Ignore Raycast
        static readonly RaycastHit[] isinTampon = new RaycastHit[24];
        /// Ekrandaki bir noktaya basılınca seçilen hedef: dokunuş ışını, görünürlük (karanlık), küçük hedef seçimi ve parmak mıknatısı.
        /// Oyuncunun basışı da test aracının gerçek dokunuş denetimi de (SeviyeTest, TestFlight 1.0.0 (34), 2026-12-27) bunu kullanır;
        /// böylece test, eşyayı doğrudan çağırmak yerine oyuncunun parmağının gerçekten neye değeceğini sınar.
        public void HedefBul(Vector2 yer, out ISuruklenir s, out IDokunulur dokunulan, bool olaylar = false)
        {
            s = null; dokunulan = null;
            if (dunyaKamera == null) return;
            if (DunyaIsini(yer, out var h))
            {
                s = h.collider.GetComponentInParent<ISuruklenir>();
                dokunulan = h.collider.GetComponentInParent<IDokunulur>();
                // kapalı kabın içindeki saklı eşya (S60 kök neden, 2026-12-29): kabı açılmadan hiç seçilmez, parmak kaba gider. Çizmedeki
                // arabanın tutma küresi çizmenin dışına taşıyor, çizmenin biraz üstüne basınca ışın çizmeye hiç değmeden arabaya değiyordu
                // (Ortulu denetimi kabı ışının ardında bulamıyordu); arabanın kurma penceresi açılıyordu. Artık geometriye bakılmaz:
                // eşya bir kabın içindekiler listesinde ve kap kapalıysa dokunuş o kaba yönelir. Yalnız basışta (seyrek).
                if (h.collider.GetComponentInParent<SurukleEsya>() is SurukleEsya hs && hs.SakliKabi() is IDokunulur kap) { s = null; dokunulan = kap; }
            }
            if (Gorunur != null)
            {
                bool karanlik = false;
                if (s is Component sc && !Gorunur(sc)) { s = null; karanlik = true; }
                if (dokunulan is Component dc && !Gorunur(dc)) { dokunulan = null; karanlik = true; }
                if (olaylar && karanlik && s == null && dokunulan == null) KaranlikDokunus?.Invoke(h.point);
            }
            KucukHedefSec(yer, ref s, ref dokunulan);
            // parmak mıknatısı: ışın sürüklenebilir eşya bulamadıysa parmağa yakın en yakın eşya seçilir
            // (uzak kameradan küçük eşyalar - priz kapağı, fare - birkaç piksel görünür; telefonda parmakla tutulabilsin)
            if ((s == null || !s.Suruklenebilir) && (dokunulan == null || dokunulan is DokunEsya { Bitti: true })) { var y = EnYakinEsya(yer); if (y != null) { s = y; dokunulan = null; } }
        }

        // İç içe nesne önceliği (S60 bulgusu, 2026-12-28): çizmenin içine saklı oyuncak arabanın tutma alanı (tetik küre) ve gövde
        // kutusu çizmenin çarpıştırıcısından dışarı taşıyor, çizmeye basan parmağı araba yutuyordu (arabanın yakından bakışı açılıyordu).
        // Artık ışının ilk değdiği nesne henüz alınamayan (kilitli/saklı) bir eşyaysa ve ışının ardından değdiği taşınabilir boyda bir
        // kabın (çizme, kutu, sepet, sandık, çanta; en çok 0,7 m) İÇİNDE/ARDINDA kalıyorsa (kameradan merkezine giden çizgiyi kabın katı
        // çarpıştırıcısı kesiyorsa) parmak görünen kaba gider. Tutulabilen eşya (sepetteki oyuncak, masadaki top) ve büyük mobilyadaki
        // eşya (raf, kanepe) aynen seçilir: dokunulan en yakın/en küçük nesne kazanır.
        // Yalnız basışta; ek sorgu yalnız ışın iki ayrı etkileşimli nesneye değdiğinde.
        bool DunyaIsini(Vector2 yer, out RaycastHit isabet)
        {
            isabet = default;
            int n = Physics.RaycastNonAlloc(dunyaKamera.ScreenPointToRay(yer), isinTampon, 1000f, dunyaKatmani, QueryTriggerInteraction.Collide);
            float en = float.MaxValue; bool bulundu = false;
            for (int i = 0; i < n; i++)
            {
                var h = isinTampon[i];
                if (h.distance >= en || Gecirgen(h.collider)) continue;
                en = h.distance; isabet = h; bulundu = true;
            }
            if (!bulundu || !(Sahip(isabet.collider) is Component ilk)) return bulundu;
            float enKap = float.MaxValue; RaycastHit kap = default; Component kapSahip = null;
            for (int i = 0; i < n; i++)
            {
                var h = isinTampon[i];
                if (h.distance <= en || h.distance >= enKap || h.collider.isTrigger || Gecirgen(h.collider)) continue;
                if (!(Sahip(h.collider) is Component o) || o.gameObject == ilk.gameObject) continue;
                enKap = h.distance; kap = h; kapSahip = o;
            }
            if (kapSahip != null && Sakli(ilk, kapSahip)) isabet = kap;
            return bulundu;
        }

        /// Çarpıştırıcının etkileşimli sahibi (sürüklenen, dokunulan ya da yakalayıcı); yoksa null.
        static Component Sahip(Collider c)
        {
            if (c.GetComponentInParent<ISuruklenir>() is Component a) return a;
            if (c.GetComponentInParent<IDokunulur>() is Component b) return b;
            return c.GetComponentInParent<IGirisYakalayici>() as Component;
        }

        /// Kabın içine saklı (henüz alınamayan) eşya mı: sürüklenemiyor (kilitli/saklı) ve kabın içinde/ardında kalıyor. Açıkta duran,
        /// tutulabilen eşya (sepetteki oyuncak) kabın içinde olsa da önceliğini korur: dokunulan en yakın/en küçük nesne kazanır.
        bool Sakli(Component aday, Component kap) => !(aday is ISuruklenir s && s.Suruklenebilir) && Ortulu(aday, kap);

        /// aday, orten nesnenin içinde ya da ardında mı: kameradan adayın görünen merkezine giden çizgiyi ortenin katı çarpıştırıcısı kesiyor mu.
        bool Ortulu(Component aday, Component orten)
        {
            if (dunyaKamera == null || aday == null || orten == null || aday.gameObject == orten.gameObject) return false;
            if (!KapBoyu(orten)) return false; // büyük mobilya (raf, kanepe, dolap) kap sayılmaz: üstündeki/içindeki eşya seçilebilir kalır
            Vector3 merkez = GorunenMerkez(aday), kam = dunyaKamera.transform.position;
            var yon = merkez - kam; float uz = yon.magnitude; if (uz < 0.01f) return false;
            var isin = new Ray(kam, yon / uz);
            orten.GetComponentsInChildren(false, cTampon);
            bool ortulu = false;
            foreach (var c in cTampon)
                if (c.enabled && !c.isTrigger && c.Raycast(isin, out _, uz - 0.005f)) { ortulu = true; break; }
            cTampon.Clear();
            return ortulu;
        }
        static readonly List<Collider> cTampon = new();

        /// Taşınabilir boyda kap mı (en uzun kenarı 0,7 m'den kısa; çizme, kutu, sepet, sandık, çanta).
        static bool KapBoyu(Component c)
        {
            bool ilk = true; Bounds b = default;
            c.GetComponentsInChildren(false, rTampon);
            foreach (var r in rTampon)
            {
                if (!r.enabled || r is ParticleSystemRenderer || r is SpriteRenderer || r is LineRenderer) continue;
                if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds);
            }
            rTampon.Clear();
            return !ilk && Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)) <= 0.7f;
        }

        /// Eşyanın görünen gövdesinin dünya merkezi (görüntüleyicisi yoksa kendi konumu).
        static Vector3 GorunenMerkez(Component c)
        {
            bool ilk = true; Bounds b = default;
            c.GetComponentsInChildren(false, rTampon);
            foreach (var r in rTampon)
            {
                if (!r.enabled || r is ParticleSystemRenderer || r is SpriteRenderer || r is LineRenderer) continue;
                if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds);
            }
            rTampon.Clear();
            return ilk ? c.transform.position : b.center;
        }
        // Kamera ile çocuk arasında saydamlaşmış duvar/bölme de geçirgendir (gece denetimi 2026-12-27, Seviye 5: radyo saydam bölmenin
        // ardında görünüyor ama bölmenin çarpıştırıcısı her basışı yutuyordu). Oyuncu ardını görüyorsa parmağı da ardına ulaşır;
        // etkileşimli eşya saydamlaşsa da dokunuşu alır (kural aynı).
        static bool Gecirgen(Collider c) => (c.gameObject.layer == GecirgenKatman || (c.TryGetComponent<Renderer>(out var r) && Saydamlastirici.AsilMalzeme(r) != null))
            && c.GetComponentInParent<ISuruklenir>() == null
            && c.GetComponentInParent<IDokunulur>() == null && c.GetComponentInParent<IGirisYakalayici>() == null;

        /// Yakalayan mod: basışta önce genel yakalayıcı, sonra dokunulan nesnedeki yakalayıcı sorulur.
        bool YakalamaIsle(Pointer p, Vector2 yer)
        {
            if (p.press.wasPressedThisFrame && yakalayan == null && !Kilitli && !ArayuzUstunde() && dunyaKamera != null)
            {
                if (Yakalayici != null && Yakalayici.Bas(yer)) yakalayan = Yakalayici;
                else if (DunyaIsini(yer, out var h))
                {
                    var y = h.collider.GetComponentInParent<IGirisYakalayici>();
                    if (y != null && (Gorunur == null || !(y is Component c) || Gorunur(c)) && y.Bas(yer)) yakalayan = y;
                }
                if (yakalayan != null) { bekleyen = null; dokunulacak = null; cevriliyor = false; }
            }
            if (yakalayan == null) return false;
            if (p.press.isPressed) yakalayan.Surukle(yer);
            if (p.press.wasReleasedThisFrame || Kilitli) { var y = yakalayan; yakalayan = null; y.Birak(yer); }
            return true;
        }

        /// Yakınlaştırma: fare tekerleği (bir çentik %10) ya da iki parmak kıstırma. İki parmak varken
        /// kamera çevirme/eşya seçimi durur; parmaklar kalkana dek tek parmak çevirmeye dönmez (sıçrama olmasın).
        bool Yakinlastirma()
        {
            if (evKamerasi == null || !evKamerasi.kontrol || Kilitli) { kistirma = false; return false; }
            var fare = Mouse.current;
            if (fare != null && suruklenen == null && bekleyen == null)
            {
                float t = fare.scroll.ReadValue().y;
                if (Mathf.Abs(t) > 0.01f && !ArayuzUstunde()) evKamerasi.Yakinlas(t > 0 ? 1.1f : 1f / 1.1f);
            }
            var ts = Touchscreen.current; if (ts == null) return false;
            int n = 0; Vector2 a = default, b = default;
            foreach (var d in ts.touches)
            {
                if (!d.press.isPressed) continue;
                if (n == 0) a = d.position.ReadValue(); else if (n == 1) b = d.position.ReadValue();
                n++;
            }
            if (suruklenen != null) { IkinciParmak(ts); return false; }
            if (n >= 2 && suruklenen == null)
            {
                float u = (a - b).magnitude;
                if (!kistirma) { kistirma = true; cevriliyor = false; dokunulacak = null; bekleyen = null; evKamerasi.Birak(); }
                else if (kistirmaUzaklik > 1f) evKamerasi.Yakinlas(u / kistirmaUzaklik);
                kistirmaUzaklik = u;
                return true;
            }
            if (kistirma) { if (n == 0) kistirma = false; return true; }
            return false;
        }

        /// Eşya tutulurken ikinci parmak: boş yerde kaydırınca kamera döner (eşya ilk parmağın altında kalır, kamera dönünce
        /// eşya parmağın gösterdiği yeni yere gider). İkinci parmak kalkınca kamera kayıp yavaşça durur.
        void IkinciParmak(Touchscreen ts)
        {
            int birinci = ts.primaryTouch.touchId.ReadValue();
            if (ikinciParmak >= 0)
            {
                foreach (var d in ts.touches)
                {
                    if (d.touchId.ReadValue() != ikinciParmak) continue;
                    if (!d.press.isPressed) break;
                    var y = d.position.ReadValue();
                    evKamerasi.Surukle(y - ikinciSon); ikinciSon = y;
                    return;
                }
                IkinciBirak();
                return;
            }
            foreach (var d in ts.touches)
            {
                if (!d.press.isPressed) continue;
                int id = d.touchId.ReadValue(); if (id == birinci) continue;
                var es = EventSystem.current; if (es != null && es.IsPointerOverGameObject(id)) continue; // arayüz düğmesine basan parmak kamerayı çevirmez
                ikinciParmak = id; ikinciSon = d.position.ReadValue();
                evKamerasi.Ortala(); OkGoster(Vector2.zero); kenarSure = 0f;
                return;
            }
        }

        void IkinciBirak()
        {
            if (ikinciParmak < 0) return;
            ikinciParmak = -1;
            if (evKamerasi != null) evKamerasi.Birak();
        }

        /// Kenar dönüşünün yön oku: kenarda, gidilen yöne bakar; güç arttıkça belirginleşir.
        void OkGoster(Vector2 v)
        {
            if (kenarOku == null) return;
            float g = Mathf.Clamp01(v.magnitude);
            if (g < 0.01f) { if (kenarOku.enabled) kenarOku.enabled = false; return; }
            if (!kenarOku.enabled) kenarOku.enabled = true;
            var yon = v.normalized;
            float pay = Mathf.Min(Screen.width, Screen.height) * 0.09f;
            var orta = new Vector2(Screen.width, Screen.height) * 0.5f;
            var yer = orta + new Vector2(yon.x * (orta.x - pay), yon.y * (orta.y - pay));
            var rt = kenarOku.rectTransform;
            rt.position = yer;
            rt.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg + 90f); // simge aşağı bakar
            var c = kenarOku.color; c.a = Mathf.Lerp(0.35f, 0.9f, g); kenarOku.color = c;
            rt.localScale = Vector3.one * Mathf.Lerp(0.85f, 1.1f, g);
        }

        /// Dokunmatikte tutulan eşya parmağın ~12 mm üstünde taşınır: parmak eşyayı kapatmasın (2026-12-13).
        /// Konacağı yeri gösteren gölge eşyanın altında kalır. Fareyle oynarken pay yok.
        // Parmak payı (2026-12-15 telefon testi: "tutulan eşya ileri atlıyor, parmağın çok üstünde"): eşya parmağın biraz üstünde
        // durur ki parmak onu örtmesin, ama pay ~5 mm (eskiden ~12 mm) ve tutuş başında bir anda değil ~0,35 sn'de yumuşakça eklenir.
        float tutusBas;
        float PayGecisi() { float k = Mathf.Clamp01((Time.unscaledTime - tutusBas) / 0.35f); return k * k * (3f - 2f * k); }
        static Vector2 ParmakPayi()
        {
            if (!(Pointer.current is Touchscreen)) return Vector2.zero;
            float dpi = Performans.Dpi; // Düşük kademede ekran küçülünce de aynı fiziksel boy
            return new Vector2(0f, Mathf.Max(dpi * 0.2f, Screen.height * 0.015f));
        }

        // ---- küçük hedeflere büyük dokunma (Revize 6, kullanıcı kararı 2026-12-20) ----
        // Telefonda ~45 px altında görünen etkileşimli eşyalar (anahtar, pil, kilit, musluk kolu...) görünüm değişmeden daha geniş
        // bir dokunma dairesiyle seçilir: en az ~60 px (1920 boylu ekranda) ya da ~7 mm çap. Işın büyük bir etkileşimli eşyaya
        // değdiyse o kalır; yalnız küçük eşya o adımın beklenen eşyasıysa (ve vurulan değilse) ya da vurulan da küçükse en yakın
        // kazanır. Yalnız basış anında çalışır (her kare değil).
        static readonly List<Renderer> rTampon = new();
        /// Eşyanın ekrandaki yaklaşık çapı (piksel) ve merkezi; görünmüyorsa false.
        bool EkranBoyu(Component c, out Vector2 merkez, out float cap)
        {
            merkez = default; cap = 0f;
            bool ilk = true; Bounds b = default;
            c.GetComponentsInChildren(false, rTampon);
            foreach (var r in rTampon)
            {
                if (!r.enabled || r is ParticleSystemRenderer || r is SpriteRenderer || r is LineRenderer) continue;
                if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds);
            }
            rTampon.Clear();
            if (ilk) return false;
            var ek = dunyaKamera.WorldToScreenPoint(b.center);
            if (ek.z <= 0.05f) return false;
            merkez = ek;
            float boy = Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z));
            cap = boy / (2f * ek.z * Mathf.Tan(dunyaKamera.fieldOfView * 0.5f * Mathf.Deg2Rad)) * Screen.height;
            return true;
        }

        void KucukHedefSec(Vector2 yer, ref ISuruklenir s, ref IDokunulur dokunulacak)
        {
            if (dunyaKamera == null) return;
            float olcek = Screen.height / 1920f, dpi = Performans.Dpi;
            float kucukEsik = 48f * olcek, enAzYaricap = Mathf.Max(30f * olcek, dpi * 0.14f);
            var by = BolumYoneticisi.Etkin;
            Component vurulan = s is Component sc0 && s.Suruklenebilir ? sc0 : dokunulacak as Component;
            bool vurulanKucuk = false, vurulanBeklenen = false;
            if (vurulan != null)
            {
                vurulanKucuk = EkranBoyu(vurulan, out _, out var vc) && vc < kucukEsik;
                var ve = vurulan.GetComponentInParent<Etkilesimli>();
                vurulanBeklenen = by != null && ve != null && by.BeklenenEsya(ve.kimlik);
            }
            Component sec = null; float secPuan = float.MaxValue;
            foreach (var e in Etkilesimli.Tumu)
            {
                if (e == null || !e.isActiveAndEnabled || e is Yuva || e.kimlik == "cocuk") continue;
                Component aday = null;
                if (e is SurukleEsya se) { if (se.Suruklenebilir) aday = se; }
                else if (e is IDokunulur) aday = e;
                else if (e.TryGetComponent<IDokunulur>(out var d0) && d0 is Component dc0) aday = dc0;
                if (aday == null || (vurulan != null && aday.gameObject == vurulan.gameObject)) continue;
                if (Gorunur != null && !Gorunur(aday)) continue;
                if (!EkranBoyu(e, out var m, out float cap) || cap >= kucukEsik) continue;
                float yaricap = Mathf.Max(cap * 0.5f, enAzYaricap), uz = (m - yer).magnitude;
                if (uz > yaricap) continue;
                // iç içe (S60): dokunulan nesnenin içinde/ardında saklı küçük eşya dokunulanın yerine geçmez
                if (vurulan != null && Sakli(aday, vurulan)) continue;
                bool beklenen = by != null && by.BeklenenEsya(e.kimlik);
                // vurulan büyük bir etkileşimli eşyaysa küçük komşu ancak beklenen eşyaysa (vurulan değilse) kazanır
                if (vurulan != null && !vurulanKucuk && !(beklenen && !vurulanBeklenen)) continue;
                float puan = uz / yaricap - (beklenen ? 1f : 0f); // beklenen önce, sonra en yakın
                if (puan < secPuan) { secPuan = puan; sec = aday; }
            }
            if (sec == null) return;
            if (vurulan != null && vurulanKucuk && EkranBoyu(vurulan, out var vm, out float vcap))
            {
                // ikisi de küçük: daha yakın olan (beklenen öncelikli) kalır
                float vPuan = (vm - yer).magnitude / Mathf.Max(vcap * 0.5f, enAzYaricap) - (vurulanBeklenen ? 1f : 0f);
                if (vPuan <= secPuan) return;
            }
            s = sec as ISuruklenir;
            dokunulacak = sec as IDokunulur ?? sec.GetComponent<IDokunulur>();
            if (s != null && !s.Suruklenebilir) s = null;
        }

        /// Parmağın ~9 mm çevresindeki en yakın sürüklenebilir eşya (ekran uzaklığıyla); yoksa null.
        SurukleEsya EnYakinEsya(Vector2 yer)
        {
            float dpi = Performans.Dpi; // Düşük kademede ekran küçülünce de aynı fiziksel boy
            float yaricap = Mathf.Max(dpi * 0.35f, Screen.height * 0.025f), enIyi = yaricap * yaricap;
            SurukleEsya sec = null;
            foreach (var e in SurukleEsya.Etkinler)
            {
                if (e == null || !e.Suruklenebilir || (Gorunur != null && !Gorunur(e))) continue;
                var ek = dunyaKamera.WorldToScreenPoint(e.TutmaNoktasi);
                if (ek.z <= 0f) continue;
                float d = ((Vector2)ek - yer).sqrMagnitude;
                if (d < enIyi) { enIyi = d; sec = e; }
            }
            return sec;
        }

        /// Parmağın kenar şeridindeki derinliği (-1..1). Şeride girince kenarBekleme kadar beklenir; ok hemen görünür.
        Vector2 KenarYonu(Vector2 yer)
        {
            float x = yer.x / Mathf.Max(1, Screen.width), y = yer.y / Mathf.Max(1, Screen.height);
            Vector2 v = Vector2.zero;
            if (x < kenarPayi) v.x = -(1f - x / kenarPayi); else if (x > 1f - kenarPayi) v.x = 1f - (1f - x) / kenarPayi;
            float ust = kenarPayiDikey;
            if (y > 1f - ust) v.y = 1f - (1f - y) / ust; else if (y < ust) v.y = -(1f - y / ust);
            if (v.sqrMagnitude < 0.0001f) { kenarSure = 0f; OkGoster(Vector2.zero); return Vector2.zero; }
            kenarSure += Time.unscaledDeltaTime;
            OkGoster(v);
            return kenarSure < kenarBekleme ? Vector2.zero : v;
        }

        static bool ArayuzUstunde()
        {
            var es = EventSystem.current; if (es == null) return false;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return es.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return es.IsPointerOverGameObject();
        }
    }
}
