using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yerleşim durum metni ("anahtar=deger;…") okuyucu (Aşama 6 Dünya 2 bölümleri, 2026-12-19): bileşenler her seviyede ayrı
    /// prefab kopyası istemeden ayarlanır (KayitGeriSar, GurultuBari, AkisHedefi, KosulBirlestir). Liste: virgül; vektör: "x,y,z".
    /// </summary>
    public static class DurumMetni
    {
        public static Dictionary<string, string> Ayir(string durum)
        {
            var d = new Dictionary<string, string>();
            if (string.IsNullOrEmpty(durum)) return d;
            foreach (var parca in durum.Split(';'))
            {
                int e = parca.IndexOf('='); if (e <= 0) continue;
                d[parca.Substring(0, e).Trim()] = parca.Substring(e + 1).Trim();
            }
            return d;
        }

        public static string[] Liste(string v) => string.IsNullOrEmpty(v) ? new string[0] : v.Split(',');
        public static bool Evet(string v) => v == "1" || v == "true" || v == "evet";
        public static float Sayi(string v, float varsayilan = 0f) => float.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : varsayilan;
        public static Vector3 Vektor(string v, Vector3 varsayilan)
        {
            var p = Liste(v); if (p.Length != 3) return varsayilan;
            return new Vector3(Sayi(p[0]), Sayi(p[1]), Sayi(p[2]));
        }
    }
}
