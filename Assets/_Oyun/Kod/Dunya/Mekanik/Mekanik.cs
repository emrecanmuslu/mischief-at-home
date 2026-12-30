using TMPro;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Dünya 1 yeni plan (2026-12-15) ortak mekanik yardımcıları: ekrandan dünyaya izdüşüm, oyun üstü keçe arayüz katmanı
    /// (pop-up, joystick, geri sarma düğmesi), keçe parça/yazı üreticileri, bölüm sökülünce temizlik.
    /// </summary>
    /// Otomatik gerileme testi (SeviyeTest) için: mekaniği oyuncu girdisi olmadan başarıyla bitirir.
    public interface ITestCozum { void TestCoz(); }

    public static class Mekanik
    {
        static Canvas katman;

        public static Camera Kamera => Camera.main;

        /// Ekran noktasının y yüksekliğindeki yatay düzlemle kesiştiği dünya noktası.
        public static bool Duzlem(Vector2 ekran, float y, out Vector3 nokta)
        {
            nokta = default; var k = Kamera; if (k == null) return false;
            var r = k.ScreenPointToRay(ekran);
            if (!new Plane(Vector3.up, new Vector3(0, y, 0)).Raycast(r, out float t)) return false;
            nokta = r.GetPoint(t); return true;
        }

        /// Dünya noktasının ekran yeri.
        public static Vector2 Ekran(Vector3 dunya) { var k = Kamera; return k != null ? (Vector2)k.WorldToScreenPoint(dunya) : Vector2.zero; }

        /// Oyunun üstündeki mekanik arayüz katmanı (1080x1920 ölçekli, tek kez kurulur).
        public static RectTransform Katman
        {
            get
            {
                if (katman == null)
                {
                    var g = new GameObject("MekanikKatmani", typeof(RectTransform));
                    Object.DontDestroyOnLoad(g);
                    katman = g.AddComponent<Canvas>(); katman.renderMode = RenderMode.ScreenSpaceOverlay; katman.sortingOrder = 400;
                    var o = g.AddComponent<CanvasScaler>(); o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    o.referenceResolution = new Vector2(1080, 1920); o.matchWidthOrHeight = 0.5f;
                    g.AddComponent<GraphicRaycaster>();
                }
                return (RectTransform)katman.transform;
            }
        }

        /// Ögenin kök tuvalinin o anki boyu (tuval birimi). Yeni kurulan arayüzde RectTransform.rect henüz güncellenmemiş olabilir
        /// (ilk karede ekran pikseli döner); ScaleWithScreenSize tuvalde boy, ekran ve eşleme ayarından hesaplanır.
        public static Vector2 TuvalBoyu(Component c)
        {
            var cv = c != null ? c.GetComponentInParent<Canvas>() : null; if (cv != null) cv = cv.rootCanvas;
            if (cv == null) return new Vector2(1080f, 1920f);
            if (cv.TryGetComponent<CanvasScaler>(out var sc) && sc.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize && Screen.width > 0 && Screen.height > 0)
            {
                float lw = Mathf.Log(Screen.width / sc.referenceResolution.x, 2f), lh = Mathf.Log(Screen.height / sc.referenceResolution.y, 2f);
                float f = Mathf.Pow(2f, Mathf.Lerp(lw, lh, sc.matchWidthOrHeight));
                return new Vector2(Screen.width / f, Screen.height / f);
            }
            return ((RectTransform)cv.transform).rect.size;
        }

        /// Mola panosu açıkken mekanik katmanı (kayıt "4 sn önce" perdesi, açılır pencereler, KAM düğmesi) gizlenir: katman 400'de,
        /// ana arayüz (mola) 10'da çizildiği için mola panosunun üstüne biniyordu (mobil test 3, S18). Yumuşak geçiş, dokunuş da kapanır.
        public static void MolaGizle(bool gizli)
        {
            if (katman == null) return;
            if (!katman.TryGetComponent<CanvasGroup>(out var g)) g = katman.gameObject.AddComponent<CanvasGroup>();
            Tween.StopAll(g);
            g.blocksRaycasts = !gizli;
            Tween.Alpha(g, gizli ? 0f : 1f, 0.15f, useUnscaledTime: true);
        }

        /// Ekran pikselinden katman yerel noktasına.
        public static Vector2 Yerel(Vector2 ekran)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(Katman, ekran, null, out var v); return v;
        }

        /// Düğmeyi "dürter" (ölçek vuruşu). Önce düğmenin süren ölçek canlandırmalarını durdurup ölçeği 1'e oturtur: beliriş (0'dan büyüme)
        /// sürerken başlayan vuruş 0 ölçeği taban alıp düğmeyi görünmez bırakıyordu (mobil test 3, S19 KAM düğmesi).
        public static void Durt(Transform t, float guc, float sure, int titres)
        {
            if (t == null) return;
            Tween.StopAll(t); t.localScale = Vector3.one;
            Tween.PunchScale(t, Vector3.one * guc, sure, titres, useUnscaledTime: true);
        }

        /// Alttaki bölüm düğmelerinin (KAM, KAYDI İZLE) ortak ölçüsü (1080 tabanlı). Kullanıcı 2026-12-30: 120 px görünüş fazla iriydi;
        /// görünüş 92 px, parmak alanı DokunmaPayi ile yine en az 120 px (mobil test 3).
        public const float AltDugmeBoy = 92f, AltDugmeYazi = 36f;

        /// Görünmez dokunma payı: düğme küçük görünür, dokunma alanı en az enAz px yükseklikte kalır (tıklama üstteki Button'a gider).
        public static void DokunmaPayi(RectTransform d, float enAz = 120f)
        {
            var p = Duz("DokunmaPayi", d, new Vector2(d.sizeDelta.x + 16f, Mathf.Max(enAz, d.sizeDelta.y)), new Color(0f, 0f, 0f, 0f));
            p.GetComponent<Image>().raycastTarget = true; p.SetAsFirstSibling();
        }

        public static RectTransform Kece(string ad, Transform ust, Vector2 boy, Color renk, float yaricap, bool dikis = true, bool golge = true)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy;
            var k = g.AddComponent<Kece>(); k.renk = renk; k.yaricap = yaricap; k.dikis = dikis; k.golge = golge; k.golgeKayma = 6f; k.Kur();
            if (k.Govde != null) k.Govde.raycastTarget = false;
            return r;
        }

        public static RectTransform Duz(string ad, Transform ust, Vector2 boy, Color renk)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy;
            var i = g.AddComponent<Image>(); i.color = renk; i.raycastTarget = false;
            return r;
        }

        public static TMP_Text Yazi(string ad, Transform ust, Vector2 boy, Vector2 yer, float punto, Color renk, string metin)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy; r.anchoredPosition = yer;
            var t = g.AddComponent<TextMeshProUGUI>();
            // oyunun yazı tipi (2026-12-15: mekanik pencereleri varsayılan TMP fontuyla çıkıyordu)
            var ay = ArayuzAyarlari.Ornek; if (ay != null && ay.baslikYazi != null) t.font = ay.baslikYazi;
            t.alignment = TextAlignmentOptions.Center; t.color = renk; t.raycastTarget = false;
            t.enableAutoSizing = true; t.fontSizeMax = punto; t.fontSizeMin = Mathf.Min(punto, 22f); t.fontSize = punto;
            t.textWrappingMode = TextWrappingModes.Normal; t.overflowMode = TextOverflowModes.Ellipsis;
            t.text = metin;
            return t;
        }

        public static readonly Color KeceKrem = new(0.96f, 0.91f, 0.80f), KeceKahve = new(0.45f, 0.30f, 0.20f),
            KeceYesil = new(0.45f, 0.70f, 0.42f), KeceKirmizi = new(0.86f, 0.38f, 0.32f), KeceSari = new(0.98f, 0.80f, 0.35f);
    }
}
