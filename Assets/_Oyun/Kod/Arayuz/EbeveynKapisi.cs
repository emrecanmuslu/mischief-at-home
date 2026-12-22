using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ebeveyn kapısı (A3d yayın uyumluluğu, kullanıcı kararı 2026-12-22): 13 yaş altında her satın alma (ipucu/yıldız paketi,
    /// başlangıç paketi, Reklamsız) önce bu kapıdan geçer (Magaza.UrunAl / ReklamsiziAl). Basit ve tarafsız: "Bir yetişkine sor"
    /// kartı, iki basamaklı × tek basamaklı bir çarpma (ör. 14 × 7) ve sayı tuşları; cevap yazılıp TAMAM'a basılır. Şık yok
    /// (tahminle geçilmesin); yanlışta kart sallanır, yeni soru gelir. Vazgeç ya da geri tuşu → satın alma iptal sayılır (hata
    /// yazısı çıkmaz). Kart kendi tuvalinde, her panonun üstünde (dükkân 500, kutu açılışı 600 → 700). Gerçek zamanla çalışır.
    /// </summary>
    public class EbeveynKapisi : MonoBehaviour
    {
        public static bool Acik => acik != null;
        static EbeveynKapisi acik;

        Action<bool> sonuc; int a, b, cevap = -1; bool bitti;
        RectTransform kart; CanvasGroup grup; TMP_Text soruYazi, cevapYazi;
        static readonly Color TusRenk = new(1f, 0.98f, 0.94f);

        /// Kapıyı açar; 'sonuc' bir kez: true = doğru cevap, false = vazgeçildi. Zaten açıksa yeni istek vazgeçilmiş sayılır.
        public static void Sor(Action<bool> sonuc)
        {
            if (acik != null) { sonuc?.Invoke(false); return; }
            var g = new GameObject("EbeveynKapisi", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(g);
            var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 700;
            var o = g.GetComponent<CanvasScaler>(); o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            o.referenceResolution = new Vector2(1080, 1920); o.matchWidthOrHeight = 0.5f;
            var k = g.AddComponent<EbeveynKapisi>(); k.sonuc = sonuc; acik = k; k.Kur();
        }

        /// Geri tuşu: vazgeç.
        public static void Vazgec() { if (acik != null) acik.Bitir(false); }

        void Kur()
        {
            var r = (RectTransform)transform;
            grup = gameObject.AddComponent<CanvasGroup>(); grup.alpha = 0f;
            var zemin = new GameObject("Zemin", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            zemin.rectTransform.SetParent(r, false);
            zemin.rectTransform.anchorMin = Vector2.zero; zemin.rectTransform.anchorMax = Vector2.one; zemin.rectTransform.offsetMin = zemin.rectTransform.offsetMax = Vector2.zero;
            zemin.color = new Color(0.10f, 0.07f, 0.05f, 0.82f); // dokunuşları tutar

            kart = Mekanik.Kece("Kart", r, new Vector2(880, 1360), Mekanik.KeceKrem, 56);
            Mekanik.Yazi("Baslik", kart, new Vector2(780, 100), new Vector2(0, 580), 60, Mekanik.KeceKahve, Dil.T("ebeveyn.baslik", "Bir yetişkine sor"));
            Mekanik.Yazi("Bilgi", kart, new Vector2(760, 110), new Vector2(0, 485), 34, Mekanik.KeceKahve * 0.85f,
                Dil.T("ebeveyn.bilgi", "Satın almak için bir yetişkin bu işlemi çözsün."));
            soruYazi = Mekanik.Yazi("Soru", kart, new Vector2(700, 110), new Vector2(0, 370), 78, Mekanik.KeceKahve, "");
            soruYazi.textWrappingMode = TextWrappingModes.NoWrap;
            var kutu = Mekanik.Kece("Cevap", kart, new Vector2(360, 110), Color.white, 30);
            kutu.anchoredPosition = new Vector2(0, 250);
            cevapYazi = Mekanik.Yazi("Yazi", kutu, new Vector2(320, 96), Vector2.zero, 64, Mekanik.KeceKahve, "");
            cevapYazi.textWrappingMode = TextWrappingModes.NoWrap;

            // sayı tuşları: 1-9, alt satırda Sil · 0 · TAMAM
            const float En = 200f, Boy = 120f, Ara = 22f, Ust = 100f;
            for (int i = 0; i < 12; i++)
            {
                int s = i / 3, c = i % 3;
                var yer = new Vector2((c - 1) * (En + Ara), Ust - s * (Boy + Ara));
                if (i < 9) { int n = i + 1; Tus("T" + n, yer, n.ToString(), 58, TusRenk, Mekanik.KeceKahve, () => Yaz(n), i); }
                else if (i == 9) Tus("Sil", yer, Dil.T("ebeveyn.sil", "Sil"), 40, new Color(0.93f, 0.86f, 0.74f), Mekanik.KeceKahve, Sil, i);
                else if (i == 10) Tus("T0", yer, "0", 58, TusRenk, Mekanik.KeceKahve, () => Yaz(0), i);
                else Tus("Tamam", yer, Dil.T("yas.tamam", "TAMAM"), 40, Mekanik.KeceYesil, Color.white, Onayla, i);
            }
            var vaz = Mekanik.Kece("Vazgec", kart, new Vector2(420, 100), new Color(0.93f, 0.86f, 0.74f), 40);
            vaz.anchoredPosition = new Vector2(0, -560);
            var vg = vaz.GetComponent<Kece>(); if (vg.Govde != null) vg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", vaz, new Vector2(380, 84), Vector2.zero, 40, Mekanik.KeceKahve, Dil.T("ebeveyn.vazgec", "Vazgeç"));
            vaz.gameObject.AddComponent<Button>().onClick.AddListener(() => { Ses.Cal(Ses.Tur.Tik, 0.45f, 0.9f); Bitir(false); });

            YeniSoru();
            Tween.Alpha(grup, 1f, 0.25f, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(0.9f, 0.9f, 1f), Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
        }

        void Tus(string ad, Vector2 yer, string metin, float punto, Color renk, Color yazi, Action tik, int sira)
        {
            var k = Mekanik.Kece(ad, kart, new Vector2(200, 120), renk, 34);
            k.anchoredPosition = yer;
            var kg = k.GetComponent<Kece>(); if (kg.Govde != null) kg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", k, new Vector2(176, 104), Vector2.zero, punto, yazi, metin).textWrappingMode = TextWrappingModes.NoWrap;
            var b = k.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() =>
            {
                if (bitti) return;
                Ses.Cal(Ses.Tur.Tik, 0.45f, 1.05f); Titresim.Cal(Titresim.Tur.Secim, 0.5f);
                Tween.PunchScale(k, Vector3.one * -0.08f, 0.2f, 4, useUnscaledTime: true);
                tik();
            });
            k.localScale = Vector3.zero;
            Tween.Scale(k, Vector3.one, 0.3f, Ease.OutBack, startDelay: 0.04f + sira * 0.02f, useUnscaledTime: true);
        }

        /// İki basamaklı × tek basamaklı (11–19 × 3–9): çocuk için zor, yetişkin için birkaç saniye.
        void YeniSoru()
        {
            a = UnityEngine.Random.Range(11, 20); b = UnityEngine.Random.Range(3, 10);
            soruYazi.text = a + " × " + b + " = ?";
            cevap = -1; CevapYaz();
        }

        void Yaz(int n) { if (cevap >= 100) return; cevap = cevap < 0 ? n : cevap * 10 + n; CevapYaz(); }
        void Sil() { cevap = cevap < 10 ? -1 : cevap / 10; CevapYaz(); }
        void CevapYaz() => cevapYazi.text = cevap < 0 ? "" : cevap.ToString();

        void Onayla()
        {
            if (cevap < 0) { Mekanik.Durt(cevapYazi.transform.parent, 0.1f, 0.3f, 6); return; }
            if (cevap == a * b) { Ses.Cal(Ses.Tur.Bas, 0.6f); Titresim.Cal(Titresim.Tur.Secim); Bitir(true); return; }
            // yanlış: kart sallanır, yeni soru (ipucu yok)
            Tween.PunchLocalRotation(kart, new Vector3(0, 0, 4f), 0.4f, 8, useUnscaledTime: true);
            Titresim.Cal(Titresim.Tur.Uyari); Ses.Cal(Ses.Tur.Tik, 0.6f, 0.7f);
            YeniSoru();
        }

        void Bitir(bool gecti)
        {
            if (bitti) return;
            bitti = true; acik = null;
            var s = sonuc; sonuc = null;
            grup.blocksRaycasts = false;
            Tween.Scale(kart, Vector3.one * 0.92f, 0.2f, Ease.InBack, useUnscaledTime: true);
            Tween.Alpha(grup, 0f, 0.22f, useUnscaledTime: true).OnComplete(this, k => Destroy(k.gameObject));
            s?.Invoke(gecti);
        }

        void OnDestroy() { if (acik == this) acik = null; if (!bitti) { bitti = true; var s = sonuc; sonuc = null; s?.Invoke(false); } }
    }
}
