using System;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Tarafsız yaş kapısı (2026-12-16, öneriler kararı: karma kitle). İlk açılışta, reklamlar başlamadan bir kez doğum yılı sorulur.
    /// Tarafsız: yıl önceden yetişkin bir değere ayarlı gelmez (bu yıldan başlar), yaş seçimine yönlendiren yazı yok.
    /// 13 yaş altı → reklamlar çocuğa uygun ve kişiselleştirilmemiş (Reklam.Kur), Firebase kişiselleştirilmiş reklam sinyali kapalı.
    /// Yaşın kendisi hiçbir yere gönderilmez; yalnız cihazda "çocuk mu" bayrağı ve yıl tutulur.
    /// Yıl: − / + düğmeleri (basılı tutunca hızlanır) ya da yıla dokunup yukarı/aşağı sürükleme.
    /// </summary>
    public class YasKapisi : MonoBehaviour
    {
        const string KYil = "yas.yil";
        const int SinirYas = 13, EnEski = 1920;

        /// Yaş soruldu mu?
        public static bool Soruldu => PlayerPrefs.HasKey(KYil);
        /// 13 yaş altı mı? (sorulmadıysa false: reklam zaten kapı cevaplanmadan başlamaz)
        public static bool Cocuk => Soruldu && DateTime.Now.Year - PlayerPrefs.GetInt(KYil) < SinirYas;

        /// Sorulmadıysa kapıyı açar, cevaplanınca 'sonra'; sorulduysa hemen 'sonra'.
        public static void Sor(Action sonra)
        {
            if (Soruldu) { sonra?.Invoke(); return; }
            var g = new GameObject("YasKapisi", typeof(RectTransform));
            g.transform.SetParent(Mekanik.Katman, false);
            var k = g.AddComponent<YasKapisi>(); k.sonra = sonra; k.Kur();
        }

        Action sonra; int yil; bool degisti, bitti; RectTransform tamam, kart; CanvasGroup grup;
        const int Satir = 7; const float SatirBoy = 74f;
        TMP_Text[] satirlar; float konum, hiz; bool tutuluyor;

        void Kur()
        {
            yil = DateTime.Now.Year;
            var r = (RectTransform)transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            grup = gameObject.AddComponent<CanvasGroup>(); grup.alpha = 0f;
            var zemin = gameObject.AddComponent<Image>(); zemin.color = new Color(0.10f, 0.07f, 0.05f, 0.82f); // dokunuşları tutar

            kart = Mekanik.Kece("Kart", transform, new Vector2(880, 760), Mekanik.KeceKrem, 56);
            Mekanik.Yazi("Baslik", kart, new Vector2(780, 110), new Vector2(0, 270), 64, Mekanik.KeceKahve, Dil.T("yas.baslik", "Doğum yılın?"));
            Mekanik.Yazi("Bilgi", kart, new Vector2(760, 110), new Vector2(0, 175), 34, Mekanik.KeceKahve * 0.85f,
                Dil.T("yas.bilgi", "Oyun deneyimini yaşına göre ayarlamak için soruyoruz. Bilgin cihazında kalır."));

            // yıl çarkı (2026-12-16, uzman notu: 2026'dan 1990'a −/+ ile inmek zahmetliydi): savrulunca ataletle akar, en yakın yıla oturur
            var kutu = Mekanik.Kece("YilKutusu", kart, new Vector2(420, 250), Color.white, 40);
            kutu.anchoredPosition = new Vector2(0, -25);
            var kg = kutu.GetComponent<Kece>(); if (kg.Govde != null) kg.Govde.raycastTarget = true;
            kutu.gameObject.AddComponent<YasSurukle>().kapi = this;
            var serit = new GameObject("Secili", typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
            serit.SetParent(kutu, false); serit.sizeDelta = new Vector2(380, 74);
            var si = serit.GetComponent<Image>(); si.color = new Color(Mekanik.KeceSari.r, Mekanik.KeceSari.g, Mekanik.KeceSari.b, 0.45f); si.raycastTarget = false;
            var maske = new GameObject("Maske", typeof(RectTransform), typeof(RectMask2D)).GetComponent<RectTransform>();
            maske.SetParent(kutu, false); maske.sizeDelta = new Vector2(400, 230);
            satirlar = new TMP_Text[Satir];
            for (int i = 0; i < Satir; i++) satirlar[i] = Mekanik.Yazi("Yil" + i, maske, new Vector2(360, SatirBoy), Vector2.zero, 62, Mekanik.KeceKahve, "");
            konum = yil; CarkYaz();

            tamam = Mekanik.Kece("Tamam", kart, new Vector2(420, 130), Mekanik.KeceYesil, 50);
            tamam.anchoredPosition = new Vector2(0, -250);
            var tg = tamam.GetComponent<Kece>(); if (tg.Govde != null) tg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", tamam, new Vector2(380, 110), Vector2.zero, 56, Color.white, Dil.T("yas.tamam", "TAMAM"));
            tamam.gameObject.AddComponent<Button>().onClick.AddListener(Onayla);
            TamamGoster();

            Tween.Alpha(grup, 1f, 0.25f, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(0.9f, 0.9f, 1f), Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
        }

        // − / + düğmeleri kalktı; YasBasili uyumluluk için boş kalır
        internal void Bas(int yon) { }
        internal void Birak(int yon) { }

        void Update()
        {
            if (bitti || tutuluyor || satirlar == null) return;
            if (Mathf.Abs(hiz) > 0.3f)
            {
                konum += hiz * Time.unscaledDeltaTime;
                hiz *= Mathf.Exp(-3.2f * Time.unscaledDeltaTime); // atalet söner
            }
            else
            {
                hiz = 0f;
                konum = Mathf.MoveTowards(konum, Mathf.Round(konum), Time.unscaledDeltaTime * 4f); // en yakın yıla oturur
            }
            Sinirla(); CarkYaz();
        }

        void Sinirla()
        {
            float enYeni = DateTime.Now.Year;
            if (konum < EnEski) { konum = EnEski; hiz = 0f; }
            if (konum > enYeni) { konum = enYeni; hiz = 0f; }
        }

        void CarkYaz()
        {
            int orta = Mathf.RoundToInt(konum);
            for (int i = 0; i < Satir; i++)
            {
                int y = orta + i - Satir / 2;
                var t = satirlar[i];
                bool var_ = y >= EnEski && y <= DateTime.Now.Year;
                t.text = var_ ? y.ToString() : "";
                float uzak = y - konum; // aşağıda yeni yıllar
                t.rectTransform.anchoredPosition = new Vector2(0f, -uzak * SatirBoy);
                float a = Mathf.Clamp01(1f - Mathf.Abs(uzak) / 2.6f);
                t.alpha = 0.25f + 0.75f * a * a;
                t.rectTransform.localScale = Vector3.one * Mathf.Lerp(0.7f, 1.12f, a);
            }
            if (orta != yil)
            {
                yil = orta;
                Ses.Cal(Ses.Tur.Tik, 0.3f, 1f + (DateTime.Now.Year - yil) % 10 * 0.02f);
                Titresim.Cal(Titresim.Tur.Secim, 0.4f);
                if (!degisti) { degisti = true; TamamGoster(); }
            }
        }

        void TamamGoster()
        {
            if (!tamam.TryGetComponent<CanvasGroup>(out var cg)) cg = tamam.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = degisti ? 1f : 0.45f; cg.interactable = cg.blocksRaycasts = degisti;
            if (degisti) Tween.PunchScale(tamam, Vector3.one * 0.08f, 0.3f, 6, useUnscaledTime: true);
        }

        internal void SurukleBasla() { tutuluyor = true; hiz = 0f; }

        /// dy: ekran (1080x1920 ölçeğinde) piksel; yukarı sürükle = içerik yukarı = yeni yıllar.
        internal void Surukle(float dy, float dt)
        {
            float d = dy / SatirBoy;
            konum += d; Sinirla(); CarkYaz();
            if (dt > 0f) hiz = Mathf.Lerp(hiz, d / dt, 0.5f);
        }

        internal void SurukleBitti() { tutuluyor = false; hiz = Mathf.Clamp(hiz, -90f, 90f); }

        void Onayla()
        {
            if (bitti || !degisti) return;
            bitti = true;
            PlayerPrefs.SetInt(KYil, yil); PlayerPrefs.Save();
            Analiz.YasKapisi(Cocuk);
            Ses.Cal(Ses.Tur.Bas, 0.6f); Titresim.Cal(Titresim.Tur.Secim);
            Tween.Scale(kart, Vector3.one * 0.92f, 0.2f, Ease.InBack, useUnscaledTime: true);
            Tween.Alpha(grup, 0f, 0.25f, useUnscaledTime: true).OnComplete(this, k =>
            {
                var s = k.sonra; k.sonra = null;
                Destroy(k.gameObject);
                s?.Invoke();
            });
        }
    }

    /// Yaş kapısındaki − / + düğmesi: basınca bir adım, basılı tutunca hızlanarak devam.
    public class YasBasili : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        internal YasKapisi kapi; internal int yon;
        public void OnPointerDown(PointerEventData e)
        {
            kapi.Bas(yon);
            Tween.StopAll(transform); transform.localScale = Vector3.one;
            Tween.Scale(transform, Vector3.one * 0.9f, 0.08f, useUnscaledTime: true);
            Titresim.Cal(Titresim.Tur.Secim);
        }
        public void OnPointerUp(PointerEventData e) { kapi.Birak(yon); Tween.Scale(transform, Vector3.one, 0.12f, Ease.OutBack, useUnscaledTime: true); }
        public void OnPointerExit(PointerEventData e) { kapi.Birak(yon); transform.localScale = Vector3.one; }
    }

    /// Yıl kutusunda yukarı/aşağı sürükleme (çark gibi).
    public class YasSurukle : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        internal YasKapisi kapi;
        public void OnPointerDown(PointerEventData e) => kapi.SurukleBasla();
        public void OnPointerUp(PointerEventData e) => kapi.SurukleBitti();
        public void OnBeginDrag(PointerEventData e) => kapi.SurukleBasla();
        public void OnDrag(PointerEventData e) => kapi.Surukle(e.delta.y / Mathf.Max(0.5f, Screen.height / 1920f), Time.unscaledDeltaTime);
        public void OnEndDrag(PointerEventData e) => kapi.SurukleBitti();
    }
}
