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
        [Tooltip("Açılınca içindekiler kutunun önüne (kameraya doğru) bu kadar uzağa düşer (metre)")]
        public float cikisMesafe = 0.16f;
        [Tooltip("Düşen eşyalar arası yan aralık (metre)")]
        public float cikisAraligi = 0.12f;
        Vector3 olcek; Tween vurguTw;

        void Awake() { olcek = transform.localScale; Gorunum(); }

        public void Dokun()
        {
            if (tekSefer && acik) { Tween.PunchScale(transform, olcek * 0.06f, 0.25f, 6); return; }
            acik = !acik; Gorunum();
            if (acik && icindekiler != null) Bosalt();
            Tween.StopAll(transform); transform.localScale = olcek;
            Tween.PunchScale(transform, olcek * 0.15f, 0.3f, 6);
            Ses.Cal3B(icindekiler != null && icindekiler.Length > 0 ? Ses.Tur.Kapak : Ses.Tur.Tik, transform.position, 0.8f); // düğme/anahtar/kapak: dünyadaki yerinden
            degisti?.Invoke(acik);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, acik ? "acik" : "kapali");
        }

        /// Bir kez açıldı, artık dokunmanın işi yok (parmak mıknatısı yanındaki eşyaları seçebilir).
        public bool Bitti => tekSefer && acik;

        /// Açılınca içindekiler kutudan kameraya doğru zıplar, kutunun önüne yan yana düşer ve parlar:
        /// uzaktan küçük görünen eşyalar kutunun duvarları arkasında kalmasın, görülsün ve kolay alınsın (2026-12-13).
        void Bosalt()
        {
            var kam = Camera.main;
            var p = transform.position;
            var yon = kam != null ? kam.transform.position - p : -transform.forward; yon.y = 0;
            yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.back;
            var yan = Vector3.Cross(Vector3.up, yon);
            // kutunun kameraya bakan kenarı (açık kapak arkada kalır, hesaba girmez): içindekiler bu kenarın dışına düşer, kutuya geri girmez
            float kenar = 0f;
            foreach (var r in GetComponentsInChildren<Renderer>())
            {
                var b = r.bounds;
                kenar = Mathf.Max(kenar, Vector3.Dot(b.center - p, yon) + Mathf.Abs(yon.x) * b.extents.x + Mathf.Abs(yon.z) * b.extents.z);
            }
            int n = icindekiler.Length;
            for (int i = 0; i < n; i++)
            {
                if (!(Bul(icindekiler[i]) is SurukleEsya e)) continue;
                e.kilitli = false;
                float mesafe = Mathf.Max(cikisMesafe, kenar + e.yaricap + 0.04f);
                var hedef = p + yon * mesafe + yan * ((i - (n - 1) * 0.5f) * Mathf.Max(cikisAraligi, e.yaricap * 2.4f)) + Vector3.up * 0.02f;
                var es = e; float gecikme = 0.08f + i * 0.12f;
                Tween.Delay(es, gecikme, x => x.Hopla(hedef));
            }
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
