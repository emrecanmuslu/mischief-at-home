using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Pencere çeşitleri, 3. kısım (çeşitlendirme 81–100, 2026-12-28):
    ///   Oklava  Hamur toplama (S95, yeni mini oyun): un serpili tahtada dağılmış hamur parçaları; hamur topu parmakla parçaların
    ///           üstünden yuvarlanır, değdiği parça yapışır, top büyür. Hızlı gidersen son yapışan parça kopup savrulur.
    ///           Hepsi toplanınca oklava topun üstünden geçer, hamur yufka olur.
    ///   Sifre   Şifreli kilit kadranı (S92 oyuncak sandığı): 0–9 kadran; sırayla sağa, sola, sağa çevrilir, dönüş yönü değişince
    ///           (ya da parmak kalkınca) üstteki rakam girilir. Yanlış rakam: tık-ret, baştan. Bulunan künye pencerede şifreyi gösterir.
    ///   Sulama  H3 Sulama kabı (S94): kabı sağa sürükleyerek eğ, emzikten kovaya su dök; kap sınırlı, boşalınca musluğa dokun, dolsun.
    ///           Çok eğersen su saçılır (boşa gider). Kova yeşil çizgideyken kabı doğrult: başarı. Taşarsa başarısız.
    /// </summary>
    public partial class KecePopUp
    {
        string Cesit3Baslik()
        {
            switch (mod)
            {
                case PopUpModu.Oklava: return Dil.T("popup.oklava", "Hamur topunu parçaların üstünden yavaşça yuvarla!");
                case PopUpModu.Sifre: return Dil.T("popup.sifre", "Kadranı sırayla çevir: sağa, sola, sağa!");
                case PopUpModu.Sulama: return Dil.T("popup.sulama", "Kabı eğerek kovayı yeşil çizgiye kadar doldur!");
            }
            return Cesit4Baslik();
        }

        bool Cesit3Kur()
        {
            switch (mod)
            {
                case PopUpModu.Oklava: OklavaKur(); return true;
                case PopUpModu.Sifre: SifreKur(); return true;
                case PopUpModu.Sulama: SulamaKur(); return true;
            }
            return Cesit4Kur();
        }

        bool Cesit3Basti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Oklava: hmTut = (y - hmTop.anchoredPosition).magnitude < hmR + 60f; hmSon = y; hmHizli = 0f; return true;
                case PopUpModu.Sifre: sfOnceki = float.NaN; return true;
                case PopUpModu.Sulama: SulamaBasti(y); return true;
            }
            return Cesit4Basti(y);
        }

        bool Cesit3Kare(Vector2 y, bool bas, float dt)
        {
            switch (mod)
            {
                case PopUpModu.Oklava: OklavaKare(y, bas, dt); return true;
                case PopUpModu.Sifre: if (bas) SifreCevir(y); return true;
                case PopUpModu.Sulama: SulamaKare(y, bas, dt); return true;
            }
            return Cesit4Kare(y, bas, dt);
        }

        bool Cesit3Birakti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Oklava: hmTut = false; return true;
                case PopUpModu.Sifre: SifreBirakti(); return true;
                case PopUpModu.Sulama: SulamaBirakti(); return true;
            }
            return Cesit4Birakti(y);
        }

        // ------------------------------------------------------------------ Oklava (hamur toplama)
        static readonly Color HamurRenk = new(0.97f, 0.89f, 0.70f);
        RectTransform hmTop; readonly List<RectTransform> hmParca = new(), hmYapisan = new(); Vector2 hmSon; float hmR, hmHizli, hmSonUyari; bool hmTut;
        const float HmR0 = 56f;

        void OklavaKur()
        {
            var tahta = Mekanik.Kece("Tahta", alan, new Vector2(720, 560), new Color(0.80f, 0.60f, 0.40f), 40); tahta.anchoredPosition = new Vector2(0, -30);
            var r = new System.Random(ayar.tohum * 17 + 3);
            for (int i = 0; i < 14; i++) // un serpintisi
                Nokta("Un", alan, new Vector2(-320 + r.Next(640), -290 + r.Next(520)), 10 + r.Next(22), new Color(0.98f, 0.96f, 0.92f, 0.55f));
            hmParca.Clear(); hmYapisan.Clear();
            var yerler = new List<Vector2>();
            int deneme = 0;
            while (yerler.Count < 7 && deneme++ < 200)
            {
                var p = new Vector2(-300 + r.Next(600), -270 + r.Next(480));
                if (p.magnitude < 150f) continue; // ortada top durur
                bool yakin = false; foreach (var q in yerler) if ((q - p).magnitude < 110f) { yakin = true; break; }
                if (!yakin) yerler.Add(p);
            }
            foreach (var p in yerler)
            {
                var h = Mekanik.Kece("Parca", alan, new Vector2(46 + r.Next(18), 38 + r.Next(14)), HamurRenk, 20); h.anchoredPosition = p;
                h.localEulerAngles = new Vector3(0, 0, r.Next(180)); hmParca.Add(h);
            }
            hmR = HmR0;
            hmTop = Mekanik.Kece("Top", alan, Vector2.one * hmR * 2f, HamurRenk, hmR); hmTop.anchoredPosition = new Vector2(0, -30);
            hmTut = false;
        }

        void OklavaKare(Vector2 y, bool bas, float dt)
        {
            if (!bas || !hmTut || dt <= 0f) return;
            var hedef = new Vector2(Mathf.Clamp(y.x, -330f + hmR, 330f - hmR), Mathf.Clamp(y.y, -300f + hmR, 230f - hmR));
            var eski = hmTop.anchoredPosition;
            var yeni = Vector2.MoveTowards(eski, hedef, 2600f * dt);
            float hiz = (yeni - eski).magnitude / dt;
            hmTop.anchoredPosition = yeni;
            // yuvarlanma: top gittiği yöne döner
            hmTop.localEulerAngles = new Vector3(0, 0, hmTop.localEulerAngles.z - (yeni.x - eski.x) / hmR * Mathf.Rad2Deg);
            float t = Time.unscaledTime;
            if (hiz > 1500f) hmHizli += dt; else hmHizli = Mathf.Max(0f, hmHizli - dt);
            if (hmHizli > 0.1f && hmYapisan.Count > 0 && t - hmSonUyari > 0.6f)
            {
                // hızlı yuvarlanınca son yapışan parça kopar, tahtanın bir yerine savrulur
                hmSonUyari = t; hmHizli = 0f;
                var p = hmYapisan[hmYapisan.Count - 1]; hmYapisan.RemoveAt(hmYapisan.Count - 1);
                p.gameObject.SetActive(true); p.anchoredPosition = yeni;
                var yon = (yeni - eski).sqrMagnitude > 0.01f ? (yeni - eski).normalized : Vector2.right;
                var var = new Vector2(Mathf.Clamp(yeni.x + yon.x * 220f, -300f, 300f), Mathf.Clamp(yeni.y + yon.y * 220f, -270f, 200f));
                Tween.UIAnchoredPosition(p, var, 0.35f, Ease.OutQuad, useUnscaledTime: true);
                hmParca.Add(p); HamurBoyu();
                Uyar(Dil.T("popup.oklavaHizli", "Çok hızlı! Hamur dağıldı."), 1.1f);
                Ses.Cal(Ses.Tur.IslakPat, 0.6f, 0.8f); Titresim.Cal(Titresim.Tur.Uyari);
                return;
            }
            for (int i = hmParca.Count - 1; i >= 0; i--)
            {
                var p = hmParca[i];
                if ((p.anchoredPosition - yeni).magnitude > hmR + 18f) continue;
                hmParca.RemoveAt(i); hmYapisan.Add(p);
                Tween.StopAll(p);
                p.gameObject.SetActive(false);
                HamurBoyu();
                Tween.PunchScale(hmTop, Vector3.one * 0.12f, 0.2f, 6, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.IslakPat, 0.5f, 1.2f + hmYapisan.Count * 0.04f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            }
            if (hmParca.Count == 0) OklavaBitir();
        }

        void HamurBoyu()
        {
            hmR = HmR0 + 9f * hmYapisan.Count;
            hmTop.sizeDelta = Vector2.one * hmR * 2f;
        }

        void OklavaBitir()
        {
            if (kapaniyor) return;
            kapaniyor = true; basili = false; hmTut = false;
            // oklava yukarıdan topun üstünden geçer, top yufka olur
            var ok = Mekanik.Duz("Oklava", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); ok.anchoredPosition = hmTop.anchoredPosition + new Vector2(0, 260f);
            Mekanik.Kece("Govde", ok, new Vector2(420, 60), new Color(0.86f, 0.68f, 0.46f), 28).anchoredPosition = Vector2.zero;
            foreach (float x in new[] { -250f, 250f }) Mekanik.Kece("Sap", ok, new Vector2(90, 34), new Color(0.62f, 0.42f, 0.26f), 16).anchoredPosition = new Vector2(x, 0);
            var top = hmTop; var hedef = hmTop.anchoredPosition + new Vector2(0, -60f);
            Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.UIAnchoredPosition(ok, hedef, 0.45f, Ease.InOutSine, useUnscaledTime: true))
                .Group(Tween.Scale(top, new Vector3(1.5f, 0.62f, 1f), 0.45f, Ease.OutQuad, useUnscaledTime: true));
            Ses.Cal(Ses.Tur.Kurma, 0.5f, 0.6f);
            Tween.Delay(this, 0.5f, p =>
            {
                Ses.Cal(Ses.Tur.Yildiz, 0.9f); Titresim.Cal(Titresim.Tur.Orta);
                p.DamgaBas(Dil.T("popup.oklavaTamam", "TOPLANDI!"), new Vector2(150, 200));
                Tween.Delay(p, 0.6f, q => q.Kapat(1), useUnscaledTime: true);
            }, useUnscaledTime: true);
        }

        // ------------------------------------------------------------------ Şifreli kilit kadranı
        RectTransform sfKadran; RectTransform[] sfPim; RectTransform sfOkSag, sfOkSol; float sfAci, sfOnceki = float.NaN, sfHareket; int sfAdim, sfYon;
        Vector2 sfMerkez;

        void SifreKur()
        {
            sfMerkez = new Vector2(-90, -40);
            var govde = Mekanik.Kece("Govde", alan, new Vector2(470, 470), new Color(0.36f, 0.37f, 0.40f), 235); govde.anchoredPosition = sfMerkez;
            sfKadran = Mekanik.Duz("Kadran", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); sfKadran.anchoredPosition = sfMerkez;
            Mekanik.Kece("Tabla", sfKadran, new Vector2(400, 400), new Color(0.20f, 0.21f, 0.23f), 200);
            for (int i = 0; i < 10; i++)
            {
                var yon = Yon(i * 36f);
                Mekanik.Yazi("Rakam", sfKadran, new Vector2(70, 60), yon * 150f, 46, new Color(0.96f, 0.94f, 0.88f), i.ToString()).rectTransform.localEulerAngles = new Vector3(0, 0, -i * 36f);
                var c = Mekanik.Duz("Cizgi", sfKadran, new Vector2(6, 22), new Color(0.96f, 0.94f, 0.88f, 0.7f)); c.anchoredPosition = yon * 188f; c.localEulerAngles = new Vector3(0, 0, -i * 36f);
            }
            Mekanik.Kece("Gobek", sfKadran, new Vector2(120, 120), new Color(0.50f, 0.52f, 0.56f), 60);
            // üstte kırmızı işaret (okunan rakam)
            var isaret = Mekanik.Kece("Isaret", alan, new Vector2(34, 46), Mekanik.KeceKirmizi, 10); isaret.anchoredPosition = sfMerkez + new Vector2(0, 252);
            // sağda: üç pim (girilen rakamlar), altında künye (bulunduysa rakamlarıyla)
            sfPim = new RectTransform[3];
            for (int i = 0; i < 3; i++) { sfPim[i] = Mekanik.Kece("Pim", alan, new Vector2(62, 62), Mekanik.KeceKrem, 31); sfPim[i].anchoredPosition = new Vector2(250, 190 - i * 84f); }
            var kun = Mekanik.Duz("KunyeYeri", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kun.anchoredPosition = new Vector2(240, -170);
            KunyeYazisi(kun, ayar.kodBilinen && !string.IsNullOrEmpty(ayar.kod) ? ayar.kod : "???", false);
            // dönüş yönü okları (sırada hangisi gerekiyorsa o yanar)
            sfOkSag = YonOku(sfMerkez + new Vector2(150, 250), true); sfOkSol = YonOku(sfMerkez + new Vector2(-150, 250), false);
            sfAci = 0f; sfAdim = 0; sfYon = 0; sfHareket = 0f;
            SifreGuncelle();
        }

        RectTransform YonOku(Vector2 yer, bool sag)
        {
            var o = Mekanik.Duz("Ok", alan, new Vector2(4, 4), new Color(0, 0, 0, 0)); o.anchoredPosition = yer;
            o.localEulerAngles = new Vector3(0, 0, sag ? -20f : 200f);
            Mekanik.Duz("Govde", o, new Vector2(70, 18), Mekanik.KeceSari).anchoredPosition = new Vector2(-20, 0);
            foreach (float k in new[] { 145f, -145f })
            {
                var c = Mekanik.Duz("Kanat", o, new Vector2(46, 18), Mekanik.KeceSari); c.pivot = new Vector2(0f, 0.5f); c.anchoredPosition = new Vector2(14, 0); c.localEulerAngles = new Vector3(0, 0, k);
            }
            return o;
        }

        /// Gereken dönüş yönü: 1. ve 3. rakam sağa (saat yönü), 2. rakam sola.
        int SifreGereken => sfAdim == 1 ? -1 : 1;
        int SifreRakam => ((Mathf.RoundToInt(-sfAci / 36f) % 10) + 10) % 10;

        void SifreGuncelle()
        {
            sfKadran.localEulerAngles = new Vector3(0, 0, -sfAci);
            for (int i = 0; i < 3; i++) { var k = sfPim[i].GetComponent<Kece>(); if (k != null) k.RenkAyarla(i < sfAdim ? Mekanik.KeceYesil : Mekanik.KeceKrem); }
            sfOkSag.gameObject.SetActive(SifreGereken > 0); sfOkSol.gameObject.SetActive(SifreGereken < 0);
        }

        void SifreCevir(Vector2 y)
        {
            if (kapaniyor) return;
            var d = y - sfMerkez; if (d.magnitude < 50f || d.magnitude > 330f) { sfOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; // saat yönü artı
            if (float.IsNaN(sfOnceki)) { sfOnceki = a; return; }
            float fark = Mathf.DeltaAngle(sfOnceki, a); sfOnceki = a;
            if (Mathf.Abs(fark) < 0.01f) return;
            int yon = fark > 0f ? 1 : -1;
            if (sfYon != 0 && yon != sfYon && sfHareket > 20f) { SifreGir(); if (kapaniyor) return; sfHareket = 0f; }
            if (yon != sfYon) sfHareket = 0f;
            sfYon = yon; sfHareket += Mathf.Abs(fark);
            int eski = SifreRakam;
            sfAci += fark;
            SifreGuncelle();
            if (SifreRakam != eski) { Ses.Cal(Ses.Tur.Tik, 0.35f, 1.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.25f); }
        }

        void SifreBirakti()
        {
            sfOnceki = float.NaN;
            if (kapaniyor || sfYon == 0 || sfHareket < 20f) return;
            SifreGir(); sfHareket = 0f; sfYon = 0;
        }

        /// Dönüş yönü değişti ya da parmak kalktı: o yöne çevrilen kadranın üstteki rakamı sıradaki adıma girilir.
        void SifreGir()
        {
            string kod = string.IsNullOrEmpty(ayar.kod) ? "000" : ayar.kod;
            bool dogruYon = sfYon == SifreGereken;
            bool dogru = dogruYon && sfAdim < kod.Length && kod[sfAdim] - '0' == SifreRakam;
            if (!dogru)
            {
                if (sfAdim == 0 && !dogruYon) return; // başlamadan yanlış yöne çevirmek sayılmaz
                sfAdim = 0; SifreGuncelle();
                Ses.Cal(Ses.Tur.Tik, 0.7f, 0.7f); Ses.Cal(Ses.Tur.Ret, 0.5f); Titresim.Cal(Titresim.Tur.Uyari);
                Tween.ShakeLocalPosition(sfKadran, new Vector3(8f, 0f, 0f), 0.3f, 12, useUnscaledTime: true);
                Uyar(Dil.T("popup.sifreYanlis", "Yanlış! Baştan: önce sağa."), 1.4f);
                ayar.gurultu?.Invoke(0.05f);
                return;
            }
            Ses.Cal(Ses.Tur.Tik, 0.9f, 0.85f); Titresim.Cal(Titresim.Tur.Orta, 0.5f);
            Tween.PunchScale(sfPim[sfAdim], Vector3.one * 0.3f, 0.25f, 6, useUnscaledTime: true);
            sfAdim++; SifreGuncelle();
            if (sfAdim >= kod.Length)
            {
                basili = false;
                Ses.Cal(Ses.Tur.Kapak, 0.9f, 1.2f);
                DamgaBas(Dil.T("popup.vanaAcildi", "AÇILDI!"), new Vector2(150, -250));
                Basardi();
            }
        }

        // ------------------------------------------------------------------ H3 Sulama kabı
        RectTransform slKap, slKapSu, slKova, slKovaSu, slAkis, slMusluk; float slEgim, slKapDolu = 1f, slKovaDolu, slSonSes, slSonSacma, slBasX; bool slDoluyor;
        const float SlKovaBoy = 290f, SlKapasite = 0.45f;
        static readonly Vector2 SlKapYer = new(-170f, 130f), SlKovaYer = new(20f, -140f), SlMuslukYer = new(260f, 230f), SlDoldurYer = new(270f, -250f);
        /// Kovadaki suyun yüzeyi (pencere koordinatı).
        Vector2 SlYuzey => SlKovaYer + new Vector2(0f, 5f - (SlKovaBoy + 10f) * 0.5f + 6f + Mathf.Min(slKovaDolu, 1f) * SlKovaBoy);

        void SulamaKur()
        {
            // kova (önden kesit): yeşil bant
            slKova = Mekanik.Kece("Kova", alan, new Vector2(260, SlKovaBoy + 40f), new Color(0.36f, 0.62f, 0.72f), 26); slKova.anchoredPosition = SlKovaYer;
            var ic = Mekanik.Kece("Ic", slKova, new Vector2(220, SlKovaBoy + 10f), new Color(0.88f, 0.92f, 0.94f), 18, false, false); ic.anchoredPosition = new Vector2(0, 5);
            slKovaSu = Mekanik.Duz("Su", ic, new Vector2(200, 0), new Color(0.36f, 0.62f, 0.85f, 0.92f));
            slKovaSu.anchorMin = slKovaSu.anchorMax = new Vector2(0.5f, 0f); slKovaSu.pivot = new Vector2(0.5f, 0f); slKovaSu.anchoredPosition = new Vector2(0, 6);
            var b = ayar.bant;
            var hedef = Mekanik.Duz("Hedef", ic, new Vector2(220, (b.y - b.x) * SlKovaBoy), new Color(0.45f, 0.75f, 0.42f, 0.28f));
            hedef.anchorMin = hedef.anchorMax = new Vector2(0.5f, 0f); hedef.pivot = new Vector2(0.5f, 0f); hedef.anchoredPosition = new Vector2(0, 6 + b.x * SlKovaBoy);
            foreach (float s in new[] { b.x, b.y })
            {
                var c = Mekanik.Duz("Cizgi", ic, new Vector2(230, 7), Mekanik.KeceYesil); c.anchorMin = c.anchorMax = new Vector2(0.5f, 0f); c.anchoredPosition = new Vector2(0, 6 + s * SlKovaBoy);
            }
            // musluk (sağ üst): dokununca kap oraya gidip dolar
            slMusluk = Mekanik.Duz("Musluk", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); slMusluk.anchoredPosition = SlMuslukYer;
            Mekanik.Kece("Boru", slMusluk, new Vector2(150, 40), new Color(0.72f, 0.72f, 0.74f), 18).anchoredPosition = new Vector2(30, 40);
            Mekanik.Kece("Agiz", slMusluk, new Vector2(40, 60), new Color(0.66f, 0.66f, 0.68f), 14).anchoredPosition = new Vector2(-30, 10);
            Mekanik.Kece("Kol", slMusluk, new Vector2(80, 30), Mekanik.KeceKirmizi, 12).anchoredPosition = new Vector2(40, 74);
            var dy = Mekanik.Kece("Doldur", alan, new Vector2(170, 70), Mekanik.KeceKahve, 32); dy.anchoredPosition = SlDoldurYer;
            Mekanik.Yazi("Yazi", dy, new Vector2(150, 54), Vector2.zero, 32, Color.white, Dil.T("popup.sulamaDoldur", "DOLDUR"));
            // sulama kabı: gövde, emzik (sağa), sap; içindeki su göstergesi
            slKap = Mekanik.Duz("Kap", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); slKap.anchoredPosition = SlKapYer;
            var gv = Mekanik.Kece("Govde", slKap, new Vector2(190, 160), new Color(0.40f, 0.62f, 0.44f), 34); gv.anchoredPosition = Vector2.zero;
            var em = Cubuk("Emzik", slKap, new Vector2(80, -30), new Vector2(190, 50), 26f, new Color(0.40f, 0.62f, 0.44f));
            Mekanik.Kece("Suzgec", slKap, new Vector2(44, 44), new Color(0.34f, 0.54f, 0.38f), 22, false).anchoredPosition = new Vector2(196, 56);
            Mekanik.Kece("Sap", slKap, new Vector2(150, 40), new Color(0.34f, 0.54f, 0.38f), 20).anchoredPosition = new Vector2(-10, 100);
            var gos = Mekanik.Kece("Gosterge", slKap, new Vector2(40, 120), new Color(0.88f, 0.92f, 0.94f), 14, false, false); gos.anchoredPosition = new Vector2(-50, -4);
            slKapSu = Mekanik.Duz("Su", gos, new Vector2(26, 0), new Color(0.36f, 0.62f, 0.85f)); slKapSu.anchorMin = slKapSu.anchorMax = new Vector2(0.5f, 0f);
            slKapSu.pivot = new Vector2(0.5f, 0f); slKapSu.anchoredPosition = new Vector2(0, 6);
            slAkis = Mekanik.Duz("Akis", alan, new Vector2(10, 10), new Color(0.45f, 0.70f, 0.92f, 0.85f)); slAkis.pivot = new Vector2(0.5f, 0f); slAkis.gameObject.SetActive(false);
            slEgim = 0f; slKapDolu = 1f; slKovaDolu = 0f; slDoluyor = false;
            SulamaCiz();
        }

        Vector2 EmzikUcu => SlKapYer + (Vector2)(Quaternion.Euler(0, 0, -slEgim * 80f) * new Vector3(196f, 56f, 0f));

        void SulamaCiz()
        {
            slKap.localEulerAngles = new Vector3(0, 0, -slEgim * 80f);
            slKapSu.sizeDelta = new Vector2(26, slKapDolu * 108f);
            slKovaSu.sizeDelta = new Vector2(200, Mathf.Min(slKovaDolu, 1.02f) * SlKovaBoy);
        }

        void SulamaBasti(Vector2 y)
        {
            slBasX = y.x;
            if (!slDoluyor && (y - SlDoldurYer).magnitude < 110f) SulamaDoldur();
        }

        /// Kap musluğa gider, dolar (1,1 sn), yerine döner. Bu sırada dökülmez.
        void SulamaDoldur()
        {
            if (slKapDolu > 0.95f) { Tween.PunchScale(slKap, Vector3.one * 0.06f, 0.2f, 6, useUnscaledTime: true); return; }
            slDoluyor = true; slEgim = 0f; SulamaCiz();
            var dolYer = SlMuslukYer + new Vector2(-10f, -170f);
            // musluktan kabın ağzına su (dolarken görünür)
            var akar = Cubuk("Dolum", alan, SlMuslukYer + new Vector2(-30f, -20f), dolYer + new Vector2(0f, 80f), 18f, new Color(0.45f, 0.70f, 0.92f, 0.85f));
            akar.gameObject.SetActive(false);
            Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.UIAnchoredPosition(slKap, dolYer, 0.3f, Ease.OutQuad, useUnscaledTime: true))
                .ChainCallback(akar, a => a.gameObject.SetActive(true))
                .Chain(Tween.Custom(this, slKapDolu, 1f, 0.9f, (s, v) => { s.slKapDolu = v; s.SulamaCiz(); }, useUnscaledTime: true))
                .ChainCallback(akar, a => Destroy(a.gameObject))
                .Chain(Tween.UIAnchoredPosition(slKap, SlKapYer, 0.3f, Ease.OutQuad, useUnscaledTime: true))
                .ChainCallback(this, s => s.slDoluyor = false);
            Dunya23Ses.Cal("su_dolum", Ses.Tur.Sur, 0.6f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif);
        }

        void SulamaKare(Vector2 y, bool bas, float dt)
        {
            if (slDoluyor) { slAkis.gameObject.SetActive(false); return; }
            float hedefEgim = bas ? Mathf.Clamp01((y.x - slBasX) / 240f) : 0f;
            slEgim = Mathf.MoveTowards(slEgim, hedefEgim, dt * (bas ? 3f : 4f));
            // eğim %30'u geçince emzikten akar; %85 üstü saçılır (suyun bir kısmı kovanın dışına)
            float akis = slKapDolu > 0f ? Mathf.Clamp01((slEgim - 0.3f) / 0.55f) * 0.34f : 0f;
            float dok = Mathf.Min(akis * dt, slKapDolu);
            slKapDolu -= dok;
            bool sacar = slEgim > 0.85f;
            slKovaDolu += dok * SlKapasite * (sacar ? 0.5f : 1f);
            float t = Time.unscaledTime;
            slAkis.gameObject.SetActive(dok > 0f);
            if (dok > 0f)
            {
                var uc = EmzikUcu; var yuzey = SlYuzey + new Vector2(sacar ? 30f : 0f, 0f);
                CubukAyarla(slAkis, uc, yuzey, 8f + akis * 40f);
                if (t - slSonSes > 0.28f) { slSonSes = t; Dunya23Ses.Cal("su_dolum", Ses.Tur.Sur, 0.2f + akis, 1.1f); }
                if (sacar && t - slSonSacma > 0.12f)
                {
                    slSonSacma = t;
                    Damla(yuzey + new Vector2(110f, 0), yuzey + new Vector2(Random.Range(130f, 260f), Random.Range(-140f, -60f)), 16f, new Color(0.45f, 0.70f, 0.92f, 0.9f), 0.45f);
                    Uyar(Dil.T("popup.sulamaSacti", "Çok eğdin, su saçılıyor!"), 0.8f);
                }
            }
            if (slKapDolu <= 0.001f && dok == 0f && bas && slEgim > 0.3f && t - slSonSacma > 1.2f) { slSonSacma = t; Uyar(Dil.T("popup.sulamaBos", "Kap boşaldı: DOLDUR'a dokun!"), 1.4f); }
            SulamaCiz();
            if (slKovaDolu >= 1f)
            {
                for (int i = 0; i < 6; i++) Damla(SlKovaYer + new Vector2(i % 2 == 0 ? -120 : 120, 170), SlKovaYer + new Vector2((i % 2 == 0 ? -1 : 1) * Random.Range(160f, 240f), -170), 18f, new Color(0.45f, 0.70f, 0.92f, 0.9f), 0.5f);
                Ses.Cal(Ses.Tur.SuSicrama, 0.9f);
                basili = false; slAkis.gameObject.SetActive(false); Tasti();
            }
        }

        void SulamaBirakti()
        {
            if (kapaniyor || slDoluyor) return;
            var b = ayar.bant;
            if (slKovaDolu >= b.x && slKovaDolu <= b.y)
            {
                slEgim = 0f; SulamaCiz(); slAkis.gameObject.SetActive(false);
                DamgaBas(Dil.T("popup.aynaTamam", "TAMAM!"), new Vector2(-170, -180));
                Basardi();
            }
            else if (slKovaDolu > b.y) { slAkis.gameObject.SetActive(false); Ses.Cal(Ses.Tur.SuSicrama, 0.8f); Tasti(); }
        }
    }
}
