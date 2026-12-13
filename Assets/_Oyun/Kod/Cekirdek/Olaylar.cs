using System;

namespace Yaramaz
{
    public enum OlayTuru { Konuldu, Alindi, Dokunuldu, Kirildi }

    /// <summary>Oyuncunun dünyadaki bir hamlesi: hangi eşya, nereye / neye.</summary>
    public struct Olay
    {
        public OlayTuru tur;
        public string esya;
        public string yer;
        public override string ToString() => $"{tur} {esya} → {yer}";
    }

    /// <summary>Hamle yayını. Eşyalar yayınlar, bölüm yöneticisi dinler (eşya bölümü bilmez).</summary>
    public static class Olaylar
    {
        public static event Action<Olay> Oldu;
        public static void Yayinla(OlayTuru tur, string esya, string yer = null) =>
            Oldu?.Invoke(new Olay { tur = tur, esya = esya, yer = yer });
    }
}
