using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Tavan lambası (Seviye 36, 2026-12-14): gece odasında sıcak ışık. Işık düğmesine dokununca ("Dokunuldu isik → kapali/acik")
    /// yumuşakça söner/yanar; sönünce ortam ışığı da kısılır (oda kararır), yanınca eski haline döner. Update yok: olay dinler.
    /// Ortak ışık kuralı (2026-12-27): gece bölümünde lamba sönünce gece görüşü açılır, yanınca kapanır (BolumYoneticisi.GeceIsik).
    /// </summary>
    public class OdaLambasi : MonoBehaviour
    {
        public Light isik;
        public string dugme = "isik";
        [Tooltip("Sönünce ortam ışığının çarpanı")]
        [Range(0f, 1f)] public float karanlik = 0.5f;
        float guc; bool sondu; Color ust, orta, alt;

        void Awake() { if (isik != null) guc = isik.intensity; }
        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; if (isik != null) Tween.StopAll(isik); }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu || o.esya != dugme || isik == null) return;
            bool sondur = o.yer == "kapali";
            if (sondur == sondu) return;
            sondu = sondur;
            Tween.StopAll(isik);
            if (sondur)
            {
                ust = RenderSettings.ambientSkyColor; orta = RenderSettings.ambientEquatorColor; alt = RenderSettings.ambientGroundColor;
                Tween.LightIntensity(isik, 0f, 0.35f, Ease.OutQuad);
                RenderSettings.ambientSkyColor = ust * karanlik; RenderSettings.ambientEquatorColor = orta * karanlik; RenderSettings.ambientGroundColor = alt * karanlik;
                if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.GeceIsik(false, karanlik: false);
            }
            else
            {
                Tween.LightIntensity(isik, guc, 0.25f, Ease.OutQuad);
                RenderSettings.ambientSkyColor = ust; RenderSettings.ambientEquatorColor = orta; RenderSettings.ambientGroundColor = alt;
                if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.GeceIsik(true);
            }
        }
    }
}
