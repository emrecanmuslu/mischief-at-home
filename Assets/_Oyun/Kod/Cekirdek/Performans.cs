using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Yaramaz
{
    /// <summary>
    /// Cihaz kademesi ve kare hızı (performans denetimi 2026-12-14, paket 1 2026-12-21, eski cihaz işleri A3 6–10 2026-12-22).
    /// Her açılışta cihazın TABAN kademesi ölçülür (bellek, çekirdek sayısı, zayıf GPU listesi; aynı cihazda hep aynı sonuç):
    /// otomatik hiçbir şey tabanın üstüne çıkmaz, GPU listesinin "Düşük" kararı böylece kalıcıdır. KademeAyarla elle taban koyar.
    /// • Yüksek: çizim ölçeği 1,0 ve 2x MSAA; MSAA açıkken kameranın FXAA'sı kapanır (ikisi birden çalışmaz).
    /// • Orta: projenin mevcut ayarları (çizim ölçeği 0,8, FXAA).
    /// • Düşük: ekran (arayüz dahil) kısa kenarı ~720 piksele iner (oyun içi inişte sonraki pano/yükleme anında; 3B ölçeği gerçek
    ///   ekran boyuna göre), 3B çizim ~0,65 yerel çözünürlük, gölge 8 m / 512, Bloom kapalı
    ///   (gündüz ve gece), kumlanma ve balık gözü kapalı, her yerde 30 kare.
    /// İzleyici (her kademe): oyunda iki ardışık 3 sn'lik pencere ağır gelirse bir basamak iner: Yüksek → Orta → Orta + ölçek 0,65
    /// → Orta + oyunda 30 kare → Düşük → Düşük + gölge 5 m / 256 → Düşük + gölge kapalı → Düşük + 3B ölçeği ×0,8 (merdiven sırası 0–7).
    /// Isınma koruması (2026-12-22): oturum içindeki iniş yalnız o oturumda geçerlidir; aynı (ya da daha derin) basamağa son 10 açılış
    /// içindeki AYRI bir oturumda da inilmişse kalıcı olur. Kalıcı inmiş cihaz her 5 açılışta bir basamak yukarı denenir (gerekirse
    /// izleyici yeniden indirir; önceki iniş hatırlandığı için o iniş hemen kalıcı olur). Ayarlar URP varlığının çalışma anı kopyasına yazılır; proje
    /// varlığı değişmez (editörde oyun bitince asıl varlık geri konur). Yeni kopya kurulunca eskisi yok edilir.
    /// </summary>
    public static class Performans
    {
        public enum Kademe { Dusuk = 0, Orta = 1, Yuksek = 2 }
        // perf.kademe + perf.basamak: KALICI merdiven yeri (eski sürümlerle aynı anahtarlar). perf.oturum: açılış sayacı.
        // perf.inisSira / perf.inisOturum: son oturumlarda inilen en derin merdiven sırası ve o oturum. perf.deneme: son yukarı deneme.
        // perf.elle: KademeAyarla'nın koyduğu taban (-1 yok).
        const string Anahtar = "perf.kademe", BasamakAnahtar = "perf.basamak", EkranYokAnahtar = "perf.ekranKucultmeYok",
            OturumAnahtar = "perf.oturum", InisSiraAnahtar = "perf.inisSira", InisOturumAnahtar = "perf.inisOturum",
            DenemeAnahtar = "perf.deneme", ElleAnahtar = "perf.elle";
        /// Merdivenin en alt sırası (Düşük + 3B ölçeği ×0,8).
        const int EnAltSira = 7;
        /// İki inişin "ayrı oturum" sayılacağı en uzak açılış farkı; kalıcı inmiş cihazın yukarı denenme aralığı.
        const int InisHafiza = 10, DenemeAraligi = 5;
        /// Düşük kademede ekranın kısa kenarı (piksel); arayüz dahil her şey bu çözünürlükte çizilir, sistem büyütür.
        const int HedefKisaKenar = 720;

        public static Kademe Seviye { get; private set; } = Kademe.Orta;
        public static bool Dusuk => Seviye == Kademe.Dusuk;
        /// Kademe içindeki basamak (izleyici indirdi). Orta: 1 = ölçek 0,65, 2 = + oyunda 30 kare.
        /// Düşük: 1 = gölge 5 m / 256, 2 = gölge kapalı, 3 = 3B ölçeği ×0,8. Yüksek: hep 0.
        public static int Basamak { get; private set; }
        // merdiven sırası: etkin (bu oturum), kalici (kayıtlı), taban (cihaz ölçüsü / elle; otomatik yukarı sınır)
        static int etkin, kalici, taban, oturum, oncekiInis = -1, buOturumDerin = -1;
        /// Kare süresi yüzünden Orta kademede çizim ölçeği 0,65'e indirildi.
        public static bool OlcekIndi => Seviye == Kademe.Orta && Basamak >= 1;
        /// Kademe ya da basamak değişti (kumlanma/balık gözü gibi kademeye bağlı süsler yeniden kurulsun).
        public static event System.Action KademeDegisti;

        static RenderPipelineAsset asilVarlik; static UniversalRenderPipelineAsset kopya; static bool degisti;
        static bool oyunda, evde, panoAcik; static Izleyici izleyici;
        static UniversalAdditionalCameraData anaKamera;
        static Volume bloomHacmi;
        // ekran küçültme: yerel (açılıştaki) ekran boyu ve yoğunluğu; ekranKucuk: Düşük kademede ~720'ye indirilmesi istendi
        // (SetResolution çağrıldı; gerçekten küçüldüğü Screen.width'ten okunur, O3). ekranBekliyor: oyun içi inişte küçültme
        // sonraki pano/yükleme anına ertelendi (O1: sürükleme ortasında çözünürlük değişmez).
        static int yerelGen, yerelYuk; static float yerelDpi; static bool ekranKucuk, ekranBekliyor;
        // dokunma denetimi (O1): ekranHata bu basıştaki ardışık taşan kare, tasanBasis taşan AYRI basış sayısı (2 olunca kalıcı kapanır);
        // ekranYoksay: SetResolution anında basılı olan dokunuş (eski piksellerde kalır) bırakılana dek sayılmaz
        static int ekranHata, tasanBasis, ekranKare, ekranYeniden; static bool ekranYoksay, basisTasti;
        static float ekranZaman; static int sonGen, sonYuk;
        /// Oyun içi panoların açık olup olmadığını söyler (OyunAkisi kaydeder; izleyici seyrek sorar).
        public static System.Func<bool> PanoSorgu;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Baslat()
        {
#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
            // sürümde geliştirici günlükleri (Debug.Log) yazılmaz; uyarı ve hatalar kalır. Uyarılar yığın izi olmadan yazılır
            // (D5, 2026-12-22: Log zaten süzülüyordu, asıl yük uyarılardaydı: GC + CPU)
            Debug.unityLogger.filterLogType = LogType.Warning;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.None);
            // TMP uyarıları sürümde kapalı (D5): CJK dil fontu henüz inmemişken her metin kurulumunda eksik harf başına uyarı + dize
            // üretiyordu. Yalnız çalışma anındaki ayar nesnesine yazılır (TMP Settings varlığı değişmez); özellik salt okunur
            // olduğu için seri hâle getirilmiş alan JsonUtility ile yazılır.
            var tmp = TMPro.TMP_Settings.instance;
            if (tmp != null) JsonUtility.FromJsonOverwrite("{\"m_warningsDisabled\":true}", tmp);
#endif
            yerelGen = Screen.width; yerelYuk = Screen.height; yerelDpi = Screen.dpi; sonGen = yerelGen; sonYuk = yerelYuk;
            oturum = PlayerPrefs.GetInt(OturumAnahtar, 0) + 1; PlayerPrefs.SetInt(OturumAnahtar, oturum);
            int elle = PlayerPrefs.GetInt(ElleAnahtar, -1);
            taban = elle >= 0 ? Mathf.Clamp(elle, 0, EnAltSira) : Sira(Olc(), 0); // GPU listesi Düşük dediyse taban 4: hiç yukarı çıkılmaz
            int kayit = PlayerPrefs.GetInt(Anahtar, -1);
            kalici = kayit >= 0 && kayit <= 2 ? Sira((Kademe)kayit, PlayerPrefs.GetInt(BasamakAnahtar, 0)) : taban;
            kalici = Mathf.Max(kalici, taban);
            // son 10 açılış içindeki başka bir oturumun inişi hatırlanır (iki ayrı oturum kuralı)
            int inisOturum = PlayerPrefs.GetInt(InisOturumAnahtar, 0);
            oncekiInis = oturum - inisOturum <= InisHafiza ? PlayerPrefs.GetInt(InisSiraAnahtar, -1) : -1;
            if (oncekiInis < 0) PlayerPrefs.DeleteKey(InisSiraAnahtar);
            // kalıcı inmiş cihaz ~5 açılışta bir basamak yukarı denenir (ısınma geçtiyse geri kazanır; değilse izleyici yeniden indirir)
            if (kalici > taban && oturum - PlayerPrefs.GetInt(DenemeAnahtar, 0) >= DenemeAraligi)
            { kalici--; PlayerPrefs.SetInt(DenemeAnahtar, oturum); }
            buOturumDerin = -1;
            KaliciYaz();
            SiraAyarla(kalici);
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

        /// Merdiven sırası: Yüksek 0, Orta 1–3, Düşük 4–7.
        static int Sira(Kademe k, int basamak)
        {
            int b = Mathf.Clamp(basamak, 0, EnCokBasamak(k));
            return k == Kademe.Yuksek ? 0 : k == Kademe.Orta ? 1 + b : 4 + b;
        }

        static void SiraAyarla(int sira)
        {
            etkin = Mathf.Clamp(sira, 0, EnAltSira);
            if (etkin == 0) { Seviye = Kademe.Yuksek; Basamak = 0; }
            else if (etkin <= 3) { Seviye = Kademe.Orta; Basamak = etkin - 1; }
            else { Seviye = Kademe.Dusuk; Basamak = etkin - 4; }
        }

        static void KaliciYaz()
        {
            int k = kalici; Kademe kd = k == 0 ? Kademe.Yuksek : k <= 3 ? Kademe.Orta : Kademe.Dusuk;
            int b = kd == Kademe.Orta ? k - 1 : kd == Kademe.Dusuk ? k - 4 : 0;
            PlayerPrefs.SetInt(Anahtar, (int)kd); PlayerPrefs.SetInt(BasamakAnahtar, b); PlayerPrefs.Save();
        }

        /// Kademeyi elle değiştirir: sonraki açılışlarda da geçerli, otomatik yukarı deneme bu kademenin üstüne çıkmaz.
        public static void KademeAyarla(Kademe k)
        {
            taban = kalici = Sira(k, 0); PlayerPrefs.SetInt(ElleAnahtar, taban);
            PlayerPrefs.DeleteKey(InisSiraAnahtar); oncekiInis = buOturumDerin = -1;
            KaliciYaz();
            SiraAyarla(kalici); Uygula();
        }

        /// Dünya (ana) kamerası: MSAA açıkken FXAA kapatılır, değilse FXAA (OyunAkisi açılışta kaydeder).
        public static void KameraKaydet(Camera c)
        {
            anaKamera = c != null ? c.GetComponent<UniversalAdditionalCameraData>() : null;
            KenarYumusat();
            BloomAyarla();
        }

        /// ekranErtele: oyun içi iniş (izleyici): ekran küçültme sonraki pano/yükleme anına ertelenir (O1).
        static void Uygula(bool ekranErtele = false)
        {
            EkranAyarla(ekranErtele);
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
                    kopya.renderScale = DusukOlcekBasamakli();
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
        /// O3 (2026-12-22): bayrağa değil GERÇEK ekran boyuna bakılır: küçültme uygulanmadıysa ya da sonradan geri alındıysa
        /// (arka plandan dönüş, çoklu pencere) ölçek 0,65'te kalır; ekran boyu değişince izleyici ölçeği yeniden hesaplar (OlcekGuncelle).
        static float DusukOlcek()
        {
            if (!Application.isMobilePlatform) return 0.65f; // editör/masaüstü: küçültme yok, pencere boyu ölçeği oynatmasın
            int yerel = Mathf.Min(yerelGen, yerelYuk), simdi = Mathf.Min(Screen.width, Screen.height);
            if (yerel <= 0 || simdi <= 0) return 0.65f;
            float o = Mathf.Clamp(0.65f * yerel / simdi, 0.5f, 1f);
            return o > 0.9f ? 1f : o;
        }

        static float DusukOlcekBasamakli() => DusukOlcek() * (Basamak >= 3 ? 0.8f : 1f);

        /// Düşük kademede ekranın (arayüz dahil) kısa kenarı ~720 piksele indirilir (eski cihaz analizi: arayüz doğal çözünürlükte
        /// çiziliyordu, harita/menüde GPU doluluk sınırı). Yalnız mobil oyuncu derlemesinde; editörde ve masaüstünde hiçbir şey yapmaz.
        /// Dokunma konumları küçük ekranın piksellerinden gelmezse (cihaz/sürüm farkı) izleyici bunu yakalar, küçültmeyi kalıcı kapatır.
        /// ertele (O1, oyun içi iniş): küçültme hemen yapılmaz, sonraki pano/yükleme/menü anında (izleyici yoklaması) uygulanır.
        static void EkranAyarla(bool ertele = false)
        {
#if !UNITY_EDITOR
            if (!Application.isMobilePlatform || yerelGen <= 0 || yerelYuk <= 0) return;
            int kisa = Mathf.Min(yerelGen, yerelYuk);
            bool kucult = Dusuk && kisa > HedefKisaKenar + 40 && PlayerPrefs.GetInt(EkranYokAnahtar, 0) == 0;
            if (kucult == ekranKucuk) { ekranBekliyor = false; return; }
            if (ertele && kucult) { ekranBekliyor = true; return; }
            ekranBekliyor = false;
            ekranKucuk = kucult; ekranHata = 0; tasanBasis = 0; basisTasti = false; ekranYeniden = 0;
            CozunurlukUygula();
#endif
        }

        /// Ekranı istenen boya getirir (ekranKucuk: kısa kenar ~720, değilse yerel). O an basılı olan dokunuş denetimden çıkar (O1).
        static void CozunurlukUygula()
        {
            int kisa = Mathf.Min(yerelGen, yerelYuk);
            float k = ekranKucuk ? (float)HedefKisaKenar / kisa : 1f;
            var p = Pointer.current;
            ekranYoksay = p != null && p.press.isPressed; // bu basışın konumu eski piksellerde kalabilir: bırakılana dek sayılmaz
            ekranKare = Time.frameCount; ekranZaman = Time.unscaledTime;
            Screen.SetResolution(Mathf.RoundToInt(yerelGen * k), Mathf.RoundToInt(yerelYuk * k), Screen.fullScreen); // kare sonunda uygulanır
        }

        /// Ekran küçükken dokunma konumu küçük ekranın dışına taşıyorsa (konumlar yerel piksellerle geliyor) küçültme kalıcı kapanır.
        /// Yalnız küçültme açıkken ve parmak basılıyken bakılır (izleyicinin Update'inde, ek Update yok).
        /// O1 (2026-12-22): SetResolution anında basılı olan dokunuş sayılmaz (hareketsiz parmak yeni olay üretmez, konumu eski
        /// piksellerde kalır); çözünürlük değişiminden sonraki 2 kare de sayılmaz. Bir basış ancak 3 ardışık karede taşarsa "taşan"
        /// sayılır; kalıcı kapatma için en az 2 AYRI taşan basış gerekir.
        static void EkranDenetle()
        {
            var p = Pointer.current;
            if (p == null || !p.press.isPressed) { ekranYoksay = false; basisTasti = false; ekranHata = 0; return; } // basış bitti
            if (ekranYoksay || basisTasti || Time.frameCount <= ekranKare + 2) return;
            var v = p.position.ReadValue();
            if (v.x <= Screen.width * 1.05f && v.y <= Screen.height * 1.05f) { ekranHata = 0; return; }
            if (++ekranHata < 3) return; // geçiş karesindeki tek tük konum sayılmaz
            basisTasti = true; ekranHata = 0;
            if (++tasanBasis < 2) return; // tek basış yetmez: ikinci ayrı basışta da taşarsa
            PlayerPrefs.SetInt(EkranYokAnahtar, 1); PlayerPrefs.Save();
            Debug.LogWarning("Performans: dokunma konumu küçültülmüş ekranın dışında, ekran küçültme kalıcı kapatıldı");
            Uygula();
        }

        /// Oyun oynanmıyor mu (menü, pano, yükleme, durmuş zaman): çözünürlük ancak böyle bir anda değişir (sürükleme ortasında değil, O1).
        static bool EkranDegisebilir()
        {
            if (!oyunda) return true;
            return panoAcik || Time.timeScale <= 0f || (PanoSorgu != null && PanoSorgu());
        }

        /// İzleyicinin 4 Hz yoklaması (her durumda): ertelenen küçültmeyi uygun anda yapar; ekran boyu değiştiyse 3B ölçeğini yeniden
        /// hesaplar (O3); küçültme istendiği hâlde ekran yerel boya döndüyse (arka plandan dönüş vb.) uygun anda yeniden uygular
        /// (oturumda en çok 3 kez; sonra ölçek gerçek boya göre kalır).
        static void EkranYokla()
        {
            if (Application.isEditor || !Application.isMobilePlatform) return; // küçültme yalnız mobil oyuncu derlemesinde
            if (ekranBekliyor && EkranDegisebilir()) EkranAyarla(false);
            if (Screen.width != sonGen || Screen.height != sonYuk)
            {
                sonGen = Screen.width; sonYuk = Screen.height;
                OlcekGuncelle();
            }
            if (ekranKucuk && !ekranBekliyor && Mathf.Min(Screen.width, Screen.height) > HedefKisaKenar + 2
                && Time.unscaledTime - ekranZaman > 1.5f && ekranYeniden < 3 && EkranDegisebilir())
            {
                ekranYeniden++;
                Debug.LogWarning("Performans: ekran küçültmesi geri alınmış, yeniden uygulanıyor");
                CozunurlukUygula();
            }
        }

        /// Düşük kademede 3B çizim ölçeğini gerçek ekran boyuna göre yeniden yazar (yeni varlık kopyası kurmadan).
        static void OlcekGuncelle()
        {
            if (Seviye != Kademe.Dusuk || kopya == null || QualitySettings.renderPipeline != kopya) return;
            float o = DusukOlcekBasamakli();
            if (Mathf.Abs(kopya.renderScale - o) < 0.001f) return;
            kopya.renderScale = o;
            Log("ekran " + Screen.width + "x" + Screen.height + ", 3B ölçeği " + o.ToString("0.00"));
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
            bloomHacmi = null; ekranKucuk = ekranBekliyor = ekranYoksay = basisTasti = false; ekranHata = tasanBasis = ekranYeniden = 0;
            KademeDegisti = null; oncekiInis = buOturumDerin = -1;
        }
#endif

        /// Menü ↔ seviye geçişinde çağrılır (OyunAkisi.MenuGoster).
        public static void OyunDurumu(bool seviyede)
        {
            oyunda = seviyede; panoAcik = false;
            if (ekranBekliyor) EkranAyarla(false); // ertelenen küçültme: menü/yükleme geçişi uygun an (O1)
            KareHizi();
            if (izleyici != null) izleyici.Sifirla();
        }

        /// Kare hızı: Düşük kademede her yerde 30 (eski cihaz: ısınma ve pil, 2026-12-22); Orta ve Yüksek'te 60
        /// (mobil test 2, 2026-12-21, iPhone 15 Pro: menü 30 karede takılıyor hissi veriyordu), izleyici Orta'yı 2. basamağa
        /// indirdiyse oyunda 30 (Evim ve menü 60 kalır).
        static void KareHizi() => Application.targetFrameRate = Dusuk || (oyunda && !evde && Seviye == Kademe.Orta && Basamak >= 2) ? 30 : 60;

        /// Evim (meta ev) açık: etkileşimli 3B ekran, menü sayılmaz.
        public static void EvDurumu(bool acik) { evde = acik; KareHizi(); }

        /// Bu oturumda bir basamak iner (merdiven sırası +1). Kalıcı olması için aynı ya da daha derin sıraya ayrı bir oturumda
        /// (son 10 açılış) da inilmiş olmalı (ısınan güçlü telefon tek oturumda kalıcı düşmesin). Düşecek yer kalmadıysa false.
        static bool Dus()
        {
            if (etkin >= EnAltSira) return false;
            SiraAyarla(etkin + 1);
            buOturumDerin = Mathf.Max(buOturumDerin, etkin);
            bool kalicilasti = false;
            if (oncekiInis >= etkin && etkin > kalici)
            {
                kalici = etkin; KaliciYaz(); kalicilasti = true;
                PlayerPrefs.SetInt(DenemeAnahtar, oturum); // yukarı deneme bundan ~5 açılış sonra
            }
            // sonraki oturumlar için iniş hafızası: önceki hatırlanan ile bu oturumun en derini
            PlayerPrefs.SetInt(InisSiraAnahtar, Mathf.Max(oncekiInis, buOturumDerin)); PlayerPrefs.SetInt(InisOturumAnahtar, oturum);
            PlayerPrefs.Save();
            Uygula(true); // oyun içinde: ekran küçültme sonraki pano/yükleme anına ertelenir (O1)
            Log("sıra " + etkin + " (" + Seviye + " basamak " + Basamak + ")" + (kalicilasti ? " — kalıcı" : " — yalnız bu oturum"));
            return true;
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
            float toplam, yokla, ekranYoklama, bekle, sure; int adet, uzun, agir;
            public void Sifirla() { toplam = 0f; adet = 0; uzun = 0; sure = 0f; agir = 0; bekle = 2.5f; }
            void Update()
            {
                DonguSesi.ZamanDenetle(); // zaman durunca 3B döngüler susar (D2; ayrı Update açılmasın diye burada)
                if (ekranKucuk) EkranDenetle();
                float dt = Time.unscaledDeltaTime;
                ekranYoklama -= dt;
                if (ekranYoklama <= 0f) { ekranYoklama = 0.25f; EkranYokla(); }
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
