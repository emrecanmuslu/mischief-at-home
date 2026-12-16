using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// İkinci ev kamerası (2026-12-15, kullanıcı kararı: Seviye 19 ve 23): bölümde iki kamera varsa sağ üstte, kamera adının altında
    /// "KAM 2" düğmesi çıkar. Dokununca görüntü parazitle kesilir, kamera öbür tavan köşesine geçer ve adı değişir; tekrar dokununca
    /// ilk kameraya döner. Çocuk görünmeyen kameradaysa kadraj dışı oku (EvKamerasi) yönü gösterir. Düğme yalnız bölüm etkinken
    /// görünür (ana ekrandaki canlı pencerede, sonuç ekranında yok). Bölüm kökünün çocuğudur, bölümle birlikte silinir.
    /// </summary>
    public class KameraDegistirici : MonoBehaviour
    {
        BolumYoneticisi yon; BolumVerisi veri;
        readonly Vector3[] yer = new Vector3[2]; readonly string[] ad = new string[2];
        int etkin; RectTransform dugme; TMPro.TMP_Text yazi;

        public void Kur(BolumYoneticisi y, BolumVerisi v, Transform kok)
        {
            transform.SetParent(kok, false);
            yon = y; veri = v;
            yer[0] = v.kameraYeri; yer[1] = v.kamera2Yeri;
            ad[0] = y.evKamerasi.kameraAdi;
            ad[1] = v.kamera2Adi != null && !string.IsNullOrEmpty(v.kamera2Adi.turkce) ? v.kamera2Adi.ToString() : ad[0];
        }

        IEnumerator Start()
        {
            var w = new WaitForSecondsRealtime(0.25f);
            while (true)
            {
                bool goster = yon != null && yon.Aktif && Time.timeScale > 0f;
                if (goster && dugme == null) DugmeKur();
                if (dugme != null && dugme.gameObject.activeSelf != goster) dugme.gameObject.SetActive(goster);
                yield return w;
            }
        }

        void OnDestroy() { if (dugme != null) Destroy(dugme.gameObject); }

        void DugmeKur()
        {
            dugme = Mekanik.Kece("KameraDugmesi", Mekanik.Katman, new Vector2(230, 84), new Color(0.20f, 0.16f, 0.14f, 0.85f), 42);
            // sol alt, ipucu düğmesinin karşısı (telefon testi 2026-12-16: üstte görev yazısına biniyordu; hiçbir arayüzün üstüne binmez)
            dugme.anchorMin = dugme.anchorMax = new Vector2(0f, 0f); dugme.pivot = new Vector2(0f, 0f);
            dugme.anchoredPosition = new Vector2(36, 260);
            var k = dugme.GetComponent<Kece>(); if (k.Govde != null) k.Govde.raycastTarget = true;
            var nokta = Mekanik.Kece("Nokta", dugme, new Vector2(22, 22), new Color(0.95f, 0.30f, 0.25f), 11, false, false);
            nokta.anchoredPosition = new Vector2(-82, 0);
            yazi = Mekanik.Yazi("Yazi", dugme, new Vector2(160, 64), new Vector2(18, 0), 34, Color.white, "");
            yazi.enableAutoSizing = true; yazi.fontSizeMin = 20; yazi.fontSizeMax = 34;
            dugme.gameObject.AddComponent<Button>().onClick.AddListener(Gec);
            Yaz();
            dugme.localScale = Vector3.zero; Tween.Scale(dugme, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            // ilk kez: "öbür kamerayı da dene" diye iki kez hafifçe nabız atar
            Tween.PunchScale(dugme, Vector3.one * 0.15f, 0.5f, 4, startDelay: 1.2f, useUnscaledTime: true);
        }

        /// Düğmede gidilecek kameranın numarası yazar.
        void Yaz() { if (yazi != null) yazi.text = Dil.F("kam.gec", "KAM {0}", etkin == 0 ? 2 : 1); }

        public void Gec()
        {
            if (yon == null || !yon.Aktif || yon.evKamerasi == null) return;
            etkin = 1 - etkin;
            var ek = yon.evKamerasi;
            if (yon.kameraFiltresi != null) { yon.kameraFiltresi.Parazit(0.3f); yon.kameraFiltresi.AdAyarla(ad[etkin]); }
            ek.kameraAdi = ad[etkin];
            ek.transform.position = yer[etkin];
            var c = yon.cocuk != null ? yon.cocuk.transform.position + Vector3.up * 0.6f : yer[etkin] + Vector3.forward;
            if (etkin == 1) ek.Odakla(veri.kamera2Odak != Vector3.zero ? veri.kamera2Odak : c);
            else if (veri.kameraOdak != Vector3.zero) ek.Odakla(c, veri.kameraOdak);
            else ek.Odakla(c);
            Ses.Cal(Ses.Tur.Tik, 0.8f); Titresim.Cal(Titresim.Tur.Secim);
            if (dugme != null) Tween.PunchScale(dugme, Vector3.one * 0.12f, 0.25f, 6, useUnscaledTime: true);
            Yaz();
        }
    }
}
