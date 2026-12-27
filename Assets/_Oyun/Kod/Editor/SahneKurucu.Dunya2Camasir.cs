using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// Seviye 44 çamaşır odası (kullanıcı kararı 2026-12-27): köpük taşıran çamaşır makinesi (duvar vanası + hortum), yerdeki köpük
    /// gölü ve gizli çözüm köpük balonu asası.
    public static partial class SahneKurucu
    {
        /// Köpük taşıran çamaşır makinesi (Seviye 21 makinesinin modeli; kapağı ve paneli dokunulmaz): kök yerde, önü -z, arkası duvara
        /// dayalı (yerel z +0,30 duvar yüzü). Solunda duvar vanası (kimlik "vana", kolu keçe pencerede çevrilir), vananın altından inen
        /// hortum makinenin sol yanına girer. Çalışırken "Makine" grubu titrer, kapaktan "Tasma" köpüğü taşar (KopukMakinesi).
        static void D2KopukMakinesi()
        {
            var k = YpKok("D2_KopukMakinesi"); int kat = k.gameObject.layer;
            Color beyaz = new(0.95f, 0.95f, 0.94f), krom = new(0.78f, 0.8f, 0.83f), gri = new(0.6f, 0.62f, 0.66f), kopuk = new(0.97f, 0.97f, 0.95f);
            var mak = Bos("Makine", k, Vector3.zero, kat);
            ModelEkle(mak, "CamasirMakinesi", Vector3.zero, 0f, 1f, MP("Govde", beyaz), MP("Ayak", new Color(0.25f, 0.25f, 0.27f)), MP("Servis", new Color(0.88f, 0.88f, 0.87f)),
                MP("Lastik", new Color(0.3f, 0.31f, 0.33f)), MP("Krom", krom), MP("Panel", new Color(0.82f, 0.84f, 0.86f)), MP("Cekmece", new Color(0.92f, 0.92f, 0.91f)),
                MP("CekmeceKulp", gri), MP("Dugme", gri), MP("Ekran", new Color(0.15f, 0.28f, 0.3f)), MP("EkranYazi", new Color(0.5f, 0.95f, 0.75f)),
                MP("Isik", new Color(0.4f, 0.85f, 0.4f)), MP("KadranTaban", new Color(0.7f, 0.72f, 0.75f)), MP("Cizgi", new Color(0.35f, 0.36f, 0.4f)));
            ModelEkle(mak, "MakineTambur", new Vector3(0, 0.38f, 0), 0f, 1f, MP("Tambur", new Color(0.72f, 0.74f, 0.77f)), MP("Kanat", new Color(0.82f, 0.84f, 0.86f)),
                MD("Delik", new Color(0.35f, 0.36f, 0.4f)), MD("Camasir1", kopuk), MD("Camasir2", kopuk), MD("Corap", new Color(0.95f, 0.95f, 0.93f)));
            ModelEkle(Bos("Panel", mak, new Vector3(0.16f, 0.75f, -0.303f), kat), "MakineKadran", Vector3.zero, 0f, 1f, MP("Kadran", gri), MP("Tutamak", new Color(0.72f, 0.74f, 0.77f)), MP("Ibre", YpKirmizi));
            var kapak = ModelEkle(Bos("Kapak", mak, new Vector3(-0.19f, 0.38f, -0.30f), kat), "MakineKapagi", Vector3.zero, 0f, 1f, MP("Cerceve", beyaz), MP("Krom", krom), MP("Cam", new Color(0.7f, 0.85f, 0.95f, 0.3f)), MP("Kulp", gri), MP("Mentese", gri));
            var cam = kapak != null ? kapak.Find("Cam") : null; var ay = ArayuzAyarlari.Ornek;
            if (cam != null && ay != null && ay.plastikSaydam != null) { var r = cam.GetComponent<MeshRenderer>(); r.sharedMaterial = ay.plastikSaydam; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
            // kapaktan taşan köpük: camın önünde kabaran topak, kapağın alt dudağından öne süzülüp yerde yığılan köpük
            var tasma = Bos("Tasma", mak, new Vector3(0, 0.2f, -0.33f), kat);
            var top = new[] { new Vector4(0f, 0.15f, 0.005f, 0.085f), new Vector4(-0.075f, 0.07f, -0.01f, 0.065f), new Vector4(0.07f, 0.06f, -0.01f, 0.06f), new Vector4(0f, 0.025f, -0.02f, 0.07f),
                new Vector4(-0.025f, -0.05f, -0.025f, 0.055f), new Vector4(0.03f, -0.11f, -0.03f, 0.05f), new Vector4(-0.01f, -0.16f, -0.045f, 0.055f), new Vector4(0f, -0.19f, -0.08f, 0.08f), new Vector4(0.085f, -0.19f, -0.06f, 0.06f), new Vector4(-0.09f, -0.195f, -0.07f, 0.055f) };
            for (int i = 0; i < top.Length; i++)
            {
                var b = KureDilimi(tasma, "Kopuk" + i, top[i].w, 0f, 360f, kopuk * (0.98f + 0.02f * (i % 2)), new Vector3(top[i].x, top[i].y, top[i].z), false);
                b.transform.localScale = i == 0 ? new Vector3(1f, 0.85f, 0.5f) : i >= 7 ? new Vector3(1f, 0.6f, 1f) : Vector3.one * 0.95f;
            }
            // duvar vanası (küresel vana, kırmızı kol; kol dik = açık, yatay = kapalı): borusu üstten duvara girer, alttaki rakora hortum bağlı
            var vana = Bos("Vana", k, new Vector3(-0.45f, 0.5f, 0.30f), kat); vana.localScale = Vector3.one * 1.25f;
            Color pirinc = new(0.86f, 0.80f, 0.40f), kol = BhcKolRengi;
            ModelEkle(vana, "VanaGovde", Vector3.zero, 0f, 1f, MP("Boru", pirinc), MP("Kelepce", MtfMetal), MP("Govde", MtfMetal), MP("Somun", MtfMetal), MP("Mil", MtfMetal));
            var acik = Bos("Acik", vana, Vector3.zero, kat); ModelEkle(acik, "VanaKol", new Vector3(0, 0, -0.073f), 0f, 1f, MP("Gobek", kol), MP("Kol", kol));
            var kapali = Bos("Kapali", vana, Vector3.zero, kat);
            var kd = Bos("KolYatay", kapali, new Vector3(0, 0, -0.073f), kat); kd.localEulerAngles = new Vector3(0, 0, -90f);
            ModelEkle(kd, "VanaKol", Vector3.zero, 0f, 1f, MP("Gobek", kol), MP("Kol", kol));
            Kutu(vana, "UstBoru", new Vector3(0.029f, 0.07f, 0.029f), 0.5f, Kutu3B.Malzeme.Plastik, pirinc, new Vector3(0, 0.23f, -0.02f), false);
            Kutu(vana, "Dirsek", new Vector3(0.03f, 0.03f, 0.045f), 0.5f, Kutu3B.Malzeme.Plastik, pirinc, new Vector3(0, 0.262f, -0.004f), false);
            Halka(vana, "Rozet", 0.022f, 0.006f, 360f, MtfMetal, new Vector3(0, 0.262f, 0.004f), Vector3.zero);
            Kutu(vana, "Rakor", new Vector3(0.036f, 0.03f, 0.036f), 0.35f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(0, -0.3f, -0.02f), false);
            var vc = vana.gameObject.AddComponent<BoxCollider>(); vc.center = new Vector3(0, 0.0f, -0.05f); vc.size = new Vector3(0.18f, 0.24f, 0.12f); // telefonda dokunulur boy
            var d = vana.gameObject.AddComponent<DokunEsya>(); d.kimlik = "vana"; d.acik = true; d.tekSefer = true; d.kolluVana = true;
            d.acikGorunum = acik.gameObject; d.kapaliGorunum = kapali.gameObject;
            // hortum: vananın altındaki rakordan yere sarkar, makinenin sol yanındaki girişe bağlanır
            BhcHortum(k, new[] { new Vector3(-0.45f, 0.11f, 0.275f), new Vector3(-0.45f, 0.05f, 0.22f), new Vector3(-0.42f, 0.04f, 0.1f), new Vector3(-0.36f, 0.1f, 0.02f), new Vector3(-0.312f, 0.22f, 0f) },
                0.022f, new Color(0.62f, 0.66f, 0.72f));
            Kutu(k, "HortumGirisi", new Vector3(0.022f, 0.04f, 0.04f), 0.35f, Kutu3B.Malzeme.Plastik, MtfMetal, new Vector3(-0.305f, 0.22f, 0f), false);
            var bc = k.gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0, 0.42f, 0f); bc.size = new Vector3(0.6f, 0.84f, 0.58f);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "camasirMakinesi";
            var m = k.gameObject.AddComponent<KopukMakinesi>(); m.makine = mak; m.tasma = tasma; m.vana = d;
            D23Kaydet(k, "Esya/D2_KopukMakinesi");
        }

        /// Yerdeki köpük gölü (yaklaşık 90 cm, yassı kabarık köpük topakları; disk değil, düzensiz kümeler): kimlik "kopukGolu",
        /// çocuğun hedefi. Saç kurutma makinesinin hava hedefi (AkisHedefi); makine çalışırken büyür (KopukGolu).
        static void D2KopukGolu()
        {
            var k = YpKok("D2_KopukGolu");
            var gol = Bos("Gol", k, Vector3.zero, k.gameObject.layer);
            Color kopuk = new(0.97f, 0.97f, 0.95f);
            var rs = new System.Random(44); float R(float a, float b) => a + (float)rs.NextDouble() * (b - a);
            int n = 0;
            void Top(float x, float z, float r, float yass)
            {
                var b = KureDilimi(gol, "Kopuk" + n, r, 0f, 360f, kopuk * (0.97f + 0.03f * (n % 2)), new Vector3(x, 0.004f, z), false);
                b.transform.localScale = new Vector3(1f, yass, 1f); n++;
            }
            // iç içe binen kabarık topaklar: ortada tepecik, kenara doğru alçalan, düzensiz kenarlı tek köpük kütlesi
            Top(0f, 0f, 0.16f, 0.62f);
            for (int i = 0; i < 7; i++) { float a = (i * 51.4f + R(-12f, 12f)) * Mathf.Deg2Rad, u = R(0.13f, 0.19f); Top(Mathf.Cos(a) * u, Mathf.Sin(a) * u * 0.85f, R(0.11f, 0.13f), R(0.55f, 0.68f)); }
            for (int i = 0; i < 11; i++) { float a = (i * 32.7f + 15f + R(-10f, 10f)) * Mathf.Deg2Rad, u = R(0.26f, 0.32f); Top(Mathf.Cos(a) * u, Mathf.Sin(a) * u * 0.8f, R(0.075f, 0.1f), R(0.5f, 0.62f)); }
            for (int i = 0; i < 5; i++) { float a = (i * 72f + 40f + R(-15f, 15f)) * Mathf.Deg2Rad, u = R(0.36f, 0.4f); Top(Mathf.Cos(a) * u, Mathf.Sin(a) * u * 0.78f, R(0.045f, 0.06f), R(0.5f, 0.6f)); }
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "kopukGolu";
            var h = k.gameObject.AddComponent<AkisHedefi>(); h.hava = true; h.su = false; h.sure = 1.2f; h.yaricap = 0.45f; h.olayEsya = "kopukGolu"; h.olayYer = "ufuruldu";
            k.gameObject.AddComponent<KopukGolu>().gol = gol;
            D23Kaydet(k, "Esya/D2_KopukGolu");
        }

        /// Köpük balonu asası (Seviye 44 gizli çözümü): Seviye 6/31 baloncuk halkasının görünümü (etiketli şişe, vidalı kapak, çubuk,
        /// kalın halka) ama hava hedefi değil; çocuğa verilince çocuk balon üfler (BaloncukAsasi). Kimlik "baloncukAsasi".
        static void D2BaloncukAsasi()
        {
            var k = YpKok("D2_BaloncukAsasi");
            Color sise = new(0.60f, 0.82f, 0.95f), pembe = new(0.90f, 0.42f, 0.50f);
            B1Canak(k, "Sise", new[] { new Vector2(0f, 0f), new Vector2(0.048f, 0f), new Vector2(0.052f, 0.01f), new Vector2(0.052f, 0.11f), new Vector2(0.044f, 0.13f), new Vector2(0.026f, 0.142f), new Vector2(0f, 0.142f) }, sise, Vector3.zero, 24);
            B1Canak(k, "Etiket", new[] { new Vector2(0f, 0.04f), new Vector2(0.0535f, 0.04f), new Vector2(0.0535f, 0.095f), new Vector2(0f, 0.095f) }, new Color(0.98f, 0.85f, 0.40f), Vector3.zero, 24);
            Kutu(k, "EtiketYildiz", new Vector3(0.025f, 0.025f, 0.006f), 0.5f, KM.Plastik, pembe, new Vector3(0, 0.068f, -0.054f));
            B1Canak(k, "Kapak", new[] { new Vector2(0f, 0.138f), new Vector2(0.031f, 0.138f), new Vector2(0.031f, 0.168f), new Vector2(0.026f, 0.172f), new Vector2(0f, 0.172f) }, pembe, Vector3.zero, 20);
            for (int i = 0; i < 8; i++) { float a = i * 45f * Mathf.Deg2Rad; Kutu(k, "KapakDis", new Vector3(0.004f, 0.026f, 0.004f), 0.4f, KM.Plastik, new Color(0.80f, 0.36f, 0.44f), new Vector3(Mathf.Sin(a) * 0.031f, 0.153f, Mathf.Cos(a) * 0.031f)); }
            B1Cubuk(k, "Cubuk", new Vector3(0, 0.17f, 0), new Vector3(0, 0.335f, 0), 0.01f, YpTuruncu);
            var halka = Halka(k, "Halka", 0.085f, 0.011f, 360f, YpTuruncu, new Vector3(0, 0.43f, 0), Vector3.zero, true);
            Kutu(k, "HalkaBaglanti", new Vector3(0.022f, 0.02f, 0.022f), 0.5f, KM.Plastik, YpTuruncu * 0.92f, new Vector3(0, 0.343f, 0));
            KucukEsya(k, "baloncukAsasi", new Vector3(0, 0.09f, 0), new Vector3(0.105f, 0.18f, 0.105f), 0.16f, 0.3f, FizikMalzemesi("Plastik", 0.35f, 0.5f), YpTuruncu);
            foreach (var sc in k.GetComponents<SphereCollider>()) if (sc.isTrigger) { sc.center = new Vector3(0, 0.26f, 0); sc.radius = 0.2f; }
            k.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
            k.gameObject.AddComponent<BaloncukAsasi>().halka = halka.transform;
            D23Kaydet(k, "Esya/D2_BaloncukAsasi");
        }
    }
}
