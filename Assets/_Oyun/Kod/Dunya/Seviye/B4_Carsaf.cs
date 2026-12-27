using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sv32 "Yağmur Geliyor" (2026-12-14): çamaşır ipindeki çarşaf. İpteyken asılı görünür, rüzgârda hafifçe dalgalanır
    /// (yerinde sabit, kinematik). Oyuncu tutunca mandallar açılır, çarşaf toplanıp katlanmış bohçaya döner (hışırtı,
    /// küçük su serpintisi); çarpıştırıcı da bohça boyuna iner. Update yok: dalga tek döngü, ilk tutuşta durur.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class B4_Carsaf : MonoBehaviour
    {
        public GameObject asili, katli;
        [Tooltip("Rüzgârda dalgalanan parça (asılıyken)")]
        public Transform dalga;
        public BoxCollider govde;
        public Vector3 katliBoyut = new(0.3f, 0.08f, 0.24f);
        public Color suRengi = new(0.62f, 0.78f, 0.95f);

        SurukleEsya esya; Tween salinim; bool toplandi;

        void Awake() { esya = GetComponent<SurukleEsya>(); }

        void Start()
        {
            if (dalga != null)
                salinim = Tween.Custom(this, -1f, 1f, 1.3f, (c, u) => c.dalga.localRotation = Quaternion.Euler(0f, u * 4f, u * 7f), Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;

        void OnDisable() { Olaylar.Oldu -= OlayGeldi; salinim.Stop(); }

        void OlayGeldi(Olay o)
        {
            if (toplandi || esya == null) return;
            // Sv64 (gece denetimi 2026-12-28): makasla çamaşır ipi kesilince çarşaf mandallardan kurtulup yere düşer
            bool ipKesildi = o.tur == OlayTuru.Dokunuldu && o.esya == "ip" && o.yer == "kesildi";
            if (!ipKesildi && (o.tur != OlayTuru.Alindi || o.esya != esya.kimlik)) return;
            Topla();
            if (ipKesildi && TryGetComponent<Rigidbody>(out var rb))
            {
                esya.yerindeSabit = false; rb.isKinematic = false; rb.useGravity = true; rb.WakeUp();
                rb.AddTorque(new Vector3(0.4f, 0f, 0.6f), ForceMode.VelocityChange);
                Titresim.Cal(Titresim.Tur.Hafif);
            }
        }

        void Topla()
        {
            toplandi = true;
            salinim.Stop();
            if (asili != null) asili.SetActive(false);
            if (katli != null)
            {
                katli.SetActive(true);
                var s = katli.transform.localScale;
                katli.transform.localScale = new Vector3(s.x * 1.6f, s.y * 3f, s.z * 1.6f);
                Tween.Scale(katli.transform, s, 0.35f, Ease.OutBack);
            }
            if (govde != null) { govde.size = katliBoyut; govde.center = Vector3.zero; }
            esya.boy = katliBoyut.y; esya.yaricap = Mathf.Max(katliBoyut.x, katliBoyut.z) * 0.5f;
            Parcacik.Sac(transform.position + Vector3.up * 0.1f, suRengi, 5, 0.35f);
            Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.55f, 1.25f, 9f);
        }
    }
}
