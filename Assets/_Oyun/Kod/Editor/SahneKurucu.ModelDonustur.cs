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
            var liste = new (string prefab, string klasor, string fbx)[] {
                ("KrdPortmanto", "oda_yapilari", "Yapi_Portmanto"), ("Kuvet", "mobilya_yenileme", "Mob_KlasikKuvet"),
                ("BahceBanki", "mobilya_yenileme", "Mob_BahceBanki"), ("BahceKumHavuzu", "mobilya_yenileme", "Mob_BahceKumHavuzu"),
                ("KrdAyakkabilik", "mobilya_yenileme", "Mob_Ayakkabilik"), ("KediKulesi", "mobilya_yenileme", "Mob_KediKulesi") };
            var sb = new System.Text.StringBuilder();
            foreach (var (prefab, klasor, fbx) in liste) sb.AppendLine(Donustur(prefab, klasor, fbx));
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }

        static string Donustur(string prefab, string klasor, string fbx)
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
                if (kok.transform.Find("Model") != null) return prefab + ": zaten model";
                var kutular = kok.GetComponentsInChildren<Kutu3B>(true);
                if (kutular.Length == 0) return prefab + ": Kutu3B yok";
                Bounds eski = default; bool ilk = true; bool carpisma = false;
                foreach (var k in kutular)
                {
                    var mr = k.GetComponent<MeshRenderer>(); if (mr == null) continue;
                    var b = KokYerel(kok.transform, mr.bounds);
                    if (ilk) { eski = b; ilk = false; } else eski.Encapsulate(b);
                    if (k.GetComponent<Collider>() != null) carpisma = true;
                }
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
                    foreach (var t in new System.Type[] { typeof(MeshRenderer), typeof(MeshFilter), typeof(Kutu3B) })
                    { var c = k.GetComponent(t); if (c != null) Object.DestroyImmediate(c); }
                }
                var mdl = ModelEkle(kok.transform, fbx, Vector3.zero, 0f, 1f, boya.ToArray());
                Bounds yeni = default; bool y0 = true;
                foreach (var mr in mdl.GetComponentsInChildren<MeshRenderer>())
                { var b = KokYerel(kok.transform, mr.bounds); if (y0) { yeni = b; y0 = false; } else yeni.Encapsulate(b); }
                mdl.localPosition = new Vector3(eski.center.x - yeni.center.x, eski.min.y - yeni.min.y, eski.center.z - yeni.center.z);
                if (!carpisma) KutuCarpisma(kok.transform, "Carpisma", eski.center, eski.size);
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
                return $"{prefab}: eski {eski.size:F2} yeni {yeni.size:F2} {(carpisma ? "" : "(çarpıştırıcı eklendi)")}";
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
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
