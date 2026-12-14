using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Kamera kaydını geri sarma (Dünya 1 yeni plan, mekanik 6; Seviye 18 ve 40): ekranın sol üstünde "● KAYIT · GERİ SAR -4 sn" keçe
    /// şeridi parlar. Dokununca oyun durur, görüntü sepya ve taramalı olur, 4 saniyelik geçmiş oynar: kedi kayıp eşyanın durduğu
    /// yere gelir, pati atar, eşya yay çizerek saklandığı yere (çizme, minder arkası) düşer, kedi kadrajdan çıkar. Sonra canlı
    /// görüntü döner: kedi ve eşya yerine konur, saklandığı yerin kilidi çözülür (Kilit.Coz → içindekiler fırlar) ve
    /// "Dokunuldu kayit izlendi" yayınlanır. Bir kez oynar; zamanla işlemez (Update yok).
    /// </summary>
    public class KayitGeriSar : MonoBehaviour, IDokunulur
    {
        public string kediKimlik = "kedi", esyaKimlik = "anahtar", sakliKimlik = "cizme";
        [Tooltip("Eşyanın 4 sn önce durduğu yer (dünya)")]
        public Vector3 esyaEskiYer;
        [Tooltip("Kedinin geçmişte geldiği ve çıktığı yerler (dünya)")]
        public Vector3 kediGeldi, kediGitti;
        RectTransform serit, ekran; bool izlendi, oynuyor; Tween nabiz;

        void Start()
        {
            serit = Mekanik.Kece("GeriSar", Mekanik.Katman, new Vector2(420, 96), new Color(0.20f, 0.16f, 0.14f, 0.82f), 48);
            serit.anchorMin = serit.anchorMax = new Vector2(0f, 1f); serit.pivot = new Vector2(0f, 1f);
            serit.anchoredPosition = new Vector2(40, -330);
            var k = serit.GetComponent<Kece>(); if (k.Govde != null) k.Govde.raycastTarget = true;
            var nokta = Mekanik.Kece("Nokta", serit, new Vector2(28, 28), new Color(0.95f, 0.30f, 0.25f), 14, false, false);
            nokta.anchoredPosition = new Vector2(-160, 0);
            Mekanik.Yazi("Yazi", serit, new Vector2(330, 70), new Vector2(26, 0), 36, Color.white, Dil.T("kayit.gerisar", "GERİ SAR −4 sn"));
            serit.gameObject.AddComponent<Button>().onClick.AddListener(Oynat);
            nabiz = Tween.Scale(serit, Vector3.one * 1.07f, 0.55f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
        }

        void OnDestroy()
        {
            nabiz.Stop();
            if (serit != null) Destroy(serit.gameObject);
            if (ekran != null) Destroy(ekran.gameObject);
            if (oynuyor) { Time.timeScale = 1f; Dokunma.Kilitli = false; }
        }

        public void Dokun() => Oynat();

        public void Oynat()
        {
            if (oynuyor || KecePopUp.Acik) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return;
            var kedi = Etkilesimli.Bul(kediKimlik); var esya = Etkilesimli.Bul(esyaKimlik); var sakli = Etkilesimli.Bul(sakliKimlik);
            if (sakli == null) return;
            oynuyor = true;
            float onceZaman = Time.timeScale; bool onceKilit = Dokunma.Kilitli;
            Time.timeScale = 0f; Dokunma.Kilitli = true;
            Ses.Cal(Ses.Tur.Sur, 0.9f, 0.5f);
            // sepya + tarama perdesi
            ekran = Mekanik.Duz("KayitPerde", Mekanik.Katman, Vector2.zero, new Color(0.55f, 0.42f, 0.25f, 0.28f));
            ekran.anchorMin = Vector2.zero; ekran.anchorMax = Vector2.one; ekran.offsetMin = ekran.offsetMax = Vector2.zero;
            ekran.SetSiblingIndex(0);
            for (int i = 0; i < 24; i++)
            {
                var c = Mekanik.Duz("Tarama", ekran, new Vector2(0, 3), new Color(0, 0, 0, 0.12f));
                c.anchorMin = new Vector2(0, i / 24f); c.anchorMax = new Vector2(1, i / 24f); c.sizeDelta = new Vector2(0, 3);
            }
            var rozet = Mekanik.Kece("Rozet", ekran, new Vector2(520, 100), new Color(0.2f, 0.16f, 0.14f, 0.85f), 50);
            rozet.anchorMin = rozet.anchorMax = new Vector2(0.5f, 1f); rozet.anchoredPosition = new Vector2(0, -470);
            var saat = Mekanik.Yazi("Saat", rozet, new Vector2(480, 80), Vector2.zero, 40, Color.white, Dil.T("kayit.oynuyor", "KAYIT · 4 sn önce"));

            Transform kt = kedi != null ? kedi.transform : null; var kediYer = kt != null ? kt.position : Vector3.zero; var kediDon = kt != null ? kt.rotation : Quaternion.identity;
            var hv = kedi != null ? kedi.GetComponent<Hayvan>() : null; bool hvAcik = hv != null && hv.enabled; if (hv != null) hv.enabled = false;
            Transform et = esya != null ? esya.transform : null; bool etAcik = et != null && et.gameObject.activeSelf;
            Vector3 etYer = et != null ? et.position : Vector3.zero;
            if (et != null) { et.gameObject.SetActive(true); et.position = esyaEskiYer; }
            var sakliYer = sakli.transform.position + Vector3.up * 0.15f;
            var s = Sequence.Create(useUnscaledTime: true);
            if (kt != null)
            {
                kt.position = kediGeldi; kt.rotation = Quaternion.LookRotation(Duz(esyaEskiYer - kediGeldi));
                s.Chain(Tween.Position(kt, Vector3.MoveTowards(kediGeldi, new Vector3(esyaEskiYer.x, kediGeldi.y, esyaEskiYer.z), Vector3.Distance(kediGeldi, esyaEskiYer) - 0.35f), 1.3f, useUnscaledTime: true));
                s.Chain(Tween.PunchLocalRotation(kt, new Vector3(-15f, 0, 0), 0.35f, 6, useUnscaledTime: true));
            }
            if (et != null)
            {
                s.ChainCallback(() => Ses.Cal(Ses.Tur.Zipla, 0.7f, 1.4f));
                s.Chain(Tween.Position(et, (esyaEskiYer + sakliYer) * 0.5f + Vector3.up * 0.45f, 0.4f, Ease.OutQuad, useUnscaledTime: true));
                s.Chain(Tween.Position(et, sakliYer, 0.4f, Ease.InQuad, useUnscaledTime: true));
                s.ChainCallback(() => { Ses.Cal(Ses.Tur.CarpmaPlastik, 0.8f, 1.3f); et.gameObject.SetActive(false); });
            }
            if (kt != null)
            {
                s.ChainCallback(() => kt.rotation = Quaternion.LookRotation(Duz(kediGitti - kt.position)));
                s.Chain(Tween.Position(kt, kediGitti, 1.1f, useUnscaledTime: true));
            }
            s.ChainDelay(0.4f);
            s.ChainCallback(() =>
            {
                if (kt != null) { kt.position = kediYer; kt.rotation = kediDon; }
                if (hv != null) hv.enabled = hvAcik;
                if (et != null) { et.position = etYer; et.gameObject.SetActive(etAcik); }
                if (ekran != null) Destroy(ekran.gameObject);
                if (serit != null) { nabiz.Stop(); Destroy(serit.gameObject); }
                Time.timeScale = onceZaman > 0f ? onceZaman : 1f; Dokunma.Kilitli = onceKilit;
                oynuyor = false; izlendi = true;
                Ses.Cal(Ses.Tur.Isilti, 0.9f);
                var kilit = sakli.GetComponent<Kilit>(); if (kilit != null) kilit.Coz();
                Tween.PunchScale(sakli.transform, sakli.transform.localScale * 0.15f, 0.4f, 6);
                Parcacik.Sac(sakliYer, new Color(1f, 0.86f, 0.45f), 8, 0.4f);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, "kayit", "izlendi");
            });
            _ = saat; _ = izlendi;
        }

        static Vector3 Duz(Vector3 v) { v.y = 0; return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward; }
    }
}
