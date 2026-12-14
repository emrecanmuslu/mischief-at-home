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
            asil = new Color[dugmeler.Length]; numaraRenk = new Color[dugmeler.Length];
            for (int i = 0; i < dugmeler.Length; i++)
            {
                asil[i] = dugmeler[i].GetComponent<Kece>().renk; numaraRenk[i] = numaralar[i].color; // bonus etiketinde kahve
                int no = i;
                dugmeler[i].tiklandi.AddListener(() => Tiklandi(no));
            }
        }

        int acikSon; Color[] numaraRenk;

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
                var nr = numaraRenk[i]; nr.a = kilitli ? 0.55f : 1f; numaralar[i].color = nr;
                for (int s = 0; s < 3; s++)
                {
                    var im = yildizlar[i * 3 + s];
                    im.gameObject.SetActive(!kilitli);
                    im.color = s < y ? ay.yildizSari : new Color(0.55f, 0.43f, 0.35f, 0.5f);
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
        /// Telefon testi 2026-12-13: ekran açıldığı karede düzen henüz oturmadığından normalleştirilmiş konum yanlış
        /// hesaplanıyor, liste 1. seviye yerine 6. seviyeye kayıyordu. Artık bir kare beklenir, içerik doğrudan
        /// piksel konumuyla en tepeye alınır; aktif seviye zaten görünüyorsa hiç kaydırılmaz.
        void KaydirAktife(int acik)
        {
            kayma.Stop();
            if (kaydirRutin != null) StopCoroutine(kaydirRutin);
            kaydirma.StopMovement();
            icerik.anchoredPosition = new Vector2(icerik.anchoredPosition.x, 0f);
            if (isActiveAndEnabled) kaydirRutin = StartCoroutine(KaydirSonra(acik));
        }

        Coroutine kaydirRutin;
        System.Collections.IEnumerator KaydirSonra(int acik)
        {
            yield return null; // düzen otursun
            Canvas.ForceUpdateCanvases();
            kaydirma.StopMovement();
            icerik.anchoredPosition = new Vector2(icerik.anchoredPosition.x, 0f);
            kaydirRutin = null;
            if (acik < 0 || acik >= dugmeler.Length) yield break;
            var d = (RectTransform)dugmeler[acik].transform;
            float H = icerik.rect.height, h = ((RectTransform)kaydirma.viewport).rect.height;
            if (h < 10f || H <= h + 1f) yield break;
            float y = -d.anchoredPosition.y;                 // düğümün içerik tepesinden uzaklığı
            float alt = y + d.sizeDelta.y * 0.5f + 150f;      // yıldızlarıyla birlikte düğümün alt kenarı
            if (alt <= h) yield break;                        // zaten ekranda: kaydırma
            float hedef = Mathf.Clamp(y - h * 0.45f, 0f, H - h);
            if (hedef < 1f) yield break;
            kayma = Tween.Custom(this, 0f, hedef, Mathf.Lerp(0.6f, 1.6f, Mathf.Clamp01(hedef / (H - h))),
                (t, v) => t.icerik.anchoredPosition = new Vector2(t.icerik.anchoredPosition.x, v),
                Ease.InOutCubic, startDelay: 0.45f, useUnscaledTime: true);
        }

        void OnDisable() { kayma.Stop(); ziplama.Stop(); kaydirRutin = null; }
    }
}
