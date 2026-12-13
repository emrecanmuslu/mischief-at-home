using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ekranlar arası akış: Ana ekran → Bölüm → (Bölüm tamam | Kaza) → Devam / Tekrar / Ev.
    /// Bölümün kendisini BolumYoneticisi oynatır; bu sınıf ekranları, sayaçları (can, yıldız, ipucu) ve geçişleri yönetir.
    /// </summary>
    public class OyunAkisi : MonoBehaviour
    {
        [Header("Dünya")]
        public BolumYoneticisi yonetici;
        public EvKamerasi evKamerasi;
        public KameraFiltresi kameraFiltresi;
        [Tooltip("Can sistemi (deneme sürümünde kapalı: kaza can götürmez)")]
        public bool canSistemi;

        [Header("Ana ekran")]
        public RectTransform anaEkran;
        public KeceDugme oynaDugmesi;
        public TMP_Text oynaAltYazi;
        public TMP_Text yildizSayisi;
        public Image[] kalpler;
        public KeceDugme bolumlerDugmesi, ayarlarDugmesi;

        [Header("Menü arka planı ve dünya haritası (2026-12-13)")]
        [Tooltip("Ana ekran ve haritada 3B oda yerine görünen duvar kâğıdı; menüdeyken dünya kamerası çizim yapmaz")]
        public RectTransform menuArkaPlan;
        public HaritaEkrani harita;
        public Camera dunyaKamera;
        int asilMaske; bool asilSonIslem = true, asilGolge = true, kameraMenude;

        [Header("Bölüm içi")]
        public RectTransform bolumEkrani;
        public KeceDugme durdurDugmesi;
        public TMP_Text bolumYazisi;
        public TMP_Text canSayisi;
        public TMP_Text gorevYazisi;
        public Image gorevSimge;
        public KeceDugme ipucuDugmesi;
        public TMP_Text ipucuSayisi;

        [Header("Bölüm tamam")]
        public RectTransform bitisEkrani;
        public Image karartma;
        public RectTransform bitisPaneli;
        public TMP_Text bitisYazisi;
        [Tooltip("Bitiş panelinde Temiz ev satırı: kırık yoksa 'Ev pırıl pırıl!', varsa kırılan eşya sayısı")]
        public TMP_Text faturaYazisi;
        [Tooltip("Sağ üstte yakınlaştırma göstergesi (1,0x–2,0x); dokununca 1x")]
        public TMP_Text zoomYazisi;
        public KeceDugme zoomDugmesi;
        public RectTransform[] yildizlar;
        public RectTransform odul;
        public TMP_Text odulMiktar;
        public KeceDugme devamDugmesi, tekrarDugmesi, evDugmesi;
        public KeceKonfeti konfeti;

        [Header("Kaza")]
        public RectTransform kazaEkrani;
        public Image kazaKarartma;
        public RectTransform kazaPaneli;
        public TMP_Text kazaYazisi;
        public KeceDugme kazaTekrarDugmesi, kazaEvDugmesi;

        const int EnCokCan = 5;
        int bolumNo, acik, yildiz, ipucu = 3, can = EnCokCan;
        static readonly Color KararmaRengi = new(0.16f, 0.10f, 0.07f, 0f);

        BolumVerisi Veri
        {
            get
            {
                var l = BolumListesi.Ornek;
                return l != null && l.bolumler.Length > 0 ? l.bolumler[Mathf.Clamp(bolumNo, 0, l.bolumler.Length - 1)] : null;
            }
        }

        // ---------------- yerel kayıt (bölüm, en iyi yıldızlar) ----------------
        const string KayitBolum = "kayit.bolum", KayitYildiz = "kayit.yildiz.", KayitAcik = "kayit.acik";

        void KayitYukle()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            bolumNo = Mathf.Clamp(PlayerPrefs.GetInt(KayitBolum, 0), 0, Mathf.Max(0, n - 1));
            // açılan en son seviye: eski kayıtta yoksa son oynanan seviyeden
            acik = Mathf.Clamp(Mathf.Max(PlayerPrefs.GetInt(KayitAcik, 0), bolumNo), 0, Mathf.Max(0, n - 1));
            YildizTopla();
        }

        void YildizTopla()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            yildiz = 0;
            for (int i = 0; i < n; i++) yildiz += PlayerPrefs.GetInt(KayitYildiz + i, 0);
        }

        /// Bölüm bitti: en iyi yıldızı sakla; toplamda yalnız iyileşme sayılır. Kazanılan yeni yıldız sayısını döndürür.
        int KayitYildizYaz(int no, int kazanilan)
        {
            int eski = PlayerPrefs.GetInt(KayitYildiz + no, 0);
            if (kazanilan <= eski) return 0;
            PlayerPrefs.SetInt(KayitYildiz + no, kazanilan); PlayerPrefs.Save();
            return kazanilan - eski;
        }

        void KayitBolumYaz() { PlayerPrefs.SetInt(KayitBolum, bolumNo); PlayerPrefs.Save(); }

        /// Seviye bitti: bir sonraki seviye açılır (geri dönüp eski seviyeyi oynamak ilerlemeyi geri almaz).
        void AcikIlerlet()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            int yeni = Mathf.Clamp(bolumNo + 1, 0, n - 1);
            if (yeni <= acik) return;
            acik = yeni; PlayerPrefs.SetInt(KayitAcik, acik); PlayerPrefs.Save();
        }

        void Start()
        {
            KayitYukle();
            oynaDugmesi.tiklandi.AddListener(HaritayaGec);
            bolumlerDugmesi.tiklandi.AddListener(HaritayaGec);
            if (harita != null)
            {
                harita.Secildi += SeviyeSec;
                harita.geriDugmesi.tiklandi.AddListener(() => { Gotur(harita.transform as RectTransform, () => harita.gameObject.SetActive(false)); AnaEkranaDon(); });
            }
            ayarlarDugmesi.tiklandi.AddListener(() => Salla(ayarlarDugmesi.transform));
            if (evKamerasi != null)
            {
                evKamerasi.ZoomDegisti += ZoomGoster; ZoomGoster(evKamerasi.Zoom);
                if (zoomDugmesi != null) zoomDugmesi.tiklandi.AddListener(() => evKamerasi.ZoomAyarla(1f));
            }
            durdurDugmesi.tiklandi.AddListener(() => { yonetici.Durdur(); BolumuKapat(); HaritayaDon(); });
            ipucuDugmesi.tiklandi.AddListener(IpucuVer);
            devamDugmesi.tiklandi.AddListener(Devam);
            evDugmesi.tiklandi.AddListener(() => { BitisiKapat(); HaritayaDon(); });
            tekrarDugmesi.tiklandi.AddListener(() => { BitisiKapat(); yonetici.Kur(Veri); BolumeGec(true); });
            kazaTekrarDugmesi.tiklandi.AddListener(() => { KazaKapat(); YenidenDene(); });
            kazaEvDugmesi.tiklandi.AddListener(() => { KazaKapat(); BolumuKapat(); HaritayaDon(); });
            yonetici.Basarildi += BolumBitti;
            yonetici.KazaOldu += KazaGoster;
            yonetici.HasarOldu += HasarGoster;

            bolumEkrani.gameObject.SetActive(false);
            bitisEkrani.gameObject.SetActive(false);
            kazaEkrani.gameObject.SetActive(false);
            if (harita != null) harita.gameObject.SetActive(false);
            StudyoAcilisi.Oynat(() => AnaEkranaDon(ilk: true)); // MEKANSUZ logo videosu, sonra ana menü
        }

        void OnDestroy()
        {
            if (yonetici == null) return;
            yonetici.Basarildi -= BolumBitti; yonetici.KazaOldu -= KazaGoster; yonetici.HasarOldu -= HasarGoster;
            if (evKamerasi != null) evKamerasi.ZoomDegisti -= ZoomGoster;
        }

        // ---------------- Ana ekran ----------------
        /// Menü (ana ekran, harita) açıkken arkada 3B oda yerine duvar kâğıdı; dünya kamerası çizmez (pil/ısı).
        void MenuGoster(bool menu)
        {
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(menu);
            if (dunyaKamera != null)
            {
                // kamera kapatılmaz ("No cameras rendering" + temizlenmeyen ekran): menüde hiçbir katmanı çizmez, gölge/son işlem yükü de olmaz
                if (asilMaske == 0) asilMaske = dunyaKamera.cullingMask;
                dunyaKamera.cullingMask = menu ? 0 : asilMaske;
                var ek = dunyaKamera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                if (ek != null) { if (menu && !kameraMenude) { asilSonIslem = ek.renderPostProcessing; asilGolge = ek.renderShadows; } ek.renderPostProcessing = !menu && asilSonIslem; ek.renderShadows = !menu && asilGolge; }
                kameraMenude = menu;
            }
            if (evKamerasi != null) { evKamerasi.kontrol = !menu; if (menu) evKamerasi.gezin = false; }
        }

        void AnaEkranaDon(bool ilk = false)
        {
            MenuGoster(true);
            oynaAltYazi.text = Dil.F("ana.seviye", "Seviye {0}", acik + 1);
            yildizSayisi.text = yildiz.ToString();
            KalpleriGoster();
            anaEkran.gameObject.SetActive(true);
            Getir(anaEkran, ilk ? 0.25f : 0.45f);
        }

        // ---------------- Dünya haritası ----------------
        void HaritayaGec()
        {
            if (harita == null) { SeviyeSec(acik); return; }
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            Tween.Delay(this, 0.2f, t => t.HaritaAc());
        }

        /// Seviyeden (Ev / durdur / son seviye) haritaya dönüş.
        void HaritayaDon()
        {
            if (kameraFiltresi != null) kameraFiltresi.Parazit();
            MenuGoster(true);
            if (harita == null) { AnaEkranaDon(); return; }
            HaritaAc();
        }

        void HaritaAc()
        {
            MenuGoster(true);
            YildizTopla();
            harita.gameObject.SetActive(true);
            harita.Goster(acik, i => PlayerPrefs.GetInt(KayitYildiz + i, 0));
            Getir((RectTransform)harita.transform, 0f);
        }

        void SeviyeSec(int no)
        {
            var l = BolumListesi.Ornek; if (l == null || l.bolumler.Length == 0) return;
            bolumNo = Mathf.Clamp(no, 0, Mathf.Min(acik, l.bolumler.Length - 1));
            KayitBolumYaz();
            if (harita != null && harita.gameObject.activeSelf) Gotur((RectTransform)harita.transform, () => harita.gameObject.SetActive(false));
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            yonetici.Kur(Veri);
            Tween.Delay(this, 0.25f, t =>
            {
                t.MenuGoster(false);
                if (t.kameraFiltresi != null) t.kameraFiltresi.Parazit(0.4f);
                if (t.evKamerasi != null) t.evKamerasi.MerkezeDon(true);
                t.BolumeGec(true);
            });
        }

        void KalpleriGoster()
        {
            for (int i = 0; i < kalpler.Length; i++) kalpler[i].color = new Color(1, 1, 1, i < can ? 1f : 0.35f);
            if (canSayisi != null) canSayisi.text = can.ToString();
        }

        /// Ana ekrandan ya da "Tekrar"dan bölüme giriş (yeni deneme: kaza sayısı sıfırlanır).
        void BolumeGec(bool yeniDeneme)
        {
            var v = Veri; if (v == null) return;
            Dokunma.Kilitli = true;
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            // ana ekranda gezinen kamera bölümün odağına (çocuk + hedef) yumuşakça döner
            MenuGoster(false);
            if (evKamerasi != null) { evKamerasi.gezin = false; evKamerasi.kontrol = true; evKamerasi.MerkezeDon(); }
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.3f);
            if (yeniDeneme) yonetici.kazaSayisi = 0;
            bolumYazisi.text = Dil.F("oyun.seviye", "Seviye {0}", bolumNo + 1);
            gorevYazisi.text = v.gorev.ToString();
            if (gorevSimge != null) { gorevSimge.sprite = v.gorevSimge; gorevSimge.enabled = v.gorevSimge != null; }
            ipucuSayisi.text = ipucu.ToString();
            KalpleriGoster();
            Tween.Delay(this, 0.85f, t =>
            {
                t.bolumEkrani.gameObject.SetActive(true);
                Getir(t.bolumEkrani, 0f);
                t.yonetici.Baslat();
                Dokunma.Kilitli = false;
            });
        }

        /// Kazadan sonra aynı bölüm baştan (kaza sayısı korunur: yıldızı etkiler).
        void YenidenDene()
        {
            Dokunma.Kilitli = true;
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.35f);
            yonetici.Kur(Veri);
            Tween.Delay(this, 0.45f, t => { t.yonetici.Baslat(); Dokunma.Kilitli = false; });
        }

        void BolumuKapat()
        {
            if (bolumEkrani.gameObject.activeSelf) Gotur(bolumEkrani, () => bolumEkrani.gameObject.SetActive(false));
        }

        void IpucuVer()
        {
            if (ipucu <= 0 || !yonetici.IpucuVer()) { Salla(ipucuDugmesi.transform); return; }
            ipucu--; ipucuSayisi.text = ipucu.ToString();
            Tween.PunchScale(ipucuSayisi.transform.parent, Vector3.one * 0.4f, 0.35f, 8);
            Ses.Cal(Ses.Tur.Tik);
        }

        // ---------------- Kaza ----------------
        void KazaGoster(Kaza k)
        {
            Dokunma.Kilitli = true;
            if (canSistemi && can > 0) can--;
            KalpleriGoster();
            if (canSayisi != null) Tween.PunchScale(canSayisi.transform.parent, Vector3.one * 0.3f, 0.4f, 8);
            kazaYazisi.text = k.yazi.ToString();
            kazaEkrani.gameObject.SetActive(true);
            Tween.Custom(this, 0f, 0.5f, 0.3f, (t, a) => t.kazaKarartma.color = KararmaRengi + new Color(0, 0, 0, a));
            kazaPaneli.localScale = Vector3.zero;
            kazaPaneli.localEulerAngles = new Vector3(0, 0, -8);
            Sequence.Create()
                .Chain(Tween.Scale(kazaPaneli, Vector3.one, 0.45f, Ease.OutBack))
                .Group(Tween.LocalEulerAngles(kazaPaneli, new Vector3(0, 0, -8), new Vector3(0, 0, 2), 0.45f, Ease.OutBack))
                .ChainCallback(() => Dokunma.Kilitli = false);
            Ses.Cal(Ses.Tur.Kaza);
        }

        void KazaKapat()
        {
            Tween.Custom(this, 0.5f, 0f, 0.25f, (t, a) => t.kazaKarartma.color = KararmaRengi + new Color(0, 0, 0, a));
            Tween.Scale(kazaPaneli, Vector3.zero, 0.25f, Ease.InBack).OnComplete(this, t => t.kazaEkrani.gameObject.SetActive(false));
        }

        // ---------------- Bölüm tamam ----------------
        void BolumBitti(int kazanilan)
        {
            Dokunma.Kilitli = true;
            Tween.ShakeLocalPosition(yonetici.bolumKok, new Vector3(0.06f, 0.06f, 0), 0.3f, 12);
            Ses.Cal(Ses.Tur.Basari);
            Tween.Delay(this, 0.9f, t => t.BitisiGoster(kazanilan));
        }

        void ZoomGoster(float z)
        {
            if (zoomYazisi != null) zoomYazisi.text = Dil.F("oyun.zoom", "{0}x", z.ToString("0.0"));
        }

        /// Çözümle ilgisiz eşya kırıldı: oda kısa sarsılır (Temiz ev yıldızı gitti); bölüm sürer.
        void HasarGoster(int toplam)
        {
            Tween.ShakeLocalPosition(yonetici.bolumKok, new Vector3(0.03f, 0.03f, 0), 0.2f, 14);
        }

        void BitisiGoster(int kazanilan)
        {
            BolumuKapat();
            var v = Veri;
            if (bitisYazisi != null && v != null) bitisYazisi.text = v.bitisYazisi.ToString();
            if (faturaYazisi != null)
            {
                int h = yonetici.HasarSayisi;
                faturaYazisi.text = h > 0 ? Dil.F("bitis.hasar", "Kırılan eşya: {0}", h)
                    : yonetici.Bedel ? Dil.T("bitis.karanlik", "Ev karanlıkta kaldı!") : Dil.T("bitis.temiz", "Ev pırıl pırıl!");
                faturaYazisi.color = h == 0 && !yonetici.Bedel ? new Color(0.30f, 0.52f, 0.36f) : new Color(0.78f, 0.25f, 0.16f);
            }
            bitisEkrani.gameObject.SetActive(true);
            Tween.Custom(this, 0f, 0.55f, 0.35f, (t, a) => t.karartma.color = KararmaRengi + new Color(0, 0, 0, a));

            bitisPaneli.localScale = Vector3.one;
            Vector2 yer = Vector2.zero;
            bitisPaneli.anchoredPosition = yer + Vector2.down * 2400f;
            var sira = Sequence.Create().Chain(Tween.UIAnchoredPosition(bitisPaneli, yer, 0.6f, Ease.OutBack));
            var ay = ArayuzAyarlari.Ornek;
            float t0 = 0.55f;
            for (int i = 0; i < yildizlar.Length; i++)
            {
                var y = yildizlar[i]; int no = i; bool kazandi = i < kazanilan;
                var yuz = y.Find("Yuz")?.GetComponent<Image>();
                if (yuz != null) yuz.color = kazandi ? ay.yildizSari : new Color(0.86f, 0.80f, 0.72f);
                y.localScale = Vector3.zero;
                float z = y.localEulerAngles.z;
                sira.Insert(t0, Tween.Scale(y, kazandi ? Vector3.one : Vector3.one * 0.85f, 0.45f, Ease.OutBack));
                sira.Insert(t0, Tween.LocalEulerAngles(y, new Vector3(0, 0, z - 160), new Vector3(0, 0, z), 0.45f, Ease.OutCubic));
                if (kazandi)
                    sira.InsertCallback(t0 + 0.4f, () =>
                    {
                        Ses.Cal(Ses.Tur.Yildiz, 1f, 1f + no * 0.12f);
                        Tween.PunchScale(bitisPaneli, Vector3.one * 0.03f, 0.25f, 10);
                    });
                t0 += 0.3f;
            }
            if (odulMiktar != null) odulMiktar.text = "+" + kazanilan;
            odul.localScale = Vector3.zero;
            sira.Insert(t0 + 0.1f, Tween.Scale(odul, Vector3.one, 0.45f, Ease.OutBack));
            int yeni = KayitYildizYaz(bolumNo, kazanilan);
            AcikIlerlet();
            if (odulMiktar != null) odulMiktar.text = "+" + yeni;
            sira.InsertCallback(t0 + 0.35f, () => { Ses.Cal(Ses.Tur.Odul); yildiz += yeni; });
            sira.InsertCallback(0.5f, () => konfeti.Patlat());
            sira.ChainCallback(() => Dokunma.Kilitli = false);
        }

        void BitisiKapat()
        {
            Tween.Custom(this, 0.55f, 0f, 0.3f, (t, a) => t.karartma.color = KararmaRengi + new Color(0, 0, 0, a));
            Tween.Scale(bitisPaneli, Vector3.zero, 0.28f, Ease.InBack).OnComplete(this, t => t.bitisEkrani.gameObject.SetActive(false));
        }

        void Devam()
        {
            BitisiKapat();
            var l = BolumListesi.Ornek;
            bool son = l == null || bolumNo + 1 >= l.bolumler.Length;
            if (son) { HaritayaDon(); return; }
            bolumNo++;
            KayitBolumYaz();
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.4f);
            yonetici.Kur(Veri);
            BolumeGec(true);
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
