using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Pencere çeşitleri, 4. kısım (çeşitlendirme 81–100, 2026-12-28):
    ///   Frekans "ince"   R2 İnce + kaba ayar: üstte kaba düğme (11 çentik, tık tık oturur), altta ince düğme (±0,1); dalgalar
    ///                    ikisinin toplamıyla eşleşir, kilit bandı dar (±0,022). Tuzak noktası kaba rayda.
    ///   Frekans "anten"  R3 Anten çevir: radyonun anteni sürüklenerek çevrilir; anten yanlışken cızırtı dalgaları bozar ve kanal
    ///                    kilitlenmez. Önce anten (sinyal çizgileri yanar), sonra sürgüyle kanal.
    ///   DengeKule "tasi"   B2 Taşıyarak denge: basılı tutunca kule tepside yürür, yolda tümsekler (halı kenarı, oyuncak) sarsar;
    ///                      parmağı kaydırarak (ya da eğerek) dengede tut, masaya var. Devrilirse başarısız.
    ///   DengeKule "tektek" B3 Tek tek indir: en üstteki fincanı sağdaki tepsiye taşı; her alışta kule sallanır, salınım artar;
    ///                      kule durulmadan sıradakini çekmek devirir. Boş elle kaydırmak (ya da eğmek) dengeler.
    /// </summary>
    public partial class KecePopUp
    {
        string Cesit4Baslik()
        {
            switch (mod)
            {
                case PopUpModu.Frekans when Tur == "ince": return Dil.T("popup.frekansInce", "Önce kaba düğmeyle yaklaş, sonra ince düğmeyle dalgaları üst üste getir!");
                case PopUpModu.Frekans when Tur == "anten": return Dil.T("popup.frekansAnten", "Önce anteni çevir, cızırtı kesilsin; sonra kanalı tut!");
                case PopUpModu.DengeKule when Tur == "tasi": return Dil.T("popup.kuleTasi", "Basılı tutup yürü, kaydırarak dengede tut: kuleyi masaya götür!");
                case PopUpModu.DengeKule when Tur == "tektek": return Dil.T("popup.kuleTektek", "Üstteki fincanı tepsiye taşı; kule durulunca sıradakini al!");
            }
            return null;
        }

        bool Cesit4Kur()
        {
            switch (mod)
            {
                case PopUpModu.Frekans when Tur == "ince": InceKur(); return true;
                case PopUpModu.Frekans when Tur == "anten": AntenKur(); return true;
                case PopUpModu.DengeKule when Tur == "tasi": TasiKur(); return true;
                case PopUpModu.DengeKule when Tur == "tektek": TektekKur(); return true;
            }
            return false;
        }

        bool Cesit4Basti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Frekans when Tur == "ince": frekansTut = Mathf.Abs(y.y - KabaY) < 52f; inceTut = !frekansTut && Mathf.Abs(y.y - InceY) < 60f; return true;
                case PopUpModu.Frekans when Tur == "anten": antenTut = y.y > 170f || (y - AntenKok).magnitude < 150f; frekansTut = !antenTut && Mathf.Abs(y.y - SurguY) < 130f; return true;
                case PopUpModu.DengeKule when Tur == "tasi": parmakBas = y; return true;
                case PopUpModu.DengeKule when Tur == "tektek": TektekBasti(y); return true;
            }
            return false;
        }

        bool Cesit4Kare(Vector2 y, bool bas, float dt)
        {
            switch (mod)
            {
                case PopUpModu.Frekans when Tur == "ince": InceKare(y, bas, dt); return true;
                case PopUpModu.Frekans when Tur == "anten": AntenKare(y, bas, dt); return true;
                case PopUpModu.DengeKule when Tur == "tasi": TasiKare(y, bas, dt); return true;
                case PopUpModu.DengeKule when Tur == "tektek": TektekKare(y, bas, dt); return true;
            }
            return false;
        }

        bool Cesit4Birakti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Frekans when Tur == "ince" || Tur == "anten": FrekansBirak(); inceTut = antenTut = false; return true;
                case PopUpModu.DengeKule when Tur == "tasi": return true;
                case PopUpModu.DengeKule when Tur == "tektek": TektekBirakti(y); return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ R2 İnce + kaba
        const float KabaY = -110f, InceY = -215f, InceAralik = 0.2f;
        RectTransform inceDugme; float kaba, ince = 0.5f; bool inceTut;

        void InceKur()
        {
            FrekansKur();
            // R1'in sürgü rayı, çentikleri ve tuzak noktası kaba raya taşınır
            foreach (RectTransform c in alan)
                if (c.name == "Ray" || c.name == "Cizgi" || c.name == "Tuzak") c.anchoredPosition += new Vector2(0, KabaY - SurguY);
            frekansDugme.sizeDelta = new Vector2(84, 96);
            var ray = Mekanik.Kece("InceRay", alan, new Vector2(640, 22), new Color(0.52f, 0.40f, 0.30f), 11); ray.anchoredPosition = new Vector2(0, InceY);
            for (int i = 0; i <= 20; i++) Mekanik.Duz("InceCizgi", alan, new Vector2(3, i % 10 == 0 ? 30 : 14), new Color(0.40f, 0.30f, 0.22f, 0.5f)).anchoredPosition = new Vector2(-DalgaG + i * 30f, InceY + 26f);
            inceDugme = Mekanik.Kece("InceDugme", alan, new Vector2(70, 80), Mekanik.KeceSari, 22);
            // etiketler rayın solunda dikey: düğme üstlerinden geçmez
            Mekanik.Yazi("Kaba", alan, new Vector2(130, 46), new Vector2(-DalgaG - 52f, KabaY), 22, Mekanik.KeceKahve, Dil.T("popup.frekansKaba", "KABA")).transform.localEulerAngles = new Vector3(0, 0, 90);
            Mekanik.Yazi("Ince", alan, new Vector2(130, 46), new Vector2(-DalgaG - 52f, InceY), 22, Mekanik.KeceKahve, Dil.T("popup.frekansInceYazi", "İNCE")).transform.localEulerAngles = new Vector3(0, 0, 90);
            kaba = ayar.hedef > 0.5f ? 0.1f : 0.9f; ince = 0.5f; inceTut = false;
            InceGuncelle();
        }

        void InceGuncelle()
        {
            frekans = Mathf.Clamp01(kaba + (ince - 0.5f) * InceAralik);
            frekansDugme.anchoredPosition = new Vector2(Mathf.Lerp(-DalgaG, DalgaG, kaba), KabaY);
            inceDugme.anchoredPosition = new Vector2(Mathf.Lerp(-DalgaG, DalgaG, ince), InceY);
        }

        void InceKare(Vector2 y, bool bas, float dt)
        {
            float u = Mathf.Clamp01(Mathf.InverseLerp(-DalgaG, DalgaG, y.x));
            if (bas && frekansTut)
            {
                float yeni = Mathf.Round(u * 10f) / 10f; // kaba: 11 çentik, tık tık oturur
                if (!Mathf.Approximately(yeni, kaba)) { kaba = yeni; Ses.Cal(Ses.Tur.Tik, 0.55f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f); Tween.PunchScale(frekansDugme, Vector3.one * 0.12f, 0.15f, 6, useUnscaledTime: true); }
            }
            else if (bas && inceTut)
            {
                float eski = ince; ince = u;
                if (Mathf.FloorToInt(ince * 40f) != Mathf.FloorToInt(eski * 40f)) { Ses.Cal(Ses.Tur.Tik, 0.18f, 1.9f); Titresim.Cal(Titresim.Tur.Hafif, 0.12f); }
            }
            InceGuncelle();
            FrekansIsle(bas && (frekansTut || inceTut), dt, 0.022f, 0f);
        }

        // ------------------------------------------------------------------ R3 Anten
        static readonly Vector2 AntenKok = new(300f, 250f);
        const float AntenBoy = 112f, AntenEnSol = -70f, AntenEnSag = 25f;
        RectTransform anten; RectTransform[] antenSinyal; float antenAci, antenHedef; bool antenTut, antenTamam;

        void AntenKur()
        {
            FrekansKur();
            anten = Mekanik.Duz("Anten", alan, new Vector2(10, AntenBoy), new Color(0.78f, 0.80f, 0.84f)); anten.pivot = new Vector2(0.5f, 0f); anten.anchoredPosition = AntenKok;
            Nokta("Uc", anten, new Vector2(0, AntenBoy * 0.5f), 22f, new Color(0.70f, 0.72f, 0.76f));
            Mekanik.Kece("Kok", alan, new Vector2(44, 30), new Color(0.40f, 0.30f, 0.22f), 12).anchoredPosition = AntenKok;
            // sinyal çizgileri: antenin ucunda üç küçük yay (anten doğruysa yeşil yanar)
            antenSinyal = new RectTransform[3];
            for (int i = 0; i < 3; i++) antenSinyal[i] = Nokta("Sinyal", anten, new Vector2(0, AntenBoy * 0.5f + 20f + i * 16f), 10f + i * 6f, new Color(0.45f, 0.70f, 0.42f, 0f));
            int t = Mathf.Abs(ayar.tohum) % 4;
            antenHedef = -55f + t * 20f;
            antenAci = antenHedef > -20f ? -65f : 20f; antenTamam = false;
            AntenCiz();
        }

        float AntenParazit => Mathf.Clamp01(Mathf.Abs(antenAci - antenHedef) / 45f);

        void AntenCiz()
        {
            anten.localEulerAngles = new Vector3(0, 0, -antenAci);
            float p = AntenParazit;
            for (int i = 0; i < 3; i++) antenSinyal[i].GetComponent<Image>().color = new Color(0.45f, 0.70f, 0.42f, p < 0.2f ? 1f : Mathf.Clamp01(1f - p - i * 0.25f) * 0.6f);
        }

        void AntenKare(Vector2 y, bool bas, float dt)
        {
            if (bas && antenTut)
            {
                var d = y - AntenKok;
                if (d.magnitude > 20f)
                {
                    float eski = antenAci;
                    antenAci = Mathf.Clamp(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, AntenEnSol, AntenEnSag);
                    if (Mathf.FloorToInt(antenAci / 8f) != Mathf.FloorToInt(eski / 8f)) { Ses.Cal(Ses.Tur.Tik, 0.25f, 1.5f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f); }
                }
                bool tamam = AntenParazit < 0.2f;
                if (tamam && !antenTamam) { Ses.Cal(Ses.Tur.Tik, 0.8f, 0.9f); Titresim.Cal(Titresim.Tur.Orta, 0.5f); Tween.PunchScale(anten, Vector3.one * 0.12f, 0.2f, 6, useUnscaledTime: true); }
                antenTamam = tamam;
                AntenCiz();
            }
            if (bas && frekansTut)
            {
                float eski = frekans;
                frekans = Mathf.Clamp01(Mathf.InverseLerp(-DalgaG, DalgaG, y.x));
                frekansDugme.anchoredPosition = new Vector2(Mathf.Lerp(-DalgaG, DalgaG, frekans), DugmeY);
                if (Mathf.FloorToInt(frekans * 20f) != Mathf.FloorToInt(eski * 20f)) { Ses.Cal(Ses.Tur.Tik, 0.3f, 1.6f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f); }
            }
            FrekansIsle(bas && (frekansTut || antenTut), dt, 0.05f, AntenParazit * 0.9f);
        }

        // ------------------------------------------------------------------ B2 Taşıyarak denge
        RectTransform tsZemin, tsMasa; readonly List<RectTransform> tsEngel = new(); float tsYol; int tsGecilen;
        static readonly float[] TsEngel = { 0.18f, 0.40f, 0.62f, 0.82f };
        const float TsHiz = 0.15f, TsOlcek = 1700f; // yol 0..1, ekranda 1700 px

        void TasiKur()
        {
            KuleKur();
            tsZemin = Mekanik.Duz("Zemin", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); tsZemin.anchoredPosition = new Vector2(0, -262);
            tsZemin.SetAsFirstSibling();
            Mekanik.Kece("Yol", alan, new Vector2(740, 26), new Color(0.70f, 0.56f, 0.40f), 10, false).anchoredPosition = new Vector2(0, -262);
            tsEngel.Clear();
            Color[] er = { new(0.72f, 0.36f, 0.30f), new(0.45f, 0.62f, 0.80f), new(0.62f, 0.42f, 0.26f), new(0.98f, 0.80f, 0.35f) };
            for (int i = 0; i < TsEngel.Length; i++)
            {
                var e = Mekanik.Kece("Engel", tsZemin, new Vector2(i % 2 == 0 ? 110 : 60, i % 2 == 0 ? 18 : 34), er[i], 9); tsEngel.Add(e);
            }
            tsMasa = Mekanik.Kece("Masa", tsZemin, new Vector2(220, 60), new Color(0.62f, 0.42f, 0.26f), 12);
            tsYol = 0f; tsGecilen = 0;
            TasiCiz();
        }

        void TasiCiz()
        {
            for (int i = 0; i < tsEngel.Count; i++) { var e = tsEngel[i]; e.anchoredPosition = new Vector2((TsEngel[i] - tsYol) * TsOlcek, 8f); e.gameObject.SetActive(Mathf.Abs(e.anchoredPosition.x) < 420f); }
            tsMasa.anchoredPosition = new Vector2((1.08f - tsYol) * TsOlcek, 22f); tsMasa.gameObject.SetActive(tsMasa.anchoredPosition.x < 520f);
            kuleDolu.sizeDelta = new Vector2(410f * Mathf.Clamp01(tsYol), 20f);
        }

        void TasiKare(Vector2 y, bool bas, float dt)
        {
            var g = Girdi(y, bas);
            float t = Time.unscaledTime;
            float yurur = bas ? 1f : 0f;
            if (bas) tsYol = Mathf.Min(1f, tsYol + TsHiz * dt);
            // yürürken adım sallantısı + devrilme meyli; oyuncunun girdisi ters yöne iter
            kuleHiz += (kuleAci * 1.6f + Mathf.Sin(t * 1.3f) * 7f * ayar.salinim + yurur * Mathf.Sin(t * 7.5f) * 18f * ayar.salinim) * dt;
            kuleHiz += g.x * 150f * dt;
            kuleHiz *= Mathf.Exp(-1.4f * dt);
            kuleAci += kuleHiz * dt;
            while (tsGecilen < TsEngel.Length && tsYol >= TsEngel[tsGecilen])
            {
                float yon = tsGecilen % 2 == 0 ? 1f : -1f;
                kuleHiz += yon * (34f + tsGecilen * 10f) * ayar.salinim;
                Ses.Cal(Ses.Tur.CarpmaPlastik, 0.6f, 0.9f); Titresim.Cal(Titresim.Tur.Orta, 0.6f);
                Tween.ShakeLocalPosition(kule, new Vector3(10f, 6f, 0f), 0.25f, 14, useUnscaledTime: true);
                tsGecilen++;
            }
            kule.localEulerAngles = new Vector3(0, 0, -kuleAci);
            kuleIbre.anchoredPosition = new Vector2(Mathf.Sin(kuleAci * Mathf.Deg2Rad), Mathf.Cos(kuleAci * Mathf.Deg2Rad)) * 230f;
            if (bas && t - sonSes > 0.42f) { sonSes = t; Ses.Cal(Ses.Tur.Adim, 0.35f, 1.1f); }
            TasiCiz();
            if (Mathf.Abs(kuleAci) > 30f && t - sonUyari > 0.35f) { sonUyari = t; Ses.Cal(Ses.Tur.Tik, 0.5f, 1.8f); Titresim.Cal(Titresim.Tur.Uyari); }
            if (tsYol >= 1f && Mathf.Abs(kuleAci) <= KuleYesil)
            {
                Ses.Cal(Ses.Tur.CarpmaSeramik, 0.4f, 1.3f);
                DamgaBas(Dil.T("popup.kuleVardi", "MASADA!"), new Vector2(160, 120));
                basili = false; Basardi(); return;
            }
            if (Mathf.Abs(kuleAci) > KuleSinir) KuleDevrildi();
        }

        void KuleDevrildi()
        {
            ayar.ek = "devrildi";
            Tween.LocalEulerAngles(kule, kule.localEulerAngles, new Vector3(0, 0, kuleAci > 0 ? -85f : 85f), 0.35f, Ease.InQuad, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.CarpmaSeramik, 1f); Titresim.Cal(Titresim.Tur.Sert);
            basili = false; Tasti();
        }

        // ------------------------------------------------------------------ B3 Tek tek indir
        readonly List<RectTransform[]> ttParca = new(); RectTransform[] ttTutulan; Vector2 ttTutBas; Vector2[] ttTutYer, ttKuleYer; int ttIndi; RectTransform ttTepsi;
        static readonly Vector2 TtTepsiYer = new(255f, -170f);

        void TektekKur()
        {
            KuleKur();
            ttParca.Clear(); ttTutulan = null; ttIndi = 0;
            // fincan kulesi: Tabak/Fincan çiftleri alttan üste; en üstteki önce alınır
            RectTransform tabak = null;
            foreach (RectTransform c in kule)
            {
                if (c.name == "Tabak") tabak = c;
                else if (c.name == "Fincan") { ttParca.Add(tabak != null ? new[] { c, tabak } : new[] { c }); tabak = null; }
            }
            ttTepsi = Mekanik.Kece("Tepsi", alan, new Vector2(200, 34), new Color(0.82f, 0.70f, 0.40f), 14); ttTepsi.anchoredPosition = TtTepsiYer;
            var ok = YonOku(TtTepsiYer + new Vector2(0, 110), true); ok.localEulerAngles = new Vector3(0, 0, -90f);
            // süre çubuğu burada inen fincan sayısını gösterir
            kuleDolu.sizeDelta = new Vector2(0f, 20f);
        }

        Vector2 AlanYeri(RectTransform r) => alan.InverseTransformPoint(r.position);

        void TektekBasti(Vector2 y)
        {
            parmakBas = y; ttTutulan = null;
            if (ttParca.Count == 0 || kapaniyor) return;
            var ust = ttParca[ttParca.Count - 1];
            if ((AlanYeri(ust[0]) - y).magnitude > 95f) return;
            ttTutulan = ust; ttTutBas = y; ttTutYer = new Vector2[ust.Length]; ttKuleYer = new Vector2[ust.Length];
            for (int i = 0; i < ust.Length; i++)
            {
                ttKuleYer[i] = ust[i].anchoredPosition; var p = AlanYeri(ust[i]);
                ust[i].SetParent(alan, true); ust[i].anchoredPosition = p; ust[i].localEulerAngles = Vector3.zero; ttTutYer[i] = p;
            }
            ttParca.RemoveAt(ttParca.Count - 1);
            // fincanı kaldırmak kuleyi oynatır: kule ne kadar sallanıyorsa o kadar sert (durulmadan çekmek devirir)
            kuleHiz += (Random.value < 0.5f ? -1f : 1f) * (18f + 8f * ttIndi) * ayar.salinim + kuleHiz * 0.6f;
            Ses.Cal(Ses.Tur.CarpmaSeramik, 0.35f, 1.5f); Titresim.Cal(Titresim.Tur.Hafif, 0.6f);
        }

        void TektekKare(Vector2 y, bool bas, float dt)
        {
            var g = Girdi(y, bas && ttTutulan == null);
            float t = Time.unscaledTime;
            kuleHiz += (kuleAci * 1.6f + Mathf.Sin(t * 1.3f) * 7f * ayar.salinim * (1f + 0.4f * ttIndi)) * dt;
            kuleHiz += g.x * 150f * dt;
            kuleHiz *= Mathf.Exp(-1.4f * dt);
            kuleAci += kuleHiz * dt;
            kule.localEulerAngles = new Vector3(0, 0, -kuleAci);
            kuleIbre.anchoredPosition = new Vector2(Mathf.Sin(kuleAci * Mathf.Deg2Rad), Mathf.Cos(kuleAci * Mathf.Deg2Rad)) * 230f;
            if (ttTutulan != null && bas)
                for (int i = 0; i < ttTutulan.Length; i++) ttTutulan[i].anchoredPosition = ttTutYer[i] + (y - ttTutBas);
            if (Mathf.Abs(kuleAci) > 30f && t - sonUyari > 0.35f) { sonUyari = t; Ses.Cal(Ses.Tur.Tik, 0.5f, 1.8f); Titresim.Cal(Titresim.Tur.Uyari); }
            if (Mathf.Abs(kuleAci) > KuleSinir) { if (ttTutulan != null) TektekGeriKoy(); KuleDevrildi(); }
        }

        void TektekBirakti(Vector2 y)
        {
            if (ttTutulan == null || kapaniyor) return;
            var p = ttTutulan;
            if ((y - TtTepsiYer).magnitude < 170f)
            {
                // tepsiye konur: tepsinin üstünde yan yana dizilir
                float x = TtTepsiYer.x - 60f + (ttIndi % 3) * 60f, yy = TtTepsiYer.y + 30f + (ttIndi / 3) * 50f;
                for (int i = 0; i < p.Length; i++)
                {
                    Tween.UIAnchoredPosition(p[i], new Vector2(x, yy + (i == 0 ? 20f : 0f)), 0.15f, Ease.OutQuad, useUnscaledTime: true);
                    Tween.Scale(p[i], Vector3.one * 0.6f, 0.15f, useUnscaledTime: true);
                }
                ttIndi++; ttTutulan = null;
                Ses.Cal(Ses.Tur.CarpmaSeramik, 0.5f, 1.2f); Titresim.Cal(Titresim.Tur.Hafif, 0.6f);
                kuleDolu.sizeDelta = new Vector2(410f * ttIndi / Mathf.Max(1f, ttIndi + ttParca.Count), 20f);
                if (ttParca.Count == 0)
                {
                    DamgaBas(Dil.T("popup.kuleIndi", "HEPSİ İNDİ!"), new Vector2(-150, 120));
                    basili = false; Basardi();
                }
                return;
            }
            TektekGeriKoy();
        }

        /// Tepsiye götürülmeyen fincan kulenin tepesine geri oturur (kule yeniden sarsılır).
        void TektekGeriKoy()
        {
            var p = ttTutulan; ttTutulan = null;
            for (int i = 0; i < p.Length; i++)
            {
                p[i].SetParent(kule, true);
                Tween.UIAnchoredPosition(p[i], ttKuleYer[i], 0.15f, Ease.OutQuad, useUnscaledTime: true);
                p[i].localEulerAngles = Vector3.zero;
            }
            ttParca.Add(p);
            kuleHiz += (Random.value < 0.5f ? -1f : 1f) * 12f * ayar.salinim;
            Ses.Cal(Ses.Tur.CarpmaSeramik, 0.4f, 1.0f);
        }
    }
}
