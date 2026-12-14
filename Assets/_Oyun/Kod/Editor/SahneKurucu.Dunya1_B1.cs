using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 1 · Bölüm 1 "Günaydın" yeni seviyeleri (Tasarim/Dunya1_Plani.md, zorluk eğrisi satır 2, 4, 6R, 7R):
    /// Sv02 Çizgi Film Saati (Salon, F2 + pil), Sv04 Uykucu Kedi (Çocuk odası, F5: sesi boğ), Sv06 Ters Gün: Anneye Resim
    /// (Koridor, F4 tersi), Sv07 Bonus: Canı Sıkıldı (Salon, üç doğru yol). Tasarımlar: Tasarim/Seviyeler/Sv02..Sv07_*.md.
    /// Yeni varlık: Mobilya/B1_Davul (oyuncak davul + Dunya/Seviye/B1_Davul.cs), simgeler davul / cizgifilm / trambolin
    /// (Araclar/Arayuz/b1_simge.py). Bu dosyadaki yardımcıların hepsi B1 ön eklidir (partial sınıfta çakışmasın).
    /// </summary>
    public static partial class SahneKurucu
    {
        static void B1Prefablari()
        {
            // yeni balon simgeleri (b1_simge.py üretir): sprite olarak içe al
            foreach (var ad in new[] { "davul", "cizgifilm", "trambolin" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Kurucu] simge yok: " + yol); continue; }
                AssetDatabase.ImportAsset(yol);
                SpriteAyarlaYol(yol);
            }
            B1DavulKur();
        }

        static Sprite B1Simge(string ad) => Sprite_("Simgeler/" + ad) ?? Sprite_("Simgeler/kalp");

        /// Profil döndürme parçası (BhcCanak gibi; dilim ayrı: ağ önbelleği başka profillerle karışmasın).
        static Canak3B B1Canak(Transform ust, string ad, Vector2[] profil, Color renk, Vector3 yer, int dilim = 32)
        {
            var g = Bos(ad, ust, yer, ust.gameObject.layer).gameObject;
            g.AddComponent<MeshFilter>(); g.AddComponent<MeshRenderer>();
            var c = g.AddComponent<Canak3B>(); c.profil = profil; c.dilim = dilim; c.renk = renk; c.Kur();
            return c;
        }

        /// İki nokta arasında ince çubuk (ip, baget).
        static Kutu3B B1Cubuk(Transform ust, string ad, Vector3 a, Vector3 b, float kalin, Color renk)
        {
            var k = Kutu(ust, ad, new Vector3(kalin, kalin, Vector3.Distance(a, b) + kalin), 0.5f, Kutu3B.Malzeme.Duz, renk, (a + b) * 0.5f);
            k.transform.localRotation = Quaternion.LookRotation(b - a);
            return k;
        }

        // ---------------- oyuncak davul ----------------
        /// Oyuncak davul (çap 37 cm, boy 30 cm; çocuk odasının yerinde durur, taşınmaz): kiremit gövde, krem deri (hafif kubbe),
        /// pirinç renkli iki çember, gövdede zikzak gergi ipi; bagetler ayrı eşya (Oyuncak/Bagetler). Kök tabanın ortası.
        /// Üstü nokta yuva "davulUstu" (yatağın yastığı ya da küp konur). Kök kimlik "davul" (B1_Davul: çocuk dibinde durunca çalar).
        static void B1DavulKur()
        {
            var k = new GameObject("B1_Davul").transform;
            Color kabuk = new(0.62f, 0.27f, 0.22f), deri = new(0.91f, 0.85f, 0.71f), cember = new(0.80f, 0.62f, 0.33f);
            Color ip = new(0.92f, 0.88f, 0.78f);
            var gorsel = Bos("Gorsel", k, Vector3.zero, 0);
            B1Canak(gorsel, "Kabuk", new[] { new Vector2(0f, 0.012f), new Vector2(0.15f, 0.012f), new Vector2(0.168f, 0.03f), new Vector2(0.174f, 0.15f), new Vector2(0.17f, 0.272f) }, kabuk, Vector3.zero);
            B1Canak(gorsel, "Deri", new[] { new Vector2(0.168f, 0.276f), new Vector2(0.12f, 0.291f), new Vector2(0.06f, 0.297f), new Vector2(0f, 0.299f) }, deri, Vector3.zero);
            B1Canak(gorsel, "CemberUst", new[] { new Vector2(0.164f, 0.262f), new Vector2(0.183f, 0.265f), new Vector2(0.185f, 0.288f), new Vector2(0.176f, 0.297f), new Vector2(0.162f, 0.291f) }, cember, Vector3.zero);
            B1Canak(gorsel, "CemberAlt", new[] { new Vector2(0.158f, 0f), new Vector2(0.183f, 0f), new Vector2(0.185f, 0.03f), new Vector2(0.172f, 0.041f) }, cember, Vector3.zero);
            // zikzak gergi ipi: üst çemberden alt çembere sekiz V; üst uçlarda küçük düğüm
            const int n = 8; const float r = 0.18f, yAlt = 0.055f, yUst = 0.248f;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2f / n, a1 = (i + 0.5f) * Mathf.PI * 2f / n, a2 = (i + 1) * Mathf.PI * 2f / n;
                var u0 = new Vector3(Mathf.Cos(a0) * r, yUst, Mathf.Sin(a0) * r);
                var al = new Vector3(Mathf.Cos(a1) * r, yAlt, Mathf.Sin(a1) * r);
                var u1 = new Vector3(Mathf.Cos(a2) * r, yUst, Mathf.Sin(a2) * r);
                B1Cubuk(gorsel, "Ip", u0, al, 0.008f, ip);
                B1Cubuk(gorsel, "Ip", al, u1, 0.008f, ip);
                Kutu(gorsel, "Dugum", new Vector3(0.018f, 0.018f, 0.018f), 0.5f, Kutu3B.Malzeme.Duz, cember, u0);
            }
            // bagetler ayrı eşya (yeniden tasarım 2026-12-14: Oyuncak/Bagetler; çocuk önce onları alır)
            // gövde çarpıştırıcısı (yol haritasında engel; yastık üstüne oturur)
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.15f, 0); col.size = new Vector3(0.3f, 0.3f, 0.3f);
            // üst yuva: yastık (doğru: ses boğulur) ya da küp (yanlış: takırdar); ipucunda sarı işaret
            var y = Ekle<Yuva>(k, "UstYeri", new Vector3(0f, 0.3f, 0f));
            y.kimlik = "davulUstu"; y.yaricap = 0.26f; y.kabul = new[] { "yatakYastigi", "kup1", "kup2" };
            y.isaret = Kutu(y.transform, "Isaret", new Vector3(0.24f, 0.008f, 0.24f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.84f, 0.42f), new Vector3(0, 0.004f, 0), false).transform;
            var d = k.gameObject.AddComponent<B1_Davul>(); d.kimlik = "davul"; d.ust = y; d.gorsel = gorsel; d.yastik = "yatakYastigi";
            Kaydet(k, "Mobilya/B1_Davul");
        }

        // ================================================================ Sv02: Salon — Çizgi Film Saati
        /// Güdü: çocuk masa lambasının abajurunu şapka yapmak istiyor (komodinin üstünde, eli yetişir; lamba kırılgan).
        /// Doğru (F2 + pil, ilk öğretim): masadaki pili kumandanın arkasına tak, kumandaya dokun → TV açılır, çocuk çizgi filme koşar.
        /// Pilsiz dokunuş: kumanda titrer (öğretici geri bildirim). Mantıklı ama eksik (zincir): lambayı rafa / yükseğe / kapalı dolaba
        /// kaldırmak → çocuk bu kez köşedeki ayaklı lambaya yönelir (yeni 20 sn). Yanlış: lambayı alçağa (yer, dolap üstü), kanepeye
        /// koymak ya da çocuğa vermek. Gizli: kovayı ver → "şapkam bu!" (kovayı kucaklar).
        static void Sv02(BolumVerisi b)
        {
            var ampul = Sprite_("Simgeler/ampul");
            var tv = B1Simge("cizgifilm");
            Color lambaRenk = new(0.90f, 0.62f, 0.28f), tvRenk = new(0.90f, 0.48f, 0.55f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv02.gorev", "Gözü masa lambasında: abajuru şapka yapacak!");
            b.gorevSimge = ampul;
            b.bitisYazisi = new Metin("sv02.bitis", "Çizgi film kazandı, lamba kurtuldu!");
            b.oda = Prefab("Oda/Salon");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri;
            b.cocukElinde = null; b.gece = false;
            // yeniden tasarım (2026-12-14, Seviye 4 · Salon B (L) · T3): arka-sağ çeyrek iki bölmeyle kiler olur; komodin + masa lambası
            // bölmenin önünde, TV arka duvarın solunda, kanepe sol duvarda, ayaklı lamba TV'nin yanında, kova kilerin ağzında
            b.tema = T3;
            var kanepe = new Vector3(-1.93f, 0, 0.35f);
            b.yerlesimler = new[]
            {
                // kiler pencereyi de içine alır (perde dışarıda kalmasın)
                Bolme(new Vector3(0.51f, 0, 1.1f), new Vector3(2.5f, 0, 1.1f)),
                Bolme(new Vector3(0.45f, 0, 1.04f), new Vector3(0.45f, 0, 2.5f)),
                new Yerlesim { prefab = Prefab("Mobilya/Raf"), konum = new Vector3(2.35f, 1.4f, -0.2f) },
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(1.6f, 0, 0.75f) },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(1.68f, 0.45f, 0.84f) },
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(2.27f, 0, -1.4f), aci = 90 },
                // ön ortada masa: kumanda ve pil yan yana (ilk öğretim: ikisi de açıkta)
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(0.1f, 0, -0.9f) },
                new Yerlesim { prefab = Prefab("Esya/Kumanda"), kimlik = "kumanda", konum = new Vector3(-0.1f, 0.725f, -0.82f), aci = 70 },
                new Yerlesim { prefab = Prefab("Esya/Pil"), konum = new Vector3(0.38f, 0.725f, -0.98f), aci = 20 },
                // sol duvar: kanepe (minderleriyle); arka duvarın solunda TV, yanında ayaklı lamba (zincirin ikinci hedefi)
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = kanepe, aci = -90 },
                Minder("KanepeMinderiSol", "yastik1", kanepe, -90f),
                Minder("KanepeMinderiSag", "yastik2", kanepe, -90f),
                new Yerlesim { prefab = Prefab("Mobilya/Televizyon"), konum = new Vector3(-0.45f, 0, 2.27f) },
                new Yerlesim { prefab = Prefab("Mobilya/Tablo"), konum = new Vector3(-0.45f, 1.62f, 2.45f) },
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-1.55f, 0, 2.12f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8Isaret"), kimlik = "ayakliLamba", konum = new Vector3(-1.55f, 0, 2.12f) },
                // kilerin ağzında oyuncak kova (gizli: şapka)
                new Yerlesim { prefab = Prefab("Oyuncak/BahceKova"), konum = new Vector3(0.3f, 0, 1.5f), aci = 30 },
                // çözümü değiştirmeyen fizik eşyası: çocuk yolda tekmeler; verilirse reddeder
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.75f, 0.09f, 0.1f), aci = 20 },
            };
            b.cocukYeri = new Vector3(-0.9f, 0, -1.5f); b.cocukAci = 50f;
            b.ilkDurum = "lamba";

            Gecis TvAc() => new Gecis { olay = OlayTuru.Dokunuldu, esya = "kumanda", yer = "calisti", sonuc = Sonuc.SonrakiDurum, sonraki = "cizgifilm" };
            Gecis Kova() => new Gecis { olay = OlayTuru.Konuldu, esya = "kova", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true }
                .BitisIle("sv02.bitis.kova", "Kovayı şapka yaptı, lamba kurtuldu!");
            Gecis Lamba(string yer, Sonuc s, string sonraki = null, string kaza = null, bool hemen = false) =>
                new Gecis { olay = OlayTuru.Konuldu, esya = "lamba", yer = yer, sonuc = s, sonraki = sonraki, kaza = kaza, hemen = hemen };
            IpucuAdim[] Adimlar() => new[]
            {
                new IpucuAdim("pil", "kumandaPil", new Metin("sv02.ipucu.pil", "Masadaki pili kumandanın arkasına tak.")),
                new IpucuAdim("kumanda", null, new Metin("sv02.ipucu.kumanda", "Kumandaya dokun: çizgi film başlasın!")),
            };
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "lamba", niyetSimge = ampul, niyetRenk = lambaRenk, hedef = "lamba", yaklasma = 0.5f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "lamba",
                    gecisler = new[]
                    {
                        TvAc(),
                        // mantıklı ama eksik: lamba yukarıda/kapalı dolapta güvende, ama çocuk başka lambaya döner
                        Lamba("raf", Sonuc.SonrakiDurum, "ayakli"), Lamba("yuksek", Sonuc.SonrakiDurum, "ayakli"), Lamba("dolapKapali", Sonuc.SonrakiDurum, "ayakli"),
                        // yanlış: çocuğun yetiştiği yer
                        Lamba("yer", Sonuc.Kaza, kaza: "alcak"), Lamba("alcak", Sonuc.Kaza, kaza: "alcak"), Lamba("dolap", Sonuc.Kaza, kaza: "alcak"),
                        Lamba("komodin", Sonuc.Kaza, kaza: "alcak"), Lamba("dolapIci", Sonuc.Kaza, kaza: "alcak"),
                        Lamba("kanepe", Sonuc.Kaza, kaza: "kanepe"), Lamba("cocuk", Sonuc.Kaza, kaza: "alcak", hemen: true),
                        Kova(),
                    },
                    istek = new[] { "sapka" }, ipucuAdimlari = Adimlar(),
                },
                new Durum
                {
                    planYazisi = new Metin("sv02.plan.ayakli", "Masa lambası yukarıda: şimdi ayaklı lambaya gidiyor!"),
                    kimlik = "ayakli", niyetSimge = ampul, niyetRenk = lambaRenk, hedef = "ayakliLamba", yaklasma = 0.5f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "ayakli",
                    gecisler = new[] { TvAc(), Kova() },
                    istek = new[] { "sapka" }, ipucuAdimlari = Adimlar(),
                },
                new Durum
                {
                    // çizgi film: çocuk lambayı unutur, televizyonun önüne koşar
                    planYazisi = new Metin("sv02.plan.cizgifilm", "Çizgi film başladı: lamba unutuldu!"),
                    kimlik = "cizgifilm", niyetSimge = tv, niyetRenk = tvRenk, hedef = "tv", yaklasma = 1.0f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv02.ipucu.izle", "Çizgi film başladı: arkana yaslan, izle!"),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "lamba", yazi = new Metin("sv02.kaza.lamba", "Abajuru kafasına geçirdi: \"Şapkam!\" Lamba yere, çat!"), kirilan = "lamba", yaklasma = 0.4f, basina = true },
                new Kaza { kimlik = "alcak", yazi = new Metin("sv02.kaza.alcak", "Lamba eline yetti: abajur şapka oldu, gövdesi yere uçtu!"), kirilan = "lamba", yaklasma = 0.4f, basina = true },
                new Kaza { kimlik = "kanepe", yazi = new Metin("sv02.kaza.kanepe", "Lambalı kanepe trambolini: hop hop, lamba uçtu!"), kirilan = "lamba", nereye = "kanepe", yaklasma = 0.62f },
                new Kaza { kimlik = "ayakli", yazi = new Metin("sv02.kaza.ayakli", "Ayaklı lambanın abajurunu kafasına taktı: lamba sallandı, devrildi, güm!"), nereye = "ayakliLamba", yaklasma = 0.45f },
                new Kaza { kimlik = "kirildi", yazi = new Metin("sv02.kaza.kirildi", "Çat! Masa lambası paramparça."), kirilan = "lamba" },
            };
        }

        // ================================================================ Sv04: Çocuk odası — Uykucu Kedi
        /// Güdü: halıda kıvrılmış uyuyan kedinin burnunun dibinde oyuncak davul var; çocuk davula gidiyor, "GÜM GÜM" çalacak.
        /// Kural (F5, zararsız kıl): davul taşınmaz; sesi boğulmalı. Doğru: yatağın yastığını davulun üstüne koy → çocuk gelip
        /// "pof pof" çalar, kedi uyumaya devam eder. Yastık geri alınırsa plan yine davul. Ters köşe tuzak (Sv03 alışkanlığı):
        /// yumağı nereye koyarsan koy kedi uyanıp kovalar (kaza). Yanlış: küpü davula koymak (tak tak GÜM), yastığı çocuğa vermek
        /// (yastık savaşı). Gizli: yataktaki ayıcığı çocuğa ver → ayıcığa ninni söyler, davulu unutur.
        static void Sv04(BolumVerisi b)
        {
            var davul = B1Simge("davul");
            Color davulRenk = new(0.66f, 0.30f, 0.24f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv04.gorev", "Kedi mışıl mışıl uyuyor, çocuk davula gidiyor!");
            b.gorevSimge = davul;
            b.bitisYazisi = new Metin("sv04.bitis", "Pof pof konser bitti, kedi hâlâ uyuyor!");
            b.oda = Prefab("Oda/CocukOdasi");
            b.kameraYeri = new Vector3(-1.8f, 2.45f, -1.8f); b.kameraAdi = new Metin("kam.cocukOdasi", "ÇOCUK ODASI · KAM 2"); b.odaSiniri = CocukOdasiSiniri;
            b.cocukElinde = null; b.gece = false;
            // yeniden tasarım (2026-12-14, Seviye 7 · Çocuk odası D (köşe) · T4): yatak sol-arka köşede yan, kule sağ-arka köşede,
            // halı 45° ortada; davul halının ortasında, kedi davulun sağında uyuyor. Bagetler yerde ayrı eşya (çocuk önce onları alır).
            // Ayı çıktı; gizli: kulenin alt katındaki müzik kutusunu kur (iki dokunuş) → çocuk ninniyi dinlemeye gider
            b.tema = T4;
            var yatak = new Vector3(-0.95f, 0, 1.38f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = yatak, aci = 90 },
                Minder("YatakYastigi", "yatakYastigi", yatak, 90f),
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(1.62f, 0, 1.68f) },
                new Yerlesim { prefab = Prefab("Oyuncak/MuzikKutusu"), konum = new Vector3(1.50f, 0.74f, 1.70f), aci = 200 },
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(0.1f, 0.002f, 0.15f), aci = 45 },
                new Yerlesim { prefab = Prefab("Mobilya/KucukTablo"), konum = new Vector3(0.45f, 1.5f, 1.97f) },
                // halının ortasında davul; kedi davulun sağında, burnu davula dönük uyuyor; bagetler davulun önünde yerde
                new Yerlesim { prefab = Prefab("Mobilya/B1_Davul"), konum = new Vector3(0.05f, 0, 0.2f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Bagetler"), konum = new Vector3(-0.35f, 0, -0.25f), aci = 60 },
                new Yerlesim { prefab = Prefab("Karakter/Kedi"), konum = new Vector3(0.85f, 0.01f, 0.5f), aci = 260, durum = "uyuyor" },
                // komodin ön sağda: kırılgan lamba (süs) ve yumak (tuzak: kedi uyanır)
                new Yerlesim { prefab = Prefab("Mobilya/KucukDolap"), konum = new Vector3(1.7f, 0, -1.3f) },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(1.78f, 0.45f, -1.18f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Yumak"), konum = new Vector3(1.6f, 0.53f, -1.46f) },
                // küpler: davula konursa takırdar (yanlış), çocuğa verilirse reddeder
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-1.3f, 0.09f, -0.6f), aci = 20 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup2", konum = new Vector3(-0.6f, 0.09f, -1.3f), aci = 35, renk = new Color(0.30f, 0.62f, 0.56f, 1f) },
            };
            b.cocukYeri = new Vector3(0.6f, 0, -1.6f); b.cocukAci = 330f;
            b.ilkDurum = "davul";

            var ninniBitis = new Metin("sv04.bitis.ninni", "Müzik kutusu ninni çaldı: çocuk da kedi de mışıl mışıl!");
            // gizli (yeniden tasarım 2026-12-14): müzik kutusunu kur → çocuk ninniyi dinlemeye gider; ya da kutuyu ona ver
            Gecis Ayi() => new Gecis { olay = OlayTuru.Dokunuldu, esya = "muzikKutusu", yer = "kuruldu", sonuc = Sonuc.SonrakiDurum, sonraki = "ninni", gizli = true };
            Gecis KutuVer() => new Gecis { olay = OlayTuru.Konuldu, esya = "muzikKutusu", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true, bitis = ninniBitis };
            // tuzak (Sv03'ün çözümü burada yanlış): yumak nereye konursa konsun kedi uyanıp peşine düşer
            Gecis YumakVer() => new Gecis { olay = OlayTuru.Konuldu, esya = "yumak", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "yumak", hemen = true };
            Gecis Yumak() => new Gecis { olay = OlayTuru.Konuldu, esya = "yumak", sonuc = Sonuc.Kaza, kaza = "yumak", hemen = true };
            Gecis YastikVer() => new Gecis { olay = OlayTuru.Konuldu, esya = "yatakYastigi", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "yastikVer", hemen = true };
            var yastikAdim = new[] { new IpucuAdim("yatakYastigi", "davulUstu", new Metin("sv04.ipucu.yastik", "Yatağın yastığını davulun üstüne koy: ses boğulsun.")) };
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "davul", niyetSimge = davul, niyetRenk = davulRenk, hedef = "davul", yaklasma = 0.45f, hizCarpani = 0.85f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "gum",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Konuldu, esya = "yatakYastigi", yer = "davulUstu", sonuc = Sonuc.SonrakiDurum, sonraki = "pofpof" },
                        // makul ama yanlış: davulun üstüne küp (sert) → çalınca takırdar
                        new Gecis { olay = OlayTuru.Konuldu, esya = "kup1", yer = "davulUstu", sonuc = Sonuc.Kaza, kaza = "kup" },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "kup2", yer = "davulUstu", sonuc = Sonuc.Kaza, kaza = "kup" },
                        YastikVer(), YumakVer(), Yumak(), Ayi(), KutuVer(),
                    },
                    istek = new[] { "muzik" }, ipucuAdimlari = yastikAdim,
                },
                new Durum
                {
                    // yastık davulda: çocuk yine davula gider, boğuk "pof pof" çalar (B1_Davul), kedi uyanmaz → başarı
                    planYazisi = new Metin("sv04.plan.pofpof", "Davulda yastık var: pof pof konseri!"),
                    kimlik = "pofpof", niyetSimge = davul, niyetRenk = davulRenk, hedef = "davul", yaklasma = 0.45f, hizCarpani = 0.85f,
                    varinca = Varis.Basari,
                    gecisler = new[]
                    {
                        // yastık geri alındı: davul yine gümbürdeyecek
                        new Gecis { olay = OlayTuru.Alindi, esya = "yatakYastigi", yer = "davulUstu", sonuc = Sonuc.SonrakiDurum, sonraki = "davul" },
                        YumakVer(), Yumak(), Ayi(), KutuVer(),
                    },
                    istek = new[] { "muzik" },
                    ipucuYazisi = new Metin("sv04.ipucu.pofpof", "Yastık davulda kalsın: pof pof!"),
                },
                new Durum
                {
                    // müzik kutusu çalıyor: çocuk davulu unutur, ninniyi dinlemeye gider, kutuyu alıp sallanır
                    planYazisi = new Metin("sv04.plan.ninni", "Müzik kutusu çalıyor: ninniyi dinlemeye gidiyor!"),
                    kimlik = "ninni", niyetSimge = Sprite_("Simgeler/muzik"), niyetRenk = new Color(0.55f, 0.45f, 0.70f), hedef = "muzikKutusu", yaklasma = 0.45f, kosar = true,
                    varinca = Varis.Basari, varincaAl = "muzikKutusu", bitis = ninniBitis,
                    gecisler = new[] { YumakVer(), Yumak() },
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "gum", yazi = new Metin("sv04.kaza.gum", "GÜM GÜM! Kedi tavana fırladı, çocuk kendi davulundan korktu!"), nereye = "davul", yaklasma = 0.45f, efekt = KazaEfekti.KediKabarir, alip = "baget" },
                new Kaza { kimlik = "kup", yazi = new Metin("sv04.kaza.kup", "Küp davulda tak tak zıpladı: kedinin tüyleri diken diken!"), nereye = "davul", yaklasma = 0.45f, efekt = KazaEfekti.KediKabarir, alip = "baget" },
                new Kaza { kimlik = "yumak", yazi = new Metin("sv04.kaza.yumak", "Yumağı gören kedi uyandı: kovalamaca başladı, uyku bitti!"), nereye = "kedi", yaklasma = 0.35f, efekt = KazaEfekti.KediKabarir },
                new Kaza { kimlik = "yastikVer", yazi = new Metin("sv04.kaza.yastikVer", "Yastığı kaptı: \"Yastık savaşı!\" Kedi tek gözünü açtı, kaçtı!"), nereye = "kedi", yaklasma = 0.4f, efekt = KazaEfekti.KediKabarir },
            };
        }

        // ================================================================ Sv06: Koridor — Ters Gün: Anneye Resim
        /// Ters Gün (F4 tersi, nefes seviyesi): çocuk anneye sürpriz resim yapmak istiyor; ona yardım et. Niyet yeşil + kalp.
        /// Kâğıdı ve kalemi yok: kalem diye annenin çantasındaki ruja gider. İki yardım, sıra serbest (elmas):
        /// resim defterini (konsolun alt çekmecesi) çizim yerine as, boya kalemlerini (portmantodaki sırt çantası) çocuğa ver.
        /// Biri yapılınca plan değişir (kalem var → duvara yönelir; kâğıt var → yine çantaya); ikisi tamamlanınca çocuk kâğıda koşar,
        /// resmi gerçekten çizer (Karalama kâğıda; kalem verildiği için gökkuşağı da) → başarı. Yanlış: çantayı, anahtarı, topukluları
        /// vermek; çantayı yükseğe kaldırmak (küser). Gizli: kalemler elindeyken defteri asmak yerine doğrudan çocuğa ver (yerde çizer).
        static void Sv06(BolumVerisi b)
        {
            var kalp = Sprite_("Simgeler/kalp");
            Color yesil = new(0.36f, 0.66f, 0.42f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("sv06.gorev", "Ters Gün! Anneye resim yapacak: ona yardım et!");
            b.gorevSimge = kalp;
            b.bitisYazisi = new Metin("sv06.bitis", "Anneye kocaman bir resim: sürpriz hazır!");
            b.oda = Prefab("Oda/Koridor");
            b.kameraYeri = new Vector3(-1.0f, 2.5f, -2.6f); b.kameraAdi = new Metin("kam.koridor", "KORİDOR · KAM 3"); b.odaSiniri = S04Sinir;
            b.cocukElinde = null; b.gece = false;
            // Seviye 4 ile aynı koridor (remiks: yeni model yok)
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/KrdAyakkabilik"), konum = new Vector3(1.0f, 0, -1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdAyakkabiKutusu"), konum = new Vector3(1.0f, 0.55f, -1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdTopuklu"), konum = new Vector3(1.0f, 0.565f, -1.75f), aci = 0, kilitli = true },
                new Yerlesim { prefab = Prefab("Mobilya/KrdPortmanto"), konum = new Vector3(1.2f, 0, -0.6f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/KrdKonsol"), konum = new Vector3(0.94f, 0, 1.75f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/KrdResimDefteri"), konum = new Vector3(0.955f, 0.448f, 1.75f) },
                new Yerlesim { prefab = Prefab("Esya/KrdElCantasi"), konum = new Vector3(0.93f, 0.8f, 1.47f), aci = 100 },
                // boya kalemleri açıkta, konsolun üstünde (2026-12-14: sırt çantası kalktı; iki çanta oyuncunun kafasını karıştırıyordu)
                new Yerlesim { prefab = Prefab("Esya/KrdBoyaKalemi"), konum = new Vector3(0.94f, 0.802f, 1.72f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/Anahtar"), kimlik = "evAnahtari", konum = new Vector3(0.94f, 0.818f, 1.94f), aci = 30 },
                new Yerlesim { prefab = Prefab("Mobilya/Kaktus"), konum = new Vector3(0.94f, 0.8f, 2.12f) },
                new Yerlesim { prefab = Prefab("Mobilya/KucukTablo"), konum = new Vector3(-0.85f, 1.5f, 2.77f) },
                new Yerlesim { prefab = Prefab("Esya/KrdTerlik"), kimlik = "terlik1", konum = new Vector3(-0.35f, 0, 1.0f), aci = 15 },
                new Yerlesim { prefab = Prefab("Esya/KrdTerlik"), kimlik = "terlik2", konum = new Vector3(-0.18f, 0, 1.12f), aci = -10 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(-0.7f, 0.09f, 1.9f), aci = 20 },
            };
            b.cocukYeri = new Vector3(-0.35f, 0, -1.2f); b.cocukAci = 26f;
            b.ilkDurum = "basla";

            Gecis Ver(string esya, string kaza) => new Gecis { olay = OlayTuru.Konuldu, esya = esya, yer = "cocuk", sonuc = Sonuc.Kaza, kaza = kaza, hemen = true };
            Gecis Defter(string sonraki) => new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = "cizimYeri", sonuc = Sonuc.SonrakiDurum, sonraki = sonraki };
            Gecis Kalem(string sonraki) => new Gecis { olay = OlayTuru.Konuldu, esya = "boyaKalemi", yer = "cocuk", sonuc = Sonuc.SonrakiDurum, sonraki = sonraki };
            // annenin çantası yukarıda: kalem bulamaz, küser (yardım etmek yerine engellemek)
            Gecis CantaYuksek() => new Gecis { olay = OlayTuru.Konuldu, esya = "elCantasi", yer = "yuksek", sonuc = Sonuc.Kaza, kaza = "kusmus" };
            // her durumda yanlış hediyeler: çanta (pudra), ev anahtarı (dış kapıya), topuklular (defile)
            Gecis[] G(params Gecis[] ek)
            {
                var l = new List<Gecis>(ek) { Ver("elCantasi", "pudra"), Ver("evAnahtari", "anahtar"), Ver("topuklu", "topuklu") };
                return l.ToArray();
            }
            var defterAdim = new IpucuAdim("defter", "cizimYeri", new Metin("sv06.ipucu.defter", "Konsolun alt çekmecesindeki resim defterini al, duvarda beliren sarı çerçeveye bırak."));
            var kalemAdim = new IpucuAdim("boyaKalemi", "cocuk", new Metin("sv06.ipucu.kalem", "Konsolun üstündeki boya kalemlerini çocuğa ver."));
            b.durumlar = new[]
            {
                new Durum
                {
                    // kâğıt da kalem de yok: kalem diye annenin çantasındaki ruja gidiyor
                    kimlik = "basla", niyetSimge = kalp, niyetRenk = yesil, hedef = "elCantasi", yaklasma = 0.5f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "rujDuvar",
                    gecisler = G(Defter("kagitVar"), Kalem("kalemVar"), CantaYuksek()),
                    ipucuAdimlari = new[] { defterAdim, kalemAdim },
                },
                new Durum
                {
                    // kalemler elinde, kâğıt yok: duvara yöneliyor (1 m önünde durur; "resim"de kâğıda koşacak yol kalsın)
                    planYazisi = new Metin("sv06.plan.kalemVar", "Kalemler tamam! Ama kâğıt yok: duvara mı çizecek?"),
                    kimlik = "kalemVar", niyetSimge = kalp, niyetRenk = yesil, hedef = "cizimYeri", yaklasma = 1.0f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kalemDuvar",
                    gecisler = G(
                        Defter("resim"),
                        // gizli: defteri asmak yerine doğrudan çocuğa ver → yere uzanıp çizer
                        new Gecis { olay = OlayTuru.Konuldu, esya = "defter", yer = "cocuk", sonuc = Sonuc.Basari, gizli = true, alir = true }),
                    ipucuAdimlari = new[] { defterAdim },
                },
                new Durum
                {
                    // kâğıt asılı, kalem yok: kalem diye yine annenin çantasına
                    planYazisi = new Metin("sv06.plan.kagitVar", "Kâğıt hazır! Kalem diye annenin çantasına gidiyor."),
                    kimlik = "kagitVar", niyetSimge = kalp, niyetRenk = yesil, hedef = "elCantasi", yaklasma = 0.5f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "rujKagit",
                    gecisler = G(Kalem("resim"), CantaYuksek()),
                    ipucuAdimlari = new[] { kalemAdim },
                },
                new Durum
                {
                    // kâğıt da kalem de tamam: kâğıda koşar, resmi çizer (hedef "karalama": varınca çizgiler kâğıtta belirir)
                    planYazisi = new Metin("sv06.plan.resim", "Kâğıt da kalem de tamam: anneye resim zamanı!"),
                    kimlik = "resim", niyetSimge = kalp, niyetRenk = yesil, hedef = "karalama", yaklasma = 0.42f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv06.ipucu.resim", "Küçük ressam çalışıyor: izle!"),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "rujDuvar", efekt = KazaEfekti.Cizim, yazi = new Metin("sv06.kaza.rujDuvar", "Çantadan annenin rujunu buldu: duvara anneye kocaman bir güneş!"), nereye = "karalama", yaklasma = 0.38f },
                new Kaza { kimlik = "kalemDuvar", efekt = KazaEfekti.Cizim, yazi = new Metin("sv06.kaza.kalemDuvar", "Kalem var, kâğıt yok: duvar rengârenk bir sergi oldu!"), nereye = "karalama", yaklasma = 0.38f },
                new Kaza { kimlik = "rujKagit", efekt = KazaEfekti.Cizim, yazi = new Metin("sv06.kaza.rujKagit", "Resim kâğıtta, ama annenin ruju kütük oldu!"), nereye = "karalama", yaklasma = 0.38f },
                new Kaza { kimlik = "pudra", yazi = new Metin("sv06.kaza.pudra", "Annenin çantası açıldı: koridor pembe pudra bulutu!"), nereye = "elCantasi", yaklasma = 0.32f },
                new Kaza { kimlik = "anahtar", yazi = new Metin("sv06.kaza.anahtar", "Anahtarı kaptı: \"Anneye çiçek toplayacağım!\" Dış kapıya koştu!"), nereye = "disKapi", yaklasma = 0.45f },
                new Kaza { kimlik = "topuklu", yazi = new Metin("sv06.kaza.topuklu", "Topukluları giydi, tıkır tıkır defile: resim unutuldu!") },
                new Kaza { kimlik = "kusmus", yazi = new Metin("sv06.kaza.kusmus", "Çanta yukarıda, kalem yok: küstü, kapının önünde tepindi!"), nereye = "disKapi", yaklasma = 0.5f },
            };
        }

        // ================================================================ Sv07: Salon — Bonus: Canı Sıkıldı
        /// Bonus (nefes): çocuğun canı sıkılmış, ayaklarını sürüye sürüye kanepeye gidiyor; kanepeyi trambolin yapacak.
        /// Üç doğru yol (biri gizli): koltuktaki ayıcığı ver (sarılır), bir küpü ver (kule kurar), gizli: kanepe minderinin altındaki
        /// kumandaya TV sehpasının çekmecesindeki pili tak, dokun → çizgi film. Yanlış (makul): ayıcığı ya da küpü kanepeye koymak
        /// (onlarla birlikte zıplar), minderi çocuğa vermek (yastık savaşı). Bilinen oda (Sv01/Sv02), yeni model yok.
        static void Sv07(BolumVerisi b)
        {
            var trambolin = B1Simge("trambolin");
            var tv = B1Simge("cizgifilm");
            Color sikilmis = new(0.47f, 0.42f, 0.66f), tvRenk = new(0.90f, 0.48f, 0.55f);
            b.tur = BolumTuru.Sirali;
            b.gorev = new Metin("sv07.gorev", "Bonus! Kanepeyi trambolin yapacak: oyala, biri yeter!");
            b.gorevSimge = trambolin;
            b.bitisYazisi = new Metin("sv07.bitis", "Can sıkıntısı geçti, kanepe sapasağlam!");
            b.oda = Prefab("Oda/Salon");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri;
            b.cocukElinde = null; b.gece = false;
            var kanepe = new Vector3(-0.6f, 0, 1.9f);
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Mobilya/Raf"), konum = new Vector3(2.35f, 1.4f, 0.5f) },
                new Yerlesim { prefab = Prefab("Esya/Vazo"), konum = new Vector3(2.35f, 1.46f, 0.33f) }, // süs: kırılırsa hasar
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(2.27f, 0, -1.3f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(-0.9f, 0, -0.5f) },
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = kanepe },
                new Yerlesim { prefab = Prefab("Mobilya/Koltuk"), konum = new Vector3(1.85f, 0, 1.55f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(-2.1f, 0, 2.1f) },
                new Yerlesim { prefab = Prefab("Mobilya/Tablo"), konum = new Vector3(-0.6f, 1.45f, 2.45f) },
                // gizli yol (Sv01'deki gibi): pil TV sehpasının çekmecesinde, kumanda sağ minderin altında
                new Yerlesim { prefab = Prefab("Mobilya/Televizyon"), konum = new Vector3(0.98f, 0, 2.27f) },
                new Yerlesim { prefab = Prefab("Esya/Pil"), konum = new Vector3(1.08f, 0.13f, 2.24f), aci = 80 },
                new Yerlesim { prefab = Prefab("Esya/Kumanda"), kimlik = "kumanda", konum = new Vector3(0.02f, 0.35f, 1.86f), aci = 70 },
                Minder("KanepeMinderiSol", "yastik1", kanepe),
                Minder("KanepeMinderiSag", "yastik2", kanepe, 0f, 0.035f),
                Minder("KoltukMinderi", "yastik3", new Vector3(1.85f, 0, 1.55f), 90f),
                // ayıcık koltukta (yüzü kameraya); küpler yerde ve masada
                new Yerlesim { prefab = Prefab("Oyuncak/Ayi"), konum = new Vector3(1.8f, 0.45f, 1.74f), aci = 47 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.3f, 0.09f, -0.9f), aci = 15 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup2", konum = new Vector3(-0.75f, 0.815f, -0.45f), aci = 30, renk = new Color(0.30f, 0.62f, 0.56f, 1f) },
            };
            b.cocukYeri = new Vector3(1.7f, 0, -1.5f); b.cocukAci = 325f;
            b.ilkDurum = "sikildi";

            Gecis Al(string esya, string yer) => new Gecis { olay = OlayTuru.Konuldu, esya = esya, yer = yer, sonuc = Sonuc.Basari, alir = true };
            Gecis Kanepe(string esya, string kaza) => new Gecis { olay = OlayTuru.Konuldu, esya = esya, yer = "kanepe", sonuc = Sonuc.Kaza, kaza = kaza };
            Gecis Yastik(string esya) => new Gecis { olay = OlayTuru.Konuldu, esya = esya, yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "yastikSavasi", hemen = true };
            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "sikildi", niyetSimge = trambolin, niyetRenk = sikilmis, hedef = "kanepe", yaklasma = 0.55f, hizCarpani = 0.55f, // can sıkıntısı: ağır ağır
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "trambolin",
                    gecisler = new[]
                    {
                        // 1. yol: ayıcık (çocuğa ya da önüne, yere / alçağa) → sarılır
                        Al("ayi", "cocuk"), Al("ayi", "yer"), Al("ayi", "alcak"),
                        // 2. yol: küp → kule kurar
                        Al("kup1", "cocuk"), Al("kup2", "cocuk"),
                        // 3. yol (gizli): kumanda + pil → çizgi film
                        new Gecis { olay = OlayTuru.Dokunuldu, esya = "kumanda", yer = "calisti", sonuc = Sonuc.SonrakiDurum, sonraki = "cizgifilm", gizli = true },
                        // makul ama yanlış: oyalayacak şeyi kanepeye koymak
                        Kanepe("ayi", "ayiKanepe"), Kanepe("kup1", "kupKanepe"), Kanepe("kup2", "kupKanepe"),
                        Yastik("yastik1"), Yastik("yastik2"), Yastik("yastik3"),
                    },
                    ipucuAdimlari = new[] { new IpucuAdim("ayi", "cocuk", new Metin("sv07.ipucu.ayi", "Koltuktaki ayıcığı çocuğa ver: sarılıp oyalansın.")) },
                },
                new Durum
                {
                    planYazisi = new Metin("sv07.plan.cizgifilm", "Çizgi film başladı: kanepe unutuldu!"),
                    kimlik = "cizgifilm", niyetSimge = tv, niyetRenk = tvRenk, hedef = "tv", yaklasma = 1.0f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                    ipucuYazisi = new Metin("sv07.ipucu.izle", "Çizgi film başladı: izle!"),
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "trambolin", yazi = new Metin("sv07.kaza.trambolin", "Boing boing! Kanepe trambolin oldu, minderler tavana!"), nereye = "kanepe", yaklasma = 0.62f },
                new Kaza { kimlik = "ayiKanepe", yazi = new Metin("sv07.kaza.ayiKanepe", "Ayıcığı kanepede buldu: ikisi birden hop hop zıpladı!"), nereye = "kanepe", yaklasma = 0.62f },
                new Kaza { kimlik = "kupKanepe", yazi = new Metin("sv07.kaza.kupKanepe", "Küpler kanepede: her zıplayışta biri tavana uçtu!"), nereye = "kanepe", yaklasma = 0.62f },
                new Kaza { kimlik = "yastikSavasi", yazi = new Metin("sv07.kaza.yastikSavasi", "Minderi kaptı: yastık savaşı! Salonda minder kalmadı.") },
            };
        }
    }
}
