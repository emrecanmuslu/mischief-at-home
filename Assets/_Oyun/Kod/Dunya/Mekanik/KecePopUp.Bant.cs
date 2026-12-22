using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    // Bantlama A · çapraz iki şerit (mobil test 3, kullanıcı kararı; taslak Tasarim/UI_Taslaklar/tur13/bantlama.html).
    // Pencere kavanozun (ya da kurabiye kutusunun) kapağını canlı yakın kamerayla gösterir (Sil penceresindeki yüz kamerası gibi).
    // Parmak kapağın bir kenarından öbürüne sürür: koli bandı parmağın izinden rulodan açılır (3B şerit ağı, yarı saydam kahve,
    // parlak, kırışık, dişli uç). Bırakınca kirişin %75'i kaplandıysa gerilip yapışır, uçları kapağın yanına kıvrılır; kısa kalırsa
    // ya da kenardan sıyırırsa "fırrt" diye geri sarılır. İki şerit 35°'den çok açıyla çaprazlanınca kapak kapanır. Şeritler kavanozun
    // çocuğudur: pencere kapanınca dünyada bantlı kavanoz görünür. Enum, PopUpTetik ve bölüm verisi değişmez. Kavanoz bulunamazsa
    // eski düz bant penceresi açılır. Update yok: pencerenin kendi Update'i yalnız açıkken çalışır.
    public partial class KecePopUp
    {
        class BantSerit
        {
            public GameObject go; public Mesh mesh; public Vector2[] yol; public Vector2[] once; public Vector2 c0, c1;
            public float t0; public int durum; // 0 çekiliyor, 1 yapışıyor, 2 yapıştı, 3 geri sarılıyor
            public readonly List<Vector4> kir = new(); public int sira;
        }

        const float BantKalk = 0.008f, BantEn = 0.048f, BantEkranG = 700f, BantEkranY = 560f, BantYapisSure = 0.17f, BantKatlaSure = 0.24f, BantGeriSure = 0.33f;
        static readonly Color BantRengi = new(0.46f, 0.29f, 0.13f, 0.80f); // koli bandı kahvesi (ışıkta turuncuya kaçmasın)
        Transform bantHedef, bantModel; Camera bantKam; RenderTexture bantRT; Light bantIsik; TMP_Text baslikYazi;
        Vector3 kapakO, kapakX, kapakZ; float kapakR, kapakEtek, tepeR, tepeYuk;
        Vector2 ekranMerkez = new(0, -10);
        readonly List<BantSerit> seritler = new(); BantSerit cekilen;
        readonly List<Vector2> cekYol = new();
        Vector2 cekBasUI, sonUI; float cekUzUI, sonCirtUz, bantKul, ruloAci, sonEylem; bool bantBasarili;
        RectTransform rulo, uyari, rehberKok, rehberParmak; TMP_Text uyariYazi; float uyariT = -9f;
        readonly List<RectTransform> rehberKesik = new(); readonly List<UnityEngine.UI.Image> hudNokta = new();
        readonly List<(TMP_Text yazi, float t0, Vector2 p)> cirtYazilari = new();
        System.Random bantRng = new(16);

        bool BantYeni => bantHedef != null;

        // ------------------------------------------------------------------ kur
        void BantKur()
        {
            if (!BantHedefBul()) { BantKurEski(); return; }
            var cerceve = Mekanik.Kece("BantCerceve", alan, new Vector2(BantEkranG + 24f, BantEkranY + 24f), new Color(0.36f, 0.27f, 0.20f), 30, true, true);
            cerceve.anchoredPosition = ekranMerkez;
            var mk = new GameObject("BantEkran", typeof(RectTransform), typeof(UnityEngine.UI.RectMask2D)).GetComponent<RectTransform>();
            mk.SetParent(alan, false); mk.sizeDelta = new Vector2(BantEkranG, BantEkranY); mk.anchoredPosition = ekranMerkez;
            var ri = new GameObject("KapakGoruntu", typeof(RectTransform), typeof(UnityEngine.UI.RawImage)).GetComponent<RectTransform>();
            ri.SetParent(mk, false); ri.sizeDelta = new Vector2(BantEkranG, BantEkranY);
            var rim = ri.GetComponent<UnityEngine.UI.RawImage>(); rim.texture = bantRT; rim.raycastTarget = false;

            rehberKok = Mekanik.Duz("Rehber", alan, Vector2.zero, new Color(0, 0, 0, 0));
            for (int i = 0; i < 18; i++) rehberKesik.Add(Mekanik.Duz("Kesik", rehberKok, new Vector2(26, 10), new Color(1f, 1f, 1f, 0.92f)));
            rehberParmak = Mekanik.Kece("Parmak", rehberKok, new Vector2(76, 76), Color.white, 38, false, true);
            Mekanik.Kece("Ic", rehberParmak, new Vector2(34, 34), new Color(0.45f, 0.30f, 0.20f, 0.25f), 17, false, false);

            rulo = Cizim("bant_Rulo") is Sprite br ? Resim("Rulo", alan, br, 240f) : Mekanik.Kece("Rulo", alan, new Vector2(120, 120), new Color(0.62f, 0.42f, 0.22f), 60);
            if (rulo.TryGetComponent<UnityEngine.UI.Image>(out var ri2)) ri2.color = new Color(0.80f, 0.60f, 0.44f); // keçe rulo koli bandı kahvesine
            RuloYerinde();

            uyari = Mekanik.Kece("Uyari", alan, new Vector2(600, 76), Mekanik.KeceKirmizi, 30, true, true);
            uyari.anchoredPosition = ekranMerkez + new Vector2(0, BantEkranY * 0.5f - 56f);
            uyariYazi = Mekanik.Yazi("Yazi", uyari, new Vector2(570, 66), Vector2.zero, 34, Color.white, "");
            uyari.gameObject.SetActive(false);

            // şerit sayacı: iki nokta (yapışan şerit sayısı)
            var hud = Mekanik.Kece("SeritSayac", alan, new Vector2(260, 64), new Color(0.36f, 0.27f, 0.20f), 30, true, false);
            hud.anchoredPosition = new Vector2(0, ekranMerkez.y - BantEkranY * 0.5f - 46f);
            Mekanik.Yazi("Ad", hud, new Vector2(120, 50), new Vector2(-50, 0), 30, Mekanik.KeceKrem, Dil.T("popup.bantSerit", "Şerit"));
            for (int i = 0; i < 2; i++)
            {
                var n = Mekanik.Duz("Nokta" + i, hud, new Vector2(30, 30), new Color(1f, 1f, 1f, 0.25f)); n.anchoredPosition = new Vector2(48 + i * 42, 0);
                var im = n.GetComponent<UnityEngine.UI.Image>(); im.sprite = Daire(); hudNokta.Add(im);
            }
            BantBaslik();
            sonEylem = Time.unscaledTime;
        }

        /// Bantlanacak kap: kavanoz (Seviye 16) ya da kurabiye kutusu (Seviye 40); kapak = "Kapak" adlı model parçası.
        /// bantHedef=kavanoz (2026-12-22, D2-10): yalnız bantlanan eşyanın kendisi (olayEsya, ör. reçel / fındık ezmesi kavanozu)
        /// aranır; öbür bantHedef'lerde yakın kamera yok, keçe çizim açılır (BantKurEski).
        bool BantHedefBul()
        {
            var adaylar = string.IsNullOrEmpty(ayar.bantHedef) ? new[] { "kavanoz", "kurabiye" }
                : ayar.bantHedef == "kavanoz" && !string.IsNullOrEmpty(ayar.hedefKimlik) ? new[] { ayar.hedefKimlik } : System.Array.Empty<string>();
            foreach (var kim in adaylar)
            {
                var e = Etkilesimli.Bul(kim); if (e == null || !e.gameObject.activeInHierarchy) continue;
                MeshRenderer kapak = null, tepe = null;
                foreach (var r in e.GetComponentsInChildren<MeshRenderer>())
                    if (r.name == "Kapak") kapak = r; else if (r.name == "Tepe") tepe = r;
                if (kapak == null) continue;
                bantHedef = e.transform; bantModel = kapak.transform.parent;
                var b = kapak.bounds;
                kapakR = Mathf.Max(b.extents.x, b.extents.z); kapakEtek = Mathf.Min(0.032f, b.size.y * 0.75f);
                tepeR = tepe != null ? Mathf.Max(tepe.bounds.extents.x, tepe.bounds.extents.z) : 0f;

                // kapağın üstündeki kabartmalar (kurabiye kutusunun kurabiye resimleri): bant onların üstünden geçer
                float ust = b.max.y;
                foreach (var r in e.GetComponentsInChildren<MeshRenderer>())
                {
                    if (r == kapak || r == tepe) continue; var rb = r.bounds;
                    if (rb.min.y > b.max.y - 0.006f && rb.max.y < b.max.y + 0.012f && new Vector2(rb.center.x - b.center.x, rb.center.z - b.center.z).magnitude < kapakR) ust = Mathf.Max(ust, rb.max.y);
                }
                kapakO = new Vector3(b.center.x, ust, b.center.z);
                tepeYuk = tepe != null ? Mathf.Max(0f, tepe.bounds.max.y - ust) : 0f;
                var ana = Mekanik.Kamera;
                var ileri = ana != null ? Vector3.ProjectOnPlane(ana.transform.forward, Vector3.up) : Vector3.forward;
                if (ileri.sqrMagnitude < 0.01f) ileri = Vector3.forward;
                kapakZ = ileri.normalized; kapakX = Vector3.Cross(Vector3.up, kapakZ);
                // kabın boyu (gövdenin bir kısmı da görünsün)
                var tum = b; foreach (var r in e.GetComponentsInChildren<MeshRenderer>()) tum.Encapsulate(r.bounds);
                float boy = Mathf.Max(0.05f, tum.size.y);
                BantKameraKur(boy);
                return true;
            }
            return false;
        }

        void BantKameraKur(float boy)
        {
            bantRT = new RenderTexture((int)BantEkranG, (int)BantEkranY, 16, RenderTextureFormat.ARGB32) { antiAliasing = 2, name = "BantYakin" }; bantRT.Create();
            bantKam = new GameObject("BantKamerasi").AddComponent<Camera>();
            bantKam.targetTexture = bantRT; bantKam.fieldOfView = 30f; bantKam.depth = -50;
            const float yukselis = 50f;
            float tanY = Mathf.Tan(15f * Mathf.Deg2Rad), tanX = tanY * BantEkranG / BantEkranY;
            float d = (2f * kapakR / 0.50f) / (2f * tanX); // kapak pencerenin yarısı: kenarları ve kabın gövdesi de görünsün
            var bak = kapakO - Vector3.up * Mathf.Min(boy * 0.3f, kapakR * 0.9f);
            var yon = -kapakZ * Mathf.Cos(yukselis * Mathf.Deg2Rad) + Vector3.up * Mathf.Sin(yukselis * Mathf.Deg2Rad);
            bantKam.transform.SetPositionAndRotation(bak + yon * d, Quaternion.LookRotation(-yon, Vector3.up));
            bantKam.nearClipPlane = Mathf.Max(0.03f, d - kapakR * 2.2f); bantKam.farClipPlane = d + 6f;
            bantIsik = new GameObject("BantIsigi").AddComponent<Light>(); bantIsik.type = LightType.Point; bantIsik.range = d * 2.5f; bantIsik.intensity = 0.3f;
            bantIsik.color = new Color(1f, 0.95f, 0.88f); bantIsik.shadows = LightShadows.None;
            bantIsik.transform.position = bantKam.transform.position + Vector3.up * 0.15f + kapakX * 0.12f;
        }

        void BantBaslik()
        {
            if (baslikYazi == null) return;
            baslikYazi.text = YapisanSayisi() == 0 ? Dil.T("popup.bantA", "Bandı kapağın bir kenarından öbür kenarına çek!")
                : Dil.T("popup.bantB", "Şimdi çapraz bir şerit daha!");
        }

        int YapisanSayisi() { int n = 0; foreach (var s in seritler) if (s.durum == 1 || s.durum == 2) n++; return n; }

        // ------------------------------------------------------------------ koordinatlar
        Vector3 KapakDunya(Vector2 q, float h) => kapakO + kapakX * q.x + kapakZ * q.y + Vector3.up * h;

        Vector2 KapakUI(Vector2 q, float h = 0f)
        {
            var v = bantKam.WorldToViewportPoint(KapakDunya(q, h));
            return ekranMerkez + new Vector2((v.x - 0.5f) * BantEkranG, (v.y - 0.5f) * BantEkranY);
        }

        bool UIKapak(Vector2 ui, out Vector2 q)
        {
            q = Vector2.zero;
            var v = (ui - ekranMerkez); var vp = new Vector3(v.x / BantEkranG + 0.5f, v.y / BantEkranY + 0.5f, 0);
            var ray = bantKam.ViewportPointToRay(vp);
            if (Mathf.Abs(ray.direction.y) < 1e-4f) return false;
            float t = (kapakO.y - ray.origin.y) / ray.direction.y; if (t <= 0f) return false;
            var p = ray.origin + ray.direction * t - kapakO;
            q = new Vector2(Vector3.Dot(p, kapakX), Vector3.Dot(p, kapakZ));
            return true;
        }

        /// Doğru P + s·d (|d| = 1) ile kapak çemberinin kesiştiği s aralığı.
        bool Kiris(Vector2 p, Vector2 d, out float s0, out float s1)
        {
            float b = Vector2.Dot(p, d), c = p.sqrMagnitude - kapakR * kapakR, D = b * b - c;
            s0 = s1 = 0f; if (D < 0f) return false;
            float k = Mathf.Sqrt(D); s0 = -b - k; s1 = -b + k; return true;
        }

        // ------------------------------------------------------------------ giriş
        void BantBasti(Vector2 y)
        {
            if (!BantYeni || bantBasarili) return;
            if (Time.unscaledTime < sonEylem || cekilen != null) return;
            if (!UIKapak(y, out var q) || q.magnitude > kapakR * 1.4f)
            {
                BantUyari(Dil.T("popup.bantBasla", "Kapağın kenarından başla!")); Titresim.Cal(Titresim.Tur.Uyari); return;
            }
            cekilen = new BantSerit { durum = 0, sira = seritler.Count };
            cekilen.go = new GameObject("KoliBandiSerit"); cekilen.go.transform.SetParent(bantHedef, false);
            cekilen.mesh = new Mesh { name = "KoliBandiSerit" }; cekilen.mesh.MarkDynamic();
            cekilen.go.AddComponent<MeshFilter>().sharedMesh = cekilen.mesh;
            var mr = cekilen.go.AddComponent<MeshRenderer>(); mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var ay = ArayuzAyarlari.Ornek; if (ay != null && ay.plastikSaydam != null) { mr.sharedMaterial = ay.plastikSaydam; Parca.Boya(mr, BantRengi); }
            cekYol.Clear(); cekYol.Add(q); cekBasUI = sonUI = y; cekUzUI = 0f; sonCirtUz = 0f;
            Titresim.Cal(Titresim.Tur.Secim); Ses.Cal(Ses.Tur.Tik, 0.6f, 1.2f);
        }

        void BantSurukle(Vector2 y)
        {
            if (cekilen == null) return;
            float m = (y - sonUI).magnitude; if (m < 5f) return;
            if (!UIKapak(y, out var q)) return;
            float dq = (q - cekYol[cekYol.Count - 1]).magnitude;
            cekYol.Add(q); cekUzUI += m; bantKul += dq; ruloAci -= m * 0.9f; sonUI = y;
            if (cekUzUI - sonCirtUz > 75f)
            {
                sonCirtUz = cekUzUI;
                float hiz = Mathf.Clamp(m / Mathf.Max(0.004f, Time.unscaledDeltaTime) / 1400f, 0f, 1f);
                Ses.Cal(Ses.Tur.BantCirt, 0.55f + 0.3f * hiz, 0.85f + 0.4f * hiz + (float)bantRng.NextDouble() * 0.06f);
                Titresim.Cal(Titresim.Tur.Hafif, 0.45f);
                if (bantRng.NextDouble() < 0.6) CirtYazisi(y + new Vector2(80f + (float)bantRng.NextDouble() * 40f, 90f + (float)bantRng.NextDouble() * 40f));
            }
        }

        void BantBirakti()
        {
            var s = cekilen; if (s == null) return;
            cekilen = null;
            var yol = Yumusat(cekYol);
            Vector2 P = cekYol[0], E = cekYol[cekYol.Count - 1];
            float L = (E - P).magnitude; bool tamam = false; string neden = "kisa"; Vector2 d = Vector2.right; float k0 = 0, k1 = 0;
            if (L > kapakR * 0.15f)
            {
                d = (E - P) / L;
                if (Kiris(P, d, out k0, out k1))
                {
                    float kap = (Mathf.Min(L, k1) - Mathf.Max(0f, k0)) / Mathf.Max(1e-4f, k1 - k0);
                    float uzak = Mathf.Abs(P.x * d.y - P.y * d.x) / kapakR;
                    if (uzak > 0.62f) neden = "kenar"; else if (kap >= 0.75f) tamam = true;
                }
            }
            if (tamam)
            {
                // kırışık sayısı parmağın yana sapmasıyla artar (titreyen el kırışık iz bırakır)
                var n = new Vector2(-d.y, d.x); float sap = 0f; foreach (var p in cekYol) sap = Mathf.Max(sap, Mathf.Abs(Vector2.Dot(p - P, n)));
                int nk = Mathf.Clamp(2 + Mathf.RoundToInt(sap / (kapakR * 0.09f)), 2, 7);
                for (int i = 0; i < nk; i++)
                    s.kir.Add(new Vector4(0.08f + (float)bantRng.NextDouble() * 0.84f, bantRng.NextDouble() < 0.5 ? -1f : 1f, 0.45f + (float)bantRng.NextDouble() * 0.7f, 0.55f + (float)bantRng.NextDouble() * 0.45f));
                s.c0 = P + d * k0; s.c1 = P + d * k1; s.once = Ornekle(yol, 49); s.durum = 1; s.t0 = Time.unscaledTime; seritler.Add(s);
                sonEylem = Time.unscaledTime + 0.43f;
                Titresim.Cal(Titresim.Tur.Orta); Ses.Cal(Ses.Tur.BantYapis, 0.9f, 0.95f + (float)bantRng.NextDouble() * 0.1f);
                bool capraz = false;
                foreach (var o in seritler)
                {
                    if (o == s || o.durum == 3) continue;
                    float a = Mathf.Acos(Mathf.Clamp01(Mathf.Abs(Vector2.Dot((o.c1 - o.c0).normalized, d)))) * Mathf.Rad2Deg;
                    if (a >= 35f) capraz = true;
                }
                HudGuncelle(capraz);
                if (capraz) { bantBasarili = true; Tween.Delay(this, 0.7f, p => p.BantBitti(), useUnscaledTime: true); }
                else if (YapisanSayisi() > 1) BantUyari(Dil.T("popup.bantYan", "Yan yana kaldı: çapraz at!"), new Color(0.88f, 0.64f, 0.25f));
                BantBaslik();
            }
            else
            {
                s.once = Ornekle(yol, 49); s.durum = 3; s.t0 = Time.unscaledTime; seritler.Add(s);
                bantKul = Mathf.Max(0f, bantKul - Yuzunluk(cekYol));
                sonEylem = Time.unscaledTime + 0.42f;
                Titresim.Cal(Titresim.Tur.Hafif); Ses.Cal(Ses.Tur.BantGeri, 0.8f, 1f);
                BantUyari(neden == "kenar" ? Dil.T("popup.bantKenar", "Kapağın ortasından geçir!") : Dil.T("popup.bantKisa", "Kısa kaldı! Kenardan kenara çek."));
            }
        }

        Vector2[] DuzYol(BantSerit s)
        {
            var d = (s.c1 - s.c0).normalized; var duz = new Vector2[49];
            for (int j = 0; j < 49; j++) duz[j] = Vector2.Lerp(s.c0 - d * kapakEtek, s.c1 + d * kapakEtek, j / 48f);
            return duz;
        }

        /// Yapışmakta olan şeridi son biçimine oturtur (pencere kapanırken: uzun bir kare canlandırmayı atlatsa da kapakta tam şerit kalsın).
        void SeritBitir(BantSerit s) { if (s.durum != 1 || bantHedef == null || s.go == null) return; SeritKur(s, DuzYol(s), 0f, 1f, s.sira); s.durum = 2; }

        void BantBitti()
        {
            foreach (var s in seritler) SeritBitir(s);
            // "kapak denemesi": kavanoz tok bir sallanır (görünen model; fizik gövdesi değil)
            if (bantModel != null) Tween.ShakeLocalRotation(bantModel, new Vector3(0, 0, 5f), 0.45f, 9, useUnscaledTime: true);
            Basardi();
        }

        // ------------------------------------------------------------------ her kare (pencerenin Update'inden)
        void BantKare()
        {
            if (!BantYeni) return;
            float t = Time.unscaledTime;
            if (cekilen != null && cekYol.Count > 1) SeritKur(cekilen, Ornekle(Yumusat(cekYol), 49), BantKalk, 0f, cekilen.sira);
            else if (cekilen != null) cekilen.mesh.Clear();
            for (int i = seritler.Count - 1; i >= 0; i--)
            {
                var s = seritler[i];
                if (s.durum == 1)
                {
                    float k = Mathf.Clamp01((t - s.t0) / BantYapisSure), f = Mathf.Clamp01((t - s.t0 - BantYapisSure) / BantKatlaSure);
                    float e = 1f - Mathf.Pow(1f - k, 3f), ef = 1f - Mathf.Pow(1f - f, 3f);
                    var duz = DuzYol(s); var yol = new Vector2[49];
                    for (int j = 0; j < 49; j++) yol[j] = Vector2.Lerp(s.once[j], duz[j], e);
                    SeritKur(s, yol, BantKalk * (1f - e), ef, s.sira);
                    if (f >= 1f) s.durum = 2;
                }
                else if (s.durum == 3)
                {
                    float k = Mathf.Clamp01((t - s.t0) / BantGeriSure); k = k < 0.5f ? 4f * k * k * k : 1f - Mathf.Pow(-2f * k + 2f, 3f) / 2f;
                    if (k >= 0.999f) { Destroy(s.go); Destroy(s.mesh); seritler.RemoveAt(i); continue; }
                    SeritKur(s, AltYol(s.once, k, 1f, 49), BantKalk, 0f, s.sira);
                }
            }
            // rulo: çekerken parmağın ucunda döner ve incelir; boşta tezgâhta (pencerenin sağ alt köşesi)
            float kalan = Mathf.Clamp(1f - bantKul / 1.0f, 0.3f, 1f);
            rulo.localScale = Vector3.one * (0.62f + 0.38f * kalan);
            if (cekilen != null)
            {
                var yon = (sonUI - cekBasUI); var u = yon.sqrMagnitude > 1f ? yon.normalized : Vector2.right;
                // rulo şeridin ucunda (parmak bandı rulonun hemen önünden tutar)
                rulo.anchoredPosition = KapakUI(cekYol[cekYol.Count - 1], BantKalk + 0.0016f) + u * 34f; rulo.localEulerAngles = new Vector3(0, 0, ruloAci);
            }
            else RuloYerinde();
            // uyarı yazısı 1,6 sn kalır, yavaşça söner
            if (uyari.gameObject.activeSelf)
            {
                float a = 1f - Mathf.Clamp01((t - uyariT - 1.6f) / 0.35f);
                uyari.localScale = Vector3.one * Mathf.Lerp(0.85f, 1f, Mathf.Clamp01((t - uyariT) / 0.12f));
                foreach (var g in uyari.GetComponentsInChildren<UnityEngine.UI.Graphic>()) { var c = g.color; c.a = a; g.color = c; }
                if (a <= 0f) uyari.gameObject.SetActive(false);
            }
            for (int i = cirtYazilari.Count - 1; i >= 0; i--)
            {
                var (yazi, t0, p) = cirtYazilari[i]; float k = (t - t0) / 0.55f;
                if (k >= 1f) { Destroy(yazi.gameObject); cirtYazilari.RemoveAt(i); continue; }
                yazi.rectTransform.anchoredPosition = p + new Vector2(0, 40f * k); var c = yazi.color; c.a = 1f - k * k; yazi.color = c;
            }
            RehberCiz(t);
        }

        void RuloYerinde()
        {
            rulo.anchoredPosition = ekranMerkez + new Vector2(BantEkranG * 0.37f, -BantEkranY * 0.34f);
            rulo.localEulerAngles = new Vector3(0, 0, ruloAci);
        }

        /// Hayalet yol: kesik çizgi ve kayan parmak (okumadan anlaşılsın). İlk şeritte çapraz, sonra ilkine dik yön.
        void RehberCiz(float t)
        {
            bool goster = cekilen == null && !bantBasarili && t > sonEylem + 0.35f && !kapaniyor;
            foreach (var s in seritler) if (s.durum != 2) goster = false;
            rehberKok.gameObject.SetActive(goster);
            if (!goster) return;
            Vector2 a, b;
            BantSerit ilk = null; foreach (var s in seritler) if (s.durum == 2) { ilk = s; break; }
            if (ilk == null) { a = new Vector2(Mathf.Cos(-145f * Mathf.Deg2Rad), -Mathf.Sin(-145f * Mathf.Deg2Rad)); b = -a; }
            else { var d = (ilk.c1 - ilk.c0).normalized; a = new Vector2(-d.y, d.x); if (a.y < 0f) a = -a; b = -a; }
            Vector2 ua = KapakUI(a * kapakR * 1.08f), ub = KapakUI(b * kapakR * 1.08f), yon = (ub - ua).normalized;
            float L = (ub - ua).magnitude, aci = Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg, kay = (t * 60f) % 44f;
            for (int i = 0; i < rehberKesik.Count; i++)
            {
                float s = i * 44f + kay; var r = rehberKesik[i];
                r.gameObject.SetActive(s < L - 10f); r.anchoredPosition = ua + yon * s; r.localEulerAngles = new Vector3(0, 0, aci);
            }
            float k = (t % 1.7f) / 1.7f, pk = Mathf.Clamp01((k - 0.1f) / 0.7f); pk = pk < 0.5f ? 4f * pk * pk * pk : 1f - Mathf.Pow(-2f * pk + 2f, 3f) / 2f;
            rehberParmak.anchoredPosition = Vector2.Lerp(ua, ub, pk);
            float al = k < 0.08f ? k / 0.08f : k > 0.85f ? (1f - k) / 0.15f : 1f;
            foreach (var g in rehberParmak.GetComponentsInChildren<UnityEngine.UI.Graphic>()) { var c = g.color; c.a = al * (g.transform == rehberParmak ? 1f : 0.25f); g.color = c; }
        }

        void BantUyari(string yazi, Color? renk = null)
        {
            uyari.gameObject.SetActive(true); uyariT = Time.unscaledTime; uyariYazi.text = yazi;
            var kece = uyari.GetComponent<Kece>(); if (kece != null) kece.RenkAyarla(renk ?? Mekanik.KeceKirmizi);
        }

        void CirtYazisi(Vector2 p)
        {
            var y = Mekanik.Yazi("Cirt", alan, new Vector2(170, 60), p, 38, Mekanik.KeceKahve, Dil.T("popup.cirt", "cırrt"));
            y.rectTransform.localEulerAngles = new Vector3(0, 0, -12f + (float)bantRng.NextDouble() * 24f);
            cirtYazilari.Add((y, Time.unscaledTime, p));
        }

        void HudGuncelle(bool capraz)
        {
            int n = Mathf.Min(2, YapisanSayisi());
            for (int i = 0; i < hudNokta.Count; i++) hudNokta[i].color = i < n ? Mekanik.KeceSari : new Color(1f, 1f, 1f, 0.25f);
            if (n > 0) Mekanik.Durt(hudNokta[n - 1].transform, 0.4f, 0.3f, 6);
        }

        // ------------------------------------------------------------------ şerit ağı
        float KapakYuk(float r)
        {
            if (tepeR <= 0f || tepeYuk <= 0f) return 0f;
            float ic = tepeR, dis = tepeR + 0.014f;
            if (r <= ic) return tepeYuk * Mathf.Sqrt(Mathf.Max(0f, 1f - (r / ic) * (r / ic) * 0.35f));
            if (r >= dis) return 0f;
            float k = (r - ic) / (dis - ic); return tepeYuk * 0.8f * (1f - k * k * (3f - 2f * k));
        }

        /// Şeridi yol boyunca kurar: kalk = uçtaki kalkma (parmak bandı havada tutuyor), katla 0..1 = kapak kenarından aşağı kıvrılma.
        void SeritKur(BantSerit s, Vector2[] yol, float kalk, float katla, int sira)
        {
            const int M = 9; int N = yol.Length;
            var v = new Vector3[N * M]; var uv = new Vector2[N * M];
            float uz = 0f; var birikim = new float[N];
            for (int i = 1; i < N; i++) { uz += (yol[i] - yol[i - 1]).magnitude; birikim[i] = uz; }
            float tavan = 0.0016f + sira * 0.0006f;
            for (int i = 0; i < N; i++)
            {
                var tg = (yol[Mathf.Min(N - 1, i + 1)] - yol[Mathf.Max(0, i - 1)]); tg = tg.sqrMagnitude > 1e-10f ? tg.normalized : Vector2.right;
                var n = new Vector2(-tg.y, tg.x); float sv = uz > 0f ? birikim[i] / uz : 0f;
                for (int j = 0; j < M; j++)
                {
                    float u = j / (float)(M - 1) * 2f - 1f;
                    var q = yol[i] + n * (u * BantEn * 0.5f);
                    if (i == 0 || i == N - 1) q += tg * ((i == 0 ? 1f : -1f) * (j % 2 == 0 ? 0f : 0.0032f)); // dişli kesik uç
                    float h = tavan + KapakYuk(q.magnitude) + kalk * sv;
                    // kırışıklar: kenardan çapraz giden ince sırtlar (gölgelenme için hafif yükselti)
                    foreach (var kk in s.kir)
                    {
                        float a0 = kk.x * uz; var p0 = new Vector2(a0, kk.y * BantEn * 0.5f);
                        var dr = new Vector2(Mathf.Sin(kk.z) * (kk.y > 0 ? 1f : -1f), -kk.y * Mathf.Cos(kk.z)).normalized;
                        var pv = new Vector2(birikim[i], u * BantEn * 0.5f) - p0;
                        float pr = Mathf.Clamp(Vector2.Dot(pv, dr), 0f, BantEn * 0.7f), dd = (pv - dr * pr).magnitude;
                        h += kk.w * 0.0009f * Mathf.Exp(-(dd / 0.0022f) * (dd / 0.0022f));
                    }
                    float r = q.magnitude;
                    Vector3 w;
                    if (katla > 0f && r > kapakR)
                    {
                        var kenar = q / r * (kapakR + 0.0012f + sira * 0.0004f);
                        float in_ = Mathf.Min(r - kapakR, kapakEtek);
                        w = KapakDunya(Vector2.Lerp(q, kenar, katla), Mathf.Lerp(h, tavan - in_, katla));
                    }
                    else w = KapakDunya(q, h);
                    v[i * M + j] = bantHedef.InverseTransformPoint(w); uv[i * M + j] = new Vector2(sv, (u + 1f) * 0.5f);
                }
            }
            var tr = new int[(N - 1) * (M - 1) * 6]; int z = 0;
            for (int i = 0; i < N - 1; i++)
                for (int j = 0; j < M - 1; j++)
                {
                    int a = i * M + j, b = a + 1, c = a + M, d = c + 1;
                    tr[z++] = a; tr[z++] = b; tr[z++] = c; tr[z++] = b; tr[z++] = d; tr[z++] = c;
                }
            var m = s.mesh; m.Clear(); m.vertices = v; m.uv = uv; m.triangles = tr; m.RecalculateNormals(); m.RecalculateBounds();
        }

        static List<Vector2> Yumusat(List<Vector2> p)
        {
            var r = new List<Vector2>(p);
            for (int k = 0; k < 2 && r.Count >= 3; k++)
            {
                var q = new List<Vector2> { r[0] };
                for (int i = 0; i < r.Count - 1; i++) { q.Add(Vector2.Lerp(r[i], r[i + 1], 0.25f)); q.Add(Vector2.Lerp(r[i], r[i + 1], 0.75f)); }
                q.Add(r[r.Count - 1]); r = q;
            }
            return r;
        }

        static float Yuzunluk(IList<Vector2> p) { float L = 0f; for (int i = 1; i < p.Count; i++) L += (p[i] - p[i - 1]).magnitude; return L; }

        static Vector2 YolNokta(IList<Vector2> p, float s)
        {
            float L = Yuzunluk(p), h = L * Mathf.Clamp01(s), acc = 0f;
            for (int i = 1; i < p.Count; i++)
            {
                float sl = (p[i] - p[i - 1]).magnitude;
                if (acc + sl >= h || i == p.Count - 1) return Vector2.Lerp(p[i - 1], p[i], sl > 0f ? Mathf.Clamp01((h - acc) / sl) : 0f);
                acc += sl;
            }
            return p[0];
        }

        static Vector2[] Ornekle(IList<Vector2> p, int n) { var r = new Vector2[n]; for (int i = 0; i < n; i++) r[i] = YolNokta(p, i / (float)(n - 1)); return r; }
        static Vector2[] AltYol(IList<Vector2> p, float s0, float s1, int n) { var r = new Vector2[n]; for (int i = 0; i < n; i++) r[i] = YolNokta(p, Mathf.Lerp(s0, s1, i / (float)(n - 1))); return r; }

        /// Kamera, ışık ve doku kaldırılır; pencere başarısız/vazgeçilmiş kapandıysa kapaktaki şeritler de silinir.
        void BantTemizle()
        {
            if (bantKam != null) Destroy(bantKam.gameObject);
            if (bantIsik != null) Destroy(bantIsik.gameObject);
            if (bantRT != null) { bantRT.Release(); Destroy(bantRT); }
            bantKam = null; bantIsik = null; bantRT = null;
            foreach (var d in damlalar) if (d != null) Tween.StopAll(d); // hortum damlalarının döngülü tween'leri
            damlalar.Clear();
            if (cekilen != null) seritler.Add(cekilen);
            cekilen = null;
            foreach (var s in seritler)
            {
                if (bantBasarili && s.durum != 3 && s.durum != 0) { SeritBitir(s); continue; }
                if (s.go != null) Destroy(s.go); if (s.mesh != null) Destroy(s.mesh);
            }
            seritler.Clear();
        }

        // ------------------------------------------------------------------ eski düz bant (kap bulunamazsa)
        // Hedef görseli (2026-12-22, D2-10): bantHedef verilmişse şeridin altına keçe hedef çizilir (kavanoz, hortum, kutu, robot) ve
        // şerit hedefin üstüne oturacak boyda olur; anahtar yoksa çizim yok, şerit eski (Sol..Sag, y -20).
        float bantSol = Sol, bantSag = Sag, bantY = -20f;
        readonly List<RectTransform> damlalar = new(); bool sizinti;

        void BantKurEski()
        {
            BantHedefCiz();
            for (float x = bantSol; x <= bantSag; x += 40f) { var r = Mekanik.Duz("Kesik", alan, new Vector2(22, 6), Color.white); r.anchoredPosition = new Vector2(x, bantY); kesikler.Add(r); }
            bantSerit = Mekanik.Duz("Bant", alan, new Vector2(0, 70), new Color(BantRengi.r, BantRengi.g, BantRengi.b, 0.85f));
            bantSerit.pivot = new Vector2(0, 0.5f); bantSerit.anchoredPosition = new Vector2(bantSol, bantY);
            if (Cizim("bant_Rulo") is Sprite br) makas = Resim("Rulo", alan, br, 190f);
            else
            {
                makas = Mekanik.Kece("Rulo", alan, new Vector2(120, 120), new Color(0.62f, 0.42f, 0.22f), 60);
                Mekanik.Kece("Gobek", makas, new Vector2(56, 56), Mekanik.KeceKrem, 28, false, false);
            }
            makas.anchoredPosition = new Vector2(bantSol, bantY);
            ilerleme = bantSol;
        }

        void Bantla(Vector2 y)
        {
            if (BantYeni) { BantSurukle(y); return; }
            if (y.x <= ilerleme || y.x > ilerleme + 160f || Mathf.Abs(y.y - bantY) > 120f) return;
            ilerleme = Mathf.Min(y.x, bantSag);
            bantSerit.sizeDelta = new Vector2(ilerleme - bantSol, 70f);
            makas.anchoredPosition = new Vector2(ilerleme, bantY); makas.localEulerAngles = new Vector3(0, 0, -ilerleme);
            float t = Time.unscaledTime;
            if (t - sonSes > 0.12f) { sonSes = t; Ses.Cal(Ses.Tur.BantCirt, 0.6f, 1.0f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
            if (sizinti && ilerleme > 40f) SizintiDurdur();
            if (ilerleme >= bantSag - 4f) Basardi();
        }

        /// Şeridin altındaki keçe hedef (dil bağımsız, yazısız). Sınırlar çizimden önce ayarlanır.
        void BantHedefCiz()
        {
            switch (ayar.bantHedef)
            {
                case "kavanoz": bantSol = -320f; bantSag = 320f; KavanozCiz(); break;
                case "hortum": bantSol = -170f; bantSag = 170f; HortumCiz(); break;
                case "kutu": KutuCiz(); break;
                case "robot": bantSol = -215f; bantSag = 215f; RobotCiz(); break;
            }
        }

        /// Kavanoz (önden): cam gövde, koyu kırmızı-kahve içerik (reçel de ezme de olur), yazısız etiket; şerit kapağın üstünden geçer.
        void KavanozCiz()
        {
            var cam = new Color(0.78f, 0.86f, 0.84f, 0.92f); var kirmizi = new Color(0.82f, 0.30f, 0.25f);
            var govde = Mekanik.Kece("KavanozGovde", alan, new Vector2(540, 250), cam, 60); govde.anchoredPosition = new Vector2(0, -200);
            Mekanik.Kece("Ic", govde, new Vector2(500, 196), new Color(0.55f, 0.27f, 0.20f), 50, false, false).anchoredPosition = new Vector2(0, -12);
            var et = Mekanik.Kece("Etiket", govde, new Vector2(250, 110), Mekanik.KeceKrem, 16, true, false); et.anchoredPosition = new Vector2(0, -4);
            for (int s = -1; s <= 1; s += 2) Mekanik.Duz("Kurdele", et, new Vector2(230, 10), kirmizi).anchoredPosition = new Vector2(0, s * 32);
            Nokta("Damga", et, Vector2.zero, 40f, new Color(0.55f, 0.27f, 0.20f));
            Mekanik.Duz("Parilti", govde, new Vector2(22, 170), new Color(1f, 1f, 1f, 0.35f)).anchoredPosition = new Vector2(-226, 0);
            Mekanik.Duz("Boyun", alan, new Vector2(500, 36), new Color(0.70f, 0.80f, 0.78f, 0.92f)).anchoredPosition = new Vector2(0, bantY - 60f);
            var kapak = Mekanik.Kece("Kapak", alan, new Vector2(600, 100), kirmizi, 26); kapak.anchoredPosition = new Vector2(0, bantY);
            for (int i = 0; i < 7; i++) Mekanik.Duz("Tirtik", kapak, new Vector2(8, 72), new Color(0.70f, 0.24f, 0.20f)).anchoredPosition = new Vector2(-240 + i * 80, 0);
            Mekanik.Kece("Tepe", kapak, new Vector2(560, 22), new Color(0.88f, 0.40f, 0.32f), 11, false, false).anchoredPosition = new Vector2(0, 36);
        }

        /// Bahçe hortumu: yatay yeşil hortum, ortada yırtık delik; delikten su fışkırır ve damlar (döngülü tween, Update yok).
        /// Şerit deliği kapatınca sızıntı durur.
        void HortumCiz()
        {
            var yesil = new Color(0.36f, 0.52f, 0.32f); var koyu = new Color(0.18f, 0.26f, 0.16f); var su = new Color(0.46f, 0.66f, 0.84f);
            var hortum = Mekanik.Kece("Hortum", alan, new Vector2(700, 96), yesil, 48); hortum.anchoredPosition = new Vector2(-20, bantY);
            Mekanik.Duz("Parilti", hortum, new Vector2(640, 12), new Color(0.48f, 0.64f, 0.42f)).anchoredPosition = new Vector2(0, 24);
            Mekanik.Kece("Rakor", alan, new Vector2(70, 116), new Color(0.76f, 0.62f, 0.36f), 14).anchoredPosition = new Vector2(340, bantY);
            Mekanik.Kece("Uc", alan, new Vector2(40, 70), new Color(0.66f, 0.52f, 0.30f), 10, false, false).anchoredPosition = new Vector2(388, bantY);
            var delik = Mekanik.Kece("Delik", alan, new Vector2(64, 30), koyu, 15, false, false); delik.anchoredPosition = new Vector2(0, bantY - 2f); delik.localEulerAngles = new Vector3(0, 0, 8f);
            for (int s = -1; s <= 1; s += 2) { var y = Mekanik.Duz("Yirtik", alan, new Vector2(4, 22), koyu); y.anchoredPosition = new Vector2(s * 38f, bantY + 4f); y.localEulerAngles = new Vector3(0, 0, s * 60f); }
            sizinti = true; damlalar.Clear();
            damlalar.Add(Nokta("Fiskirma", alan, new Vector2(-16, bantY + 44f), 14f, su));
            damlalar.Add(Nokta("Fiskirma", alan, new Vector2(12, bantY + 60f), 10f, su));
            for (int i = 0; i < 3; i++)
            {
                var d = Mekanik.Duz("Damla", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); d.anchoredPosition = new Vector2(-14f + i * 14f, bantY - 34f);
                Nokta("Yuvarlak", d, Vector2.zero, 20f, su);
                var uc = Mekanik.Duz("Uc", d, new Vector2(14, 14), su); uc.anchoredPosition = new Vector2(0, 7); uc.localEulerAngles = new Vector3(0, 0, 45f);
                Tween.UIAnchoredPositionY(d, bantY - 34f, bantY - 290f, 0.75f, Ease.InQuad, -1, CycleMode.Restart, i * 0.25f, useUnscaledTime: true);
                damlalar.Add(d);
            }
        }

        void SizintiDurdur()
        {
            sizinti = false;
            foreach (var d in damlalar) if (d != null) { Tween.StopAll(d); d.gameObject.SetActive(false); }
            Ses.Cal(Ses.Tur.Tik, 0.5f, 0.8f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
        }

        /// Karton kutu (eski kurabiye kutusunun yazısız hâli): kapak eki şeridin altında, yanlarda "bu yüz yukarı" okları.
        void KutuCiz()
        {
            var kutu = Mekanik.Kece("Kutu", alan, new Vector2(640, 360), new Color(0.80f, 0.60f, 0.38f), 24); kutu.anchoredPosition = new Vector2(0, -60);
            var ek = Mekanik.Duz("Ek", kutu, new Vector2(640, 8), new Color(0.55f, 0.38f, 0.22f)); ek.anchoredPosition = new Vector2(0, 40);
            Mekanik.Duz("Kivrim", kutu, new Vector2(600, 5), new Color(0.70f, 0.50f, 0.30f)).anchoredPosition = new Vector2(0, 140);
            var okRenk = new Color(0.50f, 0.34f, 0.20f);
            for (int s = -1; s <= 1; s += 2)
            {
                var ok = Mekanik.Duz("Ok", kutu, new Vector2(10, 10), new Color(0, 0, 0, 0)); ok.anchoredPosition = new Vector2(s * 220f, -110f);
                Mekanik.Duz("Sap", ok, new Vector2(12, 56), okRenk).anchoredPosition = new Vector2(0, 12);
                for (int k = -1; k <= 1; k += 2) { var b = Mekanik.Duz("Kanat", ok, new Vector2(12, 31), okRenk); b.anchoredPosition = new Vector2(k * 10f, 34f); b.localEulerAngles = new Vector3(0, 0, -k * 40f); }
            }
        }

        /// Kurmalı teneke robot (önden): kafa, gözler, anten, göğüs düğmeleri; sol kolu gevşek sarkık. Şerit göğsün ve kolların üstünden.
        void RobotCiz()
        {
            Color teneke = new(0.58f, 0.64f, 0.68f), koyuT = new(0.42f, 0.48f, 0.54f), koyu = new(0.25f, 0.22f, 0.22f);
            for (int s = -1; s <= 1; s += 2)
            {
                Mekanik.Kece("Bacak", alan, new Vector2(70, 100), koyuT, 16).anchoredPosition = new Vector2(s * 70, -205);
                Mekanik.Kece("Ayak", alan, new Vector2(96, 36), koyu, 14).anchoredPosition = new Vector2(s * 76, -262);
                var kol = Mekanik.Kece("Kol", alan, new Vector2(58, 190), teneke, 26); kol.pivot = new Vector2(0.5f, 1f); kol.anchoredPosition = new Vector2(s * 172, 60);
                if (s < 0) kol.localEulerAngles = new Vector3(0, 0, -16f); // gevşek kol
                Nokta("El", kol, new Vector2(0, -95), 50f, koyuT);
            }
            var govde = Mekanik.Kece("Govde", alan, new Vector2(280, 230), teneke, 30); govde.anchoredPosition = new Vector2(0, -40);
            var gogus = Mekanik.Kece("Gogus", govde, new Vector2(170, 90), koyuT, 16, false, false); gogus.anchoredPosition = new Vector2(0, 10);
            Nokta("Dugme", gogus, new Vector2(-45, 0), 26f, new Color(0.80f, 0.36f, 0.30f));
            Nokta("Dugme2", gogus, Vector2.zero, 26f, new Color(0.96f, 0.80f, 0.40f));
            Nokta("Dugme3", gogus, new Vector2(45, 0), 26f, new Color(0.45f, 0.62f, 0.42f));
            for (int i = 0; i < 4; i++) Nokta("Percin", govde, new Vector2(i % 2 == 0 ? -120 : 120, i < 2 ? 95 : -95), 12f, koyuT);
            Mekanik.Duz("Boyun", alan, new Vector2(70, 24), koyuT).anchoredPosition = new Vector2(0, 84);
            var kafa = Mekanik.Kece("Kafa", alan, new Vector2(200, 150), teneke, 30); kafa.anchoredPosition = new Vector2(0, 165);
            for (int s = -1; s <= 1; s += 2) { Nokta("Goz", kafa, new Vector2(s * 45, 18), 46f, new Color(0.96f, 0.86f, 0.55f)); Nokta("Bebek", kafa, new Vector2(s * 45, 18), 18f, koyu); }
            for (int i = 0; i < 2; i++) Mekanik.Duz("Agiz", kafa, new Vector2(90, 8), koyu).anchoredPosition = new Vector2(0, -30 - i * 14);
            Mekanik.Duz("Anten", alan, new Vector2(8, 50), koyu).anchoredPosition = new Vector2(0, 262);
            Nokta("AntenUc", alan, new Vector2(0, 290), 26f, new Color(0.80f, 0.36f, 0.30f));
        }
    }
}
