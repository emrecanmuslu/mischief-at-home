using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bölüm yeniden tasarımı (2026-12-14, Tasarim/Bolum_Yeniden_Tasarim.md): yeni varlıklar (Bölme, plastik bardak, papatya demeti,
    /// müzik kutusu, kurmalı araba, davul bagetleri), renk temaları (§1.1) ve yeni Seviye 10 (Kurmalı Araba).
    /// Hafif menü: yalnız bu varlıkları, değişen davul/bahçe prefablarını ve bölüm verilerini yeniden kurar.
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Bölümleri Kur (yeni tasarım varlıkları + bölümler)")]
        public static void BolumleriYenidenKur()
        {
            YeniTasarimPrefablari();
            B1DavulKur();
            BahcePrefablari();
            BolumleriKur();
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] Yeni tasarım varlıkları ve bölümler kuruldu.");
        }

        static void YeniTasarimPrefablari()
        {
            BolmeKur(); PlastikBardakKur(); PapatyaDemetiKur(); MuzikKutusuKur(); KurmaliArabaKur(); BagetKur();
            S04KoridorKur(); // menteşeli dış kapı + sahanlık (Bölüm 2, 2026-12-14)
            Bolum2Prefablari();
            Bolum3Prefablari(); // elma suyu kutusu, ters boş saksı (Bölüm 3, 2026-12-14)
            Bolum4Prefablari(); // kitaplık, gardırop, uçurtma ve zinciri, küçük top, küçük halı, boya izleri (Seviye 27–34, 2026-12-14)
            Bolum5Prefablari(); // süt bardağı, karanlık oda, tavan lambası, final kutlaması (Seviye 35–40, 2026-12-14)
        }

        // ------------------------------------------------------------------ temalar (§1.1)
        static RenkTemasi Tema(Color duvarA, Color duvarB, Color zemin, Color hali, Color fayans = default) => new()
        {
            kullan = true, duvarA = duvarA, duvarB = duvarB, zemin = zemin, hali = hali, fayans = fayans,
            supurgelik = Color.Lerp(duvarB, new Color(0.45f, 0.34f, 0.26f), 0.55f),
        };
        static RenkTemasi T2 => Tema(new Color(0.74f, 0.80f, 0.68f), new Color(0.62f, 0.68f, 0.52f), new Color(0.84f, 0.70f, 0.50f), new Color(0.85f, 0.66f, 0.30f));
        static RenkTemasi T3 => Tema(new Color(0.78f, 0.85f, 0.88f), new Color(0.63f, 0.71f, 0.77f), new Color(0.56f, 0.39f, 0.27f), new Color(0.80f, 0.42f, 0.32f));
        static RenkTemasi T4 => Tema(new Color(0.88f, 0.72f, 0.42f), new Color(0.94f, 0.88f, 0.74f), new Color(0.70f, 0.42f, 0.28f), new Color(0.45f, 0.62f, 0.42f));
        static RenkTemasi T5 => Tema(new Color(0.84f, 0.66f, 0.64f), new Color(0.90f, 0.80f, 0.74f), new Color(0.74f, 0.70f, 0.66f), new Color(0.30f, 0.36f, 0.55f));
        static RenkTemasi T6 => Tema(new Color(0.72f, 0.87f, 0.81f), new Color(0.95f, 0.95f, 0.92f), new Color(0.93f, 0.93f, 0.90f), new Color(0.95f, 0.80f, 0.35f), new Color(0.70f, 0.86f, 0.80f));

        /// Bölme yerleşimi: a'dan b'ye (yerde) uzanan 12 cm kalın, 2,7 m boylu ara duvar.
        static Yerlesim Bolme(Vector3 a, Vector3 b)
        {
            var m = (a + b) * 0.5f; var d = b - a;
            bool x = Mathf.Abs(d.x) > Mathf.Abs(d.z);
            return new Yerlesim
            {
                prefab = Prefab("Mobilya/Bolme"), konum = new Vector3(m.x, 1.35f, m.z),
                olcek = x ? new Vector3(Mathf.Abs(d.x), 2.7f, 0.12f) : new Vector3(0.12f, 2.7f, Mathf.Abs(d.z)),
            };
        }

        // ------------------------------------------------------------------ varlıklar
        /// Ara duvar (Bölme, sistem 3a): kökte boyutlanabilir Kutu3B + kutu çarpıştırıcı (yol haritasında engel). Boyutu ve rengi
        /// bölüm kurulurken verilir (Yerlesim.olcek, tema duvarB). Kök gövdenin ortası.
        static void BolmeKur()
        {
            var g = new GameObject("Bolme", typeof(MeshFilter), typeof(MeshRenderer));
            var k = g.AddComponent<Kutu3B>(); k.boyut = new Vector3(1f, 2.7f, 0.12f); k.kose = 0.02f; k.malzeme = KM.Duz;
            k.renk = new Color(0.93f, 0.87f, 0.77f); k.golgeVer = true; k.Kur();
            var c = g.AddComponent<BoxCollider>(); c.size = k.boyut;
            Kaydet(g.transform, "Mobilya/Bolme");
        }

        /// Plastik bardak (9 cm, büyük boy 1,4): açık ağızlı, kalın kenarlı, parlak sarı (Seviye 1 gizli: papatyalar bardağa).
        static void PlastikBardakKur()
        {
            var k = new GameObject("PlastikBardak").transform;
            var renk = new Color(0.98f, 0.36f, 0.30f); // canlı kırmızı plastik (2026-12-15: krem dolap üstünde okunsun)
            B1Canak(k, "Govde", new[]
            {
                new Vector2(0f, 0.002f), new Vector2(0.03f, 0.002f), new Vector2(0.034f, 0.008f), new Vector2(0.042f, 0.086f),
                new Vector2(0.045f, 0.09f), new Vector2(0.041f, 0.091f), new Vector2(0.037f, 0.086f), new Vector2(0.03f, 0.012f), new Vector2(0f, 0.012f),
            }, renk, Vector3.zero);
            KucukEsya(k, "bardak", new Vector3(0, 0.045f, 0), new Vector3(0.09f, 0.09f, 0.09f), 0.1f, 0.05f, FizikMalzemesi("Plastik", 0.35f, 0.5f), renk);
            Buyut(k, 1.9f, 0.06f); // 2026-12-15: okunurluk (Seviye 1, dolabın üstünde ekranda seçilsin)
            Kaydet(k, "Esya/PlastikBardak");
        }

        /// Papatya demeti (elde tutulan görsel, Seviye 1): beş ince sap, uçlarında beyaz yapraklı sarı göbekli papatyalar; sapı
        /// sarılı kurdele. "Tutamak" avuca oturur. Fizik/kimlik yok (Cocuk.Tut).
        static void PapatyaDemetiKur()
        {
            var k = new GameObject("PapatyaDemeti").transform;
            Color sap = new(0.38f, 0.60f, 0.30f), yaprak = new(0.97f, 0.96f, 0.92f), gobek = new(0.96f, 0.76f, 0.22f), kurdele = new(0.85f, 0.42f, 0.45f);
            var tutamak = Bos("Tutamak", k, new Vector3(0, 0.05f, 0), 0);
            var uclar = new[] { new Vector3(0f, 0.27f, 0f), new Vector3(0.05f, 0.25f, 0.02f), new Vector3(-0.045f, 0.24f, 0.025f), new Vector3(0.02f, 0.23f, -0.045f), new Vector3(-0.03f, 0.26f, -0.03f) };
            int i = 0;
            foreach (var u in uclar)
            {
                var alt = new Vector3(u.x * 0.15f, 0f, u.z * 0.15f);
                B1Cubuk(k, "Sap", alt, u, 0.008f, sap);
                var c = Bos("Papatya", k, u, 0);
                c.localRotation = Quaternion.FromToRotation(Vector3.up, (u - alt).normalized) * Quaternion.Euler(0, i * 37f, 0);
                Kutu(c, "Gobek", new Vector3(0.022f, 0.014f, 0.022f), 0.5f, KM.Duz, gobek, new Vector3(0, 0.008f, 0));
                for (int y = 0; y < 8; y++)
                {
                    var p = Bos("YaprakKol", c, Vector3.zero, 0); p.localEulerAngles = new Vector3(0, y * 45f, 0);
                    var yk = Kutu(p, "Yaprak", new Vector3(0.012f, 0.004f, 0.026f), 0.5f, KM.Duz, yaprak, new Vector3(0, 0.005f, 0.021f));
                    yk.transform.localEulerAngles = new Vector3(-12f, 0, 0);
                }
                i++;
            }
            Kutu(k, "Kurdele", new Vector3(0.03f, 0.022f, 0.03f), 0.45f, KM.Duz, kurdele, new Vector3(0, 0.05f, 0));
            tutamak.SetAsFirstSibling();
            Kaydet(k, "Esya/PapatyaDemeti");
        }

        /// Tahta müzik kutusu (16 x 11 x 12 cm, büyük boy 1,3): ceviz gövde, kenarda pirinç kurma kolu (yan yüz, +x), arkadan
        /// menteşeli kapak; içinde direğin ucunda sarı ay (kapak açılınca görünür, döner). Önü -z.
        static void MuzikKutusuKur()
        {
            var k = new GameObject("MuzikKutusu").transform;
            Color ceviz = new(0.55f, 0.36f, 0.24f), koyu = new(0.40f, 0.26f, 0.17f), ic = new(0.62f, 0.25f, 0.30f), ay = new(0.96f, 0.82f, 0.40f);
            const float w = 0.16f, h = 0.09f, d = 0.12f, t = 0.012f;
            Kutu(k, "Dip", new Vector3(w, t, d), 0.2f, KM.Duz, ceviz, new Vector3(0, t / 2, 0), true);
            Kutu(k, "On", new Vector3(w, h, t), 0.2f, KM.Duz, ceviz, new Vector3(0, h / 2, -d / 2 + t / 2), true);
            Kutu(k, "Arka", new Vector3(w, h, t), 0.2f, KM.Duz, ceviz, new Vector3(0, h / 2, d / 2 - t / 2), true);
            Kutu(k, "Sol", new Vector3(t, h, d - 2 * t), 0.2f, KM.Duz, ceviz, new Vector3(-w / 2 + t / 2, h / 2, 0), true);
            Kutu(k, "Sag", new Vector3(t, h, d - 2 * t), 0.2f, KM.Duz, ceviz, new Vector3(w / 2 - t / 2, h / 2, 0), true);
            Kutu(k, "IcKadife", new Vector3(w - 2 * t - 0.002f, 0.004f, d - 2 * t - 0.002f), 0.2f, KM.Duz, ic, new Vector3(0, t + 0.002f, 0));
            Kutu(k, "Kusak", new Vector3(w + 0.004f, 0.012f, d + 0.004f), 0.3f, KM.Duz, koyu, new Vector3(0, 0.02f, 0));
            // ay: direğin ucunda hilal (iki kavisli parça)
            var ayKok = Bos("Ay", k, new Vector3(0, t, 0), 0);
            Kutu(ayKok, "Direk", new Vector3(0.008f, 0.06f, 0.008f), 0.5f, KM.Plastik, new Color(0.86f, 0.68f, 0.32f), new Vector3(0, 0.03f, 0));
            for (int i = 0; i < 5; i++)
            {
                float a = Mathf.Lerp(-70f, 70f, i / 4f) * Mathf.Deg2Rad;
                var p = new Vector3(Mathf.Cos(a) * 0.022f - 0.006f, 0.075f + Mathf.Sin(a) * 0.022f, 0);
                var parca = Kutu(ayKok, "Hilal", new Vector3(0.012f, 0.014f, 0.012f), 0.5f, KM.Plastik, ay, p);
                parca.transform.localEulerAngles = new Vector3(0, 0, a * Mathf.Rad2Deg);
            }
            // kapak: arka kenardaki menteşeden açılır (yerel x ekseni)
            var kapak = Bos("Kapak", k, new Vector3(0, h, d / 2), 0);
            Kutu(kapak, "Ust", new Vector3(w + 0.006f, 0.014f, d + 0.004f), 0.3f, KM.Duz, ceviz * 1.05f, new Vector3(0, 0.007f, -d / 2), true);
            Kutu(kapak, "Kakma", new Vector3(0.05f, 0.003f, 0.05f), 0.5f, KM.Duz, ay, new Vector3(0, 0.0155f, -d / 2));
            // kurma kolu: sağ yüzde pirinç mil + kanatçık
            var kol = Bos("Kol", k, new Vector3(w / 2 + 0.006f, 0.05f, 0), 0);
            Kutu(kol, "Mil", new Vector3(0.014f, 0.01f, 0.01f), 0.5f, KM.Plastik, Pirinc, Vector3.zero);
            Kutu(kol, "Kanat", new Vector3(0.006f, 0.04f, 0.016f), 0.5f, KM.Plastik, Pirinc, new Vector3(0.008f, 0, 0));
            var s = KucukEsya(k, "muzikKutusu", new Vector3(0, h / 2 + 0.005f, 0), new Vector3(w, h + 0.01f, d), 0.12f, 0.25f, FizikMalzemesi("Ahsap", 0.15f, 0.6f), ceviz);
            Buyut(k, 1.3f, 0.3f);
            var m = k.gameObject.AddComponent<MuzikKutusu>(); m.kol = kol; m.kapak = kapak; m.ay = ayKok;
            Kaydet(k, "Oyuncak/MuzikKutusu");
        }

        /// Kurmalı teneke araba (14 x 7 x 7 cm, büyük boy 1,4): kırmızı gövde, krem tavan, koyu tekerlekler (yuvarlak köşeli tıknaz
        /// lastik), arkada pirinç kurma anahtarı. Burnu +z (gidiş yönü).
        static void KurmaliArabaKur()
        {
            var k = new GameObject("KurmaliAraba").transform;
            Color kirmizi = new(0.80f, 0.26f, 0.22f), krem = new(0.95f, 0.90f, 0.78f), lastik = new(0.20f, 0.18f, 0.17f), cam = new(0.55f, 0.72f, 0.80f);
            Kutu(k, "Govde", new Vector3(0.07f, 0.032f, 0.14f), 0.35f, KM.Plastik, kirmizi, new Vector3(0, 0.032f, 0), true);
            Kutu(k, "Tavan", new Vector3(0.058f, 0.03f, 0.065f), 0.4f, KM.Plastik, krem, new Vector3(0, 0.062f, -0.012f), true);
            Kutu(k, "OnCam", new Vector3(0.05f, 0.022f, 0.004f), 0.3f, KM.Plastik, cam, new Vector3(0, 0.062f, 0.0215f));
            Kutu(k, "Far", new Vector3(0.012f, 0.01f, 0.004f), 0.5f, KM.Plastik, krem, new Vector3(-0.022f, 0.036f, 0.07f));
            Kutu(k, "Far", new Vector3(0.012f, 0.01f, 0.004f), 0.5f, KM.Plastik, krem, new Vector3(0.022f, 0.036f, 0.07f));
            var tekerlekler = new List<Transform>();
            foreach (var (x, z) in new[] { (-0.037f, 0.045f), (0.037f, 0.045f), (-0.037f, -0.045f), (0.037f, -0.045f) })
            {
                var t = Bos("Tekerlek", k, new Vector3(x, 0.017f, z), 0);
                Kutu(t, "Lastik", new Vector3(0.012f, 0.034f, 0.034f), 0.5f, KM.Plastik, lastik, Vector3.zero);
                Kutu(t, "Jant", new Vector3(0.004f, 0.016f, 0.016f), 0.5f, KM.Plastik, krem, new Vector3(Mathf.Sign(x) * 0.006f, 0, 0));
                tekerlekler.Add(t);
            }
            var anahtar = Bos("Anahtar", k, new Vector3(0, 0.035f, -0.075f), 0);
            Kutu(anahtar, "Mil", new Vector3(0.006f, 0.006f, 0.014f), 0.5f, KM.Plastik, Pirinc, new Vector3(0, 0, -0.004f));
            Kutu(anahtar, "Kanat", new Vector3(0.036f, 0.016f, 0.004f), 0.5f, KM.Plastik, Pirinc, new Vector3(0, 0, -0.012f));
            // yön oku (2026-12-15): burnun önünde yere yakın sarı ok (iki çubuk ">"), elde/yerdeyken görünür
            var ok = Bos("YonOku", k, new Vector3(0, 0.006f, 0.135f), 0);
            foreach (var s in new[] { -1f, 1f })
            {
                var c = Kutu(ok, "Cubuk", new Vector3(0.012f, 0.006f, 0.05f), 0.5f, KM.Plastik, new Color(1f, 0.80f, 0.22f), new Vector3(s * 0.016f, 0, 0.0f));
                c.transform.localEulerAngles = new Vector3(0, -s * 40f, 0);
            }
            Kutu(ok, "Sap", new Vector3(0.01f, 0.006f, 0.05f), 0.5f, KM.Plastik, new Color(1f, 0.80f, 0.22f), new Vector3(0, 0, -0.03f));
            KucukEsya(k, "araba", new Vector3(0, 0.038f, 0), new Vector3(0.08f, 0.076f, 0.15f), 0.11f, 0.15f, FizikMalzemesi("Plastik", 0.2f, 0.6f), kirmizi);
            Buyut(k, 1.4f, 0.2f);
            var a = k.gameObject.AddComponent<KurmaliAraba>(); a.anahtar = anahtar; a.tekerlekler = tekerlekler.ToArray();
            a.yonOku = ok.gameObject; ok.gameObject.SetActive(false);
            Kaydet(k, "Oyuncak/KurmaliAraba");
        }

        /// İki tahta davul bageti (30 cm), ip ile bağlı çift; yerde durur (Seviye 7: çocuk önce bunları alır, sonra davula vurur).
        static void BagetKur()
        {
            var k = new GameObject("Bagetler").transform;
            Color baget = new(0.74f, 0.56f, 0.38f), bagetBas = new(0.86f, 0.78f, 0.64f), ip = new(0.85f, 0.40f, 0.35f);
            foreach (var (x, aci) in new[] { (-0.018f, 4f), (0.018f, -4f) })
            {
                var b = Bos("Baget", k, new Vector3(x, 0.011f, 0), 0); b.localEulerAngles = new Vector3(0, aci, 0);
                Kutu(b, "Sap", new Vector3(0.018f, 0.018f, 0.3f), 0.5f, KM.Duz, baget, Vector3.zero, true);
                Kutu(b, "Bas", new Vector3(0.034f, 0.032f, 0.04f), 0.5f, KM.Duz, bagetBas, new Vector3(0, 0.003f, 0.15f), true);
            }
            Kutu(k, "Ip", new Vector3(0.06f, 0.024f, 0.016f), 0.45f, KM.Duz, ip, new Vector3(0, 0.012f, -0.09f));
            KucukEsya(k, "baget", new Vector3(0, 0.014f, 0.01f), new Vector3(0.07f, 0.03f, 0.34f), 0.14f, 0.12f, FizikMalzemesi("Ahsap", 0.15f, 0.6f), baget);
            Kaydet(k, "Oyuncak/Bagetler");
        }
        // ================================================================== Seviye 10: Kurmalı Araba (yeni)
        /// Seviye 10 (Mutfak B · T5, yeniden tasarım 2026-12-14): çocuk ocağın parlak düğmelerine gidiyor. Aha: oyuncak sepetindeki
        /// kurmalı arabayı kur (Yakından bak → Çevir, 1–3 tur), yere koy, burnunu ocaktan uzağa çevir → araba gider, çocuk peşinden
        /// koşar, arabayı yakalayıp kucaklar. Araba ocağa doğru giderse çocuk arabayı ocağın dibinde yakalar, gözü yine düğmede (kaza).
        /// Uzun yol: buzdolabındaki mıknatıs anahtarla tezgâhın kilitli çekmecesini aç, düğme kapağını tak. Gizli yok (yeni mekanik).
        /// Ret: küpler (sepette), tahta kaşık.
        static void Yn10Araba(BolumVerisi b)
        {
            var ocakS = MtfSimge("ocak", "isin"); var kalp = Sprite_("Simgeler/kalp");
            Color ocakRenk = Kiremit, arabaRenk = new(0.80f, 0.26f, 0.22f);
            b.tur = BolumTuru.Sirali; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("yn10.gorev", "Ocağın düğmeleri parlıyor: çocuk çevirmeye gidiyor!");
            b.gorevSimge = ocakS;
            b.bitisYazisi = new Metin("yn10.bitis", "Araba kovalamacası: ocak unutuldu!");
            b.oda = Prefab("Oda/Mutfak");
            b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir;
            b.cocukElinde = null; b.odaDurumu = null;
            b.tema = T5;
            var y = MtfOrtakYerlesim("MtfTezgahKilitli");
            y.RemoveAll(e => e.prefab == Prefab("Mobilya/Masa") || e.prefab == Prefab("Mobilya/Sandalye"));
            y.AddRange(new Yerlesim[]
            {
                // ortada çekmeceli ada (Mutfak B: bölme pencereyi/tezgâhları keseceği için yok; ada odayı ikiye ayırır)
                new() { prefab = Prefab("Mobilya/MtfTezgahCekmeceli"), konum = new Vector3(0.85f, 0, -0.25f) },
                // çekmece anahtarı buzdolabının üstünde; kilitli üst çekmecede düğme kapağı; ortada tahta kaşık
                new() { prefab = Prefab("Esya/MtfMiknatis"), konum = new Vector3(-1.74f, 1.752f, 1.68f), aci = 70 },
                new() { prefab = Prefab("Esya/MtfDugmeKapagi"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 2, 0f, 0f, 0.05f) },
                new() { prefab = Prefab("Esya/MtfTahtaKasik"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 1), aci = 90 },
                new() { prefab = Prefab("Esya/MtfTencere"), konum = new Vector3(-1.1f, 0.97f, 1.93f) },
                // sol önde oyuncak sepeti: kurmalı araba ve küp (küpler ret)
                new() { prefab = Prefab("Mobilya/B5_OyuncakSepeti"), konum = new Vector3(-1.9f, 0, -0.35f) },
                new() { prefab = Prefab("Oyuncak/KurmaliAraba"), konum = new Vector3(-2.04f, 0.03f, -0.35f), aci = 90 },
                new() { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-1.78f, 0.11f, -0.35f), aci = 10 },
                new() { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup2", konum = new Vector3(-1.1f, 0.09f, -0.85f), aci = 35, renk = new Color(0.30f, 0.62f, 0.56f, 1f) },
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(0.35f, 0, -1.55f); b.cocukAci = 335f; // ön ortada: sol öndeki sepeti kameradan örtmesin (2026-12-15)
            b.ilkDurum = "ocak";
            var arabaBitis = new Metin("yn10.bitis.araba", "Vınnn! Araba kaçtı, çocuk peşinden: ocak unutuldu!");
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "ocak", niyetSimge = ocakS, niyetRenk = ocakRenk, hedef = "ocakDugmesi", yaklasma = 0.42f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ocak",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Dokunuldu, esya = "araba", yer = "gitti", sonuc = Sonuc.SonrakiDurum, sonraki = "kovala" },
                        new Gecis { olay = OlayTuru.Dokunuldu, esya = "araba", yer = "ocaga", sonuc = Sonuc.Kaza, kaza = "arabaOcak" },
                        MtfG("dugmeKapagi", "ocakDugmesi", Sonuc.Basari).BitisIle("yn10.bitis.kapak", "Düğmelere kapak takıldı: ocak çocuk kilitli!"),
                        MtfG("dugmeKapagi", "cocuk", Sonuc.Kaza, kaza: "kapakCocuk", hemen: true),
                    },
                    istek = new[] { "oyuncakAraba" },
                    ipucuAdimlari = new[] { new IpucuAdim("araba", null, new Metin("yn10.ipucu.araba", "Sepetteki arabaya dokunup üç kez kur, sonra yere koy: burnu ocaktan uzağa baksın.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("yn10.plan.kovala", "Araba kaçıyor: peşinden koşuyor!"),
                    kimlik = "kovala", niyetSimge = kalp, niyetRenk = arabaRenk, hedef = "arabaDuragi", yaklasma = 0.35f, kosar = true,
                    varinca = Varis.Basari, varincaAl = "araba", bitis = arabaBitis, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "ocak", yazi = new Metin("yn10.kaza.ocak", "Tık tık tık! Çakmak öttü, tencere fokurdadı: anne mutfağa uçarak geldi!"), nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "arabaOcak", yazi = new Metin("yn10.kaza.arabaOcak", "Araba ocağın dibinde durdu: çocuk arabayı aldı, gözü yine düğmede. Tık tık tık!"), alip = "araba", nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "kapakCocuk", yazi = new Metin("kaza.kavanoz.kapakCocuk", "Kapağı oyuncak sandı, fırlattı, düğmeye uzandı: tık tık tık!"), nereye = "ocakDugmesi", yaklasma = 0.38f },
            };
        }
    }
}
