using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Bölümler ekranının alt rafı (tur10 · C "Alt rafta dünya kartları", kullanıcı seçimi 2026-12-21): her dünya bir keçe kart,
    /// yatay ve mıknatıslı (snap) dizilir; ortadaki seçili, yanlardakiler küçülüp kenardan görünür. Sürükleme yalnız rafın
    /// üstünde algılanır (bölüm yolu ayrı kaydırma alanında, yalnız dikey: çakışmaz). Kart oturunca Oturdu(w) olayı gelir.
    /// Update yok: kartların boyu/saydamlığı yalnız sürüklerken ve oturma tween'i sürerken güncellenir.
    /// </summary>
    public class HaritaRafi : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Serializable]
        public class Kart
        {
            public RectTransform kok;          // ölçeklenen dış kap (KeceDugme'nin bas/bırak ölçeği iç gövdede kalır)
            public Kece govde;
            public KeceDugme dugme;
            public CanvasGroup grup;
            public TMP_Text ust, ad, yildizYazi, bolumYazi, durumYazi;
            public GameObject ilerleme;        // yıldız + çubuk + bölüm satırı
            public RectTransform cubukDolu;
            public RectTransform kilit, tamam, parilti;
            public KeceDugme git;
        }

        public RectTransform ray;
        public Kart[] kartlar;
        [Tooltip("Kartlar arası adım (arayüz birimi)")] public float adim = 600f;
        [Range(0.5f, 1f)] public float yanOlcek = 0.86f;
        public RectTransform[] noktalar;

        /// Kart mıknatısla yerine oturdu (dokunuşla ya da sürüklemeyle).
        public event Action<int> Oturdu;
        /// Karta dokunuldu (kart sırası).
        public event Action<int> Dokunuldu;

        public int Secili { get; private set; }
        /// Sürüklemeyi geçici kapatır (dünya bitti anı).
        [NonSerialized] public bool kilitli;

        Tween kayma; float suruklemeBas; bool surukluyor;

        void Awake()
        {
            for (int i = 0; i < kartlar.Length; i++) { int no = i; kartlar[i].dugme.tiklandi.AddListener(() => Dokunuldu?.Invoke(no)); }
        }

        void OnDisable() { kayma.Stop(); noktaTw.Stop(); surukluyor = false; Yerlestir(-Secili * adim); }

        /// Rafı karta götürür. anim=false ise anında; bildir=true ise oturunca Oturdu çağrılır.
        public void Git(int i, bool anim, bool bildir)
        {
            i = Mathf.Clamp(i, 0, kartlar.Length - 1);
            bool degisti = i != Secili; Secili = i;
            kayma.Stop();
            NoktalariAyarla(anim);
            float hedef = -i * adim;
            if (!anim || !isActiveAndEnabled) { Yerlestir(hedef); if (bildir && degisti) Oturdu?.Invoke(i); return; }
            kayma = Tween.Custom(this, ray.anchoredPosition.x, hedef, 0.34f, (r, x) => r.Yerlestir(x), Ease.OutCubic, useUnscaledTime: true);
            if (bildir && degisti) Oturdu?.Invoke(i); // yol geçişi kartla aynı anda başlar
        }

        /// Rayın konumu + kartların uzaklığa göre boyu/saydamlığı.
        void Yerlestir(float x)
        {
            if (ray == null) return;
            ray.anchoredPosition = new Vector2(x, ray.anchoredPosition.y);
            for (int i = 0; i < kartlar.Length; i++)
            {
                float u = Mathf.Clamp01(Mathf.Abs(i * adim + x) / adim);
                kartlar[i].kok.localScale = Vector3.one * Mathf.Lerp(1f, yanOlcek, u);
                if (kartlar[i].grup != null) kartlar[i].grup.alpha = Mathf.Lerp(1f, 0.9f, u);
            }
        }

        /// Sayfa noktaları: seçili olan uzun krem hap, öbürleri küçük soluk nokta; ortalı dizilir.
        void NoktalariAyarla(bool anim)
        {
            if (noktalar == null || noktalar.Length == 0) return;
            var ay = ArayuzAyarlari.Ornek;
            if (noktaBas == null || noktaBas.Length != noktalar.Length) { noktaBas = new float[noktalar.Length]; for (int i = 0; i < noktalar.Length; i++) noktaBas[i] = noktalar[i].sizeDelta.x; }
            for (int i = 0; i < noktalar.Length; i++)
            {
                var k = noktalar[i].GetComponent<Kece>();
                if (k != null) k.RenkAyarla(i == Secili ? ay.krem : new Color(1f, 1f, 1f, 0.45f));
                noktaBas[i] = noktalar[i].sizeDelta.x;
            }
            noktaTw.Stop();
            if (anim && isActiveAndEnabled) noktaTw = Tween.Custom(this, 0f, 1f, 0.25f, (r, t) => r.NoktaDiz(t), Ease.OutQuad, useUnscaledTime: true);
            else NoktaDiz(1f);
        }

        float[] noktaBas; Tween noktaTw;
        const float NoktaKisa = 24f, NoktaUzun = 64f, NoktaAra = 14f;

        void NoktaDiz(float t)
        {
            float top = 0f;
            for (int i = 0; i < noktalar.Length; i++) top += Mathf.Lerp(noktaBas[i], i == Secili ? NoktaUzun : NoktaKisa, t);
            top += NoktaAra * (noktalar.Length - 1);
            float x = -top / 2f;
            for (int i = 0; i < noktalar.Length; i++)
            {
                float g = Mathf.Lerp(noktaBas[i], i == Secili ? NoktaUzun : NoktaKisa, t);
                noktalar[i].sizeDelta = new Vector2(g, NoktaKisa);
                noktalar[i].anchoredPosition = new Vector2(x + g / 2f, noktalar[i].anchoredPosition.y);
                x += g + NoktaAra;
            }
        }

        public void OnBeginDrag(PointerEventData e)
        {
            if (kilitli || Dokunma.Kilitli) { surukluyor = false; return; }
            // yalnız yatay sürükleme (dikey çekiş rafta bir şey yapmaz)
            surukluyor = Mathf.Abs(e.delta.x) >= Mathf.Abs(e.delta.y) * 0.8f;
            if (!surukluyor) return;
            kayma.Stop(); suruklemeBas = ray.anchoredPosition.x;
        }

        public void OnDrag(PointerEventData e)
        {
            if (!surukluyor) return;
            float olcek = OlcekAl();
            float x = ray.anchoredPosition.x + e.delta.x / olcek;
            float min = -(kartlar.Length - 1) * adim, max = 0f;
            if (x > max) x = max + (x - max) * 0.35f; else if (x < min) x = min + (x - min) * 0.35f; // uçlarda yaylı direnç
            Yerlestir(x);
        }

        public void OnEndDrag(PointerEventData e)
        {
            if (!surukluyor) return;
            surukluyor = false;
            float x = ray.anchoredPosition.x, fark = x - suruklemeBas;
            int i = Mathf.RoundToInt(-x / adim);
            // kısa ama kararlı fiske de bir kart ilerletir
            if (i == Secili && Mathf.Abs(fark) > 70f) i = Secili + (fark < 0f ? 1 : -1);
            i = Mathf.Clamp(i, 0, kartlar.Length - 1);
            if (i == Secili) Ses.Cal(Ses.Tur.Tik, 0.5f, 0.9f); // yerine geri oturdu
            Git(i, true, true);
        }

        float OlcekAl()
        {
            var c = GetComponentInParent<Canvas>();
            return c != null ? c.rootCanvas.scaleFactor : 1f;
        }

        /// Kilitli karta dokununca: kart sallanır (eski uyarı balonunun yerine).
        public void Salla(int i)
        {
            if (i < 0 || i >= kartlar.Length) return;
            var t = kartlar[i].govde.transform;
            Tween.StopAll(t); t.localEulerAngles = Vector3.zero;
            Tween.PunchLocalRotation(t, new Vector3(0, 0, 9), 0.45f, 9, useUnscaledTime: true);
        }
    }
}
