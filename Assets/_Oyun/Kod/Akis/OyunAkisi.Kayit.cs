using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası (2026-12-16 mimari ayrıştırma): Yerel ilerleme kaydı (seviye, yıldız, ipucu) — Kayit servisi üstünden.
    public partial class OyunAkisi
    {
        // ---------------- yerel kayıt (bölüm, en iyi yıldızlar) ----------------
        const string KayitBolum = "kayit.bolum", KayitYildiz = "kayit.yildiz.", KayitAcik = "kayit.acik", KayitIpucu = "kayit.ipucu", KayitBonus = "kayit.bonus.";

        /// Yıldız anahtarı seviyenin kimliğine (veri adı) bağlı: seviyeler yeniden sıralanınca yıldızlar kaymaz.
        static string YildizAnahtar(int i)
        {
            var l = BolumListesi.Ornek;
            return l != null && i >= 0 && i < l.bolumler.Length && l.bolumler[i] != null ? KayitYildiz + l.bolumler[i].name : KayitYildiz + i;
        }
        static int YildizOku(int i) => Mathf.Clamp(Kayit.GetInt(YildizAnahtar(i), 0), 0, 3);

        // Dünya 1 yeniden yazıldı (2026-12-15, yeni 40 seviyelik plan): eski ilerleme tek sefer silinir (oyun yayımlanmadı).
        // ipucu ve tek seferlik ödül kayıtları silinmez.
        const string KayitSurum = "kayit.surum"; const int GuncelKayitSurum = 2;

        void KayitYukle()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            if (Kayit.GetInt(KayitSurum, 0) < GuncelKayitSurum)
            {
                for (int i = 0; i < n; i++) Kayit.DeleteKey(YildizAnahtar(i));
                Kayit.DeleteKey(KayitBolum); Kayit.DeleteKey(KayitAcik);
                Kayit.SetInt(KayitSurum, GuncelKayitSurum); Kayit.Save();
            }
            bolumNo = Mathf.Clamp(Kayit.GetInt(KayitBolum, 0), 0, Mathf.Max(0, n - 1));
            // açılan en son seviye: eski kayıtta yoksa son oynanan seviyeden
            acik = Mathf.Clamp(Mathf.Max(Kayit.GetInt(KayitAcik, 0), bolumNo), 0, Mathf.Max(0, n - 1));
            // seviyeler yeniden sıralanınca (yıldızlar veri adına bağlı) eski 'acik' sırası kayar: yıldızlı en ileri seviyenin
            // bir sonrakisi her zaman açık olur (2026-12-14)
            int enIleri = -1;
            for (int i = 0; i < n; i++) if (YildizOku(i) > 0) enIleri = i;
            acik = Mathf.Clamp(Mathf.Max(acik, enIleri + 1), 0, Mathf.Max(0, n - 1));
            Ev.AcikSeviye = acik + 1; // meta ev: oda Seviye N'de açılır
            ipucu = Mathf.Clamp(Kayit.GetInt(KayitIpucu, IlkIpucu), 0, 9999); // satın alınan/hediye ipucu üst sınırı aşar; sınır yalnız bedava kazançta
            YildizTopla();
        }

        void BulutYuklendi()
        {
            if (this == null) return;
            Ev.Yenile(); KayitYukle(); AnaIpucuYaz();
            AnaEkranaDon();
            Bildir(Dil.T("bulut.yuklendi", "İlerlemen buluttan yüklendi."));
        }

        void YildizTopla()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            yildiz = 0;
            for (int i = 0; i < n; i++) yildiz += YildizOku(i);
            Ev.Kazanilan = yildiz; // meta ev bakiyesi (harcanabilir = kazanılan + ek − harcanan)
            _ = SandikRekor; // sandık rekoru toplamla birlikte güncellenir
        }

        /// Bölüm bitti: en iyi yıldızı sakla; toplamda yalnız iyileşme sayılır. Kazanılan yeni yıldız sayısını döndürür.
        int KayitYildizYaz(int no, int kazanilan)
        {
            int eski = YildizOku(no);
            if (kazanilan <= eski) return 0;
            Kayit.SetInt(YildizAnahtar(no), kazanilan); Kayit.Save();
            return kazanilan - eski;
        }

        void KayitBolumYaz() { Kayit.SetInt(KayitBolum, bolumNo); Kayit.Save(); }

        /// Seviye bitti: bir sonraki seviye açılır (geri dönüp eski seviyeyi oynamak ilerlemeyi geri almaz).
        void AcikIlerlet()
        {
            var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 1;
            int yeni = Mathf.Clamp(bolumNo + 1, 0, n - 1);
            if (yeni <= acik) return;
            acik = yeni; Kayit.SetInt(KayitAcik, acik); Kayit.Save();
            Ev.AcikSeviye = acik + 1;
        }

        void IpucuKaydet() { Kayit.SetInt(KayitIpucu, ipucu); Kayit.Save(); AnaIpucuYaz(); }
        void AnaIpucuYaz() { if (anaIpucuSayisi != null) anaIpucuSayisi.text = ipucu.ToString(); }

        // ---- seviyenin ipucu durumu (denetim 2026-12-14): Baştan / kazadan sonra Tekrar ipucuyu sıfırlamaz. Aynı seviye
        // bitene ya da başka seviye başlayana kadar "ipucu kullanıldı" (ipucusuz yıldızı, +1 ipucu ödülü, sıralamanın +50'si) kalır;
        // ipucu o seviye için bir kez ödenir, yeniden başlatınca yeniden göstermek bedava. Uygulama kapansa da korunur.
        const string KIpucuSeviye = "ipucu.seviye", KIpucuOdendi = "ipucu.odendi", KIpucuOdul = "ipucu.odul.";

        /// Seviyeye giriş/yeniden deneme: başka seviyeyse ipucu durumu sıfırlanır, aynı seviyeyse korunur.
        void IpucuSeriBaslat()
        {
            var v = Veri; string ad = v != null ? v.name : bolumNo.ToString();
            if (Kayit.GetString(KIpucuSeviye, "") != ad)
            {
                Kayit.SetString(KIpucuSeviye, ad); Kayit.SetInt(KIpucuOdendi, 0); Kayit.Save();
            }
            ipucuOdendi = Kayit.GetInt(KIpucuOdendi, 0) == 1;
            yonetici.oncekiIpucu = ipucuOdendi;
        }

        /// Seviye bitti: sonraki deneme (Tekrar dahil) temiz başlar.
        void IpucuSeriBitir()
        {
            Kayit.DeleteKey(KIpucuSeviye); Kayit.SetInt(KIpucuOdendi, 0); Kayit.Save();
            ipucuOdendi = false;
        }
    }
}
