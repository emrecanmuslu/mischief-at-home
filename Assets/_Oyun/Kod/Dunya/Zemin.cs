using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ayak sesi zemini (2026-12-16): çocuğun bastığı yerin cinsi (halı, ahşap, fayans, çim). Seviye kurulurken bir kez taranır:
    /// odanın türü varsayılan zemini verir (bahçe çim, mutfak/banyo fayans, öbürleri ahşap parke); halı/paspas/yolluk, bahçedeki
    /// basamak taşları ve eşik, bahçeden görünen evin iç zemini ayrı bölge olarak saklanır. Sorgu adım başına birkaç sınır kutusu
    /// karşılaştırmasıdır (ışın yok, çöp yok); taşınabilir halı yer değiştirirse güncel sınırı kullanılır.
    /// </summary>
    public static class Zemin
    {
        public enum Tur { Hali, Ahsap, Fayans, Cim }

        static Tur varsayilan = Tur.Ahsap;
        static readonly List<Renderer> halilar = new(), taslar = new(), parkeler = new();

        /// Seviye kuruldu: oda ve yerleşimler taranır (bölüm kökünün altındaki her şey).
        public static void Kur(Transform kok, GameObject oda)
        {
            halilar.Clear(); taslar.Clear(); parkeler.Clear();
            string odaAd = oda != null ? oda.name : "";
            // Dünya 2/3 (2026-12-19): balkon karo, veranda/plaj avlu çim-kum (tahta ve taş yollar aşağıda ayrı bölge)
            varsayilan = odaAd.StartsWith("Bahce") || odaAd.StartsWith("Veranda") || odaAd.StartsWith("PlajAvlu") ? Tur.Cim
                : odaAd.StartsWith("Mutfak") || odaAd.StartsWith("Banyo") || odaAd.StartsWith("Balkon") ? Tur.Fayans
                : Tur.Ahsap;
            if (kok == null) return;
            foreach (var t in kok.GetComponentsInChildren<Transform>(true))
            {
                var ad = t.name;
                List<Renderer> liste = ad.Contains("Hali") || ad.Contains("Paspas") || ad.StartsWith("Yolluk") ? halilar
                    : ad.StartsWith("BasamakTasi") || ad == "Esik" || ad == "KapiOnu" || ad.StartsWith("TasYol") ? taslar
                    : ad == "IcZemin" || ad.StartsWith("VerandaTahta") || ad.StartsWith("IskeleTahta") ? parkeler
                    : null;
                if (liste == null) continue;
                foreach (var r in t.GetComponentsInChildren<Renderer>(true))
                    if (!liste.Contains(r)) liste.Add(r);
            }
        }

        /// Bu noktada (ayak hizası) basılan zemin.
        public static Tur Bul(Vector3 p)
        {
            if (Icinde(halilar, p)) return Tur.Hali;
            if (Icinde(taslar, p)) return Tur.Fayans;
            if (Icinde(parkeler, p)) return Tur.Ahsap;
            return varsayilan;
        }

        static bool Icinde(List<Renderer> liste, Vector3 p)
        {
            for (int i = 0; i < liste.Count; i++)
            {
                var r = liste[i];
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                var b = r.bounds;
                if (p.x >= b.min.x && p.x <= b.max.x && p.z >= b.min.z && p.z <= b.max.z && b.max.y < p.y + 0.35f && b.max.y > p.y - 0.3f) return true;
            }
            return false;
        }

        /// Zeminin ayak sesi.
        public static Ses.Tur AdimSesi(Tur z) => z switch
        {
            Tur.Ahsap => Ses.Tur.AdimAhsap,
            Tur.Fayans => Ses.Tur.AdimFayans,
            Tur.Cim => Ses.Tur.AdimCim,
            _ => Ses.Tur.Adim,
        };

        public static Ses.Tur AdimSesi(Vector3 p) => AdimSesi(Bul(p));
    }
}
