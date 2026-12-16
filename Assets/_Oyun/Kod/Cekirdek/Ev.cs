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
        const string KEk = "ev.ekyildiz", KHarcanan = "ev.harcanan", KOda = "ev.oda.", KBitti = "ev.bitti.", KSonOda = "ev.son";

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
            Kayit.SetInt(KEk, Ek + n); Kayit.Save();
            Analiz.Olay("star_earn", ("adet", n), ("kaynak", kaynak));
            Degisti?.Invoke();
        }

        // ---------------- oda kaydı ----------------
        static readonly Dictionary<string, OdaKaydi> onbellek = new();

        static OdaKaydi Oku(EvOdasi o)
        {
            if (onbellek.TryGetValue(o.kimlik, out var k)) return k;
            k = null;
            var s = Kayit.GetString(KOda + o.kimlik, "");
            if (s.Length > 0) try { k = JsonUtility.FromJson<OdaKaydi>(s); } catch { k = null; }
            k ??= new OdaKaydi(); k.esyalar ??= new List<Yer>();
            onbellek[o.kimlik] = k; return k;
        }

        static void Yaz(EvOdasi o)
        {
            Kayit.SetString(KOda + o.kimlik, JsonUtility.ToJson(Oku(o))); Kayit.Save();
            Degisti?.Invoke();
        }

        /// Bulut kaydı yüklenince önbellek boşaltılır.
        public static void Yenile() { onbellek.Clear(); Degisti?.Invoke(); }

        public static IReadOnlyList<Yer> Esyalar(EvOdasi o) => Oku(o).esyalar;
        public static Yer Bul(EvOdasi o, string e) { foreach (var y in Oku(o).esyalar) if (y.e == e) return y; return null; }
        public static bool Alindi(EvOdasi o, EvEsyasi e) => Bul(o, e.kimlik) != null;

        /// Çapa eşyası alınmadan öbürleri kilitli.
        public static bool Acik(EvOdasi o, EvEsyasi e)
        {
            if (e.capa || o.esyalar == null) return true;
            foreach (var c in o.esyalar) if (c != null && c.capa && !Alindi(o, c)) return false;
            return true;
        }

        public static int AlinanSayi(EvOdasi o) { int n = 0; if (o.esyalar != null) foreach (var e in o.esyalar) if (e != null && Alindi(o, e)) n++; return n; }
        public static bool Tamam(EvOdasi o) => o.esyalar != null && o.esyalar.Length > 0 && AlinanSayi(o) >= o.esyalar.Length;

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
            k.konuldu = true; k.x = x; k.y = y; k.yon = ((yon % 4) + 4) % 4; k.yuzey = (int)yuzey; k.h = h;
            Kayit.SetString(KSonOda, o.kimlik);
            Yaz(o);
        }

        /// Eşyayı envantere geri al (bedava).
        public static void Kaldir(EvOdasi o, string e)
        {
            var k = Bul(o, e); if (k == null || !k.konuldu) return;
            k.konuldu = false; Yaz(o);
        }

        // ---------------- oda akışı ----------------
        /// Açık oda: sırayla ilk bitmemiş oda (hepsi bittiyse son oda).
        public static int EtkinOdaNo
        {
            get
            {
                var l = EvListesi.Ornek; if (l == null || l.odalar == null || l.odalar.Length == 0) return -1;
                for (int i = 0; i < l.odalar.Length; i++) if (l.odalar[i] != null && !Tamam(l.odalar[i])) return i;
                return l.odalar.Length - 1;
            }
        }
        public static EvOdasi EtkinOda { get { int i = EtkinOdaNo; return i >= 0 ? EvListesi.Ornek.odalar[i] : null; } }

        /// Menüde gösterilecek oda: son düzenlenen (açık odalardan), yoksa etkin oda.
        public static EvOdasi MenuOdasi
        {
            get
            {
                var l = EvListesi.Ornek; if (l == null || l.odalar == null) return null;
                string son = Kayit.GetString(KSonOda, ""); int acikSon = EtkinOdaNo;
                for (int i = 0; i <= acikSon && i < l.odalar.Length; i++) if (l.odalar[i] != null && l.odalar[i].kimlik == son) return l.odalar[i];
                return EtkinOda;
            }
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

        /// Alınabilir (bakiye yeten, açık, alınmamış) eşya var mı: menü düğmesinde nabız + rozet.
        public static int AlinabilirSayi()
        {
            var o = EtkinOda; if (o == null || o.esyalar == null) return 0;
            int n = 0, b = Harcanabilir;
            foreach (var e in o.esyalar) if (e != null && !Alindi(o, e) && Acik(o, e) && e.fiyat <= b) n++;
            return n;
        }
    }
}
