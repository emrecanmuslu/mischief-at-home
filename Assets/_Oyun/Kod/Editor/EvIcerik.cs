using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// Meta ev içeriği (Entegrasyon Aşama 5, 2026-12-19; Tasarim/Meta_Ev_Plani.md). Menü: Yaramaz/Ev/İçeriği kur.
    /// 1) Meta Ev FBX'leri (Araclar/Blender/meta_ev doğa + Dekor_Lambader) Modeller/MetaEv'e kopyalanır, sade içe aktarılır.
    /// 2) Doğa ve dekor modellerinden Resources/Ev/Modeller/*.prefab (keçe ortak malzeme + FBX rengi, ModelRengi) üretilir;
    ///    yalnız Evim açılınca yüklenir.
    /// 3) Odalar (Mutfak → Salon → Çocuk odası → Koridor → Banyo → Yatak odası; ~20 seviyede bir), her birinin Tip A/B/C/D
    ///    şekli (Aşama 4 §2b asıl tasarımlar: L, cumba, köşe kesik, ada, kiler nişi, galeri+bar, merdiven, sekizgen, kemer,
    ///    spa platformu, cam duşakabin, çamaşır nişi) ve eşyaları (seviyelerdeki prefablar + meta_ev_dekor).
    /// 4) Katalog küçük resimleri (Resources/Ev/Resimler) ve EvListesi özeti. Yeniden çalıştırmak günceller (kimlik korunur).
    public static class EvIcerik
    {
        const string Kok = "Assets/_Oyun/Resources/Ev", Pre = "Assets/_Oyun/Prefablar/", ModelKok = "Assets/_Oyun/Prefablar/Ev", // Addressables (Ev_Modeller); Resources dışında
            MetaFbx = "Assets/_Oyun/Modeller/MetaEv", DekorFbx = "Assets/_Oyun/Modeller/OdaSekil", Kaynak = "Araclar/Blender/meta_ev";
        public const float Hucre = 0.25f;

        /// Eşya tanımı. yol: "Mobilya/X" / "Esya/X" (Prefablar) ya da "@Dekor_X" (Resources/Ev/Modeller).
        struct T
        {
            public string k, tr, yol; public int f; public EvYuzey y; public EvKategori kat; public bool capa, ust, isik; public float isikY, olcek; public Vector3 donus;
            public T(string k, string tr, string yol, int f, EvYuzey y, EvKategori kat, bool capa = false, bool ust = false, bool isik = false, float isikY = 1f, float donusY = 0f, float olcek = 0f)
            { this.k = k; this.tr = tr; this.yol = yol; this.f = f; this.y = y; this.kat = kat; this.capa = capa; this.ust = ust; this.isik = isik; this.isikY = isikY; donus = new Vector3(0f, donusY, 0f); this.olcek = olcek; }
        }
        const EvKategori M = EvKategori.Mobilya, S = EvKategori.Sus, D = EvKategori.Duvar, Z = EvKategori.Zemin;
        const EvYuzey ZY = EvYuzey.Zemin, DY = EvYuzey.Duvar, UY = EvYuzey.Ust;

        static readonly T[] Mutfak =
        {
            new("ocak", "Ocak", "Mobilya/MtfOcak", 8, ZY, M, capa: true, ust: true),
            new("buzdolabi", "Buzdolabı", "Mobilya/MtfBuzdolabi", 8, ZY, M),
            new("tezgah", "Çekmeceli tezgâh", "Mobilya/MtfTezgahCekmeceli", 6, ZY, M, ust: true),
            new("masa", "Mutfak masası", "Mobilya/Masa", 6, ZY, M, ust: true),
            new("sandalye", "Sandalye", "Mobilya/Sandalye", 4, ZY, M),
            new("raf", "Duvar rafı", "Mobilya/MtfDuvarRafi", 4, DY, D, ust: true),
            new("saat", "Duvar saati", "Esya/Sv8DuvarSaati", 3, DY, D),
            new("tabure", "Tabure", "Esya/MtfTabure", 2, ZY, M),
            new("ekmek", "Ekmek kutusu", "Esya/MtfEkmekKutusu", 2, UY, S),
            new("tencere", "Tencere", "Esya/MtfTencere", 2, UY, S),
            new("kavanoz", "Kurabiye kavanozu", "Esya/MtfKavanoz", 2, UY, S),
            new("baharatlik", "Baharatlık", "@Dekor_MutfakBaharatlik", 2, UY, S, donusY: 180f), // model önü +Z: standart -Z için çevrilir
            new("papatya", "Papatya demeti", "Esya/PapatyaDemeti", 2, UY, S),
            new("kilim", "Mutfak kilimi", "Esya/KucukHali", 4, ZY, Z), // 2026-12-26: Zemin sekmesi (öbür odaların halılarıyla aynı fiyat)
        };
        static readonly T[] Salon =
        {
            new("kanepe", "Kanepe", "Mobilya/Kanepe", 8, ZY, M, capa: true),
            new("koltuk", "Koltuk", "Mobilya/Koltuk", 6, ZY, M),
            new("tvunitesi", "TV ünitesi", "@Dekor_TvUnitesi", 4, ZY, M, ust: true, olcek: 1.1f), // 2026-12-26: TV ya da saksı üstüne konur (ölçülen üst yüzey; 1,1 ölçek: iz 4×2, çift hücre derinliği saksıyı ızgarada ortalar)
            new("televizyon", "Televizyon", "@Dekor_Televizyon", 6, ZY | UY, M, isik: true, isikY: 0.35f), // ünitesiz tüp TV (Mobilya/Televizyon'un TV parçası)
            new("kitaplik", "Kitaplık", "Mobilya/Kitaplik", 6, ZY, M, ust: true), // salonda kaktüs/vazo/çay takımına ikinci yüzey
            new("kucukdolap", "Küçük dolap", "Mobilya/KucukDolap", 4, ZY, M, ust: true),
            new("hali", "Oval halı", "Mobilya/OvalHali", 4, ZY, Z),
            new("lamba", "Ayaklı lamba", "Mobilya/Lamba", 4, ZY, M, isik: true, isikY: 1.5f),
            new("tablo", "Tablo", "Mobilya/Tablo", 3, DY, D),
            new("kucuktablo", "Küçük tablo", "Mobilya/KucukTablo", 2, DY, D),
            new("saksi", "Saksı", "Mobilya/Sv8Saksi", 2, ZY | UY, S),
            new("kaktus", "Kaktüs", "Mobilya/Kaktus", 2, UY, S),
            new("vazo", "Vazo", "Esya/Vazo", 2, UY, S),
            new("caytakimi", "Çay takımı", "@Dekor_CayTakimi", 3, UY, S),
        };
        static readonly T[] Cocuk =
        {
            new("yatak", "Yatak", "Mobilya/Yatak", 8, ZY, M, capa: true),
            new("kitaplikmini", "Küçük kitaplık", "@Dekor_KitaplikMini", 6, ZY, M, ust: true, donusY: 180f), // model önü +Z
            new("oyuncaksandigi", "Oyuncak sandığı", "@Dekor_OyuncakSandigi", 6, ZY, M, ust: true, donusY: 180f), // model önü +Z
            new("komodin", "Komodin", "Mobilya/KucukDolap", 4, ZY, M, ust: true),
            new("lambader", "Lambader", "@Dekor_Lambader", 5, ZY, M, isik: true, isikY: 1.4f),
            new("puf", "Puf", "@Dekor_Puf", 4, ZY, M),
            new("yuvarlakhali", "Yuvarlak halı", "@Dekor_YuvarlakHali", 4, ZY, Z),
            new("monstera", "Monstera saksısı", "@Dekor_SaksiMonstera", 4, ZY, S),
            new("oyuncaktren", "Oyuncak tren", "@Dekor_OyuncakTren", 3, ZY | UY, S),
            new("gecelambasi", "Yıldız gece lambası", "@Dekor_GeceLambasiYildiz", 2, UY, S, isik: true, isikY: 0.15f),
            new("kaktus", "Küçük kaktüs", "@Dekor_SaksiKaktus", 2, UY, S),
            new("duvarrafi", "Duvar rafı", "@Dekor_DuvarRafi", 4, DY, D, ust: true, donusY: 180f),
            new("duvarsaati", "Duvar saati", "@Dekor_DuvarSaati", 3, DY, D, donusY: 180f),
            new("bayrak", "Flama", "@Dekor_DuvarBayrak", 2, DY, D, donusY: 180f),
        };
        static readonly T[] Koridor =
        {
            new("konsol", "Konsol", "Mobilya/KrdKonsol", 8, ZY, M, capa: true, ust: true),
            new("ayakkabilik", "Ayakkabılık", "Mobilya/KrdAyakkabilik", 6, ZY, M, ust: true),
            new("portmanto", "Portmanto", "Mobilya/KrdPortmanto", 6, DY, D), // ayaksız duvar askısı: yalnız duvara (boyutu duvar yüksekliğiyle)
            new("buyuksaksi", "Büyük saksı", "@Dekor_SaksiMonstera", 4, ZY, S, olcek: 1.5f), // B4_BuyukSaksi bir bölümün dağınık bahçe saksıları (yerde toprak topakları): ev bitkisi değil
            new("lamba", "Ayaklı lamba", "Mobilya/Lamba", 4, ZY, M, isik: true, isikY: 1.5f),
            new("hali", "Kilim", "Esya/KucukHali", 4, ZY, Z),
            new("tablo", "Tablo", "Mobilya/Tablo", 3, DY, D),
            new("kucuktablo", "Küçük tablo", "Mobilya/KucukTablo", 2, DY, D),
            new("anahtarlik", "Anahtar askısı", "Mobilya/B3_AnahtarAskisi", 2, DY, D),
            new("masalambasi", "Masa lambası", "Mobilya/MasaLambasi", 2, UY, S, isik: true, isikY: 0.4f),
            new("vazo", "Vazo", "Esya/Vazo", 2, UY, S),
            new("canta", "Sırt çantası", "Esya/KrdSirtCantasi", 2, ZY | UY, S),
        };
        static readonly T[] Banyo =
        {
            new("kuvet", "Küvet", "Mobilya/Kuvet", 8, ZY, M, capa: true),
            new("lavabo", "Lavabo", "Mobilya/Lavabo", 6, ZY, M, ust: true),
            new("klozet", "Klozet", "Mobilya/Klozet", 6, ZY, M),
            new("camasirmakinesi", "Çamaşır makinesi", "Mobilya/YnCamasirMakinesi", 6, ZY, M, ust: true),
            new("aynadolabi", "Ayna dolabı", "Mobilya/AynaDolabi", 4, DY, D),
            new("raf", "Banyo rafı", "Mobilya/BanyoRafi", 4, DY, D, ust: true, donusY: -90f), // model boyu Z'de: duvara paralel olsun, dudak duvarda
            new("havluaskisi", "Havlu askısı", "Mobilya/HavluAskisi", 3, DY, D),
            new("sepet", "Çamaşır sepeti", "Mobilya/CamasirSepeti", 3, ZY, M),
            new("paspas", "Banyo paspası", "Esya/BanyoPaspasi", 2, ZY, Z),
            new("sabun", "Sabun", "Esya/Sabun", 2, UY, S),
            new("sampuan", "Şampuan", "Esya/B2_Sampuan", 2, UY, S),
            new("tuvaletkagidi", "Tuvalet kâğıdı", "Esya/TuvaletKagidi", 2, ZY | UY, S),
        };
        static readonly T[] Yatak =
        {
            new("yatak", "Çift kişilik yatak", "Mobilya/D2_CiftYatak", 8, ZY, M, capa: true, ust: true), // yastık yorganın üstüne konur
            new("gardirop", "Gardırop", "Mobilya/Gardirop", 8, ZY, M),
            new("sifonyer", "Şifonyer", "Mobilya/CekmeceliDolap", 6, ZY, M, ust: true),
            new("komodin", "Komodin", "Mobilya/KucukDolap", 4, ZY, M, ust: true),
            new("hali", "Oval halı", "Mobilya/OvalHali", 4, ZY, Z),
            new("lamba", "Ayaklı lamba", "Mobilya/Lamba", 4, ZY, M, isik: true, isikY: 1.5f),
            new("tablo", "Tablo", "Mobilya/Tablo", 3, DY, D),
            new("saat", "Duvar saati", "Esya/Sv8DuvarSaati", 3, DY, D),
            new("kucuktablo", "Küçük tablo", "Mobilya/KucukTablo", 2, DY, D),
            new("masalambasi", "Masa lambası", "Mobilya/MasaLambasi", 2, UY, S, isik: true, isikY: 0.4f),
            new("yastik", "Yastık", "Esya/YatakYastigi", 2, UY, S),
            new("vazo", "Vazo", "Esya/Vazo", 2, UY, S),
        };

        [MenuItem("Yaramaz/Ev/İçeriği kur (Meta Ev: modeller, odalar, şekiller, resimler)")]
        public static void Kur() => Kur(true);

        /// Modelleri (FBX → prefab) yeniden üretmeden oda/eşya verisini, şekilleri ve katalog resimlerini günceller (prefab dosyaları değişmez).
        [MenuItem("Yaramaz/Ev/Veriyi güncelle (modeller hariç: odalar, eşyalar, yüzeyler, resimler)")]
        public static void VeriGuncelle() => Kur(false);

        static void Kur(bool modeller)
        {
            if (modeller) ModelleriHazirla();
            TvParcalari(modeller);
            Directory.CreateDirectory(Kok + "/Odalar"); Directory.CreateDirectory(Kok + "/Esyalar"); Directory.CreateDirectory(Kok + "/Resimler");
            var odalar = new List<EvOdasi>
            {
                Oda("Mutfak", "ev.oda.mutfak", "Mutfak", 1, Mutfak, new Color(0.93f, 0.86f, 0.74f), new Color(0.78f, 0.60f, 0.44f), 16, 12, new Color(0.72f, 0.34f, 0.25f), SekillerMutfak),
                Oda("Salon", "ev.oda.salon", "Salon", 20, Salon, new Color(0.80f, 0.86f, 0.80f), new Color(0.72f, 0.55f, 0.40f), 18, 14, new Color(0.55f, 0.36f, 0.30f), SekillerGenel),
                Oda("CocukOdasi", "ev.oda.cocuk", "Çocuk odası", 40, Cocuk, new Color(0.82f, 0.80f, 0.90f), new Color(0.74f, 0.62f, 0.50f), 14, 14, new Color(0.45f, 0.50f, 0.62f), SekillerGenel),
                Oda("Koridor", "ev.oda.koridor", "Koridor", 60, Koridor, new Color(0.92f, 0.88f, 0.78f), new Color(0.66f, 0.50f, 0.38f), 20, 9, new Color(0.62f, 0.38f, 0.28f), SekillerKoridor),
                Oda("Banyo", "ev.oda.banyo", "Banyo", 80, Banyo, new Color(0.80f, 0.90f, 0.92f), new Color(0.85f, 0.85f, 0.82f), 12, 11, new Color(0.62f, 0.32f, 0.28f), SekillerBanyo),
                Oda("YatakOdasi", "ev.oda.yatak", "Yatak odası", 100, Yatak, new Color(0.92f, 0.84f, 0.82f), new Color(0.70f, 0.52f, 0.40f), 18, 13, new Color(0.50f, 0.40f, 0.34f), SekillerGenel),
            };
            // adada yan yana (ekranda soldan sağa, (1,1) doğrultusu), hafif zikzak; komşu odalar birbirine girmez
            Vector2 merkez = Vector2.zero; float oncekiR = 0f;
            for (int i = 0; i < odalar.Count; i++)
            {
                var o = odalar[i]; float r = 0.5f * Mathf.Sqrt(o.boyut.x * o.boyut.x + o.boyut.y * o.boyut.y) * Hucre;
                if (i > 0) { float d = ((oncekiR + r) * 1.08f + 1.4f) / (Hucre * Mathf.Sqrt(2f)); merkez += new Vector2(d, d); }
                var zik = (i % 2 == 1) ? new Vector2(2f, -2f) : Vector2.zero;
                var k = merkez + zik - (Vector2)o.boyut * 0.5f;
                o.konum = new Vector2Int(Mathf.RoundToInt(k.x), Mathf.RoundToInt(k.y)); EditorUtility.SetDirty(o);
                oncekiR = r;
            }
            var l = AssetDatabase.LoadAssetAtPath<EvListesi>(Kok + "/EvListesi.asset");
            if (l == null) { l = ScriptableObject.CreateInstance<EvListesi>(); AssetDatabase.CreateAsset(l, Kok + "/EvListesi.asset"); }
            l.odalar = odalar.ConvertAll(o => o.name).ToArray();
            l.ozet = odalar.ConvertAll(o => new EvListesi.Ozet
            {
                ad = o.name, adAnahtar = o.adAnahtar, adTr = o.adTr, acilis = o.acilisSeviye,
                esya = System.Array.ConvertAll(o.esyalar, e => e.kimlik), fiyat = System.Array.ConvertAll(o.esyalar, e => e.fiyat), capa = System.Array.ConvertAll(o.esyalar, e => e.capa),
            }).ToArray();
            EditorUtility.SetDirty(l);
            ArayuzKur();
            MetinleriYaz(odalar);
            AssetDatabase.SaveAssets();
            Resimler(odalar);
            AssetDatabase.SaveAssets();
            Debug.Log("[Ev] içerik kuruldu: " + odalar.Count + " oda, " + odalar.ConvertAll(o => o.esyalar.Length).Sum() + " eşya");
        }

        static int Sum(this List<int> l) { int t = 0; foreach (var x in l) t += x; return t; }

        // ================= şekiller (hücre; saat yönünün tersi; y = içeri) =================
        delegate EvSekil[] SekilUret(int w, int d, EvOdasi o);

        static Vector2[] V(params float[] p) { var v = new Vector2[p.Length / 2]; for (int i = 0; i < v.Length; i++) v[i] = new Vector2(p[i * 2], p[i * 2 + 1]); return v; }
        static Vector2[] Dikdortgen(int w, int d) => V(0, 0, w, 0, w, d, 0, d);
        static Vector2[] LSekli(int w, int d) { int a = Mathf.RoundToInt(w * 0.38f), b = Mathf.RoundToInt(d * 0.38f); return V(0, 0, w - a, 0, w - a, b, w, b, w, d, 0, d); }
        // dar odada (14) cumbanın iki üst köşesi çakışır: ardışık aynı nokta ayıklanır (yoksa zemin kabartması bozulur)
        static Vector2[] Cumba(int w, int d) { float bw = Mathf.Max(6, Mathf.RoundToInt(w * 0.46f)), cx = w * 0.5f, x1 = cx + bw * 0.5f, x0 = cx - bw * 0.5f; return EvOdasi.Ayikla(V(0, 0, w, 0, w, d, x1, d, x1 - 3, d + 3, x0 + 3, d + 3, x0, d, 0, d)); }
        static Vector2[] KoseKesik(int w, int d, int k = 5) => V(0, 0, w, 0, w, d - k, w - k, d, 0, d);
        static Vector2[] Sekizgen(int w, int d, int k = 2) => V(k, 0, w - k, 0, w, k, w, d - k, w - k, d, k, d, 0, d - k, 0, k);

        static EvSekil Sk(string anahtar, string tr, int fiyat, Vector2[] k, params EvYapi[] y) => new() { adAnahtar = "ev.sekil." + anahtar, adTr = tr, fiyat = fiyat, kontur = k, yapilar = y };
        static EvYapi Y(string tur, int x, int y, int ix, int iy, int yon = 0, GameObject model = null) => new() { tur = tur, hucre = new Vector2Int(x, y), iz = new Vector2Int(ix, iy), yon = yon, model = model };
        static EvYapi YModel(string yol, int x, int y, int yon = 0)
        {
            var pre = AssetDatabase.LoadAssetAtPath<GameObject>(Pre + yol + ".prefab"); var b = Sinir(pre, 1f);
            return Y("model", x, y, Mathf.Max(1, Mathf.CeilToInt(b.size.x / Hucre - 0.1f)), Mathf.Max(1, Mathf.CeilToInt(b.size.z / Hucre - 0.1f)), yon, pre);
        }

        static EvSekil[] SekillerGenel(int w, int d, EvOdasi o) => new[]
        {
            Sk("klasik", "Klasik", 0, Dikdortgen(w, d)),
            Sk("l", "L tipi", 10, LSekli(w, d)),
            Sk("cumba", "Cumbalı", 15, Cumba(w, d)),
            Sk("kesik", "Köşesi kesik", 20, KoseKesik(w, d)),
        };
        static EvSekil[] SekillerMutfak(int w, int d, EvOdasi o) => new[]
        {
            Sk("klasik", "Klasik", 0, Dikdortgen(w, d)),
            Sk("ada", "Ada tezgâhlı", 10, Dikdortgen(w, d), YModel("Mobilya/MtfTezgahCekmeceli", w / 2 - 3, d / 2 - 1), YModel("Esya/MtfTabure", w / 2 - 3, d / 2 - 4), YModel("Esya/MtfTabure", w / 2 + 1, d / 2 - 4)), // tabureler tezgâh ortasına göre simetrik
            Sk("kiler", "Kiler nişli", 15, V(0, 0, w, 0, w, d + 3, w - 5, d + 3, w - 5, d, 0, d)),
            Sk("galeri", "Uzun galeri + bar", 20, Dikdortgen(w + 4, d - 2), YModel("Mobilya/MtfTezgahCekmeceli", w - 2, 2, 1), YModel("Esya/MtfTabure", w - 5, 2), YModel("Esya/MtfTabure", w - 5, 5)),
        };
        static EvSekil[] SekillerKoridor(int w, int d, EvOdasi o) => new[]
        {
            Sk("darUzun", "Dar uzun", 0, Dikdortgen(w, d)),
            Sk("merdiven", "Merdiven sahanlıklı", 10, Dikdortgen(w, d), Y("merdiven", 0, d - 6, 4, 6)),
            Sk("sekizgen", "Sekizgen", 15, Sekizgen(w, d)),
            Sk("kemer", "Ahşap kemerli", 20, Dikdortgen(w, d), Y("kemer", w / 2 - 2, d, 5, 0)),
        };
        static EvSekil[] SekillerBanyo(int w, int d, EvOdasi o) => new[]
        {
            Sk("klasik", "Klasik", 0, Dikdortgen(w, d)),
            Sk("spa", "Spa platformlu", 10, Dikdortgen(w, d), Y("platform", w - 6, d - 5, 6, 5)),
            Sk("dus", "Cam duşakabinli", 15, Dikdortgen(w, d), Y("dus", 0, d - 4, 4, 4)),
            Sk("nis", "Çamaşır nişli", 20, V(0, 0, w, 0, w, d, 5, d, 5, d + 3, 0, d + 3)),
        };

        static EvOdasi Oda(string ad, string anahtar, string tr, int acilis, T[] liste, Color duvar, Color zemin, int w, int d, Color cati, SekilUret sekil)
        {
            string yol = Kok + "/Odalar/" + ad + ".asset";
            var o = AssetDatabase.LoadAssetAtPath<EvOdasi>(yol);
            if (o == null) { o = ScriptableObject.CreateInstance<EvOdasi>(); AssetDatabase.CreateAsset(o, yol); }
            o.adAnahtar = anahtar; o.adTr = tr; o.acilisSeviye = acilis; o.duvar = duvar; o.zemin = zemin; o.duvarYukseklik = 10; o.sekil = ""; o.cati = cati;
            o.sekiller = sekil(w, d, o);
            // ızgara sınırı: bütün şekilleri kapsar
            float mx = 0f, my = 0f;
            foreach (var s in o.sekiller) foreach (var v in s.kontur) { mx = Mathf.Max(mx, v.x); my = Mathf.Max(my, v.y); }
            o.boyut = new Vector2Int(Mathf.CeilToInt(mx), Mathf.CeilToInt(my));
            o.MaskeSifirla();
            var es = new List<EvEsyasi>();
            foreach (var t in liste)
            {
                var pre = t.yol.StartsWith("@") ? AssetDatabase.LoadAssetAtPath<GameObject>(ModelKok + "/" + t.yol.Substring(1) + ".prefab") : AssetDatabase.LoadAssetAtPath<GameObject>(Pre + t.yol + ".prefab");
                if (pre == null) { Debug.LogWarning("[Ev] model yok: " + t.yol); continue; }
                string ey = Kok + "/Esyalar/" + ad + "_" + t.k + ".asset";
                var e = AssetDatabase.LoadAssetAtPath<EvEsyasi>(ey);
                if (e == null) { e = ScriptableObject.CreateInstance<EvEsyasi>(); AssetDatabase.CreateAsset(e, ey); }
                e.kimlik = ad.ToLowerInvariant() + "." + t.k; e.adAnahtar = "ev.esya." + e.kimlik; // oda başına (aynı kısa ad farklı odada farklı eşya)
                e.adTr = t.tr; e.fiyat = t.f; e.yuzey = t.y; e.kategori = t.kat;
                e.capa = t.capa; e.ustuneKonur = t.ust; e.isik = t.isik; e.isikYukseklik = t.isikY; e.model = pre; e.donus = t.donus; if (t.olcek > 0f) e.olcek = t.olcek; else if (e.olcek <= 0f) e.olcek = 1f;
                var b = Sinir(pre, e.olcek, e.donus);
                bool duvarda = (t.y & EvYuzey.Duvar) != 0 && (t.y & EvYuzey.Zemin) == 0;
                e.iz = duvarda ? new Vector2Int(Mathf.Max(1, Mathf.CeilToInt(b.size.x / Hucre - 0.1f)), Mathf.Max(1, Mathf.CeilToInt(b.size.y / Hucre - 0.1f)))
                               : new Vector2Int(Mathf.Max(1, Mathf.CeilToInt(b.size.x / Hucre - 0.1f)), Mathf.Max(1, Mathf.CeilToInt(b.size.z / Hucre - 0.1f)));
                // üst yüzey: modelin gerçek yüzeyi (yatakta yorgan, rafta tahta, lavaboda tezgâh kenarı); ölçülemezse sınır kutusunun tepesi
                if (t.ust && UstYuzey(pre, e.olcek, e.donus, out float uy, out Rect ua)) { e.ustYukseklik = uy; e.ustAlan = ua; }
                else { e.ustYukseklik = b.size.y; e.ustAlan = default; }
                EditorUtility.SetDirty(e); es.Add(e);
            }
            o.esyalar = es.ToArray(); EditorUtility.SetDirty(o);
            return o;
        }

        /// Modelin (yalnız görünen parçalar) yerel sınırları; taban y=0 kabul edilir.
        public static Bounds Sinir(GameObject pre, float olcek, Vector3 donus = default)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(pre);
            g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.Euler(donus)); g.transform.localScale *= olcek;
            Yuva.IsaretleriGizle(g); // bulmaca hedef halkası boyuta girmez (Evim kopyasında da gizli: EvOda.GorselKopya)
            var b = new Bounds(Vector3.zero, Vector3.zero); bool ilk = true;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (!r.enabled || r is ParticleSystemRenderer) continue; if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            Object.DestroyImmediate(g);
            return b;
        }

        /// Üstüne konabilen eşyanın gerçek üst yüzeyi (2026-12-26): bağlantısız geçici kopyanın görünen ağlarına çarpıştırıcı eklenir,
        /// yukarıdan 2 cm aralıklı ışınlarla taranır. Yukarı bakan isabetlerin en geniş alanlı yükseklik katmanı yüzeydir; o katmandaki
        /// en büyük dikdörtgen kullanılabilir alan (yerleşik kavanoz/kitap/yastık ve başlık hariç kalır). Değerler eşyanın kendi ekseninde,
        /// taban-orta noktasına göre (EvOda.GorselKopya ile aynı pivot).
        public static bool UstYuzey(GameObject pre, float olcek, Vector3 donus, out float yuk, out Rect alan)
        {
            yuk = 0f; alan = default;
            if (pre == null) return false;
            var yer = new Vector3(3000f, 0f, 3000f);
            var g = Object.Instantiate(pre);
            try
            {
                g.transform.SetPositionAndRotation(yer, Quaternion.Euler(donus)); g.transform.localScale = pre.transform.localScale * (olcek > 0f ? olcek : 1f);
                Yuva.IsaretleriGizle(g);
                foreach (var c in g.GetComponentsInChildren<Collider>(true)) c.enabled = false;
                foreach (var ps in g.GetComponentsInChildren<ParticleSystem>(true)) ps.gameObject.SetActive(false);
                var b = new Bounds(yer, Vector3.zero); bool ilk = true;
                foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (!r.enabled || r is ParticleSystemRenderer) continue; if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
                if (ilk) return false;
                var piv = new Vector3(b.center.x, b.min.y, b.center.z);
                var bizim = new HashSet<Collider>();
                foreach (var mf in g.GetComponentsInChildren<MeshFilter>())
                {
                    var r = mf.GetComponent<Renderer>(); if (mf.sharedMesh == null || r == null || !r.enabled) continue;
                    var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; bizim.Add(mc);
                }
                Physics.SyncTransforms();
                const float A = 0.02f;
                int nx = Mathf.Max(1, Mathf.CeilToInt(b.size.x / A)), nz = Mathf.Max(1, Mathf.CeilToInt(b.size.z / A));
                var h = new float[nx, nz]; var var_ = new bool[nx, nz]; var liste = new List<float>();
                for (int i = 0; i < nx; i++)
                    for (int j = 0; j < nz; j++)
                    {
                        var o = new Vector3(b.min.x + (i + 0.5f) * A, b.max.y + 0.5f, b.min.z + (j + 0.5f) * A);
                        float enD = float.MaxValue; RaycastHit en = default; bool oldu = false;
                        foreach (var hit in Physics.RaycastAll(o, Vector3.down, b.size.y + 1f, ~0, QueryTriggerInteraction.Ignore))
                            if (bizim.Contains(hit.collider) && hit.distance < enD) { enD = hit.distance; en = hit; oldu = true; }
                        if (!oldu) continue;
                        // katman yalnız yukarı bakan isabetlerden seçilir; alan için eğik kenar (ocak gözü halkası) da yüksekliğiyle sayılır
                        h[i, j] = en.point.y - piv.y; var_[i, j] = true; if (en.normal.y >= 0.9f) liste.Add(h[i, j]);
                    }
                if (liste.Count == 0) return false;
                // en kalabalık yükseklik katmanı (±2,5 cm: ocak gözü/tabla, yorgan kıvrımı tek yüzey sayılır)
                liste.Sort(); float L = liste[0]; int enSay = 0;
                for (int a = 0, z = 0; a < liste.Count; a++)
                {
                    while (liste[a] - liste[z] > 0.05f) z++;
                    if (a - z + 1 > enSay) { enSay = a - z + 1; L = (liste[a] + liste[z]) * 0.5f; }
                }
                // o katmandaki en büyük dikdörtgen; tabla alanının %35'inden küçükse (ocak gözleri, lavabo kenarı) katman ±6 cm genişletilir
                EnBuyuk(h, var_, nx, nz, L, 0.03f, out int bi, out int bj, out int bw, out int bd, out int enAlan);
                if (enAlan * A * A < 0.35f * b.size.x * b.size.z)
                {
                    EnBuyuk(h, var_, nx, nz, L, 0.06f, out int bi2, out int bj2, out int bw2, out int bd2, out int enAlan2);
                    if (enAlan2 > enAlan) { bi = bi2; bj = bj2; bw = bw2; bd = bd2; enAlan = enAlan2; }
                }
                if (enAlan * A * A < 0.01f) return false; // 10×10 cm'den küçük: yüzey sayılmaz
                alan = new Rect(b.min.x + bi * A - piv.x, b.min.z + bj * A - piv.z, bw * A, bd * A);
                float mx = L; for (int i = bi; i < bi + bw; i++) for (int j = bj; j < bj + bd; j++) mx = Mathf.Max(mx, h[i, j]);
                yuk = mx;
                return true;
            }
            finally { Object.DestroyImmediate(g); }
        }

        /// Izgarada |h − L| ≤ tol olan hücrelerin en büyük dikdörtgeni (sütun yükseklikleri yöntemi). i: x, j: z.
        static void EnBuyuk(float[,] h, bool[,] var_, int nx, int nz, float L, float tol, out int bi, out int bj, out int bw, out int bd, out int enAlan)
        {
            bi = bj = bw = bd = enAlan = 0;
            var yuks = new int[nz]; var yigin = new Stack<int>();
            for (int i = 0; i < nx; i++)
            {
                for (int j = 0; j < nz; j++) yuks[j] = var_[i, j] && Mathf.Abs(h[i, j] - L) <= tol ? yuks[j] + 1 : 0;
                yigin.Clear();
                for (int j = 0; j <= nz; j++)
                {
                    int cur = j < nz ? yuks[j] : 0;
                    while (yigin.Count > 0 && yuks[yigin.Peek()] > cur)
                    {
                        int yk = yuks[yigin.Pop()]; int sol = yigin.Count > 0 ? yigin.Peek() + 1 : 0; int gen = j - sol;
                        if (yk * gen > enAlan) { enAlan = yk * gen; bi = i - yk + 1; bw = yk; bj = sol; bd = gen; }
                    }
                    if (j < nz) yigin.Push(j);
                }
            }
        }

        // ================= modeller =================
        static readonly string[] DogaAdlari = { "Ev_Agac_Yuvarlak", "Ev_Agac_Cam", "Ev_Cali_Cicekli", "Ev_Tas_Patika", "Ev_Tas_Kaya", "Ev_Bulut", "Ev_Kilitli_Cati", "Ev_Asma_Kilit" };
        static readonly string[] DekorAdlari = { "Dekor_CayTakimi", "Dekor_DuvarBayrak", "Dekor_DuvarRafi", "Dekor_DuvarSaati", "Dekor_GeceLambasiYildiz", "Dekor_KitaplikMini", "Dekor_MutfakBaharatlik", "Dekor_OyuncakSandigi", "Dekor_OyuncakTren", "Dekor_Puf", "Dekor_SaksiKaktus", "Dekor_SaksiMonstera", "Dekor_YuvarlakHali", "Dekor_Lambader" };

        static void ModelleriHazirla()
        {
            Directory.CreateDirectory(MetaFbx); Directory.CreateDirectory(ModelKok);
            bool kopya = false;
            foreach (var ad in DogaAdlari) kopya |= Kopyala(Kaynak + "/" + ad + ".fbx", MetaFbx + "/" + ad + ".fbx");
            if (!File.Exists(DekorFbx + "/Dekor_Lambader.fbx")) kopya |= Kopyala(Kaynak + "_dekor/Dekor_Lambader.fbx", MetaFbx + "/Dekor_Lambader.fbx");
            if (kopya) AssetDatabase.Refresh();
            foreach (var ad in DogaAdlari) Sade(MetaFbx + "/" + ad + ".fbx");
            foreach (var ad in DekorAdlari) Sade(FbxYolu(ad));
            foreach (var ad in DogaAdlari) PrefabYap(MetaFbx + "/" + ad + ".fbx", ad, false);
            foreach (var ad in DekorAdlari) PrefabYap(FbxYolu(ad), ad, true);
        }

        /// Salon TV ünitesi ve üstüne konan televizyon (kullanıcı kararı 2026-12-26): bölümlerdeki Mobilya/Televizyon tek parçadır
        /// (konsol + TV); Evim'de ayrı eşya olsunlar diye iki görüntü prefabına bölünür (oyun bileşenleri ve çarpıştırıcılar
        /// sökülür, ortak prefab değişmez). Taban y=0, ayak izi ortada; prefab yoksa (ya da modeller yeniden kurulurken) üretilir.
        static void TvParcalari(bool zorla)
        {
            string unite = ModelKok + "/Dekor_TvUnitesi.prefab", tv = ModelKok + "/Dekor_Televizyon.prefab";
            if (!zorla && File.Exists(unite) && File.Exists(tv)) return;
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>(Pre + "Mobilya/Televizyon.prefab");
            if (kaynak == null) { Debug.LogWarning("[Ev] Mobilya/Televizyon yok"); return; }
            Directory.CreateDirectory(ModelKok);
            for (int k = 0; k < 2; k++)
            {
                var g = Object.Instantiate(kaynak); g.name = k == 0 ? "Dekor_TvUnitesi" : "Dekor_Televizyon";
                var tvT = g.transform.Find("Tv");
                GameObject kok = g;
                if (k == 0) { if (tvT != null) Object.DestroyImmediate(tvT.gameObject); }
                else
                {
                    if (tvT == null) { Object.DestroyImmediate(g); continue; }
                    kok = new GameObject("Dekor_Televizyon"); tvT.SetParent(kok.transform, false); tvT.localPosition = Vector3.zero; tvT.localRotation = Quaternion.identity;
                    Object.DestroyImmediate(g);
                }
                var sil = new List<Component>();
                foreach (var c in kok.GetComponentsInChildren<Component>(true))
                    if (!(c is Transform || c is MeshFilter || c is Renderer || c is Kutu3B || c is ModelRengi)) sil.Add(c);
                foreach (var c in sil) if (c is MonoBehaviour) Object.DestroyImmediate(c);
                foreach (var c in sil) if (c != null) Object.DestroyImmediate(c);
                // boş kalan çarpıştırıcı tutucuları (YanSol, Taban…) silinir
                var bos = new List<GameObject>();
                foreach (Transform c in kok.transform) if (c.GetComponentsInChildren<Renderer>(true).Length == 0) bos.Add(c.gameObject);
                foreach (var b in bos) Object.DestroyImmediate(b);
                // taban y=0, ayak izi ortada
                var sb = new Bounds(); bool ilk = true;
                foreach (var r in kok.GetComponentsInChildren<Renderer>()) { if (ilk) { sb = r.bounds; ilk = false; } else sb.Encapsulate(r.bounds); }
                if (!ilk) { var kay = new Vector3(-sb.center.x, -sb.min.y, -sb.center.z); foreach (Transform c in kok.transform) c.localPosition += kay; }
                PrefabUtility.SaveAsPrefabAsset(kok, k == 0 ? unite : tv);
                Object.DestroyImmediate(kok);
            }
            AssetDatabase.SaveAssets();
        }

        static string FbxYolu(string ad) => File.Exists(DekorFbx + "/" + ad + ".fbx") ? DekorFbx + "/" + ad + ".fbx" : MetaFbx + "/" + ad + ".fbx";

        static bool Kopyala(string kaynak, string hedef)
        {
            if (!File.Exists(kaynak)) { Debug.LogWarning("[Ev] kaynak yok: " + kaynak); return false; }
            if (File.Exists(hedef) && new FileInfo(hedef).Length == new FileInfo(kaynak).Length) return false;
            File.Copy(kaynak, hedef, true); return true;
        }

        static void Sade(string yol)
        {
            if (AssetImporter.GetAtPath(yol) is not ModelImporter imp) return;
            if (!imp.importAnimation && imp.animationType == ModelImporterAnimationType.None && !imp.importCameras && !imp.importLights && imp.isReadable) return;
            imp.importAnimation = false; imp.animationType = ModelImporterAnimationType.None; imp.importCameras = false; imp.importLights = false;
            imp.importBlendShapes = false; imp.isReadable = true; // statik birleştirme için okunur ağ
            imp.SaveAndReimport();
        }

        /// FBX → keçe prefab: parça başına ortak malzeme (ahşap/plastik, cam saydam) + FBX rengi (ModelRengi); ayak izi ortada,
        /// taban y=0 (bulut hariç: ortası). eşya: true ise çarpışmasız eşya modeli.
        static void PrefabYap(string fbx, string ad, bool esya)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
            if (model == null) { Debug.LogWarning("[Ev] FBX yok: " + fbx); return; }
            var ay = ArayuzAyarlari.Ornek;
            var kok = new GameObject(ad);
            var kokTers = model.transform.worldToLocalMatrix;
            bool ilk = true; Bounds mb = default;
            foreach (var mf in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var m = kokTers * mf.transform.localToWorldMatrix; var bb = mf.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var k = m.MultiplyPoint3x4(bb.center + Vector3.Scale(bb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                    if (ilk) { mb = new Bounds(k, Vector3.zero); ilk = false; } else mb.Encapsulate(k);
                }
            }
            var kaydir = ilk ? Vector3.zero : new Vector3(-mb.center.x, ad == "Ev_Bulut" ? -mb.center.y : -mb.min.y, -mb.center.z);
            foreach (var mf in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var kaynak = mf.GetComponent<MeshRenderer>(); var km = kaynak != null ? kaynak.sharedMaterial : null;
                Color renk = km != null ? (km.HasProperty("_BaseColor") ? km.GetColor("_BaseColor") : km.color) : Color.white;
                string pad = mf.name; int nok = pad.IndexOf('.'); if (nok >= 0) pad = pad.Substring(0, nok);
                string kucuk = pad.ToLowerInvariant();
                bool saydam = kucuk.StartsWith("cam") && !kucuk.StartsWith("cami") || kucuk == "su";
                var g = new GameObject(pad); g.transform.SetParent(kok.transform, false);
                var m = kokTers * mf.transform.localToWorldMatrix;
                g.transform.localPosition = (Vector3)m.GetColumn(3) + kaydir; g.transform.localRotation = m.rotation; g.transform.localScale = m.lossyScale;
                g.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                var mr = g.AddComponent<MeshRenderer>();
                mr.sharedMaterial = saydam ? ay.plastikSaydam : kucuk.Contains("ahsap") || kucuk.Contains("tahta") || kucuk.Contains("govde") && ad.Contains("Agac") || kucuk.Contains("kutuk") ? ay.ahsap : ay.duzRenk;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
                if (saydam) renk.a = 0.35f;
                var kaynakMat = kaynak != null ? kaynak.sharedMaterials : null;
                if (kaynakMat != null && kaynakMat.Length > 1 && mf.sharedMesh.subMeshCount > 1)
                {   // çok malzemeli tek ağ (ör. ağaç: gövde + taç): parça başına renk malzemesi (paylaşılan varlık)
                    var dizi = new Material[kaynakMat.Length];
                    for (int i = 0; i < dizi.Length; i++)
                    {
                        var km2 = kaynakMat[i]; Color c2 = km2 != null ? (km2.HasProperty("_BaseColor") ? km2.GetColor("_BaseColor") : km2.color) : Color.white;
                        dizi[i] = RenkMalzeme(mr.sharedMaterial, c2);
                    }
                    mr.sharedMaterials = dizi;
                }
                else g.AddComponent<ModelRengi>().renk = renk;
            }
            PrefabUtility.SaveAsPrefabAsset(kok, ModelKok + "/" + ad + ".prefab");
            Object.DestroyImmediate(kok);
        }

        /// Ortak keçe malzemesinin renkli kopyası (Resources/Ev/Modeller/Malzeme, renk başına bir tane).
        static Material RenkMalzeme(Material taban, Color c)
        {
            string klasor = ModelKok + "/Malzeme"; Directory.CreateDirectory(klasor);
            string yol = klasor + "/" + taban.name + "_" + ColorUtility.ToHtmlStringRGB(c) + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(taban); m.SetColor("_BaseColor", c); AssetDatabase.CreateAsset(m, yol); }
            return m;
        }

        /// Oda, şekil ve eşya adları varlıklarda (SO) durur; dil_cikar.py yalnız kodu taradığı için hepsi
        /// EvMetinleri.cs'e Dil.T satırı olarak yazılır (çalışmaz, yalnız çeviri tablosu için).
        static void MetinleriYaz(List<EvOdasi> odalar)
        {
            var sb = new System.Text.StringBuilder();
            sb.Append("// OTOMATİK ÜRETİLDİ: Yaramaz/Ev/İçeriği kur (EvIcerik.MetinleriYaz). Elle düzenleme; EvIcerik.cs'teki tabloları değiştir.\n");
            sb.Append("namespace Yaramaz\n{\n    /// Meta ev oda, şekil ve eşya adları (çeviri tablosu için; çağrılmaz).\n    static class EvMetinleri\n    {\n        static void Hepsi()\n        {\n");
            var gorulen = new HashSet<string>();
            void Satir(string k, string tr) { if (string.IsNullOrEmpty(k) || !gorulen.Add(k)) return; sb.Append("            Dil.T(\"").Append(k).Append("\", \"").Append(tr.Replace("\"", "\\\"")).Append("\");\n"); }
            foreach (var o in odalar)
            {
                Satir(o.adAnahtar, o.adTr);
                foreach (var sk in o.sekiller) Satir(sk.adAnahtar, sk.adTr);
                foreach (var e in o.esyalar) if (e != null) Satir(e.adAnahtar, e.adTr);
            }
            sb.Append("        }\n    }\n}\n");
            const string yol = "Assets/_Oyun/Kod/Veri/EvMetinleri.cs";
            var yeni = sb.ToString();
            if (!File.Exists(yol) || File.ReadAllText(yol) != yeni) { File.WriteAllText(yol, yeni, new System.Text.UTF8Encoding(false)); AssetDatabase.ImportAsset(yol); }
        }

        // ================= arayüz simgeleri =================
        static void ArayuzKur()
        {
            string yol = Kok + "/EvArayuz.asset";
            var a = AssetDatabase.LoadAssetAtPath<EvArayuz>(yol);
            if (a == null) { a = ScriptableObject.CreateInstance<EvArayuz>(); AssetDatabase.CreateAsset(a, yol); }
            Sprite S(string ad) => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/_Oyun/Arayuz/Doku/Simgeler/" + ad + ".png");
            a.ev = S("ev"); a.yildiz = S("yildiz3B") ?? S("yildiz"); a.kilit = S("kilit"); a.oynat = S("oynat"); a.tik = S("tik"); a.kapat = S("kapat");
            a.dondur = S("tekrar"); a.kutu = S("kutu_sandikGovde"); a.ok = S("asagi"); a.kamera = S("kamera"); a.el = S("el"); // ok: aşağı ok, döndürülerek sol/sağ
            // tur 9 taslaklarının (anamenu_evim B, evim C, duzenle A) çizgi simgeleri
            a.kalem = S("ev_kalem"); a.geri = S("ev_geri"); a.oyna = S("ev_oyna"); a.iptal = S("ev_iptal"); a.dondurInce = S("ev_dondur"); a.onay = S("ev_onay");
            a.kaldir = S("ev_kaldir"); a.kuyruk = S("ev_kuyruk");
            a.sekmeMobilya = S("ev_mobilya"); a.sekmeSus = S("ev_sus"); a.sekmeDuvar = S("ev_duvar"); a.sekmeZemin = S("ev_zemin"); a.sekmeSekil = S("ev_sekil"); a.sekmeKagit = S("ev_kagit");
            EditorUtility.SetDirty(a);
        }

        // ================= katalog küçük resimleri =================
        [MenuItem("Yaramaz/Ev/Katalog resimlerini üret")]
        public static void ResimleriUret()
        {
            var l = AssetDatabase.LoadAssetAtPath<EvListesi>(Kok + "/EvListesi.asset"); if (l == null) return;
            var odalar = new List<EvOdasi>(); foreach (var ad in l.odalar) { var o = AssetDatabase.LoadAssetAtPath<EvOdasi>(Kok + "/Odalar/" + ad + ".asset"); if (o != null) odalar.Add(o); }
            Resimler(odalar); AssetDatabase.SaveAssets();
        }

        /// Her eşya ayrı ışıkla değil sahnenin güneşiyle, saydam zeminde 3/4 açıdan çizilir (256 px, Sprite).
        static void Resimler(List<EvOdasi> odalar)
        {
            const int N = 256; var yer = new Vector3(2000f, 0f, 2000f);
            var kamGo = new GameObject("EvResimKam"); var kam = kamGo.AddComponent<Camera>();
            kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0, 0, 0, 0); kam.fieldOfView = 22f; kam.enabled = false;
            kam.nearClipPlane = 0.05f; kam.farClipPlane = 50f;
            var ek = kamGo.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>(); ek.renderPostProcessing = false; ek.renderShadows = false;
            var rt = new RenderTexture(N, N, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 }; kam.targetTexture = rt;
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
            var yollar = new List<string>();
            try
            {
                foreach (var o in odalar)
                    foreach (var e in o.esyalar)
                    {
                        if (e == null || e.model == null || e.model.Kaynak == null) continue;
                        var g = (GameObject)PrefabUtility.InstantiatePrefab(e.model.Kaynak);
                        g.transform.SetPositionAndRotation(yer, Quaternion.Euler(e.donus)); g.transform.localScale *= e.olcek;
                        foreach (var p in g.GetComponentsInChildren<ParticleSystem>(true)) p.gameObject.SetActive(false);
                        Yuva.IsaretleriGizle(g); // bulmacanın sarı hedef halkası kart resmine girmez
                        var b = new Bounds(yer, Vector3.zero); bool ilk = true;
                        foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (!r.enabled || r is ParticleSystemRenderer) continue; if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
                        // yön standardı (2026-12-26): her eşyanın ön yüzü -Z (zemin ve duvar); kart 3/4 önden çekilir
                        var bak = Quaternion.Euler(20f, 25f, 0f);
                        float rad = b.extents.magnitude; float d = rad / Mathf.Sin(kam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 0.98f;
                        kam.transform.SetPositionAndRotation(b.center - bak * Vector3.forward * d, bak);
                        kam.Render();
                        var once = RenderTexture.active; RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, N, N), 0, 0); tex.Apply(); RenderTexture.active = once;
                        Object.DestroyImmediate(g);
                        string yol = Kok + "/Resimler/" + e.kimlik.Replace('.', '_') + ".png";
                        File.WriteAllBytes(yol, tex.EncodeToPNG()); yollar.Add(yol);
                    }
            }
            finally { Object.DestroyImmediate(kamGo); rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(tex); }
            AssetDatabase.Refresh();
            foreach (var yol in yollar)
                if (AssetImporter.GetAtPath(yol) is TextureImporter ti)
                {
                    ti.textureType = TextureImporterType.Sprite; ti.alphaIsTransparency = true; ti.mipmapEnabled = false; ti.maxTextureSize = 256;
                    ti.textureCompression = TextureImporterCompression.Compressed; ti.SaveAndReimport();
                }
            foreach (var o in odalar)
                foreach (var e in o.esyalar)
                {
                    if (e == null) continue;
                    e.resim = AssetDatabase.LoadAssetAtPath<Sprite>(Kok + "/Resimler/" + e.kimlik.Replace('.', '_') + ".png");
                    EditorUtility.SetDirty(e);
                }
        }
    }
}
