using System;
using System.Text;
using UnityEngine;
#if UNITY_ANDROID && !UNITY_EDITOR
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
#endif
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Yaramaz
{
    /// <summary>
    /// Bulut kaydı (2026-12-16, büyük işler 2): ilerleme paketi (Kayit.Disari) Android'de Google Play Games kayıtlı oyununa,
    /// iOS'ta iCloud anahtar-değer deposuna yazılır. Açılışta (Android: Play Games girişinden sonra) buluttaki paket okunur;
    /// bulutun ilerlemesi (yıldız, açık seviye) yereldekinden fazlaysa yerele konur (Yuklendi), azsa yerel buluta gönderilir.
    /// Yazma seyreltilir: ilerleme değiştikten 8 sn sonra ya da uygulama arka plana geçince.
    /// D-2 (bağımsız inceleme 2026-12-22): bulut kaydı yaş bilinmeden ve yaş sınırı altında (YasKapisi.Cocuk; 13 altı, AEA/BK/İsviçre'de
    /// 16 altı) HER İKİ platformda kapalı: iOS iCloud eşitlemesi de yaş kapısından sonra başlar (YasBelli), sınır altında hiç
    /// okunmaz/yazılmaz. Android'de zaten Play Games girişine bağlı (giriş sınır altında yok).
    /// </summary>
    public static class BulutKayit
    {
        const string Ad = "ilerleme"; const float Bekleme = 8f;
        static bool basladi, bekliyor, okundu, iosBasladi; static float sonDegisim; static string bekleyenPaket;

        /// Bulut kaydına izin var mı: yaş biliniyor ve sınırın üstünde.
        static bool Izinli => YasKapisi.Soruldu && !YasKapisi.Cocuk;

        /// Bulut paketi yerele kondu: ekranlar ilerlemeyi yeniden okumalı.
        public static event Action Yuklendi;
        /// Paket şu an uygulanabilir mi (ör. seviye oynanırken değil). Atanmazsa her zaman.
        public static Func<bool> Uygulanabilir;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { basladi = bekliyor = okundu = iosBasladi = false; bekleyenPaket = null; Yuklendi = null; Uygulanabilir = null; }

        public static void Baslat()
        {
            if (basladi) return;
            basladi = true;
            var go = new GameObject("BulutKayitAlici"); UnityEngine.Object.DontDestroyOnLoad(go);
            go.AddComponent<BulutKayitAlici>();
            Kayit.Degisti += () => { bekliyor = true; sonDegisim = Time.realtimeSinceStartup; };
#if UNITY_ANDROID && !UNITY_EDITOR
            Siralama.Degisti += () => { if (Siralama.Girisli && !okundu) Oku(); };
            if (Siralama.Girisli) Oku();
#endif
            YasBelli(); // yaş zaten biliniyorsa (sonraki açılışlar) iOS eşitlemesi hemen
        }

        /// Yaş bilindi ya da değişti (OyunAkisi yaş kapısından sonra, YasKapisi oturum içi değişimde çağırır): iOS'ta iCloud
        /// eşitlemesi ancak şimdi ve yalnız sınırın üstünde başlar. Sınır altına dönüldüyse bekleyen paket/gönderim bırakılır.
        public static void YasBelli()
        {
            if (!basladi) return;
            if (!Izinli) { bekleyenPaket = null; bekliyor = false; return; }
            if (iosBasladi) return;
            iosBasladi = true; // (yalnız iOS'ta iş yapar)
#if UNITY_IOS && !UNITY_EDITOR
            BulutKayit_Baslat();
            Oku();
#endif
        }

        /// K2 (kod incelemesi 2026-12-22): buluttaki daha ileri paket bekletilirken buluta YAZILMAZ (yoksa yerel taze kayıt
        /// ileri kaydı ezer). Paket uygulanabilir olunca yeniden karşılaştırılır (O2: arada yerel ilerlemiş olabilir).
        internal static void Tik()
        {
            if (!Izinli) return;
            if (bekleyenPaket != null)
            {
                if (Uygulanabilir == null || Uygulanabilir()) { var p = bekleyenPaket; bekleyenPaket = null; Geldi(p); }
                return;
            }
            if (bekliyor && okundu && Time.realtimeSinceStartup - sonDegisim > Bekleme) Gonder();
        }

        internal static void ArkaPlan() { if (Izinli && bekleyenPaket == null && bekliyor && okundu) Gonder(); }

        /// Buluttan gelen paket: hangisi daha ileriyse o kazanır.
        internal static void Geldi(string json)
        {
            if (!Izinli) return;
            okundu = true;
            int bulut = string.IsNullOrEmpty(json) ? -1 : Kayit.Ilerleme(json), yerel = Kayit.Ilerleme(Kayit.Disari());
            if (bulut > yerel)
            {
                if (Uygulanabilir == null || Uygulanabilir()) Uygula(json); else bekleyenPaket = json;
            }
            else if (yerel > bulut) Gonder(true);
        }

        static void Uygula(string json)
        {
            if (!Kayit.Iceri(json)) return;
            bekliyor = false;
            Analiz.Olay("cloud_load", ("ilerleme", Kayit.Ilerleme(json)));
            Yuklendi?.Invoke();
        }

        static void Oku()
        {
#if UNITY_IOS && !UNITY_EDITOR
            Geldi(BulutKayit_Oku());
#elif UNITY_ANDROID && !UNITY_EDITOR
            var c = PlayGamesPlatform.Instance.SavedGame; if (c == null) return;
            c.OpenWithAutomaticConflictResolution(Ad, DataSource.ReadNetworkOnly, ConflictResolutionStrategy.UseLongestPlaytime, (d, m) =>
            {
                if (d != SavedGameRequestStatus.Success) return;
                c.ReadBinaryData(m, (d2, b) => Geldi(d2 == SavedGameRequestStatus.Success && b != null && b.Length > 0 ? Encoding.UTF8.GetString(b) : ""));
            });
#endif
        }

        static bool silindi;
        /// GEÇİCİ test sıfırlaması (OyunAkisi.TestSifirla): buluttaki ilerleme silinir, bu oturumda bir daha yazılmaz.
        public static void TumunuSil()
        {
            silindi = true; bekliyor = false; bekleyenPaket = null;
#if UNITY_IOS && !UNITY_EDITOR
            BulutKayit_Sil();
#elif UNITY_ANDROID && !UNITY_EDITOR
            if (!Siralama.Girisli) return;
            var c = PlayGamesPlatform.Instance.SavedGame; if (c == null) return;
            c.OpenWithAutomaticConflictResolution(Ad, DataSource.ReadNetworkOnly, ConflictResolutionStrategy.UseLongestPlaytime, (d, m) =>
            { if (d == SavedGameRequestStatus.Success) c.Delete(m); });
#endif
        }

        /// zorla: içerik karşılaştırması zaten yapıldı (Geldi). Değilse Android'de buluttaki kaydın ilerlemesi (oynama süresi
        /// alanına yazılı) yerelden büyükse yazılmaz; önce okunup karşılaştırılır (K2 ek emniyeti).
        static void Gonder(bool zorla = false)
        {
            bekliyor = false;
            if (silindi || !Izinli) return;
            var disi = Kayit.BulutDisiAnlik(); // O3: bu paketle buluta giden, bu cihazda alınmış ama buluta henüz gitmemiş miktarlar
            string json = Kayit.Disari();
#if UNITY_IOS && !UNITY_EDITOR
            BulutKayit_Yaz(json);
            Kayit.BulutDisiDus(disi);
#elif UNITY_ANDROID && !UNITY_EDITOR
            if (!Siralama.Girisli) { bekliyor = true; return; }
            var c = PlayGamesPlatform.Instance.SavedGame; if (c == null) return;
            int ilerleme = Kayit.Ilerleme(json);
            c.OpenWithAutomaticConflictResolution(Ad, DataSource.ReadCacheOrNetwork, ConflictResolutionStrategy.UseLongestPlaytime, (d, m) =>
            {
                if (d != SavedGameRequestStatus.Success) { bekliyor = true; return; }
                if (!zorla && m.TotalTimePlayed.TotalSeconds > ilerleme)
                {
                    c.ReadBinaryData(m, (d3, b) =>
                    {
                        if (d3 == SavedGameRequestStatus.Success && b != null && b.Length > 0) Geldi(Encoding.UTF8.GetString(b));
                        else bekliyor = true;
                    });
                    return;
                }
                // çakışmada en çok "oynama süresi" kazanır: süre yerine ilerleme puanı yazılır, böylece en ileri kayıt seçilir
                var g = new SavedGameMetadataUpdate.Builder().WithUpdatedPlayedTime(TimeSpan.FromSeconds(ilerleme)).WithUpdatedDescription("Mischief at Home").Build();
                c.CommitUpdate(m, g, Encoding.UTF8.GetBytes(json), (d2, m2) => { if (d2 != SavedGameRequestStatus.Success) bekliyor = true; else Kayit.BulutDisiDus(disi); });
            });
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void BulutKayit_Baslat();
        [DllImport("__Internal")] static extern string BulutKayit_Oku();
        [DllImport("__Internal")] static extern void BulutKayit_Yaz(string json);
        [DllImport("__Internal")] static extern void BulutKayit_Sil();
#endif
    }

    /// iCloud değişikliği bildirimi (UnitySendMessage) + seyreltilmiş yazma.
    public class BulutKayitAlici : MonoBehaviour
    {
        float son;
        void Update() { if (Time.realtimeSinceStartup - son < 1f) return; son = Time.realtimeSinceStartup; BulutKayit.Tik(); }
        void OnApplicationPause(bool d) { if (d) BulutKayit.ArkaPlan(); }
#if UNITY_IOS && !UNITY_EDITOR
        public void Degisti(string _) => BulutKayit.Geldi(BulutKayitOku());
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern string BulutKayit_Oku();
        static string BulutKayitOku() => BulutKayit_Oku();
#endif
    }
}
