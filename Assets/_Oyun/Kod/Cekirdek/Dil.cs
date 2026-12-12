using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Yaramaz
{
    /// <summary>
    /// Ekranda görünen her metin buradan geçer: Dil.T("anahtar", "Türkçe metin").
    /// Unity Localization'daki "Arayuz" tablosunda karşılığı varsa o, yoksa verilen Türkçe metin döner.
    /// Eksik anahtarlar editörde "Yaramaz/Dil/Tabloyu Güncelle" ile koddan taranıp tabloya eklenir.
    /// </summary>
    public static class Dil
    {
        public const string Tablo = "Arayuz";

        public static string T(string anahtar, string turkce)
        {
            if (!Application.isPlaying) return turkce;
            try
            {
                if (LocalizationSettings.HasSettings && LocalizationSettings.InitializationOperation.IsDone)
                {
                    var s = LocalizationSettings.StringDatabase.GetLocalizedString(Tablo, anahtar);
                    if (!string.IsNullOrEmpty(s) && !s.StartsWith("No translation found")) return s;
                }
            }
            catch { }
            return turkce;
        }

        public static string F(string anahtar, string turkce, params object[] arg) => string.Format(T(anahtar, turkce), arg);
    }
}
