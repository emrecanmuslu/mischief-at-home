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
        const float DugumCap = 196f, SatirAra = 262f, BaslikBoy = 190f, HaritaUstBoy = 270f;

        /// Bölüm grupları (seviye sayısı) ve renkleri. Seviye sayısını aşan grup haritada "Yakında" görünür.
        static BolumGrubu[] VarsayilanGruplar()
        {
            var ay = ArayuzAyarlari.Ornek;
            return new[]
            {
                // Dünya 1 (2026-12-14): 5 bölüm × 8 seviye
                new BolumGrubu { ad = new Metin("harita.b1", "Günaydın"), adet = 8, renk = ay.turuncu },
                new BolumGrubu { ad = new Metin("harita.b2", "Öğle Telaşı"), adet = 8, renk = ay.camgobegi },
                new BolumGrubu { ad = new Metin("harita.b3", "Misafir Geliyor"), adet = 8, renk = ay.mor },
                new BolumGrubu { ad = new Metin("harita.b4", "Bahçe Günü"), adet = 8, renk = ay.hardal },
                new BolumGrubu { ad = new Metin("harita.b5", "Uyku Vakti"), adet = 8, renk = new Color(0.32f, 0.36f, 0.58f) },
                // Dünya 2 (Aşama 6, 2026-12-19): 5 bölüm × 8 seviye (41–80); seviyesi gelmeyen bölüm haritada kilitli "Yakında…"
                new BolumGrubu { ad = new Metin("harita.b6", "Ebeveynlerin Dünyası"), adet = 8, renk = new Color(0.831f, 0.447f, 0.416f) },
                new BolumGrubu { ad = new Metin("harita.b7", "Kiler ve Tamirat"), adet = 8, renk = new Color(0.431f, 0.608f, 0.498f) },
                new BolumGrubu { ad = new Metin("harita.b8", "Balkon Esintisi"), adet = 8, renk = new Color(0.357f, 0.584f, 0.722f) },
                new BolumGrubu { ad = new Metin("harita.b9", "Çatı Katı Hazinesi"), adet = 8, renk = new Color(0.788f, 0.541f, 0.243f) },
                new BolumGrubu { ad = new Metin("harita.b10", "Büyük Gece Operasyonu"), adet = 8, renk = new Color(0.204f, 0.235f, 0.400f) },
                // Dünya 3: 5 bölüm × 8 seviye (81–120)
                new BolumGrubu { ad = new Metin("harita.b11", "Yazlığa Hoş Geldiniz"), adet = 8, renk = new Color(0.294f, 0.639f, 0.710f) },
                new BolumGrubu { ad = new Metin("harita.b12", "Büyükanne Mutfağı"), adet = 8, renk = new Color(0.898f, 0.682f, 0.267f) },
                new BolumGrubu { ad = new Metin("harita.b13", "Güneşli Avlu"), adet = 8, renk = new Color(0.875f, 0.478f, 0.369f) },
                new BolumGrubu { ad = new Metin("harita.b14", "Yazlık Festival"), adet = 8, renk = new Color(0.447f, 0.620f, 0.388f) },
                new BolumGrubu { ad = new Metin("harita.b15", "Yıldızlı Yaz Gecesi"), adet = 8, renk = new Color(0.180f, 0.247f, 0.420f) },
                // Dünya 4 (mobil test 2026-12-21): yer tutucu, seviyesi yok; haritada 121–160 soluk ve kilitli "Yakında…"
                new BolumGrubu { ad = new Metin("harita.yakinda", "Yakında…"), adet = 8, renk = ay.turuncu },
                new BolumGrubu { ad = new Metin("harita.yakinda", "Yakında…"), adet = 8, renk = ay.camgobegi },
                new BolumGrubu { ad = new Metin("harita.yakinda", "Yakında…"), adet = 8, renk = ay.mor },
                new BolumGrubu { ad = new Metin("harita.yakinda", "Yakında…"), adet = 8, renk = ay.hardal },
                new BolumGrubu { ad = new Metin("harita.yakinda", "Yakında…"), adet = 8, renk = new Color(0.32f, 0.36f, 0.58f) },
            };
        }

        /// Dünyalar (Aşama 6, 2026-12-19): her biri 5 bölüm grubu. Haritada altta sekme; her dünyanın ayrı kaydırılan yolu.
        static Dunya[] VarsayilanDunyalar() => new[]
        {
            new Dunya { ad = new Metin("harita.d1", "Ev Macerası"), ilkGrup = 0, grupSayisi = 5, renk = ArayuzAyarlari.Ornek.turuncu },
            new Dunya { ad = new Metin("harita.d2", "Büyük Kaçış"), ilkGrup = 5, grupSayisi = 5, renk = new Color(0.831f, 0.447f, 0.416f) },
            new Dunya { ad = new Metin("harita.d3", "Kumsal Firarı"), ilkGrup = 10, grupSayisi = 5, renk = new Color(0.294f, 0.639f, 0.710f) },
            // Dünya 4 (mobil test 2026-12-21): yalnız "Yakında" kartı; adı ve teması yer tutucu, seviyesi gelince değişir
            new Dunya { ad = new Metin("harita.yakinda", "Yakında…"), ilkGrup = 15, grupSayisi = 5, renk = new Color(0.62f, 0.58f, 0.55f) },
        };

        /// Bölüm listesinin grup/dünya tanımı eskiyse (Dünya 1 dönemi: 6 grup, dünya yok) varsayılana çekilir.
        static void ListeDunyalariAyarla(BolumListesi liste)
        {
            if (liste == null) return;
            bool degisti = false;
            if (liste.gruplar == null || liste.gruplar.Length < 15) { liste.gruplar = VarsayilanGruplar(); degisti = true; }
            else if (liste.gruplar.Length < VarsayilanGruplar().Length)
            {
                // eksik (yer tutucu) gruplar sona eklenir; kayıtlı grupların ayarı korunur (Dünya 4, 2026-12-21)
                var v = VarsayilanGruplar(); var yeni = new BolumGrubu[v.Length];
                for (int i = 0; i < v.Length; i++) yeni[i] = i < liste.gruplar.Length ? liste.gruplar[i] : v[i];
                liste.gruplar = yeni; degisti = true;
            }
            if (liste.dunyalar == null || liste.dunyalar.Length == 0) { liste.dunyalar = VarsayilanDunyalar(); degisti = true; }
            else if (liste.dunyalar.Length < VarsayilanDunyalar().Length)
            {
                var v = VarsayilanDunyalar(); var yeni = new Dunya[v.Length];
                for (int i = 0; i < v.Length; i++) yeni[i] = i < liste.dunyalar.Length ? liste.dunyalar[i] : v[i];
                liste.dunyalar = yeni; degisti = true;
            }
            else
            {
                // Dünya adları (kullanıcı kararı 2026-12-20): kayıtlı liste eski adı taşıyorsa varsayılan ada çekilir.
                var v = VarsayilanDunyalar();
                for (int i = 0; i < liste.dunyalar.Length && i < v.Length; i++)
                {
                    var d = liste.dunyalar[i];
                    if (d.ad == null || d.ad.anahtar != v[i].ad.anahtar || d.ad.turkce != v[i].ad.turkce) { d.ad = v[i].ad; degisti = true; }
                }
            }
            if (degisti) { EditorUtility.SetDirty(liste); AssetDatabase.SaveAssets(); }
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

            // ---- kaydırma alanı (üst çubuğun ve altındaki albüm rozetinin altında; 2026-12-15: rozet yolun üstüne binmesin)
            ListeDunyalariAyarla(liste);
            // tur10 · C (2026-12-21): üstteki dünya şeridi kalktı; yol albüm rozetinin altından alttaki dünya rafının üstüne kadar
            var kay = Bos2("Kaydirma", kok); Doldur(kay); kay.offsetMax = new Vector2(0, -HaritaUstBoy); kay.offsetMin = new Vector2(0, RafBoy - 24f);
            var kayIm = kay.gameObject.AddComponent<Image>(); kayIm.color = new Color(1, 1, 1, 0); // boş yerden de kaydırılsın
            kay.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 40);
            var sr = kay.gameObject.AddComponent<ScrollRect>();
            sr.horizontal = false; sr.vertical = true; sr.movementType = ScrollRect.MovementType.Elastic;
            sr.elasticity = 0.12f; sr.inertia = true; sr.decelerationRate = 0.12f; sr.scrollSensitivity = 30f;
            // performans paketi 4 (2026-12-21): yolların hepsi tek kökte kurulur, sonunda prefab olarak kaydedilip sahneden çıkar
            var icKok = Bos2("HaritaIcerik", kay); Doldur(icKok);
            RectTransform IcerikYap(string ad)
            {
                var ic = Bos2(ad, icKok);
                ic.anchorMin = new Vector2(0, 1); ic.anchorMax = new Vector2(1, 1); ic.pivot = new Vector2(0.5f, 1);
                return ic;
            }
            var dunyalar = liste != null && liste.dunyalar != null && liste.dunyalar.Length > 0 ? liste.dunyalar : VarsayilanDunyalar();
            var dunyaIcerik = new RectTransform[dunyalar.Length]; var dunyaIlk = new int[dunyalar.Length]; var dunyaAdet = new int[dunyalar.Length];
            var icerik = IcerikYap("Icerik");
            sr.viewport = kay; sr.content = icerik;

            int n = liste != null && liste.bolumler != null ? liste.bolumler.Length : 0;
            var gruplar = liste != null && liste.gruplar != null && liste.gruplar.Length > 0 ? liste.gruplar : VarsayilanGruplar();
            var dugmeler = new KeceDugme[n]; var numaralar = new TMP_Text[n]; var yildizlar = new Image[n * 3];
            var grupYildiz = new TMP_Text[gruplar.Length]; var grupIlk = new int[gruplar.Length]; var grupAdet = new int[gruplar.Length];
            var grupBaslik = new TMP_Text[gruplar.Length]; var grupAd = new TMP_Text[gruplar.Length];

            // tur5 · A2 "Yamalı zemin + yol başı madalyonu" (kullanıcı seçimi 2026-12-14): oda adı yazılmaz (oda bir daha
            // gelmeyecekmiş gibi görünüyordu); her grup ayrı desenli kumaş yaması, yolu grubun yıldızını gösteren keçe madalyondan
            // başlar; yol kenarında düğme, yumak, makara, küçük yama süsleri.
            RectTransform Katman(string ad) { var k = Bos2(ad, icerik); k.anchorMin = Vector2.zero; k.anchorMax = Vector2.one; k.offsetMin = k.offsetMax = Vector2.zero; return k; }
            RectTransform zemin = null, susK = null, yolK = null;
            string[] desenler = { "Yama_Ekose", "Yama_Puantiye", "Yama_Cizgi" };
            Color[] zeminRenk = { new(0.90f, 0.77f, 0.66f), new(0.80f, 0.86f, 0.82f), new(0.81f, 0.77f, 0.82f) };
            foreach (var dn in desenler) SpriteAyarla(dn, 0, true, false); // yalnız arayüzde: mip yok (performans paketi 3)
            SpriteAyarla("Yama_Kare", 0, true, false);
            Color[] susRenk = { ay.kiremit, ay.camgobegi, ay.hardal, ay.mor, ay.turuncu };
            int susSira = 0;
            void Sus(Vector2 yer, float aci, bool soluk)
            {
                int tur = susSira++ % 4; var renk = susRenk[susSira % susRenk.Length]; if (soluk) renk.a = 0.6f;
                if (tur == 0) // küçük desenli yama
                {
                    var y = Kece(susK, "Yama", renk, new Vector2(120, 100), UstOrta, yer, 22); y.localEulerAngles = new Vector3(0, 0, aci);
                    var di = Bos2("Desen", y); Yerlestir(di, Orta, Vector2.zero, new Vector2(100, 80));
                    var im = di.gameObject.AddComponent<Image>(); im.sprite = Sprite_(desenler[susSira % 3] == "Yama_Cizgi" ? "Yama_Kare" : desenler[susSira % 3]); im.type = Image.Type.Tiled; im.pixelsPerUnitMultiplier = 2.2f; im.raycastTarget = false;
                }
                else if (tur == 1) // dört delikli düğme
                {
                    var b = Kece(susK, "Dugme", renk, new Vector2(76, 76), UstOrta, yer, 38); var bk = b.GetComponent<Kece>(); bk.dikis = false; bk.golgeKayma = 4; bk.Kur();
                    foreach (var o in new[] { new Vector2(-11, 11), new Vector2(11, 11), new Vector2(-11, -11), new Vector2(11, -11) })
                    { var dl = Kece(b, "Delik", new Color(0.29f, 0.2f, 0.15f, 0.55f), new Vector2(13, 13), Orta, o, 6.5f); var dk2 = dl.GetComponent<Kece>(); dk2.dikis = false; dk2.golge = false; dk2.Kur(); }
                }
                else if (tur == 2) { var ym = Simge(susK, "Yumak", "yumak", 96, yer, renk); ym.rectTransform.anchorMin = ym.rectTransform.anchorMax = UstOrta; ym.rectTransform.anchoredPosition = yer; ym.rectTransform.localEulerAngles = new Vector3(0, 0, aci); }
                else // iplik makarası
                {
                    var m = Bos2("Makara", susK); Yerlestir(m, UstOrta, yer, new Vector2(80, 100)); m.localEulerAngles = new Vector3(0, 0, aci);
                    var tahta = new Color(0.72f, 0.55f, 0.38f, soluk ? 0.6f : 1f);
                    foreach (float yy in new[] { 40f, -40f }) { var u = Kece(m, "Uc", tahta, new Vector2(78, 18), Orta, new Vector2(0, yy), 9); var uk = u.GetComponent<Kece>(); uk.dikis = false; uk.Kur(); }
                    var ip = Kece(m, "Iplik", renk, new Vector2(56, 66), Orta, Vector2.zero, 10); ip.SetSiblingIndex(0);
                }
                foreach (var g2 in susK.GetComponentsInChildren<Graphic>()) g2.raycastTarget = false;
            }

            float y = -60f; int sira = 0;
            for (int w = 0; w < dunyalar.Length; w++)
            {
            // her dünyanın kendi yolu (ayrı kaydırılan içerik; yalnız seçili dünya açık)
            if (w > 0) icerik = IcerikYap("Icerik_D" + (w + 1));
            dunyaIcerik[w] = icerik; dunyaIlk[w] = sira;
            zemin = Katman("Zemin"); susK = Katman("Susler"); yolK = Katman("Yol");
            y = -60f;
            // seviyesi hiç gelmemiş dünya (Dünya 4, 2026-12-21): düğümleri soluk yer tutucu olarak dizilir (dokunuş yok, açılmaz)
            bool yerTutucu = sira >= n; int ytSira = sira;
            for (int g = dunyalar[w].ilkGrup; g < dunyalar[w].ilkGrup + dunyalar[w].grupSayisi && g < gruplar.Length; g++)
            {
                var gr = gruplar[g];
                int adet = Mathf.Clamp(n - sira, 0, gr.adet);
                bool yakinda = adet == 0;
                grupIlk[g] = sira; grupAdet[g] = adet;
                var renk = yakinda ? new Color(0.70f, 0.64f, 0.58f) : gr.renk;
                float grupUst = y;
                // yol başı madalyonu: grubun yıldızı (yakında: kilit)
                const float MadCap = 230f;
                var madY = y - 40f - MadCap / 2f;
                var mad = Kece(icerik, "Madalyon" + (g + 1), renk, new Vector2(MadCap, MadCap), UstOrta, new Vector2(0, madY), MadCap / 2f);
                for (int t = 0; t < 2; t++)
                {
                    var kurdele = Kece(mad, "Kurdele" + t, renk * new Color(0.8f, 0.8f, 0.8f, 1f), new Vector2(54, 120), Orta, new Vector2(t == 0 ? -42 : 42, -118), 10);
                    kurdele.localEulerAngles = new Vector3(0, 0, t == 0 ? -12f : 12f); kurdele.SetAsFirstSibling();
                    var kk2 = kurdele.GetComponent<Kece>(); kk2.dikis = false; kk2.Kur();
                }
                var madIc = Kece(mad, "Ic", ay.krem, new Vector2(172, 172), Orta, Vector2.zero, 86); var mik = madIc.GetComponent<Kece>(); mik.golge = false; mik.Kur();
                if (!yakinda)
                {
                    Simge(madIc, "Yildiz", "yildiz3B", 84, new Vector2(0, 36), Color.white);
                    grupYildiz[g] = Yazi(madIc, "Sayi", null, "0/15", 50, ay.yaziKahve, true, new Vector2(0, -28), new Vector2(160, 64)); grupYildiz[g].fontSizeMin = 30;
                }
                else
                {
                    Simge(madIc, "Kilit", "kilit", 58, new Vector2(0, 30), new Color(0.54f, 0.47f, 0.40f));
                    grupAd[g] = Yazi(madIc, "Ad", "harita.yakinda", "Yakında…", 36, ay.yaziKahve, true, new Vector2(0, -30), new Vector2(160, 56)); grupAd[g].fontSizeMin = 22;
                    mad.GetComponent<Kece>().RenkAyarla(new Color(renk.r, renk.g, renk.b, 0.85f));
                }
                // madalyonun iki yanında simetrik süs; madalyona değmesin (yarıçap 115 + süs 60 + boşluk)
                Sus(new Vector2(-265, madY + 15), -12f, yakinda); Sus(new Vector2(265, madY + 15), 12f, yakinda);
                y = madY - MadCap / 2f - 150f;

                // seviyeler: zikzak yol (madalyondan başlar)
                Vector2 onceki = new Vector2(0, madY);
                for (int k = 0; k < adet; k++, sira++)
                {
                    var p = new Vector2(Mathf.Sin(k * 1.15f + 0.6f) * 250f, y - DugumCap / 2f);
                    for (int t = 1; t <= 4; t++)
                    {
                        var nok = Vector2.Lerp(onceki, p, t / 5f);
                        var dot = Kece(yolK, "Nokta", new Color(0.55f, 0.38f, 0.27f, 0.6f), new Vector2(28, 28), UstOrta, nok, 14);
                        var dk = dot.GetComponent<Kece>(); dk.dikis = false; dk.golge = false; dk.Kur();
                    }
                    onceki = p;
                    // özel seviyeler (2026-12-14): Bonus = altın hediye kutusu (köşeli keçe, çapraz kurdele, tepede fiyonk);
                    // Ters Gün = yeşil düğüm, tepede kalp rozeti. Süsler tepede ortada: düğüm simetrik kalır.
                    var ozel = liste.bolumler[sira] != null ? liste.bolumler[sira].ozel : BolumOzel.Normal;
                    var dRenk = yakinda ? renk : ozel == BolumOzel.Bonus ? new Color(0.91f, 0.68f, 0.24f) : ozel == BolumOzel.TersGun ? new Color(0.36f, 0.62f, 0.40f) : renk;
                    var d = Kece(icerik, "Seviye" + (sira + 1), dRenk, new Vector2(DugumCap, DugumCap), UstOrta, p, ozel == BolumOzel.Bonus ? 44f : DugumCap / 2f);
                    if (ozel == BolumOzel.Bonus)
                    {
                        var kurdeleRenk = new Color(0.80f, 0.30f, 0.24f);
                        foreach (var boyut in new[] { new Vector2(40, DugumCap - 6), new Vector2(DugumCap - 6, 40) })
                        {
                            var kd = Kece(d, "Kurdele", kurdeleRenk, boyut, Orta, Vector2.zero, 8);
                            var kdk = kd.GetComponent<Kece>(); kdk.golge = false; kdk.Kur();
                        }
                        Simge(d, "Fiyonk", "fiyonk", 118, new Vector2(0, DugumCap / 2f + 4f), kurdeleRenk);
                    }
                    else if (ozel == BolumOzel.TersGun)
                    {
                        var roz = Kece(d, "KalpRozet", new Color(0.86f, 0.42f, 0.46f), new Vector2(74, 74), Orta, new Vector2(0, DugumCap / 2f + 2f), 37);
                        Simge(roz, "Kalp", "kalp", 42, Vector2.zero, beyaz);
                    }
                    if (ozel == BolumOzel.Bonus)
                    {
                        // numara kurdelenin ortasındaki krem etikette (kurdele üstünde okunmuyordu)
                        var et = Kece(d, "Etiket", ay.krem, new Vector2(116, 116), Orta, Vector2.zero, 58);
                        DikisRengi(et, new Color(0.80f, 0.30f, 0.24f, 0.9f));
                        numaralar[sira] = Yazi(et, "No", null, (sira + 1).ToString(), 76, ay.yaziKahve, true, new Vector2(0, 4), new Vector2(100, 96));
                    }
                    else numaralar[sira] = Yazi(d, "No", null, (sira + 1).ToString(), 92, beyaz, true, new Vector2(0, 6), new Vector2(150, 120));
                    for (int s = 0; s < 3; s++)
                    {
                        // 3B yıldız (2026-12-14): yüzeyli, gölgeli; ortadaki büyük, yanlar hafif eğik
                        var ys = Simge(d, "Yildiz" + s, "yildiz3B", s == 1 ? 74 : 62, new Vector2((s - 1) * 62, s == 1 ? -120 : -110), Color.white);
                        ys.rectTransform.localEulerAngles = new Vector3(0, 0, (1 - s) * 14);
                        yildizlar[sira * 3 + s] = ys;
                    }
                    dugmeler[sira] = DugmeYap(d, false);
                    // süs: düğümün karşı yanında
                    Sus(new Vector2(p.x > 0 ? -360f : 360f, p.y + (k % 2 == 0 ? 20f : -30f)), (k % 3 - 1) * 14f, false);
                    y -= SatirAra;
                }
                if (yerTutucu)
                    for (int k = 0; k < gr.adet; k++, ytSira++)
                    {
                        var p = new Vector2(Mathf.Sin(k * 1.15f + 0.6f) * 250f, y - DugumCap / 2f);
                        for (int t = 1; t <= 4; t++)
                        {
                            var dot = Kece(yolK, "Nokta", new Color(0.55f, 0.38f, 0.27f, 0.3f), new Vector2(28, 28), UstOrta, Vector2.Lerp(onceki, p, t / 5f), 14);
                            var dk = dot.GetComponent<Kece>(); dk.dikis = false; dk.golge = false; dk.Kur();
                        }
                        onceki = p;
                        var d = Kece(icerik, "YerTutucu" + (ytSira + 1), new Color(0.74f, 0.68f, 0.62f, 0.75f), new Vector2(DugumCap, DugumCap), UstOrta, p, DugumCap / 2f);
                        Yazi(d, "No", null, (ytSira + 1).ToString(), 92, new Color(1f, 1f, 1f, 0.55f), true, new Vector2(0, 6), new Vector2(150, 120));
                        foreach (var gg in d.GetComponentsInChildren<Graphic>()) gg.raycastTarget = false;
                        Sus(new Vector2(p.x > 0 ? -360f : 360f, p.y + (k % 2 == 0 ? 20f : -30f)), (k % 3 - 1) * 14f, true);
                        y -= SatirAra;
                    }
                else if (yakinda) y -= 120f;
                y -= 60f;
                // grubun yaması: grubun üstünden altına tam genişlik desenli kumaş (yanları ekran dışında; üst/alt dikiş görünür)
                float yUst = grupUst + 20f, yAlt = y + 30f;
                var yama = Kece(zemin, "Yama" + (g + 1), zeminRenk[g % 3], new Vector2(1300, yUst - yAlt), UstOrta, new Vector2(0, (yUst + yAlt) / 2f), 60);
                DikisRengi(yama, new Color(1f, 0.97f, 0.9f, 0.9f));
                var desen = Bos2("Desen", yama); desen.anchorMin = Vector2.zero; desen.anchorMax = Vector2.one; desen.offsetMin = new Vector2(10, 10); desen.offsetMax = new Vector2(-10, -10);
                desen.SetSiblingIndex(2);
                var di2 = desen.gameObject.AddComponent<Image>(); di2.sprite = Sprite_(desenler[g % 3]); di2.type = Image.Type.Tiled; di2.raycastTarget = false;
                di2.color = new Color(1, 1, 1, yakinda ? 0.5f : 0.72f); di2.pixelsPerUnitMultiplier = 1.4f;
                foreach (var gg in yama.GetComponentsInChildren<Graphic>()) gg.raycastTarget = false;
            }
            icerik.sizeDelta = new Vector2(0, -y + 120f);
            dunyaAdet[w] = sira - dunyaIlk[w];
            if (w > 0) icerik.gameObject.SetActive(false);
            }
            icerik = dunyaIcerik[0];

            var isaret = Simge(icerik, "Isaret", "asagi", 96, Vector2.zero, ay.kiremit).rectTransform;
            isaret.anchorMin = isaret.anchorMax = UstOrta;
            // sıradaki kilitli seviyenin önizlemesi (2026-12-15): krem keçe balon, içinde seviyenin simgesi, altında kilit rozeti
            var oniz = Kece(icerik, "Onizleme", ay.krem, new Vector2(128, 128), UstOrta, Vector2.zero, 64);
            DikisRengi(oniz, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var onizSimge = Simge(oniz, "Simge", "vazo", 82, new Vector2(0, 4), beyaz); // görev simgeleri renkli: boyanmaz
            var onizKilit = Kece(oniz, "Kilit", ay.kahve, new Vector2(54, 54), Orta, new Vector2(44, -44), 27);
            var okk = onizKilit.GetComponent<Kece>(); okk.dikis = false; okk.golgeKayma = 3; okk.Kur();
            Simge(onizKilit, "Simge", "kilit", 30, Vector2.zero, beyaz);
            foreach (var gg in oniz.GetComponentsInChildren<Graphic>()) gg.raycastTarget = false;
            oniz.gameObject.SetActive(false);

            // içerik prefabı: bağlantılar HaritaIcerik'te; harita ilk açılınca HaritaEkrani kurar
            var hi = icKok.gameObject.AddComponent<HaritaIcerik>();
            hi.dunyaIcerik = dunyaIcerik; hi.dugmeler = dugmeler; hi.numaralar = numaralar; hi.yildizlar = yildizlar;
            hi.grupYildiz = grupYildiz; hi.grupBaslik = grupBaslik; hi.grupAd = grupAd;
            hi.isaret = isaret; hi.onizleme = oniz; hi.onizlemeSimge = onizSimge;
            AltTuval(isaret);
            foreach (var kc in icKok.GetComponentsInChildren<Kece>(true)) kc.DokunmaYenile(); // listedeki süsler dokunuş almaz
            var prefabYol = $"{Kok}/Resources/{HaritaIcerik.Yol}.prefab";
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(prefabYol));
            PrefabUtility.SaveAsPrefabAsset(icKok.gameObject, prefabYol);
            Object.DestroyImmediate(icKok.gameObject);
            sr.content = null;

            // ---- üst çubuk
            // ölçüler ortak kaynaktan (ArayuzOlcu, 2026-12-26): ana menü ve Evim aynı değerleri kullanır
            const float my = ArayuzOlcu.UstMerkez, ke = ArayuzOlcu.Kenar;
            var geri = YuvarlakDugme(kok, "GeriDugmesi", ay.mor, "ev", ArayuzOlcu.GeriCap, UstSol, new Vector2(ke + ArayuzOlcu.GeriCap / 2f, -my));
            var baslik = Kece(kok, "Baslik", ay.krem, ArayuzOlcu.Baslik, UstOrta, new Vector2(0, -my), ArayuzOlcu.BaslikYaricap);
            DikisRengi(baslik, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            Yazi(baslik, "Yazi", "harita.baslik", "Yaramaz Ev", ArayuzOlcu.BaslikYazi, ay.yaziKahve, true, new Vector2(0, 2), ArayuzOlcu.BaslikYaziBoy);
            var top = Kece(kok, "Yildizlar", ay.camgobegi, ArayuzOlcu.Sayac, UstSag, new Vector2(-ke - ArayuzOlcu.Sayac.x / 2f, -my), ArayuzOlcu.SayacYaricap);
            Simge(top, "Yildiz", "yildiz3B", ArayuzOlcu.SayacSimge, ArayuzOlcu.SayacSimgeYer, Color.white);
            var topSayi = Yazi(top, "Sayi", null, "0", ArayuzOlcu.SayacYazi, beyaz, true, ArayuzOlcu.SayacYaziYer, ArayuzOlcu.SayacYaziBoy);

            h.kaydirma = sr; h.geriDugmesi = geri; h.toplamYildiz = topSayi; h.yildizDugmesi = YildizSayacDugmesi(top); // dokununca yıldız dükkânı (2026-12-21)
            h.grupIlk = grupIlk; h.grupAdet = grupAdet; h.gruplar = gruplar;
            h.dunyaIlk = dunyaIlk; h.dunyaAdet = dunyaAdet;
            DunyaRafiKur(kok, kay, h, dunyalar, dunyaAdet);
            return h;
        }

        // ---- tur10 · C "Alt rafta dünya kartları" (kullanıcı seçimi 2026-12-21): taslak 360 px telefon → arayüz ~2,6 kat
        const float RafBoy = 470f, KartG = 560f, KartY = 320f, KartAdim = 600f, RafKenar = 30f;
        static readonly string[] DunyaAmblem = { "ev", "kapi", "d3DenizKabugu", "harita" };

        static void Dokunmasiz(Transform t) { foreach (var g in t.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false; }

        static RectTransform DuzKece(Transform ust, string ad, Color renk, Vector2 boy, Vector2 yer, float r, bool dikis = false, bool golge = false)
        {
            var t = Kece(ust, ad, renk, boy, Orta, yer, r);
            var k = t.GetComponent<Kece>(); k.dikis = dikis; k.golge = golge; k.golgeKayma = 4; k.Kur();
            return t;
        }

        /// Alttaki keçe raf (yatay, mıknatıslı dünya kartları + sayfa noktaları), kilitli dünyanın sisi/tabelası,
        /// dünya açıldı pankartı, konfeti ve rafın üstünde "Sıradakine dön" düğmesi.
        static void DunyaRafiKur(RectTransform kok, RectTransform kay, HaritaEkrani h, Dunya[] dunyalar, int[] dunyaAdet)
        {
            var ay = ArayuzAyarlari.Ornek;
            int n = dunyalar.Length;
            var beyaz = Color.white;
            var kilitRenk = h.kartKilitRengi;

            // raf: tam genişlik keçe, alt kenarı ekranın altından taşar (güvenli alanın altı da kaplanır)
            var raf = Kece(kok, "DunyaRafi", ay.kahve, new Vector2(100, 100), AltOrta, Vector2.zero, 84);
            raf.anchorMin = new Vector2(0, 0); raf.anchorMax = new Vector2(1, 0); raf.pivot = new Vector2(0.5f, 0f);
            raf.offsetMin = new Vector2(-8f, -360f); raf.offsetMax = new Vector2(8f, RafBoy);
            DikisRengi(raf, new Color(0.98f, 0.93f, 0.85f, 0.75f));
            var rafi = raf.gameObject.AddComponent<HaritaRafi>();
            rafi.adim = KartAdim;
            // kartlar yalnız rafın içinde görünür (mobil test 2026-12-21: yandaki kartlar rafın keçesinden taşıyordu): kenar dikişinin
            // içinde yumuşak kenarlı maske; sayfa noktaları maskenin dışında
            var pencere = Bos2("Pencere", raf); pencere.anchorMin = Vector2.zero; pencere.anchorMax = Vector2.one;
            pencere.offsetMin = new Vector2(RafKenar, 0f); pencere.offsetMax = new Vector2(-RafKenar, 0f);
            pencere.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(28, 0);
            var ray = Bos2("Ray", pencere); Yerlestir(ray, UstOrta, new Vector2(0, -(48f + KartY / 2f)), Vector2.zero);
            var kartlar = new HaritaRafi.Kart[n];
            for (int w = 0; w < n; w++)
            {
                var k = new HaritaRafi.Kart();
                var kap = Bos2("Kart" + (w + 1), ray); Yerlestir(kap, Orta, new Vector2(w * KartAdim, 0), new Vector2(KartG, KartY));
                k.kok = kap; k.grup = kap.gameObject.AddComponent<CanvasGroup>();
                var par = DuzKece(kap, "Parilti", new Color(1f, 0.835f, 0.29f, 0.95f), new Vector2(KartG + 30, KartY + 30), Vector2.zero, 70);
                par.gameObject.SetActive(false); k.parilti = par;
                bool kilit = w > 0;
                var g = Kece(kap, "Govde", kilit ? kilitRenk : dunyalar[w].renk, new Vector2(KartG, KartY), Orta, Vector2.zero, 60);
                k.govde = g.GetComponent<Kece>();
                // amblem + başlık
                var amb = DuzKece(g, "Amblem", new Color(1, 1, 1, 0.25f), new Vector2(124, 124), new Vector2(-180, 66), 62);
                Simge(amb, "Simge", w < DunyaAmblem.Length ? DunyaAmblem[w] : "harita", 72, Vector2.zero, beyaz);
                var kr = DuzKece(g, "Kilit", ay.krem, new Vector2(72, 72), HaritaEkrani.KilitYeri, 36, false, true);
                Simge(kr, "Simge", "kilit", 40, Vector2.zero, ay.kahve);
                k.kilit = kr;
                k.ust = Yazi(g, "Ust", null, $"DÜNYA {w + 1}", 28, new Color(1, 1, 1, 0.9f), true, new Vector2(80, 104), new Vector2(340, 40));
                k.ust.alignment = TextAlignmentOptions.Left; k.ust.characterSpacing = 6; k.ust.fontSizeMin = 20;
                k.ad = Yazi(g, "Ad", dunyalar[w].ad.anahtar, dunyalar[w].ad.turkce, 54, beyaz, true, new Vector2(80, 50), new Vector2(340, 80));
                k.ad.alignment = TextAlignmentOptions.Left; k.ad.fontSizeMin = 30;
                // ilerleme satırı: yıldız, yıldız sayısı, çubuk, seviye sayısı
                var il = Bos2("Ilerleme", g); Yerlestir(il, Orta, new Vector2(0, -92), new Vector2(KartG - 60, 64));
                Simge(il, "Yildiz", "yildiz3B", 56, new Vector2(-222, 0), beyaz);
                k.yildizYazi = Yazi(il, "YildizSayi", null, "0/120", 36, beyaz, true, new Vector2(-128, 0), new Vector2(124, 56));
                k.yildizYazi.alignment = TextAlignmentOptions.Left; k.yildizYazi.fontSizeMin = 22;
                var cub = DuzKece(il, "Cubuk", new Color(1, 1, 1, 0.32f), new Vector2(180, 26), new Vector2(34, 0), 13);
                var dolu = DuzKece(cub, "Dolu", new Color(1f, 0.835f, 0.29f), new Vector2(90, 26), Vector2.zero, 13);
                dolu.anchorMin = dolu.anchorMax = new Vector2(0, 0.5f); dolu.pivot = new Vector2(0, 0.5f); dolu.anchoredPosition = Vector2.zero;
                k.cubukDolu = dolu;
                k.bolumYazi = Yazi(il, "BolumSayi", null, "0/40", 36, beyaz, true, new Vector2(196, 0), new Vector2(116, 56));
                k.bolumYazi.alignment = TextAlignmentOptions.Right; k.bolumYazi.fontSizeMin = 22;
                k.ilerleme = il.gameObject;
                // kilitliyken: ne kaldığını söyleyen satır (iki satıra kadar)
                k.durumYazi = Yazi(g, "Durum", null, "", 32, beyaz, true, new Vector2(0, -96), new Vector2(KartG - 64, 84));
                k.durumYazi.textWrappingMode = TextWrappingModes.Normal; k.durumYazi.fontSizeMin = 20; k.durumYazi.lineSpacing = -12;
                // dünya bitti anında: "Hadi git!"
                var git = Kece(g, "Git", ay.turuncu, new Vector2(320, 88), Orta, new Vector2(0, -94), 44);
                var gk = git.GetComponent<Kece>(); gk.golgeKayma = 6; gk.Kur();
                var gy = Yazi(git, "Yazi", "harita.hadiGit", "Hadi git! ›", 42, beyaz, true, new Vector2(0, 3), new Vector2(290, 72)); gy.fontSizeMin = 24;
                git.gameObject.SetActive(false);
                // TAMAM! şeridi (sağ üst köşeye eğik dikilir)
                var tm = Kece(g, "Tamam", ay.hardal, new Vector2(196, 62), Orta, new Vector2(KartG / 2f - 74f, KartY / 2f - 2f), 18);
                var tmk = tm.GetComponent<Kece>(); tmk.dikis = false; tmk.golgeKayma = 4; tmk.Kur();
                tm.localEulerAngles = new Vector3(0, 0, -7f);
                var ty = Yazi(tm, "Yazi", "harita.tamam", "TAMAM!", 34, beyaz, true, new Vector2(0, 2), new Vector2(176, 56)); ty.fontSizeMin = 20;
                tm.gameObject.SetActive(false); k.tamam = tm;
                // dokunuş yalnız kart gövdesinde ve "Hadi git!"te
                Dokunmasiz(kap);
                k.dugme = DugmeYap(g, false);
                k.git = DugmeYap(git, false);
                kartlar[w] = k;
            }
            rafi.ray = ray; rafi.kartlar = kartlar;
            // sayfa noktaları
            var nk = Bos2("Noktalar", raf); Yerlestir(nk, UstOrta, new Vector2(0, -(48f + KartY + 52f)), Vector2.zero);
            var noktalar = new RectTransform[n];
            for (int w = 0; w < n; w++)
            {
                noktalar[w] = DuzKece(nk, "Nokta" + (w + 1), w == 0 ? ay.krem : new Color(1, 1, 1, 0.45f), new Vector2(w == 0 ? 64 : 24, 24), new Vector2((w - (n - 1) / 2f) * 40f, 0), 12);
            }
            Dokunmasiz(nk);
            rafi.noktalar = noktalar;
            raf.GetComponent<Kece>().Govde.raycastTarget = true; // raf zemini sürüklemeyi alır
            AltTuval(raf);

            // kilitli dünya: yolun üstünde sis + sallanan tabela (kaydırma alanında, yol kaydıkça yerinde durur; dokunuş almaz)
            var sis = Bos2("Sis", kay); Doldur(sis);
            var sisIm = sis.gameObject.AddComponent<Image>(); sisIm.color = new Color(0.93f, 0.89f, 0.82f, 0.86f);
            var sisCg = sis.gameObject.AddComponent<CanvasGroup>(); sisCg.blocksRaycasts = false; sisCg.interactable = false;
            var tab = Kece(sis, "Tabela", ay.krem, new Vector2(860, 430), UstOrta, new Vector2(0, -330), 52);
            DikisRengi(tab, new Color(0.67f, 0.47f, 0.35f, 0.6f));
            var tAmb = DuzKece(tab, "Amblem", kilitRenk, new Vector2(112, 112), new Vector2(0, 132), 56, false, true);
            Simge(tAmb, "Simge", "kilit", 58, Vector2.zero, beyaz);
            var tAd = Yazi(tab, "Ad", null, "", 58, ay.yaziKahve, true, new Vector2(0, 40), new Vector2(780, 84)); tAd.fontSizeMin = 32;
            var tYazi = Yazi(tab, "Yazi", null, "", 36, new Color(ay.yaziKahve.r, ay.yaziKahve.g, ay.yaziKahve.b, 0.85f), true, new Vector2(0, -26), new Vector2(780, 58)); tYazi.fontSizeMin = 22;
            var tIl = Bos2("Ilerleme", tab); Yerlestir(tIl, Orta, new Vector2(0, -92), new Vector2(760, 50));
            var tCub = DuzKece(tIl, "Cubuk", new Color(0.29f, 0.22f, 0.17f, 0.14f), new Vector2(540, 30), new Vector2(-70, 0), 15);
            var tDolu = DuzKece(tCub, "Dolu", ay.kiremit, new Vector2(270, 30), Vector2.zero, 15);
            tDolu.anchorMin = tDolu.anchorMax = new Vector2(0, 0.5f); tDolu.pivot = new Vector2(0, 0.5f); tDolu.anchoredPosition = Vector2.zero;
            var tSayi = Yazi(tIl, "Sayi", null, "0/40", 36, ay.yaziKahve, true, new Vector2(290, 0), new Vector2(140, 50));
            tSayi.alignment = TextAlignmentOptions.Left; tSayi.fontSizeMin = 22;
            var tAlt = Yazi(tab, "Alt", null, "", 30, new Color(ay.yaziKahve.r, ay.yaziKahve.g, ay.yaziKahve.b, 0.7f), false, new Vector2(0, -156), new Vector2(780, 48)); tAlt.fontSizeMin = 20;
            Dokunmasiz(sis);
            sis.gameObject.SetActive(false);

            // dünya açıldı pankartı (albüm rozetinin altında, yolun üstünde)
            var pan = Kece(kok, "DunyaPankart", ay.camgobegi, new Vector2(940, 190), UstOrta, new Vector2(0, -(HaritaUstBoy + 24f + 95f)), 50);
            var pb = Yazi(pan, "Baslik", "harita.yeniDunya", "Yeni dünya açıldı!", 60, beyaz, true, new Vector2(0, 30), new Vector2(860, 84)); pb.fontSizeMin = 34;
            var pa = Yazi(pan, "Alt", null, "", 36, new Color(1, 1, 1, 0.92f), true, new Vector2(0, -44), new Vector2(860, 56)); pa.fontSizeMin = 22;
            Dokunmasiz(pan);
            pan.gameObject.SetActive(false);
            AltTuval(pan);

            // keçe konfeti (yolun ortasından)
            var kon = Bos2("DunyaKonfeti", kok); Yerlestir(kon, Orta, new Vector2(0, 150), new Vector2(10, 10));
            var konfeti = kon.gameObject.AddComponent<KeceKonfeti>();
            AltTuval(kon);

            // "Sıradakine dön" (rafın hemen üstünde; kaldığın seviye görünmüyorsa çıkar)
            var sd = Kece(kok, "DunyaSiradaki", ay.kiremit, new Vector2(470, 100), AltOrta, new Vector2(0, RafBoy + 26f + 50f), 50);
            var sdy = Yazi(sd, "Yazi", "harita.siradakine", "Sıradakine dön", 40, beyaz, true, new Vector2(-30, 3), new Vector2(360, 80)); sdy.fontSizeMin = 22;
            var ok = Simge(sd, "Ok", "asagi", 46, new Vector2(184, 0), beyaz);
            Dokunmasiz(sd);
            var sdd = DugmeYap(sd, false);
            sd.gameObject.SetActive(false);
            AltTuval(sd);

            h.raf = rafi;
            h.dunyaAd = new Metin[n]; h.dunyaRenk = new Color[n];
            for (int w = 0; w < n; w++) { h.dunyaAd[w] = dunyalar[w].ad; h.dunyaRenk[w] = dunyalar[w].renk; }
            h.sis = sisCg; h.tabela = tab; h.tabelaAd = tAd; h.tabelaYazi = tYazi; h.tabelaSayi = tSayi; h.tabelaAlt = tAlt;
            h.tabelaIlerleme = tIl.gameObject; h.tabelaCubuk = tDolu;
            h.pankart = pan; h.pankartAlt = pa;
            h.siradaki = sdd; h.siradakiOk = ok.rectTransform;
            h.konfeti = konfeti;
        }
    }
}
