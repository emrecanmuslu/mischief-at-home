using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Gece denetimi 2 (2026-12-28) prefabları: fincan kulesi tekrarını kıran üç denge eşyası (üç katlı pasta S110, reçel kavanozu
    /// kulesi S105, dondurma tepsisi S117; Araclar/Blender/dunya3/uret_d3_gece2.py) ve S82'nin sarı limonata sebili (musluğunda
    /// kurdele; kesilmeden dolum açılmaz). İdempotent: her çalıştırmada baştan yazılır, Addressables adresi "Bolum_Esyalar"da.
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Entegrasyon/Gece denetimi 2 prefablarını kur")]
        public static void Gece2KurMenu() => Debug.Log("[Gece2] " + Gece2Kur());

        public static string Gece2Kur()
        {
            D3DengeEsyasi("D3_UcKatPasta", "pasta", "pasta");
            D3DengeEsyasi("D3_ReceKavanozKulesi", "recelKulesi", "recel");
            D3DengeEsyasi("D3_DondurmaTepsisi", "dondurmaTepsisi", "dondurma");
            LimonataSebili();
            ZimparaMakinesi();
            UtuMasasiFisli();
            AssetDatabase.SaveAssets();
            return "tamam";
        }

        static void D3DengeEsyasi(string fbx, string kimlik, string gorunum)
        {
            var (k, _, p) = D23PopUpEsya(fbx, kimlik, PopUpModu.DengeKule);
            p.kuleGorunum = gorunum;
            D23Kaydet(k, "Esya/" + fbx);
            Gece2Adres($"{PrefabKok}/Esya/{fbx}.prefab", "Esya/" + fbx);
        }

        /// YnSebil'in sarı (limonata) kopyası: hazne limon sarısı, dilimler limon; musluğun gövdesine kırmızı kurdele sarılı,
        /// önde fiyonk ve iki sarkan uç. Dolum penceresi ikinci ön koşul olarak "kurdele kesildi" bekler.
        static void LimonataSebili()
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabKok}/Mobilya/YnSebil.prefab");
            var g = (GameObject)PrefabUtility.InstantiatePrefab(kaynak);
            PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            g.name = "D3_LimonataSebili"; var k = g.transform;
            k.position = Vector3.zero; k.rotation = Quaternion.identity;
            Color limon = new(0.97f, 0.86f, 0.34f), limonKoyu = new(0.95f, 0.80f, 0.26f), dilim = new(0.99f, 0.93f, 0.55f), kapak = new(0.62f, 0.74f, 0.34f);
            foreach (var mr in k.GetComponentsInChildren<ModelRengi>(true))
            {
                string ad = mr.name; int n = ad.IndexOf('.'); if (n >= 0) ad = ad.Substring(0, n);
                if (mr.transform.IsChildOf(k.Find("Musluk"))) continue;
                Color? c = ad switch { "Meyve" => limonKoyu, "Yuzey" => limon, "Dilim" => dilim, "Kapak" => kapak, "Topuz" => kapak, _ => null };
                if (c.HasValue) mr.renk = c.Value;
            }
            var pt = k.GetComponent<PopUpTetik>();
            pt.sivi = new Color(0.98f, 0.88f, 0.36f); pt.onKosul2Esya = "kurdele"; pt.onKosul2Yer = "kesildi";
            k.GetComponent<SebilIcecek>().icecek = "limonata";
            // kurdele: musluk gövdesinin ortasından sarılı bant + fiyonk + iki uç
            var musluk = k.Find("Musluk");
            Bounds b = new(musluk.position, Vector3.one * 0.06f); bool ilk = true;
            foreach (var r in musluk.GetComponentsInChildren<Renderer>(true)) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            Color kr = new(0.80f, 0.24f, 0.22f);
            var kur = Bos("Kurdele", k, new Vector3(b.center.x, b.center.y + b.extents.y * 0.25f, b.center.z), 0);
            float en = Mathf.Max(b.size.x, 0.05f) * 0.62f, der = Mathf.Max(b.size.z, 0.05f) * 0.62f;
            Kutu(kur, "Bant", new Vector3(en, 0.022f, der), 0.3f, KM.Duz, kr, Vector3.zero);
            var on = new Vector3(0, 0, -der / 2 - 0.006f);
            Kutu(kur, "Dugum", new Vector3(0.026f, 0.026f, 0.02f), 0.5f, KM.Duz, new Color(kr.r * 0.92f, kr.g * 0.92f, kr.b * 0.92f), on);
            foreach (int s in new[] { -1, 1 })
            {
                Kutu(kur, "Halka", new Vector3(0.04f, 0.026f, 0.012f), 0.5f, KM.Duz, kr, on + new Vector3(s * 0.03f, 0.008f, 0)).transform.localEulerAngles = new Vector3(0, 0, s * -22f);
                Kutu(kur, "Uc", new Vector3(0.016f, 0.06f, 0.006f), 0.4f, KM.Duz, new Color(kr.r * 0.96f, kr.g * 0.96f, kr.b * 0.96f), on + new Vector3(s * 0.016f, -0.034f, -0.002f)).transform.localEulerAngles = new Vector3(0, 0, s * 14f);
            }
            kur.localScale = Vector3.one * 1.3f; // telefonda okunur boy
            var mk = k.gameObject.AddComponent<MuslukKurdelesi>(); mk.kurdele = kur; mk.renk = kr;
            PrefabUtility.SaveAsPrefabAsset(g, $"{PrefabKok}/Mobilya/D3_LimonataSebili.prefab");
            Object.DestroyImmediate(g);
            Gece2Adres($"{PrefabKok}/Mobilya/D3_LimonataSebili.prefab", "Mobilya/D3_LimonataSebili");
        }

        /// Ütü masası (2026-12-28, S60): masadaki ütü fişli cihaz olur ("calisiyor=1" durumuyla buhar üfler, fiş çekilince susar);
        /// masa Etkilesimli'dir (çocuğun hedefi "utu"). Durumsuz bölümde (S44) dekor gibi durur.
        public static void UtuMasasiFisli()
        {
            string yol = $"{PrefabKok}/Mobilya/D2_UtuMasasi.prefab";
            var kok = PrefabUtility.LoadPrefabContents(yol);
            if (!kok.TryGetComponent<Etkilesimli>(out var e)) e = kok.AddComponent<Etkilesimli>();
            e.kimlik = "utuMasasi";
            if (!kok.TryGetComponent<FisliCihaz>(out var f)) f = kok.AddComponent<FisliCihaz>();
            f.tur = FisliCihaz.Tur.Utu;
            foreach (var t in kok.GetComponentsInChildren<Transform>(true)) if (t.name.StartsWith("Utu") && t.GetComponent<MeshRenderer>() != null) { f.govde = t; break; }
            PrefabUtility.SaveAsPrefabAsset(kok, yol); PrefabUtility.UnloadPrefabContents(kok);
        }

        /// Zımpara makinesi (2026-12-28, S56 atölye finali): tezgâhta, fişe takılı; "calisiyor=1" ile titreyip vızıldar, talaş saçar;
        /// fiş çekilince susar (FisliCihaz). Taşınmaz; kimlik "zimpara".
        static void ZimparaMakinesi()
        {
            var k = YpKok("D2_ZimparaMakinesi"); var m = D23Model(k, "D2_ZimparaMakinesi");
            D23SabitCarpisma(k, m);
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "zimpara";
            var f = k.gameObject.AddComponent<FisliCihaz>(); f.tur = FisliCihaz.Tur.Zimpara; f.govde = m;
            D23Kaydet(k, "Esya/D2_ZimparaMakinesi");
            Gece2Adres($"{PrefabKok}/Esya/D2_ZimparaMakinesi.prefab", "Esya/D2_ZimparaMakinesi");
        }

        static void Gece2Adres(string yol, string adres)
        {
            var s = AddressableAssetSettingsDefaultObject.Settings; if (s == null) return;
            var grup = s.FindGroup("Bolum_Esyalar"); if (grup == null) return;
            var e = s.CreateOrMoveEntry(AssetDatabase.AssetPathToGUID(yol), grup, false, false);
            e.address = adres;
            EditorUtility.SetDirty(grup);
        }
    }
}
