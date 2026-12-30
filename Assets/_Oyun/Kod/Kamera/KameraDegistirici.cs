using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// İkinci ev kamerası (2026-12-15, kullanıcı kararı: Seviye 19 ve 23): bölümde iki kamera varsa sağ üstte, kamera adının altında
    /// "KAM 2" düğmesi çıkar. Dokununca görüntü parazitle kesilir, kamera öbür tavan köşesine geçer ve adı değişir; tekrar dokununca
    /// ilk kameraya döner. Çocuk görünmeyen kameradaysa kadraj dışı oku (EvKamerasi) yönü gösterir. Düğme yalnız bölüm etkinken
    /// görünür (ana ekrandaki canlı pencerede, sonuç ekranında yok). Bölüm kökünün çocuğudur, bölümle birlikte silinir.
    /// </summary>
    public class KameraDegistirici : MonoBehaviour
    {
        BolumYoneticisi yon; BolumVerisi veri;
        readonly Vector3[] yer = new Vector3[2]; readonly string[] ad = new string[2];
        int etkin; RectTransform dugme; TMPro.TMP_Text yazi;
        readonly EvKamerasi.Bakis[] bakis = new EvKamerasi.Bakis[2]; readonly bool[] bakisVar = new bool[2];
        // dürtü (Dünya 2, M2-3, 2026-12-19): sıradaki ipucu adımı öbür kameranın bölgesindeyse düğme sarı halka ve okla nabız atar
        RectTransform halka; Sequence durtu; float sonDurtuBakis; bool durtuyor;
        GameObject arayaGiren;

        public void Kur(BolumYoneticisi y, BolumVerisi v, Transform kok)
        {
            transform.SetParent(kok, false);
            yon = y; veri = v;
            Etkin = this;
            yer[0] = v.kameraYeri; yer[1] = v.kamera2Yeri;
            ad[0] = y.evKamerasi.kameraAdi;
            ad[1] = v.kamera2Adi != null && !string.IsNullOrEmpty(v.kamera2Adi.turkce) ? v.kamera2Adi.ToString() : ad[0];
            // açık hava odasının (veranda, plaj avlu) yan manzara resmi iki kameranın arasındaysa yan odanın kamerasını kapatır:
            // KAM 2'deyken gizlenir, KAM 1'e dönünce geri gelir (2026-12-19)
            arayaGiren = ManzaraArada(kok, v)?.gameObject;
            // iki oda (A3b): her kameranın gösterdiği oda (odağına göre); farklıysa eşya KAM düğmesine sürüklenince öbür odaya geçer
            oda[0] = y.KameraOdasi(v.kameraYeri, v.kameraOdak); oda[1] = y.KameraOdasi(v.kamera2Yeri, v.kamera2Odak);
        }

        /// Açık hava odasının yan manzara resmi KAM 2'yi kapatıyor mu: iki kameranın arasında ya da KAM 2 ile odağının arasında
        /// (veranda KAM 2'si x 4,7'de, manzara x 5'te, yan oda x 6'da: 2026-12-21 dış inceleme, 100/120 KAM 2 duvar görüyordu).
        public static Transform ManzaraArada(Transform kok, BolumVerisi v)
        {
            if (v == null || v.kamera2Yeri == Vector3.zero) return null;
            var k1 = v.kameraYeri; var k2 = v.kamera2Yeri; var od = v.kamera2Odak;
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "Manzara_Sag") continue;
                float x = t.position.x;
                if ((x - k1.x) * (x - k2.x) < 0f || (od != Vector3.zero && (x - k2.x) * (x - od.x) < 0f)) return t;
            }
            return null;
        }

        IEnumerator Start()
        {
            var w = new WaitForSecondsRealtime(0.25f);
            float onceki = Time.unscaledTime;
            while (true)
            {
                float dt = Mathf.Min(Time.unscaledTime - onceki, 0.5f); onceki = Time.unscaledTime;
                if (uzakGeri >= 0) UzakBak(dt);
                if (sonucTakip) { if (yon == null || yon.Aktif) sonucTakip = false; else if (Time.timeScale > 0f) SonucBak(); }
                bool goster = yon != null && yon.Aktif && Time.timeScale > 0f;
                if (goster && dugme == null) DugmeKur();
                if (dugme != null && dugme.gameObject.activeSelf != goster) dugme.gameObject.SetActive(goster);
                if (!goster && ogretiyor) OgretimKapat();
                if (dugme != null && goster) dugme.anchoredPosition = SolAltYer(dugme.sizeDelta); // kadraj girişte kayarak gelir: yer izlenir
                if (dugme != null && goster && Time.unscaledTime - sonDurtuBakis > 1f) { sonDurtuBakis = Time.unscaledTime; DurtuBak(); }
                yield return w;
            }
        }

        void OnDestroy() { if (ogretiyor) OgretimKapat(); vurguTw.Stop(); durtu.Stop(); if (dugme != null) Destroy(dugme.gameObject); if (Etkin == this) Etkin = null; }

        /// Bölümdeki kamera değiştirici (yoksa null).
        public static KameraDegistirici Etkin { get; private set; }

        // ---------------- iki oda (A3b, 2026-12-22, kullanıcı kararı) ----------------
        // Eşya tutulurken parmak KAM düğmesinin üstüne gelir ve ~0,35 sn kalırsa kamera öbür odaya geçer, eşya parmakta öbür odaya
        // gelir (sürükleme kutusu o odanınkine devredilir). Düğmede vurgu (büyür, sarı halka), geçişte parazit, tık + titreşim ve eşyada
        // küçük pof. Parmak düğmeden çıkmadan ikinci geçiş olmaz. Çocuk öbür odadayken sonuç anında (başarı/kaza) kamera kendiliğinden
        // onun odasına geçer; uzaktan etki (öbür odadaki çocuk yeni plana geçti) kısa süre gösterilir, sonra oyuncunun kamerasına dönülür.
        readonly int[] oda = new int[2];
        /// İki kamera ayrı odaları mı gösteriyor.
        public bool OdalarFarkli => oda[0] != oda[1];
        /// Etkin kameranın gösterdiği oda.
        public int EtkinOda => oda[etkin];
        public bool OdayaTasiyabilir(int o) => OdalarFarkli && (oda[0] == o || oda[1] == o);

        const float UstundeBekle = 0.35f, DugmePayi = 36f;
        Camera dugmeKam; bool dugmeKamVar;
        SurukleEsya ustundeki; float ustundeBas; bool cikmaBekle, vurgulu; Tween vurguTw;

        /// Parmak (eşya tutarken) taşıma düğmesinin üstünde mi (yalnız iki ayrı oda varken).
        public bool TasimaDugmesinde(Vector2 ekran) => OdalarFarkli && DugmeUstunde(ekran);

        bool DugmeUstunde(Vector2 ekran)
        {
            if (dugme == null || !dugme.gameObject.activeInHierarchy) return false;
            if (!dugmeKamVar) { var cv = dugme.GetComponentInParent<Canvas>().rootCanvas; dugmeKam = cv.renderMode == RenderMode.ScreenSpaceOverlay ? null : cv.worldCamera; dugmeKamVar = true; }
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(dugme, ekran, dugmeKam, out var l)) return false;
            var r = dugme.rect; float p = DugmePayi;
            return l.x >= r.xMin - p && l.x <= r.xMax + p && l.y >= r.yMin - p && l.y <= r.yMax + p;
        }

        /// Dokunma her karede (eşya tutulurken) çağırır: parmak düğmede bekleyince eşya öbür odaya taşınır.
        public void SurukleUstunde(SurukleEsya e, Vector2 ekran)
        {
            bool ust = e != null && OdalarFarkli && yon != null && yon.Aktif && DugmeUstunde(ekran);
            if (!ust) { cikmaBekle = false; Vurgula(false); ustundeki = null; return; }
            if (cikmaBekle) return;
            if (ustundeki != e) { ustundeki = e; ustundeBas = Time.unscaledTime; Vurgula(true); return; }
            if (Time.unscaledTime - ustundeBas < UstundeBekle) return;
            cikmaBekle = true; Vurgula(false);
            Tasi(e, ekran);
        }

        /// Parmak kalktı (eşya bırakıldı).
        public void SurukleBitti() { ustundeki = null; cikmaBekle = false; Vurgula(false); }

        void Vurgula(bool ac)
        {
            if (ac == vurgulu || dugme == null) return;
            vurgulu = ac;
            vurguTw.Stop();
            vurguTw = Tween.Scale(dugme, ac ? 1.16f : 1f, ac ? 0.18f : 0.15f, ac ? Ease.OutBack : Ease.OutQuad, useUnscaledTime: true);
            HalkaKur();
            halka.gameObject.SetActive(ac || durtuyor);
            if (ac) { Ses.Cal(Ses.Tur.Tik, 0.6f, 1.5f); Titresim.Cal(Titresim.Tur.Secim); }
        }

        /// Eşyayı parmakta öbür kameranın odasına taşır (kamera geçer; eşya o odanın sürükleme kutusuna devredilir).
        void Tasi(SurukleEsya e, Vector2 ekran)
        {
            int eski = oda[etkin];
            GecIc(true);
            KameraEsle();
            if (oda[etkin] != eski) e.OdayaGec(yon.OdaKutusu(oda[etkin]), ekran);
            Ses.Cal(Ses.Tur.Sur, 0.7f, 0.9f); Titresim.Cal(Titresim.Tur.Orta, 0.7f);
            OgretimBitti();
        }

        /// Asıl kamera (Cinemachine beyni) sanal kameranın yeni yerine bir sonraki karede gelir; parmak ışını bu karede yeni odadan
        /// atılsın diye hemen eşlenir (beyin aynı pozu yeniden yazar).
        void KameraEsle()
        {
            var c = Camera.main; var ek = yon.evKamerasi.transform;
            if (c != null && c.transform != ek) c.transform.SetPositionAndRotation(ek.position, ek.rotation);
        }

        /// Test (SeviyeTest): eşyayı verilen odaya taşır (kamera o odaya geçer).
        public void TestTasi(SurukleEsya e, int o)
        {
            if (!OdayaTasiyabilir(o)) return;
            if (oda[etkin] != o) GecIc(true);
            KameraEsle();
            var k = yon.OdaKutusu(o);
            e.OdayaGec(k, null);
        }

        /// Sonuç anı (başarı/kaza; EvKamerasi.SonucOdak): çocuk görünmeyen odadaysa kamera onun odasına geçer. Sonuç süresince
        /// (bölüm yeniden etkin olana dek) 0,25 sn'de bir yoklanır: kaza yürüyüşünde çocuk öbür odaya geçerse kamera da geçer, kazanın
        /// doruk anı (KazaAni) çocuğun odasında görünür (B2, 2026-12-22). Çocuk geçitteyken (görünmez) kesilmez; odaya çıkınca geçilir.
        public void CocugaGec()
        {
            if (!OdalarFarkli || yon == null || yon.cocuk == null) return;
            uzakGeri = -1; // sonuç anı: uzaktan etkinin geri dönüşü iptal
            sonucTakip = true;
            SonucBak();
        }

        /// Otomatik odak için açı seçimi (TestFlight 1.0.0 (32) bulgusu, 2026-12-27, Seviye 23: KAM 2'deyken anne geldi, kamera ona
        /// döndü ama arada bölme duvarı vardı). İki kamera aynı odadaysa ve odak şimdiki kameradan boy boyu bir engelin (duvar, bölme,
        /// dolap) ardında kalıyor, öbür kameradan açık görünüyorsa kamera öbür köşeye geçer (parazitle, kendiliğinden). Kalan alçak
        /// engeller (masa, sandalye) Saydamlastirici ile saydamlaşır. İki oda (A3b) bölümünde çocuğun odası önceliklidir (CocugaGec).
        /// Yalnız odak anında birkaç ışın; her kare sorgu yok.
        public void OdagaGoreSec(Vector3 p)
        {
            if (OdalarFarkli || yon == null || yon.evKamerasi == null) return;
            if (Engel(yer[etkin], p) > 0 && Engel(yer[1 - etkin], p) == 0) { uzakGeri = -1; GecIc(false); }
        }

        static readonly RaycastHit[] engelTampon = new RaycastHit[12];
        /// Kameradan noktaya boy boyu (>1,2 m) görünür engel sayısı (Ignore Raycast katmanı: çocuk, süs, görünmez sınır sayılmaz).
        static int Engel(Vector3 k, Vector3 p)
        {
            var d = p - k; float m = d.magnitude - 0.3f; if (m <= 0f) return 0;
            int n = Physics.RaycastNonAlloc(k, d.normalized, engelTampon, m, ~(1 << 2), QueryTriggerInteraction.Ignore), say = 0;
            for (int i = 0; i < n; i++) { var c = engelTampon[i].collider; if (c.bounds.size.y > 1.2f && c.GetComponent<Renderer>() != null) say++; }
            return say;
        }

        bool sonucTakip;
        void SonucBak()
        {
            if (!OdalarFarkli || yon == null || yon.cocuk == null || yon.CocukGecitte) return;
            if (oda[etkin] != yon.OdaNo(yon.cocuk.transform.position)) GecIc(false);
        }

        // uzaktan etkinin geri dönüşü (B6, 2026-12-22): süre yalnız oyun akarken işler (mola/timeScale 0, keçe pencere ya da yakın bakış
        // açıkken durur); parmak dünyada basılıyken (kamera çevirme, basılı ama sürüklenmemiş eşya) dönülmez, bırakınca dönülür
        int uzakGeri = -1, uzakIsaret; float uzakKalan;
        /// Uzaktan etki (oyuncu öbür odada iş yaptı, çocuk yeni plana geçti): çocuğun odası kısa süre gösterilir, sonra oyuncunun
        /// kamerasına dönülür. Oyuncu bu arada düğmeye basarsa ya da eşya tutuyorsa geri dönülmez.
        /// Uzaktan gösterimi geçici olarak engelleyen bölüm mekaniği (2026-12-27, Seviye 45): oyuncunun odasında bir an oynarken
        /// (yem dökülür, kuşlar gelir) kamera çocuğa kaçmasın; mekanik bitince çocuğun tepkisi sonraki adımda gösterilir.
        public static System.Func<bool> UzakEngel;

        public void CocuguKisaGoster(float sure = 2.4f)
        {
            if (!OdalarFarkli || yon == null || yon.cocuk == null) return;
            if (UzakEngel != null && UzakEngel()) return;
            if (oda[etkin] == yon.OdaNo(yon.cocuk.transform.position)) return;
            if (ustundeki != null || (yon.evKamerasi != null && yon.evKamerasi.esyaTutuluyor)) return; // eşya elde: kamera kaçmaz
            int geri = etkin;
            GecIc(false);
            uzakIsaret = ++gecisSayaci; uzakGeri = geri; uzakKalan = sure;
        }
        int gecisSayaci;

        /// Start döngüsünden (0,25 sn'de bir): uzaktan etki gösteriminin geri dönüşünü sayar ve uygun anda yapar.
        void UzakBak(float dt)
        {
            if (gecisSayaci != uzakIsaret || etkin == uzakGeri || yon == null || !yon.Aktif) { uzakGeri = -1; return; }
            if (Time.timeScale <= 0f || KecePopUp.Acik || YakinBakis.Acik) return; // mola / pencere: bekleme durur
            if (uzakKalan > 0f) { uzakKalan -= dt; return; }
            if (ustundeki != null || (yon.evKamerasi != null && yon.evKamerasi.esyaTutuluyor)) { uzakGeri = -1; return; } // eşya elde: kalınır
            var p = Pointer.current; if (p != null && p.press.isPressed) return; // parmak basılı: bırakınca dönülür
            uzakGeri = -1;
            GecIc(false);
        }

        // ---- ilk karşılaşma öğreticisi: sıradaki adımın eşyası bu odada, yeri öbür odadaysa el eşyadan KAM düğmesine sürükler
        const string OgretimAnahtari = "ogret.kamTasi";
        SurukleOgretici ogretici; bool ogretiyor;
        void OgretimBak()
        {
            if (!OdalarFarkli || PlayerPrefs.GetInt(OgretimAnahtari, 0) == 1) { if (ogretiyor) OgretimKapat(); return; }
            var e = yon.OdalarArasiAdim(out int hedefOda);
            bool goster = e != null && !e.Tutuluyor && yon.EsyaOdasi(e) == oda[etkin] && hedefOda != oda[etkin] && dugme != null;
            if (goster == ogretiyor) return;
            if (!goster) { OgretimKapat(); return; }
            if (ogretici == null) { var oa = FindFirstObjectByType<OyunAkisi>(); ogretici = oa != null ? oa.surukleOgretici : null; }
            if (ogretici == null || ogretici.Acik) return;
            ogretiyor = true;
            ogretici.GosterArayuz(e.transform, e.boy * 0.5f, dugme, Dil.T("ogretim.kamTasi", "Eşyayı KAM düğmesine sürükle: öbür odaya geçer"));
        }
        void OgretimKapat() { ogretiyor = false; if (ogretici != null) ogretici.Gizle(); }
        void OgretimBitti() { PlayerPrefs.SetInt(OgretimAnahtari, 1); if (ogretiyor) OgretimKapat(); }

        /// Sıradaki adımın eşyası öbür kameraya daha yakınsa (o kameranın bölgesinde) düğme dürter; bu kameradaysa durur.
        void DurtuBak()
        {
            OgretimBak();
            var h = yon.SiradakiAdimHedefi();
            bool ob = h.HasValue && (OdalarFarkli ? yon.OdaNo(h.Value) != oda[etkin]
                : (h.Value - yer[1 - etkin]).sqrMagnitude < (h.Value - yer[etkin]).sqrMagnitude);
            if (ob == durtuyor) return;
            durtuyor = ob;
            HalkaKur();
            durtu.Stop();
            halka.gameObject.SetActive(ob || vurgulu);
            if (ob)
            {
                durtu = Sequence.Create(cycles: -1, useUnscaledTime: true)
                    .Chain(Tween.Scale(halka, Vector3.one * 0.95f, Vector3.one * 1.1f, 0.45f, Ease.OutQuad, useUnscaledTime: true))
                    .Chain(Tween.Scale(halka, Vector3.one * 0.95f, 0.45f, Ease.InQuad, useUnscaledTime: true))
                    .ChainDelay(0.6f);
                Mekanik.Durt(dugme, 0.12f, 0.4f, 5);
                Ses.Cal(Ses.Tur.Tik, 0.4f, 1.4f);
            }
        }

        void HalkaKur()
        {
            if (halka == null)
            {
                halka = Mekanik.Kece("Durtu", dugme, dugme.sizeDelta + new Vector2(32, 32), new Color(1f, 0.82f, 0.25f, 0.9f), 58, false, false);
                halka.SetAsFirstSibling(); halka.anchoredPosition = Vector2.zero;
                var ok = Mekanik.Yazi("Ok", halka, new Vector2(60, 60), new Vector2(dugme.sizeDelta.x * 0.5f + 40f, 0), 48, new Color(1f, 0.82f, 0.25f), "<");
                ok.raycastTarget = false;
                foreach (var g in halka.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
                halka.gameObject.SetActive(false);
            }
        }

        void DugmeKur()
        {
            // mobil test 3 (S19): 230x84 telefonda küçüktü; parmak için en az 120 px, yazı en az 28
            // kullanıcı 2026-12-30: daha küçük görünüş (92 px), dokunma alanı görünmez payla 120 px
            dugme = Mekanik.Kece("KameraDugmesi", Mekanik.Katman, new Vector2(230, Mekanik.AltDugmeBoy), new Color(0.20f, 0.16f, 0.14f, 0.85f), 46);
            // sol alt, ipucu düğmesiyle aynı sırada, kadrajın köşe çizgilerinin altında (telefon testi 2026-12-16: hiçbir şeyin üstüne binmez)
            dugme.anchoredPosition = SolAltYer(dugme.sizeDelta);
            var k = dugme.GetComponent<Kece>(); if (k.Govde != null) k.Govde.raycastTarget = true;
            Mekanik.DokunmaPayi(dugme);
            var nokta = Mekanik.Kece("Nokta", dugme, new Vector2(22, 22), new Color(0.95f, 0.30f, 0.25f), 11, false, false);
            nokta.anchoredPosition = new Vector2(-80, 0);
            yazi = Mekanik.Yazi("Yazi", dugme, new Vector2(150, 70), new Vector2(18, 0), Mekanik.AltDugmeYazi, Color.white, "");
            yazi.enableAutoSizing = true; yazi.fontSizeMin = 24; yazi.fontSizeMax = Mekanik.AltDugmeYazi;
            dugme.gameObject.AddComponent<Button>().onClick.AddListener(Gec);
            Yaz();
            dugme.localScale = Vector3.zero; Tween.Scale(dugme, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            // ilk kez: "öbür kamerayı da dene" diye iki kez hafifçe nabız atar
            // (vuruş beliriş bittikten sonra; dürtü yoklaması da ilk 1,5 sn bekler: büyürken vuruş düğmeyi 0 ölçekte bırakıyordu)
            Tween.Delay(dugme, 1.2f, d => Mekanik.Durt(d, 0.15f, 0.5f, 4), useUnscaledTime: true);
            sonDurtuBakis = Time.unscaledTime + 0.5f;
        }

        /// Sol alttaki düğmenin yeri (Katman yerel, orta çapa): sol kenarı kadrajın sol alt köşe çizgisiyle hizalı, hemen o çizginin
        /// ALTINDA (çizgiye binmez; ipucu düğmesiyle aynı sıra). Köşe çizgileri döndürülmüş olduğundan dört köşenin en küçüğü alınır.
        static RectTransform solAltKose; static float sonTarama = -10f;
        /// Kadrajın alt köşe çizgilerinin üst ucu (Katman yerel y); kadraj yoksa null. Alttaki bantlar bunun üstüne konur.
        public static float? AltKoseUst()
        {
            SolAltBul(); if (solAltKose == null) return null;
            var k = new Vector3[4]; solAltKose.GetWorldCorners(k);
            var M = Vector3.Max(Vector3.Max(k[0], k[1]), Vector3.Max(k[2], k[3]));
            return Mekanik.Yerel(new Vector2(M.x, M.y)).y;
        }

        static void SolAltBul()
        {
            if (solAltKose != null && solAltKose.gameObject.activeInHierarchy) return;
            // bulunamadıysa tüm RectTransform taraması en çok 0,25 sn de bir (2026-12-16 optimizasyon: kadrajsız ekranlarda her çağrıda tarıyordu)
            if (Time.unscaledTime < sonTarama + 0.25f) return;
            sonTarama = Time.unscaledTime;
            solAltKose = null; var k = new Vector3[4];
            foreach (var t in Object.FindObjectsByType<RectTransform>(FindObjectsSortMode.None))
            {
                if (t.name != "Kose" || !t.gameObject.activeInHierarchy) continue;
                t.GetWorldCorners(k); var m = Vector3.Min(Vector3.Min(k[0], k[1]), Vector3.Min(k[2], k[3]));
                if (m.x < Screen.width * 0.5f && m.y < Screen.height * 0.5f) { solAltKose = t; break; }
            }
        }

        public static Vector2 SolAltYer(Vector2 boy)
        {
            var kr = Mekanik.Katman.rect; float o = Mekanik.Katman.localScale.x;
            var yer = new Vector2(-kr.width * 0.5f + 36f + boy.x * 0.5f, -kr.height * 0.5f + 150f + boy.y * 0.5f);
            var k = new Vector3[4];
            SolAltBul();
            if (solAltKose == null) return yer;
            solAltKose.GetWorldCorners(k); // ekran üstü tuval: ekran pikseli
            var en = Vector3.Min(Vector3.Min(k[0], k[1]), Vector3.Min(k[2], k[3]));
            var sol = Mekanik.Yerel(new Vector2(en.x, en.y));
            yer.x = sol.x + boy.x * 0.5f;
            yer.y = Mathf.Max(sol.y - 14f - boy.y * 0.5f, -kr.height * 0.5f + 12f + boy.y * 0.5f);
            return yer;
        }

        /// KAM düğmesinin SAĞINA konan ikinci alt düğmenin yeri (S80, 2026-12-30: KAYDI İZLE ile KAM aynı yere çıkıp üst üste
        /// biniyordu). Arada dürtü okuna ("<", düğmenin 10–70 px sağı) yer kalır. KAM yoksa/gizliyse düz sol alt.
        public static Vector2 KamSaginaYer(Vector2 boy)
        {
            var yer = SolAltYer(boy);
            var kd = Etkin;
            if (kd != null && kd.dugme != null && kd.dugme.gameObject.activeSelf) yer.x += kd.dugme.sizeDelta.x + 72f;
            return yer;
        }

        /// Düğmede gidilecek kameranın numarası yazar.
        void Yaz() { if (yazi != null) yazi.text = Dil.F("kam.gec", "KAM {0}", etkin == 0 ? 2 : 1); }

        public void Gec()
        {
            if (yon == null || !yon.Aktif || yon.evKamerasi == null) return;
            gecisSayaci++; uzakGeri = -1; // oyuncu seçti: kısa gösterimden geri dönülmez
            GecIc(true);
        }

        /// Kamerayı öbürüne geçirir. oyuncu: oyuncunun isteği (düğme, eşya taşıma); değilse kendiliğinden (sonuç, uzaktan etki).
        void GecIc(bool oyuncu)
        {
            if (yon == null || yon.evKamerasi == null) return;
            var ek = yon.evKamerasi;
            ek.BaslangicTakipKapat(); // oyuncu kamera seçti: bölüm başı takibi yeni kamerayı çocuğa çevirmesin (mobil test 3, S23)
            bakis[etkin] = ek.BakisAl(); bakisVar[etkin] = true; // ayrılınan kameranın son bakışı
            etkin = 1 - etkin;
            if (yon.kameraFiltresi != null) { yon.kameraFiltresi.Parazit(0.3f); yon.kameraFiltresi.AdAyarla(ad[etkin]); }
            ek.kameraAdi = ad[etkin];
            ek.transform.position = yer[etkin];
            if (arayaGiren != null) arayaGiren.SetActive(etkin == 0);
            var c = yon.cocuk != null ? yon.cocuk.transform.position + Vector3.up * 0.6f : yer[etkin] + Vector3.forward;
            if (bakisVar[etkin]) ek.BakisYukle(bakis[etkin]); // daha önce bakıldıysa kaldığı yerden
            else if (etkin == 1) ek.Odakla(veri.kamera2Odak != Vector3.zero ? veri.kamera2Odak : c);
            else if (veri.kameraOdak != Vector3.zero) ek.Odakla(c, veri.kameraOdak);
            else ek.Odakla(c);
            Ses.Cal(Ses.Tur.Tik, oyuncu ? 0.8f : 0.5f); if (oyuncu) Titresim.Cal(Titresim.Tur.Secim);
            if (dugme != null) Mekanik.Durt(dugme, 0.12f, 0.25f, 6);
            Yaz();
            durtuyor = false; sonDurtuBakis = 0f; durtu.Stop(); if (halka != null) halka.gameObject.SetActive(vurgulu);
        }
    }
}
