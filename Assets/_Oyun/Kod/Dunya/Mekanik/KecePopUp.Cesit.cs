using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Pencere çeşitleri (çeşitlendirme planı 62–80, kullanıcı onaylı 2026-12-28; `Tasarim/Cesitlendirme_Plani_62_120.md`).
    /// Aynı mekanik, farklı oynanış: yerleşim durumundaki "tur=" ayarı (PopUpAyar.tur) çeşidi seçer; bölüm verisi yalnız durum satırında değişir.
    ///   Fermuar  "cift"        F2 Çift kızak: iki baş iki uçtan ortaya; biri öbürünü çok geçerse kumaş toplanır, takılır
    ///            "citcit"      F3 Çıtçıt sırası: numaralı çıtçıtlara sırayla basılı tutup bastır; yanlış sıra sallanır
    ///   BuharSil "cekpas"      S2 Çekpas: yukarıdan aşağı düz şeritler; yana kayarsa damla geri akar, buğu yeniden belirir
    ///            "sprey"       S3 Sprey + ovala: önce sık, sonra bezle daire çizerek ovala; kuru silmek iz bırakır
    ///   Kablo    "dolasik"     E2 Dolaşık: önce düğümleri çekip çöz, sonra doğru fişi çek (düğüm varken fiş gerilir, çıkmaz)
    ///            "zamanlayici" E3 Zamanlayıcı halkası: kırmızı "kapalı" dilimindeki dişlere bas; cihaz kapanır
    ///   Pompa    "ayak" P3, "elektrik" P4 (KecePopUp.Pompa.cs) · Kilit K1/K2 (KecePopUp.Kilit.cs) · Koku V2/V3/V4 (KecePopUp.Koku.cs)
    /// Başarı/başarısızlık olayları ortak pencereninkilerle aynıdır (fermuarKapali, buharSilindi, kabloCekildi...).
    /// </summary>
    public partial class KecePopUp
    {
        string Tur => ayar.tur ?? "";
        bool CiftMi => mod == PopUpModu.Fermuar && Tur == "cift" && !ayar.ac;

        string CesitBaslik()
        {
            switch (mod)
            {
                case PopUpModu.Fermuar when CiftMi: return Dil.T("popup.fermuarCift", "İki başı sırayla ortaya çek: biri öbürünü geçmesin!");
                case PopUpModu.Fermuar when Tur == "citcit": return Dil.T("popup.citcit", "Çıtçıtlara sırayla basılı tut: 1, 2, 3…");
                case PopUpModu.BuharSil when Tur == "cekpas": return Dil.T("popup.cekpas", "Çekpası yukarıdan aşağı dümdüz çek!");
                case PopUpModu.BuharSil when Tur == "sprey": return Dil.T("popup.sprey", "Önce sık, sonra bezle daire çizerek ovala!");
                case PopUpModu.Kablo when Tur == "dolasik": return Dil.T("popup.kabloDolasik", "Önce düğümleri çekip çöz, sonra parlayan cihazın fişini çek!");
                case PopUpModu.Kablo when Tur == "zamanlayici": return Dil.T("popup.kabloZaman", "Kırmızı dilimdeki dişlere bas: cihaz kapansın!");
                case PopUpModu.Kilit: return KilitBaslik();
                case PopUpModu.Koku: return KokuBaslik();
            }
            return Cesit2Baslik();
        }

        bool CesitKur()
        {
            switch (mod)
            {
                case PopUpModu.Fermuar when CiftMi: CiftKur(); return true;
                case PopUpModu.Fermuar when Tur == "citcit": CitcitKur(); return true;
                case PopUpModu.BuharSil when Tur == "cekpas": BuharKur(); CekpasKur(); return true;
                case PopUpModu.BuharSil when Tur == "sprey": BuharKur(); SpreyKur(); return true;
                case PopUpModu.Kablo when Tur == "dolasik": KabloKur(); DugumKur(); return true;
                case PopUpModu.Kablo when Tur == "zamanlayici": ZHalkaKur(); return true;
                case PopUpModu.Kilit: KilitKur(); return true;
                case PopUpModu.Koku: KokuKur(); return true;
            }
            return Cesit2Kur();
        }

        bool CesitBasti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Fermuar when CiftMi: CiftBasti(y); return true;
                case PopUpModu.Fermuar when Tur == "citcit": CitcitBasti(y); return true;
                case PopUpModu.BuharSil when Tur == "cekpas": cekpasSon = y; return true;
                case PopUpModu.BuharSil when Tur == "sprey": SpreyBasti(y); return true;
                case PopUpModu.Kablo when Tur == "dolasik": return DugumBasti(y);
                case PopUpModu.Kablo when Tur == "zamanlayici": ZHalkaBasti(y); return true;
                case PopUpModu.Kilit: KilitBasti(y); return true;
                case PopUpModu.Koku: KokuBasti(y); return true;
            }
            return Cesit2Basti(y);
        }

        bool CesitKare(Vector2 y, bool bas, float dt)
        {
            UyarDenetle();
            switch (mod)
            {
                case PopUpModu.Fermuar when CiftMi: if (bas) CiftCek(y, dt); return true;
                case PopUpModu.Fermuar when Tur == "citcit": CitcitKare(y, bas, dt); return true;
                case PopUpModu.BuharSil when Tur == "cekpas": CekpasKare(y, bas, dt); return true;
                case PopUpModu.BuharSil when Tur == "sprey": SpreyKare(y, bas, dt); return true;
                case PopUpModu.Kablo when Tur == "dolasik": return DugumKare(y, bas);
                case PopUpModu.Kablo when Tur == "zamanlayici": return true;
                case PopUpModu.Kilit: KilitKare(y, bas, dt); return true;
                case PopUpModu.Koku: KokuKare(y, bas, dt); return true;
            }
            return Cesit2Kare(y, bas, dt);
        }

        bool CesitBirakti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Fermuar when CiftMi: ciftTutulan = -1; return true;
                case PopUpModu.Fermuar when Tur == "citcit": CitcitBirakti(); return true;
                case PopUpModu.BuharSil when Tur == "cekpas" || Tur == "sprey": if (cekpas != null) cekpas.gameObject.SetActive(Tur == "cekpas"); return true;
                case PopUpModu.Kablo when Tur == "dolasik": return DugumBirakti();
                case PopUpModu.Kablo when Tur == "zamanlayici": return true;
                case PopUpModu.Kilit: KilitBirakti(y); return true;
                case PopUpModu.Koku: KokuBirakti(y); return true;
            }
            return Cesit2Birakti(y);
        }

        /// Başlığı bir an başka bir uyarıya çevirip sallar, sonra eski başlığa döner (çeşitlerin "dikkat" anı).
        void Uyar(string yazi, float sure = 1.4f)
        {
            if (baslikYazi == null) return;
            var eski = CesitBaslik() ?? baslikYazi.text;
            baslikYazi.text = yazi; baslikYazi.color = Mekanik.KeceKirmizi;
            Tween.StopAll(baslikYazi.rectTransform);
            Tween.PunchScale(baslikYazi.rectTransform, Vector3.one * 0.08f, 0.3f, 6, useUnscaledTime: true);
            uyarEski = eski; uyarBitis = Time.unscaledTime + sure; // eski başlığa dönüş her karede denetlenir (pencere kapanırsa iz bırakmaz)
        }
        string uyarEski; float uyarBitis = -1f;
        void UyarDenetle()
        {
            if (uyarBitis < 0f || Time.unscaledTime < uyarBitis) return;
            uyarBitis = -1f;
            if (baslikYazi != null && !kapaniyor) { baslikYazi.text = uyarEski; baslikYazi.color = Mekanik.KeceKahve; }
        }

        // ------------------------------------------------------------------ F2 Çift kızak
        // İki baş iki uçtan (sol başlık mavi-gri, sağ başlık sarı) ortaya çekilir; geçtikleri dişler kapanır. Tek parmakla sırayla:
        // biri öbürünün 190 px'ten fazla önüne geçerse kumaş toplanır, öndeki baş takılır (sallanır, "çıt"), öbürü yetişince çözülür.
        // Ortada buluşunca (aralık < 34 px) "çıt" ve başarı. Sessiz modda hızlı çekiş yine gürültü yapar.
        RectTransform surgu2; float ciftSag; int ciftTutulan = -1; float ciftSonUyari = -10f;
        const float CiftFark = 190f;

        void CiftKur()
        {
            FermuarKur();
            surgu2 = Mekanik.Duz("Surgu2", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Govde", surgu2, new Vector2(54, 44), new Color(0.72f, 0.72f, 0.75f), 12).anchoredPosition = Vector2.zero;
            var cek = Mekanik.Kece("Cekme", surgu2, new Vector2(40, 84), Mekanik.KeceSari, 18); cek.anchoredPosition = new Vector2(0, -62);
            Mekanik.Kece("Delik", cek, new Vector2(16, 26), new Color(0.30f, 0.46f, 0.60f), 8, false, false).anchoredPosition = new Vector2(0, -18);
            ilerleme = Sol; ciftSag = Sag; ciftTutulan = -1;
            CiftCiz();
        }

        void CiftCiz()
        {
            for (int i = 0; i < disUst.Count; i++)
            {
                float x = Sol + 10f + i * 22f; bool kapali = x < ilerleme || x > ciftSag;
                float ara = kapali ? 6f : 22f;
                disUst[i].anchoredPosition = new Vector2(x, FermY + ara); disAlt[i].anchoredPosition = new Vector2(x + 11f, FermY - ara);
            }
            icAralik.sizeDelta = new Vector2(Mathf.Max(0f, ciftSag - ilerleme), 26f); icAralik.anchoredPosition = new Vector2((ilerleme + ciftSag) * 0.5f, FermY);
            surgu.anchoredPosition = new Vector2(ilerleme, FermY); surgu2.anchoredPosition = new Vector2(ciftSag, FermY);
        }

        void CiftBasti(Vector2 y)
        {
            ciftTutulan = -1;
            if (Mathf.Abs(y.y - FermY) > 170f) return;
            float dSol = Mathf.Abs(y.x - ilerleme), dSag = Mathf.Abs(y.x - ciftSag);
            if (Mathf.Min(dSol, dSag) > 110f) return;
            ciftTutulan = dSol <= dSag ? 0 : 1;
            Ses.Cal(Ses.Tur.Tik, 0.3f, 1.2f);
        }

        void CiftCek(Vector2 y, float dt)
        {
            if (ciftTutulan < 0 || Mathf.Abs(y.y - FermY) > 200f) return;
            float ilerSol = ilerleme - Sol, ilerSag = Sag - ciftSag;
            float onceki = ciftTutulan == 0 ? ilerleme : ciftSag, yeni;
            if (ciftTutulan == 0)
            {
                if (y.x <= ilerleme) return;
                float sinir = Mathf.Min(ciftSag - 30f, Sol + ilerSag + CiftFark); // öbür başın en çok CiftFark önüne
                yeni = Mathf.Min(y.x, sinir);
                if (y.x > sinir + 20f) CiftTakildi(surgu);
                ilerleme = Mathf.Max(ilerleme, yeni);
            }
            else
            {
                if (y.x >= ciftSag) return;
                float sinir = Mathf.Max(ilerleme + 30f, Sag - ilerSol - CiftFark);
                yeni = Mathf.Max(y.x, sinir);
                if (y.x < sinir - 20f) CiftTakildi(surgu2);
                ciftSag = Mathf.Min(ciftSag, yeni);
            }
            float simdi = ciftTutulan == 0 ? ilerleme : ciftSag;
            float hiz = Mathf.Abs(simdi - onceki) / Mathf.Max(0.001f, dt);
            if (ayar.sessiz && hiz > 1300f && Time.unscaledTime - sonGurultu > 0.4f)
            {
                sonGurultu = Time.unscaledTime; ayar.gurultu?.Invoke(18f);
                Ses.Cal(Ses.Tur.Firlat, 0.7f, 1.3f); Titresim.Cal(Titresim.Tur.Uyari);
                Tween.PunchScale(canta, Vector3.one * 0.04f, 0.3f, 8, useUnscaledTime: true);
            }
            if (Mathf.FloorToInt(simdi / 25f) != Mathf.FloorToInt(onceki / 25f))
            {
                float t = Time.unscaledTime;
                if (t - sonSes > 0.4f) { sonSes = t; Dunya23Ses.Cal("fermuar_cek", Ses.Tur.Tik, ayar.sessiz ? 0.3f : 0.55f, ciftTutulan == 0 ? 1f : 1.08f); }
                Titresim.Cal(Titresim.Tur.Hafif, 0.35f);
            }
            CiftCiz();
            if (ciftSag - ilerleme <= 34f)
            {
                ciftTutulan = -1; float orta = (ilerleme + ciftSag) * 0.5f;
                ilerleme = orta - 14f; ciftSag = orta + 14f; CiftCiz();
                Ses.Cal(Ses.Tur.Kapak, 0.8f, 1.4f); Titresim.Cal(Titresim.Tur.Orta);
                Tween.PunchScale(surgu, Vector3.one * 0.25f, 0.25f, 6, useUnscaledTime: true); Tween.PunchScale(surgu2, Vector3.one * 0.25f, 0.25f, 6, useUnscaledTime: true);
                Basardi();
            }
        }

        /// Öndeki baş kumaşı topladı: takılır, sallanır, kumaşta kırışık belirir (uyarı seyrek).
        void CiftTakildi(RectTransform bas)
        {
            if (Time.unscaledTime - ciftSonUyari < 0.6f) return;
            ciftSonUyari = Time.unscaledTime;
            Tween.ShakeLocalPosition(bas, new Vector3(9, 3, 0), 0.3f, 14, useUnscaledTime: true);
            Tween.PunchScale(canta, new Vector3(-0.03f, 0.05f, 0f), 0.3f, 8, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Ret, 0.45f, 1.1f); Titresim.Cal(Titresim.Tur.Uyari);
            Uyar(Dil.T("popup.fermuarToplandi", "Kumaş toplandı! Öbür başı da çek."));
        }

        // ------------------------------------------------------------------ F3 Çıtçıt sırası
        // Çantanın kapağında 5 çıtçıt, üstlerinde karışık numaralar. Sıradaki çıtçıta parmakla basılı tutulur (0,22 sn): kapak
        // bastırılır, "çıt", çıtçıt kapanır (koyulaşır). Yanlış numara: çıtçıt fırlayıp sallanır, numarası kızarır (sessizde gürültü).
        readonly List<RectTransform> citcitler = new(); readonly List<int> citcitNo = new(); readonly List<bool> citcitKapali = new();
        int citcitSira, citcitBasilan = -1; float citcitSure;
        const float CitcitTut = 0.22f;

        void CitcitKur()
        {
            canta = Mekanik.Kece("Canta", alan, new Vector2(700, 400), new Color(0.62f, 0.38f, 0.30f), 60); canta.anchoredPosition = new Vector2(0, -90);
            for (int i = 0; i < 6; i++) Mekanik.Duz("Dikis", canta, new Vector2(10, 4), new Color(1f, 0.92f, 0.80f, 0.6f)).anchoredPosition = new Vector2(-300 + i * 120, -160);
            var kapak = Mekanik.Kece("Kapak", alan, new Vector2(700, 210), new Color(0.72f, 0.46f, 0.36f), 60); kapak.anchoredPosition = new Vector2(0, 60);
            Mekanik.Duz("KapakKenar", kapak, new Vector2(660, 8), new Color(0.56f, 0.34f, 0.26f)).anchoredPosition = new Vector2(0, -88);
            // numaralar karışık (tohumdan): her bölümde başka sıra
            int[][] siralar = { new[] { 3, 1, 4, 2, 5 }, new[] { 2, 5, 1, 3, 4 }, new[] { 4, 2, 5, 1, 3 }, new[] { 1, 4, 2, 5, 3 } };
            var s = siralar[Mathf.Abs(ayar.tohum) % siralar.Length];
            citcitler.Clear(); citcitNo.Clear(); citcitKapali.Clear();
            for (int i = 0; i < 5; i++)
            {
                var p = new Vector2(-260 + i * 130, -20 + (i % 2 == 0 ? 0 : -16));
                Nokta("Yuva", alan, p + new Vector2(0, -6), 70f, new Color(0.40f, 0.26f, 0.20f));
                var c = Mekanik.Duz("Citcit" + i, alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); c.anchoredPosition = p;
                Nokta("Golge", c, new Vector2(4, -6), 84f, new Color(0f, 0f, 0f, 0.2f));
                Nokta("Kapak", c, Vector2.zero, 84f, new Color(0.80f, 0.80f, 0.82f));
                Nokta("Halka", c, Vector2.zero, 58f, new Color(0.90f, 0.90f, 0.92f));
                Nokta("Parilti", c, new Vector2(-18, 18), 14f, new Color(1f, 1f, 1f, 0.7f));
                Mekanik.Yazi("No", c, new Vector2(60, 60), Vector2.zero, 38, Mekanik.KeceKahve, s[i].ToString());
                citcitler.Add(c); citcitNo.Add(s[i]); citcitKapali.Add(false);
            }
            citcitSira = 1; citcitBasilan = -1; citcitSure = 0f;
        }

        void CitcitBasti(Vector2 y)
        {
            citcitBasilan = -1; citcitSure = 0f;
            for (int i = 0; i < citcitler.Count; i++)
            {
                if (citcitKapali[i] || (y - citcitler[i].anchoredPosition).magnitude > 66f) continue;
                if (citcitNo[i] != citcitSira)
                {
                    var c = citcitler[i];
                    Tween.StopAll(c); c.localScale = Vector3.one;
                    Tween.PunchScale(c, Vector3.one * 0.25f, 0.3f, 8, useUnscaledTime: true);
                    Tween.ShakeLocalPosition(c, new Vector3(8, 4, 0), 0.3f, 14, useUnscaledTime: true);
                    var no = c.GetComponentInChildren<TMPro.TMP_Text>();
                    if (no != null) { no.color = Mekanik.KeceKirmizi; Tween.Delay(this, 0.6f, p => { if (no != null) no.color = Mekanik.KeceKahve; }, useUnscaledTime: true); }
                    Ses.Cal(Ses.Tur.Ret, 0.5f, 1.2f); Titresim.Cal(Titresim.Tur.Uyari);
                    if (ayar.sessiz) ayar.gurultu?.Invoke(12f);
                    Uyar(Dil.F("popup.citcitSira", "Sıra {0} numarada!", citcitSira));
                    return;
                }
                citcitBasilan = i; Ses.Cal(Ses.Tur.Tik, 0.25f, 0.9f);
                return;
            }
        }

        void CitcitKare(Vector2 y, bool bas, float dt)
        {
            if (citcitBasilan < 0) return;
            var c = citcitler[citcitBasilan];
            if (!bas || (y - c.anchoredPosition).magnitude > 90f) { CitcitBirakti(); return; }
            citcitSure += dt;
            c.localScale = Vector3.one * (1f - 0.14f * Mathf.Clamp01(citcitSure / CitcitTut));
            if (citcitSure < CitcitTut) return;
            // çıt: kapandı
            citcitKapali[citcitBasilan] = true; citcitBasilan = -1; citcitSira++;
            c.localScale = Vector3.one * 0.86f;
            foreach (var im in c.GetComponentsInChildren<Image>()) im.color = Color.Lerp(im.color, new Color(0.45f, 0.45f, 0.48f, im.color.a), 0.45f);
            Tween.PunchScale(c, Vector3.one * -0.08f, 0.18f, 4, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, ayar.sessiz ? 0.4f : 0.75f, 1.6f); Titresim.Cal(Titresim.Tur.Orta, 0.6f);
            Tween.PunchScale(canta, Vector3.one * 0.02f, 0.2f, 6, useUnscaledTime: true);
            if (citcitSira > citcitler.Count) Basardi();
        }

        void CitcitBirakti()
        {
            if (citcitBasilan >= 0 && citcitBasilan < citcitler.Count) Tween.Scale(citcitler[citcitBasilan], Vector3.one, 0.15f, Ease.OutBack, useUnscaledTime: true);
            citcitBasilan = -1; citcitSure = 0f;
        }

        // ------------------------------------------------------------------ S2 Çekpas
        // Lastik ağızlı çekpas parmağı izler. Yalnız aşağı doğru düz çekiş siler: ağzın genişliğindeki şerit bir anda temizlenir
        // ("vıjj"). Yana kayarsa (açı bozulur) ağızdaki su geri akar: altındaki temiz yere damla iner, buğu yeniden belirir.
        RectTransform cekpas; Vector2 cekpasSon; float cekpasSonDamla = -10f;
        const float CekpasYari = 92f;

        void CekpasKur()
        {
            if (mendil != null) mendil.gameObject.SetActive(false);
            cekpas = Mekanik.Duz("Cekpas", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Sap", cekpas, new Vector2(30, 120), new Color(0.86f, 0.44f, 0.30f), 14).anchoredPosition = new Vector2(0, 74);
            Mekanik.Kece("Govde", cekpas, new Vector2(CekpasYari * 2f + 10f, 30), new Color(0.55f, 0.56f, 0.60f), 10).anchoredPosition = new Vector2(0, 12);
            Mekanik.Kece("Lastik", cekpas, new Vector2(CekpasYari * 2f, 16), new Color(0.18f, 0.18f, 0.20f), 6, false, false).anchoredPosition = new Vector2(0, -6);
            cekpas.anchoredPosition = new Vector2(0, 160); cekpasSon = cekpas.anchoredPosition;
        }

        void CekpasKare(Vector2 y, bool bas, float dt)
        {
            if (!bas) return;
            cekpas.anchoredPosition = y;
            var d = y - cekpasSon; float yol = d.magnitude;
            if (yol < 2f) return;
            cekpasSon = y;
            bool asagi = d.y < -1f && Mathf.Abs(d.x) <= Mathf.Abs(d.y) * 0.8f;
            bool yan = Mathf.Abs(d.x) > Mathf.Abs(d.y) * 1.2f && yol > 5f;
            cekpas.localEulerAngles = new Vector3(0, 0, Mathf.Clamp(-d.x * 0.6f, -18f, 18f) * (yan ? 1f : 0.3f));
            if (asagi)
            {
                bool sildi = false;
                for (int i = 0; i < bugu.Count; i++)
                {
                    if (buguKalan[i] <= 0f) continue;
                    var p = bugu[i].rectTransform.anchoredPosition;
                    if (Mathf.Abs(p.x - y.x) < CekpasYari && p.y <= y.y - d.y + 30f && p.y >= y.y - 30f)
                    { buguKalan[i] = 0f; bugu[i].gameObject.SetActive(false); sildi = true; }
                }
                if (sildi && Time.unscaledTime - sonSes > 0.12f) { sonSes = Time.unscaledTime; Dunya23Ses.Cal("buhar_sil", Ses.Tur.Sur, 0.5f, 1.05f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
            }
            else if (yan && Time.unscaledTime - cekpasSonDamla > 0.3f)
            {
                cekpasSonDamla = Time.unscaledTime;
                // su geri akar: ağzın altındaki en yakın temiz iki yere buğu döner, damla süzülür
                int geri = 0;
                for (int i = 0; i < bugu.Count && geri < 2; i++)
                {
                    if (buguKalan[i] > 0f) continue;
                    var p = bugu[i].rectTransform.anchoredPosition;
                    if (Mathf.Abs(p.x - y.x) < CekpasYari && p.y < y.y && p.y > y.y - 160f)
                    {
                        buguKalan[i] = 0.6f; bugu[i].gameObject.SetActive(true);
                        var c = bugu[i].color; c.a = 0.86f * 0.6f; bugu[i].color = c; geri++;
                    }
                }
                var dm = Nokta("Damla", alan, y + new Vector2(Random.Range(-60f, 60f), -14f), 18f, new Color(0.55f, 0.74f, 0.90f, 0.9f));
                Tween.UIAnchoredPosition(dm, dm.anchoredPosition + new Vector2(0, -150f), 0.7f, Ease.InQuad, useUnscaledTime: true);
                Tween.Alpha(dm.GetComponent<Image>(), 0f, 0.7f, Ease.InQuad, useUnscaledTime: true);
                Tween.Delay(dm, 0.75f, o => { if (o != null) Destroy(o.gameObject); }, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.SuSicrama, 0.35f, 1.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f);
                if (geri > 0) Uyar(Dil.T("popup.cekpasAci", "Yana kaydı: su geri aktı!"), 1.1f);
            }
            if (BuguTemiz() >= 0.8f) { if (ayar.tamBonus && BuguTemiz() >= 0.98f) ayar.ek = "tam"; cekpas.gameObject.SetActive(false); Basardi(); }
        }

        float BuguTemiz()
        {
            float toplam = 0f; foreach (var k in buguKalan) toplam += k;
            return 1f - toplam / Mathf.Max(1, buguKalan.Count);
        }

        // ------------------------------------------------------------------ S3 Sprey + ovala
        // Altta iki araç: sprey şişesi ve bez. Spreyle basılı tutulan yere su sıkılır (buğu maviye döner, damlacıklar). Bezle
        // yalnız ıslak buğu silinir, o da düz sürtmekle az, daire çizerek ovalamakla çok. Kuru buğuyu ovalamak gri iz bırakır.
        readonly List<bool> islak = new(), izli = new();
        RectTransform spreyD, bezD, spreyImlec; bool bezKip; Vector2 spreyOnceYon; float spreySonPuf = -10f, spreySonIz = -10f;

        static readonly Color BezRenk = new(0.46f, 0.66f, 0.80f);
        void SpreyKur()
        {
            if (mendil != null) mendil.gameObject.SetActive(false);
            islak.Clear(); izli.Clear();
            for (int i = 0; i < bugu.Count; i++) { islak.Add(false); izli.Add(false); }
            spreyD = Mekanik.Kece("SpreyD", alan, new Vector2(170, 76), Mekanik.KeceKrem, 30); spreyD.anchoredPosition = new Vector2(-110, -350);
            var sise = Mekanik.Kece("Sise", spreyD, new Vector2(36, 50), new Color(0.56f, 0.78f, 0.62f), 12, false, false); sise.anchoredPosition = new Vector2(-40, -4);
            Mekanik.Kece("Tetik", spreyD, new Vector2(30, 16), new Color(0.90f, 0.42f, 0.34f), 8, false, false).anchoredPosition = new Vector2(-40, 26);
            Mekanik.Yazi("Ad", spreyD, new Vector2(100, 60), new Vector2(28, 0), 26, Mekanik.KeceKahve, Dil.T("popup.spreyAd", "Sprey"));
            bezD = Mekanik.Kece("BezD", alan, new Vector2(170, 76), Mekanik.KeceKrem, 30); bezD.anchoredPosition = new Vector2(110, -350);
            Mekanik.Kece("Bez", bezD, new Vector2(52, 44), BezRenk, 12, false, false).anchoredPosition = new Vector2(-40, 0);
            Mekanik.Yazi("Ad", bezD, new Vector2(100, 60), new Vector2(28, 0), 26, Mekanik.KeceKahve, Dil.T("popup.bezAd", "Bez"));
            spreyImlec = Mekanik.Duz("Imlec", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Bez", spreyImlec, new Vector2(120, 100), BezRenk, 26).anchoredPosition = Vector2.zero;
            spreyImlec.gameObject.SetActive(false);
            AracSec(false);
        }

        void AracSec(bool bez)
        {
            bezKip = bez;
            spreyD.localScale = Vector3.one * (bez ? 0.9f : 1.08f); bezD.localScale = Vector3.one * (bez ? 1.08f : 0.9f);
            spreyD.GetComponent<Kece>().RenkAyarla(bez ? Mekanik.KeceKrem : Mekanik.KeceSari);
            bezD.GetComponent<Kece>().RenkAyarla(bez ? Mekanik.KeceSari : Mekanik.KeceKrem);
        }

        void SpreyBasti(Vector2 y)
        {
            silSon = y; spreyOnceYon = Vector2.zero;
            if ((y - spreyD.anchoredPosition).magnitude < 85f) { AracSec(false); Ses.Cal(Ses.Tur.Tik, 0.4f, 1.1f); basili = false; return; }
            if ((y - bezD.anchoredPosition).magnitude < 85f) { AracSec(true); Ses.Cal(Ses.Tur.Tik, 0.4f, 1.1f); basili = false; return; }
        }

        void SpreyKare(Vector2 y, bool bas, float dt)
        {
            if (!bas) { spreyImlec.gameObject.SetActive(false); return; }
            if (!bezKip)
            {
                // sık: parmağın çevresindeki buğu ıslanır (mavi), damlacıklar saçılır
                if (Time.unscaledTime - spreySonPuf < 0.12f) return;
                spreySonPuf = Time.unscaledTime;
                for (int i = 0; i < bugu.Count; i++)
                {
                    if (buguKalan[i] <= 0f || islak[i] || (bugu[i].rectTransform.anchoredPosition - y).magnitude > 105f) continue;
                    islak[i] = true; var c = new Color(0.70f, 0.86f, 0.96f, bugu[i].color.a); bugu[i].color = c;
                }
                for (int k = 0; k < 4; k++)
                {
                    var dm = Nokta("Zerre", alan, y + Random.insideUnitCircle * 80f, Random.Range(8f, 14f), new Color(0.55f, 0.78f, 0.95f, 0.85f));
                    Tween.Alpha(dm.GetComponent<Image>(), 0f, 0.6f, Ease.InQuad, useUnscaledTime: true);
                    Tween.Delay(dm, 0.65f, o => { if (o != null) Destroy(o.gameObject); }, useUnscaledTime: true);
                }
                Ses.Cal(Ses.Tur.Buhar, 0.35f, 1.6f); Titresim.Cal(Titresim.Tur.Hafif, 0.15f);
                return;
            }
            spreyImlec.gameObject.SetActive(true); spreyImlec.anchoredPosition = y + new Vector2(0, 20);
            var d = y - silSon; float yol = d.magnitude; if (yol < 2f) return;
            silSon = y;
            // dairesel ovalama: hareket yönünün dönüşü ölçülür; düz sürtmek az, daire çizmek çok siler
            float don = spreyOnceYon == Vector2.zero ? 0f : Mathf.Abs(Vector2.SignedAngle(spreyOnceYon, d));
            spreyOnceYon = d;
            float etki = yol * 0.004f * (0.25f + Mathf.Clamp01(don / 20f) * 1.6f);
            bool sildi = false, kuru = false;
            for (int i = 0; i < bugu.Count; i++)
            {
                if (buguKalan[i] <= 0f || (bugu[i].rectTransform.anchoredPosition - y).magnitude > 80f) continue;
                if (!islak[i]) { kuru = true; if (!izli[i]) IzBirak(i); continue; }
                buguKalan[i] = Mathf.Max(0f, buguKalan[i] - etki); sildi = true;
                var c = bugu[i].color; c.a = 0.86f * buguKalan[i]; bugu[i].color = c;
                if (buguKalan[i] < 0.05f) { buguKalan[i] = 0f; bugu[i].gameObject.SetActive(false); }
            }
            if (sildi && Time.unscaledTime - sonSes > 0.13f) { sonSes = Time.unscaledTime; Dunya23Ses.Cal("buhar_sil", Ses.Tur.Sur, 0.4f, 1.25f + Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.25f); }
            if (kuru && Time.unscaledTime - spreySonIz > 1.2f) { spreySonIz = Time.unscaledTime; Ses.Cal(Ses.Tur.Ret, 0.3f, 1.5f); Uyar(Dil.T("popup.spreyKuru", "Kuru silme iz bırakır: önce sık!"), 1.1f); }
            if (BuguTemiz() >= 0.8f) { if (ayar.tamBonus && BuguTemiz() >= 0.98f) ayar.ek = "tam"; spreyImlec.gameObject.SetActive(false); Basardi(); }
        }

        /// Kuru buğu ovalandı: gri çapraz iz kalır (buğu silinmez; sıkılıp ovalanınca iziyle birlikte gider).
        void IzBirak(int i)
        {
            izli[i] = true;
            var iz = Mekanik.Duz("Iz", bugu[i].rectTransform, new Vector2(70, 6), new Color(0.55f, 0.55f, 0.58f, 0.75f));
            iz.anchoredPosition = Vector2.zero; iz.localEulerAngles = new Vector3(0, 0, Random.Range(-40f, 40f));
        }

        // ------------------------------------------------------------------ E2 Dolaşık kablo
        // Kabloların ortasında üç düğüm (kablo renginde ilmekler). Düğüm parmakla tutulup 110 px uzağa çekilince çözülür (ilmek
        // açılıp söner, "fırt"). Düğüm kaldıkça fiş tutulursa kablo gerilir: fiş yarıya kadar gelir, düğümler sarsılır, çıkmaz.
        readonly List<RectTransform> dugumler = new(); readonly List<Vector2> dugumYer = new();
        int dugumTutulan = -1, dugumKalan; Vector2 dugumBas; float dugumSonUyari = -10f;

        void DugumKur()
        {
            dugumler.Clear(); dugumYer.Clear();
            float[] oran = { 0.42f, 0.55f, 0.48f };
            for (int j = 0; j < 3; j++)
            {
                var l = kabloNokta[j]; int k = (KabloAdim + 1) + Mathf.RoundToInt(KabloAdim * oran[j]);
                var p = l[k].anchoredPosition;
                var d = Mekanik.Duz("Dugum" + j, alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); d.anchoredPosition = p;
                var renk = kabloRenk[j];
                for (int h = 0; h < 3; h++)
                {
                    float a = h * 120f * Mathf.Deg2Rad;
                    var ilmek = Nokta("Ilmek", d, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 22f, 46f, Ton(renk, 0.62f));
                    Nokta("Ic", ilmek, Vector2.zero, 24f, new Color(0.90f, 0.84f, 0.74f));
                }
                Nokta("Gobek", d, Vector2.zero, 34f, renk);
                Nokta("Parilti", d, new Vector2(-8, 8), 10f, Agart(renk, 0.6f));
                Tween.Scale(d, Vector3.one * 0.95f, Vector3.one * 1.06f, 0.7f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                dugumler.Add(d); dugumYer.Add(p);
            }
            dugumKalan = 3; dugumTutulan = -1;
        }

        bool DugumBasti(Vector2 y)
        {
            dugumTutulan = -1;
            for (int i = 0; i < dugumler.Count; i++)
                if (dugumler[i].gameObject.activeSelf && (y - dugumYer[i]).magnitude < 70f)
                {
                    dugumTutulan = i; dugumBas = y; Tween.StopAll(dugumler[i]); dugumler[i].localScale = Vector3.one;
                    Ses.Cal(Ses.Tur.Tik, 0.35f, 0.9f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f);
                    return true;
                }
            return false; // düğüm değil: fiş tutulur (ortak)
        }

        bool DugumKare(Vector2 y, bool bas)
        {
            if (dugumTutulan >= 0)
            {
                if (!bas) return true;
                var d = dugumler[dugumTutulan]; var fark = y - dugumBas; float m = fark.magnitude;
                d.anchoredPosition = dugumYer[dugumTutulan] + fark * 0.35f;
                d.localScale = new Vector3(1f + m * 0.004f, 1f - m * 0.002f, 1f);
                d.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(fark.y, fark.x) * Mathf.Rad2Deg);
                if (m > 110f) DugumCoz(dugumTutulan);
                return true;
            }
            if (dugumKalan > 0 && tutulanFis >= 0 && bas)
            {
                // düğüm varken fiş çıkmaz: kablo yarıya kadar gerilir, düğümler sarsılır
                float sinir = fisBasY - FisDirenc * 0.5f;
                FisCek(new Vector2(y.x, Mathf.Max(y.y, sinir)));
                if (y.y < sinir - 30f && Time.unscaledTime - dugumSonUyari > 0.6f)
                {
                    dugumSonUyari = Time.unscaledTime;
                    foreach (var dg in dugumler) if (dg.gameObject.activeSelf) Tween.ShakeLocalPosition(dg, new Vector3(8, 8, 0), 0.3f, 14, useUnscaledTime: true);
                    Ses.Cal(Ses.Tur.Ret, 0.45f, 1.1f); Titresim.Cal(Titresim.Tur.Uyari);
                    Uyar(Dil.T("popup.kabloDugum", "Kablo düğümlü: önce düğümleri çöz!"));
                }
                return true;
            }
            return false;
        }

        bool DugumBirakti()
        {
            if (dugumTutulan < 0) return false; // fiş bırakıldı (ortak)
            var d = dugumler[dugumTutulan]; dugumTutulan = -1;
            if (!d.gameObject.activeSelf) return true;
            int i = dugumler.IndexOf(d);
            Tween.UIAnchoredPosition(d, dugumYer[i], 0.2f, Ease.OutBack, useUnscaledTime: true);
            Tween.Scale(d, Vector3.one, 0.2f, Ease.OutBack, useUnscaledTime: true);
            Tween.LocalEulerAngles(d, d.localEulerAngles, Vector3.zero, 0.2f, useUnscaledTime: true);
            return true;
        }

        void DugumCoz(int i)
        {
            var d = dugumler[i]; dugumTutulan = -1; dugumKalan--;
            Ses.Cal(Ses.Tur.Sur, 0.5f, 1.5f); Ses.Cal(Ses.Tur.Tik, 0.5f, 1.3f); Titresim.Cal(Titresim.Tur.Orta, 0.5f);
            Tween.StopAll(d);
            Tween.Scale(d, Vector3.zero, 0.35f, Ease.InBack, useUnscaledTime: true);
            Tween.LocalEulerAngles(d, d.localEulerAngles, d.localEulerAngles + new Vector3(0, 0, 300f), 0.35f, useUnscaledTime: true);
            Tween.Delay(d, 0.36f, o => { if (o != null) o.gameObject.SetActive(false); }, useUnscaledTime: true);
            if (dugumKalan == 0 && baslikYazi != null)
            {
                baslikYazi.text = Dil.T("popup.kablo", "Parlayan cihazın kablosunu izle, fişini aşağı çek!"); baslikYazi.color = Mekanik.KeceKahve;
                Ses.Cal(Ses.Tur.Isilti, 0.5f, 1.2f);
            }
        }

        // ------------------------------------------------------------------ E3 Zamanlayıcı halkası
        // Prize takılı mekanik zamanlayıcı: kadranın çevresinde 24 diş, üstte "şimdi" oku. Kırmızı dilimdeki (KAPALI) dişler
        // parmakla içeri bastırılır (tık); dilimin bütün dişleri basılı ve dilim dışında basılı diş yokken halka bir çentik döner,
        // cihazın ışığı söner: başarı. Dilim dışındaki dişe basmak dilimi bozmaz ama başarı için geri çekilmesi gerekir.
        readonly List<RectTransform> zDisler = new(); readonly List<bool> zBasili = new(); readonly HashSet<int> zHedef = new();
        RectTransform zHalka, zCihazIsik; const int ZDis = 24; const float ZR = 168f; static readonly Vector2 ZMerkez = new(0, 70);

        void ZHalkaKur()
        {
            var duvar = Mekanik.Kece("Duvar", alan, new Vector2(740, 600), new Color(0.90f, 0.84f, 0.74f), 40, false, false); duvar.anchoredPosition = Vector2.zero;
            for (int i = 0; i < 9; i++) Mekanik.Duz("Desen", duvar, new Vector2(22, 430), new Color(0.84f, 0.76f, 0.64f, 0.55f)).anchoredPosition = new Vector2(-320 + i * 80, 75);
            var zemin = Mekanik.Kece("Zemin", alan, new Vector2(740, 150), new Color(0.66f, 0.48f, 0.34f), 36, false, false); zemin.anchoredPosition = new Vector2(0, -225);
            // kırmızı KAPALI dilimi: oktan saat yönünde 5 diş (tohumdan 1–3 diş ileride başlar)
            int bas = 1 + Mathf.Abs(ayar.tohum) % 3; zHedef.Clear();
            for (int k = 0; k < 5; k++) zHedef.Add((bas + k) % ZDis);
            foreach (int k in zHedef) { float a = DisAci(k); Nokta("Dilim", alan, ZMerkez + ZYon(a) * (ZR + 30f), 60f, new Color(0.93f, 0.68f, 0.60f)); }
            var etiket = Mekanik.Yazi("Kapali", alan, new Vector2(220, 60), ZMerkez + ZYon(DisAci(bas + 2)) * (ZR + 92f), 30, Mekanik.KeceKirmizi, Dil.T("popup.zamanKapali", "KAPALI"));
            etiket.overflowMode = TMPro.TextOverflowModes.Overflow;
            Nokta("Golge", alan, ZMerkez + new Vector2(6, -8), ZR * 2f + 20f, new Color(0f, 0f, 0f, 0.15f));
            zHalka = Nokta("Govde", alan, ZMerkez, ZR * 2f + 10f, new Color(0.95f, 0.93f, 0.88f));
            zDisler.Clear(); zBasili.Clear();
            for (int k = 0; k < ZDis; k++)
            {
                float a = DisAci(k);
                var d = Mekanik.Kece("Dis" + k, alan, new Vector2(22, 40), new Color(0.40f, 0.66f, 0.40f), 6, false, false);
                d.anchoredPosition = ZMerkez + ZYon(a) * ZR; d.localEulerAngles = new Vector3(0, 0, -a);
                zDisler.Add(d); zBasili.Add(false);
            }
            var kadran = Nokta("Kadran", alan, ZMerkez, ZR * 1.45f, new Color(0.30f, 0.52f, 0.72f));
            for (int h = 0; h < 12; h++) { float a = h * 30f; Mekanik.Duz("Saat", kadran, new Vector2(5, 16), new Color(1f, 1f, 1f, 0.8f)).anchoredPosition = ZYon(a) * 98f; }
            Nokta("Gobek", alan, ZMerkez, 46f, new Color(0.25f, 0.22f, 0.22f));
            // "şimdi" oku (üstte, sabit)
            var ok = Mekanik.Kece("Ok", alan, new Vector2(30, 46), new Color(0.25f, 0.22f, 0.22f), 8, false, false); ok.anchoredPosition = ZMerkez + new Vector2(0, ZR + 40f);
            // cihaz: zamanlayıcıya takılı; kablosu aşağı iner
            var kord = new Color(0.36f, 0.34f, 0.33f);
            for (int k = 0; k <= 12; k++) { float t = k / 12f; Nokta("Kablo", alan, Vector2.Lerp(ZMerkez + new Vector2(0, -ZR - 10f), new Vector2(0, -150f), t) + new Vector2(Mathf.Sin(t * 5f) * 14f, 0), 20f, kord); }
            string ad = ayar.simgeler != null && ayar.simgeler.Length > 0 ? ayar.simgeler[Mathf.Clamp(ayar.dogru, 0, ayar.simgeler.Length - 1)] : "";
            var cihaz = CihazCiz(ad, alan, new Vector2(0, -215));
            Nokta("Hale", cihaz, new Vector2(64, -52), 34f, new Color(0.55f, 0.95f, 0.45f, 0.35f));
            zCihazIsik = Nokta("Isik", cihaz, new Vector2(64, -52), 16f, new Color(0.45f, 0.86f, 0.38f));
        }

        static float DisAci(int k) => (k % ZDis) * (360f / ZDis); // derece, saat yönü, 0 = üst
        static Vector2 ZYon(float aci) => new(Mathf.Sin(aci * Mathf.Deg2Rad), Mathf.Cos(aci * Mathf.Deg2Rad));

        void ZHalkaBasti(Vector2 y)
        {
            if (kapaniyor) return;
            int en = -1; float enD = 46f;
            for (int k = 0; k < zDisler.Count; k++) { float d = (y - zDisler[k].anchoredPosition).magnitude; if (d < enD) { enD = d; en = k; } }
            if (en < 0) return;
            bool b = zBasili[en] = !zBasili[en];
            var dis = zDisler[en]; float a = DisAci(en);
            Tween.UIAnchoredPosition(dis, ZMerkez + ZYon(a) * (b ? ZR - 20f : ZR), 0.12f, Ease.OutBack, useUnscaledTime: true);
            dis.GetComponent<Kece>().RenkAyarla(b ? new Color(0.80f, 0.32f, 0.28f) : new Color(0.40f, 0.66f, 0.40f));
            Ses.Cal(Ses.Tur.Tik, 0.6f, b ? 1.3f : 1.0f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f);
            if (b && !zHedef.Contains(en)) Uyar(Dil.T("popup.zamanDisari", "Bu diş kırmızı dilimde değil!"), 1f);
            for (int k = 0; k < zBasili.Count; k++) if (zBasili[k] != zHedef.Contains(k)) return;
            // tamam: halka bir çentik döner, cihaz söner
            Ses.Cal(Ses.Tur.Kurma, 0.6f, 1.2f);
            Tween.PunchLocalRotation(zHalka, new Vector3(0, 0, -8f), 0.35f, 6, useUnscaledTime: true);
            zCihazIsik.GetComponent<Image>().color = new Color(0.35f, 0.35f, 0.35f);
            Tween.Delay(this, 0.25f, p => { Ses.Cal(Ses.Tur.Kapak, 0.6f, 0.9f); p.Basardi(); }, useUnscaledTime: true);
        }
    }
}
