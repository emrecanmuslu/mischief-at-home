using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// MEKANSUZ stüdyo açılışı (2026-12-16, öneriler kararı: 6 sn'lik 2,8 MB video kalktı). Siyah zeminde logo (Resources/Acilis/
    /// Mekansuz_Logo.png) yerinde sabit durur; üstündeki yumuşak kenarlı karanlık alttan yukarı kayarak kalkar, logo alttan yukarı
    /// açılarak belirir (kullanıcı isteği: "karanlığın içinden alttan yukarı görünerek"), kısa durur, kararır (~2,2 sn). Hafif bir ışıltı sesi
    /// eşlik eder (eski video sessizdi). Dokununca geçilir. Ekran akıcı çizilmeye başlamadan animasyon başlamaz (açılış takılması
    /// yutmasın); 3 sn içinde başlayamazsa yine başlar. Kendi tuvalini kurar, bitince kendini ve logoyu bellekten atar.
    /// </summary>
    public class StudyoAcilisi : MonoBehaviour
    {
        const float Giris = 1.0f, Tutma = 0.8f, Cikis = 0.35f, Yumusak = 0.45f; // Yumusak: perdenin geçişli alt kenarı (perde boyuna oran)
        Texture2D doku, perdeDoku; CanvasGroup grup; RectTransform logo, perde; Action bitince; float logoBoy;
        bool basladi, bitiyor; int akiciKare; float bekleme, sure;

        /// Açılışı başlatır; logo yoksa hemen bitince'yi çağırır.
        public static void Oynat(Action bitince)
        {
            var doku = Resources.Load<Texture2D>("Acilis/Mekansuz_Logo");
            if (doku == null) { bitince?.Invoke(); return; }
            var go = new GameObject("StudyoAcilisi");
            var a = go.AddComponent<StudyoAcilisi>();
            a.doku = doku; a.bitince = bitince; a.Kur();
        }

        void Kur()
        {
            var tuval = gameObject.AddComponent<Canvas>(); tuval.renderMode = RenderMode.ScreenSpaceOverlay; tuval.sortingOrder = 1000;
            var olcek = gameObject.AddComponent<CanvasScaler>(); olcek.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            olcek.referenceResolution = new Vector2(1080, 1920); olcek.matchWidthOrHeight = 0f;
            gameObject.AddComponent<GraphicRaycaster>();
            grup = gameObject.AddComponent<CanvasGroup>();
            var zemin = new GameObject("Zemin", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            zemin.transform.SetParent(transform, false); zemin.color = Color.black; // dokunuşları da tutar (alttaki menüye geçmez)
            var z = zemin.rectTransform; z.anchorMin = Vector2.zero; z.anchorMax = Vector2.one; z.offsetMin = z.offsetMax = Vector2.zero;

            var resim = new GameObject("Logo", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            resim.transform.SetParent(transform, false); resim.texture = doku; resim.raycastTarget = false;
            logo = resim.rectTransform; logo.anchorMin = logo.anchorMax = logo.pivot = new Vector2(0.5f, 0.5f);
            float en = 860f; logoBoy = en * doku.height / doku.width; logo.sizeDelta = new Vector2(en, logoBoy); // dikey ekranda enin ~%80'i

            // karanlık perde: üstü tam siyah, alt kenarı yumuşak geçişli; logonun üstünden alttan yukarı kayarak kalkar
            perdeDoku = new Texture2D(1, 128, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "AcilisPerde" };
            for (int y = 0; y < 128; y++) { float t = Mathf.Clamp01(y / 127f / Yumusak); perdeDoku.SetPixel(0, y, new Color(0, 0, 0, t * t * (3f - 2f * t))); }
            perdeDoku.Apply();
            var pr = new GameObject("Perde", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            pr.transform.SetParent(transform, false); pr.texture = perdeDoku; pr.raycastTarget = false;
            perde = pr.rectTransform; perde.anchorMin = perde.anchorMax = new Vector2(0.5f, 0.5f); perde.pivot = new Vector2(0.5f, 0f);
            float pb = logoBoy * 2.4f; perde.sizeDelta = new Vector2(en + 200f, pb);
            perde.anchoredPosition = new Vector2(0, -logoBoy * 0.5f - pb * Yumusak - 10f); // tam siyah kısım logoyu baştan örter
        }

        void Update()
        {
            if (bitiyor) return;
            if (!basladi)
            {
                akiciKare = Time.unscaledDeltaTime < 0.05f ? akiciKare + 1 : 0; // art arda 10 akıcı kare = açılış yüklemesi bitti
                bekleme += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
                if (akiciKare >= 10 || bekleme > 3f) Baslat();
                return;
            }
            sure += Time.unscaledDeltaTime;
            var p = Pointer.current;
            if (sure > 0.3f && p != null && p.press.wasPressedThisFrame) Bitir(0.3f); // dokununca geçilir
        }

        void Baslat()
        {
            basladi = true;
            // perde, yumuşak alt kenarı logonun üstünü geçene dek yukarı kayar
            Tween.UIAnchoredPosition(perde, new Vector2(0, logoBoy * 0.5f + 10f), Giris, Ease.InOutSine, useUnscaledTime: true);
            Tween.Delay(this, 0.15f, a => { Ses.Cal(Ses.Tur.Isilti, 0.6f); Ses.IsiltiSusana = Time.unscaledTime + Giris + Tutma + 1.5f; }, useUnscaledTime: true);
            Tween.Delay(this, Giris + Tutma, a => a.Bitir(Cikis), useUnscaledTime: true);
        }

        void Bitir(float sure)
        {
            if (bitiyor) return;
            bitiyor = true;
            var b = bitince; bitince = null;
            b?.Invoke(); // ana menü kararmanın altında girişine başlar
            Tween.Alpha(grup, 0f, sure, useUnscaledTime: true).OnComplete(this, a => a.Birak());
        }

        void Birak()
        {
            doku = null;
            if (perdeDoku != null) Destroy(perdeDoku);
            Destroy(gameObject);
            Resources.UnloadUnusedAssets();
        }
    }
}
