using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Pop-up / mekanik sonucu dünyada görünen nesne (ör. kesilen kurdele: balonlar sepeti uçurur).</summary>
    public interface IMekanikSonucu { void MekanikBitti(string olay); }

    /// <summary>
    /// Dokununca keçe yakın-plan penceresini açan dünya nesnesi (makas, koli bandı, çamaşır makinesi paneli, sebil, termos).
    /// Ön koşul (isteğe bağlı): son olayı "onKosulYer" olan "onKosulEsya" (ör. bardak → muslukYuvasi, makineKapagi → kapali);
    /// sağlanmadıysa nesne sallanır, "Dokunuldu kimlik kosulsuz" yayınlanır. Başarıda "Dokunuldu olayEsya olayYer", taşınca
    /// "Dokunuldu olayEsya tasti" yayınlanır; sonuç nesnesine (etkiKimlik, IMekanikSonucu) haber verilir. Bir kez başarılır.
    /// </summary>
    public class PopUpTetik : MonoBehaviour, IDokunulur, ITestCozum
    {
        public PopUpModu mod;
        [Tooltip("Yayınlanacak olayın eşyası (boş: bu nesnenin kimliği)")]
        public string olayEsya;
        public string olayYer = "tamam";
        public string onKosulEsya, onKosulYer;
        [Tooltip("Başarıda haber verilen nesnenin kimliği (IMekanikSonucu)")]
        public string etkiKimlik;
        public float hedefAci = 135f;
        public Vector2 bant = new(0.75f, 0.9f);
        public Color sivi = new(0.98f, 0.62f, 0.22f);
        bool bitti;
        readonly Dictionary<string, string> son = new();

        string Kimlik => GetComponentInParent<Etkilesimli>() is Etkilesimli e ? e.kimlik : name;

        void OnEnable() => Olaylar.Oldu += Duy;
        void OnDisable() => Olaylar.Oldu -= Duy;
        void Duy(Olay o) { if (!string.IsNullOrEmpty(o.esya)) son[o.esya] = o.tur == OlayTuru.Alindi ? null : o.yer; }

        public void Dokun()
        {
            if (bitti || KecePopUp.Acik) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return;
            if (!string.IsNullOrEmpty(onKosulEsya) && !(son.TryGetValue(onKosulEsya, out var y) && y == onKosulYer))
            {
                Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 7f), 0.3f, 10);
                Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.6f);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, Kimlik, "kosulsuz");
                return;
            }
            KecePopUp.Ac(mod, Sonuc, hedefAci, bant, sivi);
        }

        public void TestCoz()
        {
            if (bitti) return;
            if (!string.IsNullOrEmpty(onKosulEsya) && !(son.TryGetValue(onKosulEsya, out var y) && y == onKosulYer)) { Dokun(); return; }
            Sonuc(1);
        }

        void Sonuc(int s)
        {
            string esya = string.IsNullOrEmpty(olayEsya) ? Kimlik : olayEsya;
            if (s == 0) return;
            string olay = s > 0 ? olayYer : "tasti";
            if (s > 0) bitti = true;
            if (!string.IsNullOrEmpty(etkiKimlik) && Etkilesimli.Bul(etkiKimlik) is Etkilesimli e)
                foreach (var m in e.GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(olay);
            foreach (var m in GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(olay);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya, olay);
        }
    }
}
