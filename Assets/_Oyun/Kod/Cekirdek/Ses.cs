using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sesler. Klipler Resources/Sesler/&lt;Tur&gt;/ klasöründe (birden çok çeşit: her çalışta rastgele biri, art arda aynısı değil).
    /// Cal: arayüz sesi (2B). Cal3B: dünya sesi, kaynağın konumundan (yön ve mesafeyle sönümlenir); havuzlu kaynaklar, çöp yok.
    /// Kaynaklar: Kenney Impact Sounds + Interface Sounds (CC0).
    /// </summary>
    public static class Ses
    {
        public enum Tur { Bas, Tik, Yildiz, Odul, Basari, Kaza, Firlat, Sur, Birak, CarpmaSeramik, CarpmaPlastik, Adim, Kikir, Kedi, KediTisla, Sigorta, AgirCekim, GeriSayim, Kapak, Konfeti, Isilti, Zipla, Ret, Tepki }

        const int HavuzBoyu = 10;
        static AudioSource arayuz;
        static readonly AudioSource[] havuz = new AudioSource[HavuzBoyu];
        static int siradaki;
        static readonly Dictionary<Tur, AudioClip[]> klipler = new();
        static readonly Dictionary<Tur, int> sonCalinan = new();

        static AudioClip Sec(Tur tur)
        {
            if (!klipler.TryGetValue(tur, out var k)) { k = Resources.LoadAll<AudioClip>("Sesler/" + tur); klipler[tur] = k; }
            if (k == null || k.Length == 0) return null;
            if (k.Length == 1) return k[0];
            sonCalinan.TryGetValue(tur, out int son);
            int i = Random.Range(0, k.Length - 1); if (i >= son) i++; // art arda aynısı çalmasın
            sonCalinan[tur] = i;
            return k[i];
        }

        /// Arayüz sesi (yönsüz).
        public static void Cal(Tur tur, float ses = 1f, float perde = 1f)
        {
            if (!Application.isPlaying) return;
            var k = Sec(tur); if (k == null) return;
            if (arayuz == null)
            {
                var g = new GameObject("ArayuzSesi"); Object.DontDestroyOnLoad(g);
                arayuz = g.AddComponent<AudioSource>(); arayuz.spatialBlend = 0f; arayuz.playOnAwake = false;
            }
            arayuz.pitch = perde * Random.Range(0.96f, 1.04f);
            arayuz.PlayOneShot(k, ses);
        }

        /// Dünya sesi: verilen konumdan, 3B. erisim: sesin duyulduğu en uzak mesafe (metre).
        public static void Cal3B(Tur tur, Vector3 konum, float ses = 1f, float perde = 1f, float erisim = 14f)
        {
            if (!Application.isPlaying) return;
            var k = Sec(tur); if (k == null) return;
            var s = havuz[siradaki];
            if (s == null)
            {
                var g = new GameObject("DunyaSesi" + siradaki); Object.DontDestroyOnLoad(g);
                s = g.AddComponent<AudioSource>(); s.playOnAwake = false; s.spatialBlend = 1f;
                s.rolloffMode = AudioRolloffMode.Logarithmic; s.minDistance = 1.2f; s.dopplerLevel = 0f;
                havuz[siradaki] = s;
            }
            siradaki = (siradaki + 1) % HavuzBoyu;
            s.transform.position = konum; s.maxDistance = erisim;
            // çocuk sesi çeşitliliği (2026-12-15): tek klipli kıkırdama/ret/şaşırma her seferinde biraz farklı perdede (0,9–1,15)
            bool cocukSesi = tur == Tur.Kikir || tur == Tur.Ret || tur == Tur.Tepki;
            s.pitch = perde * (cocukSesi ? Random.Range(0.9f, 1.15f) : Random.Range(0.93f, 1.07f)) * Mathf.Lerp(0.55f, 1f, Mathf.Max(0.05f, Time.timeScale)); // ağır çekimde ses kalınlaşır
            s.PlayOneShot(k, ses);
        }
    }
}
