using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Gerçek modellerin hazırlığı: içe aktarma ayarları, malzemeler, hareket denetleyicisi.
    /// Kaynaklar Assets/_Oyun/Modeller/&lt;Model&gt;/ altında; Blender betikleri Araclar/Blender/.
    /// </summary>
    public static partial class SahneKurucu
    {
        const string CocukKlasor = Kok + "/Modeller/Cocuk";
        static readonly string[] CocukDurumlari = { "Bosta", "Yuru", "Kos", "Uzan", "Zipla", "Kikir", "Saskin" };
        static bool Dongu(string d) => d is "Bosta" or "Yuru" or "Kos" or "Uzan";

        // ---------------- KayKit mobilyaları (Modeller/Mobilya, gerçek ölçüye çevrilmiş: Araclar/Blender/mobilya) ----------------
        const string MobilyaKlasor = Kok + "/Modeller/Mobilya";

        static Material KayKitMalzeme()
        {
            string yol = MobilyaKlasor + "/KayKit.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
            var ti = (TextureImporter)AssetImporter.GetAtPath(MobilyaKlasor + "/KayKit_doku.png");
            if (ti != null && (ti.filterMode != FilterMode.Bilinear || ti.mipmapEnabled == false)) { ti.filterMode = FilterMode.Bilinear; ti.mipmapEnabled = true; ti.SaveAndReimport(); }
            m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(MobilyaKlasor + "/KayKit_doku.png"));
            m.SetColor("_BaseColor", Color.white); m.SetFloat("_Smoothness", 0.22f); m.SetFloat("_Metallic", 0f);
            EditorUtility.SetDirty(m);
            return m;
        }

        /// Mobilya modelini koyar (yoksa null): ortak malzeme, şekline uyan çarpıştırıcı, statik.
        static Transform MobilyaModeli(Transform ust, string ad, Vector3 yer, float aci, bool statik = true)
        {
            string fbx = $"{MobilyaKlasor}/{ad}.fbx";
            var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
            if (imp == null) return null;
            var mal = KayKitMalzeme();
            var kimlik = new AssetImporter.SourceAssetIdentifier(typeof(Material), "KayKit");
            if (imp.materialImportMode != ModelImporterMaterialImportMode.ImportViaMaterialDescription || !imp.GetExternalObjectMap().ContainsKey(kimlik) || imp.importAnimation || !imp.bakeAxisConversion || !imp.isReadable)
            {
                imp.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
                imp.AddRemap(kimlik, mal); imp.importAnimation = false; imp.animationType = ModelImporterAnimationType.None;
                imp.importCameras = false; imp.importLights = false;
                imp.isReadable = true; // çalışırken yol haritası (NavMesh) kurulabilsin
                imp.bakeAxisConversion = true; // Blender Z-yukarı dönüşümü modele işlensin, kök dönüşsüz kalsın
                imp.SaveAndReimport();
            }
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbx));
            PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            g.name = ad; g.transform.SetParent(ust, false);
            g.transform.localPosition = yer; g.transform.localRotation = Quaternion.Euler(0, aci, 0);
            foreach (var mf in g.GetComponentsInChildren<MeshFilter>())
            {
                mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
                if (statik) GameObjectUtility.SetStaticEditorFlags(mf.gameObject, StaticEditorFlags.BatchingStatic);
            }
            return g.transform;
        }

        /// Modelin verilen dünya noktası çevresindeki en üst yüzey yüksekliği (yuvalar ona oturur).
        static float UstYuzey(Transform model, Vector3 nokta, float r)
        {
            // modelin kendi çarpıştırıcılarına yukarıdan ışın: noktanın ve çevresinin en üst yüzeyi
            Physics.SyncTransforms();
            float enUst = float.MinValue;
            var cs = model.GetComponentsInChildren<Collider>();
            foreach (var o in new[] { Vector3.zero, new Vector3(r, 0, 0), new Vector3(-r, 0, 0), new Vector3(0, 0, r), new Vector3(0, 0, -r) })
            {
                var isin = new Ray(new Vector3(nokta.x + o.x, nokta.y + 10f, nokta.z + o.z), Vector3.down);
                foreach (var c in cs) if (!c.isTrigger && c.Raycast(isin, out var h, 30f)) enUst = Mathf.Max(enUst, h.point.y);
            }
            return enUst == float.MinValue ? nokta.y : enUst;
        }

        // ---------------- kedi (Toon Cat FREE, Omabuarts, CC-BY; Araclar/Blender/kedi) ----------------
        const string KediKlasor = Kok + "/Modeller/Kedi";

        /// Kedi modelini koyar (yoksa null): Generic iskelet, Bosta + Yuru döngüleri, dokulu malzeme.
        static Animator KediModeli(Transform ust)
        {
            string fbx = KediKlasor + "/Kedi.fbx";
            var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
            if (imp == null) return null;
            // malzeme
            string myol = KediKlasor + "/Kedi.mat";
            var mal = AssetDatabase.LoadAssetAtPath<Material>(myol);
            if (mal == null) { mal = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mal, myol); }
            mal.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(KediKlasor + "/Kedi_doku.jpg"));
            mal.SetColor("_BaseColor", Color.white); mal.SetFloat("_Smoothness", 0.25f);
            EditorUtility.SetDirty(mal);
            // içe aktarma: Generic, döngüler
            imp.animationType = ModelImporterAnimationType.Generic;
            imp.importCameras = false; imp.importLights = false; imp.bakeAxisConversion = true;
            imp.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            foreach (var kv in imp.GetExternalObjectMap()) if (kv.Key.type == typeof(Material)) imp.RemoveRemap(kv.Key);
            imp.SaveAndReimport();
            foreach (var mad in MalzemeAdlari(fbx)) imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), mad), mal);
            var klipler = imp.defaultClipAnimations;
            foreach (var k in klipler)
            {
                k.name = k.takeName.Contains("Bosta") ? "Bosta" : k.takeName.Contains("Yuru") ? "Yuru" : k.takeName;
                k.loopTime = true;
            }
            imp.clipAnimations = klipler;
            imp.SaveAndReimport();
            // denetleyici
            string cyol = KediKlasor + "/Kedi.controller";
            AssetDatabase.DeleteAsset(cyol);
            var c = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(cyol);
            var sm = c.layers[0].stateMachine;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(fbx))
                if (o is AnimationClip ac && !ac.name.StartsWith("__preview"))
                {
                    var st = sm.AddState(ac.name); st.motion = ac;
                    if (ac.name == "Bosta") sm.defaultState = st;
                }
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbx));
            PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            // FBX ekseni: model dik geliyor → ara düğümle yatır (baş +z), yere oturt, pivotu gövde ortasına al
            var yon = new GameObject("Yon").transform; yon.SetParent(ust, false);
            yon.localRotation = Quaternion.Euler(-90, 180, 0); yon.localPosition = new Vector3(0, 0.11f, -0.29f);
            g.name = "Model"; g.transform.SetParent(yon, false);
            if (!g.TryGetComponent<Animator>(out var an)) an = g.AddComponent<Animator>();
            an.runtimeAnimatorController = c; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterial = mal;
            return an;
        }

        static System.Collections.Generic.IEnumerable<string> MalzemeAdlari(string fbx)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(fbx)) if (o is Material m) yield return m.name;
        }

        /// Çocuk modelini (Cocuk.fbx) Animator ve malzemeleriyle verilen kökün altına koyar; yoksa null.
        static Animator CocukModeli(Transform ust)
        {
            string fbx = CocukKlasor + "/Cocuk.fbx";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(fbx) == null) return null;
            CocukDokulari();
            CocukModelAyari(fbx);
            var denetleyici = CocukDenetleyici();
            var model = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbx));
            PrefabUtility.UnpackPrefabInstance(model, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            model.name = "Model";
            model.transform.SetParent(ust, false);
            model.transform.localRotation = Quaternion.Euler(0, 180, 0); // model +z'ye bakar, çocuğun yüzü -z
            foreach (var r in model.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                r.updateWhenOffscreen = false;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            var an = model.GetComponent<Animator>();
            an.runtimeAnimatorController = denetleyici;
            an.applyRootMotion = false;
            an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            return an;
        }

        static void CocukDokulari()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { CocukKlasor + "/Dokular" }))
            {
                string yol = AssetDatabase.GUIDToAssetPath(guid);
                var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
                bool normal = yol.Contains("NORMAL");
                var tur = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
                if (ti.textureType == tur && ti.maxTextureSize == 1024) continue;
                ti.textureType = tur; ti.maxTextureSize = 1024; ti.mipmapEnabled = true;
                ti.SaveAndReimport();
            }
        }

        static Material CocukMalzeme(string ad)
        {
            string yol = $"{CocukKlasor}/Malzemeler/Cocuk_{ad}.mat";
            Klasor(CocukKlasor + "/Malzemeler");
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
            var doku = AssetDatabase.LoadAssetAtPath<Texture2D>($"{CocukKlasor}/Dokular/Cocuk_{ad}_BASE_COLOR.png");
            var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{CocukKlasor}/Dokular/Cocuk_{ad}_NORMAL_MAP.png");
            m.SetTexture("_BaseMap", doku); m.SetColor("_BaseColor", Color.white);
            m.SetFloat("_Metallic", 0f); m.SetFloat("_Smoothness", ad.StartsWith("RootNode") ? 0.3f : 0.15f);
            if (nrm != null) { m.SetTexture("_BumpMap", nrm); m.EnableKeyword("_NORMALMAP"); }
            m.SetFloat("_Cull", 2f);
            switch (ad)
            {
                case "lambert7": m.SetColor("_BaseColor", new Color(0.21f, 0.12f, 0.08f)); break; // kirpik, kaş
                case "lambert5": // göz parıltısı
                    m.SetColor("_BaseColor", Color.white); m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.white);
                    m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; break;
                case "lambert4": // saydam kornea: hafif parlaklık
                    m.SetColor("_BaseColor", new Color(1f, 1f, 1f, 0.06f)); m.SetFloat("_Smoothness", 0.95f);
                    m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f);
                    m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    m.SetFloat("_ZWrite", 0f); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                    m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent; m.SetOverrideTag("RenderType", "Transparent"); break;
            }
            EditorUtility.SetDirty(m);
            return m;
        }

        static void CocukModelAyari(string fbx)
        {
            var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
            imp.animationType = ModelImporterAnimationType.Human;
            imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            imp.importAnimation = false; imp.importBlendShapes = false; imp.importCameras = false; imp.importLights = false;
            imp.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            foreach (var ad in new[] { "lambert3", "lambert8", "lambert9", "lambert11", "lambert10", "lambert4", "lambert6", "lambert5", "RootNode1", "RootNode2", "lambert7", "lambert2" })
                imp.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), ad), CocukMalzeme(ad));
            imp.SaveAndReimport();
            // otomatik eşleme "Roll" yardımcı kemiklerini seçiyor (tişört kolu ana kemiğe bağlı, oynamaz): ana kemiklere sabitle
            var dogru = new System.Collections.Generic.Dictionary<string, string>
            {
                ["LeftUpperArm"] = "LeftArm", ["RightUpperArm"] = "RightArm",
                ["LeftLowerArm"] = "LeftForeArm", ["RightLowerArm"] = "RightForeArm",
                ["LeftUpperLeg"] = "LeftUpLeg", ["RightUpperLeg"] = "RightUpLeg",
                ["LeftLowerLeg"] = "LeftLeg", ["RightLowerLeg"] = "RightLeg",
                ["Spine"] = "Spine", ["Chest"] = "Spine2", ["UpperChest"] = "Spine3",
            };
            var hd = imp.humanDescription; var liste = hd.human; bool degisti = false;
            for (int i = 0; i < liste.Length; i++)
                if (dogru.TryGetValue(liste[i].humanName, out var kemik) && liste[i].boneName != kemik) { liste[i].boneName = kemik; degisti = true; }
            if (degisti) { hd.human = liste; imp.humanDescription = hd; imp.SaveAndReimport(); }
        }

        /// Kol katmanı (1): iki kol omuz hizasında dümdüz öne uzanık ("zombi" kolu; kullanıcı 2026-12-13).
        /// Poz kodla üretilen sabit kas klibidir (Humanoid kasları; değerler modelde ölçüldü: el omuzun tam önünde, aynı yükseklikte).
        /// Maske yalnız kollar; parmaklar ve bacaklar alttaki koşudan gelir. Ağırlık 0 başlar; Cocuk.KollariUzat açar.
        static void KolKatmanlari(AnimatorController ac)
        {
            string kyol = $"{CocukKlasor}/Animasyonlar/KolUzat.anim";
            AssetDatabase.DeleteAsset(kyol);
            var klip = new AnimationClip { name = "KolUzat" };
            foreach (var yan in new[] { "Left", "Right" })
            {
                void Kas(string ad, float v) => klip.SetCurve("", typeof(Animator), $"{yan} {ad}", AnimationCurve.Constant(0f, 1f, v));
                Kas("Arm Down-Up", 0.18f); Kas("Arm Front-Back", -0.62f); Kas("Arm Twist In-Out", 0f);
                Kas("Forearm Stretch", 1f); Kas("Forearm Twist In-Out", 0f);
                Kas("Hand Down-Up", 0f); Kas("Hand In-Out", 0f);
                Kas("Shoulder Down-Up", 0.1f); Kas("Shoulder Front-Back", -0.3f);
            }
            AssetDatabase.CreateAsset(klip, kyol);
            foreach (var eski in new[] { "Maske_KolSag", "Maske_KolSol" }) AssetDatabase.DeleteAsset($"{CocukKlasor}/{eski}.mask");
            string myol = $"{CocukKlasor}/Maske_Kollar.mask";
            AssetDatabase.DeleteAsset(myol);
            var m = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++) m.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, false);
            m.SetHumanoidBodyPartActive(AvatarMaskBodyPart.LeftArm, true);
            m.SetHumanoidBodyPartActive(AvatarMaskBodyPart.RightArm, true);
            AssetDatabase.CreateAsset(m, myol);
            ac.AddLayer("Kollar");
            var ls = ac.layers; var L = ls[ls.Length - 1];
            L.avatarMask = m; L.defaultWeight = 0f; L.blendingMode = AnimatorLayerBlendingMode.Override;
            ls[ls.Length - 1] = L; ac.layers = ls;
            var st = L.stateMachine.AddState("KolUzat");
            st.motion = klip;
            L.stateMachine.defaultState = st;
        }

        /// Mixamo hareketleri (Cocuk@Durum.fbx): Humanoid, kök hareketi poza gömülü, döngüler işaretli.
        static AnimatorController CocukDenetleyici()
        {
            string yol = CocukKlasor + "/Cocuk.controller";
            AssetDatabase.DeleteAsset(yol);
            var ac = AnimatorController.CreateAnimatorControllerAtPath(yol);
            var sm = ac.layers[0].stateMachine;
            AnimatorState bosta = null;
            var tekSefer = new System.Collections.Generic.List<AnimatorState>();
            int i = 0;
            foreach (var d in CocukDurumlari)
            {
                string f = $"{CocukKlasor}/Animasyonlar/Cocuk@{d}.fbx";
                var imp = (ModelImporter)AssetImporter.GetAtPath(f);
                if (imp == null) continue;
                imp.animationType = ModelImporterAnimationType.Human;
                imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                imp.materialImportMode = ModelImporterMaterialImportMode.None;
                imp.importAnimation = true;
                var kl = imp.defaultClipAnimations;
                foreach (var c in kl)
                {
                    c.name = d; c.loopTime = Dongu(d); c.loopPose = Dongu(d);
                    c.lockRootRotation = true; c.lockRootHeightY = true; c.lockRootPositionXZ = true;
                    c.keepOriginalOrientation = true; c.keepOriginalPositionY = true; c.keepOriginalPositionXZ = true;
                    // ayak zemine gömülmesin (kullanıcı 2026-12-13): durumlarda ayak IK'sı açık; yürüyüş/koşuda kalan
                    // ~1–3 cm ölçülerek kaldırıldı (heightOffset eksi = yukarı; ölçüm: ayakkabı tabanı her karede ±1 cm)
                    c.heightOffset = d == "Kos" ? -0.06f : d == "Yuru" ? -0.03f : 0f;
                }
                imp.clipAnimations = kl;
                imp.SaveAndReimport();
                AnimationClip klip = null;
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(f)) if (o is AnimationClip k && !k.name.StartsWith("__preview")) klip = k;
                var st = sm.AddState(d, new Vector3(300, 60 * i++, 0));
                st.motion = klip; st.iKOnFeet = true;
                if (d == "Yuru") st.speed = 1.15f;
                if (d == "Bosta") { bosta = st; sm.defaultState = st; }
                if (!Dongu(d)) tekSefer.Add(st);
            }
            foreach (var st in tekSefer)
            {
                var t = st.AddTransition(bosta);
                t.hasExitTime = true; t.exitTime = 0.92f; t.duration = 0.2f; t.hasFixedDuration = true;
            }
            KolKatmanlari(ac);
            AssetDatabase.SaveAssets();
            return ac;
        }
    }
}
