using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Pencere görünümleri, 5. kısım (çeşitlendirme 81–100, 2026-12-28):
    ///   Kurma "limon"  Limon sıkacağı (S82): yarım limon cam sıkacağın konisinde daire çizerek döndürülür; her tam tur bir tur,
    ///                  tabaktaki su yükselir. Parmak kalkınca kısa bekleyip değerlendirilir: 3–4 tur kıvamında (başarı); az sıkınca
    ///                  "sulu", çok sıkınca "kabuk acıttı" (başarısız, yeniden denenir). Tur boncuklarında kıvam bandı yeşil çerçeveli.
    ///   Kadran "firin" Fırın zamanlayıcısı (S95): fırının saat düğmesi 25. dakikada; yaylı düğme sola (saat yönünün tersine) 0'a
    ///                  çevrilir, "tık" ile oturur, fırın camındaki kızıllık söner. Yarıda bırakılan düğme olduğu yerde kalır.
    /// </summary>
    public partial class KecePopUp
    {
        // ------------------------------------------------------------------ limon sıkacağı
        const int LimonAz = 3, LimonCok = 4, LimonEnCok = 6;
        RectTransform limonSu;

        void LimonKur(Color pirinc)
        {
            kurmaTur = 0; kurmaHedef = LimonEnCok * 360f; kurmaAci = 0f;
            Color cam = new(0.80f, 0.90f, 0.86f), sari = new(0.98f, 0.84f, 0.24f);
            // cam tabak (yandan), içinde limon suyu; ortada koni, koninin üstünde yarım limon (kurmaDonen: limon döner)
            var tabak = Mekanik.Kece("Tabak", alan, new Vector2(520, 150), cam, 60); tabak.anchoredPosition = kurmaMerkez + new Vector2(0, -170);
            limonSu = Mekanik.Duz("Su", tabak, new Vector2(440, 8), new Color(0.98f, 0.88f, 0.42f, 0.9f));
            limonSu.anchorMin = limonSu.anchorMax = new Vector2(0.5f, 0f); limonSu.pivot = new Vector2(0.5f, 0f); limonSu.anchoredPosition = new Vector2(0, 18);
            Mekanik.Kece("Koni", alan, new Vector2(120, 150), cam, 40).anchoredPosition = kurmaMerkez + new Vector2(0, -90);
            kurmaDonen = Mekanik.Duz("Limon", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kurmaDonen.anchoredPosition = kurmaMerkez;
            Mekanik.Kece("Kabuk", kurmaDonen, new Vector2(300, 300), sari, 150);
            Mekanik.Kece("Ic", kurmaDonen, new Vector2(250, 250), new Color(0.99f, 0.94f, 0.66f), 125, false, false);
            for (int i = 0; i < 8; i++) // dilim çizgileri: dönüşü gösterir
            {
                var c = Mekanik.Duz("Dilim", kurmaDonen, new Vector2(8, 115), new Color(0.98f, 0.84f, 0.30f)); c.pivot = new Vector2(0.5f, 0f); c.localEulerAngles = new Vector3(0, 0, i * 45f);
            }
            Mekanik.Kece("Gobek", kurmaDonen, new Vector2(40, 40), new Color(0.98f, 0.90f, 0.60f), 20, false, false);
            // tur boncukları: kıvam bandı (3, 4) yeşil çerçeveli
            kurmaBoncuk = new RectTransform[LimonEnCok];
            for (int i = 0; i < LimonEnCok; i++)
            {
                bool bant = i + 1 >= LimonAz && i + 1 <= LimonCok;
                if (bant) Mekanik.Kece("Bant", alan, new Vector2(78, 78), Mekanik.KeceYesil, 39, false, false).anchoredPosition = new Vector2(300, 220 - i * 70f);
                kurmaBoncuk[i] = Mekanik.Kece("Boncuk", alan, new Vector2(56, 56), Mekanik.KeceKrem, 28); kurmaBoncuk[i].anchoredPosition = new Vector2(300, 220 - i * 70f);
            }
            kurmaSayac = Mekanik.Yazi("Sayac", alan, new Vector2(200, 70), new Vector2(300, -230), 44, Mekanik.KeceKahve, "");
            kurmaSayac.raycastTarget = false;
        }

        void LimonBitti()
        {
            ayar.ek = kurmaTur.ToString();
            Tween.PunchScale(kurmaDonen, Vector3.one * 0.12f, 0.25f, 6, useUnscaledTime: true);
            if (kurmaTur >= LimonAz && kurmaTur <= LimonCok)
            {
                Ses.Cal(Ses.Tur.SuSicrama, 0.6f, 1.3f); Titresim.Cal(Titresim.Tur.Orta);
                DamgaBas(Dil.T("popup.limonTamam", "TAM KIVAMINDA!"), new Vector2(-60, 250));
                Basardi();
                return;
            }
            Uyar(kurmaTur < LimonAz ? Dil.T("popup.limonAz", "Az sıktın: limonata sulu oldu!") : Dil.T("popup.limonCok", "Çok sıktın: kabuk acıttı!"), 2f);
            Ses.Cal(Ses.Tur.Ret, 0.7f); Titresim.Cal(Titresim.Tur.Uyari);
            kapaniyor = true;
            Tween.ShakeLocalPosition(panel, new Vector3(16, 0, 0), 0.4f, 12, useUnscaledTime: true);
            Tween.Delay(this, 1.3f, p => p.Kapat(-1), useUnscaledTime: true);
        }

        // ------------------------------------------------------------------ fırın zamanlayıcısı (Kadran "firin")
        bool firinKip; RectTransform firinIsik; const float FirinBas = 150f; // 25. dakika (6° = 1 dakika)

        void FirinKur()
        {
            firinKip = true;
            var on = Mekanik.Kece("Firin", alan, new Vector2(700, 560), new Color(0.93f, 0.90f, 0.82f), 40); on.anchoredPosition = new Vector2(0, -30);
            // fırın camı: kızıl ışık ve börek tepsisi
            var cam = Mekanik.Kece("Cam", alan, new Vector2(360, 240), new Color(0.22f, 0.18f, 0.16f), 30, false); cam.anchoredPosition = new Vector2(-140, -150);
            firinIsik = Mekanik.Duz("Isik", cam, new Vector2(320, 200), new Color(0.98f, 0.52f, 0.22f, 0.45f));
            Mekanik.Kece("Borek", cam, new Vector2(230, 50), new Color(0.86f, 0.62f, 0.32f), 20, false, false).anchoredPosition = new Vector2(0, -50);
            Mekanik.Kece("Kulp", alan, new Vector2(300, 30), new Color(0.62f, 0.62f, 0.64f), 15).anchoredPosition = new Vector2(-140, 0);
            // saat düğmesi (sağ üst): 0–60 dakika, 0'da kırmızı "kapalı" noktası
            var tabla = Mekanik.Kece("Tabla", alan, new Vector2(330, 330), new Color(0.98f, 0.96f, 0.90f), 165); tabla.anchoredPosition = new Vector2(150, 70);
            kadranMerkez = tabla.anchoredPosition;
            for (int dk = 0; dk < 60; dk += 5)
            {
                var yon = Yon(dk * 6f);
                if (dk % 10 == 0) Mekanik.Yazi("Rakam", tabla, new Vector2(70, 50), yon * 126f, 32, Mekanik.KeceKahve, dk.ToString()).raycastTarget = false;
                else { var c = Mekanik.Duz("Cizgi", tabla, new Vector2(5, 16), Mekanik.KeceKahve); c.anchoredPosition = yon * 130f; c.localEulerAngles = new Vector3(0, 0, -dk * 6f); }
            }
            Nokta("Kapali", tabla, Yon(0f) * 158f, 26f, Mekanik.KeceKirmizi);
            ibre = Mekanik.Duz("Dugme", tabla, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Govde", ibre, new Vector2(170, 170), new Color(0.30f, 0.28f, 0.27f), 85);
            Mekanik.Kece("Tutamak", ibre, new Vector2(46, 150), new Color(0.22f, 0.20f, 0.19f), 20).anchoredPosition = Vector2.zero;
            var cz = Mekanik.Duz("Isaret", ibre, new Vector2(10, 60), Mekanik.KeceKrem); cz.anchoredPosition = new Vector2(0, 45);
            // dönüş yönü: düğmenin sol üstünde saat yönünün tersine sarı noktalar
            for (int i = 0; i < 5; i++) Mekanik.Kece("Ok", alan, Vector2.one * (16f + i * 3f), Mekanik.KeceSari, 10f, false, false).anchoredPosition = kadranMerkez + Yon(130f - i * 22f) * 205f;
            ilerleme = FirinBas; zamanOnceki = float.NaN; ibre.localEulerAngles = new Vector3(0, 0, -ilerleme);
        }

        void FirinCevir(Vector2 y)
        {
            if (kapaniyor) return;
            var d = y - kadranMerkez; if (d.magnitude < 40f) { zamanOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            if (float.IsNaN(zamanOnceki)) { zamanOnceki = a; return; }
            float fark = Mathf.DeltaAngle(zamanOnceki, a); zamanOnceki = a;
            float eski = ilerleme;
            ilerleme = Mathf.Clamp(ilerleme + fark * 0.65f, 0f, 354f); // yaylı düğme: dirençli
            ibre.localEulerAngles = new Vector3(0, 0, -ilerleme);
            if (firinIsik != null) firinIsik.GetComponent<UnityEngine.UI.Image>().color = new Color(0.98f, 0.52f, 0.22f, 0.45f * Mathf.Clamp01(ilerleme / FirinBas));
            if (Mathf.FloorToInt(ilerleme / 6f) != Mathf.FloorToInt(eski / 6f)) { Ses.Cal(Ses.Tur.Kurma, 0.3f, 1.2f + ilerleme / 360f * 0.4f); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
            if (ilerleme <= 3f) FirinKapandi();
        }

        void FirinBirakti()
        {
            zamanOnceki = float.NaN;
            if (kapaniyor) return;
            if (ilerleme <= 9f) FirinKapandi();
        }

        void FirinKapandi()
        {
            if (kapaniyor) return;
            basili = false; ilerleme = 0f; ibre.localEulerAngles = Vector3.zero;
            if (firinIsik != null) firinIsik.gameObject.SetActive(false);
            Tween.PunchScale(ibre, Vector3.one * 0.15f, 0.25f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 1f, 0.7f); Titresim.Cal(Titresim.Tur.Orta);
            DamgaBas(Dil.T("popup.firinKapandi", "KAPANDI!"), new Vector2(-140, 170));
            Basardi();
        }
    }
}
