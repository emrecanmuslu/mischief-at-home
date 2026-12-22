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
        bool BantHedefBul()
        {
            foreach (var kim in new[] { "kavanoz", "kurabiye" })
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
        void BantKurEski()
        {
            for (float x = Sol; x <= Sag; x += 40f) { var r = Mekanik.Duz("Kesik", alan, new Vector2(22, 6), Color.white); r.anchoredPosition = new Vector2(x, -20); kesikler.Add(r); }
            bantSerit = Mekanik.Duz("Bant", alan, new Vector2(0, 70), new Color(BantRengi.r, BantRengi.g, BantRengi.b, 0.85f));
            bantSerit.pivot = new Vector2(0, 0.5f); bantSerit.anchoredPosition = new Vector2(Sol, -20);
            if (Cizim("bant_Rulo") is Sprite br) makas = Resim("Rulo", alan, br, 190f);
            else
            {
                makas = Mekanik.Kece("Rulo", alan, new Vector2(120, 120), new Color(0.62f, 0.42f, 0.22f), 60);
                Mekanik.Kece("Gobek", makas, new Vector2(56, 56), Mekanik.KeceKrem, 28, false, false);
            }
            makas.anchoredPosition = new Vector2(Sol, -20);
            ilerleme = Sol;
        }

        void Bantla(Vector2 y)
        {
            if (BantYeni) { BantSurukle(y); return; }
            if (y.x <= ilerleme || y.x > ilerleme + 160f || Mathf.Abs(y.y + 20f) > 120f) return;
            ilerleme = Mathf.Min(y.x, Sag);
            bantSerit.sizeDelta = new Vector2(ilerleme - Sol, 70f);
            makas.anchoredPosition = new Vector2(ilerleme, -20f); makas.localEulerAngles = new Vector3(0, 0, -ilerleme);
            float t = Time.unscaledTime;
            if (t - sonSes > 0.12f) { sonSes = t; Ses.Cal(Ses.Tur.BantCirt, 0.6f, 1.0f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
            if (ilerleme >= Sag - 4f) Basardi();
        }
    }
}
