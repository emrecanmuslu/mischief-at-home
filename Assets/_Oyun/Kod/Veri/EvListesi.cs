using UnityEngine;

namespace Yaramaz
{
    /// Meta evin odaları sırayla (Mutfak → Salon → …). Resources/Ev/EvListesi.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Listesi")]
    public class EvListesi : ScriptableObject
    {
        public EvOdasi[] odalar;
        static EvListesi ornek;
        public static EvListesi Ornek => ornek != null ? ornek : ornek = Resources.Load<EvListesi>("Ev/EvListesi");
    }
}
