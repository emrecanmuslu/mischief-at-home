using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Dünya 3 keçe pencereleri (Aşama 6, 2026-12-19): Frekans (radyo/telsiz, M3-5), Denge kulesi ve 2B labirent kutu (M3-3).
    /// Denge: göreli kalibrasyon (açıldığı andaki tutuş sıfır kabul edilir, ±18° eğimle oynanır) + parmak sürükleme aynı anda
    /// (hibrit giriş; editörde fareyle). Plandaki ayrı DengePopUp sınıfı yerine aynı pencerenin modları (tek pencere kuralı, ortak kapanış).
    /// </summary>
    public partial class KecePopUp
    {
        // ------------------------------------------------------------------ ortak: sensör + parmak
        Vector3 refG; bool refHazir, sensorbizActi; Vector2 parmakBas;

        void SensorAc()
        {
            var a = Accelerometer.current; if (a == null) return;
            if (!a.enabled) { InputSystem.EnableDevice(a); sensorbizActi = true; }
            refHazir = false;
        }

        void SensorKapat()
        {
            if (sensorbizActi && Accelerometer.current != null) InputSystem.DisableDevice(Accelerometer.current);
            sensorbizActi = false;
        }

        /// Sensör sapması (açılış tutuşuna göre), ±1.
        Vector2 Sensor()
        {
            var a = Accelerometer.current; if (a == null || !a.enabled) return Vector2.zero;
            var g = a.acceleration.ReadValue();
            if (!refHazir) { if (g.sqrMagnitude > 0.01f) { refG = g; refHazir = true; } return Vector2.zero; }
            return new Vector2(Mathf.Clamp((g.x - refG.x) * 2.8f, -1f, 1f), Mathf.Clamp((g.y - refG.y) * 2.8f, -1f, 1f));
        }

        Vector2 Girdi(Vector2 y, bool bas)
        {
            var g = Sensor();
            if (bas) g += new Vector2((y.x - parmakBas.x) / 170f, (y.y - parmakBas.y) / 170f);
            return new Vector2(Mathf.Clamp(g.x, -1f, 1f), Mathf.Clamp(g.y, -1f, 1f));
        }

        // ------------------------------------------------------------------ Frekans (M3-5)
        // Ekranda iki dalga: soluk kesikli hedef dalga ve parlak turuncu oyuncu dalgası. Sürgü kaydırıldıkça oyuncu dalgasının sıklığı
        // değişir; hedefe yaklaştıkça parazit azalır. Hedef bantta (±0,05) 0,7 sn kalınca kilitlenir. Gizli kanal: ek "gizli";
        // kırmızı tuzak noktasında bırakılırsa ek "tuzak" (başarısız).
        const int DalgaN = 46; const float DalgaG = 300f;
        readonly RectTransform[] hedefDalga = new RectTransform[DalgaN], oyuncuDalga = new RectTransform[DalgaN];
        RectTransform frekansDugme, kilitDolu; float frekans, kilitSure, gizliSure, sonParazit; bool frekansTut;
        // sessizde de okunur (2027-01-01, kullanıcı bulgusu S88): yaklaştıkça dolan 5 sinyal çubuğu, yeşile dönen ekran ve dalga,
        // her yeni çubukta titreşim. Parazit sesi eskisi gibi; ses kapalıyken de kanal gözle ve elle bulunur.
        RectTransform[] sinyalCubuk; Image frekansEkran; int sinyalSon = -1;
        static readonly Color EkranKoyu = new(0.16f, 0.22f, 0.18f), EkranParlak = new(0.24f, 0.46f, 0.28f), CubukSonuk = new(0.78f, 0.74f, 0.66f),
            DalgaTuruncu = new(0.98f, 0.62f, 0.22f), DalgaYesil = new(0.55f, 0.92f, 0.45f);
        const float SurguY = -190f;
        // sürgü düğmesi (mobil test denetimi 2026-12-22, en az 120 px): görünen düğme 84x120; üst kenarı eskisiyle aynı yerde (tuzak
        // noktası ve çentikler örtülmez), 20 px aşağı uzar (kilit çubuğuna 15 px kalır). Asıl dokunma alanı zaten sürgü hattı boyunca
        // tüm genişlikte ±130 px'lik bant (FrekansBasti); parmağın x'i doğrudan frekans olur.
        const float DugmeY = SurguY - 10f;

        static float Siklik(float s) => Mathf.Lerp(0.012f, 0.05f, s);

        void FrekansKur()
        {
            var radyo = Mekanik.Kece("Radyo", alan, new Vector2(720, 300), new Color(0.62f, 0.42f, 0.28f), 40); radyo.anchoredPosition = new Vector2(0, 100);
            var ekran = Mekanik.Kece("Ekran", radyo, new Vector2(660, 240), EkranKoyu, 24, false, false); ekran.anchoredPosition = Vector2.zero;
            frekansEkran = ekran.GetComponent<Image>();
            for (int i = 0; i < DalgaN; i++)
            {
                hedefDalga[i] = Nokta("Hedef", alan, Vector2.zero, i % 2 == 0 ? 12f : 0.1f, new Color(0.62f, 0.86f, 0.60f, 0.75f));
                oyuncuDalga[i] = Nokta("Oyuncu", alan, Vector2.zero, 16f, new Color(0.98f, 0.62f, 0.22f));
            }
            // sinyal çubukları: alttaki kilit çubuğunun sağında, telefon sinyali gibi soldan sağa uzayan 5 çubuk (önce sinyal, sonra kilit dolar)
            sinyalCubuk = new RectTransform[5]; sinyalSon = -1;
            for (int i = 0; i < 5; i++)
            {
                float boy = 18f + i * 11f;
                var c = Mekanik.Duz("Sinyal", alan, new Vector2(18, boy), CubukSonuk); c.pivot = new Vector2(0.5f, 0f);
                c.anchoredPosition = new Vector2(232f + i * 24f, -312f); sinyalCubuk[i] = c;
            }
            var ray = Mekanik.Kece("Ray", alan, new Vector2(640, 26), new Color(0.40f, 0.30f, 0.22f), 13); ray.anchoredPosition = new Vector2(0, SurguY);
            for (int i = 0; i <= 10; i++) Mekanik.Duz("Cizgi", alan, new Vector2(4, i % 5 == 0 ? 40 : 22), new Color(0.40f, 0.30f, 0.22f, 0.6f)).anchoredPosition = new Vector2(-DalgaG + i * 60f, SurguY + 34f);
            if (ayar.tuzak >= 0f) Nokta("Tuzak", alan, new Vector2(Mathf.Lerp(-DalgaG, DalgaG, ayar.tuzak), SurguY + 40f), 30f, Mekanik.KeceKirmizi);
            frekans = ayar.hedef > 0.5f ? 0.12f : 0.88f;
            frekansDugme = Mekanik.Kece("Dugme", alan, new Vector2(84, 120), Mekanik.KeceKirmizi, 26); frekansDugme.anchoredPosition = new Vector2(Mathf.Lerp(-DalgaG, DalgaG, frekans), DugmeY);
            var kilitCer = Mekanik.Kece("Kilit", alan, new Vector2(400, 30), new Color(0.86f, 0.84f, 0.78f), 15); kilitCer.anchoredPosition = new Vector2(0, -290);
            kilitDolu = Mekanik.Duz("Dolu", kilitCer, new Vector2(0, 20), Mekanik.KeceYesil); kilitDolu.anchorMin = kilitDolu.anchorMax = new Vector2(0f, 0.5f); kilitDolu.pivot = new Vector2(0f, 0.5f); kilitDolu.anchoredPosition = new Vector2(5, 0);
            kilitSure = gizliSure = 0f;
        }

        void FrekansBasti(Vector2 y) { frekansTut = Mathf.Abs(y.y - SurguY) < 130f; }

        void FrekansKare(Vector2 y, bool bas, float dt)
        {
            if (bas && frekansTut)
            {
                float eski = frekans;
                frekans = Mathf.Clamp01(Mathf.InverseLerp(-DalgaG, DalgaG, y.x));
                frekansDugme.anchoredPosition = new Vector2(Mathf.Lerp(-DalgaG, DalgaG, frekans), DugmeY);
                if (Mathf.FloorToInt(frekans * 20f) != Mathf.FloorToInt(eski * 20f)) { Ses.Cal(Ses.Tur.Tik, 0.3f, 1.6f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f); }
            }
            FrekansIsle(bas && frekansTut, dt, 0.05f, 0f);
        }

        /// Dalgaları çizer, parazit sesini çalar, kilit süresini işler (R1 ve çeşitleri R2/R3 ortak). tolerans: hedefe yakınlık;
        /// ekParazit: anten (R3) yanlışken eklenen cızırtı (0,2 üstünde kanal kilitlenmez).
        void FrekansIsle(bool cevriliyor, float dt, float tolerans, float ekParazit)
        {
            float fark = Mathf.Abs(frekans - ayar.hedef);
            float parazit = Mathf.Clamp01(fark * 4f + ekParazit);
            float t = Time.unscaledTime;
            if (cevriliyor && t - sonParazit > 0.3f && parazit > 0.15f) { sonParazit = t; Dunya23Ses.Cal("radyo_parazit", Ses.Tur.Sur, 0.25f + parazit * 0.35f, 0.8f + (1f - parazit) * 0.4f); }
            float kh = Siklik(ayar.hedef), ko = Siklik(frekans), faz = t * 4f;
            for (int i = 0; i < DalgaN; i++)
            {
                float x = -DalgaG + i * (2f * DalgaG / (DalgaN - 1));
                hedefDalga[i].anchoredPosition = new Vector2(x, 100 + Mathf.Sin(x * kh + faz) * 70f);
                float gur = parazit * 50f * Mathf.Sin(i * 12.9898f + t * 23f);
                oyuncuDalga[i].anchoredPosition = new Vector2(x, 100 + Mathf.Sin(x * ko + faz) * 70f + gur);
            }
            bool temiz = ekParazit < 0.2f;
            SinyalGoster(fark, tolerans, ekParazit, temiz);
            if (fark < tolerans && temiz) { kilitSure += dt; gizliSure = 0f; }
            else if (temiz && ayar.gizli >= 0f && Mathf.Abs(frekans - ayar.gizli) < tolerans) { gizliSure += dt; kilitSure = 0f; }
            else { kilitSure = Mathf.Max(0f, kilitSure - dt); gizliSure = Mathf.Max(0f, gizliSure - dt); }
            float dolum = Mathf.Clamp01(Mathf.Max(kilitSure, gizliSure) / 0.7f);
            kilitDolu.sizeDelta = new Vector2(390f * dolum, 20f);
            if (kilitSure >= 0.7f || gizliSure >= 0.7f)
            {
                if (gizliSure >= 0.7f) ayar.ek = "gizli";
                Dunya23Ses.Cal("radyo_kilit", Ses.Tur.Yildiz, 0.9f);
                foreach (var n in oyuncuDalga) n.GetComponent<Image>().color = Mekanik.KeceYesil;
                basili = false; Basardi();
            }
        }

        /// Yakınlık göstergesi: çubuk sayısı (0..5; 5 = kilit bandı), ekran ve dalga rengi. Titreşim yalnız çubuk artınca.
        void SinyalGoster(float fark, float tolerans, float ekParazit, bool temiz)
        {
            if (sinyalCubuk == null) return;
            float yakin = (1f - Mathf.Clamp01(fark / 0.3f)) * (1f - Mathf.Clamp01(ekParazit));
            int n = fark < tolerans && temiz ? 5 : Mathf.Clamp(Mathf.FloorToInt(yakin * 4.99f), 0, 4);
            if (frekansEkran != null) frekansEkran.color = Color.Lerp(EkranKoyu, EkranParlak, yakin * yakin);
            if (n == sinyalSon) return;
            var dalga = Color.Lerp(DalgaTuruncu, DalgaYesil, n / 5f);
            foreach (var d in oyuncuDalga) if (d != null) d.GetComponent<Image>().color = dalga;
            var renk = n >= 5 ? Mekanik.KeceYesil : n >= 3 ? Mekanik.KeceSari : Mekanik.KeceKirmizi;
            for (int i = 0; i < 5; i++) sinyalCubuk[i].GetComponent<Image>().color = i < n ? renk : CubukSonuk;
            if (sinyalSon >= 0 && n > sinyalSon)
            {
                Titresim.Cal(n >= 5 ? Titresim.Tur.Orta : Titresim.Tur.Hafif, n >= 5 ? 0.8f : 0.35f);
                if (n > 0) Tween.PunchScale(sinyalCubuk[n - 1], Vector3.one * 0.35f, 0.2f, 6, useUnscaledTime: true);
            }
            sinyalSon = n;
        }

        void FrekansBirak()
        {
            if (frekansTut && ayar.tuzak >= 0f && Mathf.Abs(frekans - ayar.tuzak) < 0.05f) { ayar.ek = "tuzak"; Ses.Cal(Ses.Tur.Kaza, 0.8f, 1.2f); Tasti(); }
            frekansTut = false;
        }

        // ------------------------------------------------------------------ Denge kulesi (M3-3 A)
        // Kule kendiliğinden devrilmeye meyillidir; oyuncu eğerek/kaydırarak ters yöne dengeler, yeşil bölgede (±14°) toplam kuleSure
        // tutunca başarı; |açı| > 42° olursa devrilir (ek "devrildi").
        RectTransform kule, kuleIbre, kuleDolu; float kuleAci, kuleHiz, kuleYesil, sonUyari;
        const float KuleYesil = 14f, KuleSinir = 42f;

        void KuleKur()
        {
            SensorAc();
            for (int i = -9; i <= 9; i++)
            {
                float a = i * 5f; bool yesil = Mathf.Abs(a) <= KuleYesil, kirmizi = Mathf.Abs(a) >= 35f;
                Nokta("Olcek", alan, new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * 230f + new Vector2(0, 0), 18f,
                    yesil ? Mekanik.KeceYesil : kirmizi ? Mekanik.KeceKirmizi : new Color(0.80f, 0.74f, 0.66f));
            }
            kuleIbre = Nokta("Ibre", alan, new Vector2(0, 230), 34f, new Color(0.30f, 0.22f, 0.18f));
            kule = Mekanik.Duz("Kule", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kule.anchoredPosition = new Vector2(0, -230);
            switch (ayar.kule)
            {
                case "pasta": KulePasta(); break;
                case "recel": KuleRecel(); break;
                case "dondurma": KuleDondurma(); break;
                default: KuleFincan(); break;
            }
            var cer = Mekanik.Kece("Sure", alan, new Vector2(420, 30), new Color(0.86f, 0.84f, 0.78f), 15); cer.anchoredPosition = new Vector2(0, -300);
            kuleDolu = Mekanik.Duz("Dolu", cer, new Vector2(0, 20), Mekanik.KeceYesil); kuleDolu.anchorMin = kuleDolu.anchorMax = new Vector2(0f, 0.5f); kuleDolu.pivot = new Vector2(0f, 0.5f); kuleDolu.anchoredPosition = new Vector2(5, 0);
            kuleAci = Random.value < 0.5f ? -4f : 4f; kuleHiz = 0f; kuleYesil = 0f;
        }

        // fincan kulesi: tepsi, dört tabak + fincan
        void KuleFincan()
        {
            Mekanik.Kece("Tepsi", kule, new Vector2(320, 26), new Color(0.82f, 0.70f, 0.40f), 12).anchoredPosition = new Vector2(0, 13);
            Color[] renk = { new(0.36f, 0.70f, 0.72f), new(0.94f, 0.56f, 0.46f), new(0.96f, 0.94f, 0.88f), new(0.36f, 0.70f, 0.72f) };
            float yy = 30f;
            for (int i = 0; i < 4; i++)
            {
                Mekanik.Kece("Tabak", kule, new Vector2(170 - i * 14, 16), new Color(0.97f, 0.95f, 0.90f), 8, false).anchoredPosition = new Vector2(0, yy + 8); yy += 16f;
                var f = Mekanik.Kece("Fincan", kule, new Vector2(100 - i * 8, 62), renk[i], 18); f.anchoredPosition = new Vector2(i % 2 == 0 ? -6 : 6, yy + 31); yy += 62f;
            }
        }

        // üç katlı pasta (Seviye 110, 2026-12-28): ahşap altlık, krem katlar, aralarda krema, çilekler, tepede mumlar
        void KulePasta()
        {
            Mekanik.Kece("Tepsi", kule, new Vector2(320, 24), new Color(0.80f, 0.62f, 0.42f), 12).anchoredPosition = new Vector2(0, 12);
            var krem = new Color(0.96f, 0.86f, 0.66f); var krema = new Color(0.98f, 0.97f, 0.94f); var cilek = new Color(0.84f, 0.24f, 0.24f);
            float yy = 24f;
            for (int i = 0; i < 3; i++)
            {
                float en = 250 - i * 60, boy = 82;
                Mekanik.Kece("Kat", kule, new Vector2(en, boy), krem, 20).anchoredPosition = new Vector2(i == 1 ? 4 : 0, yy + boy / 2);
                Mekanik.Kece("Krema", kule, new Vector2(en + 12, 18), krema, 9, false).anchoredPosition = new Vector2(i == 1 ? 4 : 0, yy + boy);
                Nokta("Cilek", kule, new Vector2(-en * 0.28f, yy + boy * 0.45f), 24f, cilek);
                Nokta("Cilek", kule, new Vector2(en * 0.22f, yy + boy * 0.5f), 24f, cilek);
                yy += boy + 6f;
            }
            for (int m = -1; m <= 1; m++)
            {
                Mekanik.Duz("Mum", kule, new Vector2(10, 44), new Color(0.50f, 0.68f, 0.86f)).anchoredPosition = new Vector2(m * 30, yy + 22);
                Nokta("Alev", kule, new Vector2(m * 30, yy + 52), 16f, new Color(1f, 0.70f, 0.25f));
            }
        }

        // reçel kavanozları (Seviye 105): ahşap tepsi, yukarı doğru küçülen üç kavanoz; kumaş örtü, krem etiket
        void KuleRecel()
        {
            Mekanik.Kece("Tepsi", kule, new Vector2(320, 24), new Color(0.62f, 0.42f, 0.28f), 12).anchoredPosition = new Vector2(0, 12);
            Color[] recel = { new(0.78f, 0.22f, 0.22f), new(0.92f, 0.52f, 0.20f), new(0.46f, 0.24f, 0.44f) };
            var cam = new Color(0.82f, 0.92f, 0.96f); var ortu = new Color(0.84f, 0.30f, 0.28f); var etiket = new Color(0.96f, 0.90f, 0.74f);
            float yy = 24f;
            for (int i = 0; i < 3; i++)
            {
                float en = 170 - i * 22, boy = 92 - i * 8, x = i == 1 ? -6 : i == 2 ? 5 : 0;
                Mekanik.Kece("Cam", kule, new Vector2(en, boy), cam, 22).anchoredPosition = new Vector2(x, yy + boy / 2);
                Mekanik.Kece("Recel", kule, new Vector2(en - 14, boy - 22), recel[i], 18, false).anchoredPosition = new Vector2(x, yy + boy / 2 - 2);
                Mekanik.Kece("Etiket", kule, new Vector2(en * 0.5f, boy * 0.32f), etiket, 6, false).anchoredPosition = new Vector2(x - en * 0.1f, yy + boy * 0.45f);
                Mekanik.Kece("Ortu", kule, new Vector2(en + 14, 22), ortu, 8).anchoredPosition = new Vector2(x, yy + boy + 4);
                yy += boy + 16f;
            }
        }

        // dondurma tepsisi (Seviye 117): mavi tepsi, iki kâse; direkli üst tabakta iki toplu kâse, çikolata sosu
        void KuleDondurma()
        {
            var tepsi = new Color(0.48f, 0.66f, 0.78f); var kase = new Color(0.97f, 0.95f, 0.90f); var sos = new Color(0.36f, 0.22f, 0.16f);
            Color pembe = new(0.94f, 0.58f, 0.64f), kahve = new(0.52f, 0.32f, 0.22f), vanilya = new(0.98f, 0.90f, 0.64f);
            Mekanik.Kece("Tepsi", kule, new Vector2(330, 24), tepsi, 12).anchoredPosition = new Vector2(0, 12);
            foreach (var (x, top) in new[] { (-90f, pembe), (90f, vanilya) })
            {
                Mekanik.Kece("Kase", kule, new Vector2(100, 46), kase, 18).anchoredPosition = new Vector2(x, 24 + 23);
                Nokta("Top", kule, new Vector2(x, 24 + 46 + 26), 70f, top);
            }
            Mekanik.Duz("Direk", kule, new Vector2(14, 170), new Color(0.62f, 0.66f, 0.70f)).anchoredPosition = new Vector2(0, 24 + 85);
            Mekanik.Kece("UstTabak", kule, new Vector2(220, 20), tepsi, 10).anchoredPosition = new Vector2(0, 24 + 170 + 10);
            float yy = 24 + 190;
            Mekanik.Kece("Kase", kule, new Vector2(96, 44), kase, 18).anchoredPosition = new Vector2(4, yy + 22);
            Nokta("Top", kule, new Vector2(2, yy + 44 + 28), 72f, kahve);
            Nokta("Top", kule, new Vector2(8, yy + 44 + 84), 64f, pembe);
            Mekanik.Kece("Sos", kule, new Vector2(54, 18), sos, 9, false).anchoredPosition = new Vector2(8, yy + 44 + 112);
        }

        void KuleKare(Vector2 y, bool bas, float dt)
        {
            var g = Girdi(y, bas);
            float t = Time.unscaledTime;
            // devrilme meyli (açıyla büyür) + hafif salınım; oyuncunun girdisi kuleyi o yöne iter
            kuleHiz += (kuleAci * 1.6f + Mathf.Sin(t * 1.3f) * 7f * ayar.salinim) * dt;
            kuleHiz += g.x * 150f * dt;
            kuleHiz *= Mathf.Exp(-1.4f * dt);
            kuleAci += kuleHiz * dt;
            kule.localEulerAngles = new Vector3(0, 0, -kuleAci);
            kuleIbre.anchoredPosition = new Vector2(Mathf.Sin(kuleAci * Mathf.Deg2Rad), Mathf.Cos(kuleAci * Mathf.Deg2Rad)) * 230f;
            if (Mathf.Abs(kuleAci) <= KuleYesil) kuleYesil += dt; else kuleYesil = Mathf.Max(0f, kuleYesil - dt * 0.5f);
            kuleDolu.sizeDelta = new Vector2(410f * Mathf.Clamp01(kuleYesil / ayar.kuleSure), 20f);
            if (Mathf.Abs(kuleAci) > 30f && t - sonUyari > 0.35f) { sonUyari = t; Ses.Cal(Ses.Tur.Tik, 0.5f, 1.8f); Titresim.Cal(Titresim.Tur.Uyari); }
            if (kuleYesil >= ayar.kuleSure) { Ses.Cal(Ses.Tur.Yildiz, 0.8f); basili = false; Basardi(); return; }
            if (Mathf.Abs(kuleAci) > KuleSinir)
            {
                ayar.ek = "devrildi";
                Tween.LocalEulerAngles(kule, kule.localEulerAngles, new Vector3(0, 0, kuleAci > 0 ? -85f : 85f), 0.35f, Ease.InQuad, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.CarpmaSeramik, 1f); Titresim.Cal(Titresim.Tur.Sert);
                basili = false; Tasti();
            }
        }

        // ------------------------------------------------------------------ 2B labirent kutu (M3-3 B)
        // Şeffaf kutu (üstten); içindeki anahtar eğim yönüne kayar, duvarlara çarpar; çıkış deliğine düşünce başarı.
        // Tuzak bilye (isteğe bağlı) deliğe düşerse gürültü yapar, başa döner.
        readonly List<Rect> duvarlar = new(); RectTransform top, bilyeT; Vector2 topHiz, bilyeHiz, delik; float sonCarpma;
        const float Kutu = 250f, TopR = 26f;

        void LabirentKur()
        {
            SensorAc();
            var kutu = Mekanik.Kece("Kutu", alan, new Vector2(2 * Kutu + 50, 2 * Kutu + 50), new Color(0.78f, 0.90f, 0.94f, 0.9f), 40); kutu.anchoredPosition = Vector2.zero;
            // üç düzen (tohumla): her biri temiz, 3-4 engel
            Rect[][] duzen =
            {
                new[] { new Rect(-250, 80, 330, 34), new Rect(-80, -60, 330, 34), new Rect(-250, -180, 260, 34) },
                new[] { new Rect(-120, -250, 34, 330), new Rect(60, -80, 34, 330), new Rect(-250, 40, 190, 34), new Rect(94, -120, 156, 34) },
                new[] { new Rect(-250, 120, 380, 34), new Rect(-130, 0, 380, 34), new Rect(-250, -120, 380, 34) },
            };
            duvarlar.Clear(); duvarlar.AddRange(duzen[Mathf.Abs(ayar.tohum) % duzen.Length]);
            foreach (var d in duvarlar) { var r = Mekanik.Kece("Duvar", alan, d.size, new Color(0.96f, 0.72f, 0.42f), 14); r.anchoredPosition = d.center; }
            delik = new Vector2(Kutu - 46f, -Kutu + 46f);
            Nokta("DelikKenar", alan, delik, 84f, new Color(0.30f, 0.24f, 0.20f)); Nokta("Delik", alan, delik, 64f, new Color(0.10f, 0.08f, 0.07f));
            top = Mekanik.Duz("Anahtar", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); top.anchoredPosition = new Vector2(-Kutu + 46f, Kutu - 46f);
            Nokta("Halka", top, Vector2.zero, 2 * TopR, new Color(0.92f, 0.74f, 0.30f)); Nokta("Ic", top, Vector2.zero, TopR, new Color(0.78f, 0.90f, 0.94f));
            Mekanik.Duz("Dis", top, new Vector2(40, 12), new Color(0.92f, 0.74f, 0.30f)).anchoredPosition = new Vector2(32, 0);
            topHiz = Vector2.zero;
            if (ayar.bilye) { bilyeT = Nokta("Bilye", alan, new Vector2(Kutu - 60f, Kutu - 60f), 2 * TopR * 0.8f, new Color(0.46f, 0.50f, 0.60f)); bilyeHiz = Vector2.zero; }
        }

        void LabirentKare(Vector2 y, bool bas, float dt)
        {
            var g = Girdi(y, bas);
            if (Topla(top, ref topHiz, g, dt, TopR))
            {
                Dunya23Ses.Cal("su_yuzdu", Ses.Tur.Isilti, 0.8f, 1.2f); Titresim.Cal(Titresim.Tur.Orta);
                Tween.Scale(top, Vector3.zero, 0.3f, Ease.InBack, useUnscaledTime: true);
                basili = false; Basardi(); return;
            }
            if (bilyeT != null && Topla(bilyeT, ref bilyeHiz, g, dt, TopR * 0.8f))
            {
                ayar.gurultu?.Invoke(20f); Ses.Cal(Ses.Tur.CarpmaPlastik, 0.9f, 1.5f); Titresim.Cal(Titresim.Tur.Uyari);
                bilyeT.anchoredPosition = new Vector2(Kutu - 60f, Kutu - 60f); bilyeHiz = Vector2.zero;
            }
        }

        /// Topu bir kare ilerletir (eğim ivmesi, sürtünme, duvar/kenar çarpışması); deliğe düştüyse true.
        bool Topla(RectTransform t, ref Vector2 hiz, Vector2 g, float dt, float r)
        {
            hiz += g * 1000f * dt; hiz *= Mathf.Exp(-1.6f * dt);
            var p = t.anchoredPosition + hiz * dt;
            float carp = 0f;
            float s = Kutu - r;
            if (p.x < -s) { p.x = -s; carp = Mathf.Max(carp, Mathf.Abs(hiz.x)); hiz.x *= -0.3f; }
            if (p.x > s) { p.x = s; carp = Mathf.Max(carp, Mathf.Abs(hiz.x)); hiz.x *= -0.3f; }
            if (p.y < -s) { p.y = -s; carp = Mathf.Max(carp, Mathf.Abs(hiz.y)); hiz.y *= -0.3f; }
            if (p.y > s) { p.y = s; carp = Mathf.Max(carp, Mathf.Abs(hiz.y)); hiz.y *= -0.3f; }
            foreach (var d in duvarlar)
            {
                var en = new Vector2(Mathf.Clamp(p.x, d.xMin, d.xMax), Mathf.Clamp(p.y, d.yMin, d.yMax));
                var fark = p - en; float m = fark.magnitude;
                if (m >= r) continue;
                var n = m > 0.001f ? fark / m : Vector2.up;
                p = en + n * r;
                float vn = Vector2.Dot(hiz, n);
                if (vn < 0f) { carp = Mathf.Max(carp, -vn); hiz -= n * vn * 1.3f; }
            }
            t.anchoredPosition = p;
            float tt = Time.unscaledTime;
            if (carp > 140f && tt - sonCarpma > 0.1f) { sonCarpma = tt; Ses.Cal(Ses.Tur.CarpmaPlastik, Mathf.Clamp01(carp / 700f) * 0.7f, 1.5f); Titresim.Cal(Titresim.Tur.Hafif, Mathf.Clamp01(carp / 700f)); }
            return (p - delik).magnitude < 30f;
        }
    }
}
