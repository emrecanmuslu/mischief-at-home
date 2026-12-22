using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Dış kapının önündeki hedef noktası ("disKapi"; kaçış, misafir, kedi yolu). Mobil test 3: kapı içeri (odaya) açıldığından çocuk
    /// kapının tam önünde dursaydı kanat açılırken içinden geçerdi; bu yüzden durak kanadın kendi yaklaşma noktasıdır (kol tarafında,
    /// kanadın süpürdüğü yayın dışında, kola uzanabileceği yerde). Kanat yoksa eski davranış. Update yok.
    /// </summary>
    public class KapiNoktasi : Etkilesimli
    {
        public KapiKanadi kanat;

        public override Vector3 Yaklasma(Vector3 kimden, float mesafe) =>
            kanat != null && kanat.isActiveAndEnabled ? kanat.Yaklasma(kimden, mesafe) : base.Yaklasma(kimden, mesafe);
    }
}
