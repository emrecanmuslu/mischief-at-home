using PrimeTween;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ekranlar arası akış: Ana ekran → Bölüm → Bölüm tamam → (Devam / Tekrar / Ev).
    /// Ekran geçişlerini, kamera geçişini ve "bölüm tamam" kutlamasını yönetir.
    /// (Deneme: tek bölüm — vazoyu rafa kaldır.)
    /// </summary>
    public class OyunAkisi : MonoBehaviour
    {
        [Header("Kameralar")]
        public CinemachineCamera anaKamera;
        public CinemachineCamera bolumKamera;
        public Transform dunyaKok;
        [Tooltip("Varsa ev kamerası kipi: ana ekranda gezinir, bölümde oyuncu çevirir")]
        public EvKamerasi evKamerasi;
        public KameraFiltresi kameraFiltresi;

        [Header("Ana ekran")]
        public RectTransform anaEkran;
        public KeceDugme oynaDugmesi;
        public TMP_Text oynaAltYazi;
        public TMP_Text yildizSayisi;
        public KeceDugme bolumlerDugmesi, ayarlarDugmesi;

        [Header("Bölüm içi")]
        public RectTransform bolumEkrani;
        public KeceDugme durdurDugmesi;
        public TMP_Text bolumYazisi;
        public KeceDugme ipucuDugmesi;
        public TMP_Text ipucuSayisi;
        public SurukleEsya vazo;
        public Canlilik cocuk;
        public Transform dusunceBalonu;

        [Header("Bölüm tamam")]
        public RectTransform bitisEkrani;
        public Image karartma;
        public RectTransform bitisPaneli;
        public RectTransform[] yildizlar;
        public RectTransform odul;
        public KeceDugme devamDugmesi, tekrarDugmesi, evDugmesi;
        public KeceKonfeti konfeti;

        int bolum = 1, yildiz = 7, ipucu = 2;
        Vector3 balonOlcek;

        void Start()
        {
            balonOlcek = dusunceBalonu.localScale;
            oynaDugmesi.tiklandi.AddListener(BolumeGec);
            bolumlerDugmesi.tiklandi.AddListener(() => Salla(bolumlerDugmesi.transform));
            ayarlarDugmesi.tiklandi.AddListener(() => Salla(ayarlarDugmesi.transform));
            durdurDugmesi.tiklandi.AddListener(() => { BolumuKapat(); AnaEkranaDon(); });
            ipucuDugmesi.tiklandi.AddListener(IpucuVer);
            devamDugmesi.tiklandi.AddListener(() => { BitisiKapat(); bolum++; AnaEkranaDon(); });
            evDugmesi.tiklandi.AddListener(() => { BitisiKapat(); AnaEkranaDon(); });
            tekrarDugmesi.tiklandi.AddListener(() => { BitisiKapat(); BolumeGec(); });
            vazo.yerlesti.AddListener(BolumBitti);
            vazo.yanlisBirakildi.AddListener(() => Tween.PunchLocalRotation(cocuk.transform, new Vector3(0, 0, 12), 0.6f, 5));

            bolumEkrani.gameObject.SetActive(false);
            bitisEkrani.gameObject.SetActive(false);
            dusunceBalonu.gameObject.SetActive(false);
            AnaEkranaDon(ilk: true);
        }

        // ---------------- Ana ekran ----------------
        void AnaEkranaDon(bool ilk = false)
        {
            anaKamera.Priority = 20; bolumKamera.Priority = 10;
            if (evKamerasi != null) { evKamerasi.kontrol = false; evKamerasi.gezin = true; }
            if (!ilk && kameraFiltresi != null) kameraFiltresi.Parazit();
            vazo.Sifirla();
            dusunceBalonu.gameObject.SetActive(false);
            oynaAltYazi.text = Dil.F("ana.bolum", "Bölüm {0}", bolum);
            yildizSayisi.text = yildiz.ToString();
            anaEkran.gameObject.SetActive(true);
            Getir(anaEkran, ilk ? 0.25f : 0.45f);
        }

        void BolumeGec()
        {
            Dokunma.Kilitli = true;
            Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            anaKamera.Priority = 10; bolumKamera.Priority = 20;
            if (evKamerasi != null) { evKamerasi.gezin = false; evKamerasi.kontrol = true; }
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.3f);
            bolumYazisi.text = Dil.F("oyun.bolum", "Bölüm {0}", bolum);
            ipucuSayisi.text = ipucu.ToString();
            Tween.Delay(0.85f, () =>
            {
                bolumEkrani.gameObject.SetActive(true);
                Getir(bolumEkrani, 0f);
                dusunceBalonu.gameObject.SetActive(true);
                dusunceBalonu.localScale = Vector3.zero;
                Tween.Scale(dusunceBalonu, balonOlcek, 0.5f, Ease.OutBack, startDelay: 0.3f);
                vazo.Sifirla(); vazo.Suruklenebilir = true;
                Dokunma.Kilitli = false;
            });
        }

        void BolumuKapat()
        {
            vazo.Sifirla();
            dusunceBalonu.gameObject.SetActive(false);
            Gotur(bolumEkrani, () => bolumEkrani.gameObject.SetActive(false));
        }

        void IpucuVer()
        {
            if (ipucu <= 0) { Salla(ipucuDugmesi.transform); return; }
            ipucu--; ipucuSayisi.text = ipucu.ToString();
            Tween.PunchScale(ipucuSayisi.transform.parent, Vector3.one * 0.4f, 0.35f, 8);
            vazo.Vurgu(true);
        }

        // ---------------- Bölüm tamam ----------------
        void BolumBitti()
        {
            Dokunma.Kilitli = true;
            vazo.Vurgu(false);
            cocuk.Zipla(0.45f);
            Tween.ShakeLocalPosition(dunyaKok, new Vector3(0.1f, 0.1f, 0), 0.35f, 14);
            if (dusunceBalonu.gameObject.activeInHierarchy) Tween.Scale(dusunceBalonu, Vector3.zero, 0.25f, Ease.InBack);
            Ses.Cal(Ses.Tur.Basari);
            Tween.Delay(0.8f, BitisiGoster);
        }

        void BitisiGoster()
        {
            Gotur(bolumEkrani, () => bolumEkrani.gameObject.SetActive(false));
            bitisEkrani.gameObject.SetActive(true);
            Tween.Custom(0f, 0.55f, 0.35f, a => karartma.color = new Color(0.16f, 0.10f, 0.07f, a));

            bitisPaneli.localScale = Vector3.one;
            Vector2 yer = Vector2.zero;
            bitisPaneli.anchoredPosition = yer + Vector2.down * 2400f;
            var sira = Sequence.Create().Chain(Tween.UIAnchoredPosition(bitisPaneli, yer, 0.6f, Ease.OutBack));
            foreach (var y in yildizlar) y.localScale = Vector3.zero;
            float t = 0.55f;
            for (int i = 0; i < yildizlar.Length; i++)
            {
                var y = yildizlar[i]; int no = i;
                float z = y.localEulerAngles.z;
                sira.Insert(t, Tween.Scale(y, Vector3.one, 0.45f, Ease.OutBack));
                sira.Insert(t, Tween.LocalEulerAngles(y, new Vector3(0, 0, z - 160), new Vector3(0, 0, z), 0.45f, Ease.OutCubic));
                sira.InsertCallback(t + 0.4f, () =>
                {
                    Ses.Cal(Ses.Tur.Yildiz, 1f, 1f + no * 0.12f);
                    Tween.PunchScale(bitisPaneli, Vector3.one * 0.03f, 0.25f, 10);
                });
                t += 0.3f;
            }
            odul.localScale = Vector3.zero;
            sira.Insert(t + 0.1f, Tween.Scale(odul, Vector3.one, 0.45f, Ease.OutBack));
            sira.InsertCallback(t + 0.35f, () => { Ses.Cal(Ses.Tur.Odul); yildiz += 3; });
            sira.InsertCallback(0.5f, () => konfeti.Patlat());
            sira.ChainCallback(() => Dokunma.Kilitli = false);
        }

        void BitisiKapat()
        {
            Tween.Custom(0.55f, 0f, 0.3f, a => karartma.color = new Color(0.16f, 0.10f, 0.07f, a));
            Tween.Scale(bitisPaneli, Vector3.zero, 0.28f, Ease.InBack).OnComplete(() => bitisEkrani.gameObject.SetActive(false));
        }

        static void Salla(Transform t) => Tween.PunchLocalRotation(t, new Vector3(0, 0, 10), 0.4f, 8);

        // ---------------- Ortak giriş/çıkış ----------------
        /// Ekrandaki öğeleri sırayla "pıt pıt" getirir (ekran kökünün doğrudan çocukları).
        static void Getir(RectTransform kok, float gecikme)
        {
            int i = 0;
            foreach (Transform c in kok)
            {
                if (!c.gameObject.activeSelf) continue;
                c.localScale = Vector3.zero;
                Tween.Scale(c, Vector3.one, 0.45f, Ease.OutBack, startDelay: gecikme + i * 0.07f);
                i++;
            }
        }

        static void Gotur(RectTransform kok, System.Action bitti)
        {
            int i = 0, n = 0;
            foreach (Transform c in kok) if (c.gameObject.activeSelf) n++;
            if (n == 0) { bitti?.Invoke(); return; }
            foreach (Transform c in kok)
            {
                if (!c.gameObject.activeSelf) continue;
                int no = i;
                Tween.Scale(c, Vector3.zero, 0.22f, Ease.InBack, startDelay: i * 0.04f).OnComplete(() => { if (no == n - 1) bitti?.Invoke(); });
                i++;
            }
        }
    }
}
