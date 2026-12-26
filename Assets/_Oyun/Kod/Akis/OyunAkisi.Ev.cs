using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// OyunAkisi parçası — Meta Ev "Evim" (tur 12, 2026-12-21: sıfırdan yeniden tasarım; taslak Tasarim/UI_Taslaklar/tur12/evim_yeni.html):
    /// - Arka plan: menülerin krem puantiyeli keçe panosu (ana menü / Bölümler ile aynı aile; gök, ada, ağaç yok). Saat akşam/gece
    ///   ise pano ve ışık tonu değişir, ışıklı eşyalar parlar.
    /// - Kahraman: odanın 3B dioraması, dikişli yuvarlak keçe tablanın (minder) üstünde; ekranın ortasını kaplar. Oda değişince
    ///   tablalar yana kayar (komşular ekran dışında; sürüklerken kenardan görünür).
    /// - Üst bar (Bölümler haritasıyla aynı): sol mor yuvarlak Ev (Düzenle'de Geri), ortada krem başlık hapı, sağda yeşil yıldız
    ///   sayacı + kırmızı "+" (dükkân); başlığın altında kiremit ilerleme hapı (ev simgesi + evin / odanın eşya sayısı).
    /// - Alt raf (Bölümler rafı gibi kahve dikişli keçe): renkli oda kartları karuseli (ikon, ODA N, ad, sarı çubuk + N/M;
    ///   kilitliyse gri, "SEVİYE N" + seviye çubuğu; bitmişse TAMAM bandı → kartpostal; yeni açıldıysa YENİ bandı), sayfa
    ///   noktaları, başparmak bölgesinde büyük düğme (Düzenle turuncu + rozet / bitmiş oda çamgöbeği / kilitliyse kiremit OYNA).
    /// - Düzenle ekranı: OyunAkisi.EvDuzen.cs.
    /// Performans: Evim açılınca yalnız gereken modeller Addressables'tan yüklenir (EvVarliklari), kapanınca her şey (tabla ağları,
    /// pano malzemesi dahil) yok edilir, paketler bırakılır, Resources.UnloadUnusedAssets çağrılır. Kendi kamerası çizer (gölge/son
    /// işlem yok), gerçek ışık eklenmez. Güncelleme yalnız Evim açıkken (EvMenuGuncelle); dokunulmayan arayüzde raycastTarget kapalı.
    public partial class OyunAkisi
    {
        Transform menuEvKok; readonly List<EvOda> evOdalari = new(); EvOda menuEv;
        Camera evKam; Transform evCocuk, evGok; Material evGokMat; float evNefes;
        // tablalar: her oda kendi keçe tablasında (tabla kökü: oda + minder); karusel
        readonly List<Transform> evAdalar = new(); readonly List<Vector3> evAdaYer = new(); readonly List<Mesh> evAgMeshler = new();
        float evAdaAra = 12f; bool evAdaIlk;
        int evOdak; Vector3 evHedef; float evMesafe, evPy = 0.6f; bool evIlk;
        float evSurukBas = -1f, evSurukX, evSurukY; // kaydırma
        bool evKaydirildi; // bu dokunuş kaydırmaya döndü (oda dokunuşu bastırılır)
        static readonly int DesenNesneId = Shader.PropertyToID("_DesenNesne");
        int evKurDonen; // Evim kurulurken yeri geçersiz kalıp envantere dönen eşya (açılınca bildirilir)
        RectTransform evEkran, evUst, evPano, evBaslik, evGeriDugme, evIlerleme, evYildizArti, evYildizAl; Image evGeriSimge;
        TMP_Text evBaslikYazi, evYildizYazi, evIlerlemeYazi;
        // pano (genel görünüm)
        RectTransform evRaf, evKartSerit, evSolOk, evSagOk, evBuyukDugme, evBuyukIcerik, evRozet; TMP_Text evBuyukYazi, evRozetYazi; Image evBuyukSimge; Tween evBuyukNabiz;
        readonly List<EvKartUI> evKartlar = new(); readonly List<Kece> evNoktalar = new();
        string evYeniOda = ""; int evYeniNo = -1;
        bool KutuAcik => kutuAcilisi != null && kutuAcilisi.Acik;
        const int ReklamYildiz = 2, ReklamYildizGunluk = 3;
        const float RafBoy = 640f, KartAdim = 740f, KartEn2 = 700f; // oda kartı adımı (700 kart + 40 ara) ve eni
        SeritKaydir evKartKaydir; int evEsikEski = -1; // kart şeridi (ScrollRect); Evim açıkken EventSystem sürükleme eşiği (eski değer)
        // Evim kartı (ana sayfa)
        RectTransform evKart, evKartRozet; TMP_Text evKartAlt, evKartRozetYazi, evKartYazi;
        Vector2 oynaAsilBoy, oynaAsilYer; bool oynaOkundu;

        class EvKartUI { public RectTransform kok, dolgu, bant, ikonKok; public Kece kece; public TMP_Text ust, ad, alt, bantYazi; public Image ikon, bantSimge; }

        /// Saat testi (editör/ekran görüntüsü): -1 cihaz saati, 0 gündüz, 1 akşam, 2 gece.
        public static int EvSaatTest = -1;
        // gün ışığı (Evim kapanınca geri döner)
        Light evGunes; Color evGunesRenk, evAmbient, evAmbientEkvator, evAmbientYer; float evGunesGuc; bool evIsikSaklandi;

        EvArayuz EvS => EvArayuz.Ornek;
        static ArayuzAyarlari AyEv => ArayuzAyarlari.Ornek;
        static Color Ay(System.Func<ArayuzAyarlari, Color> f, Color yedek) { var a = AyEv; return a != null ? f(a) : yedek; }
        static Color RafRenk => new(0.478f, 0.361f, 0.282f);
        static Color KilitGri => new(0.66f, 0.62f, 0.58f);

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
            AnaEkraniGotur();
            // Meta Ev modelleri (Addressables) geçiş sürerken eşzamansız yüklenir; geçiş bitince hazırsa hemen, değilse bitince açılır
            // (yerel paket: genelde geçişten önce biter). 1,5 sn'de bitmezse eksikler kurulumda eşzamanlı tamamlanır (donma değil, yedek).
            bool gecti = false, acildi = false;
            void Ac(bool zorla)
            {
                if (acildi || !gecti || !zorla && !EvVarliklari.Hazir) return; acildi = true;
                evYeniOda = Ev.YeniOdaAdi; // görüldü sayılmadan önce: o odaya odaklanılır, kartında YENİ bandı
                if (!EvSahneAc()) { AnaEkranaDon(); return; }
                EvEkranKur(); KilidiAc(0.4f);
                EvKopruBasla(); // ilk oturum köprüsü (3. seviye sonu)
                Ev.YeniOdaGoruldu();
                if (evYeniNo >= 0) EvYeniOdaKutla();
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
            EvKopruKapat();
            EvEkranKaldir();
            EvPencereKaldir();
            // Evim'in modelleri (Addressables) nesneler yok edildikten bir an sonra bırakılır; asıl malzemesi gitmiş renk/saydam eşleri
            // (desen, önizleme) temizlenir, sonra kalan dokular/ağlar
            EvVarliklari.Birak(() => { Parca.OnbellekTemizle(); Saydamlastirici.OnbellekTemizle(); Resources.UnloadUnusedAssets(); });
        }

        /// Android geri tuşu / Esc (Update'ten): kartpostal → deneme → oturum → Düzenle → Evim kapanır.
        bool EvGeri()
        {
            if (evEkran == null) return false;
            if (Dokunma.Kilitli || KutuAcik) return true;
            if (dukkanPano != null && dukkanPano.Acik) { DukkanKapat(); return true; } // O8: yıldız dükkânı Evim'in üstünde: önce o kapanır
            if (evKartpostal != null) { EvKartpostalKapat(); return true; }
            if (Deneniyor) { SekilVazgec(); return true; }
            if (duzen != null && duzen.Oturum) { duzen.Vazgec(); return true; }
            if (evDuzenModu) { EvPanoyaDon(); return true; }
            if (evKopruAcik) { EvdenOyna(); return true; } // D-4: ilk oturum köprüsünde geri = OYNA (ana menüye düşüp köprü kaybolmasın)
            EvimKapat(); return true;
        }

        // ===================================================== sahne =====================================================
        bool EvSahneAc()
        {
            var l = EvListesi.Ornek; if (l == null || l.Sayi == 0 || Ev.MenuOdasi == null) return false;
            if (menuEvKok == null) EvKur();
            Performans.EvDurumu(true); // Evim: sürükleme ve kamera akıcı kalsın (60 kare)
            // dokunmatik sürükleme eşiği yoğunluğa göre (~2 mm): varsayılan 10 piksel yüksek DPI telefonda kısa dokunuşu sürüklemeye
            // çevirip kart/sekme tıklamasını yutabiliyordu; Evim kapanınca eski değer döner
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (es != null && evEsikEski < 0) { evEsikEski = es.pixelDragThreshold; es.pixelDragThreshold = Mathf.Max(evEsikEski, Screen.dpi > 0f ? Mathf.RoundToInt(Screen.dpi * 0.08f) : 24); }
            Shader.SetGlobalFloat(DesenNesneId, 1f); // duvar deseni odanın duvarına sabit (karuselde kaymaz)
            if (evKam == null)
            {
                evKam = new GameObject("EvKamerasi").AddComponent<Camera>();
                evKam.clearFlags = CameraClearFlags.SolidColor; evKam.backgroundColor = new Color(0.925f, 0.878f, 0.8f);
                evKam.fieldOfView = 30f; evKam.nearClipPlane = 0.3f; evKam.farClipPlane = 80f;
                var ek = evKam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>() ?? evKam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                ek.renderShadows = false; ek.renderPostProcessing = false;
            }
            evKam.targetTexture = null; evKam.enabled = true;
            evKam.depth = (dunyaKamera != null ? dunyaKamera.depth : 0f) + 1f; // dünya kamerası menüde hiçbir şey çizmez; ev onun üstünde
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(false);
            FiltreGoster(false); // ev kamerasının kadraj çizgileri (KAYIT, köşeler) görünmesin
            EvPanoKur();
            evDuzenModu = false; evIlk = true; EvKameraUygula(0f);
            EvAtmosfer();
            // kayıtlı yeri yeni kurala göre geçersiz kalan eşya: yakın yere taşınamadıysa envantere döndü (sessiz kayıp yok)
            if (evKurDonen > 0) { int n = evKurDonen; evKurDonen = 0; Tween.Delay(this, 0.6f, a => { if (a.evEkran != null) a.EvBildir(Dil.F("ev.envantereDondu", "{0} eşya envantere alındı", n)); }, useUnscaledTime: true); }
            return true;
        }

        /// Bütün evi kurar: açılış seviyesine ulaşılan odalar açık, öbürleri kilitli (çatılı, asma kilitli). Her oda kendi keçe
        /// tablasına oturur; tablalar karusel dizilir (EvAdaGuncelle).
        void EvKur()
        {
            var l = EvListesi.Ornek; var menuOda = Ev.MenuOdasi; evKurDonen = 0;
            menuEvKok = new GameObject("MetaEv").transform; menuEvKok.position = EvOda.Kok;
            evOdalari.Clear(); evAdalar.Clear(); evAdaYer.Clear(); evOdak = 0; evYeniNo = -1;
            for (int i = 0; i < l.Sayi; i++)
            {
                var o = EvListesi.Oda(l.odalar[i]); if (o == null) continue;
                var ada = new GameObject("Tabla_" + o.kimlik).transform; ada.SetParent(menuEvKok, false);
                evAdalar.Add(ada); evAdaYer.Add(Vector3.zero);
                var e = EvOda.Kur(o, menuEvKok, Ev.OdaAcik(o) || i == 0);
                evKurDonen += e.Donen;
                evOdalari.Add(e);
                EvAdaYerlestir(e, evOdalari.Count - 1);
                if (menuOda != null && o.kimlik == menuOda.kimlik) { menuEv = e; evOdak = evOdalari.Count - 1; }
                if (evYeniOda.Length > 0 && l.odalar[i] == evYeniOda) evYeniNo = evOdalari.Count - 1;
            }
            if (evYeniNo >= 0) { evOdak = evYeniNo; menuEv = evOdalari[evYeniNo]; }
            if (menuEv == null && evOdalari.Count > 0) menuEv = evOdalari[0];
            EvCocukKur();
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
            var es = UnityEngine.EventSystems.EventSystem.current; if (es != null && evEsikEski >= 0) es.pixelDragThreshold = evEsikEski; evEsikEski = -1;
            Shader.SetGlobalFloat(DesenNesneId, 0f);
            EvAtmosferGeri();
            if (evKam != null) { evKam.enabled = false; evKam.ResetProjectionMatrix(); }
            if (menuEvKok != null) { Destroy(menuEvKok.gameObject); menuEvKok = null; }
            foreach (var m in evAgMeshler) if (m != null) Destroy(m); evAgMeshler.Clear();
            EvCocukGezDur(); evLambaOda = null; evOdalari.Clear(); evAdalar.Clear(); evAdaYer.Clear(); menuEv = null; evCocuk = null; evCocukAn = null; evSurukBas = -1f;
            if (evGok != null) { Destroy(evGok.gameObject); evGok = null; }
            if (evGokMat != null) { Destroy(evGokMat); evGokMat = null; }
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(kameraMenude);
            FiltreGoster(true);
        }

        EvOda OdakOda => evOdalari.Count > 0 ? evOdalari[Mathf.Clamp(evOdak, 0, evOdalari.Count - 1)] : null;

        // ===================================================== kamera =====================================================
        /// Kamera odaktaki tablaya aynı izometrik açıdan bakar (yaw −45°, ~34° yukarıdan), hafif nefes alır. Oda, üst bar ile alt
        /// arayüz (raf / çekmece / eylem çubuğu) arasındaki boşluğun ortasına oturur; boşluk küçüldükçe kamera uzaklaşır.
        /// Düzenle kipinde ve eşya/şekil denerken (mobil test 2, 2026-12-21: "düzenleme modunda oda daha yakın olmalı") kamera odanın
        /// kutusunu (zemin + duvar boyu) o boşluğa sığdıracak kadar yaklaşır: oda üst bar ile çekmece arasını doldurur. Geçiş yumuşaktır
        /// (uzaklık ve kadraj üstel sönümle hedefe akar; çekmece büyüyüp küçülünce de aynı). Evim'de kullanıcı yakınlaştırması yoktur.
        void EvKameraUygula(float dt)
        {
            if (evKam == null || evOdalari.Count == 0) return;
            var oda = OdakOda;
            float H = EvTuvalBoy, alt = RafBoy;
            if (evDuzenModu)
            {
                bool gizli = duzen != null && duzen.Oturum || Deneniyor;
                alt = gizli ? 300f : (cekmeceBuyuk ? CekmeceBuyuk : CekmeceKucuk);
            }
            float ust = EvUstAlt + 10f + (gizli2 ? 92f + 38f : 0f); // üst çubuk (+ denerken not hapı) altı
            float bosluk = Mathf.Max(200f, H - ust - alt);
            float py = (alt + bosluk * 0.5f) / H, dolum = Mathf.Clamp(bosluk / H * 1.7f, 0.35f, 1.1f);
            var hedef = EvOda.Kok + new Vector3(0f, 0.2f, 0f);
            if (evDuzenModu && oda != null) hedef = oda.Merkez + Vector3.up * (oda.Yuksek * 0.5f - 0.05f); // Düzenle: odanın kutusunun ortası
            float ae = oda.En + 1.4f, ad = oda.Derin + 1.4f;
            float r = Mathf.Sqrt(ae * ae + ad * ad) * 0.5f * 0.85f;
            float k = evIlk ? 1f : 1f - Mathf.Exp(-dt * 5f); evIlk = false;
            float yaw = -45f + Mathf.Sin(evNefes * 0.3f) * (evDuzenModu ? 0.8f : 2f), pitch = 34f + Mathf.Sin(evNefes * 0.21f + 1f) * (evDuzenModu ? 0.3f : 0.8f);
            var yon = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
            var sag = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            float yarim = evKam.fieldOfView * 0.5f * Mathf.Deg2Rad * 0.42f;
            float tanV = Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float yatay = Mathf.Atan(tanV * evKam.aspect) * 0.95f;
            float dHedef = r / dolum / Mathf.Sin(Mathf.Min(yarim, yatay));
            if (evDuzenModu && oda != null) dHedef = EvDuzenMesafe(oda, hedef, Quaternion.LookRotation(yon), tanV, bosluk / H);
            evHedef = Vector3.Lerp(evHedef, hedef, k); evMesafe = Mathf.Lerp(evMesafe, dHedef, k); evPy = Mathf.Lerp(evPy, py, k);
            float d = evMesafe;
            if (!evDuzenModu) evAdaAra = 2.4f * d * tanV * evKam.aspect + 4f; // komşu tabla ekran dışında
            float surukle = evSurukBas >= 0f && !evDuzenModu ? -(evSurukX - evSurukBas) / Mathf.Max(1f, Screen.width) * evAdaAra * 0.8f : 0f;
            evKam.transform.SetPositionAndRotation(evHedef + sag * surukle - yon * d, Quaternion.LookRotation(yon));
            evKam.ResetProjectionMatrix();
            var m = evKam.projectionMatrix; m[1, 2] = -(2f * evPy - 1f); evKam.projectionMatrix = m; // odayı ekranda py yüksekliğine kaydır
            EvGokUydur();
        }

        /// Pano düzlemi kameranın o anki kadrajını tam kaplar (kamerayla döner, hep arkada); fotoğraf çekerken de çağrılır.
        void EvGokUydur()
        {
            if (evGok == null || evKam == null) return;
            float uz = evKam.farClipPlane * 0.9f;
            var a0 = evKam.ViewportToWorldPoint(new Vector3(0f, 0f, uz)); var a1 = evKam.ViewportToWorldPoint(new Vector3(1f, 0f, uz));
            var a2 = evKam.ViewportToWorldPoint(new Vector3(0f, 1f, uz)); var a3 = evKam.ViewportToWorldPoint(new Vector3(1f, 1f, uz));
            evGok.SetPositionAndRotation((a0 + a3) * 0.5f, evKam.transform.rotation);
            evGok.localScale = new Vector3(Vector3.Distance(a0, a1) * 1.02f, Vector3.Distance(a0, a2) * 1.02f, 1f);
        }

        /// Düzenle kipinde odanın kutusunu (zemin dikdörtgeni × duvar boyu, küçük pay) ekrandaki boşluğa (yükseklik: ndc'de ±bant,
        /// genişlik: %94) sığdıran en kısa kamera uzaklığı. Kadraj merkezi hedefte; her köşe için |y| ≤ bant·tanV·z, |x| ≤ 0,94·tanV·en/boy·z.
        float EvDuzenMesafe(EvOda oda, Vector3 hedef, Quaternion don, float tanV, float bant)
        {
            var s = oda.Sinir2; const float pay = 0.12f;
            float by = bant * 0.92f * tanV, bx = 0.94f * tanV * evKam.aspect, d = 0f;
            var sag = don * Vector3.right; var ust = don * Vector3.up; var ileri = don * Vector3.forward;
            for (int i = 0; i < 8; i++)
            {
                var yerel = new Vector3((i & 1) == 0 ? s.xMin - pay : s.xMax + pay, (i & 2) == 0 ? -0.1f : oda.Yuksek + pay, (i & 4) == 0 ? s.yMin - pay : s.yMax + pay);
                var v = oda.transform.TransformPoint(yerel) - hedef;
                float z = Vector3.Dot(v, ileri);
                d = Mathf.Max(d, Mathf.Abs(Vector3.Dot(v, ust)) / by - z, Mathf.Abs(Vector3.Dot(v, sag)) / bx - z);
            }
            return d;
        }

        /// Eşya denenirken üstte not hapı görünür: oda biraz aşağı iner.
        bool gizli2 => evDuzenModu && evYerNot != null && evYerNot.gameObject.activeSelf;

        /// Arayüz tuvalinin yüksekliği (1080 genişlikte; 1920–2400).
        float EvTuvalBoy { get { var k = Mekanik.Katman; float h = k != null ? k.rect.height : 1920f; return h > 100f ? h : 1920f; } }

        void EvMenuGuncelle()
        {
            if (evKam == null || !evKam.enabled) return;
            float dt = Time.unscaledDeltaTime;
            evNefes += dt;
            EvKaydir();
            EvKameraUygula(dt);
            EvAdaGuncelle(dt);
            EvHapGuncelle();
            EvKopruGuncelle();
            // kilitli odanın asma kilidi hafifçe sallanır (yalnız odaktaki)
            var o = OdakOda; var kt = o != null ? o.KilitT : null;
            if (kt != null) kt.localRotation = Quaternion.Euler(0f, -45f, Mathf.Sin(evNefes * 1.7f) * 7f);
        }

        /// Genel görünümde sağa-sola kaydırma (arayüze değmeyen dokunuş); kıpırdamadan dokunuş odaya: açıksa Düzenle, kilitliyse
        /// kilit sallanır ve koşul söylenir.
        void EvKaydir()
        {
            var p = Pointer.current; if (p == null) return;
            bool serbest = evEkran != null && !evDuzenModu && !Dokunma.Kilitli && !KutuAcik && evKartpostal == null && !(dukkanPano != null && dukkanPano.Acik);
            var pos = p.position.ReadValue();
            if (p.press.wasPressedThisFrame && serbest)
            {
                // 3B odanın üstünden kaydırılır; alttaki oda kartı şeridi kendi ScrollRect'iyle (SeritKaydir) kayar
                if (!EvDuzenle.ArayuzUstunde(pos)) { evSurukBas = pos.x; evSurukX = pos.x; evSurukY = pos.y; evKaydirildi = false; }
            }
            if (evSurukBas < 0f) return;
            if (p.press.isPressed && serbest)
            {
                evSurukX = pos.x;
                if (Mathf.Abs(evSurukX - evSurukBas) > Screen.width * 0.03f || Mathf.Abs(pos.y - evSurukY) > Screen.width * 0.03f) evKaydirildi = true;
                return;
            }
            float dx = evSurukX - evSurukBas, bas = evSurukBas, dy = pos.y - evSurukY;
            float kayma = -dx / Mathf.Max(1f, Screen.width) * evAdaAra * 0.8f; // kameranın sürükleme kayması bırakınca tablalara aktarılır: sıçrama yok
            evSurukBas = -1f;
            if (Mathf.Abs(kayma) > 0.0001f)
            {
                var sagE = new Vector3(0.7071f, 0f, 0.7071f);
                for (int i = 0; i < evAdaYer.Count; i++) { evAdaYer[i] -= sagE * kayma; if (evAdalar[i] != null && evAdalar[i].gameObject.activeSelf) evAdalar[i].localPosition = evAdaYer[i]; }
            }
            if (!serbest) return;
            if (!evKaydirildi && Mathf.Abs(dx) < Screen.width * 0.03f && Mathf.Abs(dy) < Screen.width * 0.03f) { EvOdayaDokun(new Vector2(bas, evSurukY)); return; }
            if (Mathf.Abs(dx) < Screen.width * 0.08f || Mathf.Abs(dy) > Mathf.Abs(dx)) return; // dikey kaydırma oda açmaz, oda değiştirmez
            EvOdakDegis(evOdak + (dx < 0f ? 1 : -1));
        }

        void EvOdakDegis(int yeni)
        {
            yeni = Mathf.Clamp(yeni, 0, evOdalari.Count - 1);
            if (yeni == evOdak) { Ses.Cal(Ses.Tur.Tik, 0.3f, 0.7f); if (yeni < evKartlar.Count) Tween.PunchLocalPosition(evKartlar[yeni].kok, new Vector3(yeni == 0 ? 40f : -40f, 0f, 0f), 0.3f, 4, useUnscaledTime: true); return; }
            evOdak = yeni; EvPanoYaz(); EvCocukTasi();
            Ses.Cal(Ses.Tur.Kapak, 0.35f, 1.25f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f);
        }

        // ===================================================== keçe tabla =====================================================
        /// Odayı tablasına oturtur (oda ortası tabla kökünde) ve altına dikişli yuvarlak keçe minderi kurar: kalın yuvarlak gövde
        /// (tepsi rengi), üstünde beyaz kesik dikiş halkası. Şekil değişince (EvOdaYenidenKur) yeniden çağrılır.
        void EvAdaYerlestir(EvOda e, int i)
        {
            if (i < 0 || i >= evAdalar.Count || e == null) return;
            var ada = evAdalar[i];
            e.transform.SetParent(ada, false);
            var c = e.Sinir2.center; e.transform.localPosition = new Vector3(-c.x, 0f, -c.y);
            var eski = ada.Find("Tabla");
            if (eski != null) { eski.gameObject.SetActive(false); Destroy(eski.gameObject); }
            var kok = new GameObject("Tabla").transform; kok.SetParent(ada, false);
            float r = Mathf.Sqrt(e.En * e.En + e.Derin * e.Derin) * 0.5f + 0.35f;
            var ay = AyEv; var mat = ay != null ? ay.duzRenk : null;
            var g = TablaMesh(r, 0.34f); evAgMeshler.Add(g);
            Parca.Mesh(kok, "Govde", g, mat, new Color(0.56f, 0.42f, 0.32f), new Vector3(0f, -0.36f, 0f));
            var dk = DikisMesh(r - 0.2f, 0.004f); evAgMeshler.Add(dk);
            Parca.Mesh(kok, "Dikis", dk, mat, new Color(1f, 0.97f, 0.92f), new Vector3(0f, -0.015f, 0f));
        }

        /// Yuvarlak keçe minder: üst yüz + kenar (biraz şişkin, alt kenarı içe kıvrık). Tek ağ, 40 dilim.
        static Mesh TablaMesh(float r, float h)
        {
            const int N = 40; var v = new List<Vector3>(); var tr = new List<int>();
            float[] ys = { h, h * 0.92f, h * 0.5f, 0.02f, 0f }; float[] rs = { r - 0.12f, r - 0.02f, r + 0.03f, r - 0.04f, r - 0.2f };
            v.Add(new Vector3(0f, h, 0f));
            for (int s = 0; s < ys.Length; s++) for (int k = 0; k <= N; k++) { float a = k * Mathf.PI * 2f / N; v.Add(new Vector3(Mathf.Cos(a) * rs[s], ys[s], Mathf.Sin(a) * rs[s])); }
            int H(int s, int k) => 1 + s * (N + 1) + k;
            for (int k = 0; k < N; k++) { tr.Add(0); tr.Add(H(0, k + 1)); tr.Add(H(0, k)); }
            for (int s = 0; s < ys.Length - 1; s++) for (int k = 0; k < N; k++) { tr.Add(H(s, k)); tr.Add(H(s, k + 1)); tr.Add(H(s + 1, k)); tr.Add(H(s, k + 1)); tr.Add(H(s + 1, k + 1)); tr.Add(H(s + 1, k)); }
            var m = new Mesh { name = "EvTabla" }; m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }

        /// Dikiş halkası: 30 kısa yassı çizgi (tek ağ).
        static Mesh DikisMesh(float r, float y)
        {
            const int N = 30; var v = new List<Vector3>(); var tr = new List<int>(); const float yari = 0.035f, dolu = 0.55f;
            for (int k = 0; k < N; k++)
            {
                float a0 = k * Mathf.PI * 2f / N, a1 = a0 + Mathf.PI * 2f / N * dolu; int n = v.Count;
                v.Add(new Vector3(Mathf.Cos(a0) * (r - yari), y, Mathf.Sin(a0) * (r - yari))); v.Add(new Vector3(Mathf.Cos(a0) * (r + yari), y, Mathf.Sin(a0) * (r + yari)));
                v.Add(new Vector3(Mathf.Cos(a1) * (r - yari), y, Mathf.Sin(a1) * (r - yari))); v.Add(new Vector3(Mathf.Cos(a1) * (r + yari), y, Mathf.Sin(a1) * (r + yari)));
                tr.Add(n); tr.Add(n + 2); tr.Add(n + 1); tr.Add(n + 1); tr.Add(n + 2); tr.Add(n + 3);
            }
            var m = new Mesh { name = "EvTablaDikis" }; m.SetVertices(v); m.SetTriangles(tr, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m;
        }

        /// Karusel: odaktaki tabla ortada; komşular ekran dışında (sürüklerken kenardan görünür), uzaktakiler kapalı. Genel görünümde
        /// tabla hafifçe soluk nefes alır (Düzenle'de durur). İlk karede yerine atlar.
        void EvAdaGuncelle(float dt)
        {
            if (evAdalar.Count == 0) return;
            float k = evAdaIlk ? 1f : 1f - Mathf.Exp(-dt * 7f);
            evAdaIlk = false;
            var sag = new Vector3(0.7071f, 0f, 0.7071f);
            for (int i = 0; i < evAdalar.Count; i++)
            {
                var a = evAdalar[i]; if (a == null) continue;
                int o = i - evOdak;
                var hedef = sag * (o * evAdaAra);
                var lp = Vector3.Lerp(evAdaYer[i], hedef, k); evAdaYer[i] = lp;
                bool hareket = (lp - hedef).sqrMagnitude > 0.004f;
                bool aktif = o == 0 || !evDuzenModu && (Mathf.Abs(o) == 1 && evSurukBas >= 0f || hareket && Mathf.Abs(o) <= 2);
                if (a.gameObject.activeSelf != aktif) a.gameObject.SetActive(aktif);
                if (!aktif) continue;
                a.localPosition = lp;
            }
        }

        void EvOdayaDokun(Vector2 ekran)
        {
            if (KopruOyna) { if (evBuyukDugme != null) Mekanik.Durt(evBuyukDugme, 0.1f, 0.3f, 6); return; } // köprü sonu: yalnız OYNA
            var isin = evKam.ScreenPointToRay(ekran);
            var o = OdakOda; if (o == null) return;
            var b = new Bounds(o.Merkez + Vector3.up * o.Yuksek * 0.5f, new Vector3(o.En + 0.6f, o.Yuksek + 1f, o.Derin + 0.6f));
            if (!b.IntersectRay(isin)) return;
            if (o.AcikOda) EvDuzenleAc(); else EvKilitliDokun(o);
        }

        void EvKilitliDokun(EvOda o)
        {
            if (o.KilitT != null) Tween.PunchScale(o.KilitT, Vector3.one * 0.25f, 0.4f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Ret, 0.5f); Titresim.Cal(Titresim.Tur.Uyari);
            if (evKartlar.Count > evOdak) Salla(evKartlar[evOdak].kok);
            EvBildir(Dil.F("ev.kilitliKosul", "Seviye {0}'de açılır", o.Oda.acilisSeviye));
        }

        /// Yeni açılan oda: tabla zıplayarak gelir, konfeti sesi, üstte "Yeni oda: X!" notu; kartında YENİ bandı (bu oturum boyunca).
        void EvYeniOdaKutla()
        {
            var o = evYeniNo >= 0 && evYeniNo < evOdalari.Count ? evOdalari[evYeniNo] : null; if (o == null) return;
            var ada = evAdalar[evYeniNo];
            ada.localScale = new Vector3(0.6f, 0.2f, 0.6f);
            Tween.Scale(ada, Vector3.one, 0.7f, Ease.OutElastic, startDelay: 0.35f, useUnscaledTime: true);
            Tween.Delay(this, 0.4f, a => { Ses.Cal(Ses.Tur.Konfeti, 0.6f); Titresim.Cal(Titresim.Tur.Secim); a.EvBildir(Dil.F("ev.yeniOdaEvim", "Yeni oda: {0}!", o.Oda.Ad)); }, useUnscaledTime: true);
        }

        // ===================================================== arayüz: üst bar =====================================================
        /// Evim ekranı (tur 12): üst bar (Bölümler haritasının kalıbı), pano (raf + kartlar + büyük düğme). Düzenle ayrı kökte.
        void EvEkranKur()
        {
            var g = new GameObject("EvEkrani", typeof(RectTransform)); g.transform.SetParent(Mekanik.Katman, false);
            evEkran = (RectTransform)g.transform; evEkran.anchorMin = Vector2.zero; evEkran.anchorMax = Vector2.one; evEkran.offsetMin = evEkran.offsetMax = Vector2.zero;
            if (g.GetComponent<GuvenliAlan>() == null) g.AddComponent<GuvenliAlan>();
            evPano = Tam("Pano", evEkran);
            EvPanoKurUI();
            evUst = Tam("Ust", evEkran);
            EvUstKur();
            EvUstYaz();
            EvPanoYaz(true);
            EvYildizYaz();
            Ev.Degisti += EvYildizYaz;
            Getir(evUst, 0.05f); Getir(evPano, 0.15f);
        }

        /// Üst çubuk ana menü ve haritayla birebir (2026-12-26): ölçüler ArayuzOlcu'dan, kök GenislikOlcegi ile 1080 birimine
        /// getirilir (Evim'in tuvali match 0.5; ölçek farkı burada giderilir). Geri sol üstte, başlık ortada, yıldız sayacı sağda;
        /// üçü aynı orta çizgide; başlığın altında ilerleme rozeti (haritanın albüm rozetiyle aynı yer ve boy).
        void EvUstKur()
        {
            Color krem = Ay(a => a.krem, Mekanik.KeceKrem), koyu = Ay(a => a.yaziKahve, Mekanik.KeceKahve);
            evUst.gameObject.AddComponent<GenislikOlcegi>().Uygula();
            float my = ArayuzOlcu.UstMerkez, ke = ArayuzOlcu.Kenar;
            // sol: mor yuvarlak Ev (genel) / Geri (Düzenle)
            float gc = ArayuzOlcu.GeriCap;
            evGeriDugme = EvDugme("Geri", evUst, new Vector2(gc, gc), Ay(a => a.mor, Mekanik.KeceKahve), new Vector2(0f, 1f), new Vector2(ke, -(my - gc * 0.5f)), gc * 0.5f, () => { if (!EvGeri()) EvimKapat(); });
            evGeriSimge = EvSimgeKoy(evGeriDugme, EvS != null ? EvS.ev : null, ArayuzOlcu.GeriSimge, Vector2.zero, Color.white);
            // orta: krem başlık hapı
            var bb = ArayuzOlcu.Baslik;
            evBaslik = EvKece("Baslik", evUst, bb, krem, new Vector2(0.5f, 1f), new Vector2(0f, -(my - bb.y * 0.5f)), ArayuzOlcu.BaslikYaricap);
            evBaslikYazi = Mekanik.Yazi("Yazi", evBaslik, YaziAlan(ArayuzOlcu.BaslikYaziBoy, ArayuzOlcu.BaslikYazi), new Vector2(0f, 2f), ArayuzOlcu.BaslikYazi, koyu, "");
            evBaslikYazi.textWrappingMode = TextWrappingModes.NoWrap; evBaslikYazi.enableAutoSizing = true; evBaslikYazi.fontSizeMax = ArayuzOlcu.BaslikYazi; evBaslikYazi.fontSizeMin = 34; evBaslikYazi.margin = Vector4.zero;
            // başlığın altında kiremit ilerleme rozeti (ev simgesi + sayı)
            var rb = ArayuzOlcu.Rozet;
            evIlerleme = EvKece("Ilerleme", evUst, rb, Ay(a => a.kiremit, Mekanik.KeceKirmizi), new Vector2(0.5f, 1f), new Vector2(0f, -(ArayuzOlcu.RozetMerkez - rb.y * 0.5f)), ArayuzOlcu.RozetYaricap);
            if (EvS != null && EvS.ev != null) EvSimgeKoy(evIlerleme, EvS.ev, ArayuzOlcu.RozetSimge, Vector2.zero, Color.white).name = "Ev";
            evIlerlemeYazi = Mekanik.Yazi("Sayi", evIlerleme, YaziAlan(new Vector2(200, 64), ArayuzOlcu.RozetYazi), Vector2.zero, ArayuzOlcu.RozetYazi, Color.white, "");
            evIlerlemeYazi.textWrappingMode = TextWrappingModes.NoWrap; evIlerlemeYazi.margin = Vector4.zero;
            // sağ: yeşil yıldız sayacı + turuncu "+" (dokununca yıldız dükkânı); ana menü/harita sayacıyla aynı
            var sb = ArayuzOlcu.Sayac;
            var yb = EvKece("Yildiz", evUst, sb, Ay(a => a.camgobegi, Mekanik.KeceYesil), new Vector2(1f, 1f), new Vector2(-ke, -(my - sb.y * 0.5f)), ArayuzOlcu.SayacYaricap);
            if (EvS != null && EvS.yildiz != null) EvSimgeKoy(yb, EvS.yildiz, ArayuzOlcu.SayacSimge, ArayuzOlcu.SayacSimgeYer, Color.white);
            evYildizYazi = Mekanik.Yazi("Sayi", yb, YaziAlan(ArayuzOlcu.SayacYaziBoy, ArayuzOlcu.SayacYazi), ArayuzOlcu.SayacYaziYer, ArayuzOlcu.SayacYazi, Color.white, "");
            evYildizYazi.textWrappingMode = TextWrappingModes.NoWrap; evYildizYazi.enableAutoSizing = true; evYildizYazi.fontSizeMax = ArayuzOlcu.SayacYazi; evYildizYazi.fontSizeMin = 30; evYildizYazi.margin = Vector4.zero;
            var ybk = yb.GetComponent<Kece>(); if (ybk != null && ybk.Govde != null) ybk.Govde.raycastTarget = true;
            // dokunma alanı en az 120 px yüksek (mobil test denetimi 2026-12-22): sayaç 100 px; görünmez alan üstten/alttan 10 px taşar
            var yda = new GameObject("DokunmaAlani", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            yda.SetParent(yb, false); yda.anchorMin = yda.anchorMax = new Vector2(0.5f, 0.5f); yda.sizeDelta = Vector2.Max(sb, Vector2.one * ArayuzOlcu.DokunmaMin); yda.anchoredPosition = Vector2.zero;
            var ydi = yda.GetComponent<Image>(); ydi.color = Color.clear; ydi.raycastTarget = true; ydi.canvasRenderer.cullTransparentMesh = true;
            yb.gameObject.AddComponent<Button>().onClick.AddListener(() => { Ses.Cal(Ses.Tur.Tik, 0.5f, 1.1f); Tween.PunchScale(yb, Vector3.one * 0.08f, 0.25f, 6, useUnscaledTime: true); EvYildizAlGizle(); YildizDukkanAc(); });
            evYildizArti = Mekanik.Kece("Arti", yb, Vector2.one * ArayuzOlcu.Arti, Ay(a => a.turuncu, Mekanik.KeceKirmizi), ArayuzOlcu.ArtiYaricap, false);
            evYildizArti.anchorMin = evYildizArti.anchorMax = new Vector2(0f, 0f); evYildizArti.anchoredPosition = ArayuzOlcu.ArtiYer;
            var ak = evYildizArti.GetComponent<Kece>(); if (ak != null) { ak.golgeKayma = 3; ak.dokunmaz = true; ak.Kur(); }
            Mekanik.Yazi("Yazi", evYildizArti, YaziAlan(ArayuzOlcu.ArtiYaziBoy, ArayuzOlcu.ArtiYazi), new Vector2(0f, 2f), ArayuzOlcu.ArtiYazi, Color.white, "+");
            foreach (var gr in evYildizArti.GetComponentsInChildren<Graphic>()) gr.raycastTarget = false;
            // yıldız yetmeyince sayacın altında beliren "Yıldız al" hapı (dükkân)
            evYildizAl = EvDugme("YildizAl", evUst, new Vector2(320, 96), Ay(a => a.hardal, Mekanik.KeceSari), new Vector2(1f, 1f), new Vector2(-ke, -(my + sb.y * 0.5f + 24f)), 48f, () => { EvYildizAlGizle(); YildizDukkanAc(); });
            var ya = Mekanik.Yazi("Yazi", evYildizAl, new Vector2(420, 70), Vector2.zero, 42, Color.white, Dil.T("ev.yildizAl", "Yıldız al"));
            ya.textWrappingMode = TextWrappingModes.NoWrap; ya.margin = Vector4.zero; ya.fontSizeMin = 22;
            // yazıya göre genişler (ru/de); sol ucu rozetin sağından içeri girmez
            float azami = ArayuzOlcu.TuvalEn * 0.5f - ke - rb.x * 0.5f - 24f - (30f + 50f + 10f + 34f);
            float yt = Mathf.Min(Mathf.Ceil(MetinEn(ya)), Mathf.Max(150f, azami)), yen = 30f + 50f + 10f + yt + 34f;
            evYildizAl.sizeDelta = new Vector2(yen, 96f); var yk = evYildizAl.GetComponent<Kece>(); if (yk != null) yk.Kur();
            ya.rectTransform.sizeDelta = new Vector2(yt + 4f, 70f); ya.rectTransform.anchoredPosition = new Vector2(-yen * 0.5f + 90f + yt * 0.5f, 0f);
            if (EvS != null && EvS.yildiz != null) EvSimgeKoy(evYildizAl, EvS.yildiz, 50f, new Vector2(-yen * 0.5f + 55f, 2f), Color.white).name = "Yildiz";
            evYildizAl.gameObject.SetActive(false);
        }

        /// Üst çubuğun alt kenarı (ilerleme rozeti dahil), Evim tuvali biriminde, güvenli alan tepesinden: altındaki notlar, bildirim
        /// ve kamera kadrajı buna göre yerleşir (ölçekli çubukla her ekranda aynı boşluk).
        /// Yazı kutusu yüksekliği en az punto × 1,6 (Baloo satır yüksekliği; sahne kurucunun Yazi'siyle aynı kural): aksi hâlde
        /// otomatik boyut yazıyı küçültür ve harita/ana menüdeki aynı sayaçtan ufak görünür.
        static Vector2 YaziAlan(Vector2 alan, float punto) => new(alan.x, Mathf.Max(alan.y, punto * 1.6f));

        float EvUstAlt => ArayuzOlcu.UstAlt * ArayuzOlcu.Carpan(Mekanik.Katman);

        /// Üst bar yazıları: genel görünümde "Evim" + evin toplam eşyası; Düzenle'de oda adı + odanın eşyası. Başlık hapı haritayla
        /// aynı boyda kalır (uzun oda adında yazı küçülür); ilerleme rozeti yazıya göre genişler.
        void EvUstYaz()
        {
            if (evBaslikYazi == null) return;
            var o = OdakOda;
            evBaslikYazi.text = evDuzenModu && o != null ? o.Oda.Ad : Dil.T("ev.baslik", "Evim");
            if (evGeriSimge != null && EvS != null) { float gs = ArayuzOlcu.GeriSimge; evGeriSimge.sprite = evDuzenModu ? EvS.geri : EvS.ev; evGeriSimge.rectTransform.sizeDelta = Vector2.one * (evDuzenModu ? gs * 0.925f : gs); evGeriSimge.rectTransform.anchoredPosition = new Vector2(evDuzenModu ? -3f : 0f, 0f); }
            int al = 0, top = 0;
            if (evDuzenModu && o != null) { al = Ev.KonulanSayi(o.Oda); top = o.Oda.EsyaSayi; } // yerleştirilen (envanterdeki sayılmaz)
            else foreach (var e in evOdalari) { al += Ev.KonulanSayi(e.Oda); top += e.Oda.EsyaSayi; }
            evIlerlemeYazi.text = Dil.F("ev.kartIlerleme", "{0}/{1}", al, top);
            float ss = ArayuzOlcu.RozetSimge, it = Mathf.Min(MetinEn(evIlerlemeYazi), 220f);
            float en = Mathf.Max(ArayuzOlcu.Rozet.x, 28f + ss + 10f + it + 32f), g = ss + 10f + it, x0 = -g * 0.5f; // simge + sayı rozetin ortasında
            evIlerleme.sizeDelta = new Vector2(en, ArayuzOlcu.Rozet.y);
            var ev = evIlerleme.Find("Ev") as RectTransform; if (ev != null) ev.anchoredPosition = new Vector2(x0 + ss * 0.5f, 2f);
            evIlerlemeYazi.rectTransform.sizeDelta = YaziAlan(new Vector2(it + 4f, 64f), ArayuzOlcu.RozetYazi); evIlerlemeYazi.rectTransform.anchoredPosition = new Vector2(x0 + ss + 10f + it * 0.5f, 0f);
            var ik = evIlerleme.GetComponent<Kece>(); if (ik != null) ik.Kur();
        }

        void EvYildizAlGoster()
        {
            if (evYildizAl == null) return;
            Tween.StopAll(evYildizAl);
            evYildizAl.gameObject.SetActive(true); evYildizAl.localScale = Vector3.zero;
            Tween.Scale(evYildizAl, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(evYildizAl, Vector3.one * 1.06f, 0.5f, Ease.InOutSine, cycles: 6, cycleMode: CycleMode.Yoyo, startDelay: 0.4f, useUnscaledTime: true)
                .OnComplete(this, a => a.EvYildizAlGizle());
        }

        void EvYildizAlGizle()
        {
            if (evYildizAl == null || !evYildizAl.gameObject.activeSelf) return;
            Tween.StopAll(evYildizAl);
            Tween.Scale(evYildizAl, Vector3.zero, 0.2f, Ease.InBack, useUnscaledTime: true).OnComplete(evYildizAl, y => y.gameObject.SetActive(false));
        }

        /// Yıldız yetmedi: kiremit not, sayaç sallanır, "+" zıplar, "Yıldız al" hapı belirir (dükkâna götürür).
        void EvYildizYetmez(int eksik)
        {
            EvBildir(Dil.F("ev.yetmez", "{0} yıldız daha gerek", eksik), true);
            YildizSalla(); EvYildizAlGoster();
        }

        void YildizSalla() { if (evYildizYazi != null) Salla(evYildizYazi.transform.parent); if (evYildizArti != null) Tween.PunchScale(evYildizArti, Vector3.one * 0.45f, 0.5f, 6, useUnscaledTime: true); }

        // ===================================================== arayüz: pano (raf, kartlar, büyük düğme) =====================================================
        void EvPanoKurUI()
        {
            Color krem = Ay(a => a.krem, Mekanik.KeceKrem), koyu = Ay(a => a.yaziKahve, Mekanik.KeceKahve);
            // yan oklar (krem yuvarlak, oda hizasında)
            evSolOk = EvDugme("SolOk", evPano, new Vector2(120, 120), krem, new Vector2(0f, 0f), new Vector2(24f, 0f), 60f, () => EvOdakDegis(evOdak - 1));
            evSagOk = EvDugme("SagOk", evPano, new Vector2(120, 120), krem, new Vector2(1f, 0f), new Vector2(-24f, 0f), 60f, () => EvOdakDegis(evOdak + 1));
            foreach (var okd in new[] { evSolOk, evSagOk }) { var kk = okd.GetComponent<Kece>(); if (kk != null) { kk.dikis = false; kk.Kur(); kk.Govde.raycastTarget = true; } }
            if (EvS != null && EvS.geri != null)
            {
                EvSimgeKoy(evSolOk, EvS.geri, 58f, new Vector2(-3f, 0f), koyu);
                EvSimgeKoy(evSagOk, EvS.geri, 58f, new Vector2(3f, 0f), koyu).rectTransform.localEulerAngles = new Vector3(0, 0, 180f);
            }
            // raf: alta yapışık kahve dikişli keçe (alt kenarı ekran dışında)
            evRaf = Mekanik.Kece("Raf", evPano, new Vector2(0f, RafBoy + 110f), RafRenk, 90f);
            evRaf.anchorMin = new Vector2(0f, 0f); evRaf.anchorMax = new Vector2(1f, 0f); evRaf.pivot = new Vector2(0.5f, 0f);
            evRaf.sizeDelta = new Vector2(0f, RafBoy + 110f); evRaf.anchoredPosition = new Vector2(0f, -110f);
            var rk = evRaf.GetComponent<Kece>(); if (rk != null) { rk.golgeKayma = -8f; rk.Kur(); if (rk.Govde != null) rk.Govde.raycastTarget = true; } // dokunuş odaya geçmesin
            // kart şeridi (2026-12-26, kullanıcı kararı): ekran içinde (iki yanda ArayuzOlcu.Kenar, simetrik), sayfa sayfa kayar
            // (SeritKaydir: bir kaydırma = tek kart, gelen kart ortaya yumuşakça oturur ve o oda seçilir; uçlarda esneyip döner).
            // Sürükleme kart tıklaması sayılmaz, kısa dokunuş kartı seçip ortalar. Üstteki 3B oda kaydırması aynı seçimi paylaşır
            // (EvOdakDegis → EvPanoYaz → şerit ortalanır). Seçili kart hep ortada; komşular görünüm kenarında kesilir (taşmaz).
            float kenar = ArayuzOlcu.Kenar;
            var kg = new GameObject("KartGorunum", typeof(RectTransform), typeof(RectMask2D), typeof(Image)).GetComponent<RectTransform>(); kg.SetParent(evRaf, false);
            kg.anchorMin = new Vector2(0f, 1f); kg.anchorMax = new Vector2(1f, 1f); kg.pivot = new Vector2(0.5f, 0.5f);
            kg.sizeDelta = new Vector2(-2f * kenar, 300f); kg.anchoredPosition = new Vector2(0f, -60f - 131f);
            kg.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.004f); // kart arası boşluktan da sürüklenir
            kg.GetComponent<RectMask2D>().padding = new Vector4(0f, -10f, 0f, -30f); // gölge ve TAMAM/YENİ bandı kesilmesin (yalnız yanlar kesilir)
            evKartSerit = new GameObject("Kartlar", typeof(RectTransform)).GetComponent<RectTransform>(); evKartSerit.SetParent(kg, false);
            evKartSerit.anchorMin = new Vector2(0f, 0f); evKartSerit.anchorMax = new Vector2(0f, 1f); evKartSerit.pivot = new Vector2(0f, 0.5f);
            int kn = evOdalari.Count;
            evKartlar.Clear();
            for (int i = 0; i < kn; i++) { var u = OdaKartiKur(i); evKartlar.Add(u); u.kok.anchorMin = u.kok.anchorMax = new Vector2(0f, 0.5f); }
            evKartKaydir = SeritKaydir.Kur(kg, evKartSerit); evKartKaydir.inertia = false; evKartKaydir.movementType = ScrollRect.MovementType.Unrestricted;
            evKartKaydir.duraklar = new float[kn]; for (int i = 0; i < kn; i++) evKartKaydir.duraklar[i] = -i * KartAdim;
            evKartKaydir.Durdu = i => { if (i != evOdak) EvOdakDegis(i); };
            evKartKaydir.Yerlesim = EvKartDiz; EvKartDiz();
            // sayfa noktaları
            evNoktalar.Clear();
            var nk = new GameObject("Noktalar", typeof(RectTransform)).GetComponent<RectTransform>(); nk.SetParent(evRaf, false);
            nk.anchorMin = nk.anchorMax = new Vector2(0.5f, 1f); nk.anchoredPosition = new Vector2(0f, -367f); nk.sizeDelta = Vector2.zero;
            for (int i = 0; i < evOdalari.Count; i++) evNoktalar.Add(Mekanik.Kece("Nokta" + i, nk, new Vector2(30, 30), krem, 15, false, false).GetComponent<Kece>());
            // büyük düğme (başparmak bölgesi): ikon + yazı ortalı grup, köşede rozet
            evBuyukDugme = EvDugme("BuyukDugme", evRaf, new Vector2(720, 166), Ay(a => a.turuncu, Mekanik.KeceKirmizi), new Vector2(0.5f, 1f), new Vector2(0f, -430f), 83f, EvBuyukTik);
            evBuyukDugme.pivot = new Vector2(0.5f, 0.5f); evBuyukDugme.anchoredPosition = new Vector2(0f, -430f - 83f);
            evBuyukIcerik = new GameObject("Icerik", typeof(RectTransform)).GetComponent<RectTransform>(); evBuyukIcerik.SetParent(evBuyukDugme, false);
            evBuyukSimge = EvSimgeKoy(evBuyukIcerik, EvS != null ? EvS.kalem : null, 76f, Vector2.zero, Color.white);
            evBuyukYazi = Mekanik.Yazi("Yazi", evBuyukIcerik, new Vector2(520, 110), Vector2.zero, 76, Color.white, "");
            evBuyukYazi.textWrappingMode = TextWrappingModes.NoWrap; evBuyukYazi.fontSizeMin = 36; evBuyukYazi.margin = Vector4.zero;
            evRozet = Mekanik.Kece("Rozet", evBuyukDugme, new Vector2(78, 78), Ay(a => a.kiremit, Mekanik.KeceKirmizi), 39, false);
            evRozet.anchorMin = evRozet.anchorMax = new Vector2(1f, 1f); evRozet.anchoredPosition = new Vector2(-24f, -10f);
            evRozetYazi = Mekanik.Yazi("Sayi", evRozet, new Vector2(72, 64), Vector2.zero, 42, Color.white, "");
        }

        /// Oda kartlarını görünüm enine göre dizer: ilk ve son kart da ortaya gelebilsin diye iki yanda (görünüm − kart)/2 pay;
        /// şerit odaktaki karta hemen oturur.
        void EvKartDiz()
        {
            if (evKartKaydir == null || evKartSerit == null) return;
            float vw = ((RectTransform)evKartSerit.parent).rect.width, pay = Mathf.Max(0f, (vw - KartEn2) * 0.5f); int kn = evKartlar.Count;
            evKartSerit.sizeDelta = new Vector2(pay * 2f + KartEn2 + Mathf.Max(0, kn - 1) * KartAdim, 0f);
            for (int i = 0; i < kn; i++) evKartlar[i].kok.anchoredPosition = new Vector2(pay + KartEn2 * 0.5f + i * KartAdim, 0f);
            evKartKaydir.Git(evOdak, true);
        }

        static Color OdaRengi(int i)
        {
            switch (i % 6)
            {
                case 0: return Ay(a => a.turuncu, Mekanik.KeceKirmizi);
                case 1: return Ay(a => a.camgobegi, Mekanik.KeceYesil);
                case 2: return Ay(a => a.mor, Mekanik.KeceKahve);
                case 3: return Ay(a => a.hardal, Mekanik.KeceSari);
                case 4: return new Color(0.31f, 0.525f, 0.627f);
                default: return Ay(a => a.kiremit, Mekanik.KeceKirmizi);
            }
        }

        /// Oda kartı (700×262, Bölümler dünya kartının kalıbı): solda yuvarlak ikon (odanın ilk eşyası / kilit), "ODA N" ya da
        /// "SEVİYE N", ad, altta sarı çubuk + sayı; sağ üstte bant (TAMAM / YENİ). Dokununca: komşuysa ona geçilir; odaktaysa
        /// bitmiş oda kartpostal, açık oda Düzenle, kilitli oda koşul.
        EvKartUI OdaKartiKur(int i)
        {
            var u = new EvKartUI();
            u.kok = Mekanik.Kece("Kart" + i, evKartSerit, new Vector2(700, 262), OdaRengi(i), 56f);
            u.kece = u.kok.GetComponent<Kece>(); if (u.kece.Govde != null) u.kece.Govde.raycastTarget = true;
            u.ikonKok = Mekanik.Kece("Ikon", u.kok, new Vector2(124, 124), new Color(1f, 1f, 1f, 0.28f), 62f, false, false);
            u.ikonKok.anchoredPosition = new Vector2(-350f + 40f + 62f, 30f);
            u.ikon = EvSimgeKoy(u.ikonKok, null, 84f, Vector2.zero, Color.white);
            u.ust = Mekanik.Yazi("Ust", u.kok, new Vector2(430, 40), new Vector2(-350f + 186f + 215f, 74f), 32, new Color(1f, 1f, 1f, 0.88f), "");
            u.ust.alignment = TextAlignmentOptions.Left; u.ust.textWrappingMode = TextWrappingModes.NoWrap; u.ust.characterSpacing = 6f; u.ust.margin = Vector4.zero;
            u.ad = Mekanik.Yazi("Ad", u.kok, new Vector2(460, 80), new Vector2(-350f + 186f + 230f, 22f), 66, Color.white, "");
            u.ad.alignment = TextAlignmentOptions.Left; u.ad.textWrappingMode = TextWrappingModes.NoWrap; u.ad.fontSizeMin = 34; u.ad.margin = Vector4.zero;
            var yuva = Mekanik.Kece("Cubuk", u.kok, new Vector2(430, 30), new Color(0.24f, 0.14f, 0.08f, 0.25f), 15f, false, false);
            yuva.anchoredPosition = new Vector2(-350f + 44f + 215f, -84f);
            u.dolgu = Mekanik.Kece("Dolgu", yuva, new Vector2(430, 30), new Color(0.953f, 0.812f, 0.322f), 15f, false, false);
            u.dolgu.anchorMin = u.dolgu.anchorMax = new Vector2(0f, 0.5f); u.dolgu.pivot = new Vector2(0f, 0.5f); u.dolgu.anchoredPosition = Vector2.zero;
            u.alt = Mekanik.Yazi("Sayi", u.kok, new Vector2(170, 56), new Vector2(350f - 44f - 85f, -84f), 44, Color.white, "");
            u.alt.alignment = TextAlignmentOptions.Right; u.alt.textWrappingMode = TextWrappingModes.NoWrap; u.alt.fontSizeMin = 26; u.alt.margin = Vector4.zero;
            // bant: hafif eğik keçe şerit (dikişsiz), kartın sağ üstünden taşar
            u.bant = Mekanik.Kece("Bant", u.kok, new Vector2(220, 64), Ay(a => a.hardal, Mekanik.KeceSari), 14f, false);
            u.bant.anchorMin = u.bant.anchorMax = new Vector2(1f, 1f); u.bant.anchoredPosition = new Vector2(-120f, 2f); u.bant.localEulerAngles = new Vector3(0, 0, 5f);
            u.bantSimge = EvSimgeKoy(u.bant, EvS != null ? EvS.kamera : null, 38f, Vector2.zero, Color.white);
            u.bantYazi = Mekanik.Yazi("Yazi", u.bant, new Vector2(200, 52), Vector2.zero, 38, Color.white, "");
            u.bantYazi.textWrappingMode = TextWrappingModes.NoWrap; u.bantYazi.margin = Vector4.zero; u.bantYazi.characterSpacing = 4f; u.bantYazi.fontSizeMin = 24;
            int no = i;
            var b = u.kok.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None;
            b.onClick.AddListener(() => EvKartTik(no));
            return u;
        }

        void EvKartTik(int i)
        {
            if (Dokunma.Kilitli || KutuAcik || evKartpostal != null) return; // şeritte sürükleme tıklama sayılmaz (ScrollRect sürükleme başlayınca tıklamayı iptal eder)
            var u = evKartlar[i]; Mekanik.Durt(u.kok, -0.05f, 0.2f, 4);
            if (i != evOdak) { EvOdakDegis(i); return; }
            var o = OdakOda; if (o == null) return;
            if (!o.AcikOda) { EvKilitliDokun(o); return; }
            if (KopruOyna) { if (evBuyukDugme != null) Mekanik.Durt(evBuyukDugme, 0.1f, 0.3f, 6); return; } // köprü sonu: yalnız OYNA
            Ses.Cal(Ses.Tur.Tik, 0.5f); Titresim.Cal(Titresim.Tur.Secim, 0.5f);
            if (Ev.Tamam(o.Oda)) EvKartpostalAc(o.Oda, false); else EvDuzenleAc();
        }

        /// Kartın içeriği (oda durumuna göre).
        void OdaKartiYaz(int i)
        {
            var u = evKartlar[i]; var o = evOdalari[i]; var oda = o.Oda;
            bool acik = o.AcikOda, tamam = acik && Ev.Tamam(oda), yeni = i == evYeniNo && !tamam; // bitmiş oda TAMAM bandı YENİ'yi ezer
            u.kece.RenkAyarla(acik ? OdaRengi(i) : KilitGri);
            Sprite ik = null;
            if (!acik) ik = EvS != null ? EvS.kilit : null;
            else if (oda.esyalar != null) { foreach (var e in oda.esyalar) if (e != null && e.capa && e.resim != null) { ik = e.resim; break; } if (ik == null) foreach (var e in oda.esyalar) if (e != null && e.resim != null) { ik = e.resim; break; } }
            u.ikon.sprite = ik; u.ikon.gameObject.SetActive(ik != null); u.ikon.color = acik ? Color.white : new Color(1f, 1f, 1f, 0.95f);
            u.ikon.rectTransform.sizeDelta = Vector2.one * (acik ? 92f : 70f);
            u.ad.text = oda.Ad;
            float oran; string sayi;
            if (acik)
            {
                u.ust.text = Dil.F("ev.odaNo", "ODA {0}", i + 1);
                int al = Ev.KonulanSayi(oda), top = oda.EsyaSayi; oran = top > 0 ? al / (float)top : 0f; sayi = Dil.F("ev.kartIlerleme", "{0}/{1}", al, top);
            }
            else
            {
                int sv = Mathf.Max(1, oda.acilisSeviye), simdi = Mathf.Clamp(Ev.AcikSeviye, 0, sv); // ulaşılan (açık) seviye, oda bu sayı sv olunca açılır
                u.ust.text = Dil.F("ev.kartSeviye", "SEVİYE {0}", sv);
                oran = simdi / (float)sv; sayi = Dil.F("ev.kartIlerleme", "{0}/{1}", simdi, sv);
            }
            u.alt.text = sayi;
            var yuva = (RectTransform)u.dolgu.parent; u.dolgu.gameObject.SetActive(oran > 0.001f);
            u.dolgu.sizeDelta = new Vector2(Mathf.Max(30f, yuva.sizeDelta.x * Mathf.Clamp01(oran)), 30f); u.dolgu.GetComponent<Kece>().Kur();
            // bant
            bool bant = tamam || yeni; u.bant.gameObject.SetActive(bant);
            if (bant)
            {
                u.bantYazi.text = yeni ? Dil.T("ana.flamaYeni", "YENİ") + "!" : Dil.T("yas.tamam", "TAMAM") + "!";
                u.bant.GetComponent<Kece>().RenkAyarla(yeni ? Ay(a => a.kiremit, Mekanik.KeceKirmizi) : Ay(a => a.hardal, Mekanik.KeceSari));
                bool sim = !yeni && u.bantSimge.sprite != null; u.bantSimge.gameObject.SetActive(sim);
                float tw = Mathf.Min(MetinEn(u.bantYazi), 230f), se = sim ? 38f + 10f : 0f, en = 30f + se + tw + 30f;
                u.bant.sizeDelta = new Vector2(en, 64f); u.bant.anchoredPosition = new Vector2(-en * 0.5f - 30f, 4f);
                u.bantSimge.rectTransform.anchoredPosition = new Vector2(-en * 0.5f + 30f + 19f, 1f);
                u.bantYazi.rectTransform.sizeDelta = new Vector2(tw + 4f, 52f); u.bantYazi.rectTransform.anchoredPosition = new Vector2(-en * 0.5f + 30f + se + tw * 0.5f, 0f);
                u.bant.GetComponent<Kece>().Kur();
            }
        }

        /// Genel görünüm: kartlar (karusel), noktalar, oklar, büyük düğme (Düzenle turuncu + nabız / bitmiş oda çamgöbeği /
        /// kilitliyse kiremit OYNA · Seviye X).
        void EvPanoYaz(bool ilk = false)
        {
            if (evRaf == null || evOdalari.Count == 0) return;
            var o = OdakOda; float H = EvTuvalBoy;
            for (int i = 0; i < evKartlar.Count; i++)
            {
                OdaKartiYaz(i);
                var r = evKartlar[i].kok; float s = i == evOdak ? 1f : 0.92f; // kartlar şeritte sabit; şerit odaktaki karta kayar
                if (ilk) r.localScale = Vector3.one * s;
                else { Tween.StopAll(r); Tween.Scale(r, Vector3.one * s, 0.3f, Ease.OutCubic, useUnscaledTime: true); }
            }
            if (evKartKaydir != null) evKartKaydir.Git(evOdak, ilk);
            for (int i = 0; i < evNoktalar.Count; i++)
            {
                var kn = evNoktalar[i]; var r = (RectTransform)kn.transform; float en = i == evOdak ? 76f : 30f;
                float x = 0f; for (int j = 0; j < i; j++) x += (j == evOdak ? 76f : 30f) + 18f;
                float toplam = 0f; for (int j = 0; j < evNoktalar.Count; j++) toplam += (j == evOdak ? 76f : 30f) + (j > 0 ? 18f : 0f);
                r.sizeDelta = new Vector2(en, 30f); r.anchoredPosition = new Vector2(-toplam * 0.5f + x + en * 0.5f, 0f);
                var c = Ay(a => a.krem, Mekanik.KeceKrem); c.a = i == evOdak ? 1f : evOdalari[i].AcikOda ? 0.5f : 0.25f; kn.RenkAyarla(c);
            }
            // oklar: oda boşluğunun ortasında
            float oy = RafBoy + (H - (EvUstAlt + 10f) - RafBoy) * 0.5f;
            evSolOk.anchoredPosition = new Vector2(24f, oy); evSagOk.anchoredPosition = new Vector2(-24f, oy);
            evSolOk.pivot = new Vector2(0f, 0.5f); evSagOk.pivot = new Vector2(1f, 0.5f);
            evSolOk.gameObject.SetActive(evOdak > 0); evSagOk.gameObject.SetActive(evOdak < evOdalari.Count - 1);
            // büyük düğme
            bool tamam = o.AcikOda && Ev.Tamam(o.Oda); Color renk; bool nabiz = false;
            if (o.AcikOda && !KopruOyna) // köprüde eşya konduysa düğme OYNA (ilk oturum)
            {
                evBuyukYazi.text = Dil.T("ev.duzenle", "Düzenle");
                evBuyukSimge.sprite = EvS != null ? EvS.kalem : null;
                int n = EvOdaAlinabilir(o.Oda);
                evRozet.gameObject.SetActive(n > 0); evRozetYazi.text = n > 9 ? "9+" : n.ToString();
                renk = tamam ? Ay(a => a.camgobegi, Mekanik.KeceYesil) : Ay(a => a.turuncu, Mekanik.KeceKirmizi); nabiz = !tamam && n > 0;
            }
            else
            {
                evBuyukYazi.text = HepsiBitti ? Dil.T("ev.oyna", "OYNA") : Dil.T("ev.oyna", "OYNA") + " <size=60%>" + Dil.F("ev.seviyeAlt", "· Seviye {0}", OynanacakSeviye + 1) + "</size>";
                evBuyukSimge.sprite = EvS != null ? EvS.oyna : null;
                evRozet.gameObject.SetActive(false);
                renk = Ay(a => a.kiremit, Mekanik.KeceKirmizi);
            }
            EvRenk(evBuyukDugme, renk);
            evBuyukSimge.gameObject.SetActive(evBuyukSimge.sprite != null);
            float yEn = Mathf.Min(MetinEn(evBuyukYazi), 520f);
            float simgeEn = evBuyukSimge.sprite != null ? 76f + 22f : 0f, gx = -(simgeEn + yEn) * 0.5f;
            evBuyukSimge.rectTransform.anchoredPosition = new Vector2(gx + 38f, 2f);
            evBuyukYazi.rectTransform.sizeDelta = new Vector2(yEn + 4f, 110f); evBuyukYazi.rectTransform.anchoredPosition = new Vector2(gx + simgeEn + yEn * 0.5f, 0f);
            if (nabiz && !evBuyukNabiz.isAlive) evBuyukNabiz = Tween.Scale(evBuyukDugme, Vector3.one, Vector3.one * 1.04f, 0.7f, Ease.InOutSine, cycles: -1, cycleMode: CycleMode.Yoyo, startDelay: 0.4f, useUnscaledTime: true);
            else if (!nabiz && evBuyukNabiz.isAlive) { evBuyukNabiz.Stop(); evBuyukDugme.localScale = Vector3.one; }
            EvUstYaz();
        }

        void EvBuyukTik()
        {
            var o = OdakOda; if (o == null) return;
            if (o.AcikOda && !KopruOyna) { EvDuzenleAc(); return; }
            // kilitli oda (ya da ilk oturum köprüsünün sonu): oyuna dön (Seviye X)
            EvdenOyna();
        }

        /// Evim'den doğrudan oyuna (OYNA · Seviye X): büyük düğme ve köprüdeyken geri tuşu.
        void EvdenOyna()
        {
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
            if (evRaf != null && !evDuzenModu) EvPanoYazSessiz();
            if (evDuzenModu) EvDuzenBaslikYaz();
        }

        void EvPanoYazSessiz()
        {
            var o = OdakOda; if (o == null || evRozet == null) return;
            if (o.AcikOda) { int n = EvOdaAlinabilir(o.Oda); evRozet.gameObject.SetActive(n > 0); evRozetYazi.text = n > 9 ? "9+" : n.ToString(); }
            for (int i = 0; i < evKartlar.Count; i++) OdaKartiYaz(i);
            EvUstYaz();
        }

        int ReklamYildizKalan => Kayit.GetInt("ev.reklamGun", 0) == Bugun ? Mathf.Max(0, ReklamYildizGunluk - Kayit.GetInt("ev.reklamSayi", 0)) : ReklamYildizGunluk;

        /// Ödüllü reklamla +2 yıldız (günde 3 kez; yıldız dükkânındaki reklam satırından).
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

        void EvEkranKaldir()
        {
            Ev.Degisti -= EvYildizYaz;
            EvKartpostalKapat(true);
            foreach (var t in evPlanDokulari) if (t != null) Destroy(t); evPlanDokulari.Clear();
            evKutlanan = null;
            if (evBuyukNabiz.isAlive) evBuyukNabiz.Stop();
            if (duzen != null) { Destroy(duzen); duzen = null; }
            if (evEkran != null) { Destroy(evEkran.gameObject); evEkran = null; }
            if (desenDeneme != null) { var od = OdakOda; if (od != null) od.DesenBoya(od.Oda.Desen); } // denenen desen kalıcı görünmesin
            evDuzenModu = false; sekilDeneme = -1; desenDeneme = null; katalogIcerik = null; evCekmece = null; evEylem = null; evYerNot = null;
            evRaf = null; evKartSerit = null; evKartKaydir = null; evKartlar.Clear(); evNoktalar.Clear(); evBildirim = null; evYildizAl = null; evYeniOda = ""; evYeniNo = -1;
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

        static void EvRenk(RectTransform r, Color c) { var k = r != null ? r.GetComponent<Kece>() : null; if (k != null) k.RenkAyarla(c); }

        // ---- Evim içi kısa bildirim (üst barın altında): krem dikişli hap; uyarıda kiremit yazı
        RectTransform evBildirim; TMP_Text evBildirimYazi;
        void EvBildir(string metin, bool uyari = false)
        {
            if (evEkran == null) { Bildir(metin); return; }
            if (evBildirim == null)
            {
                evBildirim = EvKece("Bildirim", evEkran, new Vector2(820, 104), Ay(a => a.krem, Mekanik.KeceKrem), new Vector2(0.5f, 1f), new Vector2(0f, -270f), 52f);
                evBildirimYazi = Mekanik.Yazi("Yazi", evBildirim, new Vector2(960, 84), Vector2.zero, 44, Mekanik.KeceKahve, "");
                evBildirimYazi.textWrappingMode = TextWrappingModes.NoWrap; evBildirimYazi.fontSizeMin = 26; evBildirimYazi.margin = Vector4.zero;
            }
            evBildirim.SetAsLastSibling();
            evBildirimYazi.text = metin; evBildirimYazi.color = uyari ? Ay(a => a.kiremit, Mekanik.KeceKirmizi) : Ay(a => a.yaziKahve, Mekanik.KeceKahve);
            float azami = Mathf.Min(1040f, EvTuvalEn - 40f); // dar tuvalde (uzun telefon, match 0.5) hap ekrandan taşmaz
            evBildirimYazi.rectTransform.sizeDelta = new Vector2(azami - 100f, 84f);
            float tw = Mathf.Min(Mathf.Ceil(MetinEn(evBildirimYazi)), azami - 100f);
            evBildirimYazi.rectTransform.sizeDelta = new Vector2(tw + 4f, 84f);
            evBildirim.sizeDelta = new Vector2(tw + 100f, 104f); evBildirim.GetComponent<Kece>().Kur();
            evBildirim.anchoredPosition = new Vector2(0f, -(EvUstAlt + 20f + (gizli2 ? 92f + 28f : 0f)));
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
            CocukIzi.Kaldir(); // bölümden kalan kaza izi/elindeki eşya kopyaya geçmesin (menü temizliği 0,6 sn gecikmeli)
            var tut = new GameObject("Cocuk"); tut.SetActive(false); tut.transform.SetParent(menuEv.transform, false);
            var g = Instantiate(an.gameObject, tut.transform); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity;
            foreach (var m in g.GetComponentsInChildren<MonoBehaviour>(true)) DestroyImmediate(m);
            foreach (var col in g.GetComponentsInChildren<Collider>(true)) DestroyImmediate(col);
            foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            var a2 = g.GetComponent<Animator>(); if (a2 != null) { a2.applyRootMotion = false; a2.cullingMode = AnimatorCullingMode.CullCompletely; }
            evCocuk = tut.transform; evCocukAn = a2; evCocukKat = -1;
            EvCocukYerlestir(menuEv);
            tut.SetActive(true);
            if (a2 != null && a2.isActiveAndEnabled && a2.runtimeAnimatorController != null) evCocukKat = a2.GetLayerIndex("Yuruyus"); // etkin olmayan Animator'da sorgu uyarı verir
            EvCocukGezDur(); evGezRutin = StartCoroutine(EvCocukGez());
        }

        // ---------------- çocuk canlılığı (kullanıcı kararı 2026-12-26: "biraz eklensin") ----------------
        // 8–15 sn'de bir odadaki boş bir noktaya ya da yerleştirilmiş koltuk/kanepe/halının yanına kısa yürür, biraz durur, geri döner.
        // Sürekli Update yok: bekleme eşyordamı + yürüyüş tween'i (yalnız yürürken kare başı). Eşyaların içinden geçmez (yol hücre
        // hücre denetlenir; halı ayrı katman, üstünden yürünür). Düzenleme oturumu, kutlama, kartpostal ya da bak-zıpla tepkisi
        // varken başlamaz; onlar Tween.StopAll(evCocuk) ile yürüyüşü keser, eşyordam yürüyüş katmanını söndürür.
        Animator evCocukAn; int evCocukKat = -1; Coroutine evGezRutin;
        static readonly int EvH_Yuru = Animator.StringToHash("Yuru"), EvH_Bosta = Animator.StringToHash("Bosta"), EvP_Faz = Animator.StringToHash("Faz");
        const float EvCocukHiz = 0.55f, EvCocukAdim = 0.75f, EvCocukYaricap = 0.2f; // m/sn, bir yürüyüş döngüsünün yolu (m), beden yarıçapı

        void EvCocukGezDur()
        {
            if (evGezRutin != null) { StopCoroutine(evGezRutin); evGezRutin = null; }
            EvCocukKatman(0f);
        }

        void EvCocukKatman(float w)
        {
            if (evCocukAn != null && evCocukKat >= 0) evCocukAn.SetLayerWeight(evCocukKat, w);
        }

        bool EvCocukSerbest(EvOda o) => evCocuk != null && o != null && o.AcikOda && evCocuk.parent == o.transform && (duzen == null || !duzen.Oturum)
            && evKartpostal == null && !KutuAcik && evKutlanan == null && evCocuk.localScale.x > 0.99f && Tween.GetTweensCount(evCocuk) == 0;

        System.Collections.IEnumerator EvCocukGez()
        {
            while (evCocuk != null)
            {
                yield return new WaitForSecondsRealtime(Random.Range(8f, 15f));
                var o = OdakOda; if (!EvCocukSerbest(o)) continue;
                var ev = evCocuk.localPosition; ev.y = 0f;
                if (!EvCocukHedef(o, ev, out var hedef)) continue;
                bool vardi = false;
                yield return EvCocukYuru(o, hedef, b => vardi = b);
                if (!vardi) continue;
                yield return new WaitForSecondsRealtime(Random.Range(1.5f, 3f));
                o = OdakOda; if (!EvCocukSerbest(o)) continue;
                var d = o.ZeminDolu();
                if (EvCocukYol(o, d, hedef, ev)) yield return EvCocukYuru(o, ev, null); // eski yeri doluysa olduğu yerde kalır
            }
        }

        /// Yürüyüş hedefi: yerleştirilmiş koltuk/kanepe önü, halının ortası ya da rastgele boş nokta (0,6–2,4 m; yol açık olmalı).
        bool EvCocukHedef(EvOda o, Vector3 bas, out Vector3 hedef)
        {
            hedef = bas; var d = o.ZeminDolu(); var aday = new List<Vector3>();
            foreach (var y in Ev.Esyalar(o.Oda))
            {
                if (!y.konuldu || y.yuzey != (int)EvYuzey.Zemin) continue;
                var e = o.Esya(y.e); if (e == null || !o.nesneler.TryGetValue(y.e, out var g) || g == null || !g.activeSelf) continue;
                var b = o.KutuYerel(y.e); if (b.size == Vector3.zero) continue;
                if (e.kategori == EvKategori.Zemin) { aday.Add(new Vector3(b.center.x, 0f, b.center.z)); continue; } // halının üstü
                if (e.kategori != EvKategori.Mobilya) continue;
                var on = g.transform.localRotation * Vector3.back; // ön yüz -Z
                float uz = Mathf.Abs(on.x) * b.extents.x + Mathf.Abs(on.z) * b.extents.z + EvCocukYaricap + 0.12f;
                aday.Add(new Vector3(b.center.x, 0f, b.center.z) + on * uz);
            }
            var s = o.Oda.SekilSiniri;
            for (int k = 0; k < 6; k++) aday.Add(new Vector3(Random.Range(s.xMin + 1f, s.xMax - 1f) * EvOda.H, 0f, Random.Range(s.yMin + 1f, s.yMax - 1f) * EvOda.H));
            for (int k = 0; k < 12 && aday.Count > 0; k++)
            {
                int i = Random.Range(0, aday.Count); var h = aday[i]; aday.RemoveAt(i);
                float m = Vector3.Distance(h, bas); if (m < 0.6f || m > 2.4f) continue;
                if (!EvCocukYol(o, d, bas, h)) continue;
                hedef = h; return true;
            }
            return false;
        }

        /// a → b doğrusu boyunca bedenin kapladığı hücreler boş mu (şeklin içi, yapı ve eşya yok; halılar sayılmaz).
        static bool EvCocukYol(EvOda o, bool[,] d, Vector3 a, Vector3 b)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(a, b) / 0.08f));
            for (int k = 0; k <= n; k++)
            {
                var p = Vector3.Lerp(a, b, k / (float)n);
                int x0 = Mathf.FloorToInt((p.x - EvCocukYaricap) / EvOda.H), x1 = Mathf.FloorToInt((p.x + EvCocukYaricap) / EvOda.H);
                int y0 = Mathf.FloorToInt((p.z - EvCocukYaricap) / EvOda.H), y1 = Mathf.FloorToInt((p.z + EvCocukYaricap) / EvOda.H);
                for (int i = x0; i <= x1; i++) for (int j = y0; j <= y1; j++)
                    if (i < 0 || j < 0 || i >= o.Oda.boyut.x || j >= o.Oda.boyut.y || d[i, j]) return false;
            }
            return true;
        }

        /// Hedefe döner ve yürür (yürüyüş katmanı, adım evresi yola bağlı). Başka tepki Tween.StopAll ile keserse sonuç false.
        System.Collections.IEnumerator EvCocukYuru(EvOda o, Vector3 hedef, System.Action<bool> sonuc)
        {
            var c = evCocuk; if (c == null) { sonuc?.Invoke(false); yield break; }
            var bas = c.localPosition; bas.y = 0f; var yon = hedef - bas; float m = yon.magnitude;
            if (m < 0.05f) { sonuc?.Invoke(true); yield break; }
            var donus = Quaternion.LookRotation(o.transform.TransformDirection(yon / m));
            if (evCocukKat < 0 && evCocukAn != null && evCocukAn.isActiveAndEnabled && evCocukAn.runtimeAnimatorController != null) evCocukKat = evCocukAn.GetLayerIndex("Yuruyus");
            if (evCocukAn == null || evCocukKat < 0) { sonuc?.Invoke(false); yield break; } // yürüyüş klibi yoksa kaymasın, yürümesin
            if (evCocukAn != null && evCocukKat >= 0) { evCocukAn.Play(EvH_Yuru, evCocukKat, 0f); evCocukAn.SetFloat(EvP_Faz, 0f); }
            yield return Tween.Rotation(c, donus, 0.3f, Ease.OutCubic, useUnscaledTime: true).ToYieldInstruction();
            if (evCocuk != c || Quaternion.Angle(c.rotation, donus) > 2f) { EvCocukKatman(0f); sonuc?.Invoke(false); yield break; } // kesildi
            float sure = m / EvCocukHiz;
            yield return Tween.Custom(c, 0f, 1f, sure, (t, u) =>
            {
                t.localPosition = Vector3.Lerp(bas, hedef, u);
                if (evCocukAn != null && evCocukKat >= 0)
                {
                    evCocukAn.SetLayerWeight(evCocukKat, Mathf.Clamp01(Mathf.Min(u * sure, (1f - u) * sure) / 0.2f)); // başta/sonda yumuşak
                    evCocukAn.SetFloat(EvP_Faz, Mathf.Repeat(u * m / EvCocukAdim, 1f));
                }
            }, Ease.Linear, useUnscaledTime: true).ToYieldInstruction();
            EvCocukKatman(0f);
            bool vardi = evCocuk == c && (c.localPosition - hedef).sqrMagnitude < 0.0025f;
            sonuc?.Invoke(vardi);
        }

        /// Kısa beden tepkisi (taban katmanındaki hazır klip), sonra boşta duruşa döner.
        void EvCocukTepki(int durum, float sure)
        {
            if (evCocukAn == null) return;
            evCocukAn.CrossFadeInFixedTime(durum, 0.2f, 0);
            Tween.Delay(this, sure, a => { if (a.evCocukAn != null) a.evCocukAn.CrossFadeInFixedTime(EvH_Bosta, 0.3f, 0); }, useUnscaledTime: true);
        }

        /// Akşam/gece odadaki lamba yanınca ya da sönünce (ışıklı eşya kondu/kaldırıldı) çocuk tepki verir: yanınca sevinir, sönünce şaşırır.
        string evLambaOda; int evLambaSayi = -1;
        static int EvLambaSay(EvOda o)
        {
            int n = 0;
            if (EvSaatFaz != 0) foreach (var y in Ev.Esyalar(o.Oda)) { if (!y.konuldu) continue; var e = o.Esya(y.e); if (e != null && e.isik) n++; }
            return n;
        }
        void EvLambaTepki(EvOda o)
        {
            int n = EvLambaSay(o);
            bool ayni = evLambaOda == o.Oda.kimlik; int once = evLambaSayi;
            evLambaOda = o.Oda.kimlik; evLambaSayi = n;
            if (!ayni || once < 0 || n == once || evCocuk == null || evCocuk.parent != o.transform) return;
            if (n > once) EvCocukTepki(Animator.StringToHash("Sevinc"), 1.4f); // yeni lamba: bak-zıpla zaten Konuldu'dan gelir
            else
            {   // lamba söndü: odanın ortasına dönüp şaşırır
                var orta = o.transform.TransformPoint(new Vector3(o.Oda.SekilSiniri.center.x * EvOda.H, 0f, o.Oda.SekilSiniri.center.y * EvOda.H));
                var yon = orta - evCocuk.position; yon.y = 0f;
                if (yon.sqrMagnitude > 0.01f && duzen != null && !duzen.Oturum) Tween.Rotation(evCocuk, Quaternion.LookRotation(yon), 0.3f, Ease.OutCubic, useUnscaledTime: true);
                EvCocukTepki(Animator.StringToHash("Saskin"), 1.3f);
            }
        }

        /// Çocuk odadaki boş bir yere (eşyalara girmeden) oturur.
        void EvCocukYerlestir(EvOda oda)
        {
            if (evCocuk == null || oda == null || !oda.AcikOda) return;
            Tween.StopAll(evCocuk); EvCocukKatman(0f); // yürüyüş sürüyorsa eski odanın koordinatlarıyla sürmesin
            if (evLambaOda != oda.Oda.kimlik) { evLambaOda = oda.Oda.kimlik; evLambaSayi = EvLambaSay(oda); }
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
            Tween.StopAll(evCocuk); var cp = evCocuk.localPosition; cp.y = 0f; evCocuk.localPosition = cp; // üst üste zıplama birbirini kesmesin
            var yon = dunya - evCocuk.position; yon.y = 0f;
            if (yon.sqrMagnitude > 0.01f) Tween.Rotation(evCocuk, Quaternion.LookRotation(yon), 0.35f, Ease.OutCubic, useUnscaledTime: true);
            Tween.LocalPositionY(evCocuk, 0f, 0.18f, 0.22f, Ease.OutQuad, cycles: 2, cycleMode: CycleMode.Yoyo, startDelay: 0.3f, useUnscaledTime: true);
        }

        // ===================================================== keçe pano (arka plan) =====================================================
        /// Menülerin krem puantiyeli panosu kameranın arkasında tam ekran düzlem olarak çizilir (doku menü arka planından alınır,
        /// kopyalanmaz; tek malzeme Evim kapanınca yok edilir). Tekrar ölçüsü menüdekiyle aynı (≈284 birim).
        void EvPanoKur()
        {
            if (evGok != null) return;
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "EvPano";
            evGokMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { name = "EvPano" };
            Texture doku = null;
            if (menuArkaPlan != null) foreach (var im in menuArkaPlan.GetComponentsInChildren<Image>(true)) if (im.sprite != null && im.type == Image.Type.Tiled) { doku = im.sprite.texture; break; }
            if (doku != null) evGokMat.SetTexture("_BaseMap", doku);
            float en = 1080f / 284f, boy = en * Screen.height / Mathf.Max(1f, Screen.width);
            evGokMat.SetTextureScale("_BaseMap", new Vector2(en, boy));
            var mr = q.GetComponent<MeshRenderer>(); mr.sharedMaterial = evGokMat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            evGok = q.transform;
        }

        // ===================================================== gün saati =====================================================
        /// 0 gündüz (06–17), 1 akşam (17–20), 2 gece (20–06); cihaz saati.
        static int EvSaatFaz { get { if (EvSaatTest >= 0) return EvSaatTest; int h = System.DateTime.Now.Hour; return h >= 6 && h < 17 ? 0 : h >= 17 && h < 20 ? 1 : 2; } }

        /// Güneş ışığı, ortam rengi ve pano tonu saate göre; akşam/gecede ışıklı eşyalar sıcak parıltı verir.
        void EvAtmosfer()
        {
            int f = EvSaatFaz;
            if (evGunes == null) { evGunes = RenderSettings.sun; if (evGunes == null) foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type == LightType.Directional) { evGunes = l; break; } }
            if (!evIsikSaklandi)
            {
                if (yonetici != null) yonetici.IsiklariAc(); // O7: gece bölümü/karartan kaza ışığı kısık bıraktıysa "asıl" ışık o sanılmasın
                evIsikSaklandi = true; evAmbient = RenderSettings.ambientSkyColor; evAmbientEkvator = RenderSettings.ambientEquatorColor; evAmbientYer = RenderSettings.ambientGroundColor;
                if (evGunes != null) { evGunesRenk = evGunes.color; evGunesGuc = evGunes.intensity; }
            }
            Color gunesRenk; float guc; Color amb, pano;
            switch (f)
            {
                case 1: gunesRenk = new Color(1f, 0.80f, 0.62f); guc = 1.0f; amb = new Color(0.86f, 0.76f, 0.74f); pano = new Color(1f, 0.88f, 0.80f); break;
                case 2: gunesRenk = new Color(0.78f, 0.80f, 1f); guc = 0.75f; amb = new Color(0.60f, 0.60f, 0.74f); pano = new Color(0.62f, 0.62f, 0.78f); break;
                default: gunesRenk = evGunes != null ? evGunesRenk : Color.white; guc = evGunesGuc > 0f ? evGunesGuc : 1.2f; amb = evAmbient; pano = new Color(1f, 0.97f, 0.92f); break;
            }
            if (evGunes != null) { evGunes.color = gunesRenk; evGunes.intensity = guc; }
            if (f != 0) { RenderSettings.ambientSkyColor = amb; RenderSettings.ambientEquatorColor = amb * 0.9f; RenderSettings.ambientGroundColor = amb * 0.7f; }
            else { RenderSettings.ambientSkyColor = evAmbient; RenderSettings.ambientEquatorColor = evAmbientEkvator; RenderSettings.ambientGroundColor = evAmbientYer; }
            if (evGokMat != null) evGokMat.SetColor("_BaseColor", pano);
            if (evKam != null) evKam.backgroundColor = new Color(0.925f, 0.878f, 0.8f) * pano;
            foreach (var o in evOdalari) o.Isiklar(f != 0, evKam != null ? evKam.transform.rotation : Quaternion.identity);
        }

        /// Yazının tek satırdaki genişliği (nesne henüz etkin/çizilmemiş olsa da çalışır; uzunluğu çağıran kıstırır).
        static float MetinEn(TMP_Text t)
        {
            if (t == null || string.IsNullOrEmpty(t.text)) return 0f;
            float x = t.GetPreferredValues(t.text, 100000f, 100000f).x;
            return float.IsNaN(x) || x < 0f || x > 100000f ? 0f : x;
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
