using UnityEngine;

namespace Yaramaz
{
    /// Meta ev odası: boş duvar + zeminle başlar, eşyaları alınıp yerleştirildikçe dolar; hepsi alınınca oda biter.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Odası")]
    public class EvOdasi : ScriptableObject
    {
        /// Kimlik = varlık adı (Resources/Ev/Odalar/<ad>); kayıt anahtarı olduğundan ad değiştirilmez.
        public string kimlik => name;
        public string adAnahtar, adTr;
        [Tooltip("Zemin ızgarası (hücre). Hücre 0,25 m.")] public Vector2Int boyut = new(16, 12);
        [Tooltip("Duvar yüksekliği (hücre).")] public int duvarYukseklik = 10;
        [Tooltip("Duvar ve zemin keçe rengi (Kutu3B ile kurulur, seviye odalarıyla aynı yapı).")] public Color duvar = new(0.93f, 0.87f, 0.78f), zemin = new(0.84f, 0.70f, 0.52f);
        public EvEsyasi[] esyalar;
        [Min(0)] public int ipucuOdulu = 2;

        public string Ad => Dil.T(adAnahtar, adTr);
        public int ToplamFiyat { get { int t = 0; if (esyalar != null) foreach (var e in esyalar) if (e != null) t += e.fiyat; return t; } }
    }
}
