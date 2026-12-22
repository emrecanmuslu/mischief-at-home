using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Latin dışı diller için yedek yazı tipleri (2026-12-14): dil tablosundaki o dilin metinlerinde geçen harflerden durağan
    /// TMP atlası üretir (_Oyun/DilFontlari/Dil_&lt;kod&gt;; isteğe bağlı paket, DilFontPaketi). Kaynak Noto Sans TTF'ler (OFL) Fontlar/Diller'de durur, oyuna girmez
    /// (atlas durağan, kaynak bağı kesilir). Dil tablosu değişince yeniden çalıştırılır.
    /// </summary>
    public static class DilFontuUretici
    {
        const string Kaynak = "Assets/_Oyun/Fontlar/Diller/";
        const string Hedef = "Assets/_Oyun/DilFontlari/";
        const string Tablo = "Assets/_Oyun/Resources/Dil/Arayuz.csv";

        [MenuItem("Yaramaz/Dil yazı tiplerini üret")]
        public static void Uret()
        {
            Directory.CreateDirectory(Hedef);
            var satirlar = File.ReadAllLines(Tablo, Encoding.UTF8);
            var baslik = new List<string>(satirlar[0].TrimStart('﻿').Split(','));
            var diller = new (string kod, string ttf)[] { ("ru", "NotoSansJP-Regular"), ("ja", "NotoSansJP-Regular"), ("ko", "NotoSansKR-Regular"), ("zh-Hans", "NotoSansSC-Regular") };
            string tum = File.ReadAllText(Tablo, Encoding.UTF8);
            foreach (var (kod, ttf) in diller)
            {
                var font = AssetDatabase.LoadAssetAtPath<Font>(Kaynak + ttf + ".ttf");
                if (font == null) { Debug.LogError("[DilFontu] yok: " + ttf); continue; }
                // o dilin sütunundaki harfler + temel ASCII (sayı, noktalama); Latin harfleri Baloo'dan gelir ama yedek de bulundursun
                var harf = new HashSet<char>();
                for (char c = ' '; c <= '~'; c++) harf.Add(c);
                foreach (var c in "…“”‘’«»—–·•★！？。、，：；（）「」『』～・％×") harf.Add(c); // × : ebeveyn kapısı sorusu (A3e)
                int sutun = baslik.IndexOf(kod);
                foreach (var c in Sutun(tum, sutun)) if (!char.IsControl(c)) harf.Add(c);
                var sb = new StringBuilder(); foreach (var c in harf) sb.Append(c);

                string yol = Hedef + "Dil_" + kod + ".asset";
                // 2026-12-22: GUID korunur (Addressables grubu "Dil_<kod>" asset'i GUID ile tutar). Atlas önce geçici yola
                // yazılır, sonra dosya eskisinin üstüne kopyalanır; .meta (GUID) yerinde kalır.
                string gecici = Hedef + "Dil_" + kod + "_yeni.asset";
                bool varOlan = File.Exists(yol);
                AssetDatabase.DeleteAsset(gecici);
                if (!varOlan) gecici = yol;
                // atlas harf sayısına göre (performans 2026-12-14): az harfli dil (ru ~200) 1024'lük atlasa sığar; örnekleme boyu (56) aynı,
                // yazı keskinliği değişmez. Sığmazsa çoklu atlas ikinci sayfayı açar.
                int boy = harf.Count <= 300 ? 1024 : 2048;
                var fa = TMP_FontAsset.CreateFontAsset(font, 56, 6, GlyphRenderMode.SDFAA, boy, boy, AtlasPopulationMode.Dynamic, true);
                fa.name = "Dil_" + kod;
                fa.TryAddCharacters(sb.ToString(), out var eksik);
                if (!string.IsNullOrEmpty(eksik)) Debug.LogWarning($"[DilFontu] {kod}: yazı tipinde olmayan {eksik.Length} harf");
                fa.atlasPopulationMode = AtlasPopulationMode.Static;
                AssetDatabase.CreateAsset(fa, gecici);
                for (int i = 0; i < fa.atlasTextures.Length; i++)
                {
                    var t = fa.atlasTextures[i]; if (t == null) continue;
                    t.name = fa.name + " Atlas " + i; AssetDatabase.AddObjectToAsset(t, fa);
                    // durağan atlas oyunda okunmaz: CPU kopyası tutulmasın (bellek yarıya iner)
                    var tso = new SerializedObject(t); var okunur = tso.FindProperty("m_IsReadable");
                    if (okunur != null) { okunur.boolValue = false; tso.ApplyModifiedPropertiesWithoutUndo(); }
                }
                fa.material.name = fa.name + " Material"; AssetDatabase.AddObjectToAsset(fa.material, fa);
                // kaynak TTF oyuna girmesin (durağan atlas onu kullanmaz)
                var so = new SerializedObject(fa);
                var p = so.FindProperty("m_SourceFontFile"); if (p != null) { p.objectReferenceValue = null; so.ApplyModifiedPropertiesWithoutUndo(); }
                EditorUtility.SetDirty(fa);
                AssetDatabase.SaveAssets();
                if (gecici != yol)
                {
                    // CreateAsset ana nesneyi (ve ondan adlanan atlas/malzemeyi) …_yeni diye adlandırır; ad DilFontu'nda kimlik
                    File.WriteAllText(yol, File.ReadAllText(gecici).Replace("Dil_" + kod + "_yeni", "Dil_" + kod));
                    AssetDatabase.DeleteAsset(gecici);
                    AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
                }
                Debug.Log($"[DilFontu] {kod}: {harf.Count} harf, {fa.atlasTextures.Length} atlas ({boy})");
            }
            AssetDatabase.SaveAssets();
        }

        /// CSV'nin bir sütunundaki bütün metinler (tırnaklı alan, satır içi virgül).
        static IEnumerable<char> Sutun(string metin, int sutun)
        {
            if (sutun < 0) yield break;
            int alan = 0; bool tirnak = false, ilkSatir = true;
            for (int i = 0; i < metin.Length; i++)
            {
                char c = metin[i];
                if (tirnak)
                {
                    if (c == '"') { if (i + 1 < metin.Length && metin[i + 1] == '"') { if (alan == sutun && !ilkSatir) yield return '"'; i++; } else tirnak = false; }
                    else if (alan == sutun && !ilkSatir) yield return c;
                }
                else if (c == '"') tirnak = true;
                else if (c == ',') alan++;
                else if (c == '\n') { alan = 0; ilkSatir = false; }
                else if (c != '\r' && alan == sutun && !ilkSatir) yield return c;
            }
        }
    }
}
