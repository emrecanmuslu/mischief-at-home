using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Google Play uygulama içi değerlendirme (2026-12-15; 2026-12-22'den beri ara soru yok, puan isteğinde doğrudan): oyundan çıkmadan Play'in değerlendirme
    /// penceresi açılır (com.google.android.play:review, JNI ile; ağır Unity paketi yok). ReviewManager.requestReviewFlow →
    /// başarılıysa launchReviewFlow. Google kotası yüzünden pencere hiç görünmeyebilir: oyun sonucu beklemez, sonuca bağlı
    /// hiçbir şey yapmaz. Yalnız istek kurulamazsa (kitaplık yok, Play Store yok) mağaza sayfası açılır.
    /// </summary>
    public static class PlayDegerlendirme
    {
        /// 'magazaYedek': pencere kurulamazsa mağaza sayfası açılsın mı (oyuncu kendisi istediyse evet; kendiliğinden açılan
        /// puan isteğinde hayır: oyuncu oyundan atılmaz, A3 2026-12-22).
        public static void Ac(bool magazaYedek = true)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            string kimlik = Application.identifier; // Java iş parçacığında Unity API'sine dokunulmasın
            AndroidJavaObject etkinlik = null;
            try
            {
                using var oyuncu = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                etkinlik = oyuncu.GetStatic<AndroidJavaObject>("currentActivity");
                using var fabrika = new AndroidJavaClass("com.google.android.play.core.review.ReviewManagerFactory");
                var yonetici = fabrika.CallStatic<AndroidJavaObject>("create", etkinlik);
                var istek = yonetici.Call<AndroidJavaObject>("requestReviewFlow");
                istek.Call<AndroidJavaObject>("addOnCompleteListener", new Dinleyici(gorev =>
                {
                    if (!gorev.Call<bool>("isSuccessful")) { if (magazaYedek) Magaza(etkinlik, kimlik); return; }
                    var bilgi = gorev.Call<AndroidJavaObject>("getResult");
                    // pencere kapanınca (ya da kota yüzünden hiç açılmazsa) tamamlanır; oyun bunu beklemez
                    yonetici.Call<AndroidJavaObject>("launchReviewFlow", etkinlik, bilgi);
                }));
            }
            catch (System.Exception e)
            {
                Debug.LogWarning("[Puan] uygulama içi değerlendirme açılamadı: " + e.Message);
                if (magazaYedek) Magaza(etkinlik, kimlik);
            }
#elif UNITY_IOS && !UNITY_EDITOR
            UnityEngine.iOS.Device.RequestStoreReview();
#else
            Debug.Log("[Puan] mağaza puan penceresi (editörde yok)");
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        /// Yedek yol: Play Store'daki sayfa (Intent ile; dinleyicinin Java iş parçacığından da güvenle çağrılır).
        static void Magaza(AndroidJavaObject etkinlik, string kimlik)
        {
            try
            {
                if (etkinlik == null) return;
                using var uriSinifi = new AndroidJavaClass("android.net.Uri");
                var uri = uriSinifi.CallStatic<AndroidJavaObject>("parse", "market://details?id=" + kimlik);
                using var niyet = new AndroidJavaObject("android.content.Intent", "android.intent.action.VIEW", uri);
                niyet.Call<AndroidJavaObject>("addFlags", 0x10000000); // FLAG_ACTIVITY_NEW_TASK
                etkinlik.Call("startActivity", niyet);
            }
            catch (System.Exception e) { Debug.LogWarning("[Puan] mağaza açılamadı: " + e.Message); }
        }

        /// Play Core Task tamamlanma dinleyicisi (Java arayüzü; Java iş parçacığından çağrılır, yalnız JNI işi yapar).
        class Dinleyici : AndroidJavaProxy
        {
            readonly System.Action<AndroidJavaObject> bitti;
            public Dinleyici(System.Action<AndroidJavaObject> bitti) : base("com.google.android.gms.tasks.OnCompleteListener") { this.bitti = bitti; }
            public void onComplete(AndroidJavaObject gorev) { try { bitti(gorev); } catch (System.Exception e) { Debug.LogWarning("[Puan] " + e.Message); } }
        }
#endif
    }
}
