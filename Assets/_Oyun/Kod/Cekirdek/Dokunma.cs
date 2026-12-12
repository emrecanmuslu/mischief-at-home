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
    /// Dünyaya dokunma (fare ve parmak). Arayüz (UGUI) olayları EventSystem'den gelir; parmak arayüzdeyse dünyaya geçmez.
    /// Eşyaya dokununca eşya taşınır (ekran kenarında kamera o yöne döner); boş yere dokununca kamera çevrilir.
    /// </summary>
    public class Dokunma : MonoBehaviour
    {
        public Camera dunyaKamera;
        public LayerMask dunyaKatmani = ~0;
        [Tooltip("Varsa: boş yeri sürükleyince çevrilen ev kamerası")]
        public EvKamerasi evKamerasi;
        [Tooltip("Eşya taşırken kameranın dönmeye başladığı kenar payı (ekran oranı)")]
        public float kenarPayi = 0.12f;

        /// Geçiş animasyonlarında dokunmayı kapatır (arayüz düğmeleri de dinler).
        public static bool Kilitli;

        ISuruklenir suruklenen; bool cevriliyor; Vector2 sonYer;

        void Update()
        {
            var p = Pointer.current; if (p == null) return;
            Vector2 yer = p.position.ReadValue();
            if (p.press.wasPressedThisFrame && !Kilitli && !ArayuzUstunde() && dunyaKamera != null)
            {
                ISuruklenir s = null;
                if (Physics.Raycast(dunyaKamera.ScreenPointToRay(yer), out var h, 1000f, dunyaKatmani, QueryTriggerInteraction.Collide))
                    s = h.collider.GetComponentInParent<ISuruklenir>();
                if (s != null && s.Suruklenebilir) { suruklenen = s; s.Basla(yer); }
                else if (evKamerasi != null && evKamerasi.kontrol) { cevriliyor = true; evKamerasi.Ortala(); }
                sonYer = yer;
            }
            if (p.press.isPressed)
            {
                if (suruklenen != null)
                {
                    if (evKamerasi != null) evKamerasi.KenarIt(KenarYonu(yer));
                    suruklenen.Surukle(yer);
                }
                else if (cevriliyor) evKamerasi.Surukle(yer - sonYer);
                sonYer = yer;
            }
            if (p.press.wasReleasedThisFrame)
            {
                if (suruklenen != null) { var s = suruklenen; suruklenen = null; s.Birak(yer); }
                if (cevriliyor) { cevriliyor = false; evKamerasi.Birak(); }
            }
        }

        Vector2 KenarYonu(Vector2 yer)
        {
            float x = yer.x / Mathf.Max(1, Screen.width), y = yer.y / Mathf.Max(1, Screen.height);
            Vector2 v = Vector2.zero;
            if (x < kenarPayi) v.x = -(1f - x / kenarPayi); else if (x > 1f - kenarPayi) v.x = 1f - (1f - x) / kenarPayi;
            float ust = kenarPayi * 0.7f;
            if (y > 1f - ust) v.y = 1f - (1f - y) / ust; else if (y < ust) v.y = -(1f - y / ust);
            return v;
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
