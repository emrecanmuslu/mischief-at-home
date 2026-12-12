using UnityEngine;

namespace Yaramaz
{
    /// <summary>Oynanma sırasıyla bölümler (Resources/BolumListesi).</summary>
    [CreateAssetMenu(menuName = "Yaramaz/Bölüm Listesi", fileName = "BolumListesi")]
    public class BolumListesi : ScriptableObject
    {
        public BolumVerisi[] bolumler;
        static BolumListesi ornek;
        public static BolumListesi Ornek => ornek != null ? ornek : ornek = Resources.Load<BolumListesi>("BolumListesi");
    }
}
