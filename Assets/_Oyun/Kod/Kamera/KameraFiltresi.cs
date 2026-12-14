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
            Ayarlar.Degisti += AyarUygula; AyarUygula();
        }

        void OnDisable() { Ayarlar.Degisti -= AyarUygula; if (kayitNoktasi != null) Tween.StopAll(kayitNoktasi); }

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

        RectTransform anneRozet; TMP_Text anneYazi;

        /// Anne geliyor sayacı (sistem 8, 2026-12-14): kamera rozetinin altında ikinci keçe rozet. saniye &lt; 0: gizle; 0: "Anne geldi!".
        /// Rozet ilk kullanımda kamera rozetinden kopyalanır; saniyede bir güncellenir (her kare değil).
        public void AnneSayaci(int saniye)
        {
            if (saniye < 0) { if (anneRozet != null) anneRozet.gameObject.SetActive(false); return; }
            if (anneRozet == null)
            {
                if (kameraAdi == null || !(kameraAdi.transform.parent is RectTransform kaynak)) return;
                anneRozet = Instantiate(kaynak, kaynak.parent);
                anneRozet.name = "AnneRozeti";
                // sol alt köşe (kamera adının aynası): üstteki plan kartı ve bildirimler onu örtmez
                anneRozet.anchorMin = anneRozet.anchorMax = new Vector2(1f - kaynak.anchorMin.x, 1f - kaynak.anchorMin.y);
                anneRozet.pivot = new Vector2(1f - kaynak.pivot.x, 1f - kaynak.pivot.y);
                anneRozet.anchoredPosition = -kaynak.anchoredPosition;
                anneYazi = anneRozet.GetComponentInChildren<TMP_Text>();
                if (anneYazi != null && anneYazi.TryGetComponent<DilYazi>(out var dy)) Destroy(dy); // metni sayaç yazar
            }
            AnneYeri();
            anneRozet.gameObject.SetActive(true);
            if (anneYazi != null)
            {
                anneYazi.text = saniye == 0 ? Dil.T("anne.geldi", "Anne geldi!") : Dil.F("anne.sayac", "Anne geliyor: {0}", saniye);
                anneYazi.color = saniye <= 5 ? new Color(1f, 0.52f, 0.42f) : kameraAdi.color; // koyu yarı saydam hap üstünde okunur açık kiremit
            }
            if (saniye <= 5) { Tween.StopAll(anneRozet); anneRozet.localScale = Vector3.one; Tween.PunchScale(anneRozet, Vector3.one * 0.12f, 0.35f, 5, useUnscaledTime: true); }
        }

        RectTransform geceRozet; Graphic sicakTon; Color sicakRenk; bool sicakKayitli;

        /// Gece görüşü göstergesi (2026-12-14): sol altta ay simgeli "Gece görüşü" rozeti; sıcak ton serin griye döner.
        /// Rozet ilk kullanımda kamera rozetinden kopyalanır (anne sayacıyla aynı yol).
        public void GeceModu(bool acik)
        {
            if (!sicakKayitli)
            {
                sicakKayitli = true;
                var t = transform.parent != null ? transform.parent.Find("SicakTon") : null;
                if (t != null && t.TryGetComponent(out sicakTon)) sicakRenk = sicakTon.color;
            }
            if (sicakTon != null)
            {
                Tween.StopAll(sicakTon);
                var hedef = acik ? new Color(0.80f, 0.86f, 0.92f, 0.05f) : sicakRenk;
                if (sicakTon.color != hedef) Tween.Color(sicakTon, hedef, 0.4f, useUnscaledTime: true);
            }
            if (!acik) { if (geceRozet != null) geceRozet.gameObject.SetActive(false); AnneYeri(); return; }
            if (geceRozet == null)
            {
                if (kameraAdi == null || !(kameraAdi.transform.parent is RectTransform kaynak)) return;
                geceRozet = Instantiate(kaynak, kaynak.parent);
                geceRozet.name = "GeceRozeti";
                geceRozet.anchorMin = geceRozet.anchorMax = new Vector2(1f - kaynak.anchorMin.x, 1f - kaynak.anchorMin.y);
                geceRozet.pivot = new Vector2(1f - kaynak.pivot.x, 1f - kaynak.pivot.y);
                geceRozet.anchoredPosition = -kaynak.anchoredPosition;
                geceRozet.sizeDelta = new Vector2(kaynak.sizeDelta.x * 0.92f, kaynak.sizeDelta.y);
                if (geceRozet.TryGetComponent<Kece>(out var kece)) { kece.renk = new Color(0.16f, 0.18f, 0.22f, 0.6f); kece.Kur(); } // yarı saydam serin gri hap (IR)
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
                    s.color = new Color(0.92f, 0.94f, 0.97f);
                    var sr = s.rectTransform; sr.anchorMin = sr.anchorMax = new Vector2(0f, 0.5f); sr.pivot = new Vector2(0f, 0.5f);
                    sr.anchoredPosition = new Vector2(18f, 0f); sr.sizeDelta = new Vector2(40f, 40f);
                }
            }
            var gy = geceRozet.GetComponentInChildren<TMP_Text>();
            if (gy != null) gy.text = Dil.T("kamera.geceGorusu", "Gece görüşü");
            geceRozet.gameObject.SetActive(true);
            Tween.StopAll(geceRozet); geceRozet.localScale = Vector3.one * 0.85f;
            Tween.Scale(geceRozet, 1f, 0.3f, Ease.OutBack, useUnscaledTime: true);
            AnneYeri();
        }

        /// Gece rozeti açıkken anne sayacı onun üstüne çıkar (üst üste binmesin).
        void AnneYeri()
        {
            if (anneRozet == null || !(kameraAdi != null && kameraAdi.transform.parent is RectTransform kaynak)) return;
            bool gece = geceRozet != null && geceRozet.gameObject.activeSelf;
            anneRozet.anchoredPosition = -kaynak.anchoredPosition + (gece ? new Vector2(0f, kaynak.sizeDelta.y + 14f) : Vector2.zero);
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
