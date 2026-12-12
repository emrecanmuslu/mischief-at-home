using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Arayüz ve kısa efekt sesleri (2B). Klipler Resources/Sesler/&lt;Tur&gt; adıyla aranır; yoksa sessiz geçer.
    /// Dünya sesleri (çocuk, eşya) ayrıca 3B kaynaktan çalınır.
    /// </summary>
    public static class Ses
    {
        public enum Tur { Bas, Tik, Yildiz, Odul, Basari, Kaza, Firlat, Sur, Birak }

        static AudioSource kaynak;
        static readonly Dictionary<Tur, AudioClip> klipler = new();

        public static void Cal(Tur tur, float ses = 1f, float perde = 1f)
        {
            if (!Application.isPlaying) return;
            if (!klipler.TryGetValue(tur, out var k)) { k = Resources.Load<AudioClip>("Sesler/" + tur); klipler[tur] = k; }
            if (k == null) return;
            if (kaynak == null)
            {
                var g = new GameObject("ArayuzSesi"); Object.DontDestroyOnLoad(g);
                kaynak = g.AddComponent<AudioSource>(); kaynak.spatialBlend = 0f; kaynak.playOnAwake = false;
            }
            kaynak.pitch = perde * Random.Range(0.96f, 1.04f);
            kaynak.PlayOneShot(k, ses);
        }
    }
}
