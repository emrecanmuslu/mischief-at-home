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
    /// Gerçek AdMob birimleri yalnız yayın (Development Build kapalı) derlemesinde; öbür durumda Google'ın test birimleri.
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
        static void Sifirla() { basladi = hazir = false; Ag = new AdMobAgi(); seviyeSayaci = 0; sonGecis = -999f; Gosteriyor = false; OdulluYuklendi = null; yenidenSira = 0; odulluYukleniyor = false; yenidenTw = default; gecisSira = 0; gecisYukleniyor = false; gecisTw = default; }

        /// İzin adımı (Baslat) çalıştı mı? İlk oturumda 1. seviye bitince çalışır (A3, ilk oturum).
        public static bool Basladi => basladi;

        /// Bir kez: izin bilgisi güncellenir, gerekirse form gösterilir (iOS'ta AdMob'un IDFA mesajı da bu formla gelir), sonra
        /// reklamlar yüklenir. A3 (2026-12-22, ilk oturum + yayın uyumluluğu): ilk açılışta yaş kapısından sonra değil, 1. seviye
        /// bitince çağrılır (OyunAkisi.IlkOturum); 13 yaş altında form ve izleme penceresi hiç gösterilmez (yalnız çocuk işaretli
        /// istek, izin bilgisi izin veriyorsa). 'bitti': form kapandı / gerekmedi / izin bilgisi 6 sn'de gelmezse beklemeden (ağsız açılış akışı tıkamasın).
        public static void Baslat() => Baslat(null);
        public static void Baslat(Action bitti)
        {
            if (basladi) { bitti?.Invoke(); return; }
            basladi = true;
            bool cagrildi = false, guncellendi = false;
            void Bitti() { if (cagrildi) return; cagrildi = true; bitti?.Invoke(); }
            // yalnız izin bilgisi hiç gelmezse (ağ asılı) bekleme kesilir; form açıkken süre işlemez
            if (bitti != null) Tween.Delay(6f, () => { if (!guncellendi) Bitti(); }, useUnscaledTime: true);
            bool cocuk = YasKapisi.Cocuk;
            // izin bilgisi tek yerden (VeriIzni, A3d): yaş kapısından sonra Firebase için arayüzsüz güncellenmiş olabilir; olmadıysa şimdi
            VeriIzni.Guncelle(() =>
            {
                guncellendi = true;
                if (cocuk) { if (ConsentInformation.CanRequestAds()) Kur(); Bitti(); return; } // 13 altı: pencere yok
                ConsentForm.LoadAndShowConsentFormIfRequired(formHata =>
                {
                    if (formHata != null) Debug.LogWarning("[Reklam] izin formu: " + formHata.Message);
                    VeriIzni.Uygula(); // form cevabı (TCF) Firebase izinlerine de yansır
                    if (ConsentInformation.CanRequestAds()) Kur();
                    Bitti();
                });
            });
            // ÖNCEKİ AÇILIŞTAN izin varsa beklemeden başla (bu oturumdaki erken güncelleme sayılmaz: ilk oturumda reklam SDK'sı
            // izin formu / izleme penceresinden önce başlamasın)
            if (VeriIzni.OncekiAcilistanIzin) Kur();
        }

        static void Kur()
        {
            if (hazir) return;
            hazir = true;
            Ag.Baslat(YasKapisi.Cocuk, () => { OdulluYukle(); GecisYukle(); });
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
            Ag.GecisGoster(() => { Kapandi(); GecisYukle(); sonra?.Invoke(); });
        }

        /// Reklamsız satın alındı: hazır bekleyen geçiş reklamı bırakılır.
        public static void ReklamsizOldu() => Ag.GecisBirak();

        /// Reklamsız yetkisi mağazada artık yok (iade vb.): geçiş reklamı yeniden yüklenir.
        public static void ReklamsizBitti() => GecisYukle();

        static void Kapandi() { Gosteriyor = false; SesKis(false); }
        static void SesKis(bool reklam) => AudioListener.pause = reklam;
    }
}
