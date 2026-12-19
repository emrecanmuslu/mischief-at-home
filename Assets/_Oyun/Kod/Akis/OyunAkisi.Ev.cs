using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası (meta ev, kullanıcı kararları 2026-12-16): Sims tarzı 3B diorama. Ana sayfa eski halinde kalır
    /// (pencerede seviye odası); ev yalnız pencerenin köşesindeki "Evim" düğmesiyle tam ekran açılır, "Geri" ile kapanır.
    /// - Bahçe adasında evin bütünü: açık odalar Sims kesiti (eşyalarıyla), kilitli odalar kapalı duvarlı, çatılı, üstünde kilit.
    /// - Arkada doğa: katman katman tepeler, ağaçlar, güneş, gökyüzü renk geçişi, kayan bulutlar.
    /// - Sağa-sola kaydırınca kamera odadan odaya geçer; açılışta son düzenlenen oda ortadadır.
    /// Kendi kamerası ekrana çizer (gölge/son işlem yok); menüden çıkınca her şey kaldırılır. Ev içeriği yoksa eski pencere.
    public partial class OyunAkisi
    {
        Transform menuEvKok; readonly List<EvOda> evOdalari = new(); EvOda menuEv;
        Camera evKam; Transform evCocuk, evGok; float evNefes;
        readonly List<Transform> evBulutlar = new();
        int evOdak; Vector3 evHedef; float evYaricap; bool evIlk;
        float evSurukBas = -1f, evSurukX; // kaydırma
        RectTransform evEkran; TMPro.TMP_Text evOdaYazi; GameObject evIpucu;
        EvDuzenle duzen; RectTransform katalogIcerik, dondurDugme, kaldirDugme; TMPro.TMP_Text evYildizYazi, reklamYildizYazi;
        bool KutuAcik => kutuAcilisi != null && kutuAcilisi.Acik;
        const int ReklamYildiz = 2, ReklamYildizGunluk = 3;

        // ---------------- Düzenle (faz 3–4, 6; görünüm sonra yeniden tasarlanacak: burada yalnız işlevsel arayüz) ----------------
        /// Sağ üstte harcanabilir yıldız, altta eşya kataloğu (yatay kaydırmalı), seçili eşya için Döndür ve Kaldır,
        /// günde 3 kez reklamla +2 yıldız.
        void EvDuzenleArayuz()
        {
            var yb = Mekanik.Kece("Yildiz", evEkran, new Vector2(360, 100), Mekanik.KeceSari, 44);
            yb.anchorMin = yb.anchorMax = new Vector2(1f, 1f); yb.pivot = new Vector2(1f, 1f); yb.anchoredPosition = new Vector2(-30f, -150f);
            evYildizYazi = Mekanik.Yazi("Yazi", yb, new Vector2(340, 84), Vector2.zero, 40, Mekanik.KeceKahve, "");
            // reklamla yıldız
            var rk = Dugme("ReklamYildiz", evEkran, new Vector2(360, 90), Mekanik.KeceYesil, new Vector2(1f, 1f), new Vector2(-30f, -260f), "", ReklamYildizAl);
            reklamYildizYazi = rk.GetComponentInChildren<TMPro.TMP_Text>();
            // katalog: alt şerit
            var serit = Mekanik.Kece("Katalog", evEkran, new Vector2(1040, 330), Mekanik.KeceKrem, 40);
            // ekran genişliğine yayılır (sabit 1040 dar telefonlarda kenarlardan taşıyordu, 2026-12-19)
            serit.anchorMin = new Vector2(0f, 0f); serit.anchorMax = new Vector2(1f, 0f); serit.pivot = new Vector2(0.5f, 0f);
            serit.offsetMin = new Vector2(24f, 40f); serit.offsetMax = new Vector2(-24f, 370f);
            var vp = new GameObject("Gorunum", typeof(RectTransform), typeof(RectMask2D), typeof(Image)).GetComponent<RectTransform>();
            vp.SetParent(serit, false); vp.anchorMin = Vector2.zero; vp.anchorMax = Vector2.one; vp.offsetMin = new Vector2(20f, 16f); vp.offsetMax = new Vector2(-20f, -16f);
            vp.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f); // sürüklemeyi tutar
            katalogIcerik = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>();
            katalogIcerik.SetParent(vp, false); katalogIcerik.anchorMin = new Vector2(0f, 0f); katalogIcerik.anchorMax = new Vector2(0f, 1f); katalogIcerik.pivot = new Vector2(0f, 0.5f);
            var sr = serit.gameObject.AddComponent<ScrollRect>(); sr.viewport = vp; sr.content = katalogIcerik; sr.horizontal = true; sr.vertical = false; sr.movementType = ScrollRect.MovementType.Elastic;
            // seçili eşya düğmeleri (kataloğun üstünde)
            dondurDugme = Dugme("Dondur", evEkran, new Vector2(240, 100), Mekanik.KeceSari, new Vector2(0.5f, 0f), new Vector2(-130f, 400f), Dil.T("ev.dondur", "Döndür"), () => { if (duzen != null) duzen.Dondur(); });
            kaldirDugme = Dugme("Kaldir", evEkran, new Vector2(240, 100), Mekanik.KeceKrem, new Vector2(0.5f, 0f), new Vector2(130f, 400f), Dil.T("ev.kaldir", "Kaldır"), () => { if (duzen != null) duzen.EnvantereAl(duzen.Secili); });
            dondurDugme.gameObject.SetActive(false); kaldirDugme.gameObject.SetActive(false);
            EvYildizYaz();
        }

        RectTransform Dugme(string ad, Transform ust, Vector2 boy, Color renk, Vector2 capa, Vector2 yer, string yazi, UnityEngine.Events.UnityAction tik)
        {
            var d = Mekanik.Kece(ad, ust, boy, renk, 40);
            d.anchorMin = d.anchorMax = capa; d.pivot = new Vector2(capa.x, capa.y); d.anchoredPosition = yer;
            var kg = d.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", d, boy - new Vector2(20f, 16f), Vector2.zero, 36, renk == Mekanik.KeceKrem || renk == Mekanik.KeceSari ? Mekanik.KeceKahve : Color.white, yazi);
            d.gameObject.AddComponent<Button>().onClick.AddListener(tik);
            return d;
        }

        void EvYildizYaz()
        {
            if (evYildizYazi != null) evYildizYazi.text = Dil.F("ev.yildiz", "{0} yıldız", Ev.Harcanabilir);
            if (reklamYildizYazi != null)
            {
                int kalan = ReklamYildizKalan;
                reklamYildizYazi.text = kalan > 0 ? Dil.F("ev.reklamYildiz", "Reklam: +{0} yıldız", ReklamYildiz) : Dil.T("ev.reklamYarin", "Yarın yine gel");
                reklamYildizYazi.transform.parent.GetComponent<Button>().interactable = kalan > 0;
            }
        }

        int ReklamYildizKalan => Kayit.GetInt("ev.reklamGun", 0) == Bugun ? Mathf.Max(0, ReklamYildizGunluk - Kayit.GetInt("ev.reklamSayi", 0)) : ReklamYildizGunluk;

        void ReklamYildizAl()
        {
            if (ReklamYildizKalan <= 0) return;
            Reklam.OdulluGoster("evYildiz", izledi =>
            {
                if (!izledi) return;
                if (Kayit.GetInt("ev.reklamGun", 0) != Bugun) { Kayit.SetInt("ev.reklamGun", Bugun); Kayit.SetInt("ev.reklamSayi", 0); }
                Kayit.SetInt("ev.reklamSayi", Kayit.GetInt("ev.reklamSayi", 0) + 1);
                Ev.YildizEkle(ReklamYildiz, "reklam");
                Ses.Cal(Ses.Tur.Zipla, 0.6f, 1.2f); Titresim.Cal(Titresim.Tur.Secim);
                if (evYildizYazi != null) Tween.PunchScale(evYildizYazi.transform.parent, Vector3.one * 0.2f, 0.35f, 8, useUnscaledTime: true);
            });
        }

        /// Odaktaki oda açıksa ona düzenleyici bağlanır, katalog o odanın eşyalarını gösterir.
        void EvDuzenleBagla()
        {
            if (duzen != null) { Destroy(duzen); duzen = null; }
            SeciliGoster(null);
            var o = evOdalari.Count > 0 ? evOdalari[Mathf.Clamp(evOdak, 0, evOdalari.Count - 1)] : null;
            if (o != null && o.AcikOda)
            {
                duzen = o.gameObject.AddComponent<EvDuzenle>(); duzen.oda = o; duzen.kam = evKam;
                duzen.Secildi += SeciliGoster; duzen.Degisti += KatalogYenile;
            }
            KatalogYenile();
        }

        void SeciliGoster(string kimlik)
        {
            bool var_ = kimlik != null;
            if (dondurDugme != null) dondurDugme.gameObject.SetActive(var_);
            if (kaldirDugme != null) kaldirDugme.gameObject.SetActive(var_);
            if (evIpucu != null) evIpucu.SetActive(!var_); // Döndür/Kaldır aynı yerde çıkar
        }

        void KatalogYenile()
        {
            if (katalogIcerik == null) return;
            for (int i = katalogIcerik.childCount - 1; i >= 0; i--) Destroy(katalogIcerik.GetChild(i).gameObject);
            var o = evOdalari.Count > 0 ? evOdalari[Mathf.Clamp(evOdak, 0, evOdalari.Count - 1)] : null;
            if (o == null) return;
            if (!o.AcikOda || o.Oda.esyalar == null || o.Oda.esyalar.Length == 0)
            {
                var y = Mekanik.Yazi("Kilitli", katalogIcerik, new Vector2(960, 260), new Vector2(480f, 0f), 40, Mekanik.KeceKahve,
                    o.AcikOda ? Dil.T("ev.yakinda", "Bu odanın eşyaları yakında!") : Dil.T("ev.kilitliNot", "Önceki odayı bitirince açılır"));
                // görünüm genişliğinde ortalı (sabit 960 genişlik dar ekranda sağa kayıp kesiliyordu, 2026-12-19)
                float vpEn = ((RectTransform)katalogIcerik.parent).rect.width;
                katalogIcerik.sizeDelta = new Vector2(vpEn, 0f);
                var yr = y.rectTransform; yr.anchorMin = Vector2.zero; yr.anchorMax = Vector2.one; yr.offsetMin = new Vector2(20f, 0f); yr.offsetMax = new Vector2(-20f, 0f);
                y.textWrappingMode = TMPro.TextWrappingModes.Normal;
                return;
            }
            float x = 0f; const float En = 210f, Ara = 16f;
            foreach (var e in o.Oda.esyalar)
            {
                if (e == null) continue;
                var k = Ev.Bul(o.Oda, e.kimlik); bool acik = Ev.Acik(o.Oda, e);
                Color renk = k != null ? (k.konuldu ? new Color(0.80f, 0.86f, 0.78f) : Mekanik.KeceSari) : acik ? Mekanik.KeceKrem * 0.97f : new Color(0.75f, 0.72f, 0.68f);
                renk.a = 1f;
                var kart = Mekanik.Kece("Kart_" + e.kimlik, katalogIcerik, new Vector2(En, 280), renk, 30);
                kart.anchorMin = kart.anchorMax = new Vector2(0f, 0.5f); kart.pivot = new Vector2(0f, 0.5f); kart.anchoredPosition = new Vector2(x, 0f);
                var kg = kart.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
                if (e.resim != null)
                {
                    var r = new GameObject("Resim", typeof(RectTransform), typeof(Image)).GetComponent<Image>(); r.transform.SetParent(kart, false);
                    r.sprite = e.resim; r.preserveAspect = true; r.raycastTarget = false; r.rectTransform.sizeDelta = new Vector2(150, 110); r.rectTransform.anchoredPosition = new Vector2(0, 60);
                }
                Mekanik.Yazi("Ad", kart, new Vector2(En - 20f, 80), new Vector2(0, e.resim != null ? -20 : 40), 28, Mekanik.KeceKahve, e.Ad);
                string durum = k != null ? (k.konuldu ? Dil.T("ev.odada", "Odada") : Dil.T("ev.envanter", "Koy"))
                             : !acik ? Dil.T("ev.oncecapa", "Önce büyük eşya") : Dil.F("ev.fiyat", "{0} yıldız", e.fiyat);
                Mekanik.Yazi("Durum", kart, new Vector2(En - 20f, 60), new Vector2(0, -95), 30, k == null && acik && Ev.Harcanabilir < e.fiyat ? Mekanik.KeceKirmizi : Mekanik.KeceKahve, durum);
                var esya = e; var kartT = kart;
                kart.gameObject.AddComponent<Button>().onClick.AddListener(() => KartTik(o, esya, kartT));
                x += En + Ara;
            }
            katalogIcerik.sizeDelta = new Vector2(Mathf.Max(0f, x - Ara), 0f);
        }

        void KartTik(EvOda o, EvEsyasi e, RectTransform kart)
        {
            if (duzen == null || duzen.Mesgul) return;
            var k = Ev.Bul(o.Oda, e.kimlik);
            if (k == null)
            {
                if (!Ev.Acik(o.Oda, e)) { Bildir(Dil.T("ev.oncecapaUyari", "Önce odanın büyük eşyasını al!")); Salla(kart); return; }
                if (Ev.Harcanabilir < e.fiyat) { Bildir(Dil.F("ev.yetmez", "{0} yıldız daha gerek", e.fiyat - Ev.Harcanabilir)); Salla(kart); return; }
                if (!Ev.Al(o.Oda, e)) { Salla(kart); return; }
                Ses.Cal(Ses.Tur.Zipla, 0.6f, 1.0f); Titresim.Cal(Titresim.Tur.Secim);
            }
            if (!duzen.Yerlestir(e.kimlik)) Bildir(Dil.T("ev.yerYok", "Odada yer yok: bir eşyayı kaldır ya da taşı"));
            KatalogYenile();
            if (Ev.KutlamaBekliyor(o.Oda)) OdaBitti(o.Oda);
        }

        /// Oda bitti (faz 4): +2 ipucu ödülü (kutu açılışıyla), kayıt, sonra ev yeniden kurulur: sıradaki oda açılmış olur.
        void OdaBitti(EvOdasi oda)
        {
            Ev.KutlamaVerildi(oda);
            OdulGoster(KutuAcilisi.Tur.Hediye, Dil.F("ev.odaBitti", "{0} tamam!", oda.Ad), Dil.F("odul.ipucu", "+{0} ipucu", OdaIpucu), OdaIpucu, 1, () =>
            {
                if (evEkran == null) return;
                int odak = evOdak;
                EvEkranKaldir(); EvPencereKaldir();
                if (!EvSahneAc()) { AnaEkranaDon(); return; }
                evOdak = Mathf.Clamp(odak + 1, 0, evOdalari.Count - 1); evIlk = false;
                EvEkranKur();
            });
        }
        const int OdaIpucu = 2;

        /// Ana sayfadaki "Evim" düğmesi: pencerenin sağ alt köşesinde yeşil keçe etiket.
        void EvDugmeKur()
        {
            if (pencereResim == null || EvListesi.Ornek == null || EvListesi.Ornek.Sayi == 0) return;
            var d = Mekanik.Kece("EvimDugme", pencereResim.transform.parent, new Vector2(230, 96), Mekanik.KeceYesil, 40);
            d.anchorMin = d.anchorMax = new Vector2(1f, 0f); d.pivot = new Vector2(1f, 0f); d.anchoredPosition = new Vector2(-18f, 18f);
            var kg = d.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", d, new Vector2(210, 80), Vector2.zero, 42, Color.white, Dil.T("ev.dugme", "Evim"));
            d.gameObject.AddComponent<UnityEngine.UI.Button>().onClick.AddListener(EvimAc);
        }

        void EvimAc()
        {
            if (Mesgul()) return;
            Ses.Cal(Ses.Tur.Tik, 0.6f); Titresim.Cal(Titresim.Tur.Secim);
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            Tween.Delay(this, 0.2f, t =>
            {
                t.PencereCanli(false);
                if (!t.EvSahneAc()) { t.AnaEkranaDon(); return; }
                t.EvEkranKur(); t.KilidiAc(0.3f);
            }, useUnscaledTime: true);
        }

        void EvimKapat()
        {
            if (Mesgul()) return;
            Ses.Cal(Ses.Tur.Tik, 0.6f);
            EvEkranKaldir();
            EvPencereKaldir();
            AnaEkranaDon();
        }

        /// Ev ekranının arayüzü: sol üstte "Geri", üstte odanın adı (kilitliyse kilit notu), altta kaydırma ipucu.
        void EvEkranKur()
        {
            var g = new GameObject("EvEkrani", typeof(RectTransform)); g.transform.SetParent(Mekanik.Katman, false);
            evEkran = (RectTransform)g.transform; evEkran.anchorMin = Vector2.zero; evEkran.anchorMax = Vector2.one; evEkran.offsetMin = evEkran.offsetMax = Vector2.zero;
            var geri = Mekanik.Kece("Geri", evEkran, new Vector2(220, 100), Mekanik.KeceKrem, 44);
            geri.anchorMin = geri.anchorMax = new Vector2(0f, 1f); geri.pivot = new Vector2(0f, 1f); geri.anchoredPosition = new Vector2(30f, -150f);
            var kg = geri.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", geri, new Vector2(200, 84), Vector2.zero, 42, Mekanik.KeceKahve, Dil.T("ev.geri", "Geri"));
            geri.gameObject.AddComponent<UnityEngine.UI.Button>().onClick.AddListener(EvimKapat);
            var ad = Mekanik.Kece("OdaAdi", evEkran, new Vector2(560, 120), Mekanik.KeceKrem, 50);
            ad.anchorMin = ad.anchorMax = new Vector2(0.5f, 1f); ad.pivot = new Vector2(0.5f, 1f); ad.anchoredPosition = new Vector2(0f, -380f);
            evOdaYazi = Mekanik.Yazi("Yazi", ad, new Vector2(520, 104), Vector2.zero, 48, Mekanik.KeceKahve, "");
            var ip = Mekanik.Yazi("Ipucu", evEkran, new Vector2(900, 80), Vector2.zero, 38, Mekanik.KeceKahve * 0.9f, Dil.T("ev.kaydir", "Odalar arasında gezmek için sağa-sola kaydır"));
            var ipr = ip.rectTransform; ipr.anchorMin = ipr.anchorMax = new Vector2(0.5f, 0f); ipr.anchoredPosition = new Vector2(0f, 420f); // kataloğun üstünde (altında kalıp görünmüyordu)
            evIpucu = ip.gameObject;
            EvOdaYaz();
            EvDuzenleArayuz();
            EvDuzenleBagla();
            Ev.Degisti += EvYildizYaz;
        }

        void EvEkranKaldir()
        {
            Ev.Degisti -= EvYildizYaz;
            if (duzen != null) { Destroy(duzen); duzen = null; }
            if (evEkran != null) { Destroy(evEkran.gameObject); evEkran = null; }
            katalogIcerik = null;
        }

        void EvOdaYaz()
        {
            if (evOdaYazi == null || evOdalari.Count == 0) return;
            var o = evOdalari[Mathf.Clamp(evOdak, 0, evOdalari.Count - 1)];
            evOdaYazi.text = o.AcikOda ? o.Oda.Ad : Dil.F("ev.kilitli", "{0} (kilitli)", o.Oda.Ad);
        }

        bool EvSahneAc()
        {
            var l = EvListesi.Ornek; if (l == null || l.Sayi == 0 || Ev.MenuOdasi == null) return false;
            if (menuEvKok == null) EvKur();
            if (evKam == null)
            {
                evKam = new GameObject("EvKamerasi").AddComponent<Camera>();
                evKam.clearFlags = CameraClearFlags.SolidColor; evKam.backgroundColor = new Color(0.95f, 0.90f, 0.81f);
                evKam.fieldOfView = 30f; evKam.nearClipPlane = 0.3f; evKam.farClipPlane = 60f;
                var ek = evKam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>() ?? evKam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                ek.renderShadows = false; ek.renderPostProcessing = false;
            }
            evKam.targetTexture = null; evKam.enabled = true;
            evKam.depth = (dunyaKamera != null ? dunyaKamera.depth : 0f) + 1f; // dünya kamerası menüde hiçbir şey çizmez; ev onun üstünde
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(false);
            FiltreGoster(false); // duvar kâğıdı kalkınca ev kamerasının kadraj çizgileri (KAYIT, köşeler) görünmesin
            if (evGok != null) evGok.gameObject.SetActive(true);
            evIlk = true; EvKameraUygula(0f);
            return true;
        }

        /// Bütün evi kurar: odalar sırayla, etkin odaya kadar açık, sonrakiler kilitli.
        void EvKur()
        {
            var l = EvListesi.Ornek; int acikSon = Ev.EtkinOdaNo; var menuOda = Ev.MenuOdasi;
            menuEvKok = new GameObject("MetaEv").transform; menuEvKok.position = EvOda.Kok;
            evOdalari.Clear(); evOdak = 0;
            for (int i = 0; i < l.Sayi; i++)
            {
                var o = i == acikSon ? Ev.EtkinOda : EvListesi.Oda(l.odalar[i]); if (o == null) continue;
                var e = EvOda.Kur(o, menuEvKok, i <= acikSon);
                evOdalari.Add(e);
                if (o == menuOda) { menuEv = e; evOdak = evOdalari.Count - 1; }
            }
            EvCocukKur(); EvDekorKur();
        }

        void FiltreGoster(bool ac)
        {
            var c = kameraFiltresi != null ? kameraFiltresi.GetComponentInParent<Canvas>() : null;
            if (c != null) c.rootCanvas.enabled = ac;
        }

        void EvPencereKaldir()
        {
            if (evKam != null) { evKam.enabled = false; evKam.ResetProjectionMatrix(); }
            if (menuEvKok != null) { Destroy(menuEvKok.gameObject); menuEvKok = null; }
            evOdalari.Clear(); menuEv = null; evCocuk = null; evBulutlar.Clear(); evSurukBas = -1f;
            if (evGok != null) evGok.gameObject.SetActive(false);
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(kameraMenude);
            FiltreGoster(true);
        }

        /// Kamera odaktaki odaya bakar (45°, yukarıdan); oda eski pencerenin ekrandaki yerine oturur; hafif nefes alır.
        /// Odak değişince hedef ve uzaklık yumuşakça kayar; parmak sürüklenirken kamera parmağı biraz izler.
        void EvKameraUygula(float dt)
        {
            if (evKam == null || evOdalari.Count == 0) return;
            var oda = evOdalari[Mathf.Clamp(evOdak, 0, evOdalari.Count - 1)];
            var hedef = oda.Merkez + new Vector3(0f, 0.55f, 0f);
            float ae = oda.En + 1.6f, ad = oda.Derin + 1.6f;
            float r = Mathf.Sqrt(ae * ae + ad * ad) * 0.5f * 0.85f;
            float k = evIlk ? 1f : 1f - Mathf.Exp(-dt * 5f); evIlk = false;
            evHedef = Vector3.Lerp(evHedef, hedef, k); evYaricap = Mathf.Lerp(evYaricap, r, k);
            float yaw = -45f + Mathf.Sin(evNefes * 0.3f) * 3f, pitch = 34f + Mathf.Sin(evNefes * 0.21f + 1f) * 1f;
            var yon = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
            var sag = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            float oran = 0.42f, py = 0.47f; // tam ekran: oda ekranın ortasında, üstte ad, altta ipucu için pay
            float yarim = evKam.fieldOfView * 0.5f * Mathf.Deg2Rad * oran;
            float yatay = Mathf.Atan(Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad) * evKam.aspect) * 0.95f;
            float d = evYaricap / Mathf.Sin(Mathf.Min(yarim, yatay));
            float surukle = evSurukBas >= 0f ? -(evSurukX - evSurukBas) / Mathf.Max(1f, Screen.width) * evYaricap * 1.2f : 0f;
            evKam.transform.SetPositionAndRotation(evHedef + sag * surukle - yon * d, Quaternion.LookRotation(yon));
            evKam.ResetProjectionMatrix();
            var m = evKam.projectionMatrix; m[1, 2] = -(2f * py - 1f); evKam.projectionMatrix = m; // odayı pencerenin yerine kaydır
            if (evGok != null)
            {
                float uz = evKam.farClipPlane * 0.9f, yuk = 2f * uz * Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2.2f;
                evGok.SetPositionAndRotation(evKam.transform.position + evKam.transform.forward * uz, evKam.transform.rotation);
                evGok.localScale = new Vector3(yuk * evKam.aspect, yuk, 1f);
            }
        }

        void EvMenuGuncelle()
        {
            if (evKam == null || !evKam.enabled) return;
            float dt = Time.unscaledDeltaTime;
            evNefes += dt;
            EvKaydir();
            EvKameraUygula(dt);
            foreach (var b in evBulutlar)
            {
                if (b == null) continue;
                var p = b.localPosition; p.x += dt * 0.15f * (0.7f + (b.GetSiblingIndex() % 3) * 0.2f);
                p.z += dt * 0.15f * (0.7f + (b.GetSiblingIndex() % 3) * 0.2f);
                if (p.x > 30f) { p.x -= 40f; p.z -= 40f; }
                b.localPosition = p;
            }
        }

        /// Sağa-sola kaydırma (yalnız ana sayfa açık, pano yokken, arayüze değmeyen dokunuşta): sola kaydır → sağdaki oda.
        void EvKaydir()
        {
            var p = Pointer.current; if (p == null) return;
            bool serbest = evEkran != null && !Dokunma.Kilitli && (duzen == null || !duzen.Mesgul) && !KutuAcik;
            float x = p.position.ReadValue().x;
            if (p.press.wasPressedThisFrame && serbest && !ArayuzUstunde(p.position.ReadValue())) { evSurukBas = x; evSurukX = x; }
            if (evSurukBas < 0f) return;
            if (p.press.isPressed && serbest) { evSurukX = x; return; }
            float dx = evSurukX - evSurukBas; evSurukBas = -1f;
            if (!serbest || Mathf.Abs(dx) < Screen.width * 0.08f) return;
            int yeni = Mathf.Clamp(evOdak + (dx < 0f ? 1 : -1), 0, evOdalari.Count - 1);
            if (yeni != evOdak) { evOdak = yeni; EvOdaYaz(); EvDuzenleBagla(); Ses.Cal(Ses.Tur.Tik, 0.4f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
        }

        static bool ArayuzUstunde(Vector2 ekran) => EvDuzenle.ArayuzUstunde(ekran);

        /// Çocuğun görüntü kopyası (seviyedeki çocuktan; oyun bileşenleri sökülür, animasyonu boşta döner).
        void EvCocukKur()
        {
            var c = yonetici != null ? yonetici.cocuk : null; if (c == null || menuEv == null) return;
            var an = c.GetComponentInChildren<Animator>(); if (an == null) return;
            var tut = new GameObject("Cocuk"); tut.SetActive(false); tut.transform.SetParent(menuEv.transform, false);
            var g = Instantiate(an.gameObject, tut.transform); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity;
            foreach (var m in g.GetComponentsInChildren<MonoBehaviour>(true)) DestroyImmediate(m);
            foreach (var col in g.GetComponentsInChildren<Collider>(true)) DestroyImmediate(col);
            foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            var a2 = g.GetComponent<Animator>(); if (a2 != null) { a2.applyRootMotion = false; a2.cullingMode = AnimatorCullingMode.CullCompletely; }
            var bos = menuEv.BosHucre(new Vector2Int(menuEv.Oda.boyut.x / 2 + 1, menuEv.Oda.boyut.y / 3), new Vector2Int(2, 2));
            tut.transform.localPosition = new Vector3((bos.x + 1) * EvOda.H, 0f, (bos.y + 1) * EvOda.H);
            tut.transform.localRotation = Quaternion.Euler(0f, 200f, 0f);
            tut.SetActive(true);
            evCocuk = tut.transform;
        }

        // ---- arka plan (kullanıcı kararı 2026-12-16, HTML örneği A+C): her odanın altında çimenli bahçe adası (toprak
        // katmanlı), odalar arası basamak taşları, çalılar; arkada tepeler, ağaçlar, güneş, gökyüzü geçişi, kayan bulutlar.
        // Şimdilik Kutu3B keçe parçalar; Blender modelleri onaydan sonra bunların yerine geçer.
        void EvDekorKur()
        {
            var kok = new GameObject("Dekor").transform; kok.SetParent(menuEvKok, false);
            Color cim = new(0.56f, 0.72f, 0.44f), cimKoyu = new(0.44f, 0.62f, 0.36f), toprak = new(0.55f, 0.40f, 0.29f), tas = new(0.80f, 0.76f, 0.70f);
            var orta = Vector3.zero; int n = 0; EvOda onceki = null;
            foreach (var o in evOdalari)
            {
                var lp = o.transform.localPosition; var m = lp + new Vector3(o.En * 0.5f, 0f, o.Derin * 0.5f); orta += m; n++;
                DekorKutu(kok, m + new Vector3(0f, -0.33f, 0f), new Vector3(o.En + 2.4f, 0.28f, o.Derin + 2.4f), cim, 0.12f);
                DekorKutu(kok, m + new Vector3(0f, -0.75f, 0f), new Vector3(o.En + 2.2f, 0.6f, o.Derin + 2.2f), toprak, 0.08f);
                DekorKutu(kok, m + new Vector3(0f, -1.15f, 0f), new Vector3(o.En + 1.6f, 0.3f, o.Derin + 1.6f), toprak * 0.85f, 0.2f);
                // çalılar: odanın arka ve sol kenarında (kameradan uzak, odayı kapatmaz)
                DekorCali(kok, lp + new Vector3(-0.7f, 0f, o.Derin + 0.6f), 0.62f, cim, cimKoyu);
                DekorCali(kok, lp + new Vector3(o.En * 0.4f, 0f, o.Derin + 0.75f), 0.5f, cim, cimKoyu);
                DekorCali(kok, lp + new Vector3(-0.75f, 0f, o.Derin * 0.35f), 0.48f, cim, cimKoyu);
                if (onceki != null) // basamak taşları: önceki odanın sağ önünden bu odanın sol önüne
                {
                    var a = onceki.transform.localPosition + new Vector3(onceki.En + 0.4f, 0f, 0.3f); var b = lp + new Vector3(-0.4f, 0f, 0.3f);
                    for (int i = 0; i < 4; i++) DekorKutu(kok, Vector3.Lerp(a, b, (i + 0.5f) / 4f) + new Vector3(0f, -0.17f, 0f), new Vector3(0.3f, 0.06f, 0.22f), tas, 0.4f);
                }
                onceki = o;
            }
            if (n > 0) orta /= n;
            // arka plan: kameranın baktığı yönde (−x, +z) uzakta tepeler ve ağaçlar
            var ileri = new Vector3(-0.7071f, 0f, 0.7071f); var yan = new Vector3(0.7071f, 0f, 0.7071f);
            Color[] tepe = { new(0.69f, 0.82f, 0.58f), new(0.60f, 0.76f, 0.50f), new(0.53f, 0.70f, 0.45f) };
            for (int k = 0; k < 3; k++)
                for (int i = -2; i <= 2; i++)
                {
                    var p = orta + ileri * (16f - k * 3.5f) + yan * (i * 9f + k * 3f);
                    DekorKutu(kok, p + new Vector3(0f, -1.5f + (i + k) % 2 * 0.6f, 0f), new Vector3(11f, 5f + k, 7f), tepe[k], 0.5f);
                }
            for (int i = -3; i <= 3; i++)
            {
                var p = orta + ileri * (10f + (i & 1) * 1.5f) + yan * (i * 4.2f + 1f);
                DekorAgac(kok, p + new Vector3(0f, 0.2f, 0f), 0.9f + (i & 1) * 0.25f);
            }
            // güneş
            var gunes = orta + ileri * 30f + yan * 9f + new Vector3(0f, 12f, 0f);
            DekorKutu(kok, gunes, Vector3.one * 2.6f, new Color(1f, 0.86f, 0.45f), 0.5f);
            // gökyüzü düzlemi (kamera önünde, en uzakta)
            if (evGok == null)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "EvGok";
                var t = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < 64; y++) t.SetPixel(0, y, Color.Lerp(new Color(0.96f, 0.90f, 0.80f), new Color(0.66f, 0.82f, 0.92f), Mathf.SmoothStep(0f, 1f, y / 63f)));
                t.Apply(false, true);
                var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); mat.SetTexture("_BaseMap", t); mat.SetColor("_BaseColor", Color.white);
                q.GetComponent<MeshRenderer>().sharedMaterial = mat; q.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                evGok = q.transform;
            }
            // bulutlar: arkada, yukarıda; kamera yönüne dik kayar
            for (int i = 0; i < 6; i++)
            {
                var b = new GameObject("Bulut").transform; b.SetParent(kok, false);
                b.localPosition = orta + ileri * (18f + (i % 3) * 3f) + yan * (-12f + i * 5f) + new Vector3(0f, 5.5f + (i % 2) * 1.5f, 0f);
                b.localRotation = Quaternion.Euler(0f, -45f, 0f);
                float o = 1.4f + (i % 3) * 0.4f;
                DekorKutu(b, Vector3.zero, new Vector3(1.1f, 0.5f, 0.5f) * o, Color.white, 0.5f);
                DekorKutu(b, new Vector3(0.35f, 0.18f, 0f) * o, new Vector3(0.7f, 0.6f, 0.5f) * o, Color.white, 0.5f);
                DekorKutu(b, new Vector3(-0.38f, 0.08f, 0.05f) * o, new Vector3(0.55f, 0.45f, 0.45f) * o, new Color(0.97f, 0.97f, 0.98f), 0.5f);
                evBulutlar.Add(b);
            }
        }

        static void DekorCali(Transform ust, Vector3 yer, float boy, Color acik, Color koyu)
        {
            DekorKutu(ust, yer + new Vector3(0f, boy * 0.3f - 0.2f, 0f), Vector3.one * boy, koyu, 0.5f);
            DekorKutu(ust, yer + new Vector3(boy * 0.35f, boy * 0.25f - 0.25f, -boy * 0.2f), Vector3.one * boy * 0.7f, acik * 1.05f, 0.5f);
        }

        static void DekorAgac(Transform ust, Vector3 yer, float s)
        {
            DekorKutu(ust, yer + new Vector3(0f, 0.6f * s, 0f), new Vector3(0.22f, 1.2f, 0.22f) * s, new Color(0.48f, 0.32f, 0.21f), 0.3f);
            DekorKutu(ust, yer + new Vector3(0f, 1.6f * s, 0f), Vector3.one * 1.3f * s, new Color(0.40f, 0.60f, 0.33f), 0.5f);
            DekorKutu(ust, yer + new Vector3(-0.35f, 1.35f, 0.2f) * s, Vector3.one * 0.85f * s, new Color(0.50f, 0.70f, 0.40f), 0.5f);
            DekorKutu(ust, yer + new Vector3(0.3f, 2.0f, -0.1f) * s, Vector3.one * 0.7f * s, new Color(0.36f, 0.55f, 0.30f), 0.5f);
        }

        static void DekorKutu(Transform ust, Vector3 yer, Vector3 boy, Color renk, float kose)
        {
            var g = new GameObject("Parca", typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(ust, false); g.transform.localPosition = yer;
            var k = g.AddComponent<Kutu3B>(); k.boyut = boy; k.kose = kose; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk;
            g.SetActive(true);
        }
    }
}
