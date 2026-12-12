using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yaramaz çocuk: niyetini düşünce balonuyla gösterir, hedefe yürür, uzanır, şaşırır, kıkırdar.
    /// Kök yürür ve döner; "Beden" boşta sallanır (Canlilik). Yüzü yerel -z yönündedir.
    /// Update yok; her hareket bir tween.
    /// </summary>
    public class Cocuk : MonoBehaviour
    {
        public Canlilik beden;
        public Transform bas;
        public Transform balon;
        public SpriteRenderer balonSimge;
        public GameObject unlem, soru;
        [Tooltip("Yürüme hızı (metre/sn)")]
        public float hiz = 1.1f;
        [Tooltip("Balondaki simgenin boyu (metre)")]
        public float simgeBoyu = 0.42f;

        Vector3 balonOlcek; Sequence hareket; Tween uzanma, donus;

        void Awake()
        {
            balonOlcek = balon.localScale;
            balon.gameObject.SetActive(false);
            if (soru != null) soru.SetActive(false);
        }

        public void Yerles(Vector3 p, float aci)
        {
            Dur();
            transform.SetPositionAndRotation(p, Quaternion.Euler(0, aci, 0));
            BalonGizle(true);
        }

        /// Her hareketi keser, bedeni boşta sallanmaya döndürür.
        public void Dur()
        {
            hareket.Stop(); uzanma.Stop(); donus.Stop();
            if (beden != null) beden.Sifirla();
        }

        // ---------------- balon ----------------
        public void Niyet(Sprite simge, Color renk)
        {
            if (balonSimge != null)
            {
                balonSimge.sprite = simge; balonSimge.color = renk;
                balonSimge.gameObject.SetActive(simge != null);
                if (simge != null) balonSimge.transform.localScale = Vector3.one * (simgeBoyu / Mathf.Max(0.01f, simge.bounds.size.y));
            }
            if (unlem != null) unlem.SetActive(true);
            if (soru != null) soru.SetActive(false);
            BalonAc();
        }

        void BalonAc()
        {
            Tween.StopAll(balon);
            balon.gameObject.SetActive(true); balon.localScale = Vector3.zero;
            Tween.Scale(balon, balonOlcek, 0.45f, Ease.OutBack);
        }

        public void BalonGizle(bool hemen = false)
        {
            Tween.StopAll(balon);
            if (hemen || !balon.gameObject.activeSelf) { balon.gameObject.SetActive(false); return; }
            Tween.Scale(balon, Vector3.zero, 0.25f, Ease.InBack).OnComplete(() => balon.gameObject.SetActive(false));
        }

        /// İpucu: balon dikkat çeksin diye zıplar.
        public void BalonSalla() { if (balon.gameObject.activeSelf) Tween.PunchScale(balon, balonOlcek * 0.3f, 0.5f, 8); }

        // ---------------- hareket ----------------
        Quaternion Yuzu(Vector3 nokta)
        {
            var d = nokta - transform.position; d.y = 0;
            return d.sqrMagnitude < 0.0001f ? transform.rotation : Quaternion.LookRotation(-d);
        }

        public void BakDon(Vector3 nokta) { donus.Stop(); donus = Tween.Rotation(transform, Yuzu(nokta), 0.3f, Ease.OutQuad); }

        /// Hedefe yürür; süre 0 ise normal hızla. Bitince geriye dönen dizi tamamlanır.
        public Sequence Yuru(Vector3 hedef, float sure = 0f)
        {
            Dur();
            hedef.y = transform.position.y;
            float m = Vector3.Distance(transform.position, hedef);
            if (sure <= 0f) sure = Mathf.Max(0.2f, m / hiz);
            hareket = Sequence.Create()
                .Chain(Tween.Rotation(transform, Yuzu(hedef), 0.25f, Ease.OutQuad))
                .Chain(Tween.Position(transform, hedef, sure, m > 1.5f ? Ease.InOutSine : Ease.Linear));
            return hareket;
        }

        /// Hedefe uzanır (öne eğilip geri gelir, döngü).
        public void Uzan(Vector3 nokta)
        {
            uzanma.Stop();
            BakDon(nokta);
            beden.enabled = false;
            uzanma = Tween.LocalEulerAngles(beden.transform, Vector3.zero, new Vector3(-16f, 0, 0), 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        /// Planı bozulunca: "?" balonu, küçük zıplama.
        public void Saskin()
        {
            Dur();
            if (unlem != null) unlem.SetActive(false);
            if (balonSimge != null) balonSimge.gameObject.SetActive(false);
            if (soru != null) soru.SetActive(true);
            if (!balon.gameObject.activeSelf) BalonAc(); else Tween.PunchScale(balon, balonOlcek * 0.25f, 0.4f, 8);
            beden.Zipla(0.3f);
            Ses.Cal(Ses.Tur.Tik);
        }

        /// Sevinç / kaza sonrası kıkırdama.
        public void Kikir()
        {
            Dur();
            BalonGizle();
            beden.Zipla(0.4f);
            Tween.Delay(beden, 0.7f, b => b.Zipla(0.25f));
        }
    }
}
