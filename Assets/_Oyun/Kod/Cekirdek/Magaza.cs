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
    /// 2026-12-14 (kullanıcı kararı): ipucu paketleri (5/15/40, tüketilir) ve başlangıç paketi (Reklamsız + 10 ipucu, tek sefer;
    /// RevenueCat'te "reklamsiz" yetkisine de bağlanır). Ürünler mevcut teklifte (offering) paket olarak durur; paket kimliği ya da
    /// mağaza ürün kimliği <see cref="Urun"/> adıyla eşleşir (ör. "ipucu5" ↔ com.mekansuzgames.mischiefathome.ipucu5).
    /// </summary>
    public static class Magaza
    {
        const string AnahtarApple = "appl_ofyqkytMGiZzYYjiVNspoGeYRks";
        const string AnahtarGoogle = "goog_vJjmYSQZCkNMHHwirerVZvoxHES";
        public const string ReklamsizUrun = "com.mekansuzgames.mischiefathome.reklamsiz";
        const string Yetki = "reklamsiz";
        const string Kayit = "magaza.reklamsiz";

        public enum Urun { Ipucu5, Ipucu15, Ipucu40, Baslangic }
        public static int IpucuAdedi(Urun u) => u switch { Urun.Ipucu5 => 5, Urun.Ipucu15 => 15, Urun.Ipucu40 => 40, _ => 10 };
        static string UrunAdi(Urun u) => u switch { Urun.Ipucu5 => "ipucu5", Urun.Ipucu15 => "ipucu15", Urun.Ipucu40 => "ipucu40", _ => "baslangic" };
        const string KayitBaslangic = "magaza.baslangic";
        /// Başlangıç paketi alındı (bir daha gösterilmez).
        public static bool BaslangicAlindi => PlayerPrefs.GetInt(KayitBaslangic, 0) == 1;

        static Purchases rc;
        static Purchases.Package paket;
        static readonly System.Collections.Generic.Dictionary<Urun, Purchases.Package> urunler = new();

        public static bool Reklamsiz => PlayerPrefs.GetInt(Kayit, 0) == 1;
        /// Fiyat (mağazanın yerel yazımıyla, ör. "₺49,99"); hazır değilse boş.
        public static string Fiyat { get; private set; } = "";
        public static bool Hazir => rc != null && paket != null;
        /// Reklamsız durumu ya da fiyat değişti (Ayarlar yazıları yenilensin).
        public static event Action Degisti;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { rc = null; paket = null; Fiyat = ""; Degisti = null; urunler.Clear(); }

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
                    paket = t?.Lifetime;
                    urunler.Clear();
                    if (t != null)
                        foreach (var p in t.AvailablePackages)
                            foreach (Urun u in Enum.GetValues(typeof(Urun)))
                            {
                                string ad = UrunAdi(u);
                                if (p.Identifier == ad || (p.StoreProduct?.Identifier ?? "").EndsWith("." + ad)) urunler[u] = p;
                            }
                    if (paket == null && t != null)
                        foreach (var p in t.AvailablePackages)
                            if ((p.StoreProduct?.Identifier ?? "") == ReklamsizUrun) paket = p;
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

        /// Ürünün yerel fiyatı (ör. "₺29,99"); mağaza hazır değilse boş.
        public static string UrunFiyati(Urun u) => urunler.TryGetValue(u, out var p) ? p.StoreProduct?.PriceString ?? "" : "";
        public static bool UrunHazir(Urun u) => rc != null && urunler.ContainsKey(u);

        /// İpucu paketi ya da başlangıç paketi satın alımı; sonuç: alındı mı (ipucuyu çağıran ekler).
        public static void UrunAl(Urun u, Action<bool> sonuc)
        {
            if (!UrunHazir(u)) { sonuc?.Invoke(false); return; }
            rc.PurchasePackage(urunler[u], s =>
            {
                bool tamam = s.Error == null && !s.UserCancelled;
                if (s.Error != null && !s.UserCancelled) Debug.LogWarning("[Mağaza] alım olmadı: " + s.Error.Message);
                if (tamam && u == Urun.Baslangic)
                {
                    PlayerPrefs.SetInt(KayitBaslangic, 1);
                    PlayerPrefs.SetInt(Kayit, 1); PlayerPrefs.Save(); // paket reklamsızlığı da içerir
                    Reklam.ReklamsizOldu();
                }
                Isle(s.CustomerInfo);
                Degisti?.Invoke();
                sonuc?.Invoke(tamam);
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
