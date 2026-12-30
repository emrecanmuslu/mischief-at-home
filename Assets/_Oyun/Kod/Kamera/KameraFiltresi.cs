using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Ev kamerası görüntüsünün süsleri (tasarım G, 2026-12-14): ince krem köşeler, yarı saydam hap rozetler (yanıp sönen ● KAYIT, saat, kamera adı)
    /// ve geçişlerde kısa parazit. Ekranı soldurmaz: sıcak ton gündüz görünmez, tarama çizgisi yok (alan eski sahneler için duruyor).
    /// Saat dakikada bir, parazit yalnız oynarken güncellenir.
    /// </summary>
    public class KameraFiltresi : MonoBehaviour
    {
        public Graphic kayitNoktasi;
        public TMP_Text saat;
        public TMP_Text kameraAdi;
        public RawImage parazit;
        [Tooltip("Yatay tarama çizgileri (döşenir)")]
        public RawImage tarama;
        public float taramaAdim = 20f;
        [Tooltip("Kamera görüntüsü hacmi (balık gözü, kumlanma): Ayarlar'da efekt azaltılınca bunlar kapanır")]
        public UnityEngine.Rendering.Volume kameraEfekti;
        [Tooltip("Gece görüşü rozetinin ay simgesi")]
        public Sprite geceSimge;

        float parazitSure, saatSayac;

        void OnEnable()
        {
            if (kayitNoktasi != null) Tween.Alpha(kayitNoktasi, 1f, 0.15f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo);
            SaatYaz();
            TaramaDose();
            if (parazit != null) parazit.gameObject.SetActive(false);
            Ayarlar.Degisti += AyarUygula; Performans.KademeDegisti += AyarUygula; AyarUygula(); // izleyici Düşük'e indirince de kapansın
        }

        void OnDisable() { Ayarlar.Degisti -= AyarUygula; Performans.KademeDegisti -= AyarUygula; if (kayitNoktasi != null) Tween.StopAll(kayitNoktasi); }

        /// Efekt azalt: tarama çizgisi (varsa), parazit ve balık gözü kapanır (renk ayarı, köşe kararması ve rozetler kalır).
        void AyarUygula()
        {
            bool az = Ayarlar.EfektAzalt;
            if (tarama != null) tarama.enabled = !az;
            if (az && parazit != null) { parazitSure = 0f; parazit.gameObject.SetActive(false); }
            var p = kameraEfekti != null ? kameraEfekti.sharedProfile : null;
            if (p == null) return;
            bool kapali = az || Performans.Dusuk; // düşük kademe cihazda balık gözü ve kumlanma hep kapalı (köşe kararması kalır)
            if (p.TryGet(out UnityEngine.Rendering.Universal.LensDistortion ld)) ld.active = !kapali;
            if (p.TryGet(out UnityEngine.Rendering.Universal.FilmGrain fg)) fg.active = !kapali;
        }

        void TaramaDose()
        {
            if (tarama == null) return;
            var r = tarama.rectTransform.rect;
            tarama.uvRect = new Rect(0, 0, Mathf.Max(1, r.width / taramaAdim), Mathf.Max(1, r.height / taramaAdim));
        }

        void OnRectTransformDimensionsChange() { if (isActiveAndEnabled) TaramaDose(); }

        void SaatYaz() { if (saat != null) saat.text = System.DateTime.Now.ToString("HH:mm"); }

        public void AdAyarla(string ad) { if (kameraAdi != null) kameraAdi.text = ad; }

        RectTransform anneRozet; TMP_Text anneYazi, anneSaniye; Image anneDolgu; Kece anneKece; RectTransform anneSimgeRt;
        [Tooltip("Anne geliyor rozetinin anne portresi")]
        public Sprite anneSimge;
        const float AnneOlcek = 1.35f;

        static readonly Color AnneKrem = new(0.96f, 0.92f, 0.84f), AnneKahve = new(0.33f, 0.22f, 0.16f),
            AnneYesil = new(0.45f, 0.60f, 0.42f), AnneKiremit = new(0.80f, 0.36f, 0.26f);

        /// Anne geliyor sayacı (sistem 8; keçe rozet 2026-12-15): sol altta krem keçe rozet — solda kiremit çerçeveli anne portresi,
        /// "Anne geliyor" yazısı, sağda kalan saniye, altta anne yaklaştıkça dolan çubuk. Son 5 sn kiremide döner ve tıklar.
        /// saniye &lt; 0: gizle; 0: "Anne geldi!". oran: geçen sürenin oranı (0..1). Saniyede bir çağrılır; çubuk o saniye boyunca akar.
        public void AnneSayaci(int saniye, float oran = 1f)
        {
            if (saniye < 0) { if (anneRozet != null) anneRozet.gameObject.SetActive(false); return; }
            if (anneRozet == null && !AnneRozetKur()) return;
            AnneYeri();
            bool yeni = !anneRozet.gameObject.activeSelf;
            anneRozet.gameObject.SetActive(true);
            if (yeni) { Tween.StopAll(anneRozet); anneRozet.localScale = Vector3.one * 0.8f; Tween.Scale(anneRozet, 1f, 0.35f, Ease.OutBack, useUnscaledTime: true); if (anneDolgu != null) anneDolgu.fillAmount = 0f; }
            bool son = saniye <= 5;
            anneYazi.text = saniye == 0 ? Dil.T("anne.geldi", "Anne geldi!") : Dil.T("anne.geliyor", "Anne geliyor");
            anneSaniye.text = saniye == 0 ? "" : saniye.ToString();
            anneSaniye.color = son ? AnneKiremit : AnneKahve;
            if (anneDolgu != null)
            {
                anneDolgu.color = son ? AnneKiremit : AnneYesil;
                Tween.StopAll(anneDolgu);
                float hedef = saniye == 0 ? 1f : Mathf.Clamp01(oran);
                Tween.Custom(anneDolgu, anneDolgu.fillAmount, hedef, 0.95f, (im, v) => im.fillAmount = v, Ease.Linear); // oyun zamanıyla (Esc'de durur)
            }
            if (son || saniye == 0)
            {
                Tween.StopAll(anneSimgeRt); anneSimgeRt.localScale = Vector3.one; anneSimgeRt.localRotation = Quaternion.identity;
                Tween.PunchScale(anneSimgeRt, Vector3.one * (saniye == 0 ? 0.25f : 0.14f), 0.35f, 5, useUnscaledTime: true);
                Tween.PunchLocalRotation(anneSimgeRt, new Vector3(0, 0, 8f), 0.35f, 6, useUnscaledTime: true);
            }
        }

        bool AnneRozetKur()
        {
            if (kameraAdi == null || !(kameraAdi.transform.parent is RectTransform kaynak)) return false;
            anneRozet = new GameObject("AnneRozeti", typeof(RectTransform)).GetComponent<RectTransform>();
            anneRozet.SetParent(kaynak.parent, false); anneRozet.gameObject.layer = kaynak.gameObject.layer;
            // alt orta (kullanıcı 2026-12-15): simetrik, kamera köşe çizgilerinin arasında ve alt çizginin üstünde, onlara değmez
            anneRozet.anchorMin = anneRozet.anchorMax = new Vector2(0.5f, 0.5f); anneRozet.pivot = new Vector2(0.5f, 0f);
            anneRozet.sizeDelta = new Vector2(330f, 92f) * AnneOlcek;
            // içerik 330x92 tasarlanıp büyütülür (ölçek tweenleri kökte kalır)
            var ic = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>(); ic.SetParent(anneRozet, false);
            ic.anchorMin = ic.anchorMax = new Vector2(0.5f, 0.5f); ic.pivot = new Vector2(0.5f, 0.5f); ic.sizeDelta = new Vector2(330f, 92f); ic.localScale = Vector3.one * AnneOlcek;
            // gövde: krem keçe hap
            var g = new GameObject("Govde", typeof(RectTransform)).GetComponent<RectTransform>(); g.SetParent(ic, false);
            g.anchorMin = Vector2.zero; g.anchorMax = Vector2.one; g.offsetMin = new Vector2(46f, 0f); g.offsetMax = Vector2.zero;
            anneKece = g.gameObject.AddComponent<Kece>(); anneKece.renk = AnneKrem; anneKece.yaricap = 46f; anneKece.golgeKayma = 6f; anneKece.Kur();
            if (anneKece.Govde != null) anneKece.Govde.raycastTarget = false;
            var font = kameraAdi.font;
            anneYazi = Yazi(g, "Yazi", font, 27f, AnneKahve, TextAlignmentOptions.Left, new Vector2(62f, 13f), new Vector2(170f, 38f));
            anneYazi.enableAutoSizing = true; anneYazi.fontSizeMin = 16f; anneYazi.fontSizeMax = 27f;
            anneSaniye = Yazi(g, "Saniye", font, 44f, AnneKahve, TextAlignmentOptions.Center, new Vector2(226f, 2f), new Vector2(52f, 80f));
            anneSaniye.overflowMode = TextOverflowModes.Overflow; // tek-iki rakam: dikeyde sığmayınca üç nokta tüm sayıyı silmesin
            // çubuk: koyu oluk + dolgu
            var oluk = new GameObject("Oluk", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
            oluk.transform.SetParent(g, false); Konum(oluk.rectTransform, new Vector2(62f, -20f), new Vector2(160f, 14f));
            var ay = ArayuzAyarlari.Ornek; Sprite yuv = ay != null ? ay.keceSprite : null;
            oluk.sprite = yuv; oluk.type = Image.Type.Sliced; oluk.pixelsPerUnitMultiplier = 96f / 7f; oluk.color = new Color(0.33f, 0.22f, 0.16f, 0.22f); oluk.raycastTarget = false;
            anneDolgu = new GameObject("Dolgu", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
            anneDolgu.transform.SetParent(oluk.transform, false);
            var dr = anneDolgu.rectTransform; dr.anchorMin = Vector2.zero; dr.anchorMax = Vector2.one; dr.offsetMin = new Vector2(2f, 2f); dr.offsetMax = new Vector2(-2f, -2f);
            anneDolgu.sprite = yuv; anneDolgu.type = Image.Type.Filled; anneDolgu.fillMethod = Image.FillMethod.Horizontal; anneDolgu.fillOrigin = 0;
            anneDolgu.color = AnneYesil; anneDolgu.fillAmount = 0f; anneDolgu.raycastTarget = false;
            // portre: kiremit keçe daire, içinde anne
            anneSimgeRt = new GameObject("Portre", typeof(RectTransform)).GetComponent<RectTransform>(); anneSimgeRt.SetParent(ic, false);
            anneSimgeRt.anchorMin = anneSimgeRt.anchorMax = new Vector2(0f, 0.5f); anneSimgeRt.pivot = new Vector2(0.5f, 0.5f);
            anneSimgeRt.anchoredPosition = new Vector2(52f, 2f); anneSimgeRt.sizeDelta = new Vector2(104f, 104f);
            var pk = anneSimgeRt.gameObject.AddComponent<Kece>(); pk.renk = AnneKiremit; pk.yaricap = 52f; pk.golgeKayma = 6f; pk.Kur();
            if (pk.Govde != null) pk.Govde.raycastTarget = false;
            if (anneSimge != null)
            {
                var im = new GameObject("Anne", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
                im.transform.SetParent(anneSimgeRt, false); im.sprite = anneSimge; im.preserveAspect = true; im.raycastTarget = false;
                Konum(im.rectTransform, Vector2.zero, new Vector2(88f, 88f), new Vector2(0.5f, 0.5f));
            }
            return true;
        }

        static void Konum(RectTransform r, Vector2 yer, Vector2 boy, Vector2? capa = null)
        {
            var c = capa ?? new Vector2(0f, 0.5f);
            r.anchorMin = r.anchorMax = c; r.pivot = capa.HasValue ? new Vector2(0.5f, 0.5f) : new Vector2(0f, 0.5f);
            r.anchoredPosition = yer; r.sizeDelta = boy;
        }

        static TMP_Text Yazi(Transform ust, string ad, TMP_FontAsset font, float boy, Color renk, TextAlignmentOptions hiza, Vector2 yer, Vector2 kutu)
        {
            var t = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            t.transform.SetParent(ust, false); t.font = font; t.fontSize = boy; t.color = renk; t.alignment = hiza; t.raycastTarget = false;
            t.textWrappingMode = TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Ellipsis;
            Konum(t.rectTransform, yer, kutu); return t;
        }

        RectTransform geceRozet; Graphic sicakTon; Color sicakRenk; bool sicakKayitli;

        RawImage geceTarama; Image geceParlama; static Texture2D taramaDoku; Vector2 rozetYeri;

        /// Gece görüşü tarama çizgileri (2026-12-27): 4 piksellik döşenen doku (1 koyu satır), arayüzün altında; efekt azaltta kapalı.
        void GeceTarama(bool acik)
        {
            if (acik && geceTarama == null)
            {
                if (taramaDoku == null)
                {
                    taramaDoku = new Texture2D(1, 4, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, name = "GeceTarama" };
                    taramaDoku.SetPixels(new[] { new Color(0, 0, 0, 0.32f), new Color(0, 0, 0, 0.1f), Color.clear, Color.clear }); taramaDoku.Apply();
                }
                geceTarama = new GameObject("GeceTarama", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                var rt = geceTarama.rectTransform; rt.SetParent(transform, false); rt.SetAsFirstSibling();
                rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                geceTarama.texture = taramaDoku; geceTarama.raycastTarget = false; geceTarama.color = new Color(0.6f, 1f, 0.6f, 1f);
                geceParlama = new GameObject("GeceParlama", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                var pr = geceParlama.rectTransform; pr.SetParent(transform, false); pr.SetSiblingIndex(1);
                pr.anchorMin = Vector2.zero; pr.anchorMax = Vector2.one; pr.offsetMin = pr.offsetMax = Vector2.zero;
                geceParlama.raycastTarget = false; geceParlama.color = new Color(0.78f, 1f, 0.78f, 0f);
            }
            if (geceTarama == null) return;
            geceTarama.gameObject.SetActive(acik && !Ayarlar.EfektAzalt);
            if (acik)
            {
                var r = ((RectTransform)transform).rect; // ekran yüksekliğine göre ~3 px'lik çizgi aralığı (1170 px genişlikte ~4 px)
                float adim = Mathf.Max(3f, r.height / 600f);
                geceTarama.uvRect = new Rect(0, 0, 1, Mathf.Max(1f, r.height / adim));
            }
            if (!acik && geceParlama != null) { Tween.StopAll(geceParlama); geceParlama.color = new Color(0.78f, 1f, 0.78f, 0f); }
        }

        /// Gece görüşü göstergesi (2026-12-14): sol altta ay simgeli "Gece görüşü" rozeti; sıcak ton serin griye döner.
        /// Rozet ilk kullanımda kamera rozetinden kopyalanır (anne sayacıyla aynı yol).
        /// acilis (2026-12-27): açılış anı: kısa yeşil-beyaz parlama + parazit; rozet ekranın ortasında büyük çıkar, ~1 sn kalır,
        /// sonra küçülerek sol alttaki yerine kayar. Açılışsız çağrıda (Yeniden dene) doğrudan köşede.
        /// kapanis (ortak ışık kuralı 2026-12-27): ışık geldi: kısa sıcak-beyaz parlama, rozet küçülüp söner.
        public void GeceModu(bool acik, bool acilis = false, bool kapanis = false)
        {
            GeceTarama(acik);
            if (!acik && kapanis && geceParlama != null)
            {
                Tween.StopAll(geceParlama);
                geceParlama.color = new Color(1f, 0.97f, 0.86f, 0.7f);
                Tween.Alpha(geceParlama, 0f, 0.5f, Ease.OutQuad, useUnscaledTime: true);
            }
            if (acik && acilis)
            {
                if (geceParlama != null)
                {
                    Tween.StopAll(geceParlama);
                    geceParlama.color = new Color(0.78f, 1f, 0.78f, 0.85f);
                    Tween.Alpha(geceParlama, 0f, 0.4f, Ease.OutQuad, useUnscaledTime: true);
                }
                Parazit(0.45f);
            }
            if (!sicakKayitli)
            {
                sicakKayitli = true;
                var t = transform.parent != null ? transform.parent.Find("SicakTon") : null;
                if (t != null && t.TryGetComponent(out sicakTon)) sicakRenk = sicakTon.color;
            }
            if (sicakTon != null)
            {
                Tween.StopAll(sicakTon);
                var hedef = acik ? new Color(0.62f, 1f, 0.62f, 0.05f) : sicakRenk; // fosfor yeşili
                if (sicakTon.color != hedef) Tween.Color(sicakTon, hedef, 0.4f, useUnscaledTime: true);
            }
            if (!acik)
            {
                if (geceRozet != null)
                {
                    Tween.StopAll(geceRozet);
                    if (kapanis && geceRozet.gameObject.activeSelf)
                    {
                        var r = geceRozet;
                        Tween.Scale(r, 0f, 0.3f, Ease.InBack, useUnscaledTime: true)
                            .OnComplete(() => { if (r != null) { r.gameObject.SetActive(false); r.localScale = Vector3.one; } });
                    }
                    else geceRozet.gameObject.SetActive(false);
                }
                AnneYeri(); return;
            }
            if (geceRozet == null)
            {
                if (kameraAdi == null || !(kameraAdi.transform.parent is RectTransform kaynak)) return;
                geceRozet = Instantiate(kaynak, kaynak.parent);
                geceRozet.name = "GeceRozeti";
                // kamera adının hemen ALTINDA, sağ kenarı onunla hizalı (kullanıcı 2026-12-30: ters köşede, sol altta KAM düğmesine
                // biniyordu; ikisi de kameranın durum bilgisi, birlikte durur; alt sıra yalnız düğmelere kalır). Çapa/pivot kaynaktan kopya.
                var H = kaynak.sizeDelta.y; float w = kaynak.sizeDelta.x * 0.92f;
                geceRozet.sizeDelta = new Vector2(w, H);
                geceRozet.anchoredPosition = kaynak.anchoredPosition + new Vector2((1f - kaynak.pivot.x) * (kaynak.sizeDelta.x - w), -H - 10f);
                rozetYeri = geceRozet.anchoredPosition;
                if (geceRozet.TryGetComponent<Kece>(out var kece)) { kece.renk = new Color(0.08f, 0.2f, 0.1f, 0.7f); kece.Kur(); } // yarı saydam koyu yeşil hap
                var yazi = geceRozet.GetComponentInChildren<TMP_Text>();
                if (yazi != null)
                {
                    if (yazi.TryGetComponent<DilYazi>(out var dy)) Destroy(dy);
                    var yr = yazi.rectTransform; yr.anchoredPosition += new Vector2(22f, 0f); yr.sizeDelta = new Vector2(yr.sizeDelta.x - 50f, yr.sizeDelta.y);
                    yazi.enableAutoSizing = true; yazi.fontSizeMin = 20f; yazi.fontSizeMax = yazi.fontSize;
                }
                if (geceSimge != null)
                {
                    var s = new GameObject("Ay", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                    s.transform.SetParent(geceRozet, false); s.sprite = geceSimge; s.preserveAspect = true; s.raycastTarget = false;
                    s.color = new Color(0.75f, 1f, 0.75f);
                    var sr = s.rectTransform; sr.anchorMin = sr.anchorMax = new Vector2(0f, 0.5f); sr.pivot = new Vector2(0f, 0.5f);
                    sr.anchoredPosition = new Vector2(18f, 0f); sr.sizeDelta = new Vector2(40f, 40f);
                }
            }
            var gy = geceRozet.GetComponentInChildren<TMP_Text>();
            if (gy != null) gy.text = Dil.T("kamera.geceGorusu", "Gece görüşü");
            geceRozet.gameObject.SetActive(true);
            Tween.StopAll(geceRozet); geceRozet.anchoredPosition = rozetYeri; // yarıda kalmış kayma geri alınır
            if (gy != null) gy.color = new Color(0.8f, 1f, 0.8f);
            if (acilis && geceRozet.parent is RectTransform ust)
            {
                // ortada büyük (1 sn), sonra yerine küçülerek kayar
                var yer = geceRozet.localPosition;
                geceRozet.localPosition = (Vector3)ust.rect.center; geceRozet.localScale = Vector3.one * 0.6f;
                Sequence.Create(useUnscaledTime: true)
                    .Chain(Tween.Scale(geceRozet, 1.9f, 0.3f, Ease.OutBack))
                    .ChainDelay(1f)
                    .Chain(Tween.LocalPosition(geceRozet, yer, 0.5f, Ease.InOutCubic))
                    .Group(Tween.Scale(geceRozet, 1f, 0.5f, Ease.InOutCubic));
            }
            else
            {
                geceRozet.localScale = Vector3.one * 0.85f;
                Tween.Scale(geceRozet, 1f, 0.3f, Ease.OutBack, useUnscaledTime: true);
            }
            AnneYeri();
        }

        /// Anne sayacının yeri hiçbir şeye göre kaymaz (kullanıcı 2026-12-28): alt orta, köşe çizgilerinin hemen üstü.
        /// Öbür arayüz (ör. robot süpürge joystick'i) sayacın üstüne yerleşir.
        void AnneYeri()
        {
            if (anneRozet == null || !(anneRozet.parent is RectTransform ust)) return;
            anneRozet.anchoredPosition = new Vector2(0f, AnneAlt(ust) - ust.rect.center.y + 34f);
        }

        RectTransform AnneUstKati() => anneRozet != null ? anneRozet.parent as RectTransform
            : kameraAdi != null && kameraAdi.transform.parent != null ? kameraAdi.transform.parent.parent as RectTransform : null;

        /// Anne sayacının üst kenarının ekran pikseli (sayaç kapalıyken de duracağı yer); bulunamazsa -1.
        /// Robot süpürge joystick'i bunun hemen üstüne kurulur (anne olan ve olmayan bölümde aynı yer).
        public static float AnneUstEkran()
        {
            var kf = Object.FindFirstObjectByType<KameraFiltresi>();
            if (kf == null) return -1f;
            var ust = kf.AnneUstKati(); if (ust == null) return -1f;
            var cv = ust.GetComponentInParent<Canvas>(); if (cv != null) cv = cv.rootCanvas;
            var cam = cv != null && cv.renderMode != RenderMode.ScreenSpaceOverlay ? cv.worldCamera : null;
            Canvas.ForceUpdateCanvases();
            float ustY = kf.AnneAlt(ust) + 34f + 92f * AnneOlcek;
            return RectTransformUtility.WorldToScreenPoint(cam, ust.TransformPoint(new Vector3(ust.rect.center.x, ustY, 0f))).y;
        }

        float AnneAlt(RectTransform ust)
        {
            // alttaki köşe çizgilerinin en alt noktası (çizgi kalınlığı dahil) + pay; gece rozeti sol altta kaldığı için çakışmaz
            float alt = float.MaxValue; var k = new Vector3[4];
            foreach (RectTransform t in ust)
            {
                if (t.name != "Kose" || !t.gameObject.activeSelf) continue;
                t.GetWorldCorners(k);
                for (int i = 0; i < 4; i++) alt = Mathf.Min(alt, ust.InverseTransformPoint(k[i]).y);
            }
            if (alt == float.MaxValue) alt = ust.rect.yMin + 260f;
            return alt;
        }

        // ---- bölüm etiketi (Revize 4b, madde 8): yükleme ekranı kapanınca sol üstteki "● KAYIT 14:32" rozeti bir an
        // "● Seviye N · Bölüm adı" etiketine döner (kamera kaydının köşe yazısı gibi), sonra geri gelir. Yazıya göre genişler.
        RectTransform etiket; TMP_Text etiketYazi; Graphic etiketNokta; CanvasGroup etiketGrup, kayitGrup; Sequence etiketTw;

        public void BolumEtiketi(string metin, float kal = 1.5f)
        {
            if (kayitNoktasi == null || !(kayitNoktasi.transform.parent is RectTransform kr) || string.IsNullOrEmpty(metin)) return;
            if (etiket == null)
            {
                etiket = new GameObject("BolumEtiketi", typeof(RectTransform)).GetComponent<RectTransform>();
                etiket.SetParent(kr.parent, false); etiket.gameObject.layer = kr.gameObject.layer;
                etiket.anchorMin = etiket.anchorMax = kr.anchorMin; etiket.pivot = new Vector2(0f, 0.5f);
                etiket.anchoredPosition = kr.anchoredPosition - new Vector2(kr.sizeDelta.x * kr.pivot.x, 0f);
                etiket.sizeDelta = kr.sizeDelta;
                var k = etiket.gameObject.AddComponent<Kece>(); k.renk = kr.TryGetComponent<Kece>(out var kk) ? kk.renk : new Color(0.157f, 0.11f, 0.078f, 0.55f);
                k.dikis = false; k.golge = false; k.yaricap = kr.sizeDelta.y / 2f; k.Kur();
                if (k.Govde != null) k.Govde.raycastTarget = false;
                var n = Instantiate(kayitNoktasi.gameObject, etiket, false); n.name = "Nokta";
                var c = n.GetComponent<Canvas>(); if (c != null) Destroy(c); // asıl noktanın kendi tuvali (yanıp sönme) kopyada gerekmez
                etiketNokta = n.GetComponent<Graphic>();
                var nr = (RectTransform)n.transform; nr.anchorMin = nr.anchorMax = new Vector2(0f, 0.5f); nr.anchoredPosition = new Vector2(38f, 0f);
                var font = kameraAdi != null ? kameraAdi.font : null;
                etiketYazi = Yazi(etiket, "Yazi", font, 34f, Color.white, TextAlignmentOptions.Left, new Vector2(64f, 2f), new Vector2(200f, 50f));
                etiketYazi.enableAutoSizing = true; etiketYazi.fontSizeMin = 22f; etiketYazi.fontSizeMax = 34f;
                etiketGrup = etiket.gameObject.AddComponent<CanvasGroup>(); etiketGrup.blocksRaycasts = false;
                if (!kr.TryGetComponent(out kayitGrup)) kayitGrup = kr.gameObject.AddComponent<CanvasGroup>();
            }
            // genişlik: yazının boyu + nokta + kenar payları; sağdaki kamera adı rozetine değmez (11 dilde uzun adlar küçülür, sonra kısalır)
            float enCok = 600f, yaziEn = Mathf.Min(etiketYazi.GetPreferredValues(metin, 9999f, 50f).x, enCok - 90f);
            float genis = Mathf.Max(kr.sizeDelta.x, yaziEn + 90f);
            etiketYazi.text = metin;
            etiketYazi.rectTransform.sizeDelta = new Vector2(genis - 90f, 50f);
            etiketTw.Stop(); Tween.StopAll(etiketGrup); Tween.StopAll(kayitGrup); Tween.StopAll(etiket);
            if (etiketNokta != null) { Tween.StopAll(etiketNokta); Tween.Alpha(etiketNokta, 1f, 0.15f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true); }
            etiket.gameObject.SetActive(true);
            etiketGrup.alpha = 0f; etiket.sizeDelta = kr.sizeDelta;
            etiketTw = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Alpha(kayitGrup, 0f, 0.18f))
                .Group(Tween.Alpha(etiketGrup, 1f, 0.18f))
                .Group(Tween.Custom(etiket, kr.sizeDelta.x, genis, 0.32f, (e, w) => e.sizeDelta = new Vector2(w, e.sizeDelta.y), Ease.OutCubic))
                .ChainDelay(kal)
                .Chain(Tween.Custom(etiket, genis, kr.sizeDelta.x, 0.28f, (e, w) => e.sizeDelta = new Vector2(w, e.sizeDelta.y), Ease.InCubic))
                .Group(Tween.Alpha(etiketGrup, 0f, 0.28f))
                .Group(Tween.Alpha(kayitGrup, 1f, 0.28f))
                .ChainCallback(this, f => { if (f.etiketNokta != null) Tween.StopAll(f.etiketNokta); f.etiket.gameObject.SetActive(false); });
        }

        /// Etiket hemen kalkar (bölümden çıkış).
        public void BolumEtiketiKapat()
        {
            if (etiket == null) return;
            etiketTw.Stop(); if (etiketNokta != null) Tween.StopAll(etiketNokta);
            etiket.gameObject.SetActive(false);
            if (kayitGrup != null) { Tween.StopAll(kayitGrup); kayitGrup.alpha = 1f; }
        }

        /// Kısa sinyal paraziti (kamera değişimi, bölüm geçişi).
        public void Parazit(float sure = 0.35f)
        {
            if (parazit == null || Ayarlar.EfektAzalt) return;
            parazitSure = sure; parazit.gameObject.SetActive(true);
        }

        void Update()
        {
            saatSayac -= Time.unscaledDeltaTime;
            if (saatSayac <= 0) { saatSayac = 30f; SaatYaz(); }
            if (parazitSure > 0f && parazit != null)
            {
                parazitSure -= Time.unscaledDeltaTime;
                parazit.uvRect = new Rect(Random.value, Random.value, 1.4f, 2.6f);
                var c = parazit.color; c.a = Mathf.Clamp01(parazitSure / 0.2f) * 0.85f; parazit.color = c;
                if (parazitSure <= 0f) parazit.gameObject.SetActive(false);
            }
        }
    }
}
