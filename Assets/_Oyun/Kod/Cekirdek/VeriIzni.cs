using System;
using System.Collections.Generic;
using GoogleMobileAds.Ump.Api;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Veri izni (A3d yayın uyumluluğu, 2026-12-22; rapor yayin_uyumluluk.md R5, Koşul 6): Google'ın izin bilgisi (UMP) tek yerden
    /// güncellenir, Firebase Analytics'in izin kipi (consent mode) buna göre ayarlanır.
    /// • Derlemede varsayılanlar KAPALI (DerlemeAraci: Android manifest + iOS Info.plist): ölçüm, reklam depolama, reklam verisi,
    ///   kişiselleştirme reddedilmiş başlar; Firebase toplama da kapalı başlar ve yaş kapısından sonra açılır (Analiz.Baslat).
    /// • Yaş sınırı altı (YasKapisi.Cocuk: 13 altı; AEA/BK/İsviçre'de 16 altı, kullanıcı kararı 2026-12-22): reklam
    ///   depolama/verisi/kişiselleştirme HİÇ açılmaz (reklam kimliği toplanmaz); yalnız ölçüm (iç işleyiş).
    /// • Sınır ve üstü, izin gerekmeyen bölge (UMP "NotRequired"): hepsi açık.
    /// • Sınır ve üstü, Avrupa vb. (izin gerekli / alındı / bilinmiyor): IAB TCF dizgesinden (UMP'nin yazdığı IABTCF_PurposeConsents):
    ///   ölçüm ve reklam depolama ← amaç 1, reklam verisi ← amaç 1 + 7, kişiselleştirme ← amaç 3 + 4. Dizge yoksa hepsi kapalı.
    /// UMP bilgisi oturumda bir kez güncellenir (Reklam.Baslat da buradan geçer); aynı anda gelen istekler sıraya girer.
    /// </summary>
    public static class VeriIzni
    {
        static bool guncellendi, guncelleniyor, oncekiOkundu, onceki, yeniden;
        static readonly List<Action> bekleyen = new List<Action>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { guncellendi = guncelleniyor = oncekiOkundu = onceki = yeniden = false; bekleyen.Clear(); }

        /// Bu oturumda izin bilgisi güncellendi mi?
        public static bool Guncellendi => guncellendi;

        /// Önceki bir açılıştan kalan izinle reklam istenebiliyor muydu (bu oturumdaki ilk güncellemeden ÖNCE okunur)?
        /// Reklam.Baslat "beklemeden başla" kararını buna bakarak verir: ilk oturumda erken güncelleme (yaş kapısından sonra)
        /// izin formundan / izleme penceresinden önce reklam SDK'sını başlatmasın (Koşul 5).
        public static bool OncekiAcilistanIzin { get { OncekiOku(); return onceki; } }
        static void OncekiOku() { if (oncekiOkundu) return; oncekiOkundu = true; onceki = ConsentInformation.CanRequestAds(); }

        /// UMP izin bilgisini ARAYÜZSÜZ günceller (oturumda bir kez); bitince Firebase izinleri uygulanır ve 'bitti' çağrılır
        /// (hata olsa da). Form göstermez: formu Reklam.Baslat açar.
        public static void Guncelle(Action bitti)
        {
            if (guncellendi) { bitti?.Invoke(); return; }
            if (bitti != null) bekleyen.Add(bitti);
            if (guncelleniyor) return;
            OncekiOku();
            guncelleniyor = true;
            var istek = new ConsentRequestParameters { TagForUnderAgeOfConsent = YasKapisi.Cocuk };
            ConsentInformation.Update(istek, hata =>
            {
                guncelleniyor = false;
                if (hata != null) Debug.LogWarning("[VeriIzni] izin bilgisi: " + hata.Message);
                else guncellendi = true;
                Uygula();
                var l = bekleyen.ToArray(); bekleyen.Clear();
                foreach (var a in l) a?.Invoke();
                if (yeniden) { yeniden = false; guncellendi = false; Guncelle(null); } // yaş bu güncelleme sürerken değişti
            });
        }

        /// O2 (bağımsız inceleme 2026-12-22): yaş durumu oturum içinde değişti (mağaza yaş sinyali). Firebase izinleri yeni yaşla
        /// HEMEN yeniden yazılır; UMP izin bilgisi bu oturumda güncellendiyse yeni yaş etiketiyle (TagForUnderAgeOfConsent) bir kez
        /// daha güncellenir (sürüyorsa bitince). Hiç güncellenmediyse ilk güncelleme zaten güncel yaşı okur.
        public static void YasDegisti()
        {
            Uygula();
            if (guncelleniyor) { yeniden = true; return; }
            if (guncellendi) { guncellendi = false; Guncelle(null); }
        }

        /// Şimdiki duruma göre Firebase izinlerini yazar (Firebase hazır değilse Analiz hazır olunca yeniden çağırır).
        public static void Uygula()
        {
            var (olcum, depo, veri, kisisel) = Hesapla();
            Analiz.IzinAyarla(olcum, depo, veri, kisisel);
        }

        /// (ölçüm, reklam depolama, reklam verisi, kişiselleştirme).
        public static (bool olcum, bool depo, bool veri, bool kisisel) Hesapla()
        {
            if (!YasKapisi.Soruldu) return (false, false, false, false); // yaş bilinmiyor: hiçbir şey
            bool cocuk = YasKapisi.Cocuk;
            if (guncellendi && ConsentInformation.ConsentStatus == ConsentStatus.NotRequired)
                return (true, !cocuk, !cocuk, !cocuk);
            string a = TcfAmaclar();
            bool A(int n) => a.Length >= n && a[n - 1] == '1';
            bool p1 = A(1);
            if (cocuk) return (p1, false, false, false);
            return (p1, p1, p1 && A(7), A(3) && A(4));
        }

        /// UMP'nin cihaza yazdığı TCF amaç onayları ("10110..."; i. karakter i. amaç). Yoksa boş.
        static string TcfAmaclar()
        {
            const string Anahtar = "IABTCF_PurposeConsents";
            try
            {
#if UNITY_ANDROID && !UNITY_EDITOR
                // UMP Android'de uygulamanın varsayılan SharedPreferences'ına yazar (Unity PlayerPrefs ayrı dosyadır)
                using var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var etkinlik = up.GetStatic<AndroidJavaObject>("currentActivity");
                using var pm = new AndroidJavaClass("android.preference.PreferenceManager");
                using var sp = pm.CallStatic<AndroidJavaObject>("getDefaultSharedPreferences", etkinlik);
                return sp.Call<string>("getString", Anahtar, "") ?? "";
#elif UNITY_IOS && !UNITY_EDITOR
                // iOS'ta UMP NSUserDefaults'a yazar; Unity PlayerPrefs da aynı depoyu (standardUserDefaults) okur
                return PlayerPrefs.GetString(Anahtar, "");
#else
                return PlayerPrefs.GetString(Anahtar, "");
#endif
            }
            catch (Exception e) { Debug.LogWarning("[VeriIzni] TCF okunamadı: " + e.Message); return ""; }
        }
    }
}
