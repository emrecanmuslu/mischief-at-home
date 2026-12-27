using PrimeTween;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Yaramaz
{
    /// <summary>
    /// Gece görüşü (2026-12-14; yeşil gece görüşü TestFlight 2026-12-27, Seviye 33: "hiç gece görüşüne benzemiyor"): gece seviyelerinde
    /// ev kamerası gece görüşü kipine geçer. Tek global hacim (ilk kullanımda kurulur): kanal karıştırıcıyla tek renkli fosfor yeşili,
    /// koyular açılır, hafif kumlanma, yuvarlak koyu kenar (dürbün hissi), parlak yerlerde yeşil-beyaz parlama. Tarama çizgileri ve
    /// açılış parlaması KameraFiltresi'nde (arayüzün altında; balonlar, kartlar etkilenmez).
    /// Açılış: bölüm önce KARANLIK başlar (doğal renkler, pozlama düşük), yükleme örtüsü kalkınca elektronik açılma sesi, kısa yeşil
    /// parlama + parazit ile gece görüşü açılır; "Gece görüşü" rozeti ilk açılışta ortada büyük çıkar, sonra sol alttaki yerine kayar.
    /// Aynı oturumda yeniden açılışta (kaza sonrası Yeniden dene) doğrudan açık.
    /// Tek görünüş (2026-12-27, kullanıcı: "38 ile 39'un gece görüşü neden farklı?"): bütün gece bölümlerinde aynı değerler (aşağıdaki
    /// sabitler); sahne daha karanlıksa (elektrik kesik, karanlık oda, karartan kaza) gece görüşü onu güçlendirir: pozlama, sahnenin
    /// ışığının standart gece ışığına oranıyla telafi edilir (BolumYoneticisi.GeceIsikOrani). Lamba, fener gibi yerel ışıklar yine parlar.
    /// Update yok: geçişler tek ara geçiş.
    /// </summary>
    public static class GeceGorusu
    {
        static Volume hacim;
        static ColorAdjustments renk; static LiftGammaGain gama; static Vignette kenar; static FilmGrain kum; static Bloom parlama; static ChannelMixer karistir;
        static Tween tw, bekle;
        static Camera balonKam; static Transform balon;
        /// Balon katmanı (adsız, boş katman): gece görüşünde düşünce balonu renkli kalsın diye ayrı, efektsiz üst kamerada çizilir.
        const int BalonKatmani = 10;
        /// Örtü kalktıktan sonra (OyunAkisi.GirisBaslat) karanlığın görüneceği süre; sonra açılış anı.
        const float AcilisGecikme = 0.75f;
        static bool acilisBekliyor;
        public static bool Acik { get; private set; }

        /// Düşünce balonu (dünyada, çocuğun başında) IR efektinin dışında kalır: efektsiz üst kamera (kamera yığını) yalnız onu çizer.
        static void BalonuAyir(bool ayir)
        {
            var ana = Camera.main; if (ana == null) return;
            var y = BolumYoneticisi.Etkin;
            var b = y != null && y.cocuk != null ? y.cocuk.balon : null;
            if (ayir && balonKam == null)
            {
                var g = new GameObject("GeceBalonKamerasi");
                g.transform.SetParent(ana.transform, false);
                balonKam = g.AddComponent<Camera>();
                balonKam.clearFlags = CameraClearFlags.Depth; balonKam.cullingMask = 1 << BalonKatmani;
                var ek = balonKam.GetUniversalAdditionalCameraData();
                ek.renderType = CameraRenderType.Overlay; ek.renderPostProcessing = false; ek.renderShadows = false; ek.antialiasing = AntialiasingMode.None;
                ana.GetUniversalAdditionalCameraData().cameraStack.Add(balonKam);
                g.AddComponent<GeceBalonKamerasi>().ana = ana;
            }
            if (balonKam != null) balonKam.gameObject.SetActive(ayir);
            if (ayir) ana.cullingMask &= ~(1 << BalonKatmani);
            if (b != null) { Katman(b, ayir ? BalonKatmani : 0); balon = ayir ? b : null; }
            else if (!ayir && balon != null) { Katman(balon, 0); balon = null; }
        }

        static void Katman(Transform t, int k)
        {
            t.gameObject.layer = k;
            for (int i = 0; i < t.childCount; i++) Katman(t.GetChild(i), k);
        }

        static void Kur()
        {
            if (hacim != null) return;
            var g = new GameObject("GeceGorusu");
            hacim = g.AddComponent<Volume>(); hacim.isGlobal = true; hacim.priority = 6; hacim.weight = 0f; // ağır çekim hacminin (5) üstünde: renk geri gelmesin
            var p = ScriptableObject.CreateInstance<VolumeProfile>(); p.name = "GeceGorusu";
            renk = p.Add<ColorAdjustments>();
            karistir = p.Add<ChannelMixer>();
            gama = p.Add<LiftGammaGain>();
            kenar = p.Add<Vignette>(); kenar.color.Override(Color.black); kenar.rounded.Override(true); kenar.center.Override(new Vector2(0.5f, 0.5f));
            kum = p.Add<FilmGrain>(); kum.type.Override(FilmGrainLookup.Medium3); kum.response.Override(0.8f);
            parlama = p.Add<Bloom>(); parlama.threshold.Override(0.8f); parlama.scatter.Override(0.6f); parlama.tint.Override(new Color(0.75f, 1f, 0.75f));
            hacim.profile = p;
            hacim.enabled = false;
        }

        // tek görünüş: bütün gece bölümleri bu değerleri kullanır
        const float Pozlama = 1.2f, Karsitlik = 24f, Kenar = 0.85f, Parlama = 0.9f, EnCokTelafi = 2.5f;

        /// Sahne standart gece ışığından karanlıksa pozlama farkı (EV, 0..2,5): görüntü her gece bölümünde aynı parlaklıkta.
        static float Telafi()
        {
            var by = BolumYoneticisi.Etkin;
            float o = by != null ? by.GeceIsikOrani : 1f;
            return o >= 1f ? 0f : Mathf.Min(EnCokTelafi, -Mathf.Log(Mathf.Max(o, 0.01f), 2f));
        }

        /// Sahnenin ışığı değişti (karanlık oda / elektrik kesik bileşeni ışığı kıstı): açık gece görüşü telafiyi yeniden hesaplar.
        public static void Yenile()
        {
            if (Acik && hacim != null && !acilisBekliyor && !bekle.isAlive && !tw.isAlive) Uygula(1f);
        }

        /// g: 0 = karanlık başlangıç (doğal renk, pozlama düşük), 1 = tam gece görüşü. kumEk: açılış parazitinde kumlanma fazlası.
        static void Uygula(float g, float kumEk = 0f)
        {
            // tek renkli fosfor yeşili: her çıkış kanalı parlaklığın (0,30 R + 0,59 G + 0,11 B) bir payı; g ile doğal renkten geçer
            float r = 0.1f, y = 1.05f, m = 0.18f; // çıkış payları (yeşil ağır, hafif camgöbeği)
            void Kanal(ChannelMixer c, int i, float pay)
            {
                float kR = Mathf.Lerp(i == 0 ? 100f : 0f, 30f * pay, g), kG = Mathf.Lerp(i == 1 ? 100f : 0f, 59f * pay, g), kB = Mathf.Lerp(i == 2 ? 100f : 0f, 11f * pay, g);
                if (i == 0) { c.redOutRedIn.Override(kR); c.redOutGreenIn.Override(kG); c.redOutBlueIn.Override(kB); }
                else if (i == 1) { c.greenOutRedIn.Override(kR); c.greenOutGreenIn.Override(kG); c.greenOutBlueIn.Override(kB); }
                else { c.blueOutRedIn.Override(kR); c.blueOutGreenIn.Override(kG); c.blueOutBlueIn.Override(kB); }
            }
            Kanal(karistir, 0, r); Kanal(karistir, 1, y); Kanal(karistir, 2, m);
            renk.postExposure.Override(Mathf.Lerp(-3.2f, Pozlama + Telafi(), g));
            renk.contrast.Override(Mathf.Lerp(0f, Karsitlik, g));
            renk.saturation.Override(0f);
            gama.gamma.Override(new Vector4(1f, 1f, 1f, Mathf.Lerp(0f, 0.12f, g))); // koyular açılır (siyah ezilmez)
            kenar.intensity.Override(Mathf.Lerp(0.3f, Kenar, g));
            kenar.smoothness.Override(0.5f);
            bool efekt = !Performans.Dusuk && !Ayarlar.EfektAzalt;
            kum.active = efekt;
            kum.intensity.Override(Mathf.Clamp01(Mathf.Lerp(0f, 0.42f, g) + kumEk));
            parlama.active = !Performans.Dusuk;
            parlama.intensity.Override(Mathf.Lerp(0f, Parlama, g));
        }

        /// Bölüm kurulurken (gece, Revize 4b). hemen: yükleme örtüsü altında
        /// kurulum: bölüm karanlık başlar, örtü kalkınca açılış anı oynar. Zaten açıksa (Yeniden dene) olduğu gibi kalır.
        public static void Ac(bool hemen = false)
        {
            Kur();
            bool zatenAcik = Acik;
            Acik = true;
            hacim.enabled = true; hacim.weight = 1f;
            BalonuAyir(true);
            if (zatenAcik)
            {
                if (!acilisBekliyor && !bekle.isAlive && !tw.isAlive) Uygula(1f); // açılış anı sürüyorsa/bekliyorsa bozulmaz
                return;
            }
            tw.Stop(); bekle.Stop();
            Uygula(0f);
            if (hemen) acilisBekliyor = true; // örtü altında karanlık kurulur; açılış örtü kalkınca (GirisAcilisi)
            else AcilisAni();
        }

        /// Yükleme örtüsü kalktı (OyunAkisi.GirisBaslat) ya da oyun başladı (yedek): karanlık bir an görünür, sonra açılış anı.
        /// anında: oyun başlamışsa beklemeden.
        public static void GirisAcilisi(bool aninda = false)
        {
            if (!acilisBekliyor || !Acik) return;
            acilisBekliyor = false;
            bekle.Stop();
            if (aninda) AcilisAni();
            else bekle = Tween.Delay(AcilisGecikme, AcilisAni, useUnscaledTime: true);
        }

        /// Açılış anı: elektronik açılma sesi (arayüz, 2B), kısa yeşil parlama + parazit, görüntü 0,45 sn'de yeşile döner, rozet ortadan köşeye.
        static void AcilisAni()
        {
            acilisBekliyor = false;
            if (!Acik || hacim == null) return;
            Ses.Cal(Ses.Tur.TvAcilis, 0.45f, 1.3f);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.75f);
            var kf = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.kameraFiltresi : null;
            if (kf != null) kf.GeceModu(true, acilis: true);
            tw.Stop();
            tw = Tween.Custom(0f, 1f, 0.45f, g => { if (hacim != null && Acik) Uygula(g, (1f - g) * 0.6f); }, Ease.OutQuad, useUnscaledTime: true);
        }

        /// Ortak ışık kuralı (2026-12-27, Sv39 "şalteri kaldırdım, neden gece modundan çıkmıyoruz?"): bölümde ev ışığı geri geldi
        /// (BolumYoneticisi.GeceIsik): kısa sıcak-beyaz parlama + kapanma tıkı, görüntü 0,6 sn'de doğal renge döner, rozet küçülüp söner.
        public static void IsikGeldi()
        {
            if (!Acik) return;
            Acik = false;
            bekle.Stop(); acilisBekliyor = false;
            var kf = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.kameraFiltresi : null;
            if (kf != null) kf.GeceModu(false, kapanis: true);
            Ses.Cal(Ses.Tur.Tik, 0.35f, 0.6f);
            if (hacim == null) return;
            BalonuAyir(false);
            tw.Stop();
            float w0 = hacim.weight;
            tw = Tween.Custom(1f, 0f, 0.6f, g => { if (hacim != null && !Acik) hacim.weight = w0 * g; }, Ease.InOutQuad, useUnscaledTime: true)
                .OnComplete(() => { if (hacim != null && !Acik) { hacim.weight = 0f; hacim.enabled = false; } });
        }

        /// Ortak ışık kuralı: oyun sırasında ışık kesildi (karartan kaza, lamba söndü). Kapalıysa giriş anı oynamadan açılır:
        /// tık, kısa parazit, görüntü 0,45 sn'de yeşile döner, rozet doğrudan köşede. Açıksa yalnız telafi güncellenir.
        public static void IsikKesildi()
        {
            if (Acik) { Ac(); return; }
            Kur();
            Acik = true;
            hacim.enabled = true; hacim.weight = 1f;
            BalonuAyir(true);
            tw.Stop(); bekle.Stop(); acilisBekliyor = false;
            Uygula(0f);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.75f);
            var kf = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.kameraFiltresi : null;
            if (kf != null) { kf.GeceModu(true); kf.Parazit(0.3f); }
            tw = Tween.Custom(0f, 1f, 0.45f, g => { if (hacim != null && Acik) Uygula(g, (1f - g) * 0.6f); }, Ease.OutQuad, useUnscaledTime: true);
        }

        /// Bölümden çıkış / yeni kurulum: kapanır (menü ve harita gri kalmaz).
        public static void Kapat(bool hemen = false)
        {
            if (BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.kameraFiltresi != null) BolumYoneticisi.Etkin.kameraFiltresi.GeceModu(false);
            bekle.Stop(); acilisBekliyor = false;
            if (hacim == null) { Acik = false; return; }
            Acik = false;
            BalonuAyir(false);
            tw.Stop();
            if (hemen || hacim.weight <= 0f) { hacim.weight = 0f; hacim.enabled = false; return; }
            tw = Tween.Custom(hacim.weight, 0f, 0.3f, w => { if (hacim != null) hacim.weight = w; }, useUnscaledTime: true)
                .OnComplete(() => { if (hacim != null && !Acik) hacim.enabled = false; });
        }
    }
}
