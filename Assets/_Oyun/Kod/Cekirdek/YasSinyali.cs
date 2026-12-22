using System;
using System.Threading;
using UnityEngine;
#if YARAMAZ_APPLE_YAS_ARALIGI && UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Yaramaz
{
    /// <summary>
    /// Mağaza yaş sinyali (A3d yayın uyumluluğu, 2026-12-22; kullanıcı kararı: ABD ilk sürümde AÇIK → eyalet yasaları için
    /// Google Play Age Signals ve Apple Declared Age Range). Soyut katman: sağlayıcı mağazaya göre seçilir, yoksa "bilinmiyor".
    /// Sonuç yaş kapısıyla birleşir (YasKapisi): KÜÇÜK YAŞ KAZANIR. Sinyal 13 altı derse oyuncu çocuk sayılır (kapıda ne seçilmiş
    /// olursa olsun); sinyal kesin bir aralık verirse (13 altı ya da 13+) kapı hiç sorulmaz; sinyal yoksa (çoğu ülke, paylaşmayan
    /// kullanıcı, eklenti yok) kapı her zamanki gibi sorulur. Her açılışta yeniden sorulur (aralık zamanla değişir: doğum günü,
    /// ebeveyn ayarı); sonuç cihazda tutulur, hiçbir yere gönderilmez (analitikte yalnız "kaynak: sinyal").
    ///
    /// Gerçek kitaplıklar DERLEME SEMBOLÜYLE korunur (kullanıcı onayı gerekir; Tasarim/Yayin_Listesi.md):
    /// • YARAMAZ_PLAY_YAS_SINYALI: Android (A3e'de AÇIK), EDM4U bağımlılığı com.google.android.play:age-signals:0.0.6 (Play Age Signals API, beta;
    ///   Plugins/Editor/PlayYasSinyaliDependencies.xml).
    ///   Kod Java sınıflarına AndroidJavaObject ile ulaşır; ek C# eklentisi yok.
    /// • YARAMAZ_APPLE_YAS_ARALIGI: iOS 26+, sistem çatısı DeclaredAgeRange (paket değil) + yetki com.apple.developer.declared-age-range;
    ///   Swift köprüsü Araclar/iOS/YasAraligi.swift, derlemede Xcode projesine eklenir (DerlemeAraci). Apple yalnız düzenlenen
    ///   bölgelerde (isEligibleForAgeFeatures) sorulur; başka yerde kullanıcıya hiçbir pencere açılmaz.
    /// Semboller kapalıyken bu sınıf her zaman "bilinmiyor" döner, davranış bugünkü yaş kapısıyla aynıdır.
    /// </summary>
    public static class YasSinyali
    {
        public enum Durum { Bilinmiyor = -1, Cocuk = 0, Genc = 1, Yetiskin = 2 }

        /// Mağazadan gelen yaş aralığı (alt/üst sınır dahil; bilinmiyorsa -1).
        public struct Sonuc
        {
            public int alt, ust;
            public Durum Hal =>
                ust >= 0 && ust < 13 ? Durum.Cocuk :
                alt >= 18 ? Durum.Yetiskin :
                alt >= 13 ? Durum.Genc : Durum.Bilinmiyor;
            public static Sonuc Bos => new Sonuc { alt = -1, ust = -1 };
        }

        public interface ISaglayici
        {
            /// Sinyali ister; 'bitti' bir kez çağrılır (ana iş parçacığına alınması YasSinyali'nin işi).
            void Iste(Action<Sonuc> bitti);
            /// Arayüz açabilir mi (Apple paylaşım sayfası): açabiliyorsa bekleme süresi uygulanmaz.
            bool PencereAcabilir { get; }
        }

        /// Ağ/servis takılırsa yaş kapısı bundan uzun bekletilmez (pencere açabilen sağlayıcıda süre yok).
        const float EnCokBekleme = 4f;
        const string KSon = "yas.sinyal", KAlt = "yas.sinyalAlt";

        static ISaglayici Saglayici =>
#if YARAMAZ_PLAY_YAS_SINYALI && UNITY_ANDROID && !UNITY_EDITOR
            new PlaySaglayici();
#elif YARAMAZ_APPLE_YAS_ARALIGI && UNITY_IOS && !UNITY_EDITOR
            new AppleSaglayici();
#else
            null;
#endif

        /// Bu cihazda gerçek bir sağlayıcı var mı?
        public static bool Var => Saglayici != null;

        /// Son açılışta (ya da bu açılışta) mağazadan gelen durum; cihazda saklanır.
        public static Durum Son => (Durum)PlayerPrefs.GetInt(KSon, (int)Durum.Bilinmiyor);
        /// Son kesin sinyalin alt sınırı (bölgeye göre 16 yaş sınırı için, YasKapisi). Eski kayıtta yoksa 13 (korumacı: Genc aralığı
        /// 16'nın altı sayılır).
        public static int SonAlt => PlayerPrefs.GetInt(KAlt, 13);

        /// Sinyali ister (sağlayıcı yoksa hemen Bilinmiyor). Sonuç saklanır, 'bitti' ana iş parçacığında bir kez çağrılır.
        public static void Iste(Action<Durum> bitti)
        {
            var s = Saglayici;
            if (s == null) { bitti?.Invoke(Durum.Bilinmiyor); return; }
            var ana = SynchronizationContext.Current;
            bool cagrildi = false;
            void Bitir(Sonuc r)
            {
                if (cagrildi) return; cagrildi = true;
                var d = r.Hal;
                // kesin sonuç saklanır; bilinmiyorsa öncekine dokunulmaz (ağ yokken çocuk işareti kaybolmasın)
                if (d != Durum.Bilinmiyor) { PlayerPrefs.SetInt(KSon, (int)d); PlayerPrefs.SetInt(KAlt, Mathf.Max(0, r.alt)); PlayerPrefs.Save(); }
                bitti?.Invoke(d);
            }
            void Ana(Sonuc r) { if (ana != null) ana.Post(_ => Bitir(r), null); else Bitir(r); }
            if (!s.PencereAcabilir) PrimeTween.Tween.Delay(EnCokBekleme, () => Bitir(Sonuc.Bos), useUnscaledTime: true);
            try { s.Iste(Ana); }
            catch (Exception e) { Debug.LogWarning("[YasSinyali] " + e.Message); Bitir(Sonuc.Bos); }
        }

#if YARAMAZ_PLAY_YAS_SINYALI && UNITY_ANDROID && !UNITY_EDITOR
        /// Google Play Age Signals API (beta): AgeSignalsManagerFactory.create(ctx).checkAgeSignals(AgeSignalsRequest.builder().build())
        /// → Task<AgeSignalsResult>; ageLower()/ageUpper() (Integer, null olabilir). İmzalar 0.0.6 AAR'ından javap ile doğrulandı (A3e)
        /// (beta; Play Console'daki "özel yaş aralıkları" 13'ü sınır yapacak şekilde ayarlanır).
        sealed class PlaySaglayici : ISaglayici
        {
            public bool PencereAcabilir => false;
            public void Iste(Action<Sonuc> bitti)
            {
                using var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var etkinlik = up.GetStatic<AndroidJavaObject>("currentActivity");
                var baglam = etkinlik.Call<AndroidJavaObject>("getApplicationContext");
                using var fabrika = new AndroidJavaClass("com.google.android.play.agesignals.AgeSignalsManagerFactory");
                var yonetici = fabrika.CallStatic<AndroidJavaObject>("create", baglam);
                using var istekSinif = new AndroidJavaClass("com.google.android.play.agesignals.AgeSignalsRequest");
                var istek = istekSinif.CallStatic<AndroidJavaObject>("builder").Call<AndroidJavaObject>("build");
                var gorev = yonetici.Call<AndroidJavaObject>("checkAgeSignals", istek);
                gorev.Call<AndroidJavaObject>("addOnSuccessListener", new Basari(bitti));
                gorev.Call<AndroidJavaObject>("addOnFailureListener", new Hata(bitti));
            }

            static int Tam(AndroidJavaObject o) { if (o == null) return -1; try { return o.Call<int>("intValue"); } finally { o.Dispose(); } }

            sealed class Basari : AndroidJavaProxy
            {
                readonly Action<Sonuc> bitti;
                public Basari(Action<Sonuc> b) : base("com.google.android.gms.tasks.OnSuccessListener") { bitti = b; }
                void onSuccess(AndroidJavaObject sonuc)
                {
                    var r = Sonuc.Bos;
                    try { if (sonuc != null) { r.alt = Tam(sonuc.Call<AndroidJavaObject>("ageLower")); r.ust = Tam(sonuc.Call<AndroidJavaObject>("ageUpper")); } }
                    catch (Exception e) { Debug.LogWarning("[YasSinyali] Play sonucu okunamadı: " + e.Message); r = Sonuc.Bos; }
                    bitti(r);
                }
            }

            sealed class Hata : AndroidJavaProxy
            {
                readonly Action<Sonuc> bitti;
                public Hata(Action<Sonuc> b) : base("com.google.android.gms.tasks.OnFailureListener") { bitti = b; }
                void onFailure(AndroidJavaObject hata) { Debug.LogWarning("[YasSinyali] Play: " + hata?.Call<string>("getMessage")); bitti(Sonuc.Bos); }
            }
        }
#endif

#if YARAMAZ_APPLE_YAS_ARALIGI && UNITY_IOS && !UNITY_EDITOR
        /// Apple Declared Age Range (iOS 26+): Araclar/iOS/YasAraligi.swift köprüsü. Düzenlenen bölgede değilse ya da iOS 26 altıysa
        /// pencere açmadan (-1, -1) döner. Yaş eşikleri 13 ve 18.
        sealed class AppleSaglayici : ISaglayici
        {
            public bool PencereAcabilir => true;
            delegate void Geri(int alt, int ust);
            [DllImport("__Internal")] static extern void YasAraligi_Iste(Geri geri);
            static Action<Sonuc> bekleyen;

            [AOT.MonoPInvokeCallback(typeof(Geri))]
            static void Geldi(int alt, int ust) { var b = bekleyen; bekleyen = null; b?.Invoke(new Sonuc { alt = alt, ust = ust }); }

            public void Iste(Action<Sonuc> bitti)
            {
                if (bekleyen != null) { bitti(Sonuc.Bos); return; } // aynı anda ikinci istek yok
                bekleyen = bitti;
                YasAraligi_Iste(Geldi);
            }
        }
#endif
    }
}
