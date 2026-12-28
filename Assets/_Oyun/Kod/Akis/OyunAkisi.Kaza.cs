using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası (2026-12-16 mimari ayrıştırma): Kaza panosu, ödüllü teklifler (+10 sn, seviyeyi geç), kaza fotoğrafı.
    public partial class OyunAkisi
    {
        // ---------------- Kaza ----------------
        bool kazaKapaniyor;

        void KazaGoster(Kaza k)
        {
            if (duraklatildi) DevamEt(); // güvence: kaza panosu molanın altında açılmaz
            Tween.StopAll(kazaPaneli); kazaKapaniyor = false; // kapanış yarımsa onun sonu yeni panoyu gizlemesin
            Analiz.Kaza(bolumNo + 1);
            Dokunma.Kilitli = true;
            BildirimKapat();
            if (surukleOgretici != null) surukleOgretici.Gizle();
            seviyeKaza++;
            if (kazaFoto == null) KazaFotoKur(); // düzen fotoğrafı da yerleştirsin (ilk kazada)
            // takılma yardımı (2026-12-15): öğretim bölgesinde ilk kazadan sonra bir kez bedava ipucu (zaten ödenmişse gerekmez)
            kazaYazisi.text = k.yazi.ToString(); // düzenden önce: uzun yazıda pano uzar (KazaYaziEk)
            SeriKaza(); // galibiyet serisi (2026-12-28): ilk kez oynanan seviyede kaza kesinleşti → seri 0; ≥2 ise "seri bozuldu" kutusu
            KazaDuzen(OgretimBolgesi && seviyeKaza == 1 && !bedavaIpucuVerildi && !ipucuOdendi);
            if (canSistemi && can > 0) can--;
            KalpleriGoster();
            if (canSayisi != null) Tween.PunchScale(canSayisi.transform.parent, Vector3.one * 0.3f, 0.4f, 8);
            KazaFotografi(k);
            kazaEkrani.gameObject.SetActive(true);
            // fotoğraf flaşı (2026-12-15): ekran bir an beyazlar, karartmaya döner
            Tween.Custom(this, 0f, 1f, 0.45f, (t, a) => t.kazaKarartma.color = Color.Lerp(new Color(1f, 0.98f, 0.94f, 0.85f), KararmaRengi + new Color(0, 0, 0, 0.5f), a), Ease.OutQuad, useUnscaledTime: true);
            kazaPaneli.localScale = Vector3.zero;
            kazaPaneli.localEulerAngles = new Vector3(0, 0, -8);
            Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Scale(kazaPaneli, Vector3.one * kazaOlcek, 0.45f, Ease.OutBack))
                .Group(Tween.LocalEulerAngles(kazaPaneli, new Vector3(0, 0, -8), new Vector3(0, 0, 2), 0.45f, Ease.OutBack))
                .ChainCallback(() => Dokunma.Kilitli = false);
            KazaHissi.PanoSesi(yonetici.SonKazaTuru); // kazanın türüne uyan ses (cam, pat, tıslama, köpük...)
            Titresim.Cal(Titresim.Tur.Hata);
        }

        float kazaYaziIlkBoy = -1f;
        /// Kaza yazısı en küçük puntoda kutusuna sığmıyorsa gereken ek boy (en çok 240; kutu boyu da ayarlanır).
        float KazaYaziEk()
        {
            var r = kazaYazisi.rectTransform;
            if (kazaYaziIlkBoy < 0f) kazaYaziIlkBoy = r.sizeDelta.y;
            float gerek = Mathf.Min(MetinBoyu(kazaYazisi, r.rect.width), kazaYaziIlkBoy + 240f);
            float ek = Mathf.Max(0f, Mathf.Ceil(gerek - kazaYaziIlkBoy));
            r.sizeDelta = new Vector2(r.sizeDelta.x, kazaYaziIlkBoy + ek);
            return ek;
        }

        /// Yazının en küçük puntosunda (oto boyut kapalıysa kendi puntosunda) verilen genişlikte kapladığı yükseklik.
        static float MetinBoyu(TMP_Text t, float genislik)
        {
            if (t == null || string.IsNullOrEmpty(t.text)) return 0f;
            bool oto = t.enableAutoSizing; float punto = t.fontSize;
            t.enableAutoSizing = false; t.fontSize = oto ? t.fontSizeMin : punto;
            float y = t.GetPreferredValues(t.text, genislik - t.margin.x - t.margin.z, 0f).y;
            t.fontSize = punto; t.enableAutoSizing = oto;
            return y + t.margin.y + t.margin.w;
        }

        /// Kaza panosu düzeni: bedava ipucu satırı varken pano uzar (simetrik: hepsi ortada, aynı aralıklar).
        void KazaDuzen(bool ipucuVar)
        {
            if (kazaIpucuDugmesi == null) return;
            // reklamla seviyeyi geç (2026-12-16, öneriler kararı): aynı seviyede 3+ kazadan sonra, bedava ipucu satırının yerinde
            bool atlaVar = !ipucuVar && seviyeKaza >= AtlaKaza && Reklam.OdulluHazir;
            if (atlaVar && kazaAtlaDugmesi == null) AtlaDugmesiKur();
            if (kazaAtlaDugmesi != null) kazaAtlaDugmesi.gameObject.SetActive(atlaVar);
            if (atlaVar) ((RectTransform)kazaAtlaDugmesi.transform).anchoredPosition = new Vector2(0f, -200f - 400f * 0.5f);
            ipucuVar |= atlaVar; // pano düzeni aynı: ek satır var
            kazaIpucuDugmesi.gameObject.SetActive(ipucuVar && !atlaVar);
            // kaza fotoğrafı (2026-12-15) şeridin altında: pano fotoğraf boyu (F) kadar uzar, öbürleri aynı aralıklarla aşağı kayar
            const float F = 400f;
            // A4 yazı taşması taraması (2026-12-22, 11 dil): uzun kaza yazısı (de/fr/ru…) en küçük puntoda da sığmazsa yazı kutusu ve
            // pano aşağı doğru uzar (üç noktayla kesilmez); yazının altındaki düğmeler aynı aralıkla iner
            float ek = KazaYaziEk();
            // galibiyet serisi kutusu (2026-12-28): yazının altında; pano o kadar uzar, alttaki düğmeler aynı aralıkla iner
            float s = KazaSeriEk;
            float h = (ipucuVar ? 880f : 720f) + F + ek + s, ust = h * 0.5f;
            kazaPaneli.sizeDelta = new Vector2(kazaPaneli.sizeDelta.x, h);
            if (kazaSerit != null) kazaSerit.anchoredPosition = new Vector2(0f, ust);
            if (kazaFoto != null) kazaFoto.anchoredPosition = new Vector2(0f, ust - 100f - F * 0.5f);
            kazaYazisi.rectTransform.anchoredPosition = new Vector2(0f, ust - 230f - F - ek * 0.5f);
            ((RectTransform)kazaTekrarDugmesi.transform).anchoredPosition = new Vector2(0f, (ipucuVar ? -20f : -120f) - F * 0.5f - ek * 0.5f - s * 0.5f);
            ((RectTransform)kazaIpucuDugmesi.transform).anchoredPosition = new Vector2(0f, -200f - F * 0.5f - ek * 0.5f - s * 0.5f);
            if (kazaAtlaDugmesi != null) ((RectTransform)kazaAtlaDugmesi.transform).anchoredPosition = new Vector2(0f, -200f - F * 0.5f - ek * 0.5f - s * 0.5f);
            if (s > 0f) kazaSeriBlok.anchoredPosition = new Vector2(0f, ust - 330f - F - ek - 20f - KazaSeriBoy * 0.5f);
            ((RectTransform)kazaEvDugmesi.transform).anchoredPosition = new Vector2(0f, -ust + 30f);
            // kısa ekranda (tablet oranı) pano güvenli alana sığacak kadar küçülür: üstte şerit, altta ev düğmesi taşar
            var evR = (RectTransform)kazaEvDugmesi.transform;
            kazaOlcek = PanoOlcek(kazaPaneli, h + (kazaSerit != null ? kazaSerit.sizeDelta.y : 0f) + evR.sizeDelta.y);
        }
        float kazaOlcek = 1f;

        // ---- ödüllü reklam: seviyeyi geç ve "+10 sn" (2026-12-16, öneriler kararı) ----
        const int AtlaKaza = 3, EkSureIlkSeviye = 6; // +10 sn teklifi 7. seviyeden (A3 ilk oturum: ilk 6 seviye teklifsiz)
        KeceDugme kazaAtlaDugmesi;

        /// Bedava ipucu düğmesinin kopyası: mavi, "Reklam izle, seviyeyi geç".
        void AtlaDugmesiKur()
        {
            kazaAtlaDugmesi = Instantiate(kazaIpucuDugmesi, kazaIpucuDugmesi.transform.parent);
            kazaAtlaDugmesi.name = "KazaAtla";
            kazaAtlaDugmesi.tiklandi = new UnityEngine.Events.UnityEvent();
            kazaAtlaDugmesi.tiklandi.AddListener(SeviyeyiAtla);
            if (kazaAtlaDugmesi.TryGetComponent<Kece>(out var k)) k.RenkAyarla(new Color(0.36f, 0.56f, 0.80f));
            var y = kazaAtlaDugmesi.GetComponentInChildren<TMP_Text>(true);
            if (y != null) y.text = Dil.T("kaza.atla", "Reklam izle, seviyeyi geç");
        }

        void SeviyeyiAtla()
        {
            if (Mesgul()) return;
            Reklam.OdulluGoster("atla", izledi =>
            {
                if (!izledi) { Dokunma.Kilitli = false; Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene.")); return; }
                Analiz.Olay("level_skip", ("level_name", "sv" + (bolumNo + 1).ToString("00")), ("kaza", seviyeKaza));
                KazaKapat();
                if (yonetici != null) yonetici.oncekiIpucu = true; // atlanan seviye ipucusuz ödülü/yıldızı vermez
                BolumBitti(1); // geçildi: 1 yıldız
            });
        }

        /// Süre kazayla bitmek üzere: reklam hazırsa "+10 sn" kartı (ilk seviyelerde yok: öğrenme dönemi).
        void EkSureTeklif(System.Action<bool> karar)
        {
            // 13 yaş altında kendiliğinden reklam teklifi yok (A3d yayın uyumluluğu)
            if (YasKapisi.Cocuk || !Reklam.OdulluHazir || bolumNo < EkSureIlkSeviye) { karar(false); return; }
            // ortak pencere sırası (mobil test 3): anlık teklif; ara tutmazsa sorulmaz (süre normal biter)
            if (!DiyalogSirasi.Izin(DiyalogSirasi.Tur.EkSure)) { karar(false); return; }
            DiyalogSirasi.Gosterildi(DiyalogSirasi.Tur.EkSure);
            // yeni kart (2026-12-28, galibiyet serisi): donma etiketi, 5 sn geri sayım, çocuğun hedefi, emek (adım) ve seri kutuları
            TeklifKarti.AcEkSure(EkSureBilgisi(), evet =>
            {
                if (!evet) { karar(false); return; }
                Reklam.OdulluGoster("devam", izledi =>
                {
                    if (!izledi) Bildir(Dil.T("ipucu.reklamYok", "Reklam şu an açılamadı, biraz sonra yeniden dene."));
                    karar(izledi);
                });
            });
        }

        // ---- kaza fotoğrafı ve yaramazlık albümü (2026-12-15) ----
        // Kazanın donmuş karesi şeridin altında, keçe çerçevede (hafif eğik polaroid); ilk kez görülen kazada köşede "Yeni!" rozeti,
        // altında albüm sayacı (görülen / bütün kazalar). Arayüz bir kez kurulur; fotoğraf tek bir dokuya çizilir (KazaHissi).
        RectTransform kazaFoto, kazaYeni; RawImage kazaFotoResim; TMP_Text kazaAlbumYazi, kazaYeniYazi; int albumToplam = -1;
        const string KAlbum = "album_", KAlbumSayi = "albumSayi";

        void KazaFotografi(Kaza k)
        {
            if (kazaFoto == null) KazaFotoKur();
            var v = Veri;
            bool yeni = false;
            if (v != null && k != null)
            {
                string a = KAlbum + v.name + "_" + k.kimlik;
                if (Kayit.GetInt(a, 0) == 0) { yeni = true; Kayit.SetInt(a, 1); Kayit.SetInt(KAlbumSayi, Kayit.GetInt(KAlbumSayi, 0) + 1); Kayit.Save(); }
                if (yeni || !File.Exists(AlbumDosya(v, k))) AlbumFotoKaydet(v, k); // albüm sayfası için (2026-12-15)
            }
            if (albumToplam < 0) { albumToplam = 0; var l = BolumListesi.Ornek; if (l != null) foreach (var b in l.bolumler) if (b != null && b.kazalar != null) albumToplam += b.kazalar.Length; }
            kazaFotoResim.texture = KazaHissi.Foto;
            kazaFotoResim.enabled = KazaHissi.Foto != null;
            kazaAlbumYazi.font = kazaYazisi.font;
            kazaAlbumYazi.text = Dil.F("kaza.album", "Yaramazlık albümü: {0}/{1}", Mathf.Min(Kayit.GetInt(KAlbumSayi, 0), albumToplam), albumToplam);
            kazaYeni.gameObject.SetActive(yeni);
            kazaPaylasYazi.font = kazaYazisi.font;
            kazaPaylasYazi.text = Dil.T("kaza.paylas", "Paylaş");
            kazaPaylas.gameObject.SetActive(KazaHissi.Foto != null && PaylasimKarti.Acik); // 13 altında paylaşım yok (A3d)
            if (yeni)
            {
                kazaYeniYazi.font = kazaYazisi.font;
                kazaYeniYazi.text = Dil.T("kaza.yeni", "Yeni!");
                kazaYeni.localScale = Vector3.zero;
                Tween.Scale(kazaYeni, Vector3.one, 0.4f, Ease.OutBack, startDelay: 0.55f, useUnscaledTime: true);
                Tween.Delay(this, 0.6f, _ => Ses.Cal(Ses.Tur.Isilti, 0.5f, 1.2f), useUnscaledTime: true);
            }
        }

        void KazaFotoKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            kazaFoto = YeniKece("Fotograf", kazaPaneli, new Vector2(480f, 380f), ay != null ? ay.krem : Color.white, 18f);
            kazaFoto.localEulerAngles = new Vector3(0, 0, -2.5f);
            kazaFoto.SetSiblingIndex(kazaSerit != null ? kazaSerit.GetSiblingIndex() : 0); // şeridin altında kalsın
            var ri = new GameObject("Resim", typeof(RectTransform), typeof(RawImage));
            var rr = (RectTransform)ri.transform; rr.SetParent(kazaFoto, false);
            rr.sizeDelta = new Vector2(440f, 300f); rr.anchoredPosition = new Vector2(0f, 22f);
            kazaFotoResim = ri.GetComponent<RawImage>(); kazaFotoResim.raycastTarget = false; // doku 512x350: çerçevedeki 440x300 ile aynı oran
            kazaAlbumYazi = YeniYazi("Album", kazaFoto, new Vector2(440f, 40f), new Vector2(0f, -158f), 28f, ay != null ? ay.yaziKahve : Color.black);
            kazaYeni = YeniKece("Yeni", kazaFoto, new Vector2(150f, 64f), ay != null ? ay.hardal : new Color(0.89f, 0.64f, 0.26f), 22f);
            kazaYeni.anchoredPosition = new Vector2(200f, 170f); kazaYeni.localEulerAngles = new Vector3(0, 0, 12f);
            kazaYeniYazi = YeniYazi("Yazi", kazaYeni, new Vector2(130f, 56f), new Vector2(0f, 2f), 34f, Color.white);
            // paylaş (2026-12-16): fotoğrafın sol üst köşesinde; dikey polaroid kart üretip sistemin paylaşım menüsünü açar
            kazaPaylas = YeniKece("Paylas", kazaFoto, new Vector2(170f, 64f), new Color(0.36f, 0.56f, 0.80f), 22f);
            kazaPaylas.anchoredPosition = new Vector2(-195f, 170f); kazaPaylas.localEulerAngles = new Vector3(0, 0, -8f);
            var pd = kazaPaylas.gameObject.AddComponent<KeceDugme>(); pd.tiklandi.AddListener(KazaPaylas);
            kazaPaylasYazi = YeniYazi("Yazi", kazaPaylas, new Vector2(150f, 56f), new Vector2(0f, 2f), 32f, Color.white);
        }
        RectTransform kazaPaylas; TMP_Text kazaPaylasYazi;

        void KazaPaylas()
        {
            PaylasimKarti.Paylas(KazaHissi.FotoBuyuk, yonetici.SonKazaTuru, kazaYazisi.font);
        }

        static RectTransform YeniKece(string ad, Transform ust, Vector2 boy, Color renk, float yaricap)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy;
            var k = g.AddComponent<Kece>(); k.renk = renk; k.yaricap = yaricap; k.golgeKayma = 6f; k.Kur();
            return r;
        }

        static TMP_Text YeniYazi(string ad, Transform ust, Vector2 boy, Vector2 yer, float punto, Color renk)
        {
            var g = new GameObject(ad, typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false); r.sizeDelta = boy; r.anchoredPosition = yer;
            var t = g.AddComponent<TextMeshProUGUI>();
            t.alignment = TextAlignmentOptions.Center; t.color = renk; t.raycastTarget = false;
            t.enableAutoSizing = true; t.fontSizeMax = punto; t.fontSizeMin = Mathf.Min(punto, 22f); t.fontSize = punto;
            t.textWrappingMode = TextWrappingModes.NoWrap; t.overflowMode = TextOverflowModes.Ellipsis;
            return t;
        }

        void KazaKapat()
        {
            kazaKapaniyor = true;
            AnneYakalar.Kaldir(); // kaza sonu sahnesi biter, güvenlik kamerasına dönülür
            KazaHissi.FotoBuyukBirak(); // paylaşım yalnız bu panodan: büyük foto belleği bırakılır
            Tween.Custom(this, 0.5f, 0f, 0.25f, (t, a) => t.kazaKarartma.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            Tween.Scale(kazaPaneli, Vector3.zero, 0.25f, Ease.InBack, useUnscaledTime: true).OnComplete(this, t => { t.kazaKapaniyor = false; t.kazaEkrani.gameObject.SetActive(false); });
        }
    }
}
