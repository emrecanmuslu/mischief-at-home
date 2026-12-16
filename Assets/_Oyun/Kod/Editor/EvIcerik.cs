using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// Meta ev içeriği (faz 5): ilk iki oda (Mutfak, Salon), seviyelerdeki mevcut prefablardan. Izgara izi ve üst yüzey
    /// yüksekliği modelin sınırlarından hesaplanır (hücre 0,25 m). Yeniden çalıştırmak varlıkları günceller (kimlik korunur).
    public static class EvIcerik
    {
        const string Kok = "Assets/_Oyun/Resources/Ev", Pre = "Assets/_Oyun/Prefablar/";
        public const float Hucre = 0.25f;

        struct T { public string k, tr, yol; public int f; public EvYuzey y; public bool capa, ust; public T(string k, string tr, string yol, int f, EvYuzey y, bool capa = false, bool ust = false) { this.k = k; this.tr = tr; this.yol = yol; this.f = f; this.y = y; this.capa = capa; this.ust = ust; } }

        static readonly T[] Mutfak =
        {
            new("ocak", "Ocak", "Mobilya/MtfOcak", 8, EvYuzey.Zemin, capa: true, ust: true),
            new("buzdolabi", "Buzdolabı", "Mobilya/MtfBuzdolabi", 8, EvYuzey.Zemin),
            new("tezgah", "Çekmeceli tezgâh", "Mobilya/MtfTezgahCekmeceli", 6, EvYuzey.Zemin, ust: true),
            new("masa", "Mutfak masası", "Mobilya/Masa", 6, EvYuzey.Zemin, ust: true),
            new("sandalye", "Sandalye", "Mobilya/Sandalye", 4, EvYuzey.Zemin),
            new("raf", "Duvar rafı", "Mobilya/MtfDuvarRafi", 4, EvYuzey.Duvar, ust: true),
            new("saat", "Duvar saati", "Esya/Sv8DuvarSaati", 3, EvYuzey.Duvar),
            new("tabure", "Tabure", "Esya/MtfTabure", 2, EvYuzey.Zemin),
            new("ekmek", "Ekmek kutusu", "Esya/MtfEkmekKutusu", 2, EvYuzey.Ust),
            new("tencere", "Tencere", "Esya/MtfTencere", 2, EvYuzey.Ust),
            new("kavanoz", "Kurabiye kavanozu", "Esya/MtfKavanoz", 2, EvYuzey.Ust),
            new("papatya", "Papatya demeti", "Esya/PapatyaDemeti", 2, EvYuzey.Ust),
        };
        static readonly T[] Salon =
        {
            new("kanepe", "Kanepe", "Mobilya/Kanepe", 8, EvYuzey.Zemin, capa: true),
            new("koltuk", "Koltuk", "Mobilya/Koltuk", 6, EvYuzey.Zemin),
            new("televizyon", "Televizyon", "Mobilya/Televizyon", 6, EvYuzey.Zemin | EvYuzey.Ust),
            new("kitaplik", "Kitaplık", "Mobilya/Kitaplik", 6, EvYuzey.Zemin),
            new("kucukdolap", "Küçük dolap", "Mobilya/KucukDolap", 4, EvYuzey.Zemin, ust: true),
            new("hali", "Oval halı", "Mobilya/OvalHali", 4, EvYuzey.Zemin, ust: true),
            new("lamba", "Ayaklı lamba", "Mobilya/Lamba", 4, EvYuzey.Zemin),
            new("tablo", "Tablo", "Mobilya/Tablo", 3, EvYuzey.Duvar),
            new("kucuktablo", "Küçük tablo", "Mobilya/KucukTablo", 2, EvYuzey.Duvar),
            new("saksi", "Saksı", "Mobilya/Sv8Saksi", 2, EvYuzey.Zemin | EvYuzey.Ust),
            new("kaktus", "Kaktüs", "Mobilya/Kaktus", 2, EvYuzey.Ust),
            new("vazo", "Vazo", "Esya/Vazo", 2, EvYuzey.Ust),
        };

        [MenuItem("Yaramaz/Ev/İçeriği kur (Mutfak, Salon)")]
        public static void Kur()
        {
            Directory.CreateDirectory(Kok + "/Odalar"); Directory.CreateDirectory(Kok + "/Esyalar");
            // her odanın şekli farklı (kullanıcı kararı 2026-12-16); ilk satır en arka sıra
            string R(string a, int n) { var b = new System.Text.StringBuilder(); for (int i = 0; i < n; i++) b.Append(a).Append('\n'); return b.ToString(); }
            string S(int bos, int dolu, int bos2 = 0) => new string('.', bos) + new string('#', dolu) + new string('.', bos2);
            var mutfak = Oda("Mutfak", "ev.oda.mutfak", "Mutfak", Mutfak, new Color(0.93f, 0.86f, 0.74f), new Color(0.78f, 0.60f, 0.44f),
                new Vector2Int(16, 12), R(S(0, 16), 8) + R(S(0, 10, 6), 4), new Color(0.72f, 0.34f, 0.25f));
            var salon = Oda("Salon", "ev.oda.salon", "Salon", Salon, new Color(0.80f, 0.86f, 0.80f), new Color(0.72f, 0.55f, 0.40f),
                new Vector2Int(18, 14), R(S(5, 13), 4) + R(S(0, 18), 10), new Color(0.55f, 0.36f, 0.30f));
            var cocuk = Oda("CocukOdasi", "ev.oda.cocuk", "Çocuk odası", new T[0], new Color(0.82f, 0.80f, 0.90f), new Color(0.74f, 0.62f, 0.50f),
                new Vector2Int(14, 14), R(S(0, 14), 10) + S(1, 13) + "\n" + S(2, 12) + "\n" + S(3, 11) + "\n" + S(4, 10), new Color(0.45f, 0.50f, 0.62f));
            var banyo = Oda("Banyo", "ev.oda.banyo", "Banyo", new T[0], new Color(0.80f, 0.90f, 0.92f), new Color(0.85f, 0.85f, 0.82f),
                new Vector2Int(10, 10), R(S(0, 10), 7) + R("####..####", 3), new Color(0.62f, 0.32f, 0.28f));
            var yatak = Oda("YatakOdasi", "ev.oda.yatak", "Yatak odası", new T[0], new Color(0.92f, 0.84f, 0.82f), new Color(0.70f, 0.52f, 0.40f),
                new Vector2Int(18, 12), R(S(3, 12, 3), 4) + R(S(0, 18), 8), new Color(0.50f, 0.40f, 0.34f));
            var sira = new[] { mutfak, salon, cocuk, banyo, yatak };
            // odalar adada çapraz dizilir (ekranda yan yana görünsünler): her oda öncekinin sağ-arkasında
            var k = Vector2Int.zero;
            foreach (var o in sira) { o.konum = k; EditorUtility.SetDirty(o); k += new Vector2Int(15, 15); }
            var l = AssetDatabase.LoadAssetAtPath<EvListesi>(Kok + "/EvListesi.asset");
            if (l == null) { l = ScriptableObject.CreateInstance<EvListesi>(); AssetDatabase.CreateAsset(l, Kok + "/EvListesi.asset"); }
            l.odalar = System.Array.ConvertAll(sira, o => o.name);
            EditorUtility.SetDirty(l); AssetDatabase.SaveAssets();
            Debug.Log("[Ev] içerik kuruldu: " + sira.Length + " oda");
        }

        static EvOdasi Oda(string ad, string anahtar, string tr, T[] liste, Color duvar, Color zemin, Vector2Int boyut, string sekil, Color cati)
        {
            string yol = Kok + "/Odalar/" + ad + ".asset";
            var o = AssetDatabase.LoadAssetAtPath<EvOdasi>(yol);
            if (o == null) { o = ScriptableObject.CreateInstance<EvOdasi>(); AssetDatabase.CreateAsset(o, yol); }
            o.adAnahtar = anahtar; o.adTr = tr; o.duvar = duvar; o.zemin = zemin; o.boyut = boyut; o.duvarYukseklik = 10; o.sekil = sekil.TrimEnd('\n'); o.cati = cati;
            var es = new List<EvEsyasi>();
            foreach (var t in liste)
            {
                var pre = AssetDatabase.LoadAssetAtPath<GameObject>(Pre + t.yol + ".prefab");
                if (pre == null) { Debug.LogWarning("[Ev] prefab yok: " + t.yol); continue; }
                string ey = Kok + "/Esyalar/" + ad + "_" + t.k + ".asset";
                var e = AssetDatabase.LoadAssetAtPath<EvEsyasi>(ey);
                if (e == null) { e = ScriptableObject.CreateInstance<EvEsyasi>(); AssetDatabase.CreateAsset(e, ey); }
                e.kimlik = ad.ToLowerInvariant() + "." + t.k; e.adAnahtar = "ev.esya." + t.k; e.adTr = t.tr; e.fiyat = t.f; e.yuzey = t.y;
                e.capa = t.capa; e.ustuneKonur = t.ust; e.model = pre; if (e.olcek <= 0f) e.olcek = 1f;
                var b = Sinir(pre, e.olcek);
                bool duvarda = (t.y & EvYuzey.Duvar) != 0;
                e.iz = duvarda ? new Vector2Int(Mathf.Max(1, Mathf.CeilToInt(b.size.x / Hucre - 0.1f)), Mathf.Max(1, Mathf.CeilToInt(b.size.y / Hucre - 0.1f)))
                               : new Vector2Int(Mathf.Max(1, Mathf.CeilToInt(b.size.x / Hucre - 0.1f)), Mathf.Max(1, Mathf.CeilToInt(b.size.z / Hucre - 0.1f)));
                e.ustYukseklik = b.max.y;
                EditorUtility.SetDirty(e); es.Add(e);
            }
            o.esyalar = es.ToArray(); EditorUtility.SetDirty(o);
            return o;
        }

        /// Modelin (yalnız görünen parçalar) yerel sınırları; taban y=0 kabul edilir.
        public static Bounds Sinir(GameObject pre, float olcek)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(pre);
            g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); g.transform.localScale *= olcek;
            var b = new Bounds(Vector3.zero, Vector3.zero); bool ilk = true;
            foreach (var r in g.GetComponentsInChildren<Renderer>()) { if (!r.enabled || r is ParticleSystemRenderer) continue; if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            Object.DestroyImmediate(g);
            return b;
        }
    }
}
