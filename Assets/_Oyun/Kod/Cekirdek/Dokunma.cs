using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Yaramaz
{
    /// <summary>Dünyada parmakla sürüklenebilen eşya (vazo vb.).</summary>
    public interface ISuruklenir
    {
        bool Suruklenebilir { get; }
        void Basla(Vector2 ekran);
        void Surukle(Vector2 ekran);
        void Birak(Vector2 ekran);
    }

    /// <summary>
    /// Dünyadaki eşyalara dokunma (fare ve parmak). Arayüz (UGUI) olayları EventSystem'den gelir;
    /// parmak arayüzün üstündeyse dünyaya geçmez.
    /// </summary>
    public class Dokunma : MonoBehaviour
    {
        public Camera dunyaKamera;
        public LayerMask dunyaKatmani = ~0;

        /// Geçiş animasyonlarında dokunmayı kapatır (arayüz düğmeleri de dinler).
        public static bool Kilitli;

        ISuruklenir suruklenen;

        void Update()
        {
            var p = Pointer.current; if (p == null) return;
            Vector2 yer = p.position.ReadValue();
            if (p.press.wasPressedThisFrame && !Kilitli && !ArayuzUstunde() && dunyaKamera != null
                && Physics.Raycast(dunyaKamera.ScreenPointToRay(yer), out var h, 1000f, dunyaKatmani, QueryTriggerInteraction.Collide))
            {
                var s = h.collider.GetComponentInParent<ISuruklenir>();
                if (s != null && s.Suruklenebilir) { suruklenen = s; s.Basla(yer); }
            }
            if (suruklenen != null && p.press.isPressed) suruklenen.Surukle(yer);
            if (p.press.wasReleasedThisFrame && suruklenen != null) { var s = suruklenen; suruklenen = null; s.Birak(yer); }
        }

        static bool ArayuzUstunde()
        {
            var es = EventSystem.current; if (es == null) return false;
            if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
                return es.IsPointerOverGameObject(Touchscreen.current.primaryTouch.touchId.ReadValue());
            return es.IsPointerOverGameObject();
        }
    }
}
