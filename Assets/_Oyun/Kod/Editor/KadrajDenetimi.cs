using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Açılış kadrajı denetimi (gece denetimi, 2026-12-28): Play'de verilen seviyeleri sırayla açar; bölüm oynamaya başlayınca
    /// oyun kamerasından her etkileşimli nesneye bakar: ekranda mı, üst arayüz bandının (duraklat/hız/görev düğmeleri, KAYIT etiketi)
    /// ya da alttaki ipucu düğmesinin altında mı, kameradan bakınca başka bir şeyin arkasında mı (5 noktalı ışın), havada mı
    /// (altında 5 cm'den fazla boşluk), başka bir nesneyle iç içe mi. Her seviyenin açılış karesini de çeker.
    /// Sonuç: MischiefAtHome_Derleme/Kontrol/kadraj_denetimi.txt ve Kontrol/kadraj/SNNN.png. Play'de: KadrajDenetimi.Basla(50, 120).
    /// Kaydırma erişimi (gece denetimi 2, 2026-12-28): açılışta görünmeyen her nesne için kameranın kaydırma sınırları (merkezYaw ±
    /// yawAralik, pitchAralik) taranır; iki kameralı bölümde KAM 2'ye de geçilir. Hiçbir açıda güvenli alana (üst bant ve alt
    /// düğmeler dışı) %90 sığmayan nesne "ERİŞİLEMEZ" yazılır ve en iyi açıdan görüntüsü Kontrol/kadraj/SNNN_kimlik.png olarak çekilir.
    /// </summary>
    public static class KadrajDenetimi
    {
        const string Klasor = "C:/Users/User/Desktop/development/MischiefAtHome_Derleme/Kontrol/";
        static int no, son, asama; static double zaman; static StringBuilder rapor;
        static int[] liste; static int sira;
        // kaydırma erişimi: nesne → (en iyi görünürlük, kamera no, yaw, pitch); açılışta görünmeyenler
        static readonly Dictionary<string, (float gor, int kam, float yaw, float pitch, Bounds b)> erisim = new();
        static readonly List<(string ad, Bounds b)> aranan = new();
        public static bool Suruyor { get; private set; }

        public static string Basla(int bas, int bitis) { liste = null; no = bas; son = bitis; return Baslat(); }
        public static string Basla(params int[] l) { liste = l; sira = 0; no = l[0]; son = l[l.Length - 1]; return Baslat(); }

        static string Baslat()
        {
            if (!Application.isPlaying) return "Play değil";
            System.IO.Directory.CreateDirectory(Klasor + "kadraj");
            rapor = new StringBuilder(); asama = 0; Suruyor = true;
            EditorApplication.update -= Adim; EditorApplication.update += Adim;
            return "başladı";
        }

        static void Adim()
        {
            if (!Application.isPlaying) { Bitir(); return; }
            double t = EditorApplication.timeSinceStartup;
            switch (asama)
            {
                case 0: SeviyeTest.Ac(no); zaman = t; asama = 1; break;
                case 1:
                    var y = BolumYoneticisi.Etkin;
                    if ((y != null && y.Aktif && t - zaman > 3.0) || t - zaman > 12.0) { zaman = t; asama = 2; }
                    break;
                case 2:
                    if (t - zaman < 0.6) break;
                    try { Incele(); Erisim(0); } catch (System.Exception e) { rapor.AppendLine($"{no:000} ! istisna {e.Message}"); }
                    SeviyeTest.Foto($"kadraj/S{no:000}");
                    zaman = t;
                    // iki kameralı bölüm: erişilemeyen kaldıysa KAM 2'ye geçip orada da taranır
                    if (KalanVar() && KameraDegistirici.Etkin != null && BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.Veri.kamera2Yeri != Vector3.zero)
                    { KameraDegistirici.Etkin.Gec(); asama = 4; }
                    else { ErisimYaz(); asama = 3; }
                    break;
                case 4:
                    if (t - zaman < 1.6) break;
                    try { Erisim(1); } catch (System.Exception e) { rapor.AppendLine($"{no:000} ! istisna (KAM 2) {e.Message}"); }
                    ErisimYaz();
                    if (KameraDegistirici.Etkin != null) KameraDegistirici.Etkin.Gec();
                    zaman = t; asama = 3; break;
                case 3:
                    if (t - zaman < 0.8) break;
                    if (liste != null) { sira++; if (sira >= liste.Length) { Bitir(); return; } no = liste[sira]; }
                    else { no++; if (no > son) { Bitir(); return; } }
                    asama = 0; break;
            }
        }

        static void Bitir()
        {
            EditorApplication.update -= Adim; Suruyor = false;
            if (rapor != null) System.IO.File.WriteAllText(Klasor + "kadraj_denetimi.txt", rapor.ToString());
        }

        /// Üst arayüz bandının alt kenarı: oyunun kendi hesabıyla aynı (SepetYakala.UstBantAlti: üstteki etkin düğmelerin en alt kenarı).
        static float UstBant()
        {
            var m = typeof(SepetYakala).GetMethod("UstBantAlti", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            return m != null ? (float)m.Invoke(null, null) : Screen.height * 0.82f;
        }

        static bool KalanVar() { foreach (var a in aranan) if (!erisim.TryGetValue(a.ad, out var e) || e.gor < 0.9f) return true; return false; }

        /// Güvenli alanda (yanlar, üst bant altı, alt düğmeler üstü) görünen oran: c kamerasının şu anki açısıyla.
        static float Gorunurluk(Camera c, Bounds b, float bantOran, float altOran)
        {
            float W = c.pixelWidth, H = c.pixelHeight, bant = H * bantOran, altBant = H * altOran;
            float sx0 = float.MaxValue, sx1 = float.MinValue, sy0 = float.MaxValue, sy1 = float.MinValue;
            for (int i = 0; i < 8; i++)
            {
                var k = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                var s = c.WorldToScreenPoint(k); if (s.z <= 0) return 0f;
                sx0 = Mathf.Min(sx0, s.x); sx1 = Mathf.Max(sx1, s.x); sy0 = Mathf.Min(sy0, s.y); sy1 = Mathf.Max(sy1, s.y);
            }
            float alan = Mathf.Max(1f, (sx1 - sx0) * (sy1 - sy0));
            float gx0 = Mathf.Max(sx0, 0f), gx1 = Mathf.Min(sx1, W), gy0 = Mathf.Max(sy0, altBant), gy1 = Mathf.Min(sy1, bant);
            return Mathf.Max(0f, gx1 - gx0) * Mathf.Max(0f, gy1 - gy0) / alan;
        }

        /// Kaydırma sınırları içinde (3° adım) her aranan nesnenin en iyi görünürlüğü; kam: 0 = KAM 1, 1 = KAM 2.
        static void Erisim(int kamNo)
        {
            var y = BolumYoneticisi.Etkin; var ana = Camera.main;
            if (y == null || ana == null || y.evKamerasi == null) return;
            var ek = y.evKamerasi;
            float bantOran = UstBant() / Screen.height, altOran = 0.11f;
            var g = new GameObject("tmpKam"); var c = g.AddComponent<Camera>(); c.CopyFrom(ana); c.enabled = false;
            try
            {
                c.fieldOfView = ek.bolumFov; // yakınlaştırma 1x: en geniş görüş
                g.transform.position = ek.cm != null ? ek.cm.transform.position : ana.transform.position;
                foreach (var a in aranan)
                {
                    if (erisim.TryGetValue(a.ad, out var e) && e.gor >= 0.9f) continue;
                    float en = erisim.TryGetValue(a.ad, out e) ? e.gor : -1f; float bY = 0, bP = 0; int bK = e.kam;
                    for (float yw = ek.merkezYaw - ek.yawAralik; yw <= ek.merkezYaw + ek.yawAralik + 0.01f; yw += 3f)
                        for (float pt = ek.pitchAralik.x; pt <= ek.pitchAralik.y + 0.01f; pt += 3f)
                        {
                            g.transform.rotation = Quaternion.Euler(pt, yw, 0f);
                            float v = Gorunurluk(c, a.b, bantOran, altOran);
                            if (v > en + 0.001f) { en = v; bY = yw; bP = pt; bK = kamNo; }
                        }
                    if (!erisim.TryGetValue(a.ad, out e) || en > e.gor) erisim[a.ad] = (en, bK, bY, bP, a.b);
                }
            }
            finally { Object.DestroyImmediate(g); }
        }

        static void ErisimYaz()
        {
            var y = BolumYoneticisi.Etkin; var ana = Camera.main;
            foreach (var a in aranan)
            {
                if (!erisim.TryGetValue(a.ad, out var e)) continue;
                if (e.gor >= 0.9f) { rapor.AppendLine($"   ~ {a.ad}: kaydırınca görünür (KAM {e.kam + 1}, yaw {e.yaw:F0}, pitch {e.pitch:F0}, %{Mathf.RoundToInt(e.gor * 100)})"); continue; }
                rapor.AppendLine($"   ! {a.ad}: ERİŞİLEMEZ — en iyi %{Mathf.RoundToInt(e.gor * 100)} (KAM {e.kam + 1}, yaw {e.yaw:F0}, pitch {e.pitch:F0})");
                // en iyi açıdan görüntü (KAM 1 ya da 2'nin yeri)
                if (y == null || ana == null || y.evKamerasi == null) continue;
                var g = new GameObject("tmpKam"); var c = g.AddComponent<Camera>(); c.CopyFrom(ana);
                try
                {
                    c.fieldOfView = y.evKamerasi.bolumFov;
                    g.transform.position = e.kam == 0 ? y.Veri.kameraYeri : y.Veri.kamera2Yeri;
                    g.transform.rotation = Quaternion.Euler(e.pitch, e.yaw, 0f);
                    int W = 540, H = Mathf.RoundToInt(540f / Mathf.Max(0.3f, ana.aspect));
                    var rt = new RenderTexture(W, H, 24); c.targetTexture = rt; c.aspect = ana.aspect; c.Render(); RenderTexture.active = rt;
                    var tx = new Texture2D(W, H, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, W, H), 0, 0); tx.Apply(); RenderTexture.active = null;
                    System.IO.File.WriteAllBytes($"{Klasor}kadraj/S{no:000}_{a.ad}.png", tx.EncodeToPNG());
                    c.targetTexture = null; Object.DestroyImmediate(rt); Object.DestroyImmediate(tx);
                }
                finally { Object.DestroyImmediate(g); }
            }
        }

        static void Incele()
        {
            erisim.Clear(); aranan.Clear();
            var y = BolumYoneticisi.Etkin; var kam = Camera.main;
            if (y == null || kam == null || y.bolumKok == null) { rapor.AppendLine($"{no:000} ! bölüm/kamera yok"); return; }
            float bant = UstBant(), altBant = Screen.height * 0.11f, W = Screen.width;
            var sb = new StringBuilder();
            int sorun = 0;
            var gorulen = new HashSet<GameObject>();
            var nesneler = new List<Component>();
            foreach (var e in y.bolumKok.GetComponentsInChildren<Etkilesimli>()) if (!string.IsNullOrEmpty(e.kimlik) && gorulen.Add(e.gameObject)) nesneler.Add(e);
            foreach (var e in y.bolumKok.GetComponentsInChildren<Yuva>()) if (!string.IsNullOrEmpty(e.kimlik) && e.GetComponentInParent<Etkilesimli>() == null && gorulen.Add(e.gameObject)) nesneler.Add(e);
            foreach (var n in nesneler)
            {
                string ad = n is Etkilesimli et ? et.kimlik : ((Yuva)n).kimlik;
                var rs = n.GetComponentsInChildren<Renderer>();
                if (rs.Length == 0) continue;
                var b = rs[0].bounds; foreach (var r in rs) if (r.enabled && r.gameObject.activeInHierarchy) b.Encapsulate(r.bounds);
                // ekrandaki dikdörtgen
                float sx0 = float.MaxValue, sx1 = float.MinValue, sy0 = float.MaxValue, sy1 = float.MinValue; bool arkada = false;
                for (int i = 0; i < 8; i++)
                {
                    var c = new Vector3((i & 1) == 0 ? b.min.x : b.max.x, (i & 2) == 0 ? b.min.y : b.max.y, (i & 4) == 0 ? b.min.z : b.max.z);
                    var s = kam.WorldToScreenPoint(c); if (s.z <= 0) arkada = true;
                    sx0 = Mathf.Min(sx0, s.x); sx1 = Mathf.Max(sx1, s.x); sy0 = Mathf.Min(sy0, s.y); sy1 = Mathf.Max(sy1, s.y);
                }
                var notlar = new List<string>();
                float alan = Mathf.Max(1f, (sx1 - sx0) * (sy1 - sy0));
                float gx0 = Mathf.Max(sx0, 0f), gx1 = Mathf.Min(sx1, W), gy0 = Mathf.Max(sy0, altBant), gy1 = Mathf.Min(sy1, bant);
                float gor = arkada ? 0f : Mathf.Max(0f, gx1 - gx0) * Mathf.Max(0f, gy1 - gy0) / alan;
                if (gor < 0.9f && !arkada) aranan.Add((ad, b)); // kaydırma erişimi taranacak
                else if (arkada) aranan.Add((ad, b));
                if (gor < 0.6f)
                {
                    string neden = sx1 < 0 || sx0 > W ? "kadraj dışı (yan)" : sy0 > Screen.height ? "kadraj dışı (üst)" : sy0 > bant - 5 ? "üst bant altında" : sy1 < altBant ? "alt kenarda" : "kısmen dışarıda/bant altında";
                    notlar.Add($"görünür %{Mathf.RoundToInt(gor * 100)} ({neden})");
                }
                // örtülme: merkez + 4 nokta, kameradan ışın
                if (!arkada && gor > 0.2f)
                {
                    int kapali = 0; string kapatan = null;
                    var noktalar = new[] { b.center, b.center + new Vector3(b.extents.x * 0.6f, 0, 0), b.center - new Vector3(b.extents.x * 0.6f, 0, 0), b.center + new Vector3(0, b.extents.y * 0.6f, 0), b.center + new Vector3(0, 0, b.extents.z * 0.6f) };
                    foreach (var p in noktalar)
                    {
                        var yon = p - kam.transform.position; float uz = yon.magnitude;
                        if (Physics.Raycast(kam.transform.position, yon / uz, out var h, uz - 0.02f, ~0, QueryTriggerInteraction.Ignore))
                        {
                            if (h.collider.transform.IsChildOf(n.transform) || n.transform.IsChildOf(h.collider.transform.root) && h.collider.transform == n.transform) continue;
                            if (b.Contains(h.point)) continue; // kendi sınırı içindeki parça (kapak, raf) sayılmaz
                            kapali++; kapatan = h.collider.name + (h.collider.transform.parent != null ? "@" + h.collider.transform.parent.name : "");
                        }
                    }
                    if (kapali >= 3) notlar.Add($"arkada kalıyor ({kapali}/5, önünde: {kapatan})");
                }
                // havada: altında boşluk (yalnız kendi gövdesi olan eşyalar)
                var rb = n.GetComponentInParent<Rigidbody>();
                if (n is Etkilesimli && b.min.y > 0.06f)
                {
                    var alt = new Vector3(b.center.x, b.min.y + 0.01f, b.center.z);
                    bool zemin = Physics.Raycast(alt, Vector3.down, out var hz, 3f, ~0, QueryTriggerInteraction.Ignore) ;
                    float bosluk = zemin ? hz.distance - 0.01f : b.min.y;
                    if (bosluk > 0.05f) notlar.Add($"altında {bosluk:F2} m boşluk (havada?{(zemin ? " altta: " + hz.collider.name : "")})");
                }
                // iç içe: kendi çarpıştırıcıları ile başka (kendi olmayan) çarpıştırıcı arasında derin girişim
                foreach (var c in n.GetComponentsInChildren<Collider>())
                {
                    if (c.isTrigger || !c.enabled) continue;
                    var tampon = Physics.OverlapBox(c.bounds.center, c.bounds.extents * 0.9f, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
                    foreach (var o in tampon)
                    {
                        if (o.transform.IsChildOf(n.transform) || n.transform.IsChildOf(o.transform)) continue;
                        if (o.GetComponentInParent<Cocuk>() != null) continue;
                        if (Physics.ComputePenetration(c, c.transform.position, c.transform.rotation, o, o.transform.position, o.transform.rotation, out var yonP, out var d) && d > 0.04f)
                        { notlar.Add($"iç içe: {o.name} ({d:F2} m)"); break; }
                    }
                    if (notlar.Count > 0 && notlar[notlar.Count - 1].StartsWith("iç içe")) break;
                }
                if (notlar.Count > 0) { sorun++; sb.AppendLine($"   {ad} [{n.gameObject.name}] y={b.min.y:F2}: " + string.Join("; ", notlar)); }
            }
            var co = y.cocuk; string cocukNot = "";
            if (co != null) { var s = kam.WorldToScreenPoint(co.transform.position + Vector3.up * 0.6f); if (s.z <= 0 || s.x < 0 || s.x > W || s.y < altBant || s.y > bant) cocukNot = " ÇOCUK KADRAJ DIŞI"; }
            rapor.AppendLine($"{no:000} {y.Veri.name} bant={bant:F0}/{Screen.height} sorunlu={sorun}{cocukNot}");
            rapor.Append(sb);
        }
    }
}
