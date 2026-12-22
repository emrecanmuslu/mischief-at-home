using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Küçük bahçe fıskiyesi (D3-8, A3b; Seviye 107): bir vanaya (DokunEsya, bölüm verisi "fiskiye=x,z") bağlıdır; vana açıkken
    /// yerdeki fıskiye başı döner, su tutamları saçar ve akan su sesi o noktadan (3B) gelir; vana kapanınca su yavaşça kesilir.
    /// Update yok: 0,14 sn'lik seyrek döngü, yalnız bölüm oynanırken ve su açıkken. Bölüm kapanınca nesneyle birlikte gider.
    /// </summary>
    public class FiskiyeSuyu : MonoBehaviour
    {
        static readonly Color Su = new(0.62f, 0.80f, 0.92f);
        Transform bas; Sequence dongu; Tween donme; DonguSesi ses; bool acik;

        public static FiskiyeSuyu Kur(Transform ust, Vector3 yer, Material malzeme)
        {
            // zemin: yukarıdan ışınla (serbest eşyalar sayılmaz); bulunamazsa verilen yükseklik
            if (Physics.Raycast(yer + Vector3.up * 1.5f, Vector3.down, out var h, 3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && h.collider.attachedRigidbody == null) yer.y = h.point.y;
            var k = new GameObject("Fiskiye").transform; k.SetParent(ust, true); k.position = yer;
            var f = k.gameObject.AddComponent<FiskiyeSuyu>();
            // kazık + dönen baş (iki küçük silindir; yassı disk değil: baş boyu çapının yarısından fazla)
            Parca(k, PrimitiveType.Cylinder, new Vector3(0, 0.06f, 0), new Vector3(0.025f, 0.06f, 0.025f), malzeme);
            f.bas = new GameObject("Bas").transform; f.bas.SetParent(k, false); f.bas.localPosition = new Vector3(0, 0.13f, 0);
            Parca(f.bas, PrimitiveType.Cylinder, Vector3.zero, new Vector3(0.05f, 0.018f, 0.05f), malzeme);
            Parca(f.bas, PrimitiveType.Cube, new Vector3(0.035f, 0.012f, 0), new Vector3(0.05f, 0.012f, 0.014f), malzeme);
            return f;
        }

        static void Parca(Transform ust, PrimitiveType tur, Vector3 yer, Vector3 boy, Material m)
        {
            var g = GameObject.CreatePrimitive(tur);
            Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(ust, false); g.transform.localPosition = yer; g.transform.localScale = boy;
            var r = g.GetComponent<MeshRenderer>(); if (m != null) r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        /// Vana açık/kapalı (DokunEsya.degisti).
        public void Ayarla(bool ac)
        {
            if (acik == ac && (ac ? dongu.isAlive : !dongu.isAlive)) return;
            acik = ac;
            if (ac)
            {
                ses ??= new DonguSesi(transform, "Sesler/Fiskiye", 0.4f, 1f, 10f);
                ses.Konum(bas.position); ses.Ac(0.5f);
                donme.Stop(); donme = Tween.LocalEulerAngles(bas, Vector3.zero, new Vector3(0, 360f, 0), 1.6f, Ease.Linear, -1);
                dongu.Stop();
                dongu = Sequence.Create(-1).ChainDelay(0.14f).ChainCallback(this, f => f.Sac());
            }
            else
            {
                dongu.Stop(); ses?.Kapa(0.6f);
                donme.Stop(); donme = Tween.LocalEulerAngles(bas, bas.localEulerAngles, bas.localEulerAngles + new Vector3(0, 60f, 0), 0.8f, Ease.OutCubic);
                Parcacik.Tutam(bas.position, Su, 3, 0.15f, 0.2f, 0.03f, 0.5f); // son damlalar
            }
        }

        void Sac()
        {
            var y = BolumYoneticisi.Etkin;
            if (y != null && !y.Oynaniyor) return;
            Parcacik.Tutam(bas.position + Vector3.up * 0.02f, Su, 2, 0.55f, 0.55f, 0.03f, 0.65f);
        }

        void OnDestroy() { dongu.Stop(); donme.Stop(); ses?.Durdur(); }
    }
}
