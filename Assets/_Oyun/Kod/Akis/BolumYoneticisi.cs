using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz
{
    /// <summary>
    /// Bir bölümü oynatır: odayı ve eşyaları ortak prefablardan kurar, çocuğu durumdan duruma geçirir,
    /// oyuncunun hamlelerini (Olaylar) bölüm verisindeki geçişlerle eşler; başarıyı ya da komik kazayı bildirir.
    /// Kademeli ipucu: 1) eşya parlar, 2) gideceği yer parlar, 3) eşyadan yere noktalı yol gösterilir.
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

        /// Bölüm bitti; parametre yıldız (1-3).
        public event Action<int> Basarildi;
        public event Action<Kaza> KazaOldu;

        public BolumVerisi Veri { get; private set; }
        public bool Oynaniyor => aktif;
        /// Bu bölümde yapılan kaza sayısı (akış yeni bölümde sıfırlar).
        [NonSerialized] public int kazaSayisi;

        Durum durum; bool aktif, ipucuKullanildi, gizli; int ipucuKademe;
        readonly List<SurukleEsya> esyalar = new();
        readonly List<Etkilesimli> vurgulu = new();
        readonly Transform[] yolNoktalari = new Transform[8];
        Tween yolTw; Vector3 yolA, yolB;

        void OnDestroy() => Olaylar.Oldu -= OlayGeldi;

        // ---------------- kurulum ----------------
        public void Kur(BolumVerisi v)
        {
            Durdur();
            Temizle();
            Veri = v;
            if (v.oda != null) Instantiate(v.oda, bolumKok);
            foreach (var y in v.yerlesimler)
            {
                if (y.prefab == null) continue;
                var g = Instantiate(y.prefab, y.konum, Quaternion.Euler(0, y.aci, 0), bolumKok);
                if (!string.IsNullOrEmpty(y.kimlik) && g.TryGetComponent<Etkilesimli>(out var e)) e.KimlikAyarla(y.kimlik);
                if (y.renk.a > 0f && g.TryGetComponent<Kutu3B>(out var k)) k.RenkAyarla(new Color(y.renk.r, y.renk.g, y.renk.b, 1f));
            }
            esyalar.Clear(); bolumKok.GetComponentsInChildren(esyalar);
            YolHaritasiKur();
            cocuk.Yerles(v.cocukYeri, v.cocukAci);
            ipucuKullanildi = gizli = false; ipucuKademe = 0; durum = null;
        }

        static int ajanTuru = -1;

        /// Çocuk boyunda yol haritası: büyük mobilya engel, serbest eşyalar sayılmaz (çocuk onları iter).
        void YolHaritasiKur()
        {
            if (yolHaritasi == null) return;
            if (ajanTuru < 0)
            {
                var a = NavMesh.CreateSettings();
                a.agentRadius = 0.28f; a.agentHeight = 1.2f; a.agentClimb = 0.12f; a.agentSlope = 30f;
                ajanTuru = a.agentTypeID;
            }
            Cocuk.AjanTuru = ajanTuru;
            yolHaritasi.agentTypeID = ajanTuru;
            yolHaritasi.BuildNavMesh();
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
            DurumaGir(Veri.ilkDurum);
        }

        public void Durdur()
        {
            aktif = false; durum = null;
            Olaylar.Oldu -= OlayGeldi;
            Kilitle();
            IpucuKapat();
            Tween.StopAll(this);
            if (cocuk != null) cocuk.Dur();
        }

        void Kilitle() { foreach (var e in esyalar) if (e != null) e.Suruklenebilir = false; }

        // ---------------- durumlar ----------------
        void DurumaGir(string k)
        {
            durum = Veri.DurumBul(k);
            if (durum == null) { Debug.LogError($"[Bölüm] durum yok: {k}"); return; }
            IpucuKapat(); ipucuKademe = 0;
            cocuk.Niyet(durum.niyetSimge, durum.niyetRenk);
            var h = Etkilesimli.Bul(durum.hedef);
            if (h == null) return;
            var d = durum;
            var nokta = h.Yaklasma(cocuk.transform.position, d.yaklasma);
            cocuk.Yuru(nokta, d.sure).ChainCallback(() =>
            {
                if (!aktif || durum != d) return;
                cocuk.Uzan(h.transform.position);
                if (d.sure > 0f && !string.IsNullOrEmpty(d.sureDolunca))
                    Tween.Delay(this, 0.6f, t => { if (t.aktif && t.durum == d) t.KazaYap(d.sureDolunca); });
            });
        }

        void OlayGeldi(Olay o)
        {
            if (!aktif || durum == null) return;
            foreach (var g in durum.gecisler)
                if (g.olay == o.tur && Uyar(g.esya, o.esya) && Uyar(g.yer, o.yer)) { Uygula(g); return; }
            // tanımsız kırılma (oyuncu kırılgan eşyayı düşürdü/fırlattı): bölümün "kirildi" kazası
            if (o.tur == OlayTuru.Kirildi && Veri.KazaBul("kirildi") != null) KazaYap("kirildi");
        }

        static bool Uyar(string beklenen, string gelen) => string.IsNullOrEmpty(beklenen) || beklenen == gelen;

        void Uygula(Gecis g)
        {
            if (g.gizli) gizli = true;
            IpucuKapat();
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
            if (kazaSayisi == 0) y++;
            if (gizli) y++;
            return Mathf.Clamp(y, 1, 3);
        }

        // ---------------- komik kaza ----------------
        void KazaYap(string id)
        {
            aktif = false; durum = null; Kilitle(); IpucuKapat();
            var k = Veri.KazaBul(id);
            if (k == null) { Debug.LogError($"[Bölüm] kaza yok: {id}"); return; }
            kazaSayisi++;
            var kirilan = Etkilesimli.Bul(k.kirilan) as SurukleEsya;
            var hedef = Etkilesimli.Bul(string.IsNullOrEmpty(k.nereye) ? k.kirilan : k.nereye);
            var c = cocuk.transform;
            var nokta = hedef != null ? hedef.Yaklasma(c.position, k.yaklasma) : c.position;
            float sure = Vector3.Distance(c.position, nokta) / kazaHizi;
            cocuk.Yuru(nokta, sure).ChainCallback(() =>
            {
                cocuk.BalonGizle();
                cocuk.Zipla(0.5f);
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
