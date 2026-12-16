using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Haftalık sıralama arayüzü (kullanıcı seçimi 2026-12-14, taslak tur8): menüde sol üstte kupa rozeti (sağ üstteki yıldız
    /// sayacının aynası, "#12"), dokununca küçük kart (sıran, iki üstün, iki altın, bir sıra yukarı için gereken puan, yeni haftaya
    /// kalan süre, "Tümünü gör" → Game Center / Play Games penceresi), bölüm sonunda "+240 haftalık puan · sıran 15 → 12" şeridi.
    /// Her an sesli.
    /// </summary>
    public partial class OyunAkisi
    {
        public RectTransform siralamaRozeti;
        public TMP_Text siralamaRozetYazi;
        public Image siralamaRozetOk;
        public KeceDugme siralamaRozetDugme;
        public PanoRef siralamaPano;
        public KeceDugme siralamaKapat, siralamaTumu;
        public TMP_Text siralamaMadalyon, siralamaBilgi, siralamaSure, siralamaHedef, siralamaDurum, siralamaTumuYazi;
        public RectTransform siralamaMadalyonKok;
        public RectTransform[] siralamaSatir;
        public TMP_Text[] siralamaSatirSira, siralamaSatirBas, siralamaSatirAd, siralamaSatirPuan;
        public RectTransform siralamaSerit;
        public TMP_Text siralamaSeritYazi;
        public Image siralamaSeritOk;

        float bolumSure;
        bool seritBekliyor, seritSayimBitti; int seritOnceSira; long seritArtis; int seritPuan, seritEnIyi;
        Vector2[] siralamaSatirYer;

        static System.Globalization.CultureInfo Kultur { get { try { return System.Globalization.CultureInfo.GetCultureInfo(Dil.Kod); } catch { return System.Globalization.CultureInfo.InvariantCulture; } } }
        static string Bin(long n) => n.ToString("N0", Kultur);

        void SiralamaBaslat()
        {
            if (siralamaRozetDugme != null) siralamaRozetDugme.tiklandi.AddListener(SiralamaAc);
            if (siralamaKapat != null) siralamaKapat.tiklandi.AddListener(() => PanoKapat(siralamaPano));
            if (siralamaTumu != null) siralamaTumu.tiklandi.AddListener(() => { if (Siralama.Girisli) Siralama.Goster(); else Siralama.GirisIste(); });
            Siralama.Degisti += SiralamaDegisti;
            Siralama.Baslat(acik >= 1 || YildizOku(0) > 0); // ilk açılışta giriş yok (izin formuyla üst üste binmesin); ilk seviye bitince
            SiralamaRozetYenile();
        }

        void SiralamaBirak() => Siralama.Degisti -= SiralamaDegisti;

        /// Her kare (Update'ten): bölüm oynanırken geçen GERÇEK süre (denetim 2026-12-14: oyunun ağır çekimi süreyi kısaltmasın).
        /// Mola, zamanın durduğu anlar (dükkân, reklam) ve uygulamanın arka planda kaldığı süre sayılmaz.
        void SiralamaZaman()
        {
            if (sureAtla) { sureAtla = false; return; } // arka plandan dönüşün ilk karesi: aradaki süre bu karenin içinde
            if (bolumEkrani != null && bolumEkrani.gameObject.activeSelf && !duraklatildi && Time.timeScale > 0f && yonetici != null && yonetici.Aktif)
                bolumSure += Time.unscaledDeltaTime;
        }
        bool sureAtla;

        void SiralamaDegisti()
        {
            if (!this) return;
            SiralamaRozetYenile();
            if (siralamaPano != null && siralamaPano.Acik) SiralamaDoldur(true);
            if (seritBekliyor && !Siralama.Yukleniyor && seritSayimBitti) SeritSiraYaz();
        }

        // ================= menü rozeti =================
        void SiralamaRozetYenile()
        {
            if (siralamaRozeti == null) return;
            bool goster = Siralama.Destekli;
            if (siralamaRozeti.gameObject.activeSelf != goster) siralamaRozeti.gameObject.SetActive(goster);
            if (!goster) return;
            // can sistemi açıksa sol üstte kalpler durur: rozet onun altına iner
            bool kalpVar = kalpler != null && kalpler.Length > 0 && kalpler[0] != null && kalpler[0].transform.parent.gameObject.activeSelf;
            siralamaRozeti.anchoredPosition = new Vector2(siralamaRozeti.anchoredPosition.x, kalpVar ? -200f : -80f);
            int s = Siralama.SonSira;
            siralamaRozetYazi.text = s > 0 ? "#" + s : "#—";
            int g = Siralama.GosterilenSira;
            bool menude = anaEkran != null && anaEkran.gameObject.activeInHierarchy;
            if (s > 0 && menude)
            {
                if (g > 0 && s < g) // sıra yükseldi: rozet zıplar, yeşil ok fırlar
                {
                    Tween.StopAll(siralamaRozeti); siralamaRozeti.localScale = Vector3.one;
                    Tween.PunchScale(siralamaRozeti, Vector3.one * 0.3f, 0.45f, 8, startDelay: 0.5f, useUnscaledTime: true);
                    OkFirlat(siralamaRozetOk, 0.5f);
                    Tween.Delay(this, 0.5f, _ => { Ses.Cal(Ses.Tur.Zipla, 0.55f, 1.2f); Ses.Cal(Ses.Tur.Isilti, 0.5f); }, useUnscaledTime: true);
                }
                if (g != s) Siralama.GosterilenSira = s;
            }
        }

        void OkFirlat(Image ok, float gecikme)
        {
            if (ok == null) return;
            var r = ok.rectTransform; Tween.StopAll(r); Tween.StopAll(ok);
            ok.gameObject.SetActive(true);
            var y0 = r.anchoredPosition; var c = ok.color; c.a = 0f; ok.color = c;
            r.localScale = Vector3.one * 0.4f;
            Tween.Alpha(ok, 1f, 0.15f, startDelay: gecikme, useUnscaledTime: true);
            Tween.Scale(r, Vector3.one, 0.35f, Ease.OutBack, startDelay: gecikme, useUnscaledTime: true);
            Tween.UIAnchoredPosition(r, y0 + new Vector2(0, 26f), 0.6f, Ease.OutQuad, startDelay: gecikme, useUnscaledTime: true)
                .OnComplete(r, x => x.anchoredPosition = y0);
            Tween.Alpha(ok, 0f, 0.35f, startDelay: gecikme + 1.4f, useUnscaledTime: true);
        }

        // ================= sıralama kartı =================
        string siralamaImza;

        void SiralamaAc()
        {
            if (siralamaPano?.ekran == null) return;
            PanoAc(siralamaPano);
            siralamaImza = null;
            Siralama.SessizGiris(); // henüz denenmediyse (ilk oturum)
            SiralamaDoldur(false);
            if (Siralama.Girisli) Siralama.Gonder(); // bekleyen puan varsa gönderir, sonra sırayı yeniler
        }

        /// Adın ilk iki harfi (yazı öğesi olarak: emoji ve birleşik harfler bölünmez), büyük harfle.
        static string BasHarf(string ad)
        {
            var e = System.Globalization.StringInfo.GetTextElementEnumerator(ad);
            var sb = new System.Text.StringBuilder(); int n = 0;
            while (n < 2 && e.MoveNext()) { sb.Append(e.GetTextElement()); n++; }
            return sb.ToString().ToUpper(Kultur);
        }

        static string KalanYaz(long sn)
        {
            long g = sn / 86400, s = sn / 3600 % 24, d = sn / 60 % 60;
            return g > 0 ? Dil.F("siralama.gunSaat", "{0}g {1}s", g, s) : Dil.F("siralama.saatDk", "{0}s {1}dk", s, d);
        }

        void SiralamaDoldur(bool yeniVeri)
        {
            var ay = ArayuzAyarlari.Ornek;
            siralamaSure.text = Dil.F("siralama.yeniHafta", "Yeni hafta: {0}", KalanYaz(Siralama.HaftaKalanSn));
            var son = Siralama.Son;
            bool satirVar = Siralama.Girisli && son != null && son.liste != null && son.liste.Length > 0;
            for (int i = 0; i < siralamaSatir.Length; i++) siralamaSatir[i].gameObject.SetActive(satirVar && i < son.liste.Length);
            siralamaDurum.gameObject.SetActive(!satirVar);
            siralamaHedef.gameObject.SetActive(satirVar);
            siralamaTumuYazi.text = Siralama.Girisli ? Dil.T("siralama.tumu", "Tümünü gör") : Dil.T("siralama.giris", "Giriş yap");
            if (!Siralama.Girisli)
            {
                siralamaMadalyon.text = "—";
                siralamaBilgi.text = Dil.F("siralama.puanin", "Bu haftaki puanın: {0}", Bin(Siralama.Toplam));
                siralamaDurum.text = Dil.T("siralama.girisYok", "Sıralamada yer almak için oyun hesabına giriş yap.");
                return;
            }
            if (!satirVar)
            {
                siralamaMadalyon.text = Siralama.SonSira > 0 ? Siralama.SonSira.ToString() : "—";
                siralamaBilgi.text = Dil.F("siralama.puanin", "Bu haftaki puanın: {0}", Bin(Siralama.Toplam));
                siralamaDurum.text = Siralama.Yukleniyor ? Dil.T("siralama.yukleniyor", "Sıralama yükleniyor…")
                    : Siralama.Toplam <= 0 ? Dil.T("siralama.bos", "Bu hafta henüz puanın yok. Bir bölüm bitir, sıralamaya gir!")
                    : Dil.T("siralama.baglantiYok", "Sıralamaya bağlanılamadı. Biraz sonra yeniden dene.");
                return;
            }
            // aynı veri art arda gelince (gönder + yenile) satır animasyonu ikinci kez oynamaz (telefon testi 2026-12-16)
            var imza = new System.Text.StringBuilder().Append(son.sira).Append('|').Append(son.puan);
            foreach (var x in son.liste) imza.Append('|').Append(x.s).Append(',').Append(x.p).Append(',').Append(x.ad);
            string im = imza.ToString();
            if (yeniVeri && im == siralamaImza) yeniVeri = false;
            if (yeniVeri) siralamaImza = im;
            siralamaMadalyon.text = son.sira > 0 ? son.sira.ToString() : "—";
            siralamaBilgi.text = Dil.F("siralama.bilgi", "Herkes arasında · {0} puan", Bin(System.Math.Max(son.puan, Siralama.Toplam)));
            // bir sıra yukarı için gereken puan
            long ustPuan = -1;
            foreach (var x in son.liste) if (x.s == son.sira - 1) ustPuan = x.p;
            siralamaHedef.text = son.sira == 1 ? Dil.T("siralama.birinci", "Bu haftanın en yaramazı sensin!")
                : ustPuan >= 0 ? Dil.F("siralama.hedef", "{0} puan daha: bir sıra yukarı", Bin(ustPuan - son.puan + 1))
                : Dil.T("siralama.hedefYok", "Her bölümü daha hızlı ve ipucusuz bitir, puanın artsın!");
            if (siralamaSatirYer == null) { siralamaSatirYer = new Vector2[siralamaSatir.Length]; for (int i = 0; i < siralamaSatir.Length; i++) siralamaSatirYer[i] = siralamaSatir[i].anchoredPosition; }
            for (int i = 0; i < son.liste.Length && i < siralamaSatir.Length; i++)
            {
                var x = son.liste[i];
                string ad = string.IsNullOrEmpty(x.ad) ? Dil.T("siralama.oyuncu", "Oyuncu") : x.ad;
                siralamaSatirSira[i].text = x.s.ToString();
                // oyuncu adları biçim etiketi taşıyamaz (denetim 2026-12-14); baş harfler emojiyi bölmez
                siralamaSatirAd[i].richText = false; siralamaSatirBas[i].richText = false;
                siralamaSatirAd[i].text = ad;
                siralamaSatirPuan[i].text = Bin(x.p);
                siralamaSatirBas[i].text = BasHarf(ad);
                var k = siralamaSatir[i].GetComponent<Kece>();
                Color yazi = x.ben ? Color.white : ay.yaziKahve;
                if (k != null) k.RenkAyarla(x.ben ? ay.turuncu : new Color(0.54f, 0.42f, 0.33f, 0.14f));
                siralamaSatirSira[i].color = yazi; siralamaSatirAd[i].color = yazi; siralamaSatirPuan[i].color = yazi;
                if (yeniVeri) // satırlar sırayla sağdan kayar
                {
                    var r = siralamaSatir[i]; Tween.StopAll(r); r.localScale = Vector3.one;
                    r.anchoredPosition = siralamaSatirYer[i] + new Vector2(900f, 0);
                    float g = i * 0.07f; int n = i;
                    Tween.UIAnchoredPosition(r, siralamaSatirYer[i], 0.45f, Ease.OutBack, startDelay: g, useUnscaledTime: true);
                    Tween.Delay(this, g, _ => Ses.Cal(Ses.Tur.Tik, 0.35f, 1f + n * 0.08f), useUnscaledTime: true);
                    if (x.ben) Tween.PunchScale(r, Vector3.one * 0.08f, 0.35f, 6, startDelay: g + 0.45f, useUnscaledTime: true);
                }
            }
            if (yeniVeri && siralamaMadalyonKok != null)
            {
                Tween.StopAll(siralamaMadalyonKok); siralamaMadalyonKok.localScale = Vector3.one;
                Tween.PunchScale(siralamaMadalyonKok, Vector3.one * 0.22f, 0.4f, 7, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Kapak, 0.6f, 1.1f);
            }
        }

        // ================= bölüm sonu şeridi =================
        /// BitisiGoster'den: puanı hesaplar, haftalık en iyiyi geçtiyse yazar, şeridi sayarak gösterir ve puanı gönderir.
        void SiralamaBitis(int kazanilan, Sequence sira, float t)
        {
            if (siralamaSerit == null) return;
            bool acik = Siralama.Destekli;
            siralamaSerit.gameObject.SetActive(acik);
            if (siralamaSeritOk != null) siralamaSeritOk.gameObject.SetActive(false);
            if (!acik) return;
            var v = Veri;
            seritPuan = Siralama.Puan(kazanilan, !yonetici.IpucuKullanildi, bolumSure, v != null ? v.HizHedefi : 30f);
            seritOnceSira = Siralama.SonSira;
            var (eski, yeni, enIyi) = Siralama.Kaydet(bolumNo, seritPuan);
            seritArtis = yeni - eski; seritEnIyi = enIyi;
            seritSayimBitti = false; seritBekliyor = seritArtis > 0 && Siralama.Girisli;
            siralamaSerit.localScale = Vector3.zero;
            siralamaSeritYazi.text = seritArtis > 0 ? Dil.F("siralama.artis", "+{0} haftalık puan", 0)
                : Dil.F("siralama.gecemedi", "Bu haftaki en iyin: {0} · bu sefer {1}", Bin(seritEnIyi), Bin(seritPuan));
            sira.Insert(t, Tween.Scale(siralamaSerit, Vector3.one, 0.4f, Ease.OutBack));
            sira.InsertCallback(t, () => Ses.Cal(Ses.Tur.Sur, 0.45f, 1.1f));
            if (seritArtis > 0)
            {
                long hedef = seritArtis;
                sira.Insert(t + 0.3f, Tween.Custom(this, 0f, hedef, 0.8f, (a, x) => a.siralamaSeritYazi.text = Dil.F("siralama.artis", "+{0} haftalık puan", Bin((long)x)), Ease.OutCubic));
                for (int i = 0; i < 6; i++) { int n = i; sira.InsertCallback(t + 0.3f + i * 0.12f, () => Ses.Cal(Ses.Tur.Tik, 0.3f, 1f + n * 0.1f)); }
                sira.InsertCallback(t + 1.15f, () =>
                {
                    Ses.Cal(Ses.Tur.Yildiz, 0.6f, 1.3f);
                    Tween.PunchScale(siralamaSerit, Vector3.one * 0.08f, 0.3f, 6);
                    seritSayimBitti = true;
                    if (!Siralama.Girisli)
                        siralamaSeritYazi.text = Dil.F("siralama.artisGiris", "+{0} haftalık puan · sıralama için giriş yap", Bin(seritArtis));
                    else if (!seritBekliyor || !Siralama.Yukleniyor) SeritSiraYaz();
                });
                Siralama.Gonder();
            }
            else seritSayimBitti = true;
        }

        /// Sıra bilgisi geldi: "· sıran 15 → 12" eklenir, yükseldiyse ok fırlar; gönderilemediyse "bağlanınca gönderilir".
        void SeritSiraYaz()
        {
            if (!seritBekliyor) return;
            seritBekliyor = false;
            if (siralamaSerit == null || !siralamaSerit.gameObject.activeInHierarchy) return;
            string artis = Bin(seritArtis);
            var son = Siralama.Son;
            if (Siralama.Bekleyen || son == null || son.sira <= 0)
            {
                siralamaSeritYazi.text = Dil.F("siralama.artisBekle", "+{0} haftalık puan · bağlanınca gönderilir", artis);
                return;
            }
            bool yukseldi = seritOnceSira <= 0 || son.sira < seritOnceSira;
            siralamaSeritYazi.text = seritOnceSira > 0 && son.sira != seritOnceSira
                ? Dil.F("siralama.artisSira", "+{0} haftalık puan · sıran {1} → {2}", artis, seritOnceSira, son.sira)
                : Dil.F("siralama.artisSiraTek", "+{0} haftalık puan · sıran {1}", artis, son.sira);
            Tween.PunchScale(siralamaSerit, Vector3.one * 0.1f, 0.35f, 6);
            if (yukseldi) { OkFirlat(siralamaSeritOk, 0f); Ses.Cal(Ses.Tur.Zipla, 0.5f, 1.25f); Ses.Cal(Ses.Tur.Isilti, 0.45f); Titresim.Cal(Titresim.Tur.Hafif); }
            else Ses.Cal(Ses.Tur.Tik, 0.4f);
        }
    }
}
