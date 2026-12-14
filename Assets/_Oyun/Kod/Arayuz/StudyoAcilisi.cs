using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Yaramaz
{
    /// <summary>
    /// MEKANSUZ stüdyo açılışı (kullanıcı isteği 2026-12-13, Muhtar'daki gibi): oyun açılınca siyah zeminde hazır logo videosu
    /// (Resources/Acilis/Mekansuz_Acilis.mp4, ~6 sn, sessiz) bir kez oynar; dokununca geçilir (0,3 sn kararır), bitince ana menü gelir.
    /// Video hemen oynatılmaz: hazırlanıp ekran akıcı çizilmeye başlayınca (açılış takılması videoyu yutmasın). Açılamazsa ~6 sn
    /// içinde kendiliğinden geçilir. Kendi tuvalini kurar, iş bitince kendini ve videoyu bellekten atar (Update yalnız açılışta).
    /// </summary>
    public class StudyoAcilisi : MonoBehaviour
    {
        VideoPlayer vp; RenderTexture rt; VideoClip klip; CanvasGroup grup; Action bitince;
        bool hazir, oynadi, bitiyor; int akiciKare; float bekleme, sure;

        /// Açılışı başlatır; video yoksa hemen bitince'yi çağırır.
        public static void Oynat(Action bitince)
        {
            var klip = Resources.Load<VideoClip>("Acilis/Mekansuz_Acilis");
            if (klip == null) { bitince?.Invoke(); return; }
            var go = new GameObject("StudyoAcilisi");
            var a = go.AddComponent<StudyoAcilisi>();
            a.klip = klip; a.bitince = bitince; a.Kur();
        }

        void Kur()
        {
            var tuval = gameObject.AddComponent<Canvas>(); tuval.renderMode = RenderMode.ScreenSpaceOverlay; tuval.sortingOrder = 1000;
            gameObject.AddComponent<GraphicRaycaster>();
            grup = gameObject.AddComponent<CanvasGroup>();
            var zemin = new GameObject("Zemin", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            zemin.transform.SetParent(transform, false); Doldur(zemin.rectTransform); zemin.color = Color.black; // dokunuşları da tutar (alttaki menüye geçmez)

            rt = new RenderTexture((int)klip.width, (int)klip.height, 0, RenderTextureFormat.ARGB32) { name = "Studyo_Acilis" }; rt.Create();
            var resim = new GameObject("Video", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            resim.transform.SetParent(transform, false); resim.texture = rt; resim.raycastTarget = false;
            var r = resim.rectTransform; r.anchorMin = new Vector2(0, 0.5f); r.anchorMax = new Vector2(1, 0.5f); r.pivot = new Vector2(0.5f, 0.5f);
            // dikey ekranda video enine sığar (logo ekranın ortasında, yanları kararan karede)
            var oran = resim.gameObject.AddComponent<AspectRatioFitter>();
            oran.aspectMode = AspectRatioFitter.AspectMode.WidthControlsHeight; oran.aspectRatio = klip.width / (float)klip.height;
            r.localScale = Vector3.one * 1.25f; // logo %25 büyük (kullanıcı isteği 2026-12-14); videonun zemini siyah, taşan kenar görünmez

            vp = gameObject.AddComponent<VideoPlayer>();
            vp.playOnAwake = false; vp.isLooping = false; vp.clip = klip; vp.renderMode = VideoRenderMode.RenderTexture; vp.targetTexture = rt;
            vp.audioOutputMode = VideoAudioOutputMode.None; vp.skipOnDrop = true;
            vp.prepareCompleted += v => hazir = true;
            vp.loopPointReached += v => Bitir(0.35f);
            vp.errorReceived += (v, m) => { Debug.LogWarning("[StudyoAcilisi] video oynatılamadı: " + m); Bitir(0.2f); };
            vp.Prepare();
        }

        static void Doldur(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }

        void Update()
        {
            if (bitiyor) return;
            if (!oynadi)
            {
                akiciKare = Time.unscaledDeltaTime < 0.05f ? akiciKare + 1 : 0; // art arda 12 akıcı kare = açılış yüklemesi bitti
                if (hazir && akiciKare >= 12) { oynadi = true; vp.Play(); return; }
                bekleme += Mathf.Min(Time.unscaledDeltaTime, 1f / 30f);
                if (bekleme > 6f) Bitir(0.2f);
                return;
            }
            // güvenlik: video ilerlemiyorsa (çözücü takıldı) ya da uzadıysa siyah ekranda kalınmaz
            sure += Time.unscaledDeltaTime;
            if ((sure > 3f && vp.frame <= 0) || sure > (float)klip.length + 2f) { Bitir(0.3f); return; }
            // dokununca / tıklayınca geçilir (video başlamadan basılan sayılmaz)
            var p = Pointer.current;
            if (p != null && p.press.wasPressedThisFrame) Bitir(0.3f);
        }

        void Bitir(float sure)
        {
            if (bitiyor) return;
            bitiyor = true;
            var b = bitince; bitince = null;
            b?.Invoke(); // ana menü kararmanın altında girişine başlar
            Tween.Alpha(grup, 0f, sure, useUnscaledTime: true).OnComplete(this, a => a.Birak());
        }

        void Birak()
        {
            if (vp != null) vp.Stop();
            if (rt != null) { rt.Release(); Destroy(rt); rt = null; }
            klip = null;
            Destroy(gameObject);
            Resources.UnloadUnusedAssets();
        }
    }
}
