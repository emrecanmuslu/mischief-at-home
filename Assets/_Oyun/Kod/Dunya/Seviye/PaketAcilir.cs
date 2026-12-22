using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Açılan paket (Bölüm 2, 2026-12-14: doğum günü hediyesi, kargo kutusu, küplü "hediye"): çocuk paketi alınca ya da kazada
    /// kurdelesini çekince (IVarisTepkisi) kurdele/bant kopar, kapak kalkıp yana takla atarak düşer, kâğıt kırpıntıları saçılır,
    /// içindeki (varsa) görünür. Bir kez olur. Update yok.
    /// </summary>
    public class PaketAcilir : MonoBehaviour, IVarisTepkisi
    {
        [Tooltip("Kalkıp düşen kapak")]
        public Transform kapak;
        [Tooltip("Açılınca kaybolan kurdele / koli bandı parçaları")]
        public GameObject[] kurdele;
        [Tooltip("Açılınca görünen içerik (başta kapalı)")]
        public GameObject icerik;
        public Color kirpintiRengi = new(0.90f, 0.80f, 0.52f);

        bool acildi;

        public void CocukVardi()
        {
            if (acildi) return;
            acildi = true;
            var p = transform.position + Vector3.up * 0.2f;
            if (kurdele != null) foreach (var k in kurdele) if (k != null) k.SetActive(false);
            if (icerik != null) icerik.SetActive(true);
            Ses.Cal3B(Ses.Tur.Kagit, p, 0.8f, 1f, 12f); // paket kâğıdı / kurdele yırtılır
            Parcacik.Sac(p, kirpintiRengi, 9, 0.45f);
            if (kapak == null) return;
            // kapak menteşesiz kalkar: yukarı fırlar, yana döner, paketin yanına iner
            var bas = kapak.localPosition; var r = kapak.localRotation;
            var yan = new Vector3(0.22f, -0.02f, -0.05f);
            Tween.Custom(this, 0f, 1f, 0.6f, (t, x) =>
            {
                if (t.kapak == null) return;
                var q = Vector3.Lerp(bas, bas + yan, x); q.y += Mathf.Sin(x * Mathf.PI) * 0.22f - x * (bas.y + 0.01f);
                t.kapak.localPosition = q;
                t.kapak.localRotation = r * Quaternion.Euler(0f, 0f, -120f * x);
            }, Ease.OutQuad);
            Tween.Delay(this, 0.6f, t => Ses.Cal3B(Ses.Tur.Birak, t.transform.position, 0.5f, 1.2f, 8f));
        }
    }
}
