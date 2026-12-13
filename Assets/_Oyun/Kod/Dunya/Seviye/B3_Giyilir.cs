using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Giyilen eşya (Dünya 1 · Sv24 "Zil Çaldı!", 2026-12-14): terlik. Yerleşimde başlangıç durumu "giyilir" verilirse,
    /// çocuğa verilince (zincirin ara adımı: çocuk onu almaz, ayağına geçirir) terlikler çocuğun ayağının dibine hoplar,
    /// "pıt pıt" iki tık, küçük toz; sonra görünmez olur (giydi). Durum verilmezse hiçbir şey yapmaz (Sv21: çocuk alıp sarılır).
    /// Update yok.
    /// </summary>
    public class B3_Giyilir : MonoBehaviour, IBaslangicDurumu
    {
        public Color tozRengi = new(0.85f, 0.80f, 0.72f);

        bool etkin; SurukleEsya esya;

        public void BaslangicDurumu(string durum) { etkin = durum == "giyilir"; }

        void Awake() { esya = GetComponent<SurukleEsya>(); }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; Tween.StopAll(this); }

        void OlayGeldi(Olay o)
        {
            if (!etkin || esya == null || o.tur != OlayTuru.Konuldu || o.esya != esya.kimlik || o.yer != "cocuk") return;
            etkin = false;
            Tween.Delay(this, 0.35f, g => g.Giy());
        }

        void Giy()
        {
            var by = BolumYoneticisi.Etkin;
            var c = by != null ? by.cocuk : null;
            if (c == null || esya.Tutuluyor || esya.kirikMi) return;
            esya.kilitli = true;
            var ayak = c.transform.position + c.transform.forward * 0.08f; ayak.y = 0.02f;
            esya.Hopla(ayak, 0.3f);
            var t = transform;
            Sequence.Create()
                .ChainDelay(0.32f)
                .ChainCallback(this, g => Ses.Cal3B(Ses.Tur.Tik, ayak, 0.7f, 1.2f, 8f))
                .ChainDelay(0.14f)
                .ChainCallback(this, g => { Ses.Cal3B(Ses.Tur.Tik, ayak, 0.7f, 1.4f, 8f); Parcacik.Sac(ayak + Vector3.up * 0.04f, g.tozRengi, 5, 0.25f); })
                .Chain(Tween.Scale(t, Vector3.zero, 0.2f, Ease.InBack))
                .ChainCallback(this, g =>
                {
                    // ayağında: görünmez, fiziği durur (nesne yerinde kalır; bölüm yeniden kurulunca baştan gelir)
                    var rb = g.esya.Govde;
                    if (rb != null) { rb.linearVelocity = Vector3.zero; rb.isKinematic = true; }
                    foreach (var col in g.GetComponentsInChildren<Collider>()) col.enabled = false;
                });
        }
    }
}
