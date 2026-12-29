using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Saklama kabı (2026-12-29, kullanıcı bulgusu S69: kavanoz çamaşır sepetinin üstünde açıkta duruyordu, saklanmış gibi değildi).
    /// Bu yuvaya konan eşya kabın içine, çamaşırların altına süzülür ve görünmez olur: çamaşırlar kabarıp yerine oturur, hışırtı ve
    /// küçük kumaş tozu. Eşya alınamaz (saklandı). Olay ("Konuldu eşya yuva") yuvanın kendisinden yayınlanmıştır; bu yalnız görünüm.
    /// Yerleşim durumunda "gom=1" ile eklenir (Yuva.BaslangicDurumu). Update yok.
    /// </summary>
    public class YuvayaGom : MonoBehaviour
    {
        Yuva yuva;

        void Awake() => yuva = GetComponent<Yuva>();
        void OnEnable() => Olaylar.Oldu += Duy;
        void OnDisable() => Olaylar.Oldu -= Duy;

        void Duy(Olay o)
        {
            if (yuva == null || o.tur != OlayTuru.Konuldu || o.yer != yuva.kimlik) return;
            if (!(Etkilesimli.Bul(o.esya) is SurukleEsya e) || e.kirikMi) return;
            e.kilitli = true;
            Tween.Delay(this, 0.3f, g => { if (e != null) g.Gom(e); }); // eşya yuvaya oturduktan sonra
        }

        void Gom(SurukleEsya e)
        {
            e.kilitli = true; e.Suruklenebilir = false;
            var t = e.transform;
            if (t.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            foreach (var c in e.GetComponentsInChildren<Collider>()) c.enabled = false;
            // kabın kökü (sepet): çamaşır parçaları kabarır
            var kok = transform.parent != null ? transform.parent : transform;
            var dip = new Vector3(transform.position.x, kok.position.y + 0.12f, transform.position.z);
            var bas = t.position;
            Sequence.Create()
                .Chain(Tween.Position(t, bas + Vector3.up * 0.06f, 0.12f, Ease.OutQuad))
                .Chain(Tween.Position(t, dip, 0.32f, Ease.InQuad))
                .Group(Tween.Scale(t, t.localScale * 0.85f, 0.32f, Ease.InQuad))
                .ChainCallback(this, g => g.Gizle(t));
            Tween.Delay(this, 0.3f, g =>
            {
                foreach (var r in kok.GetComponentsInChildren<Renderer>())
                    if (r.name.StartsWith("Camasir") || r.name == "Corap") Tween.PunchScale(r.transform, new Vector3(0.12f, 0.2f, 0.12f), 0.35f, 6);
                Ses.Cal3B(Ses.Tur.Kagit, transform.position, 0.6f, 0.75f, 7f); // kumaş hışırtısı
                Parcacik.Sac(transform.position, new Color(0.92f, 0.90f, 0.86f), 5, 0.2f);
                Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
            });
        }

        void Gizle(Transform t)
        {
            if (t == null) return;
            foreach (var r in t.GetComponentsInChildren<Renderer>()) r.enabled = false;
        }
    }
}
