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

    /// <summary>Dünyada dokunulan eşya (aç/kapa vb.).</summary>
    public interface IDokunulur { void Dokun(); }

    /// <summary>
    /// Dünyaya dokunma (fare ve parmak). Arayüz (UGUI) olayları EventSystem'den gelir; parmak arayüzdeyse dünyaya geçmez.
    /// Eşyaya dokununca eşya taşınır (ekran kenarında kamera o yöne döner); dokunulan eşyaya kısa dokunuş onu çalıştırır;
    /// boş yere dokununca kamera çevrilir.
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

        ISuruklenir suruklenen; IDokunulur dokunulacak; bool cevriliyor, kistirma; Vector2 sonYer, basYer; float kistirmaUzaklik;
        const float DokunusPayi = 24f; // piksel: bundan az kayan basış dokunuş sayılır

        void Update()
        {
            var p = Pointer.current; if (p == null) return;
            if (Yakinlastirma()) return;
            Vector2 yer = p.position.ReadValue();
            if (p.press.wasPressedThisFrame && !Kilitli && !ArayuzUstunde() && dunyaKamera != null)
            {
                ISuruklenir s = null; dokunulacak = null;
                if (Physics.Raycast(dunyaKamera.ScreenPointToRay(yer), out var h, 1000f, dunyaKatmani, QueryTriggerInteraction.Collide))
                {
                    s = h.collider.GetComponentInParent<ISuruklenir>();
                    dokunulacak = h.collider.GetComponentInParent<IDokunulur>();
                }
                // parmak mıknatısı: ışın sürüklenebilir eşya bulamadıysa parmağa yakın en yakın eşya seçilir
                // (uzak kameradan küçük eşyalar - priz kapağı, fare - birkaç piksel görünür; telefonda parmakla tutulabilsin)
                if ((s == null || !s.Suruklenebilir) && (dokunulacak == null || dokunulacak is DokunEsya { Bitti: true })) { var y = EnYakinEsya(yer); if (y != null) { s = y; dokunulacak = null; } }
                if (s != null && s.Suruklenebilir)
                {
                    // aynı eşya dokunulabiliyorsa (kumanda: tutup taşınır, kısa dokunuşta kullanılır) dokunuş da beklenir
                    bool ayni = dokunulacak is Component dk && s is Component sk && dk.gameObject == sk.gameObject;
                    suruklenen = s; if (!ayni) dokunulacak = null; s.Basla(yer);
                }
                else if (evKamerasi != null && evKamerasi.kontrol) { cevriliyor = true; evKamerasi.Ortala(); }
                sonYer = basYer = yer;
            }
            if (p.press.isPressed)
            {
                if (suruklenen != null)
                {
                    if (evKamerasi != null) evKamerasi.KenarIt(KenarYonu(yer));
                    suruklenen.Surukle(yer + ParmakPayi());
                }
                else if (cevriliyor) evKamerasi.Surukle(yer - sonYer);
                sonYer = yer;
            }
            if (p.press.wasReleasedThisFrame)
            {
                if (suruklenen != null) { var s = suruklenen; suruklenen = null; s.Birak(yer); }
                if (cevriliyor) { cevriliyor = false; evKamerasi.Birak(); }
                if (dokunulacak != null && !Kilitli && (yer - basYer).magnitude < DokunusPayi) dokunulacak.Dokun();
                dokunulacak = null;
            }
        }

        /// Yakınlaştırma: fare tekerleği (bir çentik %10) ya da iki parmak kıstırma. İki parmak varken
        /// kamera çevirme/eşya seçimi durur; parmaklar kalkana dek tek parmak çevirmeye dönmez (sıçrama olmasın).
        bool Yakinlastirma()
        {
            if (evKamerasi == null || !evKamerasi.kontrol || Kilitli) { kistirma = false; return false; }
            var fare = Mouse.current;
            if (fare != null && suruklenen == null)
            {
                float t = fare.scroll.ReadValue().y;
                if (Mathf.Abs(t) > 0.01f && !ArayuzUstunde()) evKamerasi.Yakinlas(t > 0 ? 1.1f : 1f / 1.1f);
            }
            var ts = Touchscreen.current; if (ts == null) return false;
            int n = 0; Vector2 a = default, b = default;
            foreach (var d in ts.touches)
            {
                if (!d.press.isPressed) continue;
                if (n == 0) a = d.position.ReadValue(); else if (n == 1) b = d.position.ReadValue();
                n++;
            }
            if (n >= 2 && suruklenen == null)
            {
                float u = (a - b).magnitude;
                if (!kistirma) { kistirma = true; cevriliyor = false; dokunulacak = null; evKamerasi.Birak(); }
                else if (kistirmaUzaklik > 1f) evKamerasi.Yakinlas(u / kistirmaUzaklik);
                kistirmaUzaklik = u;
                return true;
            }
            if (kistirma) { if (n == 0) kistirma = false; return true; }
            return false;
        }

        /// Dokunmatikte tutulan eşya parmağın ~12 mm üstünde taşınır: parmak eşyayı kapatmasın (2026-12-13).
        /// Konacağı yeri gösteren gölge eşyanın altında kalır. Fareyle oynarken pay yok.
        static Vector2 ParmakPayi()
        {
            if (!(Pointer.current is Touchscreen)) return Vector2.zero;
            float dpi = Screen.dpi > 1f ? Screen.dpi : 160f;
            return new Vector2(0f, Mathf.Max(dpi * 0.48f, Screen.height * 0.035f));
        }

        /// Parmağın ~9 mm çevresindeki en yakın sürüklenebilir eşya (ekran uzaklığıyla); yoksa null.
        SurukleEsya EnYakinEsya(Vector2 yer)
        {
            float dpi = Screen.dpi > 1f ? Screen.dpi : 160f;
            float yaricap = Mathf.Max(dpi * 0.35f, Screen.height * 0.025f), enIyi = yaricap * yaricap;
            SurukleEsya sec = null;
            foreach (var e in SurukleEsya.Etkinler)
            {
                if (e == null || !e.Suruklenebilir) continue;
                var ek = dunyaKamera.WorldToScreenPoint(e.TutmaNoktasi);
                if (ek.z <= 0f) continue;
                float d = ((Vector2)ek - yer).sqrMagnitude;
                if (d < enIyi) { enIyi = d; sec = e; }
            }
            return sec;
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
