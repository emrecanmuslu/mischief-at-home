using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Bölüm yükleme ekranı (Revize 4b, kullanıcı seçimi 2026-12-20): her bölüm girişinde (menü, harita, Sonraki, Tekrar) kısa
    /// tam ekran örtü. Menünün duvar kâğıdı üstünde krem keçe kart: bölüm grubunun renginde şerit "Seviye N", altında bölüm adı,
    /// görev simgesi, zıplayan keçe noktalar ve her girişte sıradaki kısa ipucu / şakacı cümle. Kart örtünce bölüm arkada kurulur
    /// (kurulum görünmez); ipucu en az okunma süresi (2,5–4 sn) kalır ya da dokununca geçer, sonra yumuşakça açılır. İlk kullanımda kodla kurulur, sonra yeniden kullanılır
    /// (kendi tuvali; Update yok, noktalar yalnız açıkken canlanır). Kazadan sonra "Yeniden dene" bu ekranı kullanmaz.
    /// </summary>
    public class YuklemeEkrani : MonoBehaviour
    {
        /// Örtü açık. D6 (2026-12-22): bölümün kendi sesleri (horlama, ortam döngüsü, dalga, akvaryum, saat tik-takı) bu kapanana dek
        /// başlamaz (her biri ilk tetiğinde buna bakar, açıksa kısa aralıkla yeniden dener); izleyici de örtü açıkken ölçmez (O2).
        public static bool Acik { get; private set; }
        static YuklemeEkrani ornek;

        CanvasGroup grup; RectTransform kart, serit, simgeKutu; TMP_Text seviyeYazi, bolumYazi, cumleYazi; Image simge; Kece seritKece;
        // özel seviye süsü (2026-12-28): Bölümler ekranındaki düğümle aynı işaret — Bonus = altın şerit, çapraz kurdele, tepede fiyonk;
        // Ters Gün = yeşil şerit, tepede kalp rozeti
        RectTransform bonusSus, tersSus;
        readonly RectTransform[] noktalar = new RectTransform[3];
        Sequence acilis; int istek;
        // en az okuma süresi + dokununca geç (mobil test 2, 2026-12-21: iPhone'da bölüm hızlı kurulunca ipucu ~0,7 sn'de kayboluyordu)
        TMP_Text dokunYazi; float acilisZamani, okumaSuresi; Action bekleyen; Tween bekleTw; bool dokunulabilir;

        const string KCumle = "yukleme.sira";
        const int CumleSayisi = 8;

        /// Sıradaki cümle (her girişte bir sonraki; oturumlar arası sürer).
        static string Cumle(int i) => i switch
        {
            0 => Dil.T("yukleme.c1", "Ev çok sessiz. Bu hiç iyiye işaret değil…"),
            1 => Dil.T("yukleme.c2", "Kamerayı çevirmek için boş bir yeri sürükle."),
            2 => Dil.T("yukleme.c3", "İki parmakla yakınlaştırabilirsin."),
            3 => Dil.T("yukleme.c4", "Hiçbir şey kırılmazsa Temiz ev yıldızı senin."),
            4 => Dil.T("yukleme.c5", "İpucu kullanmadan ilk kez bitirdiğin seviye +1 ipucu verir."),
            5 => Dil.T("yukleme.c6", "Kedi her şeyi gördü. Ama kimseye söylemeyecek."),
            6 => Dil.T("yukleme.c7", "Eşyaları sürükleyip çocuğun planını boz!"),
            _ => Dil.T("yukleme.c8", "Anne gelmeden her şey yerli yerinde olmalı!"),
        };

        /// Örtüyü açar; ekran tamamen kapanınca ortuldu() çağrılır (bölüm o an arkada kurulabilir).
        public static void Ac(RectTransform arkaPlan, int seviye, string bolumAdi, Color renk, Sprite gorevSimge, Action ortuldu, BolumOzel ozel = BolumOzel.Normal)
        {
            if (ornek == null) Kur(arkaPlan);
            ornek.Goster(seviye, bolumAdi, renk, gorevSimge, ortuldu, ozel);
        }

        /// Bölüm hazır: ipucu cümlesi en az okunma süresi (metin uzunluğuna göre 2,5–4 sn, açılıştan sayılır) görünür kalır, sonra
        /// devam(). Oyuncu ekrana dokunursa beklemeden geçer ("Başlamak için dokun" yazısı belirir). Örtü açık değilse hemen devam().
        public static void Bekle(float enAz, Action devam)
        {
            if (ornek == null || !Acik) { devam?.Invoke(); return; }
            ornek.BekleKur(enAz, devam);
        }

        void BekleKur(float enAz, Action devam)
        {
            bekleTw.Stop();
            bekleyen = devam; dokunulabilir = true;
            float kalan = Mathf.Max(0.05f, Mathf.Max(enAz, okumaSuresi) - (Time.unscaledTime - acilisZamani));
            int no = istek;
            bekleTw = Tween.Delay(this, kalan, t => { if (t.istek == no) t.Gec(); }, useUnscaledTime: true);
            if (kalan > 0.6f && dokunYazi != null)
            {
                Tween.StopAll(dokunYazi); dokunYazi.gameObject.SetActive(true);
                dokunYazi.alpha = 0f; Tween.Alpha(dokunYazi, 0.75f, 0.3f, useUnscaledTime: true);
            }
        }

        void Gec()
        {
            if (!dokunulabilir) return;
            dokunulabilir = false; bekleTw.Stop();
            var d = bekleyen; bekleyen = null;
            d?.Invoke();
        }

        /// Ekrana dokunuş (zemin dokunuşları tutar): bölüm hazırsa beklemeden geçer.
        sealed class Dokunus : MonoBehaviour, UnityEngine.EventSystems.IPointerClickHandler
        {
            public void OnPointerClick(UnityEngine.EventSystems.PointerEventData e) { if (ornek != null) ornek.Gec(); }
        }

        /// Ölçü: okunma süresi = 1,6 sn + harf başına 0,04 sn, 2,5–4 sn.
        static float OkumaSuresi(string m) => Mathf.Clamp(1.6f + (m != null ? m.Length : 0) * 0.04f, 2.5f, 4f);

        /// Örtüyü kaldırır (kart küçülüp ekran solar); bitince bitti().
        public static void Kapat(Action bitti = null)
        {
            if (ornek == null || !Acik) { bitti?.Invoke(); return; }
            ornek.Gizle(bitti);
        }

        static void Kur(RectTransform arkaPlan)
        {
            var ay = ArayuzAyarlari.Ornek;
            var g = new GameObject("YuklemeEkrani", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(g);
            var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 450; // arayüzün (10), kamera süslerinin (5) ve mekanik katmanın (400: kartpostal, teklif kartı) üstünde
            c.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            var o = g.GetComponent<CanvasScaler>(); o.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            o.referenceResolution = new Vector2(1080, 1920); o.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight; o.matchWidthOrHeight = 0f;
            var y = g.AddComponent<YuklemeEkrani>(); ornek = y;
            y.grup = g.AddComponent<CanvasGroup>(); y.grup.alpha = 0f;
            var kok = (RectTransform)g.transform;

            // menünün duvar kâğıdı (krem + puantiye); yoksa düz krem. Dokunuşları tutar.
            RectTransform zemin;
            if (arkaPlan != null)
            {
                zemin = Instantiate(arkaPlan, kok); zemin.name = "Zemin"; zemin.gameObject.SetActive(true);
                foreach (var cv in zemin.GetComponentsInChildren<Canvas>(true)) if (cv.transform != zemin) Destroy(cv);
            }
            else
            {
                zemin = Bos("Zemin", kok);
                var im = zemin.gameObject.AddComponent<Image>(); im.color = ay != null ? ay.krem : new Color(0.98f, 0.95f, 0.89f);
            }
            zemin.anchorMin = Vector2.zero; zemin.anchorMax = Vector2.one; zemin.offsetMin = zemin.offsetMax = Vector2.zero;
            var zi = zemin.GetComponent<Image>(); if (zi != null) zi.raycastTarget = true;
            if (zi == null) { zi = zemin.gameObject.AddComponent<Image>(); zi.color = Color.clear; zi.raycastTarget = true; }
            g.AddComponent<Dokunus>(); // kökte: karttan ve zeminden gelen dokunuşlar buraya kabarır

            Color krem = ay != null ? ay.krem : Mekanik.KeceKrem, kahve = ay != null ? ay.yaziKahve : Mekanik.KeceKahve;
            // kart: krem keçe (bitiş/kaza panosuyla aynı dikiş rengi)
            y.kart = Mekanik.Kece("Kart", kok, new Vector2(840, 780), krem, 70);
            y.kart.anchorMin = y.kart.anchorMax = new Vector2(0.5f, 0.5f); y.kart.anchoredPosition = new Vector2(0, 40);
            var dk = y.kart.Find("Dikis")?.GetComponent<Image>(); if (dk != null) dk.color = new Color(0.67f, 0.47f, 0.35f, 0.6f);
            // şerit: bölüm grubunun renginde, kartın üst kenarında "Seviye N"
            y.serit = Mekanik.Kece("Serit", y.kart, new Vector2(680, 160), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, 80);
            y.serit.anchorMin = y.serit.anchorMax = new Vector2(0.5f, 0.5f); y.serit.anchoredPosition = new Vector2(0, 390);
            y.seritKece = y.serit.GetComponent<Kece>();
            SusKur(y);
            y.seviyeYazi = Yazi(y.serit, "Seviye", new Vector2(600, 130), new Vector2(0, 4), 96, 50, Color.white, true, false);
            // bölüm adı: iki satıra kadar (uzun dillerde küçülür, karttan taşmaz)
            y.bolumYazi = Yazi(y.kart, "Bolum", new Vector2(740, 150), new Vector2(0, 225), 64, 32, kahve, true, true);
            // görev simgesi: hardal keçe yuvarlak
            y.simgeKutu = Mekanik.Kece("SimgeKutu", y.kart, new Vector2(170, 170), ay != null ? ay.hardal : Mekanik.KeceSari, 85, false);
            y.simgeKutu.anchorMin = y.simgeKutu.anchorMax = new Vector2(0.5f, 0.5f); y.simgeKutu.anchoredPosition = new Vector2(0, 50);
            y.simge = new GameObject("Simge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
            y.simge.transform.SetParent(y.simgeKutu, false); y.simge.rectTransform.sizeDelta = new Vector2(100, 100);
            y.simge.preserveAspect = true; y.simge.raycastTarget = false; y.simge.color = Color.white;
            // zıplayan keçe noktalar (yükleniyor)
            for (int i = 0; i < 3; i++)
            {
                var n = Mekanik.Kece("Nokta" + i, y.kart, new Vector2(30, 30), i == 1 ? (ay != null ? ay.camgobegi : Mekanik.KeceYesil) : (ay != null ? ay.tepsi : Mekanik.KeceKahve), 15, false, false);
                n.anchorMin = n.anchorMax = new Vector2(0.5f, 0.5f); n.anchoredPosition = new Vector2((i - 1) * 54f, -85f);
                y.noktalar[i] = n;
            }
            // ipucu / şakacı cümle: kartın alt bölmesinde, en çok üç satır
            y.cumleYazi = Yazi(y.kart, "Cumle", new Vector2(720, 190), new Vector2(0, -240), 46, 28, new Color(kahve.r, kahve.g, kahve.b, 0.85f), false, true);
            // "Başlamak için dokun": bölüm hazır olunca kartın altında belirir
            y.dokunYazi = Yazi(kok, "Dokun", new Vector2(760, 90), new Vector2(0, -470), 44, 26, kahve, true, false);
            y.dokunYazi.gameObject.SetActive(false);
            g.SetActive(false);
        }

        /// Harita düğümündeki özel seviye renkleri (SahneKurucu.Harita ile aynı).
        static readonly Color BonusRenk = new(0.91f, 0.68f, 0.24f), TersRenk = new(0.36f, 0.62f, 0.40f), KurdeleRenk = new(0.80f, 0.30f, 0.24f);

        static void SusKur(YuklemeEkrani y)
        {
            var ay = ArayuzAyarlari.Ornek;
            // Bonus: şeridi saran iki dikey kurdele (yazının iki yanında) + üst kenarda fiyonk
            y.bonusSus = Bos("BonusSus", y.serit); y.bonusSus.anchorMin = Vector2.zero; y.bonusSus.anchorMax = Vector2.one; y.bonusSus.offsetMin = y.bonusSus.offsetMax = Vector2.zero;
            foreach (float x in new[] { -255f, 255f })
            {
                var k = Mekanik.Kece("Kurdele", y.bonusSus, new Vector2(44, 160), KurdeleRenk, 8, false, false);
                k.anchorMin = k.anchorMax = new Vector2(0.5f, 0.5f); k.anchoredPosition = new Vector2(x, 0);
            }
            if (ay != null && ay.fiyonk != null)
            {
                var f = new GameObject("Fiyonk", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
                f.transform.SetParent(y.bonusSus, false); f.sprite = ay.fiyonk; f.color = KurdeleRenk; f.preserveAspect = true; f.raycastTarget = false;
                var r = f.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 1f); r.sizeDelta = new Vector2(150, 150); r.anchoredPosition = new Vector2(0, 8);
            }
            y.bonusSus.gameObject.SetActive(false);
            // Ters Gün: üst kenarda pembe yuvarlak rozet, içinde beyaz kalp
            y.tersSus = Mekanik.Kece("KalpRozet", y.serit, new Vector2(96, 96), new Color(0.86f, 0.42f, 0.46f), 48, true, true);
            y.tersSus.anchorMin = y.tersSus.anchorMax = new Vector2(0.5f, 1f); y.tersSus.anchoredPosition = new Vector2(0, 6);
            if (ay != null && ay.kalp != null)
            {
                var h = new GameObject("Kalp", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)).GetComponent<Image>();
                h.transform.SetParent(y.tersSus, false); h.sprite = ay.kalp; h.color = Color.white; h.preserveAspect = true; h.raycastTarget = false;
                h.rectTransform.sizeDelta = new Vector2(56, 56);
            }
            y.tersSus.gameObject.SetActive(false);
        }

        static RectTransform Bos(string ad, Transform ust)
        {
            var r = new GameObject(ad, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(ust, false); return r;
        }

        static TMP_Text Yazi(Transform ust, string ad, Vector2 kutu, Vector2 yer, float boy, float enAz, Color renk, bool kalin, bool satir)
        {
            var t = new GameObject(ad, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI)).GetComponent<TextMeshProUGUI>();
            var r = t.rectTransform; r.SetParent(ust, false); r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = kutu; r.anchoredPosition = yer;
            var ay = ArayuzAyarlari.Ornek;
            if (ay != null) t.font = kalin ? ay.baslikYazi : ay.govdeYazi;
            t.color = renk; t.alignment = TextAlignmentOptions.Center; t.raycastTarget = false; t.margin = Vector4.zero;
            t.enableAutoSizing = true; t.fontSizeMax = boy; t.fontSizeMin = enAz; t.fontSize = boy;
            t.textWrappingMode = satir ? TextWrappingModes.Normal : TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Ellipsis;
            if (satir) t.lineSpacing = -12f;
            return t;
        }

        void Goster(int seviye, string bolumAdi, Color renk, Sprite gorevSimge, Action ortuldu, BolumOzel ozel)
        {
            int no = ++istek;
            Acik = true;
            gameObject.SetActive(true); transform.SetAsLastSibling();
            // gölgelendirici ısıtma örtü altında (performans paketi 2); bölüm paketi örtü kapandıktan sonra yüklendiği için
            // liste boş görünse de örtü açık kaldıkça bakılır (paket kopyaları, A3 9)
            if (isit == null) isit = StartCoroutine(Isit());
            seviyeYazi.text = Dil.F("oyun.seviye", "Seviye {0}", seviye);
            bolumYazi.text = bolumAdi ?? "";
            bolumYazi.gameObject.SetActive(!string.IsNullOrEmpty(bolumAdi));
            if (ozel == BolumOzel.Bonus) renk = BonusRenk; else if (ozel == BolumOzel.TersGun) renk = TersRenk;
            if (seritKece != null && renk.a > 0f) seritKece.RenkAyarla(new Color(renk.r, renk.g, renk.b, 1f));
            if (bonusSus != null) bonusSus.gameObject.SetActive(ozel == BolumOzel.Bonus);
            if (tersSus != null) tersSus.gameObject.SetActive(ozel == BolumOzel.TersGun);
            simge.sprite = gorevSimge; simgeKutu.gameObject.SetActive(gorevSimge != null);
            int sira = PlayerPrefs.GetInt(KCumle, UnityEngine.Random.Range(0, CumleSayisi));
            cumleYazi.text = Cumle(((sira % CumleSayisi) + CumleSayisi) % CumleSayisi);
            okumaSuresi = OkumaSuresi(cumleYazi.text); acilisZamani = Time.unscaledTime;
            bekleTw.Stop(); bekleyen = null; dokunulabilir = false;
            if (dokunYazi != null) { Tween.StopAll(dokunYazi); dokunYazi.text = Dil.T("yukleme.dokun", "Başlamak için dokun"); dokunYazi.gameObject.SetActive(false); }
            PlayerPrefs.SetInt(KCumle, sira + 1);

            acilis.Stop(); Tween.StopAll(kart); Tween.StopAll(grup); Tween.StopAll(simgeKutu);
            bool az = Ayarlar.EfektAzalt;
            float bas = grup.alpha; // zaten açıksa (art arda giriş) baştan sönmez
            var egim = new Vector3(0, 0, az || bas > 0.5f ? 0f : -2.5f); // eksi açıyla (357,5 değil): ara değer tam tur dönmesin
            kart.localScale = Vector3.one * (bas > 0.5f ? 1f : 0.86f); kart.localEulerAngles = egim;
            simgeKutu.localScale = Vector3.zero;
            acilis = Sequence.Create(useUnscaledTime: true)
                .Group(Tween.Alpha(grup, bas, 1f, 0.22f, Ease.OutQuad))
                .Group(Tween.Scale(kart, Vector3.one, 0.38f, Ease.OutBack))
                .Group(Tween.LocalEulerAngles(kart, egim, Vector3.zero, 0.4f, Ease.OutCubic))
                .Insert(0.18f, Tween.Scale(simgeKutu, Vector3.one, 0.35f, Ease.OutBack));
            // örtü tam kapanınca (saydamlık 1) bölüm kurulabilir; kartın oturması sürerken kurulum başlar
            Tween.Delay(this, 0.24f, t => { if (t.istek == no && Acik) ortuldu?.Invoke(); }, useUnscaledTime: true);
            for (int i = 0; i < noktalar.Length; i++)
            {
                var n = noktalar[i]; Tween.StopAll(n); n.localScale = Vector3.one * 0.8f;
                Tween.Scale(n, Vector3.one * 1.3f, 0.36f, Ease.InOutSine, -1, CycleMode.Yoyo, startDelay: i * 0.12f, useUnscaledTime: true);
            }
            Ses.Cal(Ses.Tur.Kapak, 0.25f, 1.25f); // keçe kart yumuşakça kapanır
        }

        Coroutine isit;
        System.Collections.IEnumerator Isit()
        {
            // D4 (2026-12-22): örtü tam kapanmadan (solma 0,22 sn, ortuldu 0,24 sn) ısıtma başlamaz: uzun derleme karesi yarı saydam
            // örtüyü ve zıplayan noktaları dondurmasın. Karede ne kadar ısıtılacağını ShaderIsitma kademeye ve süre bütçesine göre seçer.
            yield return null; // Goster açılış zamanını bu eşyordam başladıktan sonra yazar
            while (Acik && Time.unscaledTime - acilisZamani < 0.26f) yield return null;
            while (Acik) { if (!ShaderIsitma.Bitti) ShaderIsitma.Adim(); yield return null; }
            isit = null;
        }

        void OnDisable() { isit = null; } // nesne kapanınca eşyordam da durur

        void Gizle(Action bitti)
        {
            int no = ++istek;
            acilis.Stop(); Tween.StopAll(kart); Tween.StopAll(grup);
            Acik = false; bekleTw.Stop(); bekleyen = null; dokunulabilir = false;
            if (dokunYazi != null && dokunYazi.gameObject.activeSelf) { Tween.StopAll(dokunYazi); Tween.Alpha(dokunYazi, 0f, 0.15f, useUnscaledTime: true); }
            Tween.Scale(kart, Vector3.one * 0.92f, 0.26f, Ease.InCubic, useUnscaledTime: true);
            Tween.Alpha(grup, 0f, 0.26f, Ease.InQuad, useUnscaledTime: true).OnComplete(this, t =>
            {
                if (t.istek != no) return; // bu arada yeniden açıldı
                foreach (var n in t.noktalar) Tween.StopAll(n);
                t.gameObject.SetActive(false);
            });
            Tween.Delay(this, 0.12f, _ => bitti?.Invoke(), useUnscaledTime: true); // oda örtünün arkasından belirirken giriş başlar
        }
    }
}
