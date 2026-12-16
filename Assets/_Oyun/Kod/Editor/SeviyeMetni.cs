using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Metinle seviye tanımı (2026-12-16, büyük işler 5; 250+ seviye üretimi). Her seviye (BolumVerisi) okunur bir JSON
    /// dosyasıdır: Assets/_Oyun/SeviyeMetinleri/&lt;ad&gt;.json (oyuna girmez). Varlık bağlantıları (eşya prefabı, simge,
    /// oda) "@Assets/…yol" ya da alt varlıksa "@Assets/…yol#ad" yazılır. Yeni seviye: benzer bir seviyenin dosyası kopyalanır,
    /// düzenlenir, "İçe aktar" ile BolumVerisi kurulur/güncellenir ve listede yoksa sona eklenir.
    /// Özel mekanikli seviyelerin kendi bileşenleri (SahneKurucu kodu) yine kodla kurulur; metin, verinin kendisidir.
    /// </summary>
    public static class SeviyeMetni
    {
        public const string Klasor = "Assets/_Oyun/SeviyeMetinleri", VeriKlasor = "Assets/_Oyun/Resources/Bolumler";
        static readonly Regex RefRx = new(@"\{\s*""fileID""\s*:\s*(-?\d+),\s*""guid""\s*:\s*""([0-9a-f]{32})"",\s*""type""\s*:\s*\d+\s*\}");
        static readonly Regex YolRx = new(@"""@([^""#]+)(?:#([^"":]*):([^""]*))?""");

        [MenuItem("Yaramaz/Seviye metni/Hepsini dışa aktar")]
        public static void HepsiniDisa()
        {
            Directory.CreateDirectory(Klasor);
            int n = 0;
            foreach (var g in AssetDatabase.FindAssets("t:BolumVerisi", new[] { VeriKlasor }))
            {
                var v = AssetDatabase.LoadAssetAtPath<BolumVerisi>(AssetDatabase.GUIDToAssetPath(g));
                File.WriteAllText(Path.Combine(Klasor, v.name + ".json"), Disa(v)); n++;
            }
            AssetDatabase.Refresh();
            Debug.Log($"[SeviyeMetni] {n} seviye dışa aktarıldı → {Klasor}");
        }

        [MenuItem("Yaramaz/Seviye metni/Hepsini içe aktar")]
        public static void HepsiniIceri()
        {
            int n = 0; var hatalar = new System.Text.StringBuilder();
            foreach (var f in Directory.GetFiles(Klasor, "*.json"))
            {
                string h = Iceri(f); if (h == null) n++; else hatalar.AppendLine(Path.GetFileName(f) + ": " + h);
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[SeviyeMetni] {n} seviye içe aktarıldı" + (hatalar.Length > 0 ? "\n" + hatalar : ""));
        }

        /// BolumVerisi → JSON (bağlantılar okunur yol: "@yol" ya da alt varlık "@yol#ad:Tür").
        public static string Disa(BolumVerisi v)
        {
            string j = EditorJsonUtility.ToJson(v, true);
            return RefRx.Replace(j, m =>
            {
                long id = long.Parse(m.Groups[1].Value);
                string yol = AssetDatabase.GUIDToAssetPath(m.Groups[2].Value);
                if (string.IsNullOrEmpty(yol)) return m.Value; // kayıp bağlantı olduğu gibi kalır
                var ana = AssetDatabase.LoadMainAssetAtPath(yol);
                if (ana != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ana, out _, out long aid) && aid == id) return "\"@" + yol + "\"";
                foreach (var x in AssetDatabase.LoadAllAssetsAtPath(yol))
                    if (x != null && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(x, out _, out long xid) && xid == id)
                        return "\"@" + yol + "#" + x.name + ":" + x.GetType().Name + "\"";
                return m.Value;
            });
        }

        /// JSON dosyası → BolumVerisi (yoksa kurulur, listede yoksa eklenir). Hata yoksa null.
        public static string Iceri(string dosya)
        {
            string ad = Path.GetFileNameWithoutExtension(dosya), j = File.ReadAllText(dosya), hata = null;
            j = YolRx.Replace(j, m =>
            {
                string yol = m.Groups[1].Value;
                Object o = null;
                if (!m.Groups[2].Success) o = AssetDatabase.LoadMainAssetAtPath(yol);
                else foreach (var x in AssetDatabase.LoadAllAssetsAtPath(yol))
                        if (x != null && x.name == m.Groups[2].Value && x.GetType().Name == m.Groups[3].Value) { o = x; break; }
                if (o == null || !AssetDatabase.TryGetGUIDAndLocalFileIdentifier(o, out string guid, out long id))
                { hata ??= "bulunamadı: " + m.Value; return "{\"instanceID\":0}"; }
                return $"{{\"fileID\":{id},\"guid\":\"{guid}\",\"type\":{(AssetDatabase.IsNativeAsset(o) ? 2 : 3)}}}";
            });
            if (hata != null) return hata;
            string yer = $"{VeriKlasor}/{ad}.asset";
            var v = AssetDatabase.LoadAssetAtPath<BolumVerisi>(yer);
            if (v == null) { v = ScriptableObject.CreateInstance<BolumVerisi>(); AssetDatabase.CreateAsset(v, yer); }
            EditorJsonUtility.FromJsonOverwrite(j, v);
            v.name = ad;
            EditorUtility.SetDirty(v);
            var l = Resources.Load<BolumListesi>("BolumListesi");
            if (l != null && System.Array.IndexOf(l.bolumler, v) < 0)
            {
                ArrayUtility.Add(ref l.bolumler, v); EditorUtility.SetDirty(l);
                Debug.Log($"[SeviyeMetni] {ad} listenin sonuna eklendi (sıra: {l.bolumler.Length})");
            }
            return null;
        }
    }
}
