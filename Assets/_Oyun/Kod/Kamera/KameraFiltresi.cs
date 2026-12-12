using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ev kamerası görüntüsünün süsleri (keçe gözetleyici): keçe köşeler, yanıp sönen ● KAYIT, saat, kamera adı rozeti, tarama çizgisi, sıcak ton ve geçişlerde kısa parazit.
    /// Saat dakikada bir, parazit yalnız oynarken güncellenir.
    /// </summary>
    public class KameraFiltresi : MonoBehaviour
    {
        public Graphic kayitNoktasi;
        public TMP_Text saat;
        public TMP_Text kameraAdi;
        public RawImage parazit;
        [Tooltip("Yatay tarama çizgileri (döşenir)")]
        public RawImage tarama;
        public float taramaAdim = 20f;

        float parazitSure, saatSayac;

        void OnEnable()
        {
            if (kayitNoktasi != null) Tween.Alpha(kayitNoktasi, 1f, 0.15f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo);
            SaatYaz();
            TaramaDose();
            if (parazit != null) parazit.gameObject.SetActive(false);
        }

        void OnDisable() { if (kayitNoktasi != null) Tween.StopAll(kayitNoktasi); }

        void TaramaDose()
        {
            if (tarama == null) return;
            var r = tarama.rectTransform.rect;
            tarama.uvRect = new Rect(0, 0, Mathf.Max(1, r.width / taramaAdim), Mathf.Max(1, r.height / taramaAdim));
        }

        void OnRectTransformDimensionsChange() { if (isActiveAndEnabled) TaramaDose(); }

        void SaatYaz() { if (saat != null) saat.text = System.DateTime.Now.ToString("HH:mm"); }

        public void AdAyarla(string ad) { if (kameraAdi != null) kameraAdi.text = ad; }

        /// Kısa sinyal paraziti (kamera değişimi, bölüm geçişi).
        public void Parazit(float sure = 0.35f)
        {
            if (parazit == null) return;
            parazitSure = sure; parazit.gameObject.SetActive(true);
        }

        void Update()
        {
            saatSayac -= Time.unscaledDeltaTime;
            if (saatSayac <= 0) { saatSayac = 30f; SaatYaz(); }
            if (parazitSure > 0f && parazit != null)
            {
                parazitSure -= Time.unscaledDeltaTime;
                parazit.uvRect = new Rect(Random.value, Random.value, 1.4f, 2.6f);
                var c = parazit.color; c.a = Mathf.Clamp01(parazitSure / 0.2f) * 0.85f; parazit.color = c;
                if (parazitSure <= 0f) parazit.gameObject.SetActive(false);
            }
        }
    }
}
