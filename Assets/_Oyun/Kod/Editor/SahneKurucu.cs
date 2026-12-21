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
    public static partial class SahneKurucu
    {
        /// Geçişe kendi bitiş yazısını verir (2026-12-14): gizli/alternatif yolda bölümün genel bitiş yazısı yanlış düşmesin.
        static Gecis BitisIle(this Gecis g, string anahtar, string turkce) { g.bitis = new Metin(anahtar, turkce); return g; }
        /// Yarı doğru (2026-12-15): kurtarır ama Temiz ev yıldızı gider ("Daha iyisi var!"); ör. eşyayı yükseğe kaldırmak.
        static Gecis Bedelli(this Gecis g) { g.bedel = true; return g; }

        const string Kok = "Assets/_Oyun";
        const string SahneYolu = Kok + "/Sahneler/Oyun_EvKamerasi.unity";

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
            ay.name = "ArayuzAyarlari";
            ay.plastik = Lit("Plastik", Color.white, 0.78f, 0f);
            ay.ahsap = Lit("Ahsap", Color.white, 0.35f, 0f);
            ay.duzRenk = Lit("Mat", Color.white, 0.2f, 0f);
            ay.plastikSaydam = SaydamEs("PlastikSaydam", ay.plastik);
            ay.ahsapSaydam = SaydamEs("AhsapSaydam", ay.ahsap);
            ay.duzSaydam = SaydamEs("MatSaydam", ay.duzRenk);
            ay.baslikYazi = YaziTipi("Baloo2-ExtraBold", "Baloo");          // Lilita One'da Ğ İ Ş yok
            ay.govdeYazi = YaziTipi("Baloo2-SemiBold", "BalooOrta");
            ay.izMalzemesi = IzMalzemesi();
            EditorUtility.SetDirty(ay);
            SpriteAyarla("Kece", 104, false, false); SpriteAyarla("Dikis", 104, false, false);
            SpriteAyarla("Golge", 100, false, false); SpriteAyarla("Balon", 0, false, true, 1120); SpriteAyarla("Halka", 0, false, true, 512); SpriteAyarla("Kose", 0, false, false); DokuAyarla("Tarama"); SpriteAyarla("Puantiye", 0, true, false);
            foreach (var g in AssetDatabase.FindAssets("t:Texture2D", new[] { Kok + "/Arayuz/Doku/Simgeler" }))
                SpriteAyarlaYol(AssetDatabase.GUIDToAssetPath(g));
            DokuAyarla("Parazit");
            ay.keceSprite = Sprite_("Kece"); ay.dikisSprite = Sprite_("Dikis"); ay.golgeSprite = Sprite_("Golge");
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] Hazırlık bitti.");
        }

        // ------------------------------------------------------------------
        [MenuItem("Yaramaz/2 · Sahneyi Kur")]
        public static void SahneyiKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            if (ay == null || ay.baslikYazi == null) { Hazirlik(); ay = ArayuzAyarlari.Ornek; }
            IcerikKur(); // ortak prefablar + bölüm verileri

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

            // ---- Dünya: bölüm kökü (oda + eşyalar bölüm verisinden kurulur) ve çocuk
            var dunya = new GameObject("Dunya").transform;
            var bolumKok = Bos("BolumKok", dunya, Vector3.zero, 0);
            var yolHaritasi = bolumKok.gameObject.AddComponent<Unity.AI.Navigation.NavMeshSurface>();
            yolHaritasi.collectObjects = Unity.AI.Navigation.CollectObjects.Children;
            yolHaritasi.useGeometry = UnityEngine.AI.NavMeshCollectGeometry.PhysicsColliders;
            yolHaritasi.layerMask = ~(1 << 2);
            var cocukG = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("Karakter/Cocuk"));
            cocukG.transform.SetParent(dunya, false);
            var cocuk = cocukG.GetComponent<Cocuk>();

            // ---- Kamera: tavan köşesine asılı ev kamerası (perspektif)
            var anaKam = new GameObject("AnaKamera") { tag = "MainCamera" }.AddComponent<Camera>();
            anaKam.nearClipPlane = 0.05f; anaKam.farClipPlane = 60; anaKam.fieldOfView = 70f;
            anaKam.clearFlags = CameraClearFlags.SolidColor; anaKam.backgroundColor = new Color(0.937f, 0.890f, 0.812f);
            anaKam.gameObject.AddComponent<AudioListener>();
            var beyin = anaKam.gameObject.AddComponent<CinemachineBrain>();
            beyin.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.9f);
            var anaVeri = anaKam.GetUniversalAdditionalCameraData();
            anaVeri.renderPostProcessing = true; anaVeri.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            var cm = new GameObject("CM_EvKamerasi").AddComponent<CinemachineCamera>();
            cm.transform.position = new Vector3(-2.3f, 2.5f, -2.3f); // tavan köşesi (oda 5x5, tavan 2,7)
            var lens = cm.Lens; lens.ModeOverride = LensSettings.OverrideModes.Perspective; lens.FieldOfView = 74f; lens.NearClipPlane = 0.05f; lens.FarClipPlane = 60f; cm.Lens = lens;
            cm.Priority = 20;
            var evKam = cm.gameObject.AddComponent<EvKamerasi>(); evKam.cm = cm;
            // kamera görüntüsü (tasarım G): balık gözü, renk ayarı, nötr hafif köşe kararması
            var hacim = new GameObject("KameraEfekti").AddComponent<Volume>(); hacim.isGlobal = true;
            hacim.sharedProfile = KameraProfili();

            // ---- Arayüz tuvali
            var tuval = TuvalKur("Arayuz", RenderMode.ScreenSpaceOverlay, 10);
            var guvenli = Bos2("Guvenli", tuval.transform); Doldur(guvenli); guvenli.gameObject.AddComponent<GuvenliAlan>();
            var anaEkran = Bos2("AnaEkran", guvenli); Doldur(anaEkran);
            var bolumEkrani = Bos2("BolumEkrani", guvenli); Doldur(bolumEkrani);
            var bitisEkrani = Bos2("BitisEkrani", tuval.transform); Doldur(bitisEkrani);
            var kazaEkrani = Bos2("KazaEkrani", tuval.transform); Doldur(kazaEkrani);
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            var menuArka = MenuArkaPlanKur(tuval.transform);
            var harita = HaritaKur(guvenli, AssetDatabase.LoadAssetAtPath<BolumListesi>(Kok + "/Resources/BolumListesi.asset"));
            Color beyaz = Color.white;

            // ===== ANA EKRAN (tur1 · C) =====
            var kalpler = Kece(anaEkran, "Kalpler", ay.kiremit, new Vector2(350, 100), UstSol, new Vector2(36 + 175, -30 - 50), 50);
            var kalpResim = new Image[5];
            for (int i = 0; i < 5; i++) kalpResim[i] = Simge(kalpler, "Kalp" + i, "kalp", 54, new Vector2(-116 + i * 58, 2), beyaz);
            var yildizR = Kece(anaEkran, "Yildizlar", ay.camgobegi, new Vector2(210, 100), UstSag, new Vector2(-36 - 105, -80), 50);
            Simge(yildizR, "Yildiz", "yildiz3B", 64, new Vector2(-48, 2), Color.white);
            var yildizSayi = Yazi(yildizR, "Sayi", null, "7", 58, beyaz, true, new Vector2(30, 0), new Vector2(100, 80));
            var anaYildizD = YildizSayacDugmesi(yildizR); // dokununca yıldız dükkânı (2026-12-21)
            // ipucu sayacı (2026-12-15, kullanıcı): yıldızın solunda; dokununca ipucu dükkânı açılır
            var ipucuR = Kece(anaEkran, "Ipucular", ay.hardal, new Vector2(210, 100), UstSag, new Vector2(-36 - 210 - 24 - 105, -80), 50);
            Simge(ipucuR, "Ampul", "ampul", 60, new Vector2(-48, 2), beyaz);
            var anaIpucuSayi = Yazi(ipucuR, "Sayi", null, "3", 58, beyaz, true, new Vector2(30, 0), new Vector2(100, 80));
            var anaIpucuD = DugmeYap(ipucuR, false);
            // ana menü tur4 · A "Pano ve pencere" (kullanıcı seçimi 2026-12-13): logo panosu, altında odaya açılan dikişli pencere
            // resmî oyun logosu (kullanıcı kararı 2026-12-17/18): şeffaf keçe-ahşap logo, panosuz
            var logoSpr = AssetDatabase.LoadAssetAtPath<Sprite>($"{Kok}/Arayuz/Doku/Logo_MischiefAtHome.png");
            var logo = Resim(anaEkran, "Logo", logoSpr, Color.white, Vector2.zero, new Vector2(560, 255)).rectTransform;
            Yerlestir(logo, UstOrta, new Vector2(0, -275), new Vector2(560, 255));
            var (pencereResim, pencereKam) = PencereKur(anaEkran);
            var oyna = Kece(anaEkran, "OynaDugmesi", ay.turuncu, new Vector2(760, 230), AltOrta, new Vector2(0, 430), 115);
            Yazi(oyna, "Yazi", "ana.oyna", "OYNA", 110, beyaz, true, new Vector2(0, 22), new Vector2(600, 120));
            var oynaAlt = Yazi(oyna, "Alt", null, "Seviye 1", 48, new Color(1, 1, 1, 0.92f), false, new Vector2(0, -60), new Vector2(500, 60));
            var oynaD = DugmeYap(oyna, true);
            // Bölümler, Günlük, Sandık, Ayarlar: SahneKurucu.Gunluk.cs (2026-12-14)

            // ===== BÖLÜM İÇİ =====
            var durdur = YuvarlakDugme(bolumEkrani, "DurdurDugmesi", ay.mor, "dur", 130, UstSol, new Vector2(36 + 65, -80));
            var bolumR = Kece(bolumEkrani, "BolumRozet", ay.kahve, new Vector2(300, 100), UstOrta, new Vector2(0, -80), 50);
            var bolumYazi = Yazi(bolumR, "Yazi", null, "Seviye 1", 52, beyaz, true, Vector2.zero, new Vector2(260, 80));
            var canR = Kece(bolumEkrani, "Can", ay.kiremit, new Vector2(190, 100), UstSag, new Vector2(-36 - 95, -80), 50);
            Simge(canR, "Kalp", "kalp", 54, new Vector2(-36, 2), beyaz);
            var canSayi = Yazi(canR, "Sayi", null, "5", 56, beyaz, true, new Vector2(34, 0), new Vector2(80, 80));
            // yakınlaştırma göstergesi (2026-12-15 simetri): sağ üstte, durdur düğmesinin aynası (130'luk yuvarlak); dokununca 1x'e döner.
            // Kenar payı her yerde 36: durdur, zoom, ipucu ve kamera köşe çizgilerinin dış kenarı aynı hizada.
            var zoomR = Kece(bolumEkrani, "Zoom", new Color(0.38f, 0.25f, 0.15f, 0.55f), new Vector2(130, 130), UstSag, new Vector2(-36 - 65, -80), 65);
            var zk = zoomR.GetComponent<Kece>(); zk.dikis = false; zk.Kur();
            var zoomYazi = Yazi(zoomR, "Yazi", null, "1.0x", 40, beyaz, true, Vector2.zero, new Vector2(116, 60));
            var zoomD = DugmeYap(zoomR, false);
            // görev kartı (2026-12-21): üst kenarı KAYIT/oda rozetlerinin 24 birim altında, orta eksende; asıl ölçüyü OyunAkisi.GorevOlc
            // yazıdan hesaplar (kart yazıya göre daralır/uzar, simge 84, yazı 42 pt ve en az 34 pt, kenar payları eşit)
            var hedef = Kece(bolumEkrani, "Hedef", ay.krem, new Vector2(OyunAkisi.GorevTamGenis, OyunAkisi.GorevKucuk), UstOrta, new Vector2(0, -(OyunAkisi.GorevUst + OyunAkisi.GorevKucuk * 0.5f)), 45);
            DikisRengi(hedef, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var gorevSimge = Simge(hedef, "Simge", "vazo", 84, new Vector2(OyunAkisi.GorevSimgeTamX, 0), ay.turuncu);
            var gorevYazi = Yazi(hedef, "Gorev", null, "Vazoyu rafa kaldır!", 42, ay.yaziKahve, true, new Vector2(53, 0), new Vector2(778, 110));
            gorevYazi.textWrappingMode = TextWrappingModes.Normal; gorevYazi.fontSizeMin = 24; // uzun dillerde kesilmesin (2026-12-14) gorevYazi.lineSpacing = -18;
            var ipucu = YuvarlakDugme(bolumEkrani, "IpucuDugmesi", ay.hardal, "ampul", 186, AltSag, new Vector2(-36 - 93, 150));
            var rozet = Kece(ipucu.transform, "Rozet", beyaz, new Vector2(74, 74), Orta, new Vector2(64, 64), 37);
            var rk = rozet.GetComponent<Kece>(); rk.dikis = false; rk.golgeKayma = 5; rk.Kur();
            var ipucuSayi = Yazi(rozet, "Sayi", null, "2", 46, new Color(0.78f, 0.25f, 0.16f), true, new Vector2(0, 2), new Vector2(64, 64));

            // ===== BÖLÜM TAMAM =====
            var karartma = Resim(bitisEkrani, "Karartma", null, new Color(0.16f, 0.10f, 0.07f, 0f), Vector2.zero, Vector2.zero);
            Doldur(karartma.rectTransform); karartma.raycastTarget = true;
            // 2026-12-14: sıralama şeridi için 120 uzadı; 2026-12-15: sandık çubuğu için 140 daha (üst kenar yerinde, aşağı uzar)
            var panel = Kece(bitisEkrani, "Panel", ay.krem, new Vector2(860, 1340), Orta, new Vector2(0, -110), 70);
            DikisRengi(panel, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var serit = Kece(panel, "Serit", ay.turuncu, new Vector2(700, 170), Orta, new Vector2(0, 670), 85);
            var bitisBaslik = Yazi(serit, "Yazi", null, "Harika!", 104, beyaz, true, new Vector2(0, 4), new Vector2(620, 140)); // kodla yazılır (bonusta "Bonus!")
            var yildizlar = new RectTransform[3];
            for (int i = 0; i < 3; i++)
            {
                float b = i == 1 ? 270 : 220;
                var y = Bos2("Yildiz" + i, panel); y.sizeDelta = new Vector2(b, b);
                y.anchoredPosition = new Vector2((i - 1) * 250, i == 1 ? 370 : 330); y.localEulerAngles = new Vector3(0, 0, (1 - i) * 12);
                Simge(y, "Yuz", "yildiz3B", b * 1.08f, new Vector2(0, -4), Color.white); // parlak 3B (gölge, kenar, parlama resimde)
                yildizlar[i] = y;
            }
            // bedel rozeti (2026-12-15): bedelli çözümde sönük yıldızın sağ altında harcanan eşyanın simgesi (kodla yerleşir)
            var bedelRoz = Kece(panel, "BedelRozet", ay.kiremit, new Vector2(96, 96), Orta, Vector2.zero, 48);
            var brk = bedelRoz.GetComponent<Kece>(); brk.golgeKayma = 4; brk.Kur();
            var bedelSimge = Simge(bedelRoz, "Simge", "ruj", 58, Vector2.zero, beyaz);
            bedelRoz.gameObject.SetActive(false);
            var bitisYazi = Yazi(panel, "Aciklama", null, "Vazo kurtarıldı!", 54, ay.yaziKahve, true, new Vector2(0, 170), new Vector2(720, 96));
            bitisYazi.textWrappingMode = TextWrappingModes.Normal; bitisYazi.fontSizeMin = 26; bitisYazi.lineSpacing = -18;
            // Temiz ev satırı: kırık yoksa "Ev pırıl pırıl!", varsa kırılan eşya sayısı (2026-12-13)
            // bedel satırı iki satıra kadar sığar (2026-12-15)
            var faturaYazi = Yazi(panel, "Fatura", null, "Ev pırıl pırıl!", 40, ay.yaziKahve, true, new Vector2(0, 80), new Vector2(720, 86));
            faturaYazi.textWrappingMode = TextWrappingModes.Normal; faturaYazi.fontSizeMin = 26; faturaYazi.lineSpacing = -10;
            var odul = Kece(panel, "Odul", ay.camgobegi, new Vector2(260, 104), Orta, new Vector2(0, -16), 52);
            Simge(odul, "Yildiz", "yildiz3B", 66, new Vector2(-56, 2), Color.white);
            var odulMiktar = Yazi(odul, "Miktar", null, "+3", 58, beyaz, true, new Vector2(36, 0), new Vector2(120, 80));
            // haftalık sıralama şeridi (tur8): "+240 haftalık puan · sıran 15 → 12"
            // sandık çubuğu (2026-12-15): solda sandık, sağda yıldız (simetrik), ortada dolan çubuk ve "12/15"
            var sndSerit = Kece(panel, "SandikSeridi", ay.hardal, new Vector2(700, 84), Orta, new Vector2(0, -112), 42);
            var sndSk = sndSerit.GetComponent<Kece>(); sndSk.dikis = false; sndSk.golgeKayma = 4; sndSk.Kur();
            Simge(sndSerit, "Sandik", "sandik", 72, new Vector2(-300, 2), beyaz); // sandık simgesi ince çizimli: yıldızla aynı görsel ağırlıkta olsun
            Simge(sndSerit, "Yildiz", "yildiz3B", 62, new Vector2(300, 2), Color.white);
            var sndYuva = Kece(sndSerit, "Yuva", new Color(0.45f, 0.32f, 0.20f, 0.45f), new Vector2(500, 48), Orta, Vector2.zero, 24);
            var syk = sndYuva.GetComponent<Kece>(); syk.dikis = false; syk.golge = false; syk.Kur();
            // dolgu: soldan büyüyen yuvarlak uçlu keçe şerit (genişliği kodla)
            var sndDolgu = Resim(sndYuva, "Dolgu", ay.keceSprite, ay.krem, Vector2.zero, new Vector2(250, 40));
            sndDolgu.type = Image.Type.Sliced; sndDolgu.pixelsPerUnitMultiplier = 5.2f; // köşe 104/5,2 = 20 px = yüksekliğin yarısı: tam kapsül (2,4 iken köşe sığmayıp yamuk oval oluyordu) sndDolgu.raycastTarget = false;
            var sdr = sndDolgu.rectTransform; sdr.anchorMin = sdr.anchorMax = new Vector2(0f, 0.5f); sdr.pivot = new Vector2(0f, 0.5f); sdr.anchoredPosition = new Vector2(4f, 0f);
            var sndYazi = Yazi(sndYuva, "Yazi", null, "12/15", 38, ay.yaziKahve, true, new Vector2(0, 2), new Vector2(300, 48)); sndYazi.fontSizeMin = 24;
            var sirSerit = Kece(panel, "SiralamaSeridi", ay.kahve, new Vector2(700, 84), Orta, new Vector2(0, -212), 42);
            var sirSk = sirSerit.GetComponent<Kece>(); sirSk.dikis = false; sirSk.golgeKayma = 4; sirSk.Kur();
            Simge(sirSerit, "Kupa", "kupa", 52, new Vector2(-300, 2), ay.hardal);
            var sirSeritY = Yazi(sirSerit, "Yazi", null, "+240 haftalık puan · sıran 15 → 12", 36, beyaz, true, new Vector2(0, 2), new Vector2(540, 70)); // kupa ve okun tam ortası
            sirSeritY.fontSizeMin = 20;
            var sirSeritOk = Simge(sirSerit, "Ok", "asagi", 44, new Vector2(300, 2), new Color(0.55f, 0.78f, 0.45f));
            sirSeritOk.rectTransform.localEulerAngles = new Vector3(0, 0, 180f); sirSeritOk.gameObject.SetActive(false);
            var devam = Kece(panel, "DevamDugmesi", ay.turuncu, new Vector2(600, 190), Orta, new Vector2(0, -395), 95);
            Yazi(devam, "Yazi", "bitis.devam", "DEVAM", 92, beyaz, true, new Vector2(0, 4), new Vector2(500, 120));
            var devamD = DugmeYap(devam, true);
            var tekrar = YuvarlakDugme(panel, "TekrarDugmesi", ay.camgobegi, "tekrar", 160, Orta, new Vector2(-120, -575));
            var evD = YuvarlakDugme(panel, "EvDugmesi", ay.mor, "ev", 160, Orta, new Vector2(120, -575));
            var konfetiT = Bos2("Konfeti", bitisEkrani); konfetiT.anchoredPosition = new Vector2(0, -100);
            var konfeti = konfetiT.gameObject.AddComponent<KeceKonfeti>();

            // ===== KAZA (komik kaza sonrası: Eyvah! + tekrar dene) =====
            var kazaKarartma = Resim(kazaEkrani, "Karartma", null, new Color(0.16f, 0.10f, 0.07f, 0f), Vector2.zero, Vector2.zero);
            Doldur(kazaKarartma.rectTransform); kazaKarartma.raycastTarget = true;
            var kazaPanel = Kece(kazaEkrani, "Panel", ay.krem, new Vector2(820, 720), Orta, new Vector2(0, 40), 70);
            DikisRengi(kazaPanel, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var kazaSerit = Kece(kazaPanel, "Serit", ay.kiremit, new Vector2(640, 160), Orta, new Vector2(0, 360), 80);
            // bedava ipucu satırı (2026-12-15, takılma yardımı): Tekrar dene'nin altında, aynı biçimde (kodla gösterilir, pano uzar)
            var kazaIpucu = Kece(kazaPanel, "IpucuDugmesi", ay.hardal, new Vector2(600, 140), Orta, new Vector2(0, -200), 70);
            Simge(kazaIpucu, "Simge", "ampul", 72, new Vector2(-190, 0), beyaz);
            var kazaIpucuY = Yazi(kazaIpucu, "Yazi", "kaza.bedavaIpucu", "Bedava ipucu", 60, beyaz, true, new Vector2(50, 4), new Vector2(400, 100)); kazaIpucuY.fontSizeMin = 30;
            var kazaIpucuD = DugmeYap(kazaIpucu, true);
            kazaIpucu.gameObject.SetActive(false);
            Yazi(kazaSerit, "Yazi", "kaza.baslik", "Eyvah!", 100, beyaz, true, new Vector2(0, 4), new Vector2(560, 130));
            var kazaYazi = Yazi(kazaPanel, "Aciklama", null, "Vazo top oldu: gol!", 60, ay.yaziKahve, true, new Vector2(0, 130), new Vector2(680, 200));
            kazaYazi.textWrappingMode = TextWrappingModes.Normal; kazaYazi.fontSizeMin = 40;
            var kazaTekrar = Kece(kazaPanel, "TekrarDugmesi", ay.turuncu, new Vector2(600, 180), Orta, new Vector2(0, -120), 90);
            Simge(kazaTekrar, "Simge", "tekrar", 80, new Vector2(-190, 0), beyaz);
            Yazi(kazaTekrar, "Yazi", "kaza.tekrar", "Tekrar dene", 74, beyaz, true, new Vector2(50, 4), new Vector2(400, 110));
            var kazaTekrarD = DugmeYap(kazaTekrar, true);
            var kazaEv = YuvarlakDugme(kazaPanel, "EvDugmesi", ay.mor, "ev", 140, Orta, new Vector2(0, -330));

            // ---- Sistem
            var sistem = new GameObject("Sistem");
            var dok = sistem.AddComponent<Dokunma>();
            dok.dunyaKamera = anaKam; dok.evKamerasi = evKam;
            // eşya taşırken kenar dönüşünün yön oku (2026-12-13): koyu kahve, arayüzün üstünde, dokunmayı kesmez
            var kenarOku = Simge(tuval.transform, "KenarOku", "asagi", 120, Vector2.zero, new Color(ay.yaziKahve.r, ay.yaziKahve.g, ay.yaziKahve.b, 0.8f));
            kenarOku.raycastTarget = false; kenarOku.enabled = false; dok.kenarOku = kenarOku;
            var yon = sistem.AddComponent<BolumYoneticisi>(); yon.bolumKok = bolumKok; yon.cocuk = cocuk; yon.yolHaritasi = yolHaritasi;
            yon.evKamerasi = evKam; yon.gunes = isik; yon.agirCekimEfekti = AgirCekimEfektiKur();
            var akis = sistem.AddComponent<OyunAkisi>();
            akis.yonetici = yon; akis.evKamerasi = evKam; akis.kameraFiltresi = FiltreKur(); yon.kameraFiltresi = akis.kameraFiltresi;
            akis.pencereResim = pencereResim; akis.pencereKamYazi = pencereKam;
            akis.anaEkran = anaEkran; akis.oynaDugmesi = oynaD; akis.oynaAltYazi = oynaAlt; akis.yildizSayisi = yildizSayi; akis.anaYildizDugmesi = anaYildizD; akis.anaIpucuSayisi = anaIpucuSayi; akis.anaIpucuDugmesi = anaIpucuD; akis.kalpler = kalpResim;
            akis.bolumEkrani = bolumEkrani; akis.durdurDugmesi = durdur; akis.bolumYazisi = bolumYazi; akis.canSayisi = canSayi;
            akis.gorevKarti = DugmeYap(hedef, false); // dokununca görev yazısı yeniden açılır
            akis.gorevYazisi = gorevYazi; akis.gorevSimge = gorevSimge; akis.ipucuDugmesi = ipucu; akis.ipucuSayisi = ipucuSayi;
            akis.siralamaSerit = sirSerit; akis.siralamaSeritYazi = sirSeritY; akis.siralamaSeritOk = sirSeritOk;
            akis.bitisEkrani = bitisEkrani; akis.karartma = karartma; akis.bitisPaneli = panel; akis.bitisYazisi = bitisYazi; akis.faturaYazisi = faturaYazi;
            akis.zoomYazisi = zoomYazi; akis.zoomDugmesi = zoomD;
            akis.yildizlar = yildizlar; akis.odul = odul; akis.odulMiktar = odulMiktar;
            akis.devamDugmesi = devamD; akis.tekrarDugmesi = tekrar; akis.evDugmesi = evD; akis.konfeti = konfeti; akis.bitisSerit = serit; akis.bitisBaslik = bitisBaslik;
            akis.kazaEkrani = kazaEkrani; akis.kazaKarartma = kazaKarartma; akis.kazaPaneli = kazaPanel; akis.kazaYazisi = kazaYazi;
            akis.kazaTekrarDugmesi = kazaTekrarD; akis.kazaEvDugmesi = kazaEv; akis.kazaIpucuDugmesi = kazaIpucuD; akis.kazaSerit = kazaSerit;
            akis.sandikSerit = sndSerit; akis.sandikSeritDolgu = sndDolgu; akis.sandikSeritYazi = sndYazi;
            akis.bitisBedelRozet = bedelRoz; akis.bitisBedelSimge = bedelSimge;
            akis.menuArkaPlan = menuArka; akis.harita = harita; akis.dunyaKamera = anaKam;
            akis.kameraFiltresi.kameraEfekti = hacim;
            PanellerKur(tuval.transform, akis);
            GunlukKur(tuval.transform, akis, anaEkran);
            AlbumKur(tuval.transform, akis, (RectTransform)harita.transform); // albüm rozeti Bölümler ekranında (2026-12-15)
            YakinBakisKur(tuval.transform, akis, isik, anaKam); // yakından bak (2026-12-14)
            var sd = sistem.AddComponent<Saydamlastirici>(); sd.kamera = anaKam; sd.hedefler = new[] { cocuk.bas };
            AltTuvallerKur(tuval.transform, akis, harita);
            ArayuzDokunmaSadele();


            EditorSceneManager.SaveScene(sahne, SahneYolu);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(SahneYolu, true) };
            DikeyEkran();
            Debug.Log("[Kurucu] Sahne kuruldu: " + SahneYolu);
        }

        /// Ağır çekim görüntüsü: renk solar, kenar kararır, hafif sıcak ton (ağırlık 0 → kapalı).
        static Volume AgirCekimEfektiKur()
        {
            var v = new GameObject("AgirCekimEfekti").AddComponent<Volume>(); v.isGlobal = true; v.priority = 5; v.weight = 0f;
            v.sharedProfile = AgirCekimProfili();
            return v;
        }

        /// Ağır çekim profili (kamera tasarımı G, 2026-12-14): renk solmaz; gerilim yalnız biraz daha koyu, nötr kenar kararmasıyla.
        /// Renk ayarı (ColorAdjustments) bilerek yok: olsaydı öncelik 5 sahnenin +35 doygunluğunu geri çekerdi.
        static VolumeProfile AgirCekimProfili()
        {
            var p = ScriptableObject.CreateInstance<VolumeProfile>();
            var vi = p.Add<Vignette>(); vi.intensity.Override(0.34f); vi.smoothness.Override(0.55f); vi.color.Override(new Color(0.05f, 0.045f, 0.04f));
            AssetDatabase.DeleteAsset(Kok + "/Sahneler/AgirCekimEfekti.asset");
            ProfilKaydet(p, Kok + "/Sahneler/AgirCekimEfekti.asset");
            return p;
        }

        /// Kamera görüntüsü (tasarım G, 2026-12-14): balık gözü + sahneye renk ayarı (keçe renkleri canlı, ten ve tahta doğal) + nötr hafif kenar kararması.
        /// Kumlanma yok. Gece görüşü hacmi (öncelik 6) doygunluğu -100'e çekip bunu ezer.
        static VolumeProfile KameraProfili()
        {
            var profil = ScriptableObject.CreateInstance<VolumeProfile>();
            var bal = profil.Add<LensDistortion>(); bal.intensity.Override(0.14f); bal.scale.Override(1.03f); // 2026-12-13 telefon testi: filtre yarıya indi (göz yoruyordu)
            var ca = profil.Add<ColorAdjustments>(); ca.saturation.Override(KameraDoygunluk); ca.contrast.Override(KameraKontrast); ca.postExposure.Override(KameraPoz);
            var vin = profil.Add<Vignette>(); vin.intensity.Override(0.2f); vin.smoothness.Override(0.5f); vin.color.Override(new Color(0.05f, 0.045f, 0.04f));
            AssetDatabase.DeleteAsset(Kok + "/Sahneler/KameraEfekti.asset");
            ProfilKaydet(profil, Kok + "/Sahneler/KameraEfekti.asset");
            return profil;
        }
        const float KameraDoygunluk = 35f, KameraKontrast = 12f, KameraPoz = 0.05f;

        /// Kamera rozeti stili (tasarım A/G): yarı saydam koyu hap, dikişsiz, gölgesiz; yazı beyaz.
        static void RozetStili(RectTransform r)
        {
            var k = r.GetComponent<Yaramaz.Kece>(); if (k == null) return;
            k.renk = RozetRengi; k.dikis = false; k.golge = false; k.Kur();
        }
        static readonly Color RozetRengi = new(0.157f, 0.11f, 0.078f, 0.55f);

        /// Kurulu sahneye kamera tasarımı G'yi uygular (tam yeniden kurulum gerekmeden): hacim profilleri, sıcak ton kapalı,
        /// tarama çizgisi kaldırılır, rozetler yarı saydam hap olur. Yeni kurulum FiltreKur/KameraProfili ile zaten aynısını yapar.
        [MenuItem("Yaramaz/Kamera görünümü (G) uygula")]
        public static void KameraGorunumuG()
        {
            var sahne = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (sahne.path != SahneYolu) { Debug.LogWarning("[Kurucu] Önce oyun sahnesini aç: " + SahneYolu); return; }
            foreach (var v in Object.FindObjectsByType<Volume>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (v.name == "KameraEfekti") v.sharedProfile = KameraProfili();
                else if (v.name == "AgirCekimEfekti") v.sharedProfile = AgirCekimProfili();
                EditorUtility.SetDirty(v);
            }
            var f = Object.FindFirstObjectByType<KameraFiltresi>(FindObjectsInactive.Include);
            if (f != null)
            {
                var tuval = f.transform.parent;
                var ton = tuval.Find("SicakTon")?.GetComponent<Image>(); if (ton != null) ton.color = SicakTonRengi;
                var tr = tuval.Find("Tarama"); if (tr != null) Object.DestroyImmediate(tr.gameObject);
                f.tarama = null;
                foreach (var ad in new[] { "KayitRozeti", "KameraRozeti" }) if (f.transform.Find(ad) is RectTransform r) RozetStili(r);
                EditorUtility.SetDirty(f);
            }
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("[Kurucu] Kamera görünümü G uygulandı");
        }
        static readonly Color SicakTonRengi = new(1f, 0.74f, 0.48f, 0f); // gündüz görünmez; GeceModu bundan serin griye geçip geri döner

        /// Hacim profili ve bileşenleri tek dosyada kaydedilir (bileşenler alt varlık olmazsa yeniden açılışta/derlemede kaybolur).
        static void ProfilKaydet(VolumeProfile p, string yol)
        {
            AssetDatabase.CreateAsset(p, yol);
            foreach (var b in p.components) { b.name = b.GetType().Name; AssetDatabase.AddObjectToAsset(b, p); }
            EditorUtility.SetDirty(p); AssetDatabase.SaveAssets();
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
            // kamera tasarımı G (2026-12-14): ekranı soldurmayan ince krem köşeler + yarı saydam koyu hap rozetler.
            // Sıcak ton katmanı gündüz görünmez (yalnız gece görüşünde serin griye döner), tarama çizgisi yok.
            var ay = ArayuzAyarlari.Ornek;
            var tuval = TuvalKur("KameraFiltresi", RenderMode.ScreenSpaceOverlay, 5);
            Object.DestroyImmediate(tuval.GetComponent<GraphicRaycaster>()); // süs tuvali dokunuş almaz (performans paketi 4)
            var ton = Resim(tuval.transform, "SicakTon", null, SicakTonRengi, Vector2.zero, Vector2.zero); Doldur(ton.rectTransform);
            var g = Bos2("Guvenli", tuval.transform); Doldur(g); g.gameObject.AddComponent<GuvenliAlan>();
            // 2026-12-15 simetri: dış kenar 36 (düğmelerle aynı hiza); üstte durdur sırasının, altta ipucu düğmesinin ~25 px dışında
            const float kb = 150, yan = 36, ust = -170, alt = 270;
            foreach (var (capa, sx, sy, y) in new[] { (UstSol, 1, 1, ust), (UstSag, -1, 1, ust), (AltSol, 1, -1, alt), (AltSag, -1, -1, alt) })
            {
                var k = Resim(g, "Kose", Sprite_("Kose"), Color.white, Vector2.zero, new Vector2(kb, kb));
                var rt = k.rectTransform; rt.anchorMin = rt.anchorMax = capa; rt.pivot = new Vector2(0, 1);
                rt.anchoredPosition = new Vector2(sx * yan, y); rt.localScale = new Vector3(sx, sy, 1);
            }
            var f = g.gameObject.AddComponent<KameraFiltresi>();
            Color beyaz = Color.white;
            const float rozY = -233, rozB = 66;
            var kayitR = Kece(g, "KayitRozeti", ay.kahve, new Vector2(300, rozB), UstSol, new Vector2(64 + 150, rozY), rozB / 2f);
            RozetStili(kayitR);
            var nokta = Resim(kayitR, "KayitNoktasi", Sprite_("Kece"), new Color(0.88f, 0.31f, 0.23f), new Vector2(-108, 0), new Vector2(26, 26));
            nokta.type = Image.Type.Sliced; nokta.pixelsPerUnitMultiplier = 96f / 13f;
            AltTuval(nokta.transform); // sürekli yanıp söner: kendi tuvalinde (performans 2026-12-14)
            var kayit = Yazi(kayitR, "Kayit", "kamera.kayit", "KAYIT", 34, beyaz, true, new Vector2(-30, 2), new Vector2(120, 50));
            var saat = Yazi(kayitR, "Saat", null, "14:32", 34, beyaz, true, new Vector2(80, 2), new Vector2(100, 50));
            var adR = Kece(g, "KameraRozeti", ay.camgobegi, new Vector2(330, rozB), UstSag, new Vector2(-64 - 165, rozY), rozB / 2f);
            RozetStili(adR);
            var ad = Yazi(adR, "KameraAdi", "kamera.salon1", "SALON · KAM 1", 34, beyaz, true, new Vector2(0, 2), new Vector2(290, 50));
            var pz = Bos2("Parazit", tuval.transform); Doldur(pz);
            var raw = pz.gameObject.AddComponent<RawImage>(); raw.texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{Kok}/Arayuz/Doku/Parazit.png");
            raw.color = new Color(1, 1, 1, 0.8f); raw.raycastTarget = false;
            f.kayitNoktasi = nokta; f.saat = saat; f.kameraAdi = ad; f.parazit = raw;
            f.geceSimge = Sv8Simge("ay"); // gece görüşü rozeti (2026-12-14)
            f.anneSimge = Sprite_("Simgeler/anne"); // anne geliyor rozetinin portresi (2026-12-15)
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

        /// Arayüzü alt tuvallere böler (performans denetimi 2026-12-14): her ekran/pano ve sürekli canlanan her öğe (nabız atan
        /// düğme, harita işareti, takvim halkası, konfeti, kenar oku, "Ver!" rozeti) kendi tuvalinde yeniden çizilir; bir öğe
        /// kıpırdayınca bütün arayüz yeniden kurulmaz. Sıralama devralınır (overrideSorting kapalı): çizim sırası aynı kalır.
        static void AltTuvallerKur(Transform tuval, OyunAkisi akis, HaritaEkrani harita)
        {
            string[] ekranlar = { "AnaEkran", "BolumEkrani", "HaritaEkrani", "BitisEkrani", "KazaEkrani", "DuraklatEkrani", "AyarlarEkrani",
                "EmekEkrani", "TakvimEkrani", "KutuAcilisi", "DukkanEkrani", "TeklifEkrani", "PuanEkrani", "SiralamaEkrani", "VerRozeti", "SurukleOgretici", "Bildirim", "KenarOku", "YakinBakis" };
            foreach (var ad in ekranlar) { var t = Bul(tuval, ad); if (t != null) AltTuval(t); else Debug.LogWarning("[Kurucu] alt tuval için yok: " + ad); }
            foreach (var d in tuval.GetComponentsInChildren<KeceDugme>(true)) if (d.nabiz) AltTuval(d.transform);
            foreach (var k in tuval.GetComponentsInChildren<KeceKonfeti>(true)) AltTuval(k.transform);
            // harita işaretinin alt tuvali içerik prefabında (HaritaKur)
            if (akis.takvimHalka != null) foreach (var h in akis.takvimHalka) if (h != null) AltTuval(h.transform);
            if (akis.takvimKutu != null) foreach (var k in akis.takvimKutu) if (k != null) AltTuval(k);
            if (akis.teklifRozeti != null) AltTuval(akis.teklifRozeti);
        }

        static Transform Bul(Transform ust, string ad)
        {
            foreach (var t in ust.GetComponentsInChildren<Transform>(true)) if (t.name == ad) return t;
            return null;
        }

        /// Nesneye iç içe tuval ekler; altında dokunulabilir (raycastTarget) bir öğe varsa kendi GraphicRaycaster'ı da olur
        /// (iç tuvalin öğelerini üst tuvalin ışın atıcısı görmez).
        static void AltTuval(Transform t)
        {
            var go = t.gameObject;
            if (go.GetComponent<Canvas>() != null) return;
            var ust = t.parent != null ? t.parent.GetComponentInParent<Canvas>(true) : null;
            var c = go.AddComponent<Canvas>(); c.overrideSorting = false;
            if (ust != null) c.additionalShaderChannels = ust.rootCanvas.additionalShaderChannels;
            bool dokunma = false;
            foreach (var g in go.GetComponentsInChildren<Graphic>(true)) if (g.raycastTarget) { dokunma = true; break; }
            if (dokunma) go.AddComponent<GraphicRaycaster>();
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
            var d = kece.gameObject.AddComponent<KeceDugme>(); d.nabiz = nabiz;
            var k = kece.GetComponent<Kece>(); if (k != null && k.Govde != null) k.Govde.raycastTarget = true;
            return d;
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

        /// Ana menü penceresi: krem keçe çerçeve içinde uygulama ikonundaki oda resmi (ortası, çerçevesi kırpılmış), dikiş,
        /// sol altta "SALON · KAM 1" kamera rozeti (yanıp sönen kayıt noktası KameraFiltresi'ndeki gibi değil, sabit).
        static (RawImage, TMP_Text) PencereKur(RectTransform anaEkran)
        {
            var ay = ArayuzAyarlari.Ornek;
            // logo ile OYNA arasını doldurur (uzun ekranlarda boşluk kalmasın): üstten 420, alttan 570 piksel pay
            var cer = Kece(anaEkran, "Pencere", ay.krem, new Vector2(960, 760), UstOrta, Vector2.zero, 70);
            cer.anchorMin = new Vector2(0.5f, 0f); cer.anchorMax = new Vector2(0.5f, 1f);
            cer.offsetMin = new Vector2(-480f, 570f); // simetri (2026-12-15): alt boşluk da üstteki gibi 25 px cer.offsetMax = new Vector2(480f, -420f);
            DikisRengi(cer, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var r = Bos2("Resim", cer); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(40, 40); r.offsetMax = new Vector2(-40, -40);
            var ri = r.gameObject.AddComponent<RawImage>(); ri.raycastTarget = false;
            ri.color = new Color(0.36f, 0.27f, 0.21f); // canlı oda dokusu gelene kadar koyu (OyunAkisi.PencereCanli)
            var ic = Kece(cer, "IcDikis", new Color(1, 1, 1, 0f), new Vector2(856, 656), Orta, Vector2.zero, 40);
            ic.anchorMin = Vector2.zero; ic.anchorMax = Vector2.one; ic.offsetMin = new Vector2(52, 52); ic.offsetMax = new Vector2(-52, -52);
            var ick = ic.GetComponent<Kece>(); ick.golge = false; ick.Kur(); DikisRengi(ic, new Color(1, 1, 1, 0.75f));
            foreach (var g in ic.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            var roz = Kece(cer, "KameraRozeti", ay.camgobegi, new Vector2(330, 74), AltSol, new Vector2(62 + 165, 62 + 37), 37); // resmin sol ve alt kenarından eşit 22 px
            var rk = roz.GetComponent<Kece>(); rk.dikis = false; rk.golgeKayma = 4; rk.Kur();
            var nokta = Kece(roz, "Kayit", ay.kiremit, new Vector2(24, 24), Orta, new Vector2(-132, 0), 12);
            var nk = nokta.GetComponent<Kece>(); nk.dikis = false; nk.golge = false; nk.Kur();
            var kamYazi = Yazi(roz, "Yazi", null, "SALON · KAM 1", 36, Color.white, true, new Vector2(16, 2), new Vector2(260, 60)); kamYazi.fontSizeMin = 22;
            return (ri, kamYazi);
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

        /// Doku sprite olarak içe alınmamışsa (yeni üretilen simge: varsayılan "Default" tür) bir kez sprite'a çevrilir (2026-12-14).
        static Sprite Sprite_(string ad)
        {
            string yol = $"{Kok}/Arayuz/Doku/{ad}.png";
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
            if (sp == null && AssetImporter.GetAtPath(yol) is TextureImporter ti && ti.textureType != TextureImporterType.Sprite)
            { SpriteAyarlaYol(yol); sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol); }
            return sp;
        }

        static void SpriteAyarla(string ad, float kenar, bool dose, bool mip, float ppu = 100)
        {
            string yol = $"{Kok}/Arayuz/Doku/{ad}.png";
            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            if (ti == null) { Debug.LogWarning("[Kurucu] doku yok: " + yol); return; }
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = ppu; ti.mipmapEnabled = mip; ti.alphaIsTransparency = true;
            ti.wrapMode = dose ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            ti.textureCompression = TextureImporterCompression.Compressed; // varsayılan platform da sıkıştırılmış (performans paketi 3)
            MobilASTC(ti);
            var ayar = new TextureImporterSettings(); ti.ReadTextureSettings(ayar); ayar.spriteMeshType = SpriteMeshType.FullRect; ti.SetTextureSettings(ayar);
            ti.spriteBorder = new Vector4(kenar, kenar, kenar, kenar);
            ti.SaveAndReimport();
        }

        /// Telefonlarda ASTC 4x4 (en iyi kalite; 8 bit/piksel, RGBA32'nin dörtte biri; performans denetimi 2026-12-14). Masaüstü/editör sıkıştırmasız kalır.
        static void MobilASTC(TextureImporter ti)
        {
            foreach (var pl in new[] { "Android", "iPhone" })
            {
                var ps = ti.GetPlatformTextureSettings(pl);
                ps.overridden = true; ps.format = TextureImporterFormat.ASTC_4x4; ps.compressionQuality = 100;
                ps.maxTextureSize = Mathf.Max(ps.maxTextureSize, 2048);
                ti.SetPlatformTextureSettings(ps);
            }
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
            const string tr = "ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZabcçdefgğhıijklmnoöpqrsştuüvwxyz0123456789!?+-.,:%'\"()/&…·"; // Türkçe + İngilizce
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
