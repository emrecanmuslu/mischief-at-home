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
        [Tooltip("Oda prefabı (Addressables; Revize 4)")]
        public PrefabRef oda;
        [Tooltip("Ev kamerasının asılı olduğu tavan köşesi ve ekrandaki adı")]
        public Vector3 kameraYeri = new(-2.3f, 2.5f, -2.3f);
        [Tooltip("Bölüm başında kameranın çocukla birlikte kadraja aldığı ek nokta (sıfır: yok; ilk durumun hedefi varsa o). Ör. Seviye 12: sepetin gezdiği alan")]
        public Vector3 kameraOdak;
        public Metin kameraAdi;
        [Tooltip("İkinci kamera (sıfır: yok). Varsa ekranda KAM düğmesi çıkar; oyuncu iki kamera arasında geçer (2026-12-15)")]
        public Vector3 kamera2Yeri;
        [Tooltip("İkinci kameranın baktığı nokta ve ekrandaki adı")]
        public Vector3 kamera2Odak;
        public Metin kamera2Adi;
        [Tooltip("Odanın iç duvar yüzeyleri (x en az/en çok, z en az/en çok), metre: eşyalar dışarı çıkamaz")]
        public Vector4 odaSiniri = new(-2.5f, 2.5f, -2.5f, 2.5f);
        public Yerlesim[] yerlesimler;
        public Vector3 cocukYeri;
        [Tooltip("Açık: çocuk tam cocukYeri'nde başlar (hikâye gereği: yatakta, kanepede...). Kapalı: hedefe en uzun yürüme yolu olan, kameradan görünen yer otomatik seçilir (2026-12-15)")]
        public bool sabitBaslangic;
        public float cocukAci;
        [Tooltip("Çocuğun elinde tuttuğu (çatal vb.); başarıda yere bırakır")]
        public PrefabRef cocukElinde;
        [Tooltip("Gece (2026-12-14): güneş ve ortam ışığı kısık, mavimsi başlar (uyku vakti seviyeleri)")]
        public bool gece;
        [Tooltip("Renk teması (yeniden tasarım 2026-12-14): odanın duvar/zemin/süpürgelik/kapı/halı renkleri; kullan kapalıysa oda prefab renginde")]
        public RenkTemasi tema = new();
        [Tooltip("Duvar deseni (2026-12-21): DuvarDesenListesi kimliği; boş = temanın düz duvar rengi. Editör bağlar (Yaramaz/Entegrasyon/Duvar desenlerini kur)")]
        public string duvarDesen;
        [Tooltip("Odanın kendi başlangıç durumu (IBaslangicDurumu olan oda bileşenlerine verilir; ör. bahçe \"temiz\": çocuk çamursuz başlar)")]
        public string odaDurumu;
        [Tooltip("Bahçe (2026-12-16): kamera köşesindeki sol ve ön çalıların boy çarpanı (1: şablon). Kamera kapıya/eve dönünce çalılar kadrajı örtüyorsa küçültülür, kenara itilir; şablon öbür bahçe seviyelerinde değişmez")]
        [Range(0.3f, 1f)] public float caliBoyu = 1f;
        [Tooltip("Dedektörde tuzaklı tepecik açmanın süre cezası (sn; 0: varsayılan DedektorNokta.CezaSaniye = 3). A4 zorluk kararı 2026-12-22: finallerde (S104, S120) 1,5")]
        public float dedektorCeza;
        [Tooltip("Anne geliyor sayacı (sistem 8, 2026-12-14): >0 ise bölüm başında bu kadar saniyelik sayaç başlar; bitince kapıda anne sesi, kaza yoksa başarı")]
        public float anneSure;
        [Tooltip("Annenin geldiği kapının yeri (ayak sesi ve kapı sesi buradan çalar)")]
        public Vector3 anneYeri;

        [Header("Akış")]
        public string ilkDurum;
        public Durum[] durumlar;
        public Kaza[] kazalar;

        /// Haftalık sıralamanın hız hedefi (sn; 0 = otomatik). Kullanıcı kararı 2026-12-14: her bölüme sabit süre olmaz, zorluğuna göre.
        [Tooltip("Haftalık sıralama hız hedefi (sn). 0: çözüm adımlarından otomatik hesaplanır.")]
        public float hizHedef;

        [Header("Öğretim (2026-12-15)")]
        [Tooltip("Sürükleme öğreticisi: bu eşyadan (kimlik) ...")]
        public string ogretEsya;
        [Tooltip("... bu yere (kimlik) sürükleyen el animasyonu. Oyuncunun ilk sürüklemesine dek çocuğun ağır çekim sayacı başlamaz")]
        public string ogretYer;
        [Tooltip("Yeni mekaniğin ilk gösterimi (Dünya 2/3, 2026-12-19; A4 2026-12-22: Dünya 1 mekanik girişleri de): seviye ilk kez oynanırken görev kartından sonra şu anki adımın yazılı ipucu kendiliğinden çıkar (ipucu hakkı düşmez)")]
        public bool yeniMekanik;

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
        [Tooltip("Eşya/mobilya prefabı (Addressables; Revize 4)")]
        public PrefabRef prefab;
        public string kimlik;
        public Vector3 konum;
        public float aci;
        [Tooltip("Alfa 0 = prefab rengi")]
        public Color renk = new(1, 1, 1, 0);
        [Tooltip("Başta alınamaz (kapalı kutunun içinde); kutu açılınca serbest kalır")]
        public bool kilitli;
        [Tooltip("Başlangıç durumu (2026-12-14): nesne IBaslangicDurumu ise kurulunca verilir (ör. kedi \"uyuyor\")")]
        public string durum;
        [Tooltip("Boyut (Bölme gibi Kutu3B kökler için, metre): sıfır = prefab boyu")]
        public Vector3 olcek;
    }

    /// <summary>Oda renk teması (Tasarim/Bolum_Yeniden_Tasarim.md §1.1). Alfa 0 olan renk uygulanmaz.</summary>
    [Serializable]
    public class RenkTemasi
    {
        public bool kullan;
        [Tooltip("Arka ve ön duvar")] public Color duvarA;
        [Tooltip("Sağ ve sol duvar, bölmeler")] public Color duvarB;
        public Color zemin, supurgelik, kapi, hali;
        [Tooltip("Fayans/karo duvarlar (mutfak, banyo)")] public Color fayans;
    }

    /// <summary>Durumu varılınca tepki veren nesne (Durum.varincaTetik, Kaza.once): ör. karalama kâğıda çizer, çamur birikintisi bular.</summary>
    public interface IVarisTepkisi { void CocukVardi(); }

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
        [Tooltip("Hayvan hedefe kaçmaz, oyuncak gibi kovalar (kabarmadan; ör. kurmalı arabanın durağı)")]
        public bool hayvanKovalar;
        [Tooltip("Yanıltıcı balon (sistem 14): çocuğun sandığı şeyin simgesi; ağır çekim başlayınca balon titreyip asıl simgeye (niyetSimge) döner")]
        public Sprite sanilan;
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
        [Header("Yeniden tasarım (2026-12-14)")]
        [Tooltip("Çocuğun ilgi etiketleri: bu etiketi taşıyan ama geçişi olmayan eşya verilince çocuk merakla bakar (reddetmez); öbürlerini reddeder")]
        public string[] istek;
        [Tooltip("Varınca başarıysa: bu eşyayı gidip alır (kucaklar), başarı alınca gelir (boş = almaz)")]
        public string varincaAl;
        /// Tek adımlı ipucunun çalışma anı dizisi (BolumYoneticisi.Adimlar; kaydedilmez, performans paketi 2).
        [NonSerialized] public IpucuAdim[] tekAdim;
        [Tooltip("Varınca başarıysa: yarı doğru çözüm, Temiz ev yıldızı gider (ör. ruj kâğıda harcandı)")]
        public bool bedel;
        [Tooltip("Bedelin harcanan eşyası (kimlik) ve simgesi: bitiş panosunda \"X harcandı\" satırı ve sönük yıldızda rozet (2026-12-15)")]
        public string bedelEsya;
        public Sprite bedelSimge;
        [Tooltip("Varınca başarıysa bitiş yazısı (boşsa bölümünkü)")]
        public Metin bitis;
        [Tooltip("Varınca bu nesneye haber verilir (IVarisTepkisi): ör. karalama çizmeye başlar")]
        public string varincaTetik;
        [Header("Görünür eylem (Bölüm 2, 2026-12-14)")]
        [Tooltip("Varınca başarıdan önce çocuğun yaptığı hareket (Cocuk.Eylem): Dans, Sev, Ara, Heyecan, Alkis, Uyu:yatak, MinderdeZipla:minder, Yuzdur:havuz, Firlat:OvalHali... '+' ile sırayla (Ic+Uyu:yatak). Boş = yok")]
        public string varisHareketi;
        [Tooltip("Bu duruma geçilince yola çıkmadan önceki tepki (Cocuk.Eylem; ör. \"Kokla\": koku aldı, burnu havada; 2026-12-28, Seviye 54). Boş = düşünür ya da şaşırır")]
        public string gecisTepkisi;
        [Tooltip("Varınca başarıysa kapıdan bu ebeveyn girer (Karakterler/<ad>: Baba, Anne), çocuğa döner ve sevinip alkışlar; çocuk elindekini\n" +
            "atmaz (hediye). Kapı: bölümün anneYeri, boşsa en yakın kapı. 2026-12-29, S70: hediye hazır olunca baba gelmiyor, çocuk robotu atıyordu")]
        public string gelen;
        [Header("Oyalanma (2026-12-28, Seviye 51)")]
        [Tooltip(">0 ve varınca Bekle: hedefe varınca bu kadar sn oyalanır (varisHareketi sürer), sonra 'oyalaninca' durumuna geçer (kaza değil; ör. aynada surat yapar, sonra makineye döner)")]
        public float oyalanma;
        public string oyalaninca;
        [Header("Sakla-ara (sistem 7)")]
        [Tooltip("Çocuğun sırayla aradığı yerler; doluysa durum hedefe yürümez, bu yerleri gezer")]
        public AramaAdim[] arama;
        [Tooltip("Aranan eşyanın kimliği")]
        public string aranan;
        [Tooltip("Aklına gelmeyen yerler (eşyanın son konduğu yuva kimliği): buradaysa bulamaz")]
        public string[] saklanma;
        [Tooltip("Bulunca olan kaza; buluncaYuksek: eşya yüksekteyse (tabureyle tırmanır)")]
        public string bulunca, buluncaYuksek;
        [Tooltip("Anne geliyor sayacı (sistem 8) bu durumdayken biterse başarı yerine bu kaza olur (Seviye 30: izler hâlâ ortada). Boş = başarı")]
        public string anneKaza;
    }

    /// <summary>Sakla-ara adımı: çocuk bu nesneye gider, hareketi yapar, balonda yerin simgesi; eşya yakınındaysa bulur.</summary>
    [Serializable]
    public class AramaAdim
    {
        public string yer;
        public Sprite simge;
        [Tooltip("Arama hareketi: Egil (altına bakar), EtrafaBak, Uzan (yukarı uzanır)")]
        public string hareket = "Egil";
        [Tooltip("Eşya bu yerin bu kadar yakınındaysa (yatay, metre) bulunur")]
        public float yaricap = 0.6f;
        public float yaklasma = 0.55f;
        public AramaAdim() { }
        public AramaAdim(string yer, Sprite simge, string hareket, float yaricap, float yaklasma = 0.55f)
        { this.yer = yer; this.simge = simge; this.hareket = hareket; this.yaricap = yaricap; this.yaklasma = yaklasma; }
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
        [Tooltip("Çözer ama Temiz ev yıldızı gider (karartir'ın ışıksız genellemesi; ör. ruj kâğıda harcandı)")]
        public bool bedel;
        [Tooltip("Bedelin harcanan eşyası (kimlik; bitiş panosunda \"X harcandı\" satırı, 2026-12-15). Boş + karartir: ev karanlıkta")]
        public string bedelEsya;
        [Tooltip("Bedelin simgesi (bitiş panosunda sönük yıldızın üstündeki rozet)")]
        public Sprite bedelSimge;
        [Tooltip("Öğretim (2026-12-15): yanlış yer ağır çekimde de hemen kaza olmaz; balon sallanır, oyuncu eşyayı geri alabilir, süre bitince olur")]
        public bool bekler;
        [Tooltip("Başarıda çocuğun eylemi (2026-12-28, ortak eylemler): \"Uyu:~yastik\", \"MinderdeZipla:minder\", \"Giy+Uyu\" ('+' sırayla). Alınan hediyede boşsa eşyanın türü seçer (giyer, yer, TV açar, kucaklar)")]
        public string hareket;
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
        [Tooltip("Kazadan önce çocuk bu eşyayı alıp elinde götürür (ör. bagetler); eşya ulaşılmazsa (yüksekte, kapalıda) eli boş gider")]
        public string alip;
        [Tooltip("Kazadan önce önce bu nesneye uğrar, zıplar, nesneye haber verir (IVarisTepkisi; ör. çamur birikintisi)")]
        public string once;
        [Tooltip("Kırılan eşyayı önce başına geçirir (abajur şapka), sonra eşya düşer")]
        public bool basina;
        [Tooltip("Kaza anında bu nesneye haber verilir (IVarisTepkisi): ör. hediye kutusu açılır, kapı ardına kadar açılır")]
        public string tetik;
        [Tooltip("Tırman (2026-12-14, Seviye 28/33): kaza yerine vardıktan sonra çocuk bu dünya noktasına (y = basamağın üstü) tırmanır, uzanır; sonra kaza. Sıfır = yok")]
        public Vector3 tirmanYeri;
        [Tooltip("Çocuk izi / kaza hissi türü (KazaHissi.Tur adı, ör. \"BoyaKovasi\"); boş: kimlik/eşyadan çıkarılır (Dünya 2/3, 2026-12-19)")]
        public string iz;
        /// Çalışma anı kopyası (düşen hedef: tırmanmasız sürüm; varlık değişmez).
        public Kaza Kopya() => (Kaza)MemberwiseClone();
    }
}
