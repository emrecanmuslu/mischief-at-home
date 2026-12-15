using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bölüm 4 sonu ve Bölüm 5 başı (yeni liste 27–34, Tasarim/Bolum_Yeniden_Tasarim.md §3d, 2026-12-14): yeni varlıklar (kitaplık, alçak
    /// gardırop, uçurtma, küçük top, uçurtma zinciri, küçük halı, boya ayak izleri) ve iki yeni seviye: 28 Yn28_Ucurtma (zincirleme tepki,
    /// sistem 10), 30 Yn30_Izler (Ters Gün, boya izi sistem 11 + anne sayacı). 27 (Sv28), 29 (Sv29), 31 (Sv20), 32F (Sv32), 33 (Sv33),
    /// 34 (Sv38) kendi dosyalarında yerinde düzenlendi. Simgeler: Araclar/Arayuz/b45_simge.py (b4Ucurtma, b4Ayak).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Color B45Ceviz = new(0.56f, 0.40f, 0.28f), B45CevizKoyu = new(0.42f, 0.29f, 0.20f), B45Mese = new(0.74f, 0.58f, 0.40f),
            B45Boya = new(0.13f, 0.29f, 0.70f), B45Kilim = new(0.70f, 0.36f, 0.28f);

        static void Bolum4Prefablari()
        {
            foreach (var ad in new[] { "b4Ucurtma", "b4Ayak" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Kurucu] simge yok: " + yol); continue; }
                AssetDatabase.ImportAsset(yol);
                SpriteAyarlaYol(yol);
            }
            izTaban = null;
            KitaplikKur(); GardiropKur(); UcurtmaKur(); KucukTopKur(); UcurtmaZinciriKur(); KucukHaliKur(); BoyaIzleriKur();
        }

        // ------------------------------------------------------------------ Seviye 28 varlıkları
        /// Kitaplık (0,8 x 1,25 m): altta 0,38 m boyunda, 0,6 m derin kapaklı dolap (çocuğun basamağı), üstünde 0,28 m derin açık raflar
        /// (iki raf, renkli kitaplar). Kök tabanın ortası; arkası +z (duvara dayanır). Kimlik "kitaplik" (kaza hedefi, Yakından bak).
        static void KitaplikKur()
        {
            var k = new GameObject("Kitaplik").transform;
            const float W = 0.8f, H = 1.25f, altH = 0.38f, altD = 0.6f, ustD = 0.28f, t = 0.025f;
            float ustZ = altD / 2 - ustD / 2, ustH = H - altH;
            // alt dolap: gövde, iki kapak, topuzlar, süpürgelik
            Kutu(k, "Alt", new Vector3(W, altH - 0.04f, altD), 0.06f, KM.Ahsap, B45Ceviz, new Vector3(0, 0.04f + (altH - 0.04f) / 2, 0), true);
            Kutu(k, "Supurge", new Vector3(W - 0.04f, 0.04f, altD - 0.04f), 0.1f, KM.Duz, B45CevizKoyu, new Vector3(0, 0.02f, 0), true);
            foreach (int x in new[] { -1, 1 })
            {
                Kutu(k, "Kapak", new Vector3(W / 2 - 0.035f, altH - 0.1f, 0.014f), 0.15f, KM.Ahsap, B45Mese, new Vector3(x * W / 4, 0.04f + (altH - 0.04f) / 2, -altD / 2 - 0.006f));
                Kutu(k, "Topuz", new Vector3(0.03f, 0.03f, 0.02f), 0.5f, KM.Plastik, Pirinc, new Vector3(x * 0.05f, 0.24f, -altD / 2 - 0.02f));
            }
            // üst raflar: arkalık, yanlar, tepe, iki raf tahtası
            Kutu(k, "Arkalik", new Vector3(W, ustH, t), 0.05f, KM.Ahsap, B45CevizKoyu, new Vector3(0, altH + ustH / 2, altD / 2 - t / 2), true);
            foreach (int x in new[] { -1, 1 })
                Kutu(k, "Yan", new Vector3(t, ustH, ustD), 0.1f, KM.Ahsap, B45Ceviz, new Vector3(x * (W / 2 - t / 2), altH + ustH / 2, ustZ), true);
            Kutu(k, "Tepe", new Vector3(W + 0.02f, t, ustD + 0.02f), 0.15f, KM.Ahsap, B45Ceviz, new Vector3(0, H - t / 2, ustZ - 0.01f), true);
            float[] raflar = { altH + 0.3f, altH + 0.6f };
            foreach (float y in raflar)
                Kutu(k, "Raf", new Vector3(W - 2 * t, t, ustD - t), 0.1f, KM.Ahsap, B45Ceviz, new Vector3(0, y, ustZ - t / 2), true);
            // kitaplar: her katta soldan sağa farklı boy ve renkte sırt sırta dizili (bir yerde eğik duran kitap)
            Color[] renk = { new(0.74f, 0.36f, 0.30f), new(0.36f, 0.52f, 0.62f), new(0.86f, 0.70f, 0.38f), new(0.42f, 0.58f, 0.40f), new(0.62f, 0.44f, 0.58f), new(0.90f, 0.84f, 0.72f) };
            float[] tabanlar = { altH, raflar[0] + t / 2, raflar[1] + t / 2 };
            int r = 0;
            for (int kat = 0; kat < 3; kat++)
            {
                float x = -W / 2 + t + 0.01f, ust = kat < 2 ? (kat == 0 ? raflar[0] - t / 2 : raflar[1] - t / 2) : H - t;
                int adet = kat == 1 ? 6 : 8;
                for (int i = 0; i < adet; i++)
                {
                    float kal = 0.035f + ((i * 7 + kat * 3) % 4) * 0.008f, boy = Mathf.Min(ust - tabanlar[kat] - 0.03f, 0.2f + ((i * 5 + kat) % 3) * 0.035f);
                    if (x + kal > W / 2 - t - 0.01f) break;
                    Kutu(k, "Kitap", new Vector3(kal, boy, 0.18f), 0.12f, KM.Duz, renk[r++ % renk.Length], new Vector3(x + kal / 2, tabanlar[kat] + boy / 2, ustZ + 0.02f));
                    x += kal + 0.004f;
                }
            }
            Carpisma(k, "Kapak", "Topuz", "Kitap", "Supurge");
            var e = k.gameObject.AddComponent<Etkilesimli>(); e.kimlik = "kitaplik";
            Kaydet(k, "Mobilya/Kitaplik");
        }

        /// Alçak gardırop (0,9 x 1,25 x 0,5 m, kitaplıkla aynı boy): iki kanat, pirinç kulplar, tepede taç pervazı. Kök tabanın ortası.
        static void GardiropKur()
        {
            var k = new GameObject("Gardirop").transform;
            const float W = 0.9f, H = 1.25f, D = 0.5f;
            Color govde = new(0.80f, 0.68f, 0.50f), kanat = new(0.86f, 0.75f, 0.58f);
            Kutu(k, "Govde", new Vector3(W, H - 0.06f, D), 0.06f, KM.Ahsap, govde, new Vector3(0, 0.03f + (H - 0.06f) / 2, 0), true);
            Kutu(k, "Supurge", new Vector3(W - 0.04f, 0.05f, D - 0.04f), 0.1f, KM.Duz, B45CevizKoyu, new Vector3(0, 0.025f, 0), true);
            Kutu(k, "Tac", new Vector3(W + 0.03f, 0.04f, D + 0.02f), 0.2f, KM.Ahsap, govde * 0.9f, new Vector3(0, H - 0.02f, -0.005f), true);
            foreach (int x in new[] { -1, 1 })
            {
                Kutu(k, "Kanat", new Vector3(W / 2 - 0.03f, H - 0.2f, 0.016f), 0.12f, KM.Ahsap, kanat, new Vector3(x * W / 4, 0.03f + (H - 0.06f) / 2, -D / 2 - 0.007f));
                Kutu(k, "Cerceve", new Vector3(W / 2 - 0.12f, H - 0.42f, 0.006f), 0.2f, KM.Duz, govde, new Vector3(x * W / 4, 0.03f + (H - 0.06f) / 2, -D / 2 - 0.017f));
                Kutu(k, "Kulp", new Vector3(0.018f, 0.12f, 0.02f), 0.5f, KM.Plastik, Pirinc, new Vector3(x * 0.04f, 0.68f, -D / 2 - 0.026f));
            }
            Carpisma(k, "Kanat", "Cerceve", "Kulp", "Supurge");
            Kaydet(k, "Mobilya/Gardirop");
        }

        /// Uçurtma (baklava, 45 cm): keçe yelken (kiremit, ortada krem baklava), çapraz iki çıta, arka uçtan uzanan kurdele kuyruk ve iki
        /// fiyonk. Düz yatar (yelken xz düzleminde); uç +x, kuyruk -x. Kimlik "ucurtma"; seviyede kilitli başlar (sıkışık: elle alınmaz).
        static void UcurtmaKur()
        {
            var k = new GameObject("Ucurtma").transform;
            Color yelken = new(0.80f, 0.40f, 0.32f), desen = new(0.95f, 0.88f, 0.70f), cita = new(0.62f, 0.46f, 0.30f), kurdele = new(0.36f, 0.52f, 0.70f), fiyonk = new(0.92f, 0.74f, 0.34f);
            Kutu(k, "Yelken", new Vector3(0.32f, 0.012f, 0.32f), 0.15f, KM.Duz, yelken, new Vector3(0, 0.008f, 0), true).transform.localEulerAngles = new Vector3(0, 45f, 0);
            Kutu(k, "Desen", new Vector3(0.15f, 0.004f, 0.15f), 0.2f, KM.Duz, desen, new Vector3(0, 0.016f, 0)).transform.localEulerAngles = new Vector3(0, 45f, 0);
            Kutu(k, "CitaUzun", new Vector3(0.45f, 0.01f, 0.012f), 0.4f, KM.Ahsap, cita, new Vector3(0, 0.021f, 0));
            Kutu(k, "CitaKisa", new Vector3(0.012f, 0.01f, 0.45f), 0.4f, KM.Ahsap, cita, new Vector3(0, 0.021f, 0));
            // kuyruk: arka uçtan (-x) zikzak kurdele parçaları ve iki fiyonk
            var p = new Vector3(-0.225f, 0.006f, 0);
            for (int i = 0; i < 5; i++)
            {
                var n = p + new Vector3(-0.075f, 0, (i % 2 == 0 ? 1 : -1) * 0.03f);
                var parca = Kutu(k, "Kurdele", new Vector3(Vector3.Distance(p, n) + 0.006f, 0.004f, 0.016f), 0.4f, KM.Duz, kurdele, (p + n) * 0.5f);
                parca.transform.localEulerAngles = new Vector3(0, -Mathf.Atan2(n.z - p.z, n.x - p.x) * Mathf.Rad2Deg, 0);
                if (i == 1 || i == 3)
                    foreach (int s in new[] { -1, 1 })
                        Kutu(k, "Fiyonk", new Vector3(0.022f, 0.008f, 0.034f), 0.45f, KM.Duz, fiyonk, n + new Vector3(0, 0.002f, s * 0.022f)).transform.localEulerAngles = new Vector3(0, s * 25f, 0);
                p = n;
            }
            var e = KucukEsya(k, "ucurtma", new Vector3(0, 0.014f, 0), new Vector3(0.45f, 0.03f, 0.45f), 0.26f, 0.12f, FizikMalzemesi("Kumas", 0.05f, 0.9f), yelken);
            e.tutus = SurukleEsya.TutusTuru.TekEl;
            Kaydet(k, "Esya/Ucurtma");
        }

        /// Küçük lastik top (12 cm): mavi, sarı ve krem iki şerit. Kimlik "top" (Seviye 28: rampaya konur). Kök tabanda.
        static void KucukTopKur()
        {
            var k = new GameObject("KucukTop").transform;
            Color mavi = new(0.36f, 0.56f, 0.78f);
            Kutu(k, "Top", new Vector3(0.12f, 0.12f, 0.12f), 0.5f, KM.Plastik, mavi, new Vector3(0, 0.06f, 0), true);
            Kutu(k, "Serit1", new Vector3(0.123f, 0.032f, 0.123f), 0.5f, KM.Plastik, new Color(0.96f, 0.80f, 0.36f), new Vector3(0, 0.06f, 0));
            Kutu(k, "Serit2", new Vector3(0.032f, 0.123f, 0.123f), 0.5f, KM.Plastik, new Color(0.97f, 0.94f, 0.86f), new Vector3(0, 0.06f, 0));
            var col = k.gameObject.AddComponent<SphereCollider>(); col.center = new Vector3(0, 0.06f, 0); col.radius = 0.06f;
            col.sharedMaterial = FizikMalzemesi("BahceTopu", 0.7f, 0.5f);
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = col.center; tut.radius = 0.14f;
            var rb = Govde(k, 0.08f); rb.angularDamping = 0.3f;
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "top"; s.yaricap = 0.06f; s.boy = 0.12f; s.izBoyu = 0.16f; s.kaldirma = 0.05f;
            s.hoplama = 3f; s.parcaRengi = mavi; s.tutus = SurukleEsya.TutusTuru.TekEl;
            Kaydet(k, "Oyuncak/KucukTop");
        }

        /// Uçurtma zinciri (sistem 10): kitaplığın tepesine konur (kök tepe yüzeyinin ortası, +x gardıroba doğru). Solda iki kitaplık
        /// desteğe yaslanan tahta rampa (yan rayları, üst ucunda topu tutan takoz ve kalıcı yuva "rampa"), sağa doğru beş dik kitap
        /// (her biri sağ alt kenarındaki menteşeye bağlı). Uçurtmanın kenar ve iniş noktaları seviyede verilir (Zincir.kenar/inis).
        static void UcurtmaZinciriKur()
        {
            var k = new GameObject("UcurtmaZinciri").transform;
            Color tahta = new(0.82f, 0.68f, 0.48f), ray = new(0.70f, 0.52f, 0.34f);
            // destek: iki yatık kitap
            Kutu(k, "Destek", new Vector3(0.13f, 0.09f, 0.17f), 0.12f, KM.Duz, new Color(0.42f, 0.50f, 0.66f), new Vector3(-0.33f, 0.045f, 0), true);
            Kutu(k, "Destek", new Vector3(0.12f, 0.09f, 0.16f), 0.12f, KM.Duz, new Color(0.74f, 0.40f, 0.32f), new Vector3(-0.33f, 0.135f, 0.005f), true);
            // rampa: üst ucu (-0,37; 0,2) desteğin üstünde, alt ucu (-0,11; 0,01) tepe yüzeyinde
            Vector3 ust = new(-0.37f, 0.192f, 0), alt = new(-0.11f, 0.006f, 0);
            float boy = Vector3.Distance(ust, alt), aci = Mathf.Atan2(ust.y - alt.y, alt.x - ust.x) * Mathf.Rad2Deg;
            var rampa = Bos("Rampa", k, (ust + alt) * 0.5f, 0); rampa.localEulerAngles = new Vector3(0, 0, -aci);
            Kutu(rampa, "Tahta", new Vector3(boy + 0.02f, 0.012f, 0.1f), 0.2f, KM.Ahsap, tahta, Vector3.zero, true);
            foreach (int s in new[] { -1, 1 })
                Kutu(rampa, "Ray", new Vector3(boy + 0.02f, 0.022f, 0.012f), 0.3f, KM.Ahsap, ray, new Vector3(0, 0.016f, s * 0.056f));
            Kutu(k, "Takoz", new Vector3(0.02f, 0.05f, 0.1f), 0.3f, KM.Ahsap, ray, new Vector3(-0.39f, 0.215f, 0));
            // top yuvası: rampanın üst ucunda (kalıcı: konan top kilitlenir, zincir onu yuvarlar)
            var y = Ekle<Yuva>(k, "RampaYeri", new Vector3(-0.33f, 0.236f, 0)); y.kimlik = "rampa"; y.kabul = new[] { "top" }; y.kalici = true; y.yaricap = 0.3f;
            y.isaret = B4Halka(y.transform, new Vector3(0, 0.01f, 0), 0.35f);
            // topun yolu: rampa dibi, ilk kitabın önü
            var yol = new List<Transform> { y.transform, Bos("YolAlt", k, new Vector3(-0.08f, 0.066f, 0), 0), Bos("YolKitap", k, new Vector3(-0.035f, 0.066f, 0), 0) };
            // kitaplar: 3,5 cm kalın, 20 cm boy, 8 cm arayla; menteşe sağ alt kenarda
            Color[] renk = { new(0.42f, 0.58f, 0.40f), new(0.86f, 0.70f, 0.38f), new(0.62f, 0.44f, 0.58f), new(0.36f, 0.52f, 0.62f), new(0.74f, 0.36f, 0.30f) };
            var kitaplar = new List<Transform>();
            for (int i = 0; i < 5; i++)
            {
                float x = 0.03f + i * 0.08f;
                var m = Bos("Mentese" + i, k, new Vector3(x + 0.0175f, 0, 0), 0);
                Kutu(m, "Kitap", new Vector3(0.035f, 0.2f, 0.15f), 0.12f, KM.Duz, renk[i], new Vector3(-0.0175f, 0.1f, 0), true);
                Kutu(m, "Sirt", new Vector3(0.037f, 0.025f, 0.152f), 0.12f, KM.Duz, renk[i] * 0.8f, new Vector3(-0.0175f, 0.15f, 0));
                kitaplar.Add(m);
            }
            var z = k.gameObject.AddComponent<Zincir>(); z.rampa = y; z.yol = yol.ToArray(); z.kitaplar = kitaplar.ToArray();
            // Seviye 28 yerleşimine göre (zincir kitaplığın tepesinde, gardırop sağında): uçurtma gardırobun ön kenarından kayar,
            // odanın ortasına süzülür
            z.kenar = Bos("UcurtmaKenar", k, new Vector3(0.95f, 0.012f, -0.46f), 0);
            z.inis = Bos("UcurtmaInis", k, new Vector3(0.85f, -1.226f, -1.75f), 0);
            Kaydet(k, "Esya/UcurtmaZinciri");
        }

        // ------------------------------------------------------------------ Seviye 30 varlıkları
        /// Küçük halı (kilim, 0,95 x 0,65 m): kiremit zemin, krem kenar kuşağı, ortada lacivert ve hardal baklavalar, kısa kenarlarda
        /// püsküller. Kimlik "kilim" (Seviye 30: mavi izlerin üstüne serilir). Kök tabanda.
        static void KucukHaliKur()
        {
            var k = new GameObject("KucukHali").transform;
            const float W = 0.95f, D = 0.65f, h = 0.014f;
            Color krem = new(0.94f, 0.88f, 0.74f), lacivert = new(0.26f, 0.32f, 0.50f), hardal = new(0.86f, 0.66f, 0.30f);
            Kutu(k, "Zemin", new Vector3(W, h, D), 0.2f, KM.Duz, B45Kilim, new Vector3(0, h / 2, 0), true);
            foreach (int s in new[] { -1, 1 })
            {
                Kutu(k, "Kusak", new Vector3(W - 0.06f, 0.003f, 0.04f), 0.3f, KM.Duz, krem, new Vector3(0, h + 0.0015f, s * (D / 2 - 0.06f)));
                Kutu(k, "Kusak", new Vector3(0.04f, 0.003f, D - 0.16f), 0.3f, KM.Duz, krem, new Vector3(s * (W / 2 - 0.06f), h + 0.0015f, 0));
                for (int i = 0; i < 7; i++)
                    Kutu(k, "Puskul", new Vector3(0.03f, 0.008f, 0.012f), 0.4f, KM.Duz, krem, new Vector3(s * (W / 2 + 0.012f), 0.004f, -D / 2 + 0.08f + i * (D - 0.16f) / 6f));
            }
            for (int i = -1; i <= 1; i++)
            {
                Kutu(k, "Baklava", new Vector3(0.14f, 0.004f, 0.14f), 0.25f, KM.Duz, i == 0 ? lacivert : hardal, new Vector3(i * 0.24f, h + 0.002f, 0)).transform.localEulerAngles = new Vector3(0, 45f, 0);
                Kutu(k, "Ic", new Vector3(0.05f, 0.005f, 0.05f), 0.3f, KM.Duz, krem, new Vector3(i * 0.24f, h + 0.003f, 0)).transform.localEulerAngles = new Vector3(0, 45f, 0);
            }
            var e = KucukEsya(k, "kilim", new Vector3(0, h / 2 + 0.002f, 0), new Vector3(W, h + 0.006f, D), 0.3f, 0.5f, FizikMalzemesi("Kumas", 0.05f, 0.9f), B45Kilim);
            e.tutus = SurukleEsya.TutusTuru.Kucak; e.kaldirma = 0.06f; e.serme = true;
            Kaydet(k, "Esya/KucukHali");
        }

        static Mesh izTaban, izParmak; static Material izMalzeme;
        const float IzOlcek = 1.3f;

        /// Ayak izi ağları (bir kez kurulur, varlık olarak kaydedilir; bütün izler paylaşır): kabartılmış taban (topukta dar, belde
        /// hafif içe kıvrık, parmak tabanında geniş) ve oval parmak. x-y düzleminde, +y ileri.
        static void IzAglari()
        {
            const float L = 0.075f;
            var taban = new List<Vector2>();
            for (int i = 0; i < 40; i++)
            {
                float a = i * Mathf.PI * 2f / 40, y = Mathf.Sin(a) * L, f = (y + L) / (2 * L);
                float yari = Mathf.Lerp(0.03f, 0.047f, Mathf.SmoothStep(0, 1, f)) * (1f - 0.18f * Mathf.Exp(-Mathf.Pow((y + 0.005f) / 0.03f, 2)));
                taban.Add(new Vector2(Mathf.Cos(a) * yari, y));
            }
            var parmak = new List<Vector2>();
            for (int i = 0; i < 16; i++) { float a = i * Mathf.PI * 2f / 16; parmak.Add(new Vector2(Mathf.Cos(a) * 0.5f, Mathf.Sin(a) * 0.6f)); }
            izTaban = AgKaydet(MeshUretici.Kabart(taban, Vector2.zero, 0.004f, 0.0016f, 2), "B45_IzTaban");
            izParmak = AgKaydet(MeshUretici.Kabart(parmak, Vector2.zero, 0.2f, 0.08f, 2), "B45_IzParmak");
            izMalzeme = Lit("B45_MaviBoya", B45Boya, 0.55f, 0f);
        }

        static Mesh AgKaydet(Mesh ag, string ad)
        {
            ag.name = ad; string yol = $"{BhcAgKlasor}/{ad}.asset";
            AssetDatabase.DeleteAsset(yol); AssetDatabase.CreateAsset(ag, yol);
            return ag;
        }

        static void IzParca(Transform ust, string ad, Mesh ag, Vector3 yer, Vector3 olcek)
        {
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(ust, false); g.transform.localPosition = yer; g.transform.localScale = olcek;
            g.transform.localEulerAngles = new Vector3(90f, 0f, 0f); // çevre x-y düzleminde: yere yatır (ön yüz yukarı, +y ileri → +z)
            g.GetComponent<MeshFilter>().sharedMesh = ag;
            var mr = g.GetComponent<MeshRenderer>(); mr.sharedMaterial = izMalzeme;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = true;
        }

        /// Tek ayak izi (çıplak ayak, 15 cm; oyunda okunsun diye biraz iri): kabartılmış taban ve kavis çizen beş oval parmak; yerde ince
        /// kabartma (disk değil). Önü +z. İzler sol-sağ ayrımı yapmaz (havuz izleri iki ayağa da kullanılır).
        static Transform AyakIzi(Transform ust, string ad, Vector3 yer, float aci)
        {
            if (izTaban == null) IzAglari();
            var t = Bos(ad, ust, yer, 0); t.localEulerAngles = new Vector3(0, aci, 0);
            t.localScale = Vector3.one * IzOlcek; // 2026-12-14: telefonda küçük okunuyordu (taban 20 cm)
            IzParca(t, "Taban", izTaban, new Vector3(0, 0.002f, 0), Vector3.one);
            float[,] p = { { -0.03f, 0.09f, 0.02f }, { -0.011f, 0.098f, 0.024f }, { 0.009f, 0.097f, 0.021f }, { 0.026f, 0.091f, 0.018f }, { 0.04f, 0.081f, 0.015f } };
            for (int i = 0; i < 5; i++)
                IzParca(t, "Parmak", izParmak, new Vector3(p[i, 0], 0.002f, p[i, 1]), new Vector3(p[i, 2], p[i, 2], 0.02f));
            return t;
        }

        /// Boya izleri (sistem 11): halının üstüne konur (kök iz alanının ortası, halının yüzeyinde). Serbest yuva "izYeri" (0,9 x 0,6 m;
        /// küçük halıyı kabul eder), sağdan sola kıvrılan 8 hazır iz ve çocuğun yeni izleri için 14 gizli iz.
        static void BoyaIzleriKur()
        {
            var k = new GameObject("BoyaIzleri").transform;
            var y = k.gameObject.AddComponent<Yuva>(); y.kimlik = "izYeri"; y.serbest = true; y.alan = new Vector2(0.45f, 0.3f); y.kabul = new[] { "kilim", "yastik1", "yastik2", "yastik3" }; // minder de konabilir (yanlış: minder boyanır)
            y.isaret = B4Halka(k, new Vector3(0, 0.008f, 0), 1.1f);
            var hazir = new List<Transform>();
            // sağ önden sol arkaya kıvrılan yürüyüş: 0,22 m adım, sol-sağ 0,08 m açık
            Vector3[] iz = { new(0.40f, 0, -0.24f), new(0.30f, 0, -0.08f), new(0.18f, 0, -0.12f), new(0.10f, 0, 0.04f), new(-0.04f, 0, 0.02f), new(-0.10f, 0, 0.19f), new(-0.26f, 0, 0.16f), new(-0.32f, 0, 0.26f) };
            for (int i = 0; i < iz.Length; i++)
            {
                var ileri = i < iz.Length - 1 ? iz[i + 1] - iz[i] : iz[i] - iz[i - 1];
                hazir.Add(AyakIzi(k, "Iz" + i, iz[i], Mathf.Atan2(ileri.x, ileri.z) * Mathf.Rad2Deg));
            }
            var havuz = new List<Transform>();
            for (int i = 0; i < 14; i++) { var t = AyakIzi(k, "YeniIz" + i, Vector3.zero, 0); t.gameObject.SetActive(false); havuz.Add(t); }
            var b = k.gameObject.AddComponent<BoyaIzi>(); b.yuva = y; b.hazir = hazir.ToArray(); b.havuz = havuz.ToArray(); b.alan = new Vector2(0.9f, 0.6f);
            b.yanPay = 0.085f;
            Kaydet(k, "Esya/BoyaIzleri");
        }

        // ================================================================== Seviye 28: Uçurtma Kurtarma (yeni)
        /// Seviye 28 (Çocuk odası B · T2; L bölmesi kapı ve pencere yüzünden kalktı). Uçurtma alçak gardırobun tepesinde sıkışmış (elle alınmaz); çocuk kitaplığın alt dolabına
        /// tırmanıp uzanacak (kitaplar yağar). Aha (zincirleme tepki, sistem 10): sepetteki küçük topu kitaplığın tepesindeki rampanın üst
        /// ucuna koy → top yuvarlanır, kitaplar domino gibi devrilir, son kitap uçurtmayı iter, uçurtma süzülüp odanın ortasına iner; çocuk
        /// koşup alır. Yanlış: tabureyi vermek (kitaplığa dayayıp tırmanır). Ret: top, küp.
        static void Yn28Ucurtma(BolumVerisi b)
        {
            var ucurtma = B4Simge("b4Ucurtma"); var kalp = Sprite_("Simgeler/kalp");
            Color renk = new(0.80f, 0.40f, 0.32f), sevinc = new(0.92f, 0.70f, 0.34f);
            b.tur = BolumTuru.Sirali; b.ozel = BolumOzel.Normal; b.gece = false;
            b.gorev = new Metin("yn28.gorev", "Uçurtma dolabın tepesinde sıkıştı: çocuk kitaplığa tırmanacak!");
            b.gorevSimge = ucurtma;
            b.bitisYazisi = new Metin("yn28.bitis", "Top yuvarlandı, kitaplar devrildi, uçurtma süzüldü: çocuk yerden aldı!");
            b.oda = Prefab("Oda/CocukOdasi");
            b.kameraYeri = new Vector3(-1.8f, 2.45f, -1.8f); b.kameraAdi = new Metin("kam.cocukOdasi", "ÇOCUK ODASI · KAM 2"); b.odaSiniri = CocukOdasiSiniri;
            b.cocukElinde = null; b.odaDurumu = null;
            b.tema = T2;
            var kitaplik = new Vector3(0.55f, 0, 1.7f);
            var zincirYeri = kitaplik + new Vector3(0, 1.25f, 0.16f);
            b.yerlesimler = new[]
            {
                // L bölmesi yok (2026-12-14 sapma): arka duvarın solunda pencere ve perdeler, sağ önde kapı; sağ arka köşe mobilyaya kaldı
                // arka duvar, pencerenin sağı: kitaplık (alt dolabı basamak) ve aynı boyda alçak gardırop; kitaplığın tepesinde zincir,
                // gardıropta uçurtma
                new Yerlesim { prefab = Prefab("Mobilya/Kitaplik"), konum = kitaplik },
                new Yerlesim { prefab = Prefab("Esya/UcurtmaZinciri"), konum = zincirYeri },
                new Yerlesim { prefab = Prefab("Mobilya/Gardirop"), konum = new Vector3(1.43f, 0, 1.75f) },
                new Yerlesim { prefab = Prefab("Esya/Ucurtma"), konum = new Vector3(1.335f, 1.252f, 1.72f), aci = 180f, kilitli = true },
                // yatak sol duvarda önde; halı ortada, üstünde oyuncak sepeti (küçük top, küp); tabure pencerenin önünde
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = new Vector3(-1.38f, 0, -0.75f) },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(0.15f, 0.002f, -0.15f) },
                new Yerlesim { prefab = Prefab("Mobilya/B5_OyuncakSepeti"), konum = new Vector3(-0.25f, 0, -0.55f), aci = 15 },
                new Yerlesim { prefab = Prefab("Oyuncak/KucukTop"), konum = new Vector3(-0.38f, 0.1f, -0.55f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.12f, 0.11f, -0.52f), aci = 20 },
                new Yerlesim { prefab = Prefab("Esya/MtfTabure"), konum = new Vector3(-0.35f, 0, 1.0f), aci = -20 },
            };
            b.cocukYeri = new Vector3(0.2f, 0, -0.2f); b.cocukAci = 10f;
            b.ilkDurum = "ucurtma";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "ucurtma", niyetSimge = ucurtma, niyetRenk = renk, hedef = "kitaplik", yaklasma = 0.62f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kitapYagmuru",
                    gecisler = new[]
                    {
                        B4Dokun("ucurtma", "dustu", Sonuc.SonrakiDurum, "al"),
                        B4Koy("tabure", "cocuk", Sonuc.Kaza, kaza: "tabure", hemen: true),
                    },
                    istek = new[] { "ucurtma" },
                    ipucuAdimlari = new[] { new IpucuAdim("top", "rampa", new Metin("yn28.ipucu.top", "Sepetteki küçük topu kitaplığın tepesindeki rampanın üst ucuna koy.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("yn28.plan.al", "Uçurtma süzülüp yere indi! Kapmaya koşuyor."),
                    kimlik = "al", niyetSimge = kalp, niyetRenk = sevinc, hedef = "ucurtma", yaklasma = 0.4f, kosar = true,
                    varinca = Varis.Basari, varincaAl = "ucurtma", varisHareketi = "Sevinc", gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kitapYagmuru", yazi = new Metin("yn28.kaza.kitapYagmuru", "Kitaplığın dolabına çıktı, uçurtmaya uzandı: raflar sallandı, kitaplar yağmur gibi yağdı!"),
                    nereye = "kitaplik", yaklasma = 0.62f, tirmanYeri = kitaplik + new Vector3(0, 0.38f, -0.17f) },
                new Kaza { kimlik = "tabure", yazi = new Metin("yn28.kaza.tabure", "Tabureyi kitaplığa dayadı, üstüne çıktı: uçurtmayı çekti, kitaplar da peşinden geldi!"),
                    nereye = "kitaplik", yaklasma = 0.62f, tasi = "tabure" },
            };
        }

        // ================================================================== Seviye 30: Mavi Ayak İzleri (yeni, Ters Gün)
        /// Seviye 30 (Salon A · T5, Ters Gün, anne sayacı 20 sn). Çocuk bahçede boyayla oynamış: halıda mavi ayak izleri, ayakları hâlâ
        /// boyalı, kanepeye gidiyor. Yardım et (iki hamle, sıra serbest): havluyu ver (ayaklarını siler, yeni iz bırakmaz) ve küçük halıyı
        /// izlerin üstüne ser. Anne gelince "Ne güzel!" Yanlış: kanepe minderini izlerin üstüne koymak (minder mavi), geç kalmak (kanepe mavi),
        /// izleri açıkta bırakmak (anne görür).
        static void Yn30Izler(BolumVerisi b)
        {
            var ayak = B4Simge("b4Ayak"); var kalp = Sprite_("Simgeler/kalp");
            Color yesil = B4Yesil, boya = B45Boya;
            b.tur = BolumTuru.Zamanli; b.ozel = BolumOzel.TersGun; b.gece = false;
            b.gorev = new Metin("yn30.gorev", "Ters Gün! Bahçeden mavi ayaklarla geldi, anne geliyor: ona yardım et!");
            b.gorevSimge = ayak;
            b.bitisYazisi = new Metin("yn30.bitis", "Anne geldi: \"Ne güzel, halı da kanepe de tertemiz!\"");
            B3Salon(b);
            b.cocukElinde = null; b.odaDurumu = null;
            // halı lacivertti, mavi izler karışıyordu (2026-12-14): bu seviyede halı krem-bej
            var tema = T5; tema.hali = new Color(0.90f, 0.82f, 0.66f); b.tema = tema;
            b.anneSure = 20f; b.anneYeri = new Vector3(2.4f, 0f, -0.36f); // salon kapısı (sağ duvar)
            var kanepe = new Vector3(-0.55f, 0, 1.9f); // pencere perdesinin solunda
            b.yerlesimler = new[]
            {
                // salonun kendi halısı (üstü 0,026 m) ortada: izler halının üstünde
                new Yerlesim { prefab = Prefab("Esya/BoyaIzleri"), konum = new Vector3(0.2f, 0.027f, 0.15f) },
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = kanepe },
                Minder("KanepeMinderiSol", "yastik1", kanepe),
                Minder("KanepeMinderiSag", "yastik2", kanepe, 0f, 0.035f),
                new Yerlesim { prefab = Prefab("Mobilya/Koltuk"), konum = new Vector3(1.85f, 0, 1.0f), aci = 90 },
                Minder("KoltukMinderi", "yastik3", new Vector3(1.85f, 0, 1.0f), 90f),
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-2.1f, 0, 2.1f) },
                new Yerlesim { prefab = Prefab("Mobilya/Tablo"), konum = new Vector3(-0.55f, 1.45f, 2.45f) },
                // sağ arka köşede kapaklı dolap, üstünde katlı havlu; halının solunda küçük halı (kilim), önünde oyuncak sepeti
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(1.55f, 0, 2.15f) },
                new Yerlesim { prefab = Prefab("Esya/BahceHavlu"), konum = new Vector3(1.55f, 0.952f, 2.13f) },
                new Yerlesim { prefab = Prefab("Esya/KucukHali"), konum = new Vector3(-1.65f, 0.002f, 0.35f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/B5_OyuncakSepeti"), konum = new Vector3(-1.55f, 0, -0.6f), aci = 10 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-1.55f, 0.11f, -0.6f), aci = 10 },
            };
            b.cocukYeri = new Vector3(0.5f, 0, 0.0f); b.cocukAci = 320f;
            b.ilkDurum = "iz";

            var minder = new List<Gecis>();
            foreach (var m in new[] { "yastik1", "yastik2", "yastik3" }) minder.Add(B4Koy(m, "izYeri", Sonuc.Kaza, kaza: "minder", hemen: true));
            var g1 = new List<Gecis> { B4Koy("havlu", "cocuk", Sonuc.SonrakiDurum, "temiz", alir: true), B4Erken("kilim", "izYeri") };
            g1.AddRange(minder);
            var g2 = new List<Gecis> { B4Koy("kilim", "izYeri", Sonuc.SonrakiDurum, "hazir") };
            g2.AddRange(minder);
            var anneGordu = "anneGordu";
            b.durumlar = new[]
            {
                new Durum
                {
                    // boyalı ayakla kanepeye; yürüdükçe halıda yeni iz (BoyaIzi). Ağır çekim 12 sn: anne 20 sn'de gelir
                    kimlik = "iz", niyetSimge = ayak, niyetRenk = boya, hedef = "kanepe", yaklasma = 0.95f, hizCarpani = 0.55f,
                    agirCekim = 12f, agirCekimMesafe = 2.0f, varinca = Varis.Kaza, sureDolunca = "kanepe", anneKaza = anneGordu,
                    gecisler = g1.ToArray(), istek = new[] { "kurulan", "ort" },
                    ipucuAdimlari = new[] { new IpucuAdim("havlu", "cocuk", new Metin("yn30.ipucu.havlu", "Kapaklı dolabın üstündeki havluyu ona ver: ayaklarını silsin.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("yn30.plan.temiz", "Havluyla ayaklarını silecek! Ama halıdaki mavi izler hâlâ ortada: anne görecek!"),
                    kimlik = "temiz", niyetSimge = ayak, niyetRenk = yesil, hedef = "kanepe", yaklasma = 0.95f, hizCarpani = 0.8f,
                    varinca = Varis.Bekle, varisHareketi = "Ara", anneKaza = anneGordu,
                    gecisler = g2.ToArray(), istek = new[] { "ort" },
                    ipucuAdimlari = new[] { new IpucuAdim("kilim", "izYeri", new Metin("yn30.ipucu.kilim", "Küçük halıyı mavi izlerin üstüne ser.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("yn30.plan.hazir", "İzler halının altında, ayaklar temiz: anneyi bekliyor!"),
                    kimlik = "hazir", niyetSimge = kalp, niyetRenk = yesil, hedef = "kanepe", yaklasma = 0.95f, hizCarpani = 0.9f,
                    varinca = Varis.Bekle, varisHareketi = "Heyecan", gecisler = minder.ToArray(),
                    bitis = new Metin("yn30.bitis.hazir", "Anne geldi: \"Ne güzel! Bir de kilim sermişsin!\" Mavi izler aramızda kalsın."),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kanepe", yazi = new Metin("yn30.kaza.kanepe", "Boyalı ayaklarla kanepeye zıpladı: krem kanepe şimdi mavi benekli!"), nereye = "kanepe", yaklasma = 0.95f },
                new Kaza { kimlik = "anneGordu", yazi = new Metin("yn30.kaza.anneGordu", "Anne kapıda durdu: \"Bu mavi ayak izleri de kimin?\" Çocuk ıslık çalmaya başladı."), yaklasma = 0.5f },
                new Kaza { kimlik = "minder", yazi = new Metin("yn30.kaza.minder", "İzleri minderle örttü: boya mindere geçti, şimdi minder de mavi!"), yaklasma = 0.5f },
            };
        }
    }
}
