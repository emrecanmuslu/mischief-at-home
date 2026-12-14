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

        /// Bölüm oynanırken açık.
        public bool Suruklenebilir { get => acik && !kilitli && !kirik && (bulundugu == null || !bulundugu.kalici); set => acik = value; }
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
        public Yuva Bulundugu => bulundugu;
        public Rigidbody Govde => rb;
        public bool Tutuluyor => tutuluyor;

        /// Çocuğun (1,05 m, uzanınca ~1,25 m) eşya alabildiği en yüksek yüzey (metre).
        public const float YetismeYuksekligi = 1.2f;
        const int TutulanKatman = 2; // Ignore Raycast: tutulan eşya ışınları kesmesin ama çarpışsın
        Rigidbody rb; Collider[] carpistiricilar; int[] katmanlar;
        bool acik, tutuluyor, yerlesmeBekle, kirik; Yuva bulundugu;
        Vector3 hedef, parmakHizi, oncekiHedef; Quaternion dikAci;
        float tutmaBaslangic, durgunSure, birakmaGecikme, korumaSure; Vector2 basEkran; float enUzak;
        bool cocukUstunde, kollariBizActi; Vector3 verNokta; Cocuk cocukRef;
        Transform iz; Vector3 izOlcek; Tween vurguTw; Sequence oturma; Vector3 basOlcek; float takilma; Vector3 oncekiKonum;
        System.Action kirilinca;

        void Awake()
        {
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

        void IzKur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null || ay.izMalzemesi == null) return;
            var g = GameObject.CreatePrimitive(PrimitiveType.Quad); g.name = name + "_Iz";
            DestroyImmediate(g.GetComponent<Collider>()); // hemen: iz eşyayı itmesin, ışınları kesmesin
            iz = g.transform; iz.SetParent(transform.parent, false); iz.rotation = Quaternion.Euler(90, 0, 0);
            izOlcek = Vector3.one * izBoyu; iz.localScale = izOlcek;
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = ay.izMalzemesi;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            g.SetActive(false);
        }

        public override void Vurgu(bool acikMi)
        {
            vurguTw.Stop(); transform.localScale = basOlcek;
            if (acikMi) vurguTw = Tween.Scale(transform, basOlcek * 1.12f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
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
            tutuluyor = true; yerlesmeBekle = false; birakmaGecikme = 0f; retSira++;
            if (ilkDonmeSonumu < 0f) ilkDonmeSonumu = rb.angularDamping;
            rb.angularDamping = ilkDonmeSonumu;
            rb.isKinematic = false; rb.useGravity = false; rb.WakeUp(); Hizli(true);
            Katman(true);
            hedef = oncekiHedef = transform.position + Vector3.up * kaldirma; parmakHizi = Vector3.zero; oncekiKonum = rb.position; takilma = 0f;
            tutmaBaslangic = Time.unscaledTime; basEkran = ekran; enUzak = 0f; cocukUstunde = false; kollariBizActi = false; yakalanan = null; bekleyenKapak = null; balonYuva = null;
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
            var r = kamera.ScreenPointToRay(ekran);
            Vector3 p; bool bulundu = true; Collider vurulan = null;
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
                float y0 = hedef.y - kaldirma;
                var duzlem = new Plane(Vector3.up, new Vector3(0, y0, 0));
                bulundu = duzlem.Raycast(r, out float d);
                p = bulundu ? r.GetPoint(d) : hedef; p.y = y0;
            }
            if (!bulundu) return;
            CocukUstunde(CocugaCek(r, ref p));
            Yakala(ekran, cocukUstunde, ref p);
            KapakBekle(cocukUstunde || yakalanan != null ? null : vurulan);
            p.x = Mathf.Clamp(p.x, odaSiniri.x + yaricap, odaSiniri.y - yaricap);
            p.z = Mathf.Clamp(p.z, odaSiniri.z + yaricap, odaSiniri.w - yaricap);
            p.y += kaldirma;
            hedef = p;
        }

        // ---- telefon testi 3 (2026-12-14): takma işleri ekranda yakalanır, kapalı dolap üstünde beklenince açılır
        // Takma yerleri (şişe ağzı, pil yeri, kilit, priz, musluk...) dünyada 12-13 cm yakınlık istiyordu: telefonda milimetrik isabet.
        // Artık eşyayı kabul eden nokta yuva, ekranda parmak ucu kadar (~1,1 cm) yakınsa eşya onun üstüne kayar, zıplar, tıklar;
        // bırakınca takılır. Arada bir şey varsa (kapalı dolap kapağı) yakalamaz.
        Yuva yakalanan;
        // Takma yeri balonu (2026-12-14, kullanıcı isteği): pil yeri gibi "verBalonu" yuvalarının üstüne HER eşya gelince
        // çocuğa verir gibi "Tak!" balonu çıkar; doğru eşya (pil) yakalanıp takılır ("Takıldı!"), yanlışında çarpı + eşya seker.
        // Yakalama alanı da 1,6 kat geniş: telefonda pili kumandaya götürmek kolay.
        Yuva balonYuva;
        const float BalonAlanKare = 1.6f * 1.6f;
        void Yakala(Vector2 ekran, bool engel, ref Vector3 p)
        {
            Yuva en = null, balon = null;
            if (!engel && kamera != null)
            {
                float R = (Screen.dpi > 1f ? Screen.dpi * 1.1f / 2.54f : Screen.height * 0.04f) * (yakalanan != null ? 1.5f : 1f);
                float enUz = R * R, balonUz = R * R;
                foreach (var y in Yuva.Hepsi)
                {
                    if (y == null || y.serbest || !y.isActiveAndEnabled || (y.dolu != null && y.dolu != this)) continue;
                    bool kabul = y.Kabul(kimlik);
                    if (!kabul && !y.verBalonu) continue;
                    if (y.transform.IsChildOf(transform)) continue;
                    var e = kamera.WorldToScreenPoint(y.transform.position); if (e.z <= 0f) continue;
                    float d = ((Vector2)e - ekran).sqrMagnitude;
                    if (y.verBalonu) d /= BalonAlanKare;
                    if (d >= (kabul ? enUz : balonUz)) continue;
                    if (!Gorunur(y)) continue;
                    if (y.verBalonu) { balonUz = d; balon = y; }
                    if (kabul) { enUz = d; en = y; }
                }
            }
            BalonYuvasi(balon, balon != null && balon == en);
            if (en != yakalanan)
            {
                yakalanan = en;
                if (en != null)
                {
                    Tween.PunchScale(transform, basOlcek * 0.15f, 0.22f, 6, useUnscaledTime: true);
                    Ses.Cal3B(Ses.Tur.Tik, en.transform.position, 0.5f, 1.3f, 6f);
                    Titresim.Cal(Titresim.Tur.Secim);
                }
            }
            if (yakalanan == null) return;
            var yp = yakalanan.transform.position;
            p = yakalanan.duvar ? yp - Vector3.up * boy * 0.5f : yp;
        }

        void BalonYuvasi(Yuva b, bool dogru)
        {
            if (b == balonYuva) return;
            balonYuva = b;
            if (VerRozeti.Ornek == null) return;
            if (b == null) { VerRozeti.Ornek.Gizle(); return; }
            VerRozeti.Ornek.Goster(b.transform, Dil.T("ver.tak", "Tak!"), 0.12f);
            if (!dogru) { Tween.PunchScale(transform, basOlcek * 0.1f, 0.2f, 6, useUnscaledTime: true); Ses.Cal3B(Ses.Tur.Tik, b.transform.position, 0.4f, 0.9f, 6f); }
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
            verNokta = ayak + kamYon * Mathf.Min(0.36f, 0.28f + yaricap * 0.5f); verNokta.y = ayak.y; // gövdenin önü, "ver" alanı içinde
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
                if (cocukRef != null) { cocukRef.BalonSalla(); if (!cocukRef.KollarAcik) { cocukRef.KollariUzat(true, 0.2f); kollariBizActi = true; } }
                if (VerRozeti.Ornek != null && cocukRef != null) VerRozeti.Ornek.Goster(cocukRef.bas != null ? cocukRef.bas : cocukRef.transform);
            }
            else KollariIndir();
        }

        /// Çocuk eşyayı istemedi: önce bakıp başını sallar, sonra iki eliyle iterek yana fırlatır (kırılmaz; oyuncu yeniden tutarsa vazgeçer).
        void Reddedildi(Cocuk c)
        {
            int sira = ++retSira;
            Tween.Delay(this, 0.3f, e => { if (e.retSira == sira && !e.tutuluyor) c.Reddet(e.transform.position); });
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

        void KollariIndir()
        {
            if (kollariBizActi && cocukRef != null) cocukRef.KollariUzat(false, 0.25f);
            kollariBizActi = false;
            if (VerRozeti.Ornek != null) VerRozeti.Ornek.Gizle();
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
            if (dokunus) BalonYuvasi(null, false);
            if (dokunus) { Serbest(); rb.linearVelocity = Vector3.up * hoplama; rb.angularVelocity = Random.onUnitSphere * 3f; Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.6f, 1.15f); Ses.Cal3B(Ses.Tur.Zipla, transform.position, 0.3f, 1.3f, 8f); return; }
            bekleyenKapak = null;
            if (balonYuva != null && !cocukUstunde)
            {
                var b = balonYuva; balonYuva = null;
                if (yakalanan == b) { if (VerRozeti.Ornek != null) VerRozeti.Ornek.Aldi(Dil.T("ver.takildi", "Takıldı!")); Titresim.Cal(Titresim.Tur.Basari); }
                else
                {
                    // yanlış eşya: çarpı, kumandanın yanına seker (kırılmaz)
                    if (VerRozeti.Ornek != null) VerRozeti.Ornek.Reddetti();
                    yakalanan = null; Serbest();
                    var uzak = rb.position - b.transform.position; uzak.y = 0;
                    uzak = uzak.sqrMagnitude > 0.0001f ? uzak.normalized : -kamera.transform.forward;
                    korumaSure = 1.6f;
                    rb.linearVelocity = uzak * 1.4f + Vector3.up * 2.0f;
                    rb.angularVelocity = Random.onUnitSphere * 5f;
                    Ses.Cal3B(Ses.Tur.Firlat, transform.position, 0.6f, 1.2f);
                    Titresim.Cal(Titresim.Tur.Hata);
                    return;
                }
            }
            if (yakalanan != null && !cocukUstunde)
            {
                var yk = yakalanan; yakalanan = null; KollariIndir();
                if (yk.duvar) { Serbest(); yerlesmeBekle = false; Oturt(yk, yk.transform.position); return; }
                hedef = yk.transform.position + Vector3.up * kaldirma; birakmaGecikme = 0.15f;
                return;
            }
            yakalanan = null;
            // çocuğun üstünde bırakıldı: kilitteki anahtar gibi önüne süzülüp iner, "çocuğa verildi" sayılır
            if (cocukUstunde)
            {
                cocukUstunde = false;
                // önce ayağının dibine iner; istediği eşyaysa alır ("Aldı!"), istemediğiyse başını sallar, "ıh-ıh" der, rozet çarpı olur
                // ve eşyayı sağa ya da sola fırlatır (telefon testi 3: almadığı eşyada da "Aldı!" yazıyordu)
                int tepki = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.CocukTepkisi(kimlik) : 0;
                if (VerRozeti.Ornek != null) { if (tepki > 0) VerRozeti.Ornek.Aldi(); else if (tepki < 0) VerRozeti.Ornek.Reddetti(); }
                KollariIndir();
                hedef = verNokta + Vector3.up * kaldirma; birakmaGecikme = 0.15f;
                if (tepki < 0 && cocukRef != null) Reddedildi(cocukRef);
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
            rb.linearVelocity = Vector3.ClampMagnitude(parmakHizi, enCokFirlatma);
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

        /// Bölüm başındaki yeri (bu kadar yakına geri bırakılırsa hamle sayılmaz).
        Vector3 ilkKonum; const float YerindePayi = 0.3f; Transform ilkEbeveyn;

        public bool kirikMi => kirik;

        /// Çocuğun bu eşyayı nasıl aldığı (CocukElleri): küçük eşya tek elle, büyük eşya kucakla. Otomatik: boyuna göre.
        public enum TutusTuru { Otomatik, TekEl, Kucak }
        [Tooltip("Çocuk nasıl alır: Otomatik = boyu 20 cm'den büyük ya da geniş eşya kucakla, küçüğü tek elle")]
        public TutusTuru tutus;
        public TutusTuru Tutus => tutus != TutusTuru.Otomatik ? tutus : (boy > 0.2f || yaricap > 0.12f ? TutusTuru.Kucak : TutusTuru.TekEl);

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
                var aci = y.duvar ? y.transform.rotation : dikAci;
                oturma = Sequence.Create()
                    .Chain(Tween.Position(transform, rb.position, oturmaNoktasi, 0.2f, Ease.OutQuad))
                    .Group(Tween.Rotation(transform, aci, 0.2f, Ease.OutQuad))
                    .Chain(Tween.Scale(transform, new Vector3(basOlcek.x * 1.12f, basOlcek.y * 0.88f, basOlcek.z * 1.12f), 0.08f, Ease.OutQuad))
                    .Chain(Tween.Scale(transform, basOlcek, 0.3f, Ease.OutElastic))
                    .ChainCallback(() => { if (!y.kalici) rb.isKinematic = false; });
                Ses.Cal3B(Ses.Tur.Birak, oturmaNoktasi);
                Titresim.Cal(Titresim.Tur.Orta, 0.8f);
            }
            if (yayinla) Olaylar.Yayinla(OlayTuru.Konuldu, kimlik, y.kimlik);
        }

        void OnCollisionEnter(Collision c)
        {
            if (kirik || tutuluyor || korumaSure > 0f) return;
            if (yerlesmeBekle && !yereDegdi) { yereDegdi = true; if (ilkDonmeSonumu < 0f) ilkDonmeSonumu = rb.angularDamping; rb.angularDamping = Mathf.Max(rb.angularDamping, YereDeginceSonum); }
            float hiz = c.relativeVelocity.magnitude;
            if (kirilinca != null && hiz > 1f) { Kir(); return; }
            // kırılma yalnız düşüş/fırlatma çarpmasıyla: elde tutulan eşyanın ya da çocuğun (kinematik) itmesi kırmaz, yalnız iter
            bool itildi = c.rigidbody != null && (c.rigidbody.isKinematic || (c.rigidbody.TryGetComponent<SurukleEsya>(out var diger) && diger.tutuluyor));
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
            Ses.Cal3B(Ses.Tur.Kaza, transform.position, 1f, 1f, 22f);
            Titresim.Cal(Titresim.Tur.Sert);
            gameObject.SetActive(false);
            var k = kirilinca; kirilinca = null;
            if (k != null) k(); else Olaylar.Yayinla(OlayTuru.Kirildi, kimlik);
        }
    }
}
