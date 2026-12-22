using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD || YARAMAZ_TEST_ARACLARI
    // A3d yayın uyumluluğu (2026-12-22, C1) + A3e: editörde, geliştirme ve test derlemesinde (YARAMAZ_TEST_ARACLARI) derlenir; mağaza
    // derlemesinde derlenmez (yayında gösterge ve açılışta
    // kendiliğinden kurulma yok; eski test derlemesinden kalan "test.fps" kaydı yayında etkisiz).
    /// <summary>
    /// GEÇİCİ — TestFlight testi (mobil test 2, 2026-12-21, kullanıcı isteği): ekranın sol üstünde kare hızı göstergesi.
    /// Ayarlar'daki "Test: FPS göstergesi" düğmesiyle açılır/kapanır ("Test: her şeyi sıfırla" ile aynı koşul: test derlemesinde
    /// hep görünür). Gösterge her kare değil 0,5 sn'de bir yazılır: ortalama FPS, %1 en düşük (son ~5 sn'nin en kötü %1 karesi)
    /// ve ortalama kare süresi (ms). Kapalıyken nesne yok, Update yok. Ölçüm çöp üretmez (önceden ayrılmış diziler, SetText).
    /// Mağazaya çıkmadan önce bu dosya ve OyunAkisi.TestSifirla.cs içindeki FPS düğmesi kaldırılır (GDD notu).
    /// </summary>
    public class FpsGostergesi : MonoBehaviour
    {
        const string Anahtar = "test.fps";
        static FpsGostergesi ornek;

        public static bool Acik => PlayerPrefs.GetInt(Anahtar, 0) == 1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Baslat() { if (Acik) Kur(); }

        public static void Degistir()
        {
            bool a = !Acik;
            PlayerPrefs.SetInt(Anahtar, a ? 1 : 0); PlayerPrefs.Save();
            if (a) Kur();
            else if (ornek != null) { Destroy(ornek.gameObject); ornek = null; }
        }

        static void Kur()
        {
            if (ornek != null) return;
            var g = new GameObject("FpsGostergesi", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            DontDestroyOnLoad(g);
            var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 900; // her şeyin üstünde
            var o = g.GetComponent<CanvasScaler>(); o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            o.referenceResolution = new Vector2(1080, 1920); o.matchWidthOrHeight = 0f;
            ornek = g.AddComponent<FpsGostergesi>();
            // güvenli alan: çentik / Dynamic Island altına
            var alan = new GameObject("Alan", typeof(RectTransform)).GetComponent<RectTransform>();
            alan.SetParent(g.transform, false);
            var sa = Performans.GuvenliOran();
            alan.anchorMin = new Vector2(sa.xMin, sa.yMin);
            alan.anchorMax = new Vector2(sa.xMax, sa.yMax);
            alan.offsetMin = alan.offsetMax = Vector2.zero;
            var zemin = new GameObject("Zemin", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
            zemin.rectTransform.SetParent(alan, false); zemin.color = new Color(0f, 0f, 0f, 0.55f); zemin.raycastTarget = false;
            var zr = zemin.rectTransform; zr.anchorMin = zr.anchorMax = zr.pivot = new Vector2(0f, 1f);
            zr.anchoredPosition = new Vector2(12f, -150f); zr.sizeDelta = new Vector2(430f, 104f);
            var t = new GameObject("Yazi", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            t.rectTransform.SetParent(zr, false);
            t.rectTransform.anchorMin = new Vector2(0f, 0.45f); t.rectTransform.anchorMax = Vector2.one; t.rectTransform.offsetMin = new Vector2(12f, 0f); t.rectTransform.offsetMax = new Vector2(-8f, 0f);
            var ay = ArayuzAyarlari.Ornek; if (ay != null && ay.govdeYazi != null) t.font = ay.govdeYazi;
            t.fontSize = 34f; t.enableAutoSizing = true; t.fontSizeMin = 18f; t.fontSizeMax = 34f;
            t.color = Color.white; t.alignment = TextAlignmentOptions.MidlineLeft; t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.text = "...";
            ornek.yazi = t;
            // ikinci satır: kademe, hedef kare, çizim ölçeği (izleyici indirdi mi, cihazda görülsün)
            var d = Instantiate(t, zr); d.name = "Durum";
            d.rectTransform.anchorMin = Vector2.zero; d.rectTransform.anchorMax = new Vector2(1f, 0.5f);
            d.fontSizeMax = 26f; d.color = new Color(1f, 1f, 1f, 0.8f);
            ornek.durum = d;
        }

        TMP_Text yazi, durum; string sonDurum;
        const int Boy = 300; // ~5 sn (60 kare)
        readonly float[] kareler = new float[Boy], sirali = new float[Boy];
        int sira, dolu; float pencere, pencereToplam; int pencereAdet;

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            if (dt <= 0f) return;
            kareler[sira] = dt; sira = (sira + 1) % Boy; if (dolu < Boy) dolu++;
            pencere += dt; pencereToplam += dt; pencereAdet++;
            if (pencere < 0.5f) return;
            float ort = pencereToplam / Mathf.Max(1, pencereAdet);
            pencere = 0f; pencereToplam = 0f; pencereAdet = 0;
            // %1 en düşük: son 'dolu' karenin en uzun %1'inin ortalaması (en az bir kare)
            System.Array.Copy(kareler, sirali, dolu);
            System.Array.Sort(sirali, 0, dolu);
            int n = Mathf.Max(1, dolu / 100); float kotu = 0f;
            for (int i = dolu - n; i < dolu; i++) kotu += sirali[i];
            kotu /= n;
            yazi.SetText("{0:0} FPS  1% {1:0}  {2:1} ms", 1f / ort, 1f / kotu, ort * 1000f);
            var s = Performans.KisaDurum; if (s != sonDurum) { sonDurum = s; durum.text = s; }
        }
    }
#endif
}
