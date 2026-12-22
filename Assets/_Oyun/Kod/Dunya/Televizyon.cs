using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Televizyon: kumandayla açılır; ekranda çizgi film renkleri döner (renk tween'i, Update yok).
    /// Çocuk çizgi filme koşar (bölüm verisi: hedef "tv"). Bölüm yeniden kurulunca kapalı başlar.
    /// </summary>
    public class Televizyon : Etkilesimli, IBaslangicDurumu
    {
        public Kutu3B ekran;
        [Tooltip("Hazır modelin ekran/cam parçası (Kutu3B yerine; ör. fener camı)")]
        public Renderer ekranR;
        public Color kapaliRenk = new(0.08f, 0.09f, 0.10f);
        static readonly Color[] Renkler = { new(0.95f, 0.62f, 0.30f), new(0.42f, 0.72f, 0.88f), new(0.98f, 0.85f, 0.42f), new(0.55f, 0.80f, 0.48f), new(0.90f, 0.48f, 0.55f) };
        public bool acik;
        Sequence dongu;

        void Awake() => Boya(kapaliRenk);
        protected override void OnDisable() { base.OnDisable(); dongu.Stop(); }

        void Boya(Color r) { if (ekran != null) ekran.RenkCanli(r); else if (ekranR != null) Parca.CanliBoya(ekranR, r); }

        /// Başlangıç durumu "tvAcik" (Seviye 76, 2026-12-20): gece çizgi film açık başlar; kumandayla kapatılır.
        public void BaslangicDurumu(string durum) { if (durum == "tvAcik") Ac(); } // çekmeceler "acik" ile açılmasın diye ayrı ad

        /// Kumandayla kapatma (2026-12-20): renk döngüsü durur, ekran kısa bir beyaz çizgiyle söner (eski tüp gibi).
        public void Kapat()
        {
            if (!acik) return;
            acik = false;
            dongu.Stop();
            var yer = ekran != null ? ekran.transform.position : ekranR != null ? ekranR.transform.position : transform.position + Vector3.up * 0.5f;
            Ses.Cal3B(Ses.Tur.TvKapanma, transform.position, 0.9f, 1f, 10f); // tüplü televizyon kapanma tıkı
            Boya(Color.white);
            Tween.Custom(this, 0f, 1f, 0.35f, (t, x) => t.Boya(Color.Lerp(Color.white, t.kapaliRenk, x)), Ease.OutQuad);
            Parcacik.Sac(yer, new Color(0.85f, 0.9f, 1f), 3, 0.15f);
        }

        /// Ekranın dünya merkezi (kamera televizyona dönerken bakılan yer).
        public Vector3 EkranMerkezi => ekran != null ? ekran.transform.position : ekranR != null ? ekranR.bounds.center : transform.position + Vector3.up * 0.5f;

        public void Ac()
        {
            if (acik) return;
            acik = true;
            Parcacik.Sac(ekran != null ? ekran.transform.position : ekranR != null ? ekranR.transform.position : transform.position + Vector3.up * 0.5f, Color.white, 6, 0.3f);
            Ses.Cal3B(Ses.Tur.TvAcilis, transform.position, 0.8f, 1f, 12f); // tık + parazit + tüp vınlaması
            // açılış parlaması, sonra renkler sırayla akar (çizgi film)
            dongu = Sequence.Create(-1);
            for (int k = 0; k < Renkler.Length; k++)
            {
                var a = Renkler[k]; var b = Renkler[(k + 1) % Renkler.Length];
                dongu.Chain(Tween.Custom(this, 0f, 1f, 0.45f, (t, x) => { var c = Color.Lerp(a, b, x); t.Boya(c); }));
            }
        }
    }
}
