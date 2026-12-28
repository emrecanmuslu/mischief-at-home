using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Dış kapının gömme kilidi (Dünya 1 · Sv19 "Kapı Kaçağı", Sv21, Sv24; 2026-12-14). Anahtar deliğe (duvar yuvası) bırakılınca
    /// içeri itilir, çeyrek tur döner, dil karşılığa kayar: "çat-çut". Kapı kilitlenince "Dokunuldu &lt;delik&gt; kapali" yayınlanır.
    /// Anahtar kilitte kalır ama alınabilir (yuva kalıcılığı kalkar): çocuk kilitteki anahtarı çevirip kapıyı açabileceği için
    /// oyuncunun onu alıp yükseğe asması gerekir. Anahtar alınınca kapı kilitli kalır (dil yerinde). Update yok; olayla çalışır.
    /// </summary>
    public class B3_KapiKilidi : MonoBehaviour, IBaslangicDurumu
    {
        [Tooltip("Anahtar mini oyunu (2026-12-28, çeşitlendirme; yerleşim durumu \"tur=cevir|deste\"): boşsa anahtar kendiliğinden döner")]
        public string tur;
        public void BaslangicDurumu(string durum) { if (DurumMetni.Ayir(durum).TryGetValue("tur", out var v)) tur = v; }
        [Tooltip("Anahtar deliği: duvar yuvası (yalnız anahtar). Başta kalıcı: oturan anahtar düşmesin")]
        public Yuva delik;
        [Tooltip("Kilidi çeviren eşyanın kimliği")]
        public string anahtar = "anahtar";
        [Tooltip("Kilit dili (kapanınca yerel x'te karşılığa kayar)")]
        public Transform dil;
        public float dilKayma = 0.045f;

        bool kilitli; Vector3 dilYer;

        void Awake() { if (dil != null) dilYer = dil.localPosition; }

        void OnEnable()
        {
            kilitli = false;
            if (delik != null) delik.kalici = true;
            Olaylar.Oldu += OlayGeldi;
        }

        void OnDisable()
        {
            Olaylar.Oldu -= OlayGeldi;
            Tween.StopAll(this);
            if (dil != null) { Tween.StopAll(dil); dil.localPosition = dilYer; }
        }

        void OlayGeldi(Olay o)
        {
            if (delik == null || o.esya != anahtar) return;
            if (o.tur == OlayTuru.Alindi && o.yer == delik.kimlik) { delik.kalici = true; return; } // yeniden takılırsa yine tutsun
            if (o.tur != OlayTuru.Konuldu || o.yer != delik.kimlik) return;
            var e = Etkilesimli.Bul(anahtar) as SurukleEsya;
            if (kilitli)
            {
                // kilit zaten kapalı: anahtar yerine oturur, yine alınabilir olur (yuvanın oturma sırası bitince)
                Tween.Delay(this, 0.65f, k => { if (k.delik != null && k.delik.dolu != null) k.delik.kalici = false; });
                return;
            }
            if (!string.IsNullOrEmpty(tur) && e != null)
            {
                // anahtar mini oyunu (Kilit ile ortak): başarınca anahtar içeri girip döner; olmazsa deliğin önünde süzülür
                e.kilitli = true;
                Kilit.AnahtarOyunu(this, tur, delik, e, 0.62f, ok => { if (ok) { tur = ""; OlayGeldi(o); } else delik.kalici = true; });
                return;
            }
            kilitli = true;
            if (e == null) { Kilitlendi(); return; }
            e.kilitli = true;
            var t = e.transform; var y = delik.transform;
            // yuvaya oturma (0,2 sn + esneme) bitsin; anahtar deliğe girer, çeyrek tur döner
            Sequence.Create()
                .ChainDelay(0.62f)
                .Chain(Tween.Position(t, y.position + y.forward * 0.02f, 0.15f, Ease.OutQuad))
                .Chain(Tween.Rotation(t, y.rotation * Quaternion.AngleAxis(90f, Vector3.forward), 0.3f, Ease.OutBack))
                .ChainCallback(this, k => k.Kilitlendi());
        }

        void Kilitlendi()
        {
            var p = delik != null ? delik.transform.position : transform.position;
            Ses.Cal3B(Ses.Tur.Kapak, p, 0.9f, 0.75f, 10f);   // tok "çat": dil karşılığa oturdu
            Tween.Delay(this, 0.12f, k => Ses.Cal3B(Ses.Tur.Tik, p, 0.8f, 0.9f, 8f));
            Parcacik.Sac(p, new Color(0.86f, 0.70f, 0.38f), 5, 0.2f);
            Titresim.Cal(Titresim.Tur.Orta, 0.8f);
            if (dil != null) { Tween.StopAll(dil); Tween.LocalPosition(dil, dilYer + Vector3.right * dilKayma, 0.14f, Ease.OutBack); }
            if (Etkilesimli.Bul(anahtar) is SurukleEsya e) e.kilitli = false;
            if (delik != null) delik.kalici = false; // anahtar kilitte durur (kinematik) ama artık alınabilir
            Olaylar.Yayinla(OlayTuru.Dokunuldu, delik != null ? delik.kimlik : name, "kapali");
        }
    }
}
