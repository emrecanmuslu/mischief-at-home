using UnityEngine;
using UnityEngine.EventSystems;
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
        [Tooltip("Süs keçe: gövde hiç dokunuş yakalamaz (2026-12-21, ana menü flamaları); yeniden kurulumda da kapalı kalır")]
        public bool dokunmaz;

        // kurulu parçalar sahnede/prefabda kaydedilir (performans paketi 4, 2026-12-21): etkinleşince imza aynıysa yeniden kurulmaz
        [SerializeField, HideInInspector] Image govde, dikisIm, golgeIm;
        [SerializeField, HideInInspector] int imza; Vector2 sonBoyut;

        public Image Govde => govde;

        void OnEnable()
        {
            if (Application.isPlaying && govde != null && dikisIm != null && golgeIm != null && imza == Imza())
            { if (((RectTransform)transform).rect.size != sonBoyut) Uygula(); return; } // zaten kurulu: yalnız boyut değiştiyse uydur
            Kur();
        }
        void OnRectTransformDimensionsChange() { if (isActiveAndEnabled) Uygula(); }
#if UNITY_EDITOR
        void Update() { if (!Application.isPlaying && imza != Imza()) Kur(); }
#endif
        // kalıcı imza: System.HashCode her açılışta başka tohum kullanır, kaydedilen imza tutmazdı
        int Imza()
        {
            unchecked
            {
                int h = 17;
                h = h * 31 + System.BitConverter.SingleToInt32Bits(renk.r); h = h * 31 + System.BitConverter.SingleToInt32Bits(renk.g);
                h = h * 31 + System.BitConverter.SingleToInt32Bits(renk.b); h = h * 31 + System.BitConverter.SingleToInt32Bits(renk.a);
                h = h * 31 + System.BitConverter.SingleToInt32Bits(yaricap); h = h * 31 + System.BitConverter.SingleToInt32Bits(golgeKayma);
                return h * 31 + (dikis ? 1 : 0) + (golge ? 2 : 0);
            }
        }

        public void Kur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null) return;
            imza = Imza();
            golgeIm = Parca(transform, "Golge", ay.golgeSprite, Image.Type.Sliced, 0);
            govde = Parca(transform, "Govde", ay.keceSprite, Image.Type.Tiled, 1);
            dikisIm = Parca(transform, "Dikis", ay.dikisSprite, Image.Type.Tiled, 2);
            govde.raycastTarget = DokunmaGerek();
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

        /// Gövde dokunuş yakalasın mı (performans paketi 4): kaydırılan listenin içindeki süs keçeler (yol noktası, yama, madalyon)
        /// yakalamaz — kaydırma alanının kendi zemini sürüklemeyi alır; kendisinde ya da listeye kadar üstünde dokunuş alan bileşen
        /// (KeceDugme, Button…) olan keçe yakalar. Liste dışında eski davranış: her keçe dokunuşu tutar (arkadaki dünyaya geçmez).
        public void DokunmaYenile() { if (govde != null) govde.raycastTarget = DokunmaGerek(); }

        bool DokunmaGerek()
        {
            if (dokunmaz) return false;
            var sr = GetComponentInParent<ScrollRect>(true);
            if (sr == null || sr.transform == transform) return true;
            for (var t = transform; t != null && t != sr.transform; t = t.parent)
            {
                t.GetComponents(tampon);
                foreach (var c in tampon) if (c is IEventSystemHandler) { tampon.Clear(); return true; }
            }
            tampon.Clear();
            return false;
        }
        static readonly System.Collections.Generic.List<MonoBehaviour> tampon = new();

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
