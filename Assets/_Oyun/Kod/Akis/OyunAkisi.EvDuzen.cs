using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası — Meta Ev Düzenle ekranı (tur 12, 2026-12-21; taslak Tasarim/UI_Taslaklar/tur12/evim_yeni.html):
    /// - Üst bar genel görünümle aynı; sol düğme Geri olur, başlık odanın adı, ilerleme hapı odanın eşyası.
    /// - Alt raf (genel görünümdeki kahve dikişli raf, daha yüksek): tutacak (dokununca ızgaraya büyür), ana menü alt düğmeleri
    ///   kalıbında 6 yuvarlak sekme + altında adı (Mobilya · Süs · Duvar · Zemin · Şekil · Kâğıt; seçili turuncu), yatay kaydırılan
    ///   krem keçe kartlar (resim, ad, durum hapı: n★ / pahalıysa kiremit / Odada / Koy / Kilitli; çapada "Önce bu" bandı,
    ///   alınabilir yenide kırmızı nokta).
    /// - Eşya denenirken (kart ya da odadaki eşyaya dokununca) raf iner; üstte not hapı ("Ad · sürükle"), altta başparmak bölgesinde
    ///   krem eylem çubuğu: ✕ kiremit · ↻ hardal · kutu mor (odadaki eşyada) · ✓ "Al N★"/"Tamam" çamgöbeği (geçersiz yerde ya da
    ///   yıldız yetmezse soluk kiremit). Şekil/Kâğıt denemesinde aynı çubuk: ✕ + ✓ "Al N★"/"Seç".
    /// - Yıldız yetmezse: kiremit not, sayaç sallanır, "Yıldız al" hapı belirir (dükkân).
    /// - Oda bitince: kutu açılışıyla +2 ipucu, sonra kartpostal (panolar kalıbında: başlık şeridi, kırmızı ✕, fotoğraf, Paylaş).
    public partial class OyunAkisi
    {
        EvDuzenle duzen; bool evDuzenModu, cekmeceBuyuk; int sekilDeneme = -1, sekilEski;
        RectTransform evDuzenKok, evCekmece, katalogIcerik, evEylem, evEylemDondur, evEylemKaldir, evEylemOnay, evYerNot;
        TMP_Text evEylemYazi, evYerNotYazi; Image evEylemYildiz, evEylemOnaySimge, evYerNotSimge; ScrollRect katalogKaydir;
        int evSekme; // 0–3: EvKategori (Mobilya, Süs, Duvar, Zemin), 4: Şekil, 5: Kâğıt (duvar deseni)
        const int SekmeSekil = 4, SekmeKagit = 5;
        string desenDeneme, desenEski; // Kâğıt sekmesinde denenen desen (null: deneme yok; "" = odanın rengi)
        bool Deneniyor => sekilDeneme >= 0 || desenDeneme != null;
        readonly List<(Kece kece, Image simge, TMP_Text yazi, int tur)> evSekmeler = new();
        readonly List<Texture2D> evPlanDokulari = new();
        const float CekmeceKucuk = 760f, CekmeceBuyuk = 1320f, CekmeceAlt = 110f; // görünen yükseklikler; raf ekran altının CekmeceAlt kadar altına uzar
        const float CekmeceAcikY = -CekmeceAlt;
        float CekmeceGizliY => -(cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk) - CekmeceAlt - 80f;
        const float EylemGizliY = -300f, EylemAcikY = 56f;
        float EvTuvalEn { get { var k = Mekanik.Katman; float w = k != null ? k.rect.width : 1080f; return w > 100f ? w : 1080f; } }
        float EylemEn => Mathf.Min(1000f, EvTuvalEn - 48f);

        // ===================================================== aç / kapat =====================================================
        /// Genel görünümden Düzenle'ye: kamera odaya yaklaşır, pano kalkar, raf yükselir.
        void EvDuzenleAc()
        {
            var o = OdakOda; if (o == null || !o.AcikOda || evDuzenModu) return;
            evDuzenModu = true; cekmeceBuyuk = false; sekilDeneme = -1; desenDeneme = null;
            Ses.Cal(Ses.Tur.Kapak, 0.5f, 1.1f);
            if (evBuyukNabiz.isAlive) { evBuyukNabiz.Stop(); evBuyukDugme.localScale = Vector3.one; }
            Gotur(evPano, () => { if (evPano != null && evDuzenModu) evPano.gameObject.SetActive(false); });
            evDuzenKok = Tam("Duzen", evEkran); evDuzenKok.SetSiblingIndex(evUst.GetSiblingIndex()); // üst barın altında
            CekmeceKur(); EylemKur(); YerNotKur();
            EvDuzenleBagla();
            EvUstYaz();
            evCekmece.anchoredPosition = new Vector2(0f, CekmeceGizliY);
            Tween.UIAnchoredPositionY(evCekmece, CekmeceAcikY, 0.45f, Ease.OutBack, useUnscaledTime: true);
            EvCocukTasi();
        }

        void EvPanoyaDon()
        {
            if (!evDuzenModu) return;
            if (Deneniyor) SekilVazgec();
            if (duzen != null) { if (duzen.Oturum) duzen.Vazgec(); Destroy(duzen); duzen = null; }
            if (evDuzenKok != null) { Destroy(evDuzenKok.gameObject); evDuzenKok = null; }
            evCekmece = null; katalogIcerik = null; evSekmeIcerik = null; evSekmeKaydir = null; evEylem = null; evYerNot = null;
            foreach (var t in evPlanDokulari) if (t != null) Destroy(t); evPlanDokulari.Clear();
            evDuzenModu = false;
            evPano.gameObject.SetActive(true); Getir(evPano, 0.1f);
            EvPanoYaz();
            Ses.Cal(Ses.Tur.Kapak, 0.4f, 0.9f);
        }

        void EvDuzenBaslikYaz() { if (evDuzenModu) EvUstYaz(); }

        /// Odaktaki açık odaya düzenleyici bağlanır.
        void EvDuzenleBagla()
        {
            if (duzen != null) { Destroy(duzen); duzen = null; }
            var o = OdakOda; if (o == null || !o.AcikOda) return;
            EvVarliklari.OdaHazirla(o.Oda); // katalogdan konacak eşyaların modelleri önden (Addressables, eşzamansız)
            duzen = o.gameObject.AddComponent<EvDuzenle>(); duzen.oda = o; duzen.kam = evKam;
            duzen.SatinAl = EvSatinAl;
            duzen.Secildi += OturumDegisti; duzen.Degisti += EvDuzenDegisti; duzen.Konuldu += EvCocukBak;
            duzen.EnvantereDondu += n => EvBildir(Dil.F("ev.envantereDondu", "{0} eşya envantere alındı", n));
            // şekil/kâğıt denerken, kartpostal/kutu/dükkân açıkken, dokunma kilidinde ya da köprünün sonunda dokunuş eşyaya gitmez
            duzen.Engel = () => Deneniyor || evKartpostal != null || Dokunma.Kilitli || KutuAcik || (dukkanPano != null && dukkanPano.Acik) || KopruOyna;
            KatalogYenile();
        }

        bool EvSatinAl(EvEsyasi e)
        {
            var o = OdakOda; if (o == null) return false;
            if (!Ev.Acik(o.Oda, e)) { EvBildir(Dil.F("ev.onceCapaAd", "Önce {0} al!", CapaAd(o.Oda)), true); return false; }
            if (Ev.Harcanabilir < e.fiyat) { EvYildizYetmez(e.fiyat - Ev.Harcanabilir); if (evEylemOnay != null) Salla(evEylemOnay); return false; }
            if (!Ev.Al(o.Oda, e)) return false;
            Ses.Cal(Ses.Tur.Odul, 0.55f, 1.1f); Titresim.Cal(Titresim.Tur.Secim);
            if (evYildizYazi != null) Tween.PunchScale(evYildizYazi.transform.parent, Vector3.one * 0.18f, 0.3f, 6, useUnscaledTime: true);
            return true;
        }

        static string CapaAd(EvOdasi o) { if (o.esyalar != null) foreach (var c in o.esyalar) if (c != null && c.capa) return c.Ad; return ""; }

        /// Eşyayı envantere al. Bitmiş oda bununla eksik kalırsa oyuncu bir kez uyarılır (oda bitmesi yerleştirmeye bağlı; ödül tekrar verilmez).
        void EvEnvantereAl()
        {
            if (duzen == null) return;
            var od = OdakOda; bool tam = od != null && Ev.Tamam(od.Oda);
            duzen.EnvantereAl();
            if (tam && !Ev.Tamam(od.Oda)) EvBildir(Dil.T("ev.odaEksik", "Odayı bitirmek için bütün eşyaları odaya yerleştir"));
        }

        void EvDuzenDegisti()
        {
            KatalogYenile(); EvUstYaz();
            var o = OdakOda; if (o == null) return;
            o.Isiklar(EvSaatFaz != 0, evKam.transform.rotation);
            EvLambaTepki(o);
            if (evIlerleme != null) Tween.PunchScale(evIlerleme, Vector3.one * 0.12f, 0.3f, 5, useUnscaledTime: true);
            if (Ev.KutlamaBekliyor(o.Oda)) EvOdaBitti(o.Oda);
        }

        /// Oturum başladı/bitti: raf iner/gelir, eylem çubuğu ve not belirir/kalkar.
        void OturumDegisti(string kimlik)
        {
            bool var_ = kimlik != null;
            RafGoster(!var_);
            if (var_) { var e = duzen != null ? duzen.SeciliEsya : null; EylemGoster(0); if (e != null) YerNotGoster(e.kategori == EvKategori.Duvar ? Dil.F("ev.yerlestirNotDuvar", "{0} · duvarda kaydır", e.Ad) : Dil.F("ev.surukleNot", "{0} · sürükle", e.Ad), EvS != null ? EvS.el : null); }
            else { EylemGizle(); YerNotGizle(); }
            // çocuk denenen eşyanın içinde kalmasın: oturum boyunca kenara çekilir (küçülerek), bitince boş yere döner
            if (evCocuk != null && OdakOda != null)
            {
                Tween.StopAll(evCocuk);
                if (var_) Tween.Scale(evCocuk, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true);
                else { EvCocukYerlestirBos(OdakOda); Tween.Scale(evCocuk, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true); }
            }
            if (!var_) KatalogYenile();
        }

        void RafGoster(bool ac)
        {
            if (evCekmece == null) return;
            Tween.StopAll(evCekmece);
            Tween.UIAnchoredPositionY(evCekmece, ac ? CekmeceAcikY : CekmeceGizliY, ac ? 0.4f : 0.3f, ac ? Ease.OutBack : Ease.InBack, useUnscaledTime: true);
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

        // ===================================================== raf (katalog) =====================================================
        void CekmeceKur()
        {
            Color krem = Ay(a => a.krem, Mekanik.KeceKrem), koyu = Ay(a => a.yaziKahve, Mekanik.KeceKahve);
            evCekmece = Mekanik.Kece("Raf", evDuzenKok, new Vector2(1000, CekmeceKucuk + CekmeceAlt), RafRenk, 90f);
            evCekmece.anchorMin = new Vector2(0f, 0f); evCekmece.anchorMax = new Vector2(1f, 0f); evCekmece.pivot = new Vector2(0.5f, 0f);
            evCekmece.sizeDelta = new Vector2(0f, CekmeceKucuk + CekmeceAlt); evCekmece.anchoredPosition = new Vector2(0f, CekmeceAcikY);
            var kg = evCekmece.GetComponent<Kece>(); if (kg != null) { kg.golgeKayma = -8f; kg.Kur(); if (kg.Govde != null) kg.Govde.raycastTarget = true; } // dokunuş dünyaya geçmesin
            // tutacak (krem çizgi; geniş dokunma alanı)
            var tut = new GameObject("Tutacak", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>(); tut.SetParent(evCekmece, false);
            tut.anchorMin = tut.anchorMax = new Vector2(0.5f, 1f); tut.sizeDelta = new Vector2(360, 76); tut.anchoredPosition = new Vector2(0f, -46f);
            tut.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f);
            var cizgi = Mekanik.Kece("Cizgi", tut, new Vector2(150, 16), new Color(krem.r, krem.g, krem.b, 0.6f), 8, false, false); cizgi.anchoredPosition = Vector2.zero;
            tut.gameObject.AddComponent<Button>().onClick.AddListener(CekmeceBoyutDegis);
            // sekmeler: ana menü alt düğmeleri gibi yuvarlak (126) + altında ad
            evSekmeler.Clear();
            var turler = new[] { 0, 1, 2, 3, SekmeSekil, SekmeKagit };
            // sekme şeridi (2026-12-26, kullanıcı bildirimi: sekmeler ekrandan taşıyordu): ekran içinde başlar/biter (iki yanda
            // ArayuzOlcu.Kenar); sığarsa eşit aralıklı, sığmazsa yatay parmakla kaydırılan ataletli şerit (SeritKaydir). Sekmeler
            // küçültülmez (dokunma alanı 166×190 ≥ 120); seçili sekme görünür alana kayar.
            float sk = ArayuzOlcu.Kenar;
            var sg = new GameObject("SekmeGorunum", typeof(RectTransform), typeof(RectMask2D), typeof(Image)).GetComponent<RectTransform>(); sg.SetParent(evCekmece, false);
            sg.anchorMin = new Vector2(0f, 1f); sg.anchorMax = new Vector2(1f, 1f); sg.pivot = new Vector2(0.5f, 1f);
            sg.sizeDelta = new Vector2(-2f * sk, 214f); sg.anchoredPosition = new Vector2(0f, -74f);
            sg.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f);
            sg.GetComponent<RectMask2D>().padding = new Vector4(0f, 0f, 0f, -8f); // seçili sekmenin büyümesi üstte kesilmesin
            evSekmeIcerik = new GameObject("Sekmeler", typeof(RectTransform)).GetComponent<RectTransform>(); evSekmeIcerik.SetParent(sg, false);
            evSekmeIcerik.anchorMin = new Vector2(0f, 0f); evSekmeIcerik.anchorMax = new Vector2(0f, 1f); evSekmeIcerik.pivot = new Vector2(0f, 0.5f);
            evSekmeKaydir = SeritKaydir.Kur(sg, evSekmeIcerik);
            var simgeler = EvS != null ? new[] { EvS.sekmeMobilya, EvS.sekmeSus, EvS.sekmeDuvar, EvS.sekmeZemin, EvS.sekmeSekil, EvS.sekmeKagit } : new Sprite[6];
            for (int i = 0; i < turler.Length; i++)
            {
                int t = turler[i];
                var kol = new GameObject("Sekme" + i, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>(); kol.SetParent(evSekmeIcerik, false);
                kol.anchorMin = kol.anchorMax = new Vector2(0f, 1f); kol.pivot = new Vector2(0.5f, 1f); kol.sizeDelta = new Vector2(SekmeEn, 190);
                kol.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f); // dokunma alanı (yuvarlak + ad)
                var d = Mekanik.Kece("Yuvarlak", kol, new Vector2(126, 126), krem, 63f, false);
                d.anchorMin = d.anchorMax = new Vector2(0.5f, 1f); d.anchoredPosition = new Vector2(0f, -63f);
                var sim = EvSimgeKoy(d, simgeler[i], 66f, Vector2.zero, koyu);
                var y = Mekanik.Yazi("Ad", kol, new Vector2(166, 46), new Vector2(0f, -71f), 31, krem, SekmeAd(t));
                y.textWrappingMode = TextWrappingModes.NoWrap; y.fontSizeMin = 18; y.margin = Vector4.zero;
                kol.gameObject.AddComponent<Button>().onClick.AddListener(() => { if (evSekme == t) return; evSekme = t; Ses.Cal(Ses.Tur.Tik, 0.45f, 1.05f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); Tween.PunchScale(d, Vector3.one * 0.1f, 0.25f, 5, useUnscaledTime: true); KatalogYenile(); });
                evSekmeler.Add((d.GetComponent<Kece>(), sim, y, t));
            }
            evSekmeKaydir.Yerlesim = SekmeDiz; SekmeDiz();
            // görünüm (kartlar): sekmelerin altından rafın görünen alt kenarına
            var vp = new GameObject("Gorunum", typeof(RectTransform), typeof(RectMask2D), typeof(Image)).GetComponent<RectTransform>();
            vp.SetParent(evCekmece, false); vp.anchorMin = Vector2.zero; vp.anchorMax = Vector2.one; vp.offsetMin = new Vector2(24f, CekmeceAlt + 30f); vp.offsetMax = new Vector2(-24f, -300f);
            vp.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f);
            vp.GetComponent<RectMask2D>().padding = new Vector4(0f, -10f, 0f, -40f); // kart gölgesi ve bantlar kesilmesin
            katalogIcerik = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>(); katalogIcerik.SetParent(vp, false);
            katalogKaydir = evCekmece.gameObject.AddComponent<ScrollRect>(); katalogKaydir.viewport = vp; katalogKaydir.content = katalogIcerik; katalogKaydir.movementType = ScrollRect.MovementType.Elastic;
            katalogKaydir.scrollSensitivity = 30f;
        }

        const float SekmeEn = 166f;
        RectTransform evSekmeIcerik; SeritKaydir evSekmeKaydir;

        /// Sekmeleri görünüm enine göre dizer: sığarsa eşit aralıklı ve şerit kilitli, sığmazsa kaydırılabilir şerit.
        void SekmeDiz()
        {
            if (evSekmeIcerik == null || evSekmeKaydir == null) return;
            float vw = ((RectTransform)evSekmeIcerik.parent).rect.width; int sn = evSekmeIcerik.childCount;
            bool sigar = sn * SekmeEn <= vw; float ara = (vw - sn * SekmeEn) / Mathf.Max(1, sn);
            if (!sigar)
            {
                // sığmıyorsa son görünen sekme yarım görünür (kaydırılabildiği belli olsun); kenarlar yumuşak solar
                int k = Mathf.Max(1, Mathf.FloorToInt(vw / (SekmeEn + 12f)));
                ara = Mathf.Max(12f, (vw - (k - 0.5f) * SekmeEn) / (k + 0.5f));
            }
            var mask = evSekmeIcerik.parent.GetComponent<RectMask2D>(); if (mask != null) mask.softness = new Vector2Int(sigar ? 0 : 36, 0);
            evSekmeIcerik.sizeDelta = new Vector2(sigar ? vw : sn * (SekmeEn + ara) + ara, 0f);
            for (int i = 0; i < sn; i++) ((RectTransform)evSekmeIcerik.GetChild(i)).anchoredPosition = new Vector2((sigar ? ara * 0.5f : ara) + SekmeEn * 0.5f + i * (SekmeEn + ara), -10f);
            evSekmeKaydir.StopMovement(); evSekmeKaydir.enabled = !sigar;
            if (sigar) evSekmeIcerik.anchoredPosition = Vector2.zero; else SekmeGoster(true);
        }

        /// Seçili sekme şeritte görünmüyorsa (kaydırılabilir şerit) görünür alana kayar.
        void SekmeGoster(bool hemen)
        {
            if (evSekmeKaydir == null || !evSekmeKaydir.enabled || evSekmeIcerik == null) return;
            RectTransform kol = null; foreach (var (k, _, _, t) in evSekmeler) if (t == evSekme && k != null) kol = (RectTransform)k.transform.parent;
            if (kol == null) return;
            float vw = ((RectTransform)evSekmeIcerik.parent).rect.width, x = evSekmeIcerik.anchoredPosition.x, cx = kol.anchoredPosition.x, pay = 20f;
            float sol = cx - SekmeEn * 0.5f - pay, sag = cx + SekmeEn * 0.5f + pay, hedef = x;
            if (sol + x < 0f) hedef = -sol; else if (sag + x > vw) hedef = vw - sag;
            hedef = Mathf.Clamp(hedef, Mathf.Min(0f, vw - evSekmeIcerik.rect.width), 0f);
            if (Mathf.Abs(hedef - x) > 0.5f) evSekmeKaydir.Konum(hedef, hemen);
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
            if (evCekmece == null || Deneniyor || duzen != null && duzen.Oturum) return;
            cekmeceBuyuk = !cekmeceBuyuk;
            Tween.UISizeDelta(evCekmece, new Vector2(evCekmece.sizeDelta.x, (cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk) + CekmeceAlt), 0.3f, Ease.OutCubic, useUnscaledTime: true)
                .OnComplete(this, a => { var k = a.evCekmece != null ? a.evCekmece.GetComponent<Kece>() : null; if (k != null) k.Kur(); a.KatalogYenile(); });
            Ses.Cal(Ses.Tur.Kapak, 0.4f, cekmeceBuyuk ? 1.15f : 0.95f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
        }

        const float KartEn = 286f, KartBoy = 350f, KartAra = 30f;

        void KatalogYenile()
        {
            if (katalogIcerik == null) return;
            for (int i = katalogIcerik.childCount - 1; i >= 0; i--) Destroy(katalogIcerik.GetChild(i).gameObject);
            Color krem = Ay(a => a.krem, Mekanik.KeceKrem), koyu = Ay(a => a.yaziKahve, Mekanik.KeceKahve);
            foreach (var (k, sim, y, t) in evSekmeler)
            {
                bool sec = t == evSekme;
                if (k != null) { k.RenkAyarla(sec ? Ay(a => a.turuncu, Mekanik.KeceSari) : krem); if (k.dikis != sec) { k.dikis = sec; k.Kur(); } k.transform.localScale = sec ? Vector3.one * 1.08f : Vector3.one; }
                if (sim != null) sim.color = sec ? Color.white : koyu;
                if (y != null) { var c = krem; c.a = sec ? 1f : 0.75f; y.color = c; }
            }
            SekmeGoster(false);
            foreach (var t in evPlanDokulari) if (t != null) Destroy(t); evPlanDokulari.Clear();
            var o = OdakOda; if (o == null) return;
            var kartlar = new List<RectTransform>();
            if (evSekme == SekmeSekil) SekilKartlari(o, kartlar);
            else if (evSekme == SekmeKagit) KagitKartlari(o, kartlar);
            else if (o.Oda.esyalar != null)
                foreach (var e in o.Oda.esyalar) if (e != null && (int)e.kategori == evSekme) kartlar.Add(EsyaKarti(o, e));
            // dizilim: küçük rafta tek sıra yatay kaydırma, büyükte ızgara dikey kaydırma
            var vp = (RectTransform)katalogIcerik.parent; float vpEn = vp.rect.width;
            if (kartlar.Count == 0)
            {
                var bos = Mekanik.Yazi("Bos", katalogIcerik, new Vector2(Mathf.Max(300f, vpEn - 60f), 200), Vector2.zero, 40, krem, Dil.T("ev.sekmeBos", "Bu odada bu türden eşya yok."));
                katalogIcerik.anchorMin = Vector2.zero; katalogIcerik.anchorMax = Vector2.one; katalogIcerik.offsetMin = katalogIcerik.offsetMax = Vector2.zero;
                var br = bos.rectTransform; br.anchorMin = br.anchorMax = new Vector2(0.5f, 0.5f); br.anchoredPosition = Vector2.zero;
                katalogKaydir.horizontal = katalogKaydir.vertical = false;
                return;
            }
            if (!cekmeceBuyuk)
            {
                katalogKaydir.horizontal = true; katalogKaydir.vertical = false;
                katalogIcerik.anchorMin = new Vector2(0f, 0f); katalogIcerik.anchorMax = new Vector2(0f, 1f); katalogIcerik.pivot = new Vector2(0f, 0.5f);
                float x = 20f;
                foreach (var k in kartlar) { k.anchorMin = k.anchorMax = new Vector2(0f, 0.5f); k.pivot = new Vector2(0f, 0.5f); k.anchoredPosition = new Vector2(x, 6f); x += KartEn + KartAra; }
                katalogIcerik.sizeDelta = new Vector2(Mathf.Max(0f, x - KartAra + 20f), 0f); katalogIcerik.anchoredPosition = Vector2.zero;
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
                    k.anchoredPosition = new Vector2(sol + (i % sutun) * (KartEn + KartAra), -30f - (i / sutun) * (KartBoy + KartAra));
                }
                int sira = (kartlar.Count + sutun - 1) / sutun;
                katalogIcerik.sizeDelta = new Vector2(0f, sira * (KartBoy + KartAra) + 30f); katalogIcerik.anchoredPosition = Vector2.zero;
            }
        }

        // kart renkleri: krem kart, odadaki eşya açık yeşil; fiyat hapı kum, pahalıysa pembe/kiremit
        static readonly Color KartRenk = new(1f, 0.98f, 0.94f), KartOdada = new(0.914f, 0.949f, 0.933f), FiyatZemin = new(0.949f, 0.886f, 0.761f),
            FiyatYazi = new(0.478f, 0.306f, 0.086f), PahaliZemin = new(0.933f, 0.851f, 0.831f), KilitZemin = new(0.90f, 0.87f, 0.83f);

        /// Kart iskeleti: krem keçe (dikişsiz, gölgeli, 286×350).
        RectTransform KartKur(string ad, Color renk)
        {
            var kart = Mekanik.Kece(ad, katalogIcerik, new Vector2(KartEn, KartBoy), renk, 44, false);
            var kg = kart.GetComponent<Kece>(); if (kg != null) { kg.golgeKayma = 9f; kg.Kur(); if (kg.Govde != null) kg.Govde.raycastTarget = true; }
            return kart;
        }

        /// Kartın alt hapı: yazıya (ve varsa yıldız/kilit simgesine) göre genişler, kartı taşmaz.
        void KartHap(RectTransform kart, Color zemin, Color yazi, string metin, Sprite simge, Color simgeRenk, bool simgeSolda)
        {
            var hap = Mekanik.Kece("Durum", kart, new Vector2(150, 62), zemin, 31, false, false);
            hap.anchoredPosition = new Vector2(0f, -KartBoy * 0.5f + 26f + 31f);
            var y = Mekanik.Yazi("Yazi", hap, new Vector2(240, 54), Vector2.zero, 40, yazi, metin);
            y.textWrappingMode = TextWrappingModes.NoWrap; y.fontSizeMin = 22; y.margin = Vector4.zero;
            float tw = Mathf.Min(Mathf.Ceil(MetinEn(y)), KartEn - 70f - (simge != null ? 54f : 0f));
            float se = simge != null ? 46f + 8f : 0f, en = Mathf.Min(KartEn - 24f, 26f + se + tw + 26f);
            hap.sizeDelta = new Vector2(en, 62f); var hk = hap.GetComponent<Kece>(); if (hk != null) hk.Kur();
            float x0 = -en * 0.5f + 26f;
            if (simge != null && simgeSolda) { EvSimgeKoy(hap, simge, 46f, new Vector2(x0 + 23f, 1f), simgeRenk); x0 += se; }
            y.rectTransform.sizeDelta = new Vector2(tw + 4f, 54f); y.rectTransform.anchoredPosition = new Vector2(x0 + tw * 0.5f, 0f); x0 += tw + 8f;
            if (simge != null && !simgeSolda) EvSimgeKoy(hap, simge, 46f, new Vector2(x0 + 23f, 1f), simgeRenk);
        }

        TMP_Text KartAd(RectTransform kart, string metin)
        {
            var ad = Mekanik.Yazi("Ad", kart, new Vector2(KartEn - 30f, 50), new Vector2(0, -36f), 36, Ay(a => a.yaziKahve, Mekanik.KeceKahve), metin);
            ad.textWrappingMode = TextWrappingModes.NoWrap; ad.fontSizeMin = 22; ad.overflowMode = TextOverflowModes.Ellipsis; ad.margin = Vector4.zero;
            return ad;
        }

        /// Hafif eğik keçe bant (kartın üst kenarından taşar).
        RectTransform KartBant(RectTransform kart, string metin, Color renk)
        {
            var c = Mekanik.Kece("Bant", kart, new Vector2(170, 48), renk, 12, false);
            c.anchorMin = c.anchorMax = new Vector2(0f, 1f); c.localEulerAngles = new Vector3(0, 0, -4f);
            var cy = Mekanik.Yazi("Yazi", c, new Vector2(240, 40), Vector2.zero, 30, Color.white, metin); cy.margin = Vector4.zero; cy.textWrappingMode = TextWrappingModes.NoWrap; cy.fontSizeMin = 18;
            float tw = Mathf.Min(MetinEn(cy), 210f); c.sizeDelta = new Vector2(tw + 40f, 48f); cy.rectTransform.sizeDelta = new Vector2(tw + 4f, 40f);
            c.anchoredPosition = new Vector2(24f + c.sizeDelta.x * 0.5f, 2f); c.GetComponent<Kece>().Kur();
            return c;
        }

        RectTransform EsyaKarti(EvOda o, EvEsyasi e)
        {
            var ay = AyEv; Color koyu = Ay(a => a.yaziKahve, Mekanik.KeceKahve);
            var k = Ev.Bul(o.Oda, e.kimlik); bool acik = Ev.Acik(o.Oda, e); bool yeter = Ev.Harcanabilir >= e.fiyat;
            var kart = KartKur("Kart_" + e.kimlik, k != null && k.konuldu ? KartOdada : KartRenk);
            if (e.resim != null) { var r = EvSimgeKoy(kart, e.resim, 150f, new Vector2(0f, 62f), acik || k != null ? (yeter || k != null ? Color.white : new Color(1f, 1f, 1f, 0.7f)) : new Color(1f, 1f, 1f, 0.5f)); r.rectTransform.sizeDelta = new Vector2(176, 150); }
            KartAd(kart, e.Ad);
            // alt hap: fiyat / durum
            if (k != null) KartHap(kart, k.konuldu ? Ay(a => a.camgobegi, Mekanik.KeceYesil) : Ay(a => a.mor, Mekanik.KeceKahve), Color.white,
                k.konuldu ? Dil.T("ev.odada", "Odada") : Dil.T("ev.envanter", "Koy"), k.konuldu && EvS != null ? EvS.tik : null, Color.white, false);
            else if (!acik) KartHap(kart, KilitZemin, koyu, Dil.T("ev.kilitKisa", "Kilitli"), EvS != null ? EvS.kilit : null, koyu, true);
            else KartHap(kart, yeter ? FiyatZemin : PahaliZemin, yeter ? FiyatYazi : Ay(a => a.kiremit, Mekanik.KeceKirmizi), e.fiyat.ToString(),
                EvS != null ? EvS.yildiz : null, Ay(a => a.yildizSari, Mekanik.KeceSari), false);
            if (e.capa && k == null) KartBant(kart, Dil.T("ev.onceBu", "Önce bu"), Ay(a => a.turuncu, Mekanik.KeceKirmizi));
            if (k == null && acik && yeter) // alınabilir yeni eşya: rozet kırmızısı nokta (sağ üst)
            {
                var n = Mekanik.Kece("Nokta", kart, new Vector2(34, 34), Ay(a => a.kiremit, Mekanik.KeceKirmizi), 17, false, false);
                n.anchorMin = n.anchorMax = new Vector2(1f, 1f); n.anchoredPosition = new Vector2(-34f, -34f);
            }
            var esya = e; var kartT = kart;
            var b = kart.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => KartTik(o, esya, kartT));
            return kart;
        }

        void KartTik(EvOda o, EvEsyasi e, RectTransform kart)
        {
            if (duzen == null || duzen.Mesgul || Deneniyor) return;
            Tween.PunchScale(kart, Vector3.one * -0.06f, 0.2f, 4, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.45f, 1.1f);
            var k = Ev.Bul(o.Oda, e.kimlik);
            if (k == null && !Ev.Acik(o.Oda, e)) { EvBildir(Dil.F("ev.onceCapaAd", "Önce {0} al!", CapaAd(o.Oda)), true); Salla(kart); return; }
            if (!duzen.Dene(e)) { EvBildir(Dil.T("ev.yerYok", "Odada yer yok: bir eşyayı kaldır ya da taşı"), true); Salla(kart); }
        }

        // ===================================================== eylem çubuğu =====================================================
        /// Başparmak bölgesinde krem keçe çubuk: ✕ (kiremit), ↻ (hardal), kutu (mor), ✓ onay hapı (çamgöbeği). Kip 0 eşya oturumu,
        /// kip 1 şekil/desen denemesi (yalnız ✕ ve ✓).
        void EylemKur()
        {
            evEylem = EvKece("Eylem", evDuzenKok, new Vector2(EylemEn, 220), Ay(a => a.krem, Mekanik.KeceKrem), new Vector2(0.5f, 0f), new Vector2(0f, EylemGizliY), 110f);
            var kg = evEylem.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            RectTransform Yuvarlak(string ad, Color renk, Sprite s, Color sr, UnityEngine.Events.UnityAction tik)
            {
                var d = EvDugme(ad, evEylem, new Vector2(156, 156), renk, new Vector2(0f, 0.5f), Vector2.zero, 78f, tik);
                d.pivot = new Vector2(0.5f, 0.5f); EvSimgeKoy(d, s, 72f, Vector2.zero, sr); return d;
            }
            Yuvarlak("Vazgec", Ay(a => a.kiremit, Mekanik.KeceKirmizi), EvS != null ? (EvS.iptal ?? EvS.kapat) : null, Color.white, () => { if (Deneniyor) SekilVazgec(); else if (duzen != null) duzen.Vazgec(); });
            evEylemDondur = Yuvarlak("Dondur", Ay(a => a.hardal, Mekanik.KeceSari), EvS != null ? (EvS.dondurInce ?? EvS.dondur) : null, new Color(0.353f, 0.227f, 0.063f), () => { if (duzen != null) duzen.Dondur(); });
            evEylemKaldir = Yuvarlak("Kaldir", Ay(a => a.mor, Mekanik.KeceKahve), EvS != null ? (EvS.kaldir ?? EvS.kutu) : null, Color.white, () => EvEnvantereAl());
            evEylemOnay = EvDugme("Onay", evEylem, new Vector2(420, 156), Ay(a => a.camgobegi, Mekanik.KeceYesil), new Vector2(1f, 0.5f), new Vector2(-32f, 0f), 78f, () => { if (Deneniyor) SekilOnay(); else HapOnay(); });
            evEylemOnay.pivot = new Vector2(1f, 0.5f);
            evEylemOnaySimge = EvSimgeKoy(evEylemOnay, EvS != null ? (EvS.onay ?? EvS.tik) : null, 62f, Vector2.zero, Color.white);
            evEylemYazi = Mekanik.Yazi("Yazi", evEylemOnay, new Vector2(300, 90), Vector2.zero, 62, Color.white, "");
            evEylemYazi.textWrappingMode = TextWrappingModes.NoWrap; evEylemYazi.fontSizeMin = 30; evEylemYazi.margin = Vector4.zero;
            evEylemYildiz = EvSimgeKoy(evEylemOnay, EvS != null ? EvS.yildiz : null, 56f, Vector2.zero, Color.white);
            evEylem.gameObject.SetActive(false);
        }

        /// Çubuğu içeriğe göre dizer ve alttan getirir.
        void EylemGoster(int kip)
        {
            if (evEylem == null) return;
            bool esya = kip == 0; var e = duzen != null ? duzen.SeciliEsya : null;
            evEylemDondur.gameObject.SetActive(esya);
            evEylemKaldir.gameObject.SetActive(esya && duzen != null && !duzen.Yeni);
            float x = 34f;
            foreach (Transform c in evEylem)
            {
                var r = c as RectTransform; if (r == null || r == evEylemOnay || !c.gameObject.activeSelf || c.GetComponent<Button>() == null) continue;
                r.anchoredPosition = new Vector2(x + 78f, 0f); x += 156f + 24f;
            }
            EylemYaz();
            if (!evEylem.gameObject.activeSelf)
            {
                evEylem.gameObject.SetActive(true); Tween.StopAll(evEylem);
                evEylem.anchoredPosition = new Vector2(0f, EylemGizliY);
                Tween.UIAnchoredPositionY(evEylem, EylemAcikY, 0.4f, Ease.OutBack, startDelay: 0.1f, useUnscaledTime: true);
            }
        }

        void EylemGizle()
        {
            if (evEylem == null || !evEylem.gameObject.activeSelf) return;
            Tween.StopAll(evEylem);
            Tween.UIAnchoredPositionY(evEylem, EylemGizliY, 0.25f, Ease.InBack, useUnscaledTime: true).OnComplete(evEylem, y => y.gameObject.SetActive(false));
        }

        /// Onay hapı yazısı: "Al N★" (alınmamış eşya / şekil / desen), "Tamam" (odadaki eşya), "Seç" (alınmış şekil / desen).
        void EylemYaz()
        {
            if (evEylemOnay == null) return;
            int fiyat = -1; string metin;
            var o = OdakOda;
            if (sekilDeneme >= 0 && o != null) { if (Ev.SekilAlindi(o.Oda, sekilDeneme)) metin = Dil.T("ev.sekilSec", "Seç"); else { fiyat = o.Oda.sekiller[sekilDeneme].fiyat; metin = Dil.F("ev.alFiyat", "Al {0}", fiyat); } }
            else if (desenDeneme != null) { if (Ev.DesenAlindi(desenDeneme)) metin = Dil.T("ev.sekilSec", "Seç"); else { var d = DuvarDesenListesi.Bul(desenDeneme); fiyat = d != null ? d.fiyat : 0; metin = Dil.F("ev.alFiyat", "Al {0}", fiyat); } }
            else { var e = duzen != null ? duzen.SeciliEsya : null; if (duzen != null && duzen.Yeni && e != null) { fiyat = e.fiyat; metin = Dil.F("ev.alFiyat", "Al {0}", fiyat); } else metin = Dil.T("ev.tamam", "Tamam"); }
            evEylemYazi.text = metin;
            evEylemYildiz.gameObject.SetActive(fiyat >= 0);
            float tw = Mathf.Min(Mathf.Ceil(MetinEn(evEylemYazi)), 330f), ye = fiyat >= 0 ? 56f + 8f : 0f;
            float sol = 34f; foreach (Transform c in evEylem) if (c != evEylemOnay && c.gameObject.activeSelf && c.GetComponent<Button>() != null) sol += 156f + 24f;
            float azami = EylemEn - sol - 32f, en = Mathf.Min(Mathf.Max(44f + 62f + 14f + tw + ye + 44f, 300f), azami); // dar ekranda azami üst sınır önce gelir
            tw = Mathf.Min(tw, en - (44f + 62f + 14f + ye + 44f)); // dar ekranda yazı küçülür, hap dışına çıkmaz
            evEylemOnay.sizeDelta = new Vector2(en, 156f); evEylemOnay.GetComponent<Kece>().Kur();
            float g = 62f + 14f + tw + ye, x0 = -en * 0.5f + (en - g) * 0.5f;
            evEylemOnaySimge.rectTransform.anchoredPosition = new Vector2(x0 + 31f, 0f); x0 += 62f + 14f;
            evEylemYazi.rectTransform.sizeDelta = new Vector2(tw + 4f, 90f); evEylemYazi.rectTransform.anchoredPosition = new Vector2(x0 + tw * 0.5f, 0f); x0 += tw + 8f;
            evEylemYildiz.rectTransform.anchoredPosition = new Vector2(x0 + 28f, 2f);
            evHapHedef = new Color(-1f, 0f, 0f);
        }

        Color evHapHedef;
        /// Her kare (yalnız eşya oturumunda): onay hapı geçerliliğe ve yıldıza göre çamgöbeği / soluk kiremit.
        void EvHapGuncelle()
        {
            if (evEylemOnay == null || !evDuzenModu || evEylem == null || !evEylem.gameObject.activeSelf) return;
            bool tamam;
            if (Deneniyor) { var o = OdakOda; int f = 0; if (sekilDeneme >= 0 && o != null && !Ev.SekilAlindi(o.Oda, sekilDeneme)) f = o.Oda.sekiller[sekilDeneme].fiyat; else if (desenDeneme != null && !Ev.DesenAlindi(desenDeneme)) { var d = DuvarDesenListesi.Bul(desenDeneme); f = d != null ? d.fiyat : 0; } tamam = Ev.Harcanabilir >= f; }
            else { if (duzen == null || !duzen.Oturum) return; var e = duzen.SeciliEsya; tamam = duzen.Gecerli && (!duzen.Yeni || (e != null && Ev.Harcanabilir >= e.fiyat)); }
            var hedef = tamam ? Ay(a => a.camgobegi, Mekanik.KeceYesil) : new Color(0.784f, 0.376f, 0.29f, 0.6f);
            if (hedef == evHapHedef) return;
            evHapHedef = hedef; evEylemOnay.GetComponent<Kece>().RenkAyarla(hedef);
        }

        void HapOnay()
        {
            if (duzen == null) return;
            if (!duzen.Gecerli) { EvBildir(Dil.T("ev.buradaOlmaz", "Buraya sığmıyor: yeşil olan bir yere taşı"), true); Salla(evEylemOnay); }
            duzen.Onayla();
        }

        // ===================================================== not hapı =====================================================
        /// Denenirken üstte (ilerleme hapının altında) krem not: simge + "Ad · sürükle" / desen ya da şekil adı. Yazıya göre genişler.
        void YerNotKur()
        {
            evYerNot = EvKece("YerNot", evDuzenKok, new Vector2(600, 92), Ay(a => a.krem, Mekanik.KeceKrem), new Vector2(0.5f, 1f), new Vector2(0f, -(EvUstAlt + 20f)), 46f);
            evYerNotSimge = EvSimgeKoy(evYerNot, null, 54f, Vector2.zero, Ay(a => a.yaziKahve, Mekanik.KeceKahve));
            evYerNotYazi = Mekanik.Yazi("Yazi", evYerNot, new Vector2(900, 70), Vector2.zero, 42, Ay(a => a.yaziKahve, Mekanik.KeceKahve), "");
            evYerNotYazi.textWrappingMode = TextWrappingModes.NoWrap; evYerNotYazi.fontSizeMin = 24; evYerNotYazi.margin = Vector4.zero;
            evYerNot.gameObject.SetActive(false);
        }

        void YerNotGoster(string metin, Sprite simge)
        {
            if (evYerNot == null) return;
            Tween.StopAll(evYerNot);
            evYerNotYazi.text = metin; evYerNotSimge.sprite = simge; evYerNotSimge.gameObject.SetActive(simge != null);
            evYerNotYazi.rectTransform.sizeDelta = new Vector2(900f, 70f);
            float se = simge != null ? 54f + 14f : 0f, tw = Mathf.Min(Mathf.Ceil(MetinEn(evYerNotYazi)), 860f, EvTuvalEn - 40f - 88f - se), en = 44f + se + tw + 44f; // hap tuvale sığar, yazı hap içinde kalır
            evYerNotYazi.rectTransform.sizeDelta = new Vector2(tw + 4f, 70f);
            evYerNot.anchoredPosition = new Vector2(0f, -(EvUstAlt + 20f));
            evYerNot.sizeDelta = new Vector2(en, 92f); evYerNot.GetComponent<Kece>().Kur();
            evYerNotSimge.rectTransform.anchoredPosition = new Vector2(-en * 0.5f + 44f + 27f, 0f);
            evYerNotYazi.rectTransform.anchoredPosition = new Vector2(-en * 0.5f + 44f + se + tw * 0.5f, 0f);
            evYerNot.gameObject.SetActive(true); evYerNot.localScale = new Vector3(1f, 0f, 1f);
            Tween.Scale(evYerNot, Vector3.one, 0.25f, Ease.OutBack, useUnscaledTime: true);
        }

        void YerNotGizle()
        {
            if (evYerNot == null || !evYerNot.gameObject.activeSelf) return;
            Tween.StopAll(evYerNot);
            Tween.Scale(evYerNot, new Vector3(1f, 0f, 1f), 0.15f, Ease.InBack, useUnscaledTime: true).OnComplete(evYerNot, n => n.gameObject.SetActive(false));
        }

        // ===================================================== oda şekli =====================================================
        void SekilKartlari(EvOda o, List<RectTransform> kartlar)
        {
            for (int i = 0; i < o.Oda.SekilSayi; i++)
            {
                var s = o.Oda.sekiller[i]; bool alindi = Ev.SekilAlindi(o.Oda, i), secili = o.Oda.SekilNo == i && sekilDeneme < 0;
                var kart = KartKur("Sekil_" + i, secili ? KartOdada : KartRenk);
                var plan = new GameObject("Plan", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); plan.transform.SetParent(kart, false);
                plan.texture = PlanDoku(o.Oda, i); plan.raycastTarget = false;
                var pr = plan.rectTransform; float oran = plan.texture.width / (float)plan.texture.height; pr.sizeDelta = oran > 1.2f ? new Vector2(180, 180 / oran) : new Vector2(150 * oran, 150); pr.anchoredPosition = new Vector2(0f, 62f);
                KartAd(kart, ((char)('A' + i)) + " · " + s.Ad);
                if (secili || alindi) KartHap(kart, secili ? Ay(a => a.camgobegi, Mekanik.KeceYesil) : Ay(a => a.hardal, Mekanik.KeceSari), Color.white,
                    secili ? Dil.T("ev.sekilSecili", "Seçili") : Dil.T("ev.sekilSec", "Seç"), secili && EvS != null ? EvS.tik : null, Color.white, false);
                else KartHap(kart, Ev.Harcanabilir >= s.fiyat ? FiyatZemin : PahaliZemin, Ev.Harcanabilir >= s.fiyat ? FiyatYazi : Ay(a => a.kiremit, Mekanik.KeceKirmizi),
                    s.fiyat.ToString(), EvS != null ? EvS.yildiz : null, Ay(a => a.yildizSari, Mekanik.KeceSari), false);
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
            if (l != null && l.desenler != null) foreach (var d in l.desenler) if (d != null) { kartlar.Add(DesenKarti(o, d)); EvVarliklari.DesenYukle(d.kimlik); } // önden eşzamansız: ilk denemede takılma yok
        }

        /// Desen kartı: keçe çerçevede desen resmi, ad, alt hap (Seçili / Seç / n★). d == null: odanın kendi rengi.
        RectTransform DesenKarti(EvOda o, DuvarDesen d)
        {
            string k = d != null ? d.kimlik : "";
            bool alindi = Ev.DesenAlindi(k), secili = (o.Oda.Desen ?? "") == k && desenDeneme == null;
            var kart = KartKur("Desen_" + (d != null ? d.kimlik : "oda"), secili ? KartOdada : KartRenk);
            var cer = Mekanik.Kece("Cerceve", kart, new Vector2(186, 156), new Color(0.86f, 0.80f, 0.70f), 22, false, false);
            cer.anchoredPosition = new Vector2(0f, 62f);
            var res = new GameObject("Resim", typeof(RectTransform), typeof(Image)).GetComponent<Image>(); res.transform.SetParent(cer, false);
            res.rectTransform.sizeDelta = new Vector2(170, 140); res.raycastTarget = false;
            if (d != null && d.kart != null) res.sprite = d.kart; else res.color = new Color(o.Oda.duvar.r, o.Oda.duvar.g, o.Oda.duvar.b, 1f);
            KartAd(kart, DuvarDesenListesi.Ad(k));
            int f = d != null ? d.fiyat : 0;
            if (secili || alindi) KartHap(kart, secili ? Ay(a => a.camgobegi, Mekanik.KeceYesil) : Ay(a => a.hardal, Mekanik.KeceSari), Color.white,
                secili ? Dil.T("ev.sekilSecili", "Seçili") : Dil.T("ev.sekilSec", "Seç"), secili && EvS != null ? EvS.tik : null, Color.white, false);
            else KartHap(kart, Ev.Harcanabilir >= f ? FiyatZemin : PahaliZemin, Ev.Harcanabilir >= f ? FiyatYazi : Ay(a => a.kiremit, Mekanik.KeceKirmizi),
                f.ToString(), EvS != null ? EvS.yildiz : null, Ay(a => a.yildizSari, Mekanik.KeceSari), false);
            var kartT = kart;
            var b = kart.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => { Tween.PunchScale(kartT, Vector3.one * -0.06f, 0.2f, 4, useUnscaledTime: true); DesenDene(k); });
            return kart;
        }

        /// Deseni dene: duvarlar o desenle boyanır (kayıt değişmez); raf iner, altta ✕ / ✓.
        void DesenDene(string k)
        {
            var o = OdakOda; if (o == null || duzen == null || duzen.Oturum || sekilDeneme >= 0) return;
            if (desenDeneme == null && k == (o.Oda.Desen ?? "")) { EvBildir(Dil.T("ev.desenZatenSecili", "Duvarlar zaten bu desende")); return; }
            if (desenDeneme == null) desenEski = o.Oda.Desen ?? "";
            desenDeneme = k;
            o.DesenBoya(k);
            Tween.PunchScale(o.transform, new Vector3(0.03f, 0.05f, 0.03f), 0.3f, 4, useUnscaledTime: true);
            RafGoster(false); EylemGoster(1);
            YerNotGoster(DuvarDesenListesi.Ad(k), EvS != null ? EvS.sekmeKagit : null);
            Ses.Cal(Ses.Tur.Kapak, 0.45f, 1.3f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f);
        }

        void DesenOnay()
        {
            var o = OdakOda; if (o == null || desenDeneme == null) return;
            string k = desenDeneme;
            if (!Ev.DesenAlindi(k))
            {
                var d = DuvarDesenListesi.Bul(k); int f = d != null ? d.fiyat : 0;
                if (Ev.Harcanabilir < f) { EvYildizYetmez(f - Ev.Harcanabilir); Salla(evEylemOnay); return; }
                if (!Ev.DesenAl(k)) return;
                Ses.Cal(Ses.Tur.Odul, 0.55f, 1.0f);
            }
            desenDeneme = null;
            Ev.DesenSec(o.Oda, k);
            o.DesenBoya(k);
            Titresim.Cal(Titresim.Tur.Secim);
            DenemeBitti();
        }

        void DesenVazgec()
        {
            var o = OdakOda; if (desenDeneme == null) return;
            desenDeneme = null;
            if (o != null) o.DesenBoya(o.Oda.Desen);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f);
            DenemeBitti();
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

        /// Şekli dene: oda o şekilde (kayıt değişmeden) yeniden kurulur; raf iner, altta ✕ / ✓.
        void SekilDene(int i)
        {
            var o = OdakOda; if (o == null || duzen == null || duzen.Oturum || desenDeneme != null) return;
            if (i == o.Oda.SekilNo) { EvBildir(Dil.T("ev.sekilZatenSecili", "Oda zaten bu şekilde")); return; }
            sekilEski = o.Oda.SekilNo; sekilDeneme = i;
            o.Oda.SekilNo = i;
            int sigmayan = EvOdaYenidenKur(false);
            RafGoster(false); EylemGoster(1);
            YerNotGoster(((char)('A' + i)) + " · " + o.Oda.sekiller[i].Ad, EvS != null ? EvS.sekmeSekil : null);
            Ses.Cal(Ses.Tur.Kapak, 0.5f, 1.2f);
            if (sigmayan > 0) EvBildir(Dil.F("ev.sekilSigmazKisa", "{0} eşya sığmıyor: alırsan envantere döner", sigmayan), true);
        }

        void SekilOnay()
        {
            if (desenDeneme != null) { DesenOnay(); return; }
            var o = OdakOda; if (o == null || sekilDeneme < 0) return;
            int i = sekilDeneme;
            if (!Ev.SekilAlindi(o.Oda, i))
            {
                int f = o.Oda.sekiller[i].fiyat;
                if (Ev.Harcanabilir < f) { EvYildizYetmez(f - Ev.Harcanabilir); Salla(evEylemOnay); return; }
                if (!Ev.SekilAl(o.Oda, i)) return;
                Ses.Cal(Ses.Tur.Odul, 0.55f, 1.0f);
            }
            sekilDeneme = -1;
            Ev.SekilSec(o.Oda, i);
            int donen = EvOdaYenidenKur(true);
            Titresim.Cal(Titresim.Tur.Secim);
            if (donen > 0) EvBildir(Dil.F("ev.envantereDondu", "{0} eşya envantere alındı", donen));
            DenemeBitti();
        }

        void SekilVazgec()
        {
            if (desenDeneme != null) { DesenVazgec(); return; }
            var o = OdakOda; if (o == null || sekilDeneme < 0) return;
            sekilDeneme = -1; o.Oda.SekilNo = sekilEski;
            EvOdaYenidenKur(false);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f);
            DenemeBitti();
        }

        void DenemeBitti()
        {
            EylemGizle(); YerNotGizle(); RafGoster(true);
            KatalogYenile(); EvUstYaz();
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
            evOdalari[sira] = yeni; EvAdaYerlestir(yeni, sira); // keçe tablaya oturur, tabla yeni şekle göre
            int sigmayan = 0;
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
        string evKutlanan; // kutlaması sürmekte olan oda (0,9 sn içinde ikinci değişiklik ikinci kutlama açmaz)
        void EvOdaBitti(EvOdasi oda)
        {
            if (evKutlanan == oda.kimlik) return;
            evKutlanan = oda.kimlik;
            if (evCocuk != null) { Tween.StopAll(evCocuk); var lp = evCocuk.localPosition; lp.y = 0f; evCocuk.localPosition = lp; Tween.LocalPositionY(evCocuk, 0f, 0.3f, 0.25f, Ease.OutQuad, cycles: 4, cycleMode: CycleMode.Yoyo, useUnscaledTime: true); }
            Ses.Cal(Ses.Tur.Basari, 0.7f);
            int n = oda.ipucuOdulu > 0 ? oda.ipucuOdulu : OdaIpucu;
            Tween.Delay(this, 0.9f, a =>
            {
                a.evKutlanan = null;
                if (!Ev.KutlamaBekliyor(oda)) return;
                Ev.KutlamaVerildi(oda); // ödül verilirken yazılır: arada çıkılsa da ödül yanmaz
                if (a.evEkran == null) { a.ipucu += n; a.IpucuKaydet(); if (a.ipucuSayisi != null) a.ipucuSayisi.text = a.ipucu.ToString(); return; } // Evim kapandı: ödül sessizce verilir
                a.OdulGoster(KutuAcilisi.Tur.Hediye, Dil.F("ev.odaBitti", "{0} tamam!", oda.Ad), Dil.F("odul.ipucu", "+{0} ipucu", n),
                    n, 1, () => { if (a.evEkran != null) a.EvKartpostalAc(oda, true); });
            }, useUnscaledTime: true);
        }

        /// Kartpostal (yıldız dükkânı / Ayarlar panolarının kalıbı): karartma, krem keçe pano, üstte çamgöbeği başlık şeridi (oda adı),
        /// sağ üstte kırmızı yuvarlak ✕; içinde beyaz kenarlı, hafif eğik fotoğraf + tarih, köşede bant (yeni: YENİ ODA!, sonra: TAMAM!),
        /// altta turuncu Paylaş.
        void EvKartpostalAc(EvOdasi oda, bool yeni)
        {
            if (evEkran == null || evKartpostal != null) return;
            // fotoğraf tamamlanan odadan (arada başka odaya geçilmiş olsa da)
            var ay = AyEv; EvOda eo = null; foreach (var e in evOdalari) if (e != null && e.Oda == oda) { eo = e; break; }
            if (eo == null || !eo.AcikOda) eo = OdakOda; if (eo == null) return;
            evFoto = EvFotoCek(eo);
            evKartpostal = Tam("Kartpostal", evEkran);
            var kar = evKartpostal.gameObject.AddComponent<Image>(); kar.color = new Color(0.16f, 0.10f, 0.06f, 0f); kar.raycastTarget = true;
            Tween.Custom(kar, 0f, 0.72f, 0.3f, (k, v) => k.color = new Color(0.16f, 0.10f, 0.06f, v), useUnscaledTime: true);
            var pano = EvKece("Pano", evKartpostal, new Vector2(900, 1180), Ay(a => a.krem, Mekanik.KeceKrem), new Vector2(0.5f, 0.5f), new Vector2(0f, -30f), 70f);
            var kenar = Mekanik.Duz("Kenar", pano, new Vector2(772, 680), Color.white); kenar.anchoredPosition = new Vector2(0, 110); kenar.localEulerAngles = new Vector3(0, 0, -2.5f);
            var res = new GameObject("Foto", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); res.transform.SetParent(kenar, false);
            res.texture = evFoto; res.raycastTarget = false; res.rectTransform.sizeDelta = new Vector2(720, 540); res.rectTransform.anchoredPosition = new Vector2(0f, 44f);
            Mekanik.Yazi("Tarih", kenar, new Vector2(700, 56), new Vector2(0f, -296f), 40, Ay(a => a.yaziKahve, Mekanik.KeceKahve) * 0.8f, System.DateTime.Now.ToString("dd.MM.yyyy"));
            // bant (fotoğrafın sağ üst köşesi)
            var bant = Mekanik.Kece("Bant", pano, new Vector2(300, 78), yeni ? Ay(a => a.kiremit, Mekanik.KeceKirmizi) : Ay(a => a.hardal, Mekanik.KeceSari), 14f, false);
            bant.anchoredPosition = new Vector2(250f, 440f); bant.localEulerAngles = new Vector3(0, 0, 8f);
            var by = Mekanik.Yazi("Yazi", bant, new Vector2(400, 62), Vector2.zero, 46, Color.white, yeni ? Dil.T("paylas.odaMuhur", "YENİ ODA!") : Dil.T("yas.tamam", "TAMAM") + "!");
            by.textWrappingMode = TextWrappingModes.NoWrap; by.margin = Vector4.zero; by.fontSizeMin = 26; by.characterSpacing = 4f;
            float bt = Mathf.Min(MetinEn(by), 380f); bant.sizeDelta = new Vector2(bt + 70f, 78f); by.rectTransform.sizeDelta = new Vector2(bt + 4f, 62f); bant.GetComponent<Kece>().Kur();
            // Paylaş (panonun altında, başparmak bölgesinde)
            var pay = EvDugme("Paylas", pano, new Vector2(560, 160), Ay(a => a.turuncu, Mekanik.KeceKirmizi), new Vector2(0.5f, 0f), new Vector2(0f, 80f), 80f,
                () => PaylasimKarti.OdaPaylas(evFoto, oda.Ad, oda.kimlik, ay != null ? ay.baslikYazi : null, yeni));
            if (!PaylasimKarti.Acik) pay.gameObject.SetActive(false); // 13 altında paylaşım yok (A3d yayın uyumluluğu)
            var py = Mekanik.Yazi("Yazi", pay, new Vector2(360, 100), new Vector2(40f, 0f), 66, Color.white, Dil.T("ev.paylas", "Paylaş"));
            py.textWrappingMode = TextWrappingModes.NoWrap; py.margin = Vector4.zero; py.fontSizeMin = 34;
            float pt = Mathf.Min(MetinEn(py), 360f), pg = 74f + 20f + pt;
            if (EvS != null && EvS.kamera != null) EvSimgeKoy(pay, EvS.kamera, 74f, new Vector2(-pg * 0.5f + 37f, 0f), Color.white);
            py.rectTransform.sizeDelta = new Vector2(pt + 4f, 100f); py.rectTransform.anchoredPosition = new Vector2(-pg * 0.5f + 94f + pt * 0.5f, 0f);
            // başlık şeridi (oda adı) + kapat
            var serit = EvKece("Serit", evKartpostal, new Vector2(640, 150), Ay(a => a.camgobegi, Mekanik.KeceYesil), new Vector2(0.5f, 0.5f), new Vector2(0f, 560f), 75f);
            var sy = Mekanik.Yazi("Yazi", serit, new Vector2(560, 110), Vector2.zero, 76, Color.white, oda.Ad); sy.textWrappingMode = TextWrappingModes.NoWrap; sy.fontSizeMin = 38; sy.margin = Vector4.zero;
            var kap = EvDugme("Kapat", evKartpostal, new Vector2(130, 130), Ay(a => a.kiremit, Mekanik.KeceKirmizi), new Vector2(0.5f, 0.5f), new Vector2(410f, 520f), 65f, EvKartpostalKapat);
            kap.pivot = new Vector2(0.5f, 0.5f);
            EvSimgeKoy(kap, EvS != null ? EvS.kapat : null, 60f, Vector2.zero, Color.white);
            // giriş: pano büyüyerek gelir, fotoğraf "takılır", bant ve düğmeler sırayla
            pano.localScale = Vector3.one * 0.8f; Tween.Scale(pano, Vector3.one, 0.45f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(serit, Vector3.zero, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.15f, useUnscaledTime: true);
            Tween.Scale(kap, Vector3.zero, Vector3.one, 0.3f, Ease.OutBack, startDelay: 0.3f, useUnscaledTime: true);
            Tween.LocalRotation(kenar, new Vector3(0, 0, -9f), new Vector3(0, 0, -2.5f), 0.55f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(bant, Vector3.zero, Vector3.one, 0.3f, Ease.OutBack, startDelay: 0.45f, useUnscaledTime: true);
            Tween.Scale(pay, Vector3.zero, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.4f, useUnscaledTime: true);
            Ses.Cal(yeni ? Ses.Tur.Konfeti : Ses.Tur.Zipla, 0.6f); Titresim.Cal(Titresim.Tur.Secim);
            if (yeni) Analiz.Olay("room_postcard", ("oda", oda.kimlik));
        }

        /// hemen: Evim kapanıyor (pano bu kare yok edilir; fotoğraf dokusu animasyonu beklemeden bırakılır).
        void EvKartpostalKapat() => EvKartpostalKapat(false);
        void EvKartpostalKapat(bool hemen)
        {
            if (evKartpostal == null) { if (evFoto != null) { evFoto.Release(); Destroy(evFoto); evFoto = null; } return; }
            var k = evKartpostal; evKartpostal = null;
            var f = evFoto; evFoto = null;
            if (hemen) { Destroy(k.gameObject); if (f != null) { f.Release(); Destroy(f); } return; }
            Tween.Scale(k, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(() => { if (k != null) Destroy(k.gameObject); if (f != null) { f.Release(); Destroy(f); } });
            Ses.Cal(Ses.Tur.Tik, 0.5f, 0.9f);
        }

        /// Odanın arayüzsüz 4:3 fotoğrafı: kamera kısa süre odayı ortalayıp tek kare çizer, sonra yerine döner.
        RenderTexture EvFotoCek(EvOda oda)
        {
            var rt = new RenderTexture(1024, 768, 24, RenderTextureFormat.ARGB32) { name = "EvFoto", antiAliasing = 2 };
            var ada = oda.transform.parent; bool adaKapali = ada != null && !ada.gameObject.activeSelf; if (adaKapali) ada.gameObject.SetActive(true); // karuselde gizli tabla
            var t = evKam.transform; var p = t.position; var r = t.rotation; var m = evKam.projectionMatrix;
            evKam.ResetProjectionMatrix(); evKam.aspect = 4f / 3f;
            var yon = Quaternion.Euler(34f, -45f, 0f) * Vector3.forward;
            float ae = oda.En + 1.6f, ad = oda.Derin + 1.6f, rad = Mathf.Sqrt(ae * ae + ad * ad) * 0.5f * 0.85f;
            float yatay = Mathf.Atan(Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad) * evKam.aspect);
            float d = rad / Mathf.Sin(Mathf.Min(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad, yatay) * 0.9f);
            t.SetPositionAndRotation(oda.Merkez + Vector3.up * 0.5f - yon * d, Quaternion.LookRotation(yon));
            EvGokUydur(); // keçe pano 4:3 fotoğraf kadrajını da tam kaplar
            evKam.targetTexture = rt; evKam.Render(); evKam.targetTexture = null;
            t.SetPositionAndRotation(p, r); evKam.ResetAspect(); evKam.projectionMatrix = m; EvGokUydur();
            if (adaKapali) ada.gameObject.SetActive(false);
            return rt;
        }
    }
}
