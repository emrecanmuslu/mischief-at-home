using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Pencere çeşitleri, 2. kısım (çeşitlendirme planı 81–100, 2026-12-28; `Tasarim/Cesitlendirme_Plani_62_120.md`).
    ///   Seviye           T2 Seviye tut: tıpalı kovaya kollu musluktan su; tıpa biraz sızdırır, kolu açıp kısarak suyu yeşil
    ///                    bantta 2 sn tut (tutunca anahtarlı mantar yüzeye çıkar). Taşarsa başarısız. (B2_SuVanasi "seviye=kova")
    ///   Kazi "firca"     D2 Fırça kazısı: kumu katman katman fırçala; hızlı sürersen kum geri akar, eşya gömülür (DedektorNokta "tur=firca")
    ///   Kazi "olta"      D3 Mıknatıslı olta: ipi indir, mıknatısı metale değdir, yavaşça çek; sallarsan ya da hızlı sararsan düşer
    ///   Frekans/Denge/Oklava/Sifre/Sulama çeşitleri: KecePopUp.Cesit3.cs ve Cesit4.cs.
    /// Pencerenin başarı/başarısızlık sonucu çağırana gider (SuKaldirma/DokunEsya, DedektorNokta, PopUpTetik).
    /// </summary>
    public partial class KecePopUp
    {
        string Cesit2Baslik()
        {
            switch (mod)
            {
                case PopUpModu.Seviye: return Dil.T("popup.seviye", "Musluğu açıp kıs: suyu yeşil çizgide tut!");
                case PopUpModu.Kazi when Tur == "olta": return Dil.T("popup.olta", "Mıknatısı indir, metale değdir, yavaşça çek: sallarsan düşer!");
                case PopUpModu.Kazi: return Dil.T("popup.firca", "Kumu yavaş yavaş fırçala: hızlı sürersen geri akar!");
            }
            return Cesit3Baslik();
        }

        bool Cesit2Kur()
        {
            switch (mod)
            {
                case PopUpModu.Seviye: SeviyeKur(); return true;
                case PopUpModu.Kazi when Tur == "olta": OltaKur(); return true;
                case PopUpModu.Kazi: FircaKur(); return true;
            }
            return Cesit3Kur();
        }

        bool Cesit2Basti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Seviye: svKolTut = y.x > 60f; return true;
                case PopUpModu.Kazi when Tur == "olta": oltaSon = y; return true;
                case PopUpModu.Kazi: fircaSon = y; fircaHizli = 0f; return true;
            }
            return Cesit3Basti(y);
        }

        bool Cesit2Kare(Vector2 y, bool bas, float dt)
        {
            switch (mod)
            {
                case PopUpModu.Seviye: SeviyeKare(y, bas, dt); return true;
                case PopUpModu.Kazi when Tur == "olta": OltaKare(y, bas, dt); return true;
                case PopUpModu.Kazi: FircaKare(y, bas, dt); return true;
            }
            return Cesit3Kare(y, bas, dt);
        }

        bool Cesit2Birakti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Seviye: svKolTut = false; return true;
                case PopUpModu.Kazi when Tur == "olta": return true;
                case PopUpModu.Kazi: if (fircaR != null) fircaR.gameObject.SetActive(false); return true;
            }
            return Cesit3Birakti(y);
        }

        /// Küçük keçe damla/parçacık: yer'den hedef'e düşer, solar, silinir (pencere zamanı durmuşken de akar).
        void Damla(Vector2 yer, Vector2 hedef, float cap, Color renk, float sure)
        {
            var d = Nokta("Damla", alan, yer, cap, renk);
            Tween.UIAnchoredPosition(d, hedef, sure, Ease.InQuad, useUnscaledTime: true);
            Tween.Alpha(d.GetComponent<Image>(), 0f, sure, Ease.InQuad, useUnscaledTime: true);
            Tween.Delay(d, sure + 0.05f, o => { if (o != null) Destroy(o.gameObject); }, useUnscaledTime: true);
        }

        static RectTransform Cubuk(string ad, Transform ust, Vector2 a, Vector2 b, float kalin, Color renk)
        {
            var c = Mekanik.Duz(ad, ust, new Vector2(kalin, 10f), renk); c.pivot = new Vector2(0.5f, 0f);
            CubukAyarla(c, a, b, kalin);
            return c;
        }

        static void CubukAyarla(RectTransform c, Vector2 a, Vector2 b, float kalin)
        {
            var d = b - a; c.anchoredPosition = a; c.sizeDelta = new Vector2(kalin, Mathf.Max(1f, d.magnitude));
            c.localEulerAngles = new Vector3(0, 0, -Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg);
        }

        RectTransform IlerlemeCubugu(Vector2 yer, float en, out RectTransform dolu)
        {
            var cer = Mekanik.Kece("Sure", alan, new Vector2(en, 30), new Color(0.86f, 0.84f, 0.78f), 15); cer.anchoredPosition = yer;
            dolu = Mekanik.Duz("Dolu", cer, new Vector2(0, 20), Mekanik.KeceYesil); dolu.anchorMin = dolu.anchorMax = new Vector2(0f, 0.5f);
            dolu.pivot = new Vector2(0f, 0.5f); dolu.anchoredPosition = new Vector2(5, 0);
            return cer;
        }

        // ------------------------------------------------------------------ T2 Seviye tut
        // Solda kova kesiti (dipte kırmızı tıpa, tıpanın altından damla damla sızar), üstte musluk ağzı; sağda musluğun kolu (dikey ray):
        // kol yukarı = çok su. Su seviyesi = akış − sızıntı; yeşil bantta toplam 2 sn kalınca anahtarlı mantar yüzer, başarı.
        // Kova taşarsa (seviye 1) başarısız. Bandın çok üstünde "Taşacak!" uyarısı.
        RectTransform svIc, svSu, svKol, svAkis, svMantar, svDolu; float svSeviye, svAkisH, svTut, svSonSes, svSonDamla, svSonUyari; bool svKolTut;
        const float SvKolX = 250f, SvKolAlt = -190f, SvKolUst = 170f, SvIcBoy = 410f, SvTutSure = 2f;
        static readonly Vector2 SvAgiz = new(-130f, 262f);

        void SeviyeKur()
        {
            var kova = Mekanik.Kece("Kova", alan, new Vector2(330, 470), new Color(0.60f, 0.64f, 0.68f), 30); kova.anchoredPosition = new Vector2(-130, -30);
            svIc = Mekanik.Kece("Ic", kova, new Vector2(290, 440), new Color(0.86f, 0.90f, 0.92f), 22, false, false); svIc.anchoredPosition = new Vector2(0, 5);
            svSu = Mekanik.Duz("Su", svIc, new Vector2(270, 0), new Color(0.36f, 0.62f, 0.85f, 0.92f));
            svSu.anchorMin = svSu.anchorMax = new Vector2(0.5f, 0f); svSu.pivot = new Vector2(0.5f, 0f); svSu.anchoredPosition = new Vector2(0, 10);
            var b = ayar.bant;
            var hedef = Mekanik.Duz("Hedef", svIc, new Vector2(290, (b.y - b.x) * SvIcBoy), new Color(0.45f, 0.75f, 0.42f, 0.28f));
            hedef.anchorMin = hedef.anchorMax = new Vector2(0.5f, 0f); hedef.pivot = new Vector2(0.5f, 0f); hedef.anchoredPosition = new Vector2(0, 10 + b.x * SvIcBoy);
            foreach (float s in new[] { b.x, b.y })
            {
                var c = Mekanik.Duz("Cizgi", svIc, new Vector2(300, 7), Mekanik.KeceYesil); c.anchorMin = c.anchorMax = new Vector2(0.5f, 0f);
                c.anchoredPosition = new Vector2(0, 10 + s * SvIcBoy);
            }
            // dipte tıpa (giderin üstünde), anahtarlı mantar tıpanın yanında yatar
            var tipa = Mekanik.Kece("Tipa", svIc, new Vector2(70, 30), new Color(0.62f, 0.20f, 0.18f), 12, false); tipa.anchorMin = tipa.anchorMax = new Vector2(0.5f, 0f); tipa.anchoredPosition = new Vector2(0, 22);
            svMantar = Mekanik.Duz("Mantar", svIc, new Vector2(10, 10), new Color(0, 0, 0, 0)); svMantar.anchorMin = svMantar.anchorMax = new Vector2(0.5f, 0f);
            Mekanik.Kece("Tapa", svMantar, new Vector2(64, 40), new Color(0.80f, 0.62f, 0.40f), 16).anchoredPosition = Vector2.zero;
            var anah = Mekanik.Kece("Anahtar", svMantar, new Vector2(22, 70), new Color(0.82f, 0.66f, 0.30f), 8, false); anah.anchoredPosition = new Vector2(0, -50);
            Mekanik.Kece("Dis", anah, new Vector2(26, 14), new Color(0.82f, 0.66f, 0.30f), 5, false, false).anchoredPosition = new Vector2(14, -20);
            // musluk: kolun rayından kovanın üstüne boru, ağız aşağı bakar
            Mekanik.Kece("Boru", alan, new Vector2(400, 34), new Color(0.72f, 0.72f, 0.74f), 17).anchoredPosition = new Vector2(55, SvAgiz.y + 26);
            Mekanik.Kece("Agiz", alan, new Vector2(46, 60), new Color(0.66f, 0.66f, 0.68f), 14).anchoredPosition = SvAgiz + new Vector2(0, 10);
            svAkis = Mekanik.Duz("Akis", alan, new Vector2(10, 10), new Color(0.45f, 0.70f, 0.92f, 0.85f)); svAkis.pivot = new Vector2(0.5f, 1f); svAkis.gameObject.SetActive(false);
            // kol: dikey ray, üstte "çok", altta "kapalı" (renkli noktalar)
            Mekanik.Kece("Ray", alan, new Vector2(56, SvKolUst - SvKolAlt + 60f), new Color(0.40f, 0.30f, 0.22f), 28).anchoredPosition = new Vector2(SvKolX, (SvKolUst + SvKolAlt) * 0.5f);
            for (int i = 0; i <= 4; i++)
                Nokta("Olcek", alan, new Vector2(SvKolX - 60f, Mathf.Lerp(SvKolAlt, SvKolUst, i / 4f)), 12f + i * 4f, i == 0 ? Mekanik.KeceKahve : new Color(0.45f, 0.70f, 0.92f));
            svKol = Mekanik.Kece("Kol", alan, new Vector2(140, 84), Mekanik.KeceKirmizi, 26);
            IlerlemeCubugu(new Vector2(-130, -292), 330f, out svDolu);
            svSeviye = 0f; svAkisH = 0f; svTut = 0f; svKolTut = false;
            SeviyeCiz();
        }

        void SeviyeCiz()
        {
            svKol.anchoredPosition = new Vector2(SvKolX, Mathf.Lerp(SvKolAlt, SvKolUst, svAkisH));
            float h = svSeviye * SvIcBoy;
            svSu.sizeDelta = new Vector2(270, h);
            // mantar yüzer: su dibi geçince yüzeyde salınır
            float my = Mathf.Max(70f, 10f + h - 6f + Mathf.Sin(Time.unscaledTime * 3f) * 3f);
            svMantar.anchoredPosition = new Vector2(70, my);
            // akış: ağızdan su yüzeyine (pencere koordinatında)
            bool akar = svAkisH > 0.03f;
            svAkis.gameObject.SetActive(akar);
            if (akar)
            {
                float yuzey = -30f - 220f + 5f + 10f + h; // kova merkezi -30, iç dip: -30 + 5 - 220
                svAkis.anchoredPosition = SvAgiz - new Vector2(0, 20);
                svAkis.sizeDelta = new Vector2(8f + svAkisH * 26f, Mathf.Max(10f, SvAgiz.y - 20f - yuzey));
            }
            svDolu.sizeDelta = new Vector2(320f * Mathf.Clamp01(svTut / SvTutSure), 20f);
        }

        void SeviyeKare(Vector2 y, bool bas, float dt)
        {
            if (bas && svKolTut)
            {
                float eski = svAkisH;
                svAkisH = Mathf.Clamp01(Mathf.InverseLerp(SvKolAlt, SvKolUst, y.y));
                if (Mathf.FloorToInt(svAkisH * 8f) != Mathf.FloorToInt(eski * 8f)) { Ses.Cal(Ses.Tur.Tik, 0.35f, 0.9f + svAkisH * 0.5f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
            }
            float sizinti = svSeviye > 0.02f ? 0.055f : 0f;
            svSeviye = Mathf.Max(0f, svSeviye + (svAkisH * 0.30f - sizinti) * dt);
            float t = Time.unscaledTime;
            if (svAkisH > 0.05f && t - svSonSes > 0.3f) { svSonSes = t; Dunya23Ses.Cal("su_dolum", Ses.Tur.Sur, 0.15f + svAkisH * 0.35f, 0.85f + svSeviye * 0.4f); }
            // sızıntı: tıpanın altından damla
            if (sizinti > 0f && t - svSonDamla > 0.5f)
            {
                svSonDamla = t;
                Damla(new Vector2(-130, -258), new Vector2(-130 + Random.Range(-8f, 8f), -300), 14f, new Color(0.45f, 0.70f, 0.92f, 0.9f), 0.35f);
            }
            var b = ayar.bant;
            if (svSeviye >= b.x && svSeviye <= b.y) svTut += dt; else svTut = Mathf.Max(0f, svTut - dt * 0.6f);
            if (svSeviye > b.y + 0.1f && t - svSonUyari > 1.6f) { svSonUyari = t; Uyar(Dil.T("popup.seviyeTasacak", "Taşacak! Musluğu kıs!"), 1.2f); Titresim.Cal(Titresim.Tur.Uyari); }
            SeviyeCiz();
            if (svTut >= SvTutSure)
            {
                basili = false; svAkisH = 0f; SeviyeCiz();
                Dunya23Ses.Cal("su_yuzdu", Ses.Tur.Tepki, 0.9f);
                Tween.PunchScale(svMantar, Vector3.one * 0.3f, 0.3f, 6, useUnscaledTime: true);
                DamgaBas(Dil.T("popup.aynaTamam", "TAMAM!"), new Vector2(160, -40));
                Basardi();
                return;
            }
            if (svSeviye >= 1f)
            {
                svSeviye = 1f; SeviyeCiz();
                for (int i = 0; i < 8; i++) Damla(new Vector2(-130 + (i % 2 == 0 ? -150 : 150), 205), new Vector2(-130 + (i % 2 == 0 ? -230 : 230) + Random.Range(-30f, 30f), -280), 20f, new Color(0.45f, 0.70f, 0.92f, 0.9f), 0.6f);
                Ses.Cal(Ses.Tur.SuSicrama, 0.9f);
                basili = false; Tasti();
            }
        }

        // ------------------------------------------------------------------ D2 Fırça kazısı
        // Kum kesiti 10x7 göz; her göz 3 katman. Parmakla fırçalanan gözün katmanı sürtündükçe incelir (fırça sesi, kum tozu).
        // Parmak çok hızlı giderse (> 2300 px/sn, 0,12 sn) kum geri akar: çevredeki gözler bir katman kalınlaşır, eşya biraz gömülür.
        // Eşyanın üstündeki gözlerin %80'i açılınca eşya görünür, başarı (tuzakta yaylı palyaço fırlar: sonuç yine 1, ceza dünyada).
        const int FcX = 10, FcY = 7; const float FcG = 64f, FcH = 58f;
        Image[] fircaGoz; float[] fircaKat; bool[] fircaUst; RectTransform fircaR, fircaEsya; Vector2 fircaSon; float fircaHizli, fircaSonSes, fircaSonUyari;
        static readonly Color[] KumKat = { new(0, 0, 0, 0), new(0.95f, 0.87f, 0.68f, 0.88f), new(0.90f, 0.79f, 0.57f, 1f), new(0.84f, 0.71f, 0.48f, 1f) };

        void FircaKur()
        {
            var kutu = Mekanik.Kece("Kutu", alan, new Vector2(FcX * FcG + 40f, FcY * FcH + 40f), new Color(0.62f, 0.44f, 0.28f), 26); kutu.anchoredPosition = new Vector2(0, -20);
            var zemin = Mekanik.Duz("Zemin", alan, new Vector2(FcX * FcG, FcY * FcH), new Color(0.78f, 0.64f, 0.42f)); zemin.anchoredPosition = new Vector2(0, -20);
            // gömülü eşya: tohuma göre bir yerde (kenarlardan uzak)
            var r = new System.Random(ayar.tohum * 31 + 7);
            var ep = new Vector2((r.Next(3) - 1) * 150f + 10f, -20f + (r.Next(3) - 1) * 70f);
            fircaEsya = KaziEsyaCiz(ep);
            fircaGoz = new Image[FcX * FcY]; fircaKat = new float[FcX * FcY]; fircaUst = new bool[FcX * FcY];
            for (int j = 0; j < FcY; j++)
                for (int i = 0; i < FcX; i++)
                {
                    int k = j * FcX + i;
                    var p = new Vector2(-FcX * FcG * 0.5f + FcG * (i + 0.5f), -20f - FcY * FcH * 0.5f + FcH * (j + 0.5f));
                    var g = Mekanik.Duz("Kum", alan, new Vector2(FcG + 2f, FcH + 2f), KumKat[3]); g.anchoredPosition = p;
                    g.GetComponent<Image>().sprite = Daire(); g.sizeDelta = new Vector2(FcG * 1.25f, FcH * 1.3f); // yuvarlak öbekler üst üste: kum tümseği
                    fircaGoz[k] = g.GetComponent<Image>(); fircaKat[k] = 3f;
                    fircaUst[k] = Mathf.Abs(p.x - ep.x) < 95f && Mathf.Abs(p.y - ep.y) < 60f;
                }
            fircaR = Mekanik.Duz("Firca", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Sap", fircaR, new Vector2(34, 150), new Color(0.62f, 0.42f, 0.26f), 14).anchoredPosition = new Vector2(30, 95);
            Mekanik.Kece("Kil", fircaR, new Vector2(110, 46), new Color(0.30f, 0.24f, 0.18f), 12).anchoredPosition = new Vector2(0, 10);
            fircaR.localEulerAngles = new Vector3(0, 0, -18f); fircaR.gameObject.SetActive(false);
        }

        /// Gömülü eşyanın keçe çizimi: hedefte eşyanın türüne göre (kürek, kabuk, anahtar; bilinmeyen: pirinç parıltılı eşya),
        /// tuzakta kırmızı yaylı kutu.
        RectTransform KaziEsyaCiz(Vector2 yer)
        {
            var e = Mekanik.Duz("Esya", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); e.anchoredPosition = yer;
            Color pirinc = new(0.86f, 0.68f, 0.30f), metal = new(0.70f, 0.72f, 0.76f);
            if (!ayar.kaziHedef)
            {
                Mekanik.Kece("Kutu", e, new Vector2(120, 110), Mekanik.KeceKirmizi, 14).anchoredPosition = Vector2.zero;
                Mekanik.Kece("Serit", e, new Vector2(124, 24), Mekanik.KeceSari, 8, false, false).anchoredPosition = new Vector2(0, 20);
                Mekanik.Yazi("Soru", e, new Vector2(80, 70), new Vector2(0, -12), 52, Color.white, "?");
                return e;
            }
            switch (ayar.kaziEsya)
            {
                case "kurek":
                    Mekanik.Kece("Sap", e, new Vector2(150, 22), new Color(0.62f, 0.42f, 0.26f), 10).anchoredPosition = new Vector2(-40, 0);
                    Mekanik.Kece("Agiz", e, new Vector2(80, 70), metal, 26).anchoredPosition = new Vector2(60, 0);
                    break;
                case "kabuk":
                    Mekanik.Kece("Kabuk", e, new Vector2(120, 100), new Color(0.98f, 0.80f, 0.72f), 50).anchoredPosition = Vector2.zero;
                    for (int i = -2; i <= 2; i++) Cubuk("Cizgi", e, new Vector2(0, -44), new Vector2(i * 22f, 40), 6f, new Color(0.88f, 0.58f, 0.50f));
                    break;
                default: // anahtar ya da pirinç eşya
                    Mekanik.Kece("Halka", e, new Vector2(64, 64), pirinc, 32).anchoredPosition = new Vector2(-55, 0);
                    Mekanik.Kece("Delik", e, new Vector2(26, 26), new Color(0.78f, 0.64f, 0.42f), 13, false, false).anchoredPosition = new Vector2(-55, 0);
                    Mekanik.Kece("Govde", e, new Vector2(110, 22), pirinc, 8).anchoredPosition = new Vector2(20, 0);
                    Mekanik.Kece("Dis", e, new Vector2(20, 30), pirinc, 4, false).anchoredPosition = new Vector2(62, -18);
                    break;
            }
            return e;
        }

        void FircaKare(Vector2 y, bool bas, float dt)
        {
            if (!bas || dt <= 0f) return;
            fircaR.gameObject.SetActive(true); fircaR.anchoredPosition = y;
            float yol = (y - fircaSon).magnitude; float hiz = yol / dt; fircaSon = y;
            float t = Time.unscaledTime;
            if (hiz > 2300f) fircaHizli += dt; else fircaHizli = Mathf.Max(0f, fircaHizli - dt);
            if (fircaHizli > 0.12f)
            {
                fircaHizli = 0f;
                if (t - fircaSonUyari > 0.7f)
                {
                    fircaSonUyari = t;
                    // kum geri akar: parmağın çevresi bir katman kalınlaşır, eşya biraz daha gömülür
                    for (int k = 0; k < fircaGoz.Length; k++)
                        if ((fircaGoz[k].rectTransform.anchoredPosition - y).magnitude < 150f) { fircaKat[k] = Mathf.Min(3f, Mathf.Floor(fircaKat[k]) + 1f); KumBoya(k); }
                    Uyar(Dil.T("popup.fircaHizli", "Çok hızlı! Kum geri aktı."), 1.1f);
                    Ses.Cal(Ses.Tur.KumDokulme, 0.7f, 0.8f); Titresim.Cal(Titresim.Tur.Uyari);
                    Tween.ShakeLocalPosition(fircaEsya, new Vector3(6f, 6f, 0f), 0.3f, 14, useUnscaledTime: true);
                }
                return;
            }
            if (yol < 0.5f) return;
            bool sildi = false;
            for (int k = 0; k < fircaGoz.Length; k++)
            {
                if (fircaKat[k] <= 0f) continue;
                float d = (fircaGoz[k].rectTransform.anchoredPosition - y).magnitude; if (d > 62f) continue;
                int once = Mathf.CeilToInt(fircaKat[k]);
                fircaKat[k] = Mathf.Max(0f, fircaKat[k] - yol * 0.0042f * (1f - d / 80f));
                if (Mathf.CeilToInt(fircaKat[k]) != once)
                {
                    KumBoya(k); sildi = true;
                    var p = fircaGoz[k].rectTransform.anchoredPosition;
                    Damla(p, p + new Vector2(Random.Range(-70f, 70f), Random.Range(10f, 60f)), 14f, KumKat[2], 0.45f);
                }
            }
            if (t - fircaSonSes > 0.14f) { fircaSonSes = t; Ses.Cal(Ses.Tur.KumDokulme, 0.22f, 1.3f + Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.15f); }
            if (sildi) { Ses.Cal(Ses.Tur.Tik, 0.25f, 1.6f); FircaDenetle(); }
        }

        void KumBoya(int k)
        {
            int kat = Mathf.CeilToInt(fircaKat[k]);
            fircaGoz[k].color = KumKat[Mathf.Clamp(kat, 0, 3)];
            fircaGoz[k].gameObject.SetActive(kat > 0);
        }

        void FircaDenetle()
        {
            int ust = 0, acik = 0;
            for (int k = 0; k < fircaKat.Length; k++) if (fircaUst[k]) { ust++; if (fircaKat[k] <= 0f) acik++; }
            if (ust == 0 || acik < ust * 0.8f) return;
            basili = false; fircaR.gameObject.SetActive(false);
            for (int k = 0; k < fircaKat.Length; k++) if (fircaUst[k] && fircaKat[k] > 0f) { fircaKat[k] = 0f; KumBoya(k); }
            Tween.PunchScale(fircaEsya, Vector3.one * 0.25f, 0.35f, 6, useUnscaledTime: true);
            if (!ayar.kaziHedef) { Dunya23Ses.Cal("palyaco_boing", Ses.Tur.Zipla, 0.9f); KaziTuzakKapat(); return; }
            Ses.Cal(Ses.Tur.Isilti, 0.8f, 1.1f);
            DamgaBas(Dil.T("popup.bulundu", "BULUNDU!"), new Vector2(170, 220));
            Basardi();
        }

        /// Tuzak kutusu açıldı: yaylı palyaço fırlar (keçe), pencere kısa sarsılıp kapanır. Sonuç 1: dünyadaki DedektorNokta açılır,
        /// tuzak fırlar ve süre cezası dünyada işler.
        void KaziTuzakKapat()
        {
            if (kapaniyor) return;
            kapaniyor = true;
            var e = oltaEsya != null ? oltaEsya : fircaEsya;
            if (e != null)
            {
                var bas = Mekanik.Kece("Palyaco", e, new Vector2(80, 80), new Color(0.98f, 0.86f, 0.74f), 40); bas.anchoredPosition = new Vector2(0, 40);
                Mekanik.Kece("Burun", bas, new Vector2(26, 26), Mekanik.KeceKirmizi, 13, false, false).anchoredPosition = Vector2.zero;
                Tween.UIAnchoredPosition(bas, new Vector2(0, 150), 0.25f, Ease.OutBack, useUnscaledTime: true);
            }
            Titresim.Cal(Titresim.Tur.Uyari);
            Tween.ShakeLocalPosition(panel, new Vector3(16, 8, 0), 0.4f, 12, useUnscaledTime: true);
            Tween.Delay(this, 0.8f, p => p.Kapat(1), useUnscaledTime: true);
        }

        // ------------------------------------------------------------------ D3 Mıknatıslı olta
        // Hediye kutusunun içi (yan kesit, kâğıt kırpıntıları), üstte makara. Parmağın x'i ipin asılı olduğu yeri, y'si ip boyunu
        // belirler (makara en çok 650 px/sn sarar/salar). Mıknatıs sarkaç gibi salınır: elin hızlı yana gidişi salınımı büyütür.
        // Mıknatıs dipteki metale değince "tık" yapışır; çekerken salınım çok büyürse ya da hızlı sararsan düşer (dibe geri).
        // Yukarı varınca başarı; künyede şifre varsa pencere künyeyi gösterip biraz açık kalır. Tuzak kutuda palyaço fırlar.
        RectTransform oltaIp, oltaMik, oltaEsya; Vector2 oltaSon, oltaEsyaYer; float oltaEl, oltaElHiz, oltaBoy, oltaAci, oltaAciHiz, oltaSonTik;
        bool oltaTuttu; int oltaDustu;
        const float OltaUstY = 250f, OltaDipY = -255f;

        void OltaKur()
        {
            var kutu = Mekanik.Kece("Kutu", alan, new Vector2(600, 470), new Color(0.36f, 0.62f, 0.72f), 24); kutu.anchoredPosition = new Vector2(0, -60);
            Mekanik.Kece("Ic", kutu, new Vector2(550, 430), new Color(0.20f, 0.18f, 0.20f), 16, false, false).anchoredPosition = new Vector2(0, -6);
            Mekanik.Kece("Kurdele", kutu, new Vector2(60, 470), Mekanik.KeceSari, 10, false, false).anchoredPosition = new Vector2(-200, 0);
            var r = new System.Random(ayar.tohum * 13 + 5);
            Color[] kagit = { Mekanik.KeceSari, Mekanik.KeceKirmizi, new(0.45f, 0.70f, 0.42f), new(0.96f, 0.91f, 0.80f), new(0.55f, 0.62f, 0.88f) };
            oltaEsyaYer = new Vector2((r.Next(4) - 1) * 80f, OltaDipY + 30f); // -80..160: soldaki kurdeleyle çakışmaz
            if (ayar.kaziHedef && !string.IsNullOrEmpty(ayar.kod))
            {
                oltaEsya = Mekanik.Duz("Esya", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); oltaEsya.anchoredPosition = oltaEsyaYer;
                KunyeYazisi(oltaEsya, ayar.kod, true);
            }
            else oltaEsya = KaziEsyaCiz(oltaEsyaYer);
            // kırpıntılar eşyanın önünde (eşya yarı gömülü görünür)
            for (int i = 0; i < 16; i++)
            {
                var k = Mekanik.Kece("Kirpinti", alan, new Vector2(46 + r.Next(30), 14), kagit[r.Next(kagit.Length)], 6, false, false);
                k.anchoredPosition = new Vector2(-250 + r.Next(500), OltaDipY - 10 + r.Next(40)); k.localEulerAngles = new Vector3(0, 0, r.Next(180));
            }
            // makara ve ip
            Mekanik.Kece("Makara", alan, new Vector2(110, 70), new Color(0.62f, 0.42f, 0.26f), 30).anchoredPosition = new Vector2(0, OltaUstY + 30f);
            oltaIp = Mekanik.Duz("Ip", alan, new Vector2(5, 10), new Color(0.95f, 0.93f, 0.86f)); oltaIp.pivot = new Vector2(0.5f, 0f);
            oltaMik = Mekanik.Duz("Miknatis", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("U", oltaMik, new Vector2(70, 60), Mekanik.KeceKirmizi, 24).anchoredPosition = new Vector2(0, -24);
            Mekanik.Kece("Bosluk", oltaMik, new Vector2(30, 36), new Color(0.20f, 0.18f, 0.20f), 10, false, false).anchoredPosition = new Vector2(0, -38);
            foreach (float x in new[] { -22f, 22f }) Mekanik.Kece("Uc", oltaMik, new Vector2(26, 18), new Color(0.78f, 0.80f, 0.84f), 4, false, false).anchoredPosition = new Vector2(x, -54);
            oltaEl = 0f; oltaElHiz = 0f; oltaBoy = 90f; oltaAci = 0f; oltaAciHiz = 0f; oltaTuttu = false; oltaDustu = 0;
            OltaCiz();
        }

        /// Pirinç künyeye şifre rakamları (S92 şifreli kilit). buyuk: olta penceresinde okunaklı.
        static void KunyeYazisi(RectTransform e, string kod, bool buyuk)
        {
            var k = Mekanik.Kece("Kunye", e, buyuk ? new Vector2(170, 86) : new Vector2(200, 100), new Color(0.86f, 0.68f, 0.30f), 18); k.anchoredPosition = new Vector2(10, 0);
            Mekanik.Kece("Delik", k, new Vector2(20, 20), new Color(0.40f, 0.30f, 0.20f), 10, false, false).anchoredPosition = new Vector2(buyuk ? -66 : -78, 0);
            Mekanik.Yazi("Kod", k, new Vector2(buyuk ? 120 : 150, 70), new Vector2(12, 0), buyuk ? 46 : 54, new Color(0.36f, 0.24f, 0.12f), string.Join(" ", kod.ToCharArray()));
        }

        Vector2 OltaUc => new Vector2(oltaEl, OltaUstY) + new Vector2(Mathf.Sin(oltaAci), -Mathf.Cos(oltaAci)) * oltaBoy;

        void OltaCiz()
        {
            var uc = OltaUc;
            CubukAyarla(oltaIp, new Vector2(oltaEl, OltaUstY), uc, 5f);
            oltaMik.anchoredPosition = uc; oltaMik.localEulerAngles = new Vector3(0, 0, oltaAci * Mathf.Rad2Deg);
            if (oltaTuttu) { oltaEsya.anchoredPosition = uc + new Vector2(0, -70f); oltaEsya.localEulerAngles = oltaMik.localEulerAngles; }
        }

        void OltaKare(Vector2 y, bool bas, float dt)
        {
            if (dt <= 0f) return;
            float eskiEl = oltaEl, eskiBoy = oltaBoy;
            if (bas)
            {
                float hedefEl = Mathf.Clamp(y.x, -240f, 240f);
                oltaEl = Mathf.MoveTowards(oltaEl, hedefEl, 1400f * dt);
                float hedefBoy = Mathf.Clamp(OltaUstY - y.y, 60f, OltaUstY - OltaDipY + 10f);
                oltaBoy = Mathf.MoveTowards(oltaBoy, hedefBoy, 650f * dt);
            }
            float elHiz = (oltaEl - eskiEl) / dt, elIvme = (elHiz - oltaElHiz) / dt; oltaElHiz = elHiz;
            // sarkaç: yerçekimi + sönüm + elin ivmesi (asılma noktası hızlanınca ip geride kalır)
            oltaAciHiz += (-9.5f * Mathf.Sin(oltaAci) * 300f / Mathf.Max(80f, oltaBoy) - 1.6f * oltaAciHiz - elIvme * 0.0035f) * dt;
            oltaAci = Mathf.Clamp(oltaAci + oltaAciHiz * dt, -1.2f, 1.2f);
            float sarHiz = (eskiBoy - oltaBoy) / dt; // + yukarı sarma
            float t = Time.unscaledTime;
            if (Mathf.Abs(oltaBoy - eskiBoy) > 0.5f && t - oltaSonTik > 0.09f) { oltaSonTik = t; Ses.Cal(Ses.Tur.Tik, 0.18f, 1.7f); }
            var uc = OltaUc;
            if (!oltaTuttu)
            {
                float d = (uc + new Vector2(0, -60f) - oltaEsyaYer).magnitude;
                if (!ayar.kaziHedef && d < 90f) { Dunya23Ses.Cal("palyaco_boing", Ses.Tur.Zipla, 0.9f); KaziTuzakKapat(); return; }
                if (d < 55f)
                {
                    oltaTuttu = true;
                    Ses.Cal(Ses.Tur.Tik, 0.9f, 0.7f); Titresim.Cal(Titresim.Tur.Orta, 0.6f);
                    Uyar(Dil.T("popup.oltaYapisti", "Yapıştı! Şimdi yavaşça yukarı çek."), 1.4f);
                }
            }
            else
            {
                if (Mathf.Abs(oltaAciHiz) > 3.4f || sarHiz > 560f)
                {
                    oltaTuttu = false; oltaDustu++;
                    var e = oltaEsya; var yer = oltaEsyaYer;
                    Tween.StopAll(e);
                    Tween.UIAnchoredPosition(e, yer, 0.45f, Ease.InQuad, useUnscaledTime: true);
                    Tween.LocalEulerAngles(e, e.localEulerAngles, Vector3.zero, 0.45f, useUnscaledTime: true);
                    Uyar(sarHiz > 560f ? Dil.T("popup.oltaHizli", "Çok hızlı çektin, düştü!") : Dil.T("popup.oltaSalla", "Salladın, düştü!"), 1.3f);
                    Ses.Cal(Ses.Tur.Kagit, 0.7f, 0.9f); Titresim.Cal(Titresim.Tur.Uyari);
                    ayar.gurultu?.Invoke(0.08f);
                }
                else if (oltaBoy <= 70f)
                {
                    OltaCiz(); basili = false;
                    Tween.PunchScale(oltaEsya, Vector3.one * 0.25f, 0.35f, 6, useUnscaledTime: true);
                    Ses.Cal(Ses.Tur.Isilti, 0.8f, 1.1f);
                    if (!string.IsNullOrEmpty(ayar.kod))
                    {
                        // şifre künyesi: oyuncu rakamları okusun diye pencere biraz daha açık kalır
                        kapaniyor = true; Ses.Cal(Ses.Tur.Yildiz, 0.9f); Titresim.Cal(Titresim.Tur.Orta);
                        DamgaBas(Dil.F("popup.sifreBulundu", "ŞİFRE: {0}", string.Join("-", ayar.kod.ToCharArray())), new Vector2(0, -150));
                        Tween.Delay(this, 2.2f, p => p.Kapat(1), useUnscaledTime: true);
                        return;
                    }
                    DamgaBas(Dil.T("popup.bulundu", "BULUNDU!"), new Vector2(0, -150));
                    Basardi();
                    return;
                }
            }
            OltaCiz();
        }
    }
}
