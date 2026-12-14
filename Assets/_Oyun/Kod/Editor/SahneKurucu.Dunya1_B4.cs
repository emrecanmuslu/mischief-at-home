using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 1 · Bölüm 4 "Bahçe Günü" yeni seviyeleri (Tasarim/Dunya1_Plani.md satır 26–32F, 2026-12-14):
    /// Sv26 Kum Havuzu (Bahçe, F2 + F12: brandayı aç, kovayı kuma koy), Sv27 Kedi Denizlikte (Bahçe, F3: yumağı yere at, kedi iner),
    /// Sv28 Hortum Saldırısı (Bahçe, F10 tersi: önce musluğu kapat, sonra kolu sök ve yükseğe sakla), Sv29 Mama Kabı (Bahçe, F13 + F3),
    /// Sv30 Ters Gün: Çiçek Sulama (Bahçe: kolu tak, kabı fıskiyede doldur, ver), Sv31 Bonus: Islak Kedi (Banyo, üç doğru yol),
    /// Sv32 Final: Yağmur Geliyor (Bahçe, zincir: çarşaf → paspas → kedi içeri; yağmur ve kararma).
    /// Tasarımlar: Tasarim/Seviyeler/Sv26_KumHavuzu.md … Sv32_YagmurGeliyor.md.
    /// Yeni varlıklar B4_ ön eklidir (partial sınıfta ve prefab klasöründe çakışmasın); çalışma zamanı bileşenleri
    /// Dunya/Seviye/B4_*.cs. Bahçe seviyelerinde odadaki BahceSuyu (Seviye 7: çamur, su oyunu) B4_Bahce ile kapatılır.
    /// Simgeler: Araclar/Arayuz/b4_simge.py (b4Cicek, b4Kova, b4Hortum, b4Mama, b4Sulama, b4Bulut).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Color B4Branda = new(0.36f, 0.50f, 0.50f), B4Cinko = new(0.60f, 0.65f, 0.64f), B4Kraft = new(0.78f, 0.61f, 0.40f),
            B4Kiremit = new(0.74f, 0.44f, 0.32f), B4Carsaf = new(0.93f, 0.91f, 0.85f), B4Yesil = new(0.36f, 0.66f, 0.42f);

        static void B4Prefablari()
        {
            // yeni balon simgeleri (b4_simge.py üretir): sprite olarak içe al
            foreach (var ad in new[] { "b4Cicek", "b4Kova", "b4Hortum", "b4Mama", "b4Sulama", "b4Bulut" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Kurucu] simge yok: " + yol); continue; }
                AssetDatabase.ImportAsset(yol);
                SpriteAyarlaYol(yol);
            }
            // seviye düzenleyicileri (görünmez)
            B4DuzenKur("B4_Bahce", false, false, false);
            B4DuzenKur("B4_BahceHortum", true, true, false);
            B4DuzenKur("B4_BahceYagmur", false, false, true);
            var dk = new GameObject("B4_DenizlikKedisi").transform; dk.gameObject.AddComponent<B4_DenizlikKedisi>(); Kaydet(dk, "Esya/B4_DenizlikKedisi");
            // yuvalar
            B4TarhYeriKur(); B4EvIciKur(); B4SepetYeriKur(); B4DolumYeriKur();
            // eşyalar ve mobilya
            B4KumOrtusuKur(); B4ElKuregiKur(); B4HortumTabancasiKur(); B4BuyukSaksiKur(); B4PencereKur();
            B4KovaKur(); B4SulamaKabiKur(); B4KediKabiKur(); B4MamaPaketiKur(); B4CarsafKur(); B4YagmurKur();
        }

        // ---------------- yardımcılar ----------------
        static Sprite B4Simge(string ad) => Sprite_("Simgeler/" + ad) ?? Sprite_("Simgeler/kalp");

        /// İpucunda parlayan sarı halka (yere yatık).
        static Transform B4Halka(Transform ust, Vector3 yer, float olcek)
        {
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(ust, false);
            isaret.localPosition = yer; isaret.localEulerAngles = new Vector3(90f, 0, 0); isaret.localScale = Vector3.one * olcek;
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = new Color(1f, 0.84f, 0.42f);
            return isaret;
        }

        static Gecis B4Koy(string esya, string yer, Sonuc s, string sonraki = null, string kaza = null, bool hemen = false, bool gizli = false, bool alir = false) =>
            new() { olay = OlayTuru.Konuldu, esya = esya, yer = yer, sonuc = s, sonraki = sonraki, kaza = kaza, hemen = hemen, gizli = gizli, alir = alir };

        static Gecis B4Erken(string esya, string yer) => new() { olay = OlayTuru.Konuldu, esya = esya, yer = yer, erken = true };

        static Gecis B4Dokun(string esya, string durum, Sonuc s, string sonraki = null, string kaza = null, bool hemen = false, bool gizli = false) =>
            new() { olay = OlayTuru.Dokunuldu, esya = esya, yer = durum, sonuc = s, sonraki = sonraki, kaza = kaza, hemen = hemen, gizli = gizli };

        static Yerlesim B4Yer(string prefab, Vector3 konum, float aci = 0f, string kimlik = null, string durum = null) =>
            new() { prefab = Prefab(prefab), konum = konum, aci = aci, kimlik = kimlik, durum = durum };

        /// Bahçe bölümünün düzenleyicisi (B4_Bahce): BahceSuyu'nu kapatır, suyu/kapıyı/paspası kendisi yönetir.
        static void B4DuzenKur(string ad, bool suAcik, bool elFiskiye, bool paspas)
        {
            var k = new GameObject(ad).transform;
            var b = k.gameObject.AddComponent<B4_Bahce>(); b.suAcikBaslar = suAcik; b.elFiskiyesi = elFiskiye; b.paspasIzle = paspas;
            b.suRengi = new Color(0.58f, 0.80f, 0.96f); b.camurRengi = BhcCamurRengi;
            Kaydet(k, "Esya/" + ad);
        }

        // ---------------- yuvalar ----------------
        /// Çiçek tarhının toprağı (serbest yuva "tarh"; tarhın kökü 1,4 / 2,25, toprak üstü 0,13 m). Çocuğun kazma hedefi de budur.
        static void B4TarhYeriKur()
        {
            var k = new GameObject("B4_TarhYeri").transform;
            var y = k.gameObject.AddComponent<Yuva>(); y.kimlik = "tarh"; y.serbest = true; y.alan = new Vector2(0.82f, 0.17f);
            y.isaret = B4Halka(k, new Vector3(0, 0.01f, 0), 0.9f);
            Kaydet(k, "Esya/B4_TarhYeri");
        }

        /// Kapının içi, holün halısı (serbest yuva "evIci"): yumak ya da çarşaf içeri atılır. Bölüm sınırı holü kapsamalı (Sv32).
        static void B4EvIciKur()
        {
            var k = new GameObject("B4_EvIci").transform;
            var y = k.gameObject.AddComponent<Yuva>(); y.kimlik = "evIci"; y.serbest = true; y.alan = new Vector2(0.42f, 0.5f);
            y.isaret = B4Halka(k, new Vector3(0, 0.012f, 0), 0.8f);
            Kaydet(k, "Esya/B4_EvIci");
        }

        /// Bahçe çamaşır sepetinin üstü (serbest yuva "sepet"); sepetle aynı yere, aynı açıyla konur (üstü 0,3 m).
        static void B4SepetYeriKur()
        {
            var k = new GameObject("B4_SepetYeri").transform;
            var y = Ekle<Yuva>(k, "Ust", new Vector3(0, 0.3f, 0)); y.kimlik = "sepet"; y.serbest = true; y.alan = new Vector2(0.22f, 0.14f);
            y.isaret = B4Halka(y.transform, new Vector3(0, 0.08f, 0), 0.7f);
            Kaydet(k, "Esya/B4_SepetYeri");
        }

        /// Dönen fıskiyenin yanındaki dolum yeri (serbest yuva "dolumYeri", B4_Dolum): su açıkken konan kap dolar.
        static void B4DolumYeriKur()
        {
            var k = new GameObject("B4_DolumYeri").transform;
            var y = k.gameObject.AddComponent<Yuva>(); y.kimlik = "dolumYeri"; y.serbest = true; y.alan = new Vector2(0.18f, 0.16f);
            y.isaret = B4Halka(k, new Vector3(0, 0.012f, 0), 0.7f);
            var d = k.gameObject.AddComponent<B4_Dolum>(); d.yuva = y; d.suRengi = new Color(0.58f, 0.80f, 0.96f);
            Kaydet(k, "Esya/B4_DolumYeri");
        }

        // ---------------- eşyalar ----------------
        /// Kum havuzunun brandası (1,18 x 1,08 m; havuzun ortasına, havuzla aynı yere konur). Kapalı: gergin branda, ortasında kalenin
        /// tümseği, köşelerde rüzgâr taşı, önde sarkan etek; üstü serbest yuva "ortuUstu". Dokununca (tek sefer) arkaya dürülür.
        static void B4KumOrtusuKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color koyu = B4Branda * 0.86f; koyu.a = 1f; Color ip = new(0.86f, 0.80f, 0.66f);
            var k = new GameObject("B4_KumOrtusu").transform;
            var kapali = Bos("Kapali", k, Vector3.zero, 0);
            Kutu(kapali, "Branda", new Vector3(1.18f, 0.02f, 1.08f), 0.3f, D, B4Branda, new Vector3(0, 0.25f, 0), true);
            Kutu(kapali, "KaleTumsek", new Vector3(0.24f, 0.03f, 0.2f), 0.5f, D, B4Branda, new Vector3(0.27f, 0.262f, 0.17f), false);
            BhcDon(Kutu(kapali, "Kivrim1", new Vector3(0.86f, 0.022f, 0.06f), 0.5f, D, koyu, new Vector3(-0.06f, 0.253f, -0.2f), false), new Vector3(0, 8f, 0));
            BhcDon(Kutu(kapali, "Kivrim2", new Vector3(0.6f, 0.022f, 0.05f), 0.5f, D, koyu, new Vector3(-0.15f, 0.253f, 0.24f), false), new Vector3(0, -12f, 0));
            Kutu(kapali, "Etek", new Vector3(1.18f, 0.08f, 0.015f), 0.3f, D, koyu, new Vector3(0, 0.215f, -0.545f), false);
            Kutu(kapali, "EtekSol", new Vector3(0.015f, 0.08f, 1.08f), 0.3f, D, koyu, new Vector3(-0.595f, 0.215f, 0), false);
            var r = new System.Random(26);
            foreach (var (x, z) in new[] { (-0.5f, -0.44f), (0.5f, -0.44f), (-0.5f, 0.44f), (0.5f, 0.44f) })
                BhcDon(Kutu(kapali, "Tas", new Vector3(0.11f + (float)r.NextDouble() * 0.03f, 0.06f, 0.09f), 0.45f, D, BhcTas, new Vector3(x, 0.29f, z), true),
                    new Vector3(0, (float)r.NextDouble() * 90f, 0));
            var kc = kapali.gameObject.AddComponent<BoxCollider>(); kc.center = new Vector3(0, 0.25f, 0); kc.size = new Vector3(1.18f, 0.03f, 1.08f);
            var uy = Ekle<Yuva>(kapali, "UstYeri", new Vector3(0, 0.265f, 0)); uy.kimlik = "ortuUstu"; uy.serbest = true; uy.alan = new Vector2(0.5f, 0.45f);
            // açık: arka çerçevenin üstünde dürülmüş branda (iki bağ), taşlar çimene alınmış
            var acik = Bos("Acik", k, Vector3.zero, 0);
            Kutu(acik, "Rulo", new Vector3(1.14f, 0.1f, 0.11f), 0.5f, D, B4Branda, new Vector3(0, 0.255f, 0.47f), true);
            foreach (float x in new[] { -0.35f, 0.35f })
                Kutu(acik, "Bag", new Vector3(0.03f, 0.108f, 0.118f), 0.4f, D, ip, new Vector3(x, 0.255f, 0.47f), false);
            BhcDon(Kutu(acik, "Tas1", new Vector3(0.12f, 0.06f, 0.09f), 0.45f, D, BhcTas, new Vector3(-0.7f, 0.03f, 0.3f), true), new Vector3(0, 30f, 0));
            BhcDon(Kutu(acik, "Tas2", new Vector3(0.11f, 0.06f, 0.1f), 0.45f, D, BhcTas, new Vector3(0.68f, 0.03f, -0.28f), true), new Vector3(0, 70f, 0));
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "ortu"; d.tekSefer = true; d.acik = false;
            d.acikGorunum = acik.gameObject; d.kapaliGorunum = kapali.gameObject;
            var o = k.gameObject.AddComponent<B4_KumOrtusu>(); o.ustYuva = uy; o.kumRengi = new Color(0.93f, 0.83f, 0.60f);
            Kaydet(k, "Esya/B4_KumOrtusu");
        }

        /// El küreği (28 cm; çocuğun elinde görsel). Uzun ekseni x, ucu -x (sivri ağız), Tutamak tahta sapın ortasında.
        static void B4ElKuregiKur()
        {
            var k = new GameObject("B4_ElKuregi").transform;
            Color tahta = new(0.66f, 0.46f, 0.30f), demir = new(0.52f, 0.58f, 0.56f);
            Kutu(k, "Sap", new Vector3(0.11f, 0.03f, 0.03f), 0.5f, Kutu3B.Malzeme.Duz, tahta, new Vector3(0.085f, 0, 0));
            Kutu(k, "Halka", new Vector3(0.012f, 0.034f, 0.034f), 0.4f, Kutu3B.Malzeme.Plastik, demir * 0.85f, new Vector3(0.026f, 0, 0));
            Kutu(k, "Bogaz", new Vector3(0.04f, 0.012f, 0.012f), 0.4f, Kutu3B.Malzeme.Plastik, demir, new Vector3(0.002f, 0.006f, 0));
            Kutu(k, "Agiz", new Vector3(0.11f, 0.008f, 0.06f), 0.45f, Kutu3B.Malzeme.Plastik, demir, new Vector3(-0.07f, 0.01f, 0));
            BhcDon(Kutu(k, "Uc", new Vector3(0.042f, 0.008f, 0.042f), 0.3f, Kutu3B.Malzeme.Plastik, demir, new Vector3(-0.128f, 0.01f, 0)), new Vector3(0, 45f, 0));
            Kutu(k, "Toprak", new Vector3(0.05f, 0.01f, 0.04f), 0.5f, Kutu3B.Malzeme.Duz, BhcToprak, new Vector3(-0.1f, 0.016f, 0.005f));
            var tut = new GameObject("Tutamak").transform; tut.SetParent(k, false); tut.localPosition = new Vector3(0.085f, 0, 0);
            Kaydet(k, "Esya/B4_ElKuregi");
        }

        /// Hortum tabancası (çocuğun elinde görsel; 18 cm). Namlu ucu -x; kabzadan arkaya kısa hortum parçası sarkar.
        static void B4HortumTabancasiKur()
        {
            var k = new GameObject("B4_HortumTabancasi").transform;
            Color govde = new(0.38f, 0.56f, 0.46f), uc = new(0.90f, 0.72f, 0.32f);
            Kutu(k, "Namlu", new Vector3(0.15f, 0.034f, 0.034f), 0.45f, Kutu3B.Malzeme.Plastik, govde, new Vector3(-0.03f, 0.03f, 0));
            Kutu(k, "Uc", new Vector3(0.035f, 0.042f, 0.042f), 0.45f, Kutu3B.Malzeme.Plastik, uc, new Vector3(-0.115f, 0.03f, 0));
            BhcDon(Kutu(k, "Kabza", new Vector3(0.036f, 0.1f, 0.03f), 0.45f, Kutu3B.Malzeme.Plastik, govde, new Vector3(0.03f, -0.02f, 0)), new Vector3(0, 0, -14f));
            BhcDon(Kutu(k, "Tetik", new Vector3(0.012f, 0.05f, 0.02f), 0.45f, Kutu3B.Malzeme.Plastik, uc, new Vector3(-0.005f, -0.005f, 0)), new Vector3(0, 0, 10f));
            BhcDon(Kutu(k, "Hortum", new Vector3(0.03f, 0.03f, 0.2f), 0.5f, Kutu3B.Malzeme.Plastik, BhcHortumRengi, new Vector3(0.06f, -0.13f, 0.06f)), new Vector3(55f, 20f, 0));
            var tut = new GameObject("Tutamak").transform; tut.SetParent(k, false); tut.localPosition = new Vector3(0.03f, -0.02f, 0);
            Kaydet(k, "Esya/B4_HortumTabancasi");
        }

        /// İki büyük boş toprak saksı (gövde 34 cm) + küçük saksı: biri dik, biri ters (kule başlamış, üstünde küçük saksı).
        /// Etkilesimli "saksilar": çocuk bunları üst üste dizip denizliğe tırmanacak.
        static void B4BuyukSaksiKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            var k = new GameObject("B4_BuyukSaksi").transform;
            Vector2[] buyuk = { new(0, 0), new(0.12f, 0), new(0.165f, 0.3f), new(0.18f, 0.305f), new(0.18f, 0.335f), new(0.165f, 0.338f), new(0.152f, 0.31f), new(0.11f, 0.035f), new(0, 0.035f) };
            Vector2[] kucuk = { new(0, 0), new(0.07f, 0), new(0.098f, 0.17f), new(0.106f, 0.172f), new(0.106f, 0.19f), new(0.096f, 0.192f), new(0.088f, 0.175f), new(0.064f, 0.02f), new(0, 0.02f) };
            BhcCanak(k, "Saksi1", buyuk, B4Kiremit, new Vector3(-0.2f, 0, 0));
            var ters = BhcCanak(k, "Saksi2", buyuk, B4Kiremit * 0.95f, new Vector3(0.22f, 0.338f, 0.06f));
            ters.transform.localEulerAngles = new Vector3(180f, 0, 0);
            BhcCanak(k, "Saksi3", kucuk, B4Kiremit * 1.04f, new Vector3(0.22f, 0.338f, 0.06f));
            // dökülmüş toprak topakları (yerde)
            Kutu(k, "Topak1", new Vector3(0.07f, 0.025f, 0.05f), 0.5f, D, BhcToprak, new Vector3(-0.42f, 0.012f, -0.1f), false);
            Kutu(k, "Topak2", new Vector3(0.05f, 0.02f, 0.04f), 0.5f, D, BhcToprak, new Vector3(0.02f, 0.01f, -0.2f), false);
            foreach (var (c, s) in new[] { (new Vector3(-0.2f, 0.17f, 0), new Vector3(0.36f, 0.34f, 0.36f)), (new Vector3(0.22f, 0.17f, 0.06f), new Vector3(0.36f, 0.34f, 0.36f)), (new Vector3(0.22f, 0.435f, 0.06f), new Vector3(0.21f, 0.19f, 0.21f)) })
            {
                var col = k.gameObject.AddComponent<BoxCollider>(); col.center = c; col.size = s;
            }
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "saksilar";
            Kaydet(k, "Mobilya/B4_BuyukSaksi");
        }

        /// Alt kat penceresinin açılır kanatları (Sv27; pencerenin ön ortasına konur: 1,35 / 1,8 / 2,5). Kapalıyken odadaki pencere görünür;
        /// dokununca (tek sefer) iki kanat dışarı açılır, içerisi karanlık, perde toplu. Dokunma alanı pencerenin üst yarısı
        /// (denizlikteki kedi ve eşyaların dokunuşunu kapmasın; Ignore Raycast katmanı: yol haritasına girmez).
        static void B4PencereKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color beyaz = new(0.96f, 0.95f, 0.92f), cam = new(0.46f, 0.60f, 0.66f);
            var k = new GameObject("B4_Pencere").transform;
            var kapali = Bos("Kapali", k, Vector3.zero, 0);
            Kutu(kapali, "Mandal", new Vector3(0.03f, 0.06f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0.04f, -0.05f, -0.07f), false);
            var acik = Bos("Acik", k, Vector3.zero, 0);
            Kutu(acik, "Ic", new Vector3(0.98f, 0.88f, 0.012f), 0.05f, D, new Color(0.17f, 0.15f, 0.14f), new Vector3(0, 0, -0.07f), false);
            Kutu(acik, "Perde", new Vector3(0.28f, 0.8f, 0.01f), 0.3f, D, new Color(0.90f, 0.84f, 0.72f), new Vector3(-0.32f, 0.02f, -0.078f), false);
            Kutu(acik, "PerdeBag", new Vector3(0.06f, 0.04f, 0.014f), 0.4f, D, new Color(0.70f, 0.42f, 0.36f), new Vector3(-0.22f, -0.02f, -0.08f), false);
            foreach (int y in new[] { -1, 1 })
            {
                var kanat = Bos(y < 0 ? "KanatSol" : "KanatSag", acik, new Vector3(y * 0.5f, 0.02f, -0.04f), 0);
                Kutu(kanat, "Kasa", new Vector3(0.03f, 0.86f, 0.5f), 0.1f, D, beyaz, new Vector3(0, 0, -0.25f), true);
                Kutu(kanat, "Cam", new Vector3(0.034f, 0.72f, 0.38f), 0.05f, Kutu3B.Malzeme.Plastik, cam, new Vector3(0, 0, -0.25f), false);
                Kutu(kanat, "Kayit", new Vector3(0.036f, 0.04f, 0.38f), 0.2f, D, beyaz, new Vector3(0, 0, -0.25f), false);
            }
            var dok = Bos("Dokunma", k, new Vector3(0f, 0.25f, -0.06f), 2);
            var dc = dok.gameObject.AddComponent<BoxCollider>(); dc.isTrigger = true; dc.size = new Vector3(1.0f, 0.4f, 0.1f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "pencere"; d.tekSefer = true; d.acik = false;
            d.acikGorunum = acik.gameObject; d.kapaliGorunum = kapali.gameObject;
            Kaydet(k, "Esya/B4_Pencere");
        }

        /// Oyuncak kova (19 cm, Bahçe kovasıyla aynı) + içinde gizli su yüzeyi "Su" (B4_Dolum doldurunca görünür).
        static void B4KovaKur()
        {
            var k = new GameObject("B4_Kova").transform;
            Color renk = new(0.95f, 0.72f, 0.28f), kulp = new(0.38f, 0.60f, 0.85f);
            BhcCanak(k, "Govde", new[] { new Vector2(0, 0), new Vector2(0.075f, 0), new Vector2(0.098f, 0.17f), new Vector2(0.106f, 0.172f), new Vector2(0.106f, 0.186f), new Vector2(0.094f, 0.186f), new Vector2(0.09f, 0.172f), new Vector2(0.07f, 0.02f), new Vector2(0, 0.02f) }, renk, Vector3.zero);
            Kutu(k, "KulpUst", new Vector3(0.12f, 0.012f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, kulp, new Vector3(0, 0.26f, 0), false);
            BhcDon(Kutu(k, "KulpSol", new Vector3(0.012f, 0.1f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, kulp, new Vector3(-0.08f, 0.215f, 0), false), new Vector3(0, 0, -35f));
            BhcDon(Kutu(k, "KulpSag", new Vector3(0.012f, 0.1f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, kulp, new Vector3(0.08f, 0.215f, 0), false), new Vector3(0, 0, 35f));
            var su = BhcSaydam(k, "Su", new Vector3(0.165f, 0.012f, 0.165f), BhcSuRengi, new Vector3(0, 0.16f, 0));
            su.gameObject.SetActive(false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.093f, 0); col.size = new Vector3(0.2f, 0.186f, 0.2f);
            col.sharedMaterial = FizikMalzemesi("Plastik", 0.35f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = col.center; tut.radius = 0.17f;
            Govde(k, 0.2f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "kova"; s.yaricap = 0.11f; s.boy = 0.26f; s.izBoyu = 0.28f; s.kaldirma = 0.05f; s.parcaRengi = renk;
            Kaydet(k, "Oyuncak/B4_Kova");
        }

        /// Çinko sulama kabı (gövde 23 cm, emzikli 36 cm). Üstü kubbe, ortasında doldurma ağzı; emzik +x yönünde, ucunda süzgeç;
        /// içinde gizli su yüzeyi "Su" (B4_Dolum doldurunca görünür). Kimlik "sulamaKabi" (dolunca "doluKap").
        static void B4SulamaKabiKur()
        {
            var k = new GameObject("B4_SulamaKabi").transform;
            Color koyu = B4Cinko * 0.82f; koyu.a = 1f;
            BhcCanak(k, "Govde", new[] { new Vector2(0, 0), new Vector2(0.1f, 0), new Vector2(0.106f, 0.012f), new Vector2(0.106f, 0.2f), new Vector2(0.096f, 0.222f), new Vector2(0.05f, 0.236f), new Vector2(0.046f, 0.226f), new Vector2(0, 0.226f) }, B4Cinko, Vector3.zero);
            BhcCanak(k, "Cember", new[] { new Vector2(0.104f, 0.08f), new Vector2(0.112f, 0.082f), new Vector2(0.112f, 0.1f), new Vector2(0.104f, 0.102f) }, koyu, Vector3.zero, false);
            BhcDon(Kutu(k, "Emzik", new Vector3(0.24f, 0.026f, 0.026f), 0.5f, Kutu3B.Malzeme.Plastik, B4Cinko, new Vector3(0.18f, 0.14f, 0)), new Vector3(0, 0, 38f));
            BhcDon(Kutu(k, "Suzgec", new Vector3(0.026f, 0.06f, 0.06f), 0.4f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(0.28f, 0.215f, 0)), new Vector3(0, 0, 38f));
            Kutu(k, "KulpUst", new Vector3(0.15f, 0.022f, 0.024f), 0.5f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(-0.035f, 0.3f, 0));
            Kutu(k, "KulpArka", new Vector3(0.022f, 0.1f, 0.024f), 0.5f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(-0.105f, 0.255f, 0));
            Kutu(k, "KulpOn", new Vector3(0.022f, 0.07f, 0.024f), 0.5f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(0.035f, 0.265f, 0));
            var su = BhcSaydam(k, "Su", new Vector3(0.08f, 0.01f, 0.08f), BhcSuRengi, new Vector3(0, 0.226f, 0));
            su.gameObject.SetActive(false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0.07f, 0.15f, 0); col.size = new Vector3(0.36f, 0.3f, 0.22f);
            col.sharedMaterial = FizikMalzemesi("Metal", 0.2f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0.03f, 0.15f, 0); tut.radius = 0.2f;
            Govde(k, 0.6f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "sulamaKabi"; s.yaricap = 0.15f; s.boy = 0.3f; s.izBoyu = 0.36f; s.kaldirma = 0.05f; s.parcaRengi = B4Cinko;
            Kaydet(k, "Oyuncak/B4_SulamaKabi");
        }

        /// Seramik kedi mama kabı (çap 19 cm, 5 cm) + içinde gizli mama taneleri; üstü nokta yuva "mamaKabi" (yalnız mama paketi, kalıcı).
        static void B4KediKabiKur()
        {
            var k = new GameObject("B4_KediKabi").transform;
            Color kap = new(0.70f, 0.40f, 0.34f), tane = new(0.60f, 0.40f, 0.24f);
            BhcCanak(k, "Kap", new[] { new Vector2(0, 0), new Vector2(0.075f, 0), new Vector2(0.095f, 0.05f), new Vector2(0.088f, 0.054f), new Vector2(0.072f, 0.018f), new Vector2(0, 0.018f) }, kap, Vector3.zero);
            Kutu(k, "Serit", new Vector3(0.04f, 0.012f, 0.004f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.95f, 0.88f, 0.74f), new Vector3(0, 0.03f, -0.088f), false)
                .transform.localEulerAngles = new Vector3(-20f, 0, 0);
            var mama = Bos("Mama", k, Vector3.zero, 0);
            for (int i = 0; i < 9; i++)
                Kutu(mama, "Tane" + i, new Vector3(0.022f, 0.016f, 0.02f), 0.5f, Kutu3B.Malzeme.Duz, tane * (0.92f + (i % 3) * 0.05f),
                    new Vector3(Mathf.Cos(i * 2.3f) * 0.045f, 0.028f + (i % 2) * 0.008f, Mathf.Sin(i * 1.7f) * 0.045f), false);
            mama.gameObject.SetActive(false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.027f, 0); col.size = new Vector3(0.19f, 0.054f, 0.19f);
            var y = Ekle<Yuva>(k, "UstYeri", new Vector3(0, 0.06f, 0)); y.kimlik = "mamaKabi"; y.yaricap = 0.3f; y.kalici = true; y.kabul = new[] { "mama" };
            y.isaret = B4Halka(k, new Vector3(0, 0.012f, 0), 0.55f);
            var m = k.gameObject.AddComponent<B4_MamaKabi>(); m.yuva = y; m.mama = mama.gameObject; m.taneRengi = tane;
            Kaydet(k, "Esya/B4_KediKabi");
        }

        /// Kraft kâğıt kedi maması paketi (14 x 20 x 7 cm, üstü kıvrık), önünde mavi etiket ve balık. Kimlik "mama".
        static void B4MamaPaketiKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            var k = new GameObject("B4_MamaPaketi").transform;
            Kutu(k, "Govde", new Vector3(0.14f, 0.18f, 0.07f), 0.15f, D, B4Kraft, new Vector3(0, 0.09f, 0), true);
            Kutu(k, "Kivrim", new Vector3(0.145f, 0.03f, 0.045f), 0.3f, D, B4Kraft * 0.88f, new Vector3(0, 0.19f, 0), false);
            Kutu(k, "Etiket", new Vector3(0.1f, 0.08f, 0.004f), 0.2f, D, new Color(0.36f, 0.52f, 0.62f), new Vector3(0, 0.09f, -0.036f), false);
            Kutu(k, "Balik", new Vector3(0.05f, 0.022f, 0.004f), 0.5f, D, new Color(0.92f, 0.66f, 0.38f), new Vector3(-0.008f, 0.09f, -0.039f), false);
            BhcDon(Kutu(k, "Kuyruk", new Vector3(0.02f, 0.02f, 0.004f), 0.2f, D, new Color(0.92f, 0.66f, 0.38f), new Vector3(0.025f, 0.09f, -0.039f), false), new Vector3(0, 0, 45f));
            Kutu(k, "Tane", new Vector3(0.018f, 0.014f, 0.004f), 0.5f, D, new Color(0.60f, 0.40f, 0.24f), new Vector3(-0.03f, 0.06f, -0.039f), false);
            KucukEsya(k, "mama", new Vector3(0, 0.1f, 0), new Vector3(0.14f, 0.2f, 0.07f), 0.14f, 0.3f, FizikMalzemesi("Kumas", 0.05f, 0.9f), B4Kraft);
            Kaydet(k, "Esya/B4_MamaPaketi");
        }

        /// İpteki çarşaf (70 x 80 cm, iki kat): kök çarşafın ortasında; asılıyken yerinde sabit, rüzgârda dalgalanır (B4_Carsaf).
        /// Tutulunca katlanmış bohçaya (30 x 24 cm) döner. Kimlik "carsaf". İnce yüzü x (ip boyunca z).
        static void B4CarsafKur()
        {
            const Kutu3B.Malzeme D = Kutu3B.Malzeme.Duz;
            Color serit = new(0.56f, 0.70f, 0.80f), mandal = new(0.95f, 0.78f, 0.35f);
            var k = new GameObject("B4_Carsaf").transform;
            var asili = Bos("Asili", k, Vector3.zero, 0);
            var dalga = Bos("Dalga", asili, new Vector3(0, 0.4f, 0), 0); // ipten sallanır
            Kutu(dalga, "Kumas", new Vector3(0.016f, 0.8f, 0.7f), 0.05f, D, B4Carsaf, new Vector3(0, -0.4f, 0), true);
            foreach (float z in new[] { -0.26f, 0.26f })
                Kutu(dalga, "Serit", new Vector3(0.018f, 0.8f, 0.05f), 0.1f, D, serit, new Vector3(0, -0.4f, z), false);
            Kutu(dalga, "Kat", new Vector3(0.02f, 0.035f, 0.7f), 0.3f, D, B4Carsaf * 0.94f, new Vector3(0, -0.015f, 0), false);
            foreach (float z in new[] { -0.3f, 0.3f })
                Kutu(asili, "Mandal", new Vector3(0.016f, 0.05f, 0.012f), 0.3f, Kutu3B.Malzeme.Plastik, mandal, new Vector3(0, 0.41f, z), false);
            var katli = Bos("Katli", k, Vector3.zero, 0);
            Kutu(katli, "Bohca", new Vector3(0.3f, 0.08f, 0.24f), 0.35f, D, B4Carsaf, Vector3.zero, true);
            Kutu(katli, "Serit", new Vector3(0.302f, 0.082f, 0.04f), 0.35f, D, serit, new Vector3(0, 0, 0.06f), false);
            katli.gameObject.SetActive(false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = Vector3.zero; col.size = new Vector3(0.05f, 0.8f, 0.7f);
            col.sharedMaterial = FizikMalzemesi("Kumas", 0.05f, 0.9f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.radius = 0.3f;
            Govde(k, 0.5f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "carsaf"; s.yerindeSabit = true; s.yaricap = 0.35f; s.boy = 0.8f; s.izBoyu = 0.45f;
            s.kaldirma = 0.08f; s.parcaRengi = B4Carsaf; s.tutus = SurukleEsya.TutusTuru.Kucak;
            var c = k.gameObject.AddComponent<B4_Carsaf>(); c.asili = asili.gameObject; c.katli = katli.gameObject; c.dalga = dalga; c.govde = col;
            c.katliBoyut = new Vector3(0.3f, 0.08f, 0.24f);
            Kaydet(k, "Esya/B4_Carsaf");
        }

        /// Yağmur: 40 damlalık havuz (ince, yarı saydam, 13 cm çizgi) + B4_Yagmur (kararma, gök gürültüsü, damla döngüsü).
        static void B4YagmurKur()
        {
            var k = new GameObject("B4_Yagmur").transform;
            var havuz = Bos("Damlalar", k, Vector3.zero, 2);
            var damlaRengi = new Color(0.70f, 0.82f, 0.95f, 0.55f);
            for (int i = 0; i < 40; i++)
            {
                var d = BhcSaydam(havuz, "Damla" + i, new Vector3(0.012f, 0.13f, 0.012f), damlaRengi, new Vector3(0, 3.4f, 0));
                d.gameObject.layer = 2;
                d.gameObject.SetActive(false);
            }
            var y = k.gameObject.AddComponent<B4_Yagmur>(); y.damlalar = havuz;
            Kaydet(k, "Esya/B4_Yagmur");
        }

        // ================================================================ Sv26: Bahçe — Kum Havuzu
        /// Güdü: çocuğun elinde el küreği; tarhtaki çiçekleri kazacak. Kum havuzu brandayla örtülü, kova kulübenin yanında.
        /// Doğru (F2 + F12, 2 adım): brandaya dokun (kum açılır) → çocuk kum havuzuna koşar ama kovasız kale olmaz →
        /// kovayı kuma koy → kale kurar. Yanlış (makul): kovayı kapalı brandanın üstüne koymak, kovayı çocuğa ya da tarha vermek
        /// (çiçek toprağıyla doldurur), geç kalmak. Gizli: plaj topunu çocuğa ver (kürek unutulur).
        static void Sv26(BolumVerisi b)
        {
            var cicek = B4Simge("b4Cicek"); var kova = B4Simge("b4Kova");
            Color kazRenk = new(0.62f, 0.42f, 0.28f), kumRenk = new(0.86f, 0.66f, 0.32f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv26.gorev", "Elinde kürek, gözü papatyalarda: tarhı kazacak!");
            b.gorevSimge = cicek;
            b.bitisYazisi = new Metin("sv26.bitis", "Kum kalesi yükseldi, papatyalar yerinde!");
            b.oda = Prefab("Oda/Bahce");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3"); b.odaSiniri = BhcSinir;
            b.cocukElinde = Prefab("Esya/B4_ElKuregi"); b.gece = false;
            b.yerlesimler = new[]
            {
                // kum havuzu ve brandası (aynı yere; branda havuzun kum yuvasını kapalıyken kapatır)
                B4Yer("Mobilya/BahceKumHavuzu", new Vector3(0.75f, 0, -1.65f)),
                B4Yer("Esya/B4_KumOrtusu", new Vector3(0.75f, 0, -1.65f)),
                B4Yer("Esya/B4_TarhYeri", new Vector3(1.4f, 0.13f, 2.25f)),
                // kova kulübenin önünde (köpeğin su kovası sanılır), top kulübenin solunda (gizli yol)
                B4Yer("Oyuncak/B4_Kova", new Vector3(-1.3f, 0, 1.55f), 20f),
                B4Yer("Oyuncak/BahceTopu", new Vector3(-2.2f, 0.005f, 0.95f)),
                // süs: bank, çamaşır ipi (çözümü değiştirmez)
                B4Yer("Mobilya/BahceBanki", new Vector3(2.15f, 0, 1.05f), 90f),
                B4Yer("Mobilya/BahceCamasirIpi", new Vector3(2.2f, 0, -0.85f)),
                B4Yer("Esya/B4_Bahce", Vector3.zero),
            };
            b.cocukYeri = new Vector3(-1.55f, 0, -0.9f); b.cocukAci = 43f;
            b.ilkDurum = "kaz";

            Gecis Top() => B4Koy("top", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv26.bitis.top", "Plaj topunu kaptı, kürek unutuldu: papatyalar yerinde!");
            Gecis KovaCocuk() => B4Koy("kova", "cocuk", Sonuc.Kaza, kaza: "kovaTarh", hemen: true);
            Gecis KovaTarh() => B4Koy("kova", "tarh", Sonuc.Kaza, kaza: "kovaTarh");
            b.durumlar = new[]
            {
                new Durum
                {
                    // kürekle tarha: kapıya giden taşların yanından geçer; yaklaşınca 20 sn ağır çekim
                    kimlik = "kaz", niyetSimge = cicek, niyetRenk = kazRenk, hedef = "tarh", yaklasma = 0.55f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tarhKazdi",
                    gecisler = new[]
                    {
                        B4Dokun("ortu", "acik", Sonuc.SonrakiDurum, "kum"),
                        // kova kapalı brandanın üstünde: kum yok, kovayı alır, tarha döner (bekleyen kaza: kova alınırsa düzelir)
                        B4Koy("kova", "ortuUstu", Sonuc.Kaza, kaza: "ortuKova"),
                        KovaCocuk(), KovaTarh(), Top(),
                    },
                    ipucuEsya = "ortu", ipucuYazisi = new Metin("sv26.ipucu.ortu", "Kum havuzunun brandasına dokun: kum açılsın."),
                },
                new Durum
                {
                    // kum açıldı: küreği kapıp havuza koşar; kova yoksa kale olmaz, kumu tarha taşır
                    planYazisi = new Metin("sv26.plan.kum", "Kum açıldı! Havuza koşuyor... ama kovasız kale olmaz."),
                    kimlik = "kum", niyetSimge = kova, niyetRenk = kumRenk, hedef = "kum", yaklasma = 0.65f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kovaYok",
                    gecisler = new[] { B4Koy("kova", "kum", Sonuc.SonrakiDurum, "kale"), KovaCocuk(), KovaTarh(), Top() },
                    ipucuEsya = "kova", ipucuYer = "kum", ipucuYazisi = new Metin("sv26.ipucu.kova", "Kulübenin önündeki kovayı kumun içine koy."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv26.plan.kale", "Kova kumda: kale yapmaya koşuyor!"),
                    kimlik = "kale", niyetSimge = kova, niyetRenk = kumRenk, hedef = "kum", yaklasma = 0.65f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "tarhKazdi", yazi = new Metin("sv26.kaza.tarhKazdi", "Kürek iş başında: tarh kazı alanına döndü, papatyalar havada uçuştu!"), nereye = "tarh", yaklasma = 0.5f },
                new Kaza { kimlik = "kovaTarh", yazi = new Metin("sv26.kaza.kovaTarh", "Kovayı kaptı, çiçek toprağıyla doldurdu: tarhın ortasında çamurdan kale!"), nereye = "tarh", yaklasma = 0.5f },
                new Kaza { kimlik = "ortuKova", yazi = new Metin("sv26.kaza.ortuKova", "Kova brandanın üstünde, kum altında: kovayı kaptı, kumu bulamadı, tarha koştu!"), nereye = "tarh", yaklasma = 0.5f },
                new Kaza { kimlik = "kovaYok", yazi = new Metin("sv26.kaza.kovaYok", "Kum var, kova yok: kürekle kumu tarha taşıdı, papatyalar kuma gömüldü!"), nereye = "tarh", yaklasma = 0.5f },
            };
        }

        // ================================================================ Sv27: Bahçe — Kedi Denizlikte
        /// Güdü: kedi pencere denizliğinde (1,35 m) güneşleniyor; çocuk büyük boş saksıları üst üste dizip yanına tırmanacak.
        /// Doğru (F3): banktaki yumağı yere (çime, kuma, tarha, alçağa) at → kedi denizlikten atlar, yumağa koşar; çocuk oyuna katılır.
        /// Yanlış (makul): yumağı çocuğa vermek (kediye sallar, kedi üstüne atlar), kovayı vermek (kuleye basamak yapar), geç kalmak.
        /// Etkisiz: yumağı denizliğe koymak (kedi patiyle yoklar, inmez). Gizli: pencereye dokun → kanatlar açılır, kedi içeri süzülür.
        static void Sv27(BolumVerisi b)
        {
            var kedi = Sprite_("Simgeler/kedi") ?? B4Simge("kalp"); var saksi = Sprite_("Simgeler/saksi") ?? kedi; var kalp = Sprite_("Simgeler/kalp");
            Color tirmanRenk = new(0.80f, 0.46f, 0.31f), oyunRenk = new(0.66f, 0.52f, 0.86f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv27.gorev", "Kedi denizlikte: saksıları üst üste dizip yanına tırmanacak!");
            b.gorevSimge = kedi;
            b.bitisYazisi = new Metin("sv27.bitis", "Kedi indi, kule kurulmadı: ikisi de çimde yuvarlanıyor!");
            b.oda = Prefab("Oda/Bahce");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3"); b.odaSiniri = BhcSinir;
            b.cocukElinde = null; b.gece = false;
            b.yerlesimler = new[]
            {
                // kedi denizlikte (pencerenin önünde, yan dönmüş oturuyor); pencerenin açılır kanatları
                B4Yer("Karakter/Kedi", new Vector3(1.5f, BhcDenizlikUst + 0.001f, 2.37f), -90f, durum: "oturuyor"),
                B4Yer("Esya/B4_Pencere", new Vector3(1.35f, 1.8f, 2.5f)),
                B4Yer("Esya/B4_DenizlikKedisi", Vector3.zero),
                // büyük boş saksılar tarhın önünde (kule başlamış); tarh yuvası
                B4Yer("Mobilya/B4_BuyukSaksi", new Vector3(0.75f, 0, 1.6f), 10f),
                B4Yer("Esya/B4_TarhYeri", new Vector3(1.4f, 0.13f, 2.25f)),
                // bankta yumak; kum havuzunda kova
                B4Yer("Mobilya/BahceBanki", new Vector3(2.15f, 0, 1.05f), 90f),
                B4Yer("Oyuncak/Yumak", new Vector3(2.12f, 0.5f, 1.25f)),
                B4Yer("Mobilya/BahceKumHavuzu", new Vector3(0.75f, 0, -1.65f)),
                B4Yer("Oyuncak/B4_Kova", new Vector3(0.48f, 0.115f, -1.55f)),
                B4Yer("Mobilya/BahceCamasirIpi", new Vector3(2.2f, 0, -0.85f)),
                B4Yer("Esya/B4_Bahce", Vector3.zero),
            };
            b.cocukYeri = new Vector3(-1.2f, 0, -0.8f); b.cocukAci = 39f;
            b.ilkDurum = "kule";

            var g = new List<Gecis>();
            foreach (var y in new[] { "yer", "alcak", "kum", "tarh" }) g.Add(B4Koy("yumak", y, Sonuc.SonrakiDurum, "oyna"));
            g.Add(B4Koy("yumak", "cocuk", Sonuc.Kaza, kaza: "yumakCocuk", hemen: true));
            g.Add(B4Koy("kova", "cocuk", Sonuc.Kaza, kaza: "kovaBasamak", hemen: true));
            g.Add(B4Dokun("pencere", "acik", Sonuc.Basari, gizli: true));
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kule", niyetSimge = saksi, niyetRenk = tirmanRenk, hedef = "saksilar", yaklasma = 0.5f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "saksiKule",
                    gecisler = g.ToArray(),
                    ipucuEsya = "yumak", ipucuYer = "yer", ipucuYazisi = new Metin("sv27.ipucu.yumak", "Banktaki yumağı yere, çimenin üstüne at: kedi peşinden iner."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv27.plan.oyna", "Kedi indi, yumağın peşinde! Çocuk da oyuna koşuyor."),
                    kimlik = "oyna", niyetSimge = kalp, niyetRenk = oyunRenk, hedef = "kedi", yaklasma = 0.55f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "saksiKule", yazi = new Metin("sv27.kaza.saksiKule", "Saksıları üst üste dizdi, tırmandı... kule sallandı, çocuk tarhın ortasına oturdu!"), nereye = "saksilar", yaklasma = 0.45f },
                new Kaza { kimlik = "yumakCocuk", yazi = new Metin("sv27.kaza.yumakCocuk", "Yumağı kediye salladı: kedi tepeden üstüne atladı, ikisi birden tarha yuvarlandı!"), nereye = "tarh", yaklasma = 0.5f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "kovaBasamak", yazi = new Metin("sv27.kaza.kovaBasamak", "Kovayı ters çevirip kuleye ekledi: kule daha yüksek, düşüş daha gürültülü!"), nereye = "saksilar", yaklasma = 0.45f },
            };
        }

        // ================================================================ Sv28: Bahçe — Hortum Saldırısı
        /// Güdü: musluk açık, çocuğun elinde hortum tabancası (su fışkırıyor); kapı açık: içeriyi, holü sulayacak.
        /// Doğru (F10 tersi, sıra önemli): 1) musluğa dokun → su kesilir; çocuk musluğu yeniden açmaya gider. 2) kolu sök → çocuk kolu arar;
        /// kolu denizliğe (ya da yükseğe) sakla → başarı. Yanlış (makul): su açıkken kolu sökmek (kolsuz musluk kapanmaz: hemen),
        /// kapıyı kapatmak (kol tam boyunda), kolu alçağa / çocuğa bırakmak, kolu musluğa geri takmak. Gizli: kovayı ver (bahçede su oyunu).
        static void Sv28(BolumVerisi b)
        {
            var hortum = B4Simge("b4Hortum");
            Color suRenk = new(0.36f, 0.62f, 0.85f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv28.gorev", "Elinde hortum, gözü açık kapıda: içeriyi sulayacak!");
            b.gorevSimge = hortum;
            b.bitisYazisi = new Metin("sv28.bitis", "Hortum bahçede kaldı, hol kupkuru!");
            b.oda = Prefab("Oda/Bahce");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3"); b.odaSiniri = BhcSinir;
            b.cocukElinde = Prefab("Esya/B4_HortumTabancasi"); b.gece = false;
            b.yerlesimler = new[]
            {
                // musluğun kolu milinde takılı (B4_BahceHortum yerine oturtur, su açık başlar); düzenleyici koldan SONRA kurulur
                B4Yer("Esya/BahceMuslukKolu", BhcMuslukYeri + new Vector3(0f, 0.155f, -0.12f)),
                B4Yer("Esya/B4_BahceHortum", Vector3.zero),
                // süs ve gizli yol: kum havuzunda kova; bank ve paspas, çamaşır ipi
                B4Yer("Mobilya/BahceKumHavuzu", new Vector3(0.75f, 0, -1.65f)),
                B4Yer("Oyuncak/B4_Kova", new Vector3(0.48f, 0.115f, -1.55f)),
                B4Yer("Mobilya/BahceBanki", new Vector3(2.15f, 0, 1.05f), 90f),
                B4Yer("Esya/BahcePaspas", new Vector3(2.12f, 0.465f, 1.05f), 90f),
                B4Yer("Mobilya/BahceCamasirIpi", new Vector3(2.2f, 0, -0.85f)),
            };
            // hortumun ucunda (fıskiyenin yeri), yüzü açık kapıya
            b.cocukYeri = new Vector3(0.6f, 0, 0.55f); b.cocukAci = 324f;
            b.ilkDurum = "sula";

            Gecis Kapi() => B4Dokun("kapi", "kapali", Sonuc.Kaza, kaza: "kapiSu");
            Gecis Kova() => B4Koy("kova", "cocuk", Sonuc.Basari, gizli: true, alir: true);
            var kolSakla = new IpucuAdim("muslukKolu", "denizlik", new Metin("sv28.ipucu.kol", "Musluğun kolunu sök, pencerenin denizliğine sakla."));
            b.durumlar = new[]
            {
                new Durum
                {
                    // su açık: hortumla kapıya; kapıya yaklaşınca 20 sn ağır çekim
                    kimlik = "sula", niyetSimge = hortum, niyetRenk = suRenk, hedef = "kapi", yaklasma = 0.45f, hizCarpani = 0.7f,
                    agirCekim = 20f, agirCekimMesafe = 1.8f, varinca = Varis.Kaza, sureDolunca = "holYagmur",
                    gecisler = new[]
                    {
                        B4Dokun("musluk", "kapali", Sonuc.SonrakiDurum, "musluk"),
                        // sıra yanlış: su açıkken kol sökülürse musluk kapanmaz (kolsuz)
                        new Gecis { olay = OlayTuru.Alindi, esya = "muslukKolu", sonuc = Sonuc.Kaza, kaza = "kolsuzSu", hemen = true },
                        Kapi(), Kova(),
                    },
                    ipucuEsya = "musluk", ipucuYazisi = new Metin("sv28.ipucu.musluk", "Önce suyu kes: musluğa dokun."),
                },
                new Durum
                {
                    // su kesildi: musluğu yeniden açmaya gider
                    planYazisi = new Metin("sv28.plan.musluk", "Su kesildi! Musluğu yeniden açmaya gidiyor."),
                    kimlik = "musluk", niyetSimge = hortum, niyetRenk = suRenk, hedef = "musluk", yaklasma = 0.42f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "yenidenActi",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Alindi, esya = "muslukKolu", sonuc = Sonuc.SonrakiDurum, sonraki = "kol" },
                        // kol plan değişirken (1 sn) sökülüp bırakıldıysa: yükseğe saklandıysa başarı, başka yerdeyse çocuk onu arar
                        B4Koy("muslukKolu", "denizlik", Sonuc.Basari),
                        B4Koy("muslukKolu", "yuksek", Sonuc.Basari),
                        B4Koy("muslukKolu", null, Sonuc.SonrakiDurum, "kol"),
                        B4Dokun("musluk", "acik", Sonuc.SonrakiDurum, "sula"),
                        Kapi(), Kova(),
                    },
                    ipucuAdimlari = new[] { kolSakla },
                },
                new Durum
                {
                    // kol yok: kolu arar (kol nereye konursa oraya yönelir)
                    planYazisi = new Metin("sv28.plan.kol", "Musluğun kolu nerede? Kolu arıyor!"),
                    kimlik = "kol", niyetSimge = hortum, niyetRenk = suRenk, hedef = "muslukKolu", yaklasma = 0.35f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kolBuldu",
                    gecisler = new[]
                    {
                        B4Koy("muslukKolu", "denizlik", Sonuc.Basari),
                        B4Koy("muslukKolu", "yuksek", Sonuc.Basari),
                        B4Koy("muslukKolu", "cocuk", Sonuc.Kaza, kaza: "kolBuldu", hemen: true),
                        Kapi(), Kova(),
                    },
                    ipucuAdimlari = new[] { kolSakla },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "holYagmur", yazi = new Metin("sv28.kaza.holYagmur", "Hortum içeride: hol yağmur ormanı oldu, ayakkabılar yüzüyor!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kolsuzSu", yazi = new Metin("sv28.kaza.kolsuzSu", "Kol elde kaldı, su açık kaldı: musluk kapanmıyor, hortum içeri daldı!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kapiSu", yazi = new Metin("sv28.kaza.kapiSu", "Kapı kolu tam boyuna göre: açtı, hortumla içeri daldı!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "yenidenActi", yazi = new Metin("sv28.kaza.yenidenActi", "Musluğu yeniden açtı: fışşş! Hortum holü baştan suladı!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kolBuldu", yazi = new Metin("sv28.kaza.kolBuldu", "Kolu buldu, taktı, sonuna kadar açtı: hol göle döndü!"), nereye = "evHalisi", yaklasma = 0.15f },
            };
        }

        // ================================================================ Sv29: Bahçe — Mama Kabı
        /// Güdü: bankta kedi maması paketi; çocuk "balıklı kurabiye" sanıp yiyecek. Kedi boş kabının yanında bekliyor.
        /// Doğru (F13 + F3): paketi kedinin kabına koy → paket kaba dökülür, kedi yemeye koşar, çocuk izler.
        /// Yanlış (makul): paketi çocuğa vermek (çıtır çıtır), denizliğe / yükseğe saklamak (kedi sıçrar, devirir), geç kalmak.
        /// Gizli: denizlikteki elmayı çocuğa ver (gerçek atıştırmalık).
        static void Sv29(BolumVerisi b)
        {
            var mama = B4Simge("b4Mama"); var kalp = Sprite_("Simgeler/kalp");
            Color mamaRenk = new(0.85f, 0.55f, 0.30f), izleRenk = new(0.66f, 0.52f, 0.86f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv29.gorev", "Kedi maması mı? Çocuğa göre balıklı kurabiye!");
            b.gorevSimge = mama;
            b.bitisYazisi = new Metin("sv29.bitis", "Mama kapta, kedi tok, çocuk mutlu!");
            b.oda = Prefab("Oda/Bahce");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3"); b.odaSiniri = BhcSinir;
            b.cocukElinde = null; b.gece = false;
            b.yerlesimler = new[]
            {
                // bankta mama paketi; evin dibinde boş kedi kabı, yanında bekleyen kedi
                B4Yer("Mobilya/BahceBanki", new Vector3(2.15f, 0, 1.05f), 90f),
                B4Yer("Esya/B4_MamaPaketi", new Vector3(2.12f, 0.445f, 1.2f), 90f),
                B4Yer("Esya/B4_KediKabi", new Vector3(0.4f, 0, 1.7f)),
                B4Yer("Karakter/Kedi", new Vector3(0.82f, 0.01f, 1.72f), -90f, durum: "oturuyor"),
                // denizlikte elma (gizli yol; çocuk yetişemez, oyuncu indirir)
                B4Yer("Esya/MtfElma", new Vector3(1.75f, BhcDenizlikUst + 0.001f, 2.37f), 20f),
                // süs
                B4Yer("Mobilya/BahceKumHavuzu", new Vector3(0.75f, 0, -1.65f)),
                B4Yer("Mobilya/BahceCamasirIpi", new Vector3(2.2f, 0, -0.85f)),
                B4Yer("Esya/B4_Bahce", Vector3.zero),
            };
            b.cocukYeri = new Vector3(-1.0f, 0, -1.2f); b.cocukAci = 52f;
            b.ilkDurum = "mama";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "mama", niyetSimge = mama, niyetRenk = mamaRenk, hedef = "mama", yaklasma = 0.45f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "mamaYedi",
                    gecisler = new[]
                    {
                        B4Koy("mama", "mamaKabi", Sonuc.SonrakiDurum, "izle"),
                        B4Koy("mama", "cocuk", Sonuc.Kaza, kaza: "mamaCocuk", hemen: true),
                        // yukarı saklamak: çocuk yetişemez ama kedi yetişir, paketi devirir (çocuk dibine gider)
                        B4Koy("mama", "denizlik", Sonuc.Kaza, kaza: "kediDevirdi"),
                        B4Koy("mama", "yuksek", Sonuc.Kaza, kaza: "kediDevirdi"),
                        B4Koy("elma", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv29.bitis.elma", "Elmayı kıtır kıtır yedi: mama da kediye kaldı!"),
                    },
                    ipucuEsya = "mama", ipucuYer = "mamaKabi", ipucuYazisi = new Metin("sv29.ipucu.mama", "Banktaki mama paketini kedinin boş kabına koy."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv29.plan.izle", "Kedi mamasına kavuştu! Çocuk onu izlemeye gidiyor."),
                    kimlik = "izle", niyetSimge = kalp, niyetRenk = izleRenk, hedef = "kedi", yaklasma = 0.75f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "mamaYedi", yazi = new Metin("sv29.kaza.mamaYedi", "Paketi açtı: çıtır çıtır! Kedi, mamasını yiyen çocuğa bakakaldı."), nereye = "mama", yaklasma = 0.4f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "mamaCocuk", yazi = new Metin("sv29.kaza.mamaCocuk", "Paketi eline verdin: ilk tadımcı o oldu, kedi sırada bekliyor!"), efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "kediDevirdi", yazi = new Metin("sv29.kaza.kediDevirdi", "Kedi denizliğe sıçradı, paketi devirdi: mamalar çocuğun önüne yağdı!"), nereye = "denizlik", yaklasma = 0.45f, efekt = KazaEfekti.KediKabarir },
            };
        }

        // ================================================================ Sv30: Bahçe — Ters Gün: Çiçek Sulama
        /// Ters Gün (yeşil balon + kalp): çocuk çiçekleri sulamak istiyor; yardım et. Musluğun kolu sepetteki havlunun altında.
        /// Doğru (F10 + F4, 3 hamle): kolu musluğa tak (su açılır, fıskiye döner) → sulama kabını fıskiyenin yanına koy (dolar)
        /// → dolan kabı çocuğa ver. Yanlış (makul): kolu çocuğa vermek (fıskiyeyi sonuna kadar açar), dolan oyuncak kovayı vermek
        /// (bir papatyanın tepesine boşaltır), yardım etmemek (çamurla "sular" / fıskiyeyi tarha sürükler).
        static void Sv30(BolumVerisi b)
        {
            var sulama = B4Simge("b4Sulama"); var kalp = Sprite_("Simgeler/kalp");
            Color yesil = B4Yesil;
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv30.gorev", "Ters Gün! Çiçekleri sulamak istiyor: ona yardım et!");
            b.gorevSimge = sulama;
            b.bitisYazisi = new Metin("sv30.bitis", "Çiçekler kana kana içti: küçük bahçıvan iş başında!");
            b.oda = Prefab("Oda/Bahce");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3"); b.odaSiniri = BhcSinir;
            b.cocukElinde = null; b.gece = false;
            b.yerlesimler = new[]
            {
                // çamaşır sepeti: üstünde havlu, havlunun altında musluk kolu
                B4Yer("Mobilya/BahceCamasirSepeti", new Vector3(1.6f, 0, -0.45f), -15f),
                B4Yer("Esya/BahceMuslukKolu", new Vector3(1.6f, 0.302f, -0.45f), 15f),
                B4Yer("Esya/BahceHavlu", new Vector3(1.6f, 0.328f, -0.45f), -15f),
                // sulama kabı kulübenin önünde; oyuncak kova kum havuzunda
                B4Yer("Oyuncak/B4_SulamaKabi", new Vector3(-1.4f, 0, 1.35f), 30f),
                B4Yer("Mobilya/BahceKumHavuzu", new Vector3(0.75f, 0, -1.65f)),
                B4Yer("Oyuncak/B4_Kova", new Vector3(0.48f, 0.115f, -1.55f)),
                // tarh ve fıskiyenin yanındaki dolum yeri
                B4Yer("Esya/B4_TarhYeri", new Vector3(1.4f, 0.13f, 2.25f)),
                B4Yer("Esya/B4_DolumYeri", new Vector3(0.92f, 0, 0.6f)),
                B4Yer("Mobilya/BahceBanki", new Vector3(2.15f, 0, 1.05f), 90f),
                B4Yer("Esya/B4_Bahce", Vector3.zero),
            };
            b.cocukYeri = new Vector3(-1.4f, 0, -1.3f); b.cocukAci = 22f;
            b.ilkDurum = "musluk";
            b.durumlar = new[]
            {
                new Durum
                {
                    // musluğa gider (kolu yok, açamaz); yardım gelmezse çamur birikintisinden "su" taşır
                    kimlik = "musluk", niyetSimge = kalp, niyetRenk = yesil, hedef = "musluk", yaklasma = 0.45f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "camurSulama",
                    gecisler = new[]
                    {
                        B4Dokun("musluk", "acik", Sonuc.SonrakiDurum, "doldur"),
                        B4Koy("muslukKolu", "cocuk", Sonuc.Kaza, kaza: "kolCocukta", hemen: true),
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("muslukKolu", "muslukYeri", new Metin("sv30.ipucu.kol", "Sepetteki havlunun altında musluğun kolu var: musluğa tak.")) },
                },
                new Durum
                {
                    // su geldi ama kap yok: fıskiyeyi tarha sürükleyecek
                    planYazisi = new Metin("sv30.plan.doldur", "Su geldi! Şimdi çiçeklere su taşıyacak bir kap lazım."),
                    kimlik = "doldur", niyetSimge = sulama, niyetRenk = yesil, hedef = "fiskiye", yaklasma = 0.5f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "fiskiyeTarh",
                    gecisler = new[]
                    {
                        B4Koy("doluKap", "cocuk", Sonuc.Basari, alir: true),
                        B4Koy("doluKova", "cocuk", Sonuc.Kaza, kaza: "kovaSel", hemen: true),
                    },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("sulamaKabi", "dolumYeri", new Metin("sv30.ipucu.kap", "Kulübenin önündeki sulama kabını dönen fıskiyenin yanına koy: dolsun.")),
                        new IpucuAdim("doluKap", "cocuk", new Metin("sv30.ipucu.ver", "Dolan sulama kabını çocuğa ver.")),
                    },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "camurSulama", yazi = new Metin("sv30.kaza.camurSulama", "Musluk açılmadı: çiçeklere çamur birikintisinden avuç avuç 'su' taşıdı!"), nereye = "tarh", yaklasma = 0.5f },
                new Kaza { kimlik = "kolCocukta", yazi = new Metin("sv30.kaza.kolCocukta", "Kolu taktı, sonuna kadar çevirdi: fıskiye çılgına döndü, herkes sırılsıklam!"), nereye = "fiskiye", yaklasma = 0.5f },
                new Kaza { kimlik = "fiskiyeTarh", yazi = new Metin("sv30.kaza.fiskiyeTarh", "Kap yok diye fıskiyeyi tarhın ortasına sürükledi: çiçekler yattı, tarh göl oldu!"), nereye = "tarh", yaklasma = 0.5f },
                new Kaza { kimlik = "kovaSel", yazi = new Metin("sv30.kaza.kovaSel", "Koca kovayı tek papatyanın tepesine boşalttı: papatya yüzme öğrendi!"), nereye = "tarh", yaklasma = 0.5f },
            };
        }

        // ================================================================ Sv31: Banyo — Bonus: Islak Kedi
        /// Bonus (nefes, çoklu doğru): kedi banyonun ortasında oturuyor; çocuk onu küvette yıkayacak.
        /// Doğru yollar: raftaki lastik ördeği küvete at (ördekle oynamaya koşar) ya da çocuğa ver; sepetteki yumağı çocuğa ver
        /// (kediyle yumak oynar); gizli: aynalı dolaptaki baloncuk şişesine paspasın altındaki çubuğu tak, dokun (baloncuk kovalar).
        /// Yanlış (makul): yumağı yere / sepete / küvete atmak (kedi peşinden koşar, yakalanır), sabunu ya da çubuksuz şişeyi vermek.
        static void Sv31(BolumVerisi b)
        {
            var kedi = Sprite_("Simgeler/kedi") ?? B4Simge("kalp"); var kopuk = Sprite_("Simgeler/kopuk") ?? kedi;
            var baloncuk = Sprite_("Simgeler/baloncuk") ?? kedi; var kalp = Sprite_("Simgeler/kalp");
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv31.gorev", "Bonus! Kediyi yıkayacak: çocuğu oyala, biri yeter!");
            b.gorevSimge = kedi;
            b.bitisYazisi = new Metin("sv31.bitis", "Kedi kupkuru, banyo da öyle!");
            b.oda = Prefab("Oda/Banyo");
            b.kameraYeri = new Vector3(-1.3f, 2.4f, -1.3f); b.kameraAdi = new Metin("kam.banyo", "BANYO · KAM 3"); b.odaSiniri = BnySinir;
            b.cocukElinde = null; b.gece = false;
            b.yerlesimler = new[]
            {
                B4Yer("Mobilya/Lavabo", new Vector3(-0.35f, 0, 1.24f)),
                B4Yer("Mobilya/AynaDolabi", new Vector3(-0.35f, 1.25f, 1.39f)),
                B4Yer("Mobilya/Klozet", new Vector3(-1.12f, 0, 1.47f)),
                B4Yer("Mobilya/HavluAskisi", new Vector3(0.36f, 1.05f, 1.47f)),
                B4Yer("Mobilya/Kuvet", new Vector3(1.095f, 0, 0.67f)),
                B4Yer("Mobilya/BanyoRafi", new Vector3(1.37f, 1.55f, 0.95f)),
                B4Yer("Mobilya/CamasirSepeti", new Vector3(-1.15f, 0, 0.5f)),
                // raf: lastik ördek (çocuk yetişemez); tezgâh: sabun; sepetin üstünde yumak
                B4Yer("Oyuncak/LastikOrdek", new Vector3(1.35f, 1.567f, 0.85f), -90f),
                B4Yer("Esya/Sabun", new Vector3(-0.13f, 0.822f, 1.36f), 15f),
                B4Yer("Oyuncak/Yumak", new Vector3(-1.12f, 0.53f, 0.5f)),
                // gizli yol: aynalı dolapta baloncuk şişesi, paspasın altında üfleme çubuğu (Seviye 6 ile aynı yerler)
                B4Yer("Oyuncak/BaloncukSisesi", new Vector3(-0.45f, 1.312f, 1.38f)),
                B4Yer("Oyuncak/BaloncukCubugu", new Vector3(0.5f, 0.001f, 0.25f)),
                B4Yer("Esya/BanyoPaspasi", new Vector3(0.45f, 0.012f, 0.55f)),
                // kedi lavabonun önünde oturuyor
                B4Yer("Karakter/Kedi", new Vector3(-0.35f, 0.01f, 0.35f), 90f, durum: "oturuyor"),
            };
            b.cocukYeri = new Vector3(0.9f, 0, -0.7f); b.cocukAci = 310f;
            b.ilkDurum = "kedi";

            var g = new List<Gecis>
            {
                B4Koy("ordek", "kuvet", Sonuc.SonrakiDurum, "ordek"),
                B4Koy("ordek", "cocuk", Sonuc.Basari, alir: true),
                B4Koy("yumak", "cocuk", Sonuc.Basari, alir: true),
                B4Dokun("baloncuk", "ufuruldu", Sonuc.SonrakiDurum, "kovala", gizli: true),
                B4Koy("yumak", "kuvet", Sonuc.Kaza, kaza: "islakKedi", hemen: true),
                B4Koy("sabun", "cocuk", Sonuc.Kaza, kaza: "kopukKedi", hemen: true),
                B4Koy("sise", "cocuk", Sonuc.Kaza, kaza: "siseKedi", hemen: true),
            };
            // yumak yerde: kedi peşinden koşar, oyuna dalınca yakalanır
            foreach (var y in new[] { "yer", "alcak", "sepet", "klozet" }) g.Add(B4Koy("yumak", y, Sonuc.Kaza, kaza: "yakalandi", hemen: true));
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kedi", niyetSimge = kopuk, niyetRenk = BnyKopukMavi, hedef = "kedi", yaklasma = 0.45f, hizCarpani = 0.6f,
                    agirCekim = 20f, agirCekimMesafe = 1.2f, varinca = Varis.Kaza, sureDolunca = "kediBanyo",
                    gecisler = g.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("ordek", "kuvet", new Metin("sv31.ipucu.ordek", "Raftaki lastik ördeği küvete at: çocuk ördekle oynasın.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv31.plan.ordek", "Ördek küvette! Kedi unutuldu, ördekle oynamaya koşuyor."),
                    kimlik = "ordek", niyetSimge = kalp, niyetRenk = BnySari, hedef = "ordek", yaklasma = 0.6f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
                new Durum
                {
                    planYazisi = new Metin("sv31.plan.baloncuk", "Baloncuklar uçuşuyor: kedi de çocuk da peşinde!"),
                    kimlik = "kovala", niyetSimge = baloncuk, niyetRenk = BnyBaloncukMor, hedef = "baloncuk", yaklasma = 0.55f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kediBanyo", yazi = new Metin("sv31.kaza.kediBanyo", "Kediyi kaptı, küvete daldırdı: tıss! Kedi havluluğa tırmandı, banyo sırılsıklam!"), nereye = "kuvet", yaklasma = 0.65f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "yakalandi", yazi = new Metin("sv31.kaza.yakalandi", "Kedi yumağa dalınca yakalandı: hop küvete! Köpükten bir tüy topu çıktı!"), nereye = "kuvet", yaklasma = 0.65f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "islakKedi", yazi = new Metin("sv31.kaza.islakKedi", "Yumak küvete düştü, kedi de peşinden: sırılsıklam bir kedi, çok mutlu bir çocuk!"), nereye = "kuvet", yaklasma = 0.65f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "kopukKedi", yazi = new Metin("sv31.kaza.kopukKedi", "Sabunu kaptı: kedi köpükten bir buluta döndü, tıslayarak kaçtı!"), nereye = "kedi", yaklasma = 0.4f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "siseKedi", yazi = new Metin("sv31.kaza.siseKedi", "Çubuksuz şişeyi kedinin sırtına boşalttı: baloncuk suyuyla yıkanan ilk kedi!"), kirilan = "sise", nereye = "kedi", yaklasma = 0.4f, efekt = KazaEfekti.KediKabarir },
            };
        }

        // ================================================================ Sv32: Bahçe — Final: Yağmur Geliyor
        /// Final (zincir, 3 adım; her adım yeni 20 sn ağır çekim): gök kararıyor, yağmur başlıyor; çocuk çamura dalmak için fırsat kolluyor.
        /// 1) İpteki çarşafı çekip pelerin yapacak → çarşafı topla, sepete (ya da içeri) koy. 2) Yağmur bastırdı, çamurlu ayakla eve koşuyor
        /// → paspası kapının önüne koy (üstünde ayaklarını siler). 3) Kedi yağmurda; çocuk onu kovalayıp çamura dalacak → yumağı içeri, hole at
        /// (kedi peşinden girer, çocuk da). Yanlış (makul): çarşafı yere / denizliğe koymak, havlu vermek, kapıyı kapatmak, yumağı dışarı atmak.
        /// Erken doğru hamleler (paspas, yumak) kaza değil; sırası gelince sayılır. Gizli: son adımda havluyu ver (kediyi havluya sarıp içeri taşır).
        static void Sv32(BolumVerisi b)
        {
            var bulut = B4Simge("b4Bulut"); var ev = Sprite_("Simgeler/ev"); var kedi = Sprite_("Simgeler/kedi") ?? bulut; var kalp = Sprite_("Simgeler/kalp");
            Color yagmurRenk = new(0.45f, 0.52f, 0.70f), camurRenk = new(0.58f, 0.40f, 0.26f), kediRenk = new(0.85f, 0.55f, 0.30f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv32.gorev", "Yağmur geliyor! Çocuk çamura dalmak için fırsat kolluyor.");
            b.gorevSimge = bulut;
            b.bitisYazisi = new Metin("sv32.bitis", "Çarşaf kuru, halı temiz, kedi içeride: yağmur dışarıda kaldı!");
            b.oda = Prefab("Oda/Bahce");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3");
            b.odaSiniri = new Vector4(BhcSinir.x, BhcSinir.y, BhcSinir.z, 3.7f); // hol (kapının içi) de eşya alanı: yumak içeri atılır
            b.cocukElinde = null; b.gece = false;
            b.yerlesimler = new[]
            {
                B4Yer("Esya/B4_Yagmur", Vector3.zero),
                // çamaşır ipi ve üstünde çarşaf (ip x 2,06; 1,79 m); sepet ipten uzakta, üstünde havlu
                B4Yer("Mobilya/BahceCamasirIpi", new Vector3(2.2f, 0, -0.85f)),
                B4Yer("Esya/B4_Carsaf", new Vector3(2.06f, 1.39f, -0.3f)),
                B4Yer("Mobilya/BahceCamasirSepeti", new Vector3(1.2f, 0, 0.35f), 10f),
                B4Yer("Esya/B4_SepetYeri", new Vector3(1.2f, 0, 0.35f), 10f),
                B4Yer("Esya/BahceHavlu", new Vector3(1.2f, 0.31f, 0.35f), 10f),
                // bankta paspas ve yumak
                B4Yer("Mobilya/BahceBanki", new Vector3(2.15f, 0, 1.05f), 90f),
                B4Yer("Esya/BahcePaspas", new Vector3(2.12f, 0.465f, 0.95f), 90f),
                B4Yer("Oyuncak/Yumak", new Vector3(2.12f, 0.5f, 1.48f)),
                // kedi kulübenin yanında; holün içi (yumak/çarşaf), çamur birikintisi (işaret)
                B4Yer("Karakter/Kedi", new Vector3(-1.75f, 0.01f, 0.75f), 120f, durum: "oturuyor"),
                B4Yer("Esya/B4_EvIci", new Vector3(-0.9f, 0.016f, 3.3f)),
                B4Yer("Esya/Sv8Isaret", BhcCamurYeri, kimlik: "camur"),
                B4Yer("Esya/B4_TarhYeri", new Vector3(1.4f, 0.13f, 2.25f)),
                B4Yer("Mobilya/BahceKumHavuzu", new Vector3(0.75f, 0, -1.65f)),
                B4Yer("Oyuncak/B4_Kova", new Vector3(0.48f, 0.115f, -1.55f)),
                B4Yer("Esya/B4_BahceYagmur", Vector3.zero),
            };
            b.cocukYeri = new Vector3(-0.6f, 0, -0.3f); b.cocukAci = 90f;
            b.ilkDurum = "carsaf";

            // 1. adım: çarşaf
            var g1 = new List<Gecis> { B4Koy("carsaf", "sepet", Sonuc.SonrakiDurum, "eve"), B4Koy("carsaf", "evIci", Sonuc.SonrakiDurum, "eve") };
            foreach (var y in new[] { "yer", "alcak", "kum", "tarh" }) g1.Add(B4Koy("carsaf", y, Sonuc.Kaza, kaza: "carsafCamur"));
            g1.Add(B4Koy("carsaf", "denizlik", Sonuc.Kaza, kaza: "hayalet"));
            g1.Add(B4Koy("carsaf", "yuksek", Sonuc.Kaza, kaza: "hayalet"));
            g1.Add(B4Koy("carsaf", "cocuk", Sonuc.Kaza, kaza: "pelerin", hemen: true));
            g1.Add(B4Erken("paspas", "kapiOnu")); g1.Add(B4Erken("yumak", "evIci"));
            // 2. adım: paspas
            var g2 = new List<Gecis>
            {
                B4Koy("paspas", "kapiOnu", Sonuc.SonrakiDurum, "silin"), B4Koy("paspas", "cocuk", Sonuc.SonrakiDurum, "silin"),
                B4Koy("havlu", "cocuk", Sonuc.Kaza, kaza: "havluCamur", hemen: true),
                B4Dokun("kapi", "kapali", Sonuc.Kaza, kaza: "kapiCamur"),
                B4Erken("yumak", "evIci"),
            };
            // 3. adım: kedi
            var g3 = new List<Gecis>
            {
                B4Koy("yumak", "evIci", Sonuc.SonrakiDurum, "icerde"),
                B4Koy("havlu", "cocuk", Sonuc.Basari, gizli: true, alir: true),
                B4Koy("yumak", "cocuk", Sonuc.Kaza, kaza: "yumakCamur", hemen: true),
            };
            foreach (var y in new[] { "yer", "alcak", "kum", "tarh", "sepet" }) g3.Add(B4Koy("yumak", y, Sonuc.Kaza, kaza: "yumakCamur", hemen: true));
            b.durumlar = new[]
            {
                new Durum
                {
                    // ipteki çarşafa: pelerin yapıp çamura uçacak
                    kimlik = "carsaf", niyetSimge = bulut, niyetRenk = yagmurRenk, hedef = "carsaf", yaklasma = 0.45f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.0f, varinca = Varis.Kaza, sureDolunca = "pelerin",
                    gecisler = g1.ToArray(),
                    ipucuEsya = "carsaf", ipucuYer = "sepet", ipucuYazisi = new Metin("sv32.ipucu.carsaf", "İpteki çarşafı topla, çamaşır sepetine koy."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv32.plan.eve", "Yağmur bastırdı! Çamurlu ayaklarla eve koşuyor."),
                    kimlik = "eve", niyetSimge = ev, niyetRenk = camurRenk, hedef = "kapi", yaklasma = 0.45f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "camurHali",
                    gecisler = g2.ToArray(),
                    ipucuEsya = "paspas", ipucuYer = "kapiOnu", ipucuYazisi = new Metin("sv32.ipucu.paspas", "Banktaki paspası kapının önüne koy."),
                },
                new Durum
                {
                    // paspasa basar, ayaklarını siler (B4_BahceYagmur "silindi" yayınlar)
                    planYazisi = new Metin("sv32.plan.silin", "Paspas! Ayaklarını silip öyle girecek."),
                    kimlik = "silin", niyetSimge = kalp, niyetRenk = camurRenk, hedef = "paspas", yaklasma = 0.12f, varinca = Varis.Bekle,
                    gecisler = new[] { B4Dokun("paspas", "silindi", Sonuc.SonrakiDurum, "kedi") },
                    ipucuEsya = "paspas", ipucuYazisi = new Metin("sv32.ipucu.silin", "Ayaklarını siliyor: biraz bekle."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv32.plan.kedi", "Ayaklar temiz. Ama kedi yağmurda: onu kovalayıp çamura dalacak!"),
                    kimlik = "kedi", niyetSimge = kedi, niyetRenk = kediRenk, hedef = "kedi", yaklasma = 0.45f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kediCamur",
                    gecisler = g3.ToArray(),
                    ipucuEsya = "yumak", ipucuYer = "evIci", ipucuYazisi = new Metin("sv32.ipucu.yumak", "Banktaki yumağı açık kapıdan içeri, hole at: kedi peşinden girer."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv32.plan.icerde", "Kedi içeri daldı! Çocuk da peşinden, kupkuru."),
                    kimlik = "icerde", niyetSimge = kalp, niyetRenk = kediRenk, hedef = "kedi", yaklasma = 0.5f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "pelerin", yazi = new Metin("sv32.kaza.pelerin", "Çarşafı ipten çekti, pelerin yaptı: süper kahraman çamura uçtu!"), nereye = "camur", yaklasma = 0.3f },
                new Kaza { kimlik = "carsafCamur", yazi = new Metin("sv32.kaza.carsafCamur", "Çarşaf yerde, yağmur yağıyor: üstüne bastı, çarşaf çamur kızağı oldu!"), nereye = "carsaf", yaklasma = 0.3f },
                new Kaza { kimlik = "hayalet", yazi = new Metin("sv32.kaza.hayalet", "Islak çarşaf denizlikten kaydı, çocuğun başına düştü: çamurdaki hayalet!"), nereye = "camur", yaklasma = 0.3f },
                new Kaza { kimlik = "camurHali", yazi = new Metin("sv32.kaza.camurHali", "Çamurlu ayaklar halıya bastı: halıda yağmur sonrası patika!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "havluCamur", yazi = new Metin("sv32.kaza.havluCamur", "Havlu çamur rengi oldu, ayaklar hâlâ çamurlu: doğru halıya!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kapiCamur", yazi = new Metin("sv32.kaza.kapiCamur", "Kapı kolu tam boyuna göre: açtı, çamurla içeri daldı!"), nereye = "evHalisi", yaklasma = 0.15f },
                new Kaza { kimlik = "kediCamur", yazi = new Metin("sv32.kaza.kediCamur", "Kediyi kovaladı, ikisi birden çamura daldı: iki çamur topu!"), nereye = "camur", yaklasma = 0.3f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "yumakCamur", yazi = new Metin("sv32.kaza.yumakCamur", "Yumak dışarıda kaldı: kedi yumağın, çocuk kedinin peşinde, hepsi çamurda!"), nereye = "camur", yaklasma = 0.3f, efekt = KazaEfekti.KediKabarir },
            };
        }
    }
}
