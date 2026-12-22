using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Sürükleme öğreticisi (ilk oturum, 2026-12-15, Seviye 1): bir parmak eşyaya basar, eşyanın gideceği yere sürükler, bırakır;
    /// döngü oyuncu ilk kez bir eşyayı tutana dek sürer. Üstünde kısa yazı ("Vazoyu rafa sürükle"). Ekran uzayında, dünyadaki iki
    /// noktayı her kare izler (kamera dönse de); yalnız görünürken çalışır, dokunmayı kesmez. Bellek ayırmaz.
    /// </summary>
    public class SurukleOgretici : MonoBehaviour
    {
        public RectTransform kok;
        public RectTransform el;
        public Image elResim;
        public RectTransform iz;
        public RectTransform balon;
        public TMP_Text yazi;

        Transform kaynak, hedef; float kaynakYuk, hedefYuk; Camera kam; RectTransform tuval; float t; bool acik;
        RectTransform hedefArayuz; // hedef bir arayüz düğmesi (iki oda öğreticisi: eşyayı KAM düğmesine sürükle, A3b)
        const float Dongu = 2.4f;

        void Awake() { tuval = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform; kok.gameObject.SetActive(false); }

        /// kaynak → hedef sürükleme el animasyonu ve yazı.
        public void Goster(Transform kaynakT, float kaynakYukseklik, Transform hedefT, float hedefYukseklik, string metin)
        {
            if (kaynakT == null || hedefT == null) return;
            kaynak = kaynakT; hedef = hedefT; kaynakYuk = kaynakYukseklik; hedefYuk = hedefYukseklik; kam = Camera.main; hedefArayuz = null;
            yazi.text = metin;
            acik = true; t = 0f;
            kok.gameObject.SetActive(true);
            Tween.StopAll(balon); balon.localScale = Vector3.zero;
            Tween.Scale(balon, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.2f, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.5f, 1.2f);
            Izle();
        }

        /// Dünyadaki eşyadan bir arayüz düğmesine sürükleme (iki oda öğreticisi).
        public void GosterArayuz(Transform kaynakT, float kaynakYukseklik, RectTransform dugme, string metin)
        {
            if (dugme == null) return;
            Goster(kaynakT, kaynakYukseklik, kaynakT, 0f, metin);
            hedefArayuz = dugme;
        }

        public bool Acik => acik;

        public void Gizle()
        {
            if (!acik) return;
            acik = false;
            Tween.StopAll(balon);
            Tween.Scale(balon, Vector3.zero, 0.18f, Ease.InBack, useUnscaledTime: true).OnComplete(this, a => { if (!a.acik) a.kok.gameObject.SetActive(false); });
            el.gameObject.SetActive(false); iz.gameObject.SetActive(false);
        }

        void LateUpdate()
        {
            if (!acik) return;
            if (kaynak == null || hedef == null) { Gizle(); return; }
            t += Time.unscaledDeltaTime;
            Izle();
        }

        bool Ekran(Vector3 dunya, out Vector2 yer)
        {
            yer = default;
            var e = kam.WorldToScreenPoint(dunya);
            if (e.z < 0f) return false;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(tuval, e, null, out yer);
        }

        /// Döngü: 0–0,35 el belirir ve basar; 0,35–1,45 sürükler; 1,45–1,75 bırakır (el kalkar); 1,75–2,4 söner, bekler.
        void Izle()
        {
            if (kam == null) kam = Camera.main;
            if (kam == null) return;
            Vector2 b = default;
            bool hedefVar = hedefArayuz != null ? hedefArayuz.gameObject.activeInHierarchy : Ekran(hedef.position + Vector3.up * hedefYuk, out b);
            if (hedefArayuz != null && hedefVar) b = tuval.InverseTransformPoint(hedefArayuz.TransformPoint(hedefArayuz.rect.center));
            if (!Ekran(kaynak.position + Vector3.up * kaynakYuk, out var a) || !hedefVar)
            { el.gameObject.SetActive(false); iz.gameObject.SetActive(false); return; }
            float f = t % Dongu;
            float bas = Mathf.Clamp01(f / 0.35f), yol = Mathf.Clamp01((f - 0.35f) / 1.1f), birak = Mathf.Clamp01((f - 1.45f) / 0.3f), son = Mathf.Clamp01((f - 1.75f) / 0.3f);
            float yumusak = yol * yol * (3f - 2f * yol);
            var p = Vector2.Lerp(a, b, yumusak);
            p.y += Mathf.Sin(yumusak * Mathf.PI) * 60f; // hafif yay
            el.gameObject.SetActive(true);
            // el: parmak ucu noktada (pivot üstte), basarken küçülür, bırakınca büyür
            el.anchoredPosition = p;
            float olcek = f < 0.35f ? Mathf.Lerp(1.15f, 0.92f, bas) : f < 1.45f ? 0.92f : Mathf.Lerp(0.92f, 1.12f, birak);
            el.localScale = Vector3.one * olcek;
            var c = elResim.color; c.a = f < 0.35f ? bas : 1f - son; elResim.color = c;
            // iz: kaynaktan elin ucuna uzanan kesikli çizgi (yalnız sürüklerken)
            bool izVar = f >= 0.35f && f < 1.75f;
            iz.gameObject.SetActive(izVar);
            if (izVar)
            {
                var d = p - a;
                iz.anchoredPosition = a; iz.sizeDelta = new Vector2(d.magnitude, iz.sizeDelta.y);
                iz.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            }
            // balon sürükleme yolunun ters yanında (hedef yukarıdaysa kaynağın altında; elin gövdesi de aşağı sarktığı için daha aşağıda),
            // ekran kenarından taşmaz
            var r = tuval.rect; var bb = balon.sizeDelta * 0.5f;
            var by = a + new Vector2(0f, b.y > a.y ? -(bb.y + 200f) : bb.y + 110f);
            by.x = Mathf.Clamp(by.x, r.xMin + bb.x + 24f, r.xMax - bb.x - 24f);
            by.y = Mathf.Clamp(by.y, r.yMin + bb.y + 220f, r.yMax - bb.y - 480f);
            balon.anchoredPosition = by;
        }
    }
}
