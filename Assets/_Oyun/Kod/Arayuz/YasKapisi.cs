using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Tarafsız yaş kapısı (2026-12-16, öneriler kararı: karma kitle). İlk açılışta, reklamlar başlamadan bir kez doğum yılı sorulur.
    /// A3 (2026-12-22, ilk oturum + yayın uyumluluğu): çark yerine iki adım: önce on yıl kutuları (1920–1929 … 2020–bu yıl),
    /// sonra o on yılın yılları. Tarafsız: hiçbir kutu ön seçili gelmez, hepsi aynı görünür, sıra eskiden yeniye; yaş sınırını
    /// belli eden aralık (13 altı / 18+) yok; yıl seçilmeden TAMAM kapalı. 30 yaşındaki oyuncu iki dokunuşla geçer.
    /// 13 yaş altı → reklamlar çocuğa uygun ve kişiselleştirilmemiş (Reklam.Kur), izin formu ve izleme penceresi yok.
    /// H5 (yayın uyumluluk): yalnız yıl sorulduğundan sınır korumacı: yıl farkı 13 olan da (henüz 12 olabilir) çocuk sayılır.
    /// Yaşın kendisi hiçbir yere gönderilmez; yalnız cihazda "çocuk mu" bayrağı ve yıl tutulur.
    /// A3d (2026-12-22, ABD eyalet yasaları): önce mağaza yaş sinyali sorulur (YasSinyali: Play Age Signals / Apple Declared Age
    /// Range; eklenti yoksa hemen "bilinmiyor"). Sinyal kesin bir aralık verirse kapı hiç açılmaz; verilmezse kapı sorulur.
    /// Birleşim korumacı: kapı ya da sinyal 13 altı derse çocuk. Firebase de ancak bundan sonra başlar (Analiz.Baslat).
    /// </summary>
    public class YasKapisi : MonoBehaviour
    {
        const string KYil = "yas.yil";
        const int SinirYas = 13, EnEski = 1920;

        /// Yaş biliniyor mu (kapı cevaplandı ya da mağaza yaş sinyali kesin bir aralık verdi)?
        public static bool Soruldu => PlayerPrefs.HasKey(KYil) || YasSinyali.Son != YasSinyali.Durum.Bilinmiyor;
        /// 13 yaş altı mı? (bilinmiyorsa false: reklam ve analitik zaten yaş bilinmeden başlamaz). Yıl farkı 13 de çocuk (H5).
        /// Kapı ya da mağaza sinyali 13 altı derse çocuk (küçük yaş kazanır).
        public static bool Cocuk => Soruldu && ((PlayerPrefs.HasKey(KYil) && DateTime.Now.Year - PlayerPrefs.GetInt(KYil) <= SinirYas)
                                               || YasSinyali.Son == YasSinyali.Durum.Cocuk);

        /// Yaş bilinmiyorsa önce mağaza sinyali, o da yoksa kapı; bilinince Firebase başlar ve 'sonra'. Yaş zaten biliniyorsa
        /// beklemeden 'sonra' (sinyal arkada yenilenir; değişirse bir sonraki açılışta reklam ayarına da yansır, ekranlar hemen).
        public static void Sor(Action sonra)
        {
            if (Soruldu)
            {
                Analiz.Baslat();
                sonra?.Invoke();
                if (YasSinyali.Var) YasSinyali.Iste(null);
                return;
            }
            YasSinyali.Iste(d =>
            {
                if (Soruldu) // sinyal kesin: kapı yok
                {
                    Analiz.Baslat();
                    Analiz.YasKapisi(Cocuk, "sinyal");
                    sonra?.Invoke();
                    return;
                }
                var g = new GameObject("YasKapisi", typeof(RectTransform));
                g.transform.SetParent(Mekanik.Katman, false);
                var k = g.AddComponent<YasKapisi>(); k.sonra = sonra; k.Kur();
            });
        }

        Action sonra; int yil = -1, onyil = -1; bool bitti; RectTransform tamam, kart, izgara; CanvasGroup grup;
        static readonly Color KutuRenk = new(1f, 0.98f, 0.94f);

        void Kur()
        {
            var r = (RectTransform)transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            grup = gameObject.AddComponent<CanvasGroup>(); grup.alpha = 0f;
            var zemin = gameObject.AddComponent<Image>(); zemin.color = new Color(0.10f, 0.07f, 0.05f, 0.82f); // dokunuşları tutar

            kart = Mekanik.Kece("Kart", transform, new Vector2(880, 1080), Mekanik.KeceKrem, 56);
            Mekanik.Yazi("Baslik", kart, new Vector2(780, 110), new Vector2(0, 430), 64, Mekanik.KeceKahve, Dil.T("yas.baslik", "Doğum yılın?"));
            Mekanik.Yazi("Bilgi", kart, new Vector2(760, 110), new Vector2(0, 335), 34, Mekanik.KeceKahve * 0.85f,
                Dil.T("yas.bilgi", "Oyun deneyimini yaşına göre ayarlamak için soruyoruz. Bilgin cihazında kalır."));

            tamam = Mekanik.Kece("Tamam", kart, new Vector2(420, 130), Mekanik.KeceYesil, 50);
            tamam.anchoredPosition = new Vector2(0, -420);
            var tg = tamam.GetComponent<Kece>(); if (tg.Govde != null) tg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", tamam, new Vector2(380, 110), Vector2.zero, 56, Color.white, Dil.T("yas.tamam", "TAMAM"));
            tamam.gameObject.AddComponent<Button>().onClick.AddListener(Onayla);

            OnyilGoster();
            TamamGoster();
            Tween.Alpha(grup, 1f, 0.25f, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(0.9f, 0.9f, 1f), Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
        }

        RectTransform YeniIzgara()
        {
            if (izgara != null) Destroy(izgara.gameObject);
            izgara = new GameObject("Izgara", typeof(RectTransform)).GetComponent<RectTransform>();
            izgara.SetParent(kart, false); izgara.sizeDelta = new Vector2(800, 560); izgara.anchoredPosition = new Vector2(0, -30);
            return izgara;
        }

        RectTransform Kutu(string ad, Vector2 boy, Vector2 yer, string metin, float punto, Color renk, Action tik, int sira)
        {
            var k = Mekanik.Kece(ad, izgara, boy, renk, 34);
            k.anchoredPosition = yer;
            var kg = k.GetComponent<Kece>(); if (kg.Govde != null) kg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", k, boy - new Vector2(24, 16), Vector2.zero, punto, Mekanik.KeceKahve, metin).textWrappingMode = TMPro.TextWrappingModes.NoWrap;
            var b = k.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() =>
            {
                if (bitti) return;
                Ses.Cal(Ses.Tur.Tik, 0.45f, 1.05f); Titresim.Cal(Titresim.Tur.Secim, 0.5f);
                Tween.PunchScale(k, Vector3.one * -0.08f, 0.2f, 4, useUnscaledTime: true);
                tik();
            });
            k.localScale = Vector3.zero;
            Tween.Scale(k, Vector3.one, 0.3f, Ease.OutBack, startDelay: 0.04f + sira * 0.025f, useUnscaledTime: true);
            return k;
        }

        /// 1. adım: on yıl kutuları (3 sütun). Hiçbiri seçili değil.
        void OnyilGoster()
        {
            onyil = -1; yil = -1; TamamGoster();
            YeniIzgara();
            int simdi = DateTime.Now.Year, son = simdi / 10 * 10, n = (son - EnEski) / 10 + 1;
            const int Sutun = 3; const float En = 240f, Boy = 104f, AraX = 22f, AraY = 22f;
            int satir = (n + Sutun - 1) / Sutun;
            float ust = (satir - 1) * (Boy + AraY) * 0.5f;
            for (int i = 0; i < n; i++)
            {
                int d = EnEski + i * 10, s = i / Sutun, c = i % Sutun;
                int adet = Mathf.Min(Sutun, n - s * Sutun); // son satır ortalanır
                float x = (c - (adet - 1) * 0.5f) * (En + AraX);
                Kutu("On" + d, new Vector2(En, Boy), new Vector2(x, ust - s * (Boy + AraY)), d + "–" + Mathf.Min(d + 9, simdi), 40, KutuRenk, () => YilGoster(d), i);
            }
        }

        /// 2. adım: seçilen on yılın yılları (5 sütun); üstte on yıl hapı (dokununca on yıllara döner).
        void YilGoster(int d)
        {
            onyil = d; yil = -1; TamamGoster();
            YeniIzgara();
            int simdi = DateTime.Now.Year, n = Mathf.Min(d + 9, simdi) - d + 1;
            Kutu("Geri", new Vector2(360, 96), new Vector2(0, 220), "‹  " + d + "–" + Mathf.Min(d + 9, simdi), 40, new Color(0.93f, 0.86f, 0.74f), OnyilGoster, 0);
            const int Sutun = 5; const float En = 140f, Boy = 120f, Ara = 20f;
            for (int i = 0; i < n; i++)
            {
                int y = d + i, s = i / Sutun, c = i % Sutun;
                int adet = Mathf.Min(Sutun, n - s * Sutun);
                float x = (c - (adet - 1) * 0.5f) * (En + Ara);
                RectTransform k = null;
                k = Kutu("Yil" + y, new Vector2(En, Boy), new Vector2(x, 60 - s * (Boy + Ara)), y.ToString(), 46, KutuRenk, () => YilSec(y, k), i + 1);
            }
        }

        void YilSec(int y, RectTransform k)
        {
            yil = y;
            foreach (Transform c in izgara)
            {
                if (!c.name.StartsWith("Yil")) continue;
                var kk = c.GetComponent<Kece>(); if (kk != null) kk.RenkAyarla(c == k ? Mekanik.KeceSari : KutuRenk);
            }
            TamamGoster();
        }

        void TamamGoster()
        {
            if (tamam == null) return;
            bool hazir = yil > 0;
            if (!tamam.TryGetComponent<CanvasGroup>(out var cg)) cg = tamam.gameObject.AddComponent<CanvasGroup>();
            bool once = cg.interactable;
            cg.alpha = hazir ? 1f : 0.45f; cg.interactable = cg.blocksRaycasts = hazir;
            if (hazir && !once) Tween.PunchScale(tamam, Vector3.one * 0.08f, 0.3f, 6, useUnscaledTime: true);
        }

        void Onayla()
        {
            if (bitti || yil <= 0) return;
            bitti = true;
            PlayerPrefs.SetInt(KYil, yil); PlayerPrefs.Save();
            Analiz.Baslat(); // A3d: Firebase ancak yaş bilinince
            Analiz.YasKapisi(Cocuk);
            Ses.Cal(Ses.Tur.Bas, 0.6f); Titresim.Cal(Titresim.Tur.Secim);
            Tween.Scale(kart, Vector3.one * 0.92f, 0.2f, Ease.InBack, useUnscaledTime: true);
            Tween.Alpha(grup, 0f, 0.25f, useUnscaledTime: true).OnComplete(this, k =>
            {
                var s = k.sonra; k.sonra = null;
                Destroy(k.gameObject);
                s?.Invoke();
            });
        }
    }
}
