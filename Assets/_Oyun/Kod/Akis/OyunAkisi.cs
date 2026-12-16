using System.IO;
﻿using PrimeTween;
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

        // ---------------- yerel kayıt (bölüm, en iyi yıldızlar) ----------------
        const string KayitBolum = "kayit.bolum", KayitYildiz = "kayit.yildiz.", KayitAcik = "kayit.acik", KayitIpucu = "kayit.ipucu", KayitBonus = "kayit.bonus.";

        /// Yıldız anahtarı seviyenin kimliğine (veri adı) bağlı: seviyeler yeniden sıralanınca yıldızlar kaymaz.
        static string YildizAnahtar(int i)
        {
            var l = BolumListesi.Ornek;
            return l != null && i >= 0 && i < l.bolumler.Length && l.bolumler[i] != null ? KayitYildiz + l.bolumler[i].name : KayitYildiz + i;
        }
        static int YildizOku(int i) => Mathf.Clamp(PlayerPrefs.GetInt(YildizAnahtar(i), 0), 0, 3);

        // Dünya 1 yeniden yazıldı (2026-12-15, yeni 40 seviyelik plan): eski ilerleme tek sefer silinir (oyun yayımlanmadı).
        // ipucu ve tek seferlik ödül kayıtları silinmez.
        const string KayitSurum = "kayit.surum"; const int GuncelKayitSurum = 2;

        void KayitYukle()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            if (PlayerPrefs.GetInt(KayitSurum, 0) < GuncelKayitSurum)
            {
                for (int i = 0; i < n; i++) PlayerPrefs.DeleteKey(YildizAnahtar(i));
                PlayerPrefs.DeleteKey(KayitBolum); PlayerPrefs.DeleteKey(KayitAcik);
                PlayerPrefs.SetInt(KayitSurum, GuncelKayitSurum); PlayerPrefs.Save();
            }
            bolumNo = Mathf.Clamp(PlayerPrefs.GetInt(KayitBolum, 0), 0, Mathf.Max(0, n - 1));
            // açılan en son seviye: eski kayıtta yoksa son oynanan seviyeden
            acik = Mathf.Clamp(Mathf.Max(PlayerPrefs.GetInt(KayitAcik, 0), bolumNo), 0, Mathf.Max(0, n - 1));
            // seviyeler yeniden sıralanınca (yıldızlar veri adına bağlı) eski 'acik' sırası kayar: yıldızlı en ileri seviyenin
            // bir sonrakisi her zaman açık olur (2026-12-14)
            int enIleri = -1;
            for (int i = 0; i < n; i++) if (YildizOku(i) > 0) enIleri = i;
            acik = Mathf.Clamp(Mathf.Max(acik, enIleri + 1), 0, Mathf.Max(0, n - 1));
            ipucu = Mathf.Clamp(PlayerPrefs.GetInt(KayitIpucu, IlkIpucu), 0, 9999); // satın alınan/hediye ipucu üst sınırı aşar; sınır yalnız bedava kazançta
            YildizTopla();
        }

        void YildizTopla()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            yildiz = 0;
            for (int i = 0; i < n; i++) yildiz += YildizOku(i);
            _ = SandikRekor; // sandık rekoru toplamla birlikte güncellenir
        }

        /// Bölüm bitti: en iyi yıldızı sakla; toplamda yalnız iyileşme sayılır. Kazanılan yeni yıldız sayısını döndürür.
        int KayitYildizYaz(int no, int kazanilan)
        {
            int eski = YildizOku(no);
            if (kazanilan <= eski) return 0;
            PlayerPrefs.SetInt(YildizAnahtar(no), kazanilan); PlayerPrefs.Save();
            return kazanilan - eski;
        }

        void KayitBolumYaz() { PlayerPrefs.SetInt(KayitBolum, bolumNo); PlayerPrefs.Save(); }

        /// Seviye bitti: bir sonraki seviye açılır (geri dönüp eski seviyeyi oynamak ilerlemeyi geri almaz).
        void AcikIlerlet()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            int yeni = Mathf.Clamp(bolumNo + 1, 0, n - 1);
            if (yeni <= acik) return;
            acik = yeni; PlayerPrefs.SetInt(KayitAcik, acik); PlayerPrefs.Save();
        }

        void IpucuKaydet() { PlayerPrefs.SetInt(KayitIpucu, ipucu); PlayerPrefs.Save(); AnaIpucuYaz(); }
        void AnaIpucuYaz() { if (anaIpucuSayisi != null) anaIpucuSayisi.text = ipucu.ToString(); }

        // ---- seviyenin ipucu durumu (denetim 2026-12-14): Baştan / kazadan sonra Tekrar ipucuyu sıfırlamaz. Aynı seviye
        // bitene ya da başka seviye başlayana kadar "ipucu kullanıldı" (ipucusuz yıldızı, +1 ipucu ödülü, sıralamanın +50'si) kalır;
        // ipucu o seviye için bir kez ödenir, yeniden başlatınca yeniden göstermek bedava. Uygulama kapansa da korunur.
        const string KIpucuSeviye = "ipucu.seviye", KIpucuOdendi = "ipucu.odendi", KIpucuOdul = "ipucu.odul.";

        /// Seviyeye giriş/yeniden deneme: başka seviyeyse ipucu durumu sıfırlanır, aynı seviyeyse korunur.
        void IpucuSeriBaslat()
        {
            var v = Veri; string ad = v != null ? v.name : bolumNo.ToString();
            if (PlayerPrefs.GetString(KIpucuSeviye, "") != ad)
            {
                PlayerPrefs.SetString(KIpucuSeviye, ad); PlayerPrefs.SetInt(KIpucuOdendi, 0); PlayerPrefs.Save();
            }
            ipucuOdendi = PlayerPrefs.GetInt(KIpucuOdendi, 0) == 1;
            yonetici.oncekiIpucu = ipucuOdendi;
        }

        /// Seviye bitti: sonraki deneme (Tekrar dahil) temiz başlar.
        void IpucuSeriBitir()
        {
            PlayerPrefs.DeleteKey(KIpucuSeviye); PlayerPrefs.SetInt(KIpucuOdendi, 0); PlayerPrefs.Save();
            ipucuOdendi = false;
        }

        void Awake()
        {
            // kare hızı Performans'ta (2026-12-14): Orta/Yüksek her yerde 60, Düşük kademe menüde 30
            Screen.sleepTimeout = SleepTimeout.NeverSleep; // düşünürken ekran kararmasın
            Ayarlar.Yukle();
        }

        void Start()
        {
            KayitYukle();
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
            SiralamaBirak();
            YakinBirak();
            if (yonetici == null) return;
            yonetici.Basarildi -= BolumBitti; yonetici.EkSureTeklifi -= EkSureTeklif; yonetici.KazaOldu -= KazaGoster; yonetici.HasarOldu -= HasarGoster; yonetici.PlanDegisti -= PlanGoster;
            if (evKamerasi != null) evKamerasi.ZoomDegisti -= ZoomGoster;
            Ayarlar.Degisti -= AyarYazilari; Dil.Degisti -= DilDegisti; Magaza.Degisti -= AyarYazilari;
            Magaza.Degisti -= GunlukMenuYenile; Magaza.IpucuGeldi -= MagazaIpucu; Reklam.OdulluYuklendi -= OdulluReklamGeldi;
            Time.timeScale = 1f;
        }

        // ---------------- Ana ekran ----------------
        /// Menü (ana ekran, harita) açıkken arkada 3B oda yerine duvar kâğıdı; dünya kamerası çizmez (pil/ısı).
        // ---- ana menü penceresi: canlı oda (kullanıcı kararı 2026-12-14: simge yerine oyunun kendi odası)
        // Menüde kaldığın seviyenin odası kurulur (çocuk durur, kimse oynamaz), ev kamerası pencere boyunda küçük bir dokuya
        // çizer ve kendi kendine gezinir; son işlem kapalı. Menüden çıkınca doku bırakılır, kamera ekrana döner.
        RenderTexture pencereDoku; bool pencereAcik; BolumVerisi pencereVeri;
        void PencereCanli(bool ac)
        {
            if (pencereResim == null || dunyaKamera == null) return;
            if (!ac)
            {
                if (!pencereAcik) return;
                pencereAcik = false; dunyaKamera.targetTexture = null;
                if (kameraMenude) { dunyaKamera.cullingMask = 0; var ek0 = dunyaKamera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); if (ek0 != null) ek0.renderShadows = false; }
                return;
            }
            var l = BolumListesi.Ornek; if (l == null || l.bolumler.Length == 0) return;
            var v = l.bolumler[Mathf.Clamp(acik, 0, l.bolumler.Length - 1)];
            if (pencereVeri != v || yonetici.Veri != v) { yonetici.Kur(v); pencereVeri = v; } // oynanmış (dağınık) oda değil, temiz kurulum
            var rr = pencereResim.rectTransform.rect;
            int w = Performans.Dusuk ? 480 : 640, h = Mathf.Clamp(Mathf.RoundToInt(w * Mathf.Max(0.3f, rr.height / Mathf.Max(1f, rr.width))), w / 2, w * 2);
            if (pencereDoku == null || pencereDoku.height != h || pencereDoku.width != w)
            {
                if (pencereDoku != null) { pencereDoku.Release(); Destroy(pencereDoku); }
                pencereDoku = new RenderTexture(w, h, 24, RenderTextureFormat.Default) { name = "PencereDoku", antiAliasing = Performans.Dusuk ? 1 : 2 }; // düşük kademe: 480 px, MSAA yok, gölge yok
            }
            pencereAcik = true;
            if (pencereKamYazi != null && evKamerasi != null) pencereKamYazi.text = evKamerasi.kameraAdi; // kamera adları zaten büyük harf, çevrili
            pencereResim.texture = pencereDoku; pencereResim.color = Color.white;
            dunyaKamera.targetTexture = pencereDoku;
            if (asilMaske != 0) dunyaKamera.cullingMask = asilMaske;
            var ek = dunyaKamera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); if (ek != null) ek.renderShadows = asilGolge && !Performans.Dusuk;
            if (evKamerasi != null) { evKamerasi.kontrol = false; evKamerasi.gezin = true; }
        }

        void MenuGoster(bool menu)
        {
            BildirimKapat();
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(menu);
            Muzik.Menu(menu);
            Performans.OyunDurumu(!menu);
            if (!menu) PencereCanli(false);
            if (dunyaKamera != null)
            {
                // kamera kapatılmaz ("No cameras rendering" + temizlenmeyen ekran): menüde hiçbir katmanı çizmez, gölge/son işlem yükü de olmaz
                if (asilMaske == 0) asilMaske = dunyaKamera.cullingMask;
                dunyaKamera.cullingMask = menu ? 0 : asilMaske;
                var ek = dunyaKamera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                if (ek != null) { if (menu && !kameraMenude) { asilSonIslem = ek.renderPostProcessing; asilGolge = ek.renderShadows; } ek.renderPostProcessing = !menu && asilSonIslem; ek.renderShadows = !menu && asilGolge; }
                kameraMenude = menu;
            }
            if (evKamerasi != null) { evKamerasi.kontrol = !menu; if (menu) evKamerasi.gezin = false; }
        }

        /// Seviye bitmeden menüye/haritaya dönülüyorsa "level_quit" ölçülür (bitiş panosundan dönüş sayılmaz).
        void TerkOlc()
        {
            if (bolumEkrani != null && bolumEkrani.gameObject.activeSelf && (bitisEkrani == null || !bitisEkrani.gameObject.activeSelf))
                Analiz.SeviyeTerk(bolumNo + 1, Mathf.RoundToInt(bolumSure), seviyeKaza);
        }

        void AnaEkranaDon(bool ilk = false)
        {
            if (!ilk) TerkOlc();
            MenuGoster(true);
            PencereCanli(true);
            OynaYazisi();
            yildizSayisi.text = yildiz.ToString(); AnaIpucuYaz();
            KalpleriGoster();
            GunlukMenuYenile();
            anaEkran.gameObject.SetActive(true);
            Getir(anaEkran, ilk ? 0.25f : 0.45f);
            KilidiAc(0.4f);
            Tween.Delay(this, ilk ? 1.0f : 0.8f, a => { if (a.anaEkran.gameObject.activeSelf) a.MenuOtomatikPano(ilk); }, useUnscaledTime: true);
        }

        /// Geçiş başlatan düğmelerde çift dokunma koruması: geçiş sürerken ikinci dokunuş yok sayılır.
        static bool Mesgul()
        {
            if (Dokunma.Kilitli) return true;
            Dokunma.Kilitli = true; return false;
        }
        void KilidiAc(float sonra) => Tween.Delay(this, sonra, () => Dokunma.Kilitli = false, useUnscaledTime: true);

        /// Oyna (2026-12-14, kullanıcı kararı): haritaya uğramadan kaldığın seviyeyi (açık olan bitmemiş seviye) başlatır;
        /// hepsi bittiyse haritayı açar. Bölümler düğmesi her zaman haritayı açar.
        /// Her seviyede en az bir yıldız var (yeniden sıralamadan sonra arada yıldızsız seviye kalabilir).
        bool HepsiBitti
        {
            get
            {
                var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 0;
                if (n == 0) return false;
                for (int i = 0; i < n; i++) if (YildizOku(i) <= 0) return false;
                return true;
            }
        }
        void Oyna()
        {
            if (HepsiBitti) { HaritayaGec(); return; }
            SeviyeSec(OynanacakSeviye);
        }
        /// Oyna'nın açacağı seviye: açık son seviye bitmediyse o; bittiyse (yeniden sıralama sonrası) yıldızsız kalan ilk açık seviye.
        int OynanacakSeviye
        {
            get
            {
                if (YildizOku(acik) <= 0) return acik;
                for (int i = 0; i < acik; i++) if (YildizOku(i) <= 0) return i;
                return acik;
            }
        }
        void OynaYazisi() { if (oynaAltYazi != null) oynaAltYazi.text = HepsiBitti ? Dil.T("ana.hepsiBitti", "Hepsi bitti!") : Dil.F("ana.seviye", "Seviye {0}", OynanacakSeviye + 1); }

        // ---------------- Dünya haritası ----------------
        void HaritayaGec()
        {
            if (Mesgul()) return;
            if (harita == null) { Dokunma.Kilitli = false; SeviyeSec(acik); return; }
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            Tween.Delay(this, 0.2f, t => { t.PencereCanli(false); t.HaritaAc(); }, useUnscaledTime: true);
        }

        /// Seviyeden (Ev / durdur / son seviye) haritaya dönüş.
        void HaritayaDon()
        {
            TerkOlc();
            if (kameraFiltresi != null) kameraFiltresi.Parazit();
            MenuGoster(true);
            if (harita == null) { AnaEkranaDon(); return; }
            HaritaAc();
        }

        void HaritaAc()
        {
            MenuGoster(true);
            YildizTopla();
            harita.gameObject.SetActive(true);
            // ana menü açık kalmışsa (açılış canlandırması sırasında dokunuş vb.) haritanın arkasında görünüp üst üste binmesin
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => { if (harita.gameObject.activeSelf) anaEkran.gameObject.SetActive(false); });
            AlbumRozetYenile();
            harita.Goster(acik, YildizOku, OnizlemeSimgesi);
            Getir((RectTransform)harita.transform, 0f);
            KilidiAc(0.4f);
            if (puanBekliyor) Tween.Delay(this, 0.8f, a => { if (a.harita.gameObject.activeSelf && !a.PanoAcikMi) a.PuanSor(); }, useUnscaledTime: true);
        }

        /// Haritada sıradaki kilitli seviyenin önizleme simgesi (görev simgesi).
        static Sprite OnizlemeSimgesi(int i)
        {
            var l = BolumListesi.Ornek;
            return l != null && i >= 0 && i < l.bolumler.Length && l.bolumler[i] != null ? l.bolumler[i].gorevSimge : null;
        }

        void SeviyeSec(int no)
        {
            var l = BolumListesi.Ornek; if (l == null || l.bolumler.Length == 0) return;
            if (Mesgul()) return;
            bolumNo = Mathf.Clamp(no, 0, Mathf.Min(acik, l.bolumler.Length - 1));
            KayitBolumYaz();
            if (harita != null && harita.gameObject.activeSelf) Gotur((RectTransform)harita.transform, () => harita.gameObject.SetActive(false));
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            yonetici.Kur(Veri);
            Tween.Delay(this, 0.25f, t =>
            {
                t.MenuGoster(false);
                if (t.kameraFiltresi != null) t.kameraFiltresi.Parazit(0.4f);
                if (t.evKamerasi != null) t.evKamerasi.MerkezeDon(true);
                t.BolumeGec(true);
            }, useUnscaledTime: true);
        }

        void KalpleriGoster()
        {
            for (int i = 0; i < kalpler.Length; i++) kalpler[i].color = new Color(1, 1, 1, i < can ? 1f : 0.35f);
            if (canSayisi != null) canSayisi.text = can.ToString();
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
            if (!t.ipucuOdendi) { t.ipucuOdendi = true; t.yonetici.oncekiIpucu = true; PlayerPrefs.SetInt(KIpucuOdendi, 1); PlayerPrefs.Save(); }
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
            if (!ipucuOdendi) { ipucuOdendi = true; yonetici.oncekiIpucu = true; PlayerPrefs.SetInt(KIpucuOdendi, 1); ipucu--; IpucuKaydet(); Analiz.IpucuKullanildi(bolumNo + 1, ipucu); if (ipucu <= 0) IpucuBittiIsaretle(); }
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

        // ---------------- Kaza ----------------
        void KazaGoster(Kaza k)
        {
            Analiz.Kaza(bolumNo + 1);
            Dokunma.Kilitli = true;
            BildirimKapat();
            if (surukleOgretici != null) surukleOgretici.Gizle();
            seviyeKaza++;
            if (kazaFoto == null) KazaFotoKur(); // düzen fotoğrafı da yerleştirsin (ilk kazada)
            // takılma yardımı (2026-12-15): öğretim bölgesinde ilk kazadan sonra bir kez bedava ipucu (zaten ödenmişse gerekmez)
            KazaDuzen(OgretimBolgesi && seviyeKaza == 1 && !bedavaIpucuVerildi && !ipucuOdendi);
            if (canSistemi && can > 0) can--;
            KalpleriGoster();
            if (canSayisi != null) Tween.PunchScale(canSayisi.transform.parent, Vector3.one * 0.3f, 0.4f, 8);
            kazaYazisi.text = k.yazi.ToString();
            KazaFotografi(k);
            kazaEkrani.gameObject.SetActive(true);
            // fotoğraf flaşı (2026-12-15): ekran bir an beyazlar, karartmaya döner
            Tween.Custom(this, 0f, 1f, 0.45f, (t, a) => t.kazaKarartma.color = Color.Lerp(new Color(1f, 0.98f, 0.94f, 0.85f), KararmaRengi + new Color(0, 0, 0, 0.5f), a), Ease.OutQuad, useUnscaledTime: true);
            kazaPaneli.localScale = Vector3.zero;
            kazaPaneli.localEulerAngles = new Vector3(0, 0, -8);
            Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Scale(kazaPaneli, Vector3.one, 0.45f, Ease.OutBack))
                .Group(Tween.LocalEulerAngles(kazaPaneli, new Vector3(0, 0, -8), new Vector3(0, 0, 2), 0.45f, Ease.OutBack))
                .ChainCallback(() => Dokunma.Kilitli = false);
            KazaHissi.PanoSesi(yonetici.SonKazaTuru); // kazanın türüne uyan ses (cam, pat, tıslama, köpük...)
            Titresim.Cal(Titresim.Tur.Hata);
        }

        /// Kaza panosu düzeni: bedava ipucu satırı varken pano uzar (simetrik: hepsi ortada, aynı aralıklar).
        void KazaDuzen(bool ipucuVar)
        {
            if (kazaIpucuDugmesi == null) return;
            // reklamla seviyeyi geç (2026-12-16, öneriler kararı): aynı seviyede 3+ kazadan sonra, bedava ipucu satırının yerinde
            bool atlaVar = !ipucuVar && seviyeKaza >= AtlaKaza && Reklam.OdulluHazir;
            if (atlaVar && kazaAtlaDugmesi == null) AtlaDugmesiKur();
            if (kazaAtlaDugmesi != null) kazaAtlaDugmesi.gameObject.SetActive(atlaVar);
            if (atlaVar) ((RectTransform)kazaAtlaDugmesi.transform).anchoredPosition = new Vector2(0f, -200f - 400f * 0.5f);
            ipucuVar |= atlaVar; // pano düzeni aynı: ek satır var
            kazaIpucuDugmesi.gameObject.SetActive(ipucuVar && !atlaVar);
            // kaza fotoğrafı (2026-12-15) şeridin altında: pano fotoğraf boyu (F) kadar uzar, öbürleri aynı aralıklarla aşağı kayar
            const float F = 400f;
            float h = (ipucuVar ? 880f : 720f) + F, ust = h * 0.5f;
            kazaPaneli.sizeDelta = new Vector2(kazaPaneli.sizeDelta.x, h);
            if (kazaSerit != null) kazaSerit.anchoredPosition = new Vector2(0f, ust);
            if (kazaFoto != null) kazaFoto.anchoredPosition = new Vector2(0f, ust - 100f - F * 0.5f);
            kazaYazisi.rectTransform.anchoredPosition = new Vector2(0f, ust - 230f - F);
            ((RectTransform)kazaTekrarDugmesi.transform).anchoredPosition = new Vector2(0f, (ipucuVar ? -20f : -120f) - F * 0.5f);
            ((RectTransform)kazaIpucuDugmesi.transform).anchoredPosition = new Vector2(0f, -200f - F * 0.5f);
            if (kazaAtlaDugmesi != null) ((RectTransform)kazaAtlaDugmesi.transform).anchoredPosition = new Vector2(0f, -200f - F * 0.5f);
            ((RectTransform)kazaEvDugmesi.transform).anchoredPosition = new Vector2(0f, -ust + 30f);
        }

        // ---- ödüllü reklam: seviyeyi geç ve "+10 sn" (2026-12-16, öneriler kararı) ----
        const int AtlaKaza = 3, EkSureIlkSeviye = 3;
        KeceDugme kazaAtlaDugmesi;

        /// Bedava ipucu düğmesinin kopyası: mavi, "Reklam izle, seviyeyi geç".
        void AtlaDugmesiKur()
        {
            kazaAtlaDugmesi = Instantiate(kazaIpucuDugmesi, kazaIpucuDugmesi.transform.parent);
            kazaAtlaDugmesi.name = "KazaAtla";
            kazaAtlaDugmesi.tiklandi = new UnityEngine.Events.UnityEvent();
            kazaAtlaDugmesi.tiklandi.AddListener(SeviyeyiAtla);
            if (kazaAtlaDugmesi.TryGetComponent<Kece>(out var k)) k.RenkAyarla(new Color(0.36f, 0.56f, 0.80f));
            var y = kazaAtlaDugmesi.GetComponentInChildren<TMP_Text>(true);
            if (y != null) y.text = Dil.T("kaza.atla", "Reklam izle, seviyeyi geç");
        }

        void SeviyeyiAtla()
        {
            if (Mesgul()) return;
            Reklam.OdulluGoster("atla", izledi =>
            {
                if (!izledi) { Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
                Analiz.Olay("level_skip", ("level_name", "sv" + (bolumNo + 1).ToString("00")), ("kaza", seviyeKaza));
                KazaKapat();
                if (yonetici != null) yonetici.oncekiIpucu = true; // atlanan seviye ipucusuz ödülü/yıldızı vermez
                BolumBitti(1); // geçildi: 1 yıldız
            });
        }

        /// Süre kazayla bitmek üzere: reklam hazırsa "+10 sn" kartı (ilk seviyelerde yok: öğrenme dönemi).
        void EkSureTeklif(System.Action<bool> karar)
        {
            if (!Reklam.OdulluHazir || bolumNo < EkSureIlkSeviye) { karar(false); return; }
            TeklifKarti.Ac(Dil.T("teklif.sureBaslik", "Az kaldı! Biraz daha süre ister misin?"),
                Dil.F("teklif.sureDugme", "Reklam izle: +{0} sn", Mathf.RoundToInt(BolumYoneticisi.EkSure)), 6f, evet =>
            {
                if (!evet) { karar(false); return; }
                Reklam.OdulluGoster("devam", izledi =>
                {
                    if (!izledi) Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene."));
                    karar(izledi);
                });
            });
        }

        // ---- kaza fotoğrafı ve yaramazlık albümü (2026-12-15) ----
        // Kazanın donmuş karesi şeridin altında, keçe çerçevede (hafif eğik polaroid); ilk kez görülen kazada köşede "Yeni!" rozeti,
        // altında albüm sayacı (görülen / bütün kazalar). Arayüz bir kez kurulur; fotoğraf tek bir dokuya çizilir (KazaHissi).
        RectTransform kazaFoto, kazaYeni; RawImage kazaFotoResim; TMP_Text kazaAlbumYazi, kazaYeniYazi; int albumToplam = -1;
        const string KAlbum = "album_", KAlbumSayi = "albumSayi";

        void KazaFotografi(Kaza k)
        {
            if (kazaFoto == null) KazaFotoKur();
            var v = Veri;
            bool yeni = false;
            if (v != null && k != null)
            {
                string a = KAlbum + v.name + "_" + k.kimlik;
                if (PlayerPrefs.GetInt(a, 0) == 0) { yeni = true; PlayerPrefs.SetInt(a, 1); PlayerPrefs.SetInt(KAlbumSayi, PlayerPrefs.GetInt(KAlbumSayi, 0) + 1); PlayerPrefs.Save(); }
                if (yeni || !File.Exists(AlbumDosya(v, k))) AlbumFotoKaydet(v, k); // albüm sayfası için (2026-12-15)
            }
            if (albumToplam < 0) { albumToplam = 0; var l = BolumListesi.Ornek; if (l != null) foreach (var b in l.bolumler) if (b != null && b.kazalar != null) albumToplam += b.kazalar.Length; }
            kazaFotoResim.texture = KazaHissi.Foto;
            kazaFotoResim.enabled = KazaHissi.Foto != null;
            kazaAlbumYazi.font = kazaYazisi.font;
            kazaAlbumYazi.text = Dil.F("kaza.album", "Yaramazlık albümü: {0}/{1}", Mathf.Min(PlayerPrefs.GetInt(KAlbumSayi, 0), albumToplam), albumToplam);
            kazaYeni.gameObject.SetActive(yeni);
            if (yeni)
            {
                kazaYeniYazi.font = kazaYazisi.font;
                kazaYeniYazi.text = Dil.T("kaza.yeni", "Yeni!");
                kazaYeni.localScale = Vector3.zero;
                Tween.Scale(kazaYeni, Vector3.one, 0.4f, Ease.OutBack, startDelay: 0.55f, useUnscaledTime: true);
                Tween.Delay(this, 0.6f, _ => Ses.Cal(Ses.Tur.Isilti, 0.5f, 1.2f), useUnscaledTime: true);
            }
        }

        void KazaFotoKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            kazaFoto = YeniKece("Fotograf", kazaPaneli, new Vector2(480f, 380f), ay != null ? ay.krem : Color.white, 18f);
            kazaFoto.localEulerAngles = new Vector3(0, 0, -2.5f);
            kazaFoto.SetSiblingIndex(kazaSerit != null ? kazaSerit.GetSiblingIndex() : 0); // şeridin altında kalsın
            var ri = new GameObject("Resim", typeof(RectTransform), typeof(RawImage));
            var rr = (RectTransform)ri.transform; rr.SetParent(kazaFoto, false);
            rr.sizeDelta = new Vector2(440f, 300f); rr.anchoredPosition = new Vector2(0f, 22f);
            kazaFotoResim = ri.GetComponent<RawImage>(); kazaFotoResim.raycastTarget = false; // doku 512x350: çerçevedeki 440x300 ile aynı oran
            kazaAlbumYazi = YeniYazi("Album", kazaFoto, new Vector2(440f, 40f), new Vector2(0f, -158f), 28f, ay != null ? ay.yaziKahve : Color.black);
            kazaYeni = YeniKece("Yeni", kazaFoto, new Vector2(150f, 64f), ay != null ? ay.hardal : new Color(0.89f, 0.64f, 0.26f), 22f);
            kazaYeni.anchoredPosition = new Vector2(200f, 170f); kazaYeni.localEulerAngles = new Vector3(0, 0, 12f);
            kazaYeniYazi = YeniYazi("Yazi", kazaYeni, new Vector2(130f, 56f), new Vector2(0f, 2f), 34f, Color.white);
        }

        static RectTransform YeniKece(string ad, Transform ust, Vector2 boy, Color renk, float yaricap)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy;
            var k = g.AddComponent<Kece>(); k.renk = renk; k.yaricap = yaricap; k.golgeKayma = 6f; k.Kur();
            return r;
        }

        static TMP_Text YeniYazi(string ad, Transform ust, Vector2 boy, Vector2 yer, float punto, Color renk)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy; r.anchoredPosition = yer;
            var t = g.AddComponent<TextMeshProUGUI>();
            t.alignment = TextAlignmentOptions.Center; t.color = renk; t.raycastTarget = false;
            t.enableAutoSizing = true; t.fontSizeMax = punto; t.fontSizeMin = Mathf.Min(punto, 22f); t.fontSize = punto;
            t.textWrappingMode = TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Ellipsis;
            return t;
        }

        void KazaKapat()
        {
            Tween.Custom(this, 0.5f, 0f, 0.25f, (t, a) => t.kazaKarartma.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            Tween.Scale(kazaPaneli, Vector3.zero, 0.25f, Ease.InBack, useUnscaledTime: true).OnComplete(this, t => t.kazaEkrani.gameObject.SetActive(false));
        }

        // ---------------- Bölüm tamam ----------------
        bool bitisBekliyor; // bölüm bitti, bitiş panosu gelmek üzere (mola açılmaz)

        void BolumBitti(int kazanilan)
        {
            Dokunma.Kilitli = true; bitisBekliyor = true;
            // sarsıntı kaza hissi veriyordu (2026-12-15): başarıda kamera yumuşakça yaklaşır (BolumYoneticisi.BasariHissi)
            Ses.Cal(Ses.Tur.Basari);
            Titresim.Cal(Titresim.Tur.Basari);
            // gerçek zamanla (denetim 2026-12-14, iOS): dokunma kilitliyken uygulama arka plana gidip zaman dursa da bitiş gelir
            Tween.Delay(this, 0.9f, t => t.BitisiGoster(kazanilan), useUnscaledTime: true);
        }

        void ZoomGoster(float z)
        {
            if (zoomYazisi != null) zoomYazisi.text = Dil.F("oyun.zoom", "{0}x", z.ToString("0.0"));
        }

        /// Çözümle ilgisiz eşya kırıldı: oda kısa sarsılır (Temiz ev yıldızı gitti); bölüm sürer.
        void HasarGoster(int toplam)
        {
            Tween.ShakeLocalPosition(yonetici.bolumKok, new Vector3(0.03f, 0.03f, 0), 0.2f, 14);
            Titresim.Cal(Titresim.Tur.Uyari);
        }

        void BitisiGoster(int kazanilan)
        {
            bitisBekliyor = false;
            Analiz.SeviyeBitti(bolumNo + 1, kazanilan, Mathf.RoundToInt(bolumSure), yonetici != null && yonetici.IpucuKullanildi);
            BolumuKapat();
            var v = Veri;
            // uzun yol yazıları (2026-12-14) iki satıra sığsın: 34 tek satırda üç nokta bırakıyordu
            if (bitisYazisi != null) bitisYazisi.fontSizeMin = Mathf.Min(bitisYazisi.fontSizeMin, 26f);
            if (bitisYazisi != null && v != null) bitisYazisi.text = (yonetici != null && yonetici.BasariYazisi != null ? yonetici.BasariYazisi : v.bitisYazisi).ToString(); // yolun kendi yazısı (gizli çözüm vb.)
            if (faturaYazisi != null)
            {
                int h = yonetici.HasarSayisi;
                faturaYazisi.text = h > 0 ? Dil.F("bitis.hasar", "Kırılan eşya: {0}", h)
                    : yonetici.Bedel ? BedelYazisi() : Dil.T("bitis.temiz", "Ev pırıl pırıl!");
                faturaYazisi.color = h == 0 && !yonetici.Bedel ? new Color(0.30f, 0.52f, 0.36f) : new Color(0.78f, 0.25f, 0.16f);
            }
            BitisDuzen(yonetici.HasarSayisi == 0 && yonetici.Bedel);
            bitisEkrani.gameObject.SetActive(true);
            Tween.Custom(this, 0f, 0.55f, 0.35f, (t, a) => t.karartma.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            // bonus seviye (2026-12-14, kullanıcı isteği): altın şerit "Bonus!", bol konfeti (iki yandan da), daha coşkulu yıldızlar
            bool bonusSeviye = v != null && v.ozel == BolumOzel.Bonus;
            // Dünya 1 büyük finali (son seviye, 2026-12-14): bonus gibi coşkulu (altın şerit, iki dalga konfeti), başlık "Büyük final!"
            var liste = BolumListesi.Ornek;
            bool final = liste != null && liste.bolumler.Length > 0 && bolumNo == liste.bolumler.Length - 1;
            bool bonus = bonusSeviye || final;
            var seritKece = bitisSerit != null ? bitisSerit.GetComponent<Kece>() : null;
            if (seritKece != null) { if (!seritOkundu) { seritAsil = seritKece.renk; seritOkundu = true; } seritKece.RenkAyarla(bonus ? new Color(0.91f, 0.68f, 0.24f) : seritAsil); }
            if (bitisBaslik != null) bitisBaslik.text = final ? Dil.T("bitis.final", "Büyük final!") : bonus ? Dil.T("bitis.bonus", "Bonus!") : Dil.T("bitis.baslik", "Harika!");
            if (bitisSerit != null) bitisSerit.localEulerAngles = Vector3.zero;

            bitisPaneli.localScale = Vector3.one;
            Vector2 yer = Vector2.zero;
            bitisPaneli.anchoredPosition = yer + Vector2.down * 2400f;
            var sira = Sequence.Create(useUnscaledTime: true).Chain(Tween.UIAnchoredPosition(bitisPaneli, yer, 0.6f, Ease.OutBack));
            var ay = ArayuzAyarlari.Ornek;
            float t0 = 0.55f;
            for (int i = 0; i < yildizlar.Length; i++)
            {
                var y = yildizlar[i]; int no = i; bool kazandi = i < kazanilan;
                var yuz = y.Find("Yuz")?.GetComponent<Image>();
                if (yuz != null) yuz.color = kazandi ? Color.white : YildizBos; // parlak 3B yıldız renkli çizili (2026-12-14)
                y.localScale = Vector3.zero;
                float z = y.localEulerAngles.z;
                sira.Insert(t0, Tween.Scale(y, kazandi ? Vector3.one : Vector3.one * 0.85f, 0.45f, Ease.OutBack));
                sira.Insert(t0, Tween.LocalEulerAngles(y, new Vector3(0, 0, z - 160), new Vector3(0, 0, z), 0.45f, Ease.OutCubic));
                if (kazandi)
                    sira.InsertCallback(t0 + 0.4f, () =>
                    {
                        Ses.Cal(Ses.Tur.Yildiz, 1f, 1f + no * 0.12f);
                        Titresim.Cal(Titresim.Tur.Orta, 0.5f + no * 0.25f);
                        Tween.PunchScale(bitisPaneli, Vector3.one * (bonus ? 0.05f : 0.03f), 0.25f, 10);
                        if (bonus) // yıldız oturunca bir tur daha döner ve parlar
                        {
                            float zz = y.localEulerAngles.z;
                            Tween.LocalEulerAngles(y, new Vector3(0, 0, zz), new Vector3(0, 0, zz + 360f), 0.5f, Ease.OutCubic);
                            Tween.PunchScale(y, Vector3.one * 0.35f, 0.45f, 6);
                            Ses.Cal(Ses.Tur.Isilti, 0.5f, 1f + no * 0.15f);
                        }
                    });
                t0 += 0.3f;
            }
            BedelRozeti(kazanilan, sira, t0);
            if (odulMiktar != null) odulMiktar.text = "+" + kazanilan;
            odul.localScale = Vector3.zero;
            sira.Insert(t0 + 0.1f, Tween.Scale(odul, Vector3.one, 0.45f, Ease.OutBack));
            Reklam.SeviyeBitti();
            int yeni = KayitYildizYaz(bolumNo, kazanilan);
            AcikIlerlet();
            SandikSeridi(sira, t0 + 0.45f, yeni); // sandık çubuğu (2026-12-15)
            SiralamaBitis(kazanilan, sira, t0 + 0.65f); // haftalık puan şeridi (tur8)
            Siralama.SessizGiris(); // ilk seviye bitince sessiz giriş (ilk açılışta form yanında açılmaz); bekleyen puan girişte gider
            if (kazanilan >= 3) PuanAday(); // puan isteği adayı (sonra, menü/haritada sorulur)
            // ipucusuz bitirmenin ödülü (kullanıcı kararı 2026-12-14): her seviyede yalnız İLK ipucusuz bitirişte +1 (tekrar oynamak vermez;
            // anahtar "İlerlemeyi sıfırla"da silinmez). Üst sınırdayken verilmez, hak sonraya kalır.
            if (!yonetici.IpucuKullanildi && v != null && PlayerPrefs.GetInt(KIpucuOdul + v.name, 0) == 0 && ipucu < EnCokIpucu)
            {
                PlayerPrefs.SetInt(KIpucuOdul + v.name, 1); ipucu++; IpucuKaydet();
            }
            IpucuSeriBitir();
            // bonus seviye ödülü (2026-12-14, kullanıcı kararı): ilk bitirişte +1 ipucu (üst sınırı aşabilir: hak edilmiş ödül)
            if (v != null && v.ozel == BolumOzel.Bonus && PlayerPrefs.GetInt(KayitBonus + v.name, 0) == 0)
            {
                PlayerPrefs.SetInt(KayitBonus + v.name, 1); ipucu++; IpucuKaydet();
                if (faturaYazisi != null)
                {
                    faturaYazisi.text = Dil.T("bitis.bonusIpucu", "Bonus ödülü: +1 ipucu!");
                    faturaYazisi.color = new Color(0.30f, 0.52f, 0.36f);
                    sira.InsertCallback(t0 + 0.5f, () => { Ses.Cal(Ses.Tur.Isilti, 0.8f); Tween.PunchScale(faturaYazisi.transform, Vector3.one * 0.25f, 0.4f, 8); });
                }
            }
            if (odulMiktar != null) odulMiktar.text = "+" + yeni;
            odul.gameObject.SetActive(yeni > 0); // tekrar oynayınca yıldız artmadıysa "+0" gösterilmez
            sira.InsertCallback(t0 + 0.35f, () => { Ses.Cal(Ses.Tur.Odul); yildiz += yeni; _ = SandikRekor; });
            sira.InsertCallback(0.5f, () => { konfeti.Patlat(bonus); Ses.Cal(Ses.Tur.Konfeti, 0.75f); Ses.Cal(Ses.Tur.Isilti, 0.65f); }); // kullanıcı seçimi 2026-12-13: parti düdüğü + ışıltı
            if (bonus)
            {
                // ikinci dalga: yıldızlar bitince bir kez daha patlar; şerit sallanır
                sira.InsertCallback(t0 + 0.6f, () => { konfeti.Patlat(true); Ses.Cal(Ses.Tur.Konfeti, 0.6f, 1.1f); Titresim.Cal(Titresim.Tur.Basari); });
                if (bitisSerit != null)
                    sira.Insert(t0 + 0.6f, Tween.PunchLocalRotation(bitisSerit, new Vector3(0, 0, 8f), 0.7f, 6));
            }
            BitisYerlestir(kazanilan);
            sira.ChainCallback(() => { Dokunma.Kilitli = false; Tween.Delay(this, 0.35f, a => a.SandikBitisAc(), useUnscaledTime: true); });
        }

        /// Bitiş panosunun dikey düzeni (kullanıcı 2026-12-15: simetri): yalnız görünen satırlar yukarıdan aşağı eşit aralıkla dizilir,
        /// gizli satır (ödül, haftalık şerit) boşluk bırakmaz; pano içeriğe göre boylanır, alt düğmeler DEVAM'a ve kenara yapışmaz.
        void BitisYerlestir(int kazanilan)
        {
            if (yildizlar == null || yildizlar.Length < 3) return;
            const float SeritAlt = 95f, Ara = 26f, AltBosluk = 48f;
            float y = -SeritAlt; // panonun tepesine göre
            var ortaY = yildizlar[1];
            float yildizBoy = ortaY.sizeDelta.y;
            float yUst = y - 30f; // yıldızlar şeridin altında biraz nefes
            ortaY.anchoredPosition = new Vector2(ortaY.anchoredPosition.x, yUst - yildizBoy * 0.5f);
            for (int i = 0; i < yildizlar.Length; i++)
                if (i != 1) yildizlar[i].anchoredPosition = new Vector2(yildizlar[i].anchoredPosition.x, ortaY.anchoredPosition.y - 40f);
            y = yUst - yildizBoy - 10f;
            var sirali = new System.Collections.Generic.List<(RectTransform r, float ara)>();
            void Ekle(Component c, float ara) { if (c != null && c.gameObject.activeSelf) sirali.Add(((RectTransform)c.transform, ara)); }
            Ekle(bitisYazisi, 0f); Ekle(faturaYazisi, 0f); Ekle(odul, Ara * 0.5f); Ekle(sandikSerit, Ara); Ekle(siralamaSerit, 16f); Ekle(devamDugmesi, Ara + 10f);
            foreach (var (r, ara) in sirali)
            {
                y -= ara;
                r.anchoredPosition = new Vector2(0f, y - r.sizeDelta.y * 0.5f);
                y -= r.sizeDelta.y;
            }
            y -= Ara;
            float altBoy = 0f;
            foreach (var d in new Component[] { tekrarDugmesi, evDugmesi })
            {
                if (d == null) continue; var r = (RectTransform)d.transform; altBoy = Mathf.Max(altBoy, r.sizeDelta.y);
            }
            foreach (var d in new Component[] { tekrarDugmesi, evDugmesi })
            {
                if (d == null) continue; var r = (RectTransform)d.transform; r.anchoredPosition = new Vector2(r.anchoredPosition.x, y - altBoy * 0.5f);
            }
            y -= altBoy + AltBosluk;
            float h = -y, ust = h * 0.5f;
            bitisPaneli.sizeDelta = new Vector2(bitisPaneli.sizeDelta.x, h);
            // tepeye göre hesaplananları ortaya göre çevir
            foreach (RectTransform c in bitisPaneli)
            {
                if (c.name == "Golge" || c.name == "Govde" || c.name == "Dikis" || c == bitisBedelRozet) continue;
                if (c == bitisSerit) { c.anchoredPosition = new Vector2(0f, ust); continue; }
                bool dizildi = c == ortaY || System.Array.IndexOf(yildizlar, c) >= 0 || c == (RectTransform)tekrarDugmesi.transform || c == (RectTransform)evDugmesi.transform;
                foreach (var (r, _) in sirali) if (r == c) dizildi = true;
                if (dizildi) c.anchoredPosition += new Vector2(0f, ust);
            }
            if (bitisBedelRozet != null && bitisBedelRozet.gameObject.activeSelf)
            {
                var yz = yildizlar[Mathf.Clamp(kazanilan, 0, yildizlar.Length - 1)];
                bitisBedelRozet.anchoredPosition = yz.anchoredPosition + new Vector2(yz.sizeDelta.x * 0.3f, -yz.sizeDelta.y * 0.28f);
            }
        }

        // ---- bitiş panosu düzeni (2026-12-15): bedel satırı uzun (iki-üç satır), okunur puntoda; pano o kadar uzar, satırın
        // üstündekiler yukarı, altındakiler aşağı yarı yarıya kayar (simetrik). Normal bitişte ilk düzene döner.
        Vector2[] bitisIlk; float bitisIlkBoy, faturaIlkBoy, faturaIlkPunto;
        const float BedelEk = 64f;

        void BitisDuzen(bool uzun)
        {
            if (faturaYazisi == null) return;
            var fr = faturaYazisi.rectTransform;
            int n = bitisPaneli.childCount;
            if (bitisIlk == null)
            {
                bitisIlk = new Vector2[n];
                for (int i = 0; i < n; i++) bitisIlk[i] = ((RectTransform)bitisPaneli.GetChild(i)).anchoredPosition;
                bitisIlkBoy = bitisPaneli.sizeDelta.y; faturaIlkBoy = fr.sizeDelta.y; faturaIlkPunto = faturaYazisi.fontSizeMax;
            }
            float d = uzun ? BedelEk : 0f, fy = bitisIlk[fr.GetSiblingIndex()].y;
            for (int i = 0; i < n && i < bitisIlk.Length; i++)
            {
                var c = (RectTransform)bitisPaneli.GetChild(i);
                if (c == fr || c == bitisBedelRozet || c.name == "Golge" || c.name == "Govde" || c.name == "Dikis") continue;
                c.anchoredPosition = bitisIlk[i] + new Vector2(0f, bitisIlk[i].y > fy ? d * 0.5f : -d * 0.5f);
            }
            bitisPaneli.sizeDelta = new Vector2(bitisPaneli.sizeDelta.x, bitisIlkBoy + d);
            fr.sizeDelta = new Vector2(fr.sizeDelta.x, faturaIlkBoy + d);
            faturaYazisi.enableAutoSizing = true;
            faturaYazisi.fontSizeMin = 28f;
            faturaYazisi.fontSizeMax = uzun ? 34f : faturaIlkPunto;
        }

        /// Bedelli çözümün satırı (2026-12-15): harcanan eşya adıyla; karartmada ev karanlıkta.
        string BedelYazisi()
        {
            if (!string.IsNullOrEmpty(yonetici.BedelEsya))
                return Dil.F("bitis.bedel", "{0} harcandı, Temiz ev yıldızı gitti. Daha iyisi var!", EsyaBilgisi.Ad(yonetici.BedelEsya, null));
            if (yonetici.Karanlik) return Dil.T("bitis.bedelKaranlik", "Ev karanlıkta kaldı, Temiz ev yıldızı gitti. Daha iyisi var!");
            return Dil.T("bitis.bedelGenel", "Temiz ev yıldızı gitti. Daha iyisi var!");
        }

        /// Bedelli bitişte ilk sönük yıldızın üstüne harcanan eşyanın simgesi konur (yıldızla birlikte belirir).
        void BedelRozeti(int kazanilan, Sequence sira, float t)
        {
            if (bitisBedelRozet == null) return;
            bool goster = yonetici.Bedel && yonetici.HasarSayisi == 0 && kazanilan < yildizlar.Length;
            bitisBedelRozet.gameObject.SetActive(goster);
            if (!goster) return;
            var y = yildizlar[Mathf.Clamp(kazanilan, 0, yildizlar.Length - 1)];
            bitisBedelRozet.anchoredPosition = y.anchoredPosition + new Vector2(y.sizeDelta.x * 0.3f, -y.sizeDelta.y * 0.28f);
            if (bitisBedelSimge != null)
            {
                var s = yonetici.BedelSimge != null ? yonetici.BedelSimge : ampulSprite;
                bitisBedelSimge.sprite = s; bitisBedelSimge.enabled = s != null;
            }
            bitisBedelRozet.localScale = Vector3.zero;
            sira.Insert(t, Tween.Scale(bitisBedelRozet, Vector3.one, 0.35f, Ease.OutBack));
            sira.InsertCallback(t, () => Ses.Cal(Ses.Tur.Ret, 0.4f, 1.1f));
        }

        void BitisiKapat()
        {
            Tween.Custom(this, 0.55f, 0f, 0.3f, (t, a) => t.karartma.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            Tween.Scale(bitisPaneli, Vector3.zero, 0.28f, Ease.InBack, useUnscaledTime: true).OnComplete(this, t => t.bitisEkrani.gameObject.SetActive(false));
        }

        /// Bitişten haritaya (Ev düğmesi ve Android geri tuşu aynı yol: seyrek geçiş reklamı da burada denenir).
        void BitistenEve()
        {
            if (Mesgul()) return;
            BitisiKapat();
            Reklam.GecisDene(acik, HaritayaDon);
        }

        void Devam()
        {
            if (Mesgul()) return;
            BitisiKapat();
            // seviye arası takvim (2026-12-15): hediye bekliyorsa (günde bir) ya da Seviye 10 "yarın" kancası; kapanınca reklam denemesi
            // seyrek geçiş reklamı (2026-12-13): yalnız bitiş ekranından sonra, kural uyarsa; kapanınca sonraki seviye
            void Reklamla() { Reklam.GecisDene(acik, SonrakiSeviye); }
            if (AkisTakvimi(Reklamla)) return;
            Reklamla();
        }

        void SonrakiSeviye()
        {
            var l = BolumListesi.Ornek;
            bool son = l == null || bolumNo + 1 >= l.bolumler.Length;
            if (son) { HaritayaDon(); return; }
            bolumNo++;
            KayitBolumYaz();
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.4f);
            yonetici.Kur(Veri);
            BolumeGec(true);
        }

        // ---------------- Panolar: duraklatma, ayarlar, emeği geçenler (2026-12-13) ----------------
        void PanolariBagla()
        {
            if (duraklatEkrani != null)
            {
                devamEtDugmesi.tiklandi.AddListener(DevamEt);
                bastanDugmesi.tiklandi.AddListener(() => { PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli); ZamanAc(); if (Mesgul()) return; yonetici.Kur(Veri); BolumeGec(true); });
                haritaDugmesi.tiklandi.AddListener(() => { PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli); ZamanAc(); if (Mesgul()) return; yonetici.Durdur(); BolumuKapat(); HaritayaDon(); });
                if (durAnaMenuDugmesi != null)
                    durAnaMenuDugmesi.tiklandi.AddListener(() => { PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli); ZamanAc(); if (Mesgul()) return; yonetici.Durdur(); BolumuKapat(); if (kameraFiltresi != null) kameraFiltresi.Parazit(); AnaEkranaDon(); });
                durSesDugmesi.tiklandi.AddListener(() => Ayarlar.SesAyarla(!Ayarlar.Ses));
                if (ayarMuzikDugmesi != null) ayarMuzikDugmesi.tiklandi.AddListener(() => Ayarlar.MuzikAyarla(!Ayarlar.Muzik));
                if (durMuzikDugmesi != null) durMuzikDugmesi.tiklandi.AddListener(() => Ayarlar.MuzikAyarla(!Ayarlar.Muzik));
                if (durAyarlarDugmesi != null) durAyarlarDugmesi.tiklandi.AddListener(AyarlariAc);
            }
            if (ayarlarEkrani != null)
            {
                ayarKapatDugmesi.tiklandi.AddListener(AyarlariKapat);
                ayarSesDugmesi.tiklandi.AddListener(() => Ayarlar.SesAyarla(!Ayarlar.Ses));
                ayarEfektDugmesi.tiklandi.AddListener(() => Ayarlar.EfektAyarla(!Ayarlar.EfektAzalt));
                if (ayarTitresimDugmesi != null) ayarTitresimDugmesi.tiklandi.AddListener(() => Ayarlar.TitresimAyarla(!Ayarlar.Titresim));
                ayarEmekDugmesi.tiklandi.AddListener(EmekAc);
                if (ayarDilDugmesi != null) ayarDilDugmesi.tiklandi.AddListener(() => Dil.Ayarla(Dil.Sonraki));
                // mağaza denetimi 2026-12-14: gizlilik politikası her zaman kendi satırında (sayfayı açar); reklam izinleri ayrı satır,
                // yalnız Google'ın izin formu gereken bölgede (Avrupa vb.) görünür
                ayarGizlilikDugmesi.gameObject.SetActive(!string.IsNullOrEmpty(Ayarlar.GizlilikAdresi));
                ayarGizlilikDugmesi.tiklandi.AddListener(() => Application.OpenURL(Ayarlar.GizlilikAdresi));
                if (ayarReklamIzinDugmesi != null)
                    ayarReklamIzinDugmesi.tiklandi.AddListener(() => { if (Reklam.GizlilikSecenegiVar) Reklam.GizlilikFormu(); else Application.OpenURL(Ayarlar.GizlilikAdresi); });
                if (ayarReklamsizDugmesi != null) ayarReklamsizDugmesi.tiklandi.AddListener(ReklamsizAl);
                if (ayarGeriYukleDugmesi != null) ayarGeriYukleDugmesi.tiklandi.AddListener(() =>
                    Magaza.GeriYukle(tamam => Bildir(tamam && Magaza.Reklamsiz ? Dil.T("magaza.geriGeldi", "Satın alımların geri yüklendi.")
                        : tamam ? Dil.T("magaza.geriYok", "Geri yüklenecek satın alım bulunamadı.") : Dil.T("magaza.baglantiYok", "Mağazaya bağlanılamadı. İnternetini kontrol et."))));
                Magaza.Degisti += AyarYazilari;
                if (surumYazisi != null) surumYazisi.text = Dil.F("ayarlar.surum", "Sürüm {0}", Application.version);
            }
            if (emekEkrani != null) emekKapatDugmesi.tiklandi.AddListener(EmekKapat);
            Ayarlar.Degisti += AyarYazilari; Dil.Degisti += DilDegisti; AyarYazilari();
        }

        void AyarYazilari()
        {
            Sprite acik = SimgeBul(true), kapali = SimgeBul(false);
            if (ayarSesYazi != null) ayarSesYazi.text = Ayarlar.Ses ? Dil.T("ayarlar.sesAcik", "Ses: Açık") : Dil.T("ayarlar.sesKapali", "Ses: Kapalı");
            if (ayarSesSimge != null && acik != null) ayarSesSimge.sprite = Ayarlar.Ses ? acik : kapali;
            if (durSesSimge != null && acik != null) durSesSimge.sprite = Ayarlar.Ses ? acik : kapali;
            if (ayarMuzikYazi != null) ayarMuzikYazi.text = Ayarlar.Muzik ? Dil.T("ayarlar.muzikAcik", "Müzik: Açık") : Dil.T("ayarlar.muzikKapali", "Müzik: Kapalı");
            AnahtarGoster(durSesYol, durSesTop, Ayarlar.Ses);
            AnahtarGoster(durMuzikYol, durMuzikTop, Ayarlar.Muzik);
            if (ayarDilYazi != null) ayarDilYazi.text = Dil.DugmeYazisi; // her dil kendi adıyla; dokundukça sıradaki dil
            if (ayarReklamsizYazi != null)
                ayarReklamsizYazi.text = Magaza.Reklamsiz ? Dil.T("magaza.reklamsizVar", "Reklamsız: teşekkürler!")
                    : string.IsNullOrEmpty(Magaza.Fiyat) ? Dil.T("magaza.reklamsiz", "Reklamları kaldır") : Dil.F("magaza.reklamsizFiyat", "Reklamları kaldır · {0}", Magaza.Fiyat);
            if (ayarTitresimYazi != null) ayarTitresimYazi.text = Ayarlar.Titresim ? Dil.T("ayarlar.titresimAcik", "Titreşim: Açık") : Dil.T("ayarlar.titresimKapali", "Titreşim: Kapalı");
            if (ayarEfektYazi != null) ayarEfektYazi.text = Ayarlar.EfektAzalt ? Dil.T("ayarlar.efektAz", "Kamera efektleri: Az") : Dil.T("ayarlar.efektTam", "Kamera efektleri: Tam");
            SatirlariEsitle();
        }

        /// Dil değişti: kodla yazılan ekran metinleri yenilenir (sabit yazılar DilYazi ile kendini yeniler).
        void DilDegisti()
        {
            AyarYazilari(); SatirlariEsitle();
            Tween.Delay(this, 0.05f, t => t.SatirlariEsitle(), useUnscaledTime: true); // DilYazi'lı satırlar da yeni dile geçtikten sonra
            if (surumYazisi != null) surumYazisi.text = Dil.F("ayarlar.surum", "Sürüm {0}", Application.version);
            OynaYazisi();
            ZoomGoster(evKamerasi != null ? evKamerasi.Zoom : 1f);
            if (Acik(emekEkrani) && emekYazi != null) emekYazi.text = EmekMetni();
        }

        Sprite sesAcikS, sesKapaliS;
        /// Ses simgeleri: düğmeye kurulumda "ses" konur; ilk çağrıda o ve "sessiz" simgesi saklanır.
        /// Mola anahtarı: açıkken çamgöbeği yol, top sağda; kapalıyken soluk kahve, top solda (yumuşak kayar).
        void AnahtarGoster(Image yol, RectTransform top, bool acik)
        {
            if (yol == null || top == null) return;
            var ay = ArayuzAyarlari.Ornek;
            var renk = acik ? (ay != null ? ay.camgobegi : Color.cyan) : new Color(0.70f, 0.62f, 0.55f);
            Tween.StopAll(top);
            Tween.UIAnchoredPositionX(top, acik ? 35f : -35f, 0.18f, Ease.OutQuad, useUnscaledTime: true);
            var k = yol.GetComponentInParent<Kece>(); if (k == null) return;
            var bas = yol.color;
            Tween.StopAll(yol);
            Tween.Custom(yol, 0f, 1f, 0.18f, (im, t) => k.RenkAyarla(Color.Lerp(bas, renk, t)), useUnscaledTime: true);
        }

        Sprite SimgeBul(bool acik)
        {
            if (sesAcikS == null && ayarSesSimge != null) sesAcikS = ayarSesSimge.sprite;
            if (sesKapaliS == null) sesKapaliS = sessizSimge;
            return acik ? sesAcikS : sesKapaliS;
        }
        [Tooltip("Ses kapalıyken düğmelerde görünen simge")]
        public Sprite sessizSimge;

        void PanoAc(RectTransform ekran, Image kar, RectTransform panel)
        {
            BildirimKapat();
            ekran.gameObject.SetActive(true);
            ekran.SetAsLastSibling();
            Tween.StopAll(kar); Tween.StopAll(panel);
            kar.color = KararmaRengi;
            Tween.Custom(kar, 0f, 0.55f, 0.25f, (k, a) => k.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            panel.localScale = Vector3.zero;
            Tween.Scale(panel, Vector3.one, 0.4f, Ease.OutBack, useUnscaledTime: true);
            // canlı açılış (2026-12-14, kullanıcı isteği: animasyonlar basit olmasın, ekran sessiz kalmasın): pano hafif eğik gelip
            // yerine oturur, içindekiler sırayla yaylanarak belirir; keçe kayma sesi
            panel.localEulerAngles = new Vector3(0, 0, -5f);
            Tween.LocalEulerAngles(panel, new Vector3(0, 0, -5f), Vector3.zero, 0.55f, Ease.OutBack, useUnscaledTime: true);
            int i = 0;
            foreach (Transform c in panel)
            {
                if (!c.gameObject.activeSelf || c.name == "Golge" || c.name == "Govde" || c.name == "Dikis") continue;
                Tween.StopAll(c); c.localScale = Vector3.zero;
                Tween.Scale(c, Vector3.one, 0.38f, Ease.OutBack, startDelay: 0.12f + i * 0.035f, useUnscaledTime: true);
                i++;
            }
            Ses.Cal(Ses.Tur.Sur, 0.55f, 1.1f);
        }

        void PanoKapat(RectTransform ekran, Image kar, RectTransform panel)
        {
            if (!ekran.gameObject.activeSelf) return;
            Tween.StopAll(kar); Tween.StopAll(panel);
            Ses.Cal(Ses.Tur.Sur, 0.4f, 0.85f);
            Tween.Custom(kar, kar.color.a, 0f, 0.2f, (k, a) => k.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            Tween.Scale(panel, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(this, a => { ekran.gameObject.SetActive(false); a.CanliDurdur(ekran); });
        }

        /// "Reklamları kaldır" satın alımı (mağazanın kendi onay penceresi açılır).
        void ReklamsizAl()
        {
            if (Magaza.Reklamsiz) { Bildir(Dil.T("magaza.reklamsizVar", "Reklamsız: teşekkürler!")); return; }
            if (!Magaza.Hazir) { Bildir(Dil.T("magaza.baglantiYok", "Mağazaya bağlanılamadı. İnternetini kontrol et.")); return; }
            Magaza.ReklamsiziAl(alindi => { if (alindi) { Bildir(Dil.T("magaza.tesekkur", "Teşekkürler! Artık araya reklam girmeyecek.")); Ses.Cal(Ses.Tur.Odul); } });
        }

        bool Acik(RectTransform r) => r != null && r.gameObject.activeSelf;

        /// Bölüm içinde mola: oyun zamanı durur (ağır çekim sayacı, çocuk, fizik), dokunma kapanır, mola panosu açılır.
        void Duraklat()
        {
            YakinKapat(true); // yakın bakış açıksa önce kapanır, zaman geri gelir; sonra mola

            // geçiş sürerken (dokunma kilitli) ya da bitiş/kaza panosu gelmek üzereyken mola açılmaz (denetim 2026-12-14, iOS):
            // açılsaydı kilitli dokunma yüzünden "Devam"a basılamaz, zaman 0'da kalırdı
            if (duraklatildi || duraklatEkrani == null || !bolumEkrani.gameObject.activeSelf || Acik(kazaEkrani) || Acik(bitisEkrani)
                || Dokunma.Kilitli || bitisBekliyor) return;
            duraklatildi = true;
            Time.timeScale = 0f;
            if (evKamerasi != null) evKamerasi.kontrol = false;
            PanoAc(duraklatEkrani, duraklatKarartma, duraklatPaneli);
        }

        void DevamEt()
        {
            if (!duraklatildi) return;
            PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli);
            ZamanAc();
            if (evKamerasi != null) evKamerasi.kontrol = true;
        }

        void ZamanAc() { duraklatildi = false; Time.timeScale = 1f; }

        void AyarlariAc()
        {
            if (ayarlarEkrani == null) { Salla(ayarlarDugmesi.transform); return; }
            SatirlariEsitle();
            if (ayarReklamIzinDugmesi != null) ayarReklamIzinDugmesi.gameObject.SetActive(Reklam.GizlilikSecenegiVar);
            SatirlariDiz();
            PanoAc(ayarlarEkrani, ayarlarKarartma, ayarlarPaneli);
            SatirlariEsitle();
        }

        /// Görünür ayar satırlarını eşit aralıkla, kurulumdaki bandın (ilk satır 668, son satır -612) ortasına dizer:
        /// bir satır gizlenince üstte ve altta eşit boşluk kalır. Sıra kurulumdaki yukarıdan aşağı sıradır.
        void SatirlariDiz()
        {
            if (ayarlarPaneli == null) return;
            if (ayarSatirlari == null)
            {
                ayarSatirlari = new System.Collections.Generic.List<RectTransform>();
                foreach (Transform c in ayarlarPaneli) if (c.name.EndsWith("Satiri")) ayarSatirlari.Add((RectTransform)c);
                ayarSatirlari.Sort((a, b) => b.anchoredPosition.y.CompareTo(a.anchoredPosition.y));
            }
            int n = 0; foreach (var r in ayarSatirlari) if (r.gameObject.activeSelf) n++;
            const float aralik = 128f, merkez = (668f - 612f) / 2f;
            float y = merkez + (n - 1) * aralik / 2f;
            foreach (var r in ayarSatirlari)
            {
                if (!r.gameObject.activeSelf) continue;
                r.anchoredPosition = new Vector2(r.anchoredPosition.x, y); y -= aralik;
            }
        }
        System.Collections.Generic.List<RectTransform> ayarSatirlari;

        void AyarlariKapat() => PanoKapat(ayarlarEkrani, ayarlarKarartma, ayarlarPaneli);

        void EmekAc()
        {
            if (emekEkrani == null) return;
            if (emekYazi != null)
            {
                emekYazi.text = EmekMetni();
                Canvas.ForceUpdateCanvases();
                var sr = emekYazi.GetComponentInParent<ScrollRect>(); if (sr != null) sr.verticalNormalizedPosition = 1f; // en baştan
            }
            PanoAc(emekEkrani, emekKarartma, emekPaneli);
        }

        void EmekKapat() => PanoKapat(emekEkrani, emekKarartma, emekPaneli);

        /// Ayarlar satırlarının yazıları aynı boyda olsun (2026-12-14): her biri sığdığı en büyük boya göre ölçülür,
        /// hepsi en küçüğüne çekilir; böylece uzun satır (ör. "Satın alımları geri yükle") ötekilerden küçük kalmaz, taşma da olmaz.
        /// Dil değişince ve bir frame sonra (DilYazi'lar da güncellendikten sonra) yeniden ölçülür.
        void SatirlariEsitle()
        {
            if (ayarlarPaneli == null) return;
            float enKucuk = float.MaxValue; var liste = new System.Collections.Generic.List<TMP_Text>();
            foreach (Transform satir in ayarlarPaneli)
            {
                if (!satir.name.EndsWith("Satiri")) continue;
                var y = satir.Find("Yazi")?.GetComponent<TMP_Text>(); if (y == null) continue;
                y.enableAutoSizing = true; y.ForceMeshUpdate();
                enKucuk = Mathf.Min(enKucuk, y.fontSize); liste.Add(y);
            }
            if (liste.Count == 0) return;
            foreach (var y in liste) { y.enableAutoSizing = false; y.fontSize = enKucuk; }
        }

        // "İlerlemeyi sıfırla" kaldırıldı (2026-12-15 kullanıcı kararı): benzer oyunlarda yok, bölümler menüden yeniden oynanır;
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
            SiralamaZaman();
            var k = Keyboard.current;
            if (k == null || !k.escapeKey.wasPressedThisFrame) return;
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
        void OnApplicationPause(bool durdu) { if (durdu) sureAtla = true; if (durdu && !Reklam.Gosteriyor) Duraklat(); }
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
