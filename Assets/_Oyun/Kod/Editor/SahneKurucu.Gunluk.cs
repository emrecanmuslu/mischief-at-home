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
        static void GunlukKur(Transform tuval, OyunAkisi akis, RectTransform anaEkran)
        {
            var ay = ArayuzAyarlari.Ornek; Color beyaz = Color.white;
            foreach (var ad in new[] { "takvim", "sandik", "tik", "ampul", "oynat", "kalkan", "kalp", "kapat" })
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
            foreach (var g in sr.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            // Başlangıç paketi rozeti: pencerenin sağ üst köşesinde, hafif eğik, geri sayım
            var tr = Kece(anaEkran, "TeklifRozeti", ay.kiremit, new Vector2(300, 120), UstSag, new Vector2(-40 - 150, -470), 50);
            tr.localEulerAngles = new Vector3(0, 0, -6f);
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
            var kutular = new RectTransform[7]; var miktar = new TMP_Text[7]; var adlar = new TMP_Text[7]; var tikler = new Image[7]; var videolar = new RectTransform[7]; var ampuller = new Image[7];
            for (int i = 0; i < 7; i++)
            {
                bool yedi = i == 6;
                // üst sıra 4 kutu, alt sıra 2 kutu + geniş 7. gün (iki sıra da 740 genişlik, ortalı: simetrik)
                Vector2 yer = i < 4 ? new Vector2(-285 + i * 190, 340) : i < 6 ? new Vector2(-285 + (i - 4) * 190, 100) : new Vector2(190, 100);
                Vector2 boy = yedi ? new Vector2(360, 220) : new Vector2(170, 220);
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
            akis.takvimKutuTik = tikler; akis.takvimKutuVideo = videolar; akis.takvimKutuSimge = ampuller;
            akis.takvimAlDugmesi = takvimAl; akis.takvimAlYazi = takvimAlY; akis.takvimIkiKatDugmesi = takvimIki; akis.takvimIkiKatYazi = takvimIkiY;
            akis.takvimKapat = takvimKapat; akis.takvimBilgi = takvimBilgi;

            // ===== ÖDÜL PANOSU (takvim kutusu, sandık, satın alım) =====
            var (odul, op) = Pano("OdulEkrani", new Vector2(760, 860), ay.turuncu, null, "1. gün", false, out _);
            var odulBaslik = op.Find("Serit/Yazi").GetComponent<TMP_Text>();
            var odulSimge = Simge(op, "Simge", "ampul", 280, new Vector2(0, 120), Color.white);
            var odulYazi = Metin(op, "Yazi", null, "+1 ipucu", 60, ay.yaziKahve, new Vector2(0, -130), new Vector2(640, 170));
            var (odulTamam, _) = Dugme(op, "TamamDugmesi", ay.turuncu, new Vector2(480, 140), -320, "odul.tamam", "Harika!", 64);
            var kf = Bos2("Konfeti", odul.ekran); kf.anchoredPosition = new Vector2(0, -100);
            var odulKonfeti = kf.gameObject.AddComponent<KeceKonfeti>();
            akis.odulPano = odul; akis.odulSimge = odulSimge; akis.odulBaslik = odulBaslik; akis.odulYazi = odulYazi; akis.odulTamam = odulTamam; akis.odulKonfeti = odulKonfeti;

            // ===== İPUCU DÜKKÂNI =====
            var (dukkan, dp) = Pano("DukkanEkrani", new Vector2(860, 1320), ay.camgobegi, "dukkan.baslik", "İpucu", true, out var dukkanKapat);
            var dukkanSayi = Yazi(dp, "Sayi", null, "İpucun: 0", 50, ay.yaziKahve, true, new Vector2(0, 500), new Vector2(600, 70));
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
                    var et = Kece(sat, "Etiket", i == 2 ? ay.kiremit : ay.mor, new Vector2(230, 56), Orta, new Vector2(215, 86), 28);
                    var ek = et.GetComponent<Kece>(); ek.dikis = false; ek.golgeKayma = 3; ek.Kur();
                    Yazi(et, "Yazi", etiketA[i], etiketM[i], 30, beyaz, true, new Vector2(0, 2), new Vector2(210, 44)).fontSizeMin = 18;
                }
                paketD[i] = DugmeYap(sat, false);
            }
            Metin(dp, "Bilgi", "dukkan.bilgi", "İpucu kullanmadan bitirdiğin her seviye +1 ipucu verir.", 38, ay.yaziKahve, new Vector2(0, -510), new Vector2(720, 110));
            akis.dukkanPano = dukkan; akis.dukkanKapat = dukkanKapat; akis.dukkanReklam = rekD; akis.dukkanReklamYazi = rekY; akis.dukkanSayi = dukkanSayi;
            akis.dukkanPaket = paketD; akis.dukkanFiyat = fiyat;

            // ===== BAŞLANGIÇ PAKETİ =====
            var (teklif, kp) = Pano("TeklifEkrani", new Vector2(860, 1180), ay.kiremit, "teklif.baslik", "Başlangıç Paketi", true, out var teklifKapat);
            RectTransform Madde(string ad, string simge, Color renk, string anahtar, string m, float y)
            {
                var sat = Kece(kp, ad, new Color(0.54f, 0.42f, 0.33f, 0.14f), new Vector2(720, 150), Orta, new Vector2(0, y), 50);
                var sk = sat.GetComponent<Kece>(); sk.dikis = false; sk.golge = false; sk.Kur();
                Simge(sat, "Simge", simge, 96, new Vector2(-270, 0), renk);
                var t = Yazi(sat, "Yazi", anahtar, m, 50, ay.yaziKahve, true, new Vector2(60, 2), new Vector2(520, 110));
                t.alignment = TextAlignmentOptions.Left; t.fontSizeMin = 28;
                return sat;
            }
            Madde("Ipucu", "ampul", ay.hardal, "teklif.ipucu", "10 ipucu", 340);
            Madde("Reklamsiz", "kalkan", new Color(0.42f, 0.58f, 0.36f), "teklif.reklamsiz", "Reklamsız oyun, sonsuza dek", 170);
            Metin(kp, "Firsat", "teklif.firsat", "Tek seferlik fırsat!", 56, ay.turuncu, new Vector2(0, 10), new Vector2(720, 80));
            var teklifSure = Yazi(kp, "Sure", null, "Bitmesine: 71:59:59", 40, ay.yaziKahve, false, new Vector2(0, -80), new Vector2(720, 60));
            var (teklifAl, teklifFiyat) = Dugme(kp, "AlDugmesi", ay.turuncu, new Vector2(640, 170), -300, null, "AL", 72, true);
            akis.teklifPano = teklif; akis.teklifAl = teklifAl; akis.teklifKapat = teklifKapat; akis.teklifFiyat = teklifFiyat; akis.teklifSure = teklifSure;

            // ===== PUAN İSTEĞİ =====
            var (puan, pp) = Pano("PuanEkrani", new Vector2(800, 860), ay.turuncu, "puan.baslik", "Beğendin mi?", false, out _);
            Simge(pp, "Kalp", "kalp", 190, new Vector2(0, 190), ay.kiremit);
            Metin(pp, "Yazi", "puan.soru", "Mischief at Home hoşuna gitti mi?", 54, ay.yaziKahve, new Vector2(0, 10), new Vector2(660, 150));
            var (puanEvet, _) = Dugme(pp, "EvetDugmesi", ay.turuncu, new Vector2(560, 150), -180, "puan.evet", "Çok sevdim!", 64, true);
            var hayir = Kece(pp, "HayirDugmesi", new Color(0.54f, 0.42f, 0.33f, 0.16f), new Vector2(400, 100), Orta, new Vector2(0, -330), 50);
            var hk = hayir.GetComponent<Kece>(); hk.dikis = false; hk.golge = false; hk.Kur();
            Yazi(hayir, "Yazi", "puan.hayir", "Pek değil", 42, ay.yaziKahve, true, new Vector2(0, 2), new Vector2(360, 70));
            akis.puanPano = puan; akis.puanEvet = puanEvet; akis.puanHayir = DugmeYap(hayir, false);
        }
    }
}
