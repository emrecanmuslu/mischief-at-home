using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Köpük balonu asası (Seviye 44 gizli çözümü, kullanıcı kararı 2026-12-27): çocuğa verilince (Konuldu kimlik → cocuk) çocuk
    /// eline alır ve olduğu yerde balon üfler: halkadan birkaç sabun balonu uçuşur. Update yok; kısa, sınırlı bir dizi.
    /// </summary>
    public class BaloncukAsasi : MonoBehaviour
    {
        [Tooltip("Balonların çıktığı halka")] public Transform halka;
        [Tooltip("Kaç kez üfler")] public int ufleme = 9;
        bool basladi;

        void OnEnable() => Olaylar.Oldu += Geldi;
        void OnDisable() => Olaylar.Oldu -= Geldi;

        void Geldi(Olay o)
        {
            if (basladi || o.tur != OlayTuru.Konuldu || o.yer != "cocuk") return;
            var e = GetComponent<Etkilesimli>(); if (e == null || o.esya != e.kimlik) return;
            basladi = true;
            Sequence.Create().ChainDelay(1.2f).Chain(Sequence.Create(ufleme).ChainCallback(this, a => a.Puf()).ChainDelay(0.55f));
        }

        void Puf()
        {
            var p = halka != null ? halka.position : transform.position + Vector3.up * 0.4f;
            var kam = Camera.main; var yon = kam != null ? (kam.transform.position - p) : Vector3.back; yon.y = 0f;
            Baloncuk.Ufle(p, Vector3.up * 0.3f + yon.normalized * 0.25f, 3, 0.2f, 0.03f, 0.075f, Random.value < 0.3f);
        }
    }
}
