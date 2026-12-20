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
            if (kalan <= 0f) Bitir(false);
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
