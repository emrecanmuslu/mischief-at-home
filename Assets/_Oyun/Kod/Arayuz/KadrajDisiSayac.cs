using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kadraj dışı sayaç (kullanıcı kararı 2026-12-15): kamera çocuğa kendiliğinden dönmez. Ağır çekimde çocuk ekranda değilse
    /// ekranın üstünde keçe bir rozet çıkar: kalan saniye ve çocuğun hangi yanda olduğunu gösteren ok. Kamera çevrilip çocuk
    /// görününce rozet kaybolur; son 5 sn'de çocuk görünse de oksuz kalır (2026-12-21: çocuğun başında balon yok). Rozete dokunmak gerekmez; yalnız bilgi.
    /// Bölüm yöneticisi her kare Guncelle çağırır (yalnız ağır çekimde); arayüz ilk gerekince bir kez kurulur.
    /// </summary>
    public static class KadrajDisiSayac
    {
        static RectTransform kok, ok; static TMP_Text yazi; static bool acik; static int sonSayi = -1;

        static void Kur()
        {
            if (kok != null) return;
            kok = Mekanik.Kece("KadrajDisiSayac", Mekanik.Katman, new Vector2(250, 104), Mekanik.KeceKrem, 52);
            yazi = Mekanik.Yazi("Sayi", kok, new Vector2(150, 90), new Vector2(18, 0), 60, Mekanik.KeceKahve, "");
            ok = Mekanik.Kece("Ok", kok, new Vector2(60, 60), new Color(0.86f, 0.44f, 0.31f), 30);
            ok.anchoredPosition = new Vector2(-82, 0);
            Mekanik.Yazi("OkYazi", ok, new Vector2(56, 56), new Vector2(2, 2), 40, Color.white, "<");
            kok.gameObject.SetActive(false);
        }

        /// Görev kartının hemen altı, ekranın ortası. Her açılışta hesaplanır (2026-12-21): katman ilk kurulduğu karede ölçeği henüz
        /// uygulanmadığından yer yanlış çıkıyor, rozet görev kartının simgesini örtüyordu.
        static void Yerles()
        {
            var kr = Mekanik.Katman.rect;
            kok.anchoredPosition = new Vector2(0, kr.height * 0.5f - 470f);
            var oa = Object.FindFirstObjectByType<OyunAkisi>();
            var hedef = oa != null && oa.gorevKarti != null ? (RectTransform)oa.gorevKarti.transform
                : oa != null && oa.bolumEkrani != null ? oa.bolumEkrani.Find("Hedef") as RectTransform : null;
            if (hedef == null || !hedef.gameObject.activeInHierarchy) return;
            var c = new Vector3[4]; hedef.GetWorldCorners(c);
            float sf = Mekanik.Katman.GetComponent<Canvas>().scaleFactor;
            // kartın tam açık hâlinin altı (2026-12-21: kart yazıya göre uzuyor; küçükken yerleşen rozet açılan kartın altında kalmasın)
            var hc = hedef.GetComponentInParent<Canvas>(); float hsf = hc != null ? hc.rootCanvas.scaleFactor : 1f;
            float alt = oa != null ? Mathf.Min(c[0].y, c[1].y - oa.GorevTamBoy * hsf) : c[0].y;
            float y = (alt - Screen.height * 0.5f) / Mathf.Max(0.01f, sf); // katman merkez çapalı; piksel → arayüz birimi
            kok.anchoredPosition = new Vector2(0f, y - (28f + 52f));
        }

        /// gorunur: çocuk ekranda mı; saniye: kalan süre; yon: çocuk ekranın solunda (-1) ya da sağında (+1).
        /// sayac: çocuk ekranda olsa da son saniyeler gösterilir (çocuğun başında balon yok, 2026-12-21); o zaman ok gizlenir.
        public static void Guncelle(bool gorunur, float saniye, float yon, bool sayac = false)
        {
            if ((gorunur && !sayac) || KayitGeriSar.Acik) { Gizle(); return; } // açılış kaydı oynarken görünmez (2026-12-31: KAYIT şeridine biniyordu)
            Kur();
            if (!acik)
            {
                acik = true; Yerles(); kok.gameObject.SetActive(true);
                Tween.StopAll(kok); kok.localScale = Vector3.zero;
                Tween.Scale(kok, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            }
            int n = Mathf.Max(0, Mathf.CeilToInt(saniye));
            if (n != sonSayi)
            {
                sonSayi = n; yazi.text = n.ToString();
                yazi.color = n <= 3 ? new Color(0.85f, 0.25f, 0.18f) : Mekanik.KeceKahve;
                if (n <= 5) Tween.PunchScale(yazi.transform, Vector3.one * 0.3f, 0.3f, 5, useUnscaledTime: true);
            }
            ok.gameObject.SetActive(!gorunur);
            if (gorunur) { yazi.rectTransform.anchoredPosition = Vector2.zero; return; }
            // ok çocuğun yanına geçer ve o yöne bakar
            ok.anchoredPosition = new Vector2(yon < 0f ? -82f : 82f, 0f);
            ok.localEulerAngles = new Vector3(0, 0, yon < 0f ? 0f : 180f);
            yazi.rectTransform.anchoredPosition = new Vector2(yon < 0f ? 18f : -18f, 0f);
        }

        public static void Gizle()
        {
            if (!acik || kok == null) return;
            acik = false; sonSayi = -1;
            Tween.StopAll(kok);
            Tween.Scale(kok, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(() => { if (kok != null && !acik) kok.gameObject.SetActive(false); });
        }
    }
}
