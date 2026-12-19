using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Koşul birleştirici (2026-12-15, "iki koşul da tamamlanınca" adımları): her koşul "Tur esya yer" (ör. "Dokunuldu supurge temizledi",
    /// "Konuldu pecete cocuk"); her eşyanın son olayına bakılır. Hepsi sağlanınca bir kez "Dokunuldu kimlik tamam" yayınlanır.
    /// </summary>
    public class KosulBirlestir : Etkilesimli, IBaslangicDurumu
    {
        public string[] kosullar;
        readonly System.Collections.Generic.Dictionary<string, string> son = new();
        readonly System.Collections.Generic.HashSet<string> olanlar = new();
        bool bitti;
        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Duy; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Duy; }

        /// Yerleşim durumu (2026-12-19): "kosullar=Dokunuldu supurge temizledi|Dokunuldu cam buharSilindi".
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("kosullar", out var v)) kosullar = v.Split('|');
        }

        void Duy(Olay o)
        {
            if (bitti || o.esya == kimlik) return;
            string anahtar = o.tur + " " + o.esya;
            if (o.tur == OlayTuru.Alindi) { son.Remove(OlayTuru.Konuldu + " " + o.esya); return; }
            son[anahtar] = o.yer;
            olanlar.Add(o.tur + " " + o.esya + " " + o.yer); // anlık olaylar (temizledi, yuzTemiz) kalıcı sayılır
            foreach (var k in kosullar)
            {
                var p = k.Split(' ');
                if (p.Length < 3) continue;
                bool konum = p[0] == nameof(OlayTuru.Konuldu);
                if (konum ? !(son.TryGetValue(p[0] + " " + p[1], out var y) && y == p[2]) : !olanlar.Contains(k)) return;
            }
            bitti = true;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "tamam");
        }
    }
}
