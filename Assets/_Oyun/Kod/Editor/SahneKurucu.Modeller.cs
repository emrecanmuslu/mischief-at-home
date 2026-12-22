using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Gerçekçi eşya modelleri (2026-12-15, kullanıcı: "kullanılabilir eşyaların modelleri gerçekçi olsun"; kutulardan çatılmış
    /// saç kurutma, tencere, sprey kutusu vb. yerine). Modeller Blender'da betikle üretilir: Araclar/Blender/esya/esya_modelle.py →
    /// Assets/_Oyun/Modeller/Esya/<Ad>.fbx. Her renk parçası ayrı nesnedir; burada oyunun plastik/düz malzemesi ve parça rengi verilir
    /// (doku yok, tarz odayla aynı). Blender'ın ön yüzü (-Y) Unity'de +z'ye düşer: kök 180° çevrilir, model ön yüzü yerel -z olur.
    /// </summary>
    public static partial class SahneKurucu
    {
        const string EsyaModelYolu = "Assets/_Oyun/Modeller/Esya/";

        static Transform ModelEkle(Transform ust, string model, Vector3 yer, float aci, float olcek, params (string parca, Color renk, KM m)[] boya)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(EsyaModelYolu + model + ".fbx");
            if (fbx == null) { Debug.LogError("[Model] bulunamadı: " + model); return null; }
            var ay = ArayuzAyarlari.Ornek;
            var kok = new GameObject("Model").transform; kok.SetParent(ust, false);
            kok.localPosition = yer; kok.localEulerAngles = new Vector3(0, 180f + aci, 0); kok.localScale = Vector3.one * olcek;
            MeshRenderer enBuyuk = null; float hacim = 0f;
            foreach (var mf in fbx.GetComponentsInChildren<MeshFilter>(true))
            {
                string ad = mf.name; int n = ad.IndexOf('.'); if (n >= 0) ad = ad.Substring(0, n);
                Color renk = Color.white; var m = KM.Plastik;
                foreach (var b in boya) if (b.parca == ad) { renk = b.renk; m = b.m; break; }
                var g = new GameObject(ad); g.transform.SetParent(kok, false);
                // FBX köküne göre dönüşüm (mobil test 3, 2026-12-22, Seviye 7 portmanto): iç içe nesneli FBX'te (mont → düğme/yaka,
                // şemsiye → sap/klips) alt parçanın yerel dönüşümü ebeveynine göredir; düz listeye alınınca ebeveynin yeri/dönüşü
                // kayboluyor, parçalar 0,7 m aşağıda havada kalıyor, eski sınıra oturtma da modeli eziyordu
                var rel = fbx.transform.worldToLocalMatrix * mf.transform.localToWorldMatrix;
                g.transform.localPosition = rel.GetPosition(); g.transform.localRotation = rel.rotation; g.transform.localScale = rel.lossyScale;
                g.AddComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
                var mr = g.AddComponent<MeshRenderer>();
                mr.sharedMaterial = m == KM.Duz ? ay.duzRenk : m == KM.Ahsap ? ay.ahsap : m == KM.Ozel ? ay.plastikSaydam : ay.plastik; // Ozel = saydam (cam, kubbe; renk alfası)
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = true;
                g.AddComponent<ModelRengi>().renk = renk;
                var s = mf.sharedMesh.bounds.size; float h = s.x * s.y * s.z;
                if (h > hacim) { hacim = h; enBuyuk = mr; }
            }
            if (enBuyuk != null) enBuyuk.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On; // gölgeyi yalnız ana gövde verir (performans)
            return kok;
        }

        /// Hazır modelli eşyaya görünmez kutu çarpıştırıcı (eski Kutu3B parçalarının verdiği katılık yerine).
        static BoxCollider KutuCarpisma(Transform ust, string ad, Vector3 merkez, Vector3 boyut)
        {
            var t = Bos(ad, ust, merkez, ust.gameObject.layer); var c = t.gameObject.AddComponent<BoxCollider>(); c.size = boyut; return c;
        }

        static (string, Color, KM) MP(string parca, Color renk) => (parca, renk, KM.Plastik);
        static (string, Color, KM) MD(string parca, Color renk) => (parca, renk, KM.Duz);
    }
}
