using System;
using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Yaramaz
{
    public enum PopUpModu { Kes, Bant, Kadran, Dolum, Vana, Sil }

    /// <summary>
    /// Keçe yakın-plan pencere (Dünya 1 yeni plan, mekanik 1 ve 7): ekran ortasında keçe çerçeveli panel; oyun durur (zaman 0),
    /// parmak hareketi panelde işlenir. Kes: kesikli çizgi boyunca makas (kırt-kırt + titreşim); Bant: koli bandını soldan sağa çek;
    /// Kadran: ibreyi kilit dilimine çevir; Dolum: basılı tut, sıvı yükselir, yeşil bantta bırak (taşarsa başarısız).
    /// Sonuç: 1 başarı, -1 başarısız (taştı), 0 vazgeçti (çarpı). Tek pencere açık olur; Update yalnız açıkken çalışır.
    /// </summary>
    public class KecePopUp : MonoBehaviour
    {
        public static bool Acik => etkin != null;
        static KecePopUp etkin;

        PopUpModu mod; Action<int> bitti; float hedefAci; Vector2 bant; Color sivi;
        RectTransform kok, panel, alan, makas, bantSerit, ibre, dolu, kapat;
        readonly List<RectTransform> kesikler = new();
        float ilerleme, sonSes, dolum, onceZaman; bool basili, kapaniyor, onceKilit; Vector2 kadranMerkez;
        const float Sol = -330f, Sag = 330f;

        /// Pencereyi açar. hedefAci: kadranda kilit diliminin açısı (derece, saat yönü, 0 = üst); bant: dolum hedef aralığı (0..1).
        public static void Ac(PopUpModu mod, Action<int> bitti, float hedefAci = 135f, Vector2 bant = default, Color sivi = default)
        {
            if (etkin != null) return;
            var g = new GameObject("KecePopUp", typeof(RectTransform));
            var p = g.AddComponent<KecePopUp>();
            p.mod = mod; p.bitti = bitti; p.hedefAci = hedefAci; p.bant = bant == default ? new Vector2(0.75f, 0.9f) : bant;
            p.sivi = sivi == default ? new Color(0.98f, 0.62f, 0.22f) : sivi;
            etkin = p; p.Kur();
        }

        void Kur()
        {
            onceZaman = Time.timeScale; Time.timeScale = 0f; onceKilit = Dokunma.Kilitli; Dokunma.Kilitli = true;
            kok = (RectTransform)transform; kok.SetParent(Mekanik.Katman, false);
            kok.anchorMin = Vector2.zero; kok.anchorMax = Vector2.one; kok.offsetMin = kok.offsetMax = Vector2.zero;
            var karart = Mekanik.Duz("Karartma", kok, Vector2.zero, new Color(0.12f, 0.08f, 0.05f, 0.55f));
            karart.anchorMin = Vector2.zero; karart.anchorMax = Vector2.one; karart.offsetMin = karart.offsetMax = Vector2.zero;
            panel = Mekanik.Kece("Panel", kok, new Vector2(880, 920), Mekanik.KeceKrem, 70);
            panel.anchoredPosition = new Vector2(0, 40);
            alan = Mekanik.Duz("Alan", panel, new Vector2(760, 620), new Color(0, 0, 0, 0)); alan.anchoredPosition = new Vector2(0, -40);
            kapat = Mekanik.Kece("Kapat", panel, new Vector2(110, 110), Mekanik.KeceKirmizi, 55);
            kapat.anchoredPosition = new Vector2(380, 410);
            Mekanik.Yazi("X", kapat, new Vector2(90, 90), Vector2.zero, 56, Color.white, "X");
            string baslik = mod switch
            {
                PopUpModu.Kes => Dil.T("popup.kes", "Kesikli çizgi boyunca parmağını kaydır!"),
                PopUpModu.Bant => Dil.T("popup.bant", "Bandı soldan sağa çek!"),
                PopUpModu.Kadran => Dil.T("popup.kadran", "Kadranı kilit simgesine çevir!"),
                PopUpModu.Vana => Dil.T("popup.vana", "Çarkı sola çevir, suyu aç!"),
                PopUpModu.Sil => Dil.T("popup.sil", "Peçeteyle çikolata lekelerini sil!"),
                _ => Dil.T("popup.dolum", "Basılı tut, yeşil çizgide bırak!"),
            };
            Mekanik.Yazi("Baslik", panel, new Vector2(680, 110), new Vector2(-30, 360), 50, Mekanik.KeceKahve, baslik);
            switch (mod)
            {
                case PopUpModu.Kes: KesKur(); break;
                case PopUpModu.Bant: BantKur(); break;
                case PopUpModu.Kadran: KadranKur(); break;
                case PopUpModu.Vana: VanaKur(); break;
                case PopUpModu.Sil: SilKur(); break;
                default: DolumKur(); break;
            }
            panel.localScale = Vector3.one * 0.6f;
            Tween.Scale(panel, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, 0.8f, 1.1f);
        }

        // ------------------------------------------------------------------ kur
        static float KesY(float x) => Mathf.Sin(x / 110f) * 70f;

        void KesKur()
        {
            // kırmızı kurdele (kalın) + üstünde beyaz kesik çizgi; makas başta solda
            for (float x = Sol; x <= Sag; x += 18f)
            {
                var r = Mekanik.Duz("Kurdele", alan, new Vector2(22, 34), Mekanik.KeceKirmizi); r.anchoredPosition = new Vector2(x, KesY(x));
                r.localEulerAngles = new Vector3(0, 0, Mathf.Atan(Mathf.Cos(x / 110f) * 70f / 110f) * Mathf.Rad2Deg);
            }
            for (float x = Sol; x <= Sag; x += 36f)
            {
                var r = Mekanik.Duz("Kesik", alan, new Vector2(20, 6), Color.white); r.anchoredPosition = new Vector2(x, KesY(x));
                r.localEulerAngles = new Vector3(0, 0, Mathf.Atan(Mathf.Cos(x / 110f) * 70f / 110f) * Mathf.Rad2Deg);
                kesikler.Add(r);
            }
            makas = MakasKur(alan); makas.anchoredPosition = new Vector2(Sol, KesY(Sol));
            ilerleme = Sol;
        }

        static RectTransform MakasKur(Transform ust)
        {
            var k = Mekanik.Duz("Makas", ust, new Vector2(10, 10), new Color(0, 0, 0, 0));
            var a = Mekanik.Duz("BicakA", k, new Vector2(120, 16), new Color(0.78f, 0.80f, 0.84f)); a.pivot = new Vector2(0, 0.5f);
            var b = Mekanik.Duz("BicakB", k, new Vector2(120, 16), new Color(0.70f, 0.72f, 0.76f)); b.pivot = new Vector2(0, 0.5f);
            var s1 = Mekanik.Kece("SapA", k, new Vector2(54, 54), new Color(0.95f, 0.45f, 0.25f), 27, false, false); s1.anchoredPosition = new Vector2(-40, 26);
            var s2 = Mekanik.Kece("SapB", k, new Vector2(54, 54), new Color(0.95f, 0.45f, 0.25f), 27, false, false); s2.anchoredPosition = new Vector2(-40, -26);
            Mekanik.Kece("Vida", k, new Vector2(20, 20), Mekanik.KeceKahve, 10, false, false);
            return k;
        }

        void BantKur()
        {
            var kutu = Mekanik.Kece("Kutu", alan, new Vector2(640, 360), new Color(0.80f, 0.60f, 0.38f), 24); kutu.anchoredPosition = new Vector2(0, -60);
            Mekanik.Yazi("Kurabiye", kutu, new Vector2(500, 80), new Vector2(0, -110), 40, new Color(0.5f, 0.32f, 0.2f), Dil.T("popup.kurabiye", "KURABİYE"));
            var ek = Mekanik.Duz("Ek", kutu, new Vector2(640, 8), new Color(0.55f, 0.38f, 0.22f)); ek.anchoredPosition = new Vector2(0, 40);
            for (float x = Sol; x <= Sag; x += 40f) { var r = Mekanik.Duz("Kesik", alan, new Vector2(22, 6), Color.white); r.anchoredPosition = new Vector2(x, -20); kesikler.Add(r); }
            bantSerit = Mekanik.Duz("Bant", alan, new Vector2(0, 70), new Color(0.95f, 0.62f, 0.25f, 0.85f));
            bantSerit.pivot = new Vector2(0, 0.5f); bantSerit.anchoredPosition = new Vector2(Sol, -20);
            makas = Mekanik.Kece("Rulo", alan, new Vector2(120, 120), new Color(0.95f, 0.62f, 0.25f), 60);
            Mekanik.Kece("Gobek", makas, new Vector2(56, 56), Mekanik.KeceKrem, 28, false, false);
            makas.anchoredPosition = new Vector2(Sol, -20);
            ilerleme = Sol;
        }

        void KadranKur()
        {
            var tabla = Mekanik.Kece("Tabla", alan, new Vector2(520, 520), new Color(0.88f, 0.88f, 0.86f), 260); tabla.anchoredPosition = new Vector2(0, -30);
            kadranMerkez = tabla.anchoredPosition;
            string[] etiket = { "30°", "40°", "60°", "90°", "", "★", "~", "↺" };
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                bool kilit = Mathf.Abs(Mathf.DeltaAngle(a, hedefAci)) < 1f;
                var d = Mekanik.Kece("Dilim", tabla, new Vector2(kilit ? 120 : 92, kilit ? 120 : 92), kilit ? Mekanik.KeceYesil : Mekanik.KeceKrem, 60, kilit, false);
                d.anchoredPosition = yon * 200f;
                if (kilit) KilitSimge(d);
                else Mekanik.Yazi("Etiket", d, new Vector2(84, 60), Vector2.zero, 30, Mekanik.KeceKahve, etiket[i]);
            }
            ibre = Mekanik.Duz("Ibre", tabla, new Vector2(26, 150), Mekanik.KeceKirmizi); ibre.pivot = new Vector2(0.5f, 0f);
            Mekanik.Kece("Gobek", tabla, new Vector2(90, 90), Mekanik.KeceKahve, 45);
            hedefAci = Mathf.Repeat(Mathf.Round(hedefAci / 45f) * 45f, 360f);
            ilerleme = 0f; ibre.localEulerAngles = Vector3.zero;
        }

        static void KilitSimge(Transform ust)
        {
            var halka = Mekanik.Kece("Halka", ust, new Vector2(50, 54), new Color(0.3f, 0.3f, 0.3f), 25, false, false); halka.anchoredPosition = new Vector2(0, 16);
            var ic = Mekanik.Kece("Ic", halka, new Vector2(28, 30), Mekanik.KeceYesil, 14, false, false); ic.anchoredPosition = new Vector2(0, 2);
            var g = Mekanik.Kece("Govde", ust, new Vector2(66, 50), Mekanik.KeceSari, 10, false, false); g.anchoredPosition = new Vector2(0, -14);
        }

        void DolumKur()
        {
            var bardak = Mekanik.Kece("Bardak", alan, new Vector2(300, 460), new Color(0.80f, 0.92f, 0.96f, 0.9f), 30); bardak.anchoredPosition = new Vector2(-140, -60);
            dolu = Mekanik.Duz("Sivi", bardak, new Vector2(260, 0), sivi); dolu.anchorMin = dolu.anchorMax = new Vector2(0.5f, 0f);
            dolu.pivot = new Vector2(0.5f, 0f); dolu.anchoredPosition = new Vector2(0, 20);
            foreach (float s in new[] { bant.x, bant.y })
            {
                var c = Mekanik.Duz("Cizgi", bardak, new Vector2(300, 8), Mekanik.KeceYesil); c.anchorMin = c.anchorMax = new Vector2(0.5f, 0f);
                c.anchoredPosition = new Vector2(0, 20 + s * 420f);
            }
            var hedef = Mekanik.Duz("Hedef", bardak, new Vector2(300, (bant.y - bant.x) * 420f), new Color(0.45f, 0.75f, 0.42f, 0.25f));
            hedef.anchorMin = hedef.anchorMax = new Vector2(0.5f, 0f); hedef.pivot = new Vector2(0.5f, 0f); hedef.anchoredPosition = new Vector2(0, 20 + bant.x * 420f);
            makas = Mekanik.Kece("Mandal", alan, new Vector2(220, 220), Mekanik.KeceKirmizi, 110); makas.anchoredPosition = new Vector2(220, -60);
            Mekanik.Yazi("Bas", makas, new Vector2(190, 100), Vector2.zero, 44, Color.white, Dil.T("popup.bas", "BAS"));
        }

        // ---- Vana (2026-12-15, Seviye 9 musluk): kırmızı çark parmakla sola (saat yönünün tersine) çevrilir; çevrildikçe yanda su
        // yükselir, bir buçuk turda musluk açılır. Sağa çevirmek geri kapatır (ilerleme düşer). Her 45°'de tık; su sesi gittikçe artar.
        const float VanaTur = 540f;
        float vanaOnceki = float.NaN;

        void VanaKur()
        {
            var tabla = Mekanik.Duz("Tabla", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); tabla.anchoredPosition = new Vector2(-90, -40);
            kadranMerkez = tabla.anchoredPosition;
            // dönüş yönü: çarkın üstünde tepeden sola doğru noktalı yay, ucunda ok başı (saat yönünün tersi)
            const float R = 290f;
            for (int i = 0; i < 6; i++)
            {
                float a = 20f - i * 16f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var o = Mekanik.Kece("Ok", tabla, Vector2.one * (22f + i * 3f), Mekanik.KeceSari, 14f, false, false); o.anchoredPosition = yon * R;
            }
            {
                float a = 20f - 6 * 16f - 2f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var ucu = Mekanik.Duz("OkUcu", tabla, new Vector2(4, 4), new Color(0, 0, 0, 0)); ucu.anchoredPosition = yon * R;
                var teg = new Vector2(-Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)); // saat yönünün tersi
                ucu.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(teg.y, teg.x) * Mathf.Rad2Deg);
                foreach (float k in new[] { 145f, -145f })
                {
                    var c = Mekanik.Duz("Kanat", ucu, new Vector2(64, 22), Mekanik.KeceSari); c.pivot = new Vector2(0f, 0.5f); c.anchoredPosition = Vector2.zero; c.localEulerAngles = new Vector3(0, 0, k);
                }
            }
            ibre = Mekanik.Duz("Cark", tabla, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Halka", ibre, new Vector2(470, 470), Mekanik.KeceKirmizi, 235);
            Mekanik.Kece("Ic", ibre, new Vector2(370, 370), Mekanik.KeceKrem, 185, false, false);
            for (int i = 0; i < 12; i++)
            {
                float a = i * 30f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var t = Mekanik.Kece("Tirtik", ibre, new Vector2(46, 46), Mekanik.KeceKirmizi * 0.92f, 23, false, false); t.anchoredPosition = yon * 232f;
            }
            for (int i = 0; i < 2; i++)
            {
                var kol = Mekanik.Duz("Kol", ibre, new Vector2(40, 380), Mekanik.KeceKirmizi); kol.localEulerAngles = new Vector3(0, 0, 45f + i * 90f);
            }
            Mekanik.Kece("Gobek", ibre, new Vector2(120, 120), new Color(0.72f, 0.72f, 0.74f), 60);
            Mekanik.Kece("Somun", ibre, new Vector2(54, 54), new Color(0.55f, 0.55f, 0.58f), 12, false, false);
            // su göstergesi: sağda damla biçimli değil, keçe hazne; çevirdikçe mavi su yükselir
            var hazne = Mekanik.Kece("Hazne", alan, new Vector2(150, 460), new Color(0.84f, 0.92f, 0.96f), 40); hazne.anchoredPosition = new Vector2(275, -40);
            dolu = Mekanik.Duz("Su", hazne, new Vector2(110, 0), new Color(0.36f, 0.62f, 0.85f)); dolu.anchorMin = dolu.anchorMax = new Vector2(0.5f, 0f);
            dolu.pivot = new Vector2(0.5f, 0f); dolu.anchoredPosition = new Vector2(0, 20);
            ilerleme = 0f; vanaOnceki = float.NaN;
        }

        void VanaCevir(Vector2 y)
        {
            var d = y - kadranMerkez; if (d.magnitude < 50f) { vanaOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; // saat yönü artı
            if (float.IsNaN(vanaOnceki)) { vanaOnceki = a; return; }
            float fark = -Mathf.DeltaAngle(vanaOnceki, a); // sola (saat yönünün tersi) artı
            vanaOnceki = a;
            float eski = ilerleme;
            ilerleme = Mathf.Clamp(ilerleme + fark, 0f, VanaTur);
            ibre.localEulerAngles = new Vector3(0, 0, ilerleme);
            dolu.sizeDelta = new Vector2(110, ilerleme / VanaTur * 420f);
            if (Mathf.FloorToInt(ilerleme / 45f) != Mathf.FloorToInt(eski / 45f))
            {
                Ses.Cal(Ses.Tur.Tik, 0.6f, 0.9f + ilerleme / VanaTur * 0.5f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                if (ilerleme > eski && ilerleme > 90f) Ses.Cal(Ses.Tur.Sur, 0.2f + ilerleme / VanaTur * 0.4f, 0.7f + ilerleme / VanaTur * 0.4f);
            }
            if (ilerleme >= VanaTur - 1f) { basili = false; Basardi(); }
        }

        // ------------------------------------------------------------------ giriş
        void Update()
        {
            if (kapaniyor) return;
            if (Time.timeScale != 0f) Time.timeScale = 0f; // başka bir şey zamanı açtıysa pencere açıkken yine durur
            var p = Pointer.current; if (p == null) return;
            Vector2 y = Mekanik.Yerel(p.position.ReadValue()) - panel.anchoredPosition - alan.anchoredPosition;
            if (p.press.wasPressedThisFrame)
            {
                if ((y - (kapat.anchoredPosition - alan.anchoredPosition)).magnitude < 80f) { Kapat(0); return; }
                basili = true; vanaOnceki = float.NaN; silSon = y;
            }
            if (p.press.wasReleasedThisFrame) { basili = false; if (mendil != null) mendil.gameObject.SetActive(false); Birakti(y); return; }
            if (!basili) return;
            switch (mod)
            {
                case PopUpModu.Kes: Kes(y); break;
                case PopUpModu.Bant: Bantla(y); break;
                case PopUpModu.Kadran: Cevir(y); break;
                case PopUpModu.Vana: VanaCevir(y); break;
                case PopUpModu.Sil: Sil(y); break;
                default: Doldur(); break;
            }
        }

        // ------------------------------------------------------------------ yüz silme (Seviye 15, 2026-12-15)
        // Çocuğun yüzü (keçe): saç, gözler, yanaklar, gülen ağız; ağzın çevresinde çikolata lekeleri. Parmak peçeteyi sürür,
        // altında kalan leke sürtüldükçe solar; hepsi gidince başarı. Ses ve hafif titreşim sürtünmeyle.
        readonly List<UnityEngine.UI.Graphic> lekeler = new(); readonly List<float> kir = new();
        RectTransform mendil; Vector2 silSon;

        // Telefon testi 2026-12-16: keçe çizim yerine çocuğun kendi modelinin kafası gösterilir (bir kez çekilen yakın görüntü;
        // oyun bu sırada durduğundan her kare çizilmez). Model bulunamazsa eski keçe yüz çizilir.
        public static float YuzMesafe = 0.6f, YuzFov = 28f, YuzYukari = 0.04f, AgizYukari = 0.0f, AgizIleri = 0.08f;
        RenderTexture yuzRT;

        bool YuzFotoKur(RectTransform yuz, out Vector2 agiz)
        {
            agiz = new Vector2(0, -100);
            var c = FindFirstObjectByType<Cocuk>(); if (c == null) return false;
            var an = c.GetComponentInChildren<Animator>();
            var bas = an != null && an.isHuman ? an.GetBoneTransform(HumanBodyBones.Head) : null; if (bas == null) return false;
            float o = c.transform.lossyScale.y;
            var ileri = an.transform.forward; ileri.y = 0f; ileri.Normalize(); // modelin yüzü animatör nesnesinin ileri yönünde
            var merkez = bas.position + Vector3.up * (YuzYukari * o);
            yuzRT = new RenderTexture(512, 512, 16); // MSAA'lı doku elle çizimde siyah kalıyor
            var go = new GameObject("YuzKamerasi"); var kam = go.AddComponent<Camera>();
            kam.enabled = false; kam.targetTexture = yuzRT; kam.fieldOfView = YuzFov; kam.nearClipPlane = 0.02f; kam.farClipPlane = 6f;
            kam.clearFlags = CameraClearFlags.SolidColor; kam.backgroundColor = new Color(0.96f, 0.91f, 0.80f);
            kam.transform.position = merkez + ileri * (YuzMesafe * o); kam.transform.LookAt(merkez);
            kam.Render();
            var v = kam.WorldToViewportPoint(bas.position + Vector3.up * (AgizYukari * o) + ileri * (AgizIleri * o));
            Destroy(go);
            var ri = new GameObject("YuzFoto", typeof(RectTransform), typeof(UnityEngine.UI.RawImage)).GetComponent<RectTransform>();
            // yüz yuvarlağıyla kırpılır: keçe gövdesi maske olur, kendisi görünmez (dikiş/kenar kalır)
            Transform ust = yuz; var kg = yuz.GetComponent<Kece>()?.Govde;
            if (kg != null) { kg.gameObject.AddComponent<UnityEngine.UI.Mask>().showMaskGraphic = false; ust = kg.transform; }
            ri.SetParent(ust, false); ri.sizeDelta = new Vector2(450, 450); ri.anchoredPosition = Vector2.zero;
            var rim = ri.GetComponent<UnityEngine.UI.RawImage>(); rim.texture = yuzRT; rim.raycastTarget = false;
            agiz = new Vector2((v.x - 0.5f) * 450f, (v.y - 0.5f) * 450f);
            return true;
        }

        void SilKur()
        {
            Color ten = new(0.96f, 0.80f, 0.66f), sac = new(0.30f, 0.20f, 0.14f), koyu = new(0.22f, 0.15f, 0.11f);
            var yuz = Mekanik.Kece("Yuz", alan, new Vector2(450, 450), ten, 225, false, true); yuz.anchoredPosition = new Vector2(0, -50);
            Vector2 ag = new(0, -100);
            if (!YuzFotoKur(yuz, out ag))
            {
                var s = Mekanik.Kece("Sac", alan, new Vector2(500, 330), sac, 165, false, false); s.anchoredPosition = new Vector2(0, 60); s.SetAsFirstSibling();
                var perc = Mekanik.Kece("Perçem", alan, new Vector2(300, 90), sac, 45, false, false); perc.anchoredPosition = new Vector2(-30, 150); perc.localEulerAngles = new Vector3(0, 0, 8f);
                for (int i = -1; i <= 1; i += 2)
                {
                    var g = Mekanik.Kece("Goz", yuz, new Vector2(56, 68), koyu, 30, false, false); g.anchoredPosition = new Vector2(i * 88, 50);
                    var p = Mekanik.Kece("Parilti", g, new Vector2(18, 18), Color.white, 9, false, false); p.anchoredPosition = new Vector2(9, 14);
                    var y = Mekanik.Kece("Yanak", yuz, new Vector2(84, 52), new Color(0.95f, 0.55f, 0.52f, 0.55f), 26, false, false); y.anchoredPosition = new Vector2(i * 140, -40);
                }
                var agiz = Mekanik.Kece("Agiz", yuz, new Vector2(150, 74), new Color(0.62f, 0.20f, 0.20f), 37, false, false); agiz.anchoredPosition = new Vector2(0, -100);
                var dil = Mekanik.Kece("Dil", agiz, new Vector2(80, 34), new Color(0.92f, 0.45f, 0.45f), 17, false, false); dil.anchoredPosition = new Vector2(0, -14);
            }
            Vector2 kay = ag - new Vector2(0, -100); // lekeler ağzın çevresine (keçe yüzde ağız (0,-100))
            // çikolata lekeleri: ağzın çevresinde, düzensiz boy ve açı
            Vector4[] l = { new(-95, -95, 70, 46), new(88, -118, 78, 52), new(0, -165, 62, 40), new(-150, -40, 48, 34), new(150, -70, 54, 38), new(40, -60, 42, 30), new(-45, -170, 50, 34), new(120, -170, 36, 26) };
            for (int i = 0; i < l.Length; i++)
            {
                var k = Mekanik.Kece("Leke", yuz, new Vector2(l[i].z, l[i].w), new Color(0.38f, 0.22f, 0.12f, 0.95f), l[i].w * 0.5f, false, false);
                k.anchoredPosition = new Vector2(l[i].x, l[i].y) + kay; k.localEulerAngles = new Vector3(0, 0, i * 37f % 90f - 45f);
                var g = k.GetComponent<Kece>().Govde; if (g != null) { lekeler.Add(g); kir.Add(1f); }
            }
            mendil = Mekanik.Kece("Mendil", alan, new Vector2(130, 120), Color.white, 26, true, true);
            mendil.localEulerAngles = new Vector3(0, 0, -12f); mendil.gameObject.SetActive(false);
        }

        void Sil(Vector2 y)
        {
            if (!mendil.gameObject.activeSelf) mendil.gameObject.SetActive(true);
            mendil.anchoredPosition = y + new Vector2(0, 30);
            float yol = (y - silSon).magnitude; silSon = y;
            if (yol < 1.5f) return;
            bool silindi = false; int kalan = 0;
            var yuzYer = lekeler.Count > 0 ? ((RectTransform)lekeler[0].transform.parent.parent).anchoredPosition : Vector2.zero;
            for (int i = 0; i < lekeler.Count; i++)
            {
                if (kir[i] <= 0f) continue;
                var r = (RectTransform)lekeler[i].transform.parent;
                if ((r.anchoredPosition + yuzYer - y).magnitude < 70f + r.sizeDelta.x * 0.5f)
                {
                    kir[i] = Mathf.Max(0f, kir[i] - yol * 0.0045f); silindi = true;
                    var c = lekeler[i].color; c.a = 0.95f * kir[i]; lekeler[i].color = c;
                    if (kir[i] <= 0.06f) { kir[i] = 0f; r.gameObject.SetActive(false); Ses.Cal(Ses.Tur.Isilti, 0.4f, 1.4f); }
                }
                if (kir[i] > 0f) kalan++;
            }
            float t = Time.unscaledTime;
            if (silindi && t - sonSes > 0.12f) { sonSes = t; Ses.Cal(Ses.Tur.Sur, 0.35f, 1.5f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
            if (kalan == 0) { mendil.gameObject.SetActive(false); Basardi(); }
        }

        void Kes(Vector2 y)
        {
            float t = Time.unscaledTime;
            makas.GetChild(0).localEulerAngles = new Vector3(0, 0, 14f * Mathf.Abs(Mathf.Sin(t * 14f)));
            makas.GetChild(1).localEulerAngles = new Vector3(0, 0, -14f * Mathf.Abs(Mathf.Sin(t * 14f)));
            if (y.x <= ilerleme || y.x > ilerleme + 140f || Mathf.Abs(y.y - KesY(y.x)) > 80f) return;
            ilerleme = Mathf.Min(y.x, Sag);
            makas.anchoredPosition = new Vector2(ilerleme, KesY(ilerleme));
            foreach (var k in kesikler) if (k.anchoredPosition.x < ilerleme) k.GetComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, 0.15f);
            if (t - sonSes > 0.09f) { sonSes = t; Ses.Cal(Ses.Tur.Tik, 0.7f, 1.5f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.6f); }
            if (ilerleme >= Sag - 4f) Basardi();
        }

        void Bantla(Vector2 y)
        {
            if (y.x <= ilerleme || y.x > ilerleme + 160f || Mathf.Abs(y.y + 20f) > 120f) return;
            ilerleme = Mathf.Min(y.x, Sag);
            bantSerit.sizeDelta = new Vector2(ilerleme - Sol, 70f);
            makas.anchoredPosition = new Vector2(ilerleme, -20f); makas.localEulerAngles = new Vector3(0, 0, -ilerleme);
            float t = Time.unscaledTime;
            if (t - sonSes > 0.12f) { sonSes = t; Ses.Cal(Ses.Tur.Sur, 0.6f, 1.3f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
            if (ilerleme >= Sag - 4f) Basardi();
        }

        void Cevir(Vector2 y)
        {
            var d = y - kadranMerkez; if (d.magnitude < 40f) return;
            float a = Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f);
            float onceki = ilerleme; ilerleme = a;
            ibre.localEulerAngles = new Vector3(0, 0, -a);
            if (Mathf.FloorToInt(a / 45f) != Mathf.FloorToInt(onceki / 45f)) { Ses.Cal(Ses.Tur.Tik, 0.6f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f); }
        }

        void Doldur()
        {
            dolum += Time.unscaledDeltaTime * 0.34f;
            dolu.sizeDelta = new Vector2(260, Mathf.Min(dolum, 1.02f) * 420f);
            makas.localScale = Vector3.one * 0.92f;
            float t = Time.unscaledTime;
            if (t - sonSes > 0.16f) { sonSes = t; Ses.Cal(Ses.Tur.Sur, 0.35f, 0.6f + dolum * 0.6f); }
            if (dolum >= 1f) { basili = false; Tasti(); }
        }

        void Birakti(Vector2 y)
        {
            if (mod == PopUpModu.Kadran)
            {
                if (Mathf.Abs(Mathf.DeltaAngle(ilerleme, hedefAci)) < 22f) { ibre.localEulerAngles = new Vector3(0, 0, -hedefAci); Basardi(); }
                else Tween.ShakeLocalRotation(ibre, new Vector3(0, 0, 8f), 0.25f, 10, useUnscaledTime: true);
            }
            else if (mod == PopUpModu.Dolum)
            {
                makas.localScale = Vector3.one;
                if (dolum >= bant.x && dolum <= bant.y) Basardi();
                else if (dolum > bant.y) Tasti();
            }
        }

        void Basardi()
        {
            if (kapaniyor) return;
            kapaniyor = true;
            Ses.Cal(Ses.Tur.Yildiz, 0.9f); Titresim.Cal(Titresim.Tur.Orta);
            Tween.PunchScale(panel, Vector3.one * 0.06f, 0.35f, 6, useUnscaledTime: true);
            Tween.Delay(this, 0.55f, p => p.Kapat(1), useUnscaledTime: true);
        }

        void Tasti()
        {
            if (kapaniyor) return;
            kapaniyor = true;
            Ses.Cal(Ses.Tur.Kaza, 0.7f); Titresim.Cal(Titresim.Tur.Orta);
            Tween.ShakeLocalPosition(panel, new Vector3(18, 0, 0), 0.4f, 12, useUnscaledTime: true);
            Tween.Delay(this, 0.6f, p => p.Kapat(-1), useUnscaledTime: true);
        }

        void Kapat(int sonuc)
        {
            kapaniyor = true;
            Time.timeScale = onceZaman > 0f ? onceZaman : 1f; Dokunma.Kilitli = onceKilit;
            etkin = null;
            var b = bitti; bitti = null;
            Destroy(gameObject);
            b?.Invoke(sonuc);
        }

        void OnDestroy() { if (yuzRT != null) { yuzRT.Release(); Destroy(yuzRT); } if (etkin == this) { etkin = null; Time.timeScale = onceZaman > 0f ? onceZaman : 1f; Dokunma.Kilitli = onceKilit; } }

        /// Bölüm sökülürken açık pencereyi sonuçsuz kapatır.
        public static void Temizle() { if (etkin != null) { etkin.bitti = null; Destroy(etkin.gameObject); } }
    }
}
