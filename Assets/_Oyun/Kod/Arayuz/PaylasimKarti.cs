using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// Kaza fotoğrafını sosyal medyada paylaşılacak dikey polaroid karta çevirir (2026-12-16, kullanıcı kararı):
    /// fotoğraf + kazaya göre komik el yazısı başlık + "YAKALANDI!" mühürü + altta oyun adı ve "sen de dene".
    /// Kart ekran dışında, yalnız paylaşım anında bir kez çizilir (Update yok); dosya geçici klasöre yazılır.
    public static class PaylasimKarti
    {
        const string OyunAdi = "Mischief at Home"; // marka: çevrilmez
        const int W = 1080, H = 1350; // 4:5 — WhatsApp ve Instagram akışında büyük görünür

        /// Kazaya göre komik başlık (yeni kaza türü eklenince buraya da eklenir).
        public static string Baslik(KazaHissi.Tur t) => t switch
        {
            KazaHissi.Tur.Un => Dil.T("paylas.un", "Un canavarı suçüstü yakalandı!"),
            KazaHissi.Tur.Pudra => Dil.T("paylas.pudra", "Annemin pudrası bana daha çok yakıştı"),
            KazaHissi.Tur.Cizim => Dil.T("paylas.cizim", "Ruj sanatçısı iş başında!"),
            KazaHissi.Tur.Kopuk => Dil.T("paylas.kopuk", "Banyo köpük denizine döndü!"),
            KazaHissi.Tur.Su => Dil.T("paylas.su", "Sırılsıklam yakalandım!"),
            KazaHissi.Tur.Camur => Dil.T("paylas.camur", "Evde çamur banyosu!"),
            KazaHissi.Tur.Minder => Dil.T("paylas.minder", "Yastık savaşını kazandım... galiba"),
            KazaHissi.Tur.Kirilma => Dil.T("paylas.kirilma", "Ben yapmadım, kendi kendine düştü!"),
            KazaHissi.Tur.Buhar => Dil.T("paylas.buhar", "Mutfakta buhar şefi!"),
            KazaHissi.Tur.Sigorta => Dil.T("paylas.sigorta", "Elektrikli saç modeli denedim"),
            KazaHissi.Tur.Kedi => Dil.T("paylas.kedi", "Kediyle küçük bir anlaşmazlık"),
            KazaHissi.Tur.Abajur => Dil.T("paylas.abajur", "Yeni şapkam nasıl olmuş?"),
            KazaHissi.Tur.Rulo => Dil.T("paylas.rulo", "Tuvalet kâğıdı mumyası iş başında!"),
            KazaHissi.Tur.Yem => Dil.T("paylas.yem", "Yem kutusu başıma devrildi!"),
            KazaHissi.Tur.Krema => Dil.T("paylas.krema", "Krema yüzüme çok yakıştı!"),
            KazaHissi.Tur.Hediye => Dil.T("paylas.hediye", "Hediyeyi ben açtım, fiyonk da benim!"),
            KazaHissi.Tur.Kitap => Dil.T("paylas.kitap", "Kitap yağmurunda yıldızları saydım"),
            KazaHissi.Tur.Corap => Dil.T("paylas.corap", "Kayıp çorabı buldum: başımda!"),
            KazaHissi.Tur.Ter => Dil.T("paylas.ter", "Az kalsın paçayı kurtarıyordum!"),
            KazaHissi.Tur.BoyaKovasi => Dil.T("paylas.boyaKovasi", "Yeni kırmızı saç modelim!"),
            KazaHissi.Tur.PatlakSimit => Dil.T("paylas.patlakSimit", "Pompalamayı biraz abarttım!"),
            KazaHissi.Tur.Kablo => Dil.T("paylas.kablo", "Kablolarla aram pek iyi değil"),
            KazaHissi.Tur.Bant => Dil.T("paylas.bant", "Bandı çözdüm... kendime sardım"),
            KazaHissi.Tur.Dondurma => Dil.T("paylas.dondurma", "Dondurma şapkası çok serinletti!"),
            KazaHissi.Tur.YosunYengec => Dil.T("paylas.yosunYengec", "Yengeç yeni arkadaşım oldu!"),
            KazaHissi.Tur.KumKovasi => Dil.T("paylas.kumKovasi", "Kum kalesi başıma yıkıldı!"),
            KazaHissi.Tur.Fincan => Dil.T("paylas.fincan", "Fincan kulesi biraz sallandı..."),
            KazaHissi.Tur.Sapka => Dil.T("paylas.sapka", "Şapka kulesi bana çok yakıştı!"),
            _ => Dil.T("paylas.toz", "Toz bulutundan sağ çıktım!"),
        };

        /// Paylaşım açık mı: 13 yaş altında paylaşım (sosyal ağa çıkış) kapalı, düğmeler gizlenir (A3d yayın uyumluluğu, 2026-12-22).
        public static bool Acik => !YasKapisi.Cocuk;

        /// Paylaşım metnindeki mağaza bağlantısı (P4, 2026-12-26): Android Play sayfası, iOS App Store sayfası (Apple ID 6846827587).
        static string MagazaBaglantisi =>
            Application.platform == RuntimePlatform.Android ? "https://play.google.com/store/apps/details?id=" + Application.identifier :
            Application.platform == RuntimePlatform.IPhonePlayer ? "https://apps.apple.com/app/id" + Ayarlar.IosUygulamaKimligi : "";

        /// Kartı üretir, sistemin paylaşım menüsünü açar.
        public static void Paylas(Texture foto, KazaHissi.Tur tur, TMP_FontAsset font)
        {
            if (!Acik) return;
            string baslik = Baslik(tur);
            string yol = Uret(foto, baslik, font);
            if (yol == null) return;
            string link = MagazaBaglantisi;
            string metin = Dil.F("paylas.metin", "{0} {1}'da sen de dene!", baslik, OyunAdi) + (link.Length > 0 ? " " + link : "");
            Analiz.Olay("kaza_paylas", ("tur", tur.ToString()));
#if UNITY_EDITOR
            Debug.Log("Paylaşım kartı: " + yol);
#else
            new NativeShare().AddFile(yol).SetText(metin).Share();
#endif
        }

        /// Meta ev oda kartpostalı (Aşama 5): bitmiş odanın fotoğrafı + "{oda} hazır!" başlığı + "YENİ ODA!" mühürü.
        /// yeni: oda yeni bitti (mühür "YENİ ODA!"); sonradan açılan kartpostalda "TAMAM!".
        public static void OdaPaylas(Texture foto, string odaAd, string kimlik, TMP_FontAsset font, bool yeni = true)
        {
            if (!Acik) return;
            string baslik = Dil.F("paylas.oda", "{0} hazır, gel de gör!", odaAd);
            string yol = Uret(foto, baslik, font, yeni ? Dil.T("paylas.odaMuhur", "YENİ ODA!") : Dil.T("yas.tamam", "TAMAM") + "!", "mischief_oda.jpg");
            if (yol == null) return;
            string link = MagazaBaglantisi;
            string metin = Dil.F("paylas.metin", "{0} {1}'da sen de dene!", baslik, OyunAdi) + (link.Length > 0 ? " " + link : "");
            Analiz.Olay("room_share", ("oda", kimlik));
#if UNITY_EDITOR
            Debug.Log("Oda kartpostalı: " + yol);
#else
            new NativeShare().AddFile(yol).SetText(metin).Share();
#endif
        }

        /// Kartı çizip JPG olarak geçici klasöre yazar; yolunu verir.
        public static string Uret(Texture foto, string baslik, TMP_FontAsset font, string muhur = null, string dosya = "mischief_kaza.jpg")
        {
            var kok = new GameObject("PaylasimKarti");
            kok.transform.position = new Vector3(0f, -5000f, 0f);
            var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32);
            try
            {
                var kamGo = new GameObject("Kam"); kamGo.transform.SetParent(kok.transform, false);
                var kam = kamGo.AddComponent<Camera>();
                kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0.91f, 0.80f, 0.64f);
                kam.cullingMask = 1 << 5; kam.orthographic = true; kam.targetTexture = rt; kam.enabled = false;
                kam.nearClipPlane = 0.1f; kam.farClipPlane = 10f;

                var cGo = new GameObject("Canvas", typeof(RectTransform)); cGo.layer = 5; cGo.transform.SetParent(kok.transform, false);
                var canvas = cGo.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceCamera; canvas.worldCamera = kam; canvas.planeDistance = 1f;
                var sc = cGo.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(W, H); sc.matchWidthOrHeight = 0.5f;
                var ust = (RectTransform)cGo.transform;

                // polaroid: beyaz kart, hafif eğik; fotoğraf üstte, başlık altta
                var kart = Kutu("Kart", ust, new Vector2(940f, 1050f), new Vector2(0f, 70f), new Color(0.98f, 0.97f, 0.94f), null);
                kart.localEulerAngles = new Vector3(0, 0, -2f);
                var golge = Kutu("Golge", ust, new Vector2(940f, 1050f), new Vector2(14f, 56f), new Color(0f, 0f, 0f, 0.16f), null);
                golge.localEulerAngles = new Vector3(0, 0, -2f); golge.SetAsFirstSibling();

                var ri = new GameObject("Foto", typeof(RectTransform), typeof(RawImage)); ri.layer = 5;
                var rr = (RectTransform)ri.transform; rr.SetParent(kart, false);
                float fw = 860f, fh = foto != null ? fw * foto.height / foto.width : 588f;
                rr.sizeDelta = new Vector2(fw, fh); rr.anchoredPosition = new Vector2(0f, 525f - 40f - fh * 0.5f);
                var raw = ri.GetComponent<RawImage>(); raw.texture = foto; raw.color = foto != null ? Color.white : Color.gray;

                float altUst = 525f - 40f - fh - 20f; // fotoğrafın altı
                var b = Yazi("Baslik", kart, baslik, font, 76f, new Color(0.30f, 0.20f, 0.14f), new Vector2(860f, altUst + 525f - 40f), new Vector2(0f, (altUst - 525f + 30f) * 0.5f));
                b.textWrappingMode = TextWrappingModes.Normal; b.fontStyle = FontStyles.Bold;

                // mühür: kırmızı, eğik, fotoğrafın sağ üst köşesinde
                var m = Yazi("Muhur", kart, muhur ?? Dil.T("paylas.yakalandi", "YAKALANDI!"), font, 84f, new Color(0.80f, 0.16f, 0.14f), new Vector2(460f, 110f), new Vector2(170f, 525f - 40f - 105f));
                m.rectTransform.localEulerAngles = new Vector3(0, 0, 10f);
                m.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
                m.outlineWidth = 0.22f; m.outlineColor = new Color32(255, 250, 240, 255);

                // alt: oyun adı ve çağrı
                var ad = Yazi("Oyun", ust, OyunAdi, font, 78f, new Color(0.36f, 0.22f, 0.14f), new Vector2(1000f, 90f), new Vector2(0f, -H * 0.5f + 115f));
                ad.fontStyle = FontStyles.Bold;
                Yazi("Dene", ust, Dil.T("paylas.dene", "Sen de dene!"), font, 44f, new Color(0.45f, 0.30f, 0.20f), new Vector2(1000f, 60f), new Vector2(0f, -H * 0.5f + 50f));

                Canvas.ForceUpdateCanvases();
                kam.Render();

                var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
                var once = RenderTexture.active; RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
                RenderTexture.active = once;
                string yol = Path.Combine(Application.temporaryCachePath, dosya);
                File.WriteAllBytes(yol, tex.EncodeToJPG(90));
                Object.Destroy(tex);
                return yol;
            }
            catch (System.Exception e) { Debug.LogWarning("Paylaşım kartı üretilemedi: " + e.Message); return null; }
            finally
            {
                RenderTexture.ReleaseTemporary(rt);
                Object.Destroy(kok);
            }
        }

        static RectTransform Kutu(string ad, RectTransform ust, Vector2 boy, Vector2 yer, Color renk, Sprite sprite)
        {
            var g = new GameObject(ad, typeof(RectTransform), typeof(Image)); g.layer = 5;
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy; r.anchoredPosition = yer;
            var im = g.GetComponent<Image>(); im.color = renk; im.raycastTarget = false;
            if (sprite != null) { im.sprite = sprite; im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 3f; }
            return r;
        }

        static TextMeshProUGUI Yazi(string ad, RectTransform ust, string metin, TMP_FontAsset font, float punto, Color renk, Vector2 boy, Vector2 yer)
        {
            var g = new GameObject(ad, typeof(RectTransform)); g.layer = 5;
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy; r.anchoredPosition = yer;
            var t = g.AddComponent<TextMeshProUGUI>();
            if (font != null) t.font = font;
            t.text = metin; t.color = renk; t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false;
            t.enableAutoSizing = true; t.fontSizeMax = punto; t.fontSizeMin = 24f; t.fontSize = punto;
            t.textWrappingMode = TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Ellipsis;
            return t;
        }
    }
}
