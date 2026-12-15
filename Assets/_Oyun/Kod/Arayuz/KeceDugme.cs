using PrimeTween;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Yaramaz
{
    /// <summary>
    /// Keçe yama düğmesi: basınca yumuşakça ezilir (gölge kısalır), bırakınca yaylanır; istenirse nabız atar.
    /// Aynı nesnede Kece bileşeni olur.
    /// </summary>
    [RequireComponent(typeof(Kece))]
    public class KeceDugme : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerExitHandler
    {
        public bool nabiz;
        public UnityEvent tiklandi = new();

        Tween nabizTw; bool basili; Kece kece; float kayma;

        void Awake() { kece = GetComponent<Kece>(); kayma = kece.golgeKayma; }
        void OnEnable() { transform.localScale = Vector3.one; if (nabiz) NabizBaslat(); }
        void OnDisable() { nabizTw.Stop(); Tween.StopAll(transform); basili = false; }

        /// Nabzı açar/kapatır (düğme açıkken de hemen etkili).
        public void NabizAyarla(bool a)
        {
            if (nabiz == a) return;
            nabiz = a;
            if (!isActiveAndEnabled || basili) return;
            if (a) NabizBaslat();
            else { nabizTw.Stop(); transform.localScale = Vector3.one; }
        }

        void NabizBaslat()
        {
            nabizTw.Stop();
            nabizTw = Tween.Scale(transform, 1.05f, 0.8f, Ease.InOutSine, -1, CycleMode.Yoyo, startDelay: 1.2f, useUnscaledTime: true);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (Dokunma.Kilitli) return;
            basili = true; nabizTw.Stop(); Tween.StopAll(transform);
            Tween.Scale(transform, new Vector3(1.05f, 0.9f, 1f), 0.08f, Ease.OutQuad, useUnscaledTime: true);
            GolgeAyarla(kayma * 0.3f);
            Ses.Cal(Ses.Tur.Bas);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (!basili) return;
            basili = false;
            Tween.StopAll(transform);
            Tween.Scale(transform, Vector3.one, 0.45f, Ease.OutElastic, useUnscaledTime: true).OnComplete(() => { if (nabiz && isActiveAndEnabled) NabizBaslat(); });
            GolgeAyarla(kayma);
        }

        public void OnPointerExit(PointerEventData e) { if (basili) OnPointerUp(e); }

        public void OnPointerClick(PointerEventData e)
        {
            if (Dokunma.Kilitli || !e.eligibleForClick) return;
            Ses.Cal(Ses.Tur.Tik);
            Titresim.Cal(Titresim.Tur.Secim);
            tiklandi?.Invoke();
        }

        void GolgeAyarla(float k)
        {
            if (kece == null) return;
            var g = transform.Find("Golge") as RectTransform; if (g == null) return;
            Tween.Custom(g.offsetMin.y + 14, -k, 0.1f, useUnscaledTime: true, onValueChange: v => { g.offsetMin = new Vector2(-14, -14 + v); g.offsetMax = new Vector2(14, 14 + v); });
        }
    }
}
