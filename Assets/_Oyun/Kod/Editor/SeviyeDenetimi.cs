using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bütün seviyelerin veri denetimi (2026-12-14, 40 seviye): durum/kaza bağları, kimliklerin odada bulunması,
    /// başarıya ulaşan yol, ipucu, metinler, yerleşimin oda sınırı içinde olması. Oyun açılmadan hataları yakalar.
    /// Sonuç konsola ve Loglar/SeviyeDenetimi.txt'ye yazılır.
    /// </summary>
    public static class SeviyeDenetimi
    {
        [MenuItem("Yaramaz/Seviye denetimi")]
        public static void Denetle()
        {
            var liste = AssetDatabase.LoadAssetAtPath<BolumListesi>("Assets/_Oyun/Resources/BolumListesi.asset");
            var rapor = new StringBuilder(); int hataSay = 0, uyariSay = 0;
            for (int i = 0; i < liste.bolumler.Length; i++)
            {
                var b = liste.bolumler[i];
                var hatalar = new List<string>(); var uyarilar = new List<string>();
                if (b == null) { rapor.AppendLine($"#{i + 1}: SEVİYE YOK"); hataSay++; continue; }
                Seviye(b, hatalar, uyarilar);
                hataSay += hatalar.Count; uyariSay += uyarilar.Count;
                rapor.AppendLine($"#{i + 1} {b.name} ({b.gorev?.turkce}): {hatalar.Count} hata, {uyarilar.Count} uyarı");
                foreach (var h in hatalar) rapor.AppendLine("   HATA  " + h);
                foreach (var u in uyarilar) rapor.AppendLine("   uyarı " + u);
            }
            rapor.Insert(0, $"Seviye denetimi: {liste.bolumler.Length} seviye, {hataSay} hata, {uyariSay} uyarı\n");
            System.IO.Directory.CreateDirectory("Loglar");
            System.IO.File.WriteAllText("Loglar/SeviyeDenetimi.txt", rapor.ToString(), Encoding.UTF8);
            if (hataSay > 0) Debug.LogError(rapor.ToString()); else Debug.Log(rapor.ToString());
        }

        /// Nokta, seviyenin yan oda kutusunun (adı "YanOda" içeren yerleşim, 3,2 x 3,2 m) içinde mi.
        static bool YanOdada(BolumVerisi b, Vector3 p)
        {
            foreach (var y in b.yerlesimler)
                if (y.prefab != null && y.prefab.name.Contains("YanOda") && Mathf.Abs(p.x - y.konum.x) <= 1.75f && Mathf.Abs(p.z - y.konum.z) <= 1.75f) return true;
            return false;
        }

        static void Seviye(BolumVerisi b, List<string> H, List<string> U)
        {
            if (b.oda == null) H.Add("oda yok");
            if (b.gorev == null || string.IsNullOrEmpty(b.gorev.turkce)) H.Add("görev metni yok");
            if (b.bitisYazisi == null || string.IsNullOrEmpty(b.bitisYazisi.turkce)) U.Add("bitiş yazısı yok");
            if (b.gorevSimge == null) U.Add("görev simgesi yok");
            if (b.durumlar == null || b.durumlar.Length == 0) { H.Add("durum yok"); return; }

            // sahnedeki kimlikler: oda + yerleşim prefablarının bütün Etkilesimli'leri (yerleşim kimliği kök kimliği değiştirir)
            var kimlik = new HashSet<string> { "cocuk", "yer", "yuksek", "alcak" };
            void Topla(GameObject p, string kok)
            {
                if (p == null) return;
                var hepsi = p.GetComponentsInChildren<Etkilesimli>(true);
                var kokE = p.GetComponent<Etkilesimli>();
                foreach (var e in hepsi)
                {
                    if (!string.IsNullOrEmpty(e.kimlik)) kimlik.Add(e.kimlik);
                    if (e is Acilir a && !string.IsNullOrEmpty(a.kapaliYer)) kimlik.Add(a.kapaliYer);
                }
                if (kokE != null && !string.IsNullOrEmpty(kok)) kimlik.Add(kok);
                // oyun sırasında doğan kimlikler (çubuk takılınca "baloncuk", dolunca "doluKap"...): bileşenlerin kimlik alanları
                foreach (var mb in p.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null) continue;
                    foreach (var f in mb.GetType().GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance))
                    {
                        var ad = f.Name.ToLowerInvariant();
                        if (!(ad.Contains("kimlik") || ad.Contains("dolu") || ad.StartsWith("olayesya"))) continue; // olayEsya: bileşenin yayınladığı olayın eşyası (PopUpTetik, YuzSilme)
                        if (f.FieldType == typeof(string) && f.GetValue(mb) is string v && v.Length > 0) kimlik.Add(v);
                        else if (f.FieldType == typeof(string[]) && f.GetValue(mb) is string[] dz) foreach (var x in dz) if (!string.IsNullOrEmpty(x)) kimlik.Add(x);
                    }
                }
            }
            Topla(b.oda, null);
            var s = b.odaSiniri;
            if (b.yerlesimler != null)
                foreach (var y in b.yerlesimler)
                {
                    if (y.prefab == null) { H.Add($"yerleşimde prefab yok (kimlik {y.kimlik})"); continue; }
                    Topla(y.prefab, y.kimlik);
                    // yerleşim durumundaki olay eşyaları (PopUpTetik/AkisHedefi "olayEsya=kurdele", 2026-12-19): oyun sırasında yayınlanır
                    if (!string.IsNullOrEmpty(y.durum))
                        foreach (var parca in y.durum.Split(';'))
                        {
                            int e = parca.IndexOf('='); if (e <= 0) continue;
                            var k = parca.Substring(0, e).Trim();
                            if (k == "olayEsya" || k == "etkiKimlik") kimlik.Add(parca.Substring(e + 1).Trim());
                        }
                    var p = y.konum;
                    // KAM 2 yan oda kutusu (D2_YanOda, Dünya 2/3 iki oda deseni B): kutu ve içindekiler ana odanın sınırı dışında durur
                    if (b.kamera2Yeri != Vector3.zero && YanOdada(b, p)) continue;
                    if (p.x < s.x - 0.35f || p.x > s.y + 0.35f || p.z < s.z - 0.35f || p.z > s.w + 0.35f) U.Add($"{y.prefab.name} oda sınırı dışında {p}");
                }
            var cp = b.cocukYeri;
            if (cp.x < s.x || cp.x > s.y || cp.z < s.z || cp.z > s.w) H.Add($"çocuk oda dışında {cp}");
            if (b.cocukElinde != null) Topla(b.cocukElinde, null);

            var durumlar = new Dictionary<string, Durum>();
            foreach (var d in b.durumlar) { if (durumlar.ContainsKey(d.kimlik)) H.Add("aynı durum iki kez: " + d.kimlik); durumlar[d.kimlik] = d; }
            var kazalar = new HashSet<string>();
            if (b.kazalar != null)
                foreach (var k in b.kazalar)
                {
                    kazalar.Add(k.kimlik);
                    if (k.yazi == null || string.IsNullOrEmpty(k.yazi.turkce)) H.Add("kaza metni yok: " + k.kimlik);
                    if (!string.IsNullOrEmpty(k.kirilan) && !kimlik.Contains(k.kirilan)) H.Add($"kaza {k.kimlik}: kırılan '{k.kirilan}' sahnede yok");
                    if (!string.IsNullOrEmpty(k.nereye) && !kimlik.Contains(k.nereye)) H.Add($"kaza {k.kimlik}: nereye '{k.nereye}' sahnede yok");
                }
            if (!durumlar.ContainsKey(b.ilkDurum ?? "")) H.Add("ilk durum yok: " + b.ilkDurum);

            // erişilebilirlik ve başarıya ulaşma
            var ulasilan = new HashSet<string>(); var sira = new Queue<string>(); bool basari = false;
            if (durumlar.ContainsKey(b.ilkDurum ?? "")) { sira.Enqueue(b.ilkDurum); ulasilan.Add(b.ilkDurum); }
            while (sira.Count > 0)
            {
                var d = durumlar[sira.Dequeue()];
                if (d.varinca == Varis.Basari) basari = true;
                if (d.oyalanma > 0f && !string.IsNullOrEmpty(d.oyalaninca) && durumlar.ContainsKey(d.oyalaninca) && ulasilan.Add(d.oyalaninca)) sira.Enqueue(d.oyalaninca);
                foreach (var g in d.gecisler ?? new Gecis[0])
                {
                    if (g.sonuc == Sonuc.Basari) basari = true;
                    if (g.sonuc == Sonuc.SonrakiDurum && !string.IsNullOrEmpty(g.sonraki) && durumlar.ContainsKey(g.sonraki) && ulasilan.Add(g.sonraki)) sira.Enqueue(g.sonraki);
                }
            }
            if (b.anneSure > 0f) basari = true; // anne sayacı biterse kaza yoksa başarı (sistem 8)
            if (!basari) H.Add("başarıya ulaşan yol yok");
            foreach (var d in b.durumlar)
            {
                string on = $"durum {d.kimlik}: ";
                if (!ulasilan.Contains(d.kimlik)) U.Add(on + "hiçbir yoldan ulaşılmıyor");
                if (!string.IsNullOrEmpty(d.hedef) && !kimlik.Contains(d.hedef)) H.Add(on + $"hedef '{d.hedef}' sahnede yok");
                if (!string.IsNullOrEmpty(d.hayvan) && !kimlik.Contains(d.hayvan)) H.Add(on + $"hayvan '{d.hayvan}' yok");
                if (!string.IsNullOrEmpty(d.hayvanHedef) && !kimlik.Contains(d.hayvanHedef)) H.Add(on + $"hayvan hedefi '{d.hayvanHedef}' yok");
                if (d.niyetSimge == null) U.Add(on + "niyet simgesi yok");
                if ((d.varinca == Varis.Kaza || d.sure > 0f || d.agirCekim > 0f) && !string.IsNullOrEmpty(d.sureDolunca) && !kazalar.Contains(d.sureDolunca)) H.Add(on + $"sureDolunca kazası '{d.sureDolunca}' yok");
                if (d.varinca == Varis.Kaza && string.IsNullOrEmpty(d.sureDolunca)) H.Add(on + "varınca kaza ama sureDolunca boş");
                if (d.oyalanma > 0f && (string.IsNullOrEmpty(d.oyalaninca) || b.DurumBul(d.oyalaninca) == null)) H.Add(on + $"oyalanınca durumu '{d.oyalaninca}' yok");
                foreach (var g in d.gecisler ?? new Gecis[0])
                {
                    string gs = on + $"geçiş {g.olay} {g.esya}→{g.yer}: ";
                    foreach (var e in (g.esya ?? "").Split('|')) if (e.Length > 0 && !kimlik.Contains(e)) H.Add(gs + $"eşya '{e}' sahnede yok");
                    if (!string.IsNullOrEmpty(g.yer) && g.olay == OlayTuru.Konuldu && !kimlik.Contains(g.yer)) (g.sonuc == Sonuc.Kaza ? U : H).Add(gs + $"yer '{g.yer}' sahnede yok"); // kaza geçişinde yalnız ölü dal: uyarı
                    if (g.sonuc == Sonuc.Kaza && !g.erken && !kazalar.Contains(g.kaza ?? "")) H.Add(gs + $"kaza '{g.kaza}' yok");
                    if (g.sonuc == Sonuc.SonrakiDurum && !g.erken && !durumlar.ContainsKey(g.sonraki ?? "")) H.Add(gs + $"sonraki durum '{g.sonraki}' yok");
                }
                // bekleme durumunda yalnız ipucu yazısı da ipucudur ("bekle" ipucu; Sv02, 2026-12-26: Yn30/Yp36/Yp38)
                bool ipucu = (d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0) || !string.IsNullOrEmpty(d.ipucuEsya) || !string.IsNullOrEmpty(d.ipucuYer) || !string.IsNullOrEmpty(d.ipucuYazisi?.turkce);
                bool bitis = d.varinca == Varis.Basari && (d.gecisler == null || d.gecisler.Length == 0);
                if (!ipucu && !bitis) U.Add(on + "ipucu yok");
                if (d.ipucuAdimlari != null)
                    foreach (var a in d.ipucuAdimlari)
                    {
                        foreach (var e in (a.esya ?? "").Split('|')) if (e.Length > 0 && !kimlik.Contains(e)) H.Add(on + $"ipucu eşyası '{e}' yok");
                        if (!string.IsNullOrEmpty(a.yer) && !kimlik.Contains(a.yer)) H.Add(on + $"ipucu yeri '{a.yer}' yok");
                        if (a.yazi == null || string.IsNullOrEmpty(a.yazi.turkce)) U.Add(on + "ipucu adımının yazısı yok");
                    }
                if (!string.IsNullOrEmpty(d.ipucuEsya) && !kimlik.Contains(d.ipucuEsya.Split('|')[0])) H.Add(on + $"ipucu eşyası '{d.ipucuEsya}' yok");
                if (!string.IsNullOrEmpty(d.ipucuYer) && !kimlik.Contains(d.ipucuYer)) H.Add(on + $"ipucu yeri '{d.ipucuYer}' yok");
            }
        }
    }
}
