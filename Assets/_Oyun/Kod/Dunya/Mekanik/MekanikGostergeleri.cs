using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Gürültü kenar göstergesi (D3-4c, kullanıcı kararı 2026-12-22, bölüm 120): uyuyan (büyükanne/baba) ekranda değilken — iki odalı
    /// bölümde öbür odada ya da kadraj dışında — ekranın kenarında, uyuyanın yönünde küçük keçe hap: uyku simgesi (Zz), gürültü
    /// çubuğu ve yön oku. Çubuk yeşilden kırmızıya döner; yarıdan sonra sallanır (doldukça hızlı), gürültü eklenince sarsılır.
    /// Uyuyan görünürken dünyadaki çubuk yeter, gösterge kaybolur. Arayüz ilk gerekince bir kez kurulur (Mekanik katmanı);
    /// GurultuBari yalnız kendi bölümünde her kare Guncelle/Gizle çağırır.
    /// </summary>
    public static class GurultuGostergesi
    {
        static RectTransform kok, ic, ok; static Image dolgu; static TMP_Text uyku; static bool acik; static float sonOran = -1f;
        static readonly Color Yesil = new(0.45f, 0.72f, 0.42f), Kirmizi = new(0.88f, 0.32f, 0.26f), UykuMavi = new(0.36f, 0.42f, 0.62f);
        // 2026-12-27 (kullanıcı: çubuğun ne olduğu anlaşılmıyordu): çubuğun üstünde "GÜRÜLTÜ" başlığı, başında ses simgesi
        // (dünyadaki uyuyanın çubuğunda da aynı simge); kart başlık sığacak kadar yüksek ve geniş
        const float Gen = 244f, Boy = 120f;
        static readonly Color SimgeKahve = new(0.45f, 0.30f, 0.20f);

        static void Kur()
        {
            if (kok != null) return;
            acik = false; sonOran = -1f; // alan yenilemesiz Play'de eski oturumun bayrağı kalmasın (nesne yeniden kuruluyor)
            kok = new GameObject("GurultuGostergesi", typeof(RectTransform)).GetComponent<RectTransform>();
            kok.SetParent(Mekanik.Katman, false); kok.sizeDelta = new Vector2(Gen, Boy);
            ic = Mekanik.Kece("Govde", kok, new Vector2(Gen, Boy), Mekanik.KeceKrem, 42);
            // uyku simgesi (harf değil işaret: çevrilmez)
            uyku = Mekanik.Yazi("Uyku", ic, new Vector2(64, 70), new Vector2(-80, 2), 44, UykuMavi, "Zz");
            var ay = ArayuzAyarlari.Ornek; Sprite yuv = ay != null ? ay.keceSprite : null;
            // başlık: simge + çubuğun üstünde
            Mekanik.Yazi("Baslik", ic, new Vector2(160, 42), new Vector2(30, 26), 26, SimgeKahve, Dil.T("gurultu.baslik", "GÜRÜLTÜ"));
            // ses simgesi (hoparlör): çubuğun başında
            var sm = Mekanik.Duz("SesSimge", ic, new Vector2(36, 36), SimgeKahve); sm.anchoredPosition = new Vector2(-28, -20);
            var smi = sm.GetComponent<Image>(); smi.sprite = ay != null ? ay.sesSimge : null; smi.preserveAspect = true;
            // çubuk: koyu oluk + soldan dolan dolgu (anne sayacı çubuğuyla aynı keçe doku)
            var oluk = Mekanik.Duz("Oluk", ic, new Vector2(112, 26), new Color(0.33f, 0.22f, 0.16f, 0.3f));
            oluk.anchoredPosition = new Vector2(52, -20);
            var ol = oluk.GetComponent<Image>(); ol.sprite = yuv; ol.type = Image.Type.Sliced; ol.pixelsPerUnitMultiplier = 96f / 7f;
            var dr = Mekanik.Duz("Dolgu", oluk, Vector2.zero, Yesil);
            dr.anchorMin = Vector2.zero; dr.anchorMax = Vector2.one; dr.offsetMin = new Vector2(3f, 3f); dr.offsetMax = new Vector2(-3f, -3f);
            dolgu = dr.GetComponent<Image>(); dolgu.sprite = yuv; dolgu.type = Image.Type.Filled;
            dolgu.fillMethod = Image.FillMethod.Horizontal; dolgu.fillOrigin = 0; dolgu.fillAmount = 0f;
            // yön oku (kadraj dışı sayaçtaki gibi kiremit keçe daire içinde "<")
            ok = Mekanik.Kece("Ok", kok, new Vector2(50, 50), new Color(0.86f, 0.44f, 0.31f), 25);
            Mekanik.Yazi("OkYazi", ok, new Vector2(46, 46), new Vector2(2, 2), 32, Color.white, "<");
            kok.gameObject.SetActive(false);
        }

        /// v: uyuyanın kameradaki görüntü noktası (WorldToViewportPoint; z &lt; 0 ise kameranın arkasında). oran: çubuğun doluluğu (0..1).
        public static void Guncelle(Vector3 v, float oran)
        {
            Kur();
            if (!acik)
            {
                acik = true; sonOran = -1f; kok.gameObject.SetActive(true);
                Tween.StopAll(kok); kok.localScale = Vector3.zero;
                Tween.Scale(kok, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            }
            // yön: ekran merkezinden uyuyana (arkadaysa ters); kenara yaslanır, dikeyde görev kartı ile alt düğmelerin arasındaki bantta kalır
            var kr = Mekanik.Katman.rect;
            float dx = (v.x - 0.5f) * kr.width, dy = (v.y - 0.5f) * kr.height;
            if (v.z < 0f) { dx = -dx; dy = -dy; }
            if (dx * dx + dy * dy < 1f) dx = 1f;
            float hx = kr.width * 0.5f - (Gen * 0.5f + 60f), hy = kr.height * 0.5f - (Boy * 0.5f + 60f);
            float s = Mathf.Min(hx / Mathf.Max(0.001f, Mathf.Abs(dx)), hy / Mathf.Max(0.001f, Mathf.Abs(dy)));
            kok.anchoredPosition = new Vector2(dx * s, Mathf.Clamp(dy * s, -kr.height * 0.22f, kr.height * 0.18f));
            var yon = new Vector2(dx, dy).normalized;
            ok.anchoredPosition = new Vector2(yon.x * (Gen * 0.5f + 22f), yon.y * (Boy * 0.5f + 22f));
            ok.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg + 180f);
            // doluluk ve renk (değişince)
            if (Mathf.Abs(oran - sonOran) > 0.004f)
            {
                sonOran = oran;
                dolgu.fillAmount = Mathf.Clamp01(oran);
                dolgu.color = Color.Lerp(Yesil, Kirmizi, oran);
                uyku.color = oran >= 0.75f ? Kirmizi : UykuMavi;
            }
            // yarıdan sonra sallanır: doldukça hızlı ve geniş
            float a = Mathf.Clamp01((oran - 0.5f) / 0.5f);
            ic.localEulerAngles = new Vector3(0f, 0f, a > 0f ? Mathf.Sin(Time.unscaledTime * (9f + 13f * a)) * 9f * a : 0f);
        }

        /// Gürültü eklendi (uyuyana ulaşan miktar): gösterge açıksa sarsılır.
        public static void Salla(float ek)
        {
            if (!acik || ic == null || ek <= 0f) return;
            Mekanik.Durt(ic, Mathf.Clamp(0.08f + ek / 120f, 0.08f, 0.3f), 0.35f, 6);
        }

        public static void Gizle()
        {
            if (!acik || kok == null) return;
            acik = false;
            Tween.StopAll(kok);
            Tween.Scale(kok, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(() => { if (kok != null && !acik) kok.gameObject.SetActive(false); });
        }
    }

    /// <summary>
    /// Süre cezası yazısı (D3-7, kullanıcı kararı 2026-12-22): yanlış tepecik açılınca sayacın yerinde (görev kartının altında,
    /// ortada; kadraj dışı sayaç açıksa onun sağında) kısa kırmızı keçe "-3 sn" belirir, sonra yukarı süzülüp söner. Tek nesne,
    /// yeniden kullanılır.
    /// </summary>
    public static class SureCezaYazisi
    {
        static RectTransform kok; static TMP_Text yazi; static CanvasGroup grup; static Sequence anim; static OyunAkisi akis;

        /// Ondalık süre (1,5) oyun diline göre yazılır: virgüllü dillerde "1,5", öbürlerinde "1.5"; tam sayı ondalıksız.
        static string SayiYaz(float sn)
        {
            if (Mathf.Abs(sn - Mathf.Round(sn)) < 0.05f) return Mathf.RoundToInt(sn).ToString(System.Globalization.CultureInfo.InvariantCulture);
            string s = sn.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
            string k = Dil.Kod;
            return k is "en" or "ja" or "ko" or "zh-Hans" ? s : s.Replace('.', ',');
        }

        public static void Goster(float sn)
        {
            if (kok == null)
            {
                kok = Mekanik.Kece("SureCezasi", Mekanik.Katman, new Vector2(200, 84), Mekanik.KeceKirmizi, 42);
                yazi = Mekanik.Yazi("Yazi", kok, new Vector2(176, 72), Vector2.zero, 46, Color.white, "");
                grup = kok.gameObject.AddComponent<CanvasGroup>(); grup.blocksRaycasts = false; grup.interactable = false;
            }
            yazi.text = Dil.F("mekanik.sureCeza", "-{0} sn", SayiYaz(sn));
            var yer = Yer();
            anim.Stop(); Tween.StopAll(kok); Tween.StopAll(grup);
            kok.SetAsLastSibling();
            kok.gameObject.SetActive(true); kok.anchoredPosition = yer; kok.localScale = Vector3.zero; grup.alpha = 1f;
            anim = Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Scale(kok, Vector3.one, 0.25f, Ease.OutBack, useUnscaledTime: true))
                .Chain(Tween.PunchLocalRotation(kok, new Vector3(0f, 0f, 8f), 0.3f, 6, useUnscaledTime: true))
                .ChainDelay(0.55f)
                .Chain(Tween.UIAnchoredPositionY(kok, yer.y + 60f, 0.45f, Ease.InQuad, useUnscaledTime: true))
                .Group(Tween.Alpha(grup, 0f, 0.45f, useUnscaledTime: true))
                .ChainCallback(() => { if (kok != null) kok.gameObject.SetActive(false); });
            Ses.Cal(Ses.Tur.GeriSayim, 0.7f, 0.7f); // süre kaybı: arayüz sesi, kalın tık (titreşimi tuzak zaten verir)
        }

        /// Kadraj dışı sayaç açıksa onun sağı; değilse görev kartının altı (sayacın çıktığı yer); kart yoksa üst orta.
        static Vector2 Yer()
        {
            var kat = Mekanik.Katman; var kr = kat.rect;
            if (kat.Find("KadrajDisiSayac") is RectTransform kds && kds.gameObject.activeSelf)
                return kds.anchoredPosition + new Vector2(kds.sizeDelta.x * 0.5f + 115f, 0f);
            if (akis == null) akis = Object.FindFirstObjectByType<OyunAkisi>();
            if (akis != null && akis.gorevKarti != null && akis.gorevKarti.gameObject.activeInHierarchy)
            {
                var c = new Vector3[4]; ((RectTransform)akis.gorevKarti.transform).GetWorldCorners(c);
                float sf = kat.GetComponent<Canvas>().scaleFactor;
                float alt = (Mathf.Min(c[0].y, c[3].y) - Screen.height * 0.5f) / Mathf.Max(0.01f, sf); // ekran pikseli → katman birimi
                return new Vector2(0f, alt - 80f);
            }
            return new Vector2(0f, kr.height * 0.5f - 470f);
        }
    }
}
