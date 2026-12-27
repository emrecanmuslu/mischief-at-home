using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Tavan lambası (Seviye 36, 2026-12-14): gece odasında sıcak ışık. Işık düğmesine dokununca ("Dokunuldu isik → kapali/acik")
    /// yumuşakça söner/yanar; sönünce ortam ışığı da kısılır (oda kararır), yanınca eski haline döner. Update yok: olay dinler.
    /// Ortak ışık kuralı (2026-12-27): gece bölümünde lamba sönünce gece görüşü açılır, yanınca kapanır (BolumYoneticisi.GeceIsik).
    /// </summary>
    public class OdaLambasi : MonoBehaviour, IBaslangicDurumu
    {
        public Light isik;
        public string dugme = "isik";
        [Tooltip("Sönünce ortam ışığının çarpanı")]
        [Range(0f, 1f)] public float karanlik = 0.5f;
        [Tooltip("Sönünce güneş/ay ışığının çarpanı (1: değişmez). Gündüz odası (S87, 2026-12-28): perdeli salon gerçekten kararır")]
        [Range(0f, 1f)] public float gunesCarpan = 1f;
        float guc, gunesGuc; bool sondu; Color ust, orta, alt; Tween ortamTw, gunesTw;

        void Awake() { if (isik != null) guc = isik.intensity; }
        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; if (isik != null) Tween.StopAll(isik); ortamTw.Stop(); gunesTw.Stop(); }

        /// Yerleşim durumu (2026-12-28): "karanlik=0.35;gunes=0.45".
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("karanlik", out var k)) karanlik = DurumMetni.Sayi(k, karanlik);
            if (d.TryGetValue("gunes", out var g)) gunesCarpan = DurumMetni.Sayi(g, gunesCarpan);
        }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu || o.esya != dugme || isik == null) return;
            bool sondur = o.yer == "kapali";
            if (sondur == sondu) return;
            sondu = sondur;
            Tween.StopAll(isik); ortamTw.Stop();
            var gunes = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.gunes : null;
            if (sondur)
            {
                ust = RenderSettings.ambientSkyColor; orta = RenderSettings.ambientEquatorColor; alt = RenderSettings.ambientGroundColor;
                Tween.LightIntensity(isik, 0f, 0.35f, Ease.OutQuad);
                OrtamGec(1f, karanlik, 0.4f);
                if (gunes != null && gunesCarpan < 1f) { gunesTw.Stop(); gunesGuc = gunes.intensity; gunesTw = Tween.LightIntensity(gunes, gunesGuc * gunesCarpan, 0.45f, Ease.OutQuad); }
                if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.GeceIsik(false);
            }
            else
            {
                Tween.LightIntensity(isik, guc, 0.25f, Ease.OutQuad);
                OrtamGec(karanlik, 1f, 0.3f);
                if (gunes != null && gunesCarpan < 1f) { gunesTw.Stop(); gunesTw = Tween.LightIntensity(gunes, gunesGuc, 0.3f, Ease.OutQuad); }
                if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.GeceIsik(true);
            }
        }

        // ortam ışığı yumuşak geçer (keskin geçiş yok)
        void OrtamGec(float a, float b, float sure)
        {
            ortamTw = Tween.Custom(this, a, b, sure, (l, x) =>
            {
                RenderSettings.ambientSkyColor = l.ust * x; RenderSettings.ambientEquatorColor = l.orta * x; RenderSettings.ambientGroundColor = l.alt * x;
            }, Ease.OutQuad);
        }
    }
}
