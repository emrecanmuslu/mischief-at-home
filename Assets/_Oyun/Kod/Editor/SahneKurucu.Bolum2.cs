using System.Collections.Generic;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bölüm 2 (yeni liste 11–18, Tasarim/Bolum_Yeniden_Tasarim.md §3, 2026-12-14): yeni varlıklar (hediye paketi, boş ayakkabı
    /// kutusu, kargo kutusu, taşınabilir kedi kabı, kapı önü yeri), T1 teması ve iki yeni seviye: Yn12 Hediye Avı (sakla-ara) ve
    /// Yn13 Aralık Kapı (hayvanı besle → yolu kessin). Öbür Bölüm 2 seviyeleri kendi dosyalarında yeni yerleşimle kurulur
    /// (Sv10, Sv18, Sv13, Seviye09, Seviye08, Sv21).
    /// </summary>
    public static partial class SahneKurucu
    {
        /// T1: krem duvar, bej yan, bal rengi zemin, mavi halı.
        static RenkTemasi T1 => Tema(new Color(0.93f, 0.87f, 0.77f), new Color(0.88f, 0.80f, 0.68f), new Color(0.80f, 0.62f, 0.40f), new Color(0.42f, 0.56f, 0.70f));

        static void Bolum2Prefablari()
        {
            HediyeKutusuKur(); BosKutuKur(); KargoPaketiKur(); KediKabiTasinirKur(); KapiOnuKur();
        }

        static readonly Color B2kKarton = new(0.70f, 0.53f, 0.36f), B2kBant = new(0.78f, 0.66f, 0.46f);

        /// Küçük tahta oyuncak (paketlerin içinden çıkan): kırmızı gövdeli, krem tavanlı tren vagonu, dört koyu teker. Süs.
        static Transform B2kOyuncak(Transform ust, Vector3 yer, Color govde)
        {
            var o = Bos("Oyuncak", ust, yer, 0);
            Kutu(o, "Govde", new Vector3(0.11f, 0.05f, 0.07f), 0.3f, KM.Duz, govde, new Vector3(0, 0.04f, 0));
            Kutu(o, "Kabin", new Vector3(0.05f, 0.045f, 0.065f), 0.3f, KM.Duz, new Color(0.94f, 0.88f, 0.74f), new Vector3(-0.02f, 0.085f, 0));
            Kutu(o, "Baca", new Vector3(0.018f, 0.03f, 0.018f), 0.4f, KM.Duz, new Color(0.25f, 0.22f, 0.20f), new Vector3(0.035f, 0.075f, 0));
            foreach (var (x, z) in new[] { (-0.035f, -0.04f), (0.035f, -0.04f), (-0.035f, 0.04f), (0.035f, 0.04f) })
                Kutu(o, "Teker", new Vector3(0.03f, 0.03f, 0.012f), 0.5f, KM.Duz, new Color(0.24f, 0.21f, 0.19f), new Vector3(x, 0.017f, z));
            return o;
        }

        /// Doğum günü hediyesi (26 x 20 x 26 cm, büyük boy): koyu yeşilimsi mavi kâğıt, krem benekler, hardal kurdele çaprazı, üstte
        /// iki halkalı fiyonk. Kapak (üst 5 cm) ayrı parça; PaketAcilir açınca kurdele kopar, kapak takla atıp düşer, içinden tahta tren
        /// çıkar. Kimlik "hediye". Kök tabanın ortası.
        static void HediyeKutusuKur()
        {
            var k = new GameObject("HediyeKutusu").transform;
            Color kagit = new(0.28f, 0.48f, 0.52f), benek = new(0.93f, 0.88f, 0.76f), kurdele = new(0.86f, 0.66f, 0.28f);
            const float w = 0.26f, h = 0.2f, d = 0.26f;
            Kutu(k, "Govde", new Vector3(w, h - 0.04f, d), 0.12f, KM.Duz, kagit, new Vector3(0, (h - 0.04f) / 2, 0), true);
            for (int i = 0; i < 6; i++)
            {
                float x = -0.08f + (i % 3) * 0.08f, y = 0.04f + (i / 3) * 0.07f;
                Kutu(k, "Benek", new Vector3(0.02f, 0.02f, 0.004f), 0.5f, KM.Duz, benek, new Vector3(x + (i / 3) * 0.035f, y, -d / 2 - 0.002f));
                Kutu(k, "Benek", new Vector3(0.004f, 0.02f, 0.02f), 0.5f, KM.Duz, benek, new Vector3(w / 2 + 0.002f, y, x + (i / 3) * 0.035f));
            }
            var serit = new List<GameObject>
            {
                Kutu(k, "KurdeleOn", new Vector3(0.04f, h - 0.04f, 0.006f), 0.2f, KM.Duz, kurdele, new Vector3(0, (h - 0.04f) / 2, -d / 2 - 0.004f)).gameObject,
                Kutu(k, "KurdeleArka", new Vector3(0.04f, h - 0.04f, 0.006f), 0.2f, KM.Duz, kurdele, new Vector3(0, (h - 0.04f) / 2, d / 2 + 0.004f)).gameObject,
                Kutu(k, "KurdeleSag", new Vector3(0.006f, h - 0.04f, 0.04f), 0.2f, KM.Duz, kurdele, new Vector3(w / 2 + 0.004f, (h - 0.04f) / 2, 0)).gameObject,
                Kutu(k, "KurdeleSol", new Vector3(0.006f, h - 0.04f, 0.04f), 0.2f, KM.Duz, kurdele, new Vector3(-w / 2 - 0.004f, (h - 0.04f) / 2, 0)).gameObject,
            };
            var kapak = Bos("Kapak", k, new Vector3(0, h - 0.04f, 0), 0);
            Kutu(kapak, "Ust", new Vector3(w + 0.012f, 0.045f, d + 0.012f), 0.15f, KM.Duz, kagit * 0.95f, new Vector3(0, 0.022f, 0));
            Kutu(kapak, "KurdeleX", new Vector3(w + 0.016f, 0.048f, 0.04f), 0.2f, KM.Duz, kurdele, new Vector3(0, 0.022f, 0));
            Kutu(kapak, "KurdeleZ", new Vector3(0.04f, 0.048f, d + 0.016f), 0.2f, KM.Duz, kurdele, new Vector3(0, 0.022f, 0));
            // fiyonk: iki eğik halka (her biri dört parçalı kemer) ve ortada düğüm
            foreach (int s in new[] { -1, 1 })
                for (int i = 0; i < 4; i++)
                {
                    float a = (i / 3f) * Mathf.PI;
                    var p = new Vector3(s * (0.035f + Mathf.Sin(a) * 0.03f), 0.06f + (1f - Mathf.Cos(a)) * 0.022f, 0);
                    Kutu(kapak, "Fiyonk", new Vector3(0.026f, 0.014f, 0.03f), 0.5f, KM.Duz, kurdele * 1.04f, p).transform.localEulerAngles = new Vector3(0, s * 20f, s * (a * Mathf.Rad2Deg - 90f));
                }
            Kutu(kapak, "Dugum", new Vector3(0.03f, 0.026f, 0.034f), 0.5f, KM.Duz, kurdele * 0.92f, new Vector3(0, 0.055f, 0));
            var oy = B2kOyuncak(k, new Vector3(0, h - 0.07f, 0), new Color(0.74f, 0.27f, 0.22f)); oy.gameObject.SetActive(false);
            Carpisma(k, "Benek", "Kurdele", "Fiyonk", "Dugum", "Oyuncak");
            var e = KucukEsya(k, "hediye", new Vector3(0, h / 2, 0), new Vector3(w, h, d), 0.18f, 0.5f, FizikMalzemesi("Karton", 0.15f, 0.7f), kagit);
            e.tutus = SurukleEsya.TutusTuru.Kucak; e.parcaRengi = kurdele;
            var p2 = k.gameObject.AddComponent<PaketAcilir>(); p2.kapak = kapak; p2.kurdele = serit.ToArray(); p2.icerik = oy.gameObject; p2.kirpintiRengi = kurdele;
            Kaydet(k, "Esya/HediyeKutusu");
        }

        /// Boş ayakkabı kutusu (30 x 12 x 20 cm, krem karton, mavi şerit): kapağı arkadan açık durur; içine oyuncak küp konunca
        /// (KutuDoldur) kapak kapanır, kırmızı kurdele bağlanır, kutu "sahteHediye" olur; çocuğa verilince açılır (içinden küp çıkar).
        static void BosKutuKur()
        {
            var k = new GameObject("BosKutu").transform;
            Color karton = new(0.90f, 0.85f, 0.74f), serit = new(0.40f, 0.52f, 0.66f), kurdeleR = new(0.72f, 0.24f, 0.22f);
            const float w = 0.3f, h = 0.12f, d = 0.2f, t = 0.008f;
            Kutu(k, "Dip", new Vector3(w, t, d), 0.1f, KM.Duz, karton * 0.95f, new Vector3(0, t / 2, 0), true);
            Kutu(k, "On", new Vector3(w, h, t), 0.1f, KM.Duz, karton, new Vector3(0, h / 2, -d / 2 + t / 2), true);
            Kutu(k, "Arka", new Vector3(w, h, t), 0.1f, KM.Duz, karton, new Vector3(0, h / 2, d / 2 - t / 2), true);
            Kutu(k, "Sol", new Vector3(t, h, d - 2 * t), 0.1f, KM.Duz, karton, new Vector3(-w / 2 + t / 2, h / 2, 0), true);
            Kutu(k, "Sag", new Vector3(t, h, d - 2 * t), 0.1f, KM.Duz, karton, new Vector3(w / 2 - t / 2, h / 2, 0), true);
            Kutu(k, "Serit", new Vector3(w + 0.002f, 0.022f, 0.004f), 0.3f, KM.Duz, serit, new Vector3(0, 0.05f, -d / 2 - 0.001f));
            // kapak: arka kenardaki menteşeden geriye açık (yerel x ekseni)
            var kapak = Bos("Kapak", k, new Vector3(0, h, d / 2), 0);
            Kutu(kapak, "KapakUst", new Vector3(w + 0.012f, 0.012f, d + 0.012f), 0.1f, KM.Duz, karton * 1.02f, new Vector3(0, 0.006f, -d / 2));
            Kutu(kapak, "KapakKenar", new Vector3(w + 0.012f, 0.03f, 0.008f), 0.1f, KM.Duz, karton * 0.97f, new Vector3(0, -0.012f, -d - 0.002f));
            Kutu(kapak, "KapakSerit", new Vector3(w + 0.014f, 0.004f, 0.022f), 0.3f, KM.Duz, serit, new Vector3(0, 0.013f, -d / 2));
            // Revize 6: kapak yukarı-arkaya açık durur (eskiden -115°: kutunun arkasından aşağı sarkıp zemine 7 cm giriyordu)
            kapak.localEulerAngles = new Vector3(108f, 0, 0);
            // kurdele (başta gizli): kapağın üstünde çapraz + düğüm
            var kur = Bos("Kurdele", k, new Vector3(0, h + 0.012f, 0), 0);
            Kutu(kur, "X", new Vector3(w + 0.02f, 0.01f, 0.03f), 0.3f, KM.Duz, kurdeleR, Vector3.zero);
            Kutu(kur, "Z", new Vector3(0.03f, 0.01f, d + 0.02f), 0.3f, KM.Duz, kurdeleR, Vector3.zero);
            Kutu(kur, "Dugum", new Vector3(0.05f, 0.03f, 0.04f), 0.5f, KM.Duz, kurdeleR * 0.95f, new Vector3(0, 0.015f, 0));
            foreach (int s in new[] { -1, 1 })
                Kutu(kur, "Halka", new Vector3(0.05f, 0.012f, 0.032f), 0.5f, KM.Duz, kurdeleR, new Vector3(s * 0.04f, 0.022f, 0)).transform.localEulerAngles = new Vector3(0, s * 15f, s * -25f);
            kur.gameObject.SetActive(false);
            // içindeki küp görüntüsü (küp kutuya girince görünür)
            var ic = Kutu(k, "IcKup", new Vector3(0.1f, 0.1f, 0.1f), 0.25f, KM.Duz, new Color(0.85f, 0.55f, 0.30f), new Vector3(0, 0.058f, 0)).gameObject; ic.SetActive(false);
            Carpisma(k, "Serit", "Kapak", "Kurdele", "IcKup");
            var e = KucukEsya(k, "bosKutu", new Vector3(0, h / 2, 0), new Vector3(w, h, d), 0.17f, 0.25f, FizikMalzemesi("Karton", 0.15f, 0.7f), karton);
            e.tutus = SurukleEsya.TutusTuru.Kucak;
            var y = Ekle<Yuva>(k, "IcYeri", new Vector3(0, 0.012f, 0)); y.kimlik = "kutuIci"; y.yaricap = 0.22f; y.kabul = new[] { "kup1", "kup2", "kup" }; y.kalici = true;
            y.isaret = B4Halka(k, new Vector3(0, 0.014f, 0), 0.5f);
            var dl = k.gameObject.AddComponent<KutuDoldur>(); dl.yuva = y; dl.kapak = kapak; dl.kurdele = kur.gameObject; dl.icGorunum = ic;
            var pa = k.gameObject.AddComponent<PaketAcilir>(); pa.kapak = kapak; pa.kurdele = new[] { kur.gameObject }; pa.kirpintiRengi = kurdeleR;
            Kaydet(k, "Esya/BosKutu");
        }

        /// Kargo kutusu (34 x 24 x 26 cm, kahverengi oluklu karton): üstte açık renk koli bandı çaprazı, yanda beyaz adres etiketi ve
        /// kırmızı "kırılır" bardağı işareti. Kapak kanatları ayrı parça; çocuk alınca bant yırtılır, kanat kalkar, içinden tahta tren
        /// çıkar (PaketAcilir). Kimlik "kargo".
        static void KargoPaketiKur()
        {
            var k = new GameObject("KargoPaketi").transform;
            const float w = 0.34f, h = 0.24f, d = 0.26f;
            Kutu(k, "Govde", new Vector3(w, h - 0.02f, d), 0.06f, KM.Duz, B2kKarton, new Vector3(0, (h - 0.02f) / 2, 0), true);
            Kutu(k, "Etiket", new Vector3(0.12f, 0.08f, 0.004f), 0.2f, KM.Duz, new Color(0.95f, 0.93f, 0.88f), new Vector3(0.06f, 0.12f, -d / 2 - 0.002f));
            for (int i = 0; i < 3; i++)
                Kutu(k, "Yazi", new Vector3(0.08f - i * 0.015f, 0.008f, 0.003f), 0.3f, KM.Duz, new Color(0.30f, 0.28f, 0.27f), new Vector3(0.055f, 0.14f - i * 0.018f, -d / 2 - 0.004f));
            Kutu(k, "Isaret", new Vector3(0.025f, 0.035f, 0.003f), 0.3f, KM.Duz, new Color(0.66f, 0.24f, 0.20f), new Vector3(-0.1f, 0.13f, -d / 2 - 0.002f));
            var bant = new List<GameObject>
            {
                Kutu(k, "BantOn", new Vector3(0.05f, 0.06f, 0.004f), 0.2f, KM.Duz, B2kBant, new Vector3(0, h - 0.05f, -d / 2 - 0.003f)).gameObject,
                Kutu(k, "BantArka", new Vector3(0.05f, 0.06f, 0.004f), 0.2f, KM.Duz, B2kBant, new Vector3(0, h - 0.05f, d / 2 + 0.003f)).gameObject,
            };
            var kapak = Bos("Kapak", k, new Vector3(0, h - 0.02f, 0), 0);
            Kutu(kapak, "KanatSol", new Vector3(w / 2 - 0.004f, 0.02f, d), 0.06f, KM.Duz, B2kKarton * 1.04f, new Vector3(-w / 4, 0.01f, 0));
            Kutu(kapak, "KanatSag", new Vector3(w / 2 - 0.004f, 0.02f, d), 0.06f, KM.Duz, B2kKarton * 1.04f, new Vector3(w / 4, 0.01f, 0));
            bant.Add(Kutu(k, "BantUst", new Vector3(0.05f, 0.004f, d + 0.004f), 0.2f, KM.Duz, B2kBant, new Vector3(0, h + 0.002f, 0)).gameObject);
            var oy = B2kOyuncak(k, new Vector3(0, h - 0.07f, 0), new Color(0.36f, 0.52f, 0.40f)); oy.gameObject.SetActive(false);
            Carpisma(k, "Etiket", "Yazi", "Isaret", "Bant", "Oyuncak");
            var e = KucukEsya(k, "kargo", new Vector3(0, h / 2, 0), new Vector3(w, h, d), 0.2f, 0.7f, FizikMalzemesi("Karton", 0.15f, 0.7f), B2kKarton);
            e.tutus = SurukleEsya.TutusTuru.Kucak; e.parcaRengi = B2kKarton;
            var pa = k.gameObject.AddComponent<PaketAcilir>(); pa.kapak = kapak; pa.kurdele = bant.ToArray(); pa.icerik = oy.gameObject; pa.kirpintiRengi = B2kBant;
            Kaydet(k, "Esya/KargoPaketi");
        }

        /// Taşınabilir kedi mama kabı (B4_KediKabi'nin eşi, sistem 9): seramik kap, içinde başta gizli mama taneleri; kabın içi nokta
        /// yuva "kediKabiYeri" (yalnız mama paketi). KediKabi: mama dökülünce kedi gelip yer; kap "kapiOnu" yuvasındaysa yolu keser.
        /// Kimlik "kediKabi".
        static void KediKabiTasinirKur()
        {
            var k = new GameObject("KediKabiTasinir").transform;
            Color kap = new(0.70f, 0.40f, 0.34f), tane = new(0.60f, 0.40f, 0.24f);
            BhcCanak(k, "Kap", new[] { new Vector2(0, 0), new Vector2(0.075f, 0), new Vector2(0.095f, 0.05f), new Vector2(0.088f, 0.054f), new Vector2(0.072f, 0.018f), new Vector2(0, 0.018f) }, kap, Vector3.zero);
            Kutu(k, "Serit", new Vector3(0.04f, 0.012f, 0.004f), 0.4f, KM.Duz, new Color(0.95f, 0.88f, 0.74f), new Vector3(0, 0.03f, -0.088f), false)
                .transform.localEulerAngles = new Vector3(-20f, 0, 0);
            var mama = Bos("Mama", k, Vector3.zero, 0);
            for (int i = 0; i < 9; i++)
                Kutu(mama, "Tane" + i, new Vector3(0.022f, 0.016f, 0.02f), 0.5f, KM.Duz, tane * (0.92f + (i % 3) * 0.05f),
                    new Vector3(Mathf.Cos(i * 2.3f) * 0.045f, 0.028f + (i % 2) * 0.008f, Mathf.Sin(i * 1.7f) * 0.045f), false);
            mama.gameObject.SetActive(false);
            var e = KucukEsya(k, "kediKabi", new Vector3(0, 0.027f, 0), new Vector3(0.19f, 0.054f, 0.19f), 0.15f, 0.4f, FizikMalzemesi("Seramik", 0.08f, 0.6f), kap);
            e.tutus = SurukleEsya.TutusTuru.Kucak;
            var y = Ekle<Yuva>(k, "UstYeri", new Vector3(0, 0.06f, 0)); y.kimlik = "kediKabiYeri"; y.yaricap = 0.3f; y.kalici = true; y.kabul = new[] { "mama" };
            var kk = k.gameObject.AddComponent<KediKabi>(); kk.yuva = y; kk.mama = mama.gameObject; kk.taneRengi = tane;
            Kaydet(k, "Esya/KediKabiTasinir");
        }

        /// Kapı önü yeri (yerde nokta yuva "kapiOnu", yalnız kedi kabı): ipucu işareti sarı halka.
        static void KapiOnuKur()
        {
            var k = new GameObject("KapiOnu").transform;
            var y = k.gameObject.AddComponent<Yuva>(); y.kimlik = "kapiOnu"; y.yaricap = 0.6f; y.kabul = new[] { "kediKabi" }; // yarıçap 2026-12-16: 0,4 tutturması zordu
            y.isaret = B4Halka(k, new Vector3(0, 0.012f, 0), 0.9f);
            Kaydet(k, "Esya/KapiOnu");
        }

        // ================================================================== Seviye 12: Hediye Avı (yeni)
        /// Seviye 12 (Çocuk odası B · L: sağ arkada gardırop çıkıntısı · T5). Çocuk masadaki doğum günü hediyesini erken açacak
        /// (masaya gider, kucaklar, kurdeleyi çeker). Aha (sistem 7 sakla-ara): hediyeyi saklarsan çocuk sırayla arar: yatağın altı →
        /// oyuncak sepeti → kedi kulesinin tepesi (balonda yerin simgesi). Aklına gelmeyen yere sakla: kirli çamaşır sepeti ya da çocuk
        /// kilitli dolap (kapağı kapat). Gizli: boş ayakkabı kutusuna küpü koy (paketlenir), "hediyeyi" ona ver → açar, küp çıkar, güler.
        /// Yanlış: hediyeyi çocuğa vermek; aranan yerlerden birine ya da açıkta bırakmak (bulur; kule tepesindeyse tabureyle tırmanır).
        static void Yn12Hediye(BolumVerisi b)
        {
            var fiyonk = Sprite_("Simgeler/fiyonk") ?? Sprite_("Simgeler/kalp");
            var yatakS = Sprite_("Simgeler/b5Yatak") ?? fiyonk; var sandikS = Sprite_("Simgeler/sandik") ?? fiyonk; var kediS = Sprite_("Simgeler/kedi") ?? fiyonk;
            Color renk = new(0.86f, 0.62f, 0.30f), araRenk = new(0.48f, 0.58f, 0.72f);
            b.tur = BolumTuru.Zincirleme; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("yn12.gorev", "Doğum günü hediyesi masada: çocuk erkenden açacak!");
            b.gorevSimge = fiyonk;
            b.bitisYazisi = new Metin("yn12.bitis", "Hediye saklandı: sürpriz doğum gününe kaldı!");
            b.oda = Prefab("Oda/CocukOdasi");
            b.kameraYeri = new Vector3(-1.8f, 2.45f, -1.8f); b.kameraAdi = new Metin("kam.cocukOdasi", "ÇOCUK ODASI · KAM 2"); b.odaSiniri = CocukOdasiSiniri;
            b.cocukElinde = null; b.odaDurumu = null;
            b.tema = T5;
            b.yerlesimler = new[]
            {
                // L: sağ arka köşe gardırop çıkıntısı (iki bölme)
                Bolme(new Vector3(0.8f, 0, 0.8f), new Vector3(2f, 0, 0.8f)),
                Bolme(new Vector3(0.8f, 0, 0.8f), new Vector3(0.8f, 0, 2f)),
                // yatak sol duvarda; çalışma masası pencerenin altında, hediye masada
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = new Vector3(-1.38f, 0, 0.75f) },
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(-0.15f, 0, 1.6f) },
                new Yerlesim { prefab = Prefab("Esya/HediyeKutusu"), konum = new Vector3(0.05f, 0.72f, 1.55f), aci = 10 },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(-0.33f, 0.72f, 1.75f) }, // masa kenarından taşıp devrilmesin (2026-12-15)
                // çıkıntının dibinde kirli çamaşır sepeti (saklanma yeri 1)
                new Yerlesim { prefab = Prefab("Mobilya/CamasirSepeti"), konum = new Vector3(0.55f, 0, 1.5f) },
                // kedi kulesi çıkıntının önünde (arama yeri 3: tepesi)
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(1.4f, 0, 0.42f) },
                // sağ duvarda çocuk kilitli dolap (saklanma yeri 2) ve üstünde raf
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(1.77f, 0, -0.55f), aci = 90 }, // mobil test 3: kapı pervazından uzak
                new Yerlesim { prefab = Prefab("Mobilya/Raf"), konum = new Vector3(1.85f, 1.4f, -0.55f) },
                // halının üstünde oyuncak sepeti (arama yeri 2), küpler; yatağın ayakucunda boş ayakkabı kutusu; köşede tabure
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(0.1f, 0.002f, -0.2f) },
                new Yerlesim { prefab = Prefab("Mobilya/B5_OyuncakSepeti"), konum = new Vector3(0.2f, 0, -0.05f), aci = -10 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.12f, 0.11f, -0.05f), aci = 15 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup2", konum = new Vector3(0.65f, 0.09f, -0.75f), aci = 35, renk = new Color(0.30f, 0.62f, 0.56f, 1f) },
                new Yerlesim { prefab = Prefab("Esya/BosKutu"), konum = new Vector3(-0.75f, 0, -0.75f), aci = 20 },
                new Yerlesim { prefab = Prefab("Esya/MtfTabure"), konum = new Vector3(-1.45f, 0, -1.25f), aci = 25 },
            };
            b.cocukYeri = new Vector3(0.85f, 0, -1.35f); b.cocukAci = 335f;
            b.ilkDurum = "hediye";

            var sahte = MtfG("sahteHediye", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("yn12.bitis.sahte", "Paketten küp çıktı: kahkahayı bastı, asıl hediye sürpriz kaldı!");
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "hediye", niyetSimge = fiyonk, niyetRenk = renk, hedef = "hediye", yaklasma = 0.5f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "acti",
                    gecisler = new[]
                    {
                        MtfG("hediye", "cocuk", Sonuc.Kaza, kaza: "verdin", hemen: true),
                        sahte,
                        // hediye başka bir yere kondu (nereye olursa): çocuk aramaya başlar
                        new Gecis { olay = OlayTuru.Konuldu, esya = "hediye", sonuc = Sonuc.SonrakiDurum, sonraki = "ara" },
                    },
                    istek = new[] { "hediye" },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("hediye", "sepet", new Metin("yn12.ipucu.sakla", "Hediyeyi aklına gelmeyecek bir yere sakla: kirli çamaşır sepeti ya da kilitli dolap.")),
                    },
                },
                new Durum
                {
                    planYazisi = new Metin("yn12.plan.ara", "Hediye kayboldu: her yeri arayacak!"),
                    kimlik = "ara", niyetSimge = fiyonk, niyetRenk = araRenk, hizCarpani = 1.05f,
                    arama = new[]
                    {
                        new AramaAdim("yatakKenari", yatakS, "Ara", 1.05f, 0.85f),
                        new AramaAdim("oyuncakSepeti", sandikS, "Ara", 0.5f, 0.55f),
                        new AramaAdim("kuleAlti", kediS, "Uzan", 0.5f, 0.55f),
                    },
                    aranan = "hediye", saklanma = new[] { "sepet", "dolapKapali" },
                    bulunca = "buldu", buluncaYuksek = "kule",
                    bitis = new Metin("yn12.bitis.saklandi", "Aradı, taradı, bulamadı: hediye doğum gününe kadar sürpriz!"),
                    gecisler = new[] { MtfG("hediye", "cocuk", Sonuc.Kaza, kaza: "verdin", hemen: true), sahte },
                    istek = new[] { "hediye" },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("hediye", "sepet", new Metin("yn12.ipucu.sepet", "Bakmadığı yere sakla: çamaşır sepetinin içi ya da dolabın içi (kapağı kapat).")),
                    },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "acti", yazi = new Metin("yn12.kaza.acti", "Kurdeleyi çekti, kâğıdı yırttı: doğum günü daha gelmeden sürpriz bitti!"), nereye = "hediye", yaklasma = 0.45f, tetik = "hediye" },
                new Kaza { kimlik = "verdin", yazi = new Metin("yn12.kaza.verdin", "Hediyeyi eline verdin: teşekkür bile etmeden açtı!"), nereye = "hediye", yaklasma = 0.4f, tetik = "hediye" },
                new Kaza { kimlik = "buldu", yazi = new Metin("yn12.kaza.buldu", "Buldum! Hediyeyi saklandığı yerden kaptı, kurdeleyi çekti: sürpriz bitti!"), nereye = "hediye", yaklasma = 0.45f, tetik = "hediye" },
                new Kaza { kimlik = "kule", yazi = new Metin("yn12.kaza.kule", "Kulenin tepesinde gördü: tabureyi çekti, tırmandı, kaptı, açtı!"), nereye = "hediye", yaklasma = 0.6f, tasi = "tabure", tetik = "hediye" },
            };
        }

        // ================================================================== Seviye 13: Aralık Kapı (yeni)
        /// Seviye 13 (Koridor B · L: sağ önde kapalı köşe · T3). Dış kapı aralık kalmış, paspasın yanında kargo kutusu. Çocuk sokağa
        /// çıkacak: kapıya yürür, kolu tutar, kapıyı ardına kadar açar. Aha (sistem 9 hayvanı besle → yolu kessin): ayakkabılıktaki mama
        /// paketini kedinin boş kabına koy (mama dökülür, kedi gelip yer), kabı kapının önündeki yere çek → kedi yolun ortasında yer,
        /// çocuk durup çömelir, kediyi sever; annesi kapıyı kapatır. Gizli: kargo kutusunu çocuğa ver → oturup paketi açar.
        /// Yanlış: anahtarı vermek (kapıyı kendisi açar), mama paketini vermek (koridora mama yağar).
        static void Yn13Kapi(BolumVerisi b)
        {
            var kapiS = Sprite_("Simgeler/kapi") ?? Sprite_("Simgeler/kalp"); var kediS = Sprite_("Simgeler/kedi") ?? kapiS;
            Color renk = new(0.42f, 0.56f, 0.66f), kalp = new(0.90f, 0.48f, 0.55f);
            b.tur = BolumTuru.Sirali; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("yn13.gorev", "Dış kapı aralık kalmış: çocuk sokağa çıkacak!");
            b.gorevSimge = kapiS;
            b.bitisYazisi = new Metin("yn13.bitis", "Kedi yolu kesti, çocuk kediyi sevdi, kapı kapandı!");
            B3Koridor(b);
            b.cocukElinde = null; b.odaDurumu = "kapiAralik";
            b.tema = T3;
            b.yerlesimler = new[]
            {
                // L: sağ ön köşe kapalı (iki bölme)
                Bolme(new Vector3(0.5f, 0, -2.8f), new Vector3(0.5f, 0, -0.8f)),
                Bolme(new Vector3(0.5f, 0, -0.8f), new Vector3(1.2f, 0, -0.8f)),
                // sağ duvarda ayakkabılık (üstünde mama paketi ve anahtar) ve portmanto
                new Yerlesim { prefab = Prefab("Mobilya/KrdAyakkabilik"), konum = new Vector3(1.0f, 0, 1.0f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/B4_MamaPaketi"), konum = new Vector3(1.0f, 0.55f, 0.85f), aci = 35 }, // etiketi kameraya baksın
                new Yerlesim { prefab = Prefab("Esya/Anahtar"), konum = new Vector3(1.0f, 0.55f, 1.2f), aci = 30 },
                new Yerlesim { prefab = Prefab("Mobilya/KrdPortmanto"), konum = new Vector3(1.2f, 0, -0.15f), aci = 90 },
                // kedi sol arkada oturuyor, boş kabı yanında; kapının önünde kabın yeri; kargo kutusu kapının yanında
                new Yerlesim { prefab = Prefab("Karakter/Kedi"), konum = new Vector3(-0.85f, 0.01f, 0.75f), aci = 120, durum = "oturuyor" },
                new Yerlesim { prefab = Prefab("Esya/KediKabiTasinir"), konum = new Vector3(-0.85f, 0, 1.3f) },
                new Yerlesim { prefab = Prefab("Esya/KapiOnu"), konum = new Vector3(0.1f, 0, 1.7f) },
                new Yerlesim { prefab = Prefab("Esya/KargoPaketi"), konum = new Vector3(0.68f, 0.01f, 2.38f), aci = -8 },
                new Yerlesim { prefab = Prefab("Mobilya/KucukTablo"), konum = new Vector3(-0.85f, 1.5f, 2.77f) },
            };
            b.cocukYeri = new Vector3(-0.35f, 0, -2.1f); b.cocukAci = 10f;
            b.ilkDurum = "kapi";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kapi", niyetSimge = kapiS, niyetRenk = renk, hedef = "disKapi", yaklasma = 0.45f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "sokak",
                    gecisler = new[]
                    {
                        B3Dokun("kediKabi", "yolKesti", Sonuc.SonrakiDurum, sonraki: "sev"),
                        B3Ver("kargo", Sonuc.Basari, gizli: true, alir: true).BitisIle("yn13.bitis.kargo", "Kargo kutusu açıldı: içinden tren çıktı, sokak unutuldu!"),
                        B3Ver("anahtar", Sonuc.Kaza, kaza: "anahtar"),
                        B3Ver("mama", Sonuc.Kaza, kaza: "mama"),
                    },
                    istek = new[] { "kedi", "kargo" },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("mama", "kediKabiYeri", new Metin("yn13.ipucu.mama", "Ayakkabılıktaki mama paketini kedinin kabına koy.")),
                        new IpucuAdim("kediKabi", "kapiOnu", new Metin("yn13.ipucu.kap", "Kabı kapının önündeki yere çek: kedi yolun ortasında yesin.")),
                    },
                },
                new Durum
                {
                    planYazisi = new Metin("yn13.plan.sev", "Kedi yolun ortasında yemek yiyor: çocuk onu sevmeye gidiyor!"),
                    kimlik = "sev", niyetSimge = kediS, niyetRenk = kalp, hedef = "kedi", yaklasma = 0.5f, hizCarpani = 0.9f,
                    varinca = Varis.Basari, varisHareketi = "Sev", gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "sokak", yazi = new Metin("yn13.kaza.sokak", "Kolu çekti, kapı ardına kadar açıldı: merdivenlerden aşağı, sokağa!"), nereye = "disKapi", yaklasma = 0.45f, tetik = "kapiKanadi" },
                new Kaza { kimlik = "anahtar", yazi = new Metin("yn13.kaza.anahtar", "Anahtarı verdin: kapıyı kendisi açtı, el sallayıp sokağa çıktı!"), nereye = "disKapi", yaklasma = 0.45f, alip = "anahtar", tetik = "kapiKanadi" },
                new Kaza { kimlik = "mama", yazi = new Metin("yn13.kaza.mama", "Mama paketini salladı: koridora mama yağdı, kedi de kapıdan fırladı!"), kirilan = "mama", yaklasma = 0.4f, tetik = "kapiKanadi" },
            };
        }
    }
}
