using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bahçe (dış mekân "oda") ve Seviye 7 (2026-12-13): çocuk çamur birikintisinde oynamış, çamurlu ayaklarla eve, halıya koşuyor.
    /// Bahçe 5 x 5 m, odaların yapısına uyar: kamera köşede (-2,3; 2,5; -2,3); kameranın gördüğü iki kenarda evin arka duvarı
    /// (+z: kapı, pencere, musluk) ve tahta çit (+x). Arkada pastel boya manzara (Araclar/Sus/bahce_ciz.py → Bahce_Arka.png).
    /// Çözüm (2 adım): pencere denizliğindeki saksının altından musluğun kolunu bul, musluğa tak → su açılır, fıskiye döner,
    /// çocuk su oyununa dalar ve çamuru akar; sonra ıslak ayakla eve koşar → paspası kapının önüne koy (silinir, başarı).
    /// Gizli: ıslak çocuğa çamaşır sepetindeki havluyu ver (kurulanıp havluya sarılır). Ayrıntı: Tasarim/Seviyeler/Seviye07_Bahce.md.
    /// Ölçüler gerçek (1 birim = 1 m); kapı kolu 1 m (çocuğun boyunda), denizlik 1,35 m (çocuk yetişemez).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Vector4 BhcSinir = new(-2.5f, 2.5f, -2.5f, 2.5f);
        /// Bahçe C (ön bahçe, Seviye 27 ve 32F): kamera evin önünden kapıya ve musluğa karşıdan bakar.
        static readonly Vector3 BhcOnKamera = new(-0.9f, 2.5f, -2.45f);
        static readonly Color BhcCim = new(0.50f, 0.68f, 0.38f), BhcCimKoyu = new(0.42f, 0.60f, 0.32f), BhcSiva = new(0.95f, 0.90f, 0.81f),
            BhcTas = new(0.66f, 0.61f, 0.55f), BhcCati = new(0.74f, 0.38f, 0.28f), BhcCit = new(0.86f, 0.71f, 0.52f),
            BhcKapiRengi = new(0.36f, 0.55f, 0.60f), BhcCamurRengi = new(0.42f, 0.29f, 0.18f), BhcSuRengi = new(0.62f, 0.84f, 0.98f, 0.55f),
            BhcMetal = new(0.80f, 0.70f, 0.45f), BhcHortumRengi = new(0.33f, 0.62f, 0.36f), BhcToprak = new(0.42f, 0.30f, 0.21f),
            BhcSaksiRengi = new(0.80f, 0.46f, 0.31f), BhcAhsap = new(0.72f, 0.50f, 0.32f), BhcKolRengi = new(0.84f, 0.27f, 0.21f),
            BhcCali = new(0.36f, 0.54f, 0.32f);
        // yerleşim (bölüm verisiyle aynı noktalar)
        static readonly Vector3 BhcKapiYeri = new(-0.9f, 0f, 2.5f), BhcMuslukYeri = new(0.15f, 0.55f, 2.5f), BhcFiskiyeYeri = new(0.55f, 0f, 0.35f),
            BhcCamurYeri = new(-1.3f, 0f, -1.2f);
        const float BhcDenizlikUst = 1.355f;
        const string BhcAgKlasor = Kok + "/Modeller/Bahce";

        /// Bahçe prefabları: oda (ev duvarı, çit, manzara, çamur, musluk, fıskiye), bahçe mobilyası ve eşyalar.
        static void BahcePrefablari()
        {
            Klasor(Kok + "/Modeller"); Klasor(BhcAgKlasor);
            BhcOdaKur();
            BhcBankKur(); BhcKumHavuzuKur(); BhcSepetKur(); BhcCamasirIpiKur();
            BhcPaspasKur(); BhcHavluKur(); BhcMuslukKoluKur();
            BhcSaksiKur("BahceSaksi1", new Color(0.86f, 0.24f, 0.24f));
            BhcSaksiKur("BahceSaksi2", new Color(0.95f, 0.62f, 0.70f));
            BhcTopKur(); BhcKovaKur(); BhcKurekKur();
        }

        // ---------------- yardımcılar ----------------
        static Kutu3B BhcKati(Kutu3B k) { k.carpisma = true; k.Kur(); return k; }

        static Kutu3B BhcDon(Kutu3B k, Vector3 aci) { k.transform.localEulerAngles = aci; return k; }

        /// Yarı saydam parça (su yayı).
        static Kutu3B BhcSaydam(Transform ust, string ad, Vector3 boyut, Color renk, Vector3 yer)
        {
            var k = Kutu(ust, ad, boyut, 0.5f, Kutu3B.Malzeme.Ozel, renk, yer, false);
            k.ozelMalzeme = ArayuzAyarlari.Ornek != null ? ArayuzAyarlari.Ornek.plastikSaydam : null;
            if (k.ozelMalzeme == null) k.malzeme = Kutu3B.Malzeme.Plastik;
            k.Kur();
            return k;
        }

        static Canak3B BhcCanak(Transform ust, string ad, Vector2[] profil, Color renk, Vector3 yer, bool golge = true)
        {
            var g = Bos(ad, ust, yer, ust.gameObject.layer).gameObject;
            g.AddComponent<MeshFilter>(); g.AddComponent<MeshRenderer>();
            var c = g.AddComponent<Canak3B>(); c.profil = profil; c.renk = renk; c.golgeVer = golge; c.Kur();
            return c;
        }

        /// Organik leke çevresi (saat yönünün tersi): elips + dalgalı kenar; disk değil (çamur, su birikintisi).
        static List<Vector2> BhcLeke(int tohum, float rx, float rz, int n = 48)
        {
            var r = new System.Random(tohum);
            float f1 = (float)r.NextDouble() * 6f, f2 = (float)r.NextDouble() * 6f, f3 = (float)r.NextDouble() * 6f;
            var l = new List<Vector2>(n);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n;
                float k = 1f + 0.12f * Mathf.Sin(3f * a + f1) + 0.07f * Mathf.Sin(5f * a + f2) + 0.04f * Mathf.Sin(8f * a + f3);
                l.Add(new Vector2(Mathf.Cos(a) * rx * k, Mathf.Sin(a) * rz * k));
            }
            return l;
        }

        /// Kabartılmış leke ağı (varlık olarak kaydedilir: prefabda kalsın) + kendi malzemesi; yere yatık.
        static void BhcLekeKoy(Transform ust, string ad, List<Vector2> cevre, float kalinlik, Material mal, Vector3 yer)
        {
            var ag = MeshUretici.Kabart(cevre, Vector2.zero, kalinlik, kalinlik * 0.4f, 3);
            ag.name = "Bhc_" + ad;
            string yol = $"{BhcAgKlasor}/Bhc_{ad}.asset";
            AssetDatabase.DeleteAsset(yol); AssetDatabase.CreateAsset(ag, yol);
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(ust, false); g.transform.localPosition = yer;
            g.transform.localEulerAngles = new Vector3(90f, 0f, 0f); // çevre x-y düzleminde: yere yatır (ön yüz yukarı)
            g.GetComponent<MeshFilter>().sharedMesh = ag;
            var mr = g.GetComponent<MeshRenderer>(); mr.sharedMaterial = mal;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = true;
        }

        /// Hortum: noktalardan geçen yumuşak eğri (Catmull-Rom), yuvarlak boru parçalarıyla.
        static void BhcHortum(Transform ust, Vector3[] p, float kalin, Color renk)
        {
            var n = new List<Vector3>();
            for (int i = 0; i < p.Length - 1; i++)
            {
                Vector3 p0 = p[Mathf.Max(i - 1, 0)], p1 = p[i], p2 = p[i + 1], p3 = p[Mathf.Min(i + 2, p.Length - 1)];
                for (int s = 0; s < 4; s++)
                {
                    float t = s / 4f, t2 = t * t, t3 = t2 * t;
                    n.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
                }
            }
            n.Add(p[p.Length - 1]);
            for (int i = 0; i < n.Count - 1; i++)
            {
                var d = n[i + 1] - n[i]; float u = d.magnitude; if (u < 0.002f) continue;
                var k = Kutu(ust, "Hortum" + i, new Vector3(kalin, kalin, u + kalin * 0.7f), 0.5f, Kutu3B.Malzeme.Plastik, renk, (n[i] + n[i + 1]) * 0.5f, false);
                var yon = d / u;
                k.transform.localRotation = Quaternion.LookRotation(yon, Mathf.Abs(yon.y) > 0.95f ? Vector3.forward : Vector3.up);
            }
        }

        /// Pastel boya manzara dörtgeni (aydınlatmasız): 'aciY' ile döndürülmüş boş nesnenin içinde, önü oda tarafında.
        static void BhcManzara(Transform oda, string ad, Vector3 yer, float aciY, Vector2 boy)
        {
            var t = Bos("Manzara_" + ad, oda, yer, 0); t.localEulerAngles = new Vector3(0f, aciY, 0f);
            Resim(t, "Bahce_Arka", Vector3.zero, boy, false);
        }

        // ---------------- oda ----------------
        static void BhcOdaKur()
        {
            var oda = new GameObject("Bahce").transform;
            var zr = new System.Random(13);
            float R(float a, float b) => a + (float)zr.NextDouble() * (b - a);

            // çim zemin: manzaraya kadar uzanır (10 x 10 m); yol haritası çit, çalı ve ev duvarıyla sınırlı
            BhcKati(Kutu(oda, "Zemin", new Vector3(10f, 0.3f, 10f), 0.02f, Kutu3B.Malzeme.Duz, BhcCim, new Vector3(0, -0.15f, 0), true));
            for (int i = 0; i < 26; i++) // çim tutamları (süs)
            {
                var p = new Vector3(R(-2.3f, 2.3f), 0.012f, R(-2.3f, 2.0f));
                if (new Vector2(p.x - BhcCamurYeri.x, p.z - BhcCamurYeri.z).magnitude < 0.9f) continue;
                BhcDon(Kutu(oda, "Tutam" + i, new Vector3(R(0.07f, 0.12f), 0.035f, R(0.06f, 0.1f)), 0.5f, Kutu3B.Malzeme.Duz, BhcCimKoyu, p, false), new Vector3(0, R(0, 180), 0));
            }
            // kapıya giden basamak taşları (taşlar yassı ama yuvarlak kenarlı, birbirinden farklı)
            for (int i = 0; i < 4; i++)
                BhcDon(Kutu(oda, "BasamakTasi" + i, new Vector3(0.34f - i * 0.02f, 0.035f, 0.27f), 0.45f, Kutu3B.Malzeme.Duz, BhcTas * (0.95f + i * 0.02f),
                    new Vector3(-0.95f + (i % 2) * 0.12f, 0.012f, 0.35f + i * 0.42f), true), new Vector3(0, 12f + i * 23f, 0));

            BhcEvKur(oda);
            BhcSinirlarKur(oda);
            BhcTarhKur(oda);
            BhcCamurKur(oda);
            BhcSuKur(oda);
            BhcKulubeKur(oda);

            // yuvalar: yer (bırakıldığı yerde kalır), kapı önü (paspas), pencere denizliği (saksılar)
            var yer = Ekle<Yuva>(oda, "Yer", Vector3.zero); yer.kimlik = "yer"; yer.serbest = true; yer.alan = new Vector2(2.4f, 2.4f);
            var ko = Ekle<Yuva>(oda, "KapiOnu", new Vector3(BhcKapiYeri.x, 0f, 2.12f));
            ko.kimlik = "kapiOnu"; ko.yaricap = 0.45f; ko.kalici = true; ko.kabul = new[] { "paspas" };
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(ko.transform, false);
            isaret.localPosition = new Vector3(0, 0.02f, 0); isaret.localEulerAngles = new Vector3(90f, 0, 0); isaret.localScale = Vector3.one * 0.8f;
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = new Color(1f, 0.84f, 0.42f);
            ko.isaret = isaret;
            var dz = Ekle<Yuva>(oda, "Denizlik", new Vector3(1.35f, BhcDenizlikUst, 2.37f)); dz.kimlik = "denizlik"; dz.serbest = true; dz.alan = new Vector2(0.6f, 0.1f);

            BhcManzara(oda, "Arka", new Vector3(0f, 4.5f, 7.5f), 0f, new Vector2(20f, 10f));
            BhcManzara(oda, "Sag", new Vector3(5f, 4.5f, 0f), 90f, new Vector2(18f, 10f));
            BhcManzara(oda, "Sol", new Vector3(-5f, 4.5f, 0f), -90f, new Vector2(18f, 10f));
            BhcManzara(oda, "On", new Vector3(0f, 4.5f, -5f), 180f, new Vector2(18f, 10f));
            Kaydet(oda, "Oda/Bahce");
        }

        /// Evin arka cephesi (+z, kameranın gördüğü duvar): taş temel, kireç sıva, kapı (açık, içeride halı), pencere, denizlik, çatı.
        static void BhcEvKur(Transform oda)
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            // duvar: kapı deliği x -1,35..-0,45, y 0..2,05; duvar iç yüzü z 2,5
            BhcKati(Kutu(oda, "EvDuvarSol", new Vector3(1.75f, 3.6f, 0.3f), 0.02f, D, BhcSiva, new Vector3(-2.325f, 1.8f, 2.65f), true));
            BhcKati(Kutu(oda, "EvDuvarSag", new Vector3(3.75f, 3.6f, 0.3f), 0.02f, D, BhcSiva, new Vector3(1.525f, 1.8f, 2.65f), true));
            BhcKati(Kutu(oda, "EvDuvarUst", new Vector3(1.1f, 1.45f, 0.3f), 0.02f, D, BhcSiva, new Vector3(-0.9f, 2.875f, 2.65f), true));
            Kutu(oda, "TemelSol", new Vector3(1.75f, 0.42f, 0.05f), 0.15f, D, BhcTas, new Vector3(-2.325f, 0.21f, 2.49f), true);
            Kutu(oda, "TemelSag", new Vector3(3.75f, 0.42f, 0.05f), 0.15f, D, BhcTas, new Vector3(1.525f, 0.21f, 2.49f), true);
            Kutu(oda, "TemelBasSol", new Vector3(1.75f, 0.04f, 0.07f), 0.3f, D, BhcTas * 0.85f, new Vector3(-2.325f, 0.43f, 2.485f), false);
            Kutu(oda, "TemelBasSag", new Vector3(3.75f, 0.04f, 0.07f), 0.3f, D, BhcTas * 0.85f, new Vector3(1.525f, 0.43f, 2.485f), false);

            // kapı kasası ve eşik
            Color kasa = new(0.95f, 0.93f, 0.88f);
            BhcKati(Kutu(oda, "KasaSol", new Vector3(0.1f, 2.15f, 0.36f), 0.1f, D, kasa, new Vector3(-1.4f, 1.075f, 2.65f), true));
            BhcKati(Kutu(oda, "KasaSag", new Vector3(0.1f, 2.15f, 0.36f), 0.1f, D, kasa, new Vector3(-0.4f, 1.075f, 2.65f), true));
            Kutu(oda, "KasaUst", new Vector3(1.1f, 0.1f, 0.36f), 0.1f, D, kasa, new Vector3(-0.9f, 2.1f, 2.65f), true);
            Kutu(oda, "Esik", new Vector3(0.92f, 0.025f, 0.34f), 0.3f, D, BhcTas, new Vector3(-0.9f, 0.012f, 2.65f), false);
            Kutu(oda, "Aplik", new Vector3(0.12f, 0.2f, 0.1f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.30f, 0.28f, 0.26f), new Vector3(-0.15f, 2.25f, 2.45f), false);
            Kutu(oda, "AplikCam", new Vector3(0.08f, 0.12f, 0.06f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.90f, 0.62f), new Vector3(-0.15f, 2.24f, 2.41f), false);

            // içerisi: kısa hol, ayakkabılar, askıda mont; halı (çocuk çamurla ona koşar: "evHalisi")
            Color ic = new(0.80f, 0.70f, 0.58f), icKoyu = new(0.64f, 0.52f, 0.42f), parke = new(0.66f, 0.47f, 0.31f);
            BhcKati(Kutu(oda, "IcSol", new Vector3(0.1f, 2.4f, 1.3f), 0.02f, D, ic, new Vector3(-1.5f, 1.2f, 3.4f)));
            BhcKati(Kutu(oda, "IcSag", new Vector3(0.1f, 2.4f, 1.3f), 0.02f, D, ic, new Vector3(-0.3f, 1.2f, 3.4f)));
            BhcKati(Kutu(oda, "IcArka", new Vector3(1.3f, 2.4f, 0.1f), 0.02f, D, icKoyu, new Vector3(-0.9f, 1.2f, 4.05f)));
            Kutu(oda, "IcTavan", new Vector3(1.3f, 0.1f, 1.4f), 0.02f, D, ic, new Vector3(-0.9f, 2.45f, 3.4f));
            Kutu(oda, "IcZemin", new Vector3(1.1f, 0.02f, 1.25f), 0.05f, D, parke, new Vector3(-0.9f, 0.006f, 3.4f), true);
            var hali = MobilyaModeli(oda, "OvalHali", new Vector3(-0.9f, 0.016f, 3.4f), 90f);
            if (hali != null) hali.localScale = Vector3.one * 0.55f;
            else Kutu(oda, "IcHali", new Vector3(0.62f, 0.02f, 0.95f), 0.4f, D, new Color(0.85f, 0.45f, 0.38f), new Vector3(-0.9f, 0.02f, 3.4f), true);
            Ekle<Etkilesimli>(oda, "EvHalisi", new Vector3(-0.9f, 0f, 3.4f)).kimlik = "evHalisi";
            Kutu(oda, "Ayakkabi1", new Vector3(0.1f, 0.07f, 0.25f), 0.4f, D, new Color(0.35f, 0.24f, 0.18f), new Vector3(-0.47f, 0.035f, 3.05f), true);
            Kutu(oda, "Ayakkabi2", new Vector3(0.1f, 0.07f, 0.25f), 0.4f, D, new Color(0.35f, 0.24f, 0.18f), new Vector3(-0.6f, 0.035f, 3.1f), true);
            Kutu(oda, "Mont", new Vector3(0.38f, 0.62f, 0.09f), 0.35f, D, new Color(0.78f, 0.36f, 0.30f), new Vector3(-0.75f, 1.45f, 3.97f), true);

            // kapı: açık başlar (içe, hol duvarına yaslı); dokununca kapanır → çocuk kolu tutup açar (kaza). Kol 1 m.
            var kapi = Bos("Kapi", oda, BhcKapiYeri, 0);
            var kapali = Bos("KapiKapali", kapi, Vector3.zero, 0);
            Kutu(kapali, "Kanat", new Vector3(0.88f, 2.03f, 0.05f), 0.08f, D, BhcKapiRengi, new Vector3(0, 1.02f, 0.12f), true);
            Kutu(kapali, "PanoUst", new Vector3(0.6f, 0.7f, 0.02f), 0.2f, D, BhcKapiRengi * 0.86f, new Vector3(0, 1.5f, 0.088f), false);
            Kutu(kapali, "PanoAlt", new Vector3(0.6f, 0.6f, 0.02f), 0.2f, D, BhcKapiRengi * 0.86f, new Vector3(0, 0.55f, 0.088f), false);
            Kutu(kapali, "Kol", new Vector3(0.1f, 0.035f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0.32f, 1.0f, 0.07f), false);
            var acik = Bos("KapiAcik", kapi, new Vector3(-0.53f, 0f, 0.3f), 0); // menteşe hol duvarının dibinde
            Kutu(acik, "Kanat", new Vector3(0.05f, 2.03f, 0.88f), 0.08f, D, BhcKapiRengi, new Vector3(0.04f, 1.02f, 0.45f), true);
            Kutu(acik, "PanoUst", new Vector3(0.02f, 0.7f, 0.6f), 0.2f, D, BhcKapiRengi * 0.86f, new Vector3(0.072f, 1.5f, 0.45f), false);
            Kutu(acik, "PanoAlt", new Vector3(0.02f, 0.6f, 0.6f), 0.2f, D, BhcKapiRengi * 0.86f, new Vector3(0.072f, 0.55f, 0.45f), false);
            Kutu(acik, "Kol", new Vector3(0.05f, 0.035f, 0.1f), 0.5f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0.09f, 1.0f, 0.77f), false);
            var kd = kapi.gameObject.AddComponent<DokunEsya>(); kd.kimlik = "kapi"; kd.acik = true; kd.acikGorunum = acik.gameObject; kd.kapaliGorunum = kapali.gameObject;
            // dokunma alanı: kapı boşluğunun üst yarısı (yerdeki paspas/eşyaların dokunuşunu kapmasın); Ignore Raycast katmanı: yol haritasına girmez
            var dok = Bos("KapiDokunma", kapi, new Vector3(0f, 1.5f, 0.05f), 2);
            var dc = dok.gameObject.AddComponent<BoxCollider>(); dc.isTrigger = true; dc.size = new Vector3(0.9f, 1.0f, 0.15f);

            // alt kat penceresi (x 1,35; alt kenar 1,35 m) + kepenkler + denizlik (iki saksı, çocuk yetişemez)
            BhcPencere(oda, "Pencere", new Vector3(1.35f, 1.8f, 2.5f), new Vector2(1.0f, 0.9f));
            BhcKati(Kutu(oda, "Denizlik", new Vector3(1.3f, 0.05f, 0.24f), 0.2f, D, new Color(0.93f, 0.91f, 0.86f), new Vector3(1.35f, BhcDenizlikUst - 0.025f, 2.38f), true));
            // üst kat pencereleri
            BhcPencere(oda, "PencereUst1", new Vector3(1.35f, 2.95f, 2.5f), new Vector2(0.7f, 0.65f));
            BhcPencere(oda, "PencereUst2", new Vector3(-2.0f, 2.95f, 2.5f), new Vector2(0.7f, 0.65f));

            // çatı: saçaktan geriye yükselen kiremit (32°), kiremit sıraları, oluk ve iniş borusu
            var egim = Quaternion.Euler(-32f, 0, 0);
            Vector3 sacak = new(0.1f, 3.55f, 2.25f), boyuna = egim * Vector3.forward, normal = egim * Vector3.up;
            Kutu(oda, "Cati", new Vector3(6.8f, 0.14f, 2.6f), 0.1f, D, BhcCati, sacak + boyuna * 1.3f, true).transform.localRotation = egim;
            for (int i = 0; i < 6; i++)
                Kutu(oda, "KiremitSira" + i, new Vector3(6.8f, 0.04f, 0.07f), 0.4f, D, BhcCati * 0.86f, sacak + boyuna * (0.2f + i * 0.42f) + normal * 0.085f, false).transform.localRotation = egim;
            Color oluk = new(0.62f, 0.60f, 0.58f);
            Kutu(oda, "Oluk", new Vector3(6.8f, 0.08f, 0.1f), 0.4f, Kutu3B.Malzeme.Plastik, oluk, new Vector3(0.1f, 3.5f, 2.2f), false);
            Kutu(oda, "OlukBorusu", new Vector3(0.07f, 3.5f, 0.07f), 0.4f, Kutu3B.Malzeme.Plastik, oluk, new Vector3(2.42f, 1.75f, 2.44f), true);
        }

        /// Dışarıdan pencere: beyaz kasa, cam (dışarıdan koyu), artı kayıt, iki yanda yeşil tahta kepenk. 'on' duvar yüzünde ortası.
        static void BhcPencere(Transform oda, string ad, Vector3 on, Vector2 boy)
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color beyaz = new(0.96f, 0.95f, 0.92f), cam = new(0.46f, 0.60f, 0.66f), kepenk = new(0.42f, 0.60f, 0.48f);
            Kutu(oda, ad + "Kasa", new Vector3(boy.x + 0.12f, boy.y + 0.12f, 0.04f), 0.1f, D, beyaz, on + new Vector3(0, 0, -0.02f), false);
            Kutu(oda, ad + "Cam", new Vector3(boy.x, boy.y, 0.03f), 0.05f, Kutu3B.Malzeme.Plastik, cam, on + new Vector3(0, 0, -0.035f), false);
            Kutu(oda, ad + "Parilti", new Vector3(boy.x * 0.18f, boy.y * 0.7f, 0.01f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.78f, 0.88f, 0.92f), on + new Vector3(-boy.x * 0.22f, boy.y * 0.05f, -0.052f), false)
                .transform.localEulerAngles = new Vector3(0, 0, -18f);
            Kutu(oda, ad + "KayitDik", new Vector3(0.05f, boy.y, 0.03f), 0.2f, D, beyaz, on + new Vector3(0, 0, -0.055f), false);
            Kutu(oda, ad + "KayitYatay", new Vector3(boy.x, 0.05f, 0.03f), 0.2f, D, beyaz, on + new Vector3(0, 0, -0.056f), false);
            foreach (int y in new[] { -1, 1 })
            {
                var k = Bos(ad + (y < 0 ? "KepenkSol" : "KepenkSag"), oda, on + new Vector3(y * (boy.x * 0.5f + 0.06f + boy.x * 0.25f), 0, -0.03f), 0);
                Kutu(k, "Kanat", new Vector3(boy.x * 0.5f, boy.y + 0.08f, 0.03f), 0.1f, D, kepenk, Vector3.zero, false);
                for (int i = 0; i < 4; i++)
                    Kutu(k, "Cita" + i, new Vector3(boy.x * 0.42f, 0.03f, 0.012f), 0.3f, D, kepenk * 0.85f, new Vector3(0, (i - 1.5f) * boy.y * 0.24f, -0.018f), false);
            }
        }

        /// Kenarlar: sağda tahta çit (+x, görünen kenar), solda ve önde çalı (kameranın arkası); hepsi yol haritasının sınırı.
        static void BhcSinirlarKur(Transform oda)
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            for (int i = 0; i < 20; i++)
            {
                float z = -2.38f + i * 0.25f; var renk = BhcCit * (i % 3 == 0 ? 0.95f : 1f); renk.a = 1f;
                Kutu(oda, "CitTahta" + i, new Vector3(0.025f, 0.92f, 0.1f), 0.15f, D, renk, new Vector3(2.5f, 0.46f, z), true);
                BhcDon(Kutu(oda, "CitUc" + i, new Vector3(0.025f, 0.072f, 0.072f), 0.1f, D, renk, new Vector3(2.5f, 0.92f, z), true), new Vector3(45f, 0, 0));
            }
            Kutu(oda, "CitKusak1", new Vector3(0.03f, 0.07f, 5.0f), 0.2f, D, BhcCit * 0.85f, new Vector3(2.53f, 0.3f, 0f), true);
            Kutu(oda, "CitKusak2", new Vector3(0.03f, 0.07f, 5.0f), 0.2f, D, BhcCit * 0.85f, new Vector3(2.53f, 0.72f, 0f), true);
            var cc = Ekle<BoxCollider>(oda, "CitCarpisma", new Vector3(2.56f, 0.6f, 0f)); cc.size = new Vector3(0.1f, 1.2f, 5.2f);
            // çalılar: yuvarlak kümeler (sol ve ön, kameranın arka köşesi)
            BhcKati(Kutu(oda, "CaliSol", new Vector3(0.6f, 0.9f, 5.6f), 0.45f, D, BhcCali, new Vector3(-2.85f, 0.45f, -0.1f), false));
            BhcKati(Kutu(oda, "CaliOn", new Vector3(5.6f, 0.9f, 0.6f), 0.45f, D, BhcCali, new Vector3(0.1f, 0.45f, -2.85f), false));
            for (int i = 0; i < 5; i++)
            {
                Kutu(oda, "CaliSolTepe" + i, new Vector3(0.62f, 0.4f, 0.8f), 0.5f, D, BhcCali * 1.06f, new Vector3(-2.85f, 0.88f, -2.2f + i * 1.05f), false);
                Kutu(oda, "CaliOnTepe" + i, new Vector3(0.8f, 0.4f, 0.62f), 0.5f, D, BhcCali * 1.06f, new Vector3(-2.2f + i * 1.05f, 0.88f, -2.85f), false);
            }
        }

        /// Çiçek tarhı (evin dibinde, pencerenin altında): tahta kenar, toprak, çiçekler, iki küçük çalı.
        static void BhcTarhKur(Transform oda)
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            var t = Bos("Tarh", oda, new Vector3(1.4f, 0f, 2.25f), 0);
            BhcKati(Kutu(t, "KenarOn", new Vector3(1.8f, 0.16f, 0.06f), 0.2f, D, BhcAhsap, new Vector3(0, 0.08f, -0.2f), true));
            BhcKati(Kutu(t, "KenarSol", new Vector3(0.06f, 0.16f, 0.44f), 0.2f, D, BhcAhsap, new Vector3(-0.87f, 0.08f, 0.01f), true));
            BhcKati(Kutu(t, "KenarSag", new Vector3(0.06f, 0.16f, 0.44f), 0.2f, D, BhcAhsap, new Vector3(0.87f, 0.08f, 0.01f), true));
            BhcKati(Kutu(t, "Toprak", new Vector3(1.68f, 0.13f, 0.36f), 0.3f, D, BhcToprak, new Vector3(0, 0.065f, 0.02f), true));
            Color[] cicek = { new(0.88f, 0.30f, 0.30f), new(0.98f, 0.80f, 0.36f), new(0.96f, 0.95f, 0.90f), new(0.62f, 0.48f, 0.78f), new(0.95f, 0.55f, 0.45f) };
            for (int i = 0; i < 8; i++)
            {
                float x = -0.72f + i * 0.2f, z = (i % 2 == 0 ? -0.04f : 0.08f), h = 0.2f + (i % 3) * 0.06f;
                Kutu(t, "Sap" + i, new Vector3(0.015f, h, 0.015f), 0.5f, D, new Color(0.35f, 0.58f, 0.30f), new Vector3(x, 0.13f + h * 0.5f, z), false);
                BhcDon(Kutu(t, "Yaprak" + i, new Vector3(0.08f, 0.012f, 0.04f), 0.5f, D, new Color(0.38f, 0.62f, 0.32f), new Vector3(x + 0.03f, 0.13f + h * 0.4f, z), false), new Vector3(0, i * 40f, 20f));
                Kutu(t, "Cicek" + i, new Vector3(0.075f, 0.05f, 0.075f), 0.5f, Kutu3B.Malzeme.Plastik, cicek[i % cicek.Length], new Vector3(x, 0.13f + h + 0.02f, z), true);
                Kutu(t, "Gobek" + i, new Vector3(0.03f, 0.02f, 0.03f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.98f, 0.85f, 0.4f), new Vector3(x, 0.13f + h + 0.045f, z), false);
            }
            Kutu(t, "Cali1", new Vector3(0.3f, 0.26f, 0.26f), 0.5f, D, BhcCali, new Vector3(-0.66f, 0.24f, 0.08f), true);
            Kutu(t, "Cali2", new Vector3(0.26f, 0.22f, 0.24f), 0.5f, D, BhcCali * 1.08f, new Vector3(0.7f, 0.22f, 0.06f), true);
        }

        /// Çamur birikintisi: organik biçimli kabarık çamur, ortası sulu ve parlak, kenarında topaklar ve sıçramalar (disk değil).
        static void BhcCamurKur(Transform oda)
        {
            var c = Bos("Camur", oda, BhcCamurYeri, 0);
            c.gameObject.AddComponent<CamurBirikintisi>().kimlik = "camurBirikintisi"; // Seviye 9: kazada çocuk buraya zıplar, çamurlanır
            var camur = Lit("Bhc_Camur", BhcCamurRengi, 0.35f, 0f);
            var sulu = Lit("Bhc_CamurSu", new Color(0.33f, 0.23f, 0.15f), 0.85f, 0f);
            BhcLekeKoy(c, "CamurLeke", BhcLeke(3, 0.68f, 0.5f), 0.03f, camur, new Vector3(0, 0.004f, 0));
            BhcLekeKoy(c, "CamurSu", BhcLeke(8, 0.4f, 0.27f), 0.03f, sulu, new Vector3(0.06f, 0.009f, 0.04f));
            var r = new System.Random(5);
            for (int i = 0; i < 9; i++) // kenar topakları
            {
                float a = i * Mathf.PI * 2f / 9f + (float)r.NextDouble() * 0.4f, k = 0.92f + (float)r.NextDouble() * 0.15f;
                var p = new Vector3(Mathf.Cos(a) * 0.66f * k, 0.02f, Mathf.Sin(a) * 0.48f * k);
                BhcDon(Kutu(c, "Topak" + i, new Vector3(0.09f + (float)r.NextDouble() * 0.05f, 0.04f, 0.07f), 0.5f, Kutu3B.Malzeme.Duz, BhcCamurRengi * 0.92f, p, true), new Vector3(0, a * Mathf.Rad2Deg, 0));
            }
            for (int i = 0; i < 7; i++) // çime sıçramış çamur
            {
                float a = (float)r.NextDouble() * Mathf.PI * 2f, u = 0.85f + (float)r.NextDouble() * 0.35f;
                var p = new Vector3(Mathf.Cos(a) * 0.68f * u, 0.006f, Mathf.Sin(a) * 0.5f * u);
                BhcDon(Kutu(c, "Sicrama" + i, new Vector3(0.05f + (float)r.NextDouble() * 0.04f, 0.014f, 0.04f), 0.5f, Kutu3B.Malzeme.Duz, BhcCamurRengi, p, false), new Vector3(0, a * Mathf.Rad2Deg, 0));
            }
        }

        /// Musluk (kolu sökük: kilit kalıbı, kol saksının altında) + hortum + fıskiye + BahceSuyu (su, çamur, kapı).
        static void BhcSuKur(Transform oda)
        {
            const Kutu3B.Malzeme P = Kutu3B.Malzeme.Plastik;
            // musluk: kök duvar yüzünde, önü -z. Mil (kare uç) kolun takıldığı yer; kol yok → açılamaz, dokununca takırdar
            var m = Bos("Musluk", oda, BhcMuslukYeri, 0);
            ModelEkle(m, "Musluk", Vector3.zero, 0f, 1f, MP("Rozet", BhcMetal * 0.95f), MP("Boru", BhcMetal), MP("Govde", BhcMetal), MP("Agiz", BhcMetal), MP("Dis", BhcMetal * 0.85f), MP("Mil", BhcMetal * 0.8f));
            var mc = m.gameObject.AddComponent<BoxCollider>(); mc.center = new Vector3(0, 0.01f, -0.09f); mc.size = new Vector3(0.11f, 0.26f, 0.15f);
            // kolun yuvası milin üstünde; yuva aşağı bakar (kol takılınca sapı mile girer, kanadı yatay), kilit çeyrek tur döndürür
            var dy = Ekle<Yuva>(m, "KolYeri", new Vector3(0, 0.11f, -0.12f)); // milin ucu 0,075: çark sapı mile geçer (2026-12-16)
            dy.transform.localEulerAngles = Vector3.zero; // çark yatay oturur (2026-12-16)
            dy.kimlik = "muslukYeri"; dy.duvar = true; dy.kalici = true; dy.yaricap = 0.22f; dy.kabul = new[] { "muslukKolu" }; dy.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(m, false); isaret.localPosition = new Vector3(0, 0.11f, -0.16f);
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = new Color(1f, 0.84f, 0.42f);
            isaret.localScale = Vector3.one * 0.4f; dy.isaret = isaret;
            var kilit = m.gameObject.AddComponent<Kilit>(); kilit.delik = dy; kilit.anahtar = "muslukKolu"; kilit.donmeEkseni = Vector3.up;
            var d = m.gameObject.AddComponent<DokunEsya>(); d.kimlik = "musluk"; d.tekSefer = true; d.acik = false;
            d.cevirerekAc = true; // kol takılınca dokun → çarkı sola çevir (2026-12-15, kullanıcı: çevirme mekaniği)

            // hortum: musluğun ağzından yere iner, çimde kıvrılıp fıskiyeye bağlanır
            var ag = BhcMuslukYeri + new Vector3(0, -0.125f, -0.13f);
            Kutu(oda, "HortumBaglanti", new Vector3(0.045f, 0.05f, 0.045f), 0.4f, P, new Color(0.95f, 0.72f, 0.30f), ag, false);
            BhcHortum(oda, new[]
            {
                ag + Vector3.down * 0.02f, new Vector3(0.15f, 0.15f, 2.33f), new Vector3(0.12f, 0.018f, 2.15f), new Vector3(0.0f, 0.018f, 1.8f),
                new Vector3(-0.2f, 0.018f, 1.45f), new Vector3(-0.05f, 0.018f, 1.1f), new Vector3(0.3f, 0.018f, 0.85f), new Vector3(0.48f, 0.018f, 0.55f),
                BhcFiskiyeYeri + new Vector3(-0.06f, 0.025f, 0.1f),
            }, 0.032f, BhcHortumRengi);

            // fıskiye: yeşil taban, dikme, dönen sarı kollar; su yayları (yarı saydam) başla birlikte döner
            var f = Bos("Fiskiye", oda, BhcFiskiyeYeri, 0);
            f.gameObject.AddComponent<Etkilesimli>().kimlik = "fiskiye";
            Kutu(f, "Taban", new Vector3(0.2f, 0.05f, 0.2f), 0.5f, P, new Color(0.30f, 0.62f, 0.40f), new Vector3(0, 0.025f, 0), true);
            Kutu(f, "Dikme", new Vector3(0.035f, 0.1f, 0.035f), 0.4f, P, new Color(0.30f, 0.62f, 0.40f), new Vector3(0, 0.09f, 0), true);
            var bas = Bos("FiskiyeBasi", f, new Vector3(0, 0.15f, 0), 0);
            Color sari = new(0.98f, 0.80f, 0.30f);
            Kutu(bas, "Gobek", new Vector3(0.06f, 0.04f, 0.06f), 0.45f, P, sari, Vector3.zero, true);
            Kutu(bas, "Kol", new Vector3(0.28f, 0.022f, 0.026f), 0.45f, P, sari, Vector3.zero, true);
            foreach (int y in new[] { -1, 1 })
                BhcDon(Kutu(bas, "Uc" + (y < 0 ? "Sol" : "Sag"), new Vector3(0.03f, 0.035f, 0.03f), 0.45f, P, sari * 0.9f, new Vector3(y * 0.14f, 0.012f, 0), false), new Vector3(0, 0, -y * 30f));
            var su = Bos("SuYaylari", bas, Vector3.zero, 0);
            foreach (int y in new[] { -1, 1 })
            {
                // parabol: uçtan dışa ~0,8 m, tepesi ~0,5 m, sonu yerde
                Vector3 onceki = new(y * 0.15f, 0.02f, 0f);
                for (int i = 1; i <= 7; i++)
                {
                    float s = i / 7f;
                    var p = new Vector3(y * (0.15f + 0.8f * s), 0.02f + 2.0f * s * (1f - s) * 0.95f - 0.17f * s, 0.06f * y * s);
                    var dd = p - onceki; float u = dd.magnitude;
                    var k = BhcSaydam(su, "Yay" + (y < 0 ? "Sol" : "Sag") + i, new Vector3(0.03f - s * 0.012f, 0.03f - s * 0.012f, u + 0.02f), BhcSuRengi, (p + onceki) * 0.5f);
                    k.transform.localRotation = Quaternion.LookRotation(dd / u, Vector3.up);
                    onceki = p;
                }
            }
            var bs = oda.gameObject.AddComponent<BahceSuyu>();
            bs.fiskiyeBasi = bas; bs.suGorunum = su.gameObject;
        }

        /// Köpek kulübesi (süs; köpek yürüyüşte) ve mama kabı.
        static void BhcKulubeKur(Transform oda)
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color tahta = new(0.74f, 0.50f, 0.32f), cati = new(0.56f, 0.33f, 0.25f);
            var k = Bos("Kulube", oda, new Vector3(-2.0f, 0f, 1.8f), 0); k.localEulerAngles = new Vector3(0, 18f, 0);
            Kutu(k, "Taban", new Vector3(0.8f, 0.05f, 0.88f), 0.2f, D, tahta * 0.8f, new Vector3(0, 0.025f, 0), true);
            BhcKati(Kutu(k, "Govde", new Vector3(0.72f, 0.55f, 0.8f), 0.08f, D, tahta, new Vector3(0, 0.3f, 0), true));
            BhcDon(Kutu(k, "Alin", new Vector3(0.42f, 0.42f, 0.74f), 0.05f, D, tahta, new Vector3(0, 0.575f, 0), true), new Vector3(0, 0, 45f));
            BhcDon(Kutu(k, "CatiSol", new Vector3(0.52f, 0.05f, 0.94f), 0.2f, D, cati, new Vector3(-0.19f, 0.73f, 0), true), new Vector3(0, 0, 38f));
            BhcDon(Kutu(k, "CatiSag", new Vector3(0.52f, 0.05f, 0.94f), 0.2f, D, cati, new Vector3(0.19f, 0.73f, 0), true), new Vector3(0, 0, -38f));
            Kutu(k, "Kapi", new Vector3(0.3f, 0.36f, 0.02f), 0.45f, D, new Color(0.18f, 0.12f, 0.09f), new Vector3(0, 0.23f, -0.405f), false);
            Kutu(k, "Levha", new Vector3(0.22f, 0.07f, 0.02f), 0.3f, D, new Color(0.95f, 0.88f, 0.70f), new Vector3(0, 0.49f, -0.41f), false);
            var kap = Bos("MamaKabi", oda, new Vector3(-1.62f, 0f, 1.12f), 0);
            BhcCanak(kap, "Kap", new[] { new Vector2(0, 0), new Vector2(0.075f, 0), new Vector2(0.095f, 0.055f), new Vector2(0.088f, 0.058f), new Vector2(0.07f, 0.02f), new Vector2(0, 0.02f) }, new Color(0.30f, 0.50f, 0.72f), Vector3.zero);
            for (int i = 0; i < 6; i++)
                Kutu(kap, "Mama" + i, new Vector3(0.022f, 0.016f, 0.022f), 0.5f, D, new Color(0.60f, 0.40f, 0.24f), new Vector3(Mathf.Cos(i) * 0.035f, 0.028f, Mathf.Sin(i * 1.7f) * 0.035f), false);
        }

        // ---------------- bahçe mobilyası ----------------
        /// Bahçe bankı (1,2 m, oturak 0,44 m). Önü -z. Üstünde paspas kurur.
        static void BhcBankKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            var k = new GameObject("BahceBanki").transform;
            for (int i = 0; i < 3; i++)
                Kutu(k, "Oturak" + i, new Vector3(1.2f, 0.035f, 0.12f), 0.2f, D, BhcAhsap * (1f - i * 0.03f), new Vector3(0, 0.425f, -0.13f + i * 0.13f), true);
            Kutu(k, "Arkalik1", new Vector3(1.2f, 0.11f, 0.03f), 0.2f, D, BhcAhsap, new Vector3(0, 0.62f, 0.2f), true);
            Kutu(k, "Arkalik2", new Vector3(1.2f, 0.11f, 0.03f), 0.2f, D, BhcAhsap * 0.97f, new Vector3(0, 0.78f, 0.21f), true);
            foreach (float x in new[] { -0.52f, 0.52f })
            {
                Kutu(k, "AyakOn", new Vector3(0.05f, 0.41f, 0.05f), 0.2f, D, BhcAhsap * 0.8f, new Vector3(x, 0.205f, -0.15f), true);
                Kutu(k, "AyakArka", new Vector3(0.05f, 0.85f, 0.05f), 0.2f, D, BhcAhsap * 0.8f, new Vector3(x, 0.425f, 0.2f), true);
                Kutu(k, "Kolcak", new Vector3(0.05f, 0.04f, 0.42f), 0.3f, D, BhcAhsap * 0.9f, new Vector3(x, 0.6f, 0.02f), true);
            }
            Carpisma(k);
            Kaydet(k, "Mobilya/BahceBanki");
        }

        /// Kum havuzu (1,1 x 1,0 m, tahta çerçeve 0,2 m): kum, küçük kale; kum üstü serbest yuva "kum".
        static void BhcKumHavuzuKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color kum = new(0.93f, 0.83f, 0.60f);
            var k = new GameObject("BahceKumHavuzu").transform;
            Kutu(k, "TahtaOn", new Vector3(1.1f, 0.2f, 0.06f), 0.2f, D, BhcAhsap, new Vector3(0, 0.1f, -0.47f), true);
            Kutu(k, "TahtaArka", new Vector3(1.1f, 0.2f, 0.06f), 0.2f, D, BhcAhsap, new Vector3(0, 0.1f, 0.47f), true);
            Kutu(k, "TahtaSol", new Vector3(0.06f, 0.2f, 0.88f), 0.2f, D, BhcAhsap * 0.95f, new Vector3(-0.52f, 0.1f, 0), true);
            Kutu(k, "TahtaSag", new Vector3(0.06f, 0.2f, 0.88f), 0.2f, D, BhcAhsap * 0.95f, new Vector3(0.52f, 0.1f, 0), true);
            foreach (var (x, z) in new[] { (-0.45f, -0.4f), (0.45f, -0.4f), (-0.45f, 0.4f), (0.45f, 0.4f) })
                Kutu(k, "KoseOturak", new Vector3(0.2f, 0.03f, 0.2f), 0.2f, D, BhcAhsap * 1.05f, new Vector3(x, 0.215f, z), true);
            Kutu(k, "Kum", new Vector3(0.98f, 0.11f, 0.88f), 0.3f, D, kum, new Vector3(0, 0.055f, 0), true);
            Kutu(k, "Tumsek1", new Vector3(0.3f, 0.06f, 0.24f), 0.5f, D, kum * 0.97f, new Vector3(-0.2f, 0.11f, 0.18f), true);
            Kutu(k, "Tumsek2", new Vector3(0.22f, 0.05f, 0.2f), 0.5f, D, kum * 0.98f, new Vector3(0.25f, 0.105f, -0.22f), true);
            // kale: kova kalıbından çıkmış iki kule + duvar
            Kutu(k, "Kule1", new Vector3(0.12f, 0.13f, 0.12f), 0.25f, D, kum * 0.93f, new Vector3(0.22f, 0.17f, 0.2f), true);
            Kutu(k, "Kule2", new Vector3(0.1f, 0.1f, 0.1f), 0.25f, D, kum * 0.93f, new Vector3(0.36f, 0.155f, 0.12f), true);
            Kutu(k, "KaleDuvar", new Vector3(0.16f, 0.06f, 0.05f), 0.25f, D, kum * 0.93f, new Vector3(0.29f, 0.135f, 0.16f), true).transform.localEulerAngles = new Vector3(0, 30f, 0);
            Carpisma(k, "Kule", "KaleDuvar", "Tumsek");
            var y = Ekle<Yuva>(k, "KumYeri", new Vector3(0, 0.11f, 0)); y.kimlik = "kum"; y.serbest = true; y.alan = new Vector2(0.45f, 0.4f);
            Kaydet(k, "Mobilya/BahceKumHavuzu");
        }

        /// Hasır çamaşır sepeti (55 x 38 cm, 0,3 m): içinde toplanmış çamaşırlar; üstüne havlu konur.
        static void BhcSepetKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color hasir = new(0.83f, 0.68f, 0.45f);
            var k = new GameObject("BahceCamasirSepeti").transform;
            Kutu(k, "Dip", new Vector3(0.5f, 0.03f, 0.34f), 0.3f, D, hasir * 0.9f, new Vector3(0, 0.015f, 0), true);
            Kutu(k, "On", new Vector3(0.55f, 0.28f, 0.03f), 0.3f, D, hasir, new Vector3(0, 0.15f, -0.175f), true);
            Kutu(k, "Arka", new Vector3(0.55f, 0.28f, 0.03f), 0.3f, D, hasir, new Vector3(0, 0.15f, 0.175f), true);
            Kutu(k, "Sol", new Vector3(0.03f, 0.28f, 0.38f), 0.3f, D, hasir * 0.95f, new Vector3(-0.26f, 0.15f, 0), true);
            Kutu(k, "Sag", new Vector3(0.03f, 0.28f, 0.38f), 0.3f, D, hasir * 0.95f, new Vector3(0.26f, 0.15f, 0), true);
            for (int i = 0; i < 3; i++)
                Kutu(k, "Orgu" + i, new Vector3(0.56f, 0.018f, 0.39f), 0.4f, D, hasir * 0.82f, new Vector3(0, 0.07f + i * 0.08f, 0), false);
            Kutu(k, "KulpSol", new Vector3(0.025f, 0.05f, 0.14f), 0.4f, D, hasir * 0.8f, new Vector3(-0.28f, 0.25f, 0), false);
            Kutu(k, "KulpSag", new Vector3(0.025f, 0.05f, 0.14f), 0.4f, D, hasir * 0.8f, new Vector3(0.28f, 0.25f, 0), false);
            Kutu(k, "Camasir1", new Vector3(0.28f, 0.12f, 0.24f), 0.5f, D, new Color(0.62f, 0.74f, 0.86f), new Vector3(-0.1f, 0.24f, 0.02f), false);
            Kutu(k, "Camasir2", new Vector3(0.24f, 0.1f, 0.22f), 0.5f, D, new Color(0.95f, 0.80f, 0.55f), new Vector3(0.12f, 0.245f, -0.03f), false);
            Kutu(k, "Camasir3", new Vector3(0.2f, 0.08f, 0.16f), 0.5f, D, new Color(0.88f, 0.58f, 0.55f), new Vector3(0.02f, 0.27f, 0.08f), false);
            Carpisma(k, "Orgu", "Kulp", "Camasir");
            var ust = Ekle<BoxCollider>(k, "CamasirUstu", new Vector3(0, 0.25f, 0)); ust.size = new Vector3(0.48f, 0.1f, 0.32f); // havlu çamaşırların üstünde dursun
            Kaydet(k, "Mobilya/BahceCamasirSepeti");
        }

        /// Çamaşır ipi (2 m, ip 1,78 m): iki direk, iki ip, mandallı çamaşırlar (süs; çocuk yetişemez).
        static void BhcCamasirIpiKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color direk = new(0.55f, 0.57f, 0.58f), ip = new(0.92f, 0.90f, 0.85f);
            var k = new GameObject("BahceCamasirIpi").transform;
            foreach (float z in new[] { -1.0f, 1.0f })
            {
                Kutu(k, "Direk", new Vector3(0.045f, 1.85f, 0.045f), 0.4f, Kutu3B.Malzeme.Plastik, direk, new Vector3(0, 0.925f, z), true);
                Kutu(k, "Kol", new Vector3(0.36f, 0.035f, 0.035f), 0.4f, Kutu3B.Malzeme.Plastik, direk, new Vector3(0, 1.8f, z), true);
            }
            Carpisma(k);
            foreach (float x in new[] { -0.14f, 0.14f })
                Kutu(k, "Ip", new Vector3(0.008f, 0.008f, 2.0f), 0.4f, D, ip, new Vector3(x, 1.79f, 0), false);
            // çamaşırlar (ipe dik, x'e doğru ince): gömlek, iki çorap, küçük elbise, mendil
            void Asili(string ad, Vector3 boyut, Color renk, float z, float x = -0.14f)
            {
                Kutu(k, ad, boyut, 0.15f, D, renk, new Vector3(x, 1.79f - boyut.y * 0.5f, z), true);
                Kutu(k, ad + "Mandal", new Vector3(0.016f, 0.05f, 0.012f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.78f, 0.35f), new Vector3(x, 1.79f, z - boyut.z * 0.35f), false);
                Kutu(k, ad + "Mandal2", new Vector3(0.016f, 0.05f, 0.012f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.45f, 0.70f, 0.85f), new Vector3(x, 1.79f, z + boyut.z * 0.35f), false);
            }
            Asili("Gomlek", new Vector3(0.02f, 0.46f, 0.42f), new Color(0.98f, 0.94f, 0.85f), -0.45f);
            Asili("Corap1", new Vector3(0.02f, 0.2f, 0.07f), new Color(0.85f, 0.38f, 0.32f), -0.1f);
            Asili("Corap2", new Vector3(0.02f, 0.2f, 0.07f), new Color(0.85f, 0.38f, 0.32f), 0.0f);
            Asili("Elbise", new Vector3(0.02f, 0.4f, 0.3f), new Color(0.62f, 0.78f, 0.62f), 0.35f, 0.14f);
            Asili("Mendil", new Vector3(0.02f, 0.2f, 0.2f), new Color(0.98f, 0.85f, 0.45f), 0.72f, 0.14f);
            Kaydet(k, "Mobilya/BahceCamasirIpi");
        }

        // ---------------- eşyalar ----------------
        /// Kapı paspası (hindistancevizi lifi, 60 x 40 cm). Kapının önüne konunca oturur (kalıcı); çocuk ıslak ayaklarını siler.
        static void BhcPaspasKur()
        {
            Color lif = new(0.70f, 0.53f, 0.33f), koyu = new(0.45f, 0.32f, 0.21f);
            var k = new GameObject("BahcePaspas").transform;
            Kutu(k, "Taban", new Vector3(0.6f, 0.025f, 0.4f), 0.3f, Kutu3B.Malzeme.Duz, lif, new Vector3(0, 0.0125f, 0), true);
            Kutu(k, "KenarOn", new Vector3(0.6f, 0.028f, 0.035f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0, 0.014f, -0.183f), false);
            Kutu(k, "KenarArka", new Vector3(0.6f, 0.028f, 0.035f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0, 0.014f, 0.183f), false);
            Kutu(k, "KenarSol", new Vector3(0.035f, 0.028f, 0.4f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(-0.283f, 0.014f, 0), false);
            Kutu(k, "KenarSag", new Vector3(0.035f, 0.028f, 0.4f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0.283f, 0.014f, 0), false);
            for (int i = 0; i < 3; i++)
                Kutu(k, "Serit" + i, new Vector3(0.44f, 0.027f, 0.03f), 0.3f, Kutu3B.Malzeme.Duz, koyu * 1.15f, new Vector3(0, 0.0135f, -0.08f + i * 0.08f), false);
            var s = KucukEsya(k, "paspas", new Vector3(0, 0.0125f, 0), new Vector3(0.6f, 0.025f, 0.4f), 0.3f, 0.5f, FizikMalzemesi("Kumas", 0.05f, 0.9f), lif);
            s.izBoyu = 0.7f; s.serme = true;
            Kaydet(k, "Esya/BahcePaspas");
        }

        /// Katlanmış peştemal havlu (32 x 24 cm): krem, mavi çizgili. Gizli çözüm: ıslak çocuğa ver → kurulanır.
        static void BhcHavluKur()
        {
            Color krem = new(0.97f, 0.94f, 0.86f), mavi = new(0.40f, 0.60f, 0.80f);
            var k = new GameObject("BahceHavlu").transform;
            Kutu(k, "Kat", new Vector3(0.32f, 0.075f, 0.24f), 0.4f, Kutu3B.Malzeme.Duz, krem, new Vector3(0, 0.0375f, 0), true);
            foreach (float x in new[] { -0.1f, 0f, 0.1f })
                Kutu(k, "Cizgi", new Vector3(0.03f, 0.077f, 0.242f), 0.4f, Kutu3B.Malzeme.Duz, mavi, new Vector3(x, 0.0375f, 0), false);
            Kutu(k, "Saçak", new Vector3(0.3f, 0.01f, 0.03f), 0.3f, Kutu3B.Malzeme.Duz, krem * 0.94f, new Vector3(0, 0.006f, -0.13f), false);
            KucukEsya(k, "havlu", new Vector3(0, 0.0375f, 0), new Vector3(0.32f, 0.075f, 0.24f), 0.22f, 0.3f, FizikMalzemesi("Kumas", 0.05f, 0.9f), krem);
            Kaydet(k, "Esya/BahceHavlu");
        }

        /// Bahçe musluğunun sökülebilir kolu (T biçimli, 13 cm; gerçekte çocuk açmasın diye sökülüp saklanır).
        /// Yerel: kanat x ekseninde, sap +z'de; musluğa takılınca sap aşağı bakar.
        static void BhcMuslukKoluKur()
        {
            var k = new GameObject("BahceMuslukKolu").transform;
            // vana çarkı (ayrıntılı, 2026-12-15): tırtıklı dış halka, dört kol, metal göbek + somun, kare mil (musluğa geçen yer)
            Halka(k, "Cark", 0.05f, 0.009f, 360f, BhcKolRengi, new Vector3(0, 0.011f, 0), new Vector3(90, 0, 0), true);
            for (int i = 0; i < 12; i++) { float a = i * 30f * Mathf.Deg2Rad; Kutu(k, "Tirtik", new Vector3(0.012f, 0.02f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, BhcKolRengi * 0.9f, new Vector3(Mathf.Cos(a) * 0.055f, 0.011f, Mathf.Sin(a) * 0.055f)); }
            for (int i = 0; i < 4; i++) { var kol = Kutu(k, "Kol" + i, new Vector3(0.1f, 0.01f, 0.012f), 0.45f, Kutu3B.Malzeme.Plastik, BhcKolRengi, new Vector3(0, 0.011f, 0), false); kol.transform.localEulerAngles = new Vector3(0, 45f + i * 90f, 0); }
            Kutu(k, "Gobek", new Vector3(0.032f, 0.026f, 0.032f), 0.5f, Kutu3B.Malzeme.Plastik, BhcMetal, new Vector3(0, 0.013f, 0), false);
            Kutu(k, "Somun", new Vector3(0.016f, 0.008f, 0.016f), 0.3f, Kutu3B.Malzeme.Plastik, BhcMetal * 0.8f, new Vector3(0, 0.028f, 0), false);
            // sap ve yuva çarkın ORTASINDAN aşağı iner (2026-12-16 mobil test: sap kenardaydı, musluğa yamuk oturuyordu);
            // takılınca çark musluğun üstünde yatay durur, sapı mile geçer, kendi ekseni (yukarı) etrafında döner
            Kutu(k, "Sap", new Vector3(0.016f, 0.024f, 0.016f), 0.25f, Kutu3B.Malzeme.Plastik, BhcMetal, new Vector3(0, -0.012f, 0), false);
            Kutu(k, "Yuva", new Vector3(0.022f, 0.014f, 0.022f), 0.3f, Kutu3B.Malzeme.Plastik, BhcMetal * 0.85f, new Vector3(0, -0.03f, 0), false);
            KucukEsya(k, "muslukKolu", new Vector3(0, -0.006f, 0), new Vector3(0.13f, 0.05f, 0.13f), 0.1f, 0.08f, FizikMalzemesi("Metal", 0.2f, 0.5f), BhcKolRengi);
            Kaydet(k, "Esya/BahceMuslukKolu");
        }

        /// Toprak saksıda sardunya (17 cm saksı, bitkiyle ~32 cm). Kırılgan; başta yerinde sabit (altına bir şey saklanabilir).
        static void BhcSaksiKur(string ad, Color cicek)
        {
            var k = new GameObject(ad).transform;
            BhcCanak(k, "Saksi", new[] { new Vector2(0, 0), new Vector2(0.072f, 0), new Vector2(0.092f, 0.15f), new Vector2(0.102f, 0.152f), new Vector2(0.102f, 0.172f), new Vector2(0.09f, 0.174f), new Vector2(0.086f, 0.16f) }, BhcSaksiRengi, Vector3.zero);
            BhcCanak(k, "Toprak", new[] { new Vector2(0, 0.15f), new Vector2(0.088f, 0.15f), new Vector2(0.084f, 0.162f), new Vector2(0.04f, 0.168f), new Vector2(0, 0.17f) }, BhcToprak, Vector3.zero, false);
            Color yaprak = new(0.36f, 0.58f, 0.32f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 72f * Mathf.Deg2Rad;
                BhcDon(Kutu(k, "Yaprak" + i, new Vector3(0.085f, 0.03f, 0.075f), 0.5f, Kutu3B.Malzeme.Duz, yaprak * (0.95f + 0.03f * (i % 2)), new Vector3(Mathf.Cos(a) * 0.06f, 0.2f + (i % 2) * 0.02f, Mathf.Sin(a) * 0.06f), true), new Vector3(0, -i * 72f, 15f));
            }
            for (int i = 0; i < 3; i++)
            {
                float a = (i * 120f + 30f) * Mathf.Deg2Rad;
                Kutu(k, "CicekSap" + i, new Vector3(0.01f, 0.08f, 0.01f), 0.5f, Kutu3B.Malzeme.Duz, yaprak, new Vector3(Mathf.Cos(a) * 0.035f, 0.25f, Mathf.Sin(a) * 0.035f), false);
                Kutu(k, "Cicek" + i, new Vector3(0.07f, 0.055f, 0.07f), 0.5f, Kutu3B.Malzeme.Plastik, cicek, new Vector3(Mathf.Cos(a) * 0.035f, 0.3f, Mathf.Sin(a) * 0.035f), true);
            }
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.16f, 0); col.size = new Vector3(0.19f, 0.32f, 0.19f);
            col.sharedMaterial = FizikMalzemesi("Seramik", 0.08f, 0.6f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.16f, 0); tut.radius = 0.2f;
            Govde(k, 0.9f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "saksi"; s.kirilgan = true; s.yerindeSabit = true;
            s.yaricap = 0.1f; s.boy = 0.32f; s.izBoyu = 0.3f; s.kaldirma = 0.05f; s.parcaRengi = BhcSaksiRengi;
            Kaydet(k, "Esya/" + ad);
        }

        /// Plaj topu (26 cm): hafif, sektirilir (çözümü değiştirmez).
        static void BhcTopKur()
        {
            var k = new GameObject("BahceTopu").transform;
            // plaj topu (ayrıntılı, 2026-12-15): altı renkli dilim, kutuplarda beyaz göbek, şişirme ağzı
            Color[] dr = { new(0.90f, 0.36f, 0.32f), new(0.98f, 0.96f, 0.90f), new(0.98f, 0.80f, 0.33f), new(0.36f, 0.58f, 0.82f), new(0.98f, 0.96f, 0.90f), new(0.45f, 0.70f, 0.42f) };
            var topK = Bos("Top", k, new Vector3(0, 0.13f, 0), k.gameObject.layer); topK.localEulerAngles = new Vector3(0, 0, 18f);
            for (int i = 0; i < 6; i++) KureDilimi(topK, "Dilim" + i, 0.13f, i * 60f, i * 60f + 60f, dr[i], Vector3.zero);
            Kutu(topK, "GobekUst", new Vector3(0.05f, 0.016f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, dr[1], new Vector3(0, 0.127f, 0));
            Kutu(topK, "GobekAlt", new Vector3(0.05f, 0.016f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, dr[1], new Vector3(0, -0.127f, 0));
            var agiz = Kutu(topK, "SisirmeAgzi", new Vector3(0.012f, 0.018f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, dr[1] * 0.92f, new Vector3(0.0645f, 0.109f, 0.02f)); agiz.transform.localEulerAngles = new Vector3(0, 0, -30f);
            var col = k.gameObject.AddComponent<SphereCollider>(); col.center = new Vector3(0, 0.13f, 0); col.radius = 0.13f;
            col.sharedMaterial = FizikMalzemesi("BahceTopu", 0.7f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = col.center; tut.radius = 0.2f;
            var rb = Govde(k, 0.15f); rb.angularDamping = 0.25f;
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "top"; s.yaricap = 0.13f; s.boy = 0.26f; s.izBoyu = 0.32f; s.kaldirma = 0.06f;
            s.hoplama = 3.2f; s.parcaRengi = new Color(0.90f, 0.36f, 0.32f);
            Kaydet(k, "Oyuncak/BahceTopu");
        }

        /// Oyuncak kova (19 cm, kulplu) — kum havuzunda; çözümü değiştirmez.
        static void BhcKovaKur()
        {
            var k = new GameObject("BahceKova").transform;
            Color renk = new(0.95f, 0.72f, 0.28f);
            KovaGorunum(k, renk, new Color(0.38f, 0.60f, 0.85f)); // ayrıntılı (2026-12-15)
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.093f, 0); col.size = new Vector3(0.2f, 0.186f, 0.2f);
            col.sharedMaterial = FizikMalzemesi("Plastik", 0.35f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = col.center; tut.radius = 0.17f;
            Govde(k, 0.2f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "kova"; s.yaricap = 0.11f; s.boy = 0.26f; s.izBoyu = 0.28f; s.kaldirma = 0.05f; s.parcaRengi = renk;
            Kaydet(k, "Oyuncak/BahceKova");
        }

        /// Oyuncak kürek (33 cm) — kum havuzunda; çözümü değiştirmez.
        static void BhcKurekKur()
        {
            var k = new GameObject("BahceKurek").transform;
            Color sap = new(0.85f, 0.35f, 0.32f), agiz = new(0.38f, 0.60f, 0.85f);
            ModelEkle(k, "Kurek", new Vector3(0, 0, -0.01f), 0f, 1f, MP("Sap", sap), MP("Tutamak", sap), MP("Boyun", agiz), MP("Agiz", agiz));
            KucukEsya(k, "kurek", new Vector3(0, 0.013f, -0.03f), new Vector3(0.1f, 0.026f, 0.33f), 0.13f, 0.08f, FizikMalzemesi("Plastik", 0.35f, 0.5f), agiz);
            Kaydet(k, "Oyuncak/BahceKurek");
        }

        // ---------------- Seviye 7: bahçe ----------------
        /// Seviye 7 (Bahçe, sıralı, 2 adım): çocuk çamur birikintisinden çıktı, çamurlu ayaklarla eve (holdeki halıya) gidiyor.
        /// Kural: çamurlu ya da ıslak ayakla içeri giren çocuk halıyı kirletir; çamur önce su ile akar, ıslak ayak paspasla kurur.
        /// 1) Musluğun kolu sökük (çocuk açmasın diye): denizlikteki sol saksının altında. Kolu musluğa tak → su açılır,
        ///    fıskiye döner, çocuk suya koşar, zıplar, çamuru akar ("oynadi").
        /// 2) Islak ayakla eve koşar (ağır çekim): paspası kapının önüne (ya da ayağının dibine) koy → paspasta ayağını siler, başarı.
        /// Yanlış: paspas önce (çamurla üstüne atlar, kızak olur: hemen), kapıyı kapatmak (kol tam boyunda: açar), çamurlu çocuğa havlu
        /// (hemen), geç kalmak. Gizli: ıslak çocuğa sepetteki havluyu ver → kurulanır, havluya sarılır.
        static void Seviye07(BolumVerisi b)
        {
            var ev = Sprite_("Simgeler/ev"); var kalp = Sprite_("Simgeler/kalp");
            Color camurNiyet = new(0.58f, 0.40f, 0.26f), suNiyet = new(0.36f, 0.62f, 0.85f);
            b.tur = BolumTuru.Sirali;
            // yeniden tasarım (2026-12-14, Seviye 9 · Bahçe A · bahar): çocuk temiz başlar, gözü çamur birikintisinde. Doğru: ona daha
            // eğlenceli bir su ver (musluk kolu sepette havlunun altında → fıskiye), sonra ıslak ayaklara paspas ya da havlu
            b.odaDurumu = "temiz";
            b.gorev = new Metin("sv9.gorev", "Gözü çamur birikintisinde: hop, sonra doğruca halıya!");
            b.gorevSimge = ev;
            b.bitisYazisi = new Metin("bitis.bahce", "Halı tertemiz kaldı!");
            b.oda = Prefab("Oda/Bahce");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3"); b.odaSiniri = BhcSinir;
            b.cocukElinde = null;
            b.yerlesimler = new[]
            {
                // bank (sağ çitin dibinde) ve üstünde kuruyan paspas
                new Yerlesim { prefab = Prefab("Mobilya/BahceBanki"), konum = new Vector3(2.15f, 0, 1.05f), aci = 90 },
                // paspas bankın üstünde enine (mobil test 3, 2026-12-22, kullanıcı: "paspas 90° döndürülsün"): yuvaya konunca ilk
                // açısıyla oturur; 90°'de kapının önünde kapıya dik duruyordu, 0°'de uzun kenarı kapı boyunca
                new Yerlesim { prefab = Prefab("Esya/BahcePaspas"), konum = new Vector3(2.12f, 0.465f, 1.05f), aci = 0 },
                // çamaşır ipi ve sepet; sepetin üstünde katlanmış havlu (gizli çözüm)
                new Yerlesim { prefab = Prefab("Mobilya/BahceCamasirIpi"), konum = new Vector3(2.2f, 0, -0.85f) },
                new Yerlesim { prefab = Prefab("Mobilya/BahceCamasirSepeti"), konum = new Vector3(1.6f, 0, -0.45f), aci = -15 },
                // musluk kolu sepetin içinde, havlunun altında (yeniden tasarım 2026-12-14)
                // mobil test 2 (2026-12-21): vana çamaşırların içinde doğup sepetin dibine düşüyor, havlu kalkınca da görünmüyordu
                // (model çamaşırları 0,29 m'ye dek dolu); vana çamaşırların üstünde, havlu onun üstünde
                new Yerlesim { prefab = Prefab("Esya/BahceMuslukKolu"), konum = new Vector3(1.6f, 0.34f, -0.45f), aci = 20 },
                new Yerlesim { prefab = Prefab("Esya/BahceHavlu"), konum = new Vector3(1.6f, 0.38f, -0.45f), aci = -15 },
                // kum havuzu, kova, kürek, top: çözümü değiştirmeyen oyuncaklar
                new Yerlesim { prefab = Prefab("Mobilya/BahceKumHavuzu"), konum = new Vector3(0.75f, 0, -1.65f) },
                // kova ve kürek kumun tümseklerinin üstünde (kum artık modelin ağından çarpışır; eskiden 0,115'te kuma gömülüydü)
                new Yerlesim { prefab = Prefab("Oyuncak/BahceKova"), konum = new Vector3(0.48f, 0.23f, -1.55f) },
                new Yerlesim { prefab = Prefab("Oyuncak/BahceKurek"), konum = new Vector3(0.98f, 0.2f, -1.8f), aci = 35 },
                new Yerlesim { prefab = Prefab("Oyuncak/BahceTopu"), konum = new Vector3(-0.8f, 0.005f, 0.62f) },
                // pencere denizliğinde iki saksı (süs)
                new Yerlesim { prefab = Prefab("Esya/BahceSaksi1"), kimlik = "saksi1", konum = new Vector3(1.08f, BhcDenizlikUst + 0.002f, 2.37f), aci = 20 },
                new Yerlesim { prefab = Prefab("Esya/BahceSaksi2"), kimlik = "saksi2", konum = new Vector3(1.62f, BhcDenizlikUst + 0.002f, 2.37f), aci = -30 },
            };
            b.cocukYeri = new Vector3(0.4f, 0f, 0.3f); b.cocukAci = 225f;
            b.ilkDurum = "camur";

            // ortak hamleler
            Gecis KapiKapandi(string kaza) => new Gecis { olay = OlayTuru.Dokunuldu, esya = "kapi", yer = "kapali", sonuc = Sonuc.Kaza, kaza = kaza };
            Gecis Havlu() => new Gecis { olay = OlayTuru.Konuldu, esya = "havlu", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true }
                .BitisIle("sv9.bitis.havlu", "Havluya sarındı, kurulandı: halı tertemiz, çocuk sıcacık!");

            b.durumlar = new[]
            {
                new Durum
                {
                    // çamura koşar: yetişirse zıplar, çamurlanır, eve koşar, halıya (kaza "camur")
                    kimlik = "camur", niyetSimge = ev, niyetRenk = camurNiyet, hedef = "camurBirikintisi", yaklasma = 0.3f, kosar = true, hizCarpani = 0.7f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "camur",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Dokunuldu, esya = "musluk", yer = "acik", sonuc = Sonuc.SonrakiDurum, sonraki = "su" },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "paspas", yer = "kapiOnu", erken = true },
                        KapiKapandi("kapiCamur"),
                    },
                    istek = new[] { "su" },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("muslukKolu", "muslukYeri", new Metin("sv9.ipucu.kol", "Çamaşır sepetindeki havlunun altında musluk kolu var: musluğa tak.")),
                        new IpucuAdim("musluk", null, new Metin("sv9.ipucu.cevir", "Musluğa dokun, çarkı sola çevir: su açılsın!")),
                    },
                },
                new Durum
                {
                    // su oyunu: fıskiyeye koşar, zıplar; çamur akar (BahceSuyu "oynadi" yayınlar)
                    planYazisi = new Metin("plan.bahceSu", "Fıskiyeyi gördü: su oyununa koşuyor!"), kimlik = "su", niyetSimge = kalp, niyetRenk = suNiyet, hedef = "fiskiye", yaklasma = 0.4f, kosar = true, varinca = Varis.Bekle,
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Dokunuldu, esya = "fiskiye", yer = "oynadi", sonuc = Sonuc.SonrakiDurum, sonraki = "islak" },
                        Havlu(), KapiKapandi("kapiIslak"),
                    },
                    ipucuEsya = "paspas", ipucuYer = "kapiOnu", ipucuYazisi = new Metin("ipucu.paspas", "Paspası kapının önüne koy."),
                },
                new Durum
                {
                    // ıslak ayakla eve koşar (üşüdü): 20 sn ağır çekim; paspas kapının önünde zaten varsa hemen siler
                    planYazisi = new Metin("plan.bahceIslak", "Üşüdü: ıslak ayaklarla eve koşuyor!"), kimlik = "islak", niyetSimge = ev, niyetRenk = suNiyet, hedef = "kapi", yaklasma = 0.45f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "islakHali",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Konuldu, esya = "paspas", yer = "kapiOnu", sonuc = Sonuc.SonrakiDurum, sonraki = "silin" },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "paspas", yer = "cocuk", sonuc = Sonuc.SonrakiDurum, sonraki = "silin" },
                        Havlu(), KapiKapandi("kapiIslak"),
                    },
                    ipucuEsya = "paspas", ipucuYer = "kapiOnu", ipucuYazisi = new Metin("ipucu.paspas", "Paspası kapının önüne koy."),
                },
                new Durum
                {
                    // paspasa basar, ayaklarını siler: başarı
                    planYazisi = new Metin("plan.bahceSilin", "Paspası gördü: ayaklarını silecek!"), kimlik = "silin", niyetSimge = kalp, niyetRenk = suNiyet, hedef = "paspas", yaklasma = 0.12f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "camur", yazi = new Metin("sv9.kaza.camur", "Hop! Çamura daldı, sonra doğruca içeri: halı benek benek oldu!"), nereye = "evHalisi", yaklasma = 0.15f, once = "camurBirikintisi" },
                new Kaza { kimlik = "camurHali", yazi = new Metin("kaza.bahce.camurHali", "Çamurlu ayaklar halıya bastı: halı benek benek oldu!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kizak", yazi = new Metin("kaza.bahce.kizak", "Yeni paspas! Çocuk çamurlu ayaklarla üstüne atladı, paspas kızak oldu: vınn, halıya!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "havluCamur", yazi = new Metin("kaza.bahce.havluCamur", "Bembeyaz havlu çamur rengi oldu, ayaklar hâlâ çamurlu: halıya!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kapiCamur", yazi = new Metin("kaza.bahce.kapiCamur", "Kapı kolu tam boyuna göre: açtı, çamurla içeri daldı!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kapiIslak", yazi = new Metin("kaza.bahce.kapiIslak", "Kapı kolu tam boyuna göre: açtı, sırılsıklam içeri daldı!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "islakHali", yazi = new Metin("kaza.bahce.islakHali", "Şıpır şıpır! Halıda küçük bir göl oldu."), nereye = "evHalisi", yaklasma = 0.15f },
            };
        }
    }
}
