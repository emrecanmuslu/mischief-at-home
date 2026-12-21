using UnityEngine;

namespace Yaramaz
{
    /// Meta evin odaları sırayla (Mutfak → Salon → …). Resources/Ev/EvListesi. Yalnız oda adları tutulur: oda varlığı
    /// (eşyalar ve modelleriyle) Resources/Ev/Odalar/<ad>'dan ancak gerektiğinde yüklenir.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Listesi")]
    public class EvListesi : ScriptableObject
    {
        [Tooltip("Oda varlıklarının adları (= oda kimliği), sırayla.")] public string[] odalar;

        /// Odanın hafif özeti (editör aracı EvIcerik yazar): ana menü rozeti/bildirim için oda varlığı ve modelleri yüklenmez.
        [System.Serializable] public class Ozet { public string ad, adAnahtar, adTr; public int acilis; public string[] esya; public int[] fiyat; public bool[] capa; }
        [Tooltip("odalar ile aynı sırada")] public Ozet[] ozet;
        public Ozet OzetAl(int i) => ozet != null && i >= 0 && i < ozet.Length ? ozet[i] : null;
        static EvListesi ornek;
        public static EvListesi Ornek => ornek != null ? ornek : ornek = Resources.Load<EvListesi>("Ev/EvListesi");
        public int Sayi => odalar != null ? odalar.Length : 0;
        /// Oda varlığı (seçili şekli kayıttan okunur).
        public static EvOdasi Oda(string ad)
        {
            if (string.IsNullOrEmpty(ad)) return null;
            var o = Resources.Load<EvOdasi>("Ev/Odalar/" + ad);
            if (o != null) { o.SekilNo = Ev.SekilOku(ad); o.Desen = Ev.DesenOku(ad); }
            return o;
        }
    }
}
