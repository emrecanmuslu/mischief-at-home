using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası (2026-12-28, kullanıcı onaylı): galibiyet serisi (Seri) — "+10 sn" teklif kartının içeriği, bitiş panosunun
    /// seri bloğu ve ödülleri, kaza panosunda "seri bozuldu", mola uyarısı ve çıkışta bozulma, ana menüde seri rozeti.
    public partial class OyunAkisi
    {
        /// Seviye ilk kez mi oynanıyor (daha önce hiç bitmedi): seri yalnız bunlarda artar ya da bozulur.
        bool SeriIlkKez => seriTestIlk || (bolumNo >= 0 && YildizOku(bolumNo) <= 0);
        bool seriTestIlk; // yalnız editör test kancası (SeriTest): bitmiş seviyede de seri bloğu görünsün
        string SeriSeviye => Veri != null ? Veri.name : bolumNo.ToString();

        // ---------------- "+10 sn" teklif kartı ----------------
        TeklifKarti.EkSureBilgi EkSureBilgisi()
        {
            var b = new TeklifKarti.EkSureBilgi { sure = 5f, seri = Seri.Sayi, seriGoster = SeriIlkKez && Seri.Sayi >= 1 };
            if (yonetici != null && yonetici.AdimDurumu(out int t, out int n)) { b.adimTamam = t; b.adimToplam = n; }
            string hedef = yonetici != null ? yonetici.SimdikiHedef : null;
            var e = hedef != null ? Etkilesimli.Bul(hedef) : null;
            string ad = hedef != null ? EsyaBilgisi.AdYa(hedef, e != null ? e.name : null) : null;
            b.cumle = string.IsNullOrEmpty(ad) ? Dil.T("teklif.cumleGenel", "Çocuk hedefine çok yaklaştı!")
                : Dil.F("teklif.uzaniyor", "Çocuk {0} uzanıyor!", Dil.Turkce ? TrYonelme(ad) : ad);
            return b;
        }

        /// Türkçe yönelme hâli (yalnız Dil.Turkce iken): küçük harf, ünlü uyumu, kaynaştırma (y / tamlamada n), k-p-ç yumuşaması.
        /// "Vazo" → "vazoya", "Plastik bardak" → "plastik bardağa", "Çamaşır makinesi" → "çamaşır makinesine".
        static string TrYonelme(string ad)
        {
            var tr = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
            string s = ad.Trim().ToLower(tr); if (s.Length == 0) return s;
            int bosluk = s.LastIndexOf(' '); string son = bosluk >= 0 ? s.Substring(bosluk + 1) : s;
            const string unlu = "aeıioöuü", kalin = "aıou";
            char sonUnlu = 'e'; int unluSay = 0;
            foreach (char c in son) if (unlu.IndexOf(c) >= 0) { sonUnlu = c; unluSay++; }
            string ek = kalin.IndexOf(sonUnlu) >= 0 ? "a" : "e";
            char sonHarf = s[s.Length - 1];
            if (unlu.IndexOf(sonHarf) >= 0)
            {
                // tamlamanın iyelik eki (kutusu, makinesi, kapağı) → "n"; kök sözcük (kapı, ayı, saksı, halı) → "y"
                bool kok = son == "ayı" || son == "kapı" || son == "saksı" || son == "halı" || son == "kedi" || son == "ütü" || son == "kutu" || son == "tepsi";
                bool tamlama = bosluk >= 0 && "ıiuü".IndexOf(sonHarf) >= 0 && !kok;
                return s + (tamlama ? "n" : "y") + ek;
            }
            if (sonHarf == 'k' && s.Length > 1 && s[s.Length - 2] == 'n') return s.Substring(0, s.Length - 1) + "g" + ek; // renk → renge
            if (unluSay >= 2)
            {
                string govde = s.Substring(0, s.Length - 1);
                if (sonHarf == 'k') return govde + "ğ" + ek;
                if (sonHarf == 'p') return govde + "b" + ek;
                if (sonHarf == 'ç') return govde + "c" + ek;
            }
            return s + ek;
        }

        // ---------------- kaza: seri bozuldu ----------------
        RectTransform kazaSeriBlok; SeriAlevi kazaSeriAlev; TMP_Text kazaSeriBaslik, kazaSeriAlt;
        int kazaSeriKayip; // bu kazada bozulan seri (≥2 ise blok görünür)
        const float KazaSeriBoy = 150f;

        /// Kaza kesinleşti: ilk kez oynanan seviyede seri 0 olur (teklif reddedildi ya da hiç gelmedi; +10 sn izlenip kaza yine
        /// olduysa da). Eski seri ≥ 2 ise panoda yumuşak, tek satırlık bir "seri bozuldu" kutusu (ceza yok).
        void SeriKaza()
        {
            kazaSeriKayip = 0;
            if (SeriIlkKez)
            {
                int eski = Seri.Boz(SeriSeviye);
                if (eski >= 2) kazaSeriKayip = eski;
                if (eski > 0) Analiz.Olay("streak_lost", ("streak", eski), ("level_name", "sv" + (bolumNo + 1).ToString("00")));
            }
            if (kazaSeriKayip <= 0) { if (kazaSeriBlok != null) kazaSeriBlok.gameObject.SetActive(false); return; }
            if (kazaSeriBlok == null) KazaSeriKur();
            kazaSeriBlok.gameObject.SetActive(true);
            kazaSeriAlev.Kur(kazaSeriKayip, 104f, catlak: true);
            kazaSeriBaslik.text = Dil.F("seri.bozuldu", "Seri bozuldu: {0} → 0", kazaSeriKayip);
            kazaSeriAlt.text = Dil.F("seri.enIyi", "En iyi serin: {0}", Seri.EnIyi);
            kazaSeriBlok.localScale = Vector3.zero;
            Tween.Scale(kazaSeriBlok, Vector3.one, 0.4f, Ease.OutBack, startDelay: 0.45f, useUnscaledTime: true);
        }

        void KazaSeriKur()
        {
            const float W = 700f;
            kazaSeriBlok = Mekanik.Kece("SeriBozuldu", kazaPaneli, new Vector2(W, KazaSeriBoy), SeriAlevi.R("#F1E4CF"), 44, false, false);
            var ag = new GameObject("Alev", typeof(RectTransform)); ag.transform.SetParent(kazaSeriBlok, false);
            kazaSeriAlev = ag.AddComponent<SeriAlevi>();
            ((RectTransform)ag.transform).anchoredPosition = new Vector2(-W * 0.5f + 26f + 52f, 0f);
            float x0 = -W * 0.5f + 26f + 104f + 24f, w = W * 0.5f - 28f - x0;
            kazaSeriBaslik = Mekanik.Yazi("Baslik", kazaSeriBlok, new Vector2(w, 60f), new Vector2(x0 + w * 0.5f, 26f), 46, ArayuzAyarlari.Ornek != null ? ArayuzAyarlari.Ornek.yaziKahve : Mekanik.KeceKahve, "");
            kazaSeriBaslik.alignment = TextAlignmentOptions.MidlineLeft; kazaSeriBaslik.fontSizeMin = 26f; kazaSeriBaslik.textWrappingMode = TextWrappingModes.NoWrap;
            kazaSeriAlt = Mekanik.Yazi("Alt", kazaSeriBlok, new Vector2(w, 46f), new Vector2(x0 + w * 0.5f, -30f), 34, SeriAlevi.R("#6B5040"), "");
            kazaSeriAlt.alignment = TextAlignmentOptions.MidlineLeft; kazaSeriAlt.fontSizeMin = 22f; kazaSeriAlt.textWrappingMode = TextWrappingModes.NoWrap;
            var ay = ArayuzAyarlari.Ornek; if (ay != null && ay.govdeYazi != null) kazaSeriAlt.font = ay.govdeYazi;
        }

        /// Kaza panosu düzeninde seri kutusunun kapladığı ek boy (görünmüyorsa 0).
        float KazaSeriEk => kazaSeriBlok != null && kazaSeriBlok.gameObject.activeSelf ? KazaSeriBoy + 30f : 0f;

        // ---------------- mola: uyarı ve çıkışta bozulma ----------------
        RectTransform molaSeriUyari; TMP_Text molaSeriYazi;

        /// Mola açıldı: ilk kez oynanan seviyede seri ≥ 1 ise panonun altında kısa uyarı ("Çıkarsan serin bozulur").
        void SeriMolaUyari()
        {
            bool goster = SeriIlkKez && Seri.Sayi >= 1 && duraklatPaneli != null;
            if (!goster) { if (molaSeriUyari != null) molaSeriUyari.gameObject.SetActive(false); return; }
            if (molaSeriUyari == null)
            {
                molaSeriUyari = Mekanik.Kece("SeriUyari", duraklatPaneli, new Vector2(640f, 92f), SeriAlevi.R("#FCE6D3"), 46, false, false);
                var ag = new GameObject("Alev", typeof(RectTransform)); ag.transform.SetParent(molaSeriUyari, false);
                ag.AddComponent<SeriAlevi>();
                molaSeriYazi = Mekanik.Yazi("Yazi", molaSeriUyari, new Vector2(500f, 76f), new Vector2(40f, 0f), 38, SeriAlevi.R("#8E3A28"), "");
                molaSeriYazi.fontSizeMin = 24f; molaSeriYazi.textWrappingMode = TextWrappingModes.NoWrap;
            }
            molaSeriUyari.gameObject.SetActive(true);
            var alev = molaSeriUyari.GetComponentInChildren<SeriAlevi>(true);
            alev.Kur(Seri.Sayi, 64f, mini: true);
            molaSeriYazi.text = Dil.F("seri.molaUyari", "Çıkarsan {0} bölümlük serin bozulur", Seri.Sayi);
            float w = Mathf.Clamp(molaSeriYazi.GetPreferredValues(molaSeriYazi.text, 2000f, 76f).x, 200f, 680f);
            molaSeriYazi.rectTransform.sizeDelta = new Vector2(w, 76f);
            molaSeriUyari.sizeDelta = new Vector2(w + 64f + 70f, 92f);
            ((RectTransform)alev.transform).anchoredPosition = new Vector2(-molaSeriUyari.sizeDelta.x * 0.5f + 24f + 32f, 0f);
            molaSeriYazi.rectTransform.anchoredPosition = new Vector2(-molaSeriUyari.sizeDelta.x * 0.5f + 24f + 64f + 16f + w * 0.5f, 0f);
            // panonun alt kenarının hemen altında (düğmelerin düzenine dokunmaz)
            molaSeriUyari.anchoredPosition = new Vector2(0f, -duraklatPaneli.sizeDelta.y * 0.5f - 90f);
        }

        /// Mola'dan Baştan / Bölümler / Ana menü: ilk kez oynanan seviyede seri bozulur.
        void SeriMolaCikis()
        {
            if (!SeriIlkKez || Seri.Sayi < 1) return;
            int eski = Seri.Boz(SeriSeviye);
            Analiz.Olay("streak_lost", ("streak", eski), ("level_name", "sv" + (bolumNo + 1).ToString("00")), ("neden", "mola"));
        }

        // ---------------- bitiş panosu: seri bloğu ve ödül ----------------
        RectTransform bitisSeriBlok, bitisSeriArti, bitisSeriDolgu; SeriAlevi bitisSeriAlev;
        TMP_Text bitisSeriBaslik, bitisSeriOran;
        int seriOdulEsik; // bu bitişte kazanılan, henüz kutu açılışıyla gösterilmemiş ödül eşiği
        float bitisSeriCubukW;
        const float BitisSeriBoy = 132f;

        /// Bitiş: seviye ilk kez bitti ve kazasızsa seri +1. Pano uzamasın diye tek sıra (kullanıcı 2026-12-28): solda kademe alevi
        /// ve "+1", yanında "Seri N" ile sağda "8/10 · +1 ipucu", altında ince ilerleme çubuğu. Ödül anında oran yazısı "Ödül: …!" olur;
        /// ödül bitiş sırası bitince kutu açılışıyla verilir.
        void SeriBitis(bool ilkKez, Sequence sira, float t)
        {
            seriOdulEsik = 0;
            int eski = 0, yeni = 0, odul = 0;
            bool artti = ilkKez && Seri.Arttir(SeriSeviye, out eski, out yeni, out odul);
            if (!artti) { if (bitisSeriBlok != null) bitisSeriBlok.gameObject.SetActive(false); return; }
            seriOdulEsik = odul;
            Analiz.Olay("streak_up", ("streak", yeni));
            if (bitisSeriBlok == null) BitisSeriKur();
            bitisSeriBlok.gameObject.SetActive(true);
            bitisSeriAlev.Kur(yeni, 104f);
            bitisSeriBaslik.text = Dil.F("seri.baslik", "Seri {0}", yeni);
            int esik = odul > 0 ? odul : Seri.SonrakiEsik(yeni);
            bitisSeriOran.text = odul > 0 ? Dil.F("seri.odulAn", "Ödül: {0}!", TeklifKarti.OdulAdi(esik))
                : Dil.F("seri.oran", "{0}/{1} · {2}", Mathf.Min(yeni, esik), esik, TeklifKarti.OdulAdi(esik));
            float once = Mathf.Clamp01(eski / (float)esik), sonra = Mathf.Clamp01(yeni / (float)esik);
            SeriCubuk(once);
            bool kademeAtladi = Seri.Kademe(yeni) != Seri.Kademe(eski);
            bool maxIlk = eski < Seri.Max && yeni >= Seri.Max;
            bitisSeriBlok.localScale = Vector3.zero; bitisSeriArti.localScale = Vector3.zero;
            sira.Insert(t, Tween.Scale(bitisSeriBlok, Vector3.one, 0.4f, Ease.OutBack));
            sira.InsertCallback(t + 0.25f, () => { if (bitisSeriAlev != null) bitisSeriAlev.Zipla(kademeAtladi || yeni == 1); });
            sira.Insert(t + 0.35f, Tween.Scale(bitisSeriArti, Vector3.one, 0.35f, Ease.OutBack));
            sira.Insert(t + 0.45f, Tween.Custom(this, once, sonra, 0.55f, (a, x) => a.SeriCubuk(x), Ease.OutCubic));
            if (!kademeAtladi && yeni != 1) sira.InsertCallback(t + 0.3f, () => Ses.Cal(Ses.Tur.Tepki, 0.45f, 1.1f));
            if (maxIlk) sira.InsertCallback(t + 0.7f, () => { if (bitisSeriAlev != null) bitisSeriAlev.MaxKutla(); });
            if (odul > 0)
                sira.InsertCallback(t + 1.0f, () =>
                {
                    Ses.Cal(Ses.Tur.Isilti, 0.7f, 1.15f); Titresim.Cal(Titresim.Tur.Orta);
                    if (bitisSeriOran != null) Tween.PunchScale(bitisSeriOran.transform, Vector3.one * 0.25f, 0.4f, 7);
                });
        }

        void SeriCubuk(float o)
        {
            if (bitisSeriDolgu == null) return;
            float w = bitisSeriCubukW - 6f;
            bitisSeriDolgu.gameObject.SetActive(o > 0.001f);
            bitisSeriDolgu.sizeDelta = new Vector2(Mathf.Max(24f, w * o), bitisSeriDolgu.sizeDelta.y);
            bitisSeriDolgu.anchoredPosition = new Vector2(-w * 0.5f + bitisSeriDolgu.sizeDelta.x * 0.5f, 0f);
        }

        void BitisSeriKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            Color camgobegi = ay != null ? ay.camgobegi * 0.82f : SeriAlevi.R("#2F6F68"); camgobegi.a = 1f;
            const float W = 740f;
            bitisSeriBlok = Mekanik.Kece("SeriBlok", bitisPaneli, new Vector2(W, BitisSeriBoy), SeriAlevi.R("#F6D3B6"), 44, false, false);
            bitisSeriBlok.SetSiblingIndex(sandikSerit != null ? sandikSerit.GetSiblingIndex() : bitisPaneli.childCount - 1);
            var ag = new GameObject("Alev", typeof(RectTransform)); ag.transform.SetParent(bitisSeriBlok, false);
            bitisSeriAlev = ag.AddComponent<SeriAlevi>();
            float ax = -W * 0.5f + 22f + 52f;
            ((RectTransform)ag.transform).anchoredPosition = new Vector2(ax, 0f);
            bitisSeriArti = Mekanik.Kece("Arti", bitisSeriBlok, new Vector2(72f, 46f), camgobegi, 23, false, true); // alevin değil blokun çocuğu (Kur alevi yeniden kurar)
            bitisSeriArti.anchoredPosition = new Vector2(ax + 28f, 46f);
            Mekanik.Yazi("Yazi", bitisSeriArti, new Vector2(68f, 42f), new Vector2(0f, 2f), 32, Color.white, "+1").fontSizeMin = 18f;
            float x0 = -W * 0.5f + 22f + 104f + 26f, w = W * 0.5f - 26f - x0;
            bitisSeriCubukW = w;
            bitisSeriBaslik = Mekanik.Yazi("Baslik", bitisSeriBlok, new Vector2(w * 0.42f, 60f), new Vector2(x0 + w * 0.21f, 24f), 50, SeriAlevi.R("#8E3A28"), "");
            bitisSeriBaslik.alignment = TextAlignmentOptions.MidlineLeft; bitisSeriBaslik.fontSizeMin = 28f; bitisSeriBaslik.textWrappingMode = TextWrappingModes.NoWrap;
            bitisSeriOran = Mekanik.Yazi("Oran", bitisSeriBlok, new Vector2(w * 0.58f, 52f), new Vector2(x0 + w * 0.71f, 24f), 36, camgobegi, "");
            bitisSeriOran.alignment = TextAlignmentOptions.MidlineRight; bitisSeriOran.fontSizeMin = 22f; bitisSeriOran.textWrappingMode = TextWrappingModes.NoWrap;
            var yuva = Mekanik.Kece("Cubuk", bitisSeriBlok, new Vector2(w, 30f), SeriAlevi.R("#EED3BC"), 15, false, false);
            yuva.anchoredPosition = new Vector2(x0 + w * 0.5f, -30f);
            bitisSeriDolgu = Mekanik.Kece("Dolgu", yuva, new Vector2(w - 6f, 24f), SeriAlevi.R("#E07B39"), 12, false, false);
        }

        /// Bitiş sırası ve yıldız sandığı bitti: bu bitişte seri ödülü kazanıldıysa kutu açılışıyla verilir (20'de sandık: +3 ipucu;
        /// öbür eşiklerde +1 ipucu). Bitiş panosu kapandıysa ödül sessizce hesaba eklenir (kaybolmaz).
        void SeriOdulAc()
        {
            int esik = seriOdulEsik; seriOdulEsik = 0;
            if (esik <= 0) return;
            bool sandik = Seri.SandikEsigi(esik); int n = sandik ? Seri.SandikIpucu : 1;
            Analiz.Olay("streak_reward", ("streak", esik), ("ipucu", n));
            if (!bitisEkrani.gameObject.activeSelf || bitisKapaniyor || kutuAcilisi == null) { ipucu += n; IpucuKaydet(); return; }
            BitisDugmeleri(false);
            OdulGoster(sandik ? KutuAcilisi.Tur.Sandik : KutuAcilisi.Tur.Hediye,
                sandik ? Dil.T("seri.sandikBaslik", "Seri sandığı!") : Dil.F("seri.odulBaslik", "{0} bölümlük seri!", esik),
                Dil.F("odul.ipucu", "+{0} ipucu", n), n, sandik ? 3 : 1, () => BitisDugmeleri(true));
        }

        // ---------------- ana menü: seri şeridi (kullanıcı kararı 2026-12-28, MenuC maketi) ----------------
        RectTransform anaSeriSerit, anaSeriNoktaKap; SeriAlevi anaSeriAlev; TMP_Text anaSeriYazi;
        int anaSeriGosterilen = -1; // menüde en son gösterilen seri (dönüşte artmışsa kutlama)
        const float SeritW = 940f, SeritH = 150f, SeritAra = 22f, FlamaAltIlk = 570f, OynaUst = 545f, FlamaEnAz = 560f;
        Sprite anaAmpulSp, anaSandikSp; float flamaUstIlk;

        /// Yay ve dünya rozetinin altında, OYNA'nın üstünde keçe şerit: kademe alevi, "Seri N · K bölüm daha: ödül", ödüle kadarki
        /// sayı noktaları ve ödül simgesi. Seri 0 iken kısa davet (sönük kıvılcım). Flamalar alanı şerit kadar yukarıdan biter
        /// (AnaMenuFlamalar kendini sığdırır); alan çok kısalırsa (tablet oranı) şerit gizlenir ve eski yerleşim kalır.
        void SeriSeritYaz()
        {
            if (anaEkran == null || anaFlamalar == null) return;
            var fr = (RectTransform)anaFlamalar.transform;
            if (flamaUstIlk == 0f) flamaUstIlk = -fr.offsetMax.y;
            Canvas.ForceUpdateCanvases(); // ilk açılışta tuval boyu henüz güncellenmemiş olabilir
            float H = anaEkran.rect.height;
            // kısa ekranda Teklif tabelası ipin/son flamanın üstüne binmesin: flamalar tabelanın altından başlar
            float ustPay = flamaUstIlk;
            var tk = anaEkran.Find("TeklifRozeti") as RectTransform;
            if (tk != null && tk.gameObject.activeSelf) ustPay = Mathf.Max(ustPay, -tk.anchoredPosition.y + tk.sizeDelta.y * tk.pivot.y + 14f);
            float altPay = OynaUst + SeritAra + SeritH + 10f;
            bool sigar = H - altPay - ustPay >= FlamaEnAz;
            if (!sigar) { altPay = FlamaAltIlk; ustPay = Mathf.Min(ustPay, Mathf.Max(flamaUstIlk, H - FlamaAltIlk - FlamaEnAz)); }
            fr.offsetMin = new Vector2(fr.offsetMin.x, altPay); fr.offsetMax = new Vector2(fr.offsetMax.x, -ustPay);
            if (!sigar) { if (anaSeriSerit != null) anaSeriSerit.gameObject.SetActive(false); return; }
            if (anaSeriSerit == null) AnaSeriKur();
            anaSeriSerit.gameObject.SetActive(true);
            int n = Seri.Sayi;
            bool kutla = anaSeriGosterilen >= 0 && n > anaSeriGosterilen;
            bool kademeAtladi = kutla && Seri.Kademe(n) != Seri.Kademe(anaSeriGosterilen);
            anaSeriGosterilen = n;
            anaSeriAlev.Kur(n, 116f);
            for (int i = anaSeriNoktaKap.childCount - 1; i >= 0; i--) Destroy(anaSeriNoktaKap.GetChild(i).gameObject);
            const float x0 = -SeritW * 0.5f + 28f + 116f + 26f, tw = SeritW * 0.5f - 30f - x0;
            if (n <= 0)
            {
                anaSeriYazi.text = Dil.T("seri.davet", "Kazasız bitir, seri başlat!");
                anaSeriYazi.rectTransform.anchoredPosition = new Vector2(x0 + tw * 0.5f, 0f);
                anaSeriNoktaKap.gameObject.SetActive(false);
                return;
            }
            int esik = Seri.SonrakiEsik(n), once = Seri.OncekiEsik(n);
            string odulAd = TeklifKarti.OdulAdi(esik);
            anaSeriYazi.text = Dil.F("seri.serit", "Seri {0}", n) + " · <color=#2F6F68>" + Dil.F("teklif.seriKalan", "{0} bölüm daha: {1}", esik - n, odulAd) + "</color>";
            anaSeriYazi.rectTransform.anchoredPosition = new Vector2(x0 + tw * 0.5f, 32f);
            anaSeriNoktaKap.gameObject.SetActive(true);
            // noktalar: önceki eşikten sonrakine kadar (eşik dahil değil), sonda ödül simgesi
            int adet = Mathf.Max(0, esik - once - 1);
            const float simgeW = 76f, ara = 10f;
            float d = adet > 0 ? Mathf.Min(54f, (tw - simgeW - ara * adet) / adet) : 0f;
            float x = x0;
            RectTransform yeniNokta = null;
            for (int i = 0; i < adet; i++)
            {
                int no = once + 1 + i; bool dolu = no <= n;
                var nk = Mekanik.Kece("Nokta" + no, anaSeriNoktaKap, new Vector2(d, d), dolu ? SeriAlevi.R("#E07B39") : SeriAlevi.R("#F1E4CF"), d * 0.5f, !dolu, false);
                nk.anchoredPosition = new Vector2(x + d * 0.5f, 0f);
                var ny = Mekanik.Yazi("Sayi", nk, new Vector2(d, d), new Vector2(0f, 1f), Mathf.Min(28f, d * 0.52f), dolu ? Color.white : SeriAlevi.R("#8A6A4E"), no.ToString());
                ny.fontSizeMin = 12f; ny.textWrappingMode = TextWrappingModes.NoWrap;
                if (kutla && no == n) yeniNokta = nk;
                x += d + ara;
            }
            bool sandik = Seri.SandikEsigi(esik);
            var sk = Mekanik.Kece("Odul", anaSeriNoktaKap, new Vector2(simgeW, 56f), sandik ? SeriAlevi.R("#E0A93B") : SeriAlevi.R("#3E8E86"), 18f, false, false);
            sk.anchoredPosition = new Vector2(x + simgeW * 0.5f, 0f);
            var sp = sandik ? anaSandikSp : anaAmpulSp;
            if (sp != null)
            {
                var si = Mekanik.Duz("Simge", sk, sandik ? new Vector2(54f, 54f) : new Vector2(40f, 40f), Color.white);
                si.GetComponent<Image>().sprite = sp; si.GetComponent<Image>().preserveAspect = true;
            }
            // menüye dönüşte seri arttıysa: yeni nokta dolarak gelir, alev püf der (kademe atladıysa sesli zıplar)
            if (kutla)
            {
                if (yeniNokta != null)
                {
                    yeniNokta.localScale = Vector3.zero;
                    Tween.Scale(yeniNokta, Vector3.one, 0.45f, Ease.OutBack, startDelay: 0.55f, useUnscaledTime: true);
                    Tween.Delay(this, 0.6f, a => Ses.Cal(Ses.Tur.Tepki, 0.4f, 1.15f), useUnscaledTime: true);
                }
                Tween.Delay(this, 0.75f, a => { if (a.anaSeriAlev != null && a.anaSeriSerit.gameObject.activeInHierarchy) a.anaSeriAlev.Zipla(kademeAtladi); }, useUnscaledTime: true);
                Tween.PunchScale(anaSeriSerit, Vector3.one * 0.04f, 0.4f, 6, startDelay: 0.75f, useUnscaledTime: true);
            }
        }

        void AnaSeriKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            Color kahve = ay != null ? ay.yaziKahve : Mekanik.KeceKahve;
            anaSeriSerit = Mekanik.Kece("SeriSeridi", anaEkran, new Vector2(SeritW, SeritH), SeriAlevi.R("#FBF4E8"), 44f, true, true);
            anaSeriSerit.anchorMin = anaSeriSerit.anchorMax = new Vector2(0.5f, 0f);
            anaSeriSerit.anchoredPosition = new Vector2(0f, OynaUst + SeritAra + SeritH * 0.5f);
            anaSeriSerit.SetSiblingIndex(anaFlamalar.transform.GetSiblingIndex() + 1);
            var ag = new GameObject("Alev", typeof(RectTransform)); ag.transform.SetParent(anaSeriSerit, false);
            anaSeriAlev = ag.AddComponent<SeriAlevi>();
            ((RectTransform)ag.transform).anchoredPosition = new Vector2(-SeritW * 0.5f + 28f + 58f, 4f);
            const float x0 = -SeritW * 0.5f + 28f + 116f + 26f, tw = SeritW * 0.5f - 30f - x0;
            anaSeriYazi = Mekanik.Yazi("Yazi", anaSeriSerit, new Vector2(tw, 58f), new Vector2(x0 + tw * 0.5f, 32f), 42, kahve, "");
            anaSeriYazi.alignment = TextAlignmentOptions.MidlineLeft; anaSeriYazi.fontSizeMin = 24f; anaSeriYazi.textWrappingMode = TextWrappingModes.NoWrap;
            anaSeriYazi.richText = true;
            var nk = new GameObject("Noktalar", typeof(RectTransform)); anaSeriNoktaKap = (RectTransform)nk.transform;
            anaSeriNoktaKap.SetParent(anaSeriSerit, false); anaSeriNoktaKap.anchoredPosition = new Vector2(0f, -30f); anaSeriNoktaKap.sizeDelta = new Vector2(SeritW, 60f);
            var amp = anaIpucuDugmesi != null ? anaIpucuDugmesi.transform.Find("Ampul") : null;
            if (amp != null && amp.TryGetComponent<Image>(out var ai)) anaAmpulSp = ai.sprite;
            var sd = anaEkran.Find("SandikDugmesi/Simge");
            if (sd != null && sd.TryGetComponent<Image>(out var si)) anaSandikSp = si.sprite;
        }

#if UNITY_EDITOR
        /// Test kancası (yalnız editör, görsel doğrulama): "teklif" (seri n, 3/4 adım, uzun süre), "bitis" (açık seviyede bitiş;
        /// seri n-1'den n'e), "kaza" (seri n bozulur), "menu" (ana menü rozeti), "mola" (mola panosu uyarısı).
        public string SeriTest(string tur, int n, int enIyi = 0)
        {
            switch (tur)
            {
                case "teklif":
                    Seri.TestKur(n, enIyi);
                    TeklifKarti.Kapat();
                    TeklifKarti.AcEkSure(new TeklifKarti.EkSureBilgi { cumle = Dil.F("teklif.uzaniyor", "Çocuk {0} uzanıyor!", Dil.Turkce ? TrYonelme("Vazo") : "Vazo"), adimTamam = 3, adimToplam = 4, seri = n, seriGoster = true, sure = 600f }, _ => { });
                    return "teklif";
                case "teklifGercek":
                    Seri.TestKur(n, enIyi);
                    TeklifKarti.Kapat();
                    var b = EkSureBilgisi(); b.sure = 600f;
                    TeklifKarti.AcEkSure(b, _ => { });
                    return "teklifGercek " + b.cumle + " " + b.adimTamam + "/" + b.adimToplam + " seri=" + b.seriGoster;
                case "bitis":
                    Seri.TestKur(n - 1, enIyi);
                    seriTestIlk = true; Dokunma.Kilitli = true; BitisiGoster(3); seriTestIlk = false;
                    return "bitis";
                case "kaza":
                    Seri.TestKur(n, enIyi); seriTestIlk = true;
                    var v = Veri; if (v == null || v.kazalar == null || v.kazalar.Length == 0) return "kaza yok";
                    KazaGoster(v.kazalar[0]); seriTestIlk = false;
                    return "kaza";
                case "menu":
                    Seri.TestKur(n, enIyi);
                    if (anaEkran.gameObject.activeSelf) SeriSeritYaz(); else AnaEkranaDon();
                    return "menu";
                case "mola":
                    Seri.TestKur(n, enIyi);
                    Duraklat();
                    return "mola " + duraklatildi;
                case "tr":
                    var sb = new System.Text.StringBuilder();
                    foreach (var x in new[] { "Vazo", "Plastik bardak", "Çamaşır makinesi", "Kitaplık", "Oyuncak ayı", "Kurabiye kutusu", "Termos", "Uçurtma", "Küçük halı", "Davul bagetleri", "Anahtar", "Renk", "Kitap", "Ağaç" }) sb.Append(TrYonelme(x)).Append(", ");
                    return sb.ToString();
            }
            return "?";
        }
#endif
    }
}
