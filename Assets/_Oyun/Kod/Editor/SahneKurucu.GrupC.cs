using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Grup C "eğlence ve his" (Seviye 1–10, 2026-12-15, kullanıcı onaylı): bölüm kurulumunun üstüne son düzenlemeler.
    /// • Tekrar azalır: genel oyuncak küpler odaya özgü eşyalarla değişir (salon: top, çocuk odası: resim defteri, mutfak: kaşık,
    ///   koridor: babanın terliği); her biri kendi ret tepkisini verir (Cocuk.Reddet).
    /// • Seviye 8'in salonu 1'inkinden ayrı: vazo yok, kanepe başka renkte, halı başka renkte.
    /// • Kadraj: Seviye 1'de kırmızı bardak açılış karesinde, 8'de sigorta kutusu kadraj kenarında, 5'te kamera yakın,
    ///   10'da çocuk kameradan uzakta başlar.
    /// İçeriği Kur'un sonunda çalışır; tek başına da çağrılabilir (bölüm varlıklarını yerinde düzenler).
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Grup C düzenlemeleri (Seviye 1-10)")]
        public static void GrupC()
        {
            var kok = "Assets/_Oyun/Resources/Bolumler/";
            void Duzenle(string ad, System.Action<BolumVerisi> is_)
            {
                var b = AssetDatabase.LoadAssetAtPath<BolumVerisi>(kok + ad + ".asset") ?? AssetDatabase.LoadAssetAtPath<BolumVerisi>(ArsivYolu(ad + ".asset"));
                if (b == null) { Debug.LogWarning("[GrupC] yok: " + ad); return; }
                is_(b); EditorUtility.SetDirty(b);
            }

            var top = Prefab("Oyuncak/KucukTop"); var defter = Prefab("Esya/KrdResimDefteri");
            var kasik = Prefab("Esya/Kasik"); var terlik = Prefab("Esya/B3_TerlikBaba");

            Duzenle("Bolum01", b =>
            {
                KupDegistir(b, "kup1", top); KupDegistir(b, "kup2", defter);
                // kırmızı bardak (gizli çözüm) açılış karesinde: dolabın üstünden masanın köşesine
                foreach (var y in b.yerlesimler) if (y.prefab != null && y.prefab.name == "PlastikBardak") { y.konum = new Vector3(0.6f, 0.73f, -0.38f); y.aci = 30f; }
            });
            Duzenle("Bolum03", b => KupDegistir(b, "kup1", defter));
            Duzenle("Bolum05", b => KupDegistir(b, "kup1", kasik));
            Duzenle("Sv02", b => KupDegistir(b, "kup1", top));
            Duzenle("Bolum04", b => KupDegistir(b, "kup1", terlik));
            Duzenle("Yn10_Araba", b => { KupDegistir(b, "kup1", kasik); Cikar(b, "kup2"); });
            Duzenle("Bolum02", b =>
            {
                // Seviye 8 salonu: vazo yok (Seviye 1'in vazosu), kanepe yosun yeşili, minderler hardal, ortada oval halı
                Cikar(b, null, "Vazo");
                foreach (var y in b.yerlesimler)
                {
                    if (y.prefab == null) continue;
                    if (y.prefab.name == "Kanepe") y.renk = new Color(0.72f, 0.82f, 0.62f, 1f);
                    if (y.prefab.name.StartsWith("KanepeMinderi")) y.renk = new Color(0.86f, 0.66f, 0.30f, 1f);
                    // sigorta kutusu: varsayılan kadrajın kenarında (görünür ama göze batmaz)
                    if (y.prefab.name == "SigortaKutusu") { y.konum = new Vector3(2.44f, 1.85f, 1.55f); y.aci = 90f; }
                }
                Cikar(b, null, "OvalHali"); // halı tema renginden (üst üste iki halı olmasın)
                b.tema.hali = new Color(0.55f, 0.36f, 0.30f, 1f);
            });
            Duzenle("Bolum04", b => b.kameraYeri = new Vector3(-0.75f, 2.4f, -2.15f)); // koridor: kamera yakın, boş karo az
            Duzenle("Yn10_Araba", b => b.cocukYeri = new Vector3(0.35f, 0f, 0.55f)); // çocuk kameranın dibinde değil, odanın içinde
            AssetDatabase.SaveAssets();
            Debug.Log("[GrupC] Seviye 1-10 düzenlemeleri uygulandı.");
        }

        /// Küp yerleşimini verilen eşyayla değiştirir: aynı yer, aynı açı; eşya yüzeye oturur (taban hizası prefab sınırından).
        static void KupDegistir(BolumVerisi b, string kimlik, GameObject yeni)
        {
            if (yeni == null) return;
            foreach (var y in b.yerlesimler)
            {
                if (y.kimlik != kimlik || y.prefab == null || y.prefab.name != "Kup") continue;
                float yuzey = y.konum.y - 0.09f; // küpün yarı boyu
                y.prefab = yeni; y.kimlik = null; y.renk = new Color(1, 1, 1, 0);
                y.konum = new Vector3(y.konum.x, yuzey + TabanPayi(yeni), y.konum.z);
            }
        }

        static void Cikar(BolumVerisi b, string kimlik, string prefabAdi = null)
        {
            var l = new List<Yerlesim>(b.yerlesimler);
            l.RemoveAll(y => (kimlik != null && y.kimlik == kimlik) || (prefabAdi != null && y.prefab != null && y.prefab.name == prefabAdi));
            b.yerlesimler = l.ToArray();
        }

        /// Prefabın kökünden en alt noktasına uzaklık (eşya yüzeye otursun diye).
        static float TabanPayi(GameObject p)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(p);
            g.transform.position = Vector3.zero; g.transform.rotation = Quaternion.identity;
            float alt = 0f; bool ilk = true;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (ilk) { alt = r.bounds.min.y; ilk = false; } else alt = Mathf.Min(alt, r.bounds.min.y); }
            Object.DestroyImmediate(g);
            return -alt + 0.002f;
        }
    }
}
