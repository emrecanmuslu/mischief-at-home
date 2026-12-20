using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası — Meta Ev Düzenle ekranı (tur 9 · A "Dikişli çekmece + üstten yüzen hap", Aşama 5):
    /// - Üst bar: Geri (genel görünüme), ortada oda adı + N/12 çubuğu, sağda yıldız sayacı + "+2★ ▶" reklam hapı.
    /// - Alt keçe çekmece: tutacak (dokununca 1 sıradan 2–3 sıralı ızgaraya büyür), sekmeler Mobilya · Süs · Duvar · Zemin ·
    ///   Şekil. Kart: eşya resmi + ad + yıldız fiyatı (alınmışsa "Odada" / "Koy"; çapa alınmadıysa kilit).
    /// - Eşya seçilince (ya da odadaki eşyaya dokununca) çekmece aşağı kayıp gizlenir; eşya odada (alınmamışsa yarı saydam) denenir,
    ///   üstünde yüzen keçe hap: ✕ vazgeç · ↻ döndür · 📦 envantere (odadaysa) · ✓ Al N★ / ✓ Tamam. Bitince çekmece geri gelir.
    /// - Şekil sekmesi: Tip A (ücretsiz) / B 10★ / C 15★ / D 20★ kat planları; önce oda o şekilde gösterilir, altta Al/Vazgeç.
    /// - Oda bitince (bütün eşyalar alınınca): kutu açılışıyla +2 ipucu, sonra oda kartpostalı (fotoğraf, paylaş).
    public partial class OyunAkisi
    {
        EvDuzenle duzen; bool evDuzenModu, cekmeceBuyuk; int sekilDeneme = -1, sekilEski;
        RectTransform evDuzenKok, evCekmece, katalogIcerik, evHap, evSekilBar, evBaslikCubuk, evBaslikDolgu;
        TMP_Text evBaslikAlt, evHapAlYazi, evSekilAlYazi; Image evHapYildiz, evSekilYildiz; RectTransform evHapAl, evHapKutu; ScrollRect katalogKaydir;
        EvKategori? evSekme = EvKategori.Mobilya; // null: Şekil sekmesi
        readonly List<(RectTransform kart, EvKategori? tur)> evSekmeler = new();
        readonly List<Texture2D> evPlanDokulari = new();
        const float CekmeceKucuk = 520f, CekmeceBuyuk = 1100f;

        // ===================================================== aç / kapat =====================================================
        /// Genel görünümden Düzenle'ye: aynı izometrik açıda kamera odaya yaklaşır, pano öğeleri kalkar, çekmece gelir.
        void EvDuzenleAc()
        {
            var o = OdakOda; if (o == null || !o.AcikOda || evDuzenModu) return;
            evDuzenModu = true; cekmeceBuyuk = false; sekilDeneme = -1;
            Ses.Cal(Ses.Tur.Kapak, 0.5f, 1.1f);
            Gotur(evPano, () => { if (evPano != null && evDuzenModu) evPano.gameObject.SetActive(false); });
            evDuzenKok = Tam("Duzen", evEkran); evDuzenKok.SetSiblingIndex(evUst.GetSiblingIndex()); // üst barın altında
            CekmeceKur(); HapKur(); SekilBarKur();
            EvDuzenleBagla();
            EvBaslikModu(true); EvDuzenBaslikYaz();
            evCekmece.anchoredPosition = new Vector2(0f, -CekmeceKucuk - 80f);
            Tween.UIAnchoredPositionY(evCekmece, 24f, 0.4f, Ease.OutBack, useUnscaledTime: true);
            EvCocukTasi();
        }

        void EvPanoyaDon()
        {
            if (!evDuzenModu) return;
            if (sekilDeneme >= 0) SekilVazgec();
            if (duzen != null) { if (duzen.Oturum) duzen.Vazgec(); Destroy(duzen); duzen = null; }
            if (evDuzenKok != null) { Destroy(evDuzenKok.gameObject); evDuzenKok = null; }
            evCekmece = null; katalogIcerik = null; evHap = null; evSekilBar = null;
            foreach (var t in evPlanDokulari) if (t != null) Destroy(t); evPlanDokulari.Clear();
            evDuzenModu = false;
            EvBaslikModu(false);
            evPano.gameObject.SetActive(true); Getir(evPano, 0.1f);
            EvPanoYaz();
        }

        /// Üst bar başlığı: genel görünümde "Evim", Düzenle'de oda adı + mini ilerleme çubuğu.
        void EvBaslikModu(bool oda)
        {
            if (evBaslikYazi == null) return;
            evBaslikCubuk.gameObject.SetActive(oda); evBaslikAlt.gameObject.SetActive(oda);
            evBaslikYazi.rectTransform.anchoredPosition = new Vector2(0f, oda ? 24f : 0f);
            evBaslikYazi.rectTransform.sizeDelta = new Vector2(390f, oda ? 48f : 64f);
            evBaslikYazi.fontSizeMax = oda ? 38 : 50;
            if (!oda) evBaslikYazi.text = Dil.T("ev.baslik", "Evim");
        }

        void EvDuzenBaslikYaz()
        {
            var o = OdakOda; if (o == null || evBaslikYazi == null || !evDuzenModu) return;
            int al = Ev.AlinanSayi(o.Oda), top = o.Oda.EsyaSayi;
            evBaslikYazi.text = o.Oda.Ad;
            EvCubukYaz(evBaslikDolgu, top > 0 ? al / (float)top : 0f);
            evBaslikAlt.text = Dil.F("ev.esyaSayi", "{0}/{1} eşya", al, top);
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
                Tween.UIAnchoredPositionY(evCekmece, var_ ? -(cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk) - 80f : 24f, 0.3f, var_ ? Ease.InBack : Ease.OutBack, useUnscaledTime: true);
            }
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
            var ay = AyEv;
            evCekmece = Mekanik.Kece("Cekmece", evDuzenKok, new Vector2(1000, CekmeceKucuk), Mekanik.KeceKrem, 46);
            evCekmece.anchorMin = new Vector2(0f, 0f); evCekmece.anchorMax = new Vector2(1f, 0f); evCekmece.pivot = new Vector2(0.5f, 0f);
            evCekmece.sizeDelta = new Vector2(-36f, CekmeceKucuk); evCekmece.anchoredPosition = new Vector2(0f, 24f);
            var kg = evCekmece.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true; // dokunuş dünyaya geçmesin
            // tutacak
            var tut = new GameObject("Tutacak", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>(); tut.SetParent(evCekmece, false);
            tut.anchorMin = tut.anchorMax = new Vector2(0.5f, 1f); tut.sizeDelta = new Vector2(320, 56); tut.anchoredPosition = new Vector2(0f, -26f);
            tut.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f);
            var cizgi = Mekanik.Kece("Cizgi", tut, new Vector2(130, 14), new Color(0.45f, 0.30f, 0.20f, 0.45f), 7, false, false); cizgi.anchoredPosition = Vector2.zero;
            tut.gameObject.AddComponent<Button>().onClick.AddListener(CekmeceBoyutDegis);
            // sekmeler
            evSekmeler.Clear();
            var sekRow = new GameObject("Sekmeler", typeof(RectTransform)).GetComponent<RectTransform>(); sekRow.SetParent(evCekmece, false);
            sekRow.anchorMin = new Vector2(0f, 1f); sekRow.anchorMax = new Vector2(1f, 1f); sekRow.pivot = new Vector2(0.5f, 1f);
            sekRow.offsetMin = new Vector2(24f, -130f); sekRow.offsetMax = new Vector2(-24f, -56f);
            var turler = new EvKategori?[] { EvKategori.Mobilya, EvKategori.Sus, EvKategori.Duvar, EvKategori.Zemin, null };
            for (int i = 0; i < turler.Length; i++)
            {
                var t = turler[i];
                var k = Mekanik.Kece("Sekme" + i, sekRow, new Vector2(100, 70), Mekanik.KeceKrem, 35);
                k.anchorMin = new Vector2(i / 5f, 0f); k.anchorMax = new Vector2((i + 1) / 5f, 1f); k.offsetMin = new Vector2(5f, 0f); k.offsetMax = new Vector2(-5f, 0f);
                var kk = k.GetComponent<Kece>(); if (kk != null) { kk.Kur(); if (kk.Govde != null) kk.Govde.raycastTarget = true; }
                var y = Mekanik.Yazi("Yazi", k, new Vector2(100, 56), Vector2.zero, 32, Mekanik.KeceKahve, SekmeAd(t));
                var yr = y.rectTransform; yr.anchorMin = Vector2.zero; yr.anchorMax = Vector2.one; yr.offsetMin = new Vector2(8f, 4f); yr.offsetMax = new Vector2(-8f, -4f);
                y.textWrappingMode = TextWrappingModes.NoWrap; y.fontSizeMin = 18;
                k.gameObject.AddComponent<Button>().onClick.AddListener(() => { evSekme = t; Ses.Cal(Ses.Tur.Tik, 0.45f, 1.05f); KatalogYenile(); });
                evSekmeler.Add((k, t));
            }
            // görünüm
            var vp = new GameObject("Gorunum", typeof(RectTransform), typeof(RectMask2D), typeof(Image)).GetComponent<RectTransform>();
            vp.SetParent(evCekmece, false); vp.anchorMin = Vector2.zero; vp.anchorMax = Vector2.one; vp.offsetMin = new Vector2(20f, 22f); vp.offsetMax = new Vector2(-20f, -142f);
            vp.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f);
            katalogIcerik = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>(); katalogIcerik.SetParent(vp, false);
            katalogKaydir = evCekmece.gameObject.AddComponent<ScrollRect>(); katalogKaydir.viewport = vp; katalogKaydir.content = katalogIcerik; katalogKaydir.movementType = ScrollRect.MovementType.Elastic;
            katalogKaydir.scrollSensitivity = 30f;
        }

        static string SekmeAd(EvKategori? t) => t switch
        {
            EvKategori.Mobilya => Dil.T("ev.sekmeMobilya", "Mobilya"),
            EvKategori.Sus => Dil.T("ev.sekmeSus", "Süs"),
            EvKategori.Duvar => Dil.T("ev.sekmeDuvar", "Duvar"),
            EvKategori.Zemin => Dil.T("ev.sekmeZemin", "Zemin"),
            _ => Dil.T("ev.sekmeSekil", "Şekil"),
        };

        void CekmeceBoyutDegis()
        {
            if (evCekmece == null) return;
            cekmeceBuyuk = !cekmeceBuyuk;
            Tween.UISizeDelta(evCekmece, new Vector2(evCekmece.sizeDelta.x, cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk), 0.3f, Ease.OutCubic, useUnscaledTime: true)
                .OnComplete(this, a => { var k = a.evCekmece != null ? a.evCekmece.GetComponent<Kece>() : null; if (k != null) k.Kur(); a.KatalogYenile(); });
            Ses.Cal(Ses.Tur.Kapak, 0.4f, cekmeceBuyuk ? 1.15f : 0.95f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
        }

        const float KartEn = 196f, KartBoy = 262f, KartAra = 16f;

        void KatalogYenile()
        {
            if (katalogIcerik == null) return;
            for (int i = katalogIcerik.childCount - 1; i >= 0; i--) Destroy(katalogIcerik.GetChild(i).gameObject);
            var ay = AyEv;
            foreach (var (k, t) in evSekmeler)
            {
                bool sec = t == evSekme; var kg = k.GetComponent<Kece>(); if (kg != null) kg.RenkAyarla(sec ? (ay != null ? ay.turuncu : Mekanik.KeceSari) : new Color(0.90f, 0.83f, 0.70f));
                var y = k.GetComponentInChildren<TMP_Text>(); if (y != null) y.color = sec ? Color.white : Mekanik.KeceKahve;
            }
            var o = OdakOda; if (o == null) return;
            var kartlar = new List<RectTransform>();
            if (evSekme == null) SekilKartlari(o, kartlar);
            else if (o.Oda.esyalar != null)
                foreach (var e in o.Oda.esyalar) if (e != null && e.kategori == evSekme.Value) kartlar.Add(EsyaKarti(o, e));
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
                    k.anchoredPosition = new Vector2(sol + (i % sutun) * (KartEn + KartAra), -8f - (i / sutun) * (KartBoy + KartAra));
                }
                int sira = (kartlar.Count + sutun - 1) / sutun;
                katalogIcerik.sizeDelta = new Vector2(0f, sira * (KartBoy + KartAra) + 8f); katalogIcerik.anchoredPosition = Vector2.zero;
            }
        }

        RectTransform EsyaKarti(EvOda o, EvEsyasi e)
        {
            var ay = AyEv;
            var k = Ev.Bul(o.Oda, e.kimlik); bool acik = Ev.Acik(o.Oda, e); bool yeter = Ev.Harcanabilir >= e.fiyat;
            Color renk = k != null ? (k.konuldu ? new Color(0.86f, 0.90f, 0.80f) : new Color(0.99f, 0.88f, 0.62f)) : acik ? new Color(1f, 0.97f, 0.90f) : new Color(0.84f, 0.80f, 0.75f);
            var kart = Mekanik.Kece("Kart_" + e.kimlik, katalogIcerik, new Vector2(KartEn, KartBoy), renk, 30);
            var kg = kart.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            if (e.resim != null) { var r = EvSimgeKoy(kart, e.resim, 150f, new Vector2(0f, 46f), acik || k != null ? Color.white : new Color(1f, 1f, 1f, 0.55f)); r.rectTransform.sizeDelta = new Vector2(170, 140); }
            var ad = Mekanik.Yazi("Ad", kart, new Vector2(KartEn - 20f, 56), new Vector2(0, -52), 27, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, e.Ad);
            ad.lineSpacing = -22f;
            // alt hap: fiyat / durum
            var hap = Mekanik.Kece("Durum", kart, new Vector2(KartEn - 40f, 50), k != null ? (k.konuldu ? new Color(0.55f, 0.72f, 0.60f) : (ay != null ? ay.hardal : Mekanik.KeceSari)) : new Color(0.98f, 0.92f, 0.78f), 25, false, false);
            hap.anchoredPosition = new Vector2(0f, -104f);
            if (k != null) Mekanik.Yazi("Yazi", hap, new Vector2(KartEn - 56f, 44), Vector2.zero, 28, Color.white, k.konuldu ? Dil.T("ev.odada", "Odada") : Dil.T("ev.envanter", "Koy"));
            else if (!acik)
            {
                if (EvS != null && EvS.kilit != null) EvSimgeKoy(hap, EvS.kilit, 34f, new Vector2(-50f, 0f), Mekanik.KeceKahve);
                Mekanik.Yazi("Yazi", hap, new Vector2(110, 44), new Vector2(14f, 0f), 26, Mekanik.KeceKahve, Dil.T("ev.kilitKisa", "Kilitli"));
            }
            else
            {
                Mekanik.Yazi("Yazi", hap, new Vector2(70, 44), new Vector2(-18f, 0f), 32, yeter ? (ay != null ? ay.yaziKahve : Mekanik.KeceKahve) : Mekanik.KeceKirmizi, e.fiyat.ToString());
                if (EvS != null && EvS.yildiz != null) EvSimgeKoy(hap, EvS.yildiz, 34f, new Vector2(28f, 1f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
            }
            if (e.capa && k == null) // çapa: "önce bu" işareti
            {
                var c = Mekanik.Kece("Capa", kart, new Vector2(140, 46), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, 23, false);
                c.anchorMin = c.anchorMax = new Vector2(0.5f, 1f); c.anchoredPosition = new Vector2(0f, -2f);
                var cy = Mekanik.Yazi("Yazi", c, new Vector2(132, 44), Vector2.zero, 26, Color.white, Dil.T("ev.onceBu", "Önce bu")); cy.margin = Vector4.zero; cy.textWrappingMode = TextWrappingModes.NoWrap;
            }
            if (k == null && acik && yeter) // alınabilir: kırmızı nokta
            {
                var n = Mekanik.Kece("Nokta", kart, new Vector2(26, 26), ay != null ? ay.kiremit : Mekanik.KeceKirmizi, 13, false, false);
                n.anchorMin = n.anchorMax = new Vector2(1f, 1f); n.anchoredPosition = new Vector2(-16f, -16f);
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
        void HapKur()
        {
            var ay = AyEv;
            evHap = Mekanik.Kece("Hap", evDuzenKok, new Vector2(560, 116), Mekanik.KeceKrem, 58);
            evHap.anchorMin = evHap.anchorMax = new Vector2(0.5f, 0.5f);
            var kg = evHap.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            var kapat = EvDugme("Vazgec", evHap, new Vector2(92, 92), new Color(0.93f, 0.86f, 0.74f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), 46f, () => { if (duzen != null) duzen.Vazgec(); });
            if (EvS != null && EvS.kapat != null) EvSimgeKoy(kapat, EvS.kapat, 48f, Vector2.zero, ay != null ? ay.kiremit : Mekanik.KeceKirmizi); else Mekanik.Yazi("Y", kapat, new Vector2(80, 80), Vector2.zero, 50, Mekanik.KeceKahve, "x");
            var don = EvDugme("Dondur", evHap, new Vector2(92, 92), new Color(0.93f, 0.86f, 0.74f), new Vector2(0f, 0.5f), new Vector2(118f, 0f), 46f, () => { if (duzen != null) duzen.Dondur(); });
            if (EvS != null && EvS.dondur != null) EvSimgeKoy(don, EvS.dondur, 50f, Vector2.zero, ay != null ? ay.yaziKahve : Mekanik.KeceKahve);
            evHapKutu = EvDugme("Envanter", evHap, new Vector2(92, 92), new Color(0.93f, 0.86f, 0.74f), new Vector2(0f, 0.5f), new Vector2(222f, 0f), 46f, () => { if (duzen != null) duzen.EnvantereAl(); });
            if (EvS != null && EvS.kutu != null) EvSimgeKoy(evHapKutu, EvS.kutu, 54f, Vector2.zero, Color.white);
            evHapAl = EvDugme("Onay", evHap, new Vector2(210, 92), ay != null ? ay.camgobegi : Mekanik.KeceYesil, new Vector2(1f, 0.5f), new Vector2(-14f, 0f), 46f, HapOnay);
            if (EvS != null && EvS.tik != null) EvSimgeKoy(evHapAl, EvS.tik, 42f, new Vector2(-72f, 0f), Color.white);
            evHapAlYazi = Mekanik.Yazi("Yazi", evHapAl, new Vector2(120, 70), new Vector2(22f, 0f), 34, Color.white, "");
            if (EvS != null && EvS.yildiz != null) evHapYildiz = EvSimgeKoy(evHapAl, EvS.yildiz, 38f, new Vector2(84f, 2f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
            evHap.gameObject.SetActive(false);
        }

        void HapOnay()
        {
            if (duzen == null) return;
            if (!duzen.Gecerli) { EvBildir(Dil.T("ev.buradaOlmaz", "Buraya sığmıyor: yeşil olan bir yere taşı")); }
            duzen.Onayla();
        }

        /// Hap içeriği: envanter düğmesi yalnız odadaki eşyada; onay "Al N★" (önizleme) ya da "Tamam".
        void HapYaz()
        {
            if (evHap == null || duzen == null) return;
            var e = duzen.SeciliEsya; if (e == null) return;
            bool yeni = duzen.Yeni;
            evHapKutu.gameObject.SetActive(!yeni);
            float en = yeni ? 14f + 92f + 12f + 92f + 12f + 230f + 14f : 14f + 92f + 12f + 92f + 12f + 92f + 12f + 200f + 14f;
            evHap.sizeDelta = new Vector2(en, 116f);
            evHapAl.sizeDelta = new Vector2(yeni ? 230f : 200f, 92f);
            var k = evHap.GetComponent<Kece>(); if (k != null) k.Kur(); var ka = evHapAl.GetComponent<Kece>(); if (ka != null) ka.Kur();
            evHapAlYazi.text = yeni ? Dil.F("ev.alFiyat", "Al {0}", e.fiyat) : Dil.T("ev.tamam", "Tamam");
            if (evHapYildiz != null) evHapYildiz.gameObject.SetActive(yeni);
            evHapAlYazi.rectTransform.anchoredPosition = new Vector2(yeni ? 8f : 22f, 0f);
        }

        /// Her kare (yalnız oturumda): hap eşyanın tepesinde, ekran içinde; onay rengi geçerliliğe göre.
        void EvHapGuncelle()
        {
            if (evHap == null || !evHap.gameObject.activeSelf || duzen == null || !duzen.Oturum) return;
            var ust = (RectTransform)evHap.parent;
            if (duzen.TepeEkran(out var ekran) && RectTransformUtility.ScreenPointToLocalPointInRectangle(ust, ekran, null, out var yerel))
            {
                var r = ust.rect; float yarim = evHap.sizeDelta.x * 0.5f;
                yerel.x = Mathf.Clamp(yerel.x, r.xMin + yarim + 20f, r.xMax - yarim - 20f);
                yerel.y = Mathf.Clamp(yerel.y + 130f, r.yMin + 200f, r.yMax - 380f); // eşyanın (halıda bile) üstünü kapatmasın
                evHap.anchoredPosition = Vector2.Lerp(evHap.anchoredPosition, yerel, evHap.localScale.x < 0.5f ? 1f : 0.35f);
            }
            var e = duzen.SeciliEsya;
            bool tamam = duzen.Gecerli && (!duzen.Yeni || (e != null && Ev.Harcanabilir >= e.fiyat));
            var kg = evHapAl.GetComponent<Kece>();
            var hedef = tamam ? (AyEv != null ? AyEv.camgobegi : Mekanik.KeceYesil) : new Color(0.70f, 0.66f, 0.62f);
            if (kg != null && kg.renk != hedef) kg.RenkAyarla(hedef);
        }

        // ===================================================== oda şekli =====================================================
        void SekilKartlari(EvOda o, List<RectTransform> kartlar)
        {
            var ay = AyEv;
            for (int i = 0; i < o.Oda.SekilSayi; i++)
            {
                var s = o.Oda.sekiller[i]; bool alindi = Ev.SekilAlindi(o.Oda, i), secili = o.Oda.SekilNo == i && sekilDeneme < 0;
                var kart = Mekanik.Kece("Sekil_" + i, katalogIcerik, new Vector2(KartEn, KartBoy), secili ? new Color(0.86f, 0.90f, 0.80f) : new Color(1f, 0.97f, 0.90f), 30);
                var kg = kart.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
                var plan = new GameObject("Plan", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); plan.transform.SetParent(kart, false);
                plan.texture = PlanDoku(o.Oda, i); plan.raycastTarget = false;
                var pr = plan.rectTransform; float oran = plan.texture.width / (float)plan.texture.height; pr.sizeDelta = oran > 1.2f ? new Vector2(160, 160 / oran) : new Vector2(130 * oran, 130); pr.anchoredPosition = new Vector2(0f, 48f);
                Mekanik.Yazi("Tip", kart, new Vector2(60, 40), new Vector2(-62f, 108f), 30, ay != null ? ay.turuncu : Mekanik.KeceKirmizi, ((char)('A' + i)).ToString());
                Mekanik.Yazi("Ad", kart, new Vector2(KartEn - 20f, 56), new Vector2(0, -52), 27, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, s.Ad).lineSpacing = -22f;
                var hap = Mekanik.Kece("Durum", kart, new Vector2(KartEn - 40f, 50), secili ? new Color(0.55f, 0.72f, 0.60f) : alindi ? (ay != null ? ay.hardal : Mekanik.KeceSari) : new Color(0.98f, 0.92f, 0.78f), 25, false, false);
                hap.anchoredPosition = new Vector2(0f, -104f);
                if (secili || alindi) Mekanik.Yazi("Yazi", hap, new Vector2(KartEn - 56f, 44), Vector2.zero, 28, Color.white, secili ? Dil.T("ev.sekilSecili", "Seçili") : Dil.T("ev.sekilSec", "Seç"));
                else
                {
                    Mekanik.Yazi("Yazi", hap, new Vector2(70, 44), new Vector2(-18f, 0f), 32, Ev.Harcanabilir >= s.fiyat ? (ay != null ? ay.yaziKahve : Mekanik.KeceKahve) : Mekanik.KeceKirmizi, s.fiyat.ToString());
                    if (EvS != null && EvS.yildiz != null) EvSimgeKoy(hap, EvS.yildiz, 34f, new Vector2(28f, 1f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
                }
                int no = i; var kartT = kart;
                var b = kart.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => { Tween.PunchScale(kartT, Vector3.one * -0.06f, 0.2f, 4, useUnscaledTime: true); SekilDene(no); });
                kartlar.Add(kart);
            }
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
            var o = OdakOda; if (o == null || duzen == null || duzen.Oturum) return;
            if (i == o.Oda.SekilNo) { EvBildir(Dil.T("ev.sekilZatenSecili", "Oda zaten bu şekilde")); return; }
            sekilEski = o.Oda.SekilNo; sekilDeneme = i;
            o.Oda.SekilNo = i;
            int sigmayan = EvOdaYenidenKur(false);
            Tween.StopAll(evCekmece);
            Tween.UIAnchoredPositionY(evCekmece, -(cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk) - 80f, 0.3f, Ease.InBack, useUnscaledTime: true);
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
            var o = OdakOda; if (o == null || sekilDeneme < 0) return;
            sekilDeneme = -1; o.Oda.SekilNo = sekilEski;
            EvOdaYenidenKur(false);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f);
            SekilBarKapat();
        }

        void SekilBarKapat()
        {
            if (evSekilBar != null) evSekilBar.gameObject.SetActive(false);
            if (evCekmece != null) { Tween.StopAll(evCekmece); Tween.UIAnchoredPositionY(evCekmece, 24f, 0.35f, Ease.OutBack, useUnscaledTime: true); }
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
            int sigmayan = 0;
            // sığmayan sayısı: kayıtta konulmuş ama kurulmamış eşyalar
            foreach (var y in Ev.Esyalar(o)) if (y.konuldu && !yeni.nesneler.ContainsKey(y.e)) sigmayan++;
            if (kalici && sigmayan > 0) { foreach (var y in new List<Ev.Yer>(Ev.Esyalar(o))) if (y.konuldu && !yeni.nesneler.ContainsKey(y.e)) Ev.Kaldir(o, y.e); }
            evOdalari[sira] = yeni; if (menuEv == eski) menuEv = yeni;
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
