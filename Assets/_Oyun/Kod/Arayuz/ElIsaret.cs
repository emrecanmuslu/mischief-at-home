using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Arayüzdeki bir düğmeyi gösteren el (A3 ilk oturum, Evim köprüsü, 2026-12-22): parmak ucu hedefin ortasına iner, basar
    /// (altında halka yayılır), kalkar; döngü hedef değişene dek sürer. Sürükleme öğreticisinin el resmini kullanır. Dokunmayı
    /// kesmez (raycast yok). Yalnız var olduğu sürece (köprü boyunca) çalışır; bellek ayırmaz.
    /// </summary>
    public class ElIsaret : MonoBehaviour
    {
        RectTransform el, halka, hedef, kok; readonly Vector3[] kose = new Vector3[4]; Image elResim; CanvasGroup halkaGrup; float t; bool gorunur;
        const float Dongu = 1.4f;

        public static ElIsaret Kur(Transform ust, Sprite sprite, Vector2 boy, Vector2 pivot)
        {
            var g = new GameObject("ElIsaret", typeof(RectTransform));
            var r = (RectTransform)g.transform; r.SetParent(ust, false);
            r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            var e = g.AddComponent<ElIsaret>();
            e.halka = Mekanik.Kece("Halka", r, new Vector2(150, 150), new Color(1f, 1f, 1f, 0.85f), 75f, false, false);
            e.halkaGrup = e.halka.gameObject.AddComponent<CanvasGroup>(); e.halkaGrup.alpha = 0f; e.halkaGrup.blocksRaycasts = false;
            e.el = new GameObject("El", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            e.el.SetParent(r, false); e.el.sizeDelta = boy; e.el.pivot = pivot;
            e.elResim = e.el.GetComponent<Image>(); e.elResim.sprite = sprite; e.elResim.raycastTarget = false; e.elResim.preserveAspect = true;
            e.el.gameObject.SetActive(false); e.halka.gameObject.SetActive(false);
            return e;
        }

        /// Hedef (null: el gizlenir). Aynı hedefse döngü sürer.
        public void Goster(RectTransform h)
        {
            if (h == hedef) return;
            hedef = h; t = 0f;
        }

        void LateUpdate()
        {
            bool var_ = hedef != null && hedef.gameObject.activeInHierarchy;
            if (var_ != gorunur) { gorunur = var_; el.gameObject.SetActive(var_); halka.gameObject.SetActive(var_); }
            if (!var_) return;
            t += Time.unscaledDeltaTime;
            var ust = (RectTransform)transform;
            Vector2 p = ust.InverseTransformPoint(hedef.TransformPoint(hedef.rect.center));
            // 0–0,3 iner ve basar; 0,3–0,6 basılı (halka yayılır); 0,6–0,9 kalkar; sonra bekler. İlk turda yavaşça belirir.
            float f = t % Dongu;
            float in_ = Mathf.Clamp01(f / 0.3f), kalk = Mathf.Clamp01((f - 0.6f) / 0.3f);
            float yuk = f < 0.3f ? Mathf.Lerp(70f, 0f, in_ * in_) : f < 0.6f ? 0f : Mathf.Lerp(0f, 70f, kalk);
            // Hedef ekranın altındaysa el aşağıya taşmasın: ters döner, parmak yukarıdan iner (ör. alt kenardaki OYNA düğmesi).
            if (kok == null) { var cv = GetComponentInParent<Canvas>(); kok = cv != null ? (RectTransform)cv.rootCanvas.transform : ust; }
            kok.GetWorldCorners(kose);
            float alt = ust.InverseTransformPoint(kose[0]).y; // ekranın alt kenarı (üst katmanın ölçüsü ekrandan büyük olabilir)
            bool ters = p.y - el.rect.height * el.pivot.y * 1.1f - 70f < alt + 10f; // en büyük ölçek ve en uzak kalkışla: basarken titremesin
            el.localEulerAngles = new Vector3(0f, 0f, ters ? 180f : 0f);
            el.anchoredPosition = p + (ters ? new Vector2(-yuk * 0.45f, yuk) : new Vector2(yuk * 0.45f, -yuk));
            el.localScale = Vector3.one * (f < 0.3f ? Mathf.Lerp(1.1f, 0.92f, in_) : f < 0.6f ? 0.92f : Mathf.Lerp(0.92f, 1.08f, kalk));
            var c = elResim.color; c.a = Mathf.Clamp01(t / 0.3f); elResim.color = c;
            float h = Mathf.Clamp01((f - 0.3f) / 0.6f);
            halka.anchoredPosition = p;
            halka.localScale = Vector3.one * Mathf.Lerp(0.35f, 1.25f, h);
            halkaGrup.alpha = f < 0.3f ? 0f : (1f - h) * 0.8f;
        }

        void OnDestroy() => Tween.StopAll(transform);
    }
}
