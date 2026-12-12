using PrimeTween;
using UnityEngine;
using UnityEngine.Events;

namespace Yaramaz
{
    /// <summary>
    /// Parmakla sürüklenip bir hedefe (raf vb.) bırakılan eşya. Sürüklerken hiçbir yere yapışmaz; bırakıldığı anda hedefin yakınındaysa yerine oturur.
    /// Yanlış yere bırakılırsa yerine sallanarak döner.
    /// </summary>
    public class SurukleEsya : MonoBehaviour, ISuruklenir
    {
        public Camera kamera;
        public Transform hedef;
        [Tooltip("Bırakıldığı anda hedefe ekranda bu kadar yakınsa yerine oturur (arayüz birimi, ekran genişliği 1080)")]
        public float yakalama = 120f;
        [Tooltip("Sürüklerken eşyanın yerden yüksekliği")]
        public float kaldirma = 1.4f;
        public UnityEvent yerlesti = new();
        public UnityEvent yanlisBirakildi = new();

        public bool Suruklenebilir { get; set; }

        Vector3 baslangic; Quaternion basAci; Vector3 basOlcek; Tween vurguTw; Vector3 onceki;

        void Awake() { baslangic = transform.position; basAci = transform.rotation; basOlcek = transform.localScale; }

        public void Sifirla()
        {
            Tween.StopAll(transform);
            transform.SetPositionAndRotation(baslangic, basAci); transform.localScale = basOlcek;
            Suruklenebilir = false; Vurgu(false);
        }

        public void Vurgu(bool acik)
        {
            vurguTw.Stop(); transform.localScale = basOlcek;
            if (acik) vurguTw = Tween.Scale(transform, basOlcek * 1.12f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        float EkranKatsayi => Screen.width / 1080f; // arayüz referans genişliği
        bool HedefeYakin(Vector2 ekran) => hedef != null && Vector2.Distance(kamera.WorldToScreenPoint(hedef.position), ekran) < yakalama * EkranKatsayi;

        public void Basla(Vector2 ekran)
        {
            Vurgu(false); Tween.StopAll(transform);
            transform.localScale = basOlcek;
            Tween.PunchScale(transform, basOlcek * 0.25f, 0.3f, 6);
            onceki = transform.position;
            Ses.Cal(Ses.Tur.Sur);
        }

        public void Surukle(Vector2 ekran)
        {
            var r = kamera.ScreenPointToRay(ekran);
            var duzlem = new Plane(Vector3.up, new Vector3(0, kaldirma, 0));
            if (!duzlem.Raycast(r, out float d)) return;
            Vector3 hedefYer = r.GetPoint(d); // sürüklerken yapışma yok: oyuncu yeri kendisi bulmalı
            transform.position = Vector3.Lerp(transform.position, hedefYer, 1f - Mathf.Exp(-18f * Time.deltaTime));
            Vector3 hiz = (transform.position - onceki) / Mathf.Max(Time.deltaTime, 0.001f); onceki = transform.position;
            Vector3 sag = kamera.transform.right;
            float egim = Mathf.Clamp(Vector3.Dot(hiz, sag) * -4f, -25f, 25f);
            transform.rotation = Quaternion.Slerp(transform.rotation, basAci * Quaternion.AngleAxis(egim, kamera.transform.forward), 1f - Mathf.Exp(-12f * Time.deltaTime));
        }

        public void Birak(Vector2 ekran)
        {
            if (HedefeYakin(ekran))
            {
                Suruklenebilir = false;
                Sequence.Create()
                    .Chain(Tween.Position(transform, hedef.position, 0.28f, Ease.OutBack))
                    .Group(Tween.Rotation(transform, basAci, 0.28f, Ease.OutBack))
                    .Chain(Tween.Scale(transform, new Vector3(basOlcek.x * 1.15f, basOlcek.y * 0.85f, basOlcek.z * 1.15f), 0.08f, Ease.OutQuad))
                    .Chain(Tween.Scale(transform, basOlcek, 0.35f, Ease.OutElastic))
                    .ChainCallback(() => yerlesti?.Invoke());
                Ses.Cal(Ses.Tur.Birak);
            }
            else
            {
                Sequence.Create()
                    .Chain(Tween.Position(transform, baslangic, 0.4f, Ease.OutQuad))
                    .Group(Tween.Rotation(transform, basAci, 0.4f, Ease.OutQuad))
                    .Chain(Tween.PunchLocalRotation(transform, new Vector3(0, 0, 14), 0.5f, 7))
                    .ChainCallback(() => { Vurgu(true); yanlisBirakildi?.Invoke(); });
            }
        }
    }
}
