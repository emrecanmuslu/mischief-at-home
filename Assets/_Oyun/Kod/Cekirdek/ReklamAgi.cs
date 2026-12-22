using System;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Reklam ağı katmanı (2026-12-16, büyük işler 3): Reklam.cs yalnız kural/sıklık/analitik/izin işini yapar; reklamı yükleyip
    /// gösteren ağ bu arayüzün arkasındadır. Bugün AdMob; mediation (AppLovin MAX / LevelPlay, soft launch sonrası) yeni bir
    /// sınıfla takılır, Reklam.Ag satırı değişir. Bütün geri çağrılar ana iş parçacığında gelir.
    /// </summary>
    public interface IReklamAgi
    {
        void Baslat(bool cocuk, Action hazir);
        /// O2 (bağımsız inceleme 2026-12-22): oturum içinde yaş durumu değişti (mağaza yaş sinyali): istek yapılandırması yeni yaşla
        /// yeniden yazılır, eski yapılandırmayla yüklenmiş reklamlar atılır (yolda olan yükleme sonucu da "olmadı" sayılır).
        void Yapilandir(bool cocuk);
        bool OdulluHazir { get; }
        void OdulluYukle(Action<bool> sonuc);
        /// Gösterir; kapanınca 'kazandi' (ödül hak edildi mi: reklam sonuna dek izlendi).
        void OdulluGoster(Action<bool> kapandi);
        bool GecisHazir { get; }
        /// Yükler; bitince 'sonuc' (yüklendi mi). Yeniden denemeyi çağıran yapar.
        void GecisYukle(Action<bool> sonuc);
        void GecisGoster(Action kapandi);
        void GecisBirak();
    }

    /// Google AdMob (Google Mobile Ads SDK).
    public class AdMobAgi : IReklamAgi
    {
        // AdMob birimleri (hesap: Mekansuz, 2026-12-13). Editörde, Development Build'de ve TEST derlemesinde (YARAMAZ_TEST_ARACLARI:
        // TestFlight / Play kapalı test, D-3 kullanıcı kararı 2026-12-22) Google'ın resmî TEST birimleri kullanılır (kendi reklamına
        // tıklamak "geçersiz trafik" sayılır, hesabı kısıtlatır); yalnız mağaza (yayın, sembolsüz) derlemesinde gerçek birimler.
        // Oyunda yalnız ödüllü + geçiş reklamı var (açılış/banner yok). Test birimleri Google'ın belgesindeki örnek birimlerdir
        // (developers.google.com/admob/{android,ios}/test-ads); uygulama kimliği (GADApplicationIdentifier) gerçek kalır.
#if UNITY_IOS
        const string OdulluGercek = "ca-app-pub-2269501677957979/6238889991", GecisGercek = "ca-app-pub-2269501677957979/4652290240";
        const string OdulluTest = "ca-app-pub-3940256099942544/1712485313", GecisTest = "ca-app-pub-3940256099942544/4411468910";
#else
        const string OdulluGercek = "ca-app-pub-2269501677957979/6294730314", GecisGercek = "ca-app-pub-2269501677957979/7278453585";
        const string OdulluTest = "ca-app-pub-3940256099942544/5224354917", GecisTest = "ca-app-pub-3940256099942544/1033173712";
#endif
#if YARAMAZ_TEST_ARACLARI
        const bool TestDerlemesi = true;
#else
        const bool TestDerlemesi = false;
#endif
        static bool Deneme => TestDerlemesi || Debug.isDebugBuild;
        static string OdulluBirim => Deneme ? OdulluTest : OdulluGercek;
        static string GecisBirim => Deneme ? GecisTest : GecisGercek;

        RewardedAd odullu; InterstitialAd gecis;
        int nesil; // yapılandırma değişince artar: eski yapılandırmayla başlamış yüklemenin sonucu kullanılmaz

        public void Baslat(bool cocuk, Action hazir)
        {
            IstekAyari(cocuk);
            MobileAds.Initialize(_ => Ana(hazir));
        }

        /// karma kitle (2026-12-16): yaş sınırı altı (YasKapisi.Cocuk: 13 altı; AEA/BK/İsviçre'de 16 altı) → çocuk işareti
        /// (kişiselleştirilmemiş, en çok G); üstü → kişiselleştirilmiş, en çok T. A3d (2026-12-22): sınır altında kişiselleştirme
        /// ayrıca yayıncı ayarıyla da kapalı (çocuk işaretine ek güvence).
        static void IstekAyari(bool cocuk) => MobileAds.SetRequestConfiguration(new RequestConfiguration
        {
            AgeRestrictedTreatment = cocuk ? AgeRestrictedTreatment.Child : AgeRestrictedTreatment.Unspecified,
            MaxAdContentRating = cocuk ? MaxAdContentRating.G : MaxAdContentRating.T,
            PublisherPrivacyPersonalizationState = cocuk ? PublisherPrivacyPersonalizationState.Disabled : PublisherPrivacyPersonalizationState.Default,
        });

        public void Yapilandir(bool cocuk)
        {
            nesil++;
            IstekAyari(cocuk);
            odullu?.Destroy(); odullu = null;
            GecisBirak();
        }

        public bool OdulluHazir => odullu != null && odullu.CanShowAd();

        public void OdulluYukle(Action<bool> sonuc)
        {
            odullu?.Destroy(); odullu = null;
            int n = nesil;
            RewardedAd.Load(OdulluBirim, new AdRequest(), (ad, hata) => Ana(() =>
            {
                if (n != nesil) { ad?.Destroy(); sonuc(false); return; } // yaş yapılandırması bu arada değişti
                if (hata != null || ad == null) { Debug.LogWarning("[Reklam] ödüllü yüklenemedi: " + hata?.GetMessage()); sonuc(false); return; }
                odullu = ad; sonuc(true);
            }));
        }

        public void OdulluGoster(Action<bool> kapandi)
        {
            var ad = odullu; odullu = null;
            if (ad == null) { kapandi(false); return; }
            bool kazandi = false;
            ad.OnAdFullScreenContentClosed += () => Ana(() => { ad.Destroy(); kapandi(kazandi); });
            ad.OnAdFullScreenContentFailed += _ => Ana(() => { ad.Destroy(); kapandi(false); });
            ad.Show(_ => kazandi = true); // ödül yalnız Google "ödül kazanıldı" deyince (reklam sonuna dek izlenince)
        }

        public bool GecisHazir => gecis != null && gecis.CanShowAd();

        public void GecisYukle(Action<bool> sonuc)
        {
            GecisBirak();
            int n = nesil;
            InterstitialAd.Load(GecisBirim, new AdRequest(), (ad, hata) => Ana(() =>
            {
                if (n != nesil) { ad?.Destroy(); sonuc?.Invoke(false); return; } // yaş yapılandırması bu arada değişti
                if (hata != null || ad == null) { Debug.LogWarning("[Reklam] geçiş yüklenemedi: " + hata?.GetMessage()); sonuc?.Invoke(false); return; }
                GecisBirak(); gecis = ad; sonuc?.Invoke(true);
            }));
        }

        public void GecisGoster(Action kapandi)
        {
            var ad = gecis; gecis = null;
            if (ad == null) { kapandi(); return; }
            ad.OnAdFullScreenContentClosed += () => Ana(() => { ad.Destroy(); kapandi(); });
            ad.OnAdFullScreenContentFailed += _ => Ana(() => { ad.Destroy(); kapandi(); });
            ad.Show();
        }

        public void GecisBirak() { gecis?.Destroy(); gecis = null; }

        /// Reklam olayları Android'de başka iş parçacığından gelebilir: Unity nesnelerine dokunmadan önce ana döngüye alınır.
        static void Ana(Action a) => MobileAdsEventExecutor.ExecuteInUpdate(a);
    }
}
