using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using GoogleMobileAds.Ump.Api;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Reklam (kullanıcı kararı 2026-12-13): Google AdMob; ödüllü reklam (ipucu bitince "izle, +1 ipucu") ve seyrek geçiş reklamı.
    /// Geçiş reklamı (ilk oturum, 2026-12-15): 9. seviye bitmeden yok; en az 3 seviye ve 2 dakika arayla (kurulum gününde en az
    /// 6 seviye ve 3 dakika), yalnız bitiş ekranından sonraki geçişte; çözüm anını hiç bölmez. Hedef kitle 13 yaş ve üstü (çocuk etiketi konmaz). Avrupa vb. için Google'ın izin formu (UMP) önce sorulur.
    /// "Reklamları kaldır" satın alındıysa (Magaza) geçiş reklamı gösterilmez; ödüllü reklam isteğe bağlı kalır.
    /// Gerçek AdMob birimleri yalnız yayın (Development Build kapalı) derlemesinde; öbür durumda Google'ın test birimleri.
    /// Update yok; olaylar Unity ana iş parçacığına alınır.
    /// </summary>
    public static class Reklam
    {
        // AdMob birimleri (hesap: Mekansuz, 2026-12-13). Geliştirme derlemesinde ve editörde Google'ın TEST birimleri
        // kullanılır (kendi reklamına tıklamak hesabı kapattırabilir); yalnız yayın derlemesinde gerçek birimler.
#if UNITY_IOS
        const string OdulluGercek = "ca-app-pub-2269501677957979/6238889991", GecisGercek = "ca-app-pub-2269501677957979/4652290240";
        const string OdulluTest = "ca-app-pub-3940256099942544/1712485313", GecisTest = "ca-app-pub-3940256099942544/4411468910";
#else
        const string OdulluGercek = "ca-app-pub-2269501677957979/6294730314", GecisGercek = "ca-app-pub-2269501677957979/7278453585";
        const string OdulluTest = "ca-app-pub-3940256099942544/5224354917", GecisTest = "ca-app-pub-3940256099942544/1033173712";
#endif
        static bool Deneme => Debug.isDebugBuild;
        static string OdulluBirim => Deneme ? OdulluTest : OdulluGercek;
        static string GecisBirim => Deneme ? GecisTest : GecisGercek;
        const int GecisIlkSeviye = 9, GecisSeviyeAraligi = 3, GecisSeviyeAraligiIlkGun = 6;
        const float GecisSureAraligi = 120f, GecisSureAraligiIlkGun = 180f;
        const string KKurulum = "kurulum.gun";

        static int Bugun => (int)(DateTime.Now.Date.Ticks / TimeSpan.TicksPerDay);
        /// Kurulum günü (yerel gün numarası). Kayıt yoksa: önceki sürümden gelen oyuncu (oynanmış gün kaydı var) eski sayılır, yeni oyuncu bugün.
        public static int KurulumGunu
        {
            get
            {
                if (PlayerPrefs.HasKey(KKurulum)) return PlayerPrefs.GetInt(KKurulum);
                int g = PlayerPrefs.HasKey("oyun.sonGun") ? 0 : Bugun;
                PlayerPrefs.SetInt(KKurulum, g); PlayerPrefs.Save();
                return g;
            }
        }
        public static bool KurulumGunuMu => Bugun <= KurulumGunu;

        /// Geçiş kuralı (saf; denetim/simülasyon için ayrı): tamamlanan seviye sayısı, son reklamdan beri biten seviye ve geçen süre.
        public static bool KuralUyar(int tamamlanan, int sayac, float gecen, bool ilkGun) =>
            tamamlanan >= GecisIlkSeviye && sayac >= (ilkGun ? GecisSeviyeAraligiIlkGun : GecisSeviyeAraligi)
            && gecen >= (ilkGun ? GecisSureAraligiIlkGun : GecisSureAraligi);

        static bool basladi, hazir;
        static RewardedAd odullu;
        static InterstitialAd gecis;
        static int seviyeSayaci;
        static float sonGecis = -999f;

        /// Tam ekran reklam açık: uygulama arka plana düşmüş sayılmaz (duraklatma panosu açılmasın).
        public static bool Gosteriyor { get; private set; }
        public static bool OdulluHazir => odullu != null && odullu.CanShowAd();
        /// Ödüllü reklam yüklendi (ana iş parçacığında): açık pano (takvim) "2 katı al" düğmesini yeniden çizer (2026-12-14).
        public static event Action OdulluYuklendi;
        // ödüllü yükleme başarısızsa artan arayla yeniden denenir (10, 30, 60, 120 sn...); başarıda sıfırlanır
        static readonly float[] Yeniden = { 10f, 30f, 60f, 120f };
        static int yenidenSira; static bool odulluYukleniyor; static Tween yenidenTw;
        /// Gizlilik seçenekleri düğmesi gerekli mi (Avrupa'da izin formu yeniden açılabilmeli)?
        public static bool GizlilikSecenegiVar =>
            basladi && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { basladi = hazir = false; odullu = null; gecis = null; seviyeSayaci = 0; sonGecis = -999f; Gosteriyor = false; OdulluYuklendi = null; yenidenSira = 0; odulluYukleniyor = false; yenidenTw = default; }

        /// Açılışta bir kez: izin bilgisi güncellenir, gerekirse form gösterilir, sonra reklamlar yüklenir.
        public static void Baslat()
        {
            if (basladi) return;
            basladi = true;
            var istek = new ConsentRequestParameters { TagForUnderAgeOfConsent = YasKapisi.Cocuk }; // yaş kapısı (2026-12-16)
            ConsentInformation.Update(istek, hata =>
            {
                if (hata != null) Debug.LogWarning("[Reklam] izin bilgisi: " + hata.Message);
                ConsentForm.LoadAndShowConsentFormIfRequired(formHata =>
                {
                    if (formHata != null) Debug.LogWarning("[Reklam] izin formu: " + formHata.Message);
                    if (ConsentInformation.CanRequestAds()) Kur();
                });
            });
            // önceki açılıştan izin varsa beklemeden başla
            if (ConsentInformation.CanRequestAds()) Kur();
        }

        static void Kur()
        {
            if (hazir) return;
            hazir = true;
            // karma kitle (2026-12-16, öneriler kararı): yaş kapısında 13 yaş altı → çocuk işareti (kişiselleştirilmemiş, çocuğa uygun
            // reklam, en çok G reyting); 13+ → kişiselleştirilmiş, tüm teklifçiler (yüksek eCPM), en çok T (MA kapalı: bebek temalı
            // oyunda yetişkin reklam incelemede sorun çıkarır).
            bool cocuk = YasKapisi.Cocuk;
            MobileAds.SetRequestConfiguration(new RequestConfiguration
            {
                AgeRestrictedTreatment = cocuk ? AgeRestrictedTreatment.Child : AgeRestrictedTreatment.Unspecified,
                MaxAdContentRating = cocuk ? MaxAdContentRating.G : MaxAdContentRating.T,
            });
            MobileAds.Initialize(_ => Ana(() => { OdulluYukle(); GecisYukle(); }));
        }

        /// Gizlilik seçenekleri formu (Ayarlar'daki düğme).
        public static void GizlilikFormu() => ConsentForm.ShowPrivacyOptionsForm(h => { if (h != null) Debug.LogWarning("[Reklam] gizlilik formu: " + h.Message); });

        // ---------------- ödüllü ----------------
        static void OdulluYukle()
        {
            if (!hazir || odulluYukleniyor) return;
            yenidenTw.Stop();
            odullu?.Destroy(); odullu = null;
            odulluYukleniyor = true;
            RewardedAd.Load(OdulluBirim, new AdRequest(), (ad, hata) => Ana(() =>
            {
                odulluYukleniyor = false;
                if (hata != null || ad == null)
                {
                    // ağ yok / doluluk yok: artan arayla yeniden dene (gerçek zamanla; oyun duraklasa da sayar)
                    float bekle = Yeniden[Mathf.Min(yenidenSira, Yeniden.Length - 1)]; yenidenSira++;
                    Debug.LogWarning($"[Reklam] ödüllü yüklenemedi ({bekle} sn sonra yeniden): " + hata?.GetMessage());
                    yenidenTw.Stop();
                    yenidenTw = Tween.Delay(bekle, OdulluYukle, useUnscaledTime: true);
                    return;
                }
                yenidenSira = 0;
                odullu = ad;
                OdulluYuklendi?.Invoke();
            }));
        }

        /// Ödüllü reklamı gösterir; bitince 'odul' (izledi mi) çağrılır. Hazır değilse hemen false.
        public static void OdulluGoster(string yer, Action<bool> bitti)
        {
            Analiz.OdulluIstendi(yer, OdulluHazir);
            var once = bitti; bitti = izledi => { Analiz.OdulluBitti(yer, izledi); once?.Invoke(izledi); };
            if (!OdulluHazir) { bitti?.Invoke(false); OdulluYukle(); return; }
            var ad = odullu; odullu = null;
            bool kazandi = false;
            Gosteriyor = true; SesKis(true);
            ad.OnAdFullScreenContentClosed += () => Ana(() => { Kapandi(); ad.Destroy(); OdulluYukle(); bitti?.Invoke(kazandi); });
            ad.OnAdFullScreenContentFailed += _ => Ana(() => { Kapandi(); ad.Destroy(); OdulluYukle(); bitti?.Invoke(false); });
            ad.Show(_ => kazandi = true);
        }

        // ---------------- geçiş ----------------
        static void GecisYukle()
        {
            if (!hazir || Magaza.Reklamsiz) return;
            gecis?.Destroy(); gecis = null;
            InterstitialAd.Load(GecisBirim, new AdRequest(), (ad, hata) => Ana(() =>
            {
                if (hata != null || ad == null) { Debug.LogWarning("[Reklam] geçiş yüklenemedi: " + hata?.GetMessage()); return; }
                gecis = ad;
            }));
        }

        /// Bir seviye bitti (bitiş ekranı): sayaç ilerler.
        public static void SeviyeBitti() => seviyeSayaci++;

        /// Bitiş ekranından sonraki geçişte çağrılır: kural uyarsa geçiş reklamı gösterilir, kapanınca 'sonra' çalışır;
        /// uymazsa 'sonra' hemen çalışır. tamamlanan: oyuncunun bitirdiği seviye sayısı (ilerleme; eski seviyeyi yeniden oynamak saymaz).
        public static void GecisDene(int tamamlanan, Action sonra)
        {
            bool uygun = !Magaza.Reklamsiz && KuralUyar(tamamlanan, seviyeSayaci, Time.realtimeSinceStartup - sonGecis, KurulumGunuMu)
                         && gecis != null && gecis.CanShowAd();
            if (!uygun) { sonra?.Invoke(); return; }
            var ad = gecis; gecis = null;
            seviyeSayaci = 0; sonGecis = Time.realtimeSinceStartup;
            Analiz.GecisGosterildi(tamamlanan);
            Gosteriyor = true; SesKis(true);
            ad.OnAdFullScreenContentClosed += () => Ana(() => { Kapandi(); ad.Destroy(); GecisYukle(); sonra?.Invoke(); });
            ad.OnAdFullScreenContentFailed += _ => Ana(() => { Kapandi(); ad.Destroy(); GecisYukle(); sonra?.Invoke(); });
            ad.Show();
        }

        /// Reklamsız satın alındı: hazır bekleyen geçiş reklamı bırakılır.
        public static void ReklamsizOldu() { gecis?.Destroy(); gecis = null; }

        /// Reklamsız yetkisi mağazada artık yok (iade vb.): geçiş reklamı yeniden yüklenir.
        public static void ReklamsizBitti() => GecisYukle();

        /// Reklam olayları Android'de başka iş parçacığından gelebilir: Unity nesnelerine dokunmadan önce ana döngüye alınır.
        static void Ana(Action a) => MobileAdsEventExecutor.ExecuteInUpdate(a);

        static void Kapandi() { Gosteriyor = false; SesKis(false); }
        static void SesKis(bool reklam) => AudioListener.pause = reklam;
    }
}
