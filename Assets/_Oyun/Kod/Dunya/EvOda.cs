using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Meta ev odasının 3B görünümü (Tasarim/Meta_Ev_Plani.md faz 2–3): zemin + arka ve sol duvar (Kutu3B, seviye odalarıyla
    /// aynı keçe), yerleştirilmiş eşyalar (seviyelerdeki prefablar; oyun bileşenleri sökülür, yalnız görüntü kalır) ve çocuk.
    /// Oda dünyada seviye odasından uzakta kurulur (Kok); kendi kamerası pencere dokusuna çizer. Menü ve Düzenle ekranı
    /// aynı sınıfı kullanır. Izgara hücresi 0,25 m; zemin hücresi (x, y) = (sağa, içeri), duvar hücresi (x, y) = (yatay, yukarı).
    /// </summary>
    public class EvOda : MonoBehaviour
    {
        public const float H = 0.25f;
        public static readonly Vector3 Kok = new(300f, 0f, 300f);

        public EvOdasi Oda { get; private set; }
        public float En => Oda.boyut.x * H;
        public float Derin => Oda.boyut.y * H;
        public float Yuksek => Oda.duvarYukseklik * H;

        /// Kurulan eşyalar (kimlik → nesne).
        public readonly Dictionary<string, GameObject> nesneler = new();
        readonly Dictionary<string, Bounds> sinirlar = new(); // eşyanın kendi (dönmemiş) sınırı, taban-orta noktasına göre

        public static EvOda Kur(EvOdasi oda)
        {
            var g = new GameObject("MetaEv"); g.transform.position = Kok;
            var e = g.AddComponent<EvOda>(); e.Oda = oda;
            e.Yapi();
            foreach (var y in Ev.Esyalar(oda)) if (y.konuldu) e.EsyaKur(y);
            return e;
        }

        void Yapi()
        {
            Kutu("Zemin", new Vector3(En * 0.5f, -0.1f, Derin * 0.5f), new Vector3(En + 0.3f, 0.2f, Derin + 0.3f), Oda.zemin);
            Kutu("DuvarArka", new Vector3(En * 0.5f, Yuksek * 0.5f, Derin + 0.1f), new Vector3(En + 0.4f, Yuksek, 0.2f), Oda.duvar);
            Kutu("DuvarSol", new Vector3(-0.1f, Yuksek * 0.5f, Derin * 0.5f), new Vector3(0.2f, Yuksek, Derin + 0.2f), Oda.duvar * 0.94f);
            // süpürgelik: duvar dibinde koyu şerit
            var sup = Oda.duvar * 0.7f; sup.a = 1f;
            Kutu("SupArka", new Vector3(En * 0.5f, 0.06f, Derin - 0.01f), new Vector3(En, 0.12f, 0.03f), sup);
            Kutu("SupSol", new Vector3(0.01f, 0.06f, Derin * 0.5f), new Vector3(0.03f, 0.12f, Derin), sup);
        }

        void Kutu(string ad, Vector3 yer, Vector3 boy, Color renk)
        {
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(transform, false); g.transform.localPosition = yer;
            var k = g.AddComponent<Kutu3B>(); k.boyut = boy; k.kose = 0.02f; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk;
            g.SetActive(true);
        }

        /// Eşyanın yalnız görüntüsü: prefab pasif bir tutucuda kopyalanır, görüntü dışı bileşenler (oyun, fizik, çarpışma) sökülür,
        /// sonra açılır (Kutu3B ağını kurar). Taban-orta noktası sarmalayıcının merkezine oturur.
        public GameObject Gorsel(EvEsyasi e)
        {
            var sar = new GameObject(e.kimlik); sar.SetActive(false);
            sar.transform.SetParent(transform, false);
            var m = Instantiate(e.model, sar.transform); m.transform.localPosition = Vector3.zero; m.transform.localRotation = Quaternion.Euler(e.donus);
            m.transform.localScale = e.model.transform.localScale * (e.olcek > 0f ? e.olcek : 1f);
            var silinecek = new List<Component>();
            foreach (var c in m.GetComponentsInChildren<Component>(true))
            {
                if (c is Transform || c is MeshFilter || c is Renderer || c is Kutu3B || c is ModelRengi) continue;
                silinecek.Add(c);
            }
            // önce bağımlı olanlar (oyun bileşenleri), sonra fizik
            foreach (var c in silinecek) if (c is MonoBehaviour) DestroyImmediate(c);
            foreach (var c in silinecek) if (c != null && !(c is Rigidbody)) DestroyImmediate(c);
            foreach (var c in silinecek) if (c != null) DestroyImmediate(c);
            foreach (var r in m.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            sar.SetActive(true);
            // sınır: sarmalayıcı dönmemişken
            var b = new Bounds(sar.transform.position, Vector3.zero); bool ilk = true;
            foreach (var r in m.GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            var alt = new Vector3(b.center.x, b.min.y, b.center.z) - sar.transform.position;
            m.transform.position -= alt;
            sinirlar[e.kimlik] = new Bounds(new Vector3(0f, b.size.y * 0.5f, 0f), b.size);
            return sar;
        }

        public Bounds Sinir(string kimlik) => sinirlar.TryGetValue(kimlik, out var b) ? b : new Bounds(Vector3.zero, Vector3.one * H);

        public EvEsyasi Esya(string kimlik)
        {
            if (Oda.esyalar != null) foreach (var e in Oda.esyalar) if (e != null && e.kimlik == kimlik) return e;
            return null;
        }

        /// Kayıttaki yerine kurar (yoksa yeni görüntü üretir).
        public GameObject EsyaKur(Ev.Yer y)
        {
            var e = Esya(y.e); if (e == null) return null;
            if (!nesneler.TryGetValue(y.e, out var g) || g == null) { g = Gorsel(e); nesneler[y.e] = g; }
            Yerlestir(g.transform, e, y.x, y.y, y.yon, (EvYuzey)y.yuzey, y.h);
            return g;
        }

        /// Zemin doluluğu (zemine konmuş eşyaların izleri).
        public bool[,] ZeminDolu(string haric = null)
        {
            var d = new bool[Oda.boyut.x, Oda.boyut.y];
            foreach (var y in Ev.Esyalar(Oda))
            {
                if (!y.konuldu || y.e == haric || y.yuzey != (int)EvYuzey.Zemin) continue;
                var e = Esya(y.e); if (e == null) continue; var iz = Iz(e, y.yon, EvYuzey.Zemin);
                for (int i = y.x; i < y.x + iz.x; i++) for (int j = y.y; j < y.y + iz.y; j++) if (i >= 0 && j >= 0 && i < Oda.boyut.x && j < Oda.boyut.y) d[i, j] = true;
            }
            return d;
        }

        /// İstenen yere en yakın boş zemin alanı (boy kadar hücre).
        public Vector2Int BosHucre(Vector2Int istek, Vector2Int boy)
        {
            var d = ZeminDolu(); Vector2Int en = istek; float enU = float.MaxValue;
            for (int x = 0; x <= Oda.boyut.x - boy.x; x++)
                for (int y = 0; y <= Oda.boyut.y - boy.y; y++)
                {
                    bool bos = true;
                    for (int i = 0; i < boy.x && bos; i++) for (int j = 0; j < boy.y && bos; j++) if (d[x + i, y + j]) bos = false;
                    if (!bos) continue;
                    float u = (new Vector2(x, y) - istek).sqrMagnitude; if (u < enU) { enU = u; en = new Vector2Int(x, y); }
                }
            return en;
        }

        public void EsyaSil(string kimlik)
        {
            if (nesneler.TryGetValue(kimlik, out var g) && g != null) Destroy(g);
            nesneler.Remove(kimlik);
        }

        /// Izgara izi (yöne göre en/derin yer değiştirir).
        public static Vector2Int Iz(EvEsyasi e, int yon, EvYuzey yuzey) => yuzey == EvYuzey.Duvar || yon % 2 == 0 ? e.iz : new Vector2Int(e.iz.y, e.iz.x);

        /// Yerel konum ve dönüş (oda kökünde). Duvar eşyası: yon 0 arka duvar, 1 sol duvar.
        public void Yerlestir(Transform t, EvEsyasi e, int x, int y, int yon, EvYuzey yuzey, float h)
        {
            var iz = Iz(e, yon, yuzey); var b = Sinir(e.kimlik);
            if (yuzey == EvYuzey.Duvar)
            {
                float d = b.size.z * 0.5f;
                if (yon % 2 == 0) { t.localPosition = new Vector3((x + iz.x * 0.5f) * H, y * H, Derin - d); t.localRotation = Quaternion.identity; }
                else { t.localPosition = new Vector3(d, y * H, Derin - (x + iz.x * 0.5f) * H); t.localRotation = Quaternion.Euler(0f, -90f, 0f); }
                return;
            }
            t.localPosition = new Vector3((x + iz.x * 0.5f) * H, h, (y + iz.y * 0.5f) * H);
            t.localRotation = Quaternion.Euler(0f, 180f + yon * 90f, 0f); // varsayılan: ön yüz kameraya (odanın önüne) bakar
        }
    }
}
