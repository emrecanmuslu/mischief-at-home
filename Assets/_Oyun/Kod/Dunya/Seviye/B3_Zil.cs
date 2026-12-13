using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kapı zili / interkom sesi (Dünya 1 · Sv24 "Zil Çaldı!", 2026-12-14). Ses dünyada, zilin durduğu yerden (3B) gelir:
    /// iki tonlu "din-don" (Isilti, iki perde) ve zil kutusu hafifçe sarsılır, tokmak titrer. Bölüm açılırken bir kez çalabilir
    /// (misafir geldi), istenirse bir nesneye dokunulunca da çalar (ör. interkom ahizesi: kısa vızıltı). Update yok.
    /// </summary>
    public class B3_Zil : MonoBehaviour
    {
        [Tooltip("Bölüm başlarken çalsın mı (misafir zile bastı)")]
        public bool bastaCal = true;
        [Tooltip("Açılıştan sonra kaç saniyede çalar")]
        public float gecikme = 0.7f;
        [Tooltip("Bu kimliğe dokunulunca da çalar (boşsa dinlemez)")]
        public string dinle;
        [Tooltip("Dokunma sesi: true = interkom vızıltısı (kısa, üç tık), false = din-don")]
        public bool vizilti;
        [Tooltip("Çalarken sarsılan görünüm")]
        public Transform gorsel;
        public float erisim = 18f;

        Vector3 olcek;

        void Awake() { if (gorsel != null) olcek = gorsel.localScale; }

        void OnEnable()
        {
            if (!string.IsNullOrEmpty(dinle)) Olaylar.Oldu += OlayGeldi;
            if (bastaCal) Tween.Delay(this, gecikme, z => z.DinDon());
        }

        void OnDisable()
        {
            Olaylar.Oldu -= OlayGeldi;
            Tween.StopAll(this);
            if (gorsel != null) { Tween.StopAll(gorsel); gorsel.localScale = olcek; }
        }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu || o.esya != dinle || o.yer != "acik") return;
            if (vizilti) Vizilda(); else DinDon();
        }

        /// İki tonlu kapı zili: "din" (yüksek) - "don" (alçak).
        public void DinDon()
        {
            var p = transform.position;
            Ses.Cal3B(Ses.Tur.Isilti, p, 1f, 1.0f, erisim);
            Sars();
            Tween.Delay(this, 0.48f, z => { Ses.Cal3B(Ses.Tur.Isilti, z.transform.position, 0.95f, 0.78f, z.erisim); z.Sars(); });
        }

        /// İnterkom: üç kısa tık, kutu titrer.
        public void Vizilda()
        {
            var s = Sequence.Create();
            for (int i = 0; i < 3; i++)
            {
                s.ChainCallback(this, z => { Ses.Cal3B(Ses.Tur.Tik, z.transform.position, 0.8f, 1.6f, 10f); z.Sars(); });
                s.ChainDelay(0.11f);
            }
        }

        void Sars()
        {
            if (gorsel == null) return;
            Tween.StopAll(gorsel); gorsel.localScale = olcek;
            Tween.PunchScale(gorsel, olcek * 0.08f, 0.25f, 8);
        }
    }
}
