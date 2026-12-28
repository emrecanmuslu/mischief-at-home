using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    // Kes penceresi (yeniden, 2026-12-28). Kullanıcı bulgusu: makasa dokununca hep aynı genel kırmızı şerit açılıyor, oyuncu neyi
    // kestiğini anlamıyordu. Artık pencere kesilen nesneyi keçe çizim diliyle gösterir (ayar.kesCizim): fiyonk (saksıdaki hediye
    // kurdelesi), balon (balonlu sepeti bağlayan kurdele), camasir (iki direk arası çamaşır ipi), sebil (musluğa bağlı kurdele).
    // Kesik çizgi nesnenin kesileceği yerin üstündedir; makas parmakla çizgi boyunca ilerler, açılıp kapanır (kırt kırt + titreşim).
    // Kesilince parçalar ayrılıp düşer (fiyonk savrulur, ip kopup sarkar, balonlar sepeti uçurur): kısa tatmin anı, sonra kapanır.
    // Çizim yoksa eski genel şerit (sinüs) çizilir.
    public partial class KecePopUp
    {
        readonly List<Vector2> kesNokta = new(); readonly List<float> kesS = new(), kesikS = new();
        readonly List<Action> kesSonu = new();
        float kesBoy; Vector2 kesNoktasi; Color kesRenk;
        bool KesCizimli => mod == PopUpModu.Kes && ayar != null && !string.IsNullOrEmpty(ayar.kesCizim);

        static readonly Color KRenk = new(0.84f, 0.26f, 0.28f), KKoyu = new(0.66f, 0.18f, 0.22f), Toprak = new(0.80f, 0.46f, 0.30f),
            ToprakKoyu = new(0.68f, 0.37f, 0.24f), Yaprak = new(0.40f, 0.62f, 0.34f), YaprakKoyu = new(0.32f, 0.52f, 0.28f),
            Tahta = new(0.66f, 0.46f, 0.28f), TahtaKoyu = new(0.55f, 0.37f, 0.22f), Gri = new(0.62f, 0.64f, 0.66f), Krem = new(0.95f, 0.92f, 0.84f);

        string KesBaslik()
        {
            switch (ayar != null ? ayar.kesCizim : "")
            {
                case "fiyonk": return Dil.T("popup.kesFiyonk", "Saksıdaki kurdeleyi kes!");
                case "balon": return Dil.T("popup.kesBalon", "Balonları tutan kurdeleyi kes!");
                case "camasir": return Dil.T("popup.kesCamasir", "Çamaşır ipini kes!");
                case "sebil": return Dil.T("popup.kesSebil", "Musluktaki kurdeleyi kes!");
                default: return Dil.T("popup.kes", "Kesikli çizgi boyunca parmağını kaydır!");
            }
        }

        static float KesY(float x) => Mathf.Sin(x / 110f) * 70f;

        void KesKur()
        {
            kesNokta.Clear(); kesS.Clear(); kesikS.Clear(); kesSonu.Clear(); kesikler.Clear();
            kesRenk = KRenk;
            switch (ayar != null ? ayar.kesCizim : "")
            {
                case "fiyonk": FiyonkCiz(); break;
                case "balon": BalonCiz(); break;
                case "camasir": CamasirCiz(); break;
                case "sebil": SebilCiz(); break;
                default: SeritCiz(); return;
            }
            alan.gameObject.AddComponent<UnityEngine.UI.RectMask2D>(); // uçan balon / düşen parça pencereden taşmaz
            // alt satır: ne yapılacağı (başlık nesneyi söyler)
            var alt = Mekanik.Yazi("KesAlt", panel, new Vector2(700, 64), new Vector2(0, -400), 32, Mekanik.KeceKahve, Dil.T("popup.kesAlt", "Makası kesikli çizgi boyunca kaydır"));
            alt.alpha = 0.85f;
        }

        // ---------------------------------------------------------------- yol
        /// Kesik çizgiyi kontrol noktalarından kurar (sık örnek + 36 px'de bir kesik). Makas ilk noktada.
        void KesYolKur(params Vector2[] k)
        {
            kesBoy = 0f; kesNokta.Clear(); kesS.Clear();
            kesNokta.Add(k[0]); kesS.Add(0f);
            for (int i = 1; i < k.Length; i++)
            {
                float d = Vector2.Distance(k[i - 1], k[i]); int n = Mathf.Max(1, Mathf.CeilToInt(d / 6f));
                for (int j = 1; j <= n; j++) { var p = Vector2.Lerp(k[i - 1], k[i], j / (float)n); kesBoy += d / n; kesNokta.Add(p); kesS.Add(kesBoy); }
            }
            for (float s = 10f; s < kesBoy - 6f; s += 36f)
            {
                var p = YolNokta(s, out var tg); float a = Mathf.Atan2(tg.y, tg.x) * Mathf.Rad2Deg;
                var g = Mekanik.Duz("KesikGolge", alan, new Vector2(26, 11), new Color(0.36f, 0.24f, 0.16f, 0.75f)); g.anchoredPosition = p; g.localEulerAngles = new Vector3(0, 0, a);
                var w = Mekanik.Duz("Kesik", g, new Vector2(20, 6), Color.white);
                kesikler.Add(g); kesikS.Add(s);
            }
            makas = MakasKur(alan); makas.localScale = Vector3.one * 0.72f;
            var p0 = YolNokta(0f, out var t0); makas.anchoredPosition = p0; makas.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(t0.y, t0.x) * Mathf.Rad2Deg);
            ilerleme = 0f;
            // makas başta hafifçe "buradan başla" der gibi nabız atar
            Tween.Scale(makas, Vector3.one * 0.8f, 0.45f, Ease.InOutSine, 4, CycleMode.Yoyo, useUnscaledTime: true);
        }

        Vector2 YolNokta(float s, out Vector2 teget)
        {
            int n = kesNokta.Count; teget = Vector2.right;
            if (n < 2) return n == 1 ? kesNokta[0] : Vector2.zero;
            for (int i = 1; i < n; i++)
                if (kesS[i] >= s || i == n - 1)
                {
                    var a = kesNokta[i - 1]; var b = kesNokta[i]; teget = (b - a).normalized;
                    float t = Mathf.InverseLerp(kesS[i - 1], kesS[i], s);
                    return Vector2.Lerp(a, b, t);
                }
            return kesNokta[n - 1];
        }

        void Kes(Vector2 y)
        {
            float t = Time.unscaledTime;
            makas.GetChild(0).localEulerAngles = new Vector3(0, 0, 14f * Mathf.Abs(Mathf.Sin(t * 14f)));
            makas.GetChild(1).localEulerAngles = new Vector3(0, 0, -14f * Mathf.Abs(Mathf.Sin(t * 14f)));
            // parmağa en yakın yol noktası: yalnız makasın önündeki 140 px'lik pencerede, en çok 80 px uzakta
            float enS = -1f, enD = 80f * 80f;
            for (int i = 0; i < kesNokta.Count; i++)
            {
                float s = kesS[i]; if (s <= ilerleme) continue; if (s > ilerleme + 140f) break;
                float d = (kesNokta[i] - y).sqrMagnitude; if (d < enD) { enD = d; enS = s; }
            }
            if (enS < 0f) return;
            if (ilerleme == 0f) Tween.StopAll(makas);
            ilerleme = Mathf.Min(enS, kesBoy);
            var p = YolNokta(ilerleme, out var tg);
            makas.anchoredPosition = p; makas.localScale = Vector3.one * 0.72f;
            makas.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(tg.y, tg.x) * Mathf.Rad2Deg);
            for (int i = 0; i < kesikler.Count; i++) if (kesikS[i] < ilerleme) kesikler[i].gameObject.SetActive(false);
            if (t - sonSes > 0.09f) { sonSes = t; Ses.Cal(Ses.Tur.Tik, 0.7f, 1.5f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.6f); }
            if (ilerleme >= kesBoy - 4f) Basardi();
        }

        /// Kesildi: parçalar ayrılıp düşer; pencere bu kadar sn sonra kapanır.
        float KesBitti()
        {
            if (!KesCizimli) return 0.55f;
            foreach (var k in kesikler) if (k != null) k.gameObject.SetActive(false);
            // son "kırt": makas kapanır, küçük titreşim, kesim yerinden kırpıntı saçılır
            if (makas != null)
            {
                makas.GetChild(0).localEulerAngles = makas.GetChild(1).localEulerAngles = Vector3.zero;
                Sequence.Create(useUnscaledTime: true)
                    .Chain(Tween.PunchScale(makas, Vector3.one * 0.15f, 0.2f, 4, useUnscaledTime: true))
                    .Chain(Tween.UIAnchoredPosition(makas, makas.anchoredPosition + new Vector2(0, 60f), 0.35f, Ease.OutQuad, useUnscaledTime: true));
            }
            Ses.Cal(Ses.Tur.Tik, 1f, 1.1f);
            Kirpinti(kesNoktasi, kesRenk, 9);
            foreach (var a in kesSonu) a?.Invoke();
            return 1.35f;
        }

        void Kirpinti(Vector2 yer, Color renk, int adet)
        {
            for (int i = 0; i < adet; i++)
            {
                var r = Mekanik.Duz("Kirpinti", alan, new Vector2(UnityEngine.Random.Range(8f, 16f), UnityEngine.Random.Range(6f, 12f)), Color.Lerp(renk, Color.white, UnityEngine.Random.Range(0f, 0.3f)));
                r.anchoredPosition = yer;
                var yon = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(60f, 140f);
                var img = r.GetComponent<UnityEngine.UI.Image>();
                Sequence.Create(useUnscaledTime: true)
                    .Chain(Tween.UIAnchoredPosition(r, yer + yon + new Vector2(0, -40f), 0.6f, Ease.OutQuad, useUnscaledTime: true))
                    .Group(Tween.LocalEulerAngles(r, Vector3.zero, new Vector3(0, 0, UnityEngine.Random.Range(-360f, 360f)), 0.6f, useUnscaledTime: true))
                    .Group(Tween.Alpha(img, 0f, 0.6f, Ease.InQuad, useUnscaledTime: true));
            }
        }

        // ---------------------------------------------------------------- yardımcılar
        RectTransform Grup(string ad, Vector2 mil)
        {
            var g = new GameObject(ad, typeof(RectTransform), typeof(CanvasGroup)); var r = (RectTransform)g.transform;
            r.SetParent(alan, false); r.sizeDelta = Vector2.zero; r.anchoredPosition = mil;
            var cg = g.GetComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false;
            return r;
        }

        /// Grubun içine, alan koordinatıyla (grubun milinden bağımsız) keçe parça.
        static RectTransform KK(string ad, RectTransform ust, Vector2 boy, Color c, float yaricap, Vector2 yer, float aci = 0f, bool dikis = true)
        {
            var r = Mekanik.Kece(ad, ust, boy, c, yaricap, dikis, true);
            r.anchoredPosition = yer - UstYer(ust); r.localEulerAngles = new Vector3(0, 0, aci); return r;
        }

        static RectTransform KD(string ad, RectTransform ust, Vector2 boy, Color c, Vector2 yer, float aci = 0f)
        {
            var r = Mekanik.Duz(ad, ust, boy, c);
            r.anchoredPosition = yer - UstYer(ust); r.localEulerAngles = new Vector3(0, 0, aci); return r;
        }

        static Vector2 UstYer(RectTransform ust) => ust.GetComponent<CanvasGroup>() != null ? ust.anchoredPosition : Vector2.zero;

        /// a'dan b'ye düz çizgi (ip, kurdele şeridi).
        static RectTransform Cizgi(string ad, RectTransform ust, Vector2 a, Vector2 b, float kalinlik, Color c)
        {
            var r = Mekanik.Duz(ad, ust, new Vector2(Vector2.Distance(a, b), kalinlik), c);
            r.pivot = new Vector2(0f, 0.5f); r.anchoredPosition = a - UstYer(ust);
            r.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
            return r;
        }

        /// Grup düşer: kayma + dönme + sönme (InQuad: yerçekimi gibi hızlanır).
        void Dus(RectTransform g, Vector2 kayma, float aci, float sure, float gecikme = 0f, bool son = true)
        {
            kesSonu.Add(() =>
            {
                var s = Sequence.Create(useUnscaledTime: true).ChainDelay(gecikme)
                    .Chain(Tween.UIAnchoredPosition(g, g.anchoredPosition + kayma, sure, Ease.InQuad, useUnscaledTime: true))
                    .Group(Tween.LocalEulerAngles(g, g.localEulerAngles, g.localEulerAngles + new Vector3(0, 0, aci), sure, Ease.OutQuad, useUnscaledTime: true));
                if (son && g.TryGetComponent<CanvasGroup>(out var cg)) s.Group(Tween.Alpha(cg, 0f, sure * 0.5f, Ease.InQuad, startDelay: sure * 0.5f, useUnscaledTime: true));
            });
        }

        /// Grup milinin çevresinde sarkar (aşmalı, sönümlü).
        void Sark(RectTransform g, float aci, float sure = 0.9f, float gecikme = 0f)
        {
            kesSonu.Add(() => Tween.LocalEulerAngles(g, g.localEulerAngles, g.localEulerAngles + new Vector3(0, 0, aci), sure, Ease.OutElastic, startDelay: gecikme, useUnscaledTime: true));
        }

        /// Fiyonk (halkalar, bağ, uçlar) iki yarım grup olarak: sol ve sağ; ölçek 1 = 380 px genişlik.
        void FiyonkKur(Vector2 m, float o, out RectTransform sol, out RectTransform sag, out RectTransform bag)
        {
            sol = Grup("FiyonkSol", m); sag = Grup("FiyonkSag", m);
            for (int i = -1; i <= 1; i += 2)
            {
                var g = i < 0 ? sol : sag;
                KK("Uc", g, new Vector2(52, 150) * o, KRenk, 18 * o, m + new Vector2(i * 46f, -82f) * o, -i * 18f);
                KK("Halka", g, new Vector2(190, 120) * o, KRenk, 60 * o, m + new Vector2(i * 104f, 22f) * o, i * 12f);
                KK("HalkaIc", g, new Vector2(104, 46) * o, KKoyu, 23 * o, m + new Vector2(i * 96f, 20f) * o, i * 12f, false);
            }
            bag = Grup("FiyonkBag", m);
            KK("Bag", bag, new Vector2(72, 78) * o, KKoyu, 26 * o, m);
            KD("BagParilti", bag, new Vector2(26, 8) * o, new Color(1f, 1f, 1f, 0.3f), m + new Vector2(-8f, 22f) * o, 20f);
        }

        // ---------------------------------------------------------------- eski genel şerit
        void SeritCiz()
        {
            for (float x = Sol; x <= Sag; x += 18f)
            {
                var r = Mekanik.Duz("Kurdele", alan, new Vector2(22, 34), Mekanik.KeceKirmizi); r.anchoredPosition = new Vector2(x, KesY(x));
                r.localEulerAngles = new Vector3(0, 0, Mathf.Atan(Mathf.Cos(x / 110f) * 70f / 110f) * Mathf.Rad2Deg);
            }
            var k = new List<Vector2>(); for (float x = Sol; x <= Sag + 0.1f; x += 12f) k.Add(new Vector2(x, KesY(x)));
            KesYolKur(k.ToArray());
            makas.localScale = Vector3.one; Tween.StopAll(makas);
            makas.localEulerAngles = Vector3.zero;
        }

        // ---------------------------------------------------------------- fiyonk (saksı)
        void FiyonkCiz()
        {
            var zemin = Grup("Saksi", Vector2.zero);
            // bitki: saplar, yapraklar, çiçekler
            foreach (var (x, y, a) in new[] { (-50f, 200f, 8f), (22f, 222f, -4f), (80f, 190f, -12f) })
                KD("Sap", zemin, new Vector2(10, 150), YaprakKoyu, new Vector2(x * 0.8f, y - 70f), a);
            foreach (var (x, y, a) in new[] { (-120f, 110f, 28f), (120f, 108f, -28f), (-55f, 140f, 62f), (60f, 146f, -58f), (0f, 104f, 0f) })
                KK("Yaprak", zemin, new Vector2(140, 62), x == 0f ? Yaprak : YaprakKoyu * 1.1f, 31, new Vector2(x, y), a);
            foreach (var (x, y, c) in new[] { (-50f, 200f, new Color(0.92f, 0.55f, 0.62f)), (22f, 222f, new Color(0.95f, 0.72f, 0.40f)), (80f, 190f, new Color(0.92f, 0.55f, 0.62f)) })
            {
                for (int i = 0; i < 5; i++) { float a = i * 72f * Mathf.Deg2Rad; KK("Yaprakcik", zemin, new Vector2(40, 40), c, 20, new Vector2(x + Mathf.Cos(a) * 20f, y + Mathf.Sin(a) * 20f), 0f, false); }
                KK("Gobek", zemin, new Vector2(26, 26), Mekanik.KeceSari, 13, new Vector2(x, y), 0f, false);
            }
            // saksı: ağız, gövde, dip
            KK("Govde", zemin, new Vector2(440, 270), ToprakKoyu, 44, new Vector2(0, -150));
            KK("Dip", zemin, new Vector2(380, 40), ToprakKoyu * 0.88f, 18, new Vector2(0, -282), 0f, false);
            KK("Agiz", zemin, new Vector2(520, 72), Toprak, 22, new Vector2(0, 40));
            KD("AgizParilti", zemin, new Vector2(420, 8), new Color(1f, 1f, 1f, 0.22f), new Vector2(-10, 60));
            // kurdele bandı (iki yarım) + fiyonk
            var bm = new Vector2(0, -90);
            FiyonkKur(bm, 1f, out var sol, out var sag, out var bag);
            KD("BantSol", sol, new Vector2(220, 46), KRenk, new Vector2(-110, -90)).SetAsFirstSibling();
            KD("BantSag", sag, new Vector2(220, 46), KRenk, new Vector2(110, -90)).SetAsFirstSibling();
            kesNoktasi = bm;
            KesYolKur(new Vector2(-70, 40), new Vector2(-10, -86), new Vector2(60, -236));
            Dus(sol, new Vector2(-150, -430), 42f, 0.75f);
            Dus(sag, new Vector2(150, -430), -42f, 0.75f, 0.05f);
            Dus(bag, new Vector2(0, -420), 120f, 0.7f, 0.1f);
            kesSonu.Add(() => Tween.PunchScale(zemin, new Vector3(0.04f, -0.04f, 0f), 0.4f, 5, useUnscaledTime: true));
        }

        // ---------------------------------------------------------------- balon (balonlu sepet)
        void BalonCiz()
        {
            var ust = Grup("BalonSepet", new Vector2(0, -10));
            var balonlar = new[] { (new Vector2(-128, 196), new Color(0.86f, 0.32f, 0.30f)), (new Vector2(150, 188), new Color(0.38f, 0.58f, 0.84f)), (new Vector2(14, 236), new Color(0.98f, 0.78f, 0.32f)) };
            foreach (var (p, c) in balonlar) Cizgi("Ip", ust, p + new Vector2(0, -98), new Vector2(p.x * 0.25f, 62), 4, new Color(0.40f, 0.30f, 0.22f));
            foreach (var (p, c) in balonlar)
            {
                KK("Balon", ust, new Vector2(150, 180), c, 75, p);
                KK("Dugum", ust, new Vector2(26, 20), c * 0.85f, 8, p + new Vector2(0, -94), 0f, false);
                KK("Parilti", ust, new Vector2(30, 48), new Color(1f, 1f, 1f, 0.35f), 15, p + new Vector2(-38, 30), 20f, false);
            }
            // sepet: örgülü gövde, ağız, üstte şekerler
            foreach (var (x, c) in new[] { (-80f, new Color(0.92f, 0.45f, 0.55f)), (-20f, new Color(0.55f, 0.78f, 0.45f)), (45f, new Color(0.98f, 0.80f, 0.35f)), (100f, new Color(0.55f, 0.62f, 0.90f)) })
                KK("Seker", ust, new Vector2(54, 44), c, 20, new Vector2(x, 66), 0f, false);
            KK("Sepet", ust, new Vector2(300, 130), Tahta, 28, new Vector2(0, -8));
            for (int i = 0; i < 3; i++) KD("Orgu", ust, new Vector2(270, 8), TahtaKoyu, new Vector2(0, -44 + i * 30));
            for (int i = 0; i < 6; i++) KD("OrguDik", ust, new Vector2(8, 110), new Color(0.55f, 0.37f, 0.22f, 0.5f), new Vector2(-120 + i * 48, -8));
            KK("SepetAgzi", ust, new Vector2(330, 30), TahtaKoyu, 14, new Vector2(0, 56), 0f, false);
            // kurdele: sepetin dibinden tahtaya; kesim yerinde iki parça (üst parça sepetle uçar, alt parça yere yığılır)
            const float kY = -160f;
            KD("KurdeleUst", ust, new Vector2(54, 92), KRenk, new Vector2(0, (-74f + kY) * 0.5f));
            KD("KurdeleUstGolge", ust, new Vector2(10, 92), KKoyu, new Vector2(-18, (-74f + kY) * 0.5f));
            KK("Tahta", Grup("Tahta", Vector2.zero), new Vector2(660, 64), TahtaKoyu, 16, new Vector2(0, -278));
            var alt = Grup("KurdeleAlt", new Vector2(0, -246));
            KD("KurdeleAlt", alt, new Vector2(54, 246 + kY), KRenk, new Vector2(0, (-246f + kY) * 0.5f));
            KD("KurdeleAltGolge", alt, new Vector2(10, 246 + kY), KKoyu, new Vector2(-18, (-246f + kY) * 0.5f));
            KK("Bag", alt, new Vector2(84, 34), KKoyu, 14, new Vector2(0, -246));
            kesNoktasi = new Vector2(0, kY);
            var k = new List<Vector2>(); for (float x = -150f; x <= 150.1f; x += 15f) k.Add(new Vector2(x, kY + Mathf.Sin(x / 40f) * 8f));
            KesYolKur(k.ToArray());
            // balonlar sepeti uçurur (hafif sallanarak), alt parça tahtaya yığılır
            kesSonu.Add(() =>
            {
                Sequence.Create(useUnscaledTime: true)
                    .Chain(Tween.UIAnchoredPosition(ust, ust.anchoredPosition + new Vector2(30f, 700f), 1.25f, Ease.InSine, useUnscaledTime: true))
                    .Group(Tween.LocalEulerAngles(ust, Vector3.zero, new Vector3(0, 0, -7f), 1.25f, Ease.InOutSine, useUnscaledTime: true));
                Tween.PunchScale(ust, new Vector3(0.05f, 0.05f, 0f), 0.35f, 4, useUnscaledTime: true);
            });
            Sark(alt, -78f, 0.8f);
        }

        // ---------------------------------------------------------------- çamaşır ipi
        void CamasirCiz()
        {
            var zemin = Grup("Zemin", Vector2.zero);
            KK("Cimen", zemin, new Vector2(780, 60), new Color(0.55f, 0.72f, 0.42f), 24, new Vector2(0, -296), 0f, false);
            const float ipY = 190f, kX = -150f;
            foreach (float x in new[] { -320f, 320f })
            {
                KK("Direk", zemin, new Vector2(40, 520), Gri, 16, new Vector2(x, -50));
                KK("Kol", zemin, new Vector2(96, 26), Gri * 0.9f, 12, new Vector2(x, ipY + 14f), 0f, false);
            }
            // sol yarım (sol direkten kesim yerine) + küçük çorap; sağ yarım + çarşaf ve mandallar
            var sol = Grup("IpSol", new Vector2(-320, ipY));
            Cizgi("Ip", sol, new Vector2(-320, ipY), new Vector2(kX, ipY), 9, Krem);
            KK("Corap", sol, new Vector2(48, 92), new Color(0.85f, 0.38f, 0.32f), 16, new Vector2(-250, ipY - 50f), 0f, false);
            KK("CorapMandal", sol, new Vector2(20, 44), new Color(0.45f, 0.70f, 0.85f), 8, new Vector2(-250, ipY + 2f), 0f, false);
            var sag = Grup("IpSag", new Vector2(320, ipY));
            Cizgi("Ip", sag, new Vector2(kX, ipY), new Vector2(320, ipY), 9, Krem);
            var carsaf = Grup("Carsaf", new Vector2(60, ipY));
            KK("Carsaf", carsaf, new Vector2(330, 340), new Color(0.88f, 0.92f, 0.97f), 18, new Vector2(60, ipY - 172f));
            for (int i = 0; i < 3; i++) KD("Cizgi", carsaf, new Vector2(300, 14), new Color(0.90f, 0.55f, 0.60f, 0.7f), new Vector2(60, ipY - 80f - i * 90f));
            foreach (float x in new[] { -80f, 200f }) KK("Mandal", carsaf, new Vector2(22, 54), new Color(0.95f, 0.78f, 0.35f), 9, new Vector2(x, ipY + 4f), 0f, false);
            kesNoktasi = new Vector2(kX, ipY); kesRenk = Krem;
            KesYolKur(new Vector2(kX - 22f, ipY + 96f), new Vector2(kX, ipY), new Vector2(kX + 22f, ipY - 120f));
            Sark(sol, -86f, 1f);
            Sark(sag, 86f, 1f, 0.04f);
            Dus(carsaf, new Vector2(-40f, -330f), 16f, 0.55f, 0.08f, false);
            kesSonu.Add(() => Tween.PunchScale(carsaf, new Vector3(0.08f, -0.12f, 0f), 0.35f, 4, startDelay: 0.62f, useUnscaledTime: true));
        }

        // ---------------------------------------------------------------- limonata sebili musluğu
        void SebilCiz()
        {
            var zemin = Grup("Sebil", Vector2.zero);
            KK("Ayak", zemin, new Vector2(380, 44), TahtaKoyu, 16, new Vector2(-20, -282));
            KK("Kaide", zemin, new Vector2(240, 96), Tahta, 18, new Vector2(-40, -214));
            KK("Cam", zemin, new Vector2(300, 340), new Color(0.82f, 0.92f, 0.90f), 56, new Vector2(-40, 0));
            KK("Limonata", zemin, new Vector2(266, 236), new Color(0.98f, 0.86f, 0.42f), 46, new Vector2(-40, -42), 0f, false);
            foreach (var p in new[] { new Vector2(-100, -20), new Vector2(10, 30), new Vector2(-30, -100) })
            {
                KK("Limon", zemin, new Vector2(72, 72), new Color(1f, 0.97f, 0.80f), 36, p, 0f, false);
                KK("LimonIc", zemin, new Vector2(58, 58), Mekanik.KeceSari, 29, p, 0f, false);
            }
            KK("Buz", zemin, new Vector2(42, 42), new Color(1f, 1f, 1f, 0.55f), 10, new Vector2(40, -60), 18f, false);
            KD("Parilti", zemin, new Vector2(18, 230), new Color(1f, 1f, 1f, 0.35f), new Vector2(-160, 10));
            KK("Kapak", zemin, new Vector2(320, 50), Tahta, 20, new Vector2(-40, 192));
            KK("Topuz", zemin, new Vector2(56, 38), TahtaKoyu, 16, new Vector2(-40, 228), 0f, false);
            // musluk: boru, baş, kol (kurdele kesilince kol kalkar, limonata damlar)
            KK("Boru", zemin, new Vector2(140, 44), Gri, 18, new Vector2(146, -128));
            KK("MuslukBas", zemin, new Vector2(64, 96), Gri * 0.92f, 18, new Vector2(214, -154));
            KK("Agiz", zemin, new Vector2(30, 26), Gri * 0.7f, 8, new Vector2(214, -208), 0f, false);
            var kol = Grup("Kol", new Vector2(214, -108));
            KK("Kol", kol, new Vector2(30, 90), new Color(0.40f, 0.42f, 0.46f), 12, new Vector2(214, -68));
            // kurdele: kolla boruyu saran bant + fiyonk (iki yarım)
            var bm = new Vector2(214, -118);
            FiyonkKur(bm, 0.64f, out var sol, out var sag, out var bag);
            KD("BantSol", sol, new Vector2(40, 70), KRenk, bm + new Vector2(-6, 14), 8f).SetAsFirstSibling();
            KD("BantSag", sag, new Vector2(40, 70), KRenk, bm + new Vector2(6, -18), 8f).SetAsFirstSibling();
            kesNoktasi = bm;
            KesYolKur(new Vector2(60, -92), new Vector2(bm.x, bm.y), new Vector2(355, -142));
            Dus(sol, new Vector2(-70, -260), 50f, 0.7f);
            Dus(sag, new Vector2(70, -260), -50f, 0.7f, 0.05f);
            Dus(bag, new Vector2(0, -250), 110f, 0.65f, 0.08f);
            kesSonu.Add(() =>
            {
                Tween.LocalEulerAngles(kol, Vector3.zero, new Vector3(0, 0, -38f), 0.45f, Ease.OutBack, startDelay: 0.15f, useUnscaledTime: true);
                for (int i = 0; i < 3; i++)
                {
                    var d = KK("Damla", zemin, new Vector2(20, 26), new Color(0.98f, 0.84f, 0.36f), 10, new Vector2(214, -222), 0f, false);
                    d.localScale = Vector3.zero;
                    Sequence.Create(useUnscaledTime: true).ChainDelay(0.4f + i * 0.25f)
                        .Chain(Tween.Scale(d, Vector3.one, 0.08f, useUnscaledTime: true))
                        .Chain(Tween.UIAnchoredPositionY(d, -256f, 0.18f, Ease.InQuad, useUnscaledTime: true))
                        .Chain(Tween.Scale(d, new Vector3(1.6f, 0.3f, 1f), 0.1f, useUnscaledTime: true));
                }
            });
        }
    }
}
