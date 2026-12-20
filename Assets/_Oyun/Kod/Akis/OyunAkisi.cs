using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ekranlar arası akış: Ana ekran → Bölüm → (Bölüm tamam | Kaza) → Devam / Tekrar / Ev.
    /// Bölümün kendisini BolumYoneticisi oynatır; bu sınıf ekranları, sayaçları (can, yıldız, ipucu) ve geçişleri yönetir.
    /// </summary>
    public partial class OyunAkisi : MonoBehaviour
    {
        [Header("Dünya")]
        public BolumYoneticisi yonetici;
        public EvKamerasi evKamerasi;
        public KameraFiltresi kameraFiltresi;
        [Tooltip("Can sistemi (deneme sürümünde kapalı: kaza can götürmez)")]
        public bool canSistemi;

        [Header("Ana ekran")]
        public RectTransform anaEkran;
        public KeceDugme oynaDugmesi;
        public TMP_Text oynaAltYazi;
        public TMP_Text yildizSayisi;
        [Tooltip("Ana ekranda yıldızın solundaki ipucu sayacı; dokununca ipucu dükkânı açılır (2026-12-15)")]
        public TMP_Text anaIpucuSayisi; public KeceDugme anaIpucuDugmesi;
        public Image[] kalpler;
        public KeceDugme bolumlerDugmesi, ayarlarDugmesi;

        [Header("Menü arka planı ve dünya haritası (2026-12-13)")]
        [Tooltip("Ana ekran ve haritada 3B oda yerine görünen duvar kâğıdı; menüdeyken dünya kamerası çizim yapmaz")]
        public RectTransform menuArkaPlan;
        public HaritaEkrani harita;
        public Camera dunyaKamera;
        int asilMaske; bool asilSonIslem = true, asilGolge = true, kameraMenude;

        [Header("Bölüm içi")]
        public RectTransform bolumEkrani;
        public KeceDugme durdurDugmesi;
        public TMP_Text bolumYazisi;
        public TMP_Text canSayisi;
        public TMP_Text gorevYazisi;
        public Image gorevSimge;
        [Tooltip("Üstteki görev kartı: bölüm başında açık, birkaç saniye sonra yalnız simgeye küçülür; dokununca açılır")]
        public KeceDugme gorevKarti;
        public KeceDugme ipucuDugmesi;
        public TMP_Text ipucuSayisi;

        [Header("Bölüm tamam")]
        public RectTransform bitisEkrani;
        public Image karartma;
        public RectTransform bitisPaneli;
        public TMP_Text bitisYazisi;
        [Tooltip("Bitiş panelinde Temiz ev satırı: kırık yoksa 'Ev pırıl pırıl!', varsa kırılan eşya sayısı")]
        public TMP_Text faturaYazisi;
        [Tooltip("Sağ üstte yakınlaştırma göstergesi (1,0x–2,0x); dokununca 1x")]
        public TMP_Text zoomYazisi;
        public KeceDugme zoomDugmesi;
        public RectTransform[] yildizlar;
        public RectTransform odul;
        public TMP_Text odulMiktar;
        public KeceDugme devamDugmesi, tekrarDugmesi, evDugmesi;
        public KeceKonfeti konfeti;
        /// Kazanılmamış yıldız: parlak 3B yıldız soluk ve yarı saydam.
        public static readonly Color YildizBos = new(0.62f, 0.56f, 0.50f, 0.55f);
        [Tooltip("Bitiş panosunun başlık şeridi ve yazısı (bonusta altın + \"Bonus!\")")] public RectTransform bitisSerit; public TMP_Text bitisBaslik;
        Color seritAsil; bool seritOkundu;
        [Tooltip("Bedel rozeti (2026-12-15): bedelli çözümde sönük yıldızın üstünde harcanan eşyanın simgesi")] public RectTransform bitisBedelRozet; public Image bitisBedelSimge;

        [Header("Kaza")]
        public RectTransform kazaEkrani;
        public Image kazaKarartma;
        public RectTransform kazaPaneli;
        public TMP_Text kazaYazisi;
        public KeceDugme kazaTekrarDugmesi, kazaEvDugmesi;
        [Tooltip("Takılma yardımı (2026-12-15): Seviye 1–10'da ilk kazadan sonra bir kez bedava ipucu düğmesi")] public KeceDugme kazaIpucuDugmesi;
        public RectTransform kazaSerit;
        [Tooltip("Sürükleme öğreticisi (Seviye 1)")] public SurukleOgretici surukleOgretici;

        [Header("Duraklatma (2026-12-13)")]
        public RectTransform duraklatEkrani;
        public Image duraklatKarartma;
        public RectTransform duraklatPaneli;
        public KeceDugme devamEtDugmesi, bastanDugmesi, haritaDugmesi, durSesDugmesi, durAnaMenuDugmesi;
        [Tooltip("Mola: Ayarlar kısa yolu, müzik anahtarı ve anahtarların yol/top parçaları")]
        public KeceDugme durAyarlarDugmesi, durMuzikDugmesi, ayarMuzikDugmesi; public TMP_Text ayarMuzikYazi;
        [Tooltip("Ana menü penceresi: kaldığın seviyenin odası canlı (ev kamerası küçük dokuya çizer, kendi kendine gezinir)")]
        public RawImage pencereResim; public TMP_Text pencereKamYazi;
        public Image durSesYol, durMuzikYol; public RectTransform durSesTop, durMuzikTop;
        public Image durSesSimge;

        [Header("Ayarlar")]
        public RectTransform ayarlarEkrani;
        public Image ayarlarKarartma;
        public RectTransform ayarlarPaneli;
        public KeceDugme ayarDilDugmesi;
        public TMP_Text ayarDilYazi;
        public KeceDugme ayarKapatDugmesi, ayarSesDugmesi, ayarEfektDugmesi, ayarEmekDugmesi, ayarGizlilikDugmesi;
        [Tooltip("Reklam izinleri (Google'ın izin formu; yalnız form gereken bölgede görünür). Gizlilik politikası ayrı satır.")]
        public KeceDugme ayarReklamIzinDugmesi;
        public KeceDugme ayarTitresimDugmesi;
        [Tooltip("Ayarlar'daki Bildirimler satırının simgesi (zil); satır Titreşim satırından kopyalanır, simgesi bununla değişir")]
        public Sprite ayarBildirimSimge;
        public TMP_Text ayarTitresimYazi;
        public TMP_Text ayarSesYazi, ayarEfektYazi, surumYazisi;
        [Tooltip("Satın alma satırları (2026-12-13): reklamları kaldır, satın alımları geri yükle")]
        public KeceDugme ayarReklamsizDugmesi, ayarGeriYukleDugmesi;
        public TMP_Text ayarReklamsizYazi;
        public Image ayarSesSimge;

        [Header("Emeği geçenler")]
        public RectTransform emekEkrani;
        public Image emekKarartma;
        public RectTransform emekPaneli;
        public KeceDugme emekKapatDugmesi;
        public TMP_Text emekYazi;

        [Header("Bildirim")]
        public RectTransform bildirim;
        public TMP_Text bildirimYazi;

        const int EnCokCan = 5, IlkIpucu = 3, EnCokIpucu = 5; // ipucusuz bitiriş ödülü elde 5 olana dek (2026-12-16, eskiden 9)
        bool duraklatildi, ipucuOdendi; float cikisOnay = -1f; Tween bildirimTw;
        int bolumNo, acik, yildiz, ipucu = 3, can = EnCokCan;
        static readonly Color KararmaRengi = new(0.16f, 0.10f, 0.07f, 0f);

        BolumVerisi Veri
        {
            get
            {
                var l = BolumListesi.Ornek;
                return l != null && l.bolumler.Length > 0 ? l.bolumler[Mathf.Clamp(bolumNo, 0, l.bolumler.Length - 1)] : null;
            }
        }

        void Awake()
        {
            // kare hızı Performans'ta (2026-12-14): Orta/Yüksek her yerde 60, Düşük kademe menüde 30
            Screen.sleepTimeout = SleepTimeout.NeverSleep; // düşünürken ekran kararmasın
            Ayarlar.Yukle();
        }

        void Start()
        {
            BildirimBaslat();
            KayitYukle();
            EvDugmeKur(); // meta ev: OYNA yanında Evim kartı (Aşama 5, tur 9 · B)
            // bulut kaydı (2026-12-16): buluttaki ilerleme daha ileriyse yalnız ana menüdeyken uygulanır, ekranlar yenilenir
            BulutKayit.Uygulanabilir = () => anaEkran != null && anaEkran.gameObject.activeSelf && (yonetici == null || !yonetici.Aktif);
            BulutKayit.Yuklendi += BulutYuklendi;
            BulutKayit.Baslat();
            oynaDugmesi.tiklandi.AddListener(Oyna);
            if (anaIpucuDugmesi != null) anaIpucuDugmesi.tiklandi.AddListener(DukkanAc);
            bolumlerDugmesi.tiklandi.AddListener(HaritayaGec);
            if (harita != null)
            {
                harita.Secildi += SeviyeSec;
                harita.geriDugmesi.tiklandi.AddListener(() => { Gotur(harita.transform as RectTransform, () => harita.gameObject.SetActive(false)); AnaEkranaDon(); });
            }
            ayarlarDugmesi.tiklandi.AddListener(AyarlariAc);
            PanolariBagla();
            YakinBagla();
            GunlukBaslat();
            SiralamaBaslat();
            AlbumBaslat();
            if (evKamerasi != null)
            {
                evKamerasi.ZoomDegisti += ZoomGoster; ZoomGoster(evKamerasi.Zoom);
                if (zoomDugmesi != null) zoomDugmesi.tiklandi.AddListener(() => evKamerasi.ZoomAyarla(1f));
            }
            durdurDugmesi.tiklandi.AddListener(Duraklat);
            ipucuDugmesi.tiklandi.AddListener(IpucuVer);
            devamDugmesi.tiklandi.AddListener(Devam);
            evDugmesi.tiklandi.AddListener(BitistenEve);
            tekrarDugmesi.tiklandi.AddListener(() => { if (Mesgul()) return; BitisiKapat(); yonetici.Kur(Veri); BolumeGec(true); });
            kazaTekrarDugmesi.tiklandi.AddListener(() => { if (Mesgul()) return; KazaKapat(); YenidenDene(); });
            kazaEvDugmesi.tiklandi.AddListener(() => { if (Mesgul()) return; KazaKapat(); BolumuKapat(); HaritayaDon(); });
            if (kazaIpucuDugmesi != null) kazaIpucuDugmesi.tiklandi.AddListener(() => { if (Mesgul()) return; bedavaIpucuVerildi = true; KazaKapat(); YenidenDene(bedavaIpucu: true); });
            yonetici.OgretimBitti += OgretimBitti;
            yonetici.Basarildi += BolumBitti;
            yonetici.EkSureTeklifi += EkSureTeklif;
            yonetici.KazaOldu += KazaGoster;
            yonetici.HasarOldu += HasarGoster;
            yonetici.PlanDegisti += PlanGoster;
            if (gorevKarti != null) gorevKarti.tiklandi.AddListener(() => GorevAc(3.5f));

            bolumEkrani.gameObject.SetActive(false);
            bitisEkrani.gameObject.SetActive(false);
            kazaEkrani.gameObject.SetActive(false);
            if (harita != null) harita.gameObject.SetActive(false);
            // can sistemi kapalıyken can göstergeleri görünmez
            if (kalpler.Length > 0 && kalpler[0] != null) kalpler[0].transform.parent.gameObject.SetActive(canSistemi);
            if (canSayisi != null) canSayisi.transform.parent.gameObject.SetActive(canSistemi);
            Magaza.Baslat();
            // MEKANSUZ logo, sonra ana menü; ilk açılışta yaş kapısı (2026-12-16), sonra reklam izni (Avrupa'da form)
            StudyoAcilisi.Oynat(() => { AnaEkranaDon(ilk: true); YasKapisi.Sor(Reklam.Baslat); });
        }

        void OnDestroy()
        {
            SiralamaBirak(); BulutKayit.Yuklendi -= BulutYuklendi;
            YakinBirak();
            if (yonetici == null) return;
            yonetici.Basarildi -= BolumBitti; yonetici.EkSureTeklifi -= EkSureTeklif; yonetici.KazaOldu -= KazaGoster; yonetici.HasarOldu -= HasarGoster; yonetici.PlanDegisti -= PlanGoster;
            if (evKamerasi != null) evKamerasi.ZoomDegisti -= ZoomGoster;
            Ayarlar.Degisti -= AyarYazilari; Dil.Degisti -= DilDegisti; Magaza.Degisti -= AyarYazilari;
            Magaza.Degisti -= GunlukMenuYenile; Magaza.IpucuGeldi -= MagazaIpucu; Magaza.YildizGeldi -= MagazaYildiz; Reklam.OdulluYuklendi -= OdulluReklamGeldi;
            Time.timeScale = 1f;
        }

        /// Ana ekrandan ya da "Tekrar"dan bölüme giriş (yeni deneme: kaza sayısı sıfırlanır).
        void BolumeGec(bool yeniDeneme)
        {
            var v = Veri; if (v == null) return;
            BildirimKapat();
            Dokunma.Kilitli = true;
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            // ana ekranda gezinen kamera bölümün odağına (çocuk + hedef) yumuşakça döner
            MenuGoster(false);
            if (evKamerasi != null) { evKamerasi.gezin = false; evKamerasi.kontrol = true; evKamerasi.MerkezeDon(); }
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.3f);
            if (yeniDeneme) { yonetici.kazaSayisi = 0; seviyeKaza = 0; bedavaIpucuVerildi = false; }
            YakinSifirla();
            pencereVeri = null;
            IpucuSeriBaslat();
            bolumSure = 0f; // haftalık sıralamanın hız payı için
            Analiz.SeviyeBasladi(bolumNo + 1); Analiz.Iz($"sv{bolumNo + 1:00} basladi");
            bolumYazisi.text = Dil.F("oyun.seviye", "Seviye {0}", bolumNo + 1);
            gorevYazisi.text = v.gorev.ToString();
            if (gorevSimge != null) { gorevSimge.sprite = v.gorevSimge; gorevSimge.enabled = v.gorevSimge != null; }
            ipucuSayisi.text = ipucu.ToString();
            KalpleriGoster();
            Tween.Delay(this, 0.85f, t =>
            {
                t.bolumEkrani.gameObject.SetActive(true);
                Getir(t.bolumEkrani, 0f);
                // plan anı (2026-12-15): çocuk kameraya bakıp kıkırdar, hedefini gösterir; sonra plan kartı ve oyun
                float plan = yeniDeneme ? t.yonetici.PlanAni() : 0f;
                Tween.Delay(t, plan, u =>
                {
                    u.GorevAc(5f, true);
                    u.yonetici.Baslat();
                    Dokunma.Kilitli = false;
                    u.YakinIpucuPlanla();
                    u.OgretimBaslat();
                }, useUnscaledTime: true);
            }, useUnscaledTime: true); // dokunma kilitliyken zaman durursa (arka plan) akış takılmasın
        }

        /// Kazadan sonra aynı bölüm baştan (kaza sayısı korunur: yıldızı etkiler).
        /// Seviye 1–10 öğretim bölgesi (ilk oturum, 2026-12-15): takılma yardımı ve kazadan sonra Temiz ev yıldızının geri gelmesi.
        bool OgretimBolgesi => bolumNo < 10;
        int seviyeKaza; bool bedavaIpucuVerildi;

        void YenidenDene(bool bedavaIpucu = false)
        {
            Dokunma.Kilitli = true;
            // öğretim bölgesinde kazadan sonraki deneme temiz başlar: Temiz ev yıldızı yeniden kazanılabilir
            if (OgretimBolgesi) yonetici.kazaSayisi = 0;
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.35f);
            yonetici.Kur(Veri);
            IpucuSeriBaslat(); // aynı seviye: ipucu durumu korunur
            // plan kartı (2026-12-14): kazadan sonra baştan başlarken ilk planın yazısı ve simgesi geri gelir, kart açılır
            var v = Veri;
            if (v != null && gorevYazisi != null)
            {
                gorevYazisi.text = v.gorev.ToString();
                if (gorevSimge != null) { gorevSimge.sprite = v.gorevSimge; gorevSimge.enabled = v.gorevSimge != null; }
                GorevAc(5f, true);
            }
            bool yazili = !bedavaIpucu && OgretimBolgesi && seviyeKaza >= 2;
            Tween.Delay(this, 0.45f, t =>
            {
                t.yonetici.Baslat(); Dokunma.Kilitli = false;
                t.OgretimBaslat();
                if (bedavaIpucu) t.Tween_BedavaIpucu();
                else if (yazili) t.Tween_YaziliIpucu();
            }, useUnscaledTime: true);
        }

        /// Bedava ipucu (kazadan sonra bir kez): ipucu hakkı düşmez; seviye için ödenmiş sayılır (sonraki basışlar da bedava).
        void Tween_BedavaIpucu() => Tween.Delay(this, 0.9f, t =>
        {
            if (!t.yonetici.Aktif) return;
            if (!t.ipucuOdendi) { t.ipucuOdendi = true; t.yonetici.oncekiIpucu = true; Kayit.SetInt(KIpucuOdendi, 1); Kayit.Save(); }
            t.IpucuVer();
            Ses.Cal(Ses.Tur.Isilti, 0.5f, 1.2f);
        }, useUnscaledTime: true);

        /// İkinci kazadan sonra: şu anki adımın yazılı ipucu kendiliğinden (ipucu kullanılmış sayılmaz).
        void Tween_YaziliIpucu() => Tween.Delay(this, 1.4f, t =>
        {
            if (!t.yonetici.Aktif) return;
            var m = t.yonetici.IpucuMetni();
            if (!string.IsNullOrEmpty(m)) t.Bildir(m);
        }, useUnscaledTime: true);

        // ---------------- sürükleme öğreticisi (Seviye 1, 2026-12-15) ----------------
        /// Bölüm verisinde öğretim varsa ve seviye daha önce bitirilmediyse el animasyonu başlar; bitirildiyse çocuk beklemez.
        void OgretimBaslat()
        {
            // yeni mekaniğin ilk gösterimi (Dünya 2/3): ilk oynayışta yazılı ipucu kendiliğinden (2026-12-19)
            if (yonetici != null && Veri != null && Veri.yeniMekanik && YildizOku(bolumNo) == 0)
                Tween.Delay(this, 5.4f, t =>
                {
                    if (!t.yonetici.Aktif || !t.bolumEkrani.gameObject.activeSelf) return;
                    var m = t.yonetici.IpucuMetni();
                    if (!string.IsNullOrEmpty(m)) t.Bildir(m);
                }, useUnscaledTime: true);
            if (yonetici == null || !yonetici.OgretimBekliyor) return;
            var v = Veri;
            if (surukleOgretici == null || v == null || YildizOku(bolumNo) > 0) { yonetici.OgretimAtla(); return; }
            var a = Etkilesimli.Bul(v.ogretEsya); var b = Etkilesimli.Bul(v.ogretYer);
            if (a == null || b == null) { yonetici.OgretimAtla(); return; }
            float boy = a is SurukleEsya se ? se.boy * 0.6f : 0.1f;
            Tween.Delay(this, 1.2f, t =>
            {
                if (t.yonetici.OgretimBekliyor && t.bolumEkrani.gameObject.activeSelf)
                    t.surukleOgretici.Goster(a.transform, boy, b.transform, 0.05f, Dil.T("ogretim.surukle", "Vazoyu rafa sürükle"));
            }, useUnscaledTime: true);
        }

        void OgretimBitti() { if (surukleOgretici != null) surukleOgretici.Gizle(); }

        void BolumuKapat()
        {
            BildirimKapat();
            if (surukleOgretici != null) surukleOgretici.Gizle();
            GeceGorusu.Kapat(); // menü / harita / bitiş panosu gri kalmaz
            if (bolumEkrani.gameObject.activeSelf) Gotur(bolumEkrani, () => bolumEkrani.gameObject.SetActive(false));
        }

        /// Bir ipucu o denemenin bütün kademelerini açar (ilk dokunuşta 1 ipucu düşer, sonraki kademeler bedava).
        void IpucuVer()
        {
            if (!ipucuOdendi && ipucu <= 0 && dukkanPano?.ekran != null) { DukkanAc(); return; } // ipucu dükkânı (2026-12-14)
            if (!ipucuOdendi && ipucu <= 0)
            {
                // ipucu bitti (2026-12-13): reklam hazırsa ilk dokunuş sorar, 4 sn içinde ikinci dokunuş kısa reklamı oynatır (+1 ipucu)
                if (Reklam.OdulluHazir)
                {
                    if (Time.unscaledTime - reklamSorusu < 4f) { reklamSorusu = -99f; OdulluIpucu(); return; }
                    reklamSorusu = Time.unscaledTime;
                    Salla(ipucuDugmesi.transform);
                    Bildir(Dil.T("ipucu.reklam", "İpucun kalmadı! Kısa bir reklam izleyip +1 ipucu almak için yeniden dokun."));
                    return;
                }
                Salla(ipucuDugmesi.transform);
                Bildir(Dil.T("ipucu.bittiIlk", "İpucun kalmadı! İpucu kullanmadan ilk kez bitirdiğin her seviye +1 ipucu verir."));
                return;
            }
            if (!yonetici.IpucuVer()) { Salla(ipucuDugmesi.transform); if (yonetici.Aktif) Bildir(yonetici.IpucuYazisi ?? Dil.T("ipucu.yol", "Parlayan eşyayı noktalı yolun gösterdiği yere götür.")); return; }
            // seviyeye özel yazılı ipucu (2026-12-13 kullanıcı kararı: kamera o yana bakmıyorsa parlama görünmüyordu)
            Bildir(yonetici.IpucuYazisi ?? Dil.T("ipucu.yol", "Parlayan eşyayı noktalı yolun gösterdiği yere götür."));
            if (!ipucuOdendi) { ipucuOdendi = true; yonetici.oncekiIpucu = true; Kayit.SetInt(KIpucuOdendi, 1); ipucu--; IpucuKaydet(); Analiz.IpucuKullanildi(bolumNo + 1, ipucu); if (ipucu <= 0) IpucuBittiIsaretle(); }
            ipucuSayisi.text = ipucu.ToString();
            Tween.PunchScale(ipucuSayisi.transform.parent, Vector3.one * 0.4f, 0.35f, 8);
            Ses.Cal(Ses.Tur.Tik);
        }

        float reklamSorusu = -99f;

        /// Ödüllü reklam: izlenirse +1 ipucu ve ipucu hemen verilir. Reklam sırasında oyun durur.
        void OdulluIpucu()
        {
            float eski = Time.timeScale; Time.timeScale = 0f;
            Reklam.OdulluGoster("ipucu", izledi =>
            {
                Time.timeScale = duraklatildi ? 0f : eski;
                if (!izledi) { Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
                ipucu++; IpucuKaydet();
                ipucuSayisi.text = ipucu.ToString();
                IpucuVer();
            });
        }

        // yanlışlıkla ilerleme kaybı ve bulut kaydıyla çakışma riski olmasın.

        // ---- görev kartı (telefon testi 2026-12-13, kullanıcı kararı: balon kalır, üst yazı kısalır)
        // Kart bölüm başında açık görünür, sonra yalnız simgeye küçülür (çocuğun hedefini balon zaten gösteriyor); dokununca açılır.
        float gorevGenis = GorevTamGenis, gorevSimgeX = GorevSimgeTamX; Sequence gorevTw;
        public const float GorevTamGenis = 660f, GorevSimgeTamX = -250f;
        void GorevAc(float sure, bool hemen = false)
        {
            if (gorevKarti == null || gorevYazisi == null) return;
            var k = (RectTransform)gorevKarti.transform;
            // tam ölçüler sabit (SahneKurucu ile aynı): sahneden okumak, sahne küçülmüş hâliyle kaydedilince kartı kalıcı bozuyordu
            // (telefon testi 2026-12-15: kart simge boyunda kaldı, yazı taşıp simgenin altında görünüyordu)
            gorevGenis = GorevTamGenis; gorevSimgeX = GorevSimgeTamX;
            gorevTw.Stop();
            if (hemen) GorevDuzen(1f);
            if (gorevSimge == null || !gorevSimge.enabled) { GorevDuzen(1f); return; } // simgesiz görev küçülmez (boş kart kalmasın)
            gorevTw = Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Custom(this, hemen ? 1f : gorevOran, 1f, hemen ? 0.01f : 0.3f, (t, o) => t.GorevDuzen(o), Ease.OutBack, useUnscaledTime: true))
                .ChainDelay(sure)
                .Chain(Tween.Custom(this, 1f, 0f, 0.35f, (t, o) => t.GorevDuzen(o), Ease.InOutCubic, useUnscaledTime: true));
        }
        float gorevOran = 1f;

        /// Zincirde çocuğun planı değişti (telefon testi 3, 2026-12-14: 8. bölümde yalnız balık simgesi kalıyor, çocuğun nereye
        /// yöneldiği anlaşılmıyordu): görev kartı yeni hedefin yazısı ve simgesiyle yeniden açılır, birkaç saniye sonra simgeye küçülür.
        void PlanGoster(string metin, Sprite simge)
        {
            if (gorevYazisi == null) { Bildir(metin); return; }
            gorevYazisi.text = metin;
            if (gorevSimge != null && simge != null) { gorevSimge.sprite = simge; gorevSimge.enabled = true; }
            GorevAc(4.5f);
            if (gorevKarti != null) Tween.PunchScale(gorevKarti.transform, Vector3.one * 0.08f, 0.35f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.6f);
        }
        /// o = 1: tam kart (simge + yazı), o = 0: yalnız simge (yuvarlak küçük kart).
        void GorevDuzen(float o)
        {
            gorevOran = o;
            var k = (RectTransform)gorevKarti.transform; float kucuk = 130f;
            k.sizeDelta = new Vector2(Mathf.LerpUnclamped(kucuk, gorevGenis, o), k.sizeDelta.y);
            var c = gorevYazisi.color; c.a = Mathf.Clamp01(o * 1.6f - 0.6f); gorevYazisi.color = c;
            if (gorevSimge != null) { var p = gorevSimge.rectTransform.anchoredPosition; p.x = Mathf.LerpUnclamped(0f, gorevSimgeX, o); gorevSimge.rectTransform.anchoredPosition = p; }
        }

        /// Kısa bildirim balonu (ekranın altında; uzun yazı daha uzun kalır).
        void Bildir(string metin)
        {
            if (bildirim == null) return;
            bildirimKok = bildirim;
            bildirimYazi.text = metin;
            // balon yazıya göre uzar (yazılı ipucu 2-3 satır olabilir; yazı balondan taşmaz), uzun yazı daha uzun kalır
            bildirimYazi.enableAutoSizing = false; bildirimYazi.fontSize = 44;
            var yr = bildirimYazi.rectTransform;
            float boy = Mathf.Max(120f, bildirimYazi.GetPreferredValues(metin, yr.rect.width, 0f).y + 10f);
            yr.sizeDelta = new Vector2(yr.sizeDelta.x, boy);
            bildirim.sizeDelta = new Vector2(bildirim.sizeDelta.x, boy + 40f);
            float kal = Mathf.Clamp(1.2f + metin.Length * 0.055f, 2.6f, 7f);
            bildirim.gameObject.SetActive(true); bildirim.SetAsLastSibling();
            bildirimTw.Stop(); Tween.StopAll(bildirim);
            bildirim.localScale = Vector3.zero;
            bildirimTw = Tween.Scale(bildirim, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(bildirim, Vector3.zero, 0.2f, Ease.InBack, startDelay: kal, useUnscaledTime: true).OnComplete(bildirim, b => b.gameObject.SetActive(false));
        }

        string EmekMetni()
        {
            string B(string t) => "<size=46><b>" + t + "</b></size>\n";
            return B("Mischief at Home") + "Mekansuz Games\n\n" +
                B(Dil.T("emek.yazi", "Yazı tipi")) + "Baloo 2 · Ek Type, Noto Sans · Google (SIL Open Font License 1.1)\n\n" +
                B(Dil.T("emek.model", "Modeller")) +
                Dil.T("emek.cocuk", "Çocuk karakteri") + ": Guilherme Navarro (CC BY 4.0, Sketchfab)\n" +
                Dil.T("emek.kedi", "Kedi") + ": blam (CC BY 4.0, Sketchfab)\n" +
                Dil.T("emek.mobilya", "Mobilyalar") + ": KayKit Furniture Bits · Kay Lousberg (CC0)\n\n" +
                B(Dil.T("emek.animasyon", "Animasyonlar")) + "Mixamo (Adobe)\n\n" +
                B(Dil.T("emek.ses", "Sesler")) + "Kenney: Impact, Interface, RPG, Digital Audio (CC0)\n" +
                Dil.T("emek.cocukSesi", "Çocuk sesi") + ": wolfdoctor (CC BY 4.0, Freesound); SkyRaeVoicing (CC BY 3.0, Freesound); datari, OBXJohn, Nakhas, SpliceSound, royal.cline1, CuboRodante (CC0, Freesound)\n" +
                Dil.T("emek.kediSesi", "Kedi sesleri") + ": RaspberryTickle, FunWithSound, medyk3D, skymary, PolterKaist, tuberatanka, Zabuhailo (CC0, Freesound)\n" +
                Dil.T("emek.konfeti", "Kutlama sesleri") + ": audiosmedia, Qvantor (CC0, Freesound)\n" +
                Dil.T("emek.efekt", "Tepki sesleri") + ": \"Slide Whistle, Descending, A\" · InspectorJ, www.jshaw.co.uk (CC BY 4.0, Freesound); magnuswaker, craigsmith (CC0, Freesound)\n\n" +
                B(Dil.T("emek.muzik", "Müzik")) + "\"Curious Critters\", \"Deliciously Sour\" · Matthew Pablo, www.matthewpablo.com (CC BY 3.0, OpenGameArt)\n\n" +
                B(Dil.T("emek.arac", "Araçlar")) + "Unity · PrimeTween\n";
        }

        /// Android geri tuşu (Input System'de Escape): açık panoyu kapatır, bölümde mola verir, haritadan ana ekrana döner,
        /// ana ekranda iki kez basınca çıkar.
        void Update()
        {
            SiralamaZaman(); EvMenuGuncelle();
            var k = Keyboard.current;
            if (k == null || !k.escapeKey.wasPressedThisFrame) return;
            if (EvGeri()) return; // Evim açıkken: kartpostal → oturum → Düzenle → kapat
            if (GunlukGeri()) return;
            if (Acik(emekEkrani)) { EmekKapat(); return; }
            if (Acik(ayarlarEkrani)) { AyarlariKapat(); return; }
            if (YakinKapat(false)) return;
            if (duraklatildi) { DevamEt(); return; }
            if (Dokunma.Kilitli) return; // geçiş sürüyor
            if (Acik(kazaEkrani)) { if (Mesgul()) return; KazaKapat(); BolumuKapat(); HaritayaDon(); return; }
            if (Acik(bitisEkrani)) { BitistenEve(); return; }
            if (bolumEkrani.gameObject.activeSelf) { Duraklat(); return; }
            if (harita != null && harita.gameObject.activeSelf)
            {
                Gotur(harita.transform as RectTransform, () => harita.gameObject.SetActive(false)); AnaEkranaDon(); return;
            }
            if (anaEkran.gameObject.activeSelf)
            {
                if (cikisOnay > 0f && Time.unscaledTime - cikisOnay < 2.5f) { Application.Quit(); return; }
                cikisOnay = Time.unscaledTime;
                Bildir(Dil.T("ana.cikisOnay", "Çıkmak için tekrar bas"));
            }
        }

        /// Uygulama arka plana gidince bölüm molaya girer (dönünce ağır çekim kaldığı yerden hemen sürmesin).
        // tam ekran reklam uygulamayı arka plana atar: o an mola panosu açılmasın
        void OnApplicationPause(bool durdu) { BildirimDurum(durdu); if (durdu) sureAtla = true; if (durdu && !Reklam.Gosteriyor) Duraklat(); }
        void OnApplicationFocus(bool odak) { if (!odak) sureAtla = true; if (!odak && !Application.isEditor && !Reklam.Gosteriyor) Duraklat(); }

        static void Salla(Transform t) { Tween.PunchLocalRotation(t, new Vector3(0, 0, 10), 0.4f, 8, useUnscaledTime: true); Titresim.Cal(Titresim.Tur.Uyari); Ses.Cal(Ses.Tur.Tik, 0.6f, 0.7f); }

        // ---------------- bildirim kapatma (2026-12-14 telefon testi) ----------------
        static RectTransform bildirimKok;
        /// Ekran/bağlam değişince (pano, harita, menü, bölüme giriş/çıkış, duraklatma, yakından bakış, ödül kutusu) açık bildirim
        /// beklemeden kaybolur: eski ekranın sözü yeni ekranda asılı kalmasın. Ortak giriş/çıkış ve pano açma bunu çağırır.
        static void BildirimKapat()
        {
            if (bildirimKok == null || !bildirimKok.gameObject.activeSelf) return;
            Tween.StopAll(bildirimKok);
            bildirimKok.localScale = Vector3.zero;
            bildirimKok.gameObject.SetActive(false);
        }

        // ---------------- Ortak giriş/çıkış ----------------
        /// Ekrandaki öğeleri sırayla "pıt pıt" getirir (ekran kökünün doğrudan çocukları).
        static void Getir(RectTransform kok, float gecikme)
        {
            BildirimKapat();
            int i = 0;
            foreach (Transform c in kok)
            {
                if (!c.gameObject.activeSelf) continue;
                c.localScale = Vector3.zero;
                Tween.Scale(c, Vector3.one, 0.45f, Ease.OutBack, startDelay: gecikme + i * 0.07f, useUnscaledTime: true);
                i++;
            }
        }

        static void Gotur(RectTransform kok, System.Action bitti)
        {
            BildirimKapat();
            int i = 0, n = 0;
            foreach (Transform c in kok) if (c.gameObject.activeSelf) n++;
            if (n == 0) { bitti?.Invoke(); return; }
            foreach (Transform c in kok)
            {
                if (!c.gameObject.activeSelf) continue;
                int no = i;
                Tween.Scale(c, Vector3.zero, 0.22f, Ease.InBack, startDelay: i * 0.04f, useUnscaledTime: true).OnComplete(() => { if (no == n - 1) bitti?.Invoke(); });
                i++;
            }
        }
    }
}
