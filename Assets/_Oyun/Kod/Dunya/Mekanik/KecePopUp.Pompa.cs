using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Pompa çeşitleri (ortak sistem, 2026-12-28). PopUpAyar.pompaTur yerleşim durumundan gelir ("tur="):
    ///   "" / "el"  el pompası (KecePopUp.Dunya2.cs, eski: kol yukarı-aşağı, dar tüp gösterge)
    ///   "bisiklet" ayaklı bisiklet pompası (aşağıda): dik pompa, T sap, hortum, basınç saati (ibre ve hedef bant)
    /// Basınç (basinc), hedef bant (ayar.bant), patlama (Patla → "patladi"), TAMAM ve başarı (yeşilde bırakınca 0,5 sn / TAMAM)
    /// her çeşitte ortaktır. Yeni çeşit eklemek: PompaTurKur / PompaTurKare / PompaBasti / PompaBaslik'e birer case ve kendi çizimi.
    /// </summary>
    public partial class KecePopUp
    {
        bool PompaTurKur()
        {
            switch (ayar.pompaTur)
            {
                case "bisiklet": BisikletKur(); return true;
                case "ayak": AyakKur(); return true;
                case "elektrik": ElektrikKur(); return true;
                default: return false; // "" / "el": el pompası
            }
        }

        bool PompaTurKare(Vector2 y, bool bas, float dt)
        {
            switch (ayar.pompaTur)
            {
                case "bisiklet": BisikletKare(y, bas, dt); return true;
                case "ayak": AyakKare(bas, dt); return true;
                case "elektrik": ElektrikKare(y, bas, dt); return true;
                default: return false;
            }
        }

        void PompaBasti(Vector2 y)
        {
            if (ayar.pompaTur == "bisiklet") BisikletBasti(y);
            else if (ayar.pompaTur == "ayak") AyakBasti(y);
            else if (ayar.pompaTur == "elektrik") ElektrikBasti(y);
        }

        string PompaBaslik() => ayar.pompaTur switch
        {
            "bisiklet" => Dil.T("popup.pompaBisiklet", "Sapı yukarı çek, sonuna kadar bas! İbreyi yeşilde durdur"),
            "ayak" => Dil.T("popup.pompaAyak", "Körüklere sırayla bas: sol, sağ, sol… Göstergeyi yeşilde durdur"),
            "elektrik" => Dil.T("popup.pompaElektrik", "Düğmeye kısa kısa basılı tut: motor ısınmasın! Göstergeyi yeşilde durdur"),
            _ => Dil.T("popup.pompa", "Pompala! Göstergeyi yeşilde durdur"),
        };

        // ------------------------------------------------------------------ Bisiklet pompası (Seviye 58)
        // Sap parmakla yukarı çekilip aşağı basılır. Hava basışın ikinci yarısında girer: tam vuruş dolu hava verir, yarım vuruş azını
        // (önce silindirdeki hava sıkışır). Her vuruşta "fıss", minder büyür, saatin ibresi yaylanarak ilerler. Çok hızlı (art arda iki
        // aceleci vuruş) basınca hortum valften fırlar: mini kriz; hava valften kaçar, valfe ya da hortumun ucuna dokununca takılır.
        // Bandı aşıp sona varırsa minder patlar (ortak Patla).
        const float BsHAlt = 150f, BsHUst = 282f, BsX = -222f, BsVurusHava = 0.13f, BsHizliAra = 0.42f;
        static readonly Vector2 BsSaat = new(-222f, -176f), BsCikis = new(-150f, -262f), BsMinder = new(168f, -64f);
        RectTransform bsSap, bsMil, bsIbre, bsValf, bsHale, bsUc; readonly List<RectTransform> bsHortum = new();
        float bsH, bsUst, bsTut, bsSonVurus = -10f, bsIbreP, bsIbreV, bsPuf; int bsHizli; bool bsTutuyor, bsCikik;
        Vector2 bsUcYer; Tween bsUcTw;

        static float BsAci(float p) => 225f - 270f * Mathf.Clamp01(p); // saat kadranı: 0 sol alt, 1 sağ alt (derece, 0 = sağ)
        static Vector2 BsYon(float aci) => new(Mathf.Cos(aci * Mathf.Deg2Rad), Mathf.Sin(aci * Mathf.Deg2Rad));

        void BisikletKur()
        {
            Color koyu = new(0.23f, 0.22f, 0.24f), metal = new(0.76f, 0.78f, 0.80f), kirmizi = new(0.80f, 0.30f, 0.25f);
            // zemin gölgesi ve ayaklık (iki yanda tırtıllı ayak basma yerleri)
            Nokta("Golge", alan, new Vector2(BsX, -286f), 330f, new Color(0f, 0f, 0f, 0.12f)).localScale = new Vector3(1f, 0.16f, 1f);
            var ayak = Mekanik.Kece("Ayaklik", alan, new Vector2(310, 44), koyu, 18); ayak.anchoredPosition = new Vector2(BsX, -270f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < 4; i++) Mekanik.Duz("Tirtil", ayak, new Vector2(6, 26), new Color(0.36f, 0.34f, 0.37f)).anchoredPosition = new Vector2(s * (70 + i * 18), 0);
            // mil (sapın altından gövdeye), gövde silindiri, üst kapak
            bsMil = Mekanik.Duz("Mil", alan, new Vector2(16, 10), metal); bsMil.pivot = new Vector2(0.5f, 0f); bsMil.anchoredPosition = new Vector2(BsX, 128f);
            Mekanik.Duz("MilIsik", bsMil, new Vector2(4, 10), new Color(1f, 1f, 1f, 0.55f)).anchorMin = new Vector2(0.3f, 0f);
            var govde = Mekanik.Kece("Govde", alan, new Vector2(98, 262), kirmizi, 40); govde.anchoredPosition = new Vector2(BsX, -4f);
            Mekanik.Duz("Parilti", govde, new Vector2(12, 200), new Color(1f, 1f, 1f, 0.28f)).anchoredPosition = new Vector2(-26, 6);
            var kapak = Mekanik.Kece("Kapak", alan, new Vector2(114, 30), metal, 12); kapak.anchoredPosition = new Vector2(BsX, 128f);
            // T sap
            bsSap = Mekanik.Duz("Sap", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Tutamak", bsSap, new Vector2(290, 56), koyu, 28).anchoredPosition = Vector2.zero;
            for (int s = -1; s <= 1; s += 2) Mekanik.Kece("Uc", bsSap, new Vector2(52, 58), new Color(0.32f, 0.30f, 0.33f), 28, false, false).anchoredPosition = new Vector2(s * 119, 0);
            Mekanik.Kece("Bilezik", bsSap, new Vector2(40, 30), metal, 10, false, false).anchoredPosition = new Vector2(0, -24);
            // basınç saati (gövdenin dibinde, ayaklığın üstünde): yüz, çentikler, hedef bant (yeşil), tehlike (kırmızı), ibre
            var saat = Mekanik.Kece("Saat", alan, new Vector2(206, 206), new Color(0.34f, 0.34f, 0.37f), 103); saat.anchoredPosition = BsSaat;
            Nokta("Yuz", saat, Vector2.zero, 176f, new Color(0.97f, 0.94f, 0.87f));
            for (float p = ayar.bant.x; p <= ayar.bant.y + 0.001f; p += 0.01f) Nokta("Bant", saat, BsYon(BsAci(p)) * 60f, 17f, new Color(0.42f, 0.72f, 0.38f));
            for (float p = 0.93f; p <= 1.001f; p += 0.01f) Nokta("Tehlike", saat, BsYon(BsAci(p)) * 60f, 17f, new Color(0.86f, 0.34f, 0.30f));
            for (int i = 0; i <= 10; i++)
            {
                float a = BsAci(i / 10f);
                var c = Mekanik.Duz("Centik", saat, new Vector2(4, i % 5 == 0 ? 18 : 10), new Color(0.25f, 0.23f, 0.23f));
                c.anchoredPosition = BsYon(a) * 76f; c.localEulerAngles = new Vector3(0, 0, a - 90f);
            }
            bsIbre = Mekanik.Duz("Ibre", saat, new Vector2(10, 10), new Color(0, 0, 0, 0));
            var ig = Mekanik.Duz("IbreGovde", bsIbre, new Vector2(7, 70), new Color(0.82f, 0.22f, 0.20f)); ig.pivot = new Vector2(0.5f, 0.12f); ig.anchoredPosition = Vector2.zero;
            Nokta("Gobek", saat, Vector2.zero, 22f, new Color(0.25f, 0.23f, 0.23f));
            Nokta("Cam", saat, new Vector2(-34, 40), 30f, new Color(1f, 1f, 1f, 0.35f));
            // şişme minder (sağda; küçük başlar, basınçla büyür): göl yeşili şişme borular, sol ucunda valf
            sismeNesne = Mekanik.Kece("Sisme", alan, new Vector2(360, 210), new Color(0.37f, 0.62f, 0.58f), 90); sismeNesne.anchoredPosition = BsMinder;
            for (int i = -2; i <= 1; i++) Mekanik.Duz("Dikis", sismeNesne, new Vector2(7, 168), new Color(0.29f, 0.51f, 0.47f, 0.7f)).anchoredPosition = new Vector2(i * 64 + 32, 0);
            Mekanik.Duz("Parilti", sismeNesne, new Vector2(240, 10), new Color(1f, 1f, 1f, 0.3f)).anchoredPosition = new Vector2(0, 74);
            sismeNesne.localScale = Vector3.one * 0.35f;
            bsHale = Nokta("ValfHale", alan, Vector2.zero, 96f, new Color(1f, 0.86f, 0.35f, 0.75f)); bsHale.gameObject.SetActive(false);
            bsValf = Mekanik.Kece("Valf", alan, new Vector2(34, 26), new Color(0.96f, 0.92f, 0.84f), 10, false, false);
            Mekanik.Duz("ValfUc", bsValf, new Vector2(10, 18), new Color(0.40f, 0.38f, 0.36f)).anchoredPosition = new Vector2(-18, 0);
            // hortum: ayaklığın çıkışından valfe kıvrılır (kalın koyu kauçuk), ucunda metal başlık
            bsHortum.Clear();
            for (int k = 0; k <= 34; k++) bsHortum.Add(Nokta("HortumHat", alan, BsCikis, 27f, new Color(0.14f, 0.13f, 0.15f)));
            for (int k = 0; k <= 34; k++) bsHortum.Add(Nokta("Hortum", alan, BsCikis, 20f, koyu));
            bsUc = Mekanik.Kece("HortumUc", alan, new Vector2(46, 28), metal, 10, false, false);
            tamamDugme = TamamKur(new Vector2(170, -262));
            basinc = 0f; bekleme = 0f; bsH = 0f; bsUst = 0f; bsIbreP = bsIbreV = 0f; bsHizli = 0; bsCikik = false; bsTutuyor = false;
            BsGorsel(0f);
            bsUcYer = BsValfYeri();
            BsHortumCiz();
        }

        Vector2 BsValfYeri() => BsMinder + new Vector2(-180f * sismeNesne.localScale.x - 14f, 0f);

        void BisikletBasti(Vector2 y)
        {
            // kriz: hortum çıkıkken valfe ya da hortumun ucuna dokunmak takar
            if (bsCikik && ((y - BsValfYeri()).magnitude < 110f || (y - bsUcYer).magnitude < 110f)) { BsHortumTak(); bsTutuyor = false; return; }
            bsTutuyor = true; bsTut = Mathf.Lerp(BsHAlt, BsHUst, bsH) - y.y; // sap parmağı göreli izler (sıçramaz)
        }

        void BisikletKare(Vector2 y, bool bas, float dt)
        {
            if (!bas) bsTutuyor = false;
            if (bas && bsTutuyor)
            {
                float onceki = bsH;
                bsH = Mathf.Clamp01((y.y + bsTut - BsHAlt) / (BsHUst - BsHAlt));
                if (bsH > bsUst) bsUst = bsH; // yukarı çekiş silindiri doldurur
                if (bsH < onceki && !bsCikik)
                {
                    // basış: hava ancak sıkışma payından sonra girer (yarım vuruş az hava)
                    float etkin = Mathf.Pow(Mathf.Clamp01((bsUst - 0.2f) / 0.8f), 1.3f);
                    basinc += BsVurusHava * etkin * (onceki - bsH) / Mathf.Max(0.05f, bsUst);
                }
                if (bsH < 0.06f) { if (bsUst > 0.3f) BsVurus(bsUst); bsUst = bsH; }
                bekleme = 0f;
            }
            else if (!bsCikik && basinc >= ayar.bant.x && basinc <= ayar.bant.y) { bekleme += dt; if (bekleme >= 0.5f) { Basardi(); return; } }
            else bekleme = 0f;
            basinc = Mathf.Max(0f, basinc - (bsCikik ? 0.06f : 0.018f) * dt);
            if (bsCikik)
            {
                bsPuf -= dt;
                if (bsPuf <= 0f && basinc > 0.02f) { bsPuf = 0.2f; BsPuf(BsValfYeri() + new Vector2(-14f, 0f), new Vector2(-1f, 0.4f), 0.7f); }
            }
            if (basinc >= 1f) { Patla(); return; }
            BsGorsel(dt);
            BsHortumCiz();
        }

        /// Tam (ya da yeterli) vuruş bitti: fıss, titreşim, minder sarsılır; art arda iki aceleci vuruş hortumu valften fırlatır.
        void BsVurus(float ust)
        {
            float t = Time.unscaledTime;
            if (bsCikik)
            {
                // hortum valfte değil: hava boşa, hortumun ucundan püskürür
                Ses.Cal(Ses.Tur.Buhar, 0.45f, 1.3f);
                BsPuf(bsUcYer, new Vector2(1f, 0.6f), 1f);
                Tween.ShakeLocalPosition(bsUc, new Vector3(8, 6, 0), 0.25f, 14, useUnscaledTime: true);
                return;
            }
            Dunya23Ses.Cal("pompa_bas", Ses.Tur.Sur, Mathf.Lerp(0.6f, 1f, ust), 0.9f + basinc * 0.3f); // fıss (gerçek pompa kaydı)
            Titresim.Cal(Titresim.Tur.Hafif, Mathf.Clamp01(0.3f + basinc * 0.6f));
            Tween.PunchScale(sismeNesne, Vector3.one * 0.05f * ust, 0.25f, 6, useUnscaledTime: true);
            bsIbreV += 1.5f * ust; // ibre her vuruşta bir an ileri seğirir, sonra basınca oturur
            bool hizli = t - bsSonVurus < BsHizliAra && ust > 0.5f;
            bsSonVurus = t;
            bsHizli = hizli ? bsHizli + 1 : 0;
            if (bsHizli == 1)
            {
                // uyarı: hortum valfte sarsılır, valf tıkırdar
                Tween.ShakeLocalPosition(bsUc, new Vector3(7, 7, 0), 0.3f, 16, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Tik, 0.45f, 1.4f);
            }
            else if (bsHizli >= 2) BsHortumCik();
        }

        void BsHortumCik()
        {
            bsCikik = true; bsHizli = 0; bsPuf = 0f;
            basinc = Mathf.Max(0f, basinc - 0.05f); // fırlarken bir miktar hava kaçar
            Dunya23Ses.Cal("kablo_cek", Ses.Tur.Kapak, 0.8f, 1.2f); Ses.Cal(Ses.Tur.Buhar, 0.7f, 1.1f);
            Titresim.Cal(Titresim.Tur.Uyari);
            Tween.ShakeLocalPosition(panel, new Vector3(10, 4, 0), 0.3f, 12, useUnscaledTime: true);
            BsPuf(BsValfYeri(), new Vector2(-1f, 0.3f), 1.4f);
            var bas = bsUcYer; var son = BsValfYeri() + new Vector2(-10f, -150f);
            bsUcTw.Stop();
            bsUcTw = Tween.Custom(this, 0f, 1f, 0.4f, (p, u) => p.bsUcYer = Vector2.LerpUnclamped(bas, son, u) + new Vector2(0f, Mathf.Sin(u * Mathf.PI) * 70f), Ease.OutBack, useUnscaledTime: true);
            bsHale.gameObject.SetActive(true); bsHale.anchoredPosition = BsValfYeri();
            Tween.StopAll(bsHale);
            Tween.Scale(bsHale, Vector3.one * 0.8f, Vector3.one * 1.12f, 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            if (baslikYazi != null) baslikYazi.text = Dil.T("popup.pompaHortum", "Hortum çıktı! Valfe dokun, geri tak!");
        }

        void BsHortumTak()
        {
            bsCikik = false; bsHizli = 0; bsSonVurus = -10f;
            var bas = bsUcYer;
            bsUcTw.Stop();
            bsUcTw = Tween.Custom(this, 0f, 1f, 0.18f, (p, u) => p.bsUcYer = Vector2.Lerp(bas, p.BsValfYeri(), u), Ease.OutQuad, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, 0.7f, 1.3f); Titresim.Cal(Titresim.Tur.Orta);
            Tween.StopAll(bsHale); bsHale.gameObject.SetActive(false);
            Tween.PunchScale(bsValf, Vector3.one * 0.3f, 0.25f, 6, useUnscaledTime: true);
            if (baslikYazi != null) baslikYazi.text = PompaBaslik();
        }

        /// Kaçan hava: birkaç küçük beyaz bulut, verilen yöne savrulup açılarak söner.
        void BsPuf(Vector2 p, Vector2 yon, float guc)
        {
            for (int i = 0; i < 3; i++)
            {
                var b = Nokta("Hava", alan, p, 20f + i * 6f, new Color(1f, 1f, 1f, 0.75f));
                var hedef = p + (yon.normalized * (50f + i * 26f) + new Vector2(UnityEngine.Random.Range(-14f, 14f), UnityEngine.Random.Range(-10f, 18f))) * guc;
                Tween.UIAnchoredPosition(b, hedef, 0.5f, Ease.OutCubic, useUnscaledTime: true);
                Tween.Scale(b, Vector3.one * 0.6f, Vector3.one * (1.6f + i * 0.3f), 0.5f, Ease.OutCubic, useUnscaledTime: true);
                Tween.Alpha(b.GetComponent<Image>(), 0f, 0.5f, Ease.InQuad, useUnscaledTime: true);
                Tween.Delay(b, 0.55f, o => { if (o != null) Destroy(o.gameObject); }, useUnscaledTime: true);
            }
        }

        /// Sap, mil, ibre (yaylı), minder ve valf yerleri.
        void BsGorsel(float dt)
        {
            float hy = Mathf.Lerp(BsHAlt, BsHUst, bsH);
            bsSap.anchoredPosition = new Vector2(BsX, hy);
            bsMil.sizeDelta = new Vector2(16f, Mathf.Max(4f, hy - 128f - 18f));
            if (dt > 0f)
            {
                bsIbreV += ((basinc - bsIbreP) * 160f - bsIbreV * 16f) * dt;
                bsIbreP += bsIbreV * dt;
            }
            bsIbre.localEulerAngles = new Vector3(0f, 0f, BsAci(bsIbreP) - 90f);
            float s = Mathf.Lerp(0.35f, 1.12f, Mathf.Clamp01(basinc));
            sismeNesne.localScale = new Vector3(s, s * (0.85f + 0.15f * basinc), 1f);
            var v = BsValfYeri();
            bsValf.anchoredPosition = v;
            if (bsHale.gameObject.activeSelf) bsHale.anchoredPosition = v;
            if (!bsCikik && !bsUcTw.isAlive) bsUcYer = v;
        }

        /// Hortum: çıkıştan uca kübik eğri (yerde sürünüp kıvrılır); uç başlığı eğrinin yönüne döner.
        void BsHortumCiz()
        {
            int n = bsHortum.Count / 2; if (n < 2) return;
            var a = BsCikis; var b = bsUcYer + new Vector2(-22f, 0f);
            var c1 = a + new Vector2(110f, -40f); var c2 = b + new Vector2(-120f, bsCikik ? 40f : -90f);
            Vector2 sonTeg = Vector2.right;
            for (int k = 0; k < n; k++)
            {
                float t = k / (float)(n - 1), u = 1f - t;
                var p = u * u * u * a + 3 * u * u * t * c1 + 3 * u * t * t * c2 + t * t * t * b;
                bsHortum[k].anchoredPosition = p; bsHortum[n + k].anchoredPosition = p;
                if (k == n - 1) sonTeg = 3 * (b - c2);
            }
            bsUc.anchoredPosition = bsUcYer;
            bsUc.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(sonTeg.y, sonTeg.x) * Mathf.Rad2Deg);
        }
    }
}
