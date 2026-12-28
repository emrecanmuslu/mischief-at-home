using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Üçlü prizin sahnedeki kabloları (2026-12-28, kullanıcı: "fişlerin kabloları havada kesik bitiyor"). Her fişin kıvrık kablo
    /// ağzından kendi renginde bir kablo çıkar, yere iner, zeminde prizin arkasındaki duvara doğru uzanır ve süpürgelikteki küçük
    /// kablo ağzından duvara girer; prizin kendi beyaz kordonu da aynı ağza gider. Duvar bulunamazsa (açık alan) kablolar zeminde
    /// küçük bir buat kutusuna girer: hiçbir kablo havada bitmez. Fişin ucu ve kalınlığı modelin köşelerinden ölçülür (fiş modeli
    /// değişse de oturur); duvar prizin arkasına (transform.forward) ışınla bulunur. Bir kez kurulur (Start); Update yok, gölge yok.
    /// Ortak: D2_UcluPriz kullanan bütün bölümlerde aynı.
    /// </summary>
    public class PrizKablolari : MonoBehaviour
    {
        [Tooltip("Fiş modelleri (her birinin kablo ağzı arkaya bakar)")]
        public Renderer[] fisler;
        [Tooltip("Priz gövdesi (kordon arka yüzünden çıkar)")]
        public Renderer govde;
        public Color agizRenk = new(0.26f, 0.23f, 0.21f);
        [Tooltip("Fişlerin kablo ağzı, ağzın yönü (prizin yerel uzayında) ve kablo yarıçapı: editörde ölçülür (UclariOlc; model örgüsü " +
                 "oyunda okunamaz)")]
        public Vector3[] ucYerel, tegetYerel; public float[] yaricap;

        readonly List<Mesh> meshler = new();

        void Start() => Kur();

        void OnDestroy() { foreach (var m in meshler) if (m != null) Destroy(m); meshler.Clear(); }

        void Kur()
        {
            if (govde == null) return;
            var dir = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            if (dir.sqrMagnitude < 0.5f) return;
            var yan = Vector3.Cross(Vector3.up, dir);
            var gb = govde.bounds; var gm = gb.center;
            float zemin = Zemin(gm, gb.min.y);
            // duvar (ya da süpürgelik): prizin arkasına ışın; yoksa zeminde buat kutusu
            bool duvar = Isin(new Vector3(gm.x, zemin + 0.03f, gm.z), dir, 3f, out var hit);
            Vector3 giris; float agizG = 0.075f, agizY = 0.032f, agizD = 0.014f;
            if (duvar) giris = new Vector3(hit.point.x, zemin, hit.point.z);
            else { giris = gm + dir * 0.55f; giris.y = zemin; agizY = 0.045f; agizD = 0.06f; }
            // kablo ağzı: duvar yüzünde (ya da zeminde) koyu küçük kutu; kablolar yüzünden içine girer
            var agiz = GameObject.CreatePrimitive(PrimitiveType.Cube); agiz.name = "KabloAgzi";
            Destroy(agiz.GetComponent<Collider>());
            agiz.transform.SetParent(transform, true);
            agiz.transform.SetPositionAndRotation(giris + Vector3.up * (agizY * 0.5f) - dir * (duvar ? agizD * 0.35f : 0f), Quaternion.LookRotation(dir, Vector3.up));
            agiz.transform.localScale = new Vector3(agizG / Mathf.Max(0.001f, transform.lossyScale.x), agizY / Mathf.Max(0.001f, transform.lossyScale.y), agizD / Mathf.Max(0.001f, transform.lossyScale.z));
            var ar = agiz.GetComponent<MeshRenderer>(); ar.sharedMaterial = govde.sharedMaterial; Parca.CanliBoya(ar, agizRenk);
            ar.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var agizOn = giris - dir * (duvar ? agizD * 0.6f : agizD * 0.5f); // kutunun ön yüzü
            int n = (fisler != null ? fisler.Length : 0) + 1;
            float aralik = Mathf.Min(0.014f, (agizG - 0.02f) / Mathf.Max(1, n - 1));
            int sira = 0;
            Vector3 Giris(int i) => agizOn + yan * ((i - (n - 1) * 0.5f) * aralik) + Vector3.up * Mathf.Min(0.012f, agizY * 0.35f);
            // prizin kendi kordonu: gövdenin arka yüzünün ortasından
            {
                var bas = gm + dir * (Vector3.Dot(gb.extents, new Vector3(Mathf.Abs(dir.x), 0f, Mathf.Abs(dir.z))) - 0.004f); bas.y = zemin + 0.012f;
                Kablo(bas, dir, 0.0045f, zemin, Giris(sira++), dir, govde.sharedMaterial, false);
            }
            if (fisler == null) return;
            bool olcu = ucYerel != null && tegetYerel != null && yaricap != null && ucYerel.Length == fisler.Length && tegetYerel.Length == fisler.Length && yaricap.Length == fisler.Length;
            for (int i = 0; i < fisler.Length; i++)
            {
                var f = fisler[i]; if (f == null) continue;
                Vector3 uc, teget; float r;
                if (olcu) { uc = transform.TransformPoint(ucYerel[i]); teget = transform.TransformDirection(tegetYerel[i]).normalized; r = yaricap[i]; }
                else if (!f.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null || !mf.sharedMesh.isReadable || !Uc(f.transform, mf.sharedMesh, dir, out uc, out teget, out r)) continue;
                Kablo(uc, teget, r, zemin, Giris(sira++), dir, f.sharedMaterial, true);
            }
        }

        /// Editörde (kurulumda) fişlerin kablo ağızlarını ölçüp saklar: oyunda model örgüsü okunamaz (Read/Write kapalı).
        public void UclariOlc()
        {
            int n = fisler != null ? fisler.Length : 0;
            ucYerel = new Vector3[n]; tegetYerel = new Vector3[n]; yaricap = new float[n];
            var dir = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            for (int i = 0; i < n; i++)
            {
                var f = fisler[i];
                if (f == null || !f.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null || !Uc(f.transform, mf.sharedMesh, dir, out var uc, out var tg, out float r))
                { ucYerel[i] = Vector3.zero; tegetYerel[i] = Vector3.forward; yaricap[i] = 0.0045f; continue; }
                ucYerel[i] = transform.InverseTransformPoint(uc); tegetYerel[i] = transform.InverseTransformDirection(tg); yaricap[i] = r;
            }
        }

        /// Fiş modelinin kablo ağzı: arkaya (dir) en uzak köşeler (uç kapağı) ortalanır. Teğet: kıvrık kablonun bir önceki halkası
        /// (uçtan 2–6 cm geride ve uçtan yukarıda kalan köşeler; fiş gövdesinin üst halkası alçakta kaldığı için karışmaz).
        static bool Uc(Transform t, Mesh m, Vector3 dir, out Vector3 uc, out Vector3 teget, out float r)
        {
            uc = default; teget = dir; r = 0.0045f;
            var vs = m.vertices; if (vs.Length == 0) return false;
            float enCok = float.MinValue;
            var w = new Vector3[vs.Length];
            for (int i = 0; i < vs.Length; i++) { w[i] = t.TransformPoint(vs[i]); enCok = Mathf.Max(enCok, Vector3.Dot(w[i], dir)); }
            Vector3 top = Vector3.zero, geri = Vector3.zero; int sayi = 0, gs = 0;
            foreach (var p in w)
            {
                float d = enCok - Vector3.Dot(p, dir);
                if (d < 0.003f) { top += p; sayi++; }
            }
            if (sayi == 0) return false;
            uc = top / sayi;
            foreach (var p in w)
            {
                float u = (p - uc).magnitude;
                if (u > 0.02f && u < 0.06f && p.y > uc.y + 0.015f) { geri += p; gs++; }
            }
            float rm = 0f; foreach (var p in w) if (enCok - Vector3.Dot(p, dir) < 0.003f) rm = Mathf.Max(rm, Vector3.ProjectOnPlane(p - uc, dir).magnitude);
            r = Mathf.Clamp(rm, 0.003f, 0.008f);
            if (gs > 0) { var g = geri / gs; var tg = uc - g; if (tg.sqrMagnitude > 1e-6f) teget = tg.normalized; }
            return true;
        }

        /// Uçtan zemine iner, zeminde ağza uzanır, ağzın içine girer (kübik eğriler); tüp örgüsü kurulur.
        void Kablo(Vector3 uc, Vector3 teget, float r, float zemin, Vector3 giris, Vector3 dir, Material malz, bool fis)
        {
            float yer = zemin + r + 0.001f;
            // uç → yere iniş (kübik eğri: uçta fişin teğeti, yerde arkaya; denetim noktaları yerin üstünde kalır, eğri yere gömülmez)
            // → zeminde ağzın önüne (yatay kübik eğri: yana kayış yumuşak) → düz ağzın içine
            var yol = new List<Vector3>();
            float yukseklik = uc.y - yer;
            var dus = uc + dir * Mathf.Clamp(yukseklik * 0.9f + 0.02f, 0.035f, 0.08f); dus.y = yer;
            Bezier(yol, uc, uc + teget * Mathf.Max(0.015f, yukseklik * 0.45f), dus - dir * 0.025f, dus, 10, true);
            var agizAlt = giris; agizAlt.y = Mathf.Max(yer, giris.y);
            var yak = agizAlt - dir * 0.03f; yak.y = yer;
            float kalan = Vector3.Dot(yak - dus, dir);
            if (kalan > 0.01f) { float k = Mathf.Max(0.01f, kalan * 0.4f); Bezier(yol, dus, dus + dir * k, yak - dir * k, yak, 12, false); }
            yol.Add(agizAlt);
            yol.Add(agizAlt + dir * 0.03f); // duvarın / kutunun içinde biter (görünmez)
            for (int i = 0; i < yol.Count; i++) yol[i] = transform.InverseTransformPoint(yol[i]); // örgü prizin yerel uzayında
            var m = Tup(yol, r / Mathf.Max(0.001f, transform.lossyScale.x), 7);
            meshler.Add(m);
            var g = new GameObject(fis ? "FisKablosu" : "PrizKordonu");
            g.transform.SetParent(transform, false);
            g.AddComponent<MeshFilter>().sharedMesh = m;
            var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = malz;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static void Bezier(List<Vector3> yol, Vector3 a, Vector3 b, Vector3 c, Vector3 d, int bol, bool ilk)
        {
            for (int k = ilk ? 0 : 1; k <= bol; k++)
            {
                float t = k / (float)bol, u = 1f - t;
                yol.Add(u * u * u * a + 3f * u * u * t * b + 3f * u * t * t * c + t * t * t * d);
            }
        }

        /// Yol boyunca tüp (verilen uzayda). Halka yönü paralel taşımayla (bükülmez).
        static Mesh Tup(List<Vector3> yol, float r, int kenar)
        {
            int n = yol.Count;
            var v = new Vector3[n * kenar]; var nr = new Vector3[n * kenar]; var tr = new int[(n - 1) * kenar * 6];
            Vector3 onceT = (yol[1] - yol[0]).normalized;
            Vector3 normal = Vector3.Cross(onceT, Mathf.Abs(onceT.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            for (int i = 0; i < n; i++)
            {
                var t = (i < n - 1 ? yol[i + 1] - yol[i] : yol[i] - yol[i - 1]).normalized;
                if (t.sqrMagnitude < 1e-8f) t = onceT;
                normal = Quaternion.FromToRotation(onceT, t) * normal; onceT = t;
                var bi = Vector3.Cross(t, normal);
                for (int k = 0; k < kenar; k++)
                {
                    float a = k / (float)kenar * Mathf.PI * 2f;
                    var o = normal * Mathf.Cos(a) + bi * Mathf.Sin(a);
                    v[i * kenar + k] = yol[i] + o * r; nr[i * kenar + k] = o;
                }
            }
            int j = 0;
            for (int i = 0; i < n - 1; i++)
                for (int k = 0; k < kenar; k++)
                {
                    int a = i * kenar + k, b = i * kenar + (k + 1) % kenar, c = a + kenar, d = b + kenar;
                    tr[j++] = a; tr[j++] = c; tr[j++] = b; tr[j++] = b; tr[j++] = c; tr[j++] = d;
                }
            var m = new Mesh { name = "Kablo", vertices = v, normals = nr, triangles = tr };
            m.RecalculateBounds();
            return m;
        }

        float Zemin(Vector3 m, float alt)
        {
            float y = float.NegativeInfinity;
            foreach (var h in Physics.RaycastAll(new Ray(m + Vector3.up * 0.3f, Vector3.down), 1.5f, ~0, QueryTriggerInteraction.Ignore))
                if (!h.transform.IsChildOf(transform) && h.point.y <= alt + 0.03f) y = Mathf.Max(y, h.point.y);
            return float.IsNegativeInfinity(y) ? alt : y;
        }

        bool Isin(Vector3 bas, Vector3 yon, float boy, out RaycastHit en)
        {
            en = default; float d = float.MaxValue; bool var_ = false;
            foreach (var h in Physics.RaycastAll(new Ray(bas, yon), boy, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.transform.IsChildOf(transform) || h.rigidbody != null) continue; // kendisi ya da sürüklenen eşya değil
                if (h.distance < d) { d = h.distance; en = h; var_ = true; }
            }
            return var_;
        }
    }
}
