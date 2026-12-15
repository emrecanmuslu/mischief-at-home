using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{

    /// <summary>
    /// Robot süpürge (Dünya 1 yeni plan, mekanik 2; Seviye 6 ve 15). Dokununca sürüş açılır: sağ altta SABİT keçe joystick
    /// (2026-12-15, kullanıcı: sağ elle oynayan çok; ekranın geri kalanı kamerayı çevirir), üstünde "Bırak" düğmesi; kamera
    /// robotu kadrajda tutar. Süpürge kameraya göre yön alır, oda sınırında ve mobilyada durur.
    /// Üstünden geçtiği kırıntılar temizlenir; hepsi bitince "Dokunuldu kimlik temizledi". Kedinin ~45 cm yakınından geçerse
    /// kedi üstüne zıplar ("kaptanKedi", gizli çözüm); çocuğa hızla çarparsa "carpti" (kaza). Ekranın üst yarısı serbest kalır
    /// (oyuncu bu arada peçete verebilir). Update yalnız sürüşte iş yapar.
    /// </summary>
    public class RobotSupurge : Etkilesimli, IDokunulur, IGirisYakalayici, ITestCozum
    {
        public float hiz = 1.15f, yaricap = 0.2f, temizlemeYaricap = 0.32f;
        [Tooltip("Üstüne binen kedinin kimliği (boş: yok)")]
        public string kediKimlik;
        [Tooltip("Dönen fırçalar ve durum ışığı (isteğe bağlı)")]
        public Transform firca; public Renderer isik;
        public bool suruluyor;
        Vector2 girdi, tabanEkran; Vector3 hizV; bool bitti, kediBindi, carpti;
        RectTransform taban, topuz, ipucu, birakD; Tween ipucuTw; Transform binen; bool basili;
        DonguSesi motor; float sonTok, sonVizilti; // motor uğultusu + fırça hışırtısı (3B); mobilyaya sürtünce tok ses
        const float JoyYaricap = 175f;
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
            motor ??= new DonguSesi(transform, "Sesler/RobotSupurge", 0.5f, 0.8f, 9f); motor.Ac(0.5f);
            Tween.PunchScale(transform, Vector3.one * 0.12f, 0.3f, 6);
            if (isik != null) isik.material.color = new Color(0.4f, 0.95f, 0.5f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "calisti");
            JoystickKur(); IpucuGoster(true);
            var ek = Object.FindFirstObjectByType<EvKamerasi>(); if (ek != null) ek.surulen = transform;
        }

        // ------------------------------------------------------------------ joystick
        void JoystickKur()
        {
            if (taban != null) return;
            var yer = JoystickYeri();
            taban = Mekanik.Kece("JoystickTaban", Mekanik.Katman, new Vector2(270, 270), new Color(0.96f, 0.91f, 0.80f, 0.75f), 135);
            taban.anchoredPosition = yer;
            topuz = Mekanik.Kece("JoystickTopuz", taban, new Vector2(130, 130), new Color(0.86f, 0.44f, 0.31f, 0.95f), 65);
            birakD = Mekanik.Kece("JoystickBirak", Mekanik.Katman, new Vector2(230, 86), Mekanik.KeceKahve, 43);
            birakD.anchoredPosition = yer + new Vector2(0, 225f);
            Mekanik.Yazi("Yazi", birakD, new Vector2(200, 70), Vector2.zero, 36, Color.white, Dil.T("supurge.birak", "Bırak"));
            ipucu = Mekanik.Kece("JoystickIpucu", taban, new Vector2(300, 300), new Color(0.96f, 0.91f, 0.80f, 0.35f), 150, true, false);
            ipucu.SetAsFirstSibling();
            Mekanik.Yazi("Yazi", ipucu, new Vector2(380, 80), new Vector2(-40, -200), 32, Color.white, Dil.T("supurge.ipucu", "Buraya bas ve sür!"));
            taban.localScale = birakD.localScale = Vector3.zero;
            Tween.Scale(taban, Vector3.one, 0.35f, Ease.OutBack); Tween.Scale(birakD, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.1f);
        }

        void IpucuGoster(bool acik)
        {
            if (ipucu == null) return;
            ipucuTw.Stop(); ipucu.gameObject.SetActive(acik);
            if (acik) ipucuTw = Tween.Scale(ipucu, Vector3.one * 1.12f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        /// Sağ alt: ipucu düğmesinin hemen üstü, sağ kenarı onunla aynı hizada (2026-12-15: hiçbir arayüzün üstüne binmez).
        static Vector2 JoystickYeri()
        {
            var kat = Mekanik.Katman; float o = kat.localScale.x;
            var oa = Object.FindFirstObjectByType<OyunAkisi>();
            if (oa != null && oa.ipucuDugmesi != null)
            {
                var c = new Vector3[4]; ((RectTransform)oa.ipucuDugmesi.transform).GetWorldCorners(c); // ekran üstü tuval: köşeler ekran pikseli
                return Mekanik.Yerel(new Vector2(c[2].x - 135f * o, c[1].y + (30f + 135f) * o));
            }
            var kr = kat.rect;
            return new Vector2(kr.width * 0.5f - 171f, -kr.height * 0.5f + 410f);
        }

        /// Yalnız joystick ve "Bırak" düğmesine basış yakalanır; ekranın geri kalanı kameraya (ve eşyalara) gider.
        public bool Bas(Vector2 ekran)
        {
            if (!suruluyor || taban == null) return false;
            var y = Mekanik.Yerel(ekran);
            var bd = y - birakD.anchoredPosition;
            if (Mathf.Abs(bd.x) < 125f && Mathf.Abs(bd.y) < 55f)
            {
                Tween.PunchScale(birakD, Vector3.one * 0.15f, 0.25f, 6);
                Ses.Cal(Ses.Tur.Bas); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                Tween.Delay(this, 0.12f, r => r.Durdur());
                return true;
            }
            if ((y - taban.anchoredPosition).magnitude > JoyYaricap) return false;
            basili = true; IpucuGoster(false);
            Surukle(ekran);
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            return true;
        }

        public void Surukle(Vector2 ekran)
        {
            if (!basili || taban == null) return;
            var d = Mekanik.Yerel(ekran) - taban.anchoredPosition;
            d = Vector2.ClampMagnitude(d, 110f);
            topuz.anchoredPosition = d; girdi = d / 110f;
        }

        public void Birak(Vector2 ekran)
        {
            basili = false; girdi = Vector2.zero;
            if (topuz != null) Tween.UIAnchoredPosition(topuz, Vector2.zero, 0.2f, Ease.OutBack);
        }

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
            motor?.Perde(1f + hizV.magnitude * 0.12f);
            // motor titreşimi (kullanıcı 2026-12-15): sürerken elde hafif vızıltı, hızlandıkça biraz güçlenir
            if (Time.time - sonVizilti > 0.4f) { sonVizilti = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.18f + hizV.magnitude * 0.25f); }
            if (hizV.sqrMagnitude < 0.0004f) return;
            var adim = hizV * Time.deltaTime;
            var o = transform.position + Vector3.up * 0.1f;
            if (Physics.SphereCast(o, yaricap * 0.8f, adim.normalized, out var h, adim.magnitude + 0.04f, ~0, QueryTriggerInteraction.Ignore)
                && !h.collider.transform.IsChildOf(transform) && h.collider.GetComponentInParent<Cocuk>() == null && h.normal.y < 0.5f)
            {
                adim = Vector3.ProjectOnPlane(adim, new Vector3(h.normal.x, 0, h.normal.z).normalized) * 0.6f;
                if (hizV.magnitude > 0.45f && Time.time - sonTok > 0.6f) { sonTok = Time.time; Ses.Cal3B(Ses.Tur.CarpmaPlastik, h.point, 0.45f, 0.8f, 8f); Tween.PunchScale(transform, Vector3.one * 0.04f, 0.2f, 6); }
            }
            var p = transform.position + adim;
            p.x = Mathf.Clamp(p.x, sinir.x + yaricap, sinir.y - yaricap); p.z = Mathf.Clamp(p.z, sinir.z + yaricap, sinir.w - yaricap);
            transform.position = p;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(hizV.normalized), Time.deltaTime * 8f);
            Temizle(); Kedi(); Cocuga();
        }

        public void TestCoz()
        {
            foreach (var c in Kirinti.Hepsi) if (!c.Temiz) c.Temizle();
            if (!bitti && Kirinti.Hepsi.Count > 0) { bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "temizledi"); }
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
                // son kırıntı: önce süpürge sevinsin (ışık, ses), başarı panosu biraz sonra (anında gelince kare takılıyordu)
                Parcacik.Sac(transform.position + Vector3.up * 0.25f, new Color(1f, 0.92f, 0.55f), 10, 0.5f);
                Tween.Delay(this, 0.9f, r => Olaylar.Yayinla(OlayTuru.Dokunuldu, r.kimlik, "temizledi"));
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
            basili = false;
            var ek = Object.FindFirstObjectByType<EvKamerasi>(); if (ek != null && ek.surulen == transform) ek.surulen = null;
            ipucuTw.Stop();
            if (taban != null) Destroy(taban.gameObject);
            if (birakD != null) Destroy(birakD.gameObject);
            taban = topuz = ipucu = birakD = null;
            if (isik != null) isik.material.color = new Color(0.4f, 0.7f, 1f);
            motor?.Kapa(0.5f);
        }

        protected override void OnDisable() { base.OnDisable(); Durdur(); }
    }
}
