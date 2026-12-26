using System;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ana menü Günlük düğmesi (tur 13 · A "Fiyonklu kutu", kullanıcı kararı 2026-12-22; taslak Tasarim/UI_Taslaklar/tur13/gunluk_dugme.html).
    /// Hediye hazırken simge hediye kutusu: 4 sn'de bir (0,7 sn vurgu + 3,3 sn tam durgunluk) kapak hoplar, fiyonk sallanır, gövde ezilir,
    /// nokta seker. Dokununca kapak uçar, keçe kırıntıları, halka ve parıltı. Alınınca kutu küçülüp kaybolur, takvim simgesi döner,
    /// ✓ rozeti ve geri sayım hapı çıkar; sonra hiçbir şey kıpırdamaz. Yeni gün: takvim kıpırdar, kutu çıkar (bir kerelik uyanma).
    /// Süre ve yumuşatmalar taslaktan (ms). Update yok: tek döngülü sıra; menü kapanınca (OnDisable) durur. Sayaç OyunAkisi.TeklifSaati'nden.
    /// </summary>
    public class GunlukDugmeAni : MonoBehaviour, IGirisDinleyici
    {
        public RectTransform hediye, govde, kapak, fiyonk, takvim, tik, hap, nokta, hale;
        public RectTransform[] parilti, kirinti;
        public TMP_Text hapYazi;

        public bool Hazir { get; private set; }
        bool kuruldu, kapakYok;
        Sequence sira;

        /// Bir parçanın anahtar karesi: ms, konum (taslak birimi), dönüş (saat yönü +, CSS gibi), ölçek, saydamlık.
        struct K
        {
            public float t, x, y, r, sx, sy, a; public Ease e;
            public K(float t, float x = 0, float y = 0, float r = 0, float sx = 1, float sy = float.NaN, float a = 1, Ease e = Ease.Linear)
            { this.t = t; this.x = x; this.y = y; this.r = r; this.sx = sx; this.sy = float.IsNaN(sy) ? sx : sy; this.a = a; this.e = e; }
        }

        /// Parça: ilk konumu saklar, kareyi uygular (taslakta y aşağı, dönüş saat yönü; Unity'de tersi).
        class Parca
        {
            public RectTransform rt; public Vector2 p0; public CanvasGroup cg; public float olcek;
            public void Uygula(in K k)
            {
                rt.anchoredPosition = p0 + new Vector2(k.x, -k.y) * olcek;
                rt.localEulerAngles = new Vector3(0, 0, -k.r);
                rt.localScale = new Vector3(k.sx, k.sy, 1f);
                if (cg != null) cg.alpha = k.a;
            }
        }
        Parca pHediye, pGovde, pKapak, pFiyonk, pTakvim, pTik, pHap, pNokta, pHale, pDugme;
        Parca[] pParilti, pKirinti;

        // taslak birimleri: simge içi SVG birimi (100 birim = 96 px), düğme düzeyi CSS px (84 = 168 px)
        const float Svg = 0.96f, Css = 2f;

        Parca P(RectTransform r, float olcek)
        {
            if (r == null) return null;
            var p = new Parca { rt = r, p0 = r.anchoredPosition, olcek = olcek, cg = r.GetComponent<CanvasGroup>() };
            return p;
        }

        void Kur()
        {
            if (kuruldu) return; kuruldu = true;
            pHediye = P(hediye, Svg); pGovde = P(govde, Svg); pKapak = P(kapak, 1f); pFiyonk = P(fiyonk, Svg); pTakvim = P(takvim, Svg);
            pTik = P(tik, Css); pHap = P(hap, Css); pNokta = P(nokta, Css); pHale = P(hale, Css); pDugme = P((RectTransform)transform, Css);
            pParilti = new Parca[parilti.Length]; for (int i = 0; i < parilti.Length; i++) pParilti[i] = P(parilti[i], Css);
            pKirinti = new Parca[kirinti.Length]; for (int i = 0; i < kirinti.Length; i++) pKirinti[i] = P(kirinti[i], Css);
        }

        static K Lerp(in K a, in K b, float u) => new K(0, Mathf.LerpUnclamped(a.x, b.x, u), Mathf.LerpUnclamped(a.y, b.y, u), Mathf.LerpUnclamped(a.r, b.r, u),
            Mathf.LerpUnclamped(a.sx, b.sx, u), Mathf.LerpUnclamped(a.sy, b.sy, u), Mathf.LerpUnclamped(a.a, b.a, u));

        /// Bir parçanın anahtar kare izini sıraya ekler (bas: sıradaki başlangıç, sn).
        static void Iz(Sequence s, float bas, Parca p, params K[] k)
        {
            if (p == null) return;
            if (k[0].t > 0 || bas > 0) { var k0 = k[0]; s.InsertCallback(bas, p, pp => pp.Uygula(k0)); }
            for (int i = 1; i < k.Length; i++)
            {
                var a = k[i - 1]; var b = k[i]; float d = (b.t - a.t) / 1000f;
                if (d <= 0f) { s.InsertCallback(bas + b.t / 1000f, p, pp => pp.Uygula(b)); continue; }
                s.Insert(bas + a.t / 1000f, Tween.Custom(p, 0f, 1f, d, (pp, u) => pp.Uygula(Lerp(a, b, u)), b.e, useUnscaledTime: true));
            }
        }

        static readonly Ease oq = Ease.OutQuad, iq = Ease.InQuad, sn = Ease.InOutSine, ob = Ease.OutBack, ib = Ease.InBack;

        void Durdur() { if (sira.isAlive) sira.Stop(); }

        // ---------- dış kullanım ----------
        /// Durumu ayarlar. gecis: hâl değişince taslağın geçişi oynar (alındı / yeni gün); değilse sessizce yerleşir.
        public void Ayarla(bool hazir, bool gecis, bool uyan = false)
        {
            Kur();
            bool degisti = hazir != Hazir;
            Hazir = hazir;
            if (!isActiveAndEnabled) return; // OnEnable yeniden kurar
            // menü giriş animasyonu sürüyor (2026-12-26): düğme kökünün ölçeğine dokunulmaz (eskiden BekliyorDur/HazirSifirla
            // düğmeyi girişten önce tam boyuta çekiyordu); yalnız simge duruşu ayarlanır, döngü/uyanma giriş bitince
            if (GirisAnimasyonu.Suruyor(transform))
            {
                if (hazir) { if (gecis && (degisti || uyan)) bekleyenUyan = true; Durdur(); HazirSifirla(); }
                else { bekleyenUyan = false; BekliyorDur(); }
                return;
            }
            if (hazir)
            {
                if (gecis && (degisti || uyan)) { Uyan(); return; }
                if (kapakYok) { KapakGeri(); return; }
                if (degisti || !sira.isAlive) HazirDongu();
            }
            else
            {
                if (gecis && degisti) { Alindi(); return; }
                if (degisti || !sira.isAlive) BekliyorDur();
            }
        }

        /// Dokunma (yalnız hazırken): kapak uçar, kırıntı, halka, parıltı. Pano üstüne açılır; geri gelince kapak yerine oturur.
        public void Dokun()
        {
            if (!Hazir) return;
            Kur(); Durdur(); HazirSifirla();
            kapakYok = true;
            var s = sira = Sequence.Create(useUnscaledTime: true);
            const float t0 = -0.70f; // taslakta bırakış 700. ms; burada tık anı
            Iz(s, 0, pGovde, new K(700 + t0 * 1000), new K(790 + t0 * 1000, 0, 0, 0, 1.1f, 0.88f, 1, oq), new K(1000 + t0 * 1000, e: ob));
            Iz(s, 0, pKapak, new K(0), new K(200, 5 * Svg, -32 * Svg, -22, e: oq), new K(450, 9 * Svg, -44 * Svg, -36, a: 0, e: iq));
            Iz(s, 0, pFiyonk, new K(0), new K(300, 0, 0, 25, e: oq), new K(600, e: sn));
            Iz(s, 0, pNokta, new K(20), new K(140, 0, 0, 0, 1.2f, e: oq), new K(270, 0, 0, 0, 0, e: iq));
            HaleIz(s, 0.02f); KirintiIz(s, 0.06f); ParitiIz(s, 0.12f, 3);
        }

        /// Sayaç hapının yazısı (OyunAkisi her saniye).
        public void Sayac(string yazi) { if (hapYazi != null && !Hazir && hapYazi.text != yazi) hapYazi.text = yazi; }

        void OnEnable()
        {
            Kur();
            if (GirisAnimasyonu.Suruyor(transform)) { if (Hazir) HazirSifirla(); else BekliyorDur(); return; }
            if (Hazir) { if (kapakYok) KapakGeri(); else HazirDongu(); } else BekliyorDur();
        }

        // ---------- menü giriş animasyonu (OyunAkisi.Getir) ----------
        bool bekleyenUyan, uyanSuruyor;
        public void GirisBasladi()
        {
            Kur();
            // menü açılırken başlamış yeni gün uyanışı yarıda kesilmez: baştan duruşa döner, giriş bitince baştan oynar
            if (uyanSuruyor && Hazir) bekleyenUyan = true;
            Durdur();
            if (bekleyenUyan) BekliyorDur();
        }
        public void GirisBitti()
        {
            if (!isActiveAndEnabled) return;
            if (Hazir && bekleyenUyan) { bekleyenUyan = false; Uyan(); return; }
            bekleyenUyan = false;
            if (Hazir) { if (kapakYok) KapakGeri(); else HazirDongu(); } else BekliyorDur();
        }

        /// Düğme kökünün ölçek/dönüşünü sıfırlar; giriş sürüyorsa dokunmaz (girişin ölçeği).
        void DugmeSifirla() { if (!GirisAnimasyonu.Suruyor(transform)) pDugme.Uygula(new K(0)); }
        void OnDisable() { Durdur(); }

        // ---------- hâller ----------
        void HazirSifirla()
        {
            pHediye?.Uygula(new K(0)); pGovde?.Uygula(new K(0)); pKapak?.Uygula(new K(0)); pFiyonk?.Uygula(new K(0));
            pTakvim?.Uygula(new K(0, sx: 0, a: 0)); pTik?.Uygula(new K(0, sx: 0)); pHap?.Uygula(new K(0, sx: 0)); pNokta?.Uygula(new K(0));
            pHale?.Uygula(new K(0, a: 0)); DugmeSifirla();
            foreach (var p in pParilti) p?.Uygula(new K(0, sx: 0, a: 0));
            foreach (var p in pKirinti) p?.Uygula(new K(0, sx: 0, a: 0));
        }

        /// Hazır: 4 sn döngü (3,3 sn durgun + 0,7 sn vurgu; taslakta vurgu döngü başında, burada sonunda: menü açılınca önce sakin).
        void HazirDongu()
        {
            Durdur(); HazirSifirla(); kapakYok = false; uyanSuruyor = false;
            var s = sira = Sequence.Create(-1, useUnscaledTime: true);
            const float b = 3.3f;
            Vurgu(s, b);
            s.InsertCallback(4.0f, this, t => { }); // döngü süresi 4 sn
        }

        void Vurgu(Sequence s, float b)
        {
            // kapak 0,12 sn OutQuad yukarı (Unity 18 birim) + 0,14 sn InQuad iniş + küçük ikinci sekme; fiyonk ±16° sönümlü sallanma
            Iz(s, b, pKapak, new K(0), new K(120, 0, -18, -8, e: oq), new K(260, 0, 0, 3, e: iq), new K(340, 0, -7, -2, e: oq), new K(440, e: iq));
            Iz(s, b, pFiyonk, new K(0), new K(160, 0, 0, -16, e: sn), new K(300, 0, 0, 13, e: sn), new K(430, 0, 0, -8, e: sn), new K(560, 0, 0, 4, e: sn), new K(680, e: sn));
            Iz(s, b, pGovde, new K(250), new K(300, 0, 0, 0, 1.07f, 0.9f, e: oq), new K(380, 0, 0, 0, 0.97f, 1.04f, e: sn), new K(480, e: sn));
            Iz(s, b, pNokta, new K(250), new K(330, 0, -7, e: oq), new K(420, e: iq), new K(470, 0, -2, e: oq), new K(520, e: iq));
            Iz(s, b, pDugme, new K(260), new K(340, 0, 0, 0, 1.035f, e: oq), new K(520, e: sn));
            ParitiIz(s, b + 0.14f, 2);
        }

        /// Pano kapanıp menüye dönünce hâlâ hazırsa: kapak yerine oturur (0,3 sn OutBack), nokta döner, döngü sürer.
        void KapakGeri()
        {
            Durdur(); kapakYok = false;
            var s = sira = Sequence.Create(useUnscaledTime: true);
            HazirSifirla();
            Iz(s, 0, pKapak, new K(0, 0, 0, 0, 0.4f, a: 0), new K(300, e: ob));
            Iz(s, 0, pNokta, new K(0, sx: 0), new K(300, e: ob));
            s.ChainCallback(this, t => t.HazirDongu());
        }

        /// Alınmış (bekliyor): takvim, ✓ ve sayaç hapı; kıpırtı yok.
        void BekliyorDur()
        {
            Durdur(); kapakYok = false; uyanSuruyor = false;
            pHediye?.Uygula(new K(0, sx: 0, a: 0)); pTakvim?.Uygula(new K(0)); pTik?.Uygula(new K(0)); pHap?.Uygula(new K(0));
            pNokta?.Uygula(new K(0, sx: 0)); pHale?.Uygula(new K(0, a: 0)); DugmeSifirla();
            foreach (var p in pParilti) p?.Uygula(new K(0, sx: 0, a: 0));
            foreach (var p in pKirinti) p?.Uygula(new K(0, sx: 0, a: 0));
        }

        /// Alındı geçişi (taslak "alindi", 3,6 sn): kutu eğilip küçülür, takvim döner, ✓ ve hap çıkar.
        void Alindi()
        {
            Durdur(); kapakYok = false;
            var s = sira = Sequence.Create(useUnscaledTime: true);
            pKapak?.Uygula(new K(0)); pFiyonk?.Uygula(new K(0)); pGovde?.Uygula(new K(0));
            Iz(s, 0, pHediye, new K(0), new K(500), new K(850, 0, 4, 18, 0, a: 0, e: ib));
            Iz(s, 0, pTakvim, new K(0, sx: 0, a: 0), new K(780, 0, 0, 0, 0.2f, a: 0), new K(800, 0, 0, 0, 0.2f), new K(1050, 0, 0, 0, 1.12f, e: oq), new K(1250, e: sn));
            Iz(s, 0, pTik, new K(0, sx: 0), new K(1150, sx: 0), new K(1350, 0, 0, 0, 1.25f, e: oq), new K(1480, e: sn));
            Iz(s, 0, pNokta, new K(0), new K(500), new K(620, 0, 0, 0, 1.2f, e: oq), new K(750, sx: 0, e: iq));
            Iz(s, 0, pHap, new K(0, sx: 0), new K(1300, sx: 0), new K(1520, 0, 0, 0, 1.12f, e: oq), new K(1640, e: sn));
            Iz(s, 0, pDugme, new K(0), new K(800), new K(950, 0, 0, 0, 1.06f, e: oq), new K(1250, e: ob));
            s.InsertCallback(1.15f, () => Ses.Cal(Ses.Tur.Tik, 0.35f, 1.3f));
        }

        /// Yeni gün (taslak "uyan", 3,4 sn): takvim kıpırdar ve küçülür, ✓ ve hap gizlenir, kutu çıkar, kapak hoplar; sonra hazır döngüsü.
        void Uyan()
        {
            Durdur(); kapakYok = false;
            BekliyorDur();
            uyanSuruyor = true;
            var s = sira = Sequence.Create(useUnscaledTime: true);
            Iz(s, 0, pTakvim, new K(0), new K(600), new K(680, 0, -3, -10, e: oq), new K(760, 0, -3, 9, e: sn), new K(840, 0, -3, -8, e: sn), new K(920, 0, -3, 6, e: sn), new K(1000, e: sn), new K(1150, sx: 0, a: 0, e: ib));
            Iz(s, 0, pTik, new K(0), new K(650), new K(830, sx: 0, e: ib));
            Iz(s, 0, pHap, new K(0), new K(900), new K(1000, 0, 0, 0, 1.12f, e: oq), new K(1160, sx: 0, e: iq));
            Iz(s, 0, pHediye, new K(0, 0, 10, 0, 0, a: 0), new K(1150, 0, 10, 0, 0.2f, a: 0), new K(1170, 0, 10, 0, 0.2f), new K(1420, 0, -6, 0, 1.15f, 1.1f, e: oq), new K(1600, e: ob));
            Iz(s, 0, pNokta, new K(0, sx: 0), new K(1500, sx: 0), new K(1700, 0, 0, 0, 1.3f, e: oq), new K(1820, e: sn));
            Iz(s, 0, pDugme, new K(0), new K(1150), new K(1300, 0, 0, 0, 1.1f, e: oq), new K(1600, e: ob));
            HaleIz(s, 1.42f); ParitiIz(s, 1.5f, 3);
            Vurgu(s, 1.6f);
            s.InsertCallback(1.17f, () => Ses.Cal(Ses.Tur.Isilti, 0.4f, 1.15f));
            s.ChainCallback(this, t => t.HazirDongu());
        }

        void HaleIz(Sequence s, float b) => Iz(s, b, pHale, new K(0, 0, 0, 0, 0.95f, a: 0), new K(40, 0, 0, 0, 1f, a: 0.85f), new K(560, 0, 0, 0, 1.6f, a: 0, e: oq));

        void ParitiIz(Sequence s, float b, int n)
        {
            for (int i = 0; i < pParilti.Length; i++)
            {
                if (i >= n) continue;
                float t = i * 110f;
                Iz(s, b, pParilti[i], new K(0, sx: 0, a: 0), new K(t, sx: 0, a: 0), new K(t + 160, 0, 0, 35, 1.1f, e: oq), new K(t + 520, 0, 0, 90, 0, a: 0, e: iq));
            }
        }

        void KirintiIz(Sequence s, float b)
        {
            for (int i = 0; i < pKirinti.Length; i++)
            {
                float a = (i * 60 - 75) * Mathf.Deg2Rad, dx = Mathf.Cos(a) * 50f, dy = Mathf.Sin(a) * 50f;
                Iz(s, b, pKirinti[i], new K(0, sx: 0, a: 0), new K(70, dx * 0.3f, dy * 0.3f, 0, 1, e: oq), new K(560, dx, dy, 120, 0.5f, a: 0, e: oq));
            }
        }

        /// Yarına kalan süre (yerel gece yarısı): "8:42" (saat:dakika); bir saatten az kalınca "42:10" (dakika:saniye).
        public static string Kalan()
        {
            var k = DateTime.Today.AddDays(1) - DateTime.Now;
            if (k.TotalSeconds < 0) k = TimeSpan.Zero;
            return k.TotalHours >= 1 ? $"{(int)k.TotalHours}:{k.Minutes:00}" : $"{k.Minutes}:{k.Seconds:00}";
        }
    }
}
