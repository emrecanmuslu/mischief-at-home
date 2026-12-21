using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// "Ver" göstergesi. Mobil test 2026-12-21 (kullanıcı kararı "ikisi de"): çocuğun başının üstünde hiç balon olmaz; eski
    /// "Ver!/Aldı!/Tak!" konuşma balonu kalktı. Yerine hedefin dibinde yumuşak bir keçe halka çıkar (yere yatık elips, hafif nabız):
    /// tutulan eşya çocuğun üstüne gelince çocuğun ayaklarının dibinde, takma yerinde yuvanın çevresinde. Bırakınca halka büyüyüp
    /// söner ve yıldızlar saçılır (aldı/takıldı); istemezse halka kızarır, "hayır" der gibi sallanıp söner. Öğretici ("yakından bak")
    /// halkası eşyanın dibinde; yazısı alttaki bildirimde (OyunAkisi). Halka çalışma anında bir kez kurulur; yalnız açıkken her kare
    /// hedefi izler (LateUpdate erken döner). Eski balon parçaları (rozet, yazı, el…) sahnede durur ama hiç açılmaz.
    /// </summary>
    public class VerRozeti : MonoBehaviour
    {
        public static VerRozeti Ornek { get; private set; }
        [Header("Eski balon (2026-12-21'den beri hiç açılmaz)")]
        public RectTransform rozet;
        public TMP_Text yazi;
        public RectTransform el;
        public Image[] yildizlar;
        public Image carpi;
        public RectTransform kuyruk;

        static readonly Color HalkaRenk = new(1f, 0.78f, 0.36f, 0.42f);
        static readonly Color HalkaRet = new(0.88f, 0.33f, 0.24f, 0.5f);

        RectTransform halka, daire, yildizKok; Kece halkaKece; CanvasGroup halkaGrup;
        Transform hedef; Camera kam; RectTransform tuval; Tween nabizTw; bool acik, ipucu; float yaricap = 0.32f;

        void Awake()
        {
            Ornek = this; tuval = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform; /* kök tuval: kendi alt tuvali olabilir */
            if (rozet != null) rozet.gameObject.SetActive(false);
        }
        void OnDestroy() { if (Ornek == this) Ornek = null; }

        void HalkaKur()
        {
            if (halka != null) return;
            var g = new GameObject("VerHalka", typeof(RectTransform));
            halka = (RectTransform)g.transform; halka.SetParent(transform, false);
            halka.anchorMin = halka.anchorMax = new Vector2(0.5f, 0.5f);
            halkaGrup = g.AddComponent<CanvasGroup>(); halkaGrup.blocksRaycasts = false; halkaGrup.interactable = false;
            // daire (kare keçe, tam yuvarlak) dikeyde basılır: yere yatık elips olur (keçenin köşesi hap değil gerçek elips çizer)
            var d = new GameObject("Daire", typeof(RectTransform)); daire = (RectTransform)d.transform; daire.SetParent(halka, false);
            halkaKece = d.AddComponent<Kece>(); halkaKece.renk = HalkaRenk; halkaKece.yaricap = 2000f; halkaKece.dikis = true; halkaKece.golge = false;
            daire.sizeDelta = new Vector2(200f, 200f); halkaKece.Kur();
            foreach (var im in d.GetComponentsInChildren<Graphic>(true)) im.raycastTarget = false;
            // aldı anında saçılan yıldızlar (eski rozetin yıldızları buraya taşınır)
            var yk = new GameObject("Yildizlar", typeof(RectTransform)); yildizKok = (RectTransform)yk.transform; yildizKok.SetParent(transform, false);
            yildizKok.anchorMin = yildizKok.anchorMax = new Vector2(0.5f, 0.5f);
            if (yildizlar != null) foreach (var y in yildizlar) if (y != null) { y.rectTransform.SetParent(yildizKok, false); y.raycastTarget = false; y.gameObject.SetActive(false); }
            g.SetActive(false);
        }

        /// Hedefin (çocuk: kökü = ayak dibi; takma yeri: yuvası) çevresinde halka. r: halkanın yarıçapı (metre).
        public void Goster(Transform yer, float r = 0.32f)
        {
            HalkaKur();
            ipucu = false; hedef = yer; kam = Camera.main; yaricap = r;
            if (acik) { Izle(); return; } // açıkken başka hedefe geçti (çocuk ↔ takma yeri)
            acik = true;
            Tween.StopAll(halka); Tween.StopAll(halkaGrup); nabizTw.Stop();
            halkaKece.RenkAyarla(HalkaRenk);
            halka.gameObject.SetActive(true); halka.localScale = Vector3.one * 0.4f; halkaGrup.alpha = 0f;
            Izle();
            Tween.Scale(halka, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            Tween.Alpha(halkaGrup, 1f, 0.2f, useUnscaledTime: true)
                .OnComplete(this, t => { if (t.acik) t.nabizTw = Tween.Alpha(t.halkaGrup, 1f, 0.55f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true); });
        }

        /// Öğretici halka: bir eşyanın dibinde (yazısı ekranın altındaki bildirimde). Gizle ile kapanır.
        public void Ipucu(Transform nesne, float r)
        {
            Goster(nesne, r);
            ipucu = true;
        }
        public bool IpucuAcik => acik && ipucu;

        /// Eşya hedeften uzaklaştı: söner.
        public void Gizle()
        {
            if (!acik) return;
            acik = false; ipucu = false; nabizTw.Stop(); Tween.StopAll(halka); Tween.StopAll(halkaGrup);
            Tween.Alpha(halkaGrup, 0f, 0.18f, useUnscaledTime: true).OnComplete(this, t => { if (!t.acik) t.halka.gameObject.SetActive(false); });
        }

        /// Bırakıldı, çocuk aldı (ya da takıldı): halka genişleyip söner, yıldızlar saçılır.
        public void Aldi()
        {
            if (!acik) return;
            acik = false; ipucu = false; nabizTw.Stop(); Tween.StopAll(halka); Tween.StopAll(halkaGrup);
            halkaGrup.alpha = 1f;
            Tween.Scale(halka, Vector3.one * 1.45f, 0.45f, Ease.OutCubic, useUnscaledTime: true);
            Tween.Alpha(halkaGrup, 0f, 0.3f, startDelay: 0.2f, useUnscaledTime: true).OnComplete(this, t => { if (!t.acik) t.halka.gameObject.SetActive(false); });
            if (yildizlar == null) return;
            yildizKok.anchoredPosition = halka.anchoredPosition;
            for (int i = 0; i < yildizlar.Length; i++)
            {
                if (yildizlar[i] == null) continue;
                var y = yildizlar[i].rectTransform; y.gameObject.SetActive(true); Tween.StopAll(y); Tween.StopAll(yildizlar[i]);
                yildizlar[i].color = Color.white;
                float a = (i / (float)yildizlar.Length) * Mathf.PI * 2f + 0.4f;
                y.anchoredPosition = Vector2.zero; y.localScale = Vector3.one * 0.4f;
                Tween.UIAnchoredPosition(y, new Vector2(Mathf.Cos(a), Mathf.Sin(a) * 0.6f + 0.6f) * 170f, 0.55f, Ease.OutCubic, useUnscaledTime: true);
                Tween.Scale(y, Vector3.one * 0.8f, 0.25f, Ease.OutBack, useUnscaledTime: true);
                Tween.Alpha(yildizlar[i], 1f, 0f, 0.3f, startDelay: 0.35f, useUnscaledTime: true)
                    .OnComplete(y, o => o.gameObject.SetActive(false));
            }
        }

        /// Bırakıldı ama çocuk istemedi: halka kızarır, "hayır" der gibi yana sallanır, söner.
        public void Reddetti()
        {
            if (!acik) return;
            acik = false; ipucu = false; nabizTw.Stop(); Tween.StopAll(halka); Tween.StopAll(halkaGrup);
            halkaGrup.alpha = 1f; halkaKece.RenkAyarla(HalkaRet);
            Tween.PunchLocalPosition(halka, new Vector3(28f, 0f, 0f), 0.5f, 9, useUnscaledTime: true);
            Tween.Alpha(halkaGrup, 0f, 0.25f, startDelay: 0.55f, useUnscaledTime: true).OnComplete(this, t => { if (!t.acik) t.halka.gameObject.SetActive(false); });
        }

        void LateUpdate() { if (acik) Izle(); }

        /// Halkayı hedefin yerine koyar; boyu ve basıklığı yerdeki dairenin ekrandaki izdüşümünden (kamera açısına uyar).
        void Izle()
        {
            if (hedef == null || kam == null || halka == null) return;
            var p = hedef.position;
            var ek = kam.WorldToScreenPoint(p);
            if (ek.z < 0f) { halkaGrup.alpha = 0f; return; }
            var sag = kam.transform.right; sag.y = 0f; sag = sag.sqrMagnitude > 1e-4f ? sag.normalized : Vector3.right;
            var ileri = Vector3.Cross(sag, Vector3.up);
            var es = kam.WorldToScreenPoint(p + sag * yaricap);
            var ei = kam.WorldToScreenPoint(p + ileri * yaricap);
            float olcek = tuval.rect.width / Mathf.Max(1f, Screen.width);
            float w = Mathf.Clamp(Mathf.Abs(es.x - ek.x) * 2f * olcek, 70f, 520f);
            float h = Mathf.Clamp(Mathf.Abs(ei.y - ek.y) * 2f * olcek, 30f, w);
            if (Mathf.Abs(daire.sizeDelta.x - w) > 0.5f) daire.sizeDelta = new Vector2(w, w);
            daire.localScale = new Vector3(1f, h / w, 1f);
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, ek, null, out var yer);
            halka.anchoredPosition = yer;
        }
    }
}
