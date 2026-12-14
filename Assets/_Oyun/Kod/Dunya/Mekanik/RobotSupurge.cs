using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Robot süpürgenin topladığı yığın (un, kurabiye kırıntısı). Çarpıştırıcısı yoktur; süpürge üstünden geçince küçülüp kaybolur.</summary>
    public class Kirinti : MonoBehaviour
    {
        public static readonly List<Kirinti> Hepsi = new();
        public bool Temiz { get; private set; }
        void OnEnable() => Hepsi.Add(this);
        void OnDisable() => Hepsi.Remove(this);
        public void Temizle()
        {
            if (Temiz) return; Temiz = true;
            Parcacik.Tutam(transform.position + Vector3.up * 0.05f, new Color(0.95f, 0.93f, 0.88f), 6, 0.3f, 0.12f, 0.05f, 0.6f);
            Tween.Scale(transform, Vector3.zero, 0.35f, Ease.InBack).OnComplete(this, k => k.gameObject.SetActive(false));
        }
    }

    /// <summary>
    /// Robot süpürge (Dünya 1 yeni plan, mekanik 2; Seviye 6 ve 15). Dokununca sürüş açılır: ekranın alt yarısına basılan yerde
    /// dinamik keçe joystick belirir (tek başparmak), süpürge kameraya göre yön alır, oda sınırında ve mobilyada durur.
    /// Üstünden geçtiği kırıntılar temizlenir; hepsi bitince "Dokunuldu kimlik temizledi". Kedinin ~45 cm yakınından geçerse
    /// kedi üstüne zıplar ("kaptanKedi", gizli çözüm); çocuğa hızla çarparsa "carpti" (kaza). Ekranın üst yarısı serbest kalır
    /// (oyuncu bu arada peçete verebilir). Update yalnız sürüşte iş yapar.
    /// </summary>
    public class RobotSupurge : Etkilesimli, IDokunulur, IGirisYakalayici
    {
        public float hiz = 1.15f, yaricap = 0.2f, temizlemeYaricap = 0.32f;
        [Tooltip("Üstüne binen kedinin kimliği (boş: yok)")]
        public string kediKimlik;
        [Tooltip("Dönen fırçalar ve durum ışığı (isteğe bağlı)")]
        public Transform firca; public Renderer isik;
        public bool suruluyor;
        Vector2 girdi, tabanEkran; Vector3 hizV; bool bitti, kediBindi, carpti;
        RectTransform taban, topuz, ipucu; Tween ipucuTw; Transform binen;
        Vector4 sinir = new(-2.5f, 2.5f, -2.5f, 2.5f);

        public void Dokun()
        {
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) return;
            if (suruluyor || bitti) { Tween.PunchScale(transform, Vector3.one * 0.05f, 0.25f, 6); return; }
            suruluyor = true;
            var v = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.Veri : null;
            if (v != null) sinir = v.odaSiniri;
            Dokunma.Yakalayici = this;
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.9f, 0.7f);
            Tween.PunchScale(transform, Vector3.one * 0.12f, 0.3f, 6);
            if (isik != null) isik.material.color = new Color(0.4f, 0.95f, 0.5f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "calisti");
            JoystickKur(); IpucuGoster(true);
        }

        // ------------------------------------------------------------------ joystick
        void JoystickKur()
        {
            if (taban != null) return;
            taban = Mekanik.Kece("JoystickTaban", Mekanik.Katman, new Vector2(270, 270), new Color(0.96f, 0.91f, 0.80f, 0.55f), 135);
            topuz = Mekanik.Kece("JoystickTopuz", taban, new Vector2(130, 130), new Color(0.86f, 0.44f, 0.31f, 0.95f), 65);
            taban.gameObject.SetActive(false);
            ipucu = Mekanik.Kece("JoystickIpucu", Mekanik.Katman, new Vector2(230, 230), new Color(0.96f, 0.91f, 0.80f, 0.45f), 115, true, false);
            ipucu.anchorMin = ipucu.anchorMax = new Vector2(0.5f, 0f); ipucu.anchoredPosition = new Vector2(0, 330);
            Mekanik.Yazi("Yazi", ipucu, new Vector2(420, 90), new Vector2(0, -170), 34, Color.white, Dil.T("supurge.ipucu", "Buraya bas ve sür!"));
        }

        void IpucuGoster(bool acik)
        {
            if (ipucu == null) return;
            ipucuTw.Stop(); ipucu.gameObject.SetActive(acik);
            if (acik) ipucuTw = Tween.Scale(ipucu, Vector3.one * 1.12f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        public bool Bas(Vector2 ekran)
        {
            if (!suruluyor || ekran.y > Screen.height * 0.55f) return false;
            tabanEkran = ekran; IpucuGoster(false);
            taban.gameObject.SetActive(true); taban.anchorMin = taban.anchorMax = new Vector2(0.5f, 0.5f);
            taban.anchoredPosition = Mekanik.Yerel(ekran); topuz.anchoredPosition = Vector2.zero;
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            return true;
        }

        public void Surukle(Vector2 ekran)
        {
            var d = Mekanik.Yerel(ekran) - Mekanik.Yerel(tabanEkran);
            d = Vector2.ClampMagnitude(d, 110f);
            topuz.anchoredPosition = d; girdi = d / 110f;
        }

        public void Birak(Vector2 ekran) { girdi = Vector2.zero; if (taban != null) taban.gameObject.SetActive(false); }

        // ------------------------------------------------------------------ sürüş
        void Update()
        {
            if (!suruluyor) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) { Durdur(); return; }
            var k = Mekanik.Kamera; if (k == null) return;
            Vector3 ileri = k.transform.forward; ileri.y = 0; ileri.Normalize();
            Vector3 sag = k.transform.right; sag.y = 0; sag.Normalize();
            Vector3 hedefV = (ileri * girdi.y + sag * girdi.x) * hiz;
            hizV = Vector3.MoveTowards(hizV, hedefV, Time.deltaTime * 4f);
            if (firca != null) firca.Rotate(0, (240f + hizV.magnitude * 400f) * Time.deltaTime, 0, Space.Self);
            if (hizV.sqrMagnitude < 0.0004f) return;
            var adim = hizV * Time.deltaTime;
            var o = transform.position + Vector3.up * 0.1f;
            if (Physics.SphereCast(o, yaricap * 0.8f, adim.normalized, out var h, adim.magnitude + 0.04f, ~0, QueryTriggerInteraction.Ignore)
                && !h.collider.transform.IsChildOf(transform) && h.collider.GetComponentInParent<Cocuk>() == null && h.normal.y < 0.5f)
                adim = Vector3.ProjectOnPlane(adim, new Vector3(h.normal.x, 0, h.normal.z).normalized) * 0.6f;
            var p = transform.position + adim;
            p.x = Mathf.Clamp(p.x, sinir.x + yaricap, sinir.y - yaricap); p.z = Mathf.Clamp(p.z, sinir.z + yaricap, sinir.w - yaricap);
            transform.position = p;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(hizV.normalized), Time.deltaTime * 8f);
            Temizle(); Kedi(); Cocuga();
        }

        void Temizle()
        {
            bool kalan = false;
            foreach (var c in Kirinti.Hepsi)
            {
                if (c.Temiz) continue;
                var d = c.transform.position - transform.position; d.y = 0;
                if (d.magnitude < temizlemeYaricap) { c.Temizle(); Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.8f, 1.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.7f); }
                else kalan = true;
            }
            if (!kalan && !bitti && Kirinti.Hepsi.Count > 0)
            {
                bitti = true;
                Ses.Cal3B(Ses.Tur.Isilti, transform.position, 0.9f);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "temizledi");
                if (!kediBindi) Tween.Delay(this, 0.6f, r => r.Durdur());
            }
        }

        void Kedi()
        {
            if (kediBindi || string.IsNullOrEmpty(kediKimlik) || !(Etkilesimli.Bul(kediKimlik) is Etkilesimli e)) return;
            var d = e.transform.position - transform.position; d.y = 0;
            if (d.magnitude > 0.5f) return;
            kediBindi = true; binen = e.transform;
            var hv = e.GetComponent<Hayvan>(); if (hv != null) hv.enabled = false;
            Ses.Cal3B(Ses.Tur.Kedi, e.transform.position, 1f);
            Ses.Cal3B(Ses.Tur.Zipla, e.transform.position, 0.9f);
            binen.SetParent(transform, true);
            Tween.LocalPositionAtSpeed(binen, new Vector3(0, 0.1f, 0), 2.2f, Ease.OutQuad);
            Tween.LocalRotation(binen, Quaternion.identity, 0.4f);
            Parcacik.Sac(transform.position + Vector3.up * 0.3f, new Color(1f, 0.85f, 0.4f), 8, 0.6f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "kaptanKedi");
        }

        void Cocuga()
        {
            if (carpti || hizV.magnitude < 0.7f) return;
            var c = BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.cocuk : null; if (c == null) return;
            var d = c.transform.position - transform.position; d.y = 0;
            if (d.magnitude > 0.33f) return;
            carpti = true; hizV = -hizV * 0.5f;
            Parcacik.Tutam(transform.position + Vector3.up * 0.2f, new Color(0.96f, 0.95f, 0.92f), 14, 0.9f, 0.4f, 0.08f, 1.2f);
            Ses.Cal3B(Ses.Tur.CarpmaPlastik, transform.position, 1f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "carpti");
        }

        void Durdur()
        {
            suruluyor = false; girdi = Vector2.zero; hizV = Vector3.zero;
            if (Dokunma.Yakalayici == (IGirisYakalayici)this) Dokunma.Yakalayici = null;
            if (taban != null) Destroy(taban.gameObject);
            if (ipucu != null) { ipucuTw.Stop(); Destroy(ipucu.gameObject); }
            taban = topuz = ipucu = null;
            if (isik != null) isik.material.color = new Color(0.4f, 0.7f, 1f);
        }

        protected override void OnDisable() { base.OnDisable(); Durdur(); }
    }
}
