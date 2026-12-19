using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Yaylı palyaço / kurmalı yengeç tuzağı (Dünya 3): başta gizli, Firla() ile BOİNG diye yaylanarak çıkar, sallanır.</summary>
    public class TuzakFirlatici : MonoBehaviour
    {
        public float yukseklik = 0.25f;
        Vector3 olcek, yer; bool hazir;

        void Awake() { olcek = transform.localScale; yer = transform.localPosition; hazir = true; transform.localScale = Vector3.zero; }

        public void Firla()
        {
            if (!hazir) Awake();
            gameObject.SetActive(true);
            Tween.StopAll(transform);
            transform.localPosition = yer;
            Sequence.Create()
                .Chain(Tween.Scale(transform, olcek, 0.25f, Ease.OutBack))
                .Group(Tween.LocalPositionY(transform, yer.y + yukseklik, 0.25f, Ease.OutQuad))
                .Chain(Tween.LocalPositionY(transform, yer.y + yukseklik * 0.6f, 0.6f, Ease.OutElastic))
                .Group(Tween.PunchLocalRotation(transform, new Vector3(0, 0, 25f), 0.8f, 8));
            Dunya23Ses.Cal3B("palyaco_boing", Ses.Tur.Zipla, transform.position, 1f, 1f, 14f);
            GurultuBari gb = FindFirstObjectByType<GurultuBari>(); if (gb != null) gb.Ekle(15f, transform.position);
        }
    }
}
