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

        Action sonra; int yil; bool degisti, bitti; TMP_Text yilYazi; RectTransform tamam, kart; CanvasGroup grup;
        float surukleY; int basili; float basiliSure, sonraki;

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

            var kutu = Mekanik.Kece("YilKutusu", kart, new Vector2(380, 170), Color.white, 40);
            kutu.anchoredPosition = new Vector2(0, 10);
            var kg = kutu.GetComponent<Kece>(); if (kg.Govde != null) kg.Govde.raycastTarget = true;
            kutu.gameObject.AddComponent<YasSurukle>().kapi = this;
            yilYazi = Mekanik.Yazi("Yil", kutu, new Vector2(340, 150), Vector2.zero, 96, Mekanik.KeceKahve, yil.ToString());

            Dugme("Eksi", new Vector2(-300, 10), "-", -1);
            Dugme("Arti", new Vector2(300, 10), "+", +1);

            tamam = Mekanik.Kece("Tamam", kart, new Vector2(420, 130), Mekanik.KeceYesil, 50);
            tamam.anchoredPosition = new Vector2(0, -250);
            var tg = tamam.GetComponent<Kece>(); if (tg.Govde != null) tg.Govde.raycastTarget = true;
            Mekanik.Yazi("Yazi", tamam, new Vector2(380, 110), Vector2.zero, 56, Color.white, Dil.T("yas.tamam", "TAMAM"));
            tamam.gameObject.AddComponent<Button>().onClick.AddListener(Onayla);
            TamamGoster();

            Tween.Alpha(grup, 1f, 0.25f, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(0.9f, 0.9f, 1f), Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
        }

        void Dugme(string ad, Vector2 yer, string isaret, int yon)
        {
            var d = Mekanik.Kece(ad, kart, new Vector2(150, 150), Mekanik.KeceSari, 75);
            d.anchoredPosition = yer;
            var dg = d.GetComponent<Kece>(); if (dg.Govde != null) dg.Govde.raycastTarget = true;
            Mekanik.Yazi("Isaret", d, new Vector2(120, 120), new Vector2(0, 6), 96, Mekanik.KeceKahve, isaret);
            var b = d.gameObject.AddComponent<YasBasili>(); b.kapi = this; b.yon = yon;
        }

        // basılı tutunca: ilk adım hemen, 0,35 sn sonra tekrarlar, giderek hızlanır
        internal void Bas(int yon) { basili = yon; basiliSure = 0f; Degistir(yon); sonraki = 0.35f; }
        internal void Birak(int yon) { if (basili == yon) basili = 0; }

        void Update()
        {
            if (basili == 0 || bitti) return;
            basiliSure += Time.unscaledDeltaTime;
            if (basiliSure >= sonraki) { Degistir(basili); sonraki = basiliSure + Mathf.Lerp(0.12f, 0.03f, Mathf.Clamp01((basiliSure - 0.35f) / 2f)); }
        }

        void Degistir(int adim)
        {
            int yeni = Mathf.Clamp(yil + adim, EnEski, DateTime.Now.Year);
            if (yeni == yil) return;
            yil = yeni; yilYazi.text = yil.ToString();
            Tween.StopAll(yilYazi.transform); yilYazi.transform.localScale = Vector3.one;
            Tween.PunchScale(yilYazi.transform, Vector3.one * 0.08f, 0.15f, 4, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.35f, 1f + (DateTime.Now.Year - yil) % 10 * 0.02f);
            if (!degisti) { degisti = true; TamamGoster(); }
        }

        void TamamGoster()
        {
            if (!tamam.TryGetComponent<CanvasGroup>(out var cg)) cg = tamam.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = degisti ? 1f : 0.45f; cg.interactable = cg.blocksRaycasts = degisti;
            if (degisti) Tween.PunchScale(tamam, Vector3.one * 0.08f, 0.3f, 6, useUnscaledTime: true);
        }

        internal void SurukleBasla() { surukleY = 0f; }

        internal void Surukle(float dy)
        {
            surukleY += dy;
            const float Adim = 38f; // ekranda ~38 px = 1 yıl (yukarı sürükle = daha eski yıl, çark gibi)
            while (surukleY >= Adim) { surukleY -= Adim; Degistir(-1); }
            while (surukleY <= -Adim) { surukleY += Adim; Degistir(+1); }
        }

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
    public class YasSurukle : MonoBehaviour, IBeginDragHandler, IDragHandler
    {
        internal YasKapisi kapi;
        public void OnBeginDrag(PointerEventData e) => kapi.SurukleBasla();
        public void OnDrag(PointerEventData e) => kapi.Surukle(e.delta.y / Mathf.Max(0.5f, Screen.height / 1920f));
    }
}
