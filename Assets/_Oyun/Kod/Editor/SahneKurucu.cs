using System.IO;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.TextCore.LowLevel;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Deneme sahnesini baştan kurar: yazı tipleri, malzemeler, arayüz ayarları, oda, kameralar ve üç ekran.
    /// Menü: Yaramaz → Sahneyi Kur. Tekrar çalıştırılabilir (sahneyi yeniden üretir).
    /// </summary>
    public static class SahneKurucu
    {
        const string Kok = "Assets/_Oyun";
        const string SahneYolu = Kok + "/Sahneler/Oyun.unity";
        const string EvSahneYolu = Kok + "/Sahneler/Oyun_EvKamerasi.unity";

        /// Maket: odaya dışarıdan, yukarıdan, perspektifsiz (kesit oda). EvKamerasi: tavan köşesinde perspektif ev kamerası.
        public enum Kip { Maket, EvKamerasi }

        [MenuItem("Yaramaz/1 · Hazırlık (TMP, yazı tipi, malzeme)")]
        public static void Hazirlik()
        {
            if (AssetDatabase.FindAssets("t:TMP_Settings").Length == 0)
            {
                AssetDatabase.ImportPackage("Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage", false);
                Debug.Log("[Kurucu] TMP Essentials içe aktarıldı.");
            }
            Klasor(Kok + "/Malzemeler"); Klasor(Kok + "/Resources"); Klasor(Kok + "/Sahneler");

            var ay = AssetDatabase.LoadAssetAtPath<ArayuzAyarlari>(Kok + "/Resources/ArayuzAyarlari.asset");
            if (ay == null) { ay = ScriptableObject.CreateInstance<ArayuzAyarlari>(); AssetDatabase.CreateAsset(ay, Kok + "/Resources/ArayuzAyarlari.asset"); }
            else EditorJsonUtility.FromJsonOverwrite(EditorJsonUtility.ToJson(ScriptableObject.CreateInstance<ArayuzAyarlari>()), ay); // palet hep koddaki değerler
            ay.plastik = Lit("Plastik", Color.white, 0.78f, 0f);
            ay.ahsap = Lit("Ahsap", Color.white, 0.35f, 0f);
            ay.duzRenk = Lit("Mat", Color.white, 0.2f, 0f);
            ay.plastikSaydam = SaydamEs("PlastikSaydam", ay.plastik);
            ay.ahsapSaydam = SaydamEs("AhsapSaydam", ay.ahsap);
            ay.duzSaydam = SaydamEs("MatSaydam", ay.duzRenk);
            ay.baslikYazi = YaziTipi("Baloo2-ExtraBold", "Baloo");          // Lilita One'da Ğ İ Ş yok
            ay.govdeYazi = YaziTipi("Baloo2-SemiBold", "BalooOrta");
            EditorUtility.SetDirty(ay);
            SpriteAyarla("Kece", 104, false, false); SpriteAyarla("Dikis", 104, false, false);
            SpriteAyarla("Golge", 100, false, false); SpriteAyarla("Kose", 0, false, true); DokuAyarla("Tarama"); SpriteAyarla("Puantiye", 0, true, true);
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { Kok + "/Arayuz/Doku/Simgeler" }))
                SpriteAyarlaYol(AssetDatabase.GUIDToAssetPath(g));
            DokuAyarla("Parazit");
            ay.keceSprite = Sprite_("Kece"); ay.dikisSprite = Sprite_("Dikis"); ay.golgeSprite = Sprite_("Golge");
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] Hazırlık bitti.");
        }

        // ------------------------------------------------------------------
        [MenuItem("Yaramaz/2 · Sahneyi Kur (Maket)")]
        public static void SahneyiKur() => SahneyiKur(Kip.Maket);

        [MenuItem("Yaramaz/3 · Sahneyi Kur (Ev Kamerası)")]
        public static void EvKamerasiKur() => SahneyiKur(Kip.EvKamerasi);

        public static void SahneyiKur(Kip kip)
        {
            bool ev = kip == Kip.EvKamerasi;
            var ay = ArayuzAyarlari.Ornek;
            if (ay == null || ay.baslikYazi == null) { Hazirlik(); ay = ArayuzAyarlari.Ornek; }

            var sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.86f, 0.84f, 0.95f);
            RenderSettings.ambientEquatorColor = new Color(0.80f, 0.72f, 0.66f);
            RenderSettings.ambientGroundColor = new Color(0.52f, 0.42f, 0.38f);

            // ---- Işık
            var isik = new GameObject("Gunes").AddComponent<Light>();
            isik.type = LightType.Directional; isik.intensity = 1.25f; isik.color = new Color(1f, 0.95f, 0.86f);
            isik.shadows = LightShadows.Soft; isik.shadowStrength = 0.55f;
            isik.transform.rotation = Quaternion.Euler(48, -28, 0);

            // ---- Dünya
            var dunya = new GameObject("Dunya").transform;
            var oda = Oda(dunya, ev, out var vazo, out var raf, out var cocuk, out var balon);

            // ---- Kameralar
            var anaKam = new GameObject("AnaKamera") { tag = "MainCamera" }.AddComponent<Camera>();
            anaKam.orthographic = true; anaKam.orthographicSize = 9; anaKam.nearClipPlane = 0.1f; anaKam.farClipPlane = 200;
            anaKam.clearFlags = CameraClearFlags.SolidColor; anaKam.backgroundColor = new Color(0.937f, 0.890f, 0.812f);
            anaKam.gameObject.AddComponent<AudioListener>();
            var beyin = anaKam.gameObject.AddComponent<CinemachineBrain>();
            beyin.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.9f);
            var anaVeri = anaKam.GetUniversalAdditionalCameraData();
            anaVeri.renderPostProcessing = ev; anaVeri.antialiasing = AntialiasingMode.FastApproximateAntialiasing;

            CinemachineCamera cmAna, cmBolum; EvKamerasi evKam = null;
            if (!ev)
            {
                Vector3 odaMerkez = new(0, 0.8f, 0);
                cmAna = CmKamera("CM_AnaEkran", odaMerkez + new Vector3(0.2f, -0.3f, 0.2f), 8.6f, 20);
                cmBolum = CmKamera("CM_Bolum", odaMerkez + new Vector3(0.6f, 0.1f, 0.1f), 6.2f, 10);
                // ---- Arka plan: puantiyeli duvar kâğıdı (dünya kamerasının en arkasında)
                var arka = TuvalKur("Arkaplan", RenderMode.ScreenSpaceCamera, -10);
                var arkaTuval = arka.GetComponent<Canvas>(); arkaTuval.worldCamera = anaKam; arkaTuval.planeDistance = 190f;
                var duvarKagidi = Resim(arka.transform, "DuvarKagidi", Sprite_("Puantiye"), Color.white, Vector2.zero, Vector2.zero);
                Doldur(duvarKagidi.rectTransform); duvarKagidi.type = Image.Type.Tiled; duvarKagidi.pixelsPerUnitMultiplier = 0.75f; duvarKagidi.raycastTarget = false;
            }
            else
            {
                // tavan köşesine asılı ev kamerası (perspektif); ana ekran ve bölüm aynı kamerayı kullanır
                anaKam.orthographic = false; anaKam.nearClipPlane = 0.05f; anaKam.fieldOfView = 70f;
                var cm = new GameObject("CM_EvKamerasi").AddComponent<CinemachineCamera>();
                cm.transform.position = new Vector3(-3.15f, 3.7f, -3.15f);
                var lens = cm.Lens; lens.ModeOverride = LensSettings.OverrideModes.Perspective; lens.FieldOfView = 74f; lens.NearClipPlane = 0.05f; lens.FarClipPlane = 60f; cm.Lens = lens;
                cm.Priority = 20;
                cmAna = cmBolum = cm;
                evKam = cm.gameObject.AddComponent<EvKamerasi>(); evKam.cm = cm;
                // hafif kamera görüntüsü: balık gözü, köşe kararması, ince kumlanma (renk ayarı yok)
                var hacim = new GameObject("KameraEfekti").AddComponent<Volume>(); hacim.isGlobal = true;
                var profil = ScriptableObject.CreateInstance<VolumeProfile>();
                var bal = profil.Add<LensDistortion>(); bal.intensity.Override(0.28f); bal.scale.Override(1.06f);
                var vin = profil.Add<Vignette>(); vin.intensity.Override(0.32f); vin.smoothness.Override(0.5f); vin.color.Override(new Color(0.27f, 0.16f, 0.08f));
                var gr = profil.Add<FilmGrain>(); gr.type.Override(FilmGrainLookup.Thin2); gr.intensity.Override(0.22f); gr.response.Override(0.6f);
                AssetDatabase.DeleteAsset(Kok + "/Sahneler/KameraEfekti.asset");
                AssetDatabase.CreateAsset(profil, Kok + "/Sahneler/KameraEfekti.asset");
                hacim.sharedProfile = profil;
            }

            // ---- Arayüz tuvali
            var tuval = TuvalKur("Arayuz", RenderMode.ScreenSpaceOverlay, 10);
            var guvenli = Bos2("Guvenli", tuval.transform); Doldur(guvenli); guvenli.gameObject.AddComponent<GuvenliAlan>();
            var anaEkran = Bos2("AnaEkran", guvenli); Doldur(anaEkran);
            var bolumEkrani = Bos2("BolumEkrani", guvenli); Doldur(bolumEkrani);
            var bitisEkrani = Bos2("BitisEkrani", tuval.transform); Doldur(bitisEkrani);
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            Color beyaz = Color.white;

            // ===== ANA EKRAN (tur1 · C) =====
            var kalpler = Kece(anaEkran, "Kalpler", ay.kiremit, new Vector2(350, 100), UstSol, new Vector2(36 + 175, -30 - 50), 50);
            for (int i = 0; i < 5; i++) Simge(kalpler, "Kalp" + i, "kalp", 54, new Vector2(-116 + i * 58, 2), i < 4 ? beyaz : new Color(1, 1, 1, 0.35f));
            var yildizR = Kece(anaEkran, "Yildizlar", ay.camgobegi, new Vector2(210, 100), UstSag, new Vector2(-36 - 105, -80), 50);
            Simge(yildizR, "Yildiz", "yildiz", 58, new Vector2(-48, 2), ay.yildizSari);
            var yildizSayi = Yazi(yildizR, "Sayi", null, "7", 58, beyaz, true, new Vector2(30, 0), new Vector2(100, 80));
            var logo = Kece(anaEkran, "Logo", ay.krem, new Vector2(820, 260), UstOrta, new Vector2(0, -405), 66);
            logo.GetComponent<Kece>().dikis = true; DikisRengi(logo, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            Yazi(logo, "Ad", null, "Mischief", 132, new Color(0.42f, 0.29f, 0.23f), true, new Vector2(0, 30), new Vector2(740, 140));
            Yazi(logo, "Alt", null, "at Home", 70, ay.turuncu, true, new Vector2(0, -72), new Vector2(600, 80));
            var oyna = Kece(anaEkran, "OynaDugmesi", ay.turuncu, new Vector2(760, 230), AltOrta, new Vector2(0, 430), 115);
            Yazi(oyna, "Yazi", "ana.oyna", "OYNA", 110, beyaz, true, new Vector2(0, 22), new Vector2(600, 120));
            var oynaAlt = Yazi(oyna, "Alt", null, "Bölüm 1", 48, new Color(1, 1, 1, 0.92f), false, new Vector2(0, -60), new Vector2(500, 60));
            var oynaD = DugmeYap(oyna, true);
            var bolumler = YuvarlakDugme(anaEkran, "BolumlerDugmesi", ay.camgobegi, "harita", 186, AltOrta, new Vector2(-135, 205));
            var ayarlar = YuvarlakDugme(anaEkran, "AyarlarDugmesi", ay.mor, "cark", 186, AltOrta, new Vector2(135, 205));
            Yazi(bolumler.transform, "Ad", "ana.bolumler", "Bölümler", 40, ay.yaziKahve, false, new Vector2(0, -130), new Vector2(260, 50));
            Yazi(ayarlar.transform, "Ad", "ana.ayarlar", "Ayarlar", 40, ay.yaziKahve, false, new Vector2(0, -130), new Vector2(260, 50));

            // ===== BÖLÜM İÇİ =====
            var durdur = YuvarlakDugme(bolumEkrani, "DurdurDugmesi", ay.mor, "dur", 144, UstSol, new Vector2(36 + 72, -30 - 72));
            var bolumR = Kece(bolumEkrani, "BolumRozet", ay.kahve, new Vector2(300, 100), UstOrta, new Vector2(0, -80), 50);
            var bolumYazi = Yazi(bolumR, "Yazi", null, "Bölüm 1", 52, beyaz, true, Vector2.zero, new Vector2(260, 80));
            var canR = Kece(bolumEkrani, "Can", ay.kiremit, new Vector2(190, 100), UstSag, new Vector2(-36 - 95, -80), 50);
            Simge(canR, "Kalp", "kalp", 54, new Vector2(-36, 2), beyaz);
            Yazi(canR, "Sayi", null, "5", 56, beyaz, true, new Vector2(34, 0), new Vector2(80, 80));
            var hedef = Kece(bolumEkrani, "Hedef", ay.krem, new Vector2(640, 110), UstOrta, new Vector2(0, -318), 40);
            DikisRengi(hedef, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            Simge(hedef, "Vazo", "vazo", 64, new Vector2(-250, 0), ay.turuncu);
            Yazi(hedef, "Gorev", "oyun.gorev.vazo", "Vazoyu rafa kaldır!", 50, ay.yaziKahve, true, new Vector2(30, 0), new Vector2(500, 80));
            var tepsi = Kece(bolumEkrani, "Tepsi", ay.tepsi, new Vector2(760, 190), AltSol, new Vector2(42 + 380, 150), 60);
            for (int i = 0; i < 3; i++)
            {
                var yuva = Kece(tepsi, "Yuva" + i, new Color(0.38f, 0.25f, 0.15f, 0.22f), new Vector2(222, 150), Orta, new Vector2(-236 + i * 236, 0), 40);
                var k = yuva.GetComponent<Kece>(); k.dikis = false; k.golge = false; k.Kur();
            }
            var ipucu = YuvarlakDugme(bolumEkrani, "IpucuDugmesi", ay.hardal, "ampul", 186, AltSag, new Vector2(-42 - 93, 150));
            var rozet = Kece(ipucu.transform, "Rozet", beyaz, new Vector2(74, 74), Orta, new Vector2(64, 64), 37);
            var rk = rozet.GetComponent<Kece>(); rk.dikis = false; rk.golgeKayma = 5; rk.Kur();
            var ipucuSayi = Yazi(rozet, "Sayi", null, "2", 46, new Color(0.78f, 0.25f, 0.16f), true, new Vector2(0, 2), new Vector2(64, 64));

            // ===== BÖLÜM TAMAM =====
            var karartma = Resim(bitisEkrani, "Karartma", null, new Color(0.16f, 0.10f, 0.07f, 0f), Vector2.zero, Vector2.zero);
            Doldur(karartma.rectTransform); karartma.raycastTarget = true;
            var panel = Kece(bitisEkrani, "Panel", ay.krem, new Vector2(860, 1080), Orta, new Vector2(0, -40), 70);
            DikisRengi(panel, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var serit = Kece(panel, "Serit", ay.turuncu, new Vector2(700, 170), Orta, new Vector2(0, 540), 85);
            Yazi(serit, "Yazi", "bitis.baslik", "Harika!", 104, beyaz, true, new Vector2(0, 4), new Vector2(620, 140));
            var yildizlar = new RectTransform[3];
            for (int i = 0; i < 3; i++)
            {
                float b = i == 1 ? 270 : 220;
                var y = Bos2("Yildiz" + i, panel); y.sizeDelta = new Vector2(b, b);
                y.anchoredPosition = new Vector2((i - 1) * 250, i == 1 ? 300 : 260); y.localEulerAngles = new Vector3(0, 0, (1 - i) * 12);
                Simge(y, "Golge", "yildiz", b * 1.04f, new Vector2(0, -12), new Color(0.27f, 0.16f, 0.08f, 0.28f));
                Simge(y, "Kenar", "yildiz", b * 1.06f, Vector2.zero, new Color(0.80f, 0.52f, 0.16f));
                Simge(y, "Yuz", "yildiz", b * 0.9f, new Vector2(0, 4), ay.yildizSari);
                yildizlar[i] = y;
            }
            Yazi(panel, "Aciklama", "bitis.vazo", "Vazo kurtarıldı!", 58, ay.yaziKahve, true, new Vector2(0, 90), new Vector2(700, 80));
            var odul = Kece(panel, "Odul", ay.camgobegi, new Vector2(260, 104), Orta, new Vector2(0, -30), 52);
            Simge(odul, "Yildiz", "yildiz", 60, new Vector2(-56, 2), ay.yildizSari);
            Yazi(odul, "Miktar", null, "+3", 58, beyaz, true, new Vector2(36, 0), new Vector2(120, 80));
            var devam = Kece(panel, "DevamDugmesi", ay.turuncu, new Vector2(600, 190), Orta, new Vector2(0, -230), 95);
            Yazi(devam, "Yazi", "bitis.devam", "DEVAM", 92, beyaz, true, new Vector2(0, 4), new Vector2(500, 120));
            var devamD = DugmeYap(devam, true);
            var tekrar = YuvarlakDugme(panel, "TekrarDugmesi", ay.camgobegi, "tekrar", 160, Orta, new Vector2(-120, -430));
            var evD = YuvarlakDugme(panel, "EvDugmesi", ay.mor, "ev", 160, Orta, new Vector2(120, -430));
            var konfetiT = Bos2("Konfeti", bitisEkrani); konfetiT.anchoredPosition = new Vector2(0, -100);
            var konfeti = konfetiT.gameObject.AddComponent<KeceKonfeti>();

            // ---- Sistem
            var sistem = new GameObject("Sistem");
            var dok = sistem.AddComponent<Dokunma>();
            dok.dunyaKamera = anaKam; dok.evKamerasi = evKam;
            var akis = sistem.AddComponent<OyunAkisi>();
            akis.anaKamera = cmAna; akis.bolumKamera = cmBolum; akis.dunyaKok = dunya;
            akis.anaEkran = anaEkran; akis.oynaDugmesi = oynaD; akis.oynaAltYazi = oynaAlt; akis.yildizSayisi = yildizSayi;
            akis.bolumlerDugmesi = bolumler; akis.ayarlarDugmesi = ayarlar;
            akis.bolumEkrani = bolumEkrani; akis.durdurDugmesi = durdur; akis.bolumYazisi = bolumYazi; akis.ipucuDugmesi = ipucu; akis.ipucuSayisi = ipucuSayi;
            akis.vazo = vazo; akis.cocuk = cocuk; akis.dusunceBalonu = balon;
            akis.bitisEkrani = bitisEkrani; akis.karartma = karartma; akis.bitisPaneli = panel;
            akis.yildizlar = yildizlar; akis.odul = odul; akis.devamDugmesi = devamD; akis.tekrarDugmesi = tekrar; akis.evDugmesi = evD; akis.konfeti = konfeti;
            vazo.kamera = anaKam; vazo.hedef = raf;
            akis.evKamerasi = evKam;
            if (ev)
            {
                akis.kameraFiltresi = FiltreKur();
                var sd = sistem.AddComponent<Saydamlastirici>(); sd.kamera = anaKam;
                sd.hedefler = new[] { vazo.transform, cocuk.bas };
            }
            balon.GetComponent<KamerayaBak>().kamera = anaKam;

            // son işleme yok: keçe/karton görünümü düz renk ister, mobilde de hafif kalır

            EditorSceneManager.SaveScene(sahne, ev ? EvSahneYolu : SahneYolu);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ev ? EvSahneYolu : SahneYolu, true) };
            DikeyEkran();
            Debug.Log("[Kurucu] Sahne kuruldu: " + SahneYolu);
        }

        // ------------------------------------------------------------------ oda
        static Transform Oda(Transform dunya, bool dortDuvar, out SurukleEsya vazo, out Transform raf, out Canlilik cocuk, out Transform balon)
        {
            Color zemin = new(0.86f, 0.62f, 0.42f), duvarA = new(0.96f, 0.86f, 0.72f), duvarB = new(0.90f, 0.78f, 0.66f);
            Color halı = new(0.36f, 0.62f, 0.72f), mobilya = new(0.70f, 0.45f, 0.28f), koyu = new(0.52f, 0.32f, 0.20f);
            var oda = Bos("Oda", dunya, Vector3.zero, 0);
            Kutu(oda, "Zemin", new Vector3(7, 0.3f, 7), 0.02f, Kutu3B.Malzeme.Duz, zemin, new Vector3(0, -0.15f, 0), true);
            Kutu(oda, "Hali", new Vector3(3.6f, 0.06f, 2.6f), 0.4f, Kutu3B.Malzeme.Duz, halı, new Vector3(0.3f, 0.03f, 0.4f), true);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, 4.2f, 7.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(3.65f, 2.1f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(7f, 4.2f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(0f, 2.1f, 3.65f), true);
            if (dortDuvar)
            {
                // kameranın bulunduğu köşedeki iki duvar ve tavan: gölge vermez (oda içi kararmasın)
                Kutu(oda, "DuvarSol", new Vector3(0.3f, 4.2f, 7.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarB, new Vector3(-3.65f, 2.1f, -0.15f), false);
                Kutu(oda, "DuvarOn", new Vector3(7f, 4.2f, 0.3f), 0.02f, Kutu3B.Malzeme.Duz, duvarA, new Vector3(0f, 2.1f, -3.65f), false);
                Kutu(oda, "Tavan", new Vector3(7.6f, 0.2f, 7.6f), 0.02f, Kutu3B.Malzeme.Duz, new Color(0.97f, 0.94f, 0.88f), new Vector3(0f, 4.3f, 0f), false);
                Kutu(oda, "Kapi", new Vector3(1.1f, 2.2f, 0.08f), 0.06f, Kutu3B.Malzeme.Duz, new Color(0.62f, 0.40f, 0.26f), new Vector3(1.6f, 1.1f, -3.48f), false);
                Kutu(oda, "KapiKolu", new Vector3(0.08f, 0.08f, 0.1f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.85f, 0.70f, 0.35f), new Vector3(1.2f, 1.05f, -3.42f), false);
            }
            Kutu(oda, "Supurgelik", new Vector3(7f, 0.25f, 0.34f), 0.05f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0f, 0.12f, 3.6f), true);
            Kutu(oda, "Pencere", new Vector3(1.8f, 1.5f, 0.1f), 0.08f, Kutu3B.Malzeme.Duz, new Color(0.62f, 0.85f, 0.96f), new Vector3(-0.9f, 2.4f, 3.48f), false);
            Kutu(oda, "PencereCerceve", new Vector3(2.0f, 1.7f, 0.06f), 0.06f, Kutu3B.Malzeme.Duz, Color.white, new Vector3(-0.9f, 2.4f, 3.52f), false);

            // Raf (sağ duvarda, yüksekte): hedef
            var rafT = Bos("Raf", oda, new Vector3(3.25f, 2.3f, 0.6f), 0);
            Kutu(rafT, "Tahta", new Vector3(0.6f, 0.12f, 1.8f), 0.15f, Kutu3B.Malzeme.Duz, mobilya, Vector3.zero, true);
            Kutu(rafT, "Ayak1", new Vector3(0.45f, 0.3f, 0.08f), 0.2f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0.1f, -0.2f, -0.7f), true);
            Kutu(rafT, "Ayak2", new Vector3(0.45f, 0.3f, 0.08f), 0.2f, Kutu3B.Malzeme.Duz, koyu, new Vector3(0.1f, -0.2f, 0.7f), true);
            Kutu(rafT, "Kitap1", new Vector3(0.3f, 0.42f, 0.12f), 0.15f, Kutu3B.Malzeme.Duz, new Color(0.85f, 0.35f, 0.30f), new Vector3(0, 0.27f, 0.62f), true);
            Kutu(rafT, "Kitap2", new Vector3(0.3f, 0.36f, 0.12f), 0.15f, Kutu3B.Malzeme.Duz, new Color(0.35f, 0.55f, 0.80f), new Vector3(0, 0.24f, 0.48f), true);
            raf = Bos("VazoYeri", rafT, new Vector3(0, 0.06f, -0.2f), 0);
            var isaret = Kutu(raf, "Isaret", new Vector3(0.42f, 0.02f, 0.42f), 0.5f, Kutu3B.Malzeme.Duz, new Color(1f, 1f, 1f), new Vector3(0, 0.01f, 0), false);

            // Masa + vazo
            var masa = Bos("Masa", oda, new Vector3(1.1f, 0, -0.4f), 0);
            Kutu(masa, "Ust", new Vector3(1.7f, 0.14f, 1.1f), 0.2f, Kutu3B.Malzeme.Duz, mobilya, new Vector3(0, 0.95f, 0), true);
            foreach (var (x, z) in new[] { (-0.7f, -0.42f), (0.7f, -0.42f), (-0.7f, 0.42f), (0.7f, 0.42f) })
                Kutu(masa, "Ayak", new Vector3(0.12f, 0.9f, 0.12f), 0.3f, Kutu3B.Malzeme.Duz, koyu, new Vector3(x, 0.45f, z), true);
            var vazoT = Bos("Vazo", dunya, new Vector3(1.3f, 1.02f, -0.4f), 0);
            var vprof = new[] { new Vector2(0, 0), new Vector2(0.16f, 0), new Vector2(0.2f, 0.12f), new Vector2(0.22f, 0.3f), new Vector2(0.17f, 0.5f), new Vector2(0.09f, 0.62f), new Vector2(0.1f, 0.72f), new Vector2(0.14f, 0.78f), new Vector2(0.1f, 0.78f), new Vector2(0.07f, 0.7f) };
            var vg = Bos("Govde", vazoT, Vector3.zero, 0).gameObject;
            vg.AddComponent<MeshFilter>(); vg.AddComponent<MeshRenderer>();
            var vc = vg.AddComponent<Canak3B>(); vc.profil = vprof; vc.renk = new Color(0.30f, 0.56f, 0.88f); vc.Kur();
            var cicek = Kutu(vazoT, "Cicek", new Vector3(0.22f, 0.22f, 0.22f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.45f, 0.55f), new Vector3(0, 0.95f, 0), true);
            Kutu(vazoT, "Sap", new Vector3(0.04f, 0.3f, 0.04f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.35f, 0.62f, 0.30f), new Vector3(0, 0.75f, 0), true);
            var col = vazoT.gameObject.AddComponent<CapsuleCollider>(); col.center = new Vector3(0, 0.5f, 0); col.height = 1.2f; col.radius = 0.38f;
            vazo = vazoT.gameObject.AddComponent<SurukleEsya>();
            // bırakılacağı yeri gösteren yumuşak gölge
            var iz = GameObject.CreatePrimitive(PrimitiveType.Quad); iz.name = "VazoIzi";
            Object.DestroyImmediate(iz.GetComponent<Collider>());
            iz.transform.SetParent(dunya, false); iz.transform.rotation = Quaternion.Euler(90, 0, 0); iz.transform.localScale = Vector3.one * 0.8f;
            var izr = iz.GetComponent<MeshRenderer>(); izr.sharedMaterial = IzMalzemesi(); izr.shadowCastingMode = ShadowCastingMode.Off; izr.receiveShadows = false;
            vazo.izGolgesi = iz.transform;

            // Kanepe
            var kanepe = Bos("Kanepe", oda, new Vector3(-1.4f, 0, 2.7f), 0);
            Kutu(kanepe, "Oturak", new Vector3(2.4f, 0.5f, 0.9f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.88f, 0.48f, 0.38f), new Vector3(0, 0.35f, 0), true);
            Kutu(kanepe, "Arka", new Vector3(2.4f, 0.9f, 0.3f), 0.35f, Kutu3B.Malzeme.Duz, new Color(0.82f, 0.42f, 0.33f), new Vector3(0, 0.8f, 0.35f), true);
            Kutu(kanepe, "KolSol", new Vector3(0.3f, 0.7f, 0.9f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.82f, 0.42f, 0.33f), new Vector3(-1.2f, 0.5f, 0), true);
            Kutu(kanepe, "KolSag", new Vector3(0.3f, 0.7f, 0.9f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.82f, 0.42f, 0.33f), new Vector3(1.2f, 0.5f, 0), true);
            // Oyuncak küpler
            Kutu(oda, "Kup1", new Vector3(0.35f, 0.35f, 0.35f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.71f, 0.18f), new Vector3(-0.6f, 0.18f, -1.6f), true);
            Kutu(oda, "Kup2", new Vector3(0.3f, 0.3f, 0.3f), 0.2f, Kutu3B.Malzeme.Plastik, new Color(0.30f, 0.75f, 0.63f), new Vector3(-0.2f, 0.15f, -1.9f), true).transform.localEulerAngles = new Vector3(0, 25, 0);

            // Çocuk (yer tutucu: Mixamo modeli sonra)
            var c = Bos("Cocuk", dunya, new Vector3(0.1f, 0, -0.9f), 0);
            c.localEulerAngles = new Vector3(0, 15, 0);
            Kutu(c, "Bacaklar", new Vector3(0.36f, 0.4f, 0.24f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.25f, 0.35f, 0.60f), new Vector3(0, 0.2f, 0), true);
            Kutu(c, "Govde", new Vector3(0.46f, 0.5f, 0.32f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.93f, 0.33f, 0.26f), new Vector3(0, 0.62f, 0), true);
            var bas = Bos("Bas", c, new Vector3(0, 0.88f, 0), 0);
            Kutu(bas, "Yuz", new Vector3(0.5f, 0.48f, 0.46f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.82f, 0.66f), new Vector3(0, 0.24f, 0), true);
            Kutu(bas, "Sac", new Vector3(0.54f, 0.22f, 0.5f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.45f, 0.26f, 0.14f), new Vector3(0, 0.44f, 0.03f), true);
            Kutu(bas, "Goz1", new Vector3(0.07f, 0.09f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.12f, 0.08f, 0.06f), new Vector3(-0.1f, 0.27f, -0.23f), false);
            Kutu(bas, "Goz2", new Vector3(0.07f, 0.09f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.12f, 0.08f, 0.06f), new Vector3(0.1f, 0.27f, -0.23f), false);
            Kutu(bas, "Agiz", new Vector3(0.16f, 0.04f, 0.04f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.62f, 0.20f, 0.18f), new Vector3(0, 0.14f, -0.23f), false);
            cocuk = c.gameObject.AddComponent<Canlilik>(); cocuk.bas = bas; cocuk.zipla = 0.05f; cocuk.sallan = 5f;

            // Düşünce balonu (çocuğun aklındaki yaramazlık: vazo)
            balon = Bos("DusunceBalonu", c, new Vector3(-0.75f, 2.25f, 0.2f), 0);
            balon.gameObject.AddComponent<KamerayaBak>();
            Kutu(balon, "Bulut", new Vector3(0.9f, 0.7f, 0.2f), 0.5f, Kutu3B.Malzeme.Plastik, Color.white, Vector3.zero, false);
            Kutu(balon, "Kabarcik1", new Vector3(0.18f, 0.18f, 0.12f), 0.5f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(0.34f, -0.45f, 0), false);
            Kutu(balon, "Kabarcik2", new Vector3(0.1f, 0.1f, 0.08f), 0.5f, Kutu3B.Malzeme.Plastik, Color.white, new Vector3(0.46f, -0.62f, 0), false);
            var mini = Bos("MiniVazo", balon, new Vector3(-0.12f, -0.22f, -0.12f), 0);
            mini.localScale = Vector3.one * 0.55f;
            mini.gameObject.AddComponent<MeshFilter>(); mini.gameObject.AddComponent<MeshRenderer>();
            var mc = mini.gameObject.AddComponent<Canak3B>(); mc.profil = vprof; mc.golgeVer = false; mc.Kur();
            var unlem = Kutu(balon, "Unlem", new Vector3(0.09f, 0.3f, 0.08f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.93f, 0.27f, 0.23f), new Vector3(0.22f, 0.06f, -0.12f), false);
            Kutu(balon, "UnlemNokta", new Vector3(0.09f, 0.09f, 0.08f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.93f, 0.27f, 0.23f), new Vector3(0.22f, -0.18f, -0.12f), false);
            // yüzey takibi için oda parçalarına çarpıştırıcı (vazo bunların üstünde/önünde durur)
            foreach (var k in oda.GetComponentsInChildren<Kutu3B>())
            {
                if (k.name == "Isaret" || k.name.StartsWith("Pencere")) continue;
                k.carpisma = true; k.Kur();
            }
            return oda;
        }

        static Material SaydamEs(string ad, Material asil)
        {
            string yol = $"{Kok}/Malzemeler/{ad}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(asil); AssetDatabase.CreateAsset(m, yol); }
            else m.CopyPropertiesFromMaterial(asil);
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
            m.SetShaderPassEnabled("DepthOnly", false); m.SetShaderPassEnabled("ShadowCaster", true);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Ev kamerası süsleri: köşe çerçevesi, ● KAYIT, saat, kamera adı, parazit (keçe arayüzün altında).
        static KameraFiltresi FiltreKur()
        {
            // "Keçe gözetleyici" (tasarım E): sıcak ton, yumuşak tarama, dikişli keçe köşeler ve rozetler
            var ay = ArayuzAyarlari.Ornek;
            var tuval = TuvalKur("KameraFiltresi", RenderMode.ScreenSpaceOverlay, 5);
            tuval.GetComponent<GraphicRaycaster>().enabled = false;
            var ton = Resim(tuval.transform, "SicakTon", null, new Color(1f, 0.74f, 0.48f, 0.09f), Vector2.zero, Vector2.zero); Doldur(ton.rectTransform);
            var tr = Bos2("Tarama", tuval.transform); Doldur(tr);
            var tarama = tr.gameObject.AddComponent<RawImage>(); tarama.texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Kok}/Arayuz/Doku/Tarama.png");
            tarama.color = new Color(0.27f, 0.16f, 0.08f, 0.10f); tarama.raycastTarget = false;
            var g = Bos2("Guvenli", tuval.transform); Doldur(g); g.gameObject.AddComponent<GuvenliAlan>();
            const float kb = 150, yan = 24, ust = -146, alt = 250;
            foreach (var (capa, sx, sy, y) in new[] { (UstSol, 1, 1, ust), (UstSag, -1, 1, ust), (AltSol, 1, -1, alt), (AltSag, -1, -1, alt) })
            {
                var k = Resim(g, "Kose", Sprite_("Kose"), Color.white, Vector2.zero, new Vector2(kb, kb));
                var rt = k.rectTransform; rt.anchorMin = rt.anchorMax = capa; rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = new Vector2(sx * yan, y); rt.localScale = new Vector3(sx, sy, 1);
            }
            var f = g.gameObject.AddComponent<KameraFiltresi>();
            Color beyaz = Color.white, dikis = new(1, 1, 1, 0.7f);
            const float rozY = -214, rozB = 66;
            var kayitR = Kece(g, "KayitRozeti", ay.kahve, new Vector2(300, rozB), UstSol, new Vector2(64 + 150, rozY), rozB / 2f);
            kayitR.GetComponent<Kece>().dikis = true; DikisRengi(kayitR, dikis);
            var nokta = Resim(kayitR, "KayitNoktasi", Sprite_("Kece"), new Color(0.88f, 0.31f, 0.23f), new Vector2(-108, 0), new Vector2(26, 26));
            nokta.type = Image.Type.Sliced; nokta.pixelsPerUnitMultiplier = 96f / 13f;
            var kayit = Yazi(kayitR, "Kayit", "kamera.kayit", "KAYIT", 34, beyaz, true, new Vector2(-30, 2), new Vector2(120, 50));
            var saat = Yazi(kayitR, "Saat", null, "14:32", 34, beyaz, true, new Vector2(80, 2), new Vector2(100, 50));
            var adR = Kece(g, "KameraRozeti", ay.camgobegi, new Vector2(330, rozB), UstSag, new Vector2(-64 - 165, rozY), rozB / 2f);
            adR.GetComponent<Kece>().dikis = true; DikisRengi(adR, dikis);
            var ad = Yazi(adR, "KameraAdi", "kamera.salon1", "SALON · KAM 1", 34, beyaz, true, new Vector2(0, 2), new Vector2(290, 50));
            var pz = Bos2("Parazit", tuval.transform); Doldur(pz);
            var raw = pz.gameObject.AddComponent<RawImage>(); raw.texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Kok}/Arayuz/Doku/Parazit.png");
            raw.color = new Color(1, 1, 1, 0.8f); raw.raycastTarget = false;
            f.kayitNoktasi = nokta; f.saat = saat; f.kameraAdi = ad; f.parazit = raw; f.tarama = tarama;
            return f;
        }

        static void DokuAyarla(string ad)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath($"{Kok}/Arayuz/Doku/{ad}.png");
            if (ti == null) return;
            ti.textureType = TextureImporterType.Default; ti.wrapMode = TextureWrapMode.Repeat; ti.mipmapEnabled = false;
            ti.filterMode = FilterMode.Point; ti.SaveAndReimport();
        }

        static Material IzMalzemesi()
        {
            string yol = $"{Kok}/Malzemeler/IzGolgesi.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); AssetDatabase.CreateAsset(m, yol); }
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{Kok}/Arayuz/Doku/Golge.png"));
            m.SetColor("_BaseColor", new Color(0.25f, 0.13f, 0.06f, 0.55f));
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(m);
            return m;
        }

        // ------------------------------------------------------------------ yardımcılar
        static CinemachineCamera CmKamera(string ad, Vector3 hedef, float boy, int oncelik)
        {
            var cm = new GameObject(ad).AddComponent<CinemachineCamera>();
            var aci = Quaternion.Euler(32, 45, 0);
            cm.transform.SetPositionAndRotation(hedef - aci * Vector3.forward * 40f, aci);
            var lens = cm.Lens; lens.OrthographicSize = boy; lens.NearClipPlane = 0.1f; lens.FarClipPlane = 200f; lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
            cm.Lens = lens;
            cm.Priority = oncelik;
            return cm;
        }

        static Transform Bos(string ad, Transform ust, Vector3 yer, int katman)
        {
            var t = new GameObject(ad).transform;
            if (ust != null) t.SetParent(ust, false);
            t.localPosition = yer; t.gameObject.layer = katman;
            return t;
        }

        static Kutu3B Kutu(Transform ust, string ad, Vector3 boyut, float kose, Kutu3B.Malzeme m, Color renk, Vector3 yer, bool golge = false)
        {
            var t = Bos(ad, ust, yer, ust.gameObject.layer);
            t.gameObject.AddComponent<MeshFilter>(); t.gameObject.AddComponent<MeshRenderer>();
            var k = t.gameObject.AddComponent<Kutu3B>();
            k.boyut = boyut; k.kose = kose; k.malzeme = m; k.renk = renk; k.golgeVer = golge; k.Kur();
            return k;
        }

        // ------------------------------------------------------------------ arayüz yardımcıları
        static readonly Vector2 UstSol = new(0, 1), UstOrta = new(0.5f, 1), UstSag = new(1, 1), Orta = new(0.5f, 0.5f), AltSol = new(0, 0), AltOrta = new(0.5f, 0), AltSag = new(1, 0);

        static GameObject TuvalKur(string ad, RenderMode mod, int sira)
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var c = go.GetComponent<Canvas>(); c.renderMode = mod; c.sortingOrder = sira;
            var o = go.GetComponent<CanvasScaler>();
            o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; o.referenceResolution = new Vector2(1080, 1920);
            o.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; o.matchWidthOrHeight = 0f;
            return go;
        }

        static RectTransform Bos2(string ad, Transform ust)
        {
            var t = new GameObject(ad, typeof(RectTransform)).GetComponent<RectTransform>();
            t.SetParent(ust, false);
            return t;
        }

        static void Doldur(RectTransform t) { t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero; }

        static void Yerlestir(RectTransform t, Vector2 capa, Vector2 yer, Vector2 boyut)
        {
            t.anchorMin = t.anchorMax = capa; t.pivot = new Vector2(0.5f, 0.5f);
            t.sizeDelta = boyut; t.anchoredPosition = yer;
        }

        static RectTransform Kece(Transform ust, string ad, Color renk, Vector2 boyut, Vector2 capa, Vector2 yer, float yaricap)
        {
            var t = Bos2(ad, ust); Yerlestir(t, capa, yer, boyut);
            var k = t.gameObject.AddComponent<Yaramaz.Kece>(); k.renk = renk; k.yaricap = yaricap; k.Kur();
            return t;
        }

        static void DikisRengi(RectTransform kece, Color c) { var d = kece.Find("Dikis")?.GetComponent<Image>(); if (d != null) d.color = c; }

        static KeceDugme DugmeYap(RectTransform kece, bool nabiz)
        {
            var d = kece.gameObject.AddComponent<KeceDugme>(); d.nabiz = nabiz; return d;
        }

        static KeceDugme YuvarlakDugme(Transform ust, string ad, Color renk, string simge, float cap, Vector2 capa, Vector2 yer)
        {
            var t = Kece(ust, ad, renk, new Vector2(cap, cap), capa, yer, cap / 2f);
            Simge(t, "Simge", simge, cap * 0.48f, Vector2.zero, Color.white);
            return DugmeYap(t, false);
        }

        static Image Resim(Transform ust, string ad, Sprite s, Color renk, Vector2 yer, Vector2 boyut)
        {
            var t = Bos2(ad, ust); Yerlestir(t, Orta, yer, boyut);
            var im = t.gameObject.AddComponent<Image>(); im.sprite = s; im.color = renk; im.raycastTarget = false;
            return im;
        }

        static Image Simge(Transform ust, string ad, string dosya, float boy, Vector2 yer, Color renk)
        {
            var im = Resim(ust, ad, Sprite_("Simgeler/" + dosya), renk, yer, new Vector2(boy, boy));
            im.preserveAspect = true;
            return im;
        }

        static TextMeshProUGUI Yazi(Transform ust, string ad, string anahtar, string metin, float boy, Color renk, bool kalin, Vector2 yer, Vector2 alan)
        {
            alan.y = Mathf.Max(alan.y, boy * 1.6f); // Baloo satır yüksekliği yazı boyunun ~1,5 katı
            var t = Bos2(ad, ust); Yerlestir(t, Orta, yer, alan);
            var y = t.gameObject.AddComponent<TextMeshProUGUI>();
            var ay = ArayuzAyarlari.Ornek;
            y.font = kalin ? ay.baslikYazi : ay.govdeYazi;
            y.text = metin; y.color = renk; y.raycastTarget = false;
            y.alignment = TextAlignmentOptions.Center; y.textWrappingMode = TextWrappingModes.NoWrap;
            y.enableAutoSizing = true; y.fontSizeMax = boy; y.fontSizeMin = boy * 0.6f;
            y.margin = Vector4.zero;
            y.overflowMode = TextOverflowModes.Ellipsis;
            if (!string.IsNullOrEmpty(anahtar)) { var d = t.gameObject.AddComponent<DilYazi>(); d.anahtar = anahtar; d.turkce = metin; }
            return y;
        }

        static void SpriteAyarlaYol(string yol)
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.mipmapEnabled = true; ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();
        }

        static Sprite Sprite_(string ad) => AssetDatabase.LoadAssetAtPath<Sprite>($"{Kok}/Arayuz/Doku/{ad}.png");

        static void SpriteAyarla(string ad, float kenar, bool dose, bool mip)
        {
            string yol = $"{Kok}/Arayuz/Doku/{ad}.png";
            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            if (ti == null) { Debug.LogWarning("[Kurucu] doku yok: " + yol); return; }
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100; ti.mipmapEnabled = mip; ti.alphaIsTransparency = true;
            ti.wrapMode = dose ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            var ayar = new TextureImporterSettings(); ti.ReadTextureSettings(ayar); ayar.spriteMeshType = SpriteMeshType.FullRect; ti.SetTextureSettings(ayar);
            ti.spriteBorder = new Vector4(kenar, kenar, kenar, kenar);
            ti.SaveAndReimport();
        }

        static Material Lit(string ad, Color renk, float parlaklik, float metal)
        {
            string yol = $"{Kok}/Malzemeler/{ad}.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
            m.SetColor("_BaseColor", renk); m.SetFloat("_Smoothness", parlaklik); m.SetFloat("_Metallic", metal);
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        static TMP_FontAsset YaziTipi(string dosya, string ad)
        {
            string yol = $"{Kok}/Fontlar/{ad}_SDF.asset";
            var fa = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(yol);
            if (fa != null) return fa;
            var font = AssetDatabase.LoadAssetAtPath<Font>($"{Kok}/Fontlar/{dosya}.ttf");
            fa = TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            fa.name = ad + "_SDF";
            AssetDatabase.CreateAsset(fa, yol);
            fa.atlasTextures[0].name = ad + "_Atlas"; AssetDatabase.AddObjectToAsset(fa.atlasTextures[0], fa);
            fa.material.name = ad + "_Malzeme"; AssetDatabase.AddObjectToAsset(fa.material, fa);
            const string tr = "ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZabcçdefgğhıijklmnoöprsştuüvyz0123456789!?+-.,:%'";
            if (!fa.TryAddCharacters(tr, out string eksik) && !string.IsNullOrEmpty(eksik)) Debug.LogWarning($"[Kurucu] {ad}: eksik harf {eksik}");
            EditorUtility.SetDirty(fa);
            return fa;
        }

        static void Klasor(string yol)
        {
            if (AssetDatabase.IsValidFolder(yol)) return;
            Directory.CreateDirectory(yol); AssetDatabase.Refresh();
        }

        /// Oyun penceresini dikey telefon oranına (1080x2340) ayarlar.
        static void DikeyEkran()
        {
            try
            {
                var asm = typeof(EditorWindow).Assembly;
                var sizesT = asm.GetType("UnityEditor.GameViewSizes");
                var single = typeof(ScriptableSingleton<>).MakeGenericType(sizesT).GetProperty("instance").GetValue(null);
                var grup = sizesT.GetMethod("GetGroup").Invoke(single, new object[] { (int)GameViewSizeGroupType.Standalone });
                var grupT = grup.GetType();
                int adet = (int)grupT.GetMethod("GetTotalCount").Invoke(grup, null);
                int bulunan = -1;
                for (int i = 0; i < adet; i++)
                {
                    var s = grupT.GetMethod("GetGameViewSize").Invoke(grup, new object[] { i });
                    if ((string)s.GetType().GetProperty("baseText").GetValue(s) == "Telefon dikey") { bulunan = i; break; }
                }
                if (bulunan < 0)
                {
                    var sizeT = asm.GetType("UnityEditor.GameViewSize");
                    var turT = asm.GetType("UnityEditor.GameViewSizeType");
                    var yeni = System.Activator.CreateInstance(sizeT, System.Enum.Parse(turT, "FixedResolution"), 1080, 2340, "Telefon dikey");
                    grupT.GetMethod("AddCustomSize").Invoke(grup, new[] { yeni });
                    bulunan = adet;
                }
                var gvT = asm.GetType("UnityEditor.GameView");
                var gv = EditorWindow.GetWindow(gvT);
                gvT.GetMethod("SizeSelectionCallback", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                   ?.Invoke(gv, new object[] { bulunan, null });
            }
            catch (System.Exception e) { Debug.LogWarning("[Kurucu] Oyun penceresi dikey yapılamadı: " + e.Message); }
        }
    }
}
