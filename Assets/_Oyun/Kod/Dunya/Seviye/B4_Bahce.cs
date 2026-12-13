using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Dünya 1 · Bölüm 4 bahçe seviyeleri (Sv26–Sv30, Sv32) için bahçe suyu düzeni (2026-12-14). Seviye 7'nin BahceSuyu'su
    /// her bahçe bölümünde çocuğu çamurlar, su açılınca onu fıskiyeye koşturur; B4 seviyelerinde bu istenmez. Bu bileşen
    /// odadaki BahceSuyu'nu kapatır (Start'ı hiç çalışmaz) ve yalnız gereken parçayı kendisi yapar:
    ///  - musluk açılınca fıskiye döner, su yayları çıkar, çevresine damla saçar (kapanınca durur);
    ///  - elFiskiyesi (Sv28): odadaki fıskiye gizlenir, su çocuğun elindeki hortum tabancasından fışkırır;
    ///  - suAcikBaslar (Sv28): musluk kolu takılı, su açık başlar; kol sökülünce musluk kilitlenir (açıksa açık kalır);
    ///  - kapı kapatılırsa çocuk yanına gelince açar (kapı kolu 1 m, tam boyunda; kapalı kapının çarpıştırıcısı yok);
    ///  - paspasIzle (Sv32): paspas yere konunca çocuk üstünde durdukça "Dokunuldu paspas → silindi" yayınlanır.
    /// Update yok: seyrek döngüler (0,12–0,3 sn) yalnız ilgili an etkin; bölüm kapanınca hepsi durur.
    /// </summary>
    public class B4_Bahce : MonoBehaviour
    {
        [Header("Kimlikler")]
        public string musluk = "musluk";
        public string kol = "muslukKolu", kolYeri = "muslukYeri", kapi = "kapi", paspas = "paspas", fiskiye = "fiskiye";
        [Header("Seviyeye göre")]
        [Tooltip("Su açık başlar: kol musluğa takılıdır (Sv28)")]
        public bool suAcikBaslar;
        [Tooltip("Odadaki fıskiye gizlenir; su çocuğun elinden fışkırır (Sv28)")]
        public bool elFiskiyesi;
        [Tooltip("Paspasa basan çocuk ayaklarını siler: 'silindi' yayınlanır (Sv32)")]
        public bool paspasIzle;
        public Color suRengi = new(0.58f, 0.80f, 0.96f);
        public Color camurRengi = new(0.42f, 0.29f, 0.18f);

        BahceSuyu eski; Transform fiskiyeBasi; GameObject suGorunum; Vector3 suOlcek = Vector3.one;
        Cocuk cocuk; BolumYoneticisi yonetici; Kilit kilit; DokunEsya muslukD;
        Tween donme; Sequence damla, kapiTakip, paspasTakip;
        bool acik; float kapiBaslangic, paspasYakin, paspasYayin; int paspasSay;

        bool Oynaniyor => yonetici == null || yonetici.Oynaniyor;

        void Awake()
        {
            // oda bu yerleşimden önce kurulur; BahceSuyu'nun Start'ı (çamur) henüz çalışmadı
            eski = FindAnyObjectByType<BahceSuyu>();
            if (eski != null)
            {
                fiskiyeBasi = eski.fiskiyeBasi; suGorunum = eski.suGorunum;
                eski.enabled = false;
            }
            if (suGorunum != null) { suOlcek = suGorunum.transform.localScale; suGorunum.SetActive(false); }
            var m = Etkilesimli.Bul(musluk);
            if (m != null) { muslukD = m as DokunEsya; kilit = m.GetComponent<Kilit>(); }
            if (suAcikBaslar) KoluTak();
        }

        void Start()
        {
            yonetici = BolumYoneticisi.Etkin;
            cocuk = yonetici != null ? yonetici.cocuk : FindAnyObjectByType<Cocuk>();
            if (elFiskiyesi)
            {
                var f = Etkilesimli.Bul(fiskiye);
                if (f != null) foreach (var r in f.GetComponentsInChildren<Renderer>()) r.enabled = false;
            }
            if (suAcikBaslar) SuyuAc(true);
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;

        void OnDisable()
        {
            Olaylar.Oldu -= OlayGeldi;
            donme.Stop(); damla.Stop(); kapiTakip.Stop(); paspasTakip.Stop();
        }

        void OlayGeldi(Olay o)
        {
            switch (o.tur)
            {
                case OlayTuru.Dokunuldu when o.esya == musluk && o.yer == "acik": SuyuAc(false); break;
                case OlayTuru.Dokunuldu when o.esya == musluk && o.yer == "kapali": SuyuKapa(); break;
                case OlayTuru.Dokunuldu when o.esya == kapi && o.yer == "kapali": KapiyiBekle(); break;
                case OlayTuru.Alindi when o.esya == kol: KolAlindi(); break;
                case OlayTuru.Konuldu when paspasIzle && o.esya == paspas: PaspasBekle(); break;
            }
        }

        // ---------------- musluk ----------------
        /// Sv28: kol musluğun milinde, su açık. Kilit açık sayılır (musluk aç/kapa yapılabilir), kol yerinde kinematik durur.
        void KoluTak()
        {
            if (kilit != null) kilit.kapali = false;
            if (muslukD != null) { muslukD.tekSefer = false; muslukD.acik = true; }
            var k = Etkilesimli.Bul(kol) as SurukleEsya; var y = Etkilesimli.Bul(kolYeri);
            if (k == null) return;
            if (k.TryGetComponent<Rigidbody>(out var rb)) rb.isKinematic = true;
            if (y != null) k.transform.SetPositionAndRotation(y.transform.position, y.transform.rotation);
        }

        /// Kol söküldü: musluk artık çevrilemez. Su açıksa açık kalır (kolsuz musluk kapanmaz), kapalıysa kapalı kalır.
        void KolAlindi()
        {
            if (kilit == null || kilit.kapali) return;
            kilit.kapali = true;
            if (muslukD != null && muslukD.acik) muslukD.tekSefer = true; // ilk durumu kapalıydı: açıkken 'bitti' sayılır, dokununca yalnız sallanır
        }

        Vector3 FiskiyeYeri
        {
            get
            {
                if (fiskiyeBasi != null) return fiskiyeBasi.position;
                var f = Etkilesimli.Bul(fiskiye);
                return f != null ? f.transform.position : transform.position;
            }
        }

        /// Çocuğun elindeki tabancanın ağzı (yüzü yerel -z yönünde).
        Vector3 ElAgzi => cocuk != null ? cocuk.transform.position + Vector3.up * 0.62f - cocuk.transform.forward * 0.32f : transform.position;

        void SuyuAc(bool baslangic)
        {
            if (acik) return;
            acik = true;
            if (elFiskiyesi)
            {
                damla.Stop();
                damla = Sequence.Create(-1).ChainDelay(0.16f).ChainCallback(this, t => t.ElSac());
                if (!baslangic) Ses.Cal3B(Ses.Tur.Sur, ElAgzi, 0.6f, 0.6f, 10f);
                return;
            }
            if (suGorunum != null)
            {
                suGorunum.SetActive(true);
                suGorunum.transform.localScale = Vector3.zero;
                Tween.Scale(suGorunum.transform, suOlcek, 0.5f, Ease.OutBack);
            }
            donme.Stop();
            if (fiskiyeBasi != null)
                donme = Tween.Custom(this, 0f, 360f, 1.4f, (t, a) => t.fiskiyeBasi.localRotation = Quaternion.Euler(0f, a, 0f), Ease.Linear, -1);
            var p = FiskiyeYeri;
            Parcacik.Sac(p + Vector3.up * 0.2f, suRengi, 8, 0.7f);
            Ses.Cal3B(Ses.Tur.Sur, p, 0.7f, 0.55f, 10f); // su fışkırması (ayrı su sesi yok)
            damla.Stop();
            damla = Sequence.Create(-1).ChainDelay(0.3f).ChainCallback(this, t => t.Sac());
        }

        void SuyuKapa()
        {
            if (!acik) return;
            acik = false;
            damla.Stop(); donme.Stop();
            if (elFiskiyesi) { Parcacik.Sac(ElAgzi, suRengi, 3, 0.2f); return; }
            if (suGorunum != null) Tween.Scale(suGorunum.transform, Vector3.zero, 0.3f, Ease.InBack).OnComplete(suGorunum, g => g.SetActive(false));
            Parcacik.Sac(FiskiyeYeri + Vector3.up * 0.1f, suRengi, 4, 0.3f);
        }

        /// Fıskiyenin çevresine su damlaları (süs, rastgele).
        void Sac()
        {
            var p = FiskiyeYeri; var r = Random.insideUnitCircle * 0.7f;
            Parcacik.Sac(new Vector3(p.x + r.x, p.y + 0.35f, p.z + r.y), suRengi, 3, 0.45f);
        }

        /// Elden fışkıran su (Sv28): tabancanın ağzından öne doğru, yerde küçük sıçrama.
        void ElSac()
        {
            if (cocuk == null) return;
            var a = ElAgzi;
            Parcacik.Sac(a, suRengi, 2, 0.35f);
            var on = -cocuk.transform.forward; on.y = 0;
            var yer = cocuk.transform.position + on.normalized * (0.7f + Random.value * 0.4f) + cocuk.transform.right * (Random.value - 0.5f) * 0.4f;
            Parcacik.Sac(new Vector3(yer.x, 0.05f, yer.z), suRengi, 2, 0.3f);
        }

        // ---------------- kapı ----------------
        /// Kapı kapatıldı: çocuk yanına gelince kolu tutup açar (12 sn izlenir).
        void KapiyiBekle()
        {
            kapiTakip.Stop();
            kapiBaslangic = Time.time;
            kapiTakip = Sequence.Create(-1).ChainDelay(0.12f).ChainCallback(this, t => t.KapiIzle());
        }

        void KapiIzle()
        {
            var k = Etkilesimli.Bul(kapi) as DokunEsya;
            if (k == null || k.acik || cocuk == null || Time.time - kapiBaslangic > 12f) { kapiTakip.Stop(); return; }
            var f = cocuk.transform.position - k.transform.position; f.y = 0f;
            if (f.magnitude < 0.85f) { k.Dokun(); kapiTakip.Stop(); }
        }

        // ---------------- paspas (Sv32) ----------------
        /// Paspas yere kondu: çocuk üstünde ~0,6 sn durunca ayaklarını siler (çamur topakları paspasa), "silindi" yayınlanır.
        /// Çocuk paspasta durdukça 0,5 sn arayla yinelenir (plan değişiminin 1 sn'lik boşluğunda olay kaybolmasın);
        /// iz bölüm boyunca seyrek (0,2 sn) sürer, bölüm bitince durur.
        void PaspasBekle()
        {
            if (paspasTakip.isAlive) return;
            paspasYakin = 0f; paspasYayin = 0f; paspasSay = 0;
            paspasTakip = Sequence.Create(-1).ChainDelay(0.2f).ChainCallback(this, t => t.PaspasIzle(0.2f));
        }

        void PaspasIzle(float dt)
        {
            var pp = Etkilesimli.Bul(paspas);
            if (pp == null || cocuk == null || (yonetici != null && !yonetici.Oynaniyor && paspasSay > 0)) { paspasTakip.Stop(); return; }
            var f = cocuk.transform.position - pp.transform.position; f.y = 0f;
            if (f.magnitude > 0.4f || cocuk.Yuruyor) { paspasYakin = 0f; paspasSay = 0; return; }
            paspasYakin += dt;
            if (paspasYakin < 0.6f) return;
            if (paspasSay == 0)
            {
                // ilk siliş: ayak sürtme hissi (çamur paspasa döner, kısa sürtme sesi)
                Parcacik.Sac(pp.transform.position + Vector3.up * 0.04f, camurRengi, 7, 0.3f);
                Ses.Cal3B(Ses.Tur.Sur, pp.transform.position, 0.5f, 1.3f, 8f);
                Tween.PunchScale(pp.transform, new Vector3(0.06f, 0f, 0.06f), 0.4f, 6);
                paspasYayin = 0f;
            }
            paspasSay++;
            paspasYayin -= dt;
            if (paspasYayin > 0f) return;
            paspasYayin = 0.5f;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, paspas, "silindi");
        }
    }
}
