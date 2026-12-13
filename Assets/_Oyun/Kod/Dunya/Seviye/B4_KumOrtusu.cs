using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sv26 "Kum Havuzu" (2026-12-14): kum havuzunun brandası. Kapalıyken havuzun "kum" yuvası kapalıdır (kum görünmez,
    /// eşya brandanın üstüne konur: yuva "ortu"); dokununca (DokunEsya, tek sefer) branda arkaya dürülür, kum tozu kalkar,
    /// "kum" yuvası açılır ve brandanın üstündeki eşyalar kuma düşer. Update yok; DokunEsya'nın değişim olayıyla çalışır.
    /// </summary>
    [RequireComponent(typeof(DokunEsya))]
    public class B4_KumOrtusu : MonoBehaviour
    {
        public string kum = "kum";
        [Tooltip("Brandanın üstündeki yuva (kapanınca boşalır)")]
        public Yuva ustYuva;
        public Color kumRengi = new(0.93f, 0.83f, 0.60f);

        DokunEsya d; Yuva kumYuva; bool acildi;

        void Awake()
        {
            d = GetComponent<DokunEsya>();
            d.degisti.AddListener(Degisti);
        }

        void Start()
        {
            // havuz bu yerleşimden önce kurulur; kapalıyken kuma eşya konmasın (yuva kapalı: ne ipucu ne bırakma)
            kumYuva = Etkilesimli.Bul(kum) as Yuva;
            if (kumYuva != null && !d.acik) kumYuva.enabled = false;
        }

        void OnDestroy() { if (d != null) d.degisti.RemoveListener(Degisti); }

        void Degisti(bool acik)
        {
            if (!acik || acildi) return;
            acildi = true;
            if (kumYuva != null) kumYuva.enabled = true;
            if (ustYuva != null) ustYuva.enabled = false;
            var p = transform.position;
            Parcacik.Sac(p + Vector3.up * 0.25f, kumRengi, 12, 0.6f);
            Ses.Cal3B(Ses.Tur.Sur, p, 0.6f, 0.9f, 10f);
            // üstte duran eşyalar kuma insin (fizik uyansın)
            foreach (var c in Physics.OverlapBox(p + Vector3.up * 0.3f, new Vector3(0.55f, 0.12f, 0.5f), transform.rotation, ~0, QueryTriggerInteraction.Ignore))
                if (c.attachedRigidbody != null && !c.attachedRigidbody.isKinematic) c.attachedRigidbody.WakeUp();
            if (Ayarlar.Sarsinti > 0f) Tween.ShakeLocalPosition(transform, new Vector3(0.01f, 0.01f, 0.01f), 0.25f, 18);
        }
    }
}
