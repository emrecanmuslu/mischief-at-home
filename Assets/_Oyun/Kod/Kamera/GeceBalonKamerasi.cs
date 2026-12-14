using UnityEngine;

namespace Yaramaz
{
    /// Gece balon kamerası ana kameranın görüş açısını izler (yakınlaştırma); yalnız gece görüşü açıkken etkin.
    public class GeceBalonKamerasi : MonoBehaviour
    {
        public Camera ana; Camera kam;
        void Awake() { kam = GetComponent<Camera>(); }
        void LateUpdate()
        {
            if (ana == null) return;
            kam.fieldOfView = ana.fieldOfView; kam.nearClipPlane = ana.nearClipPlane; kam.farClipPlane = ana.farClipPlane;
        }
    }
}
