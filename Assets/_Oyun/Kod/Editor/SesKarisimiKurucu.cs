using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Ana ses karıştırıcısını (AudioMixer) kurar (mobil test 3 ses dengesi, 2026-12-22). Unity'nin karıştırıcı oluşturma API'si
    /// editöre kapalı olduğu için yansımayla (AudioMixerController) kurulur; menü her çalıştırmada varlığı baştan yazar.
    /// Gruplar: Master → Muzik, Arayuz, Dunya, Adim. Master'da taşma önleyici sıkıştırıcı (eşik −4 dB, atak 10 ms, bırakma 120 ms):
    /// aynı anda çalan birkaç yüksek ses tepede 0 dBFS'yi aşıp telefon hoparlöründe çatırdamasın. Grup düzeyleri 0 dB;
    /// tür başına düzey kodda (Ses.Kazanc).
    /// </summary>
    public static class SesKarisimiKurucu
    {
        public const string Yol = "Assets/_Oyun/Resources/Karisim/AnaKarisim.mixer";
        static readonly string[] Gruplar = { "Muzik", "Arayuz", "Dunya", "Adim" };
        const BindingFlags Her = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

        [MenuItem("Yaramaz/Kur/Ses karıştırıcısı (AnaKarisim)")]
        public static void Kur()
        {
            var asm = typeof(UnityEditor.Editor).Assembly;
            var tK = asm.GetType("UnityEditor.Audio.AudioMixerController");
            var tG = asm.GetType("UnityEditor.Audio.AudioMixerGroupController");
            var tE = asm.GetType("UnityEditor.Audio.AudioMixerEffectController");
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Yol));
            if (AssetDatabase.LoadAssetAtPath<AudioMixer>(Yol) != null) AssetDatabase.DeleteAsset(Yol);
            var k = tK.GetMethod("CreateMixerControllerAtPath", Her).Invoke(null, new object[] { Yol });
            var master = tK.GetProperty("masterGroup", Her).GetValue(k);
            var anlik = tK.GetProperty("TargetSnapshot", Her).GetValue(k);
            foreach (var ad in Gruplar)
            {
                var g = tK.GetMethod("CreateNewGroup", Her).Invoke(k, new object[] { ad, false });
                tK.GetMethod("AddChildToParent", Her).Invoke(k, new[] { g, master });
                tG.GetMethod("SetValueForVolume", Her).Invoke(g, new[] { k, anlik, (object)0f });
            }
            // taşma önleyici: Master'ın sonuna (Attenuation'dan sonra) sıkıştırıcı
            var e = Activator.CreateInstance(tE, new object[] { "Compressor" });
            tE.GetMethod("PreallocateGUIDs", Her).Invoke(e, null);
            var etkiler = (Array)tG.GetProperty("effects", Her).GetValue(master);
            tG.GetMethod("InsertEffect", Her).Invoke(master, new[] { e, (object)etkiler.Length });
            AssetDatabase.AddObjectToAsset((UnityEngine.Object)e, (UnityEngine.Object)k);
            var ayar = tE.GetMethod("SetValueForParameter", Her);
            ayar.Invoke(e, new[] { k, anlik, "Threshold", (object)(-4f) });
            ayar.Invoke(e, new[] { k, anlik, "Attack", (object)10f });
            ayar.Invoke(e, new[] { k, anlik, "Release", (object)120f });
            ayar.Invoke(e, new[] { k, anlik, "Make up gain", (object)0f });
            EditorUtility.SetDirty((UnityEngine.Object)k);
            AssetDatabase.SaveAssets();
            var m = AssetDatabase.LoadAssetAtPath<AudioMixer>(Yol);
            string s = "";
            foreach (var ad in Gruplar) s += ad + ":" + m.FindMatchingGroups(ad).Length + " ";
            Debug.Log("[SesKarisimi] kuruldu " + Yol + " " + s);
        }
    }
}
