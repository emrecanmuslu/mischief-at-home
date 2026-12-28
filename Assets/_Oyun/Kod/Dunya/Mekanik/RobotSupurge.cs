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
    /// His (mobil test 3, 2026-12-22, kullanıcı kararı): ağırlık (yumuşak kalkış/duruş, dönüşte gövde içe hafif yatar, hızlanınca
    /// burun kalkar, frende eğilir), titreşim (mobilyaya çarpınca kısa sert, halı/eşik/zemin değişiminde hafif; Ayarlar → Titreşim),
    /// ses (motor perdesi hıza bağlı, çarpınca plastik "tık"), görsel (fırça hıza göre döner, arkasında temizlenmiş iz, kırıntıdan
    /// toz emilir), kamera (çarpınca küçük sarsıntı; hızlanınca görüş alanı hafif genişler; Ayarlar → Kamera sarsıntısı).
    /// </summary>
    public partial class RobotSupurge : Etkilesimli, IDokunulur, IGirisYakalayici, ITestCozum, IBaslangicDurumu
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
        // his (mobil test 3): ağırlık ve yatma, zemin değişimi, temiz iz
        Vector3 ivmeV; Quaternion yon = Quaternion.identity; bool yonHazir; float yatma, burun, tumsek, sonZeminBak, sonTik; Collider sonZemin; float sonZeminY;
        TrailRenderer iz; Material izMat;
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
            motor ??= new DonguSesi(transform, "Sesler/RobotSupurge", 0.62f, 0.8f, 9f); motor.Ac(0.5f);
            Tween.PunchScale(transform, Vector3.one * 0.12f, 0.3f, 6);
            if (isik != null) Parca.CanliBoya(isik, new Color(0.4f, 0.95f, 0.5f)); // malzeme kopyası üretmez (paket 2)
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "calisti");
            if (Sekme) SekmeKur(); else { JoystickKur(); IpucuGoster(true); }
            var ek = Object.FindFirstObjectByType<EvKamerasi>(); if (ek != null) ek.surulen = transform;
            yon = Quaternion.Euler(0f, transform.eulerAngles.y, 0f); yonHazir = true; ivmeV = Vector3.zero; sonZemin = null;
            IzKur();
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
            birakD.anchoredPosition = yer + new Vector2(-300f, 0f); // joystick'in solunda
            Mekanik.Yazi("Yazi", birakD, new Vector2(200, 70), Vector2.zero, 36, Color.white, Dil.T("supurge.birak", "Bırak"));
            ipucu = Mekanik.Kece("JoystickIpucu", taban, new Vector2(300, 300), new Color(0.96f, 0.91f, 0.80f, 0.35f), 150, true, false);
            ipucu.SetAsFirstSibling();
            Mekanik.Yazi("Yazi", ipucu, new Vector2(380, 80), new Vector2(0, 205), 32, Color.white, Dil.T("supurge.ipucu", "Buraya bas ve sür!"));
            taban.localScale = birakD.localScale = Vector3.zero;
            Tween.Scale(taban, Vector3.one, 0.35f, Ease.OutBack); Tween.Scale(birakD, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.1f);
        }

        void IpucuGoster(bool acik)
        {
            if (ipucu == null) return;
            ipucuTw.Stop(); ipucu.gameObject.SetActive(acik);
            if (acik) ipucuTw = Tween.Scale(ipucu, Vector3.one * 1.12f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        /// Alt orta, anne sayacının HEMEN ÜSTÜ (kullanıcı 2026-12-28): sayaç yerinde kalır, joystick onun üstüne kurulur.
        /// Sayacın yeri anne olmayan bölümde de aynı hesaplanır; joystick her bölümde ve her ekran oranında aynı yerde durur.
        /// Kamera filtresi yoksa güvenli alanın altından ölçülür.
        static Vector2 JoystickYeri()
        {
            float sayacUst = KameraFiltresi.AnneUstEkran();
            if (sayacUst <= 0f) sayacUst = Screen.safeArea.yMin + Screen.height * 0.1f;
            float y = Mekanik.Yerel(new Vector2(Screen.width * 0.5f, sayacUst)).y + 135f + 28f; // taban yarıçapı + pay
            return new Vector2(0f, y);
        }

        /// Yalnız joystick ve "Bırak" düğmesine basış yakalanır; ekranın geri kalanı kameraya (ve eşyalara) gider.
        public bool Bas(Vector2 ekran)
        {
            if (!suruluyor || birakD == null || (taban == null && !Sekme)) return false;
            var y = Mekanik.Yerel(ekran);
            var bd = y - birakD.anchoredPosition;
            if (Mathf.Abs(bd.x) < 125f && Mathf.Abs(bd.y) < 55f)
            {
                Tween.PunchScale(birakD, Vector3.one * 0.15f, 0.25f, 6);
                Ses.Cal(Ses.Tur.Bas); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                Tween.Delay(this, 0.12f, r => r.Durdur());
                return true;
            }
            if (Sekme) return SekmeBas(ekran);
            if ((y - taban.anchoredPosition).magnitude > JoyYaricap) return false;
            basili = true; IpucuGoster(false);
            Surukle(ekran);
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            return true;
        }

        public void Surukle(Vector2 ekran)
        {
            if (Sekme) { SekmeSurukle(ekran); return; }
            if (!basili || taban == null) return;
            var d = Mekanik.Yerel(ekran) - taban.anchoredPosition;
            d = Vector2.ClampMagnitude(d, 110f);
            topuz.anchoredPosition = d; girdi = d / 110f;
        }

        public void Birak(Vector2 ekran)
        {
            if (Sekme) SekmeBirak(ekran);
            basili = false; girdi = Vector2.zero;
            if (topuz != null) Tween.UIAnchoredPosition(topuz, Vector2.zero, 0.2f, Ease.OutBack);
        }

        // ------------------------------------------------------------------ sürüş
        void Update()
        {
            if (!suruluyor) return;
            if (BolumYoneticisi.Etkin != null && !BolumYoneticisi.Etkin.Aktif) { Durdur(); return; }
            var k = Mekanik.Kamera; if (k == null) return;
            if (Sekme) { SekmeKare(Time.deltaTime); return; }
            Vector3 ileri = k.transform.forward; ileri.y = 0; ileri.Normalize();
            Vector3 sag = k.transform.right; sag.y = 0; sag.Normalize();
            Vector3 hedefV = (ileri * girdi.y + sag * girdi.x) * hiz;
            float dt = Time.deltaTime;
            // ağırlık: ani kalkış/duruş yok; yumuşak ivme (kalkış ~0,35 sn, duruş biraz daha uzun: gövde kayar gibi durur)
            var onceV = hizV;
            hizV = Vector3.SmoothDamp(hizV, hedefV, ref ivmeV, hedefV.sqrMagnitude > hizV.sqrMagnitude ? 0.22f : 0.3f, 3f, dt);
            float hizO = Mathf.Clamp01(hizV.magnitude / Mathf.Max(0.01f, hiz));
            if (firca != null) firca.Rotate(0, (240f + hizV.magnitude * 400f) * dt, 0, Space.Self);
            motor?.Perde(0.86f + hizO * 0.32f); // motor perdesi hıza bağlı
            // motor titreşimi (kullanıcı 2026-12-15): sürerken elde hafif vızıltı, hızlandıkça biraz güçlenir
            if (Time.time - sonVizilti > 0.4f) { sonVizilti = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.18f + hizV.magnitude * 0.25f); }
            // kamera: hızlandıkça görüş alanı hafifçe genişler (en çok %5; kamera sarsıntısı kapalıysa yarısı)
            var ek = EvKamerasi.Etkin; if (ek != null) ek.hizGenislet = 1f + hizO * (Ayarlar.Sarsinti > 0f ? 0.05f : 0.025f);
            if (hizV.sqrMagnitude >= 0.0004f) Ilerle(dt);
            // eğim gerçekleşen hızdan (çarpışma/sınırdan sonra): duvara dayalı itilirken SmoothDamp her karede hızı yeniden artırıp
            // çarpışma söndürüyordu, ivme hep ileri sayılıp burun 3° kalkık kalıyordu (A1 notu, 2026-12-22)
            Egim(onceV, dt);
        }

        void Ilerle(float dt)
        {
            var adim = hizV * dt;
            var o = transform.position + Vector3.up * 0.1f;
            if (Physics.SphereCast(o, yaricap * 0.8f, adim.normalized, out var h, adim.magnitude + 0.04f, ~0, QueryTriggerInteraction.Ignore)
                && !h.collider.transform.IsChildOf(transform) && h.collider.GetComponentInParent<Cocuk>() == null && h.normal.y < 0.5f)
            {
                var n = new Vector3(h.normal.x, 0, h.normal.z).normalized;
                float vurus = Mathf.Max(0f, -Vector3.Dot(hizV, n)); // duvara/mobilyaya dik hız
                adim = Vector3.ProjectOnPlane(adim, n) * 0.6f;
                if (vurus > 0.2f && Time.time - sonTok > 0.35f) Carpti(h.point, vurus);
                hizV = Vector3.ProjectOnPlane(hizV, n) * 0.85f; // çarpınca dik hız söner (sekip yapışmaz)
            }
            var p = transform.position + adim; var serbest = p;
            p.x = Mathf.Clamp(p.x, sinir.x + yaricap, sinir.y - yaricap); p.z = Mathf.Clamp(p.z, sinir.z + yaricap, sinir.w - yaricap);
            // oda sınırına dayanınca o eksendeki hız söner: yerinde dururken motor/görüş alanı tam hızdaymış gibi kalmasın
            if (p.x != serbest.x) hizV.x = 0f;
            if (p.z != serbest.z) hizV.z = 0f;
            transform.position = p;
            ZeminBak();
            Temizle(); Kedi(); Cocuga();
        }

        /// Mobilyaya çarpma: kısa sert titreşim, plastik "tık", gövde kısa sarsılır, kamera küçük sarsılır.
        void Carpti(Vector3 nokta, float vurus)
        {
            sonTok = Time.time;
            float g = Mathf.Clamp01(vurus / Mathf.Max(0.01f, hiz));
            Ses.Cal3B(Ses.Tur.Tik, nokta, 0.55f + g * 0.35f, 0.75f, 7f);
            if (g > 0.4f) Ses.Cal3B(Ses.Tur.CarpmaPlastik, nokta, 0.35f + g * 0.3f, 0.85f, 8f);
            Titresim.Cal(Titresim.Tur.Sert, 0.45f + g * 0.55f);
            burun -= 2.5f * g; // burun bir an kalkar (aşağıda söner)
            Tween.PunchScale(transform, Vector3.one * (0.02f + g * 0.03f), 0.18f, 6);
            if (EvKamerasi.Etkin != null) EvKamerasi.Etkin.Sars(0.25f + g * 0.45f);
        }

        /// Gövde eğimi: dönüşte içe yatar (yanal ivme), hızlanınca burun kalkar, frende eğilir; zemin geçişinde kısa tümsek.
        void Egim(Vector3 onceV, float dt)
        {
            if (!yonHazir) { yon = Quaternion.Euler(0f, transform.eulerAngles.y, 0f); yonHazir = true; }
            if (hizV.sqrMagnitude > 0.0004f) yon = Quaternion.Slerp(yon, Quaternion.LookRotation(new Vector3(hizV.x, 0f, hizV.z)), dt * 8f);
            var a = (hizV - onceV) / Mathf.Max(dt, 1e-4f);
            var fw = yon * Vector3.forward; var rt = yon * Vector3.right;
            float hedefYat = Mathf.Clamp(-Vector3.Dot(a, rt) * 1.6f, -4f, 4f);    // içe yatma (derece)
            float hedefBurun = Mathf.Clamp(-Vector3.Dot(a, fw) * 1.2f, -3f, 3f);  // ivmede burun kalkar (eksi), frende eğilir
            yatma = Mathf.Lerp(yatma, hedefYat, 1f - Mathf.Exp(-dt * 7f));
            burun = Mathf.Lerp(burun, hedefBurun, 1f - Mathf.Exp(-dt * 7f));
            tumsek = Mathf.Lerp(tumsek, 0f, 1f - Mathf.Exp(-dt * 12f));
            transform.rotation = yon * Quaternion.Euler(burun + tumsek, 0f, yatma);
        }

        /// Zemin değişimi (halı kenarı, eşik, döşeme çizgisi): seyrek ışınla (0,1 sn) altındaki çarpıştırıcı ya da yükseklik
        /// değişince hafif titreşim, alçak tık, gövdede kısa tümsek.
        void ZeminBak()
        {
            if (Time.time - sonZeminBak < 0.1f || hizV.sqrMagnitude < 0.01f) return;
            sonZeminBak = Time.time;
            if (!Physics.Raycast(transform.position + Vector3.up * 0.15f, Vector3.down, out var h, 0.4f, ~0, QueryTriggerInteraction.Ignore)) return;
            if (h.collider.transform.IsChildOf(transform)) return;
            bool degisti = sonZemin != null && (h.collider != sonZemin || Mathf.Abs(h.point.y - sonZeminY) > 0.004f);
            sonZemin = h.collider; sonZeminY = h.point.y;
            if (!degisti || Time.time - sonTik < 0.25f) return;
            sonTik = Time.time;
            Titresim.Cal(Titresim.Tur.Hafif, 0.3f);
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.25f, 0.6f, 5f);
            tumsek = -1.5f;
        }

        /// Temiz iz: süpürgenin geçtiği yerde zeminde soluk, açık bir şerit kalır ve yavaşça söner (yalnız sürülürken uzar).
        void IzKur()
        {
            if (iz != null) { iz.emitting = true; return; }
            var ay = ArayuzAyarlari.Ornek; if (ay == null || ay.duzRenk == null) return;
            var g = new GameObject("TemizIz"); g.transform.SetParent(transform, false);
            g.transform.localPosition = new Vector3(0f, 0.006f, -yaricap * 0.2f); g.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            iz = g.AddComponent<TrailRenderer>();
            izMat = new Material(ay.duzRenk) { name = "TemizIz" }; izMat.SetColor("_BaseColor", new Color(1f, 0.99f, 0.95f)); CocukIzi.Saydam(izMat, 1f);
            iz.sharedMaterial = izMat; iz.alignment = LineAlignment.TransformZ; iz.time = 7f; iz.minVertexDistance = 0.06f;
            iz.widthMultiplier = yaricap * 1.7f; iz.numCapVertices = 2;
            iz.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; iz.receiveShadows = false;
            iz.colorGradient = new Gradient { colorKeys = new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                alphaKeys = new[] { new GradientAlphaKey(0.16f, 0f), new GradientAlphaKey(0.1f, 0.6f), new GradientAlphaKey(0f, 1f) } };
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
                if (d.magnitude < temizlemeYaricap)
                {
                    // toz emilir: kırıntıdan süpürgenin ağzına birkaç toz tanesi kavisle uçar
                    var agiz = transform.position + Vector3.up * 0.05f;
                    for (int i = 0; i < 3; i++)
                        Parcacik.Ucur(c.transform.position + new Vector3(Random.Range(-0.05f, 0.05f), 0.01f, Random.Range(-0.05f, 0.05f)), agiz,
                            new Color(0.62f, 0.58f, 0.52f), 0.018f, 0.22f + i * 0.05f, 0.06f);
                    c.Temizle(); Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.8f, 1.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.7f);
                }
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
            if (Sekme && ipucu != null) Destroy(ipucu.gameObject); // sekmede ipucu ayrı keçe
            taban = topuz = ipucu = birakD = null;
            SekmeKapat();
            if (isik != null) Parca.CanliBoya(isik, new Color(0.4f, 0.7f, 1f)); // malzeme kopyası üretmez (paket 2)
            motor?.Kapa(0.5f);
            if (iz != null) iz.emitting = false; // iz yerinde kalır, kendiliğinden söner
            if (ek != null) ek.hizGenislet = 1f;
            if (yonHazir) transform.rotation = yon; // eğim sıfırlanır
        }

        protected override void OnDisable() { base.OnDisable(); Durdur(); }
        void OnDestroy() { if (izMat != null) Destroy(izMat); if (nisanMat != null) Destroy(nisanMat); }
    }
}
