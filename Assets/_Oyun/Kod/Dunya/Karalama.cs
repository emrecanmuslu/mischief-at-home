using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Duvar karalaması (Seviye 4, koridor, 2026-12-13): çocuk duvara (ya da duvara asılmış resim defterine) çizerse
    /// çizgiler ucundan uzayarak tek tek belirir. Bu nesne kazanın "nereye"sidir: bölüm yöneticisi kazada çocuğu buraya
    /// koştururken Yaklasma'yı bir kez çağırır; varış süresi (uzaklık / kaza hızı) dolunca çizim başlar.
    /// Boya kalemi önceden çocuğa verilmişse renkli çizgiler de çıkar ve kalem kutusu çocukla birlikte duvar dibine seker.
    /// Update yok: yalnız olay ve tween. Bölüm yeniden kurulunca oda yeniden oluşur, çizgiler temiz başlar.
    /// </summary>
    public class Karalama : Etkilesimli, IVarisTepkisi
    {
        [Tooltip("Ruj çizgileri (sırayla belirir). Her biri ucundaki eksenden (yerel x) uzar")]
        public Transform[] cizgiler;
        [Tooltip("Boya kalemi çocuğa verildiyse eklenen renkli çizgiler")]
        public Transform[] renkliCizgiler;
        [Tooltip("Çizgilerin kökü (yerel z duvarın içine bakar): kâğıt asılıysa kâğıdın önüne alınır")]
        public Transform kok;
        [Tooltip("Çıplak duvarda / asılı kâğıtta çizgilerin duvardan uzaklığı (metre)")]
        public float duvarPayi = 0.006f, kagitPayi = 0.03f;
        [Tooltip("Resim defterinin asıldığı duvar yuvası (doluysa çizim kâğıdın üstüne)")]
        public Yuva kagitYuvasi;
        [Tooltip("Boya kalemi eşyasının kimliği")]
        public string kalem = "boyaKalemi";
        [Tooltip("Bölüm yöneticisinin kaza koşu hızıyla aynı (metre/sn): çizim çocuk varınca başlar")]
        public float kazaHizi = 2.4f;
        [Tooltip("Bir çizginin çizilme süresi (sn)")]
        public float cizgiSuresi = 0.05f;
        public Color rujRengi = new(0.80f, 0.18f, 0.25f);

        bool kalemVerildi, basladi;

        void Awake()
        {
            Gizle(cizgiler); Gizle(renkliCizgiler);
        }

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += OlayGeldi; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= OlayGeldi; }

        static void Gizle(Transform[] l) { if (l != null) foreach (var t in l) if (t != null) t.gameObject.SetActive(false); }

        /// Boya kalemi çocuğa verildi mi (renkli karalama için)? Geri alınırsa sayılmaz.
        void OlayGeldi(Olay o)
        {
            if (o.esya != kalem) return;
            if (o.tur == OlayTuru.Konuldu) kalemVerildi = o.yer == "cocuk";
            else if (o.tur == OlayTuru.Alindi) kalemVerildi = false;
        }

        /// Kaza başlıyor: çocuğun duracağı yer döner; varınca çizim başlar (bir kez).
        public override Vector3 Yaklasma(Vector3 kimden, float mesafe)
        {
            var nokta = base.Yaklasma(kimden, mesafe);
            if (!basladi)
            {
                basladi = true;
                var cc = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.cocuk : null; // varış: çocuğun gerçek yolu ve hız tavanı (mobil test 3)
                float varis = cc != null ? cc.VarisTahmini(nokta) : Vector3.Distance(kimden, nokta) / Mathf.Max(0.1f, kazaHizi);
                Basla(varis, nokta);
            }
            return nokta;
        }

        /// Çocuk çizim yerine vardı ve bu bir başarı (Durum.varincaTetik, 2026-12-14): kâğıt asılıysa kâğıda çizer.
        public void CocukVardi()
        {
            if (basladi) return;
            basladi = true;
            var y = BolumYoneticisi.Etkin;
            Basla(0f, y != null && y.cocuk != null ? y.cocuk.transform.position : transform.position);
        }

        void Basla(float varis, Vector3 durak)
        {
            bool kagit = kagitYuvasi != null && kagitYuvasi.dolu != null;
            if (kok != null) kok.localPosition = new Vector3(0f, 0f, -(kagit ? kagitPayi : duvarPayi));
            // kalemler de gelir: kutu çocukla birlikte duvar dibine seker (kalemleri kapıp koştu)
            if (kalemVerildi && Bul(kalem) is SurukleEsya k && k.gameObject.activeInHierarchy && !k.Tutuluyor && !k.kirikMi && !k.kilitli)
            {
                var yan = transform.right; yan.y = 0f;
                var hedef = durak + (yan.sqrMagnitude > 0.0001f ? yan.normalized : Vector3.forward) * 0.32f;
                hedef.y = 0.02f;
                k.Hopla(hedef, Mathf.Clamp(varis, 0.35f, 1.2f));
            }
            Tween.Delay(this, varis + 0.12f, c => c.Ciz());
        }

        void Ciz()
        {
            var liste = new System.Collections.Generic.List<Transform>();
            if (cizgiler != null) liste.AddRange(cizgiler);
            if (kalemVerildi && renkliCizgiler != null) liste.AddRange(renkliCizgiler);
            var s = Sequence.Create();
            for (int i = 0; i < liste.Count; i++)
            {
                var c = liste[i]; if (c == null) continue;
                bool ses = i % 3 == 0;
                s.ChainCallback(c, t =>
                {
                    var o = t.localScale; o.x = 0.001f; t.localScale = o;
                    t.gameObject.SetActive(true);
                    if (ses) Ses.Cal3B(Ses.Tur.Cizim, t.position, 0.45f, 1f, 8f); // boya kalemi karalaması, duvardan
                });
                s.Chain(Tween.ScaleX(c, 1f, cizgiSuresi, Ease.OutQuad));
            }
            var p = kok != null ? kok.position : transform.position;
            s.ChainCallback(this, k => Parcacik.Sac(p, k.rujRengi, 6, 0.25f));
        }
    }
}
