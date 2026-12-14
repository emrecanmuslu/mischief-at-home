using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Seviye 10 ve 26: baloncuk halkasına hava üflenince ("ufuruldu") odaya ~6 sn boyunca onlarca parlak baloncuk süzülür
    /// (ortak parçacık havuzundan; tek gecikmeli döngü, Update yok).
    /// </summary>
    public class BaloncukBulutu : MonoBehaviour, IMekanikSonucu
    {
        public float sure = 6f, yayilma = 1.3f;
        bool basladi;
        static readonly Color[] Renkler = { new(0.80f, 0.92f, 1f), new(1f, 0.86f, 0.95f), new(0.88f, 1f, 0.90f) };

        public void MekanikBitti(string olay)
        {
            if (basladi) return;
            basladi = true;
            Ses.Cal3B(Ses.Tur.Isilti, transform.position, 0.9f, 1.3f);
            int n = Mathf.RoundToInt(sure / 0.12f);
            Tween.Delay(this, 0f, b => b.Puf(n));
        }

        void Puf(int kalan)
        {
            if (kalan <= 0 || this == null) return;
            var a = transform.position + Vector3.up * 0.25f;
            var son = a + new Vector3(Random.Range(-yayilma, yayilma), Random.Range(0.4f, 1.6f), Random.Range(-yayilma, yayilma));
            Parcacik.Ucur(a, son, Renkler[kalan % Renkler.Length], Random.Range(0.05f, 0.09f), Random.Range(1.6f, 2.6f), 0.3f);
            Tween.Delay(this, 0.12f, b => b.Puf(kalan - 1));
        }
    }
}
