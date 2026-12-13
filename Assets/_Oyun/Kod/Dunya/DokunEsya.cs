using PrimeTween;
using UnityEngine;
using UnityEngine.Events;

namespace Yaramaz
{
    /// <summary>Dokunulan eşya: aç/kapa, yak/söndür, çal. Her dokunuşta "Dokunuldu" yayınlanır (yer: "acik"/"kapali").</summary>
    public class DokunEsya : Etkilesimli, IDokunulur
    {
        public bool acik;
        [Tooltip("Açıkken görünen / kapalıyken görünen parçalar (isteğe bağlı)")]
        public GameObject acikGorunum, kapaliGorunum;
        public UnityEvent<bool> degisti = new();
        [Tooltip("Bir kez açılır, sonra kapanmaz (kutu kapağı)")]
        public bool tekSefer;
        [Tooltip("Açılınca alınabilir olan eşyaların kimlikleri (içindekiler)")]
        public string[] icindekiler;
        Vector3 olcek; Tween vurguTw;

        void Awake() { olcek = transform.localScale; Gorunum(); }

        public void Dokun()
        {
            if (tekSefer && acik) { Tween.PunchScale(transform, olcek * 0.06f, 0.25f, 6); return; }
            acik = !acik; Gorunum();
            if (acik && icindekiler != null)
                foreach (var k in icindekiler)
                    if (Bul(k) is SurukleEsya e) { e.kilitli = false; Tween.PunchScale(e.transform, e.transform.localScale * 0.25f, 0.4f, 6); }
            Tween.StopAll(transform); transform.localScale = olcek;
            Tween.PunchScale(transform, olcek * 0.15f, 0.3f, 6);
            Ses.Cal3B(icindekiler != null && icindekiler.Length > 0 ? Ses.Tur.Kapak : Ses.Tur.Tik, transform.position, 0.8f); // düğme/anahtar/kapak: dünyadaki yerinden
            degisti?.Invoke(acik);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, acik ? "acik" : "kapali");
        }

        void Gorunum()
        {
            if (acikGorunum != null) acikGorunum.SetActive(acik);
            if (kapaliGorunum != null) kapaliGorunum.SetActive(!acik);
        }

        public override void Vurgu(bool a)
        {
            vurguTw.Stop(); transform.localScale = olcek;
            if (a) vurguTw = Tween.Scale(transform, olcek * 1.08f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }
    }
}
