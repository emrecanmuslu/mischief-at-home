using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Entegrasyon Aşama 4 — oda şekilleri (2026-12-19, Tasarim/Asama4_Oda_Sekilleri_Plani.md).
    /// Her oda için B/C/D varyant prefabı A'dan (bugünkü oda prefabı) türetilir: şekil yalnız görünen duvarlarda DIŞA açılır
    /// (niş, cumba, köşe pahı, kiler/çamaşır nişi, kemer); odaSiniri, eşyalar ve kamera yeri değişmez. Duvar süsü olan aralığa
    /// dokunulmaz (süs varsa varyant kurulmaz, günlüğe yazılır). Açılan duvar aralığına görünmez sınır çarpıştırıcısı (Ignore Raycast)
    /// konur: eşyalar ve çocuk eskisi gibi oyun alanında kalır. Nişe/cumbaya konan dekor statik, çarpışmasız, Ignore Raycast; oda
    /// birleştirmesinde (BolumYoneticisi.OdaBirlestir) tek çizimde toplanır. Bölüm–şekil dağıtımı sabit tablodur (OdaSekilTablosu);
    /// uygunluk denetimi yasaklarsa yedek şekil, o da yoksa A seçilir. Sonuç Loglar/OdaSekilleri.txt. Idempotent: her çalıştırmada
    /// varyantlar A'dan yeniden üretilir, bölümler tabloya göre yeniden bağlanır.
    /// </summary>
    public static partial class SahneKurucu
    {
        const string OdaSekilModelYolu = Kok + "/Modeller/OdaSekil/";
        static readonly string[] OdaSekilOdalari = { "Salon", "Mutfak", "CocukOdasi", "Koridor", "Banyo", "Bahce" };

        /// Bölüm (asset adı) → şekil. "Rastgele" görünür ama sabittir (oynanış tutarlı). Uygunluk yasaklarsa yedek seçilir.
        static readonly Dictionary<string, char> OdaSekilTablosu = new()
        {
            ["Bolum01"] = 'A', ["Bolum03"] = 'C', ["Yp03_Sepet"] = 'A', ["Sv02"] = 'C', ["Sv10"] = 'A',
            ["Yp06_Supurge"] = 'B', ["Bolum04"] = 'A', ["Bolum02"] = 'A', ["Bolum07"] = 'A', ["Yp10_Kurutma"] = 'A',
            ["Yn10_Araba"] = 'D', ["Yp12_SepetBonus"] = 'D', ["Yn13_Kapi"] = 'D', ["Yn12_Hediye"] = 'A', ["Yp15_Deliller"] = 'D',
            ["Yp16_Bant"] = 'C', ["Sv18"] = 'A', ["Yp18_Anahtar"] = 'B', ["Sv12"] = 'B', ["Bolum08"] = 'A',
            ["Yp21_Camasir"] = 'D', ["Sv21"] = 'C', ["Sv23"] = 'C', ["Sv24"] = 'D', ["Sv26"] = 'B',
            ["Yp26_Kopuk"] = 'B', ["Yp27_Hortum"] = 'C', ["Yn28_Ucurtma"] = 'A', ["Yp29_Sebil"] = 'D', ["Yn30_Izler"] = 'B',
            ["Sv20"] = 'A', ["Sv32"] = 'D', ["Sv33"] = 'B', ["Sv38"] = 'A', ["Sv34"] = 'A',
            ["Yp36_Baba"] = 'C', ["Yp37_Sut"] = 'A', ["Yp38_Gece"] = 'C', ["Sv39"] = 'D', ["Yp40_Final"] = 'A',
            // Dünya 2'de D1 oda tiplerini kullananlar (Aşama 6, 2026-12-19): tabloda yoksa A'ya dönerdi
            ["D2_44_KilerRuzgar"] = 'A', ["D2_45_BalkonZili"] = 'A', ["D2_47_KurabiyeKoku"] = 'B',
            ["D2_51_BuharliAyna"] = 'A', ["D2_52_DolasikKablo"] = 'A', ["D2_54_KilerRecel"] = 'A', ["D2_55_RecelPanik"] = 'A',
            ["D2_57_KapiBalon"] = 'A', ["D2_59_HazineOku"] = 'B', ["D2_60_UtuFisi"] = 'C',
            ["D2_63_DusAlarm"] = 'A', ["D2_67_GarajYikama"] = 'C', ["D2_68_VantilatorFis"] = 'B', ["D2_69_FindikEzmesi"] = 'D',
            ["D2_71_CatiMerdiven"] = 'A', ["D2_75_TarcinSutu"] = 'B', ["D2_76_GeceMisir"] = 'A', ["D2_77_GeceCamasir"] = 'A', ["D2_78_GeceBuhar"] = 'D',
            // Dünya 3 yazlık iç odaları (D1 oda tipleri + yazlık tema)
            ["D3_81_TipaAnahtar"] = 'A', ["D3_84_BuyukanneRadyo"] = 'A', ["D3_85_FincanKulesi"] = 'A', ["D3_86_RanzaYelkenli"] = 'A', ["D3_87_GunesAynasi"] = 'B',
            ["D3_91_KumbaraLabirent"] = 'B', ["D3_92_DortHediye"] = 'A', ["D3_93_BorekVeranda"] = 'B', ["D3_95_HamurPanik"] = 'A', ["D3_96_CaySaatiFinal"] = 'B',
            ["D3_97_TavsanGolge"] = 'A', ["D3_98_PlajCantasi"] = 'A', ["D3_99_SallananFanus"] = 'A',
            ["D3_101_YuzenKilit"] = 'A', ["D3_103_YastikDedektor"] = 'B', ["D3_105_RecelDenge"] = 'B', ["D3_106_YazlikBonus"] = 'A', ["D3_108_KumsalKacagi"] = 'A', ["D3_110_BuyukannePasta"] = 'A',
            ["D3_111_KuvetKablo"] = 'D', ["D3_113_GeceLabirent"] = 'A', ["D3_114_UyuyanBuyukanne"] = 'A', ["D3_117_GeceDondurma"] = 'A', ["D3_118_GeceSuKilit"] = 'A', ["D3_119_GeceDenizalti"] = 'D',
        };

        /// Varyant kurulurken toplanan bilgi: değiştirilen duvar aralıkları (uygunluk) ve cep tabanları (kör nokta denetimi).
        class OdaSekilKur
        {
            public Transform kok; public string oda; public char sekil;
            public float rx = 2.5f, rz = 2.5f, h = 2.7f;
            public Color renkA = new(0.96f, 0.86f, 0.72f), renkS = new(0.90f, 0.78f, 0.66f), zeminRenk = new(0.86f, 0.62f, 0.42f);
            public Color tavanRenk = new(0.97f, 0.94f, 0.88f), supRenk = new(0.52f, 0.32f, 0.20f), karoRenk, bordurRenk;
            public bool supVar, karo, ccw;
            public readonly List<(char d, float a, float b)> araliklar = new();
            public readonly List<Vector2[]> cepler = new();
            public string hata, aciklama;
        }

        static readonly Dictionary<string, OdaSekilKur> sekilBilgi = new();

        [MenuItem("Yaramaz/Entegrasyon/Oda şekillerini uygula")]
        public static string OdaSekilleriniUygula()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Oda şekilleri (Aşama 4) — " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            sb.AppendLine("Kural: şekil dışa açılır, odaSiniri/eşya/kamera aynı; değiştirilen duvar aralığının ≤0,35 m önünde asılı (y>0,95 ya da duvar eşyası) ya da 1,2 m'den yüksek eşya/bölme varsa o şekil yasak; cep tabanının %85'i bölüm kamerasından görünmüyorsa (kör nokta) yasak.");
            sb.AppendLine();
            OdaVaryantlariniKur(sb);
            sb.AppendLine();
            BolumSekilleriniBagla(sb);
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("Loglar");
            File.WriteAllText("Loglar/OdaSekilleri.txt", sb.ToString());
            Debug.Log("[OdaSekli] uygulandı → Loglar/OdaSekilleri.txt");
            return sb.ToString();
        }

        // ------------------------------------------------------------------ varyant prefabları

        static void OdaVaryantlariniKur(StringBuilder sb)
        {
            OdaSekilModelleriHazirla();
            sekilBilgi.Clear();
            sb.AppendLine("## Varyant prefabları");
            foreach (var oda in OdaSekilOdalari)
            {
                string aYol = $"{PrefabKok}/Oda/{oda}.prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(aYol) == null) { sb.AppendLine($"{oda}: A prefabı yok"); continue; }
                foreach (var s in new[] { 'B', 'C', 'D' })
                {
                    string hedef = $"{PrefabKok}/Oda/{oda}_{s}.prefab";
                    var kok = PrefabUtility.LoadPrefabContents(aYol);
                    try
                    {
                        var o = SekilBaslat(kok, oda, s);
                        bool tamam = SekilKur(o);
                        if (!tamam)
                        {
                            sb.AppendLine($"{oda}_{s}: KURULMADI — {o.hata}");
                            if (File.Exists(hedef)) AssetDatabase.DeleteAsset(hedef);
                            continue;
                        }
                        PrefabUtility.SaveAsPrefabAsset(kok, hedef);
                        sekilBilgi[oda + s] = o;
                        var ar = new StringBuilder();
                        foreach (var (d, a, b) in o.araliklar) ar.Append($" {d}[{a:F2},{b:F2}]");
                        sb.AppendLine($"{oda}_{s}: {o.aciklama} · aralık:{(ar.Length == 0 ? " yok" : ar.ToString())}");
                    }
                    finally { PrefabUtility.UnloadPrefabContents(kok); }
                }
            }
        }

        /// Dekor ve yapı FBX'leri (Modeller/OdaSekil): sade içe aktarım (animasyon, iskelet, kamera, ışık yok), okunur ağ (statik birleştirme).
        static void OdaSekilModelleriHazirla()
        {
            if (!Directory.Exists(OdaSekilModelYolu)) return;
            foreach (var dosya in Directory.GetFiles(OdaSekilModelYolu, "*.fbx"))
            {
                var yol = dosya.Replace('\\', '/');
                if (AssetImporter.GetAtPath(yol) is not ModelImporter imp) continue;
                if (!imp.importAnimation && imp.animationType == ModelImporterAnimationType.None && !imp.importCameras && !imp.importLights && imp.isReadable) continue;
                imp.importAnimation = false; imp.animationType = ModelImporterAnimationType.None; imp.importCameras = false; imp.importLights = false;
                imp.importBlendShapes = false; imp.isReadable = true;
                imp.SaveAndReimport();
            }
        }

        static OdaSekilKur SekilBaslat(GameObject kok, string oda, char sekil)
        {
            var o = new OdaSekilKur { kok = kok.transform, oda = oda, sekil = sekil };
            var t = kok.transform;
            if (t.Find("DuvarSag") is Transform ds && ds.TryGetComponent<Kutu3B>(out var ks))
            { o.rx = ds.localPosition.x - ks.boyut.x / 2f; o.h = ks.boyut.y; o.renkS = ks.renk; }
            if (t.Find("DuvarArka") is Transform da && da.TryGetComponent<Kutu3B>(out var ka))
            { o.rz = da.localPosition.z - ka.boyut.z / 2f; o.renkA = ka.renk; }
            if (t.Find("Zemin") is Transform z && z.TryGetComponent<Kutu3B>(out var kz)) o.zeminRenk = kz.renk;
            if (t.Find("Tavan") is Transform tv && tv.TryGetComponent<Kutu3B>(out var kt)) o.tavanRenk = kt.renk;
            foreach (Transform c in t)
                if (c.name.StartsWith("Supurgelik") && c.TryGetComponent<Kutu3B>(out var kp)) { o.supVar = true; o.supRenk = kp.renk; break; }
            if (t.Find("KaroArka") is Transform kr && kr.TryGetComponent<Kutu3B>(out var kk)) { o.karo = true; o.karoRenk = kk.renk; }
            if (t.Find("BordurArka") is Transform bo && bo.TryGetComponent<Kutu3B>(out var kb)) o.bordurRenk = kb.renk;
            return o;
        }

        static readonly Color SkAhsap = new(0.70f, 0.45f, 0.28f), SkMinder = new(0.86f, 0.58f, 0.47f), SkTas = new(0.78f, 0.74f, 0.68f);

        /// Odaya ve şekle göre mimari + dekor. Koordinatlar odanın yerel ekseninde (x sağ, z arka); kamera sol-ön köşede.
        /// Cep yan duvarlarının eğimi bölüm kamerasının ışınından dik değil (iç taraf kameraya görünür, %0 kör nokta).
        static bool SekilKur(OdaSekilKur o)
        {
            V2 P(float x, float z) => new(x, z);
            switch (o.oda + o.sekil)
            {
                // ---------------- Salon (5x5, iç yüz 2,5) ----------------
                case "SalonB": // arka-sağ köşede L niş (sağ duvarın arka parçası dışa), içinde bitki + puf + duvar rafı
                    o.aciklama = "L niş (sağ duvar arka parçası +0,9 m)";
                    KornisKirp(o);
                    if (!DuvarAc(o, 'S', 0.95f, 2.8f)) return false;
                    DuvarUzat(o, 'A', 3.4f);
                    Cep(o, false, true, P(2.5f, 0.95f), P(3.4f, 1.61f), P(3.4f, 2.5f));
                    SekilDekor(o, "Dekor_SaksiMonstera", P(3.05f, 2.15f), 90f);
                    SekilDekor(o, "Dekor_Puf", P(2.86f, 1.66f), 90f, 0.85f);
                    SekilDekor(o, "Dekor_DuvarRafi", P(3.28f, 2.05f), 90f, 1f, 1.45f);
                    return true;
                case "SalonC": // sağ duvarın ön parçasında trapez cumba: üç pencere + sedir
                    o.aciklama = "cumba (sağ duvar ön parçası, 3 pencere + sedir)";
                    if (!DuvarAc(o, 'S', -2.4f, -0.95f)) return false;
                    var sc = new[] { P(2.5f, -2.4f), P(3.1f, -2.04f), P(3.1f, -1.31f), P(2.5f, -0.95f) };
                    Cep(o, false, false, sc);
                    CepPencere(o, sc[1], sc[2], 0.55f, 1.0f, 1.55f, "Pencere_Salon");
                    CepPencere(o, sc[0], sc[1], 0.42f, 1.0f, 1.55f, "Pencere_Salon");
                    CepPencere(o, sc[2], sc[3], 0.42f, 1.0f, 1.55f, "Pencere_Salon");
                    Sedir(o, sc[1], sc[2]);
                    SekilDekor(o, "Dekor_SaksiKaktus", P(2.88f, -1.67f), 90f, 1f, 0.5f);
                    return true;
                case "SalonD": // arka-sağ köşe 45°'ye yakın pah: köşegen duvar boydan panoramik pencere
                    o.aciklama = "panoramik köşe pahı (sağ duvar arka parçası)";
                    KornisKirp(o);
                    if (!DuvarAc(o, 'S', 0.65f, 2.8f)) return false;
                    DuvarUzat(o, 'A', 3.3f);
                    Cep(o, false, true, P(2.5f, 0.65f), P(3.3f, 2.5f));
                    CepPencere(o, P(2.5f, 0.65f), P(3.3f, 2.5f), 1.5f, 1.75f, 1.25f, "Pencere_Salon", kayit: true);
                    SekilDekor(o, "Dekor_SaksiMonstera", P(2.82f, 2.16f), 90f, 0.9f);
                    return true;

                // ---------------- Çocuk odası (4x4, iç yüz 2,0) ----------------
                case "CocukOdasiB": // arka-sağ köşede L oyun köşesi (çadır köşesi): yuvarlak halı, sandık, tren, bayrak
                    o.aciklama = "L oyun köşesi (arka-sağ köşe dışa)";
                    if (!DuvarAc(o, 'A', 1.45f, 2.3f) || !DuvarAc(o, 'S', 1.15f, 2.3f)) return false;
                    Cep(o, false, false, P(1.45f, 2.0f), P(2.15f, 2.8f), P(2.8f, 2.8f), P(2.8f, 1.81f), P(2.0f, 1.15f));
                    SekilDekor(o, "Dekor_YuvarlakHali", P(2.3f, 2.3f), 45f, 0.62f);
                    SekilDekor(o, "Dekor_OyuncakSandigi", P(2.35f, 2.58f), 0f, 0.9f);
                    SekilDekor(o, "Dekor_OyuncakTren", P(2.2f, 2.1f), 225f, 1f, 0.02f);
                    SekilDekor(o, "Dekor_Puf", P(2.55f, 2.02f), 90f, 0.75f);
                    SekilDekor(o, "Dekor_DuvarBayrak", P(2.33f, 2.79f), 0f, 1f, 2.0f);
                    return true;
                case "CocukOdasiC": // köşede sığ cumba: iki pencere + köşe sediri (okuma köşesi)
                    o.aciklama = "köşe cumbası (2 pencere + L sedir)";
                    if (!DuvarAc(o, 'A', 1.45f, 2.3f) || !DuvarAc(o, 'S', 1.15f, 2.3f)) return false;
                    var cc = new[] { P(1.45f, 2.0f), P(1.8f, 2.4f), P(2.4f, 2.4f), P(2.4f, 1.48f), P(2.0f, 1.15f) };
                    Cep(o, false, false, cc);
                    CepPencere(o, cc[1], cc[2], 0.45f, 0.9f, 1.6f, "Pencere_Cocuk");
                    CepPencere(o, cc[2], cc[3], 0.6f, 0.9f, 1.6f, "Pencere_Cocuk");
                    Sedir(o, cc[1], cc[2]); Sedir(o, cc[2], cc[3]);
                    SekilDekor(o, "Dekor_GeceLambasiYildiz", P(2.2f, 2.2f), 225f, 1f, 0.5f);
                    return true;
                case "CocukOdasiD": // arka-sağ köşe pahı: panoramik pencere + denizlikte bitkiler
                    o.aciklama = "panoramik köşe pahı";
                    if (!DuvarAc(o, 'A', 1.45f, 2.3f) || !DuvarAc(o, 'S', 1.15f, 2.3f)) return false;
                    var cd = new[] { P(1.45f, 2.0f), P(1.9f, 2.5f), P(2.5f, 1.56f), P(2.0f, 1.15f) };
                    Cep(o, false, false, cd);
                    CepPencere(o, cd[1], cd[2], 0.85f, 1.55f, 1.35f, "Pencere_Cocuk", kayit: true);
                    var dn = Denizlik(o, cd[1], cd[2], 0.55f);
                    SekilDekor(o, "Dekor_SaksiKaktus", Ic(o, cd[1], cd[2], 0.3f, 0.11f), 225f, 1f, dn);
                    SekilDekor(o, "Dekor_GeceLambasiYildiz", Ic(o, cd[1], cd[2], 0.7f, 0.11f), 225f, 1f, dn);
                    return true;

                // ---------------- Mutfak (4,5x4,5, iç yüz 2,25) ----------------
                case "MutfakB": // sağ duvarda derin niş: küçük kitaplık (yemek kitapları) + baharatlık + saat
                    o.aciklama = "niş (sağ duvar, kahvaltı rafı)";
                    if (!DuvarAc(o, 'S', -1.15f, 0.2f)) return false;
                    var mb = new[] { P(2.25f, -1.15f), P(3.05f, -0.93f), P(3.05f, 0.2f), P(2.25f, 0.2f) };
                    Cep(o, false, false, mb);
                    SekilDekor(o, "Dekor_KitaplikMini", P(2.87f, -0.36f), 90f);
                    SekilDekor(o, "Dekor_MutfakBaharatlik", P(2.87f, -0.6f), 90f, 1f, 0.82f);
                    SekilDekor(o, "Dekor_CayTakimi", P(2.87f, -0.15f), 90f, 1f, 0.82f);
                    SekilDekor(o, "Dekor_DuvarSaati", P(3.04f, -0.36f), 90f, 1f, 1.5f);
                    return true;
                case "MutfakC": // sağ duvarda kiler nişi: iki raf, kavanozlar, baharatlık (arka duvarın solu buzdolabı/raflarla dolu)
                    o.aciklama = "kiler nişi (sağ duvar, raflar + kavanozlar)";
                    if (!DuvarAc(o, 'S', -1.15f, 0.2f)) return false;
                    var mc = new[] { P(2.25f, -1.15f), P(2.85f, -0.98f), P(2.85f, 0.2f), P(2.25f, 0.2f) };
                    Cep(o, false, false, mc);
                    foreach (var y in new[] { 0.95f, 1.45f })
                    {
                        Kutu(o.kok, "KilerRafi", new Vector3(0.3f, 0.03f, 1.05f), 0.1f, KM.Ahsap, SkAhsap, new Vector3(2.68f, y, -0.38f), true);
                        SekilDekor(o, Kok + "/Modeller/Esya/Kavanoz.fbx", P(2.7f, -0.7f), 90f, 1f, y + 0.015f);
                        SekilDekor(o, Kok + "/Modeller/Esya/Kavanoz.fbx", P(2.72f, -0.5f), 110f, 0.85f, y + 0.015f);
                    }
                    SekilDekor(o, "Dekor_MutfakBaharatlik", P(2.72f, -0.1f), 90f, 1f, 1.465f);
                    SekilDekor(o, "Dekor_CayTakimi", P(2.7f, -0.15f), 90f, 0.9f, 0.965f);
                    return true;
                case "MutfakD": // sağ duvarda cumba: pencere + sedir + çay takımı (kahvaltı köşesi)
                    o.aciklama = "kahvaltı cumbası (pencere + sedir)";
                    if (!DuvarAc(o, 'S', -1.15f, 0.2f)) return false;
                    var md = new[] { P(2.25f, -1.15f), P(2.8f, -0.9f), P(2.8f, -0.05f), P(2.25f, 0.2f) };
                    Cep(o, false, false, md);
                    CepPencere(o, md[1], md[2], 0.62f, 0.9f, 1.6f, "Pencere_Salon");
                    Sedir(o, md[1], md[2]);
                    SekilDekor(o, "Dekor_CayTakimi", Ic(o, md[1], md[2], 0.5f, 0.21f), 90f, 1f, 0.5f);
                    return true;

                // ---------------- Banyo (3x3, iç yüz 1,5) ----------------
                case "BanyoB": // arka duvarda ahşap bank nişi: bank + bitki + raf (küvet nişe sığmıyor: Meta Ev'e)
                    o.aciklama = "bank nişi (arka duvar, ahşap bank + bitki + raf)";
                    if (!DuvarAc(o, 'A', -1.45f, 0.25f)) return false;
                    Cep(o, false, false, P(-1.45f, 1.5f), P(-1.45f, 2.5f), P(0.25f, 2.5f), P(0.25f, 1.5f));
                    Kutu(o.kok, "NisBanki", new Vector3(0.9f, 0.38f, 0.42f), 0.06f, KM.Ahsap, SkAhsap, new Vector3(-0.4f, 0.19f, 2.27f), true);
                    SekilDekor(o, "Dekor_SaksiMonstera", P(-1.15f, 2.2f), 0f, 0.85f);
                    SekilDekor(o, "Dekor_DuvarRafi", P(-0.4f, 2.49f), 0f, 1f, 1.35f);
                    SekilDekor(o, "Dekor_SaksiKaktus", P(-0.15f, 2.3f), 0f, 1f, 0.38f);
                    return true;
                case "BanyoC": // sağ duvarın arka parçasında pencereli köşe pahı (buzlu cam) + bitki
                    o.aciklama = "pencereli köşe pahı (sağ duvar arka parçası)";
                    if (!DuvarAc(o, 'S', 0.45f, 1.8f)) return false;
                    DuvarUzat(o, 'A', 2.1f);
                    Cep(o, false, true, P(1.5f, 0.45f), P(2.1f, 1.5f));
                    CepPencere(o, P(1.5f, 0.45f), P(2.1f, 1.5f), 0.7f, 0.8f, 1.75f, "Pencere_Salon");
                    SekilDekor(o, "Dekor_SaksiKaktus", P(1.86f, 1.3f), 225f);
                    return true;
                case "BanyoD": // sağ duvarın arka parçasında havlu nişi (çamaşır makinesi bölüm eşyası olabiliyor: ikinci makine konmaz)
                    o.aciklama = "havlu nişi (sağ duvar arka parçası, raf dolabı + bitki)";
                    if (!DuvarAc(o, 'S', 0.45f, 1.8f)) return false;
                    DuvarUzat(o, 'A', 2.25f);
                    Cep(o, false, true, P(1.5f, 0.45f), P(2.25f, 1.15f), P(2.25f, 1.5f));
                    SekilDekor(o, "Dekor_KitaplikMini", P(1.9f, 1.36f), 0f, 0.8f);
                    SekilDekor(o, "Dekor_SaksiMonstera", P(1.65f, 0.95f), 90f, 0.6f);
                    SekilDekor(o, "Dekor_DuvarRafi", P(1.95f, 1.49f), 0f, 1f, 1.5f);
                    return true;

                // ---------------- Koridor (2,4x5,6; kamera ön-sol, koridor boyunca bakar) ----------------
                case "KoridorB": // sağ duvarın ön parçasında antre nişi: ayaklı portmanto + bitki
                    o.aciklama = "antre nişi (sağ duvar ön parçası)";
                    if (!DuvarAc(o, 'S', -2.3f, -1.25f)) return false;
                    Cep(o, false, false, P(1.2f, -2.3f), P(2.0f, -2.14f), P(2.0f, -1.25f), P(1.2f, -1.25f));
                    SekilDekor(o, "Yapi_Portmanto", P(1.72f, -1.75f), 90f, 0.8f);
                    return true;
                case "KoridorC": // sağ duvarda sekizgen fuaye cumbası: pencere + sedir
                    o.aciklama = "fuaye cumbası (sağ duvar ön parçası, pencere + sedir)";
                    if (!DuvarAc(o, 'S', -2.3f, -1.25f)) return false;
                    var kc = new[] { P(1.2f, -2.3f), P(1.7f, -2.05f), P(1.7f, -1.5f), P(1.2f, -1.25f) };
                    Cep(o, false, false, kc);
                    CepPencere(o, kc[1], kc[2], 0.4f, 1.0f, 1.55f, "Pencere_Salon");
                    Sedir(o, kc[1], kc[2]);
                    return true;
                case "KoridorD": // dış kapının önünde açık ahşap kemer (alan kesmez; ayaklar duvara yaslı)
                    o.aciklama = "ahşap kemer (arka kapı önü)";
                    return KoridorKemer(o, 2.3f);

                // ---------------- Bahçe (yapılar çitin dışında, oyun alanına girmez) ----------------
                case "BahceB":
                    o.aciklama = "pergola/çardak (sağ çitin ardında)";
                    SekilDekor(o, "Yapi_PergolaCardak", P(3.78f, 0.2f), 90f, 0.85f);
                    return true;
                case "BahceC":
                    o.aciklama = "taş teras + mini havuz (sağ çitin ardında)";
                    Kutu(o.kok, "TerasTasi", new Vector3(2.3f, 0.12f, 2.7f), 0.05f, KM.Duz, SkTas, new Vector3(3.75f, 0.06f, 0.3f), true);
                    SekilDekor(o, "Yapi_BahceHavuzu", P(3.75f, 0.3f), 90f, 1f, 0.12f);
                    SekilDekor(o, "Dekor_SaksiMonstera", P(4.35f, -1.55f), 0f, 0.9f);
                    return true;
                case "BahceD":
                    o.aciklama = "taş patika + sebze tarhları (sağ çitin ardında)";
                    SekilDekor(o, "Yapi_SebzeTarhi", P(3.55f, -0.95f), 90f);
                    SekilDekor(o, "Yapi_SebzeTarhi", P(3.55f, 1.15f), 90f);
                    for (int i = 0; i < 6; i++)
                        Kutu(o.kok, "PatikaTasi", new Vector3(0.34f, 0.04f, 0.28f), 0.3f, KM.Duz, SkTas,
                            new Vector3(2.85f + i * 0.36f, 0.02f, 0.1f + (i % 2 == 0 ? -0.08f : 0.08f)), false).transform.localEulerAngles = new Vector3(0, i * 17f, 0);
                    return true;
            }
            o.hata = "tanım yok"; return false;
        }

        // ------------------------------------------------------------------ mimari yardımcılar

        struct V2 { public float x, y; public V2(float x, float y) { this.x = x; this.y = y; } public static implicit operator Vector2(V2 v) => new(v.x, v.y); }

        static bool SeritAdi(string ad) => ad.StartsWith("Supurgelik") || ad.StartsWith("Karo") || ad.StartsWith("Bordur")
            || ad.StartsWith("Fayans") || ad.StartsWith("FDerz") || ad.StartsWith("Derz");

        /// Kutu3B'nin (yoksa çizicilerin) kök uzayındaki sınırı. Önizleme sahnesinde Kutu3B ağı olmayabilir: ölçü boyuttan hesaplanır.
        static Bounds SkSinir(Transform c)
        {
            bool ilk = true; Bounds b = default;
            void Ekle(Bounds x) { if (ilk) { b = x; ilk = false; } else b.Encapsulate(x); }
            foreach (var t in c.GetComponentsInChildren<Transform>(true))
            {
                if (t.TryGetComponent<Kutu3B>(out var k))
                {
                    var m = t.localToWorldMatrix; var e = k.boyut / 2f;
                    var bb = new Bounds(m.MultiplyPoint3x4(Vector3.zero), Vector3.zero);
                    for (int i = 0; i < 8; i++) bb.Encapsulate(m.MultiplyPoint3x4(new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z)));
                    Ekle(bb); continue;
                }
                if (t.TryGetComponent<Renderer>(out var r) && r.bounds.size != Vector3.zero) Ekle(r.bounds);
            }
            return ilk ? new Bounds(c.position, Vector3.zero) : b;
        }

        /// Pencere kornişi sağ duvarın içine uzanıyor (salon): köşeye açılan şekilde nişte görünmesin diye iç yüzde biter.
        static void KornisKirp(OdaSekilKur o)
        {
            foreach (Transform c in o.kok)
            {
                if (!c.name.StartsWith("Kornis") || !c.TryGetComponent<Kutu3B>(out var k)) continue;
                var p = c.localPosition; float x1 = p.x + k.boyut.x / 2f; if (x1 <= o.rx - 0.01f) continue;
                float x0 = p.x - k.boyut.x / 2f, yeni = o.rx - 0.03f;
                p.x = (x0 + yeni) / 2f; c.localPosition = p; k.boyut = new Vector3(yeni - x0, k.boyut.y, k.boyut.z); k.Kur();
            }
        }

        /// Görünen duvarda [a,b] aralığını açar: duvar ve şeritleri (süpürgelik, karo, bordür, derz) keser; başka süs varsa (pencere,
        /// kapı, saat, raf, tezgâh...) açmaz (o şekil bu odada kurulmaz). Açılan yere görünmez sınır çarpıştırıcısı konur.
        static bool DuvarAc(OdaSekilKur o, char d, float a, float b)
        {
            bool sag = d == 'S'; float R = sag ? o.rx : o.rz;
            var sil = new List<GameObject>(); var kes = new List<Kutu3B>();
            foreach (Transform c in o.kok)
            {
                string ad = c.name;
                if (ad == "Zemin" || ad == "Tavan" || ad == "Yer" || ad.StartsWith("Sekil") || ad.Contains("Hali") || ad.StartsWith("Manzara")) continue;
                var bb = SkSinir(c);
                float n1 = sag ? bb.max.x : bb.max.z, s0 = sag ? bb.min.z : bb.min.x, s1 = sag ? bb.max.z : bb.max.x;
                if (n1 < R - 0.30f) continue;                          // duvardan uzak
                if (s1 <= a + 0.005f || s0 >= b - 0.005f) continue;    // aralığın dışında
                bool buDuvar = ad == (sag ? "DuvarSag" : "DuvarArka");
                if (ad.StartsWith("Duvar") && !buDuvar) continue;      // öbür duvarlar (köşede değer)
                bool serit = SeritAdi(ad) && c.childCount == 0 && c.GetComponent<Kutu3B>() != null;
                if (serit)
                {
                    var sz = bb.size; bool boyunca = sag ? sz.z >= sz.x : sz.x >= sz.z;
                    if (!boyunca && (sag ? sz.x : sz.z) > 0.3f) continue; // öbür duvarın şeridi (köşede değer)
                    if (Mathf.Max(sz.x, sz.z) > 0.5f) kes.Add(c.GetComponent<Kutu3B>()); else sil.Add(c.gameObject);
                    continue;
                }
                if (buDuvar) { kes.Add(c.GetComponent<Kutu3B>()); continue; }
                if (bb.max.y < 0.06f) continue;                        // yerde ince
                float o0 = sag ? bb.min.z : bb.min.x, oR = sag ? o.rz : o.rx;
                if (o0 > oR - 0.3f && n1 < R - 0.02f) continue;       // köşedeki öbür duvarın süsü (köşeye taşmıyor)
                o.hata = $"'{ad}' süsü {d}[{a:F2},{b:F2}] aralığında"; return false;
            }
            foreach (var g in sil) Object.DestroyImmediate(g);
            foreach (var k in kes) KutuKes(k, sag, a, b);
            var s = Bos("SekilSinir", o.kok, sag ? new Vector3(o.rx + 0.15f, o.h / 2f, (a + b) / 2f) : new Vector3((a + b) / 2f, o.h / 2f, o.rz + 0.15f), 2);
            s.gameObject.AddComponent<BoxCollider>().size = sag ? new Vector3(0.3f, o.h, b - a) : new Vector3(b - a, o.h, 0.3f);
            o.araliklar.Add((d, a, Mathf.Min(b, R)));
            return true;
        }

        static void KutuKes(Kutu3B k, bool sag, float a, float b)
        {
            var t = k.transform; var p = t.localPosition; var s = k.boyut;
            float c = sag ? p.z : p.x, L = sag ? s.z : s.x, s0 = c - L / 2f, s1 = c + L / 2f;
            var parca = new List<(float, float)>();
            if (a - s0 > 0.01f) parca.Add((s0, Mathf.Min(a, s1)));
            if (s1 - b > 0.01f) parca.Add((Mathf.Max(b, s0), s1));
            if (parca.Count == 0) { Object.DestroyImmediate(t.gameObject); return; }
            var kopya = parca.Count > 1 ? Object.Instantiate(k.gameObject, t.parent).GetComponent<Kutu3B>() : null;
            for (int i = 0; i < parca.Count; i++)
            {
                var hk = i == 0 ? k : kopya; hk.name = k.name;
                var (u0, u1) = parca[i]; var yp = p; var ys = s;
                if (sag) { yp.z = (u0 + u1) / 2f; ys.z = u1 - u0; } else { yp.x = (u0 + u1) / 2f; ys.x = u1 - u0; }
                hk.transform.localPosition = yp; hk.boyut = ys; hk.Kur();
                if (hk.TryGetComponent<BoxCollider>(out var bc)) bc.size = ys;
            }
        }

        /// Köşeye açılan cepte öbür duvar (ve şeritleri) köşenin ötesine uzar: cepin bir yanı onun iç yüzü olur.
        static void DuvarUzat(OdaSekilKur o, char d, float uc)
        {
            bool arka = d == 'A'; float R = arka ? o.rz : o.rx, R2 = arka ? o.rx : o.rz;
            foreach (Transform c in o.kok)
            {
                if (!c.TryGetComponent<Kutu3B>(out var k) || c.childCount > 0) continue;
                string ad = c.name; bool duvar = ad == (arka ? "DuvarArka" : "DuvarSag");
                if (!duvar && !SeritAdi(ad)) continue;
                var p = c.localPosition; var s = k.boyut;
                float n = arka ? p.z : p.x, L = arka ? s.x : s.z, c0 = arka ? p.x : p.z;
                if (duvar ? n < R : Mathf.Abs(n - R) > 0.06f) continue;
                if (L < 0.5f) continue;
                float s0 = c0 - L / 2f, s1 = c0 + L / 2f; if (s1 < R2 - 0.06f) continue;
                float yeni = duvar ? uc + 0.2f : uc; if (s1 >= yeni) continue;
                if (arka) { p.x = (s0 + yeni) / 2f; s.x = yeni - s0; } else { p.z = (s0 + yeni) / 2f; s.z = yeni - s0; }
                c.localPosition = p; k.boyut = s; k.Kur();
                if (c.TryGetComponent<BoxCollider>(out var bc)) bc.size = s;
            }
        }

        static Vector2 SkDisa(OdaSekilKur o, Vector2 u) => o.ccw ? new Vector2(u.y, -u.x) : new Vector2(-u.y, u.x);
        static Quaternion SkYon(Vector2 dis) => Quaternion.LookRotation(new Vector3(dis.x, 0f, dis.y));

        /// Cep: açılan aralığın bir ucundan öbürüne iç yüz çizgisi (yol). Her kenara duvar (Kutu3B, görünen duvar adıyla: tema rengi
        /// alır), süpürgelik / karo + bordür; altına zemin, üstüne tavan uzantısı. İç köşelerde parçalar dışa doğru uzar (aralık kalmasın);
        /// uzatBas/uzatSon: uç dik bir duvara (uzatılmış öbür duvara) değiyorsa o uç da uzar.
        static void Cep(OdaSekilKur o, bool uzatBas, bool uzatSon, params V2[] yolV)
        {
            var yol = new Vector2[yolV.Length]; for (int i = 0; i < yol.Length; i++) yol[i] = yolV[i];
            int n = yol.Length; float alan = 0f;
            for (int i = 0; i < n; i++) { var p = yol[i]; var q = yol[(i + 1) % n]; alan += p.x * q.y - q.x * p.y; }
            o.ccw = alan > 0f;
            if (Mathf.Abs(alan) < 1e-4f) { var u0 = (yol[n - 1] - yol[0]).normalized; o.ccw = Vector2.Dot(new Vector2(u0.y, -u0.x), (yol[0] + yol[n - 1]) / 2f) > 0f; } // tek kenar (pah): dışı oda merkezinin tersi
            if (uzatSon && n >= 2) { var kp = new Vector2[n + 1]; yol.CopyTo(kp, 0); kp[n] = new Vector2(o.rx, o.rz); o.cepler.Add(kp); } // köşeye açılan cep: taban köşeye kadar
            else o.cepler.Add(yol);
            const float T = 0.2f;
            for (int i = 0; i < n - 1; i++)
            {
                Vector2 p = yol[i], q = yol[i + 1], dv = q - p; float L = dv.magnitude; var u = dv / L; var dis = SkDisa(o, u);
                float e0 = i > 0 || uzatBas ? T : 0f, e1 = i < n - 2 || uzatSon ? T : 0f;
                bool arkaAdi = Mathf.Abs(u.x) >= Mathf.Abs(u.y);
                var mid = (p + q) / 2f + u * (e1 - e0) / 2f + dis * (T / 2f);
                var rot = SkYon(dis);
                var w = Kutu(o.kok, arkaAdi ? "DuvarArka" : "DuvarSag", new Vector3(L + e0 + e1, o.h, T), 0.02f, KM.Duz, arkaAdi ? o.renkA : o.renkS, new Vector3(mid.x, o.h / 2f, mid.y), true);
                w.transform.localRotation = rot;
                float k0 = e0 > 0f ? 0.03f : 0f, k1 = e1 > 0f ? 0.03f : 0f;
                var ic = (p + q) / 2f + u * (k1 - k0) / 2f;
                if (o.supVar)
                {
                    var sp = ic - dis * 0.02f;
                    Kutu(o.kok, "Supurgelik", new Vector3(L + k0 + k1, 0.09f, 0.04f), 0.05f, KM.Duz, o.supRenk, new Vector3(sp.x, 0.045f, sp.y), true).transform.localRotation = rot;
                }
                if (o.karo)
                {
                    var kp = ic - dis * 0.01f; var bp = ic - dis * 0.02f;
                    Kutu(o.kok, arkaAdi ? "KaroArka" : "KaroSag", new Vector3(L + k0 + k1, 1.2f, 0.02f), 0.02f, KM.Duz, o.karoRenk, new Vector3(kp.x, 0.6f, kp.y), false).transform.localRotation = rot;
                    Kutu(o.kok, arkaAdi ? "BordurArka" : "BordurSag", new Vector3(L + k0 + k1, 0.05f, 0.04f), 0.2f, KM.Duz, o.bordurRenk, new Vector3(bp.x, 1.23f, bp.y), false).transform.localRotation = rot;
                }
            }
            // zemin ve tavan uzantısı: yolun sınır kutusu, oda dikdörtgeninin dışında kalan parça(lar)
            float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
            foreach (var p in yol) { x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.y); z1 = Mathf.Max(z1, p.y); }
            x0 -= T; x1 += T; z0 -= T; z1 += T;
            bool disX = false, disZ = false;
            foreach (var p in yol) { if (p.x > o.rx + 0.05f) disX = true; if (p.y > o.rz + 0.05f && p.x < o.rx - 0.05f) disZ = true; }
            if (disX) CepTaban(o, Mathf.Max(x0, o.rx - 0.04f), x1, z0, z1);
            if (disZ) CepTaban(o, x0, disX ? o.rx - 0.04f : x1, Mathf.Max(z0, o.rz - 0.04f), z1);
        }

        static void CepTaban(OdaSekilKur o, float x0, float x1, float z0, float z1)
        {
            if (x1 - x0 < 0.02f || z1 - z0 < 0.02f) return;
            var m = new Vector3((x0 + x1) / 2f, 0f, (z0 + z1) / 2f); var boy = new Vector3(x1 - x0, 0.3f, z1 - z0);
            Kutu(o.kok, "Zemin", boy, 0.02f, KM.Duz, o.zeminRenk, new Vector3(m.x, -0.153f, m.z), true); // 3 mm alçak: ana zeminle üst üste binen şeritte titreşmesin
        }

        /// Kenarın iç yüzünde t oranındaki noktadan içeri (cep tarafına) 'iceri' metre.
        static V2 Ic(OdaSekilKur o, V2 p, V2 q, float t, float iceri)
        {
            Vector2 a = p, b = q; var u = (b - a).normalized; var r = Vector2.Lerp(a, b, t) - SkDisa(o, u) * iceri; return new V2(r.x, r.y);
        }

        static Transform KenarPivot(OdaSekilKur o, string ad, Vector2 p, Vector2 q)
        {
            var u = (q - p).normalized; var dis = SkDisa(o, u); var m = (p + q) / 2f;
            var t = Bos(ad, o.kok, new Vector3(m.x, 0f, m.y), 0); t.localRotation = SkYon(dis); return t; // yerel +z dışa, -z odaya
        }

        /// Kenarın ortasına pencere: cam + çerçeve + dış manzara (+ kayıt). Perde konmaz (cep yan duvarlarına taşmasın).
        static void CepPencere(OdaSekilKur o, V2 p, V2 q, float gen, float boy, float yOrta, string manzara, bool kayit = true)
        {
            var pv = KenarPivot(o, "SekilPencere", p, q);
            Kutu(pv, "Pencere", new Vector3(gen, boy, 0.08f), 0.08f, KM.Duz, new Color(0.62f, 0.85f, 0.96f), new Vector3(0, yOrta, -0.02f), false);
            Kutu(pv, "PencereCerceve", new Vector3(gen + 0.14f, boy + 0.14f, 0.05f), 0.06f, KM.Duz, Color.white, new Vector3(0, yOrta, 0.01f), false);
            Resim(pv, manzara, new Vector3(0, yOrta, -0.063f), new Vector2(gen, boy), false);
            if (!kayit) return;
            var beyaz = new Color(0.97f, 0.96f, 0.93f);
            Kutu(pv, "PencereKayitDik", new Vector3(0.05f, boy, 0.03f), 0.2f, KM.Duz, beyaz, new Vector3(0, yOrta, -0.075f), false);
            Kutu(pv, "PencereKayitYatay", new Vector3(gen, 0.05f, 0.03f), 0.2f, KM.Duz, beyaz, new Vector3(0, yOrta, -0.076f), false);
        }

        /// Pencere sediri (cumbanın yerleşik oturağı; mimari parça): ahşap gövde + minder.
        static void Sedir(OdaSekilKur o, V2 p, V2 q)
        {
            float L = ((Vector2)q - (Vector2)p).magnitude;
            var pv = KenarPivot(o, "SekilSedir", p, q);
            Kutu(pv, "SedirGovde", new Vector3(L - 0.04f, 0.42f, 0.38f), 0.08f, KM.Ahsap, SkAhsap, new Vector3(0, 0.21f, -0.19f), true);
            Kutu(pv, "SedirMinder", new Vector3(L - 0.1f, 0.08f, 0.34f), 0.3f, KM.Duz, SkMinder, new Vector3(0, 0.46f, -0.19f), true);
        }

        /// Pencerenin altına denizlik; üst yüzünün yüksekliğini döndürür.
        static float Denizlik(OdaSekilKur o, V2 p, V2 q, float y)
        {
            float L = ((Vector2)q - (Vector2)p).magnitude;
            var pv = KenarPivot(o, "SekilDenizlik", p, q);
            Kutu(pv, "Denizlik", new Vector3(L - 0.1f, 0.04f, 0.22f), 0.2f, KM.Duz, Color.white, new Vector3(0, y, -0.11f), false);
            return y + 0.02f;
        }

        /// Koridor kemeri: iki yan duvara yaslı ahşap ayak + üstte kiriş + köşe payandaları. Duvar açılmaz.
        static bool KoridorKemer(OdaSekilKur o, float z)
        {
            const float gen = 0.22f, ayak = 0.08f;
            var koyu = new Color(0.56f, 0.36f, 0.22f);
            foreach (int yon in new[] { -1, 1 })
            {
                float x = yon * (o.rx - ayak / 2f);
                Kutu(o.kok, "KemerAyak", new Vector3(ayak, o.h - 0.3f, gen), 0.1f, KM.Ahsap, koyu, new Vector3(x, (o.h - 0.3f) / 2f, z), true);
                var pay = Kutu(o.kok, "KemerPayanda", new Vector3(0.42f, 0.1f, gen - 0.04f), 0.15f, KM.Ahsap, koyu, new Vector3(yon * (o.rx - 0.2f), o.h - 0.46f, z), false);
                pay.transform.localEulerAngles = new Vector3(0, 0, yon * 45f);
            }
            Kutu(o.kok, "KemerKiris", new Vector3(o.rx * 2f, 0.26f, gen), 0.1f, KM.Ahsap, koyu, new Vector3(0, o.h - 0.17f, z), true);
            o.araliklar.Add(('S', z - gen / 2f, z + gen / 2f)); o.araliklar.Add(('L', z - gen / 2f, z + gen / 2f));
            return true;
        }

        /// Statik dekor (meta_ev_dekor / oda_yapilari FBX): çarpışmasız, Ignore Raycast, parça renkleri FBX malzemesinden, cam/su saydam.
        /// fbx: OdaSekil klasöründeki ad ya da tam yol. y: tabanın yüksekliği. aci: 0 → ön yüz -z (arka duvara yaslı), 90 → -x.
        static Transform SekilDekor(OdaSekilKur o, string fbx, V2 yer, float aci, float olcek = 1f, float y = 0f)
        {
            string yol = fbx.StartsWith("Assets/") ? fbx : OdaSekilModelYolu + fbx + ".fbx";
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (model == null) { Debug.LogError("[OdaSekli] model yok: " + yol); return null; }
            var dekor = o.kok.Find("SekilDekor") ?? Bos("SekilDekor", o.kok, Vector3.zero, 2);
            var ay = ArayuzAyarlari.Ornek;
            string kokAd = Path.GetFileNameWithoutExtension(yol).Replace("Hali", "Kilim"); // "Hali" adı halı oturtmasına girmesin
            var kok = Bos(kokAd, dekor, new Vector3(yer.x, y, yer.y), 2);
            kok.localEulerAngles = new Vector3(0, 180f + aci, 0); kok.localScale = Vector3.one * olcek;
            MeshRenderer enBuyuk = null; float hacim = 0f;
            var kokTers = model.transform.worldToLocalMatrix;
            // model ayak izinin ortası 'yer'e, tabanı y'ye gelsin (FBX pivotu ortada olmayabilir)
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
            var kaydir = ilk ? Vector3.zero : new Vector3(-mb.center.x, -mb.min.y, -mb.center.z);
            foreach (var mf in model.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var kaynak = mf.GetComponent<MeshRenderer>(); var km = kaynak != null ? kaynak.sharedMaterial : null;
                Color renk = km != null ? (km.HasProperty("_BaseColor") ? km.GetColor("_BaseColor") : km.color) : Color.white;
                string ad = mf.name.Replace("Hali", "Kilim"); int nok = ad.IndexOf('.'); if (nok >= 0) ad = ad.Substring(0, nok);
                bool saydam = ad.StartsWith("Cam") || ad == "Su";
                var g = new GameObject(ad) { layer = 2 }; g.transform.SetParent(kok, false);
                var m = kokTers * mf.transform.localToWorldMatrix;
                g.transform.localPosition = (Vector3)m.GetColumn(3) + kaydir; g.transform.localRotation = m.rotation; g.transform.localScale = m.lossyScale;
                g.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                var mr = g.AddComponent<MeshRenderer>();
                string kucuk = ad.ToLowerInvariant();
                mr.sharedMaterial = saydam ? ay.plastikSaydam : kucuk.Contains("ahsap") || kucuk.Contains("tahta") || kucuk.Contains("iskelet") || kucuk.Contains("deck") ? ay.ahsap : ay.plastik;
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = true;
                if (saydam) renk.a = ad == "Su" ? 0.75f : 0.32f;
                g.AddComponent<ModelRengi>().renk = renk;
                GameObjectUtility.SetStaticEditorFlags(g, StaticEditorFlags.BatchingStatic);
                var s = mf.sharedMesh.bounds.size; float h = s.x * s.y * s.z;
                if (!saydam && h > hacim) { hacim = h; enBuyuk = mr; }
            }
            if (enBuyuk != null) enBuyuk.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; // gölgeyi yalnız ana gövde verir
            return kok;
        }

        // ------------------------------------------------------------------ bölümlere dağıtım

        static void BolumSekilleriniBagla(StringBuilder sb)
        {
            var liste = BolumListesi.Ornek;
            if (liste == null) { sb.AppendLine("BolumListesi yok"); return; }
            sb.AppendLine("## Bölüm – şekil tablosu");
            var sinirOnbellek = new Dictionary<GameObject, Bounds>();
            var son = new Dictionary<string, char>();               // oda tipinin bir önceki bölümündeki şekil
            var sayac = new Dictionary<string, HashSet<char>>();
            int no = 0;
            foreach (var b in liste.bolumler)
            {
                no++;
                if (b == null || b.oda == null) continue;
                string oda = OdaTipi(b.oda.name);
                if (System.Array.IndexOf(OdaSekilOdalari, oda) < 0) { sb.AppendLine($"{no,2} {b.name}: oda tipi tanınmadı ({b.oda.name})"); continue; }
                var gerekce = new Dictionary<char, string>();
                bool Uygun(char s)
                {
                    if (s == 'A') return true;
                    if (!sekilBilgi.TryGetValue(oda + s, out var bi)) { gerekce[s] = "varyant yok"; return false; }
                    var g = SekilUygunluk(b, bi, sinirOnbellek); if (g != null) { gerekce[s] = g; return false; }
                    return true;
                }
                char istenen = OdaSekilTablosu.TryGetValue(b.name, out var t) ? t : 'A';
                son.TryGetValue(oda, out var once);
                char secim = 'A'; string not = "";
                if (istenen != 'A' && istenen != once && Uygun(istenen)) secim = istenen;
                else if (istenen != 'A')
                {
                    not = istenen == once ? $"{istenen} bir önceki {oda} bölümüyle aynı" : $"{istenen} yasak: {gerekce[istenen]}";
                    var sira = new[] { 'B', 'C', 'D' };
                    for (int i = 0; i < 3; i++)
                    {
                        char s = sira[(no + i) % 3];
                        if (s == istenen || s == once) continue;
                        if (Uygun(s)) { secim = s; not += $" → yedek {s}"; break; }
                    }
                    if (secim == 'A') not += " → A";
                }
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(secim == 'A' ? $"{PrefabKok}/Oda/{oda}.prefab" : $"{PrefabKok}/Oda/{oda}_{secim}.prefab");
                if (prefab != null && b.oda != prefab) { b.oda = prefab; EditorUtility.SetDirty(b); }
                son[oda] = secim;
                if (!sayac.TryGetValue(oda, out var hs)) sayac[oda] = hs = new HashSet<char>();
                hs.Add(secim);
                // bilgi: bu bölümde hangi şekiller uygundu
                var uygunlar = new StringBuilder();
                foreach (var s in new[] { 'B', 'C', 'D' }) uygunlar.Append(Uygun(s) ? s.ToString() : "-");
                sb.AppendLine($"{no,2} {b.name,-16} {oda,-10} şekil {secim}  (uygun: {uygunlar}){(not.Length > 0 ? "  · " + not : "")}");
                if (gerekce.Count > 0)
                {
                    var g = new StringBuilder();
                    foreach (var kv in gerekce) g.Append($" {kv.Key}: {kv.Value};");
                    sb.AppendLine("      yasak →" + g);
                }
            }
            sb.AppendLine();
            sb.AppendLine("## Oda tipi başına görülen şekiller");
            foreach (var oda in OdaSekilOdalari)
            {
                sayac.TryGetValue(oda, out var hs);
                var s = new StringBuilder(); foreach (var c in new[] { 'A', 'B', 'C', 'D' }) s.Append(hs != null && hs.Contains(c) ? c : '-');
                sb.AppendLine($"{oda,-10} {s}{(hs == null || hs.Count < 4 ? "  (dört şeklin hepsi yok)" : "")}");
            }
        }

        static string OdaTipi(string prefabAdi) { int i = prefabAdi.IndexOf('_'); return i > 0 ? prefabAdi.Substring(0, i) : prefabAdi; }

        static readonly string[] AsiliAdlar = { "Tablo", "Saat", "Cizelge", "Askisi", "Ayna", "Sigorta", "Priz", "Dugme", "Zil", "Interkom", "Raf", "Pencere", "Kapi", "Portmanto" };

        /// null: uygun. Değilse gerekçe. (1) Değiştirilen duvar aralığının ≤0,35 m önünde asılı ya da yüksek eşya/bölme; (2) cep tabanı
        /// bölüm kamerasından yeterince görünmüyor (kör nokta).
        static string SekilUygunluk(BolumVerisi b, OdaSekilKur bi, Dictionary<GameObject, Bounds> onbellek)
        {
            var perdeler = new List<Rect>(); // bölmeler (olcek'li kutular): kameradan cebi kapatabilir
            if (b.yerlesimler != null)
                foreach (var y in b.yerlesimler)
                {
                    if (y.prefab == null) continue;
                    Bounds yerel;
                    if (y.olcek != Vector3.zero) yerel = new Bounds(Vector3.zero, y.olcek);
                    else if (!onbellek.TryGetValue(y.prefab, out yerel)) onbellek[y.prefab] = yerel = PrefabSiniri(y.prefab);
                    // y ekseninde döndürülmüş kutunun yatay kapsamı
                    float r = y.aci * Mathf.Deg2Rad, cs = Mathf.Cos(r), sn = Mathf.Sin(r);
                    float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
                    for (int i = 0; i < 4; i++)
                    {
                        float x = (i & 1) == 0 ? yerel.min.x : yerel.max.x, z = (i & 2) == 0 ? yerel.min.z : yerel.max.z;
                        float wx = x * cs + z * sn, wz = -x * sn + z * cs;
                        minX = Mathf.Min(minX, wx); maxX = Mathf.Max(maxX, wx); minZ = Mathf.Min(minZ, wz); maxZ = Mathf.Max(maxZ, wz);
                    }
                    minX += y.konum.x; maxX += y.konum.x; minZ += y.konum.z; maxZ += y.konum.z;
                    float ust = y.konum.y + yerel.max.y;
                    if (y.olcek != Vector3.zero && ust > 1.2f) perdeler.Add(Rect.MinMaxRect(minX, minZ, maxX, maxZ));
                    string ad = y.prefab.name;
                    bool asili = y.konum.y > 0.95f; foreach (var a in AsiliAdlar) if (ad.Contains(a)) asili = true;
                    bool yuksek = ust > 1.2f || y.olcek != Vector3.zero;
                    if (!asili && !yuksek) continue;
                    foreach (var (d, a0, a1) in bi.araliklar)
                    {
                        float uzak, s0, s1;
                        if (d == 'S') { uzak = bi.rx - maxX; s0 = minZ; s1 = maxZ; }
                        else if (d == 'A') { uzak = bi.rz - maxZ; s0 = minX; s1 = maxX; }
                        else { uzak = minX + bi.rx; s0 = minZ; s1 = maxZ; }
                        if (uzak <= 0.35f && s1 > a0 - 0.1f && s0 < a1 + 0.1f) return $"{ad} {d}-duvarı önünde ({(asili ? "asılı" : "yüksek")})";
                    }
                }
            // kör nokta: cep tabanından örnek noktalar; kameradan ışın oda dikdörtgeninden açılan aralıktan çıkmalı
            if (bi.cepler.Count > 0)
            {
                var kam = new Vector2(b.kameraYeri.x, b.kameraYeri.z);
                int toplam = 0, gorunen = 0;
                foreach (var cep in bi.cepler)
                {
                    float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
                    foreach (var p in cep) { x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.y); z1 = Mathf.Max(z1, p.y); }
                    for (float x = x0 + 0.05f; x < x1; x += 0.1f)
                        for (float z = z0 + 0.05f; z < z1; z += 0.1f)
                        {
                            var q = new Vector2(x, z);
                            if (x <= bi.rx && z <= bi.rz) continue;                 // oda içi
                            if (!CokgenIcinde(cep, q) || KenaraUzaklik(cep, q) < 0.2f) continue;
                            toplam++;
                            if (Gorunur(bi, kam, q) && !Kesiyor(perdeler, kam, q)) gorunen++;
                        }
                }
                if (toplam > 0 && gorunen < toplam * 0.85f) return $"kör nokta (cep tabanının %{Mathf.RoundToInt(100f * gorunen / toplam)}'i görünüyor)";
            }
            return null;
        }

        static bool Gorunur(OdaSekilKur bi, Vector2 kam, Vector2 q)
        {
            var d = q - kam;
            float tx = d.x > 1e-4f ? (bi.rx - kam.x) / d.x : float.MaxValue, tz = d.y > 1e-4f ? (bi.rz - kam.y) / d.y : float.MaxValue;
            if (tx > 1f && tz > 1f) return true;
            bool sag = tx < tz; float t = Mathf.Min(tx, tz); var c = kam + d * t;
            foreach (var (dd, a, b) in bi.araliklar)
            {
                if (sag && dd == 'S' && c.y >= a - 0.02f && c.y <= b + 0.02f) return true;
                if (!sag && dd == 'A' && c.x >= a - 0.02f && c.x <= b + 0.02f) return true;
            }
            return false;
        }

        /// kam→q doğru parçası bölmelerden birinin içinden geçiyor mu (eksen hizalı kutu, dilim yöntemi).
        static bool Kesiyor(List<Rect> kutular, Vector2 a, Vector2 b)
        {
            var d = b - a;
            foreach (var r in kutular)
            {
                float t0 = 0f, t1 = 1f; bool kes = true;
                for (int e = 0; e < 2 && kes; e++)
                {
                    float p = e == 0 ? a.x : a.y, dd = e == 0 ? d.x : d.y, lo = e == 0 ? r.xMin : r.yMin, hi = e == 0 ? r.xMax : r.yMax;
                    if (Mathf.Abs(dd) < 1e-6f) { if (p < lo || p > hi) kes = false; continue; }
                    float u0 = (lo - p) / dd, u1 = (hi - p) / dd; if (u0 > u1) { var x = u0; u0 = u1; u1 = x; }
                    t0 = Mathf.Max(t0, u0); t1 = Mathf.Min(t1, u1); if (t0 > t1) kes = false;
                }
                if (kes) return true;
            }
            return false;
        }

        static bool CokgenIcinde(Vector2[] c, Vector2 p)
        {
            bool ic = false;
            for (int i = 0, j = c.Length - 1; i < c.Length; j = i++)
                if ((c[i].y > p.y) != (c[j].y > p.y) && p.x < (c[j].x - c[i].x) * (p.y - c[i].y) / (c[j].y - c[i].y) + c[i].x) ic = !ic;
            return ic;
        }

        static float KenaraUzaklik(Vector2[] yol, Vector2 p)
        {
            float en = float.MaxValue;
            for (int i = 0; i < yol.Length - 1; i++)
            {
                Vector2 a = yol[i], b = yol[i + 1], ab = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                en = Mathf.Min(en, (a + ab * t - p).magnitude);
            }
            return en;
        }

        static Bounds PrefabSiniri(GameObject prefab)
        {
            var kok = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(prefab));
            try
            {
                var b = SkSinir(kok.transform);
                return b;
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }
    }
}
