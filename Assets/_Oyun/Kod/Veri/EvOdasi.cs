using UnityEngine;

namespace Yaramaz
{
    /// Meta ev odası: boş duvar + zeminle başlar, eşyaları alınıp yerleştirildikçe dolar; hepsi alınınca oda biter.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Odası")]
    public class EvOdasi : ScriptableObject
    {
        [Tooltip("Kalıcı kimlik (kayıt anahtarı); değişmez.")] public string kimlik;
        public string adAnahtar, adTr;
        [Tooltip("Zemin ızgarası (hücre). Hücre 0,25 m.")] public Vector2Int boyut = new(16, 12);
        [Tooltip("Duvar yüksekliği (hücre).")] public int duvarYukseklik = 10;
        public Material duvar, zemin;
        public EvEsyasi[] esyalar;
        [Min(0)] public int ipucuOdulu = 2;

        public string Ad => Dil.T(adAnahtar, adTr);
        public int ToplamFiyat { get { int t = 0; if (esyalar != null) foreach (var e in esyalar) if (e != null) t += e.fiyat; return t; } }
    }
}
