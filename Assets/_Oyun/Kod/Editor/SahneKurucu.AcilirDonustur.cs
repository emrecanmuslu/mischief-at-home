using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Entegrasyon Aşama 2b (2026-12-18): kapaklı/çekmeceli küp mobilyayı parçalı FBX ile değiştirir (acilir_mobilyalar_revize).
    /// Eski Acilir nesneleri (kimlik, kilit, yuva, iç hacim) korunur; yalnız hareket eden parça yeni FBX kapağı/çekmecesi olur
    /// (Acilir.parca = yeni parça, çarpıştırıcı onda). Gövde ve sabit parçalar eski sınır kutusuna oturtulmuş statik modeldir.
    /// </summary>
    public static partial class SahneKurucu
    {
        /// Entegrasyon Aşama 2 dönüşümleri kurulum hattının parçasıdır (Yönerge §1.1: prefab elle düzenlenmez): mobilya prefabları
        /// küp kodundan yeniden üretilince bu çağrı onları yeniden gerçek modele çevirir. Zaten çevrilmiş prefaba dokunmaz.
        [MenuItem("Yaramaz/Entegrasyon/Tüm mobilya dönüşümlerini uygula")]
        public static string EntegrasyonMobilyalari()
        {
            var r = KutuModelDonustur() + AcilirModelDonustur() + KitaplikAltDaralt() + IkinciParca("Lavabo", "Kapak_Sol", "lavaboKapakSol") + IkinciParca("Televizyon", "Cekmece_Sol", "tvCekmeceSol") + OcakDugmeYeri();
            Debug.Log("[Kurucu] Entegrasyon mobilyaları:\n" + r);
            return r;
        }

        /// FBX'te iki kapak/çekmece var, eski prefabta tek Acilir vardı (Lavabo, TV sehpası): ikinci parça da açılır olur.
        /// Aynı türde, aynı açılış ölçüsünde (yönü kendi menteşesine göre); kendi kimliği var, bölüm verisi ona bağlanmaz.
        static string IkinciParca(string prefab, string parcaAdi, string kimlik)
        {
            string yol = $"{PrefabKok}/Mobilya/{prefab}.prefab"; var kok = PrefabUtility.LoadPrefabContents(yol); string sonuc;
            try
            {
                var p = kok.transform.Find("Model/" + parcaAdi); var ilk = kok.GetComponentInChildren<Acilir>(true);
                if (p == null || ilk == null) sonuc = "yok";
                else if (p.GetComponent<Acilir>() is Acilir var_ && !(var_.tur == Acilir.Tur.Cekmece && p.parent.TransformVector(var_.acikKayma).z > 0f)) sonuc = "zaten açılır";
                else if (p.GetComponent<Acilir>() is Acilir eski) { eski.acikKayma = p.parent.InverseTransformVector(ilk.parca.parent.TransformVector(ilk.acikKayma)); PrefabUtility.SaveAsPrefabAsset(kok, yol); sonuc = "kayma yönü düzeltildi " + eski.acikKayma; }
                else
                {
                    var a = p.gameObject.AddComponent<Acilir>();
                    a.kimlik = kimlik; a.tur = ilk.tur; a.parca = p; a.sure = ilk.sure;
                    if (a.tur == Acilir.Tur.Kapak) { a.acikDonus = KapakDonus(p, ilk.acikDonus); a.icBoyut = Vector3.zero; } // iç hacim ilk kapakta: eşya iki kez sayılmasın
                    else { a.acikKayma = p.parent.InverseTransformVector(ilk.parca.parent.TransformVector(ilk.acikKayma)); a.icMerkez = ilk.icMerkez; a.icBoyut = ilk.icBoyut; } // kayma ilk çekmeceyle aynı dünya yönünde (Model düğümü 180° dönük, ölçekli)
                    if (p.GetComponent<Collider>() == null) { var mf = p.GetComponent<MeshFilter>(); var c = p.gameObject.AddComponent<BoxCollider>(); if (mf != null && mf.sharedMesh != null) { c.center = mf.sharedMesh.bounds.center; c.size = mf.sharedMesh.bounds.size; } }
                    PrefabUtility.SaveAsPrefabAsset(kok, yol); sonuc = "açılır yapıldı " + a.acikDonus + a.acikKayma;
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
            return $"{prefab}/{parcaAdi}: {sonuc}\n";
        }

        /// Ocak düğme koruyucusunun yuvası ocak modelinin gerçek düğmelerine hizalanır (2026-12-22, A2: kubbe saydam olunca kapağın
        /// panelin 5 cm önünde havada durduğu, kabartmalarının düğmelere denk gelmediği görüldü). Düğmelerin (Model/Dugme_*) ortası
        /// ve arka yüzü ölçülür: kapağın kökü arka yüzü (panele yaslanır), kabartma ortası kökün 6 mm altında.
        static string OcakDugmeYeri()
        {
            string yol = $"{PrefabKok}/Mobilya/MtfOcak.prefab"; var kok = PrefabUtility.LoadPrefabContents(yol); string sonuc = "yok";
            try
            {
                var y = kok.transform.Find("DugmeYeri"); var m = kok.transform.Find("Model");
                Vector3 en = Vector3.positiveInfinity, ek = Vector3.negativeInfinity; int n = 0;
                if (m != null)
                    foreach (var mf in m.GetComponentsInChildren<MeshFilter>(true))
                    {
                        if (!mf.name.StartsWith("Dugme_") || mf.sharedMesh == null) continue;
                        var b = mf.sharedMesh.bounds; n++;
                        for (int i = 0; i < 8; i++)
                        {
                            var c = b.center + Vector3.Scale(b.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1));
                            var p = kok.transform.InverseTransformPoint(mf.transform.TransformPoint(c)); en = Vector3.Min(en, p); ek = Vector3.Max(ek, p);
                        }
                    }
                if (y != null && n > 0)
                {
                    // düğmelerin sınır ortası (x, y), arka yüzü (z): kapağın kökü panele yaslanır
                    var yeni = new Vector3((en.x + ek.x) * 0.5f, (en.y + ek.y) * 0.5f + 0.006f, ek.z);
                    if ((y.localPosition - yeni).sqrMagnitude > 1e-8f) { sonuc = y.localPosition.ToString("F4") + " → " + yeni.ToString("F4"); y.localPosition = yeni; PrefabUtility.SaveAsPrefabAsset(kok, yol); }
                    else sonuc = "zaten hizalı " + yeni.ToString("F4");
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
            return "MtfOcak/DugmeYeri: " + sonuc + "\n";
        }

        /// Kitaplık alt gövde çarpıştırıcısı yeni alt kapakların önüne taşıyor, dokunmayı yutuyordu: derinliği kapak kalınlığı kadar kısalır.
        static string KitaplikAltDaralt()
        {
            string yol = $"{PrefabKok}/Mobilya/Kitaplik.prefab"; var kok = PrefabUtility.LoadPrefabContents(yol); bool degisti = false;
            try
            {
                if (kok.transform.Find("Model") != null)
                    foreach (var c in kok.GetComponentsInChildren<BoxCollider>(true))
                        if (c.name == "Alt" && c.size.z > 0.55f) { c.size = new Vector3(c.size.x, c.size.y, c.size.z - 0.08f); c.center += new Vector3(0f, 0f, 0.04f); degisti = true; }
                if (degisti) PrefabUtility.SaveAsPrefabAsset(kok, yol);
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
            return "Kitaplik Alt çarpıştırıcısı: " + (degisti ? "daraltıldı" : "zaten uygun") + "\n";
        }

        [MenuItem("Yaramaz/Entegrasyon/Açılır mobilyaları modele çevir")]
        public static string AcilirModelDonustur()
        {
            var liste = new (string prefab, string fbx, string[] haric)[] {
                ("Gardirop", "Mob_Gardirop", null), ("Kitaplik", "Mob_Kitaplik", null), ("CekmeceliDolap", "Mob_CekmeceliDolap", null),
                ("MtfBuzdolabi", "Yapi_BuzdolabiRetro", null), ("AynaDolabi", "Yapi_AynaDolabi", null), ("KrdKonsol", "Yapi_DresuarAyna", new[] { "Ayna", "AynaCerceve" }),
                ("MtfTezgahCekmeceli", "Yapi_MutfakTezgahTekil", null), ("MtfTezgahKilitli", "Yapi_MutfakTezgahTekil", null),
                ("Televizyon", "Yapi_TVUnitesi", new[] { "TV", "Ekran" }), ("Lavabo", "Yapi_BanyoLavaboSeti", new[] { "AynaDolabi_Govde", "AynaDolabi_Kapak", "AynaDolabi_Cam", "AynaDolabi_Kapak_Kulp" }), ("MtfOcak", "Yapi_MutfakOcakFirin", null) };
            var sb = new System.Text.StringBuilder();
            foreach (var (p, f, h) in liste) { try { sb.AppendLine(AcilirDonustur(p, f, h)); } catch (System.Exception e) { sb.AppendLine(p + ": HATA " + e.Message); } }
            // Aşama 2 kalan (2026-12-19): kodla kurulan kapaklı dolaplar ve komodin (uret_kalan.py, mobilya_yenileme klasörü)
            foreach (var (p, f) in new[] { ("KapakliDolap", "Mob_KapakliDolap"), ("B2_TemizlikDolabi", "Mob_TemizlikDolabi"), ("KucukDolap", "Mob_KucukDolap") })
            { try { sb.AppendLine(AcilirDonustur(p, f, null, "mobilya_yenileme")); } catch (System.Exception e) { sb.AppendLine(p + ": HATA " + e.Message); } }
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }

        /// Televizyon cihazı (Tv alt nesnesi) FBX'e geçmez: ekran/anten mantığı eski nesnede kalır.
        static bool KorunanAlt(Transform t) { for (var q = t; q != null; q = q.parent) if (q.name == "Tv") return true; return false; }

        static readonly HashSet<string> SadeBilesen = new() { "Transform", "MeshFilter", "MeshRenderer", "Kutu3B", "BoxCollider", "MeshCollider" };

        static string AcilirDonustur(string prefab, string fbx, string[] haric, string klasor = "acilir_mobilyalar_revize")
        {
            string hedef = EsyaModelYolu + fbx + ".fbx";
            if (!File.Exists(hedef)) { File.Copy($"Araclar/Blender/{klasor}/{fbx}.fbx", hedef); AssetDatabase.ImportAsset(hedef); }
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(hedef);
            string yol = $"{PrefabKok}/Mobilya/{prefab}.prefab";
            var kok = PrefabUtility.LoadPrefabContents(yol);
            try
            {
                var kr = kok.transform;
                if (kr.Find("Model") != null) return prefab + ": zaten model";
                var aciliyor = new List<Acilir>(kok.GetComponentsInChildren<Acilir>(true));
                if (aciliyor.Count == 0) return prefab + ": Acilir yok";
                // 1) eski sınır kutuları (tümü) ve her Acilir'in hareketli görsel merkezi
                Bounds eski = default; bool ilk = true;
                foreach (var k in kok.GetComponentsInChildren<Kutu3B>(true)) { var mr = k.GetComponent<MeshRenderer>(); if (mr == null || KorunanAlt(k.transform)) continue; var b = KokYerel(kr, mr.bounds); if (ilk) { eski = b; ilk = false; } else eski.Encapsulate(b); }
                var eskiMerkez = new List<Vector3>();
                foreach (var a in aciliyor)
                {
                    Bounds b = default; bool i0 = true;
                    foreach (var k in a.parca.GetComponentsInChildren<Kutu3B>(true)) { var mr = k.GetComponent<MeshRenderer>(); if (mr == null || k.name.StartsWith("Miknatis")) continue; var bb = KokYerel(kr, mr.bounds); if (i0) { b = bb; i0 = false; } else b.Encapsulate(bb); }
                    eskiMerkez.Add(i0 ? kr.InverseTransformPoint(a.parca.position) : b.center);
                }
                // 2) FBX örneği, renkler, ölçek oturtma
                var mdl = (GameObject)PrefabUtility.InstantiatePrefab(model); PrefabUtility.UnpackPrefabInstance(mdl, PrefabUnpackMode.OutermostRoot, InteractionMode.AutomatedAction);
                mdl.name = "Model"; mdl.transform.SetParent(kr, false); mdl.transform.localPosition = Vector3.zero; mdl.transform.localEulerAngles = new Vector3(0, 180f, 0);
                if (haric != null) foreach (var t in new List<Transform>(mdl.GetComponentsInChildren<Transform>(true))) if (t != null && System.Array.IndexOf(haric, t.name) >= 0) Object.DestroyImmediate(t.gameObject);
                var ay = ArayuzAyarlari.Ornek; MeshRenderer enBuyuk = null; float hacim = 0;
                foreach (var mr in mdl.GetComponentsInChildren<MeshRenderer>(true))
                {
                    var m = mr.sharedMaterial; Color c = Color.white; if (m != null) c = m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : m.color;
                    string ad = mr.name.ToLower();
                    mr.sharedMaterial = ad.Contains("ahsap") || ad.Contains("tahta") ? ay.ahsap : ay.plastik;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = true;
                    mr.gameObject.AddComponent<ModelRengi>().renk = c;
                    var s = mr.GetComponent<MeshFilter>().sharedMesh.bounds.size; float h = s.x * s.y * s.z; if (h > hacim) { hacim = h; enBuyuk = mr; }
                }
                if (enBuyuk != null) enBuyuk.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                var yeni = ModelSinir(kr, mdl.transform);
                var oran = new Vector3(eski.size.x / yeni.size.x, eski.size.y / yeni.size.y, eski.size.z / yeni.size.z);
                if (Mathf.Max(oran.x, oran.y, oran.z) > 1.6f || Mathf.Min(oran.x, oran.y, oran.z) < 0.55f) return $"{prefab}: ATLANDI ölçü uyuşmuyor oran {oran:F2} (eski {eski.size:F2} yeni {yeni.size:F2})";
                mdl.transform.localScale = oran; yeni = ModelSinir(kr, mdl.transform);
                mdl.transform.localPosition = new Vector3(eski.center.x - yeni.center.x, eski.min.y - yeni.min.y, eski.center.z - yeni.center.z);
                // 3) hareketli parça adayları (FBX'in üst düzey Kapak*/Cekmece* düğümleri)
                var adaylar = new List<Transform>();
                foreach (var t in mdl.GetComponentsInChildren<Transform>(true))
                    if (t != mdl.transform && (t.name.StartsWith("Kapak") || t.name.StartsWith("Cekmece") || t.name.StartsWith("FirinKapak")) && t.GetComponent<MeshRenderer>() != null && !t.name.EndsWith("Kulp") && !t.name.EndsWith("IcKutu") && !t.name.EndsWith("Ayna") && !t.name.EndsWith("Cam"))
                        adaylar.Add(t);
                if (adaylar.Count < aciliyor.Count) return $"{prefab}: ATLANDI hareketli parça {adaylar.Count} < Acilir {aciliyor.Count}";
                var sonuc = new System.Text.StringBuilder();
                // 4) eşleştir ve bağla
                var koruma = new List<(Transform, Transform)>();
                for (int i = 0; i < aciliyor.Count; i++)
                {
                    var a = aciliyor[i]; Transform D = null; float en = float.MaxValue;
                    foreach (var d in adaylar) { var dm = d.GetComponent<MeshRenderer>(); var c = kr.InverseTransformPoint(dm.bounds.center); float u = (c - eskiMerkez[i]).sqrMagnitude; if (u < en) { en = u; D = d; } }
                    adaylar.Remove(D);
                    var eskiParca = a.parca;
                    // eski parçadaki oynanış nesneleri (yuva, kilit simgesi…) ve mıknatıslar D'ye taşınır
                    var tasi = new List<Transform>();
                    foreach (var t in eskiParca.GetComponentsInChildren<Transform>(true))
                    {
                        if (t == eskiParca) continue;
                        bool ozel = false; foreach (var c in t.GetComponents<Component>()) if (c != null && !SadeBilesen.Contains(c.GetType().Name)) ozel = true;
                        if (ozel || t.name.StartsWith("Miknatis")) tasi.Add(t);
                    }
                    foreach (var t in tasi) if (t != null) t.SetParent(D, true);
                    D.SetParent(a.transform, true);
                    // eski görseller ve çarpıştırıcılar
                    if (eskiParca != a.transform) Object.DestroyImmediate(eskiParca.gameObject);
                    else for (int k = a.transform.childCount - 1; k >= 0; k--) { var ch = a.transform.GetChild(k); if (ch != D && !tasi.Contains(ch) && ch.GetComponent<Acilir>() == null) Object.DestroyImmediate(ch.gameObject); }
                    foreach (var c in a.GetComponents<Collider>()) Object.DestroyImmediate(c);
                    a.parca = D;
                    var mf = D.GetComponent<MeshFilter>(); var bc = D.gameObject.AddComponent<BoxCollider>(); bc.center = mf.sharedMesh.bounds.center; bc.size = mf.sharedMesh.bounds.size;
                    // yön: kapakta serbest kenar öne (-z) açılsın; çekmecede öne kayma (-z, ana eksen)
                    if (a.tur == Acilir.Tur.Kapak)
                    {
                        a.acikDonus = KapakDonus(D, a.acikDonus);
                    }
                    else
                    {
                        a.acikKayma = new Vector3(0, 0, -Mathf.Abs(a.acikKayma.z));
                        var ic = D.Find(D.name + "_IcKutu");
                        if (ic != null) { var ib = ic.GetComponent<MeshRenderer>().bounds; var c0 = D.InverseTransformPoint(ib.center); a.icMerkez = c0; var sz = ic.GetComponent<MeshFilter>().sharedMesh.bounds.size; a.icBoyut = new Vector3(Mathf.Abs(sz.x) * 0.8f, Mathf.Max(0.05f, Mathf.Abs(sz.y) * 0.8f), Mathf.Abs(sz.z) * 0.8f); }
                    }
                    EditorUtility.SetDirty(a);
                    sonuc.Append($"{a.name}→{D.name} ");
                }
                // 5) eski sabit parçaların görseli kalkar (çarpıştırıcı kalır)
                foreach (var k in kok.GetComponentsInChildren<Kutu3B>(true))
                {
                    if (k == null || k.name.StartsWith("Miknatis") || KorunanAlt(k.transform)) continue;
                    var go = k.gameObject;
                    foreach (var t in new System.Type[] { typeof(Kutu3B), typeof(MeshRenderer), typeof(MeshFilter) }) { var c = go.GetComponent(t); if (c != null) Object.DestroyImmediate(c); }
                }
                PrefabUtility.SaveAsPrefabAsset(kok, yol);
                return $"{prefab}: tamam oran {oran:F2} | {sonuc}";
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        /// FBX düğümlerinin kendi dönüşü olabilir (Blender→Unity): menteşe ekseni (dünyada dikey; fırın kapağında yatay) parçanın
        /// yerel eksenlerinden hangisine denk geliyorsa dönüş o eksende verilir; yön, serbest kenar öne (-z) gelecek şekilde seçilir.
        static Vector3 KapakDonus(Transform D, Vector3 eski)
        {
            bool xE = Mathf.Abs(eski.x) > Mathf.Max(Mathf.Abs(eski.y), Mathf.Abs(eski.z));
            float aci = Mathf.Max(Mathf.Abs(eski.x), Mathf.Abs(eski.y), Mathf.Abs(eski.z));
            var yerel = Quaternion.Inverse(D.rotation) * (xE ? Vector3.right : Vector3.up);
            int ax = 0; float en = 0; for (int i = 0; i < 3; i++) if (Mathf.Abs(yerel[i]) > en) { en = Mathf.Abs(yerel[i]); ax = i; }
            var eksen = Vector3.zero; eksen[ax] = 1f;
            var pivot = D.position; var cD = D.GetComponent<MeshRenderer>().bounds.center;
            float Z(float d) { var q = D.rotation * Quaternion.AngleAxis(d, eksen) * Quaternion.Inverse(D.rotation); return (pivot + q * (cD - pivot)).z; }
            float sg = Z(aci) < Z(-aci) ? aci : -aci;
            return eksen * sg;
        }

        [MenuItem("Yaramaz/Entegrasyon/Kapak yönlerini düzelt")]
        public static string KapakYonleriniDuzelt()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var n in new[] { "Gardirop", "Kitaplik", "MtfBuzdolabi", "AynaDolabi", "MtfTezgahCekmeceli", "MtfTezgahKilitli", "Lavabo", "MtfOcak" })
            {
                string yol = $"{PrefabKok}/Mobilya/{n}.prefab"; var kok = PrefabUtility.LoadPrefabContents(yol);
                try
                {
                    foreach (var a in kok.GetComponentsInChildren<Acilir>(true))
                    {
                        if (a.tur != Acilir.Tur.Kapak || a.parca == null || a.parca.GetComponent<MeshRenderer>() == null) continue;
                        var yeni = KapakDonus(a.parca, a.acikDonus); sb.Append($"{n}/{a.name}: {a.acikDonus} → {yeni}; "); a.acikDonus = yeni; EditorUtility.SetDirty(a);
                    }
                    PrefabUtility.SaveAsPrefabAsset(kok, yol);
                }
                finally { PrefabUtility.UnloadPrefabContents(kok); }
                sb.AppendLine();
            }
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }
    }
}
