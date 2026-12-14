using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// "Ver!" keçe rozeti (kullanıcı seçimi 2026-12-13, tur4 "Çocuğa verme" B): tutulan eşya çocuğun üstüne gelince çocuğun
    /// başının yanında konuşma balonu biçiminde yaylanarak açılır (sallanan açık el + "Ver!"); bırakınca "Aldı!" olur,
    /// yıldızlar saçılır ve kapanır. Ekran uzayında, yalnız görünürken her kare çocuğun başını izler.
    /// </summary>
    public class VerRozeti : MonoBehaviour
    {
        public static VerRozeti Ornek { get; private set; }
        public RectTransform rozet;
        public TMP_Text yazi;
        public RectTransform el;
        public Image[] yildizlar;
        [Tooltip("İstemedi: yazı yerine çıkan çarpı (telefon testi 3, 2026-12-14)")]
        public Image carpi;

        Transform hedef; Camera kam; RectTransform tuval; Sequence elTw; bool acik; float yukseklik = 0.25f;

        void Awake() { Ornek = this; tuval = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform; /* kök tuval: rozetin kendi alt tuvali olabilir */ rozet.gameObject.SetActive(false); }
        void OnDestroy() { if (Ornek == this) Ornek = null; }

        /// Çocuğun başı (ya da kökü) üstünde gösterir. Takma yerinde (kumandanın pil yeri) metin "Tak!", yükseklik kısa.
        public void Goster(Transform bas, string metin = null, float yuksek = 0.25f)
        {
            hedef = bas; kam = Camera.main; yukseklik = yuksek;
            if (acik) { yazi.text = metin ?? Dil.T("ver.ver", "Ver!"); return; } // açıkken başka hedefe geçti (çocuk ↔ takma yeri): yazı da değişir
            acik = true;
            yazi.text = metin ?? Dil.T("ver.ver", "Ver!"); yazi.gameObject.SetActive(true); el.gameObject.SetActive(true);
            if (carpi != null) carpi.gameObject.SetActive(false);
            foreach (var y in yildizlar) y.gameObject.SetActive(false);
            rozet.gameObject.SetActive(true); Tween.StopAll(rozet); Izle();
            rozet.localScale = Vector3.zero;
            Tween.Scale(rozet, Vector3.one, 0.32f, Ease.OutBack, useUnscaledTime: true);
            elTw.Stop();
            el.localEulerAngles = Vector3.zero;
            elTw = Sequence.Create(-1, useUnscaledTime: true)
                .Chain(Tween.LocalEulerAngles(el, Vector3.zero, new Vector3(0, 0, 16), 0.22f, Ease.InOutSine, useUnscaledTime: true))
                .Chain(Tween.LocalEulerAngles(el, new Vector3(0, 0, 16), new Vector3(0, 0, -12), 0.3f, Ease.InOutSine, useUnscaledTime: true))
                .Chain(Tween.LocalEulerAngles(el, new Vector3(0, 0, -12), Vector3.zero, 0.22f, Ease.InOutSine, useUnscaledTime: true));
        }

        /// Eşya çocuktan uzaklaştı: söner.
        public void Gizle()
        {
            if (!acik) return;
            acik = false; elTw.Stop(); Tween.StopAll(rozet);
            Tween.Scale(rozet, Vector3.zero, 0.18f, Ease.InBack, useUnscaledTime: true).OnComplete(this, t => t.rozet.gameObject.SetActive(false));
        }

        /// Bırakıldı, çocuk aldı: "Aldı!", yıldız saçılır, kapanır.
        public void Aldi(string metin = null)
        {
            if (!acik) return;
            acik = false; elTw.Stop(); Tween.StopAll(rozet);
            yazi.text = metin ?? Dil.T("ver.aldi", "Aldı!");
            Tween.PunchScale(rozet, Vector3.one * 0.25f, 0.35f, 8, useUnscaledTime: true);
            for (int i = 0; i < yildizlar.Length; i++)
            {
                var y = yildizlar[i].rectTransform; y.gameObject.SetActive(true);
                float a = (i / (float)yildizlar.Length) * Mathf.PI * 2f + 0.4f;
                y.anchoredPosition = Vector2.zero; y.localScale = Vector3.one * 0.4f;
                Tween.UIAnchoredPosition(y, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 190f, 0.55f, Ease.OutCubic, useUnscaledTime: true);
                Tween.Scale(y, Vector3.one, 0.25f, Ease.OutBack, useUnscaledTime: true);
                Tween.Alpha(yildizlar[i], 1f, 0f, 0.3f, startDelay: 0.35f, useUnscaledTime: true);
            }
            Tween.Scale(rozet, Vector3.zero, 0.2f, Ease.InBack, startDelay: 0.7f, useUnscaledTime: true).OnComplete(this, t => t.rozet.gameObject.SetActive(false));
        }

        /// Bırakıldı ama çocuk istemedi: el ve yazı yerine büyük çarpı belirir, rozet "hayır" der gibi sallanır, kapanır.
        public void Reddetti()
        {
            if (!acik) return;
            acik = false; elTw.Stop(); Tween.StopAll(rozet);
            yazi.gameObject.SetActive(false); el.gameObject.SetActive(false);
            if (carpi != null)
            {
                var c = carpi.rectTransform; carpi.gameObject.SetActive(true);
                c.localScale = Vector3.zero; c.localEulerAngles = new Vector3(0, 0, -40f);
                Tween.Scale(c, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
                Tween.LocalEulerAngles(c, new Vector3(0, 0, -40f), Vector3.zero, 0.3f, Ease.OutBack, useUnscaledTime: true);
            }
            Tween.ShakeLocalRotation(rozet, new Vector3(0, 0, 16f), 0.5f, 9, useUnscaledTime: true); // konumu Izle yazıyor; dönerek "hayır" der
            Tween.Scale(rozet, Vector3.zero, 0.2f, Ease.InBack, startDelay: 0.85f, useUnscaledTime: true).OnComplete(this, t => t.rozet.gameObject.SetActive(false));
        }

        void LateUpdate() { if (rozet.gameObject.activeSelf) Izle(); }

        void Izle()
        {
            if (hedef == null || kam == null) return;
            var ek = kam.WorldToScreenPoint(hedef.position + Vector3.up * yukseklik);
            if (ek.z < 0f) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(tuval, ek, null, out var yer);
            // başın sağ üstünde; ekran kenarından taşmaz
            yer += new Vector2(170f, 70f);
            var r = tuval.rect; var b = rozet.sizeDelta * 0.5f;
            yer.x = Mathf.Clamp(yer.x, r.xMin + b.x + 20f, r.xMax - b.x - 20f);
            yer.y = Mathf.Clamp(yer.y, r.yMin + b.y + 200f, r.yMax - b.y - 260f);
            rozet.anchoredPosition = yer;
        }
    }
}
