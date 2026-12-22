using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Gerçek kapılar (mobil test 3, 2026-12-22; kullanıcı: "bütün odalarda gerçek kapı"): kasa + pervaz + eşik, derinliği olan
    /// kanat, kol/rozet, menteşeler ve duvarda gerçek kapı boşluğu. Modeller Araclar/Blender/mobil3/uret_kapilar.py
    /// (ENTEGRASYON.md): kök zeminde, boşluğun ortasında, duvarın orta düzleminde; kanadın orijini menteşe ekseninde.
    /// Hiyerarşi: "Kapi" (kök; oda şekli kapı önünü bundan okur) > "KapiKasa", "Menteseler", "KapiKanat" (menteşe pivotu, dönüşsüz)
    /// > "KapiYuz" (kanat) + "KapiPano", "KapiKolu", "KapiKilit", "KapiCam", "KapiDurbunu", "KapiTekmelik". Kanat yerel +y
    /// dönüşüyle (pozitif açı) odanın içine açılır (aynalı kökte de). AnneGelisi "KapiKanat"ı döndürür; tema rengi "KapiYuz"a.
    /// Kökte duvar kalınlığında görünmez bir kutu çarpıştırıcı boşluğu kapatır (eşya ve fizik boşluktan kaçmaz).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Color KapiKasaRengi = new(0.95f, 0.92f, 0.86f), KapiMetal = new(0.78f, 0.74f, 0.66f), KapiKoyu = new(0.22f, 0.18f, 0.16f);
        static readonly Color IcKapiRengi = new(0.95f, 0.93f, 0.88f), DisKapiRengi = new(0.56f, 0.34f, 0.22f), KapiCamRengi = new(0.80f, 0.90f, 0.92f, 0.35f);
        static readonly Color KapiTekmelikRengi = new(0.62f, 0.52f, 0.36f); // eskimiş pirinç (parlak sarı değil)
        static readonly string[] KanatParcalari = { "KapiPano", "KapiCam", "KapiKolu", "KapiKilit", "KapiDurbunu", "KapiTekmelik" };

        /// Kapı modelinin kanat ölçüleri (boşluk = kanat + 2 x 0,028; yükseklik + 0,028).
        static (float gen, float yuk) KapiOlcu(string model) => model switch
        {
            "Kapi_Ic_082" => (0.82f, 2.0f),
            "Kapi_Ic_085" => (0.85f, 2.0f),
            "Kapi_Dis_095" => (0.95f, 2.05f),
            "Kapi_Dis_088_Bahce" => (0.88f, 2.03f),
            _ => (0.82f, 2.0f),
        };

        /// Duvar adı ve kapının odaya bakan açısı: 'A' arka (+z), 'S' sağ (+x), 'L' sol (-x), 'O' ön (-z).
        static string DuvarAdi(char d) => d == 'S' ? "DuvarSag" : d == 'A' ? "DuvarArka" : d == 'L' ? "DuvarSol" : "DuvarOn";
        static float DuvarAcisi(char d) => d == 'A' ? 0f : d == 'S' ? 90f : d == 'O' ? 180f : -90f;

        /// Odaya gerçek kapı takar: duvarda boşluk açar, modeli kurar, kanadı menteşe pivotuna toplar.
        /// boyunca: boşluk ortasının duvar boyuncaki koordinatı (sağ/sol duvarda z, arka/ön duvarda x).
        /// aynala: menteşe sağda (model menteşesi solda; kök x ölçeği -1). Dönen: kök; mentese: kanat pivotu.
        static Transform KapiTak(Transform oda, string model, char duvar, float boyunca, bool aynala, Color kanatRengi, out Transform mentese, bool bosluk = true, float duvarOrta = float.NaN, bool kapat = true, float taban = 0f)
        {
            mentese = null;
            var (gen, yuk) = KapiOlcu(model);
            float bG = gen + 0.056f, bY = yuk + 0.028f;
            // duvarın orta düzlemi (duvar parçasının konumundan)
            var dt = oda.Find(DuvarAdi(duvar));
            float orta = duvarOrta;
            if (float.IsNaN(orta)) orta = dt == null ? 0f : duvar == 'S' || duvar == 'L' ? dt.localPosition.x : dt.localPosition.z;
            if (bosluk) { DuvarBoslugu(oda, duvar, boyunca, bG, bY); BosluktaTemizle(oda, duvar, boyunca, bG + 0.13f, bY + 0.08f); } // pervaz boşluktan ~6,3 cm taşar
            var yer = duvar == 'S' || duvar == 'L' ? new Vector3(orta, taban, boyunca) : new Vector3(boyunca, taban, orta);
            var k = ModelEkle(oda, model, yer, DuvarAcisi(duvar), 1f,
                MD("KapiKasa", KapiKasaRengi), ("Menteseler", KapiMetal, KM.Plastik), MD("Kapi", kanatRengi), MD("KapiPano", kanatRengi * 0.9f),
                ("KapiKolu", Pirinc, KM.Plastik), MD("KapiKilit", KapiKoyu), ("KapiCam", KapiCamRengi, KM.Ozel), ("KapiDurbunu", Pirinc, KM.Plastik),
                ("KapiTekmelik", KapiTekmelikRengi, KM.Plastik));
            if (k == null) return null;
            k.name = "Kapi";
            if (aynala) { var s = k.localScale; s.x = -s.x; k.localScale = s; }
            var yuz = k.Find("Kapi");
            if (yuz != null)
            {
                yuz.name = "KapiYuz";
                mentese = new GameObject("KapiKanat").transform; mentese.SetParent(k, false);
                mentese.position = yuz.position; mentese.rotation = k.rotation;
                yuz.SetParent(mentese, true);
                foreach (var ad in KanatParcalari)
                {
                    var p = k.Find(ad);
                    if (p != null) p.SetParent(mentese, true);
                }
            }
            // boşluğu kapatan görünmez kutu (eski dolu duvarın yerine; eşya ve fizik boşluktan dışarı kaçmaz)
            if (kapat)
            {
                var bc = k.gameObject.AddComponent<BoxCollider>();
                bc.center = new Vector3(0f, bY / 2f, 0f); bc.size = new Vector3(bG, bY, 0.3f);
            }
            return k;
        }

        /// Duvarda kapı boşluğu: boşluğun düştüğü duvar parçası ikiye kesilir, üstüne lento parçası eklenir (adı aynı; tema boyar).
        /// Lento sona eklenir: oda şekli kurucusu duvarın yüksekliğini ilk aynı adlı parçadan okur.
        static void DuvarBoslugu(Transform oda, char duvar, float merkez, float gen, float yuk)
        {
            string ad = DuvarAdi(duvar); bool zBoyu = duvar == 'S' || duvar == 'L';
            float a = merkez - gen / 2f, b = merkez + gen / 2f;
            foreach (Transform c in oda)
            {
                if (c.name != ad || !c.TryGetComponent<Kutu3B>(out var k)) continue;
                var p = c.localPosition; var s = k.boyut;
                float cc = zBoyu ? p.z : p.x, L = zBoyu ? s.z : s.x;
                if (b <= cc - L / 2f || a >= cc + L / 2f) continue;
                float h = s.y, y0 = p.y - h / 2f;
                if (yuk < h - 0.01f)
                {
                    var lb = zBoyu ? new Vector3(s.x, h - yuk, gen) : new Vector3(gen, h - yuk, s.z);
                    var lp = zBoyu ? new Vector3(p.x, y0 + yuk + (h - yuk) / 2f, merkez) : new Vector3(merkez, y0 + yuk + (h - yuk) / 2f, p.z);
                    var lento = Kutu(oda, ad, lb, k.kose, k.malzeme, k.renk, lp, k.golgeVer);
                    if (k.carpisma) { lento.carpisma = true; lento.Kur(); }
                    lento.transform.SetAsLastSibling();
                }
                KutuKes(k, zBoyu, a, b);
                return;
            }
            Debug.LogWarning($"[Kapı] {oda.name}: {ad} üzerinde {merkez:F2} boşluğu için duvar parçası yok");
        }

        /// Duvar yüzündeki parçalar (süpürgelik, fayans, bordür, derz, lambri...) kapı boşluğunda kesilir ya da kaldırılır:
        /// duvar boyunca uzananlar ikiye kesilir, boşluğun içinde kalan küçükler silinir (eşiğin/boşluğun içinde asılı kalmasın).
        static void BosluktaTemizle(Transform oda, char duvar, float merkez, float gen, float yuk)
        {
            bool zBoyu = duvar == 'S' || duvar == 'L';
            var dt = oda.Find(DuvarAdi(duvar)); if (dt == null || !dt.TryGetComponent<Kutu3B>(out var dk)) return;
            float yuz = zBoyu ? dt.localPosition.x : dt.localPosition.z, kal = (zBoyu ? dk.boyut.x : dk.boyut.z) / 2f;
            float ic = duvar == 'S' || duvar == 'A' ? yuz - kal : yuz + kal; // duvarın oda yüzü
            float a = merkez - gen / 2f, b = merkez + gen / 2f;
            var kes = new System.Collections.Generic.List<Kutu3B>(); var sil = new System.Collections.Generic.List<GameObject>();
            foreach (Transform c in oda)
            {
                string ad = c.name;
                if (ad.StartsWith("Duvar") || ad == "Kapi" || ad == "Zemin" || ad == "Tavan" || !c.TryGetComponent<Kutu3B>(out var k)) continue;
                var p = c.localPosition; var s = k.boyut;
                float n = zBoyu ? p.x : p.z, nK = (zBoyu ? s.x : s.z) / 2f;
                if (nK > 0.15f || Mathf.Abs(n - ic) > nK + 0.06f) continue; // duvar yüzünde değil (ya da duvara dik uzanan zemin derzi gibi)
                float cc = zBoyu ? p.z : p.x, L = (zBoyu ? s.z : s.x) / 2f;
                if (cc + L <= a + 0.002f || cc - L >= b - 0.002f) continue;  // boşluğun dışında
                if (p.y - s.y / 2f >= yuk) continue;                         // boşluğun üstünde (lentoda)
                if (cc - L < a - 0.01f || cc + L > b + 0.01f) kes.Add(k); else sil.Add(c.gameObject);
            }
            foreach (var g in sil) Object.DestroyImmediate(g);
            foreach (var k in kes) KutuKes(k, zBoyu, a, b);
        }
    }
}
