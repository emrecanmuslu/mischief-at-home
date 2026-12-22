using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Son karışımın tepe sınırlayıcısı (mobil test 3 ses dengesi, 2026-12-22). AudioListener'ın nesnesinde, ses iş parçacığında
    /// çalışır: örnek −0,5 dBFS'yi aşacaksa kazanç o an düşer (atak anlık, taşma yok), sonra ~80 ms'de 1'e döner. Mixer'ın
    /// sıkıştırıcısı 10 ms'den hızlı vuruşları (kaza, kırılma kameraya yakınken) tutamıyordu; ölçüm: üç yüksek ses yakında üst üste
    /// +5,6 dBFS. Bellek ayırmaz; örnek başına bir çarpma ve karşılaştırma. Ses.Klip/Klip3B ilk çalışta takar.
    /// </summary>
    public sealed class SesSiniri : MonoBehaviour
    {
        const float Tavan = 0.944f; // −0,5 dBFS
        static SesSiniri ornek;
        float kazanc = 1f, donus;

        public static void Tak()
        {
            if (ornek != null) return;
            var l = FindFirstObjectByType<AudioListener>(); if (l == null) return;
            ornek = l.GetComponent<SesSiniri>(); if (ornek == null) ornek = l.gameObject.AddComponent<SesSiniri>();
        }

        void Awake() { donus = 1f - Mathf.Exp(-1f / (0.08f * Mathf.Max(8000, AudioSettings.outputSampleRate))); }
        void OnDestroy() { if (ornek == this) ornek = null; }

        void OnAudioFilterRead(float[] data, int kanal)
        {
            float g = kazanc, d = donus;
            for (int i = 0; i < data.Length; i += kanal)
            {
                float m = 0f;
                for (int c = 0; c < kanal; c++) { float v = data[i + c]; if (v < 0f) v = -v; if (v > m) m = v; }
                if (m * g > Tavan) g = Tavan / m; // anlık atak
                for (int c = 0; c < kanal; c++) data[i + c] *= g;
                g += (1f - g) * d; // yumuşak dönüş
            }
            kazanc = g;
        }
    }
}
