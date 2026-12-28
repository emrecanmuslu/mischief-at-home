using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ödüllü reklam teklif kartı (2026-12-16, öneriler kararı): "+10 sn devam", "sandık 2 katı" gibi anlarda ekranın ortasında
    /// küçük keçe kart: başlık, yeşil "reklam izle" düğmesi (film simgeli), altında "Hayır". Süre çubuğu dolunca kendiliğinden
    /// "hayır" sayılır. Oyuncu zorlanmaz; karar yalnız bir kez döner. Gerçek zamanla çalışır (oyun zamanı durmuş olabilir).
    /// </summary>
    public class TeklifKarti : MonoBehaviour
    {
        Action<bool> karar; float sure, kalan; RectTransform kart, cubuk; CanvasGroup grup; bool bitti;
        Image halkaDolgu; TMP_Text sayiYazi; int sonSayi = -1;
        public static bool Acik { get; private set; }
        static TeklifKarti acikKart;

        /// Açık kart hemen kalkar, karar "hayır" döner (Revize 4b düzeltmesi: bölüm sökülürken / yeni bölüme geçerken teklif
        /// ekranda asılı kalmasın, kendi süresi dolunca eski bölümün zamanını sürdürmesin). Çağıran önce bölümü durdurur.
        public static void Kapat()
        {
            var k = acikKart; if (k == null || k.bitti) return;
            k.Bitir(false); Tween.StopAll(k.grup); Destroy(k.gameObject);
        }

        /// Kartı açar. sure: otomatik "hayır" süresi (sn).
        public static void Ac(string baslik, string dugme, float sure, Action<bool> karar)
        {
            if (Acik) { karar?.Invoke(false); return; }
            var g = new GameObject("TeklifKarti", typeof(RectTransform));
            g.transform.SetParent(Mekanik.Katman, false);
            var k = g.AddComponent<TeklifKarti>(); k.karar = karar; k.sure = k.kalan = sure; k.Kur(baslik, dugme);
        }

        void Kur(string baslik, string dugme)
        {
            Acik = true; acikKart = this;
            var r = (RectTransform)transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            grup = gameObject.AddComponent<CanvasGroup>(); grup.alpha = 0f;
            gameObject.AddComponent<Image>().color = new Color(0.10f, 0.07f, 0.05f, 0.55f); // dokunuşları tutar

            kart = Mekanik.Kece("Kart", transform, new Vector2(820, 560), Mekanik.KeceKrem, 52);
            Mekanik.Yazi("Baslik", kart, new Vector2(740, 150), new Vector2(0, 170), 54, Mekanik.KeceKahve, baslik);

            var izle = Mekanik.Kece("Izle", kart, new Vector2(600, 140), Mekanik.KeceYesil, 52);
            izle.anchoredPosition = new Vector2(0, 10);
            var ig = izle.GetComponent<Kece>(); if (ig.Govde != null) ig.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", izle, new Vector2(540, 120), Vector2.zero, 50, Color.white, dugme);
            izle.gameObject.AddComponent<Button>().onClick.AddListener(() => Bitir(true));
            Tween.Scale(izle, 1.05f, 0.7f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);

            var hayir = Mekanik.Yazi("Hayir", kart, new Vector2(400, 80), new Vector2(0, -140), 40, Mekanik.KeceKahve * 0.8f, Dil.T("teklif.hayir", "Hayır, teşekkürler"));
            hayir.raycastTarget = true;
            hayir.gameObject.AddComponent<Button>().onClick.AddListener(() => Bitir(false));

            // otomatik "hayır" süresi: kartın altında incelen çubuk
            var cz = Mekanik.Duz("CubukZemin", kart, new Vector2(600, 14), Mekanik.KeceKahve * 0.25f);
            cz.anchoredPosition = new Vector2(0, -225);
            cubuk = Mekanik.Duz("Cubuk", cz, new Vector2(600, 14), Mekanik.KeceSari);
            cubuk.anchorMin = new Vector2(0, 0.5f); cubuk.anchorMax = new Vector2(0, 0.5f); cubuk.pivot = new Vector2(0, 0.5f); cubuk.anchoredPosition = Vector2.zero;

            Tween.Alpha(grup, 1f, 0.2f, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(0.85f, 0.85f, 1f), Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Zipla, 0.5f, 1.1f); Titresim.Cal(Titresim.Tur.Secim);
        }

        void Update()
        {
            if (bitti) return;
            kalan -= Time.unscaledDeltaTime;
            if (cubuk != null) cubuk.sizeDelta = new Vector2(600f * Mathf.Clamp01(kalan / sure), 14f);
            if (halkaDolgu != null) halkaDolgu.fillAmount = Mathf.Clamp01(kalan / sure);
            if (sayiYazi != null)
            {
                int n = Mathf.Max(0, Mathf.CeilToInt(kalan));
                if (n != sonSayi) { sonSayi = n; sayiYazi.text = n.ToString(); if (n > 0 && n < Mathf.CeilToInt(sure)) { Ses.Cal(Ses.Tur.Tik, 0.35f, 1.1f); Tween.PunchScale(sayiYazi.transform, Vector3.one * 0.25f, 0.25f, 6, useUnscaledTime: true); } }
            }
            if (kalan <= 0f) Bitir(false);
        }

        // ================= +10 sn teklif kartı (2026-12-28, Main.dc.html) =================
        /// "+10 sn" kartının içeriği: kısa cümle (çocuğun hedefi), adım ilerlemesi (çok adımlı bölümde), seri (ilk kez oynanan seviyede).
        public class EkSureBilgi
        {
            public string cumle; public int adimTamam, adimToplam; public int seri; public bool seriGoster; public float sure = 5f;
        }

        /// Oyun donmuşken: "ZAMAN DONDU" etiketi ve geri sayım halkası; keçe kart ("Eyvah, az kaldı!" kurdelesi, cümle, "Emeğin boşa
        /// gitmesin" adım kutucukları, seri uyarısı), nabız gibi atan "İzle, devam et · +10 sn" düğmesi ve altında "Vazgeç, baştan başla".
        /// Süre dolunca "hayır" sayılır.
        public static void AcEkSure(EkSureBilgi b, Action<bool> karar)
        {
            if (Acik) { karar?.Invoke(false); return; }
            var g = new GameObject("EkSureKarti", typeof(RectTransform));
            g.transform.SetParent(Mekanik.Katman, false);
            var k = g.AddComponent<TeklifKarti>(); k.karar = karar; k.sure = k.kalan = Mathf.Max(1f, b.sure); k.EkSureKur(b);
        }

        void EkSureKur(EkSureBilgi b)
        {
            Acik = true; acikKart = this;
            var ay = ArayuzAyarlari.Ornek;
            Color krem = ay != null ? ay.krem : Mekanik.KeceKrem, kahve = ay != null ? ay.yaziKahve : Mekanik.KeceKahve;
            Color kiremit = SeriAlevi.R("#B4503B"), koyuKiremit = SeriAlevi.R("#8E3A28"), soluk = SeriAlevi.R("#6B5040");
            Color camgobegi = ay != null ? ay.camgobegi * 0.82f : SeriAlevi.R("#3E8E86"); camgobegi.a = 1f;
            var r = (RectTransform)transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            grup = gameObject.AddComponent<CanvasGroup>(); grup.alpha = 0f;
            gameObject.AddComponent<Image>().color = new Color(0.12f, 0.08f, 0.06f, 0.5f); // donmuş kare görünür kalır; dokunuşları tutar

            // donma etiketi + geri sayım halkası (üstte, bölüm sayaçlarının altında)
            var don = Mekanik.Kece("ZamanDondu", transform, new Vector2(400, 96), krem, 48, false, true);
            don.anchorMin = don.anchorMax = new Vector2(0, 1); don.anchoredPosition = new Vector2(60 + 200, -300);
            var dy = Mekanik.Yazi("Yazi", don, new Vector2(360, 80), Vector2.zero, 44, koyuKiremit, Dil.T("teklif.zamanDondu", "ZAMAN DONDU"));
            dy.characterSpacing = 4f; dy.textWrappingMode = TextWrappingModes.NoWrap;
            don.sizeDelta = new Vector2(Mathf.Clamp(dy.GetPreferredValues(dy.text, 2000, 80).x + 80, 300, 600), 96);
            dy.rectTransform.sizeDelta = new Vector2(don.sizeDelta.x - 40, 80); don.anchoredPosition = new Vector2(60 + don.sizeDelta.x * 0.5f, -300);
            var hz = Mekanik.Duz("Halka", transform, new Vector2(150, 150), krem);
            hz.anchorMin = hz.anchorMax = new Vector2(1, 1); hz.anchoredPosition = new Vector2(-60 - 75, -300);
            hz.GetComponent<Image>().sprite = SeriAlevi.Daire;
            var hd = Mekanik.Duz("Dolgu", hz, new Vector2(132, 132), SeriAlevi.R("#C8604A"));
            halkaDolgu = hd.GetComponent<Image>(); halkaDolgu.sprite = SeriAlevi.HalkaDolu; halkaDolgu.type = Image.Type.Filled;
            halkaDolgu.fillMethod = Image.FillMethod.Radial360; halkaDolgu.fillOrigin = (int)Image.Origin360.Top; halkaDolgu.fillClockwise = false; halkaDolgu.fillAmount = 1f;
            sayiYazi = Mekanik.Yazi("Sayi", hz, new Vector2(110, 90), new Vector2(0, 2), 64, koyuKiremit, Mathf.CeilToInt(sure).ToString());
            sonSayi = Mathf.CeilToInt(sure);

            // keçe kart: içerik yukarıdan aşağı dizilir, kart boyu içeriğe göre
            // dar telefonda (tuval ~980 birim genişlik) kart kenara yapışmaz
            var tuval = Mekanik.TuvalBoyu(this);
            float W = Mathf.Min(960f, tuval.x - 56f), IcW = W - 100f;
            kart = Mekanik.Kece("Kart", transform, new Vector2(W, 400), krem, 72);
            kart.anchorMin = kart.anchorMax = new Vector2(0.5f, 0f); kart.pivot = new Vector2(0.5f, 0f);
            var parcalar = new System.Collections.Generic.List<(RectTransform r, float ara)>();

            var cumle = Mekanik.Yazi("Cumle", kart, new Vector2(IcW, 140), Vector2.zero, 56, kahve, b.cumle);
            cumle.fontSizeMin = 36f;
            float ch = Mathf.Clamp(cumle.GetPreferredValues(b.cumle, IcW, 0).y + 6f, 70f, 150f);
            cumle.rectTransform.sizeDelta = new Vector2(IcW, ch);
            parcalar.Add((cumle.rectTransform, 0f));

            if (b.adimToplam >= 2 && b.adimTamam >= 1)
            {
                var kutu = Mekanik.Kece("Emek", kart, new Vector2(IcW + 20, 246), SeriAlevi.R("#F1E4CF"), 48, false, false);
                float bw = IcW - 40 - 250;
                var bas = Mekanik.Yazi("Baslik", kutu, new Vector2(bw, 60), new Vector2(-(IcW - 40) * 0.5f + bw * 0.5f, 80), 40, kahve, Dil.T("teklif.emek", "Emeğin boşa gitmesin"));
                bas.alignment = TextAlignmentOptions.MidlineLeft; bas.fontSizeMin = 28f; if (ay != null && ay.govdeYazi != null) bas.font = ay.govdeYazi;
                var oran = Mekanik.Yazi("Oran", kutu, new Vector2(240, 60), new Vector2((IcW - 40) * 0.5f - 120, 80), 40, camgobegi, Dil.F("teklif.adim", "{0}/{1} adım", b.adimTamam, b.adimToplam));
                oran.alignment = TextAlignmentOptions.MidlineRight; oran.fontSizeMin = 26f;
                int n = Mathf.Clamp(b.adimToplam, 2, 8); float ara = 20f, kw = (IcW - 40 - ara * (n - 1)) / n;
                for (int i = 0; i < n; i++)
                {
                    bool tamam = i < b.adimTamam;
                    var kk = Mekanik.Kece("Adim" + i, kutu, new Vector2(kw, 76), tamam ? camgobegi : SeriAlevi.R("#E9D9C0"), 26, !tamam, false);
                    kk.anchoredPosition = new Vector2(-(IcW - 40) * 0.5f + kw * 0.5f + i * (kw + ara), 2);
                    if (tamam) Tik(kk);
                }
                var alt = Mekanik.Yazi("Alt", kutu, new Vector2(IcW - 20, 52), new Vector2(0, -80), 36, soluk, Dil.F("teklif.adimSifir", "Baştan başlarsan {0} adım sıfırlanır.", b.adimTamam));
                alt.fontSizeMin = 26f; if (ay != null && ay.govdeYazi != null) alt.font = ay.govdeYazi;
                parcalar.Add((kutu, 24f));
            }

            if (b.seriGoster && b.seri >= 1)
            {
                var kutu = Mekanik.Kece("Seri", kart, new Vector2(IcW + 20, 156), SeriAlevi.R("#FCE6D3"), 48, false, false);
                var ag = new GameObject("Alev", typeof(RectTransform)); ag.transform.SetParent(kutu, false);
                var alev = ag.AddComponent<SeriAlevi>();
                ((RectTransform)ag.transform).anchoredPosition = new Vector2(-(IcW + 20) * 0.5f + 34 + 56, 0); alev.Kur(b.seri, 112f, mini: true);
                var hap = Mekanik.Kece("Sayi", ag.transform, new Vector2(64, 56), SeriAlevi.R("#4A3325"), 28, false, false);
                hap.anchoredPosition = new Vector2(42, -40);
                var hy = Mekanik.Yazi("Yazi", hap, new Vector2(60, 50), Vector2.zero, 34, Color.white, b.seri.ToString()); hy.fontSizeMin = 18f;
                hap.sizeDelta = new Vector2(Mathf.Max(64, hy.GetPreferredValues(hy.text, 400, 50).x + 26), 56);
                float tx = -(IcW + 20) * 0.5f + 34 + 112 + 30, tw = IcW + 20 - 34 - 112 - 30 - 30;
                var t1 = Mekanik.Yazi("Uyari", kutu, new Vector2(tw, 64), new Vector2(tx + tw * 0.5f, 26), 44, koyuKiremit, Dil.F("teklif.seriBozulur", "{0} bölümlük serin bozulacak!", b.seri));
                t1.alignment = TextAlignmentOptions.MidlineLeft; t1.fontSizeMin = 28f;
                int esik = Seri.SonrakiEsik(b.seri);
                var t2 = Mekanik.Yazi("Kalan", kutu, new Vector2(tw, 52), new Vector2(tx + tw * 0.5f, -32), 34, soluk, Dil.F("teklif.seriKalan", "{0} bölüm daha: {1}", esik - b.seri, OdulAdi(esik)));
                t2.alignment = TextAlignmentOptions.MidlineLeft; t2.fontSizeMin = 24f; if (ay != null && ay.govdeYazi != null) t2.font = ay.govdeYazi;
                parcalar.Add((kutu, 22f));
            }

            var izle = Mekanik.Kece("Izle", kart, new Vector2(IcW, 156), kiremit, 54);
            var ig = izle.GetComponent<Kece>(); if (ig.Govde != null) ig.Govde.raycastTarget = true;
            var iy = Mekanik.Yazi("Yazi", izle, new Vector2(IcW - 290, 110), new Vector2(-IcW * 0.5f + 40 + (IcW - 290) * 0.5f, 4), 60, Color.white, Dil.T("teklif.izleDevam", "İzle, devam et"));
            iy.fontSizeMin = 34f;
            var ep = Mekanik.Kece("Ek", izle, new Vector2(190, 86), krem, 30, false, false); ep.anchoredPosition = new Vector2(IcW * 0.5f - 30 - 95, 4);
            var ey = Mekanik.Yazi("Yazi", ep, new Vector2(176, 76), Vector2.zero, 46, koyuKiremit, Dil.F("teklif.ekSn", "+{0} sn", Mathf.RoundToInt(BolumYoneticisi.EkSure)));
            ey.fontSizeMin = 26f; ey.textWrappingMode = TextWrappingModes.NoWrap;
            izle.gameObject.AddComponent<Button>().onClick.AddListener(() => Bitir(true));
            parcalar.Add((izle, 30f));

            var hayir = Mekanik.Yazi("Hayir", kart, new Vector2(IcW, 84), Vector2.zero, 40, soluk, Dil.T("teklif.vazgec", "Vazgeç, baştan başla"));
            hayir.raycastTarget = true; hayir.fontSizeMin = 28f; if (ay != null && ay.govdeYazi != null) hayir.font = ay.govdeYazi;
            hayir.gameObject.AddComponent<Button>().onClick.AddListener(() => Bitir(false));
            parcalar.Add((hayir.rectTransform, 8f));

            // dizilim: üst boşluk (kurdele kartın kenarına biner), parçalar, alt boşluk
            float y = -104f;
            foreach (var (pr, a) in parcalar) { y -= a; pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 1f); pr.anchoredPosition = new Vector2(0, y - pr.sizeDelta.y * 0.5f); y -= pr.sizeDelta.y; }
            float h = -y + 26f;
            kart.sizeDelta = new Vector2(W, h); kart.anchoredPosition = new Vector2(0, 110);
            // kısa/geniş ekranda (tablet oranı) kart, üstte donma satırına yer kalacak kadar küçülür (alttan büyür; taşma yok)
            float H = tuval.y;
            float ks = Mathf.Clamp((H - 110f - 300f) / h, 0.6f, 1f);
            // donma etiketi ve halka kartın (kurdelenin) hemen üstünde; üst sayaçların altına inmez (tuval boyu cihaza göre)
            float satir = -Mathf.Max(300f, H - (110f + h * ks) - 62f * ks - 40f - 75f);
            don.anchoredPosition = new Vector2(don.anchoredPosition.x, satir); hz.anchoredPosition = new Vector2(hz.anchoredPosition.x, satir);

            var kurdele = Mekanik.Kece("Kurdele", kart, new Vector2(600, 124), kiremit, 44, true, true);
            kurdele.anchorMin = kurdele.anchorMax = new Vector2(0.5f, 1f); kurdele.anchoredPosition = new Vector2(0, 4);
            var ky = Mekanik.Yazi("Yazi", kurdele, new Vector2(560, 104), new Vector2(0, 4), 70, Color.white, Dil.T("teklif.eyvah", "Eyvah, az kaldı!"));
            ky.textWrappingMode = TextWrappingModes.NoWrap; ky.fontSizeMin = 40f;
            float kw2 = Mathf.Clamp(ky.GetPreferredValues(ky.text, 3000, 104).x + 110, 420, W - 60);
            kurdele.sizeDelta = new Vector2(kw2, 124); ky.rectTransform.sizeDelta = new Vector2(kw2 - 60, 104);

            Tween.Alpha(grup, 1f, 0.2f, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(0.85f * ks, 0.85f * ks, 1f), new Vector3(ks, ks, 1f), 0.35f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(izle, 1.04f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo, startDelay: 0.35f, useUnscaledTime: true);
            Tween.PunchScale(kurdele, Vector3.one * 0.12f, 0.45f, 6, startDelay: 0.2f, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Sasir, 0.5f, 1f); Ses.Cal(Ses.Tur.Zipla, 0.4f, 0.9f); Titresim.Cal(Titresim.Tur.Uyari);
        }

        /// Ödül eşiğinin adı: 20'de "sandık", öbürlerinde "+1 ipucu".
        public static string OdulAdi(int esik) => Seri.SandikEsigi(esik) ? Dil.T("seri.odulSandik", "sandık") : Dil.T("seri.odulIpucu", "+1 ipucu");

        /// Tamamlanan adım kutucuğunun beyaz onay işareti (iki çubuk; fontta ✓ olmayabilir).
        static void Tik(RectTransform ust)
        {
            var a = Mekanik.Duz("TikA", ust, new Vector2(10, 24), Color.white); a.anchoredPosition = new Vector2(-9, -4); a.localEulerAngles = new Vector3(0, 0, 45);
            var b = Mekanik.Duz("TikB", ust, new Vector2(10, 44), Color.white); b.anchoredPosition = new Vector2(8, 3); b.localEulerAngles = new Vector3(0, 0, -38);
        }

        void Bitir(bool evet)
        {
            if (bitti) return;
            bitti = true; Acik = false; if (acikKart == this) acikKart = null;
            if (evet) Ses.Cal(Ses.Tur.Bas, 0.6f);
            var k = karar; karar = null;
            Tween.Alpha(grup, 0f, 0.18f, useUnscaledTime: true).OnComplete(this, t => Destroy(t.gameObject));
            k?.Invoke(evet);
        }

        void OnDestroy() { if (acikKart == this) acikKart = null; if (!bitti) { Acik = false; var k = karar; karar = null; k?.Invoke(false); } }
    }
}
