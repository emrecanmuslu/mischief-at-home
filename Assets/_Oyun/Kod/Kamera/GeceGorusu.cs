using PrimeTween;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Yaramaz
{
    /// <summary>
    /// Gece görüşü (2026-12-14): gece seviyelerinde ev kamerası kızılötesi kipe geçer. Tek global hacim (ilk kullanımda kurulur):
    /// renk tamamen solar (hafif serin gri), bebek kamerası gibi aydınlık ve yumuşak, kenarda dairesel karartı, kumlanma yok, lambalar beyaz parlar.
    /// Karanlık seviyelerde (karanlık oda, elektrik kesik) IR menzili kısa: kenar daha koyu, pozlama düşük, kumlanma fazla — yalnız
    /// ışık kaynaklarının çevresi okunur, bulmaca bozulmaz. Arayüz (balonlar, kartlar) üst katmanda, etkilenmez.
    /// Update yok: açılış/kapanış 0,4 sn'lik tek ara geçiş.
    /// </summary>
    public static class GeceGorusu
    {
        static Volume hacim;
        static ColorAdjustments renk; static LiftGammaGain gama; static Vignette kenar; static FilmGrain kum; static Bloom parlama;
        static Tween tw;
        static Camera balonKam; static Transform balon;
        /// Balon katmanı (adsız, boş katman): gece görüşünde düşünce balonu renkli kalsın diye ayrı, efektsiz üst kamerada çizilir.
        const int BalonKatmani = 10;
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
            renk.saturation.Override(-100f);
            renk.colorFilter.Override(new Color(0.94f, 0.98f, 1.04f)); // gerçek IR kamera: gri-beyaz, çok hafif serin (yeşil değil)
            // gölgeleri kaldıran gama (bebek kamerası gibi: koyular açılır, siyah ezilmez; yalnız pozlama koyuları yeterince açmıyordu)
            gama = p.Add<LiftGammaGain>(); gama.gamma.Override(new Vector4(1f, 1f, 1f, 0.32f));
            kenar = p.Add<Vignette>(); kenar.color.Override(Color.black); kenar.rounded.Override(false); // ekranı saran yuvarlak karartı (dikey ekranda "rounded" neredeyse görünmüyordu)
            kum = p.Add<FilmGrain>(); kum.type.Override(FilmGrainLookup.Medium2); kum.response.Override(0.75f);
            parlama = p.Add<Bloom>(); parlama.threshold.Override(0.85f); parlama.scatter.Override(0.62f); parlama.tint.Override(Color.white);
            hacim.profile = p;
            hacim.enabled = false;
        }

        /// Bölüm kurulurken (gece, Revize 4b): karanlik: IR menzili kısa (karanlık oda / elektrik kesik). hemen: yükleme örtüsü
        /// (ya da kaza sonrası parazit) altında anında tam açılır, tık sesi yok; değilse kısa geçişle.
        public static void Ac(bool karanlik, bool hemen = false)
        {
            Kur();
            // 2026-12-15 kullanıcı: "bebek kamerası (parlak IR) gibi, dairesel karartı; karıncalanma olmasın": aydınlık, yumuşak
            // gri-beyaz, kenarda yuvarlak yumuşak karartı, kumlanma yok. Karanlık seviyede bir kademe düşük (ışıksız yer sönük kalsın).
            renk.postExposure.Override(karanlik ? 1.2f : 1.5f);
            renk.contrast.Override(karanlik ? 4f : 0f);
            kenar.intensity.Override(karanlik ? 0.45f : 0.42f);
            kenar.smoothness.Override(0.45f);
            kum.active = false;
            parlama.active = !Performans.Dusuk;
            parlama.intensity.Override(karanlik ? 1.1f : 0.8f);
            bool zatenAcik = Acik;
            Acik = true;
            hacim.enabled = true;
            tw.Stop();
            if (!zatenAcik && !hemen) Ses.Cal(Ses.Tur.Tik, 0.5f, 0.8f); // kameranın IR kipine geçiş tıkı
            BalonuAyir(true);
            if (hemen) hacim.weight = 1f;
            else tw = Tween.Custom(hacim.weight, 1f, 0.4f, w => { if (hacim != null) hacim.weight = w; }, useUnscaledTime: true);
            if (!zatenAcik && BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.kameraFiltresi != null) BolumYoneticisi.Etkin.kameraFiltresi.GeceModu(true);
        }

        /// Bölümden çıkış / yeni kurulum: kapanır (menü ve harita gri kalmaz).
        public static void Kapat(bool hemen = false)
        {
            if (BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.kameraFiltresi != null) BolumYoneticisi.Etkin.kameraFiltresi.GeceModu(false);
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
