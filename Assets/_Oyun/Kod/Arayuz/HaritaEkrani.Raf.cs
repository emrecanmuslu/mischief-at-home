using System;
using System.Collections;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Bölümler ekranında dünyalar arası geçiş (tur10 · C "Alt rafta dünya kartları", kullanıcı seçimi 2026-12-21).
    /// Üstteki sekme şeridi kalktı; altta keçe raf (HaritaRafi) var. Kart oturunca DunyaSec çağrılır, bölüm yolları yatay kayar
    /// (eski çıkar, yeni girer; yalnız yol kaplarının x konumu değişir, iç kaydırma koduna dokunulmaz). Kilitli dünya sisli önizleme
    /// + tabela; dünya bitince bir kez kutlama (TAMAM şeridi, raf kayar, kilit düşer, sis dağılır, konfeti, pankart, "Hadi git!").
    /// Update yok: her şey olay ve tween ile.
    /// </summary>
    public partial class HaritaEkrani
    {
        [Header("Dünya rafı (tur10 · C, 2026-12-21)")]
        public HaritaRafi raf;
        public Metin[] dunyaAd;
        public Color[] dunyaRenk;
        public Color kartKilitRengi = new(0.69f, 0.65f, 0.61f);
        [Tooltip("Kilitli dünyanın sisi (içinde tabela)")] public CanvasGroup sis;
        public RectTransform tabela, tabelaCubuk;
        public TMP_Text tabelaAd, tabelaYazi, tabelaSayi, tabelaAlt;
        public GameObject tabelaIlerleme;
        public RectTransform pankart;
        public TMP_Text pankartAlt;
        public KeceDugme siradaki;
        public RectTransform siradakiOk;
        public KeceKonfeti konfeti;

        /// En son kutlanan (açılışı gösterilen) dünya; bu an her dünya için bir kez.
        const string KKutlanan = "harita.dunyaKutlanan";
        const float KartCubuk = 180f, TabelaCubuk = 540f;

        Func<int, int> yildizOku;
        Tween gecis, sisTw, tabelaTw, siradakiTw, siradakiBekle, pankartTw;
        Coroutine kutlamaRutin;
        bool rafBagli, siradakiAcik; int kutlamaDunya = -1;
        /// Bir sonraki Goster'de açılacak dünya (ana menüde flamaya dokunuş, 2026-12-21); -1: kaldığın dünya. Kilitliyse yok sayılır;
        /// bekleyen dünya kutlaması varsa kutlama önce gelir (sonunda zaten yeni dünyada durur).
        [System.NonSerialized] public int istenenDunya = -1;
        RectTransform gecisEski;

        void RafBagla()
        {
            if (rafBagli) return; rafBagli = true;
            if (raf != null)
            {
                raf.Oturdu += w => DunyaGec(w, true);
                raf.Dokunuldu += KartDokunuldu;
                for (int w = 0; w < raf.kartlar.Length; w++) { int no = w; if (raf.kartlar[w].git != null) raf.kartlar[w].git.tiklandi.AddListener(() => HadiGit(no)); }
            }
            if (siradaki != null) { siradaki.tiklandi.AddListener(SiradakineDon); siradaki.gameObject.SetActive(false); }
            if (kaydirma != null) kaydirma.onValueChanged.AddListener(_ => SiradakiDenetle());
            if (pankart != null) pankart.gameObject.SetActive(false);
            if (sis != null) sis.gameObject.SetActive(false);
        }

        void RafDur()
        {
            if (kutlamaRutin != null) { StopCoroutine(kutlamaRutin); kutlamaRutin = null; }
            KutlamaBitir();
            GecisBitir();
            sisTw.Stop(); tabelaTw.Stop(); siradakiTw.Stop(); siradakiBekle.Stop(); pankartTw.Stop();
            if (siradaki != null) siradaki.gameObject.SetActive(false); siradakiAcik = false;
            if (pankart != null) pankart.gameObject.SetActive(false);
        }

        /// Yeni dünya geçişi (kullanıcı kararı 2026-12-27: "yeni dünyaya geçince bölümler ekranında yeni dünya sekmesine geçilsin"):
        /// 'sonraki' seviye, açılış anı henüz görülmemiş yeni bir dünyanın ilk seviyesi mi. Öyleyse bitişteki Devam sonraki bölümü
        /// başlatmaz, Bölümler ekranını açar; kutlama (kilit düşer, raf yeni dünyaya kayar) orada oynar, ilk bölüme oyuncu dokunur.
        public bool YeniDunyaGecisi(int acik, int sonraki)
        {
            if (dunyaIlk == null || dunyaAdet == null) return false;
            // DunyaBul dünya içeriği yüklenince çalışır (harita hiç açılmadıysa 0 döner): burada yalnız seri alanlar okunur
            int w = 0;
            for (int i = Mathf.Min(dunyaIlk.Length, dunyaAdet.Length) - 1; i >= 0; i--) if (dunyaAdet[i] > 0 && acik >= dunyaIlk[i]) { w = i; break; }
            return w > 0 && w > Kayit.GetInt(KKutlanan, 0) && dunyaAdet[w] > 0 && sonraki == dunyaIlk[w];
        }

        /// Goster'in sonu: kartları doldurur, rafı kaldığın dünyaya koyar; yeni açılmış dünya varsa kutlamayı başlatır.
        void RafGoster(int acik)
        {
            RafDur();
            int w = DunyaBul(acik);
            int iste = istenenDunya; istenenDunya = -1;
            KartlariDoldur();
            int kutlanan = Kayit.GetInt(KKutlanan, 0);
            seciliDunya = -1;
            if (raf != null && w > 0 && w > kutlanan && dunyaAdet[w] > 0 && isActiveAndEnabled)
            {
                // dünya bitti anı: önce biten dünya görünür, yeni dünyanın kartı henüz kilitli
                raf.Git(w - 1, false, false);
                DunyaSec(w - 1, -1);
                SisAyarla(-1, false);
                KartDoldur(w, true);
                kutlamaRutin = StartCoroutine(Kutlama(w));
                return;
            }
            if (iste >= 0 && iste < DunyaSayisi && !DunyaKilitli(iste)) w = iste;
            if (raf != null) raf.Git(w, false, false);
            DunyaSec(w, w == DunyaBul(acik) ? acik : -1);
            SisAyarla(DunyaKilitli(w) ? w : -1, false);
            SiradakiSonra();
        }

        // ---------------- kartlar ----------------

        void KartlariDoldur()
        {
            if (raf == null) return;
            for (int w = 0; w < raf.kartlar.Length && w < DunyaSayisi; w++) KartDoldur(w, DunyaKilitli(w));
        }

        (int bitti, int yildiz) DunyaIlerleme(int w)
        {
            int b = 0, y = 0;
            if (yildizOku == null || w < 0 || w >= DunyaSayisi) return (0, 0);
            for (int i = dunyaIlk[w]; i < dunyaIlk[w] + dunyaAdet[w]; i++) { int s = yildizOku(i); y += s; if (s > 0) b++; }
            return (b, y);
        }

        string DunyaAdi(int w) => dunyaAd != null && w >= 0 && w < dunyaAd.Length && dunyaAd[w] != null ? dunyaAd[w].ToString() : (w + 1).ToString();

        void KartDoldur(int w, bool kilit)
        {
            var k = raf.kartlar[w];
            int adet = dunyaAdet[w];
            var (bitti, yil) = DunyaIlerleme(w);
            k.govde.RenkAyarla(kilit ? kartKilitRengi : dunyaRenk[w]);
            k.ust.text = Dil.F("harita.dunyaNo", "DÜNYA {0}", w + 1);
            k.kilit.gameObject.SetActive(kilit);
            k.kilit.anchoredPosition = KilitYeri; k.kilit.localEulerAngles = Vector3.zero; k.kilit.localScale = Vector3.one;
            k.ilerleme.SetActive(!kilit);
            k.durumYazi.gameObject.SetActive(kilit);
            k.git.gameObject.SetActive(false); k.git.NabizAyarla(false);
            if (k.parilti != null) k.parilti.gameObject.SetActive(false);
            k.tamam.gameObject.SetActive(!kilit && adet > 0 && bitti >= adet);
            k.tamam.localScale = Vector3.one;
            if (kilit)
            {
                if (adet == 0 || w == 0) k.durumYazi.text = Dil.T("harita.dunyaYakinda", "Bu dünya yakında geliyor!");
                else
                {
                    var (ob, _) = DunyaIlerleme(w - 1);
                    k.durumYazi.text = Dil.F("harita.kartKilit", "{0} bitince açılır · {1}/{2}", DunyaAdi(w - 1), ob, dunyaAdet[w - 1]);
                }
            }
            else
            {
                k.yildizYazi.text = $"{yil}/{adet * 3}";
                k.bolumYazi.text = $"{bitti}/{adet}";
                CubukAyarla(k.cubukDolu, adet > 0 ? (float)bitti / adet : 0f, KartCubuk);
            }
        }

        /// Kartın kilit rozetinin yeri (amblemin sağ altı; SahneKurucu.Harita ile aynı).
        public static readonly Vector2 KilitYeri = new(-136f, 22f);

        static void CubukAyarla(RectTransform dolu, float oran, float boy)
        {
            if (dolu == null) return;
            oran = Mathf.Clamp01(oran);
            dolu.gameObject.SetActive(oran > 0f);
            dolu.sizeDelta = new Vector2(Mathf.Max(dolu.sizeDelta.y, boy * oran), dolu.sizeDelta.y);
        }

        void KartDokunuldu(int w)
        {
            if (kutlamaRutin != null || raf == null) return;
            bool kilit = DunyaKilitli(w);
            if (w != raf.Secili) raf.Git(w, true, true);
            if (kilit)
            {
                raf.Salla(w);
                Ses.Cal(Ses.Tur.Tik, 0.6f, 0.7f); Titresim.Cal(Titresim.Tur.Uyari);
            }
        }

        void HadiGit(int w)
        {
            if (w < 0 || w >= DunyaSayisi || DunyaKilitli(w)) return;
            if (pankart != null) pankart.gameObject.SetActive(false);
            Secildi?.Invoke(dunyaIlk[w]);
        }

        // ---------------- yol geçişi ----------------

        /// Raf karta oturdu: dünyayı seç, yolları yana kaydır (eski çıkar, yeni girer).
        void DunyaGec(int w, bool anim)
        {
            if (w < 0 || w >= DunyaSayisi || w == seciliDunya) return;
            int eski = seciliDunya;
            GecisBitir();
            if (kutlamaRutin == null && pankart != null && pankart.gameObject.activeSelf) PankartKapat();
            int odak = acikSon >= dunyaIlk[w] && acikSon < dunyaIlk[w] + dunyaAdet[w] ? acikSon : -1;
            DunyaSec(w, odak);
            SisAyarla(DunyaKilitli(w) ? w : -1, anim);
            Ses.Cal(Ses.Tur.Tik, 0.5f, 1.2f);
            SiradakiGizle(); SiradakiSonra();
            if (!anim || eski < 0 || !isActiveAndEnabled) return;
            var e = dunyaIcerik[eski]; var y = dunyaIcerik[w];
            float W = ((RectTransform)kaydirma.transform).rect.width, yon = w > eski ? 1f : -1f;
            gecisEski = e; e.gameObject.SetActive(true);
            gecis = Tween.Custom(this, 0f, 1f, 0.38f, (h, t) =>
            {
                e.anchoredPosition = new Vector2(-yon * W * t, e.anchoredPosition.y);
                y.anchoredPosition = new Vector2(yon * W * (1f - t), y.anchoredPosition.y);
            }, Ease.InOutCubic, useUnscaledTime: true).OnComplete(this, h => h.GecisBitir());
        }

        void GecisBitir()
        {
            gecis.Stop();
            if (dunyaIcerik == null) return;
            for (int i = 0; i < dunyaIcerik.Length; i++)
            {
                var c = dunyaIcerik[i]; if (c == null) continue;
                if (c.anchoredPosition.x != 0f) c.anchoredPosition = new Vector2(0f, c.anchoredPosition.y);
                if (seciliDunya >= 0) c.gameObject.SetActive(i == seciliDunya);
            }
            gecisEski = null;
        }

        // ---------------- kilitli dünya: sis + tabela ----------------

        /// w ≥ 0: o dünyanın sisli önizlemesi; w eksiyse sis kalkar. tabelali=false: yalnız sis (dünya bitti anı).
        void SisAyarla(int w, bool anim, bool tabelali = true)
        {
            if (sis == null) return;
            sisTw.Stop();
            bool goster = w >= 0;
            if (goster) TabelaDoldur(w);
            if (tabela != null) tabela.gameObject.SetActive(tabelali);
            if (goster && !sis.gameObject.activeSelf) { sis.gameObject.SetActive(true); sis.alpha = anim ? 0f : 1f; }
            if (!goster && !sis.gameObject.activeSelf) return;
            if (anim && isActiveAndEnabled)
                sisTw = Tween.Alpha(sis, goster ? 1f : 0f, goster ? 0.3f : 0.25f, Ease.OutQuad, useUnscaledTime: true)
                    .OnComplete(this, h => { if (h.sis.alpha <= 0.01f) { h.sis.gameObject.SetActive(false); h.tabelaTw.Stop(); } });
            else { sis.alpha = goster ? 1f : 0f; if (!goster) { sis.gameObject.SetActive(false); tabelaTw.Stop(); } }
            if (goster && tabelali && tabela != null && !tabelaTw.isAlive && isActiveAndEnabled)
            {
                tabela.localEulerAngles = new Vector3(0, 0, -1.2f);
                tabelaTw = Tween.LocalEulerAngles(tabela, new Vector3(0, 0, -1.2f), new Vector3(0, 0, 1.2f), 2.4f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            }
        }

        void TabelaDoldur(int w)
        {
            if (tabelaAd == null) return;
            tabelaAd.text = DunyaAdi(w);
            int adet = dunyaAdet[w];
            bool yakinda = adet == 0 || w == 0;
            if (yakinda)
            {
                tabelaYazi.text = Dil.T("harita.dunyaYakinda", "Bu dünya yakında geliyor!");
                if (tabelaIlerleme != null) tabelaIlerleme.SetActive(false);
                tabelaAlt.gameObject.SetActive(false);
                return;
            }
            int onceki = w - 1;
            var (ob, _) = DunyaIlerleme(onceki);
            tabelaYazi.text = DunyaKilitli(onceki)
                ? Dil.F("harita.dunyaKilit", "Önce Dünya {0} bitmeli!", w)
                : Dil.F("harita.tabelaKalan", "{0}: {1} seviye daha bitir!", DunyaAdi(onceki), Mathf.Max(1, dunyaIlk[w] - acikSon));
            if (tabelaIlerleme != null) tabelaIlerleme.SetActive(true);
            tabelaSayi.text = $"{ob}/{dunyaAdet[onceki]}";
            CubukAyarla(tabelaCubuk, dunyaAdet[onceki] > 0 ? (float)ob / dunyaAdet[onceki] : 0f, TabelaCubuk);
            var tk = tabelaCubuk != null ? tabelaCubuk.GetComponent<Kece>() : null;
            if (tk != null && dunyaRenk != null && onceki < dunyaRenk.Length) tk.RenkAyarla(dunyaRenk[onceki]);
            tabelaAlt.gameObject.SetActive(true);
            tabelaAlt.text = Dil.F("harita.tabelaAlt", "Önizleme · {0} seviye, {1} yıldız", adet, adet * 3);
        }

        // ---------------- Sıradakine dön ----------------

        /// Açılış/geçiş kayması bittikten sonra düğmenin gerekip gerekmediğine bakar (kayma sırasında yanıp sönmesin).
        void SiradakiSonra()
        {
            siradakiBekle.Stop();
            if (siradaki == null || !isActiveAndEnabled) return;
            siradakiBekle = Tween.Delay(this, 2.3f, h => { h.siradakiBekle = default; h.SiradakiDenetle(); }, useUnscaledTime: true);
        }

        void SiradakiDenetle()
        {
            if (siradaki == null || dugmeler == null || siradakiBekle.isAlive || kayma.isAlive || kutlamaRutin != null) return;
            if (HepsiBitti || acikSon < 0 || acikSon >= dugmeler.Length) { SiradakiGizle(); return; }
            int hedefDunya = DunyaBul(acikSon);
            float aci; bool goster;
            if (hedefDunya != seciliDunya) { goster = true; aci = hedefDunya < seciliDunya ? -90f : 90f; }
            else
            {
                var d = (RectTransform)dugmeler[acikSon].transform;
                float y = -d.anchoredPosition.y, ust = icerik.anchoredPosition.y, h = ((RectTransform)kaydirma.viewport).rect.height;
                bool asagida = y - 80f > ust + h, yukarida = y + 80f < ust;
                goster = asagida || yukarida; aci = asagida ? 0f : 180f;
            }
            if (!goster) { SiradakiGizle(); return; }
            if (siradakiOk != null) siradakiOk.localEulerAngles = new Vector3(0, 0, aci);
            if (siradakiAcik) return;
            siradakiAcik = true; siradakiTw.Stop();
            siradaki.gameObject.SetActive(true);
            var t = siradaki.transform; t.localScale = Vector3.one * 0.6f;
            siradakiTw = Tween.Scale(t, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
        }

        void SiradakiGizle()
        {
            if (siradaki == null || !siradakiAcik) return;
            siradakiAcik = false; siradakiTw.Stop();
            if (!isActiveAndEnabled) { siradaki.gameObject.SetActive(false); return; }
            siradakiTw = Tween.Scale(siradaki.transform, Vector3.one * 0.6f, 0.15f, Ease.InQuad, useUnscaledTime: true)
                .OnComplete(this, h => { if (!h.siradakiAcik) h.siradaki.gameObject.SetActive(false); });
        }

        /// Kaldığın seviyeye döner: başka dünyadaysan raf oraya kayar; aynı dünyada yol seviyeye kayar.
        void SiradakineDon()
        {
            if (acikSon < 0 || dugmeler == null || acikSon >= dugmeler.Length) return;
            int w = DunyaBul(acikSon);
            SiradakiGizle();
            if (w != seciliDunya && raf != null) { raf.Git(w, true, true); return; }
            var d = (RectTransform)dugmeler[acikSon].transform;
            float H = icerik.rect.height, h = ((RectTransform)kaydirma.viewport).rect.height;
            float hedef = Mathf.Clamp(-d.anchoredPosition.y - h * 0.45f, 0f, Mathf.Max(0f, H - h));
            kaydirma.StopMovement(); kayma.Stop();
            kayma = Tween.Custom(this, icerik.anchoredPosition.y, hedef, 0.6f,
                (t, v) => t.icerik.anchoredPosition = new Vector2(t.icerik.anchoredPosition.x, v), Ease.InOutCubic, useUnscaledTime: true);
        }

        // ---------------- dünya bitti anı ----------------

        IEnumerator Kutlama(int w)
        {
            kutlamaDunya = w; raf.kilitli = true;
            var onceki = raf.kartlar[w - 1]; var yeni = raf.kartlar[w];
            onceki.tamam.gameObject.SetActive(false);
            yield return new WaitForSecondsRealtime(0.6f);

            // 1) biten dünyanın kartına TAMAM! şeridi dikilir
            onceki.tamam.gameObject.SetActive(true);
            onceki.tamam.localScale = Vector3.one * 2.2f;
            Tween.Scale(onceki.tamam, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            Tween.PunchLocalRotation(onceki.govde.transform, new Vector3(0, 0, 5), 0.4f, 7, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Yildiz, 0.9f); Titresim.Cal(Titresim.Tur.Orta);
            yield return new WaitForSecondsRealtime(0.8f);

            // 2) raf kendiliğinden yeni dünyaya kayar; yol yana geçer, yeni yol sisli
            raf.Git(w, true, false);
            DunyaGec(w, true);
            SisAyarla(w, true, false); // açılmak üzere: tabela yok, yalnız sis
            yield return new WaitForSecondsRealtime(0.75f);

            // 3) kilit düşer, kart renklenir, sis dağılır, konfeti, pankart
            Kayit.SetInt(KKutlanan, w); Kayit.Save(); // an görüldü: bir daha gösterilmez
            var kl = yeni.kilit;
            Tween.UIAnchoredPositionY(kl, kl.anchoredPosition.y - 260f, 0.55f, Ease.InQuad, useUnscaledTime: true);
            Tween.LocalEulerAngles(kl, Vector3.zero, new Vector3(0, 0, -50f), 0.55f, Ease.InQuad, useUnscaledTime: true);
            Tween.Scale(kl, Vector3.zero, 0.25f, Ease.InQuad, startDelay: 0.32f, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tepki, 0.9f); Titresim.Cal(Titresim.Tur.Hafif);
            yield return new WaitForSecondsRealtime(0.25f);

            var g = yeni.govde; Color a = kartKilitRengi, b = dunyaRenk[w];
            Tween.Custom(g, 0f, 1f, 0.6f, (k, t) => k.RenkAyarla(Color.Lerp(a, b, t)), Ease.OutQuad, useUnscaledTime: true);
            Tween.PunchScale(g.transform, Vector3.one * 0.08f, 0.5f, 6, useUnscaledTime: true);
            yeni.durumYazi.gameObject.SetActive(false); yeni.ilerleme.SetActive(false);
            yeni.ust.text = Dil.F("harita.dunyaYeni", "DÜNYA {0} · YENİ", w + 1);
            yeni.git.gameObject.SetActive(true); yeni.git.transform.localScale = Vector3.zero;
            Tween.Scale(yeni.git.transform, Vector3.one, 0.4f, Ease.OutBack, startDelay: 0.2f, useUnscaledTime: true)
                .OnComplete(yeni.git, d => d.NabizAyarla(true));
            if (yeni.parilti != null) { yeni.parilti.gameObject.SetActive(true); yeni.parilti.localScale = Vector3.one * 0.9f; Tween.Scale(yeni.parilti, Vector3.one, 0.4f, Ease.OutBack, useUnscaledTime: true); }
            sisTw.Stop(); tabelaTw.Stop();
            sisTw = Tween.Alpha(sis, 0f, 1.2f, Ease.InOutSine, useUnscaledTime: true)
                .OnComplete(this, h => h.sis.gameObject.SetActive(false));
            if (konfeti != null) konfeti.Patlat();
            Ses.Cal(Ses.Tur.Konfeti); Ses.Cal(Ses.Tur.Basari, 0.8f); Titresim.Cal(Titresim.Tur.Basari);
            if (pankart != null)
            {
                pankartAlt.text = Dil.F("harita.yeniDunyaAlt", "{0} · {1} yeni seviye", DunyaAdi(w), dunyaAdet[w]);
                pankart.gameObject.SetActive(true);
                pankart.localScale = Vector3.one * 0.8f; pankart.localEulerAngles = new Vector3(0, 0, -3f);
                pankartTw.Stop();
                pankartTw = Tween.Scale(pankart, Vector3.one, 0.45f, Ease.OutBack, useUnscaledTime: true);
                Tween.LocalEulerAngles(pankart, new Vector3(0, 0, -3f), Vector3.zero, 0.6f, Ease.OutElastic, useUnscaledTime: true);
            }
            raf.kilitli = false;
            kutlamaRutin = null;
            SiradakiSonra();
            yield return new WaitForSecondsRealtime(4.5f);
            if (kutlamaDunya == w) PankartKapat();
        }

        void PankartKapat()
        {
            if (pankart == null || !pankart.gameObject.activeSelf) return;
            pankartTw.Stop();
            if (!isActiveAndEnabled) { pankart.gameObject.SetActive(false); return; }
            pankartTw = Tween.Scale(pankart, Vector3.zero, 0.22f, Ease.InBack, useUnscaledTime: true)
                .OnComplete(this, h => h.pankart.gameObject.SetActive(false));
        }

        /// Kutlama yarıda kalırsa (ekran kapandı) kartların hâli düzelir; an kayda yazılmadıysa sonraki açılışta yeniden gösterilir.
        void KutlamaBitir()
        {
            if (raf != null) raf.kilitli = false;
            if (kutlamaDunya >= 0 && raf != null && kutlamaDunya < raf.kartlar.Length)
            {
                var k = raf.kartlar[kutlamaDunya];
                Tween.StopAll(k.kilit); Tween.StopAll(k.govde); Tween.StopAll(k.git.transform);
                if (k.parilti != null) Tween.StopAll(k.parilti);
                k.govde.transform.localScale = Vector3.one; k.govde.transform.localEulerAngles = Vector3.zero;
                k.git.transform.localScale = Vector3.one;
                if (kutlamaDunya > 0) { var o = raf.kartlar[kutlamaDunya - 1]; Tween.StopAll(o.tamam); o.tamam.localScale = Vector3.one; }
            }
            kutlamaDunya = -1;
        }
    }
}
