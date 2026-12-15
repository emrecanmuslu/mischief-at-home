using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kadraj dışı sayaç (kullanıcı kararı 2026-12-15): kamera çocuğa kendiliğinden dönmez. Ağır çekimde çocuk ekranda değilse
    /// ekranın üstünde keçe bir rozet çıkar: kalan saniye ve çocuğun hangi yanda olduğunu gösteren ok. Kamera çevrilip çocuk
    /// görününce rozet kaybolur (çocuğun tepesindeki balon zaten görünür). Rozete dokunmak gerekmez; yalnız bilgi.
    /// Bölüm yöneticisi her kare Guncelle çağırır (yalnız ağır çekimde); arayüz ilk gerekince bir kez kurulur.
    /// </summary>
    public static class KadrajDisiSayac
    {
        static RectTransform kok, ok; static TMP_Text yazi; static bool acik; static int sonSayi = -1;

        static void Kur()
        {
            if (kok != null) return;
            var kr = Mekanik.Katman.rect;
            kok = Mekanik.Kece("KadrajDisiSayac", Mekanik.Katman, new Vector2(250, 104), Mekanik.KeceKrem, 52);
            kok.anchoredPosition = new Vector2(0, kr.height * 0.5f - 470f);
            // görev kartının (Hedef) hemen altı, ekranın ortası
            var oa = Object.FindFirstObjectByType<OyunAkisi>();
            var hedef = oa != null && oa.bolumEkrani != null ? oa.bolumEkrani.Find("Hedef") as RectTransform : null;
            if (hedef != null)
            {
                var c = new Vector3[4]; hedef.GetWorldCorners(c);
                kok.anchoredPosition = new Vector2(0f, Mekanik.Yerel(new Vector2(Screen.width * 0.5f, c[0].y)).y - (28f + 52f));
            }
            yazi = Mekanik.Yazi("Sayi", kok, new Vector2(150, 90), new Vector2(18, 0), 60, Mekanik.KeceKahve, "");
            ok = Mekanik.Kece("Ok", kok, new Vector2(60, 60), new Color(0.86f, 0.44f, 0.31f), 30);
            ok.anchoredPosition = new Vector2(-82, 0);
            Mekanik.Yazi("OkYazi", ok, new Vector2(56, 56), new Vector2(2, 2), 40, Color.white, "<");
            kok.gameObject.SetActive(false);
        }

        /// gorunur: çocuk ekranda mı; saniye: kalan süre; yon: çocuk ekranın solunda (-1) ya da sağında (+1).
        public static void Guncelle(bool gorunur, float saniye, float yon)
        {
            if (gorunur) { Gizle(); return; }
            Kur();
            if (!acik)
            {
                acik = true; kok.gameObject.SetActive(true);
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
