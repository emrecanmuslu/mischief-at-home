using System.Collections.Generic;
using UnityEngine;
#if !UNITY_EDITOR
using Firebase;
using Firebase.Analytics;
using Firebase.Crashlytics;
using Firebase.Extensions;
#endif

namespace Yaramaz
{
    /// <summary>
    /// Çökme raporu (Firebase Crashlytics) ve kullanım ölçümü (Firebase Analytics) — kullanıcı onayı 2026-12-14.
    /// Yalnız cihazda çalışır; editörde hiçbir şey göndermez (yalnız konsola yazar).
    /// Olaylar Firebase'in önerilen adlarıyla: level_start, level_end (success), ayrıca kaza ve ipucu.
    /// Kişisel veri gönderilmez; oyuncu adı, Game Center kimliği vb. yok.
    /// A3d yayın uyumluluğu (2026-12-22, rapor R5): Firebase YAŞ KAPISINDAN SONRA başlar (YasKapisi → Baslat). Derlemede toplama
    /// kapalı başlar (Android manifest / iOS Info.plist, DerlemeAraci): kapıdan önce hiçbir olay, çökme raporu ya da kimlik gitmez.
    /// Kapıdan sonra önce izin kipi yazılır (VeriIzni: 13 altında reklam depolama/verisi/kişiselleştirme hep kapalı, yani reklam
    /// kimliği toplanmaz), sonra toplama açılır. Kapıdan önce gelen olaylar kuyrukta bekler (en çok 50).
    /// </summary>
    public static class Analiz
    {
        static bool hazir, basladi;
#pragma warning disable CS0414 // yalnız cihaz derlemesinde okunur (#if !UNITY_EDITOR); editörde "kullanılmıyor" uyarısı yanıltıcı
        static bool firebaseHazir;
#pragma warning restore CS0414
        static readonly List<System.Action> bekleyen = new List<System.Action>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { hazir = basladi = firebaseHazir = false; bekleyen.Clear(); }

        /// Yaş kapısı cevaplanınca (ya da daha önce cevaplanmışsa açılışta) bir kez: YasKapisi çağırır.
        public static void Baslat()
        {
            if (basladi) return;
            basladi = true;
#if !UNITY_EDITOR
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(t =>
            {
                if (t.Result != DependencyStatus.Available) { Debug.LogWarning("[Analiz] Firebase hazır değil: " + t.Result); return; }
                var app = FirebaseApp.DefaultInstance;
                Crashlytics.ReportUncaughtExceptionsAsFatal = true;
                Crashlytics.IsCrashlyticsCollectionEnabled = true; // çökme raporu: iç işleyiş (13 altında da)
                firebaseHazir = true;
                // izin bilgisi (UMP) gelince izin kipi yazılır, ancak sonra toplama açılır; bilgi gelmezse (ağ yok) TCF/kapalı varsayılanla
                VeriIzni.Guncelle(() =>
                {
                    VeriIzni.Uygula();
                    FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                    hazir = true;
                    foreach (var a in bekleyen) a();
                    bekleyen.Clear();
                });
            });
#else
            Debug.Log("[Analiz] başladı (yaş kapısından sonra)");
#endif
        }

        /// Firebase izin kipi (consent mode): ölçüm, reklam depolama (reklam kimliği dahil), reklam verisi, kişiselleştirme.
        /// VeriIzni hesaplar; Firebase henüz hazır değilse hazır olunca yeniden yazılır.
        public static void IzinAyarla(bool olcum, bool depo, bool veri, bool kisisel)
        {
#if !UNITY_EDITOR
            if (!firebaseHazir) return;
            FirebaseAnalytics.SetConsent(new Dictionary<ConsentType, ConsentStatus>
            {
                { ConsentType.AnalyticsStorage, olcum ? ConsentStatus.Granted : ConsentStatus.Denied },
                { ConsentType.AdStorage, depo ? ConsentStatus.Granted : ConsentStatus.Denied },
                { ConsentType.AdUserData, veri ? ConsentStatus.Granted : ConsentStatus.Denied },
                { ConsentType.AdPersonalization, kisisel ? ConsentStatus.Granted : ConsentStatus.Denied },
            });
            FirebaseAnalytics.SetUserProperty(FirebaseAnalytics.UserPropertyAllowAdPersonalizationSignals, kisisel ? "true" : "false");
#else
            Debug.Log($"[Analiz] izin: olcum={olcum} reklamDepo={depo} reklamVeri={veri} kisisel={kisisel}");
#endif
        }

        static void Calistir(System.Action a)
        {
            if (hazir) a();
            else if (bekleyen.Count < 50) bekleyen.Add(a);
        }

        public static void SeviyeBasladi(int seviye)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analiz] level_start {seviye}");
#else
            Calistir(() => FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelStart, FirebaseAnalytics.ParameterLevelName, "sv" + seviye.ToString("00")));
#endif
        }

        public static void SeviyeBitti(int seviye, int yildiz, int sure, bool ipucu)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analiz] level_end {seviye} yildiz={yildiz} sure={sure} ipucu={ipucu}");
#else
            Calistir(() => FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventLevelEnd, new[]
            {
                new Parameter(FirebaseAnalytics.ParameterLevelName, "sv" + seviye.ToString("00")),
                new Parameter(FirebaseAnalytics.ParameterSuccess, 1L),
                new Parameter("yildiz", (long)yildiz),
                new Parameter("sure_sn", (long)sure),
                new Parameter("ipucu", ipucu ? 1L : 0L),
            }));
#endif
        }

        public static void Kaza(int seviye)
        {
#if UNITY_EDITOR
            Debug.Log($"[Analiz] kaza {seviye}");
#else
            Calistir(() => FirebaseAnalytics.LogEvent("kaza", FirebaseAnalytics.ParameterLevelName, "sv" + seviye.ToString("00")));
#endif
        }

        // ---------------- gelir ve ekonomi hunisi (2026-12-16, öneriler kararı) ----------------
        // Olay adları küçük harf + alt çizgi (Firebase kuralı); parametreler yalnız metin ya da tam sayı. Kişisel veri yok.

        /// Genel olay: Analiz.Olay("shop_opened", ("kaynak", "seviye")).
        public static void Olay(string ad, params (string ad, object deger)[] p)
        {
#if UNITY_EDITOR
            var sb = new System.Text.StringBuilder("[Analiz] ").Append(ad);
            foreach (var x in p) sb.Append(' ').Append(x.ad).Append('=').Append(x.deger);
            Debug.Log(sb.ToString());
#else
            Calistir(() =>
            {
                var liste = new Parameter[p.Length];
                for (int i = 0; i < p.Length; i++)
                    liste[i] = p[i].deger is int n ? new Parameter(p[i].ad, (long)n) : p[i].deger is long l ? new Parameter(p[i].ad, l)
                        : p[i].deger is bool b ? new Parameter(p[i].ad, b ? 1L : 0L) : new Parameter(p[i].ad, p[i].deger?.ToString() ?? "");
                FirebaseAnalytics.LogEvent(ad, liste);
            });
#endif
        }

        /// Yaş kapısı cevaplandı: yalnız "13 altı mı" bayrağı gider (yıl/yaş gönderilmez). İzinler (13 altında reklam izinleri kapalı)
        /// VeriIzni ile yazılır; burada yalnız olay. kaynak: "kapi" (oyuncu seçti) ya da "sinyal" (mağaza yaş sinyali).
        public static void YasKapisi(bool cocuk, string kaynak = "kapi")
        {
#if !UNITY_EDITOR
            Calistir(VeriIzni.Uygula);
#endif
            Olay("age_gate", ("cocuk", cocuk), ("kaynak", kaynak));
        }

        static string Sv(int seviye) => "sv" + seviye.ToString("00");
        /// İpucu parası ödendi (seviyede ilk ipucu).
        public static void IpucuKullanildi(int seviye, int kalan) => Olay("hint_used", ("level_name", Sv(seviye)), ("kalan", kalan));
        /// Ödüllü reklam istendi (oyuncu teklifi kabul etti) — yer: ipucu, takvim2x, telafi, sandik2x, devam, atla, dukkan.
        public static void OdulluIstendi(string yer, bool hazir) => Olay("rewarded_offer", ("yer", yer), ("hazir", hazir));
        public static void OdulluBitti(string yer, bool izledi) => Olay(izledi ? "rewarded_complete" : "rewarded_fail", ("yer", yer));
        public static void GecisGosterildi(int tamamlanan) => Olay("interstitial_shown", ("tamamlanan", tamamlanan));
        public static void DukkanAcildi(string kaynak) => Olay("shop_opened", ("kaynak", kaynak));
        public static void SatinAlmaDenendi(string urun) => Olay("iap_click", ("urun", urun));
        public static void SatinAlmaBitti(string urun, bool tamam) => Olay(tamam ? "iap_success" : "iap_fail", ("urun", urun));
        /// Tamamlanan alım (2026-12-20): ürün, tür (ipucu / yildiz), verilen adet ve mağazanın fiyat yazısı (yoksa boş).
        public static void SatinAlindi(string urun, string tur, int adet, string fiyat) =>
            Olay("iap_purchase", ("urun", urun), ("tur", tur), ("adet", adet), ("fiyat", string.IsNullOrEmpty(fiyat) ? "-" : fiyat));
        /// Seviye bitmeden çıkıldı (haritaya/eve dönüş).
        public static void SeviyeTerk(int seviye, int sure, int kaza) => Olay("level_quit", ("level_name", Sv(seviye)), ("sure_sn", sure), ("kaza", kaza));
        public static void SandikAcildi(int no, int odul) => Olay("chest_open", ("no", no), ("odul", odul));
        public static void TakvimAlindi(int gun, int odul, int kat) => Olay("daily_gift", ("gun", gun), ("odul", odul), ("kat", kat));

        /// Çökme raporlarında son yeri göstermek için kısa iz (ör. "sv07 basladi").
        public static void Iz(string metin)
        {
#if !UNITY_EDITOR
            if (hazir) Crashlytics.Log(metin);
#endif
        }
    }
}
