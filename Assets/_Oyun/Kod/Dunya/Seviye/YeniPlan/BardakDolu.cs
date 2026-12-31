using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Seviye 29 ve 37: bardak/kupa dolum penceresinde doldurulunca ("doldu") içindeki sıvı görünür, yükselir.</summary>
    public class BardakDolu : MonoBehaviour, IMekanikSonucu
    {
        public Transform sivi;
        Color renk = new(1f, 0.86f, 0.45f);
        /// Dolacak içeceğin rengi (SebilIcecek: su mavi, meyve suyu turuncu, limonata sarı; 2026-12-31).
        public void Renk(Color c)
        {
            renk = c;
            if (sivi != null && sivi.TryGetComponent<Kutu3B>(out var k)) k.RenkAyarla(c);
        }
        public void MekanikBitti(string olay)
        {
            if (olay != "doldu" || sivi == null) return;
            var o = sivi.localScale; sivi.localScale = new Vector3(o.x, 0.01f, o.z); sivi.gameObject.SetActive(true);
            Tween.Scale(sivi, o, 0.5f, Ease.OutBack);
            Parcacik.Sac(transform.position + Vector3.up * 0.15f, renk, 5, 0.3f);
        }
    }
}
