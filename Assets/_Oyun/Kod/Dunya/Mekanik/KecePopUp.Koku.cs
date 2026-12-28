using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Koku + vantilatör mini oyunu (PopUpModu.Koku, çeşitlendirme 62–80, 2026-12-28). Koku kaynağı vantilatörün önüne konunca
    /// (KokuBulutu, yerleşim durumu "tur=bas|yelpaze|hiz") açılır. Kuşbakışı oda: solda vantilatör ve lavanta kesesi, sağda
    /// çocuğun başı; başının üstündeki koku çubuğu dolunca başarı (pencere kapanır, dünyadaki koku bulutu çocuğa süzülür).
    ///   V2 "bas" (Başı çevir): vantilatörün başı parmakla döndürülür. Koku dümdüz uçar, duvardan seker; aradaki lamba ve
    ///      saksı kokuyu keser. Doğru açıyla duvardan sektirip çocuğun burnuna ulaştır.
    ///   V3 "yelpaze": üç koku topağı, parmak yelpaze olur: sallayarak topakları çocuğa it. Çok sert sallarsan topak dağılır;
    ///      iki topak çocuğa varınca başarı, ikisi kalmazsa koku dağıldı (başarısız).
    ///   V4 "hiz" (Hız kademesi): 0-1-2-3 düğmesi. 1 kokuyu yolda söndürür (az), 3 savurup dağıtır (fazla), kese de çabuk
    ///      biter; doğru kademeyle kese bitmeden çubuğu doldur.
    /// </summary>
    public partial class KecePopUp
    {
        class KokuTanesi { public RectTransform r; public Image im; public Vector2 p, v; public float omur, guc, faz; public int sekme; public bool olu; }
        readonly List<KokuTanesi> kTaneler = new();
        RectTransform kFanBas, kYelpaze, kMetre, kStokDolu; Image kMetreIm;
        readonly List<RectTransform> kHizDugme = new();
        Vector2 kFan, kCocuk; float kNisan = 37f, kMetreD, kSonCikis, kStok = 1f, kSonUyari = -10f; int kHiz, kEmilen; Vector2 kOnceParmak; bool kParmakVar;
        readonly List<Vector3> kEngel = new(); // x, y, yarıçap
        const float KDuvarX = 345f, KDuvarY = 275f, KBurun = 72f;

        string KokuBaslik() => Tur switch
        {
            "yelpaze" => Dil.T("popup.kokuYelpaze", "Yelpazeyle salla: koku topaklarını çocuğa it! Çok sert sallama"),
            "hiz" => Dil.T("popup.kokuHiz", "Hız düğmesini ayarla: koku ne sönsün ne dağılsın!"),
            _ => Dil.T("popup.kokuBas", "Vantilatörün başını çevir: kokuyu duvardan sektirip çocuğa ulaştır!"),
        };

        void KokuKur()
        {
            kTaneler.Clear(); kEngel.Clear(); kHizDugme.Clear();
            kMetreD = 0f; kStok = 1f; kHiz = 0; kEmilen = 0; kParmakVar = false;
            var zemin = Mekanik.Kece("Zemin", alan, new Vector2(740, 600), new Color(0.84f, 0.72f, 0.56f), 40, false, false); zemin.anchoredPosition = Vector2.zero;
            for (int i = 0; i < 7; i++) Mekanik.Duz("Tahta", zemin, new Vector2(700, 4), new Color(0.74f, 0.60f, 0.44f, 0.6f)).anchoredPosition = new Vector2(0, -260 + i * 86);
            bool hiz = Tur == "hiz", yelpaze = Tur == "yelpaze";
            kFan = hiz ? new Vector2(-260f, -150f) : new Vector2(-260f, -200f);
            kCocuk = hiz ? new Vector2(250f, 120f) : new Vector2(230f, 120f);
            // çocuğun başı (kuşbakışı): saç, yüz, burun; üstünde koku çubuğu
            Nokta("CocukGolge", alan, kCocuk + new Vector2(6, -8), 150f, new Color(0f, 0f, 0f, 0.15f));
            Nokta("Sac", alan, kCocuk + new Vector2(0, 14), 146f, new Color(0.36f, 0.24f, 0.16f));
            Nokta("Yuz", alan, kCocuk + new Vector2(0, -4), 118f, new Color(0.96f, 0.78f, 0.62f));
            Nokta("Goz", alan, kCocuk + new Vector2(-24, 4), 16f, new Color(0.25f, 0.18f, 0.14f)); Nokta("Goz2", alan, kCocuk + new Vector2(24, 4), 16f, new Color(0.25f, 0.18f, 0.14f));
            Nokta("Burun", alan, kCocuk + new Vector2(0, -22), 20f, new Color(0.90f, 0.60f, 0.48f));
            var cerceve = Mekanik.Kece("Cubuk", alan, new Vector2(190, 34), Mekanik.KeceKrem, 16); cerceve.anchoredPosition = kCocuk + new Vector2(0, 112);
            kMetre = Mekanik.Duz("Dolu", cerceve, new Vector2(0, 20), new Color(0.66f, 0.50f, 0.80f)); kMetre.anchorMin = kMetre.anchorMax = new Vector2(0f, 0.5f);
            kMetre.pivot = new Vector2(0f, 0.5f); kMetre.anchoredPosition = new Vector2(10, 0); kMetreIm = kMetre.GetComponent<Image>();
            Mekanik.Kece("Simge", cerceve, new Vector2(30, 30), new Color(0.66f, 0.50f, 0.80f), 15, false, false).anchoredPosition = new Vector2(-112, 0);
            // lavanta kesesi (kaynak) ve vantilatör
            Mekanik.Kece("Kese", alan, new Vector2(70, 60), new Color(0.60f, 0.46f, 0.74f), 26).anchoredPosition = kFan + new Vector2(-70f, -60f);
            if (!yelpaze)
            {
                Nokta("FanGolge", alan, kFan + new Vector2(6, -8), 130f, new Color(0f, 0f, 0f, 0.15f));
                Nokta("FanAyak", alan, kFan, 120f, new Color(0.42f, 0.44f, 0.48f));
                kFanBas = Mekanik.Duz("FanBas", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kFanBas.anchoredPosition = kFan;
                var kafes = Mekanik.Kece("Kafes", kFanBas, new Vector2(46, 150), new Color(0.80f, 0.82f, 0.86f), 20); kafes.anchoredPosition = new Vector2(34, 0);
                for (int i = -2; i <= 2; i++) Mekanik.Duz("Tel", kafes, new Vector2(46, 4), new Color(0.55f, 0.57f, 0.62f)).anchoredPosition = new Vector2(0, i * 26);
                Mekanik.Kece("Motor", kFanBas, new Vector2(60, 70), new Color(0.36f, 0.62f, 0.66f), 20).anchoredPosition = new Vector2(-10, 0);
                KokuNisan(Tur == "hiz" ? Mathf.Atan2(kCocuk.y - kFan.y, kCocuk.x - kFan.x) * Mathf.Rad2Deg : 37f);
            }
            if (Tur == "bas")
            {
                // engeller: lamba (doğrudan yolu keser) ve saksı
                KokuEngel(new Vector2(-10f, -60f), 70f, "lamba"); KokuEngel(new Vector2(175f, 30f), 56f, "saksi");
            }
            else if (yelpaze)
            {
                for (int i = 0; i < 3; i++)
                {
                    var t = new KokuTanesi { p = kFan + new Vector2(20f + i * 46f, 30f - i * 20f), guc = 1f, faz = i * 2.1f };
                    t.r = Nokta("Topak", alan, t.p, 92f, new Color(0.72f, 0.56f, 0.86f, 0.75f)); t.im = t.r.GetComponent<Image>();
                    Nokta("Ic", t.r, new Vector2(-12, 10), 46f, new Color(0.86f, 0.76f, 0.94f, 0.7f));
                    kTaneler.Add(t);
                }
                kYelpaze = Mekanik.Duz("Yelpaze", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
                for (int i = 0; i < 7; i++)
                {
                    var c = Mekanik.Duz("Kanat", kYelpaze, new Vector2(18, 110), i % 2 == 0 ? new Color(0.90f, 0.40f, 0.34f) : new Color(0.98f, 0.86f, 0.62f));
                    c.pivot = new Vector2(0.5f, 0f); c.anchoredPosition = Vector2.zero; c.localEulerAngles = new Vector3(0, 0, -54f + i * 18f);
                }
                Nokta("Mil", kYelpaze, Vector2.zero, 24f, new Color(0.40f, 0.28f, 0.20f));
                kYelpaze.gameObject.SetActive(false);
            }
            else if (Tur == "hiz")
            {
                var kutu = Mekanik.Kece("HizKutu", alan, new Vector2(330, 110), Mekanik.KeceKrem, 30); kutu.anchoredPosition = new Vector2(170f, -250f);
                for (int i = 0; i < 4; i++)
                {
                    var d = Nokta("Hiz" + i, alan, new Vector2(60f + i * 74f, -250f), 64f, new Color(0.80f, 0.78f, 0.72f));
                    Mekanik.Yazi("No", d, new Vector2(56, 56), Vector2.zero, 36, Mekanik.KeceKahve, i.ToString());
                    kHizDugme.Add(d);
                }
                var stok = Mekanik.Kece("Stok", alan, new Vector2(160, 26), Mekanik.KeceKrem, 12); stok.anchoredPosition = kFan + new Vector2(50f, -115f);
                kStokDolu = Mekanik.Duz("StokDolu", stok, new Vector2(140, 14), new Color(0.60f, 0.46f, 0.74f)); kStokDolu.anchorMin = kStokDolu.anchorMax = new Vector2(0f, 0.5f);
                kStokDolu.pivot = new Vector2(0f, 0.5f); kStokDolu.anchoredPosition = new Vector2(10, 0);
                HizSec(0);
            }
        }

        void KokuEngel(Vector2 p, float r, string ad)
        {
            Nokta("EngelGolge", alan, p + new Vector2(8, -10), r * 2f, new Color(0f, 0f, 0f, 0.15f));
            if (ad == "lamba")
            {
                Nokta("Abajur", alan, p, r * 2f, new Color(0.96f, 0.88f, 0.62f));
                Nokta("AbajurIc", alan, p, r * 1.2f, new Color(0.98f, 0.94f, 0.78f));
                Nokta("Ampul", alan, p, r * 0.5f, new Color(1f, 0.98f, 0.86f));
            }
            else
            {
                Nokta("Saksi", alan, p, r * 2f, new Color(0.78f, 0.46f, 0.32f));
                for (int i = 0; i < 6; i++) { float a = i * 60f * Mathf.Deg2Rad; Nokta("Yaprak", alan, p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r * 0.45f, r * 0.9f, new Color(0.36f, 0.62f, 0.34f)); }
            }
            kEngel.Add(new Vector3(p.x, p.y, r));
        }

        void KokuNisan(float aci)
        {
            kNisan = aci;
            if (kFanBas != null) kFanBas.localEulerAngles = new Vector3(0, 0, aci);
        }

        void HizSec(int h)
        {
            kHiz = h;
            for (int i = 0; i < kHizDugme.Count; i++)
            {
                kHizDugme[i].GetComponent<Image>().color = i == h ? (h == 3 ? Mekanik.KeceKirmizi : h == 0 ? new Color(0.62f, 0.60f, 0.56f) : Mekanik.KeceYesil) : new Color(0.80f, 0.78f, 0.72f);
                kHizDugme[i].localScale = Vector3.one * (i == h ? 1.12f : 1f);
            }
        }

        void KokuBasti(Vector2 y)
        {
            kOnceParmak = y; kParmakVar = true;
            if (Tur == "hiz")
                for (int i = 0; i < kHizDugme.Count; i++)
                    if ((y - kHizDugme[i].anchoredPosition).magnitude < 44f) { HizSec(i); Ses.Cal(Ses.Tur.Tik, 0.6f, 0.9f + i * 0.12f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); return; }
        }

        void KokuBirakti(Vector2 y) { kParmakVar = false; if (kYelpaze != null) kYelpaze.gameObject.SetActive(false); }

        void KokuKare(Vector2 y, bool bas, float dt)
        {
            if (kapaniyor) return;
            var parmakHiz = bas && kParmakVar ? (y - kOnceParmak) / Mathf.Max(0.001f, dt) : Vector2.zero;
            if (bas) kOnceParmak = y;
            switch (Tur)
            {
                case "yelpaze": YelpazeKare(y, bas, parmakHiz, dt); break;
                case "hiz": HizKare(dt); break;
                default:
                    if (bas && kParmakVar)
                    {
                        var d = y - kFan;
                        if (d.magnitude > 40f)
                        {
                            float a = Mathf.Clamp(Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg, -10f, 100f);
                            if (Mathf.Abs(Mathf.DeltaAngle(a, kNisan)) > 3f && Time.unscaledTime - sonSes > 0.1f) { sonSes = Time.unscaledTime; Ses.Cal(Ses.Tur.Tik, 0.15f, 1.5f); }
                            KokuNisan(a);
                        }
                    }
                    KokuSal(0.07f, 300f, 4f, 14f, 0.05f, 4.5f, dt);
                    break;
            }
            kMetreD = Mathf.Max(0f, kMetreD - (Tur == "yelpaze" ? 0f : 0.05f) * dt);
            kMetre.sizeDelta = new Vector2(170f * Mathf.Clamp01(kMetreD), 20f);
            if (kMetreD >= 1f) KokuUlasti();
        }

        /// Vantilatörden koku taneleri: aralık, hız, açı saçılması (derece), dalga genliği, sönme hızı (1/sn), ömür.
        void KokuSal(float aralik, float hiz, float sacilma, float dalga, float sonme, float omur, float dt)
        {
            if (aralik > 0f && Time.unscaledTime - kSonCikis >= aralik)
            {
                kSonCikis = Time.unscaledTime;
                float a = (kNisan + Random.Range(-sacilma, sacilma)) * Mathf.Deg2Rad;
                var yon = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                var t = kTaneler.Find(x => x.olu) ?? new KokuTanesi();
                if (t.r == null) { t.r = Nokta("Koku", alan, Vector2.zero, 30f, new Color(0.72f, 0.56f, 0.86f, 0.8f)); t.im = t.r.GetComponent<Image>(); kTaneler.Add(t); }
                t.olu = false; t.p = kFan + yon * 70f; t.v = yon * hiz; t.omur = omur; t.guc = 1f; t.sekme = 0; t.faz = Random.value * 6f;
                t.r.gameObject.SetActive(true);
                if (Tur == "hiz") { kStok = Mathf.Max(0f, kStok - 0.012f); kStokDolu.sizeDelta = new Vector2(140f * kStok, 14f); }
            }
            foreach (var t in kTaneler)
            {
                if (t.olu) continue;
                t.omur -= dt; t.guc -= sonme * dt;
                if (t.omur <= 0f || t.guc <= 0.05f) { TaneOldu(t, false); continue; }
                t.p += t.v * dt;
                // duvardan seker (en çok 2 kez)
                if (Mathf.Abs(t.p.x) > KDuvarX) { t.v.x = -t.v.x; t.p.x = Mathf.Sign(t.p.x) * KDuvarX; t.sekme++; }
                if (Mathf.Abs(t.p.y) > KDuvarY) { t.v.y = -t.v.y; t.p.y = Mathf.Sign(t.p.y) * KDuvarY; t.sekme++; }
                if (t.sekme > 2) { TaneOldu(t, false); continue; }
                bool kesildi = false;
                foreach (var e in kEngel) if ((t.p - new Vector2(e.x, e.y)).magnitude < e.z) { kesildi = true; break; }
                if (kesildi) { TaneOldu(t, true); continue; }
                var dik = new Vector2(-t.v.y, t.v.x).normalized;
                t.r.anchoredPosition = t.p + dik * Mathf.Sin(Time.unscaledTime * 6f + t.faz) * dalga;
                t.r.localScale = Vector3.one * (0.8f + 0.5f * (1f - t.guc) * (Tur == "hiz" && kHiz == 3 ? 3f : 1f));
                t.im.color = new Color(0.72f, 0.56f, 0.86f, 0.8f * t.guc);
                if ((t.p - (kCocuk + new Vector2(0, -22f))).magnitude < KBurun)
                {
                    kMetreD += 0.06f * t.guc;
                    TaneOldu(t, false);
                    if (Time.unscaledTime - sonSes > 0.35f) { sonSes = Time.unscaledTime; Ses.Cal(Ses.Tur.Sur, 0.3f, 1.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f); }
                }
            }
        }

        void TaneOldu(KokuTanesi t, bool carpti)
        {
            t.olu = true;
            t.r.gameObject.SetActive(false);
            if (carpti && Time.unscaledTime - kSonUyari > 1.8f) { kSonUyari = Time.unscaledTime; Uyar(Dil.T("popup.kokuEngel", "Koku engele çarpıyor: duvardan sektir!"), 1.3f); }
        }

        void HizKare(float dt)
        {
            if (kHiz > 0 && kStok > 0f)
            {
                switch (kHiz)
                {
                    case 1: KokuSal(0.14f, 90f, 2f, 8f, 0.08f, 3.4f, dt); break;
                    case 2: KokuSal(0.09f, 200f, 4f, 16f, 0.08f, 3.4f, dt); break;
                    default: KokuSal(0.05f, 380f, 22f, 60f, 0.65f, 3.4f, dt); break;
                }
                if (Time.unscaledTime - sonSes > 0.3f) { sonSes = Time.unscaledTime; Ses.Cal(Ses.Tur.Sur, 0.12f + kHiz * 0.05f, 0.9f + kHiz * 0.25f); }
            }
            else KokuSal(0f, 0f, 0f, 16f, kHiz == 3 ? 0.65f : 0.08f, 3.4f, dt);
            if (kStok <= 0f && kMetreD < 1f && kTaneler.TrueForAll(x => x.olu))
            {
                Uyar(Dil.T("popup.kokuBitti", "Kese boşaldı: koku dağıldı!"), 2f);
                Tasti();
            }
        }

        void YelpazeKare(Vector2 y, bool bas, Vector2 parmakHiz, float dt)
        {
            float hiz = parmakHiz.magnitude;
            if (bas && kParmakVar)
            {
                kYelpaze.gameObject.SetActive(true); kYelpaze.anchoredPosition = y;
                if (hiz > 40f) kYelpaze.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(parmakHiz.y, parmakHiz.x) * Mathf.Rad2Deg - 90f);
                if (hiz > 900f && Time.unscaledTime - sonSes > 0.22f) { sonSes = Time.unscaledTime; Ses.Cal(Ses.Tur.Sur, 0.3f, 1.7f); Titresim.Cal(Titresim.Tur.Hafif, 0.15f); }
            }
            int kalan = 0;
            foreach (var t in kTaneler)
            {
                if (t.olu) continue;
                if (bas && kParmakVar)
                {
                    float d = (t.p - y).magnitude;
                    if (d < 240f)
                    {
                        float etki = 1f - d / 240f;
                        t.v += Vector2.ClampMagnitude(parmakHiz, 2400f) * dt * 2.6f * etki;
                        if (hiz > 2900f && etki > 0.3f)
                        {
                            // çok sert: topak dağılır
                            t.guc -= 1.6f * dt;
                            if (Time.unscaledTime - kSonUyari > 1.2f) { kSonUyari = Time.unscaledTime; Uyar(Dil.T("popup.kokuSert", "Çok sert salladın: koku dağılıyor!"), 1.1f); Ses.Cal(Ses.Tur.Buhar, 0.35f, 1.5f); }
                        }
                    }
                }
                t.v = Vector2.ClampMagnitude(t.v * Mathf.Exp(-2.2f * dt), 650f);
                t.p += t.v * dt + new Vector2(Mathf.Sin(Time.unscaledTime * 1.7f + t.faz), Mathf.Cos(Time.unscaledTime * 1.3f + t.faz)) * 6f * dt;
                if (Mathf.Abs(t.p.x) > KDuvarX - 40f) { t.v.x = -t.v.x * 0.5f; t.p.x = Mathf.Sign(t.p.x) * (KDuvarX - 40f); }
                if (Mathf.Abs(t.p.y) > KDuvarY - 40f) { t.v.y = -t.v.y * 0.5f; t.p.y = Mathf.Sign(t.p.y) * (KDuvarY - 40f); }
                t.r.anchoredPosition = t.p;
                t.r.localScale = Vector3.one * Mathf.Lerp(0.4f, 1f, Mathf.Clamp01(t.guc));
                t.im.color = new Color(0.72f, 0.56f, 0.86f, 0.75f * Mathf.Clamp01(t.guc + 0.2f));
                if (t.guc < 0.35f)
                {
                    t.olu = true; var r = t.r;
                    Tween.Scale(r, r.localScale * 1.8f, 0.4f, useUnscaledTime: true); Tween.Alpha(t.im, 0f, 0.4f, useUnscaledTime: true);
                    continue;
                }
                if ((t.p - (kCocuk + new Vector2(0, -22f))).magnitude < KBurun + 20f)
                {
                    t.olu = true; kEmilen++; kMetreD = kEmilen / 2f; var r = t.r;
                    Tween.UIAnchoredPosition(r, kCocuk + new Vector2(0, -22f), 0.3f, Ease.InQuad, useUnscaledTime: true);
                    Tween.Scale(r, Vector3.one * 0.1f, 0.3f, Ease.InQuad, useUnscaledTime: true);
                    Ses.Cal(Ses.Tur.Sur, 0.5f, 1.3f); Ses.Cal(Ses.Tur.Isilti, 0.4f, 1.2f); Titresim.Cal(Titresim.Tur.Orta, 0.4f);
                    continue;
                }
                kalan++;
            }
            if (kEmilen < 2 && kEmilen + kalan < 2) { Uyar(Dil.T("popup.kokuDagildi", "Koku dağıldı!"), 2f); Tasti(); }
        }

        void KokuUlasti()
        {
            if (kapaniyor) return;
            Ses.Cal(Ses.Tur.Isilti, 0.7f, 1.1f);
            Tween.PunchScale(kMetre.parent, Vector3.one * 0.15f, 0.3f, 6, useUnscaledTime: true);
            Basardi();
        }
    }
}
