using System;
using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Keçe pencerenin ayrıntılı ayarı (Dünya 2/3, Aşama 6, 2026-12-19). PopUpTetik yerleşim durumundan ("anahtar=deger;...") doldurur.
    /// ek: pencerenin sonuç ayrıntısı (TahtaCiz: varılan hedef; Frekans: "gizli"/"tuzak"; BuharSil: "tam"; Denge: "devrildi").
    /// </summary>
    public class PopUpAyar
    {
        public Vector2 bant = new(0.72f, 0.90f);     // Pompa: yeşil basınç bandı
        public int dogru;                            // Kablo: fişi çekilecek (parlayan) cihaz
        public string[] renkler = { "kirmizi", "mavi", "sari" }, simgeler = { "muzik", "tv", "balik" };
        public int tohum = 1;                        // Kablo düğümü / labirent düzeni
        public bool sessiz;                          // Fermuar: hızlı çekmek gürültü yapar (gece)
        public bool ac;                              // Fermuar: açılır (yoksa kapanır)
        public bool sikisik;                         // Fermuar: ortada takılır, geri çekip yeniden itilir
        public int yon = -1;                         // Vida: -1 sök (sola), +1 sık (sağa)
        public string ipucu = "gulen";               // BuharSil: buğunun altındaki ipucu (gulen, pati, kadran)
        public float ipucuAci = 135f;                // BuharSil: pati yönü / kadran dilimi (derece, saat yönü, 0 üst)
        public bool tamBonus;                        // BuharSil: %98'e kadar silinebilir (gizli bonus)
        public string[] hedefler = { "sandik", "pencere", "dolap" }; // TahtaCiz: ok hedefleri
        public int okEski;                           // TahtaCiz: eski okun gösterdiği hedef
        public float hedef = 0.78f, gizli = -1f, tuzak = -1f; // Frekans (0..1; -1 yok)
        public float kuleSure = 3.5f, salinim = 1f;  // DengeKule
        public string kule = "";                     // DengeKule görünümü (2026-12-28): "" fincan kulesi, "pasta" üç katlı pasta, "recel" reçel kavanozları, "dondurma" dondurma tepsisi
        public bool bilye;                           // DengeLabirent: tuzak bilye
        public Action<float> gurultu;                // sessiz fermuar / bilye: gürültü barına ekle
        public bool gizliHedef;                      // Kadran: hedef dilim işaretsiz (ayar ipucudan öğrenilir); yanlış dilim "tasti"
        public string kadran = "";                   // Kadran görünümü: "" çamaşır makinesi, "radyo" frekans kadranı, "saat" duvar saati
        public int saatBas = 7, saatHedef = 9;       // Kadran "saat" (Seviye 34, 2026-12-27): başlangıç ve hedef saat (1..12)
        public bool vanaKolu, vanaKapat;
        public bool salterIndir;                     // Salter (2026-12-27): şalteri indir (yoksa kaldır)
        public string kurma = "kutu";                // Kurma: "kutu" müzik kutusu, "araba" kurmalı araba, "radyo" açma düğmesi
        public int kurmaBas, kurmaEnCok = 3;         // Kurma "araba": önceden kurulu tur ve en çok tur (çıktı ek = tur)
        public bool kucukUstte;                      // Ayna: küçük pencere ekranın üstünde (ışık lekesi altta kalıyorsa)
        public int aynaBas;                          // Ayna: başlangıç çentiği (0..3; çıktı ek = seçilen çentik)
        public Action<float> aynaOnizle;             // Ayna: sürüklerken dünyadaki ayna ve leke (0..3 arası sürekli)             // Vana (2026-12-27): kollu küresel vana görünümü; vanaKapat = kapatma yönü (saat yönü)
        public string bantHedef = "";                // Bant: hedef görseli (kavanoz, hortum, kutu, robot); "" eski davranış
        public string hedefKimlik;                   // Bant: bantlanan eşyanın kimliği (olayEsya; gerçek kapak yakın kamerası için)
        public string kesCizim = "";                 // Kes (2026-12-28): fiyonk, balon, camasir, sebil; "" eski genel şerit
        public string ek;                            // çıktı
    }

    public partial class KecePopUp
    {
        PopUpAyar ayar = new();
        bool YeniModMu => mod >= PopUpModu.Pompa && mod <= PopUpModu.DengeLabirent;
        RectTransform tamamDugme; float bekleme;

        string YeniBaslik() => mod switch
        {
            PopUpModu.Pompa => Dil.T("popup.pompa", "Pompala! Göstergeyi yeşilde durdur"),
            PopUpModu.Fermuar => ayar.sessiz ? Dil.T("popup.fermuarSessiz", "Fermuarı yavaşça çek, ses çıkmasın!")
                : ayar.ac ? Dil.T("popup.fermuarAc", "Fermuarı sonuna kadar açarak çek!") : Dil.T("popup.fermuar", "Fermuarı sonuna kadar çek!"),
            PopUpModu.Vida => ayar.yon < 0 ? Dil.T("popup.vidaSok", "Vidayı sola çevirerek sök!") : Dil.T("popup.vidaSik", "Vidayı sağa çevirerek sık!"),
            PopUpModu.Kablo => Dil.T("popup.kablo", "Parlayan cihazın kablosunu izle, fişini aşağı çek!"),
            PopUpModu.BuharSil => ayar.ipucu == "komik" ? Dil.T("popup.buharSurat", "Buğulu aynaya parmağınla komik bir surat çiz!") : Dil.T("popup.buhar", "Buğuyu parmağınla sil!"),
            PopUpModu.TahtaCiz => Dil.T("popup.tahta", "Eski oku sil, sonra yeni oku çiz!"),
            PopUpModu.Frekans => Dil.T("popup.frekans", "Düğmeyi kaydır: dalgaları üst üste getir!"),
            PopUpModu.DengeKule => ayar.kule switch
            {
                "pasta" => Dil.T("popup.kulePasta", "Eğ ya da parmağınla kaydır: pastayı dengede tut!"),
                "recel" => Dil.T("popup.kuleRecel", "Eğ ya da parmağınla kaydır: kavanozları dengede tut!"),
                "dondurma" => Dil.T("popup.kuleDondurma", "Eğ ya da parmağınla kaydır: dondurma tepsisini dengede tut!"),
                _ => Dil.T("popup.kule", "Eğ ya da parmağınla kaydır: kuleyi dengede tut!"),
            },
            _ => Dil.T("popup.labirent", "Eğ ya da parmağınla kaydır: anahtarı deliğe götür!"),
        };

        void YeniKur()
        {
            Dunya23Ses.Hazirla();
            switch (mod)
            {
                case PopUpModu.Pompa: PompaKur(); break;
                case PopUpModu.Fermuar: FermuarKur(); break;
                case PopUpModu.Vida: VidaKur(); break;
                case PopUpModu.Kablo: KabloKur(); break;
                case PopUpModu.BuharSil: BuharKur(); break;
                case PopUpModu.TahtaCiz: TahtaKur(); break;
                case PopUpModu.Frekans: FrekansKur(); break;
                case PopUpModu.DengeKule: KuleKur(); break;
                case PopUpModu.DengeLabirent: LabirentKur(); break;
            }
        }

        void YeniBasti(Vector2 y)
        {
            if (tamamDugme != null && tamamDugme.gameObject.activeSelf && (y - tamamDugme.anchoredPosition).magnitude < 110f) { TamamBasildi(); basili = false; return; }
            switch (mod)
            {
                case PopUpModu.Kablo: FisTut(y); break;
                case PopUpModu.TahtaCiz: TahtaBasti(y); break;
                case PopUpModu.Frekans: FrekansBasti(y); break;
                case PopUpModu.DengeKule: case PopUpModu.DengeLabirent: parmakBas = y; break;
            }
        }

        /// Her kare (pencere açıkken); basili: parmak ekranda.
        void YeniKare(Vector2 y, bool bas)
        {
            if (kapaniyor) return;
            float dt = Time.unscaledDeltaTime;
            switch (mod)
            {
                case PopUpModu.Pompa: Pompala(y, bas, dt); break;
                case PopUpModu.Fermuar: if (bas) FermuarCek(y, dt); break;
                case PopUpModu.Vida: if (bas) VidaCevir(y); break;
                case PopUpModu.Kablo: if (bas) FisCek(y); break;
                case PopUpModu.BuharSil: if (bas) BuharSilme(y, false); break;
                case PopUpModu.TahtaCiz: if (bas) TahtaSurukle(y); break;
                case PopUpModu.Frekans: FrekansKare(y, bas, dt); break;
                case PopUpModu.DengeKule: KuleKare(y, bas, dt); break;
                case PopUpModu.DengeLabirent: LabirentKare(y, bas, dt); break;
            }
        }

        void YeniBirakti(Vector2 y)
        {
            switch (mod)
            {
                case PopUpModu.Kablo: FisBirak(); break;
                case PopUpModu.TahtaCiz: TahtaBirak(); break;
                case PopUpModu.Frekans: FrekansBirak(); break;
            }
        }

        void TamamBasildi()
        {
            if (mod == PopUpModu.Pompa)
            {
                if (basinc >= ayar.bant.x && basinc <= ayar.bant.y) Basardi();
                else { Tween.ShakeLocalPosition(tamamDugme, new Vector3(14, 0, 0), 0.3f, 10, useUnscaledTime: true); Ses.Cal(Ses.Tur.Ret, 0.6f); }
            }
            else if (mod == PopUpModu.BuharSil) Basardi();
        }

        RectTransform TamamKur(Vector2 yer)
        {
            var t = Mekanik.Kece("Tamam", alan, new Vector2(220, 90), Mekanik.KeceYesil, 45);
            t.anchoredPosition = yer;
            Mekanik.Yazi("Yazi", t, new Vector2(190, 70), Vector2.zero, 40, Color.white, Dil.T("popup.tamam", "TAMAM"));
            return t;
        }

        static RectTransform Nokta(string ad, Transform ust, Vector2 yer, float cap, Color renk)
        {
            var r = Mekanik.Duz(ad, ust, new Vector2(cap, cap), renk); r.anchoredPosition = yer;
            r.GetComponent<Image>().sprite = Daire();
            return r;
        }

        // ------------------------------------------------------------------ Pompa (M2-1)
        // Kol parmağı izler (yukarı-aşağı); her tam iniş basıncı artırır, basınç yavaşça kaçar. Yeşil bantta bırakılıp 0,5 sn
        // beklenince ya da TAMAM'a basılınca başarı; 1'e varırsa GÜM: patlar (başarısız).
        float basinc; bool pompaKurulu; RectTransform pompaKol, sismeNesne, basincDolu; Image basincIm;
        const float KolUst = 150f, KolAlt = -10f;

        void PompaKur()
        {
            var govde = Mekanik.Kece("PompaGovde", alan, new Vector2(110, 250), new Color(0.80f, 0.36f, 0.30f), 30); govde.anchoredPosition = new Vector2(-250, -150);
            var taban = Mekanik.Kece("Taban", alan, new Vector2(200, 40), new Color(0.30f, 0.28f, 0.28f), 16); taban.anchoredPosition = new Vector2(-250, -285);
            pompaKol = Mekanik.Duz("Kol", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); pompaKol.anchoredPosition = new Vector2(-250, KolUst);
            var mil = Mekanik.Duz("Mil", pompaKol, new Vector2(18, 200), new Color(0.70f, 0.72f, 0.76f)); mil.anchoredPosition = new Vector2(0, -100);
            var tut = Mekanik.Kece("Tutamak", pompaKol, new Vector2(220, 50), new Color(0.22f, 0.22f, 0.24f), 24); tut.anchoredPosition = Vector2.zero;
            govde.SetAsLastSibling(); taban.SetAsLastSibling();
            for (int i = 0; i < 7; i++) Nokta("Hortum", alan, Vector2.Lerp(new Vector2(-200, -275), new Vector2(0, -175), i / 6f) + new Vector2(0, Mathf.Sin(i * 0.9f) * 14f), 20f, new Color(0.25f, 0.25f, 0.27f));
            sismeNesne = Mekanik.Kece("Sisme", alan, new Vector2(320, 210), new Color(0.40f, 0.66f, 0.80f), 105); sismeNesne.anchoredPosition = new Vector2(80, -60);
            var serit = Mekanik.Kece("Serit", sismeNesne, new Vector2(300, 40), new Color(0.98f, 0.92f, 0.80f), 20, false, false); serit.anchoredPosition = Vector2.zero;
            sismeNesne.localScale = Vector3.one * 0.35f;
            var tup = Mekanik.Kece("Gosterge", alan, new Vector2(80, 470), new Color(0.90f, 0.88f, 0.84f), 30); tup.anchoredPosition = new Vector2(320, -40);
            var kirmizi = Mekanik.Duz("Tehlike", tup, new Vector2(60, 0.06f * 420f), new Color(0.86f, 0.38f, 0.32f, 0.5f)); kirmizi.anchorMin = kirmizi.anchorMax = new Vector2(0.5f, 0f); kirmizi.pivot = new Vector2(0.5f, 0f); kirmizi.anchoredPosition = new Vector2(0, 20 + 0.94f * 420f);
            var yesil = Mekanik.Duz("Hedef", tup, new Vector2(70, (ayar.bant.y - ayar.bant.x) * 420f), new Color(0.45f, 0.75f, 0.42f, 0.45f));
            yesil.anchorMin = yesil.anchorMax = new Vector2(0.5f, 0f); yesil.pivot = new Vector2(0.5f, 0f); yesil.anchoredPosition = new Vector2(0, 20 + ayar.bant.x * 420f);
            basincDolu = Mekanik.Duz("Dolu", tup, new Vector2(40, 0), Mekanik.KeceYesil); basincDolu.anchorMin = basincDolu.anchorMax = new Vector2(0.5f, 0f);
            basincDolu.pivot = new Vector2(0.5f, 0f); basincDolu.anchoredPosition = new Vector2(0, 20); basincIm = basincDolu.GetComponent<Image>();
            tamamDugme = TamamKur(new Vector2(80, -270));
            basinc = 0f; pompaKurulu = true; bekleme = 0f;
        }

        void Pompala(Vector2 y, bool bas, float dt)
        {
            if (bas)
            {
                float ky = Mathf.Clamp(y.y, KolAlt, KolUst);
                pompaKol.anchoredPosition = new Vector2(-250, ky);
                if (ky > KolUst - 25f) pompaKurulu = true;
                if (pompaKurulu && ky < KolAlt + 20f)
                {
                    pompaKurulu = false; basinc += 0.18f;
                    Dunya23Ses.Cal("pompa_bas", Ses.Tur.Sur, 1f, 0.9f + basinc * 0.3f); // gerçek pompa kaydı: perde aralığı dar
                    Titresim.Cal(Titresim.Tur.Hafif, Mathf.Clamp01(0.3f + basinc * 0.6f));
                    Tween.PunchScale(sismeNesne, Vector3.one * 0.05f, 0.25f, 6, useUnscaledTime: true);
                }
                bekleme = 0f;
            }
            else
            {
                pompaKol.anchoredPosition = Vector2.MoveTowards(pompaKol.anchoredPosition, new Vector2(-250, KolUst), dt * 600f);
                if (basinc >= ayar.bant.x && basinc <= ayar.bant.y) { bekleme += dt; if (bekleme >= 0.5f) { Basardi(); return; } }
                else bekleme = 0f;
            }
            basinc = Mathf.Max(0f, basinc - 0.02f * dt);
            if (basinc >= 1f) { Patla(); return; }
            float s = Mathf.Lerp(0.35f, 1.12f, Mathf.Clamp01(basinc));
            sismeNesne.localScale = new Vector3(s, s * (0.85f + 0.15f * basinc), 1f);
            basincDolu.sizeDelta = new Vector2(40, Mathf.Clamp01(basinc) * 420f);
            basincIm.color = basinc > ayar.bant.y ? Mekanik.KeceKirmizi : basinc >= ayar.bant.x ? Mekanik.KeceYesil : Mekanik.KeceSari;
        }

        void Patla()
        {
            ayar.ek = "patladi";
            Dunya23Ses.Cal("pompa_patla", Ses.Tur.Kaza, 1f);
            Titresim.Cal(Titresim.Tur.Sert);
            // keçe konfeti: sönmüş parçalar dört yana saçılır
            for (int i = 0; i < 10; i++)
            {
                var p = Mekanik.Kece("Parca", alan, new Vector2(40, 28), i % 2 == 0 ? new Color(0.40f, 0.66f, 0.80f) : new Color(0.98f, 0.92f, 0.80f), 12, false, false);
                p.anchoredPosition = sismeNesne.anchoredPosition;
                float a = i * 36f * Mathf.Deg2Rad;
                Tween.UIAnchoredPosition(p, sismeNesne.anchoredPosition + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 260f, 0.45f, Ease.OutCubic, useUnscaledTime: true);
                Tween.LocalEulerAngles(p, Vector3.zero, new Vector3(0, 0, 360f), 0.45f, useUnscaledTime: true);
            }
            sismeNesne.gameObject.SetActive(false);
            Tasti();
        }

        // ------------------------------------------------------------------ Fermuar (M2-2a)
        // Başlık parmağı izler (yalnız ileri); geçtiği dişler kilitlenir (kapat) ya da açılır. Sessiz modda hızlı çekiş gürültü yapar.
        readonly List<RectTransform> disUst = new(), disAlt = new(); RectTransform icAralik, surgu; float sonGurultu = -10f;
        bool takildi, takilmaGecti; RectTransform canta;
        const float FermY = -10f;

        void FermuarKur()
        {
            canta = Mekanik.Kece("Canta", alan, new Vector2(700, 360), new Color(0.36f, 0.55f, 0.70f), 60); canta.anchoredPosition = new Vector2(0, -50);
            Mekanik.Kece("Serit", canta, new Vector2(700, 70), new Color(0.30f, 0.46f, 0.60f), 20, false, false).anchoredPosition = new Vector2(0, -20);
            icAralik = Mekanik.Duz("Ic", alan, new Vector2(Sag - Sol, 26), new Color(0.16f, 0.12f, 0.10f)); icAralik.anchoredPosition = new Vector2(0, FermY);
            for (float x = Sol + 10f; x <= Sag; x += 22f)
            {
                var u = Mekanik.Duz("DisU", alan, new Vector2(14, 16), new Color(0.82f, 0.80f, 0.74f)); var a = Mekanik.Duz("DisA", alan, new Vector2(14, 16), new Color(0.82f, 0.80f, 0.74f));
                disUst.Add(u); disAlt.Add(a);
            }
            surgu = Mekanik.Duz("Surgu", alan, new Vector2(10, 10), new Color(0, 0, 0, 0));
            Mekanik.Kece("Govde", surgu, new Vector2(54, 44), new Color(0.72f, 0.72f, 0.75f), 12).anchoredPosition = Vector2.zero;
            var cek = Mekanik.Kece("Cekme", surgu, new Vector2(40, 84), new Color(0.62f, 0.62f, 0.66f), 18); cek.anchoredPosition = new Vector2(0, -62);
            Mekanik.Kece("Delik", cek, new Vector2(16, 26), new Color(0.30f, 0.46f, 0.60f), 8, false, false).anchoredPosition = new Vector2(0, -18);
            ilerleme = Sol; takildi = false; takilmaGecti = !ayar.sikisik;
            FermuarCiz();
        }

        void FermuarCiz()
        {
            for (int i = 0; i < disUst.Count; i++)
            {
                float x = Sol + 10f + i * 22f; bool gecti = x < ilerleme;
                bool kapali = ayar.ac ? !gecti : gecti; // açarken geçilen dişler ayrılır
                float ara = kapali ? 6f : 22f, kay = kapali ? (i % 2 == 0 ? 0f : 0f) : 0f;
                disUst[i].anchoredPosition = new Vector2(x + kay, FermY + ara); disAlt[i].anchoredPosition = new Vector2(x + 11f, FermY - ara);
            }
            // iç boşluk: açık kalan bölüm görünür
            float acikBas = ayar.ac ? Sol : ilerleme, acikSon = ayar.ac ? ilerleme : Sag;
            icAralik.sizeDelta = new Vector2(Mathf.Max(0f, acikSon - acikBas), 26f); icAralik.anchoredPosition = new Vector2((acikBas + acikSon) * 0.5f, FermY);
            surgu.anchoredPosition = new Vector2(ilerleme, FermY);
        }

        void FermuarCek(Vector2 y, float dt)
        {
            if (Mathf.Abs(y.y - FermY) > 170f) return;
            // sıkışık: ortada takılır; biraz geri çekip yeniden itince açılır
            if (takildi)
            {
                if (y.x < ilerleme - 40f) { takildi = false; takilmaGecti = true; ilerleme = Mathf.Max(Sol, y.x); FermuarCiz(); Ses.Cal(Ses.Tur.Tik, 0.7f, 0.9f); }
                return;
            }
            if (y.x <= ilerleme || y.x > ilerleme + 160f) return;
            float onceki = ilerleme;
            ilerleme = Mathf.Min(y.x, Sag);
            if (!takilmaGecti && onceki < 0f && ilerleme >= 0f)
            {
                ilerleme = 0f; takildi = true; FermuarCiz();
                Tween.ShakeLocalPosition(surgu, new Vector3(8, 0, 0), 0.3f, 12, useUnscaledTime: true);
                Ses.Cal(Ses.Tur.Ret, 0.5f); Titresim.Cal(Titresim.Tur.Uyari);
                return;
            }
            float hiz = (ilerleme - onceki) / Mathf.Max(0.001f, dt);
            if (ayar.sessiz && hiz > 1300f && Time.unscaledTime - sonGurultu > 0.4f)
            {
                sonGurultu = Time.unscaledTime;
                ayar.gurultu?.Invoke(18f);
                Ses.Cal(Ses.Tur.Firlat, 0.7f, 1.3f); Titresim.Cal(Titresim.Tur.Uyari);
                Tween.PunchScale(canta, Vector3.one * 0.04f, 0.3f, 8, useUnscaledTime: true);
            }
            if (Mathf.FloorToInt(ilerleme / 25f) != Mathf.FloorToInt(onceki / 25f))
            {
                float t = Time.unscaledTime;
                // gerçek fermuar kaydı 0,66 sn: üst üste binmesin diye 0,4 sn'de bir, perde sürükleme hızına bağlı (titreşim her dişte)
                if (t - sonSes > 0.4f) { sonSes = t; Dunya23Ses.Cal("fermuar_cek", Ses.Tur.Tik, ayar.sessiz ? 0.3f : 0.55f, Mathf.Clamp(0.9f + hiz / 4000f, 0.9f, 1.2f)); }
                Titresim.Cal(Titresim.Tur.Hafif, 0.35f);
            }
            FermuarCiz();
            if (ilerleme >= Sag - 4f) Basardi();
        }

        // ------------------------------------------------------------------ Vida (M2-2b)
        // Vida başı daire çizerek çevrilir (Vana'nın açısal farkı); iki tur (720°) olunca sökülür/sıkılır. Her 45°'de metalik tık.
        RectTransform vidaBas, vidaGolge; const float VidaTur = 720f;

        void VidaKur()
        {
            var plaka = Mekanik.Kece("Plaka", alan, new Vector2(560, 400), new Color(0.76f, 0.74f, 0.70f), 40); plaka.anchoredPosition = new Vector2(0, -40);
            for (int i = 0; i < 4; i++) Nokta("Delik", plaka, new Vector2(i % 2 == 0 ? -230 : 230, i < 2 ? 150 : -150), 22f, new Color(0.45f, 0.43f, 0.40f));
            kadranMerkez = new Vector2(0, -40);
            vidaGolge = Nokta("Golge", alan, kadranMerkez + new Vector2(6, -8), 230f, new Color(0, 0, 0, 0.25f));
            vidaBas = Mekanik.Duz("VidaBas", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); vidaBas.anchoredPosition = kadranMerkez;
            Nokta("Bas", vidaBas, Vector2.zero, 220f, new Color(0.80f, 0.80f, 0.84f));
            Nokta("Ic", vidaBas, Vector2.zero, 180f, new Color(0.70f, 0.70f, 0.74f));
            Mekanik.Duz("Yiv", vidaBas, new Vector2(150, 26), new Color(0.32f, 0.32f, 0.35f));
            Mekanik.Duz("Yiv2", vidaBas, new Vector2(26, 150), new Color(0.32f, 0.32f, 0.35f));
            // yön oku: çevirme yönünde noktalı yay
            float yon = ayar.yon < 0 ? -1f : 1f;
            for (int i = 0; i < 7; i++)
            {
                float a = (yon < 0 ? 20f - i * 16f : -20f + i * 16f) * Mathf.Deg2Rad;
                var o = Mekanik.Kece("Ok", alan, Vector2.one * (20f + i * 3f), Mekanik.KeceSari, 13f, false, false);
                o.anchoredPosition = kadranMerkez + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * 170f;
            }
            ilerleme = 0f; vanaOnceki = float.NaN;
            VidaCiz();
        }

        void VidaCiz()
        {
            float t = ilerleme / VidaTur; // 0..1
            float cik = ayar.yon < 0 ? t : 1f - t; // sökerken vida yükselir
            vidaBas.localEulerAngles = new Vector3(0, 0, ayar.yon < 0 ? ilerleme : -ilerleme);
            vidaBas.localScale = Vector3.one * (1f + cik * 0.16f);
            vidaGolge.anchoredPosition = kadranMerkez + new Vector2(6 + cik * 18f, -8 - cik * 22f);
        }

        void VidaCevir(Vector2 y)
        {
            var d = y - kadranMerkez; if (d.magnitude < 40f) { vanaOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
            if (float.IsNaN(vanaOnceki)) { vanaOnceki = a; return; }
            float fark = -Mathf.DeltaAngle(vanaOnceki, a); vanaOnceki = a; // saat yönünün tersi artı
            if (ayar.yon > 0) fark = -fark;
            float eski = ilerleme;
            ilerleme = Mathf.Clamp(ilerleme + fark, 0f, VidaTur);
            VidaCiz();
            if (Mathf.FloorToInt(ilerleme / 45f) != Mathf.FloorToInt(eski / 45f))
            {
                Dunya23Ses.Cal("vida_tik", Ses.Tur.Tik, 0.7f, 1.2f + ilerleme / VidaTur * 0.4f);
                Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            }
            if (ilerleme >= VidaTur - 1f) { basili = false; Basardi(); }
        }

        // ------------------------------------------------------------------ Kablo (M2-2c)
        // Üstte 3 cihaz, altta 3 fiş; renkli kablolar birbirini çaprazlar. Parlayan cihazın kablosu gözle izlenir, onun fişi aşağı çekilir.
        readonly RectTransform[] fisler = new RectTransform[3]; readonly int[] kabloSira = new int[3];
        int tutulanFis = -1; float fisBasY; bool fisCikti;
        static readonly Vector2[] cihazYer = { new(-240, 210), new(0, 210), new(240, 210) };
        const float FisY = -215f;

        static Color KabloRengi(string ad) => ad switch
        {
            "kirmizi" => new Color(0.86f, 0.32f, 0.28f), "mavi" => new Color(0.30f, 0.52f, 0.82f), "sari" => new Color(0.96f, 0.78f, 0.25f),
            "yesil" => new Color(0.40f, 0.70f, 0.38f), "mor" => new Color(0.58f, 0.42f, 0.72f), "turuncu" => new Color(0.96f, 0.56f, 0.24f),
            _ => new Color(0.30f, 0.30f, 0.32f),
        };

        void KabloKur()
        {
            // düğüm: tohumdan sabit bir karışık sıra (birebir değil); her seviye kendi düğümünü verir
            int[][] siralar = { new[] { 2, 0, 1 }, new[] { 1, 2, 0 }, new[] { 2, 1, 0 }, new[] { 1, 0, 2 }, new[] { 0, 2, 1 } };
            var s = siralar[Mathf.Abs(ayar.tohum) % siralar.Length];
            for (int i = 0; i < 3; i++) kabloSira[i] = s[i];
            var prizBar = Mekanik.Kece("Priz", alan, new Vector2(720, 70), new Color(0.94f, 0.93f, 0.90f), 30); prizBar.anchoredPosition = new Vector2(0, FisY - 85f);
            int dogru = Mathf.Clamp(ayar.dogru, 0, 2);
            for (int i = 0; i < 3; i++)
            {
                var renk = KabloRengi(ayar.renkler != null && i < ayar.renkler.Length ? ayar.renkler[i] : "");
                var bas = cihazYer[i] + new Vector2(0, -80); var son = new Vector2(cihazYer[kabloSira[i]].x, FisY + 50f);
                // kıvrımlı kablo: kübik eğri; denetim noktaları yana savrulur (çaprazlar)
                var c1 = bas + new Vector2((i - 1) * -260f, -120f); var c2 = son + new Vector2((kabloSira[i] - 1) * 240f + (i - 1) * 90f, 150f);
                for (int k = 0; k <= 40; k++)
                {
                    float t = k / 40f, u = 1f - t;
                    var p = u * u * u * bas + 3 * u * u * t * c1 + 3 * u * t * t * c2 + t * t * t * son;
                    Nokta("Kablo" + i, alan, p, 22f, renk);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                if (i == dogru)
                {
                    var hale = Nokta("Hale", alan, cihazYer[i], 190f, new Color(1f, 0.86f, 0.35f, 0.8f));
                    Tween.Scale(hale, Vector3.one * 0.9f, Vector3.one * 1.08f, 0.6f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                }
                CihazCiz(ayar.simgeler != null && i < ayar.simgeler.Length ? ayar.simgeler[i] : "", alan, cihazYer[i]);
            }
            for (int j = 0; j < 3; j++)
            {
                int kablo = Array.IndexOf(kabloSira, j);
                var renk = KabloRengi(ayar.renkler != null && kablo >= 0 && kablo < ayar.renkler.Length ? ayar.renkler[kablo] : "");
                var f = Mekanik.Duz("Fis" + j, alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); f.anchoredPosition = new Vector2(cihazYer[j].x, FisY);
                Mekanik.Kece("Govde", f, new Vector2(80, 96), renk, 22).anchoredPosition = Vector2.zero;
                for (int u = -1; u <= 1; u += 2) Mekanik.Duz("Uc", f, new Vector2(12, 34), new Color(0.80f, 0.72f, 0.40f)).anchoredPosition = new Vector2(u * 16, -62);
                fisler[j] = f;
            }
            tutulanFis = -1;
        }

        /// Dil bağımsız keçe cihaz çizimi (televizyon, müzik kulesi, akvaryum, lamba, ütü, vantilatör, radyo; 2026-12-22 D2-9: ampul,
        /// gece lambası (ay), dişli çark (motorlu makine), sıcak dalga (ısın), priz, zımpara, çamaşır makinesi, pikap, disko topu;
        /// D2-34: çamaşır kurutma makinesi "kurutucu").
        static void CihazCiz(string ad, Transform ust, Vector2 yer)
        {
            var k = Mekanik.Duz("Cihaz_" + ad, ust, new Vector2(10, 10), new Color(0, 0, 0, 0)); k.anchoredPosition = yer;
            Color koyu = new(0.25f, 0.22f, 0.22f);
            switch (ad)
            {
                case "tv":
                    Mekanik.Kece("Cerceve", k, new Vector2(150, 110), koyu, 16).anchoredPosition = new Vector2(0, 10);
                    Mekanik.Kece("Ekran", k, new Vector2(122, 82), new Color(0.40f, 0.70f, 0.86f), 10, false, false).anchoredPosition = new Vector2(0, 10);
                    Mekanik.Duz("Ayak", k, new Vector2(60, 12), koyu).anchoredPosition = new Vector2(0, -52);
                    break;
                case "muzik":
                    Mekanik.Kece("Kule", k, new Vector2(110, 140), new Color(0.50f, 0.34f, 0.24f), 16).anchoredPosition = Vector2.zero;
                    Nokta("Hoparlor", k, new Vector2(0, 28), 62f, koyu); Nokta("Hoparlor2", k, new Vector2(0, -32), 46f, koyu);
                    break;
                case "balik":
                    Mekanik.Kece("Cam", k, new Vector2(150, 110), new Color(0.62f, 0.84f, 0.92f), 18).anchoredPosition = Vector2.zero;
                    Mekanik.Kece("Balik", k, new Vector2(62, 36), new Color(0.96f, 0.56f, 0.24f), 18, false, false).anchoredPosition = new Vector2(-6, 0);
                    var kuy = Mekanik.Kece("Kuyruk", k, new Vector2(26, 30), new Color(0.96f, 0.56f, 0.24f), 6, false, false); kuy.anchoredPosition = new Vector2(34, 0); kuy.localEulerAngles = new Vector3(0, 0, 45);
                    break;
                case "lamba":
                    Mekanik.Kece("Abajur", k, new Vector2(120, 70), new Color(0.96f, 0.82f, 0.45f), 20).anchoredPosition = new Vector2(0, 30);
                    Mekanik.Duz("Ayak", k, new Vector2(14, 70), koyu).anchoredPosition = new Vector2(0, -30);
                    Mekanik.Kece("Taban", k, new Vector2(70, 18), koyu, 9, false, false).anchoredPosition = new Vector2(0, -64);
                    break;
                case "utu":
                    Mekanik.Kece("Govde", k, new Vector2(140, 60), new Color(0.40f, 0.56f, 0.78f), 26).anchoredPosition = new Vector2(0, -20);
                    Mekanik.Kece("Sap", k, new Vector2(90, 26), koyu, 12).anchoredPosition = new Vector2(10, 26);
                    break;
                case "fan":
                    for (int i = 0; i < 3; i++) { var b = Mekanik.Kece("Pervane", k, new Vector2(40, 90), new Color(0.60f, 0.80f, 0.84f), 20, false, false); b.pivot = new Vector2(0.5f, 0f); b.anchoredPosition = Vector2.zero; b.localEulerAngles = new Vector3(0, 0, i * 120f); }
                    Nokta("Gobek", k, Vector2.zero, 34f, koyu);
                    break;
                case "radyo":
                    Mekanik.Kece("Govde", k, new Vector2(150, 100), new Color(0.62f, 0.40f, 0.26f), 18).anchoredPosition = Vector2.zero;
                    Nokta("Hoparlor", k, new Vector2(-34, 0), 56f, koyu); Mekanik.Duz("Kadran", k, new Vector2(46, 30), new Color(0.96f, 0.90f, 0.70f)).anchoredPosition = new Vector2(36, 10);
                    break;
                case "ampul": // ampul: sıcak cam küre, içinde V tel, vidalı duy (lamba / tavan ışığı)
                    {
                        var cam = new Color(0.97f, 0.87f, 0.58f);
                        Mekanik.Kece("Cam", k, new Vector2(96, 100), cam, 48).anchoredPosition = new Vector2(0, 22);
                        Mekanik.Kece("Boyun", k, new Vector2(52, 34), cam, 14, false, false).anchoredPosition = new Vector2(0, -26);
                        for (int s = -1; s <= 1; s += 2) { var t = Mekanik.Duz("Tel", k, new Vector2(5, 34), new Color(0.62f, 0.42f, 0.24f)); t.anchoredPosition = new Vector2(s * 8, 16); t.localEulerAngles = new Vector3(0, 0, s * 22f); }
                        Nokta("Parilti", k, new Vector2(-22, 42), 18f, new Color(1f, 1f, 1f, 0.6f));
                        Mekanik.Kece("Duy", k, new Vector2(48, 40), new Color(0.66f, 0.64f, 0.60f), 8, false, false).anchoredPosition = new Vector2(0, -52);
                        for (int i = 0; i < 2; i++) Mekanik.Duz("Dis", k, new Vector2(48, 5), new Color(0.48f, 0.46f, 0.43f)).anchoredPosition = new Vector2(0, -45 - i * 12);
                        Mekanik.Kece("Uc", k, new Vector2(22, 12), koyu, 6, false, false).anchoredPosition = new Vector2(0, -76);
                        break;
                    }
                case "ay": // gece lambası: hilal ay, yanında yıldız; altta prize takılan beyaz gövde
                    {
                        var ay = new Color(0.95f, 0.82f, 0.48f);
                        for (int i = 0; i <= 8; i++)
                        {
                            float a = (100f + i * 20f) * Mathf.Deg2Rad, kalin = 16f + 30f * Mathf.Sin(i / 8f * Mathf.PI);
                            Nokta("Hilal", k, new Vector2(6, 16) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 44f, kalin, ay);
                        }
                        Nokta("Yildiz", k, new Vector2(30, 44), 16f, ay); Nokta("Yildiz2", k, new Vector2(42, 12), 10f, ay);
                        Mekanik.Kece("Govde", k, new Vector2(64, 34), new Color(0.90f, 0.88f, 0.82f), 12, false, false).anchoredPosition = new Vector2(0, -50);
                        for (int s = -1; s <= 1; s += 2) Mekanik.Duz("Bacak", k, new Vector2(8, 18), new Color(0.78f, 0.70f, 0.42f)).anchoredPosition = new Vector2(s * 13, -74);
                        break;
                    }
                case "cark": // dişli çark: motorlu makine (pompa, kurutucu...); bölüm ipuçlarında "çark simgeli"
                    {
                        var pirinc = new Color(0.72f, 0.58f, 0.36f);
                        for (int i = 0; i < 8; i++)
                        {
                            float a = i * 45f; var d = Mekanik.Duz("Dis", k, new Vector2(28, 30), pirinc);
                            d.anchoredPosition = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * 50f; d.localEulerAngles = new Vector3(0, 0, -a);
                        }
                        Nokta("Govde", k, Vector2.zero, 104f, pirinc);
                        Nokta("Ic", k, Vector2.zero, 66f, new Color(0.62f, 0.48f, 0.30f));
                        Nokta("Mil", k, Vector2.zero, 30f, koyu);
                        break;
                    }
                case "isin": // sıcak dalga: ısıtan cihaz (saç kurutma, ısıtıcı); kızgın tabanın üstünde üç kıvrık dalga
                    {
                        Mekanik.Kece("Taban", k, new Vector2(130, 22), koyu, 11, false, false).anchoredPosition = new Vector2(0, -66);
                        for (int s = -1; s <= 1; s++)
                            for (int i = 0; i < 9; i++)
                            {
                                float yy = -48f + i * 12.5f, t = i / 8f;
                                Nokta("Dalga", k, new Vector2(s * 38f + Mathf.Sin(yy / 16f + s) * 10f, yy), 18f - t * 5f, Color.Lerp(new Color(0.84f, 0.36f, 0.28f), new Color(0.92f, 0.62f, 0.30f), t));
                            }
                        break;
                    }
                case "priz": // duvar prizi: krem kapak, iki delik, topraklama dilleri
                    Mekanik.Kece("Kapak", k, new Vector2(112, 112), new Color(0.93f, 0.91f, 0.85f), 24).anchoredPosition = Vector2.zero;
                    Nokta("Yuva", k, Vector2.zero, 80f, new Color(0.84f, 0.82f, 0.76f));
                    for (int s = -1; s <= 1; s += 2) { Nokta("Delik", k, new Vector2(s * 17, 0), 17f, koyu); Mekanik.Duz("Toprak", k, new Vector2(18, 7), new Color(0.70f, 0.68f, 0.64f)).anchoredPosition = new Vector2(0, s * 34); }
                    break;
                case "zimpara": // zımpara makinesi: turuncu gövde, koyu tutamak, kum kâğıdı taban, yanda toz
                    Mekanik.Kece("Tutamak", k, new Vector2(96, 40), koyu, 18).anchoredPosition = new Vector2(-8, 40);
                    Mekanik.Kece("Govde", k, new Vector2(140, 62), new Color(0.80f, 0.52f, 0.28f), 22).anchoredPosition = new Vector2(0, -6);
                    Mekanik.Duz("Kagit", k, new Vector2(150, 16), new Color(0.78f, 0.68f, 0.50f)).anchoredPosition = new Vector2(0, -44);
                    for (int i = 0; i < 6; i++) Nokta("Kum", k, new Vector2(-60 + i * 24, -44), 6f, new Color(0.58f, 0.48f, 0.34f));
                    Nokta("Toz", k, new Vector2(84, -38), 22f, new Color(0.86f, 0.80f, 0.68f)); Nokta("Toz2", k, new Vector2(94, -16), 14f, new Color(0.86f, 0.80f, 0.68f));
                    break;
                case "camasir": // çamaşır makinesi: beyaz kasa, üst panel düğmesi, yuvarlak camlı kapak
                    Mekanik.Kece("Kasa", k, new Vector2(132, 142), new Color(0.92f, 0.90f, 0.86f), 16).anchoredPosition = Vector2.zero;
                    Mekanik.Duz("Panel", k, new Vector2(112, 18), new Color(0.78f, 0.76f, 0.72f)).anchoredPosition = new Vector2(0, 52);
                    Nokta("Dugme", k, new Vector2(40, 52), 16f, koyu);
                    Nokta("Kapak", k, new Vector2(0, -12), 88f, new Color(0.64f, 0.64f, 0.64f));
                    Nokta("Cam", k, new Vector2(0, -12), 66f, new Color(0.48f, 0.64f, 0.76f));
                    Nokta("Kopuk", k, new Vector2(-10, -24), 22f, new Color(0.94f, 0.95f, 0.96f)); Nokta("Kopuk2", k, new Vector2(12, -28), 16f, new Color(0.94f, 0.95f, 0.96f));
                    break;
                case "kurutucu": // çamaşır kurutma makinesi (S77 modeli): beyaz kasa, su haznesi (mavi damla), program düğmesi + turuncu
                    {             // sıcak hava dalgaları, kalın çerçeveli büyük kapak, isli camda renkli çamaşırlar, altta ızgara
                        var turuncu = new Color(0.92f, 0.50f, 0.28f);
                        Mekanik.Kece("Kasa", k, new Vector2(134, 158), new Color(0.94f, 0.93f, 0.90f), 16).anchoredPosition = Vector2.zero;
                        Mekanik.Duz("Panel", k, new Vector2(114, 24), new Color(0.80f, 0.80f, 0.80f)).anchoredPosition = new Vector2(0, 58);
                        Mekanik.Duz("Hazne", k, new Vector2(38, 16), new Color(0.92f, 0.91f, 0.88f)).anchoredPosition = new Vector2(-34, 58);
                        Nokta("Damla", k, new Vector2(-34, 58), 9f, new Color(0.36f, 0.62f, 0.86f));
                        Nokta("Dugme", k, new Vector2(14, 58), 18f, koyu);
                        for (int i = 0; i < 3; i++) { var d = Mekanik.Duz("Isi", k, new Vector2(4, 15), turuncu); d.anchoredPosition = new Vector2(36 + i * 7, 58); d.localEulerAngles = new Vector3(0, 0, 12f); }
                        Nokta("Cerceve", k, new Vector2(0, -8), 98f, new Color(0.70f, 0.71f, 0.73f));
                        Nokta("Kapak", k, new Vector2(0, -8), 90f, new Color(0.88f, 0.89f, 0.90f));
                        Nokta("Cam", k, new Vector2(0, -8), 62f, new Color(0.34f, 0.38f, 0.46f));
                        Nokta("Camasir", k, new Vector2(-9, -20), 24f, new Color(0.92f, 0.56f, 0.38f));
                        Nokta("Camasir2", k, new Vector2(12, -18), 18f, new Color(0.45f, 0.62f, 0.82f));
                        Nokta("Camasir3", k, new Vector2(2, -29), 12f, new Color(0.96f, 0.86f, 0.55f));
                        Mekanik.Duz("Kulp", k, new Vector2(8, 22), new Color(0.60f, 0.62f, 0.66f)).anchoredPosition = new Vector2(45, -8);
                        for (int i = 0; i < 3; i++) Mekanik.Duz("Izgara", k, new Vector2(84, 4), new Color(0.62f, 0.64f, 0.67f)).anchoredPosition = new Vector2(0, -60 - i * 7);
                        break;
                    }
                case "pikap": // pikap: ahşap kasa, siyah plak, kırmızı etiket, metal kol
                    {
                        Mekanik.Kece("Kasa", k, new Vector2(152, 104), new Color(0.56f, 0.38f, 0.24f), 14).anchoredPosition = Vector2.zero;
                        Nokta("Plak", k, new Vector2(-14, 2), 84f, new Color(0.18f, 0.16f, 0.16f));
                        Nokta("Oluk", k, new Vector2(-14, 2), 58f, new Color(0.28f, 0.26f, 0.26f));
                        Nokta("Etiket", k, new Vector2(-14, 2), 24f, new Color(0.80f, 0.36f, 0.30f));
                        var kol = Mekanik.Duz("Kol", k, new Vector2(8, 64), new Color(0.76f, 0.74f, 0.70f)); kol.anchoredPosition = new Vector2(44, 4); kol.localEulerAngles = new Vector3(0, 0, 22f);
                        Nokta("Mafsal", k, new Vector2(54, 34), 18f, new Color(0.66f, 0.64f, 0.60f));
                        break;
                    }
                case "disko": // parti ışığı: tavandan sarkan aynalı disko topu, çevresinde ışık pırıltıları
                    {
                        Mekanik.Duz("Ip", k, new Vector2(4, 30), koyu).anchoredPosition = new Vector2(0, 62);
                        Nokta("Top", k, Vector2.zero, 98f, new Color(0.62f, 0.64f, 0.68f));
                        for (int y = -2; y <= 2; y++)
                            for (int x = -2; x <= 2; x++)
                            {
                                var p = new Vector2(x * 18f, y * 18f); if (p.magnitude + 11f > 47f) continue;
                                Mekanik.Duz("Ayna", k, new Vector2(14, 14), (x + y) % 2 == 0 ? new Color(0.86f, 0.87f, 0.88f) : new Color(0.52f, 0.55f, 0.60f)).anchoredPosition = p;
                            }
                        Nokta("Isik", k, new Vector2(-62, 30), 14f, new Color(0.96f, 0.80f, 0.40f));
                        Nokta("Isik2", k, new Vector2(64, -20), 12f, new Color(0.80f, 0.38f, 0.32f));
                        Nokta("Isik3", k, new Vector2(52, 46), 10f, new Color(0.40f, 0.60f, 0.78f));
                        break;
                    }
                default:
                    Nokta("Cihaz", k, Vector2.zero, 110f, new Color(0.60f, 0.60f, 0.62f));
                    break;
            }
        }

        void FisTut(Vector2 y)
        {
            tutulanFis = -1; fisCikti = false;
            for (int j = 0; j < 3; j++) if ((y - fisler[j].anchoredPosition).magnitude < 85f) { tutulanFis = j; fisBasY = y.y; Ses.Cal(Ses.Tur.Tik, 0.4f, 0.8f); break; }
        }

        void FisCek(Vector2 y)
        {
            if (tutulanFis < 0 || fisCikti) return;
            float d = Mathf.Clamp(y.y - fisBasY, -130f, 0f);
            // hafif direnç: parmaktan geride kalır
            fisler[tutulanFis].anchoredPosition = new Vector2(cihazYer[tutulanFis].x, FisY + d * 0.8f);
            if (d > -90f) return;
            fisCikti = true;
            Dunya23Ses.Cal("kablo_cek", Ses.Tur.Kapak, 0.9f); Titresim.Cal(Titresim.Tur.Orta);
            Tween.UIAnchoredPositionY(fisler[tutulanFis], FisY - 160f, 0.2f, Ease.OutQuad, useUnscaledTime: true);
            if (tutulanFis == kabloSira[Mathf.Clamp(ayar.dogru, 0, 2)]) { basili = false; Basardi(); }
            else
            {
                ayar.ek = "yanlisFis";
                Dunya23Ses.Cal("kablo_kivilcim", Ses.Tur.Sigorta, 0.9f);
                for (int i = 0; i < 6; i++)
                {
                    var k = Nokta("Kivilcim", alan, new Vector2(cihazYer[tutulanFis].x, FisY + 40f), 20f, new Color(1f, 0.86f, 0.3f));
                    float a = (i * 60f + 30f) * Mathf.Deg2Rad;
                    Tween.UIAnchoredPosition(k, k.anchoredPosition + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 90f, 0.3f, Ease.OutQuad, useUnscaledTime: true);
                }
                basili = false; Tasti();
            }
        }

        void FisBirak()
        {
            if (tutulanFis >= 0 && !fisCikti) Tween.UIAnchoredPositionY(fisler[tutulanFis], FisY, 0.25f, Ease.OutBack, useUnscaledTime: true);
            tutulanFis = -1;
        }

        // ------------------------------------------------------------------ Buhar silme (M2-5)
        // Aynanın arkasında dil bağımsız ipucu; üstünü buğu öbekleri örter. Parmakla sürtülür; %80 silinince başarı.
        // tamBonus: %80'de TAMAM çıkar, %98'e kadar silinirse ek "tam" (gizli bonus).
        readonly List<Image> bugu = new(); readonly List<float> buguKalan = new();

        void BuharKur()
        {
            var cerceve = Mekanik.Kece("Cerceve", alan, new Vector2(620, 500), new Color(0.82f, 0.74f, 0.60f), 50); cerceve.anchoredPosition = new Vector2(0, -50);
            var ayna = Mekanik.Kece("Ayna", cerceve, new Vector2(560, 440), new Color(0.78f, 0.88f, 0.92f), 36, false, false); ayna.anchoredPosition = Vector2.zero;
            IpucuCiz(ayna);
            var r = new System.Random(7);
            for (int j = 0; j < 7; j++)
                for (int i = 0; i < 9; i++)
                {
                    // buğu aynanın içinde kalır (iç 560 x 440, merkez y -50): öbek yarıçapı ~60, merkezler kenardan 60 içeride
                    var p = new Vector2(-220 + i * 55 + (float)r.NextDouble() * 12f - 6f, -210 + j * 53 + (float)r.NextDouble() * 12f - 6f);
                    var b = Nokta("Bugu", alan, p, 108f + (float)r.NextDouble() * 14f, new Color(0.97f, 0.98f, 0.99f, 0.86f));
                    bugu.Add(b.GetComponent<Image>()); buguKalan.Add(1f);
                }
            mendil = Mekanik.Kece("Mendil", alan, new Vector2(130, 120), Color.white, 26, true, true); mendil.gameObject.SetActive(false);
        }

        void IpucuCiz(RectTransform ust)
        {
            var koyu = new Color(0.30f, 0.22f, 0.18f);
            switch (ayar.ipucu)
            {
                case "pati":
                    {
                        var k = Mekanik.Duz("Pati", ust, new Vector2(10, 10), new Color(0, 0, 0, 0)); k.localEulerAngles = new Vector3(0, 0, -ayar.ipucuAci);
                        for (int i = 0; i < 3; i++)
                        {
                            var iz = Mekanik.Duz("Iz", k, new Vector2(10, 10), new Color(0, 0, 0, 0)); iz.anchoredPosition = new Vector2(i % 2 == 0 ? -28 : 28, -130 + i * 120);
                            Nokta("Taban", iz, Vector2.zero, 56f, new Color(0.92f, 0.56f, 0.30f));
                            for (int p = 0; p < 4; p++) Nokta("Parmak", iz, new Vector2(-30 + p * 20, 40 + (p == 0 || p == 3 ? -6 : 0)), 22f, new Color(0.92f, 0.56f, 0.30f));
                        }
                        break;
                    }
                case "kadran":
                    {
                        Nokta("Tabla", ust, Vector2.zero, 300f, new Color(0.96f, 0.94f, 0.88f));
                        for (int i = 0; i < 8; i++)
                        {
                            float a = i * 45f; bool hedef = Mathf.Abs(Mathf.DeltaAngle(a, ayar.ipucuAci)) < 1f;
                            Nokta("Dilim", ust, new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * 110f, hedef ? 70f : 40f, hedef ? Mekanik.KeceKirmizi : new Color(0.70f, 0.66f, 0.60f));
                        }
                        var ib = Mekanik.Duz("Ibre", ust, new Vector2(18, 100), koyu); ib.pivot = new Vector2(0.5f, 0f); ib.localEulerAngles = new Vector3(0, 0, -ayar.ipucuAci);
                        Nokta("Gobek", ust, Vector2.zero, 40f, koyu);
                        break;
                    }
                case "komik": // komik surat (2026-12-28, Seviye 51): şaşı gözler, dil dışarıda; çocuk aynada buna surat yapar
                    {
                        Nokta("Yuz", ust, Vector2.zero, 300f, Mekanik.KeceSari);
                        Nokta("Goz", ust, new Vector2(-58, 45), 74f, Color.white); Nokta("Goz2", ust, new Vector2(58, 38), 56f, Color.white);
                        Nokta("Bebek", ust, new Vector2(-40, 38), 32f, koyu); Nokta("Bebek2", ust, new Vector2(42, 34), 26f, koyu);
                        for (int i = 0; i < 9; i++) { float a = (200f + i * 17.5f) * Mathf.Deg2Rad; Nokta("Agiz", ust, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 80f, 22f, koyu); }
                        Nokta("Dil", ust, new Vector2(18, -92), 58f, new Color(0.90f, 0.42f, 0.44f));
                        break;
                    }
                default: // gülen surat
                    Nokta("Yuz", ust, Vector2.zero, 300f, Mekanik.KeceSari);
                    Nokta("Goz", ust, new Vector2(-55, 40), 40f, koyu); Nokta("Goz2", ust, new Vector2(55, 40), 40f, koyu);
                    for (int i = 0; i < 9; i++) { float a = (200f + i * 17.5f) * Mathf.Deg2Rad; Nokta("Agiz", ust, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 80f + new Vector2(0, 0), 22f, koyu); }
                    break;
            }
        }

        void BuharSilme(Vector2 y, bool _)
        {
            if (!mendil.gameObject.activeSelf) mendil.gameObject.SetActive(true);
            mendil.anchoredPosition = y + new Vector2(0, 30);
            float yol = (y - silSon).magnitude; silSon = y;
            if (yol < 1.5f) return;
            bool sildi = false; float toplam = 0f;
            for (int i = 0; i < bugu.Count; i++)
            {
                if (buguKalan[i] > 0f && (bugu[i].rectTransform.anchoredPosition - y).magnitude < 80f)
                {
                    buguKalan[i] = Mathf.Max(0f, buguKalan[i] - yol * 0.006f); sildi = true;
                    var c = bugu[i].color; c.a = 0.86f * buguKalan[i]; bugu[i].color = c;
                    if (buguKalan[i] < 0.05f) { buguKalan[i] = 0f; bugu[i].gameObject.SetActive(false); }
                }
                toplam += buguKalan[i];
            }
            float temiz = 1f - toplam / Mathf.Max(1, bugu.Count);
            float t = Time.unscaledTime;
            if (sildi && t - sonSes > 0.13f) { sonSes = t; Dunya23Ses.Cal("buhar_sil", Ses.Tur.Sur, 0.4f, 1.3f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.25f); }
            if (temiz >= 0.98f && ayar.tamBonus) { ayar.ek = "tam"; mendil.gameObject.SetActive(false); Basardi(); return; }
            if (temiz >= (ayar.ipucu == "komik" ? 0.55f : 0.8f)) // komik surat: kısmen çizmek yeter
            {
                if (!ayar.tamBonus) { mendil.gameObject.SetActive(false); Basardi(); }
                else if (tamamDugme == null) { tamamDugme = TamamKur(new Vector2(0, -330)); tamamDugme.localScale = Vector3.zero; Tween.Scale(tamamDugme, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true); Ses.Cal(Ses.Tur.Isilti, 0.6f); }
            }
        }

        // ------------------------------------------------------------------ Tahta ok (M2-5)
        // Önce eski tebeşir oku silgiyle silinir (%80), sonra başlangıç noktasından bir hedefe parmakla yeni ok çizilir.
        readonly List<Image> eskiOk = new(); readonly List<RectTransform> yeniOk = new(); readonly Vector2[] hedefYer = { new(-230, 150), new(0, 175), new(230, 150) };
        bool okSilindi, ciziyor; RectTransform okBas; Vector2 sonIz;
        static readonly Vector2 OkBaslangic = new(0, -230);

        void TahtaKur()
        {
            var cer = Mekanik.Kece("Cerceve", alan, new Vector2(740, 580), new Color(0.56f, 0.38f, 0.24f), 30); cer.anchoredPosition = new Vector2(0, -30);
            var tahta = Mekanik.Kece("Tahta", cer, new Vector2(690, 530), new Color(0.22f, 0.36f, 0.30f), 22, false, false); tahta.anchoredPosition = Vector2.zero;
            for (int i = 0; i < 3; i++) HedefCiz(ayar.hedefler != null && i < ayar.hedefler.Length ? ayar.hedefler[i] : "", alan, hedefYer[i]);
            okBas = Nokta("Baslangic", alan, OkBaslangic, 46f, Color.white);
            var son = hedefYer[Mathf.Clamp(ayar.okEski, 0, 2)] + new Vector2(0, -70);
            for (float t = 0f; t <= 1f; t += 0.06f) eskiOk.Add(Nokta("Tebesir", alan, Vector2.Lerp(OkBaslangic, son, t), 26f, new Color(1, 1, 1, 0.9f)).GetComponent<Image>());
            var yon = (son - OkBaslangic).normalized; var dik = new Vector2(-yon.y, yon.x);
            for (int s = -1; s <= 1; s += 2) for (int i = 1; i <= 3; i++) eskiOk.Add(Nokta("Tebesir", alan, son - yon * (i * 22f) + dik * (s * i * 18f), 24f, new Color(1, 1, 1, 0.9f)).GetComponent<Image>());
            mendil = Mekanik.Kece("Silgi", alan, new Vector2(150, 80), new Color(0.86f, 0.68f, 0.40f), 18, true, true); mendil.gameObject.SetActive(false);
            okSilindi = false; ciziyor = false;
        }

        static void HedefCiz(string ad, Transform ust, Vector2 yer)
        {
            var k = Mekanik.Duz("Hedef_" + ad, ust, new Vector2(10, 10), new Color(0, 0, 0, 0)); k.anchoredPosition = yer;
            var tebesir = new Color(0.96f, 0.94f, 0.86f);
            switch (ad)
            {
                case "pencere":
                    Mekanik.Kece("Cam", k, new Vector2(120, 110), new Color(0.62f, 0.80f, 0.90f), 10).anchoredPosition = Vector2.zero;
                    Mekanik.Duz("Kayit", k, new Vector2(10, 110), tebesir); Mekanik.Duz("Kayit2", k, new Vector2(120, 10), tebesir);
                    break;
                case "dolap":
                    Mekanik.Kece("Govde", k, new Vector2(110, 130), new Color(0.70f, 0.48f, 0.30f), 10).anchoredPosition = Vector2.zero;
                    Mekanik.Duz("Ara", k, new Vector2(6, 120), new Color(0.40f, 0.26f, 0.16f));
                    Nokta("Kulp", k, new Vector2(-14, 0), 14f, Mekanik.KeceSari); Nokta("Kulp2", k, new Vector2(14, 0), 14f, Mekanik.KeceSari);
                    break;
                default: // sandık
                    Mekanik.Kece("Govde", k, new Vector2(140, 90), new Color(0.72f, 0.46f, 0.26f), 12).anchoredPosition = new Vector2(0, -12);
                    Mekanik.Kece("Kapak", k, new Vector2(150, 40), new Color(0.62f, 0.38f, 0.20f), 18).anchoredPosition = new Vector2(0, 40);
                    Mekanik.Kece("Kilit", k, new Vector2(26, 30), Mekanik.KeceSari, 6, false, false).anchoredPosition = new Vector2(0, 14);
                    break;
            }
        }

        void TahtaBasti(Vector2 y)
        {
            if (okSilindi && (y - OkBaslangic).magnitude < 100f) { ciziyor = true; sonIz = OkBaslangic; Ses.Cal(Ses.Tur.Tik, 0.5f, 1.4f); }
        }

        void TahtaSurukle(Vector2 y)
        {
            if (!okSilindi)
            {
                if (!mendil.gameObject.activeSelf) mendil.gameObject.SetActive(true);
                mendil.anchoredPosition = y;
                float yol = (y - silSon).magnitude; silSon = y; if (yol < 1.5f) return;
                int kalan = 0; bool sildi = false;
                foreach (var n in eskiOk)
                {
                    if (n.color.a <= 0f) continue;
                    if ((n.rectTransform.anchoredPosition - y).magnitude < 70f) { var c = n.color; c.a = Mathf.Max(0f, c.a - yol * 0.008f); n.color = c; sildi = true; }
                    if (n.color.a > 0.15f) kalan++;
                }
                float t = Time.unscaledTime;
                if (sildi && t - sonSes > 0.12f) { sonSes = t; Ses.Cal(Ses.Tur.Sur, 0.35f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.25f); }
                if (kalan <= eskiOk.Count * 0.2f)
                {
                    okSilindi = true; mendil.gameObject.SetActive(false);
                    foreach (var n in eskiOk) n.gameObject.SetActive(false);
                    Ses.Cal(Ses.Tur.Isilti, 0.6f, 1.2f);
                    Tween.Scale(okBas, Vector3.one * 0.85f, Vector3.one * 1.25f, 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
                }
                return;
            }
            if (!ciziyor) return;
            if ((y - sonIz).magnitude >= 18f)
            {
                var yon = (y - sonIz).normalized;
                while ((y - sonIz).magnitude >= 18f) { sonIz += yon * 18f; yeniOk.Add(Nokta("Iz", alan, sonIz, 24f, Color.white)); }
                float t = Time.unscaledTime;
                if (t - sonSes > 0.09f) { sonSes = t; Ses.Cal(Ses.Tur.Sur, 0.3f, 1.7f); Titresim.Cal(Titresim.Tur.Hafif, 0.2f); }
            }
            for (int i = 0; i < 3; i++)
            {
                if ((y - (hedefYer[i] + new Vector2(0, -40))).magnitude > 85f) continue;
                ciziyor = false; ayar.ek = ayar.hedefler != null && i < ayar.hedefler.Length ? ayar.hedefler[i] : i.ToString();
                // ok başı
                var yon = (y - OkBaslangic).normalized; var dik = new Vector2(-yon.y, yon.x);
                for (int s = -1; s <= 1; s += 2) for (int k = 1; k <= 3; k++) yeniOk.Add(Nokta("Iz", alan, y - yon * (k * 22f) + dik * (s * k * 18f), 22f, Color.white));
                basili = false; Basardi(); return;
            }
        }

        void TahtaBirak()
        {
            if (!ciziyor) return;
            ciziyor = false;
            foreach (var n in yeniOk) if (n != null) Destroy(n.gameObject);
            yeniOk.Clear();
        }

        void YeniTemizle() { SensorKapat(); }
    }
}
