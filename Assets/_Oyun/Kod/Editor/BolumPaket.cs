using System.Collections.Generic;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build.AnalyzeRules;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bölüm varlık paketi (Revize 4, kullanıcı kararı 2026-12-20): bölümlerin oda prefabları "Bolum_Odalar", eşya/mobilya ve çocuğun
    /// elindeki prefablar "Bolum_Esyalar" Addressables grubuna (her prefab ayrı paket: bir bölüm yalnız kendi prefablarını açar,
    /// bırakınca paket bellekten tamamen çıkar). Birden çok prefabın ortak kullandığı model/doku/malzeme "Bolum_Ortak" grubuna
    /// (ayrı paketler; çift kopya olmasın). Adres = Prefablar/ altındaki yol (ör. "Oda/Salon"); oyun GUID ile yükler (PrefabRef).
    /// Bölüm listesi değişince (yeni seviye, yeni eşya) yeniden çalıştırılır; tekrar çalıştırmak güvenlidir. Kaza izleri
    /// Resources'ta kalır (bu paketin dışında).
    /// Meta Ev (2026-12-21): Prefablar/Ev altındaki ada dekoru ve Dekor_ modelleri "Ev_Modeller" (adres "Ev/<ad>"), eşya ve şekil
    /// yapısı modellerinden bölümlerde kullanılmayanlar "Ev_Esyalar" grubuna (bölümle ortak olanlar Bolum_Esyalar'da kalır, tek
    /// kopya). Ortak bağımlılıklar yine Bolum_Ortak'a. Katalog küçük resimleri ve oda/eşya verisi Resources/Ev'de kalır (hafif;
    /// modellere doğrudan bağ yok, PrefabRef).
    /// </summary>
    public static class BolumPaket
    {
        public const string GrupOda = "Bolum_Odalar", GrupEsya = "Bolum_Esyalar", GrupOrtak = "Bolum_Ortak", GrupEvModel = "Ev_Modeller", GrupEvEsya = "Ev_Esyalar";
        const string EvModelKok = "Assets/_Oyun/Prefablar/Ev", EvOdaKok = "Assets/_Oyun/Resources/Ev/Odalar";
        const string Kok = "Assets/_Oyun/Prefablar/";

        [MenuItem("Yaramaz/Entegrasyon/Bölüm varlık paketini kur")]
        public static void KurMenu() => Debug.Log("[BolumPaket] " + Kur());

        public static string Kur(bool ortak = true)
        {
            var s = AddressableAssetSettingsDefaultObject.Settings;
            if (s == null) return "Addressables ayarı yok";
            var l = AssetDatabase.LoadAssetAtPath<BolumListesi>("Assets/_Oyun/Resources/BolumListesi.asset");
            if (l == null) return "BolumListesi yok";
            var odalar = new HashSet<string>(); var esyalar = new HashSet<string>();
            foreach (var b in l.bolumler)
            {
                if (b == null) continue;
                if (!PrefabRef.Bos(b.oda)) odalar.Add(b.oda.AssetGUID);
                if (!PrefabRef.Bos(b.cocukElinde)) esyalar.Add(b.cocukElinde.AssetGUID);
                if (b.yerlesimler != null) foreach (var y in b.yerlesimler) if (y != null && !PrefabRef.Bos(y.prefab)) esyalar.Add(y.prefab.AssetGUID);
            }
            esyalar.ExceptWith(odalar);
            var go = Grup(s, GrupOda); var ge = Grup(s, GrupEsya);
            int n1 = Doldur(s, go, odalar), n2 = Doldur(s, ge, esyalar);
            // Meta Ev
            var evModel = new HashSet<string>(AssetDatabase.FindAssets("t:Prefab", new[] { EvModelKok }));
            var evEsya = new HashSet<string>();
            foreach (var g in AssetDatabase.FindAssets("t:EvOdasi", new[] { EvOdaKok }))
            {
                var o = AssetDatabase.LoadAssetAtPath<EvOdasi>(AssetDatabase.GUIDToAssetPath(g)); if (o == null) continue;
                if (o.esyalar != null) foreach (var e in o.esyalar) if (e != null && !PrefabRef.Bos(e.model)) evEsya.Add(e.model.AssetGUID);
                if (o.sekiller != null) foreach (var sk in o.sekiller) if (sk?.yapilar != null) foreach (var y in sk.yapilar) if (y != null && !PrefabRef.Bos(y.model)) evEsya.Add(y.model.AssetGUID);
            }
            evModel.ExceptWith(odalar); evModel.ExceptWith(esyalar);
            evEsya.ExceptWith(odalar); evEsya.ExceptWith(esyalar); evEsya.ExceptWith(evModel);
            int n3 = Doldur(s, Grup(s, GrupEvModel), evModel), n4 = Doldur(s, Grup(s, GrupEvEsya), evEsya);
            string ek = $", {GrupEvModel}: {n3}, {GrupEvEsya}: {n4}";
            if (ortak) ek += OrtakAyir(s);
            s.SetDirty(AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
            AssetDatabase.SaveAssets();
            return $"{GrupOda}: {n1} oda, {GrupEsya}: {n2} prefab{ek}";
        }

        internal static AddressableAssetGroup Grup(AddressableAssetSettings s, string ad)
        {
            var g = s.FindGroup(ad);
            if (g == null) g = s.CreateGroup(ad, false, false, true, null, typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
            var b = g.GetSchema<BundledAssetGroupSchema>();
            if (b != null)
            {
                b.BundleMode = BundledAssetGroupSchema.BundlePackingMode.PackSeparately;
                b.IncludeInBuild = true;
                b.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
                b.BuildPath.SetVariableByName(s, AddressableAssetSettings.kLocalBuildPath);
                b.LoadPath.SetVariableByName(s, AddressableAssetSettings.kLocalLoadPath);
                EditorUtility.SetDirty(b);
            }
            var c = g.GetSchema<ContentUpdateGroupSchema>(); if (c != null) { c.StaticContent = false; EditorUtility.SetDirty(c); }
            return g;
        }

        /// Gruba istenen GUID'leri koyar, artık kullanılmayanları çıkarır.
        static int Doldur(AddressableAssetSettings s, AddressableAssetGroup g, HashSet<string> guidler)
        {
            foreach (var e in new List<AddressableAssetEntry>(g.entries)) if (!guidler.Contains(e.guid)) s.RemoveAssetEntry(e.guid, false);
            foreach (var guid in guidler)
            {
                var yol = AssetDatabase.GUIDToAssetPath(guid);
                if (string.IsNullOrEmpty(yol)) { Debug.LogWarning("[BolumPaket] kayıp prefab " + guid); continue; }
                var e = s.CreateOrMoveEntry(guid, g, false, false);
                var adres = yol.StartsWith(Kok) ? yol.Substring(Kok.Length) : yol;
                e.address = adres.EndsWith(".prefab") ? adres.Substring(0, adres.Length - 7) : adres;
            }
            return g.entries.Count;
        }

        /// Çift kopya denetimi (Analyze "Check Duplicate Bundle Dependencies"): birden çok pakete giren gizli bağımlılıklar
        /// Bolum_Ortak grubuna taşınır (ayrı paketler). Önce eski ortak grup boşaltılır, böylece artık ortak olmayan varlık kalmaz.
        static string OrtakAyir(AddressableAssetSettings s)
        {
            var go = Grup(s, GrupOrtak);
            foreach (var e in new List<AddressableAssetEntry>(go.entries)) s.RemoveAssetEntry(e.guid, false);
            // ortak varlıkların kendi ortakları da (ör. modellerin gömülü varsayılan malzemesi) çıkana dek tekrarlanır
            for (int tur = 0; tur < 4; tur++)
            {
                var kural = new CheckBundleDupeDependencies();
                kural.ClearAnalysis();
                kural.RefreshAnalysis(s);
                kural.FixIssues(s);
                kural.ClearAnalysis();
                var gecici = s.FindGroup("Duplicate Asset Isolation");
                if (gecici == null) break;
                foreach (var e in new List<AddressableAssetEntry>(gecici.entries))
                {
                    var y = s.CreateOrMoveEntry(e.guid, go, false, false);
                    y.address = "Ortak/" + System.IO.Path.GetFileName(AssetDatabase.GUIDToAssetPath(e.guid));
                }
                s.RemoveGroup(gecici);
            }
            return $", {GrupOrtak}: {go.entries.Count} ortak varlık";
        }

        /// Analyze: üç çift kopya kuralının sonucu (paketler arası, Resources ile, sahne ile).
        [MenuItem("Yaramaz/Entegrasyon/Bölüm paketi çift kopya denetimi")]
        public static void DenetleMenu() => Debug.Log("[BolumPaket] " + Denetle());

        public static string Denetle()
        {
            var s = AddressableAssetSettingsDefaultObject.Settings;
            var sb = new System.Text.StringBuilder();
            foreach (var k in new AnalyzeRule[] { new CheckBundleDupeDependencies(), new CheckResourcesDupeDependencies(), new CheckSceneDupeDependencies() })
            {
                k.ClearAnalysis();
                var r = k.RefreshAnalysis(s);
                int n = 0; var ornek = new List<string>();
                foreach (var x in r) { if (x.resultName == "No issues found") continue; n++; if (ornek.Count < 12) ornek.Add(x.resultName); }
                sb.AppendLine($"{k.ruleName}: {n}");
                foreach (var o in ornek) sb.AppendLine("   " + o);
                k.ClearAnalysis();
            }
            return sb.ToString();
        }

        /// Android içerik derlemesi (yalnız Addressables paketleri; oyunun APK'sı değil), etkin platform değişmeden. Sonuç ve paket
        /// boyutları ../MischiefAtHome_Derleme/Kontrol/addressables_android.txt dosyasına yazılır.
        [MenuItem("Yaramaz/Entegrasyon/Bölüm paketi Android içerik derlemesi")]
        public static void AndroidIcerik()
        {
            const string rapor = "C:/Users/User/Desktop/development/MischiefAtHome_Derleme/Kontrol/addressables_android.txt";
            var s = AddressableAssetSettingsDefaultObject.Settings;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            string sonuc;
            try
            {
                var girdi = new UnityEditor.AddressableAssets.Build.AddressablesDataBuilderInput(s, new BuildPlayerOptions { target = BuildTarget.Android, targetGroup = BuildTargetGroup.Android });
                var m = typeof(AddressableAssetSettings).GetMethod("BuildPlayerContent", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static, null,
                    new[] { typeof(UnityEditor.AddressableAssets.Build.AddressablesPlayerBuildResult).MakeByRefType(), typeof(UnityEditor.AddressableAssets.Build.AddressablesDataBuilderInput) }, null);
                var arg = new object[] { null, girdi };
                m.Invoke(null, arg);
                var r = (UnityEditor.AddressableAssets.Build.AddressablesPlayerBuildResult)arg[0];
                var sb = new System.Text.StringBuilder();
                sb.AppendLine($"hedef=Android sure={sw.Elapsed.TotalSeconds:F0}s hata={(string.IsNullOrEmpty(r.Error) ? "yok" : r.Error)} cikti={r.OutputPath}");
                long top = 0; var gruplar = new Dictionary<string, (int n, long b)>();
                if (r.AssetBundleBuildResults != null)
                    foreach (var b in r.AssetBundleBuildResults)
                    {
                        var fi = new System.IO.FileInfo(b.FilePath); long n = fi.Exists ? fi.Length : 0; top += n;
                        var g = b.SourceAssetGroup != null ? b.SourceAssetGroup.Name : "?";
                        gruplar.TryGetValue(g, out var v); gruplar[g] = (v.n + 1, v.b + n);
                    }
                sb.AppendLine($"paket={r.AssetBundleBuildResults?.Count} toplam={top / 1024} KB");
                foreach (var kv in gruplar) sb.AppendLine($"  {kv.Key}: {kv.Value.n} paket, {kv.Value.b / 1024} KB");
                if (r.AssetBundleBuildResults != null)
                    foreach (var b in r.AssetBundleBuildResults)
                    {
                        var fi = new System.IO.FileInfo(b.FilePath);
                        if (fi.Exists && fi.Length > 300 * 1024) sb.AppendLine($"  büyük: {fi.Name} {fi.Length / 1024} KB");
                    }
                sonuc = sb.ToString();
            }
            catch (System.Exception e) { sonuc = "istisna: " + e; }
            System.IO.File.WriteAllText(rapor, sonuc);
            Debug.Log("[BolumPaket] " + sonuc.Split('\n')[0]);
        }
    }
}
