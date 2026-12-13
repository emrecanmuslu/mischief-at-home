using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Dünya haritası (kullanıcı kararı 2026-12-13): bölümler alt alta, her bölümün başında kazanılan yıldız (x/en çok),
    /// altında seviyeler zikzak yol üstünde yuvarlak keçe düğmeler. Açılınca liste en baştan (1. bölüm) başlar ve
    /// en son açılan seviyeye kayar; o seviye nabız atar, üstünde ok zıplar. Kilitli seviye soluk, dokununca sallanır.
    /// Düğümler sahne kurulurken kodla dizilir (SahneKurucu.Harita); bu bileşen yalnız durumlarını günceller. Update yok.
    /// </summary>
    public class HaritaEkrani : MonoBehaviour
    {
        public ScrollRect kaydirma;
        public RectTransform icerik;
        public KeceDugme geriDugmesi;
        public TMP_Text toplamYildiz;
        [Header("Seviyeler (oynanma sırasıyla)")]
        public KeceDugme[] dugmeler;
        public TMP_Text[] numaralar;
        [Tooltip("Her seviyenin altında 3 yıldız: seviye i → [3i, 3i+2]")]
        public Image[] yildizlar;
        [Header("Bölümler")]
        public TMP_Text[] grupYildiz, grupBaslik, grupAd;
        public BolumGrubu[] gruplar;
        public int[] grupIlk, grupAdet;
        public RectTransform isaret;
        public Color kilitRengi = new(0.74f, 0.68f, 0.62f);

        public event Action<int> Secildi;
        Color[] asil; Tween kayma, ziplama;

        void Awake()
        {
            for (int g = 0; g < grupBaslik.Length; g++)
            {
                if (grupBaslik[g] != null) grupBaslik[g].text = Dil.F("harita.bolum", "Bölüm {0}", g + 1);
                if (grupAd[g] != null) grupAd[g].text = grupAdet[g] > 0 ? gruplar[g].ad.ToString() : Dil.T("harita.yakinda", "Yakında…");
            }
            asil = new Color[dugmeler.Length];
            for (int i = 0; i < dugmeler.Length; i++)
            {
                asil[i] = dugmeler[i].GetComponent<Kece>().renk;
                int no = i;
                dugmeler[i].tiklandi.AddListener(() => Tiklandi(no));
            }
        }

        int acikSon;

        void Tiklandi(int no)
        {
            if (no > acikSon) { Tween.PunchLocalRotation(dugmeler[no].transform, new Vector3(0, 0, 14), 0.4f, 8); Ses.Cal(Ses.Tur.Tik, 0.6f, 0.7f); Titresim.Cal(Titresim.Tur.Uyari); return; }
            Secildi?.Invoke(no);
        }

        /// acik: oynanabilen en son seviye (0 tabanlı); yildizAl(i): seviye i'nin en iyi yıldızı.
        public void Goster(int acik, Func<int, int> yildizAl)
        {
            acikSon = acik;
            var ay = ArayuzAyarlari.Ornek;
            int toplam = 0;
            for (int i = 0; i < dugmeler.Length; i++)
            {
                bool kilitli = i > acik;
                int y = yildizAl(i); toplam += y;
                var k = dugmeler[i].GetComponent<Kece>();
                k.RenkAyarla(kilitli ? kilitRengi : asil[i]);
                numaralar[i].color = new Color(1, 1, 1, kilitli ? 0.55f : 1f);
                for (int s = 0; s < 3; s++)
                {
                    var im = yildizlar[i * 3 + s];
                    im.gameObject.SetActive(!kilitli);
                    im.color = s < y ? ay.yildizSari : new Color(0.55f, 0.43f, 0.35f, 0.35f);
                }
                bool aktif = i == acik;
                if (dugmeler[i].nabiz != aktif) { dugmeler[i].nabiz = aktif; dugmeler[i].gameObject.SetActive(false); dugmeler[i].gameObject.SetActive(true); }
            }
            for (int g = 0; g < grupYildiz.Length; g++)
            {
                if (grupYildiz[g] == null) continue;
                int t = 0;
                for (int i = grupIlk[g]; i < grupIlk[g] + grupAdet[g] && i < dugmeler.Length; i++) t += yildizAl(i);
                grupYildiz[g].text = $"{t}/{grupAdet[g] * 3}";
            }
            if (toplamYildiz != null) toplamYildiz.text = toplam.ToString();

            // ok aktif seviyenin üstünde zıplar
            if (isaret != null && acik >= 0 && acik < dugmeler.Length)
            {
                var d = (RectTransform)dugmeler[acik].transform;
                isaret.SetParent(d.parent, false); isaret.SetAsLastSibling();
                float ust = d.anchoredPosition.y + d.sizeDelta.y * 0.5f + 70f;
                isaret.anchoredPosition = new Vector2(d.anchoredPosition.x, ust);
                ziplama.Stop();
                ziplama = Tween.UIAnchoredPositionY(isaret, ust, ust + 26f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
            }
            KaydirAktife(acik);
        }

        /// Liste en baştan başlar, kısa bir bekleyişten sonra aktif seviyeye yumuşakça kayar (kullanıcı isteği).
        void KaydirAktife(int acik)
        {
            kayma.Stop();
            Canvas.ForceUpdateCanvases();
            kaydirma.verticalNormalizedPosition = 1f;
            if (acik < 0 || acik >= dugmeler.Length) return;
            var d = (RectTransform)dugmeler[acik].transform;
            float H = icerik.rect.height, h = ((RectTransform)kaydirma.viewport).rect.height;
            if (H <= h + 1f) return;
            float y = -d.anchoredPosition.y; // içeriğin tepesinden aşağı uzaklık
            float hedef = 1f - Mathf.Clamp01((y - h * 0.55f) / (H - h));
            if (hedef > 0.995f) return;
            kayma = Tween.Custom(this, 1f, hedef, Mathf.Lerp(0.6f, 1.6f, 1f - hedef), (t, v) => t.kaydirma.verticalNormalizedPosition = v,
                Ease.InOutCubic, startDelay: 0.45f, useUnscaledTime: true);
        }

        void OnDisable() { kayma.Stop(); ziplama.Stop(); }
    }
}
