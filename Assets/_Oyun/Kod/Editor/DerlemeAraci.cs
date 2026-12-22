using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Mağaza derlemesi (2026-12-13). Android: imzalı AAB. İmza anahtarı depoda DEĞİL: yol ve parola
    /// ortam değişkenlerinden (MISCHIEF_KEYSTORE, MISCHIEF_KEYSTORE_PASS) ya da masaüstündeki
    /// MischiefAtHome_Imza klasöründen okunur; derleme bitince ayarlardan silinir. Sonuç Derleme/sonuc.txt'ye yazılır.
    /// </summary>
    public static class DerlemeAraci
    {
        static string Cikti => Path.GetFullPath(Path.Combine(Application.dataPath, "../../MischiefAtHome_Derleme"));

        /// Test derlemesi sembolü (A3e, kullanıcı kararı 2026-12-22): TestFlight ve Play kapalı test derlemelerinde FPS göstergesi ve
        /// "Test: her şeyi sıfırla" görünsün. Unity Development Build KULLANILMAZ (Android debuggable olur, Play reddeder): sembol yalnız
        /// bu derlemenin oyuncu kodu derlemesine BuildPlayerOptions.extraScriptingDefines ile geçici eklenir; PlayerSettings'e yazılmaz,
        /// derleme bitince (ya da hata verince) kendiliğinden yok olur. Varsayılan menüler test derlemesidir; mağaza (yayın) derlemesi
        /// "Yaramaz/Derle/Mağaza (yayın)" altında, sembolsüz.
        public const string TestSembolu = "YARAMAZ_TEST_ARACLARI";
        static string[] Semboller(bool test) => test ? new[] { TestSembolu } : Array.Empty<string>();
        static string Tur(bool test) => test ? "TEST (" + TestSembolu + ")" : "MAĞAZA (sembolsüz)";

        /// iOS: Xcode projesi (Windows'ta üretilir; GitHub'ın Mac makinesi pod install + imza + TestFlight yüklemesi yapar). TestFlight
        /// test derlemesi: FPS göstergesi + test sıfırla var.
        [MenuItem("Yaramaz/Derle/iOS Xcode projesi (test derlemesi)")]
        public static void IosXcode() => IosXcode(true);

        /// iOS mağaza (yayın) derlemesi: test araçları yok.
        [MenuItem("Yaramaz/Derle/Mağaza (yayın)/iOS Xcode projesi")]
        public static void IosXcodeMagaza() => IosXcode(false);

        static void IosXcode(bool test)
        {
            string yer = Path.Combine(Cikti, "ios");
            string sonuc;
            Directory.CreateDirectory(Cikti);
            if (!HedefDogru(BuildTarget.iOS, "sonuc_ios.txt")) return;
            try
            {
                if (Directory.Exists(yer)) Directory.Delete(yer, true);
                PlayerSettings.iOS.appleDeveloperTeamID = "76279KR37M";
                PlayerSettings.iOS.appleEnableAutomaticSigning = true;
                var o = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    target = BuildTarget.iOS, targetGroup = BuildTargetGroup.iOS,
                    locationPathName = yer, options = BuildOptions.None, extraScriptingDefines = Semboller(test)
                };
                BolumPaket.Kur(); // bölüm odaları/eşyaları Addressables gruplarında (Revize 4), yeni seviye eşyası da girsin
                PaketAdlariHash();
                DilFontPaketi.Hazirla(o.target); // dil fontları isteğe bağlı paketlere (2026-12-16)
                var r = BuildPipeline.BuildPlayer(o);
                sonuc = $"{r.summary.result} {Tur(test)} hata={r.summary.totalErrors} sure={r.summary.totalTime} -> {yer}";
            }
            catch (Exception e) { sonuc = "ISTISNA " + e; }
            Directory.CreateDirectory(Cikti);
            File.WriteAllText(Path.Combine(Cikti, "sonuc_ios.txt"), sonuc);
            Debug.Log("[Derleme] " + sonuc);
        }

        /// Addressables paket dosya adları yalnız hash (2026-12-21): adlar küçük harfe çevrilirken sistemin Türkçe ayarı "I"yı "ı"
        /// yapıyordu (evIci → evıci); Mac'teki unzip bu adları açamadı, TestFlight iş akışı durdu. Hash adlar dilden bağımsız.
        static void PaketAdlariHash()
        {
            var s = UnityEditor.AddressableAssets.AddressableAssetSettingsDefaultObject.Settings; if (s == null) return;
            foreach (var g in s.groups)
            {
                var b = g != null ? g.GetSchema<UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema>() : null;
                if (b == null || b.BundleNaming == UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema.BundleNamingStyle.OnlyHash) continue;
                b.BundleNaming = UnityEditor.AddressableAssets.Settings.GroupSchemas.BundledAssetGroupSchema.BundleNamingStyle.OnlyHash;
                EditorUtility.SetDirty(b);
            }
            AssetDatabase.SaveAssets();
        }

        /// Etkin platform derlenen platformla aynı olmalı (2026-12-14, TestFlight 7 açılış çökmesi): paketlerin platforma özel
        /// derleme adımları (#if UNITY_IOS / UNITY_ANDROID; ör. AdMob'un Info.plist'e ve manifeste uygulama kimliği yazması) yalnız
        /// etkin platformda derlenir. Unity Android'deyken iOS derlenirse AdMob kimliği yazılmaz ve uygulama açılışta çöker.
        static bool HedefDogru(BuildTarget hedef, string sonucDosyasi)
        {
            if (EditorUserBuildSettings.activeBuildTarget == hedef) return true;
            string s = $"DURDU: etkin platform {EditorUserBuildSettings.activeBuildTarget}, derlenen {hedef}. Önce File > Build Profiles'tan {hedef}'a geç, derleme bitince yeniden çalıştır.";
            File.WriteAllText(Path.Combine(Cikti, sonucDosyasi), s);
            Debug.LogError("[Derleme] " + s);
            return false;
        }

        /// iOS: AdMob uygulama kimliği Info.plist'e yazılmış mı? Yoksa uygulama açılışta çöker; derleme başarısız sayılır.
        [UnityEditor.Callbacks.PostProcessBuild(999)]
        static void IosAdMobDenetim(BuildTarget hedef, string yol)
        {
            if (hedef != BuildTarget.iOS) return;
            string metin = File.ReadAllText(Path.Combine(yol, "Info.plist"));
            if (!metin.Contains("GADApplicationIdentifier"))
                throw new UnityEditor.Build.BuildFailedException("Info.plist'te GADApplicationIdentifier yok (AdMob) — uygulama açılışta çöker. Etkin platform iOS mu?");
        }

        /// iOS Info.plist: şifreleme beyanı (yalnız standart HTTPS) — TestFlight her yüklemede sormasın.
        /// A3d yayın uyumluluğu (2026-12-22, R5/V9): Firebase toplama ve izin kipi varsayılanları KAPALI (yaş kapısından sonra kodla
        /// açılır: Analiz/VeriIzni); izleme izni açıklaması (ATT) İngilizce taban + 11 dil (InfoPlist.strings, IosIzlemeMetinleri);
        /// CFBundleLocalizations: mağaza ve sistem 11 dili tanısın.
        [UnityEditor.Callbacks.PostProcessBuild(100)]
        static void IosPlist(BuildTarget hedef, string yol)
        {
            if (hedef != BuildTarget.iOS) return;
            string plist = Path.Combine(yol, "Info.plist");
            var doc = new UnityEditor.iOS.Xcode.PlistDocument(); doc.ReadFromFile(plist);
            doc.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            foreach (var (anahtar, deger) in IosFirebaseVarsayilan) doc.root.SetBoolean(anahtar, deger);
            doc.root.SetString("NSUserTrackingUsageDescription", IzlemeMetni["en"]);
            var diller = doc.root.CreateArray("CFBundleLocalizations");
            foreach (var d in Diller) diller.AddString(d);
            doc.WriteToFile(plist);
        }

        /// Oyunun 11 dili (Dil.cs ile aynı kodlar; Apple .lproj adları da bunlar).
        static readonly string[] Diller = { "en", "tr", "de", "fr", "es", "pt-BR", "id", "ru", "ja", "ko", "zh-Hans" };

        /// Firebase'in derlemedeki varsayılanları: hepsi kapalı; yaş kapısından sonra Analiz.Baslat / VeriIzni açar.
        static readonly (string, bool)[] IosFirebaseVarsayilan =
        {
            ("FIREBASE_ANALYTICS_COLLECTION_ENABLED", false),
            ("FirebaseCrashlyticsCollectionEnabled", false),
            ("GOOGLE_ANALYTICS_DEFAULT_ALLOW_ANALYTICS_STORAGE", false),
            ("GOOGLE_ANALYTICS_DEFAULT_ALLOW_AD_STORAGE", false),
            ("GOOGLE_ANALYTICS_DEFAULT_ALLOW_AD_USER_DATA", false),
            ("GOOGLE_ANALYTICS_DEFAULT_ALLOW_AD_PERSONALIZATION_SIGNALS", false),
        };
        static readonly (string, string)[] AndroidFirebaseVarsayilan =
        {
            ("firebase_analytics_collection_enabled", "false"),
            ("firebase_crashlytics_collection_enabled", "false"),
            ("google_analytics_default_allow_analytics_storage", "false"),
            ("google_analytics_default_allow_ad_storage", "false"),
            ("google_analytics_default_allow_ad_user_data", "false"),
            ("google_analytics_default_allow_ad_personalization_signals", "false"),
        };

        /// iOS izleme izni penceresinin (ATT) açıklaması, 11 dil (A3d, kullanıcı kararı 2026-12-22: pencere 1. seviyeden sonra,
        /// 13 altına hiç gösterilmez). Kısa, sade, baskısız; ödül vaadi yok. Derleme metni olduğu için dil tablosunda (CSV) değil burada.
        static readonly System.Collections.Generic.Dictionary<string, string> IzlemeMetni = new()
        {
            ["tr"] = "İzin verirsen sana daha uygun reklamlar gösterebiliriz. Bu, oyunun ücretsiz kalmasına yardım eder.",
            ["en"] = "Allowing this lets us show you more relevant ads. It helps keep the game free.",
            ["de"] = "Wenn du es erlaubst, können wir dir passendere Werbung zeigen. So bleibt das Spiel kostenlos.",
            ["fr"] = "Si tu l'autorises, nous pourrons te montrer des publicités plus pertinentes. Cela aide à garder le jeu gratuit.",
            ["es"] = "Si lo permites, podremos mostrarte anuncios más relevantes. Así el juego sigue siendo gratis.",
            ["pt-BR"] = "Se você permitir, poderemos mostrar anúncios mais relevantes. Isso ajuda a manter o jogo gratuito.",
            ["id"] = "Jika kamu mengizinkan, kami bisa menampilkan iklan yang lebih sesuai. Ini membantu game tetap gratis.",
            ["ru"] = "Если ты разрешишь, мы сможем показывать более подходящую рекламу. Это помогает игре оставаться бесплатной.",
            ["ja"] = "許可すると、あなたに合った広告を表示できます。ゲームを無料で続けるのに役立ちます。",
            ["ko"] = "허용하면 더 관련성 높은 광고를 보여 드릴 수 있어요. 게임을 무료로 유지하는 데 도움이 돼요.",
            ["zh-Hans"] = "允许后，我们可以为你展示更相关的广告。这有助于游戏保持免费。",
        };

        /// iOS: her dil için <dil>.lproj/InfoPlist.strings (izleme açıklaması) ana hedefin kaynaklarına yerelleştirilmiş dosya olarak.
        [UnityEditor.Callbacks.PostProcessBuild(105)]
        static void IosYerelPlist(BuildTarget hedef, string yol)
        {
            if (hedef != BuildTarget.iOS) return;
            string projYol = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(yol);
            var proj = new UnityEditor.iOS.Xcode.PBXProject(); proj.ReadFromFile(projYol);
            foreach (var d in Diller)
            {
                string klasor = Path.Combine(yol, d + ".lproj");
                Directory.CreateDirectory(klasor);
                string metin = IzlemeMetni[d].Replace("\\", "\\\\").Replace("\"", "\\\"");
                File.WriteAllText(Path.Combine(klasor, "InfoPlist.strings"), $"\"NSUserTrackingUsageDescription\" = \"{metin}\";\n", new System.Text.UTF8Encoding(false));
                proj.AddKnownRegion(d);
                proj.AddLocaleVariantFile("InfoPlist.strings", d, d + ".lproj/InfoPlist.strings");
            }
            proj.WriteToFile(projYol);
        }

        /// iOS: haftalık sıralama için Game Center yetkisi (entitlements) ve GameKit çatısı (2026-12-14, Assets/Plugins/iOS/Siralama.mm).
        [UnityEditor.Callbacks.PostProcessBuild(110)]
        static void IosGameCenter(BuildTarget hedef, string yol)
        {
            if (hedef != BuildTarget.iOS) return;
            string projYol = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(yol);
            var proj = new UnityEditor.iOS.Xcode.PBXProject(); proj.ReadFromFile(projYol);
            proj.AddFrameworkToProject(proj.GetUnityFrameworkTargetGuid(), "GameKit.framework", false);
            proj.WriteToFile(projYol);
            var yetki = new UnityEditor.iOS.Xcode.ProjectCapabilityManager(projYol, "Unity-iPhone/MischiefAtHome.entitlements", "Unity-iPhone");
            yetki.AddGameCenter();
            yetki.AddiCloud(true, false, false, false, null); // bulut kaydı: iCloud anahtar-değer deposu (BulutKayit.mm)
            yetki.WriteToFile();
        }

        /// iOS uygulama gizlilik bildirimi (2026-12-14, mağaza denetimi): Assets/Plugins/iOS/PrivacyInfo.xcprivacy ANA uygulama
        /// hedefinin kaynaklarına konur. Unity Plugins/iOS dosyasını UnityFramework'e koyarsa oradan çıkarılır (UnityFramework'ün
        /// Unity'nin kendi bildirimi var; aynı adlı iki dosya çakışırdı). Proje dosyada yoksa kopyalanıp eklenir.
        [UnityEditor.Callbacks.PostProcessBuild(120)]
        static void IosGizlilikBildirimi(BuildTarget hedef, string yol)
        {
            if (hedef != BuildTarget.iOS) return;
            string kaynak = Path.Combine(Application.dataPath, "Plugins/iOS/PrivacyInfo.xcprivacy");
            if (!File.Exists(kaynak)) { Debug.LogWarning("[Derleme] PrivacyInfo.xcprivacy yok"); return; }
            string projYol = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(yol);
            var proj = new UnityEditor.iOS.Xcode.PBXProject(); proj.ReadFromFile(projYol);
            string ana = proj.GetUnityMainTargetGuid(), cati = proj.GetUnityFrameworkTargetGuid();
            const string projIci = "Libraries/Plugins/iOS/PrivacyInfo.xcprivacy";
            string dosya = proj.FindFileGuidByProjectPath(projIci);
            if (dosya == null)
            {
                File.Copy(kaynak, Path.Combine(yol, "PrivacyInfo.xcprivacy"), true);
                dosya = proj.FindFileGuidByProjectPath("PrivacyInfo.xcprivacy") ?? proj.AddFile("PrivacyInfo.xcprivacy", "PrivacyInfo.xcprivacy");
            }
            else proj.RemoveFileFromBuild(cati, dosya);
            proj.AddFileToBuild(ana, dosya);
            proj.WriteToFile(projYol);
        }

        /// Android manifestine Firebase varsayılanları (A3d, R5): toplama ve izin kipi kapalı başlar; yaş kapısından sonra kodla açılır.
        /// launcher manifestine yazılır (en yüksek öncelik; bir kitaplık aynı anahtarı başka değerle taşırsa bizimki geçer).
        internal static void AndroidManifestYaz(string unityLibraryYolu)
        {
            string yol = Path.Combine(Directory.GetParent(unityLibraryYolu).FullName, "launcher", "src", "main", "AndroidManifest.xml");
            if (!File.Exists(yol)) { Debug.LogWarning("[Derleme] launcher manifesti yok: " + yol); return; }
            const string Ad = "http://schemas.android.com/apk/res/android", Arac = "http://schemas.android.com/tools";
            var doc = new System.Xml.XmlDocument(); doc.Load(yol);
            var kok = doc.DocumentElement;
            if (kok.GetAttribute("xmlns:tools") == "") kok.SetAttribute("xmlns:tools", Arac);
            var uyg = kok["application"];
            if (uyg == null) { uyg = doc.CreateElement("application"); kok.AppendChild(uyg); }
            foreach (var (anahtar, deger) in AndroidFirebaseVarsayilan)
            {
                System.Xml.XmlElement m = null;
                foreach (System.Xml.XmlNode n in uyg.ChildNodes)
                    if (n is System.Xml.XmlElement e && e.Name == "meta-data" && e.GetAttribute("name", Ad) == anahtar) { m = e; break; }
                if (m == null) { m = doc.CreateElement("meta-data"); uyg.AppendChild(m); Nitelik(doc, m, "android", "name", Ad, anahtar); }
                Nitelik(doc, m, "android", "value", Ad, deger);
                Nitelik(doc, m, "tools", "replace", Arac, "android:value");
            }
            doc.Save(yol);
        }

        /// Ön ekli niteliği (android:value, tools:replace) yazar; varsa değerini değiştirir.
        static void Nitelik(System.Xml.XmlDocument doc, System.Xml.XmlElement e, string onEk, string ad, string ns, string deger)
        {
            var a = e.GetAttributeNode(ad, ns);
            if (a == null) { a = doc.CreateAttribute(onEk, ad, ns); e.Attributes.Append(a); }
            a.Value = deger;
        }

        // Play Age Signals kitaplığı (A3e): artık EDM4U ile — Assets/_Oyun/Plugins/Editor/PlayYasSinyaliDependencies.xml →
        // mainTemplate.gradle Android Resolver bloğu. Derlemede gradle'a elle eklenmez.


#if YARAMAZ_APPLE_YAS_ARALIGI
        /// iOS: Apple Declared Age Range köprüsü (A3d; sembol kullanıcı onayıyla açılır). Araclar/iOS/YasAraligi.swift UnityFramework
        /// hedefine eklenir, DeclaredAgeRange çatısı zayıf bağlanır (iOS 15'te de açılsın), Swift sürümü yoksa 5.0 yapılır ve
        /// com.apple.developer.declared-age-range yetkisi eklenir (yetki dosyası IosGameCenter'da (110) yazıldıktan sonra).
        [UnityEditor.Callbacks.PostProcessBuild(115)]
        static void IosYasAraligi(BuildTarget hedef, string yol)
        {
            if (hedef != BuildTarget.iOS) return;
            string kaynak = Path.GetFullPath(Path.Combine(Application.dataPath, "../Araclar/iOS/YasAraligi.swift"));
            if (!File.Exists(kaynak)) throw new UnityEditor.Build.BuildFailedException("YasAraligi.swift yok: " + kaynak);
            const string projIci = "Libraries/Plugins/iOS/YasAraligi.swift";
            Directory.CreateDirectory(Path.Combine(yol, "Libraries/Plugins/iOS"));
            File.Copy(kaynak, Path.Combine(yol, projIci), true);
            string projYol = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(yol);
            var proj = new UnityEditor.iOS.Xcode.PBXProject(); proj.ReadFromFile(projYol);
            string cati = proj.GetUnityFrameworkTargetGuid();
            string dosya = proj.FindFileGuidByProjectPath(projIci) ?? proj.AddFile(projIci, projIci);
            proj.AddFileToBuild(cati, dosya);
            proj.AddFrameworkToProject(cati, "DeclaredAgeRange.framework", true);
            if (string.IsNullOrEmpty(proj.GetBuildPropertyForAnyConfig(cati, "SWIFT_VERSION"))) proj.SetBuildProperty(cati, "SWIFT_VERSION", "5.0");
            proj.WriteToFile(projYol);
            string yetkiYol = Path.Combine(yol, "Unity-iPhone/MischiefAtHome.entitlements");
            var yetki = new UnityEditor.iOS.Xcode.PlistDocument();
            if (File.Exists(yetkiYol)) yetki.ReadFromFile(yetkiYol);
            yetki.root.SetBoolean("com.apple.developer.declared-age-range", true);
            yetki.WriteToFile(yetkiYol);
        }
#endif

        /// Android imzalı AAB, Play kapalı test derlemesi: FPS göstergesi + test sıfırla var (debuggable DEĞİL).
        [MenuItem("Yaramaz/Derle/Android AAB (imzalı, test derlemesi)")]
        public static void AndroidAab() => AndroidAab(true);

        /// Android imzalı AAB, mağaza (yayın) derlemesi: test araçları yok.
        [MenuItem("Yaramaz/Derle/Mağaza (yayın)/Android AAB (imzalı)")]
        public static void AndroidAabMagaza() => AndroidAab(false);

        static void AndroidAab(bool test)
        {
            Directory.CreateDirectory(Cikti);
            if (!HedefDogru(BuildTarget.Android, "sonuc.txt")) return;
            string imza = Environment.GetEnvironmentVariable("MISCHIEF_KEYSTORE");
            string parola = Environment.GetEnvironmentVariable("MISCHIEF_KEYSTORE_PASS");
            string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "MischiefAtHome_Imza");
            if (string.IsNullOrEmpty(imza)) imza = Path.Combine(klasor, "mischiefathome.keystore");
            if (string.IsNullOrEmpty(parola))
            {
                var satir = File.ReadAllLines(Path.Combine(klasor, "PAROLA_OKU.txt")).First(s => s.StartsWith("Parola"));
                parola = satir.Substring(satir.IndexOf(':') + 1).Trim();
            }
            Directory.CreateDirectory(Cikti);
            string sonuc;
            try
            {
                PlayerSettings.Android.useCustomKeystore = true;
                PlayerSettings.Android.keystoreName = imza; PlayerSettings.Android.keystorePass = parola;
                PlayerSettings.Android.keyaliasName = "mischief"; PlayerSettings.Android.keyaliasPass = parola;
                EditorUserBuildSettings.buildAppBundle = true;
                // her AAB'de sürüm kodu bir artar (Play aynı kodu ikinci kez kabul etmez; 2026-12-14)
                PlayerSettings.Android.bundleVersionCode++;
                AssetDatabase.SaveAssets();
                var o = new BuildPlayerOptions
                {
                    scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                    target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android,
                    locationPathName = Path.Combine(Cikti, $"MischiefAtHome_{PlayerSettings.Android.bundleVersionCode}{(test ? "_test" : "")}.aab"),
                    options = BuildOptions.None, extraScriptingDefines = Semboller(test)
                };
                BolumPaket.Kur(); // bölüm odaları/eşyaları Addressables gruplarında (Revize 4), yeni seviye eşyası da girsin
                PaketAdlariHash();
                DilFontPaketi.Hazirla(o.target); // dil fontları isteğe bağlı paketlere (2026-12-16)
                var r = BuildPipeline.BuildPlayer(o);
                sonuc = $"{r.summary.result} {Tur(test)} hata={r.summary.totalErrors} boyut={r.summary.totalSize / 1048576f:0.0}MB sure={r.summary.totalTime} -> {o.locationPathName}";
            }
            catch (Exception e) { sonuc = "ISTISNA " + e; }
            finally
            {
                PlayerSettings.Android.useCustomKeystore = false;
                PlayerSettings.Android.keystoreName = ""; PlayerSettings.Android.keyaliasName = "";
                PlayerSettings.Android.keystorePass = ""; PlayerSettings.Android.keyaliasPass = "";
            }
            File.WriteAllText(Path.Combine(Cikti, "sonuc.txt"), sonuc);
            Debug.Log("[Derleme] " + sonuc);
        }
    }

    /// Android derleme projesi üretilince (A3d yayın uyumluluğu): Firebase varsayılanları manifeste. Yaş sinyali kitaplığı EDM4U
    /// bağımlılığıyla gelir (A3e). Unity'nin dışa aktardığı projede çalışır; Assets'teki şablonlara dokunmaz.
    public class YayinUyumAndroid : UnityEditor.Android.IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 100;
        public void OnPostGenerateGradleAndroidProject(string path)
        {
            DerlemeAraci.AndroidManifestYaz(path);
        }
    }
}
