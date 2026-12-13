using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Telefonda deneme (kullanıcı isteği 2026-12-13): oyunun web (WebGL) sürümü Build/Web'e alınır; Araclar/Web/telefon_sunucu.py
    /// onu yerel ağda yayınlar, telefon aynı Wi-Fi'da Safari'den http://&lt;bilgisayar-ip&gt;:8080 adresine girer.
    /// Sıkıştırma kapalı: düz Python sunucusu özel başlık gerektirmeden sunar (yerel ağda boyut sorun değil).
    /// </summary>
    public static class TelefonTesti
    {
        public const string Klasor = "Build/Web";

        [MenuItem("Yaramaz/Telefon Testi (Web build)")]
        public static void WebBuild()
        {
            if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.WebGL, BuildTarget.WebGL))
            {
                Debug.LogError("[Telefon] WebGL Build Support modülü kurulu değil (Unity Hub → Installs → 6000.3.28f1 → Add modules → WebGL Build Support).");
                return;
            }
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
            PlayerSettings.WebGL.decompressionFallback = false;
            PlayerSettings.WebGL.dataCaching = false;          // her denemede yeni sürüm gelsin
            PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
            PlayerSettings.runInBackground = false;

            var sahneler = new[] { "Assets/_Oyun/Sahneler/Oyun_EvKamerasi.unity" };
            Directory.CreateDirectory(Klasor);
            var rapor = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = sahneler,
                locationPathName = Klasor,
                target = BuildTarget.WebGL,
                options = BuildOptions.None,
            });
            var s = rapor.summary;
            if (s.result == BuildResult.Succeeded)
                Debug.Log($"[Telefon] Web build hazır: {Path.GetFullPath(Klasor)} ({s.totalSize / (1024f * 1024f):0.0} MB, {s.totalTime.TotalSeconds:0} sn)");
            else
                Debug.LogError($"[Telefon] Web build başarısız: {s.result}, {s.totalErrors} hata");
        }
    }
}
