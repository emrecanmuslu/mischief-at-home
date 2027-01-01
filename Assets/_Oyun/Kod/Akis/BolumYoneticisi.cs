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
    public partial class BolumYoneticisi : MonoBehaviour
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
        readonly Dictionary<string, float> sonDurumZaman = new();
        readonly List<SurukleEsya> esyalar = new();
        readonly List<Etkilesimli> vurgulu = new();
        readonly Transform[] yolNoktalari = new Transform[8];
        Tween yolTw; Vector3 yolA, yolB;
        float gunesGucu; Color ortamUst, ortamOrta, ortamAlt; bool isikKayitli;

        public static BolumYoneticisi Etkin { get; private set; }
        void Awake() { Etkin = this; IsigiKaydet(); SurukleEsya.Birakildi += EsyaBirakildi; }
        void OnDestroy() { Olaylar.Oldu -= OlayGeldi; SurukleEsya.Birakildi -= EsyaBirakildi; yolVerisi.Remove(); GecitYokEt(); } // B7: geçit bağlantısı ve statikler yönetici ile gider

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
            Tween.Delay(this, 0.2f, t => t.GeceIsik(false)); // ortak kural: gece bölümünde ışık kesildi, gece görüşü (yeniden) açılır (güneş kısılınca: telafi doğru ölçülsün)
        }

        /// Gece (uyku vakti seviyeleri): güneş ay ışığına döner (kısık, mavimsi), ortam kararır ama oda okunur kalır.
        void GeceYap()
        {
            if (gunes != null) gunes.intensity = gunesGucu * 0.3f;
            var mavi = new Color(0.62f, 0.68f, 1f);
            RenderSettings.ambientSkyColor = ortamUst * 0.5f * mavi; RenderSettings.ambientEquatorColor = ortamOrta * 0.5f * mavi; RenderSettings.ambientGroundColor = ortamAlt * 0.5f * mavi;
            geceIsik = IsikOlcu();
        }

        /// Standart gece ışığının ölçüsü (GeceYap sonrası); gece görüşü sahnenin buna oranıyla pozlamayı telafi eder.
        float geceIsik;
        float IsikOlcu()
        {
            Color a = (RenderSettings.ambientSkyColor + RenderSettings.ambientEquatorColor + RenderSettings.ambientGroundColor) / 3f;
            return 0.5f * a.grayscale + 0.5f * (gunes != null ? gunes.intensity : 0f);
        }

        /// Sahnenin şimdiki ışığının standart gece ışığına oranı (1 = standart; elektrik kesik/karanlık odada daha küçük).
        public float GeceIsikOrani => geceIsik > 0.0001f ? IsikOlcu() / geceIsik : 1f;

        /// Gece seviyesinde ışık yandı (lamba, şalter): ev normal aydınlığına döner ve gece görüşü kapanır (ortak kural).
        /// Seviyelerin bileşenleri çağırır.
        public void IsiklariAc() { IsigiAc(); GeceIsik(true); }

        /// ORTAK KURAL (2026-12-27): ışık ↔ gece görüşü. Gece bölümünde ev ışığı geri gelince (şalter kalkar, oda lambası yanar,
        /// güneş doğar) gece görüşü HER ZAMAN kısa bir parlamayla kapanır; ışık kesilince (karartan kaza, sigorta, lamba söner)
        /// yeniden açılır (görünüş her bölümde aynı; karanlık sahne pozlamayla telafi edilir). Bölümler GeceGorusu'na doğrudan dokunmaz: ışığı değiştiren bileşen bunu çağırır.
        /// Gündüz bölümünde kararma gece görüşü açmaz (ev loş kalır, okunur).
        public void GeceIsik(bool isikVar)
        {
            if (Veri == null || !Veri.gece) return;
            if (isikVar) GeceGorusu.IsikGeldi();
            else GeceGorusu.IsikKesildi();
        }

        /// Gece bölümü ışıklı odada başlıyorsa (tavan lambası yanık, Yp37) gece görüşü açılmaz; lamba sönünce açılır.
        bool AydinlikBaslar
        {
            get
            {
                if (bolumKok == null) return false;
                foreach (var l in bolumKok.GetComponentsInChildren<OdaLambasi>()) if (l.isik != null && l.isik.enabled && l.isik.intensity > 0.01f) return true;
                return false;
            }
        }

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

        // ---------------- durumlar ----------------
        // ---------------- hedefe varma süresi (Dünya 1: +%20; kullanıcı kararı 2026-12-22, mobil test 3) ----------------
        // Hız düşürülmez (tepe 1,5 m/sn kalır, ayak eşleşmesi bozulmaz). Uzatma iki yerden gelir: (1) ağır çekimli durumda ağır çekim
        // süresi, durumun başından ağır çekimin sonuna kadarki toplamın %20'si kadar uzar (çocuk aynı yolu daha yavaş ağır çekimle alır,
        // sayaç uzar); (2) ağır çekimsiz durumda çocuk yola çıkmadan önce daha uzun düşünür (yola çıkış gecikmesi, yürüyüş süresinin
        // %20'si eklenir). Sakla-ara ve kaza yürüyüşleri değişmez.
        public const float Dunya1SureUzatma = 0.2f;
        float sureUzatma, durumBas;

        /// Ağır çekimsiz durumda yola çıkış gecikmesine eklenecek süre (sn): yürüyüş süresi tahmininin uzatma payı.
        float YolaEk(Durum d, Etkilesimli h)
        {
            if (sureUzatma <= 0f || d.agirCekim > 0f || h == null) return 0f;
            float yol = cocuk.KalanYol(h.transform.position);
            float v = d.kosar ? cocuk.profil.kosuTepe * 0.85f : cocuk.hiz * Mathf.Max(0.3f, d.hizCarpani);
            float t = d.sure > 0f ? d.sure : YuruyusPlani.TepeSure(yol, Mathf.Max(0.3f, Mathf.Min(v, cocuk.profil.hizEnCok)), cocuk.profil); // Yuru gibi tepe hızdan
            return t * sureUzatma;
        }

        int ayniHedefAdim; // üst üste hedefi değişmeyen ara adım sayısı (Saskin → Sabirsiz)
        void DurumaGir(string k, bool giris = false)
        {
            durumBas = Time.time;
            var onceki = durum;
            durum = Veri.DurumBul(k); gecisDurumu = null;
            if (durum == null) { Debug.LogError($"[Bölüm] durum yok: {k}"); return; }
            if (onceki == null || onceki.hedef != durum.hedef) ayniHedefAdim = 0;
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
                Tween.Delay(this, 1.4f + YolaEk(d, h), t => { if (t.aktif && t.durum == d) t.Yola(d, h); });
                return;
            }
            // geçiş tepkisi (2026-12-28, Seviye 54): durumun kendi tepkisi (ör. kokuyu alıp burnunu havaya kaldırır), bitince hemen yola
            if (!string.IsNullOrEmpty(d.gecisTepkisi))
            {
                float tt = cocuk.Eylem(d.gecisTepkisi, h.transform.position);
                Tween.Delay(this, tt + YolaEk(d, h), t => { if (!t.aktif || t.durum != d) return; t.cocuk.Niyet(d.sanilan != null ? d.sanilan : d.niyetSimge, d.niyetRenk); t.Yola(d, h); });
                return;
            }
            // ön adım yapıldı ama hedef aynı (TestFlight 2026-12-27, Seviye 37: kurabiye dolaba kalkınca çocuk hiçbir şey olmamış gibi
            // ağır çekimde buzdolabına yürümeyi sürdürüyordu, "zincir ilerlemiyor" sanıldı): adımın işe yaradığı görünsün diye çocuk
            // durup şaşırır (ağır çekim durum değişiminde biter), sonra yeni planla yola çıkar; ipucu sıradaki gerçek adımı gösterir
            if (onceki != null && onceki != d && onceki.hedef == d.hedef && d.varinca != Varis.Basari) // son adım (başarı: ör. uykuya dalma) şaşırmaz, sakin düşünüp gider
            {
                // ara adım tepkisi (gece denetimi 2, 2026-12-28): ilk ara adımda durup şaşırır; aynı hedefe giden zincir uzadıkça
                // (ikinci, üçüncü ara adım) sabırsızlanır: surat asar, ayağını yere vurur — tepki her adımda değişsin
                ayniHedefAdim++;
                if (ayniHedefAdim >= 2) cocuk.Sabirsiz(); else cocuk.Saskin();
                cocuk.BakDon(h.transform.position);
                Tween.Delay(this, 1.5f + YolaEk(d, h), t => { if (t.aktif && t.durum == d) t.Yola(d, h); });
                return;
            }
            // yeni plan (2026-12-14, canlılık): yola çıkmadan bir an düşünür ("şimdi ne yapsam?"), hedefe bakar
            cocuk.Dusun(); cocuk.BakDon(h.transform.position);
            Tween.Delay(this, 0.8f + YolaEk(d, h), t => { if (t.aktif && t.durum == d) t.Yola(d, h); });
        }

        void Yola(Durum d, Etkilesimli h)
        {
            var nokta = h.Yaklasma(cocuk.transform.position, d.yaklasma);
            DusenHazirla(d); // yüksek hedef düşerse çocuk koşup kapar (mobil test 3)
            if (d.agirCekim > 0f) AgirIzle(d, nokta);
            cocuk.Yuru(nokta, d.sure, d.kosar, d.hizCarpani).ChainCallback(() =>
            {
                if (!aktif || durum != d) return;
                cocuk.Uzan(h.transform.position);
                Vardi(d);
            });
        }

        /// Durumun zaten sağlanmış (kaza dışı) geçişi: yuvası dolu, eşya hafızaya göre o yerde (yüksek/alçak, kapalı dolap dahil)
        /// ya da dokunulan nesne kalıcı durumda (vana kapalı, kilit açık, TV açık...).
        /// Erken adım (kullanıcı kararı 1, 2026-12-20): ileriki bir adımın eylemi sırası gelmeden yapıldıysa sırası gelince
        /// yapılmış sayılır. Genel kural: dokunmanın bıraktığı her durum kalıcıdır (aynı nesneye son dokunuş geçerli; TV kapatılınca
        /// "tvKapatti" "calisti"nın yerini alır, yani geri alınan eylem sayılmaz); yalnız anlık tepkiler (baloncuk, kurmalı araba,
        /// müzik kutusu...) kalıcı değildir, onlar da geçiş boşluğunda (son AnlikPay sn) yapıldıysa kaybolmaz.
        /// Önce normal yol, sonra gizli/bedelli yol denenir. Gizli yol yalnız oyuncunun kendi hamlesiyle (hafıza) sayılır: başlangıç
        /// yerleşiminde dolu yuva gizli bitişi kendiliğinden açmaz; çocuğa verme ("cocuk") anlık bir hamledir, hafızadan gizli yol açmaz.
        Gecis HazirGecis(Durum d)
        {
            for (int tur = 0; tur < 2; tur++)
                foreach (var g in d.gecisler)
                {
                    if (g.sonuc == Sonuc.Kaza || g.erken || g.gizli != (tur == 1)) continue;
                    if (g.olay == OlayTuru.Konuldu)
                    {
                        if (g.gizli && g.yer == "cocuk") continue;
                        if (!g.gizli && Etkilesimli.Bul(g.yer) is Yuva y && !y.serbest && y.dolu != null && Uyar(g.esya, y.dolu.kimlik)) return g;
                        foreach (var kv in sonYer) if ((string.IsNullOrEmpty(g.yer) || kv.Value == g.yer) && Uyar(g.esya, kv.Key)) return g;
                    }
                    else if (g.olay == OlayTuru.Dokunuldu && !string.IsNullOrEmpty(g.esya)
                             && sonDurum.TryGetValue(g.esya, out var st) && st == g.yer
                             && (KaliciDurum(g.yer) || (sonDurumZaman.TryGetValue(g.esya, out var z) && Time.time - z <= AnlikPay))) return g;
                }
            return null;
        }

        /// Anlık dokunuşun (kalıcı olmayan) durum geçişindeki boşlukta kaybolmaması için süre (sn).
        const float AnlikPay = 3f;

        /// Dokunmanın bıraktığı durum kalıcı mı. Varsayılan: evet (yeni mekanikler ayrıca yazılmadan erken adım sayılır).
        /// Anlık tepkiler sayılmaz: bir anlık gösteri (baloncuk, kurmalı araba, fıskiye, müzik kutusu, süpürge kovalaması, fırıldak)
        /// ya da işe yaramayan dokunuş (kilitli, pilsiz, boş akar...).
        static bool KaliciDurum(string s) => !string.IsNullOrEmpty(s) && !AnlikDurumlar.Contains(s);

        static readonly HashSet<string> AnlikDurumlar = new()
        {
            "ufuruldu", "gitti", "oynadi", "kuruldu", "kaptanKedi", "dondu", "hazir",
            "kilitli", "pilsiz", "gicirdadi", "cubuksuz", "carpti", "dagildi", "bosAkar", "uyandi", "yanlisAci", "kotuGolge", "kotuKoku",
            "fazlaYem", "ocaga", "kosulsuz"
        };

        void Hatirla(Olay o)
        {
            if (string.IsNullOrEmpty(o.esya)) return;
            switch (o.tur)
            {
                case OlayTuru.Konuldu: sonYer[o.esya] = o.yer; break;
                case OlayTuru.Alindi: case OlayTuru.Kirildi: sonYer.Remove(o.esya); break;
                case OlayTuru.Dokunuldu: sonDurum[o.esya] = o.yer; sonDurumZaman[o.esya] = Time.time; break;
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

        /// Varınca eşyayı alıp onunla eylem (2026-12-27 gece denetimi; Seviye 53 "çiçeği sulamak istiyor", 37/75/82/118 "kupasını alıp
        /// içiyor": eskiden çocuk eşyayı yalnız alıp seviniyordu). Başarı yazısı ve yeri kaydedilir, çocuk eşyayı alır; hedef verilmişse
        /// (Sula:saksi) oraya yürür, eylemi yapar (içerken kameraya döner), sonra sevinir ve bölüm kutlanır. Eşya elinde kalır.
        void AlipEyle(Gecis bg, SurukleEsya e, string ad, string hedefK, string kalan = null)
        {
            if (bg.gizli) gizli = true;
            BasariYeriniKaydet(bg);
            if (bg.bitis != null && !string.IsNullOrEmpty(bg.bitis.turkce)) BasariYazisi = bg.bitis;
            if (bg.bedel) { Bedel = true; if (!string.IsNullOrEmpty(bg.bedelEsya)) BedelEsya = bg.bedelEsya; if (bg.bedelSimge != null) BedelSimge = bg.bedelSimge; }
            IpucuKapat(); AgirBitir();
            aktif = false; durum = null; Kilitle(); sonucSuruyor = true;
            e.kilitli = true;
            if (evKamerasi != null) evKamerasi.SonucOdak(true);
            cocuk.ElindekiniAt(); cocuk.BalonGizle();
            var nokta = e.Yaklasma(cocuk.transform.position, e.yaricap + 0.2f);
            Sequence s = (new Vector2(nokta.x - cocuk.transform.position.x, nokta.z - cocuk.transform.position.z)).sqrMagnitude > 0.04f
                ? cocuk.Yuru(nokta, 0f, true) : Sequence.Create().ChainDelay(0.05f);
            s.ChainCallback(this, t => t.cocuk.Al(e, () =>
            {
                var hh = string.IsNullOrEmpty(hedefK) ? null : Etkilesimli.Bul(hedefK);
                Sequence y2 = Sequence.Create().ChainDelay(0.1f);
                if (hh != null)
                {
                    var n2 = hh.Yaklasma(t.cocuk.transform.position, 0.42f);
                    if ((new Vector2(n2.x - t.cocuk.transform.position.x, n2.z - t.cocuk.transform.position.z)).sqrMagnitude > 0.04f) y2 = t.cocuk.Yuru(n2, 0f, false);
                }
                y2.ChainCallback(t, u =>
                {
                    var k = Camera.main;
                    var bak = hh != null ? hh.transform.position : (ad == "Ic" && k != null ? k.transform.position : e.transform.position);
                    float sure = u.cocuk.Eylem(ad, bak);
                    if (!string.IsNullOrEmpty(kalan)) { Tween.Delay(u, sure, w => w.EylemZinciri(kalan, bak, () => { w.cocuk.Sevin(); Tween.Delay(w, 1.4f, z => z.Kutlayip()); })); return; }
                    Tween.Delay(u, sure, w => { w.cocuk.Sevin(); Tween.Delay(w, 1.4f, z => z.Kutlayip()); });
                });
            }, saril: false));
        }

        /// Eşyayı alıp kendisiyle yapılan ortak eylemler (Cocuk.Ortak): alınan eşya elinde/kucağında kalır.
        static readonly string[] AlipYapilan = { "Uyu", "Yuzdur", "Giy", "Ye", "Firlat", "MinderdeZipla", "Esne", "TvAc" };

        /// Eylem zinciri (2026-12-28): "Giy+Uyu", "Ic+Uyu:yatak" parçaları sırayla oynar (her biri kendi süresi kadar); bitince
        /// 'bitti' çağrılır (en az 'enAz' sn sonra). Tek parçada yalnız o eylem.
        void EylemZinciri(string zincir, Vector3 bak, System.Action bitti, float enAz = 0f)
        {
            var parca = (zincir ?? "").Split('+');
            ZincirAdim(parca, 0, bak, bitti, enAz);
        }

        void ZincirAdim(string[] parca, int i, Vector3 bak, System.Action bitti, float enAz)
        {
            if (i >= parca.Length) { bitti?.Invoke(); return; }
            var adim = parca[i].Trim();
            if (adim.StartsWith("Git:")) cocuk.GitYeri = null;
            float sure = string.IsNullOrEmpty(adim) ? 0f : cocuk.Eylem(adim, bak);
            // koştuğu yerde sonraki eylemler o nesneye bakarak oynar (pencereyi dinler, fıskiyede zıplar)
            if (adim.StartsWith("Git:") && cocuk.GitYeri.HasValue) bak = cocuk.GitYeri.Value;
            if (i == parca.Length - 1) sure = Mathf.Max(sure, enAz);
            Tween.Delay(this, sure, t => t.ZincirAdim(parca, i + 1, bak, bitti, enAz));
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
                EylemZinciri(d.varisHareketi, hb != null ? hb.transform.position : cocuk.transform.position - cocuk.transform.forward, null);
                // oyalanma (2026-12-28, Seviye 51): süre dolunca kaza değil, sıradaki duruma geçer (ör. aynadan makineye döner)
                if (d.oyalanma > 0f && !string.IsNullOrEmpty(d.oyalaninca))
                    Tween.Delay(this, d.oyalanma, t => { if (t.aktif && t.durum == d) t.DurumaGir(d.oyalaninca); });
                return;
            }
            if (d.varinca == Varis.Basari)
            {
                Tepki(d.varincaTetik)?.CocukVardi();
                if (!string.IsNullOrEmpty(d.gelen)) { GelenGelir(d); return; } // ebeveyn kapıdan girer, çocuk elindekini atmaz (S70)
                var bg = new Gecis { sonuc = Sonuc.Basari, bedel = d.bedel, bedelEsya = d.bedelEsya, bedelSimge = d.bedelSimge, bitis = d.bitis, alir = !string.IsNullOrEmpty(d.varincaAl), esya = d.varincaAl };
                // eşyayı alıp onunla eylem (2026-12-27 gece denetimi): "Sula:saksi" bardağı alır, saksıya gidip sular; "Ic" kupayı alıp içer
                string har = d.varisHareketi ?? "", kalan = null;
                int ar = har.IndexOf('+'); if (ar > 0) { kalan = har.Substring(ar + 1); har = har.Substring(0, ar); } // "Ic+Uyu:yatak": sırayla
                string harAd = har, harHedef = null;
                int ix = har.IndexOf(':'); if (ix > 0) { harAd = har.Substring(0, ix); harHedef = har.Substring(ix + 1); }
                if (!string.IsNullOrEmpty(d.varincaAl) && Etkilesimli.Bul(d.varincaAl) is SurukleEsya ea)
                {
                    // Sula/Ic: hedefe yürüyüp eylem; öbürleri (Uyu, Yuzdur, Giy, Ye...) eşyayı alıp eylemi kendisi yürütür
                    bool yuruyerek = harAd == "Sula" || harAd == "Ic";
                    if (yuruyerek || System.Array.IndexOf(AlipYapilan, harAd) >= 0)
                    {
                        AlipEyle(bg, ea, yuruyerek ? harAd : har, yuruyerek ? harHedef : null, kalan);
                        return;
                    }
                }
                float bekle = string.IsNullOrEmpty(d.varincaTetik) ? 0.5f : 1.6f;
                // görünür eylem (2026-12-14): dans eder, kediyi sever... sonra başarı
                if (!string.IsNullOrEmpty(d.varisHareketi))
                {
                    var hh = Etkilesimli.Bul(d.hedef);
                    float bk = bekle;
                    EylemZinciri(d.varisHareketi, hh != null ? hh.transform.position : cocuk.transform.position - cocuk.transform.forward,
                        () => { if (aktif && durum == d) Uygula(bg); }, bk);
                    return;
                }
                Tween.Delay(this, bekle, t => { if (t.aktif && t.durum == d) t.Uygula(bg); });
                return;
            }
            bool kaza = d.varinca == Varis.Kaza || d.sure > 0f;
            if (kaza && !string.IsNullOrEmpty(d.sureDolunca))
                Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.KazaYap(d.sureDolunca); });
        }

    }
}
