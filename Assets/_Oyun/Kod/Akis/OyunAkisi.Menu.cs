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
        // ---- ana menü penceresi: canlı oda (kullanıcı kararı 2026-12-14: simge yerine oyunun kendi odası)
        // Menüde kaldığın seviyenin odası kurulur (çocuk durur, kimse oynamaz), ev kamerası pencere boyunda küçük bir dokuya
        // çizer ve kendi kendine gezinir; son işlem kapalı. Menüden çıkınca doku bırakılır, kamera ekrana döner.
        RenderTexture pencereDoku; bool pencereAcik; BolumVerisi pencereVeri;
        void PencereCanli(bool ac)
        {
            if (pencereResim == null || dunyaKamera == null) return;
            if (!ac)
            {
                if (!pencereAcik) return;
                pencereAcik = false; dunyaKamera.targetTexture = null;
                if (kameraMenude) { dunyaKamera.cullingMask = 0; var ek0 = dunyaKamera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); if (ek0 != null) ek0.renderShadows = false; }
                return;
            }
            var l = BolumListesi.Ornek; if (l == null || l.bolumler.Length == 0) return;
            var v = l.bolumler[Mathf.Clamp(acik, 0, l.bolumler.Length - 1)];
            // oynanmış (dağınık) oda değil, temiz kurulum; odanın varlıkları Addressables'tan yüklenince (Revize 4; açılışta stüdyo
            // logosunun altında biter). Bu arada menüden bölüme geçildiyse pencere odası kurulmaz.
            if (pencereVeri != v || yonetici.Veri != v)
            {
                pencereVeri = v;
                BolumVarliklari.Hazirla(v, () => { if (pencereAcik && pencereVeri == v && !yonetici.Oynaniyor) yonetici.Kur(v); });
            }
            var rr = pencereResim.rectTransform.rect;
            int w = Performans.Dusuk ? 480 : 640, h = Mathf.Clamp(Mathf.RoundToInt(w * Mathf.Max(0.3f, rr.height / Mathf.Max(1f, rr.width))), w / 2, w * 2);
            if (pencereDoku == null || pencereDoku.height != h || pencereDoku.width != w)
            {
                if (pencereDoku != null) { pencereDoku.Release(); Destroy(pencereDoku); }
                pencereDoku = new RenderTexture(w, h, 24, RenderTextureFormat.Default) { name = "PencereDoku", antiAliasing = Performans.Dusuk ? 1 : 2 }; // düşük kademe: 480 px, MSAA yok, gölge yok
            }
            pencereAcik = true;
            if (pencereKamYazi != null && evKamerasi != null) pencereKamYazi.text = evKamerasi.kameraAdi; // kamera adları zaten büyük harf, çevrili
            pencereResim.texture = pencereDoku; pencereResim.color = Color.white;
            dunyaKamera.targetTexture = pencereDoku;
            if (asilMaske != 0) dunyaKamera.cullingMask = asilMaske;
            var ek = dunyaKamera.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); if (ek != null) ek.renderShadows = asilGolge && !Performans.Dusuk;
            if (evKamerasi != null) { evKamerasi.kontrol = false; evKamerasi.gezin = true; }
        }

        void MenuGoster(bool menu)
        {
            BildirimKapat();
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(menu);
            Muzik.Menu(menu);
            Performans.OyunDurumu(!menu);
            if (!menu) PencereCanli(false);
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

        /// Seviye bitmeden menüye/haritaya dönülüyorsa "level_quit" ölçülür (bitiş panosundan dönüş sayılmaz).
        void TerkOlc()
        {
            if (bolumEkrani != null && bolumEkrani.gameObject.activeSelf && (bitisEkrani == null || !bitisEkrani.gameObject.activeSelf))
                Analiz.SeviyeTerk(bolumNo + 1, Mathf.RoundToInt(bolumSure), seviyeKaza);
        }

        void AnaEkranaDon(bool ilk = false)
        {
            if (!ilk) TerkOlc();
            MenuGoster(true);
            PencereCanli(true);
            OynaYazisi();
            yildizSayisi.text = yildiz.ToString(); AnaIpucuYaz();
            KalpleriGoster();
            GunlukMenuYenile();
            EvYeniOdaKontrol(); // seviye ilerleyince açılan oda: bir kez bildirim, kartta rozet
            anaEkran.gameObject.SetActive(true);
            Getir(anaEkran, ilk ? 0.25f : 0.45f);
            KilidiAc(0.4f);
            Tween.Delay(this, ilk ? 1.0f : 0.8f, a => { if (a.anaEkran.gameObject.activeSelf) a.MenuOtomatikPano(ilk); }, useUnscaledTime: true);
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
        void HaritayaGec()
        {
            if (Mesgul()) return;
            if (harita == null) { Dokunma.Kilitli = false; SeviyeSec(acik); return; }
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            Tween.Delay(this, 0.2f, t => { t.PencereCanli(false); t.HaritaAc(); }, useUnscaledTime: true);
        }

        /// Seviyeden (Ev / durdur / son seviye) haritaya dönüş.
        void HaritayaDon()
        {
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
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => { if (harita.gameObject.activeSelf) anaEkran.gameObject.SetActive(false); });
            AlbumRozetYenile();
            harita.Goster(acik, YildizOku, OnizlemeSimgesi);
            Getir((RectTransform)harita.transform, 0f);
            KilidiAc(0.4f);
            if (puanBekliyor) Tween.Delay(this, 0.8f, a => { if (a.harita.gameObject.activeSelf && !a.PanoAcikMi) a.PuanSor(); }, useUnscaledTime: true);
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
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            // Revize 4: bölümün odası ve eşyaları Addressables'tan yüklenir; menü çıkış animasyonu (0,25 sn) sürerken yüklenir,
            // ikisi de bitince oyuna geçilir (yükleme uzarsa menü/harita kadrajı ekranda kalır, siyah kare yok)
            var v = Veri; bool sureBitti = false, kuruldu = false;
            void Devam()
            {
                if (!sureBitti || !kuruldu) return;
                MenuGoster(false);
                if (kameraFiltresi != null) kameraFiltresi.Parazit(0.4f);
                if (evKamerasi != null) evKamerasi.MerkezeDon(true);
                BolumeGec(true);
            }
            BolumVarliklari.Hazirla(v, () => { if (Veri != v) return; yonetici.Kur(v); kuruldu = true; Devam(); });
            Tween.Delay(this, 0.25f, () => { sureBitti = true; Devam(); }, useUnscaledTime: true);
        }

        void KalpleriGoster()
        {
            for (int i = 0; i < kalpler.Length; i++) kalpler[i].color = new Color(1, 1, 1, i < can ? 1f : 0.35f);
            if (canSayisi != null) canSayisi.text = can.ToString();
        }
    }
}
