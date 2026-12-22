#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yalnız editörde (mobil test 3 ses dengesi, 2026-12-22): dinleyicinin duyduğu son karışımı ölçer. AudioListener'ın nesnesine
    /// takılır; Basla → (ses çalınır) → Bitir: etkin RMS (tepenin −40 dB üstündeki 50 ms pencerelerin ortalaması, çevrimdışı
    /// ölçümle aynı yöntem) ve örnek tepesi, dBFS. Oyunda yok (derlemeye girmez).
    /// </summary>
    public class SesOlcer : MonoBehaviour
    {
        public static SesOlcer Ornek;
        readonly List<float> pencere = new();
        readonly object kilit = new();
        double toplam; int sayi, pencereBoyu = 2400; float tepe; bool olcuyor;

        public static SesOlcer Tak()
        {
            if (Ornek != null) return Ornek;
            var l = FindFirstObjectByType<AudioListener>(); if (l == null) return null;
            Ornek = l.gameObject.AddComponent<SesOlcer>();
            Ornek.pencereBoyu = Mathf.Max(256, AudioSettings.outputSampleRate / 20);
            return Ornek;
        }

        public void Basla() { lock (kilit) { pencere.Clear(); toplam = 0; sayi = 0; tepe = 0f; olcuyor = true; } }

        /// (etkin RMS dBFS, tepe dBFS, pencere sayısı)
        public Vector3 Bitir()
        {
            lock (kilit)
            {
                olcuyor = false;
                if (pencere.Count == 0) return new Vector3(-120f, -120f, 0f);
                float enCok = 0f; foreach (var p in pencere) enCok = Mathf.Max(enCok, p);
                float esik = enCok * 1e-4f; // −40 dB (güç)
                double t = 0; int n = 0; foreach (var p in pencere) if (p >= esik) { t += p; n++; }
                float rms = n > 0 ? 10f * Mathf.Log10((float)(t / n) + 1e-12f) : -120f;
                return new Vector3(rms, 20f * Mathf.Log10(tepe + 1e-9f), n);
            }
        }

        void OnAudioFilterRead(float[] data, int kanal)
        {
            if (!olcuyor) return;
            lock (kilit)
            {
                for (int i = 0; i < data.Length; i += kanal)
                {
                    float m = 0f; for (int c = 0; c < kanal; c++) { float v = data[i + c]; m += v; if (Mathf.Abs(v) > tepe) tepe = Mathf.Abs(v); }
                    m /= kanal; toplam += m * m; sayi++;
                    if (sayi >= pencereBoyu) { pencere.Add((float)(toplam / sayi)); toplam = 0; sayi = 0; }
                }
            }
        }
    }
}
#endif
