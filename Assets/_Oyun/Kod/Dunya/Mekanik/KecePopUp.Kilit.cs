using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Anahtar-kilit mini oyunu (PopUpModu.Kilit, çeşitlendirme 62–80, 2026-12-28). Anahtar kilit deliğine bırakılınca (Kilit,
    /// B3_KapiKilidi; yerleşim durumu "tur=cevir|deste") açılır. Önden görünen pirinç kilit aynası, ortasında anahtar deliği.
    ///   K1 "cevir" (Çevir-Kilitle): anahtarın başı deliğin önünde yamuk durur. Parmakla deliğin çevresinde döndürülür; ağzı
    ///      deliğin yarığına oturunca "çıt" diye içeri girer. Sonra çeyrek tur saat yönünde çevrilir: dil yana kayar, "çat".
    ///      Hızlı zorlarsan anahtar sıkışır (kızarır, sallanır); biraz geri çevirince kurtulur.
    ///   K2 "deste" (Anahtar destesi): halkada dört benzer anahtar; kilit aynasındaki kazınmış silüete uyan anahtar deliğe
    ///      sürüklenir. Yanlışı delikte tıkırdar (gece gürültü yapar), halkaya döner. Doğrusu girer, kendiliğinden döner.
    /// Sonuç 1: kilit döndü (çağıran kendi kilitleme/açma akışını sürdürür).
    /// </summary>
    public partial class KecePopUp
    {
        Vector2 KMerkez => Tur == "deste" ? new Vector2(150f, 10f) : new Vector2(0f, 10f); // destede kilit sağda, anahtarlar solda
        RectTransform kAyna, kAnahtar, kDil, kGolge, kYarik; Image kAnahtarIm;
        // yönlendirme (2026-12-29, kullanıcı bulgusu S66: sandık kilidi oyunu anlaşılmıyordu): yarıktaki anahtar gölgesi (nereye),
        // anahtardan gölgeye noktalı yay (hangi yöne), yaklaştıkça yeşillenen anahtar, ilk dokunuşa dek dönen parmak; girince
        // çeyrek tur yayı dolar (ne kadar)
        RectTransform kHayalet, kParmak; readonly List<RectTransform> kYay = new(); readonly List<Image> kYayIm = new(); Tween kParmakTw;
        static readonly Color KAnahtarRenk = new(0.80f, 0.80f, 0.84f), KYakinRenk = new(0.62f, 0.90f, 0.56f);
        float kAci, kHedefAci, kOnceAci = float.NaN, kDonus, kSikisti, kDilX; int kAsama; // 0 hizala, 1 çevir, 2 bitti
        // deste
        readonly List<RectTransform> kDeste = new(); readonly List<Vector2> kDesteYer = new(); int kTutulan = -1, kDogru; Vector2 kTutFark;

        string KilitBaslik() => Tur == "deste"
            ? Dil.T("popup.kilitDeste", "Kilitteki silüete uyan anahtarı deliğe sürükle!")
            : Dil.T("popup.kilitCevir2", "Parmağınla daire çizip anahtarı gölgesine oturt, sonra çeyrek tur çevir!");

        void KilitKur()
        {
            Color pirinc = new(0.86f, 0.70f, 0.38f), koyuPirinc = new(0.62f, 0.48f, 0.24f), ahsap = new(0.60f, 0.42f, 0.28f);
            var kapi = Mekanik.Kece("Kapi", alan, new Vector2(740, 600), ahsap, 40, false, false); kapi.anchoredPosition = Vector2.zero;
            for (int i = 0; i < 5; i++) Mekanik.Duz("Damar", kapi, new Vector2(6, 560), new Color(0.52f, 0.36f, 0.24f, 0.6f)).anchoredPosition = new Vector2(-300 + i * 150, 0);
            kAyna = Mekanik.Kece("Ayna", alan, new Vector2(300, 460), pirinc, 60); kAyna.anchoredPosition = KMerkez + new Vector2(0, -20f);
            Mekanik.Duz("Parilti", kAyna, new Vector2(16, 380), new Color(1f, 1f, 1f, 0.3f)).anchoredPosition = new Vector2(-100, 0);
            for (int v = -1; v <= 1; v += 2) Nokta("Vida", kAyna, new Vector2(0, v * 190), 26f, koyuPirinc);
            // kilit dili: aynanın sağ kenarında, kilitlenince dışa kayar
            kDil = Mekanik.Kece("Dil", alan, new Vector2(90, 40), new Color(0.74f, 0.74f, 0.76f), 8, false, false);
            kDilX = KMerkez.x + 150f; kDil.anchoredPosition = new Vector2(kDilX, KMerkez.y - 120f);
            kDil.SetSiblingIndex(kAyna.GetSiblingIndex());
            // anahtar deliği: yuvarlak baş + yarık (K1'de yarık açısı tohumdan)
            Nokta("DelikKenar", alan, KMerkez, 104f, koyuPirinc);
            Nokta("Delik", alan, KMerkez, 70f, new Color(0.12f, 0.09f, 0.07f));
            kHedefAci = Tur == "deste" ? 0f : new[] { 0f, 40f, -35f, 70f }[Mathf.Abs(ayar.tohum) % 4];
            kYarik = Mekanik.Duz("Yarik", alan, new Vector2(24, 130), new Color(0.12f, 0.09f, 0.07f)); kYarik.anchoredPosition = KMerkez;
            kYarik.localEulerAngles = new Vector3(0, 0, -kHedefAci);
            if (Tur != "deste")
            {
                // yarığın yönü anahtarın başı deliği örtünce de görünsün: aynaya kazınmış iki çentik (yarık ekseninin iki ucunda)
                var yon = new Vector2(Mathf.Sin(kHedefAci * Mathf.Deg2Rad), Mathf.Cos(kHedefAci * Mathf.Deg2Rad));
                for (int s = -1; s <= 1; s += 2)
                {
                    var c = Mekanik.Kece("Centik", alan, new Vector2(22, 46), koyuPirinc, 10, false, false);
                    c.anchoredPosition = KMerkez + yon * s * 140f; c.localEulerAngles = new Vector3(0, 0, -kHedefAci);
                }
            }
            kAsama = 0; kDonus = 0f; kSikisti = 0f; kOnceAci = float.NaN; kTutulan = -1;
            kHayalet = null; kParmak = null; kYay.Clear(); kYayIm.Clear();
            if (Tur == "deste") DesteKur(); else CevirKur();
        }

        // ------------------------------------------------------------------ K1 Çevir-Kilitle
        void CevirKur()
        {
            kAci = kHedefAci + (ayar.tohum % 2 == 0 ? 105f : -95f);
            kGolge = Mekanik.Duz("AnahtarGolge", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kGolge.anchoredPosition = KMerkez + new Vector2(14, -18);
            Mekanik.Kece("Bas", kGolge, new Vector2(110, 190), new Color(0f, 0f, 0f, 0.22f), 50, false, false).anchoredPosition = new Vector2(0, 0);
            kAnahtar = Mekanik.Duz("Anahtar", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kAnahtar.anchoredPosition = KMerkez;
            var bas = Mekanik.Kece("Bas", kAnahtar, new Vector2(110, 190), new Color(0.80f, 0.80f, 0.84f), 50); bas.anchoredPosition = Vector2.zero;
            kAnahtarIm = bas.GetComponent<Kece>().Govde;
            Nokta("Halka", kAnahtar, new Vector2(0, 52), 46f, new Color(0.60f, 0.42f, 0.28f));
            Mekanik.Duz("Agiz", kAnahtar, new Vector2(16, 120), new Color(0.40f, 0.40f, 0.44f)).anchoredPosition = new Vector2(0, -20);
            Mekanik.Duz("Parilti", kAnahtar, new Vector2(10, 120), new Color(1f, 1f, 1f, 0.45f)).anchoredPosition = new Vector2(-30, 10);
            kAnahtar.localScale = kGolge.localScale = Vector3.one * 1.15f;
            // hedef gölgesi: anahtarın yarığa oturacağı açı, soluk beyaz (anahtarın altında)
            kHayalet = Mekanik.Duz("Hayalet", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kHayalet.anchoredPosition = KMerkez;
            Mekanik.Kece("Bas", kHayalet, new Vector2(110, 190), new Color(1f, 1f, 1f, 0.32f), 50, false, false);
            kHayalet.localEulerAngles = new Vector3(0, 0, -kHedefAci); kHayalet.localScale = Vector3.one * 1.15f;
            kHayalet.SetSiblingIndex(kGolge.GetSiblingIndex());
            Tween.Alpha(kHayalet.GetComponentInChildren<Image>(), 0.12f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
            // yön yayı: anahtardan gölgeye kısa yoldan noktalar (yarıçap 160)
            kYay.Clear(); kYayIm.Clear();
            for (int i = 0; i < 9; i++)
            {
                var o = Mekanik.Kece("Yay", alan, Vector2.one * 22f, Mekanik.KeceSari, 11f, false, false);
                kYay.Add(o); kYayIm.Add(o.GetComponent<Kece>().Govde);
            }
            // dönen parmak: ilk dokunuşa dek anahtarın çevresinde gölgeye doğru daire çizer (nasıl oynanır)
            kParmak = Mekanik.Kece("Parmak", alan, new Vector2(64, 64), new Color(1f, 1f, 1f, 0.85f), 32);
            float yonP = Mathf.Sign(Mathf.DeltaAngle(kAci, kHedefAci));
            kParmakTw = Tween.Custom(this, 0f, 1f, 1.4f, (k, t) =>
            {
                if (k.kParmak == null) return;
                float a = (k.kAci + yonP * 70f * t) * Mathf.Deg2Rad;
                k.kParmak.anchoredPosition = KMerkez + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 150f;
            }, Ease.InOutSine, -1, CycleMode.Restart, useUnscaledTime: true);
            CevirCiz();
        }

        /// Parmak oyuncuya dokunduğunda kaybolur (öğrendi).
        void ParmakGizle()
        {
            if (kParmak == null) return;
            kParmakTw.Stop(); var p = kParmak; kParmak = null;
            Tween.Scale(p, Vector3.zero, 0.15f, Ease.InBack, useUnscaledTime: true).OnComplete(p, x => x.gameObject.SetActive(false));
        }

        /// Yön yayı: aşama 0'da anahtardan gölgeye (kalan yol), aşama 1'de çeyrek turun dolan kısmı.
        void YayCiz()
        {
            if (kYay.Count == 0) return;
            float bas, son;
            if (kAsama == 0) { bas = kAci; son = kAci + Mathf.DeltaAngle(kAci, kHedefAci); }
            else { bas = kHedefAci; son = kHedefAci + 90f; }
            for (int i = 0; i < kYay.Count; i++)
            {
                float t = (i + 1f) / (kYay.Count + 1f);
                float a = Mathf.Lerp(bas, son, t) * Mathf.Deg2Rad;
                kYay[i].anchoredPosition = KMerkez + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 160f;
                bool dolu = kAsama >= 1 && t * 90f <= kDonus;
                kYayIm[i].color = kAsama == 0 ? Mekanik.KeceSari : dolu ? Mekanik.KeceYesil : new Color(1f, 1f, 1f, 0.55f);
                kYay[i].gameObject.SetActive(kAsama < 2 && (kAsama == 1 || Mathf.Abs(son - bas) > 8f));
            }
        }

        void CevirCiz()
        {
            kAnahtar.localEulerAngles = kGolge.localEulerAngles = new Vector3(0, 0, -kAci);
            if (kAsama == 0 && kSikisti <= 0f)
            {
                float yak = 1f - Mathf.Clamp01(Mathf.Abs(Mathf.DeltaAngle(kAci, kHedefAci)) / 110f);
                kAnahtarIm.color = Color.Lerp(KAnahtarRenk, KYakinRenk, yak * yak);
            }
            YayCiz();
            if (kAsama >= 1)
            {
                float p = Mathf.Clamp01(kDonus / 90f);
                kDil.anchoredPosition = new Vector2(kDilX + 70f * p, KMerkez.y - 120f);
            }
        }

        float ParmakAci(Vector2 y) { var d = y - KMerkez; return -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg; } // saat yönü artar

        void CevirKare(Vector2 y, bool bas, float dt)
        {
            if (!bas || (y - KMerkez).magnitude < 30f) { kOnceAci = float.NaN; return; }
            float a = ParmakAci(y);
            if (float.IsNaN(kOnceAci)) { kOnceAci = a; ParmakGizle(); return; }
            float da = Mathf.DeltaAngle(kOnceAci, a); kOnceAci = a;
            if (Mathf.Abs(da) < 0.01f) return;
            if (kAsama == 0)
            {
                kAci += da;
                float fark = Mathf.DeltaAngle(kAci, kHedefAci);
                if (Mathf.Abs(fark) < 11f) CevirGirdi();
                else if (Time.unscaledTime - sonSes > 0.12f) { sonSes = Time.unscaledTime; Ses.Cal(Ses.Tur.Tik, 0.12f, 1.6f); }
            }
            else if (kAsama == 1)
            {
                float hiz = Mathf.Abs(da) / Mathf.Max(0.001f, dt);
                if (kSikisti > 0f)
                {
                    // sıkışık: ancak geri (saat yönünün tersine) çevirince kurtulur
                    if (da < 0f) { kSikisti += da; if (kSikisti <= 0f) { kSikisti = 0f; kAnahtarIm.color = KAnahtarRenk; Ses.Cal(Ses.Tur.Tik, 0.5f, 1.2f); } }
                    return;
                }
                if (da > 0f && hiz > 520f)
                {
                    kSikisti = 14f; kAnahtarIm.color = new Color(0.90f, 0.52f, 0.46f);
                    Tween.ShakeLocalPosition(kAnahtar, new Vector3(8, 8, 0), 0.3f, 16, useUnscaledTime: true);
                    Ses.Cal(Ses.Tur.Ret, 0.5f, 0.9f); Titresim.Cal(Titresim.Tur.Uyari);
                    if (ayar.sessiz) ayar.gurultu?.Invoke(10f);
                    Uyar(Dil.T("popup.kilitSikisti", "Zorladın, sıkıştı! Azıcık geri çevir."));
                    return;
                }
                kDonus = Mathf.Clamp(kDonus + da, 0f, 90f); kAci = kHedefAci + kDonus;
                if (Mathf.FloorToInt(kDonus / 15f) != Mathf.FloorToInt((kDonus - da) / 15f)) { Ses.Cal(Ses.Tur.Tik, 0.3f, 0.8f + kDonus / 200f); Titresim.Cal(Titresim.Tur.Hafif, 0.25f); }
                if (kDonus >= 90f) KilitDondu();
            }
            CevirCiz();
        }

        /// Anahtar yarığa oturdu: deliğe girer (küçülür, gölgesi kaybolur), "çıt".
        void CevirGirdi()
        {
            kAsama = 1; kAci = kHedefAci; kDonus = 0f;
            kAnahtarIm.color = KAnahtarRenk;
            if (kHayalet != null) { Tween.StopAll(kHayalet.GetComponentInChildren<Image>()); kHayalet.gameObject.SetActive(false); }
            Tween.Scale(kAnahtar, Vector3.one, 0.18f, Ease.OutQuad, useUnscaledTime: true);
            Tween.Scale(kGolge, Vector3.one * 0.9f, 0.18f, Ease.OutQuad, useUnscaledTime: true);
            Tween.Alpha(kGolge.GetComponentInChildren<Image>(), 0f, 0.2f, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, 0.6f, 1.5f); Titresim.Cal(Titresim.Tur.Orta, 0.5f);
            Uyar(Dil.T("popup.kilitGirdi", "Girdi! Şimdi saat yönünde çeyrek tur çevir."), 1.6f);
        }

        /// Kilit döndü: dil yuvasına oturur, "çat-çut", başarı.
        void KilitDondu()
        {
            kAsama = 2;
            YayCiz();
            Ses.Cal(Ses.Tur.Kapak, 0.9f, 0.75f);
            Ses.Cal(Ses.Tur.Tik, 0.8f, 0.9f);
            Titresim.Cal(Titresim.Tur.Orta, 0.8f);
            Tween.PunchScale(kAyna, Vector3.one * 0.04f, 0.25f, 6, useUnscaledTime: true);
            Basardi();
        }

        // ------------------------------------------------------------------ K2 Anahtar destesi
        static readonly int[][] DesteDis = { new[] { 3, 1, 2, 1 }, new[] { 1, 3, 1, 2 }, new[] { 2, 2, 3, 1 }, new[] { 3, 2, 1, 3 } };
        static readonly Color[] DesteRenk = { new(0.86f, 0.70f, 0.38f), new(0.76f, 0.78f, 0.82f), new(0.80f, 0.56f, 0.40f), new(0.70f, 0.72f, 0.60f) };

        void DesteKur()
        {
            kDogru = Mathf.Abs(ayar.tohum) % 4;
            // kilit aynasına kazınmış silüet (doğru anahtar), deliğin üstünde
            var silKok = Mekanik.Duz("Siluet", kAyna, new Vector2(10, 10), new Color(0, 0, 0, 0)); silKok.anchoredPosition = new Vector2(10, 150);
            AnahtarProfil(silKok, DesteDis[kDogru], new Color(0.45f, 0.33f, 0.16f, 0.75f), 0.55f);
            // halka solda: dört anahtar ondan alt alta, yan yana karşılaştırılabilir dizilir (dişleri aşağı)
            var ip = Mekanik.Duz("Ip", alan, new Vector2(8, 470), new Color(0.70f, 0.70f, 0.74f)); ip.anchoredPosition = new Vector2(-330f, 10f);
            Nokta("Halka", alan, new Vector2(-330f, 250f), 70f, new Color(0.70f, 0.70f, 0.74f));
            Nokta("HalkaIc", alan, new Vector2(-330f, 250f), 46f, new Color(0.60f, 0.42f, 0.28f));
            kDeste.Clear(); kDesteYer.Clear();
            for (int i = 0; i < 4; i++)
            {
                var a = Mekanik.Duz("Anahtar" + i, alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
                var yer = new Vector2(-110f, 190f - i * 125f);
                a.anchoredPosition = yer; a.localEulerAngles = new Vector3(0, 0, DesteAci(i));
                AnahtarProfil(a, DesteDis[i], DesteRenk[i], 0.8f);
                kDeste.Add(a); kDesteYer.Add(yer);
            }
        }

        /// Yandan anahtar profili: halka başı, gövde ve dişleri (dişler = derinlik 1..3). Kök gövdenin ucundadır (deliğe giren uç).
        static void AnahtarProfil(RectTransform kok, int[] dis, Color renk, float olcek)
        {
            var b = Nokta("Bas", kok, new Vector2(-190f, 0), 96f, renk); Nokta("BasDelik", b, Vector2.zero, 34f, new Color(0.60f, 0.42f, 0.28f, renk.a));
            Mekanik.Duz("Govde", kok, new Vector2(150f, 22f), renk).anchoredPosition = new Vector2(-75f, 0);
            for (int i = 0; i < dis.Length; i++)
            {
                var d = Mekanik.Duz("Dis", kok, new Vector2(24f, dis[i] * 16f), renk); d.pivot = new Vector2(0.5f, 1f);
                d.anchoredPosition = new Vector2(-120f + i * 30f, -10f);
            }
            kok.localScale = Vector3.one * olcek;
        }

        static float DesteAci(int i) => (i % 2 == 0 ? 3f : -3f); // hafif yamuk asılı

        void DesteBasti(Vector2 y)
        {
            kTutulan = -1;
            for (int i = kDeste.Count - 1; i >= 0; i--)
            {
                var a = kDeste[i]; if (!a.gameObject.activeSelf) continue;
                // anahtarın gövdesi boyunca (uçtan başa) en yakın nokta
                var bas = a.anchoredPosition + (Vector2)(a.localRotation * new Vector3(-190f * a.localScale.x, 0, 0));
                var uc = a.anchoredPosition;
                float t = Mathf.Clamp01(Vector2.Dot(y - uc, bas - uc) / Mathf.Max(1f, (bas - uc).sqrMagnitude));
                if ((y - Vector2.Lerp(uc, bas, t)).magnitude > 60f) continue;
                kTutulan = i; kTutFark = a.anchoredPosition - y;
                a.SetAsLastSibling(); Tween.StopAll(a);
                Tween.LocalEulerAngles(a, a.localEulerAngles, Vector3.zero, 0.15f, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Tik, 0.35f, 1.3f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f);
                return;
            }
        }

        void DesteKare(Vector2 y, bool bas)
        {
            if (kTutulan < 0 || !bas) return;
            // tutulan anahtar parmağı izler; ucu deliğe gelince belirgin olsun diye hafif çekilir
            var hedef = y + kTutFark;
            if ((hedef - KMerkez).magnitude < 70f) hedef = Vector2.Lerp(hedef, KMerkez, 0.5f);
            kDeste[kTutulan].anchoredPosition = hedef;
            if (kAsama == 0 && (Time.unscaledTime - sonSes > 0.25f) && (y - kDesteYer[kTutulan]).magnitude > 30f) { sonSes = Time.unscaledTime; Ses.Cal(Ses.Tur.Tik, 0.12f, 1.8f); } // destenin şıngırtısı
        }

        void DesteBirakti()
        {
            if (kTutulan < 0) return;
            int i = kTutulan; kTutulan = -1; var a = kDeste[i];
            if ((a.anchoredPosition - KMerkez).magnitude > 90f) { DesteGeri(i); return; }
            a.anchoredPosition = KMerkez;
            if (i == kDogru)
            {
                kAsama = 1;
                Ses.Cal(Ses.Tur.Kapak, 0.6f, 1.5f);
                // doğru anahtar: girer, kendiliğinden döner, dil kayar
                Tween.Scale(a, a.localScale * 0.85f, 0.15f, useUnscaledTime: true);
                Tween.Custom(this, 0f, 90f, 0.45f, (p, v) => { p.kDonus = v; p.kDil.anchoredPosition = new Vector2(p.kDilX + 70f * v / 90f, KMerkez.y - 120f); }, Ease.OutBack, startDelay: 0.2f, useUnscaledTime: true);
                Tween.LocalEulerAngles(a, Vector3.zero, new Vector3(0, 0, -90f), 0.45f, Ease.OutBack, startDelay: 0.2f, useUnscaledTime: true);
                Tween.Delay(this, 0.7f, p => p.KilitDondu(), useUnscaledTime: true);
                return;
            }
            // yanlış: delikte tıkırdar, döner
            Tween.ShakeLocalPosition(a, new Vector3(10, 6, 0), 0.4f, 18, useUnscaledTime: true);
            for (int k = 0; k < 3; k++) Tween.Delay(this, k * 0.1f, p => Ses.Cal(Ses.Tur.Tik, 0.6f, 0.75f), useUnscaledTime: true);
            Titresim.Cal(Titresim.Tur.Uyari);
            ayar.gurultu?.Invoke(15f);
            Uyar(Dil.T("popup.kilitYanlis", "Uymadı! Silüete bak."), 1.2f);
            Tween.Delay(this, 0.42f, p => p.DesteGeri(i), useUnscaledTime: true);
        }

        void DesteGeri(int i)
        {
            var a = kDeste[i];
            Tween.UIAnchoredPosition(a, kDesteYer[i], 0.25f, Ease.OutBack, useUnscaledTime: true);
            Tween.LocalEulerAngles(a, a.localEulerAngles, new Vector3(0, 0, DesteAci(i)), 0.25f, useUnscaledTime: true);
        }

        // ------------------------------------------------------------------ yönlendirme
        void KilitBasti(Vector2 y) { if (Tur == "deste") DesteBasti(y); else kOnceAci = float.NaN; }
        void KilitKare(Vector2 y, bool bas, float dt) { if (kAsama >= 2 || kapaniyor) return; if (Tur == "deste") DesteKare(y, bas); else CevirKare(y, bas, dt); }
        void KilitBirakti(Vector2 y) { if (Tur == "deste") DesteBirakti(); else kOnceAci = float.NaN; }
    }
}
