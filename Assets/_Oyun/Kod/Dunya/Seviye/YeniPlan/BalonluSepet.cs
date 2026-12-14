using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Seviye 3 (Uçan Şeker Sepeti): helyum balonlu şeker sepeti, kurdeleyle masa ayağına bağlı. Kurdele kesilince ("kesildi")
    /// kurdele düşer, balonlar sepeti sallanarak tavana süzer; sepet orada asılı kalır (çocuk aşağıda zıplar).
    /// Balonlar hafifçe salınır (tek döngü tween; Update yok).
    /// </summary>
    public class BalonluSepet : MonoBehaviour, IMekanikSonucu
    {
        public Transform balonlar, kurdele;
        public float tavan = 2.35f;
        bool uctu;

        void Start()
        {
            if (balonlar != null) Tween.LocalRotation(balonlar, Quaternion.Euler(0, 0, 4f), 1.6f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        public void MekanikBitti(string olay)
        {
            if (uctu || olay != "kesildi") return;
            uctu = true;
            if (kurdele != null)
            {
                kurdele.SetParent(null, true);
                Tween.Scale(kurdele, new Vector3(kurdele.localScale.x, 0.02f, kurdele.localScale.z), 0.5f, Ease.InQuad);
                Tween.Delay(kurdele.gameObject, 0.6f, k => k.SetActive(false));
            }
            Ses.Cal3B(Ses.Tur.Isilti, transform.position, 0.9f, 1.2f);
            var hedef = new Vector3(transform.position.x, tavan, transform.position.z);
            Sequence.Create()
                .Chain(Tween.Position(transform, hedef, 2.6f, Ease.OutSine))
                .Group(Tween.Rotation(transform, Quaternion.Euler(0, transform.eulerAngles.y + 40f, 6f), 2.6f, Ease.InOutSine));
            foreach (var rb in GetComponentsInChildren<Rigidbody>()) rb.isKinematic = true;
        }
    }
}
