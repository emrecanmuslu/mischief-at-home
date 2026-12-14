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
    /// </summary>
    public static class Analiz
    {
        static bool hazir;
        static readonly List<System.Action> bekleyen = new List<System.Action>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Baslat()
        {
#if !UNITY_EDITOR
            FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(t =>
            {
                if (t.Result != DependencyStatus.Available) { Debug.LogWarning("[Analiz] Firebase hazır değil: " + t.Result); return; }
                var app = FirebaseApp.DefaultInstance;
                Crashlytics.ReportUncaughtExceptionsAsFatal = true;
                FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                hazir = true;
                foreach (var a in bekleyen) a();
                bekleyen.Clear();
            });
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

        /// Çökme raporlarında son yeri göstermek için kısa iz (ör. "sv07 basladi").
        public static void Iz(string metin)
        {
#if !UNITY_EDITOR
            if (hazir) Crashlytics.Log(metin);
#endif
        }
    }
}
