using System.Collections.Generic;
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
        [Tooltip("Oda şekli: her satır bir sıra hücre, ilk satır en arka sıra; '#' zemin, '.' boş. Boşsa tam dikdörtgen.")]
        [TextArea(4, 16)] public string sekil;
        [Tooltip("Odanın evdeki yeri (hücre; adada odalar yan yana dizilir).")] public Vector2Int konum;
        public Color cati = new(0.70f, 0.33f, 0.25f);
        public EvEsyasi[] esyalar;
        [Min(0)] public int ipucuOdulu = 2;

        public string Ad => Dil.T(adAnahtar, adTr);

        bool[,] maske;
        /// (x, y) hücresi odanın zemini mi (y = 0 en ön sıra).
        public bool Hucre(int x, int y)
        {
            if (x < 0 || y < 0 || x >= boyut.x || y >= boyut.y) return false;
            if (string.IsNullOrWhiteSpace(sekil)) return true;
            if (maske == null)
            {
                maske = new bool[boyut.x, boyut.y];
                var sat = sekil.Replace("\r", "").Split('\n');
                var dolu = new List<string>(); foreach (var r in sat) if (r.Trim().Length > 0) dolu.Add(r.Trim());
                for (int j = 0; j < dolu.Count && j < boyut.y; j++)
                    for (int i = 0; i < dolu[j].Length && i < boyut.x; i++) maske[i, boyut.y - 1 - j] = dolu[j][i] == '#';
            }
            return maske[x, y];
        }
        void OnValidate() => maske = null;
        public int ToplamFiyat { get { int t = 0; if (esyalar != null) foreach (var e in esyalar) if (e != null) t += e.fiyat; return t; } }
    }
}
