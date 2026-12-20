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
        [Tooltip("Balonun kuyruğu (45° döndürülmüş keçe kare): Izle her kare başı gösterecek yere koyar")]
        public RectTransform kuyruk;

        Transform hedef; Camera kam; RectTransform tuval; Sequence elTw; bool acik; float yukseklik = 0.25f;

        void Awake()
        {
            Ornek = this; tuval = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform; /* kök tuval: rozetin kendi alt tuvali olabilir */
            if (kuyruk == null) kuyruk = rozet.Find("Kuyruk") as RectTransform; // eski sahne: kurucu alanı doldurmadan önce
            rozet.gameObject.SetActive(false);
        }
        void OnDestroy() { if (Ornek == this) Ornek = null; }

        /// Çocuğun başı (ya da kökü) üstünde gösterir. Takma yerinde (kumandanın pil yeri) metin "Tak!", yükseklik kısa.
        public void Goster(Transform bas, string metin = null, float yuksek = 0.25f)
        {
            Genis(false);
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

        // ---- öğretici balon (2026-12-14, "Yakından bak"): aynı keçe balon, iki satırlık yazıya göre geniş ----
        Vector2 asilRozet, asilYazi, asilYaziYer, asilEl; bool olculdu, genis;

        void Genis(bool ac)
        {
            if (!olculdu) { olculdu = true; asilRozet = rozet.sizeDelta; asilYazi = yazi.rectTransform.sizeDelta; asilYaziYer = yazi.rectTransform.anchoredPosition; asilEl = el.anchoredPosition; }
            if (genis == ac) return;
            genis = ac;
            rozet.sizeDelta = ac ? new Vector2(600f, 190f) : asilRozet;
            yazi.rectTransform.sizeDelta = ac ? new Vector2(420f, 150f) : asilYazi;
            yazi.rectTransform.anchoredPosition = ac ? new Vector2(60f, 2f) : asilYaziYer;
            yazi.textWrappingMode = ac ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
            el.anchoredPosition = ac ? new Vector2(-205f, -30f) : asilEl;
        }

        /// Bir nesnenin üstünde öğretici balon (iki satıra kadar yazı, sallanan el). Gizle ile kapanır.
        public void Ipucu(Transform nesne, string metin, float yuksek)
        {
            Goster(nesne, metin, yuksek);
            Genis(true);
            yazi.text = metin;
        }
        public bool IpucuAcik => acik && genis;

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

        // Kuyruk: 56 px keçe kare 45° dönük; köşegen yarısı ~40 px. Balon kenarından ~27 px dışarı taşar (ucu).
        const float KuyrukIc = 13f, KuyrukTasma = 27f, BasPayi = 8f, KuyrukKenar = 46f;

        /// Kullanıcı bulgusu 2026-12-21: balon başın sağ üstüne konup ekran kenarına itiliyor, kuyruk sabit sol altta kaldığı için
        /// çocuk sağdayken kuyruk boşluğu gösteriyordu. Şimdi balon başın tam üstünde, yatayda ortalı; kenar yüzünden kayarsa
        /// kuyruk başın x'ine kayar (balonun içinde kalarak). Baş ekranın üstüne çok yakınsa balon başın altına geçer, kuyruk yukarı.
        void Izle()
        {
            if (hedef == null || kam == null) return;
            var ek = kam.WorldToScreenPoint(hedef.position + Vector3.up * yukseklik);
            if (ek.z < 0f) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(tuval, ek, null, out var bas);
            var r = tuval.rect; var b = rozet.sizeDelta * 0.5f;
            float ustSinir = r.yMax - b.y - 260f, altSinir = r.yMin + b.y + 200f; // üstte sayaç/plan kartı, altta düğmeler
            float aralik = b.y + KuyrukTasma + BasPayi;
            var yer = new Vector2(bas.x, bas.y + aralik);
            bool alta = false;
            if (yer.y > ustSinir) // üstte yer yok: balon başın altına (çenenin altından), kuyruk yukarı başı gösterir
            {
                var ekA = kam.WorldToScreenPoint(hedef.position - Vector3.up * 0.1f);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(tuval, ekA, null, out var cene);
                if (cene.y - aralik >= altSinir) { alta = true; bas = cene; yer = new Vector2(cene.x, cene.y - aralik); }
            }
            yer.x = Mathf.Clamp(yer.x, r.xMin + b.x + 20f, r.xMax - b.x - 20f);
            yer.y = Mathf.Clamp(yer.y, altSinir, ustSinir);
            rozet.anchoredPosition = yer;
            if (kuyruk != null)
            {
                float kx = Mathf.Clamp(bas.x - yer.x, -b.x + KuyrukKenar, b.x - KuyrukKenar);
                kuyruk.anchoredPosition = new Vector2(kx, alta ? b.y - KuyrukIc : -b.y + KuyrukIc);
            }
        }
    }
}
