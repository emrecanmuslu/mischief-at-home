using System;
using UnityEngine;

namespace Yaramaz
{
    public enum BolumTuru { Sirali, Zamanli, Zincirleme }
    /// Seviyenin özel türü (2026-12-14): haritada farklı görünür; Bonus ilk bitirişte +1 ipucu verir.
    public enum BolumOzel { Normal, TersGun, Bonus }
    public enum Sonuc { SonrakiDurum, Basari, Kaza }
    /// Çocuk hedefine varınca ne olur: bekler (uzanır), bölüm biter ya da kaza olur.
    public enum Varis { Bekle, Basari, Kaza }
    /// Kazaya eşlik eden özel görüntü.
    public enum KazaEfekti { Yok, Sigorta, KediKabarir, Cizim } // Cizim: kırılma yok (toz, çarpma sesi, sarsıntı yok); karalama kendi sesini çalar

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
        public BolumOzel ozel;
        public Metin gorev;
        public Sprite gorevSimge;
        public Metin bitisYazisi;

        [Header("Oda ve yerleşim")]
        public GameObject oda;
        [Tooltip("Ev kamerasının asılı olduğu tavan köşesi ve ekrandaki adı")]
        public Vector3 kameraYeri = new(-2.3f, 2.5f, -2.3f);
        public Metin kameraAdi;
        [Tooltip("Odanın iç duvar yüzeyleri (x en az/en çok, z en az/en çok), metre: eşyalar dışarı çıkamaz")]
        public Vector4 odaSiniri = new(-2.5f, 2.5f, -2.5f, 2.5f);
        public Yerlesim[] yerlesimler;
        public Vector3 cocukYeri;
        public float cocukAci;
        [Tooltip("Çocuğun elinde tuttuğu (çatal vb.); başarıda yere bırakır")]
        public GameObject cocukElinde;
        [Tooltip("Gece (2026-12-14): güneş ve ortam ışığı kısık, mavimsi başlar (uyku vakti seviyeleri)")]
        public bool gece;

        [Header("Akış")]
        public string ilkDurum;
        public Durum[] durumlar;
        public Kaza[] kazalar;

        /// Haftalık sıralamanın hız hedefi (sn; 0 = otomatik). Kullanıcı kararı 2026-12-14: her bölüme sabit süre olmaz, zorluğuna göre.
        [Tooltip("Haftalık sıralama hız hedefi (sn). 0: çözüm adımlarından otomatik hesaplanır.")]
        public float hizHedef;

        /// Hız hedefi: elle verilmediyse çözümdeki oyuncu hamlesi sayısından (ipucu adımları) — kolay bölüm kısa, uzun zincir uzun.
        public float HizHedefi
        {
            get
            {
                if (hizHedef > 0f) return hizHedef;
                int adim = 0; float bekleme = 0f;
                if (durumlar != null)
                    foreach (var d in durumlar)
                    {
                        int n = d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0 ? d.ipucuAdimlari.Length : string.IsNullOrEmpty(d.ipucuEsya) ? 0 : 1;
                        adim += n;
                        if (n > 0 && d.sure > 0f) bekleme += d.sure * 0.5f; // zamanlı adımlar: beklemenin yarısı
                    }
                return Mathf.Round(8f + Mathf.Max(1, adim) * 7f + bekleme);
            }
        }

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
        [Tooltip("Başta alınamaz (kapalı kutunun içinde); kutu açılınca serbest kalır")]
        public bool kilitli;
        [Tooltip("Başlangıç durumu (2026-12-14): nesne IBaslangicDurumu ise kurulunca verilir (ör. kedi \"uyuyor\")")]
        public string durum;
    }

    /// <summary>Yerleşimde verilen başlangıç durumunu alan nesne (ör. Hayvan: "uyuyor").</summary>
    public interface IBaslangicDurumu { void BaslangicDurumu(string durum); }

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
        [Tooltip("Koşarak gider (yoksa yürür)")]
        public bool kosar;
        [Tooltip("Yürüme hızı çarpanı (sessizce sokulma için <1)")]
        public float hizCarpani = 1f;
        [Tooltip("Hedefe varınca: bekler, bölüm biter ya da 'sureDolunca' kazası olur")]
        public Varis varinca;
        [Header("Ağır çekim (son an)")]
        [Tooltip(">0: çocuk hedefe 'agirCekimMesafe' kadar yaklaşınca ağır çekime girer ve kalan yolu bu kadar saniyede alır (2026-12-13: 20 sn); yetişirse 'sureDolunca' kazası")]
        public float agirCekim;
        [Tooltip("Ağır çekimin başladığı uzaklık (metre)")]
        public float agirCekimMesafe = 1.4f;
        [Header("Durum başlarken")]
        [Tooltip("Hareket eden hayvan (kimlik) ve gideceği yer (kimlik)")]
        public string hayvan;
        public string hayvanHedef;
        [Header("Zamanlı")]
        [Tooltip("0: normal hızla gider ve bekler. >0: hedefe bu sürede varır, varınca 'sureDolunca' kazası olur")]
        public float sure;
        public string sureDolunca;
        [Header("Oyuncunun hamleleri")]
        public Gecis[] gecisler;
        [Header("İpucu")]
        public string ipucuEsya;
        public string ipucuYer;
        [Tooltip("Adım adım ipucu (2026-12-13): tamamlanmamış ilk adım gösterilir; boşsa ipucuEsya → ipucuYer tek adımdır")]
        public IpucuAdim[] ipucuAdimlari;
        [Tooltip("Tek adımlı ipucunun yazısı (ipucuAdimlari boşken)")]
        public Metin ipucuYazisi;
        [Tooltip("Zincirde bu duruma geçilince altta çıkan kısa plan bildirimi (çocuğun yeni planı; ör. \"Tabureyi kapıp tırmanacak!\"). Boşsa yok")]
        public Metin planYazisi;
    }

    /// <summary>İpucu adımı: eşya → yer. Eşyada '|' ile seçenek yazılabilir (ör. "kapak1|kapak2"); yer boşsa eşya yalnız parlar.</summary>
    [Serializable]
    public class IpucuAdim
    {
        public string esya, yer;
        [Tooltip("İpucu yazısı: bu adımda ne yapılacağı, kısa ve net (ör. \"Vazoyu duvardaki rafa kaldır.\")")]
        public Metin yazi;
        public IpucuAdim() { }
        public IpucuAdim(string esya, string yer, Metin yazi = null) { this.esya = esya; this.yer = yer; this.yazi = yazi; }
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
        [Tooltip("Kaza beklemeden olur (düzeltme payı yok): ör. yanlış prizi kapatınca çocuk kendi prizine koşar (2026-12-13)")]
        public bool hemen;
        [Tooltip("Yarı doğru çözüm (2026-12-13): çözer ama evin elektriği kesilir (şalter); ev kararır, Temiz ev yıldızı gider")]
        public bool karartir;
        [Tooltip("Başarı hemen gelmez (kullanıcı kararı 2026-12-13): çocuk eşyayı görür, yanına koşar, eline/kucağına alır; başarı o an gelir (ayı, kaşık, fare)")]
        public bool alir;
        [Tooltip("Doğru eşya, erken (kullanıcı kararı 2026-12-13): kaza olmaz; çocuk şaşırır ('?'), eşya yerinde kalır ve doğru adımda sayılır, çocuk yoluna devam eder")]
        public bool erken;
        [Tooltip("Bu yolla kazanılınca bitiş ekranında çıkan yazı (2026-12-14): boşsa bölümün bitisYazisi. Gizli/alternatif yollarda genel yazı yanlış düşmesin diye")]
        public Metin bitis;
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
        public KazaEfekti efekt;
        [Tooltip("Taşı (2026-12-14): kazadan önce çocuk bu eşyayı (tabure, sandalye, kutu) alır, hedefin önüne taşıyıp koyar, üstüne tırmanır; sonra kaza olur. Boş = doğrudan hedefe gider")]
        public string tasi;
    }
}
