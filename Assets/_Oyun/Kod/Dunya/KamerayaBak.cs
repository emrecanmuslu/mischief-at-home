using UnityEngine;

namespace Yaramaz
{
    /// <summary>Kameraya dönen nesne (düşünce balonu, etiket). Yalnız görünürken çalışır.</summary>
    public class KamerayaBak : MonoBehaviour
    {
        public Camera kamera;
        void LateUpdate() { if (kamera != null) transform.rotation = kamera.transform.rotation; }
    }
}
