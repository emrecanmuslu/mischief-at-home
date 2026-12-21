using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Dünya haritasının ağır içeriği (performans paketi 4, 2026-12-21): üç dünyanın kaydırılan yolları (120 seviye düğümü, yıldızlar,
    /// madalyonlar, süsler; ~4.800 nesne) sahnede değil, Resources/Arayuz/HaritaIcerik prefabında. Harita ilk açıldığında
    /// HaritaEkrani bunu kaydırma alanına kurar ve bağlantıları buradan alır. Prefabı SahneKurucu ("Haritayı yeniden kur") üretir.
    /// </summary>
    public class HaritaIcerik : MonoBehaviour
    {
        public const string Yol = "Arayuz/HaritaIcerik";
        public RectTransform[] dunyaIcerik;
        public KeceDugme[] dugmeler;
        public TMP_Text[] numaralar;
        public Image[] yildizlar;
        public TMP_Text[] grupYildiz, grupBaslik, grupAd;
        public RectTransform isaret, onizleme;
        public Image onizlemeSimge;
    }
}
