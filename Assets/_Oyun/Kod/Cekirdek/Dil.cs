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
        public static readonly string[] Diller = { "tr", "en" };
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
            kod = PlayerPrefs.GetString(AnDil, Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en");
            if (Array.IndexOf(Diller, kod) < 0) kod = "en";
            TabloOku();
        }

        static void TabloOku()
        {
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
