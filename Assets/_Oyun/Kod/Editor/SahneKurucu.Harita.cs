using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Menü arka planı ve dünya haritası (kullanıcı kararı 2026-12-13): açılışta arkada 3B oda yerine puantiyeli krem
    /// duvar kâğıdı; OYNA → harita: bölümler alt alta (başında kazanılan yıldız), her bölümde seviyeler zikzak yol üstünde.
    /// Düğümler bölüm listesinden kurulurken dizilir; durumları HaritaEkrani günceller.
    /// </summary>
    public static partial class SahneKurucu
    {
        const float DugumCap = 196f, SatirAra = 262f, BaslikBoy = 190f;

        /// Bölüm grupları (seviye sayısı) ve renkleri. Seviye sayısını aşan grup haritada "Yakında" görünür.
        static BolumGrubu[] VarsayilanGruplar()
        {
            var ay = ArayuzAyarlari.Ornek;
            return new[]
            {
                new BolumGrubu { ad = new Metin("harita.grup1", "Yaramazlık Başlıyor"), adet = 5, renk = ay.turuncu },
                new BolumGrubu { ad = new Metin("harita.grup2", "Evin Her Köşesi"), adet = 5, renk = ay.camgobegi },
                new BolumGrubu { ad = new Metin("harita.grup3", "Büyük Plan"), adet = 5, renk = ay.mor },
            };
        }

        /// Ekranın tamamını kaplayan menü arka planı (güvenli alan dışı dahil): krem + puantiye.
        static RectTransform MenuArkaPlanKur(Transform tuval)
        {
            var ay = ArayuzAyarlari.Ornek;
            var ap = Bos2("MenuArkaPlan", tuval); Doldur(ap); ap.SetAsFirstSibling();
            var zemin = ap.gameObject.AddComponent<Image>(); zemin.color = ay.krem; zemin.raycastTarget = true;
            var p = Bos2("Puantiye", ap); Doldur(p);
            var pi = p.gameObject.AddComponent<Image>(); pi.sprite = Sprite_("Puantiye"); pi.type = Image.Type.Tiled;
            pi.pixelsPerUnitMultiplier = 0.45f; pi.color = new Color(1f, 0.97f, 0.92f, 1f); pi.raycastTarget = false;
            // alt ve üstte yumuşak kahve kenar (keçe pano hissi)
            var alt = Resim(ap, "AltGolge", Sprite_("Golge"), new Color(0.45f, 0.30f, 0.20f, 0.18f), Vector2.zero, Vector2.zero);
            alt.rectTransform.anchorMin = new Vector2(-0.2f, -0.1f); alt.rectTransform.anchorMax = new Vector2(1.2f, 0.12f);
            alt.rectTransform.offsetMin = alt.rectTransform.offsetMax = Vector2.zero; alt.type = Image.Type.Sliced;
            return ap;
        }

        /// Ana ekranın ortası: duvara iğneyle tutturulmuş iki pastel boya resim (salon manzarası, çocuğun kedi resmi).
        static void AnaSusKur(RectTransform anaEkran)
        {
            var ay = ArayuzAyarlari.Ornek;
            void Pano(string ad, string doku, Vector2 yer, Vector2 boy, float aci, Color cerceve)
            {
                var k = Kece(anaEkran, ad, cerceve, boy + new Vector2(56, 56), Orta, yer, 26);
                k.localEulerAngles = new Vector3(0, 0, aci);
                var kk = k.GetComponent<Kece>(); kk.dikis = false; kk.Kur();
                var r = Bos2("Resim", k); Yerlestir(r, Orta, Vector2.zero, boy);
                var ri = r.gameObject.AddComponent<RawImage>(); ri.raycastTarget = false;
                ri.texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{SusKlasor}/{doku}.png");
                var igne = Kece(k, "Igne", ay.kiremit, new Vector2(40, 40), UstOrta, new Vector2(0, -16), 20);
                var ik = igne.GetComponent<Kece>(); ik.dikis = false; ik.golgeKayma = 5; ik.Kur();
            }
            Pano("ResimManzara", "Tablo_Salon", new Vector2(-40, 210), new Vector2(640, 350), -4f, new Color(0.62f, 0.42f, 0.28f));
            Pano("ResimKedi", "Tablo_Cocuk", new Vector2(250, -190), new Vector2(250, 345), 7f, new Color(0.80f, 0.62f, 0.42f));
        }

        static HaritaEkrani HaritaKur(RectTransform guvenli, BolumListesi liste)
        {
            var ay = ArayuzAyarlari.Ornek;
            foreach (var ad in new[] { "asagi", "kilit" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (AssetDatabase.LoadAssetAtPath<Sprite>(yol) == null) SpriteAyarlaYol(yol);
            }
            var kok = Bos2("HaritaEkrani", guvenli); Doldur(kok);
            var h = kok.gameObject.AddComponent<HaritaEkrani>();
            Color beyaz = Color.white;

            // ---- kaydırma alanı (üst çubuğun altında)
            var kay = Bos2("Kaydirma", kok); Doldur(kay); kay.offsetMax = new Vector2(0, -190);
            var kayIm = kay.gameObject.AddComponent<Image>(); kayIm.color = new Color(1, 1, 1, 0); // boş yerden de kaydırılsın
            kay.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 40);
            var sr = kay.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Elastic;
            sr.elasticity = 0.12f; sr.inertia = true; sr.decelerationRate = 0.12f; sr.scrollSensitivity = 30f;
            var icerik = Bos2("Icerik", kay);
            icerik.anchorMin = new Vector2(0, 1); icerik.anchorMax = new Vector2(1, 1); icerik.pivot = new Vector2(0.5f, 1);
            sr.viewport = kay; sr.content = icerik;

            int n = liste != null && liste.bolumler != null ? liste.bolumler.Length : 0;
            var gruplar = liste != null && liste.gruplar != null && liste.gruplar.Length > 0 ? liste.gruplar : VarsayilanGruplar();
            var dugmeler = new KeceDugme[n]; var numaralar = new TMP_Text[n]; var yildizlar = new Image[n * 3];
            var grupYildiz = new TMP_Text[gruplar.Length]; var grupIlk = new int[gruplar.Length]; var grupAdet = new int[gruplar.Length];
            var grupBaslik = new TMP_Text[gruplar.Length]; var grupAd = new TMP_Text[gruplar.Length];

            float y = -70f; int sira = 0;
            for (int g = 0; g < gruplar.Length; g++)
            {
                var gr = gruplar[g];
                int adet = Mathf.Clamp(n - sira, 0, gr.adet);
                bool yakinda = adet == 0;
                grupIlk[g] = sira; grupAdet[g] = adet;
                var renk = yakinda ? new Color(0.70f, 0.64f, 0.58f) : gr.renk;
                // bölüm başlığı: ad ve kazanılan yıldız
                var b = Kece(icerik, "Bolum" + (g + 1), renk, new Vector2(920, BaslikBoy), UstOrta, new Vector2(0, y - BaslikBoy / 2f), 64);
                grupBaslik[g] = Yazi(b, "Baslik", null, "Bölüm " + (g + 1), 64, beyaz, true, new Vector2(-150, 32), new Vector2(560, 80));
                grupBaslik[g].alignment = TextAlignmentOptions.Left;
                grupAd[g] = Yazi(b, "Ad", null, gr.ad.turkce, 40, new Color(1, 1, 1, 0.92f), false, new Vector2(-150, -40), new Vector2(560, 60));
                grupAd[g].alignment = TextAlignmentOptions.Left;
                if (!yakinda)
                {
                    var rozet = Kece(b, "Yildiz", ay.krem, new Vector2(230, 96), Orta, new Vector2(300, 0), 48);
                    var rk = rozet.GetComponent<Kece>(); rk.dikis = false; rk.golgeKayma = 6; rk.Kur();
                    Simge(rozet, "Simge", "yildiz", 56, new Vector2(-64, 2), ay.yildizSari);
                    grupYildiz[g] = Yazi(rozet, "Sayi", null, "0/15", 46, ay.yaziKahve, true, new Vector2(30, 0), new Vector2(140, 70));
                }
                else
                {
                    Simge(b, "Kilit", "kilit", 84, new Vector2(330, 0), new Color(1, 1, 1, 0.8f));
                    grupAd[g].text = "Yakında…";
                }
                y -= BaslikBoy + 120f;

                // seviyeler: zikzak yol
                Vector2 onceki = default;
                for (int k = 0; k < adet; k++, sira++)
                {
                    var p = new Vector2(Mathf.Sin(k * 1.15f) * 250f, y - DugumCap / 2f);
                    if (k > 0)
                        for (int t = 1; t <= 4; t++)
                        {
                            var nok = Vector2.Lerp(onceki, p, t / 5f);
                            var dot = Kece(icerik, "Nokta", new Color(0.55f, 0.38f, 0.27f, 0.6f), new Vector2(28, 28), UstOrta, nok, 14);
                            var dk = dot.GetComponent<Kece>(); dk.dikis = false; dk.golge = false; dk.Kur();
                            dot.SetAsFirstSibling();
                        }
                    onceki = p;
                    var d = Kece(icerik, "Seviye" + (sira + 1), renk, new Vector2(DugumCap, DugumCap), UstOrta, p, DugumCap / 2f);
                    numaralar[sira] = Yazi(d, "No", null, (sira + 1).ToString(), 92, beyaz, true, new Vector2(0, 6), new Vector2(150, 120));
                    for (int s = 0; s < 3; s++)
                    {
                        var ys = Simge(d, "Yildiz" + s, "yildiz", s == 1 ? 62 : 52, new Vector2((s - 1) * 58, s == 1 ? -118 : -108), ay.yildizSari);
                        ys.rectTransform.localEulerAngles = new Vector3(0, 0, (1 - s) * 14);
                        yildizlar[sira * 3 + s] = ys;
                    }
                    dugmeler[sira] = DugmeYap(d, false);
                    y -= SatirAra;
                }
                y -= adet > 0 ? 40f : 0f;
            }
            icerik.sizeDelta = new Vector2(0, -y + 120f);

            var isaret = Simge(icerik, "Isaret", "asagi", 96, Vector2.zero, ay.kiremit).rectTransform;
            isaret.anchorMin = isaret.anchorMax = UstOrta;

            // ---- üst çubuk
            var geri = YuvarlakDugme(kok, "GeriDugmesi", ay.mor, "ev", 120, UstSol, new Vector2(36 + 60, -90));
            var baslik = Kece(kok, "Baslik", ay.krem, new Vector2(520, 112), UstOrta, new Vector2(0, -90), 56);
            DikisRengi(baslik, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            Yazi(baslik, "Yazi", "harita.baslik", "Yaramaz Ev", 60, ay.yaziKahve, true, new Vector2(0, 2), new Vector2(460, 90));
            var top = Kece(kok, "Yildizlar", ay.camgobegi, new Vector2(210, 100), UstSag, new Vector2(-36 - 105, -90), 50);
            Simge(top, "Yildiz", "yildiz", 58, new Vector2(-48, 2), ay.yildizSari);
            var topSayi = Yazi(top, "Sayi", null, "0", 58, beyaz, true, new Vector2(30, 0), new Vector2(100, 80));

            h.kaydirma = sr; h.icerik = icerik; h.geriDugmesi = geri; h.toplamYildiz = topSayi;
            h.dugmeler = dugmeler; h.numaralar = numaralar; h.yildizlar = yildizlar;
            h.grupYildiz = grupYildiz; h.grupIlk = grupIlk; h.grupAdet = grupAdet; h.isaret = isaret;
            h.grupBaslik = grupBaslik; h.grupAd = grupAd; h.gruplar = gruplar;
            return h;
        }
    }
}
