using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    // ------------------------------------------------------------------ kollu vana (2026-12-27, kullanıcı kuralı)
    // "Vanaya tıklayıp çevir dediğimiz yerde mini oyun açılsın, o işi biz yapalım": evdeki küresel vanalar (klozet ara musluğu,
    // ana vana, doğalgaz vanası, bahçe/küvet musluğu; DokunEsya.kolluVana) tek dokunuşla değil bu pencerede elle çevrilir.
    // Keçe görünüm: dikey boru, ortada vana gövdesi, kırmızı kol; kol boruya paralel = açık, dik = kapalı (gerçek küresel vana).
    // Kapatırken kol saat yönünde, açarken tersine 90° çevrilir; parmak kolu tutup daire çizer (birikimli açı, iki yöne).
    // Direnç: kol parmağın açısının yalnız bir kısmı kadar döner; ilk ayrılma ve son çeyrek daha sert. Her 10°'de tık + hafif
    // titreşim; borunun ağzından akan su kol kapandıkça incelir, durur (açarken tersine). Parmak erken kalkarsa kol biraz geri
    // yaylanır. Sonda kol oturur ("tok" tık + orta titreşim), "KAPANDI!"/"AÇILDI!" damgası çıkar, sonra başarı.
    public partial class KecePopUp
    {
        bool vanaKolKip;
        float kolIlerleme, kolOnceki = float.NaN, akisFaz, akisSes;
        RectTransform kolR, damga;
        CanvasGroup akisCg;
        readonly System.Collections.Generic.List<RectTransform> akisDamla = new();
        Tween kolYay;
        const float KolTur = 90f, AkisUst = -190f, AkisAlt = -340f;

        string VanaKoluBaslik() => ayar.vanaKapat
            ? Dil.T("popup.vanaKapat", "Vananın kolunu tut, sağa çevir: su kesilsin!")
            : Dil.T("popup.vanaAc", "Vananın kolunu tut, sola çevir: su aksın!");

        /// Kol açısı (derece, saat yönü artı): açıkken 0 (boruya paralel, yukarı), kapalıyken 90 (sağa).
        float KolAcisi => (ayar.vanaKapat ? kolIlerleme : 1f - kolIlerleme) * KolTur;
        float Aciklik => ayar.vanaKapat ? 1f - kolIlerleme : kolIlerleme;

        void VanaKoluKur()
        {
            vanaKolKip = true;
            var merkez = new Vector2(-70f, 10f); kadranMerkez = merkez;
            Color pirinc = new(0.80f, 0.62f, 0.32f), metal = new(0.66f, 0.67f, 0.70f);
            // boru: yukarıdan gelir, vanadan sonra sağa kıvrılıp ağızdan su akıtır
            var ust = Mekanik.Kece("BoruUst", alan, new Vector2(84, 300), pirinc, 18, true, false); ust.anchoredPosition = merkez + new Vector2(0, 160);
            var alt = Mekanik.Kece("BoruAlt", alan, new Vector2(84, 140), pirinc, 18, true, false); alt.anchoredPosition = merkez + new Vector2(0, -75);
            var dirsek = Mekanik.Kece("Dirsek", alan, new Vector2(230, 84), pirinc, 18, true, false); dirsek.anchoredPosition = merkez + new Vector2(80, -130);
            var agiz = Mekanik.Kece("Agiz", alan, new Vector2(70, 100), metal, 14, true, false); agiz.anchoredPosition = merkez + new Vector2(195, -140);
            foreach (float yy in new[] { 250f, -60f })
            {
                var k = Mekanik.Kece("Kelepce", alan, new Vector2(118, 34), metal, 10, false, false); k.anchoredPosition = merkez + new Vector2(0, yy);
            }
            // akan su: ağzın altında düşen damla sütunu (aciklik kadar görünür, kapanınca durur)
            var akis = Mekanik.Duz("Akis", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); akis.anchoredPosition = new Vector2(merkez.x + 195f, 0f);
            akisCg = akis.gameObject.AddComponent<CanvasGroup>(); akisCg.blocksRaycasts = false;
            akisDamla.Clear();
            for (int i = 0; i < 7; i++)
            {
                var d = Mekanik.Kece("Damla", akis, new Vector2(46 - i * 3, 46 - i * 3), new Color(0.40f, 0.66f, 0.88f), 23, false, false);
                akisDamla.Add(d);
            }
            akisFaz = 0f;
            // vana gövdesi
            Mekanik.Kece("Govde", alan, new Vector2(190, 190), metal, 95).anchoredPosition = merkez;
            // dönüş yönü: kolun ucunun izleyeceği yay boyunca sarı noktalar, sonda ok başı
            const float R = 300f; bool kapat = ayar.vanaKapat;
            for (int i = 0; i < 6; i++)
            {
                float a = kapat ? 8f + i * 14f : 82f - i * 14f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var o = Mekanik.Kece("Ok", alan, Vector2.one * (20f + i * 3f), Mekanik.KeceSari, 13f, false, false); o.anchoredPosition = merkez + yon * R;
            }
            {
                float a = kapat ? 94f : -4f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var ucu = Mekanik.Duz("OkUcu", alan, new Vector2(4, 4), new Color(0, 0, 0, 0)); ucu.anchoredPosition = merkez + yon * R;
                var teg = kapat ? new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), -Mathf.Sin(a * Mathf.Deg2Rad)) : new Vector2(-Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));
                ucu.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(teg.y, teg.x) * Mathf.Rad2Deg);
                foreach (float k in new[] { 145f, -145f })
                {
                    var c = Mekanik.Duz("Kanat", ucu, new Vector2(60, 20), Mekanik.KeceSari); c.pivot = new Vector2(0f, 0.5f); c.anchoredPosition = Vector2.zero; c.localEulerAngles = new Vector3(0, 0, k);
                }
            }
            // kol: göbekten çıkan kırmızı çubuk, ucunda tutamak
            kolR = Mekanik.Duz("Kol", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); kolR.anchoredPosition = merkez;
            var cubuk = Mekanik.Kece("Cubuk", kolR, new Vector2(64, 280), Mekanik.KeceKirmizi, 28); cubuk.anchoredPosition = new Vector2(0, 120);
            Mekanik.Kece("Tutamak", kolR, new Vector2(96, 96), Mekanik.KeceKirmizi * 0.9f, 48).anchoredPosition = new Vector2(0, 250);
            Mekanik.Kece("Gobek", kolR, new Vector2(110, 110), new Color(0.55f, 0.55f, 0.58f), 55);
            Mekanik.Kece("Somun", kolR, new Vector2(46, 46), new Color(0.42f, 0.42f, 0.45f), 10, false, false);
            kolIlerleme = 0f; kolOnceki = float.NaN; akisSes = 0f;
            VanaKolGuncelle();
        }

        void VanaKolGuncelle()
        {
            if (kolR != null) kolR.localEulerAngles = new Vector3(0, 0, -KolAcisi);
            if (akisCg != null) akisCg.alpha = Mathf.Clamp01(Aciklik * 1.4f);
        }

        /// Her kare (pencere açıkken): su damlaları ağızdan düşer; açıklık azaldıkça seyrekleşip incelir, kapanınca durur.
        void VanaKoluKare()
        {
            float ac = Aciklik;
            akisFaz += Time.unscaledDeltaTime * Mathf.Lerp(0.3f, 1.6f, ac);
            for (int i = 0; i < akisDamla.Count; i++)
            {
                float t = Mathf.Repeat(akisFaz + i / (float)akisDamla.Count, 1f);
                var d = akisDamla[i];
                d.anchoredPosition = new Vector2(Mathf.Sin((i + akisFaz) * 7f) * 3f, Mathf.Lerp(AkisUst, AkisAlt, t));
                d.localScale = Vector3.one * Mathf.Lerp(0.35f, 1f, ac) * (1f - t * 0.25f);
            }
            if (ac > 0.05f && Time.unscaledTime - akisSes > 0.22f) { akisSes = Time.unscaledTime; Ses.Cal(Ses.Tur.Sur, 0.12f + ac * 0.3f, 0.7f + ac * 0.4f); }
        }

        void VanaKoluBasti() { kolOnceki = float.NaN; kolYay.Stop(); }

        void VanaKoluCevir(Vector2 y)
        {
            if (kapaniyor) return;
            var d = y - kadranMerkez; if (d.magnitude < 50f) { kolOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; // saat yönü artı
            if (float.IsNaN(kolOnceki)) { kolOnceki = a; return; }
            float fark = Mathf.DeltaAngle(kolOnceki, a); kolOnceki = a;
            if (!ayar.vanaKapat) fark = -fark; // açarken saat yönünün tersi ilerletir
            // direnç: kol parmağın yarısı kadar döner; ilk ayrılma (ilk %10) ve son çeyrek daha sert
            float p = kolIlerleme;
            float direnc = p < 0.1f ? 0.3f : Mathf.Lerp(0.55f, 0.28f, Mathf.InverseLerp(0.72f, 1f, p));
            float eski = kolIlerleme;
            kolIlerleme = Mathf.Clamp01(kolIlerleme + fark * direnc / KolTur);
            VanaKolGuncelle();
            if (Mathf.FloorToInt(kolIlerleme * 9f) != Mathf.FloorToInt(eski * 9f))
            {
                Ses.Cal(Ses.Tur.Tik, 0.55f, 0.85f + kolIlerleme * 0.45f);
                Titresim.Cal(Titresim.Tur.Hafif, 0.4f + kolIlerleme * 0.4f);
                if (kolIlerleme > 0.72f) Tween.ShakeLocalPosition(kolR, new Vector3(3f, 3f, 0f), 0.08f, 20, useUnscaledTime: true); // sert son çeyrek: kol zorlanır
            }
            if (kolIlerleme >= 0.995f) VanaKolOtur();
        }

        void VanaKoluBirakti()
        {
            kolOnceki = float.NaN;
            if (kapaniyor) return;
            if (kolIlerleme >= 0.95f) { VanaKolOtur(); return; }
            if (kolIlerleme <= 0f) return;
            // direnç: yarım kalan kol biraz geri yaylanır (yerinde kalmaz, ama baştan da başlamaz)
            float hedef = Mathf.Max(0f, kolIlerleme - 0.12f);
            kolYay = Tween.Custom(this, kolIlerleme, hedef, 0.3f, (s, v) => { s.kolIlerleme = v; s.VanaKolGuncelle(); }, Ease.OutBack, useUnscaledTime: true);
        }

        /// Kol yerine oturur: tok tık + orta titreşim, kol hafif yaylanır, damga çıkar; sonra başarı.
        void VanaKolOtur()
        {
            if (kapaniyor) return;
            basili = false; kolYay.Stop(); kolIlerleme = 1f; VanaKolGuncelle();
            Tween.PunchScale(kolR, Vector3.one * 0.12f, 0.25f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 1f, 0.6f); Ses.Cal(Ses.Tur.Kapak, 0.5f, 0.8f); Titresim.Cal(Titresim.Tur.Orta);
            damga = Mekanik.Kece("Damga", alan, new Vector2(330, 110), Mekanik.KeceYesil, 30, true, true); damga.anchoredPosition = new Vector2(150, -250); // suyun aktığı (durduğu) yerde
            var dy = Mekanik.Yazi("Yazi", damga, new Vector2(300, 90), Vector2.zero, 50, Color.white,
                ayar.vanaKapat ? Dil.T("popup.vanaKapandi", "KAPANDI!") : Dil.T("popup.vanaAcildi", "AÇILDI!"));
            dy.enableAutoSizing = true; dy.fontSizeMin = 26; dy.fontSizeMax = 50; dy.raycastTarget = false;
            damga.localEulerAngles = new Vector3(0, 0, -8f); damga.localScale = Vector3.one * 1.6f;
            Tween.Scale(damga, Vector3.one, 0.22f, Ease.OutBack, useUnscaledTime: true);
            Basardi();
        }
    }
}
