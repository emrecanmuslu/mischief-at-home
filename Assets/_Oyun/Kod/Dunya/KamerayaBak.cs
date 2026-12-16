using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kameraya dönen nesne (düşünce balonu, etiket). Yalnız görünürken çalışır.
    /// Takip edilen varsa onun üstünde, kameraya göre sabit bir yanda durur (sahibi dönse de kaymaz).
    /// kacin: balon ekranda bir eşyayı (yastık altındaki anahtar gibi) kapatacaksa öbür yana geçer (2026-12-15, Seviye 2).
    /// </summary>
    public class KamerayaBak : MonoBehaviour
    {
        public Camera kamera;
        public Transform takip;
        [Tooltip("x: kameranın sağına, y: yukarı (metre)")]
        public Vector2 ofset = new(0.45f, 2.2f);
        [Tooltip("Ekranda eşya kapatmamak için sağ/sol yanı kendisi seçer")]
        public bool kacin;
        [Tooltip("Kaçınmada balonun ekrandaki yarıçapı (metre, dünyada)")]
        public float yaricap = 0.3f;

        float yan = 1f, hedefYan = 1f, sonrakiBakis;

        void Awake() { if (kamera == null) kamera = Camera.main; }

        void OnEnable() { sonrakiBakis = 0f; }

        void LateUpdate()
        {
            if (kamera == null) return;
            var k = kamera.transform;
            if (takip != null)
            {
                if (kacin)
                {
                    if (Time.unscaledTime >= sonrakiBakis) { sonrakiBakis = Time.unscaledTime + 0.3f; hedefYan = YanSec(k); }
                    yan = Mathf.MoveTowards(yan, hedefYan, Time.unscaledDeltaTime * 5f);
                }
                var yer = takip.position + Vector3.up * ofset.y + k.right * (ofset.x * yan);
                // çocuk kameranın dibindeyken balon kadraj dışına/kenarına kaçmasın (2026-12-16, Seviye 8): ekranın içine çekilir
                Vector3 v = kamera.WorldToViewportPoint(yer);
                if (v.z > kamera.nearClipPlane)
                {
                    float x = Mathf.Clamp(v.x, 0.14f, 0.86f), y = Mathf.Clamp(v.y, 0.12f, 0.84f);
                    if (x != v.x || y != v.y) yer = kamera.ViewportToWorldPoint(new Vector3(x, y, v.z));
                }
                transform.position = yer;
            }
            transform.rotation = k.rotation;
        }

        /// İki yanın ekranda kaç eşyayı kapattığını sayar; az kapatan yan seçilir (eşitse yer değiştirmez, titremesin).
        float YanSec(Transform k)
        {
            Vector3 taban = takip.position + Vector3.up * ofset.y;
            // kadraj dışına düşen yan seçilmez
            bool sagIc = Icerde(taban + k.right * ofset.x), solIc = Icerde(taban - k.right * ofset.x);
            if (sagIc != solIc) return sagIc ? 1f : -1f;
            int sag = Kapanan(taban + k.right * ofset.x, k), sol = Kapanan(taban - k.right * ofset.x, k);
            if (sag == sol) return hedefYan;
            return sag < sol ? 1f : -1f;
        }

        bool Icerde(Vector3 p)
        {
            Vector3 v = kamera.WorldToViewportPoint(p);
            return v.z > 0f && v.x > 0.1f && v.x < 0.9f && v.y < 0.9f;
        }

        int Kapanan(Vector3 merkez, Transform k)
        {
            Vector3 m = kamera.WorldToScreenPoint(merkez), kenar = kamera.WorldToScreenPoint(merkez + k.right * yaricap);
            if (m.z <= 0f) return 0;
            float r = Vector2.Distance(m, kenar); int n = 0;
            foreach (var e in Etkilesimli.Tumu)
            {
                if (e == null || e.transform.IsChildOf(takip)) continue;
                Vector3 p = kamera.WorldToScreenPoint(e.transform.position);
                if (p.z <= 0f) continue;
                if (Vector2.Distance(p, m) < r) n++;
            }
            return n;
        }
    }
}
