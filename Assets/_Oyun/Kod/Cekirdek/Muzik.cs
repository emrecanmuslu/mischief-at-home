using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Müzik. Ana ekran ve seviye haritası: "Curious Critters" (Matthew Pablo, CC-BY 3.0, 2026-12-13 kullanıcı seçimi).
    /// Bölüm içi: "Deliciously Sour" (Matthew Pablo, CC-BY 3.0, 2026-12-14 kullanıcı seçimi); rahatsız etmeyecek kadar kısık.
    /// Menü ile bölüm arasında yumuşak geçiş (biri söner, öbürü gelir; susan duraklatılır). Yönsüz (müzik).
    /// Klipler Resources/Muzik/AnaMenu ve Resources/Muzik/Oyun, akışla (streaming) ve ilk gerektiğinde yüklenir;
    /// Ayarlar.Muzik kapalıysa hiç yüklenmez. Ayarlar.Ses kapalıysa genel ses zaten kısık.
    /// </summary>
    public static class Muzik
    {
        // düzeyler (mobil test 3 ses dengesi, 2026-12-22, dinleyicide ölçüm): oyun müziği −35,5 dB etkin RMS'te efektlerin altında
        // kayboluyordu → 0,13'ten 0,22'ye (≈ −31); menü −30,3 → 0,55 (≈ −28)
        const float MenuDuzey = 0.55f, OyunDuzey = 0.22f, Gecis = 1.2f;
        static Parca menu, oyun;
        static bool menude, bolumde, abone;

        class Parca
        {
            public string yol; public float duzey; public AudioSource kaynak; public Tween tw;
        }

        /// Menüde mi (true: menü müziği; false: bölüm müziği).
        public static void Menu(bool acik)
        {
            menude = acik; bolumde = !acik;
            Uygula();
        }

        static void Uygula()
        {
            if (!Application.isPlaying) return;
            menu ??= new Parca { yol = "Muzik/AnaMenu", duzey = MenuDuzey };
            oyun ??= new Parca { yol = "Muzik/Oyun", duzey = OyunDuzey };
            if (!abone) { abone = true; Ayarlar.Degisti += Uygula; }
            Ayarla(menu, menude && Ayarlar.Muzik);
            Ayarla(oyun, bolumde && Ayarlar.Muzik);
        }

        static void Ayarla(Parca p, bool calsin)
        {
            if (calsin && p.kaynak == null)
            {
                var k = Resources.Load<AudioClip>(p.yol); if (k == null) return;
                var g = new GameObject("Muzik_" + k.name); Object.DontDestroyOnLoad(g);
                p.kaynak = g.AddComponent<AudioSource>(); p.kaynak.clip = k; p.kaynak.loop = true; p.kaynak.spatialBlend = 0f;
                p.kaynak.playOnAwake = false; p.kaynak.volume = 0f; p.kaynak.ignoreListenerPause = true;
                p.kaynak.outputAudioMixerGroup = Ses.Grup("Muzik");
            }
            if (p.kaynak == null) return;
            p.tw.Stop();
            if (calsin)
            {
                if (!p.kaynak.isPlaying) { p.kaynak.volume = 0f; p.kaynak.Play(); }
                p.tw = Tween.AudioVolume(p.kaynak, p.duzey, Gecis, useUnscaledTime: true);
            }
            else if (p.kaynak.isPlaying)
            {
                var s = p.kaynak;
                p.tw = Tween.AudioVolume(s, 0f, Gecis * 0.7f, useUnscaledTime: true).OnComplete(() =>
                {
                    if (s == null) return;
                    bool yine = (p == menu ? menude : bolumde) && Ayarlar.Muzik;
                    if (!yine) s.Pause();
                });
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { menu = oyun = null; menude = bolumde = abone = false; }
    }
}
