using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Bu kökü ortak 1080 genişlikli ölçüye getirir (<see cref="ArayuzOlcu"/>): içindeki ögeler, tuvalin eşlemesi ne olursa olsun
    /// (Mekanik.Katman match 0.5), ana menü ve haritayla aynı piksel boyda görünür. Kök üst kenara yaslanır ve üstünün tamamını
    /// kaplar (yerel birimde genişlik ≈ 1080). Her kare çalışmaz: yalnız boyut değişince (döndürme, güvenli alan) yeniden kurulur.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class GenislikOlcegi : MonoBehaviour
    {
        bool kuruluyor;

        void OnEnable() => Uygula();
        void OnRectTransformDimensionsChange() => Uygula();

        /// Ölçeği ve boyu üstün o anki boyuna göre yeniden kurar.
        public void Uygula()
        {
            if (kuruluyor) return;
            var rt = (RectTransform)transform; var ust = rt.parent as RectTransform;
            var tuval = GetComponentInParent<Canvas>(); if (ust == null || tuval == null) return;
            var s = ust.rect.size; if (s.x < 1f || s.y < 1f) return;
            float k = ArayuzOlcu.Carpan((RectTransform)tuval.rootCanvas.transform);
            kuruluyor = true;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.pivot = new Vector2(0.5f, 1f);
            rt.localScale = new Vector3(k, k, 1f);
            rt.sizeDelta = s / k - s; rt.anchoredPosition = Vector2.zero; // yerel boy = üst boy / k
            kuruluyor = false;
        }
    }
}
