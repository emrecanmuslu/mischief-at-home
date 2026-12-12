using PrimeTween;
using UnityEngine;
using UnityEngine.Events;

namespace Yaramaz
{
    /// <summary>
    /// Parmakla sürüklenip bir hedefe (raf vb.) bırakılan eşya. Yüzey takibi: eşya parmağın altındaki yüzeyin
    /// üstünde durur (yer, masa, raf); duvara gelince duvarın önünde o yükseklikte havada kalır, odadan çıkmaz.
    /// Altındaki iz gölgesi "bırakınca buraya konur" der. Sürüklerken hiçbir yere yapışmaz; bırakıldığı anda
    /// konacağı yer hedefse yerine oturur, değilse sallanarak eski yerine döner.
    /// </summary>
    public class SurukleEsya : MonoBehaviour, ISuruklenir
    {
        public Camera kamera;
        public Transform hedef;
        [Tooltip("Konacağı nokta hedefe yatayda bu kadar yakınsa yerine oturur (metre)")]
        public float yerlesmeYaricapi = 0.5f;
        [Tooltip("Tutarken yüzeyden ne kadar kalkık durur (metre)")]
        public float kaldirma = 0.12f;
        [Tooltip("Eşyanın yarıçapı ve boyu (duvara gömülmesin, havada asılı kalsın diye)")]
        public float yaricap = 0.24f, boy = 0.8f;
        [Tooltip("Oda sınırı (iç duvar yüzeyleri, metre): x en az/en çok, z en az/en çok")]
        public Vector4 odaSiniri = new(-3.5f, 3.5f, -3.5f, 3.5f);
        public LayerMask yuzeyKatmani = ~0;
        [Tooltip("Bırakılacağı yeri gösteren gölge (yatay duran düzlem)")]
        public Transform izGolgesi;
        public UnityEvent yerlesti = new();
        public UnityEvent yanlisBirakildi = new();

        public bool Suruklenebilir { get; set; }

        Vector3 baslangic; Quaternion basAci; Vector3 basOlcek; Tween vurguTw; Vector3 onceki, izOlcek;
        Collider[] carpistiricilar;

        void Awake()
        {
            baslangic = transform.position; basAci = transform.rotation; basOlcek = transform.localScale;
            carpistiricilar = GetComponentsInChildren<Collider>();
            if (izGolgesi != null) { izOlcek = izGolgesi.localScale; izGolgesi.gameObject.SetActive(false); }
        }

        public void Sifirla()
        {
            Tween.StopAll(transform);
            transform.SetPositionAndRotation(baslangic, basAci); transform.localScale = basOlcek;
            Suruklenebilir = false; Vurgu(false); CarpismaAc(true); IzGoster(false);
        }

        public void Vurgu(bool acik)
        {
            vurguTw.Stop(); transform.localScale = basOlcek;
            if (acik) vurguTw = Tween.Scale(transform, basOlcek * 1.12f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        void CarpismaAc(bool a) { if (carpistiricilar != null) foreach (var c in carpistiricilar) c.enabled = a; }
        void IzGoster(bool a) { if (izGolgesi != null) izGolgesi.gameObject.SetActive(a); }

        public void Basla(Vector2 ekran)
        {
            Vurgu(false); Tween.StopAll(transform);
            transform.localScale = basOlcek;
            Tween.PunchScale(transform, basOlcek * 0.25f, 0.3f, 6);
            onceki = transform.position;
            CarpismaAc(false); // kendi gövdesi ışını kesmesin
            IzGoster(true);
            Ses.Cal(Ses.Tur.Sur);
        }

        public void Surukle(Vector2 ekran)
        {
            var r = kamera.ScreenPointToRay(ekran);
            Vector3 p; bool bulundu = true;
            if (Physics.Raycast(r, out var h, 300f, yuzeyKatmani, QueryTriggerInteraction.Ignore))
            {
                if (h.normal.y > 0.6f) p = h.point; // üst yüzey: yer, masa, raf
                else
                {
                    // dik yüzey (duvar, mobilya yanı): önünde, parmağın gösterdiği yükseklikte asılı
                    p = h.point + new Vector3(h.normal.x, 0, h.normal.z).normalized * yaricap;
                    p.y = Mathf.Max(0f, h.point.y - boy * 0.5f);
                }
            }
            else
            {
                // parmak odanın dışında (boşlukta): bulunduğu yükseklikte izler, aşağıda kenarda kalır
                float y0 = transform.position.y - kaldirma;
                var duzlem = new Plane(Vector3.up, new Vector3(0, y0, 0));
                bulundu = duzlem.Raycast(r, out float d);
                p = bulundu ? r.GetPoint(d) : transform.position;
                p.y = y0;
            }
            if (bulundu)
            {
                p.x = Mathf.Clamp(p.x, odaSiniri.x + yaricap, odaSiniri.y - yaricap);
                p.z = Mathf.Clamp(p.z, odaSiniri.z + yaricap, odaSiniri.w - yaricap);
                p.y += kaldirma;
                transform.position = Vector3.Lerp(transform.position, p, 1f - Mathf.Exp(-18f * Time.deltaTime));
            }
            Vector3 hiz = (transform.position - onceki) / Mathf.Max(Time.deltaTime, 0.001f); onceki = transform.position;
            float egim = Mathf.Clamp(Vector3.Dot(hiz, kamera.transform.right) * -4f, -25f, 25f);
            transform.rotation = Quaternion.Slerp(transform.rotation, basAci * Quaternion.AngleAxis(egim, kamera.transform.forward), 1f - Mathf.Exp(-12f * Time.deltaTime));
            IzGuncelle();
        }

        /// Eşyanın tam altındaki yüzey: bırakınca buraya konar.
        bool KonacagiYer(out Vector3 yer)
        {
            if (Physics.Raycast(transform.position + Vector3.up * 0.05f, Vector3.down, out var h, 20f, yuzeyKatmani, QueryTriggerInteraction.Ignore))
            { yer = h.point; return true; }
            yer = new Vector3(transform.position.x, 0, transform.position.z); return false;
        }

        void IzGuncelle()
        {
            if (izGolgesi == null) return;
            KonacagiYer(out var y);
            izGolgesi.position = y + Vector3.up * 0.012f;
            float yukseklik = transform.position.y - y.y;
            izGolgesi.localScale = izOlcek * Mathf.Lerp(1f, 0.6f, Mathf.Clamp01(yukseklik / 2f)); // yükseldikçe küçülür
        }

        bool HedefteMi(Vector3 yer) => hedef != null
            && new Vector2(yer.x - hedef.position.x, yer.z - hedef.position.z).magnitude < yerlesmeYaricapi
            && Mathf.Abs(yer.y - hedef.position.y) < 0.2f;

        public void Birak(Vector2 ekran)
        {
            KonacagiYer(out var yer);
            IzGoster(false);
            if (HedefteMi(yer))
            {
                Suruklenebilir = false;
                Sequence.Create()
                    .Chain(Tween.Position(transform, hedef.position, 0.28f, Ease.OutBack))
                    .Group(Tween.Rotation(transform, basAci, 0.28f, Ease.OutBack))
                    .Chain(Tween.Scale(transform, new Vector3(basOlcek.x * 1.15f, basOlcek.y * 0.85f, basOlcek.z * 1.15f), 0.08f, Ease.OutQuad))
                    .Chain(Tween.Scale(transform, basOlcek, 0.35f, Ease.OutElastic))
                    .ChainCallback(() => { CarpismaAc(true); yerlesti?.Invoke(); });
                Ses.Cal(Ses.Tur.Birak);
            }
            else
            {
                Sequence.Create()
                    .Chain(Tween.Position(transform, baslangic, 0.4f, Ease.OutQuad))
                    .Group(Tween.Rotation(transform, basAci, 0.4f, Ease.OutQuad))
                    .Chain(Tween.PunchLocalRotation(transform, new Vector3(0, 0, 14), 0.5f, 7))
                    .ChainCallback(() => { CarpismaAc(true); Vurgu(true); yanlisBirakildi?.Invoke(); });
            }
        }
    }
}
