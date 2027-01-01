using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Gerçek fizikli, parmakla tutulan eşya (vazo, küp, top, balon).
    /// Tutarken: yerçekimi kapanır, eşya parmağın altındaki yüzeyin üstüne hızla çekilir (yüzey takibi);
    /// fizikle hareket ettiği için yoldaki eşyaları iter, duvardan geçmez. Altındaki iz gölgesi düşeceği yeri gösterir.
    /// Bırakınca: gerçekten düşer; parmağın hızı eşyaya geçer (fırlatma); kısa dokunuş hoplatır.
    /// Nokta yuvanın (raf) üstünde bırakılırsa hafifçe ortalanıp iner. Durunca bulunduğu yuvaya "Konuldu" yayınlanır.
    /// Kırılgan eşya sert çarpınca kırılır ("Kirildi").
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class SurukleEsya : Etkilesimli, ISuruklenir
    {
        public Camera kamera;
        [Tooltip("Tutarken yüzeyden ne kadar kalkık durur (metre)")]
        public float kaldirma = 0.12f;
        [Tooltip("Eşyanın yarıçapı ve boyu (duvar önünde asılı kalırken)")]
        public float yaricap = 0.24f, boy = 0.8f;
        [Tooltip("Oda sınırı (iç duvar yüzeyleri, metre): x en az/en çok, z en az/en çok")]
        public Vector4 odaSiniri = new(-2.5f, 2.5f, -2.5f, 2.5f);
        public LayerMask yuzeyKatmani = ~0;
        [Tooltip("İz gölgesinin boyu (metre)")]
        public float izBoyu = 0.8f;

        [Header("Fizik")]
        [Tooltip("1 = normal; balon gibi hafif eşyada küçük, eksi değer yükselir")]
        public float yercekimi = 1f;
        [Tooltip("Fırlatma hızının üst sınırı (metre/sn)")]
        public float enCokFirlatma = 9f;
        [Tooltip("Kısa dokunuşta hoplama hızı (metre/sn)")]
        public float hoplama = 2.6f;
        [Tooltip("Başta yerinde sabit (fizik uyur): mobilyaya yaslanık duran minder/yastık başta itilip kaymasın; tutulunca serbest")]
        public bool yerindeSabit;
        [Tooltip("Sert çarpınca kırılır")]
        public bool kirilgan;
        [Tooltip("Kırılma için çarpma hızı (metre/sn)")]
        public float kirilmaHizi = 3.6f;
        [Tooltip("Kırılınca saçılan parçaların rengi")]
        public Color parcaRengi = new(0.30f, 0.56f, 0.88f);

        /// Hediye olarak çocuğa verilince ne yapar (ortak çocuk eylemleri, 2026-12-28): giyilir (gözlük, şapka, maske) başına/yüzüne
        /// takar, yiyecek (elma, kurabiye) yer, kumanda televizyonu açıp izler, oyuncak kucaklar. Otomatik: modelin adından çıkar.
        public enum HediyeTuru { Otomatik, Oyuncak, Giyilir, Yiyecek, Kumanda }
        [Tooltip("Çocuğa verilince: Otomatik = addan (Gozlugu/Sapka/Maske giyilir, Elma/Kurabiye yenir, Kumanda TV açar), yoksa oyuncak")]
        public HediyeTuru hediyeTuru;

        /// Hediyenin gerçek türü (Otomatik ise prefab adından; seviyeye özel kod yok).
        public HediyeTuru HediyeTur
        {
            get
            {
                if (hediyeTuru != HediyeTuru.Otomatik) return hediyeTuru;
                var n = name;
                if (n.Contains("Gozlu") || n.Contains("Sapka") || n.Contains("Maske") || n.Contains("Terlik")) return HediyeTuru.Giyilir;
                if (n.Contains("Kumanda")) return HediyeTuru.Kumanda;
                if ((n.Contains("Elma") || n.Contains("Kurabiye") || n.Contains("Muz") || n.Contains("Kek")) && !n.Contains("Kutu") && !n.Contains("Tepsi")) return HediyeTuru.Yiyecek;
                return HediyeTuru.Oyuncak;
            }
        }

        /// Bölüm oynanırken açık.
        public bool Suruklenebilir { get => acik && !kilitli && !sabit && !kirik && (bulundugu == null || !bulundugu.kalici); set => acik = value; }
        /// Oyuncu bir eşyayı bıraktı (ağır çekim bunu dinler).
        public static event System.Action<SurukleEsya> Birakildi;

        /// Sahnedeki etkin eşyalar (parmak mıknatısı en yakını buradan seçer; Find yok).
        public static readonly System.Collections.Generic.List<SurukleEsya> Etkinler = new();
        protected override void OnEnable() { base.OnEnable(); Etkinler.Add(this); }
        protected override void OnDisable() { base.OnDisable(); Etkinler.Remove(this); }

        /// Parmağın tuttuğu nokta (ekranda eşyanın ortası): taban + boyun yarısı.
        public Vector3 TutmaNoktasi => transform.position + Vector3.up * boy * 0.5f;
        /// Kapalı kutunun içinde: kutu açılınca serbest kalır.
        [System.NonSerialized] public bool kilitli;
        [Tooltip("Yere serili (halı, kilim, paspas): bölümün görevinde adı geçmiyorsa oyuncu taşıyamaz (2026-12-15: oyuncunun önüne çıkıp engel oluyordu)")]
        public bool serme;
        /// Bu bölümde taşınamaz (serme ve görevde yok).
        [System.NonSerialized] public bool sabit;
        public Yuva Bulundugu => bulundugu;
        public Rigidbody Govde => rb;
        public bool Tutuluyor => tutuluyor;
        /// Dik (dinlenme) duruşu: tutulurken gövde buna döner, bırakılınca bununla oturur (saç kurutma ağzını taşındığı yöne çevirir).
        public Quaternion DikAci { get => dikAci; set => dikAci = value; }

        /// Çocuğun (1,05 m, uzanınca ~1,25 m) eşya alabildiği en yüksek yüzey (metre).
        public const float YetismeYuksekligi = 1.2f;
        const int TutulanKatman = 2; // Ignore Raycast: tutulan eşya ışınları kesmesin ama çarpışsın
        Rigidbody rb; Collider[] carpistiricilar; int[] katmanlar;
        bool acik, tutuluyor, yerlesmeBekle, kirik; Yuva bulundugu;
        Vector3 hedef, parmakHizi, oncekiHedef; Quaternion dikAci;
        float tutmaBaslangic, durgunSure, birakmaGecikme, korumaSure; Vector2 basEkran; float enUzak;
        bool cocukUstunde, kollariBizActi; Vector3 verNokta; Cocuk cocukRef;
        Transform iz; Vector3 izOlcek; Tween vurguTw; Sequence oturma; Vector3 basOlcek; float takilma; Vector3 oncekiKonum;
        /// Bölüm kurulumunda yerleşim ölçeği verildi: geri dönülen ilk ölçek budur.
        public void OlcekYenile() => basOlcek = transform.localScale;
        /// Yuvaya oturma animasyonu durur, eşya yerinde sabit kalır (yuva sahibi eşyayı kendisi yerleştirecekse: SuKaldirma yan gider).
        public void OturmaDurdur() { oturma.Stop(); rb.isKinematic = true; }
        System.Action kirilinca;

        // ---- görsel kalkış (2026-12-15): tutulurken çarpıştırıcı yüzeye yakın kalır, yalnız görüntü (çarpıştırıcısız ağ çocukları) kalkar
        Vector2 ekranOfset;
        float FizikKalkis => Mathf.Min(kaldirma, 0.03f);
        float GorselHedef => kaldirma * 0.6f + 0.02f - FizikKalkis; // görsel kalkış ılımlı (2026-12-15: eşya parmaktan uzak görünüyordu)
        Transform[] gorseller; Vector3[] gorselYer; float gorselKalkis;

        void GorselBul()
        {
            var l = new System.Collections.Generic.List<Transform>();
            foreach (Transform c in transform)
                if (c.GetComponentInChildren<Renderer>(true) != null && c.GetComponentInChildren<Collider>(true) == null) l.Add(c);
            gorseller = l.ToArray(); gorselYer = new Vector3[gorseller.Length];
            for (int i = 0; i < gorseller.Length; i++) gorselYer[i] = gorseller[i].localPosition;
        }

        void LateUpdate()
        {
            float h = tutuluyor ? GorselHedef : 0f;
            if (Mathf.Approximately(gorselKalkis, h)) return;
            gorselKalkis = Mathf.MoveTowards(gorselKalkis, h, Time.unscaledDeltaTime * 1.2f);
            var yerel = transform.InverseTransformVector(Vector3.up * gorselKalkis);
            for (int i = 0; i < gorseller.Length; i++) if (gorseller[i] != null) gorseller[i].localPosition = gorselYer[i] + yerel;
        }

        void Awake()
        {
            GorselBul();
            ilkKonum = transform.position; ilkEbeveyn = transform.parent;
            if (kamera == null) kamera = Camera.main;
            rb = GetComponent<Rigidbody>();
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.Discrete; // performans: hızlı hareket anında (tutma, fırlatma, hoplama) sürekli kip
            dikAci = transform.rotation; basOlcek = transform.localScale;
            carpistiricilar = GetComponentsInChildren<Collider>();
            katmanlar = new int[carpistiricilar.Length];
            for (int i = 0; i < carpistiricilar.Length; i++) katmanlar[i] = carpistiricilar[i].gameObject.layer;
            korumaSure = 0.5f; // açılışta yere otururken kırılmasın
            if (yerindeSabit) rb.isKinematic = true;
            IzKur();
        }

        void OnDestroy() { if (iz != null) Destroy(iz.gameObject); }

        static Mesh izAgi;
        /// Unity'nin yerleşik dörtgen ağı (CreatePrimitive'in kullandığı aynı ağ), tek kez alınır.
        static Mesh IzAgi => izAgi != null ? izAgi : izAgi = Resources.GetBuiltinResource<Mesh>("Quad.fbx");

        void IzKur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null || ay.izMalzemesi == null) return;
            // paylaşılan tek dörtgen ağ; çarpıştırıcısız (primitif + DestroyImmediate yok, performans paketi 2)
            var g = new GameObject(name + "_Iz", typeof(MeshFilter), typeof(MeshRenderer));
            g.GetComponent<MeshFilter>().sharedMesh = IzAgi;
            iz = g.transform; iz.SetParent(transform.parent, false); iz.rotation = Quaternion.Euler(90, 0, 0);
            izOlcek = Vector3.one * izBoyu; iz.localScale = izOlcek;
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = ay.izMalzemesi;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            g.SetActive(false);
        }

        public override void Vurgu(bool acikMi)
        {
            vurguTw.Stop(); transform.localScale = basOlcek;
            if (acikMi) vurguTw = Tween.Scale(transform, basOlcek * 1.12f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
        }

        void Katman(bool tutulan)
        {
            for (int i = 0; i < carpistiricilar.Length; i++)
                if (carpistiricilar[i] != null) carpistiricilar[i].gameObject.layer = tutulan ? TutulanKatman : katmanlar[i];
        }

        // ---------------- tutma ----------------
        /// Elde ya da bırakılıp henüz durulmamış (yuvaya oturması bekleniyor).
        public bool Yerlesiyor => tutuluyor || yerlesmeBekle;

        public void Basla(Vector2 ekran)
        {
            havaTw.Stop();
            if (transform.parent != ilkEbeveyn) { transform.SetParent(ilkEbeveyn, true); rb.position = transform.position; rb.interpolation = RigidbodyInterpolation.Interpolate; } // çekmeceden çıkar
            Vurgu(false); oturma.Stop();
            tutuluyor = true; yerlesmeBekle = false; birakmaGecikme = 0f; retSira++; verildi = false;
            if (ilkDonmeSonumu < 0f) ilkDonmeSonumu = rb.angularDamping;
            rb.angularDamping = ilkDonmeSonumu;
            rb.isKinematic = false; rb.useGravity = false; rb.WakeUp(); Hizli(true);
            Katman(true);
            hedef = oncekiHedef = transform.position; parmakHizi = Vector3.zero; oncekiKonum = rb.position; takilma = 0f;
            tutmaBaslangic = Time.unscaledTime; basEkran = ekran; enUzak = 0f; cocukUstunde = false; kollariBizActi = false; aday = null; bekleyenKapak = null; balonYuva = null;
            // tutuş (2026-12-14): dokununca eşya parmağın altında yerinde kalır (zıplamaz); ~0,2 sn'de yumuşakça kalkık duruşa geçer
            tutmaOfset = Vector3.zero;
            // 2026-12-15 (kullanıcı): eşya parmağın tuttuğu yerden değil, TABANININ ekrandaki yerinden izlenir: masadaki vazoyu
            // gövdesinden tutunca parmak ışını masanın arkasına değip vazoyu oraya kaçırmaz; çarpıştırıcı masada kalır, yalnız
            // görüntü biraz kalkar (GorselKaldir)
            ekranOfset = kamera != null ? (Vector2)kamera.WorldToScreenPoint(transform.position) - ekran : Vector2.zero;
            ekran += ekranOfset;
            if (Esle(ekran, transform.position.y, out var ilkP, out _, out _))
            {
                ilkP.x = Mathf.Clamp(ilkP.x, odaSiniri.x + yaricap, odaSiniri.y - yaricap);
                ilkP.z = Mathf.Clamp(ilkP.z, odaSiniri.z + yaricap, odaSiniri.w - yaricap);
                tutmaOfset = transform.position - ilkP;
            }
            hedefTaban = transform.position - tutmaOfset;
            if (bulundugu != null) { var eski = bulundugu; bulundugu.dolu = null; bulundugu = null; Olaylar.Yayinla(OlayTuru.Alindi, kimlik, eski.kimlik); }
            else Olaylar.Yayinla(OlayTuru.Alindi, kimlik); // yuvasız yerden (koltuk, raf üstü): bölüm hafızası ve bekleyen kaza düzeltmesi için
            if (iz != null) iz.gameObject.SetActive(true);
            Saydamlastirici.Tutulan = transform;
            Tween.PunchScale(transform, basOlcek * 0.2f, 0.25f, 6);
            Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.7f);
            Titresim.Cal(Titresim.Tur.Hafif, 0.6f);
        }

        public void Surukle(Vector2 ekran)
        {
            enUzak = Mathf.Max(enUzak, (ekran - basEkran).magnitude);
            ekran += ekranOfset;
            if (!Esle(ekran, hedefTaban.y, out var p, out var vurulan, out var r)) return;
            bool ust = CocugaCek(r, ref p);
            AdayGuncelle(ust, p); // önce takma balonu (çocuğun "Ver!" balonu aynı rozeti kullanır, sonra açılır)
            CocukUstunde(ust);
            KapakBekle(cocukUstunde || aday != null ? null : vurulan);
            p.x = Mathf.Clamp(p.x, odaSiniri.x + yaricap, odaSiniri.y - yaricap);
            p.z = Mathf.Clamp(p.z, odaSiniri.z + yaricap, odaSiniri.w - yaricap);
            hedefTaban = p; // kalkıklık ve tutuş payı FixedUpdate'te eklenir
        }

        /// İki oda (A3b, 2026-12-22): eşya KAM düğmesiyle öbür odaya geçti. Sürükleme kutusu o odanınki olur; tutuluyorsa parmağın
        /// yeni kameradaki yerine (kutunun içinde) ışınlanır, kalkık duruşla parmakta kalır; küçük pof ve nabız. ekran null: kutunun ortası
        /// (test). Duvarın içinden geçmez: konum doğrudan verilir, fizik hızı sıfırlanır.
        public void OdayaGec(Vector4 kutu, Vector2? ekran)
        {
            odaSiniri = kutu;
            Vector3 merkez = new((kutu.x + kutu.y) * 0.5f, 0f, (kutu.z + kutu.w) * 0.5f), p = merkez;
            if (ekran.HasValue && kamera != null)
            {
                // parmak sol alttaki düğmede: eşya parmağın biraz sağ üstünde görünür (düğmenin ve parmağın altında kalmaz); sürükledikçe
                // bu pay korunur. Görüntünün dışına düşerse odanın ortasına doğru çekilir.
                var hedefEkran = ekran.Value + new Vector2(Screen.width * 0.14f, Screen.height * 0.16f);
                ekranOfset = hedefEkran - ekran.Value;
                if (Esle(hedefEkran, 0f, out var q, out _, out _)) p = q;
            }
            p.x = Mathf.Clamp(p.x, kutu.x + yaricap, kutu.y - yaricap);
            p.z = Mathf.Clamp(p.z, kutu.z + yaricap, kutu.w - yaricap);
            if (kamera != null)
                for (int i = 0; i < 4; i++)
                {
                    var vp = kamera.WorldToViewportPoint(p + Vector3.up * boy * 0.5f);
                    if (vp.z > 0f && vp.x > 0.06f && vp.x < 0.94f && vp.y > 0.12f && vp.y < 0.92f) break;
                    p = Vector3.Lerp(p, merkez, 0.5f);
                }
            if (bulundugu != null) { bulundugu.dolu = null; bulundugu = null; }
            oturma.Stop(); havaTw.Stop();
            if (transform.parent != ilkEbeveyn) transform.SetParent(ilkEbeveyn, true);
            var h = p + Vector3.up * (tutuluyor ? FizikKalkis : 0.02f);
            rb.position = h; transform.position = h;
            rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
            hedefTaban = p; tutmaOfset = Vector3.zero; hedef = oncekiHedef = h; parmakHizi = Vector3.zero; oncekiKonum = h; takilma = 0f;
            tutmaBaslangic = Time.unscaledTime - KalkisSuresi; aday = null; BalonYuvasi(null);
            if (iz != null && tutuluyor) IzGuncelle();
            Physics.SyncTransforms();
            Tween.PunchScale(transform, basOlcek * 0.22f, 0.3f, 7, useUnscaledTime: true);
            Parcacik.Tutam(h + Vector3.up * boy * 0.5f, new Color(1f, 0.92f, 0.7f), 6, 0.25f, Mathf.Clamp(yaricap, 0.12f, 0.3f), 0.03f, 0.8f);
        }

        /// Parmağın gösterdiği yer: eşyanın tabanı parmak ışınının değdiği yüzeyde (dik yüzeyde önünde). duzlemY: hiçbir şeye
        /// değmezse kullanılan yatay düzlem.
        bool Esle(Vector2 ekran, float duzlemY, out Vector3 p, out Collider vurulan, out Ray r)
        {
            r = kamera.ScreenPointToRay(ekran);
            bool bulundu = true; vurulan = null;
            if (Physics.Raycast(r, out var h, 300f, yuzeyKatmani & ~(1 << TutulanKatman), QueryTriggerInteraction.Ignore))
            {
                vurulan = h.collider;
                if (h.normal.y > 0.6f) p = h.point; // üst yüzey: yer, masa, raf
                else
                {
                    // dik yüzey (duvar, dolap önü, sandık yanı): eşya hep o nesnenin ÖNÜNDE, kamera ile arasında durur
                    // (kullanıcı kuralı 2026-12-13). Parmak ışını boyunca yüzeyden geri çekilir: eşyanın ortası parmağın tam altında
                    // kalır, yüzeyin yönü (normal) ne olursa olsun arkaya ya da yana kaçmaz.
                    var orta = h.point - r.direction * (yaricap + 0.03f);
                    p = orta - Vector3.up * boy * 0.5f;
                    p.y = Mathf.Max(0f, p.y);
                }
            }
            else
            {
                var duzlem = new Plane(Vector3.up, new Vector3(0, duzlemY, 0));
                bulundu = duzlem.Raycast(r, out float d);
                p = bulundu ? r.GetPoint(d) : hedefTaban; p.y = duzlemY;
            }
            return bulundu;
        }

        // ---- takma yeri seçimi (2026-12-14, kullanıcı kararı: sürüklerken hiçbir şey yapışmaz) ----
        // Eşya sürüklerken parmağı hep serbestçe izler; yakındaki, eşyayı KABUL EDEN nokta yuva yalnız sezdirilir (tık + hafif
        // titreşim; takma yeriyse "Tak!" balonu). Bırakınca eşya böyle bir yuvanın yakınındaysa (dünyada yarıçap + 0,3 m) yuvaya
        // yumuşakça kayıp oturur; değilse normal bırakma (yuva alanı, mıknatıs, düşme). Kabul etmeyen yuva hiç tepki vermez.
        Yuva aday;
        Yuva balonYuva;
        const float BirakmaPayi = 0.3f;
        Vector3 hedefTaban, tutmaOfset;
        const float KalkisSuresi = 0.2f;

        /// Eşyanın tabanı 'taban'dayken bırakılsa oturacağı, onu kabul eden en yakın görünür nokta/duvar yuva (yoksa null).
        Yuva AdayBul(Vector3 taban)
        {
            if (kamera == null) return null;
            Yuva en = null; float enUz = float.MaxValue;
            var orta = taban + Vector3.up * boy * 0.5f;
            foreach (var y in Yuva.Hepsi)
            {
                if (y == null || y.serbest || !y.isActiveAndEnabled || (y.dolu != null && y.dolu != this) || !y.Kabul(kimlik)) continue;
                if (y.transform.IsChildOf(transform)) continue;
                var yp = y.transform.position; float uz;
                if (y.duvar) uz = Vector3.Distance(orta, yp);
                else
                {
                    if (taban.y < yp.y - 0.3f || taban.y > yp.y + 0.45f) continue; // başka kat (raf altı/üstü) sayılmaz
                    uz = new Vector2(taban.x - yp.x, taban.z - yp.z).magnitude;
                }
                // küçük takma yeri (priz, kilit, gider; Revize 6): ekranda eşyanın tabanı yuvaya ~36 px (1920 boy) yakınsa da aday
                if (uz >= y.yaricap + BirakmaPayi && uz < 0.9f && kamera != null)
                {
                    var a = kamera.WorldToScreenPoint(y.duvar ? orta : taban); var b = kamera.WorldToScreenPoint(yp);
                    if (a.z > 0f && b.z > 0f && ((Vector2)a - (Vector2)b).magnitude < 36f * Screen.height / 1920f) uz = y.yaricap + BirakmaPayi - 0.01f;
                }
                if (uz >= y.yaricap + BirakmaPayi || uz >= enUz) continue;
                if (!Gorunur(y)) continue; // kapalı kapak ardındaki yuva olmaz
                enUz = uz; en = y;
            }
            return en;
        }

        void AdayGuncelle(bool engel, Vector3 taban)
        {
            var yeni = engel ? null : AdayBul(taban);
            BalonYuvasi(yeni != null && yeni.verBalonu ? yeni : null);
            if (yeni == aday) return;
            aday = yeni;
            if (aday == null) return;
            // ince sezdirme: eşya yerinden oynamaz; yalnız tık, hafif titreşim, küçük nabız
            Tween.PunchScale(transform, basOlcek * 0.08f, 0.18f, 5, useUnscaledTime: true);
            Ses.Cal3B(Ses.Tur.Tik, aday.transform.position, 0.45f, 1.3f, 6f);
            Titresim.Cal(Titresim.Tur.Secim);
        }

        void BalonYuvasi(Yuva b)
        {
            if (b == balonYuva) return;
            balonYuva = b;
            if (VerRozeti.Ornek == null) return;
            if (b == null) { VerRozeti.Ornek.Gizle(); return; }
            VerRozeti.Ornek.Goster(b.transform, 0.09f); // takma yerinin çevresinde halka (balon yok, 2026-12-21)
        }

        bool Gorunur(Yuva y)
        {
            var yp = y.transform.position; var k = kamera.transform.position;
            if (!Physics.Linecast(k, yp, out var h, yuzeyKatmani & ~(1 << TutulanKatman), QueryTriggerInteraction.Ignore)) return true;
            var sahip = y.transform.parent != null ? y.transform.parent : y.transform;
            if (h.transform.IsChildOf(sahip)) return true;
            // kapak/çekmece araya giriyorsa: kapalıysa engeller, açık kapak (yana açılmış) engellemez
            var ac = h.collider.GetComponentInParent<Acilir>(); if (ac != null) return ac.acik;
            return (h.point - yp).sqrMagnitude < 0.25f * 0.25f; // yuvanın hemen dibindeki kenar/çerçeve sayılmaz; uzak duvar engeller
        }

        // Kapalı dolap/çekmece üstünde eşyayla 0,5 sn beklenince kendiliğinden açılır (kilitliyse açılmaz).
        Acilir bekleyenKapak; float kapakBekleme;
        void KapakBekle(Collider c)
        {
            var a = c != null ? c.GetComponentInParent<Acilir>() : null;
            if (a != null && (a.acik || a.Kilitli)) a = null;
            if (a != bekleyenKapak) { bekleyenKapak = a; kapakBekleme = Time.unscaledTime; return; }
            if (a != null && Time.unscaledTime - kapakBekleme > 0.5f) { a.Dokun(); bekleyenKapak = null; }
        }

        /// Çocuk ışına görünmez (Ignore Raycast: eşya başına konmasın). Parmak çocuğun gövdesinin üstündeyse ışın arkasındaki
        /// yere/duvara çarpar ve eşya çocuğun ARKASINA giderdi (2026-12-13, koridorda kalemler verilemiyordu). Işın gövdeye
        /// yakın geçiyor ve çarptığı yer çocuktan uzaktaysa eşya çocuğun önüne, ayağının dibine ("çocuğa ver" alanı) gelir.
        bool CocugaCek(Ray r, ref Vector3 p)
        {
            var ver = Etkilesimli.Bul("cocuk"); // sözlük araması, ucuz
            if (ver == null || !ver.isActiveAndEnabled) return false;
            // bırakma önceliği (Revize 6, kullanıcı bulgusu 2026-12-20): bu adımda eşya bir YERE konmalı ve çocuğa verilmesi
            // anlamsızsa "Ver!" hiç açılmaz; çocuk kameraya sırtı dönük koşarken önüne (kameradan bakınca arkasına) konacak eşya
            // gövdesinin üstünden geçse de parmağın gösterdiği yere iner. Vermek de bekleniyorsa eski davranış.
            var by = BolumYoneticisi.Etkin; if (by != null && by.YereKonmaliVerilmemeli(kimlik)) return false;
            if (by != null && by.BeklenenYuvaIsinda(kimlik, r, 0.3f)) return false; // vermek de geçerli ama parmak hedef yuvada
            var ayak = ver.transform.position;
            // ışının çocuğun dik ekseninde (ayak 0,05 → baş 1,1 m) en yakın geçtiği nokta
            float enIyi = float.MaxValue, enT = 0f;
            for (int i = 0; i <= 6; i++)
            {
                var q = ayak + Vector3.up * Mathf.Lerp(0.05f, 1.1f, i / 6f);
                float t = Vector3.Dot(q - r.origin, r.direction); if (t <= 0f) continue;
                float d = Vector3.Cross(r.direction, q - r.origin).magnitude;
                if (d < enIyi) { enIyi = d; enT = t; }
            }
            var kamYon = r.origin - ayak; kamYon.y = 0; kamYon = kamYon.sqrMagnitude > 0.001f ? kamYon.normalized : Vector3.back;
            // gövdenin önü, "ver" alanı içinde; o yan mobilyaysa (konsolun dibinde) boş yana (2026-12-14: iç içe geçme yok)
            verNokta = YolBulucu.BosYer(ayak, kamYon, Mathf.Min(0.36f, 0.28f + yaricap * 0.5f)); verNokta.y = ayak.y;
            var yatayFark = new Vector2(p.x - ayak.x, p.z - ayak.z).magnitude;
            if (yatayFark < 0.45f && Mathf.Abs(p.y - ayak.y) < 0.4f) return true; // zaten dibinde (kilitteki anahtar gibi yakın sayılır)
            if (enIyi > 0.32f) return false;                                // parmak çocuğun üstünde değil
            if ((p - r.origin).magnitude < enT - 0.2f) return false;        // çarpılan yüzey çocuğun ÖNÜNDE (ör. masa): ona dokunma
            // telefon testi 3 (2026-12-14): eşya ayağının dibine yapışıp gövdenin altında kalıyordu; artık dolabın önündeki gibi
            // parmağı izler, çocuğun gövdesinin önünde (kamera ile arasında) gezer. Bırakınca ayağının dibine (verNokta) iner.
            var on = r.GetPoint(Mathf.Max(0.3f, enT - (yaricap + 0.18f)));
            p = on - Vector3.up * boy * 0.5f; p.y = Mathf.Max(ayak.y, p.y);
            return true;
        }

        /// Eşya çocuğun üstüne gelince/ayrılınca (kilide yaklaşan anahtar gibi, 2026-12-13): eşya hafif zıplar + tık, çocuk
        /// almak için kollarını uzatır, balonu sallanır. Ayrılınca kolları (biz açtıysak) iner.
        void CocukUstunde(bool ust)
        {
            if (ust == cocukUstunde) return;
            cocukUstunde = ust;
            if (cocukRef == null) { var v = Etkilesimli.Bul("cocuk"); if (v != null) cocukRef = v.GetComponentInParent<Cocuk>(); }
            if (ust)
            {
                Tween.PunchScale(transform, basOlcek * 0.15f, 0.22f, 6, useUnscaledTime: true);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.5f, 1.2f, 6f);
                Titresim.Cal(Titresim.Tur.Secim);
                if (cocukRef != null) { if (!cocukRef.KollarAcik) { cocukRef.KollariUzat(true, 0.2f); kollariBizActi = true; } }
                if (VerRozeti.Ornek != null && cocukRef != null) VerRozeti.Ornek.Goster(cocukRef.transform, 0.32f); // ayağının dibinde halka (başın üstünde balon yok, 2026-12-21)
            }
            else KollariIndir();
        }

        /// Çocuk eşyayı istemedi: önce bakıp başını sallar, sonra iki eliyle iterek yana fırlatır (kırılmaz; oyuncu yeniden tutarsa vazgeçer).
        void Reddedildi(Cocuk c)
        {
            int sira = ++retSira;
            Tween.Delay(this, 0.3f, e => { if (e.retSira == sira && !e.tutuluyor) c.Reddet(e.transform.position, e.kimlik); });
            Tween.Delay(this, 0.8f, e =>
            {
                if (e.retSira != sira || e.tutuluyor || e.kilitli || e.kirikMi) return;
                c.Itele();
                var ileri = e.transform.position - c.transform.position; ileri.y = 0;
                ileri = ileri.sqrMagnitude > 0.0001f ? ileri.normalized : -c.transform.forward;
                var yan = Vector3.Cross(Vector3.up, ileri) * (Random.value < 0.5f ? -1f : 1f);
                var yon = (yan * 0.8f + ileri * 0.35f).normalized;
                e.korumaSure = 1.6f; // fırlatılan eşya kırılmasın (oyuncunun suçu değil)
                e.yerlesmeBekle = true; e.durgunSure = 0f; e.serbestSure = 0f; e.yereDegdi = false;
                e.rb.linearVelocity = yon * Random.Range(1.9f, 2.5f) + Vector3.up * Random.Range(2.0f, 2.6f);
                e.rb.angularVelocity = Random.onUnitSphere * 6f;
                Ses.Cal3B(Ses.Tur.Firlat, e.transform.position, 0.7f, 1.1f);
            });
        }
        int retSira;

        void KollariIndir(bool balonGizle = true)
        {
            if (kollariBizActi && cocukRef != null) cocukRef.KollariUzat(false, 0.25f);
            kollariBizActi = false;
            if (balonGizle && balonYuva == null && VerRozeti.Ornek != null) VerRozeti.Ornek.Gizle(); // takma yerinin halkası açıksa o kalır
        }

        public void Birak(Vector2 ekran)
        {
            if (!tutuluyor) return;
            Birakildi?.Invoke(this);
            sonBirakma = Time.unscaledTime;
            if (iz != null) iz.gameObject.SetActive(false);
            Saydamlastirici.Tutulan = null;
            bool dokunus = Time.unscaledTime - tutmaBaslangic < 0.25f && enUzak < 20f;
            // bırakıldığı an eşya hâlâ bir mobilyanın arkasında/yanında kalmışsa parmağın gösterdiği yere (önüne) geçer
            if (!dokunus && parmakHizi.magnitude < 3f && (hedef - rb.position).sqrMagnitude > 0.15f * 0.15f) { rb.position = hedef; transform.position = hedef; }
            if (dokunus) BalonYuvasi(null);
            // dokunuşu artık Dokunma ayırır (tutuş yalnız gerçek sürüklemede başlar); buraya düşen çok kısa tutuş yerinde bırakılır
            if (dokunus) { Serbest(); rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; return; }
            bekleyenKapak = null;
            // kabul eden yuvanın yakınında bırakıldı: yuvaya yumuşakça kayıp oturur (takma yerinde "Takıldı!")
            var yk = cocukUstunde || parmakHizi.magnitude >= 3f ? null : AdayBul(hedefTaban); // fırlatılan eşya yuvaya çekilmez
            aday = null;
            if (yk != null)
            {
                if (balonYuva == yk)
                {
                    balonYuva = null;
                    if (VerRozeti.Ornek != null) VerRozeti.Ornek.Aldi();
                    Titresim.Cal(Titresim.Tur.Basari);
                }
                else BalonYuvasi(null);
                KollariIndir(balonGizle: false);
                Serbest(); yerlesmeBekle = false;
                Oturt(yk, yk.transform.position);
                return;
            }
            if (!cocukUstunde) BalonYuvasi(null);
            // çocuğun üstünde bırakıldı: kilitteki anahtar gibi önüne süzülüp iner, "çocuğa verildi" sayılır
            if (cocukUstunde)
            {
                cocukUstunde = false; BalonYuvasi(null);
                // önce ayağının dibine iner; istediği eşyaysa alır ("Aldı!"), istemediğiyse başını sallar, "ıh-ıh" der, rozet çarpı olur
                // ve eşyayı sağa ya da sola fırlatır (telefon testi 3: almadığı eşyada da "Aldı!" yazıyordu)
                int tepki = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.CocukTepkisi(kimlik) : 0;
                if (VerRozeti.Ornek != null) { if (tepki > 0) VerRozeti.Ornek.Aldi(); else if (tepki < 0) VerRozeti.Ornek.Reddetti(); }
                verildi = tepki == 1; // karar bırakma anında: halka "Aldı!" dediyse eşya durduğunda çocuk uzaklaşmış olsa da verilmiş sayılır
                KollariIndir();
                hedef = verNokta + Vector3.up * kaldirma; birakmaGecikme = 0.15f;
                if (tepki < 0 && cocukRef != null) Reddedildi(cocukRef);
                else if (tepki == 2 && cocukRef != null) { var c = cocukRef; Tween.Delay(this, 0.3f, e => { if (!e.tutuluyor) c.Ilgilen(e.transform.position); }); }
                return;
            }
            KollariIndir();
            // nokta yuvanın üstündeyse ve yavaş bırakıldıysa: hafifçe ortalanıp iner
            KonacagiYer(out var yer);
            var y = Yuva.Bul(this, yer, out var oturmaYeri);
            // mıknatıs: yüksek bir yuvanın kenarında bırakıldı ama aşağı ışın yere/yanına kaçtı → yuvaya çekilip oraya iner
            if ((y == null || (y.serbest && y.transform.position.y < 0.2f)) && parmakHizi.magnitude < 3f
                && Yuva.Miknatis(this, rb.position, out var mNokta) != null)
            {
                hedef = mNokta + Vector3.up * (kaldirma + 0.05f); birakmaGecikme = 0.15f;
                return;
            }
            if (y != null && y.duvar && parmakHizi.magnitude < 3f) { Serbest(); yerlesmeBekle = false; Oturt(y, oturmaYeri); return; }
            if (y != null && !y.serbest && parmakHizi.magnitude < 3f)
            {
                hedef = y.transform.position + Vector3.up * kaldirma; birakmaGecikme = 0.15f;
                return;
            }
            Serbest();
            // bırakma (2026-12-14 telefon testi): yavaş bırakılan eşya yumuşakça iner, kalkışın/parmağın hızı aktarılmaz;
            // yalnız bilerek hızlı savrulan eşya kısıtlı bir hızla fırlar (yukarı payı küçük)
            var v = parmakHizi;
            if (v.magnitude < FirlatmaEsigi) v = Vector3.zero;
            else { v.y = Mathf.Min(v.y, 1f); v = Vector3.ClampMagnitude(v * 0.6f, Mathf.Min(enCokFirlatma, 4f)); }
            rb.linearVelocity = v; rb.angularVelocity = Vector3.zero;
        }

        const float FirlatmaEsigi = 3f;

        /// Kısa dokunuşta yakından bakış açılmadıysa: eşya yerinden kalkmaz, yalnız hafifçe kıpırdar (tık, küçük nabız).
        public void Kipirda()
        {
            if (kirik || tutuluyor) return;
            Tween.PunchScale(transform, basOlcek * 0.1f, 0.22f, 6);
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.4f, 1.2f, 6f);
            Titresim.Cal(Titresim.Tur.Secim);
        }

        void Serbest()
        {
            tutuluyor = false; birakmaGecikme = 0f;
            Katman(false);
            rb.useGravity = true;
            yerlesmeBekle = true; durgunSure = 0f; serbestSure = 0f; yereDegdi = false;
        }

        // Yuvarlak eşya dönüp durduğu için "durdu" sayılmıyor, doğru yere konsa da kabul edilmiyordu (telefon testi 2026-12-13).
        // Çözüm: (1) bırakılan eşya yere değince dönmesi çabucak söner, (2) yavaşlamış eşya bir yuvanın üstündeyse yerine çekilir.
        float serbestSure, yuvaYoklama, ilkDonmeSonumu = -1f; bool yereDegdi;
        const float YereDeginceSonum = 4f;

        void FixedUpdate()
        {
            float dt = Time.fixedDeltaTime;
            if (korumaSure > 0f) korumaSure -= dt;
            if (tutuluyor)
            {
                if (birakmaGecikme <= 0f)
                {
                    // tutuş: dokunduğu an parmağın altındaki yerinde, ~0,2 sn'de (yumuşak) kalkık duruşa ve parmağın gösterdiği yere geçer
                    float k = Mathf.Clamp01((Time.unscaledTime - tutmaBaslangic) / KalkisSuresi); k = k * k * (3f - 2f * k);
                    hedef = hedefTaban + tutmaOfset * (1f - k) + Vector3.up * (FizikKalkis * k);
                }
                // parmak hızı (fırlatma için, yumuşatılmış)
                // ağır çekimde parmak gerçek zamanla hareket eder: tutulan eşya zamandan etkilenmesin
                float zo = Mathf.Max(0.02f, Zaman.Olcek);
                parmakHizi = Vector3.Lerp(parmakHizi, (hedef - oncekiHedef) / dt * zo, 0.35f); oncekiHedef = hedef;
                var fark = hedef - rb.position;
                // takılma: eşya bir mobilyanın arkasında/yanında sıkışıp hedefe (önüne) gidemiyorsa kısa süre sonra önüne atlar
                // ilerleme gerçek yer değişiminden ölçülür (çarpışma çözücüsü hızı sıfırlamayabilir): hedefe yaklaşamıyorsa takılmıştır
                float ilerleme = Vector3.Dot(rb.position - oncekiKonum, fark.normalized) / dt * zo; oncekiKonum = rb.position;
                if (fark.sqrMagnitude > 0.2f * 0.2f && ilerleme < 0.25f) takilma += dt / zo;
                else takilma = 0f;
                // yol bir mobilyanın gövdesiyle kesiliyorsa (yan duvarı, köşesi) beklemeden önüne geçer:
                // hedef zaten parmağın gösterdiği görünür yüzeyin önünde, fiziksel yol önemsiz (sürüklenen eşya hep önde kalır)
                if (fark.sqrMagnitude > 0.12f * 0.12f && rb.SweepTest(fark.normalized, out var engel, fark.magnitude, QueryTriggerInteraction.Ignore)
                    && engel.normal.y < 0.5f && (engel.rigidbody == null || engel.rigidbody.isKinematic)) // duvar, yan, ALT yüz (dolabın altı): beklemeden
                    takilma = 1f;
                if (takilma > 0.1f) // telefon testi 3: eşya hiçbir yerde uzun takılmasın
                {
                    takilma = 0f;
                    rb.position = hedef; transform.position = hedef; fark = Vector3.zero;
                    Tween.PunchScale(transform, basOlcek * 0.12f, 0.2f, 6);
                }
                rb.linearVelocity = Vector3.ClampMagnitude(fark * 16f, 14f) / zo;
                var yatik = birakmaGecikme > 0f ? Vector3.zero : Vector3.Cross(Vector3.up, rb.linearVelocity); // giderken hafif yatma; inerken dik
                var istenen = yatik.sqrMagnitude > 0.0001f
                    ? Quaternion.AngleAxis(Mathf.Clamp(yatik.magnitude * 5f, 0, 20f), yatik.normalized) * dikAci : dikAci;
                rb.MoveRotation(Quaternion.Slerp(rb.rotation, istenen, 1f - Mathf.Exp(-12f * dt)));
                rb.angularVelocity = Vector3.zero;
                if (iz != null) IzGuncelle();
                if (birakmaGecikme > 0f)
                {
                    birakmaGecikme -= dt / Mathf.Max(0.02f, Zaman.Olcek);
                    if (birakmaGecikme <= 0f) { Serbest(); rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; rb.MoveRotation(dikAci); }
                }
                return;
            }
            if (yercekimi != 1f && rb.useGravity && !rb.isKinematic) rb.AddForce(Physics.gravity * (yercekimi - 1f), ForceMode.Acceleration);
            if (yerlesmeBekle)
            {
                bool durgun = rb.linearVelocity.sqrMagnitude < 0.01f && rb.angularVelocity.sqrMagnitude < 0.05f;
                durgunSure = durgun ? durgunSure + dt : 0f;
                serbestSure += dt;
                if (durgunSure > 0.25f || rb.IsSleeping()) { yerlesmeBekle = false; Hizli(false); Yerlesti(); }
                else if (yereDegdi && serbestSure > 0.35f && rb.linearVelocity.sqrMagnitude < 0.8f * 0.8f && (yuvaYoklama -= dt) <= 0f)
                {
                    // yavaşladı ama dönüyor/yuvarlanıyor: altında kabul eden bir yuva varsa beklemeden yerine oturur;
                    // çok uzun yuvarlanırsa (2,5 sn) yavaşken olduğu yerde durdurulur
                    yuvaYoklama = 0.1f;
                    bool yuvaVar = Yuva.Bul(this, rb.position, out _) != null || Yuva.Miknatis(this, rb.position, out _) != null;
                    if (yuvaVar || (serbestSure > 2.5f && rb.linearVelocity.sqrMagnitude < 0.3f * 0.3f))
                    {
                        rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
                        yerlesmeBekle = false; Hizli(false); Yerlesti();
                    }
                }
            }
        }

        bool KonacagiYer(out Vector3 yer)
        {
            if (Physics.Raycast(rb.position + Vector3.up * 0.05f, Vector3.down, out var h, 20f, yuzeyKatmani & ~(1 << TutulanKatman), QueryTriggerInteraction.Ignore))
            { yer = h.point; return true; }
            yer = new Vector3(rb.position.x, 0, rb.position.z); return false;
        }

        void IzGuncelle()
        {
            KonacagiYer(out var y);
            iz.position = y + Vector3.up * 0.012f;
            float yukseklik = rb.position.y - y.y;
            iz.localScale = izOlcek * Mathf.Lerp(1f, 0.6f, Mathf.Clamp01(yukseklik / 2f));
        }

        /// Eşya durdu: hangi yuvadaysa oraya kondu sayılır.
        void Yerlesti()
        {
            if (kirik) return;
            // çocuğa verildi (mobil test 3, S17): eskiden karar eşya durunca, çocuğun O ANKİ yerine göre (±0,4 m) veriliyordu; yürüyen
            // çocuk 0,6-0,9 sn'de uzaklaştığından halka "Aldı!" dediği hâlde eşya "alcak" sayılıyor, çocuk birkaç denemeden sonra alıyordu
            if (verildi)
            {
                verildi = false;
                if (Etkilesimli.Bul("cocuk") is Yuva vy && (vy.transform.position - rb.position).sqrMagnitude < 3f * 3f) { Oturt(vy, rb.position); return; }
            }
            // eşyayı alıp aynı yerine geri bırakmak hamle değildir (kullanıcı 2026-12-13): olay yayınlanmaz
            bool yerinde = (rb.position - ilkKonum).sqrMagnitude < YerindePayi * YerindePayi;
            var y = Yuva.Bul(this, rb.position, out var oturmaNoktasi);
            // yüksek yuvanın kenarında durdu (alanın biraz dışı): yine o yuvaya konmuş sayılır
            if (y == null || (y.serbest && y.transform.position.y < 0.2f && rb.position.y > 0.3f))
            {
                var m = Yuva.Miknatis(this, rb.position, out var mn);
                if (m != null) { y = m; oturmaNoktasi = m.serbest ? rb.position : mn; }
            }
            if (y == null)
            {
                if (yerinde) return;
                // yuvasız yer (koltuk, masa, sandalye...): yüksekliğe göre "alcak" (çocuk yetişir) ya da "yuksek" (yetişemez; ~1,2 m üstü)
                float alt = rb.position.y;
                foreach (var c in carpistiricilar) if (c != null && !c.isTrigger) alt = Mathf.Min(alt, c.bounds.min.y);
                Olaylar.Yayinla(OlayTuru.Konuldu, kimlik, alt >= YetismeYuksekligi ? "yuksek" : "alcak");
                return;
            }
            Oturt(y, oturmaNoktasi, !yerinde);
        }

        bool verildi;
        [Tooltip("Nokta yuvaya otururken yuvanın yönüne eklenen açı (derece): eşyanın önü yuvanın önüne bakmıyorsa düzeltir")]
        public float yuvaAciOfseti;

        /// Bölüm başındaki yeri (bu kadar yakına geri bırakılırsa hamle sayılmaz).
        Vector3 ilkKonum; const float YerindePayi = 0.3f; Transform ilkEbeveyn;

        public bool kirikMi => kirik;

        /// Çocuğun bu eşyayı nasıl aldığı (CocukElleri): küçük eşya tek elle, büyük eşya kucakla. Otomatik: boyuna göre.
        public enum TutusTuru { Otomatik, TekEl, Kucak }
        [Tooltip("Çocuk nasıl alır: Otomatik = boyu 20 cm'den büyük ya da geniş eşya kucakla, küçüğü tek elle")]
        public TutusTuru tutus;
        public TutusTuru Tutus => tutus != TutusTuru.Otomatik ? tutus : (boy > 0.2f || yaricap > 0.12f ? TutusTuru.Kucak : TutusTuru.TekEl);

        /// Eşyayı saklayan kapalı kap (kapaklı kutu/çizme: DokunEsya içindekiler; çekmece/dolap: Acilir); saklı değilse null.
        /// Yalnız kilitli (henüz alınamayan) eşyada aranır; dokunuş anında çağrılır (seyrek).
        public Component SakliKabi()
        {
            if (!kilitli || string.IsNullOrEmpty(kimlik)) return null;
            foreach (var x in Tumu)
            {
                if (x == null || !x.isActiveAndEnabled) continue;
                if (x is DokunEsya d && !d.acik && d.icindekiler != null && System.Array.IndexOf(d.icindekiler, kimlik) >= 0) return d;
                if (x is Acilir a && a.Iceriyor(this)) return a;
            }
            return null;
        }

        /// Kapanan çekmece/dolap içinde: alınamaz, fizik durur; çekmecedeyse onunla birlikte kayar.
        public void Sakla(Transform ebeveyn)
        {
            if (tutuluyor) return;
            oturma.Stop(); havaTw.Stop(); yerlesmeBekle = false;
            kilitli = true; rb.isKinematic = true;
            // ebeveynle (çekmece) kayarken gövde ara değerlemesi eşyayı eski yerinde tutmasın
            if (ebeveyn != null) { rb.interpolation = RigidbodyInterpolation.None; transform.SetParent(ebeveyn, true); }
        }

        /// Çekmece/dolap açıldı: eşya alınabilir (çekmecede yerinde, kinematik durur; tutulunca çıkar).
        public void Cikar()
        {
            kilitli = false;
            if (transform.parent == ilkEbeveyn && (bulundugu == null || !bulundugu.kalici)) rb.isKinematic = false;
        }

        void Oturt(Yuva y, Vector3 oturmaNoktasi, bool yayinla = true)
        {
            bulundugu = y; y.dolu = this;
            if (!y.serbest)
            {
                // nokta yuva: dik ve tam yerine oturur (duvar yuvası kendi yönünü verir)
                rb.isKinematic = true;
                // açı (mobil test 3): yuvanın yönüne en yakın adımla döner (eskiden bölüm başındaki açıya: raf 90° dönükken eşya yan otururdu);
                // dönüş büyükse süre uzar, sonunda hafif taşıp yerine oturur
                var aci = y.HedefAci(this, transform.rotation, dikAci);
                float kayma = Mathf.Clamp(Vector3.Distance(rb.position, oturmaNoktasi) * 0.6f, 0.2f, 0.34f); // uzaktan bırakılınca da yumuşak kayar
                float donus = Mathf.Max(kayma, Mathf.Clamp(Quaternion.Angle(transform.rotation, aci) / 360f * 0.8f, 0.2f, 0.45f));
                oturma = Sequence.Create()
                    .Chain(Tween.Position(transform, rb.position, oturmaNoktasi, kayma, Ease.OutCubic))
                    .Group(Tween.Rotation(transform, aci, donus, Ease.OutBack))
                    .Chain(Tween.Scale(transform, new Vector3(basOlcek.x * 1.12f, basOlcek.y * 0.88f, basOlcek.z * 1.12f), 0.08f, Ease.OutQuad))
                    .Chain(Tween.Scale(transform, basOlcek, 0.3f, Ease.OutElastic))
                    .ChainCallback(() => { if (!y.kalici) rb.isKinematic = false; });
                Ses.Cal3B(Ses.Tur.Birak, oturmaNoktasi);
                Titresim.Cal(Titresim.Tur.Orta, 0.8f);
            }
            else if (yayinla) SerbestHizala(y);
            if (yayinla) Olaylar.Yayinla(OlayTuru.Konuldu, kimlik, y.kimlik);
        }

        static readonly Collider[] hizalaKomsu = new Collider[16];

        /// Serbest yuvada (raf, sepet, kanepe oturağı; yer ve halı değil) eşya durunca yuvanın yönüne en yakın adıma kısaca döner
        /// (mobil test 3: rafa yan/çapraz kalıyordu). Yalnız dik duran eşya, en çok 50°; dönünce bir komşuya ya da duvara yandan
        /// girecekse dönmez (iç içe geçme yok). Fizik dönüş bitince geri verilir.
        void SerbestHizala(Yuva y)
        {
            if (y.aciKipi != Yuva.AciKipi.Otomatik || y.transform.position.y < 0.2f || kirik || tutuluyor || rb.isKinematic) return;
            if (Vector3.Angle(transform.up, dikAci * Vector3.up) > 10f) return; // devrik eşya olduğu gibi kalır
            var hedefAci = y.HedefAci(this, transform.rotation, dikAci);
            float fark = Quaternion.Angle(transform.rotation, hedefAci);
            if (fark < 2f || fark > 50f) return;
            var donus = hedefAci * Quaternion.Inverse(transform.rotation);
            Vector3 merkez = rb.position;
            foreach (var c in carpistiricilar)
            {
                if (c == null || c.isTrigger || !c.enabled) continue;
                var cPos = merkez + donus * (c.transform.position - merkez);
                var cRot = donus * c.transform.rotation;
                int n = Physics.OverlapSphereNonAlloc(cPos, c.bounds.extents.magnitude + 0.02f, hizalaKomsu, ~0, QueryTriggerInteraction.Ignore);
                for (int i = 0; i < n; i++)
                {
                    var o = hizalaKomsu[i];
                    if (o == null || o.attachedRigidbody == rb) continue;
                    if (Physics.ComputePenetration(c, cPos, cRot, o, o.transform.position, o.transform.rotation, out var yon, out var mesafe)
                        && mesafe > 0.006f && yon.y < 0.7f) return; // yandan girecek: dönmez (alttaki yüzey yukarı iter, sayılmaz)
                }
            }
            rb.isKinematic = true;
            oturma.Stop(); // tutulunca Basla() bunu durdurur
            oturma = Sequence.Create(Tween.Rotation(transform, hedefAci, Mathf.Clamp(fark / 360f * 0.8f + 0.12f, 0.18f, 0.3f), Ease.OutBack))
                .ChainCallback(this, e => { if (!e.tutuluyor && !e.kirik && (e.bulundugu == null || !e.bulundugu.kalici)) e.rb.isKinematic = false; });
        }

        void OnCollisionEnter(Collision c)
        {
            if (kirik || tutuluyor || korumaSure > 0f) return;
            if (yerlesmeBekle && !yereDegdi) { yereDegdi = true; if (ilkDonmeSonumu < 0f) ilkDonmeSonumu = rb.angularDamping; rb.angularDamping = Mathf.Max(rb.angularDamping, YereDeginceSonum); }
            float hiz = c.relativeVelocity.magnitude;
            if (kirilinca != null && hiz > 1f) { Kir(); return; }
            // kırılma yalnız düşüş/fırlatma çarpmasıyla: elde tutulan eşyanın ya da çocuğun (kinematik) itmesi kırmaz, yalnız iter
            // çocuğun tekmelediği eşya da (oyuncu son 3 sn'de bırakmadıysa) kırmaz: Seviye 31'de yerdeki saksıya terlik sekmesi (2026-12-20)
            bool itildi = c.rigidbody != null && (c.rigidbody.isKinematic || (c.rigidbody.TryGetComponent<SurukleEsya>(out var diger)
                && (diger.tutuluyor || Time.unscaledTime - diger.sonBirakma > 3f)));
            if (itildi) hiz = Mathf.Min(hiz, 1f);
            if (kirilgan && hiz > kirilmaHizi) { Kir(); return; }
            if (hiz > 1.2f) Tween.PunchScale(transform, basOlcek * Mathf.Min(0.15f, hiz * 0.03f), 0.2f, 6);
            // çarpma sesi: hıza göre gürlük; sık tekrarlamasın
            if (hiz > 0.6f && Time.time - sonCarpma > 0.12f)
            {
                sonCarpma = Time.time;
                Ses.Cal3B(kirilgan ? Ses.Tur.CarpmaSeramik : Ses.Tur.CarpmaPlastik, c.GetContact(0).point, Mathf.Clamp01(hiz / 4f), 1f, 12f);
                if (hiz > 1.5f && Time.unscaledTime - sonBirakma < 3f) Titresim.Cal(hiz > 4f ? Titresim.Tur.Orta : Titresim.Tur.Hafif, hiz / 6f); // yalnız oyuncunun bıraktığı/fırlattığı eşya
            }
        }
        float sonCarpma = -1f, sonBirakma = -99f;

        Tween havaTw;

        /// Kutudan çıkış (kullanıcı kararı 2026-12-13): eşya kutudan havaya fırlar ve kutunun üstünde süzülerek bekler
        /// (hafifçe iner kalkar, döner, parlar); geri düşmez, oyuncu oradan tutar. Tutulunca fizik normale döner.
        public void Havada(Vector3 nokta, float sure = 0.45f)
        {
            oturma.Stop(); havaTw.Stop();
            if (transform.parent != ilkEbeveyn) transform.SetParent(ilkEbeveyn, true); // çekmeceden çıkar (çekmece kapanınca onunla gitmesin)
            kilitli = false;
            if (bulundugu != null) { bulundugu.dolu = null; bulundugu = null; }
            rb.isKinematic = true; rb.useGravity = true; yerlesmeBekle = false;
            korumaSure = 0.5f;
            var bas = transform.position; var don = transform.rotation;
            Tween.Custom(this, 0f, 1f, sure, (e, t) =>
            {
                var p = Vector3.Lerp(bas, nokta, 1f - (1f - t) * (1f - t)); // yavaşlayarak varır
                p.y += Mathf.Sin(t * Mathf.PI) * 0.12f; // kavis
                e.transform.position = p;
                e.transform.rotation = Quaternion.Slerp(don, e.dikAci, t);
            }).OnComplete(this, e =>
            {
                if (e.tutuluyor || e.kirik) return;
                e.Vurgu(true);
                e.havaTw = Tween.PositionY(e.transform, nokta.y + 0.03f, 0.9f, Ease.InOutSine, -1, CycleMode.Yoyo);
            });
            Ses.Cal3B(Ses.Tur.Sur, bas, 0.6f, 1.2f);
        }

        /// Kutudan çıkış: eşya kavisle zıplayıp verilen noktaya düşer (fizikle iner), sonra alınana dek parlar.
        /// Çarpışma kipi: hızlıyken (elde, fırlarken) ince duvarın içinden geçmesin; durunca ucuz kipe döner.
        void Hizli(bool h) => rb.collisionDetectionMode = h ? CollisionDetectionMode.ContinuousSpeculative : CollisionDetectionMode.Discrete;

        public void Hopla(Vector3 hedef, float sure = 0.5f)
        {
            oturma.Stop();
            if (bulundugu != null) { bulundugu.dolu = null; bulundugu = null; }
            rb.isKinematic = false; rb.useGravity = true; rb.WakeUp(); Hizli(true);
            var d = hedef - rb.position;
            rb.linearVelocity = (d - 0.5f * Physics.gravity * yercekimi * sure * sure) / sure; // balistik: sure sonunda hedefte
            rb.angularVelocity = Random.onUnitSphere * 2f;
            korumaSure = sure + 0.3f; yerlesmeBekle = false; // kendiliğinden bir yuvaya "konuldu" sayılmasın (ör. fare yere düşüp gizli çözümü tetiklemesin)
            Tween.Delay(this, sure + 0.1f, t => { if (!t.tutuluyor && t.acik && !t.kirik) t.Vurgu(true); });
        }

        /// Çocuk taşıyıp yere koyar (Kaza.tasi, 2026-12-14): elinden çıkar, dik duruşla verilen yere yumuşakça iner, çarpıştırıcıları
        /// açılır ama kinematik kalır (çocuk üstüne çıkınca kaymasın). Oyuncu alamaz (kaza sürüyor).
        public void YereKoy(Vector3 taban, float sure = 0.35f)
        {
            oturma.Stop(); havaTw.Stop(); Tween.StopAll(transform);
            acik = false; Vurgu(false);
            if (bulundugu != null) { bulundugu.dolu = null; bulundugu = null; }
            transform.SetParent(ilkEbeveyn, true); transform.localScale = basOlcek;
            rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; yerlesmeBekle = false;
            foreach (var c in carpistiricilar) if (c != null) c.enabled = true;
            Katman(false);
            var aci = Quaternion.Euler(0f, transform.eulerAngles.y, 0f) * Quaternion.Euler(dikAci.eulerAngles.x, 0f, dikAci.eulerAngles.z);
            oturma = Sequence.Create()
                .Chain(Tween.Position(transform, taban, sure, Ease.InOutSine))
                .Group(Tween.Rotation(transform, aci, sure, Ease.InOutSine))
                .ChainCallback(this, e => { e.rb.position = e.transform.position; Ses.Cal3B(Ses.Tur.Birak, e.transform.position, 0.8f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f); });
        }

        /// Üst yüzeyinin yüksekliği (görünen ağdan; çocuk tırmanınca basacağı yer).
        public float UstYukseklik()
        {
            float y = transform.position.y + boy;
            bool var_ = false;
            foreach (var r in GetComponentsInChildren<Renderer>())
            {
                if (r == null || !r.enabled || r.transform == (iz != null ? iz : null)) continue;
                y = var_ ? Mathf.Max(y, r.bounds.max.y) : r.bounds.max.y; var_ = true;
            }
            return y;
        }

        /// Kaza: eşyayı fırlatır; ilk sert çarpışmada (en geç 1,5 sn sonra) kırılır.
        public void Firlat(Vector3 hiz, System.Action kirildi)
        {
            acik = false; Vurgu(false); oturma.Stop();
            if (bulundugu != null) { bulundugu.dolu = null; bulundugu = null; }
            kirilinca = kirildi;
            rb.isKinematic = false; rb.useGravity = true; rb.WakeUp(); Hizli(true);
            rb.linearVelocity = hiz; rb.angularVelocity = Random.onUnitSphere * 6f;
            korumaSure = 0.15f;
            Tween.Delay(this, 1.5f, t => { if (!t.kirik) t.Kir(); });
        }

        /// Keçe parçalarına ayrılır; "Kirildi" yayınlanır.
        public void Kir()
        {
            if (kirik) return;
            kirik = true; acik = false; tutuluyor = false;
            if (bulundugu != null) { bulundugu.dolu = null; bulundugu = null; }
            if (iz != null) iz.gameObject.SetActive(false);
            if (Saydamlastirici.Tutulan == transform) Saydamlastirici.Tutulan = null;
            Parcacik.Sac(transform.position + Vector3.up * boy * 0.4f, parcaRengi, 14);
            Ses.Cal3B(KazaHissi.KirilmaSesi(this), transform.position, 1f, 1f, 22f); // cam kırılması / pof / ıslak / kâğıt / tok pat
            Titresim.Cal(Titresim.Tur.Sert);
            gameObject.SetActive(false);
            var k = kirilinca; kirilinca = null;
            if (k != null) k(); else Olaylar.Yayinla(OlayTuru.Kirildi, kimlik);
        }
    }
}
