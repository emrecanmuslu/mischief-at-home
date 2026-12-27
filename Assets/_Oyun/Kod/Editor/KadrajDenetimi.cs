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
    /// </summary>
    public static class KadrajDenetimi
    {
        const string Klasor = "C:/Users/User/Desktop/development/MischiefAtHome_Derleme/Kontrol/";
        static int no, son, asama; static double zaman; static StringBuilder rapor;
        static int[] liste; static int sira;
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
                    try { Incele(); } catch (System.Exception e) { rapor.AppendLine($"{no:000} ! istisna {e.Message}"); }
                    SeviyeTest.Foto($"kadraj/S{no:000}");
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

        static void Incele()
        {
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
