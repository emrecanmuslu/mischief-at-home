using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Yaramaz
{
    /// OyunAkisi parçası (Revize 4b, kullanıcı kararları 2026-12-20): bölüm başlangıç akışı. Menü, harita, bitişten "Devam"
    /// (sonraki bölüm, haritaya uğramadan) ve "Tekrar" aynı yoldan girer:
    ///   0,00 yükleme ekranı gelir (0,22 sn), varlıklar yüklenmeye başlar
    ///   0,24 örtü tam: menü/harita kapanır, bölüm arkada kurulur (gece bölümünde gece görüşü burada, anında)
    ///   ≥0,70 yükleme ekranı kalkar (yükleme uzarsa bitince); tek parazit + kamera geniş açıdan 0,5 sn içeri süzülür
    ///   +0,15 bölüm arayüzü gelir, +0,35 köşede "● Seviye N · Bölüm adı" etiketi (~1,5 sn), +0,30 plan anı başlar:
    ///   çocuk kameraya dönüp kıkırdar, hedefe uzanır (hedef yumuşak parlar, plan kartı o an açılır), +0,6 sn sonra oyun
    ///   başlar ("Hadi!": kart hafif zıplar + yumuşak ses). Daha önce yıldızla bitirilmiş bölümde plan anı kısa (yalnız uzanma).
    ///   2026-12-31: görev kartı plan anının başında ekranın ortasında açılır (oyun bekler), plan anı arkada oynar; kart en az
    ///   1,5 sn ortada durur, sonra yukarı kayıp yerine oturur ve oyun başlar (KartOrtadaAc / PlanSonu).
    ///   Plan anı sürerken ekrana dokunmak onu geçer. Mola → Baştan yükleme ekranısız aynı yoldan; kazadan sonra Yeniden dene
    ///   ayrı ve hızlı (YenidenDene).
    public partial class OyunAkisi
    {
        const float EnAzYukleme = 0.7f;
        int girisNo; bool planSuruyor; Tween planTw, planKartTw;

        /// Bölüme giriş (bolumNo seçili). yukleme: tam yükleme ekranı (aynı bölümü molada baştan alırken yok).
        void BolumeGir(bool yeniDeneme, bool yukleme = true)
        {
            var v = Veri; if (v == null) return;
            int no = ++girisNo;
            BildirimKapat();
            GecisPencereleriKapat(); // açık kalmış mola/kaza/bitiş panosu yeni denemeye taşınmaz (2026-12-26)
            Dokunma.Kilitli = true;
            PlanBitir();
            if (kameraFiltresi != null) kameraFiltresi.BolumEtiketiKapat();
            // geçiş boyunca eski bölüm durur: sayaç (ağır çekim, anne), teklif kartı, ipucu çalışmaz; yeni bölümünkiler Baslat'ta
            yonetici.Durdur();
            if (!yukleme)
            {
                BolumVarliklari.Hazirla(v, () =>
                {
                    if (no != girisNo || Veri != v) return;
                    yonetici.Kur(v);
                    BolumHazirla(v, yeniDeneme);
                    GirisBaslat(yeniDeneme, false);
                });
                return;
            }
            bool ortuldu = false, hazir = false;
            void Dene()
            {
                if (!ortuldu || !hazir || no != girisNo || Veri != v) return;
                // örtünün arkası: menü/harita/eski bölüm kapanır, yeni bölüm kurulur (kurulum hiç görünmez, madde 4)
                if (anaEkran.gameObject.activeSelf) anaEkran.gameObject.SetActive(false);
                if (harita != null && harita.gameObject.activeSelf) harita.gameObject.SetActive(false);
                if (bolumEkrani.gameObject.activeSelf) bolumEkrani.gameObject.SetActive(false);
                if (kazaEkrani.gameObject.activeSelf) { kazaEkrani.gameObject.SetActive(false); KazaHissi.FotoBuyukBirak(); }
                if (bitisEkrani.gameObject.activeSelf) bitisEkrani.gameObject.SetActive(false);
                MenuGoster(false);
                yonetici.Kur(v);
                BolumHazirla(v, yeniDeneme);
                // ipucu cümlesi okunabilsin (mobil test 2, 2026-12-21): en az okunma süresi ya da dokununca geç
                YuklemeEkrani.Bekle(EnAzYukleme, () => { if (no == girisNo) GirisBaslat(yeniDeneme, true); });
            }
            var g = Grup(bolumNo);
            YuklemeEkrani.Ac(menuArkaPlan, bolumNo + 1, g != null && g.ad != null ? g.ad.ToString() : null, g != null ? g.renk : Color.clear, v.gorevSimge,
                () =>
                {
                    ortuldu = true;
                    // örtü tam kapandı (opak): arkadaki eski oda boşuna çizilmesin; yeni bölüm kurulunca (Dene → MenuGoster)
                    // kamera döner ve örtü kalkana dek yeni odayı çizer (gölgelendiriciler o arada ısınır)
                    if (no == girisNo && !hazir) DunyaKameraMenu(true);
                    Dene();
                }, v.ozel);
            BolumVarliklari.Hazirla(v, () => { hazir = true; Dene(); }); // önyüklendiyse hemen
        }

        /// Seviyenin ait olduğu bölüm grubu (haritadaki bölüm; adı yükleme ekranında ve köşe etiketinde).
        static BolumGrubu Grup(int seviye)
        {
            var l = BolumListesi.Ornek; if (l == null || l.gruplar == null) return null;
            int bas = 0;
            foreach (var g in l.gruplar) { if (g == null) continue; if (seviye < bas + g.adet) return g; bas += g.adet; }
            return null;
        }

        /// Kurulumdan hemen sonra (örtü altında): sayaçlar, yazılar, kamera bölüm kipine.
        void BolumHazirla(BolumVerisi v, bool yeniDeneme)
        {
            if (evKamerasi != null) { evKamerasi.gezin = false; evKamerasi.kontrol = true; }
            if (yeniDeneme) { yonetici.kazaSayisi = 0; seviyeKaza = 0; bedavaIpucuVerildi = false; }
            YakinSifirla();
            IpucuSeriBaslat();
            bolumSure = 0f; // haftalık sıralamanın hız payı için
            Analiz.SeviyeBasladi(bolumNo + 1); Analiz.Iz($"sv{bolumNo + 1:00} basladi");
            bolumYazisi.text = Dil.F("oyun.seviye", "Seviye {0}", bolumNo + 1);
            gorevYazisi.text = v.gorev.ToString();
            if (gorevSimge != null) { gorevSimge.sprite = v.gorevSimge; gorevSimge.enabled = v.gorevSimge != null; }
            ipucuSayisi.text = ipucu.ToString();
            KalpleriGoster();
        }

        /// Örtü kalkarken: tek parazit, kamera içeri süzülür, arayüz ve köşe etiketi gelir, plan anı başlar.
        void GirisBaslat(bool yeniDeneme, bool yukleme)
        {
            int no = girisNo;
            if (yukleme) YuklemeEkrani.Kapat();
            if (kameraFiltresi != null) kameraFiltresi.Parazit(0.3f);
            if (evKamerasi != null) evKamerasi.IceriSuzul(0.5f);
            GeceGorusu.GirisAcilisi(); // gece bölümü karanlık açılır, bir an sonra gece görüşü sesle açılır (2026-12-27)
            // bölüm başı kamera akışı: görüntü hedefe süzülür (son kadraj saklanır; PlanBaslat → AcilisKamerasi döner)
            acilisVar = acilisDisarida = false;
            if (yeniDeneme && evKamerasi != null && yonetici.AcilisHedefi(out acilisNokta, out acilisH))
            {
                // hedef bakışı kuralı (2026-12-26, Seviye 64): ilk hedef çocuğun açılış karesine (kurulumdaki son kadraj) sığıyor mu
                acilisDisarida = !evKamerasi.AcilisKaresinde(acilisNokta);
                acilisSon = evKamerasi.BakisAl(); acilisVar = true;
                evKamerasi.BakisYukle(evKamerasi.NoktaBakisi(acilisNokta));
            }
            Tween.Delay(this, yukleme ? 0.15f : 0f, t =>
            {
                if (no != t.girisNo) return;
                t.bolumEkrani.gameObject.SetActive(true);
                Getir(t.bolumEkrani, 0f);
                // plan kartı plan anında çocuk hedefe uzanınca açılır (madde 5): o zamana dek görünmez
                if (t.gorevKarti != null) { Tween.StopAll(t.gorevKarti.transform); t.gorevKarti.transform.localScale = Vector3.zero; }
            }, useUnscaledTime: true);
            if (yukleme && kameraFiltresi != null)
            {
                var g = Grup(bolumNo); string ad = g != null && g.ad != null ? g.ad.ToString() : null;
                string metin = string.IsNullOrEmpty(ad) ? Dil.F("oyun.seviye", "Seviye {0}", bolumNo + 1)
                    : Dil.F("kamera.bolumEtiketi", "Seviye {0} · {1}", bolumNo + 1, ad);
                Tween.Delay(this, 0.35f, t => { if (no == t.girisNo) t.kameraFiltresi.BolumEtiketi(metin); }, useUnscaledTime: true);
            }
            Tween.Delay(this, 0.3f, t => { if (no == t.girisNo) t.PlanBaslat(yeniDeneme); }, useUnscaledTime: true);
        }

        // ---------------- plan anı ----------------
        void PlanBaslat(bool yeniDeneme)
        {
            if (!yeniDeneme) { PlanKartiAc(false); OyunuBaslat(false); return; }
            bool kisa = YildizOku(bolumNo) > 0; // daha önce bitirildi: kısa sürüm (madde 2)
            KartOrtadaAc();
            if (acilisVar) { AcilisKamerasi(acilisNokta, acilisH, kisa, acilisDisarida); return; }
            float toplam = yonetici.PlanAni(kisa, out _);
            planSuruyor = true;
            planTw = Tween.Delay(this, toplam, t => t.PlanSonu(), useUnscaledTime: true);
        }

        // ---------------- açılış kartı (kullanıcı kararı 2026-12-31) ----------------
        // Bölüm başında görev kartı (simge + yazı) ekranın ortasında büyük açılır; oyun bekler (dokunma kapalı, zaman akmaz).
        // Kamera turu / çocuğun uzanması arkada oynar. Kart en az KartOrtaSure ortada durur, sonra yukarı kayıp yerine oturur
        // ve oyun başlar; kayıtlı bölümde kedinin kaydı bundan sonra oynar. Dokununca hemen geçilir (PlanAtla).
        const float KartOrtaSure = 1.5f, KartKayma = 0.5f;
        float kartOrtaBitis; Tween kartTw; Sequence kartSeq;

        void KartOrtadaAc()
        {
            GorevAc(5f + KartOrtaSure + KartKayma, true);
            if (gorevKarti == null) return;
            var k = (RectTransform)gorevKarti.transform; Tween.StopAll(k); kartTw.Stop();
            var ust = k.parent as RectTransform;
            var tuval = k.GetComponentInParent<Canvas>(); var kok = tuval != null ? (RectTransform)tuval.rootCanvas.transform : ust;
            float W = kok != null ? kok.rect.width : 1080f;
            float olcek = Mathf.Min(1.12f, W * 0.96f / Mathf.Max(1f, k.rect.width));
            // kartın ortası ekranın (kök tuvalin) ortasına: kartın bağlı olduğu panel tam ekran değil, dünya konumundan hesaplanır
            k.localScale = Vector3.one * olcek;
            if (kok != null && ust != null)
            {
                var fark = kok.TransformPoint(kok.rect.center) - k.TransformPoint(k.rect.center);
                var yerel = ust.InverseTransformVector(fark);
                k.anchoredPosition += new Vector2(0f, yerel.y);
            }
            k.localScale = Vector3.zero;
            kartTw = Tween.Scale(k, Vector3.one * olcek, 0.4f, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.45f, 1.1f);
            kartOrtaBitis = Time.unscaledTime + 0.4f + KartOrtaSure;
        }

        /// Kamera turu/plan anı bitti: kart ortada yeterince durduysa yukarı kayar, sonra oyun başlar.
        void PlanSonu()
        {
            float kalan = Mathf.Max(0f, kartOrtaBitis - Time.unscaledTime);
            planTw = Tween.Delay(this, kalan, t =>
            {
                if (!t.planSuruyor) return;
                if (t.gorevKarti == null) { t.OyunuBaslat(false); return; }
                var k = (RectTransform)t.gorevKarti.transform; Tween.StopAll(k); t.kartTw.Stop();
                Ses.Cal(Ses.Tur.Tik, 0.3f, 1.35f);
                t.kartSeq = Sequence.Create(useUnscaledTime: true)
                    .Group(Tween.UIAnchoredPositionY(k, -GorevUst, KartKayma, Ease.InOutCubic, useUnscaledTime: true))
                    .Group(Tween.Scale(k, Vector3.one, KartKayma, Ease.InOutCubic, useUnscaledTime: true));
                t.planTw = Tween.Delay(t, KartKayma, a => { if (a.planSuruyor) a.OyunuBaslat(false); }, useUnscaledTime: true);
            }, useUnscaledTime: true);
        }

        /// Kart anında yerine (atlama, tekrar): üstte, tam boy.
        void KartYerine()
        {
            kartTw.Stop(); kartSeq.Stop();
            if (gorevKarti == null) return;
            var k = (RectTransform)gorevKarti.transform; Tween.StopAll(k);
            k.anchoredPosition = new Vector2(0f, -GorevUst); k.localScale = Vector3.one;
        }

        /// Bölüm başı kamera akışı (mobil test 3, kullanıcı kararı 2026-12-22): kamera hedefte açılır (giriş süzülmesi hedefe),
        /// hedef 1,2 sn vurgulanır, kamera 0,9 sn'de yumuşakça kurulumdaki son kadraja (çocuk + hedef) döner; dönüşün sonunda çocuk
        /// hedefe uzanır, plan kartı açılır, sonra dokunma açılır. Tekrar oynanan bölümde 0,5 + 0,5 sn, kıkırdama yok. Dokununca
        /// atlanır (PlanAtla: kamera anında son kadraja). Hedef son kadrajdan zaten görünüyorsa da aynı akış (vurgu yerinde).
        /// Hedef bakışı kuralı (2026-12-26, Seviye 64): ilk hedef çocuğun karesine sığmıyorsa (disarida) kısa sürüm de hedefte
        /// okunacak kadar durur: 0,8 + 0,8 sn (eskiden 0,5 + 0,5; hedef bir an görünüp kayboluyordu).
        void AcilisKamerasi(Vector3 nokta, Etkilesimli h, bool kisa, bool disarida = false)
        {
            float vurgu = kisa ? (disarida ? 0.8f : 0.5f) : 1.2f, donus = kisa ? (disarida ? 0.8f : 0.5f) : 0.9f;
            planSuruyor = true;
            yonetici.AcilisVurgu(h, nokta, kisa);
            planTw = Tween.Delay(this, vurgu, t =>
            {
                t.evKamerasi.Don(t.acilisSon, donus);
                t.planKartTw = Tween.Delay(t, donus * 0.6f, a => a.yonetici.AcilisUzan(h), useUnscaledTime: true);
                t.planTw = Tween.Delay(t, donus + 0.3f, a => { a.acilisVar = false; a.PlanSonu(); }, useUnscaledTime: true);
            }, useUnscaledTime: true);
        }
        EvKamerasi.Bakis acilisSon; bool acilisVar, acilisDisarida; Vector3 acilisNokta; Etkilesimli acilisH;

        /// Plan anı sürerken ekrana dokunulursa geçilir (madde 2): çocuğun hareketi kesilir, kart açılır, oyun başlar.
        /// Dokunma kilitliyken çalışır; geçen dokunuş oyuna (eşya tutma) karışmasın diye kilit bir an sonra açılır.
        void PlanDokunus()
        {
            if (!planSuruyor || duraklatildi) return;
            var p = Pointer.current;
            if (p != null && p.press.wasPressedThisFrame) PlanAtla();
        }

        void PlanAtla()
        {
            if (!planSuruyor) return;
            planTw.Stop(); planKartTw.Stop();
            yonetici.PlanKes();
            if (acilisVar && evKamerasi != null) { evKamerasi.BakisYukle(acilisSon); acilisVar = false; } // atlandı: kamera anında son kadraja
            KartYerine();
            OyunuBaslat(true);
        }

        void PlanBitir() { planSuruyor = false; planTw.Stop(); planKartTw.Stop(); KartYerine(); }

        /// Plan kartı açılır: çocuk hedefe uzandığı an (ani: küçükten büyüyerek gelir).
        void PlanKartiAc(bool ani)
        {
            GorevAc(5f, true);
            if (gorevKarti == null) return;
            var k = gorevKarti.transform; Tween.StopAll(k);
            if (!ani) { k.localScale = Vector3.one; return; }
            k.localScale = Vector3.zero;
            Tween.Scale(k, Vector3.one, 0.4f, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.45f, 1.1f);
        }

        void OyunuBaslat(bool atlandi)
        {
            planSuruyor = false;
            if (gorevKarti != null && gorevKarti.transform.localScale.x < 0.01f) PlanKartiAc(false);
            yonetici.Baslat();
            if (atlandi) Tween.Delay(this, 0.12f, t => { if (!t.planSuruyor && t.yonetici.Aktif) Dokunma.Kilitli = false; }, useUnscaledTime: true);
            else Dokunma.Kilitli = false;
            HadiAni();
            YakinIpucuPlanla();
            OgretimBaslat();
        }

        /// "Hadi!" anı (madde 9): dokunma açılınca plan kartı hafifçe zıplar, yumuşak bir ses.
        void HadiAni()
        {
            if (gorevKarti == null) return;
            var k = gorevKarti.transform;
            if (k.localScale.x > 0.99f) { Tween.StopAll(k); k.localScale = Vector3.one; }
            Tween.PunchScale(k, Vector3.one * (Ayarlar.EfektAzalt ? 0.04f : 0.09f), 0.38f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Zipla, 0.3f, 1.2f);
        }
    }
}
