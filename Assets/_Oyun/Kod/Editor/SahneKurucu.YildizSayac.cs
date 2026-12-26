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
        /// "+" kendi KeceDugme'siyle dokunuşu alır (üstteki çocuk olduğundan alttaki ipucu düğmesine geçmez).
        /// Dokunma alanı (mobil test denetimi 2026-12-22, kural: en az 120 px): görünen rozet 76 px, düğmenin kenarında (45°); asıl
        /// dokunma alanı 120x120 görünmez kare, rozetten dışarı (sol alta) kaymış: 186'lık ipucu düğmesinin yalnız ~%14'ünü örter,
        /// düğmenin büyük kısmı ipucu vermeye devam eder.
        static KeceDugme IpucuArtiDugmesi(RectTransform dugme)
        {
            var eski = dugme.Find("Arti"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var ay = ArayuzAyarlari.Ornek;
            var arti = Kece(dugme, "Arti", ay.turuncu, new Vector2(76, 76), Orta, new Vector2(-70, -70), 38);
            var ak = arti.GetComponent<Kece>(); if (ak != null) { ak.dikis = false; ak.golgeKayma = 4; ak.Kur(); }
            Yazi(arti, "Yazi", null, "+", 58, Color.white, true, new Vector2(0, 3), new Vector2(72, 72));
            foreach (var g in arti.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            var d = DugmeYap(arti, false);
            DokunmaAlani(arti, new Vector2(120, 120), new Vector2(-8, -8)); // ipucu düğmesinin merkezine göre (-138..-18)
            return d;
        }

        /// Görünmez dokunma alanı (en az 120 px kuralı): saydam, çizilmeyen (cullTransparentMesh) ama dokunuş alan kare; dokunuş
        /// üstteki düğmeye (KeceDugme/Button) geçer. Yeniden kurulumda eskisi silinir.
        static void DokunmaAlani(RectTransform ust, Vector2 boyut, Vector2 yer)
        {
            var eski = ust.Find("DokunmaAlani"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var t = Bos2("DokunmaAlani", ust); Yerlestir(t, Orta, yer, boyut);
            var im = t.gameObject.AddComponent<Image>(); im.color = Color.clear; im.raycastTarget = true;
            var cr = t.GetComponent<CanvasRenderer>(); if (cr != null) cr.cullTransparentMesh = true;
        }

        /// Sayaç keçesini düğme yapar ve sol alt köşesine turuncu "+" rozeti koyar (Evim sayacıyla aynı ölçü ve yer).
        static KeceDugme YildizSayacDugmesi(RectTransform kutu)
        {
            var eski = kutu.Find("Arti"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var d = kutu.GetComponent<KeceDugme>(); if (d == null) d = DugmeYap(kutu, false);
            var ay = ArayuzAyarlari.Ornek;
            var arti = Kece(kutu, "Arti", ay.turuncu, Vector2.one * ArayuzOlcu.Arti, AltSol, ArayuzOlcu.ArtiYer, ArayuzOlcu.ArtiYaricap);
            // süs rozeti (dokunuşu sayaç düğmesi alır): dokunmaz, yoksa Kece her yeniden kuruluşta gövdeyi dokunur yapar ve sahne kurucunun çıktısından sapardı
            var ak = arti.GetComponent<Kece>(); if (ak != null) { ak.dikis = false; ak.golgeKayma = 3; ak.dokunmaz = true; ak.Kur(); }
            Yazi(arti, "Yazi", null, "+", ArayuzOlcu.ArtiYazi, Color.white, true, new Vector2(0, 2), ArayuzOlcu.ArtiYaziBoy);
            foreach (var g in arti.GetComponentsInChildren<Graphic>()) g.raycastTarget = false;
            // dokunma alanı en az 120 px yüksek (mobil test denetimi 2026-12-22): sayaç 100 px; görünmez alan üstten/alttan 10 px taşar
            var r = kutu.rect.size; DokunmaAlani(kutu, Vector2.Max(r, Vector2.one * ArayuzOlcu.DokunmaMin), Vector2.zero);
            return d;
        }
    }
}
