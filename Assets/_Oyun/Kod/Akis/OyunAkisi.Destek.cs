using System;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// OyunAkisi parçası (2026-12-26, yayın hazırlığı): Ayarlar'da "Bize yaz" satırı. Gizlilik satırının kopyası, hemen altına;
    /// dokununca e-posta uygulaması destek adresine (Ayarlar.DestekAdresi) açılır; konuda oyun sürümü + cihaz/işletim sistemi,
    /// gövdede kısa selam ve aynı bilgiler (dil dahil) hazır gelir. 13 yaş altında önce ebeveyn kapısı (uygulama dışına çıkış).
    /// 12 satır olunca (Avrupa: Reklam izinleri + yetişkin: Bildirimler) pano bir satır boyu uzar (AyarPanoBoyu).
    public partial class OyunAkisi
    {
        [Tooltip("Ayarlar'daki 'Bize yaz' satırının simgesi (zarf); satır Gizlilik satırından kopyalanır")]
        public Sprite ayarDestekSimge;
        KeceDugme ayarDestekDugmesi;

        void DestekSatiriKur()
        {
            if (ayarGizlilikDugmesi == null || ayarDestekDugmesi != null || string.IsNullOrEmpty(Ayarlar.DestekAdresi)) return;
            var kaynak = ayarGizlilikDugmesi.transform as RectTransform;
            var g = Instantiate(ayarGizlilikDugmesi.gameObject, kaynak.parent);
            g.name = "DestekSatiri";
            var r = (RectTransform)g.transform;
            r.anchoredPosition = kaynak.anchoredPosition + new Vector2(0f, -1f); // sıralamada Gizlilik'in hemen altı (SatirlariDiz yeniden dizer)
            g.transform.SetSiblingIndex(kaynak.GetSiblingIndex() + 1);
            ayarDestekDugmesi = g.GetComponent<KeceDugme>();
            ayarDestekDugmesi.tiklandi.RemoveAllListeners(); // kopya gizlilik sayfasını açmasın
            if (ayarDestekSimge != null && g.transform.Find("Simge")?.GetComponent<UnityEngine.UI.Image>() is UnityEngine.UI.Image sim) sim.sprite = ayarDestekSimge;
            foreach (var d in g.GetComponentsInChildren<DilYazi>(true)) Destroy(d); // kopyanın sabit çevirisi yazımızı ezmesin
            ayarDestekDugmesi.tiklandi.AddListener(BizeYaz);
            DestekYazisi();
        }

        void DestekYazisi()
        {
            if (ayarDestekDugmesi == null) return;
            var y = ayarDestekDugmesi.transform.Find("Yazi")?.GetComponent<TMP_Text>();
            if (y != null) y.text = Dil.T("ayarlar.bizeYaz", "Bize yaz");
        }

        void BizeYaz()
        {
            if (YasKapisi.Cocuk) { EbeveynKapisi.Sor(tamam => { if (tamam) PostaAc(); }); return; }
            PostaAc();
        }

        /// mailto: konu ve gövde URL kodlanır (boşluk %20, satır sonu %0A); iOS Mail / Android e-posta seçicisi açılır.
        static void PostaAc()
        {
            string cihaz = SystemInfo.deviceModel, sistem = SystemInfo.operatingSystem;
            string konu = $"Mischief at Home {Application.version} ({cihaz}, {sistem})";
            string govde = Dil.T("ayarlar.bizeYazGovde", "Merhaba,") + "\n\n\n\n—\n"
                + $"Mischief at Home {Application.version}\n{cihaz}\n{sistem}\n{Dil.Kod}\n";
            Application.OpenURL("mailto:" + Ayarlar.DestekAdresi + "?subject=" + Uri.EscapeDataString(konu) + "&body=" + Uri.EscapeDataString(govde));
        }

        // ---------------- pano boyu ----------------
        Vector2 panoTabanBoy = new Vector2(-1f, -1f);
        readonly System.Collections.Generic.Dictionary<RectTransform, Vector2> panoTaban = new();

        /// Kurulum 11 satıra göre (bant 668 … -612, aralık 128). Fazla her satır için pano 128 uzar: üst şerit/kapat yukarı,
        /// sürüm yazıları aşağı yarım satır kayar; bant ortası aynı kalır. Kanvas 1080×1920'de 12 satırlık pano (1828) sığar.
        void AyarPanoBoyu(int satir)
        {
            if (ayarlarPaneli == null) return;
            if (panoTabanBoy.x < 0f)
            {
                panoTabanBoy = ayarlarPaneli.sizeDelta;
                foreach (Transform c in ayarlarPaneli)
                {
                    if (c.name.EndsWith("Satiri")) continue;
                    var rc = (RectTransform)c;
                    bool gerili = rc.anchorMin != rc.anchorMax;
                    if (c.name == "Golge" || c.name == "Govde" || c.name == "Dikis") { if (!gerili) panoTaban[rc] = rc.sizeDelta; }
                    else panoTaban[rc] = rc.anchoredPosition;
                }
            }
            float ek = Mathf.Max(0, satir - 11) * 128f;
            ayarlarPaneli.sizeDelta = panoTabanBoy + new Vector2(0f, ek);
            foreach (var kv in panoTaban)
            {
                var rc = kv.Key; if (rc == null) continue;
                if (rc.name == "Golge" || rc.name == "Govde" || rc.name == "Dikis") rc.sizeDelta = kv.Value + new Vector2(0f, ek);
                else rc.anchoredPosition = kv.Value + new Vector2(0f, kv.Value.y >= 0f ? ek / 2f : -ek / 2f);
            }
        }
    }
}
