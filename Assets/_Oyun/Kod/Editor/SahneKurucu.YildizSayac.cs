using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Yıldız sayaçları dükkân düğmesi (mobil test 2026-12-21): ana ekran ve Bölümler (harita) üstündeki yıldız sayacına dokununca
    /// yıldız dükkânı açılır; köşedeki turuncu "+" (Evim sayacıyla aynı) düğme olduğunu söyler. "2 · Sahneyi Kur" da aynısını kurar;
    /// açık sahneye yalnız bu parçayı eklemek için menü.
    /// </summary>
    public static partial class SahneKurucu
    {
        [MenuItem("Yaramaz/Yıldız sayaçlarını dükkân düğmesi yap")]
        public static void YildizSayaclariniDugmeYap()
        {
            var akis = Object.FindFirstObjectByType<OyunAkisi>(FindObjectsInactive.Include);
            if (akis == null || akis.yildizSayisi == null) { Debug.LogWarning("[Kurucu] OyunAkisi/yıldız sayacı yok"); return; }
            akis.anaYildizDugmesi = YildizSayacDugmesi((RectTransform)akis.yildizSayisi.transform.parent);
            EditorUtility.SetDirty(akis);
            var h = Object.FindFirstObjectByType<HaritaEkrani>(FindObjectsInactive.Include);
            if (h != null && h.toplamYildiz != null) { h.yildizDugmesi = YildizSayacDugmesi((RectTransform)h.toplamYildiz.transform.parent); EditorUtility.SetDirty(h); }
            // ipucu sayaçları da (mobil test 2, 2026-12-21): ana ekran ipucu sayacına "+", bölüm içi ipucu düğmesine dükkân açan "+"
            if (akis.anaIpucuSayisi != null) akis.anaIpucuDugmesi = YildizSayacDugmesi((RectTransform)akis.anaIpucuSayisi.transform.parent);
            if (akis.ipucuDugmesi != null) akis.ipucuArtiDugmesi = IpucuArtiDugmesi((RectTransform)akis.ipucuDugmesi.transform);
            EditorSceneManager.MarkSceneDirty(akis.gameObject.scene); EditorSceneManager.SaveScene(akis.gameObject.scene);
            Debug.Log("[Kurucu] Yıldız sayaçları dükkân düğmesi yapıldı.");
        }

        /// Bölüm içi ipucu düğmesinin sol alt köşesine ayrı dokunulan turuncu "+" (ipucu dükkânı). Düğmenin kendisi ipucu verir;
        /// "+" kendi KeceDugme'siyle dokunuşu alır (üstteki çocuk olduğundan alttaki ipucu düğmesine geçmez). Parmak için 64 px.
        static KeceDugme IpucuArtiDugmesi(RectTransform dugme)
        {
            var eski = dugme.Find("Arti"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var ay = ArayuzAyarlari.Ornek;
            var arti = Kece(dugme, "Arti", ay.turuncu, new Vector2(64, 64), Orta, new Vector2(-64, -64), 32);
            var ak = arti.GetComponent<Kece>(); if (ak != null) { ak.dikis = false; ak.golgeKayma = 4; ak.Kur(); }
            Yazi(arti, "Yazi", null, "+", 50, Color.white, true, new Vector2(0, 3), new Vector2(60, 60));
            foreach (var g in arti.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            return DugmeYap(arti, false);
        }

        /// Sayaç keçesini düğme yapar ve sol alt köşesine turuncu "+" rozeti koyar (Evim sayacıyla aynı ölçü ve yer).
        static KeceDugme YildizSayacDugmesi(RectTransform kutu)
        {
            var eski = kutu.Find("Arti"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var d = kutu.GetComponent<KeceDugme>(); if (d == null) d = DugmeYap(kutu, false);
            var ay = ArayuzAyarlari.Ornek;
            var arti = Kece(kutu, "Arti", ay.turuncu, new Vector2(48, 48), AltSol, new Vector2(6, 8), 24);
            // süs rozeti (dokunuşu sayaç düğmesi alır): dokunmaz, yoksa Kece her yeniden kuruluşta gövdeyi dokunur yapar ve sahne kurucunun çıktısından sapardı
            var ak = arti.GetComponent<Kece>(); if (ak != null) { ak.dikis = false; ak.golgeKayma = 3; ak.dokunmaz = true; ak.Kur(); }
            Yazi(arti, "Yazi", null, "+", 38, Color.white, true, new Vector2(0, 2), new Vector2(44, 44));
            foreach (var g in arti.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            return d;
        }
    }
}
