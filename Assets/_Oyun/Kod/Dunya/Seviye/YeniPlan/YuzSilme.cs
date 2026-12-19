using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Seviye 15 (2026-12-15, kullanıcı isteği): peçete çocuğa verilince keçe pencerede çocuğun çikolatalı yüzü açılır; oyuncu
    /// parmağıyla lekeleri siler. Bitince "Dokunuldu yuz silindi" yayınlanır. Pencere çarpıyla kapatılırsa kısa süre sonra yeniden
    /// açılır (çocuk peçeteyi tutup bekliyor). Olayla çalışır, Update yok.
    /// </summary>
    public class YuzSilme : MonoBehaviour
    {
        [Tooltip("Silinince yayınlanan olayın eşya kimliği (bölüm verisi bu kimliği bekler; denetim aracı da buradan okur)")]
        public string olayEsya = "yuz";

        public string esya = "pecete";
        /// Pencere yalnız bu durumlardan birine girilince açılır: çocuk peçeteyi alınca (önce açılırsa "yuz silindi" boşa düşüyordu).
        public string durumOnEki = "sil";
        bool bekliyor, bitti;

        void OnEnable() => Olaylar.Oldu += Duy;
        void OnDisable() => Olaylar.Oldu -= Duy;

        void Duy(Olay o)
        {
            if (bitti || bekliyor || o.tur != OlayTuru.Konuldu || o.esya != esya || o.yer != "cocuk") return;
            bekliyor = true;
            Tween.Delay(this, 0.7f, s => s.Ac());
        }

        void Ac()
        {
            if (bitti) return;
            if (BolumYoneticisi.Etkin == null || !BolumYoneticisi.Etkin.Aktif) { bekliyor = false; return; }
            var d = BolumYoneticisi.Etkin.DurumKimlik;
            if (d == null || !d.StartsWith(durumOnEki)) { Tween.Delay(this, 0.3f, s => s.Ac()); return; } // çocuk peçeteyi henüz almadı
            if (KecePopUp.Acik) { Tween.Delay(this, 0.5f, s => s.Ac()); return; }
            KecePopUp.Ac(PopUpModu.Sil, Sonuc);
        }

        void Sonuc(int s)
        {
            if (s > 0)
            {
                bitti = true;
                var c = FindFirstObjectByType<Cocuk>();
                if (c != null) Parcacik.Sac(c.transform.position + Vector3.up * 1.05f, Color.white, 8, 0.4f);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, olayEsya, "silindi");
            }
            else Tween.Delay(this, 1.2f, x => x.Ac()); // kapattı: çocuk peçeteyle bekliyor, pencere yeniden açılır
        }
    }
}
