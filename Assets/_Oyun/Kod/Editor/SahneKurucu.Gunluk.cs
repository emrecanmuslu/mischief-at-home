using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Bağlılık ve gelir panoları (2026-12-14, kullanıcı kararları): ana menüde Günlük ve Sandık düğmeleri (dört yuvarlak düğme,
    /// simetrik), başlangıç paketi geri sayım rozeti; Günlük Hediye takvimi (7 kutu), ödül panosu, ipucu dükkânı, başlangıç
    /// paketi, puan isteği. Hepsi aynı keçe pano dilinde (krem panel, renkli şerit, sağ üstte kapat).
    /// </summary>
    public static partial class SahneKurucu
    {
        /// Günlük düğmesinin canlandırma parçaları (tur 13 · A "Fiyonklu kutu", kullanıcı kararı 2026-12-22; taslak
        /// Tasarim/UI_Taslaklar/tur13/gunluk_dugme.html, ölçüler taslağın SVG'sinden: simge içi 100 birim = 96 px, düğme 84 css px = 168 px).
        /// Hediye kutusu (krem gövde + kapak + fiyonk; sprite'lar Araclar/Arayuz/gunluk_dugme_sprite.py), takvim (mevcut "Simge"), ✓ rozeti,
        /// geri sayım hapı, halka, 3 parıltı, 6 keçe kırıntısı. Eski "dikkat" titremesi bu düğmede kalkar.
        static GunlukDugmeAni GunlukDugmeParcalari(KeceDugme gunluk, RectTransform nokta)
        {
            var ay = ArayuzAyarlari.Ornek; var g = (RectTransform)gunluk.transform;
            gunluk.dikkat = false; gunluk.nabiz = false;
            foreach (var ad in new[] { "Hediye", "Hale", "Tik", "Hap", "Parilti0", "Parilti1", "Parilti2", "Kirinti0", "Kirinti1", "Kirinti2", "Kirinti3", "Kirinti4", "Kirinti5" })
            { var e = g.Find(ad); if (e != null) Object.DestroyImmediate(e.gameObject); }
            foreach (var ad in new[] { "gunluk_govde", "gunluk_kapak", "gunluk_fiyonk", "gunluk_hale", "gunluk_kirinti" })
            { string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png"; if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol); }
            const float B = 0.96f; // svg birimi -> px
            CanvasGroup Cg(Component c) { if (!c.TryGetComponent<CanvasGroup>(out var cg)) cg = c.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false; return cg; }
            Image Parca(Transform ust, string ad, string sprite, Vector2 boyBirim, Vector2 pivot, Vector2 capa, Vector2 yer)
            {
                var t = Bos2(ad, ust); t.anchorMin = t.anchorMax = capa; t.pivot = pivot; t.sizeDelta = boyBirim * B; t.anchoredPosition = yer;
                var im = t.gameObject.AddComponent<Image>(); im.sprite = Sprite_("Simgeler/" + sprite); im.raycastTarget = false; im.preserveAspect = true;
                return im;
            }
            var takvim = g.Find("Simge") as RectTransform; Cg(takvim);
            // hale: düğme yüzünde krem halka (simgenin arkasında)
            var hale = Resim(g, "Hale", Sprite_("Simgeler/gunluk_hale"), new Color(1f, 0.965f, 0.87f, 0.9f), Vector2.zero, new Vector2(168, 168));
            hale.rectTransform.SetSiblingIndex(takvim.GetSiblingIndex()); Cg(hale);
            // hediye kutusu: kök 96x96 simge kutusu, eksen gövdenin altında (taslak "alt-kok")
            var hd = Bos2("Hediye", g); hd.anchorMin = hd.anchorMax = Orta; hd.sizeDelta = new Vector2(96, 96); hd.pivot = new Vector2(0.5f, 0.1f); hd.anchoredPosition = new Vector2(0, -38.4f);
            hd.SetSiblingIndex(takvim.GetSiblingIndex() + 1); Cg(hd);
            var govde = Parca(hd, "Govde", "gunluk_govde", new Vector2(70, 51), new Vector2(0.5f, 7f / 51f), Orta, new Vector2(0, -38.4f));
            var kapak = Parca(hd, "Kapak", "gunluk_kapak", new Vector2(82, 27), new Vector2(0.5f, 7f / 27f), Orta, new Vector2(0, -2.88f)); Cg(kapak);
            var fiyonk = Parca(kapak.transform, "Fiyonk", "gunluk_fiyonk", new Vector2(56, 32), new Vector2(0.5f, 6f / 32f), new Vector2(0.5f, 7f / 27f), new Vector2(0, 13f * B));
            // ✓ rozeti (sağ alt) ve geri sayım hapı (sağ üst, soldan büyür)
            var tik = Kece(g, "Tik", ay.camgobegi, new Vector2(48, 48), Orta, new Vector2(44, -44), 24);
            var tk = tik.GetComponent<Kece>(); tk.dikis = false; tk.golgeKayma = 2; tk.Kur();
            Simge(tik, "Isaret", "tik", 30, new Vector2(0, 1), Color.white);
            var hap = Kece(g, "Hap", ay.kahve, new Vector2(138, 48), Orta, new Vector2(4, 76), 24); hap.pivot = new Vector2(0f, 0.5f);
            var hk = hap.GetComponent<Kece>(); hk.dikis = false; hk.golgeKayma = 3; hk.Kur();
            var saat = Simge(hap, "Saat", "b5Saat", 26, Vector2.zero, Color.white); saat.rectTransform.anchorMin = saat.rectTransform.anchorMax = new Vector2(0f, 0.5f); saat.rectTransform.anchoredPosition = new Vector2(24, 0);
            var hy = Yazi(hap, "Sure", null, "8:42", 30, Color.white, true, Vector2.zero, new Vector2(96, 44));
            hy.rectTransform.anchorMin = hy.rectTransform.anchorMax = new Vector2(0f, 0.5f); hy.rectTransform.anchoredPosition = new Vector2(86, 2); hy.fontSizeMin = 20;
            foreach (var gr in tik.GetComponentsInChildren<Graphic>()) gr.raycastTarget = false;
            foreach (var gr in hap.GetComponentsInChildren<Graphic>()) gr.raycastTarget = false;
            nokta.SetAsLastSibling(); hap.SetAsLastSibling();
            // parıltılar (taslak .yil: düğme köşelerinde) ve keçe kırıntıları (ortadan dağılır)
            var par = new RectTransform[3]; var yerler = new[] { new Vector2(-52, 52), new Vector2(60, 68), new Vector2(-60, -36) };
            for (int i = 0; i < 3; i++) { var im = Resim(g, "Parilti" + i, Sprite_("Simgeler/parilti"), new Color(1f, 0.843f, 0.416f), yerler[i], new Vector2(32, 32)); par[i] = im.rectTransform; Cg(im); }
            var kv = new[] { new Color(0.784f, 0.376f, 0.29f), new Color(0.984f, 0.953f, 0.894f), new Color(0.373f, 0.58f, 0.533f), new Color(1f, 0.843f, 0.416f), new Color(0.49f, 0.416f, 0.659f), new Color(0.984f, 0.953f, 0.894f) };
            var kir = new RectTransform[6];
            for (int i = 0; i < 6; i++) { var im = Resim(g, "Kirinti" + i, Sprite_("Simgeler/gunluk_kirinti"), kv[i], Vector2.zero, new Vector2(22, 22)); kir[i] = im.rectTransform; Cg(im); }
            if (!g.TryGetComponent<GunlukDugmeAni>(out var ani)) ani = g.gameObject.AddComponent<GunlukDugmeAni>();
            ani.hediye = hd; ani.govde = govde.rectTransform; ani.kapak = kapak.rectTransform; ani.fiyonk = fiyonk.rectTransform; ani.takvim = takvim;
            ani.tik = tik; ani.hap = hap; ani.nokta = nokta; ani.hale = hale.rectTransform; ani.parilti = par; ani.kirinti = kir; ani.hapYazi = hy;
            // kurulum görünümü: bekliyor (takvim); oyun açılınca durum ayarlanır
            hd.localScale = Vector3.zero; tik.localScale = Vector3.one; hap.localScale = Vector3.one; hale.GetComponent<CanvasGroup>().alpha = 0;
            foreach (var p in par) p.localScale = Vector3.zero; foreach (var k in kir) k.localScale = Vector3.zero;
            return ani;
        }

        /// Var olan sahnedeki Günlük düğmesine yeni canlandırmayı kurar (tüm sahneyi yeniden kurmadan).
        [MenuItem("Yaramaz/Kur/Günlük düğmesi (A · fiyonklu kutu)")]
        static void GunlukDugmesiniKur()
        {
            var akis = Object.FindAnyObjectByType<OyunAkisi>(FindObjectsInactive.Include);
            if (akis == null || akis.gunlukDugmesi == null) { Debug.LogWarning("Günlük düğmesi bulunamadı"); return; }
            akis.gunlukAni = GunlukDugmeParcalari(akis.gunlukDugmesi, akis.gunlukNokta);
            EditorUtility.SetDirty(akis);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(akis.gameObject.scene);
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(akis.gameObject.scene);
        }

        static void GunlukKur(Transform tuval, OyunAkisi akis, RectTransform anaEkran)
        {
            var ay = ArayuzAyarlari.Ornek; Color beyaz = Color.white;
            foreach (var ad in new[] { "takvim", "sandik", "tik", "ampul", "oynat", "kalkan", "kalp", "kapat", "isin", "parilti", "kutu_hediyeGovde", "kutu_hediyeKapak", "kalpYuz_normal", "kalpYuz_mutlu", "kalpYuz_uzgun", "kupa", "asagi", "kamera" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol);
            }
            akis.sandikSprite = Sprite_("Simgeler/sandik"); akis.ampulSprite = Sprite_("Simgeler/ampul"); akis.takvimSprite = Sprite_("Simgeler/takvim");

            // ===== ANA MENÜ: dört yuvarlak düğme (simetrik), rozetler =====
            float[] xs = { -345f, -115f, 115f, 345f };
            var bolumler = YuvarlakDugme(anaEkran, "BolumlerDugmesi", ay.camgobegi, "harita", 168, AltOrta, new Vector2(xs[0], 205));
            var gunluk = YuvarlakDugme(anaEkran, "GunlukDugmesi", ay.hardal, "takvim", 168, AltOrta, new Vector2(xs[1], 205));
            var sandik = Kece(anaEkran, "SandikDugmesi", ay.kahve, new Vector2(168, 168), AltOrta, new Vector2(xs[2], 205), 84);
            Simge(sandik, "Simge", "sandik", 118, new Vector2(0, 4), beyaz);
            var sandikD = DugmeYap(sandik, false);
            var ayarlar = YuvarlakDugme(anaEkran, "AyarlarDugmesi", ay.mor, "cark", 168, AltOrta, new Vector2(xs[3], 205));
            void Ad(Component d, string anahtar, string metin) => Yazi(d.transform, "Ad", anahtar, metin, 38, ay.yaziKahve, false, new Vector2(0, -122), new Vector2(220, 50));
            Ad(bolumler, "ana.bolumler", "Bölümler"); Ad(gunluk, "ana.gunluk", "Günlük"); Ad(sandikD, "ana.sandik", "Sandık"); Ad(ayarlar, "ana.ayarlar", "Ayarlar");
            // Günlük: alınacak hediye varsa kırmızı nokta
            var nokta = Kece(gunluk.transform, "Nokta", ay.kiremit, new Vector2(56, 56), Orta, new Vector2(60, 60), 28);
            var nk = nokta.GetComponent<Kece>(); nk.dikis = false; nk.golgeKayma = 3; nk.Kur();
            Yazi(nokta, "Yazi", null, "!", 40, beyaz, true, new Vector2(0, 2), new Vector2(50, 50));
            // Sandık: ilerleme rozeti ("7/15", hazırsa "!")
            var sr = Kece(sandik, "Rozet", ay.hardal, new Vector2(110, 54), Orta, new Vector2(52, 66), 27);
            var srk = sr.GetComponent<Kece>(); srk.dikis = false; srk.golgeKayma = 3; srk.Kur();
            var srY = Yazi(sr, "Yazi", null, "0/15", 32, beyaz, true, new Vector2(0, 2), new Vector2(100, 50)); srY.fontSizeMin = 20;
            foreach (var g in nokta.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            akis.gunlukAni = GunlukDugmeParcalari(gunluk, nokta); // tur 13 · A fiyonklu kutu (2026-12-22)
            foreach (var g in sr.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            // Başlangıç paketi rozeti: pencerenin sağ üst köşesinde, hafif eğik, geri sayım
            // çiviye iple asılı, sallanır (tur7 · Başlangıç Paketi A): pivot üstte, ip ve çivi rozetin çocuğu
            var tr = Kece(anaEkran, "TeklifRozeti", ay.kiremit, new Vector2(300, 120), UstSag, new Vector2(-36 - 150, -470 + 60), 50); // sağ kenar payı her yerde 36
            tr.pivot = new Vector2(0.5f, 1f);
            Color ipRenk = new(0.42f, 0.29f, 0.23f);
            for (int t = -1; t <= 1; t += 2)
            {
                var ip = Resim(tr, "Ip" + (t < 0 ? "Sol" : "Sag"), null, ipRenk, new Vector2(t * 45, 83), new Vector2(5, 105));
                ip.rectTransform.localEulerAngles = new Vector3(0, 0, t * 58f); ip.rectTransform.SetAsFirstSibling(); ip.raycastTarget = false;
            }
            var civi = Kece(tr, "Civi", new Color(0.33f, 0.24f, 0.2f), new Vector2(26, 26), Orta, new Vector2(0, 112), 13);
            var cvk = civi.GetComponent<Kece>(); cvk.dikis = false; cvk.golgeKayma = 2; cvk.Kur();
            Yazi(tr, "Baslik", "teklif.rozet", "Teklif!", 44, beyaz, true, new Vector2(0, 20), new Vector2(260, 56));
            var trS = Yazi(tr, "Sure", null, "71:59:59", 32, new Color(1, 1, 1, 0.92f), true, new Vector2(0, -26), new Vector2(260, 44));
            var trD = DugmeYap(tr, true);
            tr.gameObject.SetActive(false);
            akis.bolumlerDugmesi = bolumler; akis.ayarlarDugmesi = ayarlar;
            akis.gunlukDugmesi = gunluk; akis.gunlukNokta = nokta; akis.sandikDugmesi = sandikD; akis.sandikRozet = sr; akis.sandikRozetYazi = srY;
            akis.teklifRozeti = tr; akis.teklifRozetSure = trS;
            _ = trD;

            // ===== ortak pano kalıbı =====
            (PanoRef, RectTransform) Pano(string ad, Vector2 boy, Color serit, string anahtar, string baslik, bool kapat, out KeceDugme kapatD)
            {
                var e = Bos2(ad, tuval); Doldur(e);
                var kar = Karartma(e);
                var p = Kece(e, "Panel", ay.krem, boy, Orta, Vector2.zero, 70);
                DikisRengi(p, PanoDikis);
                var s = Kece(p, "Serit", serit, new Vector2(Mathf.Min(640, boy.x - 160), 150), Orta, new Vector2(0, boy.y / 2f), 75);
                var sy = Yazi(s, "Yazi", anahtar, baslik, 84, beyaz, true, new Vector2(0, 4), new Vector2(Mathf.Min(560, boy.x - 240), 120)); sy.fontSizeMin = 44;
                kapatD = kapat ? YuvarlakDugme(p, "KapatDugmesi", ay.kiremit, "kapat", 120, Orta, new Vector2(boy.x / 2f - 50, boy.y / 2f - 40)) : null;
                e.gameObject.SetActive(false);
                return (new PanoRef { ekran = e, kar = kar, panel = p }, p);
            }
            TMP_Text Metin(RectTransform ust, string ad, string anahtar, string m, float boy, Color renk, Vector2 yer, Vector2 alan)
            {
                var y = Yazi(ust, ad, anahtar, m, boy, renk, true, yer, alan);
                y.textWrappingMode = TextWrappingModes.Normal; y.fontSizeMin = boy * 0.6f;
                return y;
            }
            (KeceDugme, TMP_Text) Dugme(RectTransform ust, string ad, Color renk, Vector2 boy, float y, string anahtar, string m, float yaziBoy, bool nabiz = false)
            {
                var k = Kece(ust, ad, renk, boy, Orta, new Vector2(0, y), boy.y / 2f);
                var t = Yazi(k, "Yazi", anahtar, m, yaziBoy, beyaz, true, new Vector2(0, 2), new Vector2(boy.x - 60, boy.y - 30)); t.fontSizeMin = yaziBoy * 0.55f;
                return (DugmeYap(k, nabiz), t);
            }

            // ===== GÜNLÜK HEDİYE TAKVİMİ =====
            var (takvim, tp) = Pano("TakvimEkrani", new Vector2(860, 1260), ay.hardal, "takvim.baslik", "Günlük Hediye", true, out var takvimKapat);
            var kutular = new RectTransform[7]; var miktar = new TMP_Text[7]; var adlar = new TMP_Text[7]; var tikler = new Image[7]; var videolar = new RectTransform[7]; var ampuller = new Image[7]; var halkalar = new Image[7];
            for (int i = 0; i < 7; i++)
            {
                bool yedi = i == 6;
                // üst sıra 4 kutu, alt sıra 2 kutu + geniş 7. gün (iki sıra da 740 genişlik, ortalı: simetrik)
                Vector2 yer = i < 4 ? new Vector2(-285 + i * 190, 340) : i < 6 ? new Vector2(-285 + (i - 4) * 190, 100) : new Vector2(190, 100);
                Vector2 boy = yedi ? new Vector2(360, 220) : new Vector2(170, 220);
                halkalar[i] = Resim(tp, "Halka" + i, Sprite_("Simgeler/parilti"), new Color(1f, 0.62f, 0.2f, 0f), yer, boy * 2.1f);
                halkalar[i].raycastTarget = false;
                var k = Kece(tp, "Kutu" + i, yedi ? ay.hardal : ay.camgobegi, boy, Orta, yer, 40);
                adlar[i] = Yazi(k, "Ad", null, $"{i + 1}. gün", 32, beyaz, true, new Vector2(0, 76), new Vector2(boy.x - 24, 44));
                ampuller[i] = Simge(k, "Simge", "ampul", yedi ? 104 : 84, new Vector2(yedi ? -60 : 0, 0), beyaz);
                miktar[i] = Yazi(k, "Miktar", null, "+1", yedi ? 60 : 44, beyaz, true, yedi ? new Vector2(70, 0) : new Vector2(0, -74), new Vector2(yedi ? 150 : 150, 56));
                tikler[i] = Simge(k, "Tik", "tik", 86, new Vector2(yedi ? -60 : 0, 0), new Color(1, 1, 1, 0.95f));
                var v = Kece(k, "Video", ay.mor, new Vector2(58, 58), Orta, new Vector2(boy.x / 2f - 4, boy.y / 2f - 4), 29);
                var vk = v.GetComponent<Kece>(); vk.dikis = false; vk.golgeKayma = 3; vk.Kur();
                Simge(v, "Simge", "oynat", 34, new Vector2(3, 0), beyaz);
                videolar[i] = v;
                kutular[i] = k;
            }
            var takvimBilgi = Metin(tp, "Bilgi", null, "Bir gün kaçırsan da takvim sıfırlanmaz.", 40, ay.yaziKahve, new Vector2(0, -90), new Vector2(720, 110));
            var (takvimAl, takvimAlY) = Dugme(tp, "AlDugmesi", ay.turuncu, new Vector2(640, 160), -260, null, "AL: +1 ipucu", 64, true);
            var (takvimIki, takvimIkiY) = Dugme(tp, "IkiKatDugmesi", ay.mor, new Vector2(640, 130), -440, null, "Reklam izle, 2 katı al", 46);
            Simge(takvimIki.transform, "Video", "oynat", 48, new Vector2(-262, 0), beyaz);
            var tiy = takvimIkiY.rectTransform; tiy.anchoredPosition = new Vector2(30, 2); tiy.sizeDelta = new Vector2(480, tiy.sizeDelta.y);
            akis.takvimPano = takvim; akis.takvimKutu = kutular; akis.takvimKutuMiktar = miktar; akis.takvimKutuAd = adlar;
            akis.takvimKutuTik = tikler; akis.takvimKutuVideo = videolar; akis.takvimKutuSimge = ampuller; akis.takvimHalka = halkalar;
            akis.takvimAlDugmesi = takvimAl; akis.takvimAlYazi = takvimAlY; akis.takvimIkiKatDugmesi = takvimIki; akis.takvimIkiKatYazi = takvimIkiY;
            akis.takvimKapat = takvimKapat; akis.takvimBilgi = takvimBilgi;

            // ===== KUTU AÇILIŞI (tur7 · A "Dokun, sars, patlat": sandık, takvim hediyesi, satın alım) =====
            foreach (var ad in new[] { "kutu_sandikGovde", "kutu_sandikKapak", "kutu_hediyeGovde", "kutu_hediyeKapak", "isin", "parilti", "el" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol);
            }
            var ka = Bos2("KutuAcilisi", tuval); Doldur(ka); ka.gameObject.AddComponent<CanvasGroup>();
            var kaKar = Resim(ka, "Karartma", null, new Color(0.13f, 0.08f, 0.05f, 0f), Vector2.zero, Vector2.zero);
            Doldur(kaKar.rectTransform); kaKar.raycastTarget = true;
            var isin = Resim(ka, "Isin", Sprite_("Simgeler/isin"), new Color(1f, 0.86f, 0.55f, 0f), new Vector2(0, 120), new Vector2(1500, 1500));
            var par = Resim(ka, "Parilti", Sprite_("Simgeler/parilti"), new Color(1f, 0.93f, 0.7f, 0f), new Vector2(0, 120), new Vector2(520, 520));
            var kutuK = Bos2("Kutu", ka); Yerlestir(kutuK, Orta, Vector2.zero, new Vector2(440, 420)); kutuK.gameObject.AddComponent<CanvasGroup>().blocksRaycasts = false;
            var golgeK = Resim(kutuK, "Golge", Sprite_("Simgeler/parilti"), new Color(0, 0, 0, 0.45f), new Vector2(0, -255), new Vector2(580, 90));
            var gv = Resim(kutuK, "Govde", Sprite_("Simgeler/kutu_sandikGovde"), Color.white, new Vector2(0, -100), new Vector2(520, 286));
            var cat = Resim(kutuK, "Catlak", Sprite_("Simgeler/parilti"), new Color(1f, 0.95f, 0.7f, 0f), new Vector2(0, 40), new Vector2(540, 110));
            var kp2 = Resim(kutuK, "Kapak", Sprite_("Simgeler/kutu_sandikKapak"), Color.white, new Vector2(0, 118), new Vector2(546, 221));
            _ = golgeK;
            var kaBaslik = Yazi(ka, "Baslik", null, "Yıldız sandığı!", 92, beyaz, true, new Vector2(0, 640), new Vector2(900, 130));
            var kaDokun = Yazi(ka, "Dokun", null, "Dokun! (3)", 70, beyaz, true, new Vector2(0, -380), new Vector2(800, 110));
            var kaEl = Simge(ka, "El", "el", 130, new Vector2(240, -230), beyaz);
            var kaOdul = Yazi(ka, "Odul", null, "+1 ipucu", 84, beyaz, true, new Vector2(0, -400), new Vector2(860, 200));
            kaOdul.textWrappingMode = TextWrappingModes.Normal; kaOdul.fontSizeMin = 44;
            var kaTamamK = Kece(ka, "TamamDugmesi", ay.turuncu, new Vector2(480, 150), Orta, new Vector2(0, -600), 75);
            Yazi(kaTamamK, "Yazi", "odul.tamam", "Harika!", 68, beyaz, true, new Vector2(0, 2), new Vector2(420, 110));
            var kaTamam = DugmeYap(kaTamamK, true);
            var kaSayac = Kece(ka, "Sayac", ay.kahve, new Vector2(230, 100), UstSag, new Vector2(-36 - 115, -80), 50);
            Simge(kaSayac, "Ampul", "ampul", 62, new Vector2(-58, 2), ay.hardal);
            var kaSayi = Yazi(kaSayac, "Sayi", null, "3", 56, beyaz, true, new Vector2(34, 0), new Vector2(120, 80));
            var kaAmpul = new Image[5];
            for (int i = 0; i < kaAmpul.Length; i++) { kaAmpul[i] = Simge(ka, "Ampul" + i, "ampul", 120, Vector2.zero, ay.hardal); kaAmpul[i].gameObject.SetActive(false); }
            var kaKir = new Image[18];
            Color[] kirRenk = { ay.kiremit, ay.camgobegi, ay.mor, ay.hardal, ay.turuncu, ay.krem };
            for (int i = 0; i < kaKir.Length; i++)
            {
                kaKir[i] = Resim(ka, "Kirinti" + i, ay.keceSprite, kirRenk[i % kirRenk.Length], Vector2.zero, i % 3 == 0 ? new Vector2(26, 26) : new Vector2(22, 34));
                kaKir[i].gameObject.SetActive(false);
            }
            var kaKf = Bos2("Konfeti", ka); kaKf.anchoredPosition = new Vector2(0, -100);
            var kaKonfeti = kaKf.gameObject.AddComponent<KeceKonfeti>();
            foreach (var g in new Graphic[] { isin, par, golgeK, gv, cat, kp2, kaEl }) g.raycastTarget = false;
            var kac = ka.gameObject.AddComponent<KutuAcilisi>();
            kac.karartma = kaKar; kac.isin = isin; kac.parilti = par; kac.catlak = cat; kac.govde = gv; kac.kapak = kp2; kac.el = kaEl;
            kac.kutu = kutuK; kac.sayac = kaSayac; kac.baslik = kaBaslik; kac.dokunYazi = kaDokun; kac.odulYazi = kaOdul; kac.sayacYazi = kaSayi;
            kac.tamam = kaTamam; kac.ampuller = kaAmpul; kac.kirintilar = kaKir; kac.konfeti = kaKonfeti;
            kac.sandikGovde = Sprite_("Simgeler/kutu_sandikGovde"); kac.sandikKapak = Sprite_("Simgeler/kutu_sandikKapak");
            kac.hediyeGovde = Sprite_("Simgeler/kutu_hediyeGovde"); kac.hediyeKapak = Sprite_("Simgeler/kutu_hediyeKapak");
            akis.kutuAcilisi = kac;

            // ===== İPUCU DÜKKÂNI =====
            var (dukkan, dp) = Pano("DukkanEkrani", new Vector2(860, 1320), ay.camgobegi, "dukkan.baslik", "İpucu", true, out var dukkanKapat);
            var dukkanAmpul = Simge(dp, "Ampul", "ampul", 76, new Vector2(-170, 500), ay.hardal);
            var dukkanSayi = Yazi(dp, "Sayi", null, "İpucun: 0", 50, ay.yaziKahve, true, new Vector2(43, 500), new Vector2(560, 70));
            dukkanSayi.fontSizeMin = 30; // ampul, yazının soluna çalışırken yerleşir (ikisi birlikte ortalı)
            var rek = Kece(dp, "ReklamSatiri", ay.mor, new Vector2(720, 150), Orta, new Vector2(0, 340), 75);
            Simge(rek, "Simge", "oynat", 70, new Vector2(-280, 0), beyaz);
            var rekY = Yazi(rek, "Yazi", null, "Reklam izle: +1 ipucu", 50, beyaz, true, new Vector2(40, 2), new Vector2(520, 110)); rekY.fontSizeMin = 28;
            var rekD = DugmeYap(rek, false);
            var paketD = new KeceDugme[3]; var fiyat = new TMP_Text[3];
            int[] adet = { 5, 15, 40 };
            string[] etiketA = { null, "dukkan.populer", "dukkan.avantaj" };
            string[] etiketM = { null, "Popüler", "En avantajlı" };
            for (int i = 0; i < 3; i++)
            {
                float y = 140 - i * 200;
                var sat = Kece(dp, "Paket" + i, ay.turuncu, new Vector2(720, 170), Orta, new Vector2(0, y), 60);
                Simge(sat, "Simge", "ampul", 96, new Vector2(-280, 0), beyaz);
                var py = Yazi(sat, "Yazi", null, $"{adet[i]}", 64, beyaz, true, new Vector2(-150, 2), new Vector2(150, 110));
                py.alignment = TextAlignmentOptions.Left;
                Yazi(sat, "Ad", "dukkan.ipucu", "ipucu", 44, beyaz, true, new Vector2(-10, 0), new Vector2(170, 80)).alignment = TextAlignmentOptions.Left;
                var cip = Kece(sat, "Fiyat", ay.krem, new Vector2(230, 110), Orta, new Vector2(215, 0), 55);
                var ck = cip.GetComponent<Kece>(); ck.dikis = false; ck.golgeKayma = 3; ck.Kur();
                fiyat[i] = Yazi(cip, "Yazi", null, "—", 44, ay.yaziKahve, true, new Vector2(0, 2), new Vector2(210, 80));
                fiyat[i].fontSizeMin = 24;
                if (etiketA[i] != null)
                {
                    // iki iple asılı etiket (tur7 · Dükkân A): pivot üstte, sallanır
                    var et = Kece(sat, "Etiket", i == 2 ? ay.kiremit : ay.mor, new Vector2(230, 56), Orta, new Vector2(215, 86 + 28), 28);
                    et.pivot = new Vector2(0.5f, 1f);
                    var ek = et.GetComponent<Kece>(); ek.dikis = false; ek.golgeKayma = 3; ek.Kur();
                    foreach (int t in new[] { -1, 1 }) { var ip = Resim(et, "Ip", null, new Color(0.42f, 0.29f, 0.23f), new Vector2(t * 80, 41), new Vector2(4, 26)); ip.rectTransform.SetAsFirstSibling(); ip.raycastTarget = false; }
                    Yazi(et, "Yazi", etiketA[i], etiketM[i], 30, beyaz, true, new Vector2(0, 2), new Vector2(210, 44)).fontSizeMin = 18;
                    if (i == 2) akis.dukkanEtiket = et;
                }
                paketD[i] = DugmeYap(sat, false);
            }
            Metin(dp, "Bilgi", "dukkan.bilgiIlk", "İpucu kullanmadan ilk kez bitirdiğin her seviye +1 ipucu verir.", 38, ay.yaziKahve, new Vector2(0, -510), new Vector2(720, 110));
            akis.dukkanPano = dukkan; akis.dukkanKapat = dukkanKapat; akis.dukkanReklam = rekD; akis.dukkanReklamYazi = rekY; akis.dukkanSayi = dukkanSayi;
            akis.dukkanPaket = paketD; akis.dukkanFiyat = fiyat; akis.dukkanAmpul = dukkanAmpul;

            // ===== BAŞLANGIÇ PAKETİ =====
            var (teklif, kp) = Pano("TeklifEkrani", new Vector2(860, 1180), ay.kiremit, "teklif.baslik", "Başlangıç Paketi", true, out var teklifKapat);
            // tur7 · Başlangıç Paketi A "Hediye kutusu açılır": ışınlar, fiyonklu kutu (kapak fırlar), iki eşya kartı iki yana zıplar,
            // "Tek seferlik fırsat!" mühür gibi basılır, kalan süre dönen karolarla
            var tIsin = Resim(kp, "Isin", Sprite_("Simgeler/isin"), new Color(1f, 0.84f, 0.5f, 0f), new Vector2(0, 300), new Vector2(620, 620));
            var tGovde = Resim(kp, "KutuGovde", Sprite_("Simgeler/kutu_hediyeGovde"), beyaz, new Vector2(0, 262), new Vector2(280, 177));
            var tKapak = Resim(kp, "KutuKapak", Sprite_("Simgeler/kutu_hediyeKapak"), beyaz, new Vector2(0, 375), new Vector2(294, 140));
            foreach (var g in new Graphic[] { tIsin, tGovde, tKapak }) g.raycastTarget = false;
            RectTransform Kart(string ad, string simge, Color renk, string anahtar, string m, float x)
            {
                var k = Kece(kp, ad, new Color(0.54f, 0.42f, 0.33f, 0.16f), new Vector2(340, 250), Orta, new Vector2(x, 30), 46);
                var kk = k.GetComponent<Kece>(); kk.dikis = false; kk.golge = false; kk.Kur();
                Simge(k, "Simge", simge, 104, new Vector2(0, 52), renk);
                var t = Yazi(k, "Yazi", anahtar, m, 36, ay.yaziKahve, true, new Vector2(0, -60), new Vector2(310, 136));
                t.textWrappingMode = TextWrappingModes.Normal; t.enableAutoSizing = true; t.fontSizeMax = 32; t.fontSizeMin = 22; // iki kartta aynı boy (32), uzun dilde küçülür, taşmaz
                return k;
            }
            var kart1 = Kart("Ipucu", "ampul", ay.hardal, "teklif.ipucu", "10 ipucu", -185);
            var kart2 = Kart("Reklamsiz", "kalkan", new Color(0.42f, 0.58f, 0.36f), "teklif.reklamsiz", "Reklamsız oyun, sonsuza dek", 185);
            var firsat = Kece(kp, "Firsat", ay.krem, new Vector2(560, 96), Orta, new Vector2(0, -168), 24);
            DikisRengi(firsat, ay.turuncu);
            firsat.localEulerAngles = new Vector3(0, 0, -4f);
            var fy = Yazi(firsat, "Yazi", "teklif.firsat", "Tek seferlik fırsat!", 50, ay.turuncu, true, new Vector2(0, 2), new Vector2(520, 80)); fy.fontSizeMin = 28;
            var teklifSure = Yazi(kp, "Sure", "teklif.bitmesine", "Bitmesine", 36, ay.yaziKahve, false, new Vector2(0, -262), new Vector2(600, 50));
            var karolar = new TMP_Text[6];
            float[] kx = { -217, -139, -39, 39, 139, 217 };
            for (int i = 0; i < 6; i++)
            {
                var kr = Kece(kp, "Karo" + i, ay.kahve, new Vector2(70, 92), Orta, new Vector2(kx[i], -335), 16);
                var krk = kr.GetComponent<Kece>(); krk.dikis = false; krk.golgeKayma = 4; krk.Kur();
                karolar[i] = Yazi(kr, "Yazi", null, "0", 58, beyaz, true, new Vector2(0, 2), new Vector2(66, 84));
            }
            foreach (float x in new[] { -89f, 89f }) Yazi(kp, "Iki", null, ":", 58, ay.yaziKahve, true, new Vector2(x, -330), new Vector2(30, 84));
            var (teklifAl, teklifFiyat) = Dugme(kp, "AlDugmesi", ay.turuncu, new Vector2(640, 150), -480, null, "AL", 70, true);
            akis.teklifIsin = tIsin; akis.teklifKapak = tKapak; akis.teklifKart = new[] { kart1, kart2 }; akis.teklifFirsat = firsat; akis.teklifKaro = karolar;
            akis.teklifPano = teklif; akis.teklifAl = teklifAl; akis.teklifKapat = teklifKapat; akis.teklifFiyat = teklifFiyat; akis.teklifSure = teklifSure;

            // ===== PUAN İSTEĞİ =====
            var (puan, pp) = Pano("PuanEkrani", new Vector2(800, 860), ay.turuncu, "puan.baslik", "Beğendin mi?", false, out _);
            for (int i = 0; i < 4; i++) { var kk = Simge(pp, "KucukKalp" + i, "kalp", 54, new Vector2(i < 2 ? -150 : 150, 160), ay.kiremit); kk.color = new Color(ay.kiremit.r, ay.kiremit.g, ay.kiremit.b, 0f); }
            var kalpIm = Simge(pp, "Kalp", "kalp", 210, new Vector2(0, 190), ay.kiremit);
            var yuz = Resim(kalpIm.rectTransform, "Yuz", Sprite_("Simgeler/kalpYuz_normal"), beyaz, Vector2.zero, new Vector2(210, 210)); yuz.raycastTarget = false;
            akis.puanYuz = yuz; akis.kalpYuzNormal = Sprite_("Simgeler/kalpYuz_normal"); akis.kalpYuzMutlu = Sprite_("Simgeler/kalpYuz_mutlu"); akis.kalpYuzUzgun = Sprite_("Simgeler/kalpYuz_uzgun");
            Metin(pp, "Yazi", "puan.soru", "Mischief at Home hoşuna gitti mi?", 54, ay.yaziKahve, new Vector2(0, 10), new Vector2(660, 150));
            var (puanEvet, _) = Dugme(pp, "EvetDugmesi", ay.turuncu, new Vector2(560, 150), -180, "puan.evet", "Çok sevdim!", 64, true);
            var hayir = Kece(pp, "HayirDugmesi", new Color(0.54f, 0.42f, 0.33f, 0.16f), new Vector2(400, 100), Orta, new Vector2(0, -330), 50);
            var hk = hayir.GetComponent<Kece>(); hk.dikis = false; hk.golge = false; hk.Kur();
            Yazi(hayir, "Yazi", "puan.hayir", "Pek değil", 42, ay.yaziKahve, true, new Vector2(0, 2), new Vector2(360, 70));
            akis.puanPano = puan; akis.puanEvet = puanEvet; akis.puanHayir = DugmeYap(hayir, false);

            // ===== HAFTALIK SIRALAMA (tur8, kullanıcı seçimi 2026-12-14): sol üstte kupa rozeti, küçük kart + Game Center =====
            Color yesil = new(0.42f, 0.58f, 0.36f);
            var sr2 = Kece(anaEkran, "SiralamaRozeti", ay.hardal, new Vector2(210, 100), UstSol, new Vector2(36 + 105, -80), 50); // sağ üstteki yıldız sayacının aynası
            Simge(sr2, "Kupa", "kupa", 64, new Vector2(-48, 2), beyaz); // yıldız sayacıyla aynı ölçü (simetri)
            var sr2Y = Yazi(sr2, "Sira", null, "#—", 58, beyaz, true, new Vector2(30, 0), new Vector2(100, 80)); sr2Y.fontSizeMin = 30;
            var sr2Ok = Simge(sr2, "Ok", "asagi", 46, new Vector2(96, 50), yesil); sr2Ok.rectTransform.localEulerAngles = new Vector3(0, 0, 180f);
            sr2Ok.raycastTarget = false; sr2Ok.gameObject.SetActive(false);
            akis.siralamaRozeti = sr2; akis.siralamaRozetYazi = sr2Y; akis.siralamaRozetOk = sr2Ok; akis.siralamaRozetDugme = DugmeYap(sr2, false);

            var (sirP, sp) = Pano("SiralamaEkrani", new Vector2(800, 1200), ay.hardal, "siralama.baslik", "Haftalık Sıralama", true, out var sirKapat);
            var mad = Kece(sp, "Madalyon", ay.kiremit, new Vector2(230, 230), Orta, new Vector2(0, 370), 115);
            Yazi(mad, "Ust", "siralama.siran", "SIRAN", 30, new Color(1, 1, 1, 0.9f), true, new Vector2(0, 62), new Vector2(190, 40)).fontSizeMin = 18;
            var madY = Yazi(mad, "Sira", null, "12", 100, beyaz, true, new Vector2(0, -14), new Vector2(200, 120)); madY.fontSizeMin = 44;
            var sirBilgi = Metin(sp, "Bilgi", null, "Herkes arasında · 9.870 puan", 40, ay.yaziKahve, new Vector2(0, 212), new Vector2(700, 64));
            var sirSure = Yazi(sp, "Sure", null, "Yeni hafta: 2g 14s", 34, new Color(ay.yaziKahve.r, ay.yaziKahve.g, ay.yaziKahve.b, 0.8f), false, new Vector2(0, 155), new Vector2(640, 50));
            var satir = new RectTransform[5]; var sSira = new TMP_Text[5]; var sBas = new TMP_Text[5]; var sAd = new TMP_Text[5]; var sPuan = new TMP_Text[5];
            for (int i = 0; i < 5; i++)
            {
                var st = Kece(sp, "Satir" + i, new Color(0.54f, 0.42f, 0.33f, 0.14f), new Vector2(680, 84), Orta, new Vector2(0, 62 - i * 96), 42);
                var stk = st.GetComponent<Kece>(); stk.dikis = false; stk.golge = false; stk.Kur();
                sSira[i] = Yazi(st, "Sira", null, "10", 38, ay.yaziKahve, true, new Vector2(-288, 2), new Vector2(76, 60)); sSira[i].fontSizeMin = 22;
                var daire = Kece(st, "Daire", ay.camgobegi, new Vector2(60, 60), Orta, new Vector2(-212, 0), 30);
                var dk = daire.GetComponent<Kece>(); dk.dikis = false; dk.golgeKayma = 2; dk.Kur();
                sBas[i] = Yazi(daire, "Bas", null, "DE", 26, beyaz, true, new Vector2(0, 1), new Vector2(56, 44)); sBas[i].fontSizeMin = 16; sBas[i].richText = false;
                sAd[i] = Yazi(st, "Ad", null, "Dede42", 36, ay.yaziKahve, true, new Vector2(-15, 2), new Vector2(300, 60));
                sAd[i].alignment = TextAlignmentOptions.Left; sAd[i].fontSizeMin = 22; sAd[i].overflowMode = TextOverflowModes.Ellipsis; sAd[i].richText = false; // oyuncu adı etiket taşıyamaz
                sPuan[i] = Yazi(st, "Puan", null, "15.600", 36, ay.yaziKahve, true, new Vector2(240, 2), new Vector2(170, 60));
                sPuan[i].alignment = TextAlignmentOptions.Right; sPuan[i].fontSizeMin = 22;
                satir[i] = st;
            }
            var sirDurum = Metin(sp, "Durum", null, "Sıralama yükleniyor…", 42, ay.yaziKahve, new Vector2(0, -130), new Vector2(640, 300));
            var sirHedef = Metin(sp, "Hedef", null, "240 puan daha: bir sıra yukarı", 38, ay.turuncu, new Vector2(0, -420), new Vector2(680, 70));
            var (sirTumu, sirTumuY) = Dugme(sp, "TumuDugmesi", ay.camgobegi, new Vector2(540, 124), -520, null, "Tümünü gör", 52);
            akis.siralamaPano = sirP; akis.siralamaKapat = sirKapat; akis.siralamaTumu = sirTumu; akis.siralamaTumuYazi = sirTumuY;
            akis.siralamaMadalyon = madY; akis.siralamaMadalyonKok = mad; akis.siralamaBilgi = sirBilgi; akis.siralamaSure = sirSure;
            akis.siralamaHedef = sirHedef; akis.siralamaDurum = sirDurum;
            akis.siralamaSatir = satir; akis.siralamaSatirSira = sSira; akis.siralamaSatirBas = sBas; akis.siralamaSatirAd = sAd; akis.siralamaSatirPuan = sPuan;

        }
        /// Yaramazlık albümü (kullanıcı kararı 2026-12-15): Bölümler ekranında kamera rozeti, kaydırmalı fotoğraf panosu
        /// (kartlar oyunda kurulur: OyunAkisi.AlbumDoldur). Var olan sahneye tek başına da eklenebilir (eskisi silinir).
        static void AlbumKur(Transform tuval, OyunAkisi akis, RectTransform rozetKok)
        {
            var ay = ArayuzAyarlari.Ornek; Color beyaz = Color.white;
            string yol = $"{Kok}/Arayuz/Doku/Simgeler/kamera.png";
            if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol);
            var eskiR = rozetKok.Find("AlbumRozeti"); if (eskiR != null) Object.DestroyImmediate(eskiR.gameObject);
            var eskiE = tuval.Find("AlbumEkrani"); if (eskiE != null) Object.DestroyImmediate(eskiE.gameObject);
            // Bölümler (harita) ekranında, başlığın altında ortada (kullanıcı 2026-12-15: ana menüde değil, simetrik);
            // simge ile sayı arası ~10 px, sayı sola hizalı
            var alr = Kece(rozetKok, "AlbumRozeti", ay.kiremit, new Vector2(230, 90), UstOrta, new Vector2(0, -205), 45); // başlığın tam altında ortada: üst çubuk simetrik
            Simge(alr, "Kamera", "kamera", 58, new Vector2(-75, 2), beyaz);
            var alrY = Yazi(alr, "Sayi", null, "0/0", 46, beyaz, true, new Vector2(38, 0), new Vector2(150, 80)); alrY.fontSizeMin = 24;
            alrY.alignment = TextAlignmentOptions.Left;
            akis.albumRozeti = alr; akis.albumRozetYazi = alrY; akis.albumRozetDugme = DugmeYap(alr, false);
            // pano (ortak pano kalıbıyla aynı: krem panel, renkli şerit, sağ üstte kapat)
            var boy = new Vector2(900, 1640);
            var e = Bos2("AlbumEkrani", tuval); Doldur(e);
            var kar = Karartma(e);
            var alp = Kece(e, "Panel", ay.krem, boy, Orta, Vector2.zero, 70);
            DikisRengi(alp, PanoDikis);
            var sr = Kece(alp, "Serit", ay.kiremit, new Vector2(640, 150), Orta, new Vector2(0, boy.y / 2f), 75);
            var sy = Yazi(sr, "Yazi", "album.baslik", "Yaramazlık Albümü", 84, beyaz, true, new Vector2(0, 4), new Vector2(560, 120)); sy.fontSizeMin = 44;
            var alKapat = YuvarlakDugme(alp, "KapatDugmesi", ay.kiremit, "kapat", 120, Orta, new Vector2(boy.x / 2f - 50, boy.y / 2f - 40));
            var alBilgi = Yazi(alp, "Bilgi", null, "0/0 yaramazlık yakalandı", 40, ay.yaziKahve, true, new Vector2(0, 680), new Vector2(720, 60)); alBilgi.fontSizeMin = 24;
            var gor = Bos2("Gorunum", alp); gor.anchorMin = gor.anchorMax = new Vector2(0.5f, 0.5f); gor.sizeDelta = new Vector2(860, 1360); gor.anchoredPosition = new Vector2(0, -80);
            gor.gameObject.AddComponent<RectMask2D>();
            var gorIm = gor.gameObject.AddComponent<Image>(); gorIm.color = new Color(1, 1, 1, 0); // kaydırma dokunuşunu alsın
            var icerik = Bos2("Icerik", gor); icerik.anchorMin = icerik.anchorMax = new Vector2(0.5f, 1f); icerik.pivot = new Vector2(0.5f, 1f);
            icerik.sizeDelta = new Vector2(860, 400); icerik.anchoredPosition = Vector2.zero;
            var kay = gor.gameObject.AddComponent<ScrollRect>(); kay.content = icerik; kay.viewport = gor; kay.horizontal = false; kay.vertical = true;
            kay.movementType = ScrollRect.MovementType.Elastic; kay.scrollSensitivity = 40f; kay.decelerationRate = 0.12f;
            alKapat.transform.SetAsLastSibling(); // kaydırma alanının üstünde kalsın
            e.gameObject.SetActive(false);
            akis.albumPano = new PanoRef { ekran = e, kar = kar, panel = alp };
            akis.albumKapat = alKapat; akis.albumIcerik = icerik; akis.albumBilgi = alBilgi; akis.albumKaydir = kay;
        }
    }
}
