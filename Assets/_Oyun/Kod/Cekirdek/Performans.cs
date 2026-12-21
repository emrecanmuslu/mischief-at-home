using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Yaramaz
{
    /// <summary>
    /// Cihaz kademesi ve kare hızı (performans denetimi 2026-12-14, paket 1 2026-12-21).
    /// İlk açılışta cihaz Düşük / Orta / Yüksek kademeye ayrılır, PlayerPrefs'te saklanır (KademeAyarla ile değiştirilebilir).
    /// • Orta: projenin mevcut ayarları (çizim ölçeği 0,8, FXAA).
    /// • Yüksek: çizim ölçeği 1,0 ve 2x MSAA; MSAA açıkken kameranın FXAA'sı kapanır (ikisi birden çalışmaz).
    /// • Düşük: çizim ölçeği 0,65, gölge mesafesi 8 m / 512 piksel, kumlanma ve balık gözü kapalı.
    /// Kare hızı: oyunda ve Evim'de 60; menüde, haritada ve oyun içi panolar açıkken Orta/Yüksek'te 60, Düşük'te 30 (2026-12-21).
    /// İzleyici (her kademe): oyunda 3 sn ortalaması 19 ms'yi aşarsa sırayla Yüksek → Orta (kalıcı), çizim ölçeği 0,65 (oturum boyu),
    /// en son o seviye boyunca 30 kare. Ayarlar URP varlığının çalışma anı kopyasına yazılır; proje varlığı değişmez
    /// (editörde oyun bitince asıl varlık geri konur). Yeni kopya kurulunca eskisi yok edilir.
    /// </summary>
    public static class Performans
    {
        public enum Kademe { Dusuk = 0, Orta = 1, Yuksek = 2 }
        const string Anahtar = "perf.kademe";

        public static Kademe Seviye { get; private set; } = Kademe.Orta;
        public static bool Dusuk => Seviye == Kademe.Dusuk;
        /// Kare süresi yüzünden çizim ölçeği 0,65'e indirildi (oturum boyu).
        public static bool OlcekIndi { get; private set; }

        static RenderPipelineAsset asilVarlik; static UniversalRenderPipelineAsset kopya; static bool degisti;
        static bool oyunda, evde, panoAcik, karIndi; static Izleyici izleyici;
        static UniversalAdditionalCameraData anaKamera;
        /// Oyun içi panoların açık olup olmadığını söyler (OyunAkisi kaydeder; izleyici seyrek sorar).
        public static System.Func<bool> PanoSorgu;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Baslat()
        {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
            // sürümde geliştirici günlükleri (Debug.Log) yazılmaz; uyarı ve hatalar kalır (yığın izi de yok: GC + CPU)
            Debug.unityLogger.filterLogType = LogType.Warning;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
#endif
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

        /// Dünya (ana) kamerası: MSAA açıkken FXAA kapatılır, değilse FXAA (OyunAkisi açılışta kaydeder).
        public static void KameraKaydet(Camera c)
        {
            anaKamera = c != null ? c.GetComponent<UniversalAdditionalCameraData>() : null;
            KenarYumusat();
        }

        static void Uygula()
        {
            if (asilVarlik == null) asilVarlik = QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline : GraphicsSettings.defaultRenderPipeline;
            var asil = asilVarlik as UniversalRenderPipelineAsset;
            var eski = kopya;
            if ((Seviye == Kademe.Orta && !OlcekIndi) || asil == null)
            {
                if (degisti) { QualitySettings.renderPipeline = asilVarlik; degisti = false; }
                kopya = null;
            }
            else
            {
                kopya = Object.Instantiate(asil); kopya.name = asil.name + "_Calisma";
                if (Seviye == Kademe.Dusuk)
                {
                    kopya.renderScale = 0.65f;
                    kopya.shadowDistance = 8f;
                    kopya.mainLightShadowmapResolution = 512;
                }
                else if (Seviye == Kademe.Yuksek)
                {
                    kopya.renderScale = Mathf.Max(1f, asil.renderScale);
                    kopya.msaaSampleCount = Mathf.Max(2, asil.msaaSampleCount);
                }
                if (OlcekIndi) { kopya.renderScale = Mathf.Min(kopya.renderScale, 0.65f); kopya.msaaSampleCount = 1; }
                QualitySettings.renderPipeline = kopya; degisti = true;
#if UNITY_EDITOR
                Application.quitting -= Geri; Application.quitting += Geri; // editörde oyun bitince proje ayarı asıl varlığa döner
#endif
            }
            if (eski != null && eski != kopya) Object.Destroy(eski); // önceki çalışma kopyası birikmesin
            KenarYumusat();
            KareHizi();
            if (izleyici == null)
            {
                var go = new GameObject("PerformansIzleyici") { hideFlags = HideFlags.HideAndDontSave };
                Object.DontDestroyOnLoad(go);
                izleyici = go.AddComponent<Izleyici>();
            }
        }

        /// FXAA ile MSAA çakışmasın: MSAA açık kademede kamera kenar yumuşatması kapalı, öbürlerinde FXAA.
        static void KenarYumusat()
        {
            if (anaKamera == null) return;
            var v = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
            bool msaa = v != null && v.msaaSampleCount > 1;
            anaKamera.antialiasing = msaa ? AntialiasingMode.None : AntialiasingMode.FastApproximateAntialiasing;
        }

#if UNITY_EDITOR
        static void Geri()
        {
            if (degisti) { QualitySettings.renderPipeline = asilVarlik; degisti = false; }
            asilVarlik = null; kopya = null; izleyici = null; oyunda = evde = panoAcik = karIndi = false; OlcekIndi = false; anaKamera = null; PanoSorgu = null;
        }
#endif

        /// Menü ↔ seviye geçişinde çağrılır (OyunAkisi.MenuGoster).
        public static void OyunDurumu(bool seviyede)
        {
            oyunda = seviyede; karIndi = false; panoAcik = false;
            KareHizi();
            if (izleyici != null) izleyici.Sifirla();
        }

        /// Oyunda ve Evim'de 60; menüde / haritada / pano açıkken Orta ve Yüksek kademede de 60, Düşük kademede 30 (pil);
        /// izleyici indirdiyse o seviye boyunca 30. Mobil test 2 (2026-12-21, iPhone 15 Pro): menü ve Ayarlar panosu 30 karede
        /// açılış animasyonlarında takılıyor hissi veriyordu (120 Hz ekranda 30 kare dört yenilemede bir).
        static void KareHizi() => Application.targetFrameRate = evde || (oyunda && !panoAcik && !karIndi) || (!Dusuk && !(oyunda && karIndi)) ? 60 : 30;

        /// Evim (meta ev) açık: etkileşimli 3B ekran, menü sayılmaz (60 kare).
        public static void EvDurumu(bool acik) { evde = acik; KareHizi(); }

        /// İzleyicinin bir basamak düşmesi: Yüksek → Orta (kalıcı) → çizim ölçeği 0,65 (oturum) → 30 kare (seviye boyu). Düşecek yer kalmadıysa false.
        static bool Dus()
        {
            if (Seviye == Kademe.Yuksek)
            {
                Seviye = Kademe.Orta; PlayerPrefs.SetInt(Anahtar, (int)Seviye); PlayerPrefs.Save();
                Uygula(); Log("Yüksek → Orta"); return true;
            }
            if (!OlcekIndi && Seviye != Kademe.Dusuk) { OlcekIndi = true; Uygula(); Log("çizim ölçeği 0,65"); return true; }
            if (!karIndi) { karIndi = true; KareHizi(); Log("30 kare"); return true; }
            return false;
        }

        /// Test göstergesi için kısa durum: kademe harfi (D/O/Y), hedef kare, çizim ölçeği (GEÇİCİ, FpsGostergesi).
        public static string KisaDurum
        {
            get
            {
                var v = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
                return (Seviye == Kademe.Dusuk ? "D" : Seviye == Kademe.Orta ? "O" : "Y") + " " + Application.targetFrameRate
                    + " x" + (v != null ? v.renderScale.ToString("0.00") : "?") + (v != null && v.msaaSampleCount > 1 ? " msaa" + v.msaaSampleCount : "");
            }
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        static void Log(string s) => Debug.Log("Performans izleyici: " + s);

        /// Oyunda kare süresini izler (her kademe). Ölçüm yalnız seviye oynanırken (pano kapalı, zaman akıyor) yapılır;
        /// pano durumu 4 Hz yoklanır. Her düşüşten sonra yeni 3 sn'lik pencere beklenir.
        /// Mobil test 2 (2026-12-21, iPhone 15 Pro "3. bölümde yavaşlık"): tek tük takılma kareleri (ilk kez görünen eşyanın
        /// gölgelendirici/boru hattı hazırlığı, yükleme sonrası) 3 sn'lik ortalamayı 19 ms'nin üstüne itip güçlü telefonu kalıcı
        /// olarak Orta'ya, sonra 0,65 ölçeğe ve 30 kareye indirebiliyordu. Artık 50 ms'yi aşan takılma kareleri ortalamaya girmez,
        /// düşüş için art arda iki ağır pencere gerekir, giriş/pano dönüşü payı 2,5 sn.
        class Izleyici : MonoBehaviour
        {
            float toplam, yokla, bekle, sure; int adet, agir;
            public void Sifirla() { toplam = 0f; adet = 0; sure = 0f; agir = 0; bekle = 2.5f; }
            void Update()
            {
                float dt = Time.unscaledDeltaTime;
                if (oyunda)
                {
                    yokla -= dt;
                    if (yokla <= 0f)
                    {
                        yokla = 0.25f;
                        bool p = PanoSorgu != null && PanoSorgu();
                        if (p != panoAcik) { panoAcik = p; KareHizi(); Sifirla(); }
                    }
                }
                if (!oyunda || panoAcik || Time.timeScale <= 0f) return;
#if UNITY_EDITOR
                if (!UnityEditor.EditorPrefs.GetBool("Yaramaz.PerfIzleyici", false)) return; // editör kare süresi cihazı yansıtmaz: yalnız istenince
#endif
                if (bekle > 0f) { bekle -= dt; return; } // seviye girişi / pano dönüşü takılmaları sayılmaz
                sure += dt;
                if (dt <= 0.05f) { toplam += dt; adet++; } // takılma karesi (tek seferlik hazırlık) sürekli yavaşlık sayılmaz
                if (sure < 3f) return;
                float ort = adet > 0 ? toplam / adet : 0f; toplam = 0f; adet = 0; sure = 0f;
                agir = ort > 0.019f ? agir + 1 : 0;
                if (agir >= 2) { agir = 0; if (Dus()) bekle = 1.5f; }
            }
        }
    }
}
