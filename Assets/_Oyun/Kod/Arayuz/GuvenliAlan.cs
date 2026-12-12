using UnityEngine;

namespace Yaramaz
{
    /// <summary>Bağlı RectTransform'u ekranın güvenli alanına (çentik, alt çubuk dışı) sığdırır.</summary>
    [ExecuteAlways, RequireComponent(typeof(RectTransform))]
    public class GuvenliAlan : MonoBehaviour
    {
        Rect son; Vector2Int sonBoyut;

        void OnEnable() { Uygula(true); }
        void Update() { Uygula(false); }

        void Uygula(bool zorla)
        {
            var g = Screen.safeArea; var b = new Vector2Int(Screen.width, Screen.height);
            if (!zorla && g == son && b == sonBoyut) return;
            son = g; sonBoyut = b;
            if (b.x <= 0 || b.y <= 0) return;
            var rt = (RectTransform)transform;
            rt.anchorMin = new Vector2(g.xMin / b.x, g.yMin / b.y);
            rt.anchorMax = new Vector2(g.xMax / b.x, g.yMax / b.y);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
