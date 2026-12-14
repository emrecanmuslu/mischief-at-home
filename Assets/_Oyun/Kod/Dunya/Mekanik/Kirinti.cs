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
        public void Temizle()
        {
            if (Temiz) return; Temiz = true;
            Parcacik.Tutam(transform.position + Vector3.up * 0.05f, new Color(0.95f, 0.93f, 0.88f), 6, 0.3f, 0.12f, 0.05f, 0.6f);
            Tween.Scale(transform, Vector3.zero, 0.35f, Ease.InBack).OnComplete(this, k => k.gameObject.SetActive(false));
        }
    }
}
