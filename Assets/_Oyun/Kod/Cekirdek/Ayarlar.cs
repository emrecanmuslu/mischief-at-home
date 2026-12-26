using System;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Oyuncu ayarları (cihazda PlayerPrefs): ses aç/kapa, titreşim aç/kapa, kamera efektlerini azalt (tarama, parazit, balık gözü, kumlanma, sarsıntı).
    /// Açılışta Yukle() bir kez çağrılır; değişince Degisti olayı yayılır.
    /// </summary>
    public static class Ayarlar
    {
        const string AnSes = "ayar.ses", AnEfekt = "ayar.efektAzalt", AnTitresim = "ayar.titresim", AnMuzik = "ayar.muzik";
        /// Gizlilik politikası adresi (GitHub Pages; boşsa Ayarlar'daki bağlantı gizlenir).
        public const string GizlilikAdresi = "https://emrecanmuslu.github.io/mischief-at-home-gizlilik/";
        /// Destek e-postası (Ayarlar → "Bize yaz"; gizlilik politikasındaki ve mağazalardaki iletişim adresiyle aynı; kullanıcı kararı 2026-12-26).
        public const string DestekAdresi = "support@adenababy.com";
        /// App Store Connect'teki sayısal Apple ID (paylaşım bağlantısı apps.apple.com/app/id…; 2026-12-26 API'den okundu).
        public const string IosUygulamaKimligi = "6846827587";

        public static bool Ses { get; private set; } = true;
        public static bool EfektAzalt { get; private set; }
        /// Menü müziği açık mı (varsayılan açık).
        public static bool Muzik { get; private set; } = true;
        /// Dokunsal tepki (titreşim) açık mı (varsayılan açık).
        public static bool Titresim { get; private set; } = true;
        /// Sarsıntı çarpanı (efekt azaltılınca 0).
        public static float Sarsinti => EfektAzalt ? 0f : 1f;
        public static event Action Degisti;

        public static void Yukle()
        {
            Ses = PlayerPrefs.GetInt(AnSes, 1) == 1;
            EfektAzalt = PlayerPrefs.GetInt(AnEfekt, 0) == 1;
            Titresim = PlayerPrefs.GetInt(AnTitresim, 1) == 1;
            Muzik = PlayerPrefs.GetInt(AnMuzik, 1) == 1;
            Uygula();
        }

        public static void SesAyarla(bool acik) { Ses = acik; PlayerPrefs.SetInt(AnSes, acik ? 1 : 0); PlayerPrefs.Save(); Uygula(); }
        public static void EfektAyarla(bool azalt) { EfektAzalt = azalt; PlayerPrefs.SetInt(AnEfekt, azalt ? 1 : 0); PlayerPrefs.Save(); Uygula(); }

        public static void TitresimAyarla(bool acik) { Titresim = acik; PlayerPrefs.SetInt(AnTitresim, acik ? 1 : 0); PlayerPrefs.Save(); Uygula(); if (acik) Yaramaz.Titresim.Cal(Yaramaz.Titresim.Tur.Orta); }

        public static void MuzikAyarla(bool acik) { Muzik = acik; PlayerPrefs.SetInt(AnMuzik, acik ? 1 : 0); PlayerPrefs.Save(); Uygula(); }

        static void Uygula()
        {
            AudioListener.volume = Ses ? 1f : 0f;
            Degisti?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { Degisti = null; Ses = true; EfektAzalt = false; Titresim = true; Muzik = true; } // editörde alan yenilemesi kapalıyken oturumlar arası taşınmasın
    }
}
