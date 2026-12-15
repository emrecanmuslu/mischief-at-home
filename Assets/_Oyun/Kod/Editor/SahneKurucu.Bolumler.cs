using Unity.AI.Navigation;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bölüm 2 (priz) ve Bölüm 3 (kedi) için ortak prefablar ve bölüm verileri.
    /// Ölçüler gerçek dünyadan (GDD "Ölçek"): priz 0,3 m yükseklikte, kapak 5,5 cm, yumak 10 cm, kedi 45 cm, çocuk odası 4x4 m.
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Vector4 CocukOdasiSiniri = new(-2f, 2f, -2f, 2f);
        static readonly Color PrizBeyaz = new(0.96f, 0.95f, 0.92f), KapakRengi = new(1f, 0.93f, 0.80f);
        static readonly Color Kiremit = new(0.85f, 0.38f, 0.29f), YumakRengi = new(0.88f, 0.30f, 0.34f), KediTuruncu = new(0.95f, 0.58f, 0.25f);

        static void YeniPrefablariKur()
        {
            PrizKur(); PrizKapagiKur(); KapakKutusuKur(); CatalKur(); AyiKur();
            MinderleriKur(); KumandaKur(); MasaLambasiEsyaKur(); KediKulesiKur();
            CocukOdasiKur(); YatakKur(); OvalHaliKur(); YumakKur(); FareKur(); OyuncakKutusuKur(); KediKur();
            KesifPrefablariKur();
            KomodinKur();
            foreach (var ad in new[] { "MasaLambasi", "Sandalye", "KucukTablo", "Yastik" })
            {
                var k = new GameObject(ad).transform;
                var m = MobilyaModeli(k, ad, Vector3.zero, 0);
                if (m == null) { Object.DestroyImmediate(k.gameObject); continue; }
                if (ad == "KucukTablo") Resim(k, "Tablo_Cocuk", new Vector3(0, 0, -0.077f), new Vector2(0.132f, 0.182f), true);
                if (ad == "KucukDolap")
                {
                    // komodinin üstü: serbest yuva (kedi sıçrar, çocuk uzanır)
                    float ust = UstYuzey(m, Vector3.zero, 0.1f);
                    var y = Ekle<Yuva>(k, "Ust", new Vector3(0, ust, 0)); y.kimlik = "komodin"; y.serbest = true; y.alan = new Vector2(0.2f, 0.2f);
                }
                Kaydet(k, "Mobilya/" + ad);
            }
        }

        /// Komodin (2026-12-15, kullanıcı: bütün dolapların çekmeceleri açılır): eski tek parça model yerine kodla; 45 x 45 x 42 cm,
        /// kiremit gövde, krem iki çekmece (boş, dokununca kayar), dört kısa ayak. Önü -z. Üstü serbest yuva "komodin".
        public static void KomodinKur()
        {
            const float w = 0.45f, h = 0.42f, d = 0.42f, ayak = 0.05f, ara = (h - 0.06f - ayak) / 2f;
            var govdeR = new Color(0.78f, 0.44f, 0.34f); var onR = new Color(0.99f, 0.82f, 0.58f);
            var k = new GameObject("KucukDolap").transform;
            var g = new GameObject("Govde").transform; g.SetParent(k, false); g.localPosition = new Vector3(0, ayak, 0);
            Govde(g, w, h - ayak, d, govdeR, 0.06f + ara);
            Kutu(g, "UstTabla", new Vector3(w + 0.05f, 0.035f, d + 0.04f), 0.25f, Kutu3B.Malzeme.Duz, govdeR * 1.08f, new Vector3(0, h - ayak + 0.012f, -0.005f), true);
            for (int i = 0; i < 4; i++)
                Kutu(k, "Ayak", new Vector3(0.05f, ayak, 0.05f), 0.3f, Kutu3B.Malzeme.Duz, govdeR * 0.8f, new Vector3((i % 2 == 0 ? -1 : 1) * (w / 2 - 0.05f), ayak / 2, (i < 2 ? -1 : 1) * (d / 2 - 0.05f)), true);
            Carpisma(k);
            for (int i = 0; i < 2; i++)
            {
                var a = Cekmece(g, "komodinCekmece" + (2 - i), w - 0.04f, d, 0.06f + i * ara + 0.008f, ara - 0.012f, onR);
                // yuvarlak düğme kulp (eski modeldeki gibi)
                foreach (var kb in a.parca.GetComponentsInChildren<Kutu3B>()) if (kb.name == "Kulp") { kb.boyut = new Vector3(0.035f, 0.035f, 0.03f); kb.kose = 0.5f; kb.RenkAyarla(govdeR); kb.Kur(); }
            }
            var y = Ekle<Yuva>(k, "Ust", new Vector3(0, h + 0.03f, 0)); y.kimlik = "komodin"; y.serbest = true; y.alan = new Vector2(0.2f, 0.2f);
            Kaydet(k, "Mobilya/KucukDolap");
        }

        /// Ölçek kuralı (kullanıcı 2026-12-13): eşya gerçek dünyadaki gibi, ama gerçekte büyük boyu varsa o seçilir
        /// (mobilde rahat tutulsun). Kök ölçeklenir; sürükleme ölçüleri (yarıçap, boy, gölge) de aynı oranda büyür.
        static void Buyut(Transform k, float f, float kutle)
        {
            k.localScale = Vector3.one * f;
            if (k.TryGetComponent<SurukleEsya>(out var s)) { s.yaricap *= f; s.boy *= f; s.izBoyu *= f; }
            if (k.TryGetComponent<Rigidbody>(out var rb)) rb.mass = kutle;
        }

        // ---------------- priz ----------------
        /// Duvar prizi (Türkiye: yerden ~0,3 m). Ön yüzü yerel -z (oda tarafı). Kendisi duvar yuvasıdır: kapak takılır.
        static void PrizKur()
        {
            var p = new GameObject("Priz").transform;
            Kutu(p, "Plaka", new Vector3(0.082f, 0.082f, 0.014f), 0.3f, Kutu3B.Malzeme.Plastik, PrizBeyaz, Vector3.zero, false);
            Kutu(p, "Yuz", new Vector3(0.058f, 0.058f, 0.006f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.90f, 0.89f, 0.86f), new Vector3(0, 0, -0.009f), false);
            Kutu(p, "Delik1", new Vector3(0.011f, 0.011f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.15f, 0.13f, 0.12f), new Vector3(-0.0095f, 0, -0.0125f), false);
            Kutu(p, "Delik2", new Vector3(0.011f, 0.011f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.15f, 0.13f, 0.12f), new Vector3(0.0095f, 0, -0.0125f), false);
            var y = p.gameObject.AddComponent<Yuva>(); y.kimlik = "priz"; y.duvar = true; y.kalici = true; y.yaricap = 0.2f;
            y.kabul = new[] { "kapak1", "kapak2" }; y.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            // ipucu işareti: prizin önünde sarı halka
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(p, false); isaret.localPosition = new Vector3(0, 0, -0.02f);
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = new Color(1f, 0.84f, 0.42f);
            isaret.localScale = Vector3.one * 0.3f; y.isaret = isaret;
            // oturma noktası: kapak plakanın önüne takılır
            Kaydet(p, "Esya/Priz");
        }

        /// Priz koruma kapağı: tüm prizi örten büyük kapak (8,5 cm; gerçekte 5,5 cm'lik küçüğü de var). Takılınca prizi kapatır.
        static void PrizKapagiKur()
        {
            var k = new GameObject("PrizKapagi").transform;
            Kutu(k, "Kapak", new Vector3(0.055f, 0.055f, 0.012f), 0.45f, Kutu3B.Malzeme.Plastik, KapakRengi, new Vector3(0, 0, -0.016f), true);
            Kutu(k, "Tutamak", new Vector3(0.026f, 0.012f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, KapakRengi, new Vector3(0, 0, -0.026f), true);
            Kutu(k, "Pim1", new Vector3(0.006f, 0.006f, 0.014f), 0.5f, Kutu3B.Malzeme.Plastik, KapakRengi, new Vector3(-0.0095f, 0, -0.005f), false);
            Kutu(k, "Pim2", new Vector3(0.006f, 0.006f, 0.014f), 0.5f, Kutu3B.Malzeme.Plastik, KapakRengi, new Vector3(0.0095f, 0, -0.005f), false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0, -0.018f); col.size = new Vector3(0.055f, 0.055f, 0.02f);
            col.sharedMaterial = FizikMalzemesi("Plastik", 0.35f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0, -0.018f); tut.radius = 0.05f;
            Govde(k, 0.02f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "kapak"; s.yaricap = 0.04f; s.boy = 0.06f; s.izBoyu = 0.14f; s.kaldirma = 0.05f;
            s.parcaRengi = KapakRengi; s.hoplama = 1.6f;
            Buyut(k, 1.55f, 0.04f);
            Kaydet(k, "Esya/PrizKapagi");
        }

        /// Dolabın üstündeki küçük kutu (priz kapakları içinde). Dokununca kapağı açılır, kapaklar alınabilir olur.
        static void KapakKutusuKur()
        {
            var k = new GameObject("KapakKutusu").transform;
            var renk = new Color(0.37f, 0.58f, 0.53f);
            Kutu(k, "Taban", new Vector3(0.24f, 0.012f, 0.16f), 0.2f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0.006f, 0), true);
            Kutu(k, "DuvarOn", new Vector3(0.24f, 0.07f, 0.012f), 0.2f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0.035f, -0.074f), true);
            Kutu(k, "DuvarArka", new Vector3(0.24f, 0.07f, 0.012f), 0.2f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0.035f, 0.074f), true);
            Kutu(k, "DuvarSol", new Vector3(0.012f, 0.07f, 0.16f), 0.2f, Kutu3B.Malzeme.Plastik, renk, new Vector3(-0.114f, 0.035f, 0), true);
            Kutu(k, "DuvarSag", new Vector3(0.012f, 0.07f, 0.16f), 0.2f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0.114f, 0.035f, 0), true);
            Carpisma(k);
            // kapalı kapak (dokunulan; çarpıştırıcısı içindekileri tıklanmaktan korur) ve açık kapak (menteşeden kalkık)
            var kapali = Kutu(k, "KapakKapali", new Vector3(0.25f, 0.014f, 0.17f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.75f, 0.35f), new Vector3(0, 0.077f, 0), true);
            var acikM = new GameObject("KapakAcik").transform; acikM.SetParent(k, false); acikM.localPosition = new Vector3(0, 0.077f, 0.085f); acikM.localEulerAngles = new Vector3(-105, 0, 0);
            Kutu(acikM, "Kapak", new Vector3(0.25f, 0.014f, 0.17f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.75f, 0.35f), new Vector3(0, 0, -0.085f), true);
            var kc = kapali.gameObject.AddComponent<BoxCollider>(); kc.size = new Vector3(0.25f, 0.03f, 0.17f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "kapakKutusu"; d.tekSefer = true; d.icindekiler = new[] { "kapak1", "kapak2" };
            d.kapaliGorunum = kapali.gameObject; d.acikGorunum = acikM.gameObject;
            // dokunma için kutunun tamamını kaplayan tetikleyici (kapalıyken)
            var dt = kapali.gameObject.AddComponent<SphereCollider>(); dt.isTrigger = true; dt.radius = 0.12f; dt.center = new Vector3(0, 0.01f, 0);
            Kaydet(k, "Esya/KapakKutusu");
        }

        /// Çatal (19 cm). Çocuğun elinde görsel; başarıda yere düşer.
        static void CatalKur()
        {
            var c = new GameObject("Catal").transform;
            var metal = new Color(0.78f, 0.80f, 0.84f);
            var ic = new GameObject("Ic").transform; ic.SetParent(c, false); ic.localEulerAngles = new Vector3(0, 0, 90); ic.localPosition = new Vector3(0, -0.01f, 0.02f);
            Kutu(ic, "Sap", new Vector3(0.016f, 0.11f, 0.006f), 0.5f, Kutu3B.Malzeme.Plastik, metal, new Vector3(0, 0, 0), false);
            Kutu(ic, "Boyun", new Vector3(0.022f, 0.03f, 0.005f), 0.4f, Kutu3B.Malzeme.Plastik, metal, new Vector3(0, 0.07f, 0), false);
            for (int i = 0; i < 4; i++)
                Kutu(ic, "Dis" + i, new Vector3(0.004f, 0.05f, 0.004f), 0.5f, Kutu3B.Malzeme.Plastik, metal, new Vector3(-0.009f + i * 0.006f, 0.105f, 0), false);
            var col = c.gameObject.AddComponent<BoxCollider>(); col.size = new Vector3(0.13f, 0.03f, 0.02f); col.center = new Vector3(-0.07f, -0.01f, 0.02f);
            // tutamak: sapın, yumruğun kavradığı noktası (sap ortasının biraz arkası); Cocuk.Tut bu noktayı avuca oturtur
            var tut = new GameObject("Tutamak").transform; tut.SetParent(c, false); tut.localPosition = new Vector3(0.015f, -0.01f, 0.02f);
            Kaydet(c, "Esya/Catal");
        }

        /// Oyuncak ayı: büyük boy (45 cm; 28 cm'lik modelden ölçeklenir), yumuşak, hafif. Gizli çözüm: çocuğa ayıyı ver.
        static void AyiKur()
        {
            var a = new GameObject("Ayi").transform;
            Color kahve = new(0.64f, 0.42f, 0.26f), acik = new(0.86f, 0.70f, 0.52f);
            Kutu(a, "Govde", new Vector3(0.15f, 0.15f, 0.11f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(0, 0.075f, 0), true);
            Kutu(a, "Karin", new Vector3(0.09f, 0.09f, 0.02f), 0.5f, Kutu3B.Malzeme.Duz, acik, new Vector3(0, 0.07f, -0.05f), false);
            Kutu(a, "Bas", new Vector3(0.13f, 0.12f, 0.11f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(0, 0.2f, 0), true);
            Kutu(a, "Agiz", new Vector3(0.05f, 0.04f, 0.03f), 0.5f, Kutu3B.Malzeme.Duz, acik, new Vector3(0, 0.185f, -0.055f), false);
            Kutu(a, "Burun", new Vector3(0.016f, 0.012f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.2f, 0.12f, 0.08f), new Vector3(0, 0.198f, -0.07f), false);
            Kutu(a, "Goz1", new Vector3(0.013f, 0.013f, 0.008f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.1f, 0.07f, 0.05f), new Vector3(-0.028f, 0.222f, -0.054f), false);
            Kutu(a, "Goz2", new Vector3(0.013f, 0.013f, 0.008f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.1f, 0.07f, 0.05f), new Vector3(0.028f, 0.222f, -0.054f), false);
            Kutu(a, "Kulak1", new Vector3(0.045f, 0.045f, 0.025f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(-0.05f, 0.262f, 0), false);
            Kutu(a, "Kulak2", new Vector3(0.045f, 0.045f, 0.025f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(0.05f, 0.262f, 0), false);
            Kutu(a, "Kol1", new Vector3(0.04f, 0.09f, 0.045f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(-0.085f, 0.09f, -0.01f), false);
            Kutu(a, "Kol2", new Vector3(0.04f, 0.09f, 0.045f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(0.085f, 0.09f, -0.01f), false);
            Kutu(a, "Ayak1", new Vector3(0.05f, 0.04f, 0.07f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(-0.045f, 0.02f, -0.03f), false);
            Kutu(a, "Ayak2", new Vector3(0.05f, 0.04f, 0.07f), 0.5f, Kutu3B.Malzeme.Duz, kahve, new Vector3(0.045f, 0.02f, -0.03f), false);
            var col = a.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.14f, 0); col.size = new Vector3(0.16f, 0.28f, 0.12f);
            col.sharedMaterial = FizikMalzemesi("Kumas", 0.05f, 0.9f);
            var tut = a.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.14f, 0); tut.radius = 0.19f;
            Govde(a, 0.25f);
            var s = a.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "ayi"; s.yaricap = 0.09f; s.boy = 0.28f; s.izBoyu = 0.3f; s.kaldirma = 0.06f; s.parcaRengi = kahve;
            Buyut(a, 1.6f, 0.45f);
            Kaydet(a, "Oyuncak/Ayi");
        }

        // ---------------- çözümü değiştirmeyen fizik eşyaları (2026-12-13) ----------------
        /// Modelli sürüklenebilir eşya: KayKit modeli + kök kutu çarpıştırıcı (dinamik gövdede ağ çarpıştırıcı olmaz) + tutma küresi.
        static Transform ModelliEsya(string model, string ad, float modelY, Vector3 kutuMerkez, Vector3 kutuBoyut, PhysicsMaterial fizik, float kutle, float tutma)
        {
            var k = new GameObject(ad).transform;
            var m = MobilyaModeli(k, model, new Vector3(0, modelY, 0), 0, statik: false);
            if (m == null) { Object.DestroyImmediate(k.gameObject); return null; }
            foreach (var mc in m.GetComponentsInChildren<MeshCollider>()) Object.DestroyImmediate(mc);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = kutuMerkez; col.size = kutuBoyut; col.sharedMaterial = fizik;
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = kutuMerkez; tut.radius = tutma;
            Govde(k, kutle);
            return k;
        }

        /// Televizyon kumandası (17 cm): plastik, takırdar; kırılmaz.
        static void KumandaKur()
        {
            var k = new GameObject("Kumanda").transform;
            Color govde = new(0.22f, 0.22f, 0.25f), dugme = new(0.55f, 0.56f, 0.60f);
            Kutu(k, "Govde", new Vector3(0.05f, 0.022f, 0.17f), 0.4f, Kutu3B.Malzeme.Plastik, govde, new Vector3(0, 0.011f, 0), true);
            Kutu(k, "Guc", new Vector3(0.012f, 0.006f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.88f, 0.27f, 0.20f), new Vector3(0, 0.024f, -0.065f), false);
            for (int i = 0; i < 6; i++)
                Kutu(k, "Dugme" + i, new Vector3(0.01f, 0.005f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, dugme, new Vector3(-0.012f + (i % 2) * 0.024f, 0.023f, -0.035f + (i / 2) * 0.022f), false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.011f, 0); col.size = new Vector3(0.05f, 0.022f, 0.17f);
            col.sharedMaterial = FizikMalzemesi("Plastik", 0.35f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.02f, 0); tut.radius = 0.12f;
            Govde(k, 0.12f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "kumanda"; s.yaricap = 0.06f; s.boy = 0.03f; s.izBoyu = 0.2f; s.kaldirma = 0.05f; s.parcaRengi = govde;
            // pil kapağı (arka uçta, açık): pil buraya bırakılınca içine girer; pilsiz kumanda çalışmaz (birleştirme, 2026-12-13)
            Kutu(k, "PilKapagi", new Vector3(0.036f, 0.004f, 0.05f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.12f, 0.12f, 0.14f), new Vector3(0, 0.0225f, 0.05f), false);
            var py = Ekle<Yuva>(k, "PilYeri", new Vector3(0, 0.025f, 0.05f)); py.kimlik = "kumandaPil"; py.yaricap = 0.14f; py.kalici = true; py.kabul = new[] { "pil" }; py.verBalonu = true;
            k.gameObject.AddComponent<Kumanda>().pilYuva = py;
            Buyut(k, 1.25f, 0.15f); // 21 cm (büyük tuşlu kumanda)
            Kaydet(k, "Esya/Kumanda");
        }

        /// Masa lambası (39 cm, seramik ayak): taşınabilir, sert düşerse kırılır (hasar: Temiz ev yıldızı gider).
        static void MasaLambasiEsyaKur()
        {
            var k = ModelliEsya("MasaLambasi", "MasaLambasiEsya", 0f, new Vector3(0, 0.19f, 0), new Vector3(0.22f, 0.38f, 0.22f), FizikMalzemesi("Seramik", 0.08f, 0.6f), 0.9f, 0.26f);
            if (k == null) return;
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "lamba"; s.kirilgan = true; s.yaricap = 0.17f; s.boy = 0.39f; s.izBoyu = 0.36f; s.kaldirma = 0.06f;
            s.parcaRengi = new Color(0.96f, 0.86f, 0.62f);
            Kaydet(k, "Esya/MasaLambasi");
        }

        /// Kedi tırmalama kulesi (1,5 m): halı kaplı taban, sisal direkler, 0,72 m'de alt kat, 1,45 m'de minderli büyük tepe (62 x 50 cm).
        /// Tepe serbest yuva "kule": kedi alt kattan sıçrayarak çıkar, çocuk (uzanınca ~1,25 m) yetişemez. Kök "kuleAlti" (çocuk dibine gelir).
        static void KediKulesiKur()
        {
            var k = new GameObject("KediKulesi").transform;
            Color hali = new(0.56f, 0.45f, 0.38f), sisal = new(0.80f, 0.68f, 0.48f), minder = new(0.66f, 0.30f, 0.24f);
            Kutu(k, "Taban", new Vector3(0.55f, 0.05f, 0.5f), 0.15f, Kutu3B.Malzeme.Duz, hali, new Vector3(0, 0.025f, 0), true);
            Kutu(k, "Direk1", new Vector3(0.11f, 0.67f, 0.11f), 0.45f, Kutu3B.Malzeme.Duz, sisal, new Vector3(-0.12f, 0.385f, 0.05f), true);
            Kutu(k, "AltKat", new Vector3(0.36f, 0.04f, 0.36f), 0.2f, Kutu3B.Malzeme.Duz, hali, new Vector3(-0.12f, 0.72f, 0.02f), true);
            Kutu(k, "Direk2", new Vector3(0.11f, 1.4f, 0.11f), 0.45f, Kutu3B.Malzeme.Duz, sisal, new Vector3(0.14f, 0.75f, 0.12f), true);
            // tepe: büyük boy kedi yatağı (62 x 50 cm), kedi (57 cm) boşluğa taşmadan uzanır
            Kutu(k, "Tepe", new Vector3(0.62f, 0.05f, 0.5f), 0.2f, Kutu3B.Malzeme.Duz, hali, new Vector3(0.08f, 1.425f, 0f), true);
            Kutu(k, "Minder", new Vector3(0.56f, 0.05f, 0.44f), 0.5f, Kutu3B.Malzeme.Duz, minder, new Vector3(0.08f, 1.475f, 0f), true);
            // alt kattan sarkan ipli ponpon (oyuncak, süs)
            Kutu(k, "Ip", new Vector3(0.008f, 0.16f, 0.008f), 0.5f, Kutu3B.Malzeme.Duz, sisal, new Vector3(-0.24f, 0.62f, -0.1f), false);
            Kutu(k, "Ponpon", new Vector3(0.05f, 0.05f, 0.05f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.85f, 0.62f, 0.25f), new Vector3(-0.24f, 0.53f, -0.1f), false);
            Carpisma(k, "Ip", "Ponpon");
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "kuleAlti";
            var ara = Bos("AltKatUstu", k, new Vector3(-0.14f, 0.74f, -0.02f), 0); ara.gameObject.AddComponent<KediBasamagi>();
            var y = Ekle<Yuva>(k, "TepeYeri", new Vector3(0.08f, 1.5f, 0f)); y.kimlik = "kule"; y.serbest = true; y.alan = new Vector2(0.31f, 0.25f); // bütün tepe tahtası
            Kaydet(k, "Mobilya/KediKulesi");
        }

        // ---------------- çocuk odası ----------------
        /// Çocuk odası: 4x4 m, tavan 2,7 m (gerçek bir çocuk odası). Kamera tavan köşesinde (-1,8; 2,45; -1,8).
        static void CocukOdasiKur()
        {
            Color zemin = new(0.80f, 0.60f, 0.42f), duvarA = new(0.80f, 0.88f, 0.84f), duvarB = new(0.74f, 0.84f, 0.80f), koyu = new(0.52f, 0.36f, 0.26f);
            var oda = new GameObject("CocukOdasi").transform;
            Kutu(oda, "Zemin", new Vector3(4, 0.3f, 4), 0.02f, Kutu3B.Malzeme.Duz, zemin, new Vector3(0, -0.15f, 0), true);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, 2.7f, 4.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(2.15f, 1.35f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(4f, 2.7f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(0f, 1.35f, 2.15f), true);
            Kutu(oda, "DuvarSol", new Vector3(0.3f, 2.7f, 4.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(-2.15f, 1.35f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(4f, 2.7f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(0f, 1.35f, -2.15f), false);
            Kutu(oda, "Tavan", new Vector3(4.6f, 0.2f, 4.6f), 0.02f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.95f, 0.90f), new Vector3(0f, 2.8f, 0f), false);
            // kapı görünen sağ duvarda, ön köşeye yakın (kural: duvar öğeleri yalnız görünen duvarlarda, 2026-12-13)
            Kutu(oda, "Kapi", new Vector3(0.06f, 2.0f, 0.85f), 0.05f, Kutu3B.Malzeme.Duz, new Color(0.95f, 0.93f, 0.88f), new Vector3(1.97f, 1.0f, -1.48f), false);
            Kutu(oda, "KapiKolu", new Vector3(0.07f, 0.05f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.85f, 0.70f, 0.35f), new Vector3(1.92f, 1.0f, -1.16f), false);
            Kutu(oda, "Supurgelik", new Vector3(4f, 0.09f, 0.04f), 0.05f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0f, 0.045f, 1.98f), true);
            Kutu(oda, "Supurgelik2", new Vector3(0.04f, 0.09f, 4f), 0.05f, Kutu3B.Malzeme.Duz, koyu, new Vector3(1.98f, 0.045f, 0f), true);
            Kutu(oda, "Pencere", new Vector3(1.1f, 1.1f, 0.08f), 0.08f, Kutu3B.Malzeme.Duz, new Color(0.62f, 0.85f, 0.96f), new Vector3(-0.7f, 1.55f, 1.98f), false);
            Kutu(oda, "PencereCerceve", new Vector3(1.24f, 1.24f, 0.05f), 0.06f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(-0.7f, 1.55f, 2.01f), false);
            // duvarda yıldız çıkartmaları (çocuk odası)
            for (int i = 0; i < 5; i++)
                Kutu(oda, "Yildiz" + i, new Vector3(0.09f, 0.09f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.82f, 0.35f), new Vector3(1.99f, 1.4f + (i % 2) * 0.35f, -0.25f + i * 0.3f), false).transform.localEulerAngles = new Vector3(0, 90, 45);
            Carpisma(oda, "Pencere", "Yildiz");
            PencereSusu(oda, "Pencere_Cocuk", new Vector3(-0.7f, 1.55f, 1.94f), new Vector2(1.1f, 1.1f), new Color(0.47f, 0.62f, 0.68f));
            var yer = Ekle<Yuva>(oda, "Yer", Vector3.zero); yer.kimlik = "yer"; yer.serbest = true; yer.alan = new Vector2(2f, 2f);
            Kaydet(oda, "Oda/CocukOdasi");
        }

        /// Tek kişilik yatak (KayKit, 1,12 x 2,1 m). Üstü serbest yuva "yatak".
        static void YatakKur()
        {
            var k = new GameObject("Yatak").transform;
            var m = MobilyaModeli(k, "Yatak", Vector3.zero, 0);
            if (m == null) { Object.DestroyImmediate(k.gameObject); return; }
            MinderleriSil(m, "Yatak"); // yatağın yastığı ayrı eşya (Esya/YatakYastigi)
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "yatakKenari";
            float ust = UstYuzey(m, new Vector3(0, 0, -0.2f), 0.1f);
            var y = Ekle<Yuva>(k, "Yatak", new Vector3(0, ust, -0.1f)); y.kimlik = "yatak"; y.serbest = true; y.alan = new Vector2(0.45f, 0.75f);
            Kaydet(k, "Mobilya/Yatak");
        }

        /// Oval halı (1,8 x 1,2 m). Üstü serbest yuva "hali" (yerden önce gelir).
        static void OvalHaliKur()
        {
            var k = new GameObject("OvalHali").transform;
            if (MobilyaModeli(k, "OvalHali", Vector3.zero, 0) == null) { Object.DestroyImmediate(k.gameObject); return; }
            var y = Ekle<Yuva>(k, "Hali", new Vector3(0, 0.02f, 0)); y.kimlik = "hali"; y.serbest = true; y.alan = new Vector2(0.85f, 0.55f);
            Kaydet(k, "Mobilya/OvalHali");
        }

        /// Yün yumağı (10 cm): yuvarlanır.
        static void YumakKur()
        {
            var k = new GameObject("Yumak").transform;
            Kutu(k, "Top", new Vector3(0.1f, 0.1f, 0.1f), 0.5f, Kutu3B.Malzeme.Duz, YumakRengi, Vector3.zero, true);
            // yün sarımları (ayrıntılı, 2026-12-15): topun üstünde farklı yönlerde ince halkalar; yere sarkan gevşek ip
            Vector3[] sy = { new(0, 0, 0), new(90, 0, 0), new(40, 60, 0), new(-40, 60, 0), new(70, -50, 20), new(20, 120, 70), new(-65, 15, 40) };
            for (int i = 0; i < sy.Length; i++)
                Halka(k, "Sarim" + i, 0.051f, 0.0042f, 360f, YumakRengi * (i % 2 == 0 ? 0.78f : 1.12f), Vector3.zero, sy[i]);
            Halka(k, "Ip", 0.04f, 0.0025f, 120f, YumakRengi * 0.95f, new Vector3(0.035f, -0.05f, -0.06f), new Vector3(90, 30, 0));
            Halka(k, "IpUc", 0.025f, 0.0025f, 140f, YumakRengi * 0.95f, new Vector3(0.07f, -0.05f, -0.1f), new Vector3(90, 200, 0));
            var col = k.gameObject.AddComponent<SphereCollider>(); col.radius = 0.05f; col.sharedMaterial = FizikMalzemesi("Yun", 0.15f, 0.7f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.radius = 0.12f;
            var rb = Govde(k, 0.06f); rb.angularDamping = 0.15f;
            var su = k.gameObject.AddComponent<SurukleEsya>(); su.kimlik = "yumak"; su.yaricap = 0.05f; su.boy = 0.1f; su.izBoyu = 0.18f; su.kaldirma = 0.06f;
            su.parcaRengi = YumakRengi; su.odaSiniri = CocukOdasiSiniri; su.hoplama = 2f;
            Buyut(k, 1.5f, 0.12f); // 15 cm (kalın yün yumağı)
            Kaydet(k, "Oyuncak/Yumak");
        }

        /// Oyuncak fare (12 cm, ipli). Gizli çözüm: oyuncak kutusunda.
        static void FareKur()
        {
            var k = new GameObject("Fare").transform;
            Color gri = new(0.62f, 0.62f, 0.66f), pembe = new(0.95f, 0.62f, 0.66f);
            Kutu(k, "Govde", new Vector3(0.055f, 0.045f, 0.085f), 0.5f, Kutu3B.Malzeme.Duz, gri, new Vector3(0, 0.022f, 0), true);
            Kutu(k, "Kulak1", new Vector3(0.026f, 0.026f, 0.006f), 0.5f, Kutu3B.Malzeme.Duz, pembe, new Vector3(-0.017f, 0.048f, -0.02f), false);
            Kutu(k, "Kulak2", new Vector3(0.026f, 0.026f, 0.006f), 0.5f, Kutu3B.Malzeme.Duz, pembe, new Vector3(0.017f, 0.048f, -0.02f), false);
            Kutu(k, "Burun", new Vector3(0.01f, 0.01f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, pembe, new Vector3(0, 0.022f, -0.045f), false);
            Kutu(k, "Kuyruk", new Vector3(0.005f, 0.005f, 0.08f), 0.5f, Kutu3B.Malzeme.Duz, pembe, new Vector3(0, 0.01f, 0.08f), false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.022f, 0); col.size = new Vector3(0.055f, 0.045f, 0.085f);
            col.sharedMaterial = FizikMalzemesi("Kumas", 0.05f, 0.9f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.03f, 0); tut.radius = 0.07f;
            Govde(k, 0.03f);
            var su = k.gameObject.AddComponent<SurukleEsya>(); su.kimlik = "fare"; su.yaricap = 0.04f; su.boy = 0.05f; su.izBoyu = 0.14f; su.kaldirma = 0.05f;
            su.parcaRengi = gri; su.odaSiniri = CocukOdasiSiniri;
            Buyut(k, 1.5f, 0.06f); // 18 cm (peluş kedi faresi)
            Kaydet(k, "Oyuncak/Fare");
        }

        /// Oyuncak sandığı (0,5 x 0,32 m, 0,32 m). Dokununca kapağı açılır; içindeki oyuncak fare alınabilir olur.
        static void OyuncakKutusuKur()
        {
            var k = new GameObject("OyuncakKutusu").transform;
            Color renk = new(0.38f, 0.56f, 0.80f), kapak = new(0.95f, 0.72f, 0.30f);
            Kutu(k, "Taban", new Vector3(0.5f, 0.03f, 0.32f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, 0.015f, 0), true);
            Kutu(k, "DuvarOn", new Vector3(0.5f, 0.3f, 0.03f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, 0.15f, -0.145f), true);
            Kutu(k, "DuvarArka", new Vector3(0.5f, 0.3f, 0.03f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, 0.15f, 0.145f), true);
            Kutu(k, "DuvarSol", new Vector3(0.03f, 0.3f, 0.32f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(-0.235f, 0.15f, 0), true);
            Kutu(k, "DuvarSag", new Vector3(0.03f, 0.3f, 0.32f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0.235f, 0.15f, 0), true);
            Kutu(k, "Yildiz", new Vector3(0.09f, 0.09f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.85f, 0.4f), new Vector3(0, 0.16f, -0.163f), false).transform.localEulerAngles = new Vector3(0, 0, 45);
            Carpisma(k, "Yildiz");
            var kapali = Kutu(k, "KapakKapali", new Vector3(0.52f, 0.03f, 0.34f), 0.2f, Kutu3B.Malzeme.Duz, kapak, new Vector3(0, 0.315f, 0), true);
            var acikM = new GameObject("KapakAcik").transform; acikM.SetParent(k, false); acikM.localPosition = new Vector3(0, 0.315f, 0.17f); acikM.localEulerAngles = new Vector3(-100, 0, 0);
            Kutu(acikM, "Kapak", new Vector3(0.52f, 0.03f, 0.34f), 0.2f, Kutu3B.Malzeme.Duz, kapak, new Vector3(0, 0, -0.17f), true);
            var kc = kapali.gameObject.AddComponent<BoxCollider>(); kc.size = new Vector3(0.52f, 0.04f, 0.34f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "oyuncakKutusu"; d.tekSefer = true; d.icindekiler = new[] { "fare" };
            d.kapaliGorunum = kapali.gameObject; d.acikGorunum = acikM.gameObject;
            // oyuncak sandığı kilitli (2026-12-13): anahtar yatağın yastığının altında; ön yüzde pirinç kilit
            KilitTak(k.gameObject, k, new Vector3(0, 0.24f, -0.162f), "sandikKilit");
            Kaydet(k, "Oyuncak/OyuncakKutusu");
        }

        /// Kedi (45 cm boy; "cat animation", blam, CC-BY; gerçek klipler: boşta, yürü, koş, zıpla, pati). Kinematik gövde: eşyalar içinden geçmez. Yüzü +z.
        static void KediKur()
        {
            var k = new GameObject("Kedi").transform;
            var govde = Bos("Govde", k, Vector3.zero, 0);
            var anim = KediModeli(govde);
            if (anim == null) { Object.DestroyImmediate(k.gameObject); return; }
            var h = k.gameObject.AddComponent<Hayvan>(); h.kimlik = "kedi"; h.animator = anim; h.govde = govde;
            var rb = k.gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.Interpolate;
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.2f, 0); col.size = new Vector3(0.2f, 0.4f, 0.5f);
            k.gameObject.AddComponent<NavMeshModifier>().ignoreFromBuild = true;
            k.gameObject.layer = 2;
            Kaydet(k, "Karakter/Kedi");
        }

        // ---------------- Bölüm 2: priz ----------------
        /// Bölüm 2 (Salon): çocuk elinde çatalla prize gidiyor. Priz kapakları çekmeceli dolabın kilitli üst çekmecesinde;
        /// anahtar kanepe yastığının altında (keşif katmanı, 2026-12-13): yastığı kaldır, anahtarı kilide sürükle, çekmece açılır, kapağı prize tak.
        /// Zincir: ilk priz kapanınca çocuk öbür prize yönelir. Yanlış: önce öbür prizi kapatmak (çocuk açık olana gider → sigorta atar).
        /// Gizli: oyuncak ayıyı yere indirmek ya da orta çekmecedeki plastik kaşığı çocuğa vermek (takas).
        /// Ters köşe (yarı doğru): sigorta kutusunu aç, ana şalteri indir → prizler tehlikesiz ama ev kararır (Temiz ev yıldızı gider).
        static void Bolum02(BolumVerisi b)
        {
            var priz = Sprite_("Simgeler/priz");
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("oyun.gorev.priz", "Elinde çatal, gözü prizde!");
            b.gorevSimge = priz;
            b.bitisYazisi = new Metin("bitis.priz", "Prizler güvende!");
            b.oda = Prefab("Oda/Salon");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri;
            // yeniden tasarım (2026-12-14, Seviye 8 final · Salon B (L, ters) · T5): arka duvardan öne uzanan tek bölme salonu iki cebe
            // ayırır; prizA sağ duvarda, prizB bölmenin sol yüzünde (sol cepte). Ayı ve kaşık çıktı; gizli: kanepenin yanındaki
            // oyuncak sepetinde mutfak tenceresi → çocuk çatalla "yemek yapar"
            b.tema = T5;
            var kanepe = new Vector3(1.45f, 0, 1.95f); var koltuk = new Vector3(-1.95f, 0, -0.55f);
            b.yerlesimler = new[]
            {
                Bolme(new Vector3(0.3f, 0, 2.5f), new Vector3(0.3f, 0, 1.2f)),
                new Yerlesim { prefab = Prefab("Mobilya/Raf"), konum = new Vector3(2.35f, 1.4f, 0.5f) },
                new Yerlesim { prefab = Prefab("Esya/Vazo"), konum = new Vector3(2.35f, 1.46f, 0.33f) },
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(0.3f, 0, -0.5f) },
                // sağ cep: kanepe arka duvarda (minderleri; anahtar sol minderin altında), yanında oyuncak sepeti (tencere)
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = kanepe },
                new Yerlesim { prefab = Prefab("Esya/Anahtar"), konum = kanepe + new Vector3(-0.64f, 0.37f, -0.04f), aci = 30 },
                Minder("KanepeMinderiSol", "yastik1", kanepe, 0f, 0.03f),
                Minder("KanepeMinderiSag", "yastik2", kanepe),
                new Yerlesim { prefab = Prefab("Mobilya/B5_OyuncakSepeti"), konum = new Vector3(2.15f, 0, 1.0f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/MtfTencere"), konum = new Vector3(2.15f, 0.025f, 1.0f), aci = 90 },
                // sol cep: çekmeceli dolap arka duvarda (üst çekmece kilitli: priz kapakları), üstünde duvarda sigorta kutusu
                new Yerlesim { prefab = Prefab("Mobilya/CekmeceliDolap"), konum = new Vector3(-1.0f, 0, 2.27f) },
                new Yerlesim { prefab = Prefab("Esya/PrizKapagi"), kimlik = "kapak1", konum = new Vector3(-1.1f, 0.6f, 2.27f) },
                new Yerlesim { prefab = Prefab("Esya/PrizKapagi"), kimlik = "kapak2", konum = new Vector3(-0.9f, 0.6f, 2.27f) },
                // sigorta kutusu kadrajın kenarında, sol köşede (2026-12-15: ters köşe çözüm göze batmasın)
                new Yerlesim { prefab = Prefab("Esya/SigortaKutusu"), konum = new Vector3(-2.2f, 1.75f, 2.44f) },
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-2.12f, 0, 2.12f) },
                // ön sol: koltuk sol duvarda
                new Yerlesim { prefab = Prefab("Mobilya/Koltuk"), konum = koltuk, aci = -90 },
                Minder("KoltukMinderi", "yastik3", koltuk, -90f),
                // prizler: sağ duvarda rafın altı; bölmenin sol yüzünde (çocuk bölmenin ucundan dolanır)
                new Yerlesim { prefab = Prefab("Esya/Priz"), kimlik = "prizA", konum = new Vector3(2.49f, 0.3f, 0.3f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/Priz"), kimlik = "prizB", konum = new Vector3(0.233f, 0.3f, 1.75f), aci = 90 },
            };
            b.cocukYeri = new Vector3(-0.7f, 0, 0.7f); b.cocukAci = 110f;
            b.cocukElinde = Prefab("Esya/Catal");
            b.ilkDurum = "prizA";
            // gizli (yeniden tasarım 2026-12-14): oyuncak sepetindeki tencereyi ver → çatal prize değil tencereye: "yemek yapar"
            var tencere = new Gecis { olay = OlayTuru.Konuldu, esya = "tencere", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true }
                .BitisIle("bitis.priz.tencere", "Çatal tencereye girdi: küçük aşçı yemek pişiriyor, prizler güvende!");
            // ters köşe (yarı doğru): sigorta kutusunda ana şalteri indir → prizlerde elektrik yok; ama ev kararır, Temiz ev yıldızı gider
            var salter = new Gecis { olay = OlayTuru.Dokunuldu, esya = "salter", yer = "kapali", sonuc = Sonuc.Basari, karartir = true, bedelSimge = Sprite_("Simgeler/ampul") };
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "prizA", niyetSimge = priz, niyetRenk = Kiremit, hedef = "prizA", yaklasma = 0.42f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sigortaA", // prize yaklaşınca 20 sn ağır çekim; yetişirse sigorta
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Konuldu, yer = "prizA", sonuc = Sonuc.SonrakiDurum, sonraki = "prizB" },
                        // yanlış sıra (2026-12-15, öğretim): öbür priz kapanınca çocuk "benimki de kapanacak!" diye kendi prizine koşar;
                        // ağır çekim yeniden başlar, oyuncu bu prizi de kapatırsa kurtulur (eskiden hemen kazaydı)
                        new Gecis { olay = OlayTuru.Konuldu, yer = "prizB", sonuc = Sonuc.SonrakiDurum, sonraki = "prizAKos" },
                        tencere, salter,
                    },
                    istek = new[] { "catalOyunu" },
                    ipucuEsya = "anahtar", ipucuYer = "kilit",
                    ipucuAdimlari = new[] { new IpucuAdim("anahtar", "kilit", new Metin("ipucu.prizAnahtar", "Kanepe yastığının altındaki anahtarı dolabın kilitli üst çekmecesine götür.")), new IpucuAdim("kapak1|kapak2", "prizA", new Metin("ipucu.prizKapak", "Çekmecedeki priz kapağını çocuğun gittiği prize tak.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("plan.prizB", "Şimdi öbür prize gidiyor!"), kimlik = "prizB", niyetSimge = priz, niyetRenk = Kiremit, hedef = "prizB", yaklasma = 0.42f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sigortaB",
                    gecisler = new[] { new Gecis { olay = OlayTuru.Konuldu, yer = "prizB", sonuc = Sonuc.Basari }, tencere, salter }, istek = new[] { "catalOyunu" },
                    ipucuEsya = "kapak2", ipucuYer = "prizB",
                    ipucuAdimlari = new[] { new IpucuAdim("kapak1|kapak2", "prizB", new Metin("ipucu.prizB", "Öbür kapağı da diğer prize tak.")) },
                },
                new Durum
                {
                    // yanlış sıra: öbür priz kapandı, çocuk kendi prizine koşuyor (ağır çekim yeniden); bu prizi de kapat → başarı
                    planYazisi = new Metin("plan.prizAKos", "Öbür priz kapandı: kendi prizine koşuyor!"), kimlik = "prizAKos", niyetSimge = priz, niyetRenk = Kiremit,
                    hedef = "prizA", yaklasma = 0.42f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sigortaHizli",
                    gecisler = new[] { new Gecis { olay = OlayTuru.Konuldu, yer = "prizA", sonuc = Sonuc.Basari }, tencere, salter }, istek = new[] { "catalOyunu" },
                    ipucuEsya = "kapak1", ipucuYer = "prizA",
                    ipucuAdimlari = new[] { new IpucuAdim("kapak1|kapak2", "prizA", new Metin("ipucu.prizAKos", "Öbür kapağı da çocuğun koştuğu prize tak.")) },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "sigortaA", yazi = new Metin("kaza.sigorta", "Pıt! Sigorta attı, bütün ev karanlıkta kaldı."), nereye = "prizA", yaklasma = 0.38f, efekt = KazaEfekti.Sigorta },
                new Kaza { kimlik = "sigortaB", yazi = new Metin("kaza.sigorta", "Pıt! Sigorta attı, bütün ev karanlıkta kaldı."), nereye = "prizB", yaklasma = 0.38f, efekt = KazaEfekti.Sigorta },
                new Kaza { kimlik = "sigortaHizli", yazi = new Metin("kaza.sigortaHizli", "Öbür prizin kapandığını gören çocuk kendi prizine koştu: pıt! Sigorta attı, ev karardı."), nereye = "prizA", yaklasma = 0.38f, efekt = KazaEfekti.Sigorta },
                // raftaki vazo bu bölümde süs: kırılırsa kaza değil, hasar (Temiz ev yıldızı gider)
            };
        }

        // ---------------- Bölüm 3: kedi ----------------
        /// Bölüm 3 (Çocuk odası): çocuk halıda uyuklayan kediye sinsice yaklaşıyor (kuyruğunu çekecek).
        /// Kedi bölümü (2026-12-13 yeniden kurgu; sırada 2.): çocuk halıdaki kediye sokuluyor; yaklaşınca donar (süre yok).
        /// Kedi oyuncak peşindedir: konan yumağa/fareye koşar, yüksekteyse sıçrar. Çocuk kediyi izler.
        /// Doğru: yumağı kedi kulesinin tepesine koy → kedi alt kattan sıçrayıp tepeye çıkar, çocuk yetişemez, el sallar.
        /// Yanlış: yer (kedi yumağa, çocuk kediye: yumak oldular), halı, yatak (trambolin), komodin (kedi sıçrar, lamba devrilir).
        /// Gizli: oyuncak sandığını aç, ipli fareyi doğrudan çocuğa ver → çocuk ipi sallar, kedi peşinde: birlikte oynarlar.
        static void Bolum03(BolumVerisi b)
        {
            var kedi = Sprite_("Simgeler/kedi");
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("oyun.gorev.kedi", "Kedi keyif yapıyor, çocuk sinsi sinsi yaklaşıyor!");
            b.gorevSimge = kedi;
            b.bitisYazisi = new Metin("bitis.kedi", "Kedinin kuyruğu kurtuldu!");
            b.oda = Prefab("Oda/CocukOdasi");
            b.tema = T2; // yeniden tasarım 2026-12-14: Seviye 2 · Çocuk odası A · adaçayı
            b.kameraYeri = new Vector3(-1.8f, 2.45f, -1.8f); b.kameraAdi = new Metin("kam.cocukOdasi", "ÇOCUK ODASI · KAM 2"); b.odaSiniri = CocukOdasiSiniri;
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = new Vector3(1.38f, 0, 0.88f) },
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(1.7f, 0, -0.5f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(1.78f, 0.45f, -0.38f) }, // kırılabilir
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(-0.3f, 0.002f, 0.8f) },
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(0.22f, 0, 1.7f) },
                new Yerlesim { prefab = Prefab("Mobilya/Sandalye"), konum = new Vector3(-0.75f, 0, 1.72f), aci = 200 },
                new Yerlesim { prefab = Prefab("Mobilya/KucukTablo"), konum = new Vector3(1.05f, 1.5f, 1.97f) },
                // yatağın yastığı kaldırılabilir; altında oyuncak sandığının anahtarı (2026-12-13)
                new Yerlesim { prefab = Prefab("Esya/Anahtar"), konum = new Vector3(1.38f, 0.36f, 1.34f), aci = 60 },
                Minder("YatakYastigi", "yatakYastigi", new Vector3(1.38f, 0, 0.88f), 0f, 0.03f), // yatağın kendi yastığı (modelden ayrılmış)
                new Yerlesim { prefab = Prefab("Oyuncak/OyuncakKutusu"), konum = new Vector3(-1.55f, 0, 1.55f), aci = 35 },
                new Yerlesim { prefab = Prefab("Oyuncak/Fare"), konum = new Vector3(-1.55f, 0.04f, 1.55f), aci = 35, kilitli = true },
                new Yerlesim { prefab = Prefab("Oyuncak/Yumak"), konum = new Vector3(1.6f, 0.53f, -0.66f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.9f, 0.09f, -1.0f), aci = 20 },
                new Yerlesim { prefab = Prefab("Karakter/Kedi"), konum = new Vector3(-0.25f, 0.01f, 0.85f), aci = 100 },
            };
            b.cocukYeri = new Vector3(-1.2f, 0, -0.6f); b.cocukAci = 30f;
            b.ilkDurum = "kedi";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kedi", niyetSimge = kedi, niyetRenk = KediTuruncu, hedef = "kedi", yaklasma = 0.42f, hizCarpani = 0.6f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kuyruk", // kediye yetişirse kuyruğu çeker
                    gecisler = KediGecisleri(), istek = new[] { "kedi", "oyuncakHayvan" },
                    ipucuEsya = "yumak", ipucuYer = "kule", ipucuYazisi = new Metin("ipucu.yumak", "Yumağı kedi kulesinin tepesine koy: kedi oraya sıçrar."),
                },
                new Durum
                {
                    // kedi çocuğun yetişemeyeceği yükseklikte: çocuk dibine gelir, uzanır, yetişemez → başarı
                    planYazisi = new Metin("plan.kediYukarida", "Kedi yukarıda: yine de uzanmaya gidiyor!"), kimlik = "yukarida", niyetSimge = kedi, niyetRenk = KediTuruncu, hedef = "kedi", yaklasma = 0.5f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "yerde", yazi = new Metin("kaza.yerde", "Kedi oyuncağa, çocuk kediye atladı: üçü birden yumak oldu!"), nereye = "kedi", yaklasma = 0.3f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "hali", yazi = new Metin("kaza.hali", "Yumak, kedi ve çocuk birbirine dolandı!"), nereye = "kedi", yaklasma = 0.3f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "yatak", yazi = new Metin("kaza.yatak", "Kedi yorganın altına daldı, çocuk da peşinden: yatak savaş alanı!"), nereye = "yatakKenari", yaklasma = 0.7f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "komodin", yazi = new Metin("kaza.komodin", "Kedi komodine sıçradı, çocuk da uzandı: lamba yere!"), kirilan = "lamba", nereye = "komodin", yaklasma = 0.45f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "kuyruk", yazi = new Metin("kaza.kuyruk", "Çocuk kedinin kuyruğunu yakaladı: kedi tısladı, kaçtı, çocuk popo üstü oturdu!"), nereye = "kedi", yaklasma = 0.35f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "alcak", yazi = new Metin("kaza.kediAlcak", "Kedi oyuncağın peşinden sıçradı, çocuk da kedinin: yakalandı!"), nereye = "kedi", yaklasma = 0.35f, efekt = KazaEfekti.KediKabarir },
            };
        }

        /// Kedi bölümü hamleleri. Kural: kedi oyuncağın peşinden gider, çocuk kedinin. Kedi çocuğun yetişemeyeceği yere (kule tepesi,
        /// ~1,2 m üstü) çıkarsa başarı; yetişebileceği her yerde (yer, halı, yatak, komodin, sandalye, çocuğun dibi) kaza — öğretim seviyesi
        /// olduğu için (2026-12-15) düzeltilebilir: balon sallanır, oyuncak geri alınırsa kaza olmaz, alınmazsa süre bitince olur.
        /// Gizli: ipli fareyi doğrudan çocuğa ver → çocuk ipi sallar, kedi peşinde zıplar: kuyruk çekmek yerine birlikte oynarlar.
        static Gecis[] KediGecisleri()
        {
            var l = new System.Collections.Generic.List<Gecis>
            {
                new Gecis { olay = OlayTuru.Konuldu, esya = "fare", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true }
                    .BitisIle("bitis.kedi.fare", "İpli fareyle oyun başladı: kedi peşinde, kuyruk güvende!"),
            };
            foreach (var e in new[] { "yumak", "fare" })
            {
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = e, yer = "kule", sonuc = Sonuc.SonrakiDurum, sonraki = "yukarida" });
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = e, yer = "yuksek", sonuc = Sonuc.SonrakiDurum, sonraki = "yukarida" });
                // öğretim seviyesi (2026-12-15): yanlış yer hemen kaza değil; balon sallanır, oyuncu oyuncağı geri alıp düzeltebilir
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = e, yer = "hali", sonuc = Sonuc.Kaza, kaza = "hali", bekler = true });
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = e, yer = "yatak", sonuc = Sonuc.Kaza, kaza = "yatak", bekler = true });
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = e, yer = "komodin", sonuc = Sonuc.Kaza, kaza = "komodin", bekler = true });
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = e, yer = "yer", sonuc = Sonuc.Kaza, kaza = "yerde", bekler = true });
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = e, yer = "alcak", sonuc = Sonuc.Kaza, kaza = "alcak", bekler = true });
            }
            l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "yumak", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "yerde", bekler = true });
            return l.ToArray();
        }
    }
}
