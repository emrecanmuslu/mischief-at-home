using UnityEngine;

namespace Yaramaz
{
    /// Evim ekranının simgeleri (Resources/Ev/EvArayuz; EvIcerik editör aracı bağlar). Yalnız Evim kartı ve Evim ekranı yükler.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Arayüzü")]
    public class EvArayuz : ScriptableObject
    {
        public Sprite ev, yildiz, kilit, oynat, tik, kapat, dondur, kutu, ok, kamera, el;
        [Header("Tur 9 taslak simgeleri (2026-12-21)")]
        public Sprite kalem, geri, oyna, iptal, dondurInce, onay, kaldir, kuyruk;
        public Sprite sekmeMobilya, sekmeSus, sekmeDuvar, sekmeZemin, sekmeSekil, sekmeKagit;
        static EvArayuz ornek;
        public static EvArayuz Ornek => ornek != null ? ornek : ornek = Resources.Load<EvArayuz>("Ev/EvArayuz");
    }
}
