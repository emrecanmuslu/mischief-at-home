using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>RawImage resmi alanını boşluksuz kaplar (CSS "cover"): boyut değişince uvRect yeniden hesaplanır, resim
    /// kırpılır ama esnemez. odak: resmin hangi noktası ortada kalsın (0-1), yakin: 1'den büyükse içeri yakınlaşır.</summary>
    [RequireComponent(typeof(RawImage))]
    public class KapsaResim : MonoBehaviour
    {
        public Vector2 odak = new(0.5f, 0.5f);
        public float yakin = 1.2f;

        void OnEnable() => Uygula();
        void OnRectTransformDimensionsChange() { if (isActiveAndEnabled) Uygula(); }

        void Uygula()
        {
            var ri = GetComponent<RawImage>(); if (ri.texture == null) return;
            var r = ((RectTransform)transform).rect; if (r.width < 1f || r.height < 1f) return;
            float alan = r.width / r.height, resim = (float)ri.texture.width / ri.texture.height;
            float w = 1f / yakin, h = 1f / yakin;
            if (alan > resim) h = w * resim / alan; else w = h * alan / resim;
            float x = Mathf.Clamp(odak.x - w / 2f, 0f, 1f - w), y = Mathf.Clamp(odak.y - h / 2f, 0f, 1f - h);
            ri.uvRect = new Rect(x, y, w, h);
        }
    }
}
