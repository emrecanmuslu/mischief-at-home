using System.Collections.Generic;
using TMPro;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Oyun içeriği: ortak prefab kütüphanesi (Assets/_Oyun/Prefablar/&lt;Tür&gt;/) ve bölüm verileri (Resources/Bolumler).
    /// Her model bir kez prefab olur; bölümler bu prefabları yerleştirir. Yer tutucu modeller kodla üretilir
    /// (gerçek modeller gelince aynı prefabın içi değişir, bölüm verisi aynı kalır).
    /// </summary>
    public static partial class SahneKurucu
    {
        const string PrefabKok = Kok + "/Prefablar";

        [MenuItem("Yaramaz/İçeriği Kur (prefablar + bölümler)")]
        public static void IcerikKur()
        {
            Klasor(PrefabKok); foreach (var t in new[] { "Oda", "Mobilya", "Esya", "Oyuncak", "Karakter" }) Klasor($"{PrefabKok}/{t}");
            Klasor(Kok + "/Resources/Bolumler");
            SalonKur(); RafKur(); MasaKur(); KanepeKur(); VazoKur(); KupKur(); CocukKur(); SusleriKur(); YeniPrefablariKur();
            Seviye04Prefablari(); MutfakPrefablari(); BanyoPrefablari(); BahcePrefablari(); Seviye08_10Prefablari();
            B1Prefablari(); B2Prefablari(); B3Prefablari(); B4Prefablari(); B5Prefablari(); YeniTasarimPrefablari();
            EntegrasyonMobilyalari(); // küp prefabları yeniden üretildiyse gerçek modele çevrilir (2026-12-19)
            Debug.Log("[Kurucu] " + Dunya23OdalariKur()); Debug.Log("[Kurucu] " + Dunya23EsyalariKur()); // Dünya 2/3 odaları ve eşyaları (Aşama 6, 2026-12-19)
            BolumleriKur();
            GrupC(); // Seviye 1-10 son düzenlemeleri (2026-12-15)
            OdaSekilleriniUygula(); // oda şekilleri B/C/D + bölüm dağıtımı (Aşama 4, 2026-12-19)
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] İçerik kuruldu.");
        }

        static GameObject Prefab(string yol) => AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabKok}/{yol}.prefab");

        static GameObject Kaydet(Transform kok, string yol)
        {
            KapaklariAcilirYap(kok); // boş dolap kapakları da açılır (2026-12-15)
            var p = PrefabUtility.SaveAsPrefabAsset(kok.gameObject, $"{PrefabKok}/{yol}.prefab");
            Object.DestroyImmediate(kok.gameObject);
            return p;
        }

        /// Yüzey takibi için parçalara çarpıştırıcı (adı verilenler hariç).
        static void Carpisma(Transform kok, params string[] haric)
        {
            foreach (var k in kok.GetComponentsInChildren<Kutu3B>())
            {
                if (System.Array.Exists(haric, h => k.name.StartsWith(h))) continue;
                k.carpisma = true; k.Kur();
            }
        }

        /// Serbest eşya gövdesi; yol haritasına engel sayılmaz (çocuk onu iter).
        static Rigidbody Govde(Transform t, float kutle)
        {
            var rb = t.gameObject.AddComponent<Rigidbody>(); rb.mass = kutle; rb.linearDamping = 0.1f; rb.angularDamping = 0.6f;
            t.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            return rb;
        }

        static PhysicsMaterial FizikMalzemesi(string ad, float sekme, float surtunme)
        {
            string yol = $"{Kok}/Malzemeler/Fizik_{ad}.physicMaterial";
            var m = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(yol);
            if (m == null) { m = new PhysicsMaterial(ad); AssetDatabase.CreateAsset(m, yol); }
            m.bounciness = sekme; m.dynamicFriction = surtunme; m.staticFriction = surtunme + 0.1f;
            m.bounceCombine = PhysicsMaterialCombine.Maximum;
            EditorUtility.SetDirty(m);
            return m;
        }

        static T Ekle<T>(Transform kok, string ad, Vector3 yer) where T : Component => Bos(ad, kok, yer, 0).gameObject.AddComponent<T>();

        // ---------------- oda ----------------
        static void SalonKur()
        {
            Color zemin = new(0.86f, 0.62f, 0.42f), duvarA = new(0.96f, 0.86f, 0.72f), duvarB = new(0.90f, 0.78f, 0.66f);
            Color koyu = new(0.52f, 0.32f, 0.20f);
            var oda = new GameObject("Salon").transform;
            // gerçek ölçü (1 birim = 1 m): 5x5 m salon, tavan 2,7 m; çocuk 1,05 m
            Kutu(oda, "Zemin", new Vector3(5, 0.3f, 5), 0.02f, Kutu3B.Malzeme.Duz, zemin, new Vector3(0, -0.15f, 0), true);
            if (MobilyaModeli(oda, "Hali", new Vector3(0.2f, 0.002f, 0.1f), 0) == null)
                Kutu(oda, "Hali", new Vector3(2.4f, 0.03f, 1.7f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.36f, 0.62f, 0.72f), new Vector3(0.2f, 0.015f, 0.3f), true);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, 2.7f, 5.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(2.65f, 1.35f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(5f, 2.7f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(0f, 1.35f, 2.65f), true);
            // kameranın bulunduğu köşedeki iki duvar ve tavan gölge vermez (oda içi kararmasın)
            Kutu(oda, "DuvarSol", new Vector3(0.3f, 2.7f, 5.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(-2.65f, 1.35f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(5f, 2.7f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(0f, 1.35f, -2.65f), false);
            Kutu(oda, "Tavan", new Vector3(5.6f, 0.2f, 5.6f), 0.02f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.94f, 0.88f), new Vector3(0f, 2.8f, 0f), false);
            // kapı görünen sağ duvarda, dolap ile rafın arasında (kural: duvar öğeleri yalnız görünen duvarlarda, 2026-12-13)
            Kutu(oda, "Kapi", new Vector3(0.06f, 2.0f, 0.82f), 0.05f, Kutu3B.Malzeme.Duz, new Color(0.62f, 0.40f, 0.26f), new Vector3(2.47f, 1.0f, -0.36f), false);
            Kutu(oda, "KapiKolu", new Vector3(0.07f, 0.05f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.85f, 0.70f, 0.35f), new Vector3(2.42f, 1.0f, -0.68f), false);
            Kutu(oda, "Supurgelik", new Vector3(5f, 0.09f, 0.04f), 0.05f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0f, 0.045f, 2.48f), true);
            Kutu(oda, "Pencere", new Vector3(1.4f, 1.2f, 0.08f), 0.08f, Kutu3B.Malzeme.Duz, new Color(0.62f, 0.85f, 0.96f), new Vector3(1.5f, 1.5f, 2.48f), false);
            Kutu(oda, "PencereCerceve", new Vector3(1.54f, 1.34f, 0.05f), 0.06f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(1.5f, 1.5f, 2.51f), false);
            Carpisma(oda, "Pencere");
            PencereSusu(oda, "Pencere_Salon", new Vector3(1.5f, 1.5f, 2.44f), new Vector2(1.4f, 1.2f), new Color(0.76f, 0.47f, 0.36f));
            // yer: eşya bırakıldığı yerde kalır
            var yer = Ekle<Yuva>(oda, "Yer", Vector3.zero); yer.kimlik = "yer"; yer.serbest = true; yer.alan = new Vector2(2.4f, 2.4f);
            Kaydet(oda, "Oda/Salon");
        }

        // ---------------- mobilya ----------------
        static readonly Color Mobilya = new(0.70f, 0.45f, 0.28f), KoyuAhsap = new(0.52f, 0.32f, 0.20f);

        static void RafKur()
        {
            // Düz duvar rafı (kullanıcı 2026-12-13: eski KayKit rafının yan çıkıntıları vazoya yer bırakmıyordu).
            // Tek tahta 0,8 x 0,28 m, kenarı yok; dayanaklar tahtanın ALTINDA, duvara bitişik. Arkası +x (sağ duvar), kök tahtanın ortası.
            // Tahtanın üstü kökten 0,06 m yukarıda; kitaplar bir uçta, kalan ~0,45 m vazoya boş.
            var raf = new GameObject("Raf").transform;
            Kutu(raf, "Tahta", new Vector3(0.28f, 0.04f, 0.8f), 0.15f, Kutu3B.Malzeme.Duz, Mobilya, new Vector3(0f, 0.04f, 0f), true);
            foreach (float z in new[] { -0.28f, 0.28f })
            {
                Kutu(raf, "Dayanak", new Vector3(0.03f, 0.13f, 0.03f), 0.2f, Kutu3B.Malzeme.Duz, KoyuAhsap, new Vector3(0.125f, -0.045f, z), true);
                Kutu(raf, "DayanakKol", new Vector3(0.2f, 0.025f, 0.03f), 0.2f, Kutu3B.Malzeme.Duz, KoyuAhsap, new Vector3(0.04f, 0.0075f, z), true);
            }
            Carpisma(raf);
            var kitap = MobilyaModeli(raf, "Kitaplar", new Vector3(0.02f, 0f, 0.24f), 90);
            if (kitap != null)
            {
                float alt = float.MaxValue;
                foreach (var r in kitap.GetComponentsInChildren<Renderer>()) alt = Mathf.Min(alt, r.bounds.min.y);
                if (alt < float.MaxValue) kitap.position += Vector3.up * (raf.position.y + 0.06f - alt);
            }
            else
            {
                Kutu(raf, "Kitap1", new Vector3(0.17f, 0.24f, 0.05f), 0.15f, Kutu3B.Malzeme.Duz, new Color(0.85f, 0.35f, 0.30f), new Vector3(0, 0.18f, 0.34f), true);
                Kutu(raf, "Kitap2", new Vector3(0.17f, 0.21f, 0.05f), 0.15f, Kutu3B.Malzeme.Duz, new Color(0.35f, 0.55f, 0.80f), new Vector3(0, 0.165f, 0.28f), true);
            }
            var y = Ekle<Yuva>(raf, "EsyaYeri", new Vector3(0f, 0.06f, -0.17f));
            y.kimlik = "raf"; y.kalici = true; y.yaricap = 0.24f;
            y.isaret = Kutu(y.transform, "Isaret", new Vector3(0.18f, 0.008f, 0.18f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.84f, 0.42f), new Vector3(0, 0.004f, 0), false).transform;
            Kaydet(raf, "Mobilya/Raf");
        }

        static void MasaKur()
        {
            var masa = new GameObject("Masa").transform;
            masa.gameObject.AddComponent<Etkilesimli>().kimlik = "masa";
            if (MobilyaModeli(masa, "Masa", Vector3.zero, 0) != null) { Kaydet(masa, "Mobilya/Masa"); return; } // KayKit 0,72 m
            Kutu(masa, "Ust", new Vector3(1.1f, 0.05f, 0.7f), 0.2f, Kutu3B.Malzeme.Duz, Mobilya, new Vector3(0, 0.695f, 0), true);
            foreach (var (x, z) in new[] { (-0.48f, -0.28f), (0.48f, -0.28f), (-0.48f, 0.28f), (0.48f, 0.28f) })
                Kutu(masa, "Ayak", new Vector3(0.06f, 0.67f, 0.06f), 0.3f, Kutu3B.Malzeme.Duz, KoyuAhsap, new Vector3(x, 0.335f, z), true);
            Carpisma(masa);
            Kaydet(masa, "Mobilya/Masa");
        }

        static void KanepeKur()
        {
            Color a = new(0.88f, 0.48f, 0.38f), b = new(0.82f, 0.42f, 0.33f);
            var k = new GameObject("Kanepe").transform;
            var km = MobilyaModeli(k, "Kanepe", Vector3.zero, 0); // KayKit 2,1 x 1,12 m, arkası +z
            if (km != null)
            {
                MinderleriSil(km, "Kanepe"); // iki mavi minder ayrı eşya (Esya/KanepeMinderiSol/Sag)
                float ot = UstYuzey(km, new Vector3(0, 0, -0.2f), 0.08f);
                var ky = Ekle<Yuva>(k, "OturakYeri", new Vector3(0, ot, -0.15f));
                ky.kimlik = "kanepe"; ky.serbest = true; ky.alan = new Vector2(0.7f, 0.25f);
                Kaydet(k, "Mobilya/Kanepe");
                return;
            }
            Kutu(k, "Oturak", new Vector3(1.7f, 0.3f, 0.8f), 0.3f, Kutu3B.Malzeme.Duz, a, new Vector3(0, 0.27f, 0), true);
            Kutu(k, "Arka", new Vector3(2.06f, 0.75f, 0.2f), 0.35f, Kutu3B.Malzeme.Duz, b, new Vector3(0, 0.475f, 0.4f), true);
            Kutu(k, "KolSol", new Vector3(0.18f, 0.6f, 0.8f), 0.4f, Kutu3B.Malzeme.Duz, b, new Vector3(-0.94f, 0.3f, 0), true);
            Kutu(k, "KolSag", new Vector3(0.18f, 0.6f, 0.8f), 0.4f, Kutu3B.Malzeme.Duz, b, new Vector3(0.94f, 0.3f, 0), true);
            Carpisma(k);
            var y = Ekle<Yuva>(k, "OturakYeri", new Vector3(0, 0.42f, -0.05f));
            y.kimlik = "kanepe"; y.serbest = true; y.alan = new Vector2(0.82f, 0.32f);
            Kaydet(k, "Mobilya/Kanepe");
        }

        /// Süs mobilyası: yalnız model + çarpıştırıcı (KayKit). Önü -z.
        static void SusleriKur()
        {
            foreach (var ad in new[] { "Koltuk", "Lamba", "Dolap", "Tablo", "Kaktus" })
            {
                var k = new GameObject(ad).transform;
                var mm = MobilyaModeli(k, ad, Vector3.zero, 0);
                if (mm == null) { Object.DestroyImmediate(k.gameObject); continue; }
                MinderleriSil(mm, ad); // koltuğun minderi ayrı eşya (Esya/KoltukMinderi)
                if (ad == "Tablo") Resim(k, "Tablo_Salon", new Vector3(0, 0, -0.077f), new Vector2(0.882f, 0.482f), true);
                Kaydet(k, "Mobilya/" + ad);
            }
            DolapSaksisizKur();
        }

        /// Bölüm 2 için dolap: KayKit dolabın üstündeki saksı (kaktüslerle) modelden ayıklanır, yeri kutuya kalır
        /// (kullanıcı 2026-12-13: kutu süslerin üstünde havada duruyordu). Süs parçaları modelde ayrı, bağlı üçgen kümeleridir;
        /// üst yüzeyin (y 0,5) üstünde ve +x ucundaki kümeler (saksı + kaktüsler) atılır. Çerçeve ve turuncu kutu kalır.
        static void DolapSaksisizKur()
        {
            var k = new GameObject("DolapSaksisiz").transform;
            var m = MobilyaModeli(k, "Dolap", Vector3.zero, 0);
            if (m == null) { Object.DestroyImmediate(k.gameObject); return; }
            var mf = m.GetComponentInChildren<MeshFilter>();
            var yeni = KumeSil(mf.sharedMesh, b => b.center.y > 0.55f && b.center.x > 0.15f);
            yeni.name = "Dolap_saksisiz";
            string yol = MobilyaKlasor + "/Dolap_saksisiz.asset";
            AssetDatabase.DeleteAsset(yol); AssetDatabase.CreateAsset(yeni, yol);
            mf.sharedMesh = yeni;
            if (mf.TryGetComponent<MeshCollider>(out var mc)) mc.sharedMesh = yeni;
            // saksının boşalttığı yer: serbest yuva "dolap" (Bölüm 1'de makul ama yanlış yer: çocuk yetişir)
            var y = Ekle<Yuva>(k, "UstYeri", new Vector3(0.3f, 0.5f, 0f)); y.kimlik = "dolap"; y.serbest = true; y.alan = new Vector2(0.18f, 0.2f);
            Kaydet(k, "Mobilya/DolapSaksisiz");
        }

        /// Ağdaki birbirine bağlı üçgen kümelerinden koşula uyanları atar (yeni ağ döner; köşeler aynı kalır).
        static Mesh KumeSil(Mesh kaynak, System.Func<Bounds, bool> sil)
        {
            var v = kaynak.vertices; var t = kaynak.triangles;
            var anahtar = new Dictionary<Vector3Int, int>(); var no = new int[v.Length];
            for (int i = 0; i < v.Length; i++)
            {
                var q = Vector3Int.RoundToInt(v[i] * 10000f);
                if (!anahtar.TryGetValue(q, out int n)) { n = anahtar.Count; anahtar[q] = n; }
                no[i] = n;
            }
            var ata = new int[anahtar.Count]; for (int i = 0; i < ata.Length; i++) ata[i] = i;
            int Bul(int x) { while (ata[x] != x) { ata[x] = ata[ata[x]]; x = ata[x]; } return x; }
            for (int i = 0; i < t.Length; i += 3) { int a = Bul(no[t[i]]); ata[Bul(no[t[i + 1]])] = a; ata[Bul(no[t[i + 2]])] = a; }
            var kutular = new Dictionary<int, Bounds>();
            for (int i = 0; i < t.Length; i += 3)
            {
                int g = Bul(no[t[i]]);
                var b = kutular.TryGetValue(g, out var o) ? o : new Bounds(v[t[i]], Vector3.zero);
                b.Encapsulate(v[t[i]]); b.Encapsulate(v[t[i + 1]]); b.Encapsulate(v[t[i + 2]]); kutular[g] = b;
            }
            var kalan = new List<int>();
            for (int i = 0; i < t.Length; i += 3)
                if (!sil(kutular[Bul(no[t[i]])])) { kalan.Add(t[i]); kalan.Add(t[i + 1]); kalan.Add(t[i + 2]); }
            var m = Object.Instantiate(kaynak);
            m.subMeshCount = 1; m.SetTriangles(kalan, 0); m.RecalculateBounds();
            return m;
        }

        // ---------------- eşya ----------------
        static readonly Vector2[] VazoProfili = { new(0, 0), new(0.072f, 0), new(0.09f, 0.054f), new(0.099f, 0.135f), new(0.077f, 0.225f), new(0.041f, 0.279f), new(0.045f, 0.324f), new(0.063f, 0.351f), new(0.045f, 0.351f), new(0.032f, 0.315f) }; // 0,35 m
        /// Odanın iç duvar yüzeyleri (x en az/en çok, z en az/en çok), metre.
        static readonly Vector4 OdaSiniri = new(-2.5f, 2.5f, -2.5f, 2.5f);
        static readonly Color VazoMavi = new(0.30f, 0.56f, 0.88f);

        static void VazoKur()
        {
            var v = new GameObject("Vazo").transform;
            // Blender modeli (esya_modelle.py: Vazo): seramik gövde, krem şeritler, nokta deseni, çiçek (2026-12-15)
            Color krem = new(0.98f, 0.93f, 0.80f), yesil = new(0.35f, 0.62f, 0.30f), pembe = new(1f, 0.45f, 0.55f);
            ModelEkle(v, "Vazo", Vector3.zero, 0f, 1f, MP("Govde", VazoMavi), MP("Serit", krem), MP("Nokta", krem), MD("Sap", yesil), MD("Yaprak", yesil), MP("Tac", pembe), MP("Gobek", new Color(0.98f, 0.80f, 0.33f)));
            var col = v.gameObject.AddComponent<CapsuleCollider>(); col.center = new Vector3(0, 0.22f, 0); col.height = 0.44f; col.radius = 0.095f;
            col.sharedMaterial = FizikMalzemesi("Seramik", 0.08f, 0.6f);
            var tutamak = v.gameObject.AddComponent<SphereCollider>(); tutamak.isTrigger = true; tutamak.center = new Vector3(0, 0.2f, 0); tutamak.radius = 0.26f; // kolay tutulsun (parmak ucu küçük vazoyu ıskalamasın)
            Govde(v, 0.8f);
            var s = v.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "vazo"; s.parcaRengi = VazoMavi; s.kirilgan = true;
            s.yaricap = 0.11f; s.boy = 0.45f; s.izBoyu = 0.34f; s.kaldirma = 0.06f; s.odaSiniri = OdaSiniri;
            Kaydet(v, "Esya/Vazo");
        }

        static void KupKur()
        {
            var k = new GameObject("Kup", typeof(MeshFilter), typeof(MeshRenderer));
            var kb = k.AddComponent<Kutu3B>(); kb.boyut = Vector3.one * 0.18f; kb.kose = 0.2f; kb.malzeme = Kutu3B.Malzeme.Plastik;
            kb.renk = new Color(1f, 0.71f, 0.18f); kb.golgeVer = true; kb.carpisma = true; kb.Kur();
            k.GetComponent<BoxCollider>().sharedMaterial = FizikMalzemesi("Plastik", 0.35f, 0.5f);
            // yüz süsleri (Blender: KupSusu): kabartma çerçeve + daire/üçgen/yıldız/kalp; küpün kendisi Kutu3B kalır (bölüm rengi onu boyar) (2026-12-15)
            ModelEkle(k.transform, "KupSusu", Vector3.zero, 0f, 1f, MP("Sekil0", new Color(0.80f, 0.30f, 0.28f)), MP("Sekil1", new Color(0.36f, 0.52f, 0.78f)),
                MP("Sekil2", new Color(0.93f, 0.80f, 0.35f)), MP("Sekil3", new Color(0.45f, 0.66f, 0.40f)), MP("Cerceve", new Color(0.97f, 0.94f, 0.86f)));
            var tutamak = k.AddComponent<SphereCollider>(); tutamak.isTrigger = true; tutamak.radius = 0.2f;
            Govde(k.transform, 0.15f);
            var s = k.AddComponent<SurukleEsya>(); s.kimlik = "kup"; s.yaricap = 0.1f; s.boy = 0.18f; s.izBoyu = 0.3f; s.kaldirma = 0.06f; s.parcaRengi = kb.renk; s.odaSiniri = OdaSiniri;
            Kaydet(k.transform, "Oyuncak/Kup");
        }

        // ---------------- karakter ----------------
        static void CocukKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            var kok = new GameObject("Cocuk").transform;
            var cocuk = kok.gameObject.AddComponent<Cocuk>();
            // beden: boşta sallanır; kök yürür ve döner (yüz -z yönünde)
            var beden = Bos("Beden", kok, Vector3.zero, 0);
            var anim = CocukModeli(beden); // gerçek model (Modeller/Cocuk); yoksa kutu yer tutucu
            Transform bas; Canlilik can = null;
            if (anim != null) bas = anim.GetBoneTransform(HumanBodyBones.Head);
            else {
            Kutu(beden, "Bacaklar", new Vector3(0.36f, 0.4f, 0.24f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.25f, 0.35f, 0.60f), new Vector3(0, 0.2f, 0), true);
            Kutu(beden, "Govde", new Vector3(0.46f, 0.5f, 0.32f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.93f, 0.33f, 0.26f), new Vector3(0, 0.62f, 0), true);
            bas = Bos("Bas", beden, new Vector3(0, 0.88f, 0), 0);
            Kutu(bas, "Yuz", new Vector3(0.5f, 0.48f, 0.46f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.82f, 0.66f), new Vector3(0, 0.24f, 0), true);
            Kutu(bas, "Sac", new Vector3(0.54f, 0.22f, 0.5f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.45f, 0.26f, 0.14f), new Vector3(0, 0.44f, 0.03f), true);
            Kutu(bas, "Goz1", new Vector3(0.07f, 0.09f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.12f, 0.08f, 0.06f), new Vector3(-0.1f, 0.27f, -0.23f), false);
            Kutu(bas, "Goz2", new Vector3(0.07f, 0.09f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.12f, 0.08f, 0.06f), new Vector3(0.1f, 0.27f, -0.23f), false);
            Kutu(bas, "Agiz", new Vector3(0.16f, 0.04f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.62f, 0.20f, 0.18f), new Vector3(0, 0.14f, -0.23f), false);
            can = beden.gameObject.AddComponent<Canlilik>(); can.bas = bas; can.zipla = 0.05f; can.sallan = 5f;
            }
            float balonY = anim != null ? 1.42f : 1.9f;

            // keçe düşünce balonu (0,5 m; kameraya döner, çocuğun başının sağ üstünde): niyet simgesi + "!", planı bozulunca "?", ağır çekimde geri sayım
            var balon = Bos("DusunceBalonu", kok, new Vector3(0, balonY, 0), 0);
            var bak = balon.gameObject.AddComponent<KamerayaBak>(); bak.takip = kok; bak.ofset = new Vector2(0.36f, balonY); bak.kacin = true; // eşya kapatmasın (Seviye 2 yastık)
            var bulut = Ekle<SpriteRenderer>(balon, "Bulut", Vector3.zero);
            bulut.sprite = Sprite_("Balon"); bulut.sortingOrder = 50; bulut.shadowCastingMode = ShadowCastingMode.Off;
            var simge = Ekle<SpriteRenderer>(balon, "Simge", new Vector3(0, 0.058f, -0.004f));
            simge.sprite = Sprite_("Simgeler/vazo"); simge.color = VazoMavi; simge.sortingOrder = 51; simge.shadowCastingMode = ShadowCastingMode.Off;
            TextMeshPro BalonYazi(string ad, string metin, Vector3 yer, float boy, Color renk)
            {
                var t = Ekle<TextMeshPro>(balon, ad, yer);
                t.font = ay.baslikYazi; t.text = metin; t.fontSize = boy; t.color = renk; t.sortingOrder = 52;
                t.alignment = TextAlignmentOptions.Center; t.rectTransform.sizeDelta = new Vector2(0.4f, 0.26f);
                return t;
            }
            var unlem = BalonYazi("Unlem", "!", new Vector3(0.16f, 0.07f, -0.005f), 2.2f, new Color(0.88f, 0.31f, 0.23f));
            var soru = BalonYazi("Soru", "?", new Vector3(0, 0.06f, -0.005f), 2.6f, new Color(0.49f, 0.42f, 0.66f));
            var sayac = BalonYazi("Sayac", "3", new Vector3(0, 0.058f, -0.005f), 2.8f, new Color(0.42f, 0.29f, 0.23f));

            // kinematik gövde: eşyalar içinden geçmez, çocuk yürürken onları iter (Ignore Raycast: eşya başına konmasın)
            var crb = kok.gameObject.AddComponent<Rigidbody>(); crb.isKinematic = true; crb.interpolation = RigidbodyInterpolation.Interpolate;
            var ccol = kok.gameObject.AddComponent<CapsuleCollider>(); ccol.center = new Vector3(0, 0.53f, 0); ccol.height = anim != null ? 1.06f : 1.25f; ccol.radius = 0.24f;
            kok.gameObject.layer = 2;
            cocuk.beden = can; cocuk.animator = anim; cocuk.bas = bas; cocuk.balon = balon; cocuk.balonSimge = simge; cocuk.unlem = unlem; cocuk.soru = soru; cocuk.sayac = sayac;
            cocuk.el = anim != null ? anim.GetBoneTransform(HumanBodyBones.RightHand) : beden;
            if (anim != null) cocuk.eller = anim.gameObject.AddComponent<CocukElleri>(); // eşya alma/sarılma IK'sı
            if (anim != null) { TutmaNoktasi(anim, kok, out cocuk.tutmaKonum, out cocuk.tutmaAci); cocuk.tutmaVar = true; }
            // "çocuğa ver": ayağının dibine (~40 cm) bırakılan eşya çocuğa verilmiş sayılır (yuva "cocuk"; çocukla birlikte döner/yürür)
            var ver = Ekle<Yuva>(kok, "VerYeri", Vector3.zero); ver.kimlik = "cocuk"; ver.serbest = true; ver.alan = new Vector2(0.4f, 0.4f);
            Kaydet(kok, "Karakter/Cocuk");
        }

        // ---------------- bölümler ----------------
        static T Varlik<T>(string yol) where T : ScriptableObject
        {
            var v = AssetDatabase.LoadAssetAtPath<T>(yol);
            if (v == null && yol.Contains(BolumKlasoru)) v = AssetDatabase.LoadAssetAtPath<T>(ArsivYolu(yol)); // listede olmayan bölüm arşivde (2026-12-16)
            if (v == null) { v = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(v, yol); }
            return v;
        }

        // Kullanılmayan bölüm verileri (2026-12-16, öneriler kararı): oyun listesinde olmayan BolumVerisi'ler Resources dışına,
        // Assets/_Oyun/Arsiv/Bolumler'e taşınır (yapıya girmez, kurucu yine bulur ve günceller; listeye dönerse geri taşınır).
        const string BolumKlasoru = "/Resources/Bolumler/";
        static string ArsivYolu(string yol) => Kok + "/Arsiv/Bolumler/" + System.IO.Path.GetFileName(yol);

        [MenuItem("Yaramaz/Kullanılmayan bölümleri arşivle")]
        public static void KullanilmayanBolumleriArsivle()
        {
            var liste = AssetDatabase.LoadAssetAtPath<BolumListesi>(Kok + "/Resources/BolumListesi.asset");
            if (liste == null || liste.bolumler == null || liste.bolumler.Length == 0) { Debug.LogWarning("[Arşiv] liste yok"); return; }
            var kullanilan = new HashSet<string>();
            foreach (var b in liste.bolumler) if (b != null) kullanilan.Add(AssetDatabase.GetAssetPath(b));
            Klasor(Kok + "/Arsiv"); Klasor(Kok + "/Arsiv/Bolumler");
            int tasinan = 0, donen = 0;
            foreach (var g in AssetDatabase.FindAssets("t:BolumVerisi", new[] { Kok + "/Resources/Bolumler" }))
            {
                var yol = AssetDatabase.GUIDToAssetPath(g);
                if (kullanilan.Contains(yol)) continue;
                var hata = AssetDatabase.MoveAsset(yol, ArsivYolu(yol));
                if (string.IsNullOrEmpty(hata)) tasinan++; else Debug.LogWarning("[Arşiv] " + yol + ": " + hata);
            }
            foreach (var yol in kullanilan) // arşivde kalmış ama listeye dönmüş bölüm Resources'a geri
                if (yol.Contains("/Arsiv/Bolumler/") && string.IsNullOrEmpty(AssetDatabase.MoveAsset(yol, Kok + BolumKlasoru.TrimEnd('/') + "/" + System.IO.Path.GetFileName(yol)))) donen++;
            AssetDatabase.SaveAssets();
            Debug.Log($"[Arşiv] {tasinan} bölüm arşive taşındı, {donen} geri döndü.");
        }

        static void BolumleriKur()
        {
            var b1 = Varlik<BolumVerisi>(Kok + "/Resources/Bolumler/Bolum01.asset");
            Bolum01(b1); EditorUtility.SetDirty(b1);
            var b2 = Varlik<BolumVerisi>(Kok + "/Resources/Bolumler/Bolum02.asset");
            Bolum02(b2); EditorUtility.SetDirty(b2);
            var b3 = Varlik<BolumVerisi>(Kok + "/Resources/Bolumler/Bolum03.asset");
            Bolum03(b3); EditorUtility.SetDirty(b3);
            var liste = Varlik<BolumListesi>(Kok + "/Resources/BolumListesi.asset");
            // sıra (2026-12-13): vazo → kedi (tek adım, ağır çekim) → priz (dokunma + kilitli kutu + zincir)
            BolumVerisi Yeni(string ad, System.Action<BolumVerisi> kur)
            {
                var b = Varlik<BolumVerisi>(Kok + "/Resources/Bolumler/" + ad + ".asset");
                kur(b); EditorUtility.SetDirty(b); return b;
            }
            var b4 = Yeni("Bolum04", Seviye04); var b5 = Yeni("Bolum05", Seviye05); var b6 = Yeni("Bolum06", Seviye06);
            var b7 = Yeni("Bolum07", Seviye07); var b8 = Yeni("Bolum08", Seviye08); var b9 = Yeni("Bolum09", Seviye09);
            var b10 = Yeni("Bolum10", Seviye10);
            // Dünya 1 yeniden tasarım (2026-12-14, Tasarim/Bolum_Yeniden_Tasarim.md §2): ilk 10 seviye yeni sırada ve yeni haliyle.
            // Yıldızlar veri adına bağlı: yerinden oynayan seviye adını korur; yeni Seviye 10 yeni ad (Yn10_Araba) alır.
            // Henüz yapılmayan YENİ yuvalar (12, 13, 28, 30, 36) geçici olarak Dünya 2 yedeğindeki seviyelerle dolu (liste 40 oynanır kalsın);
            // Sv06 Seviye 6'ya gömüldü: varlığı "Dünya 2 yedeği" olarak durur, listede yok.
            var sv06 = Yeni("Sv06", Sv06); // yedek (listede değil)
            // Bölüm 2 (2026-12-14): yuva 12 ve 13 yeni seviyeler (Yn12_Hediye, Yn13_Kapi); geçici dolgular Sv07, Sv14 Dünya 2 yedeğine döndü
            var sv07 = Yeni("Sv07", Sv07); var sv14 = Yeni("Sv14", Sv14); // yedek (listede değil)
            // Seviye 27–34 (2026-12-14, §3d): yuva 28 ve 30 yeni seviyeler (Yn28_Ucurtma, Yn30_Izler); geçici dolgular Sv22, Sv30 Dünya 2 yedeği
            var sv22 = Yeni("Sv22", Sv22); var sv30 = Yeni("Sv30", Sv30); // yedek (listede değil)
            // Seviye 35–40 (2026-12-14, §3e): yuva 36 yeni seviye (Yn36_Sut); geçici dolgu Sv36 Dünya 2 yedeği
            var sv36 = Yeni("Sv36", Sv36); // yedek (listede değil)
            liste.bolumler = new[]
            {
                b1, b3, b5, Yeni("Sv02", Sv02), b4, b6, Yeni("Sv04", Sv04), b2, // 2026-12-15: 5 ↔ 6 (koridor önce, banyo sonra; yıldızlar ada bağlı)
                b7, Yeni("Yn10_Araba", Yn10Araba), Yeni("Sv10", Sv10), Yeni("Yn12_Hediye", Yn12Hediye), Yeni("Yn13_Kapi", Yn13Kapi), Yeni("Sv18", Sv18), Yeni("Sv13", Sv13), b9,
                b8, Yeni("Sv21", Sv21), Yeni("Sv12", Sv12), Yeni("Sv23", Sv23), Yeni("Sv27", Sv27), Yeni("Sv19", Sv19), Yeni("Sv15", Sv15), Yeni("Sv24", Sv24),
                Yeni("Sv26", Sv26), Yeni("Sv31", Sv31), Yeni("Sv28", Sv28), Yeni("Yn28_Ucurtma", Yn28Ucurtma), Yeni("Sv29", Sv29), Yeni("Yn30_Izler", Yn30Izler), Yeni("Sv20", Sv20), Yeni("Sv32", Sv32),
                Yeni("Sv33", Sv33), Yeni("Sv38", Sv38), Yeni("Sv34", Sv34), Yeni("Yn36_Sut", Yn36Sut), Yeni("Sv35", Sv35), Yeni("Sv37", Sv37), Yeni("Sv39", Sv39), b10,
            };
            // özel seviyeler: Ters Gün (yardım et) ve Bonus (çok doğru yol, ilk bitirişte +1 ipucu). Yeni planda 2 Bonus (Sv15, Sv31) +
            // 1 Ters Gün (yuva 30, Yn30_Izler); yedekler (Sv07 Bonus, Sv14/Sv30 Ters Gün) kendi türünü korur
            foreach (var b in liste.bolumler)
            {
                b.ozel = b.name is "Yn30_Izler" ? BolumOzel.TersGun
                       : b.name is "Sv07" or "Sv15" or "Sv31" ? BolumOzel.Bonus : BolumOzel.Normal;
                EditorUtility.SetDirty(b);
            }
            sv06.ozel = BolumOzel.TersGun; EditorUtility.SetDirty(sv06);
            sv07.ozel = BolumOzel.Bonus; EditorUtility.SetDirty(sv07);
            sv14.ozel = BolumOzel.TersGun; EditorUtility.SetDirty(sv14);
            sv30.ozel = BolumOzel.TersGun; EditorUtility.SetDirty(sv30);
            sv22.ozel = BolumOzel.Normal; EditorUtility.SetDirty(sv22);
            sv36.ozel = BolumOzel.Normal; EditorUtility.SetDirty(sv36);
            liste.gruplar = VarsayilanGruplar(); EditorUtility.SetDirty(liste);
        }

        /// Bölüm 1 (Salon): çocuk masadaki vazoya koşuyor. Doğru: vazoyu rafa kaldır.
        /// Donma: çocuk vazoya yaklaşınca hamlesinin ortasında donar (süre yok); oyuncu hamle yapınca sonuç oynar.
        /// Yanlış ama denenebilir: kanepeye koy (kanepe trambolin olur), yere koy (vazo top olur).
        static void Bolum01(BolumVerisi b)
        {
            var vazoSimge = Sprite_("Simgeler/vazo");
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("oyun.gorev.vazo", "Çocuk vazoya gözünü dikti!");
            b.gorevSimge = vazoSimge;
            b.bitisYazisi = new Metin("bitis.vazo", "Vazo kurtarıldı!");
            b.oda = Prefab("Oda/Salon");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri;
            // yeniden tasarım (2026-12-14, Seviye 1 · Salon A · T1): elinde papatya demeti; TV/pil/kumanda çıktı (Seviye 4'ün aha'sı),
            // gizli yol: dolabın üstündeki plastik bardağı ver → papatyaları bardağa koyar (asıl isteği bir kap)
            b.cocukElinde = Prefab("Esya/PapatyaDemeti");
            b.tema = new RenkTemasi();
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Raf"), konum = new Vector3(2.35f, 1.4f, 0.5f) },
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(0.9f, 0, -0.6f) },
                new Yerlesim { prefab = Prefab("Esya/Vazo"), konum = new Vector3(0.9f, 0.725f, -0.6f) },
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = new Vector3(-0.6f, 0, 1.9f) },
                new Yerlesim { prefab = Prefab("Mobilya/Koltuk"), konum = new Vector3(1.85f, 0, 1.55f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-2.1f, 0, 2.1f) },
                // kapaklı dolap (2026-12-13): vazoyu içine koyup kapağı kapatmak da doğru çözüm; üstü (0,95 m) çocuğun yetiştiği yer
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(2.27f, 0, -1.3f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/Tablo"), konum = new Vector3(-0.6f, 1.45f, 2.45f) },
                new Yerlesim { prefab = Prefab("Esya/PlastikBardak"), konum = new Vector3(2.27f, 0.95f, -1.3f), aci = 30 },
                Minder("KanepeMinderiSol", "yastik1", new Vector3(-0.6f, 0, 1.9f)),
                Minder("KanepeMinderiSag", "yastik2", new Vector3(-0.6f, 0, 1.9f), 0f, 0.035f),
                Minder("KoltukMinderi", "yastik3", new Vector3(1.85f, 0, 1.55f), 90f),
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.42f, 0.09f, 0.3f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup2", konum = new Vector3(-0.25f, 0.09f, -1.35f), aci = 25, renk = new Color(0.30f, 0.75f, 0.63f, 1f) },
            };
            b.cocukYeri = new Vector3(0.05f, 0, 1.05f); b.cocukAci = 150f;
            b.ilkDurum = "vazo";
            // sürükleme öğreticisi (ilk oturum, 2026-12-15): vazodan rafa sürükleyen el; ilk sürüklemeye dek ağır çekim sayacı başlamaz
            b.ogretEsya = "vazo"; b.ogretYer = "raf";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "vazo", niyetSimge = vazoSimge, niyetRenk = VazoMavi, hedef = "vazo", yaklasma = 0.5f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "alcak", // vazoya yetişirse kapar
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "raf", sonuc = Sonuc.Basari },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "kanepe", sonuc = Sonuc.Kaza, kaza = "kanepe" },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "yer", sonuc = Sonuc.Kaza, kaza = "yer" },
                        // makul ama yanlış: dolabın üstü (0,5 m) — çocuk uzanıp yetişir
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "dolap", sonuc = Sonuc.Kaza, kaza = "dolap" },
                        // erişim kuralı: yuvasız yer çocuğun yetiştiği yükseklikteyse (koltuk, masa, sandalye) ya da çocuğa verilirse kaza; yetişemediği yükseklikte güvende
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "yuksek", sonuc = Sonuc.Basari },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "alcak", sonuc = Sonuc.Kaza, kaza = "alcak" },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "alcak", hemen = true },
                        // ikinci doğru çözüm: vazo kapaklı dolabın içinde, kapak kapalı (çocuk kilidi)
                        new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "dolapKapali", sonuc = Sonuc.Basari },
                        // gizli: dolabın üstündeki plastik bardağı ver → papatyaları bardağa koyar (vazo değil, kap istiyordu)
                        new Gecis { olay = OlayTuru.Konuldu, esya = "bardak", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true }
                            .BitisIle("bitis.vazo.bardak", "Papatyalar bardağa kondu: vazo yerinde, çocuk kendi vazosunu buldu!"),
                    },
                    istek = new[] { "kap", "cicek" },
                    ipucuEsya = "vazo", ipucuYer = "raf", ipucuYazisi = new Metin("ipucu.vazo", "Vazoyu duvardaki rafa kaldır."),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kanepe", yazi = new Metin("kaza.kanepe", "Kanepe trambolin oldu, vazo uçtu!"), kirilan = "vazo", nereye = "kanepe", yaklasma = 0.62f },
                new Kaza { kimlik = "yer", yazi = new Metin("kaza.yer", "Vazo top oldu: gol!"), kirilan = "vazo", yaklasma = 0.35f },
                new Kaza { kimlik = "alcak", yazi = new Metin("kaza.vazoAlcak", "Çocuk uzanıp vazoyu kaptı, sevinçten havaya kaldırdı: çat!"), kirilan = "vazo", yaklasma = 0.4f },
                new Kaza { kimlik = "dolap", yazi = new Metin("kaza.dolap", "Boyu yetti! Vazo dolaptan kapıldı, çat!"), kirilan = "vazo", nereye = "dolap", yaklasma = 0.45f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("kaza.kirildi", "Çat! Vazo paramparça oldu."), kirilan = "vazo" },
            };
        }
    }
}
