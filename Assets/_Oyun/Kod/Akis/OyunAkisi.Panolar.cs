using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası (2026-12-16 mimari ayrıştırma): Panolar: duraklatma, ayarlar, emeği geçenler.
    public partial class OyunAkisi
    {
        // ---------------- Panolar: duraklatma, ayarlar, emeği geçenler (2026-12-13) ----------------
        void PanolariBagla()
        {
            if (duraklatEkrani != null)
            {
                devamEtDugmesi.tiklandi.AddListener(DevamEt);
                bastanDugmesi.tiklandi.AddListener(() => { PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli); ZamanAc(); if (Mesgul()) return; SeriMolaCikis(); BolumeGir(true, yukleme: false); }); // aynı bölüm baştan: yükleme ekranı yok (Revize 4b)
                haritaDugmesi.tiklandi.AddListener(() => { PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli); ZamanAc(); if (Mesgul()) return; SeriMolaCikis(); yonetici.Durdur(); BolumuKapat(); HaritayaDon(); });
                if (durAnaMenuDugmesi != null)
                    durAnaMenuDugmesi.tiklandi.AddListener(() => { PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli); ZamanAc(); if (Mesgul()) return; SeriMolaCikis(); yonetici.Durdur(); BolumuKapat(); if (kameraFiltresi != null) kameraFiltresi.Parazit(); AnaEkranaDon(); });
                durSesDugmesi.tiklandi.AddListener(() => Ayarlar.SesAyarla(!Ayarlar.Ses));
                if (ayarMuzikDugmesi != null) ayarMuzikDugmesi.tiklandi.AddListener(() => Ayarlar.MuzikAyarla(!Ayarlar.Muzik));
                if (durMuzikDugmesi != null) durMuzikDugmesi.tiklandi.AddListener(() => Ayarlar.MuzikAyarla(!Ayarlar.Muzik));
                if (durAyarlarDugmesi != null) durAyarlarDugmesi.tiklandi.AddListener(AyarlariAc);
            }
            if (ayarlarEkrani != null)
            {
                ayarKapatDugmesi.tiklandi.AddListener(AyarlariKapat);
                ayarSesDugmesi.tiklandi.AddListener(() => Ayarlar.SesAyarla(!Ayarlar.Ses));
                ayarEfektDugmesi.tiklandi.AddListener(() => Ayarlar.EfektAyarla(!Ayarlar.EfektAzalt));
                if (ayarTitresimDugmesi != null) ayarTitresimDugmesi.tiklandi.AddListener(() => Ayarlar.TitresimAyarla(!Ayarlar.Titresim));
                ayarEmekDugmesi.tiklandi.AddListener(EmekAc);
                if (ayarDilDugmesi != null) ayarDilDugmesi.tiklandi.AddListener(() => Dil.Ayarla(Dil.Sonraki));
                // mağaza denetimi 2026-12-14: gizlilik politikası her zaman kendi satırında (sayfayı açar); reklam izinleri ayrı satır,
                // yalnız Google'ın izin formu gereken bölgede (Avrupa vb.) görünür
                ayarGizlilikDugmesi.gameObject.SetActive(!string.IsNullOrEmpty(Ayarlar.GizlilikAdresi));
                ayarGizlilikDugmesi.tiklandi.AddListener(() => Application.OpenURL(Ayarlar.GizlilikAdresi));
                DestekSatiriKur(); // "Bize yaz" (2026-12-26): Gizlilik satırının hemen altı, e-posta
                if (ayarReklamIzinDugmesi != null)
                    ayarReklamIzinDugmesi.tiklandi.AddListener(() => { if (Reklam.GizlilikSecenegiVar) Reklam.GizlilikFormu(); else Application.OpenURL(Ayarlar.GizlilikAdresi); });
                if (ayarReklamsizDugmesi != null) ayarReklamsizDugmesi.tiklandi.AddListener(ReklamsizAl);
                if (ayarGeriYukleDugmesi != null) ayarGeriYukleDugmesi.tiklandi.AddListener(() =>
                    Magaza.GeriYukle(tamam => Bildir(tamam && Magaza.Reklamsiz ? Dil.T("magaza.geriGeldi", "Satın alımların geri yüklendi.")
                        : tamam ? Dil.T("magaza.geriYok", "Geri yüklenecek satın alım bulunamadı.") : Dil.T("magaza.baglantiYok", "Mağazaya bağlanılamadı. İnternetini kontrol et."))));
                Magaza.Degisti += AyarYazilari;
                if (surumYazisi != null) surumYazisi.text = Dil.F("ayarlar.surum", "Sürüm {0}", Application.version);
            }
            if (emekEkrani != null) emekKapatDugmesi.tiklandi.AddListener(EmekKapat);
            Ayarlar.Degisti += AyarYazilari; Dil.Degisti += DilDegisti; AyarYazilari(); YaziSigdir();
        }

        void AyarYazilari()
        {
            Sprite acik = SimgeBul(true), kapali = SimgeBul(false);
            if (ayarSesYazi != null) ayarSesYazi.text = Ayarlar.Ses ? Dil.T("ayarlar.sesAcik", "Ses: Açık") : Dil.T("ayarlar.sesKapali", "Ses: Kapalı");
            if (ayarSesSimge != null && acik != null) ayarSesSimge.sprite = Ayarlar.Ses ? acik : kapali;
            if (durSesSimge != null && acik != null) durSesSimge.sprite = Ayarlar.Ses ? acik : kapali;
            if (ayarMuzikYazi != null) ayarMuzikYazi.text = Ayarlar.Muzik ? Dil.T("ayarlar.muzikAcik", "Müzik: Açık") : Dil.T("ayarlar.muzikKapali", "Müzik: Kapalı");
            AnahtarGoster(durSesYol, durSesTop, Ayarlar.Ses);
            AnahtarGoster(durMuzikYol, durMuzikTop, Ayarlar.Muzik);
            if (ayarDilYazi != null) ayarDilYazi.text = Dil.DugmeYazisi; // her dil kendi adıyla; dokundukça sıradaki dil
            if (ayarReklamsizYazi != null)
                ayarReklamsizYazi.text = Magaza.Reklamsiz ? Dil.T("magaza.reklamsizVar", "Reklamsız: teşekkürler!")
                    : string.IsNullOrEmpty(Magaza.Fiyat) ? Dil.T("magaza.reklamsiz", "Reklamları kaldır") : Dil.F("magaza.reklamsizFiyat", "Reklamları kaldır · {0}", Magaza.Fiyat);
            if (ayarTitresimYazi != null) ayarTitresimYazi.text = Ayarlar.Titresim ? Dil.T("ayarlar.titresimAcik", "Titreşim: Açık") : Dil.T("ayarlar.titresimKapali", "Titreşim: Kapalı");
            if (ayarEfektYazi != null) ayarEfektYazi.text = Ayarlar.EfektAzalt ? Dil.T("ayarlar.efektAz", "Kamera efektleri: Az") : Dil.T("ayarlar.efektTam", "Kamera efektleri: Tam");
            BildirimSatiriYaz();
            DestekYazisi();
            SatirlariEsitle();
        }

        /// Dil değişti: kodla yazılan ekran metinleri yenilenir (sabit yazılar DilYazi ile kendini yeniler).
        /// A4 yazı taşması taraması (2026-12-22, 11 dil): sahnedeki dar etiketler uzun dillerde üç noktayla kesiliyordu. Duraklatma
        /// "Ana menü" (fr/es/pt-BR/ru/ja) iki satıra kayar (kutu iki satır boyu); kaza panosu "Tekrar dene" (ru) daha küçük puntoya
        /// inebilir. Ayarlar satırları (ru "Gizlilik politikası") SatirlariEsitle'de 24 puntoya dek iner.
        void YaziSigdir()
        {
            TMP_Text Bul(Component k, string ad) { var t = k != null ? k.transform.Find(ad) : null; return t != null ? t.GetComponent<TMP_Text>() : null; }
            var am = Bul(durAnaMenuDugmesi, "Ad");
            if (am != null) { am.textWrappingMode = TextWrappingModes.Normal; am.rectTransform.sizeDelta = new Vector2(am.rectTransform.sizeDelta.x, Mathf.Max(am.rectTransform.sizeDelta.y, 72f)); }
            var kt = Bul(kazaTekrarDugmesi, "Yazi"); if (kt != null && kt.enableAutoSizing) kt.fontSizeMin = Mathf.Min(kt.fontSizeMin, 34f);
        }

        void DilDegisti()
        {
            AyarYazilari(); SatirlariEsitle(); YaziSigdir();
            Tween.Delay(this, 0.05f, t => t.SatirlariEsitle(), useUnscaledTime: true); // DilYazi'lı satırlar da yeni dile geçtikten sonra
            if (surumYazisi != null) surumYazisi.text = Dil.F("ayarlar.surum", "Sürüm {0}", Application.version);
            OynaYazisi(); EvKartYenile();
            if (anaEkran != null && anaEkran.gameObject.activeSelf) AnaFlamaGoster(false); // dünya adı şeridi yeni dilde
            ZoomGoster(evKamerasi != null ? evKamerasi.Zoom : 1f);
            if (Acik(emekEkrani) && emekYazi != null) emekYazi.text = EmekMetni();
        }

        Sprite sesAcikS, sesKapaliS;
        /// Ses simgeleri: düğmeye kurulumda "ses" konur; ilk çağrıda o ve "sessiz" simgesi saklanır.
        /// Mola anahtarı: açıkken çamgöbeği yol, top sağda; kapalıyken soluk kahve, top solda (yumuşak kayar).
        void AnahtarGoster(Image yol, RectTransform top, bool acik)
        {
            if (yol == null || top == null) return;
            var ay = ArayuzAyarlari.Ornek;
            var renk = acik ? (ay != null ? ay.camgobegi : Color.cyan) : new Color(0.70f, 0.62f, 0.55f);
            Tween.StopAll(top);
            Tween.UIAnchoredPositionX(top, acik ? 35f : -35f, 0.18f, Ease.OutQuad, useUnscaledTime: true);
            var k = yol.GetComponentInParent<Kece>(); if (k == null) return;
            var bas = yol.color;
            Tween.StopAll(yol);
            Tween.Custom(yol, 0f, 1f, 0.18f, (im, t) => k.RenkAyarla(Color.Lerp(bas, renk, t)), useUnscaledTime: true);
        }

        Sprite SimgeBul(bool acik)
        {
            if (sesAcikS == null && ayarSesSimge != null) sesAcikS = ayarSesSimge.sprite;
            if (sesKapaliS == null) sesKapaliS = sessizSimge;
            return acik ? sesAcikS : sesKapaliS;
        }
        [Tooltip("Ses kapalıyken düğmelerde görünen simge")]
        public Sprite sessizSimge;

        void PanoAc(RectTransform ekran, Image kar, RectTransform panel)
        {
            BildirimKapat();
            ekran.gameObject.SetActive(true);
            ekran.SetAsLastSibling();
            Tween.StopAll(kar); Tween.StopAll(panel);
            kar.color = KararmaRengi;
            Tween.Custom(kar, 0f, 0.55f, 0.25f, (k, a) => k.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            panel.localScale = Vector3.zero;
            Tween.Scale(panel, Vector3.one, 0.4f, Ease.OutBack, useUnscaledTime: true);
            // canlı açılış (2026-12-14, kullanıcı isteği: animasyonlar basit olmasın, ekran sessiz kalmasın): pano hafif eğik gelip
            // yerine oturur, içindekiler sırayla yaylanarak belirir; keçe kayma sesi
            panel.localEulerAngles = new Vector3(0, 0, -5f);
            Tween.LocalEulerAngles(panel, new Vector3(0, 0, -5f), Vector3.zero, 0.55f, Ease.OutBack, useUnscaledTime: true);
            int i = 0;
            foreach (Transform c in panel)
            {
                if (!c.gameObject.activeSelf || c.name == "Golge" || c.name == "Govde" || c.name == "Dikis") continue;
                Tween.StopAll(c); c.localScale = Vector3.zero;
                Tween.Scale(c, Vector3.one, 0.38f, Ease.OutBack, startDelay: 0.12f + i * 0.035f, useUnscaledTime: true);
                i++;
            }
            Ses.Cal(Ses.Tur.Sur, 0.55f, 1.1f);
        }

        void PanoKapat(RectTransform ekran, Image kar, RectTransform panel)
        {
            if (!ekran.gameObject.activeSelf) return;
            Tween.StopAll(kar); Tween.StopAll(panel);
            Ses.Cal(Ses.Tur.Sur, 0.4f, 0.85f);
            Tween.Custom(kar, kar.color.a, 0f, 0.2f, (k, a) => k.color = KararmaRengi + new Color(0, 0, 0, a), useUnscaledTime: true);
            Tween.Scale(panel, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(this, a => { ekran.gameObject.SetActive(false); a.CanliDurdur(ekran); });
        }

        /// "Reklamları kaldır" satın alımı (mağazanın kendi onay penceresi açılır).
        void ReklamsizAl()
        {
            if (Magaza.Reklamsiz) { Bildir(Dil.T("magaza.reklamsizVar", "Reklamsız: teşekkürler!")); return; }
            if (!Magaza.Hazir) { Bildir(Dil.T("magaza.baglantiYok", "Mağazaya bağlanılamadı. İnternetini kontrol et.")); return; }
            // S4 (2026-12-26): alım olmazsa (vazgeçme ya da ebeveyn kapısından dönme dışında) dükkândaki gibi hata yazısı
            Magaza.ReklamsiziAl(alindi =>
            {
                if (alindi) { Bildir(Dil.T("magaza.tesekkur", "Teşekkürler! Artık araya reklam girmeyecek.")); Ses.Cal(Ses.Tur.Odul); }
                else if (!Magaza.SonIptal) Bildir(Dil.T("magaza.alimOlmadi", "Satın alma tamamlanamadı. Biraz sonra yeniden dene."));
            });
        }

        bool Acik(RectTransform r) => r != null && r.gameObject.activeSelf;

        /// Bölüm içinde mola: oyun zamanı durur (ağır çekim sayacı, çocuk, fizik), dokunma kapanır, mola panosu açılır.
        void Duraklat()
        {
            YakinKapat(true); // yakın bakış açıksa önce kapanır, zaman geri gelir; sonra mola

            // geçiş sürerken (dokunma kilitli) ya da bitiş/kaza panosu gelmek üzereyken mola açılmaz (denetim 2026-12-14, iOS):
            // açılsaydı kilitli dokunma yüzünden "Devam"a basılamaz, zaman 0'da kalırdı
            if (duraklatildi || duraklatEkrani == null || !bolumEkrani.gameObject.activeSelf || Acik(kazaEkrani) || Acik(bitisEkrani)
                || (Dokunma.Kilitli && !KayitGeriSar.Acik) || bitisBekliyor
                || TeklifKarti.Acik || YuklemeEkrani.Acik || planSuruyor || dukkanZamanDurdu
                || (yonetici != null && yonetici.SonucSuruyor)) return; // kaza/başarı dizisi sürerken de yok (2026-12-26): pano molanın altında açılıp Baştan'dan sonra ekranda kalıyordu // O9: ipucu dükkânı zamanı zaten durdurdu (satın alma penceresi arka plana atınca mola dükkânın üstüne binmesin) // teklif kartı kendi kararını bekler (mola altında süresi dolup zamanı açmasın) // kayıt izlerken de mola verilebilir (2026-12-16)
            duraklatildi = true;
            KayitGeriSar.MolaVerildi(); // kayıt açıksa kapanır (zaman + dokunma kilidi kayıttan önceki hâline döner), mola düğmeleri basılır
            if (Dokunma.Kilitli) Dokunma.Kilitli = false; // güvence: mola panosu hiçbir yolda kilit altında açılmaz (Y3)
            Time.timeScale = 0f;
            if (evKamerasi != null) evKamerasi.kontrol = false;
            PanoAc(duraklatEkrani, duraklatKarartma, duraklatPaneli);
            SeriMolaUyari(); // galibiyet serisi (2026-12-28): "Çıkarsan serin bozulur"
            Mekanik.MolaGizle(true); // kayıt perdesi ve mekanik pencereler molanın üstüne binmesin
        }

        void DevamEt()
        {
            if (!duraklatildi) return;
            PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli);
            ZamanAc();
            if (evKamerasi != null) evKamerasi.kontrol = true;
        }

        void ZamanAc() { duraklatildi = false; Mekanik.MolaGizle(false); Time.timeScale = dukkanZamanDurdu ? 0f : 1f; } // kayıt mola açılırken kapandı (Y3)

        /// Bölüm değişirken (Baştan, Tekrar dene, sonraki bölüm, bölüm seçimi, harita, ana menü) açık kalmış geçiş pencereleri
        /// kapanır (2026-12-26, "Başarısız penceresi kalıyor"): mola, kaza ve bitiş panosu, yakın bakış, sürükleme öğreticisi.
        void GecisPencereleriKapat()
        {
            if (duraklatildi) { PanoKapat(duraklatEkrani, duraklatKarartma, duraklatPaneli); ZamanAc(); }
            if (Acik(kazaEkrani) && !kazaKapaniyor) KazaKapat();
            if (Acik(bitisEkrani) && !bitisKapaniyor) BitisiKapat();
            YakinKapat(true);
            if (surukleOgretici != null) surukleOgretici.Gizle();
        }

        void AyarlariAc()
        {
            if (ayarlarEkrani == null) { Salla(ayarlarDugmesi.transform); return; }
            // mobil test 2 (2026-12-21): satır boyları açılışta bir kez ölçülür (iki kez ölçmek ~2 ms'lik ek iş, takılma payı)
#if UNITY_EDITOR || DEVELOPMENT_BUILD || YARAMAZ_TEST_ARACLARI
            TestSifirlaKur(); // editörde, geliştirme ve test derlemesinde (A3d C1 + A3e YARAMAZ_TEST_ARACLARI): mağaza derlemesine hiç girmez
#endif
            if (ayarReklamIzinDugmesi != null) ayarReklamIzinDugmesi.gameObject.SetActive(Reklam.GizlilikSecenegiVar);
            SatirlariDiz();
            PanoAc(ayarlarEkrani, ayarlarKarartma, ayarlarPaneli);
            SatirlariEsitle();
        }

        /// Görünür ayar satırlarını eşit aralıkla, kurulumdaki bandın (ilk satır 668, son satır -612) ortasına dizer:
        /// bir satır gizlenince üstte ve altta eşit boşluk kalır. Sıra kurulumdaki yukarıdan aşağı sıradır.
        void SatirlariDiz()
        {
            if (ayarlarPaneli == null) return;
            if (ayarSatirlari == null)
            {
                ayarSatirlari = new System.Collections.Generic.List<RectTransform>();
                foreach (Transform c in ayarlarPaneli) if (c.name.EndsWith("Satiri")) ayarSatirlari.Add((RectTransform)c);
                ayarSatirlari.Sort((a, b) => b.anchoredPosition.y.CompareTo(a.anchoredPosition.y));
            }
            int n = 0; foreach (var r in ayarSatirlari) if (r.gameObject.activeSelf) n++;
            AyarPanoBoyu(n); // 11'den fazla satırda pano uzar (2026-12-26, "Bize yaz")
            const float aralik = 128f, merkez = (668f - 612f) / 2f;
            float y = merkez + (n - 1) * aralik / 2f;
            foreach (var r in ayarSatirlari)
            {
                if (!r.gameObject.activeSelf) continue;
                r.anchoredPosition = new Vector2(r.anchoredPosition.x, y); y -= aralik;
            }
        }
        System.Collections.Generic.List<RectTransform> ayarSatirlari;

        void AyarlariKapat() => PanoKapat(ayarlarEkrani, ayarlarKarartma, ayarlarPaneli);

        void EmekAc()
        {
            if (emekEkrani == null) return;
            if (emekYazi != null)
            {
                emekYazi.text = EmekMetni();
                Canvas.ForceUpdateCanvases();
                var sr = emekYazi.GetComponentInParent<ScrollRect>();
                if (sr != null)
                {
                    LayoutRebuilder.ForceRebuildLayoutImmediate(sr.content); // boy önce otursun, yoksa kaydırma ortada kalır
                    sr.StopMovement(); sr.verticalNormalizedPosition = 1f; // en baştan
                    Tween.Delay(0.05f, () => { if (sr != null) { sr.StopMovement(); sr.verticalNormalizedPosition = 1f; } }, useUnscaledTime: true);
                }
            }
            PanoAc(emekEkrani, emekKarartma, emekPaneli);
        }

        void EmekKapat() => PanoKapat(emekEkrani, emekKarartma, emekPaneli);

        /// Ayarlar satırlarının yazıları aynı boyda olsun (2026-12-14): her biri sığdığı en büyük boya göre ölçülür,
        /// hepsi en küçüğüne çekilir; böylece uzun satır (ör. "Satın alımları geri yükle") ötekilerden küçük kalmaz, taşma da olmaz.
        /// Dil değişince ve bir frame sonra (DilYazi'lar da güncellendikten sonra) yeniden ölçülür.
        void SatirlariEsitle()
        {
            if (ayarlarPaneli == null) return;
            float enKucuk = float.MaxValue; var liste = new System.Collections.Generic.List<TMP_Text>();
            foreach (Transform satir in ayarlarPaneli)
            {
                if (!satir.name.EndsWith("Satiri")) continue;
                var y = satir.Find("Yazi")?.GetComponent<TMP_Text>(); if (y == null) continue;
                y.enableAutoSizing = true; y.fontSizeMin = Mathf.Min(y.fontSizeMin, 24f); y.ForceMeshUpdate(); // A4: ru "Gizlilik politikası" 30'da kesiliyordu
                enKucuk = Mathf.Min(enKucuk, y.fontSize); liste.Add(y);
            }
            if (liste.Count == 0) return;
            foreach (var y in liste) { y.enableAutoSizing = false; y.fontSize = enKucuk; }
        }

        // "İlerlemeyi sıfırla" kaldırıldı (2026-12-15 kullanıcı kararı): benzer oyunlarda yok, bölümler menüden yeniden oynanır;
    }
}
