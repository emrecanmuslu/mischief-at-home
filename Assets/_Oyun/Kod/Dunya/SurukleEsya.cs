using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Parmakla sürüklenen eşya. Yüzey takibi: eşya parmağın altındaki yüzeyin üstünde durur (yer, masa, raf);
    /// duvara gelince duvarın önünde o yükseklikte havada kalır, odadan çıkmaz. Altındaki iz gölgesi
    /// "bırakınca buraya konur" der. Sürüklerken hiçbir yere yapışmaz; bırakınca altındaki yer bir yuvaysa
    /// oraya konur ve "Konuldu" yayınlanır, değilse sallanarak geldiği yere döner.
    /// </summary>
    public class SurukleEsya : Etkilesimli, ISuruklenir
    {
        public Camera kamera;
        [Tooltip("Tutarken yüzeyden ne kadar kalkık durur (metre)")]
        public float kaldirma = 0.12f;
        [Tooltip("Eşyanın yarıçapı ve boyu (duvara gömülmesin, havada asılı kalsın diye)")]
        public float yaricap = 0.24f, boy = 0.8f;
        [Tooltip("Oda sınırı (iç duvar yüzeyleri, metre): x en az/en çok, z en az/en çok")]
        public Vector4 odaSiniri = new(-3.5f, 3.5f, -3.5f, 3.5f);
        public LayerMask yuzeyKatmani = ~0;
        [Tooltip("İz gölgesinin boyu (metre)")]
        public float izBoyu = 0.8f;
        [Tooltip("Kırılınca saçılan parçaların rengi")]
        public Color parcaRengi = new(0.30f, 0.56f, 0.88f);

        /// Bölüm oynanırken açık.
        public bool Suruklenebilir { get => acik && (bulundugu == null || !bulundugu.kalici); set => acik = value; }
        public Yuva Bulundugu => bulundugu;

        bool acik; Yuva bulundugu; Sequence anim; Tween vurus;
        Vector3 sonYer; Quaternion basAci; Vector3 basOlcek; Tween vurguTw; Vector3 onceki;
        Collider[] carpistiricilar; Transform iz; Vector3 izOlcek;

        void Awake()
        {
            if (kamera == null) kamera = Camera.main;
            sonYer = transform.position; basAci = transform.rotation; basOlcek = transform.localScale;
            carpistiricilar = GetComponentsInChildren<Collider>();
            IzKur();
        }

        void OnDestroy() { if (iz != null) Destroy(iz.gameObject); }

        void IzKur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null || ay.izMalzemesi == null) return;
            var g = GameObject.CreatePrimitive(PrimitiveType.Quad); g.name = name + "_Iz";
            Destroy(g.GetComponent<Collider>());
            iz = g.transform; iz.SetParent(transform.parent, false); iz.rotation = Quaternion.Euler(90, 0, 0);
            izOlcek = Vector3.one * izBoyu; iz.localScale = izOlcek;
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = ay.izMalzemesi;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            g.SetActive(false);
        }

        public override void Vurgu(bool acikMi)
        {
            vurguTw.Stop(); transform.localScale = basOlcek;
            if (acikMi) vurguTw = Tween.Scale(transform, basOlcek * 1.12f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        void CarpismaAc(bool a) { if (carpistiricilar != null) foreach (var c in carpistiricilar) c.enabled = a; }
        void IzGoster(bool a) { if (iz != null) iz.gameObject.SetActive(a); }

        public void Basla(Vector2 ekran)
        {
            Vurgu(false); anim.Stop(); vurus.Stop();
            transform.localScale = basOlcek;
            vurus = Tween.PunchScale(transform, basOlcek * 0.25f, 0.3f, 6);
            onceki = transform.position;
            CarpismaAc(false); // kendi gövdesi ışını kesmesin
            IzGoster(true);
            Saydamlastirici.Tutulan = transform;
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
                // parmak odanın dışında (boşlukta): bulunduğu yükseklikte izler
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
            if (iz == null) return;
            KonacagiYer(out var y);
            iz.position = y + Vector3.up * 0.012f;
            float yukseklik = transform.position.y - y.y;
            iz.localScale = izOlcek * Mathf.Lerp(1f, 0.6f, Mathf.Clamp01(yukseklik / 2f)); // yükseldikçe küçülür
        }

        public void Birak(Vector2 ekran)
        {
            KonacagiYer(out var yer);
            IzGoster(false);
            Saydamlastirici.Tutulan = null;
            // geldiği yere geri bırakmak: sessizce yerine oturur
            bool ayniYer = new Vector2(yer.x - sonYer.x, yer.z - sonYer.z).magnitude < 0.35f && Mathf.Abs(yer.y - sonYer.y) < 0.2f;
            if (ayniYer) { Otur(sonYer, false); return; }
            var yuva = Yuva.Bul(this, yer, out var oturma);
            if (yuva != null)
            {
                var eski = bulundugu;
                if (eski != null && eski != yuva) eski.dolu = null;
                bulundugu = yuva; yuva.dolu = this; sonYer = oturma;
                Otur(oturma, true);
                Ses.Cal(Ses.Tur.Birak);
                Olaylar.Yayinla(OlayTuru.Konuldu, kimlik, yuva.kimlik);
                return;
            }
            anim = Sequence.Create()
                .Chain(Tween.Position(transform, sonYer, 0.4f, Ease.OutQuad))
                .Group(Tween.Rotation(transform, basAci, 0.4f, Ease.OutQuad))
                .Chain(Tween.PunchLocalRotation(transform, new Vector3(0, 0, 14), 0.5f, 7))
                .ChainCallback(() => CarpismaAc(true));
        }

        void Otur(Vector3 nokta, bool ezil)
        {
            vurus.Stop();
            var s = anim = Sequence.Create()
                .Chain(Tween.Position(transform, nokta, 0.28f, Ease.OutBack))
                .Group(Tween.Rotation(transform, basAci, 0.28f, Ease.OutBack));
            if (ezil)
                s.Chain(Tween.Scale(transform, new Vector3(basOlcek.x * 1.15f, basOlcek.y * 0.85f, basOlcek.z * 1.15f), 0.08f, Ease.OutQuad))
                 .Chain(Tween.Scale(transform, basOlcek, 0.35f, Ease.OutElastic));
            s.ChainCallback(() => CarpismaAc(true));
        }

        /// Komik kaza: eşya havaya fırlar ve parçalara ayrılır.
        public Sequence Kir(Vector3 itme)
        {
            acik = false; Vurgu(false); anim.Stop(); vurus.Stop();
            if (bulundugu != null) { bulundugu.dolu = null; bulundugu = null; }
            var tepe = transform.position + itme + Vector3.up * 1.1f;
            var yer = new Vector3(tepe.x, 0.05f, tepe.z);
            return anim = Sequence.Create()
                .Chain(Tween.Position(transform, tepe, 0.35f, Ease.OutQuad))
                .Group(Tween.EulerAngles(transform, transform.eulerAngles, transform.eulerAngles + new Vector3(220, 90, 140), 0.7f))
                .Chain(Tween.Position(transform, yer, 0.32f, Ease.InQuad))
                .ChainCallback(() =>
                {
                    Parcacik.Sac(yer + Vector3.up * 0.2f, parcaRengi, 14);
                    Ses.Cal(Ses.Tur.Kaza);
                    gameObject.SetActive(false);
                });
        }
    }
}
