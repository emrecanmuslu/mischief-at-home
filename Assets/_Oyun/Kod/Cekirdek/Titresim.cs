using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace Yaramaz
{
    /// <summary>
    /// Dokunsal tepki (2026-12-13). iOS: Taptic Engine (UIImpact/UISelection/UINotification; Plugins/iOS/Titresim.mm).
    /// Android: hazır titreşim efektleri (API 29+ tık/klik/ağır klik), eski sürümlerde kısa tek atış.
    /// Kurallar: Ayarlar'da kapatılabilir; reklam sırasında çalmaz; art arda gelenler seyreltilir (en az 50 ms, aynı türden
    /// hafifler 90 ms), editörde sessizdir. Olay haritası Tasarim/Titresim.md'de.
    /// </summary>
    public static class Titresim
    {
        public enum Tur
        {
            /// Seçim tıkı: arayüz düğmesi, eşya çocuğun üstüne geldi.
            Secim,
            /// Hafif darbe: eşyayı tutma, hafif çarpma.
            Hafif,
            /// Orta, tok darbe: yuvaya oturma, sert çarpma, yıldız.
            Orta,
            /// Sert darbe: kırılma, kaza.
            Sert,
            /// Başarı (iki kısa vuruş): seviye bitti.
            Basari,
            /// Uyarı: kilitli seviye, ipucu yok.
            Uyari,
            /// Hata (üç vuruş): kaza ekranı.
            Hata
        }

        static float son = -1f, sonHafif = -1f;

        /// guc: 0..1, darbe türlerinde şiddet (iOS 13+ ve Android genliği).
        public static void Cal(Tur tur, float guc = 1f)
        {
            if (!Ayarlar.Titresim || Reklam.Gosteriyor) return;
            float t = Time.unscaledTime;
            if (t - son < 0.05f) return;
            if ((tur == Tur.Secim || tur == Tur.Hafif) && t - sonHafif < 0.09f) return;
            son = t; if (tur == Tur.Secim || tur == Tur.Hafif) sonHafif = t;
            guc = Mathf.Clamp(guc, 0.15f, 1f);
#if UNITY_EDITOR
            // editörde titreşim yok
#elif UNITY_IOS
            switch (tur)
            {
                case Tur.Secim: Titresim_Secim(); break;
                case Tur.Hafif: Titresim_Darbe(0, guc); break;
                case Tur.Orta: Titresim_Darbe(1, guc); break;
                case Tur.Sert: Titresim_Darbe(2, guc); break;
                case Tur.Basari: Titresim_Bildirim(0); break;
                case Tur.Uyari: Titresim_Bildirim(1); break;
                case Tur.Hata: Titresim_Bildirim(2); break;
            }
#elif UNITY_ANDROID
            Android(tur, guc);
#endif
        }

#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void Titresim_Secim();
        [DllImport("__Internal")] static extern void Titresim_Darbe(int tur, float guc);
        [DllImport("__Internal")] static extern void Titresim_Bildirim(int tur);
#endif

#if UNITY_ANDROID && !UNITY_EDITOR
        static AndroidJavaObject titrestirici; static AndroidJavaClass efekt; static int sdk = -1;

        static void Android(Tur tur, float guc)
        {
            try
            {
                if (sdk < 0)
                {
                    using var surum = new AndroidJavaClass("android.os.Build$VERSION"); sdk = surum.GetStatic<int>("SDK_INT");
                    using var oyuncu = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                    using var etkinlik = oyuncu.GetStatic<AndroidJavaObject>("currentActivity");
                    titrestirici = etkinlik.Call<AndroidJavaObject>("getSystemService", "vibrator");
                    if (sdk >= 26) efekt = new AndroidJavaClass("android.os.VibrationEffect");
                }
                if (titrestirici == null) return;
                if (sdk < 26) { Handheld.Vibrate(); return; } // çok eski cihaz: tek tip titreşim (izin de bununla eklenir)
                AndroidJavaObject e;
                if (sdk >= 29 && tur <= Tur.Sert)
                    e = efekt.CallStatic<AndroidJavaObject>("createPredefined", tur switch { Tur.Secim => 2, Tur.Hafif => 2, Tur.Orta => 0, _ => 5 }); // TICK, CLICK, HEAVY_CLICK
                else if (tur <= Tur.Sert)
                {
                    int ms = tur switch { Tur.Secim => 8, Tur.Hafif => 12, Tur.Orta => 20, _ => 35 };
                    e = efekt.CallStatic<AndroidJavaObject>("createOneShot", (long)ms, Mathf.Clamp((int)(255 * guc), 1, 255));
                }
                else
                {
                    long[] zaman = tur switch { Tur.Basari => new long[] { 0, 18, 90, 28 }, Tur.Uyari => new long[] { 0, 25, 110, 25 }, _ => new long[] { 0, 30, 70, 30, 70, 45 } };
                    int[] genlik = tur switch { Tur.Basari => new[] { 0, 140, 0, 220 }, Tur.Uyari => new[] { 0, 180, 0, 180 }, _ => new[] { 0, 230, 0, 200, 0, 255 } };
                    e = efekt.CallStatic<AndroidJavaObject>("createWaveform", zaman, genlik, -1);
                }
                using (e) titrestirici.Call("vibrate", e);
            }
            catch (System.Exception) { titrestirici = null; } // titreşim yoksa ya da izin yoksa oyun etkilenmesin
        }
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { son = sonHafif = -1f; }
    }
}
