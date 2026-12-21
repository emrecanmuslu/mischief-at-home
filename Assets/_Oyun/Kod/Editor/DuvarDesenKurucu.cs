using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Duvar renk ve desenleri (2026-12-21, kullanıcı onaylı; GDD "Duvar renk ve desenleri"). Menü: Yaramaz/Entegrasyon/Duvar desenlerini kur.
    /// 1) Dokular (Araclar/Doku/duvar_desen.py üretir → Malzemeler/DuvarDesen): Repeat, mip, en çok 512, Android/iOS ASTC 6×6;
    ///    kart resimleri (Kart/) sprite, 256; sekme simgesi ev_kagit ev_sekil ayarlarıyla.
    /// 2) Desen başına tek paylaşılan malzeme DuvarDesen_<kimlik>.mat (Yaramaz/DuvarDesen, _BaseMap_ST = 1/karo).
    /// 3) Resources/DuvarDesenListesi (fiyat, karo, oda havuzu, ortalama renk, kontrast, kart) — Araclar/.../desenler.json'dan.
    /// 4) Addressables "Duvar_Desen" grubu (adres "Duvar/<kimlik>", ayrı paketler: bölüm yalnız kendi desenini yükler).
    /// 5) Bölüm bağlama (BolumVerisi.duvarDesen), oda şekli bağlaması gibi belirlenimli:
    ///    - Dünya 1'in ilk 5 bölümü ve dış mekânlar (bahçe, balkon, veranda, plaj) düz kalır;
    ///    - bölüm adının sabit karmasıyla yaklaşık yarısı desenli, desen oda tipinin havuzundan;
    ///    - aynı oda tipinin bir önceki desenli bölümündeki desen tekrar edilmez;
    ///    - bulmacanın asıl nesnesi (durum hedefi / geçiş eşyası / ipucu adımı) duvara asılıysa desen yok;
    ///    - okunurluk: duvara asılı her eşyanın rengi desenin ortalama renginden Lab ΔE ≥ 10 (yoksa o desen reddedilir).
    ///    Sonuç Loglar/DuvarDesen.txt. Idempotent; oda şekilleri yeniden uygulanınca (OdaSekilleriniUygula) yeniden çalışır.
    /// </summary>
    public static class DuvarDesenKurucu
    {
        const string Kaynak = "Araclar/Doku/duvar_desen/desenler.json";
        const string Klasor = "Assets/_Oyun/Malzemeler/DuvarDesen";
        const string ListeYolu = "Assets/_Oyun/Resources/DuvarDesenListesi.asset";
        public const string Grup = "Duvar_Desen";
        const float EsikDeltaE = 10f;

        /// Oda tipi → desen havuzu (sıra seçimde kullanılır).
        static readonly Dictionary<string, string[]> Havuz = new()
        {
            ["Mutfak"] = new[] { "duzAdacayi", "kareli", "puantiye", "ekose", "cizgili", "duzKrem" },
            ["Salon"] = new[] { "cizgili", "cicekli", "lambri", "ekose", "zikzak", "duzAdacayi" },
            ["CocukOdasi"] = new[] { "yildizli", "puantiye", "duzGulKurusu", "cicekli" },
            ["Koridor"] = new[] { "zikzak", "cizgili", "lambri", "ekose", "duzAdacayi", "duzKrem" },
            ["Banyo"] = new[] { "dalga", "duzKrem", "duzAdacayi" },
            ["EbeveynOdasi"] = new[] { "cicekli", "duzGulKurusu", "lambri", "duzKrem" },
            ["CatiGaraj"] = new[] { "zikzak", "cizgili", "duzKrem" },
        };

        [System.Serializable] class JDesen { public int no; public string kimlik, adTr, adEn, dosya; public int fiyat; public float[] karo_m; public float[] ortalama; public float kontrast; }
        [System.Serializable] class JListe { public JDesen[] l; }

        [MenuItem("Yaramaz/Entegrasyon/Duvar desenlerini kur")]
        public static void Menu() => Debug.Log("[DuvarDesen] " + Kur());

        public static string Kur()
        {
            if (!System.IO.File.Exists(Kaynak)) return "desenler.json yok (python -I Araclar/Doku/duvar_desen.py .)";
            var j = JsonUtility.FromJson<JListe>("{\"l\":" + System.IO.File.ReadAllText(Kaynak) + "}");
            AssetDatabase.Refresh();
            var shader = Shader.Find("Yaramaz/DuvarDesen"); if (shader == null) return "Yaramaz/DuvarDesen gölgelendiricisi yok";
            var liste = AssetDatabase.LoadAssetAtPath<DuvarDesenListesi>(ListeYolu);
            if (liste == null) { liste = ScriptableObject.CreateInstance<DuvarDesenListesi>(); AssetDatabase.CreateAsset(liste, ListeYolu); }
            var desenler = new List<DuvarDesen>(); var malzemeler = new List<string>();
            foreach (var d in j.l)
            {
                string yol = $"{Klasor}/{d.dosya}", kart = $"{Klasor}/Kart/DK{d.no:00}_{d.kimlik}.png";
                DokuAyarla(yol, false); DokuAyarla(kart, true);
                var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
                string my = $"{Klasor}/DuvarDesen_{d.kimlik}.mat";
                var m = AssetDatabase.LoadAssetAtPath<Material>(my);
                if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, my); }
                m.shader = shader; m.SetTexture("_BaseMap", tex);
                m.SetTextureScale("_BaseMap", new Vector2(1f / d.karo_m[0], 1f / d.karo_m[1])); m.SetTextureOffset("_BaseMap", Vector2.zero);
                m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", 0.12f); m.SetFloat("_Metallic", 0f);
                m.enableInstancing = true; EditorUtility.SetDirty(m);
                malzemeler.Add(AssetDatabase.AssetPathToGUID(my));
                var odalar = new List<string>(); foreach (var kv in Havuz) if (System.Array.IndexOf(kv.Value, d.kimlik) >= 0) odalar.Add(kv.Key);
                desenler.Add(new DuvarDesen
                {
                    kimlik = d.kimlik, fiyat = d.fiyat, karo = new Vector2(d.karo_m[0], d.karo_m[1]), odalar = odalar.ToArray(),
                    ortalama = new Color(d.ortalama[0], d.ortalama[1], d.ortalama[2], 1f), kontrast = d.kontrast,
                    kart = AssetDatabase.LoadAssetAtPath<Sprite>(kart),
                });
            }
            liste.desenler = desenler.ToArray(); EditorUtility.SetDirty(liste);
            SimgeAyarla();
            // Addressables
            var s = AddressableAssetSettingsDefaultObject.Settings;
            string ek = "";
            if (s != null)
            {
                var g = BolumPaket.Grup(s, Grup);
                foreach (var e in new List<UnityEditor.AddressableAssets.Settings.AddressableAssetEntry>(g.entries)) if (!malzemeler.Contains(e.guid)) s.RemoveAssetEntry(e.guid, false);
                for (int i = 0; i < malzemeler.Count; i++) { var e = s.CreateOrMoveEntry(malzemeler[i], g, false, false); e.address = "Duvar/" + j.l[i].kimlik; }
                s.SetDirty(UnityEditor.AddressableAssets.Settings.AddressableAssetSettings.ModificationEvent.BatchModification, null, true, true);
                ek = $", {Grup}: {g.entries.Count}";
            }
            AssetDatabase.SaveAssets();
            // ev arayüzü simgesi (EvArayuz.sekmeKagit)
            var ea = AssetDatabase.LoadAssetAtPath<EvArayuz>("Assets/_Oyun/Resources/Ev/EvArayuz.asset");
            if (ea != null) { ea.sekmeKagit = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Oyun/Arayuz/Doku/Simgeler/ev_kagit.png"); EditorUtility.SetDirty(ea); }
            var b = BolumleriBagla();
            AssetDatabase.SaveAssets();
            return $"{desenler.Count} desen{ek}; {b}";
        }

        static void DokuAyarla(string yol, bool kart)
        {
            var ti = AssetImporter.GetAtPath(yol) as TextureImporter; if (ti == null) { Debug.LogWarning("[DuvarDesen] doku yok: " + yol); return; }
            if (kart) { ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single; ti.mipmapEnabled = false; ti.wrapMode = TextureWrapMode.Clamp; ti.maxTextureSize = 256; }
            else { ti.textureType = TextureImporterType.Default; ti.mipmapEnabled = true; ti.wrapMode = TextureWrapMode.Repeat; ti.anisoLevel = 2; ti.filterMode = FilterMode.Trilinear; ti.maxTextureSize = 512; }
            ti.sRGBTexture = true; ti.alphaSource = TextureImporterAlphaSource.None;
            foreach (var p in new[] { "Android", "iPhone" })
            {
                var ps = ti.GetPlatformTextureSettings(p); ps.overridden = true; ps.maxTextureSize = kart ? 256 : 512; ps.format = TextureImporterFormat.ASTC_6x6;
                ti.SetPlatformTextureSettings(ps);
            }
            ti.SaveAndReimport();
        }

        static void SimgeAyarla()
        {
            const string yol = "Assets/_Oyun/Arayuz/Doku/Simgeler/ev_kagit.png", ornek = "Assets/_Oyun/Arayuz/Doku/Simgeler/ev_sekil.png";
            var ti = AssetImporter.GetAtPath(yol) as TextureImporter; var oi = AssetImporter.GetAtPath(ornek) as TextureImporter;
            if (ti == null || oi == null) return;
            var a = new TextureImporterSettings(); oi.ReadTextureSettings(a); ti.SetTextureSettings(a);
            foreach (var p in new[] { "Android", "iPhone", "Standalone" }) { var ps = oi.GetPlatformTextureSettings(p); ps.name = p; ti.SetPlatformTextureSettings(ps); }
            ti.SaveAndReimport();
        }

        // ================================================= bölüm bağlama =================================================
        public static string BolumleriBagla()
        {
            var l = AssetDatabase.LoadAssetAtPath<BolumListesi>("Assets/_Oyun/Resources/BolumListesi.asset");
            var dl = AssetDatabase.LoadAssetAtPath<DuvarDesenListesi>(ListeYolu);
            if (l == null || dl == null) return "liste yok";
            var ort = new Dictionary<string, Color>(); foreach (var d in dl.desenler) ort[d.kimlik] = d.ortalama;
            var sb = new StringBuilder();
            sb.AppendLine("Duvar desenleri — " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            sb.AppendLine($"Kural: ilk 5 bölüm ve dış mekân düz; ~yarısı desenli (ad karması); oda havuzu; aynı oda tipinde arka arkaya aynı desen yok; asıl bulmaca nesnesi duvarda → düz; duvara asılı eşya ile ΔE ≥ {EsikDeltaE}.");
            sb.AppendLine();
            var son = new Dictionary<string, string>(); var say = new Dictionary<string, int>();
            int no = 0, desenli = 0, uygun = 0;
            foreach (var b in l.bolumler)
            {
                no++; if (b == null) continue;
                string onceki = b.duvarDesen ?? "", secim = "", not;
                string tip = b.oda != null ? OdaTipi(b.oda.name) : "";
                if (no <= 5) not = "ilk 5 bölüm";
                else if (!Havuz.TryGetValue(tip, out var havuz)) not = "dış mekân / havuz yok";
                else
                {
                    uygun++;
                    uint h = Karma(b.name);
                    var asili = AsiliEsyalar(b, out string asil);
                    if (asil != null) not = "asıl nesne duvarda: " + asil;
                    else if (h % 100 >= 64) not = "düz (karma)";
                    else
                    {
                        son.TryGetValue(tip, out var once);
                        var red = new List<string>();
                        for (int i = 0; i < havuz.Length; i++)
                        {
                            var k = havuz[(int)((h / 100 + (uint)i) % (uint)havuz.Length)];
                            if (k == once) { red.Add(k + ":tekrar"); continue; }
                            string cak = null;
                            if (ort.TryGetValue(k, out var oc)) foreach (var (ad, c) in asili) { float de = DeltaE(oc, c); if (de < EsikDeltaE) { cak = $"{ad} ΔE {de:F1}"; break; } }
                            if (cak != null) { red.Add(k + ":" + cak); continue; }
                            secim = k; break;
                        }
                        not = secim != "" ? $"desen (asılı eşya {asili.Count})" : "uygun desen yok";
                        if (red.Count > 0) not += " · reddedilen: " + string.Join(", ", red);
                    }
                }
                if (secim != "") { son[tip] = secim; desenli++; say[secim] = say.TryGetValue(secim, out var n) ? n + 1 : 1; }
                if (onceki != secim) { b.duvarDesen = secim; EditorUtility.SetDirty(b); }
                sb.AppendLine($"{no,3} {b.name,-24} {tip,-12} {(secim == "" ? "-" : secim),-13} {not}");
            }
            sb.AppendLine();
            sb.Append($"Desenli: {desenli}/{uygun} uygun bölüm ({no} toplam). Desen sayıları:");
            foreach (var kv in say) sb.Append($" {kv.Key} {kv.Value};");
            sb.AppendLine();
            System.IO.Directory.CreateDirectory("Loglar");
            System.IO.File.WriteAllText("Loglar/DuvarDesen.txt", sb.ToString(), new UTF8Encoding(false));
            return $"desenli {desenli}/{uygun} (Loglar/DuvarDesen.txt)";
        }

        static string OdaTipi(string prefabAdi) { int i = prefabAdi.IndexOf('_'); return i > 0 ? prefabAdi.Substring(0, i) : prefabAdi; }

        static uint Karma(string s) { uint h = 2166136261; foreach (char c in s) { h ^= c; h *= 16777619; } return h; }

        /// Duvara asılı eşyalar (oda prefabı + yerleşimler): duvar düzlemine 0,3 m'den yakın, ortası 0,8 m'den yüksek, 1,6 m'den küçük.
        /// Ayrıca bulmacada anılan bir eşya duvara asılıysa adını döndürür (asil).
        static List<(string ad, Color renk)> AsiliEsyalar(BolumVerisi b, out string asil)
        {
            asil = null;
            var sonuc = new List<(string, Color)>();
            var anilan = new HashSet<string>();
            if (b.durumlar != null)
                foreach (var d in b.durumlar)
                {
                    if (d == null) continue;
                    Ekle(anilan, d.hedef);
                    if (d.gecisler != null) foreach (var g in d.gecisler) if (g != null) { Ekle(anilan, g.esya); Ekle(anilan, g.yer); }
                    foreach (var a in KusBakisi.Adimlar(d)) if (a != null) { Ekle(anilan, a.esya); Ekle(anilan, a.yer); }
                }
            var s = b.odaSiniri;
            // yakin/kalin: duvar düzlemine uzaklık ve duvara dik kalınlık sınırı (okunurluk için geniş, "asıl nesne" için yalnız duvara takılı)
            bool Asili(Bounds x, float yakin = 0.3f, float kalin = 0.4f)
            {
                var c = x.center; var z = x.size;
                if (c.y < 0.8f || Mathf.Max(z.x, Mathf.Max(z.y, z.z)) > 1.6f) return false;
                float dx = Mathf.Min(Mathf.Abs(c.x - s.x), Mathf.Abs(c.x - s.y)), dz = Mathf.Min(Mathf.Abs(c.z - s.z), Mathf.Abs(c.z - s.w));
                return dx < yakin && z.x < kalin || dz < yakin && z.z < kalin;
            }
            bool Takili(Bounds x) => Asili(x, 0.14f, 0.16f); // saat, ayna, sigorta kutusu, düğme, interkom, pencere camı (raftaki/tezgâhtaki eşya değil)
            // oda prefabı
            var oda = b.oda != null ? b.oda.Kaynak : null;
            if (oda != null)
            {
                foreach (var e in oda.GetComponentsInChildren<Etkilesimli>(true))
                    if (!string.IsNullOrEmpty(e.kimlik) && anilan.Contains(e.kimlik) && Sinir(e.transform, Matrix4x4.identity, out var eb) && Takili(eb)) asil ??= e.kimlik;
                foreach (Transform c in oda.transform)
                {
                    var ad = c.name;
                    if (ad.StartsWith("Duvar") || ad.StartsWith("Supurgelik") || ad.StartsWith("Karo") || ad.StartsWith("Bordur") || ad.StartsWith("Fayans") || ad.StartsWith("Zemin") || ad.StartsWith("Tavan") || ad.StartsWith("Sekil") || ad.StartsWith("Derz") || ad.StartsWith("Kapi") || ad.StartsWith("DisKapi")) continue; // kapı ve kasası duvar rengine yakın olabilir (eşya değil)
                    if (Sinir(c, Matrix4x4.identity, out var cb) && Asili(cb)) sonuc.Add((ad, Renk(c, default)));
                }
            }
            // yerleşimler
            if (b.yerlesimler != null)
                foreach (var y in b.yerlesimler)
                {
                    var p = y?.prefab != null ? y.prefab.Kaynak : null; if (p == null) continue;
                    var m = Matrix4x4.TRS(y.konum, Quaternion.Euler(0f, y.aci, 0f), Vector3.one);
                    if (!Sinir(p.transform, m, out var yb) || !Asili(yb)) continue;
                    string k = !string.IsNullOrEmpty(y.kimlik) ? y.kimlik : p.TryGetComponent<Etkilesimli>(out var e) ? e.kimlik : p.name;
                    if (!string.IsNullOrEmpty(k) && anilan.Contains(k) && Takili(yb)) asil ??= k;
                    sonuc.Add((k ?? p.name, Renk(p.transform, y.renk)));
                }
            return sonuc;
        }

        static void Ekle(HashSet<string> h, string s) { if (string.IsNullOrEmpty(s)) return; foreach (var p in s.Split('|')) if (p.Length > 0) h.Add(p); }

        /// Prefab varlığındaki ağların sınırı (kökün yerel uzayında, sonra m ile).
        static bool Sinir(Transform t, Matrix4x4 m, out Bounds b)
        {
            b = default; bool var_ = false; var kok = t.root;
            foreach (var mf in t.GetComponentsInChildren<MeshFilter>(true))
            {
                Bounds mb;
                if (mf.TryGetComponent<Kutu3B>(out var k)) mb = new Bounds(Vector3.zero, k.boyut);
                else if (mf.sharedMesh != null) mb = mf.sharedMesh.bounds; else continue;
                var mat = m * kok.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                var c = mat.MultiplyPoint3x4(mb.center); var e = mb.extents;
                var ax = mat.MultiplyVector(new Vector3(e.x, 0, 0)); var ay = mat.MultiplyVector(new Vector3(0, e.y, 0)); var az = mat.MultiplyVector(new Vector3(0, 0, e.z));
                var ext = new Vector3(Mathf.Abs(ax.x) + Mathf.Abs(ay.x) + Mathf.Abs(az.x), Mathf.Abs(ax.y) + Mathf.Abs(ay.y) + Mathf.Abs(az.y), Mathf.Abs(ax.z) + Mathf.Abs(ay.z) + Mathf.Abs(az.z));
                var x = new Bounds(c, ext * 2f);
                if (!var_) { b = x; var_ = true; } else b.Encapsulate(x);
            }
            return var_;
        }

        /// Eşyanın ortalama rengi: yerleşim rengi (alfa > 0) ya da çizicilerin _BaseColor'ı × Kutu3B rengi.
        static Color Renk(Transform t, Color yerRenk)
        {
            if (yerRenk.a > 0f) return new Color(yerRenk.r, yerRenk.g, yerRenk.b, 1f);
            Vector3 top = Vector3.zero; int n = 0;
            foreach (var r in t.GetComponentsInChildren<Renderer>(true))
            {
                Color c = Color.white;
                if (r.sharedMaterial != null && r.sharedMaterial.HasProperty("_BaseColor")) c = r.sharedMaterial.GetColor("_BaseColor");
                if (r.TryGetComponent<Kutu3B>(out var k)) c *= k.renk;
                top += new Vector3(c.r, c.g, c.b); n++;
            }
            if (n == 0) return Color.gray;
            top /= n; return new Color(top.x, top.y, top.z, 1f);
        }

        static Vector3 Lab(Color c)
        {
            float L(float v) => v <= 0.04045f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
            float r = L(c.r), g = L(c.g), b = L(c.b);
            float x = (r * 0.4124f + g * 0.3576f + b * 0.1805f) / 0.95047f, y = r * 0.2126f + g * 0.7152f + b * 0.0722f, z = (r * 0.0193f + g * 0.1192f + b * 0.9505f) / 1.08883f;
            float F(float v) => v > 0.008856f ? Mathf.Pow(v, 1f / 3f) : 7.787f * v + 16f / 116f;
            float fx = F(x), fy = F(y), fz = F(z);
            return new Vector3(116f * fy - 16f, 500f * (fx - fy), 200f * (fy - fz));
        }

        static float DeltaE(Color a, Color b) => Vector3.Distance(Lab(a), Lab(b));
    }
}
