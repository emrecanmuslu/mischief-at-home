using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çamaşır ipi (TestFlight, 2026-12-27, Seviye 32 "Yağmur Geliyor"): ipteki gömlek, elbise, mendil, çorap süs olarak duruyordu;
    /// oyuncu çarşafı toplayınca öbürlerinin de toplanması gerektiğini sanıyor, alamıyordu. Bölüm yerleşiminde durum "bos" verilirse
    /// süs çamaşırlar ve mandalları gizlenir: ipte yalnız bölümün eşyası (çarşaf) kalır. Update yok.
    /// </summary>
    public class CamasirIpi : MonoBehaviour, IBaslangicDurumu
    {
        static readonly string[] Susler = { "Gomlek", "GomlekYaka", "Elbise", "Mendil", "Corap", "MandalMavi", "MandalSari" };

        public void BaslangicDurumu(string durum)
        {
            if (durum != "bos") return;
            var model = transform.Find("Model"); if (model == null) return;
            foreach (var ad in Susler) { var t = model.Find(ad); if (t != null) t.gameObject.SetActive(false); }
        }
    }
}
