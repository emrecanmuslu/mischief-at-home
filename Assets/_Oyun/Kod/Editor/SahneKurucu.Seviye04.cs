using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Seviye 4 — Koridor (2026-12-13): çocuk annesinin rujunu bulmuş, koridorun bembeyaz duvarına resim yapmaya gidiyor.
    /// Kural: çocuk çizecek; çizdiği yer kâğıt değilse duvar boyanır. Doğru (iki adım, sıra önemli): konsolun alt çekmecesindeki
    /// resim defterini duvara, çocuğun çizeceği yere as → çocuk kâğıda yönelir; sonra sırt çantasındaki boya kalemlerini çocuğa ver
    /// → ruju bırakır, kalemleri alır. Yanlış: kâğıt asılmadan kalemi vermek (iki elle duvara: rengârenk), annenin el çantasını vermek
    /// (pudra bulutu), ev anahtarını vermek (dış kapıya koşar). Gizli (taklit güdüsü): ayakkabılığın üstündeki ayakkabı kutusunda
    /// annenin kırmızı topukluları → çocuğa ver, ruju bırakıp topuklulara sarılır ("annem gibi").
    /// Oda 2,4 x 5,6 m (dar, uzun); kamera ön-sol tavan köşesinde, koridor boyunca bakar. Duvar öğeleri yalnız sağ ve arka duvarda.
    /// Tasarım: Tasarim/Seviyeler/Seviye04_Koridor.md. Bu dosyadaki yardımcıların hepsi S04 ön eklidir (partial sınıfta çakışmasın).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Vector4 S04Sinir = new(-1.2f, 1.2f, -2.8f, 2.8f);
        static readonly Color S04RujRengi = new(0.78f, 0.20f, 0.26f), S04Kirmizi = new(0.74f, 0.24f, 0.24f), S04Sari = new(1f, 0.84f, 0.42f);
        static readonly Color S04Ceviz = new(0.62f, 0.42f, 0.28f), S04Koyu = new(0.50f, 0.33f, 0.22f);

        /// Seviye 4 prefabları: oda (Oda/Koridor), mobilya (Mobilya/KrdAyakkabilik, KrdPortmanto, KrdKonsol) ve eşyalar (Esya/Krd*; Krd ön eki: başka bölümlerin prefablarıyla çakışmasın).
        static void Seviye04Prefablari()
        {
            S04KoridorKur(); S04AyakkabilikKur(); S04PortmantoKur(); S04KonsolKur();
            S04RujKur(); S04BoyaKalemiKur(); S04ResimDefteriKur(); S04SirtCantasiKur();
            S04AyakkabiKutusuKur(); S04TopukluKur(); S04ElCantasiKur(); S04TerlikKur();
        }

        // ---------------- oda ----------------
        /// Koridor: 2,4 x 5,6 m, tavan 2,7 m. Sağ duvar (+x): ayakkabılık, portmanto, çizim yeri, konsol + ayna. Arka duvar (+z): dış kapı,
        /// interkom, ışık düğmesi. Sol ve ön duvar (kameranın duvarları) boş. Çizim yeri: duvar yuvası "cizimYeri" (yalnız resim defteri;
        /// asılınca kalıcı) ve kazada çizgilerin belirdiği "karalama".
        static void S04KoridorKur()
        {
            Color zemin = new(0.74f, 0.55f, 0.38f), duvarA = new(0.93f, 0.85f, 0.70f), duvarB = new(0.88f, 0.79f, 0.64f);
            var oda = new GameObject("Koridor").transform;
            Kutu(oda, "Zemin", new Vector3(2.4f, 0.3f, 5.6f), 0.02f, KM.Duz, zemin, new Vector3(0, -0.15f, 0), true);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, 2.7f, 5.9f), 0.02f, KM.Duz, duvarA, new Vector3(1.35f, 1.35f, 0.15f), true);
            // arka duvar: dış kapının boşluğunu KapiTak açar (aralık kapıdan merdiven sahanlığı görünür); parçaların hepsi "DuvarArka" (tema boyar)
            Kutu(oda, "DuvarArka", new Vector3(2.4f, 2.7f, 0.3f), 0.02f, KM.Duz, duvarB, new Vector3(0f, 1.35f, 2.95f), true);
            // kameranın köşesindeki iki duvar ve tavan gölge vermez
            Kutu(oda, "DuvarSol", new Vector3(0.3f, 2.7f, 5.9f), 0.02f, KM.Duz, duvarB, new Vector3(-1.35f, 1.35f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(2.4f, 2.7f, 0.3f), 0.02f, KM.Duz, duvarA, new Vector3(0f, 1.35f, -2.95f), false);
            Kutu(oda, "Tavan", new Vector3(3.0f, 0.2f, 6.2f), 0.02f, KM.Duz, new Color(0.97f, 0.95f, 0.90f), new Vector3(0f, 2.8f, 0f), false);
            // süpürgelik: sağ duvar boyunca; arka duvarda kapının iki yanında (kapının içinden geçmez)
            Kutu(oda, "Supurgelik", new Vector3(0.04f, 0.09f, 5.6f), 0.05f, KM.Duz, S04Koyu, new Vector3(1.18f, 0.045f, 0f), true);
            Kutu(oda, "SupurgelikArkaSol", new Vector3(0.755f, 0.09f, 0.04f), 0.05f, KM.Duz, S04Koyu, new Vector3(-0.8225f, 0.045f, 2.78f), true);
            Kutu(oda, "SupurgelikArkaSag", new Vector3(0.555f, 0.09f, 0.04f), 0.05f, KM.Duz, S04Koyu, new Vector3(0.9225f, 0.045f, 2.78f), true);

            // dış kapı (arka duvar, koridorun sonu; mobil test 3: gerçek kapı modeli, duvarda boşluk). Evin dış kapısı İÇERİ açılır
            // (kullanıcı kuralı): kanat menteşede (sol), KapiKanadi pozitif açıyla odaya doğru aralar/açar; pano, kol, dürbün kanatla döner
            Color kapi = new(0.56f, 0.34f, 0.22f);
            KapiTak(oda, "Kapi_Dis_095", 'A', 0.1f, false, kapi, out var kanat);
            if (kanat != null) { var kk = kanat.gameObject.AddComponent<KapiKanadi>(); kk.kimlik = "kapiKanadi"; kk.aralik = 24f; kk.acik = 82f; kk.genislik = 0.95f; }
            // yolluk (çok ince: çocuk ve eşyalar üstünden geçer). Kapı önündeki düz kahverengi paspas kaldırıldı (mobil test 3, S13)
            Color yolluk = new(0.36f, 0.50f, 0.54f), serit = new(0.86f, 0.72f, 0.48f);
            Kutu(oda, "Yolluk", new Vector3(0.8f, 0.012f, 3.6f), 0.3f, KM.Duz, yolluk, new Vector3(-0.05f, 0.006f, -0.4f), true);
            Carpisma(oda); // buraya kadar her parça çarpışır; aşağıdakiler süs (çarpışmasız)

            Kutu(oda, "SeritSol", new Vector3(0.04f, 0.004f, 3.4f), 0.3f, KM.Duz, serit, new Vector3(-0.37f, 0.013f, -0.4f));
            Kutu(oda, "SeritSag", new Vector3(0.04f, 0.004f, 3.4f), 0.3f, KM.Duz, serit, new Vector3(0.27f, 0.013f, -0.4f));
            for (int i = 0; i < 9; i++)
                foreach (float z in new[] { -2.235f, 1.435f })
                    Kutu(oda, "Puskul", new Vector3(0.022f, 0.006f, 0.07f), 0.4f, KM.Duz, serit, new Vector3(-0.41f + i * 0.09f, 0.004f, z));
            // kapının dışı: loş merdiven sahanlığı (taş zemin, karşı duvar, inen basamaklar, demir korkuluk); yalnız kapı aralanınca görünür
            Color sahanlik = new(0.46f, 0.43f, 0.40f), karsi = new(0.52f, 0.47f, 0.42f), demir = new(0.22f, 0.20f, 0.19f);
            Kutu(oda, "SahanlikZemin", new Vector3(1.6f, 0.3f, 1.3f), 0.05f, KM.Duz, sahanlik, new Vector3(0.1f, -0.15f, 3.75f), false);
            Kutu(oda, "SahanlikDuvar", new Vector3(1.8f, 2.8f, 0.2f), 0.05f, KM.Duz, karsi, new Vector3(0.1f, 1.3f, 4.45f), false);
            Kutu(oda, "SahanlikYan", new Vector3(0.2f, 2.8f, 1.4f), 0.05f, KM.Duz, karsi * 0.9f, new Vector3(-0.75f, 1.3f, 3.75f), false);
            for (int i = 0; i < 4; i++)
                Kutu(oda, "SahanlikBasamak", new Vector3(0.7f, 0.16f, 0.28f), 0.1f, KM.Duz, sahanlik * (0.92f - i * 0.06f), new Vector3(0.62f, -0.08f - i * 0.16f, 3.35f + i * 0.28f), false);
            Kutu(oda, "SahanlikKorkuluk", new Vector3(0.04f, 0.04f, 1.2f), 0.4f, KM.Plastik, demir, new Vector3(0.25f, 0.9f, 3.75f), false).transform.localEulerAngles = new Vector3(-20f, 0, 0);
            for (int i = 0; i < 4; i++)
                Kutu(oda, "SahanlikDikme", new Vector3(0.025f, 0.9f - i * 0.1f, 0.025f), 0.4f, KM.Plastik, demir, new Vector3(0.25f, 0.45f - i * 0.12f, 3.3f + i * 0.3f), false);
            // interkom (kapının sağı) ve ışık düğmesi (kapının solu): süs
            Kutu(oda, "Interkom", new Vector3(0.11f, 0.2f, 0.04f), 0.3f, KM.Plastik, new Color(0.93f, 0.90f, 0.83f), new Vector3(0.95f, 1.45f, 2.78f));
            Kutu(oda, "InterkomAhize", new Vector3(0.05f, 0.16f, 0.03f), 0.5f, KM.Plastik, new Color(0.80f, 0.76f, 0.68f), new Vector3(0.93f, 1.45f, 2.75f));
            Kutu(oda, "InterkomDugme", new Vector3(0.022f, 0.022f, 0.012f), 0.5f, KM.Plastik, S04Kirmizi, new Vector3(0.982f, 1.39f, 2.756f));
            Kutu(oda, "IsikDugmesi", new Vector3(0.08f, 0.12f, 0.02f), 0.3f, KM.Plastik, new Color(0.96f, 0.95f, 0.91f), new Vector3(-0.62f, 1.1f, 2.79f));
            Kutu(oda, "IsikDugmesiTus", new Vector3(0.035f, 0.05f, 0.012f), 0.4f, KM.Plastik, new Color(0.90f, 0.88f, 0.83f), new Vector3(-0.62f, 1.1f, 2.775f));
            // ayna (konsolun üstünde, sağ duvar): çerçeve + cam + iki parıltı çizgisi
            Kutu(oda, "AynaCerceve", new Vector3(0.035f, 0.8f, 0.58f), 0.3f, KM.Duz, S04Ceviz, new Vector3(1.18f, 1.6f, 1.75f));
            Kutu(oda, "AynaCam", new Vector3(0.012f, 0.7f, 0.48f), 0.1f, KM.Plastik, new Color(0.78f, 0.86f, 0.88f), new Vector3(1.158f, 1.6f, 1.75f));
            for (int i = 0; i < 2; i++)
                Kutu(oda, "AynaParlama", new Vector3(0.004f, 0.3f - i * 0.12f, 0.025f), 0.5f, KM.Plastik, new Color(0.96f, 0.98f, 0.98f), new Vector3(1.15f, 1.68f - i * 0.05f, 1.62f + i * 0.07f)).transform.localEulerAngles = new Vector3(35f, 0, 0);

            // çocuğun kaçarken koştuğu dış kapı noktası (anahtar kazası)
            // (mobil test 3) durak kanadın yaklaşma noktası: kol tarafında, içeri açılan kanadın yayının dışında
            var dkn = Bos("DisKapiNoktasi", oda, new Vector3(0.1f, 1.0f, 2.7f), 0).gameObject.AddComponent<KapiNoktasi>(); dkn.kimlik = "disKapi";
            if (kanat != null) dkn.kanat = kanat.GetComponent<KapiKanadi>();

            // çizim yeri (sağ duvar, portmanto ile konsol arası, çocuk boyunda 0,62 m): resim defteri buraya asılır.
            // Defter düz yatan bir eşyadır (yerel +y yüzü, +z spirali): yuva onu duvara dik çevirir (yüzü odaya, spiral yukarı).
            var cy = Ekle<Yuva>(oda, "CizimYeri", new Vector3(1.19f, 0.62f, 0.75f));
            cy.transform.localRotation = Quaternion.LookRotation(Vector3.up, Vector3.left);
            cy.kimlik = "cizimYeri"; cy.duvar = true; cy.kalici = true; cy.yaricap = 0.45f; cy.kabul = new[] { "defter" };
            // ipucu işareti: kâğıdın asılacağı yerde sarı çerçeve (duvar düzleminde)
            var isaret = Bos("Isaret", oda, new Vector3(1.183f, 0.62f, 0.75f), 0);
            Kutu(isaret, "IsaretSol", new Vector3(0.008f, 0.52f, 0.024f), 0.3f, KM.Plastik, S04Sari, new Vector3(0, 0, -0.19f));
            Kutu(isaret, "IsaretSag", new Vector3(0.008f, 0.52f, 0.024f), 0.3f, KM.Plastik, S04Sari, new Vector3(0, 0, 0.19f));
            Kutu(isaret, "IsaretUst", new Vector3(0.008f, 0.024f, 0.404f), 0.3f, KM.Plastik, S04Sari, new Vector3(0, 0.25f, 0));
            Kutu(isaret, "IsaretAlt", new Vector3(0.008f, 0.024f, 0.404f), 0.3f, KM.Plastik, S04Sari, new Vector3(0, -0.25f, 0));
            cy.isaret = isaret;

            // karalama: kazada çocuk buraya koşar, çizgiler tek tek belirir (ruj kırmızı; kalem verildiyse renkli de)
            var kr = Bos("Karalama", oda, new Vector3(1.2f, 0.62f, 0.75f), 0);
            kr.localRotation = Quaternion.LookRotation(Vector3.right, Vector3.up); // yerel z duvarın içine, x duvar boyunca, y yukarı
            var kar = kr.gameObject.AddComponent<Karalama>(); kar.kimlik = "karalama"; kar.kagitYuvasi = cy; kar.rujRengi = S04RujRengi;
            var cizKok = Bos("Cizgiler", kr, new Vector3(0, 0, -0.006f), 0); kar.kok = cizKok;
            kar.cizgiler = S04RujResmi(cizKok);
            kar.renkliCizgiler = S04RenkliResim(cizKok);

            var yer = Ekle<Yuva>(oda, "Yer", Vector3.zero); yer.kimlik = "yer"; yer.serbest = true; yer.alan = new Vector2(1.2f, 2.8f);
            Kaydet(oda, "Oda/Koridor");
        }

        /// Duvar düzleminde bir çizgi (a → b, metre; x duvar boyunca, y yukarı). Kök ucunda durur, yerel x'te uzar; başta gizli.
        static Transform S04Cizgi(Transform kok, Vector2 a, Vector2 b, float kalin, Color renk, float on = 0f)
        {
            var d = b - a; float uz = d.magnitude;
            var p = Bos("Cizgi", kok, new Vector3(a.x, a.y, -on), 0);
            p.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            Kutu(p, "Iz", new Vector3(uz + kalin, kalin, 0.005f), 0.5f, KM.Duz, renk, new Vector3(uz * 0.5f, 0, 0));
            p.gameObject.SetActive(false);
            return p;
        }

        /// Ruj resmi: güneş (altıgen + ışınlar) ve çöp adam. Çizim sırası listedeki sıradır.
        static Transform[] S04RujResmi(Transform kok)
        {
            var l = new System.Collections.Generic.List<Transform>();
            const float k = 0.012f;
            var gm = new Vector2(-0.07f, 0.11f);
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * 60f * Mathf.Deg2Rad, a1 = (i + 1) * 60f * Mathf.Deg2Rad;
                l.Add(S04Cizgi(kok, gm + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * 0.05f, gm + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * 0.05f, k, S04RujRengi));
            }
            for (int i = 0; i < 6; i++)
            {
                float a = (30f + i * 60f) * Mathf.Deg2Rad; var y = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                l.Add(S04Cizgi(kok, gm + y * 0.07f, gm + y * 0.1f, k, S04RujRengi));
            }
            var bm = new Vector2(0.08f, 0.04f);
            for (int i = 0; i < 5; i++)
            {
                float a0 = (90f + i * 72f) * Mathf.Deg2Rad, a1 = (90f + (i + 1) * 72f) * Mathf.Deg2Rad;
                l.Add(S04Cizgi(kok, bm + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * 0.03f, bm + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * 0.03f, k, S04RujRengi));
            }
            l.Add(S04Cizgi(kok, new Vector2(0.08f, 0.01f), new Vector2(0.08f, -0.09f), k, S04RujRengi));
            l.Add(S04Cizgi(kok, new Vector2(0.03f, -0.03f), new Vector2(0.13f, -0.03f), k, S04RujRengi));
            l.Add(S04Cizgi(kok, new Vector2(0.08f, -0.09f), new Vector2(0.045f, -0.17f), k, S04RujRengi));
            l.Add(S04Cizgi(kok, new Vector2(0.08f, -0.09f), new Vector2(0.115f, -0.17f), k, S04RujRengi));
            return l.ToArray();
        }

        /// Boya kalemi resmi: üç renkli gökkuşağı yayı (ruj çizgilerinin biraz önünde: üst üste binince titremesin).
        static Transform[] S04RenkliResim(Transform kok)
        {
            var l = new System.Collections.Generic.List<Transform>();
            var renkler = new[] { new Color(0.35f, 0.52f, 0.78f), new Color(0.45f, 0.66f, 0.40f), new Color(0.93f, 0.76f, 0.32f) };
            var m = new Vector2(-0.04f, -0.2f);
            for (int r = 0; r < 3; r++)
            {
                float yc = 0.12f - r * 0.02f;
                for (int i = 0; i < 4; i++)
                {
                    float a0 = (15f + i * 37.5f) * Mathf.Deg2Rad, a1 = (15f + (i + 1) * 37.5f) * Mathf.Deg2Rad;
                    l.Add(S04Cizgi(kok, m + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * yc, m + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * yc, 0.01f, renkler[r], 0.003f));
                }
            }
            return l.ToArray();
        }

        // ---------------- mobilya ----------------
        /// Açık raflı ayakkabılık (80 x 55 x 32 cm; önü -z). Raflarda süs ayakkabılar; üstü 0,55 m (ayakkabı kutusu durur).
        static void S04AyakkabilikKur()
        {
            const float w = 0.8f, h = 0.55f, d = 0.32f;
            var k = new GameObject("Ayakkabilik").transform;
            Govde(k, w, h, d, S04Ceviz, 0.29f);
            Carpisma(k);
            // süs ayakkabılar (çarpışmasız): altta babanın kahverengi ayakkabıları ve çocuğun spor ayakkabıları, rafta annenin babetleri ve çocuğun çizmeleri
            S04Cift(k, new Vector3(-0.19f, 0.06f, -0.02f), 0.26f, 0.09f, 0.07f, new Color(0.45f, 0.30f, 0.20f), new Color(0.25f, 0.18f, 0.14f));
            S04Cift(k, new Vector3(0.17f, 0.06f, -0.04f), 0.17f, 0.065f, 0.06f, new Color(0.92f, 0.74f, 0.32f), new Color(0.36f, 0.50f, 0.70f));
            S04Cift(k, new Vector3(-0.18f, 0.2975f, -0.03f), 0.22f, 0.075f, 0.04f, new Color(0.50f, 0.60f, 0.46f), new Color(0.30f, 0.26f, 0.22f));
            S04Cift(k, new Vector3(0.18f, 0.2975f, -0.04f), 0.17f, 0.07f, 0.17f, new Color(0.36f, 0.55f, 0.72f), new Color(0.22f, 0.28f, 0.36f));
            Kaydet(k, "Mobilya/KrdAyakkabilik");
        }

        /// Ayakkabılık rafındaki ayakkabılar (TestFlight, 2026-12-27, Seviye 31 "Sulama Kabı": çocuk ayakkabıları sulamaya gidiyordu ama
        /// rafta ayakkabı yoktu). Küp mobilyalar modele çevrilince (KutuModelDonustur) S04Cift'in kutu ayakkabıları da görselleriyle
        /// birlikte silinmiş, geride boş Taban/Ust/Burun düğümleri kalmıştı; yeni tezgah modelinde (Mob_Ayakkabilik) ayakkabı yok.
        /// Artık Blender modelleri (esya_modelle.py: AyakkabiCift, Topuklu) raflara konur: alt rafta (0,13 m) babanın kahverengi ve siyah
        /// ayakkabıları, orta rafta (0,29 m) annenin kırmızı topukluları ve çocuğun lacivert ayakkabıları. Burunlar öne (-z), süs (çarpışmasız).
        /// Model dönüşümü yeniden koşulursa da çağrılır (ayakkabılar kaybolmaz).
        [MenuItem("Yaramaz/Entegrasyon/Ayakkabılığa ayakkabıları koy")]
        public static string AyakkabilikAyakkabilari()
        {
            const string yol = PrefabKok + "/Mobilya/KrdAyakkabilik.prefab";
            var kok = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                var k = kok.transform; int silinen = 0;
                for (int i = k.childCount - 1; i >= 0; i--)
                {
                    var c = k.GetChild(i);
                    bool eskiBos = (c.name == "Taban" || c.name == "Ust" || c.name == "Burun") && c.childCount == 0 && c.GetComponents<Component>().Length == 1;
                    if (eskiBos || c.name == "Ayakkabilar") { Object.DestroyImmediate(c.gameObject); silinen++; }
                }
                var g = new GameObject("Ayakkabilar").transform; g.SetParent(k, false);
                Color kahve = new(0.45f, 0.30f, 0.20f), siyah = new(0.22f, 0.20f, 0.19f), taban = new(0.20f, 0.15f, 0.12f), lacivert = new(0.30f, 0.38f, 0.55f);
                void Cift(Vector3 yer, float aci, float olcek, Color ust) =>
                    ModelEkle(g, "AyakkabiCift", yer, aci, olcek, MD("Ust", ust), MD("Taban", taban), MD("Topuk", taban), MD("Ic", ust * 0.45f), MD("Bag", ust * 0.6f));
                Cift(new Vector3(-0.19f, 0.13f, -0.01f), 4f, 1f, kahve);
                Cift(new Vector3(0.19f, 0.13f, 0f), -3f, 1f, siyah);
                ModelEkle(g, "Topuklu", new Vector3(-0.17f, 0.29f, 0f), 3f, 1f, MD("Taban", S04Koyu * 0.6f), MP("Burun", S04Kirmizi), MP("Topuk", S04Koyu * 0.6f), MP("Arka", S04Kirmizi));
                Cift(new Vector3(0.19f, 0.29f, 0.01f), -5f, 0.72f, lacivert);
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
                return $"Ayakkabılık: {silinen} eski boş düğüm silindi, 4 çift kondu";
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        /// Bir çift süs ayakkabı (taban + üst + burun; burunlar öne -z). 'yuk' 0,12'den büyükse çizme.
        static void S04Cift(Transform k, Vector3 merkez, float uz, float gen, float yuk, Color ust, Color taban)
        {
            foreach (int s in new[] { -1, 1 })
            {
                var p = merkez + new Vector3(s * gen * 0.62f, 0, 0);
                Kutu(k, "Taban", new Vector3(gen, 0.015f, uz), 0.4f, KM.Duz, taban, p + new Vector3(0, 0.0075f, 0));
                Kutu(k, "Ust", new Vector3(gen * 0.92f, yuk, uz * 0.55f), 0.45f, KM.Duz, ust, p + new Vector3(0, 0.015f + yuk * 0.5f, uz * 0.18f));
                Kutu(k, "Burun", new Vector3(gen * 0.9f, Mathf.Min(yuk, 0.05f) * 0.75f, uz * 0.4f), 0.5f, KM.Duz, ust, p + new Vector3(0, 0.015f + Mathf.Min(yuk, 0.05f) * 0.375f, -uz * 0.27f));
            }
        }

        /// Duvar askılığı (portmanto): 0,9 m tahta, 1,66 m'de; dört pirinç kanca. Babanın montu (-0,3) ve şemsiye (+0,38) asılı;
        /// +0,15'teki kancaya sırt çantası (ayrı eşya) asılır, -0,02'deki boş. Kök yerde, arkası (z = 0) duvara yapışık; önü -z.
        static void S04PortmantoKur()
        {
            var k = new GameObject("Portmanto").transform;
            Kutu(k, "Tahta", new Vector3(0.9f, 0.13f, 0.03f), 0.2f, KM.Duz, S04Ceviz, new Vector3(0, 1.66f, -0.015f), true);
            foreach (float x in new[] { -0.3f, -0.02f, 0.15f, 0.38f })
            {
                Kutu(k, "Kanca", new Vector3(0.022f, 0.022f, 0.07f), 0.4f, KM.Plastik, Pirinc, new Vector3(x, 1.63f, -0.065f));
                Kutu(k, "KancaUc", new Vector3(0.022f, 0.05f, 0.022f), 0.4f, KM.Plastik, Pirinc, new Vector3(x, 1.65f, -0.1f));
            }
            // mont (kancadan sarkar; kollar yanda)
            Color mont = new(0.40f, 0.43f, 0.50f);
            Kutu(k, "MontGovde", new Vector3(0.42f, 0.72f, 0.12f), 0.3f, KM.Duz, mont, new Vector3(-0.3f, 1.24f, -0.1f), true);
            Kutu(k, "MontYaka", new Vector3(0.2f, 0.07f, 0.1f), 0.4f, KM.Duz, mont * 0.85f, new Vector3(-0.3f, 1.6f, -0.12f), true);
            foreach (int s in new[] { -1, 1 })
                Kutu(k, "MontKol", new Vector3(0.08f, 0.6f, 0.1f), 0.4f, KM.Duz, mont * 0.92f, new Vector3(-0.3f + s * 0.2f, 1.27f, -0.1f), true).transform.localEulerAngles = new Vector3(0, 0, s * 4f);
            for (int i = 0; i < 3; i++)
                Kutu(k, "MontDugme", new Vector3(0.022f, 0.022f, 0.01f), 0.5f, KM.Plastik, new Color(0.25f, 0.22f, 0.20f), new Vector3(-0.3f, 1.45f - i * 0.17f, -0.163f));
            // şemsiye (kapalı, sapından asılı)
            Color semsiye = new(0.45f, 0.33f, 0.45f);
            Kutu(k, "SemsiyeSap", new Vector3(0.02f, 0.06f, 0.02f), 0.4f, KM.Plastik, S04Koyu, new Vector3(0.38f, 1.6f, -0.1f));
            Kutu(k, "SemsiyeGovde", new Vector3(0.07f, 0.55f, 0.07f), 0.5f, KM.Duz, semsiye, new Vector3(0.38f, 1.29f, -0.1f), true);
            Kutu(k, "SemsiyeUc", new Vector3(0.014f, 0.08f, 0.014f), 0.4f, KM.Plastik, S04Koyu, new Vector3(0.38f, 0.98f, -0.1f));
            // dokunulan/tutulan eşyalar kancaların içinden geçmesin diye tahta ve mont çarpışır; küçük parçalar (kanca, düğme) çarpışmasız
            Carpisma(k, "Kanca", "MontDugme", "Semsiye");
            Kaydet(k, "Mobilya/KrdPortmanto");
        }

        /// Koridor konsolu (90 x 80 x 44 cm; önü -z): iki çekmece (konsolUst boş, konsolAlt resim defteri), altta açık bölmede hasır sepet.
        /// Üstünde anahtar tepsisi (çarpışmalı; ev anahtarı üstünde durur). Üstü 0,8 m: çocuğun yetiştiği yer.
        static void S04KonsolKur()
        {
            const float w = 0.9f, h = 0.8f, d = 0.44f;
            var k = new GameObject("KoridorKonsol").transform;
            Govde(k, w, h, d, S04Ceviz, 0.42f, 0.605f);
            Kutu(k, "Sepet", new Vector3(0.5f, 0.2f, 0.3f), 0.25f, KM.Duz, new Color(0.72f, 0.56f, 0.36f), new Vector3(0, 0.16f, 0.03f), true);
            Kutu(k, "Tepsi", new Vector3(0.2f, 0.014f, 0.14f), 0.3f, KM.Duz, S04Koyu, new Vector3(-0.19f, 0.807f, 0f), true);
            Carpisma(k);
            Kutu(k, "Atki", new Vector3(0.42f, 0.03f, 0.24f), 0.45f, KM.Duz, new Color(0.68f, 0.36f, 0.32f), new Vector3(0.02f, 0.275f, 0.03f));
            Cekmece(k, "konsolAlt", w - 0.04f, d, 0.428f, 0.165f, S04Ceviz * 1.05f);
            Cekmece(k, "konsolUst", w - 0.04f, d, 0.613f, 0.15f, S04Ceviz);
            Kaydet(k, "Mobilya/KrdKonsol");
        }

        // ---------------- eşyalar ----------------
        /// Annenin ruju (büyük boy: 13 cm; çocuğun elinde görsel). Uzun ekseni x, ucu -x (çatal gibi); Tutamak kovanın ortasında.
        /// Kök ölçeklenmez: elde 'gerçek boy' korunur (Cocuk.Tut kök ölçeğini sıfırlar).
        static void S04RujKur()
        {
            var r = new GameObject("Ruj").transform;
            Color kovan = new(0.24f, 0.16f, 0.20f);
            Kutu(r, "Kovan", new Vector3(0.07f, 0.033f, 0.033f), 0.35f, KM.Plastik, kovan, new Vector3(0.02f, 0, 0));
            Kutu(r, "Halka", new Vector3(0.012f, 0.036f, 0.036f), 0.3f, KM.Plastik, Pirinc, new Vector3(-0.021f, 0, 0));
            Kutu(r, "Uc", new Vector3(0.03f, 0.024f, 0.024f), 0.4f, KM.Duz, S04RujRengi, new Vector3(-0.042f, 0, 0));
            Kutu(r, "UcEgik", new Vector3(0.022f, 0.02f, 0.024f), 0.45f, KM.Duz, S04RujRengi, new Vector3(-0.06f, 0.003f, 0)).transform.localEulerAngles = new Vector3(0, 0, -35f);
            var col = r.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(-0.005f, 0, 0); col.size = new Vector3(0.13f, 0.036f, 0.036f);
            var tut = new GameObject("Tutamak").transform; tut.SetParent(r, false); tut.localPosition = new Vector3(0.02f, 0, 0);
            Kaydet(r, "Esya/KrdRuj");
        }

        /// Boya kalemi kutusu (büyük boy: 20 x 12 cm): üstü açık karton tepsi, içinde altı renkli kalem yan yana (yukarıdan görünür).
        /// Çocuğun sırt çantasında. Çocuğa verilirse: kâğıt asılıysa doğru çözüm, asılı değilse duvara rengârenk (kaza).
        static void S04BoyaKalemiKur()
        {
            var k = new GameObject("BoyaKalemi").transform;
            Color karton = new(0.93f, 0.75f, 0.32f);
            Kutu(k, "Taban", new Vector3(0.15f, 0.008f, 0.09f), 0.2f, KM.Duz, karton, new Vector3(0, 0.004f, 0), true);
            Kutu(k, "KenarOn", new Vector3(0.15f, 0.03f, 0.006f), 0.2f, KM.Duz, karton, new Vector3(0, 0.015f, -0.042f), true);
            Kutu(k, "KenarArka", new Vector3(0.15f, 0.03f, 0.006f), 0.2f, KM.Duz, karton, new Vector3(0, 0.015f, 0.042f), true);
            Kutu(k, "KenarSol", new Vector3(0.006f, 0.03f, 0.09f), 0.2f, KM.Duz, karton, new Vector3(-0.072f, 0.015f, 0), true);
            Kutu(k, "KenarSag", new Vector3(0.006f, 0.03f, 0.09f), 0.2f, KM.Duz, karton, new Vector3(0.072f, 0.015f, 0), true);
            Kutu(k, "Etiket", new Vector3(0.08f, 0.016f, 0.003f), 0.3f, KM.Duz, new Color(0.36f, 0.52f, 0.78f), new Vector3(0, 0.016f, -0.046f));
            var renkler = new[] { new Color(0.80f, 0.30f, 0.28f), new Color(0.90f, 0.58f, 0.28f), new Color(0.93f, 0.80f, 0.35f), new Color(0.45f, 0.66f, 0.40f), new Color(0.35f, 0.52f, 0.78f), new Color(0.55f, 0.42f, 0.68f) };
            for (int i = 0; i < 6; i++)
            {
                float z = -0.03f + i * 0.012f;
                Kutu(k, "Kalem", new Vector3(0.11f, 0.012f, 0.011f), 0.5f, KM.Plastik, renkler[i], new Vector3(0.005f, 0.016f, z));
                Kutu(k, "KalemUc", new Vector3(0.016f, 0.008f, 0.007f), 0.5f, KM.Plastik, renkler[i] * 0.85f, new Vector3(-0.058f, 0.016f, z));
            }
            KucukEsya(k, "boyaKalemi", new Vector3(0, 0.016f, 0), new Vector3(0.15f, 0.032f, 0.09f), 0.1f, 0.12f, FizikMalzemesi("Plastik", 0.35f, 0.5f), karton);
            Buyut(k, 1.35f, 0.15f);
            Kaydet(k, "Esya/KrdBoyaKalemi");
        }

        /// Resim defteri (A3'ten biraz büyük: 34 x 48 cm, spiralli). Düz yatar; yerel +y sayfa yüzü, +z spiral kenarı.
        /// Konsolun alt çekmecesinde. Çizim yerine (duvar yuvası) bırakılınca duvara asılır: sayfa odaya, spiral yukarı.
        static void S04ResimDefteriKur()
        {
            var k = new GameObject("ResimDefteri").transform;
            // Blender modeli (esya_modelle.py: ResimDefteri): karton kapak, sayfada güneşli ev çizimi, tel spiral, köşe bantları (2026-12-15)
            ModelEkle(k, "ResimDefteri", Vector3.zero, 0f, 1f, MD("Kapak", new Color(0.55f, 0.47f, 0.38f)), MD("Sayfa", new Color(0.97f, 0.95f, 0.90f)), MP("Spiral", new Color(0.62f, 0.64f, 0.68f)),
                MD("Gunes", new Color(0.95f, 0.78f, 0.30f)), MD("Ev", new Color(0.85f, 0.55f, 0.40f)), MD("Cati", new Color(0.70f, 0.30f, 0.28f)), MD("Kapi", new Color(0.45f, 0.30f, 0.22f)), MD("KoseBant", new Color(0.92f, 0.88f, 0.72f)));
            KucukEsya(k, "defter", new Vector3(0, 0.007f, 0), new Vector3(0.34f, 0.014f, 0.48f), 0.22f, 0.3f, FizikMalzemesi("Kagit", 0.05f, 0.8f), new Color(0.97f, 0.95f, 0.90f));
            Kaydet(k, "Esya/KrdResimDefteri");
        }

        /// Çocuğun okul sırt çantası (32 x 36 x 18 cm), portmantoda asılı (1,05–1,41 m). İçi boş gövde; kapağına dokununca kapak
        /// duvara doğru kalkar, içindeki boya kalemi havaya çıkıp süzülür. Arkası (+z) duvara yapışık; önü -z. Kök tabanın ortası.
        static void S04SirtCantasiKur()
        {
            Color ana = new(0.90f, 0.60f, 0.30f), cep = new(0.36f, 0.55f, 0.72f), kayis = new(0.30f, 0.36f, 0.48f);
            var k = new GameObject("SirtCantasi").transform;
            Kutu(k, "Taban", new Vector3(0.32f, 0.02f, 0.18f), 0.2f, KM.Duz, ana, new Vector3(0, 0.01f, 0), true);
            Kutu(k, "DuvarOn", new Vector3(0.32f, 0.3f, 0.02f), 0.2f, KM.Duz, ana, new Vector3(0, 0.16f, -0.08f), true);
            Kutu(k, "DuvarArka", new Vector3(0.32f, 0.34f, 0.02f), 0.2f, KM.Duz, ana, new Vector3(0, 0.17f, 0.08f), true);
            Kutu(k, "DuvarSol", new Vector3(0.02f, 0.3f, 0.18f), 0.2f, KM.Duz, ana, new Vector3(-0.15f, 0.16f, 0), true);
            Kutu(k, "DuvarSag", new Vector3(0.02f, 0.3f, 0.18f), 0.2f, KM.Duz, ana, new Vector3(0.15f, 0.16f, 0), true);
            Carpisma(k);
            Kutu(k, "Cep", new Vector3(0.22f, 0.13f, 0.04f), 0.45f, KM.Duz, cep, new Vector3(0, 0.1f, -0.11f), true);
            Kutu(k, "CepFermuar", new Vector3(0.18f, 0.008f, 0.006f), 0.4f, KM.Plastik, Pirinc, new Vector3(0, 0.15f, -0.132f));
            Kutu(k, "Aski", new Vector3(0.05f, 0.22f, 0.008f), 0.3f, KM.Duz, kayis, new Vector3(0, 0.44f, 0.088f));
            // kapak: kapalıyken üstü ve önün üst kısmını örter; açılınca arka kenardaki menteşeden duvara doğru dikilir (içerisi kameraya açık)
            var kapali = new GameObject("KapakKapali").transform; kapali.SetParent(k, false);
            Kutu(kapali, "Ust", new Vector3(0.33f, 0.025f, 0.19f), 0.3f, KM.Duz, ana * 0.9f, new Vector3(0, 0.37f, -0.005f), true);
            Kutu(kapali, "On", new Vector3(0.33f, 0.12f, 0.025f), 0.3f, KM.Duz, ana * 0.9f, new Vector3(0, 0.31f, -0.1025f), true);
            Kutu(kapali, "Toka", new Vector3(0.05f, 0.03f, 0.01f), 0.4f, KM.Plastik, Pirinc, new Vector3(0, 0.27f, -0.12f));
            var acik = new GameObject("KapakAcik").transform; acik.SetParent(k, false);
            acik.localPosition = new Vector3(0, 0.37f, 0.065f); acik.localEulerAngles = new Vector3(85f, 0, 0);
            Kutu(acik, "Ust", new Vector3(0.33f, 0.025f, 0.19f), 0.3f, KM.Duz, ana * 0.9f, new Vector3(0, 0, -0.07f), true);
            Kutu(acik, "On", new Vector3(0.33f, 0.12f, 0.025f), 0.3f, KM.Duz, ana * 0.9f, new Vector3(0, -0.06f, -0.1675f), true);
            Kutu(acik, "Toka", new Vector3(0.05f, 0.03f, 0.01f), 0.4f, KM.Plastik, Pirinc, new Vector3(0, -0.1f, -0.185f));
            var kc = kapali.gameObject.AddComponent<BoxCollider>(); kc.center = new Vector3(0, 0.33f, -0.02f); kc.size = new Vector3(0.34f, 0.12f, 0.21f);
            var dt = kapali.gameObject.AddComponent<SphereCollider>(); dt.isTrigger = true; dt.center = new Vector3(0, 0.22f, -0.04f); dt.radius = 0.22f; // kolay dokunulsun
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "sirtCantasi"; d.tekSefer = true; d.icindekiler = new[] { "boyaKalemi" };
            d.kapaliGorunum = kapali.gameObject; d.acikGorunum = acik.gameObject;
            Kaydet(k, "Esya/KrdSirtCantasi");
        }

        /// Ayakkabı kutusu (42 x 28 x 15 cm, gül kurusu karton, etiketinde kırmızı şerit): ayakkabılığın üstünde. Dokununca kapağı
        /// arka menteşeden dikilir; içindeki annenin kırmızı topukluları havaya çıkıp süzülür (gizli çözüm). Önü -z.
        static void S04AyakkabiKutusuKur()
        {
            Color karton = new(0.84f, 0.68f, 0.64f), kapak = new(0.78f, 0.60f, 0.57f);
            var k = new GameObject("AyakkabiKutusu").transform;
            Kutu(k, "Taban", new Vector3(0.42f, 0.012f, 0.28f), 0.15f, KM.Duz, karton, new Vector3(0, 0.006f, 0), true);
            Kutu(k, "DuvarOn", new Vector3(0.42f, 0.13f, 0.012f), 0.15f, KM.Duz, karton, new Vector3(0, 0.065f, -0.134f), true);
            Kutu(k, "DuvarArka", new Vector3(0.42f, 0.13f, 0.012f), 0.15f, KM.Duz, karton, new Vector3(0, 0.065f, 0.134f), true);
            Kutu(k, "DuvarSol", new Vector3(0.012f, 0.13f, 0.28f), 0.15f, KM.Duz, karton, new Vector3(-0.204f, 0.065f, 0), true);
            Kutu(k, "DuvarSag", new Vector3(0.012f, 0.13f, 0.28f), 0.15f, KM.Duz, karton, new Vector3(0.204f, 0.065f, 0), true);
            Carpisma(k);
            Kutu(k, "Etiket", new Vector3(0.14f, 0.06f, 0.004f), 0.2f, KM.Duz, new Color(0.96f, 0.94f, 0.90f), new Vector3(0, 0.07f, -0.142f));
            Kutu(k, "EtiketSerit", new Vector3(0.1f, 0.014f, 0.003f), 0.3f, KM.Duz, S04Kirmizi, new Vector3(0, 0.07f, -0.145f));
            var kapali = Kutu(k, "KapakKapali", new Vector3(0.43f, 0.02f, 0.29f), 0.2f, KM.Duz, kapak, new Vector3(0, 0.14f, 0), true);
            var acik = new GameObject("KapakAcik").transform; acik.SetParent(k, false);
            acik.localPosition = new Vector3(0, 0.14f, 0.135f); acik.localEulerAngles = new Vector3(88f, 0, 0);
            Kutu(acik, "Kapak", new Vector3(0.43f, 0.02f, 0.29f), 0.2f, KM.Duz, kapak, new Vector3(0, 0, -0.145f), true);
            var kc = kapali.gameObject.AddComponent<BoxCollider>(); kc.size = new Vector3(0.43f, 0.03f, 0.29f);
            var dt = kapali.gameObject.AddComponent<SphereCollider>(); dt.isTrigger = true; dt.radius = 0.2f; dt.center = new Vector3(0, -0.02f, 0);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "ayakkabiKutusu"; d.tekSefer = true; d.icindekiler = new[] { "topuklu" };
            d.kapaliGorunum = kapali.gameObject; d.acikGorunum = acik.gameObject;
            Kaydet(k, "Esya/KrdAyakkabiKutusu");
        }

        /// Annenin kırmızı topukluları (bir çift tek eşya; büyük boy 1,15: 20 x 27 cm, 12 cm). Burunlar -z, topuklar +z.
        /// Gizli çözüm: çocuğa verilince ruju bırakıp topuklulara sarılır (taklit güdüsü: "annem gibi").
        static void S04TopukluKur()
        {
            var k = new GameObject("Topuklu").transform;
            Color koyu = new(0.30f, 0.15f, 0.14f);
            ModelEkle(k, "Topuklu", Vector3.zero, 0f, 1f, MD("Taban", koyu), MP("Burun", S04Kirmizi), MP("Topuk", koyu), MP("Arka", S04Kirmizi));
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.05f, 0.01f); col.size = new Vector3(0.17f, 0.1f, 0.24f);
            col.sharedMaterial = FizikMalzemesi("Plastik", 0.35f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.05f, 0); tut.radius = 0.15f;
            Govde(k, 0.35f);
            var su = k.gameObject.AddComponent<SurukleEsya>(); su.kimlik = "topuklu"; su.yaricap = 0.12f; su.boy = 0.1f; su.izBoyu = 0.28f; su.kaldirma = 0.06f;
            su.parcaRengi = S04Kirmizi; su.odaSiniri = S04Sinir;
            Buyut(k, 1.15f, 0.4f);
            Kaydet(k, "Esya/KrdTopuklu");
        }

        /// Annenin el çantası (30 x 20 x 12 cm, kulplu): konsolun üstünde. Çocuğa verilirse içinden pudra çıkar (kaza).
        static void S04ElCantasiKur()
        {
            var k = new GameObject("ElCantasi").transform;
            Color deri = new(0.55f, 0.32f, 0.30f);
            // Blender modeli (esya_modelle.py: ElCantasi): daralan deri gövde, kapak, pirinç kilit, kavisli sap, dikiş (2026-12-15)
            ModelEkle(k, "ElCantasi", Vector3.zero, 0f, 1f, MD("Govde", deri), MD("Kapak", deri * 0.88f), MP("Kilit", Pirinc), MP("Topuz", Pirinc), MD("Kulp", deri * 0.8f), MD("KulpAyak", deri * 0.8f), MD("Dikis", new Color(0.85f, 0.75f, 0.60f)));
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.1f, 0); col.size = new Vector3(0.3f, 0.2f, 0.12f);
            col.sharedMaterial = FizikMalzemesi("Kumas", 0.05f, 0.9f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.13f, 0); tut.radius = 0.2f;
            Govde(k, 0.6f);
            var su = k.gameObject.AddComponent<SurukleEsya>(); su.kimlik = "elCantasi"; su.yaricap = 0.15f; su.boy = 0.29f; su.izBoyu = 0.36f; su.kaldirma = 0.06f;
            su.parcaRengi = new Color(0.95f, 0.80f, 0.80f); su.odaSiniri = S04Sinir;
            Kaydet(k, "Esya/KrdElCantasi");
        }

        /// Ev terliği (27 cm): çözümü değiştirmeyen fizik eşyası; fırlatılır, çocuk koşarken tekmeler. Kimliği yerleşimde verilir.
        static void S04TerlikKur()
        {
            var k = new GameObject("Terlik").transform;
            ModelEkle(k, "Terlik", Vector3.zero, 0f, 1f, MD("Taban", new Color(0.80f, 0.74f, 0.62f)), MD("Ic", new Color(0.90f, 0.85f, 0.76f)), MD("Bant", new Color(0.42f, 0.55f, 0.66f)));
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.025f, 0); col.size = new Vector3(0.1f, 0.05f, 0.27f);
            col.sharedMaterial = FizikMalzemesi("Kumas", 0.05f, 0.9f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.03f, 0); tut.radius = 0.15f;
            Govde(k, 0.15f);
            var su = k.gameObject.AddComponent<SurukleEsya>(); su.kimlik = "terlik"; su.yaricap = 0.13f; su.boy = 0.05f; su.izBoyu = 0.3f; su.kaldirma = 0.05f;
            su.parcaRengi = new Color(0.42f, 0.55f, 0.66f); su.hoplama = 2.2f; su.odaSiniri = S04Sinir;
            Kaydet(k, "Esya/KrdTerlik");
        }

        // ---------------- Seviye 4 verisi ----------------
        /// Seviye 4 (Koridor): ruj → duvar. Tek adım (2026-12-14 yeniden tasarım, kullanıcı kararı "tek adım, sade"):
        /// test eden oyuncu iki çanta + "defteri duvara as" adımında takıldı. Artık konsolun üstünde açıkta duran boya kalemlerini
        /// çocuğa vermek yeter: ruju bırakır, kalemleri alır. Sırt çantası ve resim defteri bu seviyeden çıktı (asma adımı yok).
        /// Her durumda: topuklu (gizli), el çantası ve anahtar (kaza). Duvara varırsa ya da süre dolarsa ruj duvara.
        static void Seviye04(BolumVerisi b)
        {
            var ruj = Sprite_("Simgeler/ruj");
            if (ruj == null) ruj = Sprite_("Simgeler/kalp"); // simge içe aktarılmadıysa (Hazırlık çalışmadıysa) geçici
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("oyun.gorev.ruj", "Annenin ruju elinde, gözü bembeyaz duvarda!");
            b.gorevSimge = ruj;
            b.bitisYazisi = new Metin("bitis.ruj", "Duvar tertemiz, küçük ressam mutlu!");
            b.oda = Prefab("Oda/Koridor");
            b.kameraYeri = new Vector3(-1.0f, 2.5f, -2.6f); b.kameraAdi = new Metin("kam.koridor", "KORİDOR · KAM 3"); b.odaSiniri = S04Sinir;
            b.cocukElinde = Prefab("Esya/KrdRuj");
            // yeniden tasarım (2026-12-14, Seviye 6 · Koridor A · T5, Sv06 gömüldü): sorun ruj değil, duvar → ona kâğıt ver.
            // Resim defteri konsolda açıkta, boya kalemleri portmantodaki sırt çantasında. Defter (asılı ya da elde) + ruj = bedelli
            // başarı (ruj harcandı); kalem + defter = tam başarı. Topuklu/anahtar reddedilir, el çantası pudra kazası.
            b.tema = T5;
            b.yerlesimler = new[]
            {
                // sağ duvar, kameradan uzağa doğru: ayakkabılık (+ üstünde ayakkabı kutusu, içinde topuklular)
                new Yerlesim { prefab = Prefab("Mobilya/KrdAyakkabilik"), konum = new Vector3(1.0f, 0, -1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdAyakkabiKutusu"), konum = new Vector3(1.0f, 0.55f, -1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdTopuklu"), konum = new Vector3(1.0f, 0.565f, -1.75f), aci = 0, kilitli = true },
                // portmanto: askıda çocuğun sırt çantası; boya kalemleri altında yerde, açıkta (2026-12-15: Seviye 5'te gizli eşya yok)
                new Yerlesim { prefab = Prefab("Mobilya/KrdPortmanto"), konum = new Vector3(1.2f, 0, -0.6f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdSirtCantasi"), konum = new Vector3(1.10f, 1.05f, -0.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdBoyaKalemi"), konum = new Vector3(0.78f, 0.0f, -0.35f), aci = 60 },
                // konsol: üstünde el çantası (tuzak), açıkta resim defteri (çözüm), ev anahtarı
                new Yerlesim { prefab = Prefab("Mobilya/KrdKonsol"), konum = new Vector3(0.94f, 0, 1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdElCantasi"), konum = new Vector3(0.93f, 0.8f, 1.42f), aci = 100 },
                new Yerlesim { prefab = Prefab("Esya/KrdResimDefteri"), konum = new Vector3(0.94f, 0.81f, 1.86f), aci = 90 },
                // ev anahtarı kaldırıldı (2026-12-15, kullanıcı testi: işe yaramıyor, kafa karıştırıyor)
                // arka duvar: çocuğun kedi resmi (çerçeveli), kapının solunda
                new Yerlesim { prefab = Prefab("Mobilya/KucukTablo"), konum = new Vector3(-0.85f, 1.5f, 2.77f) },
                // çözümü değiştirmeyen fizik eşyaları
                new Yerlesim { prefab = Prefab("Esya/KrdTerlik"), kimlik = "terlik1", konum = new Vector3(-0.35f, 0, 1.0f), aci = 15 },
                new Yerlesim { prefab = Prefab("Esya/KrdTerlik"), kimlik = "terlik2", konum = new Vector3(-0.18f, 0, 1.12f), aci = -10 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.7f, 0.09f, 1.9f), aci = 20 },
            };
            b.cocukYeri = new Vector3(-0.35f, 0, -1.2f); b.cocukAci = 38f;
            b.ilkDurum = "duvar";

            var elCantasi = new Gecis { olay = OlayTuru.Konuldu, esya = "elCantasi", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "elCantasi", hemen = true };
            var istek = new[] { "cizim" };
            var resimBitis = new Metin("ruj.bitis.resim", "Kâğıt ve boya kalemi: koridorda bir ressam doğdu, ruj da duvar da kurtuldu!");
            Gecis Resim(string yer) => new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = yer, sonuc = Sonuc.Basari, alir = yer == "cocuk", bitis = resimBitis };
            Gecis KalemTakas(string sonraki) => new Gecis { olay = OlayTuru.Konuldu, esya = "boyaKalemi", yer = "cocuk", sonuc = Sonuc.SonrakiDurum, sonraki = sonraki, alir = true };
            Gecis KalemBasari() => new Gecis { olay = OlayTuru.Konuldu, esya = "boyaKalemi", yer = "cocuk", sonuc = Sonuc.Basari, alir = true, bitis = resimBitis };
            b.durumlar = new[]
            {
                new Durum
                {
                    planYazisi = new Metin("ruj.plan.duvar", "Ruj elinde: bembeyaz duvara resim yapacak!"),
                    kimlik = "duvar", niyetSimge = ruj, niyetRenk = S04RujRengi, hedef = "cizimYeri", yaklasma = 1.0f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "duvar",
                    gecisler = new[]
                    {
                        // kâğıt: defteri çizim yerine as ya da çocuğa ver → ruju kâğıda harcar (bedelli başarı)
                        new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = "cizimYeri", sonuc = Sonuc.SonrakiDurum, sonraki = "kagit" },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = "cocuk", sonuc = Sonuc.SonrakiDurum, sonraki = "kagitYer" },
                        // kalem tek başına yetmez: ruju bırakır, kalemi alır ama yine duvara gider
                        KalemTakas("kalemVar"), elCantasi,
                    },
                    istek = istek,
                    ipucuAdimlari = new[] { new IpucuAdim("defter", "cizimYeri", new Metin("ruj.ipucu.defter", "Defteri çocuğa ver ya da sarı çerçeveye as.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("ruj.plan.kalem", "Kalemler elinde: yine duvara çizecek!"),
                    kimlik = "kalemVar", niyetSimge = Sprite_("Simgeler/b4Cicek"), niyetRenk = new Color(0.30f, 0.55f, 0.75f), hedef = "cizimYeri", yaklasma = 1.0f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "duvarKalem",
                    gecisler = new[] { new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = "cizimYeri", sonuc = Sonuc.SonrakiDurum, sonraki = "resim" }, Resim("cocuk"), elCantasi },
                    istek = istek,
                    ipucuAdimlari = new[] { new IpucuAdim("defter", "cizimYeri", new Metin("ruj.ipucu.defter", "Defteri çocuğa ver ya da sarı çerçeveye as.")) },
                },
                new Durum
                {
                    // kâğıt asılı: rujla kâğıda çizer → başarı ama ruj harcandı (Temiz ev gider); bu arada kalem verilirse takas, bedelsiz
                    planYazisi = new Metin("ruj.plan.kagit", "Kâğıt asılı: rujla resim yapacak!"),
                    kimlik = "kagit", niyetSimge = ruj, niyetRenk = S04RujRengi, hedef = "cizimYeri", yaklasma = 1.0f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Basari, bedel = true, bedelEsya = "ruj", bedelSimge = ruj, varincaTetik = "karalama",
                    bitis = new Metin("ruj.bitis.kagit", "Ruj kâğıtta bitti: duvar tertemiz, ama annenin ruju artık yok!"),
                    gecisler = new[] { KalemTakas("resim"), elCantasi },
                    istek = istek,
                    ipucuAdimlari = new[] { new IpucuAdim("boyaKalemi", "cocuk", new Metin("ruj.ipucu.kalemYer", "Yerdeki boya kalemlerini çocuğa ver: ruj da kurtulsun.")) },
                },
                new Durum
                {
                    // kâğıt asılı, kalemler elinde: kâğıda rengârenk resim yapar → tam başarı
                    planYazisi = new Metin("ruj.plan.resim", "Kâğıt ve kalem hazır: resim yapıyor!"),
                    kimlik = "resim", niyetSimge = Sprite_("Simgeler/b4Cicek"), niyetRenk = new Color(0.30f, 0.55f, 0.75f), hedef = "cizimYeri", yaklasma = 1.0f, kosar = true,
                    varinca = Varis.Basari, varincaTetik = "karalama", bitis = resimBitis, gecisler = new Gecis[0],
                },
                new Durum
                {
                    // defter elinde: yere açar, rujla çizer (bedelli); kalem verilirse takas
                    planYazisi = new Metin("ruj.plan.kagitYer", "Defteri yere açtı: rujla resim yapacak!"),
                    kimlik = "kagitYer", niyetSimge = ruj, niyetRenk = S04RujRengi, hedef = "defter", yaklasma = 0.35f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Basari, bedel = true, bedelEsya = "ruj", bedelSimge = ruj,
                    bitis = new Metin("ruj.bitis.kagit", "Ruj kâğıtta bitti: duvar tertemiz, ama annenin ruju artık yok!"),
                    gecisler = new[] { KalemBasari(), elCantasi },
                    istek = istek,
                    ipucuAdimlari = new[] { new IpucuAdim("boyaKalemi", "cocuk", new Metin("ruj.ipucu.kalemYer", "Yerdeki boya kalemlerini çocuğa ver: ruj da kurtulsun.")) },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "duvar", efekt = KazaEfekti.Cizim, yazi = new Metin("kaza.rujDuvar", "Ruj duvarla buluştu: koridorda kocaman kırmızı bir güneş doğdu!"), nereye = "karalama", yaklasma = 0.38f },
                new Kaza { kimlik = "duvarKalem", efekt = KazaEfekti.Cizim, yazi = new Metin("kaza.kalemDuvar", "Boya kalemleri elinde, kâğıt yok: duvar gökkuşağı oldu!"), nereye = "karalama", yaklasma = 0.38f },
                new Kaza { kimlik = "elCantasi", yazi = new Metin("kaza.elCantasi", "Annenin çantasından pudra fışkırdı: koridor pembe bulut, çocuk palyaço!"), nereye = "elCantasi", yaklasma = 0.32f },
            };
        }
    }
}
