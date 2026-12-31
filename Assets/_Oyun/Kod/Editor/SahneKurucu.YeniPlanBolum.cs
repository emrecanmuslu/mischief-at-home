using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 1 yeni plan (2026-12-15): yeni mekanikli seviyeler (3, 6, 10, 12, 15, 18, 21, 27, 29, 36) ve var olan seviyelerin
    /// yeni araçlarla güncellenmesi (16, 26, 37, 38, 40); yeni 40'lık sıra. Var olan seviye kurucusu çağrılıp üstüne yama yapılır.
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Vector3 SalonKamera = new(-2.3f, 2.5f, -2.3f), CocukKamera = new(-1.8f, 2.45f, -1.8f), BanyoKamera = new(-1.3f, 2.4f, -1.3f);

        static Gecis YpDokun(string esya, string yer, Sonuc s, string sonraki = null, string kaza = null, bool hemen = false, bool gizli = false) =>
            new() { olay = OlayTuru.Dokunuldu, esya = esya, yer = yer, sonuc = s, sonraki = sonraki, kaza = kaza, hemen = hemen, gizli = gizli };
        static Gecis YpVer(string esya, Sonuc s, bool gizli = false, bool alir = true) =>
            new() { olay = OlayTuru.Konuldu, esya = esya, yer = "cocuk", sonuc = s, gizli = gizli, alir = alir && s == Sonuc.Basari };
        static Yerlesim YpY(string prefab, Vector3 konum, float aci = 0, string kimlik = null, bool kilitli = false) =>
            new() { prefab = Prefab(prefab), konum = konum, aci = aci, kimlik = kimlik, kilitli = kilitli };
        static void GecisEkle(Durum d, params Gecis[] g) { d.gecisler = (d.gecisler ?? new Gecis[0]).Concat(g).ToArray(); }
        static void GecisOne(Durum d, params Gecis[] g) { d.gecisler = g.Concat(d.gecisler ?? new Gecis[0]).ToArray(); }
        static void KazaEkle(BolumVerisi b, params Kaza[] k) { b.kazalar = (b.kazalar ?? new Kaza[0]).Concat(k).ToArray(); }
        static void YerEkle(BolumVerisi b, params Yerlesim[] y) { b.yerlesimler = (b.yerlesimler ?? new Yerlesim[0]).Concat(y).ToArray(); }
        static void Temizle(BolumVerisi b)
        {
            b.ogretEsya = b.ogretYer = null; b.anneSure = 0f; b.gece = false; b.ozel = BolumOzel.Normal; b.cocukElinde = null; b.odaDurumu = null;
            b.hizHedef = 0f; b.caliBoyu = 1f; b.tur = BolumTuru.Sirali;
        }

        // ================================================================== Seviye 3: Şeker Sepeti ve Örtü (Mutfak A · T4; 2026-12-15 örtü)
        // Seviye 3 örtü kancası (mobil test 3): sağ duvar iç yüzü x = 2,25; kanca tezgâhın üstünde, eski baharat rafının ortasında.
        // Askı noktası kancanın iç kıvrımı (OrtuKancasi modeli: kökten ileri/yukarı).
        const float OrtuKancaX = 2.25f, OrtuKancaY = 1.55f, OrtuKancaZ = 0.75f, OrtuAskiIleri = 0.05f, OrtuAskiYukari = -0.014f;

        // Seviye 10 saç kurutma tutucusu (mobil test 3): banyo arka duvar iç yüzü z = 1,5; havlu askısı x 0,11–0,61 (üstü 1,07),
        // ayna dolabı x ≤ -0,06. Halka merkezi tutucu kökünden ileri/aşağı (SacKurutmaTutucu modeli x1,2); makine kökü (sap tabanı)
        // halkanın SacTutucuSapPayi altında: sap halkadan geçer, gövde halkanın üstüne oturur. Makine 90° döner (ağzı sağa): sapın
        // makine-yerel z ekseni sapması (SacSapX) dünyada x olur.
        const float BnyArkaDuvar = 1.5f, SacTutucuX = 0.36f, SacTutucuY = 1.32f, SacTutucuHalkaIleri = 0.084f, SacTutucuHalkaY = -0.022f, SacTutucuSapPayi = 0.148f, SacSapX = 0.0245f;

        static void Yn03Sepet(BolumVerisi b)
        {
            Temizle(b);
            var kurabiye = Sprite_("Simgeler/kurabiye"); var kalp = Sprite_("Simgeler/kalp"); Color renk = new(0.88f, 0.42f, 0.55f);
            b.gorev = new Metin("yn03.gorev2", "Şeker sepeti masada: çocuk ona koşuyor!"); b.gorevSimge = kurabiye;
            b.bitisYazisi = new Metin("yn03.bitis.ortu", "Hop, sepet kayboldu! Şekerler örtünün altında güvende.");
            b.oda = Prefab("Oda/Mutfak"); b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir; b.tema = T4;
            var y = MtfOrtakYerlesim("MtfTezgahCekmeceli");
            y.AddRange(new[]
            {
                // duvar rafı tencerelerle dolu: sepeti koyacak yer yok
                YpY("Esya/MtfTencere", new Vector3(-0.35f, 1.57f, 2.115f)), YpY("Esya/MtfUnPaketi", new Vector3(0.12f, 1.55f, 2.115f)),
                // örtü (2026-12-15, kullanıcı: makas/balon başka seviyeye): balonsuz sepet masada, kareli örtü sandalyenin üstünde
                YpY("Esya/YnSekerSepetiSade", new Vector3(-0.7f, 0.725f, -0.4f), 20),
                // 2026-12-16 (mobil test: oturağın içine giriyordu) askıdaydı; mobil test 2 (2026-12-21): askı pencere resminin arkasında
                // kalıp görünmüyordu → baharat rafında katlı; mobil test 3 (2026-12-22, kullanıcı: "raf kaldırılsın, örtü asılı dursun,
                // katlı değil"): raf bu bölümde gizli (odaDurumu), örtü sağ duvardaki ahşap kancada açık asılı (askı noktası kancanın içi)
                YpY("Esya/OrtuKancasi", new Vector3(OrtuKancaX, OrtuKancaY, OrtuKancaZ), 90),
                YpY("Esya/YnOrtuAsili", new Vector3(OrtuKancaX - OrtuAskiIleri, OrtuKancaY + OrtuAskiYukari, OrtuKancaZ), 90),
                new Yerlesim { prefab = Prefab("Esya/MtfElma"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 1) },
                YpY("Oyuncak/Kup", new Vector3(0.3f, 0.09f, -0.6f), 20, "kup1"),
            });
            b.yerlesimler = y.ToArray();
            b.odaDurumu = "gizle=Baharat"; // baharat rafı, dayanakları ve kavanozları (oda şablonu öbür mutfak bölümlerinde değişmez)
            b.cocukYeri = new Vector3(1.0f, 0, 1.45f); b.cocukAci = 220f;
            b.ilkDurum = "sepet";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "sepet", niyetSimge = kurabiye, niyetRenk = renk, hedef = "sepet", yaklasma = 0.55f, // yürür: örtüyü taşımaya vakit (2026-12-15)
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sekerSacti",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Konuldu, esya = "ortu", yer = "sepet", sonuc = Sonuc.SonrakiDurum, sonraki = "sasirdi" },
                        YpVer("elma", Sonuc.Basari, gizli: true).BitisIle("yn03.bitis.elma", "Şekeri unuttu, elmayı kıtır kıtır kemiriyor!"),
                    },
                    istek = new[] { "tatli", "meyve" },
                    ipucuAdimlari = new[] { new IpucuAdim("ortu", "sepet", new Metin("yn03.ipucu.ortuKanca", "Kancadaki örtüyü tut, sepetin üstüne bırak: göremediği şekere koşamaz!")) },
                },
                new Durum
                {
                    // sepet örtülünce: durur, şaşırır, oyuncak küpüne döner
                    planYazisi = new Metin("yn03.plan.sasirdi", "Sepet nereye kayboldu? Neyse, küple oynar!"),
                    kimlik = "sasirdi", niyetSimge = kalp, niyetRenk = renk, hedef = "kup1", yaklasma = 0.45f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "sekerSacti", yazi = new Metin("yn03.kaza.seker2", "Sepeti kaptı, devirdi: şekerler mutfağa yağdı!"), nereye = "sepet", yaklasma = 0.5f },
            };
        }

        // ================================================================== Seviye 6: Un Fırtınası ve Kaptan Kedi (Mutfak B · ada · T5)
        static void Yn06Supurge(BolumVerisi b)
        {
            Temizle(b);
            var un = MtfSimge("un"); var kalp = Sprite_("Simgeler/kalp"); Color renk = new(0.70f, 0.66f, 0.60f);
            b.gorev = new Metin("yn06.gorev", "Yerde un yığınları: çocuk içine yuvarlanacak!"); b.gorevSimge = un;
            b.bitisYazisi = new Metin("yn06.bitis", "Hüüüp! Robot süpürge unları yuttu, fayans pırıl pırıl!");
            b.oda = Prefab("Oda/Mutfak"); b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir; b.tema = T5;
            var y = MtfOrtakYerlesim("MtfTezgahKilitli");
            y.RemoveAll(e => e.prefab.Kaynak == Prefab("Mobilya/Masa") || e.prefab.Kaynak == Prefab("Mobilya/Sandalye"));
            y.AddRange(new[]
            {
                YpY("Mobilya/MtfTezgahCekmeceli", new Vector3(0.85f, 0, -0.25f)),
                YpY("Esya/YnUnYigini", new Vector3(-0.55f, 0, 0.55f), 0, "un1"),
                YpY("Esya/YnUnYigini", new Vector3(-0.45f, 0, -0.75f), 40, "un2"),
                YpY("Esya/YnUnYigini", new Vector3(0.6f, 0, -1.3f), 80, "un3"),
                YpY("Esya/MtfUnPaketi", new Vector3(-0.3f, 0.07f, 0.85f), 0, null, true),
                YpY("Esya/YnRobotSupurge", new Vector3(1.75f, 0, -1.75f), 225),
                YpY("Karakter/Kedi", new Vector3(-1.6f, 0.01f, -1.5f), 60),
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(0.9f, 0, 1.45f); b.cocukAci = 220f;
            b.ilkDurum = "un";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "un", niyetSimge = un, niyetRenk = renk, hedef = "un2", yaklasma = 0.4f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "unFirtinasi",
                    gecisler = new[]
                    {
                        YpDokun("supurge", "temizledi", Sonuc.Basari),
                        YpDokun("supurge", "kaptanKedi", Sonuc.Basari, gizli: true).BitisIle("yn06.bitis.kedi", "Kaptan Kedi göreve hazır! Çocuk unları unuttu, kıkırdayarak peşlerinde!"),
                        YpDokun("supurge", "carpti", Sonuc.Kaza, kaza: "carpti", hemen: true),
                    },
                    istek = new[] { "temizlik", "kedi" },
                    ipucuAdimlari = new[] { new IpucuAdim("supurge", null, new Metin("yn06.ipucu", "Köşedeki robot süpürgeye dokun, ekranın altına basıp sürerek unları süpür!")) },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "unFirtinasi", yazi = new Metin("yn06.kaza.un", "Pufff! Una daldı: mutfak kar fırtınası, çocuk kardan adam!"), nereye = "un2", yaklasma = 0.3f },
                new Kaza { kimlik = "carpti", yazi = new Metin("yn06.kaza.carpti", "Bam! Süpürge çocuğa çarptı, un bulutu havaya uçtu!"), yaklasma = 0.4f },
            };
        }

        // ================================================================== Seviye 10: Köpük Sakal ve Rüzgâr (Banyo · saç kurutma)
        static void Yn10Kurutma(BolumVerisi b)
        {
            Seviye06(b);
            b.ogretEsya = b.ogretYer = null; b.anneSure = 0f; b.gece = false; b.ozel = BolumOzel.Normal;
            b.bitisYazisi = new Metin("yn10k.bitis", "Vııın! Baloncuk bulutu: köpük unutuldu, ayna tertemiz!");
            // boş küvet (mobil test 3, 2026-12-22): bu bölümde suya iş düşmüyor; köpük küvete saklanınca dipte görünür
            foreach (var y in b.yerlesimler) if (y.prefab != null && y.prefab.editorAsset != null && y.prefab.editorAsset.name == "Kuvet") y.durum = "gizle=Su";
            // mobil test 3 (2026-12-22, kullanıcı): saç kurutma yerde değil, duvarda tutucuda (lavabonun üst dolabının sağı, havlu
            // askısının üstü; ağzı sağa); baloncuk halkası çocuğun yolunda kalıp tekmeleniyordu → lavabonun soluna (eski kurutma yeri)
            YerEkle(b, YpY("Esya/SacKurutmaTutucu", new Vector3(SacTutucuX, SacTutucuY, BnyArkaDuvar), 0),
                YpY("Esya/YnSacKurutmaAsili", new Vector3(SacTutucuX + SacSapX, SacTutucuY + SacTutucuHalkaY - SacTutucuSapPayi, BnyArkaDuvar - SacTutucuHalkaIleri), 90),
                YpY("Esya/YnBaloncukHalkasi", new Vector3(-0.85f, 0, 0.72f), 30));
            var hava = YpDokun("baloncukHalkasi", "ufuruldu", Sonuc.SonrakiDurum, "kovala");
            // saç kurutma ana çözüm (kullanıcı 2026-12-15): "yükseğe kaldır" ilk 10 seviyede dört kez tekrarlıyordu; burada köpüğü ya da
            // sabunu yükseğe koymak çözüm değil: çocuk lavabonun kenarına tırmanıp kapar (kaza). Baloncuk şişesi gizli yol olarak kalır.
            string[] yuksekler = { "aynaIci", "aynaKapali", "banyoRafi", "yuksek" };
            foreach (var d in b.durumlar)
            {
                if (d.kimlik == "kovala") { d.hedef = "baloncukHalkasi"; d.yaklasma = 0.5f; continue; } // baloncuk bulutu halkada
                if (d.gecisler != null)
                    foreach (var g in d.gecisler)
                    {
                        if (g.olay == OlayTuru.Konuldu && (g.esya == "kopuk" || g.esya == "sabun") && System.Array.IndexOf(yuksekler, g.yer) >= 0)
                        { g.sonuc = Sonuc.Kaza; g.kaza = "tirmandi"; g.sonraki = null; g.bitis = null; }
                        if (g.esya == "baloncuk") g.gizli = true; // şişe yolu gizli çözüm
                    }
                GecisOne(d, hava);
                d.ipucuEsya = null; d.ipucuYazisi = null;
                d.ipucuAdimlari = new[] { new IpucuAdim("sacKurutma", "baloncukHalkasi", new Metin("yn10k.ipucu2", "Saç kurutma makinesini tut ve baloncuk halkasına yaklaştır; ağzını kendisi halkaya çevirir!")) };
            }
            b.gorev = new Metin("yn10k.gorev", "Babanın tıraş köpüğü çocuğa göz kırpıyor!");
            // A4 zorluk 2026-12-22 (eğri düzeltmesi): dikkat dağıtıcı 10 → 5 (baloncuk çubuğu, paspas, iki yedek rulo, ördek kalkar)
            DagiticiAzalt(b, new[] { "BaloncukCubugu", "BanyoPaspasi", "LastikOrdek" }, new[] { "rulo2", "rulo3" }, null);
            KazaEkle(b, new Kaza { kimlik = "tirmandi", yazi = new Metin("yn10k.kaza.tirmandi", "Lavabonun kenarına tırmandı, raftan köpüğü kaptı: fışşş, köpük sakal!"), kirilan = "kopuk", nereye = "kopukYeri", yaklasma = 0.45f });
        }

        // ================================================================== Seviye 12: Oyuncak Yağmuru! (Altın Bonus #1 · Çocuk odası A · T2)
        static void Yn12SepetBonus(BolumVerisi b)
        {
            Temizle(b);
            var yildiz = Sprite_("Simgeler/yildiz"); Color renk = new(0.95f, 0.75f, 0.30f);
            b.gorev = new Metin("yn12b.gorev", "Bonus! Yataktan oyuncak yağmuru: sepetle hepsini tut!"); b.gorevSimge = yildiz;
            b.bitisYazisi = new Metin("yn12b.bitis", "Beşte beş! Hiçbir şey kırılmadı!");
            // 2026-12-15 kullanıcı kararı: çocuk yatağın üstünde, oyuncaklar yanında; yatağın solundaki boş alanda hasır sepet;
            // kamera odanın ön sol köşesinden (odanın İÇİNDE: dışarıda kalınca yarı saydam ön duvarın arkasından bakıp ekran soluk
            // görünüyordu) çapraz bakar; yatak ve sepet alanı birlikte görünür, atış yayları sağdan sola okunur
            b.oda = Prefab("Oda/CocukOdasi"); b.kameraYeri = new Vector3(-1.95f, 2.6f, -1.95f); b.kameraOdak = new Vector3(0.15f, 0.35f, 0.9f);
            b.kameraAdi = new Metin("kam.cocukOdasi", "ÇOCUK ODASI · KAM 2"); b.odaSiniri = CocukOdasiSiniri; b.tema = T2;
            const float yu = 0.37f; // yatak üstü (döşek 0,35 m)
            b.yerlesimler = new[]
            {
                YpY("Mobilya/Yatak", new Vector3(1.38f, 0, 0.88f)),
                YpY("Mobilya/OvalHali", new Vector3(-0.3f, 0.002f, 0.8f)),
                YpY("Mobilya/KucukTablo", new Vector3(1.05f, 1.5f, 1.97f)),
                // yatakta çocuğun arkasında dizili beş eşya (çocuk sırayla eline alıp fırlatır; oyuncu tutamaz)
                YpY("Oyuncak/KucukTop", new Vector3(1.3f, yu + 0.06f, 1.0f), 0, "top", true),
                YpY("Esya/Vazo", new Vector3(1.05f, yu, 1.15f), 0, "vazo", true),
                YpY("Oyuncak/Kup", new Vector3(1.4f, yu + 0.04f, 0.6f), 20, "kup1", true),
                YpY("Oyuncak/KurmaliAraba", new Vector3(1.35f, yu, 1.35f), 0, "araba", true), // lamba sepete sığmıyordu (2026-12-15)
                YpY("Oyuncak/Ayi", new Vector3(1.0f, yu, 1.5f), 200, "ayi", true),
                YpY("Esya/YnHasirSepet", new Vector3(-0.3f, 0, 0.8f)),
            };
            b.cocukYeri = new Vector3(1.05f, yu, 0.75f); b.cocukAci = 270f; b.sabitBaslangic = true;
            b.ilkDurum = "yagmur";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "yagmur", niyetSimge = yildiz, niyetRenk = renk, hedef = null,
                    gecisler = new[]
                    {
                        YpDokun("sepet", "hepsiTutuldu", Sonuc.Basari),
                        YpDokun(null, "dustu", Sonuc.Kaza, kaza: "dustu", hemen: true),
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("sepet", null, new Metin("yn12b.ipucu2", "Hasır sepeti parmağınla sürükle, çocuğun attığı oyuncakları içine düşür!")) },
                },
            };
            b.kazalar = new[] { new Kaza { kimlik = "dustu", yazi = new Metin("yn12b.kaza", "Eyvah, yere düştü! Çat!"), yaklasma = 0.5f } };
        }

        // ================================================================== Seviye 15: Delilleri Karart! (Salon A · T1 · anne 25 sn; Dünya 1 +%20 ile 30 sn; A4 zorluk 2026-12-22)
        static void Yn15Deliller(BolumVerisi b)
        {
            Temizle(b);
            var kurabiye = Sprite_("Simgeler/kurabiye"); Color renk = new(0.70f, 0.48f, 0.28f);
            b.gorev = new Metin("yn15.gorev", "Kavanoz çoktan kırıldı ve anne geliyor! Delilleri karart!"); b.gorevSimge = kurabiye;
            b.bitisYazisi = new Metin("yn15.bitis", "Anne kapıda: \"Aferin benim uslu çocuğuma!\"");
            b.oda = Prefab("Oda/Salon"); b.kameraYeri = SalonKamera; b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri; b.tema = T1;
            b.anneSure = 25f; b.anneYeri = new Vector3(2.4f, 0, -0.36f); // salon kapısı (anne buradan girer)
            b.yerlesimler = new[]
            {
                YpY("Mobilya/Kanepe", new Vector3(-0.6f, 0, 1.9f)),
                YpY("Mobilya/Koltuk", new Vector3(1.85f, 0, 1.55f), 90),
                YpY("Mobilya/Lamba", new Vector3(-2.1f, 0, 2.1f)),
                YpY("Mobilya/Tablo", new Vector3(-0.6f, 1.45f, 2.45f)),
                YpY("Mobilya/OvalHali", new Vector3(-0.2f, 0.002f, 0.3f)),
                YpY("Mobilya/Masa", new Vector3(1.0f, 0, -0.9f)),
                YpY("Esya/YnPecete", new Vector3(1.0f, 0.725f, -0.9f), 20),
                YpY("Esya/YnKavanozDevrik", new Vector3(-0.8f, 0.02f, 0.2f), 0, null, true), // mobil test 3: havada duran dik kavanoz yerine halıda devrik kavanoz
                YpY("Esya/YnKirinti", new Vector3(-0.6f, 0.004f, 0.75f), 0, "kirinti1"),
                YpY("Esya/YnKirinti", new Vector3(0.35f, 0.004f, 0.85f), 50, "kirinti2"),
                YpY("Esya/YnKirinti", new Vector3(-0.35f, 0.004f, -0.25f), 100, "kirinti3"),
                YpY("Esya/YnKirinti", new Vector3(0.5f, 0.004f, 0.05f), 150, "kirinti4"),
                YpY("Esya/YnRobotSupurge", new Vector3(1.9f, 0, -1.9f), 315),
                // peçete verilince yüz silme penceresi (2026-12-15)
                new Yerlesim { prefab = YuzSilmePrefab(), konum = Vector3.zero },
            };
            b.cocukYeri = new Vector3(-1.1f, 0, 0.75f); b.cocukAci = 150f;
            b.ilkDurum = "panik";
            Metin anneYazi = new("yn15.ipucu", "Robot süpürgeyle kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!");
            Durum D(string k, Gecis[] g) => new()
            {
                kimlik = k, niyetSimge = kurabiye, niyetRenk = renk, hedef = null, anneKaza = "anneGordu", gecisler = g, istek = new[] { "pecete" },
                ipucuAdimlari = new[] { new IpucuAdim("supurge", null, anneYazi), new IpucuAdim("pecete", "cocuk", anneYazi) },
            };
            // peçete verilince çocuk alır, keçe pencerede yüzünü oyuncu siler (YuzSilme → "Dokunuldu yuz silindi")
            Gecis PeceteVer(string sonraki) => new() { olay = OlayTuru.Konuldu, esya = "pecete", yer = "cocuk", sonuc = Sonuc.SonrakiDurum, sonraki = sonraki, alir = true };
            b.durumlar = new[]
            {
                D("panik", new[] { YpDokun("supurge", "temizledi", Sonuc.SonrakiDurum, "yuz"), PeceteVer("silA"), YpDokun("supurge", "carpti", Sonuc.Kaza, kaza: "carpti", hemen: true) }),
                D("yuz", new[] { PeceteVer("silB") }),
                D("hali", new[] { YpDokun("supurge", "temizledi", Sonuc.Basari), YpDokun("supurge", "carpti", Sonuc.Kaza, kaza: "carpti", hemen: true) }),
                D("silA", new[] { YpDokun("yuz", "silindi", Sonuc.SonrakiDurum, "hali") }),
                D("silB", new[] { YpDokun("yuz", "silindi", Sonuc.Basari) }),
            };
            b.durumlar[1].planYazisi = new Metin("yn15.plan.yuz", "Halı tertemiz! Ama ağzı hâlâ çikolata...");
            b.durumlar[2].planYazisi = new Metin("yn15.plan.hali", "Yüzü silindi! Kırıntılar hâlâ halıda...");
            b.durumlar[3].planYazisi = b.durumlar[4].planYazisi = new Metin("yn15.plan.sil", "Peçeteyi aldı: çikolatalı yüzünü sil!");
            b.durumlar[3].ipucuAdimlari = b.durumlar[4].ipucuAdimlari = new IpucuAdim[0];
            b.kazalar = new[]
            {
                new Kaza { kimlik = "anneGordu", yazi = new Metin("yn15.kaza.anne", "Anne kapıda: kırıntılar ve çikolatalı bir gülümseme... Yakalandık!"), yaklasma = 0.5f },
                new Kaza { kimlik = "carpti", yazi = new Metin("yn15.kaza.carpti", "Bam! Süpürge çocuğa çarptı, kırıntılar havaya uçtu!"), yaklasma = 0.4f },
            };
        }

        // ================================================================== Seviye 18: Kayıp Anahtar! (Koridor E · geri sarma)
        static void Yn18Anahtar(BolumVerisi b)
        {
            Sv19(b);
            b.gece = false; b.ozel = BolumOzel.Normal; b.anneSure = 0f;
            b.gorev = new Metin("yn18.gorev", "Pijamalı kaçak kapıya gidiyor ama anahtar kayıp!");
            var l = b.yerlesimler.ToList();
            var an = l.FirstOrDefault(e => e.prefab.Kaynak == Prefab("Esya/Anahtar"));
            // 2026-12-31 açılış kaydı yeniden: kedi anahtarı halıdan ağzıyla alır, çizmenin içine bırakır (eski yer yerde, kedi uzanabilir)
            var eski = new Vector3(-0.45f, 0.01f, 0.55f);
            var cizme = new Vector3(0.55f, 0, 1.0f); // halının sağı, konsolun önü: kamerada görünür (2026-12-15)
            if (an != null) { an.konum = cizme + new Vector3(0f, 0.06f, 0f); an.kilitli = true; }
            else l.Add(YpY("Esya/Anahtar", cizme + new Vector3(0f, 0.06f, 0f), 0, "anahtar", true));
            l.Add(YpY("Esya/YnSariCizme", cizme, 200));
            l.Add(YpY("Karakter/Kedi", new Vector3(-0.75f, 0.01f, -0.9f), 60, "kedi"));
            // öbür saklanma yerleri (2026-12-15 yeniden tasarım): açılış kaydı hangisi olduğunu gösterir; yanlışı boş çıkar, zaman yer
            l.Add(YpY("Esya/KrdAyakkabiKutusu", new Vector3(-0.95f, 0, 0.3f), 170));
            l.Add(YpY("Esya/KrdSirtCantasi", new Vector3(-0.9f, 0, 1.45f), 160));
            l.Add(new Yerlesim { prefab = KayitPrefab("YnKayit18", eski, new Vector3(-0.75f, 0.01f, -0.9f), new Vector3(-0.8f, 0.01f, 2.3f), "cizme", "ayakkabiKutusu", "sirtCantasi"), konum = Vector3.zero,
                durum = "kedi=kedi;esya=anahtar;sakli=cizme;eylem=birak;sahte=ayakkabiKutusu,sirtCantasi;eski=-0.45,0.01,0.55;geldi=-0.75,0.01,-0.9;gitti=-0.8,0.01,2.3" });
            b.yerlesimler = l.ToArray();
            var ilk = b.durumlar[0];
            ilk.ipucuAdimlari = new[]
            {
                new IpucuAdim("cizme", null, new Metin("yn18.ipucu.cizme3", "Kayıtta kedi anahtarı ağzında taşıyıp sarı çizmenin içine bıraktı: çizmeye dokun!")),
                new IpucuAdim("anahtar", "kapiKilidi", new Metin("yn18.ipucu.kilit", "Anahtarı kapının kilidine tak.")),
            };
        }

        // ================================================================== Seviye 21: Çamaşır Makinesi Astronotu (Banyo D · T6)
        static void Yn21Camasir(BolumVerisi b)
        {
            Temizle(b);
            var kopuk = Sprite_("Simgeler/kopuk"); Color renk = new(0.88f, 0.42f, 0.50f);
            b.gorev = new Metin("yn21.gorev", "Babanın kırmızı kazağı beyazların arasına gidiyor!"); b.gorevSimge = kopuk;
            b.bitisYazisi = new Metin("yn21.bitis", "Bip bip! Çocuk kilidi: beyazlar beyaz kaldı!");
            b.oda = Prefab("Oda/Banyo"); b.kameraYeri = BanyoKamera; b.kameraAdi = new Metin("kam.banyo", "BANYO · KAM 3"); b.odaSiniri = BnySinir; b.tema = T6;
            b.yerlesimler = new[]
            {
                YpY("Mobilya/Lavabo", new Vector3(-0.5f, 0, 1.24f)),
                YpY("Mobilya/AynaDolabi", new Vector3(-0.5f, 1.25f, 1.39f)),
                YpY("Mobilya/Klozet", new Vector3(-1.47f, 0, 0.3f), 270), // depo sol duvarda, oturak odaya (2026-12-15: 90° iken duvarın içindeydi)
                YpY("Mobilya/YnCamasirMakinesi", new Vector3(0.4f, 0, 1.15f)),
                YpY("Mobilya/CamasirSepeti", new Vector3(1.2f, 0, 0.9f)),
                YpY("Esya/B2_SuVanasi", new Vector3(-0.5f, 0.22f, 1.47f), 0, "suVanasi"),
                YpY("Esya/BosKutu", new Vector3(-0.8f, 0, -0.9f), 20, "kartonKutu"),
                YpY("Esya/BanyoPaspasi", new Vector3(0.3f, 0.012f, 0.3f)),
            };
            b.cocukYeri = new Vector3(0.9f, 0, -1.0f); b.cocukAci = 340f;
            b.ilkDurum = "makine";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "makine", niyetSimge = kopuk, niyetRenk = renk, hedef = "camasirMakinesi", yaklasma = 0.55f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.0f, varinca = Varis.Kaza, sureDolunca = "pembe",
                    gecisler = new[]
                    {
                        YpDokun("camasirMakinesi", "kilitlendi", Sonuc.Basari),
                        new Gecis { olay = OlayTuru.Dokunuldu, esya = "suVanasi", yer = "kapali", sonuc = Sonuc.Basari, bedel = true, bedelEsya = "suVanasi" }
                            .BitisIle("yn21.bitis.vana", "Su kesildi: makine boş döndü, ama banyoda su da yok!"),
                        YpVer("kartonKutu", Sonuc.Basari, gizli: true).BitisIle("yn21.bitis.kutu", "Kutuya oturdu: uzay gemisi kalkışa hazır, 3-2-1!"),
                    },
                    istek = new[] { "uzay", "kutu" },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("makineKapagi", null, new Metin("yn21.ipucu.kapak", "Önce çamaşır makinesinin kapağına dokunup kapat.")),
                        new IpucuAdim("camasirMakinesi", null, new Metin("yn21.ipucu.kadran", "Sonra üst paneline dokun ve kadranı kilit simgesine çevir.")),
                    },
                },
            };
            b.kazalar = new[] { new Kaza { kimlik = "pembe", yazi = new Metin("yn21.kaza", "Kazağı tıktı, düğmeye bastı: bütün çamaşırlar pembe, banyo köpük!"), nereye = "camasirMakinesi", yaklasma = 0.5f } };
        }

        // ================================================================== Seviye 27: Hortum Nişancısı! (Bahçe C · ön bahçe · yaz)
        static void Yn27Hortum(BolumVerisi b)
        {
            Temizle(b);
            var top = Sprite_("Simgeler/b4Hortum"); var kalp = Sprite_("Simgeler/kalp"); Color renk = new(0.36f, 0.62f, 0.85f);
            b.gorev = new Metin("yn27.gorev", "Topu dalda kaldı: çürük saksılara tırmanacak!"); b.gorevSimge = top;
            b.bitisYazisi = new Metin("yn27.bitis", "Fışşş! Top daldan indi, çamuru yıkandı, oyun başladı!");
            b.oda = Prefab("Oda/Bahce"); b.kameraYeri = BhcOnKamera; b.kameraAdi = new Metin("kam.bahce", "BAHÇE · KAM 3"); b.odaSiniri = BhcSinir;
            b.yerlesimler = new[]
            {
                YpY("Mobilya/YnAgacTop", new Vector3(1.4f, 0, 0.9f)),
                YpY("Esya/BahceSaksi1", new Vector3(1.0f, 0, 0.25f), 0, "saksi1"),
                YpY("Esya/BahceSaksi2", new Vector3(1.0f, 0.32f, 0.25f), 30, "saksi2", true),
                YpY("Esya/BahceSaksi1", new Vector3(1.0f, 0.62f, 0.25f), 60, "saksi3", true),
                YpY("Esya/YnHortum", new Vector3(-0.35f, 0, -0.75f), 40),
                YpY("Esya/YnKapiHedefi", new Vector3(BhcKapiYeri.x, 0, 2.2f)),
                YpY("Mobilya/BahceBanki", new Vector3(-2.1f, 0, 0.3f), 90),
                YpY("Mobilya/B4_BuyukSaksi", new Vector3(-2.0f, 0, 2.1f), 10),
            };
            b.cocukYeri = new Vector3(-0.6f, 0, 0.3f); b.cocukAci = 100f;
            b.ilkDurum = "tirman";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "tirman", niyetSimge = top, niyetRenk = renk, hedef = "saksi1", yaklasma = 0.45f, hizCarpani = 0.75f,
                    agirCekim = 20f, agirCekimMesafe = 2.0f, varinca = Varis.Kaza, sureDolunca = "saksi",
                    gecisler = new[]
                    {
                        YpDokun("top", "temizlendi", Sonuc.SonrakiDurum, "oyna"),
                        YpDokun("kapi", "sulandi", Sonuc.Kaza, kaza: "salonGol", hemen: true),
                        YpDokun("hortum", "cocukIslandi", Sonuc.Kaza, kaza: "islandi", hemen: true),
                    },
                    istek = new[] { "top" },
                    ipucuAdimlari = new[] { new IpucuAdim("hortum", null, new Metin("yn27.ipucu", "Hortuma basılı tut: suyu önce daldaki topa, sonra çamura düşen topa tut!")) },
                },
                new Durum
                {
                    planYazisi = new Metin("yn27.plan.oyna", "Top tertemiz önüne geldi!"),
                    kimlik = "oyna", niyetSimge = kalp, niyetRenk = renk, hedef = "top", yaklasma = 0.45f, kosar = true,
                    varinca = Varis.Basari, varisHareketi = "Alkis", gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "saksi", yazi = new Metin("yn27.kaza.saksi", "Saksılara tırmandı: kule devrildi, toprak her yerde!"), nereye = "saksi1", yaklasma = 0.4f },
                new Kaza { kimlik = "salonGol", yazi = new Metin("yn27.kaza.salon", "Su açık kapıdan içeri: salon göl oldu!"), yaklasma = 0.5f },
                new Kaza { kimlik = "islandi", yazi = new Metin("yn27.kaza.islandi", "Fışşş! Çocuk sırılsıklam, çamura oturdu!"), yaklasma = 0.5f },
            };
        }

        // ================================================================== Seviye 29: Meyve Suyu Şelalesi (Mutfak D · köşe · T4)
        static void Yn29Sebil(BolumVerisi b)
        {
            Temizle(b);
            var icecek = Sprite_("Simgeler/b3ElmaSuyu"); var kalp = Sprite_("Simgeler/kalp"); Color renk = new(0.96f, 0.58f, 0.22f);
            b.gorev = new Metin("yn29.gorev", "Dev meyve suyu sebili: kucaklayıp içecek!"); b.gorevSimge = icecek;
            b.bitisYazisi = new Metin("yn29.bitis", "Tam çizgisinde bir bardak: afiyet olsun!");
            b.oda = Prefab("Oda/Mutfak"); b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir; b.tema = T4;
            var y = MtfOrtakYerlesim("MtfTezgahCekmeceli");
            y.AddRange(new[]
            {
                YpY("Mobilya/YnSebil", new Vector3(-0.64f, 0.74f, -0.34f), 45), // önü (musluk + tabla, modelin -Z yönü) köşedeki kameraya bakar; tabla ve bardak masanın (z -0,76..-0,04) üstünde (2026-12-27, TF34)
                YpY("Esya/YnBardak", new Vector3(1.85f, 0.93f, 0.2f)),
                YpY("Esya/B4_MamaPaketi", new Vector3(0.1f, 1.57f, 2.115f), 0, "mama"),
                YpY("Esya/KediKabiTasinir", new Vector3(-1.5f, 0, -1.4f), 0, "kediKabi"),
                YpY("Karakter/Kedi", new Vector3(-1.75f, 0.01f, -1.75f), 45, "kedi"),
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(1.0f, 0, -1.6f); b.cocukAci = 300f;
            b.ilkDurum = "sebil";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "sebil", niyetSimge = icecek, niyetRenk = renk, hedef = "sebil", yaklasma = 0.55f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sel",
                    gecisler = new[]
                    {
                        YpDokun("bardak", "doldu", Sonuc.SonrakiDurum, "ic"),
                        YpDokun("bardak", "tasti", Sonuc.Kaza, kaza: "tasti", hemen: true),
                        new Gecis { olay = OlayTuru.Konuldu, esya = "mama", yer = "kediKabi", sonuc = Sonuc.Basari, gizli = true }
                            .BitisIle("yn29.bitis.kedi", "Kedi mamasına koştu: çocuk sebili unutup kediyi izliyor!"),
                    },
                    istek = new[] { "icecek" },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("bardak", "muslukYuvasi", new Metin("yn29.ipucu.bardak", "Boş bardağı sebilin musluğunun altına koy.")),
                        new IpucuAdim("sebil", null, new Metin("yn29.ipucu.doldur", "Sebile dokun, basılı tutarak yeşil çizgiye kadar doldur.")),
                    },
                },
                new Durum
                {
                    planYazisi = new Metin("yn29.plan.ic", "Bardak doldu! Koşup alıyor."),
                    kimlik = "ic", niyetSimge = kalp, niyetRenk = renk, hedef = "bardak", yaklasma = 0.4f, kosar = true,
                    varinca = Varis.Basari, varincaAl = "bardak", gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "sel", yazi = new Metin("yn29.kaza.sel", "Sebili kucakladı, devirdi: mutfak turuncu göl!"), nereye = "sebil", yaklasma = 0.5f },
                new Kaza { kimlik = "tasti", yazi = new Metin("yn29.kaza.tasti", "Bardak taştı: meyve suyu şelalesi tezgâhtan yere!"), nereye = "sebil", yaklasma = 0.5f },
            };
        }

        // ================================================================== Seviye 36: Babayı Uyandırma! (Salon E · gece · gürültü barı)
        static void Yn36Baba(BolumVerisi b)
        {
            Sv35(b);
            b.gece = true; b.ozel = BolumOzel.Normal;
            b.gorev = new Metin("yn36b.gorev", "Baba kanepede uyuyor: gıcırtılı oyuncaklara basmasın!");
            b.bitisYazisi = new Metin("yn36b.bitis", "Tek gıcırtı yok: baba da çocuk da horul horul.");
            var l = b.yerlesimler.ToList();
            l.RemoveAll(e => e.prefab.Kaynak == Prefab("Esya/KanepeMinderiSol") || e.prefab.Kaynak == Prefab("Esya/KanepeMinderiSag"));
            l.Add(YpY("Mobilya/YnUyuyanBaba", new Vector3(-1.2f, 0.42f, 1.9f)));
            l.Add(YpY("Esya/KoltukMinderi", new Vector3(1.6f, 0, -0.3f), 20, "minder"));
            // Revize 6 (kullanıcı kararı 2026-12-20): kanepe (uyuyan baba, 3. adım) bölmenin arkasında kalıp açılışta görünmüyordu:
            // tam boy bölme yerine alçak ara duvar (0,75 m, kitaplık yüksekliği); iki oda hissi kalır, baba ve kanepe kameradan görünür
            foreach (var y in l)
                if (y.prefab != null && y.prefab.name == "Bolme") { y.olcek = new Vector3(y.olcek.x, 0.75f, y.olcek.z); y.konum = new Vector3(y.konum.x, 0.375f, y.konum.z); }
            b.yerlesimler = l.ToArray();
            var uyandi = YpDokun("baba", "uyandi", Sonuc.Kaza, kaza: "babaUyandi", hemen: true);
            foreach (var d in b.durumlar) GecisOne(d, uyandi);
            KazaEkle(b, new Kaza { kimlik = "babaUyandi", yazi = new Metin("yn36b.kaza", "TANGIR! Baba kanepeden sıçradı: \"Bu saatte bu ne gürültü?!\""), nereye = "baba", yaklasma = 0.8f });
        }

        // ================================================================== güncellemeler: 16 (bant), 26 (saç kurutma), 37 (süt dolumu), 38 (gece), 40 (bant + geri sarma)
        static void Yn16Bant(BolumVerisi b)
        {
            Seviye09(b);
            // koli bandı tezgâhın orta çekmecesinde (mtfCekmece2; mobil test 3 kullanıcı kararı), tahta kaşık çekmecenin öbür yanına
            // A3e (2026-12-22, D2-16 ile aynı kural): bant önce kavanozun yanına götürülmeden pencere açılmaz ("yakin=kavanoz")
            var bant = YpY("Esya/YnKoliBandi", MtfCekmeceIci(MtfTezgahYeri, 90, 1, 0.09f)); bant.durum = "yakin=kavanoz;hedef=kavanoz"; YerEkle(b, bant); // 2026-12-29: bant kavanoza sürüklenir
            foreach (var e in b.yerlesimler) if (e.prefab.Kaynak == Prefab("Esya/MtfTahtaKasik")) e.konum = MtfCekmeceIci(MtfTezgahYeri, 90, 1, -0.12f);
            var ilk = b.durumlar[0];
            // bantlanan kapak bölümü bitirir (mobil test 3: eski Seviye09 zincirinden kalan "sonraki: tabure" yüzünden bitmiyordu)
            GecisOne(ilk, YpDokun("kurabiyeKutusu", "bantlandi", Sonuc.Basari).BitisIle("yn16.bitis.bant", "Kapak bantlandı: kurabiye operasyonu suya düştü!"));
            ilk.ipucuEsya = null; ilk.ipucuYazisi = null;
            ilk.ipucuAdimlari = new[]
            {
                new IpucuAdim("mtfCekmece2", null, new Metin("yn16.ipucu.cekmece", "Koli bandı tezgâhın orta çekmecesinde: çekmeceyi aç!")),
                new IpucuAdim("koliBandi", null, new Metin("yn16.ipucu.bant", "Koli bandını kurabiye kavanozuna sürükle, sonra kavanozu boydan boya bantla!")),
            };
        }

        static void Yn26Kopuk(BolumVerisi b)
        {
            Sv31(b);
            // banyo büyüdü (2026-12-16 mobil test: kedi + kurutma + köpük halkasıyla dar banyo sıkışıktı): sol şerit bölmesi kalkar,
            // oda tam 3 x 3; kamera sol ön köşeden; oyuncak sepeti ve kurutma makinesi açılan sola yayılır
            b.yerlesimler = b.yerlesimler.Where(y => y.prefab == null || y.prefab.name != "Bolme").ToArray();
            foreach (var y in b.yerlesimler)
                if (y.prefab != null && (y.prefab.name == "B5_OyuncakSepeti" || y.prefab.name == "KurmaliAraba"))
                    y.konum = new Vector3(-0.95f, y.konum.y, 0.75f);
            b.odaSiniri = new Vector4(-1.5f, 1.5f, -1.5f, 1.5f);
            b.kameraYeri = new Vector3(-1.35f, 2.45f, -1.35f);
            YerEkle(b, YpY("Esya/YnSacKurutma", new Vector3(-1.1f, 0f, -0.2f), 120), YpY("Esya/YnBaloncukHalkasi", new Vector3(-0.35f, 0, -0.55f), 20));
            foreach (var d in b.durumlar)
                GecisEkle(d, YpDokun("baloncukHalkasi", "ufuruldu", Sonuc.Basari).BitisIle("yn26.bitis.hava", "Baloncuk fırtınası! Kedi de çocuk da baloncuk kovalıyor."));
            // A4 zorluk 2026-12-22 (Bonus nefes olsun): dikkat dağıtıcı 7 → 4 (paspas, yumak tuzağı, sabun tuzağı kalkar; geçişleri ve kazaları da)
            DagiticiAzalt(b, new[] { "BanyoPaspasi", "Yumak", "Sabun" }, null, new[] { "yakalandi", "islakKedi", "kopukKedi" });
        }

        /// Dikkat dağıtıcı azaltma (A4 zorluk, 2026-12-22): prefab adı ya da kimliği verilen yerleşimler kalkar; o eşyalara bağlı geçişler
        /// (esya kimliği) ve verilen kazalar da silinir. Başka eşyaya/duruma dokunmaz.
        public static void DagiticiAzalt(BolumVerisi b, string[] prefablar, string[] kimlikler, string[] kazalar)
        {
            var silinen = new System.Collections.Generic.HashSet<string>();
            b.yerlesimler = b.yerlesimler.Where(y =>
            {
                var g = y.prefab != null ? y.prefab.editorAsset as GameObject : null;
                bool sil = (g != null && prefablar != null && System.Array.IndexOf(prefablar, g.name) >= 0) || (kimlikler != null && System.Array.IndexOf(kimlikler, y.kimlik) >= 0);
                if (sil)
                {
                    string k = y.kimlik;
                    if (string.IsNullOrEmpty(k) && g != null) { var e = g.GetComponentInChildren<Etkilesimli>(true); if (e != null) k = e.kimlik; }
                    if (!string.IsNullOrEmpty(k)) silinen.Add(k);
                }
                return !sil;
            }).ToArray();
            foreach (var d in b.durumlar)
                if (d.gecisler != null) d.gecisler = d.gecisler.Where(g => g == null || !silinen.Contains(g.esya)).ToArray();
            if (kazalar != null && b.kazalar != null) b.kazalar = b.kazalar.Where(z => System.Array.IndexOf(kazalar, z.kimlik) < 0).ToArray();
            EditorUtility.SetDirty(b);
        }

        static void Yn37Sut(BolumVerisi b)
        {
            Yn36Sut(b);
            b.gece = true;
            YerEkle(b, YpY("Esya/YnTermos", new Vector3(0.95f, 0.9f, -0.05f), 0), YpY("Esya/YnKupa", new Vector3(0.45f, 0.9f, -0.4f)));
            var kalp = Sprite_("Simgeler/kalp");
            var ilk = b.durumlar[0];
            GecisOne(ilk, YpDokun("kupa", "doldu", Sonuc.SonrakiDurum, "kupa"), YpDokun("kupa", "tasti", Sonuc.Kaza, kaza: "sutTasti", hemen: true));
            b.durumlar = b.durumlar.Concat(new[]
            {
                new Durum
                {
                    planYazisi = new Metin("yn37.plan.kupa", "Ilık süt hazır! Kupaya koşuyor."),
                    kimlik = "kupa", niyetSimge = kalp, niyetRenk = new Color(0.97f, 0.95f, 0.90f), hedef = "kupa", yaklasma = 0.4f, kosar = true,
                    varinca = Varis.Basari, varincaAl = "kupa", gecisler = new Gecis[0],
                    bitis = new Metin("yn37.bitis.kupa", "Süt bıyığıyla esnedi: pasta yarına kaldı!"),
                },
            }).ToArray();
            KazaEkle(b, new Kaza { kimlik = "sutTasti", yazi = new Metin("yn37.kaza.tasti", "Süt taştı: ada bembeyaz göl, çocuk kaşıkla yüzüyor!"), nereye = "termos", yaklasma = 0.5f });
        }

        static void Yn38Gece(BolumVerisi b)
        {
            Sv13(b);
            b.gece = true;
            b.gorev = new Metin("yn38.gorev", "Gece banyoda: ördek denizaltı olacak!");
            YerEkle(b, YpY("Esya/BahceHavlu", new Vector3(-1.0f, 0, -0.6f), 30, "havlu"));
            foreach (var d in b.durumlar)
                GecisEkle(d, YpVer("havlu", Sonuc.Basari, gizli: true).BitisIle("yn38.bitis.havlu", "Yumuşacık havluya sarındı, esnedi: denizaltı yarına kaldı."));
        }

        static void Yn40Final(BolumVerisi b)
        {
            Seviye10(b);
            var l = b.yerlesimler.ToList();
            var an = l.FirstOrDefault(e => e.prefab.Kaynak == Prefab("Esya/Anahtar"));
            // 2026-12-31 açılış kaydı yeniden: kedi anahtarı halıdan ağzıyla alır, yatağın yanına bırakıp patisiyle altına iter;
            // çizme artık yanlış yer (boş çıkar). Anahtar yatağın altında bekler, yatağa dokununca önüne çıkar.
            var eski = new Vector3(-0.5f, 0.02f, 0.1f);
            var cizme = new Vector3(-1.6f, 0, -1.2f);
            if (an != null) { an.konum = new Vector3(1.1f, 0.01f, 0.6f); an.kilitli = true; }
            l.Add(YpY("Esya/YnSariCizme", cizme, 45));
            var bant = YpY("Esya/YnKoliBandi", new Vector3(0.3f, 0.002f, -0.6f), 30);
            bant.durum = "yakin=kurabiye;hedef=kurabiye"; // 2026-12-29 sürükle-bırak; A3e: bant önce kurabiye kutusunun yanına götürülmeli (S16, D2 bant bölümleriyle aynı kural)
            l.Add(bant);
            l.Add(new Yerlesim { prefab = KayitPrefab("YnKayit40", eski, new Vector3(-1.75f, 0.01f, -0.9f), new Vector3(-1.9f, 0.01f, 1.0f)), konum = Vector3.zero,
                durum = "kedi=kedi;esya=anahtar;sakli=yatakAlti;mobilya=Yatak;eylem=it;sahte=cizme;eski=-0.5,0.02,0.1;geldi=-1.75,0.01,-0.9;gitti=-1.9,0.01,1.0" });
            b.yerlesimler = l.ToArray();
            var k = b.durumlar.FirstOrDefault(d => d.kimlik == "kurabiye");
            if (k != null) GecisOne(k, YpDokun("kurabiyeKutusu", "bantlandi", Sonuc.SonrakiDurum, "pencere"));
            var p = b.durumlar.FirstOrDefault(d => d.kimlik == "pencere");
            if (p != null)
                p.ipucuAdimlari = new[]
                {
                    new IpucuAdim("yatakAlti", null, new Metin("yn40.ipucu.yatak", "Kayıtta kedi anahtarı patisiyle yatağın altına itti: yatağa dokun!")),
                    new IpucuAdim("anahtar", "pencereKilidi", new Metin("yn40.ipucu.kilit", "Anahtarı pencerenin kilidine tak.")),
                };
        }

        // ================================================================== yeni sıra (40)
        /// Dünya 1'de bir mekaniği ilk kez getiren bölümler: S6 robot, S8 kilit, S10 üfleyici, S15 anne sayacı, S16 bant, S19 KAM 2 +
        /// yanıltıcı, S21 kadran, S26 hayvan yönlendirme, S27 hortum, S29 dolum, S33 topla, S35 fener (zorluk raporu madde 8).
        public static readonly string[] D1YeniMekanik = { "Yp06_Supurge", "Bolum02", "Yp10_Kurutma", "Yp15_Deliller", "Yp16_Bant", "Sv12", "Yp21_Camasir", "Yp26_Kopuk", "Yp27_Hortum", "Yp29_Sebil", "Sv33", "Sv34" };

        static void YeniPlanListesi()
        {
            var liste = Varlik<BolumListesi>(Kok + "/Resources/BolumListesi.asset");
            BolumVerisi V(string ad, System.Action<BolumVerisi> kur)
            {
                var b = Varlik<BolumVerisi>(Kok + "/Resources/Bolumler/" + ad + ".asset");
                kur(b); EditorUtility.SetDirty(b); return b;
            }
            BolumVerisi Var(string ad) => AssetDatabase.LoadAssetAtPath<BolumVerisi>(Kok + "/Resources/Bolumler/" + ad + ".asset");
            liste.bolumler = new[]
            {
                // Bölüm 1 · Günaydın
                Var("Bolum01"), Var("Bolum03"), V("Yp03_Sepet", Yn03Sepet), Var("Sv02"), Var("Sv10"), V("Yp06_Supurge", Yn06Supurge), Var("Bolum04"), Var("Bolum02"),
                // Bölüm 2 · Öğle Telaşı
                Var("Bolum07"), V("Yp10_Kurutma", Yn10Kurutma), Var("Yn10_Araba"), V("Yp12_SepetBonus", Yn12SepetBonus), Var("Yn13_Kapi"), Var("Yn12_Hediye"), V("Yp15_Deliller", Yn15Deliller), V("Yp16_Bant", Yn16Bant),
                // Bölüm 3 · Misafir Geliyor
                Var("Sv18"), V("Yp18_Anahtar", Yn18Anahtar), Var("Sv12"), Var("Bolum08"), V("Yp21_Camasir", Yn21Camasir), Var("Sv21"), Var("Sv23"), Var("Sv24"),
                // Bölüm 4 · Bahçe Günü
                Var("Sv26"), V("Yp26_Kopuk", Yn26Kopuk), V("Yp27_Hortum", Yn27Hortum), Var("Yn28_Ucurtma"), V("Yp29_Sebil", Yn29Sebil), Var("Yn30_Izler"), Var("Sv20"), Var("Sv32"),
                // Bölüm 5 · Uyku Vakti
                Var("Sv33"), Var("Sv38"), Var("Sv34"), V("Yp36_Baba", Yn36Baba), V("Yp37_Sut", Yn37Sut), V("Yp38_Gece", Yn38Gece), Var("Sv39"), V("Yp40_Final", Yn40Final),
            };
            foreach (var b in liste.bolumler)
            {
                if (b == null) { Debug.LogError("[Kurucu] Yeni plan listesinde eksik seviye!"); continue; }
                b.ozel = b.name is "Yn30_Izler" ? BolumOzel.TersGun : b.name is "Yp12_SepetBonus" or "Yp26_Kopuk" ? BolumOzel.Bonus : BolumOzel.Normal;
                if (System.Array.IndexOf(liste.bolumler, b) >= 32) b.gece = true; // Bölüm 5: gece görüşü
                // A4 zorluk 2026-12-22 (kullanıcı kararı): Dünya 1 mekanik girişlerinde ilk oynayış otomatik ipucu (yeniMekanik)
                if (System.Array.IndexOf(D1YeniMekanik, b.name) >= 0) b.yeniMekanik = true;
                EditorUtility.SetDirty(b);
            }
            liste.gruplar = VarsayilanGruplar(); EditorUtility.SetDirty(liste);
        }
    }
}
