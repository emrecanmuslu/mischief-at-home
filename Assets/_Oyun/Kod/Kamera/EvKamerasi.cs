using PrimeTween;
using Unity.Cinemachine;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Tavan köşesine asılı ev kamerası. Oyuncu boş yeri sürükleyerek sağa-sola ve aşağı-yukarı çevirir (parmak ekrandayken
    /// birebir izler, 1 cm ≈ 9°); kendi hareketleri motor gecikmesiyle yumuşar (istenen açıya kısa gecikmeyle yetişir), bırakınca kayıp yavaşça durur, sınırda yumuşakça geri yaylanır. Eşya taşırken ekran kenarına gelinirse
    /// kendiliğinden o yöne döner. Ana ekranda güvenlik kamerası gibi kendi kendine yavaşça gezinir.
    /// Bir kamera = bir CinemachineCamera; ileride odalar arası KAM geçişi için birden çok örnek kurulabilir.
    /// </summary>
    public class EvKamerasi : MonoBehaviour
    {
        public CinemachineCamera cm;
        [Header("Açı (derece)")]
        public float merkezYaw = 55f;
        public float yawAralik = 55f;
        public float merkezPitch = 26f;
        public Vector2 pitchAralik = new(8f, 62f);
        [Header("His")]
        [Tooltip("Fareyle: ekran genişliği kadar sürükleme kaç derece döndürür")]
        public float hassasiyet = 95f;
        [Tooltip("Parmakla: 1 cm kaydırma kaç derece döndürür (telefon testi 2026-12-13: genişliğe göre ~15°/cm fazla hassastı)")]
        public float cmBasinaDerece = 9f;
        [Tooltip("Eşya kenar şeridindeyken en çok dönüş hızı (derece/sn); şeridin içine doğru karesiyle artar")]
        public float kenarHizi = 50f; // 2026-12-13: 70 dar şeritte çok hızlıydı; şerit genişleyince 32 yetmedi
        // telefon testi 3 (2026-12-14): 0,04 fazla sertti; parmakla çevirmede motor gecikmesi %25, eşya taşırken (kenar/ikinci parmak) %50 azalır
        [Tooltip("Parmakla çevirirken motor gecikmesinin çarpanı (0,75 = %25 daha çevik)")]
        public float parmakGecikmeCarpani = 0.75f;
        [Tooltip("Eşya tutarken (kenar dönüşü, ikinci parmak) motor gecikmesinin çarpanı (0,5 = %50 daha çevik)")]
        public float esyaGecikmeCarpani = 0.5f;
        /// Oyuncu eşya tutuyor: çocuk takibi kamerayı döndürmez (eşya parmağın altından kaymasın).
        [System.NonSerialized] public bool esyaTutuluyor;
        public float anaFov = 74f, bolumFov = 66f;
        /// Bölümün oda sınırı (iç duvar yüzeyleri x0,x1,z0,z1; sıfır: yok). Bölüm başı kadrajı kameranın asılı olduğu köşenin
        /// yakın duvarına bakmasın diye (DuvarPayi).
        [System.NonSerialized] public Vector4 duvarSiniri;
        [Tooltip("Motor gecikmesi: kamera istenen açıya bu sürede yumuşakça yetişir (sn). Gerçek ev kamerası hissi.")]
        public float gecikme = 0.3f;
        [Tooltip("Hareket ederken hafif yatma (derece/hız); durunca düzelir")]
        public float yatma = 0.015f;
        [Header("Yakınlaştırma")]
        [Tooltip("Bölüm içinde hafif yakınlaştırma (1x–2x): fare tekerleği / iki parmak. FOV daralır, kamera yerinde kalır.")]
        public Vector2 zoomAralik = new(1f, 2f);
        /// İstenen yakınlaştırma (1 = normal). Değişince ZoomDegisti çağrılır (gösterge).
        public float Zoom { get; private set; } = 1f;
        public event System.Action<float> ZoomDegisti;
        float zoomG = 1f; // gerçek (yumuşatılmış) yakınlaştırma
        float anlik = 1f; Tween anlikTw; // anlık itme (2026-12-15): oyuncunun zoom'una dokunmaz, kendiliğinden geri döner

        /// Kısa kamera itmesi (kaza yakın planı, başarı): görüş açısı bir an daralır, kal saniye kalır, sonra eski haline döner.
        /// Oyuncunun yakınlaştırması (Zoom) değişmez; kamera sarsıntısı ayarı kapalıysa yarı güçte.
        public void Ittir(float carpan, float gir = 0.35f, float kal = 0.6f, float cik = 0.6f)
        {
            if (Ayarlar.Sarsinti <= 0f) carpan = 1f + (carpan - 1f) * 0.5f;
            anlikTw.Stop();
            anlikTw = Tween.Custom(this, anlik, carpan, gir, (k, v) => k.anlik = v, Ease.OutCubic, useUnscaledTime: true)
                .OnComplete(this, k => k.anlikTw = Tween.Custom(k, k.anlik, 1f, cik, (kk, v) => kk.anlik = v, Ease.InOutSine, startDelay: kal, useUnscaledTime: true));
        }

        /// Sürülen aracın hız genişlemesi (robot süpürge, mobil test 3): 1 = yok; 1,05 = görüş alanı %5 geniş. Yumuşatılarak uygulanır.
        [System.NonSerialized] public float hizGenislet = 1f;
        float hizGenisG = 1f;
        Vector2 sars; Tween sarsTw;

        /// Küçük kamera sarsıntısı (çarpma; derece cinsinden güç ~0,2–0,7). Ayarlar → Kamera sarsıntısı kapalıysa yok. Gerçek saatle.
        public void Sars(float guc)
        {
            if (Ayarlar.Sarsinti <= 0f || guc <= 0f) return;
            sarsTw.Stop();
            float tohum = Random.value * 10f;
            sarsTw = Tween.Custom(this, 1f, 0f, 0.22f, (k, v) =>
            {
                float t = Time.unscaledTime * 60f + tohum;
                k.sars = new Vector2(Mathf.Sin(t * 1.3f), Mathf.Sin(t * 1.7f + 1.1f)) * (guc * v);
                k.Uygula();
            }, Ease.OutQuad, useUnscaledTime: true).OnComplete(this, k => { k.sars = Vector2.zero; k.Uygula(); });
        }

        /// Oyuncu çevirebilir mi (bölüm içinde açık).
        public bool kontrol;
        /// Kendi kendine gezinsin mi (ana ekranda açık).
        public bool gezin = true;
        public string kameraAdi = "SALON · KAM 1";
        [Header("Çocuğu kadrajda tutma (kullanıcı 2026-12-13)")]
        [Tooltip("Bölümde izlenen çocuk: yürürken kadrajın kenarına yaklaşırsa kamera yumuşakça onu içeri alır")]
        public Cocuk takip;
        /// Oyuncunun sürdüğü nesne (robot süpürge): sürüş boyunca kadrajda tutulur.
        [System.NonSerialized] public Transform surulen;
        [Tooltip("Çocuk görüşün bu oranının dışına çıkınca kamera döner (0,7 = kenardan %30 içeride tutar)")]
        public float takipPayi = 0.62f;
        [Tooltip("Sürülen eşyada (robot süpürge) takip payı: merkezden bu oranda sapınca kamera döner (küçük = daha ortada)")]
        public float surulenPayi = 0.15f;
        [Tooltip("Oyuncu kamerayı elle çevirdikten sonra bu kadar saniye takip beklemeye alınır")]
        public float elleBekleme = 2.5f;
        /// Sonuç anı (başarı/kaza): çocuk kadrajın ortasına alınır, yakınlaştırma 1x'e döner.
        bool sonucOdak; float sonElle = -99f;

        float yaw, pitch, hizYaw, hizPitch, gezinZaman, fov;
        float gYaw, gPitch, gHizYaw, gHizPitch, gYatma; // gerçek (gecikmeli) açı
        bool tutuluyor;

        void Awake() { yaw = gYaw = merkezYaw; pitch = gPitch = merkezPitch; fov = anaFov; Uygula(); }
        /// Sahnedeki ev kamerası (Find yok; dünya nesneleri kamerayı uzaktan etkiye çevirmek için).
        public static EvKamerasi Etkin { get; private set; }
        void OnEnable() => Etkin = this;
        void OnDisable() { if (Etkin == this) Etkin = null; uzakTw.Stop(); donTw.Stop(); sarsTw.Stop(); sars = Vector2.zero; hizGenislet = hizGenisG = 1f; }

        public void Surukle(Vector2 deltaPiksel)
        {
            if (!kontrol) return;
            donTw.Stop(); // oyuncu kamerayı aldı: kendiliğinden dönüş biter
            tutuluyor = true; sonElle = Time.unscaledTime;
            float k = UnityEngine.InputSystem.Pointer.current is UnityEngine.InputSystem.Touchscreen && Screen.dpi > 1f
                ? cmBasinaDerece * 2.54f / Performans.Dpi : hassasiyet / Mathf.Max(1, Screen.width); // Dpi: küçültülmüş ekranda da aynı cm/derece
            float dy = -deltaPiksel.x * k, dp = deltaPiksel.y * k;
            // sınır dışında dirençli (lastik bant)
            dy *= Direnc(yaw - merkezYaw, yawAralik, dy);
            dp *= Direnc(pitch - Orta(pitchAralik), (pitchAralik.y - pitchAralik.x) / 2f, dp);
            yaw += dy; pitch += dp;
            float dt = Mathf.Max(Time.unscaledDeltaTime, 0.001f);
            hizYaw = Mathf.Lerp(hizYaw, dy / dt, 0.5f); hizPitch = Mathf.Lerp(hizPitch, dp / dt, 0.5f);
        }

        public void Birak() { tutuluyor = false; }

        /// Eşya taşırken ekran kenarı itmesi: yon -1..1 (x: sağa, y: yukarı bak).
        float kenarIvme;
        public void KenarIt(Vector2 yon)
        {
            if (!kontrol) return;
            float dt = Time.unscaledDeltaTime; // ağır çekimde de kamera normal hızda döner
            bool itiyor = yon.sqrMagnitude > 0.0001f;
            if (itiyor) sonElle = Time.unscaledTime;
            // kenara değer değmez fırlamasın: hız ~0,4 sn'de açılır, kenara yaklaştıkça karesiyle artar
            kenarIvme = itiyor ? Mathf.MoveTowards(kenarIvme, 1f, dt / 0.25f) : 0f;
            yon = new Vector2(yon.x * Mathf.Abs(yon.x), yon.y * Mathf.Abs(yon.y)) * kenarIvme;
            yaw = Mathf.Clamp(yaw + yon.x * kenarHizi * dt, merkezYaw - yawAralik, merkezYaw + yawAralik);
            pitch = Mathf.Clamp(pitch - yon.y * kenarHizi * 0.6f * dt, pitchAralik.x, pitchAralik.y);
        }

        public void Ortala() { hizYaw = hizPitch = 0; }

        /// Yakınlaştırmayı çarpanla değiştirir (1,1: %10 yakın); 1x–2x arası.
        public void Yakinlas(float carpan)
        {
            if (!kontrol) return;
            ZoomAyarla(Zoom * carpan);
        }

        public void ZoomAyarla(float z)
        {
            z = Mathf.Clamp(z, zoomAralik.x, zoomAralik.y);
            if (Mathf.Abs(z - Zoom) < 0.0001f) return;
            Zoom = z; ZoomDegisti?.Invoke(Zoom);
        }

        /// İki kameralı bölümde her kameranın son bakışı saklanır (2026-12-16 telefon testi: geçişte en son bakılan yerden devam).
        public struct Bakis { public float merkezYaw, merkezPitch, yaw, pitch, zoom; }
        public Bakis BakisAl() => new Bakis { merkezYaw = merkezYaw, merkezPitch = merkezPitch, yaw = yaw, pitch = pitch, zoom = Zoom };
        public void BakisYukle(Bakis b)
        {
            donTw.Stop();
            merkezYaw = b.merkezYaw; merkezPitch = b.merkezPitch;
            yaw = gYaw = b.yaw; pitch = gPitch = b.pitch; hizYaw = hizPitch = gHizYaw = gHizPitch = 0; gezinZaman = 0; tutuluyor = false;
            ZoomAyarla(b.zoom); zoomG = b.zoom;
            Uygula();
        }

        /// Kendiliğinden yumuşak dönüş (mobil test 3, bölüm başı akışı 2026-12-22): merkez ve bakış açısı birlikte, gerçek saatle,
        /// InOutSine ile verilen bakışa döner (sınır yaylanması dönüşü kırpmasın diye merkez de taşınır). Yalnız döner; zoom değişmez
        /// (otomatik zoom yok kuralı). Oyuncu kamerayı sürüklerse ya da BakisYukle gelirse dönüş kesilir. Bitti: dönüş tamamlanınca.
        public Tween Don(Bakis b, float sure, System.Action bitti = null)
        {
            donTw.Stop();
            float mY0 = merkezYaw, mP0 = merkezPitch, y0 = yaw, p0 = pitch;
            float dmY = Mathf.DeltaAngle(mY0, b.merkezYaw), dY = Mathf.DeltaAngle(y0, b.yaw);
            hizYaw = hizPitch = 0f; tutuluyor = false; gezinZaman = 0f;
            if (Ayarlar.EfektAzalt) sure *= 0.7f;
            donTw = Tween.Custom(this, 0f, 1f, Mathf.Max(0.01f, sure), (k, u) =>
            {
                k.merkezYaw = mY0 + dmY * u; k.merkezPitch = Mathf.Lerp(mP0, b.merkezPitch, u);
                k.yaw = y0 + dY * u; k.pitch = Mathf.Lerp(p0, b.pitch, u); k.hizYaw = k.hizPitch = 0f;
            }, Ease.InOutSine, useUnscaledTime: true);
            if (bitti != null) donTw.OnComplete(bitti);
            return donTw;
        }
        Tween donTw;
        public bool Donuyor => donTw.isAlive;
        public void DonusKes() => donTw.Stop();

        /// Noktalara bakan bölüm başı bakışı (Odakla'nın hesabı), kameranın şimdiki bakışı değişmeden.
        public Bakis OdakBakisi(params Vector3[] noktalar)
        {
            var once = BakisAl(); float g0 = gYaw, g1 = gPitch;
            Odakla(noktalar); var b = BakisAl();
            merkezYaw = once.merkezYaw; merkezPitch = once.merkezPitch; yaw = once.yaw; pitch = once.pitch; gYaw = g0; gPitch = g1;
            ZoomAyarla(once.zoom); zoomG = once.zoom; Uygula();
            return b;
        }

        /// Şimdiki merkez (gezinme sınırı) kalarak tek noktaya bakan açı: bölüm başı hedef vurgusu için.
        public Bakis NoktaBakisi(Vector3 nokta)
        {
            var d = nokta - transform.position; float yatay = new Vector2(d.x, d.z).magnitude;
            var b = BakisAl();
            b.yaw = merkezYaw + Mathf.Clamp(Mathf.DeltaAngle(merkezYaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), -yawAralik, yawAralik);
            b.pitch = Mathf.Clamp(Mathf.Atan2(-d.y, Mathf.Max(0.1f, yatay)) * Mathf.Rad2Deg, pitchAralik.x, pitchAralik.y);
            return b;
        }

        /// Açılış kaydı bakışı (KayitGeriSar, 2026-12-31; kullanıcı kararı "kamera kediyi döner ve hafif yaklaşır"): kayıt boyunca
        /// kadraj merkezi kaydın sahnesi, bakış verilen noktaya (kedi) döner, yakınlık verilen değere gelir. Her şey bant zamanından
        /// gelir (sarılınca da doğru yer); motor gecikmesi yumuşatır. Otomatik zoom yok kuralının tek istisnası: kayıt bitince kayıt
        /// oyuncunun yakınlığını geri yükler (ZoomAyarla + Don).
        public void KayitBak(float mYaw, float mPitch, Vector3 nokta, float zoom)
        {
            donTw.Stop();
            merkezYaw = mYaw; merkezPitch = mPitch;
            var b = NoktaBakisi(nokta); yaw = b.yaw; pitch = b.pitch;
            hizYaw = hizPitch = 0f; tutuluyor = false; gezinZaman = 0f;
            ZoomAyarla(zoom);
        }

        /// Bölüm başında kamerayı verilen noktaların ortasına çevirir (çocuk ile hedefi aynı karede gösterir); gezinme sınırı da oraya taşınır.
        public void Odakla(params Vector3[] noktalar)
        {
            if (noktalar == null || noktalar.Length == 0) return;
            donTw.Stop();
            Vector3 k = transform.position;
            // Ertelenen iş 1 (kullanıcı kararı 2026-12-21): açılış açısı çocuk + ilk hedefi BİRLİKTE ortalar: yatayda ve dikeyde
            // noktaların açı aralığının tam ortası (önceki birim vektör ortalaması + çocuğu kenardan %20 içeri itme hedefi kenara
            // atıyordu). Başlangıç yeri seçimi (BolumYoneticisi.BaslangicSec) çocukla hedefi dikey telefonun yatay görüşüne sığacak
            // açıda tutar; yine de sığmazsa (sabit başlangıç, uygun yer yok) çocuk kadrajda kalır, hedef kenara kayar.
            OdakAcisi(k, noktalar, out merkezYaw, out merkezPitch);
            // ilk nokta (çocuk) her durumda açılış kadrajının içinde kalır: en dar yaygın ekrana (9:19,5) göre kenardan pay bırakılarak.
            // Ölçü kamera uzayında (eğik bakışta dünya yaw farkı ekranda daha geniş görünür; eski dünya açısı ölçüsü Seviye 26'da
            // gereksiz itip hedefi dışarı atıyordu)
            {
                float oran = Mathf.Min(Screen.height > 0 ? Screen.width / (float)Screen.height : 0.5f, 9f / 19.5f);
                float yariV = bolumFov * 0.5f, yariH = Mathf.Atan(Mathf.Tan(yariV * Mathf.Deg2Rad) * oran) * Mathf.Rad2Deg;
                float payH = yariH * 0.8f, payV = yariV * 0.8f;
                for (int it = 0; it < 4; it++)
                {
                    var l = Quaternion.Inverse(Quaternion.Euler(merkezPitch, merkezYaw, 0f)) * (noktalar[0] - k); if (l.z <= 0.05f) break;
                    float ax = Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg, ay = Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg;
                    float tx = Mathf.Abs(ax) > payH ? ax - Mathf.Sign(ax) * payH : 0f, ty = Mathf.Abs(ay) > payV ? ay - Mathf.Sign(ay) * payV : 0f;
                    if (Mathf.Abs(tx) < 0.1f && Mathf.Abs(ty) < 0.1f) break;
                    merkezYaw += tx / Mathf.Max(0.3f, Mathf.Cos(merkezPitch * Mathf.Deg2Rad));
                    merkezPitch = Mathf.Clamp(merkezPitch - ty, pitchAralik.x + 4f, pitchAralik.y - 6f);
                }
            }
            DuvarPayi(noktalar);
            yaw = gYaw = merkezYaw; pitch = gPitch = merkezPitch; hizYaw = hizPitch = gHizYaw = gHizPitch = 0; gezinZaman = 0;
            ZoomAyarla(1f); zoomG = 1f;
            Uygula();
        }

        /// Yakın duvar payı (mobil test 3, Seviye 11: "sol duvar kadrajın solunu kaplıyor"). Kamera bir köşeye asılı; köşenin iki
        /// duvarı kameraya birkaç santim uzakta, bakış ona paralel yaklaşınca duvar ekranın bir kenarını boydan boya kaplar. Açılış
        /// bakışı, noktalar (çocuk, hedef, araç) kadrajdan kaçmadan (kenar payları 3°'nin ya da şimdikinin altına inmeden) yakın
        /// duvarın en az göründüğü yana çevrilir. Yalnız bölüm başında, 3 × 61 bakış × 171 ışın, fizik yok (duvarlar düzlem).
        void DuvarPayi(Vector3[] noktalar)
        {
            if (duvarSiniri == Vector4.zero || noktalar == null) return;
            float c0 = DuvarKaplama(merkezYaw, merkezPitch);
            if (c0 < 0.05f) return;
            var k = transform.position;
            var sinir = new float[noktalar.Length];
            for (int i = 0; i < noktalar.Length; i++) sinir[i] = Mathf.Min(3f, Marj(k, merkezYaw, merkezPitch, noktalar[i])) - 0.01f;
            float enIyi = c0, enYaw = merkezYaw, enPitch = merkezPitch;
            foreach (float dp in new[] { 0f, 4f, -4f })
                for (int o = -30; o <= 30; o++)
                {
                    float yw = merkezYaw + o, pt = Mathf.Clamp(merkezPitch + dp, pitchAralik.x + 4f, pitchAralik.y - 6f);
                    bool olur = true;
                    for (int i = 0; i < noktalar.Length && olur; i++) if (Marj(k, yw, pt, noktalar[i]) < sinir[i]) olur = false;
                    if (!olur) continue;
                    float c = DuvarKaplama(yw, pt) + (Mathf.Abs(o) + Mathf.Abs(dp)) * 0.002f; // az kaplama, az dönüş
                    if (c < enIyi) { enIyi = c; enYaw = yw; enPitch = pt; }
                }
            merkezYaw = enYaw; merkezPitch = enPitch;
        }

        /// Gerçek ekran kadrajında (zoom 1) kameraya 0,7 m'den yakın duvar düzlemlerinin kapladığı oran (0-1).
        /// İnceleme 2026-12-22 (DuvarPayi ek bulgu): duvarı DIŞARIDA tutmak için yatay açı gerçek ekran oranıyla ölçülür (en az 9:19,5);
        /// eskiden hep en dar oranla ölçülüyordu, 9:16 telefon ve iPad'de kenarda duvar şeridi kalabiliyordu. Noktaları kadrajda
        /// TUTMAK için (Odakla, Marj) en dar oran (Min) kalır.
        public float DuvarKaplama(float yw, float pt)
        {
            if (duvarSiniri == Vector4.zero) return 0f;
            var k = transform.position; var q = Quaternion.Euler(pt, yw, 0f);
            float oran = Mathf.Max(Screen.height > 0 ? Screen.width / (float)Screen.height : 9f / 19.5f, 9f / 19.5f);
            float tv = Mathf.Tan(bolumFov * 0.5f * Mathf.Deg2Rad), th = tv * oran;
            var s = duvarSiniri; int say = 0;
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 19; j++)
                {
                    var d = q * new Vector3(((i + 0.5f) / 9f * 2f - 1f) * th, ((j + 0.5f) / 19f * 2f - 1f) * tv, 1f);
                    float tz = d.y < -1e-4f ? k.y / -d.y : float.MaxValue, tw = float.MaxValue;
                    Duvar(k.x, d.x, s.x, k, d, s.z, s.w, true, ref tw); Duvar(k.x, d.x, s.y, k, d, s.z, s.w, true, ref tw);
                    Duvar(k.z, d.z, s.z, k, d, s.x, s.y, false, ref tw); Duvar(k.z, d.z, s.w, k, d, s.x, s.y, false, ref tw);
                    if (tw < tz) say++;
                }
            return say / 171f;
        }

        static void Duvar(float kb, float db, float duz, Vector3 k, Vector3 d, float a0, float a1, bool xDuvar, ref float tw)
        {
            if (Mathf.Abs(kb - duz) > 0.7f || Mathf.Abs(db) < 1e-4f) return;
            float t = (duz - kb) / db; if (t <= 0f || t >= tw) return;
            var p = k + d * t;
            if (p.y < 0f || p.y > 3f) return;
            float yan = xDuvar ? p.z : p.x; if (yan < a0 - 0.1f || yan > a1 + 0.1f) return;
            tw = t;
        }

        /// Noktaların açı aralığının ortası (yatay: en soldaki ile en sağdakinin ortası; dikey: en üst ile en altın ortası).
        void OdakAcisi(Vector3 k, Vector3[] noktalar, out float oYaw, out float oPitch)
        {
            float y0 = 0f, yMin = 0f, yMax = 0f, pMin = 0f, pMax = 0f;
            for (int i = 0; i < noktalar.Length; i++)
            {
                var d = noktalar[i] - k; float yatay = new Vector2(d.x, d.z).magnitude;
                float yw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, pt = Mathf.Atan2(-d.y, Mathf.Max(0.1f, yatay)) * Mathf.Rad2Deg;
                if (i == 0) { y0 = yw; pMin = pMax = pt; continue; }
                float dy = Mathf.DeltaAngle(y0, yw);
                yMin = Mathf.Min(yMin, dy); yMax = Mathf.Max(yMax, dy); pMin = Mathf.Min(pMin, pt); pMax = Mathf.Max(pMax, pt);
            }
            oYaw = y0 + (yMin + yMax) * 0.5f;
            oPitch = Mathf.Clamp((pMin + pMax) * 0.5f, pitchAralik.x + 4f, pitchAralik.y - 6f);
            // dik bakışta dünya açılarının ortası ekranın ortası değil (Seviye 26: 50° eğik bakışta kedi bir kenara kayıyordu):
            // kamera uzayındaki yatay/dikey açıların ortası sıfıra gelene dek birkaç adımda düzeltilir
            for (int it = 0; it < 4; it++)
            {
                var ters = Quaternion.Inverse(Quaternion.Euler(oPitch, oYaw, 0f));
                float xMin = 999f, xMax = -999f, zMin = 999f, zMax = -999f;
                foreach (var n in noktalar)
                {
                    var l = ters * (n - k); if (l.z <= 0.05f) return;
                    float ax = Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg, ay = Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg;
                    xMin = Mathf.Min(xMin, ax); xMax = Mathf.Max(xMax, ax); zMin = Mathf.Min(zMin, ay); zMax = Mathf.Max(zMax, ay);
                }
                float ox = (xMin + xMax) * 0.5f, oy = (zMin + zMax) * 0.5f;
                if (Mathf.Abs(ox) < 0.2f && Mathf.Abs(oy) < 0.2f) break;
                oYaw += ox / Mathf.Max(0.3f, Mathf.Cos(oPitch * Mathf.Deg2Rad));
                oPitch = Mathf.Clamp(oPitch - oy, pitchAralik.x + 4f, pitchAralik.y - 6f);
            }
        }

        /// Noktanın verilen bakışta kadraj kenarına uzaklığı (derece; yatay ve dikeyin küçüğü). Eksi: kadraj dışında.
        float Marj(Vector3 k, float yw, float pt, Vector3 p)
        {
            var l = Quaternion.Inverse(Quaternion.Euler(pt, yw, 0f)) * (p - k); if (l.z <= 0.05f) return -99f;
            float yariV = bolumFov * 0.5f, yariH = Mathf.Atan(Mathf.Tan(yariV * Mathf.Deg2Rad) * (9f / 19.5f)) * Mathf.Rad2Deg;
            return Mathf.Min(yariH - Mathf.Abs(Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg), yariV - Mathf.Abs(Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg));
        }

        /// Kamera uzayında nokta, verilen bakışta dikey telefon kadrajının (9:19,5, zoom 1) içinde, kenardan 'pay' derece içeride mi.
        bool KaredeMi(Vector3 k, float yw, float pt, Vector3 p, float pay)
        {
            var l = Quaternion.Inverse(Quaternion.Euler(pt, yw, 0f)) * (p - k); if (l.z <= 0.05f) return false;
            float yariV = bolumFov * 0.5f, yariH = Mathf.Atan(Mathf.Tan(yariV * Mathf.Deg2Rad) * (9f / 19.5f)) * Mathf.Rad2Deg;
            return Mathf.Abs(Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg) <= yariH - pay && Mathf.Abs(Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg) <= yariV - pay;
        }

        /// Bölüm başı kadrajı (merkez bakış, zoom 1) bu noktayı en dar yaygın dikey telefon karesinde (9:19,5), kenardan 'pay'
        /// derece içeride gösteriyor mu. Hedef bakışı kuralı (2026-12-26, Seviye 64) ilk hedefin açılış karesine sığıp sığmadığını
        /// buna sorar.
        public bool AcilisKaresinde(Vector3 p, float pay = 2f) => KaredeMi(transform.position, merkezYaw, merkezPitch, p, pay);

        /// Bölüm başı (Ertelenen iş 1 eki, dış level design incelemesi 2026-12-21): çocuk + ilk hedef birlikte ortalanır; ilk adımın
        /// aracı (oyuncunun ilk sürükleyeceği eşya) da sığıyorsa üçü birlikte ortalanır. Sığmıyorsa bakış, çocuk (ve kadrajdaysa hedef)
        /// kadrajdan çıkmadan araca doğru olabildiğince kaydırılır (araç kenara yaklaşır). Zoom değişmez. Dönüş: araç ilk karede mi.
        public bool OdaklaArac(Vector3 cocuk, Vector3 hedef, Vector3 arac, Vector3? nisan = null)
        {
            var k = transform.position;
            // nişan aletinin ilk hedefi (2026-12-26, Seviye 27 daldaki top): dördü birlikte sığıyorsa dördü ortalanır;
            // hortumla hedefi aynı karede görülmezse parmak hedefe sürüklenemez
            if (nisan.HasValue)
            {
                var n4 = new[] { cocuk, hedef, arac, nisan.Value };
                OdakAcisi(k, n4, out float y4, out float p4);
                bool sigar = true;
                foreach (var p in n4) if (!KaredeMi(k, y4, p4, p, 2f)) { sigar = false; break; }
                if (sigar) { Odakla(n4); return true; }
            }
            OdakAcisi(k, new[] { cocuk, hedef, arac }, out float y3, out float p3);
            if (KaredeMi(k, y3, p3, cocuk, 2f) && KaredeMi(k, y3, p3, hedef, 2f) && KaredeMi(k, y3, p3, arac, 2f)) { Odakla(cocuk, hedef, arac); return true; }
            Odakla(cocuk, hedef);
            // kaydırırken çocuk ve hedef kenardan 5° içeride (zaten daha kenardaysa bulunduğu kadar) kalır; dışarıdaki hedef daha da uzaklaşmaz
            float mC = Mathf.Min(5f, Marj(k, merkezYaw, merkezPitch, cocuk)), mH = Mathf.Min(5f, Marj(k, merkezYaw, merkezPitch, hedef));
            var d = arac - k; float yatay = new Vector2(d.x, d.z).magnitude;
            float aYaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, aPitch = Mathf.Atan2(-d.y, Mathf.Max(0.1f, yatay)) * Mathf.Rad2Deg;
            float bYaw = merkezYaw, bPitch = merkezPitch;
            for (int i = 10; i >= 1; i--)
            {
                float f = i / 10f;
                float yw = bYaw + Mathf.DeltaAngle(bYaw, aYaw) * f, pt = Mathf.Clamp(bPitch + (aPitch - bPitch) * f, pitchAralik.x + 4f, pitchAralik.y - 6f);
                if (Marj(k, yw, pt, cocuk) < mC - 0.01f || Marj(k, yw, pt, hedef) < mH - 0.01f) continue;
                merkezYaw = yw; merkezPitch = pt;
                yaw = gYaw = merkezYaw; pitch = gPitch = merkezPitch; Uygula();
                break;
            }
            if (KaredeMi(k, merkezYaw, merkezPitch, arac, 0f)) DuvarPayi(new[] { cocuk, hedef, arac }); // araca kayınca duvar yeniden girmesin
            yaw = gYaw = merkezYaw; pitch = gPitch = merkezPitch; Uygula();
            return KaredeMi(k, merkezYaw, merkezPitch, arac, 0f);
        }

        /// Bölüm başı yer seçimi için (Ertelenen iş 1, 2026-12-21): kamera bu konumdayken Odakla(a, b) yapılsa ikisi de en dar
        /// yaygın dikey telefonda (9:19,5, zoom 1) kadrajın içinde, kenardan 'pay' derece içeride kalır mı? Kuşbakışı denetiminin
        /// "ilk karede" ölçüsüyle aynı (kamera uzayında yatay/dikey açı).
        public bool AcilistaSigar(Vector3 a, Vector3 b, float pay = 3f)
        {
            var k = transform.position; var n = new[] { a, b };
            OdakAcisi(k, n, out float yw, out float pt);
            var r = Quaternion.Inverse(Quaternion.Euler(pt, yw, 0f));
            float yariV = bolumFov * 0.5f, yariH = Mathf.Atan(Mathf.Tan(yariV * Mathf.Deg2Rad) * (9f / 19.5f)) * Mathf.Rad2Deg;
            foreach (var p in n)
            {
                var l = r * (p - k); if (l.z <= 0.05f) return false;
                if (Mathf.Abs(Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg) > yariH - pay || Mathf.Abs(Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg) > yariV - pay) return false;
            }
            return true;
        }

        /// Odak açısına (merkez) döner: ani ise hemen, değilse motor gecikmesiyle yumuşakça çevrilir.
        /// Ana ekrandaki gezinmeden bölüme geçerken kullanılır (kamera gezindiği yerde kalmasın).
        public void MerkezeDon(bool ani = false)
        {
            yaw = merkezYaw; pitch = merkezPitch; hizYaw = hizPitch = 0; gezinZaman = 0; tutuluyor = false;
            if (!ani) return;
            gYaw = yaw; gPitch = pitch; gHizYaw = gHizPitch = 0; gYatma = 0;
            Uygula();
        }

        /// Bölüm girişi (Revize 4b, madde 7): kamera merkeze anında oturur, ama görüntü biraz daha geniş görüş açısından ve
        /// hafif yukarı/yandan bakarak ~0,5 sn'de içeri süzülür (yükleme ekranı açılırken, parazitle birlikte). Oyuncunun
        /// yakınlaştırması (Zoom) değişmez; yalnız açı ve görüş açısının kendiliğinden geri dönen payı. Efekt azaltılmışsa daha az.
        public void IceriSuzul(float sure = 0.5f)
        {
            MerkezeDon(true);
            fov = kontrol ? bolumFov : anaFov; // görüş açısı hedefine hemen (yavaş geçiş yerine süzülme taşır)
            bool az = Ayarlar.EfektAzalt;
            suzulYaw = az ? 1.5f : 4f; suzulPitch = az ? -1.5f : -5f; suzulFov = az ? 4f : 12f;
            suzulTw.Stop(); suzul = 1f; Uygula();
            suzulTw = Tween.Custom(this, 1f, 0f, az ? sure * 0.7f : sure, (k, v) => k.suzul = v, Ease.OutCubic, useUnscaledTime: true);
        }
        float suzul, suzulYaw, suzulPitch, suzulFov; Tween suzulTw;

        /// Yakın görünüm (2026-12-13, keşif katmanı): kamerayı bir noktaya çevirip yakınlaştırır (sigorta kutusu, not, tuş takımı).
        /// Oyuncu elle çevirmiş sayılır: çocuk takibi bir süre karışmaz.
        /// ekBekleme: çocuk takibi normal elle beklemesinin üstüne bu kadar daha karışmaz (çekmeceden çıkan eşyaya bakılırken).
        public void YakinBak(Vector3 nokta, float zoom = 2f, float ekBekleme = 0f)
        {
            var d = nokta - transform.position; float yatay = new Vector2(d.x, d.z).magnitude;
            yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            pitch = Mathf.Clamp(Mathf.Atan2(-d.y, Mathf.Max(0.1f, yatay)) * Mathf.Rad2Deg, pitchAralik.x, pitchAralik.y);
            hizYaw = hizPitch = 0; tutuluyor = false; sonElle = Time.unscaledTime + ekBekleme;
            OtoOdakAyarla(nokta, elleBekleme + ekBekleme); // kendiliğinden dönüş: arada kalan duvar/mobilya saydamlaşır
            // otomatik kamera yalnız döner, asla yakınlaştırmaz/uzaklaştırmaz (kullanıcı kuralı 2026-12-13): zoom oyuncunun
            // elinde; zoom parametresi eski çağrılar için durur, kullanılmaz
        }

        /// Uzaktan etki (mobil test 3, 2026-12-22; kullanıcı: "pil takılıp kumanda kullanılınca kamera televizyona dönsün, açıldığı
        /// görülsün, sonra geri gelsin"). Etki noktası kadrajda değilse kamera ona döner, 'bekle' sn (gerçek saat) sonra önceki bakışa
        /// geri döner; oyuncu bu arada kamerayı elle çevirirse geri dönüş yapılmaz. Nokta zaten kadrajdaysa kamera kıpırdamaz.
        /// Yalnız döner (otomatik zoom yok kuralı). Dönüş: kamera döndü mü (etkiyi göstermek için gecikmeli başlatmak isteyen için).
        public bool UzakEtkiGoster(Vector3 nokta, float bekle = 1.5f)
        {
            if (!kontrol || sonucOdak) return false;
            if (KaredeMi(transform.position, yaw, pitch, nokta, 4f)) return false;
            float eskiYaw = yaw, eskiPitch = pitch;
            YakinBak(nokta, Zoom, bekle + 1f);
            OtoOdakAyarla(nokta, bekle + 0.4f);
            float isaret = sonElle;
            uzakTw.Stop();
            uzakTw = Tween.Delay(this, bekle, k =>
            {
                if (k.sonElle != isaret || k.tutuluyor || k.sonucOdak) return; // oyuncu kamerayı aldı: bıraktığı yerde kalır
                k.yaw = eskiYaw; k.pitch = eskiPitch; k.hizYaw = k.hizPitch = 0f; k.sonElle = Time.unscaledTime;
            }, useUnscaledTime: true);
            return true;
        }
        Tween uzakTw;

        /// Sonuç anında çocuk yerine kadraja alınacak kişi (anne geliyor: kapıdan giren anne). Null: çocuk. IkinciOdak ile verilir.
        [System.NonSerialized] public Transform sonucIkinci;
        Vector3 ikinciVaris; bool ikinciVarisVar;

        /// Sonuç anında kadraja alınacak kişiyi verir (anne gelişi). varis: kişinin odada duracağı yer (saydamlaştırma ve açı seçimi
        /// buna göre: kişi kapının ardındaki koridordayken kapı duvarı saydamlaşıp sahne hilesi görünmesin). İki kamerası olan
        /// bölümde varış yeri şimdiki kameradan duvar ardında kalıyorsa öbür kameraya geçilir (KameraDegistirici.OdagaGoreSec).
        public void IkinciOdak(Transform kisi, Vector3 varis)
        {
            sonucIkinci = kisi; ikinciVaris = varis; ikinciVarisVar = kisi != null;
            if (kisi != null && KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.OdagaGoreSec(varis + Vector3.up * 1.1f);
        }

        // ---- otomatik kamera odağı (TestFlight 1.0.0 (32) bulgusu, 2026-12-27, Seviye 23 KAM 2) ----
        // Kamera kendiliğinden bir yere döndüğünde (anne gelişi, uzaktan etki, yakın bakış) Saydamlastirici kamera ile o odak arasını
        // saydamlaştırır. Süreli odaklar (uzaktan etki, yakın bakış) gerçek saatle biter; anne odağı sonuç anı boyunca sürer.
        Vector3 otoNokta; float otoBitis = -1f;
        void OtoOdakAyarla(Vector3 nokta, float sure) { otoNokta = nokta; otoBitis = Time.unscaledTime + Mathf.Max(0.5f, sure); }

        /// Şu an süren otomatik odak: p nokta (kişide ayak yeri), sahip odağın kendisi (saydamlaşmaz), kisi: boylu boyunca bir kişi mi.
        public bool OtoOdak(out Vector3 p, out Transform sahip, out bool kisi)
        {
            p = default; sahip = null; kisi = false;
            if (!kontrol) return false;
            if (sonucOdak && sonucIkinci != null)
            {
                sahip = sonucIkinci; kisi = true;
                p = ikinciVarisVar ? ikinciVaris : sonucIkinci.position;
                return true;
            }
            if (Time.unscaledTime < otoBitis) { p = otoNokta; return true; }
            return false;
        }

        /// Sonuç anında çocuğu ortalar (başarı/kaza); bölüm başı/sonunda kapatılır.
        public void SonucOdak(bool ac)
        {
            sonucOdak = ac; if (!ac) { sonucIkinci = null; ikinciVarisVar = false; otoBitis = -1f; }
            if (ac && KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.CocugaGec(); // iki oda (A3b): çocuk öbür odadaysa oraya geç
            if (ac) { tutuluyor = false; hizYaw = hizPitch = 0; } // zoom'a dokunmaz (otomatik zoom yok)
        }

        /// Çocuk kadrajın kenarına yaklaştıysa (ya da sonuç anıysa) istenen açıyı ona doğru kaydırır.
        /// Kullanıcı kararı 2026-12-15: kamera çocuğa KENDİLİĞİNDEN dönmez (çocuk kadraj dışındaysa ekranın üstünde sayaç ve yön
        /// oku çıkar, bkz. KadrajDisi). Yalnız sonuç anında (başarı/kaza) çocuğa, oyuncunun sürdüğü şeyde (robot süpürge) ona döner.
        /// Bölüm başı takibi (Revize 6, kullanıcı bulgusu 2026-12-20: "her bölüm başladığında çocuk hareket ediyor, kamera çocuğu
        /// takip edemeden kadrajdan çıkıyor"). Oyun başlayınca (plan anı bittikten sonra) çocuk ilk hedefine giderken kamera onu
        /// birkaç saniye sıkı tutar: çocuk durunca ya da süre dolunca, oyuncu kamerayı elle çevirince ya da eşya tutunca biter.
        /// Yalnız döner; yakınlaştırma (Zoom) değişmez (otomatik kamera zoom değiştirmez kuralı).
        public void BaslangicTakip(float sure = 10f)
        {
            basTakipBitis = Time.unscaledTime + sure; basTakipBas = Time.unscaledTime; basDurgun = 0f; basYurudu = false;
        }
        public void BaslangicTakipKapat() => basTakipBitis = -1f;
        float basTakipBitis = -1f, basTakipBas, basDurgun; bool basYurudu;
        bool BaslangicTakipte(float dt)
        {
            if (basTakipBitis < 0f) return false;
            float t = Time.unscaledTime;
            // oyuncu elle çevirdi / eşya tuttu: kamera onun; bölüm başı takibi biter
            if (t > basTakipBitis || tutuluyor || esyaTutuluyor || sonElle > basTakipBas || takip == null || !kontrol) { basTakipBitis = -1f; return false; }
            // çocuk yürüdükten sonra durdu (ilk hedefine vardı): kısa bir süre sonra biter. Yola çıkmadan önceki duraksama
            // (düşünme balonu) sayılmaz; hiç yürümezse süre dolunca biter.
            if (takip.Yuruyor) { basYurudu = true; basDurgun = 0f; } else basDurgun += dt;
            if (basYurudu && basDurgun > 0.6f) { basTakipBitis = -1f; return false; }
            return suzul < 0.05f; // giriş süzülmesi (Revize 4b) sürerken karışmaz
        }

        void Takip(float dt)
        {
            bool basTakip = surulen == null && !sonucOdak && BaslangicTakipte(dt);
            Transform hedefT = surulen != null ? surulen : (sonucOdak || basTakip) && takip != null ? takip.transform : null;
            if (hedefT == null || !kontrol || tutuluyor) return;
            // sürülen eşya (robot süpürge) joystick'le sürülürken parmak ekranda: bu "eşya tutma" sayılmaz, takip beklemez
            // (kullanıcı 2026-12-15: "kamera takipte geç kalıyor" — sürüş boyunca takip hiç başlamıyordu)
            if (surulen == null && esyaTutuluyor && !sonucOdak) { sonElle = Time.unscaledTime; return; } // bırakınca da elle beklemesi kadar karışmaz
            if (surulen == null && !sonucOdak && !basTakip && Time.unscaledTime - sonElle < elleBekleme) return;
            var p = hedefT.position + Vector3.up * (surulen != null ? 0.15f : 0.7f);
            if (sonucOdak && surulen == null && sonucIkinci != null) p = sonucIkinci.position + Vector3.up * 1.15f; // o an olayın sahibi o (dar dikey kadrajda ikisi sığmaz)
            var d = p - transform.position;
            float yatay = new Vector2(d.x, d.z).magnitude;
            float tYaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            float tPitch = Mathf.Atan2(-d.y, Mathf.Max(0.1f, yatay)) * Mathf.Rad2Deg;
            float dYaw = Mathf.DeltaAngle(yaw, tYaw), dPitch = tPitch - pitch;
            // görüşün yarı açıları (yakınlaştırma dahil)
            float z = Mathf.Max(1f, zoomG);
            float yariV = Mathf.Atan(Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad) / z) * Mathf.Rad2Deg;
            // dikey telefon oranından geniş sayılmaz (editörün yatay Oyun penceresi takibi gevşetmesin; Odakla ile aynı)
            float yariH = Mathf.Atan(Mathf.Tan(yariV * Mathf.Deg2Rad) * Mathf.Min(Screen.width / (float)Mathf.Max(1, Screen.height), 9f / 19.5f)) * Mathf.Rad2Deg;
            // sürülen eşya (robot süpürge) kadrajın ortasına yakın tutulur: kenara varmadan, merkezden %25 sapınca takip başlar (kullanıcı 2026-12-15)
            // bölüm başı takibinde çocuk kadrajın orta bölgesinde tutulur (koşan çocuk kenara varmadan kamera döner)
            float pay = sonucOdak ? 0f : surulen != null ? surulenPayi : basTakip ? 0.35f : takipPayi;
            float payH = yariH * pay, payV = yariV * pay;
            float k = 1f - Mathf.Exp(-(sonucOdak ? 2.5f : surulen != null || basTakip ? 7f : 4f) * dt);
            if (Mathf.Abs(dYaw) > payH) yaw += (dYaw - Mathf.Sign(dYaw) * payH) * k;
            if (Mathf.Abs(dPitch) > payV) pitch += (dPitch - Mathf.Sign(dPitch) * payV) * k;
            pitch = Mathf.Clamp(pitch, pitchAralik.x, pitchAralik.y);
            hizYaw = hizPitch = 0;
        }

        static float Orta(Vector2 a) => (a.x + a.y) / 2f;
        static float Direnc(float sapma, float aralik, float yon)
        {
            float tasma = Mathf.Abs(sapma) - aralik;
            if (tasma <= 0 || Mathf.Sign(sapma) != Mathf.Sign(yon)) return 1f;
            return 1f / (1f + tasma * 0.35f);
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime; // ağır çekimde de kamera normal hızda döner
            hizGenisG = Mathf.Abs(hizGenisG - hizGenislet) < 0.0005f ? hizGenislet : Mathf.Lerp(hizGenisG, hizGenislet, 1f - Mathf.Exp(-3f * dt));
            if (gezin && !kontrol)
            {
                gezinZaman += dt;
                float hedefYaw = merkezYaw + Mathf.Sin(gezinZaman * 0.18f) * yawAralik * 0.45f;
                yaw = Mathf.Lerp(yaw, hedefYaw, 1f - Mathf.Exp(-1.5f * dt));
                pitch = Mathf.Lerp(pitch, merkezPitch, 1f - Mathf.Exp(-1.5f * dt));
            }
            else if (!tutuluyor)
            {
                // kayma + sınıra yaylanma
                yaw += hizYaw * dt; pitch += hizPitch * dt;
                float sur = Mathf.Exp(-5f * dt); hizYaw *= sur; hizPitch *= sur;
                // bölüm başı takibinde sınır 10° esner: hedefi köşede olan çocuk (Seviye 13 dış kapı) kadrajın kenarından taşmasın
                float esnek = basTakipBitis > 0f ? 10f : 0f;
                float yMin = merkezYaw - yawAralik - esnek, yMax = merkezYaw + yawAralik + esnek;
                if (yaw < yMin || yaw > yMax) { yaw = Mathf.Lerp(yaw, Mathf.Clamp(yaw, yMin, yMax), 1f - Mathf.Exp(-10f * dt)); hizYaw *= 0.5f; }
                if (pitch < pitchAralik.x || pitch > pitchAralik.y) { pitch = Mathf.Lerp(pitch, Mathf.Clamp(pitch, pitchAralik.x, pitchAralik.y), 1f - Mathf.Exp(-10f * dt)); hizPitch *= 0.5f; }
            }
            Takip(dt);
            fov = Mathf.Lerp(fov, kontrol ? bolumFov : anaFov, 1f - Mathf.Exp(-3f * dt));
            zoomG = Mathf.Lerp(zoomG, kontrol ? Zoom : 1f, 1f - Mathf.Exp(-10f * dt));
            // motor gecikmesi: istenen açıya yumuşak yetişme (başlarken ivmelenir, varırken yavaşlar)
            float gc = gecikme * (surulen != null || basTakipBitis > 0f ? 0.5f : esyaTutuluyor ? esyaGecikmeCarpani : tutuluyor ? parmakGecikmeCarpani : 1f); // sürülen eşyada motor çabuk yetişir
            gYaw = Mathf.SmoothDampAngle(gYaw, yaw, ref gHizYaw, gc, Mathf.Infinity, dt);
            gPitch = Mathf.SmoothDampAngle(gPitch, pitch, ref gHizPitch, gc, Mathf.Infinity, dt);
            gYatma = Mathf.Lerp(gYatma, Mathf.Clamp(-gHizYaw * yatma, -2.5f, 2.5f), 1f - Mathf.Exp(-6f * dt));
            Uygula();
        }

        void Uygula()
        {
            if (cm == null) return;
            cm.transform.rotation = Quaternion.Euler(gPitch + suzulPitch * suzul + sars.x, gYaw + suzulYaw * suzul + sars.y, gYatma);
            // yakınlaştırma: görüş açısının tanjantı zoom'a bölünür (2x = yarı genişlik)
            float z = Mathf.Max(1f, zoomG) * anlik / Mathf.Max(0.5f, hizGenisG), f = fov + suzulFov * suzul;
            var l = cm.Lens; l.FieldOfView = 2f * Mathf.Atan(Mathf.Tan(f * 0.5f * Mathf.Deg2Rad) / z) * Mathf.Rad2Deg; cm.Lens = l;
        }
    }
}
