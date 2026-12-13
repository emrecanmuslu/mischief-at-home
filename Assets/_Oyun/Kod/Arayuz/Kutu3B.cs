using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yuvarlak köşeli 3B kutu (panel, tabela, tepsi, oda parçası). Mesh kodla üretilir, sahneye kaydedilmez;
    /// açılışta kendini yeniden kurar. Malzeme türü + renk seçilir.
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class Kutu3B : MonoBehaviour
    {
        public enum Malzeme { Plastik, Ahsap, Duz, Ozel }
        public Vector3 boyut = new(100, 100, 100);
        [Tooltip("Köşe yarıçapı (en kısa kenara oran)")]
        [Range(0f, 0.5f)] public float kose = 0.2f;
        public Malzeme malzeme = Malzeme.Plastik;
        public Material ozelMalzeme;
        public Color renk = Color.white;
        public bool golgeVer;
        public bool carpisma;

        int imza;

        void OnEnable() { Kur(); }
#if UNITY_EDITOR
        void Update() { if (!Application.isPlaying && imza != Imza()) Kur(); } // yalnız editörde (oyunda yüzlerce kutu her kare çağrılmasın)
#endif
        int Imza() => System.HashCode.Combine(boyut, kose, malzeme, ozelMalzeme, renk, golgeVer, carpisma);

        public void Kur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null) return;
            imza = Imza();
            var mf = GetComponent<MeshFilter>(); var mr = GetComponent<MeshRenderer>();
            float k = Mathf.Min(boyut.x, Mathf.Min(boyut.y, boyut.z)) * kose;
            mf.sharedMesh = MeshUretici.YuvarlakKutu(boyut, Mathf.Max(0.0001f, k), k > 0.0001f ? 4 : 1);
            mr.sharedMaterial = malzeme switch
            {
                Malzeme.Ahsap => ay.ahsap,
                Malzeme.Duz => ay.duzRenk,
                Malzeme.Ozel => ozelMalzeme,
                _ => ay.plastik
            };
            mr.shadowCastingMode = golgeVer ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = golgeVer;
            Parca.Boya(mr, renk);
            if (carpisma) { var c = Parca.Bilesen<BoxCollider>(transform); c.size = boyut; }
        }

        public void RenkAyarla(Color c) { renk = c; imza = Imza(); Parca.Boya(GetComponent<MeshRenderer>(), c); }

        /// Tween ile akan renk (her karede farklı): malzeme üretmeden boyar.
        public void RenkCanli(Color c) { Parca.CanliBoya(GetComponent<MeshRenderer>(), c); }
    }
}
