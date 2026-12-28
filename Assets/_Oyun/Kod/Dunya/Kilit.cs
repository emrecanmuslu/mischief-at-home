using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Anahtarla açılan kilit (kaçış odası kalıbı, kullanıcı kuralı 2026-12-13): anahtar eşyası kilit yuvasına
    /// (anahtar deliği) sürüklenip bırakılınca anahtar deliğe girer, döner, tık sesi gelir ve kilit açılır.
    /// Aynı nesnedeki açılır parça (Acilir, DokunEsya) kilitliyken açılmaz, sallanır. Update yok; olayla çalışır.
    /// </summary>
    public class Kilit : MonoBehaviour, IBaslangicDurumu
    {
        [Tooltip("Anahtar mini oyunu (2026-12-28, çeşitlendirme; yerleşim durumu \"tur=cevir|deste\"): boşsa anahtar kendiliğinden döner")]
        public string tur;
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("tur", out var v)) tur = v;
            if (d.TryGetValue("kod", out var k)) kod = k;
            if (d.TryGetValue("kunye", out var ku)) kunye = ku;
        }
        [Tooltip("Şifreli kilit (2026-12-28, S92; \"tur=sifre;kod=371;kunye=kutu3\"): anahtar yerine kadranla açılır. kunye: şifrenin yazılı\n" +
                 "olduğu künyeyi çıkaran nokta ('bulundu' olunca pencere şifreyi gösterir)")]
        public string kod = "", kunye = "";
        bool kunyeBulundu;
        public bool SifreMi => tur == "sifre";

        /// Şifreli kilide dokunuldu: kadran penceresi açılır; doğru şifrede kilit açılır (açılır parça kendiliğinden açılır).
        public void SifreAc()
        {
            if (!kapali || KecePopUp.Acik) return;
            var konum = transform.position;
            var ayar = new PopUpAyar { kod = kod, kodBilinen = kunyeBulundu || string.IsNullOrEmpty(kunye) };
            ayar.gurultu = m => { var gb = Object.FindFirstObjectByType<GurultuBari>(); if (gb != null) gb.Ekle(m, konum); };
            KecePopUp.Ac(PopUpModu.Sifre, ayar, r => { if (r == 1 && this != null) Coz(); });
        }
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
            if (!string.IsNullOrEmpty(kunye) && o.tur == OlayTuru.Dokunuldu && o.esya == kunye && o.yer == "bulundu") kunyeBulundu = true;
            if (!kapali || o.tur != OlayTuru.Konuldu || delik == null || o.yer != delik.kimlik || o.esya != anahtar) return;
            var e = Etkilesimli.Bul(anahtar) as SurukleEsya;
            if (!string.IsNullOrEmpty(tur) && e != null && delik != null)
            {
                // anahtar mini oyunu: anahtar deliğe oturunca pencere açılır; başarınca anahtar girip döner, olmazsa deliğin önünde süzülür
                e.kilitli = true;
                AnahtarOyunu(this, tur, delik, e, 0.32f, ok => { if (ok) { tur = ""; OlayGeldi(o); } });
                return;
            }
            kapali = false;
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

        /// Anahtar mini oyunu (PopUpModu.Kilit; Kilit ve B3_KapiKilidi ortak): yuvaya oturma bitince pencere açılır. Başarı → sonuc(true)
        /// (çağıran kendi giriş/dönüş akışını sürdürür). Vazgeçme/başarısızlık → anahtar deliğin önüne (kameraya doğru) çıkar,
        /// orada süzülüp bekler; yeniden deliğe bırakılınca pencere yine açılır.
        public static void AnahtarOyunu(MonoBehaviour sahip, string tur, Yuva delik, SurukleEsya e, float bekle, System.Action<bool> sonuc)
        {
            var konum = delik.transform.position;
            Tween.Delay(sahip, bekle, s =>
            {
                if (KecePopUp.Acik) { Cikar(); return; }
                var ayar = new PopUpAyar { tur = tur, tohum = Mathf.Abs(Mathf.RoundToInt(konum.x * 37f + konum.z * 11f)) };
                ayar.gurultu = m => { var gb = Object.FindFirstObjectByType<GurultuBari>(); if (gb != null) gb.Ekle(m, konum); };
                KecePopUp.Ac(PopUpModu.Kilit, ayar, r =>
                {
                    if (s == null) return;
                    if (r == 1) { e.kilitli = false; sonuc(true); return; }
                    Cikar(); sonuc(false);
                });
            });
            void Cikar()
            {
                if (e == null || delik == null) return;
                var kam = Camera.main != null ? Camera.main.transform.position : konum + Vector3.up;
                var yon = kam - konum; yon.y = 0f; yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.forward;
                e.Havada(konum + yon * 0.2f + Vector3.down * 0.04f, 0.35f);
                Ses.Cal3B(Ses.Tur.Tik, konum, 0.6f, 0.8f, 7f);
            }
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
