using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Yayın panoları (2026-12-13): Ayarlar (ses, titreşim, kamera efektleri, emeği geçenler, gizlilik, ilerlemeyi sıfırla),
    /// Duraklatma (devam, baştan, harita, ses), Emeği Geçenler ve kısa bildirim balonu (ipucu bitti, çıkmak için tekrar bas).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Color PanoDikis = new(0.67f, 0.47f, 0.35f, 0.6f);

        static void PanellerKur(Transform tuval, OyunAkisi akis)
        {
            var ay = ArayuzAyarlari.Ornek; Color beyaz = Color.white;
            foreach (var ad in new[] { "ses", "sessiz", "oynat", "kalkan", "bilgi", "kapat", "dil", "titresim" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol);
            }

            // ===== DURAKLATMA =====
            var dur = Bos2("DuraklatEkrani", tuval); Doldur(dur);
            var durKar = Karartma(dur);
            var durPanel = Kece(dur, "Panel", ay.krem, new Vector2(820, 860), Orta, new Vector2(0, 20), 70);
            DikisRengi(durPanel, PanoDikis);
            var durSerit = Kece(durPanel, "Serit", ay.mor, new Vector2(640, 160), Orta, new Vector2(0, 430), 80);
            Yazi(durSerit, "Yazi", "duraklat.baslik", "Mola", 100, beyaz, true, new Vector2(0, 4), new Vector2(560, 130));
            var devam = Kece(durPanel, "DevamDugmesi", ay.turuncu, new Vector2(600, 190), Orta, new Vector2(0, 170), 95);
            Simge(devam, "Simge", "oynat", 78, new Vector2(-200, 0), beyaz);
            Yazi(devam, "Yazi", "duraklat.devam", "DEVAM", 92, beyaz, true, new Vector2(40, 4), new Vector2(420, 120));
            var devamD = DugmeYap(devam, true);
            var bastan = YuvarlakDugme(durPanel, "BastanDugmesi", ay.camgobegi, "tekrar", 170, Orta, new Vector2(-220, -110));
            var haritaD = YuvarlakDugme(durPanel, "HaritaDugmesi", ay.mor, "harita", 170, Orta, new Vector2(0, -110));
            var sesD = YuvarlakDugme(durPanel, "SesDugmesi", ay.hardal, "ses", 170, Orta, new Vector2(220, -110));
            Yazi(bastan.transform, "Ad", "duraklat.bastan", "Baştan", 40, ay.yaziKahve, false, new Vector2(0, -125), new Vector2(230, 50));
            Yazi(haritaD.transform, "Ad", "duraklat.harita", "Harita", 40, ay.yaziKahve, false, new Vector2(0, -125), new Vector2(230, 50));
            Yazi(sesD.transform, "Ad", "duraklat.ses", "Ses", 40, ay.yaziKahve, false, new Vector2(0, -125), new Vector2(230, 50));
            akis.duraklatEkrani = dur; akis.duraklatKarartma = durKar; akis.duraklatPaneli = durPanel;
            akis.devamEtDugmesi = devamD; akis.bastanDugmesi = bastan; akis.haritaDugmesi = haritaD; akis.durSesDugmesi = sesD;
            akis.durSesSimge = sesD.transform.Find("Simge").GetComponent<Image>(); akis.sessizSimge = Sprite_("Simgeler/sessiz");

            // ===== AYARLAR =====
            var ayr = Bos2("AyarlarEkrani", tuval); Doldur(ayr);
            var ayrKar = Karartma(ayr);
            var ayrPanel = Kece(ayr, "Panel", ay.krem, new Vector2(860, 1800), Orta, new Vector2(0, 0), 70);
            DikisRengi(ayrPanel, PanoDikis);
            var ayrSerit = Kece(ayrPanel, "Serit", ay.mor, new Vector2(640, 160), Orta, new Vector2(0, 900), 80);
            Yazi(ayrSerit, "Yazi", "ayarlar.baslik", "Ayarlar", 96, beyaz, true, new Vector2(0, 4), new Vector2(560, 130));
            var kapat = YuvarlakDugme(ayrPanel, "KapatDugmesi", ay.kiremit, "kapat", 130, Orta, new Vector2(390, 860));
            var (ses, sesY, sesS) = SatirDugme(ayrPanel, "SesSatiri", ay.camgobegi, "ses", "Ses: Açık", 660);
            var (efekt, efektY, _) = SatirDugme(ayrPanel, "EfektSatiri", ay.hardal, "cark", "Kamera efektleri: Tam", 370);
            var (titresim, titresimY, _) = SatirDugme(ayrPanel, "TitresimSatiri", ay.mor, "titresim", "Titreşim: Açık", 515);
            var (dil, dilY, _) = SatirDugme(ayrPanel, "DilSatiri", ay.turuncu, "dil", "Dil: Türkçe", 225);
            // satın alma (2026-12-13): reklamları kaldır + geri yükle (Apple şartı)
            var (reklamsiz, reklamsizY, _) = SatirDugme(ayrPanel, "ReklamsizSatiri", new Color(0.42f, 0.58f, 0.36f), "kalp", "Reklamları kaldır", 80);
            var (geriYukle, _, _) = SatirDugme(ayrPanel, "GeriYukleSatiri", ay.camgobegi, "tekrar", "Satın alımları geri yükle", -65, "ayarlar.geriYukle");
            var (emek, _, _) = SatirDugme(ayrPanel, "EmekSatiri", ay.mor, "bilgi", "Emeği geçenler", -210, "ayarlar.emek");
            var (gizlilik, _, _) = SatirDugme(ayrPanel, "GizlilikSatiri", ay.kahve, "kalkan", "Gizlilik politikası", -355, "ayarlar.gizlilik");
            var (sifirla, sifirlaY, _) = SatirDugme(ayrPanel, "SifirlaSatiri", ay.kiremit, "tekrar", "İlerlemeyi sıfırla", -500);
            var surum = Yazi(ayrPanel, "Surum", null, "Sürüm 0.1.0", 36, new Color(0.42f, 0.29f, 0.23f, 0.7f), false, new Vector2(0, -640), new Vector2(600, 50));
            var yapan = Yazi(ayrPanel, "Yapan", null, "Mekansuz Games", 40, new Color(0.42f, 0.29f, 0.23f, 0.85f), true, new Vector2(0, -700), new Vector2(600, 56));
            akis.ayarlarEkrani = ayr; akis.ayarlarKarartma = ayrKar; akis.ayarlarPaneli = ayrPanel; akis.ayarKapatDugmesi = kapat;
            akis.ayarSesDugmesi = ses; akis.ayarSesYazi = sesY; akis.ayarSesSimge = sesS; akis.ayarEfektDugmesi = efekt; akis.ayarEfektYazi = efektY;
            akis.ayarTitresimDugmesi = titresim; akis.ayarTitresimYazi = titresimY;
            akis.ayarEmekDugmesi = emek; akis.ayarGizlilikDugmesi = gizlilik; akis.ayarSifirlaDugmesi = sifirla; akis.ayarSifirlaYazi = sifirlaY;
            akis.ayarReklamsizDugmesi = reklamsiz; akis.ayarReklamsizYazi = reklamsizY; akis.ayarGeriYukleDugmesi = geriYukle;
            akis.surumYazisi = surum; akis.ayarDilDugmesi = dil; akis.ayarDilYazi = dilY;

            // ===== EMEĞİ GEÇENLER =====
            var emk = Bos2("EmekEkrani", tuval); Doldur(emk);
            var emkKar = Karartma(emk);
            var emkPanel = Kece(emk, "Panel", ay.krem, new Vector2(880, 1500), Orta, new Vector2(0, 0), 70);
            DikisRengi(emkPanel, PanoDikis);
            var emkSerit = Kece(emkPanel, "Serit", ay.mor, new Vector2(700, 160), Orta, new Vector2(0, 750), 80);
            Yazi(emkSerit, "Yazi", "emek.baslik", "Emeği Geçenler", 84, beyaz, true, new Vector2(0, 4), new Vector2(620, 130));
            var emkKapat = YuvarlakDugme(emkPanel, "KapatDugmesi", ay.kiremit, "kapat", 130, Orta, new Vector2(400, 710));
            // kaydırılabilir metin
            var kay = Bos2("Kaydirma", emkPanel); Yerlestir(kay, Orta, new Vector2(0, -40), new Vector2(760, 1300));
            kay.gameObject.AddComponent<Image>().color = new Color(1, 1, 1, 0);
            kay.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 30);
            var sr = kay.gameObject.AddComponent<ScrollRect>(); sr.horizontal = false; sr.movementType = ScrollRect.MovementType.Elastic; sr.scrollSensitivity = 30;
            var icerik = Bos2("Icerik", kay);
            icerik.anchorMin = new Vector2(0, 1); icerik.anchorMax = new Vector2(1, 1); icerik.pivot = new Vector2(0.5f, 1); icerik.offsetMin = icerik.offsetMax = Vector2.zero;
            var metin = icerik.gameObject.AddComponent<TextMeshProUGUI>();
            metin.font = ay.govdeYazi; metin.fontSize = 38; metin.color = ay.yaziKahve; metin.alignment = TextAlignmentOptions.Top;
            metin.textWrappingMode = TextWrappingModes.Normal; metin.raycastTarget = false; metin.richText = true;
            metin.text = "…"; // metin oyunda Dil ile yazılır (OyunAkisi.EmekMetni)
            var fit = icerik.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = icerik; sr.viewport = kay;
            akis.emekEkrani = emk; akis.emekKarartma = emkKar; akis.emekPaneli = emkPanel; akis.emekKapatDugmesi = emkKapat; akis.emekYazi = metin;

            // ===== BİLDİRİM (kısa keçe balon, ekranın altında) =====
            var bil = Kece(tuval, "Bildirim", ay.kahve, new Vector2(860, 150), AltOrta, new Vector2(0, 420), 75);
            bil.GetComponent<Kece>().dikis = true; DikisRengi(bil, new Color(1, 1, 1, 0.6f));
            var bilY = Yazi(bil, "Yazi", null, "İpucun kalmadı", 44, beyaz, true, Vector2.zero, new Vector2(780, 120));
            bilY.textWrappingMode = TextWrappingModes.Normal; bilY.fontSizeMin = 30;
            foreach (var g in bil.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            akis.bildirim = bil; akis.bildirimYazi = bilY;

            dur.gameObject.SetActive(false); ayr.gameObject.SetActive(false); emk.gameObject.SetActive(false); bil.gameObject.SetActive(false);
        }

        static Image Karartma(RectTransform ekran)
        {
            var k = Resim(ekran, "Karartma", null, new Color(0.16f, 0.10f, 0.07f, 0f), Vector2.zero, Vector2.zero);
            Doldur(k.rectTransform); k.raycastTarget = true; // arkadaki oda ve düğmeler dokunulmaz
            return k;
        }

        /// Ayarlar satırı: geniş keçe düğme, solda simge, ortada yazı.
        static (KeceDugme, TMP_Text, Image) SatirDugme(RectTransform panel, string ad, Color renk, string simge, string yazi, float y, string anahtar = null)
        {
            var t = Kece(panel, ad, renk, new Vector2(700, 150), Orta, new Vector2(0, y), 75);
            var s = Simge(t, "Simge", simge, 74, new Vector2(-270, 0), Color.white);
            var m = Yazi(t, "Yazi", anahtar, yazi, 52, Color.white, true, new Vector2(50, 2), new Vector2(520, 100));
            m.fontSizeMin = 30;
            return (DugmeYap(t, false), m, s);
        }

    }
}
