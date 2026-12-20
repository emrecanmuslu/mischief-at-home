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

        public void Surukle(Vector2 deltaPiksel)
        {
            if (!kontrol) return;
            tutuluyor = true; sonElle = Time.unscaledTime;
            float k = UnityEngine.InputSystem.Pointer.current is UnityEngine.InputSystem.Touchscreen && Screen.dpi > 1f
                ? cmBasinaDerece * 2.54f / Screen.dpi : hassasiyet / Mathf.Max(1, Screen.width);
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
            merkezYaw = b.merkezYaw; merkezPitch = b.merkezPitch;
            yaw = gYaw = b.yaw; pitch = gPitch = b.pitch; hizYaw = hizPitch = gHizYaw = gHizPitch = 0; gezinZaman = 0; tutuluyor = false;
            ZoomAyarla(b.zoom); zoomG = b.zoom;
            Uygula();
        }

        /// Bölüm başında kamerayı verilen noktaların ortasına çevirir (çocuk ile hedefi aynı karede gösterir); gezinme sınırı da oraya taşınır.
        public void Odakla(params Vector3[] noktalar)
        {
            if (noktalar == null || noktalar.Length == 0) return;
            Vector3 k = transform.position; float sx = 0, sz = 0, sp = 0;
            foreach (var n in noktalar)
            {
                var d = n - k; float yatay = new Vector2(d.x, d.z).magnitude;
                var y = new Vector2(d.x, d.z).normalized; sx += y.x; sz += y.y;
                sp += Mathf.Atan2(-d.y, Mathf.Max(0.1f, yatay)) * Mathf.Rad2Deg;
            }
            merkezYaw = Mathf.Atan2(sx, sz) * Mathf.Rad2Deg;
            merkezPitch = Mathf.Clamp(sp / noktalar.Length, pitchAralik.x + 4f, pitchAralik.y - 6f);
            yaw = gYaw = merkezYaw; pitch = gPitch = merkezPitch; hizYaw = hizPitch = gHizYaw = gHizPitch = 0; gezinZaman = 0;
            ZoomAyarla(1f); zoomG = 1f;
            Uygula();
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
            // otomatik kamera yalnız döner, asla yakınlaştırmaz/uzaklaştırmaz (kullanıcı kuralı 2026-12-13): zoom oyuncunun
            // elinde; zoom parametresi eski çağrılar için durur, kullanılmaz
        }

        /// Sonuç anında çocuk yerine kadraja alınacak kişi (anne geliyor: kapıdan giren anne). Null: çocuk.
        [System.NonSerialized] public Transform sonucIkinci;

        /// Sonuç anında çocuğu ortalar (başarı/kaza); bölüm başı/sonunda kapatılır.
        public void SonucOdak(bool ac)
        {
            sonucOdak = ac; if (!ac) sonucIkinci = null;
            if (ac) { tutuluyor = false; hizYaw = hizPitch = 0; } // zoom'a dokunmaz (otomatik zoom yok)
        }

        /// Çocuk kadrajın kenarına yaklaştıysa (ya da sonuç anıysa) istenen açıyı ona doğru kaydırır.
        /// Kullanıcı kararı 2026-12-15: kamera çocuğa KENDİLİĞİNDEN dönmez (çocuk kadraj dışındaysa ekranın üstünde sayaç ve yön
        /// oku çıkar, bkz. KadrajDisi). Yalnız sonuç anında (başarı/kaza) çocuğa, oyuncunun sürdüğü şeyde (robot süpürge) ona döner.
        void Takip(float dt)
        {
            Transform hedefT = surulen != null ? surulen : sonucOdak && takip != null ? takip.transform : null;
            if (hedefT == null || !kontrol || tutuluyor) return;
            // sürülen eşya (robot süpürge) joystick'le sürülürken parmak ekranda: bu "eşya tutma" sayılmaz, takip beklemez
            // (kullanıcı 2026-12-15: "kamera takipte geç kalıyor" — sürüş boyunca takip hiç başlamıyordu)
            if (surulen == null && esyaTutuluyor && !sonucOdak) { sonElle = Time.unscaledTime; return; } // bırakınca da elle beklemesi kadar karışmaz
            if (surulen == null && !sonucOdak && Time.unscaledTime - sonElle < elleBekleme) return;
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
            float yariH = Mathf.Atan(Mathf.Tan(yariV * Mathf.Deg2Rad) * (Screen.width / (float)Mathf.Max(1, Screen.height))) * Mathf.Rad2Deg;
            // sürülen eşya (robot süpürge) kadrajın ortasına yakın tutulur: kenara varmadan, merkezden %25 sapınca takip başlar (kullanıcı 2026-12-15)
            float pay = sonucOdak ? 0f : surulen != null ? surulenPayi : takipPayi;
            float payH = yariH * pay, payV = yariV * pay;
            float k = 1f - Mathf.Exp(-(sonucOdak ? 2.5f : surulen != null ? 7f : 4f) * dt);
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
                float yMin = merkezYaw - yawAralik, yMax = merkezYaw + yawAralik;
                if (yaw < yMin || yaw > yMax) { yaw = Mathf.Lerp(yaw, Mathf.Clamp(yaw, yMin, yMax), 1f - Mathf.Exp(-10f * dt)); hizYaw *= 0.5f; }
                if (pitch < pitchAralik.x || pitch > pitchAralik.y) { pitch = Mathf.Lerp(pitch, Mathf.Clamp(pitch, pitchAralik.x, pitchAralik.y), 1f - Mathf.Exp(-10f * dt)); hizPitch *= 0.5f; }
            }
            Takip(dt);
            fov = Mathf.Lerp(fov, kontrol ? bolumFov : anaFov, 1f - Mathf.Exp(-3f * dt));
            zoomG = Mathf.Lerp(zoomG, kontrol ? Zoom : 1f, 1f - Mathf.Exp(-10f * dt));
            // motor gecikmesi: istenen açıya yumuşak yetişme (başlarken ivmelenir, varırken yavaşlar)
            float gc = gecikme * (surulen != null ? 0.5f : esyaTutuluyor ? esyaGecikmeCarpani : tutuluyor ? parmakGecikmeCarpani : 1f); // sürülen eşyada motor çabuk yetişir
            gYaw = Mathf.SmoothDampAngle(gYaw, yaw, ref gHizYaw, gc, Mathf.Infinity, dt);
            gPitch = Mathf.SmoothDampAngle(gPitch, pitch, ref gHizPitch, gc, Mathf.Infinity, dt);
            gYatma = Mathf.Lerp(gYatma, Mathf.Clamp(-gHizYaw * yatma, -2.5f, 2.5f), 1f - Mathf.Exp(-6f * dt));
            Uygula();
        }

        void Uygula()
        {
            if (cm == null) return;
            cm.transform.rotation = Quaternion.Euler(gPitch + suzulPitch * suzul, gYaw + suzulYaw * suzul, gYatma);
            // yakınlaştırma: görüş açısının tanjantı zoom'a bölünür (2x = yarı genişlik)
            float z = Mathf.Max(1f, zoomG) * anlik, f = fov + suzulFov * suzul;
            var l = cm.Lens; l.FieldOfView = 2f * Mathf.Atan(Mathf.Tan(f * 0.5f * Mathf.Deg2Rad) / z) * Mathf.Rad2Deg; cm.Lens = l;
        }
    }
}
