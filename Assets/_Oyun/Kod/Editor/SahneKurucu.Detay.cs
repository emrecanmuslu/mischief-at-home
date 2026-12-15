using UnityEngine;

namespace Yaramaz.Editor
{
    /// Etkileşimli eşyaların ayrıntılı parçaları (kullanıcı 2026-12-15: çocuğun etkileşime girdiği her şey ayrıntılı olsun).
    public static partial class SahneKurucu
    {
        /// Halka ya da yay (Sekil3B). Varsayılan düzlem XY; euler ile çevrilir. yay 360 = tam halka.
        static Sekil3B Halka(Transform ust, string ad, float R, float r, float yay, Color renk, Vector3 yer, Vector3 euler, bool golge = false)
        {
            var g = Bos(ad, ust, yer, ust.gameObject.layer).gameObject;
            g.transform.localEulerAngles = euler;
            g.AddComponent<MeshFilter>(); g.AddComponent<MeshRenderer>();
            var s = g.AddComponent<Sekil3B>(); s.tur = Sekil3B.Tur.Halka; s.R = R; s.r = r; s.a0 = yay; s.renk = renk; s.golgeVer = golge; s.Kur();
            return s;
        }

        /// Küre dilimi (plaj topu paneli): y ekseni etrafında a0..a1 derece.
        static Sekil3B KureDilimi(Transform ust, string ad, float R, float a0, float a1, Color renk, Vector3 yer, bool golge = true)
        {
            var g = Bos(ad, ust, yer, ust.gameObject.layer).gameObject;
            g.AddComponent<MeshFilter>(); g.AddComponent<MeshRenderer>();
            var s = g.AddComponent<Sekil3B>(); s.tur = Sekil3B.Tur.KureDilim; s.R = R; s.a0 = a0; s.a1 = a1; s.renk = renk; s.golgeVer = golge; s.Kur();
            return s;
        }

        /// Oyuncak kova görünümü (19 cm): kalın ağızlı gövde, iki kabartma şerit, yay kulp + kulp göbekleri, dipte kum.
        static void KovaGorunum(Transform k, Color renk, Color kulp)
        {
            BhcCanak(k, "Govde", new[] { new Vector2(0, 0), new Vector2(0.072f, 0), new Vector2(0.078f, 0.008f), new Vector2(0.098f, 0.17f), new Vector2(0.108f, 0.172f), new Vector2(0.11f, 0.18f), new Vector2(0.106f, 0.188f), new Vector2(0.094f, 0.186f), new Vector2(0.09f, 0.172f), new Vector2(0.07f, 0.02f), new Vector2(0, 0.02f) }, renk, Vector3.zero);
            Halka(k, "Serit1", 0.0835f, 0.004f, 360f, renk * 0.88f, new Vector3(0, 0.055f, 0), new Vector3(90, 0, 0));
            Halka(k, "Serit2", 0.0915f, 0.004f, 360f, renk * 0.88f, new Vector3(0, 0.12f, 0), new Vector3(90, 0, 0));
            Kutu(k, "Kum", new Vector3(0.12f, 0.03f, 0.12f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.88f, 0.76f, 0.55f), new Vector3(0, 0.03f, 0), false);
            Halka(k, "Kulp", 0.104f, 0.006f, 180f, kulp, new Vector3(0, 0.168f, 0), new Vector3(0, 0, 0), true);
            Kutu(k, "KulpGobekSol", new Vector3(0.012f, 0.024f, 0.024f), 0.5f, Kutu3B.Malzeme.Plastik, kulp, new Vector3(-0.104f, 0.168f, 0));
            Kutu(k, "KulpGobekSag", new Vector3(0.012f, 0.024f, 0.024f), 0.5f, Kutu3B.Malzeme.Plastik, kulp, new Vector3(0.104f, 0.168f, 0));
        }
    }
}
