using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Seviye 10 ve 26: baloncuk halkasına hava üflenince ("ufuruldu") halkadan ~6 sn boyunca odaya gerçek sabun baloncukları
    /// süzülür (ortak Baloncuk sistemi; tek gecikmeli döngü, Update yok). Üfleme sürerken de halkadan tek tük baloncuk çıkar (Ufleyici).
    /// </summary>
    public class BaloncukBulutu : MonoBehaviour, IMekanikSonucu
    {
        public float sure = 6f;
        bool basladi;
        Transform halka;

        /// Baloncukların çıktığı yer: halkanın ortası.
        public Vector3 Agiz
        {
            get
            {
                if (halka == null) halka = transform.Find("Halka");
                return halka != null ? halka.position : transform.position + Vector3.up * 0.5f;
            }
        }

        public void MekanikBitti(string olay)
        {
            if (basladi) return;
            basladi = true;
            Ses.Cal3B(Ses.Tur.Isilti, transform.position, 0.9f, 1.3f);
            int n = Mathf.RoundToInt(sure / 0.14f);
            Tween.Delay(this, 0f, b => b.Puf(n));
        }

        // bölüm kapanınca gecikmeli döngü yok edilen nesnede kalmasın (PrimeTween "OnComplete callback was ignored", regresyon 2026-12-20)
        void OnDisable() => Tween.StopAll(this);

        void Puf(int kalan)
        {
            if (kalan <= 0 || this == null) return;
            var yon = Random.insideUnitCircle.normalized * Random.Range(0.5f, 0.9f);
            Baloncuk.Ufle(Agiz, new Vector3(yon.x, Random.Range(0.15f, 0.45f), yon.y), Random.Range(1, 3), 0.2f);
            Tween.Delay(this, 0.14f, b => b.Puf(kalan - 1));
        }
    }
}
