using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çizgi film rüzgârı (ortak sistem, 2026-12-27; Ufleyici'den ayrıldı): ağızdan çıkan, dalgalanarak ilerleyen, ucu kıvrılan ince
    /// saydam şeritler. Saç kurutma (Ufleyici) ve masa vantilatörü (KokuBulutu) kullanır. Kendi Update'i yok: sahibi çalışırken
    /// Dogur() ile çizgi doğurur, her karede Oynat() çağırır (yalnız etkin çizgi varken iş yapar). Küçük sabit havuz, çöp yok.
    /// </summary>
    public sealed class RuzgarCizgileri
    {
        const int Nokta = 14;
        class Cizgi { public Mesh mesh; public MeshRenderer mr; public float t, omur, yan, dalga, hiz, kivrim; public Vector3[] v = new Vector3[Nokta * 2]; }
        static readonly int[] Ucgenler = Ucgen();

        readonly Transform ebeveyn; readonly int sayi; readonly Color renk;
        public float menzil;
        Cizgi[] cizgiler; int etkin;

        public RuzgarCizgileri(Transform ebeveyn, float menzil, int sayi = 6, Color? renk = null)
        { this.ebeveyn = ebeveyn; this.menzil = menzil; this.sayi = sayi; this.renk = renk ?? new Color(0.80f, 0.91f, 1f, 1f); }

        public bool Etkin => etkin > 0;

        /// Boştaki bir çizgiyi ağızdan yön boyunca salar (havuz doluysa atlar).
        public void Dogur(Vector3 agiz, Vector3 yon)
        {
            if (cizgiler == null) Kur();
            Cizgi c = null; foreach (var x in cizgiler) if (x.t >= x.omur) { c = x; break; }
            if (c == null) return;
            c.t = 0f; c.omur = Random.Range(0.55f, 0.75f); c.yan = Random.Range(-1f, 1f); c.dalga = Random.Range(0f, 6.28f);
            c.hiz = Random.Range(0.85f, 1.15f); c.kivrim = Random.value < 0.5f ? -1f : 1f;
            c.mr.enabled = true; etkin++;
            c.mr.transform.SetPositionAndRotation(agiz, Quaternion.LookRotation(yon.sqrMagnitude > 0.0001f ? yon : Vector3.forward));
        }

        void Kur()
        {
            var ay = ArayuzAyarlari.Ornek;
            cizgiler = new Cizgi[sayi];
            for (int i = 0; i < sayi; i++)
            {
                var g = new GameObject("RuzgarCizgisi"); g.transform.SetParent(ebeveyn, false);
                var c = new Cizgi { mesh = new Mesh { name = "Ruzgar" }, t = 1f, omur = 1f };
                c.mesh.MarkDynamic(); c.mesh.vertices = c.v; c.mesh.triangles = Ucgenler;
                g.AddComponent<MeshFilter>().sharedMesh = c.mesh;
                c.mr = g.AddComponent<MeshRenderer>(); c.mr.sharedMaterial = ay != null ? ay.duzSaydam : null;
                c.mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; c.mr.receiveShadows = false; c.mr.enabled = false;
                cizgiler[i] = c;
            }
        }

        /// Etkin çizgileri ilerletir; etkin çizgi kalmadıysa hiçbir şey yapmaz.
        public void Oynat(float dt)
        {
            if (etkin <= 0 || cizgiler == null) return;
            etkin = 0;
            var kam = Camera.main;
            foreach (var c in cizgiler)
            {
                if (c.t >= c.omur) continue;
                c.t += dt; float u = c.t / c.omur;
                if (u >= 1f) { c.mr.enabled = false; continue; }
                etkin++;
                // baş ilerler, kuyruk geriden gelir; yol yerel +z boyunca dalgalı, sonunda küçük bir kıvrım (çizgi film rüzgârı)
                float bas = Mathf.Min(1f, u * 1.6f) * menzil * 0.85f * c.hiz, kuyruk = Mathf.Max(0f, (u - 0.25f) / 0.75f) * bas;
                var t = c.mr.transform; var gozYon = kam != null ? t.InverseTransformDirection(kam.transform.forward) : Vector3.up;
                for (int i = 0; i < Nokta; i++)
                {
                    float s = i / (Nokta - 1f), z = Mathf.Lerp(kuyruk, bas, s);
                    float genis = 0.03f + z * 0.08f;
                    var m = new Vector3(c.yan * genis + Mathf.Sin(z * 9f + c.dalga + c.t * 6f) * 0.025f, Mathf.Sin(z * 7f + c.dalga) * 0.02f, z);
                    if (s > 0.75f) { float k = (s - 0.75f) / 0.25f * Mathf.PI * 1.3f; m += new Vector3(c.kivrim * (1f - Mathf.Cos(k)) * 0.05f, Mathf.Sin(k) * 0.05f, -Mathf.Sin(k) * 0.02f); }
                    float kal = 0.017f * Mathf.Sin(s * Mathf.PI) + 0.003f;
                    var yan = Vector3.Cross(gozYon, Vector3.forward).normalized * kal;
                    c.v[i * 2] = m - yan; c.v[i * 2 + 1] = m + yan;
                }
                c.mesh.vertices = c.v; c.mesh.RecalculateBounds();
                float alfa = Mathf.Min(1f, Mathf.Sin(u * Mathf.PI) * 1.3f);
                Parca.CanliBoya(c.mr, new Color(renk.r, renk.g, renk.b, alfa * renk.a)); // açık gök mavisi: beyaz fayansta da okunur
            }
        }

        /// Bütün çizgileri hemen gizler (sahibi kapanınca/devre dışı kalınca).
        public void Gizle()
        {
            if (cizgiler != null) foreach (var c in cizgiler) { c.t = c.omur; if (c.mr != null) c.mr.enabled = false; }
            etkin = 0;
        }

        /// Ağları ve nesneleri yok eder (sahibinin OnDestroy'u).
        public void Yok()
        {
            if (cizgiler == null) return;
            foreach (var c in cizgiler) { if (c.mesh != null) Object.Destroy(c.mesh); if (c.mr != null) Object.Destroy(c.mr.gameObject); }
            cizgiler = null; etkin = 0;
        }

        static int[] Ucgen()
        {
            var u = new int[(Nokta - 1) * 12]; int k = 0;
            for (int i = 0; i < Nokta - 1; i++)
            {
                int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                u[k++] = a; u[k++] = c; u[k++] = b; u[k++] = b; u[k++] = c; u[k++] = d; // iki yüzlü
                u[k++] = a; u[k++] = b; u[k++] = c; u[k++] = b; u[k++] = d; u[k++] = c;
            }
            return u;
        }
    }
}
