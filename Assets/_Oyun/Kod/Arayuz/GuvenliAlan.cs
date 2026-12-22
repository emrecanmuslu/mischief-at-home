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
            var o = Performans.GuvenliOran(); // Düşük kademede küçültülmüş ekranda da doğru oran (2026-12-22)
            rt.anchorMin = new Vector2(o.xMin, o.yMin);
            rt.anchorMax = new Vector2(o.xMax, o.yMax);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
