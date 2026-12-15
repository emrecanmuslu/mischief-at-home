using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 1 yeni plan (2026-12-15, kökteki Dunya1_40Bolum_YeniPlan.md): yeni mekaniklerin eşyaları (şeker sepeti + balonlar, keçe makas,
    /// robot süpürge, un/kırıntı yığınları, saç kurutma makinesi, baloncuk halkası, hasır yakalama sepeti, peçete kutusu, sarı çizmeler,
    /// çamaşır makinesi, bahçe hortumu, dalda top + ağaç, meyve suyu sebili, dolabilen bardak/kupa, koli bandı, uyuyan baba).
    /// Hepsi keçe/plastik kutulardan koddan kurulur (indirme yok).
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Yeni Plan · 40 bölümü kur")]
        public static void YeniPlanKur()
        {
            YeniTasarimPrefablari();
            B1DavulKur();
            BahcePrefablari();
            YeniPlanPrefablari();
            BolumleriKur();
            YeniPlanListesi();
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] Yeni plan: prefablar ve 40 bölüm kuruldu.");
        }

        static readonly Color YpKirmizi = new(0.88f, 0.30f, 0.26f), YpSari = new(0.98f, 0.80f, 0.30f), YpMavi = new(0.40f, 0.62f, 0.88f),
            YpYesil = new(0.45f, 0.72f, 0.40f), YpKrem = new(0.95f, 0.91f, 0.82f), YpGri = new(0.72f, 0.74f, 0.76f), YpKoyu = new(0.28f, 0.27f, 0.30f),
            YpHasir = new(0.80f, 0.64f, 0.40f), YpTuruncu = new(0.96f, 0.58f, 0.22f);

        static void YeniPlanPrefablari()
        {
            SekerSepetiKur(); SadeSekerSepetiKur(); OrtuKur(); KeceMakasKur(); RobotSupurgeKur(); YiginKur("YnUnYigini", new Color(0.97f, 0.96f, 0.93f));
            YiginKur("YnKirinti", new Color(0.70f, 0.48f, 0.28f)); SacKurutmaKur(); BaloncukHalkasiKur(); HasirSepetKur(); PeceteKur();
            SariCizmeKur(); CamasirMakinesiKur(); HortumKur(); AgacTopKur(); SebilKur(); DolanKapKur("YnBardak", "bardak", YpKirmizi, new Color(0.98f, 0.62f, 0.22f));
            DolanKapKur("YnKupa", "kupa", new Color(0.55f, 0.72f, 0.86f), new Color(0.97f, 0.95f, 0.90f)); KoliBandiKur(); TermosKur(); UyuyanBabaKur(); KapiHedefiKur();
        }

        static Transform YpKok(string ad) => new GameObject(ad).transform;

        // ------------------------------------------------------------------ Seviye 3: şeker sepeti + balonlar + kurdele, makas
        static void SekerSepetiKur()
        {
            var k = YpKok("YnSekerSepeti");
            const float w = 0.28f, h = 0.14f, d = 0.2f;
            Kutu(k, "Dip", new Vector3(w, 0.02f, d), 0.3f, KM.Ahsap, YpHasir, new Vector3(0, 0.01f, 0), true);
            Kutu(k, "On", new Vector3(w, h, 0.02f), 0.3f, KM.Ahsap, YpHasir, new Vector3(0, h / 2, -d / 2), true);
            Kutu(k, "Arka", new Vector3(w, h, 0.02f), 0.3f, KM.Ahsap, YpHasir, new Vector3(0, h / 2, d / 2), true);
            Kutu(k, "Sol", new Vector3(0.02f, h, d), 0.3f, KM.Ahsap, YpHasir, new Vector3(-w / 2, h / 2, 0), true);
            Kutu(k, "Sag", new Vector3(0.02f, h, d), 0.3f, KM.Ahsap, YpHasir, new Vector3(w / 2, h / 2, 0), true);
            for (int i = 0; i < 3; i++) Kutu(k, "Orgu", new Vector3(w + 0.004f, 0.012f, d + 0.004f), 0.4f, KM.Ahsap, YpHasir * 0.82f, new Vector3(0, 0.035f + i * 0.04f, 0));
            Color[] seker = { YpKirmizi, YpSari, YpYesil, new(0.85f, 0.50f, 0.80f), YpMavi };
            for (int i = 0; i < 9; i++)
                Kutu(k, "Seker", new Vector3(0.06f, 0.035f, 0.04f), 0.5f, KM.Plastik, seker[i % seker.Length], new Vector3(-0.09f + (i % 3) * 0.09f, h - 0.005f + (i / 3) * 0.012f, -0.05f + (i / 3) * 0.05f));
            B1Cubuk(k, "Sap", new Vector3(-w / 2, h, 0), new Vector3(0, h + 0.12f, 0), 0.015f, YpHasir * 0.9f);
            B1Cubuk(k, "Sap2", new Vector3(0, h + 0.12f, 0), new Vector3(w / 2, h, 0), 0.015f, YpHasir * 0.9f);
            var balon = Bos("Balonlar", k, new Vector3(0, h + 0.12f, 0), 0);
            Color[] br = { YpKirmizi, YpSari, YpMavi };
            Vector3[] bu = { new(-0.13f, 0.62f, 0.02f), new(0.02f, 0.72f, -0.03f), new(0.15f, 0.6f, 0.03f) };
            for (int i = 0; i < 3; i++)
            {
                B1Cubuk(balon, "Ip", Vector3.zero, bu[i] - Vector3.up * 0.1f, 0.004f, new Color(0.95f, 0.95f, 0.95f));
                Kutu(balon, "Balon", new Vector3(0.2f, 0.24f, 0.2f), 0.5f, KM.Plastik, br[i], bu[i], true);
                Kutu(balon, "Dugum", new Vector3(0.03f, 0.03f, 0.03f), 0.5f, KM.Plastik, br[i] * 0.85f, bu[i] - Vector3.up * 0.125f);
            }
            // kurdele: sepetin dibinden masa ayağına (aşağı, 0,72 m); kesilince düşer
            var kur = Kutu(k, "Kurdele", new Vector3(0.025f, 0.72f, 0.012f), 0.3f, KM.Duz, YpKirmizi, new Vector3(0.1f, -0.36f, 0.08f));
            var bs = k.gameObject.AddComponent<BalonluSepet>(); bs.balonlar = balon; bs.kurdele = kur.transform;
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.4f, 0); c.size = new Vector3(0.34f, 0.85f, 0.26f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "sepet";
            Kaydet(k, "Esya/YnSekerSepeti");
        }

        /// Seviye 3 (örtü, 2026-12-15): balonsuz hasır şeker sepeti (28 x 14 x 20 cm, yay kulplu); örtülebilsin diye tek kutu çarpıştırıcı.
        static void SadeSekerSepetiKur()
        {
            var k = YpKok("YnSekerSepetiSade");
            const float w = 0.28f, h = 0.14f, d = 0.2f;
            Kutu(k, "Dip", new Vector3(w, 0.02f, d), 0.3f, KM.Ahsap, YpHasir, new Vector3(0, 0.01f, 0), true);
            Kutu(k, "On", new Vector3(w, h, 0.02f), 0.3f, KM.Ahsap, YpHasir, new Vector3(0, h / 2, -d / 2), true);
            Kutu(k, "Arka", new Vector3(w, h, 0.02f), 0.3f, KM.Ahsap, YpHasir, new Vector3(0, h / 2, d / 2), true);
            Kutu(k, "Sol", new Vector3(0.02f, h, d), 0.3f, KM.Ahsap, YpHasir, new Vector3(-w / 2, h / 2, 0), true);
            Kutu(k, "Sag", new Vector3(0.02f, h, d), 0.3f, KM.Ahsap, YpHasir, new Vector3(w / 2, h / 2, 0), true);
            for (int i = 0; i < 3; i++) Kutu(k, "Orgu", new Vector3(w + 0.004f, 0.012f, d + 0.004f), 0.4f, KM.Ahsap, YpHasir * 0.82f, new Vector3(0, 0.035f + i * 0.04f, 0));
            Color[] seker = { YpKirmizi, YpSari, YpYesil, new(0.85f, 0.50f, 0.80f), YpMavi };
            for (int i = 0; i < 9; i++)
                Kutu(k, "Seker", new Vector3(0.06f, 0.035f, 0.04f), 0.5f, KM.Plastik, seker[i % seker.Length], new Vector3(-0.09f + (i % 3) * 0.09f, h - 0.005f + (i / 3) * 0.012f, -0.05f + (i / 3) * 0.05f));
            Halka(k, "Kulp", w / 2, 0.008f, 180f, YpHasir * 0.9f, new Vector3(0, h, 0), Vector3.zero, true);
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, (h + w / 2) / 2, 0); c.size = new Vector3(w, h + w / 2, d);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "sepet";
            Kaydet(k, "Esya/YnSekerSepetiSade");
        }

        /// Kareli masa örtüsü (62 cm, kumaş: Ortu). Yerleştiği yerin üstünden bırakılıp oturtulur (sandalyeye dökülür).
        static void OrtuKur()
        {
            var k = YpKok("YnOrtu");
            k.gameObject.AddComponent<MeshFilter>(); k.gameObject.AddComponent<MeshRenderer>();
            var b = k.gameObject.AddComponent<BoxCollider>(); b.isTrigger = true; b.size = new Vector3(0.4f, 0.1f, 0.4f);
            var o = k.gameObject.AddComponent<Ortu>(); o.kimlik = "ortu"; o.hedef = "sepet";
            Kaydet(k, "Esya/YnOrtu");
        }

        static void KeceMakasKur()
        {
            var k = YpKok("YnMakas");
            Color celik = new(0.62f, 0.66f, 0.72f), sap = YpTuruncu;
            // ayrıntılı çocuk makası (2026-12-15): sivri uçlu iki çelik bıçak çapraz, vida, iki halka sap (biri oval), sap boyunları
            for (int i = 0; i < 2; i++)
            {
                float yon = i == 0 ? -1f : 1f;
                var bic = Bos("Bicak" + (i == 0 ? "A" : "B"), k, new Vector3(0, 0.005f + i * 0.004f, 0.005f), k.gameObject.layer); bic.localEulerAngles = new Vector3(0, yon * 7f, 0);
                Kutu(bic, "Govde", new Vector3(0.018f, 0.007f, 0.085f), 0.3f, KM.Plastik, celik, new Vector3(-yon * 0.002f, 0, 0.045f));
                Kutu(bic, "Uc", new Vector3(0.011f, 0.007f, 0.03f), 0.45f, KM.Plastik, celik, new Vector3(-yon * 0.001f, 0, 0.1f));
                Kutu(bic, "Agiz", new Vector3(0.003f, 0.0045f, 0.08f), 0.3f, KM.Plastik, celik * 1.08f, new Vector3(yon * 0.007f, 0, 0.05f));
                var boyun = Kutu(bic, "Boyun", new Vector3(0.012f, 0.007f, 0.035f), 0.4f, KM.Plastik, sap, new Vector3(-yon * 0.008f, 0, -0.02f)); boyun.transform.localEulerAngles = new Vector3(0, yon * 18f, 0);
                var h = Halka(bic, "Sap", 0.019f, 0.0055f, 360f, sap, new Vector3(-yon * 0.027f, 0, -0.05f), new Vector3(90, 0, 0), true);
                h.transform.localScale = i == 0 ? new Vector3(1f, 1.35f, 1f) : Vector3.one;
            }
            Kutu(k, "Vida", new Vector3(0.012f, 0.012f, 0.012f), 0.5f, KM.Plastik, YpKoyu, new Vector3(0, 0.01f, 0.005f));
            KucukEsya(k, "makas", new Vector3(0, 0.008f, 0.02f), new Vector3(0.11f, 0.016f, 0.19f), 0.1f, 0.08f, FizikMalzemesi("Plastik", 0.3f, 0.5f), sap);
            var p = k.gameObject.AddComponent<PopUpTetik>(); p.mod = PopUpModu.Kes; p.olayEsya = "kurdele"; p.olayYer = "kesildi"; p.etkiKimlik = "sepet";
            Buyut(k, 1.5f, 0.1f);
            Kaydet(k, "Esya/YnMakas");
        }

        static void KoliBandiKur()
        {
            var k = YpKok("YnKoliBandi");
            for (int i = 0; i < 10; i++)
            {
                float a = i * 36f * Mathf.Deg2Rad;
                var p = Kutu(k, "Rulo", new Vector3(0.03f, 0.05f, 0.03f), 0.4f, KM.Plastik, YpTuruncu, new Vector3(Mathf.Sin(a) * 0.045f, 0.025f, Mathf.Cos(a) * 0.045f));
                p.transform.localEulerAngles = new Vector3(0, i * 36f, 0);
            }
            KucukEsya(k, "koliBandi", new Vector3(0, 0.025f, 0), new Vector3(0.12f, 0.05f, 0.12f), 0.1f, 0.1f, FizikMalzemesi("Plastik", 0.3f, 0.5f), YpTuruncu);
            var t = k.gameObject.AddComponent<PopUpTetik>(); t.mod = PopUpModu.Bant; t.olayEsya = "kurabiyeKutusu"; t.olayYer = "bantlandi";
            Buyut(k, 1.4f, 0.12f);
            Kaydet(k, "Esya/YnKoliBandi");
        }

        // ------------------------------------------------------------------ Seviye 6/15: robot süpürge ve yığınlar
        static void RobotSupurgeKur()
        {
            var k = YpKok("YnRobotSupurge");
            // Blender modeli (Araclar/Blender/esya/esya_modelle.py: RobotSupurge + RobotFirca); ön yüz +z (tampon), fırça ön sağda döner
            var beyaz = new Color(0.93f, 0.93f, 0.95f); var koyu = new Color(0.12f, 0.12f, 0.14f);
            var m = ModelEkle(k, "RobotSupurge", Vector3.zero, 180f, 1f, MP("Govde", beyaz), MP("Kapak", new Color(0.22f, 0.23f, 0.27f)), MP("Oluk", koyu),
                MP("Tampon", new Color(0.18f, 0.18f, 0.2f)), MP("Pencere", new Color(0.05f, 0.05f, 0.07f)), MP("Kule", beyaz), MP("KuleBant", koyu),
                MP("Dugme", new Color(0.86f, 0.86f, 0.89f)), MD("Led", new Color(0.4f, 0.7f, 1f)), MP("Dugme2", new Color(0.76f, 0.76f, 0.79f)),
                MP("Teker", new Color(0.1f, 0.1f, 0.1f)), MP("Sarhos", new Color(0.2f, 0.2f, 0.2f)));
            var isik = m.Find("Led");
            var f = Bos("Firca", k, new Vector3(0.11f, 0f, 0.11f), 0);
            ModelEkle(f, "RobotFirca", Vector3.zero, 0f, 1f, MP("Gobek", new Color(0.2f, 0.2f, 0.22f)), MD("Kil", YpKirmizi));
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.05f, 0); c.size = new Vector3(0.36f, 0.1f, 0.36f);
            var r = k.gameObject.AddComponent<RobotSupurge>(); r.kimlik = "supurge"; r.kediKimlik = "kedi"; r.firca = f; r.isik = isik.GetComponent<Renderer>();
            Kaydet(k, "Esya/YnRobotSupurge");
        }

        static void YiginKur(string ad, Color renk)
        {
            var k = YpKok(ad);
            var rnd = new System.Random(ad.Length * 7);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 51f * Mathf.Deg2Rad, r = i == 0 ? 0f : 0.06f + (float)rnd.NextDouble() * 0.06f;
                float s = i == 0 ? 0.13f : 0.07f + (float)rnd.NextDouble() * 0.04f;
                var p = Kutu(k, "Topak", new Vector3(s, s * 0.55f, s), 0.5f, KM.Duz, Color.Lerp(renk, Color.white, (float)rnd.NextDouble() * 0.15f), new Vector3(Mathf.Sin(a) * r, s * 0.22f, Mathf.Cos(a) * r));
                p.transform.localEulerAngles = new Vector3(0, i * 23f, 0);
            }
            k.gameObject.AddComponent<Kirinti>();
            k.gameObject.AddComponent<Etkilesimli>().kimlik = ad == "YnUnYigini" ? "un" : "kirinti";
            Kaydet(k, "Esya/" + ad);
        }

        // ------------------------------------------------------------------ Seviye 10/26: saç kurutma, baloncuk halkası
        static void SacKurutmaKur()
        {
            // taşınır saç kurutma (2026-12-15 telefon testi: duvardaki kutu modeli tanınmıyor, taşınamıyor, dokununca duvara dönüp
            // kayboluyordu; havası köpük topçuğu gibiydi): gerçekçi model (Blender), sürüklenen eşya; tutulduğu sürece çalışır, ağzı
            // taşındığı yöne döner, çizgi film rüzgârı + motor sesi (Ufleyici). Ağzı yerel +z; sapının ucuna oturur.
            var k = YpKok("YnSacKurutma");
            Color pembe = new(0.86f, 0.42f, 0.55f), koyu = new(0.27f, 0.25f, 0.28f);
            ModelEkle(k, "SacKurutma", Vector3.zero, 180f, 1f, MP("Govde", pembe), MP("Sap", pembe), MP("SapTaban", pembe * 0.88f),
                MP("Agiz", new Color(0.36f, 0.34f, 0.37f)), MP("Izgara", koyu), MP("IzgaraHalka", new Color(0.62f, 0.60f, 0.63f)),
                MP("Dugme", new Color(0.96f, 0.95f, 0.92f)), MP("Dugme2", new Color(0.95f, 0.78f, 0.35f)), MP("Kablo", koyu));
            var uc = Bos("Uc", k, new Vector3(0, 0.17f, 0.15f), 0);
            var s = KucukEsya(k, "sacKurutma", new Vector3(0, 0.1f, 0.01f), new Vector3(0.1f, 0.2f, 0.27f), 0.15f, 0.5f, FizikMalzemesi("Plastik", 0.3f, 0.5f), pembe);
            s.tutus = SurukleEsya.TutusTuru.TekEl;
            var u = k.gameObject.AddComponent<Ufleyici>(); u.uc = uc; u.menzil = 2.2f;
            Buyut(k, 1.25f, 0.5f);
            Kaydet(k, "Esya/YnSacKurutma");
        }

        static void BaloncukHalkasiKur()
        {
            var k = YpKok("YnBaloncukHalkasi");
            // ayrıntılı (2026-12-15): köpük suyu şişesi (etiket, vidalı kapak), kapaktan çıkan çubuk, kalın tam halka
            B1Canak(k, "Sise", new[] { new Vector2(0f, 0f), new Vector2(0.048f, 0f), new Vector2(0.052f, 0.01f), new Vector2(0.052f, 0.11f), new Vector2(0.044f, 0.13f), new Vector2(0.026f, 0.142f), new Vector2(0f, 0.142f) }, new Color(0.60f, 0.82f, 0.95f), Vector3.zero, 24);
            B1Canak(k, "Etiket", new[] { new Vector2(0f, 0.04f), new Vector2(0.0535f, 0.04f), new Vector2(0.0535f, 0.095f), new Vector2(0f, 0.095f) }, new Color(0.98f, 0.85f, 0.40f), Vector3.zero, 24);
            Kutu(k, "EtiketYildiz", new Vector3(0.025f, 0.025f, 0.006f), 0.5f, KM.Plastik, new Color(0.90f, 0.42f, 0.50f), new Vector3(0, 0.068f, -0.054f));
            B1Canak(k, "Kapak", new[] { new Vector2(0f, 0.138f), new Vector2(0.031f, 0.138f), new Vector2(0.031f, 0.168f), new Vector2(0.026f, 0.172f), new Vector2(0f, 0.172f) }, new Color(0.90f, 0.42f, 0.50f), Vector3.zero, 20);
            for (int i = 0; i < 8; i++) { float a = i * 45f * Mathf.Deg2Rad; Kutu(k, "KapakDis", new Vector3(0.004f, 0.026f, 0.004f), 0.4f, KM.Plastik, new Color(0.80f, 0.36f, 0.44f), new Vector3(Mathf.Sin(a) * 0.031f, 0.153f, Mathf.Cos(a) * 0.031f)); }
            B1Cubuk(k, "Cubuk", new Vector3(0, 0.17f, 0), new Vector3(0, 0.335f, 0), 0.01f, YpTuruncu);
            Halka(k, "Halka", 0.085f, 0.011f, 360f, YpTuruncu, new Vector3(0, 0.43f, 0), Vector3.zero, true);
            Kutu(k, "HalkaBaglanti", new Vector3(0.022f, 0.02f, 0.022f), 0.5f, KM.Plastik, YpTuruncu * 0.92f, new Vector3(0, 0.343f, 0));
            // (halka çevresindeki opak "baloncuk" topları kaldırıldı 2026-12-15: köpük gibi görünüyordu; gerçek baloncuklar üflenince çıkar)
            // taşınır (2026-12-15 telefon testi: yerdeki oyuncak kıpırdamıyordu): sürüklenen eşya; çarpıştırıcı şişe, tutma küresi halkaya kadar;
            // devrilmez (yalnız dikey eksende döner)
            KucukEsya(k, "baloncukHalkasi", new Vector3(0, 0.09f, 0), new Vector3(0.105f, 0.18f, 0.105f), 0.16f, 0.3f, FizikMalzemesi("Plastik", 0.3f, 0.5f), YpTuruncu);
            foreach (var sc in k.GetComponents<SphereCollider>()) if (sc.isTrigger) { sc.center = new Vector3(0, 0.26f, 0); sc.radius = 0.2f; }
            k.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            var h = k.gameObject.AddComponent<AkisHedefi>(); h.su = false; h.hava = true; h.sure = 1.0f; h.yaricap = 0.4f; h.olayEsya = "baloncukHalkasi"; h.olayYer = "ufuruldu";
            k.gameObject.AddComponent<BaloncukBulutu>();
            Kaydet(k, "Esya/YnBaloncukHalkasi");
        }

        // ------------------------------------------------------------------ Seviye 12: hasır yakalama sepeti; Seviye 15: peçete
        static void HasirSepetKur()
        {
            // gerçek hasır oyuncak sepeti (2026-12-15 kullanıcı kararı: kutu sepet komodine benziyordu; yakalama gerçek fizikle):
            // Blender modeli 1,25 ölçekte (yuvarlak, örgülü, iki kulplu, ağız çapı ~0,72 m, boy 0,40 m: beş oyuncak yan yana sığsın,
            // 2026-12-15); içi boş çarpıştırıcı (taban + 10 duvar),
            // kinematik gövde parmağı izler (SepetYakala)
            var k = YpKok("YnHasirSepet");
            Color h = YpHasir;
            var m = ModelEkle(k, "Sepet", Vector3.zero, 0f, 1.25f, ("Govde", h, KM.Ahsap), ("Cubuk", h * 0.86f, KM.Ahsap), ("Serit", h * 0.74f, KM.Ahsap),
                ("Kenar", h * 0.7f, KM.Ahsap), ("Kulp", h * 0.66f, KM.Ahsap));
            var tb = Bos("Taban", k, new Vector3(0, -0.02f, 0), 0).gameObject.AddComponent<BoxCollider>(); tb.size = new Vector3(0.62f, 0.08f, 0.62f);
            for (int i = 0; i < 10; i++)
            {
                float a = i * 36f;
                var d = Bos("Duvar" + i, k, Quaternion.Euler(0, a, 0) * new Vector3(0, 0.2f, 0.344f), 0);
                d.localRotation = Quaternion.Euler(-5f, a, 0);
                d.gameObject.AddComponent<BoxCollider>().size = new Vector3(0.25f, 0.42f, 0.05f);
            }
            var rb = k.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.Interpolate;
            var s = k.gameObject.AddComponent<SepetYakala>(); s.kimlik = "sepet"; s.atilacaklar = new[] { "top", "vazo", "kup1", "araba", "ayi" }; s.model = m;
            s.agizYaricap = 0.32f; s.agizYukseklik = 0.38f;
            // alan: odanın içi (duvar payı); içinden kameranın gördüğü, mobilyasız yerler oyunda seçilir (2026-12-15: yalnız halı değil)
            s.xAraligi = new Vector2(-1.75f, 1.75f); s.zAraligi = new Vector2(-1.75f, 1.75f); s.uzaklikAraligi = new Vector2(0.9f, 3.0f);
            Kaydet(k, "Esya/YnHasirSepet");
        }

        static void PeceteKur()
        {
            var k = YpKok("YnPecete");
            // Blender modeli (esya_modelle.py: IslakMendil): yumuşak paket, açık kapak, sarkan mendil, yanlarda dikiş
            var paket = new Color(0.45f, 0.72f, 0.64f); var beyaz = new Color(0.97f, 0.97f, 0.97f);
            ModelEkle(k, "IslakMendil", Vector3.zero, 0f, 1f, MD("Paket", paket), MD("Dikis", paket * 0.85f), MD("Etiket", new Color(0.92f, 0.56f, 0.46f)),
                MP("Cerceve", beyaz), MP("KapakPlaka", beyaz), MD("Agiz", new Color(0.76f, 0.86f, 0.83f)), MD("Mendil", Color.white));
            KucukEsya(k, "pecete", new Vector3(0, 0.03f, 0), new Vector3(0.2f, 0.06f, 0.12f), 0.12f, 0.1f, FizikMalzemesi("Kumas", 0.1f, 0.8f), Color.white);
            Kaydet(k, "Esya/YnPecete");
        }

        // ------------------------------------------------------------------ Seviye 18/40: sarı çizmeler (kilitli saklama)
        static void SariCizmeKur()
        {
            var k = YpKok("YnSariCizme");
            foreach (float x in new[] { -0.07f, 0.07f })
            {
                Kutu(k, "Konc", new Vector3(0.11f, 0.26f, 0.11f), 0.4f, KM.Plastik, YpSari, new Vector3(x, 0.15f, 0.02f), true);
                Kutu(k, "Ayak", new Vector3(0.11f, 0.07f, 0.2f), 0.5f, KM.Plastik, YpSari, new Vector3(x, 0.035f, -0.03f), true);
                Kutu(k, "Taban", new Vector3(0.115f, 0.02f, 0.205f), 0.4f, KM.Plastik, new Color(0.35f, 0.30f, 0.25f), new Vector3(x, 0.01f, -0.03f));
                Kutu(k, "Agiz", new Vector3(0.08f, 0.01f, 0.08f), 0.4f, KM.Duz, YpKoyu, new Vector3(x, 0.28f, 0.02f));
            }
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.15f, 0); c.size = new Vector3(0.3f, 0.3f, 0.26f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "cizme"; d.tekSefer = true; d.icindekiler = new[] { "anahtar" };
            var kl = k.gameObject.AddComponent<Kilit>(); kl.kapali = true; kl.anahtar = "-";
            Kaydet(k, "Esya/YnSariCizme");
        }

        // ------------------------------------------------------------------ Seviye 21: çamaşır makinesi
        static void CamasirMakinesiKur()
        {
            var k = YpKok("YnCamasirMakinesi");
            Color beyaz = new(0.95f, 0.95f, 0.94f);
            Kutu(k, "Govde", new Vector3(0.6f, 0.82f, 0.58f), 0.08f, KM.Plastik, beyaz, new Vector3(0, 0.41f, 0), true);
            Kutu(k, "Bant", new Vector3(0.6f, 0.12f, 0.02f), 0.2f, KM.Plastik, new Color(0.82f, 0.84f, 0.86f), new Vector3(0, 0.75f, -0.295f));
            // panel (kadran): dokununca yakın-plan kadran
            var panel = Bos("Panel", k, new Vector3(0.16f, 0.75f, -0.31f), 0);
            Kutu(panel, "Kadran", new Vector3(0.09f, 0.09f, 0.03f), 0.5f, KM.Plastik, YpGri, Vector3.zero, true);
            Kutu(panel, "Ibre", new Vector3(0.012f, 0.04f, 0.01f), 0.3f, KM.Plastik, YpKirmizi, new Vector3(0, 0.015f, -0.018f));
            Kutu(panel, "Isik", new Vector3(0.02f, 0.02f, 0.01f), 0.5f, KM.Plastik, YpYesil, new Vector3(-0.22f, 0, -0.012f));
            var pc = panel.gameObject.AddComponent<BoxCollider>(); pc.size = new Vector3(0.5f, 0.14f, 0.08f); pc.center = new Vector3(-0.14f, 0, 0);
            var pt = panel.gameObject.AddComponent<PopUpTetik>(); pt.mod = PopUpModu.Kadran; pt.olayEsya = "camasirMakinesi"; pt.olayYer = "kilitlendi";
            pt.onKosulEsya = "makineKapagi"; pt.onKosulYer = "kapali"; pt.hedefAci = 225f;
            // kapak: önde yuvarlak cam (keçe halka), açıkken menteşeden yana döner
            var kapak = Bos("Kapak", k, new Vector3(-0.19f, 0.38f, -0.3f), 0);
            var kapali = Bos("Kapali", kapak, Vector3.zero, 0); var acik = Bos("Acik", kapak, Vector3.zero, 0);
            CamKapak(kapali, new Vector3(0.19f, 0, -0.01f), Quaternion.identity);
            var ak = Bos("Kol", acik, Vector3.zero, 0); ak.localEulerAngles = new Vector3(0, 100f, 0);
            CamKapak(ak, new Vector3(0.19f, 0, -0.01f), Quaternion.identity);
            // içi: beyaz çamaşırlar
            for (int i = 0; i < 4; i++) Kutu(k, "Camasir", new Vector3(0.12f, 0.08f, 0.1f), 0.5f, KM.Duz, new Color(0.97f, 0.97f, 0.95f), new Vector3(-0.06f + (i % 2) * 0.1f, 0.3f + (i / 2) * 0.06f, -0.2f));
            var kc = kapak.gameObject.AddComponent<BoxCollider>(); kc.center = new Vector3(0.19f, 0, -0.02f); kc.size = new Vector3(0.36f, 0.36f, 0.06f);
            var de = kapak.gameObject.AddComponent<DokunEsya>(); de.kimlik = "makineKapagi"; de.acik = true; de.acikGorunum = acik.gameObject; de.kapaliGorunum = kapali.gameObject;
            var bc = k.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0, 0.3f, 0.02f); bc.size = new Vector3(0.6f, 0.6f, 0.54f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "camasirMakinesi";
            Kaydet(k, "Mobilya/YnCamasirMakinesi");
        }

        static void CamKapak(Transform ust, Vector3 merkez, Quaternion q)
        {
            for (int i = 0; i < 12; i++)
            {
                float a = i * 30f * Mathf.Deg2Rad;
                var p = Kutu(ust, "Cerceve", new Vector3(0.07f, 0.035f, 0.035f), 0.5f, KM.Plastik, YpGri, merkez + new Vector3(Mathf.Sin(a) * 0.15f, Mathf.Cos(a) * 0.15f, 0));
                p.transform.localEulerAngles = new Vector3(0, 0, -i * 30f);
            }
            Kutu(ust, "Cam", new Vector3(0.24f, 0.24f, 0.01f), 0.5f, KM.Plastik, new Color(0.70f, 0.85f, 0.95f), merkez + new Vector3(0, 0, 0.005f));
        }

        // ------------------------------------------------------------------ Seviye 27: hortum, dalda top + ağaç
        static void HortumKur()
        {
            var k = YpKok("YnHortum");
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad;
                var p = Kutu(k, "Makara", new Vector3(0.09f, 0.05f, 0.09f), 0.5f, KM.Plastik, YpYesil, new Vector3(Mathf.Sin(a) * 0.16f, 0.2f + Mathf.Cos(a) * 0.16f, 0));
                p.transform.localEulerAngles = new Vector3(0, 0, -i * 45f);
            }
            Kutu(k, "Ayak", new Vector3(0.42f, 0.04f, 0.18f), 0.3f, KM.Plastik, YpKoyu, new Vector3(0, 0.02f, 0), true);
            var don = Bos("Tabanca", k, new Vector3(0, 0.32f, -0.15f), 0);
            Kutu(don, "Govde", new Vector3(0.05f, 0.05f, 0.18f), 0.5f, KM.Plastik, YpTuruncu, new Vector3(0, 0, 0.05f), true);
            Kutu(don, "Sap", new Vector3(0.04f, 0.12f, 0.04f), 0.5f, KM.Plastik, YpTuruncu, new Vector3(0, -0.06f, -0.02f));
            var uc = Bos("Uc", don, new Vector3(0, 0, 0.16f), 0);
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.22f, -0.05f); c.size = new Vector3(0.5f, 0.45f, 0.4f);
            var a2 = k.gameObject.AddComponent<AkisKonisi>(); a2.kimlik = "hortum"; a2.suModu = true; a2.uc = uc; a2.donen = don; a2.nisanY = 0.4f; a2.menzil = 4.5f;
            Kaydet(k, "Esya/YnHortum");
        }

        static void AgacTopKur()
        {
            var k = YpKok("YnAgacTop");
            Color govde = new(0.48f, 0.34f, 0.22f), yaprak = new(0.38f, 0.62f, 0.32f);
            Kutu(k, "Govde", new Vector3(0.22f, 1.9f, 0.22f), 0.3f, KM.Ahsap, govde, new Vector3(0, 0.95f, 0), true);
            B1Cubuk(k, "Dal", new Vector3(0, 1.5f, 0), new Vector3(-0.55f, 1.7f, -0.1f), 0.05f, govde);
            var rnd = new System.Random(5);
            for (int i = 0; i < 9; i++)
                Kutu(k, "Yaprak", Vector3.one * (0.45f + (float)rnd.NextDouble() * 0.25f), 0.5f, KM.Duz, Color.Lerp(yaprak, Color.white, (float)rnd.NextDouble() * 0.12f),
                    new Vector3(-0.2f + (float)rnd.NextDouble() * 0.6f - 0.3f, 2.0f + (float)rnd.NextDouble() * 0.45f, (float)rnd.NextDouble() * 0.5f - 0.2f));
            var tc = k.gameObject.AddComponent<BoxCollider>(); tc.center = new Vector3(0, 0.6f, 0); tc.size = new Vector3(0.24f, 1.2f, 0.24f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "agac";
            // top dalda (1,65 m), altında çamur birikintisi; iki hedef
            var top = Bos("Top", k, new Vector3(-0.5f, 1.68f, -0.12f), 0);
            Color[] dilim = { YpKirmizi, YpKrem, YpMavi, YpSari };
            var boyalar = new System.Collections.Generic.List<Renderer>();
            float[] cap = { 0.15f, 0.22f, 0.22f, 0.15f }; // dilimler kenarlara doğru küçülür: yuvarlak plaj topu
            for (int i = 0; i < 4; i++) { var p = Kutu(top, "Dilim", new Vector3(0.06f, cap[i], cap[i]), 0.5f, KM.Plastik, dilim[i], new Vector3(-0.0825f + i * 0.055f, 0, 0)); boyalar.Add(p.GetComponent<Renderer>()); }
            top.gameObject.AddComponent<Etkilesimli>().kimlik = "top";
            var camur = Bos("Camur", k, new Vector3(-0.5f, 0.005f, -0.12f), 0);
            for (int i = 0; i < 5; i++) Kutu(camur, "Camur", new Vector3(0.28f - i * 0.03f, 0.02f, 0.22f + i * 0.02f), 0.5f, KM.Duz, new Color(0.42f, 0.31f, 0.22f), new Vector3(-0.1f + i * 0.05f, 0.01f, (i % 2) * 0.05f));
            var h1 = Bos("DaldakiTop", k, top.localPosition, 0).gameObject.AddComponent<AkisHedefi>(); h1.hava = false; h1.sure = 1.2f; h1.yaricap = 0.35f; h1.olayEsya = "top"; h1.olayYer = "dustu"; h1.sonraki = "CamurdakiTop";
            var h2 = Bos("CamurdakiTop", k, camur.localPosition + Vector3.up * 0.15f, 0).gameObject.AddComponent<AkisHedefi>(); h2.hava = false; h2.sure = 1.0f; h2.yaricap = 0.4f; h2.olayEsya = "top"; h2.olayYer = "temizlendi"; h2.etkin = false;
            // tetik: hedef nesnelerine sonuç betiği (TopAkis kökte; hedefler çocuk olduğu için GetComponentsInChildren bulmaz → hedeflere de koy)
            var ta = k.gameObject.AddComponent<TopAkis>(); ta.top = top; ta.camurYer = camur; ta.boyalar = boyalar.ToArray(); ta.yuvarlanYer = new Vector3(0.3f, 0, -0.9f);
            foreach (var h in new MonoBehaviour[] { h1, h2 })
            {
                var t = h.gameObject.AddComponent<TopAkis>(); t.top = top; t.camurYer = camur; t.boyalar = ta.boyalar; t.yuvarlanYer = ta.yuvarlanYer;
            }
            Object.DestroyImmediate(ta);
            Kaydet(k, "Mobilya/YnAgacTop");
        }

        // ------------------------------------------------------------------ Seviye 29: sebil; 29/37: dolabilen bardak ve kupa
        static void SebilKur()
        {
            var k = YpKok("YnSebil");
            Kutu(k, "Ayak", new Vector3(0.3f, 0.06f, 0.26f), 0.3f, KM.Ahsap, new Color(0.55f, 0.38f, 0.25f), new Vector3(0, 0.03f, 0), true);
            B1Canak(k, "Cam", new[] { new Vector2(0f, 0.06f), new Vector2(0.12f, 0.06f), new Vector2(0.13f, 0.1f), new Vector2(0.13f, 0.42f), new Vector2(0.11f, 0.46f), new Vector2(0f, 0.46f) },
                new Color(0.80f, 0.92f, 0.96f), Vector3.zero, 24);
            Kutu(k, "Meyve", new Vector3(0.22f, 0.26f, 0.22f), 0.45f, KM.Duz, new Color(0.98f, 0.62f, 0.22f), new Vector3(0, 0.22f, 0));
            Kutu(k, "Kapak", new Vector3(0.2f, 0.04f, 0.2f), 0.5f, KM.Plastik, YpTuruncu, new Vector3(0, 0.48f, 0));
            var musluk = Bos("Musluk", k, new Vector3(0, 0.14f, -0.15f), 0);
            Kutu(musluk, "Gövde", new Vector3(0.05f, 0.05f, 0.07f), 0.5f, KM.Plastik, YpGri, Vector3.zero, true);
            Kutu(musluk, "Mandal", new Vector3(0.03f, 0.06f, 0.02f), 0.5f, KM.Plastik, YpKirmizi, new Vector3(0, 0.05f, -0.01f));
            var mc = musluk.gameObject.AddComponent<BoxCollider>(); mc.size = new Vector3(0.14f, 0.16f, 0.14f);
            var pt = musluk.gameObject.AddComponent<PopUpTetik>(); pt.mod = PopUpModu.Dolum; pt.olayEsya = "bardak"; pt.olayYer = "doldu"; pt.onKosulEsya = "bardak"; pt.onKosulYer = "muslukYuvasi"; pt.etkiKimlik = "bardak";
            var y = Bos("MuslukYuvasi", k, new Vector3(0, 0.07f, -0.2f), 0).gameObject.AddComponent<Yuva>();
            y.kimlik = "muslukYuvasi"; y.yaricap = 0.18f; y.kabul = new[] { "bardak" }; y.isaret = B4Halka(y.transform, new Vector3(0, 0.002f, 0), 0.4f);
            var bc = k.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0, 0.25f, 0); bc.size = new Vector3(0.28f, 0.5f, 0.28f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "sebil";
            Kaydet(k, "Mobilya/YnSebil");
        }

        static void DolanKapKur(string ad, string kimlik, Color renk, Color sivi)
        {
            var kaynak = Prefab("Esya/PlastikBardak"); if (kaynak == null) return;
            var g = (GameObject)Object.Instantiate(kaynak); g.name = ad;
            var k = g.transform;
            foreach (var c in k.GetComponentsInChildren<Canak3B>()) { c.renk = renk; c.Kur(); }
            var s = k.GetComponent<SurukleEsya>(); if (s != null) s.kimlik = kimlik;
            var sv = Kutu(k, "Sivi", new Vector3(0.07f, 0.07f, 0.07f), 0.5f, KM.Duz, sivi, new Vector3(0, 0.045f, 0));
            sv.gameObject.SetActive(false);
            g.AddComponent<BardakDolu>().sivi = sv.transform;
            Kaydet(k, "Esya/" + ad);
        }

        static void TermosKur()
        {
            var k = YpKok("YnTermos");
            // Blender modeli (esya_modelle.py: Termos): kavrama bandı, kapak-bardak, önde basmalı dökme ağzı, yanda sap (2026-12-15)
            var mavi = new Color(0.40f, 0.55f, 0.78f);
            ModelEkle(k, "Termos", Vector3.zero, 0f, 1f, MP("Govde", mavi), MD("Bant", YpKoyu), MP("Taban", YpKoyu), MP("Boyun", new Color(0.80f, 0.80f, 0.82f)), MP("Kapak", YpKoyu),
                MP("Agiz", YpKoyu), MP("Dugme", new Color(0.90f, 0.50f, 0.30f)), MP("Sap", YpKoyu));
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0.018f, 0.172f, 0); c.size = new Vector3(0.165f, 0.345f, 0.13f); // yandaki sap dahil
            var pt = k.gameObject.AddComponent<PopUpTetik>(); pt.mod = PopUpModu.Dolum; pt.olayEsya = "kupa"; pt.olayYer = "doldu"; pt.onKosulEsya = "kupa"; pt.onKosulYer = "termosYeri"; pt.etkiKimlik = "kupa";
            pt.sivi = new Color(0.97f, 0.95f, 0.90f);
            var y = Bos("TermosYeri", k, new Vector3(0.16f, 0.0f, -0.02f), 0).gameObject.AddComponent<Yuva>();
            y.kimlik = "termosYeri"; y.yaricap = 0.14f; y.kabul = new[] { "kupa" }; y.isaret = B4Halka(y.transform, new Vector3(0, 0.002f, 0), 0.35f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "termos";
            Kaydet(k, "Esya/YnTermos");
        }

        // ------------------------------------------------------------------ Seviye 36: kanepede uyuyan baba + gürültü barı
        static void UyuyanBabaKur()
        {
            var k = YpKok("YnUyuyanBaba");
            Color battaniye = new(0.42f, 0.55f, 0.72f), ten = new(0.93f, 0.76f, 0.62f), sac = new(0.30f, 0.22f, 0.16f);
            Kutu(k, "Battaniye", new Vector3(1.3f, 0.26f, 0.5f), 0.5f, KM.Duz, battaniye, new Vector3(0.08f, 0.13f, 0), true);
            Kutu(k, "Kivrim", new Vector3(0.5f, 0.18f, 0.45f), 0.5f, KM.Duz, battaniye * 0.9f, new Vector3(0.3f, 0.3f, 0.02f));
            Kutu(k, "Yastik", new Vector3(0.36f, 0.12f, 0.36f), 0.5f, KM.Duz, YpKrem, new Vector3(-0.68f, 0.08f, 0));
            Kutu(k, "Bas", new Vector3(0.22f, 0.24f, 0.22f), 0.5f, KM.Duz, ten, new Vector3(-0.62f, 0.24f, 0), true);
            Kutu(k, "Sac", new Vector3(0.24f, 0.12f, 0.23f), 0.5f, KM.Duz, sac, new Vector3(-0.67f, 0.31f, 0));
            Kutu(k, "Ayak", new Vector3(0.12f, 0.12f, 0.22f), 0.5f, KM.Duz, new Color(0.85f, 0.30f, 0.30f), new Vector3(0.78f, 0.1f, 0));
            // gürültü barı: başın üstünde, kameraya bakan keçe çubuk
            var bar = Bos("GurultuBari", k, new Vector3(-0.4f, 0.85f, 0), 0);
            bar.gameObject.AddComponent<KamerayaBak>();
            Kutu(bar, "Cerceve", new Vector3(0.62f, 0.12f, 0.03f), 0.5f, KM.Duz, YpKrem, Vector3.zero);
            Kutu(bar, "Bos", new Vector3(0.56f, 0.07f, 0.03f), 0.5f, KM.Duz, new Color(0.30f, 0.26f, 0.24f), new Vector3(0, 0, -0.008f));
            var dolgu = Kutu(bar, "Dolgu", new Vector3(0.56f, 0.07f, 0.03f), 0.5f, KM.Duz, new Color(0.45f, 0.72f, 0.42f), new Vector3(0, 0, -0.016f));
            for (int i = 0; i < 3; i++) Kutu(bar, "Z", new Vector3(0.05f, 0.05f, 0.01f), 0.2f, KM.Duz, Color.white, new Vector3(0.36f + i * 0.06f, 0.06f + i * 0.07f, 0));
            var g = k.gameObject.AddComponent<GurultuBari>(); g.kimlik = "baba"; g.dolgu = dolgu.transform; g.dolguKutu = dolgu;
            Kaydet(k, "Mobilya/YnUyuyanBaba");
        }
    
        /// Açık kapının su hedefi (Seviye 27: hortum içeri tutulursa "Dokunuldu kapi sulandi" → kaza).
        static void KapiHedefiKur()
        {
            var k = YpKok("YnKapiHedefi");
            var h = k.gameObject.AddComponent<AkisHedefi>(); h.hava = false; h.sure = 0.8f; h.yaricap = 0.55f; h.olayEsya = "kapi"; h.olayYer = "sulandi"; h.tuzak = true;
            Kaydet(k, "Esya/YnKapiHedefi");
        }

        /// Seviyeye özel geri sarma nesnesi (eşyanın eski yeri ve kedinin yolu seviyeye göre).
        static GameObject KayitPrefab(string ad, Vector3 eski, Vector3 geldi, Vector3 gitti, string sakli = "cizme")
        {
            var k = YpKok(ad);
            var g = k.gameObject.AddComponent<KayitGeriSar>(); g.esyaEskiYer = eski; g.kediGeldi = geldi; g.kediGitti = gitti; g.sakliKimlik = sakli;
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "kayit";
            return Kaydet(k, "Esya/" + ad);
        }
    }
}
