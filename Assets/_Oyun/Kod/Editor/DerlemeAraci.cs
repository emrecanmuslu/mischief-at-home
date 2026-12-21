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

        /// iOS: Xcode projesi (Windows'ta üretilir; GitHub'ın Mac makinesi pod install + imza + TestFlight yüklemesi yapar).
        [MenuItem("Yaramaz/Derle/iOS Xcode projesi")]
        public static void IosXcode()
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
                    locationPathName = yer, options = BuildOptions.None
                };
                BolumPaket.Kur(); // bölüm odaları/eşyaları Addressables gruplarında (Revize 4), yeni seviye eşyası da girsin
                PaketAdlariHash();
                DilFontPaketi.Hazirla(o.target); // dil fontları isteğe bağlı paketlere (2026-12-16)
                var r = BuildPipeline.BuildPlayer(o);
                sonuc = $"{r.summary.result} hata={r.summary.totalErrors} sure={r.summary.totalTime} -> {yer}";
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
        [UnityEditor.Callbacks.PostProcessBuild(100)]
        static void IosPlist(BuildTarget hedef, string yol)
        {
            if (hedef != BuildTarget.iOS) return;
            string plist = Path.Combine(yol, "Info.plist");
            var doc = new UnityEditor.iOS.Xcode.PlistDocument(); doc.ReadFromFile(plist);
            doc.root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            doc.WriteToFile(plist);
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

        [MenuItem("Yaramaz/Derle/Android AAB (imzalı)")]
        public static void AndroidAab()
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
                    locationPathName = Path.Combine(Cikti, $"MischiefAtHome_{PlayerSettings.Android.bundleVersionCode}.aab"),
                    options = BuildOptions.None
                };
                BolumPaket.Kur(); // bölüm odaları/eşyaları Addressables gruplarında (Revize 4), yeni seviye eşyası da girsin
                PaketAdlariHash();
                DilFontPaketi.Hazirla(o.target); // dil fontları isteğe bağlı paketlere (2026-12-16)
                var r = BuildPipeline.BuildPlayer(o);
                sonuc = $"{r.summary.result} hata={r.summary.totalErrors} boyut={r.summary.totalSize / 1048576f:0.0}MB sure={r.summary.totalTime} -> {o.locationPathName}";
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
}
