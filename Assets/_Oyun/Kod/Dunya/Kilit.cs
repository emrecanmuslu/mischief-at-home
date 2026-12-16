using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Anahtarla açılan kilit (kaçış odası kalıbı, kullanıcı kuralı 2026-12-13): anahtar eşyası kilit yuvasına
    /// (anahtar deliği) sürüklenip bırakılınca anahtar deliğe girer, döner, tık sesi gelir ve kilit açılır.
    /// Aynı nesnedeki açılır parça (Acilir, DokunEsya) kilitliyken açılmaz, sallanır. Update yok; olayla çalışır.
    /// </summary>
    public class Kilit : MonoBehaviour
    {
        [Tooltip("Kilidi açan eşyanın kimliği")]
        public string anahtar = "anahtar";
        [Tooltip("Anahtar deliği: anahtar buraya bırakılır (nokta yuva, yalnız anahtarı kabul eder)")]
        public Yuva delik;
        [Tooltip("Anahtar yerine girince çeyrek tur döndüğü yerel eksen (anahtar: ileri; musluk çarkı: yukarı)")]
        public Vector3 donmeEkseni = Vector3.forward;
        public bool kapali = true;
        public event System.Action Acildi;

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            if (!kapali || o.tur != OlayTuru.Konuldu || delik == null || o.yer != delik.kimlik || o.esya != anahtar) return;
            kapali = false;
            var e = Etkilesimli.Bul(anahtar) as SurukleEsya;
            if (e != null)
            {
                // anahtar deliğe girer ve çeyrek tur döner; sonra yerinde kalır (alınamaz)
                e.kilitli = true;
                var t = e.transform; var ileri = delik.transform.TransformDirection(donmeEkseni); // içeri giriş yönü: dönme ekseni boyunca
                // yuvaya oturma tween'i (0,2 sn) bitsin, sonra anahtar deliğe girer; delikle (çekmeceyle) birlikte hareket eder
                Sequence.Create()
                    .ChainDelay(0.32f)
                    .ChainCallback(e, x => { x.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.None; x.transform.SetParent(delik.transform, true); })
                    .Chain(Tween.Position(t, delik.transform.position - ileri * 0.01f, 0.18f, Ease.OutQuad))
                    .Chain(Tween.Rotation(t, t.rotation * Quaternion.AngleAxis(90f, donmeEkseni), 0.25f, Ease.OutBack))
                    .ChainCallback(this, k => k.Ac());
            }
            else Ac();
        }

        /// Anahtarsız açılış (2026-12-15, kayıt geri sarma: anahtarın yeri görülünce çizme açılır).
        public void Coz() { if (!kapali) return; kapali = false; Ac(); }

        void Ac()
        {
            Ses.Cal3B(Ses.Tur.Kapak, transform.position, 0.9f, 1.3f, 10f);
            Parcacik.Sac(delik != null ? delik.transform.position : transform.position, new Color(1f, 0.86f, 0.45f), 6, 0.25f);
            Acildi?.Invoke();
            Olaylar.Yayinla(OlayTuru.Dokunuldu, delik != null ? delik.kimlik : name, "acildi");
        }

        /// Kilitliyken açma denemesi: parça takırdar (ses + sarsıntı), kilit deliği kısa parlar.
        public void Takirda(Transform parca)
        {
            if (parca != null) { Tween.StopAll(parca); Tween.PunchLocalPosition(parca, new Vector3(0.006f, 0, 0.012f), 0.3f, 10); }
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.8f, 0.7f, 8f);
            Titresim.Cal(Titresim.Tur.Uyari);
            if (delik != null) delik.Vurgu(true);
            Tween.Delay(this, 0.9f, k => { if (k.delik != null) k.delik.Vurgu(false); });
        }
    }
}
