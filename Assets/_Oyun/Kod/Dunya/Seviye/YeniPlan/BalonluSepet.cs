using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Seviye 3 (Uçan Şeker Sepeti): helyum balonlu şeker sepeti, kurdeleyle masaya bağlı. Kurdele kesilince ("kesildi")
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
            KurdeleyiGer();
        }

        /// Seviye 42 (2026-12-27, kullanıcı: "makasla neyi kesiyordum da sepet uçmaya başlıyor?"): sepet masanın biraz üstünde
        /// balonlarla havada duruyorsa kurdele sepetin dibinden altındaki yüzeye (masa/zemin) gergin iner: sepeti tutan bağ görünür.
        /// Sepet bir yüzeyde oturuyorsa kurdele eski hâlinde kalır. Tek seferlik ışın (Start).
        void KurdeleyiGer()
        {
            if (kurdele == null || !kurdele.TryGetComponent<Renderer>(out var r)) return;
            Physics.SyncTransforms();
            var bas = transform.position + Vector3.up * 0.01f;
            float en = float.MaxValue;
            foreach (var h in Physics.RaycastAll(bas, Vector3.down, 1.5f, ~0, QueryTriggerInteraction.Ignore))
                if (!h.collider.transform.IsChildOf(transform) && h.distance < en) en = h.distance;
            if (en == float.MaxValue || en < 0.06f) return;
            float boy = en - 0.01f; // sepetin dibinden yüzeye
            var l = kurdele.localScale; kurdele.localScale = new Vector3(l.x, l.y * boy / Mathf.Max(0.01f, r.bounds.size.y), l.z);
            // kameraya bakan yan (Seviye 57/74/112, 2026-12-27): kameranın yönü sepetin yerel düzleminde; kurdele o yana, tabanın içinde
            var yon = new Vector3(0f, 0f, -1f);
            var kam = Camera.main;
            if (kam != null) { var ky = transform.InverseTransformDirection(kam.transform.position - transform.position); ky.y = 0f; if (ky.sqrMagnitude > 0.01f) yon = ky.normalized; }
            kurdele.localPosition = new Vector3(yon.x * 0.1f, -boy * 0.5f, yon.z * 0.07f);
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
