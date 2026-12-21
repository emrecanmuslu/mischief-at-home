using UnityEngine;

namespace Yaramaz
{
    /// Bütün desenler (Resources/DuvarDesenListesi; kurucu: Yaramaz/Entegrasyon/Duvar desenlerini kur). Yalnız Evim'in Kâğıt
    /// sekmesi ve yıldız harcama okur; bölüm kurulumu yalnız kimlikle Addressables'tan malzemeyi alır.
    [CreateAssetMenu(menuName = "Yaramaz/Duvar Desen Listesi")]
    public class DuvarDesenListesi : ScriptableObject
    {
        public DuvarDesen[] desenler;
        static DuvarDesenListesi ornek;
        public static DuvarDesenListesi Ornek => ornek != null ? ornek : ornek = Resources.Load<DuvarDesenListesi>("DuvarDesenListesi");

        public static DuvarDesen Bul(string kimlik)
        {
            var l = Ornek; if (l == null || l.desenler == null || string.IsNullOrEmpty(kimlik)) return null;
            foreach (var d in l.desenler) if (d != null && d.kimlik == kimlik) return d;
            return null;
        }

        /// Desen adı (dil tablosu). Boş kimlik: odanın kendi rengi.
        public static string Ad(string kimlik) => kimlik switch
        {
            "duzKrem" => Dil.T("ev.desen.duzKrem", "Düz krem"),
            "duzAdacayi" => Dil.T("ev.desen.duzAdacayi", "Düz adaçayı"),
            "duzGulKurusu" => Dil.T("ev.desen.duzGulKurusu", "Düz gül kurusu"),
            "cizgili" => Dil.T("ev.desen.cizgili", "İnce çizgili"),
            "puantiye" => Dil.T("ev.desen.puantiye", "Puantiye"),
            "kareli" => Dil.T("ev.desen.kareli", "Pötikare"),
            "cicekli" => Dil.T("ev.desen.cicekli", "Küçük çiçekli"),
            "ekose" => Dil.T("ev.desen.ekose", "Ekose"),
            "zikzak" => Dil.T("ev.desen.zikzak", "Zikzak"),
            "dalga" => Dil.T("ev.desen.dalga", "Dalga"),
            "yildizli" => Dil.T("ev.desen.yildizli", "Yıldızlı"),
            "lambri" => Dil.T("ev.desen.lambri", "Lambri + kâğıt"),
            _ => Dil.T("ev.desenKlasik", "Odanın rengi"),
        };
    }
}
