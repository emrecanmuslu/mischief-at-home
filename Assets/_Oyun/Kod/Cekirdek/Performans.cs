using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Yaramaz
{
    /// <summary>
    /// Cihaz kademesi ve kare hızı (performans denetimi 2026-12-14).
    /// İlk açılışta cihaz Düşük / Orta / Yüksek kademeye ayrılır, PlayerPrefs'te saklanır (KademeAyarla ile değiştirilebilir).
    /// • Orta: projenin mevcut ayarları, hiçbir şey değişmez.
    /// • Yüksek: çizim ölçeği 1,0 ve 2x MSAA (görüntü aynı ya da daha keskin).
    /// • Düşük: çizim ölçeği 0,65, gölge mesafesi 8 m / 512 piksel, kumlanma ve balık gözü kapalı, menüde 30 kare;
    ///   oyunda 60 kare ama 3 sn ortalaması 20 ms'yi aşarsa o seviye boyunca 30 kareye iner.
    /// Ayarlar URP varlığının çalışma anı kopyasına yazılır; proje varlığı değişmez (editörde oyun bitince asıl varlık geri konur).
    /// </summary>
    public static class Performans
    {
        public enum Kademe { Dusuk = 0, Orta = 1, Yuksek = 2 }
        const string Anahtar = "perf.kademe";

        public static Kademe Seviye { get; private set; } = Kademe.Orta;
        public static bool Dusuk => Seviye == Kademe.Dusuk;

        static RenderPipelineAsset asilVarlik; static bool degisti;
        static bool oyunda; static Izleyici izleyici;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Baslat()
        {
            int kayit = PlayerPrefs.GetInt(Anahtar, -1);
            Seviye = kayit >= 0 && kayit <= 2 ? (Kademe)kayit : Olc();
            if (kayit < 0) { PlayerPrefs.SetInt(Anahtar, (int)Seviye); PlayerPrefs.Save(); }
            Uygula();
        }

        /// Cihazı ölçer (yalnız ilk açılışta).
        static Kademe Olc()
        {
            int bellek = SystemInfo.systemMemorySize;
            if (bellek < 3500 || SystemInfo.processorCount <= 4
                || (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 && SystemInfo.graphicsMemorySize < 1024))
                return Kademe.Dusuk;
            return bellek < 6000 ? Kademe.Orta : Kademe.Yuksek;
        }

        /// Kademeyi elle değiştirir (sonraki açılışlarda da geçerli).
        public static void KademeAyarla(Kademe k)
        {
            Seviye = k; PlayerPrefs.SetInt(Anahtar, (int)k); PlayerPrefs.Save();
            Uygula();
        }

        static void Uygula()
        {
            if (asilVarlik == null) asilVarlik = QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline : GraphicsSettings.defaultRenderPipeline;
            var asil = asilVarlik as UniversalRenderPipelineAsset;
            if (Seviye == Kademe.Orta || asil == null)
            {
                if (degisti) { QualitySettings.renderPipeline = asilVarlik; degisti = false; }
            }
            else
            {
                var kopya = Object.Instantiate(asil); kopya.name = asil.name + "_Calisma";
                if (Seviye == Kademe.Dusuk)
                {
                    kopya.renderScale = 0.65f;
                    kopya.shadowDistance = 8f;
                    kopya.mainLightShadowmapResolution = 512;
                }
                else
                {
                    kopya.renderScale = Mathf.Max(1f, asil.renderScale);
                    kopya.msaaSampleCount = Mathf.Max(2, asil.msaaSampleCount);
                }
                QualitySettings.renderPipeline = kopya; degisti = true;
#if UNITY_EDITOR
                Application.quitting -= Geri; Application.quitting += Geri; // editörde oyun bitince proje ayarı asıl varlığa döner
#endif
            }
            KareHizi();
            if (Dusuk && izleyici == null)
            {
                var go = new GameObject("PerformansIzleyici") { hideFlags = HideFlags.HideAndDontSave };
                Object.DontDestroyOnLoad(go);
                izleyici = go.AddComponent<Izleyici>();
            }
            if (izleyici != null) izleyici.enabled = Dusuk && oyunda;
        }

#if UNITY_EDITOR
        static void Geri() { if (degisti) { QualitySettings.renderPipeline = asilVarlik; degisti = false; } asilVarlik = null; izleyici = null; oyunda = false; }
#endif

        /// Menü ↔ seviye geçişinde çağrılır (OyunAkisi.MenuGoster).
        public static void OyunDurumu(bool seviyede)
        {
            oyunda = seviyede;
            KareHizi();
            if (izleyici != null) { izleyici.enabled = Dusuk && oyunda; izleyici.Sifirla(); }
        }

        /// Orta/Yüksek: her yerde 60. Düşük: menüde 30, seviyede 60 (izleyici gerekirse 30'a indirir).
        static void KareHizi() => Application.targetFrameRate = Dusuk && !oyunda ? 30 : 60;

        /// Düşük kademede seviye sırasında kare süresini izler: 3 sn ortalaması 20 ms'yi aşarsa 30 kareye iner.
        class Izleyici : MonoBehaviour
        {
            float toplam; int adet; bool indi;
            public void Sifirla() { toplam = 0f; adet = 0; indi = false; }
            void Update()
            {
                if (indi || Time.timeScale <= 0f) return;
                toplam += Time.unscaledDeltaTime; adet++;
                if (toplam < 3f) return;
                if (toplam / adet > 0.020f) { Application.targetFrameRate = 30; indi = true; }
                toplam = 0f; adet = 0;
            }
        }
    }
}
