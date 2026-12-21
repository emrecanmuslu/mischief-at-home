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
    /// Performans paketi 4 (2026-12-21): kaydırılan yollar (düğümler, yıldızlar, süsler) sahnede değil, HaritaIcerik prefabında;
    /// harita ilk açıldığında kurulur (sahne ~4.800 nesne hafifledi, açılış hızlandı) ve sonra yerinde kalır.
    /// </summary>
    public class HaritaEkrani : MonoBehaviour
    {
        public ScrollRect kaydirma;
        [System.NonSerialized] public RectTransform icerik;
        public KeceDugme geriDugmesi;
        public TMP_Text toplamYildiz;
        // içerikten (HaritaIcerik prefabı) gelen bağlantılar: harita ilk açılınca dolar
        [System.NonSerialized] public KeceDugme[] dugmeler;
        [System.NonSerialized] public TMP_Text[] numaralar;
        /// Her seviyenin altında 3 yıldız: seviye i → [3i, 3i+2]
        [System.NonSerialized] public Image[] yildizlar;
        [System.NonSerialized] public TMP_Text[] grupYildiz, grupBaslik, grupAd;
        [System.NonSerialized] public RectTransform isaret;
        [System.NonSerialized] public RectTransform onizleme;
        [System.NonSerialized] public Image onizlemeSimge;
        [System.NonSerialized] public RectTransform[] dunyaIcerik;
        [Header("Bölümler")]
        public BolumGrubu[] gruplar;
        public int[] grupIlk, grupAdet;
        public Color kilitRengi = new(0.74f, 0.68f, 0.62f);
        [Header("Dünyalar (Aşama 6, 2026-12-19)")]
        [Tooltip("Alttaki dünya sekmeleri")] public KeceDugme[] dunyaDugme;
        public GameObject[] dunyaKilit;
        [Tooltip("Dünyanın ilk seviyesi (0 tabanlı) ve seviye sayısı")] public int[] dunyaIlk, dunyaAdet;
        public TMP_Text uyari;
        int seciliDunya = -1; Tween uyariTw;

        public event Action<int> Secildi;
        Color[] asil; Tween kayma, ziplama;

        void Awake()
        {
            if (dunyaDugme != null)
                for (int w = 0; w < dunyaDugme.Length; w++) { int no = w; dunyaDugme[w].tiklandi.AddListener(() => DunyaTiklandi(no)); }
            if (uyari != null) uyari.transform.parent.gameObject.SetActive(false);
        }

        /// İçerik prefabını (bir kez) kaydırma alanına kurar, bağlantıları alır, düğümlere dokunuşu bağlar.
        bool IcerikHazirla()
        {
            if (dugmeler != null) return true;
            var kaynak = Resources.Load<GameObject>(HaritaIcerik.Yol);
            if (kaynak == null) { Debug.LogError("[Harita] içerik prefabı yok: Resources/" + HaritaIcerik.Yol); return false; }
            var go = Instantiate(kaynak, kaydirma.transform, false); go.name = kaynak.name; go.transform.SetAsFirstSibling();
            var k = go.GetComponent<HaritaIcerik>();
            dunyaIcerik = k.dunyaIcerik; numaralar = k.numaralar; yildizlar = k.yildizlar;
            grupYildiz = k.grupYildiz; grupBaslik = k.grupBaslik; grupAd = k.grupAd;
            isaret = k.isaret; onizleme = k.onizleme; onizlemeSimge = k.onizlemeSimge;
            icerik = dunyaIcerik[0]; kaydirma.content = icerik;
            dugmeler = k.dugmeler;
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
            return true;
        }

        int DunyaSayisi => dunyaIcerik != null ? dunyaIcerik.Length : 0;
        public bool IcerikYuklu => dugmeler != null;
        bool DunyaKilitli(int w) => dunyaAdet[w] == 0 || dunyaIlk[w] > acikSon;

        /// Seviye hangi dünyada (yoksa 0).
        int DunyaBul(int seviye)
        {
            for (int w = DunyaSayisi - 1; w >= 0; w--) if (dunyaAdet[w] > 0 && seviye >= dunyaIlk[w]) return w;
            return 0;
        }

        void DunyaTiklandi(int w)
        {
            if (DunyaKilitli(w))
            {
                Tween.PunchLocalRotation(dunyaDugme[w].transform, new Vector3(0, 0, 10), 0.4f, 8);
                Ses.Cal(Ses.Tur.Tik, 0.6f, 0.7f); Titresim.Cal(Titresim.Tur.Uyari);
                Uyar(dunyaAdet[w] == 0 ? Dil.T("harita.dunyaYakinda", "Bu dünya yakında geliyor!")
                                       : Dil.F("harita.dunyaKilit", "Önce Dünya {0} bitmeli!", w));
                return;
            }
            if (w == seciliDunya) return;
            Ses.Cal(Ses.Tur.Tik, 0.8f); Titresim.Cal(Titresim.Tur.Secim);
            DunyaSec(w, acikSon >= dunyaIlk[w] && acikSon < dunyaIlk[w] + dunyaAdet[w] ? acikSon : -1);
        }

        void Uyar(string metin)
        {
            if (uyari == null) return;
            var kutu = (RectTransform)uyari.transform.parent;
            uyari.text = metin; kutu.gameObject.SetActive(true);
            uyariTw.Stop(); kutu.localScale = Vector3.zero;
            uyariTw = Tween.Scale(kutu, Vector3.one, 0.25f, Ease.OutBack);
            Tween.Delay(this, 1.8f, h => { if (h.uyari != null) h.uyari.transform.parent.gameObject.SetActive(false); });
        }

        /// Dünyayı gösterir: içeriği açar, sekmeyi öne çıkarır; odak seviyesi verilirse ona kayar.
        void DunyaSec(int w, int odak)
        {
            if (DunyaSayisi == 0) return;
            seciliDunya = w;
            for (int i = 0; i < DunyaSayisi; i++)
            {
                if (dunyaIcerik[i] != null) dunyaIcerik[i].gameObject.SetActive(i == w);
                if (dunyaDugme == null || i >= dunyaDugme.Length) continue;
                bool kilit = DunyaKilitli(i);
                if (dunyaKilit != null && i < dunyaKilit.Length && dunyaKilit[i] != null) dunyaKilit[i].SetActive(kilit);
                var t = dunyaDugme[i].transform; Tween.StopAll(t);
                Tween.Scale(t, i == w ? Vector3.one * 1.04f : Vector3.one * 0.95f, 0.2f, Ease.OutQuad); // şeridin içinde kalır (2026-12-19)
                var cg = dunyaDugme[i].GetComponent<CanvasGroup>(); if (cg != null) cg.alpha = i == w ? 1f : kilit ? 0.78f : 0.9f; // kilitli sekme de okunur
            }
            icerik = dunyaIcerik[w]; kaydirma.content = icerik;
            KaydirAktife(odak);
        }

        int acikSon; Color[] numaraRenk;

        void Tiklandi(int no)
        {
            if (no > acikSon) { Tween.PunchLocalRotation(dugmeler[no].transform, new Vector3(0, 0, 14), 0.4f, 8); Ses.Cal(Ses.Tur.Tik, 0.6f, 0.7f); Titresim.Cal(Titresim.Tur.Uyari); return; }
            Secildi?.Invoke(no);
        }

        /// acik: oynanabilen en son seviye (0 tabanlı); yildizAl(i): seviye i'nin en iyi yıldızı.
        public void Goster(int acik, Func<int, int> yildizAl, Func<int, Sprite> simgeAl = null)
        {
            if (!IcerikHazirla()) return;
            acikSon = acik;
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
                    im.color = s < y ? Color.white : OyunAkisi.YildizBos;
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

            // ok aktif seviyenin yanında (ekran ortasına bakan tarafta), seviyeyi gösterip yana zıplar
            // (2026-12-15: üstteyken önceki seviyenin yıldızlarına biniyordu; karşı yandaki süse de değmez)
            if (isaret != null && acik >= 0 && acik < dugmeler.Length)
            {
                var d = (RectTransform)dugmeler[acik].transform;
                isaret.SetParent(d.parent, false); isaret.SetAsLastSibling();
                float yon = d.anchoredPosition.x > 0f ? -1f : 1f; // ok bu yanda durur
                float x = d.anchoredPosition.x + yon * (d.sizeDelta.x * 0.5f + 62f);
                isaret.anchoredPosition = new Vector2(x, d.anchoredPosition.y);
                isaret.localEulerAngles = new Vector3(0, 0, yon < 0f ? 90f : -90f); // aşağı ok → seviyeye dönük
                ziplama.Stop();
                ziplama = Tween.UIAnchoredPositionX(isaret, x, x + yon * 24f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo);
            }
            Onizle(acik + 1, simgeAl);
            if (DunyaSayisi > 0) DunyaSec(DunyaBul(acik), acik); else KaydirAktife(acik);
        }

        /// Sıradaki kilitli seviyenin yanında küçük önizleme balonu (seviyenin görev simgesi + kilit); hafifçe sallanır.
        void Onizle(int no, Func<int, Sprite> simgeAl)
        {
            if (onizleme == null) return;
            onizlemeTw.Stop();
            var s = simgeAl != null && no >= 0 && no < dugmeler.Length ? simgeAl(no) : null;
            bool goster = s != null;
            onizleme.gameObject.SetActive(goster);
            if (!goster) return;
            if (onizlemeSimge != null) onizlemeSimge.sprite = s;
            var d = (RectTransform)dugmeler[no].transform;
            onizleme.SetParent(d.parent, false); onizleme.SetAsLastSibling();
            float yon = d.anchoredPosition.x > 0f ? -1f : 1f;
            onizleme.anchoredPosition = d.anchoredPosition + new Vector2(yon * (d.sizeDelta.x * 0.5f + 95f), 20f);
            onizleme.localEulerAngles = Vector3.zero;
            onizlemeTw = Tween.LocalEulerAngles(onizleme, new Vector3(0, 0, -6f), new Vector3(0, 0, 6f), 1.1f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }
        Tween onizlemeTw;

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

        void OnDisable() { kayma.Stop(); ziplama.Stop(); onizlemeTw.Stop(); kaydirRutin = null; }
    }
}
