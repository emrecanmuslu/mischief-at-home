using System;
using UnityEngine;

namespace Yaramaz
{
    public enum BolumTuru { Sirali, Zamanli, Zincirleme }
    public enum Sonuc { SonrakiDurum, Basari, Kaza }

    /// <summary>
    /// Bir bölümün tamamı: oda, yerleşim (ortak prefablar), çocuğun durumları ve oyuncu hamlelerinin sonuçları.
    /// Durumlar bir ağ kurar: her durumda çocuk bir şeye niyetlenir; oyuncunun hamlesi bir geçişe uyarsa
    /// çocuk sonraki duruma geçer, bölüm biter ya da komik kaza olur. Böylece sıralı, zamanlı ve
    /// zincirleme/dallanan bölümler aynı yapıyla yazılır. Çözüm deterministiktir.
    /// </summary>
    [CreateAssetMenu(menuName = "Yaramaz/Bölüm", fileName = "Bolum")]
    public class BolumVerisi : ScriptableObject
    {
        [Header("Kimlik")]
        public BolumTuru tur;
        public Metin gorev;
        public Sprite gorevSimge;
        public Metin bitisYazisi;

        [Header("Oda ve yerleşim")]
        public GameObject oda;
        public Yerlesim[] yerlesimler;
        public Vector3 cocukYeri;
        public float cocukAci;

        [Header("Akış")]
        public string ilkDurum;
        public Durum[] durumlar;
        public Kaza[] kazalar;

        public Durum DurumBul(string k) { foreach (var d in durumlar) if (d.kimlik == k) return d; return null; }
        public Kaza KazaBul(string k) { foreach (var z in kazalar) if (z.kimlik == k) return z; return null; }
    }

    /// <summary>Dil tablosu anahtarı + Türkçe metin.</summary>
    [Serializable]
    public class Metin
    {
        public string anahtar, turkce;
        public Metin() { }
        public Metin(string a, string t) { anahtar = a; turkce = t; }
        public override string ToString() => string.IsNullOrEmpty(anahtar) ? turkce : Dil.T(anahtar, turkce);
    }

    /// <summary>Odaya konan ortak prefab (eşya, mobilya). Kimlik boşsa prefabdakini kullanır.</summary>
    [Serializable]
    public class Yerlesim
    {
        public GameObject prefab;
        public string kimlik;
        public Vector3 konum;
        public float aci;
        [Tooltip("Alfa 0 = prefab rengi")]
        public Color renk = new(1, 1, 1, 0);
    }

    [Serializable]
    public class Durum
    {
        public string kimlik;
        [Header("Çocuğun niyeti")]
        public Sprite niyetSimge;
        public Color niyetRenk = new(0.85f, 0.44f, 0.31f);
        [Tooltip("Çocuğun yöneldiği nesnenin kimliği (boş = yerinde durur)")]
        public string hedef;
        [Tooltip("Hedefe ne kadar yakında durur (metre)")]
        public float yaklasma = 0.75f;
        [Header("Zamanlı")]
        [Tooltip("0: normal hızla gider ve bekler. >0: hedefe bu sürede varır, varınca 'sureDolunca' kazası olur")]
        public float sure;
        public string sureDolunca;
        [Header("Oyuncunun hamleleri")]
        public Gecis[] gecisler;
        [Header("İpucu")]
        public string ipucuEsya;
        public string ipucuYer;
    }

    [Serializable]
    public class Gecis
    {
        public OlayTuru olay;
        [Tooltip("Boş = herhangi")]
        public string esya, yer;
        public Sonuc sonuc;
        public string sonraki;
        public string kaza;
        [Tooltip("Gizli/alternatif çözüm: yıldız katkısı")]
        public bool gizli;
    }

    [Serializable]
    public class Kaza
    {
        public string kimlik;
        public Metin yazi;
        [Tooltip("Kazada fırlayıp kırılan eşya (boş = yalnız toz)")]
        public string kirilan;
        [Tooltip("Çocuğun kaza için gittiği nesne (boş = kırılan eşya)")]
        public string nereye;
        [Tooltip("O nesneye ne kadar yaklaşır (metre)")]
        public float yaklasma = 0.55f;
    }
}
