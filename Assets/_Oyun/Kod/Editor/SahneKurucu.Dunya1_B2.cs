using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 1 · Bölüm 2 "Öğle Telaşı" yeni seviyeleri (Tasarim/Dunya1_Plani.md, zorluk eğrisi satır 10, 12, 13, 14R, 15R):
    /// Sv10 Dans Pisti (Banyo, F8: sesle çek), Sv12 Deterjan Dolabı (Mutfak, F2 tersi + kilit), Sv13 Ördek Sifonu (Banyo, F10: kaynağı kes),
    /// Sv14 Ters Gün: Anneye Kek (Mutfak, F9 tersi), Sv15 Bonus: Tuvalet Kâğıdı Şenliği (Banyo, üç doğru yol).
    /// Tasarımlar: Tasarim/Seviyeler/Sv10..Sv15_*.md. Yeni varlıklar: Esya/B2_Radyo (+ Dunya/Seviye/B2_Radyo.cs), B2_Sampuan, B2_Corap,
    /// Mobilya/B2_TemizlikDolabi, Esya/B2_TozDeterjan, B2_Deterjan, B2_OrdekGorsel, B2_SuVanasi, B2_AnaVana, B2_TabureYeri, B2_KekKasesi;
    /// simgeler b2Sabun / b2Deterjan / b2Ordek / b2Kek / b2Rulo (Araclar/Arayuz/b2_simge.py). Yardımcıların hepsi B2 ön eklidir.
    /// </summary>
    public static partial class SahneKurucu
    {
        static void B2Prefablari()
        {
            // yeni balon simgeleri (b2_simge.py üretir): sprite olarak içe al
            foreach (var ad in new[] { "b2Sabun", "b2Deterjan", "b2Ordek", "b2Kek", "b2Rulo" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Kurucu] simge yok: " + yol); continue; }
                AssetDatabase.ImportAsset(yol);
                SpriteAyarlaYol(yol);
            }
            B2RadyoKur(); B2SampuanKur(); B2CorapKur();
            B2TemizlikDolabiKur(); B2TozDeterjanKur(); B2DeterjanKur();
            B2OrdekGorselKur(); B2VanaKur(false); B2VanaKur(true);
            B2TabureYeriKur(); B2KekKasesiKur();
        }

        static Sprite B2Simge(string ad) => Sprite_("Simgeler/" + ad) ?? Sprite_("Simgeler/kalp");

        /// Profil döndürme parçası (B1Canak gibi; dilim 30: ağ önbelleği başka profillerle karışmasın).
        static Canak3B B2Canak(Transform ust, string ad, Vector2[] profil, Color renk, Vector3 yer, int dilim = 30)
        {
            var g = Bos(ad, ust, yer, ust.gameObject.layer).gameObject;
            g.AddComponent<MeshFilter>(); g.AddComponent<MeshRenderer>();
            var c = g.AddComponent<Canak3B>(); c.profil = profil; c.dilim = dilim; c.renk = renk; c.Kur();
            return c;
        }

        /// "Dokunuldu eşya → durum" geçişi.
        static Gecis B2D(string esya, string yer, Sonuc sonuc, string sonraki = null, string kaza = null, bool gizli = false) =>
            new() { olay = OlayTuru.Dokunuldu, esya = esya, yer = yer, sonuc = sonuc, sonraki = sonraki, kaza = kaza, gizli = gizli };

        /// Banyonun sabit mobilyası (Seviye 6 ile aynı oda; remiks).
        static List<Yerlesim> B2BanyoTemel() => new()
        {
            new() { prefab = Prefab("Mobilya/Lavabo"), konum = new Vector3(-0.35f, 0, 1.24f) },
            new() { prefab = Prefab("Mobilya/AynaDolabi"), konum = new Vector3(-0.35f, 1.25f, 1.39f) },
            new() { prefab = Prefab("Mobilya/Klozet"), konum = new Vector3(-1.12f, 0, 1.47f) },
            new() { prefab = Prefab("Mobilya/HavluAskisi"), konum = new Vector3(0.36f, 1.05f, 1.47f) },
            new() { prefab = Prefab("Mobilya/Kuvet"), konum = new Vector3(1.095f, 0, 0.67f) },
            new() { prefab = Prefab("Mobilya/BanyoRafi"), konum = new Vector3(1.37f, 1.55f, 0.95f) },
            new() { prefab = Prefab("Mobilya/CamasirSepeti"), konum = new Vector3(-1.15f, 0, 0.5f) },
        };

        // ================================================================ prefablar
        /// Eski usul ahşap radyo (24 x 15 x 10 cm gövde, sapla 21 cm): ceviz kasa, solda kumaş hoparlör ve önünde dört ahşap çıta,
        /// sağda fildişi frekans kadranı (kırmızı ibre, çentikler), altta iki düğme, üstte deri taşıma sapı, dört kısa ayak
        /// (klozet rezervuarında sifon düğmesinin iki yanına basar). Üç nota (başta gizli) çalarken radyodan süzülür.
        /// Kimlik "radyo"; kısa dokunuş açar (B2_Radyo: "Dokunuldu radyo → calisti"). Kök tabanın ortası, önü -z.
        static void B2RadyoKur()
        {
            var k = new GameObject("B2_Radyo").transform;
            Color ceviz = new(0.46f, 0.29f, 0.18f), koyu = new(0.30f, 0.19f, 0.12f), kumas = new(0.74f, 0.64f, 0.47f);
            Color fildisi = new(0.90f, 0.85f, 0.72f), deri = new(0.36f, 0.24f, 0.16f), ibre = new(0.62f, 0.22f, 0.18f);
            const float w = 0.24f, h = 0.15f, d = 0.10f, ayak = 0.015f;
            float yo = ayak + h / 2f;
            Kutu(k, "Govde", new Vector3(w, h, d), 0.18f, Kutu3B.Malzeme.Ahsap, ceviz, new Vector3(0, yo, 0), true);
            // hoparlör: kumaş + önünde yatay ahşap çıtalar (ritimle kabarır)
            var hop = Bos("Hoparlor", k, new Vector3(-0.045f, yo, -d / 2f), k.gameObject.layer);
            Kutu(hop, "Kumas", new Vector3(0.12f, 0.105f, 0.006f), 0.15f, Kutu3B.Malzeme.Duz, kumas, new Vector3(0, 0, -0.002f));
            for (int i = 0; i < 4; i++)
                Kutu(hop, "Cita", new Vector3(0.124f, 0.008f, 0.006f), 0.4f, Kutu3B.Malzeme.Ahsap, koyu, new Vector3(0, -0.039f + i * 0.026f, -0.006f));
            // frekans kadranı, ibre ve çentikler
            var kadran = Kutu(k, "Kadran", new Vector3(0.075f, 0.04f, 0.006f), 0.25f, Kutu3B.Malzeme.Duz, fildisi, new Vector3(0.07f, yo + 0.028f, -d / 2f - 0.002f));
            Kutu(k, "Ibre", new Vector3(0.003f, 0.032f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, ibre, new Vector3(0.058f, yo + 0.028f, -d / 2f - 0.006f));
            for (int i = 0; i < 5; i++)
                Kutu(k, "Centik", new Vector3(0.002f, 0.007f, 0.003f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0.045f + i * 0.0125f, yo + 0.041f, -d / 2f - 0.005f));
            // iki düğme (üstlerinde fildişi çizgi)
            foreach (float x in new[] { 0.048f, 0.092f })
            {
                Kutu(k, "Dugme", new Vector3(0.026f, 0.026f, 0.018f), 0.5f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(x, yo - 0.035f, -d / 2f - 0.008f));
                Kutu(k, "DugmeCizgi", new Vector3(0.003f, 0.011f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, fildisi, new Vector3(x, yo - 0.03f, -d / 2f - 0.018f));
            }
            // ayaklar (sifon düğmesinin iki yanına basar) ve deri taşıma sapı
            foreach (float x in new[] { -0.095f, 0.095f })
                foreach (float z in new[] { -0.03f, 0.03f })
                    Kutu(k, "Ayak", new Vector3(0.03f, ayak, 0.022f), 0.4f, Kutu3B.Malzeme.Duz, koyu, new Vector3(x, ayak / 2f, z));
            foreach (float x in new[] { -0.075f, 0.075f })
                Kutu(k, "SapAyak", new Vector3(0.014f, 0.03f, 0.014f), 0.4f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(x, ayak + h + 0.015f, 0));
            Kutu(k, "Sap", new Vector3(0.17f, 0.016f, 0.02f), 0.5f, Kutu3B.Malzeme.Duz, deri, new Vector3(0, ayak + h + 0.035f, 0));
            // notalar: baş (yatık), sap, bayrak; sıcak, kırık tonlar
            Color[] nr = { new(0.86f, 0.66f, 0.32f), new(0.60f, 0.40f, 0.28f), new(0.78f, 0.50f, 0.34f) };
            var notalar = new Transform[nr.Length];
            for (int i = 0; i < nr.Length; i++)
            {
                var n = Bos("Nota" + i, k, new Vector3(0, 0.2f, -0.03f), k.gameObject.layer);
                Kutu(n, "Bas", new Vector3(0.026f, 0.019f, 0.01f), 0.5f, Kutu3B.Malzeme.Duz, nr[i], Vector3.zero).transform.localEulerAngles = new Vector3(0, 0, 22f);
                Kutu(n, "Sap", new Vector3(0.005f, 0.05f, 0.005f), 0.3f, Kutu3B.Malzeme.Duz, nr[i], new Vector3(0.011f, 0.025f, 0));
                Kutu(n, "Bayrak", new Vector3(0.018f, 0.007f, 0.005f), 0.3f, Kutu3B.Malzeme.Duz, nr[i], new Vector3(0.019f, 0.046f, 0)).transform.localEulerAngles = new Vector3(0, 0, -25f);
                notalar[i] = n;
            }
            var s = KucukEsya(k, "radyo", new Vector3(0, 0.105f, 0), new Vector3(w, 0.21f, d), 0.16f, 0.9f, FizikMalzemesi("MtfAhsap", 0.1f, 0.7f), ceviz);
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = BnySinir;
            var r = k.gameObject.AddComponent<B2_Radyo>(); r.kadran = kadran; r.hoparlor = hop; r.notalar = notalar;
            Kaydet(k, "Esya/B2_Radyo");
        }

        /// Ballı şampuan (büyük boy: 22 cm): bal rengi şişe, krem etiket (mürdüm çiçek), kahve kapak. Kazada patlar, köpük saçılır.
        static void B2SampuanKur()
        {
            var k = new GameObject("B2_Sampuan").transform;
            Color bal = new(0.80f, 0.55f, 0.24f), etiket = new(0.93f, 0.89f, 0.78f), kapak = new(0.36f, 0.24f, 0.17f), cicek = new(0.55f, 0.34f, 0.42f);
            Kutu(k, "Govde", new Vector3(0.075f, 0.16f, 0.045f), 0.45f, Kutu3B.Malzeme.Plastik, bal, new Vector3(0, 0.08f, 0), true);
            Kutu(k, "Etiket", new Vector3(0.077f, 0.07f, 0.047f), 0.4f, Kutu3B.Malzeme.Duz, etiket, new Vector3(0, 0.075f, 0));
            Kutu(k, "Cicek", new Vector3(0.024f, 0.024f, 0.049f), 0.5f, Kutu3B.Malzeme.Duz, cicek, new Vector3(0, 0.08f, 0));
            Kutu(k, "Omuz", new Vector3(0.055f, 0.022f, 0.036f), 0.45f, Kutu3B.Malzeme.Plastik, bal * 0.94f, new Vector3(0, 0.168f, 0));
            Kutu(k, "Kapak", new Vector3(0.036f, 0.028f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, kapak, new Vector3(0, 0.19f, 0));
            var s = KucukEsya(k, "sampuan", new Vector3(0, 0.1f, 0), new Vector3(0.075f, 0.205f, 0.048f), 0.11f, 0.3f, FizikMalzemesi("Plastik", 0.35f, 0.5f), bal);
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = BnySinir;
            var kp = k.gameObject.AddComponent<KopukPatlamasi>(); kp.renk = new Color(0.97f, 0.94f, 0.86f); kp.adet = 8; kp.guc = 0.8f;
            Buyut(k, 1.15f, 0.35f);
            Kaydet(k, "Esya/B2_Sampuan");
        }

        /// Yün çorap (L biçimi, 20 cm konç + 11 cm ayak): hardal, topuk/burun/konç bandı kiremit. Gizli çözüm: çorapla "kuru kaydırak".
        static void B2CorapKur()
        {
            var k = new GameObject("B2_Corap").transform;
            Color hardal = new(0.78f, 0.60f, 0.30f), serit = new(0.58f, 0.27f, 0.22f);
            Kutu(k, "Konc", new Vector3(0.07f, 0.03f, 0.17f), 0.5f, Kutu3B.Malzeme.Duz, hardal, new Vector3(0, 0.015f, 0.055f), true);
            Kutu(k, "Ayak", new Vector3(0.11f, 0.028f, 0.07f), 0.5f, Kutu3B.Malzeme.Duz, hardal, new Vector3(0.035f, 0.014f, -0.03f), true);
            Kutu(k, "Burun", new Vector3(0.03f, 0.03f, 0.072f), 0.5f, Kutu3B.Malzeme.Duz, serit, new Vector3(0.078f, 0.015f, -0.03f));
            Kutu(k, "Topuk", new Vector3(0.035f, 0.031f, 0.04f), 0.5f, Kutu3B.Malzeme.Duz, serit, new Vector3(-0.012f, 0.0155f, -0.045f));
            foreach (float z in new[] { 0.12f, 0.135f })
                Kutu(k, "Bant", new Vector3(0.072f, 0.031f, 0.008f), 0.4f, Kutu3B.Malzeme.Duz, serit, new Vector3(0, 0.0155f, z));
            var s = KucukEsya(k, "corap", new Vector3(0.02f, 0.015f, 0.04f), new Vector3(0.13f, 0.03f, 0.21f), 0.11f, 0.05f, FizikMalzemesi("Kumas", 0.05f, 0.9f), hardal);
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = BnySinir;
            Kaydet(k, "Esya/B2_Corap");
        }

        /// Temizlik dolabı (70 x 95 x 42 cm, KapakliDolap ölçüsünde, mutfağın adaçayı yeşili): ortada raf, rafta sabit süs temizlik
        /// eşyaları (sprey, sünger, kiremit şişe). Kapağında beyaz çocuk kilidi mandalı. Menteşe SAĞDA (kapak kameradan uzağa açılır),
        /// bölüm başında AÇIK. Kapanınca içindekiler "temizlikKapali" yayınlar; iç yuva "temizlikIci", üstü "dolap" (alçak).
        /// Acilir kimliği "temizlikDolabi" (Dokunuldu → acik/kapali).
        static void B2TemizlikDolabiKur()
        {
            const float w = 0.7f, h = 0.95f, d = 0.42f;
            var k = new GameObject("B2_TemizlikDolabi").transform;
            Color govde = MtfDolapRengi;
            Govde(k, w, h, d, govde, 0.48f);
            Carpisma(k);
            // rafta süs eşyaları (çarpışmasız, taşınmaz): sprey, sünger, kiremit renkli şişe
            const float raf = 0.4875f;
            Color sprey = new(0.55f, 0.66f, 0.72f), beyaz = new(0.94f, 0.93f, 0.88f);
            Kutu(k, "Sprey", new Vector3(0.06f, 0.15f, 0.045f), 0.4f, Kutu3B.Malzeme.Plastik, sprey, new Vector3(-0.2f, raf + 0.075f, 0.03f), true);
            Kutu(k, "SpreyBas", new Vector3(0.035f, 0.03f, 0.05f), 0.35f, Kutu3B.Malzeme.Plastik, beyaz, new Vector3(-0.2f, raf + 0.165f, 0.025f));
            Kutu(k, "SpreyTetik", new Vector3(0.012f, 0.03f, 0.014f), 0.4f, Kutu3B.Malzeme.Plastik, beyaz, new Vector3(-0.2f, raf + 0.14f, 0.0f));
            Kutu(k, "Sunger", new Vector3(0.1f, 0.035f, 0.065f), 0.35f, Kutu3B.Malzeme.Duz, new Color(0.84f, 0.76f, 0.42f), new Vector3(-0.02f, raf + 0.0175f, -0.02f), true);
            Kutu(k, "SungerYesil", new Vector3(0.1f, 0.012f, 0.065f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.36f, 0.52f, 0.32f), new Vector3(-0.02f, raf + 0.041f, -0.02f));
            Kutu(k, "Sise", new Vector3(0.07f, 0.17f, 0.05f), 0.45f, Kutu3B.Malzeme.Plastik, new Color(0.72f, 0.42f, 0.32f), new Vector3(0.18f, raf + 0.085f, 0.04f), true);
            Kutu(k, "SiseKapak", new Vector3(0.03f, 0.03f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, beyaz, new Vector3(0.18f, raf + 0.185f, 0.04f));
            // kapak: menteşe sağda; kapakta kulp (solda) ve çocuk kilidi mandalı
            var a = k.gameObject.AddComponent<Acilir>(); a.kimlik = "temizlikDolabi"; a.tur = Acilir.Tur.Kapak;
            var mentese = Bos("Mentese", k, new Vector3(w / 2 - 0.01f, 0.06f, -d / 2 - 0.012f), k.gameObject.layer);
            float kh = h - 0.09f;
            var kapak = Kutu(mentese, "Kapak", new Vector3(w - 0.03f, kh, 0.022f), 0.1f, Kutu3B.Malzeme.Duz, govde * 1.05f, new Vector3(-(w / 2 - 0.01f), kh / 2, 0), true);
            kapak.carpisma = true; kapak.Kur();
            Kutu(mentese, "Pano", new Vector3(w - 0.16f, h - 0.24f, 0.01f), 0.15f, Kutu3B.Malzeme.Duz, govde * 0.92f, new Vector3(-(w / 2 - 0.01f), kh / 2, -0.014f));
            Kutu(mentese, "Kulp", new Vector3(0.025f, 0.12f, 0.025f), 0.5f, Kutu3B.Malzeme.Plastik, Kulp, new Vector3(-(w - 0.08f), kh * 0.55f, -0.024f));
            Kutu(mentese, "CocukKilidi", new Vector3(0.05f, 0.03f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, beyaz, new Vector3(-(w - 0.08f), kh * 0.75f, -0.022f));
            Kutu(mentese, "KilitDili", new Vector3(0.012f, 0.045f, 0.012f), 0.4f, Kutu3B.Malzeme.Plastik, beyaz, new Vector3(-(w - 0.05f), kh * 0.75f, -0.03f));
            a.parca = mentese; a.acikDonus = new Vector3(0, -110f, 0); a.acik = true;
            a.icMerkez = new Vector3(0, h / 2, 0); a.icBoyut = new Vector3(w - 0.06f, h, d - 0.04f);
            a.kapaliYer = "temizlikKapali";
            var ic = Ekle<Yuva>(k, "IcYeri", new Vector3(0, 0.06f, -0.02f)); ic.kimlik = "temizlikIci"; ic.serbest = true; ic.alan = new Vector2(0.28f, 0.17f);
            a.icYuva = ic;
            var ust = Ekle<Yuva>(k, "UstYeri", new Vector3(0, h, 0)); ust.kimlik = "dolap"; ust.serbest = true; ust.alan = new Vector2(0.33f, 0.19f);
            Kaydet(k, "Mobilya/B2_TemizlikDolabi");
        }

        /// Toz deterjan kutusu (15 x 20 x 7,5 cm karton): turuncu, arduvaz bant, beyaz "köpük bulutu" etiketi. Kazada toz bulutu saçar.
        static void B2TozDeterjanKur()
        {
            var k = new GameObject("B2_TozDeterjan").transform;
            Color karton = new(0.86f, 0.50f, 0.26f), bant = new(0.32f, 0.45f, 0.60f), beyaz = new(0.96f, 0.95f, 0.91f);
            Kutu(k, "Kutu", new Vector3(0.15f, 0.2f, 0.075f), 0.12f, Kutu3B.Malzeme.Duz, karton, new Vector3(0, 0.1f, 0), true);
            Kutu(k, "Bant", new Vector3(0.152f, 0.04f, 0.077f), 0.12f, Kutu3B.Malzeme.Duz, bant, new Vector3(0, 0.155f, 0));
            Kutu(k, "Bulut", new Vector3(0.07f, 0.045f, 0.078f), 0.5f, Kutu3B.Malzeme.Duz, beyaz, new Vector3(-0.015f, 0.085f, 0));
            Kutu(k, "Bulut2", new Vector3(0.045f, 0.035f, 0.079f), 0.5f, Kutu3B.Malzeme.Duz, beyaz, new Vector3(0.03f, 0.095f, 0));
            Kutu(k, "Tutamak", new Vector3(0.06f, 0.012f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, bant, new Vector3(0, 0.206f, 0));
            var s = KucukEsya(k, "tozDeterjan", new Vector3(0, 0.103f, 0), new Vector3(0.15f, 0.206f, 0.077f), 0.12f, 0.6f, FizikMalzemesi("Kagit", 0.05f, 0.8f), beyaz);
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = MtfSinir;
            var kp = k.gameObject.AddComponent<KopukPatlamasi>(); kp.renk = beyaz; kp.adet = 10; kp.guc = 0.7f;
            Kaydet(k, "Esya/B2_TozDeterjan");
        }

        /// Bulaşık deterjanı (büyük boy: 26 cm): zeytin yeşili şişe, krem etiket, etikette kırmızı elma (çocuk "elma suyu" sanıyor),
        /// krem kapak ve akıtma ucu. Kazada patlar, yeşilimsi köpük saçılır. Kimlik "deterjan".
        static void B2DeterjanKur()
        {
            var k = new GameObject("B2_Deterjan").transform;
            Color yesil = new(0.55f, 0.66f, 0.28f), krem = new(0.93f, 0.90f, 0.80f), elma = new(0.72f, 0.26f, 0.22f), yaprak = new(0.36f, 0.52f, 0.26f);
            Kutu(k, "Govde", new Vector3(0.08f, 0.17f, 0.05f), 0.45f, Kutu3B.Malzeme.Plastik, yesil, new Vector3(0, 0.085f, 0), true);
            Kutu(k, "Omuz", new Vector3(0.058f, 0.024f, 0.04f), 0.45f, Kutu3B.Malzeme.Plastik, yesil * 0.95f, new Vector3(0, 0.18f, 0));
            Kutu(k, "Kapak", new Vector3(0.032f, 0.03f, 0.032f), 0.4f, Kutu3B.Malzeme.Plastik, krem, new Vector3(0, 0.205f, 0));
            Kutu(k, "Uc", new Vector3(0.012f, 0.022f, 0.012f), 0.4f, Kutu3B.Malzeme.Plastik, krem, new Vector3(0, 0.229f, 0));
            Kutu(k, "Etiket", new Vector3(0.082f, 0.065f, 0.052f), 0.4f, Kutu3B.Malzeme.Duz, krem, new Vector3(0, 0.08f, 0));
            Kutu(k, "Elma", new Vector3(0.028f, 0.026f, 0.054f), 0.5f, Kutu3B.Malzeme.Duz, elma, new Vector3(0, 0.08f, 0));
            Kutu(k, "Yaprak", new Vector3(0.012f, 0.008f, 0.055f), 0.5f, Kutu3B.Malzeme.Duz, yaprak, new Vector3(0.007f, 0.096f, 0)).transform.localEulerAngles = new Vector3(0, 0, 25f);
            var s = KucukEsya(k, "deterjan", new Vector3(0, 0.118f, 0), new Vector3(0.08f, 0.236f, 0.054f), 0.11f, 0.4f, FizikMalzemesi("Plastik", 0.35f, 0.5f), yesil);
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = MtfSinir;
            var kp = k.gameObject.AddComponent<KopukPatlamasi>(); kp.renk = new Color(0.86f, 0.93f, 0.76f); kp.adet = 9; kp.guc = 0.85f;
            Buyut(k, 1.1f, 0.4f);
            Kaydet(k, "Esya/B2_Deterjan");
        }

        /// Çocuğun elindeki lastik ördek (yalnız görüntü: çarpışma/gövde yok; Cocuk.Tut). LastikOrdek ile aynı biçim, "Tutamak" gövdede.
        static void B2OrdekGorselKur()
        {
            var k = new GameObject("B2_OrdekGorsel").transform;
            Color sari = new(1f, 0.82f, 0.25f);
            Kutu(k, "Govde", new Vector3(0.1f, 0.07f, 0.12f), 0.5f, Kutu3B.Malzeme.Plastik, sari, new Vector3(0, 0.035f, 0.005f), true);
            Kutu(k, "Kuyruk", new Vector3(0.05f, 0.04f, 0.03f), 0.5f, Kutu3B.Malzeme.Plastik, sari, new Vector3(0, 0.06f, 0.06f));
            Kutu(k, "Bas", new Vector3(0.065f, 0.065f, 0.06f), 0.5f, Kutu3B.Malzeme.Plastik, sari, new Vector3(0, 0.095f, -0.035f), true);
            Kutu(k, "Gaga", new Vector3(0.035f, 0.016f, 0.03f), 0.5f, Kutu3B.Malzeme.Plastik, BnyTuruncu, new Vector3(0, 0.088f, -0.075f));
            foreach (float x in new[] { -0.018f, 0.018f })
                Kutu(k, "Goz", new Vector3(0.01f, 0.012f, 0.006f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.12f, 0.09f, 0.07f), new Vector3(x, 0.105f, -0.064f));
            var tut = new GameObject("Tutamak").transform; tut.SetParent(k, false); tut.localPosition = new Vector3(0, 0.03f, 0.01f);
            k.localScale = Vector3.one * 1.3f;
            Kaydet(k, "Esya/B2_OrdekGorsel");
        }

        /// Su vanası (DokunEsya, bir kez kapanır kalır). ana=false: klozetin ara musluğu (krom flanş ve gövde, klozete giden örgülü hortum,
        /// arduvaz mavisi kol), duvarda 22 cm'de; kimlik "klozetVanasi". ana=true: evin ana vanası (pirinç dikey boru, kırmızı kol,
        /// krem karton etiket), lavabo dolabının içinde arka duvarda; kimlik "anaVana". Kol dikey = açık, yatay = kapalı (MtfVana gibi).
        /// Ön yüzü yerel -z, kök duvar yüzeyinde.
        static void B2VanaKur(bool ana)
        {
            var k = new GameObject(ana ? "B2_AnaVana" : "B2_SuVanasi").transform;
            Transform acik, kapali; BoxCollider col;
            if (!ana)
            {
                Color kol = new(0.36f, 0.48f, 0.62f), hortum = new(0.70f, 0.71f, 0.72f);
                Kutu(k, "Flans", new Vector3(0.055f, 0.055f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, 0, -0.005f));
                Kutu(k, "Govde", new Vector3(0.032f, 0.032f, 0.05f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, 0, -0.03f), true);
                Kutu(k, "Somun", new Vector3(0.022f, 0.022f, 0.022f), 0.3f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(-0.024f, 0, -0.035f));
                Kutu(k, "Hortum", new Vector3(0.16f, 0.013f, 0.013f), 0.5f, Kutu3B.Malzeme.Duz, hortum, new Vector3(-0.11f, 0, -0.035f));
                acik = Bos("Acik", k, Vector3.zero, k.gameObject.layer);
                Kutu(acik, "Kol", new Vector3(0.02f, 0.07f, 0.018f), 0.45f, Kutu3B.Malzeme.Plastik, kol, new Vector3(0, 0.025f, -0.062f));
                kapali = Bos("Kapali", k, Vector3.zero, k.gameObject.layer);
                Kutu(kapali, "Kol", new Vector3(0.07f, 0.02f, 0.018f), 0.45f, Kutu3B.Malzeme.Plastik, kol, new Vector3(0.025f, 0, -0.062f));
                col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(-0.03f, 0.01f, -0.04f); col.size = new Vector3(0.2f, 0.12f, 0.09f);
                k.localScale = Vector3.one * 1.3f; // telefonda dokunulur boy
            }
            else
            {
                Color kol = new(0.72f, 0.24f, 0.20f), etiket = new(0.90f, 0.85f, 0.72f);
                Kutu(k, "Boru", new Vector3(0.028f, 0.6f, 0.028f), 0.4f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0, 0, -0.022f));
                foreach (float y in new[] { -0.2f, 0.2f })
                    Kutu(k, "Kelepce", new Vector3(0.05f, 0.015f, 0.04f), 0.3f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, y, -0.017f));
                Kutu(k, "Govde", new Vector3(0.06f, 0.07f, 0.06f), 0.3f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0, 0, -0.04f), true);
                acik = Bos("Acik", k, Vector3.zero, k.gameObject.layer);
                Kutu(acik, "Kol", new Vector3(0.026f, 0.14f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, kol, new Vector3(0, 0.05f, -0.08f));
                kapali = Bos("Kapali", k, Vector3.zero, k.gameObject.layer);
                Kutu(kapali, "Kol", new Vector3(0.14f, 0.026f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, kol, new Vector3(0.06f, 0, -0.08f));
                Kutu(k, "Etiket", new Vector3(0.045f, 0.055f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, etiket, new Vector3(-0.045f, -0.055f, -0.045f)).transform.localEulerAngles = new Vector3(0, 0, 8f);
                col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0.02f, 0.02f, -0.06f); col.size = new Vector3(0.2f, 0.22f, 0.1f);
            }
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = ana ? "anaVana" : "klozetVanasi"; d.acik = true; d.tekSefer = true;
            d.acikGorunum = acik.gameObject; d.kapaliGorunum = kapali.gameObject;
            Kaydet(k, "Esya/" + (ana ? "B2_AnaVana" : "B2_SuVanasi"));
        }

        /// Tabure yeri (yerde nokta yuva "tabureYeri", yalnız tabureyi kabul eder): tezgâhın önü. İşareti iki sarı ayak izi
        /// (ipucunda görünür); izler yerel +z'ye (tezgâha) bakar.
        static void B2TabureYeriKur()
        {
            var k = new GameObject("B2_TabureYeri").transform;
            var y = k.gameObject.AddComponent<Yuva>(); y.kimlik = "tabureYeri"; y.kabul = new[] { "tabure" }; y.yaricap = 0.32f;
            var isaret = Bos("Isaret", k, new Vector3(0, 0.004f, 0), k.gameObject.layer);
            foreach (float sx in new[] { -0.065f, 0.065f })
            {
                Kutu(isaret, "Taban", new Vector3(0.055f, 0.006f, 0.1f), 0.5f, Kutu3B.Malzeme.Plastik, MtfSari, new Vector3(sx, 0, -0.01f));
                for (int j = 0; j < 3; j++)
                    Kutu(isaret, "Parmak", new Vector3(0.016f, 0.006f, 0.016f), 0.5f, Kutu3B.Malzeme.Plastik, MtfSari, new Vector3(sx - 0.018f + j * 0.018f, 0, 0.056f));
            }
            y.isaret = isaret;
            Kaydet(k, "Esya/B2_TabureYeri");
        }

        /// Kek kasesi (çap 25 cm seramik): arduvaz mavisi kâse, içi ağzına kadar kek hamuru (hafif kubbe, kenarından iki damla),
        /// hamura batmış tahta kaşık. Kırılgan. Kimlik "kekKasesi".
        static void B2KekKasesiKur()
        {
            var k = new GameObject("B2_KekKasesi").transform;
            Color kase = new(0.40f, 0.53f, 0.60f), hamur = new(0.92f, 0.78f, 0.50f), kasik = new(0.74f, 0.56f, 0.38f);
            B2Canak(k, "Kase", new[] { new Vector2(0f, 0f), new Vector2(0.055f, 0f), new Vector2(0.068f, 0.008f), new Vector2(0.1f, 0.045f), new Vector2(0.118f, 0.09f), new Vector2(0.123f, 0.112f), new Vector2(0.112f, 0.115f) }, kase, Vector3.zero);
            B2Canak(k, "Hamur", new[] { new Vector2(0.113f, 0.104f), new Vector2(0.08f, 0.111f), new Vector2(0.04f, 0.117f), new Vector2(0f, 0.12f) }, hamur, Vector3.zero);
            Kutu(k, "Damla", new Vector3(0.016f, 0.03f, 0.008f), 0.5f, Kutu3B.Malzeme.Duz, hamur, new Vector3(-0.121f, 0.098f, 0f)).transform.localEulerAngles = new Vector3(0, 90f, 8f);
            Kutu(k, "Damla2", new Vector3(0.014f, 0.022f, 0.008f), 0.5f, Kutu3B.Malzeme.Duz, hamur, new Vector3(0.02f, 0.102f, -0.122f));
            var ks = Bos("Kasik", k, new Vector3(0.03f, 0.112f, 0.01f), k.gameObject.layer); ks.localEulerAngles = new Vector3(10f, 0, -32f);
            Kutu(ks, "Sap", new Vector3(0.016f, 0.19f, 0.009f), 0.5f, Kutu3B.Malzeme.Ahsap, kasik, new Vector3(0, 0.095f, 0));
            Kutu(ks, "Kepce", new Vector3(0.038f, 0.045f, 0.012f), 0.5f, Kutu3B.Malzeme.Ahsap, kasik, new Vector3(0, -0.01f, 0));
            var s = KucukEsya(k, "kekKasesi", new Vector3(0, 0.06f, 0), new Vector3(0.25f, 0.12f, 0.25f), 0.16f, 0.6f, FizikMalzemesi("Seramik", 0.08f, 0.6f), hamur);
            s.kirilgan = true; s.tutus = SurukleEsya.TutusTuru.Kucak; s.odaSiniri = MtfSinir;
            Kaydet(k, "Esya/B2_KekKasesi");
        }

        // ================================================================ Sv10: Banyo — Dans Pisti
        /// Güdü: çocuk lavabodaki sabunu yere sürtüp banyoyu kaydırak yapacak. Kural (F8, sesle çek): klozetin rezervuarındaki eski
        /// radyoyu aç → müzik başlar, çocuk sabunu unutur, radyoya koşup dans eder. Uzun yol: sabunu yükseğe kaldır → çocuk küvetteki
        /// şampuana yönelir; onu da kaldır → başarı. Yanlış: sabunu/şampuanı alçağa (sepet, küvet, klozet, kilitsiz lavabo dolabı, yer).
        /// Gizli: çamaşır sepetindeki yün çorabı çocuğa ver (ya da yere koy) → çorapla kuru kaydırak.
        static void Sv10(BolumVerisi b)
        {
            var sabunS = B2Simge("b2Sabun"); var muzik = Sprite_("Simgeler/muzik") ?? sabunS;
            Color sabunRenk = new(0.84f, 0.52f, 0.58f), sampuanRenk = new(0.80f, 0.55f, 0.24f), muzikRenk = new(0.52f, 0.38f, 0.58f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv10.gorev", "Çocuk sabunla banyoyu kaydırak yapacak!");
            b.gorevSimge = sabunS;
            b.bitisYazisi = new Metin("sv10.bitis", "Pist kupkuru, dans kralı sahnede!");
            b.oda = Prefab("Oda/Banyo");
            b.kameraYeri = new Vector3(-0.62f, 2.4f, -1.35f); b.kameraAdi = new Metin("kam.banyo", "BANYO · KAM 3"); b.odaSiniri = BnySinir;
            b.cocukElinde = null; b.gece = false;
            // Banyo C (Bölüm 2 · Seviye 11, 2026-12-14): dar banyo. Sol önde bölme (kapalı şerit), küvet arka duvar boyunca, lavabo ve
            // aynalı dolap sağ duvarda, klozet sol arkada (radyo rezervuarında), çamaşır sepeti bölmenin ucunda. T6, sarı vurgu.
            b.tema = T6;
            var y = new List<Yerlesim>
            {
                Bolme(new Vector3(-0.8f, 0, -1.5f), new Vector3(-0.8f, 0, 0.1f)),
                new() { prefab = Prefab("Mobilya/Kuvet"), konum = new Vector3(0.55f, 0, 1.12f), aci = -90 },
                new() { prefab = Prefab("Mobilya/Lavabo"), konum = new Vector3(1.24f, 0, 0.05f), aci = 90 },
                new() { prefab = Prefab("Mobilya/AynaDolabi"), konum = new Vector3(1.39f, 1.25f, 0.05f), aci = 90 },
                new() { prefab = Prefab("Mobilya/Klozet"), konum = new Vector3(-1.12f, 0, 1.47f) },
                new() { prefab = Prefab("Mobilya/HavluAskisi"), konum = new Vector3(-0.58f, 1.05f, 1.47f) },
                new() { prefab = Prefab("Mobilya/BanyoRafi"), konum = new Vector3(1.37f, 1.55f, 1.05f) },
                new() { prefab = Prefab("Mobilya/CamasirSepeti"), konum = new Vector3(-1.2f, 0, 0.55f) },
                // sabun lavabonun kenarında; radyo klozetin rezervuarında (ayakları sifon düğmesinin iki yanında)
                new() { prefab = Prefab("Esya/Sabun"), konum = new Vector3(1.36f, 0.822f, -0.17f), aci = 105 },
                new() { prefab = Prefab("Esya/B2_Radyo"), konum = new Vector3(-1.12f, 0.83f, 1.375f) },
                // küvette ballı şampuan (ikinci plan) ve lastik ördek (fizik oyuncağı)
                new() { prefab = Prefab("Esya/B2_Sampuan"), konum = new Vector3(0.05f, 0.105f, 1.2f), aci = 110 },
                new() { prefab = Prefab("Oyuncak/LastikOrdek"), konum = new Vector3(1.1f, 0.105f, 1.08f), aci = 220 },
                // çamaşır sepetinin üstünde yün çorap (gizli)
                new() { prefab = Prefab("Esya/B2_Corap"), konum = new Vector3(-1.22f, 0.47f, 0.55f), aci = 20 },
                new() { prefab = Prefab("Esya/BanyoPaspasi"), konum = new Vector3(0.5f, 0.012f, 0.42f), aci = 90 },
            };
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(0.45f, 0, -0.95f); b.cocukAci = 60f; // kapıdan girmiş, gözü lavabodaki sabunda
            b.ilkDurum = "sabun";

            var radyo = B2D("radyo", "calisti", Sonuc.SonrakiDurum, sonraki: "dans");
            void Corap(List<Gecis> l)
            {
                l.Add(MtfG("corap", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv10.bitis.corap", "Yün çoraplarla kuru kaydırak: banyo sapasağlam!"));
                l.Add(MtfG("corap", "yer", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv10.bitis.corap", "Yün çoraplarla kuru kaydırak: banyo sapasağlam!"));
            }
            // sabun çocuğun yetiştiği her yerde: yere özgü komik son
            void SabunYanlis(List<Gecis> l, bool hemen)
            {
                l.Add(BnyKoy("sabun", "sepet", "sepet", hemen));
                l.Add(BnyKoy("sabun", "kuvet", "kuvet", hemen));
                l.Add(BnyKoy("sabun", "klozet", "klozet", hemen));
                l.Add(BnyKoy("sabun", "lavaboIci", "lavabo", hemen));
                l.Add(BnyKoy("sabun", "lavaboKapali", "lavabo", hemen)); // lavabo dolabında çocuk kilidi yok
                l.Add(BnyKoy("sabun", "yer", "alcak", hemen));
                l.Add(BnyKoy("sabun", "alcak", "alcak", hemen));
                l.Add(BnyKoy("sabun", "cocuk", "cocuk", hemen: true));
            }

            var g1 = new List<Gecis> { radyo };
            foreach (var yer in new[] { "aynaIci", "aynaKapali", "banyoRafi", "yuksek" }) g1.Add(MtfG("sabun", yer, Sonuc.SonrakiDurum, sonraki: "sampuan"));
            SabunYanlis(g1, false);
            Corap(g1);

            var g2 = new List<Gecis> { radyo };
            foreach (var yer in new[] { "aynaIci", "aynaKapali", "banyoRafi", "yuksek" }) g2.Add(MtfG("sampuan", yer, Sonuc.Basari).BitisIle("sv10.bitis.sampuan", "Sabun da şampuan da yukarıda: kaydırak iptal, pist kupkuru!"));
            foreach (var yer in new[] { "sepet", "kuvet", "klozet", "lavaboIci", "lavaboKapali", "yer", "alcak" }) g2.Add(BnyKoy("sampuan", yer, "sampuanAlcak"));
            g2.Add(BnyKoy("sampuan", "cocuk", "sampuanAlcak", hemen: true));
            SabunYanlis(g2, true); // sabunu yeniden boyuna indirmek: hemen kapar
            Corap(g2);

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "sabun", niyetSimge = sabunS, niyetRenk = sabunRenk, hedef = "sabun", yaklasma = 0.5f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kaydirak",
                    gecisler = g1.ToArray(),
                    ipucuEsya = "radyo", ipucuYazisi = new Metin("sv10.ipucu.radyo", "Klozetin üstündeki radyoya dokun: müzik başlarsa sabun unutulur!"),
                },
                new Durum
                {
                    planYazisi = new Metin("sv10.plan.sampuan", "Sabun yukarıda: şimdi küvetteki şampuana gidiyor!"),
                    kimlik = "sampuan", niyetSimge = sabunS, niyetRenk = sampuanRenk, hedef = "sampuan", yaklasma = 0.6f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sampuanKaydirak",
                    gecisler = g2.ToArray(),
                    ipucuEsya = "radyo", ipucuYazisi = new Metin("sv10.ipucu.sampuan", "Şampuanı da yukarı kaldır, ya da radyoyu aç: dans her şeyi unutturur."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv10.plan.dans", "Müzik başladı: banyo dans pisti oldu!"),
                    kimlik = "dans", niyetSimge = muzik, niyetRenk = muzikRenk, hedef = "radyo", yaklasma = 0.75f, kosar = true,
                    varinca = Varis.Basari, varisHareketi = "Dans", gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv10.ipucu.dans", "Dans başladı: arkana yaslan, izle!"),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kaydirak", yazi = new Metin("sv10.kaza.kaydirak", "Sabunu yere sürttü: banyo buz pisti oldu, popo üstü vınnn!"), alip = "sabun", nereye = "yer", yaklasma = 0.3f },
                new Kaza { kimlik = "sampuanKaydirak", yazi = new Metin("sv10.kaza.sampuanKaydirak", "Şampuanı yere boşalttı: köpüklü kaydırak açıldı, bal kokulu vınnn!"), kirilan = "sampuan", yaklasma = 0.6f },
                new Kaza { kimlik = "sepet", yazi = new Metin("sv10.kaza.sepet", "Sabun sepette: çoraplarla ayakkabı cilası yaptı, yer pırıl pırıl kaygan!"), nereye = "sepet", yaklasma = 0.45f },
                new Kaza { kimlik = "kuvet", yazi = new Metin("sv10.kaza.kuvet", "Sabun küvette: küvet kaydırak oldu, kıyafetle içine daldı!"), nereye = "kuvet", yaklasma = 0.65f },
                new Kaza { kimlik = "klozet", yazi = new Metin("sv10.kaza.klozet", "Sabun klozet kapağında: kapak kızak oldu, sabun suya cup!"), nereye = "klozet", yaklasma = 0.5f },
                new Kaza { kimlik = "lavabo", yazi = new Metin("sv10.kaza.lavabo", "Lavabo dolabında çocuk kilidi yok: kapak açıldı, sabun piste çıktı!"), nereye = "lavaboIci", yaklasma = 0.5f },
                new Kaza { kimlik = "alcak", yazi = new Metin("sv10.kaza.alcak", "Sabun tam boyunda: kaptı, sürttü, kendi kendine paten kaydı!"), yaklasma = 0.4f },
                new Kaza { kimlik = "cocuk", yazi = new Metin("sv10.kaza.cocuk", "Sabunu eline verdin: teşekkür edip yeri cilaladı, sonra kaydı!"), yaklasma = 0.4f },
                new Kaza { kimlik = "sampuanAlcak", yazi = new Metin("sv10.kaza.sampuanAlcak", "Şampuanı kaptı, sıktı: köpükten pist, bal kokulu kaydırak!"), kirilan = "sampuan", yaklasma = 0.45f },
            };
        }

        // ================================================================ Sv12: Mutfak — Deterjan Dolabı
        /// Güdü: temizlik dolabı açık unutulmuş; çocuk içindekilerle "iksir" yapacak. Kural (F2 tersi + kilit): tehlikeli şey açıkta;
        /// kapat ve çocuk kilidine güven. 1) Dolabın kapağını kapat (çocuk kilitli) → çocuk tezgâhtaki yeşil bulaşık deterjanına yönelir
        /// ("elma suyu"!). 2) Deterjanı yükseğe (buzdolabı, raf) kaldır ya da kilitli dolaba koyup kapat → başarı. En temiz yol: daha
        /// baştan deterjanı açık dolaba koy, sonra kapat (iki iş tek hamlede). Kapağı yeniden açmak çocuğu dolaba geri çağırır.
        /// Yanlış: deterjanı/toz deterjanı alçağa, çocuğa; tencereyi ocağa. Gizli: masadaki tencereyi çocuğa ver → "iksir kazanı".
        static void Sv12(BolumVerisi b)
        {
            var deterjanS = B2Simge("b2Deterjan");
            Color iksirRenk = new(0.42f, 0.56f, 0.66f), deterjanRenk = new(0.48f, 0.62f, 0.30f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv12.gorev", "Temizlik dolabı açık kalmış: çocuk iksir yapacak!");
            b.gorevSimge = deterjanS;
            b.bitisYazisi = new Metin("sv12.bitis", "Dolap kilitli, iksir dükkânı kapandı!");
            b.oda = Prefab("Oda/Mutfak");
            b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir;
            b.cocukElinde = null; b.gece = false;
            var y = MtfOrtakYerlesim("MtfTezgahCekmeceli");
            // kapaklı dolabın yerine temizlik dolabı (aynı ölçü, başta açık)
            y.RemoveAll(e => e.prefab != null && e.prefab.name == "KapakliDolap");
            y.AddRange(new Yerlesim[]
            {
                new() { prefab = Prefab("Mobilya/B2_TemizlikDolabi"), konum = new Vector3(-0.1f, 0, 2.03f) },
                new() { prefab = Prefab("Esya/B2_TozDeterjan"), konum = new Vector3(-0.22f, 0.06f, 2.02f), aci = 10 },  // dolabın tabanında
                new() { prefab = Prefab("Esya/B2_Deterjan"), konum = new Vector3(0.85f, 0.9f, 1.98f), aci = 15 },       // arka tezgâhta, lavabonun solunda
                new() { prefab = Prefab("Esya/MtfTencere"), konum = new Vector3(-0.85f, 0.725f, -0.45f) },               // masada (gizli)
                new() { prefab = Prefab("Esya/MtfElma"), konum = new Vector3(-0.45f, 0.725f, -0.2f) },
                new() { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.2f, 0.09f, -0.9f), aci = 35, renk = new Color(0.30f, 0.62f, 0.56f, 1f) },
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(0.8f, 0, -1.5f); b.cocukAci = 346f;
            b.ilkDurum = "iksir";

            void Ortak(List<Gecis> l, bool hemen)
            {
                // gizli: tencereyi çocuğa ver (su + kaşık = zararsız iksir kazanı)
                l.Add(MtfG("tencere", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv12.bitis.tencere", "Boş tencere iksir kazanı oldu: temizlik dolabı güvende!"));
                l.Add(MtfG("tencere", "ocakUstu", Sonuc.Kaza, kaza: "tencere"));
                l.Add(MtfG("deterjan", "cocuk", Sonuc.Kaza, kaza: "deterjanCocuk", hemen: true));
                MtfHepsi(l, "tozDeterjan", new[] { "yer", "alcak", "tezgah", "dolap", "ocakUstu" }, Sonuc.Kaza, kaza: "toz", hemen: hemen);
                l.Add(MtfG("tozDeterjan", "cocuk", Sonuc.Kaza, kaza: "toz", hemen: true));
            }

            // 1) açık dolap
            var g1 = new List<Gecis>
            {
                B2D("temizlikDolabi", "kapali", Sonuc.SonrakiDurum, sonraki: "deterjan"),
                MtfG("deterjan", "temizlikKapali", Sonuc.Basari),
            };
            Ortak(g1, false);

            // 2) yeşil şişe ("elma suyu")
            var g2 = new List<Gecis>();
            foreach (var yer in new[] { "buzdolabi1", "buzdolabi2", "rafA1", "rafA2", "yuksek", "temizlikKapali" })
                g2.Add(yer == "temizlikKapali" ? MtfG("deterjan", yer, Sonuc.Basari) : MtfG("deterjan", yer, Sonuc.Basari).BitisIle("sv12.bitis.yuksek", "Deterjan yukarıda, dolap kapalı: iksir dükkânı kapandı!"));
            MtfHepsi(g2, "deterjan", MtfAlcakYerler, Sonuc.Kaza, kaza: "deterjanAlcak");
            // kapağı yeniden açmak: çocuk dolaba geri döner (kaza değil)
            g2.Add(B2D("temizlikDolabi", "acik", Sonuc.SonrakiDurum, sonraki: "iksir"));
            Ortak(g2, true);

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "iksir", niyetSimge = deterjanS, niyetRenk = iksirRenk, hedef = "temizlikDolabi", yaklasma = 0.55f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "iksir",
                    gecisler = g1.ToArray(),
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("deterjan", "temizlikIci", new Metin("sv12.ipucu.deterjanIceri", "Tezgâhtaki yeşil şişeyi de temizlik dolabına koy.")),
                        new IpucuAdim("temizlikDolabi", null, new Metin("sv12.ipucu.kapat", "Şimdi dolabın kapağını kapat: çocuk kilidi tık!")),
                    },
                },
                new Durum
                {
                    planYazisi = new Metin("sv12.plan.deterjan", "Dolap kapandı: şimdi tezgâhtaki \"elma suyuna\" gidiyor!"),
                    kimlik = "deterjan", niyetSimge = deterjanS, niyetRenk = deterjanRenk, hedef = "deterjan", yaklasma = 0.45f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "elmaSuyu",
                    gecisler = g2.ToArray(),
                    ipucuEsya = "deterjan", ipucuYer = "buzdolabi1", ipucuYazisi = new Metin("sv12.ipucu.buzdolabi", "Yeşil şişe elma suyu değil: buzdolabının üstüne kaldır."),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "iksir", yazi = new Metin("sv12.kaza.iksir", "Dolaptaki şişeleri karıştırdı: \"İksir hazır!\" Mutfak köpük bulutuna döndü!"), nereye = "temizlikDolabi", yaklasma = 0.55f },
                new Kaza { kimlik = "elmaSuyu", yazi = new Metin("sv12.kaza.elmaSuyu", "Elma suyu sandı, kapağını açtı: fokur fokur köpük, mutfak baloncuk dolu!"), kirilan = "deterjan", yaklasma = 0.45f },
                new Kaza { kimlik = "deterjanAlcak", yazi = new Metin("sv12.kaza.deterjanAlcak", "Yeşil şişe tam boyunda: kaptı, sıktı, masaya köpükten dağ kurdu!"), kirilan = "deterjan", yaklasma = 0.45f },
                new Kaza { kimlik = "deterjanCocuk", yazi = new Metin("sv12.kaza.deterjanCocuk", "Şişeyi eline verdin: fışş! Çocuk yürüyen baloncuk makinesi oldu!"), kirilan = "deterjan", yaklasma = 0.4f },
                new Kaza { kimlik = "toz", yazi = new Metin("sv12.kaza.toz", "Toz deterjanı serpti: mutfakta kar yağdı, yerde kardan melek!"), kirilan = "tozDeterjan", yaklasma = 0.45f },
                new Kaza { kimlik = "tencere", yazi = new Metin("sv12.kaza.tencere", "Tencere ocakta: \"İksir kaynatıyorum!\" Düğmeye uzandı, anne koşarak geldi!"), nereye = "ocakUstu", yaklasma = 0.45f },
            };
        }

        // ================================================================ Sv13: Banyo — Ördek Sifonu
        /// Güdü: çocuk lastik ördeğini elinde tutuyor; ördeği sifonla "denize" gönderecek. Kural (F10, kaynağı kes): eşyayı alamazsın
        /// (çocuğun elinde), suyu kes. 1) Klozetin yanındaki ara vanayı kapat → sifon boşa basar; çocuk vazgeçmez, lavaboya yönelir
        /// (musluktan gidere). 2) Lavabo dolabını aç, içindeki ana vanayı kapat → musluk da kuru, başarı. Gizli: baştan ana vanayı kapat
        /// (tek hamlede ev kuru). Yanlış: ruloyu ya da tabureyi çocuğa vermek, tabureyi klozete koymak.
        static void Sv13(BolumVerisi b)
        {
            var ordekS = B2Simge("b2Ordek");
            Color ordekRenk = new(0.90f, 0.70f, 0.26f), lavaboRenk = new(0.42f, 0.58f, 0.70f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv13.gorev", "Çocuk ördeğini sifonla denize gönderecek!");
            b.gorevSimge = ordekS;
            b.bitisYazisi = new Metin("sv13.bitis", "Ördek evde kaldı, tesisat kurtuldu!");
            b.oda = Prefab("Oda/Banyo");
            b.kameraYeri = new Vector3(-1.3f, 2.4f, -1.3f); b.kameraAdi = new Metin("kam.banyo", "BANYO · KAM 3"); b.odaSiniri = BnySinir;
            b.cocukElinde = Prefab("Esya/B2_OrdekGorsel"); b.gece = false;
            // Banyo D (Bölüm 2 · Seviye 15, 2026-12-14): köşe klozet (sağ arka köşede, odaya çapraz bakar), küvet sol arkada arka duvar
            // boyunca, lavabo ve aynalı dolap sağ duvarda; klozetin ara vanası sağ duvarda lavabo ile klozet arasında. T6.
            b.tema = T6;
            var y = new List<Yerlesim>
            {
                new() { prefab = Prefab("Mobilya/Klozet"), konum = new Vector3(1.3f, 0, 1.3f), aci = 45 },
                new() { prefab = Prefab("Mobilya/Kuvet"), konum = new Vector3(-0.55f, 0, 1.12f), aci = -90 },
                new() { prefab = Prefab("Mobilya/Lavabo"), konum = new Vector3(1.24f, 0, 0f), aci = 90 },
                new() { prefab = Prefab("Mobilya/AynaDolabi"), konum = new Vector3(1.39f, 1.25f, 0f), aci = 90 },
                new() { prefab = Prefab("Mobilya/HavluAskisi"), konum = new Vector3(0.55f, 1.05f, 1.47f) },
                new() { prefab = Prefab("Mobilya/CamasirSepeti"), konum = new Vector3(-1.15f, 0, 0.3f) },
                // klozetin ara vanası: sağ duvarda, lavabo ile köşe klozet arasında, 22 cm
                new() { prefab = Prefab("Esya/B2_SuVanasi"), konum = new Vector3(1.475f, 0.22f, 0.55f), aci = 90 },
                // ana vana lavabo dolabının içinde, duvarda; yanında bir yedek rulo (işe yaramaz)
                new() { prefab = Prefab("Esya/B2_AnaVana"), konum = new Vector3(1.45f, 0.4f, -0.18f), aci = 90 },
                new() { prefab = Prefab("Esya/TuvaletKagidi"), kimlik = "rulo2", konum = new Vector3(1.22f, 0.062f, 0.17f), aci = 90 },
                // rezervuarda rulo; lavaboda sabun (süs)
                new() { prefab = Prefab("Esya/TuvaletKagidi"), konum = new Vector3(1.233f, 0.832f, 1.233f), aci = 45 },
                new() { prefab = Prefab("Esya/Sabun"), konum = new Vector3(1.36f, 0.822f, -0.22f), aci = 105 },
                new() { prefab = Prefab("Esya/BanyoPaspasi"), konum = new Vector3(-0.55f, 0.012f, 0.45f), aci = 90 },
                new() { prefab = Prefab("Esya/Tabure"), konum = new Vector3(-0.35f, 0, -1.1f), aci = 15 },
            };
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(0.15f, 0, -0.85f); b.cocukAci = 35f; // ördek elinde, gözü köşedeki klozette
            b.ilkDurum = "sifon";

            var g1 = new List<Gecis>
            {
                B2D("klozetVanasi", "kapali", Sonuc.SonrakiDurum, sonraki: "lavabo"),
                // gizli: baştan ana vana → sifon da musluk da kuru
                B2D("anaVana", "kapali", Sonuc.SonrakiDurum, sonraki: "kuruKlozet", gizli: true),
                MtfG("rulo", "cocuk", Sonuc.Kaza, kaza: "rulo", hemen: true),
                MtfG("tabure", "klozet", Sonuc.Kaza, kaza: "tabure"),
                MtfG("tabure", "cocuk", Sonuc.Kaza, kaza: "tabure", hemen: true),
            };
            var g2 = new List<Gecis>
            {
                B2D("anaVana", "kapali", Sonuc.SonrakiDurum, sonraki: "kuru"),
                MtfG("rulo", "cocuk", Sonuc.Kaza, kaza: "rulo", hemen: true),
                MtfG("tabure", "cocuk", Sonuc.Kaza, kaza: "tabureLavabo", hemen: true),
            };

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "sifon", niyetSimge = ordekS, niyetRenk = ordekRenk, hedef = "klozet", yaklasma = 0.5f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sifon",
                    gecisler = g1.ToArray(),
                    ipucuEsya = "klozetVanasi", ipucuYazisi = new Metin("sv13.ipucu.klozetVanasi", "Klozetin yanındaki küçük vanayı kapat: sifonun suyu kesilsin."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv13.plan.lavabo", "Sifon boşa bastı: ördeği lavabodan gönderecek!"),
                    kimlik = "lavabo", niyetSimge = ordekS, niyetRenk = lavaboRenk, hedef = "kopukYeri", yaklasma = 0.45f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "lavaboTasti",
                    gecisler = g2.ToArray(),
                    ipucuEsya = "lavaboDolabi", ipucuYer = "anaVana", ipucuYazisi = new Metin("sv13.ipucu.anaVana", "Lavabo dolabını aç, içindeki kırmızı kollu ana vanayı kapat."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv13.plan.kuru", "Musluk kupkuru: ördek lavaboda kuru kuru yüzüyor!"),
                    kimlik = "kuru", niyetSimge = ordekS, niyetRenk = ordekRenk, hedef = "kopukYeri", yaklasma = 0.45f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv13.ipucu.kuru", "Su yok, macera yok: ördek güvende!"),
                },
                new Durum
                {
                    planYazisi = new Metin("sv13.plan.kuruKlozet", "Ana vana kapandı: sifon da musluk da kupkuru!"),
                    kimlik = "kuruKlozet", niyetSimge = ordekS, niyetRenk = ordekRenk, hedef = "klozet", yaklasma = 0.5f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv13.ipucu.kuru", "Su yok, macera yok: ördek güvende!"),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "sifon", yazi = new Metin("sv13.kaza.sifon", "Gurul gurul! Ördek sifondan denize açıldı: vak... vak... gitti!"), nereye = "klozet", yaklasma = 0.5f },
                new Kaza { kimlik = "lavaboTasti", yazi = new Metin("sv13.kaza.lavaboTasti", "Ördeği gidere tıktı, musluğu sonuna kadar açtı: lavabo taştı, banyo havuz!"), nereye = "kopukYeri", yaklasma = 0.45f },
                new Kaza { kimlik = "rulo", yazi = new Metin("sv13.kaza.rulo", "Ruloyu kaptı: ördeğe kâğıttan sal yaptı, sal da ördek de sifona!"), kirilan = "rulo", nereye = "klozet", yaklasma = 0.5f },
                new Kaza { kimlik = "tabure", yazi = new Metin("sv13.kaza.tabure", "Tabureye çıktı, sifona tepeden bastı: ördek kaptan köprüsünden el salladı!"), nereye = "klozet", yaklasma = 0.5f, tasi = "tabure" },
                new Kaza { kimlik = "tabureLavabo", yazi = new Metin("sv13.kaza.tabureLavabo", "Tabureyi lavaboya dayadı: musluk sonuna kadar, lavabo şelale oldu!"), nereye = "kopukYeri", yaklasma = 0.45f, tasi = "tabure" },
            };
        }

        // ================================================================ Sv14: Mutfak — Ters Gün: Anneye Kek
        /// Ters Gün (F9 tersi): çocuk anneye kek yapmak istiyor; ona yardım et. Niyet yeşil + kalp. 1) Önce "fırını ısıtacak": ocak
        /// düğmesine gider → tezgâhın üst çekmecesindeki düğme kapağını ocağa tak (ocak güvende). 2) Sonra tezgâhtaki kek kasesine
        /// uzanacak ama göremiyor: sandalye çekecek → tabureyi tezgâhın önündeki yere koy → güvenle karıştırır, başarı. Ters köşe:
        /// tabureyi tezgâhın ÜSTÜNE koymak (kule kurar). Gizli: (1) gaz vanasını kapat → ocak zaten güvende; (2) kaseyi yere/masaya indir
        /// → yerde kek atölyesi. Yanlış: kaseyi ocağa, unu ya da düğme kapağını çocuğa vermek.
        static void Sv14(BolumVerisi b)
        {
            var kalp = Sprite_("Simgeler/kalp");
            Color yesil = new(0.36f, 0.66f, 0.42f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv14.gorev", "Ters Gün! Anneye kek yapacak: ona yardım et!");
            b.gorevSimge = kalp;
            b.bitisYazisi = new Metin("sv14.bitis", "Kek hamuru hazır: anneye kocaman sürpriz!");
            b.oda = Prefab("Oda/Mutfak");
            b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir;
            b.cocukElinde = null; b.gece = false;
            var y = MtfOrtakYerlesim("MtfTezgahCekmeceli");
            y.AddRange(new Yerlesim[]
            {
                // çekmeceli tezgâh (kilitsiz): üst çekmecede düğme kapağı; üstünde kek kasesi ve un paketi
                new() { prefab = Prefab("Esya/MtfDugmeKapagi"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 2, 0f, 0f, 0.05f) },
                new() { prefab = Prefab("Esya/B2_KekKasesi"), konum = new Vector3(1.92f, 0.9f, 1.0f) },
                new() { prefab = Prefab("Esya/MtfUnPaketi"), konum = new Vector3(2.0f, 0.9f, 0.45f), aci = 90 },
                // tezgâhın önünde taburenin yeri (ayak izleri ipucunda görünür); tabure dolap ile arka tezgâh arasında
                new() { prefab = Prefab("Esya/B2_TabureYeri"), konum = new Vector3(1.42f, 0, 0.95f), aci = 90 },
                new() { prefab = Prefab("Esya/MtfTabure"), konum = new Vector3(0.45f, 0, 1.45f), aci = 15 },
                // gaz vanası (gizli): arka duvarda, ocak ile dolap arasında
                new() { prefab = Prefab("Esya/MtfVana"), konum = new Vector3(-0.62f, 1.35f, 2.25f) },
                new() { prefab = Prefab("Esya/MtfElma"), konum = new Vector3(-0.45f, 0.725f, -0.2f) },
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(0.8f, 0, -1.5f); b.cocukAci = 331f; // gözü ocakta
            b.ilkDurum = "ocak";

            void Ortak(List<Gecis> l)
            {
                l.Add(MtfG("kekKasesi", "ocakUstu", Sonuc.Kaza, kaza: "kaseOcak"));
                l.Add(MtfG("un", "cocuk", Sonuc.Kaza, kaza: "un", hemen: true));
            }

            // 1) fırını ısıtacak (ocak düğmesi)
            var g1 = new List<Gecis>
            {
                MtfG("dugmeKapagi", "ocakDugmesi", Sonuc.SonrakiDurum, sonraki: "kase"),
                B2D("vana", "kapali", Sonuc.SonrakiDurum, sonraki: "kase", gizli: true),
                MtfG("dugmeKapagi", "cocuk", Sonuc.Kaza, kaza: "kapakCocuk", hemen: true),
                // erken doğru yardım: tabure yerinde → çocuk şaşırır; sırası gelince sayılır
                new() { olay = OlayTuru.Konuldu, esya = "tabure", yer = "tabureYeri", erken = true },
            };
            Ortak(g1);

            // 2) kek kasesi (göremiyor: sandalye çekecek)
            var g2 = new List<Gecis>
            {
                MtfG("tabure", "tabureYeri", Sonuc.SonrakiDurum, sonraki: "karistir"),
                MtfG("tabure", "cocuk", Sonuc.Basari, alir: true),
                // ters köşe: tabure tezgâhın üstünde = kule
                MtfG("tabure", "tezgah", Sonuc.Kaza, kaza: "tezgahTabure"),
                // gizli: kaseyi çocuğun boyuna indir
                MtfG("kekKasesi", "yer", Sonuc.SonrakiDurum, sonraki: "yerde", gizli: true),
                MtfG("kekKasesi", "alcak", Sonuc.SonrakiDurum, sonraki: "yerde", gizli: true),
                MtfG("kekKasesi", "cocuk", Sonuc.Basari, gizli: true, alir: true),
            };
            Ortak(g2);

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "ocak", niyetSimge = kalp, niyetRenk = yesil, hedef = "ocakDugmesi", yaklasma = 0.42f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "firin",
                    gecisler = g1.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("dugmeKapagi", "ocakDugmesi", new Metin("sv14.ipucu.dugmeKapagi", "Tezgâhın üst çekmecesindeki düğme kapağını ocağın düğmelerine tak.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv14.plan.kase", "Ocak güvende! Şimdi kek kasesine uzanacak ama boyu yetmiyor!"),
                    kimlik = "kase", niyetSimge = kalp, niyetRenk = yesil, hedef = "kekKasesi", yaklasma = 0.45f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sandalye",
                    gecisler = g2.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("tabure", "tabureYeri", new Metin("sv14.ipucu.tabure", "Tabureyi tezgâhın önündeki ayak izlerine koy: kek karıştırma kulesi!")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv14.plan.karistir", "Tabure yerinde: kek karıştırma vakti!"),
                    kimlik = "karistir", niyetSimge = kalp, niyetRenk = yesil, hedef = "kekKasesi", yaklasma = 0.8f, // taburenin yanında durur (içine girmez)
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv14.ipucu.karistir", "Usta aşçı iş başında: izle!"),
                },
                new Durum
                {
                    planYazisi = new Metin("sv14.plan.yerde", "Kase boyunda: yerde kek atölyesi açıldı!"),
                    kimlik = "yerde", niyetSimge = kalp, niyetRenk = yesil, hedef = "kekKasesi", yaklasma = 0.4f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv14.ipucu.karistir", "Usta aşçı iş başında: izle!"),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "firin", yazi = new Metin("sv14.kaza.firin", "Fırını ısıtacaktı: tık tık tık! Çakmak öttü, anne mutfağa ışınlandı!"), nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "kapakCocuk", yazi = new Metin("sv14.kaza.kapakCocuk", "Düğme kapağını şapka yaptı, düğmeye uzandı: tık tık tık!"), nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "sandalye", yazi = new Metin("sv14.kaza.sandalye", "Sandalyeyi sürükledi, üstüne çıktı: sandalye sallandı, hamur tavana yapıştı!"), kirilan = "kekKasesi", yaklasma = 0.5f },
                new Kaza { kimlik = "tezgahTabure", yazi = new Metin("sv14.kaza.tezgahTabure", "Tabure tezgâhın üstünde: kule kurdu, tırmandı, kase uçtu!"), kirilan = "kekKasesi", yaklasma = 0.5f },
                new Kaza { kimlik = "kaseOcak", yazi = new Metin("sv14.kaza.kaseOcak", "Kase ocağın üstünde: \"Pişsin!\" diye kaşıkla vurdu, hamur duvara!"), kirilan = "kekKasesi", nereye = "ocakUstu", yaklasma = 0.45f },
                new Kaza { kimlik = "un", yazi = new Metin("sv14.kaza.un", "Unu eline verdin: \"Kek için!\" Paketi salladı, mutfakta kar fırtınası!"), kirilan = "un", yaklasma = 0.45f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv14.kaza.kirildi", "Çat! Bir şey yere düştü: kek hayali de onunla gitti."), yaklasma = 0.5f },
            };
        }

        // ================================================================ Sv15: Banyo — Bonus: Tuvalet Kâğıdı Şenliği
        /// Bonus (nefes, çoklu doğru): çocuk rezervuardaki ruloyu açıp banyoyu mumya müzesine çevirecek. Biri yeter:
        /// (1) lavabodaki radyoyu aç → dans; (2) raftaki baloncuk şişesine yerdeki çubuğu tak, üfle (ya da şişeyi ver) → baloncuk kovalar;
        /// (3) sepetteki ördeği küvete koy → yüzme yarışı. Gizli: klozet kapağındaki havluyu çocuğa ver → kendini havluyla mumyalar.
        /// Ruloyu yükseğe kaldırmak çocuğu lavabo dolabındaki yedek rulolara yöneltir (çözümler orada da geçer).
        /// Yanlış: ruloyu alçağa/çocuğa, çubuksuz şişeyi ya da ördeği çocuğa vermek.
        static void Sv15(BolumVerisi b)
        {
            var ruloS = B2Simge("b2Rulo"); var ordekS = B2Simge("b2Ordek");
            var muzik = Sprite_("Simgeler/muzik") ?? ruloS; var baloncukS = Sprite_("Simgeler/baloncuk") ?? ruloS;
            Color ruloRenk = new(0.60f, 0.52f, 0.44f), muzikRenk = new(0.52f, 0.38f, 0.58f), ordekRenk = new(0.90f, 0.70f, 0.26f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv15.gorev", "Bonus! Tuvalet kâğıdı tehlikede: çocuğu oyala, biri yeter!");
            b.gorevSimge = ruloS;
            b.bitisYazisi = new Metin("sv15.bitis", "Rulolar yerinde, şenlik başka yerde!");
            b.oda = Prefab("Oda/Banyo");
            b.kameraYeri = new Vector3(-1.3f, 2.4f, -1.3f); b.kameraAdi = new Metin("kam.banyo", "BANYO · KAM 3"); b.odaSiniri = BnySinir;
            b.cocukElinde = null; b.gece = false;
            var y = B2BanyoTemel();
            y.AddRange(new Yerlesim[]
            {
                // hedef: rezervuardaki rulo; lavabo dolabında iki yedek
                new() { prefab = Prefab("Esya/TuvaletKagidi"), konum = new Vector3(-1.12f, 0.832f, 1.375f) },
                new() { prefab = Prefab("Esya/TuvaletKagidi"), kimlik = "rulo2", konum = new Vector3(-0.5f, 0.062f, 1.22f) },
                new() { prefab = Prefab("Esya/TuvaletKagidi"), kimlik = "rulo3", konum = new Vector3(-0.3f, 0.062f, 1.24f), aci = 30 },
                // üç doğru yol: lavabodaki radyo, raftaki baloncuk şişesi + yerdeki çubuk, sepetteki ördek
                new() { prefab = Prefab("Esya/B2_Radyo"), konum = new Vector3(-0.115f, 0.82f, 1.36f) },
                new() { prefab = Prefab("Oyuncak/BaloncukSisesi"), konum = new Vector3(1.35f, 1.565f, 0.88f) },
                new() { prefab = Prefab("Oyuncak/BaloncukCubugu"), konum = new Vector3(0.3f, 0.001f, 0.15f), aci = 30 },
                new() { prefab = Prefab("Oyuncak/LastikOrdek"), konum = new Vector3(-1.15f, 0.47f, 0.5f), aci = 120 },
                // gizli: klozet kapağında katlı havlu
                new() { prefab = Prefab("Esya/BahceHavlu"), konum = new Vector3(-1.12f, 0.405f, 1.09f), aci = 5 },
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(0.9f, 0, -0.7f); b.cocukAci = 317f; // gözü rezervuardaki ruloda
            b.ilkDurum = "rulo";

            // her durumda geçen üç doğru yol + gizli + yanlış hediyeler
            void Ortak(List<Gecis> l)
            {
                l.Add(B2D("radyo", "calisti", Sonuc.SonrakiDurum, sonraki: "dans"));
                l.Add(B2D("baloncuk", "ufuruldu", Sonuc.SonrakiDurum, sonraki: "kovala"));
                l.Add(MtfG("baloncuk", "cocuk", Sonuc.Basari, alir: true));
                l.Add(MtfG("ordek", "kuvet", Sonuc.SonrakiDurum, sonraki: "ordek"));
                l.Add(MtfG("havlu", "cocuk", Sonuc.Basari, gizli: true, alir: true));
                l.Add(BnyKoy("sise", "cocuk", "sise", hemen: true));
                l.Add(BnyKoy("ordek", "cocuk", "ordekKlozet", hemen: true));
                l.Add(BnyKoy("rulo2", "cocuk", "alcak", hemen: true));
                l.Add(BnyKoy("rulo3", "cocuk", "alcak", hemen: true));
            }
            void RuloYanlis(List<Gecis> l, bool hemen)
            {
                l.Add(BnyKoy("rulo", "kuvet", "islak", hemen));
                l.Add(BnyKoy("rulo", "klozet", "klozet", hemen));
                l.Add(BnyKoy("rulo", "lavaboIci", "lavabo", hemen));
                l.Add(BnyKoy("rulo", "lavaboKapali", "lavabo", hemen));
                l.Add(BnyKoy("rulo", "sepet", "alcak", hemen));
                l.Add(BnyKoy("rulo", "yer", "alcak", hemen));
                l.Add(BnyKoy("rulo", "alcak", "alcak", hemen));
                l.Add(BnyKoy("rulo", "cocuk", "alcak", hemen: true));
            }

            var g1 = new List<Gecis>();
            Ortak(g1);
            foreach (var yer in new[] { "aynaIci", "aynaKapali", "banyoRafi", "yuksek" }) g1.Add(MtfG("rulo", yer, Sonuc.SonrakiDurum, sonraki: "dolap"));
            RuloYanlis(g1, false);
            var g2 = new List<Gecis>();
            Ortak(g2);
            RuloYanlis(g2, true);

            var ipucu = new Metin("sv15.ipucu.uclu", "Radyoyu aç, ördeği küvete koy ya da baloncuk yap: biri yeter!");
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "rulo", niyetSimge = ruloS, niyetRenk = ruloRenk, hedef = "rulo", yaklasma = 0.5f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sargi",
                    gecisler = g1.ToArray(),
                    ipucuEsya = "radyo", ipucuYazisi = ipucu,
                },
                new Durum
                {
                    planYazisi = new Metin("sv15.plan.dolap", "Rulo yukarıda: yedekler için lavabo dolabına gidiyor!"),
                    kimlik = "dolap", niyetSimge = ruloS, niyetRenk = ruloRenk, hedef = "lavaboDolabi", yaklasma = 0.5f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "yedek",
                    gecisler = g2.ToArray(),
                    ipucuEsya = "ordek", ipucuYer = "kuvet", ipucuYazisi = new Metin("sv15.ipucu.ordek", "Ördeği küvete koy: çocuk yüzme yarışına dalar!"),
                },
                new Durum
                {
                    planYazisi = new Metin("sv15.plan.dans", "Müzik başladı: rulolar unutuldu, dans başladı!"),
                    kimlik = "dans", niyetSimge = muzik, niyetRenk = muzikRenk, hedef = "radyo", yaklasma = 0.7f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
                new Durum
                {
                    planYazisi = new Metin("sv15.plan.kovala", "Baloncukların peşine düştü!"),
                    kimlik = "kovala", niyetSimge = baloncukS, niyetRenk = BnyBaloncukMor, hedef = "baloncuk", yaklasma = 0.55f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
                new Durum
                {
                    planYazisi = new Metin("sv15.plan.ordek", "Ördek küvette: vak vak yüzme yarışı!"),
                    kimlik = "ordek", niyetSimge = ordekS, niyetRenk = ordekRenk, hedef = "ordek", yaklasma = 0.6f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "sargi", yazi = new Metin("sv15.kaza.sargi", "Ruloyu kaptı, koştu: banyo mumya müzesi, kendisi de baş mumya!"), kirilan = "rulo", yaklasma = 0.45f },
                new Kaza { kimlik = "yedek", yazi = new Metin("sv15.kaza.yedek", "Dolapta yedek ruloları buldu: iki rulo birden, banyoda kâğıt karnavalı!"), kirilan = "rulo2", nereye = "lavaboDolabi", yaklasma = 0.5f },
                new Kaza { kimlik = "islak", yazi = new Metin("sv15.kaza.islak", "Rulo küvette ıslandı: kâğıt hamurundan duvara sanat eseri!"), kirilan = "rulo", nereye = "kuvet", yaklasma = 0.65f },
                new Kaza { kimlik = "klozet", yazi = new Metin("sv15.kaza.klozet", "Rulo klozet kapağında: kapak açıldı, rulo suya, sifon gurul gurul!"), kirilan = "rulo", nereye = "klozet", yaklasma = 0.5f },
                new Kaza { kimlik = "lavabo", yazi = new Metin("sv15.kaza.lavabo", "Lavabo dolabında çocuk kilidi yok: rulolar dışarı, şenlik içeri!"), kirilan = "rulo", nereye = "lavaboIci", yaklasma = 0.5f },
                new Kaza { kimlik = "alcak", yazi = new Metin("sv15.kaza.alcak", "Rulo tam boyunda: ucundan tuttu, koridora kadar uzattı!"), kirilan = "rulo", yaklasma = 0.45f },
                new Kaza { kimlik = "sise", yazi = new Metin("sv15.kaza.sise", "Çubuksuz şişeyi başına dikti: baloncuk suyu saçlarda, rulo da peşinden!"), kirilan = "sise", yaklasma = 0.35f },
                new Kaza { kimlik = "ordekKlozet", yazi = new Metin("sv15.kaza.ordekKlozet", "Ördeğe yüzme dersi verecekti: klozette! Rulo da can simidi oldu."), kirilan = "rulo", nereye = "klozet", yaklasma = 0.5f },
            };
        }
    }
}
