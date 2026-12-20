using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Yeni panoların canlı hâlleri (kullanıcı seçimi 2026-12-14, taslak Tasarim/UI_Taslaklar/tur7/ekranlar.html, dördünde A):
    /// takvim "kutu takvim, damgalı", dükkân "satırlar, salınan etiket", başlangıç paketi "hediye kutusu açılır", puan "atan kalp,
    /// duygulu yüz". Her an sesli (kullanıcı kuralı: ekran hiçbir yerde sessiz kalmaz). Bütün hareketler gerçek zamanlı.
    /// </summary>
    public partial class OyunAkisi
    {
        public Image[] takvimHalka;
        public Image dukkanAmpul;
        public RectTransform dukkanEtiket;
        public Image teklifIsin, teklifKapak;
        public RectTransform[] teklifKart;
        public RectTransform teklifFirsat;
        public TMP_Text[] teklifKaro;
        public Image puanYuz;
        public Sprite kalpYuzNormal, kalpYuzMutlu, kalpYuzUzgun;

        Vector2[] dukkanSatirYer, teklifKartYer; Vector2 teklifKapakYer; bool teklifYerAlindi;
        string teklifKaroOnce = ""; bool puanCevaplandi; Sequence puanAtis;

        /// Pano kapanınca (performans denetimi 2026-12-14) içindeki sonsuz döngüler durur, ölçü/açı/saydamlık ilk hâline döner;
        /// yeniden açılınca *Canli yöntemleri baştan kurar (görünüş aynı).
        void CanliDurdur(RectTransform ekran)
        {
            if (ekran == null) return;
            if (takvimPano != null && ekran == takvimPano.ekran)
            {
                for (int i = 0; i < 7; i++)
                {
                    var h = takvimHalka != null && i < takvimHalka.Length ? takvimHalka[i] : null;
                    if (h != null) { Tween.StopAll(h); Tween.StopAll(h.rectTransform); h.rectTransform.localScale = Vector3.one; var c = h.color; c.a = 0f; h.color = c; }
                    var k = takvimKutu != null && i < takvimKutu.Length ? takvimKutu[i] : null;
                    if (k != null) { Tween.StopAll(k); k.localScale = Vector3.one; k.localEulerAngles = Vector3.zero; }
                    var v = takvimKutuVideo != null && i < takvimKutuVideo.Length ? takvimKutuVideo[i] : null;
                    if (v != null) { Tween.StopAll(v); v.localScale = Vector3.one; }
                }
            }
            else if (dukkanPano != null && ekran == dukkanPano.ekran)
            {
                if (dukkanEtiket != null) { Tween.StopAll(dukkanEtiket); dukkanEtiket.localEulerAngles = Vector3.zero; }
                if (dukkanAmpul != null) { var a = dukkanAmpul.rectTransform; Tween.StopAll(a); a.localEulerAngles = Vector3.zero; a.localScale = Vector3.one; }
            }
            else if (teklifPano != null && ekran == teklifPano.ekran)
            {
                if (teklifIsin != null) { Tween.StopAll(teklifIsin); Tween.StopAll(teklifIsin.rectTransform); teklifIsin.rectTransform.localEulerAngles = Vector3.zero; var c = teklifIsin.color; c.a = 0f; teklifIsin.color = c; }
            }
            else if (puanPano != null && ekran == puanPano.ekran)
            {
                if (puanAtis.isAlive) puanAtis.Stop();
                var kalp = puanPano.panel != null ? puanPano.panel.Find("Kalp") : null;
                if (kalp != null) { Tween.StopAll(kalp); kalp.localScale = Vector3.one; kalp.localEulerAngles = Vector3.zero; }
                for (int i = 0; i < 4 && puanPano.panel != null; i++)
                {
                    var kk = puanPano.panel.Find("KucukKalp" + i) as RectTransform; if (kk == null) continue;
                    var im = kk.GetComponent<Image>(); Tween.StopAll(kk); Tween.StopAll(im);
                    var c = im.color; c.a = 0f; im.color = c;
                }
            }
        }

        // ================= takvim: halka, kıpırtı, video rozeti, mühür =================
        /// TakvimCiz'den: bugünkü kutunun ışık halkası atar ve kutu arada kıpırdar; kaçırılan günün video rozeti zıplar; 7. gün pırıldar.
        void TakvimCanli(int i, RectTransform k, bool bugunku, bool kacan, bool alindi)
        {
            var h = takvimHalka != null && i < takvimHalka.Length ? takvimHalka[i] : null;
            if (h != null)
            {
                Tween.StopAll(h); Tween.StopAll(h.rectTransform); h.rectTransform.localScale = Vector3.one;
                var c = h.color; c.a = 0f; h.color = c;
                if (bugunku)
                {
                    Tween.Alpha(h, 0.45f, 1f, 0.8f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                    Tween.Scale(h.rectTransform, Vector3.one * 0.92f, Vector3.one * 1.08f, 0.8f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                }
                else if (i == 6 && !alindi)
                    Tween.Alpha(h, 0f, 0.45f, 1.3f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true); // büyük hediye pırıltısı
            }
            if (bugunku) // kıpırtı: 2,4 sn'de bir sağa sola sallanır
                Tween.Custom(k, 0f, 1f, 2.4f, (r, t) => r.localEulerAngles = new Vector3(0, 0, t > 0.75f ? Mathf.Sin((t - 0.75f) / 0.25f * Mathf.PI * 4f) * 5f * (1f - t) * 4f : 0f), Ease.Linear, -1, useUnscaledTime: true);
            var v = takvimKutuVideo[i];
            Tween.StopAll(v); v.localScale = Vector3.one;
            if (kacan) Tween.Scale(v, Vector3.one * 1.22f, 0.32f, Ease.OutQuad, -1, CycleMode.Yoyo, useUnscaledTime: true);
        }

        /// Ödül açılışı kapanınca, alınan günün kutusuna tik mühür gibi "gümm" diye basılır.
        void TakvimMuhur(int sira)
        {
            if (takvimPano?.ekran == null || !takvimPano.Acik || sira < 0 || sira >= 7) return;
            var t = takvimKutuTik[sira]; var k = takvimKutu[sira];
            t.gameObject.SetActive(true);
            var tr = t.rectTransform; Tween.StopAll(tr);
            tr.localScale = Vector3.one * 2.6f; tr.localEulerAngles = new Vector3(0, 0, -18f);
            var c = t.color; c.a = 0f; t.color = c;
            Tween.Alpha(t, 0.95f, 0.12f, useUnscaledTime: true);
            Tween.Scale(tr, Vector3.one, 0.22f, Ease.InQuad, useUnscaledTime: true);
            Tween.LocalEulerAngles(tr, new Vector3(0, 0, -18f), new Vector3(0, 0, -6f), 0.22f, Ease.InQuad, useUnscaledTime: true);
            Tween.Delay(this, 0.22f, a =>
            {
                Ses.Cal(Ses.Tur.Kapak, 0.9f, 0.75f); Titresim.Cal(Titresim.Tur.Orta);
                Tween.StopAll(k); k.localScale = Vector3.one; k.localEulerAngles = Vector3.zero;
                Tween.PunchScale(k, new Vector3(0.12f, -0.12f, 0f), 0.3f, 6, useUnscaledTime: true);
                if (a.takvimPano.panel != null) Tween.PunchLocalPosition(a.takvimPano.panel, new Vector3(0, -8f, 0), 0.25f, 6, useUnscaledTime: true);
            }, useUnscaledTime: true);
        }

        // ================= dükkân: iki yandan kayan satırlar, ipte sallanan etiket, titreyen boş ampul =================
        void DukkanCanli()
        {
            var satirlar = new RectTransform[dukkanPaket.Length + 1];
            satirlar[0] = (RectTransform)dukkanReklam.transform;
            for (int i = 0; i < dukkanPaket.Length; i++) satirlar[i + 1] = (RectTransform)dukkanPaket[i].transform;
            if (dukkanSatirYer == null) { dukkanSatirYer = new Vector2[satirlar.Length]; for (int i = 0; i < satirlar.Length; i++) dukkanSatirYer[i] = satirlar[i].anchoredPosition; }
            for (int i = 0; i < satirlar.Length; i++)
            {
                var s = satirlar[i]; Tween.StopAll(s);
                s.localScale = Vector3.one; float yon = i % 2 == 0 ? -1f : 1f;
                s.anchoredPosition = dukkanSatirYer[i] + new Vector2(yon * 1000f, 0);
                float g = 0.18f + i * 0.09f; int n = i;
                Tween.UIAnchoredPosition(s, dukkanSatirYer[i], 0.5f, Ease.OutBack, startDelay: g, useUnscaledTime: true);
                Tween.Delay(this, g, _ => Ses.Cal(Ses.Tur.Sur, 0.3f, 1.2f + n * 0.06f), useUnscaledTime: true);
                if (i > 0) // fiyat çipi pıt diye belirir
                {
                    var cip = s.Find("Fiyat");
                    if (cip != null) { Tween.StopAll(cip); cip.localScale = Vector3.zero; Tween.Scale(cip, Vector3.one, 0.3f, Ease.OutBack, startDelay: g + 0.38f, useUnscaledTime: true); }
                    Tween.Delay(this, g + 0.4f, _ => Ses.Cal(Ses.Tur.Tik, 0.4f, 1.3f + n * 0.05f), useUnscaledTime: true);
                }
            }
            // "En avantajlı" etiketi düşüp ipinde sallanır
            if (dukkanEtiket != null)
            {
                float g = 0.18f + satirlar.Length * 0.09f + 0.4f;
                Tween.StopAll(dukkanEtiket); dukkanEtiket.localEulerAngles = Vector3.zero;
                Tween.Custom(dukkanEtiket, 0f, 1f, 2.8f, (e, t) => e.localEulerAngles = new Vector3(0, 0, Mathf.Sin(t * Mathf.PI * 2f) * (t < 0.3f ? Mathf.Lerp(14f, 5f, t / 0.3f) : 5f)), Ease.Linear, -1, startDelay: g, useUnscaledTime: true);
                Tween.Delay(this, g, _ => Ses.Cal(Ses.Tur.Zipla, 0.35f, 1.3f), useUnscaledTime: true);
            }
            // ipucu bittiyse ampul titrer ("bitti" hissi)
            if (dukkanAmpul != null)
            {
                var a = dukkanAmpul.rectTransform; Tween.StopAll(a); a.localEulerAngles = Vector3.zero; a.localScale = Vector3.one;
                float gen = Mathf.Min(dukkanSayi.GetPreferredValues(dukkanSayi.text).x, dukkanSayi.rectTransform.sizeDelta.x);
                a.anchoredPosition = new Vector2(dukkanSayi.rectTransform.anchoredPosition.x - gen / 2f - 48f, dukkanSayi.rectTransform.anchoredPosition.y);
                bool bos = dukkanYildiz ? Ev.Harcanabilir <= 0 : ipucu <= 0;
                var c = dukkanAmpul.color; c.a = bos ? 0.55f : 1f; dukkanAmpul.color = c;
                if (bos)
                {
                    Tween.Custom(a, 0f, 1f, 1.6f, (r, t) => r.localEulerAngles = new Vector3(0, 0, t < 0.25f ? Mathf.Sin(t / 0.25f * Mathf.PI * 6f) * 10f : 0f), Ease.Linear, -1, startDelay: 0.5f, useUnscaledTime: true);
                    Tween.Delay(this, 0.5f, _ => Ses.Cal(Ses.Tur.Tik, 0.25f, 0.7f), useUnscaledTime: true);
                }
            }
        }

        // ================= başlangıç paketi =================
        void TeklifCanli()
        {
            if (teklifKapak == null) return;
            var kr = teklifKapak.rectTransform;
            if (!teklifYerAlindi) { teklifYerAlindi = true; teklifKapakYer = kr.anchoredPosition; teklifKartYer = new Vector2[teklifKart.Length]; for (int i = 0; i < teklifKart.Length; i++) teklifKartYer[i] = teklifKart[i].anchoredPosition; }
            // kapak yerinde, ışın sönük, kartlar kutunun içinde gizli
            Tween.StopAll(kr); Tween.StopAll(teklifKapak); Tween.StopAll(teklifIsin); Tween.StopAll(teklifIsin.rectTransform); teklifIsin.rectTransform.localScale = Vector3.one;
            kr.anchoredPosition = teklifKapakYer; kr.localEulerAngles = Vector3.zero; kr.localScale = Vector3.one; teklifKapak.color = Color.white;
            var ic = teklifIsin.color; ic.a = 0f; teklifIsin.color = ic;
            var kutuYer = new Vector2(0, teklifKapakYer.y - 100f);
            foreach (var k in teklifKart) { Tween.StopAll(k); k.anchoredPosition = kutuYer; k.localScale = Vector3.zero; }
            Tween.StopAll(teklifFirsat); teklifFirsat.localScale = Vector3.zero;
            teklifKaroOnce = "";
            // kutu kıpırdar, kapak fırlar
            Tween.PunchLocalRotation(kr, new Vector3(0, 0, 10f), 0.35f, 8, startDelay: 0.35f, useUnscaledTime: true);
            Tween.Delay(this, 0.7f, a =>
            {
                Ses.Cal(Ses.Tur.Kapak, 0.85f, 0.9f); Titresim.Cal(Titresim.Tur.Hafif);
                Tween.UIAnchoredPosition(kr, a.teklifKapakYer + new Vector2(120, 170), 0.45f, Ease.OutQuad, useUnscaledTime: true);
                Tween.LocalEulerAngles(kr, Vector3.zero, new Vector3(0, 0, -28f), 0.45f, useUnscaledTime: true);
                Tween.Alpha(a.teklifKapak, 0f, 0.3f, startDelay: 0.2f, useUnscaledTime: true);
                Tween.Alpha(a.teklifIsin, 0.7f, 0.4f, useUnscaledTime: true);
                Tween.LocalEulerAngles(a.teklifIsin.rectTransform, Vector3.zero, new Vector3(0, 0, -360f), 14f, Ease.Linear, -1, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Isilti, 0.6f);
                // iki eşya kartı iki yana zıplar
                for (int i = 0; i < a.teklifKart.Length; i++)
                {
                    var k = a.teklifKart[i]; float g = 0.12f + i * 0.14f;
                    Tween.UIAnchoredPosition(k, a.teklifKartYer[i], 0.5f, Ease.OutBack, startDelay: g, useUnscaledTime: true);
                    Tween.Scale(k, Vector3.one, 0.5f, Ease.OutBack, startDelay: g, useUnscaledTime: true);
                    float p = 1f + i * 0.12f;
                    Tween.Delay(a, g, _ => Ses.Cal(Ses.Tur.Zipla, 0.5f, p), useUnscaledTime: true);
                }
                // mühür
                Tween.Delay(a, 0.75f, b =>
                {
                    var f = b.teklifFirsat; f.localScale = Vector3.one * 2.2f;
                    Tween.Scale(f, Vector3.one, 0.2f, Ease.InQuad, useUnscaledTime: true);
                    Tween.Delay(b, 0.2f, c => { Ses.Cal(Ses.Tur.Kapak, 0.8f, 0.7f); Titresim.Cal(Titresim.Tur.Orta); Tween.PunchLocalPosition(c.teklifPano.panel, new Vector3(0, -8f, 0), 0.25f, 6, useUnscaledTime: true); }, useUnscaledTime: true);
                }, useUnscaledTime: true);
            }, useUnscaledTime: true);
            KaroYaz(TeklifKalanSn(), false);
        }

        long TeklifKalanSn()
        {
            long bas = UzunOku(KTeklifBasla);
            return Math.Max(0, bas + TeklifSaat * 3600L - TeklifSimdi);
        }

        /// Geri sayım karoları: değişen rakam takvim yaprağı gibi döner; son bir saatte her saniye çok hafif tık.
        void KaroYaz(long kalan, bool canli)
        {
            if (teklifKaro == null) return;
            string s = $"{Math.Min(99, kalan / 3600):00}{kalan / 60 % 60:00}{kalan % 60:00}";
            for (int i = 0; i < 6 && i < teklifKaro.Length; i++)
            {
                char yeni = s[i];
                if (teklifKaroOnce.Length == 6 && teklifKaroOnce[i] == yeni) continue;
                var t = teklifKaro[i]; var kr = (RectTransform)t.transform.parent;
                if (!canli || teklifKaroOnce.Length != 6) { t.text = yeni.ToString(); continue; }
                Tween.StopAll(kr); kr.localScale = Vector3.one;
                Tween.ScaleY(kr, 0f, 0.1f, Ease.InQuad, useUnscaledTime: true).OnComplete(t, y => { y.text = yeni.ToString(); Tween.ScaleY((RectTransform)y.transform.parent, 1f, 0.12f, Ease.OutBack, useUnscaledTime: true); });
            }
            teklifKaroOnce = s;
            if (canli && kalan < 3600) Ses.Cal(Ses.Tur.Tik, 0.15f, 1.4f);
        }

        /// Menüdeki rozet çivisinde sallanır.
        void TeklifRozetSalla()
        {
            Tween.StopAll(teklifRozeti); teklifRozeti.localEulerAngles = Vector3.zero;
            Tween.Custom(teklifRozeti, 0f, 1f, 3.2f, (r, t) => r.localEulerAngles = new Vector3(0, 0, -3f + Mathf.Sin(t * Mathf.PI * 2f) * 6f), Ease.Linear, -1, useUnscaledTime: true);
        }

        // ================= puan: atan, duygulu kalp =================
        void PuanCanli()
        {
            puanCevaplandi = false;
            var kalp = puanPano.panel.Find("Kalp"); if (kalp == null) return;
            if (puanYuz != null) puanYuz.sprite = kalpYuzNormal;
            if (puanAtis.isAlive) puanAtis.Stop();
            // lüp-düp: iki kısa atış, sonra durak (pano belirdikten sonra başlar)
            Tween.Delay(this, 0.6f, a => { if (!a.puanCevaplandi) a.PuanAtisBaslat(kalp); }, useUnscaledTime: true);
            KucukKalpler();
            Ses.Cal(Ses.Tur.Zipla, 0.5f, 1.15f);
        }

        void PuanAtisBaslat(Transform kalp)
        {
            Tween.StopAll(kalp); kalp.localScale = Vector3.one; kalp.localEulerAngles = Vector3.zero;
            puanAtis = Sequence.Create(-1, useUnscaledTime: true)
                .Chain(Tween.Scale(kalp, Vector3.one * 1.12f, 0.11f, Ease.OutQuad, useUnscaledTime: true))
                .Chain(Tween.Scale(kalp, Vector3.one, 0.12f, Ease.InQuad, useUnscaledTime: true))
                .Chain(Tween.Scale(kalp, Vector3.one * 1.07f, 0.1f, Ease.OutQuad, useUnscaledTime: true))
                .Chain(Tween.Scale(kalp, Vector3.one, 0.16f, Ease.InQuad, useUnscaledTime: true))
                .ChainDelay(0.6f);
        }

        void KucukKalpler()
        {
            // iki yanından küçük kalpler yükselir
            for (int i = 0; i < 4; i++)
            {
                var kk = puanPano.panel.Find("KucukKalp" + i) as RectTransform; if (kk == null) continue;
                var im = kk.GetComponent<Image>(); float x = i < 2 ? -150f : 150f; float g = 0.6f + i * 0.55f;
                Tween.StopAll(kk); Tween.StopAll(im); kk.localScale = Vector3.one;
                kk.anchoredPosition = new Vector2(x, 120);
                Tween.UIAnchoredPosition(kk, new Vector2(x + (i % 2 == 0 ? -30f : 30f), 330), 2.2f, Ease.OutQuad, -1, startDelay: g, useUnscaledTime: true);
                Tween.Custom(im, 0f, 1f, 2.2f, (m, t) => { var c = m.color; c.a = Mathf.Sin(t * Mathf.PI) * 0.85f; m.color = c; }, Ease.Linear, -1, startDelay: g, useUnscaledTime: true);
            }
        }

        /// Cevaba basınca kalp tepki verir, sonra pano kapanır.
        bool PuanTepki(bool sevdi, Action sonra)
        {
            if (puanCevaplandi) return false;
            puanCevaplandi = true;
            var kalp = puanPano.panel.Find("Kalp");
            if (kalp == null || puanYuz == null) { sonra(); return true; }
            if (puanAtis.isAlive) puanAtis.Stop();
            Tween.StopAll(kalp); kalp.localScale = Vector3.one; kalp.localEulerAngles = Vector3.zero;
            if (sevdi)
            {
                puanYuz.sprite = kalpYuzMutlu;
                Tween.PunchScale(kalp, Vector3.one * 0.3f, 0.45f, 8, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Konfeti, 0.7f); Ses.Cal(Ses.Tur.Odul, 0.8f); Titresim.Cal(Titresim.Tur.Basari);
                for (int i = 0; i < 4; i++)
                {
                    var kk = puanPano.panel.Find("KucukKalp" + i) as RectTransform; if (kk == null) continue;
                    var im = kk.GetComponent<Image>(); Tween.StopAll(kk); Tween.StopAll(im);
                    kk.anchoredPosition = new Vector2(0, 190); var c = im.color; c.a = 1f; im.color = c;
                    var hedef = new Vector2(Mathf.Cos((45f + i * 30f) * Mathf.Deg2Rad) * (i < 2 ? -1f : 1f) * 220f, 190f + 160f + (i % 2) * 40f);
                    Tween.UIAnchoredPosition(kk, hedef, 0.5f, Ease.OutQuad, useUnscaledTime: true);
                    Tween.Alpha(im, 0f, 0.3f, startDelay: 0.3f, useUnscaledTime: true);
                }
            }
            else
            {
                puanYuz.sprite = kalpYuzUzgun;
                Tween.Scale(kalp, new Vector3(1f, 0.9f, 1f), 0.3f, Ease.OutQuad, useUnscaledTime: true);
                Tween.LocalEulerAngles(kalp, Vector3.zero, new Vector3(0, 0, -8f), 0.3f, Ease.OutQuad, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Ret, 0.45f, 0.9f); Titresim.Cal(Titresim.Tur.Hafif);
            }
            Tween.Delay(this, 0.75f, _ => sonra(), useUnscaledTime: true);
            return true;
        }
    }
}
