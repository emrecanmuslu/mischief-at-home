using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Oyuncak davul (Dünya 1 · Sv04 "Uykucu Kedi", 2026-12-14). Çocuğun hedefi ("davul"); üstünde nokta yuva (yastık/küp konur).
    /// Çocuk davulun dibine varıp durunca bir kez çalar: üstünde yastık varsa boğuk "pof pof" (yastık basılıp kabarır, tüy uçuşur),
    /// küp varsa küp zıplayıp takırdar, boşsa "GÜM GÜM" (davul sarsılır). Sonuç (başarı/kaza) bölüm verisindedir; bu bileşen yalnız
    /// sesi ve görüntüyü verir. Tetikleyici yok (dokunma ışınını kesmesin): bölüm boyunca 0,2 sn'de bir uzaklık bakılır, çalınca durur.
    /// Update yok.
    /// </summary>
    public class B1_Davul : Etkilesimli
    {
        [Tooltip("Davulun üstündeki yuva (yastık buraya konur)")]
        public Yuva ust;
        [Tooltip("Sarsılan görünüm (gövde, deri, çemberler)")]
        public Transform gorsel;
        [Tooltip("Sesi boğan eşyanın kimliği")]
        public string yastik = "yatakYastigi";
        [Tooltip("Çocuk davula bu kadar yakında durunca çalar (metre, yatay)")]
        public float calmaMesafesi = 0.7f;

        bool caldi; Vector3 gorselOlcek; Cocuk cocuk;
        static readonly Color TuyRengi = new(0.95f, 0.93f, 0.88f);

        void Awake() { if (gorsel != null) gorselOlcek = gorsel.localScale; }

        protected override void OnEnable()
        {
            base.OnEnable();
            caldi = false;
            InvokeRepeating(nameof(Bak), 1f, 0.2f);
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            CancelInvoke(nameof(Bak));
            Tween.StopAll(this);
            if (gorsel != null) { Tween.StopAll(gorsel); gorsel.localScale = gorselOlcek; }
        }

        /// Çocuk davulun dibinde durdu mu (yürürken / ağır çekimde değil)?
        void Bak()
        {
            if (caldi) { CancelInvoke(nameof(Bak)); return; }
            if (cocuk == null) { var by = BolumYoneticisi.Etkin; if (by != null) cocuk = by.cocuk; }
            if (cocuk == null || cocuk.Yuruyor) return;
            var d = cocuk.transform.position - transform.position; d.y = 0f;
            if (d.sqrMagnitude > calmaMesafesi * calmaMesafesi) return;
            caldi = true;
            CancelInvoke(nameof(Bak));
            Tween.Delay(this, 0.35f, t => t.Cal());
        }

        void Cal()
        {
            var dolu = ust != null ? ust.dolu : null;
            bool boguk = dolu != null && dolu.kimlik == yastik;
            var s = Sequence.Create();
            for (int i = 0; i < 3; i++)
            {
                s.ChainCallback(this, t => t.Vur(boguk));
                s.ChainDelay(boguk ? 0.32f : 0.2f);
            }
        }

        void Vur(bool boguk)
        {
            var p = transform.position + Vector3.up * 0.3f;
            var dolu = ust != null ? ust.dolu : null;
            if (boguk && dolu != null)
            {
                // pof: yastık basılıp kabarır, bir iki tüy uçar; ses kısık ve yakından duyulur (kedi uyanmaz)
                var y = dolu.transform; var o = y.localScale;
                Tween.StopAll(y); y.localScale = o;
                Tween.PunchScale(y, new Vector3(o.x * 0.08f, -o.y * 0.22f, o.z * 0.08f), 0.28f, 4);
                Ses.Cal3B(Ses.Tur.Birak, p, 0.3f, 0.55f, 5f);
                Parcacik.Sac(p + Vector3.up * 0.12f, TuyRengi, 2, 0.2f);
                return;
            }
            // GÜM: davul sarsılır; üstünde sert bir şey (küp) varsa zıplar ve takırdar
            if (gorsel != null) { Tween.StopAll(gorsel); gorsel.localScale = gorselOlcek; Tween.PunchScale(gorsel, gorselOlcek * 0.09f, 0.18f, 6); }
            Ses.Cal3B(Ses.Tur.CarpmaPlastik, p, 1f, 0.42f, 22f);
            if (dolu != null)
            {
                Ses.Cal3B(Ses.Tur.Tik, p + Vector3.up * 0.1f, 0.9f, 1.3f, 12f);
                var rb = dolu.Govde;
                if (rb != null && !rb.isKinematic && !dolu.Tutuluyor) rb.AddForce(Vector3.up * 1.4f + Random.insideUnitSphere * 0.3f, ForceMode.VelocityChange);
            }
        }
    }
}
