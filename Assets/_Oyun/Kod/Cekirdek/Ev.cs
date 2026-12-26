using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Meta ev verisi ve ekonomisi (Tasarim/Meta_Ev_Plani.md, faz 1). Hepsi Kayit üstünden (bulut kaydına girer).
    /// Harcanabilir yıldız = seviyelerden kazanılan toplam + ek kaynaklar (takvim, sandık, reklam, mağaza) − harcanan.
    /// Toplam kazanılan yıldız (sandık eşiği, sıralama, harita) harcamakla düşmez. Eski kayıtta harcanan 0 olduğundan
    /// bakiye kendiliğinden "o ana dek kazanılan toplam" olur.
    /// Oda kaydı: ev.oda.&lt;kimlik&gt; = JSON (alınan eşyalar; yerleştirildiyse hücre, yüzey, yön, yükseklik).
    /// </summary>
    public static class Ev
    {
        const string KEk = "ev.ekyildiz", KHarcanan = "ev.harcanan", KOda = "ev.oda.", KBitti = "ev.bitti.", KTamam = "ev.tamam.", KSonOda = "ev.son";

        [Serializable] public class Yer
        {
            public string e;          // eşya kimliği
            public bool konuldu;      // false: envanterde (alınmış, yerleştirilmemiş)
            public int x, y, yon;     // ızgara hücresi (duvar eşyasında x yatay, y yükseklik), yön 0..3 (×90°)
            public int yuzey;         // EvYuzey (tek bayrak)
            public float h;           // üst yüzeye konduysa yükseklik (m)
        }
        [Serializable] class OdaKaydi { public List<Yer> esyalar = new(); }

        /// Seviyelerden kazanılan toplam yıldız (OyunAkisi her toplamada yazar).
        public static int Kazanilan { get; set; }
        public static int Ek => Kayit.GetInt(KEk, 0);
        public static int Harcanan => Kayit.GetInt(KHarcanan, 0);
        public static int Harcanabilir => Mathf.Max(0, Kazanilan + Ek - Harcanan);

        /// Bakiye, alım ya da yerleşim değişti (menü sayacı, düğme rozeti dinler).
        public static event Action Degisti;

        /// Seviye dışı kaynaktan yıldız (takvim, sandık, reklam, mağaza). Toplam kazanılan yıldıza (sıralamaya) eklenmez.
        public static void YildizEkle(int n, string kaynak)
        {
            if (n <= 0) return;
            Kayit.SetInt(KEk, Ek + n);
            if (kaynak == "iap") Kayit.BulutDisiEkle(KEk, n); // O3: satın alınan yıldız buluta gidene dek cihazda da sayılır
            Kayit.Save();
            Analiz.Olay("star_earn", ("adet", n), ("kaynak", kaynak));
            Degisti?.Invoke();
        }

        // ---------------- oda kaydı ----------------
        static readonly Dictionary<string, OdaKaydi> onbellek = new();

        static OdaKaydi Oku(EvOdasi o) => Oku(o.kimlik);
        static OdaKaydi Oku(string oda)
        {
            if (onbellek.TryGetValue(oda, out var k)) return k;
            k = null;
            var s = Kayit.GetString(KOda + oda, "");
            if (s.Length > 0) try { k = JsonUtility.FromJson<OdaKaydi>(s); } catch { k = null; }
            k ??= new OdaKaydi(); k.esyalar ??= new List<Yer>();
            onbellek[oda] = k; return k;
        }

        static void Yaz(EvOdasi o)
        {
            Kayit.SetString(KOda + o.kimlik, JsonUtility.ToJson(Oku(o))); Kayit.Save();
            Degisti?.Invoke();
        }

        /// Bulut kaydı yüklenince önbellek boşaltılır.
        public static void Yenile() { onbellek.Clear(); acilisOnbellek.Clear(); etkin = null; Degisti?.Invoke(); }

        public static IReadOnlyList<Yer> Esyalar(EvOdasi o) => Oku(o).esyalar;
        public static Yer Bul(EvOdasi o, string e) => Bul(o.kimlik, e);
        static Yer Bul(string oda, string e) { foreach (var y in Oku(oda).esyalar) if (y.e == e) return y; return null; }
        public static bool Alindi(EvOdasi o, EvEsyasi e) => Bul(o, e.kimlik) != null;

        /// Çapa eşyası alınmadan öbürleri kilitli.
        public static bool Acik(EvOdasi o, EvEsyasi e)
        {
            if (e.capa || o.esyalar == null) return true;
            foreach (var c in o.esyalar) if (c != null && c.capa && !Alindi(o, c)) return false;
            return true;
        }

        public static int AlinanSayi(EvOdasi o) { int n = 0; if (o.esyalar != null) foreach (var e in o.esyalar) if (e != null && Alindi(o, e)) n++; return n; }
        /// Odaya yerleştirilmiş (envanterde durmayan) eşya sayısı.
        public static int KonulanSayi(EvOdasi o) { int n = 0; if (o.esyalar != null) foreach (var e in o.esyalar) if (e != null && Bul(o, e.kimlik) is Yer y && y.konuldu) n++; return n; }
        /// Oda bitti mi (kullanıcı kararı 2026-12-26): bütün eşyaları ODAYA YERLEŞTİRİLMİŞ olmalı; envanterde duran sayılmaz.
        /// Canlı hesaplanır: eşya envantere alınınca oda "bitmemiş"e döner (ödül bir kez verilir, KBitti geri alınmaz).
        public static bool Tamam(EvOdasi o) => o != null && o.esyalar != null && o.esyalar.Length > 0 && KonulanSayi(o) >= o.esyalar.Length;
        /// Özetten (oda varlığı yüklenmeden) aynı kural: listedeki bütün eşyalar odada mı.
        static bool OzetTamam(EvListesi l, int i)
        {
            var oz = l.OzetAl(i);
            if (oz?.esya == null || oz.esya.Length == 0) return Kayit.GetInt(KTamam + l.odalar[i], 0) == 1; // özet yoksa eski işaret
            foreach (var e in oz.esya) { var y = Bul(oz.ad, e); if (y == null || !y.konuldu) return false; }
            return true;
        }

        /// Satın al: bakiye yeter, eşya açık ve alınmamışsa yıldız harcanır, eşya envantere girer.
        public static bool Al(EvOdasi o, EvEsyasi e)
        {
            if (o == null || e == null || Alindi(o, e) || !Acik(o, e) || Harcanabilir < e.fiyat) return false;
            Kayit.SetInt(KHarcanan, Harcanan + e.fiyat);
            Oku(o).esyalar.Add(new Yer { e = e.kimlik });
            Kayit.SetString(KSonOda, o.kimlik);
            Analiz.Olay("star_spend", ("adet", e.fiyat), ("esya", e.kimlik));
            Analiz.Olay("item_buy", ("esya", e.kimlik), ("oda", o.kimlik), ("fiyat", e.fiyat));
            Yaz(o);
            return true;
        }

        /// Eşyayı odaya koy (ya da yerini değiştir).
        public static void Koy(EvOdasi o, string e, int x, int y, int yon, EvYuzey yuzey, float h)
        {
            var k = Bul(o, e); if (k == null) return;
            k.konuldu = true; k.x = x; k.y = y; k.yon = yuzey == EvYuzey.Duvar ? Mathf.Max(0, yon) : ((yon % 4) + 4) % 4; k.yuzey = (int)yuzey; k.h = h; // duvarda yon = duvar sırası
            Kayit.SetString(KSonOda, o.kimlik);
            Yaz(o);
        }

        /// Eşyayı envantere geri al (bedava).
        public static void Kaldir(EvOdasi o, string e)
        {
            var k = Bul(o, e); if (k == null || !k.konuldu) return;
            k.konuldu = false; Yaz(o);
        }

        // ---------------- oda akışı (tur 9, 2026-12-17: oda Seviye N'de açılır; birden çok oda aynı anda açık olabilir) ----------------
        /// Açılmış en ileri seviye (1'den; OyunAkisi kayıt yüklenince ve seviye açılınca yazar).
        public static int AcikSeviye { get; set; } = 1;

        public static bool OdaAcik(EvOdasi o) => o != null && AcikSeviye >= o.acilisSeviye;

        /// Listedeki odanın açılış seviyesi (oda varlığı yüklenmeden: odalar seviyeye göre sıralıdır, ad → varlık önbelleği).
        static readonly Dictionary<string, int> acilisOnbellek = new();
        public static int AcilisSeviye(string ad)
        {
            if (acilisOnbellek.TryGetValue(ad, out int n)) return n;
            var l = EvListesi.Ornek; int i = l != null ? System.Array.IndexOf(l.odalar, ad) : -1; var oz = l?.OzetAl(i);
            if (oz != null) n = oz.acilis; else { var o = EvListesi.Oda(ad); n = o != null ? o.acilisSeviye : int.MaxValue; }
            acilisOnbellek[ad] = n; return n;
        }

        /// Açık odalardan sonuncusunun sırası (hiç yoksa 0: ilk oda her zaman açık sayılır).
        public static int SonAcikOdaNo
        {
            get
            {
                var l = EvListesi.Ornek; if (l == null || l.Sayi == 0) return -1;
                int son = 0;
                for (int i = 0; i < l.Sayi; i++) if (AcikSeviye >= AcilisSeviye(l.odalar[i])) son = i;
                return son;
            }
        }

        /// Etkin oda (Evim kartındaki N/12): son düzenlenen açık oda bitmediyse o; değilse ilk bitmemiş açık oda; hepsi bittiyse son açık oda.
        public static int EtkinOdaNo
        {
            get
            {
                var l = EvListesi.Ornek; if (l == null || l.Sayi == 0) return -1;
                int son = SonAcikOdaNo; string sonOda = Kayit.GetString(KSonOda, "");
                for (int i = 0; i <= son; i++) if (l.odalar[i] == sonOda && !OzetTamam(l, i)) return i;
                for (int i = 0; i <= son; i++) if (!OzetTamam(l, i)) return i;
                return son;
            }
        }
        static EvOdasi etkin;
        public static EvOdasi EtkinOda
        {
            get
            {
                int i = EtkinOdaNo; if (i < 0) return null;
                var ad = EvListesi.Ornek.odalar[i];
                if (etkin == null || etkin.name != ad) etkin = EvListesi.Oda(ad);
                return etkin;
            }
        }

        /// Evim açılınca ortadaki oda: son düzenlenen açık oda, yoksa etkin oda.
        public static EvOdasi MenuOdasi
        {
            get
            {
                var l = EvListesi.Ornek; if (l == null || l.Sayi == 0) return null;
                string son = Kayit.GetString(KSonOda, ""); int acikSon = SonAcikOdaNo;
                for (int i = 0; i <= acikSon && i < l.Sayi; i++) if (l.odalar[i] == son) return EvListesi.Oda(son);
                return EtkinOda;
            }
        }

        // ---------------- yeni oda bildirimi ----------------
        const string KAcildi = "ev.acildi.", KYeni = "ev.yeniOda";
        /// Seviye ilerleyince yeni açılan odanın (çevrilmiş) adı; yalnız bir kez döner. İlk oda başta açık olduğundan bildirilmez.
        /// Oda varlığı yüklenmez (hafif özet).
        public static string YeniAcilanOda()
        {
            var l = EvListesi.Ornek; if (l == null) return null;
            string yeni = null;
            for (int i = 0; i < l.Sayi; i++)
            {
                var ad = l.odalar[i];
                if (AcikSeviye < AcilisSeviye(ad) || Kayit.GetInt(KAcildi + ad, 0) == 1) continue;
                Kayit.SetInt(KAcildi + ad, 1); Kayit.Save();
                if (i == 0) continue;
                var oz = l.OzetAl(i);
                yeni = oz != null ? Dil.T(oz.adAnahtar, oz.adTr) : ad;
                Kayit.SetString(KYeni, ad); Kayit.Save();
                Analiz.Olay("room_unlock", ("oda", ad), ("seviye", AcikSeviye));
            }
            return yeni;
        }
        /// Evim'e henüz bakılmamış yeni oda var mı (kartta "Yeni!" rozeti).
        public static bool YeniOdaVar => Kayit.GetString(KYeni, "").Length > 0;
        /// Evim'e henüz bakılmamış yeni odanın liste adı (yoksa ""); Evim açılırken o odaya odaklanıp "YENİ" bandı göstermek için.
        public static string YeniOdaAdi => Kayit.GetString(KYeni, "");
        public static void YeniOdaGoruldu() { if (YeniOdaVar) { Kayit.DeleteKey(KYeni); Kayit.Save(); Degisti?.Invoke(); } }

        // ---------------- oda şekilleri (Tip A ücretsiz, B 10, C 15, D 20 yıldız) ----------------
        const string KSekil = "ev.sekil.", KSekilAl = "ev.sekilAl.";
        public static int SekilOku(string oda) => Kayit.GetInt(KSekil + oda, 0);
        public static bool SekilAlindi(EvOdasi o, int i) => i == 0 || Kayit.GetInt(KSekilAl + o.kimlik + "." + i, 0) == 1;

        public static bool SekilAl(EvOdasi o, int i)
        {
            if (o == null || i <= 0 || i >= o.SekilSayi || SekilAlindi(o, i)) return false;
            int f = o.sekiller[i].fiyat; if (Harcanabilir < f) return false;
            Kayit.SetInt(KHarcanan, Harcanan + f);
            Kayit.SetInt(KSekilAl + o.kimlik + "." + i, 1);
            Analiz.Olay("star_spend", ("adet", f), ("sekil", o.kimlik + "." + (char)('A' + i)));
            Analiz.Olay("shape_buy", ("oda", o.kimlik), ("sekil", ((char)('A' + i)).ToString()), ("fiyat", f));
            Kayit.Save(); Degisti?.Invoke();
            return true;
        }

        // ---- duvar desenleri (2026-12-21): bir kez alınan desen bütün odalarda kullanılır; seçim oda başına ----
        const string KDesen = "ev.desen.", KDesenAl = "ev.desenAl.";
        public static string DesenOku(string oda) => Kayit.GetString(KDesen + oda, "");
        /// Boş kimlik (odanın rengi) ve ücretsiz desen her zaman alınmış sayılır.
        public static bool DesenAlindi(string kimlik)
        {
            if (string.IsNullOrEmpty(kimlik)) return true;
            var d = DuvarDesenListesi.Bul(kimlik); if (d == null) return false;
            return d.fiyat <= 0 || Kayit.GetInt(KDesenAl + kimlik, 0) == 1;
        }

        public static bool DesenAl(string kimlik)
        {
            var d = DuvarDesenListesi.Bul(kimlik);
            if (d == null || DesenAlindi(kimlik) || Harcanabilir < d.fiyat) return false;
            Kayit.SetInt(KHarcanan, Harcanan + d.fiyat);
            Kayit.SetInt(KDesenAl + kimlik, 1);
            Analiz.Olay("star_spend", ("adet", d.fiyat), ("desen", kimlik));
            Analiz.Olay("wallpaper_buy", ("desen", kimlik), ("fiyat", d.fiyat));
            Kayit.Save(); Degisti?.Invoke();
            return true;
        }

        public static void DesenSec(EvOdasi o, string kimlik)
        {
            if (o == null || !DesenAlindi(kimlik)) return;
            o.Desen = kimlik ?? "";
            Kayit.SetString(KDesen + o.kimlik, o.Desen); Kayit.SetString(KSonOda, o.kimlik); Kayit.Save(); Degisti?.Invoke();
        }

        /// Şekli seç (alınmış olmalı). Yeni şekle sığmayan eşyalar odayı kuran (EvOda.Dogrula) tarafından envantere alınır.
        public static void SekilSec(EvOdasi o, int i)
        {
            if (o == null || !SekilAlindi(o, i)) return;
            o.SekilNo = i; Kayit.SetInt(KSekil + o.kimlik, i); Kayit.SetString(KSonOda, o.kimlik); Kayit.Save(); Degisti?.Invoke();
        }

        /// Oda bitti ama kutlaması (ödül + kartpostal) henüz verilmedi mi?
        public static bool KutlamaBekliyor(EvOdasi o) => o != null && Tamam(o) && Kayit.GetInt(KBitti + o.kimlik, 0) == 0;

        /// Kutlama verildi: ödül tek sefer.
        public static void KutlamaVerildi(EvOdasi o)
        {
            if (o == null || Kayit.GetInt(KBitti + o.kimlik, 0) == 1) return;
            Kayit.SetInt(KBitti + o.kimlik, 1); Kayit.Save();
            Analiz.Olay("room_complete", ("oda", o.kimlik));
        }

        /// Alınabilir (bakiye yeten, çapası alınmış ya da kendisi çapa, alınmamış) eşya sayısı, bütün açık odalarda: Evim kartında
        /// rozet, bildirim. Hafif özetten okunur (oda varlıkları ve modelleri ana menüde yüklenmez).
        public static int AlinabilirSayi()
        {
            var l = EvListesi.Ornek; if (l == null || l.Sayi == 0) return 0;
            int n = 0, b = Harcanabilir, son = SonAcikOdaNo;
            for (int i = 0; i <= son; i++)
            {
                var oz = l.OzetAl(i); if (oz?.esya == null) continue;
                bool capaVar = true;
                for (int j = 0; j < oz.esya.Length; j++) if (oz.capa[j] && Bul(oz.ad, oz.esya[j]) == null) capaVar = false;
                for (int j = 0; j < oz.esya.Length; j++)
                    if (Bul(oz.ad, oz.esya[j]) == null && (capaVar || oz.capa[j]) && oz.fiyat[j] <= b) n++;
            }
            return n;
        }

        /// Özetten odanın yerleştirilmiş / toplam eşya sayısı (Evim kartı N/12; envanterde duran sayılmaz).
        public static void OzetIlerleme(int odaNo, out int konulan, out int toplam)
        {
            konulan = toplam = 0; var oz = EvListesi.Ornek?.OzetAl(odaNo); if (oz?.esya == null) return;
            toplam = oz.esya.Length; foreach (var e in oz.esya) if (Bul(oz.ad, e) is Yer y && y.konuldu) konulan++;
        }
    }
}
