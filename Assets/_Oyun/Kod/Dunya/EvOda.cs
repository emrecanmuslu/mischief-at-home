using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Meta ev odasının 3B görünümü (Tasarim/Meta_Ev_Plani.md): odanın şekline (maske) göre zemin ve duvarlar (Kutu3B, seviye
    /// odalarıyla aynı keçe), yerleştirilmiş eşyalar (seviyelerdeki prefablar; oyun bileşenleri sökülür, yalnız görüntü kalır).
    /// Ev, dünyada seviye odasından uzakta (Kok) kurulur; menü ve Düzenle ekranı aynı sınıfı kullanır. Izgara hücresi 0,25 m; zemin hücresi (x, y) = (sağa, içeri), duvar hücresi (x, y) = (yatay, yukarı).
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

        /// Açık oda: Sims kesiti (arka ve sol duvar tam, ön ve sağ duvar alçak), eşyalarıyla. Kilitli oda: dört yanı kapalı,
        /// çatılı, üstünde kilit; içi kurulmaz.
        public bool AcikOda { get; private set; }
        public Vector3 Merkez => transform.position + new Vector3(En * 0.5f, 0f, Derin * 0.5f);

        public static EvOda Kur(EvOdasi oda, Transform ust, bool acik)
        {
            var g = new GameObject("Oda_" + oda.kimlik); g.transform.SetParent(ust, false);
            g.transform.localPosition = new Vector3(oda.konum.x * H, 0f, oda.konum.y * H);
            var e = g.AddComponent<EvOda>(); e.Oda = oda; e.AcikOda = acik;
            e.Yapi();
            if (acik) foreach (var y in Ev.Esyalar(oda)) if (y.konuldu) e.EsyaKur(y);
            return e;
        }

        void Yapi()
        {
            int nx = Oda.boyut.x, ny = Oda.boyut.y;
            // zemin: satırlardaki dolu aralıklar, alt alta aynı olanlar birleşir (az parça)
            var acikAralik = new Dictionary<(int, int), int>(); // (x0,x1) -> başladığı y
            void Kapat(int x0, int x1, int y0, int y1)
            {
                Kutu("Zemin", new Vector3((x0 + x1) * 0.5f * H, -0.1f, (y0 + y1) * 0.5f * H), new Vector3((x1 - x0) * H + 0.02f, 0.2f, (y1 - y0) * H + 0.02f), Oda.zemin);
                if (!AcikOda) Cati(x0, x1, y0, y1);
            }
            for (int y = 0; y <= ny; y++)
            {
                var bu = new List<(int, int)>();
                if (y < ny) for (int x = 0; x < nx;) { if (!Oda.Hucre(x, y)) { x++; continue; } int x0 = x; while (x < nx && Oda.Hucre(x, y)) x++; bu.Add((x0, x)); }
                foreach (var k in new List<(int, int)>(acikAralik.Keys)) if (!bu.Contains(k)) { Kapat(k.Item1, k.Item2, acikAralik[k], y); acikAralik.Remove(k); }
                foreach (var k in bu) if (!acikAralik.ContainsKey(k)) acikAralik[k] = y;
            }
            // duvarlar: şeklin sınır kenarları, aynı yöndeki ardışık kenarlar tek parça
            float alcak = 0.3f, t = 0.12f;
            Color ic = Oda.duvar, icSol = Oda.duvar * 0.94f, dis = new(0.90f, 0.84f, 0.74f);
            ic.a = icSol.a = 1f;
            for (int y = 0; y <= ny; y++) // yatay kenarlar (z = y)
                for (int yon = 0; yon < 2; yon++)
                    for (int x = 0; x < nx;)
                    {
                        bool Kenar(int i) => yon == 0 ? Oda.Hucre(i, y - 1) && !Oda.Hucre(i, y) : !Oda.Hucre(i, y - 1) && Oda.Hucre(i, y);
                        if (!Kenar(x)) { x++; continue; }
                        int x0 = x; while (x < nx && Kenar(x)) x++;
                        bool arka = yon == 0; // içeriden bakınca arka duvar (kameradan uzak)
                        float h = AcikOda && !arka ? alcak : Yuksek;
                        float z = y * H + (arka ? t * 0.5f : -t * 0.5f);
                        Kutu(arka ? "DuvarArka" : "DuvarOn", new Vector3((x0 + x) * 0.5f * H, h * 0.5f, z), new Vector3((x - x0) * H + t * 2f, h, t), AcikOda ? (arka ? ic : ic) : dis);
                    }
            for (int x = 0; x <= nx; x++) // dikey kenarlar (x = x)
                for (int yon = 0; yon < 2; yon++)
                    for (int y = 0; y < ny;)
                    {
                        bool Kenar(int j) => yon == 0 ? !Oda.Hucre(x - 1, j) && Oda.Hucre(x, j) : Oda.Hucre(x - 1, j) && !Oda.Hucre(x, j);
                        if (!Kenar(y)) { y++; continue; }
                        int y0 = y; while (y < ny && Kenar(y)) y++;
                        bool sol = yon == 0;
                        float h = AcikOda && !sol ? alcak : Yuksek;
                        float xx = x * H + (sol ? -t * 0.5f : t * 0.5f);
                        Kutu(sol ? "DuvarSol" : "DuvarSag", new Vector3(xx, h * 0.5f, (y0 + y) * 0.5f * H), new Vector3(t, h, (y - y0) * H + t * 2f), AcikOda ? icSol : dis * 0.93f);
                    }
            if (!AcikOda) Kilit();
        }

        /// Kilitli odanın çatısı: zemin parçası başına basamaklı (üç kat) keçe çatı, saçaklı.
        void Cati(int x0, int x1, int y0, int y1)
        {
            float w = (x1 - x0) * H, d = (y1 - y0) * H, cx = (x0 + x1) * 0.5f * H, cz = (y0 + y1) * 0.5f * H;
            for (int k = 0; k < 3; k++)
            {
                float ic = k * Mathf.Min(w, d) * 0.16f, sac = k == 0 ? 0.18f : 0f;
                var c = Oda.cati * (1f - k * 0.06f); c.a = 1f;
                Kutu("Cati", new Vector3(cx, Yuksek + 0.09f + k * 0.17f, cz), new Vector3(Mathf.Max(0.2f, w - ic * 2f + sac * 2f), 0.18f, Mathf.Max(0.2f, d - ic * 2f + sac * 2f)), c);
            }
        }

        /// Çatının üstünde keçe asma kilit (gövde + kulp).
        void Kilit()
        {
            var y = Yuksek + 1.3f; var m = new Vector3(En * 0.5f, y, Derin * 0.5f);
            var sari = new Color(0.95f, 0.75f, 0.30f); var koyu = new Color(0.55f, 0.42f, 0.30f);
            var tut = new GameObject("Kilit").transform; tut.SetParent(transform, false); tut.localPosition = m; tut.localRotation = Quaternion.Euler(0f, -45f, 0f); tut.localScale = Vector3.one * 2.2f; // menü kamerasına dönük, uzaktan okunur
            Kutu("Govde", Vector3.zero, new Vector3(0.55f, 0.45f, 0.2f), sari, tut, 0.25f);
            Kutu("Delik", new Vector3(0f, -0.03f, -0.105f), new Vector3(0.08f, 0.14f, 0.02f), koyu, tut, 0.4f);
            Kutu("KulpSol", new Vector3(-0.17f, 0.32f, 0f), new Vector3(0.08f, 0.3f, 0.08f), koyu, tut, 0.4f);
            Kutu("KulpSag", new Vector3(0.17f, 0.32f, 0f), new Vector3(0.08f, 0.3f, 0.08f), koyu, tut, 0.4f);
            Kutu("KulpUst", new Vector3(0f, 0.47f, 0f), new Vector3(0.42f, 0.08f, 0.08f), koyu, tut, 0.4f);
        }

        void Kutu(string ad, Vector3 yer, Vector3 boy, Color renk, Transform ust = null, float kose = 0.02f)
        {
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(ust != null ? ust : transform, false); g.transform.localPosition = yer;
            var k = g.AddComponent<Kutu3B>(); k.boyut = boy; k.kose = kose; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk;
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

        public Bounds Sinir(string kimlik) => sinirlar.TryGetValue(kimlik, out var b) ? b : new Bounds(new Vector3(0f, H * 0.5f, 0f), Vector3.one * H);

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
            for (int i = 0; i < Oda.boyut.x; i++) for (int j = 0; j < Oda.boyut.y; j++) d[i, j] = !Oda.Hucre(i, j); // şeklin dışı dolu sayılır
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
