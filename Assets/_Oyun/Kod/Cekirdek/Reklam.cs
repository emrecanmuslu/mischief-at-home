using System;
using GoogleMobileAds.Ump.Api;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Reklam (kullanıcı kararı 2026-12-13): Google AdMob; ödüllü reklam (ipucu bitince "izle, +1 ipucu") ve seyrek geçiş reklamı.
    /// Geçiş reklamı (ilk oturum, 2026-12-15): 9. seviye bitmeden yok; en az 3 seviye ve 2 dakika arayla (kurulum gününde en az
    /// 6 seviye ve 3 dakika), yalnız bitiş ekranından sonraki geçişte; çözüm anını hiç bölmez. Karma kitle (yaş kapısı): 13 yaş altına çocuk işaretli, kişiselleştirilmemiş, en çok G dereceli reklam (ReklamAgi). Avrupa vb. için Google'ın izin formu (UMP) önce sorulur.
    /// "Reklamları kaldır" satın alındıysa (Magaza) geçiş reklamı gösterilmez; ödüllü reklam isteğe bağlı kalır.
    /// Gerçek AdMob birimleri yalnız mağaza (yayın) derlemesinde; editör, Development Build ve TEST derlemesinde (YARAMAZ_TEST_ARACLARI)
    /// Google'ın test birimleri (ReklamAgi, D-3 2026-12-22).
    /// Update yok; olaylar Unity ana iş parçacığına alınır.
    /// </summary>
    public static class Reklam
    {
        /// Reklamı yükleyip gösteren ağ (ReklamAgi.cs). Mediation gelince yalnız bu satır değişir.
        static IReklamAgi Ag = new AdMobAgi();
        const int GecisIlkSeviye = 9, GecisSeviyeAraligi = 3, GecisSeviyeAraligiIlkGun = 6;
        const float GecisSureAraligi = 120f, GecisSureAraligiIlkGun = 180f;
        const string KKurulum = "kurulum.gun";

        static int Bugun => (int)(DateTime.Now.Date.Ticks / TimeSpan.TicksPerDay);
        /// Kurulum günü (yerel gün numarası). Kayıt yoksa: önceki sürümden gelen oyuncu (oynanmış gün kaydı var) eski sayılır, yeni oyuncu bugün.
        public static int KurulumGunu
        {
            get
            {
                if (Kayit.HasKey(KKurulum)) return Kayit.GetInt(KKurulum);
                int g = Kayit.HasKey("oyun.sonGun") ? 0 : Bugun;
                Kayit.SetInt(KKurulum, g); Kayit.Save();
                return g;
            }
        }
        public static bool KurulumGunuMu => Bugun <= KurulumGunu;

        /// Geçiş kuralı (saf; denetim/simülasyon için ayrı): tamamlanan seviye sayısı, son reklamdan beri biten seviye ve geçen süre.
        public static bool KuralUyar(int tamamlanan, int sayac, float gecen, bool ilkGun) =>
            tamamlanan >= GecisIlkSeviye && sayac >= (ilkGun ? GecisSeviyeAraligiIlkGun : GecisSeviyeAraligi)
            && gecen >= (ilkGun ? GecisSureAraligiIlkGun : GecisSureAraligi);

        static bool basladi, hazir;
        static int seviyeSayaci;
        static float sonGecis = -999f;

        /// Tam ekran reklam açık: uygulama arka plana düşmüş sayılmaz (duraklatma panosu açılmasın).
        public static bool Gosteriyor { get; private set; }
        public static bool OdulluHazir => hazir && Ag.OdulluHazir;
        /// Ödüllü reklam yüklendi (ana iş parçacığında): açık pano (takvim) "2 katı al" düğmesini yeniden çizer (2026-12-14).
        public static event Action OdulluYuklendi;
        // ödüllü yükleme başarısızsa artan arayla yeniden denenir (10, 30, 60, 120 sn...); başarıda sıfırlanır
        static readonly float[] Yeniden = { 10f, 30f, 60f, 120f };
        static int yenidenSira; static bool odulluYukleniyor; static Tween yenidenTw;
        static int gecisSira; static bool gecisYukleniyor; static Tween gecisTw;
        /// Gizlilik seçenekleri düğmesi gerekli mi (Avrupa'da izin formu yeniden açılabilmeli)?
        public static bool GizlilikSecenegiVar =>
            basladi && ConsentInformation.PrivacyOptionsRequirementStatus == PrivacyOptionsRequirementStatus.Required;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { basladi = hazir = false; Ag = new AdMobAgi(); seviyeSayaci = 0; sonGecis = -999f; Gosteriyor = false; OdulluYuklendi = null; yenidenSira = 0; odulluYukleniyor = false; yenidenTw = default; gecisSira = 0; gecisYukleniyor = false; gecisTw = default; FormBekliyor = false; formAcik = false; IzinTamam = false; izinSonra.Clear(); FormUygun = null; }

        /// İzin adımı (Baslat) çalıştı mı? İlk oturumda 1. seviye bitince çalışır (A3, ilk oturum).
        public static bool Basladi => basladi;

        /// O1 (bağımsız inceleme 2026-12-22): izin formu (UMP; iOS'ta ATT de bu formla) şimdi açılmadı, sonraki uygun anda açılacak.
        /// İzin bilgisi 6 sn'de gelmeyip akış beklemeden sürdüyse ya da bilgi geldiğinde oyuncu bir seviyenin içindeyse form OYUN
        /// ORTASINDA açılmaz; bitiş panosunun Devam/Ev/Tekrar'ında (OyunAkisi.IzinAdimi) ya da menüye/haritaya dönüşte gösterilir.
        public static bool FormBekliyor { get; private set; }
        /// İzin süreci bitti (form kapandı / gerekmedi / 13 altı yolu). Oyun servisi sessiz girişi bundan sonra (O1).
        public static bool IzinTamam { get; private set; }
        /// Form şimdi açılabilir mi (oyuncu seviye oynamıyor, yükleme yok)? OyunAkisi atar; atanmazsa her zaman.
        public static Func<bool> FormUygun;
        static bool formAcik;
        static readonly System.Collections.Generic.List<Action> izinSonra = new();

        /// İzin süreci bitince bir kez çalışır (bittiyse hemen).
        public static void IzinSonra(Action a)
        {
            if (a == null) return;
            if (IzinTamam) { a(); return; }
            izinSonra.Add(a);
        }

        static void IzinTamamla()
        {
            if (IzinTamam) return;
            IzinTamam = true;
            var l = izinSonra.ToArray(); izinSonra.Clear();
            foreach (var a in l) a?.Invoke();
        }

        /// Bir kez: izin bilgisi güncellenir, gerekirse form gösterilir (iOS'ta AdMob'un IDFA mesajı da bu formla gelir), sonra
        /// reklamlar yüklenir. A3 (2026-12-22, ilk oturum + yayın uyumluluğu): ilk açılışta yaş kapısından sonra değil, 1. seviye
        /// bitince çağrılır (OyunAkisi.IlkOturum); yaş sınırı altında (YasKapisi.Cocuk) form ve izleme penceresi hiç gösterilmez
        /// (yalnız çocuk işaretli istek, izin bilgisi izin veriyorsa). 'bitti': form kapandı / gerekmedi / izin bilgisi 6 sn'de
        /// gelmezse beklemeden (ağsız açılış akışı tıkamasın). O1: süre dolduktan sonra gelen bilgi formu AÇMAZ (FormBekliyor).
        public static void Baslat() => Baslat(null);
        public static void Baslat(Action bitti)
        {
            if (basladi) { bitti?.Invoke(); return; }
            basladi = true;
            bool cagrildi = false, guncellendi = false, zamanAsimi = false;
            void Bitti() { if (cagrildi) return; cagrildi = true; bitti?.Invoke(); }
            // yalnız izin bilgisi hiç gelmezse (ağ asılı) bekleme kesilir; form açıkken süre işlemez
            if (bitti != null) Tween.Delay(6f, () => { if (!guncellendi) { zamanAsimi = true; Bitti(); } }, useUnscaledTime: true);
            // izin bilgisi tek yerden (VeriIzni, A3d): yaş kapısından sonra Firebase için arayüzsüz güncellenmiş olabilir; olmadıysa şimdi
            VeriIzni.Guncelle(() =>
            {
                guncellendi = true;
                if (YasKapisi.Cocuk) { if (ConsentInformation.CanRequestAds()) Kur(); IzinTamamla(); Bitti(); return; } // sınır altı: pencere yok
                // O1: akış beklemeden sürdüyse ya da oyuncu şu an seviyedeyse form oyunun ortasında açılmaz, sonraki uygun ana kalır
                bool ertele = zamanAsimi || (FormUygun != null && !FormUygun());
                if (ertele && ConsentInformation.ConsentStatus == ConsentStatus.Required) { FormBekliyor = true; Bitti(); return; }
                FormAc(Bitti);
            });
            // ÖNCEKİ AÇILIŞTAN izin varsa beklemeden başla (bu oturumdaki erken güncelleme sayılmaz: ilk oturumda reklam SDK'sı
            // izin formu / izleme penceresinden önce başlamasın)
            if (VeriIzni.OncekiAcilistanIzin) Kur();
        }

        /// Gerekirse izin formunu açar (gerekmiyorsa hemen döner); kapanınca izinler yazılır, reklam SDK'sı (izin verirse) başlar.
        static void FormAc(Action sonra)
        {
            formAcik = true;
            ConsentForm.LoadAndShowConsentFormIfRequired(formHata =>
            {
                formAcik = false;
                if (formHata != null) Debug.LogWarning("[Reklam] izin formu: " + formHata.Message);
                VeriIzni.Uygula(); // form cevabı (TCF) Firebase izinlerine de yansır
                if (ConsentInformation.CanRequestAds()) Kur();
                IzinTamamla();
                sonra?.Invoke();
            });
        }

        /// O1: bekletilen izin formu varsa şimdi açılır (uygun an: bitiş panosundan sonra, menüye/haritaya dönüş); kapanınca 'sonra'.
        /// Bekleyen yoksa 'sonra' hemen. Yaş bu arada sınır altına döndüyse form açılmaz.
        public static void BekleyenFormuGoster(Action sonra)
        {
            if (!FormBekliyor || formAcik) { sonra?.Invoke(); return; }
            FormBekliyor = false;
            if (YasKapisi.Cocuk) { if (ConsentInformation.CanRequestAds()) Kur(); IzinTamamla(); sonra?.Invoke(); return; }
            FormAc(sonra);
        }

        static void Kur()
        {
            if (hazir) return;
            hazir = true;
            Ag.Baslat(YasKapisi.Cocuk, () => { OdulluYukle(); GecisYukle(); });
        }

        /// O2 (bağımsız inceleme 2026-12-22): yaş durumu oturum içinde değişti (mağaza yaş sinyali sonradan geldi/değişti). Reklam
        /// SDK'sı kurulduysa istek yapılandırması (çocuk işareti, G/T, kişiselleştirme) yeni yaşla yeniden yazılır, eski
        /// yapılandırmayla yüklenmiş ödüllü/geçiş reklamı atılıp yeniden yüklenir. Kurulmadıysa bir şey gerekmez (Kur güncel yaşı okur).
        public static void YasDegisti()
        {
            if (!hazir) return;
            Ag.Yapilandir(YasKapisi.Cocuk);
            yenidenTw.Stop(); gecisTw.Stop(); yenidenSira = 0; gecisSira = 0;
            if (!odulluYukleniyor) OdulluYukle(); // yolda olan yükleme eski nesil sayılır, "olmadı" döner ve yeniden denenir
            if (!gecisYukleniyor) GecisYukle();
        }

        /// Gizlilik seçenekleri formu (Ayarlar'daki düğme).
        public static void GizlilikFormu() => ConsentForm.ShowPrivacyOptionsForm(h => { if (h != null) Debug.LogWarning("[Reklam] gizlilik formu: " + h.Message); VeriIzni.Uygula(); });

        // ---------------- ödüllü ----------------
        static void OdulluYukle()
        {
            if (!hazir || odulluYukleniyor) return;
            yenidenTw.Stop();
            odulluYukleniyor = true;
            Ag.OdulluYukle(oldu =>
            {
                odulluYukleniyor = false;
                if (!oldu)
                {
                    // ağ yok / doluluk yok: artan arayla yeniden dene (gerçek zamanla; oyun duraklasa da sayar)
                    float bekle = Yeniden[Mathf.Min(yenidenSira, Yeniden.Length - 1)]; yenidenSira++;
                    yenidenTw.Stop();
                    yenidenTw = Tween.Delay(bekle, OdulluYukle, useUnscaledTime: true);
                    return;
                }
                yenidenSira = 0;
                OdulluYuklendi?.Invoke();
            });
        }

        /// Ödüllü reklamı gösterir; bitince 'bitti' (sonuna dek izledi mi) çağrılır. Hazır değilse hemen false.
        public static void OdulluGoster(string yer, Action<bool> bitti)
        {
            Analiz.OdulluIstendi(yer, OdulluHazir);
            var once = bitti; bitti = izledi => { Analiz.OdulluBitti(yer, izledi); once?.Invoke(izledi); };
            if (!OdulluHazir) { bitti(false); OdulluYukle(); return; }
            Gosteriyor = true; SesKis(true);
            Ag.OdulluGoster(kazandi => { Kapandi(); OdulluYukle(); bitti(kazandi); });
        }

        // ---------------- geçiş ----------------
        /// O1 (kod incelemesi 2026-12-22): yüklenemezse ödüllüdeki gibi artan arayla yeniden denenir (bir kez başarısızlıkta
        /// oturum boyu geçiş reklamsız kalınmasın); bayatlamış reklam GecisDene'de yenilenir.
        static void GecisYukle()
        {
            if (!hazir || Magaza.Reklamsiz || gecisYukleniyor) return;
            gecisTw.Stop();
            gecisYukleniyor = true;
            Ag.GecisYukle(oldu =>
            {
                gecisYukleniyor = false;
                if (oldu) { gecisSira = 0; return; }
                float bekle = Yeniden[Mathf.Min(gecisSira, Yeniden.Length - 1)] * 2f; gecisSira++;
                gecisTw.Stop();
                gecisTw = Tween.Delay(bekle, GecisYukle, useUnscaledTime: true);
            });
        }

        /// Bir seviye bitti (bitiş ekranı): sayaç ilerler.
        public static void SeviyeBitti() => seviyeSayaci++;

        /// Bitiş ekranından sonraki geçişte çağrılır: kural uyarsa geçiş reklamı gösterilir, kapanınca 'sonra' çalışır;
        /// uymazsa 'sonra' hemen çalışır. tamamlanan: oyuncunun bitirdiği seviye sayısı (ilerleme; eski seviyeyi yeniden oynamak saymaz).
        public static void GecisDene(int tamamlanan, Action sonra)
        {
            bool uygun = !Magaza.Reklamsiz && KuralUyar(tamamlanan, seviyeSayaci, Time.realtimeSinceStartup - sonGecis, KurulumGunuMu)
                         && hazir && Ag.GecisHazir;
            if (!uygun)
            {
                if (hazir && !Magaza.Reklamsiz && !Ag.GecisHazir) GecisYukle(); // bayat ya da hiç yüklenmemiş: sonraki fırsata hazır olsun
                sonra?.Invoke(); return;
            }
            seviyeSayaci = 0; sonGecis = Time.realtimeSinceStartup;
            Analiz.GecisGosterildi(tamamlanan);
            Gosteriyor = true; SesKis(true);
            // R9 (2026-12-26): reklam açılırken ve kapatma dokunuşunun ardından 0,35 sn oyun düğmeleri kilitli: reklam ekrana gelene
            // dek ya da kapatma (X) dokunuşu Unity'ye geçerse alttaki düğmeye (Sonraki, Harita) yanlışlıkla basılmasın.
            bool kilitBizden = !Dokunma.Kilitli; if (kilitBizden) Dokunma.Kilitli = true;
            Ag.GecisGoster(() =>
            {
                Kapandi(); GecisYukle();
                Tween.Delay(0.35f, () => { if (kilitBizden) Dokunma.Kilitli = false; sonra?.Invoke(); }, useUnscaledTime: true);
            });
        }

        /// Reklamsız satın alındı: hazır bekleyen geçiş reklamı bırakılır.
        public static void ReklamsizOldu() => Ag.GecisBirak();

        /// Reklamsız yetkisi mağazada artık yok (iade vb.): geçiş reklamı yeniden yüklenir.
        public static void ReklamsizBitti() => GecisYukle();

        static void Kapandi() { Gosteriyor = false; SesKis(false); }
        static void SesKis(bool reklam) => AudioListener.pause = reklam;
    }
}
