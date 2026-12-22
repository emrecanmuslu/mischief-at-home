using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Yaramaz
{
    /// <summary>
    /// Cihaz kademesi ve kare hızı (performans denetimi 2026-12-14, paket 1 2026-12-21, eski cihaz işleri A3 6–10 2026-12-22).
    /// İlk açılışta cihaz Düşük / Orta / Yüksek kademeye ayrılır (bellek, çekirdek sayısı ve zayıf GPU listesi), PlayerPrefs'te
    /// saklanır (KademeAyarla ile değiştirilebilir). Eski kurulumlar bir kez zayıf GPU listesine göre yeniden bakılır (yalnız aşağı).
    /// • Yüksek: çizim ölçeği 1,0 ve 2x MSAA; MSAA açıkken kameranın FXAA'sı kapanır (ikisi birden çalışmaz).
    /// • Orta: projenin mevcut ayarları (çizim ölçeği 0,8, FXAA).
    /// • Düşük: ekran (arayüz dahil) kısa kenarı ~720 piksele iner, 3B çizim ~0,65 yerel çözünürlük, gölge 8 m / 512, Bloom kapalı
    ///   (gündüz ve gece), kumlanma ve balık gözü kapalı, her yerde 30 kare.
    /// İzleyici (her kademe): oyunda iki ardışık 3 sn'lik pencere ağır gelirse bir basamak iner; inilen basamak KALICIDIR
    /// (sonraki açılışta oradan başlar): Yüksek → Orta → Orta + ölçek 0,65 → Orta + oyunda 30 kare → Düşük → Düşük + gölge
    /// 5 m / 256 → Düşük + gölge kapalı → Düşük + 3B ölçeği ×0,8. Ayarlar URP varlığının çalışma anı kopyasına yazılır; proje
    /// varlığı değişmez (editörde oyun bitince asıl varlık geri konur). Yeni kopya kurulunca eskisi yok edilir.
    /// </summary>
    public static class Performans
    {
        public enum Kademe { Dusuk = 0, Orta = 1, Yuksek = 2 }
        const string Anahtar = "perf.kademe", BasamakAnahtar = "perf.basamak", OlcumAnahtar = "perf.olcum", EkranYokAnahtar = "perf.ekranKucultmeYok";
        /// Ölçüm sürümü: 2 = zayıf GPU listesi (2026-12-22). Daha eski kayıtlı kademe bir kez listeye göre (yalnız aşağı) düzeltilir.
        const int OlcumSurumu = 2;
        /// Düşük kademede ekranın kısa kenarı (piksel); arayüz dahil her şey bu çözünürlükte çizilir, sistem büyütür.
        const int HedefKisaKenar = 720;

        public static Kademe Seviye { get; private set; } = Kademe.Orta;
        public static bool Dusuk => Seviye == Kademe.Dusuk;
        /// Kademe içindeki kalıcı basamak (izleyici indirdi). Orta: 1 = ölçek 0,65, 2 = + oyunda 30 kare.
        /// Düşük: 1 = gölge 5 m / 256, 2 = gölge kapalı, 3 = 3B ölçeği ×0,8. Yüksek: hep 0.
        public static int Basamak { get; private set; }
        /// Kare süresi yüzünden Orta kademede çizim ölçeği 0,65'e indirildi (kalıcı).
        public static bool OlcekIndi => Seviye == Kademe.Orta && Basamak >= 1;
        /// Kademe ya da basamak değişti (kumlanma/balık gözü gibi kademeye bağlı süsler yeniden kurulsun).
        public static event System.Action KademeDegisti;

        static RenderPipelineAsset asilVarlik; static UniversalRenderPipelineAsset kopya; static bool degisti;
        static bool oyunda, evde, panoAcik; static Izleyici izleyici;
        static UniversalAdditionalCameraData anaKamera;
        static Volume bloomHacmi;
        // ekran küçültme: yerel (açılıştaki) ekran boyu ve yoğunluğu; ekranKucuk: Düşük kademede ~720'ye indirildi
        static int yerelGen, yerelYuk; static float yerelDpi; static bool ekranKucuk; static int ekranHata;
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
            yerelGen = Screen.width; yerelYuk = Screen.height; yerelDpi = Screen.dpi;
            int kayit = PlayerPrefs.GetInt(Anahtar, -1);
            if (kayit < 0 || kayit > 2) { Seviye = Olc(); Basamak = 0; }
            else
            {
                Seviye = (Kademe)kayit;
                Basamak = Mathf.Clamp(PlayerPrefs.GetInt(BasamakAnahtar, 0), 0, EnCokBasamak(Seviye));
                // eski kurulum: kademe yalnız belleğe göre seçilmişti; zayıf GPU'lu cihaz bir kez Düşük'e alınır (yukarı çıkarılmaz)
                if (PlayerPrefs.GetInt(OlcumAnahtar, 1) < OlcumSurumu && Seviye != Kademe.Dusuk && ZayifGpu(SystemInfo.graphicsDeviceName))
                { Seviye = Kademe.Dusuk; Basamak = 0; }
            }
            PlayerPrefs.SetInt(Anahtar, (int)Seviye); PlayerPrefs.SetInt(BasamakAnahtar, Basamak); PlayerPrefs.SetInt(OlcumAnahtar, OlcumSurumu);
            PlayerPrefs.Save();
            Uygula();
        }

        /// Cihazı ölçer (ilk açılışta): az bellek, az çekirdek, eski GLES belleği ya da zayıf GPU → Düşük.
        static Kademe Olc()
        {
            int bellek = SystemInfo.systemMemorySize;
            if (bellek < 3500 || SystemInfo.processorCount <= 4
                || (SystemInfo.graphicsDeviceType == GraphicsDeviceType.OpenGLES3 && SystemInfo.graphicsMemorySize < 1024)
                || ZayifGpu(SystemInfo.graphicsDeviceName))
                return Kademe.Dusuk;
            return bellek < 6000 ? Kademe.Orta : Kademe.Yuksek;
        }

        /// Zayıf GPU listesi (eski cihaz analizi 2026-12-22): 4 GB belleği olup GPU'su 1080p'de 60 kareyi tutamayan Android sınıfı.
        /// Mali-G31/G51/G52/G310/G71, en çok 3 çekirdekli Mali-G57/G72 (çekirdek yazmıyorsa zayıf sayılır), Mali-T/4xx,
        /// Adreno 620 altı ve 700–709, PowerVR Rogue/GE8xxx/BXM/SGX. iPhone'lar (Apple GPU) listede yok: bellek/çekirdek ölçüsü yeter.
        static bool ZayifGpu(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return false;
            ad = ad.ToUpperInvariant();
            if (ad.Contains("ROGUE") || ad.Contains("GE8") || ad.Contains("BXM") || ad.Contains("SGX")
                || ad.Contains("MALI-T") || ad.Contains("MALI-4")) return true;
            int adreno = SayiSonra(ad, "ADRENO");
            if (adreno > 0) return adreno < 620 || (adreno >= 700 && adreno < 710);
            if (Model(ad, "MALI-G31") || Model(ad, "MALI-G51") || Model(ad, "MALI-G52") || Model(ad, "MALI-G310") || Model(ad, "MALI-G71")) return true;
            if (Model(ad, "MALI-G57") || Model(ad, "MALI-G72"))
            {
                int c = Mathf.Max(SayiSonra(ad, " MC"), SayiSonra(ad, " MP"));
                return c <= 3; // MC2 / MP3 zayıf; 0 = yazmıyor
            }
            return false;
        }

        /// ad içinde model adı geçiyor ve hemen ardından rakam gelmiyor mu (G51 ≠ G510).
        static bool Model(string ad, string model)
        {
            int i = ad.IndexOf(model, System.StringComparison.Ordinal);
            if (i < 0) return false;
            int s = i + model.Length;
            return s >= ad.Length || !char.IsDigit(ad[s]);
        }

        /// ad içinde onek'ten sonra (araya rakam olmayan en çok 8 karakter girebilir) gelen ilk sayı; yoksa 0.
        static int SayiSonra(string ad, string onek)
        {
            int i = ad.IndexOf(onek, System.StringComparison.Ordinal);
            if (i < 0) return 0;
            int s = i + onek.Length, bas = s;
            while (s < ad.Length && !char.IsDigit(ad[s]) && s - bas < 8) s++;
            int n = 0, adet = 0;
            while (s < ad.Length && char.IsDigit(ad[s]) && adet < 5) { n = n * 10 + (ad[s] - '0'); s++; adet++; }
            return n;
        }

        static int EnCokBasamak(Kademe k) => k == Kademe.Orta ? 2 : k == Kademe.Dusuk ? 3 : 0;

        /// Kademeyi elle değiştirir (sonraki açılışlarda da geçerli; izleyici basamağı sıfırlanır).
        public static void KademeAyarla(Kademe k) => Kaydet(k, 0);

        static void Kaydet(Kademe k, int basamak)
        {
            Seviye = k; Basamak = Mathf.Clamp(basamak, 0, EnCokBasamak(k));
            PlayerPrefs.SetInt(Anahtar, (int)Seviye); PlayerPrefs.SetInt(BasamakAnahtar, Basamak); PlayerPrefs.Save();
            Uygula();
        }

        /// Dünya (ana) kamerası: MSAA açıkken FXAA kapatılır, değilse FXAA (OyunAkisi açılışta kaydeder).
        public static void KameraKaydet(Camera c)
        {
            anaKamera = c != null ? c.GetComponent<UniversalAdditionalCameraData>() : null;
            KenarYumusat();
            BloomAyarla();
        }

        static void Uygula()
        {
            EkranAyarla();
            if (asilVarlik == null) asilVarlik = QualitySettings.renderPipeline != null ? QualitySettings.renderPipeline : GraphicsSettings.defaultRenderPipeline;
            var asil = asilVarlik as UniversalRenderPipelineAsset;
            var eski = kopya;
            if ((Seviye == Kademe.Orta && Basamak == 0) || asil == null)
            {
                if (degisti) { QualitySettings.renderPipeline = asilVarlik; degisti = false; }
                kopya = null;
            }
            else
            {
                kopya = Object.Instantiate(asil); kopya.name = asil.name + "_Calisma";
                if (Seviye == Kademe.Dusuk)
                {
                    kopya.renderScale = DusukOlcek() * (Basamak >= 3 ? 0.8f : 1f);
                    kopya.shadowDistance = Basamak >= 2 ? 0f : Basamak >= 1 ? 5f : 8f; // 0: hiçbir kamera gölge çizmez (URP maxShadowDistance 0)
                    kopya.mainLightShadowmapResolution = Basamak >= 1 ? 256 : 512;
                    kopya.msaaSampleCount = 1;
                }
                else if (Seviye == Kademe.Yuksek)
                {
                    kopya.renderScale = Mathf.Max(1f, asil.renderScale);
                    kopya.msaaSampleCount = Mathf.Max(2, asil.msaaSampleCount);
                }
                else { kopya.renderScale = Mathf.Min(asil.renderScale, 0.65f); kopya.msaaSampleCount = 1; } // Orta + basamak ≥ 1
                QualitySettings.renderPipeline = kopya; degisti = true;
#if UNITY_EDITOR
                Application.quitting -= Geri; Application.quitting += Geri; // editörde oyun bitince proje ayarı asıl varlığa döner
#endif
            }
            if (eski != null && eski != kopya) Object.Destroy(eski); // önceki çalışma kopyası birikmesin
            KenarYumusat();
            BloomAyarla();
            KareHizi();
            if (izleyici == null)
            {
                var go = new GameObject("PerformansIzleyici") { hideFlags = HideFlags.HideAndDontSave };
                Object.DontDestroyOnLoad(go);
                izleyici = go.AddComponent<Izleyici>();
            }
            KademeDegisti?.Invoke();
        }

        /// Düşük kademede 3B çizim ölçeği: yerel çözünürlüğün ~0,65'i. Ekran 720'ye indiyse ölçek buna göre büyür
        /// (1080 genişlikte ekran 720 → 3B 1,0 = 720 piksel; eskisiyle aynı yük, arayüz ucuzlar); 0,9 üstü 1'e yuvarlanır (bulanık yeniden örnekleme yok).
        static float DusukOlcek()
        {
            if (!ekranKucuk) return 0.65f;
            int kisa = Mathf.Min(yerelGen, yerelYuk);
            float o = Mathf.Clamp(0.65f * kisa / HedefKisaKenar, 0.5f, 1f);
            return o > 0.9f ? 1f : o;
        }

        /// Düşük kademede ekranın (arayüz dahil) kısa kenarı ~720 piksele indirilir (eski cihaz analizi: arayüz doğal çözünürlükte
        /// çiziliyordu, harita/menüde GPU doluluk sınırı). Yalnız mobil oyuncu derlemesinde; editörde ve masaüstünde hiçbir şey yapmaz.
        /// Dokunma konumları küçük ekranın piksellerinden gelmezse (cihaz/sürüm farkı) izleyici bunu yakalar, küçültmeyi kalıcı kapatır.
        static void EkranAyarla()
        {
#if !UNITY_EDITOR
            if (!Application.isMobilePlatform || yerelGen <= 0 || yerelYuk <= 0) return;
            int kisa = Mathf.Min(yerelGen, yerelYuk);
            bool kucult = Dusuk && kisa > HedefKisaKenar + 40 && PlayerPrefs.GetInt(EkranYokAnahtar, 0) == 0;
            if (kucult == ekranKucuk) return;
            ekranKucuk = kucult; ekranHata = 0;
            float k = kucult ? (float)HedefKisaKenar / kisa : 1f;
            Screen.SetResolution(Mathf.RoundToInt(yerelGen * k), Mathf.RoundToInt(yerelYuk * k), Screen.fullScreen); // kare sonunda uygulanır
#endif
        }

        /// Ekran küçükken dokunma konumu küçük ekranın dışına taşıyorsa (konumlar yerel piksellerle geliyor) küçültme kalıcı kapanır.
        /// Yalnız küçültme açıkken ve parmak basılıyken bakılır (izleyicinin Update'inde, ek Update yok).
        static void EkranDenetle()
        {
            var p = Pointer.current; if (p == null || !p.press.isPressed) return;
            var v = p.position.ReadValue();
            if (v.x <= Screen.width * 1.05f && v.y <= Screen.height * 1.05f) return;
            if (++ekranHata < 3) return; // geçiş karesindeki tek tük konum sayılmaz
            PlayerPrefs.SetInt(EkranYokAnahtar, 1); PlayerPrefs.Save();
            Debug.LogWarning("Performans: dokunma konumu küçültülmüş ekranın dışında, ekran küçültme kapatıldı");
            Uygula();
        }

        /// Dokunma eşikleri için piksel yoğunluğu: ekran küçültüldüyse açılıştaki gerçek yoğunluk ölçeklenir (Screen.dpi fiziksel kalır).
        /// Bilinmiyorsa 160.
        public static float Dpi
        {
            get
            {
                float d = ekranKucuk && yerelDpi > 1f ? yerelDpi * Screen.width / Mathf.Max(1f, yerelGen) : Screen.dpi;
                return d > 1f ? d : 160f;
            }
        }

        /// Güvenli alanın ekran oranı (0..1). Ekran küçültüldüyse ve güvenli alan yerel piksellerle geliyorsa yerel boya bölünür.
        public static Rect GuvenliOran()
        {
            var g = Screen.safeArea; float w = Screen.width, h = Screen.height;
            if (ekranKucuk && (g.xMax > w + 1f || g.yMax > h + 1f)) { w = yerelGen; h = yerelYuk; }
            if (w <= 0f || h <= 0f) return new Rect(0f, 0f, 1f, 1f);
            return new Rect(g.x / w, g.y / h, g.width / w, g.height / h);
        }

        /// FXAA ile MSAA çakışmasın: MSAA açık kademede kamera kenar yumuşatması kapalı, öbürlerinde FXAA.
        static void KenarYumusat()
        {
            if (anaKamera == null) return;
            var v = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
            bool msaa = v != null && v.msaaSampleCount > 1;
            anaKamera.antialiasing = msaa ? AntialiasingMode.None : AntialiasingMode.FastApproximateAntialiasing;
        }

        /// Düşük kademede Bloom kapalı (gündüz sahne profili ve gece görüşü dahil): en yüksek öncelikli küresel hacim Bloom
        /// yoğunluğunu 0'a çeker (URP 0 yoğunlukta Bloom geçişini hiç çalıştırmaz). Sahne/profil varlıklarına dokunulmaz.
        /// Hacim sahne kurulduktan sonra (ana kamera kaydı) ilk kez gerektiğinde kurulur.
        static void BloomAyarla()
        {
            bool kapat = Dusuk;
            if (bloomHacmi == null)
            {
                if (!kapat || anaKamera == null) return;
                var go = new GameObject("PerformansHacmi");
                Object.DontDestroyOnLoad(go);
                bloomHacmi = go.AddComponent<Volume>(); bloomHacmi.isGlobal = true; bloomHacmi.priority = 100f; bloomHacmi.weight = 1f;
                var p = ScriptableObject.CreateInstance<VolumeProfile>(); p.name = "PerformansBloomKapali";
                var b = p.Add<Bloom>(); b.intensity.Override(0f);
                bloomHacmi.profile = p;
            }
            bloomHacmi.enabled = kapat;
        }

#if UNITY_EDITOR
        static void Geri()
        {
            if (degisti) { QualitySettings.renderPipeline = asilVarlik; degisti = false; }
            asilVarlik = null; kopya = null; izleyici = null; oyunda = evde = panoAcik = false; anaKamera = null; PanoSorgu = null;
            bloomHacmi = null; ekranKucuk = false; ekranHata = 0; KademeDegisti = null;
        }
#endif

        /// Menü ↔ seviye geçişinde çağrılır (OyunAkisi.MenuGoster).
        public static void OyunDurumu(bool seviyede)
        {
            oyunda = seviyede; panoAcik = false;
            KareHizi();
            if (izleyici != null) izleyici.Sifirla();
        }

        /// Kare hızı: Düşük kademede her yerde 30 (eski cihaz: ısınma ve pil, 2026-12-22); Orta ve Yüksek'te 60
        /// (mobil test 2, 2026-12-21, iPhone 15 Pro: menü 30 karede takılıyor hissi veriyordu), izleyici Orta'yı 2. basamağa
        /// indirdiyse oyunda 30 (Evim ve menü 60 kalır).
        static void KareHizi() => Application.targetFrameRate = Dusuk || (oyunda && !evde && Seviye == Kademe.Orta && Basamak >= 2) ? 30 : 60;

        /// Evim (meta ev) açık: etkileşimli 3B ekran, menü sayılmaz.
        public static void EvDurumu(bool acik) { evde = acik; KareHizi(); }

        /// İzleyicinin bir basamak düşmesi (kalıcı). Düşecek yer kalmadıysa false.
        static bool Dus()
        {
            if (Seviye == Kademe.Yuksek) { Kaydet(Kademe.Orta, 0); Log("Yüksek → Orta"); return true; }
            if (Basamak < EnCokBasamak(Seviye)) { Kaydet(Seviye, Basamak + 1); Log(Seviye + " basamak " + Basamak); return true; }
            if (Seviye == Kademe.Orta) { Kaydet(Kademe.Dusuk, 0); Log("Orta → Düşük"); return true; }
            return false;
        }

        /// Test göstergesi için kısa durum: kademe harfi + basamak (D/O/Y), hedef kare, çizim ölçeği, küçültülmüş ekran genişliği (GEÇİCİ, FpsGostergesi).
        public static string KisaDurum
        {
            get
            {
                var v = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;
                return (Seviye == Kademe.Dusuk ? "D" : Seviye == Kademe.Orta ? "O" : "Y") + (Basamak > 0 ? Basamak.ToString() : "") + " " + Application.targetFrameRate
                    + " x" + (v != null ? v.renderScale.ToString("0.00") : "?") + (v != null && v.msaaSampleCount > 1 ? " msaa" + v.msaaSampleCount : "")
                    + (ekranKucuk ? " " + Screen.width + "p" : "");
            }
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        static void Log(string s) => Debug.Log("Performans izleyici: " + s);

        /// Oyunda kare süresini izler (her kademe). Ölçüm yalnız seviye oynanırken (pano kapalı, zaman akıyor) yapılır;
        /// pano durumu 4 Hz yoklanır. Her düşüşten sonra yeni 3 sn'lik pencere beklenir.
        /// Mobil test 2 (2026-12-21, iPhone 15 Pro "3. bölümde yavaşlık"): tek tük takılma kareleri (ilk kez görünen eşyanın
        /// gölgelendirici/boru hattı hazırlığı, yükleme sonrası) 3 sn'lik ortalamayı eşiğin üstüne itip güçlü telefonu indirebiliyordu:
        /// 50 ms'yi aşan kareler ortalamaya girmez, düşüş için art arda iki ağır pencere gerekir, giriş/pano dönüşü payı 2,5 sn.
        /// Eski cihaz analizi (2026-12-22): 50 ms'yi aşan kareler hiç sayılmadığı için sürekli 20 karenin altındaki cihaz hiç
        /// düşmüyordu. Artık pencerenin yarısından çoğu 50 ms'yi aşan karelerse pencere ağırdır. Eşik hedef kareye göre:
        /// 60 karede 19 ms, 30 karede 38 ms.
        class Izleyici : MonoBehaviour
        {
            float toplam, yokla, bekle, sure; int adet, uzun, agir;
            public void Sifirla() { toplam = 0f; adet = 0; uzun = 0; sure = 0f; agir = 0; bekle = 2.5f; }
            void Update()
            {
                if (ekranKucuk) EkranDenetle();
                float dt = Time.unscaledDeltaTime;
                if (oyunda)
                {
                    yokla -= dt;
                    if (yokla <= 0f)
                    {
                        yokla = 0.25f;
                        bool p = PanoSorgu != null && PanoSorgu();
                        if (p != panoAcik) { panoAcik = p; Sifirla(); }
                    }
                }
                if (!oyunda || panoAcik || Time.timeScale <= 0f) return;
#if UNITY_EDITOR
                if (!UnityEditor.EditorPrefs.GetBool("Yaramaz.PerfIzleyici", false)) return; // editör kare süresi cihazı yansıtmaz: yalnız istenince
#endif
                if (bekle > 0f) { bekle -= dt; return; } // seviye girişi / pano dönüşü takılmaları sayılmaz
                sure += dt;
                if (dt <= 0.05f) { toplam += dt; adet++; } // takılma karesi (tek seferlik hazırlık) ortalamaya girmez...
                else uzun++;                               // ...ama sayılır: çoğunluktaysa cihaz sürekli yavaştır
                if (sure < 3f) return;
                int hedef = Application.targetFrameRate > 0 ? Application.targetFrameRate : 60;
                bool agirPencere = uzun > adet || (adet > 0 && toplam / adet > 1.14f / hedef);
                toplam = 0f; adet = 0; uzun = 0; sure = 0f;
                agir = agirPencere ? agir + 1 : 0;
                if (agir >= 2) { agir = 0; if (Dus()) bekle = 1.5f; }
            }
        }
    }
}
