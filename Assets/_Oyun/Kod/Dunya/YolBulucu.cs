using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz
{
    /// <summary>Yerdeki yol (çocuk ve hayvanlar ortak): büyük mobilyanın etrafından dolaşır; bulamazsa düz gider.</summary>
    public static class YolBulucu
    {
        static NavMeshPath yol;

        // iki oda geçidi (A3b, BolumYoneticisi.Gecit): yol haritasında ana oda kapısının iç önü (Ic0) ile yan oda kapısının iç önü (Ic1)
        // arasında bir bağlantı var (alan 2). Yalnız çocuk kullanır (hayvanlar odasında kalır). Bağlantıdan geçen yola kapıların dış
        // önleri (Dis0, Dis1) eklenir: çocuk kapıdan çıkar, odalar arasında görünmez yürür, öbür kapıdan girer (duvarın içinden geçmez).
        public const int GecitAlani = 2;
        public static bool GecitVar; public static Vector3 GecitIc0, GecitIc1;
        /// Görünmez ara yol: ana oda kapısının dış önünden (ilk) odaların dışından dolanıp yan oda kapısının dış önüne (son).
        public static readonly List<Vector3> GecitAra = new();
        /// Nokta iki odanın da dışında mı (görünmez geçitte; bölüm yöneticisi verir). Geçitteki çocuğun yolu en yakın yol haritası
        /// noktasından (duvarın öbür yanı olabilir) değil, geçit çizgisi boyunca bir kapıdan kurulur (2026-12-22).
        public static System.Func<Vector3, bool> Gecitte;

        /// bas'tan hedef'e köşe noktaları (bas hariç, hepsi bas yüksekliğinde). Toplam uzunluğu döndürür.
        /// gecit: iki oda arasındaki geçit kullanılabilir (yalnız çocuk).
        public static float Bul(Vector3 bas, Vector3 hedef, List<Vector3> noktalar, bool gecit = false)
        {
            noktalar.Clear();
            yol ??= new NavMeshPath();
            if (gecit && GecitVar && Gecitte != null && Gecitte(bas)) return GecittenBul(bas, hedef, noktalar, true);
            var suzgec = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = gecit ? NavMesh.AllAreas : NavMesh.AllAreas & ~(1 << GecitAlani) };
            if (NavMesh.SamplePosition(hedef, out var hh, 1.5f, suzgec)) hedef = hh.position;
            Vector3 b0 = NavMesh.SamplePosition(bas, out var bb, 1.5f, suzgec) ? bb.position : bas;
            if (NavMesh.CalculatePath(b0, hedef, suzgec, yol) && yol.status != NavMeshPathStatus.PathInvalid && yol.corners.Length > 1)
                for (int i = 1; i < yol.corners.Length; i++) noktalar.Add(new Vector3(yol.corners[i].x, bas.y, yol.corners[i].z));
            else noktalar.Add(new Vector3(hedef.x, bas.y, hedef.z));
            if (gecit && GecitVar) GecitEkle(b0, noktalar, bas.y);
            float uzunluk = 0f; var onceki = bas;
            foreach (var n in noktalar) { uzunluk += Vector3.Distance(onceki, n); onceki = n; }
            return uzunluk;
        }

        static bool Yakin(Vector3 a, Vector3 b) { a.y = b.y; return (a - b).sqrMagnitude < 0.04f; }

        /// Geçit bağlantısının iki ucu art arda geliyorsa arasına kapıların dış önleri eklenir.
        static void GecitEkle(Vector3 b0, List<Vector3> n, float y)
        {
            for (int i = 0; i < n.Count; i++)
            {
                var onceki = i == 0 ? b0 : n[i - 1];
                bool ileri = Yakin(onceki, GecitIc0) && Yakin(n[i], GecitIc1), geri = Yakin(onceki, GecitIc1) && Yakin(n[i], GecitIc0);
                if (!ileri && !geri) continue;
                int m = GecitAra.Count;
                for (int j = 0; j < m; j++) { var a = GecitAra[ileri ? j : m - 1 - j]; n.Insert(i + j, new Vector3(a.x, y, a.z)); }
                i += m;
            }
        }

        // ---- geçitten (iki odanın arası) yol: geçit çizgisi = ana kapının iç önü, ara noktalar, yan kapının iç önü ----
        static readonly List<Vector3> cizgi = new();

        /// Geçitteki noktadan en yakın odaya çıkış yolu (kapının iç önüne kadar). Uzunluğu döndürür.
        public static float GecittenCik(Vector3 bas, List<Vector3> noktalar) { noktalar.Clear(); return GecittenBul(bas, bas, noktalar, false); }

        /// Geçitteki noktadan hedefe: çizgi boyunca bir kapıdan odaya girer, oradan oda içi yolla hedefe. İki kapıdan toplam yolu kısa
        /// olan seçilir (hedef öbür odadaysa o kapı). hedefli değilse yalnız en yakın kapının iç önüne kadar.
        static float GecittenBul(Vector3 bas, Vector3 hedef, List<Vector3> noktalar, bool hedefli)
        {
            yol ??= new NavMeshPath();
            cizgi.Clear(); cizgi.Add(GecitIc0); cizgi.AddRange(GecitAra); cizgi.Add(GecitIc1);
            int n = cizgi.Count, enJ = 0; float enD = float.MaxValue, enU = 0f;
            for (int j = 0; j < n - 1; j++)
            {
                var a = cizgi[j]; var ab = cizgi[j + 1] - a; ab.y = 0f; var ap = bas - a; ap.y = 0f;
                float u = ab.sqrMagnitude > 0.0001f ? Mathf.Clamp01(Vector3.Dot(ap, ab) / ab.sqrMagnitude) : 0f;
                float d = (ap - ab * u).sqrMagnitude;
                if (d < enD) { enD = d; enJ = j; enU = u; }
            }
            // çizgi boyunca iki uca uzaklık
            float geri = Yatay(bas, cizgi[enJ]), ileri = Yatay(bas, cizgi[enJ + 1]);
            for (int j = enJ; j > 0; j--) geri += Yatay(cizgi[j], cizgi[j - 1]);
            for (int j = enJ + 1; j < n - 1; j++) ileri += Yatay(cizgi[j], cizgi[j + 1]);
            var odaIci = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas & ~(1 << GecitAlani) };
            bool uc1 = ileri < geri;
            if (hedefli)
            {
                if (NavMesh.SamplePosition(hedef, out var hh, 1.5f, odaIci)) hedef = hh.position;
                float t0 = OdaIciYol(GecitIc0, hedef, odaIci), t1 = OdaIciYol(GecitIc1, hedef, odaIci);
                if (t0 >= 0f || t1 >= 0f) uc1 = t0 < 0f || (t1 >= 0f && ileri + t1 < geri + t0);
            }
            if (uc1) for (int j = enJ + 1; j < n; j++) noktalar.Add(new Vector3(cizgi[j].x, bas.y, cizgi[j].z));
            else for (int j = enJ; j >= 0; j--) noktalar.Add(new Vector3(cizgi[j].x, bas.y, cizgi[j].z));
            if (hedefli && OdaIciYol(uc1 ? GecitIc1 : GecitIc0, hedef, odaIci) >= 0f)
                for (int i = 1; i < yol.corners.Length; i++) noktalar.Add(new Vector3(yol.corners[i].x, bas.y, yol.corners[i].z));
            float uzunluk = 0f; var onceki = bas;
            foreach (var k in noktalar) { uzunluk += Vector3.Distance(onceki, k); onceki = k; }
            return uzunluk;
        }

        static float Yatay(Vector3 a, Vector3 b) { a.y = b.y; return Vector3.Distance(a, b); }

        /// Oda içinden (geçit bağlantısı olmadan) tam yol varsa uzunluğu, yoksa -1. Köşeler 'yol'da kalır.
        static float OdaIciYol(Vector3 a, Vector3 b, NavMeshQueryFilter f)
        {
            if (!NavMesh.CalculatePath(a, b, f, yol) || yol.status != NavMeshPathStatus.PathComplete) return -1f;
            float L = 0f; var c = yol.corners;
            for (int i = 1; i < c.Length; i++) L += Vector3.Distance(c[i - 1], c[i]);
            return L;
        }

        static NavMeshQueryFilter Suzgec => new() { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };

        /// Düz adım (2026-12-14, iç içe geçme yok): bas'tan hedef'e yürünebilir alanda kalarak gidilebilen en uzak nokta.
        /// Mobilyanın içine/üstüne düşen adım (eşyayı almak için "bir adım at") mobilyanın kenarında durur. Yol haritası yoksa hedef.
        public static Vector3 Kirp(Vector3 bas, Vector3 hedef)
        {
            var s = Suzgec;
            if (!NavMesh.SamplePosition(bas, out var b, 0.35f, s)) return hedef;
            var h = new Vector3(hedef.x, b.position.y, hedef.z);
            if (!NavMesh.Raycast(b.position, h, out var vur, s)) return hedef;
            return new Vector3(vur.position.x, hedef.y, vur.position.z);
        }

        /// a'dan b'ye düz çizgi yürünebilir alanda mı (revize 3, köşe yayı denetimi). Yol haritası yoksa serbest sayılır.
        public static bool AcikMi(Vector3 a, Vector3 b)
        {
            var s = Suzgec;
            if (!NavMesh.SamplePosition(a, out var h, 0.35f, s)) return true;
            return !NavMesh.Raycast(h.position, new Vector3(b.x, h.position.y, b.z), out _, s);
        }

        /// Merkezin çevresinde (tercih edilen yönden başlayıp iki yana dönerek) yürünebilir, mobilyasız bir nokta; ör. çocuğa verilen
        /// eşyanın indiği yer. Bulamazsa merkezin kendisi.
        public static Vector3 BosYer(Vector3 merkez, Vector3 yon, float mesafe)
        {
            var s = Suzgec;
            yon.y = 0f; if (yon.sqrMagnitude < 0.0001f) yon = Vector3.back; yon.Normalize();
            if (!NavMesh.SamplePosition(merkez, out var b, 0.35f, s)) return merkez + yon * mesafe;
            for (int i = 0; i < 7; i++)
            {
                float aci = (i + 1) / 2 * 50f * (i % 2 == 0 ? 1f : -1f);
                var d = Quaternion.Euler(0f, aci, 0f) * yon;
                var p = b.position + d * mesafe;
                if (!NavMesh.Raycast(b.position, p, out _, s)) return new Vector3(p.x, merkez.y, p.z);
            }
            return merkez + yon * mesafe * 0.5f;
        }
    }
}
