using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Bölüm geçişi mikro hikâyesi (kararlar 2026-12-16, madde 8): bir bölüm bitip yenisine geçerken 2–3 karelik yazısız keçe
    /// kartpostal. Kareler oyunun kendi odalarından çekilmiş görüntüler (Assets/_Oyun/Kartpostal/b{grup}_{n}.png, Addressables grubu "Kartpostal",
    /// adres "Kartpostal/b{grup}_{n}" — performans paketi 3, 2026-12-21: Resources'tan çıktı; yalnız gösterilirken yüklenir, kapanınca bırakılır). Her kare beyaz fotoğraf kenarlı keçe kart olarak hafif eğik düşer; dokununca yana uçar,
    /// sıradaki gelir. Altta kare noktaları. Her geçiş bir kez gösterilir (kayıt: kart.b{grup}).
    /// </summary>
    public class Kartpostal : MonoBehaviour
    {
        public static bool Acik { get; private set; }
        Action bitince; Texture2D[] kareler; int sira = -1; RectTransform kart; Kece[] noktalar; CanvasGroup grup; bool gecis;

        static string Anahtar(int grup) => "kart.b" + grup;
        public static string Adres(string dosya) => "Kartpostal/" + dosya;
        System.Collections.Generic.List<AsyncOperationHandle<Texture2D>> tutamaklar;

        /// Grubun kareleri varsa ve daha önce gösterilmediyse kartpostalı açar; yoksa hemen bitince'yi çağırır.
        public static void Goster(int grup, Action bitince)
        {
            if (Acik || grup <= 0 || PlayerPrefs.GetInt(Anahtar(grup), 0) == 1) { bitince?.Invoke(); return; }
            var liste = new System.Collections.Generic.List<Texture2D>();
            var tut = new System.Collections.Generic.List<AsyncOperationHandle<Texture2D>>();
            for (int i = 1; i <= 3; i++)
            {
                string adres = Adres("b" + grup + "_" + i);
                // olmayan adres hata yazmasın: önce konum aranır (katalogda, anında)
                var yer = Addressables.LoadResourceLocationsAsync(adres, typeof(Texture2D)); yer.WaitForCompletion();
                bool bulundu = yer.Status == AsyncOperationStatus.Succeeded && yer.Result != null && yer.Result.Count > 0;
                Addressables.Release(yer);
                if (!bulundu) continue;
                var h = Addressables.LoadAssetAsync<Texture2D>(adres); var t = h.WaitForCompletion();
                if (t != null) { liste.Add(t); tut.Add(h); } else Addressables.Release(h);
            }
            if (liste.Count == 0) { bitince?.Invoke(); return; }
            PlayerPrefs.SetInt(Anahtar(grup), 1); PlayerPrefs.Save();
            var g = new GameObject("Kartpostal", typeof(RectTransform)); g.transform.SetParent(Mekanik.Katman, false);
            var k = g.AddComponent<Kartpostal>(); k.bitince = bitince; k.kareler = liste.ToArray(); k.tutamaklar = tut; k.Kur();
        }

        void Kur()
        {
            Acik = true;
            var r = (RectTransform)transform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
            grup = gameObject.AddComponent<CanvasGroup>(); grup.alpha = 0f;
            var zemin = gameObject.AddComponent<Image>(); zemin.color = new Color(0.10f, 0.07f, 0.05f, 0.78f); // dokunuşları tutar
            gameObject.AddComponent<Button>().onClick.AddListener(Sonraki);
            noktalar = new Kece[kareler.Length];
            for (int i = 0; i < kareler.Length; i++)
            {
                var n = Mekanik.Kece("Nokta" + i, transform, new Vector2(34, 34), Mekanik.KeceKrem, 17, false, false);
                n.anchorMin = n.anchorMax = new Vector2(0.5f, 0.5f); n.anchoredPosition = new Vector2((i - (kareler.Length - 1) * 0.5f) * 58f, -560f);
                noktalar[i] = n.GetComponent<Kece>();
            }
            Tween.Alpha(grup, 1f, 0.3f, useUnscaledTime: true);
            Sonraki();
        }

        void Sonraki()
        {
            if (gecis) return;
            if (kart != null) // eski kart yana uçar
            {
                var eski = kart; float yan = (sira % 2 == 0 ? -1f : 1f) * 1400f;
                Tween.UIAnchoredPosition(eski, eski.anchoredPosition + new Vector2(yan, 120f), 0.35f, Ease.InBack, useUnscaledTime: true);
                Tween.LocalRotation(eski, new Vector3(0, 0, yan > 0 ? -25f : 25f), 0.35f, useUnscaledTime: true).OnComplete(eski, e => Destroy(e.gameObject));
                Ses.Cal(Ses.Tur.Tik, 0.45f, 0.8f);
            }
            sira++;
            if (sira >= kareler.Length) { Bitir(); return; }
            for (int i = 0; i < noktalar.Length; i++) if (noktalar[i] != null) noktalar[i].RenkAyarla(i == sira ? Mekanik.KeceSari : new Color(0.96f, 0.91f, 0.80f, 0.45f));
            // yeni kart: keçe zemin + beyaz fotoğraf kenarı + kare; hafif eğik düşer
            kart = Mekanik.Kece("Kart" + sira, transform, new Vector2(900, 740), Mekanik.KeceKrem, 36);
            kart.anchorMin = kart.anchorMax = new Vector2(0.5f, 0.5f);
            var kenar = Mekanik.Duz("Kenar", kart, new Vector2(820, 630), Color.white); kenar.anchoredPosition = new Vector2(0, 20);
            var res = new GameObject("Kare", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            res.transform.SetParent(kenar, false); res.texture = kareler[sira]; res.raycastTarget = false;
            var rr = res.rectTransform; rr.sizeDelta = new Vector2(780, 585); rr.anchoredPosition = Vector2.zero;
            float egim = (sira % 2 == 0 ? -1f : 1f) * UnityEngine.Random.Range(2f, 4.5f);
            kart.anchoredPosition = new Vector2(0, 40);
            gecis = true;
            Tween.LocalRotation(kart, new Vector3(0, 0, egim * 3f), new Vector3(0, 0, egim), 0.45f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(kart, new Vector3(1.25f, 1.25f, 1f), Vector3.one, 0.4f, Ease.OutCubic, useUnscaledTime: true)
                .OnComplete(this, s => { s.gecis = false; Titresim.Cal(Titresim.Tur.Hafif, 0.4f); });
            Ses.Cal(Ses.Tur.Zipla, 0.4f, 0.9f + sira * 0.08f);
        }

        void Bitir()
        {
            gecis = true;
            Tween.Alpha(grup, 0f, 0.3f, useUnscaledTime: true).OnComplete(this, s =>
            {
                Acik = false; var b = s.bitince; Destroy(s.gameObject);
                s.Birak();
                b?.Invoke();
            });
        }

        void Birak()
        {
            if (tutamaklar != null) foreach (var h in tutamaklar) if (h.IsValid()) Addressables.Release(h);
            tutamaklar = null; kareler = null;
        }

        void OnDestroy() { if (Acik && kart == null) Acik = false; Birak(); }
    }
}
