using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yakın görünüm (kaçış odası "büyük panel" kalıbının 3B hali, 2026-12-13): aynı nesnedeki açılır parça açılınca
    /// ev kamerası bu noktaya döner ve yakınlaşır; içindeki küçük düğmeler (şalter) rahatça dokunulur. Kapanınca yakınlaşma biter.
    /// </summary>
    [RequireComponent(typeof(Acilir))]
    public class Yakindan : MonoBehaviour
    {
        public Transform bakis;
        public float zoom = 2f;
        EvKamerasi kam;

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            var a = GetComponent<Acilir>();
            if (o.tur != OlayTuru.Dokunuldu || o.esya != a.kimlik) return;
            if (kam == null) kam = FindAnyObjectByType<EvKamerasi>(); // yalnız ilk açılışta bir kez
            if (kam == null) return;
            if (o.yer == "acik") kam.YakinBak((bakis != null ? bakis : transform).position, zoom);
            else if (o.yer == "kapali") kam.ZoomAyarla(1f);
        }
    }
}
