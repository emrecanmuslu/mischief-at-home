using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Mutfak (yeni oda) ve iki mutfak seviyesi (2026-12-13):
    ///  - Seviye 5 "Un yağmuru" (ilk zamanlı seviye): çocuk taburesini rafın altına çekip una tırmanacak.
    ///  - Seviye 9 "Kurabiye operasyonu" (zincirleme, 3 adım): kavanoz → tabure → ocak düğmesi.
    /// Ölçüler gerçek dünyadan (1 birim = 1 m): mutfak 4,5 x 4,5 m, tavan 2,7 m; tezgâh 0,9 m; buzdolabı 1,75 m;
    /// ocak 0,9 m; duvar rafı 1,55 m. Duvar öğeleri yalnız kameranın gördüğü iki duvarda (sağ +x, arka +z).
    /// Bütün mobilya kutu tarzında kodla kurulur (model indirme yok); eşyaların önü yerel -z, kökü tabanın ortası.
    /// Yardımcı adları "Mtf" ön eklidir (paralel çalışan öbür kurucu dosyalarıyla çakışmasın).
    /// </summary>
    public static partial class SahneKurucu
    {
        // ---------------- ölçüler ve renkler ----------------
        static readonly Vector4 MtfSinir = new(-2.25f, 2.25f, -2.25f, 2.25f);
        static readonly Vector3 MtfKamera = new(-2.05f, 2.5f, -2.05f);
        const float MtfTezgahBoy = 0.86f;                         // gövde; üstüne 4 cm tezgâh tahtası → 0,90 m
        const float MtfAra = (MtfTezgahBoy - 0.09f) / 3f;         // çekmece aralığı
        static readonly Color MtfDolapRengi = new(0.56f, 0.68f, 0.60f);   // adaçayı yeşili dolaplar
        static readonly Color MtfTezgahRengi = new(0.80f, 0.62f, 0.42f);  // ahşap tezgâh
        static readonly Color MtfBeyazEsya = new(0.95f, 0.93f, 0.87f);    // krem buzdolabı/ocak
        static readonly Color MtfMetal = new(0.72f, 0.73f, 0.75f);
        static readonly Color MtfSari = new(1f, 0.84f, 0.42f);            // ipucu işareti
        static readonly Color MtfUnRengi = new(0.98f, 0.97f, 0.94f);
        static readonly Color MtfKurabiyeRengi = new(0.82f, 0.55f, 0.30f);
        static readonly Color MtfKavanozRengi = new(0.80f, 0.90f, 0.90f);

        // yer grupları (erişim kuralı: 1,2 m üstü güvenli; ama taburesi olan çocuk tezgâh/dolap üstünden 1,55 m rafa da çıkar)
        static readonly string[] MtfGuvenliYerler = { "buzdolabi1", "buzdolabi2", "rafA1", "rafA2", "yuksek", "dolapKapali" };
        static readonly string[] MtfAlcakYerler = { "tezgah", "dolap", "alcak", "yer", "ocakUstu" };
        static readonly string[] MtfVerYerleri = { "cocuk", "yer", "alcak", "tezgah", "dolap" };

        // ================================================================== prefablar
        /// Mutfak odası + mutfak eşyaları. Ana ajan YeniPrefablariKur'dan (ya da IcerikKur'dan) bir kez çağırır.
        static void MutfakPrefablari()
        {
            MtfMutfakKur();
            MtfBuzdolabiKur(); MtfOcakKur(); MtfDuvarRafiKur();
            MtfTezgahKur("MtfTezgahCekmeceli", false); MtfTezgahKur("MtfTezgahKilitli", true);
            MtfTabureKur(); MtfUnPaketiKur(); MtfKarKuresiKur(); MtfZamanlayiciKur();
            MtfKavanozKur(); MtfKurabiyeKur(); MtfEkmekKutusuKur(); MtfDugmeKapagiKur(); MtfMiknatisKur(); MtfVanaKur();
            MtfTencereKur(); MtfTahtaKasikKur(); MtfElmaKur();
        }

        static Transform MtfIsaret(Yuva y, float boy) =>
            y.isaret = Kutu(y.transform, "Isaret", new Vector3(boy, 0.008f, boy), 0.5f, Kutu3B.Malzeme.Plastik, MtfSari, new Vector3(0, 0.004f, 0), false).transform;

        static Sprite MtfSimge(string ad, string yedek = "kurabiye")
        {
            var s = Sprite_("Simgeler/" + ad);
            return s != null ? s : Sprite_("Simgeler/" + yedek);
        }

        // ---------------- oda ----------------
        /// Mutfak: 4,5 x 4,5 m, tavan 2,7 m. Kamera tavan köşesinde (-2,05; 2,5; -2,05).
        /// Oda prefabında sabit olanlar: arka duvar boyunca lavabolu tezgâh (x 0,65..2,25), köşe dolgu, sağ duvarda baharat rafı,
        /// fayans şeridi, pencere (lavabonun üstünde), duvar saati, kapı (sağ duvar, önde), masa altına oval halı.
        static void MtfMutfakKur()
        {
            Color zemin = new(0.84f, 0.70f, 0.54f), duvarA = new(0.97f, 0.91f, 0.76f), duvarB = new(0.93f, 0.86f, 0.70f);
            Color koyu = new(0.52f, 0.36f, 0.26f), fayans = new(0.80f, 0.88f, 0.84f), derz = new(0.70f, 0.78f, 0.74f);
            var oda = new GameObject("Mutfak").transform;
            Kutu(oda, "Zemin", new Vector3(4.5f, 0.3f, 4.5f), 0.02f, Kutu3B.Malzeme.Duz, zemin, new Vector3(0, -0.15f, 0), true);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, 2.7f, 4.8f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(2.4f, 1.35f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(4.5f, 2.7f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(0f, 1.35f, 2.4f), true);
            Kutu(oda, "DuvarSol", new Vector3(0.3f, 2.7f, 4.8f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(-2.4f, 1.35f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(4.5f, 2.7f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(0f, 1.35f, -2.4f), false);
            Kutu(oda, "Tavan", new Vector3(5.1f, 0.2f, 5.1f), 0.02f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.95f, 0.90f), new Vector3(0f, 2.8f, 0f), false);
            Kutu(oda, "Supurgelik", new Vector3(4.5f, 0.09f, 0.04f), 0.05f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0f, 0.045f, 2.23f), true);
            Kutu(oda, "Supurgelik2", new Vector3(0.04f, 0.09f, 4.5f), 0.05f, Kutu3B.Malzeme.Duz, koyu, new Vector3(2.23f, 0.045f, 0f), true);
            // fayans şeridi (tezgâh ile raf arası, 0,90–1,45 m) ve derzler
            Kutu(oda, "FayansArka", new Vector3(4.5f, 0.55f, 0.012f), 0.05f, Kutu3B.Malzeme.Plastik, fayans, new Vector3(0f, 1.175f, 2.244f), false);
            Kutu(oda, "FayansSag", new Vector3(0.012f, 0.55f, 2.6f), 0.05f, Kutu3B.Malzeme.Plastik, fayans, new Vector3(2.244f, 1.175f, 0.95f), false);
            for (int i = 1; i < 5; i++)
            {
                float y = 0.9f + i * 0.11f;
                Kutu(oda, "DerzArka" + i, new Vector3(4.5f, 0.006f, 0.004f), 0.1f, Kutu3B.Malzeme.Duz, derz, new Vector3(0f, y, 2.237f), false);
                Kutu(oda, "DerzSag" + i, new Vector3(0.004f, 0.006f, 2.6f), 0.1f, Kutu3B.Malzeme.Duz, derz, new Vector3(2.237f, y, 0.95f), false);
            }
            // kapı: görünen sağ duvarda, öne yakın (kural: duvar öğeleri yalnız görünen duvarlarda)
            Kutu(oda, "Kapi", new Vector3(0.06f, 2.0f, 0.85f), 0.05f, Kutu3B.Malzeme.Duz, new Color(0.95f, 0.93f, 0.88f), new Vector3(2.22f, 1.0f, -1.72f), false);
            Kutu(oda, "KapiKolu", new Vector3(0.07f, 0.05f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.85f, 0.70f, 0.35f), new Vector3(2.17f, 1.0f, -1.4f), false);
            // pencere arka duvarda, lavabonun üstünde
            Kutu(oda, "Pencere", new Vector3(1.0f, 0.9f, 0.08f), 0.08f, Kutu3B.Malzeme.Duz, new Color(0.62f, 0.85f, 0.96f), new Vector3(1.45f, 1.62f, 2.23f), false);
            Kutu(oda, "PencereCerceve", new Vector3(1.14f, 1.04f, 0.05f), 0.06f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(1.45f, 1.62f, 2.26f), false);
            // duvar saati (kare: disk yok) arka duvarda
            Kutu(oda, "Saat", new Vector3(0.3f, 0.3f, 0.04f), 0.2f, Kutu3B.Malzeme.Duz, MtfTezgahRengi, new Vector3(-0.1f, 2.15f, 2.23f), false);
            Kutu(oda, "SaatYuz", new Vector3(0.25f, 0.25f, 0.01f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.98f, 0.95f, 0.88f), new Vector3(-0.1f, 2.15f, 2.205f), false);
            Kutu(oda, "SaatAkrep", new Vector3(0.014f, 0.07f, 0.006f), 0.3f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(-0.1f, 2.18f, 2.197f), false);
            Kutu(oda, "SaatYelkovan", new Vector3(0.012f, 0.1f, 0.006f), 0.3f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(-0.07f, 2.15f, 2.196f), false).transform.localEulerAngles = new Vector3(0, 0, -90);

            // arka tezgâh (lavabolu, kapaklı; sabit): x 0,65..2,25
            var arka = Bos("ArkaTezgah", oda, new Vector3(1.45f, 0, 1.93f), 0);
            Govde(arka, 1.6f, MtfTezgahBoy, 0.6f, MtfDolapRengi);
            Kutu(arka, "TezgahUst", new Vector3(1.63f, 0.04f, 0.63f), 0.15f, Kutu3B.Malzeme.Duz, MtfTezgahRengi, new Vector3(0, MtfTezgahBoy + 0.02f, -0.005f), true);
            for (int i = 0; i < 4; i++)
            {
                float x = -0.6f + i * 0.4f;
                Kutu(arka, "DolapKapagi" + i, new Vector3(0.38f, MtfTezgahBoy - 0.1f, 0.02f), 0.12f, Kutu3B.Malzeme.Duz, MtfDolapRengi * 1.05f, new Vector3(x, 0.46f, -0.31f), false);
                Kutu(arka, "Kulp" + i, new Vector3(0.025f, 0.1f, 0.025f), 0.5f, Kutu3B.Malzeme.Plastik, Kulp, new Vector3(x + (i % 2 == 0 ? 0.14f : -0.14f), 0.66f, -0.335f), false);
            }
            Kutu(arka, "Lavabo", new Vector3(0.5f, 0.012f, 0.36f), 0.2f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0, MtfTezgahBoy + 0.045f, 0.02f), false);
            Kutu(arka, "LavaboIc", new Vector3(0.42f, 0.006f, 0.28f), 0.2f, Kutu3B.Malzeme.Plastik, MtfMetal * 0.7f, new Vector3(0, MtfTezgahBoy + 0.052f, 0.02f), false);
            Kutu(arka, "Musluk", new Vector3(0.035f, 0.24f, 0.035f), 0.4f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0, MtfTezgahBoy + 0.16f, 0.24f), false);
            Kutu(arka, "MuslukAgiz", new Vector3(0.03f, 0.03f, 0.17f), 0.4f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0, MtfTezgahBoy + 0.27f, 0.165f), false);
            var ty = Ekle<Yuva>(arka, "TezgahYeri", new Vector3(0, MtfTezgahBoy + 0.04f, 0)); ty.kimlik = "tezgah"; ty.serbest = true; ty.alan = new Vector2(0.78f, 0.28f);
            // köşe dolgusu (sağ tezgâh ile arka tezgâh arası)
            Kutu(oda, "KoseDolgu", new Vector3(0.6f, MtfTezgahBoy, 0.28f), 0.05f, Kutu3B.Malzeme.Duz, MtfDolapRengi, new Vector3(1.95f, MtfTezgahBoy / 2f, 1.49f), true);
            Kutu(oda, "KoseUst", new Vector3(0.62f, 0.04f, 0.3f), 0.15f, Kutu3B.Malzeme.Duz, MtfTezgahRengi, new Vector3(1.95f, MtfTezgahBoy + 0.02f, 1.49f), true);
            // baharat rafı (sağ duvar, 1,45 m; yuvası yok: buraya konan eşya "yuksek" sayılır)
            Kutu(oda, "BaharatRafi", new Vector3(0.2f, 0.03f, 0.9f), 0.15f, Kutu3B.Malzeme.Duz, MtfTezgahRengi, new Vector3(2.15f, 1.435f, 0.75f), true);
            foreach (float z in new[] { 0.42f, 1.08f })
                Kutu(oda, "BaharatDayanak", new Vector3(0.18f, 0.1f, 0.025f), 0.2f, Kutu3B.Malzeme.Duz, KoyuAhsap, new Vector3(2.16f, 1.37f, z), true);
            Color[] baharat = { new(0.85f, 0.38f, 0.29f), new(0.89f, 0.66f, 0.26f), new(0.45f, 0.62f, 0.35f), new(0.62f, 0.40f, 0.30f) };
            for (int i = 0; i < 4; i++)
                Kutu(oda, "Baharat" + i, new Vector3(0.06f, 0.1f, 0.06f), 0.3f, Kutu3B.Malzeme.Plastik, baharat[i], new Vector3(2.17f, 1.5f, 0.38f + i * 0.09f), true);
            // dolap kapakları çarpışır (yoksa sürüklenen eşyanın ışını içeri kaçar, eşya dolabın içine girer)
            Carpisma(oda, "Pencere", "Fayans", "Derz", "Saat", "Baharat", "Lavabo", "Musluk", "Kulp", "KapiKolu");
            // baharat rafı tahtası çarpışsın (eşya üstüne konabilsin): "Baharat" ön eki onu da dışarıda bıraktı
            foreach (var kb in oda.GetComponentsInChildren<Kutu3B>()) if (kb.name == "BaharatRafi" || kb.name == "BaharatDayanak") { kb.carpisma = true; kb.Kur(); }
            PencereSusu(oda, "Pencere_Salon", new Vector3(1.45f, 1.62f, 2.19f), new Vector2(1.0f, 0.9f), new Color(0.76f, 0.47f, 0.36f));
            MobilyaModeli(oda, "OvalHali", new Vector3(-0.7f, 0.002f, -0.4f), 0);
            var yer = Ekle<Yuva>(oda, "Yer", Vector3.zero); yer.kimlik = "yer"; yer.serbest = true; yer.alan = new Vector2(2.25f, 2.25f);
            Kaydet(oda, "Oda/Mutfak");
        }

        // ---------------- mobilya ----------------
        /// Buzdolabı (70 x 66 x 175 cm; önü -z). Üstü iki nokta yuva ("buzdolabi1", "buzdolabi2"): anne-babanın saklama yeri,
        /// çocuk (tabureyle bile ~1,55 m) yetişemez. Kapakta süs mıknatıslar ve çocuğun resmi (keşif: mıknatıs anahtar aralarında).
        static void MtfBuzdolabiKur()
        {
            var k = new GameObject("MtfBuzdolabi").transform;
            Kutu(k, "Ayak", new Vector3(0.66f, 0.04f, 0.58f), 0.1f, Kutu3B.Malzeme.Duz, new Color(0.35f, 0.33f, 0.32f), new Vector3(0, 0.02f, 0.02f), true);
            Kutu(k, "Govde", new Vector3(0.7f, 1.71f, 0.62f), 0.06f, Kutu3B.Malzeme.Plastik, MtfBeyazEsya, new Vector3(0, 0.895f, 0.02f), true);
            Kutu(k, "KapakUst", new Vector3(0.68f, 0.46f, 0.04f), 0.08f, Kutu3B.Malzeme.Plastik, MtfBeyazEsya * 1.02f, new Vector3(0, 1.5f, -0.31f), true);
            Kutu(k, "KapakAlt", new Vector3(0.68f, 1.18f, 0.04f), 0.08f, Kutu3B.Malzeme.Plastik, MtfBeyazEsya * 1.02f, new Vector3(0, 0.66f, -0.31f), true);
            Kutu(k, "Kol1", new Vector3(0.03f, 0.22f, 0.04f), 0.4f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0.27f, 1.38f, -0.35f), true);
            Kutu(k, "Kol2", new Vector3(0.03f, 0.4f, 0.04f), 0.4f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0.27f, 1.0f, -0.35f), true);
            // süs mıknatıslar + çocuğun resmi (dokunulmaz; mıknatıs anahtar bölüm yerleşimiyle aralarına konur)
            Kutu(k, "MiknatisKagit", new Vector3(0.2f, 0.24f, 0.004f), 0.1f, Kutu3B.Malzeme.Duz, new Color(0.99f, 0.98f, 0.95f), new Vector3(-0.12f, 0.95f, -0.332f), false);
            Kutu(k, "MiknatisResimGunes", new Vector3(0.05f, 0.05f, 0.003f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.98f, 0.80f, 0.30f), new Vector3(-0.07f, 1.02f, -0.335f), false);
            Kutu(k, "MiknatisResimEv", new Vector3(0.08f, 0.07f, 0.003f), 0.2f, Kutu3B.Malzeme.Duz, new Color(0.85f, 0.45f, 0.35f), new Vector3(-0.15f, 0.9f, -0.335f), false);
            Kutu(k, "MiknatisResimCim", new Vector3(0.18f, 0.025f, 0.003f), 0.2f, Kutu3B.Malzeme.Duz, new Color(0.45f, 0.70f, 0.40f), new Vector3(-0.12f, 0.85f, -0.335f), false);
            Kutu(k, "MiknatisTutucu", new Vector3(0.04f, 0.04f, 0.015f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.35f, 0.62f, 0.85f), new Vector3(-0.12f, 1.07f, -0.34f), false);
            Kutu(k, "MiknatisElma", new Vector3(0.05f, 0.05f, 0.016f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.86f, 0.28f, 0.25f), new Vector3(0.1f, 1.18f, -0.34f), false);
            Kutu(k, "MiknatisLimon", new Vector3(0.065f, 0.042f, 0.016f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.98f, 0.85f, 0.32f), new Vector3(0.14f, 1.06f, -0.34f), false);
            Kutu(k, "MiknatisHarf", new Vector3(0.04f, 0.055f, 0.014f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.49f, 0.42f, 0.66f), new Vector3(0.05f, 1.3f, -0.34f), false);
            Kutu(k, "MiknatisYildiz", new Vector3(0.05f, 0.05f, 0.014f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.92f, 0.55f, 0.25f), new Vector3(-0.02f, 1.12f, -0.34f), false).transform.localEulerAngles = new Vector3(0, 0, 45);
            Carpisma(k, "Miknatis");
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "buzdolabi";
            for (int i = 1; i <= 2; i++)
            {
                var y = Ekle<Yuva>(k, "Ust" + i, new Vector3(i == 1 ? -0.17f : 0.17f, 1.75f, 0.02f));
                y.kimlik = "buzdolabi" + i; y.yaricap = 0.18f;
                MtfIsaret(y, 0.2f);
            }
            Kaydet(k, "Mobilya/MtfBuzdolabi");
        }

        /// Ocak + fırın (60 x 60 x 90 cm; önü -z). Ön paneldeki dört düğmenin önü duvar yuvası "ocakDugmesi" (yalnız düğme
        /// kapağını kabul eder, kalıcı); üstü serbest yuva "ocakUstu". Izgaralar artı biçimli (disk yok).
        static void MtfOcakKur()
        {
            var k = new GameObject("MtfOcak").transform;
            Kutu(k, "Govde", new Vector3(0.6f, 0.88f, 0.58f), 0.05f, Kutu3B.Malzeme.Plastik, MtfBeyazEsya, new Vector3(0, 0.44f, 0.01f), true);
            Kutu(k, "Ust", new Vector3(0.6f, 0.02f, 0.6f), 0.1f, Kutu3B.Malzeme.Plastik, new Color(0.26f, 0.25f, 0.25f), new Vector3(0, 0.89f, 0), true);
            Color demir = new(0.18f, 0.17f, 0.17f);
            foreach (var (x, z) in new[] { (-0.14f, -0.14f), (0.14f, -0.14f), (-0.14f, 0.14f), (0.14f, 0.14f) })
            {
                Kutu(k, "Izgara", new Vector3(0.18f, 0.018f, 0.025f), 0.3f, Kutu3B.Malzeme.Plastik, demir, new Vector3(x, 0.909f, z), false);
                Kutu(k, "Izgara", new Vector3(0.025f, 0.018f, 0.18f), 0.3f, Kutu3B.Malzeme.Plastik, demir, new Vector3(x, 0.909f, z), false);
                Kutu(k, "IzgaraBas", new Vector3(0.05f, 0.022f, 0.05f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.35f, 0.33f, 0.32f), new Vector3(x, 0.905f, z), false);
            }
            Kutu(k, "FirinKapak", new Vector3(0.54f, 0.5f, 0.03f), 0.1f, Kutu3B.Malzeme.Plastik, MtfBeyazEsya * 1.02f, new Vector3(0, 0.38f, -0.295f), true);
            Kutu(k, "Cam", new Vector3(0.38f, 0.22f, 0.01f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.15f, 0.13f, 0.12f), new Vector3(0, 0.42f, -0.312f), false);
            Kutu(k, "FirinKol", new Vector3(0.42f, 0.025f, 0.035f), 0.4f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0, 0.68f, -0.33f), false);
            Kutu(k, "Pano", new Vector3(0.58f, 0.1f, 0.03f), 0.15f, Kutu3B.Malzeme.Plastik, new Color(0.86f, 0.85f, 0.82f), new Vector3(0, 0.82f, -0.29f), true);
            for (int i = 0; i < 4; i++)
                Kutu(k, "Dugme" + i, new Vector3(0.035f, 0.035f, 0.035f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.2f, 0.2f, 0.22f), new Vector3(-0.21f + i * 0.14f, 0.82f, -0.315f), false);
            Carpisma(k, "Izgara", "Cam", "FirinKol", "Dugme");
            // düğmelerin önü: düğme kapağı buraya takılır (priz kapağı gibi duvar yuvası)
            var y = Ekle<Yuva>(k, "DugmeYeri", new Vector3(0, 0.82f, -0.335f));
            y.kimlik = "ocakDugmesi"; y.duvar = true; y.kalici = true; y.yaricap = 0.22f; y.kabul = new[] { "dugmeKapagi" }; y.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(y.transform, false); isaret.localPosition = new Vector3(0, 0, -0.03f);
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = MtfSari;
            isaret.localScale = Vector3.one * 0.6f; y.isaret = isaret;
            var ust = Ekle<Yuva>(k, "UstYeri", new Vector3(0, 0.9f, 0)); ust.kimlik = "ocakUstu"; ust.serbest = true; ust.alan = new Vector2(0.27f, 0.27f);
            Kaydet(k, "Mobilya/MtfOcak");
        }

        /// Açık duvar rafı (100 x 25 cm, tek tahta, kök tahtanın üst yüzeyinin ortası; arkası +z). İki nokta yuva "rafA1", "rafA2";
        /// sağ ucunda süs baharat kavanozları. 1,55 m'ye asılır: çocuk yerden yetişemez, tabure + dolap üstünden yetişir.
        static void MtfDuvarRafiKur()
        {
            var k = new GameObject("MtfDuvarRafi").transform;
            Kutu(k, "Tahta", new Vector3(1.0f, 0.04f, 0.25f), 0.15f, Kutu3B.Malzeme.Duz, MtfTezgahRengi, new Vector3(0, -0.02f, 0), true);
            foreach (float x in new[] { -0.38f, 0.38f })
                Kutu(k, "Dayanak", new Vector3(0.03f, 0.15f, 0.2f), 0.2f, Kutu3B.Malzeme.Duz, KoyuAhsap, new Vector3(x, -0.115f, 0.02f), true);
            Kutu(k, "Kavanozcuk1", new Vector3(0.07f, 0.12f, 0.07f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.89f, 0.66f, 0.26f), new Vector3(0.43f, 0.06f, 0.03f), true);
            Kutu(k, "Kavanozcuk2", new Vector3(0.06f, 0.09f, 0.06f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.62f, 0.40f, 0.30f), new Vector3(0.43f, 0.045f, -0.06f), true);
            Carpisma(k, "Kavanozcuk");
            for (int i = 1; i <= 2; i++)
            {
                var y = Ekle<Yuva>(k, "Yer" + i, new Vector3(i == 1 ? -0.22f : 0.18f, 0, -0.01f));
                y.kimlik = "rafA" + i; y.yaricap = 0.19f;
                MtfIsaret(y, 0.18f);
            }
            Kaydet(k, "Mobilya/MtfDuvarRafi");
        }

        /// Çekmeceli tezgâh (120 x 60 x 90 cm; önü -z, kök tabanın ortası). Sol yarıda üç çekmece (yerel x -0,34; "mtfCekmece1" üst,
        /// "mtfCekmece2" orta, "mtfCekmece3" alt), sağ yarıda iki sabit kapak. Üstü serbest yuva "tezgah".
        /// Kilitli türde üst çekmecede mıknatıslı çocuk kilidi ("miknatisKilit"): yalnız mıknatıs anahtarla açılır (gerçek ürün).
        static void MtfTezgahKur(string ad, bool kilitli)
        {
            const float w = 1.2f, h = MtfTezgahBoy, d = 0.6f;
            var k = new GameObject(ad).transform;
            Govde(k, w, h, d, MtfDolapRengi, 0.06f + MtfAra, 0.06f + 2 * MtfAra);
            Kutu(k, "Bolme", new Vector3(0.02f, h - 0.06f, d - 0.02f), 0.1f, Kutu3B.Malzeme.Duz, MtfDolapRengi, new Vector3(-0.1f, (h + 0.06f) / 2f, 0), true);
            Kutu(k, "TezgahUst", new Vector3(w + 0.03f, 0.04f, d + 0.03f), 0.15f, Kutu3B.Malzeme.Duz, MtfTezgahRengi, new Vector3(0, h + 0.02f, -0.005f), true);
            for (int i = 0; i < 2; i++)
            {
                float x = 0.075f + i * 0.35f;
                Kutu(k, "DolapKapagi" + i, new Vector3(0.335f, h - 0.1f, 0.02f), 0.12f, Kutu3B.Malzeme.Duz, MtfDolapRengi * 1.05f, new Vector3(x, 0.06f + (h - 0.06f) / 2f, -d / 2f - 0.01f), true);
                Kutu(k, "KapakKulp" + i, new Vector3(0.025f, 0.1f, 0.025f), 0.5f, Kutu3B.Malzeme.Plastik, Kulp, new Vector3(i == 0 ? 0.21f : 0.29f, 0.62f, -d / 2f - 0.033f), false);
            }
            Carpisma(k, "KapakKulp");
            for (int i = 0; i < 3; i++)
            {
                var a = Cekmece(k, "mtfCekmece" + (3 - i), 0.46f, d, 0.06f + i * MtfAra + 0.008f, MtfAra - 0.012f, i % 2 == 0 ? MtfDolapRengi * 1.05f : MtfDolapRengi);
                a.transform.localPosition = new Vector3(-0.34f, 0, 0);
                if (kilitli && i == 2)
                {
                    var kl = KilitTak(a.gameObject, a.parca, new Vector3(0, MtfAra * 0.25f, -d / 2f - 0.002f), "miknatisKilit");
                    kl.anahtar = "miknatis"; kl.delik.kabul = new[] { "miknatis" };
                    // mıknatıs kilidi işareti: kilit plakasının yanında kırmızı U mıknatıs etiketi
                    Kutu(a.parca, "MiknatisEtiket", new Vector3(0.035f, 0.035f, 0.006f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.86f, 0.28f, 0.25f), new Vector3(0.06f, MtfAra * 0.25f, -d / 2f - 0.005f), false);
                }
            }
            var y = Ekle<Yuva>(k, "TezgahYeri", new Vector3(0, h + 0.04f, 0)); y.kimlik = "tezgah"; y.serbest = true; y.alan = new Vector2(0.56f, 0.28f);
            Kaydet(k, "Mobilya/" + ad);
        }

        /// Tezgâhın (konum, açı) çekmecesinin (0 alt, 1 orta, 2 üst) içindeki dünya noktası (eşyanın tabanı çekmece dibinde).
        static Vector3 MtfCekmeceIci(Vector3 tezgah, float aci, int cekmece, float x = 0f, float z = 0f, float yEk = 0f) =>
            tezgah + Quaternion.Euler(0, aci, 0) * new Vector3(-0.34f + x, 0.06f + cekmece * MtfAra + 0.008f + 0.022f + yEk, 0.015f + z);

        // ---------------- eşyalar ----------------
        /// Çocuk basamak taburesi (38 x 30 x 30 cm, ahşap üst, çamgöbeği yanlar). Çocuğun tırmanma aracı.
        static void MtfTabureKur()
        {
            var k = new GameObject("MtfTabure").transform;
            Color ust = new(0.86f, 0.70f, 0.48f), yan = new(0.37f, 0.58f, 0.53f);
            Kutu(k, "Ust", new Vector3(0.38f, 0.035f, 0.3f), 0.25f, Kutu3B.Malzeme.Duz, ust, new Vector3(0, 0.2825f, 0), true);
            Kutu(k, "TutmaYeri", new Vector3(0.1f, 0.006f, 0.03f), 0.4f, Kutu3B.Malzeme.Duz, ust * 0.55f, new Vector3(0, 0.3005f, 0), false);
            foreach (float x in new[] { -0.165f, 0.165f })
                Kutu(k, "Yan", new Vector3(0.03f, 0.265f, 0.28f), 0.2f, Kutu3B.Malzeme.Duz, yan, new Vector3(x, 0.1325f, 0), true);
            Kutu(k, "Kusak", new Vector3(0.3f, 0.04f, 0.02f), 0.3f, Kutu3B.Malzeme.Duz, yan, new Vector3(0, 0.08f, 0), true);
            var s = KucukEsya(k, "tabure", new Vector3(0, 0.15f, 0), new Vector3(0.38f, 0.3f, 0.3f), 0.26f, 1.2f, FizikMalzemesi("MtfAhsap", 0.1f, 0.7f), yan);
            s.kaldirma = 0.06f;
            Kaydet(k, "Esya/MtfTabure");
        }

        /// Un paketi (20 x 30 x 11 cm, kâğıt; 1 kg): sert düşerse patlar (bembeyaz keçe parçaları = "kar").
        static void MtfUnPaketiKur()
        {
            var k = new GameObject("MtfUnPaketi").transform;
            Color kagit = new(0.96f, 0.93f, 0.84f), etiket = new(0.42f, 0.60f, 0.78f), bugday = new(0.92f, 0.74f, 0.32f);
            Kutu(k, "Govde", new Vector3(0.2f, 0.27f, 0.11f), 0.12f, Kutu3B.Malzeme.Duz, kagit, new Vector3(0, 0.135f, 0), true);
            Kutu(k, "Kivrim", new Vector3(0.2f, 0.035f, 0.05f), 0.3f, Kutu3B.Malzeme.Duz, kagit * 0.95f, new Vector3(0, 0.285f, 0), true);
            Kutu(k, "Etiket", new Vector3(0.204f, 0.1f, 0.114f), 0.1f, Kutu3B.Malzeme.Duz, etiket, new Vector3(0, 0.13f, 0), false);
            for (int i = 0; i < 3; i++)
                Kutu(k, "Basak" + i, new Vector3(0.014f, 0.05f, 0.006f), 0.4f, Kutu3B.Malzeme.Duz, bugday, new Vector3(-0.025f + i * 0.025f, 0.13f, -0.059f), false).transform.localEulerAngles = new Vector3(0, 0, (i - 1) * -18f);
            var s = KucukEsya(k, "un", new Vector3(0, 0.15f, 0), new Vector3(0.2f, 0.3f, 0.11f), 0.2f, 1.0f, FizikMalzemesi("MtfKagit", 0.05f, 0.8f), MtfUnRengi);
            s.kirilgan = true; s.kaldirma = 0.06f;
            Kaydet(k, "Esya/MtfUnPaketi");
        }

        /// Plastik kar küresi (büyük boy, ~18 cm): gizli çözüm — çocuğun "kar yağdırma" isteğini güvenle karşılar.
        static void MtfKarKuresiKur()
        {
            var k = new GameObject("MtfKarKuresi").transform;
            Kutu(k, "Taban", new Vector3(0.12f, 0.035f, 0.12f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.80f, 0.32f, 0.28f), new Vector3(0, 0.0175f, 0), true);
            Kutu(k, "Kure", new Vector3(0.105f, 0.105f, 0.105f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.80f, 0.90f, 0.97f), new Vector3(0, 0.085f, 0), true);
            Kutu(k, "Kar", new Vector3(0.07f, 0.02f, 0.07f), 0.5f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(0, 0.045f, 0), false);
            foreach (var p in new[] { new Vector3(-0.03f, 0.11f, -0.035f), new Vector3(0.035f, 0.09f, -0.038f), new Vector3(0.005f, 0.13f, -0.03f) })
                Kutu(k, "Tane", new Vector3(0.012f, 0.012f, 0.008f), 0.5f, Kutu3B.Malzeme.Duz, Color.white, p, false);
            Kutu(k, "Kurdele", new Vector3(0.124f, 0.012f, 0.124f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.80f, 0.35f), new Vector3(0, 0.03f, 0), false);
            KucukEsya(k, "karKuresi", new Vector3(0, 0.07f, 0), new Vector3(0.12f, 0.14f, 0.12f), 0.1f, 0.15f, FizikMalzemesi("Plastik", 0.35f, 0.5f), new Color(0.80f, 0.90f, 0.97f));
            Buyut(k, 1.3f, 0.2f);
            Kaydet(k, "Oyuncak/MtfKarKuresi");
        }

        /// Domates biçimli mutfak zamanlayıcısı (dokunulur): kurunca zil çalar ("Dokunuldu zamanlayici → acik").
        static void MtfZamanlayiciKur()
        {
            var k = new GameObject("MtfZamanlayici").transform;
            Kutu(k, "Govde", new Vector3(0.09f, 0.08f, 0.09f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.88f, 0.34f, 0.27f), new Vector3(0, 0.04f, 0), true);
            Kutu(k, "Yaprak", new Vector3(0.05f, 0.014f, 0.05f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.42f, 0.66f, 0.36f), new Vector3(0, 0.084f, 0), false).transform.localEulerAngles = new Vector3(0, 45, 0);
            Kutu(k, "Kadran", new Vector3(0.06f, 0.012f, 0.004f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.98f, 0.95f, 0.88f), new Vector3(0, 0.05f, -0.046f), false);
            var kapali = Bos("Duruyor", k, Vector3.zero, 0);
            Kutu(kapali, "Ibre", new Vector3(0.006f, 0.03f, 0.004f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.25f, 0.2f, 0.18f), new Vector3(0, 0.045f, -0.049f), false);
            var acik = Bos("Caliyor", k, Vector3.zero, 0);
            Kutu(acik, "Ibre", new Vector3(0.006f, 0.03f, 0.004f), 0.3f, Kutu3B.Malzeme.Plastik, new Color(0.25f, 0.2f, 0.18f), new Vector3(0.008f, 0.045f, -0.049f), false).transform.localEulerAngles = new Vector3(0, 0, -60);
            foreach (float a in new[] { -35f, 35f })
                Kutu(acik, "Zil", new Vector3(0.035f, 0.007f, 0.007f), 0.4f, Kutu3B.Malzeme.Plastik, MtfSari, new Vector3(a < 0 ? -0.05f : 0.05f, 0.11f, 0), false).transform.localEulerAngles = new Vector3(0, 0, a);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.05f, 0); col.size = new Vector3(0.13f, 0.12f, 0.13f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "zamanlayici"; d.tekSefer = true;
            d.acikGorunum = acik.gameObject; d.kapaliGorunum = kapali.gameObject;
            Kaydet(k, "Esya/MtfZamanlayici");
        }

        /// Cam kurabiye kavanozu (26 cm, kırmızı kapak; kırılgan): Seviye 9'un hedefi.
        static void MtfKavanozKur()
        {
            var v = new GameObject("MtfKavanoz").transform;
            var g = Bos("Govde", v, Vector3.zero, 0).gameObject;
            g.AddComponent<MeshFilter>(); g.AddComponent<MeshRenderer>();
            var c = g.AddComponent<Canak3B>(); c.renk = MtfKavanozRengi;
            c.profil = new[] { new Vector2(0, 0), new Vector2(0.075f, 0), new Vector2(0.09f, 0.03f), new Vector2(0.092f, 0.19f), new Vector2(0.078f, 0.22f), new Vector2(0.062f, 0.232f), new Vector2(0.062f, 0.245f), new Vector2(0.05f, 0.245f) };
            c.Kur();
            Kutu(v, "Kapak", new Vector3(0.135f, 0.04f, 0.135f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.82f, 0.30f, 0.25f), new Vector3(0, 0.262f, 0), true);
            Kutu(v, "Tepe", new Vector3(0.04f, 0.025f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.82f, 0.30f, 0.25f), new Vector3(0, 0.29f, 0), false);
            Kutu(v, "Etiket", new Vector3(0.08f, 0.06f, 0.008f), 0.3f, Kutu3B.Malzeme.Duz, MtfKurabiyeRengi, new Vector3(0, 0.12f, -0.093f), false);
            foreach (var p in new[] { new Vector3(-0.02f, 0.13f, -0.098f), new Vector3(0.018f, 0.11f, -0.098f), new Vector3(0.005f, 0.135f, -0.098f) })
                Kutu(v, "Damla", new Vector3(0.012f, 0.012f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.38f, 0.24f, 0.15f), p, false);
            var col = v.gameObject.AddComponent<CapsuleCollider>(); col.center = new Vector3(0, 0.15f, 0); col.height = 0.3f; col.radius = 0.095f;
            col.sharedMaterial = FizikMalzemesi("Seramik", 0.08f, 0.6f);
            var tut = v.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.15f, 0); tut.radius = 0.22f;
            Govde(v, 1.0f);
            var s = v.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "kavanoz"; s.kirilgan = true; s.parcaRengi = MtfKurabiyeRengi;
            s.yaricap = 0.1f; s.boy = 0.3f; s.izBoyu = 0.3f; s.kaldirma = 0.06f; s.odaSiniri = MtfSinir;
            Kaydet(v, "Esya/MtfKavanoz");
        }

        /// Kurabiye adam (büyük boy ~19 cm; disk değil): gizli çözüm — tek kurabiye verilince plan biter.
        static void MtfKurabiyeKur()
        {
            var k = new GameObject("MtfKurabiye").transform;
            Color kr = MtfKurabiyeRengi, krema = new(0.99f, 0.97f, 0.93f);
            Kutu(k, "Govde", new Vector3(0.06f, 0.02f, 0.07f), 0.4f, Kutu3B.Malzeme.Duz, kr, new Vector3(0, 0.01f, 0), true);
            Kutu(k, "Bas", new Vector3(0.052f, 0.02f, 0.048f), 0.5f, Kutu3B.Malzeme.Duz, kr, new Vector3(0, 0.01f, 0.058f), true);
            Kutu(k, "Kollar", new Vector3(0.115f, 0.018f, 0.026f), 0.5f, Kutu3B.Malzeme.Duz, kr, new Vector3(0, 0.01f, 0.018f), false);
            Kutu(k, "Bacak1", new Vector3(0.026f, 0.018f, 0.055f), 0.5f, Kutu3B.Malzeme.Duz, kr, new Vector3(-0.02f, 0.01f, -0.05f), false).transform.localEulerAngles = new Vector3(0, -12, 0);
            Kutu(k, "Bacak2", new Vector3(0.026f, 0.018f, 0.055f), 0.5f, Kutu3B.Malzeme.Duz, kr, new Vector3(0.02f, 0.01f, -0.05f), false).transform.localEulerAngles = new Vector3(0, 12, 0);
            foreach (var p in new[] { new Vector3(-0.012f, 0.021f, 0.065f), new Vector3(0.012f, 0.021f, 0.065f), new Vector3(0, 0.021f, 0.012f), new Vector3(0, 0.021f, -0.008f) })
                Kutu(k, "Krema", new Vector3(0.009f, 0.004f, 0.009f), 0.5f, Kutu3B.Malzeme.Plastik, krema, p, false);
            var s = KucukEsya(k, "kurabiye", new Vector3(0, 0.01f, 0.01f), new Vector3(0.115f, 0.022f, 0.16f), 0.09f, 0.04f, FizikMalzemesi("Kumas", 0.05f, 0.9f), kr);
            s.hoplama = 1.6f;
            Buyut(k, 1.2f, 0.05f);
            Kaydet(k, "Esya/MtfKurabiye");
        }

        /// Ahşap ekmek kutusu (36 x 24 x 22 cm): dokununca kapağı kalkar; içinden kurabiye adam havaya süzülür (keşif).
        static void MtfEkmekKutusuKur()
        {
            var k = new GameObject("MtfEkmekKutusu").transform;
            Color renk = new(0.70f, 0.50f, 0.32f), kapak = new(0.78f, 0.58f, 0.38f);
            Kutu(k, "Taban", new Vector3(0.36f, 0.02f, 0.24f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, 0.01f, 0), true);
            Kutu(k, "DuvarOn", new Vector3(0.36f, 0.16f, 0.02f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, 0.09f, -0.11f), true);
            Kutu(k, "DuvarArka", new Vector3(0.36f, 0.16f, 0.02f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, 0.09f, 0.11f), true);
            Kutu(k, "DuvarSol", new Vector3(0.02f, 0.16f, 0.24f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(-0.17f, 0.09f, 0), true);
            Kutu(k, "DuvarSag", new Vector3(0.02f, 0.16f, 0.24f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0.17f, 0.09f, 0), true);
            Kutu(k, "Ekmek", new Vector3(0.1f, 0.05f, 0.02f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.92f, 0.72f, 0.42f), new Vector3(0, 0.1f, -0.123f), false);
            Carpisma(k, "Ekmek");
            var kapali = Kutu(k, "KapakKapali", new Vector3(0.37f, 0.06f, 0.25f), 0.4f, Kutu3B.Malzeme.Duz, kapak, new Vector3(0, 0.2f, 0), true);
            var acikM = new GameObject("KapakAcik").transform; acikM.SetParent(k, false); acikM.localPosition = new Vector3(0, 0.2f, 0.125f); acikM.localEulerAngles = new Vector3(-105, 0, 0);
            Kutu(acikM, "Kapak", new Vector3(0.37f, 0.06f, 0.25f), 0.4f, Kutu3B.Malzeme.Duz, kapak, new Vector3(0, 0, -0.125f), true);
            var kc = kapali.gameObject.AddComponent<BoxCollider>(); kc.size = new Vector3(0.37f, 0.07f, 0.25f);
            var dt = kapali.gameObject.AddComponent<SphereCollider>(); dt.isTrigger = true; dt.radius = 0.2f; dt.center = new Vector3(0, -0.04f, 0);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "ekmekKutusu"; d.tekSefer = true; d.icindekiler = new[] { "kurabiye" };
            d.kapaliGorunum = kapali.gameObject; d.acikGorunum = acikM.gameObject;
            Kaydet(k, "Esya/MtfEkmekKutusu");
        }

        /// Ocak düğme kapağı (şeffaf plastik, dört düğmeyi birden örter; 50 x 9 cm). Kök arka yüzün ortası (ocağa yaslanan yüz).
        static void MtfDugmeKapagiKur()
        {
            var k = new GameObject("MtfDugmeKapagi").transform;
            Color renk = new(0.82f, 0.92f, 0.96f);
            Kutu(k, "Kapak", new Vector3(0.5f, 0.09f, 0.045f), 0.3f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0, -0.025f), true);
            Kutu(k, "Mandal", new Vector3(0.06f, 0.025f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, MtfSari, new Vector3(0.18f, 0.035f, -0.05f), false);
            Kutu(k, "Cocuk", new Vector3(0.035f, 0.035f, 0.004f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.45f, 0.70f, 0.48f), new Vector3(-0.18f, 0, -0.049f), false);
            var s = KucukEsya(k, "dugmeKapagi", new Vector3(0, 0, -0.025f), new Vector3(0.5f, 0.09f, 0.045f), 0.16f, 0.15f, FizikMalzemesi("Plastik", 0.35f, 0.5f), renk);
            s.izBoyu = 0.5f; s.hoplama = 1.6f;
            Kaydet(k, "Esya/MtfDugmeKapagi");
        }

        /// Mıknatıslı çocuk kilidinin anahtarı (büyük boy 8 x 11 cm, mavi): buzdolabı kapağında süs mıknatısların arasında
        /// yapışık durur (yerinde sabit; tutulunca serbest). Kök arka yüzün ortası.
        static void MtfMiknatisKur()
        {
            var k = new GameObject("MtfMiknatis").transform;
            Color mavi = new(0.30f, 0.62f, 0.85f);
            Kutu(k, "Govde", new Vector3(0.06f, 0.08f, 0.016f), 0.35f, Kutu3B.Malzeme.Plastik, mavi, new Vector3(0, 0, -0.008f), true);
            Kutu(k, "AnahtarBas", new Vector3(0.022f, 0.022f, 0.004f), 0.5f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(0, 0.018f, -0.018f), false);
            Kutu(k, "AnahtarSap", new Vector3(0.008f, 0.03f, 0.004f), 0.3f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(0, -0.012f, -0.018f), false);
            Kutu(k, "AnahtarDis", new Vector3(0.012f, 0.006f, 0.004f), 0.3f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(0.008f, -0.022f, -0.018f), false);
            var s = KucukEsya(k, "miknatis", new Vector3(0, 0, -0.008f), new Vector3(0.06f, 0.08f, 0.016f), 0.09f, 0.04f, FizikMalzemesi("Plastik", 0.35f, 0.5f), mavi);
            s.yerindeSabit = true; s.boy = 0.08f; s.izBoyu = 0.12f;
            Buyut(k, 1.4f, 0.05f);
            Kaydet(k, "Esya/MtfMiknatis");
        }

        /// Doğalgaz vanası (arka duvarda, 1,35 m; çocuk yetişemez): sarı kol boruya paralelse açık, dikse kapalı.
        /// Dokununca kapanır ("Dokunuldu vana → kapali"). Kök duvar yüzeyi, önü -z.
        static void MtfVanaKur()
        {
            var k = new GameObject("MtfVana").transform;
            Color boru = new(0.86f, 0.80f, 0.40f), kol = new(0.98f, 0.80f, 0.22f);
            Kutu(k, "Boru", new Vector3(0.03f, 0.5f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, boru, new Vector3(0, -0.05f, -0.02f), false);
            Kutu(k, "Kelepce", new Vector3(0.05f, 0.015f, 0.04f), 0.3f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0, 0.15f, -0.015f), false);
            Kutu(k, "Govde", new Vector3(0.05f, 0.07f, 0.05f), 0.3f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0, 0, -0.035f), false);
            var acik = Bos("Acik", k, Vector3.zero, 0);
            Kutu(acik, "Kol", new Vector3(0.024f, 0.12f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, kol, new Vector3(0, 0.04f, -0.07f), false);
            var kapali = Bos("Kapali", k, Vector3.zero, 0);
            Kutu(kapali, "Kol", new Vector3(0.12f, 0.024f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, kol, new Vector3(0.045f, 0, -0.07f), false);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.02f, -0.05f); col.size = new Vector3(0.16f, 0.2f, 0.1f);
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "vana"; d.acik = true; d.tekSefer = true; // kapanınca kapalı kalır (yeniden dokunmak açmaz)
            d.acikGorunum = acik.gameObject; d.kapaliGorunum = kapali.gameObject;
            Kaydet(k, "Esya/MtfVana");
        }

        // ---------------- çözümü değiştirmeyen fizik eşyaları ----------------
        /// Emaye tencere (24 cm, kapaklı): itilir, takırdar, kırılmaz.
        static void MtfTencereKur()
        {
            var k = new GameObject("MtfTencere").transform;
            Color emaye = new(0.34f, 0.52f, 0.66f);
            Kutu(k, "Govde", new Vector3(0.24f, 0.13f, 0.24f), 0.2f, Kutu3B.Malzeme.Plastik, emaye, new Vector3(0, 0.065f, 0), true);
            Kutu(k, "Kapak", new Vector3(0.235f, 0.02f, 0.235f), 0.4f, Kutu3B.Malzeme.Plastik, emaye * 1.08f, new Vector3(0, 0.14f, 0), true);
            Kutu(k, "Topuz", new Vector3(0.04f, 0.03f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.2f, 0.2f, 0.22f), new Vector3(0, 0.165f, 0), false);
            foreach (float x in new[] { -0.145f, 0.145f })
                Kutu(k, "Kulp", new Vector3(0.05f, 0.02f, 0.03f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.2f, 0.2f, 0.22f), new Vector3(x, 0.11f, 0), false);
            KucukEsya(k, "tencere", new Vector3(0, 0.085f, 0), new Vector3(0.24f, 0.17f, 0.24f), 0.2f, 1.0f, FizikMalzemesi("Metal", 0.2f, 0.5f), emaye);
            Kaydet(k, "Esya/MtfTencere");
        }

        /// Tahta kaşık (30 cm): çekmecede; aramada bulunur, işe yaramaz (boşluk da bilgi).
        static void MtfTahtaKasikKur()
        {
            var k = new GameObject("MtfTahtaKasik").transform;
            Color tahta = new(0.82f, 0.64f, 0.42f);
            Kutu(k, "Sap", new Vector3(0.025f, 0.018f, 0.2f), 0.4f, Kutu3B.Malzeme.Duz, tahta, new Vector3(0, 0.009f, -0.05f), false);
            Kutu(k, "Agiz", new Vector3(0.06f, 0.025f, 0.085f), 0.45f, Kutu3B.Malzeme.Duz, tahta, new Vector3(0, 0.0125f, 0.09f), false);
            KucukEsya(k, "tahtaKasik", new Vector3(0, 0.012f, 0.01f), new Vector3(0.06f, 0.025f, 0.3f), 0.1f, 0.08f, FizikMalzemesi("MtfAhsap", 0.1f, 0.7f), tahta);
            Kaydet(k, "Esya/MtfTahtaKasik");
        }

        /// Elma (büyük boy 10 cm): yuvarlanır, sektirilir.
        static void MtfElmaKur()
        {
            var k = new GameObject("MtfElma").transform;
            Kutu(k, "Govde", new Vector3(0.08f, 0.075f, 0.08f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.84f, 0.27f, 0.24f), new Vector3(0, 0.0375f, 0), true);
            Kutu(k, "Sap", new Vector3(0.006f, 0.022f, 0.006f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.40f, 0.28f, 0.18f), new Vector3(0, 0.083f, 0), false);
            Kutu(k, "Yaprak", new Vector3(0.025f, 0.004f, 0.014f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.42f, 0.66f, 0.36f), new Vector3(0.013f, 0.085f, 0), false).transform.localEulerAngles = new Vector3(0, 0, 20);
            var s = KucukEsya(k, "elma", new Vector3(0, 0.0375f, 0), new Vector3(0.08f, 0.075f, 0.08f), 0.09f, 0.15f, FizikMalzemesi("Plastik", 0.35f, 0.5f), new Color(0.84f, 0.27f, 0.24f));
            s.hoplama = 2f;
            Buyut(k, 1.25f, 0.2f);
            Kaydet(k, "Esya/MtfElma");
        }

        // ================================================================== geçiş yardımcıları
        static Gecis MtfG(string esya, string yer, Sonuc sonuc, string sonraki = null, string kaza = null, bool hemen = false, bool gizli = false, bool alir = false) =>
            new() { olay = OlayTuru.Konuldu, esya = esya, yer = yer, sonuc = sonuc, sonraki = sonraki, kaza = kaza, hemen = hemen, gizli = gizli, alir = alir };

        static void MtfHepsi(List<Gecis> l, string esya, string[] yerler, Sonuc sonuc, string sonraki = null, string kaza = null, bool hemen = false, bool gizli = false, bool alir = false)
        {
            foreach (var y in yerler) l.Add(MtfG(esya, y, sonuc, sonraki, kaza, hemen, gizli, alir));
        }

        /// Ortak mutfak yerleşimi (iki seviyede aynı mobilya): buzdolabı, ocak, kapaklı dolap + üstündeki duvar rafı, çekmeceli tezgâh, masa, iki sandalye.
        static List<Yerlesim> MtfOrtakYerlesim(string tezgah)
        {
            return new List<Yerlesim>
            {
                new() { prefab = Prefab("Mobilya/MtfBuzdolabi"), konum = new Vector3(-1.85f, 0, 1.9f) },
                new() { prefab = Prefab("Mobilya/MtfOcak"), konum = new Vector3(-1.1f, 0, 1.93f) },
                // kapaklı dolap (çocuk kilitli kapak; üstü 0,95 m "dolap") ve üstünde 1,55 m'de açık raf
                new() { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(-0.1f, 0, 2.03f) },
                new() { prefab = Prefab("Mobilya/MtfDuvarRafi"), konum = new Vector3(-0.1f, 1.55f, 2.125f) },
                // çekmeceli tezgâh sağ duvarda (önü odaya, -x)
                new() { prefab = Prefab("Mobilya/" + tezgah), konum = MtfTezgahYeri, aci = 90 },
                new() { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(-0.7f, 0, -0.4f) },
                // sandalyeler masaya bakar (2026-12-13 telefon testi: 0/90 derecede sırtları masadaydı)
                new() { prefab = Prefab("Mobilya/Sandalye"), konum = new Vector3(-0.7f, 0, -0.98f), aci = 180 },
                new() { prefab = Prefab("Mobilya/Sandalye"), konum = new Vector3(-1.28f, 0, -0.4f), aci = 270 },
            };
        }

        static readonly Vector3 MtfTezgahYeri = new(1.95f, 0, 0.75f);

        // ================================================================== Seviye 5
        /// Seviye 5 (Mutfak, ilk ZAMANLI seviye, orta): "Un yağmuru". Un paketi 1,55 m'deki rafta; çocuk taburesine parmak ucunda
        /// sokuluyor (sabit sürede varır), taburesini dolaba dayayıp dolabın üstüne, oradan una çıkacak ve mutfakta "kar yağdıracak".
        /// Doğru: tabureyi çocuğun alamayacağı yere kaldır (buzdolabının üstü, raf, kapalı dolap) → çocuk rafın altına gelir, uzanır, yetişemez.
        /// Alternatif doğru: unu buzdolabının üstüne ya da kapaklı dolaba (kapağı kapat) kaldır.
        /// Yanlış: tabureyi tezgâha / dolabın üstüne / masaya koymak (basamak daha da yükselir), unu alçağa indirmek (hemen kapar).
        /// Gizli: (1) orta çekmecedeki kar küresini çocuğa ver → kar küresini sallar; (2) ters köşe: tezgâhtaki domates zamanlayıcısını
        /// kur → zil çalar, "kurabiyeler hazır!" sanıp masaya oturur, uslu uslu bekler.
        static void Seviye05(BolumVerisi b)
        {
            var un = MtfSimge("un"); var kurabiye = Sprite_("Simgeler/kurabiye");
            var unRenk = new Color(0.62f, 0.55f, 0.48f);
            // yeniden tasarım (2026-12-14, Seviye 3 · Mutfak A · T4): normal tür; tabure masanın yanında; zamanlayıcı çıktı (kar planıyla ilgisiz).
            // Çocuk tabureye sokulur; yetişirse tabureyi rafın altına taşıyıp tırmanır (Kaza.tasi), una uzanır
            b.tur = BolumTuru.Sirali;
            b.tema = T4;
            b.gorev = new Metin("oyun.gorev.un", "Rafta un var, çocuğun aklında kar!");
            b.gorevSimge = un;
            b.bitisYazisi = new Metin("bitis.un", "Mutfakta kar yağmadı!");
            b.oda = Prefab("Oda/Mutfak");
            b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir;
            b.cocukElinde = null;
            var y = MtfOrtakYerlesim("MtfTezgahCekmeceli");
            y.AddRange(new Yerlesim[]
            {
                new() { prefab = Prefab("Esya/MtfUnPaketi"), konum = new Vector3(-0.32f, 1.55f, 2.115f) },        // rafA1
                new() { prefab = Prefab("Esya/MtfTabure"), konum = new Vector3(0.55f, 0, -1.15f), aci = 20 },       // açıkta, sandalyelerden uzak (2026-12-15)
                // çekmeceler (keşif): üstte tahta kaşık, ortada kar küresi, alt boş
                new() { prefab = Prefab("Esya/MtfTahtaKasik"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 2), aci = 90 },
                new() { prefab = Prefab("Oyuncak/MtfKarKuresi"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 1) },
                // fizik oyuncakları (çözümü değiştirmez)
                new() { prefab = Prefab("Esya/MtfTencere"), konum = new Vector3(-1.1f, 0.9f, 1.93f) },
                new() { prefab = Prefab("Esya/MtfElma"), konum = new Vector3(-0.5f, 0.725f, -0.25f) },
                new() { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.3f, 0.09f, -0.6f), aci = 20 },
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(1.2f, 0, 1.55f); b.cocukAci = 200f; // tezgâhın köşesinde, gövdesine girmeden (2026-12-15: tabure 2,5 m'den uzak)
            b.ilkDurum = "tabure";

            var g = new List<Gecis>();
            // doğru: tabure çocuğun alamayacağı yerde → plan bozulur, rafın altına gelir, yetişemez
            MtfHepsi(g, "tabure", MtfGuvenliYerler, Sonuc.SonrakiDurum, sonraki: "yetisemedi");
            // alternatif doğru: un buzdolabının üstünde (tabureyle bile 1,55 m) ya da kilitli kapaklı dolapta
            foreach (var yer in new[] { "buzdolabi1", "buzdolabi2", "dolapKapali" }) g.Add(MtfG("un", yer, Sonuc.Basari));
            // yanlış (düzeltilebilir): basamağı daha da yükseltmek
            g.Add(MtfG("tabure", "tezgah", Sonuc.Kaza, kaza: "tabureTezgah"));
            g.Add(MtfG("tabure", "dolap", Sonuc.Kaza, kaza: "tabureDolap"));
            g.Add(MtfG("tabure", "alcak", Sonuc.Kaza, kaza: "tabureAlcak"));
            g.Add(MtfG("tabure", "ocakUstu", Sonuc.Kaza, kaza: "tabureAlcak"));
            g.Add(MtfG("tabure", "cocuk", Sonuc.Kaza, kaza: "tabureCocuk", hemen: true));
            // yanlış (hemen): un çocuğun boyunda → tabureyi bırakıp una koşar
            MtfHepsi(g, "un", MtfAlcakYerler, Sonuc.Kaza, kaza: "unAlcak", hemen: true);
            g.Add(MtfG("un", "cocuk", Sonuc.Kaza, kaza: "unCocuk", hemen: true));
            // gizli 1: kar küresini çocuğa ver ya da önüne koy → gidip alır, sallar (güdü: kar yağdırmak)
            MtfHepsi(g, "karKuresi", MtfVerYerleri, Sonuc.Basari, gizli: true, alir: true);
            foreach (var kg in g) if (kg.esya == "karKuresi") kg.BitisIle("bitis.un.karKuresi", "Kar küresini salladı: kar küçük kürede yağdı, mutfak tertemiz!");

            b.durumlar = new[]
            {
                new Durum
                {
                    // zamanlı: parmak ucunda (yavaş, sabit sürede) taburesine sokulur; son 1,3 m'de 20 sn ağır çekim
                    // balon önce tabureyi gösterir (2026-12-15, okunurluk: "una değil, tabureye bak"); yanıltıcı balon Seviye 19'un
                    kimlik = "tabure", niyetSimge = MtfSimge("tabure", "un"), niyetRenk = new Color(0.70f, 0.50f, 0.32f), hedef = "tabure", yaklasma = 0.45f, hizCarpani = 0.6f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tirmandi",
                    gecisler = g.ToArray(), istek = new[] { "kar" },
                    ipucuEsya = "tabure", ipucuYer = "buzdolabi1", ipucuYazisi = new Metin("ipucu.tabure5", "Tabureyi çocuğun yetişemeyeceği bir yere kaldır: buzdolabının üstü olur."),
                },
                new Durum
                {
                    // taburesi yok: rafın altına koşar, uzanır, yetişemez → başarı
                    planYazisi = new Metin("plan.unYetisemedi", "Taburesi yok: rafa uzanmaya gidiyor!"), kimlik = "yetisemedi", niyetSimge = un, niyetRenk = unRenk, hedef = "un", yaklasma = 0.85f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "tirmandi", yazi = new Metin("kaza.un.tirmandi", "Tabureden dolaba, dolaptan una: pof! Mutfağa kar yağdı!"), kirilan = "un", yaklasma = 0.85f, tasi = "tabure" },
                new Kaza { kimlik = "tabureTezgah", yazi = new Metin("kaza.un.tabureTezgah", "Tabure tezgâhta: çocuk sandalyeden tezgâha, oradan rafa. Pof, kar tatili!"), kirilan = "un", yaklasma = 0.85f },
                new Kaza { kimlik = "tabureDolap", yazi = new Metin("kaza.un.tabureDolap", "Basamak dolabın üstünde hazır bekliyordu: hop hop, un kafasından aşağı!"), kirilan = "un", yaklasma = 0.85f },
                new Kaza { kimlik = "tabureAlcak", yazi = new Metin("kaza.un.tabureAlcak", "Tabure hâlâ boyunda: kaptı, dayadı, tırmandı. Pof!"), kirilan = "un", yaklasma = 0.85f, tasi = "tabure" },
                new Kaza { kimlik = "tabureCocuk", yazi = new Metin("kaza.un.tabureCocuk", "Taburesini eline verdin: teşekkür edip doğruca una tırmandı!"), kirilan = "un", yaklasma = 0.85f, tasi = "tabure" },
                new Kaza { kimlik = "unAlcak", yazi = new Metin("kaza.un.alcak", "Un tam boyunda: kucakladı, sıktı, pof! Kardan adam oldu!"), kirilan = "un", yaklasma = 0.45f },
                new Kaza { kimlik = "unCocuk", yazi = new Metin("kaza.un.cocuk", "Un paketini kucağına verdin: pof! İkisi de bembeyaz."), kirilan = "un", yaklasma = 0.45f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("kaza.un.kirildi", "Pof! Un paketi düşüp patladı, mutfakta kar yağdı."), kirilan = "un" },
            };
        }

        // ================================================================== Seviye 9
        /// Seviye 9 (Mutfak, ZİNCİRLEME 3 adım, zor): "Kurabiye operasyonu". Çocuğun planı üç adımlı:
        ///  1) masadaki kurabiye kavanozunu kapmak → kavanozu yükseğe kaldır (buzdolabı üstü, raf);
        ///     dal: kavanozu kapaklı dolaba koyup kapağı kapatırsan tırmanma anlamsız, plan doğrudan 3. adıma geçer;
        ///  2) taburesiyle tezgâha, oradan kavanoza tırmanmak → tabureyi de yükseğe ya da kilitli dolaba kaldır;
        ///  3) "Fırında kendi kurabiyemi yaparım!" → ocak düğmelerine gider → düğme kapağını tak. Kapak, tezgâhın mıknatıs
        ///     kilitli üst çekmecesinde; mıknatıs anahtar buzdolabının kapağında, süs mıknatısların arasında (keşif + bulmaca).
        /// Ters köşe (3. adım): duvardaki doğalgaz vanasını kapat → düğme dönse de bir şey olmaz.
        /// Gizli (her adımda): ekmek kutusundaki kurabiye adamı çocuğa ver → tek kurabiye, mutlu çocuk, plan biter.
        static void Seviye09(BolumVerisi b)
        {
            var kurabiye = Sprite_("Simgeler/kurabiye");
            Color renk1 = MtfKurabiyeRengi, renk2 = new(0.37f, 0.58f, 0.53f), renk3 = Kiremit;
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("oyun.gorev.kavanoz", "Kurabiye kavanozu masada, çocuk plan kuruyor!");
            b.gorevSimge = kurabiye;
            b.bitisYazisi = new Metin("bitis.kavanoz", "Kurabiye operasyonu suya düştü!");
            b.oda = Prefab("Oda/Mutfak");
            b.kameraYeri = MtfKamera; b.kameraAdi = new Metin("kam.mutfak", "MUTFAK · KAM 3"); b.odaSiniri = MtfSinir;
            b.cocukElinde = null;
            // Mutfak A, yeni düzen (Bölüm 2 · Seviye 16F final, 2026-12-14): arka duvarda buzdolabı · kapaklı dolap (üstünde raf) · ocak;
            // masa sağ önde, kurmalı arabalı oyuncak sepeti ön ortada. T1.
            b.tema = T1;
            var y = new List<Yerlesim>
            {
                new() { prefab = Prefab("Mobilya/MtfBuzdolabi"), konum = new Vector3(-1.85f, 0, 1.9f) },
                new() { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(-1.1f, 0, 2.03f) },
                new() { prefab = Prefab("Mobilya/MtfDuvarRafi"), konum = new Vector3(-1.1f, 1.55f, 2.125f) },
                new() { prefab = Prefab("Mobilya/MtfOcak"), konum = new Vector3(-0.35f, 0, 1.93f) },
                new() { prefab = Prefab("Mobilya/MtfTezgahKilitli"), konum = MtfTezgahYeri, aci = 90 },
                new() { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(0.75f, 0, -0.55f) },
                new() { prefab = Prefab("Mobilya/Sandalye"), konum = new Vector3(0.75f, 0, -1.13f), aci = 180 },
                new() { prefab = Prefab("Mobilya/Sandalye"), konum = new Vector3(1.33f, 0, -0.55f), aci = 90 },
            };
            y.AddRange(new Yerlesim[]
            {
                new() { prefab = Prefab("Esya/MtfKavanoz"), konum = new Vector3(0.62f, 0.725f, -0.6f) },          // masada
                new() { prefab = Prefab("Esya/MtfTabure"), konum = new Vector3(0.3f, 0, 1.55f), aci = 15 },        // ocak ile lavabolu tezgâh arası
                // mıknatıs anahtar buzdolabı kapağında, süs mıknatısların arasında (yetişkin boyu, 1,3 m)
                new() { prefab = Prefab("Esya/MtfMiknatis"), konum = new Vector3(-1.99f, 1.3f, 1.568f) },
                // mıknatıs kilitli üst çekmece: düğme kapağı; orta: tahta kaşık; alt: boş
                new() { prefab = Prefab("Esya/MtfDugmeKapagi"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 2, 0f, 0f, 0.05f) },
                new() { prefab = Prefab("Esya/MtfTahtaKasik"), konum = MtfCekmeceIci(MtfTezgahYeri, 90, 1), aci = 90 },
                // ekmek kutusu (arka tezgâhta, lavabonun solunda) ve içindeki kurabiye adam
                new() { prefab = Prefab("Esya/MtfEkmekKutusu"), konum = new Vector3(0.98f, 0.9f, 1.98f) },
                new() { prefab = Prefab("Esya/MtfKurabiye"), konum = new Vector3(0.98f, 0.925f, 1.98f), kilitli = true },
                // doğalgaz vanası: arka duvarda, ocak ile dolap arasında, 1,35 m
                new() { prefab = Prefab("Esya/MtfVana"), konum = new Vector3(-0.72f, 1.35f, 2.25f) },
                // fizik oyuncakları
                new() { prefab = Prefab("Esya/MtfTencere"), konum = new Vector3(1.95f, 0.9f, 1.95f) },
                new() { prefab = Prefab("Esya/MtfElma"), konum = new Vector3(0.95f, 0.725f, -0.4f) },
                // ön ortada oyuncak sepeti: kurmalı araba (3. adımın yeni yolu) ve küp
                new() { prefab = Prefab("Mobilya/B5_OyuncakSepeti"), konum = new Vector3(-0.55f, 0, -1.4f) },
                new() { prefab = Prefab("Oyuncak/KurmaliAraba"), konum = new Vector3(-0.69f, 0.03f, -1.4f), aci = 90 },
                new() { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.43f, 0.11f, -1.4f), aci = 35, renk = new Color(0.30f, 0.75f, 0.63f, 1f) },
            });
            b.yerlesimler = y.ToArray();
            b.cocukYeri = new Vector3(-0.95f, 0, -0.55f); b.cocukAci = 100f;
            b.ilkDurum = "kavanoz";

            // her adımda geçerli gizli çözüm: tek kurabiye ver (gidip alır, sevinir)
            void Kurabiye(List<Gecis> l)
            {
                int ilk = l.Count;
                MtfHepsi(l, "kurabiye", MtfVerYerleri, Sonuc.Basari, gizli: true, alir: true);
                for (int i = ilk; i < l.Count; i++) l[i].BitisIle("kavanoz.bitis.kurabiye", "Kurabiye adam eline geçti: operasyona gerek kalmadı!");
            }

            // 1) kavanoz
            var g1 = new List<Gecis>();
            foreach (var yer in new[] { "buzdolabi1", "buzdolabi2", "rafA1", "rafA2", "yuksek" }) g1.Add(MtfG("kavanoz", yer, Sonuc.SonrakiDurum, sonraki: "tabure"));
            g1.Add(MtfG("kavanoz", "dolapKapali", Sonuc.SonrakiDurum, sonraki: "ocak")); // dal: kilitli dolapta tırmanma işe yaramaz
            MtfHepsi(g1, "kavanoz", MtfAlcakYerler, Sonuc.Kaza, kaza: "kavanozAlcak");
            g1.Add(MtfG("kavanoz", "cocuk", Sonuc.Kaza, kaza: "kavanozCocuk", hemen: true));
            Kurabiye(g1);

            // 2) tabure (kavanoz yüksekte)
            var g2 = new List<Gecis>();
            MtfHepsi(g2, "tabure", MtfGuvenliYerler, Sonuc.SonrakiDurum, sonraki: "ocak");
            g2.Add(MtfG("kavanoz", "dolapKapali", Sonuc.SonrakiDurum, sonraki: "ocak"));
            foreach (var yer in new[] { "tezgah", "dolap", "alcak", "ocakUstu" }) g2.Add(MtfG("tabure", yer, Sonuc.Kaza, kaza: "tabureAlcak"));
            g2.Add(MtfG("tabure", "cocuk", Sonuc.Kaza, kaza: "tabureCocuk", hemen: true));
            MtfHepsi(g2, "kavanoz", MtfAlcakYerler, Sonuc.Kaza, kaza: "kavanozAlcak", hemen: true); // kavanozu yeniden boyuna indirmek: hemen kapar
            g2.Add(MtfG("kavanoz", "cocuk", Sonuc.Kaza, kaza: "kavanozCocuk", hemen: true));
            Kurabiye(g2);

            // 3) ocak düğmesi
            var g3 = new List<Gecis>
            {
                MtfG("dugmeKapagi", "ocakDugmesi", Sonuc.Basari),
                // kurmalı araba (Seviye 10'un kuralı, finalde hatırlanır): ocaktan uzağa giderse çocuk peşinden koşar
                new() { olay = OlayTuru.Dokunuldu, esya = "araba", yer = "gitti", sonuc = Sonuc.SonrakiDurum, sonraki = "kovala" },
                new() { olay = OlayTuru.Dokunuldu, esya = "araba", yer = "ocaga", sonuc = Sonuc.Kaza, kaza = "arabaOcak" },
                // ters köşe: kaynağı kapat (gaz vanası) → düğme dönse de ocak yanmaz
                new() { olay = OlayTuru.Dokunuldu, esya = "vana", yer = "kapali", sonuc = Sonuc.Basari, gizli = true },
                // yanlış: tencereyi ocağa koymak "yemek yapma" oyununu davet eder
                MtfG("tencere", "ocakUstu", Sonuc.Kaza, kaza: "tencere"),
                MtfG("dugmeKapagi", "cocuk", Sonuc.Kaza, kaza: "kapakCocuk", hemen: true),
            };
            MtfHepsi(g3, "kavanoz", MtfAlcakYerler, Sonuc.Kaza, kaza: "kavanozAlcak", hemen: true);
            g3.Add(MtfG("kavanoz", "cocuk", Sonuc.Kaza, kaza: "kavanozCocuk", hemen: true));
            foreach (var yer in new[] { "tezgah", "dolap", "alcak", "ocakUstu" }) g3.Add(MtfG("tabure", yer, Sonuc.Kaza, kaza: "tabureAlcak", hemen: true));
            g3.Add(MtfG("tabure", "cocuk", Sonuc.Kaza, kaza: "tabureCocuk", hemen: true));
            Kurabiye(g3);

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kavanoz", niyetSimge = kurabiye, niyetRenk = renk1, hedef = "kavanoz", yaklasma = 0.5f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kavanozKapti",
                    gecisler = g1.ToArray(), ipucuEsya = "kavanoz", ipucuYer = "buzdolabi1", ipucuYazisi = new Metin("ipucu.kavanoz", "Kurabiye kavanozunu buzdolabının üstüne kaldır."),
                },
                new Durum
                {
                    planYazisi = new Metin("plan.kavanozTabure", "Kavanoz yukarıda: tabureyi almaya gidiyor!"), kimlik = "tabure", niyetSimge = kurabiye, niyetRenk = renk2, hedef = "tabure", yaklasma = 0.45f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tirmandi",
                    gecisler = g2.ToArray(), ipucuEsya = "tabure", ipucuYer = "buzdolabi2", ipucuYazisi = new Metin("ipucu.tabure9", "Tabureyi de buzdolabının üstüne kaldır."),
                },
                new Durum
                {
                    planYazisi = new Metin("plan.kavanozOcak", "Şimdi ocağın düğmesine gidiyor!"), kimlik = "ocak", niyetSimge = kurabiye, niyetRenk = renk3, hedef = "ocakDugmesi", yaklasma = 0.42f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ocak",
                    gecisler = g3.ToArray(), ipucuEsya = "miknatis", ipucuYer = "miknatisKilit", istek = new[] { "oyuncakAraba" },
                    ipucuAdimlari = new[] { new IpucuAdim("miknatis", "miknatisKilit", new Metin("ipucu.miknatis", "Buzdolabı kapağındaki mıknatıs anahtarı tezgâhın üst çekmecesindeki kilide götür.")), new IpucuAdim("dugmeKapagi", "ocakDugmesi", new Metin("ipucu.dugmeKapagi", "Çekmecedeki düğme kapağını ocak düğmelerine tak.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("yn10.plan.kovala", "Araba kaçıyor: peşinden koşuyor!"),
                    kimlik = "kovala", niyetSimge = Sprite_("Simgeler/kalp"), niyetRenk = new Color(0.80f, 0.26f, 0.22f), hedef = "arabaDuragi", yaklasma = 0.35f, kosar = true,
                    varinca = Varis.Basari, varincaAl = "araba", bitis = new Metin("kavanoz.bitis.araba", "Araba kaçtı, aşçı peşinden: ocak unutuldu, operasyon bitti!"), gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kavanozKapti", yazi = new Metin("kaza.kavanoz.kapti", "Kavanozu kaptı, kapağı açamadı, salladı: çat! Kurabiye yağmuru!"), kirilan = "kavanoz", yaklasma = 0.5f },
                new Kaza { kimlik = "kavanozAlcak", yazi = new Metin("kaza.kavanoz.alcak", "Kavanoz tam boyunda: kucakladı, sevinçten zıpladı, çat!"), kirilan = "kavanoz", yaklasma = 0.5f },
                new Kaza { kimlik = "kavanozCocuk", yazi = new Metin("kaza.kavanoz.cocuk", "Bütün kavanozu ona verdin: kurabiye bayramı! Çat!"), kirilan = "kavanoz", yaklasma = 0.5f },
                new Kaza { kimlik = "tirmandi", yazi = new Metin("kaza.kavanoz.tirmandi", "Tabureden tezgâha, tezgâhtan kavanoza: tepetaklak, çat!"), kirilan = "kavanoz", yaklasma = 0.85f, tasi = "tabure" },
                new Kaza { kimlik = "tabureAlcak", yazi = new Metin("kaza.kavanoz.tabure", "Tabure hâlâ boyunda: hop hop yukarı, kavanoz aşağı, çat!"), kirilan = "kavanoz", yaklasma = 0.85f, tasi = "tabure" },
                new Kaza { kimlik = "tabureCocuk", yazi = new Metin("kaza.kavanoz.tabureCocuk", "Taburesini eline verdin: dayadı, tırmandı, çat!"), kirilan = "kavanoz", yaklasma = 0.85f, tasi = "tabure" },
                new Kaza { kimlik = "ocak", yazi = new Metin("kaza.kavanoz.ocak", "Tık tık tık! Düğmeyi çevirdi, çakmak öttü: anne mutfağa uçarak geldi!"), nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "tencere", yazi = new Metin("kaza.kavanoz.tencere", "Tencere ocakta, aşçı hazır: \"Kurabiye pişiriyorum!\" Tık tık tık, anne koşarak geldi!"), nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "arabaOcak", yazi = new Metin("yn10.kaza.arabaOcak", "Araba ocağın dibinde durdu: çocuk arabayı aldı, gözü yine düğmede. Tık tık tık!"), alip = "araba", nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "kapakCocuk", yazi = new Metin("kaza.kavanoz.kapakCocuk", "Kapağı oyuncak sandı, fırlattı, düğmeye uzandı: tık tık tık!"), nereye = "ocakDugmesi", yaklasma = 0.38f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("kaza.kavanoz.kirildi", "Çat! Kurabiye kavanozu paramparça, kırıntılar her yerde."), kirilan = "kavanoz" },
            };
        }
    }
}
