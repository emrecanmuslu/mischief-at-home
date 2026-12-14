using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Keşif ve bulmaca katmanı (kullanıcı kuralı 2026-12-13): açılır çekmeceli/kapaklı mobilya, sigorta kutusu,
    /// anahtar, pil, kaşık. Mobilyaların önü yerel -z; içi boş gövde (eşya çekmecede/dolapta gerçekten durur).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Color Pirinc = new(0.86f, 0.68f, 0.32f), Kulp = new(0.80f, 0.64f, 0.36f), CekmeceIc = new(0.80f, 0.58f, 0.38f);

        static void KesifPrefablariKur()
        {
            CekmeceliDolapKur(); KapakliDolapKur(); TelevizyonKur(); SigortaKutusuKur();
            AnahtarKur(); PilKur(); KasikKur();
        }

        /// İçi boş gövde: yanlar, üst, arka, taban (süpürgelik). Ara raflar 'aralar' yüksekliklerinde.
        static void Govde(Transform k, float w, float h, float d, Color renk, params float[] aralar)
        {
            const float t = 0.02f;
            Kutu(k, "YanSol", new Vector3(t, h, d), 0.1f, Kutu3B.Malzeme.Duz, renk, new Vector3(-w / 2 + t / 2, h / 2, 0), true);
            Kutu(k, "YanSag", new Vector3(t, h, d), 0.1f, Kutu3B.Malzeme.Duz, renk, new Vector3(w / 2 - t / 2, h / 2, 0), true);
            Kutu(k, "Ust", new Vector3(w + 0.02f, 0.03f, d + 0.02f), 0.15f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, h - 0.015f, -0.005f), true);
            Kutu(k, "Arka", new Vector3(w, h, t), 0.05f, Kutu3B.Malzeme.Duz, renk * 0.9f, new Vector3(0, h / 2, d / 2 - t / 2), true);
            Kutu(k, "Taban", new Vector3(w, 0.06f, d), 0.05f, Kutu3B.Malzeme.Duz, KoyuAhsap, new Vector3(0, 0.03f, 0), true);
            foreach (var y in aralar)
                Kutu(k, "Ara", new Vector3(w - 2 * t, 0.015f, d - t), 0.1f, Kutu3B.Malzeme.Duz, renk * 0.95f, new Vector3(0, y, 0), true);
        }

        /// Çekmece: ön panel + kulp + içi boş kutu; dokununca öne kayar. y0 = çekmece boşluğunun altı, h = yüksekliği.
        static Acilir Cekmece(Transform k, string kimlik, float w, float d, float y0, float h, Color renk)
        {
            var c = new GameObject("Cekmece_" + kimlik).transform; c.SetParent(k, false);
            var parca = new GameObject("Parca").transform; parca.SetParent(c, false); parca.localPosition = new Vector3(0, y0, 0);
            float iw = w - 0.06f, id = d - 0.07f, ih = Mathf.Min(0.14f, h - 0.04f);
            Kutu(parca, "On", new Vector3(w - 0.03f, h - 0.012f, 0.02f), 0.12f, Kutu3B.Malzeme.Duz, renk, new Vector3(0, h / 2, -d / 2 + 0.01f), true);
            Kutu(parca, "Kulp", new Vector3(0.12f, 0.022f, 0.025f), 0.5f, Kutu3B.Malzeme.Plastik, Kulp, new Vector3(0, h * 0.55f, -d / 2 - 0.012f), false);
            Kutu(parca, "Dip", new Vector3(iw, 0.012f, id), 0.1f, Kutu3B.Malzeme.Duz, CekmeceIc, new Vector3(0, 0.012f, 0.015f), true);
            Kutu(parca, "IcSol", new Vector3(0.012f, ih, id), 0.1f, Kutu3B.Malzeme.Duz, CekmeceIc, new Vector3(-iw / 2, ih / 2 + 0.006f, 0.015f), true);
            Kutu(parca, "IcSag", new Vector3(0.012f, ih, id), 0.1f, Kutu3B.Malzeme.Duz, CekmeceIc, new Vector3(iw / 2, ih / 2 + 0.006f, 0.015f), true);
            Kutu(parca, "IcArka", new Vector3(iw, ih, 0.012f), 0.1f, Kutu3B.Malzeme.Duz, CekmeceIc, new Vector3(0, ih / 2 + 0.006f, 0.015f + id / 2), true);
            // ön panel ve dip katı (kullanıcı 2026-12-13): yoksa sürüklenen eşyanın ışını önden geçer, eşya dolabın içine girer
            foreach (var kb in parca.GetComponentsInChildren<Kutu3B>()) if (kb.name == "On" || kb.name == "Dip") { kb.carpisma = true; kb.Kur(); }
            var a = c.gameObject.AddComponent<Acilir>(); a.kimlik = kimlik; a.tur = Acilir.Tur.Cekmece; a.parca = parca;
            a.acikKayma = new Vector3(0, 0, -Mathf.Min(0.26f, d * 0.65f));
            a.icMerkez = new Vector3(0, ih / 2 + 0.01f, 0.015f); a.icBoyut = new Vector3(iw, ih + 0.06f, id);
            return a;
        }

        /// Anahtar deliği (çekmece ya da sandık önünde): anahtar buraya getirilince oturur, döner, kilit açılır.
        static Kilit KilitTak(GameObject sahip, Transform on, Vector3 yer, string delikKimlik)
        {
            Kutu(on, "KilitPlaka", new Vector3(0.05f, 0.06f, 0.006f), 0.4f, Kutu3B.Malzeme.Plastik, Pirinc, yer + new Vector3(0, 0, -0.003f), false);
            Kutu(on, "KilitDelik", new Vector3(0.008f, 0.022f, 0.004f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.12f, 0.10f, 0.08f), yer + new Vector3(0, -0.004f, -0.007f), false);
            var dy = Ekle<Yuva>(on, "AnahtarDeligi", yer + new Vector3(0, 0, -0.01f));
            dy.kimlik = delikKimlik; dy.duvar = true; dy.kalici = true; dy.yaricap = 0.16f; dy.kabul = new[] { "anahtar" }; dy.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(dy.transform, false); isaret.localPosition = new Vector3(0, 0, -0.01f);
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = new Color(1f, 0.84f, 0.42f);
            isaret.localScale = Vector3.one * 0.3f; dy.isaret = isaret;
            var k = sahip.AddComponent<Kilit>(); k.delik = dy; k.anahtar = "anahtar";
            return k;
        }

        /// Çekmeceli dolap (80 x 78 x 42 cm, 3 çekmece; üstteki kilitli). Çekmeceler: cekmece1 (üst), cekmece2, cekmece3 (alt).
        static void CekmeceliDolapKur()
        {
            const float w = 0.8f, h = 0.78f, d = 0.42f, ara = 0.23f;
            var k = new GameObject("CekmeceliDolap").transform;
            Govde(k, w, h, d, Mobilya, 0.06f + ara, 0.06f + 2 * ara);
            Carpisma(k);
            for (int i = 0; i < 3; i++)
            {
                var a = Cekmece(k, "cekmece" + (3 - i), w - 0.04f, d, 0.06f + i * ara + 0.008f, ara - 0.012f, i % 2 == 0 ? Mobilya * 1.05f : Mobilya);
                if (i == 2) KilitTak(a.gameObject, a.parca, new Vector3(0, ara * 0.25f, -d / 2 - 0.002f), "kilit");
            }
            // üstü: çocuğun yetiştiği yükseklik (alçak yer)
            Kaydet(k, "Mobilya/CekmeceliDolap");
        }

        /// Kapaklı dolap (70 x 95 x 42 cm): menteşeli kapak, içi boş; kapak kapanınca içindekiler "dolapKapali" yayınlar.
        /// Kapakta çocuk kilidi (mandal): çocuk açamaz. Üstü: "dolap" (çocuk uzanınca yetişir).
        static void KapakliDolapKur()
        {
            const float w = 0.7f, h = 0.95f, d = 0.42f;
            var k = new GameObject("KapakliDolap").transform;
            Govde(k, w, h, d, Mobilya);
            Carpisma(k);
            var a = k.gameObject.AddComponent<Acilir>(); a.kimlik = "dolapKapagi"; a.tur = Acilir.Tur.Kapak;
            var mentese = new GameObject("Mentese").transform; mentese.SetParent(k, false); mentese.localPosition = new Vector3(-w / 2 + 0.01f, 0.06f, -d / 2 - 0.012f);
            Kutu(mentese, "Kapak", new Vector3(w - 0.03f, h - 0.09f, 0.022f), 0.1f, Kutu3B.Malzeme.Duz, Mobilya * 1.05f, new Vector3(w / 2 - 0.01f, (h - 0.09f) / 2, 0), true);
            Kutu(mentese, "Pano", new Vector3(w - 0.16f, h - 0.24f, 0.01f), 0.15f, Kutu3B.Malzeme.Duz, Mobilya * 0.92f, new Vector3(w / 2 - 0.01f, (h - 0.09f) / 2, -0.014f), false);
            Kutu(mentese, "Kulp", new Vector3(0.025f, 0.12f, 0.025f), 0.5f, Kutu3B.Malzeme.Plastik, Kulp, new Vector3(w - 0.08f, (h - 0.09f) * 0.55f, -0.024f), false);
            Kutu(mentese, "CocukKilidi", new Vector3(0.05f, 0.03f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.95f, 0.92f), new Vector3(w - 0.08f, (h - 0.09f) * 0.75f, -0.022f), false);
            foreach (var c in mentese.GetComponentsInChildren<Kutu3B>()) if (c.name == "Kapak") { c.carpisma = true; c.Kur(); }
            a.parca = mentese; a.acikDonus = new Vector3(0, 110f, 0);
            a.icMerkez = new Vector3(0, h / 2, 0); a.icBoyut = new Vector3(w - 0.06f, h, d - 0.04f); // tabandan tavana: tabanda duran eşya da içeride
            a.kapaliYer = "dolapKapali";
            var ic = Ekle<Yuva>(k, "IcYeri", new Vector3(0, 0.06f, -0.02f)); ic.kimlik = "dolapIci"; ic.serbest = true; ic.alan = new Vector2(0.28f, 0.17f);
            a.icYuva = ic;
            var ust = Ekle<Yuva>(k, "UstYeri", new Vector3(0, h, 0)); ust.kimlik = "dolap"; ust.serbest = true; ust.alan = new Vector2(0.33f, 0.19f);
            Kaydet(k, "Mobilya/KapakliDolap");
        }

        /// Televizyon sehpası (90 x 45 x 42 cm, tek çekmece: "tvCekmece") + üstünde tüplü televizyon (ekran renkleri kumandayla döner).
        static void TelevizyonKur()
        {
            const float w = 0.9f, h = 0.45f, d = 0.42f;
            var k = new GameObject("Televizyon").transform;
            Govde(k, w, h, d, KoyuAhsap * 1.15f);
            Carpisma(k);
            Cekmece(k, "tvCekmece", w - 0.04f, d, 0.068f, h - 0.1f, KoyuAhsap * 1.25f);
            var tv = new GameObject("Tv").transform; tv.SetParent(k, false); tv.localPosition = new Vector3(0, h, 0.02f);
            Color kasa = new(0.30f, 0.27f, 0.25f);
            Kutu(tv, "Kasa", new Vector3(0.56f, 0.42f, 0.34f), 0.12f, Kutu3B.Malzeme.Plastik, kasa, new Vector3(0, 0.21f, 0.02f), true);
            Kutu(tv, "Cerceve", new Vector3(0.48f, 0.34f, 0.02f), 0.15f, Kutu3B.Malzeme.Plastik, kasa * 0.6f, new Vector3(-0.03f, 0.22f, -0.15f), false);
            var ekran = Kutu(tv, "Ekran", new Vector3(0.42f, 0.29f, 0.012f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.08f, 0.09f, 0.10f), new Vector3(-0.03f, 0.22f, -0.158f), false);
            Kutu(tv, "Dugme1", new Vector3(0.03f, 0.03f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.75f, 0.72f, 0.66f), new Vector3(0.235f, 0.28f, -0.155f), false);
            Kutu(tv, "Dugme2", new Vector3(0.03f, 0.03f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.75f, 0.72f, 0.66f), new Vector3(0.235f, 0.22f, -0.155f), false);
            for (int i = 0; i < 2; i++)
            {
                var an = Kutu(tv, "Anten" + i, new Vector3(0.008f, 0.32f, 0.008f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.7f, 0.7f, 0.72f), new Vector3(0, 0.42f, 0.06f), false).transform;
                an.localEulerAngles = new Vector3(0, 0, i == 0 ? 28 : -28); an.localPosition += an.up * 0.16f;
            }
            foreach (var c in tv.GetComponentsInChildren<Kutu3B>()) if (c.name == "Kasa") { c.carpisma = true; c.Kur(); }
            var t = k.gameObject.AddComponent<Televizyon>(); t.kimlik = "tv"; t.ekran = ekran;
            Kaydet(k, "Mobilya/Televizyon");
        }

        /// Sigorta kutusu (30 x 40 x 10 cm, duvarda): kapağına dokununca açılır, kamera yakınlaşır; içindeki ana şaltere dokununca
        /// elektrik kesilir (ters köşe çözüm; ev kararır). Kök kutunun ortası, arkası +z (duvar).
        static void SigortaKutusuKur()
        {
            const float w = 0.3f, h = 0.4f, d = 0.1f;
            Color metal = new(0.82f, 0.80f, 0.74f);
            var k = new GameObject("SigortaKutusu").transform;
            Kutu(k, "Arka", new Vector3(w, h, 0.01f), 0.1f, Kutu3B.Malzeme.Plastik, metal * 0.9f, new Vector3(0, 0, d / 2 - 0.005f), false);
            Kutu(k, "Ust", new Vector3(w, 0.01f, d), 0.1f, Kutu3B.Malzeme.Plastik, metal, new Vector3(0, h / 2, 0), false);
            Kutu(k, "Alt", new Vector3(w, 0.01f, d), 0.1f, Kutu3B.Malzeme.Plastik, metal, new Vector3(0, -h / 2, 0), false);
            Kutu(k, "Sol", new Vector3(0.01f, h, d), 0.1f, Kutu3B.Malzeme.Plastik, metal, new Vector3(-w / 2, 0, 0), false);
            Kutu(k, "Sag", new Vector3(0.01f, h, d), 0.1f, Kutu3B.Malzeme.Plastik, metal, new Vector3(w / 2, 0, 0), false);
            // içerik: üç küçük sigorta (süs) + büyük ana şalter
            for (int i = 0; i < 3; i++)
            {
                Kutu(k, "Sigorta" + i, new Vector3(0.05f, 0.08f, 0.05f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.94f, 0.90f), new Vector3(-0.08f + i * 0.06f, 0.1f, 0.02f), false);
                Kutu(k, "SigortaKol" + i, new Vector3(0.016f, 0.03f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.25f, 0.25f, 0.27f), new Vector3(-0.08f + i * 0.06f, 0.115f, -0.012f), false);
            }
            var salter = new GameObject("AnaSalter").transform; salter.SetParent(k, false); salter.localPosition = new Vector3(0, -0.07f, 0.01f);
            Kutu(salter, "Govde", new Vector3(0.12f, 0.14f, 0.06f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.94f, 0.90f), Vector3.zero, false);
            var acikG = new GameObject("Yukari").transform; acikG.SetParent(salter, false);
            Kutu(acikG, "Kol", new Vector3(0.05f, 0.07f, 0.04f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.85f, 0.25f, 0.20f), new Vector3(0, 0.03f, -0.045f), false);
            var kapaliG = new GameObject("Asagi").transform; kapaliG.SetParent(salter, false);
            Kutu(kapaliG, "Kol", new Vector3(0.05f, 0.07f, 0.04f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.85f, 0.25f, 0.20f), new Vector3(0, -0.03f, -0.045f), false);
            var sc = salter.gameObject.AddComponent<BoxCollider>(); sc.size = new Vector3(0.14f, 0.18f, 0.12f); sc.center = new Vector3(0, 0, -0.03f);
            var de = salter.gameObject.AddComponent<DokunEsya>(); de.kimlik = "salter"; de.acik = true; de.acikGorunum = acikG.gameObject; de.kapaliGorunum = kapaliG.gameObject;
            // kapak: sol kenardaki menteşeden dışa açılır; üstünde sarı yıldırım levhası
            var mentese = new GameObject("Mentese").transform; mentese.SetParent(k, false); mentese.localPosition = new Vector3(-w / 2, 0, -d / 2 - 0.006f);
            Kutu(mentese, "Kapak", new Vector3(w + 0.01f, h + 0.01f, 0.012f), 0.1f, Kutu3B.Malzeme.Plastik, metal, new Vector3(w / 2, 0, 0), false);
            var levha = Kutu(mentese, "Levha", new Vector3(0.07f, 0.07f, 0.004f), 0.1f, Kutu3B.Malzeme.Plastik, new Color(0.98f, 0.80f, 0.25f), new Vector3(w / 2, 0.06f, -0.008f), false).transform;
            levha.localEulerAngles = new Vector3(0, 0, 45);
            Kutu(mentese, "Simsek", new Vector3(0.012f, 0.05f, 0.003f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.15f, 0.12f, 0.10f), new Vector3(w / 2, 0.06f, -0.011f), false).transform.localEulerAngles = new Vector3(0, 0, -20);
            Kutu(mentese, "Mandal", new Vector3(0.02f, 0.05f, 0.015f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.35f, 0.35f, 0.37f), new Vector3(w - 0.02f, 0, -0.01f), false);
            var kc = mentese.gameObject.AddComponent<BoxCollider>(); kc.size = new Vector3(w + 0.02f, h + 0.02f, 0.03f); kc.center = new Vector3(w / 2, 0, 0);
            var a = k.gameObject.AddComponent<Acilir>(); a.kimlik = "sigortaKutusu"; a.tur = Acilir.Tur.Kapak; a.parca = mentese;
            a.acikDonus = new Vector3(0, 115f, 0); a.icBoyut = Vector3.zero;
            k.gameObject.AddComponent<Yakindan>().zoom = 2f;
            Kaydet(k, "Esya/SigortaKutusu");
        }

        const float EnKucukYuz = 0.11f, EnKucukTutma = 0.13f;

        /// Küçük sürüklenebilir eşya: kök kutu çarpıştırıcı + tutma küresi + gövde.
        static SurukleEsya KucukEsya(Transform k, string kimlik, Vector3 merkez, Vector3 boyut, float tutma, float kutle, PhysicsMaterial fizik, Color parca)
        {
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = merkez; col.size = boyut; col.sharedMaterial = fizik;
            var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = merkez; tut.radius = tutma;
            Govde(k, kutle);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = kimlik; s.yaricap = Mathf.Max(boyut.x, boyut.z) * 0.5f; s.boy = boyut.y;
            s.izBoyu = Mathf.Max(boyut.x, boyut.z) * 1.2f; s.kaldirma = 0.05f; s.parcaRengi = parca;
            // telefonda okunurluk (kullanıcı kuralı 2026-12-13: paspas altındaki üfleme çubuğu gibi küçük eşyalar görünmüyor,
            // tutulamıyordu): görünen yüzü ~11 cm'den küçük eşya en çok 1,5 kat büyütülür; tutma küresi en az 13 cm
            var b = new[] { boyut.x, boyut.y, boyut.z }; System.Array.Sort(b);
            float yuz = Mathf.Sqrt(b[1] * b[2]);
            if (yuz < EnKucukYuz) k.localScale = Vector3.one * Mathf.Min(1.5f, EnKucukYuz / yuz);
            tut.radius = Mathf.Max(tutma, EnKucukTutma / k.localScale.x);
            return s;
        }

        /// Pirinç anahtar (büyük boy: 15 cm). Uzun ekseni +z (dişler önde).
        static void AnahtarKur()
        {
            var k = new GameObject("Anahtar").transform;
            Kutu(k, "Bas", new Vector3(0.045f, 0.008f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0, 0.004f, -0.045f), false);
            Kutu(k, "Delik", new Vector3(0.016f, 0.01f, 0.014f), 0.5f, Kutu3B.Malzeme.Duz, Pirinc * 0.55f, new Vector3(0, 0.004f, -0.05f), false);
            Kutu(k, "Sap", new Vector3(0.01f, 0.008f, 0.07f), 0.3f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0, 0.004f, 0.01f), false);
            Kutu(k, "Dis1", new Vector3(0.014f, 0.008f, 0.008f), 0.3f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0.01f, 0.004f, 0.03f), false);
            Kutu(k, "Dis2", new Vector3(0.01f, 0.008f, 0.008f), 0.3f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0.008f, 0.004f, 0.042f), false);
            var s = KucukEsya(k, "anahtar", new Vector3(0, 0.005f, -0.005f), new Vector3(0.045f, 0.012f, 0.11f), 0.09f, 0.06f, FizikMalzemesi("Metal", 0.2f, 0.5f), Pirinc);
            Buyut(k, 1.4f, 0.08f);
            Kaydet(k, "Esya/Anahtar");
        }

        /// Kalem pil (büyük boy: 8 cm). Kumandanın pil yerine bırakılınca içine girer.
        static void PilKur()
        {
            var k = new GameObject("Pil").transform;
            Kutu(k, "Govde", new Vector3(0.022f, 0.022f, 0.06f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.85f, 0.50f, 0.20f), new Vector3(0, 0.011f, 0.005f), false);
            Kutu(k, "Alt", new Vector3(0.0225f, 0.0225f, 0.018f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.15f, 0.14f, 0.14f), new Vector3(0, 0.011f, -0.032f), false);
            Kutu(k, "Uc", new Vector3(0.008f, 0.008f, 0.006f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.78f, 0.78f, 0.80f), new Vector3(0, 0.011f, 0.038f), false);
            KucukEsya(k, "pil", new Vector3(0, 0.011f, 0), new Vector3(0.022f, 0.022f, 0.08f), 0.08f, 0.04f, FizikMalzemesi("Plastik", 0.35f, 0.5f), new Color(0.85f, 0.50f, 0.20f));
            Buyut(k, 1.4f, 0.05f);
            Kaydet(k, "Esya/Pil");
        }

        /// Plastik çocuk kaşığı (büyük boy: 17 cm, yeşil): takas eşyası — çocuk çatalı bırakıp kaşıkla oynar (kaşık prize girmez).
        static void KasikKur()
        {
            var k = new GameObject("Kasik").transform;
            Color renk = new(0.40f, 0.72f, 0.48f);
            Kutu(k, "Sap", new Vector3(0.018f, 0.01f, 0.09f), 0.45f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0.006f, -0.025f), false);
            Kutu(k, "Agiz", new Vector3(0.04f, 0.016f, 0.05f), 0.5f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0.009f, 0.045f), false);
            KucukEsya(k, "kasik", new Vector3(0, 0.009f, 0.005f), new Vector3(0.04f, 0.018f, 0.13f), 0.09f, 0.05f, FizikMalzemesi("Plastik", 0.35f, 0.5f), renk);
            Buyut(k, 1.3f, 0.06f);
            Kaydet(k, "Esya/Kasik");
        }
    }
}
