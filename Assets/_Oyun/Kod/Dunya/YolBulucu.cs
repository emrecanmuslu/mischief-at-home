using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz
{
    /// <summary>Yerdeki yol (çocuk ve hayvanlar ortak): büyük mobilyanın etrafından dolaşır; bulamazsa düz gider.</summary>
    public static class YolBulucu
    {
        static NavMeshPath yol;

        /// bas'tan hedef'e köşe noktaları (bas hariç, hepsi bas yüksekliğinde). Toplam uzunluğu döndürür.
        public static float Bul(Vector3 bas, Vector3 hedef, List<Vector3> noktalar)
        {
            noktalar.Clear();
            yol ??= new NavMeshPath();
            var suzgec = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };
            if (NavMesh.SamplePosition(hedef, out var hh, 1.5f, suzgec)) hedef = hh.position;
            Vector3 b0 = NavMesh.SamplePosition(bas, out var bb, 1.5f, suzgec) ? bb.position : bas;
            if (NavMesh.CalculatePath(b0, hedef, suzgec, yol) && yol.status != NavMeshPathStatus.PathInvalid && yol.corners.Length > 1)
                for (int i = 1; i < yol.corners.Length; i++) noktalar.Add(new Vector3(yol.corners[i].x, bas.y, yol.corners[i].z));
            else noktalar.Add(new Vector3(hedef.x, bas.y, hedef.z));
            float uzunluk = 0f; var onceki = bas;
            foreach (var n in noktalar) { uzunluk += Vector3.Distance(onceki, n); onceki = n; }
            return uzunluk;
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
