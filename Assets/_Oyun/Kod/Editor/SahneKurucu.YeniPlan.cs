using System.Linq;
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
            EntegrasyonMobilyalari(); // küp prefabları yeniden üretildiyse gerçek modele çevrilir (2026-12-19)
            BolumleriKur();
            YeniPlanListesi();
            GrupC(); // Seviye 1-10 düzenlemeleri: BolumleriKur onları siler (Faz B-D kurulumunda kaybolmuştu, 2026-12-15)
            KullanilmayanBolumleriArsivle(); // listede olmayanlar Resources dışına (2026-12-16)
            OdaSekilleriniUygula(); // oda şekilleri (Aşama 4, 2026-12-19)
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] Yeni plan: prefablar ve 40 bölüm kuruldu.");
        }

        static readonly Color YpKirmizi = new(0.88f, 0.30f, 0.26f), YpSari = new(0.98f, 0.80f, 0.30f), YpMavi = new(0.40f, 0.62f, 0.88f),
            YpYesil = new(0.45f, 0.72f, 0.40f), YpKrem = new(0.95f, 0.91f, 0.82f), YpGri = new(0.72f, 0.74f, 0.76f), YpKoyu = new(0.28f, 0.27f, 0.30f),
            YpHasir = new(0.80f, 0.64f, 0.40f), YpTuruncu = new(0.96f, 0.58f, 0.22f);

        static void YeniPlanPrefablari()
        {
            SekerSepetiKur(); SadeSekerSepetiKur(); OrtuKur(); KeceMakasKur(); RobotSupurgeKur(); YiginKur("YnUnYigini", new Color(0.97f, 0.96f, 0.93f));
            YiginKur("YnKirinti", new Color(0.70f, 0.48f, 0.28f)); SacKurutmaKur(); SacKurutmaKur(asili: true); SacKurutmaTutucuKur(); OrtuKancasiKur();
            BaloncukHalkasiKur(); HasirSepetKur(); PeceteKur(); KavanozDevrikKur();
            SariCizmeKur(); CamasirMakinesiKur(); KurutmaMakinesiKur(); HortumKur(); AgacTopKur(); SebilKur(); DolanKapKur("YnBardak", "bardak", YpKirmizi, new Color(0.98f, 0.62f, 0.22f));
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
            // Blender modeli (2026-12-15, kullanıcı: şeker modeli güncellensin): oval hasır sepet, örgü, yay kulp, ambalajlı şekerler + lolipop
            Color hs = YpHasir;
            ModelEkle(k, "SekerSepeti", Vector3.zero, 0f, 1f, ("Govde", hs, KM.Ahsap), ("Cubuk", hs * 0.9f, KM.Ahsap), ("Serit", hs * 0.8f, KM.Ahsap),
                ("Kenar", hs * 0.86f, KM.Ahsap), ("Kulp", hs * 0.92f, KM.Ahsap), ("KulpBag", hs * 0.75f, KM.Ahsap), MD("Yigin", new Color(0.95f, 0.82f, 0.80f)),
                MP("Seker1", YpKirmizi), MP("Seker2", YpSari), MP("Seker3", YpYesil), MP("Seker4", YpMavi),
                MP("Lolipop", new Color(0.90f, 0.45f, 0.62f)), MD("Cubuk2", new Color(0.97f, 0.95f, 0.90f)), MD("Serit2", new Color(0.98f, 0.96f, 0.92f)));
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
            // duvarda askıdaki örtü (Seviye 3, 2026-12-16)
            var a = YpKok("YnOrtuAsili");
            a.gameObject.AddComponent<MeshFilter>(); a.gameObject.AddComponent<MeshRenderer>();
            var ab = a.gameObject.AddComponent<BoxCollider>(); ab.isTrigger = true; ab.size = new Vector3(0.4f, 0.1f, 0.4f);
            var ao = a.gameObject.AddComponent<Ortu>(); ao.kimlik = "ortu"; ao.hedef = "sepet"; ao.asili = true;
            Kaydet(a, "Esya/YnOrtuAsili");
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
            // Blender modeli (mobil test 3): kapalı rulo (yanlardan içi görünmez), kahverengi koli bandı, sarkan dişli uç, turuncu kesici + metal diş
            ModelEkle(k, "KoliBandi", Vector3.zero, 0f, 1f, MD("Karton", new Color(0.72f, 0.58f, 0.40f)), MP("Bant", KoliBantRengi), MP("Uc", KoliBantRengi * 1.04f),
                MP("Kesici", YpTuruncu), MP("KesiciDis", new Color(0.78f, 0.78f, 0.80f)));
            KucukEsya(k, "koliBandi", new Vector3(0, 0.025f, 0), new Vector3(0.12f, 0.05f, 0.12f), 0.1f, 0.1f, FizikMalzemesi("Plastik", 0.3f, 0.5f), KoliBantRengi);
            var t = k.gameObject.AddComponent<PopUpTetik>(); t.mod = PopUpModu.Bant; t.olayEsya = "kurabiyeKutusu"; t.olayYer = "bantlandi";
            Buyut(k, 1.4f, 0.12f);
            Kaydet(k, "Esya/YnKoliBandi");
        }

        static readonly Color KoliBantRengi = new(0.50f, 0.35f, 0.21f); // kahverengi koli bandı (turuncu kesiciden ayrılsın)

        /// Seviye 15 "kavanoz çoktan kırıldı": yerde devrilmiş kavanoz (kapak ötede, kurabiyeler ve kırıntılar yerde). Sabit süs:
        /// sürüklenmez, yalnız çarpışır (yatık kavanoz kutusu + kapak kutusu, ağ sınırından).
        static void KavanozDevrikKur()
        {
            var k = YpKok("YnKavanozDevrik");
            var kirmizi = new Color(0.82f, 0.30f, 0.25f); var cikolata = new Color(0.32f, 0.20f, 0.14f);
            var m = ModelEkle(k, "Kavanoz_Devrik", Vector3.zero, 0f, 1f, ("Cam", new Color(MtfKavanozRengi.r, MtfKavanozRengi.g, MtfKavanozRengi.b, 0.35f), KM.Ozel),
                MD("Kurabiye", MtfKurabiyeRengi), MD("KurabiyeDis", MtfKurabiyeRengi), MD("CikolataDis", cikolata), MD("Kirinti", MtfKurabiyeRengi * 0.9f),
                MP("Kapak", kirmizi), MP("Dis", kirmizi * 0.88f), MP("Tepe", kirmizi), MD("Etiket", new Color(0.96f, 0.90f, 0.75f)),
                MD("EtiketResim", MtfKurabiyeRengi), MD("EtiketNokta", cikolata));
            if (m != null)
                foreach (var ad in new[] { "Cam", "Kapak" })
                {
                    var p = m.Find(ad); if (p == null || !p.TryGetComponent<MeshRenderer>(out var r)) continue;
                    var b = r.bounds; var c = k.gameObject.AddComponent<BoxCollider>();
                    c.center = k.InverseTransformPoint(b.center); c.size = k.InverseTransformVector(b.size); c.size = new Vector3(Mathf.Abs(c.size.x), Mathf.Abs(c.size.y), Mathf.Abs(c.size.z));
                }
            Kaydet(k, "Esya/YnKavanozDevrik");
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
        static void SacKurutmaKur(bool asili = false)
        {
            // taşınır saç kurutma (2026-12-15 telefon testi: duvardaki kutu modeli tanınmıyor, taşınamıyor, dokununca duvara dönüp
            // kayboluyordu; havası köpük topçuğu gibiydi): gerçekçi model (Blender), sürüklenen eşya; tutulduğu sürece çalışır, ağzı
            // taşındığı yöne döner, çizgi film rüzgârı + motor sesi (Ufleyici). Ağzı yerel +z; sapının ucuna oturur.
            var k = YpKok(asili ? "YnSacKurutmaAsili" : "YnSacKurutma");
            Color pembe = new(0.86f, 0.42f, 0.55f), koyu = new(0.27f, 0.25f, 0.28f);
            ModelEkle(k, "SacKurutma", Vector3.zero, 180f, 1f, MP("Govde", pembe), MP("Sap", pembe), MP("SapTaban", pembe * 0.88f),
                MP("Agiz", new Color(0.36f, 0.34f, 0.37f)), MP("Izgara", koyu), MP("IzgaraHalka", new Color(0.62f, 0.60f, 0.63f)),
                MP("Dugme", new Color(0.96f, 0.95f, 0.92f)), MP("Dugme2", new Color(0.95f, 0.78f, 0.35f)), MP("Kablo", koyu));
            var uc = Bos("Uc", k, new Vector3(0, 0.17f, 0.15f), 0);
            var s = KucukEsya(k, "sacKurutma", new Vector3(0, 0.1f, 0.01f), new Vector3(0.1f, 0.2f, 0.27f), 0.15f, 0.5f, FizikMalzemesi("Plastik", 0.3f, 0.5f), pembe);
            s.tutus = SurukleEsya.TutusTuru.TekEl;
            var u = k.gameObject.AddComponent<Ufleyici>(); u.uc = uc; u.menzil = 2.2f;
            Buyut(k, 1.25f, 0.5f);
            // duvardaki tutucuda asılı (Seviye 10, mobil test 3, 2026-12-22): oyuncu tutana kadar fizik uyur, tutucudan düşmez
            if (asili)
            {
                s.yerindeSabit = true;
                // kablo modelde sapın dibinden yatay çıkıyor: duvarda havada yatay çubuk gibi duruyordu
                foreach (var t in k.GetComponentsInChildren<Transform>(true)) if (t.name == "Kablo") { Object.DestroyImmediate(t.gameObject); break; }
            }
            Kaydet(k, asili ? "Esya/YnSacKurutmaAsili" : "Esya/YnSacKurutma");
        }

        /// Saç kurutma tutucusu (Seviye 10, mobil test 3, 2026-12-22; kullanıcı: "saç kurutma yerde değil duvarda dursun, lavabonun üst
        /// dolabının sağında, havlunun üst kısmında"). Duvara vidalı plaka + halka; makinenin sapı halkadan geçer. Kök: plakanın arka
        /// yüzü (duvar), önü -z. Halka merkezi SacTutucuHalkaIleri/HalkaY'de (makine kökü halkanın SacTutucuSapPayi altına konur). Süs: çarpışmaz.
        static void SacKurutmaTutucuKur()
        {
            var k = YpKok("SacKurutmaTutucu");
            Color krem = new(0.93f, 0.91f, 0.86f);
            ModelEkle(k, "SacKurutmaTutucu", Vector3.zero, 0f, 1.2f /* halka iç çapı 7,2 cm: makinenin sapı (5,8 x 6,9 cm) geçer */, MP("Plaka", krem), MP("Halka", krem * 0.94f), MP("Vida", new Color(0.62f, 0.62f, 0.64f)));
            Kaydet(k, "Esya/SacKurutmaTutucu");
        }

        /// Örtü kancası (Seviye 3, mobil test 3, 2026-12-22; kullanıcı: "raf kaldırılsın, örtü asılı dursun, askı/kanca"). Ahşap plaka +
        /// pirinç J kanca. Kök: plakanın arka yüzü (duvar), önü -z. Askı noktası (kancanın iç kıvrımı) OrtuAskiIleri/OrtuAskiYukari.
        static void OrtuKancasiKur()
        {
            var k = YpKok("OrtuKancasi");
            ModelEkle(k, "OrtuKancasi", Vector3.zero, 0f, 1f, ("Plaka", new Color(0.62f, 0.44f, 0.28f), KM.Ahsap), MP("Kanca", new Color(0.80f, 0.64f, 0.32f)),
                MP("Vida", new Color(0.55f, 0.47f, 0.30f)));
            Kaydet(k, "Esya/OrtuKancasi");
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
            // taban yere gömülmesin (2026-12-26, test 27-120: 6 cm zemine giriyordu): -0,02..0,06
            var tb = Bos("Taban", k, new Vector3(0, 0.02f, 0), 0).gameObject.AddComponent<BoxCollider>(); tb.size = new Vector3(0.62f, 0.08f, 0.62f);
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
            // Blender modeli (esya_modelle.py: Cizme): içi boş konçlar, yuvarlak burun, koyu taban, konç bandı; burun -z (2026-12-15)
            ModelEkle(k, "Cizme", Vector3.zero, 0f, 1f, MP("Konc", YpSari), MD("Ic", YpKoyu), MP("Ayak", YpSari), MD("Taban", new Color(0.35f, 0.30f, 0.25f)), MP("Bant", YpKoyu));
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.145f, -0.045f); c.size = new Vector3(0.27f, 0.29f, 0.22f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "cizme"; d.tekSefer = true; d.icindekiler = new[] { "anahtar" };
            // sahte kilit kaldırıldı (2026-12-15 yeniden tasarım): çizme dokununca açılır; nerede olduğunu açılış kaydı söyler
            Kaydet(k, "Esya/YnSariCizme");
        }

        // ------------------------------------------------------------------ Seviye 21: çamaşır makinesi
        static void CamasirMakinesiKur()
        {
            var k = YpKok("YnCamasirMakinesi");
            Color beyaz = new(0.95f, 0.95f, 0.94f), krom = new(0.78f, 0.8f, 0.83f), gri = new(0.6f, 0.62f, 0.66f);
            // Blender modeli (esya_modelle.py: CamasirMakinesi, MakineTambur, MakineKapagi, MakineKadran; 2026-12-15 yeniden modelleme,
            // kullanıcı: "çamaşır makinesinin modeli bozuk"): yuvarlatılmış gövde, deterjan çekmecesi, ekran, kadran, krom halkalı kapak, tambur
            ModelEkle(k, "CamasirMakinesi", Vector3.zero, 0f, 1f, MP("Govde", beyaz), MP("Ayak", new Color(0.25f, 0.25f, 0.27f)), MP("Servis", new Color(0.88f, 0.88f, 0.87f)),
                MP("Lastik", new Color(0.3f, 0.31f, 0.33f)), MP("Krom", krom), MP("Panel", new Color(0.82f, 0.84f, 0.86f)), MP("Cekmece", new Color(0.92f, 0.92f, 0.91f)),
                MP("CekmeceKulp", gri), MP("Dugme", gri), MP("Ekran", new Color(0.15f, 0.28f, 0.3f)), MP("EkranYazi", new Color(0.5f, 0.95f, 0.75f)),
                MP("Isik", new Color(0.4f, 0.85f, 0.4f)), MP("KadranTaban", new Color(0.7f, 0.72f, 0.75f)), MP("Cizgi", new Color(0.35f, 0.36f, 0.4f)));
            ModelEkle(k, "MakineTambur", new Vector3(0, 0.38f, 0), 0f, 1f, MP("Tambur", new Color(0.72f, 0.74f, 0.77f)), MP("Kanat", new Color(0.82f, 0.84f, 0.86f)),
                MD("Delik", new Color(0.35f, 0.36f, 0.4f)), MD("Camasir1", new Color(0.97f, 0.97f, 0.95f)), MD("Camasir2", new Color(0.97f, 0.97f, 0.95f)), MD("Corap", new Color(0.95f, 0.95f, 0.93f))); // beyazlar
            // panel (kadran): dokununca yakın-plan kadran
            var panel = Bos("Panel", k, new Vector3(0.16f, 0.75f, -0.303f), 0);
            ModelEkle(panel, "MakineKadran", Vector3.zero, 0f, 1f, MP("Kadran", gri), MP("Tutamak", new Color(0.72f, 0.74f, 0.77f)), MP("Ibre", YpKirmizi));
            var pc = panel.gameObject.AddComponent<BoxCollider>(); pc.size = new Vector3(0.5f, 0.14f, 0.08f); pc.center = new Vector3(-0.14f, 0, 0);
            var pt = panel.gameObject.AddComponent<PopUpTetik>(); pt.mod = PopUpModu.Kadran; pt.olayEsya = "camasirMakinesi"; pt.olayYer = "kilitlendi";
            pt.onKosulEsya = "makineKapagi"; pt.onKosulYer = "kapali"; pt.hedefAci = 225f;
            // kapak: sol menteşe; açıkken yerel y'de 100° döner (dışa ve sola)
            var kapak = Bos("Kapak", k, new Vector3(-0.19f, 0.38f, -0.30f), 0);
            var kapali = Bos("Kapali", kapak, Vector3.zero, 0); var acik = Bos("Acik", kapak, Vector3.zero, 0);
            var ay = ArayuzAyarlari.Ornek;
            void Kapagi(Transform ust)
            {
                var m = ModelEkle(ust, "MakineKapagi", Vector3.zero, 0f, 1f, MP("Cerceve", beyaz), MP("Krom", krom), MP("Cam", new Color(0.7f, 0.85f, 0.95f, 0.3f)), MP("Kulp", gri), MP("Mentese", gri));
                var c = m != null ? m.Find("Cam") : null;
                if (c != null && ay != null && ay.plastikSaydam != null) { var r = c.GetComponent<MeshRenderer>(); r.sharedMaterial = ay.plastikSaydam; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            }
            Kapagi(kapali);
            var ak = Bos("Kol", acik, Vector3.zero, 0); ak.localEulerAngles = new Vector3(0, 100f, 0);
            Kapagi(ak);
            var kc = kapak.gameObject.AddComponent<BoxCollider>(); kc.center = new Vector3(0.19f, 0, -0.02f); kc.size = new Vector3(0.36f, 0.36f, 0.06f);
            var de = kapak.gameObject.AddComponent<DokunEsya>(); de.kimlik = "makineKapagi"; de.acik = true; de.acikGorunum = acik.gameObject; de.kapaliGorunum = kapali.gameObject;
            var bc = k.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0, 0.3f, 0.02f); bc.size = new Vector3(0.6f, 0.6f, 0.54f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "camasirMakinesi";
            Kaydet(k, "Mobilya/YnCamasirMakinesi");
        }

        // ------------------------------------------------------------------ Seviye 77: çamaşır kurutma makinesi (D2-34, 2026-12-22)
        [MenuItem("Yaramaz/Entegrasyon/Kurutma makinesini kur")]
        public static void KurutmaMakinesiMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("[Kurucu] Kurutma makinesi: önce Play'den çık."); return; }
            KurutmaMakinesiKur(); AssetDatabase.SaveAssets(); Debug.Log("[Kurucu] Mobilya/YnKurutmaMakinesi kuruldu.");
        }

        /// "Kurutucunun fişini çek" (S77) görevindeki fişli kurutucu: yerinde duran sabit mobilya (sürüklenmez, açılmaz, dokunulmaz;
        /// fiş yan odadaki üçlü prizden keçe kablo penceresiyle çekilir). Blender modeli Araclar/Blender/kurutma_makinesi/
        /// uret_kurutma_makinesi.py (KurutmaMakinesi): çamaşır makinesiyle aynı aile (beyaz gövde, gri panel); büyük yuvarlak kapak, isli
        /// camın ardında renkli çamaşırlar, su haznesi (damla), tek program düğmesi + turuncu sıcak hava işareti, altta ızgara. Arkadan çıkan
        /// mavi fiş kablosu prizin mavi fişine (Fis2) gider: makine yan oda yerel (0,85; 0; 1,27), priz (0,2; 0; 1,4) yerleşimine göre
        /// modellenmiştir (kablo penceresinde kurutucunun kablosu da mavi, simgesi "kurutucu").
        static void KurutmaMakinesiKur()
        {
            const string fbx = "KurutmaMakinesi";
            string hedef = EsyaModelYolu + fbx + ".fbx";
            if (!System.IO.File.Exists(hedef)) { System.IO.File.Copy($"Araclar/Blender/kurutma_makinesi/{fbx}.fbx", hedef); AssetDatabase.ImportAsset(hedef); }
            var k = YpKok("YnKurutmaMakinesi");
            Color beyaz = new(0.95f, 0.95f, 0.94f), krom = new(0.78f, 0.8f, 0.83f), gri = new(0.6f, 0.62f, 0.66f), turuncu = new(0.92f, 0.5f, 0.28f);
            var m = ModelEkle(k, fbx, Vector3.zero, 0f, 1f, MP("Govde", beyaz), MP("Ayak", new Color(0.25f, 0.25f, 0.27f)), MP("Tambur", new Color(0.62f, 0.64f, 0.68f)),
                MD("Camasir1", new Color(0.92f, 0.56f, 0.38f)), MD("Camasir2", new Color(0.45f, 0.62f, 0.82f)), MD("Camasir3", new Color(0.96f, 0.86f, 0.55f)),
                MP("KapakCerceve", new Color(0.88f, 0.89f, 0.9f)), MP("Krom", krom), MP("Cam", new Color(0.55f, 0.62f, 0.70f, 0.32f)), MP("Kulp", gri), MP("Mentese", gri),
                MP("Panel", new Color(0.82f, 0.84f, 0.86f)), MP("Hazne", new Color(0.92f, 0.92f, 0.91f)), MP("HazneKulp", gri), MD("Damla", new Color(0.36f, 0.62f, 0.86f)),
                MP("Dugme", gri), MP("Tutamak", new Color(0.72f, 0.74f, 0.77f)), MP("Ibre", turuncu), MD("Cizgi", new Color(0.35f, 0.36f, 0.4f)), MP("Dugme2", gri),
                MD("Isik", new Color(0.98f, 0.66f, 0.32f)), MD("Isi", turuncu), MP("Izgara", new Color(0.62f, 0.64f, 0.67f)), MP("KabloCikis", new Color(0.3f, 0.31f, 0.33f)),
                MP("Kablo", new Color(0.24f, 0.56f, 0.84f)));
            var cam = m != null ? m.Find("Cam") : null; var ay = ArayuzAyarlari.Ornek;
            if (cam != null && ay != null && ay.plastikSaydam != null) cam.GetComponent<MeshRenderer>().sharedMaterial = ay.plastikSaydam;
            // katı gövde (kablo hariç: prizin dokunma alanını örtmesin); kapak 4,6 cm öne taşar
            var bc = k.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0f, 0.42f, -0.023f); bc.size = new Vector3(0.6f, 0.84f, 0.626f);
            D23Kaydet(k, "Mobilya/YnKurutmaMakinesi");
        }

        // ------------------------------------------------------------------ Seviye 27: hortum, dalda top + ağaç
        static void HortumKur()
        {
            var k = YpKok("YnHortum");
            // Blender modeli (esya_modelle.py: HortumMakara/HortumTabanca): ayaklı makara, çarklar, sarılı hortum, kurma kolu; sulama tabancası (2026-12-15)
            ModelEkle(k, "HortumMakara", Vector3.zero, 0f, 1f, MP("Ayak", YpKoyu), MP("Cerceve", YpKoyu), MP("Cark", YpTuruncu), MP("Mil", YpGri), MP("Hortum", YpYesil), MP("Kol", YpTuruncu));
            var don = Bos("Tabanca", k, new Vector3(0, 0.32f, -0.15f), 0);
            ModelEkle(don, "HortumTabanca", Vector3.zero, 0f, 1f, MP("Govde", YpTuruncu), MP("Bas", YpKoyu), MP("Sap", YpTuruncu), MP("Tetik", YpKoyu), MP("Hortum", YpYesil));
            var uc = Bos("Uc", don, new Vector3(0, 0, 0.16f), 0);
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.22f, -0.05f); c.size = new Vector3(0.5f, 0.45f, 0.4f);
            var a2 = k.gameObject.AddComponent<AkisKonisi>(); a2.kimlik = "hortum"; a2.suModu = true; a2.uc = uc; a2.donen = null; a2.nisanY = 0.4f; a2.menzil = 4.5f;
            a2.disGorsel = true;
            // fizikli hortum + su jeti (2026-12-16, kullanıcı: gerçek fizikle uzanan, gerçek su fışkırtan hortum)
            var h = k.gameObject.AddComponent<Hortum>(); h.tabanca = don;
            h.cikisYerel = new Vector3(0f, 0.08f, -0.04f); h.girisYerel = new Vector3(0f, -0.2f, -0.07f); // tamburun altı; tabancanın sap ucundaki kısa hortum
            h.hortumMalzeme = Lit("Yp_Hortum", YpYesil * 0.92f, 0.45f, 0f);
            h.suMalzeme = Lit("Yp_SuJeti", new Color(0.55f, 0.80f, 0.98f), 0.92f, 0f);
            Kaydet(k, "Esya/YnHortum");
        }

        static void AgacTopKur()
        {
            var k = YpKok("YnAgacTop");
            Color govde = new(0.48f, 0.34f, 0.22f), yaprak = new(0.38f, 0.62f, 0.32f);
            // Blender modeli (esya_modelle.py: Agac): kökleri yayılan eğri gövde, topun takıldığı dal ve çatal, yaprak kümeleri (2026-12-15)
            ModelEkle(k, "Agac", Vector3.zero, 0f, 1f, MD("Govde", govde), MD("YaprakA", yaprak), MD("YaprakB", Color.Lerp(yaprak, Color.white, 0.1f)));
            var tc = k.gameObject.AddComponent<BoxCollider>(); tc.center = new Vector3(0, 0.6f, 0); tc.size = new Vector3(0.24f, 1.2f, 0.24f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "agac";
            // top dalda (1,65 m), altında çamur birikintisi; iki hedef
            var top = Bos("Top", k, new Vector3(-0.5f, 1.68f, -0.12f), 0);
            // Blender modeli (esya_modelle.py: PlajTopu): sekiz dilimli plaj topu; çamura düşünce dilimler çamur rengine döner (TopAkis, ModelRengi) (2026-12-15)
            var topM = ModelEkle(top, "PlajTopu", Vector3.zero, 0f, 1f, MP("Dilim0", YpKirmizi), MP("Dilim1", YpKrem), MP("Dilim2", YpMavi), MP("Dilim3", YpSari), MP("Gobek", Color.white), MP("Agiz", YpKrem));
            var boyalar = new System.Collections.Generic.List<Renderer>(topM.GetComponentsInChildren<Renderer>());
            top.gameObject.AddComponent<Etkilesimli>().kimlik = "top";
            var camur = Bos("Camur", k, new Vector3(-0.5f, 0.005f, -0.12f), 0);
            // çamur birikintisi (2026-12-26, test 27-120: yassı kareler gibiydi): bahçe çamurunun organik, kabarık leke ağları küçültülür
            // (disk değil), ortası sulu ve parlak, kenarında küçük topaklar
            foreach (var (ad, yer) in new[] { ("CamurLeke", new Vector3(0, 0.004f, 0)), ("CamurSu", new Vector3(0.03f, 0.008f, 0.02f)) })
            {
                var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer)).transform; g.SetParent(camur, false);
                g.localPosition = yer; g.localEulerAngles = new Vector3(90f, 0f, 0f); g.localScale = new Vector3(0.33f, 0.33f, 0.6f);
                g.GetComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>($"{BhcAgKlasor}/Bhc_{ad}.asset");
                var mr = g.GetComponent<MeshRenderer>(); mr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>($"{Kok}/Malzemeler/Bhc_{(ad == "CamurLeke" ? "Camur" : "CamurSu")}.mat");
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            var rTopak = new System.Random(7);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f + (float)rTopak.NextDouble() * 0.5f, kk = 0.9f + (float)rTopak.NextDouble() * 0.2f;
                var p = new Vector3(Mathf.Cos(a) * 0.22f * kk, 0.012f, Mathf.Sin(a) * 0.16f * kk);
                BhcDon(Kutu(camur, "Topak" + i, new Vector3(0.05f + (float)rTopak.NextDouble() * 0.03f, 0.025f, 0.04f), 0.5f, KM.Duz, BhcCamurRengi * 0.92f, p, true), new Vector3(0, a * Mathf.Rad2Deg, 0));
            }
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
            // Blender modeli (esya_modelle.py: Sebil/SebilMusluk; yenilendi 2026-12-27, TestFlight 32): ahşap kaide, fıçı cam hazne (altı portakal
            // suyu, yüzeyde dilimler), metal çemberler, kapak ve topuz; önde musluğun altında damlama tablası ve ızgarası
            ModelEkle(k, "Sebil", Vector3.zero, 0f, 1f, MD("Ayak", new Color(0.55f, 0.38f, 0.25f)), MP("Meyve", new Color(0.98f, 0.62f, 0.22f)), MP("Cam", new Color(0.80f, 0.92f, 0.96f)),
                MP("Yuzey", new Color(0.98f, 0.66f, 0.26f)), MD("Dilim", new Color(0.98f, 0.75f, 0.30f)), MP("Kapak", YpTuruncu), MP("Topuz", YpTuruncu),
                MP("Bant", YpGri), MP("Tabla", YpGri), MP("Izgara", new Color(0.52f, 0.54f, 0.58f)));
            var musluk = Bos("Musluk", k, new Vector3(0, 0.25f, -0.15f), 0); // ağzı 1,9 kat büyütülmüş bardağın ağzıyla aynı boyda
            ModelEkle(musluk, "SebilMusluk", Vector3.zero, 0f, 1f, MP("Govde", YpGri), MP("Agiz", YpGri), MP("Mandal", YpKirmizi));
            var mc = musluk.gameObject.AddComponent<BoxCollider>(); mc.size = new Vector3(0.14f, 0.16f, 0.14f); mc.isTrigger = true; // dokunma alanı; bardağı itip devirmesin
            // dolum tetiği kökte (2026-12-27, TestFlight 1.0.0 (34)): sebilin neresine basılırsa (musluk, cam hazne, kaide) dolum açılır.
            // Musluktayken gövde kutusu musluğun önünü örtüyor, tabladaki bardak da musluğu kapatıyordu: parmak musluğa ulaşamıyordu.
            var pt = k.gameObject.AddComponent<PopUpTetik>(); pt.mod = PopUpModu.Dolum; pt.olayEsya = "bardak"; pt.olayYer = "doldu"; pt.onKosulEsya = "bardak"; pt.onKosulYer = "muslukYuvasi"; pt.etkiKimlik = "bardak";
            // bardak tablanın ızgarasına oturur (2026-12-27: eskiden musluğun önünde havada, masa kenarının dışında kalıp düşüyordu)
            // bardak yükselticisi (2026-12-31): bardak 13 cm'ye küçüldü; ızgaralı tabure bardağın ağzını musluğa yaklaştırır
            const float yuk = 0.046f;
            Kutu(k, "Yukseltici", new Vector3(0.13f, yuk, 0.13f), 0.25f, KM.Plastik, YpGri, new Vector3(0, 0.034f + yuk / 2f, -0.24f));
            for (int i = -2; i <= 2; i++) Kutu(k, "YukselticiIzgara", new Vector3(0.12f, 0.004f, 0.012f), 0.3f, KM.Plastik, new Color(0.52f, 0.54f, 0.58f), new Vector3(0, 0.034f + yuk + 0.002f, -0.24f + i * 0.024f));
            var yc = Bos("YukselticiCarpisma", k, new Vector3(0, 0.034f + yuk / 2f, -0.24f), 0).gameObject.AddComponent<BoxCollider>(); yc.size = new Vector3(0.13f, yuk, 0.13f);
            var y = Bos("MuslukYuvasi", k, new Vector3(0, 0.034f + yuk, -0.24f), 0).gameObject.AddComponent<Yuva>();
            y.kimlik = "muslukYuvasi"; y.yaricap = 0.18f; y.kabul = new[] { "bardak" }; y.isaret = B4Halka(y.transform, new Vector3(0, 0.002f, 0), 0.4f);
            var bc = k.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0, 0.3f, 0); bc.size = new Vector3(0.3f, 0.6f, 0.28f);
            var tc = Bos("Tabla", k, new Vector3(0, 0.017f, -0.24f), 0).gameObject.AddComponent<BoxCollider>(); tc.size = new Vector3(0.24f, 0.034f, 0.2f); // bardağın bastığı katı tabla
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "sebil";
            k.gameObject.AddComponent<SebilIcecek>().icecek = "meyveSuyu"; // içecek bölüm durumundan ("icecek=su", 2026-12-31)
            Kaydet(k, "Mobilya/YnSebil");
        }

        static void DolanKapKur(string ad, string kimlik, Color renk, Color sivi)
        {
            var kaynak = Prefab("Esya/PlastikBardak"); if (kaynak == null) return;
            var g = (GameObject)Object.Instantiate(kaynak); g.name = ad;
            var k = g.transform;
            foreach (var c in k.GetComponentsInChildren<Canak3B>()) { c.renk = renk; c.Kur(); }
            var s = k.GetComponent<SurukleEsya>(); if (s != null) s.kimlik = kimlik;
            // 2026-12-31 (kullanıcı: "bardak çok büyük"): dolan bardak ~13 cm (eski 1,9 kat = 19 cm, 60 cm sebilin yanında iriydi);
            // tutma yarıçapı küçülmez (telefonda seçilsin)
            float f = 1.4f / k.localScale.x; k.localScale = Vector3.one * 1.4f; if (s != null) { s.boy *= f; s.izBoyu *= f; }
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
            // Blender modeli (esya_modelle.py: UyuyanBaba): yastık, saçlı baş, kapalı gözler, bıyık, dizleri kabaran battaniye, çoraplı ayaklar (2026-12-15)
            ModelEkle(k, "UyuyanBaba", Vector3.zero, 0f, 1f, MD("Yastik", YpKrem), MD("Bas", ten), MD("Sac", sac), MD("Burun", ten * 0.95f), MD("Goz", sac), MD("Kulak", ten * 0.96f), MD("Biyik", sac),
                MD("Battaniye", battaniye), MD("Kivrim", battaniye * 0.9f), MD("Ayak", new Color(0.85f, 0.30f, 0.30f)));
            UyuyanBabaGercek(k); // TestFlight (2026-12-27): keçe baş + battaniye yerine gerçek baba karakteri (Karakterler/Baba) yan yatmış
            // gürültü barı: başın üstünde, kameraya bakan keçe çubuk
            var bar = Bos("GurultuBari", k, new Vector3(-0.4f, 0.85f, 0), 0);
            bar.gameObject.AddComponent<KamerayaBak>();
            Kutu(bar, "Cerceve", new Vector3(0.62f, 0.12f, 0.03f), 0.5f, KM.Duz, YpKrem, Vector3.zero);
            Kutu(bar, "Bos", new Vector3(0.56f, 0.07f, 0.03f), 0.5f, KM.Duz, new Color(0.30f, 0.26f, 0.24f), new Vector3(0, 0, -0.008f));
            var dolgu = Kutu(bar, "Dolgu", new Vector3(0.56f, 0.07f, 0.03f), 0.5f, KM.Duz, new Color(0.45f, 0.72f, 0.42f), new Vector3(0, 0, -0.016f));
            for (int i = 0; i < 3; i++) ModelEkle(bar, "ZHarfi", new Vector3(0.36f + i * 0.06f, 0.06f + i * 0.07f, 0), 0f, 0.8f + i * 0.2f, MD("Z", Color.white)); // keçe "Z" harfleri (Blender: ZHarfi)
            var g = k.gameObject.AddComponent<GurultuBari>(); g.kimlik = "baba"; g.dolgu = dolgu.transform; g.dolguKutu = dolgu;
            Kaydet(k, "Mobilya/YnUyuyanBaba");
        }
    
        /// Uyuyan babayı gerçek karakterle kurar (kullanıcı, 2026-12-27: "daha önce seçtiğim baba modeli olsun"): Blender keçe başı,
        /// battaniye ve çoraplı ayaklar kalkar, yastık kalır; "Casual Man" (Karakterler/Baba, Humanoid) Humanoid kas değerleriyle sabit
        /// yan yatış pozunda kanepeye uzanır: yüzü sırtlığa dönük (+z), başı yastıkta (-x), dizleri hafif kıvrık, kolları önde. Poz
        /// kurulumda kemiklere yazılır ve Animator kaldırılır (oyunda animasyon/Update maliyeti yok). Yerel y=0 oturma yüzeyidir.
        static void UyuyanBabaGercek(Transform k)
        {
            var on = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Oyun/Resources/Karakterler/Baba.prefab");
            var model = k.Find("Model");
            if (on == null || model == null) return;
            if (PrefabUtility.IsPartOfPrefabInstance(model.gameObject)) PrefabUtility.UnpackPrefabInstance(PrefabUtility.GetOutermostPrefabInstanceRoot(model.gameObject), PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            foreach (var ad in new[] { "Bas", "Sac", "Burun", "Goz", "Kulak", "Biyik", "Ayak", "Battaniye", "Kivrim" })
                foreach (var t in model.GetComponentsInChildren<Transform>(true))
                    if (t != null && t.name == ad) { Object.DestroyImmediate(t.gameObject); break; }
            var yastik = model.GetComponentsInChildren<Renderer>(true).FirstOrDefault(r => r.name == "Yastik");
            float yastikUst = yastik != null ? yastik.bounds.max.y - k.position.y : 0.14f;
            float yastikX = yastik != null ? yastik.bounds.center.x - k.position.x : -0.68f;

            var b = ((GameObject)PrefabUtility.InstantiatePrefab(on)).transform;
            PrefabUtility.UnpackPrefabInstance(b.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            b.name = "Baba"; b.SetParent(k, false);
            var an = b.GetComponent<Animator>();
            var hp = new HumanPoseHandler(an.avatar, b);
            var poz = new HumanPose(); hp.GetHumanPose(ref poz);
            void M(string ad, float d) { int i = System.Array.IndexOf(HumanTrait.MuscleName, ad); if (i >= 0) poz.muscles[i] = d; }
            for (int i = 0; i < poz.muscles.Length; i++) poz.muscles[i] = 0f;
            // yan yatış: üstteki (sol) bacak biraz daha kıvrık öne, alttaki daha uzun; kollar önde kıvrık, sırt hafif kambur
            M("Left Upper Leg Front-Back", 0.4f); M("Left Lower Leg Stretch", -0.45f); M("Right Upper Leg Front-Back", 0.22f); M("Right Lower Leg Stretch", -0.25f);
            M("Left Upper Leg In-Out", -0.1f); M("Right Upper Leg In-Out", -0.1f);
            foreach (var y in new[] { "Left", "Right" }) { M(y + " Arm Down-Up", -0.95f); M(y + " Arm Front-Back", 0.55f); M(y + " Forearm Stretch", -0.5f); M(y + " Shoulder Down-Up", -0.2f); }
            M("Spine Front-Back", 0.15f); M("Chest Front-Back", 0.1f); M("Neck Nod Down-Up", 0.1f); M("Head Nod Down-Up", 0.05f);
            hp.SetHumanPose(ref poz);
            // yatır: başı -x'e (yerel yukarı), yüzü +z'ye (sırtlık)
            b.localRotation = Quaternion.LookRotation(Vector3.forward, Vector3.left);
            // modelin önü ölçülür (dizlerin gittiği yan): yüz sırtlığa (+z) dönük değilse baş ekseni çevresinde ters çevrilir
            var diz = an.GetBoneTransform(HumanBodyBones.LeftLowerLeg).position - an.GetBoneTransform(HumanBodyBones.Hips).position;
            if (diz.z < 0f) b.localRotation = Quaternion.AngleAxis(180f, Vector3.right) * b.localRotation;
            Transform K(HumanBodyBones h) => an.GetBoneTransform(h);
            var bones = new[] { HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm, HumanBodyBones.LeftLowerArm,
                HumanBodyBones.RightLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftLowerLeg,
                HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot, HumanBodyBones.LeftToes, HumanBodyBones.RightToes, HumanBodyBones.Head };
            // boy: baş tepesinden ayak ucuna kanepenin iç boyuna (≈1,6 m) sığsın
            float BasUc() => K(HumanBodyBones.Head).position.x - 0.13f * b.lossyScale.x;
            float AyakUc() { float m = float.MinValue; foreach (var h in bones) { var t = K(h); if (t != null) m = Mathf.Max(m, t.position.x); } return m + 0.05f * b.lossyScale.x; }
            float boy = AyakUc() - BasUc();
            if (boy > 1.58f) b.localScale *= 1.58f / boy;
            // baş yastığın üstünde, gövde oturma yüzeyinde (en alttaki kemik 7 cm yukarıda)
            var bp = K(HumanBodyBones.Head).position - k.position;
            b.localPosition += new Vector3(yastikX + 0.04f - bp.x, 0f, -bp.z * 0.0f);
            float alt = float.MaxValue; foreach (var h in bones) { var t = K(h); if (t != null && h != HumanBodyBones.Head) alt = Mathf.Min(alt, t.position.y - k.position.y); }
            b.localPosition += Vector3.up * (0.07f - alt);
            // başı yastığa kaldır: kalçadan eğ
            float basY = K(HumanBodyBones.Head).position.y - k.position.y, gerek = yastikUst + 0.1f - basY;
            if (gerek > 0.01f)
            {
                var kal = K(HumanBodyBones.Hips).position; float L = (K(HumanBodyBones.Head).position - kal).magnitude;
                float aci = Mathf.Min(Mathf.Asin(Mathf.Clamp01(gerek / L)) * Mathf.Rad2Deg, 25f);
                b.RotateAround(kal, Vector3.forward, -aci); // -x ucu yukarı
                alt = float.MaxValue; foreach (var h in bones) { var t = K(h); if (t != null && h != HumanBodyBones.Head) alt = Mathf.Min(alt, t.position.y - k.position.y); }
                if (alt < 0.07f) b.localPosition += Vector3.up * (0.07f - alt);
            }
            // derinlik: gövde kanepe ortasında (yerel z ≈ 0)
            var gz = K(HumanBodyBones.Chest) != null ? K(HumanBodyBones.Chest).position.z - k.position.z : 0f;
            b.localPosition -= Vector3.forward * gz;
            Object.DestroyImmediate(an);
            foreach (var smr in b.GetComponentsInChildren<SkinnedMeshRenderer>()) { smr.updateWhenOffscreen = false; smr.localBounds = new Bounds(smr.localBounds.center, smr.localBounds.size * 1.4f); }
        }

        /// Açık kapının su hedefi (Seviye 27: hortum içeri tutulursa "Dokunuldu kapi sulandi" → kaza).
        static void KapiHedefiKur()
        {
            var k = YpKok("YnKapiHedefi");
            var h = k.gameObject.AddComponent<AkisHedefi>(); h.hava = false; h.sure = 0.8f; h.yaricap = 0.55f; h.olayEsya = "kapi"; h.olayYer = "sulandi"; h.tuzak = true;
            Kaydet(k, "Esya/YnKapiHedefi");
        }

        /// Seviye 15 yüz silme tetiği (peçete çocuğa verilince keçe pencere).
        static GameObject YuzSilmePrefab()
        {
            var k = YpKok("YnYuzSilme");
            k.gameObject.AddComponent<YuzSilme>();
            return Kaydet(k, "Esya/YnYuzSilme");
        }

        /// Seviyeye özel geri sarma nesnesi (eşyanın eski yeri ve kedinin yolu seviyeye göre).
        static GameObject KayitPrefab(string ad, Vector3 eski, Vector3 geldi, Vector3 gitti, string sakli = "cizme", params string[] sahte)
        {
            var k = YpKok(ad);
            var g = k.gameObject.AddComponent<KayitGeriSar>(); g.esyaEskiYer = eski; g.kediGeldi = geldi; g.kediGitti = gitti; g.sakliKimlik = sakli; g.sahteYerler = sahte;
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "kayit";
            return Kaydet(k, "Esya/" + ad);
        }
    }
}
