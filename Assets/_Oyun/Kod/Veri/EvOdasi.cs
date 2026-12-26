using System;
using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// Meta ev oda şeklinin içindeki sabit yapı (Aşama 5, 2026-12-19): mutfak adası, kahvaltı barı, merdiven, cam duşakabin,
    /// spa platformu, ahşap kemer. Satın alınmaz; şekille gelir, kapladığı zemin hücrelerine eşya konmaz.
    [Serializable] public class EvYapi
    {
        [Tooltip("ada, bar, merdiven, dus, platform, kemer, model")] public string tur;
        [Tooltip("Sol-ön hücre")] public Vector2Int hucre;
        [Tooltip("Kapladığı hücreler (x en, y derinlik); kemer gibi duvar süsünde 0")] public Vector2Int iz;
        [Tooltip("Dönüş (×90°)")] public int yon;
        [Tooltip("Hazır model (ada/bar için tezgâh, tabure…); boşsa yapı kodla keçe parçalardan kurulur. Addressables bağlantısı.")] public PrefabRef model;
    }

    /// Meta ev oda şekli (Tasarim/Meta_Ev_Plani.md, Tip A/B/C/D): çokgen kontur (hücre biriminde, saat yönünün tersi, y = içeri)
    /// + şekle özel yapılar. A ücretsiz; B 10, C 15, D 20 yıldız.
    [Serializable] public class EvSekil
    {
        public string adAnahtar, adTr;
        [Min(0)] public int fiyat;
        public Vector2[] kontur;
        public EvYapi[] yapilar;
        public string Ad => Dil.T(adAnahtar, adTr);
    }

    /// Meta ev odası: boş duvar + zeminle başlar, eşyaları alınıp yerleştirildikçe dolar; hepsi alınınca oda biter.
    /// Oda **Seviye N'de** açılır (tur 9 kararı 2026-12-17), yıldızla alınmaz.
    [CreateAssetMenu(menuName = "Yaramaz/Ev Odası")]
    public class EvOdasi : ScriptableObject
    {
        /// Kimlik = varlık adı (Resources/Ev/Odalar/<ad>); kayıt anahtarı olduğundan ad değiştirilmez.
        public string kimlik => name;
        public string adAnahtar, adTr;
        [Tooltip("Bu seviyeye ulaşınca (seviye açılınca) oda açılır.")] [Min(1)] public int acilisSeviye = 1;
        [Tooltip("Izgara sınırı (hücre; bütün şekilleri kapsar). Hücre 0,25 m.")] public Vector2Int boyut = new(16, 12);
        [Tooltip("Duvar yüksekliği (hücre).")] public int duvarYukseklik = 10;
        [Tooltip("Duvar ve zemin keçe rengi.")] public Color duvar = new(0.93f, 0.87f, 0.78f), zemin = new(0.84f, 0.70f, 0.52f);
        [Tooltip("Eski kare maske (kullanılmıyor; şekiller 'sekiller' dizisinde).")] [TextArea(2, 4)] public string sekil;
        [Tooltip("Tip A/B/C/D şekilleri (0 = A, ücretsiz).")] public EvSekil[] sekiller;
        [Tooltip("Odanın evdeki yeri (hücre; adada odalar yan yana dizilir).")] public Vector2Int konum;
        public Color cati = new(0.70f, 0.33f, 0.25f);
        public EvEsyasi[] esyalar;
        [Min(0)] public int ipucuOdulu = 2;

        public string Ad => Dil.T(adAnahtar, adTr);

        /// Seçili şekil (Ev kaydından; oyun içinde Ev.SekilSec değiştirir).
        public int SekilNo { get => Mathf.Clamp(sekilNo, 0, Mathf.Max(0, SekilSayi - 1)); set { if (sekilNo != value) { sekilNo = value; maske = null; } } }
        [NonSerialized] int sekilNo;
        /// Seçili duvar deseni kimliği (Ev kaydından; boş = odanın kendi rengi). Oyun içinde Ev.DesenSec değiştirir.
        [NonSerialized] public string Desen = "";
        public int SekilSayi => sekiller != null ? sekiller.Length : 0;
        public EvSekil Sekil => SekilSayi > 0 ? sekiller[SekilNo] : null;

        /// Seçili şeklin konturu (hücre). Şekil yoksa tam dikdörtgen.
        public Vector2[] Kontur
        {
            get
            {
                var s = Sekil; if (s != null && s.kontur != null && s.kontur.Length >= 3) return Ayikla(s.kontur);
                return new[] { Vector2.zero, new Vector2(boyut.x, 0), new Vector2(boyut.x, boyut.y), new Vector2(0, boyut.y) };
            }
        }

        /// Ardışık (ve ilk-son) aynı noktaları ayıklar: sıfır uzunluklu kenar zemin kabartmasını ve maskeyi bozar (Cumba 14×14'te
        /// (7,17) iki kez üretiliyordu). Tekrar yoksa aynı dizi döner (ayırma yok).
        public static Vector2[] Ayikla(Vector2[] k)
        {
            if (k == null || k.Length < 2) return k;
            bool tekrar = false;
            for (int i = 0; i < k.Length && !tekrar; i++) if ((k[i] - k[(i + 1) % k.Length]).sqrMagnitude < 1e-6f) tekrar = true;
            if (!tekrar) return k;
            var l = new List<Vector2>(k.Length);
            foreach (var v in k) if (l.Count == 0 || (l[l.Count - 1] - v).sqrMagnitude >= 1e-6f) l.Add(v);
            while (l.Count > 1 && (l[0] - l[l.Count - 1]).sqrMagnitude < 1e-6f) l.RemoveAt(l.Count - 1);
            return l.ToArray();
        }

        bool[,] maske;
        /// (x, y) hücresi odanın zemini mi (y = 0 en ön sıra): hücrenin dört köşesi ve merkezi konturun içinde, yapı yok.
        public bool Hucre(int x, int y)
        {
            if (x < 0 || y < 0 || x >= boyut.x || y >= boyut.y) return false;
            if (maske == null) MaskeKur();
            return maske[x, y];
        }

        void MaskeKur()
        {
            maske = new bool[boyut.x, boyut.y];
            var k = Kontur;
            for (int i = 0; i < boyut.x; i++)
                for (int j = 0; j < boyut.y; j++)
                    maske[i, j] = Icinde(k, new Vector2(i + 0.5f, j + 0.5f)) && Icinde(k, new Vector2(i, j)) && Icinde(k, new Vector2(i + 1, j))
                                  && Icinde(k, new Vector2(i, j + 1)) && Icinde(k, new Vector2(i + 1, j + 1));
            var s = Sekil;
            if (s?.yapilar != null)
                foreach (var y in s.yapilar)
                {
                    var iz = y.yon % 2 == 0 ? y.iz : new Vector2Int(y.iz.y, y.iz.x);
                    for (int i = y.hucre.x; i < y.hucre.x + iz.x; i++)
                        for (int j = y.hucre.y; j < y.hucre.y + iz.y; j++)
                            if (i >= 0 && j >= 0 && i < boyut.x && j < boyut.y) maske[i, j] = false;
                }
        }

        /// Nokta çokgenin içinde ya da kenarında mı (kenar payı 1e-3 hücre).
        public static bool Icinde(Vector2[] p, Vector2 q)
        {
            bool ic = false;
            for (int i = 0, j = p.Length - 1; i < p.Length; j = i++)
            {
                Vector2 a = p[j], b = p[i];
                // kenarda mı
                var ab = b - a; float l2 = ab.sqrMagnitude;
                if (l2 > 0f) { float t = Mathf.Clamp01(Vector2.Dot(q - a, ab) / l2); if ((a + ab * t - q).sqrMagnitude < 1e-6f) return true; }
                if ((b.y > q.y) != (a.y > q.y) && q.x < (a.x - b.x) * (q.y - b.y) / (a.y - b.y) + b.x) ic = !ic;
            }
            return ic;
        }

        /// Seçili şeklin sınır kutusu (hücre).
        public Rect SekilSiniri
        {
            get
            {
                var k = Kontur; Vector2 mn = k[0], mx = k[0];
                foreach (var v in k) { mn = Vector2.Min(mn, v); mx = Vector2.Max(mx, v); }
                return Rect.MinMaxRect(mn.x, mn.y, mx.x, mx.y);
            }
        }

        void OnValidate() => maske = null;
        public void MaskeSifirla() => maske = null;
        public int ToplamFiyat { get { int t = 0; if (esyalar != null) foreach (var e in esyalar) if (e != null) t += e.fiyat; return t; } }
        public int EsyaSayi { get { int n = 0; if (esyalar != null) foreach (var e in esyalar) if (e != null) n++; return n; } }
    }
}
