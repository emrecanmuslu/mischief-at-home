using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ödül kutusu açılışı (kullanıcı seçimi 2026-12-14, tur7 · A "Dokun, sars, patlat"): ekran kararır, kutu (yıldız sandığı ya da
    /// hediye kutusu) yukarıdan düşüp yaylanır, oyuncu dokundukça her seferinde daha sert sarsılır ve kapak aralığından ışık sızar;
    /// son dokunuşta kapak uçar, arkada ışınlar döner, parıltı patlar, konfeti saçılır, ampuller yay çizip sağ üstteki ipucu
    /// sayacına uçar ve sayı artar. Her an sesli (kullanıcı kuralı: ekran hiçbir yerde sessiz kalmaz) ve titreşimli.
    /// Bütün hareketler gerçek zamanlı (oyun duraklatılmışken de oynar).
    /// </summary>
    public class KutuAcilisi : MonoBehaviour, IPointerDownHandler
    {
        public enum Tur { Sandik, Hediye }
        public static KutuAcilisi Ornek { get; private set; }

        public Image karartma, isin, parilti, catlak, govde, kapak, el;
        public RectTransform kutu, sayac;
        public TMP_Text baslik, dokunYazi, odulYazi, sayacYazi;
        public KeceDugme tamam;
        public Image[] ampuller, kirintilar;
        public KeceKonfeti konfeti;
        public Sprite sandikGovde, sandikKapak, hediyeGovde, hediyeKapak;

        int kalan, toplam, sayi, hedefSayi; bool acildi, acik, hazir; Action bitti;
        readonly System.Collections.Generic.List<Sequence> diziler = new();
        Sequence Diz() { var q = Sequence.Create(useUnscaledTime: true); diziler.Add(q); return q; }
        Vector2 kapakYer, elYer; bool yerAlindi; Tween bekleTw, elTw, isinTw, kutuYuzTw;

        void Awake()
        {
            Ornek = this; gameObject.SetActive(false); if (tamam != null) tamam.tiklandi.AddListener(Kapat);
            // ampuller sarı parıltının üstünde kayboluyordu (kullanıcı 2026-12-15: "ipucu ikonları sandığın üzerinde görünmedi"):
            // koyu kahve kenar + gölge, parıltıdan ayrışsın
            if (ampuller != null)
                foreach (var a in ampuller)
                {
                    if (a == null || a.GetComponent<Outline>() != null) continue;
                    var o = a.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0.30f, 0.18f, 0.10f, 0.95f); o.effectDistance = new Vector2(5f, -5f);
                    var g = a.gameObject.AddComponent<Shadow>(); g.effectColor = new Color(0.15f, 0.08f, 0.04f, 0.6f); g.effectDistance = new Vector2(8f, -12f);
                }
        }
        void OnDestroy() { if (Ornek == this) Ornek = null; }

        public bool Acik => acik;

        /// <param name="ipucuOnce">sayaçta başlangıçta görünen ipucu</param>
        /// <param name="ipucuEk">kazanılan (oyun hesabına önceden eklenmiş olabilir; burada yalnız gösterilir)</param>
        /// <param name="dokunus">açmak için gereken dokunuş (sandık/takvim 3, satın alım 1)</param>
        public void Ac(Tur tur, string baslikMetni, string odulMetni, int ipucuOnce, int ipucuEk, int dokunus, Action kapaninca)
        {
            bitti = kapaninca; acik = true; acildi = false; hazir = false;
            kalan = toplam = Mathf.Max(1, dokunus);
            sayi = ipucuOnce; hedefSayi = ipucuOnce + ipucuEk;
            gameObject.SetActive(true); transform.SetAsLastSibling();
            // her şeyin (Evim/mekanik katmanı 400 dahil) üstünde açılır (2026-12-16)
            if (!TryGetComponent<Canvas>(out var cv)) { cv = gameObject.AddComponent<Canvas>(); gameObject.AddComponent<UnityEngine.UI.GraphicRaycaster>(); }
            cv.overrideSorting = true; cv.sortingOrder = 600;
            Durdur();

            govde.sprite = tur == Tur.Sandik ? sandikGovde : hediyeGovde;
            kapak.sprite = tur == Tur.Sandik ? sandikKapak : hediyeKapak;
            var kr = kapak.rectTransform;
            if (!yerAlindi) { yerAlindi = true; kapakYer = kr.anchoredPosition; elYer = el.rectTransform.anchoredPosition; }
            kr.anchoredPosition = kapakYer; kr.localEulerAngles = Vector3.zero; kapak.color = Color.white;
            baslik.text = baslikMetni; odulYazi.text = odulMetni; sayacYazi.text = sayi.ToString();
            foreach (var a in ampuller) a.gameObject.SetActive(false);
            foreach (var k in kirintilar) k.gameObject.SetActive(false);
            Alfa(isin, 0f); Alfa(parilti, 0f); Alfa(catlak, 0f);
            odulYazi.gameObject.SetActive(false); tamam.gameObject.SetActive(false);
            dokunYazi.gameObject.SetActive(false); el.gameObject.SetActive(false);

            // 1) karartma, başlık, sayaç
            Alfa(karartma, 0f);
            Tween.Alpha(karartma, 0.93f, 0.3f, useUnscaledTime: true);
            var b = baslik.rectTransform; b.localScale = Vector3.zero; b.localEulerAngles = new Vector3(0, 0, -8);
            Tween.Scale(b, Vector3.one, 0.45f, Ease.OutBack, startDelay: 0.1f, useUnscaledTime: true);
            Tween.LocalEulerAngles(b, new Vector3(0, 0, -8), Vector3.zero, 0.6f, Ease.OutElastic, startDelay: 0.1f, useUnscaledTime: true);
            sayac.localScale = Vector3.zero;
            Tween.Scale(sayac, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.2f, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Sur, 0.7f, 1.1f);

            // 2) kutu yukarıdan düşer, yere çarpınca ezilip yaylanır, toz kalkar
            kutu.anchoredPosition = new Vector2(0, 1300); kutu.localScale = Vector3.one; kutu.localEulerAngles = new Vector3(0, 0, -10);
            Ses.Cal(Ses.Tur.Firlat, 0.55f, 0.8f);
            Diz()
                .Chain(Tween.UIAnchoredPosition(kutu, Vector2.zero, 0.5f, Ease.InQuad, startDelay: 0.25f, useUnscaledTime: true))
                .Group(Tween.LocalEulerAngles(kutu, new Vector3(0, 0, -10), Vector3.zero, 0.5f, Ease.InQuad, startDelay: 0.25f, useUnscaledTime: true))
                .ChainCallback(this, k =>
                {
                    Ses.Cal(Ses.Tur.Birak, 0.9f, 0.7f); Ses.Cal(Ses.Tur.Zipla, 0.5f, 0.8f);
                    Titresim.Cal(Titresim.Tur.Orta);
                    k.Kirinti(10, 260f, true);
                    k.hazir = true; // yere değdiği an dokunulabilir (yaylanmayı beklemeden)
                    k.DokunYazisi(); k.dokunYazi.gameObject.SetActive(true);
                })
                .Chain(Tween.Scale(kutu, new Vector3(1.22f, 0.78f, 1f), 0.09f, Ease.OutQuad, useUnscaledTime: true))
                .Chain(Tween.Scale(kutu, Vector3.one, 0.55f, Ease.OutElastic, useUnscaledTime: true))
                .ChainCallback(this, k => { if (k.kalan == k.toplam) k.Bekle(); });
        }

        /// Kutu dokunuş bekliyor: hafif kıpırdanır, "Dokun!" yazısı ve sallanan el.
        void Bekle()
        {
            if (acildi) return;
            kutuYuzTw.Stop();
            kutuYuzTw = Tween.LocalEulerAngles(kutu, new Vector3(0, 0, -2.5f), new Vector3(0, 0, 2.5f), 0.7f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            DokunYazisi();
            dokunYazi.gameObject.SetActive(true);
            var d = dokunYazi.rectTransform; Tween.StopAll(d); d.localScale = Vector3.one;
            bekleTw = Tween.Scale(d, Vector3.one * 1.12f, 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            el.gameObject.SetActive(true);
            var er = el.rectTransform; er.anchoredPosition = elYer; elTw.Stop();
            elTw = Tween.UIAnchoredPosition(er, elYer + new Vector2(-14, 18), 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
        }

        void DokunYazisi() => dokunYazi.text = toplam > 1 ? Dil.F("kutu.dokun", "Dokun! ({0})", kalan) : Dil.T("kutu.dokunAc", "Dokun, aç!");

        public void OnPointerDown(PointerEventData e)
        {
            if (!acik || acildi || !hazir) return;
            kalan--;
            int n = toplam - kalan; float g = toplam > 1 ? n / (float)toplam : 1f;
            kutuYuzTw.Stop(); DizileriDurdur(); kutu.localEulerAngles = Vector3.zero; kutu.localScale = Vector3.one;
            Tween.PunchLocalRotation(kutu, new Vector3(0, 0, 7f + 9f * g), 0.32f + 0.1f * g, 10, useUnscaledTime: true);
            Tween.PunchScale(kutu, Vector3.one * (0.06f + 0.12f * g), 0.3f, 8, useUnscaledTime: true);
            // kapak aralığından sızan ışık her dokunuşta güçlenir
            Tween.StopAll(catlak);
            Tween.Alpha(catlak, Mathf.Lerp(0.35f, 1f, g), 0.15f, useUnscaledTime: true);
            var cr = catlak.rectTransform; cr.localScale = new Vector3(0.7f + 0.4f * g, 0.6f + 0.6f * g, 1f);
            Tween.PunchScale(cr, Vector3.one * 0.3f, 0.3f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, 0.75f + 0.25f * g, 0.75f + 0.2f * n);
            Ses.Cal(Ses.Tur.Tik, 0.5f, 1f + 0.15f * n);
            Titresim.Cal(g >= 1f ? Titresim.Tur.Sert : Titresim.Tur.Orta);
            Kirinti(3 + n * 2, 180f + 60f * g, false);
            if (kalan > 0) { DokunYazisi(); Tween.PunchScale(dokunYazi.rectTransform, Vector3.one * 0.3f, 0.25f, 6, useUnscaledTime: true); Tween.Delay(this, 0.45f, k => k.Bekle(), useUnscaledTime: true); return; }
            acildi = true;
            bekleTw.Stop(); elTw.Stop();
            dokunYazi.gameObject.SetActive(false); el.gameObject.SetActive(false);
            Tween.Delay(this, 0.28f, k => k.Patlat(), useUnscaledTime: true);
        }

        void Patlat()
        {
            // kutu son kez ezilip zıplar
            Diz()
                .Chain(Tween.Scale(kutu, new Vector3(1.25f, 0.75f, 1f), 0.08f, useUnscaledTime: true))
                .Chain(Tween.Scale(kutu, new Vector3(0.88f, 1.16f, 1f), 0.12f, Ease.OutQuad, useUnscaledTime: true))
                .Chain(Tween.Scale(kutu, Vector3.one, 0.5f, Ease.OutElastic, useUnscaledTime: true))
                .ChainCallback(this, k => k.kutuYuzTw = Tween.UIAnchoredPosition(k.kutu, new Vector2(0, 14), 1.1f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true));
            // kapak yay çizip uçar, döner, düşer, söner
            var kr = kapak.rectTransform;
            Diz()
                .Chain(Tween.UIAnchoredPosition(kr, kapakYer + new Vector2(150, 430), 0.35f, Ease.OutQuad, useUnscaledTime: true))
                .Group(Tween.LocalEulerAngles(kr, Vector3.zero, new Vector3(0, 0, -40), 0.35f, useUnscaledTime: true))
                .Chain(Tween.UIAnchoredPosition(kr, kapakYer + new Vector2(470, -1100), 0.7f, Ease.InQuad, useUnscaledTime: true))
                .Group(Tween.LocalEulerAngles(kr, new Vector3(0, 0, -40), new Vector3(0, 0, -160), 0.7f, useUnscaledTime: true))
                .Group(Tween.Alpha(kapak, 0f, 0.5f, startDelay: 0.2f, useUnscaledTime: true));
            Tween.Alpha(catlak, 0f, 0.2f, useUnscaledTime: true);
            // parıltı patlar, ışınlar döner
            var pr = parilti.rectTransform; pr.localScale = Vector3.one * 0.2f; Alfa(parilti, 1f);
            Diz()
                .Chain(Tween.Scale(pr, Vector3.one * 2.6f, 0.28f, Ease.OutQuad, useUnscaledTime: true))
                .Chain(Tween.Scale(pr, Vector3.one * 1.6f, 0.6f, Ease.InOutSine, useUnscaledTime: true))
                .Group(Tween.Alpha(parilti, 0.65f, 0.6f, useUnscaledTime: true));
            var ir = isin.rectTransform; ir.localScale = Vector3.one * 0.5f;
            Tween.Alpha(isin, 0.85f, 0.4f, useUnscaledTime: true);
            Tween.Scale(ir, Vector3.one, 0.6f, Ease.OutBack, useUnscaledTime: true);
            isinTw = Tween.LocalEulerAngles(ir, Vector3.zero, new Vector3(0, 0, -360), 12f, Ease.Linear, -1, useUnscaledTime: true);
            if (konfeti != null) konfeti.Patlat(true);
            Kirinti(kirintilar.Length, 420f, false);
            Ses.Cal(Ses.Tur.Kapak, 1f, 0.6f); Ses.Cal(Ses.Tur.Konfeti, 0.8f); Ses.Cal(Ses.Tur.Isilti, 0.9f);
            Titresim.Cal(Titresim.Tur.Basari);

            // ampuller yay çizerek çıkar, sonra sayaca uçar; her varışta sayı artar
            int adet = Mathf.Clamp(hedefSayi - sayi, 1, ampuller.Length);
            int artis = hedefSayi - sayi;
            Vector2 sayacYer = YerelYer(sayac);
            for (int i = 0; i < adet; i++)
            {
                var a = ampuller[i]; var ar = a.rectTransform; a.gameObject.SetActive(true); Alfa(a, 1f);
                float x = adet == 1 ? 0f : Mathf.Lerp(-180f, 180f, i / (float)(adet - 1));
                var cik = new Vector2(x, 330f + (i % 2) * 40f);
                ar.anchoredPosition = new Vector2(0, 60); ar.localScale = Vector3.one * 0.2f; ar.localEulerAngles = Vector3.zero;
                int pay = artis / adet + (i < artis % adet ? 1 : 0);
                float g = 0.15f + i * 0.12f;
                int sira = i;
                Diz()
                    .Chain(Tween.UIAnchoredPosition(ar, cik, 0.45f, Ease.OutBack, startDelay: g, useUnscaledTime: true))
                    .Group(Tween.Scale(ar, Vector3.one * 1.5f, 0.45f, Ease.OutBack, startDelay: g, useUnscaledTime: true))
                    .Group(Tween.LocalEulerAngles(ar, Vector3.zero, new Vector3(0, 0, x * -0.08f), 0.45f, startDelay: g, useUnscaledTime: true))
                    .ChainCallback(this, k => Ses.Cal(Ses.Tur.Yildiz, 0.5f, 1f + sira * 0.08f))
                    .Chain(Tween.Scale(ar, Vector3.one * 1.2f, 0.25f, Ease.OutQuad, useUnscaledTime: true))
                    .Group(Tween.UIAnchoredPosition(ar, cik + new Vector2(0, 18f), 0.6f, Ease.InOutSine, useUnscaledTime: true)) // sandığın üstünde süzülür: oyuncu görsün
                    .Chain(Tween.UIAnchoredPosition(ar, sayacYer, 0.5f, Ease.InBack, startDelay: sira * 0.08f, useUnscaledTime: true))
                    .Group(Tween.Scale(ar, Vector3.one * 0.4f, 0.5f, Ease.InQuad, startDelay: sira * 0.08f, useUnscaledTime: true))
                    .ChainCallback(this, k => k.Vardi(a, pay, sira));
            }
            // ödül yazısı ve "Harika!"
            Tween.Delay(this, 0.75f, k =>
            {
                k.odulYazi.gameObject.SetActive(true);
                var o = k.odulYazi.rectTransform; o.localScale = Vector3.zero;
                Tween.Scale(o, Vector3.one, 0.5f, Ease.OutBack, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Odul, 0.9f);
            }, useUnscaledTime: true);
            Tween.Delay(this, 2.0f + adet * 0.12f, k =>
            {
                k.tamam.gameObject.SetActive(true);
                var t = (RectTransform)k.tamam.transform; t.localScale = Vector3.zero;
                Tween.Scale(t, Vector3.one, 0.45f, Ease.OutBack, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Zipla, 0.4f, 1.3f);
            }, useUnscaledTime: true);
        }

        void Vardi(Image a, int pay, int sira)
        {
            a.gameObject.SetActive(false);
            sayi = Mathf.Min(hedefSayi, sayi + pay);
            sayacYazi.text = sayi.ToString();
            Tween.StopAll(sayac); sayac.localScale = Vector3.one;
            Tween.PunchScale(sayac, Vector3.one * 0.35f, 0.3f, 8, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.8f, 1.2f + sira * 0.1f);
            Titresim.Cal(Titresim.Tur.Secim);
        }

        /// Keçe kırıntıları: kutudan dışarı saçılıp düşer (yere=true: kutunun dibinden toz gibi yanlara).
        void Kirinti(int adet, float guc, bool yere)
        {
            for (int i = 0; i < Mathf.Min(adet, kirintilar.Length); i++)
            {
                var k = kirintilar[i]; var r = k.rectTransform;
                k.gameObject.SetActive(true); Alfa(k, 1f); Tween.StopAll(r);
                float aci = yere ? (i % 2 == 0 ? UnityEngine.Random.Range(160f, 190f) : UnityEngine.Random.Range(-10f, 20f)) : UnityEngine.Random.Range(20f, 160f);
                var yon = new Vector2(Mathf.Cos(aci * Mathf.Deg2Rad), Mathf.Sin(aci * Mathf.Deg2Rad));
                var bas = yere ? new Vector2(0, -150) : new Vector2(UnityEngine.Random.Range(-60f, 60f), 40);
                r.anchoredPosition = bas; r.localScale = Vector3.one * UnityEngine.Random.Range(0.6f, 1.1f);
                var son = bas + yon * guc * UnityEngine.Random.Range(0.6f, 1f) + new Vector2(0, yere ? 20f : -140f);
                float t = UnityEngine.Random.Range(0.5f, 0.8f);
                Tween.UIAnchoredPosition(r, son, t, Ease.OutQuad, useUnscaledTime: true);
                Tween.LocalEulerAngles(r, Vector3.zero, new Vector3(0, 0, UnityEngine.Random.Range(-540f, 540f)), t, useUnscaledTime: true);
                Tween.Alpha(k, 0f, 0.3f, startDelay: t - 0.25f, useUnscaledTime: true);
            }
        }

        Vector2 YerelYer(RectTransform hedef)
        {
            var ust = (RectTransform)ampuller[0].rectTransform.parent;
            var ekran = RectTransformUtility.WorldToScreenPoint(null, hedef.position);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(ust, ekran, null, out var yer);
            return yer;
        }

        public void Kapat()
        {
            if (!acik) return;
            acik = false;
            Ses.Cal(Ses.Tur.Sur, 0.6f, 0.85f);
            Durdur();
            if (!TryGetComponent<CanvasGroup>(out var cg)) cg = gameObject.AddComponent<CanvasGroup>(); // ?? Unity nesnesinde çalışmaz
            cg.alpha = 1f;
            Tween.Alpha(cg, 0f, 0.25f, useUnscaledTime: true).OnComplete(this, k =>
            {
                cg.alpha = 1f; k.gameObject.SetActive(false);
                var b = k.bitti; k.bitti = null; b?.Invoke();
            });
        }

        void Durdur()
        {
            bekleTw.Stop(); elTw.Stop(); isinTw.Stop(); kutuYuzTw.Stop();
            DizileriDurdur(); Tween.StopAll(this);
            foreach (var x in ampuller) Tween.StopAll(x.rectTransform);
            Tween.StopAll(kapak.rectTransform); Tween.StopAll(kapak); Tween.StopAll(parilti.rectTransform); Tween.StopAll(parilti);
        }

        /// Dizilerin içindeki animasyonlar tek tek durdurulamaz (PrimeTween); önce diziler durdurulur.
        void DizileriDurdur() { foreach (var q in diziler) if (q.isAlive) q.Stop(); diziler.Clear(); }

        static void Alfa(Graphic g, float a) { var c = g.color; c.a = a; g.color = c; }
    }
}
