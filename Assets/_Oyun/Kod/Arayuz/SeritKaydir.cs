using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Yatay parmak şeridi (2026-12-26, Evim oda kartları ve katalog sekmeleri; kullanıcı bildirimi: telefonda kaydırma çalışmıyordu,
    /// kartlar/sekmeler ekrandan taşıyordu). Unity ScrollRect'in kendisi: EventSystem'in gerçek dokunma akışıyla (Input System UI
    /// modülü, sürükleme eşiği) çalışır, ataletlidir, uçlarda esner; sürükleme başlayınca alttaki düğmenin tıklaması iptal olur,
    /// kısa dokunuş düğmeye gider. Duraklar verilirse (oda kartları) sayfa sayfa çalışır (kullanıcı düzeltmesi 2026-12-26): atalet
    /// yok, bir kaydırma tam bir kart geçer (hızlı/uzun kaydırmada da tek kart; parmak en çok komşu karta kadar sürükler), gelen
    /// kart ortaya yumuşakça oturur ve <see cref="Durdu"/> bildirilir; uçlarda esneyip geri döner. Sekme şeridinde (durak yok)
    /// serbest ve ataletli. Ek Update yok.
    /// </summary>
    public class SeritKaydir : ScrollRect
    {
        /// İçeriğin her durakta alacağı anchoredPosition.x (kart i görünümün ortasında). Boşsa serbest şerit (sekmeler).
        public float[] duraklar;
        /// Kullanıcı sürükleyip bırakınca şerit bu durağa oturdu.
        public System.Action<int> Durdu;
        public bool Surukleniyor { get; private set; }
        /// Görünüm boyutu değişince (ilk yerleşim, çözünürlük/yön değişimi) içerik yeniden dizilsin: kartlar/sekmeler görünüm
        /// enine göre yerleşir, tuval ölçeği oturmadan kurulsa da ekran içinde kalır.
        public System.Action Yerlesim;
        float sonEn = -1f;

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            if (viewport == null || Yerlesim == null) return;
            float w = viewport.rect.width; if (Mathf.Abs(w - sonEn) < 0.5f) return;
            sonEn = w; Yerlesim();
        }

        Tween otur; int basDurak; float basZaman;
        bool Sayfali => duraklar != null && duraklar.Length > 0;
        const float SayfaEsik = 70f, FiskeEsik = 25f, FiskeSure = 0.25f; // bu kadar sürükleme (tuval birimi) ya da kısa fiske bir kart geçirir

        public override void OnBeginDrag(PointerEventData e)
        {
            base.OnBeginDrag(e);
            if (e.button != PointerEventData.InputButton.Left) return;
            Surukleniyor = true; otur.Stop();
            if (Sayfali) { inertia = false; movementType = MovementType.Unrestricted; basDurak = EnYakin(content.anchoredPosition.x); basZaman = Time.unscaledTime; }
        }

        public override void OnDrag(PointerEventData e)
        {
            base.OnDrag(e);
            if (!Sayfali || !Surukleniyor || content == null) return;
            // parmak en çok komşu karta kadar götürür; ilk/son kartta lastik gibi az esner (bırakınca Git geri oturtur).
            // Sayfalı şeritte ScrollRect'in kendi esnemesi/ataleti kapalı (Unrestricted): şeridi yalnız parmak ve oturma tween'i oynatır.
            int son = duraklar.Length - 1;
            float sol = duraklar[Mathf.Min(basDurak + 1, son)], sag = duraklar[Mathf.Max(basDurak - 1, 0)];
            var p = content.anchoredPosition; float x = p.x;
            if (x > duraklar[0]) x = duraklar[0] + Lastik(x - duraklar[0]);
            else if (x < duraklar[son]) x = duraklar[son] - Lastik(duraklar[son] - x);
            x = Mathf.Clamp(x, basDurak == son ? duraklar[son] - 140f : sol, basDurak == 0 ? duraklar[0] + 140f : sag);
            if (x != p.x) { p.x = x; content.anchoredPosition = p; }
        }

        static float Lastik(float u) => 140f * (1f - 1f / (u / 400f + 1f)); // uçta esneme: en çok ~140 birim, giderek sertleşir

        public override void OnEndDrag(PointerEventData e)
        {
            base.OnEndDrag(e);
            if (e.button != PointerEventData.InputButton.Left) return;
            Surukleniyor = false;
            if (!Sayfali || content == null) return;
            float dx = content.anchoredPosition.x - duraklar[basDurak]; int i = basDurak;
            float esik = Time.unscaledTime - basZaman < FiskeSure ? FiskeEsik : SayfaEsik;
            if (dx < -esik) i = basDurak + 1; // içerik sola: sonraki kart
            else if (dx > esik) i = basDurak - 1;
            i = Mathf.Clamp(i, 0, duraklar.Length - 1);
            Git(i, false);
            Durdu?.Invoke(i);
        }

        /// İçerik x'ine en yakın durak.
        public int EnYakin(float x)
        {
            int en = 0; float d = float.MaxValue;
            for (int i = 0; i < duraklar.Length; i++) { float u = Mathf.Abs(duraklar[i] - x); if (u < d) { d = u; en = i; } }
            return en;
        }

        /// Durağa yumuşakça (hemen: anında) gider; sürükleme sürerken dokunmaz.
        public void Git(int i, bool hemen)
        {
            if (duraklar == null || duraklar.Length == 0 || content == null || Surukleniyor) return;
            i = Mathf.Clamp(i, 0, duraklar.Length - 1);
            Konum(duraklar[i], hemen);
        }

        /// İçeriği verilen x'e götürür (sekme şeridi: seçili sekme görünür alana).
        public void Konum(float x, bool hemen)
        {
            if (content == null || Surukleniyor) return;
            StopMovement(); otur.Stop();
            if (hemen || Mathf.Abs(content.anchoredPosition.x - x) < 0.5f) { var p = content.anchoredPosition; p.x = x; content.anchoredPosition = p; return; }
            otur = Tween.UIAnchoredPositionX(content, x, 0.32f, Ease.OutCubic, useUnscaledTime: true);
        }

        protected override void OnDisable() { otur.Stop(); Surukleniyor = false; base.OnDisable(); }

        /// Yatay şerit kurar: görünüm (RectMask2D + saydam dokunma yüzeyi) ve içerik (sol kenara yaslı). Dikey kaydırma kapalı.
        /// Sayfalı şeritte (duraklar) atalet sürüklemede kapanır.
        public static SeritKaydir Kur(RectTransform gorunum, RectTransform icerik)
        {
            var s = gorunum.gameObject.AddComponent<SeritKaydir>();
            s.viewport = gorunum; s.content = icerik; s.horizontal = true; s.vertical = false;
            s.movementType = MovementType.Elastic; s.elasticity = 0.12f; s.inertia = true; s.decelerationRate = 0.135f; s.scrollSensitivity = 30f;
            return s;
        }
    }
}
