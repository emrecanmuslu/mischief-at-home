using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Banyo (3 x 3 m, tavan 2,6 m) ve Seviye 6: "Babanın tıraş köpüğü" (tasarım: Tasarim/Seviyeler/Seviye06_Banyo.md).
    /// Kamera tavan köşesinde (-1,3; 2,4; -1,3); duvar öğeleri yalnız görünen sağ (+x) ve arka (+z) duvarda.
    /// Ölçüler gerçek dünyadan; taşınan eşyalar büyük boy gerçek karşılığında. Yeni çalışma bileşenleri:
    /// BaloncukSisesi (şişe + çubuk birleştirme, üfleme) ve KopukPatlamasi (kazada köpük saçılması).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Vector4 BnySinir = new(-1.5f, 1.5f, -1.5f, 1.5f);
        static readonly Color BnyBeyaz = new(0.96f, 0.96f, 0.93f), BnyMetal = new(0.78f, 0.80f, 0.84f), BnyAdacayi = new(0.55f, 0.70f, 0.62f);
        static readonly Color BnyKopukMavi = new(0.30f, 0.46f, 0.72f), BnyBaloncukMor = new(0.66f, 0.52f, 0.86f), BnyTuruncu = new(0.95f, 0.58f, 0.30f);
        static readonly Color BnySari = new(1f, 0.84f, 0.42f), BnyBordur = new(0.37f, 0.58f, 0.56f), BnyAyna = new(0.82f, 0.90f, 0.94f);

        /// Banyo odası ve banyo eşyaları (prefablar). İçerik kurulurken ortak prefablardan sonra çağrılır.
        static void BanyoPrefablari()
        {
            BnySimgeler();
            BnyOdaKur(); BnyLavaboKur(); BnyAynaDolabiKur(); BnyKuvetKur(); BnyKlozetKur(); BnySepetKur(); BnyHavluKur(); BnyRafKur();
            BnyIsikDugmesiKur(); BnyKopukKur(); BnySiseKur(); BnyCubukKur(); BnyPaspasKur(); BnyTabureKur(); BnyOrdekKur(); BnySabunKur(); BnyRuloKur();
        }

        /// Balon simgeleri (Araclar/Arayuz/banyo_simge.py üretir): sprite olarak içe alınır.
        static void BnySimgeler()
        {
            foreach (var ad in new[] { "kopuk", "baloncuk", "tabure" }) // tabure: Araclar/Arayuz/ayar_simge.py
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                AssetDatabase.ImportAsset(yol);
                if (AssetImporter.GetAtPath(yol) is TextureImporter ti && ti.textureType != TextureImporterType.Sprite) SpriteAyarlaYol(yol);
            }
        }

        static Kutu3B BnyKati(Kutu3B k) { k.carpisma = true; k.Kur(); return k; }

        // ---------------- oda ----------------
        /// Banyo: 3 x 3 m, tavan 2,6 m. Zemin 50 cm karo; görünen iki duvarın alt 1,2 m'si fayans (bordürlü).
        /// Kapı sağ duvarın ön ucunda, buzlu küçük pencere arka duvarda küvetin üstünde.
        static void BnyOdaKur()
        {
            Color zemin = new(0.80f, 0.83f, 0.80f), derz = new(0.69f, 0.72f, 0.69f), duvarA = new(0.88f, 0.90f, 0.85f), duvarB = new(0.83f, 0.87f, 0.82f);
            Color karo = new(0.74f, 0.86f, 0.86f), karoDerz = new(0.63f, 0.76f, 0.77f);
            var oda = new GameObject("Banyo").transform;
            Kutu(oda, "Zemin", new Vector3(3, 0.3f, 3), 0.02f, Kutu3B.Malzeme.Duz, zemin, new Vector3(0, -0.15f, 0), true);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, 2.6f, 3.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(1.65f, 1.3f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(3f, 2.6f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(0f, 1.3f, 1.65f), true);
            Kutu(oda, "DuvarSol", new Vector3(0.3f, 2.6f, 3.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(-1.65f, 1.3f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(3f, 2.6f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(0f, 1.3f, -1.65f), false);
            Kutu(oda, "Tavan", new Vector3(3.6f, 0.2f, 3.6f), 0.02f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.96f, 0.92f), new Vector3(0f, 2.7f, 0f), false);
            // zemin karoları (50 cm): ince derz çizgileri (çarpışmasız)
            for (int i = 1; i < 6; i++)
            {
                float p = -1.5f + i * 0.5f;
                Kutu(oda, "Derz", new Vector3(0.012f, 0.004f, 3f), 0f, Kutu3B.Malzeme.Duz, derz, new Vector3(p, 0.002f, 0), false);
                Kutu(oda, "Derz", new Vector3(3f, 0.004f, 0.012f), 0f, Kutu3B.Malzeme.Duz, derz, new Vector3(0, 0.002f, p), false);
            }
            // fayans: görünen iki duvarın alt 1,2 m'si, üstünde çamgöbeği bordür
            Kutu(oda, "KaroArka", new Vector3(3f, 1.2f, 0.02f), 0.05f, Kutu3B.Malzeme.Plastik, karo, new Vector3(0, 0.6f, 1.49f), false);
            Kutu(oda, "KaroSag", new Vector3(0.02f, 1.2f, 3f), 0.05f, Kutu3B.Malzeme.Plastik, karo, new Vector3(1.49f, 0.6f, 0), false);
            Kutu(oda, "BordurArka", new Vector3(3f, 0.05f, 0.035f), 0.3f, Kutu3B.Malzeme.Plastik, BnyBordur, new Vector3(0, 1.225f, 1.4825f), false);
            Kutu(oda, "BordurSag", new Vector3(0.035f, 0.05f, 3f), 0.3f, Kutu3B.Malzeme.Plastik, BnyBordur, new Vector3(1.4825f, 1.225f, 0), false);
            foreach (float y in new[] { 0.3f, 0.6f, 0.9f })
            {
                Kutu(oda, "FDerz", new Vector3(3f, 0.01f, 0.004f), 0f, Kutu3B.Malzeme.Duz, karoDerz, new Vector3(0, y, 1.478f), false);
                Kutu(oda, "FDerz", new Vector3(0.004f, 0.01f, 3f), 0f, Kutu3B.Malzeme.Duz, karoDerz, new Vector3(1.478f, y, 0), false);
            }
            for (int i = 1; i < 6; i++)
            {
                float p = -1.5f + i * 0.5f;
                Kutu(oda, "FDerz", new Vector3(0.01f, 1.2f, 0.004f), 0f, Kutu3B.Malzeme.Duz, karoDerz, new Vector3(p, 0.6f, 1.478f), false);
                Kutu(oda, "FDerz", new Vector3(0.004f, 1.2f, 0.01f), 0f, Kutu3B.Malzeme.Duz, karoDerz, new Vector3(1.478f, 0.6f, p), false);
            }
            // kapı (sağ duvar, ön uç): kasa + kanat + kol
            Kutu(oda, "KapiKasa", new Vector3(0.04f, 2.08f, 0.94f), 0.1f, Kutu3B.Malzeme.Duz, new Color(0.86f, 0.84f, 0.78f), new Vector3(1.485f, 1.04f, -0.85f), false);
            Kutu(oda, "Kapi", new Vector3(0.06f, 2.0f, 0.82f), 0.05f, Kutu3B.Malzeme.Duz, new Color(0.95f, 0.93f, 0.88f), new Vector3(1.46f, 1.0f, -0.85f), false);
            Kutu(oda, "KapiKolu", new Vector3(0.07f, 0.05f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(1.41f, 1.0f, -0.52f), false);
            // buzlu pencere (arka duvar, küvetin üstünde; çocuk yetişemez, süs)
            Kutu(oda, "PencereCerceve", new Vector3(0.6f, 0.55f, 0.04f), 0.1f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(1.05f, 1.85f, 1.49f), false);
            Kutu(oda, "PencereCam", new Vector3(0.5f, 0.45f, 0.05f), 0.08f, Kutu3B.Malzeme.Plastik, new Color(0.86f, 0.93f, 0.96f), new Vector3(1.05f, 1.85f, 1.475f), false);
            Kutu(oda, "PencereKayit", new Vector3(0.03f, 0.45f, 0.03f), 0.2f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(1.05f, 1.85f, 1.455f), false);
            // tavan lambası (süs)
            Kutu(oda, "TavanLamba", new Vector3(0.32f, 0.07f, 0.32f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.96f, 0.84f), new Vector3(0f, 2.565f, 0.1f), false);
            Carpisma(oda, "Derz", "FDerz", "Pencere", "TavanLamba", "KapiKolu");
            var yer = Ekle<Yuva>(oda, "Yer", Vector3.zero); yer.kimlik = "yer"; yer.serbest = true; yer.alan = new Vector2(1.5f, 1.5f);
            Kaydet(oda, "Oda/Banyo");
        }

        /// Menteşeli dolap kapağı (KapakliDolap kalıbı): kapanınca içindekiler için "Konuldu eşya → kapaliYer" yayınlanır.
        /// Menteşe kameranın tarafındaysa Acilir açılırken karşı kenara alır (kapak içeriyi örtmez).
        static Acilir BnyKapak(Transform k, float w, float h, float d, float alt, Color renk, string kimlik, string kapaliYer,
                               string icKimlik, float icY, Vector2 icAlan, Vector3 icMerkez, Vector3 icBoyut)
        {
            var a = k.gameObject.AddComponent<Acilir>(); a.kimlik = kimlik; a.tur = Acilir.Tur.Kapak;
            float kh = h - alt - 0.01f;
            var m = new GameObject("Mentese").transform; m.SetParent(k, false); m.localPosition = new Vector3(-w / 2 + 0.01f, alt, -d / 2 - 0.012f);
            BnyKati(Kutu(m, "Kapak", new Vector3(w - 0.03f, kh, 0.022f), 0.1f, Kutu3B.Malzeme.Duz, renk, new Vector3(w / 2 - 0.01f, kh / 2, 0), true));
            Kutu(m, "Kulp", new Vector3(0.025f, Mathf.Min(0.1f, kh * 0.3f), 0.025f), 0.5f, Kutu3B.Malzeme.Plastik, Kulp, new Vector3(w - 0.07f, kh * 0.55f, -0.024f), false);
            a.parca = m; a.acikDonus = new Vector3(0, 110f, 0);
            a.icMerkez = icMerkez; a.icBoyut = icBoyut; a.kapaliYer = kapaliYer;
            var ic = Ekle<Yuva>(k, "IcYeri", new Vector3(0, icY, -0.02f)); ic.kimlik = icKimlik; ic.serbest = true; ic.alan = icAlan;
            a.icYuva = ic;
            return a;
        }

        // ---------------- mobilya ----------------
        /// Lavabo dolabı (70 x 82 x 46 cm, adaçayı yeşili) + tezgâh üstünde çanak lavabo ve musluk.
        /// Kapağında çocuk kilidi YOK (köpük buraya konarsa çocuk açar). Tezgâhta "kopukYeri": köpüğün durduğu nokta yuva
        /// (köpük kaldırılınca baloncuk şişesi "yerine" buraya konur). Önü -z.
        static void BnyLavaboKur()
        {
            const float w = 0.7f, h = 0.82f, d = 0.46f;
            var k = new GameObject("Lavabo").transform;
            Govde(k, w, h, d, BnyAdacayi);
            Carpisma(k);
            // çanak lavabo (tezgâh üstü), içi açık gri; musluk arkada
            BnyKati(Kutu(k, "Canak", new Vector3(0.4f, 0.13f, 0.32f), 0.45f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(-0.1f, h + 0.065f, 0.0f), true));
            Kutu(k, "CanakIc", new Vector3(0.3f, 0.008f, 0.22f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.80f, 0.86f, 0.88f), new Vector3(-0.1f, h + 0.131f, 0.0f), false);
            BnyKati(Kutu(k, "MuslukAyak", new Vector3(0.035f, 0.12f, 0.035f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(-0.1f, h + 0.06f, 0.19f), false));
            Kutu(k, "MuslukAgiz", new Vector3(0.028f, 0.028f, 0.11f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(-0.1f, h + 0.115f, 0.145f), false);
            Kutu(k, "MuslukKol", new Vector3(0.07f, 0.018f, 0.022f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(-0.1f, h + 0.135f, 0.2f), false);
            // dolap kapağı (çocuk kilidi yok); iç hacim tabandan 0,72 m'ye: tezgâh üstündeki eşyalar "içeride" sayılmaz
            BnyKapak(k, w, h, d, 0.06f, BnyAdacayi * 1.05f, "lavaboDolabi", "lavaboKapali", "lavaboIci", 0.06f, new Vector2(0.28f, 0.17f),
                     new Vector3(0, 0.39f, 0), new Vector3(w - 0.06f, 0.66f, d - 0.04f));
            // köpüğün yeri (tezgâhın sağ önü): nokta yuva; yalnız köpük ve baloncuk şişesi oturur
            var ky = Ekle<Yuva>(k, "KopukYeri", new Vector3(0.21f, h, -0.08f));
            ky.kimlik = "kopukYeri"; ky.yaricap = 0.13f; ky.kabul = new[] { "kopuk", "sise", "baloncuk" };
            ky.isaret = Kutu(ky.transform, "Isaret", new Vector3(0.14f, 0.006f, 0.14f), 0.5f, Kutu3B.Malzeme.Plastik, BnySari, new Vector3(0, 0.003f, 0), false).transform;
            Kaydet(k, "Mobilya/Lavabo");
        }

        /// Aynalı ilaç dolabı (56 x 60 x 16 cm), lavabonun üstünde, duvarda; altı 1,25 m (çocuk uzanınca ~1,25 m: içi 1,31 m'de, yetişemez).
        /// Babanın dolabı: baloncuk şişesi burada (çocuk döküyor diye yukarıda duruyor); köpük için doğru yer. Kapağı ayna.
        /// Açılınca kamera yaklaşır (Yakindan). Kök dolabın altı, arkası +z (duvar).
        static void BnyAynaDolabiKur()
        {
            const float w = 0.56f, h = 0.6f, d = 0.16f;
            var k = new GameObject("AynaDolabi").transform;
            Govde(k, w, h, d, new Color(0.93f, 0.92f, 0.88f), 0.33f);
            // üst rafta babanın süs eşyaları (krem kavanozu, tıraş fırçası, diş fırçası bardağı): sabit, çarpışmalı
            Kutu(k, "Krem", new Vector3(0.07f, 0.06f, 0.07f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.86f, 0.70f), new Vector3(0.15f, 0.3675f, 0f), false);
            Kutu(k, "FircaSap", new Vector3(0.03f, 0.07f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.62f, 0.45f, 0.32f), new Vector3(0.04f, 0.3725f, 0f), false);
            Kutu(k, "FircaKil", new Vector3(0.04f, 0.04f, 0.04f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.90f, 0.86f, 0.78f), new Vector3(0.04f, 0.4275f, 0f), false);
            Kutu(k, "Bardak", new Vector3(0.06f, 0.09f, 0.06f), 0.35f, Kutu3B.Malzeme.Plastik, new Color(0.55f, 0.75f, 0.70f), new Vector3(-0.14f, 0.3825f, 0f), false);
            Kutu(k, "DisFircasi", new Vector3(0.012f, 0.12f, 0.012f), 0.4f, Kutu3B.Malzeme.Plastik, BnyTuruncu, new Vector3(-0.13f, 0.44f, 0f), false);
            Carpisma(k, "DisFircasi", "FircaKil"); // gövde + süsler (kapak sonra kendi çarpıştırıcısıyla eklenir)
            // ayna kapak: beyaz çerçeve, içinde ayna, küçük tutamak
            var a = BnyKapak(k, w, h, d, 0.005f, new Color(0.95f, 0.95f, 0.92f), "aynaDolabi", "aynaKapali", "aynaIci", 0.06f, new Vector2(0.22f, 0.05f),
                             new Vector3(0, h / 2, 0), new Vector3(w - 0.06f, h - 0.08f, d - 0.03f));
            float kh = h - 0.015f;
            Kutu(a.parca, "Ayna", new Vector3(w - 0.09f, kh - 0.09f, 0.006f), 0.2f, Kutu3B.Malzeme.Plastik, BnyAyna, new Vector3(w / 2 - 0.01f, kh / 2, -0.013f), false);
            Kutu(a.parca, "AynaParlama", new Vector3(0.05f, kh * 0.5f, 0.004f), 0.5f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(w * 0.3f, kh * 0.6f, -0.017f), false).transform.localEulerAngles = new Vector3(0, 0, -20);
            k.gameObject.AddComponent<Yakindan>().zoom = 1.6f;
            Kaydet(k, "Mobilya/AynaDolabi");
        }

        /// Küvet (75 x 160 cm, kenar 55 cm), sağ duvar boyunca. İçi serbest yuva "kuvet" (çocuk uzanır, yetişir). Kök tabanın ortası.
        static void BnyKuvetKur()
        {
            const float w = 0.75f, h = 0.55f, l = 1.6f, t = 0.08f;
            var k = new GameObject("Kuvet").transform;
            Kutu(k, "Taban", new Vector3(w, 0.1f, l), 0.1f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(0, 0.05f, 0), true);
            Kutu(k, "KenarSol", new Vector3(t, h, l), 0.35f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(-w / 2 + t / 2, h / 2, 0), true);
            Kutu(k, "KenarSag", new Vector3(t, h, l), 0.35f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(w / 2 - t / 2, h / 2, 0), true);
            Kutu(k, "KenarOn", new Vector3(w, h, t), 0.35f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(0, h / 2, -l / 2 + t / 2), true);
            Kutu(k, "KenarArka", new Vector3(w, h, t), 0.35f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(0, h / 2, l / 2 - t / 2), true);
            Kutu(k, "IcTaban", new Vector3(w - 2 * t - 0.02f, 0.01f, l - 2 * t - 0.02f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.88f, 0.93f, 0.94f), new Vector3(0, 0.105f, 0), false);
            // odaya bakan yanda çamgöbeği şerit (karo bordürüyle aynı)
            Kutu(k, "Serit", new Vector3(0.006f, 0.05f, l - 0.12f), 0.3f, Kutu3B.Malzeme.Plastik, BnyBordur, new Vector3(-w / 2 - 0.003f, 0.42f, 0), false);
            // musluk: duvar ucunda
            Kutu(k, "MuslukAyak", new Vector3(0.04f, 0.1f, 0.04f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, h + 0.05f, l / 2 - 0.05f), false);
            Kutu(k, "MuslukAgiz", new Vector3(0.03f, 0.03f, 0.12f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, h + 0.09f, l / 2 - 0.1f), false);
            foreach (float x in new[] { -0.08f, 0.08f })
                Kutu(k, "MuslukKol", new Vector3(0.04f, 0.03f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(x, h + 0.06f, l / 2 - 0.04f), false);
            Carpisma(k, "IcTaban", "Serit", "Musluk");
            var y = Ekle<Yuva>(k, "IcYeri", new Vector3(0, 0.1f, 0)); y.kimlik = "kuvet"; y.serbest = true; y.alan = new Vector2(w / 2 - t - 0.03f, l / 2 - t - 0.05f);
            Kaydet(k, "Mobilya/Kuvet");
        }

        /// Klozet (rezervuarlı, kapak kapalı; kapak üstü 0,4 m: çocuk yetişir). Kök arka duvar dibinde, önü -z. Kapak üstü serbest yuva "klozet".
        static void BnyKlozetKur()
        {
            var k = new GameObject("Klozet").transform;
            Kutu(k, "Rezervuar", new Vector3(0.4f, 0.36f, 0.17f), 0.25f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(0, 0.62f, -0.095f), true);
            Kutu(k, "RezervuarKapak", new Vector3(0.42f, 0.03f, 0.19f), 0.3f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(0, 0.815f, -0.095f), true);
            Kutu(k, "SifonDugme", new Vector3(0.06f, 0.012f, 0.06f), 0.5f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, 0.836f, -0.095f), false);
            Kutu(k, "Boru", new Vector3(0.12f, 0.1f, 0.06f), 0.3f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(0, 0.41f, -0.06f), false);
            Kutu(k, "Govde", new Vector3(0.34f, 0.36f, 0.46f), 0.35f, Kutu3B.Malzeme.Plastik, BnyBeyaz, new Vector3(0, 0.18f, -0.37f), true);
            Kutu(k, "Kapak", new Vector3(0.37f, 0.045f, 0.46f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.98f, 0.97f, 0.95f), new Vector3(0, 0.3825f, -0.38f), true);
            Kutu(k, "KapakMentese", new Vector3(0.2f, 0.03f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, 0.395f, -0.135f), false);
            Carpisma(k, "SifonDugme", "KapakMentese");
            var y = Ekle<Yuva>(k, "KapakUstu", new Vector3(0, 0.405f, -0.38f)); y.kimlik = "klozet"; y.serbest = true; y.alan = new Vector2(0.13f, 0.17f);
            Kaydet(k, "Mobilya/Klozet");
        }

        /// Hasır çamaşır sepeti (42 x 50 x 34 cm), içi çamaşırla dolu; çamaşırın üstü serbest yuva "sepet" (çocuk yetişir).
        static void BnySepetKur()
        {
            const float w = 0.42f, h = 0.5f, d = 0.34f, t = 0.025f;
            Color hasir = new(0.78f, 0.63f, 0.42f), koyu = new(0.60f, 0.45f, 0.29f);
            var k = new GameObject("CamasirSepeti").transform;
            Kutu(k, "Taban", new Vector3(w, 0.03f, d), 0.2f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0, 0.015f, 0), true);
            Kutu(k, "DuvarOn", new Vector3(w, h, t), 0.2f, Kutu3B.Malzeme.Duz, hasir, new Vector3(0, h / 2, -d / 2 + t / 2), true);
            Kutu(k, "DuvarArka", new Vector3(w, h, t), 0.2f, Kutu3B.Malzeme.Duz, hasir, new Vector3(0, h / 2, d / 2 - t / 2), true);
            Kutu(k, "DuvarSol", new Vector3(t, h, d), 0.2f, Kutu3B.Malzeme.Duz, hasir, new Vector3(-w / 2 + t / 2, h / 2, 0), true);
            Kutu(k, "DuvarSag", new Vector3(t, h, d), 0.2f, Kutu3B.Malzeme.Duz, hasir, new Vector3(w / 2 - t / 2, h / 2, 0), true);
            // hasır örgü şeritleri ve ağız kenarı
            for (int j = 0; j < 3; j++)
            {
                float y = 0.12f + j * 0.14f;
                Kutu(k, "Hasir", new Vector3(w + 0.006f, 0.025f, 0.006f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0, y, -d / 2 - 0.002f), false);
                Kutu(k, "Hasir", new Vector3(0.006f, 0.025f, d + 0.006f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(w / 2 + 0.002f, y, 0), false);
                Kutu(k, "Hasir", new Vector3(0.006f, 0.025f, d + 0.006f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(-w / 2 - 0.002f, y, 0), false);
            }
            Kutu(k, "Kenar", new Vector3(w + 0.02f, 0.03f, 0.035f), 0.4f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0, h, -d / 2 + 0.01f), true);
            Kutu(k, "Kenar", new Vector3(w + 0.02f, 0.03f, 0.035f), 0.4f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0, h, d / 2 - 0.01f), true);
            Kutu(k, "Kenar", new Vector3(0.035f, 0.03f, d), 0.4f, Kutu3B.Malzeme.Duz, koyu, new Vector3(-w / 2 + 0.01f, h, 0), true);
            Kutu(k, "Kenar", new Vector3(0.035f, 0.03f, d), 0.4f, Kutu3B.Malzeme.Duz, koyu, new Vector3(w / 2 - 0.01f, h, 0), true);
            // çamaşır yığını (yumuşak keçe yumaklar) ve kenardan sarkan çorap
            Kutu(k, "Camasir1", new Vector3(0.36f, 0.16f, 0.28f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.85f, 0.48f, 0.42f), new Vector3(0, 0.36f, 0f), true);
            Kutu(k, "Camasir2", new Vector3(0.2f, 0.1f, 0.18f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.48f, 0.62f, 0.80f), new Vector3(-0.07f, 0.45f, 0.04f), true).transform.localEulerAngles = new Vector3(0, 25, 8);
            Kutu(k, "Camasir3", new Vector3(0.17f, 0.08f, 0.14f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.95f, 0.85f, 0.58f), new Vector3(0.08f, 0.45f, -0.05f), true).transform.localEulerAngles = new Vector3(0, -15, -6);
            Kutu(k, "Corap", new Vector3(0.06f, 0.17f, 0.02f), 0.45f, Kutu3B.Malzeme.Duz, new Color(0.93f, 0.92f, 0.86f), new Vector3(0.12f, 0.43f, -d / 2 - 0.012f), false).transform.localEulerAngles = new Vector3(12, 0, 0);
            Carpisma(k, "Hasir", "Corap");
            var yv = Ekle<Yuva>(k, "Ust", new Vector3(0, 0.47f, 0)); yv.kimlik = "sepet"; yv.serbest = true; yv.alan = new Vector2(0.14f, 0.1f);
            Kaydet(k, "Mobilya/CamasirSepeti");
        }

        /// Havlu askısı (arka duvar, 1,05 m) ve üstünde katlanmış çizgili havlu. Süs; çarpışmalı. Kök askı çubuğunun ortası, arkası +z.
        static void BnyHavluKur()
        {
            var k = new GameObject("HavluAskisi").transform;
            Color havlu = new(0.42f, 0.66f, 0.70f);
            Kutu(k, "Cubuk", new Vector3(0.5f, 0.022f, 0.022f), 0.5f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, 0, -0.05f), false);
            foreach (float x in new[] { -0.23f, 0.23f })
                Kutu(k, "Tutucu", new Vector3(0.025f, 0.025f, 0.06f), 0.4f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(x, 0, -0.025f), false);
            Kutu(k, "HavluOn", new Vector3(0.4f, 0.48f, 0.025f), 0.25f, Kutu3B.Malzeme.Duz, havlu, new Vector3(0, -0.23f, -0.068f), true);
            Kutu(k, "HavluArka", new Vector3(0.4f, 0.34f, 0.025f), 0.25f, Kutu3B.Malzeme.Duz, havlu * 0.88f, new Vector3(0, -0.16f, -0.034f), false);
            Kutu(k, "HavluKat", new Vector3(0.41f, 0.04f, 0.055f), 0.5f, Kutu3B.Malzeme.Duz, havlu, new Vector3(0, 0.008f, -0.05f), false);
            Kutu(k, "HavluSerit", new Vector3(0.405f, 0.04f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.96f, 0.92f, 0.80f), new Vector3(0, -0.4f, -0.082f), false);
            Carpisma(k, "HavluSerit");
            Kaydet(k, "Mobilya/HavluAskisi");
        }

        /// Küvetin üstünde duvar rafı (1,55 m: çocuk yetişemez), bir ucunda şampuan şişeleri. Arkası +x (sağ duvar). Serbest yuva "banyoRafi".
        static void BnyRafKur()
        {
            var k = new GameObject("BanyoRafi").transform;
            Kutu(k, "Tahta", new Vector3(0.2f, 0.03f, 0.6f), 0.2f, Kutu3B.Malzeme.Plastik, BnyBeyaz, Vector3.zero, true);
            foreach (float z in new[] { -0.22f, 0.22f })
            {
                Kutu(k, "Dayanak", new Vector3(0.03f, 0.1f, 0.03f), 0.3f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0.085f, -0.065f, z), true);
                Kutu(k, "DayanakKol", new Vector3(0.14f, 0.02f, 0.03f), 0.3f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0.03f, -0.025f, z), true);
            }
            Kutu(k, "Sampuan1", new Vector3(0.07f, 0.18f, 0.05f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.70f, 0.55f), new Vector3(0, 0.105f, 0.21f), true);
            Kutu(k, "Sampuan1Kapak", new Vector3(0.03f, 0.03f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(0, 0.21f, 0.21f), false);
            Kutu(k, "Sampuan2", new Vector3(0.06f, 0.14f, 0.06f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.55f, 0.75f, 0.62f), new Vector3(0.02f, 0.085f, 0.12f), true);
            Carpisma(k, "Sampuan1Kapak");
            var y = Ekle<Yuva>(k, "EsyaYeri", new Vector3(-0.02f, 0.015f, -0.1f)); y.kimlik = "banyoRafi"; y.serbest = true; y.alan = new Vector2(0.06f, 0.17f);
            Kaydet(k, "Mobilya/BanyoRafi");
        }

        // ---------------- eşya ----------------
        /// Işık düğmesi (duvarda, 1,1 m): dokununca banyo ışığı söner ("Dokunuldu isik → kapali"). Ters köşe çözüm: karanlıktan korkan çocuk
        /// annesine koşar, ama ev kararır (Temiz ev yıldızı gider). Ön yüzü yerel -z.
        static void BnyIsikDugmesiKur()
        {
            var k = new GameObject("IsikDugmesi").transform;
            Kutu(k, "Plaka", new Vector3(0.085f, 0.12f, 0.012f), 0.3f, Kutu3B.Malzeme.Plastik, BnyBeyaz, Vector3.zero, false);
            var acik = new GameObject("Acik").transform; acik.SetParent(k, false);
            Kutu(acik, "Dugme", new Vector3(0.04f, 0.06f, 0.014f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.92f, 0.91f, 0.86f), new Vector3(0, 0, -0.011f), false).transform.localEulerAngles = new Vector3(-12, 0, 0);
            Kutu(acik, "Isik", new Vector3(0.012f, 0.008f, 0.004f), 0.5f, Kutu3B.Malzeme.Plastik, BnyTuruncu, new Vector3(0, 0.018f, -0.02f), false);
            var kapali = new GameObject("Kapali").transform; kapali.SetParent(k, false);
            Kutu(kapali, "Dugme", new Vector3(0.04f, 0.06f, 0.014f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.92f, 0.91f, 0.86f), new Vector3(0, 0, -0.011f), false).transform.localEulerAngles = new Vector3(12, 0, 0);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0, -0.012f); col.size = new Vector3(0.11f, 0.15f, 0.04f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "isik"; d.acik = true; d.acikGorunum = acik.gameObject; d.kapaliGorunum = kapali.gameObject;
            Kaydet(k, "Esya/IsikDugmesi");
        }

        /// Babanın tıraş köpüğü (büyük boy: 24 cm sprey kutu): lacivert gövde, beyaz etiket, kırmızı başlık, başlıkta bir tutam köpük.
        /// Kırılmaz; kazada fırlayıp patlar, köpük saçılır (KopukPatlamasi).
        static void BnyKopukKur()
        {
            var k = new GameObject("TirasKopugu").transform;
            Kutu(k, "Govde", new Vector3(0.066f, 0.16f, 0.066f), 0.5f, Kutu3B.Malzeme.Plastik, BnyKopukMavi, new Vector3(0, 0.08f, 0), true);
            Kutu(k, "Etiket", new Vector3(0.069f, 0.045f, 0.069f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.96f, 0.95f, 0.91f), new Vector3(0, 0.085f, 0), false);
            Kutu(k, "Omuz", new Vector3(0.05f, 0.03f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, 0.168f, 0), false);
            Kutu(k, "Baslik", new Vector3(0.03f, 0.03f, 0.04f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.86f, 0.32f, 0.26f), new Vector3(0, 0.192f, -0.005f), false);
            Kutu(k, "Kopuk", new Vector3(0.04f, 0.03f, 0.04f), 0.5f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(0, 0.205f, -0.024f), false);
            var s = KucukEsya(k, "kopuk", new Vector3(0, 0.105f, 0), new Vector3(0.07f, 0.21f, 0.07f), 0.11f, 0.3f, FizikMalzemesi("Metal", 0.2f, 0.5f), new Color(0.97f, 0.97f, 0.95f));
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = BnySinir;
            k.gameObject.AddComponent<KopukPatlamasi>();
            Buyut(k, 1.15f, 0.35f);
            Kaydet(k, "Esya/TirasKopugu");
        }

        /// Baloncuk şişesi (büyük boy: 18 cm, mor). Ağzına (yuva "siseAgzi") üfleme çubuğu bırakılınca çubuk takılır, kimliği "sise" → "baloncuk".
        /// Hazırken dokununca baloncuk üfler. Kazada patlarsa baloncuk suyu saçılır.
        static void BnySiseKur()
        {
            var k = new GameObject("BaloncukSisesi").transform;
            Kutu(k, "Govde", new Vector3(0.06f, 0.1f, 0.06f), 0.45f, Kutu3B.Malzeme.Plastik, BnyBaloncukMor, new Vector3(0, 0.05f, 0), true);
            Kutu(k, "Su", new Vector3(0.063f, 0.035f, 0.063f), 0.45f, Kutu3B.Malzeme.Plastik, new Color(0.80f, 0.88f, 0.98f), new Vector3(0, 0.04f, 0), false);
            Kutu(k, "Boyun", new Vector3(0.034f, 0.02f, 0.034f), 0.4f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(0, 0.11f, 0), false);
            Kutu(k, "Kapak", new Vector3(0.042f, 0.018f, 0.042f), 0.4f, Kutu3B.Malzeme.Plastik, BnyTuruncu, new Vector3(0, 0.127f, 0), false);
            // takılı çubuk (başta gizli): sap + halka (sekiz parçalı halka, disk değil)
            var tc = new GameObject("TakiliCubuk").transform; tc.SetParent(k, false); tc.localPosition = new Vector3(0, 0.136f, 0);
            Kutu(tc, "Sap", new Vector3(0.007f, 0.09f, 0.007f), 0.4f, Kutu3B.Malzeme.Plastik, BnyTuruncu, new Vector3(0, 0.045f, 0), false);
            BnyHalka(tc, new Vector3(0, 0.112f, 0), 0.022f, true);
            var y = Ekle<Yuva>(k, "Agiz", new Vector3(0, 0.136f, 0)); y.kimlik = "siseAgzi"; y.yaricap = 0.12f; y.kalici = true; y.kabul = new[] { "cubuk" }; y.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(y.transform, false); isaret.localPosition = new Vector3(0, 0.004f, 0); isaret.localEulerAngles = new Vector3(90, 0, 0);
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = BnySari; isaret.localScale = Vector3.one * 0.18f; y.isaret = isaret;
            var tut = new GameObject("Tutamak").transform; tut.SetParent(k, false); tut.localPosition = new Vector3(0, 0.06f, 0);
            var s = KucukEsya(k, "sise", new Vector3(0, 0.07f, 0), new Vector3(0.062f, 0.14f, 0.062f), 0.1f, 0.12f, FizikMalzemesi("Plastik", 0.35f, 0.5f), BnyBaloncukMor);
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = BnySinir;
            var b = k.gameObject.AddComponent<BaloncukSisesi>(); b.cubukYuva = y; b.takiliCubuk = tc.gameObject;
            tc.gameObject.SetActive(false); // çubuk takılınca görünür
            var kp = k.gameObject.AddComponent<KopukPatlamasi>(); kp.renk = new Color(0.86f, 0.93f, 1f); kp.adet = 7; kp.guc = 0.8f;
            Buyut(k, 1.3f, 0.15f);
            Kaydet(k, "Oyuncak/BaloncukSisesi");
        }

        /// Sekiz parçalı halka (baloncuk çubuğunun ucu). dik: XY düzleminde (şişede, kameraya dönük); değilse XZ'de (yerde yatar).
        static void BnyHalka(Transform ust, Vector3 merkez, float r, bool dik)
        {
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f, rad = a * Mathf.Deg2Rad;
                var p = dik ? merkez + new Vector3(Mathf.Sin(rad), Mathf.Cos(rad), 0) * r : merkez + new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad)) * r;
                var parca = Kutu(ust, "Halka", new Vector3(0.019f, 0.006f, 0.006f), 0.4f, Kutu3B.Malzeme.Plastik, BnyTuruncu, p, false).transform;
                parca.localEulerAngles = dik ? new Vector3(0, 0, -a) : new Vector3(0, a + 90f, 0);
            }
        }

        /// Baloncuk üfleme çubuğu (büyük boy: 24 cm, turuncu). Paspasın altına kaçmış; ucu paspasın kenarından azıcık görünür.
        /// Uzun ekseni +z (halka önde).
        static void BnyCubukKur()
        {
            var k = new GameObject("BaloncukCubugu").transform;
            Kutu(k, "Sap", new Vector3(0.008f, 0.008f, 0.11f), 0.4f, Kutu3B.Malzeme.Plastik, BnyTuruncu, new Vector3(0, 0.004f, -0.025f), false);
            BnyHalka(k, new Vector3(0, 0.004f, 0.052f), 0.022f, false);
            var s = KucukEsya(k, "cubuk", new Vector3(0, 0.004f, 0.005f), new Vector3(0.05f, 0.008f, 0.16f), 0.09f, 0.02f, FizikMalzemesi("Plastik", 0.35f, 0.5f), BnyTuruncu);
            s.tutus = SurukleEsya.TutusTuru.TekEl; s.odaSiniri = BnySinir;
            Buyut(k, 1.4f, 0.03f);
            Kaydet(k, "Oyuncak/BaloncukCubugu");
        }

        /// Küvet önü paspası (50 x 75 cm, mercan rengi, kenar şeritli): kaldırılır (altında üfleme çubuğu). Başta yerinde sabit.
        static void BnyPaspasKur()
        {
            var k = new GameObject("BanyoPaspasi").transform;
            Color renk = new(0.88f, 0.60f, 0.52f);
            Kutu(k, "Hali", new Vector3(0.5f, 0.018f, 0.75f), 0.3f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, 0.009f, 0), true);
            foreach (float x in new[] { -0.2f, 0.2f })
                Kutu(k, "Serit", new Vector3(0.03f, 0.004f, 0.68f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.88f, 0.78f), new Vector3(x, 0.019f, 0), false);
            var s = KucukEsya(k, "paspas", new Vector3(0, 0.009f, 0), new Vector3(0.5f, 0.018f, 0.75f), 0.3f, 0.25f, FizikMalzemesi("Kumas", 0.05f, 0.9f), renk);
            s.yerindeSabit = true; s.tutus = SurukleEsya.TutusTuru.Kucak; s.odaSiniri = BnySinir; s.izBoyu = 0.6f;
            Kaydet(k, "Esya/BanyoPaspasi");
        }

        /// Plastik basamak taburesi (38 x 22 x 28 cm, çamgöbeği): çocuğun "aracı"; köpük kaldırılınca çocuk tabureye yönelir.
        static void BnyTabureKur()
        {
            var k = new GameObject("Tabure").transform;
            Color renk = new(0.36f, 0.62f, 0.58f);
            Kutu(k, "Ust", new Vector3(0.38f, 0.04f, 0.28f), 0.3f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0.2f, 0), true);
            foreach (float x in new[] { -0.16f, 0.16f })
                Kutu(k, "Yan", new Vector3(0.04f, 0.18f, 0.26f), 0.3f, Kutu3B.Malzeme.Plastik, renk * 0.92f, new Vector3(x, 0.09f, 0), true);
            foreach (float z in new[] { -0.06f, 0.06f })
                Kutu(k, "Kaymaz", new Vector3(0.3f, 0.006f, 0.04f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.26f, 0.42f, 0.40f), new Vector3(0, 0.222f, z), false);
            var s = KucukEsya(k, "tabure", new Vector3(0, 0.11f, 0), new Vector3(0.38f, 0.22f, 0.28f), 0.28f, 0.8f, FizikMalzemesi("Plastik", 0.35f, 0.5f), renk);
            s.tutus = SurukleEsya.TutusTuru.Kucak; s.odaSiniri = BnySinir;
            Kaydet(k, "Esya/Tabure");
        }

        /// Lastik ördek (büyük boy: 16 cm): çözümü değiştirmeyen fizik oyuncağı; zıplar.
        static void BnyOrdekKur()
        {
            var k = new GameObject("LastikOrdek").transform;
            Color sari = new(1f, 0.82f, 0.25f);
            Kutu(k, "Govde", new Vector3(0.1f, 0.07f, 0.12f), 0.5f, Kutu3B.Malzeme.Plastik, sari, new Vector3(0, 0.035f, 0.005f), true);
            Kutu(k, "Kuyruk", new Vector3(0.05f, 0.04f, 0.03f), 0.5f, Kutu3B.Malzeme.Plastik, sari, new Vector3(0, 0.06f, 0.06f), false);
            Kutu(k, "Bas", new Vector3(0.065f, 0.065f, 0.06f), 0.5f, Kutu3B.Malzeme.Plastik, sari, new Vector3(0, 0.095f, -0.035f), true);
            Kutu(k, "Gaga", new Vector3(0.035f, 0.016f, 0.03f), 0.5f, Kutu3B.Malzeme.Plastik, BnyTuruncu, new Vector3(0, 0.088f, -0.075f), false);
            foreach (float x in new[] { -0.018f, 0.018f })
                Kutu(k, "Goz", new Vector3(0.01f, 0.012f, 0.006f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.12f, 0.09f, 0.07f), new Vector3(x, 0.105f, -0.064f), false);
            var s = KucukEsya(k, "ordek", new Vector3(0, 0.06f, 0), new Vector3(0.1f, 0.12f, 0.13f), 0.11f, 0.05f, FizikMalzemesi("Lastik", 0.55f, 0.6f), sari);
            s.hoplama = 2.6f; s.odaSiniri = BnySinir;
            Buyut(k, 1.3f, 0.06f);
            Kaydet(k, "Oyuncak/LastikOrdek");
        }

        /// Sabun kalıbı (11 cm, pembe): kaygan (sürtünme çok az), fizik oyuncağı.
        static void BnySabunKur()
        {
            var k = new GameObject("Sabun").transform;
            Color pembe = new(0.95f, 0.74f, 0.78f);
            Kutu(k, "Kalip", new Vector3(0.09f, 0.035f, 0.06f), 0.45f, Kutu3B.Malzeme.Plastik, pembe, new Vector3(0, 0.0175f, 0), true);
            var s = KucukEsya(k, "sabun", new Vector3(0, 0.0175f, 0), new Vector3(0.09f, 0.035f, 0.06f), 0.08f, 0.1f, FizikMalzemesi("Sabun", 0.1f, 0.02f), pembe);
            s.odaSiniri = BnySinir;
            Buyut(k, 1.2f, 0.12f);
            Kaydet(k, "Esya/Sabun");
        }

        /// Tuvalet kâğıdı rulosu (11 cm): fizik oyuncağı; lavabo dolabında da iki tane durur ("aranan her yerde işe yarar şey çıkmaz").
        static void BnyRuloKur()
        {
            var k = new GameObject("TuvaletKagidi").transform;
            Kutu(k, "Rulo", new Vector3(0.11f, 0.1f, 0.11f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.96f, 0.93f), new Vector3(0, 0.05f, 0), true);
            Kutu(k, "Bobin", new Vector3(0.035f, 0.004f, 0.035f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.72f, 0.60f, 0.45f), new Vector3(0, 0.1f, 0), false);
            Kutu(k, "Ucu", new Vector3(0.08f, 0.06f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.96f, 0.93f), new Vector3(0, 0.03f, -0.057f), false);
            var s = KucukEsya(k, "rulo", new Vector3(0, 0.05f, 0), new Vector3(0.11f, 0.1f, 0.11f), 0.1f, 0.08f, FizikMalzemesi("Kumas", 0.05f, 0.9f), new Color(0.97f, 0.96f, 0.93f));
            s.odaSiniri = BnySinir;
            Kaydet(k, "Esya/TuvaletKagidi");
        }

        // ---------------- Seviye 6: banyo ----------------
        /// Seviye 6 (Banyo, zincirleme, orta): çocuk babasının tıraş köpüğüne gidiyor (babası gibi tıraş olacak, aynaya köpük sıkacak).
        /// 1) Köpüğü çocuğun yetişemeyeceği yere kaldır (aynalı dolap 1,31 m ya da küvet üstü raf) → çocuk mızmızlanır, tabureyi almaya gider.
        /// 2) "Yerine" güvenli taklit/duyusal eşya: dolaptaki baloncuk şişesine paspasın altındaki çubuğu tak (birleştir), şişeyi çocuğa ya da
        ///    köpüğün yerine ver → çocuk alır, başarı. Gizli: köpük daha ortadayken hazır şişeye dokunup baloncuk üflemek → çocuk baloncukların
        ///    peşine düşer. Ters köşe: ışığı söndür → çocuk karanlıktan korkar, kaçar; ama ev kararır (Temiz ev gider).
        /// Yanlış (yere özgü kaza): sepet, küvet, klozet, kilitsiz lavabo dolabı, yer, alçak her yer; çubuksuz şişeyi vermek; köpük dururken şişeyi vermek.
        static void Seviye06(BolumVerisi b)
        {
            var kopukS = Sprite_("Simgeler/kopuk"); var baloncukS = Sprite_("Simgeler/baloncuk"); var tabureS = Sprite_("Simgeler/tabure") ?? kopukS;
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("oyun.gorev.kopuk", "Babanın tıraş köpüğü çocuğa göz kırpıyor!");
            b.gorevSimge = kopukS;
            b.bitisYazisi = new Metin("bitis.kopuk", "Ayna tertemiz kaldı!");
            b.oda = Prefab("Oda/Banyo");
            b.kameraYeri = new Vector3(-1.3f, 2.4f, -1.3f); b.kameraAdi = new Metin("kam.banyo", "BANYO · KAM 3"); b.odaSiniri = BnySinir;
            b.cocukElinde = null;
            b.yerlesimler = new[]
            {
                // arka duvar: lavabo, üstünde aynalı dolap; solda klozet; sağda havlu askısı; sağ duvar boyunca küvet, üstünde raf
                new Yerlesim { prefab = Prefab("Mobilya/Lavabo"), konum = new Vector3(-0.35f, 0, 1.24f) },
                new Yerlesim { prefab = Prefab("Mobilya/AynaDolabi"), konum = new Vector3(-0.35f, 1.25f, 1.39f) },
                new Yerlesim { prefab = Prefab("Mobilya/Klozet"), konum = new Vector3(-1.12f, 0, 1.47f) },
                new Yerlesim { prefab = Prefab("Mobilya/HavluAskisi"), konum = new Vector3(0.36f, 1.05f, 1.47f) },
                new Yerlesim { prefab = Prefab("Mobilya/Kuvet"), konum = new Vector3(1.095f, 0, 0.67f) },
                new Yerlesim { prefab = Prefab("Mobilya/BanyoRafi"), konum = new Vector3(1.37f, 1.55f, 0.95f) },
                new Yerlesim { prefab = Prefab("Mobilya/CamasirSepeti"), konum = new Vector3(-1.15f, 0, 0.5f) },
                new Yerlesim { prefab = Prefab("Esya/IsikDugmesi"), konum = new Vector3(1.473f, 1.1f, -0.3f), aci = 90 },
                // köpük tezgâhta, kendi yerinde (kopukYeri); yanında sabun
                new Yerlesim { prefab = Prefab("Esya/TirasKopugu"), konum = new Vector3(-0.14f, 0.822f, 1.16f), aci = 200 },
                new Yerlesim { prefab = Prefab("Esya/Sabun"), konum = new Vector3(-0.13f, 0.822f, 1.36f), aci = 15 },
                // babanın dolabında baloncuk şişesi (çocuk döküyor diye yukarıda); paspasın altında üfleme çubuğu (ucu görünür)
                new Yerlesim { prefab = Prefab("Oyuncak/BaloncukSisesi"), konum = new Vector3(-0.45f, 1.312f, 1.38f) },
                new Yerlesim { prefab = Prefab("Oyuncak/BaloncukCubugu"), konum = new Vector3(0.5f, 0.001f, 0.25f) },
                new Yerlesim { prefab = Prefab("Esya/BanyoPaspasi"), konum = new Vector3(0.45f, 0.012f, 0.55f) },
                // lavabo dolabında iki rulo (aranır ama işe yaramaz); klozetin rezervuarında bir rulo
                new Yerlesim { prefab = Prefab("Esya/TuvaletKagidi"), kimlik = "rulo2", konum = new Vector3(-0.5f, 0.062f, 1.22f) },
                new Yerlesim { prefab = Prefab("Esya/TuvaletKagidi"), kimlik = "rulo3", konum = new Vector3(-0.3f, 0.062f, 1.24f), aci = 30 },
                new Yerlesim { prefab = Prefab("Esya/TuvaletKagidi"), konum = new Vector3(-1.12f, 0.832f, 1.375f) },
                new Yerlesim { prefab = Prefab("Oyuncak/LastikOrdek"), konum = new Vector3(1.1f, 0.105f, 0.05f), aci = 220 },
                // basamak taburesi kapının yanında (köpük kalkınca çocuğun aracı)
                new Yerlesim { prefab = Prefab("Esya/Tabure"), konum = new Vector3(0.35f, 0, -1.15f), aci = 15 },
            };
            b.cocukYeri = new Vector3(0.9f, 0, -0.7f); b.cocukAci = 331f; // kapıdan girmiş, gözü lavabodaki köpükte
            b.ilkDurum = "kopuk";

            // köpük çocuğun yetiştiği her yerde (1,2 m altı) kazadır: yere özgü komik son
            void KopukYanlis(List<Gecis> l)
            {
                l.Add(BnyKoy("kopuk", "sepet", "sepet"));
                l.Add(BnyKoy("kopuk", "kuvet", "kuvet"));
                l.Add(BnyKoy("kopuk", "klozet", "klozet"));
                l.Add(BnyKoy("kopuk", "lavaboIci", "lavabo"));
                l.Add(BnyKoy("kopuk", "lavaboKapali", "lavabo")); // kapağı kapatmak da kurtarmaz: çocuk kilidi yok
                l.Add(BnyKoy("kopuk", "yer", "yer"));
                l.Add(BnyKoy("kopuk", "alcak", "alcak"));
                l.Add(BnyKoy("kopuk", "kopukYeri", "alcak"));
                l.Add(BnyKoy("kopuk", "cocuk", "alcak", hemen: true));
            }
            var isik = new Gecis { olay = OlayTuru.Dokunuldu, esya = "isik", yer = "kapali", sonuc = Sonuc.Basari, karartir = true };

            // 1. durum: köpüğe sinsi sinsi gider
            var g1 = new List<Gecis>();
            foreach (var y in new[] { "aynaIci", "aynaKapali", "banyoRafi", "yuksek" })
                g1.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "kopuk", yer = y, sonuc = Sonuc.SonrakiDurum, sonraki = "tabure" });
            KopukYanlis(g1);
            // erken doğru eşya (2026-12-13): köpük dururken baloncuk → kaza değil, çocuk şaşırır; köpük kalkınca sayılır.
            // Çubuksuz şişeyi vermek yine kaza
            g1.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "baloncuk", yer = "cocuk", erken = true });
            g1.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "baloncuk", yer = "kopukYeri", erken = true });
            g1.Add(BnyKoy("sise", "cocuk", "sise", hemen: true));
            // gizli: köpük daha ortadayken hazır şişeye dokunup baloncuk üfle → çocuk baloncukların peşine düşer
            g1.Add(new Gecis { olay = OlayTuru.Dokunuldu, esya = "baloncuk", yer = "ufuruldu", sonuc = Sonuc.SonrakiDurum, sonraki = "kovala", gizli = true });
            g1.Add(isik);

            // 2. durum: köpük yok; çocuk mızmızlanıp tabureye gider (tırmanıp dolaba uzanacak)
            var g2 = new List<Gecis>();
            foreach (var y in new[] { "kopukYeri", "cocuk", "yer", "alcak", "kuvet", "klozet", "sepet", "lavaboIci" })
                g2.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "baloncuk", yer = y, sonuc = Sonuc.Basari, alir = true });
            g2.Add(new Gecis { olay = OlayTuru.Dokunuldu, esya = "baloncuk", yer = "ufuruldu", sonuc = Sonuc.SonrakiDurum, sonraki = "kovala" });
            // 5. seviyenin kuralı burada da geçer (2026-12-13): tabureyi yükseğe kaldırmak tırmanmayı önler
            foreach (var y in new[] { "aynaIci", "aynaKapali", "banyoRafi", "yuksek" })
                g2.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "tabure", yer = y, sonuc = Sonuc.Basari });
            foreach (var y in new[] { "kopukYeri", "yer", "alcak" }) g2.Add(BnyKoy("sise", y, "sise"));
            g2.Add(BnyKoy("sise", "cocuk", "sise", hemen: true));
            KopukYanlis(g2);
            g2.Add(isik);

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kopuk", niyetSimge = kopukS, niyetRenk = BnyKopukMavi, hedef = "kopuk", yaklasma = 0.5f, hizCarpani = 0.7f,
                    agirCekim = 20f, agirCekimMesafe = 2.0f, varinca = Varis.Kaza, sureDolunca = "aynaKopuk", // yetişirse aynaya köpük
                    gecisler = g1.ToArray(),
                    ipucuEsya = "kopuk", ipucuYer = "aynaDolabi", ipucuYazisi = new Metin("ipucu.kopuk", "Tıraş köpüğünü aynalı dolabın içine kaldır."),
                },
                new Durum
                {
                    // köpük kalktı: çocuk mızmızlanır, tabureyi alıp lavaboya tırmanacak; "yerine" baloncuk ver
                    // 2026-12-13 telefon testi: plan değişimi anlaşılmıyordu → balonda tabure + plan bildirimi
                    kimlik = "tabure", niyetSimge = tabureS, niyetRenk = BnyKopukMavi, hedef = "tabure", yaklasma = 0.45f,
                    planYazisi = new Metin("plan.kopukTabure", "Köpüğe yetişemedi: şimdi tabureyi kapıp tırmanacak!"),
                    agirCekim = 20f, agirCekimMesafe = 1.2f, varinca = Varis.Kaza, sureDolunca = "tirmandi",
                    gecisler = g2.ToArray(),
                    ipucuEsya = "cubuk", ipucuYer = "siseAgzi",
                    ipucuAdimlari = new[] { new IpucuAdim("cubuk", "siseAgzi", new Metin("ipucu.cubuk", "Paspasın altındaki üfleme çubuğunu aynalı dolaptaki baloncuk şişesine tak.")), new IpucuAdim("baloncuk", "cocuk", new Metin("ipucu.baloncukVer", "Baloncuk şişesini çocuğa ver.")) },
                },
                new Durum
                {
                    // baloncuklar uçuşuyor: çocuk peşinden koşar, kıkırdar
                    planYazisi = new Metin("plan.baloncuk", "Baloncukların peşine düştü!"), kimlik = "kovala", niyetSimge = baloncukS, niyetRenk = BnyBaloncukMor, hedef = "baloncuk", yaklasma = 0.55f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "aynaKopuk", yazi = new Metin("kaza.aynaKopuk", "Fışşş! Babası gibi tıraş oldu: ayna, lavabo, kendisi... hepsi köpük!"), kirilan = "kopuk", nereye = "kopukYeri", yaklasma = 0.45f },
                new Kaza { kimlik = "tirmandi", yazi = new Metin("kaza.tirmandi", "Tabureye çıktı, köpüğü yine buldu: fışşş! Ayna köpük dağı oldu!"), kirilan = "kopuk", nereye = "kopukYeri", yaklasma = 0.45f, tasi = "tabure" }, // tabureyi taşıyıp lavabonun önüne koyar, tırmanır
                new Kaza { kimlik = "sepet", yazi = new Metin("kaza.sepet", "Köpük sepetten çıktı: çoraplar köpükten kardan adam oldu!"), kirilan = "kopuk", nereye = "sepet", yaklasma = 0.45f },
                new Kaza { kimlik = "kuvet", yazi = new Metin("kaza.kuvet", "Küvetteki köpüğü kaptı: banyo köpük denizine döndü!"), kirilan = "kopuk", nereye = "kuvet", yaklasma = 0.65f },
                new Kaza { kimlik = "klozet", yazi = new Metin("kaza.klozet", "Klozet kapağı berber koltuğu oldu: köpükten sakal bıraktı!"), kirilan = "kopuk", nereye = "klozet", yaklasma = 0.5f },
                new Kaza { kimlik = "lavabo", yazi = new Metin("kaza.lavabo", "Lavabo dolabında çocuk kilidi yoktu: kapak açıldı, köpük fışkırdı!"), kirilan = "kopuk", nereye = "lavaboIci", yaklasma = 0.5f },
                new Kaza { kimlik = "yer", yazi = new Metin("kaza.kopukYer", "Yerdeki kutuya bastı: fışşş! Banyo kaydırak oldu!"), kirilan = "kopuk", yaklasma = 0.35f },
                new Kaza { kimlik = "alcak", yazi = new Metin("kaza.kopukAlcak", "Uzandı, köpüğü kaptı: fışşş! Ayna bembeyaz!"), kirilan = "kopuk", yaklasma = 0.4f },
                new Kaza { kimlik = "ikiKopuk", yazi = new Metin("kaza.ikiKopuk", "Bir elinde baloncuk, bir elinde köpük: banyo köpük şenliğine döndü!"), kirilan = "kopuk", nereye = "kopukYeri", yaklasma = 0.45f },
                new Kaza { kimlik = "sise", yazi = new Metin("kaza.sise", "Çubuksuz şişeyi başına dikti: baloncuk suyu tepeden aktı, saçlar köpük!"), kirilan = "sise", yaklasma = 0.35f },
            };
        }

        /// Seviye 6 için "eşya → yer = kaza" geçişi.
        static Gecis BnyKoy(string esya, string yer, string kaza, bool hemen = false) =>
            new() { olay = OlayTuru.Konuldu, esya = esya, yer = yer, sonuc = Sonuc.Kaza, kaza = kaza, hemen = hemen };
    }
}
