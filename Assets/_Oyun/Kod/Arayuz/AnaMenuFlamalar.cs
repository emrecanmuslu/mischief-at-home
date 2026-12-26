using System;
using System.Collections;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ana menünün orta alanı, V2 "Bayraklı yay" (tur11, kullanıcı seçimi 2026-12-21). Canlı 3B oda penceresinin yerine:
    /// iki çivi arasında sarkan ipte her dünya için bir keçe flama (kaldığın dünya büyük ve renkli, biten dünyada dikişli tik,
    /// kilitli dünya gri ve asma kilitli, son flama "Yakında"), altta yarım yay boyunca iğneyle dikilen ilerleme ("32 / 40")
    /// ve dünyanın adı/yıldızı şeridi. Açık flamaya dokununca Bölümler o dünyaya açılır; kilitliye dokununca flama silkelenir
    /// ve ne kaldığı söylenir. Yeni dünya açılınca (bir kez) biten flamaya tik dikilir, yenisinin kilidi düşer, renklenir, büyür.
    /// Bölümler ekranındaki kendi kutlamasından ayrı anahtarla tutulur (ikisi ayrı ekranlarda, birbirini beklemez).
    /// Veriler (dünya ilk seviyesi, sayısı, adı, rengi) Bölümler ekranından (HaritaEkrani) okunur. Update yok: tween ve olay.
    /// Animasyonlu parçalar kendi alt tuvalinde (SahneKurucu.AnaFlama); menü kapanınca her şey durur.
    /// </summary>
    public class AnaMenuFlamalar : MonoBehaviour
    {
        // ölçüler (SahneKurucu.AnaFlama ile ortak; taslak 324 px sahne → arayüz ~3 kat)
        public const float IcGenis = 1000f, IcBoy = 900f;
        public const float FlamaG = 270f, FlamaY = 354f, Kucuk = 0.667f, Bosluk = 24f;
        public const float IpBoy = 96f * IcGenis / 1024f;
        public const float YayG = 520f, YayY = 272f, YayYari = 222f, YayAlt = 110f;
        public const float UstPay = 24f, AltPay = 22f;

        public HaritaEkrani harita;
        public RectTransform ust, alt;
        public Flama[] flamalar;
        public Image yayIplik;
        public RectTransform yay, igne, igneIc;
        public TMP_Text sayi;
        public Kece serit;
        public TMP_Text seritAd, seritSayi;
        public RectTransform seritYildiz;
        public Kece yeni;
        public TMP_Text yeniYazi;

        public event Action<int> DunyaSecildi;
        public event Action<string> Bildir;
        /// Açılış kutlaması (tik dikilir / kilit düşer) sürüyor ya da başlamak üzere: menünün kendiliğinden açtığı panolar biraz bekler.
        public bool KutlamaBekliyor { get; private set; }

        const string KAcilan = "ana.flamaAcilan", KBiten = "ana.flamaBiten", KYay = "ana.yayGorulen";
        const float SeritPay = 44f, SeritYukseklik = 84f, SeritEnCok = 940f;

        Func<int, int> yildizOku; int acik = -1, sonTik = -1;
        bool bagli; Coroutine anRutin; Tween dolTw, igneTw, dikTw, yeniTw;
        Vector2[] konA, konB; float[] olcA, olcB;

        int N => harita != null && harita.dunyaIlk != null && flamalar != null ? Mathf.Min(harita.dunyaIlk.Length, flamalar.Length) : 0;

        void Awake() => Bagla();

        void Bagla()
        {
            if (bagli || flamalar == null) return; bagli = true;
            for (int i = 0; i < flamalar.Length; i++) if (flamalar[i] != null) { flamalar[i].dunya = i; flamalar[i].Dokunuldu += FlamaDokunuldu; }
        }

        void OnDisable() => AnDur();
        void OnRectTransformDimensionsChange() { if (isActiveAndEnabled) Sigdir(); }

        // ---------------- veri ----------------
        bool Kilitli(int w) => harita.dunyaAdet[w] == 0 || harita.dunyaIlk[w] > acik;
        string Ad(int w) => harita.dunyaAd != null && w < harita.dunyaAd.Length && harita.dunyaAd[w] != null ? harita.dunyaAd[w].ToString() : (w + 1).ToString();
        Color Renk(int w) => harita.dunyaRenk != null && w < harita.dunyaRenk.Length ? harita.dunyaRenk[w] : Color.gray;

        (int bitti, int yildiz) Ilerleme(int w)
        {
            int b = 0, y = 0;
            if (yildizOku == null) return (0, 0);
            for (int i = harita.dunyaIlk[w]; i < harita.dunyaIlk[w] + harita.dunyaAdet[w]; i++) { int s = yildizOku(i); y += s; if (s > 0) b++; }
            return (b, y);
        }

        bool Bitti(int w) { int a = harita.dunyaAdet[w]; return a > 0 && Ilerleme(w).bitti >= a; }

        int DunyaBul(int seviye)
        {
            for (int w = N - 1; w >= 0; w--) if (harita.dunyaAdet[w] > 0 && seviye >= harita.dunyaIlk[w]) return w;
            return 0;
        }

        /// Kilitli dünyaya dokununca söylenen (Bölümler rafındaki kartla aynı metin).
        string KilitMetni(int w)
        {
            if (harita.dunyaAdet[w] == 0 || w == 0) return Dil.T("harita.dunyaYakinda", "Bu dünya yakında geliyor!");
            var (ob, _) = Ilerleme(w - 1);
            return Dil.F("harita.kartKilit", "{0} bitince açılır · {1}/{2}", Ad(w - 1), ob, harita.dunyaAdet[w - 1]);
        }

        // ---------------- göster ----------------
        /// Menü her açılışında (ana ekran görünür olduktan sonra). acik: oynanabilen son seviye; ilk: uygulama açılışı.
        public void Goster(int acik, Func<int, int> yildizOku, bool ilk)
        {
            Bagla();
            int n = N; if (n == 0) return;
            AnDur();
            this.acik = acik; this.yildizOku = yildizOku;
            int c = DunyaBul(acik);
            int biten = -1; for (int w = 0; w < n; w++) if (Bitti(w)) biten = w;
            // anahtarlar yoksa (ilk kurulum ya da bu sürümden önceki oyuncu) geçmiş anlar kutlanmaz
            if (!Kayit.HasKey(KAcilan)) Kayit.SetInt(KAcilan, c);
            if (!Kayit.HasKey(KBiten)) Kayit.SetInt(KBiten, biten);
            int acilan = Kayit.GetInt(KAcilan, 0), gorBiten = Kayit.GetInt(KBiten, -1);
            bool yeniDunya = c > acilan && c > 0;
            int tikPop = biten > gorBiten ? biten : -1;            // tiki dikilecek dünya
            int buyukA = yeniDunya ? c - 1 : c;
            for (int i = 0; i < flamalar.Length; i++) flamalar[i].gameObject.SetActive(i < n);
            for (int w = 0; w < n; w++)
            {
                bool kilit = Kilitli(w) || (yeniDunya && w == c);
                Durum(w, kilit, Bitti(w) && w != tikPop);
            }
            Yerlesim(buyukA, ref konA, ref olcA);
            Uygula(konA, olcA);
            for (int w = 0; w < n; w++) flamalar[w].Salla(w == buyukA ? 2.2f : 3.4f, 1.6f + 0.21f * w, 0.17f * w);
            Sigdir();

            int d = buyukA;
            int kayitli = Kayit.GetInt(KYay, -1);
            var (b, _) = Ilerleme(d);
            float bas = ilk || kayitli / 1000 != d ? 0f : Mathf.Min(kayitli % 1000, b);
            Serit(d, false);
            YayKur(d, bas);
            KutlamaBekliyor = yeniDunya || tikPop >= 0;
            if (KutlamaBekliyor) { YayDol(d, bas, b, 0.35f); anRutin = StartCoroutine(Kutlama(c, yeniDunya, tikPop, biten)); }
            else { YayDol(d, bas, b, ilk ? 0.8f : 0.85f); Kayit.SetInt(KYay, d * 1000 + b); } // dolum, orta alan Getir sırasında belirdikten sonra (OyunAkisi.Getir: yukarıdan aşağı 5. öğe)
            IgneBekle();
        }

        void Durum(int w, bool kilit, bool tikli)
        {
            var f = flamalar[w];
            f.govde.color = kilit ? harita.kartKilitRengi : Renk(w);
            f.simge.color = new Color(1f, 1f, 1f, kilit ? 0.55f : 1f);
            f.kilit.gameObject.SetActive(kilit);
            f.kilit.anchoredPosition = KilitYeri; f.kilit.localEulerAngles = Vector3.zero; f.kilit.localScale = Vector3.one;
            f.tik.gameObject.SetActive(tikli && !kilit); f.tik.localScale = Vector3.one;
        }

        /// Kilit ve tik rozetinin flamadaki yeri (simgenin sağ altı).
        public static readonly Vector2 KilitYeri = new(FlamaG * 0.27f, -FlamaY * 0.6f);

        // ---------------- yerleşim ----------------
        /// İpin flama tutturulan noktasının yüksekliği (ust grubunun tepesinden, aşağı eksi). Doku: iki çivi arası parabol.
        public static float IpY(float x)
        {
            const float k = IcGenis / 1024f;
            float u = x / (480f * k);
            return -k * (40f + 46f * (1f - u * u));
        }

        void Yerlesim(int buyuk, ref Vector2[] kon, ref float[] olc)
        {
            int n = N;
            if (kon == null || kon.Length != n) { kon = new Vector2[n]; olc = new float[n]; }
            float top = 0f;
            for (int w = 0; w < n; w++) { olc[w] = w == buyuk ? 1f : Kucuk; top += FlamaG * olc[w]; }
            top += Bosluk * (n - 1);
            float x = -top / 2f;
            for (int w = 0; w < n; w++)
            {
                float g = FlamaG * olc[w];
                float cx = x + g / 2f;
                kon[w] = new Vector2(cx, IpY(cx) + 6f);
                x += g + Bosluk;
            }
        }

        void Uygula(Vector2[] kon, float[] olc)
        {
            for (int w = 0; w < kon.Length; w++)
            {
                var t = (RectTransform)flamalar[w].transform;
                t.anchoredPosition = kon[w]; t.localScale = new Vector3(olc[w], olc[w], 1f);
            }
            // büyük flama öbürlerinin önünde
            int b = 0; for (int w = 1; w < olc.Length; w++) if (olc[w] > olc[b]) b = w;
            flamalar[b].transform.SetAsLastSibling();
        }

        /// Alan boyuna göre: içerik ölçeklenir; uzun ekranda fazla boyun çoğu kenarlara (ip logoya, yay OYNA'ya yaklaşmasın), üçte biri ortaya.
        void Sigdir()
        {
            if (ust == null || alt == null) return;
            var r = ((RectTransform)transform).rect;
            if (r.width < 1f || r.height < 1f) return;
            float s = Mathf.Min(r.width / (IcGenis + 40f), r.height / IcBoy, 1.1f);
            float fazla = Mathf.Max(0f, r.height - IcBoy * s);
            ust.localScale = alt.localScale = new Vector3(s, s, 1f);
            ust.anchoredPosition = new Vector2(0f, -(UstPay * s + fazla * 0.36f));
            alt.anchoredPosition = new Vector2(0f, AltPay * s + fazla * 0.30f);
        }

        // ---------------- yay ve iğne ----------------
        int yayDunya;

        void YayKur(int w, float deger) { yayDunya = w; YayAyarla(deger); }

        void YayAyarla(float v)
        {
            int adet = Mathf.Max(1, harita.dunyaAdet[yayDunya]);
            float oran = Mathf.Clamp01(v / adet);
            yayIplik.fillAmount = oran;
            // iğne yayın ucunda; uçlarda tabana yatmasın diye 14°–166° arasında kalır
            float aci = Mathf.Clamp(Mathf.PI * (1f - oran), 14f * Mathf.Deg2Rad, 166f * Mathf.Deg2Rad);
            igne.anchoredPosition = new Vector2(Mathf.Cos(aci), Mathf.Sin(aci)) * (YayYari + 6f);
            igne.localEulerAngles = new Vector3(0, 0, aci * Mathf.Rad2Deg - 90f);
            int tam = Mathf.RoundToInt(v);
            sayi.SetText("{0}<size=58%><color=#A07A5A> / {1}</color></size>", tam, harita.dunyaAdet[yayDunya]);
            if (sonTik >= 0 && tam > sonTik) { sonTik = tam; Ses.Cal(Ses.Tur.Tik, 0.22f, 1.6f); }
        }

        /// İplik bas'tan son'a dikilerek ilerler; iğne yay boyunca gider ve diker. Az adımda her dikişte hafif tık.
        void YayDol(int w, float bas, float son, float gecikme)
        {
            dolTw.Stop(); dikTw.Stop();
            yayDunya = w;
            if (son <= bas + 0.01f) { YayAyarla(son); return; }
            float fark = son - bas;
            float sure = Mathf.Clamp(0.35f + fark * 0.09f, 0.5f, 1.4f);
            sonTik = fark <= 6f ? Mathf.FloorToInt(bas) : -1;
            YayAyarla(bas);
            dolTw = Tween.Custom(this, bas, son, sure, (t, v) => t.YayAyarla(v), Ease.InOutSine, startDelay: gecikme, useUnscaledTime: true)
                .OnComplete(this, t => { t.sonTik = -1; t.dikTw.Stop(); t.IgneBekle(); });
            igneTw.Stop(); igneIc.anchoredPosition = Vector2.zero; igneIc.localEulerAngles = Vector3.zero;
            // dikiş: iğne hızlıca batıp çıkar
            dikTw = Tween.Custom(this, 0f, 1f, 0.11f, (t, v) => t.igneIc.anchoredPosition = new Vector2(0f, -14f * v), Ease.InOutSine,
                -1, CycleMode.Yoyo, startDelay: gecikme, useUnscaledTime: true);
            if (fark > 6f) Ses.Cal(Ses.Tur.Tik, 0.3f, 1.5f);
        }

        /// Dikiş bitince iğne yavaşça sallanır (taslaktaki gibi), yalnız menü açıkken.
        void IgneBekle()
        {
            if (dolTw.isAlive || !isActiveAndEnabled) return;
            igneTw.Stop(); dikTw.Stop();
            igneTw = Tween.Custom(this, 0f, 1f, 0.7f, (t, v) =>
            {
                t.igneIc.anchoredPosition = new Vector2(3f * v, 4f * v);
                t.igneIc.localEulerAngles = new Vector3(0, 0, -8f * v);
            }, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
        }

        // ---------------- şerit ----------------
        void Serit(int w, bool yeniGoster)
        {
            var (_, yil) = Ilerleme(w);
            serit.RenkAyarla(Renk(w));
            seritAd.text = Ad(w);
            seritSayi.text = $"{yil}/{harita.dunyaAdet[w] * 3}";
            // genişlik yazıya göre (taşma yok): [pay][ad][26][yıldız 52][8][sayı][pay]; sığmazsa ad küçülür
            float adBoy = seritAd.fontSizeMax, sayBoy = seritSayi.fontSizeMax;
            seritAd.enableAutoSizing = false; seritSayi.enableAutoSizing = false;
            seritAd.fontSize = adBoy; seritSayi.fontSize = sayBoy;
            float aw = seritAd.GetPreferredValues(seritAd.text, 2000f, 100f).x + 4f;
            float sw = seritSayi.GetPreferredValues(seritSayi.text, 2000f, 100f).x + 4f;
            const float ara = 26f + 52f + 8f;
            float toplam = SeritPay * 2f + aw + ara + sw;
            if (toplam > SeritEnCok)
            {
                float k = Mathf.Max(0.6f, (SeritEnCok - SeritPay * 2f - ara - sw) / aw);
                seritAd.fontSize = adBoy * k; aw *= k; toplam = Mathf.Min(SeritEnCok, SeritPay * 2f + aw + ara + sw);
                aw = toplam - SeritPay * 2f - ara - sw;
            }
            var st = (RectTransform)serit.transform;
            st.sizeDelta = new Vector2(toplam, SeritYukseklik);
            float x = -toplam / 2f + SeritPay;
            var ar = seritAd.rectTransform; ar.sizeDelta = new Vector2(aw, ar.sizeDelta.y); ar.anchoredPosition = new Vector2(x + aw / 2f, ar.anchoredPosition.y);
            x += aw + 26f;
            seritYildiz.anchoredPosition = new Vector2(x + 26f, seritYildiz.anchoredPosition.y);
            x += 52f + 8f;
            var sr = seritSayi.rectTransform; sr.sizeDelta = new Vector2(sw, sr.sizeDelta.y); sr.anchoredPosition = new Vector2(x + sw / 2f, sr.anchoredPosition.y);
            // "YENİ" rozeti: yeni açılan dünyada, o dünyanın ilk seviyesi bitene dek şeridin sağ üst köşesinde
            bool yeniVar = yeniGoster || (w > 0 && Ilerleme(w).bitti == 0 && !Kilitli(w));
            yeniTw.Stop();
            yeni.gameObject.SetActive(yeniVar);
            if (yeniVar)
            {
                yeniYazi.text = Dil.T("ana.flamaYeni", "YENİ");
                yeniYazi.enableAutoSizing = false; yeniYazi.fontSize = yeniYazi.fontSizeMax;
                float yw = Mathf.Min(260f, yeniYazi.GetPreferredValues(yeniYazi.text, 2000f, 100f).x + 4f);
                yeniYazi.rectTransform.sizeDelta = new Vector2(yw, yeniYazi.rectTransform.sizeDelta.y);
                var yt = (RectTransform)yeni.transform;
                yt.sizeDelta = new Vector2(yw + 40f, yt.sizeDelta.y);
                yt.anchoredPosition = new Vector2(toplam / 2f - 18f, SeritYukseklik / 2f + 4f);
                yt.localScale = Vector3.one;
                if (yeniGoster)
                {
                    yt.localScale = Vector3.zero;
                    yeniTw = Tween.Scale(yt, Vector3.one, 0.4f, Ease.OutBack, startDelay: 0.25f, useUnscaledTime: true);
                }
            }
        }

        // ---------------- an: dünya bitti / yeni dünya açıldı ----------------
        IEnumerator Kutlama(int c, bool yeniDunya, int tikPop, int biten)
        {
            yield return new WaitForSecondsRealtime(0.55f);
            if (tikPop >= 0)
            {
                // biten dünyanın flamasına tik dikilir
                var f = flamalar[tikPop];
                f.tik.gameObject.SetActive(true);
                f.tik.localScale = Vector3.one * 2.2f;
                Tween.Scale(f.tik, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
                Tween.PunchLocalRotation(f.ezil, new Vector3(0, 0, 6f), 0.45f, 7, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Yildiz, 0.8f); Titresim.Cal(Titresim.Tur.Orta);
                Kayit.SetInt(KBiten, biten); Kayit.Save();
                yield return new WaitForSecondsRealtime(yeniDunya ? 0.6f : 0.2f);
            }
            if (yeniDunya)
            {
                Kayit.SetInt(KAcilan, c); Kayit.Save(); // an görüldü: bir daha gösterilmez
                var f = flamalar[c]; var kl = f.kilit;
                Tween.UIAnchoredPositionY(kl, kl.anchoredPosition.y - 240f, 0.55f, Ease.InQuad, useUnscaledTime: true);
                Tween.LocalEulerAngles(kl, Vector3.zero, new Vector3(0, 0, -50f), 0.55f, Ease.InQuad, useUnscaledTime: true);
                Tween.Scale(kl, Vector3.zero, 0.25f, Ease.InQuad, startDelay: 0.32f, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Tepki, 0.9f); Titresim.Cal(Titresim.Tur.Hafif);
                yield return new WaitForSecondsRealtime(0.3f);

                // renklenir ve büyür; öbür flamalar yer açar
                Color a = harita.kartKilitRengi, b = Renk(c);
                Yerlesim(c, ref konB, ref olcB);
                var ka = (Vector2[])konA.Clone(); var oa = (float[])olcA.Clone();
                Tween.Custom(this, 0f, 1f, 0.6f, (t, v) =>
                {
                    var fl = t.flamalar[c];
                    fl.govde.color = Color.Lerp(a, b, Mathf.Clamp01(v));
                    fl.simge.color = new Color(1f, 1f, 1f, Mathf.Lerp(0.55f, 1f, Mathf.Clamp01(v)));
                    for (int w = 0; w < ka.Length; w++)
                    {
                        var rt = (RectTransform)t.flamalar[w].transform;
                        rt.anchoredPosition = Vector2.LerpUnclamped(ka[w], t.konB[w], v);
                        float o = Mathf.LerpUnclamped(oa[w], t.olcB[w], v); rt.localScale = new Vector3(o, o, 1f);
                    }
                }, Ease.OutBack, useUnscaledTime: true);
                flamalar[c].transform.SetAsLastSibling();
                Tween.PunchScale(f.ezil, Vector3.one * 0.08f, 0.5f, 6, startDelay: 0.35f, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Isilti, 0.9f); Ses.Cal(Ses.Tur.Yildiz, 0.7f, 1.15f); Titresim.Cal(Titresim.Tur.Basari);
                for (int w = 0; w < N; w++) flamalar[w].Salla(w == c ? 2.2f : 3.4f, 1.6f + 0.21f * w, 0.6f + 0.17f * w);
                yield return new WaitForSecondsRealtime(0.45f);

                // yay ve şerit yeni dünyaya geçer (yeni yay boş başlar)
                Tween.PunchScale(yay, Vector3.one * 0.06f, 0.4f, 6, useUnscaledTime: true);
                var (bb, _) = Ilerleme(c);
                Serit(c, true);
                YayKur(c, 0f);
                YayDol(c, 0f, bb, 0.2f);
                Kayit.SetInt(KYay, c * 1000 + bb); Kayit.Save();
                konA = konB; olcA = olcB; konB = null; olcB = null;
            }
            else { var (bb, _) = Ilerleme(c); Kayit.SetInt(KYay, c * 1000 + bb); Kayit.Save(); }
            KutlamaBekliyor = false; anRutin = null;
        }

        void AnDur()
        {
            if (anRutin != null) { StopCoroutine(anRutin); anRutin = null; }
            KutlamaBekliyor = false;
            dolTw.Stop(); igneTw.Stop(); dikTw.Stop(); yeniTw.Stop(); sonTik = -1;
            if (flamalar != null) foreach (var f in flamalar) if (f != null) { Tween.StopAll(f.kilit); Tween.StopAll(f.tik); Tween.StopAll(f.govde); }
            if (yay != null) { Tween.StopAll(yay); yay.localScale = Vector3.one; }
            Tween.StopAll(this);
        }

        // ---------------- dokunuş ----------------
        void FlamaDokunuldu(Flama f)
        {
            if (anRutin != null || harita == null) return;
            int w = f.dunya; if (w < 0 || w >= N) return;
            if (Kilitli(w))
            {
                f.Silkele();
                Ses.Cal(Ses.Tur.Tik, 0.6f, 0.7f); Titresim.Cal(Titresim.Tur.Uyari);
                Bildir?.Invoke(KilitMetni(w));
                return;
            }
            Ses.Cal(Ses.Tur.Tik); Titresim.Cal(Titresim.Tur.Secim);
            DunyaSecildi?.Invoke(w);
        }
    }
}
