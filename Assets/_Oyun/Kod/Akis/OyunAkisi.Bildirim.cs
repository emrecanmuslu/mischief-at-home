using System;
using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// OyunAkisi parçası: yerel geri çağırma bildirimleri (2026-12-16 planı). Adaylar oyunun gerçek durumundan çıkar
    /// (takvim, seri, sandık, ev, teklif, uzun süre gelmeyen); Bildirimler günde bire süzer ve planlar.
    /// İzin kartı 5. seviyeden sonra, ilk hediye takviminin ardından (kendi keçe kartımız → sistem izni); Ayarlar'da "Bildirimler" satırı.
    /// Bildirime basılarak açılınca ilgili ekran açılır (takvim, sandık, ev).
    public partial class OyunAkisi
    {
        KeceDugme ayarBildirimDugmesi; TMP_Text ayarBildirimYazi;
        const int BildirimIzinSeviye = 5; // A3 ilk oturum (2026-12-22): 5. seviye sonunda, ilk hediyenin hemen ardından

        void BildirimBaslat()
        {
            OyunSaatiOgren();
            if (Bildirimler.Acik) { Bildirimler.Baslat(); Bildirimler.Temizle(); Tween.Delay(this, 3f, a => a.BildirimleAcildi(), useUnscaledTime: true); }
            BildirimSatiriKur();
        }

        void OnApplicationQuit() => BildirimPlanla();
        void BildirimDurum(bool durdu)
        {
            if (durdu) { BildirimPlanla(); return; }
            if (!Bildirimler.Acik) return;
            Bildirimler.Temizle();
            BildirimleAcildi();
        }

        void BildirimPlanla()
        {
            if (!Bildirimler.Acik) return;
            try { Bildirimler.Planla(BildirimAdaylari()); } catch (Exception e) { Debug.LogWarning("[Bildirim] " + e.Message); }
        }

        /// Oyuncunun genelde oynadığı saat (açılış saatlerinin kayan ortalaması; ilk değer 19:00). Bildirimler bu saate kurulur.
        static float OyunSaati => Kayit.GetFloat("bildirim.saat", 19f);
        static void OyunSaatiOgren()
        {
            float h = DateTime.Now.Hour + DateTime.Now.Minute / 60f;
            if (h < 9f || h > 21.5f) return; // gece oturumları saati bozmasın
            Kayit.SetFloat("bildirim.saat", Mathf.Lerp(OyunSaati, h, 0.3f));
        }

        static DateTime GunSaat(int gunSonra) => DateTime.Now.Date.AddDays(gunSonra).AddHours(Mathf.Clamp(OyunSaati, 10f, 21f));

        List<Bildirimler.Aday> BildirimAdaylari()
        {
            var l = new List<Bildirimler.Aday>();
            void Ekle(DateTime z, string tur, int onc, string baslik, string[] metinler)
                => l.Add(new Bildirimler.Aday { zaman = z, tur = tur, oncelik = onc, baslik = baslik, metin = metinler[(Bugun + l.Count) % metinler.Length] });

            bool bugunAlindi = GunTarih == Bugun;
            // seri bozulacak: seri var, bugün alınmadı → bugün 19:00 (oyun saatinden önce değilse)
            if (!bugunAlindi && GunSira > 0 && !SaatGeri)
                Ekle(DateTime.Now.Date.AddHours(19), "takvim", 5, Dil.T("bildirim.seriBaslik", "Serin bozulmasın!"), BildirimSeri);
            // takvim: yarınki hediye
            Ekle(GunSaat(1), "takvim", 4, Dil.T("bildirim.takvimBaslik", "Hediyen hazır!"), BildirimTakvim);
            // sandık açılabilir
            if (SandikHazir) Ekle(GunSaat(1), "sandik", 3, Dil.T("bildirim.sandikBaslik", "Yıldız sandığı dolu!"), BildirimSandik);
            // ev: yeni oda açıldı (Evim'e bakılmadı) — alınabilir eşyadan önce
            if (EvListesi.Ornek != null && Ev.YeniOdaVar)
                Ekle(GunSaat(1), "ev", 3, Dil.T("bildirim.evOdaBaslik", "Yeni oda açıldı!"), BildirimEvOda);
            // ev: alınabilir eşya
            if (EvListesi.Ornek != null && Ev.AlinabilirSayi() > 0)
                Ekle(GunSaat(2), "ev", 2, Dil.T("bildirim.evBaslik", "Evine yeni eşya!"), BildirimEv);
            // teklif bitiyor: son 6 saat
            long bas = UzunOku(KTeklifBasla);
            if (TeklifEtkin && bas > 0)
            {
                var bitis = DateTimeOffset.FromUnixTimeSeconds(bas + TeklifSaat * 3600L - 6 * 3600L).LocalDateTime;
                if (bitis > DateTime.Now) Ekle(bitis, "teklif", 1, Dil.T("bildirim.teklifBaslik", "Fırsat bitiyor"), BildirimTeklif);
            }
            // uzun süre gelmeyen: 3, 7, 14, 30. gün
            foreach (int g in new[] { 3, 7, 14, 30 }) Ekle(GunSaat(g), "donus", 0, Dil.T("bildirim.donusBaslik", "Ev çok sessiz…"), BildirimDonus);
            return l;
        }

        static string[] BildirimSeri => new[] {
            Dil.T("bildirim.seri1", "Bugünkü hediyeni almadın, serin bozulmak üzere!"),
            Dil.T("bildirim.seri2", "Takvimde bir kutu seni bekliyor. Gün bitmeden gel!") };
        static string[] BildirimTakvim => new[] {
            Dil.T("bildirim.takvim1", "Bugünün hediye kutusu hazır. Gel aç!"),
            Dil.T("bildirim.takvim2", "Anne evden çıktı… fırsat bu fırsat!"),
            Dil.T("bildirim.takvim3", "Yeni günün ipucu kutusu seni bekliyor."),
            Dil.T("bildirim.takvim4", "Kedi yine kanepede uyuyor. Uyandıralım mı?") };
        static string[] BildirimSandik => new[] {
            Dil.T("bildirim.sandik1", "Yıldız sandığın doldu, açılmayı bekliyor!"),
            Dil.T("bildirim.sandik2", "Sandıkta ipucu ve yıldız var. Hadi aç!") };
        static string[] BildirimEvOda => new[] {
            Dil.T("bildirim.evOda1", "Evinde yeni bir oda açıldı. Hadi döşeyelim!"),
            Dil.T("bildirim.evOda2", "Boş bir oda seni bekliyor. İlk eşyayı sen seç!") };
        static string[] BildirimEv => new[] {
            Dil.T("bildirim.ev1", "Yıldızların yetiyor: evine yeni bir eşya al!"),
            Dil.T("bildirim.ev2", "Oda biraz boş duruyor. Süsleyelim mi?") };
        static string[] BildirimTeklif => new[] {
            Dil.T("bildirim.teklif1", "Başlangıç paketi birkaç saat sonra kalkıyor.") };
        static string[] BildirimDonus => new[] {
            Dil.T("bildirim.donus1", "Ev çok sessiz… biraz yaramazlık zamanı!"),
            Dil.T("bildirim.donus2", "Baba yine kanepede uyuyakaldı. Fırsatı kaçırma!"),
            Dil.T("bildirim.donus3", "Yeni yaramazlıklar seni bekliyor."),
            Dil.T("bildirim.donus4", "Anne mutfakta, kimse bakmıyor… gel!") };

        /// Bildirime basılarak açıldıysa ilgili ekran (menü hazır olunca).
        void BildirimleAcildi()
        {
            var tur = Bildirimler.AcanTur(); if (string.IsNullOrEmpty(tur)) return;
            Tween.Delay(this, 1.2f, a =>
            {
                if (!a.MenuSakin) return; // bildirimle açılsa da yalnız sakin ana menüde (geçiş, kart, pano yokken)
                if (tur == "takvim") a.TakvimAc();
                else if (tur == "sandik") a.SandikAc();
                else if (tur == "ev") a.EvimAc();
            }, useUnscaledTime: true);
        }

        /// 5. seviyeden sonra bir kez (reddederse 7 gün sonra bir kez daha): kendi kartımız, "Evet" → sistem izni. Kapanınca devam.
        bool BildirimIzniSor(Action devam)
        {
            if (!Bildirimler.SorulmaliMi) DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.BildirimIzni);
            if (acik < BildirimIzinSeviye || !Bildirimler.SorulmaliMi || TeklifKarti.Acik) return false;
            // ortak pencere sırası (mobil test 3): ara/oturum sınırı tutmazsa ertelenir, sonraki bölüm geçişinde yeniden sorulur
            if (!DiyalogSirasi.Izin(DiyalogSirasi.Tur.BildirimIzni)) return false;
            DiyalogSirasi.Gosterildi(DiyalogSirasi.Tur.BildirimIzni);
            TeklifKarti.Ac(Dil.T("bildirim.izinYarin", "Yarın yeni hediye var. Haber verelim mi?"), Dil.T("bildirim.izinEvet", "Evet, haber ver"), 20f, evet =>
            {
                if (!evet) { Bildirimler.Reddetti(); devam?.Invoke(); return; }
                StartCoroutine(Bildirimler.IzinIste(_ => { AyarYazilari(); devam?.Invoke(); }));
            });
            return true;
        }

        /// Ayarlar'a "Bildirimler: Açık/Kapalı" satırı: Titreşim satırının kopyası, en alta.
        void BildirimSatiriKur()
        {
            if (ayarTitresimDugmesi == null || ayarBildirimDugmesi != null) return;
            var g = Instantiate(ayarTitresimDugmesi.gameObject, ayarTitresimDugmesi.transform.parent);
            g.name = "BildirimSatiri";
            ayarBildirimDugmesi = g.GetComponent<KeceDugme>();
            ayarBildirimYazi = g.transform.Find("Yazi")?.GetComponent<TMP_Text>();
            if (ayarBildirimSimge != null && g.transform.Find("Simge")?.GetComponent<UnityEngine.UI.Image>() is UnityEngine.UI.Image sim) sim.sprite = ayarBildirimSimge; // titreşim simgesi kalmasın
            var dil = g.GetComponentsInChildren<DilYazi>(true); foreach (var d in dil) Destroy(d); // kopyanın sabit çevirisi yazımızı ezmesin
            if (ayarBildirimDugmesi != null) ayarBildirimDugmesi.tiklandi.AddListener(() => Bildirimler.Degistir(this, AyarYazilari));
        }

        void BildirimSatiriYaz()
        {
            if (ayarBildirimDugmesi == null) return;
            // 13 yaş altında bildirim yok: satır da görünmez (2026-12-16)
            ayarBildirimDugmesi.gameObject.SetActive(!YasKapisi.Cocuk);
            if (YasKapisi.Cocuk) return;
            var r = (RectTransform)ayarBildirimDugmesi.transform;
            bool izinVar = ayarReklamIzinDugmesi != null && ayarReklamIzinDugmesi.gameObject.activeSelf;
            r.anchoredPosition = new Vector2(r.anchoredPosition.x, izinVar ? -612f : -484f);
            if (ayarBildirimYazi != null) ayarBildirimYazi.text = Bildirimler.Acik ? Dil.T("ayarlar.bildirimAcik", "Bildirimler: Açık") : Dil.T("ayarlar.bildirimKapali", "Bildirimler: Kapalı");
        }
    }
}
