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
    }
}
