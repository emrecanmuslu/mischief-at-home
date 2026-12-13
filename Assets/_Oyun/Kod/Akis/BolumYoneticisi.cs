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
    /// Kademeli ipucu: 1) eşya parlar, 2) gideceği yer parlar, 3) eşyadan yere noktalı yol gösterilir.
    /// Ağır çekim (son an): çocuk hedefe yaklaşınca zaman yavaşlar, balonda geri sayım çıkar; oyuncu eşyayı bırakınca
    /// zaman normale döner ve sonuç beklenir; sonuç gelmezse ağır çekim kaldığı yerden sürer; süre dolunca kaza.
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
        public event Action<Kaza> KazaOldu;

        public BolumVerisi Veri { get; private set; }
        public bool Oynaniyor => aktif;
        /// Bu bölümde yapılan kaza sayısı (akış yeni bölümde sıfırlar).
        [NonSerialized] public int kazaSayisi;
        /// Bu denemede kırılan (çözümle ilgisiz) eşya sayısı: "Temiz ev" yıldızını götürür, bölümü bitirmez.
        public int HasarSayisi { get; private set; }
        /// Yanlış yere konan eşyanın kazası: hemen olmaz, çocuk varınca / sayaç bitince olur (2026-12-13).
        string bekleyenKaza, bekleyenEsya;

        Durum durum; bool aktif, ipucuKullanildi, gizli; int ipucuKademe;
        readonly List<SurukleEsya> esyalar = new();
        readonly List<Etkilesimli> vurgulu = new();
        readonly Transform[] yolNoktalari = new Transform[8];
        Tween yolTw; Vector3 yolA, yolB;
        float gunesGucu; Color ortamUst, ortamOrta, ortamAlt; bool isikKayitli;

        void Awake() { IsigiKaydet(); SurukleEsya.Birakildi += EsyaBirakildi; }
        void OnDestroy() { Olaylar.Oldu -= OlayGeldi; SurukleEsya.Birakildi -= EsyaBirakildi; Zaman.Normal(); yolVerisi.Remove(); }

        void IsigiKaydet()
        {
            if (isikKayitli) return;
            isikKayitli = true;
            gunesGucu = gunes != null ? gunes.intensity : 1f;
            ortamUst = RenderSettings.ambientSkyColor; ortamOrta = RenderSettings.ambientEquatorColor; ortamAlt = RenderSettings.ambientGroundColor;
        }

        void IsigiAc()
        {
            if (!isikKayitli) return;
            Tween.StopAll(gunes);
            if (gunes != null) gunes.intensity = gunesGucu;
            RenderSettings.ambientSkyColor = ortamUst; RenderSettings.ambientEquatorColor = ortamOrta; RenderSettings.ambientGroundColor = ortamAlt;
        }

        // ---------------- kurulum ----------------
        public void Kur(BolumVerisi v)
        {
            Durdur();
            Temizle();
            IsigiAc();
            Veri = v;
            if (evKamerasi != null)
            {
                evKamerasi.transform.position = v.kameraYeri;
                if (v.kameraAdi != null && !string.IsNullOrEmpty(v.kameraAdi.turkce)) evKamerasi.kameraAdi = v.kameraAdi.ToString();
                if (kameraFiltresi != null) kameraFiltresi.AdAyarla(evKamerasi.kameraAdi);
            }
            if (v.oda != null) Instantiate(v.oda, bolumKok);
            foreach (var y in v.yerlesimler)
            {
                if (y.prefab == null) continue;
                var g = Instantiate(y.prefab, y.konum, Quaternion.Euler(0, y.aci, 0), bolumKok);
                if (!string.IsNullOrEmpty(y.kimlik) && g.TryGetComponent<Etkilesimli>(out var e)) e.KimlikAyarla(y.kimlik);
                if (y.renk.a > 0f && g.TryGetComponent<Kutu3B>(out var k)) k.RenkAyarla(new Color(y.renk.r, y.renk.g, y.renk.b, 1f));
                if (g.TryGetComponent<SurukleEsya>(out var se)) se.kilitli = y.kilitli;
            }
            esyalar.Clear(); bolumKok.GetComponentsInChildren(esyalar);
            foreach (var e in esyalar) e.odaSiniri = v.odaSiniri;
            YolHaritasiKur();
            cocuk.Yerles(v.cocukYeri, v.cocukAci);
            cocuk.Tut(v.cocukElinde);
            if (evKamerasi != null)
            {
                var ilk = v.DurumBul(v.ilkDurum); var h = ilk != null ? Etkilesimli.Bul(ilk.hedef) : null;
                var bas = v.cocukYeri + Vector3.up * 0.6f;
                if (h != null) evKamerasi.Odakla(bas, h.transform.position); else evKamerasi.Odakla(bas);
            }
            ipucuKullanildi = gizli = false; ipucuKademe = 0; durum = null;
            HasarSayisi = 0; bekleyenKaza = bekleyenEsya = null;
        }

        static NavMeshBuildSettings? ajanAyari;
        NavMeshDataInstance yolVerisi;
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
            yolVerisi = NavMesh.AddNavMeshData(veri);
        }

        void Temizle()
        {
            for (int i = bolumKok.childCount - 1; i >= 0; i--)
            {
                var c = bolumKok.GetChild(i).gameObject;
                c.SetActive(false); // kayıtlardan hemen çıksın (Destroy kare sonunda)
                Destroy(c);
            }
            esyalar.Clear();
        }

        public void Baslat()
        {
            if (Veri == null) return;
            aktif = true;
            Olaylar.Oldu -= OlayGeldi; Olaylar.Oldu += OlayGeldi;
            foreach (var e in esyalar) if (e != null) e.Suruklenebilir = true;
            Tanit();
            DurumaGir(Veri.ilkDurum, giris: true);
        }

        /// Bölüm başında etkileşimli eşyalar bir kez hafifçe parlar (ne ile oynanabileceği belli olsun).
        void Tanit()
        {
            int i = 0;
            foreach (var e in bolumKok.GetComponentsInChildren<Etkilesimli>())
            {
                if (e is Yuva || e is Hayvan) continue;
                if (e is SurukleEsya se && (se.kilitli || !se.Suruklenebilir)) continue;
                if (!(e is SurukleEsya) && !(e is DokunEsya)) continue;
                var h = e; float t0 = 0.3f + i++ * 0.12f;
                Tween.Delay(this, t0, () => { if (h != null) h.Vurgu(true); });
                Tween.Delay(this, t0 + 1.1f, () => { if (h != null) h.Vurgu(false); });
            }
        }

        public void Durdur()
        {
            AgirBitir(hemen: true);
            aktif = false; durum = null;
            Olaylar.Oldu -= OlayGeldi;
            Kilitle();
            IpucuKapat();
            Tween.StopAll(this);
            if (cocuk != null) { cocuk.Dur(); cocuk.KollariUzat(false, 0f); }
        }

        void Kilitle() { foreach (var e in esyalar) if (e != null) e.Suruklenebilir = false; }

        // ---------------- durumlar ----------------
        void DurumaGir(string k, bool giris = false)
        {
            durum = Veri.DurumBul(k);
            if (durum == null) { Debug.LogError($"[Bölüm] durum yok: {k}"); return; }
            IpucuKapat(); ipucuKademe = 0;
            bekleyenKaza = bekleyenEsya = null;
            var d = durum;
            // bu durumun bir geçişi zaten sağlanmışsa (ör. ikinci priz önceden kapatıldı) kısa bir duraksamayla uygulanır
            var hazir = HazirGecis(d);
            if (hazir != null) { Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.Uygula(hazir); }); return; }
            // hayvan (kedi) bu durumla birlikte bir yere kaçar
            if (!string.IsNullOrEmpty(d.hayvan) && Etkilesimli.Bul(d.hayvan) is Hayvan hv)
            {
                var hh = Etkilesimli.Bul(d.hayvanHedef);
                if (hh != null) hv.Kac(hh.transform.position);
            }
            cocuk.Niyet(d.niyetSimge, d.niyetRenk);
            var h = Etkilesimli.Bul(d.hedef);
            if (h == null) return;
            if (giris)
            {
                // açılış: çocuk hedefe bakar, kıkırdar; sonra yola koyulur
                cocuk.Niyetlen(h.transform.position);
                Tween.Delay(this, 1.4f, t => { if (t.aktif && t.durum == d) t.Yola(d, h); });
                return;
            }
            Yola(d, h);
        }

        void Yola(Durum d, Etkilesimli h)
        {
            var nokta = h.Yaklasma(cocuk.transform.position, d.yaklasma);
            if (d.agirCekim > 0f) AgirIzle(d, nokta);
            cocuk.Yuru(nokta, d.sure, d.kosar, d.hizCarpani).ChainCallback(() =>
            {
                if (!aktif || durum != d) return;
                if (agirAktif) return; // ağır çekimde varış geri sayımla belirlenir
                cocuk.Uzan(h.transform.position);
                Vardi(d);
            });
        }

        /// Durumun, yuvası zaten dolu olan (kaza dışı) "konuldu" geçişi.
        static Gecis HazirGecis(Durum d)
        {
            foreach (var g in d.gecisler)
            {
                if (g.olay != OlayTuru.Konuldu || g.sonuc == Sonuc.Kaza || g.gizli) continue;
                if (Etkilesimli.Bul(g.yer) is Yuva y && !y.serbest && y.dolu != null && Uyar(g.esya, y.dolu.kimlik)) return g;
            }
            return null;
        }

        void Vardi(Durum d)
        {
            if (!string.IsNullOrEmpty(bekleyenKaza))
            {
                var k = bekleyenKaza;
                Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.KazaYap(k); });
                return;
            }
            if (d.varinca == Varis.Basari) { Tween.Delay(this, 0.5f, t => { if (t.aktif && t.durum == d) t.Uygula(new Gecis { sonuc = Sonuc.Basari }); }); return; }
            bool kaza = d.varinca == Varis.Kaza || d.sure > 0f;
            if (kaza && !string.IsNullOrEmpty(d.sureDolunca))
                Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.KazaYap(d.sureDolunca); });
        }

        // ---------------- ağır çekim ----------------
        bool izle, agirAktif, duraklat; Durum izlenen; Vector3 izNokta;
        float geriSayim, agirOlcek = 1f, bekleSure; int sonSayi; Tween efektTw; SurukleEsya bekleyen;

        void AgirIzle(Durum d, Vector3 nokta)
        {
            izle = true; agirAktif = false; duraklat = false;
            izlenen = d; izNokta = nokta; geriSayim = d.agirCekim; sonSayi = -1;
        }

        void Update()
        {
            if (!izle) return;
            if (!aktif || durum != izlenen) { AgirBitir(); return; }
            if (!agirAktif)
            {
                var f = cocuk.transform.position - izNokta; f.y = 0;
                if (f.magnitude <= izlenen.agirCekimMesafe) AgirBasla();
                return;
            }
            if (duraklat)
            {
                // bırakılan eşya duruluyor: zaman normal ama çocuk ağır çekimde sürer, sayım işlemeye devam eder
                bekleSure -= Time.unscaledDeltaTime;
                if (bekleSure <= 0f || bekleyen == null || !bekleyen.Yerlesiyor) AgirSur(izlenen);
                if (!izle) return; // AgirSur sayımı bitirmiş olabilir
            }
            geriSayim -= Time.unscaledDeltaTime;
            int n = Mathf.CeilToInt(geriSayim);
            if (n != sonSayi && n > 0) { sonSayi = n; cocuk.GeriSayim(n); Ses.Cal(Ses.Tur.GeriSayim, 0.8f, n <= 1 ? 1.2f : 1f); }
            if (geriSayim <= 0f) SureDoldu();
        }

        void AgirBasla()
        {
            agirAktif = true;
            ZamaniAyarla(0.35f);
            Efekt(1f);
            cocuk.KollariUzat(true);
            Ses.Cal(Ses.Tur.AgirCekim, 0.9f);
        }

        /// Çocuk, geri sayım bittiğinde tam hedefe varacak kadar yavaşlar.
        void ZamaniAyarla(float gecis)
        {
            var d = izlenen;
            float hizM = (d.kosar ? cocuk.kosu : cocuk.hiz) * d.hizCarpani;
            float kalan = cocuk.KalanYol(izNokta);
            agirOlcek = Mathf.Clamp(kalan / Mathf.Max(0.1f, hizM) / Mathf.Max(0.5f, geriSayim), 0.04f, 0.5f);
            Zaman.Ayarla(agirOlcek, gecis);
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

        /// Oyuncu ağır çekimde bir eşyayı bıraktı. İlgisiz eşyaysa hiçbir şey değişmez (sayım ve ağır çekim sürer).
        /// İlgiliyse eşya doğal hızla yerine otursun diye zaman kısa süre normale döner; çocuk ise ağır çekimde koşmayı sürdürür,
        /// geri sayım durmaz. Eşya durulunca (sonuç yoksa) ağır çekim kaldığı yerden devam eder.
        void EsyaBirakildi(SurukleEsya e)
        {
            if (!agirAktif || !Ilgili(e)) return;
            bekleyen = e; bekleSure = 1.2f;
            if (duraklat) return;
            duraklat = true;
            Zaman.Normal(0.12f);
            cocuk.HareketHizi(agirOlcek);
            Efekt(0.6f);
        }

        /// Bırakılan eşya bir sonuç doğurmadı: ağır çekim sürer; hedef yer değiştirdiyse çocuk ona yönelir.
        void AgirSur(Durum d)
        {
            duraklat = false; bekleyen = null;
            cocuk.HareketHizi(1f);
            var h = Etkilesimli.Bul(d.hedef);
            if (h == null || !h.gameObject.activeInHierarchy) { SureDoldu(); return; }
            var yeni = h.Yaklasma(cocuk.transform.position, d.yaklasma);
            if ((yeni - izNokta).sqrMagnitude > 0.25f * 0.25f || !cocuk.Yuruyor)
            {
                izNokta = yeni;
                cocuk.Yuru(izNokta, 0f, d.kosar, d.hizCarpani);
                cocuk.KollariUzat(true, 0.15f);
            }
            ZamaniAyarla(0.2f);
            Efekt(1f);
        }

        void SureDoldu()
        {
            var d = izlenen;
            AgirBitir(hemen: true);
            var k = !string.IsNullOrEmpty(bekleyenKaza) ? bekleyenKaza : d.sureDolunca;
            if (aktif && durum == d && !string.IsNullOrEmpty(k)) KazaYap(k);
        }

        void AgirBitir(bool hemen = false)
        {
            if (!izle && !agirAktif) return;
            bool vardi = agirAktif;
            if (duraklat) cocuk.HareketHizi(1f);
            izle = agirAktif = duraklat = false; izlenen = null; bekleyen = null;
            if (vardi) { Zaman.Normal(hemen ? 0f : 0.25f); cocuk.GeriSayim(0); }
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
            if (durum != null)
            {
                foreach (var g in durum.gecisler)
                {
                    if (g.olay != o.tur || !Uyar(g.esya, o.esya) || !Uyar(g.yer, o.yer)) continue;
                    if (g.sonuc == Sonuc.Kaza && g.olay == OlayTuru.Konuldu)
                    {
                        // yanlış yer: kaza hemen değil; oyuncu düzeltebilir, düzeltmezse çocuk varınca / sayaç bitince olur
                        bekleyenKaza = g.kaza; bekleyenEsya = o.esya;
                        cocuk.BalonSalla();
                        HedefYerDegisti(o);
                        return;
                    }
                    Uygula(g); return;
                }
                if (o.tur == OlayTuru.Alindi && o.esya == bekleyenEsya) bekleyenKaza = bekleyenEsya = null; // düzeltti
                if (o.tur == OlayTuru.Konuldu) HedefYerDegisti(o);
            }
            if (o.tur == OlayTuru.Kirildi) Kirildi(o.esya);
        }

        /// Çocuğun hedefi başka yere kondu: ağır çekim öncesiyse çocuk yeni yerine yönelir (ağır çekimde AgirSur yapar).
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

        static bool Uyar(string beklenen, string gelen) => string.IsNullOrEmpty(beklenen) || beklenen == gelen;

        void Uygula(Gecis g)
        {
            if (g.gizli) gizli = true;
            IpucuKapat();
            AgirBitir();
            switch (g.sonuc)
            {
                case Sonuc.SonrakiDurum:
                    durum = null; // tepki süresince yeni hamle beklenmez
                    cocuk.Saskin();
                    Tween.Delay(this, 1.0f, t => { if (t.aktif) t.DurumaGir(g.sonraki); });
                    break;
                case Sonuc.Basari:
                    aktif = false; durum = null; Kilitle();
                    cocuk.Saskin();
                    cocuk.ElindekiniAt();
                    Tween.Delay(this, 0.9f, t => { t.cocuk.Kikir(); t.Basarildi?.Invoke(t.Yildiz()); });
                    break;
                case Sonuc.Kaza:
                    KazaYap(g.kaza);
                    break;
            }
        }

        int Yildiz()
        {
            int y = 1;
            if (!ipucuKullanildi) y++;
            if (kazaSayisi == 0 && HasarSayisi == 0) y++; // Temiz ev: kaza yok, kırık yok
            if (gizli) y++;
            return Mathf.Clamp(y, 1, 3);
        }

        // ---------------- komik kaza ----------------
        void KazaYap(string id)
        {
            AgirBitir(hemen: true);
            aktif = false; durum = null; Kilitle(); IpucuKapat();
            var k = Veri.KazaBul(id);
            if (k == null) { Debug.LogError($"[Bölüm] kaza yok: {id}"); return; }
            kazaSayisi++;
            var kirilan = Etkilesimli.Bul(k.kirilan) as SurukleEsya;
            var hedef = Etkilesimli.Bul(string.IsNullOrEmpty(k.nereye) ? k.kirilan : k.nereye);
            var c = cocuk.transform;
            var nokta = hedef != null ? hedef.Yaklasma(c.position, k.yaklasma) : c.position;
            float sure = Vector3.Distance(c.position, nokta) / kazaHizi;
            if (!string.IsNullOrEmpty(k.kirilan)) cocuk.KollariUzat(true, 0.15f);
            cocuk.Yuru(nokta, sure).ChainCallback(() =>
            {
                cocuk.BalonGizle();
                cocuk.Zipla(0.5f);
                KazaEfektiYap(k, hedef);
                Tween.Delay(this, 0.3f, t =>
                {
                    if (kirilan != null && kirilan.gameObject.activeInHierarchy)
                    {
                        var it = kirilan.transform.position - c.position; it.y = 0;
                        kirilan.Firlat(it.normalized * 2.2f + Vector3.up * 4.2f, () => t.KazaSonu(k));
                    }
                    else
                    {
                        // kırılacak eşya yoksa toz kalkar; eşya zaten kırıldıysa yalnız kıkırdar
                        if (string.IsNullOrEmpty(k.kirilan)) { Parcacik.Sac(c.position + Vector3.up * 0.3f, t.tozRengi, 12, 0.8f); Ses.Cal3B(Ses.Tur.Kaza, c.position, 1f, 1f, 22f); }
                        t.KazaSonu(k);
                    }
                });
            });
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
                        Tween.Delay(this, 0.25f, t =>
                        {
                            if (t.gunes != null) Tween.LightIntensity(t.gunes, 0.08f, 0.15f);
                            var k2 = 0.28f;
                            RenderSettings.ambientSkyColor = t.ortamUst * k2; RenderSettings.ambientEquatorColor = t.ortamOrta * k2; RenderSettings.ambientGroundColor = t.ortamAlt * k2;
                        });
                        break;
                    }
                case KazaEfekti.KediKabarir:
                    foreach (var hv in bolumKok.GetComponentsInChildren<Hayvan>()) hv.Kabar();
                    Parcacik.Sac(cocuk.transform.position + Vector3.up * 0.3f, new Color(0.93f, 0.55f, 0.30f), 14, 0.7f);
                    break;
            }
        }

        void KazaSonu(Kaza k)
        {
            Tween.ShakeLocalPosition(bolumKok, new Vector3(0.08f, 0.06f, 0.08f), 0.4f, 16);
            cocuk.Kikir();
            Tween.Delay(this, 1.1f, t => t.KazaOldu?.Invoke(k));
        }

        // ---------------- ipucu ----------------
        /// Bir kademe ipucu verir; verilemezse (son kademe ya da oyun yok) false.
        public bool IpucuVer()
        {
            if (!aktif || durum == null || ipucuKademe >= 3) return false;
            var esya = Etkilesimli.Bul(durum.ipucuEsya);
            var yer = Etkilesimli.Bul(durum.ipucuYer);
            if (esya == null && yer == null) return false;
            ipucuKademe++; ipucuKullanildi = true;
            cocuk.BalonSalla();
            if (esya != null) Parlat(esya);
            if (ipucuKademe >= 2 && yer != null) Parlat(yer);
            if (ipucuKademe >= 3 && esya != null && yer != null) YolGoster(esya.transform.position + Vector3.up * 0.4f, yer.transform.position + Vector3.up * 0.15f);
            return true;
        }

        public int IpucuKademesi => ipucuKademe;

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
