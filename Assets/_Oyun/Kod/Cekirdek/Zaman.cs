using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Oyun zamanı (ağır çekim). Time.timeScale ile birlikte fizik adımını da ölçekler (ağır çekimde fizik akıcı kalsın).
    /// Oyuncunun parmağıyla tuttuğu eşya ağır çekimden etkilenmez (SurukleEsya Olcek'e böler).
    /// Geçişler gerçek zamanla (unscaled) yapılır.
    /// </summary>
    public static class Zaman
    {
        const float FizikAdimi = 0.02f;
        static Tween gecis;

        public static float Olcek => Time.timeScale;
        public static bool Yavas => Time.timeScale < 0.99f;

        /// Zamanı verilen ölçeğe yumuşakça getirir (sure: gerçek saniye).
        public static void Ayarla(float olcek, float sure = 0.25f)
        {
            gecis.Stop();
            olcek = Mathf.Clamp(olcek, 0.02f, 1f);
            if (sure <= 0f) { Uygula(olcek); return; }
            gecis = Tween.Custom(Time.timeScale, olcek, sure, Uygula, Ease.OutCubic, useUnscaledTime: true);
        }

        public static void Normal(float sure = 0f) => Ayarla(1f, sure);

        static void Uygula(float o)
        {
            Time.timeScale = o;
            Time.fixedDeltaTime = FizikAdimi * o;
        }
    }
}
