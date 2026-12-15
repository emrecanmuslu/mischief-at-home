using System.Collections;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Kamera kaydı (Seviye 18 ve 40; yeniden tasarım 2026-12-15, kullanıcı kararı "açılış kaydı + gerçek seçim"):
    /// bölüm başlayınca 4 saniyelik geçmiş KENDİLİĞİNDEN bant gibi oynar: üstte "● KAYIT · 4 sn önce", altta işaretli bant ve
    /// ilerleyen okuma çizgisi, sağda "Atla". Kedi animasyonla yürüyüp gelir, pati atar, anahtar yay çizerek saklandığı yere
    /// (çizme) düşer, kedi kadrajdan çıkar. Sonra "CANLI" yanar ve oyun başlar. Odada başka saklanma yerleri de vardır
    /// (sahteYerler: ayakkabı kutusu, sırt çantası); boş çıkan yer yalnız zaman kaybettirir. Kayıt sol alttaki "▶ KAYIT"
    /// düğmesiyle yeniden izlenebilir. Arayüz yalnız bölüm etkinken kurulur (ana ekrandaki canlı pencerede görünmez). Update yok.
    /// </summary>
    public class KayitGeriSar : MonoBehaviour, IDokunulur
    {
        public string kediKimlik = "kedi", esyaKimlik = "anahtar", sakliKimlik = "cizme";
        [Tooltip("Boş saklanma yerleri (DokunEsya kimlikleri): açılınca içleri boş çıkar")]
        public string[] sahteYerler = new string[0];
        [Tooltip("Eşyanın 4 sn önce durduğu yer (dünya)")]
        public Vector3 esyaEskiYer;
        [Tooltip("Kedinin geçmişte geldiği ve çıktığı yerler (dünya)")]
        public Vector3 kediGeldi, kediGitti;
        const float Sure = 4f;
        RectTransform dugme, ekran; bool oynuyor, ilkKez = true; Sequence akis; Coroutine bekle;
        RectTransform okuma; TMPro.TMP_Text sayac; float bantGen;
        readonly System.Collections.Generic.List<Renderer> gizli = new(); GameObject gizliBalon; System.Action geriYukle;

        void Start()
        {
            foreach (var id in sahteYerler)
                if (Etkilesimli.Bul(id) is DokunEsya d) { d.icindekiler = new string[0]; d.degisti.AddListener(a => { if (a) Bos(d.transform); }); }
            bekle = StartCoroutine(Basinca());
        }

        /// Bölüm gerçekten başlayınca (görev kartı kapandı, zaman akıyor) kayıt kendiliğinden oynar.
        IEnumerator Basinca()
        {
            var w = new WaitForSecondsRealtime(0.2f);
            while (BolumYoneticisi.Etkin == null || !BolumYoneticisi.Etkin.Aktif || Time.timeScale <= 0f || KecePopUp.Acik) yield return w;
            yield return new WaitForSecondsRealtime(0.9f);
            if (BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.Aktif) Oynat();
            bekle = null;
        }

        void OnDestroy()
        {
            if (bekle != null) StopCoroutine(bekle);
            if (akis.isAlive) akis.Stop();
            if (dugme != null) Destroy(dugme.gameObject);
            if (ekran != null) Destroy(ekran.gameObject);
            if (oynuyor) { Time.timeScale = 1f; Dokunma.Kilitli = false; geriYukle?.Invoke(); Goster(); }
        }

        /// Kayıt için gizlenen çocuk ve balon geri gelir (kayıt yarıda kesilse de: bölüm kapanırken).
        void Goster()
        {
            foreach (var r in gizli) if (r != null) r.enabled = true;
            gizli.Clear();
            if (gizliBalon != null) gizliBalon.SetActive(true);
            gizliBalon = null;
        }

        public void Dokun() => Oynat();

        /// Boş çıkan saklanma yeri: toz, boş tık, "yok" titreşimi (zaman kaybı; ceza yok).
        void Bos(Transform t)
        {
            Ses.Cal3B(Ses.Tur.Ret, t.position, 0.6f, 1f, 8f);
            Parcacik.Tutam(t.position + Vector3.up * 0.25f, new Color(0.85f, 0.80f, 0.72f), 5, 0.3f, 0.15f, 0.05f, 0.8f);
            Titresim.Cal(Titresim.Tur.Uyari);
            if (dugme != null) Tween.PunchScale(dugme, Vector3.one * 0.2f, 0.4f, 6, useUnscaledTime: true); // "kayda bir daha bak"
        }

        // ------------------------------------------------------------------ tekrar düğmesi (sol alt)
        void DugmeKur()
        {
            if (dugme != null) { dugme.gameObject.SetActive(true); return; }
            dugme = Mekanik.Kece("KayitDugmesi", Mekanik.Katman, new Vector2(300, 84), new Color(0.20f, 0.16f, 0.14f, 0.85f), 42);
            dugme.anchorMin = dugme.anchorMax = new Vector2(0f, 0f); dugme.pivot = new Vector2(0f, 0f);
            dugme.anchoredPosition = new Vector2(36, 260); // sol alt, ipucu düğmesinin karşısı
            var k = dugme.GetComponent<Kece>(); if (k.Govde != null) k.Govde.raycastTarget = true;
            var nokta = Mekanik.Kece("Nokta", dugme, new Vector2(24, 24), new Color(0.95f, 0.30f, 0.25f), 12, false, false);
            nokta.anchoredPosition = new Vector2(-112, 0);
            var y = Mekanik.Yazi("Yazi", dugme, new Vector2(210, 64), new Vector2(20, 0), 34, Color.white, Dil.T("kayit.tekrar2", "KAYDI İZLE"));
            y.enableAutoSizing = true; y.fontSizeMin = 20; y.fontSizeMax = 34;
            dugme.gameObject.AddComponent<Button>().onClick.AddListener(Oynat);
            dugme.localScale = Vector3.zero; Tween.Scale(dugme, Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
        }

        // ------------------------------------------------------------------ oynatma
        public void Oynat()
        {
            if (oynuyor || KecePopUp.Acik) return;
            if (BolumYoneticisi.Etkin == null || !BolumYoneticisi.Etkin.Aktif) return;
            var kedi = Etkilesimli.Bul(kediKimlik); var esya = Etkilesimli.Bul(esyaKimlik); var sakli = Etkilesimli.Bul(sakliKimlik);
            if (sakli == null) return;
            oynuyor = true;
            float onceZaman = Time.timeScale; bool onceKilit = Dokunma.Kilitli;
            Time.timeScale = 0f; Dokunma.Kilitli = true;
            Ses.Cal(Ses.Tur.Sur, 0.9f, 0.5f); // bant sarma hışırtısı
            ArayuzKur();
            // geçmişte çocuk orada değildi: kayıt boyunca çocuk ve düşünce balonu görünmez (kaydı örtmesin)
            var cocuk = FindFirstObjectByType<Cocuk>();
            gizli.Clear();
            if (cocuk != null) foreach (var r in cocuk.GetComponentsInChildren<Renderer>()) if (r.enabled) { r.enabled = false; gizli.Add(r); }
            var balon = FindFirstObjectByType<KamerayaBak>();
            gizliBalon = balon != null && balon.gameObject.activeSelf ? balon.gameObject : null;
            if (gizliBalon != null) gizliBalon.SetActive(false);

            // kedi: animasyonlu (yürü, pati, yürü); zaman durmuşken de oynasın
            Transform kt = kedi != null ? kedi.transform : null; var kediYer = kt != null ? kt.position : Vector3.zero; var kediDon = kt != null ? kt.rotation : Quaternion.identity;
            var hv = kedi != null ? kedi.GetComponent<Hayvan>() : null; bool hvAcik = hv != null && hv.enabled; if (hv != null) hv.enabled = false;
            var an = hv != null && hv.animator != null ? hv.animator : kt != null ? kt.GetComponentInChildren<Animator>() : null;
            var anKip = an != null ? an.updateMode : AnimatorUpdateMode.Normal; float anHiz = an != null ? an.speed : 1f;
            if (an != null) { an.updateMode = AnimatorUpdateMode.UnscaledTime; an.speed = 1f; }
            void Anim(string d) { if (an != null && an.isActiveAndEnabled) an.CrossFadeInFixedTime(d, 0.15f, 0); }

            Transform et = esya != null ? esya.transform : null; bool etAcik = et != null && et.gameObject.activeSelf;
            Vector3 etYer = et != null ? et.position : Vector3.zero;
            if (et != null) { et.gameObject.SetActive(true); et.position = esyaEskiYer; }
            var sakliYer = sakli.transform.position + Vector3.up * 0.15f;
            geriYukle = () =>
            {
                if (kt != null) { kt.position = kediYer; kt.rotation = kediDon; }
                if (an != null) { an.updateMode = anKip; an.speed = anHiz; }
                if (hv != null) hv.enabled = hvAcik;
                if (et != null) { et.position = etYer; et.gameObject.SetActive(etAcik); }
            };
            var s = Sequence.Create(useUnscaledTime: true);
            if (kt != null)
            {
                var varis = Vector3.MoveTowards(kediGeldi, new Vector3(esyaEskiYer.x, kediGeldi.y, esyaEskiYer.z), Vector3.Distance(kediGeldi, esyaEskiYer) - 0.35f);
                kt.position = kediGeldi; kt.rotation = Quaternion.LookRotation(Duz(esyaEskiYer - kediGeldi));
                s.ChainCallback(() => Anim("Yuru"));
                s.Chain(Tween.Position(kt, varis, 1.3f, useUnscaledTime: true));
                s.ChainCallback(() => { Anim("Pati"); Ses.Cal3B(Ses.Tur.Kedi, kt.position, 0.6f); });
                s.ChainDelay(0.35f);
            }
            if (et != null)
            {
                s.ChainCallback(() => Ses.Cal3B(Ses.Tur.Zipla, esyaEskiYer, 0.7f, 1.4f));
                s.Chain(Tween.Position(et, (esyaEskiYer + sakliYer) * 0.5f + Vector3.up * 0.45f, 0.4f, Ease.OutQuad, useUnscaledTime: true));
                s.Chain(Tween.Position(et, sakliYer, 0.4f, Ease.InQuad, useUnscaledTime: true));
                s.ChainCallback(() => { Ses.Cal3B(Ses.Tur.CarpmaPlastik, sakliYer, 0.8f, 1.3f); et.gameObject.SetActive(false); Tween.PunchScale(sakli.transform, sakli.transform.localScale * 0.12f, 0.3f, 6, useUnscaledTime: true); });
            }
            if (kt != null)
            {
                s.ChainCallback(() => { kt.rotation = Quaternion.LookRotation(Duz(kediGitti - kt.position)); Anim("Yuru"); });
                s.Chain(Tween.Position(kt, kediGitti, 1.1f, useUnscaledTime: true));
            }
            s.ChainDelay(0.3f);
            // bant: okuma çizgisi kayıt boyunca soldan sağa ilerler, sayaç −4'ten 0'a iner
            Tween.Custom(this, 0f, 1f, s.durationTotal, (g, x) => g.Bant(x), useUnscaledTime: true);
            s.ChainCallback(() =>
            {
                // canlı görüntüye dönüş: her şey yerine
                geriYukle(); geriYukle = null; Anim("Bosta");
                Goster();
                Canli(onceZaman, onceKilit);
            });
            akis = s;
        }

        /// Atla: kayıt sonuna sarar (kedi ve eşya yerine döner).
        void Atla()
        {
            if (!oynuyor || !akis.isAlive) return;
            Ses.Cal(Ses.Tur.Bas);
            akis.Complete();
        }

        void Canli(float onceZaman, bool onceKilit)
        {
            Time.timeScale = onceZaman > 0f ? onceZaman : 1f; Dokunma.Kilitli = onceKilit;
            oynuyor = false;
            Tween.StopAll(this);
            var e = ekran; ekran = null; okuma = null; sayac = null;
            if (e != null)
            {
                // "● CANLI" yanar, perde yumuşakça kalkar
                var rozet = e.Find("Rozet");
                if (rozet != null)
                {
                    var y = rozet.GetComponentInChildren<TMPro.TMP_Text>(); if (y != null) y.text = Dil.T("kayit.canli", "CANLI");
                    var n = rozet.Find("Nokta");
                    if (n != null && n.TryGetComponent<Kece>(out var nk)) { Tween.StopAll(nk.Govde); if (nk.Govde != null) nk.Govde.color = new Color(0.45f, 0.80f, 0.40f); }
                }
                var b = e.Find("Bant"); if (b != null) b.gameObject.SetActive(false);
                var cg = e.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false;
                Tween.Alpha(cg, 0f, 0.5f, startDelay: 0.6f, useUnscaledTime: true).OnComplete(e, x => { if (x != null) Destroy(x.gameObject); });
            }
            Ses.Cal(Ses.Tur.Tik, 0.8f);
            if (ilkKez) { ilkKez = false; Olaylar.Yayinla(OlayTuru.Dokunuldu, "kayit", "izlendi"); }
            DugmeKur();
        }

        // ------------------------------------------------------------------ bant arayüzü
        void ArayuzKur()
        {
            if (dugme != null) dugme.gameObject.SetActive(false);
            ekran = Mekanik.Duz("KayitPerde", Mekanik.Katman, Vector2.zero, new Color(0.55f, 0.42f, 0.25f, 0.28f));
            ekran.anchorMin = Vector2.zero; ekran.anchorMax = Vector2.one; ekran.offsetMin = ekran.offsetMax = Vector2.zero;
            ekran.SetSiblingIndex(0);
            for (int i = 0; i < 24; i++)
            {
                var c = Mekanik.Duz("Tarama", ekran, new Vector2(0, 3), new Color(0, 0, 0, 0.12f));
                c.anchorMin = new Vector2(0, i / 24f); c.anchorMax = new Vector2(1, i / 24f); c.sizeDelta = new Vector2(0, 3);
            }
            // üst rozet: ● KAYIT · 4 sn önce (nokta yanıp söner)
            var rozet = Mekanik.Kece("Rozet", ekran, new Vector2(560, 100), new Color(0.2f, 0.16f, 0.14f, 0.88f), 50);
            rozet.anchorMin = rozet.anchorMax = new Vector2(0.5f, 1f); rozet.anchoredPosition = new Vector2(0, -470); // görev kartının altında
            var nokta = Mekanik.Kece("Nokta", rozet, new Vector2(28, 28), new Color(0.95f, 0.30f, 0.25f), 14, false, false);
            nokta.anchoredPosition = new Vector2(-220, 0);
            var ng = nokta.GetComponent<Kece>().Govde;
            if (ng != null) Tween.Alpha(ng, 0.15f, 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            var ry = Mekanik.Yazi("Yazi", rozet, new Vector2(440, 80), new Vector2(22, 0), 40, Color.white, Dil.T("kayit.oynuyor", "KAYIT · 4 sn önce"));
            ry.enableAutoSizing = true; ry.fontSizeMin = 22; ry.fontSizeMax = 40;
            rozet.localScale = Vector3.one * 0.6f; Tween.Scale(rozet, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);

            // alt bant: işaretli şerit, ilerleyen okuma çizgisi, sayaç ve Atla
            var bant = Mekanik.Kece("Bant", ekran, new Vector2(960, 150), new Color(0.2f, 0.16f, 0.14f, 0.88f), 40);
            bant.anchorMin = bant.anchorMax = new Vector2(0.5f, 0f); bant.anchoredPosition = new Vector2(0, 420); // ipucu düğmesinin üstünde
            var serit = Mekanik.Duz("Serit", bant, new Vector2(600, 10), new Color(1f, 1f, 1f, 0.35f));
            serit.anchoredPosition = new Vector2(-120, -14); bantGen = 600f;
            for (int i = 0; i <= 8; i++)
            {
                bool buyuk = i % 2 == 0;
                var t = Mekanik.Duz("Isaret", serit, new Vector2(4, buyuk ? 34 : 20), new Color(1f, 1f, 1f, buyuk ? 0.75f : 0.45f));
                t.anchorMin = t.anchorMax = new Vector2(i / 8f, 0.5f); t.anchoredPosition = Vector2.zero;
            }
            okuma = Mekanik.Duz("Okuma", serit, new Vector2(8, 56), new Color(0.95f, 0.30f, 0.25f));
            okuma.anchorMin = okuma.anchorMax = new Vector2(0f, 0.5f); okuma.anchoredPosition = Vector2.zero;
            sayac = Mekanik.Yazi("Sayac", bant, new Vector2(600, 44), new Vector2(-120, 36), 30, new Color(1f, 1f, 1f, 0.85f), "");
            var atla = Mekanik.Kece("Atla", bant, new Vector2(200, 96), new Color(0.93f, 0.72f, 0.28f), 48, false, false);
            atla.anchoredPosition = new Vector2(360, 0);
            var ak = atla.GetComponent<Kece>(); if (ak.Govde != null) ak.Govde.raycastTarget = true;
            var ay = Mekanik.Yazi("Yazi", atla, new Vector2(176, 80), Vector2.zero, 36, Color.white, Dil.T("kayit.atla", "Atla"));
            ay.enableAutoSizing = true; ay.fontSizeMin = 20; ay.fontSizeMax = 36;
            atla.gameObject.AddComponent<Button>().onClick.AddListener(Atla);
            Bant(0f);
        }

        void Bant(float x)
        {
            if (okuma != null) okuma.anchoredPosition = new Vector2(bantGen * x, 0f);
            if (sayac != null) sayac.text = Dil.F("kayit.sayac", "{0} sn önce", Mathf.CeilToInt(Sure * (1f - x)));
        }

        static Vector3 Duz(Vector3 v) { v.y = 0; return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward; }
    }
}
