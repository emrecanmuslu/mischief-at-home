using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası — Meta Ev (Entegrasyon Aşama 5, 2026-12-19; tasarım Tasarim/Meta_Ev_Plani.md, tur 9 taslakları):
    /// - Ana sayfa (tur 9 · B): OYNA hafif sola çekilir, sağında çamgöbeği keçe **Evim** kartı (ev simgesi, aktif oda N/12,
    ///   alınabilir eşya sayısı / yeni oda rozeti, alınabilir eşya varsa hafif nabız).
    /// - Evim (tur 9 · A "Bahçe adası panoraması"): bütün ev tek çimenli adada (altında toprak), odalar hafif zikzak; aralarında
    ///   ağaç, çalı, taş patika (Blender keçe modelleri, Prefablar/Ev; Addressables "Ev/<ad>"). Kaydırınca / oklarla kamera odadan odaya geçer.
    ///   Ortadaki odanın altında keçe etiket (ad + N/12 çubuğu, bitmişse "Tamamlandı" mührü), altında Düzenle (kilitliyse
    ///   "OYNA · Seviye X"), sayfa noktaları. Kilitli oda çatılı + sallanan asma kilit + "Seviye N'de açılır".
    ///   Gök ve oda lambaları cihaz saatine göre gündüz / akşam / gece.
    /// - Düzenle ekranı: OyunAkisi.EvDuzen.cs.
    /// Performans: Evim açılınca yalnız gereken modeller Addressables'tan yüklenir (EvVarliklari), kapanınca her şey yok edilir, paketler bırakılır, Resources.UnloadUnusedAssets çağrılır; kendi
    /// kamerası çizer (gölge/son işlem yok), gerçek ışık eklenmez (lambalar keçe parıltı).
    public partial class OyunAkisi
    {
        Transform menuEvKok; readonly List<EvOda> evOdalari = new(); EvOda menuEv;
        Camera evKam; Transform evCocuk, evGok; float evNefes;
        readonly List<Transform> evBulutlar = new();
        int evOdak; Vector3 evHedef; float evYaricap, evPy = 0.6f; bool evIlk;
        float evSurukBas = -1f, evSurukX, evSurukY; // kaydırma
        RectTransform evEkran, evUst, evPano; TMP_Text evBaslikYazi;
        TMP_Text evYildizYazi; RectTransform evReklam, evYildizArti; Image[] evReklamNokta;
        // pano (genel görünüm) öğeleri
        RectTransform evEtiket, evEtiketDolgu, evMuhur, evBuyukDugme, evSolOk, evSagOk, evRozet; TMP_Text evEtiketAd, evEtiketAlt, evBuyukYazi, evRozetYazi;
        readonly List<Kece> evNoktalar = new();
        Texture2D evGokDoku;
        bool KutuAcik => kutuAcilisi != null && kutuAcilisi.Acik;
        const int ReklamYildiz = 2, ReklamYildizGunluk = 3;
        // Evim kartı (ana sayfa)
        RectTransform evKart, evKartRozet; TMP_Text evKartAlt, evKartRozetYazi;
        Vector2 oynaAsilBoy, oynaAsilYer; bool oynaOkundu;

        /// Saat testi (editör/ekran görüntüsü): -1 cihaz saati, 0 gündüz, 1 akşam, 2 gece.
        public static int EvSaatTest = -1;
        // gün ışığı (Evim kapanınca geri döner)
        Light evGunes; Color evGunesRenk, evAmbient, evAmbientEkvator, evAmbientYer; float evGunesGuc; bool evIsikSaklandi;

        EvArayuz EvS => EvArayuz.Ornek;
        static ArayuzAyarlari AyEv => ArayuzAyarlari.Ornek;

        // ===================================================== ana sayfa: Evim kartı =====================================================
        /// Tur 9 · B (anamenu_evim.html, kullanıcı seçimi): OYNA + Evim kartı ekran ortasında simetrik tek satır (taslakta 24 px kenar
        /// payı, OYNA 198 px, ara 10 px, kart 104 px; 1080 birimde ×3). OYNA yuvarlatılmış dikdörtgene döner (taslak 26 px köşe), yazıları
        /// taslak oranında; kart: ev simgesi, "Evim", etkin oda N/12, köşeden taşan kırmızı rozet. Kart nabız atmaz (taslakta yalnız OYNA
        /// nabızlı). Çalışırken uygulanır (sahne kurucuya dokunulmaz); ev içeriği yoksa OYNA eski hâlinde kalır.
        void EvDugmeKur()
        {
            if (EvListesi.Ornek == null || EvListesi.Ornek.Sayi == 0 || oynaDugmesi == null) return;
            var oyna = (RectTransform)oynaDugmesi.transform;
            if (!oynaOkundu) { oynaAsilBoy = oyna.sizeDelta; oynaAsilYer = oyna.anchoredPosition; oynaOkundu = true; }
            const float satirEn = 936f, kartEn = 312f, ara = 30f, oynaEn = satirEn - kartEn - ara; // 594
            float boy = oynaAsilBoy.y, k = boy / 246f; // taslak satır yüksekliği 82 px = 246 birim
            oyna.sizeDelta = new Vector2(oynaEn, boy);
            oyna.anchoredPosition = new Vector2(oynaAsilYer.x - satirEn * 0.5f + oynaEn * oyna.pivot.x, oynaAsilYer.y);
            foreach (var t in oyna.GetComponentsInChildren<TMP_Text>(true))
            {
                var r = t.rectTransform; bool alt = t.name == "Alt";
                r.sizeDelta = new Vector2(oynaEn - 70f, alt ? 66f : 130f);
                r.anchoredPosition = new Vector2(0f, (alt ? -51f : 19f) * k);
                t.enableAutoSizing = true; t.fontSizeMax = (alt ? 45f : 96f) * k; t.fontSizeMin = alt ? 24f : 40f; t.fontSize = t.fontSizeMax;
                t.textWrappingMode = TextWrappingModes.NoWrap;
            }
            var ok = oyna.GetComponent<Kece>(); if (ok != null) { ok.yaricap = 78f * k; ok.Kur(); }
            var ay = AyEv;
            evKart = Mekanik.Kece("EvimKarti", oyna.parent, new Vector2(kartEn, boy), ay != null ? ay.camgobegi : Mekanik.KeceYesil, 72f * k);
            evKart.anchorMin = evKart.anchorMax = oyna.anchorMin; evKart.pivot = oyna.pivot;
            evKart.anchoredPosition = new Vector2(oynaAsilYer.x + satirEn * 0.5f - kartEn * (1f - evKart.pivot.x), oynaAsilYer.y);
            var kg = evKart.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            // taslak: sütun ortalı, simge 28 px, "Evim" 16 px, ilerleme 11 px, aralar 2 px
            if (EvS != null && EvS.ev != null) EvSimgeKoy(evKart, EvS.ev, 84f * k, new Vector2(0f, 42f * k), Color.white);
            var y = Mekanik.Yazi("Yazi", evKart, new Vector2(kartEn - 36f, 70f), new Vector2(0f, -30f * k), 48f * k, Color.white, Dil.T("ev.dugme", "Evim"));
            y.enableAutoSizing = true; y.fontSizeMax = 48f * k; y.fontSizeMin = 24f; y.textWrappingMode = TextWrappingModes.NoWrap;
            evKartAlt = Mekanik.Yazi("Alt", evKart, new Vector2(kartEn - 36f, 40f), new Vector2(0f, -76f * k), 33f * k, new Color(1f, 1f, 1f, 0.9f), "");
            evKartRozet = Mekanik.Kece("Rozet", evKart, new Vector2(60, 60), ay != null ? ay.kiremit : Mekanik.KeceKirmizi, 30, false);
            evKartRozet.anchorMin = evKartRozet.anchorMax = new Vector2(1f, 1f); evKartRozet.anchoredPosition = new Vector2(-21f, -18f); // taslak: sağdan 3, üstten 4 px taşar
            evKartRozetYazi = Mekanik.Yazi("Sayi", evKartRozet, new Vector2(56, 52), Vector2.zero, 34, Color.white, "");
            evKart.gameObject.AddComponent<Button>().onClick.AddListener(EvimAc);
            Ev.Degisti += EvKartYenile;
            EvKartYenile();
        }

        /// Kart: aktif oda N/12, rozet (alınabilir eşya sayısı; yeni oda açıldıysa "!").
        void EvKartYenile()
        {
            if (evKart == null) return;
            int no = Ev.EtkinOdaNo; Ev.OzetIlerleme(no, out int al, out int top);
            evKartAlt.text = top > 0 ? Dil.F("ev.kartIlerleme", "{0}/{1}", al, top) : "";
            int n = Ev.AlinabilirSayi(); bool yeni = Ev.YeniOdaVar;
            evKartRozet.gameObject.SetActive(n > 0 || yeni);
            evKartRozetYazi.text = yeni ? "!" : n > 9 ? "9+" : n.ToString();
        }

        /// Ana sayfaya dönüşte: yeni açılan oda varsa bir kez haber verilir (kartta "!" rozeti Evim'e girilene dek kalır).
        void EvYeniOdaKontrol()
        {
            var ad = Ev.YeniAcilanOda();
            EvKartYenile();
            if (ad != null) Tween.Delay(this, 1.1f, a => { if (a.anaEkran.gameObject.activeSelf) a.Bildir(Dil.F("ev.yeniOdaBildirim", "Yeni oda açıldı: {0}! Evim'de seni bekliyor.", ad)); }, useUnscaledTime: true);
        }

        // ===================================================== aç / kapat =====================================================
        void EvimAc()
        {
            if (Mesgul()) return;
            Ses.Cal(Ses.Tur.Tik, 0.6f); Titresim.Cal(Titresim.Tur.Secim);
            if (anaEkran.gameObject.activeSelf) Gotur(anaEkran, () => anaEkran.gameObject.SetActive(false));
            // Meta Ev modelleri (Addressables) geçiş sürerken eşzamansız yüklenir; geçiş bitince hazırsa hemen, değilse bitince açılır
            // (yerel paket: genelde geçişten önce biter). 1,5 sn'de bitmezse eksikler kurulumda eşzamanlı tamamlanır (donma değil, yedek).
            bool gecti = false, acildi = false;
            void Ac(bool zorla)
            {
                if (acildi || !gecti || !zorla && !EvVarliklari.Hazir) return; acildi = true;
                PencereCanli(false);
                if (!EvSahneAc()) { AnaEkranaDon(); return; }
                EvEkranKur(); KilidiAc(0.4f);
                Ev.YeniOdaGoruldu();
                Analiz.Olay("ev_open", ("yildiz", Ev.Harcanabilir), ("alinabilir", Ev.AlinabilirSayi()));
            }
            EvVarliklari.EvimHazirla(() => { if (this != null) Ac(false); });
            Tween.Delay(this, 0.2f, _ => { gecti = true; Ac(false); }, useUnscaledTime: true);
            Tween.Delay(this, 1.5f, _ => { gecti = true; Ac(true); }, useUnscaledTime: true);
        }

        void EvimKapat()
        {
            if (Mesgul()) return;
            Ses.Cal(Ses.Tur.Tik, 0.6f);
            EvKapatHemen();
            AnaEkranaDon();
        }

        void EvKapatHemen()
        {
            EvEkranKaldir();
            EvPencereKaldir();
            // Evim'in modelleri (Addressables) nesneler yok edildikten bir an sonra bırakılır, sonra kalan dokular/ağlar
            // (Meta_Ev_Plani: yalnız Evim açıkken yüklü)
            EvVarliklari.Birak(() => Resources.UnloadUnusedAssets());
        }

        /// Android geri tuşu / Esc (Update'ten): kartpostal → oturum → Düzenle → Evim kapanır.
        bool EvGeri()
        {
            if (evEkran == null) return false;
            if (Dokunma.Kilitli || KutuAcik) return true;
            if (evKartpostal != null) { EvKartpostalKapat(); return true; }
            if (sekilDeneme >= 0) { SekilVazgec(); return true; }
            if (duzen != null && duzen.Oturum) { duzen.Vazgec(); return true; }
            if (evDuzenModu) { EvPanoyaDon(); return true; }
            EvimKapat(); return true;
        }

        // ===================================================== sahne =====================================================
        bool EvSahneAc()
        {
            var l = EvListesi.Ornek; if (l == null || l.Sayi == 0 || Ev.MenuOdasi == null) return false;
            if (menuEvKok == null) EvKur();
            Performans.EvDurumu(true); // Evim: sürükleme ve kamera akıcı kalsın (60 kare)
            if (evKam == null)
            {
                evKam = new GameObject("EvKamerasi").AddComponent<Camera>();
                evKam.clearFlags = CameraClearFlags.SolidColor; evKam.backgroundColor = new Color(0.95f, 0.90f, 0.81f);
                evKam.fieldOfView = 30f; evKam.nearClipPlane = 0.3f; evKam.farClipPlane = 80f;
                var ek = evKam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>() ?? evKam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                ek.renderShadows = false; ek.renderPostProcessing = false;
            }
            evKam.targetTexture = null; evKam.enabled = true;
            evKam.depth = (dunyaKamera != null ? dunyaKamera.depth : 0f) + 1f; // dünya kamerası menüde hiçbir şey çizmez; ev onun üstünde
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(false);
            FiltreGoster(false); // duvar kâğıdı kalkınca ev kamerasının kadraj çizgileri (KAYIT, köşeler) görünmesin
            if (evGok != null) evGok.gameObject.SetActive(true);
            evDuzenModu = false; evIlk = true; EvKameraUygula(0f);
            EvAtmosfer();
            return true;
        }

        /// Bütün evi kurar: açılış seviyesine ulaşılan odalar açık, öbürleri kilitli (çatılı, asma kilitli).
        void EvKur()
        {
            var l = EvListesi.Ornek; var menuOda = Ev.MenuOdasi;
            menuEvKok = new GameObject("MetaEv").transform; menuEvKok.position = EvOda.Kok;
            evOdalari.Clear(); evOdak = 0;
            for (int i = 0; i < l.Sayi; i++)
            {
                var o = EvListesi.Oda(l.odalar[i]); if (o == null) continue;
                var e = EvOda.Kur(o, menuEvKok, Ev.OdaAcik(o) || i == 0);
                evOdalari.Add(e);
                if (menuOda != null && o.kimlik == menuOda.kimlik) { menuEv = e; evOdak = evOdalari.Count - 1; }
            }
            if (menuEv == null && evOdalari.Count > 0) menuEv = evOdalari[0];
            EvCocukKur(); EvDekorKur();
        }

        void FiltreGoster(bool ac)
        {
            var c = kameraFiltresi != null ? kameraFiltresi.GetComponentInParent<Canvas>() : null;
            if (c != null) c.rootCanvas.enabled = ac;
        }

        void EvPencereKaldir()
        {
            Performans.EvDurumu(false);
            EvAtmosferGeri();
            if (evKam != null) { evKam.enabled = false; evKam.ResetProjectionMatrix(); }
            if (menuEvKok != null) { Destroy(menuEvKok.gameObject); menuEvKok = null; }
            evOdalari.Clear(); menuEv = null; evCocuk = null; evBulutlar.Clear(); evSurukBas = -1f;
            if (evGok != null) evGok.gameObject.SetActive(false);
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(kameraMenude);
            FiltreGoster(true);
        }

        EvOda OdakOda => evOdalari.Count > 0 ? evOdalari[Mathf.Clamp(evOdak, 0, evOdalari.Count - 1)] : null;

        // ===================================================== kamera =====================================================
        /// Kamera odaktaki odaya aynı izometrik açıdan bakar (yaw −45°, ~34° yukarıdan), hafif nefes alır. Genel görünümde oda
        /// daha uzakta (komşu odalar kenarda görünür); Düzenle'de yaklaşır, oda üst bar ile çekmece arasına oturur.
        void EvKameraUygula(float dt)
        {
            if (evKam == null || evOdalari.Count == 0) return;
            var oda = OdakOda;
            var hedef = oda.Merkez + new Vector3(0f, 0.55f, 0f);
            float ae = oda.En + 1.6f, ad = oda.Derin + 1.6f;
            float r = Mathf.Sqrt(ae * ae + ad * ad) * 0.5f * 0.85f;
            float py = 0.55f, dolum = 0.76f;
            if (evDuzenModu)
            {
                bool gizli = duzen != null && duzen.Oturum || sekilDeneme >= 0;
                py = gizli ? 0.50f : cekmeceBuyuk ? 0.78f : 0.62f; dolum = gizli ? 0.98f : cekmeceBuyuk ? 0.55f : 0.86f;
            }
            float k = evIlk ? 1f : 1f - Mathf.Exp(-dt * 5f); evIlk = false;
            evHedef = Vector3.Lerp(evHedef, hedef, k); evYaricap = Mathf.Lerp(evYaricap, r / dolum, k); evPy = Mathf.Lerp(evPy, py, k);
            float yaw = -45f + Mathf.Sin(evNefes * 0.3f) * (evDuzenModu ? 0.8f : 3f), pitch = 34f + Mathf.Sin(evNefes * 0.21f + 1f) * (evDuzenModu ? 0.3f : 1f);
            var yon = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
            var sag = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            float yarim = evKam.fieldOfView * 0.5f * Mathf.Deg2Rad * 0.42f;
            float yatay = Mathf.Atan(Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad) * evKam.aspect) * 0.95f;
            float d = evYaricap / Mathf.Sin(Mathf.Min(yarim, yatay));
            float surukle = evSurukBas >= 0f && !evDuzenModu ? -(evSurukX - evSurukBas) / Mathf.Max(1f, Screen.width) * evYaricap * 1.2f : 0f;
            evKam.transform.SetPositionAndRotation(evHedef + sag * surukle - yon * d, Quaternion.LookRotation(yon));
            evKam.ResetProjectionMatrix();
            var m = evKam.projectionMatrix; m[1, 2] = -(2f * evPy - 1f); evKam.projectionMatrix = m; // odayı ekranda py yüksekliğine kaydır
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
            EvHapGuncelle();
            foreach (var b in evBulutlar)
            {
                if (b == null) continue;
                var p = b.localPosition; float h = dt * 0.12f * (0.7f + (b.GetSiblingIndex() % 3) * 0.2f);
                p.x += h; p.z += h;
                if (p.x > evBulutSinir) { p.x -= 60f; p.z -= 60f; }
                b.localPosition = p;
            }
            // kilitli odaların asma kilidi hafifçe sallanır
            for (int i = 0; i < evOdalari.Count; i++)
            {
                var kt = evOdalari[i].KilitT; if (kt == null) continue;
                kt.localRotation = Quaternion.Euler(0f, -45f, Mathf.Sin(evNefes * 1.7f + i) * 7f);
            }
        }
        float evBulutSinir;

        /// Genel görünümde sağa-sola kaydırma (arayüze değmeyen dokunuş); kıpırdamadan dokunuş odaya: açıksa Düzenle, kilitliyse
        /// kilit sallanır ve koşul söylenir.
        void EvKaydir()
        {
            var p = Pointer.current; if (p == null) return;
            bool serbest = evEkran != null && !evDuzenModu && !Dokunma.Kilitli && !KutuAcik && evKartpostal == null;
            var pos = p.position.ReadValue();
            if (p.press.wasPressedThisFrame && serbest && !EvDuzenle.ArayuzUstunde(pos)) { evSurukBas = pos.x; evSurukX = pos.x; evSurukY = pos.y; }
            if (evSurukBas < 0f) return;
            if (p.press.isPressed && serbest) { evSurukX = pos.x; return; }
            float dx = evSurukX - evSurukBas, bas = evSurukBas; evSurukBas = -1f;
            if (!serbest) return;
            if (Mathf.Abs(dx) < Screen.width * 0.03f) { EvOdayaDokun(new Vector2(bas, evSurukY)); return; }
            if (Mathf.Abs(dx) < Screen.width * 0.08f) return;
            EvOdakDegis(evOdak + (dx < 0f ? 1 : -1));
        }

        void EvOdakDegis(int yeni)
        {
            yeni = Mathf.Clamp(yeni, 0, evOdalari.Count - 1);
            if (yeni == evOdak) { Ses.Cal(Ses.Tur.Tik, 0.3f, 0.7f); return; }
            evOdak = yeni; EvPanoYaz(); EvCocukTasi();
            Ses.Cal(Ses.Tur.Tik, 0.4f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f);
        }

        void EvOdayaDokun(Vector2 ekran)
        {
            var isin = evKam.ScreenPointToRay(ekran);
            for (int i = 0; i < evOdalari.Count; i++)
            {
                var o = evOdalari[i];
                var b = new Bounds(o.Merkez + Vector3.up * o.Yuksek * 0.5f, new Vector3(o.En, o.Yuksek + 1f, o.Derin));
                if (!b.IntersectRay(isin)) continue;
                if (i != evOdak) { EvOdakDegis(i); return; }
                if (o.AcikOda) EvDuzenleAc();
                else EvKilitliDokun(o);
                return;
            }
        }

        void EvKilitliDokun(EvOda o)
        {
            if (o.KilitT != null) Tween.PunchScale(o.KilitT, Vector3.one * 0.25f, 0.4f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Ret, 0.5f); Titresim.Cal(Titresim.Tur.Uyari);
            EvBildir(Dil.F("ev.kilitliKosul", "Seviye {0}'de açılır", o.Oda.acilisSeviye));
        }

        // ===================================================== arayüz: ortak =====================================================
        /// Evim ekranı: üst bar (Geri, başlık, yıldız sayacı + reklam hapı), genel görünüm öğeleri; Düzenle arayüzü ayrı kökte.
        void EvEkranKur()
        {
            var ay = AyEv;
            var g = new GameObject("EvEkrani", typeof(RectTransform)); g.transform.SetParent(Mekanik.Katman, false);
            evEkran = (RectTransform)g.transform; evEkran.anchorMin = Vector2.zero; evEkran.anchorMax = Vector2.one; evEkran.offsetMin = evEkran.offsetMax = Vector2.zero;
            if (g.GetComponent<GuvenliAlan>() == null) g.AddComponent<GuvenliAlan>();
            // ---- üst bar
            evUst = Tam("Ust", evEkran);
            var geri = EvDugme("Geri", evUst, new Vector2(120, 120), Mekanik.KeceKrem, new Vector2(0f, 1f), new Vector2(36f, -110f), 60f, () => { if (!EvGeri()) EvimKapat(); });
            if (EvS != null && EvS.ok != null) { var s = EvSimgeKoy(geri, EvS.ok, 50f, Vector2.zero, ay != null ? ay.yaziKahve : Mekanik.KeceKahve); s.rectTransform.localEulerAngles = new Vector3(0f, 0f, -90f); }
            else Mekanik.Yazi("Yazi", geri, new Vector2(100, 90), Vector2.zero, 60, Mekanik.KeceKahve, "<");
            var bas = EvKece("Baslik", evUst, new Vector2(420, 120), Mekanik.KeceKrem, new Vector2(0.5f, 1f), new Vector2(0f, -110f), 50f);
            evBaslikYazi = Mekanik.Yazi("Yazi", bas, new Vector2(390, 64), new Vector2(0f, 0f), 50, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, Dil.T("ev.baslik", "Evim"));
            evBaslikCubuk = EvCubuk(bas, new Vector2(300, 14), new Vector2(0f, -6f), out evBaslikDolgu);
            evBaslikAlt = Mekanik.Yazi("Alt", bas, new Vector2(390, 40), new Vector2(0f, -34f), 26, ay != null ? ay.yaziKahve * 0.85f : Mekanik.KeceKahve, "");
            EvBaslikModu(false);
            // yıldız sayacı ve reklam hapı (sağ üst)
            var yb = EvKece("Yildiz", evUst, new Vector2(210, 110), Mekanik.KeceKrem, new Vector2(1f, 1f), new Vector2(-36f, -115f), 50f);
            if (EvS != null && EvS.yildiz != null) EvSimgeKoy(yb, EvS.yildiz, 64f, new Vector2(-55f, 2f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
            evYildizYazi = Mekanik.Yazi("Sayi", yb, new Vector2(120, 80), new Vector2(34f, 0f), 54, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, "");
            // yıldız paketi (2026-12-20): sayaca dokununca dükkân yıldız kipinde açılır; köşedeki "+" düğme olduğunu söyler
            var ybk = yb.GetComponent<Kece>(); if (ybk != null && ybk.Govde != null) ybk.Govde.raycastTarget = true;
            yb.gameObject.AddComponent<Button>().onClick.AddListener(() => { Ses.Cal(Ses.Tur.Tik, 0.5f, 1.1f); Tween.PunchScale(yb, Vector3.one * 0.08f, 0.25f, 6, useUnscaledTime: true); YildizDukkanAc(); });
            evYildizArti = Mekanik.Kece("Arti", yb, new Vector2(54, 54), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, 27, false);
            evYildizArti.anchorMin = evYildizArti.anchorMax = new Vector2(0f, 0f); evYildizArti.anchoredPosition = new Vector2(4f, 6f);
            Mekanik.Yazi("Yazi", evYildizArti, new Vector2(50, 50), new Vector2(0f, 2f), 42, Color.white, "+");
            evReklam = EvDugme("ReklamYildiz", evUst, new Vector2(230, 78), ay != null ? ay.camgobegi : Mekanik.KeceYesil, new Vector2(1f, 1f), new Vector2(-36f, -240f), 39f, ReklamYildizAl);
            Mekanik.Yazi("Arti", evReklam, new Vector2(70, 60), new Vector2(-75f, 2f), 34, Color.white, Dil.F("ev.reklamArti", "+{0}", ReklamYildiz));
            if (EvS != null && EvS.yildiz != null) EvSimgeKoy(evReklam, EvS.yildiz, 36f, new Vector2(-34f, 2f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
            if (EvS != null && EvS.oynat != null) EvSimgeKoy(evReklam, EvS.oynat, 38f, new Vector2(6f, 1f), Color.white);
            evReklamNokta = new Image[ReklamYildizGunluk];
            for (int i = 0; i < ReklamYildizGunluk; i++)
            {
                var n = Mekanik.Duz("Nokta" + i, evReklam, new Vector2(14, 14), Color.white); n.anchoredPosition = new Vector2(46f + i * 22f, 1f);
                evReklamNokta[i] = n.GetComponent<Image>(); if (ay != null && ay.keceSprite != null) { evReklamNokta[i].sprite = ay.keceSprite; }
            }
            // ---- genel görünüm öğeleri
            evPano = Tam("Pano", evEkran);
            evSolOk = EvDugme("SolOk", evPano, new Vector2(110, 110), Mekanik.KeceKrem, new Vector2(0f, 0.5f), new Vector2(30f, 260f), 55f, () => EvOdakDegis(evOdak - 1));
            evSagOk = EvDugme("SagOk", evPano, new Vector2(110, 110), Mekanik.KeceKrem, new Vector2(1f, 0.5f), new Vector2(-30f, 260f), 55f, () => EvOdakDegis(evOdak + 1));
            if (EvS != null && EvS.ok != null)
            {
                EvSimgeKoy(evSolOk, EvS.ok, 46f, Vector2.zero, ay != null ? ay.yaziKahve : Mekanik.KeceKahve).rectTransform.localEulerAngles = new Vector3(0, 0, -90f);
                EvSimgeKoy(evSagOk, EvS.ok, 46f, Vector2.zero, ay != null ? ay.yaziKahve : Mekanik.KeceKahve).rectTransform.localEulerAngles = new Vector3(0, 0, 90f);
            }
            evEtiket = EvKece("Etiket", evPano, new Vector2(640, 170), Mekanik.KeceKrem, new Vector2(0.5f, 0f), new Vector2(0f, 400f), 40f);
            evEtiketAd = Mekanik.Yazi("Ad", evEtiket, new Vector2(600, 64), new Vector2(0f, 38f), 52, ay != null ? ay.yaziKahve : Mekanik.KeceKahve, "");
            EvCubuk(evEtiket, new Vector2(520, 24), new Vector2(0f, -16f), out evEtiketDolgu);
            evEtiketAlt = Mekanik.Yazi("Alt", evEtiket, new Vector2(600, 40), new Vector2(0f, -52f), 32, ay != null ? ay.yaziKahve * 0.85f : Mekanik.KeceKahve, "");
            evMuhur = EvKece("Muhur", evEtiket, new Vector2(270, 74), ay != null ? ay.camgobegi : Mekanik.KeceYesil, new Vector2(1f, 1f), new Vector2(40f, 30f), 37f);
            evMuhur.localEulerAngles = new Vector3(0, 0, -8f);
            Mekanik.Yazi("Yazi", evMuhur, new Vector2(196, 60), new Vector2(-22f, 0f), 32, Color.white, Dil.T("ev.tamamlandi", "Tamamlandı"));
            if (EvS != null && EvS.tik != null) EvSimgeKoy(evMuhur, EvS.tik, 34f, new Vector2(98f, 0f), Color.white); // font ✓ içermiyor
            var mg = evMuhur.GetComponent<Kece>(); if (mg != null && mg.Govde != null) mg.Govde.raycastTarget = true;
            evMuhur.gameObject.AddComponent<Button>().onClick.AddListener(() => { var o = OdakOda; if (o != null && Ev.Tamam(o.Oda)) EvKartpostalAc(o.Oda, false); });
            evBuyukDugme = EvDugme("BuyukDugme", evPano, new Vector2(560, 160), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, new Vector2(0.5f, 0f), new Vector2(0f, 190f), 60f, EvBuyukTik);
            evBuyukYazi = Mekanik.Yazi("Yazi", evBuyukDugme, new Vector2(500, 110), Vector2.zero, 66, Color.white, "");
            evRozet = Mekanik.Kece("Rozet", evBuyukDugme, new Vector2(70, 70), ay != null ? ay.kiremit : Mekanik.KeceKirmizi, 35, false);
            evRozet.anchorMin = evRozet.anchorMax = new Vector2(1f, 1f); evRozet.anchoredPosition = new Vector2(-10f, -10f);
            evRozetYazi = Mekanik.Yazi("Sayi", evRozet, new Vector2(64, 60), Vector2.zero, 38, Color.white, "");
            evNoktalar.Clear();
            var nk = Tam("Noktalar", evPano);
            for (int i = 0; i < evOdalari.Count; i++)
            {
                var n = Mekanik.Kece("Nokta" + i, nk, new Vector2(26, 26), Mekanik.KeceKrem, 13, false, false);
                n.anchorMin = n.anchorMax = new Vector2(0.5f, 0f); n.anchoredPosition = new Vector2((i - (evOdalari.Count - 1) * 0.5f) * 44f, 120f);
                evNoktalar.Add(n.GetComponent<Kece>());
            }
            EvPanoYaz();
            EvYildizYaz();
            Ev.Degisti += EvYildizYaz;
            Getir(evUst, 0.05f); Getir(evPano, 0.15f);
        }

        void EvEkranKaldir()
        {
            Ev.Degisti -= EvYildizYaz;
            EvKartpostalKapat();
            if (duzen != null) { Destroy(duzen); duzen = null; }
            if (evEkran != null) { Destroy(evEkran.gameObject); evEkran = null; }
            evDuzenModu = false; sekilDeneme = -1; katalogIcerik = null; evCekmece = null; evHap = null;
            if (evGokDoku != null) { Destroy(evGokDoku); evGokDoku = null; }
        }

        /// Genel görünüm yazıları: odanın adı, ilerleme, mühür, büyük düğme (Düzenle / OYNA · Seviye X), oklar, noktalar.
        void EvPanoYaz()
        {
            if (evEtiket == null || evOdalari.Count == 0) return;
            var o = OdakOda; var ay = AyEv;
            evEtiketAd.text = o.Oda.Ad;
            int al = Ev.AlinanSayi(o.Oda), top = o.Oda.EsyaSayi;
            bool tamam = Ev.Tamam(o.Oda);
            evMuhur.gameObject.SetActive(o.AcikOda && tamam);
            evEtiketDolgu.parent.gameObject.SetActive(o.AcikOda && top > 0);
            if (o.AcikOda) { EvCubukYaz(evEtiketDolgu, top > 0 ? al / (float)top : 0f); evEtiketAlt.text = top > 0 ? Dil.F("ev.esyaSayi", "{0}/{1} eşya", al, top) : Dil.T("ev.yakinda", "Bu odanın eşyaları yakında!"); }
            else evEtiketAlt.text = Dil.F("ev.kilitliKosul", "Seviye {0}'de açılır", o.Oda.acilisSeviye);
            evEtiketAlt.rectTransform.anchoredPosition = new Vector2(0f, o.AcikOda && top > 0 ? -52f : -22f);
            if (o.AcikOda)
            {
                evBuyukYazi.text = Dil.T("ev.duzenle", "Düzenle");
                int n = EvOdaAlinabilir(o.Oda);
                evRozet.gameObject.SetActive(n > 0); evRozetYazi.text = n > 9 ? "9+" : n.ToString();
                EvRenk(evBuyukDugme, ay != null ? ay.turuncu : Mekanik.KeceKirmizi);
            }
            else
            {
                evBuyukYazi.text = HepsiBitti ? Dil.T("ev.oyna", "OYNA") : Dil.F("ev.oynaSeviye", "OYNA · Seviye {0}", OynanacakSeviye + 1);
                evRozet.gameObject.SetActive(false);
                EvRenk(evBuyukDugme, ay != null ? ay.camgobegi : Mekanik.KeceYesil);
            }
            evSolOk.gameObject.SetActive(evOdak > 0); evSagOk.gameObject.SetActive(evOdak < evOdalari.Count - 1);
            for (int i = 0; i < evNoktalar.Count; i++) if (evNoktalar[i] != null) evNoktalar[i].RenkAyarla(i == evOdak ? (ay != null ? ay.turuncu : Mekanik.KeceSari) : new Color(0.96f, 0.91f, 0.80f, 0.7f));
            Tween.PunchScale(evEtiket, Vector3.one * 0.05f, 0.25f, 5, useUnscaledTime: true);
        }

        void EvBuyukTik()
        {
            var o = OdakOda; if (o == null) return;
            if (o.AcikOda) { EvDuzenleAc(); return; }
            // kilitli oda: oyuna dön (Seviye X)
            if (Mesgul()) return;
            EvKapatHemen();
            Dokunma.Kilitli = false;
            Oyna();
        }

        int EvOdaAlinabilir(EvOdasi o)
        {
            if (o?.esyalar == null) return 0; int n = 0, b = Ev.Harcanabilir;
            foreach (var e in o.esyalar) if (e != null && !Ev.Alindi(o, e) && Ev.Acik(o, e) && e.fiyat <= b) n++;
            return n;
        }

        void EvYildizYaz()
        {
            if (evYildizYazi != null) evYildizYazi.text = Ev.Harcanabilir.ToString();
            if (evReklam != null)
            {
                int kalan = ReklamYildizKalan;
                for (int i = 0; i < evReklamNokta.Length; i++) if (evReklamNokta[i] != null) evReklamNokta[i].color = i < kalan ? Color.white : new Color(1f, 1f, 1f, 0.3f);
                evReklam.GetComponent<Button>().interactable = kalan > 0;
                var kg = evReklam.GetComponent<Kece>(); if (kg != null) kg.RenkAyarla(kalan > 0 ? (AyEv != null ? AyEv.camgobegi : Mekanik.KeceYesil) : new Color(0.62f, 0.62f, 0.58f));
            }
            if (evEtiket != null && !evDuzenModu) EvPanoYazSessiz();
            if (evDuzenModu) EvDuzenBaslikYaz();
        }

        void EvPanoYazSessiz() { var o = OdakOda; if (o == null || evRozet == null || !o.AcikOda) return; int n = EvOdaAlinabilir(o.Oda); evRozet.gameObject.SetActive(n > 0); evRozetYazi.text = n > 9 ? "9+" : n.ToString(); }

        int ReklamYildizKalan => Kayit.GetInt("ev.reklamGun", 0) == Bugun ? Mathf.Max(0, ReklamYildizGunluk - Kayit.GetInt("ev.reklamSayi", 0)) : ReklamYildizGunluk;

        void ReklamYildizAl()
        {
            if (ReklamYildizKalan <= 0) { EvBildir(Dil.T("ev.reklamYarin", "Yarın yine gel")); return; }
            Reklam.OdulluGoster("evYildiz", izledi =>
            {
                if (!izledi) return;
                if (Kayit.GetInt("ev.reklamGun", 0) != Bugun) { Kayit.SetInt("ev.reklamGun", Bugun); Kayit.SetInt("ev.reklamSayi", 0); }
                Kayit.SetInt("ev.reklamSayi", Kayit.GetInt("ev.reklamSayi", 0) + 1);
                Ev.YildizEkle(ReklamYildiz, "reklam");
                Ses.Cal(Ses.Tur.Yildiz, 0.6f, 1.1f); Titresim.Cal(Titresim.Tur.Secim);
                if (evYildizYazi != null) Tween.PunchScale(evYildizYazi.transform.parent, Vector3.one * 0.2f, 0.35f, 8, useUnscaledTime: true);
            });
        }

        // ---- küçük arayüz yardımcıları
        static RectTransform Tam(string ad, Transform ust)
        {
            var r = new GameObject(ad, typeof(RectTransform)).GetComponent<RectTransform>(); r.SetParent(ust, false);
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; return r;
        }

        static RectTransform EvKece(string ad, Transform ust, Vector2 boy, Color renk, Vector2 capa, Vector2 yer, float yaricap)
        {
            var d = Mekanik.Kece(ad, ust, boy, renk, yaricap);
            d.anchorMin = d.anchorMax = capa; d.pivot = capa; d.anchoredPosition = yer;
            return d;
        }

        static RectTransform EvDugme(string ad, Transform ust, Vector2 boy, Color renk, Vector2 capa, Vector2 yer, float yaricap, UnityEngine.Events.UnityAction tik)
        {
            var d = EvKece(ad, ust, boy, renk, capa, yer, yaricap);
            var kg = d.GetComponent<Kece>(); if (kg != null && kg.Govde != null) kg.Govde.raycastTarget = true;
            var b = d.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => { Tween.PunchScale(d, Vector3.one * -0.08f, 0.2f, 4, useUnscaledTime: true); Ses.Cal(Ses.Tur.Tik, 0.5f); Titresim.Cal(Titresim.Tur.Secim, 0.5f); });
            b.onClick.AddListener(tik);
            return d;
        }

        static Image EvSimgeKoy(Transform ust, Sprite s, float boy, Vector2 yer, Color renk)
        {
            var i = new GameObject("Simge", typeof(RectTransform), typeof(Image)).GetComponent<Image>(); i.transform.SetParent(ust, false);
            i.sprite = s; i.preserveAspect = true; i.raycastTarget = false; i.color = renk;
            i.rectTransform.sizeDelta = new Vector2(boy, boy); i.rectTransform.anchoredPosition = yer;
            return i;
        }

        /// İlerleme çubuğu (keçe yuva + çamgöbeği dolgu). Dolgu sola dayalı; EvCubukYaz oranı yazar.
        static RectTransform EvCubuk(Transform ust, Vector2 boy, Vector2 yer, out RectTransform dolgu)
        {
            var ay = AyEv;
            var yuva = Mekanik.Kece("Cubuk", ust, boy, new Color(0.45f, 0.30f, 0.20f, 0.18f), boy.y * 0.5f, false, false);
            yuva.anchoredPosition = yer;
            dolgu = Mekanik.Kece("Dolgu", yuva, boy, ay != null ? ay.camgobegi : Mekanik.KeceYesil, boy.y * 0.5f, false, false);
            dolgu.anchorMin = dolgu.anchorMax = new Vector2(0f, 0.5f); dolgu.pivot = new Vector2(0f, 0.5f); dolgu.anchoredPosition = Vector2.zero;
            return yuva;
        }

        static void EvCubukYaz(RectTransform dolgu, float oran)
        {
            if (dolgu == null) return; var yuva = (RectTransform)dolgu.parent; float en = yuva.sizeDelta.x, h = yuva.sizeDelta.y;
            dolgu.gameObject.SetActive(oran > 0.001f);
            dolgu.sizeDelta = new Vector2(Mathf.Max(h, en * Mathf.Clamp01(oran)), h);
            var k = dolgu.GetComponent<Kece>(); if (k != null) k.Kur();
        }

        static void EvRenk(RectTransform r, Color c) { var k = r != null ? r.GetComponent<Kece>() : null; if (k != null) k.RenkAyarla(c); }

        // ---- Evim içi kısa bildirim (üst barın altında)
        RectTransform evBildirim; TMP_Text evBildirimYazi;
        void EvBildir(string metin)
        {
            if (evEkran == null) { Bildir(metin); return; }
            if (evBildirim == null)
            {
                evBildirim = EvKece("Bildirim", evEkran, new Vector2(820, 110), new Color(0.29f, 0.22f, 0.17f, 0.92f), new Vector2(0.5f, 1f), new Vector2(0f, -330f), 45f);
                evBildirimYazi = Mekanik.Yazi("Yazi", evBildirim, new Vector2(780, 90), Vector2.zero, 40, Color.white, "");
            }
            evBildirim.SetAsLastSibling();
            evBildirimYazi.text = metin;
            Tween.StopAll(evBildirim); evBildirim.gameObject.SetActive(true); evBildirim.localScale = Vector3.zero;
            Tween.Scale(evBildirim, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(evBildirim, Vector3.zero, 0.2f, Ease.InBack, startDelay: Mathf.Clamp(1.4f + metin.Length * 0.05f, 2.2f, 5f), useUnscaledTime: true)
                .OnComplete(evBildirim, b => b.gameObject.SetActive(false));
        }

        // ===================================================== çocuk =====================================================
        /// Çocuğun görüntü kopyası (seviyedeki çocuktan; oyun bileşenleri sökülür, boşta animasyonu). Odaktaki açık odada durur;
        /// yeni eşya konunca ona dönüp sevinçle zıplar.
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
            evCocuk = tut.transform;
            EvCocukYerlestir(menuEv);
            tut.SetActive(true);
        }

        /// Çocuk odadaki boş bir yere (eşyalara girmeden) oturur.
        void EvCocukYerlestir(EvOda oda)
        {
            if (evCocuk == null || oda == null || !oda.AcikOda) return;
            evCocuk.SetParent(oda.transform, false);
            var s = oda.Oda.SekilSiniri;
            var bos = oda.BosHucre(new Vector2Int(Mathf.RoundToInt(s.center.x) + 1, Mathf.RoundToInt(s.yMin + s.height * 0.35f)), new Vector2Int(2, 2));
            evCocuk.localPosition = new Vector3((bos.x + 1) * EvOda.H, 0f, (bos.y + 1) * EvOda.H);
            evCocuk.localRotation = Quaternion.Euler(0f, 200f, 0f);
        }

        void EvCocukTasi() { var o = OdakOda; if (o != null && o.AcikOda && evCocuk != null && evCocuk.parent != o.transform) EvCocukYerlestir(o); }

        /// Yeni eşyaya dönüp zıplar ("bakar"); eşyalar ona girmesin diye boş yere geçer.
        void EvCocukBak(Vector3 dunya)
        {
            var o = OdakOda; if (evCocuk == null || o == null) return;
            if (evCocuk.parent != o.transform) EvCocukYerlestir(o);
            // çocuğun durduğu hücre artık doluysa yeniden yerleşir
            var lp = evCocuk.localPosition; int hx = Mathf.FloorToInt(lp.x / EvOda.H) - 1, hy = Mathf.FloorToInt(lp.z / EvOda.H) - 1;
            var d = o.ZeminDolu(); bool dolu = false;
            for (int i = hx; i < hx + 2; i++) for (int j = hy; j < hy + 2; j++) if (i < 0 || j < 0 || i >= o.Oda.boyut.x || j >= o.Oda.boyut.y || d[i, j]) dolu = true;
            if (dolu) EvCocukYerlestir(o);
            var yon = dunya - evCocuk.position; yon.y = 0f;
            if (yon.sqrMagnitude > 0.01f) Tween.Rotation(evCocuk, Quaternion.LookRotation(yon), 0.35f, Ease.OutCubic, useUnscaledTime: true);
            Tween.LocalPositionY(evCocuk, 0f, 0.18f, 0.22f, Ease.OutQuad, cycles: 2, cycleMode: CycleMode.Yoyo, startDelay: 0.3f, useUnscaledTime: true);
        }

        // ===================================================== doğa (bahçe adası) =====================================================
        /// Tek çimenli bahçe adası (altında toprak katmanları), odalar arası ağaç, çalı ve taş patika, ada kenarında kayalar; arkada
        /// tepeler; gökte kayan bulutlar. Modeller Prefablar/Ev (Blender keçe; Addressables, yalnız Evim açıkken yüklü); yoksa keçe kutu.
        void EvDekorKur()
        {
            var kok = new GameObject("Dekor").transform; kok.SetParent(menuEvKok, false);
            var bulutKok = new GameObject("Bulutlar").transform; bulutKok.SetParent(menuEvKok, false);
            Color cim = new(0.56f, 0.72f, 0.44f), toprak = new(0.55f, 0.40f, 0.29f);
            var ileri = new Vector3(-0.7071f, 0f, 0.7071f); var yan = new Vector3(0.7071f, 0f, 0.7071f);
            // odaların ekran doğrultusundaki (yan) kapsamı
            float yMin = float.MaxValue, yMax = float.MinValue, iMin = float.MaxValue, iMax = float.MinValue; var orta = Vector3.zero;
            foreach (var o in evOdalari)
            {
                var m = menuEvKok.InverseTransformPoint(o.Merkez); orta += m;
                float r = Mathf.Sqrt(o.En * o.En + o.Derin * o.Derin) * 0.5f;
                float py = Vector3.Dot(m, yan), pi = Vector3.Dot(m, ileri);
                yMin = Mathf.Min(yMin, py - r); yMax = Mathf.Max(yMax, py + r); iMin = Mathf.Min(iMin, pi - r); iMax = Mathf.Max(iMax, pi + r);
            }
            orta /= Mathf.Max(1, evOdalari.Count);
            float boyY = yMax - yMin + 3.5f, boyI = iMax - iMin + 3.2f;
            var adaMerkez = yan * ((yMin + yMax) * 0.5f) + ileri * ((iMin + iMax) * 0.5f);
            var adaDon = Quaternion.Euler(0f, -45f, 0f); // kutunun x ekseni "yan" doğrultusunda
            DekorKutu(kok, adaMerkez + new Vector3(0f, -0.36f, 0f), new Vector3(boyY, 0.32f, boyI), cim, 0.12f, adaDon);
            DekorKutu(kok, adaMerkez + new Vector3(0f, -0.85f, 0f), new Vector3(boyY - 0.3f, 0.7f, boyI - 0.3f), toprak, 0.10f, adaDon);
            DekorKutu(kok, adaMerkez + new Vector3(0f, -1.35f, 0f), new Vector3(boyY - 1.2f, 0.45f, boyI - 1.2f), toprak * 0.85f, 0.25f, adaDon);
            // odalar arası: ağaç (arkada), çalı (önde), taş patika
            EvOda onceki = null; int sira = 0;
            foreach (var o in evOdalari)
            {
                var m = menuEvKok.InverseTransformPoint(o.Merkez);
                float r = Mathf.Sqrt(o.En * o.En + o.Derin * o.Derin) * 0.5f;
                DekorModel(kok, (sira % 2 == 0) ? "Ev_Cali_Cicekli" : "Ev_Tas_Kaya", m - ileri * (r + 0.4f) - yan * (r * 0.55f), 1.1f, sira * 70f);
                if (onceki != null)
                {
                    var a = menuEvKok.InverseTransformPoint(onceki.Merkez); var ara = (a + m) * 0.5f;
                    DekorModel(kok, sira % 2 == 0 ? "Ev_Agac_Yuvarlak" : "Ev_Agac_Cam", ara + ileri * 1.4f, 1.05f, sira * 40f);
                    DekorModel(kok, "Ev_Cali_Cicekli", ara - ileri * 1.3f + yan * 0.3f, 0.9f, sira * 90f);
                    DekorModel(kok, "Ev_Tas_Patika", ara - ileri * 0.4f, 1.0f, -45f);
                }
                onceki = o; sira++;
            }
            // ada uçları ve arka kenar
            DekorModel(kok, "Ev_Agac_Cam", adaMerkez - yan * (boyY * 0.5f - 1.0f) + ileri * (boyI * 0.25f), 1.15f, 10f);
            DekorModel(kok, "Ev_Agac_Yuvarlak", adaMerkez + yan * (boyY * 0.5f - 1.0f) + ileri * (boyI * 0.2f), 1.1f, 80f);
            DekorModel(kok, "Ev_Tas_Kaya", adaMerkez - yan * (boyY * 0.5f - 0.7f) - ileri * (boyI * 0.3f), 1.0f, 30f);
            DekorModel(kok, "Ev_Tas_Kaya", adaMerkez + yan * (boyY * 0.5f - 0.6f) - ileri * (boyI * 0.35f), 0.9f, 120f);
            // arka kenar: ağaç sırası (tepeler adanın arkasında havada asılı görünüyordu, kaldırıldı)
            for (int i = -4; i <= 4; i++)
                DekorModel(kok, (i & 1) == 0 ? "Ev_Agac_Yuvarlak" : "Ev_Agac_Cam", adaMerkez + ileri * (boyI * 0.5f - 0.9f - (i & 1) * 0.5f) + yan * (i * Mathf.Min(3.6f, boyY / 9f)) + new Vector3(0f, -0.2f, 0f), 1.0f + (i & 1) * 0.2f, i * 37f);
            // gökyüzü düzlemi (kamera önünde, en uzakta)
            if (evGok == null)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "EvGok";
                var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); mat.SetColor("_BaseColor", Color.white);
                q.GetComponent<MeshRenderer>().sharedMaterial = mat; q.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                evGok = q.transform;
            }
            // bulutlar: arkada, yukarıda; kamera yönüne dik kayar
            evBulutSinir = Vector3.Dot(adaMerkez, Vector3.right) + 30f;
            for (int i = 0; i < 7; i++)
            {
                var b = new GameObject("Bulut").transform; b.SetParent(bulutKok, false);
                b.localPosition = adaMerkez + ileri * (boyI * 0.5f + 11f + (i % 3) * 3f) + yan * (-24f + i * 7f) + new Vector3(0f, 6.5f + (i % 2) * 1.8f, 0f);
                b.localRotation = Quaternion.Euler(0f, -45f, 0f);
                DekorModel(b, "Ev_Bulut", Vector3.zero, 1.0f + (i % 3) * 0.3f, 0f);
                evBulutlar.Add(b);
            }
            // statik birleştirme: doğa tek seferde çizilsin (bulutlar hareketli, dışarıda)
            StaticBatchingUtility.Combine(kok.gameObject);
        }

        void DekorModel(Transform ust, string ad, Vector3 yer, float olcek, float aci, float ton = 1f)
        {
            var m = EvVarliklari.Model(ad);
            if (m == null) { if (ad.StartsWith("Ev_Agac")) DekorAgacKutu(ust, yer, olcek); else DekorKutu(ust, yer + Vector3.up * 0.2f * olcek, Vector3.one * 0.5f * olcek, new Color(0.5f, 0.68f, 0.42f), 0.5f); return; }
            var g = Instantiate(m, ust); g.name = ad;
            g.transform.localPosition = yer; g.transform.localRotation = Quaternion.Euler(0f, aci, 0f); g.transform.localScale = Vector3.one * olcek;
            if (ton < 1f) foreach (var mr in g.GetComponentsInChildren<ModelRengi>()) { var c = mr.renk * ton; c.a = 1f; mr.renk = c; Parca.Boya(mr.GetComponent<MeshRenderer>(), c); }
        }

        static void DekorAgacKutu(Transform ust, Vector3 yer, float s)
        {
            DekorKutu(ust, yer + new Vector3(0f, 0.6f * s, 0f), new Vector3(0.22f, 1.2f, 0.22f) * s, new Color(0.48f, 0.32f, 0.21f), 0.3f);
            DekorKutu(ust, yer + new Vector3(0f, 1.6f * s, 0f), Vector3.one * 1.3f * s, new Color(0.40f, 0.60f, 0.33f), 0.5f);
        }

        static void DekorKutu(Transform ust, Vector3 yer, Vector3 boy, Color renk, float kose, Quaternion? don = null)
        {
            var g = new GameObject("Parca", typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(ust, false); g.transform.localPosition = yer; if (don.HasValue) g.transform.localRotation = don.Value;
            var k = g.AddComponent<Kutu3B>(); k.boyut = boy; k.kose = kose; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk;
            g.SetActive(true);
        }

        // ===================================================== gün saati =====================================================
        /// 0 gündüz (06–17), 1 akşam (17–20), 2 gece (20–06); cihaz saati.
        static int EvSaatFaz { get { if (EvSaatTest >= 0) return EvSaatTest; int h = System.DateTime.Now.Hour; return h >= 6 && h < 17 ? 0 : h >= 17 && h < 20 ? 1 : 2; } }

        /// Gök geçişi, güneş ışığı ve ortam rengi saate göre; akşam/gecede ışıklı eşyalar sıcak parıltı verir.
        void EvAtmosfer()
        {
            int f = EvSaatFaz;
            if (evGunes == null) { evGunes = RenderSettings.sun; if (evGunes == null) foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { evGunes = l; break; } }
            if (!evIsikSaklandi)
            {
                evIsikSaklandi = true; evAmbient = RenderSettings.ambientSkyColor; evAmbientEkvator = RenderSettings.ambientEquatorColor; evAmbientYer = RenderSettings.ambientGroundColor;
                if (evGunes != null) { evGunesRenk = evGunes.color; evGunesGuc = evGunes.intensity; }
            }
            Color alt, ust; Color gunesRenk; float guc; Color amb;
            switch (f)
            {
                case 1: alt = new Color(0.98f, 0.74f, 0.52f); ust = new Color(0.52f, 0.46f, 0.66f); gunesRenk = new Color(1f, 0.74f, 0.52f); guc = 0.95f; amb = new Color(0.80f, 0.68f, 0.70f); break;
                case 2: alt = new Color(0.28f, 0.30f, 0.50f); ust = new Color(0.10f, 0.12f, 0.27f); gunesRenk = new Color(0.62f, 0.68f, 0.95f); guc = 0.55f; amb = new Color(0.42f, 0.44f, 0.62f); break;
                default: alt = new Color(0.96f, 0.90f, 0.80f); ust = new Color(0.62f, 0.80f, 0.92f); gunesRenk = evIsikSaklandi && evGunes != null ? evGunesRenk : Color.white; guc = evGunesGuc > 0f ? evGunesGuc : 1.2f; amb = evAmbient; break;
            }
            if (evGunes != null) { evGunes.color = gunesRenk; evGunes.intensity = guc; }
            if (f != 0) { RenderSettings.ambientSkyColor = amb; RenderSettings.ambientEquatorColor = amb * 0.9f; RenderSettings.ambientGroundColor = amb * 0.7f; }
            else { RenderSettings.ambientSkyColor = evAmbient; RenderSettings.ambientEquatorColor = evAmbientEkvator; RenderSettings.ambientGroundColor = evAmbientYer; }
            if (evKam != null) evKam.backgroundColor = alt;
            // gök dokusu (gecede yıldızlar)
            // 256x512, SetPixels32 ile tek seferde; yıldızlar 1–2 tekselli küçük ışık (bilinear süzgeçte iri kare olmasın)
            const int GW = 256, GH = 512;
            if (evGokDoku == null) evGokDoku = new Texture2D(GW, GH, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "EvGokDoku" };
            var gp = new Color32[GW * GH];
            for (int y = 0; y < GH; y++)
            {
                Color32 c = Color.Lerp(alt, ust, Mathf.SmoothStep(0f, 1f, y / (GH - 1f)));
                for (int x = 0; x < GW; x++) gp[y * GW + x] = c;
            }
            if (f == 2)
            {
                var rnd = new System.Random(7);
                for (int i = 0; i < 110; i++)
                {
                    int x = 1 + rnd.Next(GW - 2), y = GH / 3 + rnd.Next(GH * 2 / 3 - 1); float g = 0.45f + (i % 4) * 0.15f;
                    gp[y * GW + x] = Color32.Lerp(gp[y * GW + x], new Color32(255, 250, 230, 255), g);
                    if (i % 5 == 0) { gp[y * GW + x + 1] = Color32.Lerp(gp[y * GW + x + 1], new Color32(255, 250, 230, 255), g * 0.5f); gp[(y + 1) * GW + x] = Color32.Lerp(gp[(y + 1) * GW + x], new Color32(255, 250, 230, 255), g * 0.5f); }
                }
            }
            evGokDoku.SetPixels32(gp);
            evGokDoku.Apply(false, false);
            if (evGok != null) evGok.GetComponent<MeshRenderer>().sharedMaterial.SetTexture("_BaseMap", evGokDoku);
            // ışıklı eşyalar
            foreach (var o in evOdalari) o.Isiklar(f != 0, evKam != null ? evKam.transform.rotation * Quaternion.identity : Quaternion.identity);
        }

        void EvAtmosferGeri()
        {
            if (!evIsikSaklandi) return;
            evIsikSaklandi = false;
            if (evGunes != null) { evGunes.color = evGunesRenk; evGunes.intensity = evGunesGuc; }
            RenderSettings.ambientSkyColor = evAmbient; RenderSettings.ambientEquatorColor = evAmbientEkvator; RenderSettings.ambientGroundColor = evAmbientYer;
        }
    }
}
