using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ekranda görünen her metin buradan geçer: Dil.T(anahtar, türkçe) / Dil.F(anahtar, türkçe, arg...).
    /// Tablo: Resources/Dil/Arayuz.csv (anahtar, tr, en). Koddan güncellenir: python -I Araclar/Dil/dil_cikar.py,
    /// İngilizcesi: Araclar/Dil/en_ceviri.py. Seçili dil cihazda kayıtlı; ilk açılışta cihaz Türkçeyse tr, değilse en.
    /// Karşılığı yoksa verilen Türkçe metin döner. (Unity Localization paketi kullanılmıyor: kendi küçük tablomuz, anında yüklenir.)
    /// </summary>
    public static class Dil
    {
        /// 11 dil (2026-12-14): tr, en + benzer bulmaca oyunlarının (Brain Out vb.) büyük pazarlarından 9 dil; çeviri Haiku ajanlarıyla.
        public static readonly string[] Diller = { "tr", "en", "de", "fr", "es", "pt-BR", "id", "ru", "ja", "ko", "zh-Hans" };
        /// Her dil kendi adıyla (ayarlardaki dil düğmesi).
        public static readonly string[] Adlar = { "Türkçe", "English", "Deutsch", "Français", "Español", "Português", "Bahasa Indonesia", "Русский", "日本語", "한국어", "简体中文" };
        /// Dil düğmesindeki "Dil:" sözcüğü, her dil kendi dilinde.
        static readonly string[] DilSozcugu = { "Dil", "Language", "Sprache", "Langue", "Idioma", "Idioma", "Bahasa", "Язык", "言語", "언어", "语言" };
        public static string DugmeYazisi { get { int i = Array.IndexOf(Diller, Kod); return i < 0 ? Kod : DilSozcugu[i] + ": " + Adlar[i]; } }
        /// Sıradaki dil (ayarlardaki düğme dilleri sırayla gezer).
        public static string Sonraki { get { int i = Array.IndexOf(Diller, Kod); return Diller[(i + 1) % Diller.Length]; } }
        const string AnDil = "ayar.dil";
        static Dictionary<string, string> tablo; // seçili dilin anahtar → metin
        static string kod;

        /// Seçili dil kodu ("tr" / "en").
        public static string Kod { get { if (kod == null) Yukle(); return kod; } }
        public static bool Turkce => Kod == "tr";
        public static event Action Degisti;

        public static string T(string anahtar, string turkce)
        {
            if (!Application.isPlaying || string.IsNullOrEmpty(anahtar)) return turkce;
            if (tablo == null) Yukle();
            return tablo.TryGetValue(anahtar, out var s) && !string.IsNullOrEmpty(s) ? s : turkce;
        }

        public static string F(string anahtar, string turkce, params object[] arg) => string.Format(T(anahtar, turkce), arg);

        public static void Ayarla(string yeni)
        {
            if (Array.IndexOf(Diller, yeni) < 0 || yeni == Kod) return;
            PlayerPrefs.SetString(AnDil, yeni); PlayerPrefs.Save();
            kod = yeni; TabloOku();
            Degisti?.Invoke();
        }

        static void Yukle()
        {
            kod = PlayerPrefs.GetString(AnDil, CihazDili());
            if (Array.IndexOf(Diller, kod) < 0) kod = "en";
            TabloOku();
        }

        /// Cihazın dili desteklenenlerdense o, değilse İngilizce.
        static string CihazDili()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Turkish: return "tr";
                case SystemLanguage.German: return "de";
                case SystemLanguage.French: return "fr";
                case SystemLanguage.Spanish: return "es";
                case SystemLanguage.Portuguese: return "pt-BR";
                case SystemLanguage.Indonesian: return "id";
                case SystemLanguage.Russian: case SystemLanguage.Ukrainian: case SystemLanguage.Belarusian: return "ru";
                case SystemLanguage.Japanese: return "ja";
                case SystemLanguage.Korean: return "ko";
                case SystemLanguage.Chinese: case SystemLanguage.ChineseSimplified: case SystemLanguage.ChineseTraditional: return "zh-Hans";
                default: return "en";
            }
        }

        static void TabloOku()
        {
            DilFontu.Uygula(kod);
            tablo = new Dictionary<string, string>();
            if (kod == "tr") return; // Türkçe koddaki metindir
            var dosya = Resources.Load<TextAsset>("Dil/Arayuz");
            if (dosya == null) return;
            var satirlar = CsvOku(dosya.text);
            if (satirlar.Count == 0) return;
            int sutun = satirlar[0].IndexOf(kod);
            for (int i = 1; i < satirlar.Count && sutun > 0; i++)
            {
                var r = satirlar[i];
                if (r.Count > sutun && r[0].Length > 0) tablo[r[0]] = r[sutun];
            }
            Resources.UnloadAsset(dosya);
        }

        /// Basit CSV (tırnaklı alan, "" kaçışı, alan içinde satır sonu).
        static List<List<string>> CsvOku(string metin)
        {
            var sonuc = new List<List<string>>(); var satir = new List<string>(); var alan = new StringBuilder();
            bool tirnak = false;
            for (int i = 0; i < metin.Length; i++)
            {
                char c = metin[i];
                if (tirnak)
                {
                    if (c == '"') { if (i + 1 < metin.Length && metin[i + 1] == '"') { alan.Append('"'); i++; } else tirnak = false; }
                    else alan.Append(c);
                }
                else if (c == '"') tirnak = true;
                else if (c == ',') { satir.Add(alan.ToString()); alan.Clear(); }
                else if (c == '\n' || c == '\r')
                {
                    if (c == '\r' && i + 1 < metin.Length && metin[i + 1] == '\n') i++;
                    satir.Add(alan.ToString()); alan.Clear(); sonuc.Add(satir); satir = new List<string>();
                }
                else if (c != '﻿') alan.Append(c);
            }
            if (alan.Length > 0 || satir.Count > 0) { satir.Add(alan.ToString()); sonuc.Add(satir); }
            return sonuc;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { tablo = null; kod = null; Degisti = null; }
    }
}
