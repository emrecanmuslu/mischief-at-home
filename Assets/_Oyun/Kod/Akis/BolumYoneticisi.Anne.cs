using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (2026-12-16 mimari ayrıştırma): anne geliyor sayacı.
    public partial class BolumYoneticisi
    {
        // ---------------- anne geliyor (sistem 8, Seviye 20, 2026-12-14) ----------------
        // Bölüm başında sayaç başlar (oyun zamanıyla: duraklatınca durur). Ekranda kamera rozetinin altında geri sayım, son 5 sn tık.
        // Süre bitince kapıda ayak sesleri ve kapı sesi; o ana dek kaza olmadıysa başarı (çocuğun o anki durumunun bitiş yazısıyla).
        // Oyalama hamleleri (sakla-ara, elma) çocuğun pastaya varışını geciktirir; arama boşa çıkınca çocuk somurtup anneyi bekler.
        bool anneAktif; float anneKalan, anneToplam; int anneSon;
        /// Dünya 1 süre uzatmasının anne sayacına uygulanmadığı bölüm (asset adı, kimlik; çevrilmez).
        const string AnneUzatmasiz = "Sv23";

        void AnneGuncelle()
        {
            if (!aktif) { anneAktif = false; if (kameraFiltresi != null) kameraFiltresi.AnneSayaci(-1); return; }
            anneKalan -= Time.deltaTime;
            int n = Mathf.Max(0, Mathf.CeilToInt(anneKalan));
            if (n != anneSon)
            {
                anneSon = n;
                if (kameraFiltresi != null) kameraFiltresi.AnneSayaci(n, 1f - Mathf.Max(0, n - 1) / Mathf.Max(1f, anneToplam)); // çubuk bu saniye boyunca bir sonrakine akar
                if (n > 0 && n <= 5) Ses.Cal(Ses.Tur.GeriSayim, 0.6f, 0.85f);
            }
            if (anneKalan <= 0f) AnneGeldi();
        }

        void AnneGeldi()
        {
            anneAktif = false;
            var d = durum;
            if (d != null && !string.IsNullOrEmpty(d.anneKaza) && EkSureSor(() => { anneKalan = EkSure; anneSon = -1; anneAktif = true; }, AnneGeldiDevam)) return;
            AnneGeldiDevam();
        }

        void AnneGeldiDevam()
        {
            var d = durum;
            if (d != null && !string.IsNullOrEmpty(d.anneKaza))
            {
                // anne bu durumda geldi (Seviye 30: izler hâlâ ortada): kapıda ayak sesleri, kapı açılır, sonra kaza
                var kp = Veri.anneYeri;
                for (int i = 0; i < 3; i++) Tween.Delay(this, i * 0.38f, t => Ses.Cal3B(Ses.Tur.AdimAhsap, kp + Vector3.up * 0.2f, 1.6f, 0.8f, 18f));
                Tween.Delay(this, 1.2f, t =>
                {
                    if (t.kameraFiltresi != null) t.kameraFiltresi.AnneSayaci(-1);
                    if (!t.aktif || t.durum != d) return;
                    // anne kapıyı açıp girer (2026-12-15), çocuğa döner, başını sallayıp hımmflar; o anda kaza
                    float gir = AnneGelisi.Baslat(t.bolumKok, kp, t.cocuk.transform.position, kizgin: true);
                    t.cocuk.Dur(); t.cocuk.BakDon(kp);
                    Tween.Delay(t, gir, u => { if (u.aktif && u.durum == d) u.KazaYap(d.anneKaza); });
                });
                return;
            }
            AgirBitir(hemen: true);
            aktif = false; durum = null; Kilitle(); IpucuKapat(); sonucSuruyor = true;
            var kapi = Veri.anneYeri;
            // ayak sesleri kapıya yaklaşır, sonra kapı açılır (dünya sesi: kapının yerinden); yetişkin adımı, uyarı: çocuğun
            // ayak sesinden ~8 dB gür (Ses.Kazanc3B ayak sesini kısar, 2026-12-22)
            for (int i = 0; i < 3; i++) Tween.Delay(this, i * 0.38f, t => Ses.Cal3B(Ses.Tur.AdimAhsap, kapi + Vector3.up * 0.2f, 1.6f, 0.8f, 18f));
            cocuk.Dur(); cocuk.BalonGizle();
            cocuk.BakDon(kapi);
            if (evKamerasi != null) evKamerasi.SonucOdak(true);
            if (d != null && d.bitis != null && !string.IsNullOrEmpty(d.bitis.turkce)) BasariYazisi = d.bitis;
            // anne kapıyı açıp girer (2026-12-15), çocuğa döner ve memnun alkışlar; çocuk önce şaşırır, anne tepki verince sevinir
            Tween.Delay(this, 1.2f, t =>
            {
                float gir = AnneGelisi.Baslat(t.bolumKok, kapi, t.cocuk.transform.position, kizgin: false);
                Tween.Delay(t, 0.4f, u => u.cocuk.Saskin());
                Tween.Delay(t, gir + 0.3f, u => { u.cocuk.Sevin(); if (u.kameraFiltresi != null) u.kameraFiltresi.AnneSayaci(-1); u.Kutlayip(); });
            });
        }

        /// Varışta ebeveyn gelir (Durum.gelen, 2026-12-29, S70 "Tamir hediye": hediye hazır olunca baba gelmiyor, çocuk robotu yere
        /// atıyordu). Kapıda ayak sesleri, kapı açılır, ebeveyn (Karakterler/Baba ya da Anne) girip çocuğa döner ve memnun alkışlar;
        /// çocuk önce şaşırır, sonra sevinir. Elindeki hediye kucağında kalır (ElindekiniAt yok). Sonra kutlama ve başarı.
        void GelenGelir(Durum d)
        {
            AgirBitir(hemen: true);
            BasariYeriniKaydet(new Gecis { sonuc = Sonuc.Basari, esya = d.hedef });
            aktif = false; durum = null; Kilitle(); IpucuKapat(); sonucSuruyor = true;
            if (d.bitis != null && !string.IsNullOrEmpty(d.bitis.turkce)) BasariYazisi = d.bitis;
            var kapi = GelenKapisi();
            for (int i = 0; i < 3; i++) Tween.Delay(this, i * 0.38f, t => Ses.Cal3B(Ses.Tur.AdimAhsap, kapi + Vector3.up * 0.2f, 1.6f, 0.8f, 18f));
            cocuk.Dur(); cocuk.BalonGizle();
            cocuk.BakDon(kapi);
            if (evKamerasi != null) evKamerasi.SonucOdak(true);
            string kim = d.gelen;
            Tween.Delay(this, 1.2f, t =>
            {
                float gir = AnneGelisi.Baslat(t.bolumKok, kapi, t.cocuk.transform.position, kizgin: false, karakter: kim);
                Tween.Delay(t, 0.4f, u => u.cocuk.Saskin());
                Tween.Delay(t, gir + 0.3f, u => { u.cocuk.Sevin(); u.Kutlayip(); });
            });
        }

        /// Ebeveynin gireceği kapı: bölümün anneYeri; verilmediyse çocuğa en yakın kapı kanadı.
        Vector3 GelenKapisi()
        {
            if (Veri.anneYeri.sqrMagnitude > 0.01f) return Veri.anneYeri;
            var c = cocuk.transform.position; float en = float.MaxValue; var yer = c;
            foreach (var t in bolumKok.GetComponentsInChildren<Transform>())
                if (t.name == "KapiKanat" || t.name == "Kapi")
                {
                    var r = t.GetComponentInChildren<Renderer>(); var p = r != null ? r.bounds.center : t.position; p.y = c.y;
                    float m = (p - c).sqrMagnitude; if (m < en) { en = m; yer = p; }
                }
            return yer;
        }

        // bölüm başında eşyalar parlamaz (kullanıcı 2026-12-13): oyuncu neyin oynadığını kendi keşfeder; ipucu düğmesi yardım eder

        public void Durdur()
        {
            AgirBitir(hemen: true);
            aktif = false; durum = null;
            if (evKamerasi != null) evKamerasi.BaslangicTakipKapat();
            anneAktif = false; if (kameraFiltresi != null) kameraFiltresi.AnneSayaci(-1);
            // "+10 sn" teklifi açıkken bölüm kapanıyorsa (mola → Baştan/Harita, yeni bölüm kurulumu) kart da kalkar; karar
            // "hayır" döner ama bölüm artık etkin değil: kaza olmaz, durmuş zaman geri gelir (Revize 4b düzeltmesi)
            if (ekSureBekliyor) TeklifKarti.Kapat(); // yalnız bu bölümün ek süre kartı (menüdeki sandık/bildirim kartlarına dokunulmaz)
            ekSureBekliyor = false;
            Olaylar.Oldu -= OlayGeldi;
            Kilitle();
            IpucuKapat();
            Tween.StopAll(this);
            // sonuç dizisi yarıda kesildi (2026-12-26): gecikmiş sonuç panosu açılmaz; kaza fotoğrafının dondurduğu zaman çözülür
            sonucSuruyor = false; ZamaniCoz();
            if (cocuk != null) { cocuk.Dur(); cocuk.KollariUzat(false, 0f); cocuk.ilgiHedef = null; }
            if (evKamerasi != null) evKamerasi.SonucOdak(false);
        }

        void Kilitle() { foreach (var e in esyalar) if (e != null) e.Suruklenebilir = false; }
    }
}
