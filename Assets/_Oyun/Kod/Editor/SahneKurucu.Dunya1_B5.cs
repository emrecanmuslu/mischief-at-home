using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 1 · Bölüm 5 "Uyku Vakti" yeni seviyeleri (Tasarim/Dunya1_Plani.md satır 33–39; hepsi gece):
    /// Sv33 Yastık Adası (Çocuk odası, F5), Sv34 Karanlıktan Korkuyor (Çocuk odası, F17), Sv35 Sessiz Gece (Salon, F18),
    /// Sv36 Ay Işığı (Çocuk odası, F17), Sv37 Yatak Trambolini (Çocuk odası, F1 + F5), Sv38R Saat Dokuz (Salon, nefes),
    /// Sv39 Elektrik Kesildi (Koridor, F17 + F10). Tasarımlar: Tasarim/Seviyeler/Sv33..Sv39_*.md.
    /// Yeni varlıklar: B5_OyuncakSepeti, B5_InisYeri, B5_KupToplayici, B5_Fener, B5_AyKapagi, B5_DuvarAyi, B5_AyYastigi,
    /// B5_GicirtiliOrdek, B5_LastikTavuk, B5_OyuncakSandigi, B5_SigortaKutusu, B5_ElektrikKesik; bileşenler Dunya/Seviye/B5_*.cs;
    /// simgeler Araclar/Arayuz/b5_simge.py. Bu dosyadaki yardımcıların ve sabitlerin hepsi B5 ön eklidir (partial sınıfta çakışmasın).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Color B5Hasir = new(0.76f, 0.60f, 0.38f), B5HasirKoyu = new(0.58f, 0.43f, 0.27f),
            B5Sandik = new(0.56f, 0.38f, 0.26f), B5SandikKoyu = new(0.40f, 0.27f, 0.19f), B5Lacivert = new(0.22f, 0.26f, 0.42f),
            B5AySarisi = new(0.95f, 0.85f, 0.55f), B5TavukSari = new(0.95f, 0.82f, 0.40f), B5Ibik = new(0.80f, 0.30f, 0.24f),
            B5Gaga = new(0.90f, 0.55f, 0.24f), B5Isaret = new(1f, 0.84f, 0.42f), B5Gece = new(0.42f, 0.48f, 0.72f);

        static void B5Prefablari()
        {
            // yeni balon simgeleri ve ışık halesi (b5_simge.py üretir): sprite olarak içe al
            foreach (var ad in new[] { "b5Kup", "b5Fener", "b5Kapi", "b5Ordek", "b5Tavuk", "b5Yatak", "b5Saat", "b5Hale" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Kurucu] simge yok: " + yol); continue; }
                AssetDatabase.ImportAsset(yol);
                SpriteAyarlaYol(yol);
            }
            B5SepetKur(); B5InisYeriKur(); B5ToplayiciKur();
            B5FenerKur(); B5AyKapagiKur(); B5DuvarAyiKur(); B5AyYastigiKur();
            B5OrdekKur(); B5TavukKur(); B5SandikKur();
            B5SigortaKur(); B5KaranlikKur();
        }

        static Sprite B5Simge(string ad) => Sprite_("Simgeler/" + ad) ?? Sprite_("Simgeler/kalp");

        /// Yay boyunca dizilmiş yuvarlatılmış parçalarla hilal (yerel x-y düzleminde; uçlara doğru incelir).
        /// Peluş yastıkta kalın ve derin, kapak çıkartmasında ince. Düz disk değil: gerçek hilal biçimi.
        static void B5Hilal(Transform ust, string ad, Vector3 merkez, float r, float kalin, float derin, Color renk, KM m, int adet = 7, float aci0 = 60f, float aci1 = 300f)
        {
            var p = new Vector3[adet + 1];
            for (int i = 0; i <= adet; i++)
            {
                float a = Mathf.Lerp(aci0, aci1, i / (float)adet) * Mathf.Deg2Rad;
                p[i] = merkez + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
            }
            for (int i = 0; i < adet; i++)
            {
                float u = (i + 0.5f) / adet, ince = Mathf.Lerp(0.35f, 1f, Mathf.Sin(u * Mathf.PI));
                var fark = p[i + 1] - p[i];
                var kb = Kutu(ust, ad, new Vector3(fark.magnitude * 1.4f, kalin * ince, derin * Mathf.Lerp(0.7f, 1f, ince)), 0.5f, m, renk, (p[i] + p[i + 1]) * 0.5f, derin > 0.02f);
                kb.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(fark.y, fark.x) * Mathf.Rad2Deg);
            }
        }

        /// Profil döndürme parçası (dilim 22: ağ önbelleği başka bölümlerin profilleriyle karışmasın).
        static Canak3B B5Canak(Transform ust, string ad, Vector2[] profil, Color renk, Vector3 yer)
        {
            var g = Bos(ad, ust, yer, ust.gameObject.layer).gameObject;
            g.AddComponent<MeshFilter>(); g.AddComponent<MeshRenderer>();
            var c = g.AddComponent<Canak3B>(); c.profil = profil; c.dilim = 22; c.renk = renk; c.Kur();
            return c;
        }

        /// Var olan bir prefabın kopyası (ad düzeltilir); kaynak yoksa null.
        static Transform B5Kopya(string kaynak, string ad)
        {
            var p = Prefab(kaynak);
            if (p == null) { Debug.LogWarning("[Kurucu] B5 kaynak prefab yok: " + kaynak); return null; }
            var k = Object.Instantiate(p).transform; k.name = ad;
            return k;
        }

        // ================================================================ prefablar
        /// Hasır oyuncak sepeti (60 x 26 x 40 cm, yerde; taşınmaz): örgü bantlı dört duvar, kalın ağız, iki yanda kulp.
        /// İçi serbest yuva "oyuncakSepeti" (üç küp sığar). Kök tabanın ortası, önü -z.
        static void B5SepetKur()
        {
            const float w = 0.6f, h = 0.26f, d = 0.4f, t = 0.025f;
            var k = new GameObject("B5_OyuncakSepeti").transform;
            Kutu(k, "Dip", new Vector3(w, 0.02f, d), 0.2f, KM.Duz, B5HasirKoyu, new Vector3(0, 0.01f, 0), true);
            Kutu(k, "On", new Vector3(w, h, t), 0.2f, KM.Duz, B5Hasir, new Vector3(0, h / 2, -d / 2 + t / 2), true);
            Kutu(k, "Arka", new Vector3(w, h, t), 0.2f, KM.Duz, B5Hasir, new Vector3(0, h / 2, d / 2 - t / 2), true);
            Kutu(k, "Sol", new Vector3(t, h, d - 2 * t), 0.2f, KM.Duz, B5Hasir, new Vector3(-w / 2 + t / 2, h / 2, 0), true);
            Kutu(k, "Sag", new Vector3(t, h, d - 2 * t), 0.2f, KM.Duz, B5Hasir, new Vector3(w / 2 - t / 2, h / 2, 0), true);
            // örgü: her duvarın dışında üç koyu bant, ağızda kalın kenar
            foreach (float y in new[] { 0.06f, 0.13f, 0.2f })
            {
                Kutu(k, "Desen", new Vector3(w + 0.006f, 0.016f, t + 0.006f), 0.4f, KM.Duz, B5HasirKoyu, new Vector3(0, y, -d / 2 + t / 2), false);
                Kutu(k, "Desen", new Vector3(w + 0.006f, 0.016f, t + 0.006f), 0.4f, KM.Duz, B5HasirKoyu, new Vector3(0, y, d / 2 - t / 2), false);
                Kutu(k, "Desen", new Vector3(t + 0.006f, 0.016f, d - 2 * t), 0.4f, KM.Duz, B5HasirKoyu, new Vector3(-w / 2 + t / 2, y, 0), false);
                Kutu(k, "Desen", new Vector3(t + 0.006f, 0.016f, d - 2 * t), 0.4f, KM.Duz, B5HasirKoyu, new Vector3(w / 2 - t / 2, y, 0), false);
            }
            Kutu(k, "Agiz", new Vector3(w + 0.012f, 0.03f, t + 0.012f), 0.45f, KM.Duz, B5Hasir * 1.05f, new Vector3(0, h, -d / 2 + t / 2), true);
            Kutu(k, "Agiz", new Vector3(w + 0.012f, 0.03f, t + 0.012f), 0.45f, KM.Duz, B5Hasir * 1.05f, new Vector3(0, h, d / 2 - t / 2), true);
            Kutu(k, "Agiz", new Vector3(t + 0.012f, 0.03f, d - 2 * t), 0.45f, KM.Duz, B5Hasir * 1.05f, new Vector3(-w / 2 + t / 2, h, 0), true);
            Kutu(k, "Agiz", new Vector3(t + 0.012f, 0.03f, d - 2 * t), 0.45f, KM.Duz, B5Hasir * 1.05f, new Vector3(w / 2 - t / 2, h, 0), true);
            // kulplar: yanlarda örme kemer (iki ayak + üst)
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * (w / 2 - t / 2);
                Kutu(k, "Kulp", new Vector3(0.022f, 0.08f, 0.022f), 0.45f, KM.Duz, B5HasirKoyu, new Vector3(x, h + 0.05f, -0.07f));
                Kutu(k, "Kulp", new Vector3(0.022f, 0.08f, 0.022f), 0.45f, KM.Duz, B5HasirKoyu, new Vector3(x, h + 0.05f, 0.07f));
                Kutu(k, "Kulp", new Vector3(0.022f, 0.024f, 0.17f), 0.45f, KM.Duz, B5HasirKoyu, new Vector3(x, h + 0.09f, 0f));
            }
            Carpisma(k, "Desen", "Kulp");
            var y0 = Ekle<Yuva>(k, "Ici", new Vector3(0, 0.02f, 0));
            y0.kimlik = "oyuncakSepeti"; y0.serbest = true; y0.alan = new Vector2(w / 2 - t - 0.01f, d / 2 - t - 0.01f);
            y0.isaret = Kutu(y0.transform, "Isaret", new Vector3(w - 0.08f, 0.006f, d - 0.08f), 0.5f, KM.Plastik, B5Isaret, new Vector3(0, 0.003f, 0)).transform;
            Kaydet(k, "Mobilya/B5_OyuncakSepeti");
        }

        /// Yatağın yanındaki iniş yeri (görünmez nokta yuva "inisYeri"; ipucunda sarı işaret). Çocuk yataktan buraya atlar:
        /// yastık (doğru), ayıcık (gizli) ya da küp (yanlış) konabilir. Çocuğun hedefi de olabilir. Kök yerde.
        static void B5InisYeriKur()
        {
            var k = new GameObject("B5_InisYeri").transform;
            var y = k.gameObject.AddComponent<Yuva>();
            y.kimlik = "inisYeri"; y.yaricap = 0.35f; y.kabul = new[] { "yatakYastigi", "ayi", "kup1", "kup2", "kup3" };
            y.isaret = Kutu(k, "Isaret", new Vector3(0.5f, 0.008f, 0.4f), 0.5f, KM.Plastik, B5Isaret, new Vector3(0, 0.004f, 0)).transform;
            Kaydet(k, "Esya/B5_InisYeri");
        }

        /// Küp toplama sayacı (görünmez): üç küp sepette / kule tepesinde / yüksekte → "Dokunuldu kupler → toplandi".
        static void B5ToplayiciKur()
        {
            var k = new GameObject("B5_KupToplayici").transform;
            var t = k.gameObject.AddComponent<B5_Toplayici>();
            t.kimlik = "kupler"; t.esyalar = new[] { "kup1", "kup2", "kup3" }; t.yerler = new[] { "oyuncakSepeti", "kule", "yuksek" };
            Kaydet(k, "Esya/B5_KupToplayici");
        }

        /// Gece feneri: Sv8Fener'in kopyası + gerçek spot ışığı (B5_FenerIsigi; yanınca sıcak huzme) + camın önünde ay kapağı
        /// yuvası ("fenerKapak", kalıcı, kabul ayKapagi) ve takılınca beliren kapak görünümü (lacivert başlık, sarı hilal).
        /// Kimlik "fener", pil yuvası "fenerPil" (Kumanda), dokununca "Dokunuldu fener → calisti".
        static void B5FenerKur()
        {
            var k = B5Kopya("Esya/Sv8Fener", "B5_Fener");
            if (k == null) return;
            // yerel ölçüler Sv8Fener'in ölçeklenmemiş birimleri (kök 1,2 kat büyük): cam z 0,112, baş ortası y 0,0325
            var lg = new GameObject("Huzme").transform; lg.SetParent(k, false); lg.localPosition = new Vector3(0, 0.0325f, 0.14f);
            var L = lg.gameObject.AddComponent<Light>();
            L.type = LightType.Spot; L.range = 4.5f; L.spotAngle = 62f; L.innerSpotAngle = 28f; L.color = new Color(1f, 0.90f, 0.72f);
            L.intensity = 0f; L.shadows = LightShadows.None; L.enabled = false;
            // takılı kapak görünümü (başta gizli): kubbe başlık camı sarar, önünde hilal
            var kg = Bos("AyKapagiTakili", k, new Vector3(0, 0.0325f, 0.1f), 0);
            var kubbe = Bos("Kubbe", kg, Vector3.zero, 0); kubbe.localEulerAngles = new Vector3(90f, 0, 0); // profil ekseni +z (öne)
            B5Canak(kubbe, "Baslik", new[] { new Vector2(0.046f, 0f), new Vector2(0.046f, 0.016f), new Vector2(0.042f, 0.026f), new Vector2(0.03f, 0.031f), new Vector2(0f, 0.033f) }, B5Lacivert, Vector3.zero);
            B5Hilal(kg, "Hilal", new Vector3(0.006f, 0f, 0.034f), 0.017f, 0.009f, 0.004f, B5AySarisi, KM.Duz, 5);
            var ky = Ekle<Yuva>(k, "KapakYeri", new Vector3(0, 0.0325f, 0.125f));
            ky.kimlik = "fenerKapak"; ky.yaricap = 0.16f; ky.kalici = true; ky.kabul = new[] { "ayKapagi" }; ky.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            ky.isaret = Kutu(ky.transform, "Isaret", new Vector3(0.08f, 0.08f, 0.004f), 0.5f, KM.Plastik, B5Isaret, new Vector3(0, 0, 0.01f)).transform;
            var fi = k.gameObject.AddComponent<B5_FenerIsigi>();
            fi.isik = L; fi.kapakYuva = ky; fi.kapak = "ayKapagi"; fi.kapakGorunum = kg.gameObject;
            Kaydet(k, "Esya/B5_Fener");
        }

        /// Ay kapağı (fener başlığı, 9 cm): lacivert kubbe, üstünde sarı hilal ve iki yıldız. Fenerin camına bırakılınca takılır
        /// (B5_FenerIsigi), fener duvara ay düşürür. Kimlik "ayKapagi". Kök tabanın (açık ağzın) ortası.
        static void B5AyKapagiKur()
        {
            var k = new GameObject("B5_AyKapagi").transform;
            B5Canak(k, "Baslik", new[] { new Vector2(0.046f, 0f), new Vector2(0.046f, 0.016f), new Vector2(0.042f, 0.026f), new Vector2(0.03f, 0.031f), new Vector2(0f, 0.033f) }, B5Lacivert, Vector3.zero);
            var ust = Bos("Desen", k, new Vector3(0, 0.0335f, 0), 0); ust.localEulerAngles = new Vector3(90f, 0, 0); // x-y düzlemi yukarı baksın
            B5Hilal(ust, "Hilal", new Vector3(0.006f, 0f, 0f), 0.017f, 0.009f, 0.004f, B5AySarisi, KM.Duz, 5);
            Kutu(ust, "Yildiz", new Vector3(0.007f, 0.007f, 0.003f), 0.3f, KM.Duz, B5AySarisi, new Vector3(0.022f, 0.014f, 0f)).transform.localEulerAngles = new Vector3(0, 0, 45);
            Kutu(ust, "Yildiz", new Vector3(0.006f, 0.006f, 0.003f), 0.3f, KM.Duz, B5AySarisi, new Vector3(0.018f, -0.018f, 0f)).transform.localEulerAngles = new Vector3(0, 0, 45);
            var s = KucukEsya(k, "ayKapagi", new Vector3(0, 0.017f, 0), new Vector3(0.092f, 0.034f, 0.092f), 0.1f, 0.05f, FizikMalzemesi("Plastik", 0.35f, 0.5f), B5Lacivert);
            s.hoplama = 2f;
            Kaydet(k, "Esya/B5_AyKapagi");
        }

        /// Duvara düşen ay (arka duvarda, görünmez başlar): hilal ay sprite'ı, yuvarlak ışık halesi ve yumuşak nokta ışık.
        /// B5_DuvarAyi kimliği "duvarAyi". Önü yerel -z (oda tarafı).
        static void B5DuvarAyiKur()
        {
            var k = new GameObject("B5_DuvarAyi").transform;
            var hale = Bos("Hale", k, new Vector3(0, 0, -0.006f), 0).gameObject.AddComponent<SpriteRenderer>();
            hale.sprite = Sprite_("Simgeler/b5Hale"); hale.color = new Color(1f, 0.90f, 0.66f, 1f); hale.sortingOrder = 0;
            hale.transform.localScale = Vector3.one * 0.32f;
            var ay = Bos("Ay", k, new Vector3(0, 0, -0.012f), 0).gameObject.AddComponent<SpriteRenderer>();
            ay.sprite = Sv8Simge("ay"); ay.color = new Color(0.98f, 0.92f, 0.66f, 1f); ay.sortingOrder = 1;
            ay.transform.localScale = Vector3.one * 0.18f;
            var lg = Bos("Isik", k, new Vector3(0, 0, -0.3f), 0);
            var L = lg.gameObject.AddComponent<Light>();
            L.type = LightType.Point; L.range = 1.8f; L.color = new Color(1f, 0.93f, 0.72f); L.intensity = 0f; L.shadows = LightShadows.None; L.enabled = false;
            var da = k.gameObject.AddComponent<B5_DuvarAyi>();
            da.kimlik = "duvarAyi"; da.fener = "fener"; da.ay = ay; da.hale = hale; da.isik = L;
            Kaydet(k, "Mobilya/B5_DuvarAyi");
        }

        /// Hilal ay yastığı (peluş, 30 cm): kalın, yumuşak yay; uykulu kapalı göz ve pembe yanak. Gizli çözüm eşyası (Sv36).
        /// Kimlik "ayYastigi". Kök tabanın ortası, yüzü -z.
        static void B5AyYastigiKur()
        {
            var k = new GameObject("B5_AyYastigi").transform;
            B5Hilal(k, "Hilal", new Vector3(0, 0.16f, 0), 0.13f, 0.085f, 0.09f, B5AySarisi, KM.Duz, 8);
            // uykulu göz (kapalı, aşağı kıvrık iki çizgi) ve yanak, hilalin kalın yerinde (sol), önde
            var goz = Kutu(k, "Goz", new Vector3(0.028f, 0.006f, 0.006f), 0.5f, KM.Duz, Sv8Koyu, new Vector3(-0.118f, 0.185f, -0.046f)).transform;
            goz.localEulerAngles = new Vector3(0, 0, -12f);
            Kutu(k, "Goz", new Vector3(0.012f, 0.005f, 0.006f), 0.5f, KM.Duz, Sv8Koyu, new Vector3(-0.1f, 0.18f, -0.046f)).transform.localEulerAngles = new Vector3(0, 0, -40f);
            Kutu(k, "Yanak", new Vector3(0.026f, 0.016f, 0.006f), 0.5f, KM.Duz, new Color(0.90f, 0.60f, 0.52f), new Vector3(-0.106f, 0.15f, -0.045f));
            // gece takkesi püskülü (uçta küçük top)
            Kutu(k, "Puskul", new Vector3(0.028f, 0.028f, 0.028f), 0.5f, KM.Duz, Sv8Krem, new Vector3(0.07f, 0.28f, 0f), true);
            var s = KucukEsya(k, "ayYastigi", new Vector3(-0.05f, 0.16f, 0), new Vector3(0.24f, 0.3f, 0.09f), 0.15f, 0.12f, FizikMalzemesi("Kumas", 0.05f, 0.9f), B5AySarisi);
            s.hoplama = 1.6f;
            Kaydet(k, "Oyuncak/B5_AyYastigi");
        }

        /// Gıcırtılı lastik ördek: Oyuncak/LastikOrdek kopyası + B5_Gicirti (oyuncunun attığı/hoplattığı ördek çarpınca öter).
        static void B5OrdekKur()
        {
            var k = B5Kopya("Oyuncak/LastikOrdek", "B5_GicirtiliOrdek");
            if (k == null) return;
            k.gameObject.AddComponent<B5_Gicirti>();
            Kaydet(k, "Oyuncak/B5_GicirtiliOrdek");
        }

        /// Lastik tavuk (gıcırtılı şaka oyuncağı, ~31 cm): uzun boyun, kırmızı ibik ve sakal, turuncu gaga, sarkık ince bacaklar.
        /// Kimlik "tavuk"; B5_Gicirti. Kök tabanın ortası, gagası -z.
        static void B5TavukKur()
        {
            var k = new GameObject("B5_LastikTavuk").transform;
            Color s = B5TavukSari;
            Kutu(k, "Govde", new Vector3(0.11f, 0.09f, 0.17f), 0.5f, KM.Plastik, s, new Vector3(0, 0.075f, 0.02f), true);
            Kutu(k, "Kuyruk", new Vector3(0.07f, 0.06f, 0.05f), 0.5f, KM.Plastik, s, new Vector3(0, 0.115f, 0.11f), true).transform.localEulerAngles = new Vector3(-30f, 0, 0);
            Kutu(k, "Boyun", new Vector3(0.036f, 0.13f, 0.036f), 0.5f, KM.Plastik, s, new Vector3(0, 0.15f, -0.065f), true).transform.localEulerAngles = new Vector3(-22f, 0, 0);
            Kutu(k, "Bas", new Vector3(0.05f, 0.055f, 0.062f), 0.5f, KM.Plastik, s, new Vector3(0, 0.215f, -0.095f), true);
            for (int i = 0; i < 3; i++)
                Kutu(k, "Ibik", new Vector3(0.012f, 0.026f - i * 0.004f, 0.018f), 0.5f, KM.Plastik, B5Ibik, new Vector3(0, 0.25f - i * 0.003f, -0.11f + i * 0.016f));
            Kutu(k, "Gaga", new Vector3(0.02f, 0.016f, 0.032f), 0.5f, KM.Plastik, B5Gaga, new Vector3(0, 0.212f, -0.136f));
            Kutu(k, "Sakal", new Vector3(0.012f, 0.024f, 0.01f), 0.5f, KM.Plastik, B5Ibik, new Vector3(0, 0.19f, -0.125f));
            foreach (int x in new[] { -1, 1 })
            {
                Kutu(k, "Goz", new Vector3(0.004f, 0.012f, 0.012f), 0.4f, KM.Duz, Sv8Koyu, new Vector3(x * 0.026f, 0.225f, -0.105f)).transform.localEulerAngles = new Vector3(45f, 0, 0);
                Kutu(k, "Goz", new Vector3(0.004f, 0.012f, 0.012f), 0.4f, KM.Duz, Sv8Koyu, new Vector3(x * 0.026f, 0.225f, -0.105f)).transform.localEulerAngles = new Vector3(-45f, 0, 0); // çarpı göz: şaka tavuğu
                Kutu(k, "Bacak", new Vector3(0.01f, 0.04f, 0.01f), 0.5f, KM.Plastik, B5Gaga, new Vector3(x * 0.028f, 0.022f, 0.03f));
                Kutu(k, "Ayak", new Vector3(0.03f, 0.006f, 0.034f), 0.4f, KM.Plastik, B5Gaga, new Vector3(x * 0.028f, 0.003f, 0.018f));
            }
            var e = KucukEsya(k, "tavuk", new Vector3(0, 0.13f, -0.02f), new Vector3(0.11f, 0.26f, 0.27f), 0.14f, 0.06f, FizikMalzemesi("Lastik", 0.55f, 0.6f), s);
            e.hoplama = 2.6f;
            Buyut(k, 1.15f, 0.07f);
            k.gameObject.AddComponent<B5_Gicirti>();
            Kaydet(k, "Oyuncak/B5_LastikTavuk");
        }

        /// Tahta oyuncak sandığı (70 x 40 x 42 cm, kısa ayaklı): kapağı arka kenardaki menteşeden yukarı açılır; açık başlar.
        /// Acilir (Kapak) kimlik "sandik": içine konan oyuncak serbest yuva "sandikIci"; kapanınca "Konuldu → sandikKapali".
        /// Önü -z; arkası duvara ~8 cm boşlukla konur (açık kapak duvara değmesin).
        static void B5SandikKur()
        {
            const float w = 0.7f, h = 0.4f, d = 0.42f, t = 0.025f, taban = 0.04f;
            float yh = h - taban;
            var k = new GameObject("B5_OyuncakSandigi").transform;
            foreach (var (x, z) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
                Kutu(k, "Ayak", new Vector3(0.05f, taban, 0.05f), 0.4f, KM.Duz, B5SandikKoyu, new Vector3(x * (w / 2 - 0.04f), taban / 2, z * (d / 2 - 0.04f)), true);
            Kutu(k, "Dip", new Vector3(w, 0.02f, d), 0.1f, KM.Ahsap, B5Sandik, new Vector3(0, taban + 0.01f, 0), true);
            Kutu(k, "On", new Vector3(w, yh, t), 0.1f, KM.Ahsap, B5Sandik, new Vector3(0, taban + yh / 2, -d / 2 + t / 2), true);
            Kutu(k, "Arka", new Vector3(w, yh, t), 0.1f, KM.Ahsap, B5Sandik, new Vector3(0, taban + yh / 2, d / 2 - t / 2), true);
            Kutu(k, "Sol", new Vector3(t, yh, d - 2 * t), 0.1f, KM.Ahsap, B5Sandik, new Vector3(-w / 2 + t / 2, taban + yh / 2, 0), true);
            Kutu(k, "Sag", new Vector3(t, yh, d - 2 * t), 0.1f, KM.Ahsap, B5Sandik, new Vector3(w / 2 - t / 2, taban + yh / 2, 0), true);
            // koyu tahta kuşak ve köşe pervazları (süs)
            Kutu(k, "Desen", new Vector3(w + 0.006f, 0.035f, t + 0.006f), 0.3f, KM.Duz, B5SandikKoyu, new Vector3(0, taban + 0.07f, -d / 2 + t / 2));
            Kutu(k, "Desen", new Vector3(w + 0.006f, 0.035f, t + 0.006f), 0.3f, KM.Duz, B5SandikKoyu, new Vector3(0, h - 0.05f, -d / 2 + t / 2));
            foreach (int x in new[] { -1, 1 })
                Kutu(k, "Kose", new Vector3(0.035f, yh, 0.035f), 0.3f, KM.Duz, B5SandikKoyu, new Vector3(x * (w / 2 - 0.012f), taban + yh / 2, -d / 2 + 0.012f));
            // kapak: menteşe arka üst kenarda; kapak gövdesi menteşeden öne (-z) uzanır, önünde pirinç mandal
            var mentese = Bos("Mentese", k, new Vector3(0, h, d / 2), 0);
            Kutu(mentese, "Kapak", new Vector3(w + 0.02f, 0.03f, d + 0.012f), 0.15f, KM.Ahsap, B5Sandik * 1.06f, new Vector3(0, 0.015f, -d / 2), true);
            Kutu(mentese, "KapakKusak", new Vector3(w + 0.024f, 0.012f, 0.05f), 0.3f, KM.Duz, B5SandikKoyu, new Vector3(0, 0.034f, -d / 2));
            Kutu(mentese, "Mandal", new Vector3(0.06f, 0.05f, 0.012f), 0.3f, KM.Plastik, Pirinc, new Vector3(0, -0.012f, -d - 0.012f));
            Carpisma(k, "Desen", "Kose", "KapakKusak", "Mandal");
            var a = k.gameObject.AddComponent<Acilir>();
            a.kimlik = "sandik"; a.tur = Acilir.Tur.Kapak; a.parca = mentese; a.acik = true;
            a.acikDonus = new Vector3(100f, 0, 0); // ön kenar yukarı kalkar, kapak hafif geriye yaslanır
            a.icMerkez = new Vector3(0, taban + yh / 2, 0); a.icBoyut = new Vector3(w - 0.05f, yh, d - 0.05f);
            a.kapaliYer = "sandikKapali";
            var ic = Ekle<Yuva>(k, "IcYeri", new Vector3(0, taban + 0.02f, 0));
            ic.kimlik = "sandikIci"; ic.serbest = true; ic.alan = new Vector2(w / 2 - 0.06f, d / 2 - 0.06f);
            ic.isaret = Kutu(ic.transform, "Isaret", new Vector3(w - 0.12f, 0.006f, d - 0.12f), 0.5f, KM.Plastik, B5Isaret, new Vector3(0, 0.003f, 0)).transform;
            a.icYuva = ic;
            Kaydet(k, "Mobilya/B5_OyuncakSandigi");
        }

        /// Elektrik kesik sigorta kutusu: Esya/SigortaKutusu kopyası, ana şalter aşağıda başlar (salter acik = false).
        /// Şaltere dokununca kalkar: "Dokunuldu salter → acik".
        static void B5SigortaKur()
        {
            var k = B5Kopya("Esya/SigortaKutusu", "B5_SigortaKutusu");
            if (k == null) return;
            foreach (var de in k.GetComponentsInChildren<DokunEsya>(true)) if (de.kimlik == "salter") de.acik = false;
            Kaydet(k, "Esya/B5_SigortaKutusu");
        }

        /// Elektrik kesintisi denetçisi (görünmez, B5_Karanlik): ev kararır, kutu fener yanınca görünür, şalterle ışık gelir.
        static void B5KaranlikKur()
        {
            var k = new GameObject("B5_ElektrikKesik").transform;
            k.gameObject.AddComponent<B5_Karanlik>();
            Kaydet(k, "Esya/B5_ElektrikKesik");
        }

        // ---------------- ortak bölüm parçaları ----------------
        static void B5Cocuk(BolumVerisi b)
        {
            b.oda = Prefab("Oda/CocukOdasi");
            b.kameraYeri = new Vector3(-1.8f, 2.45f, -1.8f); b.kameraAdi = new Metin("kam.cocukOdasi", "ÇOCUK ODASI · KAM 2"); b.odaSiniri = CocukOdasiSiniri;
            b.cocukElinde = null; b.gece = true;
        }

        static void B5Salon(BolumVerisi b)
        {
            b.oda = Prefab("Oda/Salon");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri;
            b.cocukElinde = null; b.gece = true;
        }

        static Gecis B5Koy(string esya, string yer, Sonuc s, string sonraki = null, string kaza = null, bool hemen = false, bool erken = false, bool gizli = false, bool alir = false) =>
            new Gecis { olay = OlayTuru.Konuldu, esya = esya, yer = yer, sonuc = s, sonraki = sonraki, kaza = kaza, hemen = hemen, erken = erken, gizli = gizli, alir = alir };

        static Gecis B5Dokun(string esya, string yer, Sonuc s, string sonraki = null, string kaza = null, bool hemen = false, bool gizli = false, bool alir = false) =>
            new Gecis { olay = OlayTuru.Dokunuldu, esya = esya, yer = yer, sonuc = s, sonraki = sonraki, kaza = kaza, hemen = hemen, gizli = gizli, alir = alir };

        /// Uyku durumu: çocuk esner, ağır ağır hedefe (yatak, kanepe) gider; varınca başarı.
        static Durum B5Uyku(string kimlik, string hedef, Metin plan, float yaklasma = 0.6f) => new Durum
        {
            kimlik = kimlik, planYazisi = plan, niyetSimge = Sv8Simge("ay"), niyetRenk = B5Gece, hedef = hedef, yaklasma = yaklasma, hizCarpani = 0.6f,
            varinca = Varis.Basari, gecisler = new Gecis[0],
        };

        // ================================================================ Sv33: Çocuk odası — Yastık Adası
        /// Güdü: "Yer lav oldu!" Çocuk yatağa çıkıp halıdaki küp adalarına atlayacak (küp kayar, popo üstü). F5 zararsız kıl:
        /// iki doğru yol. (1) Yatağın yastığını yanındaki iniş yerine koy → yumuşak iniş, çocuk pof diye atlar (başarı).
        /// (2) Üç küpü de topla (hasır sepete, kule tepesine ya da yükseğe) → ada kalmaz, esneyip yatar. Gizli: ayıcığı iniş yerine
        /// koy (can simidi ayı). Yanlış: küpü iniş yerine ya da yatağa koymak (tam basacağı yer), yastığı çocuğa vermek (yastık savaşı).
        static void Sv33(BolumVerisi b)
        {
            var kup = B5Simge("b5Kup");
            Color kupRenk = new(0.85f, 0.45f, 0.32f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv33.gorev", "Yer lav oldu! Yataktan küp adalarına atlayacak.");
            b.gorevSimge = kup;
            b.bitisYazisi = new Metin("sv33.bitis", "Lav söndü, kahraman uyudu.");
            B5Cocuk(b);
            var yatak = new Vector3(1.38f, 0, 0.88f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = yatak },
                Minder("YatakYastigi", "yatakYastigi", yatak),
                // yatağın sol yanında iniş yeri (görünmez; ipucunda sarı)
                new Yerlesim { prefab = Prefab("Esya/B5_InisYeri"), konum = new Vector3(0.45f, 0f, 1.15f) },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(-0.3f, 0.002f, 0.4f) },
                // lav gölündeki adalar: yataktan halıya doğru üç küp
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.35f, 0.1f, 0.7f), aci = 15 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup2", konum = new Vector3(-0.1f, 0.1f, 0.42f), aci = 40, renk = new Color(0.30f, 0.62f, 0.56f, 1f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup3", konum = new Vector3(-0.55f, 0.1f, 0.15f), aci = 70, renk = new Color(0.90f, 0.72f, 0.32f, 1f) },
                new Yerlesim { prefab = Prefab("Esya/B5_KupToplayici"), konum = Vector3.zero },
                // arka duvar: kedi kulesi (alt katında ayıcık, gizli), hasır sepet köşede, gece lambası ve uyku çizelgesi
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(-0.3f, 0, 1.7f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Ayi"), konum = new Vector3(-0.42f, 0.745f, 1.69f), aci = 200 },
                new Yerlesim { prefab = Prefab("Mobilya/B5_OyuncakSepeti"), konum = new Vector3(-1.45f, 0, 1.6f), aci = 10 },
                new Yerlesim { prefab = Prefab("Esya/Sv8GeceLambasi"), konum = new Vector3(0.55f, 0.3f, 1.985f) },
                new Yerlesim { prefab = Prefab("Mobilya/Sv8UykuCizelgesi"), konum = new Vector3(1.12f, 1.5f, 1.985f) },
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(1.7f, 0, -0.5f) },
            };
            b.cocukYeri = new Vector3(-0.9f, 0, -1.3f); b.cocukAci = 40f;
            b.ilkDurum = "ada";

            var gecis = new List<Gecis>
            {
                B5Dokun("kupler", "toplandi", Sonuc.SonrakiDurum, "uyku"),
                B5Koy("yatakYastigi", "inisYeri", Sonuc.SonrakiDurum, "pof"),
                B5Koy("ayi", "inisYeri", Sonuc.SonrakiDurum, "pof", gizli: true),
                B5Koy("yatakYastigi", "cocuk", Sonuc.Kaza, kaza: "yastikSavasi", hemen: true),
            };
            foreach (var k in new[] { "kup1", "kup2", "kup3" })
            {
                // mantıklı ama yanlış: küp tam basacağı yerde
                gecis.Add(B5Koy(k, "inisYeri", Sonuc.Kaza, kaza: "kupInis"));
                gecis.Add(B5Koy(k, "yatak", Sonuc.Kaza, kaza: "kupYatak"));
            }
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "ada", niyetSimge = kup, niyetRenk = kupRenk, hedef = "yatakKenari", yaklasma = 0.6f, hizCarpani = 0.9f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ada",
                    gecisler = gecis.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("yatakYastigi", "inisYeri", new Metin("sv33.ipucu.yastik", "Yatağın yastığını yanındaki iniş yerine koy: lava yumuşak iniş!")) },
                },
                new Durum
                {
                    // yastık (ya da ayıcık) iniş yerinde: çocuk oraya pof diye atlar, kıkırdar
                    planYazisi = new Metin("sv33.plan.pof", "Lav gölüne yastık adası: pof diye inecek!"),
                    kimlik = "pof", niyetSimge = B5Simge("b5Yatak"), niyetRenk = kupRenk, hedef = "inisYeri", yaklasma = 0.3f, hizCarpani = 0.8f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
                B5Uyku("uyku", "yatakKenari", new Metin("sv33.plan.uyku", "Adalar toplandı, lav kurudu: esneyerek yatağa!")),
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "ada", yazi = new Metin("sv33.kaza.ada", "Yataktan küp adasına atladı: ada kaydı, popo üstü pat!"), nereye = "kup1", yaklasma = 0.3f },
                new Kaza { kimlik = "kupInis", yazi = new Metin("sv33.kaza.kupInis", "Tam iniş yerinde küp: ayak küpe, küp kaçtı, çocuk halıda!"), nereye = "inisYeri", yaklasma = 0.35f },
                new Kaza { kimlik = "kupYatak", yazi = new Metin("sv33.kaza.kupYatak", "Yataktaki küp tramplen oldu: küp tavana, çocuk yorganın altına!"), nereye = "yatakKenari", yaklasma = 0.6f },
                new Kaza { kimlik = "yastikSavasi", yazi = new Metin("sv33.kaza.yastikSavasi", "Yastığı kaptı: yastık savaşı! Oda kuş tüyü kar küresi oldu."), kirilan = "yatakYastigi", yaklasma = 0.4f },
            };
        }

        // ================================================================ Sv34: Çocuk odası — Karanlıktan Korkuyor
        /// Güdü: oda karanlık, çocuk korkuyor; parmak uçlarında kapıya gidiyor (anne-babasının yatağına kaçacak, kimse uyuyamaz).
        /// F17 ilk öğretim: çekmecedeki pili yastığın altındaki fenere tak, fenere dokun → sıcak ışık yanar, çocuk fenere koşar,
        /// sarılır (başarı). Mantıklı ama eksik: sönük feneri vermek (sallar, "yanmıyor", yoluna devam eder: erken). Yanlış: masa
        /// lambasını vermek (kablo gerilir, lamba düşer), pili vermek. Gizli: ayıcığı ver (nöbetçi ayı).
        static void Sv34(BolumVerisi b)
        {
            var kapi = B5Simge("b5Kapi");
            Color korku = new(0.55f, 0.50f, 0.78f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv34.gorev", "Karanlık oda, titreyen çocuk: anne-babaya kaçıyor!");
            b.gorevSimge = B5Simge("b5Fener");
            b.bitisYazisi = new Metin("sv34.bitis", "Fener yandı, canavarlar kaçtı, uyku geldi.");
            B5Cocuk(b);
            var yatak = new Vector3(1.38f, 0, 0.88f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = yatak },
                // yastığın altında pilsiz fener
                new Yerlesim { prefab = Prefab("Esya/B5_Fener"), konum = new Vector3(1.38f, 0.37f, 1.34f), aci = 70 },
                Minder("YatakYastigi", "yatakYastigi", yatak, 0f, 0.07f),
                // pencerenin solunda çekmeceli dolap: orta çekmecede pil
                new Yerlesim { prefab = Prefab("Mobilya/CekmeceliDolap"), konum = new Vector3(-1.2f, 0, 1.75f) },
                new Yerlesim { prefab = Prefab("Esya/Pil"), konum = new Vector3(-1.1f, 0.36f, 1.765f), aci = 30 },
                // komodin ve masa lambası (yanlış: lambayı vermek)
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(1.7f, 0, -0.5f) },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(1.78f, 0.45f, -0.38f) },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(-0.3f, 0.002f, 0.4f) },
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(0.25f, 0, 1.72f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Ayi"), konum = new Vector3(0.13f, 0.745f, 1.7f), aci = 200 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.9f, 0.1f, 0.1f), aci = 25 },
                // çocuğun kaçacağı yer: kapının önü
                new Yerlesim { prefab = Prefab("Esya/Sv8Isaret"), kimlik = "kapi", konum = new Vector3(1.5f, 0, -1.48f) },
            };
            b.cocukYeri = new Vector3(-0.5f, 0, 0.7f); b.cocukAci = 120f;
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
                        // fener yandı: çocuk korkuyu unutur, fenere koşar, alır, sarılır
                        B5Dokun("fener", "calisti", Sonuc.Basari, alir: true),
                        B5Koy("fener", "cocuk", Sonuc.SonrakiDurum, erken: true), // sönük fener: sallar, yanmıyor, yoluna devam
                        B5Koy("ayi", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv34.bitis.ayi", "Nöbetçi ayı başında: canavarlar kaçtı, uyku geldi."),
                        B5Koy("lamba", "cocuk", Sonuc.Kaza, kaza: "lambaVer", hemen: true),
                        B5Koy("pil", "cocuk", Sonuc.Kaza, kaza: "pilVer", hemen: true),
                    },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("pil", "fenerPil", new Metin("sv34.ipucu.pil", "Çekmecedeki pili yastığın altındaki fenere tak.")),
                        new IpucuAdim("fener", null, new Metin("sv34.ipucu.fener", "Fenere dokun: ışık yansın, korku kaçsın!")),
                    },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kapi", yazi = new Metin("sv34.kaza.kapi", "Kapıyı açıp anne-babanın yatağına daldı: babanın horlaması bitti, kimse uyuyamadı!"), nereye = "kapi", yaklasma = 0.3f },
                new Kaza { kimlik = "lambaVer", yazi = new Metin("sv34.kaza.lambaVer", "Masa lambasını kucakladı: kablo gerildi, lamba fırladı, çat!"), kirilan = "lamba", yaklasma = 0.4f },
                new Kaza { kimlik = "pilVer", yazi = new Metin("sv34.kaza.pilVer", "Pili uğur taşı yaptı, sıkı sıkı tuttu, yine de kapıya koştu!"), nereye = "kapi", yaklasma = 0.3f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv34.kaza.kirildi", "Çat! Lamba kırıldı, oda daha da karardı."), kirilan = "lamba" },
            };
        }

        // ================================================================ Sv35: Salon — Sessiz Gece
        /// Güdü: kedi halıda mışıl mışıl; çocuk gıcırtılı oyuncaklarla oynayacak (önce ördek, sonra lastik tavuk). F18 sessizlik:
        /// oyuncakları sessizce (sürükleyip yavaşça) açık sandığa koy ve kapağı kapat (ya da kapaklı dolaba kapat). Gıcırtı = kedi
        /// uyanır: oyuncağı atmak, hoplatmak, yere düşürmek "VİİİK" (B5_Gicirti, kaza hemen). Mantıklı ama yanlış: oyuncağı açık
        /// sandıkta bırakmak (kapağı açık: çocuk alır), kanepeye koymak (üstüne oturur). Zincir: ördek → tavuk → uyku (kanepede).
        /// Gizli: ayıcığı ver (hiç gıcırdamayan oyuncak).
        static void Sv35(BolumVerisi b)
        {
            var ordek = B5Simge("b5Ordek"); var tavuk = B5Simge("b5Tavuk");
            Color sari = new(0.95f, 0.80f, 0.35f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv35.gorev", "Kedi uyuyor, çocuk gıcırtılı oyuncaklara gidiyor!");
            b.gorevSimge = ordek;
            b.bitisYazisi = new Metin("sv35.bitis", "Tek gıcırtı yok: kedi de çocuk da horul horul.");
            B5Salon(b);
            var kanepe = new Vector3(-0.6f, 0, 1.9f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = kanepe },
                Minder("KanepeMinderiSol", "yastik1", kanepe),
                Minder("KanepeMinderiSag", "yastik2", kanepe),
                new Yerlesim { prefab = Prefab("Oyuncak/Ayi"), konum = new Vector3(-1.1f, 0.42f, 1.72f), aci = 20 },
                new Yerlesim { prefab = Prefab("Mobilya/Televizyon"), konum = new Vector3(1.2f, 0, 2.27f) },
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-2.15f, 0, 2.15f) },
                new Yerlesim { prefab = Prefab("Mobilya/Tablo"), konum = new Vector3(-0.6f, 1.45f, 2.45f) },
                // sağ duvar: açık oyuncak sandığı (kapı ile pencere arası), kapaklı dolap kapının berisinde
                new Yerlesim { prefab = Prefab("Mobilya/B5_OyuncakSandigi"), konum = new Vector3(2.15f, 0, 1.0f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(2.27f, 0, -1.3f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(-0.2f, 0, -0.8f) },
                // halıda uyuyan kedi; burnunun dibinde ördek; tavuk masada
                new Yerlesim { prefab = Prefab("Karakter/Kedi"), konum = new Vector3(0.05f, 0.01f, 0.45f), aci = 200, durum = "uyuyor" },
                new Yerlesim { prefab = Prefab("Oyuncak/B5_GicirtiliOrdek"), konum = new Vector3(0.6f, 0.01f, 0.8f), aci = 210 },
                new Yerlesim { prefab = Prefab("Oyuncak/B5_LastikTavuk"), konum = new Vector3(-0.1f, 0.725f, -0.7f), aci = 120 },
            };
            b.cocukYeri = new Vector3(-1.3f, 0, -1.4f); b.cocukAci = 45f;
            b.ilkDurum = "ordek";

            // her durumda: gıcırtı kediyi uyandırır (hemen); ayıcık gizli çözüm
            Gecis Gicirti() => B5Dokun(null, "gicirdadi", Sonuc.Kaza, kaza: "gicirti", hemen: true);
            Gecis Ayi() => B5Koy("ayi", "cocuk", Sonuc.Basari, gizli: true, alir: true);
            Gecis[] Oyuncak(string esya, string sonraki, string diger)
            {
                var l = new List<Gecis>
                {
                    Gicirti(),
                    B5Koy(esya, "sandikKapali", Sonuc.SonrakiDurum, sonraki),
                    B5Koy(esya, "dolapKapali", Sonuc.SonrakiDurum, sonraki),
                    // mantıklı ama yanlış: kapak açık kaldı / kanepe
                    B5Koy(esya, "sandikIci", Sonuc.Kaza, kaza: "acikKalmis"),
                    B5Koy(esya, "dolapIci", Sonuc.Kaza, kaza: "acikKalmis"),
                    B5Koy(esya, "kanepe", Sonuc.Kaza, kaza: "kanepe"),
                    B5Koy(esya, "cocuk", Sonuc.Kaza, kaza: "verdin", hemen: true),
                    Ayi(),
                };
                if (diger != null)
                {
                    // öteki oyuncak önceden sessizce kapatıldı: doğru ama erken (sırası gelince sayılır)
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
                    gecisler = Oyuncak("ordek", "tavuk", "tavuk"),
                    ipucuAdimlari = Adimlar("ordek", "ordek"),
                },
                new Durum
                {
                    planYazisi = new Metin("sv35.plan.tavuk", "Ördek sustu! Şimdi gözü lastik tavukta."),
                    kimlik = "tavuk", niyetSimge = tavuk, niyetRenk = sari, hedef = "tavuk", yaklasma = 0.45f, hizCarpani = 0.75f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tavuk",
                    gecisler = Oyuncak("tavuk", "uyku", null),
                    ipucuAdimlari = Adimlar("tavuk", "tavuk"),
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

        // ================================================================ Sv36: Çocuk odası — Ay Işığı
        /// Güdü: çocuk ayı görmek istiyor; sandalyeye çıkıp pencereyi açacak (soğuk rüzgâr, perdeler uçar). F17: feneri ay
        /// projektörüne çevir. Yastığın altındaki pili fenere tak, çekmecedeki ay kapağını fenerin camına tak, fenere dokun →
        /// duvarda hilal ay doğar (B5_DuvarAyi), çocuk yatağından seyreder. Mantıklı ama eksik: kapaksız feneri yakmak → duvarda
        /// yuvarlak leke, çocuk güneş sanar (bekleyen kaza; kapağı takıp yeniden yakınca düzelir). Yanlış: kapağı çocuğa vermek
        /// (korsan olur, pencereye). Sönük fener vermek erken. Gizli: kule tepesindeki ay yastığını ver (kendi ayı kucağında).
        static void Sv36(BolumVerisi b)
        {
            var ay = Sv8Simge("ay");
            Color ayRenk = new(0.95f, 0.85f, 0.50f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv36.gorev", "Ayı görmek istiyor: pencereyi ardına kadar açacak!");
            b.gorevSimge = ay;
            b.bitisYazisi = new Metin("sv36.bitis", "Odaya ay doğdu, çocuğa uyku.");
            B5Cocuk(b);
            var yatak = new Vector3(1.38f, 0, 0.88f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = yatak },
                // yastığın altında pil
                new Yerlesim { prefab = Prefab("Esya/Pil"), konum = new Vector3(1.38f, 0.38f, 1.34f), aci = 30 },
                Minder("YatakYastigi", "yatakYastigi", yatak, 0f, 0.07f),
                // komodinde pilsiz fener (camı yatağın ayak ucuna bakar)
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(1.7f, 0, -0.5f) },
                new Yerlesim { prefab = Prefab("Esya/B5_Fener"), konum = new Vector3(1.72f, 0.45f, -0.48f), aci = 0 },
                // pencerenin solunda çekmeceli dolap: orta çekmecede ay kapağı; pencerenin altında sandalye
                new Yerlesim { prefab = Prefab("Mobilya/CekmeceliDolap"), konum = new Vector3(-1.55f, 0, 1.75f) },
                new Yerlesim { prefab = Prefab("Esya/B5_AyKapagi"), konum = new Vector3(-1.48f, 0.318f, 1.765f), aci = 20 },
                new Yerlesim { prefab = Prefab("Mobilya/Sandalye"), konum = new Vector3(-0.6f, 0, 1.62f), aci = 180 },
                new Yerlesim { prefab = Prefab("Esya/Sv8Isaret"), kimlik = "pencere", konum = new Vector3(-0.6f, 0, 1.25f) },
                // kedi kulesi; tepesinde ay yastığı (gizli); arka duvarda ayın düşeceği yer
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(0.25f, 0, 1.72f) },
                new Yerlesim { prefab = Prefab("Oyuncak/B5_AyYastigi"), konum = new Vector3(0.33f, 1.5f, 1.72f), aci = 0 },
                new Yerlesim { prefab = Prefab("Mobilya/B5_DuvarAyi"), konum = new Vector3(0.62f, 2.05f, 1.985f) },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(-0.3f, 0.002f, 0.4f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.2f, 0.1f, -0.6f), aci = 20 },
            };
            b.cocukYeri = new Vector3(0.3f, 0, -1.0f); b.cocukAci = 330f;
            b.ilkDurum = "pencere";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "pencere", niyetSimge = ay, niyetRenk = ayRenk, hedef = "pencere", yaklasma = 0.3f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "pencere",
                    gecisler = new[]
                    {
                        B5Dokun("duvarAyi", "ay", Sonuc.SonrakiDurum, "ay"),
                        // kapaksız fener: duvarda yuvarlak leke = güneş (oyuncu kapağı takıp yeniden yakarak düzeltebilir)
                        B5Dokun("duvarAyi", "isik", Sonuc.Kaza, kaza: "gunes"),
                        B5Koy("ayKapagi", "cocuk", Sonuc.Kaza, kaza: "korsan", hemen: true),
                        B5Koy("fener", "cocuk", Sonuc.SonrakiDurum, erken: true),
                        B5Koy("ayYastigi", "cocuk", Sonuc.Basari, gizli: true, alir: true),
                    },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("pil", "fenerPil", new Metin("sv36.ipucu.pil", "Yastığın altındaki pili komodindeki fenere tak.")),
                        new IpucuAdim("ayKapagi", "fenerKapak", new Metin("sv36.ipucu.kapak", "Çekmecedeki ay kapağını fenerin camına tak.")),
                        new IpucuAdim("fener", null, new Metin("sv36.ipucu.fener", "Fenere dokun: duvarda ay doğsun!")),
                    },
                },
                B5Uyku("ay", "yatakKenari", new Metin("sv36.plan.ay", "Duvarda ay doğdu! Yatağından seyredecek.")),
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "pencere", yazi = new Metin("sv36.kaza.pencere", "Sandalyeye çıkıp pencereyi açtı: ay yerine buz gibi rüzgâr, perdeler uçtu!"), nereye = "pencere", yaklasma = 0.3f },
                new Kaza { kimlik = "gunes", yazi = new Metin("sv36.kaza.gunes", "Duvarda koca bir güneş! \"Sabah oldu!\" deyip yatakta kahvaltı dansı."), nereye = "yatakKenari", yaklasma = 0.6f },
                new Kaza { kimlik = "korsan", yazi = new Metin("sv36.kaza.korsan", "Ay kapağını göz bandı yaptı: \"Korsan kaptan!\" Sandalyeden pencereye tırmandı."), nereye = "pencere", yaklasma = 0.3f },
            };
        }

        // ================================================================ Sv37: Çocuk odası — Yatak Trambolini
        /// Güdü: yatak trambolin oldu; hop hop. İki adım (F1 + F5), her adım yeni ağır çekim: (1) yatağın başındaki masa lambasını
        /// kaldır (kule tepesi, yüksek, kapalı dolap) → (2) hoplarken yere inecek: yatağın yastığını iniş yerine koy → pof, yorulur,
        /// uyur. Sıra: yastık önce konursa doğru ama erken (çocuk şaşırır, lamba planı sürer). Yanlış: lambayı yere / yatağa koymak,
        /// lambayı ya da yastığı vermek. Gizli: ayıcığı ver (sarılıp yatar).
        static void Sv37(BolumVerisi b)
        {
            var yatakSimge = B5Simge("b5Yatak");
            Color hop = new(0.85f, 0.52f, 0.38f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv37.gorev", "Yatak trambolin oldu! Yanında masa lambası, altında sert zemin.");
            b.gorevSimge = yatakSimge;
            b.bitisYazisi = new Metin("sv37.bitis", "Son hop yastığa: pof! Sonra horultu.");
            B5Cocuk(b);
            var yatak = new Vector3(1.38f, 0, 0.88f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = yatak },
                Minder("YatakYastigi", "yatakYastigi", yatak),
                // yatağın başında komodin ve masa lambası (hoplayınca devrilecek)
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(0.5f, 0, 1.72f) },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(0.52f, 0.45f, 1.74f) },
                new Yerlesim { prefab = Prefab("Esya/B5_InisYeri"), konum = new Vector3(0.45f, 0f, 0.6f) },
                // kedi kulesi (tepesi 1,5 m: lambanın güvenli yeri), kapaklı dolap (üstünde ayıcık)
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(-0.55f, 0, 1.72f) },
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(-1.55f, 0, 1.76f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Ayi"), konum = new Vector3(-1.6f, 0.95f, 1.74f), aci = 200 },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(-0.75f, 0.002f, 0.1f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8GeceLambasi"), konum = new Vector3(0.05f, 0.3f, 1.985f) },
                new Yerlesim { prefab = Prefab("Mobilya/Sv8UykuCizelgesi"), konum = new Vector3(1.38f, 1.55f, 1.985f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.9f, 0.1f, -0.4f), aci = 30 },
            };
            b.cocukYeri = new Vector3(-0.6f, 0, -1.2f); b.cocukAci = 40f;
            b.ilkDurum = "lamba";

            Gecis Ayi() => B5Koy("ayi", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv37.bitis.ayi", "Ayıcığına sarılıp yattı: hoplama bitti, horultu başladı.");
            Gecis YastikVer() => B5Koy("yatakYastigi", "cocuk", Sonuc.Kaza, kaza: "yastikSavasi", hemen: true);
            var lambaGecis = new List<Gecis>();
            foreach (var y in new[] { "kule", "yuksek", "dolapKapali" }) lambaGecis.Add(B5Koy("lamba", y, Sonuc.SonrakiDurum, "inis"));
            lambaGecis.Add(B5Koy("lamba", "yatak", Sonuc.Kaza, kaza: "lambaYatak"));
            foreach (var y in new[] { "yer", "alcak", "hali", "dolap", "dolapIci" }) lambaGecis.Add(B5Koy("lamba", y, Sonuc.Kaza, kaza: "lambaYer"));
            lambaGecis.Add(B5Koy("lamba", "cocuk", Sonuc.Kaza, kaza: "lambaVer", hemen: true));
            lambaGecis.Add(B5Koy("yatakYastigi", "inisYeri", Sonuc.SonrakiDurum, erken: true)); // doğru ama erken: sırası gelince sayılır
            lambaGecis.Add(YastikVer());
            lambaGecis.Add(Ayi());
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "lamba", niyetSimge = yatakSimge, niyetRenk = hop, hedef = "yatakKenari", yaklasma = 0.6f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "lambaDustu",
                    gecisler = lambaGecis.ToArray(),
                    ipucuAdimlari = new[] { new IpucuAdim("lamba", "kule", new Metin("sv37.ipucu.lamba", "Masa lambasını kedi kulesinin tepesine kaldır.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv37.plan.inis", "Lamba güvende! Ama hoplarken yere inecek, popo tehlikede!"),
                    kimlik = "inis", niyetSimge = yatakSimge, niyetRenk = hop, hedef = "yatakKenari", yaklasma = 0.6f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "popo",
                    gecisler = new[]
                    {
                        B5Koy("yatakYastigi", "inisYeri", Sonuc.SonrakiDurum, "uyku"),
                        YastikVer(), Ayi(),
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("yatakYastigi", "inisYeri", new Metin("sv37.ipucu.yastik", "Yatağın yastığını yanındaki iniş yerine koy: pof!")) },
                },
                B5Uyku("uyku", "yatakKenari", new Metin("sv37.plan.uyku", "Son hop yastığa: pof! Hoplamaktan yoruldu, esniyor.")),
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "lambaDustu", yazi = new Metin("sv37.kaza.lambaDustu", "Hop, hop, hop! Üçüncü hopta lamba komodinden uçtu: çat!"), kirilan = "lamba", nereye = "yatakKenari", yaklasma = 0.6f },
                new Kaza { kimlik = "lambaYatak", yazi = new Metin("sv37.kaza.lambaYatak", "Lamba da yatakta hopladı: bir hop yukarı, bir hop yere, çat!"), kirilan = "lamba", nereye = "yatakKenari", yaklasma = 0.6f },
                new Kaza { kimlik = "lambaYer", yazi = new Metin("sv37.kaza.lambaYer", "Yataktan hoplayıp tam yerdeki lambanın yanına indi: çat!"), kirilan = "lamba", yaklasma = 0.4f },
                new Kaza { kimlik = "lambaVer", yazi = new Metin("sv37.kaza.lambaVer", "Lambayla hop hop: disko topu gibi döndü, sonra çat!"), kirilan = "lamba", yaklasma = 0.4f },
                new Kaza { kimlik = "popo", yazi = new Metin("sv37.kaza.popo", "Son hopta yere indi: popo üstü pat! Ağlamadı ama uyku kaçtı."), nereye = "inisYeri", yaklasma = 0.3f },
                new Kaza { kimlik = "yastikSavasi", yazi = new Metin("sv37.kaza.yastikSavasi", "Yastığı kaptı: trambolinde yastık savaşı, tüyler kar gibi!"), kirilan = "yatakYastigi", yaklasma = 0.4f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv37.kaza.kirildi", "Çat! Masa lambası paramparça."), kirilan = "lamba" },
            };
        }

        // ================================================================ Sv38R: Salon — Saat Dokuz (nefes)
        /// Güdü: "Daha saat yedi!" Çocuk televizyonu kendisi açmaya gidiyor (sesi sonuna kadar). F11 tersi + pil: duvar saati
        /// pilsiz, 7'de durmuş; televizyon çekmecesindeki pili saate tak, saate iki kez dokun → 9 (uyku çizelgesindeki ay) → çocuk
        /// esner, kanepeye kıvrılır. Ters köşe tuzak (Sv02 alışkanlığı): pili kumandaya takıp çalıştırmak (çizgi film maratonu).
        /// Yanlış: kumandayı vermek. Gizli: akvaryumun ışığını söndür (balıklar bile uyudu, çocuk esner).
        static void Sv38(BolumVerisi b)
        {
            var saat = B5Simge("b5Saat");
            var tv = Sprite_("Simgeler/cizgifilm") ?? Sprite_("Simgeler/ampul");
            Color tvRenk = new(0.90f, 0.48f, 0.55f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv38.gorev", "\"Daha saat yedi!\" Televizyonu açmaya gidiyor.");
            b.gorevSimge = saat;
            b.bitisYazisi = new Metin("sv38.bitis", "Saat dokuz oldu, uyku da tam vaktinde geldi.");
            B5Salon(b);
            var kanepe = new Vector3(-0.7f, 0, 1.9f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = kanepe },
                Minder("KanepeMinderiSol", "yastik1", kanepe),
                Minder("KanepeMinderiSag", "yastik2", kanepe),
                // arka duvar: pilsiz duvar saati (7'de durmuş) ve uyku çizelgesi kanepenin üstünde; sağda televizyon (çekmecesinde pil)
                new Yerlesim { prefab = Prefab("Esya/Sv8DuvarSaati"), konum = new Vector3(-0.25f, 1.72f, 2.47f) },
                new Yerlesim { prefab = Prefab("Mobilya/Sv8UykuCizelgesi"), konum = new Vector3(-1.15f, 1.58f, 2.485f) },
                new Yerlesim { prefab = Prefab("Mobilya/Televizyon"), konum = new Vector3(1.15f, 0, 2.27f) },
                new Yerlesim { prefab = Prefab("Esya/Pil"), konum = new Vector3(1.25f, 0.13f, 2.24f), aci = 80 },
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-2.15f, 0, 2.15f) },
                // sağ duvar: akvaryum (ışığı açık; gizli çözüm)
                new Yerlesim { prefab = Prefab("Mobilya/Sv8Akvaryum"), konum = new Vector3(2.25f, 0, 1.0f), aci = 90 },
                // ortada masa, üstünde kumanda (ters köşe tuzak)
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(0.1f, 0, -0.6f) },
                new Yerlesim { prefab = Prefab("Esya/Kumanda"), kimlik = "kumanda", konum = new Vector3(0f, 0.725f, -0.55f), aci = 70 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.9f, 0.09f, 0.4f), aci = 20 },
            };
            b.cocukYeri = new Vector3(-1.3f, 0, -0.9f); b.cocukAci = 50f;
            b.ilkDurum = "tv";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "tv", niyetSimge = tv, niyetRenk = tvRenk, hedef = "tv", yaklasma = 0.7f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tvKendi",
                    gecisler = new[]
                    {
                        B5Dokun("saat", "9", Sonuc.SonrakiDurum, "uyku"),
                        B5Dokun("akvaryumIsigi", "kapali", Sonuc.SonrakiDurum, "uyku", gizli: true),
                        // ters köşe: Sv02'deki gibi pili kumandaya takıp çalıştırmak burada çizgi film maratonu
                        B5Dokun("kumanda", "calisti", Sonuc.Kaza, kaza: "tv", hemen: true),
                        B5Koy("kumanda", "cocuk", Sonuc.Kaza, kaza: "kumandaVer", hemen: true),
                    },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("pil", "saatPil", new Metin("sv38.ipucu.pil", "Televizyon çekmecesindeki pili duvar saatine tak.")),
                        new IpucuAdim("saat", null, new Metin("sv38.ipucu.saat", "Saate dokunarak ilerlet: uyku çizelgesindeki saate getir.")),
                    },
                },
                B5Uyku("uyku", "kanepe", new Metin("sv38.plan.uyku", "Saat dokuz olmuş! Esneyerek kanepeye kıvrıldı."), 0.5f),
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "tvKendi", yazi = new Metin("sv38.kaza.tvKendi", "Televizyonu kendisi açtı: ses sonuna kadar, bütün apartman uyandı!"), nereye = "tv", yaklasma = 0.6f },
                new Kaza { kimlik = "tv", yazi = new Metin("sv38.kaza.tv", "Kumanda çalıştı, çizgi film başladı: gece yarısı maratonu!"), nereye = "tv", yaklasma = 0.9f },
                new Kaza { kimlik = "kumandaVer", yazi = new Metin("sv38.kaza.kumandaVer", "Kumandayı kaptı: \"Bir bölüm daha!\" Kanal kanal gezdi, uyku kaçtı."), nereye = "tv", yaklasma = 0.9f },
            };
        }

        // ================================================================ Sv39: Koridor — Elektrik Kesildi
        /// Güdü: elektrik kesildi, koridor zifiri karanlık (B5_Karanlik). Çocuk korkuyla dış kapıya gidiyor (komşunun zilini çalacak).
        /// F17 + F10, iki adım, her adım yeni ağır çekim: (1) konsolun üst çekmecesindeki fenere alt çekmecedeki pili tak, yak →
        /// ışıkta sigorta kutusu görünür (karanlıkta dokunulamaz); çocuk bu kez şalteri kendisi kaldırmak için ayakkabılığa
        /// tırmanacak → (2) kutuyu aç, kırmızı şalteri kaldır → ev aydınlanır, çocuk esneyerek odasına. Sönük fener vermek erken.
        /// Yanlış: pili vermek. Gizli (2. adımda): yanan feneri çocuğa ver (ışık elinde, korkmaz, gider yatar).
        static void Sv39(BolumVerisi b)
        {
            var kapi = B5Simge("b5Kapi"); var ampul = Sprite_("Simgeler/ampul") ?? B5Simge("b5Fener");
            Color korku = new(0.55f, 0.50f, 0.78f), elektrik = new(0.98f, 0.82f, 0.40f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv39.gorev", "Elektrik kesildi! Çocuk karanlıkta dış kapıya gidiyor.");
            b.gorevSimge = B5Simge("b5Fener");
            b.bitisYazisi = new Metin("sv39.bitis", "Işıklar geldi, korku gitti, uyku geldi.");
            b.oda = Prefab("Oda/Koridor");
            b.kameraYeri = new Vector3(-1.0f, 2.5f, -2.6f); b.kameraAdi = new Metin("kam.koridor", "KORİDOR · KAM 3"); b.odaSiniri = S04Sinir;
            b.cocukElinde = null; b.gece = true;
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Esya/B5_ElektrikKesik"), konum = Vector3.zero },
                // sağ duvar, uzakta: konsol (üst çekmecede fener, alt çekmecede pil)
                new Yerlesim { prefab = Prefab("Mobilya/KrdKonsol"), konum = new Vector3(0.94f, 0, 1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/B5_Fener"), konum = new Vector3(0.955f, 0.632f, 1.7f), aci = 0 },
                new Yerlesim { prefab = Prefab("Esya/Pil"), konum = new Vector3(0.955f, 0.49f, 1.95f), aci = 30 },
                // sağ duvar, yakında: ayakkabılık, üstünde (1,55 m) sigorta kutusu (şalter aşağıda)
                new Yerlesim { prefab = Prefab("Mobilya/KrdAyakkabilik"), konum = new Vector3(1.0f, 0, -1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/B5_SigortaKutusu"), konum = new Vector3(1.14f, 1.55f, -1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/KrdPortmanto"), konum = new Vector3(1.2f, 0, -0.6f), aci = 90 },
                // yerde terlikler (fizik eşyası)
                new Yerlesim { prefab = Prefab("Esya/KrdTerlik"), kimlik = "terlik1", konum = new Vector3(-0.35f, 0, 0.9f), aci = 15 },
                new Yerlesim { prefab = Prefab("Esya/KrdTerlik"), kimlik = "terlik2", konum = new Vector3(-0.18f, 0, 1.02f), aci = -10 },
                // çocuğun odasına dönüş yolu (kameranın önü)
                new Yerlesim { prefab = Prefab("Esya/Sv8Isaret"), kimlik = "odaYolu", konum = new Vector3(-0.55f, 0, -2.2f) },
            };
            b.cocukYeri = new Vector3(-0.4f, 0, -0.5f); b.cocukAci = 15f;
            b.ilkDurum = "karanlik";
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "karanlik", niyetSimge = kapi, niyetRenk = korku, hedef = "disKapi", yaklasma = 0.5f, hizCarpani = 0.7f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kapi",
                    gecisler = new[]
                    {
                        B5Dokun("fener", "calisti", Sonuc.SonrakiDurum, "salter"),
                        B5Koy("fener", "cocuk", Sonuc.SonrakiDurum, erken: true),
                        B5Koy("pil", "cocuk", Sonuc.Kaza, kaza: "pilVer", hemen: true),
                    },
                    ipucuAdimlari = new[]
                    {
                        new IpucuAdim("pil", "fenerPil", new Metin("sv39.ipucu.pil", "Konsolun alt çekmecesindeki pili üst çekmecedeki fenere tak.")),
                        new IpucuAdim("fener", null, new Metin("sv39.ipucu.fener", "Fenere dokun: karanlıkta sigorta kutusunu bul!")),
                    },
                },
                new Durum
                {
                    planYazisi = new Metin("sv39.plan.salter", "Fener yandı, sigorta kutusu göründü! Ama şalteri kendisi kaldıracak!"),
                    kimlik = "salter", niyetSimge = ampul, niyetRenk = elektrik, hedef = "sigortaKutusu", yaklasma = 0.45f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "tirmanma",
                    gecisler = new[]
                    {
                        B5Dokun("salter", "acik", Sonuc.SonrakiDurum, "uyku"),
                        B5Koy("fener", "cocuk", Sonuc.Basari, gizli: true, alir: true).BitisIle("sv39.bitis.fener", "Işık elinde, korku gitti, uyku geldi."),
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("sigortaKutusu", null, new Metin("sv39.ipucu.salter", "Sigorta kutusunu aç, kırmızı şalteri kaldır: ışıklar gelsin!")) },
                },
                B5Uyku("uyku", "odaYolu", new Metin("sv39.plan.uyku", "Işıklar geldi! Esneyerek odasına gidiyor."), 0.3f),
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kapi", yazi = new Metin("sv39.kaza.kapi", "Karanlıkta dış kapıyı açtı: pijamayla komşunun zilini çaldı, ding dong!"), nereye = "disKapi", yaklasma = 0.5f },
                new Kaza { kimlik = "pilVer", yazi = new Metin("sv39.kaza.pilVer", "Pili cebine attı: \"Bu benim uğurlu taşım!\" Karanlıkta kapıya koştu."), nereye = "disKapi", yaklasma = 0.5f },
                new Kaza { kimlik = "tirmanma", yazi = new Metin("sv39.kaza.tirmanma", "Ayakkabılığa tırmandı, şaltere uzandı: ayakkabılar şelale gibi döküldü!"), nereye = "sigortaKutusu", yaklasma = 0.45f },
            };
        }
    }
}
