using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Tavandan ipe asılı nesne (2026-12-29, kullanıcı bulgusu S62: rüzgâr çanı masanın üstünde duruyordu, tavana asılı olmalıydı).
    /// Nesnenin tepesinden tavana (tenteye) ince bir ip çekilir. Akışla tetiklenince (IMekanikSonucu: rüzgâr çanı "caldi") ipin
    /// ucundan sallanır, yavaşça durulur. Yerleşim durumunda "asili=<tavanın yüksekliği>" ile eklenir (AkisHedefi.BaslangicDurumu).
    /// Update yok.
    /// </summary>
    public class AsiliIp : MonoBehaviour, IMekanikSonucu
    {
        Vector3 tepe; Vector3 p0; Quaternion r0; Tween salinim;
        static readonly Color IpRengi = new(0.42f, 0.32f, 0.22f);

        public void Kur(float tavanY)
        {
            // nesnenin görsel tepesi
            bool ilk = true; Bounds b = default;
            foreach (var r in GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            float ust = ilk ? transform.position.y + 0.4f : b.max.y;
            float boy = tavanY - ust; if (boy < 0.05f) return;
            tepe = new Vector3(transform.position.x, tavanY, transform.position.z);
            var g = new GameObject("AsmaIp"); g.transform.SetParent(transform, true);
            g.transform.position = new Vector3(transform.position.x, ust + boy * 0.5f, transform.position.z);
            g.transform.rotation = Quaternion.identity;
            var ls = transform.lossyScale; g.transform.localScale = new Vector3(0.008f / ls.x, boy * 0.5f / ls.y, 0.008f / ls.z); // silindir 2 birim boyunda
            g.AddComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
            var mr = g.AddComponent<MeshRenderer>(); var ay = ArayuzAyarlari.Ornek; if (ay != null) mr.sharedMaterial = ay.duzRenk;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Parca.CanliBoya(mr, IpRengi);
            p0 = transform.position; r0 = transform.rotation;
        }

        /// Çan çaldı: ipin tepesinden sallanır (sönümlü), çan ayrıca kendi sesini çalar (AkisHedefi olayı).
        public void MekanikBitti(string olay)
        {
            if (tepe == Vector3.zero) return;
            salinim.Stop();
            var eksen = Vector3.Cross(Vector3.up, transform.forward).normalized; if (eksen.sqrMagnitude < 0.01f) eksen = Vector3.right;
            salinim = Tween.Custom(this, 0f, 1f, 2.2f, (a, t) =>
            {
                float aci = Mathf.Sin(t * Mathf.PI * 7f) * 16f * (1f - t);
                var q = Quaternion.AngleAxis(aci, eksen);
                a.transform.SetPositionAndRotation(a.tepe + q * (a.p0 - a.tepe), q * a.r0);
            });
        }
    }
}
