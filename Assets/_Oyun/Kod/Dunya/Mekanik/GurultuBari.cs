using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Uyuyan babanın gürültü barı (Dünya 1 yeni plan, mekanik 9; Seviye 36). Başının üstünde keçe çubuk (0–100) kameraya bakar.
    /// Gürültülü eşya (gurultululer) sert zemine konunca +yerSes, sandığa konunca +sandikSes eklenir; yumuşak eşya (minder)
    /// yakınındaysa (yalitimYaricap) yalnız +yumusakSes. Müzik kutusu çalarken bar saniyede ninni kadar düşer, kendiliğinden de
    /// yavaşça iner. 100 olunca baba sıçrar: "Dokunuldu kimlik uyandi". Update bar yalnız doluyken ya da ninni çalarken iner;
    /// her kare yalnız kenar göstergesinin görünürlüğüne bakar (bölüm oynanırken).
    /// D3-4 (kullanıcı kararı 2026-12-22, bölüm 120): (a) eşyayı bir yuvaya takmak/oturtmak (nokta yuva, ör. anahtar → kapiKilidi)
    /// sessizdir; yere/mobilyaya (serbest yuva) bırakmak gürültülü kalır. (b) Gürültü uyuyana uzaklıkla azalır: 1 m içinde tam,
    /// 6 m ve ötesinde %25, arası yumuşak eğri (bütün kaynaklar: eşya, tuzak tepeciği, pop-up). (c) Uyuyan ekranda değilken
    /// (öbür odada ya da kadraj dışında) ekran kenarında, onun yönünde küçük bir gösterge (GurultuGostergesi) çubuğu gösterir.
    /// </summary>
    public class GurultuBari : Etkilesimli, IBaslangicDurumu
    {
        public string[] gurultululer = { "ordek", "tavuk" };
        public string sandikKimlik = "sandikIci", minderKimlik = "minder", muzikKimlik = "muzikKutusu";
        public float yerSes = 45f, sandikSes = 15f, yumusakSes = 8f, yalitimYaricap = 0.6f, ninni = 25f, sonum = 3f;
        [Tooltip("Uzaklık sönümü: bu mesafe (m) içinde gürültü tam, 'uzak' ve ötesinde 'uzakOran' katı; arası yumuşak eğri")]
        public float yakin = 1f, uzak = 6f, uzakOran = 0.25f;
        public bool uzaklikSonumu = true;
        [Tooltip("Çubuğun dolan parçası (x ekseninde ölçeklenir, sol kenardan)")]
        public Transform dolgu; public Kutu3B dolguKutu;
        public float deger; bool muzik, uyandi;
        readonly System.Collections.Generic.Dictionary<string, string> sonYer = new();
        Vector3 dolguOlcek;

        /// Yerleşim durumu (2026-12-19): "gurultululer=ordek,anahtar;sandik=..;minder=..;muzik=..;yerSes=45".
        /// "uzaklik=0": uzaklık sönümü kapalı (eski davranış: her gürültü tam sayılır).
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("gurultululer", out var v)) gurultululer = DurumMetni.Liste(v);
            if (d.TryGetValue("sandik", out v)) sandikKimlik = v;
            if (d.TryGetValue("minder", out v)) minderKimlik = v;
            if (d.TryGetValue("muzik", out v)) muzikKimlik = v;
            if (d.TryGetValue("yerSes", out v)) yerSes = DurumMetni.Sayi(v, yerSes);
            if (d.TryGetValue("uzaklik", out v)) uzaklikSonumu = DurumMetni.Evet(v);
        }

        void Awake() { if (dolgu != null) dolguOlcek = dolgu.localScale; Ciz(); SesSimgesiEkle(); }

        /// Çubuğun başına küçük ses (hoparlör) simgesi (2026-12-27): ekran kenarındaki gürültü kartıyla aynı simge, ikisinin aynı
        /// şey olduğu anlaşılsın. Bir kez, kurulurken; çubukla birlikte kameraya döner (KamerayaBak çubuğun kökünde).
        void SesSimgesiEkle()
        {
            var bar = dolgu != null ? dolgu.parent : null; var ay = ArayuzAyarlari.Ornek;
            if (bar == null || ay == null || ay.sesSimge == null || bar.Find("SesSimge") != null) return;
            var g = new GameObject("SesSimge"); g.layer = bar.gameObject.layer;
            g.transform.SetParent(bar, false);
            g.transform.localPosition = new Vector3(-0.39f, 0f, -0.02f);
            var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = ay.sesSimge; sr.color = new Color(0.45f, 0.30f, 0.20f);
            float boy = Mathf.Max(0.001f, sr.sprite.bounds.size.y); g.transform.localScale = Vector3.one * (0.11f / boy);
        }
        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Duy; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Duy; GurultuGostergesi.Gizle(); horlaTw.Stop(); }

        // ---------------- horlama (ses entegrasyonu 2026-12-22) ----------------
        // Uyuyan ara ara horlar (baba; büyükanne aynı kayıtla daha ince ve kısık, karar 2026-12-22); gürültü arttıkça huzursuzlanır
        // (nefes atlar, perde oynar), gürültü gelince horlama kesilir ve biraz sonra sürer, uyanınca susar. Update eklenmez: Tween.Delay zinciri.
        Tween horlaTw; bool ortuBekledi;
        bool Horlar => kimlik == "baba" || kimlik == "buyukanne";
        void Start() { if (Horlar) HorlaPlanla(Random.Range(0.8f, 2f)); }
        void HorlaPlanla(float sn) { horlaTw.Stop(); horlaTw = Tween.Delay(this, sn, g => g.Horla()); }
        void Horla()
        {
            if (uyandi || !isActiveAndEnabled) return;
            // D6 (2026-12-22): yükleme örtüsü açıkken horlamaz (bölüm örtü altında kurulur); örtü kalkınca ilk horlama 0,8–2 sn sonra
            if (YuklemeEkrani.Acik) { ortuBekledi = true; HorlaPlanla(0.25f); return; }
            if (ortuBekledi) { ortuBekledi = false; HorlaPlanla(Random.Range(0.8f, 2f)); return; }
            float t = deger / 100f;
            bool nine = kimlik == "buyukanne";
            if (Random.value > 0.35f * t) // gürültü arttıkça bazı nefesler atlanır (huzursuz uyku)
                Ses.Cal3B(Ses.Tur.Horlama, BasYeri, nine ? 0.45f : 0.6f, (nine ? 1.25f : 1f) * (Random.Range(0.97f, 1.03f) - 0.06f * t), 10f);
            HorlaPlanla(Random.Range(3.4f, 4.6f) - 0.8f * t);
        }
        Vector3 BasYeri => (dolgu != null && dolgu.parent != null ? dolgu.parent.position : transform.position) + Vector3.down * 0.35f; // gürültü barının altı: uyuyanın başı

        void Duy(Olay o)
        {
            if (uyandi) return;
            if (o.tur == OlayTuru.Dokunuldu && o.esya == muzikKimlik && (o.yer == "calisti" || o.yer == "acik")) { muzik = true; return; }
            if (o.tur != OlayTuru.Konuldu || System.Array.IndexOf(gurultululer, o.esya) < 0) return;
            // kapak kapanınca aynı eşya "sandikKapali" diye yeniden duyurulur: sandık içindeki her yer tek ses sayılır
            bool sandikta = o.yer != null && o.yer.StartsWith("sandik");
            sonYer.TryGetValue(o.esya, out var onceki); sonYer[o.esya] = o.yer;
            if (sandikta && onceki != null && onceki.StartsWith("sandik")) return;
            // yuvaya takma/oturtma sessiz (D3-4a): nokta yuva (kilit, priz, takma yeri) gürültü yapmaz; serbest yuva (yer, raf, kanepe) yapar
            if (!sandikta && Etkilesimli.Bul(o.yer) is Yuva yv && !yv.serbest) return;
            var e = Etkilesimli.Bul(o.esya);
            bool yumusak = false;
            if (e != null && Etkilesimli.Bul(minderKimlik) is Etkilesimli m)
            {
                var d = m.transform.position - e.transform.position; d.y = 0;
                yumusak = d.magnitude < yalitimYaricap;
            }
            float ek = yumusak ? yumusakSes : sandikta ? sandikSes : o.yer == "cocuk" ? 0f : yerSes;
            if (ek <= 0f) return;
            Ekle(ek, e != null ? e.transform.position : transform.position);
        }

        /// Gürültü ekler (kaynak: sesin çıktığı yer). Uyuyana uzaklıkla azalır (UzaklikCarpani); çarpma sesi kaynağın kendi gürlüğüyle
        /// çalar (uzaklık sönümünü 3B ses zaten yapar). Uyandıktan sonra yeni gürültü sayılmaz (uyanma bir kez).
        public void Ekle(float ek, Vector3 kaynak)
        {
            if (uyandi || ek <= 0f) return;
            Ses.Cal3B(Ses.Tur.CarpmaPlastik, kaynak, Mathf.Clamp01(ek / 60f), 0.8f);
            ek *= UzaklikCarpani(kaynak);
            deger = Mathf.Min(100f, deger + ek);
            Tween.PunchScale(transform, transform.localScale * 0.1f * Mathf.Clamp01(ek / 30f + 0.3f), 0.3f, 6);
            GurultuGostergesi.Salla(ek);
            Ciz();
            if (deger >= 100f) Uyan();
            else if (Horlar) HorlaPlanla(Random.Range(1.6f, 2.4f)); // gürültüde horlama kesilir, biraz sonra sürer
        }

        /// Gürültünün uyuyana ulaşan payı: 'yakin' m içinde 1, 'uzak' m ve ötesinde 'uzakOran', arası smoothstep (yatay uzaklık).
        public float UzaklikCarpani(Vector3 kaynak)
        {
            if (!uzaklikSonumu) return 1f;
            var d = kaynak - transform.position; d.y = 0f;
            float t = Mathf.InverseLerp(yakin, Mathf.Max(yakin + 0.01f, uzak), d.magnitude);
            return Mathf.Lerp(1f, uzakOran, t * t * (3f - 2f * t));
        }

        void Uyan()
        {
            horlaTw.Stop();
            uyandi = true;
            Ses.Cal3B(Ses.Tur.Kaza, transform.position, 0.9f, 0.8f);
            Titresim.Cal(Titresim.Tur.Orta);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "uyandi");
        }

        void Update()
        {
            if (!uyandi && (deger > 0f || muzik))
            {
                deger = Mathf.Max(0f, deger - (sonum + (muzik ? ninni : 0f)) * Time.deltaTime);
                Ciz();
            }
            GostergeGuncelle();
        }

        // ---------------- ekran kenarı göstergesi (D3-4c, 2026-12-22) ----------------
        // Uyuyan görünmüyorsa (iki odalı bölümde öbür odada ya da kadraj dışında) ekran kenarında, onun yönünde küçük çubuk + uyku
        // simgesi; uyuyan görünürken dünyadaki çubuk yeter. Yalnız bölüm oynanırken (bu bileşen yalnız uyuyanlı bölümde var).
        // Her kare bir oda karşılaştırması (2-3 kutu) ve tek WorldToViewportPoint; raycast/Find yok.
        bool kayitGizledi;
        void GostergeGuncelle()
        {
            // açılış kaydı oynarken (KayitGeriSar) gürültü kartı da dünyadaki çubuk da görünmez (kullanıcı 2026-12-31): geçmişin görüntüsü
            bool kayit = KayitGeriSar.Acik; var bar = dolgu != null ? dolgu.parent : null;
            if (bar != null && bar != transform && kayit != kayitGizledi) { kayitGizledi = kayit; bar.gameObject.SetActive(!kayit); }
            var y = BolumYoneticisi.Etkin; var k = Mekanik.Kamera;
            if (kayit || uyandi || y == null || !y.Oynaniyor || k == null) { GurultuGostergesi.Gizle(); return; }
            var kd = KameraDegistirici.Etkin;
            bool baskaOda = kd != null && kd.OdalarFarkli && y.OdaNo(transform.position) != kd.EtkinOda;
            var p = dolgu != null && dolgu.parent != null ? dolgu.parent.position : transform.position + Vector3.up;
            var v = k.WorldToViewportPoint(p);
            bool gorunur = !baskaOda && v.z > 0f && v.x > 0.03f && v.x < 0.97f && v.y > 0.03f && v.y < 0.97f;
            if (gorunur) { GurultuGostergesi.Gizle(); return; }
            GurultuGostergesi.Guncelle(v, deger / 100f);
        }

        void Ciz()
        {
            if (dolgu == null) return;
            float t = deger / 100f;
            dolgu.localScale = new Vector3(Mathf.Max(0.001f, dolguOlcek.x * t), dolguOlcek.y, dolguOlcek.z);
            dolgu.localPosition = new Vector3(-dolguOlcek.x * (1f - t) * 0.5f, dolgu.localPosition.y, dolgu.localPosition.z);
            if (dolguKutu != null) dolguKutu.RenkCanli(Color.Lerp(new Color(0.45f, 0.72f, 0.42f), new Color(0.88f, 0.32f, 0.26f), t));
        }
    }

}
