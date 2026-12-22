using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// El fenerinin gerçek ışığı ve ay kapağı (Dünya 1 · Bölüm 5 "Uyku Vakti": Sv34, Sv36, Sv39; 2026-12-14).
    /// Fener (Kumanda bileşeni) pilliyken dokununca "Dokunuldu fener → calisti" yayınlar; bu bileşen o an camın önündeki
    /// spot ışığını yumuşakça yakar (gece odasında sıcak bir huzme). Ay kapağı fenerin camına bırakılınca (kapak yuvası,
    /// kabul "ayKapagi") kapak eşyası küçülüp kaybolur, fenerin başında hazır duran kapak görünümü belirir: fener artık
    /// duvara ay şekli düşürür (B5_DuvarAyi bunu Kapakli ile okur). Update yok: olay dinler, tween ile parlar.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class B5_FenerIsigi : MonoBehaviour
    {
        [Tooltip("Camın önündeki spot ışığı (başta kapalı)")]
        public Light isik;
        [Tooltip("Yanınca ışığın gücü")]
        public float guc = 2.4f;
        [Tooltip("Ay kapağının takıldığı yuva (camın önü)")]
        public Yuva kapakYuva;
        [Tooltip("Ay kapağı eşyasının kimliği")]
        public string kapak = "ayKapagi";
        [Tooltip("Kapak takılınca fenerin başında beliren görünüm")]
        public GameObject kapakGorunum;
        [Tooltip("Kapak takılıyken ışığın rengi (ay sarısı)")]
        public Color kapakliRenk = new(1f, 0.92f, 0.62f);

        public bool Yanik { get; private set; }
        public bool Kapakli { get; private set; }
        SurukleEsya esya; Color ilkRenk; Quaternion ilkAci;

        void Awake()
        {
            esya = GetComponent<SurukleEsya>();
            if (isik != null) { ilkRenk = isik.color; ilkAci = isik.transform.localRotation; isik.enabled = false; isik.intensity = 0f; }
            if (kapakGorunum != null) kapakGorunum.SetActive(false);
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; Tween.StopAll(this); if (isik != null) Tween.StopAll(isik); }

        void OlayGeldi(Olay o)
        {
            if (esya == null) return;
            if (o.tur == OlayTuru.Dokunuldu && o.esya == esya.kimlik && o.yer == "calisti") { Yak(); return; }
            if (!Kapakli && o.tur == OlayTuru.Konuldu && o.esya == kapak && kapakYuva != null && o.yer == kapakYuva.kimlik) KapakTak();
        }

        void Yak()
        {
            if (Yanik || isik == null) return;
            Yanik = true;
            isik.enabled = true;
            isik.color = Kapakli ? kapakliRenk : ilkRenk;
            Tween.LightIntensity(isik, 0f, guc, 0.35f, Ease.OutQuad);
            Parcacik.Sac(isik.transform.position, new Color(1f, 0.93f, 0.70f), 5, 0.2f);
        }

        /// Ay kapağı fenerin camına oturdu: eşya kaybolur (fenerin parçası oldu), başta kapak görünümü belirir.
        void KapakTak()
        {
            Kapakli = true;
            if (Etkilesimli.Bul(kapak) is SurukleEsya k)
            {
                k.kilitli = true;
                var t = k.transform;
                Sequence.Create()
                    .Chain(Tween.Position(t, kapakYuva.transform.position, 0.12f, Ease.InQuad))
                    .Group(Tween.Scale(t, Vector3.zero, 0.16f, Ease.InBack))
                    .ChainCallback(t, x => x.gameObject.SetActive(false));
            }
            if (kapakGorunum != null)
            {
                kapakGorunum.SetActive(true);
                var g = kapakGorunum.transform; var o = g.localScale;
                g.localScale = o * 0.6f;
                Tween.Scale(g, o, 0.3f, Ease.OutBack, startDelay: 0.1f);
            }
            if (isik != null) isik.color = kapakliRenk;
            Tween.PunchScale(transform, Vector3.one * 0.06f, 0.3f, 6);
            Ses.Cal3B(Ses.Tur.Kapak, transform.position, 0.7f, 1.4f, 8f);
            Parcacik.Sac(transform.position + Vector3.up * 0.05f, new Color(1f, 0.88f, 0.45f), 4, 0.15f);
        }

        /// Huzmeyi bir noktaya çevirir (duvardaki ay: ışık ayın üstüne düşsün). Fener yerinde durur, yalnız ışık döner.
        public void Yonelt(Vector3 nokta)
        {
            if (isik == null) return;
            if (GetComponentInParent<Cocuk>() != null) return; // çocuğun elindeyken huzme fenerin önünde kalır (A4 fener ters tutuluyordu)
            var y = nokta - isik.transform.position;
            if (y.sqrMagnitude < 0.0001f) return;
            Tween.Rotation(isik.transform, Quaternion.LookRotation(y.normalized), 0.4f, Ease.OutQuad);
        }

        /// Huzme yeniden fenerin önüne döner (fener taşınınca; çocuk alırken Cocuk.Al çağırır): sürmekte olan Yonelt dönüşü de durur.
        public void Duzelt() { if (isik == null) return; Tween.StopAll(isik.transform); isik.transform.localRotation = ilkAci; }

        /// Fener gövdesinin ışık ekseni, fenerin kendi yerel uzayında: huzmenin kurulumdaki açısı (Yonelt ile sapmış o anki açısı değil).
        /// Çocuk feneri tutarken gövdeyi bu eksene göre çevirir (A4, 2026-12-22: Sv39'da sapmış huzme gövdeyi ters çeviriyordu).
        public Vector3 GovdeEkseni
        {
            get
            {
                if (isik == null) return Vector3.forward;
                var ust = isik.transform.parent != null ? isik.transform.parent : transform;
                return transform.InverseTransformDirection(ust.rotation * (ilkAci * Vector3.forward));
            }
        }
    }
}
