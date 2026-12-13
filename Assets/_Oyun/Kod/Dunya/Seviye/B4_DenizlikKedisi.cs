using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sv27 "Kedi Denizlikte" (2026-12-14): kedi pencere denizliğinde (1,35 m) oturur. Hayvan'ın yol bulucusu yüksekten inişi
    /// bilmez; bu bileşen inişi yapar: yumak yere/alçağa konunca kedi miyavlar, denizlikten çimenin üstüne kavisle atlar
    /// (konuşta toz, ayak sesi), sonra Hayvan.Kovala ile yumağa koşar; bundan sonra oyuncakları Hayvan kendisi izler.
    /// Yumak yine yükseğe (denizliğe) konursa kedi yerinden patiyle yoklar. Pencere açılırsa (gizli yol) kedi içeri süzülür.
    /// Update yok; olayla çalışır.
    /// </summary>
    public class B4_DenizlikKedisi : MonoBehaviour
    {
        public string kedi = "kedi", oyuncak = "yumak", pencere = "pencere";
        [Tooltip("İniş noktası (dünya; çimen, tarhın önü)")]
        public Vector3 inis = new(1.5f, 0f, 1.7f);
        [Tooltip("Açık pencerenin içi (dünya): kedi buraya süzülüp kaybolur")]
        public Vector3 pencereIci = new(1.35f, 1.42f, 2.62f);
        public Color tozRengi = new(0.55f, 0.66f, 0.42f);

        static readonly int Zipla = Animator.StringToHash("Zipla"), Kos = Animator.StringToHash("Kos"), Bosta = Animator.StringToHash("Bosta");
        Hayvan hv; string[] oyuncaklar; bool indi, gitti; Sequence hareket;

        void Start()
        {
            hv = Etkilesimli.Bul(kedi) as Hayvan;
            // yüksekteyken oyuncak peşine kendi düşmesin (yol bulucu denizlikten yürüyerek iner, havada kalır): inişi bu bileşen yapar
            if (hv != null) { oyuncaklar = hv.oyuncaklar; hv.oyuncaklar = new string[0]; }
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;

        void OnDisable()
        {
            Olaylar.Oldu -= OlayGeldi;
            hareket.Stop();
            if (hv != null && oyuncaklar != null) hv.oyuncaklar = oyuncaklar;
        }

        void OlayGeldi(Olay o)
        {
            if (hv == null || gitti || indi) return;
            if (o.tur == OlayTuru.Dokunuldu && o.esya == pencere && o.yer == "acik") { Iceri(); return; }
            if (o.tur != OlayTuru.Konuldu || o.esya != oyuncak || o.yer == "cocuk") return;
            var e = Etkilesimli.Bul(oyuncak);
            if (e == null || !e.gameObject.activeInHierarchy) return;
            if (e.transform.position.y > 1.0f) { Yokla(); return; }
            In(e.transform);
        }

        void Oyna(int durum, float hiz)
        {
            if (hv.animator == null) return;
            hv.animator.speed = hiz;
            hv.animator.CrossFadeInFixedTime(durum, 0.12f, 0);
        }

        /// Denizlikten atlar, konunca yumağa koşar.
        void In(Transform yumak)
        {
            indi = true;
            hv.Uyan();
            var t = hv.transform; var a = t.position; var b = inis; var s0 = t.localScale;
            var d = b - a; d.y = 0f; if (d.sqrMagnitude < 0.0001f) d = Vector3.back;
            Ses.Cal3B(Ses.Tur.Kedi, a + Vector3.up * 0.2f, 0.7f, 1.15f, 12f);
            hareket = Sequence.Create()
                .Chain(Tween.Rotation(t, Quaternion.LookRotation(d), 0.25f, Ease.OutQuad))
                .Chain(Tween.Scale(t, Vector3.Scale(s0, new Vector3(1.04f, 0.9f, 1.04f)), 0.12f, Ease.OutQuad)) // çömelir
                .ChainCallback(this, k => { k.Oyna(Zipla, 1.3f); Ses.Cal3B(Ses.Tur.Zipla, k.hv.transform.position, 0.55f, 1.2f, 10f); })
                .Group(Tween.Scale(t, s0, 0.15f, Ease.OutQuad))
                .Chain(Tween.Custom(this, 0f, 1f, 0.6f, (k, u) =>
                {
                    // kavis: önce hafif yukarı, sonra düşüş (aşağı inerken hızlanır)
                    var p = Vector3.Lerp(a, b, u);
                    p.y = Mathf.Lerp(a.y, b.y, u * u) + Mathf.Sin(u * Mathf.PI) * 0.25f;
                    k.hv.transform.position = p;
                }))
                .Chain(Tween.Scale(t, Vector3.Scale(s0, new Vector3(1.06f, 0.86f, 1.06f)), 0.07f, Ease.OutQuad)) // konuş: yaylanır
                .ChainCallback(this, k =>
                {
                    Parcacik.Sac(k.inis + Vector3.up * 0.05f, k.tozRengi, 6, 0.4f);
                    Ses.Cal3B(Ses.Tur.Adim, k.inis, 0.6f, 1.3f, 8f);
                    if (Ayarlar.Sarsinti > 0f) Tween.ShakeLocalPosition(k.hv.transform, new Vector3(0.02f, 0.02f, 0.02f), 0.15f, 20);
                })
                .Chain(Tween.Scale(t, s0, 0.22f, Ease.OutBack))
                .ChainCallback(this, k =>
                {
                    k.Oyna(Kos, 1f);
                    if (k.oyuncaklar != null) k.hv.oyuncaklar = k.oyuncaklar; // artık yerde: oyuncakları kendisi izler
                    if (yumak != null && yumak.gameObject.activeInHierarchy) k.hv.Kovala(yumak);
                    else k.Oyna(Bosta, 1f);
                });
        }

        /// Yumak yine yukarıda: kedi denizlikte patiyle yoklar, miyavlar (inmez).
        void Yokla()
        {
            hv.Uyan();
            Tween.PunchLocalPosition(hv.transform, hv.transform.forward * 0.06f + Vector3.up * 0.03f, 0.35f, 2);
            Ses.Cal3B(Ses.Tur.Kedi, hv.transform.position + Vector3.up * 0.2f, 0.5f, 1.3f, 10f);
        }

        /// Gizli yol: pencere açıldı; kedi döner, pencerenin karanlık içine süzülür ve kaybolur.
        void Iceri()
        {
            gitti = true;
            hv.Uyan();
            var t = hv.transform; var a = t.position; var b = pencereIci;
            var d = b - a; d.y = 0f; if (d.sqrMagnitude < 0.0001f) d = Vector3.forward;
            hareket.Stop();
            hareket = Sequence.Create()
                .ChainDelay(0.35f)
                .Chain(Tween.Rotation(t, Quaternion.LookRotation(d), 0.25f, Ease.OutQuad))
                .ChainCallback(this, k => { k.Oyna(Zipla, 1.2f); Ses.Cal3B(Ses.Tur.Kedi, a + Vector3.up * 0.2f, 0.6f, 1.25f, 12f); })
                .Chain(Tween.Custom(this, 0f, 1f, 0.45f, (k, u) =>
                {
                    var p = Vector3.Lerp(a, b, u); p.y += Mathf.Sin(u * Mathf.PI) * 0.12f;
                    k.hv.transform.position = p;
                }))
                .Group(Tween.Scale(t, t.localScale * 0.6f, 0.45f, Ease.InQuad))
                .ChainCallback(this, k => k.hv.gameObject.SetActive(false));
        }
    }
}
