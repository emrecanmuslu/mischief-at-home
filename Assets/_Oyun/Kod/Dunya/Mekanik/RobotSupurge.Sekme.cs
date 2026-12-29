using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Robot süpürge çeşidi "sekme" (S61, 2026-12-28; yerleşim durumu "tur=sekme"): canlı joystick yerine bilardo gibi atış.
    /// Süpürgeye basıp parmağı geri çekince yerde nişan çizgisi (ilk sekme dahil) görünür; çekiş ne kadar uzunsa atış o kadar
    /// güçlü. Bırakınca süpürge fırlar, sürtünmeyle yavaşlar, duvardan/mobilyadan seker (her sekmede biraz güç kaybeder);
    /// geçtiği yerdeki kırıntıyı (sim) süpürür. Durunca yeniden nişan alınır. Çocuğa hızla çarparsa kaza (ortak "carpti").
    /// Öbür bölümler (tur boş) değişmez: joystick sürüşü aynen. Update yalnız sürüş açıkken (RobotSupurge.Update) iş yapar.
    /// </summary>
    public partial class RobotSupurge
    {
        public string tur = "";
        bool Sekme => tur == "sekme";

        const float SekmeAzHiz = 2.9f, SekmeSurtunme = 1.55f, SekmeKayip = 0.78f;
        bool nisanda, kosuyor; Vector2 nisanBas; float nisanGuc, sonGucAdim; Vector3 nisanYon;
        LineRenderer nisan; Material nisanMat; int atis;

        /// Yerleşim durumu: "tur=sekme" (bilardo atışı); boş: joystick sürüşü.
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("tur", out var t)) tur = t;
        }

        void SekmeKur()
        {
            if (birakD != null) return;
            var yer = JoystickYeri();
            birakD = Mekanik.Kece("JoystickBirak", Mekanik.Katman, new Vector2(230, 86), Mekanik.KeceKahve, 43);
            birakD.anchoredPosition = yer + new Vector2(-260f, -40f);
            Mekanik.Yazi("Yazi", birakD, new Vector2(200, 70), Vector2.zero, 36, Color.white, Dil.T("supurge.birak", "Bırak"));
            ipucu = Mekanik.Kece("SekmeIpucu", Mekanik.Katman, new Vector2(560, 110), new Color(0.96f, 0.91f, 0.80f, 0.92f), 40);
            ipucu.anchoredPosition = yer + new Vector2(0f, 190f); // ipucu düğmesinin (sağ alt) üstünde kalır
            Mekanik.Yazi("Yazi", ipucu, new Vector2(520, 96), Vector2.zero, 32, Mekanik.KeceKahve,
                Dil.T("supurge.sekme", "Süpürgeye bas, geri çek, bırak: duvardan seker!"));
            birakD.localScale = ipucu.localScale = Vector3.zero;
            Tween.Scale(birakD, Vector3.one, 0.35f, Ease.OutBack); Tween.Scale(ipucu, Vector3.one, 0.35f, Ease.OutBack, startDelay: 0.1f);
            ipucuTw = Tween.Scale(ipucu, Vector3.one * 1.05f, 0.7f, Ease.InOutSine, -1, CycleMode.Yoyo, startDelay: 0.5f);
            kosuyor = nisanda = false; atis = 0;
        }

        /// Basış süpürgenin üstündeyse (ya da ~1 cm yakınında) nişan başlar; değilse ekran kameraya kalır.
        bool SekmeBas(Vector2 ekran)
        {
            if (kosuyor) return false;
            var k = Mekanik.Kamera; if (k == null) return false;
            var ek = k.WorldToScreenPoint(transform.position + Vector3.up * 0.06f);
            if (ek.z <= 0f) return false;
            float yaricap = Mathf.Max(Screen.height * 0.07f, Performans.Dpi * 0.45f);
            if (((Vector2)ek - ekran).magnitude > yaricap) return false;
            nisanda = true; nisanBas = ekran; nisanGuc = 0f; sonGucAdim = 0f;
            ipucuTw.Stop(); if (ipucu != null) Tween.Scale(ipucu, Vector3.zero, 0.2f, Ease.InBack);
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f); Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.6f, 1.1f, 6f);
            NisanKur();
            return true;
        }

        void SekmeSurukle(Vector2 ekran)
        {
            if (!nisanda) return;
            var k = Mekanik.Kamera; if (k == null) return;
            var cek = ekran - nisanBas;
            nisanGuc = Mathf.Clamp01(cek.magnitude / (Screen.height * 0.2f));
            Vector3 ileri = k.transform.forward; ileri.y = 0; ileri.Normalize();
            Vector3 sag = k.transform.right; sag.y = 0; sag.Normalize();
            var y = -(sag * cek.x + ileri * cek.y); // sapan: geri çekilen yönün tersine fırlar
            if (y.sqrMagnitude > 1e-4f) nisanYon = y.normalized;
            // gerilme hissi: her %20'de artan perdeli tık + hafif titreşim; gövde geriye hafifçe yaslanır
            float adim = Mathf.Floor(nisanGuc * 5f) / 5f;
            if (adim > sonGucAdim) { sonGucAdim = adim; Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.35f, 0.9f + adim * 0.8f, 5f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f + adim * 0.4f); }
            else if (adim < sonGucAdim) sonGucAdim = adim;
            if (nisanGuc > 0.05f) { yon = Quaternion.LookRotation(nisanYon); transform.rotation = yon * Quaternion.Euler(-nisanGuc * 4f, 0f, 0f); }
            NisanCiz();
        }

        void SekmeBirak(Vector2 ekran)
        {
            if (!nisanda) return;
            nisanda = false;
            if (nisan != null) nisan.enabled = false;
            if (nisanGuc < 0.12f) { transform.rotation = yon; return; } // çok kısa çekiş: vazgeçti
            hizV = nisanYon * (SekmeAzHiz * Mathf.Lerp(0.35f, 1f, nisanGuc));
            kosuyor = true; atis++;
            Ses.Cal3B(Ses.Tur.Firlat, transform.position, 0.6f + nisanGuc * 0.3f, 1.1f, 8f);
            Titresim.Cal(Titresim.Tur.Orta, 0.4f + nisanGuc * 0.5f);
            Tween.PunchScale(transform, new Vector3(-0.06f, 0.05f, 0.08f) * nisanGuc, 0.25f, 5);
            Parcacik.Tutam(transform.position - nisanYon * 0.15f + Vector3.up * 0.03f, new Color(0.9f, 0.88f, 0.82f, 0.7f), 6, 0.2f, 0.2f, 0.035f, 0.5f);
            motor?.Perde(1.15f);
            var ek = EvKamerasi.Etkin; if (ek != null) ek.surulen = transform;
        }

        void SekmeKare(float dt)
        {
            if (firca != null) firca.Rotate(0, (240f + hizV.magnitude * 400f) * dt, 0, Space.Self);
            if (!kosuyor) return;
            float h = hizV.magnitude;
            motor?.Perde(0.86f + Mathf.Clamp01(h / SekmeAzHiz) * 0.4f);
            if (Time.time - sonVizilti > 0.4f) { sonVizilti = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.12f + h * 0.12f); }
            var onceV = hizV;
            SekmeIlerle(dt);
            h = Mathf.Max(0f, hizV.magnitude - SekmeSurtunme * dt);
            hizV = hizV.sqrMagnitude > 1e-6f ? hizV.normalized * h : Vector3.zero;
            Egim(onceV, dt);
            if (h < 0.05f)
            {
                kosuyor = false; hizV = Vector3.zero; motor?.Perde(0.86f);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.35f, 0.7f, 5f);
                // yeniden nişan: ipucu kısa süre görünür (ilk iki atıştan sonra artık çıkmaz)
                if (!bitti && atis < 3 && ipucu != null) { Tween.Scale(ipucu, Vector3.one, 0.3f, Ease.OutBack); }
            }
        }

        /// Düz gider; mobilyaya ya da oda sınırına değince yansır (güç kaybıyla).
        void SekmeIlerle(float dt)
        {
            var adim = hizV * dt;
            var o = transform.position + Vector3.up * 0.1f;
            if (adim.sqrMagnitude > 1e-8f && Physics.SphereCast(o, yaricap * 0.8f, adim.normalized, out var hit, adim.magnitude + 0.04f, ~0, QueryTriggerInteraction.Ignore)
                && !hit.collider.transform.IsChildOf(transform) && hit.collider.GetComponentInParent<Cocuk>() == null && hit.normal.y < 0.5f)
            {
                var n = new Vector3(hit.normal.x, 0, hit.normal.z).normalized;
                float vurus = Mathf.Max(0f, -Vector3.Dot(hizV, n));
                if (Vector3.Dot(hizV, n) < 0f) { hizV = Vector3.Reflect(hizV, n) * SekmeKayip; Sekti(hit.point, vurus); }
                adim = Vector3.ProjectOnPlane(adim, n) * 0.3f;
            }
            var p = transform.position + adim;
            if (p.x < sinir.x + yaricap && hizV.x < 0f) { hizV.x = -hizV.x * SekmeKayip; Sekti(p + Vector3.left * yaricap, Mathf.Abs(hizV.x)); }
            if (p.x > sinir.y - yaricap && hizV.x > 0f) { hizV.x = -hizV.x * SekmeKayip; Sekti(p + Vector3.right * yaricap, Mathf.Abs(hizV.x)); }
            if (p.z < sinir.z + yaricap && hizV.z < 0f) { hizV.z = -hizV.z * SekmeKayip; Sekti(p + Vector3.back * yaricap, Mathf.Abs(hizV.z)); }
            if (p.z > sinir.w - yaricap && hizV.z > 0f) { hizV.z = -hizV.z * SekmeKayip; Sekti(p + Vector3.forward * yaricap, Mathf.Abs(hizV.z)); }
            p.x = Mathf.Clamp(p.x, sinir.x + yaricap, sinir.y - yaricap); p.z = Mathf.Clamp(p.z, sinir.z + yaricap, sinir.w - yaricap);
            transform.position = p;
            ZeminBak();
            Temizle(); Kedi(); Cocuga();
        }

        /// Sekme anı: ortak çarpma hissi (tık, titreşim, gövde sarsılır, kamera kısa sarsılır) + küçük toz.
        void Sekti(Vector3 nokta, float vurus)
        {
            if (Time.time - sonTok > 0.12f) Carpti(nokta, vurus);
            Parcacik.Tutam(nokta + Vector3.up * 0.05f, new Color(0.9f, 0.88f, 0.82f, 0.7f), 4, 0.15f, 0.12f, 0.03f, 0.45f);
        }

        // ------------------------------------------------------------------ nişan çizgisi (yerde noktalı; ilk sekme dahil)
        void NisanKur()
        {
            if (nisan == null)
            {
                var ay = ArayuzAyarlari.Ornek; if (ay == null || ay.izMalzemesi == null) return;
                var g = new GameObject("SekmeNisan"); g.transform.SetParent(transform.parent, false);
                nisan = g.AddComponent<LineRenderer>();
                // her zaman üstte (2026-12-29, kullanıcı bulgusu: çizgi halının altına giriyordu): derinliğe bakmayan çizgi gölgelendiricisi
                var ustte = Resources.Load<Shader>("Efekt/UstteCizgi");
                nisanMat = ustte != null ? new Material(ustte) { name = "SekmeNisan" } : new Material(ay.izMalzemesi) { name = "SekmeNisan" };
                if (ustte != null && ay.izMalzemesi.HasProperty("_BaseMap")) nisanMat.SetTextureScale("_BaseMap", ay.izMalzemesi.GetTextureScale("_BaseMap"));
                nisanMat.SetTexture("_BaseMap", NoktaDokusu()); // iz gölgesi dokusu kenetli (Clamp): döşenince yalnız ilk nokta görünüyordu
                nisan.sharedMaterial = nisanMat; nisan.textureMode = LineTextureMode.Tile; nisan.alignment = LineAlignment.TransformZ;
                g.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
                nisan.widthMultiplier = 0.1f; nisan.numCapVertices = 0; nisan.useWorldSpace = true;
                nisan.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; nisan.receiveShadows = false;
            }
            nisan.enabled = true; nisan.positionCount = 0;
        }

        static Texture2D noktaDoku;
        /// Nişan çizgisi için yumuşak beyaz nokta (32 px, tekrarlı); bir kez üretilir, bütün oyun boyunca paylaşılır.
        static Texture2D NoktaDokusu()
        {
            if (noktaDoku != null) return noktaDoku;
            const int N = 32; noktaDoku = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, name = "NisanNoktasi" };
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float d = new Vector2(x + 0.5f - N * 0.5f, y + 0.5f - N * 0.5f).magnitude / (N * 0.32f);
                px[y * N + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01((1f - d) * 3f) * 255));
            }
            noktaDoku.SetPixels32(px); noktaDoku.Apply(false, true);
            return noktaDoku;
        }

        static readonly Vector3[] nisanNokta = new Vector3[3];
        void NisanCiz()
        {
            if (nisan == null) return;
            if (nisanGuc < 0.05f) { nisan.positionCount = 0; return; }
            float v = SekmeAzHiz * Mathf.Lerp(0.35f, 1f, nisanGuc), yol = v * v / (2f * SekmeSurtunme); // durana dek gideceği yol
            float y0 = transform.position.y + 0.012f;
            var a = transform.position; a.y = y0;
            int sayi = 2; nisanNokta[0] = a;
            if (IlkEngel(a, nisanYon, yol, out float t, out var n))
            {
                var b = a + nisanYon * t; nisanNokta[1] = b;
                float kalan = Mathf.Min((yol - t) * SekmeKayip, 0.9f); // sekmeden sonrası kısa gösterilir (tahmin ipucu, tam çözüm değil)
                if (kalan > 0.05f) { nisanNokta[2] = b + Vector3.Reflect(nisanYon, n) * kalan; sayi = 3; }
            }
            else nisanNokta[1] = a + nisanYon * yol;
            nisan.positionCount = sayi; nisan.SetPositions(nisanNokta);
            // güç rengi: beyaz → sıcak sarı (turuncu zeminde de seçilir)
            var renk = Color.Lerp(new Color(1f, 1f, 1f, 0.85f), new Color(1f, 0.95f, 0.62f, 1f), nisanGuc);
            nisanMat.SetColor("_BaseColor", renk);
        }

        /// Nişan için ilk engel: mobilya (küre ışını) ya da oda sınırı.
        bool IlkEngel(Vector3 a, Vector3 d, float uz, out float t, out Vector3 n)
        {
            float bt = uz; var bn = Vector3.zero; bool var_ = false;
            var o = transform.position + Vector3.up * 0.1f;
            if (Physics.SphereCast(o, yaricap * 0.8f, d, out var hit, uz, ~0, QueryTriggerInteraction.Ignore)
                && !hit.collider.transform.IsChildOf(transform) && hit.collider.GetComponentInParent<Cocuk>() == null && hit.normal.y < 0.5f)
            { bt = hit.distance; bn = new Vector3(hit.normal.x, 0, hit.normal.z).normalized; var_ = true; }
            void Duvar(float sinirDeger, float konum, float yon, Vector3 normal)
            {
                if (Mathf.Abs(yon) < 1e-4f) return;
                float tt = (sinirDeger - konum) / yon;
                if (tt > 0f && tt < bt) { bt = tt; bn = normal; var_ = true; }
            }
            Duvar(sinir.x + yaricap, a.x, d.x, Vector3.right); Duvar(sinir.y - yaricap, a.x, d.x, Vector3.left);
            Duvar(sinir.z + yaricap, a.z, d.z, Vector3.forward); Duvar(sinir.w - yaricap, a.z, d.z, Vector3.back);
            t = bt; n = bn;
            return var_;
        }

        void SekmeKapat()
        {
            nisanda = kosuyor = false;
            if (nisan != null) nisan.enabled = false;
        }
    }
}
