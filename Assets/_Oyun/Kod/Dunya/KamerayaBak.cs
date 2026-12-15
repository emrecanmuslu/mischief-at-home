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
                transform.position = takip.position + Vector3.up * ofset.y + k.right * (ofset.x * yan);
            }
            transform.rotation = k.rotation;
        }

        /// İki yanın ekranda kaç eşyayı kapattığını sayar; az kapatan yan seçilir (eşitse yer değiştirmez, titremesin).
        float YanSec(Transform k)
        {
            Vector3 taban = takip.position + Vector3.up * ofset.y;
            int sag = Kapanan(taban + k.right * ofset.x, k), sol = Kapanan(taban - k.right * ofset.x, k);
            if (sag == sol) return hedefYan;
            return sag < sol ? 1f : -1f;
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
