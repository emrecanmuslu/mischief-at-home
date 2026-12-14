using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 1 · Bölüm 3 "Misafir Geliyor" (Salon, Koridor; Tasarim/Dunya1_Plani.md satır 18–24F, 2026-12-14).
    /// Sv18 Örtü Sihirbazı · Sv19 Kapı Kaçağı · Sv20 Sulama Kabı · Sv21 Kimin Terliği? · Sv22R Akvaryum Gecesi (gece, nefes)
    /// · Sv23R Bonus: Misafir Keki (çok doğru yol) · Sv24F Zil Çaldı! (bölüm finali, 4 adımlı zincir).
    /// Tasarım belgeleri: Tasarim/Seviyeler/Sv18_…Sv24_*.md. Bu dosyadaki yardımcı, sabit ve prefab adlarının hepsi B3 ön eklidir
    /// (partial sınıfta başka bölümlerle çakışmasın). Yeni çalışma zamanı bileşenleri: Kod/Dunya/Seviye/B3_*.cs.
    /// </summary>
    public static partial class SahneKurucu
    {
        // ---------------------------------------------------------------- renkler (doğal, kırık tonlar)
        static readonly Color B3Krem = new(0.92f, 0.88f, 0.79f), B3OrtuSerit = new(0.64f, 0.31f, 0.27f), B3MasaAhsap = new(0.60f, 0.41f, 0.27f);
        static readonly Color B3Bakir = new(0.72f, 0.50f, 0.30f), B3Cay = new(0.64f, 0.31f, 0.15f), B3Porselen = new(0.93f, 0.91f, 0.86f);
        static readonly Color B3Demir = new(0.30f, 0.27f, 0.25f), B3Koyu = new(0.14f, 0.12f, 0.11f), B3SuMavi = new(0.47f, 0.64f, 0.76f);
        static readonly Color B3Sihir = new(0.50f, 0.40f, 0.60f), B3KekRengi = new(0.80f, 0.60f, 0.38f), B3Krema = new(0.95f, 0.92f, 0.84f);
        static readonly Color B3Cilek = new(0.74f, 0.22f, 0.22f), B3Yaprak = new(0.40f, 0.60f, 0.34f), B3Zencefil = new(0.82f, 0.54f, 0.32f);
        static readonly Color B3Hardal = new(0.84f, 0.70f, 0.34f), B3Kahve = new(0.44f, 0.31f, 0.23f), B3Gece = new(0.42f, 0.48f, 0.72f);
        static readonly Color B3Kalp = new(0.90f, 0.48f, 0.55f);

        // ---------------------------------------------------------------- yer listeleri (kimlik; çevrilmez)
        static readonly string[] B3Guvenli = { "raf", "yuksek", "dolapKapali" };
        static readonly string[] B3Alcak = { "yer", "kanepe", "alcak", "dolap" };
        static readonly string[] B3Asili = { "anahtarAskisi", "yuksek" };

        static Sprite B3Simge(string ad) => Sprite_("Simgeler/" + ad) ?? Sprite_("Simgeler/kalp");

        /// Profil (x yarıçap, y yükseklik) çiftleri.
        static Vector2[] B3P(params float[] xy)
        {
            var p = new Vector2[xy.Length / 2];
            for (int i = 0; i < p.Length; i++) p[i] = new Vector2(xy[i * 2], xy[i * 2 + 1]);
            return p;
        }

        /// Aynı eşya için birçok yerde aynı sonuç (Konuldu).
        static void B3G(List<Gecis> l, string esya, string[] yerler, Sonuc sonuc, string sonraki = null, string kaza = null, bool hemen = false, bool gizli = false, bool alir = false)
        {
            foreach (var y in yerler)
                l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = esya, yer = y, sonuc = sonuc, sonraki = sonraki, kaza = kaza, hemen = hemen, gizli = gizli, alir = alir });
        }

        static Gecis B3Ver(string esya, Sonuc sonuc, string sonraki = null, string kaza = null, bool gizli = false, bool alir = false) =>
            new() { olay = OlayTuru.Konuldu, esya = esya, yer = "cocuk", sonuc = sonuc, sonraki = sonraki, kaza = kaza, hemen = sonuc == Sonuc.Kaza, gizli = gizli, alir = alir };

        static Gecis B3Dokun(string esya, string durum, Sonuc sonuc, string sonraki = null, string kaza = null, bool gizli = false) =>
            new() { olay = OlayTuru.Dokunuldu, esya = esya, yer = durum, sonuc = sonuc, sonraki = sonraki, kaza = kaza, hemen = sonuc == Sonuc.Kaza, gizli = gizli };

        // ================================================================ prefablar
        static void B3Prefablari()
        {
            B3SimgeleriAyarla();
            B3OrtuluMasaKur(); B3CayTepsisiKur(); B3SihirSapkasiKur();
            B3KapiKilidiKur(); B3AnahtarAskisiKur(); B3NoktaKur(); B3SuSicramasiKur();
            B3SulamaKabiKur(); B3SuKabiKur();
            B3TerlikKur("B3_TerlikKedi", "kediTerlik", 0.17f, 0.065f, B3Zencefil, new Color(0.42f, 0.32f, 0.26f), 1);
            B3TerlikKur("B3_TerlikOrdek", "ordekTerlik", 0.17f, 0.065f, B3Hardal, new Color(0.45f, 0.40f, 0.34f), 2);
            B3TerlikKur("B3_TerlikBaba", "babaTerlik", 0.29f, 0.10f, B3Kahve, new Color(0.25f, 0.20f, 0.17f), 0);
            B3KekKur(); B3InterkomKur(); B3KapiZiliKur();
        }

        /// Yeni balon simgeleri (Araclar/Arayuz/b3_simge.py üretir): sprite olarak içe alınır.
        static void B3SimgeleriAyarla()
        {
            foreach (var ad in new[] { "sapka", "kapi", "sulama", "terlik", "kek", "zil" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Kurucu] simge yok: " + yol); continue; }
                AssetDatabase.ImportAsset(yol);
                SpriteAyarlaYol(yol);
            }
        }

        /// Örtülü masa (110 x 70 cm, üstü 0,72 m; örtü 118 x 78 cm, etekleri 24 cm sarkar). Krem keten örtü, kenarında kiremit şerit,
        /// ortasında baklava nakış, köşelerde püskül. Üstünde serbest yuva "ortu" (çocuğun hedefi); kökte B3_Ortu ("ortuKaza":
        /// kazada örtüyü söker, başarıda masa boşsa sihirbaz gösterisi). Örtünün üst yüzü çarpışır (eşyalar onun üstünde durur).
        static void B3OrtuluMasaKur()
        {
            var k = new GameObject("B3_OrtuluMasa").transform;
            var o = k.gameObject.AddComponent<B3_Ortu>(); o.kimlik = "ortuKaza";
            Kutu(k, "MasaUst", new Vector3(1.1f, 0.04f, 0.7f), 0.2f, KM.Duz, B3MasaAhsap, new Vector3(0, 0.70f, 0), true);
            foreach (var (x, z) in new[] { (-0.48f, -0.28f), (0.48f, -0.28f), (-0.48f, 0.28f), (0.48f, 0.28f) })
                Kutu(k, "Ayak", new Vector3(0.06f, 0.68f, 0.06f), 0.3f, KM.Duz, KoyuAhsap, new Vector3(x, 0.34f, z), true);
            var ortu = Bos("Ortu", k, new Vector3(0, 0.72f, 0), 0);
            Kutu(ortu, "OrtuUst", new Vector3(1.18f, 0.012f, 0.78f), 0.15f, KM.Duz, B3Krem, new Vector3(0, 0.006f, 0), true);
            Kutu(ortu, "EtekOn", new Vector3(1.18f, 0.24f, 0.01f), 0.1f, KM.Duz, B3Krem * 0.96f, new Vector3(0, -0.11f, -0.385f), true);
            Kutu(ortu, "EtekArka", new Vector3(1.18f, 0.24f, 0.01f), 0.1f, KM.Duz, B3Krem * 0.96f, new Vector3(0, -0.11f, 0.385f), true);
            Kutu(ortu, "EtekSol", new Vector3(0.01f, 0.24f, 0.78f), 0.1f, KM.Duz, B3Krem * 0.94f, new Vector3(-0.585f, -0.11f, 0), true);
            Kutu(ortu, "EtekSag", new Vector3(0.01f, 0.24f, 0.78f), 0.1f, KM.Duz, B3Krem * 0.94f, new Vector3(0.585f, -0.11f, 0), true);
            Kutu(ortu, "SeritOn", new Vector3(1.185f, 0.035f, 0.004f), 0.2f, KM.Duz, B3OrtuSerit, new Vector3(0, -0.195f, -0.392f));
            Kutu(ortu, "SeritArka", new Vector3(1.185f, 0.035f, 0.004f), 0.2f, KM.Duz, B3OrtuSerit, new Vector3(0, -0.195f, 0.392f));
            Kutu(ortu, "SeritSol", new Vector3(0.004f, 0.035f, 0.785f), 0.2f, KM.Duz, B3OrtuSerit, new Vector3(-0.592f, -0.195f, 0));
            Kutu(ortu, "SeritSag", new Vector3(0.004f, 0.035f, 0.785f), 0.2f, KM.Duz, B3OrtuSerit, new Vector3(0.592f, -0.195f, 0));
            Kutu(ortu, "Nakis", new Vector3(0.2f, 0.002f, 0.2f), 0.3f, KM.Duz, B3OrtuSerit * 1.05f, new Vector3(0, 0.0125f, 0)).transform.localEulerAngles = new Vector3(0, 45f, 0);
            Kutu(ortu, "NakisIc", new Vector3(0.14f, 0.002f, 0.14f), 0.3f, KM.Duz, B3Krem * 1.03f, new Vector3(0, 0.0135f, 0)).transform.localEulerAngles = new Vector3(0, 45f, 0);
            foreach (var (x, z) in new[] { (-0.59f, -0.39f), (0.59f, -0.39f), (-0.59f, 0.39f), (0.59f, 0.39f) })
                Kutu(ortu, "Puskul", new Vector3(0.024f, 0.05f, 0.024f), 0.5f, KM.Duz, B3OrtuSerit * 0.9f, new Vector3(x, -0.25f, z));
            Carpisma(k, "Etek", "Serit", "Nakis", "Puskul");
            o.ortu = ortu; o.alanMerkez = new Vector3(0, 0.86f, 0); o.alanYari = new Vector3(0.56f, 0.13f, 0.36f);
            var y = Ekle<Yuva>(k, "OrtuYeri", new Vector3(0, 0.732f, 0)); y.kimlik = "ortu"; y.serbest = true; y.alan = new Vector2(0.52f, 0.32f);
            Kaydet(k, "Mobilya/B3_OrtuluMasa");
        }

        /// Bakır çay tepsisi (42 x 28 cm): kenarlı, iki kulplu; üstünde tabaklarıyla dört ince belli çay bardağı (çay dolu) ve
        /// kapaklı şekerlik. Kırılgan (bardaklar şıngır). Kucakla taşınır; dolaba sığar.
        static void B3CayTepsisiKur()
        {
            var k = new GameObject("B3_CayTepsisi").transform;
            Kutu(k, "Taban", new Vector3(0.40f, 0.01f, 0.26f), 0.3f, KM.Plastik, B3Bakir, new Vector3(0, 0.005f, 0), true);
            Kutu(k, "KenarOn", new Vector3(0.42f, 0.025f, 0.012f), 0.4f, KM.Plastik, B3Bakir * 0.92f, new Vector3(0, 0.0125f, -0.135f));
            Kutu(k, "KenarArka", new Vector3(0.42f, 0.025f, 0.012f), 0.4f, KM.Plastik, B3Bakir * 0.92f, new Vector3(0, 0.0125f, 0.135f));
            Kutu(k, "KenarSol", new Vector3(0.012f, 0.025f, 0.27f), 0.4f, KM.Plastik, B3Bakir * 0.92f, new Vector3(-0.205f, 0.0125f, 0));
            Kutu(k, "KenarSag", new Vector3(0.012f, 0.025f, 0.27f), 0.4f, KM.Plastik, B3Bakir * 0.92f, new Vector3(0.205f, 0.0125f, 0));
            foreach (int yon in new[] { -1, 1 })
                Kutu(k, "Kulp", new Vector3(0.03f, 0.012f, 0.1f), 0.5f, KM.Plastik, B3Bakir * 0.85f, new Vector3(yon * 0.224f, 0.026f, 0));
            var tabak = B3P(0, 0, 0.025f, 0, 0.028f, 0.004f, 0.042f, 0.010f, 0.044f, 0.013f, 0.040f, 0.013f, 0.026f, 0.008f, 0, 0.008f);
            var bardak = B3P(0, 0, 0.020f, 0, 0.021f, 0.006f, 0.016f, 0.030f, 0.018f, 0.045f, 0.024f, 0.075f, 0.022f, 0.075f, 0.020f, 0.062f, 0, 0.062f);
            foreach (var (x, z) in new[] { (-0.13f, -0.055f), (-0.13f, 0.055f), (-0.035f, -0.055f), (-0.035f, 0.055f) })
            {
                BhcCanak(k, "Tabak", tabak, B3Porselen, new Vector3(x, 0.01f, z), false);
                BhcCanak(k, "Bardak", bardak, B3Cay, new Vector3(x, 0.018f, z), false);
                Kutu(k, "Kasik", new Vector3(0.006f, 0.003f, 0.05f), 0.4f, KM.Plastik, new Color(0.78f, 0.78f, 0.76f), new Vector3(x + 0.03f, 0.02f, z), false);
            }
            BhcCanak(k, "Sekerlik", B3P(0, 0, 0.025f, 0, 0.035f, 0.02f, 0.036f, 0.045f, 0.031f, 0.05f, 0, 0.05f), B3Porselen * 0.97f, new Vector3(0.11f, 0.01f, 0), false);
            BhcCanak(k, "SekerlikKapak", B3P(0, 0, 0.033f, 0, 0.034f, 0.006f, 0.02f, 0.014f, 0, 0.016f), B3Porselen, new Vector3(0.11f, 0.06f, 0), false);
            Kutu(k, "KapakTopuz", new Vector3(0.016f, 0.014f, 0.016f), 0.5f, KM.Plastik, B3Bakir, new Vector3(0.11f, 0.08f, 0));
            var s = KucukEsya(k, "tepsi", new Vector3(0, 0.045f, 0), new Vector3(0.44f, 0.09f, 0.28f), 0.22f, 0.9f, FizikMalzemesi("Metal", 0.2f, 0.5f), B3Cay);
            s.kirilgan = true; s.tutus = SurukleEsya.TutusTuru.Kucak;
            Kaydet(k, "Esya/B3_CayTepsisi");
        }

        /// Sihirbaz şapkası (silindir, 28 cm kenar, 18 cm boy): kömür grisi, koyu kırmızı bant; kenarında siyah-beyaz değnek.
        /// Kapaklı dolapta durur. Gizli çözüm (Sv18): çocuğa verilirse örtüyü unutur, şapkadan tavşan çıkarmaya uğraşır.
        static void B3SihirSapkasiKur()
        {
            var k = new GameObject("B3_SihirSapkasi").transform;
            Color sapka = new(0.18f, 0.17f, 0.20f), bant = new(0.58f, 0.22f, 0.22f);
            BhcCanak(k, "Sapka", B3P(0, 0, 0.13f, 0, 0.14f, 0.006f, 0.135f, 0.014f, 0.09f, 0.016f, 0.084f, 0.02f, 0.088f, 0.17f, 0.086f, 0.178f, 0, 0.178f), sapka, Vector3.zero);
            BhcCanak(k, "Bant", B3P(0.0865f, 0.02f, 0.0885f, 0.022f, 0.0895f, 0.052f, 0.0875f, 0.054f), bant, Vector3.zero, false);
            Kutu(k, "Degnek", new Vector3(0.2f, 0.012f, 0.012f), 0.4f, KM.Plastik, B3Koyu, new Vector3(0, 0.022f, -0.105f)).transform.localEulerAngles = new Vector3(0, 12f, 0);
            foreach (int s in new[] { -1, 1 })
                Kutu(k, "DegnekUc", new Vector3(0.03f, 0.0135f, 0.0135f), 0.4f, KM.Plastik, B3Porselen, new Vector3(s * 0.087f, 0.022f, -0.105f - s * 0.018f)).transform.localEulerAngles = new Vector3(0, 12f, 0);
            KucukEsya(k, "sapka", new Vector3(0, 0.09f, 0), new Vector3(0.28f, 0.18f, 0.28f), 0.18f, 0.25f, FizikMalzemesi("Kumas", 0.05f, 0.9f), sapka);
            Kaydet(k, "Esya/B3_SihirSapkasi");
        }

        /// Dış kapının gömme kilidi (11 x 8,5 cm demir kasa, pirinç anahtar aynası, sürgü dili; kasada karşılık). Kök anahtar
        /// deliğinin hizasında, kapının ön yüzünde; önü -z. Anahtar deliği duvar yuvası "kapiKilidi" (yalnız anahtar): anahtar
        /// dişleri kapıya (yerel +z) bakarak girer, B3_KapiKilidi çevirir.
        static void B3KapiKilidiKur()
        {
            var k = new GameObject("B3_KapiKilidi").transform;
            Kutu(k, "Govde", new Vector3(0.11f, 0.085f, 0.028f), 0.25f, KM.Plastik, B3Demir, new Vector3(0, 0, -0.004f), true);
            Kutu(k, "Plaka", new Vector3(0.05f, 0.06f, 0.006f), 0.4f, KM.Plastik, Pirinc, new Vector3(0, 0, -0.021f));
            Kutu(k, "Delik", new Vector3(0.008f, 0.022f, 0.004f), 0.4f, KM.Duz, B3Koyu, new Vector3(0, -0.004f, -0.025f));
            Kutu(k, "Topuz", new Vector3(0.022f, 0.022f, 0.018f), 0.5f, KM.Plastik, Pirinc, new Vector3(-0.036f, 0.022f, -0.026f));
            var dil = Bos("Dil", k, new Vector3(0.05f, -0.018f, -0.004f), 0);
            Kutu(dil, "DilParca", new Vector3(0.04f, 0.016f, 0.016f), 0.3f, KM.Plastik, Pirinc * 0.9f, Vector3.zero);
            Kutu(k, "Karsilik", new Vector3(0.035f, 0.07f, 0.03f), 0.25f, KM.Plastik, B3Demir, new Vector3(0.15f, 0, -0.004f), true);
            Carpisma(k, "Plaka", "Delik", "Topuz", "DilParca");
            var y = Ekle<Yuva>(k, "AnahtarDeligi", new Vector3(0, 0, -0.03f));
            y.kimlik = "kapiKilidi"; y.duvar = true; y.kalici = true; y.yaricap = 0.2f; y.kabul = new[] { "anahtar" }; y.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            y.isaret = Sv8Halka(y.transform, new Vector3(0, 0, -0.01f), 0.3f);
            var kb = k.gameObject.AddComponent<B3_KapiKilidi>(); kb.delik = y; kb.dil = dil; kb.anahtar = "anahtar";
            Kaydet(k, "Mobilya/B3_KapiKilidi");
        }

        /// Duvar anahtar askısı (30 x 20 cm, ev biçimli tahta; çatı, küçük pencere). Üç pirinç kanca: iki yanda süs anahtarlar,
        /// ortadaki boş: duvar yuvası "anahtarAskisi" (yalnız anahtar, kalıcı; anahtar dişleri aşağı sarkar). Kök duvarda, önü -z.
        /// Asılı anahtarın altı ~1,4 m: çocuk yetişemez.
        static void B3AnahtarAskisiKur()
        {
            var k = new GameObject("B3_AnahtarAskisi").transform;
            Color tahta = new(0.66f, 0.47f, 0.30f);
            Kutu(k, "Tahta", new Vector3(0.3f, 0.15f, 0.02f), 0.2f, KM.Duz, tahta, new Vector3(0, 0, -0.01f), true);
            Kutu(k, "Alinlik", new Vector3(0.16f, 0.05f, 0.02f), 0.2f, KM.Duz, tahta, new Vector3(0, 0.095f, -0.01f), true);
            foreach (int s in new[] { -1, 1 })
                Kutu(k, "Cati", new Vector3(0.2f, 0.03f, 0.026f), 0.3f, KM.Duz, S04Koyu, new Vector3(s * 0.075f, 0.105f, -0.012f), true).transform.localEulerAngles = new Vector3(0, 0, -s * 28f);
            Kutu(k, "Pencere", new Vector3(0.045f, 0.045f, 0.004f), 0.3f, KM.Duz, new Color(0.55f, 0.66f, 0.70f), new Vector3(0, 0.03f, -0.021f));
            Kutu(k, "PencereKayit", new Vector3(0.005f, 0.045f, 0.005f), 0.3f, KM.Duz, S04Koyu, new Vector3(0, 0.03f, -0.023f));
            foreach (float x in new[] { -0.1f, 0f, 0.1f })
            {
                Kutu(k, "Kanca", new Vector3(0.012f, 0.012f, 0.04f), 0.4f, KM.Plastik, Pirinc, new Vector3(x, -0.04f, -0.04f));
                Kutu(k, "KancaUc", new Vector3(0.012f, 0.022f, 0.012f), 0.4f, KM.Plastik, Pirinc, new Vector3(x, -0.03f, -0.058f));
            }
            // süs anahtarlar (kanca -0,1: gümüş; +0,1: pirinç)
            foreach (var (x, renk) in new[] { (-0.1f, new Color(0.74f, 0.74f, 0.72f)), (0.1f, Pirinc * 0.95f) })
            {
                Kutu(k, "AnahtarBas", new Vector3(0.03f, 0.03f, 0.006f), 0.5f, KM.Plastik, renk, new Vector3(x, -0.066f, -0.05f));
                Kutu(k, "AnahtarSap", new Vector3(0.008f, 0.06f, 0.005f), 0.3f, KM.Plastik, renk, new Vector3(x, -0.11f, -0.05f));
                Kutu(k, "AnahtarDis", new Vector3(0.012f, 0.01f, 0.005f), 0.3f, KM.Plastik, renk, new Vector3(x + 0.008f, -0.128f, -0.05f));
            }
            Carpisma(k, "Kanca", "Anahtar", "Pencere");
            var y = Ekle<Yuva>(k, "BosKanca", new Vector3(0, -0.12f, -0.035f));
            y.transform.localRotation = Quaternion.LookRotation(Vector3.down, Vector3.back); // anahtarın +z'si (dişler) aşağı, düz yüzü odaya
            y.kimlik = "anahtarAskisi"; y.duvar = true; y.kalici = true; y.yaricap = 0.22f; y.kabul = new[] { "anahtar" }; y.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            y.isaret = Sv8Halka(k, new Vector3(0, -0.07f, -0.03f), 0.35f);
            Kaydet(k, "Mobilya/B3_AnahtarAskisi");
        }

        /// Görünmez hedef noktası: kimliği yerleşimde verilir (ör. Sv20 "ayakkabilar": çocuğun sulamaya gittiği ayakkabılık).
        static void B3NoktaKur()
        {
            var k = new GameObject("B3_Nokta").transform;
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "nokta";
            Kaydet(k, "Mobilya/B3_Nokta");
        }

        /// Su sıçraması noktası (görünmez, B3_Sulama): sulama kazasının "nereye"si; kimliği yerleşimde verilir.
        static void B3SuSicramasiKur()
        {
            var k = new GameObject("B3_SuSicramasi").transform;
            var s = k.gameObject.AddComponent<B3_Sulama>(); s.kimlik = "suSicrama"; s.suRengi = B3SuMavi;
            Kaydet(k, "Mobilya/B3_SuSicramasi");
        }

        /// Çocuğun oyuncak sulama kabı (30 cm, yeşil boyalı teneke): gövde, üstte kulp, öne (yerel -x) uzanan emzik ve süzgeç başı.
        /// Çocuğun elinde görsel (Cocuk.Tut; Tutamak kulpun ortasında). Kök ölçeklenmez.
        static void B3SulamaKabiKur()
        {
            var k = new GameObject("B3_SulamaKabi").transform;
            Color teneke = new(0.47f, 0.60f, 0.50f), koyu = new(0.36f, 0.46f, 0.39f);
            BhcCanak(k, "Govde", B3P(0, 0, 0.055f, 0, 0.058f, 0.004f, 0.058f, 0.11f, 0.05f, 0.12f, 0.02f, 0.122f, 0, 0.122f), teneke, Vector3.zero, false);
            Kutu(k, "Bant", new Vector3(0.118f, 0.012f, 0.118f), 0.5f, KM.Plastik, koyu, new Vector3(0, 0.03f, 0));
            Kutu(k, "KulpUst", new Vector3(0.1f, 0.012f, 0.016f), 0.5f, KM.Plastik, koyu, new Vector3(0.015f, 0.17f, 0));
            Kutu(k, "KulpArka", new Vector3(0.012f, 0.055f, 0.016f), 0.5f, KM.Plastik, koyu, new Vector3(0.06f, 0.14f, 0));
            Kutu(k, "KulpOn", new Vector3(0.012f, 0.05f, 0.016f), 0.5f, KM.Plastik, koyu, new Vector3(-0.03f, 0.142f, 0));
            Kutu(k, "Emzik", new Vector3(0.14f, 0.016f, 0.016f), 0.5f, KM.Plastik, teneke, new Vector3(-0.1f, 0.07f, 0)).transform.localEulerAngles = new Vector3(0, 0, -40f);
            Kutu(k, "Suzgec", new Vector3(0.022f, 0.042f, 0.042f), 0.5f, KM.Plastik, koyu, new Vector3(-0.156f, 0.117f, 0)).transform.localEulerAngles = new Vector3(0, 0, -40f);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(-0.03f, 0.08f, 0); col.size = new Vector3(0.26f, 0.16f, 0.12f);
            var tut = new GameObject("Tutamak").transform; tut.SetParent(k, false); tut.localPosition = new Vector3(0.015f, 0.17f, 0);
            Kaydet(k, "Esya/B3_SulamaKabi");
        }

        /// Kedi su kabı (emaye, 16 cm, boş): gizli çözüm (Sv20) — çocuğun yoluna konursa ayakkabıları bırakıp kabı doldurur.
        static void B3SuKabiKur()
        {
            var k = new GameObject("B3_SuKabi").transform;
            Color emaye = new(0.44f, 0.54f, 0.60f);
            BhcCanak(k, "Kap", B3P(0, 0, 0.06f, 0, 0.066f, 0.004f, 0.075f, 0.045f, 0.078f, 0.05f, 0.07f, 0.05f, 0.062f, 0.012f, 0, 0.012f), emaye, Vector3.zero);
            BhcCanak(k, "Kenar", B3P(0.0745f, 0.046f, 0.0785f, 0.047f, 0.079f, 0.051f, 0.0745f, 0.052f), B3Porselen * 0.95f, Vector3.zero, false);
            KucukEsya(k, "suKabi", new Vector3(0, 0.025f, 0), new Vector3(0.156f, 0.05f, 0.156f), 0.12f, 0.2f, FizikMalzemesi("Seramik", 0.08f, 0.6f), emaye);
            Kaydet(k, "Esya/B3_SuKabi");
        }

        /// Bir çift ev terliği (tek eşya; burunlar -z). motif 0: düz bant + dikiş (babanın büyük kahverengi terliği),
        /// 1: kedi (kulak, göz, pembe burun; çocuğunki: kedi resmiyle aynı motif), 2: ördek (turuncu gaga; kuzeninki).
        /// Kedili terlikte B3_Giyilir: yerleşim durumu "giyilir" ise çocuğa verilince ayağına geçer (Sv24).
        static void B3TerlikKur(string ad, string kimlik, float uz, float gen, Color ust, Color taban, int motif)
        {
            var k = new GameObject(ad).transform;
            float bantUst = 0.03f + 0.0225f;
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * gen * 0.6f;
                Kutu(k, "Taban", new Vector3(gen, 0.018f, uz), 0.45f, KM.Duz, taban, new Vector3(x, 0.009f, 0));
                Kutu(k, "IcTaban", new Vector3(gen * 0.8f, 0.004f, uz * 0.5f), 0.4f, KM.Duz, ust * 1.08f, new Vector3(x, 0.0195f, uz * 0.2f));
                Kutu(k, "Bant", new Vector3(gen * 1.04f, 0.045f, uz * 0.45f), 0.5f, KM.Duz, ust, new Vector3(x, 0.03f, -uz * 0.22f));
                switch (motif)
                {
                    case 0:
                        Kutu(k, "Dikis", new Vector3(gen * 1.06f, 0.006f, 0.01f), 0.3f, KM.Duz, ust * 0.7f, new Vector3(x, bantUst - 0.004f, -uz * 0.06f));
                        break;
                    case 1:
                        foreach (int e in new[] { -1, 1 })
                        {
                            Kutu(k, "Kulak", new Vector3(0.016f, 0.02f, 0.01f), 0.3f, KM.Duz, ust * 0.85f, new Vector3(x + e * 0.018f, bantUst + 0.008f, -uz * 0.14f)).transform.localEulerAngles = new Vector3(0, 0, -e * 15f);
                            Kutu(k, "Goz", new Vector3(0.009f, 0.003f, 0.009f), 0.5f, KM.Plastik, B3Koyu, new Vector3(x + e * 0.012f, bantUst + 0.001f, -uz * 0.3f));
                        }
                        Kutu(k, "Burun", new Vector3(0.008f, 0.003f, 0.007f), 0.5f, KM.Plastik, new Color(0.84f, 0.52f, 0.52f), new Vector3(x, bantUst + 0.001f, -uz * 0.38f));
                        break;
                    case 2:
                        Kutu(k, "Gaga", new Vector3(0.03f, 0.012f, 0.024f), 0.5f, KM.Plastik, new Color(0.86f, 0.50f, 0.24f), new Vector3(x, 0.045f, -uz * 0.445f - 0.008f));
                        foreach (int e in new[] { -1, 1 })
                            Kutu(k, "Goz", new Vector3(0.009f, 0.003f, 0.009f), 0.5f, KM.Plastik, B3Koyu, new Vector3(x + e * 0.014f, bantUst + 0.001f, -uz * 0.3f));
                        break;
                }
            }
            var su = KucukEsya(k, kimlik, new Vector3(0, 0.03f, 0), new Vector3(gen * 2.2f, 0.06f, uz), 0.14f, uz > 0.2f ? 0.35f : 0.2f, FizikMalzemesi("Kumas", 0.05f, 0.9f), ust);
            su.hoplama = 2.2f;
            if (motif == 1) k.gameObject.AddComponent<B3_Giyilir>();
            Kaydet(k, "Esya/" + ad);
        }

        /// Misafir keki (iki katlı, 31 cm porselen ayaklı kek tabağında): pandispanya, krema katmanları, kenarda krema damlaları,
        /// tepede üç çilek. Kırılgan (düşerse krema her yere). Kucakla taşınır; rafa ve dolaba sığar.
        static void B3KekKur()
        {
            var k = new GameObject("B3_Kek").transform;
            BhcCanak(k, "Altlik", B3P(0, 0, 0.06f, 0, 0.062f, 0.006f, 0.02f, 0.02f, 0.016f, 0.07f, 0.03f, 0.08f, 0.138f, 0.085f, 0.142f, 0.095f, 0.133f, 0.095f, 0, 0.09f), B3Porselen, Vector3.zero);
            BhcCanak(k, "Kat1", B3P(0, 0, 0.12f, 0, 0.122f, 0.004f, 0.122f, 0.07f, 0.118f, 0.075f, 0, 0.075f), B3KekRengi, new Vector3(0, 0.09f, 0));
            BhcCanak(k, "Krema1", B3P(0, 0, 0.123f, 0, 0.125f, 0.008f, 0.118f, 0.014f, 0, 0.014f), B3Krema, new Vector3(0, 0.163f, 0), false);
            BhcCanak(k, "Kat2", B3P(0, 0, 0.075f, 0, 0.077f, 0.004f, 0.077f, 0.055f, 0.073f, 0.06f, 0, 0.06f), B3KekRengi * 1.04f, new Vector3(0, 0.177f, 0), false);
            BhcCanak(k, "Krema2", B3P(0, 0, 0.078f, 0, 0.08f, 0.007f, 0.072f, 0.014f, 0, 0.014f), B3Krema, new Vector3(0, 0.235f, 0), false);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                Kutu(k, "Damla", new Vector3(0.03f, 0.022f, 0.03f), 0.5f, KM.Duz, B3Krema, new Vector3(Mathf.Cos(a) * 0.1f, 0.184f, Mathf.Sin(a) * 0.1f));
                Kutu(k, "Akinti", new Vector3(0.012f, 0.03f, 0.008f), 0.5f, KM.Duz, B3Krema, new Vector3(Mathf.Cos(a + 0.4f) * 0.124f, 0.15f, Mathf.Sin(a + 0.4f) * 0.124f)).transform.localEulerAngles = new Vector3(0, -(a + 0.4f) * Mathf.Rad2Deg, 0);
            }
            for (int i = 0; i < 3; i++)
            {
                float a = (i * 120f + 20f) * Mathf.Deg2Rad;
                var p = new Vector3(Mathf.Cos(a) * 0.035f, 0.266f, Mathf.Sin(a) * 0.035f);
                Kutu(k, "Cilek", new Vector3(0.03f, 0.034f, 0.03f), 0.5f, KM.Plastik, B3Cilek, p);
                Kutu(k, "CilekYaprak", new Vector3(0.022f, 0.006f, 0.022f), 0.4f, KM.Duz, B3Yaprak, p + new Vector3(0, 0.019f, 0)).transform.localEulerAngles = new Vector3(0, 45f, 0);
            }
            var s = KucukEsya(k, "kek", new Vector3(0, 0.14f, 0), new Vector3(0.285f, 0.28f, 0.285f), 0.22f, 0.9f, FizikMalzemesi("Kumas", 0.05f, 0.9f), B3KekRengi);
            s.kirilgan = true; s.tutus = SurukleEsya.TutusTuru.Kucak; s.parcaRengi = B3Krema;
            Kaydet(k, "Esya/B3_Kek");
        }

        /// İnterkom dokunma kutusu (görünmez çarpıştırıcı + ahize ışığı): koridor duvarındaki süs interkomun üstüne oturur.
        /// Dokununca (bir kez) yeşil ışık yanar, vızıldar (B3_Zil): "Dokunuldu interkom acik". Sv24 gizli çözüm.
        static void B3InterkomKur()
        {
            var k = new GameObject("B3_Interkom").transform;
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = Vector3.zero; col.size = new Vector3(0.16f, 0.26f, 0.08f);
            var kapali = Kutu(k, "IsikKapali", new Vector3(0.014f, 0.014f, 0.006f), 0.5f, KM.Plastik, new Color(0.30f, 0.32f, 0.28f), new Vector3(0.03f, 0.08f, -0.003f)).gameObject;
            var acik = Kutu(k, "IsikAcik", new Vector3(0.015f, 0.015f, 0.007f), 0.5f, KM.Plastik, new Color(0.55f, 0.80f, 0.45f), new Vector3(0.03f, 0.08f, -0.003f)).gameObject;
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "interkom"; d.acik = false; d.tekSefer = true; d.acikGorunum = acik; d.kapaliGorunum = kapali;
            var z = k.gameObject.AddComponent<B3_Zil>(); z.bastaCal = false; z.dinle = "interkom"; z.vizilti = true;
            Kaydet(k, "Mobilya/B3_Interkom");
        }

        /// Kapı zili (eski tip din-don: 20 x 11 cm ceviz kutu, ızgara, altında iki pirinç boru). Kök duvarda, önü -z.
        /// Bölüm açılınca bir kez çalar (misafir geldi); ses zilin yerinden (3B).
        static void B3KapiZiliKur()
        {
            var k = new GameObject("B3_KapiZili").transform;
            var g = Bos("Gorsel", k, Vector3.zero, 0);
            Kutu(g, "Kutu", new Vector3(0.2f, 0.11f, 0.045f), 0.3f, KM.Duz, S04Ceviz, new Vector3(0, 0, -0.0225f));
            Kutu(g, "Izgara", new Vector3(0.15f, 0.06f, 0.004f), 0.3f, KM.Duz, S04Koyu, new Vector3(0, 0.005f, -0.046f));
            for (int i = 0; i < 4; i++)
                Kutu(g, "IzgaraCizgi", new Vector3(0.13f, 0.005f, 0.002f), 0.3f, KM.Duz, S04Ceviz * 1.1f, new Vector3(0, -0.015f + i * 0.013f, -0.049f));
            foreach (int s in new[] { -1, 1 })
                Kutu(g, "Boru", new Vector3(0.02f, 0.16f, 0.02f), 0.5f, KM.Plastik, Pirinc, new Vector3(s * 0.05f, -0.135f, -0.025f));
            var z = k.gameObject.AddComponent<B3_Zil>(); z.bastaCal = true; z.gecikme = 0.7f; z.gorsel = g;
            Kaydet(k, "Mobilya/B3_KapiZili");
        }

        // ================================================================ ortak sahne parçaları
        static Yerlesim B3Y(string prefab, Vector3 konum, float aci = 0f, string kimlik = null, bool kilitli = false, string durum = null) =>
            new() { prefab = Prefab(prefab), konum = konum, aci = aci, kimlik = kimlik, kilitli = kilitli, durum = durum };

        static void B3Salon(BolumVerisi b)
        {
            b.oda = Prefab("Oda/Salon");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri;
        }

        static void B3Koridor(BolumVerisi b)
        {
            b.oda = Prefab("Oda/Koridor");
            b.kameraYeri = new Vector3(-1.0f, 2.5f, -2.6f); b.kameraAdi = new Metin("kam.koridor", "KORİDOR · KAM 3"); b.odaSiniri = S04Sinir;
        }

        /// Koridorun kapı köşesi (Sv19, Sv21, Sv24): konsol (anahtar tepside), kapı kilidi, sağ duvarda anahtar askısı.
        static void B3KapiKosesi(List<Yerlesim> l)
        {
            l.Add(B3Y("Mobilya/KrdKonsol", new Vector3(0.94f, 0, 1.75f), 90));
            l.Add(B3Y("Esya/Anahtar", new Vector3(0.94f, 0.818f, 1.94f), 30));
            l.Add(B3Y("Mobilya/Kaktus", new Vector3(0.94f, 0.8f, 2.12f)));
            l.Add(B3Y("Mobilya/B3_KapiKilidi", new Vector3(0.47f, 0.86f, 2.735f)));
            l.Add(B3Y("Mobilya/B3_AnahtarAskisi", new Vector3(1.2f, 1.62f, 0.2f), 90));
        }

        /// Kapı kilidi zinciri (Sv19 "kapi"/"anahtar", Sv21 gizli, Sv24): kilitlenince anahtar kilitte kalır, çocuk onu çevirmeye gider.
        static Durum B3AnahtarDurumu(string sv, Sprite simge, Color renk, Metin plan, List<Gecis> ek = null)
        {
            var g = new List<Gecis>();
            B3G(g, "anahtar", B3Asili, Sonuc.Basari);
            B3G(g, "anahtar", new[] { "yer", "alcak" }, Sonuc.Kaza, kaza: "anahtarYerde");
            g.Add(B3Ver("anahtar", Sonuc.Kaza, kaza: "anahtarVer"));
            if (ek != null) g.AddRange(ek);
            return new Durum
            {
                kimlik = "anahtar", planYazisi = plan, niyetSimge = simge, niyetRenk = renk, hedef = "anahtar", yaklasma = 0.4f, hizCarpani = 0.9f,
                agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kilitActi",
                gecisler = g.ToArray(),
                ipucuAdimlari = new[] { new IpucuAdim("anahtar", "anahtarAskisi", new Metin(sv + ".ipucu.aski", "Anahtarı kilitten çıkar, sağ duvardaki askıya as.")) },
            };
        }

        static Kaza[] B3AnahtarKazalari(string sv) => new[]
        {
            new Kaza { kimlik = "kilitActi", yazi = new Metin(sv + ".kaza.kilitActi", "Anahtar kilitteydi: çocuk çevirdi, kapı açıldı, pijamalı kaçak merdivende!"), nereye = "disKapi", yaklasma = 0.45f },
            new Kaza { kimlik = "anahtarYerde", yazi = new Metin(sv + ".kaza.anahtarYerde", "Anahtarı yerde buldu: 'Ben açarım!' Kilit çat, kapı ardına kadar açık."), nereye = "disKapi", yaklasma = 0.45f },
            new Kaza { kimlik = "anahtarVer", yazi = new Metin(sv + ".kaza.anahtarVer", "Anahtarı eline verdin: doğru kapıya, kilidi açıp merdivenlere koştu!"), nereye = "disKapi", yaklasma = 0.45f },
        };

        // ================================================================ Sv18 Örtü Sihirbazı (Salon)
        /// Çocuk sihirbaz numarası yapacak: masa örtüsünü bir hamlede çekecek. Masada çay tepsisi ve vazo var. Doğru (sıra serbest,
        /// iki adım): ikisini de güvenli yere kaldır (raf, kapaklı dolap, yüksek) → masa boş, çocuk örtüyü çeker: gösteri başarılı.
        /// Gizli: dolaptaki sihirbaz şapkasını çocuğa ver → örtüyü unutur, şapkadan tavşan arar.
        static void Sv18(BolumVerisi b)
        {
            var sapka = B3Simge("sapka");
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv18.gorev", "Küçük sihirbaz örtü numarası yapacak, ama masa dolu!");
            b.gorevSimge = sapka;
            b.tema = T2; // Salon A (Bölüm 2 · Seviye 14, 2026-12-14): örtülü masa ortada, arkasında ve sağında sandalyeler
            b.bitisYazisi = new Metin("sv18.bitis", "Abrakadabra! Örtü uçtu, tek bardak bile kırılmadı.");
            B3Salon(b);
            b.cocukElinde = null;
            b.yerlesimler = new[]
            {
                // örtülü masa ortada; üstünde çay tepsisi (solda) ve vazo (sağda)
                B3Y("Mobilya/B3_OrtuluMasa", new Vector3(0.2f, 0, 0.1f)),
                B3Y("Mobilya/Sandalye", new Vector3(0.2f, 0, 0.78f), 0),
                B3Y("Mobilya/Sandalye", new Vector3(1.08f, 0, 0.1f), 90),
                B3Y("Esya/B3_CayTepsisi", new Vector3(-0.02f, 0.732f, 0.08f), 90), // uzun kenarı z boyunca: rafa ve dolaba sığar
                B3Y("Esya/Vazo", new Vector3(0.52f, 0.732f, 0.2f)),
                // güvenli yerler: duvar rafı (1,46 m) ve kapaklı dolap (çocuk kilitli); dolapta sihirbaz şapkası
                B3Y("Mobilya/Raf", new Vector3(2.35f, 1.4f, 0.5f)),
                B3Y("Mobilya/KapakliDolap", new Vector3(2.27f, 0, -1.3f), 90),
                B3Y("Esya/B3_SihirSapkasi", new Vector3(2.27f, 0.065f, -1.3f), 90),
                // oturma köşesi (seyirci ayıcık kanepede)
                B3Y("Mobilya/Kanepe", new Vector3(-1.0f, 0, 1.9f)),
                Minder("KanepeMinderiSol", "yastik1", new Vector3(-1.0f, 0, 1.9f)),
                Minder("KanepeMinderiSag", "yastik2", new Vector3(-1.0f, 0, 1.9f)),
                B3Y("Oyuncak/Ayi", new Vector3(-1.5f, 0.42f, 1.72f), 30),
                B3Y("Mobilya/Tablo", new Vector3(-1.0f, 1.45f, 2.45f)),
                B3Y("Mobilya/Lamba", new Vector3(-2.2f, 0, 2.2f)),
                B3Y("Mobilya/Koltuk", new Vector3(1.85f, 0, 1.55f), 90),
                Minder("KoltukMinderi", "yastik3", new Vector3(1.85f, 0, 1.55f), 90f),
                B3Y("Oyuncak/Kup", new Vector3(-0.4f, 0.09f, 0.75f), 20, "kup1"),
            };
            b.cocukYeri = new Vector3(-1.8f, 0, 0.9f); b.cocukAci = 116f;
            b.ilkDurum = "sihir";

            // ortak: eşyayı çocuğa vermek (hemen), şapka (gizli), kaldırılan eşyayı örtüye geri koymak (bekleyen kaza)
            void Ortak(List<Gecis> l, bool tepsiGitti, bool vazoGitti)
            {
                l.Add(B3Ver("tepsi", Sonuc.Kaza, kaza: "tepsiVer"));
                l.Add(B3Ver("vazo", Sonuc.Kaza, kaza: "vazoVer"));
                l.Add(B3Ver("sapka", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv18.bitis.sapka", "Sihirbaz şapkasını kaptı: örtü yerinde, gösteri şapkadan!"));
                if (tepsiGitti) l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "tepsi", yer = "ortu", sonuc = Sonuc.Kaza, kaza = "ortuCek" });
                if (vazoGitti) l.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "vazo", yer = "ortu", sonuc = Sonuc.Kaza, kaza = "ortuCek" });
            }
            var sihir = new List<Gecis>();
            B3G(sihir, "tepsi", B3Guvenli, Sonuc.SonrakiDurum, sonraki: "vazoKaldi");
            B3G(sihir, "vazo", B3Guvenli, Sonuc.SonrakiDurum, sonraki: "tepsiKaldi");
            B3G(sihir, "tepsi", B3Alcak, Sonuc.Kaza, kaza: "tepsiAlcak");
            B3G(sihir, "vazo", B3Alcak, Sonuc.Kaza, kaza: "vazoAlcak");
            Ortak(sihir, false, false);
            var vazoKaldi = new List<Gecis>();
            B3G(vazoKaldi, "vazo", B3Guvenli, Sonuc.SonrakiDurum, sonraki: "gosteri");
            B3G(vazoKaldi, "vazo", B3Alcak, Sonuc.Kaza, kaza: "vazoAlcak");
            Ortak(vazoKaldi, true, false);
            var tepsiKaldi = new List<Gecis>();
            B3G(tepsiKaldi, "tepsi", B3Guvenli, Sonuc.SonrakiDurum, sonraki: "gosteri");
            B3G(tepsiKaldi, "tepsi", B3Alcak, Sonuc.Kaza, kaza: "tepsiAlcak");
            Ortak(tepsiKaldi, false, true);

            var ipVazo = new IpucuAdim("vazo", "raf", new Metin("sv18.ipucu.vazo", "Vazoyu duvardaki rafa kaldır."));
            var ipTepsi = new IpucuAdim("tepsi", "dolapIci", new Metin("sv18.ipucu.tepsi", "Çay tepsisini sağdaki dolaba koy, kapağını kapat."));
            b.durumlar = new[]
            {
                new Durum
                {
                    // örtünün yanına gidip numarayı yapacak; masada tepsi ve vazo
                    kimlik = "sihir", niyetSimge = sapka, niyetRenk = B3Sihir, hedef = "ortu", yaklasma = 0.8f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ortuCek",
                    gecisler = sihir.ToArray(), istek = new[] { "sapka", "sihir" },
                    ipucuAdimlari = new[] { ipVazo, ipTepsi },
                },
                new Durum
                {
                    planYazisi = new Metin("sv18.plan.vazoKaldi", "Tepsi kurtuldu! Vazo hâlâ örtünün üstünde."), kimlik = "vazoKaldi", niyetSimge = sapka, niyetRenk = B3Sihir,
                    hedef = "ortu", yaklasma = 0.8f, hizCarpani = 0.9f, agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ortuVazo",
                    gecisler = vazoKaldi.ToArray(), istek = new[] { "sapka", "sihir" },
                    ipucuAdimlari = new[] { ipVazo },
                },
                new Durum
                {
                    planYazisi = new Metin("sv18.plan.tepsiKaldi", "Vazo kurtuldu! Çay tepsisi hâlâ örtünün üstünde."), kimlik = "tepsiKaldi", niyetSimge = sapka, niyetRenk = B3Sihir,
                    hedef = "ortu", yaklasma = 0.8f, hizCarpani = 0.9f, agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ortuTepsi",
                    gecisler = tepsiKaldi.ToArray(), istek = new[] { "sapka", "sihir" },
                    ipucuAdimlari = new[] { ipTepsi },
                },
                new Durum
                {
                    // masa boş: çocuk koşar, örtüyü bir hamlede çeker (B3_Ortu gösteriyi oynar)
                    planYazisi = new Metin("sv18.plan.gosteri", "Masa bomboş: sihirbaz sahnede, örtüye koşuyor!"), kimlik = "gosteri", niyetSimge = sapka, niyetRenk = B3Sihir,
                    hedef = "ortu", yaklasma = 0.8f, kosar = true, varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "ortuCek", yazi = new Metin("sv18.kaza.ortuCek", "Abrakadabra! Örtü geldi, tepsi ile vazo halıya uçtu: şıngır mıngır!"), kirilan = "vazo", nereye = "ortuKaza", yaklasma = 0.8f },
                new Kaza { kimlik = "ortuVazo", yazi = new Metin("sv18.kaza.ortuVazo", "Tepsi kurtuldu ama vazo örtüyle birlikte uçtu: alkış yerine çat!"), kirilan = "vazo", nereye = "ortuKaza", yaklasma = 0.8f },
                new Kaza { kimlik = "ortuTepsi", yazi = new Metin("sv18.kaza.ortuTepsi", "Vazo kurtuldu ama tepsi takla attı: dört bardak, dört parça!"), kirilan = "tepsi", nereye = "ortuKaza", yaklasma = 0.8f },
                new Kaza { kimlik = "tepsiAlcak", yazi = new Metin("sv18.kaza.tepsiAlcak", "Tepsiyi buldu: 'Garson oldum!' İki adım attı, çaylar halıya döküldü."), kirilan = "tepsi", yaklasma = 0.45f },
                new Kaza { kimlik = "vazoAlcak", yazi = new Metin("sv18.kaza.vazoAlcak", "Vazoyu sihir şapkası sandı: ters çevirdi, tavşan yerine su çıktı, sonra çat!"), kirilan = "vazo", yaklasma = 0.4f },
                new Kaza { kimlik = "tepsiVer", yazi = new Metin("sv18.kaza.tepsiVer", "'Şimdi tepsiyi yok edeceğim!' Havaya attı… gerçekten yok oldu: paramparça."), kirilan = "tepsi", yaklasma = 0.4f },
                new Kaza { kimlik = "vazoVer", yazi = new Metin("sv18.kaza.vazoVer", "Vazoyu sihirli değnek yaptı, salladı, salladı: büyü tuttu, vazo uçtu!"), kirilan = "vazo", yaklasma = 0.4f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv18.kaza.kirildi", "Şıngır! Misafir gelmeden ilk kırık çıktı.") },
            };
        }

        // ================================================================ Sv19 Kapı Kaçağı (Koridor)
        /// Çocuk dış kapıdan kaçacak. Doğru (sıra önemli, iki adım): konsoldaki anahtarı kapının kilidine tak (kilit dönüp kapanır)
        /// → çocuk kilitteki anahtarı çevirmeye yönelir → anahtarı alıp yüksekteki askıya as. Ters sıra (önce asmak) kazadır.
        /// Gizli: yumağı bir yere at → uyuyan kedi uyanıp kovalar, çocuk da kedinin peşine takılır.
        static void Sv19(BolumVerisi b)
        {
            var kapi = B3Simge("kapi"); var kedi = Sprite_("Simgeler/kedi") ?? kapi;
            Color kacak = new(0.55f, 0.62f, 0.78f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv19.gorev", "Pijamalı kaçak dış kapıya gidiyor!");
            b.gorevSimge = kapi;
            b.bitisYazisi = new Metin("sv19.bitis", "Kapı kilitli, anahtar askıda: kaçak evde kaldı!");
            B3Koridor(b);
            b.cocukElinde = null;
            var l = new List<Yerlesim>();
            B3KapiKosesi(l);
            l.AddRange(new[]
            {
                // sağ duvar: portmanto, ayakkabılık (üstünde yumak); arka duvarda çocuğun kedi resmi, altında uyuyan kedi
                B3Y("Mobilya/KrdPortmanto", new Vector3(1.2f, 0, -0.6f), 90),
                B3Y("Mobilya/KrdAyakkabilik", new Vector3(1.0f, 0, -1.75f), 90),
                B3Y("Oyuncak/Yumak", new Vector3(1.0f, 0.55f, -1.6f)),
                B3Y("Mobilya/KucukTablo", new Vector3(-0.85f, 1.5f, 2.77f)),
                B3Y("Karakter/Kedi", new Vector3(-0.8f, 0.01f, 1.95f), 120, durum: "uyuyor"),
                // çözümü değiştirmeyen fizik eşyaları
                B3Y("Esya/KrdTerlik", new Vector3(-0.3f, 0, 1.15f), 15, "terlik1"),
                B3Y("Esya/KrdTerlik", new Vector3(-0.12f, 0, 1.27f), -10, "terlik2"),
            });
            b.yerlesimler = l.ToArray();
            b.cocukYeri = new Vector3(-0.35f, 0, -1.6f); b.cocukAci = 10f;
            b.ilkDurum = "kapi";

            var yumak = new Gecis { olay = OlayTuru.Konuldu, esya = "yumak", sonuc = Sonuc.SonrakiDurum, sonraki = "kedi", gizli = true };
            var kapiG = new List<Gecis> { B3Dokun("kapiKilidi", "kapali", Sonuc.SonrakiDurum, sonraki: "anahtar") };
            B3G(kapiG, "anahtar", B3Asili, Sonuc.Kaza, kaza: "acikKapi", hemen: true); // ters sıra: kapı hâlâ açık
            kapiG.Add(B3Ver("anahtar", Sonuc.Kaza, kaza: "anahtarVer"));
            kapiG.Add(yumak);
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kapi", niyetSimge = kapi, niyetRenk = kacak, hedef = "disKapi", yaklasma = 0.45f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kacti",
                    gecisler = kapiG.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("anahtar", "kapiKilidi", new Metin("sv19.ipucu.kilit", "Konsoldaki anahtarı kapının kilidine tak.")) },
                },
                B3AnahtarDurumu("sv19", kapi, kacak, new Metin("sv19.plan.anahtar", "Kapı kilitli! Ama anahtar kilitte: çevirmeye gidiyor."), new List<Gecis> { yumak }),
                new Durum
                {
                    planYazisi = new Metin("sv19.plan.kedi", "Kedi yumağın peşinde, çocuk da kedinin!"), kimlik = "kedi", niyetSimge = kedi, niyetRenk = new Color(0.93f, 0.55f, 0.30f),
                    hedef = "yumak", yaklasma = 0.5f, kosar = true, varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            var kazalar = new List<Kaza>
            {
                new Kaza { kimlik = "kacti", yazi = new Metin("sv19.kaza.kacti", "Kapı açıktı: pijamalı kaçak merdivende, terlikler koridorda kaldı!"), nereye = "disKapi", yaklasma = 0.45f },
                new Kaza { kimlik = "acikKapi", yazi = new Metin("sv19.kaza.acikKapi", "Anahtar askıda, kapı ardına kadar açık: kaçak çoktan bahçede!"), nereye = "disKapi", yaklasma = 0.45f },
            };
            kazalar.AddRange(B3AnahtarKazalari("sv19"));
            b.kazalar = kazalar.ToArray();
        }

        // ================================================================ Sv20 Sulama Kabı (Koridor)
        /// Çocuk oyuncak sulama kabıyla ayakkabıları "büyüsünler diye" sulayacak. Doğru: raftaki gerçek saksıyı indirip yoluna koy →
        /// çiçeği sular. Yanlış: plastik çiçekli vazoyu koymak (taşar), terliği vermek. Gizli: kedinin boş su kabını yoluna koy → doldurur.
        static void Sv20(BolumVerisi b)
        {
            var sulama = B3Simge("sulama"); var saksi = Sv8Simge("saksi"); var kedi = Sprite_("Simgeler/kedi") ?? sulama;
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv20.gorev", "Küçük bahçıvan ayakkabıları sulamaya gidiyor!");
            b.gorevSimge = sulama;
            b.bitisYazisi = new Metin("sv20.bitis", "Çiçek suyunu içti, ayakkabılar kupkuru!");
            B3Koridor(b);
            b.cocukElinde = Prefab("Esya/B3_SulamaKabi");
            b.yerlesimler = new[]
            {
                // sağ duvar, kameradan uzağa: ayakkabılık (hedef), portmanto, raf (saksı, 1,46 m), konsol (vazo, kedi su kabı)
                B3Y("Mobilya/KrdAyakkabilik", new Vector3(1.0f, 0, -1.75f), 90),
                B3Y("Mobilya/B3_Nokta", new Vector3(0.95f, 0.3f, -1.75f), 0, "ayakkabilar"),
                B3Y("Mobilya/B3_SuSicramasi", new Vector3(0.82f, 0.25f, -1.75f), 0, "suAyakkabi"),
                B3Y("Mobilya/KrdPortmanto", new Vector3(1.2f, 0, -0.6f), 90),
                B3Y("Mobilya/Raf", new Vector3(1.06f, 1.4f, 0.45f)),
                B3Y("Esya/BahceSaksi1", new Vector3(1.06f, 1.46f, 0.28f), 0),
                B3Y("Mobilya/KrdKonsol", new Vector3(0.94f, 0, 1.75f), 90),
                B3Y("Esya/Vazo", new Vector3(0.94f, 0.8f, 1.5f)),
                B3Y("Esya/B3_SuKabi", new Vector3(0.94f, 0.8f, 2.12f)),
                B3Y("Mobilya/KucukTablo", new Vector3(-0.85f, 1.5f, 2.77f)),
                // fizik eşyaları: terlikler (çocuğa verilirse sulanır)
                B3Y("Esya/KrdTerlik", new Vector3(-0.45f, 0, 0.6f), 15, "terlik1"),
                B3Y("Esya/KrdTerlik", new Vector3(-0.27f, 0, 0.72f), -10, "terlik2"),
            };
            b.cocukYeri = new Vector3(-0.5f, 0, 1.9f); b.cocukAci = 158f;
            b.ilkDurum = "ayakkabi";

            var ayakkabi = new List<Gecis>();
            B3G(ayakkabi, "saksi", new[] { "yer", "alcak", "cocuk" }, Sonuc.SonrakiDurum, sonraki: "cicek");
            B3G(ayakkabi, "vazo", new[] { "yer", "alcak" }, Sonuc.Kaza, kaza: "vazoSulandi");
            ayakkabi.Add(B3Ver("vazo", Sonuc.Kaza, kaza: "vazoSulandi"));
            ayakkabi.Add(B3Ver("terlik1", Sonuc.Kaza, kaza: "terlikSulandi"));
            ayakkabi.Add(B3Ver("terlik2", Sonuc.Kaza, kaza: "terlikSulandi"));
            B3G(ayakkabi, "suKabi", new[] { "yer", "alcak", "cocuk" }, Sonuc.SonrakiDurum, sonraki: "kap", gizli: true);
            var cicek = new List<Gecis>();
            B3G(cicek, "saksi", new[] { "raf", "yuksek" }, Sonuc.SonrakiDurum, sonraki: "ayakkabi"); // saksıyı geri kaldırdı: yine ayakkabılara

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "ayakkabi", niyetSimge = sulama, niyetRenk = B3SuMavi, hedef = "ayakkabilar", yaklasma = 0.6f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ayakkabi",
                    gecisler = ayakkabi.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("saksi", "yer", new Metin("sv20.ipucu.saksi", "Asıl susayan raftaki çiçek: saksıyı indir, çocuğun yoluna koy.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv20.plan.cicek", "Gerçek bir çiçek! Ayakkabıları bırakıp onu sulayacak."), kimlik = "cicek", niyetSimge = saksi, niyetRenk = B3Yaprak,
                    hedef = "saksi", yaklasma = 0.45f, hizCarpani = 0.9f, varinca = Varis.Basari,
                    gecisler = cicek.ToArray(),
                    ipucuEsya = "saksi", ipucuYer = "yer", ipucuYazisi = new Metin("sv20.ipucu.bekle", "Saksıyı yerde bırak: çiçek suyunu bekliyor."),
                },
                new Durum
                {
                    planYazisi = new Metin("sv20.plan.kap", "Kedinin su kabı bomboş! Doldurmaya koşuyor."), kimlik = "kap", niyetSimge = kedi, niyetRenk = new Color(0.93f, 0.55f, 0.30f),
                    hedef = "suKabi", yaklasma = 0.4f, kosar = true, varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "ayakkabi", efekt = KazaEfekti.Cizim, yazi = new Metin("sv20.kaza.ayakkabi", "'Büyüsünler diye!' Babanın ayakkabıları şimdi iki küçük havuz."), nereye = "suAyakkabi", yaklasma = 0.45f },
                new Kaza { kimlik = "vazoSulandi", yazi = new Metin("sv20.kaza.vazoSulandi", "Plastik çiçeği suladı, suladı… vazo taştı, kaydı: çat!"), kirilan = "vazo", yaklasma = 0.4f },
                new Kaza { kimlik = "terlikSulandi", efekt = KazaEfekti.Cizim, yazi = new Metin("sv20.kaza.terlikSulandi", "Terliği saksı sandı: ağzına kadar doldurdu, sonra giydi. Şıpıdık şıpıdık!"), nereye = "suAyakkabi", yaklasma = 0.45f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv20.kaza.kirildi", "Saksı düştü: toprak koridorda, çiçek paspasın üstünde!") },
            };
        }

        // ================================================================ Sv21 Kimin Terliği? (Koridor)
        /// Çocuk yalınayak dışarı çıkacak. Doğru: kendi terliğini ver — kedili terlik (duvardaki kedi resmi onun; terlik konsolun üst
        /// çekmecesinde). Kuzeninin ördekli terliğini verirsen "benim değil" der, fırlatır (Ret). Babanın terliği ve annenin topukluları kaza.
        /// Bölüm 2 · Seviye 18 (2026-12-14): kilit/anahtar gizli yolu kaldırıldı (gözlem + ret); çocuk kapıdan çıkınca (kaza) dış kapı
        /// ardına kadar açılır. T4.
        static void Sv21(BolumVerisi b)
        {
            var terlik = B3Simge("terlik"); var kapi = B3Simge("kapi");
            Color ayak = new(0.80f, 0.58f, 0.46f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv21.gorev", "Yalınayak dışarı çıkacak! Hangi terlik onun?");
            b.gorevSimge = terlik;
            b.bitisYazisi = new Metin("sv21.bitis", "Kedili terlikler ayağında: miyav!");
            B3Koridor(b);
            b.cocukElinde = null;
            b.tema = T4;
            // konsol (kilit ve askı yok: tek konu terlikler)
            var l = new List<Yerlesim> { B3Y("Mobilya/KrdKonsol", new Vector3(0.94f, 0, 1.75f), 90), B3Y("Mobilya/Kaktus", new Vector3(0.94f, 0.8f, 2.12f)) };
            l.AddRange(new[]
            {
                // kedili terlik konsolun üst çekmecesinde; ördekli terlik koridorda, babanınki paspasta
                B3Y("Esya/B3_TerlikKedi", new Vector3(0.955f, 0.632f, 1.75f), 90),
                B3Y("Esya/B3_TerlikOrdek", new Vector3(-0.55f, 0, 1.2f), 160),
                B3Y("Esya/B3_TerlikBaba", new Vector3(-0.72f, 0.02f, 2.4f), 190),
                // annenin topukluları ayakkabı kutusunda
                B3Y("Mobilya/KrdAyakkabilik", new Vector3(1.0f, 0, -1.75f), 90),
                B3Y("Esya/KrdAyakkabiKutusu", new Vector3(1.0f, 0.55f, -1.75f), 90),
                B3Y("Esya/KrdTopuklu", new Vector3(1.0f, 0.565f, -1.75f), 0, kilitli: true),
                B3Y("Mobilya/KrdPortmanto", new Vector3(1.2f, 0, -0.6f), 90),
                // ipucu: çocuğun kendi çizdiği kedi resmi
                B3Y("Mobilya/KucukTablo", new Vector3(-0.85f, 1.5f, 2.77f)),
            });
            b.yerlesimler = l.ToArray();
            b.cocukYeri = new Vector3(-0.35f, 0, -1.2f); b.cocukAci = 15f;
            b.ilkDurum = "terlik";

            var kediVer = B3Ver("kediTerlik", Sonuc.Basari, alir: true);
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "terlik", niyetSimge = kapi, niyetRenk = ayak, hedef = "disKapi", yaklasma = 0.45f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "yalinayak",
                    gecisler = new[]
                    {
                        kediVer,
                        B3Ver("babaTerlik", Sonuc.Kaza, kaza: "babaTerlik"),
                        B3Ver("topuklu", Sonuc.Kaza, kaza: "topuklu"),
                        // ördekli terliğin geçişi yok: çocuk "benim değil" der, fırlatır
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("kediTerlik", "cocuk", new Metin("sv21.ipucu.terlik", "Duvardaki resme bak: kedili terlikler onun. Konsolun üst çekmecesinde.")) },
                },
            };
            var kazalar = new List<Kaza>
            {
                new Kaza { kimlik = "yalinayak", yazi = new Metin("sv21.kaza.yalinayak", "Yalınayak kapının önünde: soğuk mermer, 'Buz pateni!' diye kaydı."), nereye = "disKapi", yaklasma = 0.45f, tetik = "kapiKanadi" },
                new Kaza { kimlik = "babaTerlik", yazi = new Metin("sv21.kaza.babaTerlik", "Babasının terliklerini giydi: iki adımda kayak yaptı, kapıya kadar kaydı!"), nereye = "disKapi", yaklasma = 0.45f, tetik = "kapiKanadi" },
                new Kaza { kimlik = "topuklu", yazi = new Metin("sv21.kaza.topuklu", "Annesinin topukluları! Tak tak tak, kapıdan çıkıp merdivende defile."), nereye = "disKapi", yaklasma = 0.45f, tetik = "kapiKanadi" },
            };
            b.kazalar = kazalar.ToArray();
        }

        // ================================================================ Sv22R Akvaryum Gecesi (Salon, gece; nefes seviyesi)
        /// Gece. Çocuk uyuyamıyor, akvaryumun camını tıklatmaya gidiyor. Doğru: akvaryum ışığını söndür → balıklar uyur, çocuk esneyip
        /// kanepeye gider. Yanlış: yemi vermek, televizyonu açmak, uykuya giderken ışığı yeniden yakmak. Gizli: ayıcığı ver → sarılıp uyur.
        static void Sv22(BolumVerisi b)
        {
            var balik = Sv8Simge("balik"); var ay = Sv8Simge("ay");
            Color balikRengi = new Color(0.98f, 0.55f, 0.18f) * 0.92f;
            b.tur = BolumTuru.Sirali;
            b.gece = true;
            b.gorev = new Metin("sv22.gorev", "Gece yarısı! Çocuk akvaryumun camını tıklatacak.");
            b.gorevSimge = balik;
            b.bitisYazisi = new Metin("sv22.bitis", "Balıklar uyudu, çocuk da: iyi geceler!");
            B3Salon(b);
            b.cocukElinde = null;
            b.yerlesimler = new[]
            {
                B3Y("Mobilya/Sv8Akvaryum", new Vector3(2.25f, 0, 1.6f), 90),
                B3Y("Esya/Sv8BalikYemi", new Vector3(2.23f, 0.712f, 1.27f), 90),
                B3Y("Mobilya/Kanepe", new Vector3(-1.0f, 0, 1.9f)),
                Minder("KanepeMinderiSol", "yastik1", new Vector3(-1.0f, 0, 1.9f)),
                Minder("KanepeMinderiSag", "yastik2", new Vector3(-1.0f, 0, 1.9f)),
                B3Y("Oyuncak/Ayi", new Vector3(-1.5f, 0.42f, 1.72f), 30),
                B3Y("Mobilya/Televizyon", new Vector3(0.6f, 0, 2.27f)),
                B3Y("Esya/Pil", new Vector3(0.7f, 0.13f, 2.24f), 80),
                B3Y("Mobilya/Masa", new Vector3(0.2f, 0, -0.6f)),
                B3Y("Esya/Kumanda", new Vector3(0.05f, 0.725f, -0.6f), 70, "kumanda"),
                B3Y("Mobilya/Tablo", new Vector3(-1.0f, 1.45f, 2.45f)),
                B3Y("Mobilya/Lamba", new Vector3(-2.2f, 0, 2.2f)),
            };
            b.cocukYeri = new Vector3(-1.6f, 0, 0.4f); b.cocukAci = 73f;
            b.ilkDurum = "tiktik";

            var tv = B3Dokun("kumanda", "calisti", Sonuc.Kaza, kaza: "tv");
            var ayi = B3Ver("ayi", Sonuc.Basari, alir: true);
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "tiktik", niyetSimge = balik, niyetRenk = balikRengi, hedef = "akvaryum", yaklasma = 0.75f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tiktik",
                    gecisler = new[]
                    {
                        B3Dokun("akvaryumIsigi", "kapali", Sonuc.SonrakiDurum, sonraki: "uyku"),
                        B3Ver("yem", Sonuc.Kaza, kaza: "yem"),
                        tv,
                        new Gecis { olay = OlayTuru.Konuldu, esya = ayi.esya, yer = ayi.yer, sonuc = Sonuc.Basari, gizli = true, alir = true },
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("akvaryumIsigi", null, new Metin("sv22.ipucu.isik", "Akvaryumun ışığını söndür: balıklar uyusun.")) },
                },
                new Durum
                {
                    // ışık söndü, balıklar dibe indi: çocuk esneyerek, ağır ağır kanepeye
                    planYazisi = new Metin("sv22.plan.uyku", "Balıklar uyudu… çocuk esniyor, kanepeye gidiyor."), kimlik = "uyku", niyetSimge = ay, niyetRenk = B3Gece,
                    hedef = "kanepe", yaklasma = 0.5f, hizCarpani = 0.55f, varinca = Varis.Basari,
                    gecisler = new[] { B3Dokun("akvaryumIsigi", "acik", Sonuc.Kaza, kaza: "uyandi"), tv, ayi },
                    ipucuEsya = "ayi", ipucuYer = "cocuk", ipucuYazisi = new Metin("sv22.ipucu.ayi", "Işığı kapalı bırak. İstersen ayıcığını da ver."),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "tiktik", yazi = new Metin("sv22.kaza.tiktik", "Tık tık tık! Balıklar uyandı, çocuk da: gece yarısı balık dansı!"), nereye = "akvaryum", yaklasma = 0.7f },
                new Kaza { kimlik = "yem", yazi = new Metin("sv22.kaza.yem", "Gece atıştırması: bir kutu yem suya, akvaryum bulanık çorba!"), kirilan = "yem", yaklasma = 0.4f },
                new Kaza { kimlik = "tv", yazi = new Metin("sv22.kaza.tv", "Gece yarısı çizgi film! Uyku kaçtı, çocuk kanepede zıplıyor."), nereye = "tv", yaklasma = 1.0f },
                new Kaza { kimlik = "uyandi", yazi = new Metin("sv22.kaza.uyandi", "Işık yandı: 'Günaydın balıklar!' Uyku gözünden uçtu gitti."), nereye = "akvaryum", yaklasma = 0.7f },
            };
        }

        // ================================================================ Sv23R Bonus: Misafir Keki (Salon)
        /// Masada misafir keki; çocuk ona koşuyor. Çok doğru yol: rafa (yüksek), kapaklı dolaba (kapağı kapalı), ya da çocuğa elmayı ver.
        /// Gizli: kumandaya pili tak, televizyonu aç → çizgi filme koşar. Yanlış: alçak yerler, keki ya da kurabiyeyi vermek.
        static void Sv23(BolumVerisi b)
        {
            var kek = B3Simge("kek");
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv23.gorev", "Bonus! Misafir keki tehlikede: keki koru, biri yeter!");
            b.gorevSimge = kek;
            b.bitisYazisi = new Metin("sv23.bitis", "Kek bütün, misafir mutlu, çocuk da tok!");
            B3Salon(b);
            b.cocukElinde = null;
            b.yerlesimler = new[]
            {
                B3Y("Mobilya/Masa", new Vector3(0.2f, 0, -0.3f)),
                B3Y("Esya/B3_Kek", new Vector3(0.2f, 0.72f, -0.3f)),
                B3Y("Esya/MtfKurabiye", new Vector3(0.6f, 0.725f, -0.45f), 20),
                B3Y("Mobilya/Raf", new Vector3(2.35f, 1.4f, 0.5f)),
                B3Y("Mobilya/KapakliDolap", new Vector3(2.27f, 0, -1.3f), 90),
                // televizyon ve sehpa çekmecesinde pil; elma sehpanın üstünde, kumanda kanepe minderinin altında
                B3Y("Mobilya/Televizyon", new Vector3(0.98f, 0, 2.27f)),
                B3Y("Esya/Pil", new Vector3(1.08f, 0.13f, 2.24f), 80),
                B3Y("Esya/MtfElma", new Vector3(1.36f, 0.45f, 2.2f)),
                B3Y("Mobilya/Kanepe", new Vector3(-0.6f, 0, 1.9f)),
                B3Y("Esya/Kumanda", new Vector3(0.02f, 0.35f, 1.86f), 70, "kumanda"),
                Minder("KanepeMinderiSol", "yastik1", new Vector3(-0.6f, 0, 1.9f)),
                Minder("KanepeMinderiSag", "yastik2", new Vector3(-0.6f, 0, 1.9f), 0f, 0.035f),
                B3Y("Mobilya/Koltuk", new Vector3(1.85f, 0, 1.55f), 90),
                Minder("KoltukMinderi", "yastik3", new Vector3(1.85f, 0, 1.55f), 90f),
                B3Y("Mobilya/Lamba", new Vector3(-2.1f, 0, 2.1f)),
                B3Y("Mobilya/Tablo", new Vector3(-0.6f, 1.45f, 2.45f)),
            };
            b.cocukYeri = new Vector3(-1.9f, 0, 1.0f); b.cocukAci = 122f;
            b.ilkDurum = "kek";

            var g = new List<Gecis>();
            B3G(g, "kek", B3Guvenli, Sonuc.Basari);
            B3G(g, "kek", B3Alcak, Sonuc.Kaza, kaza: "kekAlcak");
            g.Add(B3Ver("kek", Sonuc.Kaza, kaza: "kekVer"));
            g.Add(B3Ver("elma", Sonuc.Basari, alir: true));
            g.Add(B3Ver("kurabiye", Sonuc.Kaza, kaza: "kurabiye"));
            g.Add(new Gecis { olay = OlayTuru.Dokunuldu, esya = "kumanda", yer = "calisti", sonuc = Sonuc.SonrakiDurum, sonraki = "tv", gizli = true }
                .BitisIle("sv23.bitis.tv", "Çizgi film başladı: kek bütün, misafir mutlu!"));
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kek", niyetSimge = kek, niyetRenk = B3Cilek, hedef = "kek", yaklasma = 0.45f, kosar = true,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kekYedi",
                    gecisler = g.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("kek", "raf", new Metin("sv23.ipucu.kek", "Keki duvardaki rafa kaldır. Başka yollar da var!")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv23.plan.tv", "Çizgi film başladı: kek unutuldu!"), kimlik = "tv", niyetSimge = Sprite_("Simgeler/kalp"), niyetRenk = B3Kalp,
                    hedef = "tv", yaklasma = 1.0f, kosar = true, varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kekYedi", yazi = new Metin("sv23.kaza.kekYedi", "Misafirden önce ilk tadım: yüzü krema, kek yarım!"), kirilan = "kek", yaklasma = 0.45f },
                new Kaza { kimlik = "kekAlcak", yazi = new Metin("sv23.kaza.kekAlcak", "Keki indirdin, o da 'bana getirdiler' sandı: parmaklar kremada!"), kirilan = "kek", yaklasma = 0.4f },
                new Kaza { kimlik = "kekVer", yazi = new Metin("sv23.kaza.kekVer", "Keki kucağına verdin: misafire kalan, tabakta tek bir çilek!"), kirilan = "kek", yaklasma = 0.4f },
                new Kaza { kimlik = "kurabiye", yazi = new Metin("sv23.kaza.kurabiye", "Kurabiye iştahını açtı: tatlının üstüne tatlı, kek dağıldı!"), kirilan = "kek", yaklasma = 0.45f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv23.kaza.kirildi", "Kek yere kapaklandı: misafire 'ters kek' ikram edilecek!") },
            };
        }

        // ================================================================ Sv24F Zil Çaldı! (Koridor, bölüm finali)
        /// Zil çaldı, misafir geldi! Çocuk elinde annesinin rujuyla, yalınayak kapıya koşuyor. Dört adımlı zincir, her adımda yeni
        /// ağır çekim: 1) kedili terliğini ver (ayağına geçirir) → 2) rujla duvara "Hoş geldiniz" yazacak: resim defterini duvara as
        /// → 3) kapıyı açmaya koşar: anahtarı kilide tak → 4) kilitteki anahtarı çevirmeye gider: anahtarı askıya as.
        /// Gizli (kapı adımlarında): interkoma dokun → çocuk koşup misafirle interkomdan konuşur.
        static void Sv24(BolumVerisi b)
        {
            var zil = B3Simge("zil"); var kapi = B3Simge("kapi"); var ruj = Sprite_("Simgeler/ruj") ?? zil;
            Color misafir = new(0.86f, 0.66f, 0.30f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv24.gorev", "Zil çaldı! Yalınayak, elinde rujla kapıya koşuyor!");
            b.gorevSimge = zil;
            b.bitisYazisi = new Metin("sv24.bitis", "Terlikler ayakta, kart duvarda, kapı kilitli: misafir hoş geldi!");
            B3Koridor(b);
            b.cocukElinde = Prefab("Esya/KrdRuj");
            var l = new List<Yerlesim>();
            B3KapiKosesi(l);
            l.AddRange(new[]
            {
                // konsol: üst çekmecede kedili terlik, alt çekmecede resim defteri, üstünde annenin el çantası
                B3Y("Esya/B3_TerlikKedi", new Vector3(0.955f, 0.632f, 1.75f), 90, durum: "giyilir"),
                B3Y("Esya/KrdResimDefteri", new Vector3(0.955f, 0.448f, 1.75f)),
                B3Y("Esya/KrdElCantasi", new Vector3(0.93f, 0.8f, 1.47f), 100),
                // yanlış terlikler
                B3Y("Esya/B3_TerlikOrdek", new Vector3(-0.55f, 0, 1.2f), 160),
                B3Y("Esya/B3_TerlikBaba", new Vector3(-0.3f, 0.02f, 2.45f), 190),
                // kapı zili (kapının solunda, yüksekte) ve interkom kutusu
                B3Y("Mobilya/B3_KapiZili", new Vector3(-0.85f, 2.1f, 2.8f)),
                B3Y("Mobilya/B3_Interkom", new Vector3(0.95f, 1.45f, 2.76f)),
                B3Y("Mobilya/KucukTablo", new Vector3(-0.85f, 1.5f, 2.77f)),
                B3Y("Mobilya/KrdPortmanto", new Vector3(1.2f, 0, -0.6f), 90),
                B3Y("Mobilya/KrdAyakkabilik", new Vector3(1.0f, 0, -1.75f), 90),
            });
            b.yerlesimler = l.ToArray();
            b.cocukYeri = new Vector3(-0.35f, 0, -1.6f); b.cocukAci = 20f;
            b.ilkDurum = "terlik";

            var canta = B3Ver("elCantasi", Sonuc.Kaza, kaza: "elCantasi");
            var interkom = B3Dokun("interkom", "acik", Sonuc.SonrakiDurum, sonraki: "interkom", gizli: true);
            var kapiG = new List<Gecis> { B3Dokun("kapiKilidi", "kapali", Sonuc.SonrakiDurum, sonraki: "anahtar") };
            B3G(kapiG, "anahtar", B3Asili, Sonuc.Kaza, kaza: "acikKapi", hemen: true);
            kapiG.Add(B3Ver("anahtar", Sonuc.Kaza, kaza: "anahtarVer"));
            kapiG.Add(canta); kapiG.Add(interkom);
            b.durumlar = new[]
            {
                new Durum
                {
                    // 1: zil çaldı, yalınayak kapıya
                    kimlik = "terlik", niyetSimge = zil, niyetRenk = misafir, hedef = "disKapi", yaklasma = 0.45f, hizCarpani = 0.95f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "yalinayak",
                    gecisler = new[]
                    {
                        B3Ver("kediTerlik", Sonuc.SonrakiDurum, sonraki: "duvar"),
                        B3Ver("babaTerlik", Sonuc.Kaza, kaza: "babaTerlik"),
                        canta,
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("kediTerlik", "cocuk", new Metin("sv24.ipucu.terlik", "Önce terlik: kedili terlikler konsolun üst çekmecesinde.")) },
                },
                new Durum
                {
                    // 2: terlikler ayakta; şimdi rujla duvara "Hoş geldiniz" yazacak
                    planYazisi = new Metin("sv24.plan.duvar", "Terlikler ayakta! Şimdi rujla duvara 'Hoş geldiniz' yazacak."), kimlik = "duvar", niyetSimge = ruj, niyetRenk = S04RujRengi,
                    hedef = "cizimYeri", yaklasma = 1.0f, hizCarpani = 0.9f, agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "duvar",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = "cizimYeri", sonuc = Sonuc.SonrakiDurum, sonraki = "kapi" },
                        canta,
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("defter", "cizimYeri", new Metin("sv24.ipucu.defter", "Konsolun alt çekmecesindeki resim defterini duvara as: kart ona yazılsın.")) },
                },
                new Durum
                {
                    // 3: kart yazıldı; kapıyı açmaya koşuyor
                    planYazisi = new Metin("sv24.plan.kapi", "Kâğıda kocaman bir 'Hoş geldiniz' yazdı! Şimdi kapıyı açmaya koşuyor."), kimlik = "kapi", niyetSimge = kapi, niyetRenk = misafir,
                    hedef = "disKapi", yaklasma = 0.45f, kosar = true, agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kapiActi",
                    gecisler = kapiG.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("anahtar", "kapiKilidi", new Metin("sv24.ipucu.kilit", "Konsoldaki anahtarı kapının kilidine tak.")) },
                },
                // 4: kilitteki anahtar
                B3AnahtarDurumu("sv24", kapi, misafir, new Metin("sv24.plan.anahtar", "Kapı kilitli! Ama anahtar kilitte: çevirmeye gidiyor."), new List<Gecis> { canta, interkom }),
                new Durum
                {
                    planYazisi = new Metin("sv24.plan.interkom", "İnterkom vızıldadı! Koşup misafirle konuşacak."), kimlik = "interkom", niyetSimge = zil, niyetRenk = misafir,
                    hedef = "interkom", yaklasma = 0.45f, kosar = true, varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            var kazalar = new List<Kaza>
            {
                new Kaza { kimlik = "yalinayak", yazi = new Metin("sv24.kaza.yalinayak", "Yalınayak kapıyı açtı: misafir önce çocuğun çamurlu ayaklarıyla tanıştı!"), nereye = "disKapi", yaklasma = 0.45f },
                new Kaza { kimlik = "babaTerlik", yazi = new Metin("sv24.kaza.babaTerlik", "Babasının terlikleriyle kapıya kaydı: misafiri paspasla karşıladı!"), nereye = "disKapi", yaklasma = 0.45f },
                new Kaza { kimlik = "elCantasi", yazi = new Metin("sv24.kaza.elCantasi", "Annenin çantasından pudra fışkırdı: misafiri pembe bir bulut karşılayacak!"), nereye = "elCantasi", yaklasma = 0.32f },
                new Kaza { kimlik = "duvar", efekt = KazaEfekti.Cizim, yazi = new Metin("sv24.kaza.duvar", "Duvara kocaman kırmızı 'HOŞGELDİNİZ' yazdı. Biraz eğri ama çok samimi!"), nereye = "karalama", yaklasma = 0.38f },
                new Kaza { kimlik = "kapiActi", yazi = new Metin("sv24.kaza.kapiActi", "Kapıyı ardına kadar açtı: misafir yerine komşunun kedisi içeri daldı!"), nereye = "disKapi", yaklasma = 0.45f },
                new Kaza { kimlik = "acikKapi", yazi = new Metin("sv24.kaza.acikKapi", "Anahtar askıda ama kapı açıktı: çocuk misafiri merdivende karşıladı!"), nereye = "disKapi", yaklasma = 0.45f },
            };
            kazalar.AddRange(B3AnahtarKazalari("sv24"));
            b.kazalar = kazalar.ToArray();
        }
    }
}
