using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Robot süpürgenin topladığı yığın (un, kurabiye kırıntısı). Çarpıştırıcısı yoktur; süpürge üstünden geçince küçülüp kaybolur.</summary>
    public class Kirinti : MonoBehaviour
    {
        public static readonly List<Kirinti> Hepsi = new();
        public bool Temiz { get; private set; }
        void OnEnable() => Hepsi.Add(this);
        void OnDisable() => Hepsi.Remove(this);
        /// Oklava hamuru toplarken (S95, 2026-12-28): kırıntı kısa bir kavisle hedefe uçar, orada küçülüp kaybolur.
        public void Topla(Vector3 hedef, float gecikme)
        {
            if (Temiz) return; Temiz = true;
            var bas = transform.position;
            Tween.Custom(this, 0f, 1f, 0.45f, (k, t) => k.transform.position = Vector3.Lerp(bas, hedef, t) + Vector3.up * Mathf.Sin(t * Mathf.PI) * 0.25f,
                    Ease.InOutSine, startDelay: gecikme)
                .OnComplete(this, k => { Parcacik.Tutam(hedef, new Color(0.97f, 0.89f, 0.70f), 4, 0.2f, 0.08f, 0.04f, 0.5f); k.gameObject.SetActive(false); });
            Tween.Scale(transform, transform.localScale * 0.5f, 0.45f, startDelay: gecikme);
        }

        public void Temizle()
        {
            if (Temiz) return; Temiz = true;
            Parcacik.Tutam(transform.position + Vector3.up * 0.05f, new Color(0.95f, 0.93f, 0.88f), 6, 0.3f, 0.12f, 0.05f, 0.6f);
            Tween.Scale(transform, Vector3.zero, 0.35f, Ease.InBack).OnComplete(this, k => k.gameObject.SetActive(false));
        }
    }
}
