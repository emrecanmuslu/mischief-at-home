using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Uyuyan babanın gürültü barı (Dünya 1 yeni plan, mekanik 9; Seviye 36). Başının üstünde keçe çubuk (0–100) kameraya bakar.
    /// Gürültülü eşya (gurultululer) sert zemine konunca +yerSes, sandığa konunca +sandikSes eklenir; yumuşak eşya (minder)
    /// yakınındaysa (yalitimYaricap) yalnız +yumusakSes. Müzik kutusu çalarken bar saniyede ninni kadar düşer, kendiliğinden de
    /// yavaşça iner. 100 olunca baba sıçrar: "Dokunuldu kimlik uyandi". Update yalnız bar doluyken ya da ninni çalarken iş yapar.
    /// </summary>
    public class GurultuBari : Etkilesimli
    {
        public string[] gurultululer = { "ordek", "tavuk" };
        public string sandikKimlik = "sandik", minderKimlik = "minder", muzikKimlik = "muzikKutusu";
        public float yerSes = 60f, sandikSes = 55f, yumusakSes = 8f, yalitimYaricap = 0.6f, ninni = 25f, sonum = 3f;
        [Tooltip("Çubuğun dolan parçası (x ekseninde ölçeklenir, sol kenardan)")]
        public Transform dolgu; public Kutu3B dolguKutu;
        public float deger; bool muzik, uyandi;
        Vector3 dolguOlcek;

        void Awake() { if (dolgu != null) dolguOlcek = dolgu.localScale; Ciz(); }
        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Duy; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Duy; }

        void Duy(Olay o)
        {
            if (uyandi) return;
            if (o.tur == OlayTuru.Dokunuldu && o.esya == muzikKimlik && (o.yer == "calisti" || o.yer == "acik")) { muzik = true; return; }
            if (o.tur != OlayTuru.Konuldu || System.Array.IndexOf(gurultululer, o.esya) < 0) return;
            var e = Etkilesimli.Bul(o.esya);
            bool yumusak = false;
            if (e != null && Etkilesimli.Bul(minderKimlik) is Etkilesimli m)
            {
                var d = m.transform.position - e.transform.position; d.y = 0;
                yumusak = d.magnitude < yalitimYaricap;
            }
            float ek = yumusak ? yumusakSes : o.yer == sandikKimlik ? sandikSes : o.yer == "cocuk" ? 0f : yerSes;
            if (ek <= 0f) return;
            Ekle(ek, e != null ? e.transform.position : transform.position);
        }

        public void Ekle(float ek, Vector3 kaynak)
        {
            deger = Mathf.Min(100f, deger + ek);
            Ses.Cal3B(Ses.Tur.CarpmaPlastik, kaynak, Mathf.Clamp01(ek / 60f), 0.8f);
            Tween.PunchScale(transform, transform.localScale * 0.1f, 0.3f, 6);
            Ciz();
            if (deger >= 100f) Uyan();
        }

        void Uyan()
        {
            uyandi = true;
            Ses.Cal3B(Ses.Tur.Kaza, transform.position, 0.9f, 0.8f);
            Titresim.Cal(Titresim.Tur.Orta);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "uyandi");
        }

        void Update()
        {
            if (uyandi || (deger <= 0f && !muzik)) return;
            deger = Mathf.Max(0f, deger - (sonum + (muzik ? ninni : 0f)) * Time.deltaTime);
            Ciz();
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

    /// <summary>
    /// Koşul birleştirici (2026-12-15, "iki koşul da tamamlanınca" adımları): her koşul "Tur esya yer" (ör. "Dokunuldu supurge temizledi",
    /// "Konuldu pecete cocuk"); her eşyanın son olayına bakılır. Hepsi sağlanınca bir kez "Dokunuldu kimlik tamam" yayınlanır.
    /// </summary>
    public class KosulBirlestir : Etkilesimli
    {
        public string[] kosullar;
        readonly System.Collections.Generic.Dictionary<string, string> son = new();
        readonly System.Collections.Generic.HashSet<string> olanlar = new();
        bool bitti;
        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Duy; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Duy; }

        void Duy(Olay o)
        {
            if (bitti || o.esya == kimlik) return;
            string anahtar = o.tur + " " + o.esya;
            if (o.tur == OlayTuru.Alindi) { son.Remove(OlayTuru.Konuldu + " " + o.esya); return; }
            son[anahtar] = o.yer;
            olanlar.Add(o.tur + " " + o.esya + " " + o.yer); // anlık olaylar (temizledi, yuzTemiz) kalıcı sayılır
            foreach (var k in kosullar)
            {
                var p = k.Split(' ');
                if (p.Length < 3) continue;
                bool konum = p[0] == nameof(OlayTuru.Konuldu);
                if (konum ? !(son.TryGetValue(p[0] + " " + p[1], out var y) && y == p[2]) : !olanlar.Contains(k)) return;
            }
            bitti = true;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "tamam");
        }
    }
}
