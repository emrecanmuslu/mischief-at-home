using System;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Oyuncu ayarları (cihazda PlayerPrefs): ses aç/kapa, kamera efektlerini azalt (tarama, parazit, balık gözü, kumlanma, sarsıntı).
    /// Açılışta Yukle() bir kez çağrılır; değişince Degisti olayı yayılır.
    /// </summary>
    public static class Ayarlar
    {
        const string AnSes = "ayar.ses", AnEfekt = "ayar.efektAzalt";
        /// Gizlilik politikası adresi (GitHub Pages; boşsa Ayarlar'daki bağlantı gizlenir).
        public const string GizlilikAdresi = "https://emrecanmuslu.github.io/mischief-at-home-gizlilik/";

        public static bool Ses { get; private set; } = true;
        public static bool EfektAzalt { get; private set; }
        /// Sarsıntı çarpanı (efekt azaltılınca 0).
        public static float Sarsinti => EfektAzalt ? 0f : 1f;
        public static event Action Degisti;

        public static void Yukle()
        {
            Ses = PlayerPrefs.GetInt(AnSes, 1) == 1;
            EfektAzalt = PlayerPrefs.GetInt(AnEfekt, 0) == 1;
            Uygula();
        }

        public static void SesAyarla(bool acik) { Ses = acik; PlayerPrefs.SetInt(AnSes, acik ? 1 : 0); PlayerPrefs.Save(); Uygula(); }
        public static void EfektAyarla(bool azalt) { EfektAzalt = azalt; PlayerPrefs.SetInt(AnEfekt, azalt ? 1 : 0); PlayerPrefs.Save(); Uygula(); }

        static void Uygula()
        {
            AudioListener.volume = Ses ? 1f : 0f;
            Degisti?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { Degisti = null; Ses = true; EfektAzalt = false; } // editörde alan yenilemesi kapalıyken oturumlar arası taşınmasın
    }
}
