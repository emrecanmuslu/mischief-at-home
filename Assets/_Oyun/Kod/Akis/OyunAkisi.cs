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
        [Tooltip("Ana ekranın sağ üstündeki yıldız sayacı (harcanabilir yıldız); dokununca yıldız dükkânı açılır (2026-12-21)")]
        public KeceDugme anaYildizDugmesi;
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
        [Tooltip("İpucu düğmesinin köşesindeki turuncu '+': ipucu dükkânını açar (mobil test 2, 2026-12-21)")]
        public KeceDugme ipucuArtiDugmesi;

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
        [Tooltip("Ana menü orta alanı (V2 Bayraklı yay, 2026-12-21): dünya flamaları ve dikilen ilerleme yayı")]
        public AnaMenuFlamalar anaFlamalar;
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
            // kare hızı Performans'ta (paket 1, 2026-12-21): oyunda 60, menüde ve panolar açıkken 30
            Screen.sleepTimeout = SleepTimeout.NeverSleep; // düşünürken ekran kararmasın
            Ayarlar.Yukle();
            Performans.PanoSorgu = PerfPanoAcik;
            Performans.KameraKaydet(dunyaKamera); // MSAA'lı kademede FXAA kapanır
            GorevKartiRT = gorevKarti != null ? (RectTransform)gorevKarti.transform : null;
        }

        /// Üstteki görev (plan) kartı: mekanik katmanındaki üst rozetler (kayıt "4 sn önce") ona binmesin diye altına dizilir.
        public static RectTransform GorevKartiRT { get; private set; }

        /// Oyun içinde tam dikkat isteyen pano açık mı (mola, ayarlar, emek, günlük panoları, bitiş ve kaza panoları): açıkken 30 kare.
        bool PerfPanoAcik() => PanoAcikMi
            || (duraklatEkrani != null && duraklatEkrani.gameObject.activeSelf)
            || (ayarlarEkrani != null && ayarlarEkrani.gameObject.activeSelf)
            || (emekEkrani != null && emekEkrani.gameObject.activeSelf)
            || (bitisEkrani != null && bitisEkrani.gameObject.activeSelf)
            || (kazaEkrani != null && kazaEkrani.gameObject.activeSelf)
            || YuklemeEkrani.Acik; // O2 (2026-12-22): yükleme örtüsünün ısıtma kareleri ölçülmez; örtü kalkınca yeni 2,5 sn'lik pay başlar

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
            // yıldız sayaçları (ana ekran, Bölümler, Evim) aynı yıldız dükkânını açar ve aynı bakiyeyi gösterir (2026-12-21)
            if (anaYildizDugmesi != null) anaYildizDugmesi.tiklandi.AddListener(YildizDukkanAc);
            if (harita != null && harita.yildizDugmesi != null) harita.yildizDugmesi.tiklandi.AddListener(YildizDukkanAc);
            Ev.Degisti += YildizSayaclariYaz;
            bolumlerDugmesi.tiklandi.AddListener(HaritayaGec);
            if (anaFlamalar != null) { anaFlamalar.DunyaSecildi += HaritayaGec; anaFlamalar.Bildir += Bildir; }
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
            durdurDugmesi.kilitteDe = true; // kayıt izlenirken (dokunma kilitli) de mola verilebilsin; Duraklat kilitli geçişlerde açmaz
            ipucuDugmesi.tiklandi.AddListener(IpucuVer);
            if (ipucuArtiDugmesi != null) ipucuArtiDugmesi.tiklandi.AddListener(DukkanAc); // "+": ipucu dükkânı (yıldız sayacındaki gibi)
            devamDugmesi.tiklandi.AddListener(Devam);
            evDugmesi.tiklandi.AddListener(BitistenEve);
            tekrarDugmesi.tiklandi.AddListener(() => { if (sandikAkisi || Mesgul()) return; BitisiKapat(); IzinAdimi(() => BolumeGir(true)); }); // Revize 4b: yükleme ekranıyla, kurulum örtü altında; D-1: izin adımı Tekrar'da da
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
            // Magaza.Baslat yaş kapısından sonra (YasSonrasi, A3d)
            // MEKANSUZ logo, sonra ana menü; ilk açılışta yaş kapısı (2026-12-16). A3 ilk oturum (2026-12-22): 1. seviye bitmemişse
            // menü yok, yaş kapısından sonra doğrudan Seviye 1; izin formu 1. seviye bitince (OyunAkisi.IlkOturum)
            StudyoAcilisi.Oynat(IlkAcilisAkisi);
        }

        void OnDestroy()
        {
            if (Performans.PanoSorgu == PerfPanoAcik) Performans.PanoSorgu = null;
            SiralamaBirak(); BulutKayit.Yuklendi -= BulutYuklendi;
            YakinBirak();
            if (yonetici == null) return;
            yonetici.Basarildi -= BolumBitti; yonetici.EkSureTeklifi -= EkSureTeklif; yonetici.KazaOldu -= KazaGoster; yonetici.HasarOldu -= HasarGoster; yonetici.PlanDegisti -= PlanGoster;
            if (evKamerasi != null) evKamerasi.ZoomDegisti -= ZoomGoster;
            Ayarlar.Degisti -= AyarYazilari; Dil.Degisti -= DilDegisti; Magaza.Degisti -= AyarYazilari;
            Magaza.Degisti -= GunlukMenuYenile; Magaza.IpucuGeldi -= MagazaIpucu; Magaza.YildizGeldi -= MagazaYildiz; Reklam.OdulluYuklendi -= OdulluReklamGeldi;
            Magaza.Degisti -= DukkanMagazaDegisti; Ev.Degisti -= YildizSayaclariYaz;
            Time.timeScale = 1f;
        }

        // bölüme giriş (menü, harita, Sonraki, Tekrar, Baştan): OyunAkisi.Giris.cs (Revize 4b)

        /// Kazadan sonra aynı bölüm baştan (kaza sayısı korunur: yıldızı etkiler).
        /// Seviye 1–10 öğretim bölgesi (ilk oturum, 2026-12-15): takılma yardımı ve kazadan sonra Temiz ev yıldızının geri gelmesi.
        bool OgretimBolgesi => bolumNo < 10;
        int seviyeKaza; bool bedavaIpucuVerildi;

        void YenidenDene(bool bedavaIpucu = false)
        {
            GecisPencereleriKapat();
            Dokunma.Kilitli = true;
            if (!bedavaIpucu && ZorSeviyeIpucu()) bedavaIpucu = true; // Seviye 8: ilk kazadan sonra ipucu kendiliğinden (A3 ilk oturum)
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
                t.HadiAni();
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
            t.ipucuOtomatik = true; t.IpucuVer(); t.ipucuOtomatik = false;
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
            PlanBitir(); IpucuTuruKes(); if (kameraFiltresi != null) kameraFiltresi.BolumEtiketiKapat();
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
            if (!ipucuOtomatik) IpucuTuru();
            if (!ipucuOdendi) { ipucuOdendi = true; yonetici.oncekiIpucu = true; Kayit.SetInt(KIpucuOdendi, 1); ipucu--; IpucuKaydet(); Analiz.IpucuKullanildi(bolumNo + 1, ipucu); if (ipucu <= 0) IpucuBittiIsaretle(); }
            ipucuSayisi.text = ipucu.ToString();
            Tween.PunchScale(ipucuSayisi.transform.parent, Vector3.one * 0.4f, 0.35f, 8);
            Ses.Cal(Ses.Tur.Tik);
        }

        float reklamSorusu = -99f;

        // ---- ipucu turu (kullanıcı kararı 2026-12-31): oyuncu ipucuna basınca süre durur (zaman akmaz, dokunma kapalı), kamera önce
        // başlangıcı (parlayan eşya), sonra bitişi (gideceği yer) gösterir, oyuncunun bakışına döner ve süre devam eder. Dokununca geçilir.
        // Kazadan sonraki bedava ipucu (kendiliğinden) turu açmaz. Parlama ve noktalı yol gerçek saatle atar, tur sırasında donmaz.
        bool ipucuTuru, ipucuOtomatik; int turKare; float turZaman = 1f; EvKamerasi.Bakis turBakis; Tween turTw;
        const float TurDon = 0.5f, TurBekle = 0.8f;

        void IpucuTuru()
        {
            if (evKamerasi == null || yonetici == null || !yonetici.Aktif || ipucuTuru || duraklatildi) return;
            var a = yonetici.IpucuBas; var b = yonetici.IpucuSon;
            if (a == null && b == null) return;
            if (a != null && b != null && (a.Value - b.Value).sqrMagnitude < 0.04f) b = null; // aynı yer: tek durak
            turTw.Stop();
            ipucuTuru = true; turKare = Time.frameCount;
            turZaman = Time.timeScale > 0f ? Time.timeScale : 1f; Time.timeScale = 0f; Dokunma.Kilitli = true;
            turBakis = evKamerasi.BakisAl();
            Vector3 ilk = a ?? b.Value; Vector3? ikinci = a != null ? b : null;
            evKamerasi.Don(evKamerasi.NoktaBakisi(ilk), TurDon);
            turTw = Tween.Delay(this, TurDon + TurBekle, t =>
            {
                if (ikinci == null) { t.IpucuTuruBitir(false); return; }
                t.evKamerasi.Don(t.evKamerasi.NoktaBakisi(ikinci.Value), TurDon);
                t.turTw = Tween.Delay(t, TurDon + TurBekle, k => k.IpucuTuruBitir(false), useUnscaledTime: true);
            }, useUnscaledTime: true);
        }

        /// Tur biter: kamera oyuncunun bakışına döner (atlanınca anında), sonra süre ve dokunma geri gelir.
        void IpucuTuruBitir(bool hemen)
        {
            if (!ipucuTuru) return;
            ipucuTuru = false; turTw.Stop();
            if (evKamerasi != null) { if (hemen) evKamerasi.BakisYukle(turBakis); else evKamerasi.Don(turBakis, TurDon); }
            turTw = Tween.Delay(this, hemen ? 0.12f : TurDon, t =>
            {
                if (t.duraklatildi) return; // mola açıldı: zamanı mola kapanınca ZamanAc verir
                if (Time.timeScale == 0f) Time.timeScale = t.turZaman;
                if (t.yonetici != null && t.yonetici.Aktif) Dokunma.Kilitli = false;
            }, useUnscaledTime: true);
        }

        /// Bölüm kapanırken (mola → Baştan, harita): tur ve süre geri verme iptal.
        void IpucuTuruKes() { ipucuTuru = false; turTw.Stop(); }

        void IpucuTuruDokunus()
        {
            if (!ipucuTuru || duraklatildi || Time.frameCount == turKare) return;
            var p = Pointer.current;
            if (p != null && p.press.wasPressedThisFrame) IpucuTuruBitir(true);
        }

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
        float gorevGenis = GorevTamGenis, gorevBoy = GorevKucuk, gorevSimgeX = GorevSimgeTamX; Sequence gorevTw;
        // Ölçüler (mobil test 2026-12-21: kart üstteki KAYIT/oda rozetlerine değiyordu, simetrik değildi, yazı ~27 pt'ye küçülüyordu):
        // kart ekranın orta ekseninde, üst kenarı KAYIT ve oda rozetlerinin (güvenli alan üstünden 200..266) 24 birim altında;
        // en geniş hâli o iki rozetin dış kenarlarıyla aynı hizada (64..1016). Kart yazıya göre daralır ve aşağı uzar; yazı en az 34 pt.
        public const float GorevTamGenis = 952f, GorevSimgeTamX = -400f, GorevUst = 290f, GorevKucuk = 130f;
        const float GorevKenar = 34f, GorevSimgeBoy = 84f, GorevAra = 22f, GorevDikey = 26f, GorevYazi = 42f, GorevYaziEnAz = 34f, GorevSatirArasi = -14f;
        /// Görev kartının tam açık yüksekliği (kadraj dışı sayacı kartın altına bu ölçüyle yerleşir).
        public float GorevTamBoy => gorevBoy;
        void GorevAc(float sure, bool hemen = false)
        {
            if (gorevKarti == null || gorevYazisi == null) return;
            GorevOlc();
            gorevTw.Stop();
            if (hemen) GorevDuzen(1f);
            if (gorevSimge == null || !gorevSimge.enabled) { GorevDuzen(1f); return; } // simgesiz görev küçülmez (boş kart kalmasın)
            gorevTw = Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Custom(this, hemen ? 1f : gorevOran, 1f, hemen ? 0.01f : 0.3f, (t, o) => t.GorevDuzen(o), Ease.OutBack, useUnscaledTime: true))
                .ChainDelay(sure)
                .Chain(Tween.Custom(this, 1f, 0f, 0.35f, (t, o) => t.GorevDuzen(o), Ease.InOutCubic, useUnscaledTime: true));
        }

        /// Kartın tam hâli yazıdan ölçülür (her açılışta; sahnedeki küçülmüş ölçü okunmaz): yazı önce 42 pt tek satır denenir,
        /// sığmazsa kaydırılır; 3 satırı aşarsa 34 pt'ye dek küçülür, yine sığmazsa kart aşağı uzar (yazı kart dışına taşmaz).
        void GorevOlc()
        {
            var k = (RectTransform)gorevKarti.transform;
            k.anchorMin = k.anchorMax = new Vector2(0.5f, 1f); k.pivot = new Vector2(0.5f, 1f); // üstten asılı: uzayınca aşağı büyür
            k.anchoredPosition = new Vector2(0f, -GorevUst);
            bool simge = gorevSimge != null && gorevSimge.enabled;
            var y = gorevYazisi; var yr = y.rectTransform;
            y.enableAutoSizing = false; y.textWrappingMode = TextWrappingModes.Normal; y.overflowMode = TextOverflowModes.Overflow;
            y.alignment = simge ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Midline; y.lineSpacing = GorevSatirArasi;
            float solPay = simge ? GorevSimgeBoy + GorevAra : 0f;
            float enFazla = GorevTamGenis - GorevKenar * 2f - solPay;
            string m = y.text; float boy = GorevYazi; Vector2 olcu;
            while (true)
            {
                y.fontSize = boy;
                float tek = y.GetPreferredValues(m, 99999f, 0f).x;
                float en = Mathf.Min(enFazla, tek + 2f);
                olcu = new Vector2(en, y.GetPreferredValues(m, en, 0f).y);
                if (olcu.y <= y.GetPreferredValues("A\nA\nA", en, 0f).y + 1f || boy <= GorevYaziEnAz) break;
                boy -= 2f;
            }
            // satırları dengele: satır sayısı aynı kalırken en dar genişlik (son satırda tek sözcük kalmasın, kart gereksiz geniş olmasın)
            if (olcu.x >= enFazla - 1f)
            {
                float yuk = olcu.y, alt = olcu.x * 0.4f, ust = olcu.x;
                for (int i = 0; i < 9; i++)
                {
                    float orta = (alt + ust) * 0.5f;
                    if (y.GetPreferredValues(m, orta, 0f).y <= yuk + 1f) ust = orta; else alt = orta;
                }
                olcu = new Vector2(Mathf.Min(enFazla, ust + 4f), yuk);
            }
            gorevGenis = GorevKenar * 2f + solPay + olcu.x;
            gorevBoy = Mathf.Max(GorevKucuk, olcu.y + GorevDikey * 2f);
            float sol = -gorevGenis * 0.5f + GorevKenar;
            yr.anchorMin = yr.anchorMax = yr.pivot = new Vector2(0.5f, 0.5f);
            yr.sizeDelta = new Vector2(olcu.x + 2f, olcu.y + 4f);
            yr.anchoredPosition = new Vector2(sol + solPay + olcu.x * 0.5f, 0f);
            if (gorevSimge != null)
            {
                var sr = gorevSimge.rectTransform; sr.anchorMin = sr.anchorMax = sr.pivot = new Vector2(0.5f, 0.5f);
                sr.sizeDelta = new Vector2(GorevSimgeBoy, GorevSimgeBoy); gorevSimge.preserveAspect = true;
                gorevSimgeX = sol + GorevSimgeBoy * 0.5f;
            }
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
        /// o = 1: tam kart (simge + yazı), o = 0: yalnız simge (yuvarlak küçük kart). Yazı kart neredeyse tam açılınca belirir
        /// (daralırken kart dışına taşmış görünmesin).
        void GorevDuzen(float o)
        {
            gorevOran = o;
            var k = (RectTransform)gorevKarti.transform;
            k.sizeDelta = new Vector2(Mathf.LerpUnclamped(GorevKucuk, gorevGenis, o), Mathf.Max(GorevKucuk * 0.5f, Mathf.LerpUnclamped(GorevKucuk, gorevBoy, o)));
            var c = gorevYazisi.color; c.a = Mathf.Clamp01((o - 0.7f) / 0.3f); gorevYazisi.color = c;
            if (gorevSimge != null) { var p = gorevSimge.rectTransform.anchoredPosition; p.x = Mathf.LerpUnclamped(0f, gorevSimgeX, o); p.y = 0f; gorevSimge.rectTransform.anchoredPosition = p; }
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

        /// Emeği geçenler + lisanslar (2026-12-26, yayın hazırlığı): CREDITS.md'deki bütün CC-BY atıfları (eser adı, yazar, kaynak,
        /// lisans; uyarlandığı belirtilir) ve kütüphane bildirimleri (MIT tam metni bir kez, Apache 2.0 bildirimi). Hukuki metinler
        /// (lisans adları ve metinleri) çevrilmez. Yazı kaydırma alanında; içerik boyu yazıya göre uzar, panodan taşmaz.
        string EmekMetni()
        {
            string B(string t) => "<size=46><b>" + t + "</b></size>\n";
            string K(string t) => "<size=30>" + t + "</size>\n";
            return B("Mischief at Home") + "Mekansuz Games\n" + K(Dil.T("ayarlar.bizeYaz", "Bize yaz") + ": " + Ayarlar.DestekAdresi) + "\n" +
                B(Dil.T("emek.yazi", "Yazı tipi")) + "Baloo 2 · Ek Type, Noto Sans · Google (SIL Open Font License 1.1)\n\n" +
                B(Dil.T("emek.model", "Modeller")) +
                Dil.T("emek.cocuk", "Çocuk karakteri") + ": \"Kid-character-fully-rigged\" · Guilherme Navarro (CC BY 4.0, Sketchfab)\n" +
                Dil.T("emek.anne", "Anne karakteri") + ": \"02_mujer_m\" · mgruosso (CC BY 4.0, Sketchfab)\n" +
                Dil.T("emek.baba", "Baba karakteri") + ": \"Casual Man Character\" · Bogdan Strielecki (CC BY 4.0, Sketchfab)\n" +
                Dil.T("emek.kedi", "Kedi") + ": \"cat animation\" · blam (CC BY 4.0, Sketchfab)\n" +
                Dil.T("emek.mobilya", "Mobilyalar") + ": KayKit Furniture Bits · Kay Lousberg (CC0)\n\n" +
                B(Dil.T("emek.animasyon", "Animasyonlar")) + "Mixamo (Adobe)\n\n" +
                B(Dil.T("emek.ses", "Sesler")) + "Kenney: Impact, Interface, RPG, Digital Audio (CC0)\n" +
                Dil.T("emek.cocukSesi", "Çocuk sesi") + ": \"Child Giggle\" · wolfdoctor (CC BY 4.0, Freesound); SkyRaeVoicing (#363579, CC BY 3.0, Freesound); datari, OBXJohn, Nakhas, SpliceSound, royal.cline1, CuboRodante, annapesceart (CC0, Freesound)\n" +
                Dil.T("emek.kediSesi", "Kedi sesleri") + ": RaspberryTickle, FunWithSound, medyk3D, skymary, PolterKaist, tuberatanka, Zabuhailo, Breviceps (CC0, Freesound)\n" +
                Dil.T("emek.konfeti", "Kutlama sesleri") + ": audiosmedia, Qvantor (CC0, Freesound)\n" +
                Dil.T("emek.efekt", "Tepki sesleri") + ": \"Slide Whistle, Descending, A\" · InspectorJ, www.jshaw.co.uk (CC BY 4.0, Freesound); magnuswaker, craigsmith (CC0, Freesound)\n" +
                Dil.T("emek.evSesi", "Ev ve kaza sesleri") + ": Freesound, OpenGameArt (CC0)\n\n" +
                B(Dil.T("emek.muzik", "Müzik")) + "\"Curious Critters\", \"Deliciously Sour\" · Matthew Pablo, www.matthewpablo.com (CC BY 3.0, OpenGameArt)\n" +
                "Music box · Aureolus_Omicron (CC0, OpenGameArt)\n\n" +
                K(Dil.T("emek.uyarlama", "Bazı modeller ve sesler oyuna uyarlandı (ölçek, renk, kesim, ses düzeyi).") + " creativecommons.org/licenses/by/4.0 · /by/3.0") + "\n" +
                B(Dil.T("emek.arac", "Araçlar")) + "Unity\n\n" +
                B(Dil.T("emek.lisanslar", "Lisanslar")) + LisansMetni;
        }

        /// Kütüphane bildirimleri: hukuki metin, çevrilmez.
        const string LisansMetni =
            "<size=32>" +
            "<b>MIT License</b>\n" +
            "NativeShare — Copyright (c) 2017 Süleyman Yasir KULA\n" +
            "UniTask — Copyright (c) 2019 Yoshifumi Kawai / Cysharp, Inc.\n" +
            "RevenueCat Purchases — Copyright (c) 2018 RevenueCat, Inc.\n" +
            "NaughtyAttributes — Copyright (c) 2017 Denis Rizov\n\n" +
            "Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the \"Software\"), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:\n" +
            "The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.\n" +
            "THE SOFTWARE IS PROVIDED \"AS IS\", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.\n\n" +
            "<b>Apache License 2.0</b>\n" +
            "Firebase SDK (App, Analytics, Crashlytics) — Copyright Google LLC\n" +
            "Google Mobile Ads Unity Plugin — Copyright Google LLC\n" +
            "Google Play Games Plugin for Unity — Copyright Google LLC\n" +
            "External Dependency Manager for Unity — Copyright Google LLC / Unity Technologies\n\n" +
            "Licensed under the Apache License, Version 2.0 (the \"License\"); you may not use these files except in compliance with the License. You may obtain a copy of the License at http://www.apache.org/licenses/LICENSE-2.0\n" +
            "Unless required by applicable law or agreed to in writing, software distributed under the License is distributed on an \"AS IS\" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied. See the License for the specific language governing permissions and limitations under the License.\n\n" +
            "<b>PrimeTween</b> — Copyright (c) Kyrylo Kuzyk (PrimeTween license)\n" +
            "<b>Google Mobile Ads SDK, User Messaging Platform</b> — Google (Google terms)\n" +
            "<b>Unity</b> — Unity Technologies\n" +
            "</size>";

        /// Android geri tuşu (Input System'de Escape): açık panoyu kapatır, bölümde mola verir, haritadan ana ekrana döner,
        /// ana ekranda iki kez basınca çıkar.
        void Update()
        {
            SiralamaZaman(); EvMenuGuncelle();
            PlanDokunus(); IpucuTuruDokunus();
            var k = Keyboard.current;
            if (k == null || !k.escapeKey.wasPressedThisFrame) return;
            if (EbeveynKapisi.Acik) { EbeveynKapisi.Vazgec(); return; } // ebeveyn kapısı (13 altı satın alma) her şeyin üstünde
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
        /// Ekrandaki öğeleri sırayla "pıt pıt" getirir (ekran kökünün doğrudan çocukları), eşit aralıkla.
        /// Sıra ekrandaki yere göre (2026-12-26, ana menü düğme sırası): yukarıdan aşağı, aynı sırada soldan sağa. Eskiden hiyerarşi
        /// sırasıydı: sonradan kurulan öğeler (sıralama rozeti, ipucu sayacı, Evim kartı) alt düğme sırasından SONRA geliyordu.
        static void Getir(RectTransform kok, float gecikme)
        {
            BildirimKapat();
            getirSira.Clear();
            foreach (Transform c in kok)
            {
                if (!c.gameObject.activeSelf) continue;
                Vector2 m = c is RectTransform r ? (Vector2)r.localPosition + r.rect.center : (Vector2)c.localPosition;
                getirSira.Add((c, Mathf.RoundToInt(m.y / 40f), m.x)); // 40 birimlik bant: aynı sıradaki öğeler bir arada
            }
            getirSira.Sort((a, b) => a.bant != b.bant ? b.bant.CompareTo(a.bant) : a.x.CompareTo(b.x));
            for (int i = 0; i < getirSira.Count; i++)
            {
                var c = getirSira[i].t;
                // öğenin kendi ölçek animasyonu (Oyna nabzı, Günlük kutusu) girişi ezmesin (2026-12-26 soğuk açılış): kökteki tween'ler
                // durur, bileşenler giriş bitene dek köke dokunmaz; giriş başlangıç değeri açıkça 0 (aradaki yazmalar sayılmaz)
                Tween.StopAll(c);
                c.localScale = Vector3.zero;
                GirisAnimasyonu.Basla(c);
                Tween.Scale(c, Vector3.zero, Vector3.one, 0.45f, Ease.OutBack, startDelay: gecikme + i * 0.07f, useUnscaledTime: true)
                    .OnComplete(c, GirisAnimasyonu.Bitti);
            }
            getirSira.Clear();
        }
        static readonly System.Collections.Generic.List<(Transform t, int bant, float x)> getirSira = new();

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
                if (GirisAnimasyonu.Suruyor(c)) { Tween.StopAll(c); GirisAnimasyonu.Birak(c); } // giriş yarıda: çıkışla çakışmasın
                Tween.Scale(c, Vector3.zero, 0.22f, Ease.InBack, startDelay: i * 0.04f, useUnscaledTime: true).OnComplete(() => { if (no == n - 1) bitti?.Invoke(); });
                i++;
            }
        }
    }
}
