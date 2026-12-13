using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Dikişli keçe yama: altta yumuşak gölge, dokulu keçe gövde, kenardan içeride beyaz kesik dikiş.
    /// Renk ve köşe yarıçapı verilir; boyut RectTransform'dan gelir. İçerik (yazı, simge) bu nesnenin altına,
    /// "Golge/Govde/Dikis" parçalarından sonra eklenir.
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(RectTransform))]
    public class Kece : MonoBehaviour
    {
        const float DokuKose = 96f; // Kece.png içindeki köşe yarıçapı (piksel)
        const float DokuKenar = 104f;

        public Color renk = new(0.85f, 0.44f, 0.31f);
        [Tooltip("Köşe yarıçapı (arayüz birimi). Çok büyükse hap/daire olur.")]
        public float yaricap = 40f;
        public bool dikis = true;
        public bool golge = true;
        [Tooltip("Gölgenin aşağı kayması")]
        public float golgeKayma = 12f;

        Image govde, dikisIm, golgeIm;
        int imza; Vector2 sonBoyut;

        public Image Govde => govde;

        void OnEnable() { Kur(); }
        void OnRectTransformDimensionsChange() { if (isActiveAndEnabled) Uygula(); }
#if UNITY_EDITOR
        void Update() { if (!Application.isPlaying && imza != Imza()) Kur(); }
#endif
        int Imza() => System.HashCode.Combine(renk, yaricap, dikis, golge, golgeKayma);

        public void Kur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null) return;
            imza = Imza();
            golgeIm = Parca(transform, "Golge", ay.golgeSprite, Image.Type.Sliced, 0);
            govde = Parca(transform, "Govde", ay.keceSprite, Image.Type.Tiled, 1);
            dikisIm = Parca(transform, "Dikis", ay.dikisSprite, Image.Type.Tiled, 2);
            govde.raycastTarget = true;
            Uygula();
        }

        void Uygula()
        {
            if (govde == null) return;
            var rt = (RectTransform)transform;
            Vector2 b = rt.rect.size;
            float r = Mathf.Clamp(yaricap, 4f, Mathf.Min(b.x, b.y) / 2f * DokuKose / DokuKenar);
            float carpan = DokuKose / r;
            govde.color = renk; govde.pixelsPerUnitMultiplier = carpan;
            dikisIm.gameObject.SetActive(dikis); dikisIm.pixelsPerUnitMultiplier = carpan;
            dikisIm.color = new Color(1, 1, 1, 0.9f);
            golgeIm.gameObject.SetActive(golge);
            golgeIm.color = new Color(0.27f, 0.16f, 0.08f, 0.42f);
            golgeIm.pixelsPerUnitMultiplier = 52f / Mathf.Max(4f, r); // Golge.png köşesi ~52
            var g = golgeIm.rectTransform; g.offsetMin = new Vector2(-14, -14 - golgeKayma); g.offsetMax = new Vector2(14, 14 - golgeKayma);
            sonBoyut = b;
        }

        public void RenkAyarla(Color c) { renk = c; imza = Imza(); if (govde != null) govde.color = c; }

        static Image Parca(Transform ust, string ad, Sprite s, Image.Type tur, int sira)
        {
            var t = ust.Find(ad) as RectTransform;
            if (t == null)
            {
                t = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<RectTransform>();
                t.SetParent(ust, false); t.gameObject.layer = ust.gameObject.layer;
            }
            t.SetSiblingIndex(sira);
            t.anchorMin = Vector2.zero; t.anchorMax = Vector2.one; t.offsetMin = t.offsetMax = Vector2.zero;
            var im = t.GetComponent<Image>();
            im.sprite = s; im.type = tur; im.fillCenter = true; im.raycastTarget = false;
            return im;
        }
    }
}
