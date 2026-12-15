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

        /// Akış bu hedefin üstünde: birikir; süre dolunca tetiklenir (olay, IMekanikSonucu, sonraki hedef). Tetiklendiyse true.
        public bool Biriktir(float dt)
        {
            if (!etkin || bitti) return false;
            birikim += dt;
            if (birikim < sure) return false;
            bitti = true;
            foreach (var m in GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(olayYer);
            if (!string.IsNullOrEmpty(sonraki))
                foreach (var s in Hepsi) if (s.name == sonraki || (s.GetComponent<Etkilesimli>() is Etkilesimli e && e.kimlik == sonraki)) s.etkin = true;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, string.IsNullOrEmpty(olayEsya) ? name : olayEsya, olayYer);
            return true;
        }

        /// Akış üstünden çekildi: birikim yavaşça söner.
        public void Sogut(float dt) => birikim = Mathf.Max(0f, birikim - dt * 0.5f);
    }
}
