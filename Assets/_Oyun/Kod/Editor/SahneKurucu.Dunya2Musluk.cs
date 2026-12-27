using UnityEngine;

namespace Yaramaz.Editor
{
    /// Seviye 44 (kullanıcı kararı 2026-12-27, seçenek a): görünür duvar musluğu + altında köpüklü leğen. Musluktan leğene su akar,
    /// köpük kabarır (AkanMusluk); musluğa dokununca vana kolu penceresi açılır, kapanınca su ve kabarma durur.
    public static partial class SahneKurucu
    {
        /// Duvar musluğu (bahçe musluğu modeli, krom; üstünde kırmızı çark): kök duvar yüzünde, önü -z. Kimlik "musluk", açık başlar;
        /// dokununca vana kolu penceresi (kolluVana). Ağızdan aşağı inen su şeridi "Akis" (AkanMusluk boyunu kaba göre ayarlar).
        static void D2DuvarMuslugu()
        {
            var k = YpKok("D2_DuvarMuslugu"); int kat = k.gameObject.layer;
            ModelEkle(k, "Musluk", Vector3.zero, 0f, 1f, MP("Rozet", BnyMetal * 0.95f), MP("Boru", BnyMetal), MP("Govde", BnyMetal), MP("Agiz", BnyMetal), MP("Dis", BnyMetal * 0.85f), MP("Mil", BnyMetal * 0.8f));
            // çark: bahçe musluğu kolunun görünümü, milin üstünde yatay (kendi ekseni yukarı)
            var cark = Bos("Cark", k, new Vector3(0, 0.115f, -0.12f), kat);
            Halka(cark, "Halka", 0.05f, 0.009f, 360f, BhcKolRengi, new Vector3(0, 0.011f, 0), new Vector3(90, 0, 0), true);
            for (int i = 0; i < 12; i++) { float a = i * 30f * Mathf.Deg2Rad; Kutu(cark, "Tirtik", new Vector3(0.012f, 0.02f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, BhcKolRengi * 0.9f, new Vector3(Mathf.Cos(a) * 0.055f, 0.011f, Mathf.Sin(a) * 0.055f)); }
            for (int i = 0; i < 4; i++) { var kol = Kutu(cark, "Kol" + i, new Vector3(0.1f, 0.01f, 0.012f), 0.45f, Kutu3B.Malzeme.Plastik, BhcKolRengi, new Vector3(0, 0.011f, 0), false); kol.transform.localEulerAngles = new Vector3(0, 45f + i * 90f, 0); }
            Kutu(cark, "Gobek", new Vector3(0.032f, 0.026f, 0.032f), 0.5f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, 0.013f, 0), false);
            Kutu(cark, "Somun", new Vector3(0.016f, 0.008f, 0.016f), 0.3f, Kutu3B.Malzeme.Plastik, BnyMetal * 0.8f, new Vector3(0, 0.028f, 0), false);
            Kutu(cark, "Sap", new Vector3(0.016f, 0.024f, 0.016f), 0.25f, Kutu3B.Malzeme.Plastik, BnyMetal, new Vector3(0, -0.012f, 0), false);
            // ağız ve su şeridi (kök ağızda, şerit yerel y 0..-1; boy AkanMusluk'ta)
            var agiz = Bos("Agiz", k, new Vector3(0, -0.125f, -0.13f), kat);
            var akis = Bos("Akis", k, agiz.localPosition, kat);
            BhcSaydam(akis, "SuSeridi", new Vector3(0.028f, 1f, 0.028f), new Color(0.62f, 0.82f, 0.95f, 0.78f), new Vector3(0, -0.5f, 0));
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.03f, -0.09f); c.size = new Vector3(0.17f, 0.32f, 0.2f); // telefonda dokunulur boy
            var d = k.gameObject.AddComponent<DokunEsya>(); d.kimlik = "musluk"; d.acik = true; d.tekSefer = true; d.kolluVana = true;
            var m = k.gameObject.AddComponent<AkanMusluk>(); m.agiz = agiz; m.akis = akis; m.cark = cark;
            D23Kaydet(k, "Esya/D2_DuvarMuslugu");
        }

        /// Köpüklü çinko leğen (47 cm çap, 16 cm): içinde sabunlu su ("Su", 11 cm'de) ve üstünde köpük tepeciği ("Kopuk", top top
        /// kabarcıklar; AkanMusluk kabartır). Yerinde sabit; kimlik "legen" (çocuğun hedefi).
        static void D2KopukluLegen()
        {
            var k = YpKok("D2_KopukluLegen");
            Color cinko = new(0.63f, 0.68f, 0.69f), su = new(0.60f, 0.78f, 0.88f), kopuk = new(0.97f, 0.97f, 0.95f);
            BhcCanak(k, "Govde", new[] { new Vector2(0, 0), new Vector2(0.16f, 0), new Vector2(0.166f, 0.006f), new Vector2(0.226f, 0.14f), new Vector2(0.236f, 0.146f),
                new Vector2(0.236f, 0.154f), new Vector2(0.226f, 0.157f), new Vector2(0.216f, 0.15f), new Vector2(0.156f, 0.022f), new Vector2(0, 0.022f) }, cinko, Vector3.zero);
            Halka(k, "Kenar", 0.232f, 0.007f, 360f, cinko * 1.06f, new Vector3(0, 0.153f, 0), new Vector3(90, 0, 0), true);
            Halka(k, "Serit", 0.2f, 0.004f, 360f, cinko * 0.9f, new Vector3(0, 0.08f, 0), new Vector3(90, 0, 0));
            // su yüzeyi: iç duvarın 11 cm'deki yarıçapını dolduran hafif kubbeli yüzey
            BhcCanak(k, "Su", new[] { new Vector2(0, -0.006f), new Vector2(0.196f, -0.006f), new Vector2(0.198f, 0.002f), new Vector2(0.1f, 0.006f), new Vector2(0, 0.007f) }, su, new Vector3(0, 0.11f, 0), false);
            // köpük: farklı boyda kabarcık topları, ortada tepecik
            var kp = Bos("Kopuk", k, new Vector3(0, 0.112f, 0), k.gameObject.layer);
            var yer = new[] { new Vector4(0f, 0.02f, 0f, 0.075f), new Vector4(0.08f, 0.005f, 0.03f, 0.055f), new Vector4(-0.07f, 0.004f, 0.05f, 0.06f), new Vector4(0.02f, 0.004f, -0.09f, 0.05f),
                new Vector4(-0.09f, 0f, -0.05f, 0.045f), new Vector4(0.11f, 0f, -0.06f, 0.04f), new Vector4(-0.02f, 0f, 0.12f, 0.04f), new Vector4(0.13f, 0f, 0.07f, 0.03f), new Vector4(-0.13f, 0f, 0.02f, 0.035f) };
            for (int i = 0; i < yer.Length; i++)
            {
                var b = KureDilimi(kp, "Kabarcik" + i, yer[i].w, 0f, 360f, kopuk * (0.97f + 0.03f * (i % 2)), new Vector3(yer[i].x, yer[i].y, yer[i].z), false);
                b.transform.localScale = new Vector3(1f, 0.72f, 1f);
            }
            var c = k.gameObject.AddComponent<BoxCollider>(); c.center = new Vector3(0, 0.08f, 0); c.size = new Vector3(0.47f, 0.16f, 0.47f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "legen";
            D23Kaydet(k, "Esya/D2_KopukluLegen");
        }
    }
}
