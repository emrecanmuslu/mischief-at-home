using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// <summary>
    /// Bir bölümü oynatır: odayı ve eşyaları ortak prefablardan kurar, çocuğu durumdan duruma geçirir,
    /// oyuncunun hamlelerini (Olaylar) bölüm verisindeki geçişlerle eşler; başarıyı ya da komik kazayı bildirir.
    /// İpucu (tek basış): eşya ve gideceği yer parlar, eşyadan yere noktalı yol gösterilir; çok adımlı seviyede sıradaki adım.
    /// Ağır çekim (son an, 20 sn): çocuk hedefe yaklaşınca yumuşakça yavaşlar, kalan yolu 20 sn'de alır; yetişirse kaza, sonuç doğuran hamle gelince çözülür.
    /// Yanlış yer: ağır çekimdeyken ya da 'hemen' geçişte kaza hemen olur; çocuk yürürken çocuk varınca olur (düzeltilebilir).
    /// </summary>
    public class BolumYoneticisi : MonoBehaviour
    {
        public Transform bolumKok;
        [Tooltip("Çocuğun yol haritası (bölüm kurulunca yeniden çıkarılır)")]
        public NavMeshSurface yolHaritasi;
        public Cocuk cocuk;
        [Tooltip("Kazada çocuğun koşma hızı (metre/sn)")]
        public float kazaHizi = 2.4f;
        public Color tozRengi = new(0.93f, 0.88f, 0.80f);
        [Header("Kamera ve ışık")]
        public EvKamerasi evKamerasi;
        public KameraFiltresi kameraFiltresi;
        public Light gunes;
        [Tooltip("Ağır çekim görüntüsü (renk solar, kenar kararır)")]
        public Volume agirCekimEfekti;

        /// Bölüm bitti; parametre yıldız (1-3).
        public event Action<int> Basarildi;
        /// Süre kazayla bitmek üzere (ağır çekim ya da anne sayacı): "+10 sn" teklifi (2026-12-16, öneriler kararı). Dinleyen
        /// karar(true) derse süre uzar; dinleyen yoksa ya da karar(false) ise kaza olur. Her denemede bir kez sorulur.
        public event Action<Action<bool>> EkSureTeklifi;
        public const float EkSure = 10f;
        bool ekSureSoruldu, ekSureBekliyor;
        public event Action<Kaza> KazaOldu;
        /// Zincirde yeni duruma geçildi ve çocuğun yeni planı yazıyla söylenecek (OyunAkisi bildirim balonunda gösterir).
        public event Action<string, Sprite> PlanDegisti;

        public BolumVerisi Veri { get; private set; }
        /// Bu denemede kazandıran yolun kendi bitiş yazısı (Gecis.bitis); yoksa null → bölümün bitisYazisi.
        public Metin BasariYazisi { get; private set; }
        public bool Oynaniyor => aktif;
        /// Bu bölümde yapılan kaza sayısı (akış yeni bölümde sıfırlar).
        [NonSerialized] public int kazaSayisi;
        /// Bu denemede kırılan (çözümle ilgisiz) eşya sayısı: "Temiz ev" yıldızını götürür, bölümü bitirmez.
        public int HasarSayisi { get; private set; }
        /// Yarı doğru çözümün bedeli (şalteri indirip evi karartmak): Temiz ev yıldızı gider.
        public bool Bedel { get; private set; }
        /// Bedelin harcanan eşyası (kimlik; karartmada boş) ve simgesi: bitiş panosunda "X harcandı" satırı ve sönük yıldızda rozet (2026-12-15).
        public string BedelEsya { get; private set; }
        public bool Karanlik { get; private set; }
        public Sprite BedelSimge { get; private set; }
        /// Sürükleme öğreticisi (Seviye 1, 2026-12-15): oyuncu ilk kez bir eşyayı tutana dek çocuk ağır çekim mesafesinde bekler, sayaç başlamaz.
        public bool OgretimBekliyor { get; private set; }
        public event Action OgretimBitti;
        bool ogretimDurdu, bekleyenBekler;
        /// Yanlış yere konan eşyanın kazası: hemen olmaz, çocuk varınca / sayaç bitince olur (2026-12-13).
        string bekleyenKaza, bekleyenEsya;

        Durum durum; bool aktif, ipucuKullanildi, gizli, erkenOldu; int ipucuKademe, ipucuAdim = -1;
        /// Dünya hafızası (2026-12-13): her eşyanın son konduğu yer ve her dokunulan nesnenin son durumu.
        /// Önceden yapılmış hamle sonraki durumda da sayılır; durum geçişindeki kısa boşlukta gelen hamle de kaybolmaz.
        readonly Dictionary<string, string> sonYer = new(), sonDurum = new();
        readonly List<SurukleEsya> esyalar = new();
        readonly List<Etkilesimli> vurgulu = new();
        readonly Transform[] yolNoktalari = new Transform[8];
        Tween yolTw; Vector3 yolA, yolB;
        float gunesGucu; Color ortamUst, ortamOrta, ortamAlt; bool isikKayitli;

        public static BolumYoneticisi Etkin { get; private set; }
        void Awake() { Etkin = this; IsigiKaydet(); SurukleEsya.Birakildi += EsyaBirakildi; }
        void OnDestroy() { Olaylar.Oldu -= OlayGeldi; SurukleEsya.Birakildi -= EsyaBirakildi; yolVerisi.Remove(); }

        void IsigiKaydet()
        {
            if (isikKayitli) return;
            isikKayitli = true;
            gunesGucu = gunes != null ? gunes.intensity : 1f;
            ortamUst = RenderSettings.ambientSkyColor; ortamOrta = RenderSettings.ambientEquatorColor; ortamAlt = RenderSettings.ambientGroundColor;
        }

        /// Ev kararır (sigorta attı ya da şalter indi): güneş ve ortam ışığı kısılır; bölüm yeniden kurulunca açılır.
        void Karart()
        {
            if (gunes != null) Tween.LightIntensity(gunes, 0.08f, 0.15f);
            var k2 = 0.28f;
            RenderSettings.ambientSkyColor = ortamUst * k2; RenderSettings.ambientEquatorColor = ortamOrta * k2; RenderSettings.ambientGroundColor = ortamAlt * k2;
        }

        /// Gece (uyku vakti seviyeleri): güneş ay ışığına döner (kısık, mavimsi), ortam kararır ama oda okunur kalır.
        void GeceYap()
        {
            if (gunes != null) gunes.intensity = gunesGucu * 0.3f;
            var mavi = new Color(0.62f, 0.68f, 1f);
            RenderSettings.ambientSkyColor = ortamUst * 0.5f * mavi; RenderSettings.ambientEquatorColor = ortamOrta * 0.5f * mavi; RenderSettings.ambientGroundColor = ortamAlt * 0.5f * mavi;
        }

        /// Gece seviyesinde ışık yandı (lamba, şalter): ev normal aydınlığına döner. Seviyelerin bileşenleri çağırır.
        public void IsiklariAc() => IsigiAc();

        void IsigiAc()
        {
            if (!isikKayitli) return;
            Tween.StopAll(gunes);
            if (gunes != null) gunes.intensity = gunesGucu;
            RenderSettings.ambientSkyColor = ortamUst; RenderSettings.ambientEquatorColor = ortamOrta; RenderSettings.ambientGroundColor = ortamAlt;
        }

        /// Yakından bakış açıkken (2026-12-14) ışık geçici olarak normal gündüz aydınlığına çıkar (gece/karanlık seviyede kopya
        /// kararmasın); kapanınca o anki ışık geri gelir. Arka plan zaten karartılmış olduğundan odada fark görünmez.
        float yakinGunes; Color yakinUst, yakinOrta, yakinAlt; bool yakinIsik;
        public void YakinIsik(bool ac)
        {
            if (ac == yakinIsik || !isikKayitli) return;
            yakinIsik = ac;
            if (ac)
            {
                yakinGunes = gunes != null ? gunes.intensity : 1f;
                yakinUst = RenderSettings.ambientSkyColor; yakinOrta = RenderSettings.ambientEquatorColor; yakinAlt = RenderSettings.ambientGroundColor;
                if (gunes != null) gunes.intensity = gunesGucu;
                RenderSettings.ambientSkyColor = ortamUst; RenderSettings.ambientEquatorColor = ortamOrta; RenderSettings.ambientGroundColor = ortamAlt;
                return;
            }
            if (gunes != null) gunes.intensity = yakinGunes;
            RenderSettings.ambientSkyColor = yakinUst; RenderSettings.ambientEquatorColor = yakinOrta; RenderSettings.ambientGroundColor = yakinAlt;
        }

        // ---------------- kurulum ----------------
        public void Kur(BolumVerisi v)
        {
            Durdur();
            Temizle();
            IsigiAc();
            GeceGorusu.Kapat(true); // gece görüşü bölüm başlayınca (Baslat) açılır; harita önizlemesi renkli kalır
            Veri = v;
            if (v.gece) GeceYap();
            if (evKamerasi != null)
            {
                evKamerasi.transform.position = v.kameraYeri;
                if (v.kameraAdi != null && !string.IsNullOrEmpty(v.kameraAdi.turkce)) evKamerasi.kameraAdi = v.kameraAdi.ToString();
                if (kameraFiltresi != null) kameraFiltresi.AdAyarla(evKamerasi.kameraAdi);
            }
            GameObject odaG = v.oda != null ? Instantiate(v.oda, bolumKok) : null;
            if (odaG != null && !string.IsNullOrEmpty(v.odaDurumu)) foreach (var bd in odaG.GetComponentsInChildren<IBaslangicDurumu>()) bd.BaslangicDurumu(v.odaDurumu);
            if (odaG != null && v.caliBoyu < 0.999f) CaliKucult(odaG.transform, v.caliBoyu);
            var bolmeler = new List<Kutu3B>(); var yerlesenler = new List<GameObject>();
            foreach (var y in v.yerlesimler)
            {
                if (y.prefab == null) continue;
                var g = Instantiate(y.prefab, y.konum, Quaternion.Euler(0, y.aci, 0), bolumKok);
                yerlesenler.Add(g);
                // boyutlu yerleşim (Bölme): Kutu3B kökün ağı ve çarpıştırıcısı verilen boyda yeniden kurulur; oda temasının duvar rengini alır
                if (y.olcek != Vector3.zero && g.TryGetComponent<Kutu3B>(out var kb))
                {
                    kb.boyut = y.olcek; kb.Kur();
                    if (g.TryGetComponent<BoxCollider>(out var bc)) { bc.center = Vector3.zero; bc.size = y.olcek; }
                    bolmeler.Add(kb);
                }
                if (!string.IsNullOrEmpty(y.kimlik) && g.TryGetComponent<Etkilesimli>(out var e)) e.KimlikAyarla(y.kimlik);
                if (y.renk.a > 0f && g.TryGetComponent<Kutu3B>(out var k)) k.RenkAyarla(new Color(y.renk.r, y.renk.g, y.renk.b, 1f));
                else if (y.renk.a > 0f) Boya(g, y.renk); // dokulu model (kanepe): ana rengi tonlanır (2026-12-15, Seviye 8 salonu 1'den ayrı)
                if (g.TryGetComponent<SurukleEsya>(out var se)) se.kilitli = y.kilitli;
                if (!string.IsNullOrEmpty(y.durum)) foreach (var bd in g.GetComponentsInChildren<IBaslangicDurumu>()) bd.BaslangicDurumu(y.durum);
            }
            Etkilesimli.KayitOnar(bolumKok);
            HaliOturt(odaG, yerlesenler, v.odaSiniri); // birleştirmeden önce (oda halısı statik)
            if (odaG != null) { TemaUygula(odaG.transform, v.tema, bolmeler); OdaBirlestir(odaG); }
            BolmeSupurgeligi(bolmeler, v.tema);
            esyalar.Clear(); bolumKok.GetComponentsInChildren(esyalar);
            foreach (var e in esyalar) e.odaSiniri = v.odaSiniri;
            SermeleriSabitle(v);
            YolHaritasiKur();
            Zemin.Kur(bolumKok, odaG); // ayak sesleri: halı / parke / fayans / çim bölgeleri (seviye başına bir kez)
            var basYer = BaslangicSec(v, out float basAci);
            cocuk.Yerles(basYer, basAci);
            cocuk.Tut(v.cocukElinde);
            if (evKamerasi != null)
            {
                var ilk = v.DurumBul(v.ilkDurum); var h = ilk != null ? Etkilesimli.Bul(ilk.hedef) : null;
                var bas = basYer + Vector3.up * 0.6f;
                if (h != null) evKamerasi.Odakla(bas, h.transform.position);
                else if (v.kameraOdak != Vector3.zero) evKamerasi.Odakla(bas, v.kameraOdak);
                else evKamerasi.Odakla(bas);
                cocuk.ilgiHedef = h != null ? h.transform : null; // bölüm başında gözü yaramazlığının hedefinde
                evKamerasi.takip = cocuk; evKamerasi.SonucOdak(false);
                // ikinci kamera (2026-12-15): KAM düğmesiyle iki kamera arasında geçilir
                if (v.kamera2Yeri != Vector3.zero) new GameObject("KameraDegistirici").AddComponent<KameraDegistirici>().Kur(this, v, bolumKok);
            }
            ipucuKullanildi = gizli = false; ipucuKademe = 0; durum = null;
            HasarSayisi = 0; Bedel = Karanlik = false; BedelEsya = null; BedelSimge = null; bekleyenKaza = bekleyenEsya = null; BasariYazisi = null;
            OgretimBekliyor = !string.IsNullOrEmpty(v.ogretEsya); ogretimDurdu = bekleyenBekler = false;
            sonYer.Clear(); sonDurum.Clear(); ipucuAdim = -1;
        }

        static bool HaliAdi(string ad) => ad.Contains("Hali") || ad.Contains("Paspas") || ad.StartsWith("Yolluk");

        /// Halılar ve yerdeki eşyalar iç içe girmesin (kullanıcı 2026-12-15; seviye başına bir kez):
        /// 1) seviyenin halısı odanın halısıyla üst üste biniyorsa odanınki gizlenir (iki halı birbirine giriyordu);
        /// 2) tabanının en az yarısı bir halının üstünde olan yer eşyası (küp, sepet, masa, kırıntı...) halının üst yüzüne oturtulur
        ///    (yerleşimler y=0'a konduğu için 2-3 cm halıya gömülüyordu). Fizikli eşyalar zaten halı çarpıştırıcısında durur;
        ///    bu yalnız başlangıç konumunu düzeltir.
        static readonly List<Renderer> haliListe = new();
        static void HaliOturt(GameObject oda, List<GameObject> yerlesenler, Vector4 sinir)
        {
            haliListe.Clear();
            var odaHalilari = new List<Renderer>();
            void Topla(Transform kok, bool odadan)
            {
                foreach (var r in kok.GetComponentsInChildren<Renderer>())
                {
                    if (!HaliAdi(r.name)) continue;
                    var b = r.bounds; if (b.size.y > 0.06f || b.min.y > 0.03f) continue; // ince, yerde duran
                    haliListe.Add(r); if (odadan) odaHalilari.Add(r);
                }
            }
            if (oda != null) Topla(oda.transform, true);
            foreach (var g in yerlesenler) if (g != null) Topla(g.transform, false);
            if (haliListe.Count == 0) return;
            Physics.SyncTransforms(); // yeni kurulan halıların çarpıştırıcıları ışına hazır olsun

            // 0) odanın halısı seviyenin daralttığı odaya sığmıyorsa (bölme, dar galeri) gizlenir: duvarın içine girmesin
            //    (telefon testi 2026-12-15, Seviye 19: halı bölmenin içindeydi)
            foreach (var oh in odaHalilari.ToArray())
            {
                var hb = oh.bounds; const float pay = 0.08f;
                if (hb.min.x < sinir.x - pay || hb.max.x > sinir.y + pay || hb.min.z < sinir.z - pay || hb.max.z > sinir.w + pay)
                { oh.gameObject.SetActive(false); haliListe.Remove(oh); odaHalilari.Remove(oh); }
            }

            // 1) oda halısı + seviye halısı çakışması
            foreach (var oh in odaHalilari)
                foreach (var h in haliListe)
                {
                    if (odaHalilari.Contains(h)) continue;
                    if (Ortusme(oh.bounds, h.bounds) > 0.05f) { oh.gameObject.SetActive(false); haliListe.Remove(oh); break; }
                }

            // 2) eşyaları halının üstüne oturt: oda çocukları + yerleşimler
            void Oturt(Transform t)
            {
                if (t == null || !t.gameObject.activeInHierarchy || HaliAdi(t.name)) return;
                var rs = t.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return;
                Bounds bb = default; bool ilk = true;
                foreach (var r in rs) { if (!r.enabled || HaliAdi(r.name)) continue; if (ilk) { bb = r.bounds; ilk = false; } else bb.Encapsulate(r.bounds); }
                if (ilk || bb.min.y < -0.02f || bb.min.y > 0.02f || bb.size.y > 2.2f) return; // yerde duran eşya
                // halı kapsaması: tabanın ortası + 4 köşesinden (küçükte kenardan, mobilyada %30 içeriden) aşağı ışın, halı çarpıştırıcısına (oval halıda sınır kutusu yanıltır)
                float ust = -1f; int isabet = 0;
                bool kucuk = Mathf.Max(bb.size.x, bb.size.z) < 0.5f; // küp, paket, sepet, kedi: halıya değiyorsa üstüne; mobilya: yarısı halıdaysa
                float ic = kucuk ? 0.95f : 0.7f, ix = bb.extents.x * ic, iz = bb.extents.z * ic;
                for (int n = 0; n < 5; n++)
                {
                    var o = new Vector3(bb.center.x + (n == 0 ? 0f : (n % 2 == 0 ? ix : -ix)), 0.5f, bb.center.z + (n == 0 ? 0f : (n < 3 ? iz : -iz)));
                    float bu = -1f;
                    foreach (var h in haliListe)
                    {
                        if (h == null || !h.gameObject.activeInHierarchy || h.transform.IsChildOf(t)) continue;
                        var hb = h.bounds;
                        if (o.x < hb.min.x || o.x > hb.max.x || o.z < hb.min.z || o.z > hb.max.z) continue;
                        if (h.TryGetComponent<Collider>(out var hc))
                        {
                            if (!hc.Raycast(new Ray(o, Vector3.down), out var hit, 1f)) continue;
                            bu = Mathf.Max(bu, hit.point.y);
                        }
                        else bu = Mathf.Max(bu, hb.max.y);
                    }
                    if (bu > -1f) { isabet++; ust = Mathf.Max(ust, bu); }
                }
                if (isabet == 0 || (!kucuk && isabet < 3)) return;
                if (ust > bb.min.y + 0.003f) t.position += Vector3.up * (ust - bb.min.y);
            }
            if (oda != null) foreach (Transform c in oda.transform) if (c.name != "IcZemin" && !c.name.StartsWith("Derz") && !c.name.StartsWith("Kapi") && !c.name.StartsWith("DisKapi")) Oturt(c);
            foreach (var g in yerlesenler) if (g != null) Oturt(g.transform);
            haliListe.Clear();
        }

        static float Ortusme(Bounds a, Bounds b)
        {
            float ox = Mathf.Min(a.max.x, b.max.x) - Mathf.Max(a.min.x, b.min.x), oz = Mathf.Min(a.max.z, b.max.z) - Mathf.Max(a.min.z, b.min.z);
            return ox > 0f && oz > 0f ? ox * oz : 0f;
        }

        /// Bahçe çalıları (2026-12-16, Seviye 9): kamera köşesindeki sol ve ön çalılar (CaliSol, CaliOn ve tepe kümeleri) alçalır ve
        /// bahçe dışına doğru itilir; kamera eve/kapıya dönünce kadrajı örtmesinler. Yol sınırı (çarpıştırıcı) alçak boyla kalır.
        /// Birleştirmeden önce, seviye başına bir kez; ağlar MeshUretici önbelleğinden.
        static void CaliKucult(Transform oda, float s)
        {
            float it = 0.3f * (1f - s); // dışarı itme (m)
            foreach (Transform c in oda)
            {
                var ad = c.name;
                bool sol = ad.StartsWith("CaliSol"), on = ad.StartsWith("CaliOn");
                if ((!sol && !on) || !c.TryGetComponent<Kutu3B>(out var k)) continue;
                var b = k.boyut; b.y *= s;
                if (sol) b.x *= Mathf.Lerp(0.6f, 1f, s); else b.z *= Mathf.Lerp(0.6f, 1f, s);
                k.boyut = b; k.Kur();
                var p = c.localPosition; p.y *= s;
                if (sol) p.x -= it; else p.z -= it;
                c.localPosition = p;
            }
        }

        /// Renk teması (2026-12-14): odanın doğrudan parçaları adlarına göre boyanır (duvarlar, zemin, süpürgelik, kapı, fayans),
        /// halı modelinin ağları renkle çarpılır, bölmeler yan duvar rengini alır. Birleştirmeden önce (birleşik ağ yeni renkle kurulur).
        static void TemaUygula(Transform oda, RenkTemasi t, List<Kutu3B> bolmeler)
        {
            if (t == null || !t.kullan) return;
            static void Boya(Kutu3B k, Color c) { if (k != null && c.a > 0f) k.RenkAyarla(new Color(c.r, c.g, c.b, 1f)); }
            foreach (Transform c in oda)
            {
                var ad = c.name;
                c.TryGetComponent<Kutu3B>(out var k);
                if (ad == "DuvarArka" || ad == "DuvarOn") Boya(k, t.duvarA);
                else if (ad == "DuvarSag" || ad == "DuvarSol") Boya(k, t.duvarB);
                else if (ad == "Zemin") Boya(k, t.zemin);
                else if (ad.StartsWith("Supurgelik")) Boya(k, t.supurgelik);
                else if (ad == "Kapi" || ad == "DisKapi") Boya(k, t.kapi);
                else if (ad == "DisKapiKanat") { var dk = c.Find("DisKapi"); if (dk != null && dk.TryGetComponent<Kutu3B>(out var kk)) Boya(kk, t.kapi); } // menteşeli kanat (2026-12-14)
                else if (ad.StartsWith("Fayans") || ad.StartsWith("Karo")) Boya(k, t.fayans);
                else if (ad == "Hali" && t.hali.a > 0f)
                {
                    if (k != null) Boya(k, t.hali);
                    else foreach (var r in c.GetComponentsInChildren<MeshRenderer>()) Parca.Boya(r, new Color(t.hali.r, t.hali.g, t.hali.b, 1f));
                }
            }
            foreach (var b in bolmeler) Boya(b, t.duvarB);
        }

        /// Ara duvarın (Bölme) iki yüzüne odanın duvarlarındaki gibi süpürgelik (2026-12-16, Seviye 4): bölme yan duvar renginde, süpürgelik
        /// tema süpürgelik renginde. Bölme kurulurken bir kez; her bölme kendi süpürgeliğini taşır (seviye kalkınca birlikte gider).
        static void BolmeSupurgeligi(List<Kutu3B> bolmeler, RenkTemasi t)
        {
            var renk = t != null && t.kullan && t.supurgelik.a > 0f ? new Color(t.supurgelik.r, t.supurgelik.g, t.supurgelik.b, 1f) : new Color(0.45f, 0.34f, 0.26f);
            const float boy = 0.09f, kalin = 0.03f;
            foreach (var b in bolmeler)
            {
                if (b == null || b.transform.Find("Supurgelik0") != null) continue;
                bool x = b.boyut.x >= b.boyut.z;
                float uzun = Mathf.Max(0.05f, (x ? b.boyut.x : b.boyut.z) - 0.02f), kal = x ? b.boyut.z : b.boyut.x;
                for (int i = 0; i < 2; i++)
                {
                    float yan = (i == 0 ? 1f : -1f) * (kal / 2f + kalin / 2f);
                    var g = new GameObject("Supurgelik" + i, typeof(MeshFilter), typeof(MeshRenderer));
                    g.transform.SetParent(b.transform, false);
                    g.transform.localPosition = new Vector3(x ? 0f : yan, -b.boyut.y / 2f + boy / 2f, x ? yan : 0f);
                    var k = g.AddComponent<Kutu3B>(); k.boyut = x ? new Vector3(uzun, boy, kalin) : new Vector3(kalin, boy, uzun);
                    k.kose = 0.05f; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk; k.Kur();
                }
            }
        }

        static NavMeshBuildSettings? ajanAyari;
        NavMeshDataInstance yolVerisi; NavMeshData eskiYolVerisi;
        readonly List<NavMeshBuildSource> yolKaynaklari = new();
        readonly List<NavMeshBuildMarkup> yolIsaretleri = new();

        /// Çocuk boyunda yol haritası: büyük mobilya engel, serbest eşyalar sayılmaz (çocuk onları iter).
        /// Ayar (yarıçap 0,28 m, boy 1,2 m) doğrudan kurulur: NavMeshSurface kayıtlı ajan ayarını okur, CreateSettings ile verilen değerleri görmez.
        void YolHaritasiKur()
        {
            if (yolHaritasi == null) return;
            if (ajanAyari == null)
            {
                var a = NavMesh.CreateSettings();
                a.agentRadius = 0.28f; a.agentHeight = 1.2f; a.agentClimb = 0.12f; a.agentSlope = 30f;
                a.overrideVoxelSize = true; a.voxelSize = 0.05f; a.minRegionArea = 0.3f;
                ajanAyari = a;
            }
            var ayar = ajanAyari.Value;
            Cocuk.AjanTuru = ayar.agentTypeID;
            yolKaynaklari.Clear(); yolIsaretleri.Clear();
            foreach (var m in bolumKok.GetComponentsInChildren<NavMeshModifier>())
                if (m.ignoreFromBuild) yolIsaretleri.Add(new NavMeshBuildMarkup { root = m.transform, ignoreFromBuild = true });
            NavMeshBuilder.CollectSources(bolumKok, yolHaritasi.layerMask, NavMeshCollectGeometry.PhysicsColliders, 0, yolIsaretleri, yolKaynaklari);
            // yalnız döşeme katı (tavanın üstü yol sayılmaz)
            var sinir = new Bounds(new Vector3(0, 0.9f, 0), new Vector3(14f, 2.2f, 14f));
            var veri = NavMeshBuilder.BuildNavMeshData(ayar, yolKaynaklari, sinir, Vector3.zero, Quaternion.identity);
            yolVerisi.Remove();
            if (eskiYolVerisi != null) Destroy(eskiYolVerisi); // her seviyede yeni veri: eskisi bellekte birikmesin
            eskiYolVerisi = veri;
            yolVerisi = NavMesh.AddNavMeshData(veri);
        }

        /// Çocuğun başlangıç yeri (2026-12-15, kullanıcı): ilk hedefe yürüme yolu en uzun olan döşeme noktası (en çok ~5 m); kameranın
        /// dibi ve kameradan görünmeyen (mobilya ardı) yerler sayılmaz. Hikâye gereği sabit başlangıçlı seviyede ya da daha iyi yer
        /// yoksa bölüm verisindeki yer kullanılır. Çocuk hedefine dönük başlar.
        NavMeshPath basYol;
        Vector3 BaslangicSec(BolumVerisi v, out float aci)
        {
            aci = v.cocukAci; var p0 = v.cocukYeri;
            if (v.sabitBaslangic) return p0;
            var d = v.DurumBul(v.ilkDurum); if (d == null || string.IsNullOrEmpty(d.hedef) || d.agirCekim <= 0f) return p0;
            var h = Etkilesimli.Bul(d.hedef); if (h == null) return p0;
            var filtre = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };
            var hy = h.Yaklasma(p0, d.yaklasma); hy.y = 0f;
            if (!NavMesh.SamplePosition(hy, out var th, 1.2f, filtre)) return p0;
            var tn = th.position;
            // yol, adayın KENDİ yaklaşma noktasına ölçülür (telefon testi 2026-12-15, Seviye 17: sabit noktaya ölçülünce masanın
            // arkasındaki yer "uzak" sanılıyordu; çocuk yürürken yaklaşma noktasını kendi yerine göre seçip hedefin dibinde kalıyordu)
            float Uzunluk(Vector3 a)
            {
                basYol ??= new NavMeshPath();
                var ay_ = h.Yaklasma(a, d.yaklasma); ay_.y = 0f;
                var hedefN = NavMesh.SamplePosition(ay_, out var ah, 1.2f, filtre) ? ah.position : tn;
                if (!NavMesh.CalculatePath(a, hedefN, filtre, basYol) || basYol.status != NavMeshPathStatus.PathComplete) return -1f;
                float l = 0f; var c = basYol.corners; for (int i = 1; i < c.Length; i++) l += Vector3.Distance(c[i - 1], c[i]);
                return l;
            }
            const float EnCok = 5f, KadrajAcisi = 22f;
            float EnAzKus = Mathf.Max(1.4f, d.agirCekimMesafe * 0.8f); // hedefe kuş uçuşu en az bu kadar (ağır çekim başlamadan yürüsün)
            var s = v.odaSiniri; var kam = v.kameraYeri; var kamYer = new Vector3(kam.x, 0f, kam.z);
            var hp = h.transform.position; hp.y = 0f; // kamera hedefin kendisine bakar (Odakla), yaklaşma noktasına değil
            var hedefYon = hp - kamYer; hedefYon.y = 0f;
            // açılışta kamera çocukla hedefin ortasına döner: ikisi arasındaki açı dikey telefonun yatay görüşüne (~33°) payla sığmalı
            // (telefon testi 2026-12-15, Seviye 10: verideki yer kadraj denetimine girmeden kabul ediliyordu, ikisi de ekran dışındaydı)
            bool Kadrajda(Vector3 q) { var y = q - kamYer; y.y = 0f; return Vector3.Angle(y, hedefYon) <= KadrajAcisi; }
            float enIyi = Kadrajda(p0) && NavMesh.SamplePosition(p0, out var ph, 0.3f, filtre) ? Mathf.Min(Uzunluk(ph.position), EnCok) : -1f;
            if (enIyi >= d.agirCekimMesafe + 1.2f) return p0; // zaten yeterince uzak ve kadrajda: tasarımcının yeri kalır
            Vector3 sec = p0; bool bulundu = false;
            // 15 cm ızgara (30 cm'de dar banyolarda uygun noktalar düğümlerin arasına düşüyordu); seviye başına bir kez
            for (float x = s.x + 0.3f; x <= s.y - 0.3f; x += 0.15f)
                for (float z = s.z + 0.3f; z <= s.w - 0.3f; z += 0.15f)
                {
                    var q = new Vector3(x, 0f, z);
                    if ((q - kamYer).magnitude < 1.2f) continue;                                   // kameranın dibinde görünmez
                    var kus = q - hp;
                    if (kus.magnitude < EnAzKus) continue; // hedefin dibinde başlamasın (telefon testi 2026-12-15, Seviye 5: dolambaçlı yol "uzun" sayılıyordu)
                    if (!Kadrajda(q)) continue;                                                   // açılışta hedefle aynı kadrajda kalsın
                    if (!NavMesh.SamplePosition(q, out var qh, 0.12f, filtre) || Mathf.Abs(qh.position.y) > 0.06f) continue; // yalnız döşeme
                    if (Physics.Linecast(kam, qh.position + Vector3.up * 0.7f, out var eng, ~0, QueryTriggerInteraction.Ignore)
                        && !eng.transform.IsChildOf(cocuk.transform)) continue;                    // mobilya ardında
                    float l = Mathf.Min(Uzunluk(qh.position), EnCok);
                    if (l > enIyi + 0.05f) { enIyi = l; sec = qh.position; bulundu = true; }
                }
            if (!bulundu) return p0;
            var yon = tn - sec; yon.y = 0f;
            if (yon.sqrMagnitude > 0.01f) aci = Quaternion.LookRotation(yon).eulerAngles.y;
            return sec;
        }

        /// Seviye sökülürken true (kapanan eşyalar kırılma efekti çıkarmasın).
        public static bool Temizleniyor { get; private set; }

        static MaterialPropertyBlock boyaBlok;
        static void Boya(GameObject g, Color c)
        {
            boyaBlok ??= new MaterialPropertyBlock();
            foreach (var r in g.GetComponentsInChildren<Renderer>())
            {
                r.GetPropertyBlock(boyaBlok);
                boyaBlok.SetColor("_BaseColor", new Color(c.r, c.g, c.b, 1f));
                r.SetPropertyBlock(boyaBlok);
            }
        }

        void Temizle()
        {
            Temizleniyor = true;
            for (int i = bolumKok.childCount - 1; i >= 0; i--)
            {
                var c = bolumKok.GetChild(i).gameObject;
                c.SetActive(false); // kayıtlardan hemen çıksın (Destroy kare sonunda)
                Destroy(c);
            }
            Temizleniyor = false;
            esyalar.Clear();
            foreach (var m in birlesikler) if (m != null) Destroy(m); // önceki odanın birleşik ağları birikmesin
            birlesikler.Clear();
        }

        // ---- odanın durağan parçaları (performans denetimi 2026-12-14) ----
        // Yalnız Kutu3B duvar/zemin/süs parçaları birleştirilir: nesnede ve oda köküne kadar üstlerinde Transform, ağ, Kutu3B ve
        // çarpıştırıcıdan başka bileşen yoksa (eşya, yuva, kapı, akvaryum, su vb. hiçbir davranış bileşeni olan dal dahil edilmez).
        // Kök oda nesnesidir: bölüm kökü sarsılınca birleşik parçalar da onunla birlikte sarsılır. Düşük kademede küçük süslerin gölgesi kapanır.
        readonly List<Mesh> birlesikler = new();
        readonly List<GameObject> birlesecek = new();
        readonly List<Component> bilesenTampon = new();

        bool Duragan(Transform t, Transform kok)
        {
            for (var x = t; x != null; x = x.parent)
            {
                x.GetComponents(bilesenTampon);
                foreach (var c in bilesenTampon)
                    if (!(c is Transform || c is MeshFilter || c is MeshRenderer || c is Kutu3B || c is BoxCollider || c is MeshCollider)) return false;
                if (x == kok) return true;
            }
            return false;
        }

        void OdaBirlestir(GameObject oda)
        {
            birlesecek.Clear();
            bool dusuk = Performans.Dusuk;
            foreach (var k in oda.GetComponentsInChildren<Kutu3B>())
            {
                if (!k.TryGetComponent<MeshFilter>(out var mf) || !k.TryGetComponent<MeshRenderer>(out var mr)) continue;
                if (mf.sharedMesh == null || !mf.sharedMesh.isReadable || !mr.enabled || !Duragan(k.transform, oda.transform)) continue;
                if (Veri != null && Veri.anneSure > 0f && (k.name == "Kapi" || k.name == "KapiKolu")) continue; // anne bu kapıyı açıp girecek (AnneGelisi)
                if (dusuk && mr.shadowCastingMode != ShadowCastingMode.Off)
                {
                    var b = mr.bounds.size; if (Mathf.Max(b.x, Mathf.Max(b.y, b.z)) < 0.3f) mr.shadowCastingMode = ShadowCastingMode.Off;
                }
                k.enabled = false; // yeniden etkinleşirse ağı baştan kurup birleşik ağı bozmasın
                birlesecek.Add(k.gameObject);
            }
            if (birlesecek.Count < 2) return;
            StaticBatchingUtility.Combine(birlesecek.ToArray(), oda);
            foreach (var g in birlesecek)
            {
                var m = g.GetComponent<MeshFilter>().sharedMesh;
                if (m != null && m.name.StartsWith("Combined Mesh") && !birlesikler.Contains(m)) birlesikler.Add(m); // yalnız birleşik ağ (MeshUretici önbelleği silinmez)
            }
        }

        /// Plan anı (2026-12-15): seviye başında çocuk kameraya bakar, sinsi sinsi kıkırdar, sonra yaramazlığının hedefini gösterir
        /// (uzanır). Süresini döndürür; plan kartı ve oyun bundan sonra başlar.
        public float PlanAni()
        {
            if (Veri == null || cocuk == null) return 0f;
            var ilk = Veri.DurumBul(Veri.ilkDurum); var h = ilk != null ? Etkilesimli.Bul(ilk.hedef) : null;
            var kam = Camera.main;
            // önce kameraya adımlarıyla döner (2026-12-16), dönüş bitince kıkırdar (Oynat erteler), sonra hedefe uzanır
            float don = kam != null ? cocuk.BakDon(new Vector3(kam.transform.position.x, cocuk.transform.position.y, kam.transform.position.z)) : 0f;
            cocuk.Kikir();
            if (h == null) return 1.1f + don;
            var hp = h.transform.position;
            Tween.Delay(this, 1.05f + don, t => { if (!t.aktif) { t.cocuk.Uzan(hp); Ses.Cal3B(Ses.Tur.Tepki, t.cocuk.transform.position + Vector3.up, 0.5f, 1.25f, 10f); } });
            return 1.85f + don;
        }

        /// Halı/kilim/paspas (serme) bölümün durum, ipucu ya da kazalarında adıyla geçmiyorsa taşınamaz (gerekmedikçe yerinde).
        void SermeleriSabitle(BolumVerisi v)
        {
            string json = null;
            foreach (var e in esyalar)
            {
                if (e is not SurukleEsya s || !s.serme) continue;
                json ??= JsonUtility.ToJson(v);
                s.sabit = !json.Contains("\"" + s.kimlik + "\"");
                if (s.sabit && s.Govde != null) s.Govde.isKinematic = true;
            }
        }

        public void Baslat()
        {
            if (Veri == null || aktif) return; // çift başlatma olmasın

            aktif = true;
            Olaylar.Oldu -= OlayGeldi; Olaylar.Oldu += OlayGeldi;
            foreach (var e in esyalar) if (e != null) e.Suruklenebilir = true;
            DurumaGir(Veri.ilkDurum, giris: true);
            // gece görüşü (2026-12-14): gece seviyesinde ev kamerası IR kipine geçer; karanlık odada IR menzili kısa
            if (Veri.gece) GeceGorusu.Ac(bolumKok.GetComponentInChildren<KaranlikOda>() != null || bolumKok.GetComponentInChildren<B5_Karanlik>() != null);
            // anne geliyor sayacı (sistem 8)
            anneAktif = Veri.anneSure > 0f; anneKalan = Veri.anneSure; anneSon = -1;
            ekSureSoruldu = ekSureBekliyor = false;
        }

        /// "+10 sn" teklifini sorar (deneme başına bir kez). Sorulduysa true: karar gelene dek oyun durur.
        bool EkSureSor(Action uzat, Action reddet)
        {
            if (ekSureSoruldu || EkSureTeklifi == null) return false;
            ekSureSoruldu = true; ekSureBekliyor = true;
            float eski = Time.timeScale; Time.timeScale = 0f;
            EkSureTeklifi(evet =>
            {
                ekSureBekliyor = false;
                if (Time.timeScale == 0f) Time.timeScale = eski > 0f ? eski : 1f;
                if (!aktif) return;
                if (evet) uzat(); else reddet();
            });
            return true;
        }

        // ---------------- anne geliyor (sistem 8, Seviye 20, 2026-12-14) ----------------
        // Bölüm başında sayaç başlar (oyun zamanıyla: duraklatınca durur). Ekranda kamera rozetinin altında geri sayım, son 5 sn tık.
        // Süre bitince kapıda ayak sesleri ve kapı sesi; o ana dek kaza olmadıysa başarı (çocuğun o anki durumunun bitiş yazısıyla).
        // Oyalama hamleleri (sakla-ara, elma) çocuğun pastaya varışını geciktirir; arama boşa çıkınca çocuk somurtup anneyi bekler.
        bool anneAktif; float anneKalan; int anneSon;

        void AnneGuncelle()
        {
            if (!aktif) { anneAktif = false; if (kameraFiltresi != null) kameraFiltresi.AnneSayaci(-1); return; }
            anneKalan -= Time.deltaTime;
            int n = Mathf.Max(0, Mathf.CeilToInt(anneKalan));
            if (n != anneSon)
            {
                anneSon = n;
                if (kameraFiltresi != null) kameraFiltresi.AnneSayaci(n, 1f - Mathf.Max(0, n - 1) / Mathf.Max(1f, Veri.anneSure)); // çubuk bu saniye boyunca bir sonrakine akar
                if (n > 0 && n <= 5) Ses.Cal(Ses.Tur.GeriSayim, 0.6f, 0.85f);
            }
            if (anneKalan <= 0f) AnneGeldi();
        }

        void AnneGeldi()
        {
            anneAktif = false;
            var d = durum;
            if (d != null && !string.IsNullOrEmpty(d.anneKaza) && EkSureSor(() => { anneKalan = EkSure; anneSon = -1; anneAktif = true; }, AnneGeldiDevam)) return;
            AnneGeldiDevam();
        }

        void AnneGeldiDevam()
        {
            var d = durum;
            if (d != null && !string.IsNullOrEmpty(d.anneKaza))
            {
                // anne bu durumda geldi (Seviye 30: izler hâlâ ortada): kapıda ayak sesleri, kapı açılır, sonra kaza
                var kp = Veri.anneYeri;
                for (int i = 0; i < 3; i++) Tween.Delay(this, i * 0.38f, t => Ses.Cal3B(Ses.Tur.AdimAhsap, kp + Vector3.up * 0.2f, 0.9f, 0.8f, 18f));
                Tween.Delay(this, 1.2f, t =>
                {
                    if (t.kameraFiltresi != null) t.kameraFiltresi.AnneSayaci(-1);
                    if (!t.aktif || t.durum != d) return;
                    // anne kapıyı açıp girer (2026-12-15), çocuğa döner, başını sallayıp hımmflar; o anda kaza
                    float gir = AnneGelisi.Baslat(t.bolumKok, kp, t.cocuk.transform.position, kizgin: true);
                    t.cocuk.Dur(); t.cocuk.BakDon(kp);
                    Tween.Delay(t, gir, u => { if (u.aktif && u.durum == d) u.KazaYap(d.anneKaza); });
                });
                return;
            }
            AgirBitir(hemen: true);
            aktif = false; durum = null; Kilitle(); IpucuKapat();
            var kapi = Veri.anneYeri;
            // ayak sesleri kapıya yaklaşır, sonra kapı açılır (dünya sesi: kapının yerinden)
            for (int i = 0; i < 3; i++) Tween.Delay(this, i * 0.38f, t => Ses.Cal3B(Ses.Tur.AdimAhsap, kapi + Vector3.up * 0.2f, 0.9f, 0.8f, 18f));
            cocuk.Dur(); cocuk.BalonGizle();
            cocuk.BakDon(kapi);
            if (evKamerasi != null) evKamerasi.SonucOdak(true);
            if (d != null && d.bitis != null && !string.IsNullOrEmpty(d.bitis.turkce)) BasariYazisi = d.bitis;
            // anne kapıyı açıp girer (2026-12-15), çocuğa döner ve memnun alkışlar; çocuk önce şaşırır, anne tepki verince sevinir
            Tween.Delay(this, 1.2f, t =>
            {
                float gir = AnneGelisi.Baslat(t.bolumKok, kapi, t.cocuk.transform.position, kizgin: false);
                Tween.Delay(t, 0.4f, u => u.cocuk.Saskin());
                Tween.Delay(t, gir + 0.3f, u => { u.cocuk.Sevin(); if (u.kameraFiltresi != null) u.kameraFiltresi.AnneSayaci(-1); u.Kutlayip(); });
            });
        }

        // bölüm başında eşyalar parlamaz (kullanıcı 2026-12-13): oyuncu neyin oynadığını kendi keşfeder; ipucu düğmesi yardım eder

        public void Durdur()
        {
            AgirBitir(hemen: true);
            aktif = false; durum = null;
            anneAktif = false; if (kameraFiltresi != null) kameraFiltresi.AnneSayaci(-1);
            Olaylar.Oldu -= OlayGeldi;
            Kilitle();
            IpucuKapat();
            Tween.StopAll(this);
            if (cocuk != null) { cocuk.Dur(); cocuk.KollariUzat(false, 0f); cocuk.ilgiHedef = null; }
            if (evKamerasi != null) evKamerasi.SonucOdak(false);
        }

        void Kilitle() { foreach (var e in esyalar) if (e != null) e.Suruklenebilir = false; }

        // ---------------- durumlar ----------------
        void DurumaGir(string k, bool giris = false)
        {
            durum = Veri.DurumBul(k);
            if (durum == null) { Debug.LogError($"[Bölüm] durum yok: {k}"); return; }
            IpucuKapat(); ipucuKademe = 0; ipucuAdim = -1; erkenOldu = false;
            bekleyenKaza = bekleyenEsya = null;
            var d = durum;
            // bu durumun bir geçişi zaten sağlanmışsa (ör. ikinci priz önceden kapatıldı) kısa bir duraksamayla uygulanır
            var hazir = HazirGecis(d);
            // plan kartı her adım değişiminde güncellenir ve açılır (2026-12-14): adım kendiliğinden geçse de (hazır geçiş) yazısı görünür
            // hazır geçiş başarıysa (ör. dolap önceden kapatıldı) artık geçersiz planın kartı açılmaz (2026-12-14, Seviye 19)
            if (!giris && (hazir == null || hazir.sonuc != Sonuc.Basari) && d.planYazisi != null && !string.IsNullOrEmpty(d.planYazisi.turkce))
                PlanDegisti?.Invoke(d.planYazisi.ToString(), d.sanilan != null ? d.sanilan : d.niyetSimge);
            if (hazir != null) { Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.Uygula(hazir); }); return; }
            // hayvan (kedi) bu durumla birlikte bir yere kaçar
            if (!string.IsNullOrEmpty(d.hayvan) && Etkilesimli.Bul(d.hayvan) is Hayvan hv)
            {
                var hh = Etkilesimli.Bul(d.hayvanHedef);
                if (hh != null) { if (d.hayvanKovalar) hv.Kovala(hh.transform); else hv.Kac(hh.transform.position); }
            }
            cocuk.Niyet(d.sanilan != null ? d.sanilan : d.niyetSimge, d.niyetRenk);
            // sakla-ara (sistem 7): hedefe yürümez, arama yerlerini sırayla gezer
            if (d.arama != null && d.arama.Length > 0)
            {
                cocuk.Dusun();
                Tween.Delay(this, giris ? 1.4f : 0.9f, t => { if (t.aktif && t.durum == d) t.AramaAdimi(d, 0); });
                return;
            }
            var h = Etkilesimli.Bul(d.hedef);
            if (h == null) return;
            cocuk.ilgiHedef = h.transform;
            if (giris)
            {
                // açılış: çocuk hedefe bakar, kıkırdar; sonra yola koyulur
                cocuk.Niyetlen(h.transform.position);
                Tween.Delay(this, 1.4f, t => { if (t.aktif && t.durum == d) t.Yola(d, h); });
                return;
            }
            // yeni plan (2026-12-14, canlılık): yola çıkmadan bir an düşünür ("şimdi ne yapsam?"), hedefe bakar
            cocuk.Dusun(); cocuk.BakDon(h.transform.position);
            Tween.Delay(this, 0.8f, t => { if (t.aktif && t.durum == d) t.Yola(d, h); });
        }

        void Yola(Durum d, Etkilesimli h)
        {
            var nokta = h.Yaklasma(cocuk.transform.position, d.yaklasma);
            if (d.agirCekim > 0f) AgirIzle(d, nokta);
            cocuk.Yuru(nokta, d.sure, d.kosar, d.hizCarpani, sinsi: true).ChainCallback(() =>
            {
                if (!aktif || durum != d) return;
                cocuk.Uzan(h.transform.position);
                Vardi(d);
            });
        }

        /// Durumun zaten sağlanmış (kaza dışı) geçişi: yuvası dolu, eşya hafızaya göre o yerde (yüksek/alçak, kapalı dolap dahil)
        /// ya da dokunulan nesne kalıcı durumda (vana kapalı, kilit açık...).
        Gecis HazirGecis(Durum d)
        {
            foreach (var g in d.gecisler)
            {
                if (g.sonuc == Sonuc.Kaza || g.erken) continue;
                if (g.olay == OlayTuru.Konuldu)
                {
                    if (g.gizli) continue;
                    if (Etkilesimli.Bul(g.yer) is Yuva y && !y.serbest && y.dolu != null && Uyar(g.esya, y.dolu.kimlik)) return g;
                    foreach (var kv in sonYer) if (kv.Value == g.yer && Uyar(g.esya, kv.Key)) return g;
                }
                else if (g.olay == OlayTuru.Dokunuldu && KaliciDurum(g.yer) && !string.IsNullOrEmpty(g.esya)
                         && sonDurum.TryGetValue(g.esya, out var st) && st == g.yer) return g;
            }
            return null;
        }

        /// Dokunmanın bıraktığı kalıcı durumlar (anlık tepkiler değil: "kilitli", "pilsiz", "ufuruldu" sayılmaz).
        static bool KaliciDurum(string s) => s == "acik" || s == "kapali" || s == "acildi" || s == "doydu" || s == "doldu" || s == "yolKesti"
            || s == "temizledi" || s == "bantlandi" || s == "kilitlendi" || s == "izlendi" || s == "hepsiTutuldu" || s == "kesildi" || s == "temizlendi"; // yeni plan mekanikleri (2026-12-15)

        void Hatirla(Olay o)
        {
            if (string.IsNullOrEmpty(o.esya)) return;
            switch (o.tur)
            {
                case OlayTuru.Konuldu: sonYer[o.esya] = o.yer; break;
                case OlayTuru.Alindi: case OlayTuru.Kirildi: sonYer.Remove(o.esya); break;
                case OlayTuru.Dokunuldu: sonDurum[o.esya] = o.yer; break;
            }
        }

        /// Doğru eşya erken geldi (2026-12-13): kaza yok. Çocuk şaşırır ('?'), sonra yoluna devam eder; eşya hafızada kalır,
        /// sırası gelince sayılır. Ağır çekimdeyse yeniden başlar (bir durumda bir kez; sonrakilerde yalnız balon sallanır).
        void Erken(Durum d)
        {
            if (erkenOldu) { cocuk.BalonSalla(); return; }
            erkenOldu = true;
            AgirBitir(); IpucuKapat();
            cocuk.Saskin();
            Tween.Delay(this, 1.3f, t =>
            {
                if (!t.aktif || t.durum != d) return;
                var h = Etkilesimli.Bul(d.hedef);
                t.cocuk.Niyet(d.niyetSimge, d.niyetRenk);
                if (h != null) t.Yola(d, h);
            });
        }

        void Vardi(Durum d)
        {
            if (!string.IsNullOrEmpty(bekleyenKaza))
            {
                var k = bekleyenKaza;
                Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.KazaYap(k); });
                return;
            }
            if (d.varinca == Varis.Bekle && !string.IsNullOrEmpty(d.varisHareketi))
            {
                // bekleyen durumda da görünür eylem (Seviye 20: elmayı alıp kanepede sevinçle bekler)
                var hb = Etkilesimli.Bul(d.hedef);
                cocuk.Eylem(d.varisHareketi, hb != null ? hb.transform.position : cocuk.transform.position - cocuk.transform.forward);
                return;
            }
            if (d.varinca == Varis.Basari)
            {
                Tepki(d.varincaTetik)?.CocukVardi();
                var bg = new Gecis { sonuc = Sonuc.Basari, bedel = d.bedel, bedelEsya = d.bedelEsya, bedelSimge = d.bedelSimge, bitis = d.bitis, alir = !string.IsNullOrEmpty(d.varincaAl), esya = d.varincaAl };
                float bekle = string.IsNullOrEmpty(d.varincaTetik) ? 0.5f : 1.6f;
                // görünür eylem (2026-12-14): dans eder, kediyi sever... sonra başarı
                if (!string.IsNullOrEmpty(d.varisHareketi))
                {
                    var hh = Etkilesimli.Bul(d.hedef);
                    bekle = Mathf.Max(bekle, cocuk.Eylem(d.varisHareketi, hh != null ? hh.transform.position : cocuk.transform.position - cocuk.transform.forward));
                }
                Tween.Delay(this, bekle, t => { if (t.aktif && t.durum == d) t.Uygula(bg); });
                return;
            }
            bool kaza = d.varinca == Varis.Kaza || d.sure > 0f;
            if (kaza && !string.IsNullOrEmpty(d.sureDolunca))
                Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.KazaYap(d.sureDolunca); });
        }

        // ---------------- ağır çekim (kullanıcı kararı 2026-12-13: ani donma yerine 20 sn ağır çekim) ----------------
        // Çocuk hedefe yaklaşınca ~0,8 sn'de ağır çekime girer ve kalan yolu 20 sn'de alır; son 5 sn balonda geri sayım.
        // Dünya (fizik, hayvanlar, oyuncunun eli) normal akar; yalnız çocuk yavaşlar. Sonuç doğuran hamle (doğru ya da yanlış yer)
        // gelince çözülür; çocuk yetişirse durumun kazası olur. Sonucu olmayan eşyaları oynatmak ağır çekimi bozmaz.
        bool izle, agirAktif, duraklat; Durum izlenen; Vector3 izNokta; float izMesafe;
        float bekleSure, kalanSaniye; int sonSayi; Tween efektTw; SurukleEsya bekleyen;

        void AgirIzle(Durum d, Vector3 nokta)
        {
            izle = true; agirAktif = false; duraklat = false;
            izlenen = d; izNokta = nokta;
            // 2026-12-15 (kullanıcı): çocuk hedefin dibinde başlasa da hemen ağır çekime girmez; yolun en az yarısını normal yürür
            var f0 = cocuk.transform.position - nokta; f0.y = 0f;
            izMesafe = Mathf.Min(d.agirCekimMesafe, Mathf.Max(0.8f, f0.magnitude * 0.5f));
        }

        void Update()
        {
            if (ekSureBekliyor) return; // "+10 sn" teklifi açık
            if (anneAktif) AnneGuncelle();
            if (!izle) return;
            if (!aktif || durum != izlenen) { AgirBitir(); return; }
            if (!agirAktif)
            {
                var f = cocuk.transform.position - izNokta; f.y = 0;
                if (f.magnitude > izMesafe) return;
                // öğretim (Seviye 1): oyuncu ilk sürüklemesini yapana dek çocuk burada durur, hedefine bakıp bekler (sayaç yok)
                if (OgretimBekliyor)
                {
                    if (!ogretimDurdu)
                    {
                        ogretimDurdu = true; cocuk.Dur();
                        var oh = Etkilesimli.Bul(izlenen.hedef); if (oh != null) cocuk.BakDon(oh.transform.position);
                    }
                    return;
                }
                AgirBasla();
                return;
            }
            // ağır çekim sayacı (oyun zamanıyla: duraklatınca durur); son 5 sn balonda geri sayım
            kalanSaniye -= Time.deltaTime;
            int n = Mathf.CeilToInt(kalanSaniye);
            if (n != sonSayi && n > 0 && n <= 5) { sonSayi = n; cocuk.GeriSayim(n); Ses.Cal(Ses.Tur.GeriSayim, 0.8f, n <= 1 ? 1.2f : 1f); }
            if (kalanSaniye <= 0f) { SureDoldu(); return; }
            KadrajDisi();
            HayvanIzle();
            if (!duraklat) return;
            bekleSure -= Time.unscaledDeltaTime;
            if (bekleSure <= 0f || bekleyen == null || !bekleyen.Yerlesiyor) Duruldu();
        }

        /// Ağır çekimde hedef bir hayvansa ve hayvan yer değiştirdiyse (2026-12-15, Seviye 2: kedi yumağa koşar) çocuk ona döner ve
        /// yeni yerine yürür; kalan yolu yine kalan sürede alır (sayaç değişmez).
        float hayvanYoklama;
        void HayvanIzle()
        {
            if ((hayvanYoklama -= Time.unscaledDeltaTime) > 0f) return;
            hayvanYoklama = 0.4f;
            var d = izlenen; var h = Etkilesimli.Bul(d.hedef);
            if (h == null || !h.TryGetComponent<Hayvan>(out _)) return;
            var yeni = h.Yaklasma(cocuk.transform.position, d.yaklasma);
            var f = yeni - izNokta; f.y = 0f;
            if (f.sqrMagnitude < 0.45f * 0.45f) return;
            izNokta = yeni;
            cocuk.Yuru(yeni, d.sure, d.kosar, d.hizCarpani, sinsi: true).ChainCallback(() =>
            {
                if (!aktif || durum != d) return;
                cocuk.Uzan(h.transform.position);
                Vardi(d);
            });
            cocuk.Yavasla(Mathf.Clamp(cocuk.KalanSure / Mathf.Max(0.5f, kalanSaniye), 0.02f, 1f), 0f);
        }

        /// Ağır çekim bitti, çocuk yetişti: bekleyen yanlış yerin ya da durumun kendi kazası oynar.
        void SureDoldu()
        {
            // "+10 sn" (2026-12-16): çocuk hedefin dibinde, kolları uzanmış donakalır; kabul edilirse 10 sn daha ağır çekim
            if (string.IsNullOrEmpty(bekleyenKaza) && EkSureSor(() =>
                {
                    kalanSaniye = EkSure; sonSayi = -1;
                    cocuk.Yavasla(Mathf.Clamp(cocuk.KalanSure / EkSure, 0.0005f, 1f), 0f); // kalan yol tam 10 sn sürsün (alt sınır 0,02 yolu 5 sn'de bitiriyordu)
                }, SureDolduDevam)) return;
            SureDolduDevam();
        }

        void SureDolduDevam()
        {
            var d = izlenen;
            var k = !string.IsNullOrEmpty(bekleyenKaza) ? bekleyenKaza : d.sureDolunca;
            AgirBitir(hemen: true);
            if (aktif && durum == d && !string.IsNullOrEmpty(k)) KazaYap(k);
        }

        void AgirBasla()
        {
            // yanlış yere konan eşyanın kazası bekliyorsa donma olmaz: çocuk eşyaya ulaştı, kaza olur
            if (!string.IsNullOrEmpty(bekleyenKaza) && !bekleyenBekler) { var k = bekleyenKaza; izle = false; HemenKaza(k); return; }
            agirAktif = true;
            // ağır çekim (kullanıcı kararı 2026-12-13): çocuk ~0,8 sn'de yavaşlar, kalan yolu 'agirCekim' saniyede alır; yetişirse kaza
            kalanSaniye = izlenen.agirCekim; sonSayi = -1;
            // yanıltıcı balon (sistem 14): yaklaşınca sandığı şey asıl şeye döner
            if (izlenen.sanilan != null) cocuk.SimgeDegis(izlenen.niyetSimge, izlenen.niyetRenk);
            float olcek = Mathf.Clamp((cocuk.KalanSure - 0.3f) / Mathf.Max(1f, izlenen.agirCekim - 0.8f), 0.02f, 1f);
            cocuk.Yavasla(olcek, 0.8f);
            Hayvan.HepsiYavasla(Hayvan.AgirOlcek, 0.8f); // kedi de ağır çekimde (2026-12-15)
            // kollar yalnız kırılacak bir şeye uzanırken öne açılır (priz, kedi: eller serbest)
            if (Etkilesimli.Bul(izlenen.hedef) is SurukleEsya hs && hs.kirilgan) cocuk.KollariUzat(true);
            Efekt(1f);
            Ses.Cal(Ses.Tur.AgirCekim, 0.9f);
        }

        /// Bırakılan eşya bu durumun bir sonucunu doğurabilir mi (hedefin kendisi ya da bir geçişin eşyası)?
        bool Ilgili(SurukleEsya e)
        {
            if (izlenen == null || e == null) return false;
            if (e.kimlik == izlenen.hedef) return true;
            foreach (var g in izlenen.gecisler)
                if (string.IsNullOrEmpty(g.esya) || g.esya == e.kimlik) return true;
            return false;
        }

        /// Donmadayken ilgili eşya bırakıldı: duruluncaya dek beklenir (sonuç doğarsa geçiş zaten uygulanır).
        void EsyaBirakildi(SurukleEsya e)
        {
            if (!agirAktif || !Ilgili(e)) return;
            bekleyen = e; bekleSure = 1.2f; duraklat = true;
        }

        /// Bırakılan eşya durdu ve bir sonuç doğurmadı: donma sürer.
        void Duruldu() { duraklat = false; bekleyen = null; }

        /// Yanlış hamlenin kazası hemen: çocuk çözülür, balonu sallanır; hayvan oyuncağa koşacak kadar beklenir, sonra kaza.
        /// Bu arada yeni hamle sayılmaz (durum boşalır, eşyalar kilitlenir).
        void HemenKaza(string k)
        {
            AgirBitir(); IpucuKapat(); Kilitle();
            durum = null;
            cocuk.Dur(); cocuk.BalonSalla();
            Tween.Delay(this, 0.9f, t => { if (t.aktif) t.KazaYap(k); });
        }

        /// Çocuk ekranda değilse ekranın üstünde kalan süre ve yön oku (kamera kendiliğinden dönmez, 2026-12-15).
        void KadrajDisi()
        {
            var k = Mekanik.Kamera; if (k == null) return;
            var v = k.WorldToViewportPoint(cocuk.transform.position + Vector3.up * 0.6f);
            bool gorunur = v.z > 0f && v.x > 0.04f && v.x < 0.96f && v.y > 0.04f && v.y < 0.96f;
            float yon = v.z > 0f ? v.x - 0.5f : 0.5f - v.x;
            KadrajDisiSayac.Guncelle(gorunur, kalanSaniye, yon);
        }

        void AgirBitir(bool hemen = false)
        {
            KadrajDisiSayac.Gizle();
            if (!izle && !agirAktif) return;
            if (agirAktif) { cocuk.Yavasla(1f, hemen ? 0f : 0.25f); cocuk.GeriSayim(0); Hayvan.HepsiYavasla(1f, hemen ? 0f : 0.25f); }
            izle = agirAktif = duraklat = false; izlenen = null; bekleyen = null;
            Efekt(0f, hemen);
        }

        void Efekt(float agirlik, bool hemen = false)
        {
            if (agirCekimEfekti == null) return;
            efektTw.Stop();
            if (hemen) { agirCekimEfekti.weight = agirlik; return; }
            efektTw = Tween.Custom(this, agirCekimEfekti.weight, agirlik, 0.3f, (t, w) => t.agirCekimEfekti.weight = w, useUnscaledTime: true);
        }

        void OlayGeldi(Olay o)
        {
            if (!aktif) return;
            Hatirla(o);
            if (OgretimBekliyor && o.tur == OlayTuru.Alindi) OgretimBit();
            IpucuAdimiBittiMi();
            if (durum != null)
            {
                foreach (var g in durum.gecisler)
                {
                    if (g.olay != o.tur || !Uyar(g.esya, o.esya) || !Uyar(g.yer, o.yer)) continue;
                    if (g.erken) { Erken(durum); return; }
                    if (g.sonuc == Sonuc.Kaza && (g.olay == OlayTuru.Konuldu || g.olay == OlayTuru.Dokunuldu))
                    {
                        // yanlış yer / yanlış dokunuş: kaza hemen değil; oyuncu düzeltebilir, düzeltmezse çocuk varınca / sayaç bitince olur
                        // öğretim seviyelerinde (g.bekler, 2026-12-15) ağır çekimde de beklenir: balon sallanır, eşya geri alınabilir
                        if (g.hemen || (agirAktif && !g.bekler)) { HemenKaza(g.kaza); return; } // donmadaysa ya da 'hemen' ise sonuç hemen oynar
                        bekleyenKaza = g.kaza; bekleyenEsya = o.esya; bekleyenBekler = g.bekler;
                        cocuk.BalonSalla();
                        if (o.tur == OlayTuru.Konuldu) HedefYerDegisti(o);
                        return;
                    }
                    Uygula(g); return;
                }
                // düzeltti: eşyayı geri aldı ya da aynı nesneye yeniden dokunup eski haline getirdi
                if (o.esya == bekleyenEsya && (o.tur == OlayTuru.Alindi || o.tur == OlayTuru.Dokunuldu)) bekleyenKaza = bekleyenEsya = null;
                if (o.tur == OlayTuru.Konuldu) HedefYerDegisti(o);
            }
            if (o.tur == OlayTuru.Kirildi) Kirildi(o.esya);
        }

        /// Çocuğun hedefi başka yere kondu: ağır çekim öncesiyse çocuk yeni yerine yönelir (donmadayken bekler).
        void HedefYerDegisti(Olay o)
        {
            if (durum == null || o.esya != durum.hedef || agirAktif) return;
            var h = Etkilesimli.Bul(durum.hedef);
            if (h != null && cocuk.Yuruyor) Yola(durum, h);
        }

        /// Kırılma: çözümle ilgili eşya (hedef ya da bir geçişin eşyası) kırılırsa kaza; ilgisizse yalnız hasar (Temiz ev yıldızı gider).
        void Kirildi(string esya)
        {
            bool ilgili = durum != null && (esya == durum.hedef || System.Array.Exists(durum.gecisler, g => g.esya == esya));
            if (ilgili && Veri.KazaBul("kirildi") != null) { KazaYap("kirildi"); return; }
            HasarSayisi++;
            HasarOldu?.Invoke(HasarSayisi);
        }

        /// Çözümle ilgisiz bir eşya kırıldı (toplam hasar sayısı).
        public event Action<int> HasarOldu;

        /// Çocuğa verilmek üzere bırakılan eşyaya tepkisi (telefon testi 3, 2026-12-14: almadığı eşyada da "Aldı!" yazıyordu):
        /// 1 = alır (bu durumda çocuğa verilmesinin bir sonucu var: başarı, sonraki plan, kaza, erken), -1 = istemez (fırlatır),
        /// 0 = tepkisiz (bölüm oynanmıyor ya da plan değişirken).
        public int CocukTepkisi(string esya)
        {
            if (!aktif || durum == null) return 0;
            foreach (var g in durum.gecisler)
                if (g.olay == OlayTuru.Konuldu && g.yer == "cocuk" && Uyar(g.esya, esya)) return 1;
            // ilgi etiketi (2026-12-14): isteğine uyan ama işe yaramayan eşyaya merakla bakar, reddetmez
            return IlgiEtiketleri.Uyar(esya, durum.istek) ? 2 : -1;
        }

        static bool Uyar(string beklenen, string gelen) => string.IsNullOrEmpty(beklenen) || beklenen == gelen;

        void Uygula(Gecis g)
        {
            if (g.gizli) gizli = true;
            if (g.sonuc == Sonuc.Basari) BasariYeriniKaydet(g);
            if (g.bitis != null && !string.IsNullOrEmpty(g.bitis.turkce)) BasariYazisi = g.bitis; // zincirde önceki adımın yolu da taşınır
            if (g.karartir) { Bedel = Karanlik = true; Karart(); }
            if (g.bedel) Bedel = true;
            if (g.karartir || g.bedel) { if (!string.IsNullOrEmpty(g.bedelEsya)) BedelEsya = g.bedelEsya; if (g.bedelSimge != null) BedelSimge = g.bedelSimge; }
            IpucuKapat();
            AgirBitir();
            switch (g.sonuc)
            {
                case Sonuc.SonrakiDurum:
                    {
                        // tepki (2026-12-14): hedefi elinden alındıysa somurtur (bazen kısacık ağlar), eline bir şey verildiyse heyecanlanır,
                        // başka engelde başını sallar; sonra yeni planına geçer
                        bool uzgun = durum != null && g.esya == durum.hedef && g.yer != "cocuk";
                        bool verildi = g.olay == OlayTuru.Konuldu && g.yer == "cocuk";
                        durum = null; // tepki süresince yeni hamle beklenmez
                        cocuk.Bozuldu(uzgun, verildi);
                        // takas (2026-12-14): verilen eşyayı gidip alır (elindekini bırakır), sonra yeni planına geçer
                        if (g.alir && verildi && Etkilesimli.Bul(g.esya) is SurukleEsya ver) { AlipDevam(ver, g.sonraki); break; }
                        Tween.Delay(this, 1.4f, t => { if (t.aktif) t.DurumaGir(g.sonraki); });
                        break;
                    }
                case Sonuc.Basari when g.alir && Etkilesimli.Bul(g.esya) is SurukleEsya al:
                    GidipAl(al);
                    break;
                case Sonuc.Basari:
                    aktif = false; durum = null; Kilitle();
                    if (evKamerasi != null) evKamerasi.SonucOdak(true); // çocuk kadrajda: tepkisi görülsün
                    cocuk.Saskin();
                    cocuk.ElindekiniAt();
                    Tween.Delay(this, 0.9f, t => { t.cocuk.Sevin(); t.Kutlayip(); });
                    break;
                case Sonuc.Kaza:
                    KazaYap(g.kaza);
                    break;
            }
        }

        /// Takas: çocuk verilen eşyayı alır (eşya kilitlenir, oyuncu geri alamaz), elindekini bırakır; sonra yeni durum.
        void AlipDevam(SurukleEsya e, string sonraki)
        {
            e.kilitli = true;
            Tween.Delay(this, 0.9f, t =>
            {
                if (!t.aktif) return;
                t.cocuk.ElindekiniAt();
                var nokta = e.Yaklasma(t.cocuk.transform.position, e.yaricap + 0.2f);
                Sequence s = (new Vector2(nokta.x - t.cocuk.transform.position.x, nokta.z - t.cocuk.transform.position.z)).sqrMagnitude > 0.04f
                    ? t.cocuk.Yuru(nokta, 0f, true) : Sequence.Create().ChainDelay(0.05f);
                s.ChainCallback(() => t.cocuk.Al(e, () => { if (t.aktif) t.DurumaGir(sonraki); }, saril: false));
            });
        }

        /// Çocuk verilen eşyayı görür ("?"), çatalı bırakır, eşyaya koşar ve alır (büyükse kucaklar); başarı alınca gelir.
        /// Oyuncu artık eşyayı geri alamaz (verdi, vazgeçemez).
        void GidipAl(SurukleEsya e)
        {
            aktif = false; durum = null; Kilitle();
            e.kilitli = true;
            if (evKamerasi != null) evKamerasi.SonucOdak(true);
            cocuk.Heyecanlan(); // sevdiği şey geldi
            cocuk.ilgiHedef = e.transform;
            Tween.Delay(this, 0.9f, t =>
            {
                t.cocuk.ElindekiniAt();
                t.cocuk.BalonGizle();
                var hedef = e.transform.position;
                // eşyanın önüne, kollarının yetişeceği yere durur (eşyanın yarıçapı + gövde payı)
                var nokta = e.Yaklasma(t.cocuk.transform.position, e.yaricap + 0.2f);
                Sequence s = (new Vector2(nokta.x - t.cocuk.transform.position.x, nokta.z - t.cocuk.transform.position.z)).sqrMagnitude > 0.04f
                    ? t.cocuk.Yuru(nokta, 0f, true) : Sequence.Create().ChainDelay(0.05f);
                s.ChainCallback(() =>
                {
                    // alır (çömelir, uzanır, kavrar, kalkar); sonra kameraya döner (sarılma görülsün), kıkırdar; bitiş paneli biraz sonra
                    t.cocuk.Al(e, () =>
                    {
                        if (e.TryGetComponent<IVarisTepkisi>(out var at)) at.CocukVardi(); // alınca açılan eşya (hediye paketi, kargo kutusu)
                        var k = Camera.main; if (k != null) t.cocuk.BakDon(k.transform.position);
                        Tween.Delay(t, 0.35f, u => u.cocuk.Sevin()); // küçük eşyada sevinç, kucakta sarılıp kıkırdar
                        Tween.Delay(t, 1.6f, u => u.Kutlayip());
                    });
                });
            });
        }

        /// Öğretim bu girişte gösterilmez (seviye önceden bitirilmiş): çocuk beklemez.
        public void OgretimAtla() { if (OgretimBekliyor) OgretimBit(); }

        /// Öğretim bitti (oyuncu ilk kez bir eşyayı tuttu): el animasyonu kapanır; çocuk bekliyorsa yoluna döner, ağır çekim başlar.
        void OgretimBit()
        {
            OgretimBekliyor = false;
            OgretimBitti?.Invoke();
            if (!ogretimDurdu) return;
            ogretimDurdu = false;
            var d = durum; var h = d != null ? Etkilesimli.Bul(d.hedef) : null;
            if (h != null) Yola(d, h);
        }

        /// Şu anki adımın yazılı ipucu (ipucu kullanılmış sayılmaz; takılınca kendiliğinden gösterilir, 2026-12-15). Yoksa null.
        public string IpucuMetni()
        {
            if (!aktif || durum == null) return null;
            var adimlar = Adimlar(durum);
            if (adimlar.Length == 0) return null;
            int n = adimlar.Length - 1;
            for (int i = 0; i < adimlar.Length; i++) if (!AdimTamam(adimlar[i])) { n = i; break; }
            var yz = adimlar[n].yazi;
            return yz != null && !string.IsNullOrEmpty(yz.turkce) ? yz.ToString() : null;
        }

        /// Başarı: seviyede kutlama (sistem 17, Seviye 40 finali) varsa önce o oynar, sonra bitiş panosu. Yalnız başarı anında arar.
        // ---------------- başarı hissi (grup C, 2026-12-15) ----------------
        Vector3 basariYeri; Transform basariEsya; bool basariVar;

        void BasariYeriniKaydet(Gecis g)
        {
            var be = Etkilesimli.Bul(g.esya);
            var by = string.IsNullOrEmpty(g.yer) || g.yer == "cocuk" ? null : Etkilesimli.Bul(g.yer);
            var bh = durum != null ? Etkilesimli.Bul(durum.hedef) : null;
            basariEsya = be != null ? be.transform : bh != null ? bh.transform : null;
            basariYeri = by != null ? by.transform.position : be != null ? be.transform.position : bh != null ? bh.transform.position : cocuk.transform.position;
            basariVar = true;
        }

        /// Başarı dünyada kutlanır: çözüm yerinde ışıltı ve 3B ses, çocuğun başında kalp; ilk 10 seviyede çocuk eşyayla kısa oynar.
        float BasariHissi()
        {
            if (!basariVar) { basariYeri = cocuk.transform.position; basariEsya = null; }
            basariVar = false;
            KazaHissi.Isilti(basariYeri);
            var ay = ArayuzAyarlari.Ornek;
            if (ay != null && ay.kalp != null)
            {
                cocuk.Niyet(ay.kalp, new Color(0.80f, 0.36f, 0.32f));
                Tween.Delay(this, 1.6f, t => t.cocuk.BalonGizle());
            }
            if (evKamerasi != null) evKamerasi.Ittir(1.12f, 0.6f, 1.6f, 0.8f); // yumuşak itme (sarsıntı kaza hissi veriyordu)
            return KazaHissi.Oyna(Veri != null ? Veri.name : null, cocuk, basariEsya, basariYeri, this);
        }

        void Kutlayip()
        {
            float ek = BasariHissi();
            foreach (var k in bolumKok.GetComponentsInChildren<IBasariKutlamasi>()) ek = Mathf.Max(ek, k.Kutla(cocuk));
            if (ek <= 0f) { Basarildi?.Invoke(Yildiz()); return; }
            Tween.Delay(this, ek, t => t.Basarildi?.Invoke(t.Yildiz()));
        }

        int Yildiz()
        {
            int y = 1;
            if (!IpucuKullanildi) y++; // önceki denemelerdeki ipucu da sayılır
            if (kazaSayisi == 0 && HasarSayisi == 0 && !Bedel) y++; // Temiz ev: kaza yok, kırık yok, ev karanlıkta değil
            if (gizli) y++;
            return Mathf.Clamp(y, 1, 3);
        }

        // ---------------- komik kaza ----------------
        void KazaYap(string id)
        {
            AgirBitir(hemen: true);
            aktif = false; durum = null; Kilitle(); IpucuKapat();
            if (evKamerasi != null) evKamerasi.SonucOdak(true); // kaza kadrajda olsun
            var k = Veri.KazaBul(id);
            if (k == null) { Debug.LogError($"[Bölüm] kaza yok: {id}"); return; }
            kazaSayisi++;
            var kirilan = Etkilesimli.Bul(k.kirilan) as SurukleEsya;
            var hedef = Etkilesimli.Bul(string.IsNullOrEmpty(k.nereye) ? k.kirilan : k.nereye);
            var c = cocuk.transform;
            // taşı (2026-12-14): çocuk tabureyi/kutuyu alır, hedefin önüne taşıyıp koyar, üstüne tırmanır; sonra kaza
            var tasinan = !string.IsNullOrEmpty(k.tasi) ? Etkilesimli.Bul(k.tasi) as SurukleEsya : null;
            if (tasinan != null && (!tasinan.gameObject.activeInHierarchy || tasinan.kirikMi || tasinan.Tutuluyor || tasinan.kilitli
                                    || tasinan.transform.position.y > 0.35f)) tasinan = null; // yüksekte/kapalıda: zaten oradan tırmanır
            if (tasinan != null) { TasiyipKaza(k, tasinan, kirilan, hedef); return; }
            KazaOnAdim(k, kirilan, hedef);
        }

        /// Kazanın ön adımları (2026-12-14): önce bir eşyayı alır (Kaza.alip: bagetler), önce bir yere uğrar (Kaza.once: çamura zıplar).
        void KazaOnAdim(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var alinan = !string.IsNullOrEmpty(k.alip) ? Etkilesimli.Bul(k.alip) as SurukleEsya : null;
            if (alinan != null && (!alinan.gameObject.activeInHierarchy || alinan.kirikMi || alinan.Tutuluyor || alinan.kilitli
                                   || alinan.transform.position.y > 0.6f)) alinan = null; // ulaşılmaz: eli boş gider
            if (alinan != null)
            {
                alinan.kilitli = true; alinan.Suruklenebilir = false;
                var an = alinan.Yaklasma(c.position, alinan.yaricap + 0.2f);
                var yol = new Vector2(an.x - c.position.x, an.z - c.position.z).sqrMagnitude > 0.04f ? cocuk.Yuru(an, 0f, true) : Sequence.Create().ChainDelay(0.05f);
                yol.ChainCallback(this, t => t.cocuk.Al(alinan, () => t.KazaOnce(k, kirilan, hedef), saril: false));
                return;
            }
            KazaOnce(k, kirilan, hedef);
        }

        void KazaOnce(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var once = !string.IsNullOrEmpty(k.once) ? Etkilesimli.Bul(k.once) : null;
            if (once != null)
            {
                var p = once.transform.position; p.y = 0f;
                float s = Mathf.Max(0.1f, Vector3.Distance(c.position, p) / kazaHizi);
                cocuk.Yuru(p, s, true).ChainCallback(this, t =>
                {
                    t.cocuk.Zipla(0.5f);
                    Parcacik.Sac(p + Vector3.up * 0.1f, t.tozRengi * 0.6f, 10, 0.6f);
                    Ses.Cal3B(Ses.Tur.Zipla, p, 0.8f, 0.8f, 12f);
                    if (once is IVarisTepkisi vt) vt.CocukVardi();
                    Tween.Delay(t, 0.9f, u => u.KazaKos(k, kirilan, hedef));
                });
                return;
            }
            KazaKos(k, kirilan, hedef);
        }

        void KazaKos(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var nokta = hedef != null ? hedef.Yaklasma(c.position, k.yaklasma) : c.position;
            float sure = Vector3.Distance(c.position, nokta) / kazaHizi;
            if (!string.IsNullOrEmpty(k.kirilan)) cocuk.KollariUzat(true, 0.15f);
            if (k.tirmanYeri != Vector3.zero)
            {
                // tırmanış (2026-12-14): basamağın (kitaplığın alt dolabı, yatak) üstüne çıkar, hedefe uzanır; sonra kaza
                var hp = hedef != null ? hedef.transform.position : k.tirmanYeri + c.forward;
                cocuk.Yuru(nokta, sure).ChainCallback(this, t => t.cocuk.Tirman(k.tirmanYeri, hp).ChainCallback(t, u =>
                {
                    u.cocuk.Uzan(hp);
                    Tween.Delay(u, 0.7f, v => v.KazaAni(k, kirilan, hedef));
                }));
                return;
            }
            cocuk.Yuru(nokta, sure).ChainCallback(() => KazaAni(k, kirilan, hedef));
        }

        /// Taşıyan kaza: eşyaya koşar, kucaklar (sarılmadan), hedefin önüne yürür, eşyayı önüne koyar, üstüne tırmanır, kaza oynar.
        void TasiyipKaza(Kaza k, SurukleEsya tas, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            cocuk.KollariUzat(false, 0.1f);
            cocuk.ElindekiniAt(); // elindeki (ör. ördek) yere düşer; iki eliyle taşıyacak
            var alNokta = tas.Yaklasma(c.position, tas.yaricap + 0.2f);
            var yol = new Vector2(alNokta.x - c.position.x, alNokta.z - c.position.z).sqrMagnitude > 0.04f
                ? cocuk.Yuru(alNokta, 0f, true) : Sequence.Create().ChainDelay(0.05f);
            yol.ChainCallback(this, t => t.cocuk.Al(tas, () => t.TasiVeTirman(k, tas, kirilan, hedef), saril: false));
        }

        void TasiVeTirman(Kaza k, SurukleEsya tas, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            var hp = hedef != null ? hedef.transform.position : c.position - c.forward;
            var koy = hedef != null ? hedef.Yaklasma(c.position, k.yaklasma) : new Vector3(c.position.x, 0f, c.position.z) - c.forward * 0.4f;
            var geri = koy - new Vector3(hp.x, 0f, hp.z); geri.y = 0f;
            geri = geri.sqrMagnitude > 0.0001f ? geri.normalized : c.forward;
            koy = BosaIt(koy, geri, tas); // tabure mobilyanın içine girmesin (2026-12-14: iç içe geçme yok; ör. klozetin gövdesi)
            var dur = koy + geri * (tas.yaricap + 0.32f); // taburenin arkasında durur, önüne koyar
            cocuk.Yuru(dur, 0f).ChainCallback(this, t =>
            {
                t.cocuk.BakDon(koy);
                t.cocuk.ElindekiniSal();
                tas.YereKoy(koy, 0.4f);
                Tween.Delay(t, 0.5f, u =>
                {
                    var ust = new Vector3(koy.x, tas.UstYukseklik(), koy.z);
                    u.cocuk.Tirman(ust, hp).ChainCallback(u, v => v.KazaAni(k, kirilan, hedef));
                });
            });
        }

        static readonly Collider[] bosTampon = new Collider[16];

        /// Taşınan eşyanın (tabure) konacağı yer doluysa (mobilya gövdesi) 'geri' yönünde 5 cm'lik adımlarla boş yere iter (en çok 0,6 m).
        static Vector3 BosaIt(Vector3 koy, Vector3 geri, SurukleEsya tas)
        {
            var c = tas.GetComponent<Collider>(); if (c == null) return koy;
            var yari = c.bounds.extents * 0.95f;
            for (int i = 0; i <= 12; i++)
            {
                var p = koy + geri * (i * 0.05f);
                int n = Physics.OverlapBoxNonAlloc(p + Vector3.up * (yari.y + 0.02f), yari, bosTampon, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
                bool dolu = false;
                for (int k = 0; k < n && !dolu; k++)
                {
                    var o = bosTampon[k];
                    if (o.bounds.max.y < 0.08f || o.transform.IsChildOf(tas.transform)) continue;
                    if (o.GetComponentInParent<SurukleEsya>() != null || o.GetComponentInParent<Cocuk>() != null || o.GetComponentInParent<Hayvan>() != null) continue;
                    dolu = true;
                }
                if (!dolu) return p;
            }
            return koy;
        }

        /// Kazanın kendisi (çocuk yerine vardı): zıplar, efekt, eşya fırlar ya da toz kalkar; sonra kaza panosu.
        void KazaAni(Kaza k, SurukleEsya kirilan, Etkilesimli hedef)
        {
            var c = cocuk.transform;
            {
                cocuk.BalonGizle();
                cocuk.Zipla(0.5f);
                KazaEfektiYap(k, hedef);
                SonKazaTuru = KazaHissi.TurBul(k);
                // yazıda ne oluyorsa görünür (2026-12-15): minder uçar, kedi sıçrar, pudra/un bulutu, buhar, köpük...
                bool ozelEfekt = KazaHissi.Oynat(SonKazaTuru, bolumKok, c.position, hedef != null ? hedef.transform.position : c.position, this);
                Tepki(k.tetik)?.CocukVardi();
                // abajur şapka (2026-12-14): kırılacak eşya önce çocuğun başına çıkar, bir an orada sallanır, sonra düşer
                bool bas = k.basina && kirilan != null && kirilan.gameObject.activeInHierarchy && cocuk.bas != null;
                if (bas)
                {
                    kirilan.YereKoy(kirilan.transform.position, 0.01f);
                    var ust = cocuk.bas.position + Vector3.up * 0.12f;
                    Tween.Position(kirilan.transform, ust, 0.35f, Ease.OutBack);
                    Tween.Delay(this, 0.4f, t => { if (t.cocuk.bas != null) Tween.ShakeLocalRotation(kirilan.transform, new Vector3(0, 0, 14f), 0.6f, 8); Ses.Cal3B(Ses.Tur.Kikir, t.cocuk.SesKonumu, 0.9f, 1f, 12f); });
                }
                Tween.Delay(this, bas ? 1.1f : 0.3f, t =>
                {
                    if (kirilan != null && kirilan.gameObject.activeInHierarchy)
                    {
                        var it = kirilan.transform.position - c.position; it.y = 0;
                        kirilan.Firlat(it.normalized * 2.2f + Vector3.up * 4.2f, () => t.KazaSonu(k));
                    }
                    else
                    {
                        // kırılacak eşya yoksa toz kalkar; eşya zaten kırıldıysa yalnız kıkırdar
                        if (string.IsNullOrEmpty(k.kirilan) && k.efekt == KazaEfekti.Yok && !ozelEfekt) { Parcacik.Sac(c.position + Vector3.up * 0.3f, t.tozRengi, 12, 0.8f); Ses.Cal3B(Ses.Tur.Kaza, c.position, 1f, 1f, 22f); }
                        t.KazaSonu(k);
                    }
                });
            }
        }

        void KazaEfektiYap(Kaza k, Etkilesimli hedef)
        {
            switch (k.efekt)
            {
                case KazaEfekti.Sigorta:
                    {
                        // pıt! kıvılcım, sigorta atar, ev kararır (kimse incinmez)
                        var p = hedef != null ? hedef.transform.position : cocuk.transform.position + Vector3.up * 0.4f;
                        Parcacik.Sac(p, new Color(1f, 0.86f, 0.35f), 10, 0.5f);
                        Ses.Cal3B(Ses.Tur.Sigorta, p, 1f, 1f, 18f);
                        Tween.Delay(this, 0.25f, t => t.Karart());
                        break;
                    }
                case KazaEfekti.KediKabarir:
                    // kırılma yok: kedi tıslar, tüyleri kabarır, birkaç tüy uçuşur (çatırtı/keçe parçası değil)
                    foreach (var hv in bolumKok.GetComponentsInChildren<Hayvan>())
                    {
                        hv.Kabar();
                        Parcacik.Sac(hv.transform.position + Vector3.up * 0.25f, new Color(0.93f, 0.55f, 0.30f), 5, 0.35f);
                    }
                    break;
            }
        }

        /// Son kazanın türü (kaza panosu sesi).
        public KazaHissi.Tur SonKazaTuru { get; private set; }
        bool dondu; float donmaOnce = 1f;
        void ZamaniCoz() { if (!dondu) return; dondu = false; if (Time.timeScale == 0f) Time.timeScale = donmaOnce > 0f ? donmaOnce : 1f; }
        void OnDisable() { ZamaniCoz(); }

        void KazaSonu(Kaza k)
        {
            if (k.efekt != KazaEfekti.Cizim && Ayarlar.Sarsinti > 0f) Tween.ShakeLocalPosition(bolumKok, new Vector3(0.08f, 0.06f, 0.08f), 0.4f, 16); // çizimde kırılma hissi yok
            cocuk.Kutla(); // yaramazlık oldu: alkış, heyecan ya da kıkırdama
            // yakın plan ve "fotoğraf" (2026-12-15): kamera çocuğa 0,6 sn yaklaşır, kare donar (fotoğraf çekilir), sonra pano
            if (evKamerasi != null) { evKamerasi.SonucOdak(true); evKamerasi.Ittir(1.3f, 0.35f, 0.9f, 0.6f); }
            Tween.Delay(this, 0.75f, t =>
            {
                KazaHissi.FotoCek();
                Ses.Cal(Ses.Tur.Tik, 0.9f, 0.55f); // deklanşör
                if (!t.dondu) { t.dondu = true; t.donmaOnce = Time.timeScale; Time.timeScale = 0f; }
                Tween.Delay(t, 0.4f, u => { u.ZamaniCoz(); u.KazaOldu?.Invoke(k); }, useUnscaledTime: true);
            });
        }

        /// Kimliği verilen nesnenin varış tepkisi (nesnenin kendisi ya da üstündeki bileşen); yoksa null.
        static IVarisTepkisi Tepki(string kimlik)
        {
            var e = Etkilesimli.Bul(kimlik);
            if (e == null) return null;
            return e is IVarisTepkisi v ? v : e.GetComponent<IVarisTepkisi>();
        }

        // ---------------- sakla-ara (sistem 7, Bölüm 2, 2026-12-14) ----------------
        // Çocuk arama yerlerini sırayla gezer: her yerde balonda o yerin simgesi, hareketi (eğilip altına bakar, uzanır); eşya o yerin
        // yakınındaysa bulur (bulunca kazası). Liste bitince etrafına bakar: eşya açıktaysa (kapalı kapta / aklına gelmeyen yerde değil,
        // oyuncunun elinde değil) görür ve alır (yüksekteyse tabureyle tırmanır); yoksa vazgeçer, somurtur: başarı.
        // Oyuncu arama sürerken eşyayı başka yere (ör. az önce bakılan yere) taşıyabilir: her yerde o anki konum yoklanır.
        void AramaAdimi(Durum d, int i)
        {
            if (!aktif || durum != d) return;
            if (i >= d.arama.Length) { AramaSonu(d); return; }
            var a = d.arama[i];
            var yer = Etkilesimli.Bul(a.yer);
            if (yer == null) { AramaAdimi(d, i + 1); return; }
            cocuk.Niyet(a.simge != null ? a.simge : d.niyetSimge, d.niyetRenk);
            cocuk.ilgiHedef = yer.transform;
            var nokta = yer.Yaklasma(cocuk.transform.position, a.yaklasma);
            cocuk.Yuru(nokta, 0f, d.kosar, d.hizCarpani).ChainCallback(this, t =>
            {
                if (!t.aktif || t.durum != d) return;
                float s = t.cocuk.Eylem(a.hareket, yer.transform.position);
                Tween.Delay(t, Mathf.Max(0.9f, s * 0.6f), u =>
                {
                    if (!u.aktif || u.durum != d) return;
                    if (u.AramadaBuldu(d, a, yer.transform.position)) { u.AramaBuldu(d); return; }
                    Tween.Delay(u, Mathf.Max(0.3f, s * 0.4f), w => w.AramaAdimi(d, i + 1));
                });
            });
        }

        /// Aranan eşya gizli mi (aklına gelmeyen yerde, kapalı kapta ya da oyuncunun elinde)?
        bool Gizlide(Durum d, SurukleEsya e)
        {
            if (e == null || e.kirikMi || !e.gameObject.activeInHierarchy || e.Tutuluyor || e.kilitli) return true;
            return d.saklanma != null && sonYer.TryGetValue(d.aranan, out var y) && System.Array.IndexOf(d.saklanma, y) >= 0;
        }

        bool AramadaBuldu(Durum d, AramaAdim a, Vector3 yer)
        {
            var e = Etkilesimli.Bul(d.aranan) as SurukleEsya;
            if (Gizlide(d, e)) return false;
            var f = e.transform.position - yer; f.y = 0f;
            return f.magnitude <= a.yaricap;
        }

        void AramaBuldu(Durum d)
        {
            var e = Etkilesimli.Bul(d.aranan) as SurukleEsya;
            bool yuksek = e != null && e.transform.position.y >= SurukleEsya.YetismeYuksekligi - 0.2f && !string.IsNullOrEmpty(d.buluncaYuksek);
            cocuk.Heyecanlan();
            var k = yuksek ? d.buluncaYuksek : d.bulunca;
            Tween.Delay(this, 0.7f, t => { if (t.aktif && t.durum == d) t.KazaYap(k); });
        }

        /// Liste bitti: son kez etrafına bakar; görürse alır, göremezse vazgeçer (başarı).
        void AramaSonu(Durum d)
        {
            cocuk.ilgiHedef = null;
            cocuk.Hareket("EtrafaBak", 0.2f);
            Tween.Delay(this, 1.6f, t =>
            {
                if (!t.aktif || t.durum != d) return;
                var e = Etkilesimli.Bul(d.aranan) as SurukleEsya;
                if (!t.Gizlide(d, e)) { t.AramaBuldu(d); return; }
                // anne geliyorsa: bulamadı, somurtup kanepede bekler; başarıyı annenin gelişi verir
                if (t.anneAktif)
                {
                    t.cocuk.BalonGizle(); t.cocuk.Hareket("Somurt", 0.2f);
                    Ses.Cal3B(Ses.Tur.CocukRet, t.cocuk.SesKonumu, 0.7f, 0.98f, 10f);
                    return;
                }
                // bulamadı: somurtur, omuz silker; bölüm biter
                t.aktif = false; t.durum = null; t.Kilitle(); t.IpucuKapat();
                if (t.evKamerasi != null) t.evKamerasi.SonucOdak(true);
                t.cocuk.BalonGizle();
                t.cocuk.Hareket("Somurt", 0.2f);
                Ses.Cal3B(Ses.Tur.CocukRet, t.cocuk.SesKonumu, 0.7f, 0.98f, 10f);
                if (d.bitis != null && !string.IsNullOrEmpty(d.bitis.turkce)) t.BasariYazisi = d.bitis;
                Tween.Delay(t, 1.8f, u => u.Kutlayip());
            });
        }

        // ---------------- ipucu ----------------
        /// Bir kademe ipucu verir; verilemezse (son kademe ya da oyun yok) false.
        public bool IpucuVer()
        {
            if (!aktif || durum == null) return false;
            // adım listesi (2026-12-13): tamamlanmamış ilk adım; adım değişince kademe baştan
            var adimlar = Adimlar(durum);
            int n = adimlar.Length - 1;
            for (int i = 0; i < adimlar.Length; i++) if (!AdimTamam(adimlar[i])) { n = i; break; }
            if (n != ipucuAdim) { IpucuKapat(); ipucuKademe = 0; ipucuAdim = n; }
            var yz = adimlar[n].yazi;
            IpucuYazisi = yz != null && !string.IsNullOrEmpty(yz.turkce) ? yz.ToString() : null;
            if (ipucuKademe >= 3) return false;
            var esya = IpucuEsyasi(adimlar[n].esya);
            // eşya kapalı bir çekmecede / dolapta / kutudaysa önce onun kapağı parlar
            if (esya is SurukleEsya se && Kabi(se) is Etkilesimli kap) esya = kap;
            var yer = Etkilesimli.Bul(adimlar[n].yer);
            if (esya == null && yer == null) return false;
            // tek basışta tam ipucu (2026-12-13 telefon testi: kademeli ipucu anlaşılmıyordu, her basış hak yiyor sanılıyordu):
            // eşya + gideceği yer parlar, aralarında noktalı yol akar. Adım değişince sıradaki adım yine tek basışta, ücretsiz.
            ipucuKademe = 3; ipucuKullanildi = true;
            cocuk.BalonSalla();
            if (esya != null) Parlat(esya);
            if (yer != null) Parlat(yer);
            if (esya != null && yer != null) YolGoster(esya.transform.position + Vector3.up * 0.4f, yer.transform.position + Vector3.up * 0.15f);
            return true;
        }

        static IpucuAdim[] Adimlar(Durum d) =>
            d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0 ? d.ipucuAdimlari : new[] { new IpucuAdim(d.ipucuEsya, d.ipucuYer, d.ipucuYazisi) };

        /// Son verilen ipucunun yazısı (seviyeye özel; yoksa null → genel yazı).
        public string IpucuYazisi { get; private set; }

        /// Adım yapıldı mı: eşya (ya da seçeneklerinden biri) o yerde, yuva dolu ya da yer bir kilitse açık.
        public bool AdimTamam(IpucuAdim a)
        {
            // dokunma adımı (2026-12-15): kapak/kutu açıldıysa ya da alet çalıştıysa yapılmış sayılır; sonraki adım parlar
            // (Seviye 39: kutu açılınca şalter; Seviye 17: yemlikten sonra bölme)
            if (string.IsNullOrEmpty(a.yer))
            {
                if (string.IsNullOrEmpty(a.esya)) return false;
                foreach (var alt in a.esya.Split('|'))
                {
                    if (!sonDurum.TryGetValue(alt, out var ds)) continue;
                    // kapanınca saklayan kap (sandık, dolap: kapaliYer dolu) için adım "kapat"tır; öbürleri için "aç/çalıştır"
                    if (Etkilesimli.Bul(alt) is Acilir ac && !string.IsNullOrEmpty(ac.kapaliYer)) { if (ds == "kapali") return true; continue; }
                    if (ds == "acik" || ds == "calisti" || ds == "acildi" || ds == "izlendi" || ds == "temizledi") return true;
                }
                return false;
            }
            if (sonDurum.TryGetValue(a.yer, out var st) && st == "acildi") return true;
            var yuva = Etkilesimli.Bul(a.yer) as Yuva;
            if (string.IsNullOrEmpty(a.esya)) return yuva != null && yuva.dolu != null;
            foreach (var alt in a.esya.Split('|'))
            {
                if (sonYer.TryGetValue(alt, out var y) && y == a.yer) return true;
                if (yuva != null && yuva.dolu != null && yuva.dolu.kimlik == alt) return true;
            }
            return false;
        }

        /// İpucu eşyası: seçeneklerden henüz bir yere konmamış ilki; açılmış kutuysa içinden yerine konmamış ilki.
        Etkilesimli IpucuEsyasi(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return null;
            Etkilesimli esya = null;
            foreach (var alt in ad.Split('|'))
            {
                var e = Etkilesimli.Bul(alt); if (e == null) continue;
                if (esya == null) esya = e;
                if (!sonYer.ContainsKey(alt)) { esya = e; break; }
            }
            if (esya is DokunEsya dk && dk.Bitti && dk.icindekiler != null)
                foreach (var k in dk.icindekiler)
                    if (Etkilesimli.Bul(k) is SurukleEsya ic && ic.Suruklenebilir) { esya = ic; break; }
            return esya;
        }

        /// Eşyayı saklayan kapalı kap (çekmece, dolap kapağı, kapaklı kutu); yoksa null. Yalnız ipucu anında (seyrek).
        Etkilesimli Kabi(SurukleEsya e)
        {
            if (!e.kilitli) return null;
            foreach (var a in bolumKok.GetComponentsInChildren<Acilir>()) if (a.Iceriyor(e)) return a;
            foreach (var d in bolumKok.GetComponentsInChildren<DokunEsya>())
                if (!d.acik && d.icindekiler != null && System.Array.IndexOf(d.icindekiler, e.kimlik) >= 0) return d;
            return null;
        }

        /// Gösterilen ipucu adımı yapıldıysa parlamalar söner (bir sonraki basışta sıradaki adım gelir).
        void IpucuAdimiBittiMi()
        {
            if (vurgulu.Count == 0 || durum == null || ipucuAdim < 0) return;
            var a = Adimlar(durum);
            if (ipucuAdim < a.Length && AdimTamam(a[ipucuAdim])) IpucuKapat();
        }

        public int IpucuKademesi => ipucuKademe;
        /// Bu seviyenin önceki denemelerinde (Baştan / Tekrar) ipucu kullanıldı mı: OyunAkisi ayarlar, Kur() silmez (denetim 2026-12-14).
        [System.NonSerialized] public bool oncekiIpucu;
        public bool IpucuKullanildi => ipucuKullanildi || oncekiIpucu;
        public bool Aktif => aktif;
        /// Şu anki durumun kimliği (yoksa null); mekanikler doğru anda açılmak için bakar (YuzSilme).
        public string DurumKimlik => durum != null ? durum.kimlik : null;

        void Parlat(Etkilesimli e) { if (vurgulu.Contains(e)) return; e.Vurgu(true); vurgulu.Add(e); }

        void IpucuKapat()
        {
            foreach (var e in vurgulu) if (e != null) e.Vurgu(false);
            vurgulu.Clear();
            yolTw.Stop();
            foreach (var n in yolNoktalari) if (n != null) n.gameObject.SetActive(false);
        }

        void YolGoster(Vector3 a, Vector3 b)
        {
            yolA = a; yolB = b;
            for (int i = 0; i < yolNoktalari.Length; i++)
            {
                if (yolNoktalari[i] == null)
                {
                    var g = new GameObject("IpucuNoktasi", typeof(MeshFilter), typeof(MeshRenderer));
                    g.transform.SetParent(transform, false);
                    var k = g.AddComponent<Kutu3B>(); k.boyut = Vector3.one * 0.13f; k.kose = 0.5f; k.malzeme = Kutu3B.Malzeme.Plastik;
                    k.renk = new Color(1f, 0.84f, 0.42f); k.Kur();
                    yolNoktalari[i] = g.transform;
                }
                yolNoktalari[i].gameObject.SetActive(true);
            }
            yolTw.Stop();
            yolTw = Tween.Custom(this, 0f, 1f, 1.3f, (t, v) => t.YolGuncelle(v), Ease.Linear, -1);
        }

        void YolGuncelle(float faz)
        {
            var tepe = (yolA + yolB) * 0.5f + Vector3.up * (0.8f + Vector3.Distance(yolA, yolB) * 0.25f);
            int n = yolNoktalari.Length;
            for (int i = 0; i < n; i++)
            {
                float s = Mathf.Repeat((float)i / n + faz, 1f); // noktalar yol boyunca kayar
                var p = Vector3.Lerp(Vector3.Lerp(yolA, tepe, s), Vector3.Lerp(tepe, yolB, s), s);
                var t = yolNoktalari[i]; t.position = p;
                t.localScale = Vector3.one * Mathf.Lerp(0.6f, 1.2f, s);
            }
        }
    }
}
