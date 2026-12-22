using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sulama sıçraması (Dünya 1 · Sv20 "Sulama Kabı", 2026-12-14). Kazanın "nereye"sidir (Karalama kalıbı): bölüm yöneticisi
    /// çocuğu buraya koştururken Yaklasma'yı bir kez çağırır; çocuk varınca sulama kabından su şırıl şırıl akar: mavi damlalar
    /// birkaç dalgada sıçrar, ıslak "şıpır" sesleri bu noktadan (3B) gelir. Kırılma, toz, çarpma yok (kaza efekti Cizim).
    /// Update yok.
    /// </summary>
    public class B3_Sulama : Etkilesimli
    {
        [Tooltip("Bölüm yöneticisinin kaza koşu hızıyla aynı (metre/sn)")]
        public float kazaHizi = 2.4f;
        [Tooltip("Kaç dalga su")]
        public int dalga = 5;
        public Color suRengi = new(0.52f, 0.70f, 0.82f);

        bool basladi;

        protected override void OnEnable() { base.OnEnable(); basladi = false; }
        protected override void OnDisable() { base.OnDisable(); Tween.StopAll(this); }

        public override Vector3 Yaklasma(Vector3 kimden, float mesafe)
        {
            var nokta = base.Yaklasma(kimden, mesafe);
            if (!basladi)
            {
                basladi = true;
                var cc = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.cocuk : null; // varış: çocuğun gerçek yolu ve hız tavanı (mobil test 3)
                float varis = cc != null ? cc.VarisTahmini(nokta) : Vector3.Distance(kimden, nokta) / Mathf.Max(0.1f, kazaHizi);
                Tween.Delay(this, varis + 0.15f, s => s.Sula());
            }
            return nokta;
        }

        void Sula()
        {
            var s = Sequence.Create();
            for (int i = 0; i < dalga; i++)
            {
                int n = i;
                s.ChainCallback(this, k =>
                {
                    var p = k.transform.position + new Vector3(Random.Range(-0.12f, 0.12f), 0.05f, Random.Range(-0.12f, 0.12f));
                    Parcacik.Sac(p, n % 2 == 0 ? k.suRengi : k.suRengi * 1.12f, 7, 0.45f);
                    Ses.Cal3B(Ses.Tur.Sur, p, 0.55f, 1.7f + n * 0.08f, 8f);
                    if (n == 0) Titresim.Cal(Titresim.Tur.Hafif, 0.8f);
                });
                s.ChainDelay(0.22f);
            }
        }
    }
}
