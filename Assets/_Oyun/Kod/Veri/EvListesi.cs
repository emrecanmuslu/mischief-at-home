using UnityEngine;

namespace Yaramaz
{
    /// Meta evin odaları sırayla (Mutfak → Salon → …). Resources/Ev/EvListesi. Yalnız oda adları tutulur: oda varlığı
    /// (eşyalar ve modelleriyle) Resources/Ev/Odalar/<ad>'dan ancak gerektiğinde yüklenir.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Listesi")]
    public class EvListesi : ScriptableObject
    {
        [Tooltip("Oda varlıklarının adları (= oda kimliği), sırayla.")] public string[] odalar;
        static EvListesi ornek;
        public static EvListesi Ornek => ornek != null ? ornek : ornek = Resources.Load<EvListesi>("Ev/EvListesi");
        public int Sayi => odalar != null ? odalar.Length : 0;
        public static EvOdasi Oda(string ad) => string.IsNullOrEmpty(ad) ? null : Resources.Load<EvOdasi>("Ev/Odalar/" + ad);
    }
}
