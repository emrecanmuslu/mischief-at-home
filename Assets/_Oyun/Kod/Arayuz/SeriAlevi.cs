using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Galibiyet serisinin kademeli alevi (2026-12-28, Alev.dc.html): yuvarlak zemin üstünde katmanlı alev sprite'ları
    /// (Resources/Arayuz/Seri; Araclar/Arayuz/Seri/alev_uret.py). Kademe büyüdükçe alev büyür, katmanı artar, daha hızlı titrer;
    /// harlıda hale ve kıvılcım, MAX'ta koyu zemin, altın çerçeve, dönen kesik halka ve "MAX" etiketi. Titreme/kıvılcım/halka
    /// PrimeTween döngüleridir (gerçek zaman: oyun donukken de); yalnız nesne görünürken (OnEnable) çalışır, Update yok.
    /// "mini": üst sayaç rozeti (yalnız zemin + alev). "catlak": seri bozuldu (solmuş, çatlak, durgun).
    /// </summary>
    public class SeriAlevi : MonoBehaviour
    {
        static Sprite sDis, sOrta, sIc, sCatlak, sHalka, sDaire;
        public static Sprite Daire { get { Yukle(); return sDaire; } }
        public static Sprite HalkaDolu => Resources.Load<Sprite>("Arayuz/Seri/halka_dolu");

        static void Yukle()
        {
            if (sDis != null) return;
            sDis = Resources.Load<Sprite>("Arayuz/Seri/alev_dis"); sOrta = Resources.Load<Sprite>("Arayuz/Seri/alev_orta");
            sIc = Resources.Load<Sprite>("Arayuz/Seri/alev_ic"); sCatlak = Resources.Load<Sprite>("Arayuz/Seri/alev_catlak");
            sHalka = Resources.Load<Sprite>("Arayuz/Seri/halka_kesik"); sDaire = Resources.Load<Sprite>("Arayuz/Seri/daire");
        }

        public static Color R(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }

        // kademe tablosu (1..5): zemin çapı, alev boyu (100x120 kutu), alevin yukarı kayması, titreme süreleri, renkler
        static readonly float[] ZeminCap = { 0, 110, 118, 126, 134, 140 };
        static readonly Vector2[] AlevBoy = { default, new(44, 54), new(60, 72), new(76, 92), new(96, 116), new(112, 134) };
        static readonly float[] Kayma = { 0, 0, 0, 0, 12, 20 };
        static readonly float[][] Titre = { null, new[] { 1.4f }, new[] { 1.1f, 0.8f }, new[] { 0.85f, 0.65f, 0.5f }, new[] { 0.6f, 0.45f, 0.35f }, new[] { 0.4f, 0.3f, 0.25f } };
        static readonly string[][] Renk = { null, new[] { "#C9A27E" }, new[] { "#E07B39", "#F2B347" }, new[] { "#E07B39", "#F2B347", "#FCE6B0" },
            new[] { "#D9562B", "#F08A2E", "#FFE08A" }, new[] { "#D9442B", "#F5A623", "#FFF6D6" } };
        static readonly string[] ZeminRenk = { "", "#EADBC8", "#FCE6D3", "#FCE6D3", "#FBD3B5", "#3A2C22" };
        /// Kademenin ana rengi (rozet, çubuk).
        public static Color AnaRenk(int k) => k <= 0 ? R("#C9A27E") : R(Renk[k][0]);

        int kademe; float cap; bool mini, catlak;
        RectTransform alevKap, halka, hale; readonly System.Collections.Generic.List<RectTransform> katman = new();
        readonly System.Collections.Generic.List<(RectTransform r, float sure, float gecikme)> kivilcim = new();
        readonly System.Collections.Generic.List<Sequence> diziler = new(); Sequence zip, halkaDizi;
        public int Kademesi => kademe;

        /// Kurar (öncekini siler). cap: MAX zemin çapı (px); öbür kademeler orantılı küçüktür.
        public void Kur(int seriSayi, float cap, bool mini = false, bool catlak = false)
        {
            Yukle();
            Durdur();
            for (int i = transform.childCount - 1; i >= 0; i--) Destroy(transform.GetChild(i).gameObject);
            katman.Clear(); kivilcim.Clear(); halka = hale = null;
            this.cap = cap; this.mini = mini; this.catlak = catlak;
            kademe = catlak ? 3 : Mathf.Clamp(Seri.Kademe(seriSayi), 1, 5);
            bool sonuk = !catlak && seriSayi <= 0; // seri yok (davet): sönük, yavaş titreyen küçük kıvılcım
            var r = (RectTransform)transform; r.sizeDelta = new Vector2(cap, cap);
            float s = cap / 140f;
            int k = kademe;
            float zc = (mini ? 140f : ZeminCap[k]) * s;
            if (catlak)
            {
                // seri bozuldu: solmuş gri daire, açık renkli durgun alev, ortasında çatlak
                Daireci("Zemin", transform, zc, R("#B9A897"), Vector2.zero);
                alevKap = Kap("Alev", transform, AlevBoy[3] * s * 0.95f, Vector2.zero);
                Katman(sDis, R("#F1E4CF")); var c = Katman(sCatlak, R("#B9A897")); katman.Remove(c);
                return;
            }
            if (sonuk)
            {
                Daireci("Zemin", transform, ZeminCap[1] * s, R("#EADBC8"), Vector2.zero);
                alevKap = Kap("Alev", transform, AlevBoy[1] * s * 0.8f, new Vector2(0, Kayma[1] * s * 0.6f));
                Katman(sDis, R("#D9B892")); Katman(sOrta, R("#EADBC8"));
                if (isActiveAndEnabled) Baslat();
                return;
            }
            if (!mini && k >= 4)
            {
                hale = Daireci("Hale", transform, (k == 5 ? 164f : 140f) * s, R(k == 5 ? "#F5C04A" : "#F9C38F"), new Vector2(0, -6f * s));
                if (k == 5)
                {
                    halka = Mekanik.Duz("Halka", transform, new Vector2(164f, 164f) * s, R("#B07E1E"));
                    halka.anchoredPosition = new Vector2(0, -6f * s); halka.GetComponent<Image>().sprite = sHalka;
                }
            }
            if (k == 5) Daireci("Cerceve", transform, zc + 10f * s, R("#E0A93B"), Vector2.zero);
            // (eski çocuklar Destroy ile kare sonuna kadar durur: adla aranmaz, dönen nesne kullanılır)
            Daireci("Zemin", transform, zc, mini && k < 5 ? AnaRenk(k) : R(ZeminRenk[k]), Vector2.zero);
            var boy = (mini ? AlevBoy[k] * (0.62f + 0.07f * k) : AlevBoy[k]) * s;
            alevKap = Kap("Alev", transform, boy, new Vector2(0, (mini ? 0f : Kayma[k]) * s));
            var sp = new[] { sDis, sOrta, sIc };
            // mini (üst sayaç, kart rozeti): kademe renginde daire üstünde açık renkli alev (simge dili: beyaz simge renkli zeminde)
            var mr = new[] { "#FFFFFF", "#FCE6B0", "#F5A623" };
            for (int i = 0; i < Renk[k].Length; i++) Katman(sp[i], mini && k < 5 ? R(mr[i]) : R(Renk[k][i]));
            if (k == 5) { var ck = Daireci("Cekirdek", alevKap, 12f * s * (boy.x / (112f * s)), Color.white, new Vector2(0, -boy.y * 0.32f)); ck.sizeDelta = new Vector2(ck.sizeDelta.x, ck.sizeDelta.x * 1.35f); }
            if (!mini && k >= 4)
            {
                // kıvılcımlar (Alev.dc.html): zemin kutusunda sol-üst koordinat, çap, renk, süre, gecikme
                var liste = k == 4
                    ? new (float x, float y, float d, string c, float t, float g)[] { (40, 18, 7, "#F08A2E", 1.1f, 0f), (86, 26, 6, "#F2B347", 1.3f, 0.4f), (64, 8, 5, "#D9562B", 0.9f, 0.7f) }
                    : new (float x, float y, float d, string c, float t, float g)[] { (30, 14, 7, "#F5A623", 0.8f, 0f), (100, 20, 7, "#FFE08A", 0.9f, 0.3f), (62, 0, 6, "#FFFFFF", 0.7f, 0.5f), (46, 4, 5, "#D9442B", 1f, 0.15f), (84, 6, 5, "#F5A623", 0.85f, 0.6f) };
                float b = ZeminCap[k];
                foreach (var q in liste)
                {
                    var kr = Daireci("Kivilcim", transform, q.d * 1.6f * s, R(q.c), new Vector2(q.x - b * 0.5f, b * 0.5f - q.y) * s);
                    kivilcim.Add((kr, q.t, q.g));
                }
            }
            if (k == 5 && !mini)
            {
                var m = Mekanik.Kece("Max", transform, new Vector2(84f, 30f) * s, R("#E0A93B"), 10f * s, false, true);
                m.anchoredPosition = new Vector2(0, -zc * 0.5f - 4f * s);
                var t = Mekanik.Yazi("Yazi", m, new Vector2(80f, 28f) * s, Vector2.zero, 22f * s, R("#3A2C22"), "MAX");
                t.characterSpacing = 8f; t.fontSizeMin = 10f;
            }
            if (isActiveAndEnabled) Baslat();
        }

        RectTransform Katman(Sprite sp, Color c)
        {
            var l = Mekanik.Duz("Katman", alevKap, alevKap.sizeDelta, c);
            l.anchorMin = l.anchorMax = new Vector2(0.5f, 0f); l.pivot = new Vector2(0.5f, 0f); l.anchoredPosition = Vector2.zero;
            l.GetComponent<Image>().sprite = sp; katman.Add(l);
            return l;
        }

        static RectTransform Kap(string ad, Transform ust, Vector2 boy, Vector2 yer)
        {
            var g = new GameObject(ad, typeof(RectTransform)); var r = (RectTransform)g.transform; r.SetParent(ust, false);
            r.sizeDelta = boy; r.anchoredPosition = yer; r.pivot = new Vector2(0.5f, 0.5f);
            return r;
        }

        static RectTransform Daireci(string ad, Transform ust, float cap, Color c, Vector2 yer)
        {
            var r = Mekanik.Duz(ad, ust, new Vector2(cap, cap), c); r.anchoredPosition = yer;
            r.GetComponent<Image>().sprite = sDaire;
            return r;
        }

        void OnEnable() { if (alevKap != null) Baslat(); }
        void OnDisable() { Durdur(); if (zip.isAlive) zip.Stop(); transform.localScale = Vector3.one; transform.localEulerAngles = Vector3.zero; }

        void Baslat()
        {
            Durdur();
            if (catlak || kademe <= 0) return;
            var t = Titre[kademe];
            for (int i = 0; i < katman.Count; i++)
            {
                var l = katman[i]; float d = t[Mathf.Min(i, t.Length - 1)];
                bool ters = i % 2 == 1;
                l.localScale = ters ? new Vector3(0.96f, 1.07f, 1f) : new Vector3(1.03f, 0.97f, 1f);
                Tween.Scale(l, ters ? new Vector3(1.03f, 0.97f, 1f) : new Vector3(0.96f, 1.07f, 1f), d, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                Tween.LocalEulerAngles(l, new Vector3(0, 0, ters ? -2f : 2f), new Vector3(0, 0, ters ? 2f : -2f), d, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            }
            if (hale != null)
            {
                float d = kademe == 5 ? 0.5f : 0.8f;
                hale.localScale = Vector3.one * 0.92f;
                Tween.Scale(hale, 1.08f, d, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                var im = hale.GetComponent<Image>(); var c = im.color; c.a = 0.55f; im.color = c;
                Tween.Alpha(im, 0.9f, d, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            }
            if (halka != null) Tween.LocalEulerAngles(halka, Vector3.zero, new Vector3(0, 0, -360f), 6f, Ease.Linear, -1, useUnscaledTime: true);
            float s = cap / 140f;
            foreach (var (r, sure, gecikme) in kivilcim)
            {
                var im = r.GetComponent<Image>(); var y0 = r.anchoredPosition.y;
                var c = im.color; c.a = 0f; im.color = c;
                diziler.Add(Sequence.Create(-1, useUnscaledTime: true)
                    .ChainDelay(gecikme)
                    .Chain(Tween.UIAnchoredPositionY(r, y0, y0 + 46f * s, sure, Ease.OutQuad))
                    .Group(Tween.Alpha(im, 1f, 0f, sure, Ease.InQuad)));
            }
        }

        void Durdur()
        {
            foreach (var l in katman) if (l != null) Tween.StopAll(l);
            if (hale != null) { Tween.StopAll(hale); Tween.StopAll(hale.GetComponent<Image>()); }
            if (halka != null) Tween.StopAll(halka);
            foreach (var d in diziler) if (d.isAlive) d.Stop();
            diziler.Clear();
            if (halkaDizi.isAlive) halkaDizi.Stop();
            if (alevKap != null) Tween.StopAll(alevKap);
        }

        /// Kademe atlandı / seri arttı: rozet zıplar, alev "püf" diye harlanır.
        public void Zipla(bool sesli = true)
        {
            var r = (RectTransform)transform;
            if (zip.isAlive) zip.Stop();
            r.localScale = Vector3.one; r.localEulerAngles = Vector3.zero;
            zip = Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Scale(r, new Vector3(0.6f, 0.6f, 1f), new Vector3(1.15f, 1.15f, 1f), 0.36f, Ease.OutQuad))
                .Group(Tween.LocalEulerAngles(r, new Vector3(0, 0, -10f), new Vector3(0, 0, 4f), 0.36f, Ease.OutQuad))
                .Chain(Tween.Scale(r, Vector3.one, 0.24f, Ease.OutBack))
                .Group(Tween.LocalEulerAngles(r, new Vector3(0, 0, 4f), Vector3.zero, 0.24f));
            if (alevKap != null)
            {
                Tween.StopAll(alevKap); alevKap.localScale = Vector3.one;
                Tween.Scale(alevKap, new Vector3(0.5f, 0.3f, 1f), Vector3.one, 0.45f, Ease.OutBack, startDelay: 0.08f, useUnscaledTime: true);
            }
            if (sesli) { Ses.Cal(Ses.Tur.Tepki, 0.7f, 0.85f); Titresim.Cal(Titresim.Tur.Orta); }
        }

        /// MAX'a ilk ulaşınca: altın halka hızla döner, rozet parlar, kısa kutlama sesi.
        public void MaxKutla()
        {
            if (halka != null)
            {
                if (halkaDizi.isAlive) halkaDizi.Stop();
                Tween.StopAll(halka);
                halkaDizi = Sequence.Create(useUnscaledTime: true)
                    .Chain(Tween.LocalEulerAngles(halka, Vector3.zero, new Vector3(0, 0, -720f), 1.1f, Ease.OutCubic))
                    .ChainCallback(this, a => { if (a.halka != null && a.isActiveAndEnabled) Tween.LocalEulerAngles(a.halka, Vector3.zero, new Vector3(0, 0, -360f), 6f, Ease.Linear, -1, useUnscaledTime: true); });
                Tween.PunchScale((RectTransform)transform, Vector3.one * 0.12f, 0.6f, 6, useUnscaledTime: true);
            }
            Ses.Cal(Ses.Tur.Konfeti, 0.6f, 1.1f); Ses.Cal(Ses.Tur.Isilti, 0.8f, 1.2f);
            Titresim.Cal(Titresim.Tur.Basari);
        }
    }
}
