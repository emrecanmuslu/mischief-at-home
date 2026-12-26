using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Entegrasyon Aşama 2 (2026-12-18): küp birleşimi (Kutu3B) mobilya prefabının görselini gerçek FBX ile değiştirir.
    /// Kapak/çekmece/yuva/çarpıştırıcı gibi oynanış parçaları DOKUNULMAZ: yalnız Kutu3B'nin mesh ve renderer'ı kalkar (BoxCollider kalır).
    /// FBX ölçüsü eski görselin sınır kutusuna oturtulur (taban ve xz merkezi). Etkileşimli kapaklı mobilyalara uygulanmaz.
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Entegrasyon/Küp mobilyaları modele çevir")]
        public static string KutuModelDonustur()
        {
            var liste = new (string prefab, string klasor, string fbx, float aci, bool oturt)[] {
                ("KrdAyakkabilik", "mobilya_yenileme", "Mob_Ayakkabilik", 0f, false), ("BahceBanki", "mobilya_yenileme", "Mob_BahceBanki", 0f, false),
                ("Kuvet", "mobilya_yenileme", "Mob_KlasikKuvet", 90f, true), ("BahceKumHavuzu", "mobilya_yenileme", "Mob_BahceKumHavuzu", 0f, true),
                ("KediKulesi", "mobilya_yenileme", "Mob_KediKulesi", 0f, true) };
            var sb = new System.Text.StringBuilder();
            foreach (var (prefab, klasor, fbx, aci, oturt) in liste) sb.AppendLine(Donustur(prefab, klasor, fbx, aci, oturt));
            sb.AppendLine(AyakkabilikAyakkabilari()); // tezgah modelinde ayakkabı yok: rafa Blender ayakkabıları (2026-12-27)
            // duvar askılığı (mobil test 3: yeni model doğru ölçekte; eski kutu sınırına germe yok, modelin kendi yerinde: arka yüz duvarda)
            sb.AppendLine(Donustur("KrdPortmanto", "acilir_mobilyalar_revize", "Yapi_DuvarPortmanto", 0f, false, yerinde: true));
            // Aşama 2 kalan (2026-12-19, uret_kalan.py): Yuva altındaki işaretler kendiliğinden korunur.
            // Örtülü masada örtü (B3_Ortu onu söker/gizler, OrtuUst rengini okur) korunur; yalnız masa modele geçer.
            // Davul ve kapı zilinde model "Gorsel" altına konur (B1_Davul/B3_Zil onu PunchScale ile titretir).
            sb.AppendLine(Donustur("Raf", "mobilya_yenileme", "Mob_DuvarRafi", 0f, true));
            sb.AppendLine(Donustur("MtfDuvarRafi", "mobilya_yenileme", "Mob_MutfakDuvarRafi", 0f, true));
            sb.AppendLine(Donustur("BanyoRafi", "mobilya_yenileme", "Mob_BanyoRafi", 0f, true));
            sb.AppendLine(Donustur("HavluAskisi", "mobilya_yenileme", "Mob_HavluAskisi", 0f, true));
            sb.AppendLine(Donustur("CamasirSepeti", "mobilya_yenileme", "Mob_CamasirSepeti", 0f, true));
            sb.AppendLine(Donustur("BahceCamasirSepeti", "mobilya_yenileme", "Mob_BahceCamasirSepeti", 0f, true));
            sb.AppendLine(Donustur("B5_OyuncakSepeti", "mobilya_yenileme", "Mob_OyuncakSepeti", 0f, true));
            sb.AppendLine(Donustur("BahceCamasirIpi", "mobilya_yenileme", "Mob_CamasirIpi", 0f, true));
            sb.AppendLine(Donustur("B3_OrtuluMasa", "mobilya_yenileme", "Mob_OrtuluMasa", 0f, true, korunan: new[] { "Ortu" }));
            sb.AppendLine(Donustur("B1_Davul", "mobilya_yenileme", "Mob_Davul", 0f, true, ebeveyn: "Gorsel"));
            // kapı zili: duvara yaslı 10 x 16 x 3 cm zil plakası + basma düğmesi (eski sarkan borular yok; koordinatör incelemesi 2026-12-19);
            // eski kutunun yerine ortalanır, arkası duvarda (z 0). Duvarda 2,1 m: eskiden de çarpıştırıcısızdı.
            sb.AppendLine(Donustur("B3_KapiZili", "mobilya_yenileme", "Mob_KapiZili", 0f, false, ebeveyn: "Gorsel", carpismaEkle: false, merkez: new Vector3(0f, 0f, -0.015f)));
            sb.AppendLine(KumModelCarpisma());
            sb.AppendLine(KuvetSuyuSaydam());
            sb.AppendLine(CekmeceKilitleri());
            sb.AppendLine(KuvetIciniOturt());
            sb.AppendLine(OturmaNoktalariModele());
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }

        /// Oturma / sıçrama noktaları (mobil test 2, 2026-12-21: Seviye 2'de kedi kedi kulesinin havasına sıçrıyordu). Küpten modele
        /// geçişte model eski sınıra oturtuldu ama katları eski küplerle aynı yükseklikte değil (kule: alt kat 0,74 → 0,49, tepe 1,50 →
        /// 1,41). Yuva / KediBasamagi noktası ve hemen altındaki eski küp çarpıştırıcısı (üstü noktanın 2 cm yakınında, noktayı yatayda
        /// kapsayan) modelin o noktadaki üst yüzeyine taşınır. Model yüzeyi noktanın 25 cm üstünden aşağı ışınla, yalnız 45 cm içinde aranır.
        [MenuItem("Yaramaz/Entegrasyon/Oturma noktalarını modele oturt")]
        public static string OturmaNoktalariModele()
        {
            string orta = KuleOrtaKat();
            // yukari: ışının noktanın ne kadar üstünden başlayacağı (küvet ayrı: KuvetIciniOturt, model 2026-12-22'den beri içi oyuk)
            var liste = new (string prefab, string nokta, float yukari)[] {
                ("Mobilya/KediKulesi", "TepeYeri", 0.25f), ("Mobilya/KediKulesi", "AltKatUstu", 0.25f), ("Mobilya/Klozet", "KapakUstu", 0.25f),
                ("Esya/D3_Sezlong", "SezlongUstu", 0.25f), ("Esya/D2_MakyajMasasi", "MasaUstu", 0.25f), ("Esya/D2_KusYemligi", "YemYeri", 0.25f) };
            var sb = new System.Text.StringBuilder();
            foreach (var (prefab, nokta, yukari) in liste)
            {
                string yol = $"{PrefabKok}/{prefab}.prefab";
                if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) == null) { var bul = AssetDatabase.FindAssets(System.IO.Path.GetFileName(prefab) + " t:Prefab", new[] { PrefabKok }); if (bul.Length == 0) { sb.Append(prefab + ": yok  "); continue; } yol = AssetDatabase.GUIDToAssetPath(bul[0]); }
                var kok = PrefabUtility.LoadPrefabContents(yol);
                var gecici = new List<MeshCollider>();
                try
                {
                    var mdl = kok.transform.Find("Model"); Transform t = null;
                    foreach (var c in kok.GetComponentsInChildren<Transform>(true)) if (c.name == nokta) { t = c; break; }
                    if (mdl == null || t == null) { sb.Append($"{prefab}/{nokta}: model/nokta yok  "); continue; }
                    foreach (var mf in mdl.GetComponentsInChildren<MeshFilter>(true)) { if (mf.sharedMesh == null || mf.name == "Su") continue; var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; gecici.Add(mc); }
                    var q = t.position; float yuzey = float.MinValue;
                    foreach (var mc in gecici) if (mc.Raycast(new Ray(q + Vector3.up * yukari, Vector3.down), out var h, yukari + 0.45f) && h.point.y > yuzey) yuzey = h.point.y;
                    if (yuzey == float.MinValue || Mathf.Abs(yuzey - q.y) < 0.01f) { sb.Append($"{prefab}/{nokta}: değişmez  "); continue; }
                    float dy = yuzey - q.y; int nc = 0;
                    foreach (var bc in kok.GetComponentsInChildren<BoxCollider>(true))
                    {
                        if (bc.isTrigger) continue; var b = bc.bounds;
                        if (Mathf.Abs(b.max.y - q.y) > 0.02f || q.x < b.min.x - 0.01f || q.x > b.max.x + 0.01f || q.z < b.min.z - 0.01f || q.z > b.max.z + 0.01f) continue;
                        // bu çarpıştırıcı ve aynı katın üstündeki/altındaki küpler (ör. tepe tahtası + minder) birlikte iner
                        foreach (var bc2 in kok.GetComponentsInChildren<BoxCollider>(true))
                            if (!bc2.isTrigger && bc2.transform != kok.transform && bc2.transform.parent == bc.transform.parent && Mathf.Abs(bc2.bounds.center.y - b.center.y) < 0.08f && bc2.bounds.size.y < 0.15f && bc2.transform.GetComponentsInChildren<Collider>().Length == 1)
                            { bc2.transform.position += Vector3.up * dy; nc++; }
                        break;
                    }
                    t.position += Vector3.up * dy;
                    foreach (var mc in gecici) Object.DestroyImmediate(mc); gecici.Clear();
                    PrefabUtility.SaveAsPrefabAsset(kok, yol);
                    sb.Append($"{prefab}/{nokta}: {q.y:F3} → {yuzey:F3} ({nc} çarpıştırıcı)  ");
                }
                finally { foreach (var mc in gecici) if (mc != null) Object.DestroyImmediate(mc); PrefabUtility.UnloadPrefabContents(kok); }
            }
            return orta + "  " + sb.ToString();
        }

        /// Kedi kulesinin sağdaki orta katı (mobil test 3, 2026-12-22; kullanıcı: "kedi doğrudan en üste atlıyor"). Modelde 0,82 m'de
        /// sağa taşan bir kat var; eski küp düzeninde yoktu, kedi yerden 1,41 m'lik tepeye tek sıçrayışta çıkıyordu. Katın tepe
        /// tahtasının altında kalmayan dış ucuna "OrtaKatUstu" sıçrama noktası (KediBasamagi) konur: kedi önce oraya, sonra tepeye sıçrar.
        /// Nokta model yüzeyine ışınla oturtulur; varsa yeniden oturtulur.
        static string KuleOrtaKat()
        {
            string yol = $"{PrefabKok}/Mobilya/KediKulesi.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) == null) return "KediKulesi: yok";
            var kok = PrefabUtility.LoadPrefabContents(yol);
            var gecici = new List<MeshCollider>();
            try
            {
                var mdl = kok.transform.Find("Model"); if (mdl == null) return "KediKulesi: model yok";
                foreach (var mf in mdl.GetComponentsInChildren<MeshFilter>(true)) { if (mf.sharedMesh == null) continue; var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; gecici.Add(mc); }
                // dış uç: kök yerelinde (0,31; ?; -0,10) — tepe tahtası x ≤ 0,23'te biter, orta kat 0,38'e uzanır
                var yer = kok.transform.TransformPoint(new Vector3(0.31f, 1.15f, -0.10f)); float yuzey = float.MinValue;
                foreach (var mc in gecici) if (mc.Raycast(new Ray(yer, Vector3.down), out var h, 0.6f) && h.point.y > yuzey) yuzey = h.point.y;
                if (yuzey == float.MinValue) return "KediKulesi/OrtaKatUstu: kat bulunamadı";
                var t = kok.transform.Find("OrtaKatUstu");
                if (t == null) { t = new GameObject("OrtaKatUstu").transform; t.SetParent(kok.transform, false); t.gameObject.AddComponent<KediBasamagi>(); }
                t.position = new Vector3(yer.x, yuzey, yer.z);
                foreach (var mc in gecici) Object.DestroyImmediate(mc); gecici.Clear();
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
                return $"KediKulesi/OrtaKatUstu: {t.localPosition.y:F3}";
            }
            finally { foreach (var mc in gecici) if (mc != null) Object.DestroyImmediate(mc); PrefabUtility.UnloadPrefabContents(kok); }
        }

        /// Kilitli çekmecelerin kilit göbeği (mobil test 3, 2026-12-22, kullanıcı: "Seviye 8'deki beyaz dolabın üst çekmecesine kilit
        /// silindiri ve anahtar deliği"). Küpten modele geçişte KilitTak'ın pirinç plaka / delik küpleri silinmişti: anahtar deliği yuvası
        /// görünmez kalıyor, kilitli çekmece sıradan çekmeceden ayırt edilmiyordu. Kilidi (Kilit) olan her çekmecenin hareketli ön
        /// yüzüne Blender modeli (CekmeceKilidi: pirinç rozet, çıkık göbek, oyuk anahtar deliği) kulpun üstüne, kulp ile çekmece üst
        /// kenarının ortasına takılır; anahtar deliği yuvası kilidin önüne taşınır (anahtar tam delikte döner). Süs: çarpışmaz.
        [MenuItem("Yaramaz/Entegrasyon/Kilitli çekmecelere kilit tak")]
        public static string CekmeceKilitleri()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var g in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabKok }))
            {
                string yol = AssetDatabase.GUIDToAssetPath(g);
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
                bool var_ = false;
                foreach (var k in pf.GetComponentsInChildren<Kilit>(true)) if (k.delik != null && k.delik.transform.parent != null && k.delik.transform.parent.name.StartsWith("Cekmece_")) var_ = true;
                if (!var_) continue;
                var kok = PrefabUtility.LoadPrefabContents(yol);
                try
                {
                    foreach (var k in kok.GetComponentsInChildren<Kilit>(true))
                    {
                        if (k.delik == null) continue;
                        var on = k.delik.transform.parent; if (on == null || !on.name.StartsWith("Cekmece_")) continue;
                        var eski = on.Find("CekmeceKilidi"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
                        var onR = on.GetComponent<MeshRenderer>(); var kulp = on.Find(on.name + "_Kulp");
                        if (onR == null || kulp == null || !kulp.TryGetComponent<MeshRenderer>(out var kulpR)) { sb.Append($"{pf.name}: ön/kulp yok  "); continue; }
                        // ön yüz ve kulp sınırları prefab kökünün uzayında (çekmece parçası FBX düğümü: dönük ve ölçekli)
                        Bounds onB = Yerel(kok.transform, onR.bounds), kulpB = Yerel(kok.transform, kulpR.bounds);
                        var yer = new Vector3(kulpB.center.x, (kulpB.max.y + onB.max.y) * 0.5f, onB.min.z);
                        var tutucu = new GameObject("CekmeceKilidi").transform; tutucu.SetParent(kok.transform, false); tutucu.localPosition = yer;
                        tutucu.SetParent(on, true); // çekmeceyle birlikte açılır; dünya ölçeği 1, önü -z
                        var mdl = ModelEkle(tutucu, "CekmeceKilidi", Vector3.zero, 0f, 1f, MP("Rozet", Pirinc), MP("Gobek", Pirinc * 0.92f), MD("Delik", new Color(0.10f, 0.08f, 0.06f)));
                        foreach (var r in mdl.GetComponentsInChildren<MeshRenderer>()) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        k.delik.transform.position = kok.transform.TransformPoint(yer + new Vector3(0, 0, -0.02f));
                        sb.Append($"{pf.name}/{on.name}: kilit y {yer.y:F3}  ");
                    }
                    PrefabUtility.SaveAsPrefabAsset(kok, yol);
                }
                finally { PrefabUtility.UnloadPrefabContents(kok); }
            }
            return sb.ToString();

            static Bounds Yerel(Transform t, Bounds d)
            {
                var c = d.center; var e = d.extents; Bounds r = default; bool ilk = true;
                for (int i = 0; i < 8; i++)
                {
                    var p = t.InverseTransformPoint(c + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z));
                    if (ilk) { r = new Bounds(p, Vector3.zero); ilk = false; } else r.Encapsulate(p);
                }
                return r;
            }
        }

        /// Oyuk küvet (mobil test 3, 2026-12-22, kullanıcı: "suya gerek yoksa küvet boş, eşyalar küvetin tabanında"). Eski klasik küvet
        /// modeli dolu bloktu (üstü 0,46 m); yeni model içi oyuk, iç tabanı ~0,12 m. İç yuva (IcYeri) ve taban çarpıştırıcısı modelin iç
        /// tabanına iner (aşağı ışın), dört kenar çarpıştırıcısı modelin bordür yüksekliğine kısalır: eşya içeride dibe oturur, kenarın
        /// üstünde havada durmaz.
        [MenuItem("Yaramaz/Entegrasyon/Küvet içini modele oturt")]
        public static string KuvetIciniOturt()
        {
            string yol = $"{PrefabKok}/Mobilya/Kuvet.prefab";
            var kok = PrefabUtility.LoadPrefabContents(yol);
            var gecici = new List<MeshCollider>();
            try
            {
                var mdl = kok.transform.Find("Model"); var govde = mdl != null ? mdl.Find("Kuvet") : null; var ic = kok.transform.Find("IcYeri");
                if (govde == null || ic == null) return "Kuvet: HATA model/IcYeri yok";
                var mc = govde.gameObject.AddComponent<MeshCollider>(); gecici.Add(mc);
                Physics.SyncTransforms();
                var bas = kok.transform.TransformPoint(new Vector3(0, 1.2f, 0));
                if (!mc.Raycast(new Ray(bas, -kok.transform.up), out var hit, 2f)) return "Kuvet: HATA iç taban bulunamadı";
                float taban = kok.transform.InverseTransformPoint(hit.point).y;
                float ust = KokYerel(kok.transform, govde.GetComponent<MeshRenderer>().bounds).max.y;
                ic.localPosition = new Vector3(ic.localPosition.x, taban + 0.004f, ic.localPosition.z);
                var t = kok.transform.Find("Taban"); if (t != null) t.localPosition = new Vector3(t.localPosition.x, taban - 0.05f, t.localPosition.z);
                foreach (var ad in new[] { "KenarSol", "KenarSag", "KenarOn", "KenarArka" })
                {
                    var k = kok.transform.Find(ad); if (k == null || !k.TryGetComponent<BoxCollider>(out var bc)) continue;
                    k.localPosition = new Vector3(k.localPosition.x, ust * 0.5f, k.localPosition.z); bc.size = new Vector3(bc.size.x, ust, bc.size.z);
                }
                foreach (var g in gecici) Object.DestroyImmediate(g); gecici.Clear();
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
                return $"Kuvet: iç taban {taban:F3}, bordür {ust:F3}";
            }
            finally { foreach (var g in gecici) if (g != null) Object.DestroyImmediate(g); PrefabUtility.UnloadPrefabContents(kok); }
        }

        /// Küvet suyu. Mobil test 2 (2026-12-21): dipteki eşyalar opak suyun altında görünmüyordu → kendi malzemesi (alfa 0,42,
        /// parlaklık 0,85). Mobil test 3 (2026-12-22, kullanıcı): o malzeme suyu yeniden boyamış / donuk göstermişti → su eski
        /// görünümüne döner: ortak PlastikSaydam malzemesi (malzeme kopyası yok), modelin kendi rengi, yalnız hafif saydam (alfa 0,72;
        /// spa havuzunun ilk değeri 0,75). Suya gerek olmayan bölümde küvet boştur (yerleşim durumu "gizle=Su"), eşyalar iç tabanda.
        [MenuItem("Yaramaz/Entegrasyon/Küvet suyunu saydam yap")]
        public static string KuvetSuyuSaydam()
        {
            const float SuAlfa = 0.72f;
            var sb = new System.Text.StringBuilder(); var ay = ArayuzAyarlari.Ornek;
            foreach (var yol in new[] { $"{PrefabKok}/Mobilya/Kuvet.prefab", $"{PrefabKok}/Esya/D3_Kuvet.prefab", $"{PrefabKok}/Mobilya/SekilYapi_SpaKuvetPlatform.prefab" })
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) == null) continue;
                var kok = PrefabUtility.LoadPrefabContents(yol);
                try
                {
                    int n = 0;
                    foreach (var r in kok.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (r.name != "Su" || r.sharedMaterial == null) continue;
                        r.sharedMaterial = ay.plastikSaydam; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; n++;
                        // oyunda ModelRengi rengi malzemenin renk eşine yazar: alfa orada
                        if (r.TryGetComponent<ModelRengi>(out var mr)) { var rk = mr.renk; rk.a = SuAlfa; mr.renk = rk; }
                    }
                    if (n > 0) PrefabUtility.SaveAsPrefabAsset(kok, yol);
                    sb.Append($"{System.IO.Path.GetFileNameWithoutExtension(yol)}: {n} su  ");
                }
                finally { PrefabUtility.UnloadPrefabContents(kok); }
            }
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }

        /// Kum havuzunun kumu (mobil test 2, 2026-12-21: Seviye 9'da kürek ve kova kuma gömülü görünüyordu). Küpten modele geçişte eski
        /// "Kum" kutu çarpıştırıcısı (üstü 0,11 m) kaldı; modelin kumu ise 0,141 m'de, tümsekleri 0,22 m'ye çıkar. Fizikli oyuncaklar eski
        /// kutuya oturup görsel kumun içinde kalıyordu. Kutu çarpıştırıcı yerine modelin kum ağından MeshCollider kurulur (tümsekler dahil),
        /// kum yuvası düz kum yüzeyine çıkar.
        [MenuItem("Yaramaz/Entegrasyon/Kum havuzu: kum çarpıştırıcısını modele oturt")]
        public static string KumModelCarpisma()
        {
            // bölüm açılırken yol haritası (RuntimeNavMeshBuilder) çarpıştırıcı ağını okur: oyuncu derlemesinde ağ okunabilir olmalı
            if (AssetImporter.GetAtPath(EsyaModelYolu + "Mob_BahceKumHavuzu.fbx") is ModelImporter mi && !mi.isReadable) { mi.isReadable = true; mi.SaveAndReimport(); }
            string yol = $"{PrefabKok}/Mobilya/BahceKumHavuzu.prefab";
            var kok = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                var mdl = kok.transform.Find("Model"); var kumAg = mdl != null ? mdl.Find("Kum") : null;
                var mf = kumAg != null ? kumAg.GetComponent<MeshFilter>() : null;
                if (mf == null || mf.sharedMesh == null) return "BahceKumHavuzu: HATA model kumu yok";
                var eski = kok.transform.Find("Kum"); var kutu = eski != null ? eski.GetComponent<BoxCollider>() : null;
                if (kutu != null) Object.DestroyImmediate(kutu);
                var mc = kumAg.GetComponent<MeshCollider>(); if (mc == null) mc = kumAg.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
                // düz kum yüzeyi: köşeye yakın bir noktadan aşağı ışın
                float yuzey = 0.141f;
                if (mc.Raycast(new Ray(kok.transform.TransformPoint(new Vector3(-0.4f, 2f, -0.35f)), Vector3.down), out var h, 3f)) yuzey = kok.transform.InverseTransformPoint(h.point).y;
                var yuva = kok.transform.Find("KumYeri"); if (yuva != null) yuva.localPosition = new Vector3(yuva.localPosition.x, yuzey, yuva.localPosition.z);
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
                return $"BahceKumHavuzu: kum MeshCollider, yuva {yuzey:F3}";
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        /// korunan: bu adlı çocuklar (ve altları) dokunulmaz, sınıra katılmaz (oynanışta kullanılan küp görseller).
        /// Yuva altındaki küpler (ipucu işareti) her zaman korunur. ebeveyn: model bu çocuğun altına konur ve yalnız onun altındaki
        /// görseller değişir (görseli titreten bileşenler için). carpismaEkle: eski görselde çarpıştırıcı yoksa kutu çarpıştırıcı eklensin mi.
        /// merkez: verilirse model eski sınıra oturtulmaz, sınır kutusunun merkezi köke göre bu noktaya konur (biçimi değişen eşya).
        static string Donustur(string prefab, string klasor, string fbx, float aci, bool oturt, string[] korunan = null, string ebeveyn = null, bool carpismaEkle = true, Vector3? merkez = null, bool yerinde = false)
        {
            string hedef = EsyaModelYolu + fbx + ".fbx";
            if (!File.Exists(hedef))
            {
                File.Copy($"Araclar/Blender/{klasor}/{fbx}.fbx", hedef);
                AssetDatabase.ImportAsset(hedef);
            }
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(hedef);
            string yol = $"{PrefabKok}/Mobilya/{prefab}.prefab";
            var kok = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                var hedefKok = ebeveyn == null ? kok.transform : kok.transform.Find(ebeveyn);
                if (hedefKok == null) return prefab + ": HATA ebeveyn yok " + ebeveyn;
                if (hedefKok.Find("Model") != null) return prefab + ": zaten model";
                var kutular = new List<MonoBehaviour>();
                foreach (var k in hedefKok.GetComponentsInChildren<Kutu3B>(true)) if (!Korunur(kok.transform, k.transform, korunan)) kutular.Add(k);
                foreach (var k in hedefKok.GetComponentsInChildren<Canak3B>(true)) if (!Korunur(kok.transform, k.transform, korunan)) kutular.Add(k);
                if (kutular.Count == 0) return prefab + ": Kutu3B yok";
                Bounds eski = default; bool ilk = true; bool carpisma = false;
                foreach (var k in kutular)
                {
                    var mr = k.GetComponent<MeshRenderer>(); if (mr == null) continue;
                    var b = KokYerel(kok.transform, mr.bounds);
                    if (ilk) { eski = b; ilk = false; } else eski.Encapsulate(b);
                    if (k.GetComponent<Collider>() != null) carpisma = true;
                }
                if (kok.GetComponent<Collider>() != null || !carpismaEkle) carpisma = true; // kökte gövde çarpıştırıcısı var (davul) ya da istenmiyor
                // FBX parça renkleri kendi malzemelerinden
                var boya = new List<(string, Color, Kutu3B.Malzeme)>();
                foreach (var mr in model.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var m = mr.sharedMaterial; Color c = Color.white;
                    if (m != null) c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
                    string ad = mr.name; int n = ad.IndexOf('.'); if (n >= 0) ad = ad.Substring(0, n);
                    boya.Add((ad, c, ad.ToLower().Contains("ahsap") || ad.ToLower().Contains("tahta") ? Kutu3B.Malzeme.Ahsap : Kutu3B.Malzeme.Plastik));
                }
                foreach (var k in kutular)
                {
                    var go = k.gameObject;
                    foreach (var t in new System.Type[] { typeof(Kutu3B), typeof(Canak3B), typeof(MeshRenderer), typeof(MeshFilter) } /* Kutu3B/Canak3B önce: MeshRenderer'a bağımlı */)
                    { var c = go.GetComponent(t); if (c != null) Object.DestroyImmediate(c); }
                }
                var mdl = ModelEkle(hedefKok, fbx, Vector3.zero, aci, 1f, boya.ToArray());
                Bounds yeni = ModelSinir(kok.transform, mdl);
                if (oturt) // eski sınır kutusuna eksen eksen oturt (hafif esnetme; çapalar/yuvalar eski yerinde kalsın)
                {
                    mdl.localScale = new Vector3(eski.size.x / yeni.size.x, eski.size.y / yeni.size.y, eski.size.z / yeni.size.z);
                    yeni = ModelSinir(kok.transform, mdl);
                }
                var fark = yerinde ? Vector3.zero : merkez.HasValue ? merkez.Value - yeni.center : new Vector3(eski.center.x - yeni.center.x, eski.min.y - yeni.min.y, eski.center.z - yeni.center.z);
                mdl.position += kok.transform.TransformVector(fark);
                if (!carpisma) KutuCarpisma(kok.transform, "Carpisma", eski.center, eski.size);
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
                return $"{prefab}: eski {eski.size:F2} yeni {yeni.size:F2} {(carpisma ? "" : "(çarpıştırıcı eklendi)")}";
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        /// Küp görsel oynanışta mı: korunan adlı bir atanın altında ya da bir Yuva'nın altında (ipucu işareti).
        static bool Korunur(Transform kok, Transform t, string[] korunan)
        {
            for (var q = t; q != null && q != kok; q = q.parent)
            {
                if (korunan != null && System.Array.IndexOf(korunan, q.name) >= 0) return true;
                if (q.GetComponent<Yuva>() != null) return true;
            }
            return false;
        }

        static Bounds ModelSinir(Transform kok, Transform mdl)
        {
            Bounds r = default; bool ilk = true;
            foreach (var mr in mdl.GetComponentsInChildren<MeshRenderer>())
            { var b = KokYerel(kok, mr.bounds); if (ilk) { r = b; ilk = false; } else r.Encapsulate(b); }
            return r;
        }

        static Bounds KokYerel(Transform kok, Bounds dunya)
        {
            var c = dunya.center; var e = dunya.extents; Bounds r = default; bool ilk = true;
            for (int i = 0; i < 8; i++)
            {
                var p = kok.InverseTransformPoint(c + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z));
                if (ilk) { r = new Bounds(p, Vector3.zero); ilk = false; } else r.Encapsulate(p);
            }
            return r;
        }
    }
}
