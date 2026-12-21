using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Yıldız sayaçları ve dükkân durumları (mobil test 2026-12-21: "ana menüde üstteki yıldıza tıklayınca satın alma açılmalı").
    /// • Ana ekran, Bölümler (harita) ve Evim'deki yıldız sayacı aynı bakiyeyi (harcanabilir yıldız) gösterir ve dokununca aynı
    ///   yıldız dükkânını açar (dükkân panosunun yıldız kipi; köşedeki turuncu "+" düğme olduğunu söyler).
    /// • Paket fiyatları mağazanın yerel fiyat yazısıdır; teklif yüklenirken "…", alınamadıysa "—" ve altta bağlantı uyarısı.
    ///   Alım sürerken o satırda "…"; iptal dışında olmazsa panoda uyarı. Alım (ya da reklam) tamamlanınca pano kapanır, yıldızlar
    ///   ekranın ortasından görünen sayaca uçar, sayı adım adım artar.
    /// </summary>
    public partial class OyunAkisi
    {
        bool alimSuruyor; int dukkanAlim = -1;
        int yildizUcan, ucusNo;

        // ================= yıldız sayaçları =================
        /// Ana ekran ve Bölümler sayacı: harcanabilir yıldız (Evim'deki sayaçla aynı). Uçuş sürerken sayaç uçuşa bırakılır.
        void YildizSayaclariYaz()
        {
            if (yildiz > 0) Ev.Kazanilan = yildiz; // bölüm sonunda artan toplam bakiyeye hemen yansısın
            if (yildizUcan > 0) return;
            string s = Ev.Harcanabilir.ToString();
            if (yildizSayisi != null) yildizSayisi.text = s;
            if (harita != null && harita.toplamYildiz != null) harita.toplamYildiz.text = s;
        }

        /// Şu an ekranda görünen yıldız sayacı (Evim > Bölümler > ana ekran); bölüm içindeyse yok.
        TMP_Text GorunenYildizSayac
        {
            get
            {
                if (evEkran != null && evEkran.gameObject.activeInHierarchy && evYildizYazi != null) return evYildizYazi;
                if (harita != null && harita.gameObject.activeInHierarchy && harita.toplamYildiz != null) return harita.toplamYildiz;
                if (anaEkran != null && anaEkran.gameObject.activeInHierarchy && yildizSayisi != null) return yildizSayisi;
                return null;
            }
        }

        /// n yıldız (bakiyeye zaten eklendi) ekranın ortasından görünen sayaca uçar; her varışta sayı artar, sayaç zıplar.
        void YildizUcur(int n)
        {
            var sayac = GorunenYildizSayac;
            if (sayac == null || n <= 0 || sayac.canvas == null) { YildizSayaclariYaz(); EvYildizYaz(); return; }
            var kutu = (RectTransform)sayac.transform.parent;
            var kok = (RectTransform)sayac.canvas.transform;
            Image ornek = null;
            var yi = kutu.Find("Yildiz") ?? kutu.Find("Simge"); if (yi != null) ornek = yi.GetComponent<Image>(); // ana ekran/Bölümler: "Yildiz", Evim: "Simge"
            Sprite sp = ornek != null ? ornek.sprite : EvS != null ? EvS.yildiz : null;
            if (sp == null) { YildizSayaclariYaz(); EvYildizYaz(); return; }
            Color renk = ornek != null ? ornek.color : (AyEv != null ? AyEv.yildizSari : Mekanik.KeceSari);
            Vector3 hedef = ornek != null ? ornek.rectTransform.position : kutu.position;

            int son = Ev.Harcanabilir, bas = Mathf.Max(0, son - n), k = Mathf.Clamp(n, 1, 10), no = ++ucusNo, varan = 0;
            yildizUcan = k;
            sayac.text = bas.ToString();
            float olcek = kok.lossyScale.x;
            Vector3 orta = kok.TransformPoint(kok.rect.center);
            bool sade = Ayarlar.EfektAzalt;
            for (int i = 0; i < k; i++)
            {
                var go = new GameObject("UcanYildiz", typeof(RectTransform), typeof(Image));
                var rt = (RectTransform)go.transform; rt.SetParent(kok, false); rt.SetAsLastSibling();
                rt.sizeDelta = new Vector2(104f, 104f);
                var im = go.GetComponent<Image>(); im.sprite = sp; im.color = renk; im.preserveAspect = true; im.raycastTarget = false;
                float a = i * 2.39996f; // altın açı: yıldızlar ortada dağınık doğar
                Vector3 p0 = orta + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * (40f + 26f * i) * olcek;
                Vector3 ara = Vector3.Lerp(p0, hedef, 0.5f) + new Vector3((i % 2 == 0 ? 1f : -1f) * 160f, 120f, 0f) * olcek;
                rt.position = p0; rt.localScale = Vector3.zero;
                float gecik = i * 0.06f;
                Tween.Scale(rt, Vector3.one, 0.22f, Ease.OutBack, startDelay: gecik, useUnscaledTime: true);
                Tween.Custom(rt, 0f, 1f, sade ? 0.35f : 0.55f, (r, t) =>
                {
                    float u = 1f - t; r.position = u * u * p0 + 2f * u * t * ara + t * t * hedef; // ikinci derece eğri
                    r.localScale = Vector3.one * Mathf.Lerp(1f, 0.55f, t);
                }, Ease.InCubic, startDelay: gecik + 0.28f, useUnscaledTime: true)
                .OnComplete(rt, r =>
                {
                    Destroy(r.gameObject);
                    if (no != ucusNo) return;
                    varan++;
                    if (sayac != null) sayac.text = (bas + Mathf.RoundToInt(n * varan / (float)k)).ToString();
                    if (kutu != null) { Tween.StopAll(kutu); kutu.localScale = Vector3.one; Tween.PunchScale(kutu, Vector3.one * 0.14f, 0.25f, 6, useUnscaledTime: true); }
                    Ses.Cal(Ses.Tur.Yildiz, 0.35f, 1f + varan * 0.04f);
                    if (varan >= k) { yildizUcan = 0; YildizSayaclariYaz(); EvYildizYaz(); Titresim.Cal(Titresim.Tur.Secim); }
                });
            }
            // ekran uçuş sırasında kapanırsa (yıldızlar kökle birlikte yok olur) sayaçlar yine doğru sayıya döner
            Tween.Delay(this, k * 0.06f + 1.2f, t => { if (t.ucusNo == no && t.yildizUcan > 0) { t.yildizUcan = 0; t.YildizSayaclariYaz(); t.EvYildizYaz(); } }, useUnscaledTime: true);
        }

        // ================= dükkân durumları =================
        /// Panonun alt bilgi yazısı (kipine göre); mağazaya ulaşılamadıysa bağlantı uyarısı.
        void DukkanBilgiYaz()
        {
            var b = dukkanPano?.panel != null ? dukkanPano.panel.Find("Bilgi") : null;
            if (Magaza.TeklifDurumu == Magaza.Durum.Hata) { DilYaziAyarla(b, new Metin("magaza.baglantiYok", "Mağazaya bağlanılamadı. İnternetini kontrol et.")); return; }
            DilYaziAyarla(b, dukkanYildiz ? new Metin("dukkan.yildizBilgi", "Yıldızlarla Evim'e eşya ve oda şekli alırsın.")
                : new Metin("dukkan.bilgiIlk", "İpucu kullanmadan ilk kez bitirdiğin her seviye +1 ipucu verir."));
        }

        /// Panoda kısa uyarı (alt bilgi satırında; pano yıldız kipinde öbür katmanların üstünde olduğundan alttaki bildirim görünmez).
        void DukkanUyari(Metin m)
        {
            var b = dukkanPano?.panel != null ? dukkanPano.panel.Find("Bilgi") : null;
            if (b == null) { Bildir(m.ToString()); return; }
            DilYaziAyarla(b, m);
            Tween.StopAll(b); b.localScale = Vector3.one;
            Tween.PunchScale(b, Vector3.one * 0.08f, 0.35f, 6, useUnscaledTime: true);
        }

        /// Paket fiyatları: mağazanın yerel fiyat yazısı; alım sürerken ya da teklif yüklenirken "…", yoksa "—".
        void DukkanFiyatYaz()
        {
            if (dukkanFiyat == null) return;
            var d = Magaza.TeklifDurumu;
            for (int i = 0; i < dukkanFiyat.Length && i < DukkanUrun.Length; i++)
            {
                if (dukkanFiyat[i] == null) continue;
                string f = Magaza.UrunFiyati(DukkanPaketi(i));
                dukkanFiyat[i].text = dukkanAlim == i || (string.IsNullOrEmpty(f) && d == Magaza.Durum.Yukleniyor) ? "…" : string.IsNullOrEmpty(f) ? "—" : f;
            }
        }

        /// Mağaza durumu/fiyatlar değişti: dükkân açıksa fiyatlar ve bilgi satırı yenilenir.
        void DukkanMagazaDegisti()
        {
            if (!this || dukkanPano?.ekran == null || !dukkanPano.Acik) return;
            DukkanFiyatYaz(); DukkanBilgiYaz();
        }
    }
}
