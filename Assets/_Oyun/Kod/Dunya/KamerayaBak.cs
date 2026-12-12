using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kameraya dönen nesne (düşünce balonu, etiket). Yalnız görünürken çalışır.
    /// Takip edilen varsa onun üstünde, kameraya göre sabit bir yanda durur (sahibi dönse de kaymaz).
    /// </summary>
    public class KamerayaBak : MonoBehaviour
    {
        public Camera kamera;
        public Transform takip;
        [Tooltip("x: kameranın sağına, y: yukarı (metre)")]
        public Vector2 ofset = new(0.45f, 2.2f);

        void Awake() { if (kamera == null) kamera = Camera.main; }

        void LateUpdate()
        {
            if (kamera == null) return;
            var k = kamera.transform;
            if (takip != null) transform.position = takip.position + Vector3.up * ofset.y + k.right * ofset.x;
            transform.rotation = k.rotation;
        }
    }
}
