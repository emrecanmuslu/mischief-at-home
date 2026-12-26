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
            foreach (var ad in new[] { "ses", "sessiz", "oynat", "kalkan", "bilgi", "kapat", "dil", "titresim", "muzik", "el", "zil" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol);
            }

            // ===== "VER!" ROZETİ (çocuğa verme anı, kullanıcı seçimi 2026-12-13) =====
            var verKok = Bos2("VerRozeti", tuval); Doldur(verKok);
            var verRozet = Kece(verKok, "Rozet", ay.turuncu, new Vector2(340, 150), Orta, Vector2.zero, 75);
            var kuyruk = Kece(verRozet, "Kuyruk", ay.turuncu, new Vector2(56, 56), Orta, new Vector2(0, -62), 12); // yeri VerRozeti.Izle her kare yazar (başı gösterir)
            var kuk = kuyruk.GetComponent<Kece>(); kuk.dikis = false; kuk.golge = false; kuk.Kur();
            kuyruk.localEulerAngles = new Vector3(0, 0, 45f); kuyruk.SetAsFirstSibling();
            var verEl = Simge(verRozet, "El", "el", 92, new Vector2(-92, -38), beyaz).rectTransform;
            verEl.pivot = new Vector2(0.5f, 0.1f); // bilekten sallansın
            var verYazi = Yazi(verRozet, "Yazi", null, "Ver!", 66, beyaz, true, new Vector2(52, 4), new Vector2(190, 110)); verYazi.fontSizeMin = 34;
            var verCarpi = Simge(verRozet, "Carpi", "kapat", 104, new Vector2(0, 2), beyaz); verCarpi.gameObject.SetActive(false);
            var verYildiz = new Image[6];
            for (int i = 0; i < verYildiz.Length; i++) { verYildiz[i] = Simge(verRozet, "Yildiz" + i, "yildiz3B", 58, Vector2.zero, Color.white); verYildiz[i].raycastTarget = false; verYildiz[i].gameObject.SetActive(false); }
            foreach (var g in verRozet.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            var vr = verKok.gameObject.AddComponent<VerRozeti>(); vr.rozet = verRozet; vr.yazi = verYazi; vr.el = verEl; vr.yildizlar = verYildiz; vr.carpi = verCarpi; vr.kuyruk = kuyruk;

            // ===== SÜRÜKLEME ÖĞRETİCİSİ (Seviye 1, 2026-12-15): eşyadan yere sürükleyen el + iz + kısa yazı balonu =====
            var ogKok = Bos2("SurukleOgretici", tuval); Doldur(ogKok);
            var ogIc = Bos2("Ic", ogKok); Doldur(ogIc);
            var ogIz = Resim(ogIc, "Iz", ay.keceSprite, new Color(1f, 0.97f, 0.90f, 0.85f), Vector2.zero, new Vector2(100, 18));
            ogIz.type = Image.Type.Sliced; ogIz.pixelsPerUnitMultiplier = 3f;
            ogIz.rectTransform.pivot = new Vector2(0f, 0.5f);
            var ogEl = Simge(ogIc, "El", "el", 150, Vector2.zero, beyaz);
            ogEl.rectTransform.pivot = new Vector2(0.42f, 0.92f); // parmak ucu noktada
            var ogBalon = Kece(ogIc, "Balon", ay.krem, new Vector2(560, 120), Orta, Vector2.zero, 60);
            DikisRengi(ogBalon, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var ogYazi = Yazi(ogBalon, "Yazi", null, "Vazoyu rafa sürükle", 48, ay.yaziKahve, true, new Vector2(0, 2), new Vector2(500, 96));
            ogYazi.fontSizeMin = 28; ogYazi.textWrappingMode = TextWrappingModes.Normal;
            foreach (var g in ogKok.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            var og = ogKok.gameObject.AddComponent<SurukleOgretici>(); og.kok = ogIc; og.el = ogEl.rectTransform; og.elResim = ogEl; og.iz = ogIz.rectTransform; og.balon = ogBalon; og.yazi = ogYazi;
            akis.surukleOgretici = og;

            // ===== DURAKLATMA =====
            var dur = Bos2("DuraklatEkrani", tuval); Doldur(dur);
            var durKar = Karartma(dur);
            // Mola (kullanıcı seçimi 2026-12-13, tur4: ortada keçe pano, içerik alt çekmece gibi): büyük DEVAM, üç kare düğme
            // (Baştan, Harita, Ayarlar), Ses ve Müzik için yazılı açma-kapama anahtarı
            var durPanel = Kece(dur, "Panel", ay.krem, new Vector2(840, 960), Orta, new Vector2(0, 0), 70);
            DikisRengi(durPanel, PanoDikis);
            var durSerit = Kece(durPanel, "Serit", ay.mor, new Vector2(600, 150), Orta, new Vector2(0, 480), 75);
            Yazi(durSerit, "Yazi", "duraklat.baslik", "Mola", 96, beyaz, true, new Vector2(0, 4), new Vector2(540, 120));
            var devam = Kece(durPanel, "DevamDugmesi", ay.turuncu, new Vector2(720, 190), Orta, new Vector2(0, 290), 95);
            Simge(devam, "Simge", "oynat", 80, new Vector2(-240, 0), beyaz);
            Yazi(devam, "Yazi", "duraklat.devam", "DEVAM", 92, beyaz, true, new Vector2(50, 4), new Vector2(460, 120));
            var devamD = DugmeYap(devam, true);
            RectTransform Kare(string ad, Color renk, string simge, float x)
            {
                var k = Kece(durPanel, ad, renk, new Vector2(176, 200), Orta, new Vector2(x, 60), 40);
                Simge(k, "Simge", simge, 84, new Vector2(0, 30), beyaz);
                return k;
            }
            // telefon testi 3 (2026-12-14): Ana Menü düğmesi eklendi (çıkış düğmesi yok: iOS uygulamaları kendini kapatmaz)
            var bastanK = Kare("BastanDugmesi", ay.camgobegi, "tekrar", -282);
            var anaK = Kare("AnaMenuDugmesi", ay.kiremit, "ev", -94);
            var haritaK = Kare("HaritaDugmesi", ay.hardal, "harita", 94);
            var ayarK = Kare("AyarlarDugmesi", ay.mor, "cark", 282);
            Yazi(bastanK, "Ad", "duraklat.bastan", "Baştan", 38, beyaz, true, new Vector2(0, -60), new Vector2(146, 60)).fontSizeMin = 22;
            Yazi(anaK, "Ad", "duraklat.anaMenu", "Ana Menü", 38, beyaz, true, new Vector2(0, -60), new Vector2(146, 60)).fontSizeMin = 22;
            Yazi(haritaK, "Ad", "duraklat.harita", "Bölümler", 38, beyaz, true, new Vector2(0, -60), new Vector2(146, 60)).fontSizeMin = 22;
            Yazi(ayarK, "Ad", "duraklat.ayarlar", "Ayarlar", 38, beyaz, true, new Vector2(0, -60), new Vector2(146, 60)).fontSizeMin = 22;
            var bastan = DugmeYap(bastanK, false); var haritaD = DugmeYap(haritaK, false); var durAyar = DugmeYap(ayarK, false); var anaD = DugmeYap(anaK, false);
            (KeceDugme, Image, RectTransform, RectTransform) Anahtar(string ad, string simge, float y)
            {
                var sat = Kece(durPanel, ad, new Color(0.54f, 0.42f, 0.33f, 0.14f), new Vector2(720, 120), Orta, new Vector2(0, y), 40);
                var sk = sat.GetComponent<Kece>(); sk.dikis = false; sk.golge = false; sk.Kur();
                Simge(sat, "Simge", simge, 64, new Vector2(-300, 0), ay.kahve);
                var yol = Kece(sat, "Yol", ay.camgobegi, new Vector2(150, 80), Orta, new Vector2(250, 0), 40);
                var yk = yol.GetComponent<Kece>(); yk.dikis = false; yk.golgeKayma = 3; yk.Kur();
                var top = Kece(yol, "Top", beyaz, new Vector2(64, 64), Orta, new Vector2(35, 0), 32);
                var tk = top.GetComponent<Kece>(); tk.dikis = false; tk.golgeKayma = 3; tk.Kur();
                return (DugmeYap(sat, false), yol.Find("Govde").GetComponent<Image>(), top, sat);
            }
            var (sesD, sesYol, sesTop, sesSat) = Anahtar("SesDugmesi", "ses", -160);
            var (muzikD, muzikYol, muzikTop, muzikSat) = Anahtar("MuzikDugmesi", "muzik", -290);
            var sesYz = Yazi(sesSat, "Yazi", "duraklat.ses", "Ses", 52, ay.yaziKahve, true, new Vector2(-70, 2), new Vector2(360, 90));
            var muzikYz = Yazi(muzikSat, "Yazi", "duraklat.muzik", "Müzik", 52, ay.yaziKahve, true, new Vector2(-70, 2), new Vector2(360, 90));
            foreach (var m in new[] { sesYz, muzikYz }) { m.alignment = TextAlignmentOptions.Left; m.fontSizeMin = 30; }
            akis.duraklatEkrani = dur; akis.duraklatKarartma = durKar; akis.duraklatPaneli = durPanel;
            akis.devamEtDugmesi = devamD; akis.bastanDugmesi = bastan; akis.haritaDugmesi = haritaD; akis.durAnaMenuDugmesi = anaD; akis.durSesDugmesi = sesD;
            akis.durAyarlarDugmesi = durAyar; akis.durMuzikDugmesi = muzikD;
            akis.durSesYol = sesYol; akis.durSesTop = sesTop; akis.durMuzikYol = muzikYol; akis.durMuzikTop = muzikTop;
            akis.sessizSimge = Sprite_("Simgeler/sessiz");

            // ===== AYARLAR =====
            var ayr = Bos2("AyarlarEkrani", tuval); Doldur(ayr);
            var ayrKar = Karartma(ayr);
            var ayrPanel = Kece(ayr, "Panel", ay.krem, new Vector2(860, 1700), Orta, new Vector2(0, 0), 70);
            DikisRengi(ayrPanel, PanoDikis);
            var ayrSerit = Kece(ayrPanel, "Serit", ay.mor, new Vector2(640, 160), Orta, new Vector2(0, 850), 80);
            Yazi(ayrSerit, "Yazi", "ayarlar.baslik", "Ayarlar", 96, beyaz, true, new Vector2(0, 4), new Vector2(560, 130));
            var kapat = YuvarlakDugme(ayrPanel, "KapatDugmesi", ay.kiremit, "kapat", 130, Orta, new Vector2(390, 810));
            // 11 satır (2026-12-14 mağaza denetimi: "Gizlilik politikası" ile "Reklam izinleri" ayrıldı): satır 118, aralık 128;
            // y = 668 - 128 × sıra; ilk satırın üstü (727) ve son satırın altı (-671) eskisiyle aynı bantta. Oyunda görünür satırlar bu bantta ortalanarak
            // yeniden dizilir (OyunAkisi.SatirlariDiz: reklam izinleri yalnız gerektiği bölgede görünür).
            var (ses, sesY, sesS) = SatirDugme(ayrPanel, "SesSatiri", ay.camgobegi, "ses", "Ses: Açık", 668);
            var (muzik, muzikY, _) = SatirDugme(ayrPanel, "MuzikSatiri", ay.turuncu, "muzik", "Müzik: Açık", 540);
            var (titresim, titresimY, _) = SatirDugme(ayrPanel, "TitresimSatiri", ay.mor, "titresim", "Titreşim: Açık", 412);
            var (efekt, efektY, _) = SatirDugme(ayrPanel, "EfektSatiri", ay.hardal, "cark", "Kamera efektleri: Tam", 284);
            var (dil, dilY, _) = SatirDugme(ayrPanel, "DilSatiri", ay.turuncu, "dil", "Dil: Türkçe", 156);
            // satın alma (2026-12-13): reklamları kaldır + geri yükle (Apple şartı)
            var (reklamsiz, reklamsizY, _) = SatirDugme(ayrPanel, "ReklamsizSatiri", new Color(0.42f, 0.58f, 0.36f), "kalp", "Reklamları kaldır", 28);
            var (geriYukle, _, _) = SatirDugme(ayrPanel, "GeriYukleSatiri", ay.camgobegi, "tekrar", "Satın alımları geri yükle", -100, "ayarlar.geriYukle");
            var (emek, _, _) = SatirDugme(ayrPanel, "EmekSatiri", ay.mor, "bilgi", "Emeği geçenler", -228, "ayarlar.emek");
            var (gizlilik, _, _) = SatirDugme(ayrPanel, "GizlilikSatiri", ay.kahve, "kilit", "Gizlilik politikası", -356, "ayarlar.gizlilik");
            var (reklamIzin, _, _) = SatirDugme(ayrPanel, "ReklamIzinSatiri", ay.hardal, "kalkan", "Reklam izinleri", -484, "ayarlar.reklamIzin");
            // "İlerlemeyi sıfırla" satırı kaldırıldı (2026-12-15); kalan satırları OyunAkisi.SatirlariDiz ortalar
            var surum = Yazi(ayrPanel, "Surum", null, "Sürüm 0.1.0", 36, new Color(0.42f, 0.29f, 0.23f, 0.7f), false, new Vector2(0, -712), new Vector2(600, 50));
            var yapan = Yazi(ayrPanel, "Yapan", null, "Mekansuz Games", 40, new Color(0.42f, 0.29f, 0.23f, 0.85f), true, new Vector2(0, -768), new Vector2(600, 56));
            akis.ayarMuzikDugmesi = muzik; akis.ayarMuzikYazi = muzikY;
            akis.ayarlarEkrani = ayr; akis.ayarlarKarartma = ayrKar; akis.ayarlarPaneli = ayrPanel; akis.ayarKapatDugmesi = kapat;
            akis.ayarSesDugmesi = ses; akis.ayarSesYazi = sesY; akis.ayarSesSimge = sesS; akis.ayarEfektDugmesi = efekt; akis.ayarEfektYazi = efektY;
            akis.ayarTitresimDugmesi = titresim; akis.ayarTitresimYazi = titresimY;
            akis.ayarBildirimSimge = AssetDatabase.LoadAssetAtPath<Sprite>($"{Kok}/Arayuz/Doku/Simgeler/zil.png"); akis.ayarDestekSimge = AssetDatabase.LoadAssetAtPath<Sprite>($"{Kok}/Arayuz/Doku/Simgeler/zarf.png"); // "Bize yaz" (2026-12-26)
            akis.ayarEmekDugmesi = emek; akis.ayarGizlilikDugmesi = gizlilik; akis.ayarReklamIzinDugmesi = reklamIzin;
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

        /// Ayarlar satırı: geniş keçe düğme, solda simge, yazı düğmenin tam ortasında (2026-12-14: iki yanda eşit boşluk, simgeye girmez).
        static (KeceDugme, TMP_Text, Image) SatirDugme(RectTransform panel, string ad, Color renk, string simge, string yazi, float y, string anahtar = null)
        {
            var t = Kece(panel, ad, renk, new Vector2(700, 118), Orta, new Vector2(0, y), 59); // 11 satır sığsın (2026-12-14)
            var s = Simge(t, "Simge", simge, 74, new Vector2(-270, 0), Color.white);
            var m = Yazi(t, "Yazi", anahtar, yazi, 52, Color.white, true, new Vector2(0, 2), new Vector2(450, 100));
            m.fontSizeMin = 30;
            return (DugmeYap(t, false), m, s);
        }

    }
}
