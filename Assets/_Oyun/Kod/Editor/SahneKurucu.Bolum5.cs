using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bölüm 5 sonu ve Dünya 1 finali (yeni liste 35–40, Tasarim/Bolum_Yeniden_Tasarim.md §3e, 2026-12-14): yeni varlıklar (süt bardağı,
    /// karanlık oda + gece lambası ışığı, mutfak tavan lambası, final kutlaması) ve seviyeler: 35 Sv34 (karanlık + ışık alanı, sistem 12),
    /// 36 Yn36_Sut (yeni: ılık süt ya da ışığı söndür), 37 Sv35 (Salon E, müzik kutusu gizlisi), 38 Sv37 (L oda, ayıcık gizlisi kalktı).
    /// 39 (Sv39) değişmedi; 40F (Bolum10) Seviye08_10 dosyasında yerinde düzenlendi. Sv36 Dünya 2 yedeği.
    /// </summary>
    public static partial class SahneKurucu
    {
        static void Bolum5Prefablari() { SutBardagiKur(); KaranlikOdaKur(); OdaLambasiKur(); FinalKutlamaKur(); }

        // ------------------------------------------------------------------ varlıklar
        /// Ilık süt bardağı (11 cm, büyütme 1,4 ile): kalın dipli cam bardak (buz mavisi-gri), içinde kıvrık yüzeyli süt, üstünde
        /// yükselen üç buğu kıvrımı (yuvarlatılmış küçük parçalar). Kimlik "sut" (etiket icecek). Kök tabanda.
        static void SutBardagiKur()
        {
            var k = new GameObject("SutBardagi").transform;
            Color cam = new(0.80f, 0.87f, 0.88f), sut = new(0.97f, 0.95f, 0.89f), bugu = new(0.95f, 0.95f, 0.93f);
            B1Canak(k, "Cam", new[]
            {
                new Vector2(0f, 0.001f), new Vector2(0.027f, 0.001f), new Vector2(0.029f, 0.006f), new Vector2(0.033f, 0.078f),
                new Vector2(0.035f, 0.08f), new Vector2(0.031f, 0.081f), new Vector2(0.03f, 0.076f), new Vector2(0.025f, 0.012f), new Vector2(0f, 0.012f),
            }, cam, Vector3.zero);
            // süt: camın içini dolduran gövde, üstü hafif kubbeli (yassı disk değil)
            B1Canak(k, "Sut", new[]
            {
                new Vector2(0f, 0.012f), new Vector2(0.0245f, 0.012f), new Vector2(0.0285f, 0.066f), new Vector2(0.026f, 0.069f), new Vector2(0.012f, 0.0705f), new Vector2(0f, 0.071f),
            }, sut, Vector3.zero);
            // buğu: üç kıvrım, yukarı doğru küçülür
            Vector3[] p = { new(0.004f, 0.092f, 0f), new(-0.006f, 0.106f, 0.003f), new(0.003f, 0.12f, -0.002f) };
            for (int i = 0; i < p.Length; i++)
            {
                float r = 0.013f - i * 0.003f;
                Kutu(k, "Bugu", new Vector3(r * 1.6f, r, r * 1.2f), 0.5f, KM.Duz, bugu, p[i]).transform.localEulerAngles = new Vector3(0, i * 40f, i % 2 == 0 ? 15f : -15f);
            }
            var e = KucukEsya(k, "sut", new Vector3(0, 0.04f, 0), new Vector3(0.07f, 0.082f, 0.07f), 0.1f, 0.12f, FizikMalzemesi("Plastik", 0.35f, 0.5f), sut);
            e.tutus = SurukleEsya.TutusTuru.TekEl;
            Buyut(k, 1.4f, 0.12f);
            Kaydet(k, "Esya/SutBardagi");
        }

        /// Karanlık oda denetçisi (sistem 12): gece lambasının önüne konur; sıcak nokta ışığı (0,9 m'de) ve 1,35 m'lik ışık alanı.
        static void KaranlikOdaKur()
        {
            var k = new GameObject("KaranlikOda").transform;
            var lg = Bos("Isik", k, new Vector3(0, 0.9f, 0), 0);
            var L = lg.gameObject.AddComponent<Light>();
            L.type = LightType.Point; L.range = 1.9f; L.intensity = 1.4f; L.color = new Color(1f, 0.80f, 0.52f); L.shadows = LightShadows.None;
            var ko = k.gameObject.AddComponent<KaranlikOda>(); ko.isik = L; ko.yaricap = 1.35f;
            Kaydet(k, "Esya/KaranlikOda");
        }

        /// Tavan lambası (Seviye 36): sıcak nokta ışığı; "isik" düğmesiyle söner.
        static void OdaLambasiKur()
        {
            var k = new GameObject("OdaLambasi").transform;
            var L = k.gameObject.AddComponent<Light>();
            L.type = LightType.Point; L.range = 5f; L.intensity = 1.1f; L.color = new Color(1f, 0.86f, 0.64f); L.shadows = LightShadows.None;
            var o = k.gameObject.AddComponent<OdaLambasi>(); o.isik = L;
            Kaydet(k, "Esya/OdaLambasi");
        }

        static void FinalKutlamaKur()
        {
            var k = new GameObject("FinalKutlama").transform;
            k.gameObject.AddComponent<FinalKutlama>();
            Kaydet(k, "Esya/FinalKutlama");
        }

        // ================================================================== Seviye 35: Karanlıkta Fener (Sv34, yerinde)
        /// Seviye 35 (Çocuk odası C · dar · T2 gece, karanlık; §3e). Oda zifiri karanlık; yalnız gece lambasının çevresi (ve yanan fenerin
        /// konisi) elinin altında (KaranlikOda). Çocuk korkup parmak ucunda kapıya gidiyor. Doğru: yastığı kaldır, altındaki pilli fenere
        /// dokun → yanar, çocuk koşup alır, sarılır. Sönük feneri vermek erken. Gizli: ayıcık (Dünya 1'deki tek ayıcık çözümü). Ret: küp, yastık.
        static void Sv34(BolumVerisi b)
        {
            var kapi = B5Simge("b5Kapi");
            Color korku = new(0.55f, 0.50f, 0.78f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv34.gorev2", "Zifiri karanlık! Çocuk korkuyla kapıya gidiyor.");
            b.gorevSimge = B5Simge("b5Fener");
            b.bitisYazisi = new Metin("sv34.bitis", "Fener yandı, canavarlar kaçtı, uyku geldi.");
            B5Cocuk(b);
            b.tema = T2;
            var yatak = new Vector3(0.35f, 0, 0.88f);
            b.yerlesimler = new[]
            {
                // dar oda: sağ arka şerit gömme dolap (bölme), kapı sağ duvarda önde açıkta
                Bolme(new Vector3(1.05f, 0, 0.05f), new Vector3(1.05f, 0, 2f)),
                new Yerlesim { prefab = Prefab("Esya/KaranlikOda"), konum = new Vector3(-0.35f, 0, 1.8f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8GeceLambasi"), konum = new Vector3(-0.35f, 0.3f, 1.985f), olcek = Vector3.one * 1.7f }, // ışığın kaynağı kameradan seçilsin (2026-12-27)
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = yatak },
                // yastığın altında pilli fener
                new Yerlesim { prefab = Prefab("Esya/B5_Fener"), konum = new Vector3(0.35f, 0.37f, 1.34f), aci = 250, durum = "pilli" },
                Minder("YatakYastigi", "yatakYastigi", yatak, 0f, 0.07f),
                // ışıkta: pencerenin altında ayıcık (gizli) ve küp (ret)
                new Yerlesim { prefab = Prefab("Oyuncak/Ayi"), konum = new Vector3(-0.95f, 0, 1.55f), aci = 160 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.62f, 0.1f, 1.12f), aci = 25 },
                // karanlıkta: kedi kulesi sol duvarda, komodin + masa lambası sağ önde, halı
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(-1.75f, 0, 0.1f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(1.7f, 0, -0.45f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(1.78f, 0.45f, -0.33f) },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(-0.35f, 0.002f, -0.2f) },
                // çocuğun kaçacağı yer: kapının önü
                new Yerlesim { prefab = Prefab("Esya/Sv8Isaret"), kimlik = "kapi", konum = new Vector3(1.5f, 0, -1.48f) },
            };
            b.cocukYeri = new Vector3(-0.45f, 0, 0.35f); b.cocukAci = 120f;
            b.ilkDurum = "korku";
            b.durumlar = new[]
            {
                new Durum
                {
                    planYazisi = new Metin("sv34.plan.korku", "Karanlıktan korktu: parmak uçlarında kapıya gidiyor!"),
                    kimlik = "korku", niyetSimge = kapi, niyetRenk = korku, hedef = "kapi", yaklasma = 0.3f, hizCarpani = 0.7f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kapi",
                    gecisler = new[]
                    {
                        // fener yandı: korkuyu unutur, fenere koşar, alır, sarılır
                        B5Dokun("fener", "calisti", Sonuc.Basari, alir: true),
                        B5Koy("fener", "cocuk", Sonuc.SonrakiDurum, erken: true), // sönük fener: sallar, yanmıyor, yoluna devam
                        B5Koy("ayi", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv34.bitis.ayi", "Nöbetçi ayı başında: canavarlar kaçtı, uyku geldi."),
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("fener", null, new Metin("sv34.ipucu.yastik", "Yastığı kaldır, altındaki fenere dokun: ışık yansın, korku kaçsın!")) },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kapi", yazi = new Metin("sv34.kaza.kapi", "Kapıyı açıp anne-babanın yatağına daldı: babanın horlaması bitti, kimse uyuyamadı!"), nereye = "kapi", yaklasma = 0.3f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv34.kaza.kirildi", "Çat! Lamba kırıldı, oda daha da karardı."), kirilan = "lamba" },
            };
        }

        // ================================================================== Seviye 36: Gece Sütü (yeni)
        /// Seviye 36 (Mutfak B · ada · T5 gece; §3e). Gece acıkmış çocuk elinde çatalla buzdolabındaki pastaya sokuluyor. Doğru: adadaki
        /// ılık süt bardağını ver (takas: çatalı bırakır, bardağı alır, odasına gider) ya da mutfağın ışığını söndür (ışık sönünce uyku
        /// vakti: esneyip gider). Yanlış: kurabiyeyi vermek (şeker uykuyu kaçırır). Ret: elma, küp (istek icecek).
        static void Yn36Sut(BolumVerisi b)
        {
            var kek = MtfSimge("kek"); var kalp = Sprite_("Simgeler/kalp");
            Color kekRenk = new(0.86f, 0.62f, 0.52f), sutRenk = new(0.62f, 0.66f, 0.80f);
            b.tur = BolumTuru.Sirali; b.ozel = BolumOzel.Normal; b.gece = true;
            b.gorev = new Metin("yn36.gorev", "Gece yarısı acıktı, elinde çatal: önce tezgâhtaki kurabiye, sonra buzdolabındaki pasta!");
            b.gorevSimge = kek;
            b.bitisYazisi = new Metin("yn36.bitis", "Pasta sabaha kaldı, çocuk uykuya daldı.");
            b.oda = Prefab("Oda/Mutfak");
            b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir;
            b.cocukElinde = Prefab("Esya/Catal"); b.odaDurumu = null;
            b.tema = T5;
            b.anneSure = 0f;
            var y = MtfOrtakYerlesim("MtfTezgahKilitli");
            y.RemoveAll(e => e.prefab.Kaynak == Prefab("Mobilya/Masa") || e.prefab.Kaynak == Prefab("Mobilya/Sandalye"));
            y.AddRange(new Yerlesim[]
            {
                new() { prefab = Prefab("Esya/OdaLambasi"), konum = new Vector3(0.2f, 2.45f, 0.2f) },
                // orta ada: ılık süt bardağı ve elma; tezgâhta kurabiye; yerde küp
                new() { prefab = Prefab("Mobilya/MtfTezgahCekmeceli"), konum = new Vector3(0.85f, 0, -0.25f) },
                new() { prefab = Prefab("Esya/SutBardagi"), konum = new Vector3(0.62f, 0.9f, -0.22f) },
                new() { prefab = Prefab("Esya/MtfElma"), konum = new Vector3(1.12f, 0.9f, -0.3f) },
                new() { prefab = Prefab("Esya/MtfKurabiye"), konum = new Vector3(1.95f, 0.9f, 0.45f) },
                new() { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.4f, 0.09f, -1.1f), aci = 25 },
                // kapının yanında ışık düğmesi; çocuğun odasının yolu kapının önü
                new() { prefab = Prefab("Esya/IsikDugmesi"), konum = new Vector3(2.223f, 1.1f, -0.95f), aci = 90 },
                new() { prefab = Prefab("Esya/Sv8Isaret"), kimlik = "odaYolu", konum = new Vector3(1.75f, 0, -1.75f) },
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(1.5f, 0, -1.3f); b.cocukAci = 300f;
            b.ilkDurum = "pasta";
            var uyku = B5Uyku("uyku", "odaYolu", new Metin("yn36.plan.uyku", "Mutfak karardı: \"Uyku vakti!\" Esneyerek odasına gidiyor."), 0.3f);
            uyku.bitis = new Metin("yn36.bitis.isik", "Işık söndü, pasta karanlıkta kaldı: uyku vakti geldi!");
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "pasta", niyetSimge = kek, niyetRenk = kekRenk, hedef = "buzdolabi", yaklasma = 0.6f, hizCarpani = 0.7f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "pasta",
                    gecisler = new[]
                    {
                        B4Koy("sut", "cocuk", Sonuc.SonrakiDurum, "sut", alir: true),
                        B4Dokun("isik", "kapali", Sonuc.SonrakiDurum, "uyku"),
                        B4Koy("kurabiye", "cocuk", Sonuc.Kaza, kaza: "seker", hemen: true),
                    },
                    istek = new[] { "icecek" },
                    ipucuAdimlari = new[] { new IpucuAdim("sut", "cocuk", new Metin("yn36.ipucu.sut", "Adadaki ılık süt bardağını ona ver.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("yn36.plan.sut", "Ilık süt! Çatalı bıraktı, bardağı aldı: içip yatağına gidecek."),
                    kimlik = "sut", niyetSimge = kalp, niyetRenk = sutRenk, hedef = "odaYolu", yaklasma = 0.3f, hizCarpani = 0.7f,
                    varinca = Varis.Basari, varisHareketi = "Sevinc", gecisler = new Gecis[0],
                    bitis = new Metin("yn36.bitis.sut", "Sütü içti, bıyıkları bembeyaz: esneyerek yatağına gitti."),
                },
                uyku,
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "pasta", yazi = new Metin("yn36.kaza.pasta", "Buzdolabını açtı, çatalı pastaya daldırdı: gece yarısı krema şöleni, burnu bembeyaz!"), nereye = "buzdolabi", yaklasma = 0.6f },
                new Kaza { kimlik = "seker", yazi = new Metin("yn36.kaza.seker", "Kurabiye şekeri uykusunu kaçırdı: pastaya koşar adım gitti!"), nereye = "buzdolabi", yaklasma = 0.6f },
            };
        }

        // ================================================================== Seviye 37: Sessiz Gece (Sv35, yerinde)
        /// Seviye 37 (Salon E · iki oda · T5 gece; §3e). Kedi arka odada uyuyor; çocuk gıcırtılı oyuncaklarla oynayacak (önce ördek, sonra
        /// lastik tavuk). Oyuncakları sessizce (sürükleyip yavaşça) açık sandığa koy, kapağı kapat (ya da kapaklı dolaba). Gıcırtı = kedi
        /// uyanır (hemen kaza). Gizli (değişti): müzik kutusunu kur → çocuk ninniyi dinlemeye gider; ya da kutuyu ona ver.
        static void Sv35(BolumVerisi b)
        {
            var ordek = B5Simge("b5Ordek"); var tavuk = B5Simge("b5Tavuk");
            Color sari = new(0.95f, 0.80f, 0.35f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv35.gorev", "Kedi uyuyor, çocuk gıcırtılı oyuncaklara gidiyor!");
            b.gorevSimge = ordek;
            b.bitisYazisi = new Metin("sv35.bitis", "Tek gıcırtı yok: kedi de çocuk da horul horul.");
            B5Salon(b);
            b.tema = T5;
            var kanepe = new Vector3(-1.2f, 0, 1.9f);
            b.yerlesimler = new[]
            {
                // iki oda: z = 0,55'te kapı aralıklı bölme (arkada kedinin uyuduğu oda, önde salon)
                Bolme(new Vector3(-2.5f, 0, 0.55f), new Vector3(-0.45f, 0, 0.55f)),
                Bolme(new Vector3(0.55f, 0, 0.55f), new Vector3(2.5f, 0, 0.55f)),
                // arka oda: kanepe (uyku yeri), lamba, uyuyan kedi ve burnunun dibinde ördek
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = kanepe },
                Minder("KanepeMinderiSol", "yastik1", kanepe),
                Minder("KanepeMinderiSag", "yastik2", kanepe),
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-2.15f, 0, 2.15f) },
                new Yerlesim { prefab = Prefab("Karakter/Kedi"), konum = new Vector3(0.6f, 0.01f, 1.35f), aci = 200, durum = "uyuyor" },
                new Yerlesim { prefab = Prefab("Oyuncak/B5_GicirtiliOrdek"), konum = new Vector3(0.15f, 0.01f, 1.0f), aci = 210 },
                // ön oda: masa (lastik tavuk), sol duvarda açık sandık, sağ önde kapaklı dolap (üstünde müzik kutusu)
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(0.6f, 0, -1.0f) },
                new Yerlesim { prefab = Prefab("Oyuncak/B5_LastikTavuk"), konum = new Vector3(0.55f, 0.725f, -0.95f), aci = 120 },
                new Yerlesim { prefab = Prefab("Mobilya/B5_OyuncakSandigi"), konum = new Vector3(-2.2f, 0, -0.6f), aci = 270 },
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(2.27f, 0, -1.6f), aci = 90 },
                new Yerlesim { prefab = Prefab("Oyuncak/MuzikKutusu"), konum = new Vector3(2.27f, 0.95f, -1.6f), aci = 270 },
            };
            b.cocukYeri = new Vector3(-1.2f, 0, -1.6f); b.cocukAci = 45f;
            b.ilkDurum = "ordek";

            var ninniBitis = new Metin("sv35.bitis.ninni", "Müzik kutusu ninni çaldı: kedi de çocuk da mışıl mışıl!");
            Gecis Gicirti() => B5Dokun(null, "gicirdadi", Sonuc.Kaza, kaza: "gicirti", hemen: true);
            Gecis Kurdu() => B5Dokun("muzikKutusu", "kuruldu", Sonuc.SonrakiDurum, "ninni", gizli: true);
            Gecis KutuVer() => new Gecis { olay = OlayTuru.Konuldu, esya = "muzikKutusu", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true, bitis = ninniBitis };
            Gecis[] Oyuncak(string esya, string sonraki, string diger)
            {
                var l = new List<Gecis>
                {
                    Gicirti(),
                    B5Koy(esya, "sandikKapali", Sonuc.SonrakiDurum, sonraki),
                    B5Koy(esya, "dolapKapali", Sonuc.SonrakiDurum, sonraki),
                    // açık sandığa / dolaba koymak tek başına kaza değil (ağır çekimde hemen oynardı, kapağı kapatmaya fırsat kalmazdı);
                    // kapak açık kalırsa çocuk oyuncağa varır ve sıkar (durumun kendi kazası)
                    B5Koy(esya, "kanepe", Sonuc.Kaza, kaza: "kanepe"),
                    B5Koy(esya, "cocuk", Sonuc.Kaza, kaza: "verdin", hemen: true),
                    Kurdu(), KutuVer(),
                };
                if (diger != null)
                {
                    l.Add(B5Koy(diger, "sandikKapali", Sonuc.SonrakiDurum, erken: true));
                    l.Add(B5Koy(diger, "dolapKapali", Sonuc.SonrakiDurum, erken: true));
                    l.Add(B5Koy(diger, "cocuk", Sonuc.Kaza, kaza: "verdin", hemen: true));
                }
                return l.ToArray();
            }
            IpucuAdim[] Adimlar(string esya, string ad) => new[]
            {
                new IpucuAdim(esya, "sandikIci", new Metin($"sv35.ipucu.{ad}", "Oyuncağı sürükle, yavaşça açık sandığa bırak: atma, hoplatma!")),
                new IpucuAdim("sandik", null, new Metin("sv35.ipucu.kapat", "Sandığın kapağına dokun: kapansın, gıcırtı içeride kalsın.")),
            };
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "ordek", niyetSimge = ordek, niyetRenk = sari, hedef = "ordek", yaklasma = 0.45f, hizCarpani = 0.75f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ordek",
                    gecisler = Oyuncak("ordek", "tavuk", "tavuk"), istek = new[] { "muzik" },
                    ipucuAdimlari = Adimlar("ordek", "ordek"),
                },
                new Durum
                {
                    planYazisi = new Metin("sv35.plan.tavuk", "Ördek sustu! Şimdi gözü lastik tavukta."),
                    kimlik = "tavuk", niyetSimge = tavuk, niyetRenk = sari, hedef = "tavuk", yaklasma = 0.45f, hizCarpani = 0.75f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tavuk",
                    gecisler = Oyuncak("tavuk", "uyku", null), istek = new[] { "muzik" },
                    ipucuAdimlari = Adimlar("tavuk", "tavuk"),
                },
                new Durum
                {
                    // müzik kutusu çalıyor: çocuk ninniyi dinlemeye gider, kutuyu alıp sallanır
                    planYazisi = new Metin("sv04.plan.ninni", "Müzik kutusu çalıyor: ninniyi dinlemeye gidiyor!"),
                    kimlik = "ninni", niyetSimge = Sprite_("Simgeler/muzik"), niyetRenk = new Color(0.55f, 0.45f, 0.70f), hedef = "muzikKutusu", yaklasma = 0.45f, kosar = true,
                    varinca = Varis.Basari, varincaAl = "muzikKutusu", bitis = ninniBitis,
                    gecisler = new[] { Gicirti() },
                },
                B5Uyku("uyku", "kanepe", new Metin("sv35.plan.uyku", "Oyuncaklar sandıkta, kedi rüyada: çocuk kanepede esniyor."), 0.5f),
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "ordek", yazi = new Metin("sv35.kaza.ordek", "Ördeği sıktı: VİİİK! Kedi tavana yapıştı."), nereye = "ordek", yaklasma = 0.35f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "tavuk", yazi = new Metin("sv35.kaza.tavuk", "Lastik tavuk öttü: VAAAK! Kedi kanepenin arkasına ışınlandı."), nereye = "tavuk", yaklasma = 0.35f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "gicirti", yazi = new Metin("sv35.kaza.gicirti", "Oyuncak yere çarpıp öttü: VİİİK! Uyuyan kedi füze gibi kalktı."), nereye = "kedi", yaklasma = 0.6f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "acikKalmis", yazi = new Metin("sv35.kaza.acikKalmis", "Kapak açık kalmış: oyuncağı kaptı, sıktı, VİİİK!"), nereye = "sandik", yaklasma = 0.45f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "kanepe", yazi = new Metin("sv35.kaza.kanepe", "Kanepeye zıpladı, altındaki oyuncak bağırdı: VİİİK!"), nereye = "kanepe", yaklasma = 0.5f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "verdin", yazi = new Metin("sv35.kaza.verdin", "Oyuncağı eline verdin: ilk iş sıktı. Kedi tavanda!"), nereye = "kedi", yaklasma = 0.6f, efekt = KazaEfekti.KediKabarir },
            };
        }

        // ================================================================== Seviye 38: Yatak Trambolini (Sv37, yerinde)
        /// Seviye 38 (Çocuk odası B · L · T4 gece; §3e). Yatak trambolin oldu. (1) başucundaki masa lambasını kaldır (kule tepesi, yüksek,
        /// kapalı dolap) → (2) yatağın yastığını iniş yerine koy → pof, yorulur, uyur. Yastık önce konursa doğru ama erken. Ayıcık gizlisi kalktı.
        static void Sv37(BolumVerisi b)
        {
            var yatakSimge = B5Simge("b5Yatak");
            Color hop = new(0.85f, 0.52f, 0.38f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv37.gorev", "Yatak trambolin oldu! Yanında masa lambası, altında sert zemin.");
            b.gorevSimge = yatakSimge;
            b.bitisYazisi = new Metin("sv37.bitis", "Son hop yastığa: pof! Sonra horultu.");
            B5Cocuk(b);
            b.tema = T4;
            var yatak = new Vector3(-1.4f, 0, 0f);
            b.yerlesimler = new[]
            {
                // L: sağ arka çeyrek gardırop çıkıntısı
                Bolme(new Vector3(0.8f, 0, 0.8f), new Vector3(2f, 0, 0.8f)),
                Bolme(new Vector3(0.8f, 0, 0.8f), new Vector3(0.8f, 0, 2f)),
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = yatak },
                Minder("YatakYastigi", "yatakYastigi", yatak),
                // başucunda komodin ve masa lambası (hoplayınca devrilecek); iniş yeri yatağın sağında
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(-0.5f, 0, 0.82f) },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(-0.48f, 0.45f, 0.84f) },
                new Yerlesim { prefab = Prefab("Esya/B5_InisYeri"), konum = new Vector3(-0.42f, 0f, -0.3f) },
                // kedi kulesi arka duvarda bölmenin solunda (tepesi 1,5 m: lambanın güvenli yeri); gece lambası pencerenin altında
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(0.42f, 0, 1.72f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8GeceLambasi"), konum = new Vector3(-0.7f, 0.3f, 1.985f) },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(0.35f, 0.002f, -0.65f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.75f, 0.1f, -0.9f), aci = 30 },
            };
            b.cocukYeri = new Vector3(0.7f, 0, -1.35f); b.cocukAci = 300f;
            b.ilkDurum = "lamba";

            Gecis YastikVer() => B5Koy("yatakYastigi", "cocuk", Sonuc.Kaza, kaza: "yastikSavasi", hemen: true);
            var lambaGecis = new List<Gecis>();
            foreach (var yy in new[] { "kule", "yuksek", "dolapKapali" }) lambaGecis.Add(B5Koy("lamba", yy, Sonuc.SonrakiDurum, "inis"));
            lambaGecis.Add(B5Koy("lamba", "yatak", Sonuc.Kaza, kaza: "lambaYatak"));
            foreach (var yy in new[] { "yer", "alcak", "hali", "dolap", "dolapIci" }) lambaGecis.Add(B5Koy("lamba", yy, Sonuc.Kaza, kaza: "lambaYer"));
            lambaGecis.Add(B5Koy("lamba", "cocuk", Sonuc.Kaza, kaza: "lambaVer", hemen: true));
            lambaGecis.Add(B5Koy("yatakYastigi", "inisYeri", Sonuc.SonrakiDurum, erken: true)); // doğru ama erken: sırası gelince sayılır
            lambaGecis.Add(YastikVer());
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "lamba", niyetSimge = yatakSimge, niyetRenk = hop, hedef = "yatakKenari", yaklasma = 0.75f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "lambaDustu",
                    gecisler = lambaGecis.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("lamba", "kule", new Metin("sv37.ipucu.lamba", "Masa lambasını kedi kulesinin tepesine kaldır.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv37.plan.inis", "Lamba güvende! Ama hoplarken yere inecek, popo tehlikede!"),
                    kimlik = "inis", niyetSimge = yatakSimge, niyetRenk = hop, hedef = "yatakKenari", yaklasma = 0.75f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "popo",
                    gecisler = new[] { B5Koy("yatakYastigi", "inisYeri", Sonuc.SonrakiDurum, "uyku"), YastikVer() },
                    ipucuAdimlari = new[] { new IpucuAdim("yatakYastigi", "inisYeri", new Metin("sv37.ipucu.yastik", "Yatağın yastığını yanındaki iniş yerine koy: pof!")) },
                },
                B5Uyku("uyku", "yatakKenari", new Metin("sv37.plan.uyku", "Son hop yastığa: pof! Hoplamaktan yoruldu, esniyor."), 0.75f),
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "lambaDustu", yazi = new Metin("sv37.kaza.lambaDustu", "Hop, hop, hop! Üçüncü hopta lamba komodinden uçtu: çat!"), kirilan = "lamba", nereye = "yatakKenari", yaklasma = 0.75f },
                new Kaza { kimlik = "lambaYatak", yazi = new Metin("sv37.kaza.lambaYatak", "Lamba da yatakta hopladı: bir hop yukarı, bir hop yere, çat!"), kirilan = "lamba", nereye = "yatakKenari", yaklasma = 0.75f },
                new Kaza { kimlik = "lambaYer", yazi = new Metin("sv37.kaza.lambaYer", "Yataktan hoplayıp tam yerdeki lambanın yanına indi: çat!"), kirilan = "lamba", yaklasma = 0.4f },
                new Kaza { kimlik = "lambaVer", yazi = new Metin("sv37.kaza.lambaVer", "Lambayla hop hop: disko topu gibi döndü, sonra çat!"), kirilan = "lamba", yaklasma = 0.4f },
                new Kaza { kimlik = "popo", yazi = new Metin("sv37.kaza.popo", "Son hopta yere indi: popo üstü pat! Ağlamadı ama uyku kaçtı."), nereye = "inisYeri", yaklasma = 0.3f },
                new Kaza { kimlik = "yastikSavasi", yazi = new Metin("sv37.kaza.yastikSavasi", "Yastığı kaptı: trambolinde yastık savaşı, tüyler kar gibi!"), kirilan = "yatakYastigi", yaklasma = 0.4f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv37.kaza.kirildi", "Çat! Masa lambası paramparça."), kirilan = "lamba" },
            };
        }
    }
}
