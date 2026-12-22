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
        // eşya alma (Mixamo, 2026-12-13): AlIkiEl = Picking Up, AlTekEl = Picking Up Object, Kucak = Box Idle, Incele = Lifting
        // canlılık (Mixamo, 2026-12-14; kullanıcı: "çocuk kaskatı, Sims gibi canlı olsun"): Sinsi = Sneak Walk (plana sinsi sokulma),
        // EtrafaBak / Dusun = boşta çeşitleri, Sevinc / Heyecan / Alkis = sevinç tepkileri, KafaSalla / Somurt / Agla = planı bozulunca,
        // Egil = yerden alma çeşidi, Basamak = tabureye adım atıp çıkma
        static readonly string[] CocukDurumlari = { "Bosta", "Yuru", "Kos", "Uzan", "Zipla", "Kikir", "Saskin", "AlIkiEl", "AlTekEl", "Kucak", "Incele",
            "Sinsi", "EtrafaBak", "Dusun", "Sevinc", "Heyecan", "Alkis", "KafaSalla", "Somurt", "Agla", "Egil", "Basamak" };
        /// İçe aktarılan ama denetleyicide durumu olmayan hareketler: Tirman (merdivene tırmanma) yüksek bir tırmanış eklenince kullanılacak.
        static readonly string[] CocukYedekHareketler = { "Tirman" };
        static bool Dongu(string d) => d is "Bosta" or "Yuru" or "Kos" or "Uzan" or "Kucak" or "Sinsi" or "YuruDonus" or "KosDonus";
        /// Kök hareketi poza gömülmez (yer değiştiren klipler): uygulanmadığı için atılır, yeri kod (tween) sürer; beden kökte kalır.
        static bool KokSerbest(string d) => d is "Basamak" or "Tirman";
        /// Yerinde dönüş klipleri (2026-12-16): dönüş kökte kalır (poza gömülmez), kök hareketi uygulanmadığı için atılır;
        /// gövdeyi kod döndürür (Cocuk.BakDon), klip yalnız adımları ve beden eğilmesini verir (çift dönme yok).
        static readonly string[] CocukDonusleri = { "DonSol", "DonSag", "Don180" };
        static bool DonusKlibi(string d) => d is "DonSol" or "DonSag" or "Don180" or "YuruDonus" or "KosDonus";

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

        /// Yer halısına kilim deseni (kullanıcı isteği 2026-12-13): modelin UV'si renk atlasına baktığından halı ağının
        /// kopyasına üstten izdüşüm UV verilir (uzun kenar = U, doku 3:2), desenli keçe malzeme takılır. Ağ ve malzeme
        /// varlık olarak saklanır (her kurulumda yeniden yazılır).
        static void HaliDeseni(Transform kok, string tur)
        {
            string dokuYol = $"{Kok}/Malzemeler/Doku/HaliDesen_{tur}.png";
            var doku = AssetDatabase.LoadAssetAtPath<Texture2D>(dokuYol);
            if (doku == null) return;
            var ti = (TextureImporter)AssetImporter.GetAtPath(dokuYol);
            if (ti != null && (ti.wrapMode != TextureWrapMode.Clamp || ti.maxTextureSize != 1024))
            { ti.wrapMode = TextureWrapMode.Clamp; ti.maxTextureSize = 1024; ti.mipmapEnabled = true; ti.SaveAndReimport(); }
            string malYol = $"{Kok}/Malzemeler/HaliDesen_{tur}.mat";
            var mal = AssetDatabase.LoadAssetAtPath<Material>(malYol);
            if (mal == null) { mal = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mal, malYol); }
            mal.SetTexture("_BaseMap", doku); mal.SetColor("_BaseColor", Color.white);
            mal.SetFloat("_Smoothness", 0.05f); mal.SetFloat("_Metallic", 0f); EditorUtility.SetDirty(mal);
            foreach (var mf in kok.GetComponentsInChildren<MeshFilter>())
            {
                string agYol = $"{Kok}/Modeller/Mobilya/HaliDesen_{tur}_{mf.name}.asset";
                var ag = AssetDatabase.LoadAssetAtPath<Mesh>(agYol);
                if (ag == null)
                {
                    ag = Object.Instantiate(mf.sharedMesh); ag.name = "HaliDesen_" + tur;
                    var v = ag.vertices; var b = ag.bounds; bool xUzun = b.size.x >= b.size.z;
                    var uv = new Vector2[v.Length];
                    for (int i = 0; i < v.Length; i++)
                    {
                        float u = xUzun ? (v[i].x - b.min.x) / b.size.x : (v[i].z - b.min.z) / b.size.z;
                        float w = xUzun ? (v[i].z - b.min.z) / b.size.z : (v[i].x - b.min.x) / b.size.x;
                        uv[i] = new Vector2(u, w);
                    }
                    ag.uv = uv;
                    AssetDatabase.CreateAsset(ag, agYol);
                }
                mf.sharedMesh = ag;
                var mc = mf.GetComponent<MeshCollider>(); if (mc != null) mc.sharedMesh = ag;
                var mr = mf.GetComponent<MeshRenderer>();
                if (mr != null) { var ms = new Material[mr.sharedMaterials.Length]; for (int i = 0; i < ms.Length; i++) ms[i] = mal; mr.sharedMaterials = ms; }
            }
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
            if (ad == "Hali" || ad == "OvalHali") HaliDeseni(g.transform, ad == "Hali" ? "Kare" : "Oval");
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

        // ---------------- kedi ("cat animation", blam, CC-BY, Sketchfab; 14 klip) ----------------
        const string KediKlasor = Kok + "/Modeller/KediOreo";
        const float KediBoyu = 0.45f; // burundan kuyruk köküne (büyük boy kural: gerçek ~40 cm)

        /// Kedi modelini koyar (yoksa null): Generic iskelet, gerçek klipler (boşta, yürü, koş, zıpla, pati, otur, yalan, uyu), dokulu malzeme.
        /// Model dosyada çok küçük ve kaymış geliyor: boşta pozunda ölçülüp gövdenin ortasına, ayakları y=0'a, başı +z'ye oturtulur.
        static Animator KediModeli(Transform ust)
        {
            string fbx = KediKlasor + "/KediOreo.fbx";
            var imp = (ModelImporter)AssetImporter.GetAtPath(fbx);
            if (imp == null) return null;
            string myol = KediKlasor + "/KediOreo.mat";
            var mal = AssetDatabase.LoadAssetAtPath<Material>(myol);
            if (mal == null) { mal = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mal, myol); }
            mal.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(KediKlasor + "/KediOreo_doku.png"));
            mal.SetColor("_BaseColor", Color.white); mal.SetFloat("_Smoothness", 0.2f);
            EditorUtility.SetDirty(mal);
            imp.animationType = ModelImporterAnimationType.Generic;
            imp.importCameras = false; imp.importLights = false; imp.bakeAxisConversion = true;
            imp.materialImportMode = ModelImporterMaterialImportMode.None;
            var adlar = new System.Collections.Generic.Dictionary<string, string>
            {
                { "A_idle", "Bosta" }, { "A_walk", "Yuru" }, { "A_run", "Kos" }, { "A_jump_idle_noloop", "Zipla" },
                { "A_punch_R", "Pati" }, { "AtoB", "Otur" }, { "B_idle", "Oturuyor" }, { "B_wash", "Yalan" }, { "C_Sleep", "Uyu" },
            };
            var donguler = new System.Collections.Generic.HashSet<string> { "Bosta", "Yuru", "Kos", "Zipla", "Oturuyor", "Yalan", "Uyu" };
            var klipler = new System.Collections.Generic.List<ModelImporterClipAnimation>();
            foreach (var k in imp.defaultClipAnimations)
            {
                if (!adlar.TryGetValue(k.takeName, out var ad)) continue; // kullanılmayan klipler alınmaz (model sadeleştir)
                k.name = ad; k.loopTime = donguler.Contains(ad);
                klipler.Add(k);
            }
            imp.clipAnimations = klipler.ToArray();
            imp.SaveAndReimport();
            // denetleyici
            string cyol = KediKlasor + "/Kedi.controller";
            AssetDatabase.DeleteAsset(cyol);
            var c = UnityEditor.Animations.AnimatorController.CreateAnimatorControllerAtPath(cyol);
            var sm = c.layers[0].stateMachine;
            AnimationClip bosta = null;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(fbx))
                if (o is AnimationClip ac && !ac.name.StartsWith("__preview"))
                {
                    var st = sm.AddState(ac.name); st.motion = ac;
                    if (ac.name == "Bosta") { sm.defaultState = st; bosta = ac; }
                }
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbx));
            PrefabUtility.UnpackPrefabInstance(g, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
            // baş modelde +x'e bakıyor → ara düğümle +z'ye çevir, boyuna göre büyüt
            var yon = new GameObject("Yon").transform; yon.SetParent(ust, false);
            yon.localRotation = Quaternion.Euler(0, -90, 0);
            g.name = "Model"; g.transform.SetParent(yon, false);
            var smr = g.GetComponentInChildren<SkinnedMeshRenderer>();
            if (bosta != null) bosta.SampleAnimation(g, 0f);
            // ölç: boşta pozunun sınırları (ust uzayında)
            var m = new Mesh(); smr.BakeMesh(m, true);
            var mn = Vector3.one * 1e5f; var mx = -mn;
            foreach (var v in m.vertices) { var w = ust.InverseTransformPoint(smr.transform.TransformPoint(v)); mn = Vector3.Min(mn, w); mx = Vector3.Max(mx, w); }
            Object.DestroyImmediate(m);
            float olcek = KediBoyu / Mathf.Max(0.0001f, mx.z - mn.z);
            yon.localScale = Vector3.one * olcek;
            var merkez = new Vector3((mn.x + mx.x) * 0.5f, mn.y, (mn.z + mx.z) * 0.5f) * olcek;
            yon.localPosition = -merkez;
            if (!g.TryGetComponent<Animator>(out var an)) an = g.AddComponent<Animator>();
            an.runtimeAnimatorController = c; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
            smr.sharedMaterial = mal;
            foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.name == "WearItems") Object.DestroyImmediate(t.gameObject);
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
                CocukGozuTak(r); // göz kapakları + kırpma (mobil test 3)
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
                // neredeyse düz renk dokular küçük (performans 2026-12-14; 1024 ile fark ölçüldü: 256'da en çok 12/255, 512'de p99 3/255)
                int boy = yol.Contains("_RootNode1_") || yol.Contains("_RootNode2_") || yol.Contains("_lambert2_") ? 256
                        : yol.Contains("_lambert3_") || yol.Contains("_lambert9_") ? 512 : 1024;
                if (ti.textureType == tur && ti.maxTextureSize == boy) continue;
                ti.textureType = tur; ti.maxTextureSize = boy; ti.mipmapEnabled = true;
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
                case "lambert6": m.SetColor("_BaseColor", new Color(0.9f, 0.887f, 0.873f)); m.SetFloat("_Smoothness", 0.12f); break; // göz akı hafif kırık beyaz (mobil test 3: parlak beyaz "pörtlek" okunuyordu)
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
            TutmaKatmani(ac);
        }

        /// Elde tutma pozu (kullanıcı 2026-12-13): sağ kol gevşek, ~30° öne; dirsek hafif bükük, parmaklar kapalı (sapı kavrar).
        /// Sol kol yürüyüşte serbest sallanır. Değerler modelde denenerek seçildi (Captures görüntüleriyle).
        public static readonly (string kas, float deger)[] TutmaKaslari =
        {
            ("Right Shoulder Down-Up", 0f), ("Right Shoulder Front-Back", 0f),
            ("Right Arm Down-Up", -0.92f), ("Right Arm Front-Back", -0.25f), ("Right Arm Twist In-Out", 0f),
            ("Right Forearm Stretch", 0.55f), ("Right Forearm Twist In-Out", 0f),
            ("Right Hand Down-Up", 0.1f), ("Right Hand In-Out", 0f),
            ("RightHand.Thumb.1 Stretched", -0.2f), ("RightHand.Thumb.2 Stretched", -0.3f), ("RightHand.Thumb.3 Stretched", -0.3f),
            ("RightHand.Index.1 Stretched", -0.8f), ("RightHand.Index.2 Stretched", -0.9f), ("RightHand.Index.3 Stretched", -0.8f),
            ("RightHand.Middle.1 Stretched", -0.8f), ("RightHand.Middle.2 Stretched", -0.9f), ("RightHand.Middle.3 Stretched", -0.8f),
            ("RightHand.Ring.1 Stretched", -0.8f), ("RightHand.Ring.2 Stretched", -0.9f), ("RightHand.Ring.3 Stretched", -0.8f),
            ("RightHand.Little.1 Stretched", -0.8f), ("RightHand.Little.2 Stretched", -0.9f), ("RightHand.Little.3 Stretched", -0.8f),
        };

        /// Tutma katmanı (2): yalnız sağ kol + sağ parmaklar; Cocuk.Tut açar, ElindekiniAt kapatır.
        static void TutmaKatmani(AnimatorController ac)
        {
            string kyol = $"{CocukKlasor}/Animasyonlar/Tut.anim";
            AssetDatabase.DeleteAsset(kyol);
            var klip = new AnimationClip { name = "Tut" };
            foreach (var (kas, deger) in TutmaKaslari) klip.SetCurve("", typeof(Animator), kas, AnimationCurve.Constant(0f, 1f, deger));
            AssetDatabase.CreateAsset(klip, kyol);
            string myol = $"{CocukKlasor}/Maske_SagEl.mask";
            AssetDatabase.DeleteAsset(myol);
            var m = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++) m.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, false);
            m.SetHumanoidBodyPartActive(AvatarMaskBodyPart.RightArm, true);
            m.SetHumanoidBodyPartActive(AvatarMaskBodyPart.RightFingers, true);
            AssetDatabase.CreateAsset(m, myol);
            ac.AddLayer("Tut");
            var ls = ac.layers; var L = ls[ls.Length - 1];
            L.avatarMask = m; L.defaultWeight = 0f; L.blendingMode = AnimatorLayerBlendingMode.Override;
            ls[ls.Length - 1] = L; ac.layers = ls;
            var st = L.stateMachine.AddState("Tut");
            st.motion = klip;
            L.stateMachine.defaultState = st;
        }

        /// Tutma pozunda avucun içi: eşyanın el kemiğine göre yerel konumu ve açısı (sap avuçta, uç öne ve hafif yukarı).
        static void TutmaNoktasi(Animator an, Transform kok, out Vector3 konum, out Quaternion aci)
        {
            var bosta = System.Array.Find(an.runtimeAnimatorController.animationClips, c => c.name == "Bosta");
            if (bosta != null) bosta.SampleAnimation(an.gameObject, 0f);
            var h = new HumanPoseHandler(an.avatar, an.transform); var p = new HumanPose(); h.GetHumanPose(ref p);
            var adlar = HumanTrait.MuscleName;
            // klip adı "RightHand.Index.1 Stretched" ↔ kas adı "Right Index 1 Stretched"
            foreach (var (kas, deger) in TutmaKaslari) { int i = System.Array.IndexOf(adlar, kas.Replace("RightHand.", "Right ").Replace('.', ' ')); if (i >= 0) p.muscles[i] = deger; }
            h.SetHumanPose(ref p); h.Dispose();
            var el = an.GetBoneTransform(HumanBodyBones.RightHand);
            // yumruğun ortası: kapalı parmakların ilk iki boğumunun ortalaması (sap buradan geçer)
            var avuc = Vector3.zero; int say = 0;
            foreach (var b in new[] { HumanBodyBones.RightIndexProximal, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightRingProximal,
                                      HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightRingIntermediate })
            { var t = an.GetBoneTransform(b); if (t != null) { avuc += t.position; say++; } }
            avuc = say > 0 ? avuc / say : el.position;
            var ileri = kok.forward; // modelin yüzü yerel +z
            var uc = (ileri * 0.9f + Vector3.up * 0.45f).normalized;
            // çatal: dişler yerel -x, düz yüzü yerel +y → dişler öne-yukarı, yüzü yukarı
            var dunya = Quaternion.FromToRotation(Vector3.left, uc);
            konum = el.InverseTransformPoint(avuc);
            aci = Quaternion.Inverse(el.rotation) * dunya;
            an.Rebind();
        }

        /// Bir Mixamo hareketinin içe aktarma ayarı (Humanoid, kendi avatarı; malzeme, kamera, ışık yok; kök poza gömülü ya da serbest).
        static bool CocukHareketAyari(string d)
        {
            string f = $"{CocukKlasor}/Animasyonlar/Cocuk@{d}.fbx";
            var imp = (ModelImporter)AssetImporter.GetAtPath(f);
            if (imp == null) return false;
            imp.animationType = ModelImporterAnimationType.Human;
            imp.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            imp.materialImportMode = ModelImporterMaterialImportMode.None;
            imp.importAnimation = true;
            imp.importCameras = false; imp.importLights = false; imp.importBlendShapes = false; imp.importVisibility = false; // yalnız hareket (performans 2026-12-14)
            var kl = imp.defaultClipAnimations;
            foreach (var c in kl)
            {
                c.name = d; c.loopTime = Dongu(d); c.loopPose = Dongu(d);
                bool serbest = KokSerbest(d);
                c.lockRootRotation = !DonusKlibi(d); c.lockRootHeightY = !serbest; c.lockRootPositionXZ = !serbest;
                c.keepOriginalOrientation = true; c.keepOriginalPositionY = true; c.keepOriginalPositionXZ = true;
                // ayak zemine gömülmesin (kullanıcı 2026-12-13): durumlarda ayak IK'sı açık; yürüyüş/koşuda kalan
                // ~1–3 cm ölçülerek kaldırıldı (heightOffset eksi = yukarı; ölçüm: ayakkabı tabanı her karede ±1 cm)
                c.heightOffset = d is "Kos" or "KosDonus" ? -0.06f : d is "Yuru" or "YuruDonus" ? -0.03f : 0f;
            }
            imp.clipAnimations = kl;
            imp.SaveAndReimport();
            return true;
        }

        /// Dönüş durumları (DonSol, DonSag, Don180 ve aynası Don180Sol): içe aktarma ayarı + taban katmanında durum; yoksa eklenir.
        /// Çıkışı kod verir (Cocuk.DonBitti); kod kesilirse güvenlik için klip sonunda boşta duruşa geçer.
        static void DonusDurumlari(AnimatorController ac, AnimatorStateMachine sm, AnimatorState bosta)
        {
            int i = 0;
            foreach (var d in CocukDonusleri)
            {
                if (!CocukHareketAyari(d)) continue;
                AnimationClip klip = null;
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath($"{CocukKlasor}/Animasyonlar/Cocuk@{d}.fbx")) if (o is AnimationClip k && !k.name.StartsWith("__preview")) klip = k;
                foreach (var (ad, ayna) in d == "Don180" ? new[] { (d, false), ("Don180Sol", true) } : new[] { (d, false) })
                {
                    if (System.Array.Exists(sm.states, x => x.state.name == ad)) continue;
                    var st = sm.AddState(ad, new Vector3(600, 60 * i++, 0));
                    st.motion = klip; st.iKOnFeet = true; st.mirror = ayna;
                    if (bosta != null)
                    {
                        var t = st.AddTransition(bosta);
                        t.hasExitTime = true; t.exitTime = 0.97f; t.duration = 0.2f; t.hasFixedDuration = true;
                    }
                }
            }
            EditorUtility.SetDirty(ac);
        }

        /// Kurulu çocuğun denetleyicisine dönüş durumlarını ekler (tam yeniden kurulum gerekmeden; denetleyicinin kimliği değişmez).
        [MenuItem("Yaramaz/Çocuk dönüş hareketlerini ekle")]
        public static void CocukDonusleriEkle()
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(CocukKlasor + "/Cocuk.controller");
            if (ac == null) { Debug.LogWarning("[Kurucu] Cocuk.controller yok"); return; }
            var sm = ac.layers[0].stateMachine;
            var bosta = System.Array.Find(sm.states, x => x.state.name == "Bosta").state;
            DonusDurumlari(ac, sm, bosta);
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] Çocuk dönüş hareketleri eklendi");
        }

        // ---------------- hız karışımı (revize 3, 2026-12-20: gerçekçi hareket) ----------------
        // Yuru ve Kos durumlarının hareketi 1B karışım ağacıdır (parametre Hiz, m/sn): Yuru = Bosta(0) → Yuru(0,69);
        // Kos = Bosta(0) → Yuru(0,69) → Kos(1,23). Eşikler kliplerin doğal hızı (ayak tabanının yere göre hızı ölçüldü; Yuru klibi
        // 1,15 hızla oynar). Kalkış/frende Hiz düşük: çocuk boşta duruşundan adım adım yürüyüşe/koşuya geçer, ayak kayması azalır.
        // Yürürken/koşarken dönüş (2026-12-20): ağaçlar 2B (Hiz × DonusAcisi, derece/sn; artı = sağa). Mixamo "Walking Left Turn"
        // (YuruDonus, sola ~36°/döngü) ve "Running Right Turn" (KosDonus, sağa, ~11° içe yatma) In Place; öbür yön aynadır.
        // Dönüşü kök hareketi değil kod verir (kök dönüşü atılır); klip yalnız adım açısını ve beden yatmasını verir.
        // Koşu dönüşünün yatması kod yatmasını azaltır (HareketProfili.klipYatmaPayi). Ayak evreleri ölçüldü: düz kliplerle aynı.
        // Ayak kayması denetimi (2026-12-21, Yaramaz/Denetim/Ayak kayması ölç): eşikler basan ayağın (bilek ve parmak kemiği) gövdeye göre
        // ölçülen yatay hızıdır, durumun oynatma hızı dahil: Yuru (1,15 hızla) 0,79 m/sn, Kos 1,15 m/sn (eski 0,69 / 1,23 değerleri
        // 1,15 çarpanını ve koşunun gerçek adımını hesaba katmıyordu; çocuk adımından hızlı ilerleyip kayıyordu).
        public const float YuruDogalHiz = 0.79f, KosuDogalHiz = 1.15f;
        /// Dönüş klibinin tam ağırlık aldığı dönüş hızı (derece/sn); Cocuk.Hareket aynı değeri kullanır (HareketProfili.klipDonusHizi).
        public const float KlipDonusHizi = 100f;

        static AnimationClip CocukKlibi(string d)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath($"{CocukKlasor}/Animasyonlar/Cocuk@{d}.fbx"))
                if (o is AnimationClip k && !k.name.StartsWith("__preview")) return k;
            return null;
        }

        static void HareketKarisimi(AnimatorController ac)
        {
            CocukHareketAyari("YuruDonus"); CocukHareketAyari("KosDonus");
            var bostaK = CocukKlibi("Bosta"); var yuruK = CocukKlibi("Yuru"); var kosK = CocukKlibi("Kos");
            var yuruDK = CocukKlibi("YuruDonus"); var kosDK = CocukKlibi("KosDonus");
            if (bostaK == null || yuruK == null || kosK == null) { Debug.LogWarning("[Kurucu] hız karışımı: klip eksik"); return; }
            var ps = ac.parameters;
            if (!System.Array.Exists(ps, x => x.name == "Hiz")) ac.AddParameter(new AnimatorControllerParameter { name = "Hiz", type = AnimatorControllerParameterType.Float, defaultFloat = YuruDogalHiz });
            if (!System.Array.Exists(ps, x => x.name == "DonusAcisi")) ac.AddParameter("DonusAcisi", AnimatorControllerParameterType.Float);
            var sm = ac.layers[0].stateMachine;
            // eski karışım ağaçları silinir (yeniden kurulumda alt varlık birikmesin)
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(ac)))
                if (o is BlendTree b && (b.name == "YuruKarisim" || b.name == "KosKarisim")) AssetDatabase.RemoveObjectFromAsset(b);
            BlendTree Agac(string ad, bool kos)
            {
                bool iki = yuruDK != null && kosDK != null; // dönüş klipleri yoksa eski 1B ağaç
                var t = new BlendTree { name = ad, blendType = iki ? BlendTreeType.FreeformCartesian2D : BlendTreeType.Simple1D, blendParameter = "Hiz",
                    blendParameterY = "DonusAcisi", useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(t, ac);
                var c = new System.Collections.Generic.List<ChildMotion>();
                // timeScale: döngü süreleri eşit (Yuru 1,1 sn × 1/1,15; YuruDonus 1,2 sn; Kos 0,8; KosDonus 0,767), ayak evresi kaymaz
                ChildMotion Ek(Motion m, float x, float y, float ts, bool ayna) => new ChildMotion { motion = m, position = new Vector2(x, y), threshold = x, timeScale = ts, mirror = ayna };
                c.Add(Ek(bostaK, 0f, 0f, 1f, false));
                // boşta sütunu da dönüş hızlarında var: ızgara dikdörtgen kalır, eksen ölçekleri farklı (m/sn ↔ derece/sn) olsa da
                // dönerken yürüyüşe boşta pozu karışmaz (ayak kayması artmaz)
                if (iki) { c.Add(Ek(bostaK, 0f, -KlipDonusHizi, 1f, false)); c.Add(Ek(bostaK, 0f, KlipDonusHizi, 1f, false)); }
                c.Add(Ek(yuruK, YuruDogalHiz, 0f, 1.15f, false));
                if (iki) { c.Add(Ek(yuruDK, YuruDogalHiz, -KlipDonusHizi, 1.15f * 1.2f / 1.1f, false)); c.Add(Ek(yuruDK, YuruDogalHiz, KlipDonusHizi, 1.15f * 1.2f / 1.1f, true)); }
                if (kos)
                {
                    c.Add(Ek(kosK, KosuDogalHiz, 0f, 1f, false));
                    if (iki) { c.Add(Ek(kosDK, KosuDogalHiz, KlipDonusHizi, 0.767f / 0.8f, false)); c.Add(Ek(kosDK, KosuDogalHiz, -KlipDonusHizi, 0.767f / 0.8f, true)); }
                }
                t.children = c.ToArray();
                return t;
            }
            foreach (var cs in sm.states)
            {
                if (cs.state.name == "Yuru") { cs.state.motion = Agac("YuruKarisim", false); cs.state.speed = 1f; }
                else if (cs.state.name == "Kos") { cs.state.motion = Agac("KosKarisim", true); cs.state.speed = 1f; }
            }
            EditorUtility.SetDirty(ac);
        }

        /// Kurulu çocuğun denetleyicisine hız karışımını ekler (tam yeniden kurulum gerekmeden; denetleyicinin kimliği değişmez).
        [MenuItem("Yaramaz/Çocuk hız karışımını kur")]
        public static void CocukHareketKarisimiEkle()
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(CocukKlasor + "/Cocuk.controller");
            if (ac == null) { Debug.LogWarning("[Kurucu] Cocuk.controller yok"); return; }
            HareketKarisimi(ac);
            AssetDatabase.SaveAssets();
            Debug.Log("[Kurucu] Çocuk hız karışımı kuruldu");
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
            foreach (var d in CocukYedekHareketler) CocukHareketAyari(d);
            foreach (var d in CocukDurumlari)
            {
                string f = $"{CocukKlasor}/Animasyonlar/Cocuk@{d}.fbx";
                if (!CocukHareketAyari(d)) continue;
                AnimationClip klip = null;
                foreach (var o in AssetDatabase.LoadAllAssetsAtPath(f)) if (o is AnimationClip k && !k.name.StartsWith("__preview")) klip = k;
                var st = sm.AddState(d, new Vector3(300, 60 * i++, 0));
                st.motion = klip; st.iKOnFeet = true;
                if (d == "Yuru") st.speed = 1.15f;
                // Sneak Walk: kaynağın kalça boyuyla ~2,15 boy/sn; çocukta (humanScale 0,48) ~1,04 m/sn → yürüme hızına (1,1) eşit adım
                if (d == "Sinsi") st.speed = 1.06f;
                if (d == "Bosta") { bosta = st; sm.defaultState = st; }
                if (!Dongu(d)) tekSefer.Add(st);
            }
            // iki elle alınca kucakta tutmaya geçer (kucaktan çıkış kodla: ElindekiniAt → Bosta)
            var kucak = System.Array.Find(sm.states, x => x.state.name == "Kucak").state;
            foreach (var st in tekSefer)
            {
                var t = st.AddTransition(st.name == "AlIkiEl" && kucak != null ? kucak : bosta);
                t.hasExitTime = true; t.exitTime = 0.92f; t.duration = 0.2f; t.hasFixedDuration = true;
            }
            DonusDurumlari(ac, sm, bosta);
            HareketKarisimi(ac);
            KolKatmanlari(ac);
            // taban katmanında IK geçişi: eşya alma/sarılma (CocukElleri.OnAnimatorIK)
            var ls = ac.layers; ls[0].iKPass = true; ac.layers = ls;
            AssetDatabase.SaveAssets();
            return ac;
        }
    }
}
