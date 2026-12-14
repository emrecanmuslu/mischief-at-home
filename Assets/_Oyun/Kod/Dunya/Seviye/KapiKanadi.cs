using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Dış kapının menteşeli kanadı (Koridor, Bölüm 2 · Seviye 13, 2026-12-14). Başta kapalı; oda durumu "kapiAralik" ise
    /// dışarı (sahanlığa) doğru hafif aralık durur (dışarıdan merdiven boşluğu görünür). Kazada (Kaza.tetik / varincaTetik) çocuk kolu
    /// çekince gıcırdayarak ardına kadar açılır. Bölüm başarıyla bitince (annesi) kapıyı kapatır: tok kapanma sesi.
    /// Update yok.
    /// </summary>
    public class KapiKanadi : Etkilesimli, IBaslangicDurumu, IVarisTepkisi
    {
        [Tooltip("Aralıkken içeri açılma açısı (derece)")]
        public float aralik = -24f;
        [Tooltip("Ardına kadar açılınca açı (derece)")]
        public float acik = -82f;

        Quaternion kapali; bool hazir;
        Tween tw;

        void Awake() { kapali = transform.localRotation; hazir = true; }

        protected override void OnEnable()
        {
            base.OnEnable();
            if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.Basarildi += Basari;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.Basarildi -= Basari;
            tw.Stop(); kapanis.Stop(); // seviye sökülürken bekleyen çarpma sesi silinmiş kapıya düşmesin (2026-12-15)
        }

        Tween kapanis;

        public void BaslangicDurumu(string durum)
        {
            if (!hazir) { kapali = transform.localRotation; hazir = true; }
            tw.Stop();
            transform.localRotation = durum == "kapiAralik" ? kapali * Quaternion.Euler(0f, aralik, 0f) : kapali;
            // yönetici bileşen sonradan kurulduysa başarıya burada abone olur
            if (BolumYoneticisi.Etkin != null) { BolumYoneticisi.Etkin.Basarildi -= Basari; BolumYoneticisi.Etkin.Basarildi += Basari; }
        }

        /// Çocuk kolu çekti: kapı ardına kadar açılır (gıcırtı, hafif sallanma).
        public void CocukVardi()
        {
            tw.Stop();
            Ses.Cal3B(Ses.Tur.Kapak, transform.position, 0.7f, 0.65f, 14f);
            tw = Tween.LocalRotation(transform, kapali * Quaternion.Euler(0f, acik, 0f), 0.9f, Ease.OutBack);
        }

        void Basari(int _)
        {
            if (Quaternion.Angle(transform.localRotation, kapali) < 1f) return;
            // annesi kapıyı kapatır: önce yavaş, sonda tok bir çarpma
            tw.Stop();
            tw = Tween.LocalRotation(transform, kapali, 0.7f, Ease.InQuad, startDelay: 0.6f);
            kapanis = Tween.Delay(this, 1.3f, k =>
            {
                Ses.Cal3B(Ses.Tur.Kapak, k.transform.position, 1f, 0.8f, 16f);
                Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            });
        }
    }
}
