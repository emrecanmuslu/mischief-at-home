using System;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kendiliğinden açılan pencerelerin ortak sırası (mobil test 3, 2026-12-22; kullanıcı: "2 katı ister misin, bildirim almak
    /// ister misin, oyunu beğendin mi, ek süre al... arka arkaya çıkıyor"). Bütün pencereler gösterilmeden önce buraya sorar.
    ///
    /// Kurallar:
    ///  1. Ara: iki pencere arasında en az bir bölüm başlangıcı ya da <see cref="AraSaniye"/> sn geçmeli (gerçek zaman).
    ///  2. Oturum sınırı: bir oyun açılışında en çok <see cref="OturumSinir"/> pencere.
    ///  3. Kalıcı pencereler (bildirim izni, puan, başlangıç paketi teklifi, günlük takvim): isteği kayıtta durur, yalnız
    ///     gösterilince ya da koşulu kalkınca (Vazgec) silinir. Ertelenen istek sonraki uygun fırsatta (bu oturumda ya da
    ///     sonrakinde) çıkar; istek oturum değişince kaybolmaz.
    ///  4. Anlık pencereler (+süre teklifi, sandığı 2 katına çıkarma): yalnız o anda anlamlı; kurala uymazsa atlanır, sıraya girmez.
    ///  5. Hiç çıkmama olmasın: kalıcı bir istek en az bir kez ertelendiyse, o gösterilene dek anlık pencereler sırayı alamaz
    ///     (bekleyen kalıcı istek, sürekli araya giren anlık tekliflerle aç kalmaz). Kalıcı türler sonlu ve tek seferlik olduğundan
    ///     her istek sınırlı sayıda fırsatta gösterilir (kanıt: Editor/DiyalogBenzetim.cs, Loglar/DiyalogBenzetim.txt).
    /// Update yok; durum yalnız sorulunca hesaplanır.
    /// </summary>
    public static class DiyalogSirasi
    {
        public enum Tur { BildirimIzni = 0, Puan = 1, Teklif = 2, Takvim = 3, EkSure = 10, SandikIkiKat = 11 }
        public const float AraSaniye = 60f;
        public const int OturumSinir = 3;
        static readonly Tur[] Kalicilar = { Tur.BildirimIzni, Tur.Puan, Tur.Teklif, Tur.Takvim };

        public static bool Kalici(Tur t) => (int)t < 10;

        // ---- dış bağımlılıklar (editör benzetimi değiştirir) ----
        public interface IDepo { int Al(string k); void Yaz(string k, int v); }
        class PrefDepo : IDepo
        {
            public int Al(string k) => Kayit.GetInt(k, 0);
            public void Yaz(string k, int v) { Kayit.SetInt(k, v); Kayit.Save(); }
        }
        public static IDepo Depo = new PrefDepo();
        public static Func<float> Saat = () => Time.realtimeSinceStartup;
        /// Geliştirici: kararları konsola yazar.
        public static bool Gunluk;

        // ---- oturum durumu (her oyun açılışında sıfır) ----
        static int oturumGosterilen, seviyeSayaci, sonSeviye = -1000, rezervAtlama;
        static float sonZaman = -1000f;
        static bool oturumHazir;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void AlanSifirla() { OturumBasla(); Depo = new PrefDepo(); Saat = () => Time.realtimeSinceStartup; }

        /// Yeni oturum (oyun açılışı; benzetim de çağırır).
        public static void OturumBasla() { oturumGosterilen = 0; seviyeSayaci = 0; sonSeviye = -1000; sonZaman = -1000f; rezervAtlama = 0; oturumHazir = true; }

        static string IstekAnahtar(Tur t) => "diyalog.istek." + (int)t;
        static string ErteleAnahtar(Tur t) => "diyalog.ertele." + (int)t;

        /// Bir bölüm başladı (aranın "bir bölüm" ölçüsü).
        public static void SeviyeBasladi() => seviyeSayaci++;

        /// Kalıcı pencerenin koşulu oluştu: istek kayda geçer (zaten varsa dokunmaz).
        public static void Iste(Tur t)
        {
            if (!Kalici(t) || Depo.Al(IstekAnahtar(t)) != 0) return;
            Depo.Yaz(IstekAnahtar(t), 1); Depo.Yaz(ErteleAnahtar(t), 0);
        }

        public static bool Istendi(Tur t) => Kalici(t) && Depo.Al(IstekAnahtar(t)) != 0;

        /// Koşul kalktı (ör. puan zaten verildi): istek silinir.
        public static void Vazgec(Tur t)
        {
            if (!Kalici(t)) return;
            Depo.Yaz(IstekAnahtar(t), 0); Depo.Yaz(ErteleAnahtar(t), 0);
        }

        /// Kurala göre şimdi gösterilebilir mi? Kalıcı türde izin yoksa istek ertelenmiş sayılır (sırası korunur).
        public static bool Izin(Tur t)
        {
            if (!oturumHazir) OturumBasla();
            string neden = null;
            if (oturumGosterilen >= OturumSinir) neden = "oturum sınırı";
            // ertelenmiş kalıcı istek varken oturumun son hakkı ona saklanır (anlık teklif alamaz)
            else if (!Kalici(t) && oturumGosterilen >= OturumSinir - 1 && BekleyenKalici()) neden = "son hak kalıcıya";
            else if (seviyeSayaci - sonSeviye < 1 && Saat() - sonZaman < AraSaniye) neden = "ara";
            // ertelenen kalıcı istek önce; ama fırsatı hiç gelmeyen bir kalıcı (ör. menüye hiç dönülmüyor) anlık teklifleri de aç
            // bırakmasın: üst üste 2 atlamadan sonra bir anlık teklif geçer
            else if (!Kalici(t) && BekleyenKalici() && rezervAtlama < 2) { neden = "ertelenen kalıcı önce"; rezervAtlama++; }
            if (neden != null)
            {
                if (Kalici(t)) { Iste(t); Depo.Yaz(ErteleAnahtar(t), Depo.Al(ErteleAnahtar(t)) + 1); }
                if (Gunluk) Debug.Log($"[Diyalog] {t} ertelendi/atlandı: {neden}");
                return false;
            }
            return true;
        }

        /// Pencere ekrana geldi: ara ve oturum sayacı işler, kalıcı istek silinir.
        public static void Gosterildi(Tur t)
        {
            if (!oturumHazir) OturumBasla();
            oturumGosterilen++; sonZaman = Saat(); sonSeviye = seviyeSayaci;
            if (!Kalici(t)) rezervAtlama = 0;
            if (Kalici(t)) Vazgec(t);
            if (Gunluk) Debug.Log($"[Diyalog] {t} gösterildi ({oturumGosterilen}/{OturumSinir})");
        }

        /// Aynı fırsatta birden çok kalıcı pencere adayı varken önce en çok ertelenmiş olan (eşitse verilen sıra) denenir.
        public static Tur Sec(Tur varsayilan, params Tur[] adaylar)
        {
            Tur en = varsayilan; int enE = -1;
            foreach (var t in adaylar) { int e = Depo.Al(ErteleAnahtar(t)); if (e > enE) { en = t; enE = e; } }
            return en;
        }

        /// En az bir kez ertelenmiş kalıcı istek var mı?
        static bool BekleyenKalici()
        {
            foreach (var k in Kalicilar) if (Depo.Al(IstekAnahtar(k)) != 0 && Depo.Al(ErteleAnahtar(k)) > 0) return true;
            return false;
        }
    }
}
