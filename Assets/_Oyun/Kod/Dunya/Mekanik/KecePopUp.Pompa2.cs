using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Pompa çeşitleri, 2. kısım (çeşitlendirme 62–80, 2026-12-28): "ayak" ayak körüğü (P3) ve "elektrik" elektrikli pompa (P4).
    /// Basınç, yeşil bant, patlama (Patla), TAMAM ve başarı (yeşilde 0,5 sn bırakınca) el pompasıyla ortak.
    ///   P3 Ayak körüğü: solda iki körük; sırayla sol-sağ basılır (iki başparmak), her doğru basış hava verir. Aynı körüğe
    ///      art arda basmak ritmi bozar: hava valften kaçar (fıss, puf), uyarı. Çok aceleci basış yarım hava verir.
    ///   P4 Elektrikli: düğme basılı tutuldukça motor çalışır, basınç hızla artar; motor ısınır (termometre). Uzun basarsan ısı
    ///      dolar, motor durur, duman tüter; soğuyana dek düğme çalışmaz. Kısa kısa basmak gerekir.
    /// </summary>
    public partial class KecePopUp
    {
        static readonly Vector2 P2Minder = new(150f, 40f), P2Tup = new(330f, -20f);
        RectTransform p2Valf;

        /// Ortak parçalar: şişme minder, valf, dar tüp gösterge (yeşil bant, kırmızı sınır), TAMAM.
        void P2OrtakKur(Vector2 hortumBas)
        {
            sismeNesne = Mekanik.Kece("Sisme", alan, new Vector2(320, 210), new Color(0.37f, 0.62f, 0.58f), 105); sismeNesne.anchoredPosition = P2Minder;
            for (int i = -2; i <= 1; i++) Mekanik.Duz("Dikis", sismeNesne, new Vector2(7, 168), new Color(0.29f, 0.51f, 0.47f, 0.7f)).anchoredPosition = new Vector2(i * 64 + 32, 0);
            sismeNesne.localScale = Vector3.one * 0.35f;
            p2Valf = Mekanik.Kece("Valf", alan, new Vector2(30, 24), new Color(0.96f, 0.92f, 0.84f), 10, false, false);
            for (int i = 0; i <= 16; i++)
            {
                float t = i / 16f;
                var p = Vector2.Lerp(hortumBas, P2Minder + new Vector2(-70f, -20f), t) + new Vector2(0f, -Mathf.Sin(t * Mathf.PI) * 60f);
                Nokta("Hortum", alan, p, 22f, new Color(0.20f, 0.20f, 0.22f));
            }
            var tup = Mekanik.Kece("Gosterge", alan, new Vector2(80, 470), new Color(0.90f, 0.88f, 0.84f), 30); tup.anchoredPosition = P2Tup;
            var kirmizi = Mekanik.Duz("Tehlike", tup, new Vector2(60, 0.06f * 420f), new Color(0.86f, 0.38f, 0.32f, 0.5f)); kirmizi.anchorMin = kirmizi.anchorMax = new Vector2(0.5f, 0f); kirmizi.pivot = new Vector2(0.5f, 0f); kirmizi.anchoredPosition = new Vector2(0, 20 + 0.94f * 420f);
            var yesil = Mekanik.Duz("Hedef", tup, new Vector2(70, (ayar.bant.y - ayar.bant.x) * 420f), new Color(0.45f, 0.75f, 0.42f, 0.45f));
            yesil.anchorMin = yesil.anchorMax = new Vector2(0.5f, 0f); yesil.pivot = new Vector2(0.5f, 0f); yesil.anchoredPosition = new Vector2(0, 20 + ayar.bant.x * 420f);
            basincDolu = Mekanik.Duz("Dolu", tup, new Vector2(40, 0), Mekanik.KeceYesil); basincDolu.anchorMin = basincDolu.anchorMax = new Vector2(0.5f, 0f);
            basincDolu.pivot = new Vector2(0.5f, 0f); basincDolu.anchoredPosition = new Vector2(0, 20); basincIm = basincDolu.GetComponent<Image>();
            tamamDugme = TamamKur(new Vector2(150, -262));
            basinc = 0f; bekleme = 0f;
            P2Gorsel();
        }

        void P2Gorsel()
        {
            float s = Mathf.Lerp(0.35f, 1.12f, Mathf.Clamp01(basinc));
            sismeNesne.localScale = new Vector3(s, s * (0.85f + 0.15f * basinc), 1f);
            p2Valf.anchoredPosition = P2Minder + new Vector2(-160f * s - 8f, -20f * s);
            basincDolu.sizeDelta = new Vector2(40, Mathf.Clamp01(basinc) * 420f);
            basincIm.color = basinc > ayar.bant.y ? Mekanik.KeceKirmizi : basinc >= ayar.bant.x ? Mekanik.KeceYesil : Mekanik.KeceSari;
        }

        /// Bırakılmışken yeşil bantta 0,5 sn kalırsa başarı; basınç yavaşça kaçar; 1'de patlar. Başarı/patlamada true.
        bool P2Ortak(bool calisiyor, float dt, float kacak = 0.018f)
        {
            if (!calisiyor && basinc >= ayar.bant.x && basinc <= ayar.bant.y) { bekleme += dt; if (bekleme >= 0.5f) { Basardi(); return true; } }
            else bekleme = 0f;
            basinc = Mathf.Max(0f, basinc - kacak * dt);
            if (basinc >= 1f) { Patla(); return true; }
            P2Gorsel();
            return false;
        }

        // ------------------------------------------------------------------ P3 Ayak körüğü
        readonly RectTransform[] korukGovde = new RectTransform[2], korukPedal = new RectTransform[2];
        static readonly Vector2[] KorukYer = { new(-260f, -150f), new(-90f, -150f) };
        int korukSon = -1; float korukSonZaman = -10f, korukBasildi;
        const float KorukBoy = 120f;

        void AyakKur()
        {
            Color koyu = new(0.25f, 0.23f, 0.24f), kumas = new(0.30f, 0.52f, 0.46f), kumas2 = new(0.24f, 0.44f, 0.39f);
            for (int s = 0; s < 2; s++)
            {
                var p = KorukYer[s];
                Nokta("Golge", alan, p + new Vector2(0, -72f), 190f, new Color(0f, 0f, 0f, 0.12f)).localScale = new Vector3(1f, 0.2f, 1f);
                Mekanik.Kece("Taban", alan, new Vector2(160, 30), koyu, 12).anchoredPosition = p + new Vector2(0, -62f);
                var g = Mekanik.Duz("Koruk" + s, alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); g.anchoredPosition = p + new Vector2(0, -48f);
                g.pivot = new Vector2(0.5f, 0f);
                for (int k = 0; k < 4; k++) Mekanik.Kece("Kat", g, new Vector2(k % 2 == 0 ? 140 : 124, 30), k % 2 == 0 ? kumas : kumas2, 10, false, false).anchoredPosition = new Vector2(0, 15 + k * 28);
                korukGovde[s] = g;
                var pedal = Mekanik.Duz("Pedal" + s, alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
                Mekanik.Kece("Plaka", pedal, new Vector2(160, 30), koyu, 12).anchoredPosition = Vector2.zero;
                Nokta("Taban", pedal, new Vector2(0, 20), 80f, new Color(0.88f, 0.70f, 0.52f)).localScale = new Vector3(0.7f, 1.2f, 1f);
                Mekanik.Yazi("Yon", alan, new Vector2(150, 50), p + new Vector2(0, -105f), 32, Mekanik.KeceKahve, s == 0 ? Dil.T("popup.sol", "SOL") : Dil.T("popup.sag", "SAĞ"));
                korukPedal[s] = pedal;
            }
            P2OrtakKur(new Vector2(-175f, -190f));
            korukSon = -1; korukBasildi = 0f;
            AyakGorsel(0f);
        }

        void AyakBasti(Vector2 y)
        {
            if (y.x > 20f || y.y > 40f) return;
            int s = y.x < -175f ? 0 : 1;
            float t = Time.unscaledTime;
            var pedal = korukPedal[s];
            Tween.StopAll(korukGovde[s]); Tween.StopAll(pedal);
            korukGovde[s].localScale = new Vector3(1.06f, 0.45f, 1f);
            Tween.Scale(korukGovde[s], Vector3.one, 0.35f, Ease.OutBack, useUnscaledTime: true);
            korukBasildi = 0.2f;
            if (s == korukSon)
            {
                // ritim bozuldu: aynı körük boşa basıldı, valften hava kaçar
                basinc = Mathf.Max(0f, basinc - 0.03f);
                Ses.Cal(Ses.Tur.Buhar, 0.5f, 1.3f); Ses.Cal(Ses.Tur.Ret, 0.35f, 1.2f); Titresim.Cal(Titresim.Tur.Uyari);
                BsPuf(p2Valf.anchoredPosition, new Vector2(-1f, 0.5f), 0.8f);
                Uyar(Dil.T("popup.korukRitim", "Sırayla bas: sol, sağ!"), 1f);
            }
            else
            {
                float hava = t - korukSonZaman < 0.16f ? 0.04f : 0.08f; // aceleci basış yarım hava
                basinc += hava;
                Dunya23Ses.Cal("pompa_bas", Ses.Tur.Sur, 0.85f, (s == 0 ? 0.85f : 0.95f) + basinc * 0.3f);
                Titresim.Cal(Titresim.Tur.Hafif, Mathf.Clamp01(0.3f + basinc * 0.6f));
                Tween.PunchScale(sismeNesne, Vector3.one * 0.05f, 0.25f, 6, useUnscaledTime: true);
            }
            korukSon = s; korukSonZaman = t;
            bekleme = 0f;
        }

        void AyakKare(bool bas, float dt)
        {
            korukBasildi = Mathf.Max(0f, korukBasildi - dt);
            AyakGorsel(dt);
            P2Ortak(bas || korukBasildi > 0f, dt);
        }

        void AyakGorsel(float dt)
        {
            for (int s = 0; s < 2; s++)
            {
                float h = KorukBoy * korukGovde[s].localScale.y;
                korukPedal[s].anchoredPosition = KorukYer[s] + new Vector2(0, -48f + h + 14f);
            }
        }

        // ------------------------------------------------------------------ P4 Elektrikli pompa
        RectTransform elKutu, elDugme, elIsi; Image elIsiIm, elDugmeIm; float elIsiD, elSonSes, elSonDuman; bool elCalisiyor, elYandi;
        static readonly Vector2 ElYer = new(-200f, -170f);

        void ElektrikKur()
        {
            Nokta("Golge", alan, ElYer + new Vector2(0, -90f), 260f, new Color(0f, 0f, 0f, 0.12f)).localScale = new Vector3(1f, 0.18f, 1f);
            elKutu = Mekanik.Kece("Kutu", alan, new Vector2(230, 160), new Color(0.88f, 0.62f, 0.28f), 30); elKutu.anchoredPosition = ElYer;
            for (int i = 0; i < 4; i++) Mekanik.Duz("Izgara", elKutu, new Vector2(80, 6), new Color(0.55f, 0.36f, 0.16f)).anchoredPosition = new Vector2(-48, -40 + i * 18);
            var isiKap = Mekanik.Kece("Termometre", elKutu, new Vector2(30, 120), new Color(0.95f, 0.93f, 0.88f), 14, false, false); isiKap.anchoredPosition = new Vector2(82, 0);
            elIsi = Mekanik.Duz("Isi", isiKap, new Vector2(16, 0), new Color(0.40f, 0.60f, 0.86f)); elIsi.anchorMin = elIsi.anchorMax = new Vector2(0.5f, 0f);
            elIsi.pivot = new Vector2(0.5f, 0f); elIsi.anchoredPosition = new Vector2(0, 8); elIsiIm = elIsi.GetComponent<Image>();
            Nokta("Hazne", isiKap, new Vector2(0, -60), 30f, new Color(0.86f, 0.34f, 0.30f));
            var dg = Nokta("DugmeKenar", alan, ElYer + new Vector2(20, 110f), 128f, new Color(0.30f, 0.28f, 0.28f));
            elDugme = Nokta("Dugme", dg, Vector2.zero, 104f, new Color(0.86f, 0.30f, 0.26f)); elDugmeIm = elDugme.GetComponent<Image>();
            Nokta("Parilti", elDugme, new Vector2(-22, 22), 22f, new Color(1f, 1f, 1f, 0.5f));
            P2OrtakKur(ElYer + new Vector2(110f, -40f));
            elIsiD = 0f; elCalisiyor = elYandi = false;
        }

        void ElektrikBasti(Vector2 y) { }

        void ElektrikKare(Vector2 y, bool bas, float dt)
        {
            bool dugmede = bas && (y - (ElYer + new Vector2(20, 110f))).magnitude < 100f;
            bool calis = dugmede && !elYandi;
            if (calis != elCalisiyor)
            {
                elCalisiyor = calis;
                elDugme.localScale = Vector3.one * (calis ? 0.88f : 1f);
                Ses.Cal(Ses.Tur.Tik, 0.5f, calis ? 1.2f : 0.9f);
            }
            if (calis)
            {
                basinc += 0.30f * dt; elIsiD += dt / 1.6f; bekleme = 0f;
                if (Time.unscaledTime - elSonSes > 0.16f)
                {
                    elSonSes = Time.unscaledTime;
                    Ses.Cal(Ses.Tur.Sur, 0.35f, 1.7f + elIsiD * 0.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f + elIsiD * 0.4f);
                    Tween.ShakeLocalPosition(elKutu, new Vector3(3, 2, 0), 0.15f, 20, useUnscaledTime: true);
                }
                if (elIsiD >= 1f) ElektrikYandi();
            }
            else elIsiD = Mathf.Max(0f, elIsiD - dt * (elYandi ? 0.32f : 0.5f));
            if (elYandi)
            {
                if (Time.unscaledTime - elSonDuman > 0.35f) { elSonDuman = Time.unscaledTime; ElektrikDuman(); }
                if (elIsiD < 0.35f)
                {
                    elYandi = false; elDugmeIm.color = new Color(0.86f, 0.30f, 0.26f);
                    Ses.Cal(Ses.Tur.Isilti, 0.4f, 1.3f);
                    if (baslikYazi != null) { baslikYazi.text = PompaBaslik(); baslikYazi.color = Mekanik.KeceKahve; }
                }
            }
            elIsi.sizeDelta = new Vector2(16, Mathf.Clamp01(elIsiD) * 96f);
            elIsiIm.color = Color.Lerp(new Color(0.40f, 0.60f, 0.86f), new Color(0.90f, 0.28f, 0.22f), elIsiD);
            P2Ortak(calis, dt);
        }

        /// Motor ısındı: durur, duman tüter, düğme kararır; soğuyana dek çalışmaz.
        void ElektrikYandi()
        {
            elYandi = true; elCalisiyor = false; elDugme.localScale = Vector3.one;
            elDugmeIm.color = new Color(0.45f, 0.40f, 0.40f);
            Ses.Cal(Ses.Tur.Sigorta, 0.6f, 1.1f); Titresim.Cal(Titresim.Tur.Uyari);
            Tween.ShakeLocalPosition(elKutu, new Vector3(10, 4, 0), 0.4f, 14, useUnscaledTime: true);
            if (baslikYazi != null) { baslikYazi.text = Dil.T("popup.pompaIsindi", "Motor ısındı! Soğuyunca yine bas."); baslikYazi.color = Mekanik.KeceKirmizi; }
        }

        void ElektrikDuman()
        {
            var p = ElYer + new Vector2(-40f + Random.Range(-30f, 30f), 80f);
            var b = Nokta("Duman", alan, p, 34f, new Color(0.55f, 0.55f, 0.58f, 0.7f));
            Tween.UIAnchoredPosition(b, p + new Vector2(Random.Range(-30f, 30f), 140f), 1f, Ease.OutCubic, useUnscaledTime: true);
            Tween.Scale(b, Vector3.one * 0.7f, Vector3.one * 2f, 1f, Ease.OutCubic, useUnscaledTime: true);
            Tween.Alpha(b.GetComponent<Image>(), 0f, 1f, Ease.InQuad, useUnscaledTime: true);
            Tween.Delay(b, 1.05f, o => { if (o != null) Destroy(o.gameObject); }, useUnscaledTime: true);
        }
    }
}
