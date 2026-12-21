using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası — Meta Ev (Entegrasyon Aşama 5, 2026-12-19; tasarım Tasarim/Meta_Ev_Plani.md; tur 9 taslakları
    /// Tasarim/UI_Taslaklar/tur9, kullanıcı seçimi 2026-12-21: ana menü B, Evim C, Düzenle A):
    /// - Ana sayfa (anamenu_evim · B "OYNA'nın yanında ikili aksiyon"): OYNA + çamgöbeği keçe Evim kartı tek simetrik satır.
    /// - Evim (evim · C "Yüzen oda adacıkları"): her oda kendi küçük yüzen adasında (çimen, toprak kenar, altında sivri toprak
    ///   külahı, ağaç/çalı, açık odada taş basamak). Karusel: ortadaki ada tam boy, komşular ekran kenarında küçük (0,56) ve soluk;
    ///   uzaktakiler kapalı (çizilmez). Adalar hafifçe süzülür. Arkada gökyüzü + üç kat tepe + güneş/ay (tek doku, ekranı kaplar).
    ///   Altta keçe etiket (ad + çubuk + N/12; kilitliyse kilit, sarı seviye çubuğu, "Seviye N'de açılır · şu an X/N"), altında
    ///   Düzenle (turuncu, nabızlı; bitmişse çamgöbeği; kilitliyse kiremit "OYNA · Seviye X"), sayfa noktaları.
    ///   Gök ve oda lambaları cihaz saatine göre gündüz / akşam / gece.
    /// - Düzenle ekranı: OyunAkisi.EvDuzen.cs.
    /// Performans: Evim açılınca yalnız gereken modeller Addressables'tan yüklenir (EvVarliklari), kapanınca her şey yok edilir, paketler bırakılır, Resources.UnloadUnusedAssets çağrılır; kendi
    /// kamerası çizer (gölge/son işlem yok), gerçek ışık eklenmez (lambalar keçe parıltı). Karusel güncellemesi yalnız Evim açıkken
    /// (EvMenuGuncelle), soluk boya yalnız odak değişince.
    public partial class OyunAkisi
    {
        Transform menuEvKok; readonly List<EvOda> evOdalari = new(); EvOda menuEv;
        Camera evKam; Transform evCocuk, evGok; float evNefes;
        // tur 9 · C: odalar ayrı yüzen adalarda (ada kökü: oda + süs), karusel
        readonly List<Transform> evAdalar = new(); readonly List<Vector3> evAdaYer = new(); readonly List<List<Renderer>> evAdaSoluk = new();
        float evAdaAra = 6f, evAdaAsagi = 0.3f, evSuzul = 1f; Color evPus = new(0.84f, 0.93f, 0.95f); bool evAdaIlk;
        MaterialPropertyBlock evMpb; readonly List<Renderer> evRTampon = new(); readonly List<Material> evMTampon = new();
        static readonly int EvBaseRenk = Shader.PropertyToID("_BaseColor");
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
        RectTransform evKart, evKartRozet; TMP_Text evKartAlt, evKartRozetYazi, evKartYazi;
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
            var y = evKartYazi = Mekanik.Yazi("Yazi", evKart, new Vector2(kartEn - 36f, 70f), new Vector2(0f, -30f * k), 48f * k, Color.white, Dil.T("ev.dugme", "Evim"));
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
            if (evKartYazi != null) evKartYazi.text = Dil.T("ev.dugme", "Evim"); // dil değişince de yenilenir (2026-12-21)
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
            if (Deneniyor) { SekilVazgec(); return true; }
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

        /// Bütün evi kurar: açılış seviyesine ulaşılan odalar açık, öbürleri kilitli (çatılı, asma kilitli). Her oda kendi yüzen
        /// adasına (ada kökü) oturur; adalar karusel dizilir (EvAdaGuncelle).
        void EvKur()
        {
            var l = EvListesi.Ornek; var menuOda = Ev.MenuOdasi;
            menuEvKok = new GameObject("MetaEv").transform; menuEvKok.position = EvOda.Kok;
            evOdalari.Clear(); evAdalar.Clear(); evAdaYer.Clear(); evAdaSoluk.Clear(); evOdak = 0;
            for (int i = 0; i < l.Sayi; i++)
            {
                var o = EvListesi.Oda(l.odalar[i]); if (o == null) continue;
                var ada = new GameObject("Ada_" + o.kimlik).transform; ada.SetParent(menuEvKok, false);
                evAdalar.Add(ada); evAdaYer.Add(Vector3.zero); evAdaSoluk.Add(null);
                var e = EvOda.Kur(o, menuEvKok, Ev.OdaAcik(o) || i == 0);
                evOdalari.Add(e);
                EvAdaYerlestir(e, evOdalari.Count - 1);
                if (menuOda != null && o.kimlik == menuOda.kimlik) { menuEv = e; evOdak = evOdalari.Count - 1; }
            }
            if (menuEv == null && evOdalari.Count > 0) menuEv = evOdalari[0];
            EvCocukKur(); EvDekorKur();
            evAdaIlk = true;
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
            evOdalari.Clear(); evAdalar.Clear(); evAdaYer.Clear(); evAdaSoluk.Clear(); menuEv = null; evCocuk = null; evSurukBas = -1f;
            if (evGok != null) evGok.gameObject.SetActive(false);
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(kameraMenude);
            FiltreGoster(true);
        }

        EvOda OdakOda => evOdalari.Count > 0 ? evOdalari[Mathf.Clamp(evOdak, 0, evOdalari.Count - 1)] : null;

        // ===================================================== kamera =====================================================
        /// Kamera karuselin orta yuvasına (odaktaki ada) aynı izometrik açıdan bakar (yaw −45°, ~34° yukarıdan), hafif nefes alır.
        /// Genel görünümde ada tam görünür (altındaki külahla); Düzenle'de yaklaşır, oda üst bar ile çekmece arasına oturur.
        /// Komşu adaların uzaklığı buradan çıkar (taslak: komşu adanın ortası ekran kenarının biraz dışında).
        void EvKameraUygula(float dt)
        {
            if (evKam == null || evOdalari.Count == 0) return;
            var oda = OdakOda;
            var hedef = EvOda.Kok + new Vector3(0f, evDuzenModu ? 0.55f : -0.25f, 0f); // genel görünümde külah da görünsün diye biraz aşağı
            float ae = oda.En + 1.6f, ad = oda.Derin + 1.6f;
            float r = Mathf.Sqrt(ae * ae + ad * ad) * 0.5f * 0.85f;
            float py = 0.56f, dolum = 0.70f;
            if (evDuzenModu)
            {
                bool gizli = duzen != null && duzen.Oturum || Deneniyor;
                py = gizli ? 0.50f : cekmeceBuyuk ? 0.80f : 0.64f; dolum = gizli ? 0.98f : cekmeceBuyuk ? 0.55f : 0.86f;
            }
            float k = evIlk ? 1f : 1f - Mathf.Exp(-dt * 5f); evIlk = false;
            evHedef = Vector3.Lerp(evHedef, hedef, k); evYaricap = Mathf.Lerp(evYaricap, r / dolum, k); evPy = Mathf.Lerp(evPy, py, k);
            float yaw = -45f + Mathf.Sin(evNefes * 0.3f) * (evDuzenModu ? 0.8f : 2f), pitch = 34f + Mathf.Sin(evNefes * 0.21f + 1f) * (evDuzenModu ? 0.3f : 0.8f);
            var yon = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
            var sag = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            float yarim = evKam.fieldOfView * 0.5f * Mathf.Deg2Rad * 0.42f;
            float tanV = Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float yatay = Mathf.Atan(tanV * evKam.aspect) * 0.95f;
            float d = evYaricap / Mathf.Sin(Mathf.Min(yarim, yatay));
            if (!evDuzenModu) { evAdaAra = 1.21f * d * tanV * evKam.aspect; evAdaAsagi = 0.052f * d * tanV; } // taslak: ±218/360 px, 20/780 px aşağı
            float surukle = evSurukBas >= 0f && !evDuzenModu ? -(evSurukX - evSurukBas) / Mathf.Max(1f, Screen.width) * evAdaAra * 0.8f : 0f;
            evKam.transform.SetPositionAndRotation(evHedef + sag * surukle - yon * d, Quaternion.LookRotation(yon));
            evKam.ResetProjectionMatrix();
            var m = evKam.projectionMatrix; m[1, 2] = -(2f * evPy - 1f); evKam.projectionMatrix = m; // odayı ekranda py yüksekliğine kaydır
            if (evGok != null)
            {
                // gök + tepeler dokusu ekranı tam kaplar (doku koordinatı = ekran koordinatı; tepeler taslaktaki yüksekliklerde)
                float uz = evKam.farClipPlane * 0.9f;
                var a0 = evKam.ViewportToWorldPoint(new Vector3(0f, 0f, uz)); var a1 = evKam.ViewportToWorldPoint(new Vector3(1f, 0f, uz));
                var a2 = evKam.ViewportToWorldPoint(new Vector3(0f, 1f, uz)); var a3 = evKam.ViewportToWorldPoint(new Vector3(1f, 1f, uz));
                evGok.SetPositionAndRotation((a0 + a3) * 0.5f, evKam.transform.rotation);
                evGok.localScale = new Vector3(Vector3.Distance(a0, a1) * 1.02f, Vector3.Distance(a0, a2) * 1.02f, 1f);
            }
        }

        void EvMenuGuncelle()
        {
            if (evKam == null || !evKam.enabled) return;
            float dt = Time.unscaledDeltaTime;
            evNefes += dt;
            EvKaydir();
            EvKameraUygula(dt);
            EvAdaGuncelle(dt);
            EvHapGuncelle();
            // kilitli odaların asma kilidi hafifçe sallanır (yalnız görünen adalarda)
            for (int i = 0; i < evOdalari.Count; i++)
            {
                if (Mathf.Abs(i - evOdak) > 1) continue;
                var kt = evOdalari[i].KilitT; if (kt == null) continue;
                kt.localRotation = Quaternion.Euler(0f, -45f, Mathf.Sin(evNefes * 1.7f + i) * 7f);
            }
        }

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
            evOdak = yeni; EvPanoYaz(); EvCocukTasi(); EvSolukYenile();
            Ses.Cal(Ses.Tur.Tik, 0.4f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f);
        }

        // ===================================================== yüzen adalar (tur 9 · C) =====================================================
        /// Odayı adasına oturtur (oda ortası ada kökünde) ve adanın süsünü kurar: çimen tabla (oda + kenar payı), toprak kenar,
        /// altında sivri toprak külahı (üstünde taşlar), arka köşede ağaç, yanlarda çalı, açık odanın önünde taş basamaklar.
        /// Şekil değişince (EvOdaYenidenKur) yeniden çağrılır.
        void EvAdaYerlestir(EvOda e, int i)
        {
            if (i < 0 || i >= evAdalar.Count || e == null) return;
            var ada = evAdalar[i];
            e.transform.SetParent(ada, false);
            var c = e.Sinir2.center; e.transform.localPosition = new Vector3(-c.x, 0f, -c.y);
            var eski = ada.Find("AdaSus");
            if (eski != null)
            {
                var km = eski.Find("Kulah"); var mf = km != null ? km.GetComponent<MeshFilter>() : null; if (mf != null && mf.sharedMesh != null) Destroy(mf.sharedMesh);
                eski.gameObject.SetActive(false); Destroy(eski.gameObject);
            }
            evAdaSoluk[i] = null;
            var kok = new GameObject("AdaSus").transform; kok.SetParent(ada, false);
            float en = e.En, de = e.Derin, M = Mathf.Clamp((en + de) * 0.09f, 0.45f, 0.9f);
            float x0 = -en * 0.5f, x1 = en * 0.5f, z0 = -de * 0.5f, z1 = de * 0.5f; // kamera +x,−z yönünde: arka köşe (x0,z1), ön köşe (x1,z0)
            Color cim = new(0.66f, 0.82f, 0.54f), cimIc = new(0.70f, 0.84f, 0.58f), kenar = new(0.61f, 0.44f, 0.30f), kulah = new(0.62f, 0.42f, 0.28f);
            float ust = -0.05f;
            DekorKutu(kok, new Vector3(0f, ust - 0.12f, 0f), new Vector3(en + 2f * M, 0.24f, de + 2f * M), cim, 0.12f);
            DekorKutu(kok, new Vector3(0f, ust - 0.115f, 0f), new Vector3(en + 1.1f * M, 0.24f, de + 1.1f * M), cimIc, 0.12f);
            float kAlt = ust - 0.24f - 0.34f;
            DekorKutu(kok, new Vector3(0f, ust - 0.24f - 0.17f, 0f), new Vector3(en + 2f * M - 0.08f, 0.36f, de + 2f * M - 0.08f), kenar, 0.08f);
            // külah: üst halka tabla köşeleri, orta halka daralır, sivri uç öne-sağa kayık (taslak)
            float gx = en * 0.5f + M - 0.06f, gz = de * 0.5f + M - 0.06f, derin = Mathf.Clamp((en + de) * 0.62f, 2.6f, 6.4f); // taslak: külah adanın eni kadar derin
            var uc = new Vector3(gx * 0.22f, kAlt - derin, -gz * 0.18f);
            var ustH = new[] { new Vector3(-gx, kAlt, -gz), new Vector3(0f, kAlt, -gz), new Vector3(gx, kAlt, -gz), new Vector3(gx, kAlt, 0f), new Vector3(gx, kAlt, gz), new Vector3(0f, kAlt, gz), new Vector3(-gx, kAlt, gz), new Vector3(-gx, kAlt, 0f) };
            var rs = new System.Random(31 + i); var ortaH = new Vector3[ustH.Length];
            for (int k = 0; k < ustH.Length; k++)
            {
                float t = 0.45f + (float)rs.NextDouble() * 0.08f;
                var q = Vector3.Lerp(ustH[k], new Vector3(uc.x, ustH[k].y, uc.z), t); q.y = kAlt - derin * (0.42f + (float)rs.NextDouble() * 0.1f); ortaH[k] = q;
            }
            var ay = AyEv;
            Parca.Mesh(kok, "Kulah", KulahMesh(ustH, ortaH, uc), ay != null ? ay.duzRenk : null, kulah);
            // külahın görünen (ön ve sağ) yüzlerinde taşlar
            for (int k = 0; k < 5; k++)
            {
                int yuz = k % 2 == 0 ? 1 : 3; float u = 0.25f + (float)rs.NextDouble() * 0.5f, t = 0.2f + (float)rs.NextDouble() * 0.45f;
                var a = Vector3.Lerp(ustH[yuz - 1], ustH[yuz + 1], u); var p = Vector3.Lerp(Vector3.Lerp(a, ortaH[yuz], t * 1.6f), uc, Mathf.Max(0f, t * 1.6f - 1f));
                var dis = new Vector3(p.x, 0f, p.z).normalized * 0.06f;
                DekorKutu(kok, p + dis, new Vector3(0.22f, 0.12f, 0.16f), new Color(0.66f, 0.63f, 0.56f), 0.5f, Quaternion.Euler(0f, k * 47f, 0f));
            }
            // süs: arka köşede ağaç, arka-sağda ve ön-sağda çalı, açık odanın önünde taş basamak
            DekorModel(kok, "Ev_Agac_Yuvarlak", new Vector3(x0 - 0.45f * M, ust, z1 + 0.1f * M), 1.0f, 20f + i * 40f);
            DekorModel(kok, "Ev_Cali_Cicekli", new Vector3(x1 + 0.35f * M, ust, z1 + 0.5f * M), 0.85f, i * 70f);
            DekorModel(kok, "Ev_Cali_Cicekli", new Vector3(x1 + 0.55f * M, ust, z0 - 0.45f * M), 0.95f, 40f + i * 50f);
            if (e.AcikOda) DekorModel(kok, "Ev_Tas_Patika", new Vector3(0f, ust, z0 - 0.55f * M), 0.8f, 45f);
        }

        /// Ters külah ağı: üst halka → orta halka → uç; köşeli (yüz başına ayrı köşe) keçe görünüm.
        static Mesh KulahMesh(Vector3[] ust, Vector3[] orta, Vector3 uc)
        {
            var v = new List<Vector3>(); var tr = new List<int>();
            void Ucgen(Vector3 a, Vector3 b, Vector3 c) { int n = v.Count; v.Add(a); v.Add(b); v.Add(c); tr.Add(n); tr.Add(n + 1); tr.Add(n + 2); }
            int N = ust.Length;
            for (int k = 0; k < N; k++)
            {
                int j = (k + 1) % N;
                Ucgen(ust[k], orta[j], orta[k]); Ucgen(ust[k], ust[j], orta[j]);
                Ucgen(orta[k], orta[j], uc);
            }
            var m = new Mesh { name = "EvKulah" }; m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        /// Karusel: odaktaki ada orta yuvada tam boy; komşular kenarda küçük ve aşağıda; uzaktakiler kapanır. Adalar süzülür
        /// (Düzenle'de durur). İlk karede yerine atlar.
        void EvAdaGuncelle(float dt)
        {
            if (evAdalar.Count == 0) return;
            float k = evAdaIlk ? 1f : 1f - Mathf.Exp(-dt * 7f);
            if (evAdaIlk) { evAdaIlk = false; EvSolukYenile(); }
            evSuzul = Mathf.MoveTowards(evSuzul, evDuzenModu ? 0f : 1f, dt * 2f);
            var sag = new Vector3(0.7071f, 0f, 0.7071f);
            for (int i = 0; i < evAdalar.Count; i++)
            {
                var a = evAdalar[i]; if (a == null) continue;
                int o = i - evOdak; bool gorunur = o == 0 || Mathf.Abs(o) == 1 && !evDuzenModu;
                var hedef = sag * (o * evAdaAra) + Vector3.down * (o == 0 ? 0f : evAdaAsagi);
                float olcek = o == 0 ? 1f : 0.56f;
                var lp = Vector3.Lerp(evAdaYer[i], hedef, k); evAdaYer[i] = lp;
                bool hareket = (lp - hedef).sqrMagnitude > 0.004f;
                bool aktif = gorunur || hareket && Mathf.Abs(o) <= 2 && !evDuzenModu;
                if (a.gameObject.activeSelf != aktif) a.gameObject.SetActive(aktif);
                if (!aktif) continue;
                float sz = Mathf.Sin(evNefes * 1.396f + i * 1.1f) * 0.07f * evSuzul; // taslak: 4,5 sn'lik yavaş süzülme
                a.localPosition = lp + Vector3.up * sz;
                a.localScale = Vector3.one * Mathf.Lerp(a.localScale.x, olcek, k);
            }
        }

        /// Komşu adalar soluk (taslakta %70 saydam): renkleri gök pusuna doğru açılır (MaterialPropertyBlock; yalnız odak değişince).
        /// Kendi property bloğu olan (canlı boyalı) parçalara dokunulmaz.
        void EvSolukYenile()
        {
            evMpb ??= new MaterialPropertyBlock();
            for (int i = 0; i < evAdalar.Count; i++)
            {
                bool iste = i != evOdak; var l = evAdaSoluk[i];
                if (iste == (l != null)) continue;
                if (!iste)
                {
                    foreach (var r in l) if (r != null) { r.GetSharedMaterials(evMTampon); for (int m = 0; m < evMTampon.Count; m++) r.SetPropertyBlock(null, m); }
                    evAdaSoluk[i] = null; continue;
                }
                l = new List<Renderer>(); evAdaSoluk[i] = l;
                evAdalar[i].GetComponentsInChildren(true, evRTampon);
                foreach (var r in evRTampon)
                {
                    if (!(r is MeshRenderer || r is SkinnedMeshRenderer) || r.HasPropertyBlock()) continue;
                    r.GetSharedMaterials(evMTampon); bool oldu = false;
                    for (int m = 0; m < evMTampon.Count; m++)
                    {
                        var mat = evMTampon[m]; if (mat == null || !mat.HasProperty(EvBaseRenk)) continue;
                        var c = mat.GetColor(EvBaseRenk); var sc = Color.Lerp(c, evPus, 0.4f); sc.a = c.a;
                        evMpb.Clear(); evMpb.SetColor(EvBaseRenk, sc); r.SetPropertyBlock(evMpb, m); oldu = true;
                    }
                    if (oldu) l.Add(r);
                }
                evRTampon.Clear();
            }
        }

        void EvOdayaDokun(Vector2 ekran)
        {
            var isin = evKam.ScreenPointToRay(ekran);
            for (int i = 0; i < evOdalari.Count; i++)
            {
                var o = evOdalari[i]; if (!o.gameObject.activeInHierarchy) continue;
                float sc = o.transform.lossyScale.x;
                var b = new Bounds(o.Merkez + Vector3.up * o.Yuksek * 0.5f * sc, new Vector3(o.En, o.Yuksek + 1f, o.Derin) * sc);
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
        RectTransform evBaslik, evBuyukIcerik; Image evEtiketKilit, evBuyukSimge; TMP_Text evMuhurYazi; Tween evBuyukNabiz;

        /// Evim ekranı (taslak evim.html, ölçüler 360 px telefonda → 1080 birimde ×3): üst bar (kahve yuvarlak Geri, küçük "Evim"
        /// hapı, krem yıldız sayacı + "+2★ ▶" reklam hapı), yan oklar, altta etiket + büyük düğme + sayfa noktaları. Düzenle ayrı kökte.
        void EvEkranKur()
        {
            var ay = AyEv; Color koyu = ay != null ? ay.yaziKahve : Mekanik.KeceKahve, krem = ay != null ? ay.krem : Mekanik.KeceKrem;
            var g = new GameObject("EvEkrani", typeof(RectTransform)); g.transform.SetParent(Mekanik.Katman, false);
            evEkran = (RectTransform)g.transform; evEkran.anchorMin = Vector2.zero; evEkran.anchorMax = Vector2.one; evEkran.offsetMin = evEkran.offsetMax = Vector2.zero;
            if (g.GetComponent<GuvenliAlan>() == null) g.AddComponent<GuvenliAlan>();
            // ---- üst bar
            evUst = Tam("Ust", evEkran);
            var geri = EvDugme("Geri", evUst, new Vector2(150, 150), ay != null ? ay.kahve : Mekanik.KeceKahve, new Vector2(0f, 1f), new Vector2(42f, -100f), 75f, () => { if (!EvGeri()) EvimKapat(); });
            if (EvS != null && EvS.geri != null) EvSimgeKoy(geri, EvS.geri, 72f, new Vector2(-3f, 0f), Color.white);
            else Mekanik.Yazi("Yazi", geri, new Vector2(100, 90), Vector2.zero, 60, Color.white, "<");
            evBaslik = EvKece("Baslik", evUst, new Vector2(230, 108), krem, new Vector2(0.5f, 1f), new Vector2(0f, -118f), 42f);
            evBaslikYazi = Mekanik.Yazi("Yazi", evBaslik, new Vector2(390, 64), new Vector2(0f, 0f), 54, koyu, Dil.T("ev.baslik", "Evim"));
            evBaslikYazi.textWrappingMode = TextWrappingModes.NoWrap;
            evBaslikCubuk = EvCubuk(evBaslik, new Vector2(258, 21), new Vector2(0f, -9f), out evBaslikDolgu);
            evBaslikAlt = Mekanik.Yazi("Alt", evBaslik, new Vector2(300, 40), new Vector2(0f, -42f), 33, koyu * 0.85f, "");
            EvBaslikModu(false);
            // yıldız sayacı ve reklam hapı (sağ üst)
            var yb = EvKece("Yildiz", evUst, new Vector2(234, 108), krem, new Vector2(1f, 1f), new Vector2(-42f, -100f), 42f);
            if (EvS != null && EvS.yildiz != null) EvSimgeKoy(yb, EvS.yildiz, 72f, new Vector2(-56f, 2f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
            evYildizYazi = Mekanik.Yazi("Sayi", yb, new Vector2(124, 80), new Vector2(36f, 0f), 60, koyu, "");
            // yıldız paketi (2026-12-20): sayaca dokununca dükkân yıldız kipinde açılır; köşedeki "+" düğme olduğunu söyler
            var ybk = yb.GetComponent<Kece>(); if (ybk != null && ybk.Govde != null) ybk.Govde.raycastTarget = true;
            yb.gameObject.AddComponent<Button>().onClick.AddListener(() => { Ses.Cal(Ses.Tur.Tik, 0.5f, 1.1f); Tween.PunchScale(yb, Vector3.one * 0.08f, 0.25f, 6, useUnscaledTime: true); YildizDukkanAc(); });
            evYildizArti = Mekanik.Kece("Arti", yb, new Vector2(48, 48), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, 24, false);
            evYildizArti.anchorMin = evYildizArti.anchorMax = new Vector2(0f, 0f); evYildizArti.anchoredPosition = new Vector2(6f, 8f);
            Mekanik.Yazi("Yazi", evYildizArti, new Vector2(44, 44), new Vector2(0f, 2f), 38, Color.white, "+");
            evReklam = EvDugme("ReklamYildiz", evUst, new Vector2(234, 84), ay != null ? ay.camgobegi : Mekanik.KeceYesil, new Vector2(1f, 1f), new Vector2(-42f, -232f), 42f, ReklamYildizAl);
            Mekanik.Yazi("Arti", evReklam, new Vector2(70, 60), new Vector2(-76f, 2f), 40, Color.white, Dil.F("ev.reklamArti", "+{0}", ReklamYildiz));
            if (EvS != null && EvS.yildiz != null) EvSimgeKoy(evReklam, EvS.yildiz, 42f, new Vector2(-36f, 2f), ay != null ? ay.yildizSari : Mekanik.KeceSari);
            if (EvS != null && EvS.oynat != null) { var ob = Mekanik.Kece("Oynat", evReklam, new Vector2(54, 54), Color.white, 27, false, false); ob.anchoredPosition = new Vector2(8f, 1f); EvSimgeKoy(ob, EvS.oynat, 26f, new Vector2(2f, 0f), ay != null ? ay.camgobegi : Mekanik.KeceYesil); }
            evReklamNokta = new Image[ReklamYildizGunluk];
            for (int i = 0; i < ReklamYildizGunluk; i++)
            {
                var n = Mekanik.Duz("Nokta" + i, evReklam, new Vector2(18, 18), Color.white); n.anchoredPosition = new Vector2(54f + i * 25f, 1f);
                evReklamNokta[i] = n.GetComponent<Image>(); if (ay != null && ay.keceSprite != null) { evReklamNokta[i].sprite = ay.keceSprite; }
            }
            // ---- genel görünüm öğeleri
            evPano = Tam("Pano", evEkran);
            // yan oklar: 40 px krem yuvarlak, adanın hizasında (taslak üstten 360/780)
            evSolOk = EvDugme("SolOk", evPano, new Vector2(120, 120), krem, new Vector2(0f, 0.54f), new Vector2(30f, 0f), 60f, () => EvOdakDegis(evOdak - 1));
            evSagOk = EvDugme("SagOk", evPano, new Vector2(120, 120), krem, new Vector2(1f, 0.54f), new Vector2(-30f, 0f), 60f, () => EvOdakDegis(evOdak + 1));
            if (EvS != null && EvS.geri != null)
            {
                EvSimgeKoy(evSolOk, EvS.geri, 60f, new Vector2(-3f, 0f), koyu);
                EvSimgeKoy(evSagOk, EvS.geri, 60f, new Vector2(3f, 0f), koyu).rectTransform.localEulerAngles = new Vector3(0, 0, 180f);
            }
            // etiket: 280 px krem keçe (ad 22 px, 12 px çubuk, 13 px alt yazı)
            evEtiket = EvKece("Etiket", evPano, new Vector2(840, 240), krem, new Vector2(0.5f, 0f), new Vector2(0f, 324f), 60f);
            evEtiketAd = Mekanik.Yazi("Ad", evEtiket, new Vector2(600, 72), new Vector2(0f, 55f), 66, koyu, "");
            evEtiketAd.textWrappingMode = TextWrappingModes.NoWrap; evEtiketAd.fontSizeMin = 36;
            evEtiketKilit = EvSimgeKoy(evEtiket, EvS != null ? EvS.kilit : null, 54f, new Vector2(-150f, 57f), ay != null ? ay.hardal : Mekanik.KeceSari);
            EvCubuk(evEtiket, new Vector2(744, 36), new Vector2(0f, -16f), out evEtiketDolgu);
            evEtiketAlt = Mekanik.Yazi("Alt", evEtiket, new Vector2(760, 46), new Vector2(0f, -70f), 39, koyu * 0.85f, "");
            evEtiketAlt.textWrappingMode = TextWrappingModes.NoWrap; evEtiketAlt.fontSizeMin = 22;
            // "Tamamlandı ✓" mührü: adın sağında küçük eğik çamgöbeği hap (dokununca kartpostal)
            evMuhur = EvKece("Muhur", evEtiket, new Vector2(230, 54), ay != null ? ay.camgobegi : Mekanik.KeceYesil, new Vector2(0.5f, 0.5f), new Vector2(200f, 55f), 24f);
            var mk = evMuhur.GetComponent<Kece>(); if (mk != null) { mk.dikis = false; mk.Kur(); }
            evMuhur.localEulerAngles = new Vector3(0, 0, -4f);
            evMuhurYazi = Mekanik.Yazi("Yazi", evMuhur, new Vector2(180, 46), new Vector2(-14f, 0f), 36, Color.white, Dil.T("ev.tamamlandi", "Tamamlandı"));
            evMuhurYazi.textWrappingMode = TextWrappingModes.NoWrap; evMuhurYazi.margin = Vector4.zero;
            if (EvS != null && EvS.onay != null) EvSimgeKoy(evMuhur, EvS.onay, 34f, new Vector2(88f, 0f), Color.white).name = "Tik";
            var mg = evMuhur.GetComponent<Kece>(); if (mg != null && mg.Govde != null) mg.Govde.raycastTarget = true;
            evMuhur.gameObject.AddComponent<Button>().onClick.AddListener(() => { var o = OdakOda; if (o != null && Ev.Tamam(o.Oda)) EvKartpostalAc(o.Oda, false); });
            // büyük düğme: 230 px (kalem + "Düzenle" 28 px; kilitliyse ▶ "OYNA · Seviye X"), köşede kırmızı rozet
            evBuyukDugme = EvDugme("BuyukDugme", evPano, new Vector2(690, 162), ay != null ? ay.turuncu : Mekanik.KeceKirmizi, new Vector2(0.5f, 0f), new Vector2(0f, 126f), 78f, EvBuyukTik);
            evBuyukIcerik = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>(); evBuyukIcerik.SetParent(evBuyukDugme, false);
            evBuyukSimge = EvSimgeKoy(evBuyukIcerik, EvS != null ? EvS.kalem : null, 78f, Vector2.zero, Color.white);
            evBuyukYazi = Mekanik.Yazi("Yazi", evBuyukIcerik, new Vector2(480, 110), Vector2.zero, 84, Color.white, "");
            evBuyukYazi.textWrappingMode = TextWrappingModes.NoWrap; evBuyukYazi.fontSizeMin = 36; evBuyukYazi.margin = Vector4.zero;
            evRozet = Mekanik.Kece("Rozet", evBuyukDugme, new Vector2(78, 78), ay != null ? ay.kiremit : Mekanik.KeceKirmizi, 39, false);
            evRozet.anchorMin = evRozet.anchorMax = new Vector2(1f, 1f); evRozet.anchoredPosition = new Vector2(-21f, -15f);
            evRozetYazi = Mekanik.Yazi("Sayi", evRozet, new Vector2(72, 64), Vector2.zero, 42, Color.white, "");
            // sayfa noktaları: 8 px, seçili 22 px koyu hap, kilitli oda soluk
            evNoktalar.Clear();
            var nk = Tam("Noktalar", evPano);
            for (int i = 0; i < evOdalari.Count; i++)
            {
                var n = Mekanik.Kece("Nokta" + i, nk, new Vector2(24, 24), koyu, 12, false, false);
                n.anchorMin = n.anchorMax = new Vector2(0.5f, 0f);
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
            if (evBuyukNabiz.isAlive) evBuyukNabiz.Stop();
            if (duzen != null) { Destroy(duzen); duzen = null; }
            if (evEkran != null) { Destroy(evEkran.gameObject); evEkran = null; }
            if (desenDeneme != null) { var od = OdakOda; if (od != null) od.DesenBoya(od.Oda.Desen); } // denenen desen kalıcı görünmesin
            evDuzenModu = false; sekilDeneme = -1; desenDeneme = null; katalogIcerik = null; evCekmece = null; evHap = null;
            if (evGokDoku != null) { Destroy(evGokDoku); evGokDoku = null; }
        }

        /// Genel görünüm yazıları: odanın adı (kilitliyse kilit simgesiyle), ilerleme (açık: N/12 eşya; kilitli: seviye ilerlemesi),
        /// mühür, büyük düğme (Düzenle turuncu + nabız / bitmişse çamgöbeği / kilitliyse kiremit OYNA · Seviye X), oklar, noktalar.
        void EvPanoYaz()
        {
            if (evEtiket == null || evOdalari.Count == 0) return;
            var o = OdakOda; var ay = AyEv;
            Color koyu = ay != null ? ay.yaziKahve : Mekanik.KeceKahve;
            evEtiketAd.text = o.Oda.Ad; evEtiketAd.ForceMeshUpdate();
            float adEn = Mathf.Min(MetinEn(evEtiketAd), 600f);
            int al = Ev.AlinanSayi(o.Oda), top = o.Oda.EsyaSayi;
            bool tamam = o.AcikOda && Ev.Tamam(o.Oda);
            // ad satırı: [kilit] Ad [Tamamlandı ✓] ortalı grup
            float muhurEn = 0f;
            evMuhur.gameObject.SetActive(tamam);
            if (tamam)
            {
                float mt = Mathf.Min(MetinEn(evMuhurYazi), 260f);
                muhurEn = mt + 34f + 48f; evMuhur.sizeDelta = new Vector2(muhurEn, 54f);
                evMuhurYazi.rectTransform.sizeDelta = new Vector2(mt + 4f, 46f); evMuhurYazi.rectTransform.anchoredPosition = new Vector2(-17f - 2f, 0f);
                var tik = evMuhur.Find("Tik") as RectTransform; if (tik != null) tik.anchoredPosition = new Vector2(muhurEn * 0.5f - 34f, 0f);
                var mk = evMuhur.GetComponent<Kece>(); if (mk != null) mk.Kur();
            }
            bool kilit = !o.AcikOda && evEtiketKilit != null && evEtiketKilit.sprite != null;
            evEtiketKilit.gameObject.SetActive(kilit);
            float grup = adEn + (kilit ? 54f + 18f : 0f) + (tamam ? muhurEn + 18f : 0f), x = -grup * 0.5f;
            if (kilit) { evEtiketKilit.rectTransform.anchoredPosition = new Vector2(x + 27f, 57f); x += 72f; }
            evEtiketAd.rectTransform.anchoredPosition = new Vector2(x + adEn * 0.5f, 55f); x += adEn + 18f;
            if (tamam) evMuhur.anchoredPosition = new Vector2(x + muhurEn * 0.5f, 57f);
            // çubuk + alt yazı
            evEtiketDolgu.parent.gameObject.SetActive(!o.AcikOda || top > 0);
            if (o.AcikOda)
            {
                EvRenk(evEtiketDolgu, ay != null ? ay.camgobegi : Mekanik.KeceYesil);
                EvCubukYaz(evEtiketDolgu, top > 0 ? al / (float)top : 0f);
                evEtiketAlt.text = top > 0 ? Dil.F("ev.esyaSayi", "{0}/{1} eşya", al, top) : Dil.T("ev.yakinda", "Bu odanın eşyaları yakında!");
            }
            else
            {
                int sv = Mathf.Max(1, o.Oda.acilisSeviye), simdi = Mathf.Clamp(OynanacakSeviye, 0, sv);
                EvRenk(evEtiketDolgu, ay != null ? ay.hardal : Mekanik.KeceSari);
                EvCubukYaz(evEtiketDolgu, simdi / (float)sv);
                evEtiketAlt.text = Dil.F("ev.kilitliIlerleme", "{0}. seviyede açılır · şu an {1}/{0}", sv, simdi);
            }
            evEtiketAlt.rectTransform.anchoredPosition = new Vector2(0f, !o.AcikOda || top > 0 ? -70f : -30f);
            // büyük düğme
            Color renk; bool nabiz = false;
            if (o.AcikOda)
            {
                evBuyukYazi.text = Dil.T("ev.duzenle", "Düzenle");
                evBuyukSimge.sprite = EvS != null ? EvS.kalem : null;
                int n = EvOdaAlinabilir(o.Oda);
                evRozet.gameObject.SetActive(n > 0); evRozetYazi.text = n > 9 ? "9+" : n.ToString();
                renk = tamam ? (ay != null ? ay.camgobegi : Mekanik.KeceYesil) : (ay != null ? ay.turuncu : Mekanik.KeceKirmizi); nabiz = !tamam;
            }
            else
            {
                evBuyukYazi.text = HepsiBitti ? Dil.T("ev.oyna", "OYNA") : Dil.T("ev.oyna", "OYNA") + " <size=57%>" + Dil.F("ev.seviyeAlt", "· Seviye {0}", OynanacakSeviye + 1) + "</size>";
                evBuyukSimge.sprite = EvS != null ? EvS.oyna : null;
                evRozet.gameObject.SetActive(false);
                renk = ay != null ? ay.kiremit : Mekanik.KeceKirmizi;
            }
            EvRenk(evBuyukDugme, renk);
            evBuyukSimge.gameObject.SetActive(evBuyukSimge.sprite != null);
            float yEn = Mathf.Min(MetinEn(evBuyukYazi), 480f);
            float simgeEn = evBuyukSimge.sprite != null ? 78f + 24f : 0f, gx = -(simgeEn + yEn) * 0.5f;
            evBuyukSimge.rectTransform.anchoredPosition = new Vector2(gx + 39f, 2f);
            evBuyukYazi.rectTransform.anchoredPosition = new Vector2(gx + simgeEn + yEn * 0.5f, 0f);
            if (nabiz && !evBuyukNabiz.isAlive) evBuyukNabiz = Tween.Scale(evBuyukDugme, Vector3.one, Vector3.one * 1.04f, 0.7f, Ease.InOutSine, cycles: -1, cycleMode: CycleMode.Yoyo, startDelay: 0.4f, useUnscaledTime: true);
            else if (!nabiz && evBuyukNabiz.isAlive) { evBuyukNabiz.Stop(); evBuyukDugme.localScale = Vector3.one; }
            // oklar ve noktalar
            evSolOk.gameObject.SetActive(evOdak > 0); evSagOk.gameObject.SetActive(evOdak < evOdalari.Count - 1);
            bool gece = EvSaatFaz != 0; Color nc = gece ? Color.white : koyu;
            float toplam = 0f; for (int i = 0; i < evNoktalar.Count; i++) toplam += (i == evOdak ? 66f : 24f) + (i > 0 ? 21f : 0f);
            float nx = -toplam * 0.5f;
            for (int i = 0; i < evNoktalar.Count; i++)
            {
                var kn = evNoktalar[i]; if (kn == null) continue; var r = (RectTransform)kn.transform;
                float en = i == evOdak ? 66f : 24f; r.sizeDelta = new Vector2(en, 24f); r.anchoredPosition = new Vector2(nx + en * 0.5f, 78f); nx += en + 21f;
                var c = nc; c.a = i == evOdak ? 1f : evOdalari[i].AcikOda ? 0.4f : 0.2f; kn.RenkAyarla(c);
            }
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
            if (evYildizYazi != null && yildizUcan == 0) evYildizYazi.text = Ev.Harcanabilir.ToString(); // uçuş sürerken sayı uçuşla artar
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
                YildizUcur(ReklamYildiz); // ana ekran/Bölümler/Evim: görünen sayaca uçar (2026-12-21)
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

        // ===================================================== gök (tur 9 · C) =====================================================
        /// Gökyüzü düzlemi: ekranı tam kaplar; gök, güneş/ay, bulutlar, kuşlar ve üç kat tepe tek dokuda (EvGokCiz, taslaktaki gibi
        /// düz ve ekranda sabit; 3B bulut yok). Ada süsleri EvAdaYerlestir'de.
        void EvDekorKur()
        {
            if (evGok == null)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "EvGok";
                var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit")); mat.SetColor("_BaseColor", Color.white);
                q.GetComponent<MeshRenderer>().sharedMaterial = mat; q.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                evGok = q.transform;
            }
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
            Color gunesRenk; float guc; Color amb;
            switch (f)
            {
                case 1: gunesRenk = new Color(1f, 0.74f, 0.52f); guc = 0.95f; amb = new Color(0.80f, 0.68f, 0.70f); break;
                case 2: gunesRenk = new Color(0.62f, 0.68f, 0.95f); guc = 0.55f; amb = new Color(0.42f, 0.44f, 0.62f); break;
                default: gunesRenk = evIsikSaklandi && evGunes != null ? evGunesRenk : Color.white; guc = evGunesGuc > 0f ? evGunesGuc : 1.2f; amb = evAmbient; break;
            }
            if (evGunes != null) { evGunes.color = gunesRenk; evGunes.intensity = guc; }
            if (f != 0) { RenderSettings.ambientSkyColor = amb; RenderSettings.ambientEquatorColor = amb * 0.9f; RenderSettings.ambientGroundColor = amb * 0.7f; }
            else { RenderSettings.ambientSkyColor = evAmbient; RenderSettings.ambientEquatorColor = evAmbientEkvator; RenderSettings.ambientGroundColor = evAmbientYer; }
            EvGokCiz(f);
            // ışıklı eşyalar
            foreach (var o in evOdalari) o.Isiklar(f != 0, evKam != null ? evKam.transform.rotation * Quaternion.identity : Quaternion.identity);
        }

        /// Yazının tek satırdaki genişliği (nesne henüz etkin/çizilmemiş olsa da çalışır; uzunluğu çağıran kıstırır).
        static float MetinEn(TMP_Text t)
        {
            if (t == null || string.IsNullOrEmpty(t.text)) return 0f;
            float x = t.GetPreferredValues(t.text, 100000f, 100000f).x;
            return float.IsNaN(x) || x < 0f || x > 100000f ? 0f : x;
        }

        static Color Hex(int h) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f);

        /// Gök dokusu (tur 9 · C, evim.html gokyuzu()): taslağın 360×780 ekran ölçüsünde çizilir, düzlem ekranı tam kaplar.
        /// Üç duraklı gök geçişi; gündüz güneş (sağ üst), akşam batan güneş (sol, tepelerin üstünde), gece ay + yıldızlar;
        /// 360/420/500 px yüksekliklerde üç kat dalgalı tepe (ortadakinde koyu çalı tümsekleri). Evim açılırken bir kez.
        void EvGokCiz(int f)
        {
            const int GW = 360, GH = 780;
            int[][] gokR = { new[] { 0x9fd3ea, 0xd6eef1, 0xfbefd6 }, new[] { 0x6f5fa0, 0xe98f7c, 0xfbd3a0 }, new[] { 0x131b3e, 0x25336a, 0x3d4d84 } };
            int[][] tepeR = { new[] { 0xc3dfa6, 0xa7d08b, 0x8fc274 }, new[] { 0xc9a18f, 0xad8589, 0x8c6d7e }, new[] { 0x33496b, 0x293c5c, 0x20304d } };
            var g = gokR[f]; Color g0 = Hex(g[0]), g1 = Hex(g[1]), g2 = Hex(g[2]);
            evPus = g1;
            if (evKam != null) evKam.backgroundColor = g2;
            if (evGokDoku == null) evGokDoku = new Texture2D(GW, GH, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "EvGokDoku" };
            var gp = new Color32[GW * GH];
            // satır y (alttan) ↔ taslak yT = GH-1-y (üstten)
            for (int y = 0; y < GH; y++)
            {
                float t = (GH - 1 - y) / (GH - 1f);
                Color32 c = t < 0.5f ? Color.Lerp(g0, g1, t * 2f) : Color.Lerp(g1, g2, t * 2f - 1f);
                for (int x = 0; x < GW; x++) gp[y * GW + x] = c;
            }
            void Daire(float cx, float cy, float r, Color renk, float opak)
            {
                int x0 = Mathf.Max(0, (int)(cx - r - 1)), x1 = Mathf.Min(GW - 1, (int)(cx + r + 1)), y0 = Mathf.Max(0, (int)(cy - r - 1)), y1 = Mathf.Min(GH - 1, (int)(cy + r + 1));
                for (int yT = y0; yT <= y1; yT++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (yT + 0.5f - cy) * (yT + 0.5f - cy));
                        float a = Mathf.Clamp01(r + 0.5f - d) * opak; if (a <= 0f) continue;
                        int i = (GH - 1 - yT) * GW + x; gp[i] = Color32.Lerp(gp[i], renk, a);
                    }
            }
            var rnd = new System.Random(11);
            int[] hy = { 360, 420, 500 };
            if (f == 2)
            {
                for (int i = 0; i < 55; i++) Daire(-150 + (float)rnd.NextDouble() * 660, (float)rnd.NextDouble() * 380, 0.6f + (float)rnd.NextDouble() * 1.3f, Color.white, 0.9f);
                Daire(282, 118, 42, Hex(0xf4eccd), 0.12f); Daire(282, 118, 21, Hex(0xf4eccd), 1f);
                Daire(276, 113, 4, Hex(0xe2d8b4), 1f); Daire(288, 125, 3, Hex(0xe2d8b4), 1f);
            }
            else if (f == 1) { Daire(86, hy[0] - 6, 60, Hex(0xffb27a), 0.35f); Daire(86, hy[0] - 6, 34, Hex(0xff9a64), 1f); }
            else { Daire(286, 118, 44, Hex(0xffe08a), 0.35f); Daire(286, 118, 26, Hex(0xffd36b), 1f); }
            // bulutlar (taslak: biri güneşin altında küçük, biri ortada büyük) ve üç kuş
            Color bulut = f == 0 ? Color.white : f == 1 ? Hex(0xffe3d6) : Hex(0x56648f); float bo = f == 2 ? 0.7f : 0.95f;
            float[] bx = { 270, 286, 300, 287, 192, 212, 234, 222, 200 }, by = { 181, 170, 182, 184, 252, 236, 250, 257, 258 }, br = { 11, 14, 10, 9, 16, 21, 15, 13, 13 };
            for (int i = 0; i < bx.Length; i++) Daire(bx[i], by[i], br[i], bulut, bo);
            if (f != 2)
            {
                Color kus = new(0.35f, 0.3f, 0.3f, 1f); float[] kx = { 194, 70, 108 }, ky = { 90, 140, 156 };
                for (int i = 0; i < 3; i++) for (int d = -6; d <= 6; d++) { float yy = ky[i] - (6 - Mathf.Abs(d)) * 0.35f; Daire(kx[i] + d, yy, 0.8f, kus, 0.8f); }
            }
            // tepeler: taslağın yolu (C + iki S eğrisi), k. kat 70 px sola kayık; her sütunda üst kenar
            var tp = tepeR[f]; var ust = new float[GW];
            for (int k = 0; k < 3; k++)
            {
                float y0 = hy[k], dx = -70f * k;
                Vector2[] P = { new(-320, y0), new(-200, y0 - 46), new(-90, y0 - 46), new(20, y0), new(130, y0 + 46), new(230, y0 + 26), new(330, y0 - 14), new(430, y0 - 54), new(520, y0 - 40), new(680, y0) };
                for (int x = 0; x < GW; x++) ust[x] = y0;
                for (int sgm = 0; sgm < 3; sgm++)
                {
                    Vector2 a0 = P[sgm * 3], a1 = P[sgm * 3 + 1], a2 = P[sgm * 3 + 2], a3 = P[sgm * 3 + 3]; Vector2 onc = a0;
                    for (int n = 1; n <= 48; n++)
                    {
                        float t = n / 48f, u = 1f - t;
                        var q = u * u * u * a0 + 3f * u * u * t * a1 + 3f * u * t * t * a2 + t * t * t * a3;
                        for (int x = Mathf.Max(0, Mathf.CeilToInt(onc.x + dx)); x <= Mathf.Min(GW - 1, Mathf.FloorToInt(q.x + dx)); x++)
                            ust[x] = Mathf.Lerp(onc.y, q.y, Mathf.InverseLerp(onc.x + dx, q.x + dx, x));
                        onc = q;
                    }
                }
                Color32 hc = Hex(tp[k]);
                for (int x = 0; x < GW; x++)
                    for (int yT = Mathf.Max(0, (int)ust[x] - 1); yT < GH; yT++)
                    {
                        float a = Mathf.Clamp01(yT + 1f - ust[x]); int i = (GH - 1 - yT) * GW + x;
                        gp[i] = a >= 1f ? hc : Color32.Lerp(gp[i], hc, a);
                    }
                if (k == 1)
                {
                    var rr = new System.Random(4); var koyu = Hex(tp[k]) * 0.82f; koyu.a = 1f;
                    for (int i = 0; i < 9; i++) { float x = -250 + i * 100 + (float)rr.NextDouble() * 40, y = y0 + 6 + (float)rr.NextDouble() * 10; Daire(x + dx, y - 7, 6 + (float)rr.NextDouble() * 3, koyu, 1f); }
                }
            }
            evGokDoku.SetPixels32(gp);
            evGokDoku.Apply(false, false);
            if (evGok != null) evGok.GetComponent<MeshRenderer>().sharedMaterial.SetTexture("_BaseMap", evGokDoku);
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
