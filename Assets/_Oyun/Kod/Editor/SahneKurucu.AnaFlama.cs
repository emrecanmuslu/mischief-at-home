using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Ana menü orta alanı, V2 "Bayraklı yay" (tur11, kullanıcı seçimi 2026-12-21): canlı oda penceresinin yerine ipte dünya
    /// flamaları ve dikilen ilerleme yayı (AnaMenuFlamalar). Keçe dokuları tek atlasta: Araclar/Arayuz/anamenu_flama.py →
    /// Arayuz/Doku/AnaMenuFlama.png. "2 · Sahneyi Kur" da aynısını kurar; açık sahneye yalnız bu parçayı kurmak için menü.
    /// Yalnız flamaların gövdesi dokunuş alır; animasyonlu parçalar kendi alt tuvalinde.
    /// </summary>
    public static partial class SahneKurucu
    {
        const string FlamaDokuYolu = Kok + "/Arayuz/Doku/AnaMenuFlama.png";
        // atlas parçaları (anamenu_flama.py ile aynı; y üstten)
        static readonly (string ad, int x, int y, int w, int h, float px, float py)[] FlamaParcalari =
        {
            ("Ip", 0, 0, 1024, 96, 0.5f, 0.5f),
            ("FlamaGovde", 0, 104, 256, 336, 0.5f, 1f),
            ("FlamaDikis", 264, 104, 256, 336, 0.5f, 1f),
            ("FlamaGolge", 528, 104, 256, 336, 0.5f, 1f),
            ("Igne", 792, 104, 80, 224, 30f / 80f, 10f / 224f),
            ("YayZemin", 0, 448, 520, 272, 0.5f, 0f),
            ("YayIplik", 0, 728, 520, 272, 0.5f, 0f),
        };

        [MenuItem("Yaramaz/Ana menü flamalarını kur (V2 Bayraklı yay)")]
        public static string AnaFlamalariKur()
        {
            if (EditorApplication.isPlaying) return "Play modunda olmaz";
            var akis = Object.FindFirstObjectByType<OyunAkisi>(FindObjectsInactive.Include);
            if (akis == null || akis.anaEkran == null || akis.harita == null) return "OyunAkisi/ana ekran/harita yok";
            foreach (var ad in new[] { "Pencere", "AnaFlamalar" })
            { var eski = akis.anaEkran.Find(ad); if (eski != null) Object.DestroyImmediate(eski.gameObject); }
            akis.anaFlamalar = AnaFlamaKur(akis.anaEkran, akis.harita);
            EditorUtility.SetDirty(akis);
            EditorSceneManager.MarkSceneDirty(akis.gameObject.scene); EditorSceneManager.SaveScene(akis.gameObject.scene);
            return "ana menü flamaları kuruldu";
        }

        static Sprite[] FlamaSpritelari()
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(FlamaDokuYolu);
            if (ti == null) { Debug.LogWarning("[Kurucu] doku yok: " + FlamaDokuYolu + " (Araclar/Arayuz/anamenu_flama.py)"); return null; }
            ti.textureType = TextureImporterType.Sprite; ti.spriteImportMode = SpriteImportMode.Multiple;
            ti.mipmapEnabled = false; ti.alphaIsTransparency = true; ti.wrapMode = TextureWrapMode.Clamp;
            ti.textureCompression = TextureImporterCompression.Compressed; ti.maxTextureSize = 1024;
            var meta = new SpriteMetaData[FlamaParcalari.Length];
            for (int i = 0; i < meta.Length; i++)
            {
                var p = FlamaParcalari[i];
                meta[i] = new SpriteMetaData
                {
                    name = "AnaMenuFlama_" + p.ad, rect = new Rect(p.x, 1024 - p.y - p.h, p.w, p.h),
                    alignment = (int)SpriteAlignment.Custom, pivot = new Vector2(p.px, p.py)
                };
            }
#pragma warning disable CS0618 // 2D Sprite paketi yok: eski sprite sayfası API'si
            ti.spritesheet = meta;
#pragma warning restore CS0618
            var ayar = new TextureImporterSettings(); ti.ReadTextureSettings(ayar); ayar.spriteMeshType = SpriteMeshType.FullRect; ti.SetTextureSettings(ayar);
            foreach (var pl in new[] { "Android", "iPhone" })
            {
                var ps = ti.GetPlatformTextureSettings(pl);
                ps.overridden = true; ps.format = TextureImporterFormat.ASTC_6x6; ps.compressionQuality = 100; ps.maxTextureSize = 1024;
                ti.SetPlatformTextureSettings(ps);
            }
            ti.SaveAndReimport();
            var hepsi = AssetDatabase.LoadAllAssetsAtPath(FlamaDokuYolu);
            var sonuc = new Sprite[FlamaParcalari.Length];
            for (int i = 0; i < sonuc.Length; i++)
                foreach (var o in hepsi) if (o is Sprite s && s.name == "AnaMenuFlama_" + FlamaParcalari[i].ad) sonuc[i] = s;
            return sonuc;
        }

        static Image FlamaResim(Transform ust, string ad, Sprite s, Color renk, Vector2 capa, Vector2 pivot, Vector2 yer, Vector2 boy)
        {
            var t = Bos2(ad, ust); t.anchorMin = t.anchorMax = capa; t.pivot = pivot; t.sizeDelta = boy; t.anchoredPosition = yer;
            var im = t.gameObject.AddComponent<Image>(); im.sprite = s; im.color = renk; im.raycastTarget = false;
            return im;
        }

        static RectTransform SusKece(Transform ust, string ad, Color renk, Vector2 boy, Vector2 yer, float r, bool dikis, float golgeKayma)
        {
            var t = Kece(ust, ad, renk, boy, Orta, yer, r);
            var k = t.GetComponent<Kece>(); k.dikis = dikis; k.golge = golgeKayma > 0f; k.golgeKayma = Mathf.Max(0f, golgeKayma); k.dokunmaz = true; k.Kur();
            return t;
        }

        /// Ana ekranın logo ile OYNA arasındaki alanı (eski pencerenin yeri: üstten 420, alttan 570).
        static AnaMenuFlamalar AnaFlamaKur(RectTransform anaEkran, HaritaEkrani harita)
        {
            var ay = ArayuzAyarlari.Ornek; var beyaz = Color.white;
            var sp = FlamaSpritelari(); if (sp == null) return null;
            Sprite Sp(string ad) { for (int i = 0; i < FlamaParcalari.Length; i++) if (FlamaParcalari[i].ad == ad) return sp[i]; return null; }
            var kahve = new Color(0.42f, 0.29f, 0.23f);

            var kok = Bos2("AnaFlamalar", anaEkran);
            kok.anchorMin = Vector2.zero; kok.anchorMax = Vector2.one; kok.offsetMin = new Vector2(0f, 570f); kok.offsetMax = new Vector2(0f, -420f);
            int sira = anaEkran.Find("Logo") is Transform lg ? lg.GetSiblingIndex() + 1 : 0;
            kok.SetSiblingIndex(sira);
            var c = kok.gameObject.AddComponent<AnaMenuFlamalar>();
            c.harita = harita;

            // ---- üst: ip ve flamalar
            var ust = Bos2("Ust", kok); ust.anchorMin = ust.anchorMax = new Vector2(0.5f, 1f); ust.pivot = new Vector2(0.5f, 1f);
            ust.sizeDelta = new Vector2(AnaMenuFlamalar.IcGenis, 470f); ust.anchoredPosition = new Vector2(0, -AnaMenuFlamalar.UstPay);
            FlamaResim(ust, "Ip", Sp("Ip"), beyaz, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(AnaMenuFlamalar.IcGenis, AnaMenuFlamalar.IpBoy));
            int n = harita.dunyaIlk != null ? harita.dunyaIlk.Length : 4;
            var flamalar = new Flama[n];
            float G = AnaMenuFlamalar.FlamaG, Y = AnaMenuFlamalar.FlamaY;
            for (int w = 0; w < n; w++)
            {
                var ft = Bos2("Flama" + (w + 1), ust); ft.anchorMin = ft.anchorMax = new Vector2(0.5f, 1f); ft.pivot = new Vector2(0.5f, 1f);
                ft.sizeDelta = new Vector2(G, Y); ft.anchoredPosition = new Vector2((w - (n - 1) / 2f) * 230f, AnaMenuFlamalar.IpY(0f));
                var f = ft.gameObject.AddComponent<Flama>();
                RectTransform Kat(string ad, Transform u) { var t = Bos2(ad, u); t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.pivot = new Vector2(0.5f, 1f); t.offsetMin = t.offsetMax = Vector2.zero; return t; }
                f.sal = Kat("Sal", ft); f.ezil = Kat("Ezil", f.sal);
                FlamaResim(f.ezil, "Golge", Sp("FlamaGolge"), new Color(0.27f, 0.16f, 0.08f, 0.40f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -10f), new Vector2(G + 8f, Y + 8f));
                bool kilit = w > 0;
                var renk = w < harita.dunyaRenk.Length ? harita.dunyaRenk[w] : ay.turuncu;
                f.govde = FlamaResim(f.ezil, "Govde", Sp("FlamaGovde"), kilit ? harita.kartKilitRengi : renk, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(G, Y));
                f.govde.raycastTarget = true; // flamada dokunuşu yalnız gövde alır
                f.dikis = FlamaResim(f.ezil, "Dikis", Sp("FlamaDikis"), new Color(1, 1, 1, 0.85f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(G, Y));
                f.simge = Simge(f.ezil, "Simge", w < DunyaAmblem.Length ? DunyaAmblem[w] : "harita", G * 0.46f, Vector2.zero, beyaz);
                var sr = f.simge.rectTransform; sr.anchorMin = sr.anchorMax = new Vector2(0.5f, 1f); sr.anchoredPosition = new Vector2(0f, -Y * 0.39f);
                f.kilit = SusKece(f.ezil, "Kilit", ay.krem, new Vector2(88, 88), Vector2.zero, 44, false, 4f);
                f.kilit.anchorMin = f.kilit.anchorMax = new Vector2(0.5f, 1f); f.kilit.anchoredPosition = AnaMenuFlamalar.KilitYeri;
                Simge(f.kilit, "Simge", "kilit", 50, Vector2.zero, ay.kahve);
                f.kilit.gameObject.SetActive(kilit);
                f.tik = SusKece(f.ezil, "Tik", ay.hardal, new Vector2(88, 88), Vector2.zero, 44, true, 4f);
                f.tik.anchorMin = f.tik.anchorMax = new Vector2(0.5f, 1f); f.tik.anchoredPosition = AnaMenuFlamalar.KilitYeri;
                Simge(f.tik, "Simge", "tik", 52, Vector2.zero, beyaz);
                f.tik.gameObject.SetActive(false);
                // ipin geçtiği kol (krem keçe şerit)
                var kol = SusKece(f.ezil, "Kol", ay.krem, new Vector2(G + 14f, 30f), Vector2.zero, 15, false, 3f);
                kol.anchorMin = kol.anchorMax = new Vector2(0.5f, 1f); kol.anchoredPosition = new Vector2(0f, -8f);
                f.kol = kol.GetComponent<Kece>();
                flamalar[w] = f;
            }
            c.flamalar = flamalar;
            c.ust = ust;

            // ---- alt: yay, iğne, sayı ve dünya şeridi
            var alt = Bos2("Alt", kok); alt.anchorMin = alt.anchorMax = new Vector2(0.5f, 0f); alt.pivot = new Vector2(0.5f, 0f);
            alt.sizeDelta = new Vector2(AnaMenuFlamalar.IcGenis, 420f); alt.anchoredPosition = Vector2.zero;
            var yay = Bos2("Yay", alt); yay.anchorMin = yay.anchorMax = new Vector2(0.5f, 0f); yay.pivot = new Vector2(0.5f, 0f);
            yay.sizeDelta = new Vector2(AnaMenuFlamalar.YayG, AnaMenuFlamalar.YayY); yay.anchoredPosition = new Vector2(0f, AnaMenuFlamalar.YayAlt);
            var zem = FlamaResim(yay, "Zemin", Sp("YayZemin"), beyaz, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, yay.sizeDelta);
            var ip = FlamaResim(yay, "Iplik", Sp("YayIplik"), beyaz, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, yay.sizeDelta);
            ip.type = Image.Type.Filled; ip.fillMethod = Image.FillMethod.Radial180; ip.fillOrigin = (int)Image.Origin180.Bottom; ip.fillClockwise = true; ip.fillAmount = 0.8f;
            var sayi = Yazi(yay, "Sayi", null, "32 / 40", 104, kahve, true, Vector2.zero, new Vector2(380, 130));
            var syr = sayi.rectTransform; syr.anchorMin = syr.anchorMax = new Vector2(0.5f, 0f); syr.anchoredPosition = new Vector2(0f, 88f);
            sayi.richText = true; sayi.enableAutoSizing = false; sayi.fontSize = 104; sayi.overflowMode = TextOverflowModes.Overflow;
            var igne = Bos2("Igne", yay); igne.anchorMin = igne.anchorMax = new Vector2(0.5f, 0f); igne.sizeDelta = Vector2.zero;
            var igneIc = Bos2("Ic", igne); igneIc.sizeDelta = Vector2.zero;
            var ir = FlamaResim(igneIc, "Resim", Sp("Igne"), beyaz, new Vector2(0.5f, 0.5f), new Vector2(30f / 80f, 10f / 224f), Vector2.zero, new Vector2(80, 224));
            ir.rectTransform.localScale = Vector3.one * 0.8f;
            c.yay = yay; c.yayIplik = ip; c.sayi = sayi; c.igne = igne; c.igneIc = igneIc;

            var serit = SusKece(alt, "Serit", harita.dunyaRenk.Length > 0 ? harita.dunyaRenk[0] : ay.turuncu, new Vector2(620, 84), Vector2.zero, 42, true, 6f);
            serit.anchorMin = serit.anchorMax = new Vector2(0.5f, 0f); serit.anchoredPosition = new Vector2(0f, 46f);
            var sAd = Yazi(serit, "Ad", null, "Ev Macerası", 46, beyaz, true, new Vector2(-60, 2), new Vector2(360, 80));
            var sYil = Simge(serit, "Yildiz", "yildiz3B", 52, new Vector2(150, 2), beyaz);
            var sSay = Yazi(serit, "Sayi", null, "88/120", 40, beyaz, true, new Vector2(230, 2), new Vector2(130, 80));
            sSay.overflowMode = TextOverflowModes.Overflow; // sayının genişliği kodla ölçülür
            var yeni = SusKece(serit, "Yeni", ay.kiremit, new Vector2(150, 56), Vector2.zero, 28, false, 3f);
            yeni.localEulerAngles = new Vector3(0, 0, -8f);
            var yy = Yazi(yeni, "Yazi", null, "YENİ", 34, beyaz, true, new Vector2(0, 2), new Vector2(110, 64));
            yy.overflowMode = TextOverflowModes.Overflow; // genişliği kod yazıya göre verir (taşmaz); dikeyde satır payı kesmesin
            yeni.gameObject.SetActive(false);
            c.serit = serit.GetComponent<Kece>(); c.seritAd = sAd; c.seritSayi = sSay; c.seritYildiz = sYil.rectTransform;
            c.yeni = yeni.GetComponent<Kece>(); c.yeniYazi = yy;
            c.alt = alt;

            // dokunuş yalnız flama gövdelerinde; animasyonlu parçalar kendi alt tuvalinde (ana ekran tuvali her karede yeniden kurulmasın)
            foreach (var g in kok.GetComponentsInChildren<Graphic>(true)) g.raycastTarget = false;
            foreach (var f in flamalar) f.govde.raycastTarget = true;
            AltTuval(kok);
            return c;
        }
    }
}
