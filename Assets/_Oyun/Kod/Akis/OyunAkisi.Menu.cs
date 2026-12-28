using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası (2026-12-16 mimari ayrıştırma): Ana ekran, dünya haritası, kalpler.
    public partial class OyunAkisi
    {
        // ---------------- Ana ekran ----------------
        /// Menü (ana ekran, harita) açıkken arkada 3B oda yerine duvar kâğıdı; dünya kamerası çizmez (pil/ısı).
        // ---- ana menü orta alanı (V2 "Bayraklı yay", kullanıcı kararı 2026-12-21): canlı 3B oda penceresi kalktı.
        // Menüde dünya kamerası hiçbir şey çizmez; bölümden menüye dönülünce oda da (geçiş bittikten sonra) kaldırılır ve
        // bölüm paketleri bırakılır: menüde ne oda çizilir ne bellekte durur. Bölüm her girişte zaten yükleme örtüsü altında kurulur.
        int menuNo;
        void MenuOdasiBosalt()
        {
            int no = ++menuNo;
            Tween.Delay(this, 0.6f, a =>
            {
                if (no != a.menuNo || !a.kameraMenude || YuklemeEkrani.Acik || a.yonetici == null || a.yonetici.Aktif) return;
                a.yonetici.Bosalt();
            }, useUnscaledTime: true);
        }

        /// Ana menünün flamaları ve yayı (ana ekran görünür olduktan sonra).
        void AnaFlamaGoster(bool ilk)
        {
            if (anaFlamalar == null) return;
            anaFlamalar.Goster(acik, YildizOku, ilk);
        }

        void MenuGoster(bool menu)
        {
            BildirimKapat();
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(menu);
            Muzik.Menu(menu);
            Performans.OyunDurumu(!menu);
            DunyaKameraMenu(menu);
            if (menu) MenuOdasiBosalt(); else menuNo++;
            if (evKamerasi != null) { evKamerasi.kontrol = !menu; if (menu) evKamerasi.gezin = false; }
        }

        /// Dünya kamerası menü kipi: hiçbir katmanı çizmez, gölge ve son işlem yok (menü, harita ve tam ekran yükleme örtüsü altında).
        void DunyaKameraMenu(bool menu)
        {
            if (dunyaKamera != null)
            {
                // kamera kapatılmaz ("No cameras rendering" + temizlenmeyen ekran): menüde hiçbir katmanı çizmez, gölge/son işlem yükü de olmaz
                if (asilMaske == 0) asilMaske = dunyaKamera.cullingMask;
                dunyaKamera.cullingMask = menu ? 0 : asilMaske;
                var ek = dunyaKamera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                if (ek != null) { if (menu && !kameraMenude) { asilSonIslem = ek.renderPostProcessing; asilGolge = ek.renderShadows; } ek.renderPostProcessing = !menu && asilSonIslem; ek.renderShadows = !menu && asilGolge; }
                kameraMenude = menu;
            }
        }

        /// Seviye bitmeden menüye/haritaya dönülüyorsa "level_quit" ölçülür (bitiş panosundan dönüş sayılmaz).
        void TerkOlc()
        {
            if (bolumEkrani != null && bolumEkrani.gameObject.activeSelf && (bitisEkrani == null || !bitisEkrani.gameObject.activeSelf))
                Analiz.SeviyeTerk(bolumNo + 1, Mathf.RoundToInt(bolumSure), seviyeKaza);
        }

        /// Y1 (kod incelemesi 2026-12-22): ana menüyü gizleyen gecikmeli geri çağrılar sürüm denetler. Menü bu arada yeniden
        /// açıldıysa (Bölümler/Evim açılırken hemen geri) eski geri çağrı menüyü gizlemez: boş ekranda kalınmaz.
        int menuSurum;
        void AnaEkraniGotur(bool haritaSarti = false)
        {
            if (!anaEkran.gameObject.activeSelf) return;
            int s = menuSurum;
            Gotur(anaEkran, () => { if (s == menuSurum && (!haritaSarti || harita == null || harita.gameObject.activeSelf)) anaEkran.gameObject.SetActive(false); });
        }

        void AnaEkranaDon(bool ilk = false)
        {
            menuSurum++;
            if (!ilk) { GecisPencereleriKapat(); TerkOlc(); }
            MenuGoster(true);
            OynaYazisi();
            YildizSayaclariYaz(); AnaIpucuYaz(); SeriSeritYaz();
            KalpleriGoster();
            GunlukMenuYenile();
            EvYeniOdaKontrol(); // seviye ilerleyince açılan oda: bir kez bildirim, kartta rozet
            anaEkran.gameObject.SetActive(true);
            AnaFlamaGoster(ilk);
            Getir(anaEkran, ilk ? 0.35f : 0.45f); // ilk: stüdyo logosunun kararması (0,35 sn) bitince başlar, ilk öğeler örtü altında kalmaz
            KilidiAc(0.4f);
            // flamanın açılış anı (tik dikilir / kilit düşer) sürerken kendiliğinden açılan pano biraz bekler
            float panoGecikme = (ilk ? 1.0f : 0.8f) + (anaFlamalar != null && anaFlamalar.KutlamaBekliyor ? 1.6f : 0f);
            Tween.Delay(this, panoGecikme, a => { if (a.anaEkran.gameObject.activeSelf && !YuklemeEkrani.Acik && !Dokunma.Kilitli) a.MenuOtomatikPano(ilk); }, useUnscaledTime: true); // bölüme geçiliyorsa (yükleme ekranı) pano açılmaz
            if (!ilk) MenuIzin(); // D-1/O1: izin adımı atlandıysa ya da form bekletildiyse menüde (açılışta yaş kapısı yolu kendisi başlatır)
        }

        /// Geçiş başlatan düğmelerde çift dokunma koruması: geçiş sürerken ikinci dokunuş yok sayılır.
        static bool Mesgul()
        {
            if (Dokunma.Kilitli) return true;
            Dokunma.Kilitli = true; return false;
        }
        void KilidiAc(float sonra) => Tween.Delay(this, sonra, () => Dokunma.Kilitli = false, useUnscaledTime: true);

        /// Oyna (2026-12-14, kullanıcı kararı): haritaya uğramadan kaldığın seviyeyi (açık olan bitmemiş seviye) başlatır;
        /// hepsi bittiyse haritayı açar. Bölümler düğmesi her zaman haritayı açar.
        /// Her seviyede en az bir yıldız var (yeniden sıralamadan sonra arada yıldızsız seviye kalabilir).
        bool HepsiBitti
        {
            get
            {
                var l = BolumListesi.Ornek; int n = l != null ? l.bolumler.Length : 0;
                if (n == 0) return false;
                for (int i = 0; i < n; i++) if (YildizOku(i) <= 0) return false;
                return true;
            }
        }
        void Oyna()
        {
            if (HepsiBitti) { HaritayaGec(); return; }
            SeviyeSec(OynanacakSeviye);
        }
        /// Oyna'nın açacağı seviye: açık son seviye bitmediyse o; bittiyse (yeniden sıralama sonrası) yıldızsız kalan ilk açık seviye.
        int OynanacakSeviye
        {
            get
            {
                if (YildizOku(acik) <= 0) return acik;
                for (int i = 0; i < acik; i++) if (YildizOku(i) <= 0) return i;
                return acik;
            }
        }
        void OynaYazisi() { if (oynaAltYazi != null) oynaAltYazi.text = HepsiBitti ? Dil.T("ana.hepsiBitti", "Hepsi bitti!") : Dil.F("ana.seviye", "Seviye {0}", OynanacakSeviye + 1); }

        // ---------------- Dünya haritası ----------------
        /// dunya ≥ 0: Bölümler o dünyanın yoluyla açılır (ana menüde flamaya dokunuş).
        void HaritayaGec() => HaritayaGec(-1);
        void HaritayaGec(int dunya)
        {
            if (Mesgul()) return;
            if (harita != null) harita.istenenDunya = dunya;
            if (harita == null) { Dokunma.Kilitli = false; SeviyeSec(acik); return; }
            AnaEkraniGotur();
            Tween.Delay(this, 0.2f, t => t.HaritaAc(), useUnscaledTime: true);
        }

        /// Seviyeden (Ev / durdur / son seviye) haritaya dönüş.
        void HaritayaDon()
        {
            GecisPencereleriKapat();
            TerkOlc();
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
            // ana menü açık kalmışsa (açılış canlandırması sırasında dokunuş vb.) haritanın arkasında görünüp üst üste binmesin
            AnaEkraniGotur(true);
            AlbumRozetYenile();
            harita.Goster(acik, YildizOku, OnizlemeSimgesi);
            YildizSayaclariYaz(); // üst sayaç seviye toplamı değil harcanabilir yıldız (ana ekran ve Evim ile aynı)
            Getir((RectTransform)harita.transform, 0f);
            KilidiAc(0.4f);
            MenuIzin(); // D-1/O1: izin adımı atlandıysa ya da form bekletildiyse haritada
            if (PuanBekliyor) Tween.Delay(this, 0.8f, a => { if (a.harita.gameObject.activeSelf && !a.PanoAcikMi) a.PuanSor(); }, useUnscaledTime: true);
        }

        /// Haritada sıradaki kilitli seviyenin önizleme simgesi (görev simgesi).
        static Sprite OnizlemeSimgesi(int i)
        {
            var l = BolumListesi.Ornek;
            return l != null && i >= 0 && i < l.bolumler.Length && l.bolumler[i] != null ? l.bolumler[i].gorevSimge : null;
        }

        void SeviyeSec(int no)
        {
            var l = BolumListesi.Ornek; if (l == null || l.bolumler.Length == 0) return;
            if (Mesgul()) return;
            bolumNo = Mathf.Clamp(no, 0, Mathf.Min(acik, l.bolumler.Length - 1));
            KayitBolumYaz();
            if (harita != null && harita.gameObject.activeSelf) Gotur((RectTransform)harita.transform, () => harita.gameObject.SetActive(false));
            AnaEkraniGotur();
            // Revize 4b: yükleme ekranı menünün üstüne gelir, varlıklar o sürede yüklenir, bölüm örtünün arkasında kurulur
            BolumeGir(true);
        }

        void KalpleriGoster()
        {
            for (int i = 0; i < kalpler.Length; i++) kalpler[i].color = new Color(1, 1, 1, i < can ? 1f : 0.35f);
            if (canSayisi != null) canSayisi.text = can.ToString();
        }
    }
}
