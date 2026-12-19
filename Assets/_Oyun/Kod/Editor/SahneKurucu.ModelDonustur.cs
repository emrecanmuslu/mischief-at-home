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
                ("KediKulesi", "mobilya_yenileme", "Mob_KediKulesi", 0f, true),
                ("KrdPortmanto", "acilir_mobilyalar_revize", "Yapi_DuvarPortmanto", 0f, true) };
            var sb = new System.Text.StringBuilder();
            foreach (var (prefab, klasor, fbx, aci, oturt) in liste) sb.AppendLine(Donustur(prefab, klasor, fbx, aci, oturt));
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
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }

        /// korunan: bu adlı çocuklar (ve altları) dokunulmaz, sınıra katılmaz (oynanışta kullanılan küp görseller).
        /// Yuva altındaki küpler (ipucu işareti) her zaman korunur. ebeveyn: model bu çocuğun altına konur ve yalnız onun altındaki
        /// görseller değişir (görseli titreten bileşenler için). carpismaEkle: eski görselde çarpıştırıcı yoksa kutu çarpıştırıcı eklensin mi.
        /// merkez: verilirse model eski sınıra oturtulmaz, sınır kutusunun merkezi köke göre bu noktaya konur (biçimi değişen eşya).
        static string Donustur(string prefab, string klasor, string fbx, float aci, bool oturt, string[] korunan = null, string ebeveyn = null, bool carpismaEkle = true, Vector3? merkez = null)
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
                var fark = merkez.HasValue ? merkez.Value - yeni.center : new Vector3(eski.center.x - yeni.center.x, eski.min.y - yeni.min.y, eski.center.z - yeni.center.z);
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
