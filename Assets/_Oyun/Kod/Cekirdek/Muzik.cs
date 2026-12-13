using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Menü müziği (2026-12-13 kullanıcı seçimi: "Curious Critters", Matthew Pablo, CC-BY 3.0). Yalnız ana ekranda ve
    /// seviye haritasında çalar, bölüme girince yumuşakça susar. Yönsüz (müzik). Klip Resources/Muzik/AnaMenu, akışla
    /// (streaming) yüklenir; Ayarlar.Muzik kapalıysa hiç yüklenmez. Ayarlar.Ses kapalıysa genel ses zaten kısık.
    /// </summary>
    public static class Muzik
    {
        const float Duzey = 0.42f, Gecis = 1.2f;
        static AudioSource kaynak;
        static bool menude;
        static Tween tw;

        /// Menüde mi (true: müzik gelir, false: susar).
        public static void Menu(bool acik)
        {
            menude = acik;
            Uygula(false);
        }

        static void Uygula(bool hemen)
        {
            if (!Application.isPlaying) return;
            bool calsin = menude && Ayarlar.Muzik;
            if (calsin && kaynak == null)
            {
                var k = Resources.Load<AudioClip>("Muzik/AnaMenu"); if (k == null) return;
                var g = new GameObject("Muzik"); Object.DontDestroyOnLoad(g);
                kaynak = g.AddComponent<AudioSource>(); kaynak.clip = k; kaynak.loop = true; kaynak.spatialBlend = 0f;
                kaynak.playOnAwake = false; kaynak.volume = 0f; kaynak.ignoreListenerPause = true;
                Ayarlar.Degisti += () => Uygula(false);
            }
            if (kaynak == null) return;
            tw.Stop();
            if (calsin)
            {
                if (!kaynak.isPlaying) { kaynak.volume = 0f; kaynak.Play(); }
                if (hemen) kaynak.volume = Duzey;
                else tw = Tween.AudioVolume(kaynak, Duzey, Gecis, useUnscaledTime: true);
            }
            else if (kaynak.isPlaying)
                tw = Tween.AudioVolume(kaynak, 0f, hemen ? 0.05f : Gecis * 0.7f, useUnscaledTime: true).OnComplete(() => { if (kaynak != null && !(menude && Ayarlar.Muzik)) kaynak.Pause(); });
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { kaynak = null; menude = false; }
    }
}
