using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    // ------------------------------------------------------------------ el işleri (2026-12-27, kullanıcı kuralı)
    // "Oyuncunun fiziksel bir iş yaptığı etkileşimler tek dokunuşla anında bitmez; her zaman mini oyunla oyuncu kendisi yapar."
    // Vana kolundaki his örnek alınır: direnç, tık sesi, titreşim, sonda damga. Ortak pencereler:
    //  - Salter: sigorta şalterinin kolunu parmakla aşağı çek (ya da yukarı it). İlk ayrılma serttir; kol yarıyı geçince "tak"
    //    diye yerine oturur, ampul söner (yanar). Yarıda bırakılırsa kol geri yaylanır.
    //  - Kurma: daire çizerek çevirme. "kutu" müzik kutusunun kolu (yay göstergesi dolar), "araba" kurmalı arabanın anahtarı
    //    (her tam tur bir tur, sayaç görünür; parmak kalkınca kısa bekleyip o kadar turla biter), "radyo" radyonun açma düğmesi
    //    (ilk çentik sert, "tık" sonra cızırtı). Cırcır: geri çevirmek kurmayı bozmaz.
    //  - Ayna: küçük pencere ekranın altında, dünya görünür kalır. Aynayı yana sürükleyerek açısını ayarla; dünyadaki ayna ve
    //    ışık lekesi parmakla canlı kayar (ayar.aynaOnizle). 4 çentikte tık + titreşim, bırakınca en yakın çentiğe oturur.
    //  - CatiKapagi (2026-12-28, Seviye 71): açık çatı kapağını parmakla aşağı çek (yaylı, dirençli; sona yaklaşınca "tok" diye
    //    kasaya oturur), sonra yandaki sürgüyü sağa kaydırıp kilitle ("çıt"). Yarıda bırakılan kapak geri yaylanır.
    //  - Kadran "zamanlayici" (KadranKur'dan): domates zamanlayıcının kadranını sağa çevir; en az 10 dakika kurulunca oturur.
    public partial class KecePopUp
    {
        bool ElIsMi => mod >= PopUpModu.Salter;

        string ElIsBaslik() => mod switch
        {
            PopUpModu.Salter => ayar.salterIndir ? Dil.T("popup.salterIndir", "Şalterin kolunu parmağınla aşağı çek!")
                                                 : Dil.T("popup.salterKaldir", "Şalterin kolunu parmağınla yukarı it!"),
            PopUpModu.Kurma => ayar.kurma switch
            {
                "araba" => Dil.T("popup.kurmaAraba", "Anahtarı daire çizerek çevir: her tur bir metre yol!"),
                "radyo" => Dil.T("popup.kurmaRadyo", "Radyonun düğmesini sağa çevir!"),
                "limon" => Dil.F("popup.kurmaLimon", "Limonu daire çizerek sık: {0} ya da {1} tur, ne az ne çok!", LimonAz, LimonCok),
                _ => Dil.T("popup.kurmaKutu", "Kolu daire çizerek çevir, müzik kutusunu kur!"),
            },
            PopUpModu.CatiKapagi => Dil.T("popup.catiKapagi", "Kapağı aşağı çek, sonra sürgüyü sağa kaydır!"),
            _ => Dil.T("popup.aynaHalka", "Aynayı yana sürükle: ışık lekesini parlayan halkaya getir!"),
        };

        void ElIsKur()
        {
            switch (mod)
            {
                case PopUpModu.Salter: SalterKur(); break;
                case PopUpModu.Kurma: KurmaKur(); break;
                case PopUpModu.CatiKapagi: CatiKur(); break;
                default: AynaKur(); break;
            }
        }

        void ElIsBasti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Salter: SalterBasti(y); break;
                case PopUpModu.Kurma: kurmaOnceki = float.NaN; kurmaBekle = -1f; break;
                case PopUpModu.CatiKapagi: CatiBasti(y); break;
                default: aynaBasX = y.x; aynaBasU = aynaU; aynaYay.Stop(); break;
            }
        }

        void ElIsKare(Vector2 y)
        {
            if (mod == PopUpModu.Kurma) KurmaKare();
            if (!basili || kapaniyor) return;
            switch (mod)
            {
                case PopUpModu.Salter: SalterCek(y); break;
                case PopUpModu.Kurma: KurmaCevir(y); break;
                case PopUpModu.CatiKapagi: CatiCek(y); break;
                default: AynaSurukle(y); break;
            }
        }

        void ElIsBirakti()
        {
            switch (mod)
            {
                case PopUpModu.Salter: SalterBirakti(); break;
                case PopUpModu.Kurma: KurmaBirakti(); break;
                case PopUpModu.CatiKapagi: CatiBirakti(); break;
                default: AynaBirakti(); break;
            }
        }

        /// Bitiş damgası (vana kolundaki gibi): yeşil keçe, eğik, büyükten oturur.
        RectTransform DamgaBas(string yazi, Vector2 yer)
        {
            var d = Mekanik.Kece("Damga", alan, new Vector2(330, 110), Mekanik.KeceYesil, 30, true, true); d.anchoredPosition = yer;
            var dy = Mekanik.Yazi("Yazi", d, new Vector2(300, 90), Vector2.zero, 50, Color.white, yazi);
            dy.enableAutoSizing = true; dy.fontSizeMin = 24; dy.fontSizeMax = 50; dy.raycastTarget = false;
            d.localEulerAngles = new Vector3(0, 0, -8f); d.localScale = Vector3.one * 1.6f;
            Tween.Scale(d, Vector3.one, 0.22f, Ease.OutBack, useUnscaledTime: true);
            return d;
        }

        static Vector2 Yon(float a) => new(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));

        // ------------------------------------------------------------------ çatı kapağı (Seviye 71)
        RectTransform catiKapak, catiSurgu; readonly System.Collections.Generic.List<RectTransform> catiOklar = new();
        float catiP, surguP, catiOnceki; int catiAsama; bool catiTut; Tween catiYay;
        const float CatiY = -130f, CatiUst = 300f, SurguBas = 150f, SurguSon = 250f;
        float CatiKapakY => Mathf.Lerp(CatiY + CatiUst, CatiY, catiP);

        void CatiKur()
        {
            // kasa ve çatıdaki delik (gökyüzü); kapak delikten yukarı açık durur
            Mekanik.Kece("Kasa", alan, new Vector2(420, 330), new Color(0.50f, 0.36f, 0.24f), 26).anchoredPosition = new Vector2(-40, CatiY);
            Mekanik.Kece("Delik", alan, new Vector2(350, 262), new Color(0.48f, 0.66f, 0.82f), 18, false, false).anchoredPosition = new Vector2(-40, CatiY);
            Mekanik.Kece("Bulut", alan, new Vector2(120, 46), new Color(0.95f, 0.96f, 0.97f), 23, false, false).anchoredPosition = new Vector2(-90, CatiY + 50);
            catiKapak = Mekanik.Duz("Kapak", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Tahta", catiKapak, new Vector2(350, 262), new Color(0.78f, 0.58f, 0.38f), 18);
            foreach (float yy in new[] { -70f, 0f, 70f }) Mekanik.Duz("Cizgi", catiKapak, new Vector2(320, 6), new Color(0.64f, 0.46f, 0.30f)).anchoredPosition = new Vector2(0, yy);
            var ip = Mekanik.Duz("Ip", catiKapak, new Vector2(6, 90), new Color(0.90f, 0.86f, 0.74f)); ip.anchoredPosition = new Vector2(0, -176);
            Mekanik.Kece("Halka", catiKapak, new Vector2(56, 56), Mekanik.KeceKirmizi, 28).anchoredPosition = new Vector2(0, -226);
            // sürgü yuvası kasanın sağında; sürgü kapak oturunca görünür
            Mekanik.Kece("SurguYuva", alan, new Vector2(170, 54), new Color(0.40f, 0.40f, 0.42f), 14, false, false).anchoredPosition = new Vector2(SurguBas + 10, CatiY - 100);
            Mekanik.Kece("Karsilik", alan, new Vector2(54, 70), new Color(0.32f, 0.32f, 0.34f), 12, false, false).anchoredPosition = new Vector2(SurguSon + 40, CatiY - 100);
            catiSurgu = Mekanik.Duz("Surgu", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Demir", catiSurgu, new Vector2(150, 30), new Color(0.66f, 0.68f, 0.72f), 14, false, false);
            Mekanik.Kece("Topuz", catiSurgu, new Vector2(46, 46), Mekanik.KeceSari, 23).anchoredPosition = new Vector2(-30, 0);
            catiP = 0f; surguP = 0f; catiAsama = 0; catiTut = false;
            CatiGuncelle(); CatiOklar(true);
        }

        void CatiOklar(bool dikey)
        {
            foreach (var o in catiOklar) if (o != null) Object.Destroy(o.gameObject);
            catiOklar.Clear();
            for (int i = 0; i < 5; i++)
            {
                var o = Mekanik.Kece("Ok", alan, Vector2.one * (20f + i * 4f), Mekanik.KeceSari, 13f, false, false);
                o.anchoredPosition = dikey ? new Vector2(230, CatiY + 230 - i * 55f) : new Vector2(-170 + i * 55f, CatiY - 190);
                catiOklar.Add(o);
            }
        }

        void CatiGuncelle()
        {
            if (catiKapak != null) catiKapak.anchoredPosition = new Vector2(-40, CatiKapakY);
            if (catiSurgu != null) { catiSurgu.anchoredPosition = new Vector2(Mathf.Lerp(SurguBas, SurguSon, surguP), CatiY - 100); catiSurgu.gameObject.SetActive(catiAsama > 0); }
        }

        void CatiBasti(Vector2 y)
        {
            catiTut = catiAsama == 0
                ? Mathf.Abs(y.x + 40f) < 220f && y.y < CatiKapakY + 150f && y.y > CatiKapakY - 280f
                : catiAsama == 1 && Mathf.Abs(y.x - Mathf.Lerp(SurguBas, SurguSon, surguP)) < 140f && Mathf.Abs(y.y - (CatiY - 100f)) < 90f;
            if (catiTut) { catiYay.Stop(); catiOnceki = catiAsama == 0 ? y.y : y.x; Ses.Cal(Ses.Tur.Tik, 0.3f, 1.2f); }
        }

        void CatiCek(Vector2 y)
        {
            if (!catiTut) return;
            if (catiAsama == 0)
            {
                float dy = catiOnceki - y.y; catiOnceki = y.y; // aşağı çekmek ilerletir
                float eski = catiP;
                catiP = Mathf.Clamp01(catiP + dy * (catiP < 0.2f ? 0.45f : 0.85f) / CatiUst); // menteşe ilk başta sert
                CatiGuncelle();
                if (Mathf.FloorToInt(catiP * 5f) != Mathf.FloorToInt(eski * 5f)) { Ses.Cal(Ses.Tur.Tik, 0.3f, 0.7f + catiP * 0.3f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f + catiP * 0.3f); }
                if (catiP >= 0.9f) CatiOtur();
            }
            else if (catiAsama == 1)
            {
                float dx = y.x - catiOnceki; catiOnceki = y.x;
                float eski = surguP;
                surguP = Mathf.Clamp01(surguP + dx * 0.9f / (SurguSon - SurguBas));
                CatiGuncelle();
                if (Mathf.FloorToInt(surguP * 4f) != Mathf.FloorToInt(eski * 4f)) { Ses.Cal(Ses.Tur.Tik, 0.35f, 1.3f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
                if (surguP >= 0.95f) CatiSurguldu();
            }
        }

        void CatiBirakti()
        {
            if (kapaniyor || !catiTut) return;
            catiTut = false;
            if (catiAsama == 0 && catiP > 0f && catiP < 0.9f)
            {
                // yaylı menteşe: yarıda bırakılan kapak geri kalkar
                catiYay = Tween.Custom(this, catiP, 0f, 0.35f, (s, v) => { s.catiP = v; s.CatiGuncelle(); }, Ease.OutBack, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Tik, 0.4f, 0.7f);
            }
        }

        /// Kapak kasaya "tok" diye oturur: ağır tahta sesi, toz, orta titreşim; sürgü belirir.
        void CatiOtur()
        {
            catiTut = false; catiAsama = 1; catiP = 1f; CatiGuncelle();
            Tween.PunchScale(catiKapak, Vector3.one * 0.06f, 0.25f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.KapiKapanma, 0.9f, 0.9f); Titresim.Cal(Titresim.Tur.Orta);
            catiSurgu.localScale = Vector3.zero; Tween.Scale(catiSurgu, Vector3.one, 0.22f, Ease.OutBack, useUnscaledTime: true);
            CatiOklar(false);
        }

        void CatiSurguldu()
        {
            if (kapaniyor) return;
            basili = false; catiTut = false; catiAsama = 2; surguP = 1f; CatiGuncelle();
            foreach (var o in catiOklar) if (o != null) o.gameObject.SetActive(false);
            Tween.PunchScale(catiSurgu, Vector3.one * 0.15f, 0.2f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, 0.9f, 1.35f); Titresim.Cal(Titresim.Tur.Orta);
            DamgaBas(Dil.T("popup.catiSurgulendi", "SÜRGÜLENDİ!"), new Vector2(180, -230));
            Basardi();
        }

        // ------------------------------------------------------------------ şalter
        RectTransform salterKol, ampul, ampulIsik; float salterP; bool salterTut; Tween salterYay;
        const float SalterUst = 120f, SalterAlt = -120f;
        float SalterY => ayar.salterIndir ? Mathf.Lerp(SalterUst, SalterAlt, salterP) : Mathf.Lerp(SalterAlt, SalterUst, salterP);

        void SalterKur()
        {
            var kutu = Mekanik.Kece("Kutu", alan, new Vector2(380, 520), new Color(0.80f, 0.80f, 0.78f), 40); kutu.anchoredPosition = new Vector2(-90, -20);
            var yuva = Mekanik.Kece("Yuva", alan, new Vector2(96, 330), new Color(0.30f, 0.30f, 0.32f), 30, false, false); yuva.anchoredPosition = new Vector2(-90, -20);
            // dünya genelinde şalter işaretleri: I açık (üst), O kapalı (alt)
            Mekanik.Yazi("Ac", alan, new Vector2(90, 70), new Vector2(-200, SalterUst - 20f), 54, Mekanik.KeceKahve, "I").raycastTarget = false;
            Mekanik.Yazi("Kapa", alan, new Vector2(90, 70), new Vector2(-200, SalterAlt - 20f), 54, Mekanik.KeceKahve, "O").raycastTarget = false;
            // yön: yuvanın sağında sarı noktalar, sonda ok başı
            float yb = ayar.salterIndir ? 1f : -1f;
            for (int i = 0; i < 5; i++)
            {
                var o = Mekanik.Kece("Ok", alan, Vector2.one * (20f + i * 4f), Mekanik.KeceSari, 13f, false, false);
                o.anchoredPosition = new Vector2(30, -20 + yb * (110f - i * 50f));
            }
            var ucu = Mekanik.Duz("OkUcu", alan, new Vector2(4, 4), new Color(0, 0, 0, 0)); ucu.anchoredPosition = new Vector2(30, -20 - yb * 150f);
            ucu.localEulerAngles = new Vector3(0, 0, ayar.salterIndir ? -90f : 90f);
            foreach (float k in new[] { 145f, -145f })
            {
                var c = Mekanik.Duz("Kanat", ucu, new Vector2(56, 20), Mekanik.KeceSari); c.pivot = new Vector2(0f, 0.5f); c.anchoredPosition = Vector2.zero; c.localEulerAngles = new Vector3(0, 0, k);
            }
            // kol: yuvada kayan kırmızı tutamak
            salterKol = Mekanik.Duz("Kol", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Sap", salterKol, new Vector2(56, 120), new Color(0.55f, 0.55f, 0.58f), 20, false, false);
            Mekanik.Kece("Tutamak", salterKol, new Vector2(170, 96), Mekanik.KeceKirmizi, 36);
            // ampul: evin ışığı (indirince söner, kaldırınca yanar)
            ampulIsik = Mekanik.Kece("Isik", alan, new Vector2(230, 230), new Color(1f, 0.92f, 0.55f, 0.35f), 115, false, false); ampulIsik.anchoredPosition = new Vector2(240, 140);
            ampul = Mekanik.Kece("Ampul", alan, new Vector2(140, 160), Mekanik.KeceSari, 70); ampul.anchoredPosition = new Vector2(240, 150);
            Mekanik.Kece("Duy", alan, new Vector2(80, 60), new Color(0.6f, 0.6f, 0.62f), 12, false, false).anchoredPosition = new Vector2(240, 50);
            salterP = 0f; SalterGuncelle(); AmpulYak(!ayar.salterIndir, true);
        }

        void SalterGuncelle() { if (salterKol != null) salterKol.anchoredPosition = new Vector2(-90, -20 + SalterY); }

        void AmpulYak(bool yan, bool hemen)
        {
            var k = ampul != null ? ampul.GetComponent<Kece>() : null;
            if (k != null) k.RenkAyarla(yan ? Mekanik.KeceSari : new Color(0.62f, 0.62f, 0.60f));
            if (ampulIsik != null) { if (hemen) ampulIsik.localScale = yan ? Vector3.one : Vector3.zero; else Tween.Scale(ampulIsik, yan ? Vector3.one : Vector3.zero, 0.25f, yan ? Ease.OutBack : Ease.InQuad, useUnscaledTime: true); }
        }

        void SalterBasti(Vector2 y)
        {
            salterTut = Mathf.Abs(y.x + 90f) < 170f && Mathf.Abs(y.y - (-20f + SalterY)) < 130f;
            if (salterTut) { salterYay.Stop(); kolOnceki = y.y; Ses.Cal(Ses.Tur.Tik, 0.3f, 1.4f); }
        }

        void SalterCek(Vector2 y)
        {
            if (!salterTut) return;
            float dy = y.y - kolOnceki; kolOnceki = y.y;
            if (ayar.salterIndir) dy = -dy; // indirirken aşağı ilerletir
            // direnç: yay kolu yerinde tutar; ilk çeyrek sert, sonra kolaylaşır
            float direnc = salterP < 0.25f ? 0.35f : 0.8f;
            float eski = salterP;
            salterP = Mathf.Clamp01(salterP + dy * direnc / (SalterUst - SalterAlt));
            SalterGuncelle();
            if (Mathf.FloorToInt(salterP * 6f) != Mathf.FloorToInt(eski * 6f)) { Ses.Cal(Ses.Tur.Tik, 0.35f, 0.9f + salterP * 0.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.35f + salterP * 0.3f); }
            if (salterP < 0.25f && dy > 0f) Tween.ShakeLocalPosition(salterKol, new Vector3(2f, 0f, 0f), 0.06f, 20, useUnscaledTime: true);
            if (salterP >= 0.62f) SalterOtur();
        }

        void SalterBirakti()
        {
            if (kapaniyor || !salterTut) return;
            salterTut = false;
            if (salterP >= 0.5f) { SalterOtur(); return; }
            if (salterP <= 0f) return;
            salterYay = Tween.Custom(this, salterP, 0f, 0.28f, (s, v) => { s.salterP = v; s.SalterGuncelle(); }, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f);
        }

        /// Kol "tak" diye sona oturur: ağır şak sesi, orta titreşim, ampul söner/yanar, damga.
        void SalterOtur()
        {
            if (kapaniyor) return;
            basili = false; salterTut = false; salterYay.Stop();
            salterYay = Tween.Custom(this, salterP, 1f, 0.08f, (s, v) => { s.salterP = v; s.SalterGuncelle(); }, Ease.InQuad, useUnscaledTime: true);
            Tween.PunchScale(salterKol, Vector3.one * 0.12f, 0.25f, 6, useUnscaledTime: true, startDelay: 0.08f);
            Ses.Cal(Ses.Tur.IsikAnahtari, 1f, 0.75f); Ses.Cal(Ses.Tur.Kapak, 0.5f, 0.7f); Titresim.Cal(Titresim.Tur.Orta);
            AmpulYak(!ayar.salterIndir, false);
            DamgaBas(ayar.salterIndir ? Dil.T("popup.salterIndi", "KESİLDİ!") : Dil.T("popup.salterKalkti", "IŞIK GELDİ!"), new Vector2(180, -210));
            Basardi();
        }

        // ------------------------------------------------------------------ kurma (müzik kutusu, kurmalı araba, radyo düğmesi)
        RectTransform kurmaDonen, yayDolu; TMPro.TMP_Text kurmaSayac; RectTransform[] kurmaBoncuk;
        float kurmaAci, kurmaOnceki = float.NaN, kurmaHedef, kurmaBekle = -1f; int kurmaTur; bool radyoAcik;
        Vector2 kurmaMerkez;

        void KurmaKur()
        {
            kurmaMerkez = new Vector2(-60, -10); kurmaAci = 0f; kurmaOnceki = float.NaN; kurmaBekle = -1f;
            Color pirinc = new(0.80f, 0.62f, 0.32f), tahta = new(0.62f, 0.42f, 0.26f);
            switch (ayar.kurma)
            {
                case "araba":
                {
                    kurmaTur = Mathf.Clamp(ayar.kurmaBas, 0, Mathf.Max(1, ayar.kurmaEnCok));
                    kurmaHedef = Mathf.Max(1, ayar.kurmaEnCok) * 360f; kurmaAci = kurmaTur * 360f;
                    var govde = Mekanik.Kece("Araba", alan, new Vector2(520, 250), Mekanik.KeceKirmizi, 60); govde.anchoredPosition = kurmaMerkez + new Vector2(0, -60);
                    Mekanik.Kece("Cam", govde, new Vector2(200, 90), new Color(0.75f, 0.86f, 0.92f), 30, false, false).anchoredPosition = new Vector2(-40, 60);
                    foreach (float x in new[] { -160f, 160f }) Mekanik.Kece("Teker", alan, new Vector2(120, 120), new Color(0.25f, 0.24f, 0.24f), 60).anchoredPosition = kurmaMerkez + new Vector2(x, -190);
                    kurmaDonen = Mekanik.Duz("Anahtar", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kurmaDonen.anchoredPosition = kurmaMerkez + new Vector2(0, 40);
                    kurmaMerkez = kurmaDonen.anchoredPosition;
                    Mekanik.Kece("Sap", kurmaDonen, new Vector2(56, 300), pirinc, 22).anchoredPosition = Vector2.zero;
                    foreach (float yy in new[] { 150f, -150f }) Mekanik.Kece("Kanat", kurmaDonen, new Vector2(150, 150), pirinc, 75).anchoredPosition = new Vector2(0, yy);
                    Mekanik.Kece("Gobek", kurmaDonen, new Vector2(80, 80), new Color(0.6f, 0.46f, 0.24f), 40);
                    // tur sayacı: boncuklar + yazı
                    kurmaBoncuk = new RectTransform[Mathf.Max(1, ayar.kurmaEnCok)];
                    for (int i = 0; i < kurmaBoncuk.Length; i++)
                    {
                        kurmaBoncuk[i] = Mekanik.Kece("Boncuk", alan, new Vector2(60, 60), Mekanik.KeceKrem, 30); kurmaBoncuk[i].anchoredPosition = new Vector2(300, 170 - i * 80f);
                    }
                    kurmaSayac = Mekanik.Yazi("Sayac", alan, new Vector2(200, 80), new Vector2(300, -110), 48, Mekanik.KeceKahve, "");
                    kurmaSayac.raycastTarget = false;
                    break;
                }
                case "radyo":
                {
                    kurmaHedef = 200f; radyoAcik = false;
                    Dunya23Ses.Hazirla();
                    var on = Mekanik.Kece("Radyo", alan, new Vector2(620, 520), tahta, 50); on.anchoredPosition = kurmaMerkez + new Vector2(60, 0);
                    Mekanik.Kece("Kumas", on, new Vector2(150, 380), new Color(0.86f, 0.76f, 0.56f), 30, false, false).anchoredPosition = new Vector2(215, 0);
                    // ölçek: düğmenin çevresinde, kapalıdan sona doğru büyüyen noktalar
                    for (int i = 0; i <= 8; i++)
                    {
                        float a = -100f + i * 25f;
                        var n = Mekanik.Kece("Cizgi", alan, Vector2.one * (16f + i * 3f), i == 0 ? new Color(0.35f, 0.25f, 0.18f) : Mekanik.KeceSari, 10f, false, false);
                        n.anchoredPosition = kurmaMerkez + Yon(a) * 205f;
                    }
                    kurmaDonen = Mekanik.Duz("Dugme", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kurmaDonen.anchoredPosition = kurmaMerkez;
                    Mekanik.Kece("Govde", kurmaDonen, new Vector2(300, 300), new Color(0.32f, 0.22f, 0.15f), 150);
                    for (int i = 0; i < 16; i++) Mekanik.Kece("Tirtik", kurmaDonen, new Vector2(34, 34), new Color(0.28f, 0.19f, 0.13f), 17, false, false).anchoredPosition = Yon(i * 22.5f) * 148f;
                    var cizgi = Mekanik.Duz("Isaret", kurmaDonen, new Vector2(18, 110), Mekanik.KeceKrem); cizgi.anchoredPosition = new Vector2(0, 80);
                    break;
                }
                case "limon": LimonKur(pirinc); break;
                default: // kutu
                {
                    kurmaHedef = 540f;
                    var kutu = Mekanik.Kece("Kutu", alan, new Vector2(440, 340), tahta, 36); kutu.anchoredPosition = kurmaMerkez;
                    Mekanik.Kece("Kapak", kutu, new Vector2(460, 60), new Color(0.55f, 0.36f, 0.22f), 20, false, false).anchoredPosition = new Vector2(0, 150);
                    kurmaDonen = Mekanik.Duz("Kol", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kurmaDonen.anchoredPosition = kurmaMerkez;
                    var kol = Mekanik.Kece("Cubuk", kurmaDonen, new Vector2(50, 230), pirinc, 20); kol.anchoredPosition = new Vector2(0, 95);
                    Mekanik.Kece("Tutamak", kurmaDonen, new Vector2(84, 84), new Color(0.50f, 0.32f, 0.20f), 42).anchoredPosition = new Vector2(0, 200);
                    Mekanik.Kece("Gobek", kurmaDonen, new Vector2(96, 96), new Color(0.6f, 0.46f, 0.24f), 48);
                    // yay göstergesi: kuruldukça dolar
                    var hazne = Mekanik.Kece("Yay", alan, new Vector2(110, 440), new Color(0.90f, 0.86f, 0.78f), 40); hazne.anchoredPosition = new Vector2(300, -20);
                    yayDolu = Mekanik.Duz("Dolu", hazne, new Vector2(70, 0), pirinc); yayDolu.anchorMin = yayDolu.anchorMax = new Vector2(0.5f, 0f);
                    yayDolu.pivot = new Vector2(0.5f, 0f); yayDolu.anchoredPosition = new Vector2(0, 20);
                    break;
                }
            }
            // dönüş yönü (saat yönü): düğmenin üstünde yay boyunca sarı noktalar, sonda ok başı
            if (ayar.kurma != "radyo")
            {
                const float R = 260f;
                for (int i = 0; i < 6; i++) Mekanik.Kece("Ok", alan, Vector2.one * (18f + i * 3f), Mekanik.KeceSari, 12f, false, false).anchoredPosition = kurmaMerkez + Yon(-40f + i * 16f) * R;
                var ucu = Mekanik.Duz("OkUcu", alan, new Vector2(4, 4), new Color(0, 0, 0, 0)); float au = -40f + 6 * 16f; ucu.anchoredPosition = kurmaMerkez + Yon(au) * R;
                var teg = new Vector2(Mathf.Cos(au * Mathf.Deg2Rad), -Mathf.Sin(au * Mathf.Deg2Rad));
                ucu.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(teg.y, teg.x) * Mathf.Rad2Deg);
                foreach (float k in new[] { 145f, -145f })
                {
                    var c = Mekanik.Duz("Kanat", ucu, new Vector2(56, 20), Mekanik.KeceSari); c.pivot = new Vector2(0f, 0.5f); c.anchoredPosition = Vector2.zero; c.localEulerAngles = new Vector3(0, 0, k);
                }
            }
            KurmaGuncelle();
        }

        void KurmaGuncelle()
        {
            if (kurmaDonen != null) kurmaDonen.localEulerAngles = new Vector3(0, 0, -(ayar.kurma == "radyo" ? -100f + kurmaAci : kurmaAci));
            if (yayDolu != null) yayDolu.sizeDelta = new Vector2(70, kurmaAci / kurmaHedef * 400f);
            if (kurmaBoncuk != null)
                for (int i = 0; i < kurmaBoncuk.Length; i++)
                {
                    var k = kurmaBoncuk[i].GetComponent<Kece>(); if (k != null) k.RenkAyarla(i < kurmaTur ? Mekanik.KeceYesil : Mekanik.KeceKrem);
                }
            if (kurmaSayac != null) kurmaSayac.text = Dil.F("popup.kurmaTur", "{0} TUR", kurmaTur);
            if (limonSu != null) limonSu.sizeDelta = new Vector2(limonSu.sizeDelta.x, 8f + Mathf.Min(kurmaAci / 360f, LimonEnCok) * 18f);
        }

        void KurmaCevir(Vector2 y)
        {
            var d = y - kurmaMerkez; if (d.magnitude < 50f) { kurmaOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; // saat yönü artı
            if (float.IsNaN(kurmaOnceki)) { kurmaOnceki = a; return; }
            float fark = Mathf.DeltaAngle(kurmaOnceki, a); kurmaOnceki = a;
            if (fark <= 0f)
            {
                // cırcır: geri çevirmek kurmayı bozmaz, yalnız çark tıkırdar
                if (fark < -12f) Ses.Cal(Ses.Tur.Tik, 0.15f, 1.6f);
                return;
            }
            float p = kurmaAci / kurmaHedef;
            // direnç: yay gerildikçe sertleşir (radyoda ilk çentik sert, sonra yumuşak)
            float direnc = ayar.kurma == "radyo" ? (kurmaAci < 25f ? 0.3f : 0.75f) : ayar.kurma == "araba" ? Mathf.Lerp(0.9f, 0.6f, p) : Mathf.Lerp(0.8f, 0.42f, p);
            float eski = kurmaAci;
            kurmaAci = Mathf.Min(kurmaHedef, kurmaAci + fark * direnc);
            if (ayar.kurma == "araba" || ayar.kurma == "limon")
            {
                int tur = Mathf.FloorToInt(kurmaAci / 360f + 0.001f);
                if (tur > kurmaTur)
                {
                    kurmaTur = tur;
                    Ses.Cal(Ses.Tur.Tik, 0.9f, 0.7f); Titresim.Cal(Titresim.Tur.Orta, 0.7f);
                    if (kurmaBoncuk != null && tur - 1 < kurmaBoncuk.Length) Tween.PunchScale(kurmaBoncuk[tur - 1], Vector3.one * 0.25f, 0.25f, 6, useUnscaledTime: true);
                    if (kurmaSayac != null) Tween.PunchScale(kurmaSayac.rectTransform, Vector3.one * 0.2f, 0.25f, 6, useUnscaledTime: true);
                }
            }
            KurmaGuncelle();
            float adim = ayar.kurma == "radyo" ? 25f : 30f;
            if (Mathf.FloorToInt(kurmaAci / adim) != Mathf.FloorToInt(eski / adim))
            {
                p = kurmaAci / kurmaHedef;
                if (ayar.kurma == "radyo")
                {
                    if (!radyoAcik) { radyoAcik = true; Ses.Cal(Ses.Tur.IsikAnahtari, 0.8f, 1.2f); Titresim.Cal(Titresim.Tur.Orta, 0.6f); }
                    else { Ses.Cal(Ses.Tur.Tik, 0.4f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
                    Dunya23Ses.Cal("radyo_parazit", Ses.Tur.Sur, 0.12f + p * 0.2f, 0.9f + p * 0.3f);
                }
                else
                {
                    Ses.Cal(Ses.Tur.Kurma, 0.5f + p * 0.3f, 0.9f + p * 0.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.35f + p * 0.4f);
                    if (p > 0.75f) Tween.ShakeLocalPosition(kurmaDonen, new Vector3(3f, 3f, 0f), 0.08f, 20, useUnscaledTime: true); // yay sertleşti
                }
            }
            if (kurmaAci >= kurmaHedef - 0.5f) KurmaBitti();
        }

        void KurmaBirakti()
        {
            kurmaOnceki = float.NaN;
            if (kapaniyor) return;
            // araba: en az bir tur kurulduysa kısa bekler; yeniden dokunulmazsa o kadar turla biter
            if ((ayar.kurma == "araba" || ayar.kurma == "limon") && kurmaTur > 0) kurmaBekle = Time.unscaledTime + 0.9f;
        }

        void KurmaKare()
        {
            if (kurmaBekle > 0f && !basili && !kapaniyor && Time.unscaledTime >= kurmaBekle) { kurmaBekle = -1f; KurmaBitti(); }
        }

        void KurmaBitti()
        {
            if (kapaniyor) return;
            basili = false; kurmaBekle = -1f;
            if (ayar.kurma == "limon") { LimonBitti(); return; }
            if (ayar.kurma == "araba") { ayar.ek = kurmaTur.ToString(); }
            else { kurmaAci = kurmaHedef; KurmaGuncelle(); }
            Tween.PunchScale(kurmaDonen, Vector3.one * 0.12f, 0.25f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 1f, 0.6f); Titresim.Cal(Titresim.Tur.Orta);
            string yazi = ayar.kurma switch
            {
                "araba" => Dil.F("popup.kurmaTurDamga", "{0} TUR!", kurmaTur),
                "radyo" => Dil.T("popup.vanaAcildi", "AÇILDI!"),
                _ => Dil.T("popup.kuruldu", "KURULDU!"),
            };
            DamgaBas(yazi, new Vector2(150, -250));
            Basardi();
        }

        // ------------------------------------------------------------------ ayna (küçük pencere; dünya görünür)
        RectTransform aynaR; RectTransform[] aynaCentik; float aynaU, aynaBasX, aynaBasU; int aynaSon; Tween aynaYay; bool aynaUyari; string aynaBaslik; Color aynaBaslikRenk;
        static readonly float[] AynaAcilar = { -45f, -15f, 15f, 45f };
        static float AynaAcisi(float u) { int i = Mathf.Clamp(Mathf.FloorToInt(u), 0, 2); return Mathf.Lerp(AynaAcilar[i], AynaAcilar[i + 1], u - i); }

        void AynaKur()
        {
            aynaU = Mathf.Clamp(ayar.aynaBas, 0, 3); aynaSon = Mathf.RoundToInt(aynaU);
            var mil = new Vector2(0, -95);
            // çentikler: aynanın üstünde yay boyunca (doğru açı işaretsiz)
            aynaCentik = new RectTransform[4];
            for (int i = 0; i < 4; i++)
            {
                aynaCentik[i] = Mekanik.Kece("Centik", alan, new Vector2(34, 34), Mekanik.KeceKahve, 17, false, false);
                aynaCentik[i].anchoredPosition = mil + Yon(AynaAcilar[i]) * 225f;
            }
            // sürükleme yönü: iki yana sarı oklar
            foreach (float s in new[] { -1f, 1f })
            {
                var ucu = Mekanik.Duz("OkUcu", alan, new Vector2(4, 4), new Color(0, 0, 0, 0)); ucu.anchoredPosition = new Vector2(s * 300f, -95);
                ucu.localEulerAngles = new Vector3(0, 0, s > 0 ? 0f : 180f);
                foreach (float k in new[] { 145f, -145f })
                {
                    var c = Mekanik.Duz("Kanat", ucu, new Vector2(56, 20), Mekanik.KeceSari); c.pivot = new Vector2(0f, 0.5f); c.anchoredPosition = Vector2.zero; c.localEulerAngles = new Vector3(0, 0, k);
                }
            }
            aynaR = Mekanik.Duz("Ayna", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); aynaR.anchoredPosition = mil;
            Mekanik.Kece("Sap", aynaR, new Vector2(40, 90), new Color(0.55f, 0.36f, 0.22f), 18).anchoredPosition = new Vector2(0, 15);
            Mekanik.Kece("Cerceve", aynaR, new Vector2(124, 150), new Color(0.62f, 0.42f, 0.26f), 62).anchoredPosition = new Vector2(0, 120);
            Mekanik.Kece("Cam", aynaR, new Vector2(92, 116), new Color(0.80f, 0.90f, 0.96f), 46, false, false).anchoredPosition = new Vector2(0, 120);
            Mekanik.Kece("Parilti", aynaR, new Vector2(20, 48), Color.white, 10, false, false).anchoredPosition = new Vector2(-22, 138);
            AynaGuncelle();
        }

        void AynaGuncelle()
        {
            if (aynaR != null) aynaR.localEulerAngles = new Vector3(0, 0, -AynaAcisi(aynaU));
            ayar.aynaOnizle?.Invoke(aynaU);
        }

        void AynaSurukle(Vector2 y)
        {
            // direnç: parmağın yarısı kadar; çentiğe yakınken tutunur (mıknatıslı his)
            float ham = Mathf.Clamp(aynaBasU + (y.x - aynaBasX) / 190f, 0f, 3f);
            float r = Mathf.Round(ham);
            aynaU = r + (ham - r) * (Mathf.Abs(ham - r) < 0.18f ? 0.35f : 1f);
            int yeni = Mathf.RoundToInt(aynaU);
            if (yeni != aynaSon)
            {
                aynaSon = yeni;
                Ses.Cal(Ses.Tur.Tik, 0.6f, 1.2f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                if (aynaCentik != null) Tween.PunchScale(aynaCentik[yeni], Vector3.one * 0.3f, 0.2f, 6, useUnscaledTime: true);
            }
            AynaGuncelle();
            AynaUyar();
        }

        /// Tuzak çentiğine yakınken başlık kırmızı uyarır, uzaklaşınca eski yazısına döner.
        void AynaUyar()
        {
            if (baslikYazi == null || ayar.aynaTuzak < 0) return;
            bool yakin = Mathf.Abs(aynaU - ayar.aynaTuzak) < 0.4f;
            if (yakin == aynaUyari) return;
            if (!aynaUyari) { aynaBaslik = baslikYazi.text; aynaBaslikRenk = baslikYazi.color; }
            aynaUyari = yakin;
            baslikYazi.text = yakin ? Dil.T("popup.aynaTuzak", "Dikkat: ışık çocuğun gözüne gidiyor! Burada bırakma.") : aynaBaslik;
            baslikYazi.color = yakin ? new Color(0.78f, 0.2f, 0.16f) : aynaBaslikRenk;
            if (yakin) Tween.PunchScale(baslikYazi.transform, Vector3.one * 0.08f, 0.25f, 6, useUnscaledTime: true);
        }

        void AynaBirakti()
        {
            if (kapaniyor) return;
            int hedef = Mathf.Clamp(Mathf.RoundToInt(aynaU), 0, 3);
            if (ayar.aynaKabul != null && !ayar.aynaKabul(hedef))
            {
                // işaretsiz açı (2027-01-01): pencere açık kalır, ayna çentiğe oturur ve hafifçe sallanır; başlık yön gösterir
                basili = false;
                aynaYay = Tween.Custom(this, aynaU, hedef, 0.15f, (s, v) => { s.aynaU = v; s.AynaGuncelle(); }, Ease.OutBack, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Ret, 0.5f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                if (aynaR != null) Tween.PunchLocalRotation(aynaR, new Vector3(0, 0, 8f), 0.3f, 8, useUnscaledTime: true);
                if (baslikYazi != null) baslikYazi.text = Dil.T("popup.aynaDegil", "Işık halkaya düşmedi: biraz daha çevir!");
                return;
            }
            kapaniyor = true; basili = false;
            ayar.ek = hedef.ToString();
            aynaYay = Tween.Custom(this, aynaU, hedef, 0.15f, (s, v) => { s.aynaU = v; s.AynaGuncelle(); }, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.9f, 0.9f); Titresim.Cal(Titresim.Tur.Orta, 0.6f);
            if (aynaCentik != null) { var k = aynaCentik[hedef].GetComponent<Kece>(); if (k != null) k.RenkAyarla(Mekanik.KeceSari); }
            DamgaBas(Dil.T("popup.aynaTamam", "TAMAM!"), new Vector2(250, 40));
            // ayna dünyada yeni açısında: değerlendirmeyi IsikYansima yapar (doğru/tuzak); pencere kısa sürede kapanır
            Tween.Delay(this, 0.45f, p => p.Kapat(1), useUnscaledTime: true);
        }

        // ------------------------------------------------------------------ mutfak zamanlayıcısı (Kadran kalıbı)
        bool zamanKip; float zamanOnceki = float.NaN; Tween zamanYay;
        const float ZamanEnAz = 60f; // 10 dakika (6 derece = 1 dakika)

        void ZamanlayiciKur()
        {
            zamanKip = true;
            var domates = Mekanik.Kece("Domates", alan, new Vector2(560, 540), Mekanik.KeceKirmizi, 270); domates.anchoredPosition = new Vector2(0, -40);
            foreach (float a in new[] { -40f, 0f, 40f })
            {
                var y = Mekanik.Kece("Yaprak", alan, new Vector2(70, 120), Mekanik.KeceYesil, 35, false, false);
                y.anchoredPosition = new Vector2(0, -40) + Yon(a) * 280f; y.localEulerAngles = new Vector3(0, 0, -a);
            }
            var tabla = Mekanik.Kece("Tabla", alan, new Vector2(440, 440), Mekanik.KeceKrem, 220); tabla.anchoredPosition = new Vector2(0, -40);
            kadranMerkez = tabla.anchoredPosition;
            for (int dk = 0; dk < 60; dk += 5)
            {
                var yon = Yon(dk * 6f);
                if (dk % 10 == 0) Mekanik.Yazi("Rakam", tabla, new Vector2(80, 60), yon * 165f, 38, Mekanik.KeceKahve, dk.ToString()).raycastTarget = false;
                else { var c = Mekanik.Duz("Cizgi", tabla, new Vector2(6, 20), Mekanik.KeceKahve); c.anchoredPosition = yon * 170f; c.localEulerAngles = new Vector3(0, 0, -dk * 6f); }
            }
            // en az kurma bölgesi: 10. dakikaya kadar soluk, sonrası yeşil noktalar
            for (int dk = 12; dk <= 58; dk += 4) Mekanik.Kece("Bolge", tabla, new Vector2(16, 16), Mekanik.KeceYesil, 8, false, false).anchoredPosition = Yon(dk * 6f) * 205f;
            ibre = Mekanik.Duz("Ibre", tabla, new Vector2(24, 150), Mekanik.KeceKahve); ibre.pivot = new Vector2(0.5f, 0.05f); ibre.anchoredPosition = Vector2.zero;
            Mekanik.Kece("Gobek", tabla, new Vector2(110, 110), new Color(0.72f, 0.24f, 0.20f), 55);
            ilerleme = 0f; zamanOnceki = float.NaN; ibre.localEulerAngles = Vector3.zero;
        }

        void ZamanCevir(Vector2 y)
        {
            if (kapaniyor) return;
            var d = y - kadranMerkez; if (d.magnitude < 45f) { zamanOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            if (float.IsNaN(zamanOnceki)) { zamanOnceki = a; zamanYay.Stop(); return; }
            float fark = Mathf.DeltaAngle(zamanOnceki, a); zamanOnceki = a;
            float eski = ilerleme;
            ilerleme = Mathf.Clamp(ilerleme + fark * 0.7f, 0f, 354f); // direnç: kadran yaylı
            ibre.localEulerAngles = new Vector3(0, 0, -ilerleme);
            if (Mathf.FloorToInt(ilerleme / 6f) != Mathf.FloorToInt(eski / 6f)) { Ses.Cal(Ses.Tur.Kurma, 0.35f, 1.1f + ilerleme / 360f * 0.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
            if (eski < ZamanEnAz && ilerleme >= ZamanEnAz) { Ses.Cal(Ses.Tur.Tik, 0.8f, 0.9f); Titresim.Cal(Titresim.Tur.Orta, 0.5f); }
        }

        void ZamanBirakti()
        {
            zamanOnceki = float.NaN;
            if (kapaniyor) return;
            if (ilerleme >= ZamanEnAz)
            {
                basili = false;
                Tween.PunchScale(ibre, Vector3.one * 0.15f, 0.25f, 6, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Tik, 1f, 0.7f); Titresim.Cal(Titresim.Tur.Orta);
                DamgaBas(Dil.T("popup.kuruldu", "KURULDU!"), new Vector2(170, -280));
                Basardi();
                return;
            }
            if (ilerleme <= 0f) return;
            // kısa kurulan kadran geri döner (en az 10 dakika)
            zamanYay = Tween.Custom(this, ilerleme, 0f, 0.35f, (s, v) => { s.ilerleme = v; s.ibre.localEulerAngles = new Vector3(0, 0, -v); }, Ease.OutQuad, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.4f, 1.5f);
        }
    }
}
