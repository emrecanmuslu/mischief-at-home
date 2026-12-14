using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Akışın (hava/su) hedefi: nişan noktası "yaricap" içinde "sure" kadar tutulunca "Dokunuldu olayEsya olayYer" yayınlanır,
    /// aynı nesnedeki IMekanikSonucu'lara haber verilir; "sonraki" hedef (kimlik, aynı türden) o an etkinleşir. Kaza hedefi de
    /// olabilir (açık kapı: "sulandi"). Kendi Etkilesimli'si yoksa adıyla anılır.
    /// </summary>
    public class AkisHedefi : MonoBehaviour
    {
        public static readonly List<AkisHedefi> Hepsi = new();
        public bool hava = true, su = true;
        public float sure = 1f, yaricap = 0.35f;
        public string olayEsya, olayYer = "ufuruldu";
        [Tooltip("Başta kapalı: önceki hedef bitince açılır")]
        public bool etkin = true;
        [Tooltip("Tuzak hedef (ör. açık kapı): otomatik test buna su tutmaz")] public bool tuzak;
        public string sonraki;
        [Tooltip("Tekrar tetiklenebilir (kaza hedefleri değil; bir kez)")]
        public bool bitti;
        [System.NonSerialized] public float birikim;
        void OnEnable() => Hepsi.Add(this);
        void OnDisable() => Hepsi.Remove(this);
        public Vector3 Merkez => transform.position;
    }
}
