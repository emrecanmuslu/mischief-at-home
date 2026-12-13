using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Profil döndürülerek üretilen nesne (vazo, saksı, bardak). Mesh sahneye kaydedilmez; açılışta yeniden üretilir.
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class Canak3B : MonoBehaviour
    {
        [Tooltip("x = yarıçap, y = yükseklik; alttan üste")]
        public Vector2[] profil = { new(0, 0), new(0.2f, 0), new(0.2f, 0.5f) };
        public int dilim = 28;
        public Color renk = new(0.30f, 0.56f, 0.88f);
        public bool golgeVer = true;

        int imza;

        void OnEnable() { Kur(); }
#if UNITY_EDITOR
        void Update() { if (!Application.isPlaying && imza != Imza()) Kur(); }
#endif
        int Imza() { int h = System.HashCode.Combine(dilim, renk, golgeVer); foreach (var p in profil) h = System.HashCode.Combine(h, p); return h; }

        public void Kur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null || profil == null || profil.Length < 2) return;
            imza = Imza();
            GetComponent<MeshFilter>().sharedMesh = MeshUretici.Canak(profil, dilim);
            var mr = GetComponent<MeshRenderer>();
            mr.sharedMaterial = ay.plastik;
            mr.shadowCastingMode = golgeVer ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            Parca.Boya(mr, renk);
        }
    }
}
