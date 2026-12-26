using System;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// OyunAkisi parçası — ilk oturum (A3, kullanıcı onayı 2026-12-22; rapor scratchpad ilk_oturum.md, yayın uyumluluğu kararları):
    /// 1. İlk açılışta menü yok: logo → yaş kapısı → doğrudan Seviye 1. İzin formu (Avrupa; iOS'ta AdMob IDFA mesajı da bu formla)
    ///    1. seviye bitince "Devam/Ev"de; 13 yaş altında form ve izleme penceresi hiç yok. Oyun servisi sessiz girişi de izinden sonra.
    /// 2. Evim köprüsü (3. seviye sonu, bir kez): Evim açılır, el işareti Düzenle → Ocak kartı → Al'ı gösterir; Ocak konunca
    ///    büyük düğme "OYNA · Seviye 4" olur, el onu gösterir.
    /// 3. İlk hediye (5. seviye sonu, bir kez): takvim seviye arasında açılır (AkisTakvimi), ardından bildirim izni kartı.
    /// 5. Seviye 8: ilk kazadan sonraki denemede ipucu kendiliğinden ve bedava; her 8'lik bölümün sonu ilk kez bitince görselsiz
    ///    kısa "Bölüm tamam!" kutlaması.
    /// (4. madde, ilk tekliflerin ertelenmesi: SandikIkiKat, EkSureIlkSeviye.)
    public partial class OyunAkisi
    {
        const string KEvKopru = "ilk.evKopru", KIlkHediye = "ilk.hediye", KS8Ipucu = "ilk.s8Ipucu";
        const int EvKopruSeviye = 2, IlkHediyeSeviye = 4, ZorSeviye = 7; // bolumNo (0 tabanlı): 3., 5., 8. seviye

        /// Henüz 1. seviye bitmedi (ilk açılış ya da 1. seviyede bırakılmış oyun).
        bool IlkAcilis => acik == 0 && YildizOku(0) <= 0;

        /// Logo bittikten sonra (Start).
        void IlkAcilisAkisi()
        {
            // O1 (bağımsız inceleme 2026-12-22): izin formu oyuncu bir seviyenin içindeyken / yükleme sürerken açılmaz (Reklam.FormBekliyor)
            Reklam.FormUygun = () => this != null && (yonetici == null || !yonetici.Aktif) && !YuklemeEkrani.Acik;
            if (!IlkAcilis) { AnaEkranaDon(ilk: true); YasKapisi.Sor(() => { YasSonrasi(); ReklamAcilista(); }); return; }
            // menüsüz: arka planda menü odası (yaş kapısı onun üstünde); cevaplanınca doğrudan Seviye 1
            MenuGoster(true);
            anaEkran.gameObject.SetActive(false); // sahnede etkin duruyor: ilk açılışta menü hiç görünmez
            YasKapisi.Sor(() => { YasSonrasi(); ReklamAcilista(); SeviyeSec(0); });
        }

        /// Yaş bilinince (A3d yayın uyumluluğu, rapor S7): satın alma servisi (RevenueCat) de yaş kapısından sonra başlar
        /// (Firebase'i YasKapisi başlatır). Sorulmuş yaşta açılışta hemen çalışır. D-2: iOS iCloud eşitlemesi de ancak şimdi
        /// (yaş sınırının üstünde).
        void YasSonrasi() { Magaza.Baslat(); BulutKayit.YasBelli(); }

        /// Açılışta reklam/izin: 13 altında (pencere yok) ya da 1. seviye daha önce bittiyse hemen; ilk oturumda 1. seviye bitince.
        void ReklamAcilista() { if (YasKapisi.Cocuk || !IlkAcilis) Reklam.Baslat(); }

        /// 1. seviye bitince (Devam/Ev/Tekrar; D-1: menüye/haritaya dönüşte de, MenuIzin): izin adımı henüz çalışmadıysa önce o
        /// (form gerekirse açılır), sonra 'sonra'. Çalıştıysa ama form bekletildiyse (O1: Reklam.FormBekliyor) önce o form.
        /// Oyun servisi sessiz girişi izin süreci BİTİNCE (form kapandı / gerekmedi; O1), 13 altında yok.
        void IzinAdimi(Action sonra)
        {
            if (!YasKapisi.Soruldu) { sonra?.Invoke(); return; }
            if (!girisIzinBekliyor) { girisIzinBekliyor = true; Reklam.IzinSonra(() => { if (this != null && !YasKapisi.Cocuk) Siralama.SessizGiris(); }); }
            if (Reklam.Basladi) { Reklam.BekleyenFormuGoster(() => { if (this != null) sonra?.Invoke(); }); return; }
            Reklam.Baslat(() =>
            {
                if (this == null) return;
                sonra?.Invoke();
            });
        }
        bool girisIzinBekliyor;

        /// D-1 + O1 (bağımsız inceleme 2026-12-22): menüye ya da haritaya dönüşte (Tekrar sonrası çıkış, kaza panosundan Ev,
        /// duraklatma menüsü) izin adımı hiç çalışmadıysa ya da form bekletildiyse, geçiş bitince bir kez denenir. İlk oturumda
        /// 1. seviye bitmeden (menüsüz akış) ve yaş bilinmeden çalışmaz.
        void MenuIzin()
        {
            if (!YasKapisi.Soruldu || IlkAcilis || (Reklam.Basladi && !Reklam.FormBekliyor)) return;
            Tween.Delay(this, 0.55f, a =>
            {
                bool menude = a.anaEkran.gameObject.activeSelf || (a.harita != null && a.harita.gameObject.activeSelf);
                if (!menude || YuklemeEkrani.Acik || Dokunma.Kilitli || a.PanoAcikMi) return; // bir sonraki dönüşte yeniden denenir
                a.IzinAdimi(null);
            }, useUnscaledTime: true);
        }

        // ===================================================== Seviye 8 ipucu =====================================================
        /// Seviye 8 (ilk oturumun en zoru): ilk kazadan sonraki denemede ipucu kendiliğinden ve bedava (bir kez, seviye bitmeden).
        bool ZorSeviyeIpucu()
        {
            if (bolumNo != ZorSeviye || seviyeKaza < 1 || YildizOku(bolumNo) > 0 || Kayit.GetInt(KS8Ipucu, 0) != 0) return false;
            Kayit.SetInt(KS8Ipucu, 1); Kayit.Save();
            bedavaIpucuVerildi = true;
            return true;
        }

        // ===================================================== Bölüm tamam =====================================================
        bool bolumKutlamaBekliyor; string bolumKutlamaAd;

        /// Bitiş panosu açılırken: bu seviye bir 8'lik bölümün sonuysa ve ilk kez bittiyse kutlama Devam/Ev'de gösterilir.
        void BolumKutlamaHazirla(bool ilkKez)
        {
            bolumKutlamaBekliyor = false; bolumKutlamaAd = null;
            var l = BolumListesi.Ornek; if (!ilkKez || l == null || l.gruplar == null) return;
            int son = -1;
            foreach (var g in l.gruplar)
            {
                son += Mathf.Max(0, g.adet);
                if (bolumNo == son) { bolumKutlamaBekliyor = true; bolumKutlamaAd = g.ad.ToString(); return; }
                if (son > bolumNo) return;
            }
        }

        /// Görselsiz kısa kutlama (~1,7 sn): keçe şerit "Bölüm tamam!" + bölümün adı, konfeti, alkış; sonra 'sonra'.
        void BolumKutlamasi(Action sonra)
        {
            if (!bolumKutlamaBekliyor) { sonra?.Invoke(); return; }
            bolumKutlamaBekliyor = false;
            var kok = new GameObject("BolumTamam", typeof(RectTransform)).GetComponent<RectTransform>();
            kok.SetParent(Mekanik.Katman, false); kok.anchorMin = Vector2.zero; kok.anchorMax = Vector2.one; kok.offsetMin = kok.offsetMax = Vector2.zero;
            var kf = new GameObject("Konfeti", typeof(RectTransform)).GetComponent<RectTransform>(); kf.SetParent(kok, false);
            var konf = kf.gameObject.AddComponent<KeceKonfeti>(); konf.adet = 60;
            var serit = Mekanik.Kece("Serit", kok, new Vector2(900, 300), Ay(a => a.hardal, Mekanik.KeceSari), 70);
            serit.anchoredPosition = new Vector2(0, 120);
            Mekanik.Yazi("Baslik", serit, new Vector2(820, 140), new Vector2(0, 40), 96, Color.white, Dil.T("bitis.bolumTamam", "Bölüm tamam!"));
            if (!string.IsNullOrEmpty(bolumKutlamaAd))
                Mekanik.Yazi("Ad", serit, new Vector2(800, 80), new Vector2(0, -78), 52, new Color(1f, 1f, 1f, 0.92f), bolumKutlamaAd);
            serit.localScale = Vector3.zero;
            Tween.Scale(serit, Vector3.one, 0.45f, Ease.OutBack, useUnscaledTime: true);
            Tween.PunchLocalRotation(serit, new Vector3(0, 0, 6f), 0.7f, 6, startDelay: 0.35f, useUnscaledTime: true);
            Tween.Delay(this, 0.15f, _ => { konf.Patlat(true); Ses.Cal(Ses.Tur.Konfeti, 0.7f); Ses.Cal(Ses.Tur.Basari, 0.8f); Titresim.Cal(Titresim.Tur.Basari); }, useUnscaledTime: true);
            Tween.Delay(this, 1.45f, _ =>
            {
                Tween.Scale(serit, Vector3.zero, 0.25f, Ease.InBack, useUnscaledTime: true);
                Tween.Delay(kok, 1.6f, k => Destroy(k.gameObject), useUnscaledTime: true); // konfeti yağmaya devam eder, sonra silinir
                sonra?.Invoke();
            }, useUnscaledTime: true);
        }

        // ===================================================== Evim köprüsü =====================================================
        bool evKopruAcik, evKopruDonus; ElIsaret evEl;

        static EvOdasi KopruOda() { var l = EvListesi.Ornek; return l != null && l.Sayi > 0 ? EvListesi.Oda(l.odalar[0]) : null; }
        static EvEsyasi KopruEsya(EvOdasi o) { if (o?.esyalar != null) foreach (var e in o.esyalar) if (e != null && e.capa) return e; return null; }
        bool KopruBitti { get { var o = KopruOda(); var e = KopruEsya(o); return o == null || e == null || Ev.Alindi(o, e); } }
        /// Köprüde eşya kondu: büyük düğme Düzenle değil OYNA olur.
        bool KopruOyna => evKopruAcik && KopruBitti;

        /// 3. seviye ilk kez bitince Devam'da (bir kez): yıldız yetiyorsa Evim açılır. Açıldıysa true (akış Evim'in OYNA'sıyla sürer).
        bool EvKopruAc()
        {
            if (bolumNo < EvKopruSeviye || bolumNo > IlkHediyeSeviye || Kayit.GetInt(KEvKopru, 0) != 0) return false;
            Ev.Kazanilan = yildiz; // ardışık Devam'da bitişte kazanılan yıldız Evim bakiyesine işlenmiş olsun
            var o = KopruOda(); var e = KopruEsya(o);
            if (o == null || e == null || !Ev.OdaAcik(o) || Ev.Alindi(o, e)) { Kayit.SetInt(KEvKopru, 1); Kayit.Save(); return false; }
            if (Ev.Harcanabilir < e.fiyat) return false; // yıldız yetmiyor: sonraki bitişte (en geç 5. seviye) yeniden bakılır
            // D-4 (bağımsız inceleme 2026-12-22): bayrak burada değil, köprü TAMAMLANINCA (eşya alındı) yazılır (EvKopruKapat); geri
            // tuşu köprüdeyken ana menüye değil oyuna (OYNA) götürür (EvGeri). Yarım kalırsa en geç 5. seviye sonuna dek yeniden açılır.
            evKopruAcik = true; evKopruDonus = false;
            MenuGoster(true);
            Dokunma.Kilitli = false;
            EvimAc();
            return true;
        }

        /// Evim ekranı kuruldu: köprüdeysek ilk odaya odaklanılır, kısa not.
        void EvKopruBasla()
        {
            if (!evKopruAcik) return;
            var o = KopruOda();
            for (int i = 0; i < evOdalari.Count; i++) if (evOdalari[i].Oda == o && i != evOdak) { EvOdakDegis(i); break; }
            Tween.Delay(this, 0.7f, a => { if (a.evKopruAcik && a.evEkran != null) a.EvBildir(Dil.T("ilk.evNot", "Yıldızlarınla evini döşe!")); }, useUnscaledTime: true);
        }

        void EvKopruKapat()
        {
            if (evKopruAcik && KopruBitti && Kayit.GetInt(KEvKopru, 0) == 0) { Kayit.SetInt(KEvKopru, 1); Kayit.Save(); } // D-4: köprü tamam
            evKopruAcik = false; evKopruDonus = false;
            if (evEl != null) { Destroy(evEl.gameObject); evEl = null; }
        }

        /// Her kare (yalnız Evim açıkken, EvMenuGuncelle): elin göstereceği yer adım adım.
        void EvKopruGuncelle()
        {
            if (!evKopruAcik || evEkran == null) return;
            if (evEl == null)
            {
                var og = surukleOgretici;
                evEl = ElIsaret.Kur(evEkran, og != null ? og.elResim.sprite : (EvS != null ? EvS.el : null),
                    og != null ? og.el.sizeDelta : new Vector2(170, 210), og != null ? og.el.pivot : new Vector2(0.3f, 1f));
            }
            evEl.transform.SetAsLastSibling();
            RectTransform hedef = null;
            var oda = KopruOda(); var esya = KopruEsya(oda); var odak = OdakOda;
            bool bekle = evKartpostal != null || KutuAcik || Dokunma.Kilitli || (dukkanPano != null && dukkanPano.Acik);
            if (bekle) hedef = null;
            else if (KopruBitti)
            {
                if (evDuzenModu)
                {
                    // eşya kondu: kısa sevinçten sonra genel görünüme dönülür, büyük düğme OYNA olur
                    if ((duzen == null || !duzen.Oturum) && !evKopruDonus)
                    {
                        evKopruDonus = true;
                        Tween.Delay(this, 1.1f, a => { if (a.evDuzenModu && a.evKopruAcik) a.EvPanoyaDon(); }, useUnscaledTime: true);
                    }
                }
                else hedef = evBuyukDugme;
            }
            else if (odak == null || odak.Oda != oda) hedef = null;
            else if (!evDuzenModu) hedef = evBuyukDugme;
            else if (duzen != null && duzen.Oturum) hedef = duzen.SeciliEsya == esya ? evEylemOnay : null;
            else if (evSekme != (int)esya.kategori)
            {
                foreach (var (k, _, _, t) in evSekmeler) if (t == (int)esya.kategori && k != null) { hedef = (RectTransform)k.transform; break; }
            }
            else if (katalogIcerik != null) hedef = katalogIcerik.Find("Kart_" + esya.kimlik) as RectTransform;
            evEl.Goster(hedef);
        }
    }
}
