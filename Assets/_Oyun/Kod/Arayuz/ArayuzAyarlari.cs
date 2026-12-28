using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ortak görünüm ayarları (tek dosya): keçe dokuları, yazı tipleri, renk paleti, dünya malzemeleri.
    /// Resources/ArayuzAyarlari.asset olarak durur; bütün arayüz ve kodla kurulan nesneler buradan okur.
    /// </summary>
    [CreateAssetMenu(menuName = "Yaramaz/Arayüz Ayarları")]
    public class ArayuzAyarlari : ScriptableObject
    {
        static ArayuzAyarlari ornek;
        public static ArayuzAyarlari Ornek => ornek != null ? ornek : (ornek = Resources.Load<ArayuzAyarlari>("ArayuzAyarlari"));

        [Header("Keçe dokuları")]
        public Sprite keceSprite;
        public Sprite dikisSprite;
        public Sprite golgeSprite;
        [Tooltip("Başarıda çocuğun başındaki kalp (2026-12-15)")] public Sprite kalp;
        [Tooltip("Ses (hoparlör) simgesi: gürültü çubuklarının başı (kenar kartı ve uyuyanın başındaki çubuk, 2026-12-27)")] public Sprite sesSimge;
        [Tooltip("Bonus seviyenin fiyonku: harita düğümü ve yükleme kartı (2026-12-28)")] public Sprite fiyonk;

        [Header("Yazı tipleri (Baloo 2, Türkçe harfler tam)")]
        public TMP_FontAsset baslikYazi;   // ExtraBold
        public TMP_FontAsset govdeYazi;    // SemiBold

        [Header("Keçe paleti (tur1 · Keçe ve karton)")]
        public Color kiremit = new(0.784f, 0.376f, 0.290f);   // #c8604a kalp/can
        public Color turuncu = new(0.851f, 0.439f, 0.306f);   // #d9704e oyna
        public Color camgobegi = new(0.373f, 0.580f, 0.533f); // #5f9488
        public Color mor = new(0.490f, 0.416f, 0.659f);       // #7d6aa8
        public Color hardal = new(0.886f, 0.643f, 0.255f);    // #e2a441 ipucu
        public Color kahve = new(0.541f, 0.416f, 0.333f);     // #8a6a55 rozet
        public Color krem = new(0.984f, 0.953f, 0.894f);      // #fbf3e4 pano
        public Color tepsi = new(0.722f, 0.584f, 0.455f);     // #b89574
        public Color yaziKahve = new(0.290f, 0.220f, 0.173f); // #4a382c
        public Color yildizSari = new(1f, 0.843f, 0.416f);    // #ffd76a

        [Header("Dünya malzemeleri")]
        public Material plastik;
        public Material ahsap;
        public Material duzRenk;
        [Tooltip("Saydamlaşma için eşleri (kamera ile hedef arasına girince)")]
        public Material plastikSaydam, ahsapSaydam, duzSaydam;
        [Tooltip("Sürüklenen eşyanın bırakılacağı yeri gösteren yumuşak gölge")]
        public Material izMalzemesi;
    }
}
