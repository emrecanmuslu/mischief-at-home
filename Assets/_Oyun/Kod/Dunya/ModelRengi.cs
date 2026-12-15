using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Hazır modelin (Modeller/Esya/*.fbx) bir parçasının rengi: açılışta paylaşılan renk eşi malzemesine boyanır (Parca.Boya).
    /// Prefabda renk ancak böyle saklanır (MaterialPropertyBlock kaydedilmez). Update yok.
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(MeshRenderer))]
    public class ModelRengi : MonoBehaviour
    {
        public Color renk = Color.white;
        void OnEnable() => Parca.Boya(GetComponent<MeshRenderer>(), renk);
#if UNITY_EDITOR
        void OnValidate() { if (isActiveAndEnabled) Parca.Boya(GetComponent<MeshRenderer>(), renk); }
#endif
    }
}
