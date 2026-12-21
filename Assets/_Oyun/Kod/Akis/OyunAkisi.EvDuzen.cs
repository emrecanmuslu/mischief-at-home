using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası — Meta Ev Düzenle ekranı (tur 9 · A "Dikişli çekmece + üstten yüzen hap", duzenle.html; Aşama 5,
    /// taslağa birebir uyum 2026-12-21; ölçüler 360 px telefonda → 1080 birimde ×3):
    /// - Üst bar: kahve yuvarlak Geri (genel görünüme), ortada oda hapı (ad + 86 px mini çubuk + "N/12 eşya"), sağda yıldız + reklam.
    /// - Alt çekmece: ekran genişliğinde, alta yapışık, yalnız üst köşeleri yuvarlak dikişli krem keçe; tutacak (dokununca 1 sıradan
    ///   2–3 sıralı ızgaraya büyür); ortalı simgeli kumaş sekmeler Mobilya · Süs · Duvar · Zemin · Şekil (seçili turuncu). Kart
    ///   (100 px): krem kart, eşya resmi, tek satır ad, fiyat hapı (n★; alınmışsa "Odada" çamgöbeği / "Koy" mor; pahalıysa kiremit
    ///   yazı; çapa alınmadıysa "Kilitli"), alınabilir yeni eşyada turuncu nokta.
    /// - Eşya seçilince (ya da odadaki eşyaya dokununca) çekmece aşağı kayıp gizlenir, üstte "Ad · odada sürükle ve yerleştir" notu;
    ///   eşyanın hemen üstünde konuşma balonu gibi kuyruklu tek satır hap: ✕ kiremit · ↻ hardal · kutu mor (odadaysa) · ✓ Al N★
    ///   çamgöbeği (geçersiz yerde soluk kiremit). Bitince çekmece geri gelir.
    /// - Şekil sekmesi: Tip A (ücretsiz) / B 10★ / C 15★ / D 20★ kat planları; önce oda o şekilde gösterilir, altta Al/Vazgeç.
    /// - Kâğıt sekmesi (duvar desenleri, 2026-12-21): "Odanın rengi" + 12 desen (0–12★); kart desenin küçük resmi. Dokununca duvarlar
    ///   o desenle boyanır (oda yeniden kurulmaz), altta aynı Al/Vazgeç barı. Bir kez alınan desen bütün odalarda seçilebilir.
    /// - Oda bitince (bütün eşyalar alınınca): kutu açılışıyla +2 ipucu, sonra oda kartpostalı (fotoğraf, paylaş).
    public partial class OyunAkisi
    {
        EvDuzenle duzen; bool evDuzenModu, cekmeceBuyuk; int sekilDeneme = -1, sekilEski;
        RectTransform evDuzenKok, evCekmece, katalogIcerik, evHap, evSekilBar, evBaslikCubuk, evBaslikDolgu;
        TMP_Text evBaslikAlt, evHapAlYazi, evSekilAlYazi; Image evHapYildiz, evSekilYildiz; RectTransform evHapAl, evHapKutu; ScrollRect katalogKaydir;
        int evSekme; // 0–3: EvKategori (Mobilya, Süs, Duvar, Zemin), 4: Şekil, 5: Kâğıt (duvar deseni)
        const int SekmeSekil = 4, SekmeKagit = 5;
        string desenDeneme, desenEski; // Kâğıt sekmesinde denenen desen (null: deneme yok; "" = odanın rengi)
        bool Deneniyor => sekilDeneme >= 0 || desenDeneme != null;
        readonly List<(RectTransform kart, int tur)> evSekmeler = new();
        readonly List<Texture2D> evPlanDokulari = new();
        const float CekmeceKucuk = 580f, CekmeceBuyuk = 1100f, CekmeceAlt = 90f; // görünen yükseklikler; çekmece ekran altının CekmeceAlt kadar altına uzar (alt köşeler görünmez)
        const float CekmeceAcikY = -CekmeceAlt;
        float CekmeceGizliY => -(cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk) - CekmeceAlt - 80f;
        RectTransform evYerNot, evHapKuyruk; TMP_Text evYerNotYazi;
        readonly List<(Image simge, TMP_Text yazi)> evSekmeIcerik = new();

        // ===================================================== aç / kapat =====================================================
        /// Genel görünümden Düzenle'ye: aynı izometrik açıda kamera odaya yaklaşır, pano öğeleri kalkar, çekmece gelir.
        void EvDuzenleAc()
        {
            var o = OdakOda; if (o == null || !o.AcikOda || evDuzenModu) return;
            evDuzenModu = true; cekmeceBuyuk = false; sekilDeneme = -1; desenDeneme = null;
            Ses.Cal(Ses.Tur.Kapak, 0.5f, 1.1f);
            Gotur(evPano, () => { if (evPano != null && evDuzenModu) evPano.gameObject.SetActive(false); });
            evDuzenKok = Tam("Duzen", evEkran); evDuzenKok.SetSiblingIndex(evUst.GetSiblingIndex()); // üst barın altında
            CekmeceKur(); HapKur(); SekilBarKur(); YerNotKur();
            EvDuzenleBagla();
            EvBaslikModu(true); EvDuzenBaslikYaz();
            evCekmece.anchoredPosition = new Vector2(0f, CekmeceGizliY);
            Tween.UIAnchoredPositionY(evCekmece, CekmeceAcikY, 0.4f, Ease.OutBack, useUnscaledTime: true);
            EvCocukTasi();
        }

        void EvPanoyaDon()
        {
            if (!evDuzenModu) return;
            if (Deneniyor) SekilVazgec();
            if (duzen != null) { if (duzen.Oturum) duzen.Vazgec(); Destroy(duzen); duzen = null; }
            if (evDuzenKok != null) { Destroy(evDuzenKok.gameObject); evDuzenKok = null; }
            evCekmece = null; katalogIcerik = null; evHap = null; evSekilBar = null; evYerNot = null; evHapKuyruk = null;
            foreach (var t in evPlanDokulari) if (t != null) Destroy(t); evPlanDokulari.Clear();
            evDuzenModu = false;
            EvBaslikModu(false);
            evPano.gameObject.SetActive(true); Getir(evPano, 0.1f);
            EvPanoYaz();
        }

        /// Üst bar başlığı: genel görünümde küçük "Evim" hapı (taslak C: 18 px yazı), Düzenle'de oda hapı (taslak A: ad 16 px,
        /// 86×7 px mini çubuk, "N/12 eşya" 11 px). Hap yazıya göre genişler (taşmaz).
        void EvBaslikModu(bool oda)
        {
            if (evBaslikYazi == null) return;
            evBaslikCubuk.gameObject.SetActive(oda); evBaslikAlt.gameObject.SetActive(oda);
            evBaslikYazi.rectTransform.anchoredPosition = new Vector2(0f, oda ? 31f : 0f);
            evBaslikYazi.rectTransform.sizeDelta = new Vector2(420f, oda ? 54f : 64f);
            evBaslikYazi.fontSizeMax = oda ? 48 : 54; evBaslikYazi.fontSize = evBaslikYazi.fontSizeMax;
            if (!oda) evBaslikYazi.text = Dil.T("ev.baslik", "Evim");
            EvBaslikBoyut(oda);
        }

        void EvBaslikBoyut(bool oda)
        {
            if (evBaslik == null) return;
            float en = Mathf.Min(MetinEn(evBaslikYazi), 420f);
            if (oda) { en = Mathf.Max(en, Mathf.Min(MetinEn(evBaslikAlt), 300f)); }
            // üst barda Geri ile yıldız sayacı arasına sığar (en çok 380 / 420); uzun dilde yazı küçülür
            evBaslik.sizeDelta = oda ? new Vector2(Mathf.Clamp(en + 84f, 342f, 420f), 141f) : new Vector2(Mathf.Clamp(en + 96f, 200f, 380f), 108f);
            evBaslikYazi.rectTransform.sizeDelta = new Vector2(evBaslik.sizeDelta.x - (oda ? 60f : 72f), oda ? 54f : 64f);
            evBaslikAlt.rectTransform.sizeDelta = new Vector2(evBaslik.sizeDelta.x - 60f, 40f);
            evBaslik.anchoredPosition = new Vector2(0f, oda ? -100f : -118f);
            var k = evBaslik.GetComponent<Kece>(); if (k != null) { k.yaricap = oda ? 48f : 42f; k.Kur(); }
        }

        void EvDuzenBaslikYaz()
        {
            var o = OdakOda; if (o == null || evBaslikYazi == null || !evDuzenModu) return;
            int al = Ev.AlinanSayi(o.Oda), top = o.Oda.EsyaSayi;
            evBaslikYazi.text = o.Oda.Ad;
            EvCubukYaz(evBaslikDolgu, top > 0 ? al / (float)top : 0f);
            evBaslikAlt.text = Dil.F("ev.esyaSayi", "{0}/{1} eşya", al, top);
            EvBaslikBoyut(true);
        }

        /// Odaktaki açık odaya düzenleyici bağlanır.
        void EvDuzenleBagla()
        {
            if (duzen != null) { Destroy(duzen); duzen = null; }
            var o = OdakOda; if (o == null || !o.AcikOda) return;
            EvVarliklari.OdaHazirla(o.Oda); // katalogdan konacak eşyaların modelleri önden (Addressables, eşzamansız)
            duzen = o.gameObject.AddComponent<EvDuzenle>(); duzen.oda = o; duzen.kam = evKam;
            duzen.SatinAl = EvSatinAl;
            duzen.Secildi += OturumDegisti; duzen.Degisti += EvDuzenDegisti; duzen.Konuldu += EvCocukBak;
            KatalogYenile();
        }

        bool EvSatinAl(EvEsyasi e)
        {
            var o = OdakOda; if (o == null) return false;
            if (!Ev.Acik(o.Oda, e)) { EvBildir(Dil.F("ev.onceCapaAd", "Önce {0} al!", CapaAd(o.Oda))); return false; }
            if (Ev.Harcanabilir < e.fiyat) { EvBildir(Dil.F("ev.yetmez", "{0} yıldız daha gerek", e.fiyat - Ev.Harcanabilir)); YildizSalla(); return false; }
            if (!Ev.Al(o.Oda, e)) return false;
            Ses.Cal(Ses.Tur.Odul, 0.55f, 1.1f); Titresim.Cal(Titresim.Tur.Secim);
            if (evYildizYazi != null) Tween.PunchScale(evYildizYazi.transform.parent, Vector3.one * 0.18f, 0.3f, 6, useUnscaledTime: true);
            return true;
        }

        void YildizSalla() { if (evYildizYazi != null) Salla(evYildizYazi.transform.parent); if (evYildizArti != null) Tween.PunchScale(evYildizArti, Vector3.one * 0.35f, 0.45f, 6, useUnscaledTime: true); if (evReklam != null && ReklamYildizKalan > 0) Tween.PunchScale(evReklam, Vector3.one * 0.15f, 0.4f, 6, useUnscaledTime: true); }

        static string CapaAd(EvOdasi o) { if (o.esyalar != null) foreach (var c in o.esyalar) if (c != null && c.capa) return c.Ad; return ""; }

        void EvDuzenDegisti()
        {
            KatalogYenile(); EvDuzenBaslikYaz();
            var o = OdakOda; if (o == null) return;
            o.Isiklar(EvSaatFaz != 0, evKam.transform.rotation);
            if (Ev.KutlamaBekliyor(o.Oda)) EvOdaBitti(o.Oda);
        }

        /// Oturum başladı/bitti: çekmece gizlenir/gelir, hap görünür/kalkar.
        void OturumDegisti(string kimlik)
        {
            bool var_ = kimlik != null;
            if (evCekmece != null)
            {
                Tween.StopAll(evCekmece);
                Tween.UIAnchoredPositionY(evCekmece, var_ ? CekmeceGizliY : CekmeceAcikY, 0.3f, var_ ? Ease.InBack : Ease.OutBack, useUnscaledTime: true);
            }
            YerNotGoster(var_);
            if (evHap != null)
            {
                Tween.StopAll(evHap);
                if (var_) { HapYaz(); evHap.gameObject.SetActive(true); evHap.localScale = Vector3.zero; EvHapGuncelle(); Tween.Scale(evHap, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true); }
                else evHap.gameObject.SetActive(false);
            }
            // çocuk denenen eşyanın içinde kalmasın: oturum boyunca kenara çekilir (küçülerek), bitince boş yere döner
            if (evCocuk != null && OdakOda != null)
            {
                Tween.StopAll(evCocuk);
                if (var_) Tween.Scale(evCocuk, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true);
                else { EvCocukYerlestirBos(OdakOda); Tween.Scale(evCocuk, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true); }
            }
            if (!var_) KatalogYenile();
        }

        void EvCocukYerlestirBos(EvOda o)
        {
            if (evCocuk == null || o == null) return;
            if (evCocuk.parent != o.transform) { EvCocukYerlestir(o); return; }
            var lp = evCocuk.localPosition; int hx = Mathf.FloorToInt(lp.x / EvOda.H) - 1, hy = Mathf.FloorToInt(lp.z / EvOda.H) - 1;
            var d = o.ZeminDolu(); bool dolu = false;
            for (int i = hx; i < hx + 2; i++) for (int j = hy; j < hy + 2; j++) if (i < 0 || j < 0 || i >= o.Oda.boyut.x || j >= o.Oda.boyut.y || d[i, j] || !o.Oda.Hucre(i, j)) dolu = true;
            if (dolu) EvCocukYerlestir(o);
        }

        // ===================================================== çekmece (katalog) =====================================================
        void CekmeceKur()
        {
            var ay = AyEv; Color krem = ay != null ? ay.krem : Mekanik.KeceKrem;
            evCekmece = Mekanik.Kece("Cekmece", evDuzenKok, new Vector2(1000, CekmeceKucuk + CekmeceAlt), krem, 78f);
            evCekmece.anchorMin = new Vector2(0f, 0f); evCekmece.anchorMax = new Vector2(1f, 0f); evCekmece.pivot = new Vector2(0.5f, 0f);
            evCekmece.sizeDelta = new Vector2(0f, CekmeceKucuk + CekmeceAlt); evCekmece.anchoredPosition = new Vector2(0f, CekmeceAcikY);
            var kg = evCekmece.GetComponent<Kece>(); if (kg != null) { kg.golgeKayma = -8f; kg.Kur(); if (kg.Govde != null) kg.Govde.raycastTarget = true; } // dokunuş dünyaya geçmesin; gölge yukarı
            // tutacak (taslak 54×6 px)
            var tut = new GameObject("Tutacak", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>(); tut.SetParent(evCekmece, false);
            tut.anchorMin = tut.anchorMax = new Vector2(0.5f, 1f); tut.sizeDelta = new Vector2(320, 66); tut.anchoredPosition = new Vector2(0f, -42f);
            tut.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f);
            var cizgi = Mekanik.Kece("Cizgi", tut, new Vector2(162, 18), new Color(0.42f, 0.29f, 0.23f, 0.32f), 9, false, false); cizgi.anchoredPosition = Vector2.zero;
            tut.gameObject.AddComponent<Button>().onClick.AddListener(CekmeceBoyutDegis);
            // sekmeler: ortalı, yazıya göre genişleyen simgeli haplar; satır sığmazsa bütünüyle küçülür
            evSekmeler.Clear(); evSekmeIcerik.Clear();
            var sekRow = new GameObject("Sekmeler", typeof(RectTransform)).GetComponent<RectTransform>(); sekRow.SetParent(evCekmece, false);
            sekRow.anchorMin = sekRow.anchorMax = new Vector2(0.5f, 1f); sekRow.pivot = new Vector2(0.5f, 1f); sekRow.anchoredPosition = new Vector2(0f, -84f);
            var turler = new[] { 0, 1, 2, 3, SekmeSekil, SekmeKagit };
            var simgeler = EvS != null ? new[] { EvS.sekmeMobilya, EvS.sekmeSus, EvS.sekmeDuvar, EvS.sekmeZemin, EvS.sekmeSekil, EvS.sekmeKagit } : new Sprite[6];
            float x = 0f; var kartlar = new List<RectTransform>();
            for (int i = 0; i < turler.Length; i++)
            {
                var t = turler[i];
                var k = Mekanik.Kece("Sekme" + i, sekRow, new Vector2(100, 78), new Color(0.92f, 0.88f, 0.81f), 39, false, false);
                var kk = k.GetComponent<Kece>(); if (kk != null && kk.Govde != null) kk.Govde.raycastTarget = true;
                var y = Mekanik.Yazi("Yazi", k, new Vector2(400, 56), Vector2.zero, 39, Mekanik.KeceKahve, SekmeAd(t));
                y.textWrappingMode = TextWrappingModes.NoWrap; y.enableAutoSizing = false; y.fontSize = 39; y.margin = Vector4.zero; y.overflowMode = TextOverflowModes.Overflow;
                float tw = Mathf.Ceil(MetinEn(y));
                var sp = simgeler[i]; float se = sp != null ? 42f + 12f : 0f;
                float en = 33f + se + tw + 33f;
                k.sizeDelta = new Vector2(en, 78f); k.anchorMin = k.anchorMax = new Vector2(0f, 1f); k.pivot = new Vector2(0f, 1f); k.anchoredPosition = new Vector2(x, 0f);
                if (kk != null) kk.Kur();
                Image im = null;
                if (sp != null) { im = EvSimgeKoy(k, sp, 42f, new Vector2(-en * 0.5f + 33f + 21f, 2f), Mekanik.KeceKahve); }
                y.rectTransform.sizeDelta = new Vector2(tw + 6f, 56f); y.rectTransform.anchoredPosition = new Vector2(-en * 0.5f + 33f + se + tw * 0.5f, 2f);
                k.gameObject.AddComponent<Button>().onClick.AddListener(() => { evSekme = t; Ses.Cal(Ses.Tur.Tik, 0.45f, 1.05f); KatalogYenile(); });
                evSekmeler.Add((k, t)); evSekmeIcerik.Add((im, y));
                x += en + 18f;
            }
            float satir = x - 18f, yer = (evCekmece.rect.width > 100f ? evCekmece.rect.width : 1080f) - 2f * 36f; // tuval eni cihaza göre değişir
            sekRow.sizeDelta = new Vector2(satir, 78f);
            foreach (var (k, _) in evSekmeler) k.anchoredPosition -= new Vector2(satir * 0.5f, 0f);
            foreach (var (k, _) in evSekmeler) { k.anchorMin = k.anchorMax = new Vector2(0.5f, 1f); }
            if (satir > yer) sekRow.localScale = Vector3.one * (yer / satir);
            // görünüm (kartlar): sekmelerin altından çekmecenin görünen alt kenarına
            var vp = new GameObject("Gorunum", typeof(RectTransform), typeof(RectMask2D), typeof(Image)).GetComponent<RectTransform>();
            vp.SetParent(evCekmece, false); vp.anchorMin = Vector2.zero; vp.anchorMax = Vector2.one; vp.offsetMin = new Vector2(36f, CekmeceAlt + 30f); vp.offsetMax = new Vector2(-36f, -186f);
            vp.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f);
            katalogIcerik = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>(); katalogIcerik.SetParent(vp, false);
            katalogKaydir = evCekmece.gameObject.AddComponent<ScrollRect>(); katalogKaydir.viewport = vp; katalogKaydir.content = katalogIcerik; katalogKaydir.movementType = ScrollRect.MovementType.Elastic;
            katalogKaydir.scrollSensitivity = 30f;
        }

        static string SekmeAd(int t) => t switch
        {
            0 => Dil.T("ev.sekmeMobilya", "Mobilya"),
            1 => Dil.T("ev.sekmeSus", "Süs"),
            2 => Dil.T("ev.sekmeDuvar", "Duvar"),
            3 => Dil.T("ev.sekmeZemin", "Zemin"),
            SekmeKagit => Dil.T("ev.sekmeKagit", "Kâğıt"),
            _ => Dil.T("ev.sekmeSekil", "Şekil"),
        };

        void CekmeceBoyutDegis()
        {
            if (evCekmece == null) return;
            cekmeceBuyuk = !cekmeceBuyuk;
            Tween.UISizeDelta(evCekmece, new Vector2(evCekmece.sizeDelta.x, (cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk) + CekmeceAlt), 0.3f, Ease.OutCubic, useUnscaledTime: true)
                .OnComplete(this, a => { var k = a.evCekmece != null ? a.evCekmece.GetComponent<Kece>() : null; if (k != null) k.Kur(); a.KatalogYenile(); });
            Ses.Cal(Ses.Tur.Kapak, 0.4f, cekmeceBuyuk ? 1.15f : 0.95f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
        }

        const float KartEn = 300f, KartBoy = 300f, KartAra = 27f; // taslak kart 100 px, ara 9 px

        void KatalogYenile()
        {
            if (katalogIcerik == null) return;
            for (int i = katalogIcerik.childCount - 1; i >= 0; i--) Destroy(katalogIcerik.GetChild(i).gameObject);
            var ay = AyEv;
            for (int i = 0; i < evSekmeler.Count; i++)
            {
                var (k, t) = evSekmeler[i]; bool sec = t == evSekme; var kg = k.GetComponent<Kece>();
                if (kg != null) { kg.RenkAyarla(sec ? (ay != null ? ay.turuncu : Mekanik.KeceSari) : new Color(0.92f, 0.88f, 0.81f)); if (kg.golge != sec) { kg.golge = sec; kg.Kur(); } }
                Color yc = sec ? Color.white : (ay != null ? ay.yaziKahve : Mekanik.KeceKahve);
                var (im, y) = evSekmeIcerik[i]; if (y != null) y.color = yc; if (im != null) im.color = yc;
            }
            var o = OdakOda; if (o == null) return;
            var kartlar = new List<RectTransform>();
            if (evSekme == SekmeSekil) SekilKartlari(o, kartlar);
            else if (evSekme == SekmeKagit) KagitKartlari(o, kartlar);
            else if (o.Oda.esyalar != null)
                foreach (var e in o.Oda.esyalar) if (e != null && (int)e.kategori == evSekme) kartlar.Add(EsyaKarti(o, e));
            // dizilim: küçük çekmecede tek sıra yatay kaydırma, büyükte ızgara dikey kaydırma
            var vp = (RectTransform)katalogIcerik.parent; float vpEn = vp.rect.width;
            if (kartlar.Count == 0)
            {
                var bos = Mekanik.Yazi("Bos", katalogIcerik, new Vector2(Mathf.Max(300f, vpEn - 40f), 200), Vector2.zero, 38, Mekanik.KeceKahve, Dil.T("ev.sekmeBos", "Bu odada bu türden eşya yok."));
                katalogIcerik.anchorMin = Vector2.zero; katalogIcerik.anchorMax = Vector2.one; katalogIcerik.offsetMin = katalogIcerik.offsetMax = Vector2.zero;
                var br = bos.rectTransform; br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.5f); br.anchoredPosition = Vector2.zero;
                katalogKaydir.horizontal = katalogKaydir.vertical = false;
                return;
            }
            if (!cekmeceBuyuk)
            {
                katalogKaydir.horizontal = true; katalogKaydir.vertical = false;
                katalogIcerik.anchorMin = new Vector2(0f, 0f); katalogIcerik.anchorMax = new Vector2(0f, 1f); katalogIcerik.pivot = new Vector2(0f, 0.5f);
                float x = 0f;
                foreach (var k in kartlar) { k.anchorMin = k.anchorMax = new Vector2(0f, 0.5f); k.pivot = new Vector2(0f, 0.5f); k.anchoredPosition = new Vector2(x, 0f); x += KartEn + KartAra; }
                katalogIcerik.sizeDelta = new Vector2(Mathf.Max(0f, x - KartAra), 0f); katalogIcerik.anchoredPosition = Vector2.zero;
            }
            else
            {
                katalogKaydir.horizontal = false; katalogKaydir.vertical = true;
                int sutun = Mathf.Max(1, Mathf.FloorToInt((vpEn + KartAra) / (KartEn + KartAra)));
                float sol = (vpEn - (sutun * (KartEn + KartAra) - KartAra)) * 0.5f;
                katalogIcerik.anchorMin = new Vector2(0f, 1f); katalogIcerik.anchorMax = new Vector2(1f, 1f); katalogIcerik.pivot = new Vector2(0.5f, 1f);
                for (int i = 0; i < kartlar.Count; i++)
                {
                    var k = kartlar[i]; k.anchorMin = k.anchorMax = new Vector2(0f, 1f); k.pivot = new Vector2(0f, 1f);
                    k.anchoredPosition = new Vector2(sol + (i % sutun) * (KartEn + KartAra), -12f - (i / sutun) * (KartBoy + KartAra));
                }
                int sira = (kartlar.Count + sutun - 1) / sutun;
                katalogIcerik.sizeDelta = new Vector2(0f, sira * (KartBoy + KartAra) + 12f); katalogIcerik.anchoredPosition = Vector2.zero;
            }
        }

        // kart renkleri (duzenle.html .kart): krem kart, odadaki eşya açık yeşil; fiyat hapı kum, pahalıysa pembe/kiremit
        static readonly Color KartRenk = new(1f, 0.98f, 0.94f), KartOdada = new(0.933f, 0.965f, 0.953f), FiyatZemin = new(0.949f, 0.886f, 0.761f),
            FiyatYazi = new(0.478f, 0.306f, 0.086f), PahaliZemin = new(0.933f, 0.851f, 0.831f), KilitZemin = new(0.90f, 0.87f, 0.83f);

        /// Kart iskeleti: krem keçe (dikişsiz, ince gölge), üstte resim alanı (162×144), tek satır ad, altta durum hapı.
        RectTransform KartKur(string ad, Color renk, out RectTransform hapYeri)
        {
            var kart = Mekanik.Kece(ad, katalogIcerik, new Vector2(KartEn, KartBoy), renk, 48, false);
            var kg = kart.GetComponent<Kece>(); if (kg != null) { kg.golgeKayma = 9f; kg.Kur(); if (kg.Govde != null) kg.Govde.raycastTarget = true; }
            hapYeri = kart; return kart;
        }

        /// Kartın alt hapı: yazıya (ve varsa yıldız/kilit simgesine) göre genişler, kartı taşmaz.
        void KartHap(RectTransform kart, Color zemin, Color yazi, string metin, Sprite simge, Color simgeRenk, bool simgeSolda)
        {
            var hap = Mekanik.Kece("Durum", kart, new Vector2(150, 54), zemin, 27, false, false);
            hap.anchoredPosition = new Vector2(0f, -102f);
            var y = Mekanik.Yazi("Yazi", hap, new Vector2(240, 48), Vector2.zero, 36, yazi, metin);
            y.textWrappingMode = TextWrappingModes.NoWrap; y.fontSizeMin = 22; y.margin = Vector4.zero;
            float tw = Mathf.Min(Mathf.Ceil(MetinEn(y)), KartEn - 60f - (simge != null ? 45f : 0f));
            float se = simge != null ? 36f + 9f : 0f, en = Mathf.Min(KartEn - 24f, 24f + se + tw + 24f);
            hap.sizeDelta = new Vector2(en, 54f); var hk = hap.GetComponent<Kece>(); if (hk != null) hk.Kur();
            float x0 = -en * 0.5f + 24f;
            if (simge != null && simgeSolda) { EvSimgeKoy(hap, simge, 36f, new Vector2(x0 + 18f, 1f), simgeRenk); x0 += se; }
            y.rectTransform.sizeDelta = new Vector2(tw + 4f, 48f); y.rectTransform.anchoredPosition = new Vector2(x0 + tw * 0.5f, 0f); x0 += tw + 9f;
            if (simge != null && !simgeSolda) EvSimgeKoy(hap, simge, 36f, new Vector2(x0 + 18f, 1f), simgeRenk);
        }

        RectTransform EsyaKarti(EvOda o, EvEsyasi e)
        {
            var ay = AyEv; Color koyu = ay != null ? ay.yaziKahve : Mekanik.KeceKahve;
            var k = Ev.Bul(o.Oda, e.kimlik); bool acik = Ev.Acik(o.Oda, e); bool yeter = Ev.Harcanabilir >= e.fiyat;
            var kart = KartKur("Kart_" + e.kimlik, k != null && k.konuldu ? KartOdada : KartRenk, out _);
            if (e.resim != null) { var r = EvSimgeKoy(kart, e.resim, 150f, new Vector2(0f, 54f), acik || k != null ? Color.white : new Color(1f, 1f, 1f, 0.55f)); r.rectTransform.sizeDelta = new Vector2(162, 144); }
            var ad = Mekanik.Yazi("Ad", kart, new Vector2(KartEn - 24f, 46), new Vector2(0, -46), 37, koyu, e.Ad);
            ad.textWrappingMode = TextWrappingModes.NoWrap; ad.fontSizeMin = 24; ad.overflowMode = TextOverflowModes.Ellipsis;
            // alt hap: fiyat / durum
            if (k != null) KartHap(kart, k.konuldu ? (ay != null ? ay.camgobegi : Mekanik.KeceYesil) : (ay != null ? ay.mor : Mekanik.KeceKahve), Color.white,
                k.konuldu ? Dil.T("ev.odada", "Odada") : Dil.T("ev.envanter", "Koy"), null, Color.white, false);
            else if (!acik) KartHap(kart, KilitZemin, koyu, Dil.T("ev.kilitKisa", "Kilitli"), EvS != null ? EvS.kilit : null, koyu, true);
            else KartHap(kart, yeter ? FiyatZemin : PahaliZemin, yeter ? FiyatYazi : (ay != null ? ay.kiremit : Mekanik.KeceKirmizi), e.fiyat.ToString(),
                EvS != null ? EvS.yildiz : null, ay != null ? ay.yildizSari : Mekanik.KeceSari, false);
            if (e.capa && k == null) // çapa: "önce bu" işareti
            {
                var c = Mekanik.Kece("Capa", kart, new Vector2(150, 46), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, 23, false);
                c.anchorMin = c.anchorMax = new Vector2(0.5f, 1f); c.anchoredPosition = new Vector2(0f, -2f);
                var cy = Mekanik.Yazi("Yazi", c, new Vector2(140, 44), Vector2.zero, 26, Color.white, Dil.T("ev.onceBu", "Önce bu")); cy.margin = Vector4.zero; cy.textWrappingMode = TextWrappingModes.NoWrap;
            }
            if (k == null && acik && yeter) // alınabilir yeni eşya: turuncu nokta (taslak 8 px, sağ üst)
            {
                var n = Mekanik.Kece("Nokta", kart, new Vector2(24, 24), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, 12, false, false);
                n.anchorMin = n.anchorMax = new Vector2(1f, 1f); n.anchoredPosition = new Vector2(-27f, -27f);
            }
            var esya = e; var kartT = kart;
            var b = kart.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => KartTik(o, esya, kartT));
            return kart;
        }

        void KartTik(EvOda o, EvEsyasi e, RectTransform kart)
        {
            if (duzen == null || duzen.Mesgul || sekilDeneme >= 0) return;
            Tween.PunchScale(kart, Vector3.one * -0.06f, 0.2f, 4, useUnscaledTime: true);
            var k = Ev.Bul(o.Oda, e.kimlik);
            if (k == null && !Ev.Acik(o.Oda, e)) { EvBildir(Dil.F("ev.onceCapaAd", "Önce {0} al!", CapaAd(o.Oda))); Salla(kart); return; }
            if (!duzen.Dene(e)) { EvBildir(Dil.T("ev.yerYok", "Odada yer yok: bir eşyayı kaldır ya da taşı")); Salla(kart); }
        }

        // ===================================================== yüzen hap =====================================================
        /// Taslak A: krem dikişli hap (yükseklik 46 px), altında konuşma balonu kuyruğu; 36 px renkli yuvarlak düğmeler, onay hapı.
        static RectTransform HapDugme(string ad, Transform ust, float en, Color renk, Sprite simge, Color simgeRenk, UnityEngine.Events.UnityAction tik)
        {
            var d = Mekanik.Kece(ad, ust, new Vector2(en, 108f), renk, 54f, false);
            var kg = d.GetComponent<Kece>(); if (kg != null) { kg.golgeKayma = 9f; kg.Kur(); if (kg.Govde != null) kg.Govde.raycastTarget = true; }
            d.anchorMin = d.anchorMax = d.pivot = new Vector2(0f, 0.5f);
            if (simge != null) EvSimgeKoy(d, simge, 51f, Vector2.zero, simgeRenk).name = "Simge";
            var b = d.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => { Tween.PunchScale(d, Vector3.one * -0.08f, 0.2f, 4, useUnscaledTime: true); Ses.Cal(Ses.Tur.Tik, 0.5f); Titresim.Cal(Titresim.Tur.Secim, 0.5f); });
            b.onClick.AddListener(tik);
            return d;
        }

        void HapKur()
        {
            var ay = AyEv;
            evHap = Mekanik.Kece("Hap", evDuzenKok, new Vector2(560, 138), new Color(0.984f, 0.953f, 0.894f, 0.97f), 66);
            evHap.anchorMin = evHap.anchorMax = new Vector2(0.5f, 0.5f);
            var kg = evHap.GetComponent<Kece>(); if (kg != null) { kg.golgeKayma = 14f; kg.Kur(); if (kg.Govde != null) kg.Govde.raycastTarget = true; }
            // kuyruk: hapın alt ortasında aşağı bakan üçgen (hapın çocuğu, gövdenin dışında)
            evHapKuyruk = new GameObject("Kuyruk", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>(); evHapKuyruk.SetParent(evHap, false);
            var ki = evHapKuyruk.GetComponent<Image>(); ki.sprite = EvS != null ? EvS.kuyruk : null; ki.color = new Color(0.984f, 0.953f, 0.894f, 0.97f); ki.raycastTarget = false;
            evHapKuyruk.anchorMin = evHapKuyruk.anchorMax = new Vector2(0.5f, 0f); evHapKuyruk.pivot = new Vector2(0.5f, 1f); evHapKuyruk.sizeDelta = new Vector2(48f, 27f); evHapKuyruk.anchoredPosition = new Vector2(0f, 3f);
            Color beyaz = Color.white;
            HapDugme("Vazgec", evHap, 108f, ay != null ? ay.kiremit : Mekanik.KeceKirmizi, EvS != null ? (EvS.iptal ?? EvS.kapat) : null, beyaz, () => { if (duzen != null) duzen.Vazgec(); });
            HapDugme("Dondur", evHap, 108f, ay != null ? ay.hardal : Mekanik.KeceSari, EvS != null ? (EvS.dondurInce ?? EvS.dondur) : null, new Color(0.353f, 0.227f, 0.063f), () => { if (duzen != null) duzen.Dondur(); });
            evHapKutu = HapDugme("Envanter", evHap, 108f, ay != null ? ay.mor : Mekanik.KeceKahve, EvS != null ? (EvS.kaldir ?? EvS.kutu) : null, beyaz, () => { if (duzen != null) duzen.EnvantereAl(); });
            evHapAl = HapDugme("Onay", evHap, 240f, ay != null ? ay.camgobegi : Mekanik.KeceYesil, EvS != null ? (EvS.onay ?? EvS.tik) : null, beyaz, HapOnay);
            evHapAlYazi = Mekanik.Yazi("Yazi", evHapAl, new Vector2(240, 70), Vector2.zero, 42, Color.white, "");
            evHapAlYazi.textWrappingMode = TextWrappingModes.NoWrap; evHapAlYazi.fontSizeMin = 26; evHapAlYazi.margin = Vector4.zero;
            if (EvS != null && EvS.yildiz != null) evHapYildiz = EvSimgeKoy(evHapAl, EvS.yildiz, 39f, Vector2.zero, ay != null ? ay.yildizSari : Mekanik.KeceSari);
            evHap.gameObject.SetActive(false);
        }

        void HapOnay()
        {
            if (duzen == null) return;
            if (!duzen.Gecerli) { EvBildir(Dil.T("ev.buradaOlmaz", "Buraya sığmıyor: yeşil olan bir yere taşı")); }
            duzen.Onayla();
        }

        /// Hap içeriği: envanter düğmesi yalnız odadaki eşyada; onay "✓ Al N★" (önizleme) ya da "✓ Tamam". Genişlik içeriğe göre.
        void HapYaz()
        {
            if (evHap == null || duzen == null) return;
            var e = duzen.SeciliEsya; if (e == null) return;
            bool yeni = duzen.Yeni;
            evHapKutu.gameObject.SetActive(!yeni);
            evHapAlYazi.text = yeni ? Dil.F("ev.alFiyat", "Al {0}", e.fiyat) : Dil.T("ev.tamam", "Tamam");
            if (evHapYildiz != null) evHapYildiz.gameObject.SetActive(yeni);
            float tw = Mathf.Min(Mathf.Ceil(MetinEn(evHapAlYazi)), 300f);
            float ye = yeni && evHapYildiz != null ? 39f + 6f : 0f;
            float onayEn = 39f + 51f + 12f + tw + ye + 39f;
            // yerleşim: 21 | 108 · 18 · 108 [· 18 · 108] · 18 · onay | 21
            float x = 21f;
            foreach (Transform c in evHap)
            {
                var r = c as RectTransform; if (r == null || !c.gameObject.activeSelf || c.GetComponent<Button>() == null) continue;
                if (r == evHapAl) continue;
                r.anchoredPosition = new Vector2(x, 0f); x += 108f + 18f;
            }
            evHapAl.sizeDelta = new Vector2(onayEn, 108f); evHapAl.anchoredPosition = new Vector2(x, 0f); x += onayEn + 21f;
            var ka = evHapAl.GetComponent<Kece>(); if (ka != null) ka.Kur();
            float g0 = -onayEn * 0.5f + 39f;
            var sim = evHapAl.Find("Simge") as RectTransform; if (sim != null) sim.anchoredPosition = new Vector2(g0 + 25.5f, 0f);
            evHapAlYazi.rectTransform.sizeDelta = new Vector2(tw + 4f, 70f); evHapAlYazi.rectTransform.anchoredPosition = new Vector2(g0 + 51f + 12f + tw * 0.5f, 0f);
            if (evHapYildiz != null) evHapYildiz.rectTransform.anchoredPosition = new Vector2(g0 + 51f + 12f + tw + 6f + 19.5f, 2f);
            evHap.sizeDelta = new Vector2(x, 138f);
            var k = evHap.GetComponent<Kece>(); if (k != null) k.Kur();
        }

        /// Her kare (yalnız oturumda): hap eşyanın hemen üstünde (kuyruğu eşyaya bakar), ekran içine kıstırılır; onay rengi geçerliliğe göre.
        void EvHapGuncelle()
        {
            if (evHap == null || !evHap.gameObject.activeSelf || duzen == null || !duzen.Oturum) return;
            var ust = (RectTransform)evHap.parent;
            if (duzen.TepeEkran(out var ekran) && RectTransformUtility.ScreenPointToLocalPointInRectangle(ust, ekran, null, out var yerel))
            {
                var r = ust.rect; float yarim = evHap.sizeDelta.x * 0.5f;
                float kx = yerel.x;
                yerel.x = Mathf.Clamp(yerel.x, r.xMin + yarim + 20f, r.xMax - yarim - 20f);
                yerel.y = Mathf.Clamp(yerel.y + 69f + 30f + 24f, r.yMin + 200f, r.yMax - 420f); // eşyanın (halıda bile) üstünü kapatmasın; üst bar ve not altında
                evHap.anchoredPosition = Vector2.Lerp(evHap.anchoredPosition, yerel, evHap.localScale.x < 0.5f ? 1f : 0.35f);
                if (evHapKuyruk != null) evHapKuyruk.anchoredPosition = new Vector2(Mathf.Clamp(kx - evHap.anchoredPosition.x, -yarim + 70f, yarim - 70f), 3f);
            }
            var e = duzen.SeciliEsya;
            bool tamam = duzen.Gecerli && (!duzen.Yeni || (e != null && Ev.Harcanabilir >= e.fiyat));
            var kg = evHapAl.GetComponent<Kece>();
            var hedef = tamam ? (AyEv != null ? AyEv.camgobegi : Mekanik.KeceYesil) : new Color(0.784f, 0.376f, 0.29f, 0.55f); // taslak: geçersizde kiremit, soluk
            if (kg != null && kg.renk != hedef) kg.RenkAyarla(hedef);
        }

        // ===================================================== yerleştirme notu =====================================================
        /// Eşya denenirken üst barın altında: "Ad · odada sürükle ve yerleştir" (duvar eşyasında "duvarda kaydır"). Yazıya göre genişler.
        void YerNotKur()
        {
            var ay = AyEv;
            evYerNot = EvKece("YerNot", evDuzenKok, new Vector2(600, 66), ay != null ? ay.krem : Mekanik.KeceKrem, new Vector2(0.5f, 1f), new Vector2(0f, -384f), 33f);
            evYerNotYazi = Mekanik.Yazi("Yazi", evYerNot, new Vector2(900, 54), Vector2.zero, 39, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, "");
            evYerNotYazi.textWrappingMode = TextWrappingModes.NoWrap; evYerNotYazi.fontSizeMin = 24; evYerNotYazi.margin = Vector4.zero;
            evYerNot.gameObject.SetActive(false);
        }

        void YerNotGoster(bool ac)
        {
            if (evYerNot == null) return;
            Tween.StopAll(evYerNot);
            var e = duzen != null ? duzen.SeciliEsya : null;
            if (!ac || e == null) { if (evYerNot.gameObject.activeSelf) Tween.Scale(evYerNot, Vector3.zero, 0.15f, Ease.InBack, useUnscaledTime: true).OnComplete(evYerNot, n => n.gameObject.SetActive(false)); return; }
            evYerNotYazi.text = e.kategori == EvKategori.Duvar ? Dil.F("ev.yerlestirNotDuvar", "{0} · duvarda kaydır", e.Ad) : Dil.F("ev.yerlestirNot", "{0} · odada sürükle ve yerleştir", e.Ad);
            evYerNotYazi.rectTransform.sizeDelta = new Vector2(900f, 54f); evYerNotYazi.ForceMeshUpdate();
            float tw = Mathf.Min(Mathf.Ceil(MetinEn(evYerNotYazi)), 900f);
            evYerNotYazi.rectTransform.sizeDelta = new Vector2(tw + 4f, 54f);
            evYerNot.sizeDelta = new Vector2(tw + 84f, 66f); var k = evYerNot.GetComponent<Kece>(); if (k != null) k.Kur();
            evYerNot.gameObject.SetActive(true); evYerNot.localScale = new Vector3(1f, 0f, 1f);
            Tween.Scale(evYerNot, Vector3.one, 0.25f, Ease.OutBack, useUnscaledTime: true);
        }

        // ===================================================== oda şekli =====================================================
        void SekilKartlari(EvOda o, List<RectTransform> kartlar)
        {
            var ay = AyEv;
            for (int i = 0; i < o.Oda.SekilSayi; i++)
            {
                var s = o.Oda.sekiller[i]; bool alindi = Ev.SekilAlindi(o.Oda, i), secili = o.Oda.SekilNo == i && sekilDeneme < 0;
                var kart = KartKur("Sekil_" + i, secili ? KartOdada : KartRenk, out _);
                var plan = new GameObject("Plan", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); plan.transform.SetParent(kart, false);
                plan.texture = PlanDoku(o.Oda, i); plan.raycastTarget = false;
                var pr = plan.rectTransform; float oran = plan.texture.width / (float)plan.texture.height; pr.sizeDelta = oran > 1.2f ? new Vector2(170, 170 / oran) : new Vector2(140 * oran, 140); pr.anchoredPosition = new Vector2(0f, 54f);
                Mekanik.Yazi("Tip", kart, new Vector2(60, 40), new Vector2(-108f, 112f), 34, ay != null ? ay.turuncu : Mekanik.KeceKirmizi, ((char)('A' + i)).ToString());
                var sad = Mekanik.Yazi("Ad", kart, new Vector2(KartEn - 24f, 46), new Vector2(0, -46), 37, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, s.Ad);
                sad.textWrappingMode = TextWrappingModes.NoWrap; sad.fontSizeMin = 24;
                if (secili || alindi) KartHap(kart, secili ? (ay != null ? ay.camgobegi : Mekanik.KeceYesil) : (ay != null ? ay.hardal : Mekanik.KeceSari), Color.white,
                    secili ? Dil.T("ev.sekilSecili", "Seçili") : Dil.T("ev.sekilSec", "Seç"), null, Color.white, false);
                else KartHap(kart, Ev.Harcanabilir >= s.fiyat ? FiyatZemin : PahaliZemin, Ev.Harcanabilir >= s.fiyat ? FiyatYazi : (ay != null ? ay.kiremit : Mekanik.KeceKirmizi),
                    s.fiyat.ToString(), EvS != null ? EvS.yildiz : null, ay != null ? ay.yildizSari : Mekanik.KeceSari, false);
                int no = i; var kartT = kart;
                var b = kart.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => { Tween.PunchScale(kartT, Vector3.one * -0.06f, 0.2f, 4, useUnscaledTime: true); SekilDene(no); });
                kartlar.Add(kart);
            }
        }

        // ===================================================== duvar deseni (Kâğıt) =====================================================
        void KagitKartlari(EvOda o, List<RectTransform> kartlar)
        {
            var l = DuvarDesenListesi.Ornek;
            kartlar.Add(DesenKarti(o, null));
            if (l != null && l.desenler != null) foreach (var d in l.desenler) if (d != null) kartlar.Add(DesenKarti(o, d));
        }

        /// Desen kartı (Şekil kartının kalıbı): küçük resim, tek satır ad, alt hap (Seçili / Seç / n★). d == null: odanın kendi rengi.
        RectTransform DesenKarti(EvOda o, DuvarDesen d)
        {
            var ay = AyEv; string k = d != null ? d.kimlik : "";
            bool alindi = Ev.DesenAlindi(k), secili = (o.Oda.Desen ?? "") == k && desenDeneme == null;
            var kart = KartKur("Desen_" + (d != null ? d.kimlik : "oda"), secili ? KartOdada : KartRenk, out _);
            // resim: dikişli keçe çerçeve içinde desen (ya da odanın düz rengi)
            var cer = Mekanik.Kece("Cerceve", kart, new Vector2(176, 150), new Color(0.86f, 0.80f, 0.70f), 22, false, false);
            cer.anchoredPosition = new Vector2(0f, 54f);
            var res = new GameObject("Resim", typeof(RectTransform), typeof(Image)).GetComponent<Image>(); res.transform.SetParent(cer, false);
            res.rectTransform.sizeDelta = new Vector2(160, 134); res.raycastTarget = false;
            if (d != null && d.kart != null) res.sprite = d.kart; else res.color = new Color(o.Oda.duvar.r, o.Oda.duvar.g, o.Oda.duvar.b, 1f);
            var sad = Mekanik.Yazi("Ad", kart, new Vector2(KartEn - 24f, 46), new Vector2(0, -46), 37, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, DuvarDesenListesi.Ad(k));
            sad.textWrappingMode = TextWrappingModes.NoWrap; sad.fontSizeMin = 24; sad.overflowMode = TextOverflowModes.Ellipsis;
            int f = d != null ? d.fiyat : 0;
            if (secili || alindi) KartHap(kart, secili ? (ay != null ? ay.camgobegi : Mekanik.KeceYesil) : (ay != null ? ay.hardal : Mekanik.KeceSari), Color.white,
                secili ? Dil.T("ev.sekilSecili", "Seçili") : Dil.T("ev.sekilSec", "Seç"), null, Color.white, false);
            else KartHap(kart, Ev.Harcanabilir >= f ? FiyatZemin : PahaliZemin, Ev.Harcanabilir >= f ? FiyatYazi : (ay != null ? ay.kiremit : Mekanik.KeceKirmizi),
                f.ToString(), EvS != null ? EvS.yildiz : null, ay != null ? ay.yildizSari : Mekanik.KeceSari, false);
            var kartT = kart;
            var b = kart.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => { Tween.PunchScale(kartT, Vector3.one * -0.06f, 0.2f, 4, useUnscaledTime: true); DesenDene(k); });
            return kart;
        }

        /// Deseni dene: duvarlar o desenle boyanır (kayıt değişmez); çekmece iner, altta Al/Vazgeç.
        void DesenDene(string k)
        {
            var o = OdakOda; if (o == null || duzen == null || duzen.Oturum || sekilDeneme >= 0) return;
            if (desenDeneme == null && k == (o.Oda.Desen ?? "")) { EvBildir(Dil.T("ev.desenZatenSecili", "Duvarlar zaten bu desende")); return; }
            if (desenDeneme == null) desenEski = o.Oda.Desen ?? "";
            desenDeneme = k;
            o.DesenBoya(k);
            Tween.PunchScale(o.transform, new Vector3(0.03f, 0.05f, 0.03f), 0.3f, 4, useUnscaledTime: true);
            Tween.StopAll(evCekmece);
            Tween.UIAnchoredPositionY(evCekmece, CekmeceGizliY, 0.3f, Ease.InBack, useUnscaledTime: true);
            var d = DuvarDesenListesi.Bul(k); bool alindi = Ev.DesenAlindi(k);
            evSekilAlYazi.text = alindi ? Dil.T("ev.sekilSec", "Seç") : Dil.F("ev.alFiyat", "Al {0}", d != null ? d.fiyat : 0);
            if (evSekilYildiz != null) evSekilYildiz.gameObject.SetActive(!alindi);
            evSekilAlYazi.rectTransform.anchoredPosition = new Vector2(alindi ? 0f : -24f, 0f);
            if (!evSekilBar.gameObject.activeSelf) { evSekilBar.gameObject.SetActive(true); evSekilBar.localScale = Vector3.zero; Tween.Scale(evSekilBar, Vector3.one, 0.3f, Ease.OutBack, startDelay: 0.15f, useUnscaledTime: true); }
            Ses.Cal(Ses.Tur.Kapak, 0.45f, 1.3f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
            EvBildir(DuvarDesenListesi.Ad(k));
        }

        void DesenOnay()
        {
            var o = OdakOda; if (o == null || desenDeneme == null) return;
            string k = desenDeneme;
            if (!Ev.DesenAlindi(k))
            {
                var d = DuvarDesenListesi.Bul(k); int f = d != null ? d.fiyat : 0;
                if (Ev.Harcanabilir < f) { EvBildir(Dil.F("ev.yetmez", "{0} yıldız daha gerek", f - Ev.Harcanabilir)); YildizSalla(); Salla(evSekilBar); return; }
                if (!Ev.DesenAl(k)) return;
                Ses.Cal(Ses.Tur.Odul, 0.55f, 1.0f);
            }
            desenDeneme = null;
            Ev.DesenSec(o.Oda, k);
            o.DesenBoya(k);
            Titresim.Cal(Titresim.Tur.Secim);
            SekilBarKapat(); KatalogYenile();
        }

        void DesenVazgec()
        {
            var o = OdakOda; if (desenDeneme == null) return;
            desenDeneme = null;
            if (o != null) o.DesenBoya(o.Oda.Desen);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f);
            SekilBarKapat();
        }

        /// Kat planı küçük resmi: şeklin zemin hücreleri (keçe), yapılar koyu.
        Texture2D PlanDoku(EvOdasi o, int sekil)
        {
            int eski = o.SekilNo; o.SekilNo = sekil;
            const int P = 6; var s = o.SekilSiniri;
            int x0 = Mathf.FloorToInt(s.xMin), y0 = Mathf.FloorToInt(s.yMin), w = Mathf.CeilToInt(s.width), h = Mathf.CeilToInt(s.height);
            var t = new Texture2D(w * P + 4, h * P + 4, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp, name = "EvPlan" };
            var px = new Color32[t.width * t.height]; var bos = new Color32(0, 0, 0, 0);
            for (int i = 0; i < px.Length; i++) px[i] = bos;
            Color32 zemin = o.zemin, yapi = new Color(0.45f, 0.30f, 0.20f, 0.85f), kenar = new Color(0.45f, 0.30f, 0.20f, 1f);
            var k = o.Kontur;
            for (int x = 0; x < t.width; x++)
                for (int y = 0; y < t.height; y++)
                {
                    var q = new Vector2(x0 + (x - 2 + 0.5f) / P, y0 + (y - 2 + 0.5f) / P);
                    if (!EvOdasi.Icinde(k, q)) continue;
                    int hx = Mathf.FloorToInt(q.x), hy = Mathf.FloorToInt(q.y);
                    bool ic = EvOdasi.Icinde(k, q + new Vector2(1.2f / P, 0)) && EvOdasi.Icinde(k, q - new Vector2(1.2f / P, 0)) && EvOdasi.Icinde(k, q + new Vector2(0, 1.2f / P)) && EvOdasi.Icinde(k, q - new Vector2(0, 1.2f / P));
                    bool yp = ic && !o.Hucre(hx, hy) && hx >= 0 && hy >= 0 && hx < o.boyut.x && hy < o.boyut.y && EvOdasi.Icinde(k, new Vector2(hx + 0.5f, hy + 0.5f));
                    px[y * t.width + x] = !ic ? kenar : yp ? yapi : zemin;
                }
            t.SetPixels32(px); t.Apply(false, true);
            o.SekilNo = eski;
            evPlanDokulari.Add(t);
            return t;
        }

        void SekilBarKur()
        {
            var ay = AyEv;
            evSekilBar = EvKece("SekilBar", evDuzenKok, new Vector2(700, 130), Mekanik.KeceKrem, new Vector2(0.5f, 0f), new Vector2(0f, 60f), 60f);
            var kg = evSekilBar.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            var v = EvDugme("Vazgec", evSekilBar, new Vector2(290, 100), new Color(0.93f, 0.86f, 0.74f), new Vector2(0f, 0.5f), new Vector2(15f, 0f), 50f, SekilVazgec);
            Mekanik.Yazi("Yazi", v, new Vector2(250, 70), Vector2.zero, 38, Mekanik.KeceKahve, Dil.T("ev.vazgec", "Vazgeç"));
            var a = EvDugme("Al", evSekilBar, new Vector2(370, 100), ay != null ? ay.camgobegi : Mekanik.KeceYesil, new Vector2(1f, 0.5f), new Vector2(-15f, 0f), 50f, SekilOnay);
            evSekilAlYazi = Mekanik.Yazi("Yazi", a, new Vector2(240, 70), Vector2.zero, 40, Color.white, "");
            if (EvS != null && EvS.yildiz != null) evSekilYildiz = EvSimgeKoy(a, EvS.yildiz, 46f, new Vector2(118f, 2f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
            evSekilBar.gameObject.SetActive(false);
        }

        /// Şekli dene: oda o şekilde (kayıt değişmeden) yeniden kurulur; çekmece iner, altta Al/Vazgeç.
        void SekilDene(int i)
        {
            var o = OdakOda; if (o == null || duzen == null || duzen.Oturum || desenDeneme != null) return;
            if (i == o.Oda.SekilNo) { EvBildir(Dil.T("ev.sekilZatenSecili", "Oda zaten bu şekilde")); return; }
            sekilEski = o.Oda.SekilNo; sekilDeneme = i;
            o.Oda.SekilNo = i;
            int sigmayan = EvOdaYenidenKur(false);
            Tween.StopAll(evCekmece);
            Tween.UIAnchoredPositionY(evCekmece, CekmeceGizliY, 0.3f, Ease.InBack, useUnscaledTime: true);
            bool alindi = Ev.SekilAlindi(o.Oda, i);
            evSekilAlYazi.text = alindi ? Dil.T("ev.sekilSec", "Seç") : Dil.F("ev.alFiyat", "Al {0}", o.Oda.sekiller[i].fiyat);
            if (evSekilYildiz != null) evSekilYildiz.gameObject.SetActive(!alindi);
            evSekilAlYazi.rectTransform.anchoredPosition = new Vector2(alindi ? 0f : -24f, 0f);
            evSekilBar.gameObject.SetActive(true); evSekilBar.localScale = Vector3.zero; Tween.Scale(evSekilBar, Vector3.one, 0.3f, Ease.OutBack, startDelay: 0.15f, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, 0.5f, 1.2f);
            EvBildir(sigmayan > 0 ? Dil.F("ev.sekilSigmaz", "{0}: {1} eşya bu şekle sığmıyor, alırsan envantere döner", o.Oda.sekiller[i].Ad, sigmayan) : o.Oda.sekiller[i].Ad);
        }

        void SekilOnay()
        {
            if (desenDeneme != null) { DesenOnay(); return; }
            var o = OdakOda; if (o == null || sekilDeneme < 0) return;
            int i = sekilDeneme;
            if (!Ev.SekilAlindi(o.Oda, i))
            {
                int f = o.Oda.sekiller[i].fiyat;
                if (Ev.Harcanabilir < f) { EvBildir(Dil.F("ev.yetmez", "{0} yıldız daha gerek", f - Ev.Harcanabilir)); YildizSalla(); Salla(evSekilBar); return; }
                if (!Ev.SekilAl(o.Oda, i)) return;
                Ses.Cal(Ses.Tur.Odul, 0.55f, 1.0f);
            }
            sekilDeneme = -1;
            Ev.SekilSec(o.Oda, i);
            int donen = EvOdaYenidenKur(true);
            Titresim.Cal(Titresim.Tur.Secim);
            if (donen > 0) EvBildir(Dil.F("ev.envantereDondu", "{0} eşya envantere alındı", donen));
            SekilBarKapat();
        }

        void SekilVazgec()
        {
            if (desenDeneme != null) { DesenVazgec(); return; }
            var o = OdakOda; if (o == null || sekilDeneme < 0) return;
            sekilDeneme = -1; o.Oda.SekilNo = sekilEski;
            EvOdaYenidenKur(false);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f);
            SekilBarKapat();
        }

        void SekilBarKapat()
        {
            if (evSekilBar != null) evSekilBar.gameObject.SetActive(false);
            if (evCekmece != null) { Tween.StopAll(evCekmece); Tween.UIAnchoredPositionY(evCekmece, CekmeceAcikY, 0.35f, Ease.OutBack, useUnscaledTime: true); }
            KatalogYenile(); EvDuzenBaslikYaz();
        }

        /// Odaktaki oda seçili şekliyle baştan kurulur (kalici: sığmayan eşya envantere). Dönüş: sığmayan eşya sayısı.
        int EvOdaYenidenKur(bool kalici)
        {
            var eski = OdakOda; if (eski == null) return 0;
            if (evCocuk != null) evCocuk.SetParent(menuEvKok, true);
            if (duzen != null) { Destroy(duzen); duzen = null; }
            var o = eski.Oda; int sira = evOdak;
            eski.gameObject.SetActive(false); Destroy(eski.gameObject);
            var yeni = EvOda.Kur(o, menuEvKok, true, false);
            evOdalari[sira] = yeni; EvAdaYerlestir(yeni, sira); // yüzen adaya oturur, ada süsü yeni şekle göre
            int sigmayan = 0;
            // sığmayan sayısı: kayıtta konulmuş ama kurulmamış eşyalar
            foreach (var y in Ev.Esyalar(o)) if (y.konuldu && !yeni.nesneler.ContainsKey(y.e)) sigmayan++;
            if (kalici && sigmayan > 0) { foreach (var y in new List<Ev.Yer>(Ev.Esyalar(o))) if (y.konuldu && !yeni.nesneler.ContainsKey(y.e)) Ev.Kaldir(o, y.e); }
            if (menuEv == eski) menuEv = yeni;
            yeni.Isiklar(EvSaatFaz != 0, evKam.transform.rotation);
            EvDuzenleBagla();
            EvCocukYerlestir(yeni);
            Tween.Scale(yeni.transform, new Vector3(1f, 0.9f, 1f), Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            return sigmayan;
        }

        // ===================================================== oda bitti + kartpostal =====================================================
        const int OdaIpucu = 2;
        RectTransform evKartpostal; RenderTexture evFoto;

        /// Oda bitti: çocuk sevinir, kutu açılışıyla +2 ipucu, sonra oda kartpostalı.
        void EvOdaBitti(EvOdasi oda)
        {
            Ev.KutlamaVerildi(oda);
            if (evCocuk != null) Tween.LocalPositionY(evCocuk, 0f, 0.3f, 0.25f, Ease.OutQuad, cycles: 4, cycleMode: CycleMode.Yoyo, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Basari, 0.7f);
            Tween.Delay(this, 0.9f, a =>
            {
                if (a.evEkran == null) return;
                a.OdulGoster(KutuAcilisi.Tur.Hediye, Dil.F("ev.odaBitti", "{0} tamam!", oda.Ad), Dil.F("odul.ipucu", "+{0} ipucu", oda.ipucuOdulu > 0 ? oda.ipucuOdulu : OdaIpucu),
                    oda.ipucuOdulu > 0 ? oda.ipucuOdulu : OdaIpucu, 1, () => { if (a.evEkran != null) a.EvKartpostalAc(oda, true); });
            }, useUnscaledTime: true);
        }

        /// Odanın fotoğrafı (4:3, ortalı, arayüzsüz) çekilir; keçe kart üstünde beyaz kenarlı fotoğraf, başlık, mühür; Paylaş / Kapat.
        void EvKartpostalAc(EvOdasi oda, bool yeni)
        {
            if (evEkran == null || evKartpostal != null) return;
            var ay = AyEv; var eo = OdakOda; if (eo == null) return;
            evFoto = EvFotoCek(eo);
            evKartpostal = Tam("Kartpostal", evEkran);
            var kar = evKartpostal.gameObject.AddComponent<Image>(); kar.color = new Color(0.10f, 0.07f, 0.05f, 0f); kar.raycastTarget = true;
            Tween.Custom(kar, 0f, 0.78f, 0.3f, (k, v) => k.color = new Color(0.10f, 0.07f, 0.05f, v), useUnscaledTime: true);
            var kart = EvKece("Kart", evKartpostal, new Vector2(860, 930), Mekanik.KeceKrem, new Vector2(0.5f, 0.5f), new Vector2(0f, 90f), 40f);
            var kenar = Mekanik.Duz("Kenar", kart, new Vector2(780, 605), Color.white); kenar.anchoredPosition = new Vector2(0, 115);
            var res = new GameObject("Foto", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); res.transform.SetParent(kenar, false);
            res.texture = evFoto; res.raycastTarget = false; res.rectTransform.sizeDelta = new Vector2(744, 558);
            var bas = Mekanik.Yazi("Baslik", kart, new Vector2(780, 80), new Vector2(0f, -250f), 56, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, Dil.F("ev.kartpostalBaslik", "{0} tamamlandı!", oda.Ad));
            bas.fontStyle = FontStyles.Bold;
            Mekanik.Yazi("Tarih", kart, new Vector2(780, 50), new Vector2(0f, -318f), 34, ay != null ? ay.yaziKahve * 0.8f : Mekanik.KeceKahve, System.DateTime.Now.ToString("dd.MM.yyyy"));
            var muhur = Mekanik.Yazi("Muhur", kart, new Vector2(380, 90), new Vector2(205f, 345f), 60, new Color(0.80f, 0.16f, 0.14f), Dil.T("paylas.odaMuhur", "YENİ ODA!"));
            muhur.rectTransform.localEulerAngles = new Vector3(0, 0, 10f); muhur.fontStyle = FontStyles.Bold | FontStyles.UpperCase;
            muhur.outlineWidth = 0.22f; muhur.outlineColor = new Color32(255, 250, 240, 255);
            var pay = EvDugme("Paylas", evKartpostal, new Vector2(440, 140), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, new Vector2(0.5f, 0.5f), new Vector2(-235f, -500f), 60f,
                () => PaylasimKarti.OdaPaylas(evFoto, oda.Ad, oda.kimlik, ay != null ? ay.baslikYazi : null));
            pay.pivot = new Vector2(0.5f, 0.5f);
            if (EvS != null && EvS.kamera != null) EvSimgeKoy(pay, EvS.kamera, 58f, new Vector2(-140f, 0f), Color.white);
            Mekanik.Yazi("Yazi", pay, new Vector2(300, 90), new Vector2(30f, 0f), 50, Color.white, Dil.T("ev.paylas", "Paylaş"));
            var kap = EvDugme("Kapat", evKartpostal, new Vector2(400, 140), Mekanik.KeceKrem, new Vector2(0.5f, 0.5f), new Vector2(235f, -500f), 60f, EvKartpostalKapat);
            kap.pivot = new Vector2(0.5f, 0.5f);
            Mekanik.Yazi("Yazi", kap, new Vector2(360, 90), Vector2.zero, 50, Mekanik.KeceKahve, Dil.T("ev.kapat", "Kapat"));
            kart.localEulerAngles = new Vector3(0, 0, -9f);
            Tween.LocalRotation(kart, new Vector3(0, 0, -2.5f), 0.5f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(1.25f, 1.25f, 1f), Vector3.one, 0.45f, Ease.OutCubic, useUnscaledTime: true);
            Tween.Scale(pay, Vector3.zero, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.35f, useUnscaledTime: true);
            Tween.Scale(kap, Vector3.zero, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.45f, useUnscaledTime: true);
            Ses.Cal(yeni ? Ses.Tur.Konfeti : Ses.Tur.Zipla, 0.6f); Titresim.Cal(Titresim.Tur.Secim);
            if (yeni) Analiz.Olay("room_postcard", ("oda", oda.kimlik));
        }

        void EvKartpostalKapat()
        {
            if (evKartpostal == null) return;
            var k = evKartpostal; evKartpostal = null;
            var f = evFoto; evFoto = null;
            Tween.Scale(k, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(() => { if (k != null) Destroy(k.gameObject); if (f != null) { f.Release(); Destroy(f); } });
            Ses.Cal(Ses.Tur.Tik, 0.5f, 0.9f);
        }

        /// Odanın arayüzsüz 4:3 fotoğrafı: kamera kısa süre odayı ortalayıp tek kare çizer, sonra yerine döner.
        RenderTexture EvFotoCek(EvOda oda)
        {
            var rt = new RenderTexture(1024, 768, 24, RenderTextureFormat.ARGB32) { name = "EvFoto", antiAliasing = 2 };
            var t = evKam.transform; var p = t.position; var r = t.rotation; var m = evKam.projectionMatrix; float asp = evKam.aspect;
            evKam.ResetProjectionMatrix(); evKam.aspect = 4f / 3f;
            var yon = Quaternion.Euler(34f, -45f, 0f) * Vector3.forward;
            float ae = oda.En + 1.2f, ad = oda.Derin + 1.2f, rad = Mathf.Sqrt(ae * ae + ad * ad) * 0.5f * 0.85f;
            float yatay = Mathf.Atan(Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad) * evKam.aspect);
            float d = rad / Mathf.Sin(Mathf.Min(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad, yatay) * 0.9f);
            t.SetPositionAndRotation(oda.Merkez + Vector3.up * 0.6f - yon * d, Quaternion.LookRotation(yon));
            evKam.targetTexture = rt; evKam.Render(); evKam.targetTexture = null;
            t.SetPositionAndRotation(p, r); evKam.ResetAspect(); evKam.projectionMatrix = m;
            return rt;
        }
    }
}
