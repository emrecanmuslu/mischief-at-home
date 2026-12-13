using System;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Uygulama içi satın alma (kullanıcı kararı 2026-12-13): RevenueCat (Adena Baby ile aynı panel). Tek ürün
    /// "Reklamları kaldır" (ömür boyu). RevenueCat'te yetki (entitlement) "reklamsiz"; ürün mağazalarda
    /// <see cref="ReklamsizUrun"/> kimliğiyle. Geçiş reklamlarını kapatır; ödüllü reklam isteğe bağlı kalır.
    /// Durum cihazda da saklanır (çevrimdışı açılışta reklam dönmesin). Ayarlar'da "Satın alımları geri yükle" (Apple şartı).
    /// Anahtarlar RevenueCat'in herkese açık SDK anahtarlarıdır (gizli değildir); boşsa mağaza kapalı kalır.
    /// </summary>
    public static class Magaza
    {
        const string AnahtarApple = "appl_ofyqkytMGiZzYYjiVNspoGeYRks";
        const string AnahtarGoogle = "goog_vJjmYSQZCkNMHHwirerVZvoxHES";
        public const string ReklamsizUrun = "com.mekansuzgames.mischiefathome.reklamsiz";
        const string Yetki = "reklamsiz";
        const string Kayit = "magaza.reklamsiz";

        static Purchases rc;
        static Purchases.Package paket;

        public static bool Reklamsiz => PlayerPrefs.GetInt(Kayit, 0) == 1;
        /// Fiyat (mağazanın yerel yazımıyla, ör. "₺49,99"); hazır değilse boş.
        public static string Fiyat { get; private set; } = "";
        public static bool Hazir => rc != null && paket != null;
        /// Reklamsız durumu ya da fiyat değişti (Ayarlar yazıları yenilensin).
        public static event Action Degisti;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { rc = null; paket = null; Fiyat = ""; Degisti = null; }

        static string Anahtar =>
#if UNITY_IOS
            AnahtarApple;
#else
            AnahtarGoogle;
#endif

        public static void Baslat()
        {
            if (rc != null || Application.isEditor || string.IsNullOrEmpty(Anahtar)) return; // editörde mağaza yok
            var go = new GameObject("RevenueCat"); // RevenueCat yanıtları bu nesnenin adına gelir: ad sabit, sahne değişse de kalır
            UnityEngine.Object.DontDestroyOnLoad(go);
            rc = go.AddComponent<Purchases>();
            rc.useRuntimeSetup = true;
            // Purchases kendi Start'ında mağaza köprüsünü kurar; yapılandırma ondan sonra
            Tween.Delay(0.1f, () =>
            {
                rc.Configure(Purchases.PurchasesConfiguration.Builder.Init(Anahtar).Build());
                rc.GetCustomerInfo((bilgi, hata) => { if (hata == null) Isle(bilgi); });
                rc.GetOfferings((teklifler, hata) =>
                {
                    if (hata != null) { Debug.LogWarning("[Mağaza] teklifler alınamadı: " + hata.Message); return; }
                    var t = teklifler?.Current;
                    paket = t?.Lifetime ?? (t != null && t.AvailablePackages.Count > 0 ? t.AvailablePackages[0] : null);
                    Fiyat = paket?.StoreProduct.PriceString ?? "";
                    Degisti?.Invoke();
                });
            }, useUnscaledTime: true);
        }

        static void Isle(Purchases.CustomerInfo bilgi)
        {
            if (bilgi == null || Reklamsiz || !bilgi.Entitlements.Active.ContainsKey(Yetki)) return;
            PlayerPrefs.SetInt(Kayit, 1); PlayerPrefs.Save();
            Reklam.ReklamsizOldu();
            Degisti?.Invoke();
        }

        /// "Reklamları kaldır" satın alımı (mağazanın kendi onay penceresi açılır); sonuç: alındı mı.
        public static void ReklamsiziAl(Action<bool> sonuc)
        {
            if (Reklamsiz) { sonuc?.Invoke(true); return; }
            if (!Hazir) { sonuc?.Invoke(false); return; }
            rc.PurchasePackage(paket, s =>
            {
                if (s.Error != null && !s.UserCancelled) Debug.LogWarning("[Mağaza] alım olmadı: " + s.Error.Message);
                Isle(s.CustomerInfo);
                sonuc?.Invoke(Reklamsiz);
            });
        }

        /// Önceki alımları geri yükler; sonuç: mağazaya ulaşıldı mı.
        public static void GeriYukle(Action<bool> sonuc)
        {
            if (rc == null) { sonuc?.Invoke(false); return; }
            rc.RestorePurchases((bilgi, hata) => { Isle(bilgi); sonuc?.Invoke(hata == null); });
        }
    }
}
