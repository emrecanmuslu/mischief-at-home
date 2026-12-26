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
    public class KeceDugme : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerExitHandler, IGirisDinleyici
    {
        public bool nabiz;
        /// Nabız yerine dikkat çekme (2026-12-16): birkaç saniyede bir büyüyüp titrer (ör. alınmamış günlük hediye).
        public bool dikkat;
        public UnityEvent tiklandi = new();

        Tween nabizTw; Sequence dikkatSq; bool basili; Kece kece; float kayma;

        void Awake()
        {
            kece = GetComponent<Kece>(); kayma = kece.golgeKayma;
            if (kece.Govde != null) kece.Govde.raycastTarget = true; // düğmenin gövdesi her zaman dokunuş alır (Kece listede süsleri kapatır)
        }
        void OnEnable()
        {
            if (GirisAnimasyonu.Suruyor(transform)) return; // ekran girişi sürüyor: ölçeği giriş yönetir, nabız giriş bitince
            transform.localScale = Vector3.one; if (nabiz) NabizBaslat();
        }

        // ekran giriş animasyonu (OyunAkisi.Getir): nabız/dikkat girişi ezmesin, giriş bitince başlasın (2026-12-26)
        public void GirisBasladi() => NabizDur();
        public void GirisBitti() { if (nabiz && isActiveAndEnabled && !basili) NabizBaslat(); }
        void OnDisable() { NabizDur(); Tween.StopAll(transform); basili = false; }

        /// Nabzı açar/kapatır (düğme açıkken de hemen etkili).
        public void NabizAyarla(bool a)
        {
            if (nabiz == a) return;
            nabiz = a;
            if (!isActiveAndEnabled || basili || GirisAnimasyonu.Suruyor(transform)) return;
            if (a) NabizBaslat();
            else { NabizDur(); transform.localScale = Vector3.one; }
        }

        void NabizBaslat()
        {
            NabizDur();
            if (dikkat)
            {
                dikkatSq = Sequence.Create(-1, useUnscaledTime: true)
                    .ChainDelay(1.4f)
                    .Chain(Tween.Scale(transform, 1.14f, 0.16f, Ease.OutQuad, useUnscaledTime: true))
                    .Group(Tween.PunchLocalRotation(transform, new Vector3(0, 0, 9), 0.55f, 9, useUnscaledTime: true))
                    .Chain(Tween.Scale(transform, 1f, 0.4f, Ease.OutBack, useUnscaledTime: true));
                return;
            }
            nabizTw = Tween.Scale(transform, 1.05f, 0.8f, Ease.InOutSine, -1, CycleMode.Yoyo, startDelay: 1.2f, useUnscaledTime: true);
        }

        void NabizDur()
        {
            nabizTw.Stop();
            if (dikkatSq.isAlive) { dikkatSq.Stop(); transform.localEulerAngles = Vector3.zero; }
        }

        /// Dokunma kilidinde de basılır (mola düğmesi: kayıt izlenirken mola verilebilsin; Duraklat kendi koşullarına bakar).
        [System.NonSerialized] public bool kilitteDe;

        public void OnPointerDown(PointerEventData e)
        {
            if (Dokunma.Kilitli && !kilitteDe) return;
            GirisAnimasyonu.Birak(transform); // girişin ortasında basıldı: bırakınca yaylanıp kendi akışına döner
            basili = true; NabizDur(); Tween.StopAll(transform);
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
            if ((Dokunma.Kilitli && !kilitteDe) || !e.eligibleForClick) return;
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
