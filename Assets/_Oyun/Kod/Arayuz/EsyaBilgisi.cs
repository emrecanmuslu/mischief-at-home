using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yakından bakışta (2026-12-14) görünen eşya adı ve dokununca yaptığı iş. Ad, nesnenin kimliğinden (Etkilesimli.kimlik;
    /// bölüm yerleşiminde değişmiş olabilir) bulunur; aynı kimliği taşıyan farklı modellerde (kurabiye / kurabiye kutusu) prefab adı ayırır.
    /// 40 seviyedeki bütün etkileşimli nesneler (sürüklenen eşya, açılan dolap/çekmece, çevrilen vana, basılan düğme) burada.
    /// Çözüm söylenmez: yalnız ne olduğu ve neler yapılabildiği.
    /// </summary>
    public static class EsyaBilgisi
    {
        /// Dokununca ne olur (eylem düğmesinin yazısı ve yetenek etiketi buna göre).
        public enum Is { Yok, Ac, Cevir, Bas, Kullan, Bak }

        /// Kimlik ve (gerekirse) prefab adından görünen ad.
        public static string Ad(string kimlik, string model) => AdYa(kimlik, model) ?? Dil.T("esya.bilinmeyen", "Eşya");

        /// Eşyanın adı; tanınmayan kimlikte null (2026-12-28: "+10 sn" kartı "Çocuk X'e uzanıyor" yalnız bilinen eşyada).
        public static string AdYa(string kimlik, string model)
        {
            if (model != null && model.StartsWith("Sv8KurabiyeKutusu")) return Dil.T("esya.kurabiyeKutusu", "Kurabiye kutusu");
            if (model != null && model.StartsWith("B5_GicirtiliOrdek")) return Dil.T("esya.gicirtiliOrdek", "Gıcırtılı ördek");
            if (model != null && model.StartsWith("SirtCantasi")) return Dil.T("esya.sirtCantasi", "Sırt çantası");
            if (model != null && model.StartsWith("LastikOrdek")) return Dil.T("esya.ordek", "Lastik ördek");
            if (model != null && model.StartsWith("MuzikKutusu")) return Dil.T("esya.muzikKutusu", "Müzik kutusu");
            if (model != null && model.StartsWith("MtfVana")) return Dil.T("esya.gazVanasi", "Gaz vanası");
            // dolap/beyaz eşya kapakları: kimlik "kapak_<Mobilya>_<n>" (2026-12-16: "Eşya" yazıyordu)
            if (kimlik != null && kimlik.StartsWith("kapak_"))
            {
                if (kimlik.Contains("Gardirop")) return Dil.T("esya.gardiropKapagi", "Gardırop kapağı");
                if (kimlik.Contains("Kitaplik")) return Dil.T("esya.kitaplikKapagi", "Kitaplık kapağı");
                if (kimlik.Contains("Buzdolabi")) return Dil.T("esya.buzdolabiKapagi", "Buzdolabı kapağı");
                if (kimlik.Contains("Ocak")) return Dil.T("esya.firinKapagi", "Fırın kapağı");
                return Dil.T("esya.dolapKapagi", "Dolap kapağı");
            }
            if (kimlik != null && kimlik.StartsWith("komodinCekmece")) return Dil.T("esya.komodinCekmecesi", "Komodin çekmecesi");
            switch (kimlik)
            {
                case "camasirMakinesi": return Dil.T("esya.camasirMakinesi", "Çamaşır makinesi");
                case "makineKapagi": return Dil.T("esya.makineKapagi", "Makine kapağı");
                case "cizme": return Dil.T("esya.cizme", "Yağmur çizmesi");
                case "kayit": return Dil.T("esya.kayit", "Kamera kaydı");
                case "koliBandi": return Dil.T("esya.koliBandi", "Koli bandı");
                case "sebil": return SebilIcecek.Ad(); // içeceğe göre (2026-12-31)
                case "sirtCantasi": return Dil.T("esya.sirtCantasi", "Sırt çantası");
                case "supurge": return Dil.T("esya.robotSupurge", "Robot süpürge");
                case "suVanasi": return Dil.T("esya.suVanasi", "Su vanası");
                case "termos": return Dil.T("esya.termos", "Termos");
                case "akvaryumIsigi": return Dil.T("esya.akvaryumIsigi", "Akvaryum ışığı");
                case "anahtar": return Dil.T("esya.anahtar", "Anahtar");
                case "ruj": return Dil.T("esya.ruj", "Annenin ruju");
                case "evAnahtari": return Dil.T("esya.evAnahtari", "Ev anahtarı");
                case "anaVana": return Dil.T("esya.anaVana", "Ana su vanası");
                case "klozetVanasi": return Dil.T("esya.klozetVanasi", "Klozet vanası");
                case "vana": return Dil.T("esya.gazVanasi", "Gaz vanası");
                case "musluk": return Dil.T("esya.musluk", "Bahçe musluğu");
                case "muslukKolu": return Dil.T("esya.muslukKolu", "Musluk kolu");
                case "araba": return Dil.T("esya.araba", "Kurmalı araba");
                case "baget": return Dil.T("esya.baget", "Davul bagetleri");
                case "bardak": return Dil.T("esya.bardak", "Plastik bardak");
                case "muzikKutusu": return Dil.T("esya.muzikKutusu", "Müzik kutusu");
                case "ayakkabiKutusu": return Dil.T("esya.ayakkabiKutusu", "Ayakkabı kutusu");
                case "ayi": return Dil.T("esya.ayi", "Oyuncak ayı");
                case "ayKapagi": return Dil.T("esya.ayKapagi", "Ay kapağı");
                case "ayYastigi": return Dil.T("esya.ayYastigi", "Ay yastığı");
                case "aynaDolabi": return Dil.T("esya.aynaDolabi", "Aynalı dolap");
                case "babaTerlik": return Dil.T("esya.babaTerlik", "Babanın terliği");
                case "kediTerlik": return Dil.T("esya.kediTerlik", "Kedili terlik");
                case "ordekTerlik": return Dil.T("esya.ordekTerlik", "Ördekli terlik");
                case "terlik": case "terlik1": case "terlik2": return Dil.T("esya.terlik", "Terlik");
                case "bolmeKirmizi": return Dil.T("esya.bolmeKirmizi", "Kırmızı yem bölmesi");
                case "bolmeMavi": return Dil.T("esya.bolmeMavi", "Mavi yem bölmesi");
                case "bolmeMor": return Dil.T("esya.bolmeMor", "Mor yem bölmesi");
                case "bolmeSari": return Dil.T("esya.bolmeSari", "Sarı yem bölmesi");
                case "bolmeYesil": return Dil.T("esya.bolmeYesil", "Yeşil yem bölmesi");
                case "boyaKalemi": return Dil.T("esya.boyaKalemi", "Boya kalemleri");
                case "carsaf": return Dil.T("esya.carsaf", "Çarşaf");
                case "cekmece1": case "cekmece2": case "cekmece3": return Dil.T("esya.cekmece", "Çekmece");
                case "konsolAlt": case "konsolUst": return Dil.T("esya.konsolCekmecesi", "Konsol çekmecesi");
                case "mtfCekmece1": case "mtfCekmece2": case "mtfCekmece3": return Dil.T("esya.tezgahCekmecesi", "Tezgâh çekmecesi");
                case "tvCekmece": return Dil.T("esya.tvCekmece", "Televizyon çekmecesi");
                case "corap": return Dil.T("esya.corap", "Çorap");
                case "cubuk": return Dil.T("esya.cubuk", "Baloncuk çubuğu");
                case "sise": case "baloncuk": return Dil.T("esya.sise", "Baloncuk şişesi");
                case "defter": return Dil.T("esya.defter", "Resim defteri");
                case "deterjan": return Dil.T("esya.deterjan", "Deterjan");
                case "tozDeterjan": return Dil.T("esya.tozDeterjan", "Toz deterjan");
                case "dolapKapagi": return Dil.T("esya.dolap", "Dolap");
                case "lavaboDolabi": return Dil.T("esya.lavaboDolabi", "Lavabo dolabı");
                case "temizlikDolabi": return Dil.T("esya.temizlikDolabi", "Temizlik dolabı");
                case "dugmeKapagi": return Dil.T("esya.dugmeKapagi", "Ocak düğmesi kapağı");
                case "ekmekKutusu": return Dil.T("esya.ekmekKutusu", "Ekmek kutusu");
                case "elCantasi": return Dil.T("esya.elCantasi", "El çantası");
                case "elma": return Dil.T("esya.elma", "Elma");
                case "fare": return Dil.T("esya.fare", "Oyuncak fare");
                case "fener": return Dil.T("esya.fener", "Fener");
                case "havlu": return Dil.T("esya.havlu", "Havlu");
                case "interkom": return Dil.T("esya.interkom", "Diyafon");
                case "isik": return Dil.T("esya.isik", "Işık düğmesi");
                case "salter": return Dil.T("esya.salter", "Şalter");
                case "sigortaKutusu": return Dil.T("esya.sigortaKutusu", "Sigorta kutusu");
                case "kapak1": case "kapak2": return Dil.T("esya.prizKapagi", "Priz kapağı");
                case "kapi": return Dil.T("esya.kapi", "Kapı");
                case "pencere": return Dil.T("esya.pencere", "Pencere");
                case "karKuresi": return Dil.T("esya.karKuresi", "Kar küresi");
                case "kasik": return Dil.T("esya.kasik", "Kaşık");
                case "tahtaKasik": return Dil.T("esya.tahtaKasik", "Tahta kaşık");
                case "kavanoz": return Dil.T("esya.kavanoz", "Kurabiye kavanozu");
                case "kek": return Dil.T("esya.kek", "Kek");
                case "kekKasesi": return Dil.T("esya.kekKasesi", "Kek kasesi");
                case "kopuk": return Dil.T("esya.kopuk", "Tıraş köpüğü");
                case "kova": return Dil.T("esya.kova", "Kova");
                case "kumanda": return Dil.T("esya.kumanda", "Kumanda");
                case "kup1": case "kup2": case "kup3": return Dil.T("esya.kup", "Oyuncak küp");
                case "kurabiye": return Dil.T("esya.kurabiye", "Kurabiye");
                case "sut": return Dil.T("esya.sut", "Bir bardak ılık süt");
                case "kurek": return Dil.T("esya.kurek", "Kürek");
                case "lamba": return Dil.T("esya.lamba", "Masa lambası");
                case "mama": return Dil.T("esya.mama", "Kedi maması");
                case "miknatis": return Dil.T("esya.anahtarCekmece", "Çekmece anahtarı");
                case "ordek": return Dil.T("esya.ordek", "Lastik ördek");
                case "tavuk": return Dil.T("esya.tavuk", "Lastik tavuk");
                case "ortu": return Dil.T("esya.ortu", "Kum havuzu örtüsü");
                case "oyuncakKutusu": return Dil.T("esya.oyuncakKutusu", "Oyuncak kutusu");
                case "sandik": return Dil.T("esya.sandik", "Oyuncak sandığı");
                case "paspas": return Dil.T("esya.paspas", "Paspas");
                case "pil": return Dil.T("esya.pil", "Pil");
                case "radyo": return Dil.T("esya.radyo", "Radyo");
                case "rulo": case "rulo2": case "rulo3": return Dil.T("esya.rulo", "Tuvalet kâğıdı");
                case "saat": return Dil.T("esya.saat", "Duvar saati");
                case "sabun": return Dil.T("esya.sabun", "Sabun");
                case "saksi": case "saksi1": case "saksi2": return Dil.T("esya.saksi", "Saksı");
                case "sampuan": return Dil.T("esya.sampuan", "Şampuan");
                case "sapka": return Dil.T("esya.sapka", "Sihirbaz şapkası");
                case "suKabi": return Dil.T("esya.suKabi", "Su kabı");
                case "sulamaKabi": return Dil.T("esya.sulamaKabi", "Sulama kabı");
                case "tabure": return Dil.T("esya.tabure", "Tabure");
                case "tencere": return Dil.T("esya.tencere", "Tencere");
                case "tepsi": return Dil.T("esya.tepsi", "Çay tepsisi");
                case "top": return Dil.T("esya.top", "Top");
                case "topuklu": return Dil.T("esya.topuklu", "Topuklu ayakkabı");
                case "un": return Dil.T("esya.un", "Un paketi");
                case "vazo": return Dil.T("esya.vazo", "Vazo");
                case "yastik1": case "yastik2": return Dil.T("esya.kanepeMinderi", "Kanepe minderi");
                case "yastik3": return Dil.T("esya.koltukMinderi", "Koltuk minderi");
                case "yatakYastigi": return Dil.T("esya.yastik", "Yastık");
                case "yem": return Dil.T("esya.yem", "Balık yemi");
                case "yemlik": return Dil.T("esya.yemlik", "Haftalık yemlik");
                case "yumak": return Dil.T("esya.yumak", "Yün yumağı");
                case "zamanlayici": return Dil.T("esya.zamanlayici", "Mutfak zamanlayıcısı");
                // Bölüm 2 (2026-12-14)
                case "hediye": return Dil.T("esya.hediye", "Doğum günü hediyesi");
                case "sahteHediye": return Dil.T("esya.sahteHediye", "Paketlenmiş kutu");
                case "bosKutu": return Dil.T("esya.bosKutu", "Boş ayakkabı kutusu");
                case "kargo": return Dil.T("esya.kargo", "Kargo kutusu");
                case "kediKabi": return Dil.T("esya.kediKabi", "Kedi mama kabı");
                // Bölüm 3 (2026-12-14)
                case "meyveSuyu": return Dil.T("esya.meyveSuyu", "Elma suyu");
                case "bosSaksi": return Dil.T("esya.bosSaksi", "Boş saksı");
                case "kapiKilidi": return Dil.T("esya.kapiKilidi", "Kapı kilidi");
                case "anahtarAskisi": return Dil.T("esya.anahtarAskisi", "Anahtar askısı");
                // Bölüm 4–5 (2026-12-14)
                case "ucurtma": return Dil.T("esya.ucurtma", "Uçurtma");
                case "kilim": return Dil.T("esya.kilim", "Küçük halı");
                case "kitaplik": return Dil.T("esya.kitaplik", "Kitaplık");
                // açılış kaydının saklama yerleri (2026-12-31): kedi eşyayı yatağın/tezgâhın altına iter, çamaşırın altına gömer
                case "yatakAlti": return Dil.T("esya.yatakAlti", "Yatağın altı");
                case "tezgahAlti": return Dil.T("esya.tezgahAlti", "Tezgâhın altı");
                case "camasirSepeti": return Dil.T("esya.camasirSepeti", "Çamaşır sepeti");
            }
            return null;
        }

        /// Dokunulan nesnenin (IDokunulur) yaptığı iş: vana/musluk/zamanlayıcı çevrilir, düğme basılır, kap/kapı açılır.
        public static Is Isi(string kimlik, IDokunulur d)
        {
            if (d == null) return Is.Yok;
            if (d is Acilir) return Is.Ac;
            switch (kimlik)
            {
                case "anaVana": case "klozetVanasi": case "vana": case "musluk": case "zamanlayici": case "saat": case "araba": case "muzikKutusu": return Is.Cevir;
                case "akvaryumIsigi": case "isik": case "salter": case "interkom": return Is.Bas;
                case "yatakAlti": case "tezgahAlti": case "camasirSepeti": return Is.Bak; // kayıttaki saklama yeri: altına/içine bakılır
                case "ayakkabiKutusu": case "ekmekKutusu": case "oyuncakKutusu": case "kapi": case "pencere": case "ortu": case "sigortaKutusu":
                case "bolmeKirmizi": case "bolmeMavi": case "bolmeMor": case "bolmeSari": case "bolmeYesil": return Is.Ac;
            }
            return d is DokunEsya ? Is.Bas : Is.Kullan;
        }

        /// Eylem düğmesinin yazısı (açık olan kapanır).
        public static string EylemYazisi(Is i, bool acik) => i switch
        {
            Is.Ac => acik ? Dil.T("yakin.kapat", "Kapat") : Dil.T("yakin.ac", "Aç"),
            Is.Cevir => Dil.T("yakin.cevir", "Çevir"),
            Is.Bas => Dil.T("yakin.bas", "Bas"),
            Is.Bak => Dil.T("yakin.bak", "Bak"),
            _ => Dil.T("yakin.kullan", "Kullan"),
        };
    }
}
