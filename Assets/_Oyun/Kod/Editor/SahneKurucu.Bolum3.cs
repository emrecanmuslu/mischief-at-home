using System.Collections.Generic;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bölüm 3 ve Bölüm 4 başı (yeni liste 19–26, Tasarim/Bolum_Yeniden_Tasarim.md §3c, 2026-12-14): yeni varlıklar (elma suyu kutusu,
    /// ters boş saksı) ve yeniden yazılan seviyeler. Seviyeler eski varlık adlarını korur (yıldızlar ada bağlı):
    /// 19 Sv12 Elma Suyu Değil!, 20 Sv23 Anne Geliyor!, 22 Sv19 Pijamalı Kaçak, 24F Sv24 Hoş Geldiniz!, 26 Sv31 Islak Kedi.
    /// 21 (Sv27), 23 (Sv15), 25 (Sv26) kendi dosyalarında küçük değişikliklerle kalır.
    /// </summary>
    public static partial class SahneKurucu
    {
        static void Bolum3Prefablari() { MeyveSuyuKutusuKur(); BosSaksiKur(); }

        /// Elma suyu kutusu (8 x 5 x 13 cm, büyütme 1,4): açık yeşil karton, üstte üçgen çatı kıvrımı, önde kırmızı elma ve yaprak
        /// resmi, çatıda eğik kâğıt pipet. Kimlik "meyveSuyu" (etiket icecek). Kök tabanın ortası, önü -z.
        static void MeyveSuyuKutusuKur()
        {
            var k = new GameObject("MeyveSuyuKutusu").transform;
            Color karton = new(0.64f, 0.78f, 0.44f), elma = new(0.78f, 0.26f, 0.22f), yaprak = new(0.30f, 0.52f, 0.28f), pipet = new(0.93f, 0.86f, 0.66f);
            const float w = 0.08f, h = 0.115f, d = 0.05f;
            // Blender modeli (esya_modelle.py: MeyveSuyu): üçgen çatılı karton, sırt şeridi, kabartma elma, beyaz şerit, eğik pipet (2026-12-15)
            ModelEkle(k, "MeyveSuyu", Vector3.zero, 0f, 1f, MD("Govde", karton), MD("Cati", karton * 0.96f), MD("Sirt", karton * 0.92f), MD("Elma", elma),
                MD("Sap", new Color(0.38f, 0.26f, 0.18f)), MD("Yaprak", yaprak), MD("Serit", new Color(0.95f, 0.93f, 0.86f)), MP("Pipet", pipet));
            var e = KucukEsya(k, "meyveSuyu", new Vector3(0, h / 2, 0), new Vector3(w, h, d), 0.1f, 0.15f, FizikMalzemesi("Karton", 0.15f, 0.7f), karton);
            e.tutus = SurukleEsya.TutusTuru.TekEl;
            Buyut(k, 1.4f, 0.18f);
            Kaydet(k, "Esya/MeyveSuyuKutusu");
        }

        /// Ters çevrilmiş büyük boş toprak saksı (gövde 34 cm; B4_BuyukSaksi'nin büyüğü): dibi yukarıda, düz bir basamak. Çocuk kucaklar,
        /// pencerenin altına taşır, üstüne çıkar (Seviye 21, Kaza.tasi). Kimlik "bosSaksi". Kök tabanın ortası.
        static void BosSaksiKur()
        {
            var k = new GameObject("BosSaksi").transform;
            Vector2[] buyuk = { new(0, 0), new(0.12f, 0), new(0.165f, 0.3f), new(0.18f, 0.305f), new(0.18f, 0.335f), new(0.165f, 0.338f), new(0.152f, 0.31f), new(0.11f, 0.035f), new(0, 0.035f) };
            var c = BhcCanak(k, "Saksi", buyuk, B4Kiremit * 0.97f, new Vector3(0, 0.338f, 0));
            c.transform.localEulerAngles = new Vector3(180f, 0, 0);
            // dipteki su deliği (koyu, küçük kabartma) ve gövdede bir toprak lekesi
            Kutu(k, "Delik", new Vector3(0.03f, 0.006f, 0.03f), 0.5f, KM.Duz, new Color(0.30f, 0.20f, 0.15f), new Vector3(0, 0.339f, 0));
            Kutu(k, "Leke", new Vector3(0.06f, 0.035f, 0.006f), 0.5f, KM.Duz, BhcToprak, new Vector3(0.05f, 0.1f, -0.168f)).transform.localEulerAngles = new Vector3(-8f, 0, 10f);
            Carpisma(k, "Delik", "Leke");
            var e = KucukEsya(k, "bosSaksi", new Vector3(0, 0.169f, 0), new Vector3(0.34f, 0.338f, 0.34f), 0.22f, 1.2f, FizikMalzemesi("Seramik", 0.08f, 0.6f), B4Kiremit);
            e.tutus = SurukleEsya.TutusTuru.Kucak;
            Kaydet(k, "Esya/BosSaksi");
        }

        // ================================================================== Seviye 19: Elma Suyu Değil! (Sv12)
        /// Seviye 19 (Mutfak C · dar galeri · T5). Çocuk tezgâhtaki yeşil bulaşık deterjanını elma suyu sanıyor (yanıltıcı balon, sistem 14:
        /// balonda elma suyu; ağır çekim başlayınca titreyip deterjana döner). Doğru: buzdolabının üstündeki gerçek elma suyunu ver (takas)
        /// → çocuk açık temizlik dolabında "iksir" yapmaya gider → dolabın kapağını kapat. Kapak önceden kapalıysa elma suyu tek başına yeter.
        /// Uzun yol: deterjanı yükseğe / kapalı dolaba kaldır. Gizli: tencereyi ver (iksir kazanı). Yanlış: deterjanı/toz deterjanı alçağa, çocuğa.
        static void Sv12(BolumVerisi b)
        {
            var deterjanS = B2Simge("b2Deterjan"); var elmaSuyuS = B2Simge("b3ElmaSuyu");
            Color iksirRenk = new(0.42f, 0.56f, 0.66f), deterjanRenk = new(0.48f, 0.62f, 0.30f);
            b.tur = BolumTuru.Zincirleme; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("sv12.gorev", "Çocuk susadı: tezgâhtaki yeşil şişeyi elma suyu sandı!");
            b.gorevSimge = elmaSuyuS;
            b.bitisYazisi = new Metin("sv12.bitis", "Gerçek elma suyu elinde, temizlik dolabı kilitli: iksir dükkânı kapandı!");
            b.oda = Prefab("Oda/Mutfak");
            // galeri (portre ekrana uygun): sol şerit bölmeyle kapalı, oda 2,5 x 4,5; kamera önde, galerinin boyunca bakar.
            // Buzdolabı, ocak ve temizlik dolabı bölmeye dayalı (önleri sağa); arka duvarda lavabolu tezgâh, sağda çekmeceli tezgâh
            b.kameraYeri = new Vector3(-0.05f, 2.45f, -2.1f); b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3");
            // ikinci kamera (2026-12-15): sağ duvardan temizlik dolabının önüne bakar (kapağı ilk kameradan görünmüyordu)
            b.kamera2Yeri = new Vector3(2.15f, 2.45f, -2.15f); b.kamera2Odak = new Vector3(0.3f, 0.5f, 0.1f); b.kamera2Adi = new Metin("kam.mutfak4", "MUTFAK · KAM 4");
            b.odaSiniri = new Vector4(-0.17f, 2.25f, -2.25f, 2.25f);
            b.cocukElinde = null; b.odaDurumu = null;
            b.tema = T5;
            b.yerlesimler = new[]
            {
                Bolme(new Vector3(-0.25f, 0, -2.25f), new Vector3(-0.25f, 0, 2.25f)),
                new Yerlesim { prefab = Prefab("Mobilya/MtfBuzdolabi"), konum = new Vector3(0.16f, 0, 1.75f), aci = 270 },
                new Yerlesim { prefab = Prefab("Esya/MeyveSuyuKutusu"), konum = new Vector3(0.14f, 1.75f, 1.9f), aci = 290 },
                new Yerlesim { prefab = Prefab("Mobilya/MtfOcak"), konum = new Vector3(0.14f, 0, 0.85f), aci = 270 },
                // temizlik dolabı açık unutulmuş (tabanında toz deterjan), üstünde boş tencere
                new Yerlesim { prefab = Prefab("Mobilya/B2_TemizlikDolabi"), konum = new Vector3(0.04f, 0, -0.2f), aci = 270 },
                new Yerlesim { prefab = Prefab("Esya/B2_TozDeterjan"), konum = new Vector3(0.05f, 0.06f, -0.32f), aci = 280 },
                new Yerlesim { prefab = Prefab("Esya/MtfTencere"), konum = new Vector3(0.04f, 0.95f, -0.05f) },
                // yeşil şişe arka tezgâhta, lavabonun solunda
                new Yerlesim { prefab = Prefab("Esya/B2_Deterjan"), konum = new Vector3(0.85f, 0.9f, 1.98f), aci = 15 },
                new Yerlesim { prefab = Prefab("Mobilya/MtfTezgahCekmeceli"), konum = MtfTezgahYeri, aci = 90 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(1.1f, 0.09f, -0.9f), aci = 35, renk = new Color(0.30f, 0.62f, 0.56f, 1f) },
            };
            b.cocukYeri = new Vector3(1.25f, 0, -1.6f); b.cocukAci = 350f;
            b.ilkDurum = "deterjan";

            var tencere = MtfG("tencere", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv12.bitis.tencere", "Boş tencere iksir kazanı oldu: temizlik dolabı güvende!");
            void Yanlis(List<Gecis> l, bool hemen)
            {
                l.Add(MtfG("deterjan", "cocuk", Sonuc.Kaza, kaza: "deterjanCocuk", hemen: true));
                MtfHepsi(l, "tozDeterjan", new[] { "yer", "alcak", "tezgah", "dolap", "ocakUstu" }, Sonuc.Kaza, kaza: "toz", hemen: hemen);
                l.Add(MtfG("tozDeterjan", "cocuk", Sonuc.Kaza, kaza: "toz", hemen: true));
            }
            // 1) yeşil şişe: elma suyunu ver (takas) ya da şişeyi kaldır → iksir planı
            var g1 = new List<Gecis>
            {
                MtfG("meyveSuyu", "cocuk", Sonuc.SonrakiDurum, sonraki: "iksir", alir: true),
            };
            foreach (var yer in new[] { "buzdolabi1", "buzdolabi2", "yuksek", "temizlikKapali" })
                g1.Add(MtfG("deterjan", yer, Sonuc.SonrakiDurum, sonraki: "iksir").BitisIle("sv12.bitis.yuksek", "Deterjan yukarıda, dolap kilitli: iksir dükkânı kapandı!"));
            MtfHepsi(g1, "deterjan", MtfAlcakYerler, Sonuc.Kaza, kaza: "deterjanAlcak");
            Yanlis(g1, false);
            // 2) iksir: temizlik dolabını kapat
            var g2 = new List<Gecis> { B2D("temizlikDolabi", "kapali", Sonuc.Basari), MtfG("deterjan", "temizlikKapali", Sonuc.Basari), tencere };
            MtfHepsi(g2, "deterjan", MtfAlcakYerler, Sonuc.Kaza, kaza: "deterjanAlcak");
            Yanlis(g2, true);

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "deterjan", niyetSimge = deterjanS, sanilan = elmaSuyuS, niyetRenk = deterjanRenk, hedef = "deterjan", yaklasma = 0.45f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "elmaSuyu",
                    gecisler = g1.ToArray(), istek = new[] { "icecek" },
                    ipucuAdimlari = new[] { new IpucuAdim("meyveSuyu", "cocuk", new Metin("sv12.ipucu.elmaSuyu", "Yeşil şişe deterjan! Buzdolabının üstündeki gerçek elma suyunu ona ver.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv12.plan.iksir", "Temizlik dolabı hâlâ açık: içindekilerle iksir yapacak!"),
                    kimlik = "iksir", niyetSimge = deterjanS, niyetRenk = iksirRenk, hedef = "temizlikDolabi", yaklasma = 0.55f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "iksir",
                    gecisler = g2.ToArray(), istek = new[] { "icecek" },
                    ipucuAdimlari = new[] { new IpucuAdim("temizlikDolabi", null, new Metin("sv12.ipucu.kapat", "Şimdi dolabın kapağını kapat: çocuk kilidi tık!")) },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "iksir", yazi = new Metin("sv12.kaza.iksir", "Dolaptaki şişeleri karıştırdı: \"İksir hazır!\" Mutfak köpük bulutuna döndü!"), nereye = "temizlikDolabi", yaklasma = 0.55f },
                new Kaza { kimlik = "elmaSuyu", yazi = new Metin("sv12.kaza.elmaSuyu", "Elma suyu sandı, kapağını açtı: fokur fokur köpük, mutfak baloncuk dolu!"), kirilan = "deterjan", yaklasma = 0.45f },
                new Kaza { kimlik = "deterjanAlcak", yazi = new Metin("sv12.kaza.deterjanAlcak", "Yeşil şişe tam boyunda: kaptı, sıktı, masaya köpükten dağ kurdu!"), kirilan = "deterjan", yaklasma = 0.45f },
                new Kaza { kimlik = "deterjanCocuk", yazi = new Metin("sv12.kaza.deterjanCocuk", "Şişeyi eline verdin: fışş! Çocuk yürüyen baloncuk makinesi oldu!"), kirilan = "deterjan", yaklasma = 0.4f },
                new Kaza { kimlik = "toz", yazi = new Metin("sv12.kaza.toz", "Toz deterjanı serpti: mutfakta kar yağdı, yerde kardan melek!"), kirilan = "tozDeterjan", yaklasma = 0.45f },
            };
        }

        // ================================================================== Seviye 20: Anne Geliyor! (Sv23)
        /// Seviye 20 (Salon E · iki oda: önde salon, arkada yemek köşesi · T1). Çocuk yemek masasındaki pastanın kremasına parmak daldıracak.
        /// Anne geliyor sayacı (sistem 8): 25 sn sonra anne kapıdan girer; o ana dek kaza olmazsa başarı. Zaman kazan: pastayı sakla (çocuk
        /// kanepe, oyuncak sepeti, masa altı sırasıyla arar; kapaklı dolabın içi aklına gelmez) ya da elmayı ver (alır, kanepede yer).
        /// Yanlış: kurabiye (iştahı açılır), pastayı vermek, pastayı aradığı yerlere ya da açıkta bırakmak.
        static void Sv23(BolumVerisi b)
        {
            var kek = B3Simge("kek"); var ara = Sprite_("Simgeler/kek") ?? kek;
            var kanepeS = Sprite_("Simgeler/trambolin") ?? kek; var sandikS = Sprite_("Simgeler/sandik") ?? kek; var masaS = Sprite_("Simgeler/kurabiye") ?? kek;
            Color araRenk = new(0.48f, 0.58f, 0.72f), elmaRenk = new(0.80f, 0.32f, 0.26f);
            b.tur = BolumTuru.Zamanli; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("sv23.gorev", "Anne birazdan gelecek: çocuk pastanın kremasına parmak daldıracak!");
            b.gorevSimge = kek;
            b.bitisYazisi = new Metin("sv23.bitis", "Anne geldi: pasta bütün, krema yerli yerinde!");
            B3Salon(b);
            b.cocukElinde = null; b.odaDurumu = null;
            b.tema = T1;
            b.anneSure = 25f; b.anneYeri = new Vector3(2.4f, 0f, -0.36f); // salon kapısı (sağ duvar)
            // ikinci kamera (2026-12-15 kullanıcı kararı): yemek odasının arka köşesinden; kapaklı dolap, elma ve kurabiye bu odada
            // mobil test 3: köşe pahlı Salon_D'de (2.3, 2.45, 2.3) pah duvarının 1 m dışında kalıyordu; pahın iç tarafına, sandalyenin üstüne düşmeden
            b.kamera2Yeri = new Vector3(1.8f, 2.45f, 1.05f); b.kamera2Odak = new Vector3(-0.6f, 0.6f, 1.5f); b.kamera2Adi = new Metin("kam.yemek", "YEMEK ODASI · KAM 2");
            b.yerlesimler = new[]
            {
                // iki oda: bölmenin ortasında 1 m kapı aralığı
                Bolme(new Vector3(-2.5f, 0, 0.55f), new Vector3(-0.45f, 0, 0.55f)),
                Bolme(new Vector3(0.55f, 0, 0.55f), new Vector3(2.5f, 0, 0.55f)),
                // yemek köşesi: masa, pasta, iki sandalye, lamba, tablo
                B3Y("Mobilya/Masa", new Vector3(0.9f, 0, 1.55f)),
                B3Y("Esya/B3_Kek", new Vector3(0.9f, 0.72f, 1.55f)),
                B3Y("Mobilya/Sandalye", new Vector3(0.9f, 0, 1.0f), 180),
                B3Y("Mobilya/Sandalye", new Vector3(1.5f, 0, 1.55f), 90),
                B3Y("Mobilya/Lamba", new Vector3(-2.1f, 0, 2.1f)),
                B3Y("Mobilya/Tablo", new Vector3(-0.6f, 1.45f, 2.45f)),
                // salon: kanepe sırtı bölmeye dayalı, yüzü kameraya (2026-12-16 mobil test: sol duvardayken kameranın dibinde kalıp
                // kadrajın yarısını kapatıyordu); oyuncak sepeti halıda. Mobil test 3: açı 0 (önü -z, kameraya); 180 yüzünü bölmeye çeviriyordu
                B3Y("Mobilya/Kanepe", new Vector3(-1.5f, 0, 0.08f), 0),
                Minder("KanepeMinderiSol", "yastik1", new Vector3(-1.5f, 0, 0.08f), 0f),
                Minder("KanepeMinderiSag", "yastik2", new Vector3(-1.5f, 0, 0.08f), 0f, 0.035f),
                B3Y("Mobilya/B5_OyuncakSepeti", new Vector3(-0.45f, 0, -1.55f), -15),
                B3Y("Oyuncak/Kup", new Vector3(-0.5f, 0.11f, -1.55f), 15, "kup1"),
                // yemek odasının sol duvarında kapaklı dolap (2026-12-15: öbür oda da kullanılsın; ikinci kameradan görünür)
                B3Y("Mobilya/KapakliDolap", new Vector3(-2.27f, 0, 1.3f), 270),
                // elma ile kurabiye arası 44 cm (dokunuş yanlış eşyayı seçmesin); mobil test 3: dolap üstünün tam kenarındaydılar, içeri alındı
                B3Y("Esya/MtfElma", new Vector3(-2.27f, 0.95f, 1.5f)),
                B3Y("Esya/MtfKurabiye", new Vector3(-2.27f, 0.955f, 1.06f), 20),
            };
            b.cocukYeri = new Vector3(-1.0f, 0, -1.6f); b.cocukAci = 40f;
            b.ilkDurum = "pasta";

            var bulamadi = new Metin("sv23.bitis.saklandi", "Aradı, taradı, bulamadı: anne geldi, pasta sapasağlam!");
            b.durumlar = new[]
            {
                new Durum
                {
                    // ağır çekim 14 sn: anne gelmeden (25 sn) yetişsin
                    kimlik = "pasta", niyetSimge = kek, niyetRenk = B3Cilek, hedef = "kek", yaklasma = 0.45f, hizCarpani = 0.85f,
                    agirCekim = 14f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "krema",
                    gecisler = new[]
                    {
                        B3Ver("kek", Sonuc.Kaza, kaza: "kekVer"),
                        B3Ver("kurabiye", Sonuc.Kaza, kaza: "kurabiye"),
                        B3Ver("elma", Sonuc.SonrakiDurum, sonraki: "elma", alir: true),
                        new Gecis { olay = OlayTuru.Konuldu, esya = "kek", sonuc = Sonuc.SonrakiDurum, sonraki = "ara" },
                    },
                    istek = new[] { "yiyecek" },
                    ipucuAdimlari = new[] { new IpucuAdim("kek", "dolapIci", new Metin("sv23.ipucu.sakla", "Zaman kazan: pastayı kapaklı dolaba sakla ve kapağını kapat. Elma da işe yarar!")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv23.plan.ara", "Pasta kayboldu: her yeri arayacak!"),
                    kimlik = "ara", niyetSimge = ara, niyetRenk = araRenk, hizCarpani = 1.0f,
                    arama = new[]
                    {
                        new AramaAdim("kanepe", kanepeS, "Ara", 0.9f, 0.7f),
                        new AramaAdim("oyuncakSepeti", sandikS, "Ara", 0.5f, 0.55f),
                        new AramaAdim("masa", masaS, "Ara", 0.75f, 0.6f),
                    },
                    aranan = "kek", saklanma = new[] { "dolapKapali", "sepet" },
                    bulunca = "buldu", bitis = bulamadi,
                    gecisler = new[] { B3Ver("kek", Sonuc.Kaza, kaza: "kekVer"), B3Ver("kurabiye", Sonuc.Kaza, kaza: "kurabiye") },
                    istek = new[] { "yiyecek" },
                    ipucuAdimlari = new[] { new IpucuAdim("kek", "dolapIci", new Metin("sv23.ipucu.dolap", "Bakmadığı yere sakla: kapaklı dolabın içi (kapağı kapat).")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv23.plan.elma", "Elmayı kaptı: kanepede kıtır kıtır yiyecek!"),
                    kimlik = "elma", niyetSimge = Sprite_("Simgeler/kalp"), niyetRenk = elmaRenk, hedef = "kanepe", yaklasma = 0.6f,
                    varinca = Varis.Bekle, varisHareketi = "Sevinc",
                    bitis = new Metin("sv23.bitis.elma", "Elmasını kıtır kıtır yedi, anne geldi: pasta bütün!"),
                    gecisler = new[] { B3Ver("kek", Sonuc.Kaza, kaza: "kekVer") },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "krema", yazi = new Metin("sv23.kaza.krema", "Parmağı kremaya daldırdı: pastanın tepesinde koca bir oyuk, annenin sesi kapıda!"), kirilan = "kek", yaklasma = 0.45f },
                new Kaza { kimlik = "kekVer", yazi = new Metin("sv23.kaza.kekVer", "Pastayı kucağına verdin: anneye kalan, tabakta tek bir çilek!"), kirilan = "kek", yaklasma = 0.4f },
                new Kaza { kimlik = "kurabiye", yazi = new Metin("sv23.kaza.kurabiye", "Kurabiye iştahını açtı: tatlının üstüne tatlı, pastaya daldı!"), nereye = "kek", kirilan = "kek", yaklasma = 0.45f },
                new Kaza { kimlik = "buldu", yazi = new Metin("sv23.kaza.buldu", "Buldum! Pastayı saklandığı yerden kaptı: krema her yerde!"), kirilan = "kek", yaklasma = 0.45f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv23.kaza.kirildi", "Pasta yere kapaklandı: anneye \"ters pasta\" ikram edilecek!") },
            };
        }

        // ================================================================== Seviye 22: Pijamalı Kaçak (Sv19)
        /// Seviye 22 (Koridor E · koridor + çocuk odası kapısı · T3). Çocuk odasından çıkıp dış kapıdan kaçacak. Doğru (sıra, iki adım):
        /// konsoldaki anahtarı kapının kilidine tak (kilitlenir) → çocuk kilitteki anahtarı çevirmeye yönelir → anahtarı askıya as.
        /// Ters sıra (önce asmak) kazadır. Kaçışta dış kapı ardına kadar açılır.
        static void Sv19(BolumVerisi b)
        {
            var kapi = B3Simge("kapi");
            Color kacak = new(0.55f, 0.62f, 0.78f);
            b.tur = BolumTuru.Zincirleme; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("sv19.gorev", "Pijamalı kaçak odasından çıktı, dış kapıya gidiyor!");
            b.gorevSimge = kapi;
            b.bitisYazisi = new Metin("sv19.bitis", "Kapı kilitli, anahtar askıda: kaçak evde kaldı!");
            B3Koridor(b);
            b.cocukElinde = null; b.odaDurumu = null;
            b.tema = T3;
            var l = new List<Yerlesim>
            {
                // çocuğun köşesi (önde): oyuncak sepeti ve tabure. Bölme kaldırıldı (2026-12-14): kameraya çok yakındı, saydamlaşınca ekranın yarısını örtüyordu
                B3Y("Mobilya/B5_OyuncakSepeti", new Vector3(0.75f, 0, -2.35f), 10),
                B3Y("Oyuncak/Kup", new Vector3(0.7f, 0.11f, -2.35f), 20, "kup1"),
                B3Y("Esya/MtfTabure", new Vector3(-0.85f, 0, -2.3f), 25),
            };
            B3KapiKosesi(l);
            l.AddRange(new[]
            {
                B3Y("Mobilya/KrdPortmanto", new Vector3(1.2f, 0, -0.55f), 90),
                B3Y("Mobilya/KucukTablo", new Vector3(-0.85f, 1.5f, 2.77f)),
                B3Y("Esya/KrdTerlik", new Vector3(-0.3f, 0, 1.15f), 15, "terlik1"),
                B3Y("Esya/KrdTerlik", new Vector3(-0.12f, 0, 1.27f), -10, "terlik2"),
            });
            b.yerlesimler = l.ToArray();
            b.cocukYeri = new Vector3(-0.2f, 0, -2.25f); b.cocukAci = 10f;
            b.ilkDurum = "kapi";

            var kapiG = new List<Gecis> { B3Dokun("kapiKilidi", "kapali", Sonuc.SonrakiDurum, sonraki: "anahtar") };
            B3G(kapiG, "anahtar", B3Asili, Sonuc.Kaza, kaza: "acikKapi", hemen: true); // ters sıra: kapı hâlâ açık
            kapiG.Add(B3Ver("anahtar", Sonuc.Kaza, kaza: "anahtarVer"));
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kapi", niyetSimge = kapi, niyetRenk = kacak, hedef = "disKapi", yaklasma = 0.45f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kacti",
                    gecisler = kapiG.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("anahtar", "kapiKilidi", new Metin("sv19.ipucu.kilit", "Konsoldaki anahtarı kapının kilidine tak.")) },
                },
                B3AnahtarDurumu("sv19", kapi, kacak, new Metin("sv19.plan.anahtar", "Kapı kilitli! Ama anahtar kilitte: çevirmeye gidiyor.")),
            };
            var kazalar = new List<Kaza>
            {
                new Kaza { kimlik = "kacti", yazi = new Metin("sv19.kaza.kacti", "Kapı açıktı: pijamalı kaçak merdivende, terlikler koridorda kaldı!"), nereye = "disKapi", yaklasma = 0.45f },
                new Kaza { kimlik = "acikKapi", yazi = new Metin("sv19.kaza.acikKapi", "Anahtar askıda, kapı ardına kadar açık: kaçak çoktan bahçede!"), nereye = "disKapi", yaklasma = 0.45f },
            };
            kazalar.AddRange(B3AnahtarKazalari("sv19"));
            foreach (var k in kazalar) if (k.nereye == "disKapi") k.tetik = "kapiKanadi"; // kaçışta kapı ardına kadar açılır
            b.kazalar = kazalar.ToArray();
        }

        // ================================================================== Seviye 24F: Hoş Geldiniz! (Sv24)
        /// Seviye 24F (Koridor B · L: sağ önde kapalı köşe · T5, Bölüm 3 finali). Zil çaldı; çocuk yalınayak, elinde annesinin rujuyla
        /// kapıya koşuyor. Üç adım, her adımda yeni ağır çekim: 1) kedili terliğini ver (gözlem: duvardaki kedi resmi) → 2) rujla duvara
        /// "Hoş geldiniz" yazacak: resim defterini duvara as (kâğıda yazar) → 3) kapıyı açmaya koşar: interkoma bas, misafirle oradan konuşsun.
        static void Sv24(BolumVerisi b)
        {
            var zil = B3Simge("zil"); var kapi = B3Simge("kapi"); var ruj = Sprite_("Simgeler/ruj") ?? zil;
            Color misafir = new(0.86f, 0.66f, 0.30f);
            b.tur = BolumTuru.Zincirleme; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("sv24.gorev", "Zil çaldı! Yalınayak, elinde rujla kapıya koşuyor!");
            b.gorevSimge = zil;
            b.bitisYazisi = new Metin("sv24.bitis", "Terlikler ayakta, kart kâğıtta, misafir interkomda: hoş geldiniz!");
            B3Koridor(b);
            b.cocukElinde = Prefab("Esya/KrdRuj"); b.odaDurumu = null;
            b.tema = T5;
            b.yerlesimler = new[]
            {
                // L: sağ ön köşe kapalı
                Bolme(new Vector3(0.5f, 0, -2.8f), new Vector3(0.5f, 0, -0.8f)),
                Bolme(new Vector3(0.5f, 0, -0.8f), new Vector3(1.2f, 0, -0.8f)),
                // konsol: üst çekmecede kedili terlik, alt çekmecede resim defteri, üstünde annenin el çantası ve kaktüs
                B3Y("Mobilya/KrdKonsol", new Vector3(0.94f, 0, 1.75f), 90),
                B3Y("Esya/B3_TerlikKedi", new Vector3(0.955f, 0.632f, 1.75f), 90, durum: "giyilir"),
                B3Y("Esya/KrdResimDefteri", new Vector3(0.955f, 0.448f, 1.75f)),
                B3Y("Esya/KrdElCantasi", new Vector3(0.93f, 0.8f, 1.47f), 100),
                B3Y("Mobilya/Kaktus", new Vector3(-1.0f, 0f, 2.5f)), // yerde köşede (2026-12-16: konsolda çekmece açılınca düşüp kırılıyor, yıldız götürüyordu)
                // yanlış terlikler
                B3Y("Esya/B3_TerlikOrdek", new Vector3(-0.55f, 0, 0.9f), 160),
                B3Y("Esya/B3_TerlikBaba", new Vector3(-0.3f, 0.02f, 2.45f), 190),
                // zil kapının solunda yüksekte, interkom sağında; kedi resmi
                B3Y("Mobilya/B3_KapiZili", new Vector3(-0.85f, 2.1f, 2.8f)),
                B3Y("Mobilya/B3_Interkom", new Vector3(0.95f, 1.45f, 2.76f)),
                B3Y("Mobilya/KucukTablo", new Vector3(-0.85f, 1.5f, 2.77f)),
                B3Y("Mobilya/KrdPortmanto", new Vector3(1.2f, 0, 0.2f), 90),
            };
            b.cocukYeri = new Vector3(-0.35f, 0, -2.1f); b.cocukAci = 15f;
            b.ilkDurum = "terlik";

            var canta = B3Ver("elCantasi", Sonuc.Kaza, kaza: "elCantasi");
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "terlik", niyetSimge = B3Simge("terlik"), niyetRenk = misafir, hedef = "disKapi", yaklasma = 0.45f, hizCarpani = 0.95f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "yalinayak",
                    gecisler = new[] { B3Ver("kediTerlik", Sonuc.SonrakiDurum, sonraki: "duvar"), B3Ver("babaTerlik", Sonuc.Kaza, kaza: "babaTerlik"), canta },
                    ipucuAdimlari = new[] { new IpucuAdim("kediTerlik", "cocuk", new Metin("sv24.ipucu.terlik", "Önce terlik: kedili terlikler konsolun üstünde.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv24.plan.duvar", "Terlikler ayakta! Şimdi rujla duvara 'Hoş geldiniz' yazacak."), kimlik = "duvar", niyetSimge = ruj, niyetRenk = S04RujRengi,
                    hedef = "cizimYeri", yaklasma = 1.0f, hizCarpani = 0.7f, agirCekim = 20f, agirCekimMesafe = 1.5f, varinca = Varis.Kaza, sureDolunca = "duvar", // nefes payı (2026-12-16)
                    gecisler = new[] { new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = "cizimYeri", sonuc = Sonuc.SonrakiDurum, sonraki = "kapi" }, canta },
                    ipucuAdimlari = new[] { new IpucuAdim("defter", "cizimYeri", new Metin("sv24.ipucu.defter", "Konsolun alt rafındaki resim defterini duvara as: kart ona yazılsın.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv24.plan.kapi", "Kâğıda kocaman bir 'Hoş geldiniz' yazdı! Şimdi kapıyı açmaya koşuyor."), kimlik = "kapi", niyetSimge = kapi, niyetRenk = misafir,
                    hedef = "disKapi", yaklasma = 0.45f, hizCarpani = 0.8f, agirCekim = 16f, agirCekimMesafe = 1.5f, varinca = Varis.Kaza, sureDolunca = "kapiActi", // koşmaz, nefes payı (2026-12-16); A4 zorluk 2026-12-22: final tepesi 20 → 16
                    gecisler = new[] { B3Dokun("interkom", "acik", Sonuc.SonrakiDurum, sonraki: "interkom"), canta },
                    ipucuAdimlari = new[] { new IpucuAdim("interkom", null, new Metin("sv24.ipucu.interkom", "Kapının yanındaki interkoma bas: misafirle oradan konuşsun.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv24.plan.interkom", "İnterkom vızıldadı! Koşup misafirle konuşacak."), kimlik = "interkom", niyetSimge = zil, niyetRenk = misafir,
                    hedef = "interkom", yaklasma = 0.45f, kosar = true, varinca = Varis.Basari, varisHareketi = "Heyecan", gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "yalinayak", yazi = new Metin("sv24.kaza.yalinayak", "Yalınayak kapıyı açtı: misafir önce çocuğun çamurlu ayaklarıyla tanıştı!"), nereye = "disKapi", yaklasma = 0.45f, tetik = "kapiKanadi" },
                new Kaza { kimlik = "babaTerlik", yazi = new Metin("sv24.kaza.babaTerlik", "Babasının terlikleriyle kapıya kaydı: misafiri paspasla karşıladı!"), nereye = "disKapi", yaklasma = 0.45f, tetik = "kapiKanadi" },
                new Kaza { kimlik = "elCantasi", yazi = new Metin("sv24.kaza.elCantasi", "Annenin çantasından pudra fışkırdı: misafiri pembe bir bulut karşılayacak!"), nereye = "elCantasi", yaklasma = 0.32f },
                new Kaza { kimlik = "duvar", efekt = KazaEfekti.Cizim, yazi = new Metin("sv24.kaza.duvar", "Duvara kocaman kırmızı 'HOŞGELDİNİZ' yazdı. Biraz eğri ama çok samimi!"), nereye = "karalama", yaklasma = 0.38f },
                new Kaza { kimlik = "kapiActi", yazi = new Metin("sv24.kaza.kapiActi", "Kapıyı ardına kadar açtı: misafir yerine komşunun kedisi içeri daldı!"), nereye = "disKapi", yaklasma = 0.45f, tetik = "kapiKanadi" },
            };
        }

        // ================================================================== Seviye 26: Islak Kedi (Sv31)
        /// Seviye 26 (Banyo C · dar: sol şerit bölmeyle kapalı · T6, Bonus). Kedi banyonun ortasında oturuyor; çocuk onu küvette yıkayacak.
        /// Biri yeter: kurmalı arabayı kur ve sür (kedi arabanın peşine düşer, çocuk da onların) ya da raftaki ördeği küvete at (ördekle
        /// oynamaya koşar) / çocuğa ver. Yanlış: yumağı yere, sepete, küvete ya da çocuğa (kedi yumağa dalınca yakalanır), sabunu vermek.
        static void Sv31(BolumVerisi b)
        {
            var kopuk = Sprite_("Simgeler/kopuk") ?? B4Simge("kalp"); var kalp = Sprite_("Simgeler/kalp"); var kedi = Sprite_("Simgeler/kedi") ?? kalp;
            b.tur = BolumTuru.Sirali; b.ozel = BolumOzel.Bonus; b.gece = false;
            b.gorev = new Metin("sv31.gorev", "Bonus! Kediyi yıkayacak: çocuğu oyala, biri yeter!");
            b.gorevSimge = kedi;
            b.bitisYazisi = new Metin("sv31.bitis", "Kedi kupkuru, banyo da öyle!");
            b.oda = Prefab("Oda/Banyo");
            b.kameraYeri = new Vector3(-0.38f, 2.4f, -1.35f); b.kameraAdi = new Metin("kam.banyo", "BANYO · KAM 3");
            b.odaSiniri = new Vector4(-0.49f, 1.5f, -1.5f, 1.5f);
            b.cocukElinde = null; b.odaDurumu = null;
            b.tema = T6;
            b.yerlesimler = new[]
            {
                Bolme(new Vector3(-0.55f, 0, -1.5f), new Vector3(-0.55f, 0, 1.5f)),
                B4Yer("Mobilya/Kuvet", new Vector3(0.62f, 0, 1.12f), -90f),
                B4Yer("Mobilya/Lavabo", new Vector3(1.24f, 0, 0.2f), 90f),
                B4Yer("Mobilya/AynaDolabi", new Vector3(1.39f, 1.25f, 0.2f), 90f),
                B4Yer("Mobilya/Klozet", new Vector3(-0.1f, 0, -1.28f), 180f),
                B4Yer("Mobilya/BanyoRafi", new Vector3(1.37f, 1.55f, 0.85f)),
                // rafta lastik ördek (çocuk yetişemez); lavabo kenarında sabun; sepette kurmalı araba; yerde yumak (tuzak)
                B4Yer("Oyuncak/LastikOrdek", new Vector3(1.35f, 1.567f, 0.75f), -90f),
                B4Yer("Esya/Sabun", new Vector3(1.36f, 0.822f, -0.02f), 15f), // lavabonun kenarında (D1-17, A3b; eskiden çanağın içinden düşüyordu)
                B4Yer("Mobilya/B5_OyuncakSepeti", new Vector3(-0.2f, 0, 0.25f), 10f),
                B4Yer("Oyuncak/KurmaliAraba", new Vector3(-0.2f, 0.12f, 0.25f), 70f),
                B4Yer("Oyuncak/Yumak", new Vector3(0.15f, 0.06f, -0.65f)),
                B4Yer("Esya/BanyoPaspasi", new Vector3(0.45f, 0.012f, 0.5f), 90f),
                B4Yer("Karakter/Kedi", new Vector3(0.5f, 0.01f, -0.15f), 70f, durum: "oturuyor"),
            };
            b.cocukYeri = new Vector3(1.0f, 0, -1.2f); b.cocukAci = 330f;
            b.ilkDurum = "kedi";

            var g = new List<Gecis>
            {
                B4Dokun("araba", "gitti", Sonuc.SonrakiDurum, "kovala").BitisIle("sv31.bitis.araba", "Kedi arabanın peşine düştü, çocuk da kedinin: kimse ıslanmadı!"),
                B4Koy("ordek", "kuvet", Sonuc.SonrakiDurum, "ordek"),
                B4Koy("ordek", "cocuk", Sonuc.Basari, alir: true),
                B4Koy("sabun", "cocuk", Sonuc.Kaza, kaza: "kopukKedi", hemen: true),
                B4Koy("yumak", "kuvet", Sonuc.Kaza, kaza: "islakKedi", hemen: true),
                B4Koy("yumak", "cocuk", Sonuc.Kaza, kaza: "yakalandi", hemen: true),
            };
            foreach (var y in new[] { "yer", "alcak", "sepet", "klozet" }) g.Add(B4Koy("yumak", y, Sonuc.Kaza, kaza: "yakalandi", hemen: true));
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kedi", niyetSimge = kopuk, niyetRenk = BnyKopukMavi, hedef = "kedi", yaklasma = 0.45f, hizCarpani = 0.6f,
                    agirCekim = 20f, agirCekimMesafe = 1.2f, varinca = Varis.Kaza, sureDolunca = "kediBanyo",
                    gecisler = g.ToArray(), istek = new[] { "oyuncakAraba", "su" },
                    ipucuAdimlari = new[] { new IpucuAdim("araba", null, new Metin("sv31.ipucu.araba", "Sepetteki kurmalı arabaya dokun, anahtarını üç tur çevir: kedi peşine düşsün. Ördek de işe yarar!")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv31.plan.araba", "Araba vınladı, kedi peşinde! Çocuk da yarışı izlemeye koşuyor."),
                    kimlik = "kovala", niyetSimge = kalp, niyetRenk = BnySari, hedef = "arabaDuragi", yaklasma = 0.75f, kosar = true,
                    hayvan = "kedi", hayvanHedef = "arabaDuragi", hayvanKovalar = true,
                    varinca = Varis.Basari, varisHareketi = "Alkis", gecisler = new Gecis[0],
                },
                new Durum
                {
                    planYazisi = new Metin("sv31.plan.ordek", "Ördek küvette! Kedi unutuldu, ördekle oynamaya koşuyor."),
                    kimlik = "ordek", niyetSimge = kalp, niyetRenk = BnySari, hedef = "ordek", yaklasma = 0.6f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kediBanyo", yazi = new Metin("sv31.kaza.kediBanyo", "Kediyi kaptı, küvete daldırdı: tıss! Kedi havluluğa tırmandı, banyo sırılsıklam!"), nereye = "kuvet", yaklasma = 0.65f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "yakalandi", yazi = new Metin("sv31.kaza.yakalandi", "Kedi yumağa dalınca yakalandı: hop küvete! Köpükten bir tüy topu çıktı!"), nereye = "kuvet", yaklasma = 0.65f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "islakKedi", yazi = new Metin("sv31.kaza.islakKedi", "Yumak küvete düştü, kedi de peşinden: sırılsıklam bir kedi, çok mutlu bir çocuk!"), nereye = "kuvet", yaklasma = 0.65f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "kopukKedi", yazi = new Metin("sv31.kaza.kopukKedi", "Sabunu kaptı: kedi köpükten bir buluta döndü, tıslayarak kaçtı!"), nereye = "kedi", yaklasma = 0.4f, efekt = KazaEfekti.KediKabarir },
            };
        }
    }
}
