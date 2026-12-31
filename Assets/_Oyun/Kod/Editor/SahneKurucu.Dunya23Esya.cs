using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 2/3 eşya ve mobilya prefabları (2026-12-19; Tasarim/Dunya2_40Bolum_Plani.md §4, Tasarim/Dunya3_40Bolum_Plani.md §4).
    /// FBX'ler Araclar/Blender/dunya2|dunya3 → Assets/_Oyun/Modeller/Esya/ kopyalanır; parça renkleri FBX malzemesinden okunur.
    /// Model ölçüsü FBX'ten gelir (Blender'da plana göre üretildi); çarpıştırıcılar modelin sınırından hesaplanır.
    /// Prefablar ELLE düzenlenmez: yalnız bu kurucu üretir (idempotent, her çalıştırmada baştan yazılır).
    /// Mobilya/D2_YanOda burada değil (SahneKurucu.Dunya23Oda.cs).
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Entegrasyon/Dünya 2-3 eşyalarını kur")]
        public static void Dunya23EsyalariKurMenu() => Debug.Log("[D23] " + Dunya23EsyalariKur());

        public static string Dunya23EsyalariKur()
        {
            // Play modunda bileşenlerin Awake'i (TuzakFirlatici ölçeği sıfırlar, SismeEsya söndürür) prefaba işlenirdi
            if (EditorApplication.isPlayingOrWillChangePlaymode) return "Dünya 2-3 eşyaları: Play modunda kurulmaz, önce Play'den çık.";
            var sb = new System.Text.StringBuilder();
            var isler = new (string ad, System.Action kur)[]
            {
                // ---- Dünya 2 eşyaları
                ("D2_ElPompasi", D2ElPompasi), ("D2_BisikletPompasi", D2BisikletPompasi), ("D2_SismeMinder", D2SismeMinder), ("D2_SismeHavuz", D2SismeHavuz), ("D2_ParfumSisesi", D2Parfum),
                ("D2_UykuMaskesi", D2UykuMaskesi), ("D2_Firilak", D2Firilak), ("D2_TatilValizi", D2TatilValizi), ("D2_GunesGozlugu", D2GunesGozlugu),
                ("D2_RuzgarCani", D2RuzgarCani), ("D2_MandalKutu", D2MandalKutu), ("D2_MaketGemi", D2MaketGemi), ("D2_KusYemligi", D2KusYemligi),
                ("D2_Tornavida", D2Tornavida), ("D2_MekanikRobot", D2MekanikRobot), ("D2_BoyaKutusu", D2BoyaKutusu), ("D2_MasaVantilator", D2MasaVantilator), ("D2_MasaVantilatorTasinir", D2MasaVantilatorTasinir),
                ("D2_KurabiyeTepsi", D2KurabiyeTepsi), ("D2_SoganSepeti", D2SoganSepeti), ("D2_MakyajCantasi", D2MakyajCantasi), ("D2_UcluPriz", D2UcluPriz),
                ("D2_BuharliCam", D2BuharliCam), ("D2_KaraTahta", D2KaraTahta), ("D2_LavantaKesesi", D2LavantaKesesi), ("D2_KampCadir", D2KampCadir),
                // ---- Dünya 2 mobilya
                ("D2_CiftYatak", D2CiftYatak), ("D2_MakyajMasasi", D2MakyajMasasi), ("D2_CalismaTezgahi", D2CalismaTezgahi), ("D2_KilerRafi", D2KilerRafi),
                ("D2_UtuMasasi", () => { D23Dekor("D2_UtuMasasi"); UtuMasasiFisli(); }), ("D2_KurutmaAski", () => D23Dekor("D2_KurutmaAski")),
                ("D2_Kosul", D2Kosul),
                ("D2_KopukMakinesi", D2KopukMakinesi), ("D2_KopukGolu", D2KopukGolu), ("D2_BaloncukAsasi", D2BaloncukAsasi), // Seviye 44 (2026-12-27): çamaşır odası
                ("D2_AcikYemlik", D2AcikYemlik), ("D2_BalkonMasasi", D2BalkonMasasi), // Seviye 45 (2026-12-27): balkon masası, üstünde açık yemlik + serçeler
                // ---- Dünya 3 eşyaları
                ("D3_LastikTipa", D3LastikTipa), ("D3_SuKovasiDerin", D3SuKovasi), ("D3_DuvarMuslugu", D3DuvarMuslugu), ("D3_DarBoru", D3DarBoru), ("D3_Dedektor", D3Dedektor),
                ("D3_KumTepecigi", D3KumTepecigi), ("D3_OyuncakYengec", D3OyuncakYengec), ("D3_YayliPalyaco", D3YayliPalyaco), ("D3_EskiRadyo", D3EskiRadyo),
                ("D3_Telsiz", D3Telsiz), ("D3_FincanKulesi", D3FincanKulesi), ("D3_CamFanus", D3CamFanus), ("D3_Kumbara", D3Kumbara),
                ("D3_ElAynasi", D3ElAynasi), ("D3_GolgeLambasi", D3GolgeLambasi), ("D3_PelusTavsan", D3PelusTavsan), ("D3_PelusBalina", D3PelusBalina),
                ("D3_PlastikTekne", D3PlastikTekne), ("D3_PlajCantasi", D3PlajCantasi), ("D3_DenizKabugu", D3DenizKabugu), ("D3_GunesSapkasi", D3GunesSapkasi),
                ("D3_KagitUcak", D3KagitUcak), // 2026-12-28: Seviye 103 kâğıt uçak (çocuğun elinde)
                ("D3_Oklava", D3Oklava), ("D3_LimonSikacagi", D3LimonSikacagi), // çeşitlendirme 81–100 (2026-12-28): S95, S82
                ("D3_Kuvet", D3Kuvet), // bölüm sapması (2026-12-20): 101/111 derin kova yerine gerçek küvet
                // ---- bölüm sapmaları (2026-12-20): ikame modellerin gerçekleri ve eklenen gizliler
                ("D3_Gramofon", D3Gramofon), ("D3_Tirmik", D3Tirmik), ("D3_Pusula", D3Pusula), ("D3_DenizYildizi", D3DenizYildizi),
                ("D3_AileAlbumu", D3AileAlbumu), ("D3_OyuncakDinozor", D3OyuncakDinozor), ("D2_Yumurta", D2Yumurta),
                ("D2_DisMacunu", D2DisMacunu), ("D2_DisFircasi", D2DisFircasi), ("D2_ProjeksiyonSaati", D2ProjeksiyonSaati),
                // ---- Dünya 3 mobilya
                ("D3_UyuyanBuyukanne", D3UyuyanBuyukanne), ("D3_Sezlong", D3Sezlong), ("D3_Ranza", D3Ranza), ("D3_Hamak", D3Hamak),
                ("D3_PlajSemsiyesi", () => D23Dekor("D3_PlajSemsiyesi", "Direk")), ("D3_CanSimidiDiregi", () => D23Dekor("D3_CanSimidiDiregi", "IskeleDiregi")),
                ("D3_PorselenVitrin", () => D23Dekor("D3_PorselenVitrin")),
            };
            int tamam = 0;
            foreach (var (ad, kur) in isler)
            {
                try { kur(); tamam++; }
                catch (System.Exception e) { sb.AppendLine(ad + ": HATA " + e.Message); Debug.LogException(e); }
            }
            AssetDatabase.SaveAssets();
            sb.Insert(0, $"Dünya 2-3 eşyaları: {tamam}/{isler.Length} prefab kuruldu.\n");
            foreach (var r in d23Rapor) sb.AppendLine(r);
            d23Rapor.Clear();
            return sb.ToString();
        }

        static readonly List<string> d23Rapor = new();

        // ================================================================== ortak yardımcılar

        /// Parçası ahşap malzemeyle boyanan modeller (FBX parça adı).
        static readonly HashSet<string> D23Ahsap = new()
        {
            "D2_CiftYatak/Iskelet", "D2_CalismaTezgahi/Tabla", "D2_KilerRafi/Direk", "D2_KilerRafi/Raflar", "D2_MaketGemi/Govde", "D2_KaraTahta/Cerceve",
            "D2_BuharliCam/Cerceve", "D2_RuzgarCani/Govde", "D2_MakyajMasasi/AynaCerceve", "D2_BoyaKutusu/FircaSap", "D2_Firilak/Sap", "D2_KusYemligi/Taban", "D2_BalkonMasasi/Ust", "D2_AcikYemlik/Tepsi",
            "D3_Sezlong/Iskelet", "D3_Ranza/Iskelet", "D3_Hamak/Iskelet", "D3_PlajSemsiyesi/Direk", "D3_CanSimidiDiregi/IskeleDiregi", "D3_FincanKulesi/Tepsi",
            "D3_Oklava/Govde", "D3_Oklava/Sap",
            "D3_GolgeLambasi/Govde", "D3_EskiRadyo/Govde", "D2_HazineSandigi/Govde", "D2_HazineKapak/Kapak", "D3_CamFanus/Taban", "D3_UyuyanBuyukanne/Koltuk", "D3_SuKovasiDerin/Tutamak",
        };

        static string D23Klasor(string fbx) => SapmaModelleri.Contains(fbx) ? "sapma_modeller" : fbx.StartsWith("D3_") ? "dunya3" : "dunya2";
        /// Bölüm sapmalarını kapatan modeller (2026-12-20, Araclar/Blender/sapma_modeller/uret_sapma.py)
        static readonly HashSet<string> SapmaModelleri = new()
        {
            "D3_Gramofon", "D3_Tirmik", "D3_Pusula", "D3_DenizYildizi", "D3_AileAlbumu", "D3_OyuncakDinozor",
            "D2_Yumurta", "D2_DisMacunu", "D2_DisFircasi", "D2_ProjeksiyonSaati",
        };

        /// FBX'i (yoksa) Araclar/Blender'dan kopyalar, parça renklerini FBX malzemesinden okuyup ModelEkle ile kurar.
        static Transform D23Model(Transform ust, string fbx, Vector3 yer = default, float aci = 0f)
        {
            string hedef = EsyaModelYolu + fbx + ".fbx";
            if (!File.Exists(hedef))
            {
                File.Copy($"Araclar/Blender/{D23Klasor(fbx)}/{fbx}.fbx", hedef);
                AssetDatabase.ImportAsset(hedef);
            }
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(hedef);
            if (model == null) throw new System.Exception("FBX yüklenemedi: " + hedef);
            var boya = new List<(string, Color, KM)>();
            foreach (var mr in model.GetComponentsInChildren<MeshRenderer>(true))
            {
                var m = mr.sharedMaterial; Color c = Color.white;
                if (m != null) c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
                c.a = 1f;
                string ad = mr.name; int n = ad.IndexOf('.'); if (n >= 0) ad = ad.Substring(0, n);
                boya.Add((ad, c, D23Ahsap.Contains(fbx + "/" + ad) ? KM.Ahsap : KM.Plastik));
            }
            var mdl = ModelEkle(ust, fbx, yer, aci, 1f, boya.ToArray());
            if (mdl == null) throw new System.Exception("Model eklenemedi: " + fbx);
            return mdl;
        }

        /// Çok alt ağlı karakter gövdesi (Anne_kaynak tabanlı büyükanne, karar 2026-12-27): ModelEkle tek renge boyadığı için gövde
        /// keçe/blob görünüyordu. Her alt ağ FBX'teki kendi rengini taşıyan kalıcı malzemeyi alır (Modeller/Buyukanne/), ModelRengi kalkar.
        static void D23CokMalzeme(Transform mdl, string parca, string fbx)
        {
            var t = mdl.Find(parca); if (t == null) { d23Rapor.Add($"{fbx}: '{parca}' yok (çok malzeme)"); return; }
            MeshRenderer kaynak = null;
            foreach (var r in AssetDatabase.LoadAssetAtPath<GameObject>(EsyaModelYolu + fbx + ".fbx").GetComponentsInChildren<MeshRenderer>(true))
                if (r.name == parca) kaynak = r;
            if (kaynak == null) return;
            const string klasor = "Assets/_Oyun/Modeller/Buyukanne";
            if (!AssetDatabase.IsValidFolder(klasor)) AssetDatabase.CreateFolder("Assets/_Oyun/Modeller", "Buyukanne");
            var ay = ArayuzAyarlari.Ornek; var km = kaynak.sharedMaterials; var mats = new Material[km.Length];
            for (int i = 0; i < km.Length; i++)
            {
                Color c = km[i].HasProperty("_BaseColor") ? km[i].GetColor("_BaseColor") : km[i].color;
                bool saydam = c.a < 0.5f;
                string yol = $"{klasor}/{km[i].name.Replace("Anne_", "Buyukanne_")}.mat";
                var mat = AssetDatabase.LoadAssetAtPath<Material>(yol);
                if (mat == null) { mat = new Material(saydam ? ay.plastikSaydam : ay.plastik); AssetDatabase.CreateAsset(mat, yol); }
                mat.SetColor("_BaseColor", saydam ? new Color(c.r, c.g, c.b, 0.25f) : new Color(c.r, c.g, c.b, 1f));
                EditorUtility.SetDirty(mat); mats[i] = mat;
            }
            if (t.TryGetComponent<ModelRengi>(out var mrk)) Object.DestroyImmediate(mrk);
            var mr = t.GetComponent<MeshRenderer>(); mr.SetPropertyBlock(null); mr.sharedMaterials = mats;
        }

        static Color D23Renk(Transform mdl, string parca)
        {
            var t = mdl.Find(parca); return t != null && t.TryGetComponent<ModelRengi>(out var r) ? r.renk : new Color(0.6f, 0.6f, 0.6f);
        }

        /// Modelin bu parçaları yoksa rapora yazar.
        static Transform D23Parca(Transform mdl, string parca, string fbx)
        {
            var t = mdl.Find(parca);
            if (t == null) d23Rapor.Add($"{fbx}: '{parca}' parçası FBX'te yok");
            return t;
        }

        /// Parçayı yarı saydam malzemeye geçirir.
        static void D23Saydam(Transform mdl, string parca, float alfa)
        {
            var t = mdl.Find(parca); var ay = ArayuzAyarlari.Ornek;
            if (t == null || ay == null || ay.plastikSaydam == null) return;
            var mr = t.GetComponent<MeshRenderer>(); mr.sharedMaterial = ay.plastikSaydam; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var r = t.GetComponent<ModelRengi>(); var c = r.renk; c.a = alfa; r.renk = c;
        }

        /// Parçaların ortak sınırı (kök yerel uzayında).
        static Bounds D23Sinir(Transform kok, Transform mdl, params string[] parcalar)
        {
            Bounds r = default; bool ilk = true;
            foreach (var mr in mdl.GetComponentsInChildren<MeshRenderer>(true))
            {
                if (parcalar != null && parcalar.Length > 0 && System.Array.IndexOf(parcalar, mr.name) < 0) continue;
                var b = KokYerel(kok, mr.bounds); if (ilk) { r = b; ilk = false; } else r.Encapsulate(b);
            }
            return r;
        }

        /// Parçaları kendi sınır merkezindeki yeni bir dönme noktasının altına alır (pervane, ayna, fırlayan palyaço).
        static Transform D23Pivot(Transform kok, Transform mdl, string ad, Vector3? nokta, params string[] parcalar)
        {
            var b = D23Sinir(kok, mdl, parcalar);
            var p = new GameObject(ad).transform; p.SetParent(mdl, false);
            p.position = kok.TransformPoint(nokta ?? b.center);
            foreach (var pc in parcalar) { var t = mdl.Find(pc); if (t != null) t.SetParent(p, true); }
            return p;
        }

        static BoxCollider D23Kutu(Transform kok, string ad, Bounds b, bool tabana = false)
        {
            if (tabana) { float ust = b.max.y; b.min = new Vector3(b.min.x, 0f, b.min.z); b.max = new Vector3(b.max.x, ust, b.max.z); }
            return KutuCarpisma(kok, ad, b.center, b.size);
        }

        /// Sabit (taşınmaz) etkileşimli eşya: kökte model sınırı kadar kutu çarpıştırıcı.
        static Bounds D23SabitCarpisma(Transform k, Transform mdl)
        {
            var b = D23Sinir(k, mdl);
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = b.center; c.size = b.size;
            return b;
        }

        /// İçi boş kap (kova, boru, havuz): taban + 4 duvar çarpıştırıcısı (eşya içine bırakılabilsin).
        static void D23Kap(Transform k, Bounds b, float duvar, float taban)
        {
            var kok = Bos("Carpisma", k, Vector3.zero, k.gameObject.layer);
            void K(string ad, Vector3 m, Vector3 s) { var c = kok.gameObject.AddComponent<BoxCollider>(); c.center = m; c.size = s; }
            K("Taban", new Vector3(b.center.x, taban / 2, b.center.z), new Vector3(b.size.x, taban, b.size.z));
            float h = b.max.y, y = h / 2;
            K("Sol", new Vector3(b.min.x + duvar / 2, y, b.center.z), new Vector3(duvar, h, b.size.z));
            K("Sag", new Vector3(b.max.x - duvar / 2, y, b.center.z), new Vector3(duvar, h, b.size.z));
            K("On", new Vector3(b.center.x, y, b.min.z + duvar / 2), new Vector3(b.size.x, h, duvar));
            K("Arka", new Vector3(b.center.x, y, b.max.z - duvar / 2), new Vector3(b.size.x, h, duvar));
        }

        /// Taşınabilir eşya (KucukEsya kalıbı): çarpıştırıcı model sınırından; buyut > 0 ise plandaki büyük boy.
        static SurukleEsya D23Tasinir(Transform k, Transform mdl, string kimlik, float kutle, PhysicsMaterial fizik, Color renk, float buyut = 0f, bool kirilgan = false)
        {
            var b = D23Sinir(k, mdl);
            float tutma = Mathf.Clamp(Mathf.Max(b.size.x, Mathf.Max(b.size.y, b.size.z)) * 0.5f + 0.03f, 0.1f, 0.35f);
            var s = KucukEsya(k, kimlik, b.center, b.size, tutma, kutle, fizik, renk);
            if (buyut > 0f) Buyut(k, buyut, kutle);
            s.kirilgan = kirilgan;
            return s;
        }

        static Yuva D23Yuva(Transform ust, string ad, string kimlik, Vector3 yer, float yaricap, params string[] kabul)
        {
            var y = Ekle<Yuva>(ust, ad, yer); y.kimlik = kimlik; y.yaricap = yaricap; y.kabul = kabul != null && kabul.Length > 0 ? kabul : null;
            y.isaret = B4Halka(y.transform, new Vector3(0, 0.004f, 0), Mathf.Clamp(yaricap * 1.6f, 0.2f, 0.5f));
            return y;
        }

        static PopUpTetik D23PopUp(Transform t, PopUpModu mod)
        {
            var p = t.gameObject.AddComponent<PopUpTetik>(); p.mod = mod; return p;
        }

        static void D23Kaydet(Transform k, string yol)
        {
            // Kaydet() kullanılmaz: KapaklariAcilirYap modeldeki "Kapak" parçasını (yaylı palyaço) dolap kapağına çevirirdi
            PrefabUtility.SaveAsPrefabAsset(k.gameObject, $"{PrefabKok}/{yol}.prefab");
            Object.DestroyImmediate(k.gameObject);
        }

        static PhysicsMaterial D23Plastik => FizikMalzemesi("Plastik", 0.35f, 0.5f);
        static PhysicsMaterial D23Kumas => FizikMalzemesi("Kumas", 0.05f, 0.9f);
        static PhysicsMaterial D23Metal => FizikMalzemesi("Metal", 0.2f, 0.5f);
        static PhysicsMaterial D23Seramik => FizikMalzemesi("Seramik", 0.08f, 0.6f);
        static PhysicsMaterial D23Lastik => FizikMalzemesi("Lastik", 0.55f, 0.6f);

        /// Basit taşınabilir eşya (yalnız model + SurukleEsya).
        static Transform D23BasitTasinir(string fbx, string kimlik, float kutle, PhysicsMaterial fizik, string renkParca, float buyut = 0f, bool kirilgan = false)
        {
            var k = YpKok(fbx); var m = D23Model(k, fbx);
            D23Tasinir(k, m, kimlik, kutle, fizik, D23Renk(m, renkParca), buyut, kirilgan);
            return k;
        }

        /// Sabit etkileşimli eşya + keçe pencere.
        static (Transform k, Transform m, PopUpTetik p) D23PopUpEsya(string fbx, string kimlik, PopUpModu mod)
        {
            var k = YpKok(fbx); var m = D23Model(k, fbx);
            D23SabitCarpisma(k, m);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = kimlik;
            return (k, m, D23PopUp(k, mod));
        }

        /// Yalnız dekor mobilya (tabloda yok): sabit, kutu çarpıştırıcı (verilirse yalnız o parçalar).
        static void D23Dekor(string fbx, params string[] parcalar)
        {
            var k = YpKok(fbx); var m = D23Model(k, fbx);
            D23Kutu(k, "Carpisma", D23Sinir(k, m, parcalar), true);
            D23Kaydet(k, "Mobilya/" + fbx);
        }

        // ================================================================== Dünya 2 eşyaları

        /// El pompası (34 cm): taşınır; dokununca Pompa penceresi; başarıda şişme minder şişer (seviye "olayEsya/etkiKimlik" ile havuz yapar).
        static void D2ElPompasi()
        {
            var k = YpKok("D2_ElPompasi"); var m = D23Model(k, "D2_ElPompasi");
            D23Tasinir(k, m, "elPompasi", 0.4f, D23Plastik, D23Renk(m, "Govde"));
            var p = D23PopUp(k, PopUpModu.Pompa); p.olayEsya = "sismeMinder"; p.etkiKimlik = "sismeMinder";
            D23Kaydet(k, "Esya/D2_ElPompasi");
        }

        /// Ayaklı bisiklet pompası (54 cm, 2026-12-28, Seviye 58): taşınır; dokununca Pompa penceresi "tur=bisiklet" (seviye durumu).
        static void D2BisikletPompasi()
        {
            var k = YpKok("D2_BisikletPompasi"); var m = D23Model(k, "D2_BisikletPompasi");
            D23Tasinir(k, m, "bisikletPompasi", 0.6f, D23Plastik, D23Renk(m, "Govde"));
            var p = D23PopUp(k, PopUpModu.Pompa); p.olayEsya = "sismeMinder"; p.etkiKimlik = "sismeMinder"; p.pompaTur = "bisiklet";
            D23Kaydet(k, "Esya/D2_BisikletPompasi");
        }

        static void D2SismeMinder()
        {
            var k = YpKok("D2_SismeMinder"); var m = D23Model(k, "D2_SismeMinder");
            D23Tasinir(k, m, "sismeMinder", 0.4f, D23Kumas, D23Renk(m, "Govde"));
            var s = k.gameObject.AddComponent<SismeEsya>(); s.govde = m; s.parcaRengi = D23Renk(m, "Govde");
            D23Kaydet(k, "Esya/D2_SismeMinder");
        }

        /// Şişme havuz (1,05 m): sabit; içi boş (eşya içine konur); hortumla su tutulunca "Dokunuldu sismeHavuz su".
        static void D2SismeHavuz()
        {
            var k = YpKok("D2_SismeHavuz"); var m = D23Model(k, "D2_SismeHavuz");
            var b = D23Sinir(k, m); D23Kap(k, b, 0.16f, 0.03f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "sismeHavuz";
            var s = k.gameObject.AddComponent<SismeEsya>(); s.govde = m; s.sonukKilitli = false; s.parcaRengi = D23Renk(m, "Govde");
            var h = k.gameObject.AddComponent<AkisHedefi>(); h.hava = false; h.su = true; h.sure = 1.2f; h.yaricap = 0.5f; h.olayEsya = "sismeHavuz"; h.olayYer = "su";
            D23Kaydet(k, "Esya/D2_SismeHavuz");
        }

        static void D2Parfum() => D23Kaydet(D23BasitTasinir("D2_ParfumSisesi", "parfum", 0.35f, D23Seramik, "Govde", 1.3f, true), "Esya/D2_ParfumSisesi");
        static void D2UykuMaskesi() => D23Kaydet(D23BasitTasinir("D2_UykuMaskesi", "uykuMaskesi", 0.06f, D23Kumas, "Govde", 1.3f), "Esya/D2_UykuMaskesi");
        static void D2Firilak() => D23Kaydet(D23BasitTasinir("D2_Firilak", "firilak", 0.08f, D23Plastik, "Kanat1"), "Esya/D2_Firilak");
        static void D2GunesGozlugu() => D23Kaydet(D23BasitTasinir("D2_GunesGozlugu", "gozluk", 0.08f, D23Plastik, "Cerceve", 1.3f), "Esya/D2_GunesGozlugu");
        static void D2MandalKutu() => D23Kaydet(D23BasitTasinir("D2_MandalKutu", "mandal", 0.12f, D23Plastik, "Mandal1"), "Esya/D2_MandalKutu");
        static void D2MaketGemi() => D23Kaydet(D23BasitTasinir("D2_MaketGemi", "gemi", 0.45f, D23Seramik, "Govde", 0f, true), "Esya/D2_MaketGemi");
        static void D2BoyaKutusu() => D23Kaydet(D23BasitTasinir("D2_BoyaKutusu", "boyaKutusu", 0.9f, D23Metal, "Boya", 0f, true), "Esya/D2_BoyaKutusu");
        static void D2KurabiyeTepsi() => D23Kaydet(D23BasitTasinir("D2_KurabiyeTepsi", "kurabiyeTepsi", 0.4f, D23Metal, "Kurabiye"), "Esya/D2_KurabiyeTepsi");
        static void D2SoganSepeti() => D23Kaydet(D23BasitTasinir("D2_SoganSepeti", "sogan", 0.3f, D23Kumas, "Sogan"), "Esya/D2_SoganSepeti");
        static void D2LavantaKesesi() => D23Kaydet(D23BasitTasinir("D2_LavantaKesesi", "lavanta", 0.08f, D23Kumas, "Kese"), "Esya/D2_LavantaKesesi");

        /// Tatil valizi: Fermuar penceresi (açar). Kilit de takılı (anahtar deliği "valizKilit"); kilitli seviye pencereyi
        /// "onKosulEsya=valizKilit;onKosulYer=acildi" durumuyla anahtara bağlar (varsayılan: kilitsiz açılır).
        static void D2TatilValizi()
        {
            var (k, m, p) = D23PopUpEsya("D2_TatilValizi", "tatilValizi", PopUpModu.Fermuar); p.fermuarAc = true;
            var b = D23Sinir(k, m);
            var on = Bos("KilitYeri", k, Vector3.zero, 0);
            KilitTak(k.gameObject, on, new Vector3(0.18f, b.max.y * 0.62f, b.min.z), "valizKilit");
            D23Kaydet(k, "Esya/D2_TatilValizi");
        }

        /// Rüzgâr çanı (asılı, sabit): üfleyici/hava akışı tutulunca "Dokunuldu ruzgarCani caldi".
        static void D2RuzgarCani()
        {
            var k = YpKok("D2_RuzgarCani"); var m = D23Model(k, "D2_RuzgarCani");
            D23SabitCarpisma(k, m);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "ruzgarCani";
            var h = k.gameObject.AddComponent<AkisHedefi>(); h.hava = true; h.su = false; h.sure = 1f; h.yaricap = 0.3f; h.olayEsya = "ruzgarCani"; h.olayYer = "caldi";
            D23Kaydet(k, "Esya/D2_RuzgarCani");
        }

        /// Kuş yemliği (sabit): önünde kuş yemi yuvası "yemlik" (kabul: kusYemi).
        static void D2KusYemligi()
        {
            var k = YpKok("D2_KusYemligi"); var m = D23Model(k, "D2_KusYemligi");
            var b = D23SabitCarpisma(k, m);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "kusYemligi";
            D23Yuva(k, "YemYeri", "yemlik", new Vector3(0, b.max.y + 0.02f, 0), 0.2f, "kusYemi", "yem"); // D2-1: S45 yerleşimi "yem"
            D23Kaydet(k, "Esya/D2_KusYemligi");
        }

        /// Tornavida: taşınır; dokununca Vida penceresi (sök).
        static void D2Tornavida()
        {
            var k = D23BasitTasinir("D2_Tornavida", "tornavida", 0.14f, D23Metal, "Sap", 1.4f);
            var p = D23PopUp(k, PopUpModu.Vida); p.yon = -1;
            D23Kaydet(k, "Esya/D2_Tornavida");
        }

        /// Kurmalı robot: taşınır; sırtındaki pil kapağına dokununca Vida penceresi; pil takılınca Kumanda gibi çalışır ve uyanıp yürür (RobotYuruyus).
        static void D2MekanikRobot()
        {
            var k = YpKok("D2_MekanikRobot"); var m = D23Model(k, "D2_MekanikRobot");
            D23Tasinir(k, m, "robot", 0.35f, D23Metal, D23Renk(m, "Govde"));
            var b = D23Sinir(k, m);
            // pil kapağı: sırtta (+z), kurma anahtarının yanında; ayrı çarpıştırıcı, PopUpTetik onda (GetComponentInParent ilk onu bulur)
            var kap = Bos("PilKapagi", k, new Vector3(0, b.center.y - 0.03f, b.max.z - 0.01f), 0);
            var kc = kap.gameObject.AddComponent<BoxCollider>(); kc.size = new Vector3(0.09f, 0.08f, 0.03f);
            var p = D23PopUp(kap, PopUpModu.Vida); p.yon = -1; p.olayEsya = "robotKapak";
            var py = Ekle<Yuva>(k, "PilYeri", new Vector3(0, b.center.y, b.max.z + 0.02f)); py.kimlik = "robotPil"; py.yaricap = 0.14f; py.kalici = true; py.kabul = new[] { "pil" }; py.verBalonu = true;
            var ku = k.gameObject.AddComponent<Kumanda>(); ku.pilYuva = py; ku.televizyon = "";
            // pil takılınca uyanıp çocuğa doğru yürür (2026-12-27): ışıklar göz paneli, kurma anahtarı döner
            var ry = k.gameObject.AddComponent<RobotYuruyus>();
            var goz = D23Parca(m, "GozPanel", "D2_MekanikRobot"); var gr = goz != null ? goz.GetComponent<Renderer>() : null;
            ry.isiklar = gr != null ? new[] { gr } : new Renderer[0];
            ry.kurma = D23Pivot(k, m, "KurmaMil", null, "Kurma");
            D23Kaydet(k, "Esya/D2_MekanikRobot");
        }

        /// Masa vantilatörü (sabit): önündeki "vantilatorOnu" yuvasına koku kaynağı konunca koku bulutu yayar; pervane döner.
        static void D2MasaVantilator()
        {
            var k = YpKok("D2_MasaVantilator"); var m = D23Model(k, "D2_MasaVantilator");
            var b = D23SabitCarpisma(k, m);
            D23Parca(m, "Pervane", "D2_MasaVantilator");
            var pervane = D23Pivot(k, m, "PervaneMil", null, "Pervane");
            var kb = k.gameObject.AddComponent<KokuBulutu>(); kb.kimlik = "vantilator"; kb.kaynakYuva = "vantilatorOnu"; kb.pervane = pervane;
            kb.iyiKaynaklar = new[] { "kurabiyeTepsi", "lavanta", "tarcinSut", "pogaca" }; kb.kotuKaynaklar = new[] { "sogan", "sirke" };
            var y = D23Yuva(k, "VantilatorOnu", "vantilatorOnu", new Vector3(0, 0.005f, b.min.z - 0.2f), 0.22f);
            y.kabul = new[] { "kurabiyeTepsi", "lavanta", "tarcinSut", "pogaca", "sogan", "sirke" };
            D23Kaydet(k, "Esya/D2_MasaVantilator");
        }

        /// Taşınır masa vantilatörü (Seviye 47, 2026-12-27): aynı model (26 x 34 x 19 cm), sürüklenir (1,2 kg plastik); kaynak yuvası yok. Bırakılınca çocuğa
        /// döner, yakınındaki (0,8 m) koku kaynağının kokusunu ona savurur (KokuBulutu.yakinMenzil). Düğme (dokunuş) aç/kapa; KokuBulutu
        /// kimliksizdir, kimlik ("vantilator") sürüklenen eşyanındır (iki bileşen aynı kimliği paylaşmasın).
        static void D2MasaVantilatorTasinir()
        {
            var k = YpKok("D2_MasaVantilatorTasinir"); var m = D23Model(k, "D2_MasaVantilator");
            D23Tasinir(k, m, "vantilator", 1.2f, D23Plastik, new Color(0.55f, 0.78f, 0.72f));
            D23Parca(m, "Pervane", "D2_MasaVantilator");
            var pervane = D23Pivot(k, m, "PervaneMil", null, "Pervane");
            var kb = k.gameObject.AddComponent<KokuBulutu>(); kb.kimlik = ""; kb.kaynakYuva = ""; kb.pervane = pervane; kb.yakinMenzil = 0.8f;
            kb.iyiKaynaklar = new[] { "kurabiyeTepsi", "lavanta", "tarcinSut", "pogaca" }; kb.kotuKaynaklar = new[] { "sogan", "sirke" };
            D23Kaydet(k, "Esya/D2_MasaVantilatorTasinir");
        }

        /// Görünmez koşul birleştirici (Dünya 2 "üç iş birden" bölümleri, 2026-12-19): koşullar yerleşim durumundan gelir
        /// ("kosullar=Dokunuldu supurge temizledi|…"); hepsi olunca "Dokunuldu kosul tamam".
        public static void D2Kosul()
        {
            var k = new GameObject("D2_Kosul").transform;
            var kb = k.gameObject.AddComponent<KosulBirlestir>(); kb.kimlik = "kosul"; kb.kosullar = new string[0];
            D23Kaydet(k, "Esya/D2_Kosul");
        }

        static void D2MakyajCantasi() { var (k, _, p) = D23PopUpEsya("D2_MakyajCantasi", "makyajCantasi", PopUpModu.Fermuar); p.fermuarAc = true; D23Kaydet(k, "Esya/D2_MakyajCantasi"); }
        static void D2KampCadir()
        {
            var (k, m, p) = D23PopUpEsya("D2_KampCadir", "kampCadir", PopUpModu.Fermuar); p.fermuarAc = true;
            CadirCarpismasi(k, m);
            D23Kaydet(k, "Esya/D2_KampCadir");
        }

        /// Çadırın çarpıştırıcısı gövdenin kendisi (2026-12-28, S64 bulgusu): sınır kutusu piramidin tepesi çevresindeki boşluğu da
        /// kaplıyor, arkasındaki/yanındaki eşyaya (pompa) dokunuşu yutuyordu. Dışbükey gövde ağı (13 köşe) gerçek biçimi izler.
        /// Yol haritası çarpıştırıcılardan çalışırken kurulduğu için model okunur olmalı.
        public static void CadirCarpismasi(Transform k, Transform m)
        {
            if (AssetImporter.GetAtPath("Assets/_Oyun/Modeller/Esya/D2_KampCadir.fbx") is ModelImporter imp && !imp.isReadable) { imp.isReadable = true; imp.SaveAndReimport(); }
            var g = m.Find("Govde"); if (g == null || !g.TryGetComponent<MeshFilter>(out var mf)) return;
            foreach (var bc in k.GetComponents<BoxCollider>()) Object.DestroyImmediate(bc, true);
            if (!g.TryGetComponent<MeshCollider>(out var mc)) mc = g.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh; mc.convex = true;
        }
        static void D2UcluPriz()
        {
            var (k, m, _) = D23PopUpEsya("D2_UcluPriz", "ucluPriz", PopUpModu.Kablo);
            PrizKablolariEkle(k.gameObject, m);
            D23Kaydet(k, "Esya/D2_UcluPriz");
        }

        /// Fiş kabloları yerden duvara (2026-12-28): PrizKablolari'na fiş modelleri (Fis1..3) ve gövde bağlanır.
        public static void PrizKablolariEkle(GameObject k, Transform m)
        {
            var pk = k.GetComponent<PrizKablolari>() ?? k.AddComponent<PrizKablolari>();
            var fis = new System.Collections.Generic.List<Renderer>();
            for (int i = 1; i <= 3; i++) { var f = m.Find("Fis" + i); if (f != null && f.TryGetComponent<Renderer>(out var r)) fis.Add(r); }
            pk.fisler = fis.ToArray();
            var g = m.Find("Govde"); pk.govde = g != null ? g.GetComponent<Renderer>() : null;
            pk.UclariOlc();
        }
        static void D2KaraTahta() { var (k, _, _) = D23PopUpEsya("D2_KaraTahta", "tahta", PopUpModu.TahtaCiz); D23Kaydet(k, "Esya/D2_KaraTahta"); }

        static void D2BuharliCam()
        {
            var (k, m, _) = D23PopUpEsya("D2_BuharliCam", "buharliAyna", PopUpModu.BuharSil);
            D23Saydam(m, "Buhar", 0.72f);
            D23Kaydet(k, "Esya/D2_BuharliCam");
        }

        // ================================================================== Dünya 2 mobilya

        static void D2CiftYatak()
        {
            var k = YpKok("D2_CiftYatak"); var m = D23Model(k, "D2_CiftYatak");
            D23Kutu(k, "Govde", D23Sinir(k, m, "Silte", "Yorgan", "Yastik"), true);
            var ust = D23Sinir(k, m, "Silte", "Yorgan");
            var y = Ekle<Yuva>(k, "Yatak", new Vector3(ust.center.x, ust.max.y + 0.03f, ust.center.z)); y.kimlik = "yatak"; y.serbest = true;
            y.alan = new Vector2(ust.size.x * 0.4f, ust.size.z * 0.4f);
            D23Kaydet(k, "Mobilya/D2_CiftYatak");
        }

        /// Mobilya çekmecesi: FBX'teki "Cekmece" parçası öne (-z) kayar; içine küçük eşya saklanabilir.
        static Acilir D23Cekmece(Transform k, Transform m, string kimlik, float kayma)
        {
            var b = D23Sinir(k, m, "Cekmece");
            var c = new GameObject("Cekmece_" + kimlik).transform; c.SetParent(k, false);
            var parca = new GameObject("Parca").transform; parca.SetParent(c, false); parca.localPosition = new Vector3(b.center.x, b.min.y, 0);
            var t = m.Find("Cekmece"); if (t != null) t.SetParent(parca, true);
            var pc = parca.gameObject.AddComponent<BoxCollider>(); pc.center = new Vector3(0, b.size.y / 2, b.center.z); pc.size = b.size;
            var a = c.gameObject.AddComponent<Acilir>(); a.kimlik = kimlik; a.tur = Acilir.Tur.Cekmece; a.parca = parca;
            a.acikKayma = new Vector3(0, 0, -kayma);
            a.icMerkez = new Vector3(0, b.size.y * 0.5f + 0.01f, b.center.z); a.icBoyut = new Vector3(b.size.x * 0.85f, Mathf.Max(0.06f, b.size.y), Mathf.Max(0.12f, b.size.z * 0.85f));
            return a;
        }

        static void D2MakyajMasasi()
        {
            var k = YpKok("D2_MakyajMasasi"); var m = D23Model(k, "D2_MakyajMasasi");
            var g = D23Sinir(k, m, "Govde");
            D23Kutu(k, "Govde", g, true);
            D23Kutu(k, "Ayna", D23Sinir(k, m, "AynaCerceve", "Ayna"));
            D23Cekmece(k, m, "makyajCekmece", 0.22f);
            // masa üstü: aynanın önündeki şerit (ön yüz -z)
            var y = Ekle<Yuva>(k, "MasaUstu", new Vector3(g.center.x, g.max.y + 0.03f, g.min.z + 0.12f)); y.kimlik = "makyajMasasi"; y.serbest = true;
            y.alan = new Vector2(g.size.x * 0.4f, 0.1f);
            D23Kaydet(k, "Mobilya/D2_MakyajMasasi");
        }

        static void D2CalismaTezgahi()
        {
            var k = YpKok("D2_CalismaTezgahi"); var m = D23Model(k, "D2_CalismaTezgahi");
            var t = D23Sinir(k, m, "Tabla");
            // tabla: üst plaka (0,84–0,92) ve alt raf (0,22–0,26) ayrı; ayaklar ince (çarpıştırıcısız)
            D23Kutu(k, "Ust", new Bounds(new Vector3(t.center.x, t.max.y - 0.04f, t.center.z), new Vector3(t.size.x, 0.08f, t.size.z)));
            D23Kutu(k, "AltRaf", new Bounds(new Vector3(t.center.x, t.min.y + 0.02f, t.center.z), new Vector3(t.size.x, 0.04f, t.size.z)));
            D23Kutu(k, "Mengene", D23Sinir(k, m, "Mengene"));
            D23Cekmece(k, m, "tezgahCekmece", 0.3f);
            var y = Ekle<Yuva>(k, "TezgahUstu", new Vector3(t.center.x - 0.15f, t.max.y + 0.03f, t.center.z)); y.kimlik = "calismaTezgahi"; y.serbest = true;
            y.alan = new Vector2(t.size.x * 0.3f, t.size.z * 0.35f);
            D23Kaydet(k, "Mobilya/D2_CalismaTezgahi");
        }

        /// Kiler rafı: 4 raf tahtası (üst yüzleri 0,20 / 0,70 / 1,20 / 1,64 m; FBX'ten ölçüldü); en üst 1,2 m'den yüksek: "yuksek".
        static void D2KilerRafi()
        {
            var k = YpKok("D2_KilerRafi"); var m = D23Model(k, "D2_KilerRafi");
            var r = D23Sinir(k, m, "Raflar");
            float[] ustler = { 0.20f, 0.70f, 1.20f, 1.64f };
            for (int i = 0; i < ustler.Length; i++)
                D23Kutu(k, "Raf" + (i + 1), new Bounds(new Vector3(r.center.x, ustler[i] - 0.02f, r.center.z), new Vector3(r.size.x, 0.04f, r.size.z)));
            var d = D23Sinir(k, m, "Direk");
            D23Kutu(k, "Arka", new Bounds(new Vector3(d.center.x, d.center.y, d.max.z - 0.01f), new Vector3(d.size.x, d.size.y, 0.02f)));
            D23Kaydet(k, "Mobilya/D2_KilerRafi");
        }

        // ================================================================== Dünya 3 eşyaları

        static void D3LastikTipa() => D23Kaydet(D23BasitTasinir("D3_LastikTipa", "tipa", 0.08f, D23Lastik, "Govde", 1.5f), "Esya/D3_LastikTipa");
        static void D3OyuncakYengec() => D23Kaydet(D23BasitTasinir("D3_OyuncakYengec", "oyuncakYengec", 0.12f, D23Plastik, "Govde"), "Esya/D3_OyuncakYengec");
        static void D3PelusTavsan() => D23Kaydet(D23BasitTasinir("D3_PelusTavsan", "tavsan", 0.12f, D23Kumas, "Govde"), "Oyuncak/D3_PelusTavsan");
        static void D3PelusBalina() => D23Kaydet(D23BasitTasinir("D3_PelusBalina", "balina", 0.14f, D23Kumas, "Govde"), "Oyuncak/D3_PelusBalina");
        static void D3PlastikTekne()
        {
            var k = D23BasitTasinir("D3_PlastikTekne", "tekne", 0.10f, D23Plastik, "Govde");
            k.gameObject.AddComponent<YuzenOyuncak>(); // "yuzer=1": suda salınır, telsizle tur atar (Seviye 112, 2026-12-28)
            D23Kaydet(k, "Oyuncak/D3_PlastikTekne");
        }
        static void D3DenizKabugu() => D23Kaydet(D23BasitTasinir("D3_DenizKabugu", "denizKabugu", 0.12f, D23Seramik, "Kabuk"), "Esya/D3_DenizKabugu");
        static void D3GunesSapkasi() => D23Kaydet(D23BasitTasinir("D3_GunesSapkasi", "gunesSapkasi", 0.08f, D23Kumas, "Hasir"), "Esya/D3_GunesSapkasi");

        /// Su yüzeyi: kabın içinde yarı saydam mavi, kenarları yumuşak ince kutu (disk değil); SuKaldirma onu altY → ustY yükseltir.
        static Transform D23SuYuzeyi(Transform k, float en, float y)
        {
            var su = BhcSaydam(k, "SuYuzeyi", new Vector3(en, 0.025f, en), new Color(0.45f, 0.72f, 0.92f, 0.55f), new Vector3(0, y, 0));
            return su.transform;
        }

        /// Derin su kovası (46 cm): içi boş; dipte "gider" yuvası (tıpa); su açılınca dipteki eşya yüzer ("yuzdu").
        static void D3SuKovasi()
        {
            var k = YpKok("D3_SuKovasiDerin"); var m = D23Model(k, "D3_SuKovasiDerin");
            var g = D23Sinir(k, m, "Govde");
            D23Kap(k, g, 0.03f, 0.03f);
            var s = k.gameObject.AddComponent<SuKaldirma>(); s.kimlik = "suKovasi";
            s.altY = 0.05f; s.ustY = g.max.y - 0.05f;
            s.suYuzeyi = D23SuYuzeyi(k, g.size.x * 0.62f, s.altY);
            var y = D23Yuva(k, "Gider", "gider", new Vector3(g.center.x, 0.035f, g.center.z), 0.12f, "tipa"); y.kalici = true;
            D23Kaydet(k, "Esya/D3_SuKovasiDerin");
        }

        // ---- bölüm sapmaları (2026-12-20)
        static void D3Gramofon() { var (k, _, _) = D23PopUpEsya("D3_Gramofon", "radyo", PopUpModu.Frekans); D23Kaydet(k, "Esya/D3_Gramofon"); }
        static void D3Tirmik() => D23Kaydet(D23BasitTasinir("D3_Tirmik", "tirmik", 0.5f, D23Metal, "Sap"), "Esya/D3_Tirmik");
        static void D3Pusula() => D23Kaydet(D23BasitTasinir("D3_Pusula", "pusula", 0.08f, D23Metal, "Govde", 1.5f), "Esya/D3_Pusula");
        static void D3DenizYildizi() => D23Kaydet(D23BasitTasinir("D3_DenizYildizi", "denizYildizi", 0.08f, D23Lastik, "Govde"), "Esya/D3_DenizYildizi");
        static void D3AileAlbumu() => D23Kaydet(D23BasitTasinir("D3_AileAlbumu", "album", 0.4f, D23Kumas, "Kapak"), "Esya/D3_AileAlbumu");
        static void D3OyuncakDinozor() => D23Kaydet(D23BasitTasinir("D3_OyuncakDinozor", "dinozor", 0.12f, D23Kumas, "Govde"), "Oyuncak/D3_OyuncakDinozor");
        static void D2Yumurta() => D23Kaydet(D23BasitTasinir("D2_Yumurta", "yumurta", 0.08f, D23Seramik, "Kap", 0f, true), "Esya/D2_Yumurta");
        static void D2DisMacunu() => D23Kaydet(D23BasitTasinir("D2_DisMacunu", "macun", 0.06f, D23Plastik, "Tup"), "Esya/D2_DisMacunu");
        /// Kâğıt uçak (2026-12-28, Seviye 103 "pencereden kâğıt uçak fırlatacak"): yalnız görsel; çocuğun elinde başlar (cocukElinde),
        /// sonunda halıya fırlatılır (Cocuk.Firlat). Tutamak: omurganın ortası (avuca oturur).
        static void D3KagitUcak()
        {
            var k = YpKok("D3_KagitUcak"); D23Model(k, "D3_KagitUcak");
            var t = new GameObject("Tutamak").transform; t.SetParent(k, false); t.localPosition = new Vector3(0f, 0.014f, -0.01f);
            D23Kaydet(k, "Esya/D3_KagitUcak");
        }
        static void D2DisFircasi() => D23Kaydet(D23BasitTasinir("D2_DisFircasi", "firca", 0.03f, D23Plastik, "Sap", 1.2f), "Esya/D2_DisFircasi");

        /// Projeksiyonlu çalar saat (80 gizlisi): komodinde sabit; arkasında pil yuvası "saatPil" (yalnız pil). Pil takılınca tavana
        /// dönen yıldızlar (ProjeksiyonSaati) yansır; bölüm gizlisi "Konuldu pil saatPil".
        static void D2ProjeksiyonSaati()
        {
            var k = YpKok("D2_ProjeksiyonSaati"); var m = D23Model(k, "D2_ProjeksiyonSaati");
            var b = D23SabitCarpisma(k, m);
            var y = D23Yuva(k, "PilYeri", "saatPil", new Vector3(0f, b.max.y + 0.005f, b.center.z), 0.12f, "pil"); y.kalici = true; y.verBalonu = true;
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "saat"; // çocuğun hedefi olabilir (S113, 2026-12-28)
            var ps = k.gameObject.AddComponent<ProjeksiyonSaati>(); ps.pilYuva = "saatPil"; ps.mercek = m.Find("Mercek");
            D23Kaydet(k, "Esya/D2_ProjeksiyonSaati");
        }

        /// Su dolan küvet (2026-12-20, 101/111 sapması: "küvet = derin kova" kaldırıldı): banyonun küveti (Mobilya/Kuvet, 75 x 160 cm)
        /// + SuKaldirma (kimlik "kuvet"). Kendi musluk parçaları ve serbest "kuvet" yuvası çıkarılır: su duvardaki vanadan ("musluk") gelir,
        /// tıpa yuvası "gider" vana ucundaki dipte. Dipteki eşya (anahtar/tekne) suyla yüzer.
        static void D3Kuvet()
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabKok}/Mobilya/Kuvet.prefab");
            var g = (GameObject)PrefabUtility.InstantiatePrefab(kaynak);
            PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            g.name = "D3_Kuvet"; var k = g.transform;
            for (int i = k.childCount - 1; i >= 0; i--)
            {
                var c = k.GetChild(i);
                if (c.name.StartsWith("Musluk") || c.name == "IcYeri") Object.DestroyImmediate(c.gameObject);
            }
            const float w = 0.75f, l = 1.6f, t = 0.08f;
            var s = k.gameObject.AddComponent<SuKaldirma>(); s.kimlik = "kuvet";
            s.altY = 0.12f; s.ustY = 0.46f;
            // su yüzeyi elips (2026-12-28): dikdörtgen kutu küvetin yuvarlak uçlarından taşıyordu
            var su = Bos("SuYuzeyi", k, new Vector3(0, s.altY, 0), k.gameObject.layer);
            su.gameObject.AddComponent<MeshFilter>(); su.gameObject.AddComponent<MeshRenderer>();
            var sc = su.gameObject.AddComponent<Canak3B>(); sc.saydam = true; sc.golgeVer = false; sc.dilim = 32; sc.renk = new Color(0.45f, 0.72f, 0.92f, 0.55f);
            sc.profil = new[] { new Vector2(0f, -0.025f), new Vector2(0.5f, -0.025f), new Vector2(0.5f, 0f), new Vector2(0.001f, 0f) }; sc.Kur();
            su.localScale = new Vector3(w - 2 * t - 0.02f, 1f, l - 2 * t - 0.02f);
            s.suYuzeyi = su;
            var y = D23Yuva(k, "Gider", "gider", new Vector3(0f, 0.11f, l / 2 - 0.25f), 0.14f, "tipa"); y.kalici = true;
            KuvetMuslugu(k, l);
            D23Kaydet(k, "Esya/D3_Kuvet");
        }

        /// Küvetin kendi bataryası (gece denetimi 2, 2026-12-28, Seviye 101/111): duvardaki ayrı vana yerine küvetin musluğu
        /// kollu vana penceresinde elle çevrilip açılır ("kuvetMuslugu acik"); su ağızdan küvete akar (SuKaldirma "MuslukAgzi").
        public static void KuvetMuslugu(Transform k, float l)
        {
            var mu = Bos("KuvetMuslugu", k, new Vector3(0f, 0.62f, l / 2 - 0.05f), k.gameObject.layer);
            var c = mu.gameObject.AddComponent<BoxCollider>(); c.size = new Vector3(0.30f, 0.16f, 0.16f);
            var d = mu.gameObject.AddComponent<DokunEsya>(); d.kimlik = "kuvetMuslugu"; d.acik = false; d.tekSefer = true; d.kolluVana = true;
            Bos("MuslukAgzi", k, new Vector3(0f, 0.62f, l / 2 - 0.11f), k.gameObject.layer);
        }

        /// Kovanın üstündeki duvar musluğu (2026-12-31, S81/88/118/119/120 test: "çeşme yok, su akmadan kova doluyor"): bahçe musluğu
        /// modeli + kırmızı çark; kök duvar yüzünde, ağzı önde (-z) kovanın üstüne bakar. Çark penceresinde sola çevrilip açılır ("musluk acik");
        /// SuKaldirma suyu "MuslukAgzi"ndan kovaya akıtır.
        static void D3DuvarMuslugu()
        {
            var k = YpKok("D3_DuvarMuslugu");
            var m = ModelEkle(k, "Musluk", Vector3.zero, 0f, 1f, MP("Rozet", BhcMetal * 0.95f), MP("Boru", BhcMetal), MP("Govde", BhcMetal), MP("Agiz", BhcMetal), MP("Dis", BhcMetal * 0.85f), MP("Mil", BhcMetal * 0.8f));
            var c = Bos("Cark", k, new Vector3(0, 0.095f, -0.12f), 0); // sapı milin ucuna geçer
            Halka(c, "Halka", 0.05f, 0.009f, 360f, BhcKolRengi, new Vector3(0, 0.011f, 0), new Vector3(90, 0, 0), true);
            for (int i = 0; i < 4; i++) { var kol = Kutu(c, "Kol" + i, new Vector3(0.1f, 0.01f, 0.012f), 0.45f, Kutu3B.Malzeme.Plastik, BhcKolRengi, new Vector3(0, 0.011f, 0)); kol.transform.localEulerAngles = new Vector3(0, 45f + i * 90f, 0); }
            Kutu(c, "Gobek", new Vector3(0.032f, 0.026f, 0.032f), 0.5f, Kutu3B.Malzeme.Plastik, BhcMetal, new Vector3(0, 0.013f, 0));
            Kutu(c, "Sap", new Vector3(0.016f, 0.03f, 0.016f), 0.25f, Kutu3B.Malzeme.Plastik, BhcMetal, new Vector3(0, -0.012f, 0));
            var bc = k.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0, 0.03f, -0.09f); bc.size = new Vector3(0.2f, 0.3f, 0.2f);
            // yuvarlak çark → çark penceresi (2026-12-31 kullanıcı: 90° kollu pencere değil); açılınca dünyadaki çark da döner
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "musluk"; d.acik = false; d.tekSefer = true; d.cevirerekAc = true; d.donenParca = c;
            // ağız: suyun çıktığı yer (Agiz parçasının alt ortası)
            Vector3 a = new(0f, -0.08f, -0.14f);
            if (m != null) foreach (var r in m.GetComponentsInChildren<MeshRenderer>(true))
                    if (r.name.StartsWith("Agiz")) { var b = r.bounds; a = k.InverseTransformPoint(new Vector3(b.center.x, b.min.y, b.center.z)); break; }
            Bos("MuslukAgzi", k, a, 0);
            k.localScale = Vector3.one * 1.3f; // telefonda dokunulur boy (B2 vanası gibi)
            D23Kaydet(k, "Esya/D3_DuvarMuslugu");
        }

        /// Dar boru (72 cm): içi boş; hortum suyu ("Dokunuldu darBoru su") yüzeyi yükseltir, eşya ağızdan öne fırlar.
        /// Tıpa yuvası "gider" borunun dibinde önde (tahliye ağzı).
        static void D3DarBoru()
        {
            var k = YpKok("D3_DarBoru"); var m = D23Model(k, "D3_DarBoru");
            var g = D23Sinir(k, m, "Boru");
            D23Kap(k, g, 0.025f, 0.04f);
            var s = k.gameObject.AddComponent<SuKaldirma>(); s.kimlik = "darBoru"; s.firlat = true;
            s.altY = 0.06f; s.ustY = g.max.y - 0.04f;
            s.suYuzeyi = D23SuYuzeyi(k, g.size.x * 0.6f, s.altY);
            var h = k.gameObject.AddComponent<AkisHedefi>(); h.hava = false; h.su = true; h.sure = 1f; h.yaricap = 0.25f; h.olayEsya = "darBoru"; h.olayYer = "su";
            var y = D23Yuva(k, "Gider", "gider", new Vector3(g.center.x, 0.04f, g.min.z - 0.06f), 0.12f, "tipa"); y.kalici = true;
            D23Kaydet(k, "Esya/D3_DarBoru");
        }

        /// Oyuncak metal dedektör (58 cm): taşınır; LED rengi ve başlıktaki halka nabzı yakınlığı gösterir.
        static void D3Dedektor()
        {
            var k = YpKok("D3_Dedektor"); var m = D23Model(k, "D3_Dedektor");
            D23Tasinir(k, m, "dedektor", 0.35f, D23Plastik, D23Renk(m, "Govde"));
            var d = k.gameObject.AddComponent<Dedektor>();
            var led = D23Parca(m, "Led", "D3_Dedektor"); if (led != null) d.ledIsik = led.GetComponent<MeshRenderer>();
            var bas = D23Sinir(k, m, "Baslik");
            // halka dalgası: başlığın çevresinde yatay ince halka (torus; disk değil)
            var h = Halka(k, "HalkaDalga", Mathf.Max(bas.extents.x, bas.extents.z) + 0.03f, 0.006f, 360f, new Color(1f, 0.86f, 0.35f), new Vector3(bas.center.x, bas.max.y + 0.01f, bas.center.z), new Vector3(90f, 0, 0));
            d.halkaDalga = h.transform;
            D23Kaydet(k, "Esya/D3_Dedektor");
        }

        /// Kum tepeciği: dedektör noktası; dokununca kazılır (kum basılır). Varsayılan tuzak: içinden kurmalı yengeç fırlar;
        /// seviye "hedef" yapıp "icindeki" eşyayı verir.
        static void D3KumTepecigi()
        {
            var k = YpKok("D3_KumTepecigi"); var m = D23Model(k, "D3_KumTepecigi");
            D23SabitCarpisma(k, m);
            var n = k.gameObject.AddComponent<DedektorNokta>(); n.kimlik = "kumTepe"; n.kazmaSayisi = 3;
            n.ortu = D23Parca(m, "Kum", "D3_KumTepecigi");
            var tz = Bos("Tuzak", k, new Vector3(0, 0.04f, 0), 0);
            D23Model(tz, "D3_OyuncakYengec");
            n.tuzak = tz.gameObject.AddComponent<TuzakFirlatici>(); n.tuzak.yukseklik = 0.18f;
            D23Kaydet(k, "Esya/D3_KumTepecigi");
        }

        /// Yaylı palyaço kutusu: dedektör noktası (tuzak); dokununca kutudan yaylı palyaço BOİNG diye fırlar.
        static void D3YayliPalyaco()
        {
            var k = YpKok("D3_YayliPalyaco"); var m = D23Model(k, "D3_YayliPalyaco");
            var kutu = D23Sinir(k, m, "Kutu");
            D23Kutu(k, "Carpisma", kutu, true);
            var n = k.gameObject.AddComponent<DedektorNokta>(); n.kimlik = "yayliPalyaco";
            foreach (var pc in new[] { "Yay", "Bas", "Sapka", "Yaka" }) D23Parca(m, pc, "D3_YayliPalyaco");
            var tz = D23Pivot(k, m, "Tuzak", new Vector3(kutu.center.x, kutu.max.y, kutu.center.z), "Yay", "Bas", "Sapka", "Yaka");
            n.tuzak = tz.gameObject.AddComponent<TuzakFirlatici>(); n.tuzak.yukseklik = 0.12f;
            D23Kaydet(k, "Esya/D3_YayliPalyaco");
        }

        static void D3EskiRadyo() { var (k, _, _) = D23PopUpEsya("D3_EskiRadyo", "radyo", PopUpModu.Frekans); D23Kaydet(k, "Esya/D3_EskiRadyo"); }
        static void D3FincanKulesi() { var (k, _, _) = D23PopUpEsya("D3_FincanKulesi", "fincanKulesi", PopUpModu.DengeKule); D23Kaydet(k, "Esya/D3_FincanKulesi"); }
        static void D3Kumbara() { var (k, _, _) = D23PopUpEsya("D3_Kumbara", "kumbara", PopUpModu.DengeLabirent); D23Kaydet(k, "Esya/D3_Kumbara"); }
        static void D3PlajCantasi() { var (k, _, p) = D23PopUpEsya("D3_PlajCantasi", "plajCantasi", PopUpModu.Fermuar); p.fermuarAc = true; D23Kaydet(k, "Esya/D3_PlajCantasi"); }

        static void D3CamFanus()
        {
            var (k, m, _) = D23PopUpEsya("D3_CamFanus", "camFanus", PopUpModu.DengeKule);
            D23Saydam(m, "Cam", 0.32f);
            D23Kaydet(k, "Esya/D3_CamFanus");
        }

        /// Oklava (çeşitlendirme 81–100, S95): taşınır (büyük boy 1,2); dokununca hamur toplama penceresi (PopUpModu.Oklava).
        static void D3Oklava()
        {
            var k = D23BasitTasinir("D3_Oklava", "oklava", 0.35f, D23Kumas, "Govde", 1.2f);
            var p = D23PopUp(k, PopUpModu.Oklava); p.olayEsya = "hamur"; p.olayYer = "toplandi";
            D23Kaydet(k, "Esya/D3_Oklava");
        }

        /// Cam limon sıkacağı (çeşitlendirme 81–100, S82): taşınır (büyük boy 1,4); dokununca limon sıkma penceresi (Kurma "limon").
        static void D3LimonSikacagi()
        {
            var k = D23BasitTasinir("D3_LimonSikacagi", "sikacak", 0.3f, D23Seramik, "Limon", 1.4f, true);
            var p = D23PopUp(k, PopUpModu.Kurma); p.pompaTur = "limon"; p.olayEsya = "limon"; p.olayYer = "sikildi";
            D23Kaydet(k, "Esya/D3_LimonSikacagi");
        }

        /// Telsiz: taşınır (büyük boy 1,3); dokununca Frekans penceresi.
        static void D3Telsiz()
        {
            var k = D23BasitTasinir("D3_Telsiz", "telsiz", 0.2f, D23Plastik, "Govde", 1.3f);
            D23PopUp(k, PopUpModu.Frekans);
            D23Kaydet(k, "Esya/D3_Telsiz");
        }

        /// El aynası (sabit): dokundukça ayna 4 açıda döner, yerdeki ışık lekesi öndeki 4 noktaya (0,6–1,2 m) kayar.
        static void D3ElAynasi()
        {
            var k = YpKok("D3_ElAynasi"); var m = D23Model(k, "D3_ElAynasi");
            D23SabitCarpisma(k, m);
            var b = D23Sinir(k, m);
            // ayna dönme noktası: tabanın ortası (bütün model döner)
            var don = Bos("AynaDon", k, new Vector3(b.center.x, 0, b.center.z), 0);
            m.SetParent(don, true);
            var iy = k.gameObject.AddComponent<IsikYansima>(); iy.kimlik = "elAynasi"; iy.kip = IsikYansima.Kip.Ayna; iy.ayna = don;
            // ışık lekesi: yerde yarı saydam, kenarları yumuşak ince sarı kutu (disk değil)
            var leke = BhcSaydam(k, "IsikLekesi", new Vector3(0.24f, 0.012f, 0.24f), new Color(1f, 0.92f, 0.55f, 0.55f), new Vector3(0, 0.006f, -0.8f));
            iy.leke = leke.transform;
            float[] acilar = { -45f, -15f, 15f, 45f }; float[] uzak = { 0.6f, 0.8f, 1.0f, 1.2f };
            iy.lekeYerleri = new Vector3[4];
            for (int i = 0; i < 4; i++)
            {
                float a = acilar[i] * Mathf.Deg2Rad;
                iy.lekeYerleri[i] = new Vector3(Mathf.Sin(a) * uzak[i], 0.006f, -Mathf.Cos(a) * uzak[i]);
            }
            // gökkuşağı (D3-10, A3b): kapalı Quad; bölüm verisi "gokkusagi=1" ise doğru yansımada arkadaki duvarda/çitte açılır
            var gk = new GameObject("Gokkusagi").transform; gk.SetParent(k, false);
            gk.localPosition = new Vector3(0, 0.8f, -1.5f); gk.localScale = new Vector3(1.3f, 0.69f, 1f);
            gk.gameObject.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            var gr = gk.gameObject.AddComponent<MeshRenderer>(); gr.sharedMaterial = D23GolgeMalzemesi(D23GokkusagiMalzemeYolu, "Gokkusagi", 1f);
            gr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; gr.receiveShadows = false;
            gk.gameObject.SetActive(false);
            iy.gokkusagi = gr;
            D23Kaydet(k, "Esya/D3_ElAynasi");
        }

        const string D23GolgeMalzemeYolu = "Assets/_Oyun/Malzemeler/D3_GolgePerde.mat";
        const string D23GokkusagiMalzemeYolu = "Assets/_Oyun/Malzemeler/D3_Gokkusagi.mat";

        /// Gölge perdesi malzemesi: URP Unlit, saydam, iki yüzlü; _BaseMap gölge görseli (IsikYansima oyunda değiştirir).
        static Material D23GolgeMalzemesi() => D23GolgeMalzemesi(D23GolgeMalzemeYolu, "Golge_Tavsan", 0.85f);

        static Material D23GolgeMalzemesi(string yol, string gorsel, float alfa)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            var sh = Shader.Find("Universal Render Pipeline/Unlit");
            if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, yol); }
            else if (m.shader != sh) m.shader = sh;
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{Kok}/Resources/Golgeler/{gorsel}.png"));
            m.SetColor("_BaseColor", new Color(1f, 1f, 1f, alfa));
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_Cull", 0); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            m.doubleSidedGI = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Gölge lambası (sabit): önündeki "lambaOnu" yuvasına oyuncak konunca karşıdaki perdede dev gölgesi açılır.
        /// Perde lambanın önünde 1,3 m'de (seviye kendi duvarına göre taşıyabilir: "GolgePerde" çocuğu).
        static void D3GolgeLambasi()
        {
            var k = YpKok("D3_GolgeLambasi"); var m = D23Model(k, "D3_GolgeLambasi");
            var b = D23SabitCarpisma(k, m);
            var iy = k.gameObject.AddComponent<IsikYansima>(); iy.kimlik = "golgeLambasi"; iy.kip = IsikYansima.Kip.Golge; iy.lambaOnu = "lambaOnu";
            D23Yuva(k, "LambaOnu", "lambaOnu", new Vector3(0, 0.005f, b.min.z - 0.18f), 0.16f);
            var perde = new GameObject("GolgePerde").transform; perde.SetParent(k, false);
            perde.localPosition = new Vector3(0, 0.6f, -1.3f); perde.localScale = new Vector3(0.9f, 0.9f, 1f);
            perde.gameObject.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
            var pr = perde.gameObject.AddComponent<MeshRenderer>(); pr.sharedMaterial = D23GolgeMalzemesi();
            pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; pr.receiveShadows = false;
            iy.golgePerde = pr;
            D23Kaydet(k, "Esya/D3_GolgeLambasi");
        }

        // ================================================================== Dünya 3 mobilya

        /// Sallanan koltukta uyuyan büyükanne + başının üstünde gürültü barı (Uyuyan baba kalıbı).
        static void D3UyuyanBuyukanne()
        {
            var k = YpKok("D3_UyuyanBuyukanne"); var m = D23Model(k, "D3_UyuyanBuyukanne");
            D23CokMalzeme(m, "Buyukanne", "D3_UyuyanBuyukanne");
            var b = D23Sinir(k, m);
            D23Kutu(k, "Carpisma", D23Sinir(k, m, "Koltuk", "Minder", "Buyukanne"), true);
            var bar = Bos("GurultuBari", k, new Vector3(0, b.max.y + 0.22f, b.center.z), 0);
            bar.gameObject.AddComponent<KamerayaBak>();
            Kutu(bar, "Cerceve", new Vector3(0.62f, 0.12f, 0.03f), 0.5f, KM.Duz, YpKrem, Vector3.zero);
            Kutu(bar, "Bos", new Vector3(0.56f, 0.07f, 0.03f), 0.5f, KM.Duz, new Color(0.30f, 0.26f, 0.24f), new Vector3(0, 0, -0.008f));
            var dolgu = Kutu(bar, "Dolgu", new Vector3(0.56f, 0.07f, 0.03f), 0.5f, KM.Duz, new Color(0.45f, 0.72f, 0.42f), new Vector3(0, 0, -0.016f));
            for (int i = 0; i < 3; i++) ModelEkle(bar, "ZHarfi", new Vector3(0.36f + i * 0.06f, 0.06f + i * 0.07f, 0), 0f, 0.8f + i * 0.2f, MD("Z", Color.white));
            var g = k.gameObject.AddComponent<GurultuBari>(); g.kimlik = "buyukanne"; g.dolgu = dolgu.transform; g.dolguKutu = dolgu;
            D23Kaydet(k, "Mobilya/D3_UyuyanBuyukanne");
        }

        static void D3Sezlong()
        {
            var k = YpKok("D3_Sezlong"); var m = D23Model(k, "D3_Sezlong");
            var mi = D23Sinir(k, m, "Minder");
            // oturak (0,34 m) çarpıştırıcısı; sırt yükseltisi ayrı ince kutu (yastık tarafı +z)
            D23Kutu(k, "Oturak", new Bounds(new Vector3(mi.center.x, 0.17f, mi.center.z), new Vector3(mi.size.x, 0.34f, mi.size.z)));
            D23Kutu(k, "Sirt", D23Sinir(k, m, "Yastik"), true);
            var y = Ekle<Yuva>(k, "SezlongUstu", new Vector3(mi.center.x, 0.38f, mi.min.z + mi.size.z * 0.35f)); y.kimlik = "sezlong"; y.serbest = true;
            y.alan = new Vector2(mi.size.x * 0.35f, mi.size.z * 0.25f);
            D23Kaydet(k, "Mobilya/D3_Sezlong");
        }

        /// Ranza: alt yatak (0,52 m) ve üst yatak (1,46 m; 1,2 m'den yüksek: "yuksek") ayrı çarpıştırıcı (FBX'ten ölçüldü).
        static void D3Ranza()
        {
            var k = YpKok("D3_Ranza"); var m = D23Model(k, "D3_Ranza");
            var s = D23Sinir(k, m, "Silte");
            D23Kutu(k, "AltYatak", new Bounds(new Vector3(s.center.x, 0.26f, s.center.z), new Vector3(s.size.x, 0.52f, s.size.z)));
            D23Kutu(k, "UstYatak", new Bounds(new Vector3(s.center.x, 1.37f, s.center.z), new Vector3(s.size.x, 0.18f, s.size.z)));
            D23Kaydet(k, "Mobilya/D3_Ranza");
        }

        static void D3Hamak()
        {
            // kumaş ağı çarpıştırıcı olduğundan yol haritası (NavMesh) onu çalışırken okur: model okunur olmalı (78 köşe)
            if (AssetImporter.GetAtPath("Assets/_Oyun/Modeller/Esya/D3_Hamak.fbx") is ModelImporter imp && !imp.isReadable) { imp.isReadable = true; imp.SaveAndReimport(); }
            var k = YpKok("D3_Hamak"); var m = D23Model(k, "D3_Hamak");
            // kumaşın çukur yüzeyi (D3-11, A3b): tek kutu yerine kumaş ağının kendisi çarpıştırıcı (statik, dışbükey değil);
            // yuva çukurun dibinde (eşyalar ve çocuk havada durmasın)
            var kb = D23Sinir(k, m, "Kumas"); float dip = kb.max.y;
            foreach (var mf in m.GetComponentsInChildren<MeshFilter>(true))
            {
                if (!mf.name.StartsWith("Kumas")) continue;
                var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; mc.convex = false;
                foreach (var v in mf.sharedMesh.vertices)
                {
                    var w = k.InverseTransformPoint(mf.transform.TransformPoint(v));
                    if (Mathf.Abs(w.x) < 0.06f && Mathf.Abs(w.z) < 0.1f) dip = Mathf.Min(dip, w.y);
                }
            }
            var y = Ekle<Yuva>(k, "HamakIci", new Vector3(kb.center.x, dip + 0.015f, kb.center.z)); y.kimlik = "hamak"; y.serbest = true; y.alan = new Vector2(0.5f, 0.2f);
            D23Kaydet(k, "Mobilya/D3_Hamak");
        }
    }
}
