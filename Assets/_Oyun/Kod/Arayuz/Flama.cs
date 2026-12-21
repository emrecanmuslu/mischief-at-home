using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ana menüdeki ipte asılı tek keçe flama (V2 "Bayraklı yay", 2026-12-21): bir dünya. Kök ipe asılır (pivot üstte);
    /// "Sal" rüzgârda hafifçe sallanır, "Ezil" basınca ezilir / kilitliyken silkelenir. Dokunuşu yalnız gövde resmi alır.
    /// Durum ve yerleşim AnaMenuFlamalar'dan gelir. Update yok; sallanma yalnız menü açıkken (OnDisable'da durur).
    /// </summary>
    public class Flama : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler, IPointerExitHandler
    {
        public RectTransform sal, ezil;
        public Image govde, dikis, simge;
        public RectTransform kilit, tik;
        public Kece kol;

        [NonSerialized] public int dunya;
        public event Action<Flama> Dokunuldu;

        Tween salTw, ezTw, silTw; bool basili;

        /// Rüzgârda sallanma (sonsuz, yumuşak); faz ile flamalar aynı anda sallanmaz.
        public void Salla(float genlik, float sure, float faz)
        {
            salTw.Stop();
            if (!isActiveAndEnabled) return;
            sal.localEulerAngles = new Vector3(0, 0, -genlik);
            salTw = Tween.LocalEulerAngles(sal, new Vector3(0, 0, -genlik), new Vector3(0, 0, genlik), sure, Ease.InOutSine, -1, CycleMode.Yoyo,
                startDelay: faz, useUnscaledTime: true);
        }

        /// Kilitli flamaya dokunuş: kısa silkelenme (sallanma sürer).
        public void Silkele()
        {
            silTw.Stop(); ezil.localEulerAngles = Vector3.zero;
            silTw = Tween.PunchLocalRotation(ezil, new Vector3(0, 0, 12f), 0.5f, 9, useUnscaledTime: true);
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (Dokunma.Kilitli) return;
            basili = true; ezTw.Stop();
            ezTw = Tween.Scale(ezil, new Vector3(1.05f, 0.92f, 1f), 0.08f, Ease.OutQuad, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Bas);
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (!basili) return;
            basili = false; ezTw.Stop();
            ezTw = Tween.Scale(ezil, Vector3.one, 0.45f, Ease.OutElastic, useUnscaledTime: true);
        }

        public void OnPointerExit(PointerEventData e) { if (basili) OnPointerUp(e); }

        public void OnPointerClick(PointerEventData e)
        {
            if (Dokunma.Kilitli || !e.eligibleForClick) return;
            Dokunuldu?.Invoke(this);
        }

        void OnDisable()
        {
            salTw.Stop(); ezTw.Stop(); silTw.Stop(); basili = false;
            if (sal != null) sal.localEulerAngles = Vector3.zero;
            if (ezil != null) { ezil.localScale = Vector3.one; ezil.localEulerAngles = Vector3.zero; }
        }
    }
}
