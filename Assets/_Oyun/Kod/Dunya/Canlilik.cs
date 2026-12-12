using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Bir nesneye bedava "canlılık" verir (Update yok, döngülü tween): hafif zıplama, sallanma, nefes.
    /// Yer tutucu karakterler ve süs eşyaları için.
    /// </summary>
    public class Canlilik : MonoBehaviour
    {
        public float zipla = 0.04f;
        public float ziplaSure = 0.55f;
        public float sallan = 6f;
        public float sallanSure = 1.3f;
        public Transform bas;
        public float basSallan = 10f;

        Vector3 yer; Quaternion aci;

        void OnEnable()
        {
            yer = transform.localPosition; aci = transform.localRotation;
            float gec = Random.Range(0f, 0.6f);
            if (zipla > 0) Tween.LocalPositionY(transform, yer.y + zipla, ziplaSure, Ease.InOutSine, -1, CycleMode.Yoyo, gec);
            if (sallan > 0) Tween.LocalRotation(transform, aci * Quaternion.Euler(0, 0, -sallan), aci * Quaternion.Euler(0, 0, sallan), sallanSure, Ease.InOutSine, -1, CycleMode.Yoyo, gec);
            if (bas != null && basSallan > 0) Tween.LocalRotation(bas, bas.localRotation * Quaternion.Euler(-basSallan * .5f, 0, -basSallan), bas.localRotation * Quaternion.Euler(basSallan * .5f, 0, basSallan), sallanSure * 1.4f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        void OnDisable() { Tween.StopAll(transform); if (bas != null) Tween.StopAll(bas); transform.localPosition = yer; transform.localRotation = aci; }

        /// Sevinç/şaşkınlık zıplaması.
        public void Zipla(float boy = 0.5f)
        {
            enabled = false;
            Sequence.Create()
                .Chain(Tween.Scale(transform, new Vector3(1.15f, 0.8f, 1.15f), 0.1f, Ease.OutQuad))
                .Chain(Tween.LocalPositionY(transform, yer.y + boy, 0.25f, Ease.OutQuad)).Group(Tween.Scale(transform, new Vector3(0.9f, 1.15f, 0.9f), 0.25f))
                .Chain(Tween.LocalPositionY(transform, yer.y, 0.22f, Ease.InQuad)).Group(Tween.Scale(transform, Vector3.one, 0.22f))
                .Chain(Tween.PunchScale(transform, new Vector3(0.2f, -0.2f, 0.2f), 0.3f, 6))
                .ChainCallback(() => enabled = true);
        }
    }
}
