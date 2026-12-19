using System.Collections.Generic;

namespace Yaramaz
{
    /// <summary>
    /// İlgi etiketleri (yeniden tasarım 2026-12-14, Tasarim/Bolum_Yeniden_Tasarim.md §1 kural 3, sistem 2): eşyanın kimliğine
    /// göre "ne işe yarar" etiketleri. Çocuğun durumu (Durum.istek) bu etiketlerden birini istiyorsa ve verilen eşyanın o durumda
    /// bir geçişi yoksa çocuk eşyaya merakla bakar ("?"), reddetmez, eşya ayağının dibinde kalır; etiketi uymayan eşyayı reddeder
    /// (başını sallar, yana fırlatır). Tablo kimliğe bağlı: aynı prefab her seviyede aynı etiketleri taşır (Inspector'da ayar yok).
    /// </summary>
    public static class IlgiEtiketleri
    {
        static readonly Dictionary<string, string[]> tablo = new()
        {
            ["bardak"] = new[] { "kap" },
            ["vazo"] = new[] { "kap", "cicek" },
            ["kova"] = new[] { "sapka", "kap" },
            ["karKuresi"] = new[] { "kar" },
            ["un"] = new[] { "kar" },
            ["fare"] = new[] { "kedi", "oyuncakHayvan" },
            ["yumak"] = new[] { "kedi" },
            ["ayi"] = new[] { "oyuncakHayvan" },
            ["ordek"] = new[] { "oyuncakHayvan", "su" },
            ["muzikKutusu"] = new[] { "muzik" },
            ["radyo"] = new[] { "muzik" },
            ["baget"] = new[] { "muzik" },
            ["baloncuk"] = new[] { "kopuk" },
            ["sise"] = new[] { "kopuk" },
            ["kopuk"] = new[] { "kopuk" },
            ["sabun"] = new[] { "kopuk" },
            ["defter"] = new[] { "cizim" },
            ["boyaKalemi"] = new[] { "cizim" },
            ["tencere"] = new[] { "catalOyunu", "kap" },
            ["kasik"] = new[] { "catalOyunu" },
            ["tahtaKasik"] = new[] { "catalOyunu" },
            ["havlu"] = new[] { "kurulan" },
            ["paspas"] = new[] { "kurulan" },
            ["araba"] = new[] { "oyuncakAraba" },
            ["lamba"] = new[] { "sapka" },
            // Bölüm 2 (2026-12-14)
            ["sapka"] = new[] { "sapka", "sihir" },
            ["hediye"] = new[] { "hediye" },
            ["sahteHediye"] = new[] { "hediye" },
            ["bosKutu"] = new[] { "hediye" },
            ["kargo"] = new[] { "kargo", "hediye" },
            ["mama"] = new[] { "kedi" },
            ["kediKabi"] = new[] { "kedi" },
            ["yem"] = new[] { "balik" },
            ["yemlik"] = new[] { "balik" },
            // Bölüm 3 (2026-12-14)
            ["meyveSuyu"] = new[] { "icecek" },
            ["elma"] = new[] { "yiyecek" },
            ["kurabiye"] = new[] { "yiyecek" },
            ["kek"] = new[] { "yiyecek" },
            // Bölüm 4–5 (2026-12-14)
            ["ucurtma"] = new[] { "ucurtma" },
            ["kilim"] = new[] { "ort" },
            ["sut"] = new[] { "icecek" },
            // Dünya 2 (2026-12-19, Dunya2_40Bolum_Plani.md §4)
            ["sismeMinder"] = new[] { "yumusak" },
            ["sismeHavuz"] = new[] { "su" },
            ["parfum"] = new[] { "kopuk" },
            ["uykuMaskesi"] = new[] { "uyku", "sapka" },
            ["firilak"] = new[] { "ruzgar", "oyuncak" },
            ["tatilValizi"] = new[] { "kutu" },
            ["gozluk"] = new[] { "sapka" },
            ["ruzgarCani"] = new[] { "muzik" },
            ["mandal"] = new[] { "oyuncak" },
            ["gemi"] = new[] { "oyuncak" },
            ["kusYemligi"] = new[] { "kus" },
            ["robot"] = new[] { "oyuncak", "araba" },
            ["boyaKutusu"] = new[] { "cizim" },
            ["vantilator"] = new[] { "ruzgar" },
            ["kurabiyeTepsi"] = new[] { "yiyecek", "koku" },
            ["sogan"] = new[] { "yiyecek" },
            ["makyajCantasi"] = new[] { "cizim" },
            ["tahta"] = new[] { "cizim" },
            ["lavanta"] = new[] { "koku", "uyku" },
            ["kampCadir"] = new[] { "kutu" },
            // Dünya 3 (2026-12-19, Dunya3_40Bolum_Plani.md §4)
            ["suKovasi"] = new[] { "su" },
            ["darBoru"] = new[] { "su" },
            ["dedektor"] = new[] { "oyuncak" },
            ["oyuncakYengec"] = new[] { "oyuncakHayvan" },
            ["telsiz"] = new[] { "muzik" },
            ["camFanus"] = new[] { "balik" },
            ["kumbara"] = new[] { "kutu" },
            ["tavsan"] = new[] { "oyuncakHayvan" },
            ["balina"] = new[] { "oyuncakHayvan", "su" },
            ["tekne"] = new[] { "su", "oyuncak" },
            ["plajCantasi"] = new[] { "kutu" },
            ["denizKabugu"] = new[] { "su", "muzik" },
            ["gunesSapkasi"] = new[] { "sapka" },
        };

        public static string[] Bul(string kimlik) => kimlik != null && tablo.TryGetValue(kimlik, out var e) ? e : null;

        /// Eşyanın etiketlerinden biri istekte var mı?
        public static bool Uyar(string kimlik, string[] istek)
        {
            if (istek == null || istek.Length == 0) return false;
            var e = Bul(kimlik); if (e == null) return false;
            foreach (var a in e) foreach (var b in istek) if (a == b) return true;
            return false;
        }
    }
}
