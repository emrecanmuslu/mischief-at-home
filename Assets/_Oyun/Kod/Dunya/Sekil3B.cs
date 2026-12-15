using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kodla üretilen eğri parça: halka/yay (makas sapı, kova kulpu, baloncuk halkası, yün sarımı) ya da küre dilimi (plaj topu paneli).
    /// Mesh sahneye kaydedilmez; açılışta yeniden üretilir (Canak3B gibi).
    /// </summary>
    [ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class Sekil3B : MonoBehaviour
    {
        public enum Tur { Halka, KureDilim }
        public Tur tur = Tur.Halka;
        [Tooltip("Halka: halka yarıçapı. Küre dilimi: küre yarıçapı.")] public float R = 0.05f;
        [Tooltip("Halka: boru yarıçapı.")] public float r = 0.006f;
        [Tooltip("Halka: yay derecesi (360 tam). Küre dilimi: dilim başlangıç derecesi.")] public float a0 = 360f;
        [Tooltip("Küre dilimi: bitiş derecesi.")] public float a1 = 60f;
        public Color renk = Color.white;
        public bool golgeVer = true;

        int imza;
        void OnEnable() { Kur(); }
#if UNITY_EDITOR
        void Update() { if (!Application.isPlaying && imza != Imza()) Kur(); }
#endif
        int Imza() => System.HashCode.Combine(tur, R, r, a0, a1, renk, golgeVer);

        public void Kur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null) return;
            imza = Imza();
            GetComponent<MeshFilter>().sharedMesh = tur == Tur.Halka ? MeshUretici.Halka(R, r, a0) : MeshUretici.KureDilim(R, a0, a1);
            var mr = GetComponent<MeshRenderer>();
            mr.sharedMaterial = ay.plastik;
            mr.shadowCastingMode = golgeVer ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
            Parca.Boya(mr, renk);
        }
    }
}
