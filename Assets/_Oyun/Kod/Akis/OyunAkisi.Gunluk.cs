using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// Açılıp kapanan keçe pano (ekran + karartma + panel).
    [Serializable]
    public class PanoRef
    {
        public RectTransform ekran, panel;
        public Image kar;
        public bool Acik => ekran != null && ekran.gameObject.activeSelf;
    }

    /// <summary>
    /// Bağlılık ve gelir (2026-12-14, kullanıcı kararları):
    /// • Günlük hediye: 7 günlük takvim, her gün bir kutu (ipucu). Gün kaçarsa takvim SIFIRLANMAZ (yumuşak yol); kaçırılan
    ///   gün(ler) bugünkü kutudan sonra reklam izlenerek alınır (en çok 2). Bugünkü kutu reklamla iki katı alınabilir.
    /// • Yıldız sandığı: ilki 6 yıldızda, sonra her 15 yıldızda bir sandık, açınca +1 ipucu. Bitiş panosunda ilerleme çubuğu;
    ///   sandık dolunca orada açılır (ilk oturum, 2026-12-15).
    /// • Takvim akış içinde de (2026-12-15): günde bir, bir seviye bitince sonraki seviyeden önce açılır (hediye bekliyorsa);
    ///   Seviye 10'un ilk bitişinde "yarın" kancası (yarınki kutu öne çıkar).
    /// • İpucu dükkânı: ipucu bitince açılır: reklamla +1, ya da 5/15/40 ipucu paketi.
    /// • Başlangıç paketi: Reklamsız + 10 ipucu; en az 8 seviye bitmiş ve kurulum gününden sonraki bir günde (2. oyun günü);
    ///   72 saatlik süre ilk gösterildiği an başlar, menüde geri sayım rozeti.
    /// • Puan isteği: hemen değil: en az 8 seviye açılmış, en az 2 farklı günde oynanmış, 3 yıldızlı bitişten sonra
    ///   menüye/haritaya dönünce bir kez sorulur. "Sevdim" → mağazanın kendi puan penceresi.
    /// </summary>
    public partial class OyunAkisi
    {
        [Header("Bitiş panosu: sandık çubuğu (2026-12-15)")]
        public RectTransform sandikSerit;
        public Image sandikSeritDolgu;
        public TMP_Text sandikSeritYazi;

        [Header("Günlük hediye / sandık / dükkân (2026-12-14)")]
        public KeceDugme gunlukDugmesi;
        public RectTransform gunlukNokta;
        public GunlukDugmeAni gunlukAni; // tur 13 · A fiyonklu kutu (2026-12-22)
        public KeceDugme sandikDugmesi;
        public RectTransform sandikRozet;
        public TMP_Text sandikRozetYazi;
        public RectTransform teklifRozeti;
        public TMP_Text teklifRozetSure;

        public PanoRef takvimPano;
        public RectTransform[] takvimKutu;
        public TMP_Text[] takvimKutuMiktar, takvimKutuAd;
        public Image[] takvimKutuTik, takvimKutuSimge;
        public RectTransform[] takvimKutuVideo;
        public KeceDugme takvimAlDugmesi, takvimIkiKatDugmesi, takvimKapat;
        public TMP_Text takvimAlYazi, takvimIkiKatYazi, takvimBilgi;

        public KutuAcilisi kutuAcilisi;

        public PanoRef dukkanPano;
        public KeceDugme dukkanKapat, dukkanReklam;
        public TMP_Text dukkanReklamYazi, dukkanSayi;
        public KeceDugme[] dukkanPaket;
        public TMP_Text[] dukkanFiyat;

        public PanoRef teklifPano;
        public KeceDugme teklifAl, teklifKapat;
        public TMP_Text teklifFiyat, teklifSure;

        public Sprite sandikSprite, ampulSprite, takvimSprite;

        static readonly int[] TakvimOdul = { 1, 1, 1, 1, 2, 1, 3 }; // haftada 10 (kullanıcı kararı 2026-12-16: "daha sıkı"; eskiden 14)
        const int SandikYildiz = 2, TakvimYildiz = 3; // meta ev yıldız kaynakları
        const int SandikAdim = 15, SandikOdul = 1, TeklifSaat = 72, TeklifSeviye = 8, PuanSeviye = 8, EnCokTelafi = 2;
        /// Sandık eşikleri (toplam yıldız): ilki 6 (ilk oturumda görülsün), sonra her 15'te bir (21, 36, 51...).
        static readonly int[] SandikEsikleri = { 6, 21 };
        const string KGunSira = "gunluk.sira", KGunTarih = "gunluk.tarih", KGunTelafi = "gunluk.telafi", KGunTelafiBas = "gunluk.telafiBas", KGunGoster = "gunluk.gosterildi",
            KSandik = "sandik.acilan", KSandikRekor = "sandik.yildizRekor", KTeklifBasla = "teklif.basla", KIpucuBitti = "ipucu.ilkBitis", KTeklifGoster = "teklif.gosterildi",
            KPuan = "puan.soruldu", KOyunGun = "oyun.gunSayisi", KOyunSon = "oyun.sonGun",
            KGunEnBuyuk = "gunluk.enBuyukGun", KTeklifEnBuyuk = "teklif.enBuyukSn", KKanca = "gunluk.kancaSv10";
        static readonly Magaza.Urun[] DukkanUrun = { Magaza.Urun.Ipucu5, Magaza.Urun.Ipucu15, Magaza.Urun.Ipucu40 };
        /// Meta Ev yıldız paketleri (2026-12-20): aynı dükkân panosu "yıldız" kipinde (Evim'deki yıldız sayacından açılır).
        static readonly Magaza.Urun[] YildizUrun = { Magaza.Urun.Yildiz10, Magaza.Urun.Yildiz30, Magaza.Urun.Yildiz80 };
        bool dukkanYildiz; Sprite dukkanAmpulSprite;
        Magaza.Urun DukkanPaketi(int i) => dukkanYildiz ? YildizUrun[i] : DukkanUrun[i];

        static int Bugun => (int)(DateTime.Now.Date.Ticks / TimeSpan.TicksPerDay);
        static long SimdiSn => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        // ---- saat hilesine karşı (denetim 2026-12-14): görülen en ileri gün saklanır; saat geri alındıysa (bugün < en ileri gün)
        // takvimde hiçbir şey alınamaz, kaçırılan gün de doğmaz. Kutu yalnız son alınan günden KESİN sonraki bir günde açılır.
        static int GunEnBuyuk
        {
            get
            {
                int b = Bugun, e = Kayit.GetInt(KGunEnBuyuk, 0);
                if (b > e) { Kayit.SetInt(KGunEnBuyuk, b); Kayit.Save(); return b; }
                return e;
            }
        }
        static bool SaatGeri => Bugun < GunEnBuyuk;

        /// Başlangıç paketinin saati: görülen en ileri an (saat geri alınınca süre uzamaz).
        static long TeklifSimdi
        {
            get
            {
                long s = SimdiSn, e = UzunOku(KTeklifEnBuyuk);
                if (s > e) { Kayit.SetString(KTeklifEnBuyuk, s.ToString()); return s; }
                return e;
            }
        }

        /// PlayerPrefs'teki sayı yazısı (bozuksa 0).
        static long UzunOku(string k) => long.TryParse(Kayit.GetString(k, "0"), out long v) ? v : 0;
        bool dukkanZamanDurdu;

        void GunlukBaslat()
        {
            _ = Reklam.KurulumGunu; // kurulum günü (ilk açılışta yazılır; gün sayacından önce: eski oyuncu eski sayılsın)
            // oynanan farklı gün sayısı (puan isteği için)
            if (Bugun > Kayit.GetInt(KOyunSon, 0) && !SaatGeri)
            {
                Kayit.SetInt(KOyunSon, Bugun); Kayit.SetInt(KOyunGun, Kayit.GetInt(KOyunGun, 0) + 1); Kayit.Save();
            }
            if (gunlukDugmesi != null) gunlukDugmesi.tiklandi.AddListener(GunlukDokun);
            if (sandikDugmesi != null) sandikDugmesi.tiklandi.AddListener(SandikAc);
            if (takvimKapat != null) takvimKapat.tiklandi.AddListener(TakvimKapat);
            if (takvimAlDugmesi != null) takvimAlDugmesi.tiklandi.AddListener(TakvimAl);
            if (takvimIkiKatDugmesi != null) takvimIkiKatDugmesi.tiklandi.AddListener(TakvimIkiKat);
            if (dukkanKapat != null) dukkanKapat.tiklandi.AddListener(DukkanKapat);
            if (dukkanReklam != null) dukkanReklam.tiklandi.AddListener(DukkanReklam);
            if (dukkanPaket != null)
                for (int i = 0; i < dukkanPaket.Length; i++) { int k = i; dukkanPaket[i].tiklandi.AddListener(() => PaketAl(DukkanPaketi(k), k)); }
            if (teklifAl != null) teklifAl.tiklandi.AddListener(() => PaketAl(Magaza.Urun.Baslangic));
            if (teklifKapat != null) teklifKapat.tiklandi.AddListener(() => PanoKapat(teklifPano));
            if (teklifRozeti != null) { var d = teklifRozeti.GetComponent<KeceDugme>(); if (d != null) d.tiklandi.AddListener(TeklifAc); }
            Magaza.Degisti += GunlukMenuYenile; Magaza.Degisti += DukkanMagazaDegisti;
            Magaza.IpucuGeldi += MagazaIpucu; Magaza.YildizGeldi += MagazaYildiz;
            Reklam.OdulluYuklendi += OdulluReklamGeldi;
            InvokeRepeating(nameof(TeklifSaati), 1f, 1f);
        }

        void PanoAc(PanoRef p) { if (p?.ekran != null) PanoAc(p.ekran, p.kar, p.panel); }
        void PanoKapat(PanoRef p) { if (p?.ekran != null) PanoKapat(p.ekran, p.kar, p.panel); }

        /// Esc / geri tuşu: açık bağlılık panosunu kapatır.
        bool GunlukGeri()
        {
            if (kutuAcilisi != null && kutuAcilisi.Acik) { kutuAcilisi.Kapat(); return true; }
            if (dukkanPano.Acik) { DukkanKapat(); return true; }
            if (takvimPano.Acik) { TakvimKapat(); return true; }
            if (teklifPano.Acik) { PanoKapat(teklifPano); return true; }
            if (siralamaPano != null && siralamaPano.Acik) { PanoKapat(siralamaPano); return true; }
            if (albumPano != null && albumPano.Acik) { AlbumKapat(); return true; }
            return false;
        }

        bool PanoAcikMi => (kutuAcilisi != null && kutuAcilisi.Acik) || (siralamaPano != null && siralamaPano.Acik) || (albumPano != null && albumPano.Acik) || dukkanPano.Acik || takvimPano.Acik || teklifPano.Acik;

        void IpucuEkle(int n)
        {
            ipucu += n; IpucuKaydet();
            if (ipucuSayisi != null) { ipucuSayisi.text = ipucu.ToString(); Tween.PunchScale(ipucuSayisi.transform.parent, Vector3.one * 0.4f, 0.35f, 8); }
            if (dukkanSayi != null) dukkanSayi.text = Dil.F("dukkan.sayi", "İpucun: {0}", ipucu);
        }

        // ================= menü =================
        /// Menü açılınca: Günlük noktası, sandık rozeti, teklif rozeti; günde bir kendiliğinden açılan pano (önce puan, sonra teklif, sonra takvim).
        void GunlukMenuYenile()
        {
            GunlukVurgu(TakvimAlinabilir || Telafi > 0);
            if (sandikRozet != null)
            {
                bool hazir = SandikHazir;
                SandikIlerleme(SandikRekor, out int ic, out int boy);
                sandikRozetYazi.text = hazir ? "!" : $"{ic}/{boy}"; // rekordan: sıfırlama/yeni bölümler ilerlemeyi geri almaz
                sandikDugmesi.NabizAyarla(hazir);
            }
            TeklifSaati();
            SiralamaRozetYenile();
        }

        /// Günlük düğmesi (tur 13 · A fiyonklu kutu, 2026-12-22): hediye hazırken kutu simgesi 4 sn'de bir hoplar; alınınca takvim + ✓ + sayaç.
        /// Pano açıkken hâl değişmez: kapanınca (TakvimKapat) yeniden bakılır ve geçiş menüde görünürken oynar. Yeni günün ilk menüsünde bir kez uyanır.
        const string KGunUyan = "gunluk.uyandi";
        void GunlukVurgu(bool bekliyor)
        {
            if (gunlukNokta != null && !gunlukNokta.gameObject.activeSelf) gunlukNokta.gameObject.SetActive(true);
            if (gunlukAni == null) { if (gunlukNokta != null) gunlukNokta.gameObject.SetActive(bekliyor); return; }
            if (takvimPano.Acik || (kutuAcilisi != null && kutuAcilisi.Acik)) return;
            bool menude = anaEkran != null && anaEkran.gameObject.activeInHierarchy;
            bool uyan = bekliyor && menude && GunTarih > 0 && Kayit.GetInt(KGunUyan, 0) < Bugun;
            if (uyan) { Kayit.SetInt(KGunUyan, Bugun); Kayit.Save(); }
            gunlukAni.Ayarla(bekliyor, menude, uyan);
            if (!bekliyor) gunlukAni.Sayac(GunlukDugmeAni.Kalan());
        }

        /// Günlük düğmesine dokunma: hediye hazırsa önce kapak uçar (0,3 sn), sonra takvim panosu açılır.
        bool gunlukAciliyor;
        void GunlukDokun()
        {
            if (gunlukAciliyor || takvimPano.Acik) return;
            if (gunlukAni != null && gunlukAni.Hazir)
            {
                gunlukAciliyor = true; gunlukAni.Dokun();
                Tween.Delay(this, 0.3f, t => { t.gunlukAciliyor = false; t.TakvimAc(); }, useUnscaledTime: true);
                return;
            }
            TakvimAc();
        }

        /// Ertelenen iş 4 (kullanıcı kararı 2026-12-21): kendiliğinden açılan pano (takvim, puan, teklif) yalnız SAKİN ana menüde açılır:
        /// ana menü ekranda ve hiçbir geçişte değil (bölüme giriş/yükleme ekranı, Evim, harita, bölüm ekranı, plan anı), başka pano,
        /// kart (teklif/bildirim izni kartı, kartpostal, yaş kapısı) ya da duraklatma açık değil, dokunma kilidi (geçiş sürüyor) yok.
        /// Kök neden: menüye dönüşte 0,8 sn sonra çalışan gecikmeli çağrı yalnız "ana menü etkin mi" diye bakıyordu; Evim kapanırken
        /// menüye dönülüp hemen ardından haritaya geçiliyor (EvimKapat → AnaEkranaDon + 0,2 sn sonra HaritaAc), ana menü giderken
        /// çıkış canlandırması sürdüğü için hâlâ etkin sayılıyor ve takvim haritanın üstünde açılıyordu; açılışta da (ilk) hediye
        /// alınmadıkça her oyun açılışında açılıyordu (günde bir değil).
        bool MenuSakin =>
            anaEkran != null && anaEkran.gameObject.activeSelf
            && (harita == null || !harita.gameObject.activeSelf)
            && evEkran == null
            && (bolumEkrani == null || !bolumEkrani.gameObject.activeSelf)
            && (duraklatEkrani == null || !duraklatEkrani.gameObject.activeSelf)
            && !planSuruyor && !YuklemeEkrani.Acik && !Dokunma.Kilitli && !PanoAcikMi
            && !TeklifKarti.Acik && FindAnyObjectByType<YasKapisi>() == null;

        void MenuOtomatikPano(bool ilk = false)
        {
            if (acik < 1 || !MenuSakin) return; // ilk seviye bitmeden hiçbir şey açılmaz
            // takvim günde bir kez kendiliğinden açılır (alınabilir hediye varken); kapatılırsa menüde düğme vurgulanır.
            // Oyun açılışında (ilk) takvim puan/teklif sorusundan önce gelir.
            bool takvim = TakvimAlinabilir && Kayit.GetInt(KGunGoster, 0) < Bugun;
            if (!takvim) DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.Takvim); // koşulu kalkan istek sırayı tutmasın
            if (!TeklifEtkin || Kayit.GetInt(KTeklifGoster, 0) != 0) DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.Teklif);
            // ortak pencere sırası (mobil test 3, 2026-12-22): her kendiliğinden pano önce DiyalogSirasi'na sorar; ara/oturum sınırı
            // tutmazsa istek kayıtta kalır, sonraki sakin menüde yeniden denenir (bayrak yalnız gösterilince yazılır)
            // Her menü açılışında en çok bir pano denenir. Varsayılan sıra: (oyun açılışında) takvim, puan, takvim, teklif (dönüş
            // günlerinde önce takvim, teklif sonraki menü açılışında, 2026-12-15); ama daha çok ertelenmiş istek öne geçer (aç kalmasın)
            bool teklif = TeklifEtkin && Kayit.GetInt(KTeklifGoster, 0) == 0;
            var ad = MenuAdaylari; ad.Clear();
            if (ilk && takvim) ad.Add(DiyalogSirasi.Tur.Takvim);
            if (PuanBekliyor) ad.Add(DiyalogSirasi.Tur.Puan);
            if (takvim && !ad.Contains(DiyalogSirasi.Tur.Takvim)) ad.Add(DiyalogSirasi.Tur.Takvim);
            if (teklif) ad.Add(DiyalogSirasi.Tur.Teklif);
            if (ad.Count == 0) return;
            switch (DiyalogSirasi.Sec(ad[0], ad.ToArray()))
            {
                case DiyalogSirasi.Tur.Takvim: if (Goster(DiyalogSirasi.Tur.Takvim)) { Kayit.SetInt(KGunGoster, Bugun); Kayit.Save(); TakvimAc(); } break;
                case DiyalogSirasi.Tur.Puan: PuanSor(); break;
                case DiyalogSirasi.Tur.Teklif: if (Goster(DiyalogSirasi.Tur.Teklif)) { Kayit.SetInt(KTeklifGoster, 1); Kayit.Save(); TeklifAc(); } break;
            }
        }
        static readonly System.Collections.Generic.List<DiyalogSirasi.Tur> MenuAdaylari = new();

        /// Ortak sıraya sorar; izin varsa gösterildi sayar.
        static bool Goster(DiyalogSirasi.Tur t)
        {
            if (!DiyalogSirasi.Izin(t)) return false;
            DiyalogSirasi.Gosterildi(t); return true;
        }

        // ================= takvim =================
        static int GunSira { get => Kayit.GetInt(KGunSira, 0); set => Kayit.SetInt(KGunSira, value); }
        static int GunTarih { get => Kayit.GetInt(KGunTarih, 0); set => Kayit.SetInt(KGunTarih, value); }
        static int Telafi { get => GunTarih == Bugun && !SaatGeri ? Mathf.Clamp(Kayit.GetInt(KGunTelafi, 0), 0, 7) : 0; set => Kayit.SetInt(KGunTelafi, value); }
        /// Bugün reklamla alınabilecek kaçırılan günlerin ilk kutusu (2026-12-15): kaçırılan günler bugünkü kutudan ÖNCE dizilir.
        static int TelafiBas { get => Kayit.GetInt(KGunTelafiBas, 0); set => Kayit.SetInt(KGunTelafiBas, value); }
        /// Bugün alınacak kutu: kaçırılan gün kutularından sonra gelir.
        static int BugunKutu => Mathf.Clamp(GunSira + Mathf.Min(BekleyenTelafi, 6 - Mathf.Min(GunSira, 6)), 0, 6);
        static bool TakvimAlinabilir => !SaatGeri && Bugun > GunTarih;
        /// Bugünkü kutu alınmadan önce, aradaki kaçırılan gün sayısı (yumuşak yol: takvim sıfırlanmaz, en çok 2'si reklamla alınır).
        static int BekleyenTelafi => GunTarih <= 0 || SaatGeri ? 0 : Mathf.Clamp(Bugun - GunTarih - 1, 0, EnCokTelafi);

        void TakvimAc()
        {
            if (takvimPano?.ekran == null) return;
            if (TakvimAlinabilir && GunSira >= 7) { GunSira = 0; Kayit.Save(); } // hafta bitti: yeni takvim
            TakvimCiz();
            PanoAc(takvimPano);
            // kutular sırayla belirirken tık sesi yükselir; bugünkü kutu en son ışıltıyla
            for (int i = 0; i < 7; i++) { int k = i; Tween.Delay(this, 0.14f + k * 0.035f, _ => Ses.Cal(Ses.Tur.Tik, 0.35f, 1f + k * 0.07f), useUnscaledTime: true); }
            if (TakvimAlinabilir) Tween.Delay(this, 0.55f, _ => Ses.Cal(Ses.Tur.Isilti, 0.5f, 1.1f), useUnscaledTime: true);
            Tween.Delay(this, 0.6f, t => { if (t.takvimPano.Acik) t.TakvimCiz(); }, useUnscaledTime: true); // sıralı belirişten sonra bugünkü kutu nabız atmaya başlar
        }

        /// Takvim kapanınca akış sürer (seviye arası takvimde sonraki seviye).
        Action takvimSonra;
        void TakvimKapat()
        {
            PanoKapat(takvimPano);
            Tween.Delay(this, 0.35f, t => { if (!t.PanoAcikMi) t.GunlukVurgu(TakvimAlinabilir || Telafi > 0); }, useUnscaledTime: true); // düğme geçişi menüde görünsün
            var s = takvimSonra; takvimSonra = null;
            if (s != null) Tween.Delay(this, 0.3f, _ => s(), useUnscaledTime: true);
        }

        /// Seviye arası (bitişten sonra, sonraki seviyeden önce). 2026-12-21'den beri pano burada açılmaz (kendiliğinden yalnız
        /// sakin ana menüde, bkz. MenuSakin); tek istisna 5. seviye sonundaki ilk hediye (true döner, kapanınca 'sonra').
        /// Seviye 10 "yarın" kancası işlenir (bugünkü hediye alınmışsa kısa not).
        bool AkisTakvimi(Action sonra)
        {
            if (takvimPano?.ekran == null || acik < 1 || PanoAcikMi) return false;
            // A3 ilk oturum (kullanıcı kararı 2026-12-22): 5. seviye bitince takvim BİR KEZ seviye arasında açılır (2026-12-21
            // "bölüm geçişinde takvim açılmaz" kuralının tek istisnası): ilk hediye alınır, yarınki kutu "Yarın" der; kapanınca
            // bildirim izni kartı ("Yarın yeni hediye var") gelir (Devam zinciri).
            if (bolumNo == IlkHediyeSeviye && Kayit.GetInt(KIlkHediye, 0) == 0 && TakvimAlinabilir && !SaatGeri)
            {
                Kayit.SetInt(KIlkHediye, 1); Kayit.SetInt(KGunGoster, Bugun); Kayit.Save();
                takvimSonra = sonra;
                TakvimAc();
                KilidiAc(0.45f); // geçiş düğmesinin kilidi: takvim kutusu dokunulabilsin
                return true;
            }
            bool bekliyor = TakvimAlinabilir && Kayit.GetInt(KGunGoster, 0) < Bugun;
            bool kanca = bolumNo == 9 && Kayit.GetInt(KKanca, 0) == 0 && !SaatGeri;
            if (!bekliyor && !kanca) return false;
            if (!bekliyor)
            {
                // kanca, ama bugünkü hediye zaten alınmış (2026-12-15, kullanıcı: "hakkım yok ama takvim açıldı"): pano açılmaz, kısa not düşülür
                Kayit.SetInt(KKanca, 1); Kayit.Save();
                Bildir(Dil.T("takvim.yarin", "Yarın gel: takvimde yeni hediye seni bekliyor!"));
                return false;
            }
            // Ertelenen iş 4 (2026-12-21): bölüm geçişinde takvim kendiliğinden açılmaz; hediye ana menüye dönünce (günde bir) açılır
            if (kanca) { Kayit.SetInt(KKanca, 1); Kayit.Save(); }
            return false;
        }

        void TakvimCiz()
        {
            int sira = GunSira; bool bugun = TakvimAlinabilir;
            int bugunKutu = bugun ? BugunKutu : -1;
            // kaçırılan günler bugünkü kutudan önce (2026-12-15): alınmadan önce sira..bugunKutu-1, alındıktan sonra TelafiBas'tan
            int telafi = bugun ? bugunKutu - sira : Telafi;
            int telafiBas = bugun ? sira : TelafiBas;
            for (int i = 0; i < 7; i++)
            {
                var k = takvimKutu[i]; var kece = k.GetComponent<Kece>();
                takvimKutuMiktar[i].text = "+" + TakvimOdul[i];
                takvimKutuAd[i].text = Dil.F("takvim.gun", "{0}. gün", i + 1);
                bool kacan = i >= telafiBas && i < telafiBas + telafi, alindi = i < sira && !kacan, bugunku = i == bugunKutu;
                takvimKutuTik[i].gameObject.SetActive(alindi);
                if (takvimKutuSimge != null && takvimKutuSimge[i] != null) takvimKutuSimge[i].gameObject.SetActive(!alindi);
                takvimKutuVideo[i].gameObject.SetActive(kacan);
                var ay = ArayuzAyarlari.Ornek;
                kece.RenkAyarla(alindi ? new Color(0.62f, 0.56f, 0.50f) : bugunku ? ay.turuncu : kacan ? ay.mor : i == 6 ? ay.hardal : ay.camgobegi);
                Tween.StopAll(k); k.localScale = Vector3.one; k.localEulerAngles = Vector3.zero;
                if (bugunku) Tween.Scale(k, Vector3.one * 1.07f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                TakvimCanli(i, k, bugunku, kacan, alindi);
            }
            // yarın kancası (2026-12-15): bugünkü alındıysa yarınki kutu "Yarın" yazar, hafifçe nabız atar
            bool yarinVar = !bugun && telafi == 0 && sira < 7 && !SaatGeri;
            if (yarinVar)
            {
                takvimKutuAd[sira].text = Dil.T("takvim.yarinKutu", "Yarın");
                Tween.Scale(takvimKutu[sira], Vector3.one * 1.04f, 0.8f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            }
            // düğmeler hiç kaybolmaz (2026-12-15): kullanılamayınca yerinde soluk ve dokunulmaz durur
            bool reklam = Reklam.OdulluHazir;
            takvimAlDugmesi.gameObject.SetActive(true);
            takvimIkiKatDugmesi.gameObject.SetActive(true);
            takvimAlYazi.text = bugun ? Dil.F("takvim.al", "AL: +{0} ipucu", TakvimOdul[bugunKutu]) : Dil.T("takvim.alindi", "Bugünkü hediye alındı");
            if (bugun)
                takvimIkiKatYazi.text = reklam ? Dil.T("takvim.ikiKat", "Reklam izle, 2 katı al") : Dil.T("takvim.reklamYok", "Reklam şu an yok, sonra dene");
            else if (telafi > 0)
                takvimIkiKatYazi.text = reklam ? Dil.T("takvim.telafi", "Kaçırdığın günü al (reklam)") : Dil.T("takvim.reklamYok", "Reklam şu an yok, sonra dene");
            else
                takvimIkiKatYazi.text = Dil.T("takvim.ikiKat", "Reklam izle, 2 katı al");
            Soluk(takvimAlDugmesi, !bugun);
            Soluk(takvimIkiKatDugmesi, !reklam || (!bugun && telafi <= 0));
            ((RectTransform)takvimIkiKatDugmesi.transform).anchoredPosition = new Vector2(0, -440f);
            takvimBilgi.text = yarinVar ? Dil.F("takvim.yarinOdul", "Yarın +{0} ipucu seni bekliyor!", TakvimOdul[sira])
                : !bugun && telafi == 0
                ? Dil.T("takvim.yarin2", "Yarın yeni hediyen seni bekliyor!")
                : Dil.T("takvim.bilgi", "Bir gün kaçırsan da takvim sıfırlanmaz.");
        }

        /// Kullanılamayan takvim düğmesi: yerinde kalır, soluk ve dokunulmaz (reklam yok, bugünkü hediye alındı).
        static void Soluk(Component dugme, bool soluk)
        {
            if (dugme == null) return;
            var cg = dugme.GetComponent<CanvasGroup>();
            if (cg == null) cg = dugme.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = soluk ? 0.45f : 1f; cg.interactable = cg.blocksRaycasts = !soluk;
        }

        /// Ödüllü reklam sonradan yüklendi: takvim açıksa düğme canlanır.
        void OdulluReklamGeldi() { if (takvimPano != null && takvimPano.Acik) TakvimCiz(); }

        void TakvimAl() => TakvimKutuAc(1);

        void TakvimIkiKat()
        {
            bool bugun = TakvimAlinabilir;
            if (!bugun && Telafi <= 0) return;
            if (!Reklam.OdulluHazir) { Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
            Reklam.OdulluGoster(bugun ? "takvim2x" : "telafi", izledi =>
            {
                if (!izledi) { Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
                if (bugun) TakvimKutuAc(2);
                else TelafiAc();
            });
        }

        void TakvimKutuAc(int kat)
        {
            if (!TakvimAlinabilir) return;
            int bas = Mathf.Clamp(GunSira, 0, 6), sira = BugunKutu; // kaçırılan günler (bas..sira-1) bugün reklamla alınabilir
            int odul = TakvimOdul[sira] * kat;
            GunSira = sira + 1; GunTarih = Bugun; TelafiBas = bas; Telafi = sira - bas; Kayit.Save();
            Analiz.TakvimAlindi(sira + 1, odul, kat);
            if (sira == 6) Ev.YildizEkle(TakvimYildiz * kat, "takvim"); // haftanın 7. günü: ipucuna ek yıldız (meta ev)
            KutuAcildi(sira, odul, kat > 1 ? Dil.T("takvim.ikiKatAlindi", "İki katı!") : null);
        }

        void TelafiAc()
        {
            int t = Telafi; if (t <= 0) return;
            int sira = Mathf.Clamp(TelafiBas, 0, 6);
            TelafiBas = sira + 1; Telafi = t - 1; Kayit.Save();
            KutuAcildi(sira, TakvimOdul[sira], Dil.T("takvim.telafiAlindi", "Kaçırdığın gün geri geldi!"));
        }

        void KutuAcildi(int sira, int odul, string not)
        {
            var k = takvimKutu[sira];
            Tween.StopAll(k); k.localScale = Vector3.one;
            Ses.Cal(Ses.Tur.Kapak); Titresim.Cal(Titresim.Tur.Basari);
            Tween.PunchLocalRotation(k, new Vector3(0, 0, 14), 0.4f, 8, useUnscaledTime: true);
            Tween.Delay(this, 0.42f, a =>
                {
                    a.TakvimCiz(); a.GunlukMenuYenile();
                    a.takvimKutuTik[sira].gameObject.SetActive(false); // mühür, ödül açılışı kapanınca basılır
                    a.OdulGoster(KutuAcilisi.Tur.Hediye, Dil.F("takvim.gun", "{0}. gün", sira + 1),
                        (not != null ? not + "\n" : "") + Dil.F("odul.ipucu", "+{0} ipucu", odul), odul, 3, () => a.TakvimMuhur(sira));
                }, useUnscaledTime: true);
        }

        // ================= ödül: kutu açılışı (tur7 · A) =================
        /// İpucu hemen hesaba eklenir (uygulama kapansa da kaybolmaz); kutu açılışı sayacı eskiden yeniye sayarak gösterir.
        void OdulGoster(KutuAcilisi.Tur tur, string baslik, string yazi, int ipucuEk, int dokunus, Action sonra = null)
        {
            int once = ipucu;
            ipucu += ipucuEk; IpucuKaydet();
            if (kutuAcilisi == null) { if (ipucuSayisi != null) ipucuSayisi.text = ipucu.ToString(); Bildir(yazi); sonra?.Invoke(); return; }
            BildirimKapat();
            kutuAcilisi.Ac(tur, baslik, yazi, once, ipucuEk, dokunus, () =>
            {
                if (ipucuSayisi != null) ipucuSayisi.text = ipucu.ToString();
                if (dukkanSayi != null) dukkanSayi.text = Dil.F("dukkan.sayi", "İpucun: {0}", ipucu);
                sonra?.Invoke();
            });
        }

        // ================= yıldız sandığı =================
        static int SandikAcilan => Kayit.GetInt(KSandik, 0);
        /// n. sandığın (0'dan) eşiği; n < 0 → 0.
        static int SandikEsik(int n) => n < 0 ? 0 : n < SandikEsikleri.Length ? SandikEsikleri[n]
            : SandikEsikleri[SandikEsikleri.Length - 1] + (n - SandikEsikleri.Length + 1) * SandikAdim;
        /// Sıradaki sandığın dilimi içindeki ilerleme (0..boy); eski kayıtta (15'lik eşikler) de hiç eksi ya da boydan büyük olmaz.
        static void SandikIlerleme(int rekor, out int ic, out int boy)
        {
            int n = SandikAcilan, once = SandikEsik(n - 1);
            boy = Mathf.Max(1, SandikEsik(n) - once);
            ic = Mathf.Clamp(rekor - once, 0, boy);
        }
        /// Sandık ilerlemesi (2026-12-14): toplam yıldız bölümler yenilenince ya da ilerleme sıfırlanınca düşebilir; sandık
        /// hep ulaşılmış en yüksek toplamdan (hiç düşmeyen rekor) sayılır. Eski kayıtta rekor yoksa açılmış sandıkların eşiğiyle başlar.
        /// Sıfırlama rekoru silmez: aynı sandıklar yeniden açılamaz.
        int SandikRekor
        {
            get
            {
                int kayit = Kayit.GetInt(KSandikRekor, -1);
                int r = Mathf.Max(kayit, Mathf.Max(yildiz, SandikEsik(SandikAcilan - 1)));
                if (r != kayit) { Kayit.SetInt(KSandikRekor, r); Kayit.Save(); }
                return r;
            }
        }
        bool SandikHazir => SandikRekor >= SandikEsik(SandikAcilan);

        void SandikAc() => SandikAc(null, null);

        /// Sandığı açar (menüdeki düğme ya da bitiş panosundaki çubuk zıplar, sonra büyük sandık ekrana düşer); hazır değilse kalanı söyler.
        void SandikAc(Transform kaynak, Action sonra)
        {
            if (kaynak == null) kaynak = sandikDugmesi.transform;
            if (!SandikHazir)
            {
                Salla(kaynak);
                int kalan = Mathf.Max(1, SandikEsik(SandikAcilan) - SandikRekor);
                Bildir(Dil.F("sandik.kalanYeni", "Sandığa {0} yıldız kaldı!", kalan));
                return;
            }
            Kayit.SetInt(KSandik, SandikAcilan + 1); Kayit.Save();
            Analiz.SandikAcildi(SandikAcilan, SandikOdul);
            Ev.YildizEkle(SandikYildiz, "sandik"); // meta ev yıldız kaynağı (Meta_Ev_Plani faz 6)
            GunlukMenuYenile();
            Ses.Cal(Ses.Tur.Zipla, 0.6f, 1.1f);
            Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.PunchScale(kaynak, Vector3.one * 0.25f, 0.35f, 8, useUnscaledTime: true))
                .ChainCallback(this, a => a.OdulGoster(KutuAcilisi.Tur.Sandik, Dil.T("sandik.baslik", "Yıldız sandığı!"),
                    Dil.F("odul.ipucuYildiz", "+{0} ipucu, +{1} yıldız", SandikOdul, SandikYildiz), SandikOdul, 3, () => a.SandikIkiKat(sonra)));
        }

        /// Sandık açıldıktan sonra (2026-12-16, öneriler kararı): reklam hazırsa "2 katı al" teklifi; kabul edilirse ödül bir kez daha.
        void SandikIkiKat(Action sonra)
        {
            // ilk sandıkta teklif yok (A3 ilk oturum, 2026-12-22): ilk dakikalar penceresiz geçsin; 2. sandıktan başlar
            // 13 yaş altında kendiliğinden reklam teklifi yok (A3d yayın uyumluluğu)
            if (YasKapisi.Cocuk || SandikAcilan <= 1 || !Reklam.OdulluHazir || !DiyalogSirasi.Izin(DiyalogSirasi.Tur.SandikIkiKat)) { sonra?.Invoke(); return; } // anlık teklif (ortak sıra)
            DiyalogSirasi.Gosterildi(DiyalogSirasi.Tur.SandikIkiKat);
            TeklifKarti.Ac(Dil.T("sandik.ikiKatBaslik", "Sandığı 2 katına çıkar!"), Dil.F("sandik.ikiKatDugme", "Reklam izle: +{0} ipucu", SandikOdul), 7f, evet =>
            {
                if (!evet) { sonra?.Invoke(); return; }
                Reklam.OdulluGoster("sandik2x", izledi =>
                {
                    if (!izledi) { Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); sonra?.Invoke(); return; }
                    OdulGoster(KutuAcilisi.Tur.Sandik, Dil.T("takvim.ikiKatAlindi", "İki katı!"), Dil.F("odul.ipucu", "+{0} ipucu", SandikOdul), SandikOdul, 1, sonra);
                });
            });
        }

        // ---- bitiş panosundaki sandık çubuğu (2026-12-15): "12/15" + dolgu; bu bitişin yıldızları sayarak dolar; dolarsa sandık
        // panonun üstünde açılır, kapanınca çubuk yeni dilime geçer
        bool sandikBitisteAcilacak;

        void SandikSeridi(Sequence sira, float t, int yeni)
        {
            sandikBitisteAcilacak = false; BitisDugmeleri(true);
            if (sandikSerit == null) return;
            int rOnce = SandikRekor, rSonra = Mathf.Max(rOnce, yildiz + yeni);
            SandikIlerleme(rOnce, out int icOnce, out int boy);
            SandikIlerleme(rSonra, out int icSonra, out _);
            SandikCubuk(icOnce, boy);
            sandikSerit.localScale = Vector3.zero;
            sira.Insert(t, Tween.Scale(sandikSerit, Vector3.one, 0.4f, Ease.OutBack));
            if (icSonra > icOnce)
            {
                sira.Insert(t + 0.35f, Tween.Custom(this, icOnce, icSonra, 0.6f, (a, x) => a.SandikCubuk(Mathf.RoundToInt(x), boy, x), Ease.OutCubic));
                for (int i = 0; i < Mathf.Min(6, icSonra - icOnce); i++) { int n = i; sira.InsertCallback(t + 0.35f + i * 0.1f, () => Ses.Cal(Ses.Tur.Tik, 0.3f, 1.1f + n * 0.08f)); }
            }
            sandikBitisteAcilacak = rSonra >= SandikEsik(SandikAcilan);
            BitisDugmeleri(!sandikBitisteAcilacak); // sandık kazanılacaksa düğmeler sandık akışı bitene kadar kapalı
            if (sandikBitisteAcilacak)
                sira.InsertCallback(t + 1.0f, () =>
                {
                    Ses.Cal(Ses.Tur.Isilti, 0.7f, 1.15f); Titresim.Cal(Titresim.Tur.Orta);
                    Tween.PunchScale(sandikSerit, Vector3.one * 0.12f, 0.4f, 7);
                });
        }

        /// Bitiş sırası bitti: çubuk dolduysa sandık orada açılır.
        void SandikBitisAc()
        {
            // Y2 (kod incelemesi 2026-12-22): bu arada Devam/Tekrar/Ev'e basıldıysa (geçiş kilidi) sandık yeni ekranın üstünde
            // açılmaz; hak kayıttan hesaplandığı için kaybolmaz, ana menüdeki sandık düğmesinden açılır.
            if (!sandikBitisteAcilacak || sandikSerit == null || !bitisEkrani.gameObject.activeSelf || Dokunma.Kilitli || !SandikHazir)
            { sandikBitisteAcilacak = false; BitisDugmeleri(true); SeriOdulAc(); return; }
            sandikBitisteAcilacak = false;
            SandikAc(sandikSerit, () =>
            {
                BitisDugmeleri(true); // sandık ve "2 katı" teklifi (reklam dahil) kapandı
                SeriOdulAc(); // galibiyet serisi ödülü (2026-12-28) sandıktan sonra
                if (sandikSerit == null) return;
                SandikIlerleme(SandikRekor, out int ic, out int boy);
                Tween.Custom(this, 0f, ic, 0.5f, (a, x) => a.SandikCubuk(Mathf.RoundToInt(x), boy, x), Ease.OutCubic, useUnscaledTime: true);
            });
        }

        /// Bölüm sonu sandık akışı (kullanıcı bulgusu 2026-12-27: sandık açılırken "sonraki bölüm"e basılınca arkada sonraki bölüm
        /// başlıyordu): bu bitişte sandık kazanılacaksa DEVAM, Tekrar ve Ev düğmeleri bitiş açılır açılmaz soluk ve basılamaz olur;
        /// sandık ekranı ve "2 katı" teklifi (reklam dahil) kapanınca yeniden etkinleşir. Bayrak Devam/Tekrar/Ev/geri tuşu yolunu da keser.
        bool sandikAkisi;
        void BitisDugmeleri(bool etkin)
        {
            sandikAkisi = !etkin;
            foreach (var d in new Component[] { devamDugmesi, tekrarDugmesi, evDugmesi })
            {
                if (d == null) continue;
                if (!d.TryGetComponent<CanvasGroup>(out var cg)) cg = d.gameObject.AddComponent<CanvasGroup>();
                cg.alpha = etkin ? 1f : 0.4f; cg.interactable = cg.blocksRaycasts = etkin;
            }
        }

        void SandikCubuk(int ic, int boy, float dolgu = -1f)
        {
            if (sandikSeritYazi != null) sandikSeritYazi.text = $"{ic}/{boy}";
            if (sandikSeritDolgu != null)
            {
                // yuvanın içinde soldan büyür (4 px kenar); boşken görünmez, en az yuvarlak uç kadar
                var r = sandikSeritDolgu.rectTransform; float tam = ((RectTransform)r.parent).sizeDelta.x - 8f;
                float o = Mathf.Clamp01((dolgu < 0f ? ic : dolgu) / boy);
                sandikSeritDolgu.enabled = o > 0.001f;
                r.sizeDelta = new Vector2(Mathf.Max(r.sizeDelta.y, tam * o), r.sizeDelta.y);
            }
        }

        // ================= ipucu dükkânı =================
        void DukkanAc() { dukkanYildiz = false; DukkanAcIc(); }

        /// Yıldız paketleri (Meta Ev): dükkân panosu yıldız kipinde, Evim katmanının da üstünde açılır.
        void YildizDukkanAc() { dukkanYildiz = true; DukkanAcIc(); }

        /// Panonun ipucu/yıldız kipine göre başlık, simgeler, adetler ve bilgi yazısı.
        void DukkanKipi()
        {
            var p = dukkanPano.panel;
            DilYaziAyarla(p.Find("Serit/Yazi"), dukkanYildiz ? new Metin("dukkan.yildizBaslik", "Yıldız") : new Metin("dukkan.baslik", "İpucu"));
            DukkanBilgiYaz();
            var yildizS = EvS != null ? EvS.yildiz : null;
            if (dukkanAmpul != null)
            {
                if (dukkanAmpulSprite == null) dukkanAmpulSprite = dukkanAmpul.sprite;
                dukkanAmpul.sprite = dukkanYildiz && yildizS != null ? yildizS : dukkanAmpulSprite;
                var c = dukkanYildiz ? (AyEv != null ? AyEv.yildizSari : Mekanik.KeceSari) : ArayuzAyarlari.Ornek.hardal; c.a = dukkanAmpul.color.a; dukkanAmpul.color = c;
            }
            for (int i = 0; i < dukkanPaket.Length; i++)
            {
                var s = dukkanPaket[i].transform;
                var simge = s.Find("Simge")?.GetComponent<Image>();
                if (simge != null)
                {
                    if (!dukkanPaketSprite.ContainsKey(i)) dukkanPaketSprite[i] = simge.sprite;
                    simge.sprite = dukkanYildiz && yildizS != null ? yildizS : dukkanPaketSprite[i];
                    simge.color = dukkanYildiz ? (AyEv != null ? AyEv.yildizSari : Mekanik.KeceSari) : Color.white;
                }
                var adet = s.Find("Yazi")?.GetComponent<TMP_Text>();
                if (adet != null) adet.text = (dukkanYildiz ? Magaza.YildizAdedi(YildizUrun[i]) : Magaza.IpucuAdedi(DukkanUrun[i])).ToString();
                DilYaziAyarla(s.Find("Ad"), dukkanYildiz ? new Metin("dukkan.yildiz", "yıldız") : new Metin("dukkan.ipucu", "ipucu"));
            }
        }

        /// Yıldız kipinde pano Evim/mekanik katmanının (400) üstünde, kutu açılışının (600) altında. Pano etkinken kurulur
        /// (etkin olmayan iç tuvalde overrideSorting tutmuyor).
        void DukkanKatman()
        {
            var ekran = dukkanPano.ekran.gameObject;
            if (!dukkanYildiz && ekran.GetComponent<Canvas>() == null) return;
            if (!ekran.TryGetComponent<Canvas>(out var cv)) { cv = ekran.AddComponent<Canvas>(); ekran.AddComponent<GraphicRaycaster>(); }
            cv.overrideSorting = dukkanYildiz; cv.sortingOrder = 500;
        }
        readonly System.Collections.Generic.Dictionary<int, Sprite> dukkanPaketSprite = new();

        static void DilYaziAyarla(Transform t, Metin m)
        {
            if (t == null) return;
            var d = t.GetComponent<DilYazi>(); if (d != null) { d.anahtar = m.anahtar; d.turkce = m.turkce; }
            var y = t.GetComponent<TMP_Text>(); if (y != null) y.text = m.ToString();
        }

        void DukkanAcIc()
        {
            if (dukkanPano?.ekran == null) return;
            DukkanKipi();
            if (bolumEkrani.gameObject.activeSelf && !duraklatildi && Time.timeScale > 0f)
            {
                Time.timeScale = 0f; dukkanZamanDurdu = true;
                if (evKamerasi != null) evKamerasi.kontrol = false;
            }
            dukkanSayi.text = dukkanYildiz ? Dil.F("dukkan.yildizSayi", "Yıldızın: {0}", Ev.Harcanabilir) : Dil.F("dukkan.sayi", "İpucun: {0}", ipucu);
            if (ipucu <= 0 && !dukkanYildiz) IpucuBittiIsaretle();
            bool reklam = Reklam.OdulluHazir;
            if (dukkanYildiz) // Evim'in reklam hakkı (günde 3 × +2★) burada da kullanılır
                dukkanReklamYazi.text = ReklamYildizKalan <= 0 ? Dil.T("ev.reklamYarin", "Yarın yine gel")
                    : reklam ? Dil.F("dukkan.yildizReklam", "Reklam izle: +{0} yıldız", ReklamYildiz) : Dil.T("takvim.reklamYok", "Reklam şu an yok, sonra dene");
            else
            dukkanReklamYazi.text = reklam ? Dil.T("dukkan.reklam", "Reklam izle: +1 ipucu") : Dil.T("takvim.reklamYok", "Reklam şu an yok, sonra dene");
            dukkanAlim = -1;
            Magaza.TeklifleriYenile(); // teklifler alınamadıysa yeniden istenir (fiyatlar "…" olur, gelince yazılır)
            DukkanFiyatYaz();
            PanoAc(dukkanPano);
            DukkanKatman();
            Analiz.DukkanAcildi(dukkanYildiz ? (evEkran != null && evEkran.gameObject.activeInHierarchy ? "ev" : harita != null && harita.gameObject.activeInHierarchy ? "yildiz_harita" : "yildiz_menu")
                : bolumEkrani.gameObject.activeSelf ? "seviye" : "menu");
            DukkanCanli();
        }

        void DukkanKapat()
        {
            PanoKapat(dukkanPano);
            if (dukkanZamanDurdu)
            {
                dukkanZamanDurdu = false;
                if (!duraklatildi) Time.timeScale = 1f;
                if (evKamerasi != null) evKamerasi.kontrol = true;
            }
        }

        void DukkanReklam()
        {
            if (dukkanYildiz)
            {
                if (ReklamYildizKalan <= 0) { Salla(dukkanReklam.transform); DukkanUyari(new Metin("ev.reklamYarin", "Yarın yine gel")); return; }
                // reklam hazır değilse pano kapanıp sessizce bir şey olmaması yerine panoda uyarı (2026-12-21)
                if (!Reklam.OdulluHazir) { Salla(dukkanReklam.transform); DukkanUyari(new Metin("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
                DukkanKapat(); ReklamYildizAl(); return;
            }
            if (!Reklam.OdulluHazir) { Salla(dukkanReklam.transform); Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
            Reklam.OdulluGoster("dukkan", izledi =>
            {
                if (!izledi) { Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
                DukkanKapat();
                IpucuEkle(1);
                if (bolumEkrani.gameObject.activeSelf) IpucuVer();
            });
        }

        /// sira: dükkân panosundaki paket satırı (başlangıç paketinde -1). Alım sürerken satırın fiyatı "…" olur, ikinci dokunuş
        /// yok sayılır; olmazsa (iptal dışında) panoda uyarı çıkar ve satır sallanır (2026-12-21).
        void PaketAl(Magaza.Urun u, int sira = -1)
        {
            if (alimSuruyor) return;
            if (!Magaza.UrunHazir(u))
            {
                Magaza.TeklifleriYenile();
                if (sira >= 0 && dukkanPano.Acik) { DukkanUyari(new Metin("magaza.baglantiYok", "Mağazaya bağlanılamadı. İnternetini kontrol et.")); Salla(dukkanPaket[sira].transform); }
                else Bildir(Dil.T("magaza.baglantiYok", "Mağazaya bağlanılamadı. İnternetini kontrol et."));
                return;
            }
            alimSuruyor = true; dukkanAlim = sira; if (sira >= 0) DukkanFiyatYaz();
            Magaza.UrunAl(u, tamam =>
            {
                alimSuruyor = false; dukkanAlim = -1;
                if (!this) return;
                if (!tamam)
                {
                    if (dukkanPano.Acik)
                    {
                        DukkanFiyatYaz();
                        if (!Magaza.SonIptal && sira >= 0) { DukkanUyari(new Metin("magaza.alimOlmadi", "Satın alma tamamlanamadı. Biraz sonra yeniden dene.")); Salla(dukkanPaket[sira].transform); }
                    }
                    else if (!Magaza.SonIptal) Bildir(Dil.T("magaza.alimOlmadi", "Satın alma tamamlanamadı. Biraz sonra yeniden dene."));
                    return;
                }
                if (Magaza.YildizUrunu(u)) { DukkanKapat(); YildizAlindi(Magaza.YildizAdedi(u), true); return; } // yıldızı Magaza ekledi
                int n = Magaza.IpucuAdedi(u);
                if (u == Magaza.Urun.Baslangic) PanoKapat(teklifPano); else DukkanKapat();
                OdulGoster(KutuAcilisi.Tur.Hediye, Dil.T("magaza.tesekkurKisa", "Teşekkürler!"),
                    u == Magaza.Urun.Baslangic ? Dil.F("teklif.alindi", "Reklamlar kalktı ve +{0} ipucu!", n) : Dil.F("odul.ipucu", "+{0} ipucu", n), n, 1);
                GunlukMenuYenile(); AyarYazilari();
            });
        }

        /// Önceden ödenmiş ama verilememiş ipucu (alım sırasında uygulama kapanmış vb.; açılışta ya da geri yüklemede bulunur).
        /// Yıldız paketi geldi (alımda ya da müşteri bilgisinden): yıldız eklendi, yalnız his ve bildirim.
        void YildizAlindi(int n, bool alim)
        {
            if (!this || n <= 0) return;
            string yazi = Dil.F("magaza.yildizGeldi", "+{0} yıldız!", n);
            if (evEkran != null && evEkran.gameObject.activeInHierarchy) EvBildir(yazi); else Bildir(yazi);
            Ses.Cal(Ses.Tur.Odul); Titresim.Cal(alim ? Titresim.Tur.Orta : Titresim.Tur.Secim);
            YildizUcur(n); // görünen yıldız sayacına (ana ekran, Bölümler ya da Evim) uçan yıldızlar; sayı adım adım artar
        }

        void MagazaYildiz(Magaza.Urun u, int n) => YildizAlindi(n, false);

        void MagazaIpucu(Magaza.Urun u, int n)
        {
            if (!this || n <= 0) return;
            IpucuEkle(n);
            Bildir(Dil.F("odul.ipucu", "+{0} ipucu", n));
            Ses.Cal(Ses.Tur.Odul);
            GunlukMenuYenile();
        }

        // ================= başlangıç paketi =================
        /// Daha erken (2026-12-16, öneriler kararı; eskiden 2. oyun günü): 8 seviye bitince ya da ipucu ilk kez bitince, aynı gün de.
        /// Süre ilk gösterilişte başlar.
        bool TeklifEtkin
        {
            get
            {
                // 13 yaş altında süreli fırsat (72 saatlik başlangıç paketi, rozet ve kendiliğinden açılan pano) yok (A3d yayın uyumluluğu)
                if (YasKapisi.Cocuk || Magaza.Reklamsiz || Magaza.BaslangicAlindi || (acik < TeklifSeviye && Kayit.GetInt(KIpucuBitti, 0) == 0)) return false;
                long bas = UzunOku(KTeklifBasla);
                return bas <= 0 || TeklifSimdi - bas < TeklifSaat * 3600L;
            }
        }

        /// İpucu ilk kez bitti: başlangıç paketi bundan sonra (8. seviyeyi beklemeden) menüde görünür.
        void IpucuBittiIsaretle()
        {
            if (Kayit.GetInt(KIpucuBitti, 0) == 1) return;
            Kayit.SetInt(KIpucuBitti, 1); Kayit.Save();
        }

        /// Teklif ilk kez gösterildi (rozet ya da pano): 72 saat şimdi başlar.
        void TeklifSureBaslat()
        {
            if (UzunOku(KTeklifBasla) > 0) return;
            Kayit.SetString(KTeklifBasla, TeklifSimdi.ToString()); Kayit.Save();
        }

        string TeklifKalan()
        {
            long kalan = TeklifKalanSn();
            return $"{kalan / 3600}:{kalan / 60 % 60:00}:{kalan % 60:00}";
        }

        /// Saniyede bir: menüdeki teklif rozeti ve açık teklif panosunun geri sayımı (yalnız görünürken yazar).
        void TeklifSaati()
        {
            if (teklifRozeti == null) return;
            bool menude = anaEkran != null && anaEkran.gameObject.activeSelf;
            bool etkin = menude && TeklifEtkin;
            if (teklifRozeti.gameObject.activeSelf != etkin)
            {
                teklifRozeti.gameObject.SetActive(etkin);
                if (!etkin) { Tween.StopAll(teklifRozeti); teklifRozeti.localEulerAngles = Vector3.zero; teklifRozeti.localScale = Vector3.one; } // gizliyken sonsuz sallanma dursun
                if (etkin) { TeklifRozetSalla(); teklifRozeti.localScale = Vector3.zero; Tween.Scale(teklifRozeti, Vector3.one, 0.5f, Ease.OutBack, startDelay: 0.6f, useUnscaledTime: true); Tween.Delay(this, 0.6f, _ => Ses.Cal(Ses.Tur.Isilti, 0.45f, 1.2f), useUnscaledTime: true); }
            }
            if (etkin) { TeklifSureBaslat(); teklifRozetSure.text = TeklifKalan(); }
            if (menude && gunlukAni != null && !gunlukAni.Hazir) gunlukAni.Sayac(GunlukDugmeAni.Kalan()); // Günlük düğmesi: yarına kalan süre
            if (teklifPano.Acik) KaroYaz(TeklifKalanSn(), true);
        }

        void TeklifAc()
        {
            if (teklifPano?.ekran == null || !TeklifEtkin) return;
            TeklifSureBaslat();
            string f = Magaza.UrunFiyati(Magaza.Urun.Baslangic);
            // "AL · ₺149,99" (2026-12-15): fiyat mağazanın kendi yerelleştirilmiş yazısı (oyuncunun mağaza ülkesinin para birimi ve
            // biçimi; App Store / Google Play verir). Mağazaya ulaşılamazsa yalnız "AL".
            teklifFiyat.text = string.IsNullOrEmpty(f) ? Dil.T("teklif.al", "AL") : Dil.F("teklif.alFiyat", "AL · {0}", f);
            PanoAc(teklifPano);
            TeklifCanli();
        }

        // ================= puan isteği =================
        /// 3 yıldızlı bitişte çağrılır: koşullar tutuyorsa menüye/haritaya dönünce sorulur.
        void PuanAday()
        {
            if (Kayit.GetInt(KPuan, 0) != 0 || acik < PuanSeviye || Kayit.GetInt(KOyunGun, 0) < 2) return;
            DiyalogSirasi.Iste(DiyalogSirasi.Tur.Puan); // kalıcı istek (eskiden oturumluk bayraktı: ertelenip oyun kapanınca kayboluyordu)
        }

        bool PuanBekliyor => DiyalogSirasi.Istendi(DiyalogSirasi.Tur.Puan);

        void PuanSor()
        {
            if (Kayit.GetInt(KPuan, 0) != 0) { DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.Puan); return; }
            if (!Goster(DiyalogSirasi.Tur.Puan)) return;
            Kayit.SetInt(KPuan, 1); Kayit.Save();
            // A3 (kullanıcı kararı 2026-12-22): "Beğendin mi?" ara sorusu kalktı (mağaza kuralı: puanı süzen ön soru olmaz);
            // doğrudan mağazanın kendi puan penceresi. Kendiliğinden açıldığı için kurulamazsa mağaza sayfasına atılmaz.
            PlayDegerlendirme.Ac(magazaYedek: false);
        }
    }
}
