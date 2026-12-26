using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ekran öğelerinin "pıt pıt" giriş animasyonu sürerken (OyunAkisi.Getir) öğenin kendi ölçek animasyonları beklesin diye ortak kayıt
    /// (2026-12-26, kullanıcı bildirimi: soğuk açılışta Günlük ya da Oyna düğmesi giriş animasyonunu atlayıp en baştan tam boyutta
    /// görünüyordu). Kök ölçeğini yazan bileşenler (KeceDugme nabzı/dikkati, GunlukDugmeAni) giriş sürerken köke dokunmaz,
    /// giriş bitince kendi animasyonunu başlatır. Update yok; yalnız giriş başında/sonunda çağrılır.
    /// </summary>
    public static class GirisAnimasyonu
    {
        static readonly HashSet<Transform> suren = new();
        static readonly List<IGirisDinleyici> dinleyiciler = new();

        public static bool Suruyor(Transform t) => t != null && suren.Contains(t);

        public static void Basla(Transform t)
        {
            suren.Add(t);
            t.GetComponents(dinleyiciler);
            foreach (var d in dinleyiciler) d.GirisBasladi();
            dinleyiciler.Clear();
        }

        /// Giriş tamamlandı: kendi animasyonları başlar.
        public static void Bitti(Transform t)
        {
            if (t == null || !suren.Remove(t)) return;
            t.GetComponents(dinleyiciler);
            foreach (var d in dinleyiciler) d.GirisBitti();
            dinleyiciler.Clear();
        }

        /// Giriş yarıda kaldı (ekran kapanıyor, düğmeye basıldı): kayıt sessizce düşer, sahibi kendi akışını sürdürür.
        public static void Birak(Transform t) { if (t != null) suren.Remove(t); }
    }

    /// Giriş animasyonu sürerken kök ölçeğine dokunmaması gereken bileşen.
    public interface IGirisDinleyici
    {
        void GirisBasladi();
        void GirisBitti();
    }
}
