using System;
using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Yaramaz
{
    // Dünya 2/3 (Aşama 6, 2026-12-19): Pompa, Fermuar, Vida, Kablo, BuharSil, TahtaCiz (KecePopUp.Dunya2.cs), Frekans, DengeKule,
    // DengeLabirent (KecePopUp.Dunya3.cs). Sıra değişmez (bölüm verisinde sayı olarak yazılı).
    public enum PopUpModu { Kes, Bant, Kadran, Dolum, Vana, Sil, Pompa, Fermuar, Vida, Kablo, BuharSil, TahtaCiz, Frekans, DengeKule, DengeLabirent, Salter, Kurma, Ayna, CatiKapagi }

    /// <summary>
    /// Keçe yakın-plan pencere (Dünya 1 yeni plan, mekanik 1 ve 7): ekran ortasında keçe çerçeveli panel; oyun durur (zaman 0),
    /// parmak hareketi panelde işlenir. Kes: kesikli çizgi boyunca makas (kırt-kırt + titreşim); Bant: kapağa çapraz iki koli bandı şeridi (KecePopUp.Bant.cs);
    /// Kadran: ibreyi kilit dilimine çevir; Dolum: basılı tut, sıvı yükselir, yeşil bantta bırak (taşarsa başarısız).
    /// Sonuç: 1 başarı, -1 başarısız (taştı), 0 vazgeçti (çarpı). Tek pencere açık olur; Update yalnız açıkken çalışır.
    /// </summary>
    public partial class KecePopUp : MonoBehaviour
    {
        public static bool Acik => etkin != null;
        static KecePopUp etkin;

        PopUpModu mod; Action<int> bitti; float hedefAci; Vector2 bant; Color sivi;
        RectTransform kok, panel, alan, makas, bantSerit, ibre, dolu, kapat;
        readonly List<RectTransform> kesikler = new();
        float ilerleme, sonSes, dolum, onceZaman; bool basili, kapaniyor, onceKilit; Vector2 kadranMerkez;
        const float Sol = -330f, Sag = 330f;

        /// Pencereyi açar. hedefAci: kadranda kilit diliminin açısı (derece, saat yönü, 0 = üst); bant: dolum hedef aralığı (0..1).
        /// ayar (isteğe bağlı, 2026-12-22): Kadran gizli hedef / radyo görünümü, Bant hedef görseli; verilmezse eski davranış.
        public static void Ac(PopUpModu mod, Action<int> bitti, float hedefAci = 135f, Vector2 bant = default, Color sivi = default, PopUpAyar ayar = null)
        {
            if (etkin != null) return;
            var g = new GameObject("KecePopUp", typeof(RectTransform));
            var p = g.AddComponent<KecePopUp>();
            if (ayar != null) { p.ayar = ayar; ayar.ek = null; }
            p.mod = mod; p.bitti = bitti; p.hedefAci = hedefAci; p.bant = bant == default ? new Vector2(0.75f, 0.9f) : bant;
            p.sivi = sivi == default ? new Color(0.98f, 0.62f, 0.22f) : sivi;
            etkin = p; p.Kur();
        }

        /// Dünya 2/3 pencereleri: ayrıntılı ayarla açar (kablo düzeni, frekans hedefi, sessiz fermuar...). Pencere sonuçta ayar.ek'e
        /// ayrıntı yazar (ör. TahtaCiz'de varılan hedef, Frekans'ta gizli kanal) ve bitti(sonuç) çağrılır.
        public static void Ac(PopUpModu mod, PopUpAyar ayar, Action<int> bitti)
        {
            if (etkin != null) return;
            var g = new GameObject("KecePopUp", typeof(RectTransform));
            var p = g.AddComponent<KecePopUp>();
            p.mod = mod; p.bitti = bitti; p.ayar = ayar ?? new PopUpAyar(); p.ayar.ek = null;
            p.hedefAci = 135f; p.bant = p.ayar.bant; p.sivi = new Color(0.98f, 0.62f, 0.22f);
            etkin = p; p.Kur();
        }

        void Kur()
        {
            onceZaman = Time.timeScale; Time.timeScale = 0f; onceKilit = Dokunma.Kilitli; Dokunma.Kilitli = true;
            kok = (RectTransform)transform; kok.SetParent(Mekanik.Katman, false);
            kok.anchorMin = Vector2.zero; kok.anchorMax = Vector2.one; kok.offsetMin = kok.offsetMax = Vector2.zero;
            // ayna (2026-12-27): küçük pencere ekranın altında, karartma hafif: dünyadaki ışık lekesi canlı görünsün
            bool kucuk = mod == PopUpModu.Ayna;
            var karart = Mekanik.Duz("Karartma", kok, Vector2.zero, new Color(0.12f, 0.08f, 0.05f, kucuk ? 0.12f : 0.55f));
            karart.anchorMin = Vector2.zero; karart.anchorMax = Vector2.one; karart.offsetMin = karart.offsetMax = Vector2.zero;
            panel = Mekanik.Kece("Panel", kok, kucuk ? new Vector2(880, 560) : new Vector2(880, 920), Mekanik.KeceKrem, 70);
            panel.anchoredPosition = kucuk ? new Vector2(0, ayar.kucukUstte ? 520 : -600) : new Vector2(0, 40);
            alan = Mekanik.Duz("Alan", panel, kucuk ? new Vector2(760, 380) : new Vector2(760, 620), new Color(0, 0, 0, 0)); alan.anchoredPosition = new Vector2(0, kucuk ? -60 : -40);
            kapat = Mekanik.Kece("Kapat", panel, new Vector2(110, 110), Mekanik.KeceKirmizi, 55);
            kapat.anchoredPosition = kucuk ? new Vector2(380, 230) : new Vector2(380, 410);
            Mekanik.Yazi("X", kapat, new Vector2(90, 90), Vector2.zero, 56, Color.white, "X");
            string baslik = mod switch
            {
                PopUpModu.Kes => Dil.T("popup.kes", "Kesikli çizgi boyunca parmağını kaydır!"),
                PopUpModu.Bant => Dil.T("popup.bant", "Bandı soldan sağa çek!"), // kap bulunamazsa eski düz bant; bulunursa BantBaslik değiştirir
                PopUpModu.Kadran => KadranBaslik(),
                PopUpModu.Vana => ayar.vanaKolu ? VanaKoluBaslik() : Dil.T("popup.vana", "Çarkı sola çevir, suyu aç!"),
                PopUpModu.Sil => Dil.T("popup.sil", "Peçeteyle lekeleri sil!"),
                PopUpModu.Pompa or PopUpModu.Fermuar or PopUpModu.Vida or PopUpModu.Kablo or PopUpModu.BuharSil or PopUpModu.TahtaCiz
                    or PopUpModu.Frekans or PopUpModu.DengeKule or PopUpModu.DengeLabirent => YeniBaslik(),
                PopUpModu.Salter or PopUpModu.Kurma or PopUpModu.Ayna or PopUpModu.CatiKapagi => ElIsBaslik(),
                _ => Dil.T("popup.dolum", "Basılı tut, yeşil çizgide bırak!"),
            };
            // başlık: keçe dikişinden ve kapat düğmesinden uzak, iç kenar boşluklu (2026-12-19 onay sayfası: ilk harf kesiliyordu)
            var bt = Mekanik.Yazi("Baslik", panel, new Vector2(640, 116), new Vector2(-38, kucuk ? 190 : 360), 50, Mekanik.KeceKahve, baslik);
            bt.margin = new Vector4(14, 4, 14, 4); bt.overflowMode = TMPro.TextOverflowModes.Overflow; baslikYazi = bt;
            switch (mod)
            {
                case PopUpModu.Kes: KesKur(); break;
                case PopUpModu.Bant: BantKur(); break;
                case PopUpModu.Kadran: KadranKur(); break;
                case PopUpModu.Vana: if (ayar.vanaKolu) VanaKoluKur(); else VanaKur(); break;
                case PopUpModu.Sil: SilKur(); break;
                case PopUpModu.Dolum: DolumKur(); break;
                case PopUpModu.Salter or PopUpModu.Kurma or PopUpModu.Ayna or PopUpModu.CatiKapagi: ElIsKur(); break;
                default: YeniKur(); break;
            }
            panel.localScale = Vector3.one * 0.6f;
            Tween.Scale(panel, Vector3.one, 0.3f, Ease.OutBack, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Kapak, 0.8f, 1.1f);
        }

        // ------------------------------------------------------------------ kur
        static float KesY(float x) => Mathf.Sin(x / 110f) * 70f;

        void KesKur()
        {
            // kırmızı kurdele (kalın) + üstünde beyaz kesik çizgi; makas başta solda
            for (float x = Sol; x <= Sag; x += 18f)
            {
                var r = Mekanik.Duz("Kurdele", alan, new Vector2(22, 34), Mekanik.KeceKirmizi); r.anchoredPosition = new Vector2(x, KesY(x));
                r.localEulerAngles = new Vector3(0, 0, Mathf.Atan(Mathf.Cos(x / 110f) * 70f / 110f) * Mathf.Rad2Deg);
            }
            for (float x = Sol; x <= Sag; x += 36f)
            {
                var r = Mekanik.Duz("Kesik", alan, new Vector2(20, 6), Color.white); r.anchoredPosition = new Vector2(x, KesY(x));
                r.localEulerAngles = new Vector3(0, 0, Mathf.Atan(Mathf.Cos(x / 110f) * 70f / 110f) * Mathf.Rad2Deg);
                kesikler.Add(r);
            }
            makas = MakasKur(alan); makas.anchoredPosition = new Vector2(Sol, KesY(Sol));
            ilerleme = Sol;
        }

        // Keçe çizimler (2026-12-16, kullanıcı seçimi: hepsi A): Araclar/Arayuz/popup_simge.py üretir, Resources/Popup'ta durur.
        // Çizim yoksa eski keçe parçalı çizime düşülür.
        static readonly Dictionary<string, Sprite> cizimler = new();
        static Sprite Cizim(string ad)
        {
            if (!cizimler.TryGetValue(ad, out var sp)) cizimler[ad] = sp = Resources.Load<Sprite>("Popup/" + ad);
            return sp;
        }

        static RectTransform Resim(string ad, Transform ust, Sprite sp, float boy)
        {
            var r = new GameObject(ad, typeof(RectTransform), typeof(UnityEngine.UI.Image)).GetComponent<RectTransform>();
            r.SetParent(ust, false); r.sizeDelta = new Vector2(boy, boy);
            var im = r.GetComponent<UnityEngine.UI.Image>(); im.sprite = sp; im.raycastTarget = false; im.preserveAspect = true;
            return r;
        }

        static RectTransform MakasKur(Transform ust)
        {
            if (Cizim("makas_A") is Sprite ma && Cizim("makas_B") is Sprite mb)
            {
                var m = Mekanik.Duz("Makas", ust, new Vector2(10, 10), new Color(0, 0, 0, 0));
                Resim("BicakA", m, ma, 270f); Resim("BicakB", m, mb, 270f); // vida merkezde: iki yarı vida çevresinde açılıp kapanır
                Resim("Vida", m, Cizim("makas_Vida"), 270f);
                return m;
            }
            var k = Mekanik.Duz("Makas", ust, new Vector2(10, 10), new Color(0, 0, 0, 0));
            var a = Mekanik.Duz("BicakA", k, new Vector2(120, 16), new Color(0.78f, 0.80f, 0.84f)); a.pivot = new Vector2(0, 0.5f);
            var b = Mekanik.Duz("BicakB", k, new Vector2(120, 16), new Color(0.70f, 0.72f, 0.76f)); b.pivot = new Vector2(0, 0.5f);
            var s1 = Mekanik.Kece("SapA", k, new Vector2(54, 54), new Color(0.95f, 0.45f, 0.25f), 27, false, false); s1.anchoredPosition = new Vector2(-40, 26);
            var s2 = Mekanik.Kece("SapB", k, new Vector2(54, 54), new Color(0.95f, 0.45f, 0.25f), 27, false, false); s2.anchoredPosition = new Vector2(-40, -26);
            Mekanik.Kece("Vida", k, new Vector2(20, 20), Mekanik.KeceKahve, 10, false, false);
            return k;
        }

        // Kadran gizli hedef ve radyo görünümü (2026-12-22, D2-5): gizliHedef'te hedef dilim işaretsizdir (ayar buğulu aynanın altından
        // öğrenilir); bırakılan dilim en yakın dilime oturur, yanlışsa kısa "tık-ret" ve pencere -1 ile kapanır (olay "tasti").
        // Kadranın dışına dokunmak ve çevirmeden dokunup bırakmak ayar seçmez. kadran=radyo: frekans çizgileri ve sayıları, kilit yok.
        bool kadranRadyo, kadranTuttu, kadranDondu; RectTransform[] kadranDilim;

        string KadranBaslik()
        {
            if (ayar.kadran == "zamanlayici") return Dil.T("popup.zamanlayici", "Kadranı sağa çevir, zamanlayıcıyı kur!");
            if (ayar.kadran == "saat") return Dil.F("popup.saat", "Yelkovanı daire çizerek çevir: saat {0} olsun!", ayar.saatHedef);
            if (ayar.kadran == "radyo")
                return ayar.gizliHedef ? Dil.T("popup.kadranRadyoGizli", "Radyoyu doğru istasyona çevir!") : Dil.T("popup.kadranRadyo", "Radyoyu yeşil istasyona çevir!");
            return ayar.gizliHedef ? Dil.T("popup.kadranGizli", "Kadranı doğru ayara çevir!") : Dil.T("popup.kadran", "Kadranı kilit simgesine çevir!");
        }

        void KadranKur()
        {
            if (ayar.kadran == "saat") { SaatKur(); return; }
            if (ayar.kadran == "zamanlayici") { ZamanlayiciKur(); return; }
            bool gizli = ayar.gizliHedef; kadranRadyo = ayar.kadran == "radyo";
            if (kadranRadyo) Dunya23Ses.Hazirla();
            var kt = Cizim("kadran_Tabla");
            var tabla = kt != null ? Mekanik.Duz("Tabla", alan, new Vector2(520, 520), new Color(0, 0, 0, 0))
                                   : Mekanik.Kece("Tabla", alan, new Vector2(520, 520), kadranRadyo ? new Color(0.90f, 0.80f, 0.60f) : new Color(0.88f, 0.88f, 0.86f), 260);
            if (kt != null)
            {
                var tr = Resim("Resim", tabla, kt, 605f); tr.SetAsFirstSibling();
                if (kadranRadyo) tr.GetComponent<UnityEngine.UI.Image>().color = new Color(0.96f, 0.87f, 0.68f); // radyo: sıcak kehribar tabla
            }
            tabla.anchoredPosition = new Vector2(0, -30);
            kadranMerkez = tabla.anchoredPosition;
            if (kadranRadyo) RadyoCizgileri(tabla);
            string[] etiket = kadranRadyo ? new[] { "88", "91", "94", "97", "100", "103", "106", "108" } // radyo: frekans sayıları
                : new[] { "30°", "40°", "60°", "90°", "80°", "20°", "50°", "70°" }; // yalnız rakam: fontta ★ ~ ↺ yok (kare çıkıyordu)
            kadranDilim = new RectTransform[8];
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                bool kilit = !gizli && Mathf.Abs(Mathf.DeltaAngle(a, hedefAci)) < 1f;
                var zemin = kilit ? Mekanik.KeceYesil : kadranRadyo ? new Color(0.98f, 0.93f, 0.80f) : Mekanik.KeceKrem;
                var d = Mekanik.Kece("Dilim", tabla, new Vector2(kilit ? 120 : 92, kilit ? 120 : 92), zemin, 60, kilit, false);
                d.anchoredPosition = yon * 200f; kadranDilim[i] = d;
                if (kilit && !kadranRadyo) KilitSimge(d);
                else Mekanik.Yazi("Etiket", d, new Vector2(84, 60), Vector2.zero, 30, kilit ? Color.white : Mekanik.KeceKahve, etiket[i]);
            }
            if (Cizim("kadran_Dugme") is Sprite kd) ibre = Resim("Ibre", tabla, kd, 560f); // düğmenin çizgisi ibre: düğme döner
            else
            {
                ibre = Mekanik.Duz("Ibre", tabla, new Vector2(26, 150), Mekanik.KeceKirmizi); ibre.pivot = new Vector2(0.5f, 0f);
                Mekanik.Kece("Gobek", tabla, new Vector2(90, 90), Mekanik.KeceKahve, 45);
            }
            hedefAci = Mathf.Repeat(Mathf.Round(hedefAci / 45f) * 45f, 360f);
            ilerleme = 0f; ibre.localEulerAngles = Vector3.zero;
        }

        /// Radyo kadranı: dilim halkasının içinde frekans çizgileri (her 7,5°; dilim hizasında uzun, aralarda orta ve kısa).
        static void RadyoCizgileri(Transform tabla)
        {
            var renk = new Color(0.36f, 0.26f, 0.18f, 0.85f);
            for (int i = 0; i < 48; i++)
            {
                float a = i * 7.5f; bool uzun = i % 6 == 0, orta = i % 3 == 0;
                float boy = uzun ? 26f : orta ? 18f : 11f;
                var c = Mekanik.Duz("Cizgi", tabla, new Vector2(uzun ? 6f : 4f, boy), renk);
                c.anchoredPosition = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad)) * (126f + boy * 0.5f);
                c.localEulerAngles = new Vector3(0, 0, -a);
            }
        }

        static void KilitSimge(Transform ust)
        {
            var halka = Mekanik.Kece("Halka", ust, new Vector2(50, 54), new Color(0.3f, 0.3f, 0.3f), 25, false, false); halka.anchoredPosition = new Vector2(0, 16);
            var ic = Mekanik.Kece("Ic", halka, new Vector2(28, 30), Mekanik.KeceYesil, 14, false, false); ic.anchoredPosition = new Vector2(0, 2);
            var g = Mekanik.Kece("Govde", ust, new Vector2(66, 50), Mekanik.KeceSari, 10, false, false); g.anchoredPosition = new Vector2(0, -14);
        }

        void DolumKur()
        {
            var bardak = Mekanik.Kece("Bardak", alan, new Vector2(300, 460), new Color(0.80f, 0.92f, 0.96f, 0.9f), 30); bardak.anchoredPosition = new Vector2(-140, -60);
            dolu = Mekanik.Duz("Sivi", bardak, new Vector2(260, 0), sivi); dolu.anchorMin = dolu.anchorMax = new Vector2(0.5f, 0f);
            dolu.pivot = new Vector2(0.5f, 0f); dolu.anchoredPosition = new Vector2(0, 20);
            foreach (float s in new[] { bant.x, bant.y })
            {
                var c = Mekanik.Duz("Cizgi", bardak, new Vector2(300, 8), Mekanik.KeceYesil); c.anchorMin = c.anchorMax = new Vector2(0.5f, 0f);
                c.anchoredPosition = new Vector2(0, 20 + s * 420f);
            }
            var hedef = Mekanik.Duz("Hedef", bardak, new Vector2(300, (bant.y - bant.x) * 420f), new Color(0.45f, 0.75f, 0.42f, 0.25f));
            hedef.anchorMin = hedef.anchorMax = new Vector2(0.5f, 0f); hedef.pivot = new Vector2(0.5f, 0f); hedef.anchoredPosition = new Vector2(0, 20 + bant.x * 420f);
            if (Cizim("surahi_Surahi") is Sprite su)
            {
                // sürahi: basılı tutunca bardağa doğru eğilir (Doldur), bırakınca doğrulur; altında BAS yazısı
                makas = Resim("Surahi", alan, su, 400f); makas.anchoredPosition = new Vector2(200, 0); makas.pivot = new Vector2(0.4f, 0.3f);
                var by = Mekanik.Kece("Bas", alan, new Vector2(170, 76), Mekanik.KeceKirmizi, 38); by.anchoredPosition = new Vector2(200, -230);
                Mekanik.Yazi("Yazi", by, new Vector2(150, 70), Vector2.zero, 40, Color.white, Dil.T("popup.bas", "BAS"));
            }
            else
            {
                makas = Mekanik.Kece("Mandal", alan, new Vector2(220, 220), Mekanik.KeceKirmizi, 110); makas.anchoredPosition = new Vector2(220, -60);
                Mekanik.Yazi("Bas", makas, new Vector2(190, 100), Vector2.zero, 44, Color.white, Dil.T("popup.bas", "BAS"));
            }
        }

        // ---- Vana (2026-12-15, Seviye 9 musluk): kırmızı çark parmakla sola (saat yönünün tersine) çevrilir; çevrildikçe yanda su
        // yükselir, bir buçuk turda musluk açılır. Sağa çevirmek geri kapatır (ilerleme düşer). Her 45°'de tık; su sesi gittikçe artar.
        const float VanaTur = 540f;
        float vanaOnceki = float.NaN;

        void VanaKur()
        {
            var tabla = Mekanik.Duz("Tabla", alan, new Vector2(10, 10), new Color(0, 0, 0, 0)); tabla.anchoredPosition = new Vector2(-90, -40);
            kadranMerkez = tabla.anchoredPosition;
            // dönüş yönü: çarkın üstünde tepeden sola doğru noktalı yay, ucunda ok başı (saat yönünün tersi)
            const float R = 290f;
            for (int i = 0; i < 6; i++)
            {
                float a = 20f - i * 16f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var o = Mekanik.Kece("Ok", tabla, Vector2.one * (22f + i * 3f), Mekanik.KeceSari, 14f, false, false); o.anchoredPosition = yon * R;
            }
            {
                float a = 20f - 6 * 16f - 2f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var ucu = Mekanik.Duz("OkUcu", tabla, new Vector2(4, 4), new Color(0, 0, 0, 0)); ucu.anchoredPosition = yon * R;
                var teg = new Vector2(-Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)); // saat yönünün tersi
                ucu.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(teg.y, teg.x) * Mathf.Rad2Deg);
                foreach (float k in new[] { 145f, -145f })
                {
                    var c = Mekanik.Duz("Kanat", ucu, new Vector2(64, 22), Mekanik.KeceSari); c.pivot = new Vector2(0f, 0.5f); c.anchoredPosition = Vector2.zero; c.localEulerAngles = new Vector3(0, 0, k);
                }
            }
            ibre = Mekanik.Duz("Cark", tabla, new Vector2(10, 10), new Color(0, 0, 0, 0));
            if (Cizim("vana_Cark") is Sprite vc) Resim("Resim", ibre, vc, 500f);
            else
            {
                Mekanik.Kece("Halka", ibre, new Vector2(470, 470), Mekanik.KeceKirmizi, 235);
                Mekanik.Kece("Ic", ibre, new Vector2(370, 370), Mekanik.KeceKrem, 185, false, false);
                for (int i = 0; i < 12; i++)
                {
                    float a = i * 30f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                    var t = Mekanik.Kece("Tirtik", ibre, new Vector2(46, 46), Mekanik.KeceKirmizi * 0.92f, 23, false, false); t.anchoredPosition = yon * 232f;
                }
                for (int i = 0; i < 2; i++)
                {
                    var kol = Mekanik.Duz("Kol", ibre, new Vector2(40, 380), Mekanik.KeceKirmizi); kol.localEulerAngles = new Vector3(0, 0, 45f + i * 90f);
                }
                Mekanik.Kece("Gobek", ibre, new Vector2(120, 120), new Color(0.72f, 0.72f, 0.74f), 60);
                Mekanik.Kece("Somun", ibre, new Vector2(54, 54), new Color(0.55f, 0.55f, 0.58f), 12, false, false);
            }
            // su göstergesi: sağda damla biçimli değil, keçe hazne; çevirdikçe mavi su yükselir
            var hazne = Mekanik.Kece("Hazne", alan, new Vector2(150, 460), new Color(0.84f, 0.92f, 0.96f), 40); hazne.anchoredPosition = new Vector2(275, -40);
            dolu = Mekanik.Duz("Su", hazne, new Vector2(110, 0), new Color(0.36f, 0.62f, 0.85f)); dolu.anchorMin = dolu.anchorMax = new Vector2(0.5f, 0f);
            dolu.pivot = new Vector2(0.5f, 0f); dolu.anchoredPosition = new Vector2(0, 20);
            ilerleme = 0f; vanaOnceki = float.NaN;
        }

        void VanaCevir(Vector2 y)
        {
            var d = y - kadranMerkez; if (d.magnitude < 50f) { vanaOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; // saat yönü artı
            if (float.IsNaN(vanaOnceki)) { vanaOnceki = a; return; }
            float fark = -Mathf.DeltaAngle(vanaOnceki, a); // sola (saat yönünün tersi) artı
            vanaOnceki = a;
            float eski = ilerleme;
            ilerleme = Mathf.Clamp(ilerleme + fark, 0f, VanaTur);
            ibre.localEulerAngles = new Vector3(0, 0, ilerleme);
            dolu.sizeDelta = new Vector2(110, ilerleme / VanaTur * 420f);
            if (Mathf.FloorToInt(ilerleme / 45f) != Mathf.FloorToInt(eski / 45f))
            {
                Ses.Cal(Ses.Tur.Tik, 0.6f, 0.9f + ilerleme / VanaTur * 0.5f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                if (ilerleme > eski && ilerleme > 90f) Ses.Cal(Ses.Tur.Sur, 0.2f + ilerleme / VanaTur * 0.4f, 0.7f + ilerleme / VanaTur * 0.4f);
            }
            if (ilerleme >= VanaTur - 1f) { basili = false; Basardi(); }
        }

        // ------------------------------------------------------------------ giriş
        void Update()
        {
            if (kapaniyor) return;
            if (Time.timeScale != 0f) Time.timeScale = 0f; // başka bir şey zamanı açtıysa pencere açıkken yine durur
            var p = Pointer.current; if (p == null) return;
            Vector2 y = Mekanik.Yerel(p.position.ReadValue()) - panel.anchoredPosition - alan.anchoredPosition;
            if (p.press.wasPressedThisFrame)
            {
                if ((y - (kapat.anchoredPosition - alan.anchoredPosition)).magnitude < 80f) { Kapat(0); return; }
                basili = true; vanaOnceki = float.NaN; silSon = y;
                if (saatKip) saatOnceki = float.NaN;
                if (zamanKip) zamanOnceki = float.NaN;
                if (ElIsMi) ElIsBasti(y);
                if (vanaKolKip) VanaKoluBasti();
                if (mod == PopUpModu.Kadran) { kadranTuttu = (y - kadranMerkez).magnitude < 300f; kadranDondu = false; }
                if (YeniModMu) YeniBasti(y);
                if (mod == PopUpModu.Bant) BantBasti(y);
            }
            if (p.press.wasReleasedThisFrame) { basili = false; if (mendil != null) mendil.gameObject.SetActive(false); Birakti(y); return; }
            if (YeniModMu) { YeniKare(y, basili); return; }
            if (ElIsMi) { ElIsKare(y); return; }
            if (mod == PopUpModu.Bant) BantKare();
            if (vanaKolKip) VanaKoluKare();
            if (!basili) return;
            switch (mod)
            {
                case PopUpModu.Kes: Kes(y); break;
                case PopUpModu.Bant: Bantla(y); break;
                case PopUpModu.Kadran: if (saatKip) SaatCevir(y); else if (zamanKip) ZamanCevir(y); else Cevir(y); break;
                case PopUpModu.Vana: if (vanaKolKip) VanaKoluCevir(y); else VanaCevir(y); break;
                case PopUpModu.Sil: Sil(y); break;
                default: Doldur(); break;
            }
        }

        // ------------------------------------------------------------------ yüz silme (Seviye 15, 2026-12-15)
        // Çocuğun yüzü (keçe): saç, gözler, yanaklar, gülen ağız; ağzın çevresinde çikolata lekeleri. Parmak peçeteyi sürür,
        // altında kalan leke sürtüldükçe solar; hepsi gidince başarı. Ses ve hafif titreşim sürtünmeyle.
        readonly List<UnityEngine.UI.Graphic> lekeler = new(); readonly List<float> kir = new();
        RectTransform mendil; Vector2 silSon;

        // Telefon testi 2026-12-16: keçe çizim yerine çocuğun kendi modelinin kafası gösterilir (bir kez çekilen yakın görüntü;
        // oyun bu sırada durduğundan her kare çizilmez). Model bulunamazsa eski keçe yüz çizilir.
        // Telefon testi 2026-12-16 (2. tur, kullanıcı isteği): odada çocuğun yüzünün önüne canlı bir kamera konur, görüntüsü pencerede
        // 3B oynar; çikolata lekeleri yüzün yüzeyine yapışık küçük 3B lekelerdir (kafa kemiğine bağlı), peçeteyle sürtüldükçe
        // küçülüp kaybolur. Kafa kemiği eksenleri modelde döndürülmüş: yüz yönü kemiğin +Y'si, tepe -X'i (ölçüldü).
        public static float YuzMesafe = 0.7f, YuzFov = 30f, YuzYukari = 0.045f, AgizYukari = -0.005f, AgizIleri = 0.09f;
        const float EkranG = 660f, EkranY = 500f; // omuzlardan yukarısı: dikdörtgen canlı görüntü (2026-12-16: daire istenmedi)
        Camera yuzKam; RenderTexture yuzRT; Light yuzIsik; RectTransform yuzKok; GameObject gizliBalon; Animator yuzAn; AnimatorUpdateMode yuzAnMod;
        readonly List<Transform> leke3B = new(); readonly List<Vector3> lekeOlcek = new();
        static Mesh lekeMesh; static Material lekeMat;

        static Sprite daire;
        static Sprite Daire()
        {
            if (daire != null) return daire;
            const int n = 128; var t = new Texture2D(n, n, TextureFormat.Alpha8, false) { wrapMode = TextureWrapMode.Clamp };
            var p = new Color32[n * n]; float r = n * 0.5f - 1f;
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                { float d = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude; p[y * n + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d + 0.5f) * 255)); }
            t.SetPixels32(p); t.Apply(false, true);
            return daire = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
        }

        /// Çikolata lekesi: basık, kenarı düzensiz yumru (disk değil; birim boy, yerel +z yüzeyden dışarı).
        static Mesh LekeMesh()
        {
            if (lekeMesh != null) return lekeMesh;
            const int halka = 10, kat = 4; var v = new List<Vector3>(); var tr = new List<int>();
            v.Add(new Vector3(0, 0, 1f));
            for (int k = 1; k <= kat; k++)
                for (int i = 0; i < halka; i++)
                {
                    float a = i * Mathf.PI * 2f / halka, e = k / (float)kat * Mathf.PI * 0.5f;
                    float r = Mathf.Sin(e) * (0.85f + 0.3f * Mathf.PerlinNoise(i * 0.7f, k * 0.5f)), z = Mathf.Cos(e);
                    v.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, z));
                }
            for (int i = 0; i < halka; i++) { tr.Add(0); tr.Add(1 + i); tr.Add(1 + (i + 1) % halka); }
            for (int k = 0; k < kat - 1; k++)
                for (int i = 0; i < halka; i++)
                {
                    int a0 = 1 + k * halka + i, a1 = 1 + k * halka + (i + 1) % halka, b0 = a0 + halka, b1 = a1 + halka;
                    tr.Add(a0); tr.Add(b0); tr.Add(b1); tr.Add(a0); tr.Add(b1); tr.Add(a1);
                }
            lekeMesh = new Mesh { name = "CikolataLeke" }; lekeMesh.SetVertices(v); lekeMesh.SetTriangles(tr, 0); lekeMesh.RecalculateNormals(); lekeMesh.RecalculateBounds();
            return lekeMesh;
        }

        bool YuzFotoKur(RectTransform yuz, out Vector2 agiz)
        {
            agiz = new Vector2(0, -100);
            var c = BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.cocuk != null ? BolumYoneticisi.Etkin.cocuk : FindFirstObjectByType<Cocuk>();
            if (c == null) return false;
            var an = c.GetComponentInChildren<Animator>();
            var bas = an != null && an.isHuman ? an.GetBoneTransform(HumanBodyBones.Head) : null; if (bas == null) return false;
            var smr = c.GetComponentInChildren<SkinnedMeshRenderer>(); if (smr == null) return false;
            float o = c.transform.lossyScale.y;
            // kamera çocuğun tam karşısında: gövdenin baktığı yön (yatay), dik duran kamera (kafa eğik olsa da)
            Vector3 yon = Vector3.ProjectOnPlane(an.transform.forward, Vector3.up).normalized, tepe = Vector3.up;
            if (yon.sqrMagnitude < 0.01f) yon = Vector3.ProjectOnPlane(bas.up, Vector3.up).normalized;
            var merkez = bas.position + tepe * (YuzYukari * o);
            // canlı kamera: yüzün önünde, kafanın eksenine hizalı; yakın düzlem araya giren eşyayı keser
            yuzRT = new RenderTexture(792, 600, 16, RenderTextureFormat.ARGB32); yuzRT.Create();
            yuzKam = new GameObject("YuzKamerasi").AddComponent<Camera>();
            yuzKam.targetTexture = yuzRT; yuzKam.fieldOfView = YuzFov; yuzKam.nearClipPlane = 0.25f * o; yuzKam.farClipPlane = 8f;
            yuzKam.transform.SetPositionAndRotation(merkez + yon * (YuzMesafe * o), Quaternion.LookRotation(-yon, tepe));
            yuzKam.depth = -50;
            // yüz ışığı (yalnız pencere açıkken): oda loş olsa da yüz seçilsin
            yuzIsik = new GameObject("YuzIsigi").AddComponent<Light>(); yuzIsik.type = LightType.Point; yuzIsik.range = 1.8f * o; yuzIsik.intensity = 1.2f;
            yuzIsik.color = new Color(1f, 0.93f, 0.85f); yuzIsik.shadows = LightShadows.None;
            yuzIsik.transform.position = yuzKam.transform.position + tepe * (0.2f * o);
            var v = yuzKam.WorldToViewportPoint(bas.position - bas.right * (AgizYukari * o) + bas.up * (AgizIleri * o));
            agiz = new Vector2((v.x - 0.5f) * EkranG, (v.y - 0.5f) * EkranY);

            // çikolata lekeleri: yüzün o anki biçimi bir kez ışın çarpıştırıcısına çevrilir, ağzın çevresindeki noktalara ışın atılır;
            // leke çarptığı yüzeye yapışır, kafa kemiğine bağlanır (kafa oynasa da yüzde kalır)
            var bm = new Mesh(); smr.BakeMesh(bm, true);
            var cgo = new GameObject("YuzCarpisma"); cgo.transform.SetPositionAndRotation(smr.transform.position, smr.transform.rotation);
            var mc = cgo.AddComponent<MeshCollider>(); mc.sharedMesh = bm;
            if (lekeMat == null)
            {
                lekeMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Cikolata" };
                lekeMat.SetColor("_BaseColor", new Color(0.30f, 0.16f, 0.08f)); lekeMat.SetFloat("_Smoothness", 0.35f);
            }
            const float PikselM = 0.00052f; // leke ölçülerinin birimi: eski yakın çekimde bir görüntü pikseli ≈ 0,52 mm
            // ağız köşeleri, alt dudak, yanaklar, üst dudak (görüntü pikseli, ağza göre); ağızdan uzağa (boyun, giysi) düşen atlanır
            Vector4[] l = { new(-55, 0, 60, 40), new(58, -8, 66, 44), new(0, -42, 54, 34), new(-95, 25, 44, 30), new(100, 18, 50, 34), new(25, 30, 38, 26), new(-30, -35, 44, 30), new(80, -40, 32, 22) };
            var agizD = bas.position - bas.right * (AgizYukari * o) + bas.up * (AgizIleri * o);
            // mobil test 3 (2026-12-22): leke yüz dokusunda (doku katmanı, KecePopUp.Leke); kurulamazsa eski 3B lekeler
            bool katVar = LekeKatKur(smr, mc, bm, agizD, l, PikselM, o);
            for (int i = 0; i < l.Length && !katVar; i++)
            {
                var hedef = agizD + (yuzKam.transform.right * l[i].x + yuzKam.transform.up * l[i].y) * (PikselM * o);
                var ray = new Ray(yuzKam.transform.position, (hedef - yuzKam.transform.position).normalized);
                if (!mc.Raycast(ray, out var hit, 3f) || (hit.point - agizD).magnitude > 0.075f * o) continue;
                var t = new GameObject("Cikolata").transform;
                t.SetPositionAndRotation(hit.point + hit.normal * 0.001f, Quaternion.LookRotation(hit.normal) * Quaternion.Euler(0, 0, i * 47f));
                t.SetParent(bas, true);
                var olc = new Vector3(l[i].z * PikselM * 0.5f * o, l[i].w * PikselM * 0.5f * o, 0.004f * o);
                t.localScale = Vector3.one; t.localScale = new Vector3(olc.x / t.lossyScale.x, olc.y / t.lossyScale.y, olc.z / t.lossyScale.z);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh = LekeMesh();
                var mr = t.gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = lekeMat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                leke3B.Add(t); lekeOlcek.Add(t.localScale); kir.Add(1f);
            }
            if (!katVar) { Destroy(cgo); Destroy(bm); }
            if (leke3B.Count == 0 && !katVar) { YuzTemizle(); return false; }

            // pencere: keçe çerçevenin içinde dikdörtgen canlı görüntü
            var mk = new GameObject("YuzEkran", typeof(RectTransform), typeof(UnityEngine.UI.RectMask2D)).GetComponent<RectTransform>();
            mk.SetParent(yuz, false); mk.sizeDelta = new Vector2(EkranG, EkranY); mk.anchoredPosition = Vector2.zero;
            var dk = yuz.Find("Dikis"); if (dk != null) dk.SetAsLastSibling(); // dikiş görüntünün üstünde
            var ri = new GameObject("YuzFoto", typeof(RectTransform), typeof(UnityEngine.UI.RawImage)).GetComponent<RectTransform>();
            ri.SetParent(mk, false); ri.sizeDelta = new Vector2(EkranG, EkranY); ri.anchoredPosition = Vector2.zero; ri.localScale = Vector3.one;
            var rim = ri.GetComponent<UnityEngine.UI.RawImage>(); rim.texture = yuzRT; rim.raycastTarget = false;
            yuzKok = yuz;
            // oyun durmuşken de çocuk canlı kalsın: animasyonu gerçek zamanla işler (nefes, bakınma); kapanınca geri alınır
            yuzAn = an; yuzAnMod = an.updateMode; an.updateMode = AnimatorUpdateMode.UnscaledTime;
            // çocuğun düşünce balonu pencerenin üstüne binmesin
            var bl = FindFirstObjectByType<KamerayaBak>();
            if (bl != null && bl.gameObject.activeSelf) { gizliBalon = bl.gameObject; gizliBalon.SetActive(false); }
            return true;
        }

        /// Kamera, ışık, doku ve kalan lekeler kaldırılır (pencere kapanınca; leke yeniden açılışta yeniden konur).
        void YuzTemizle()
        {
            if (yuzKam != null) Destroy(yuzKam.gameObject);
            if (yuzIsik != null) Destroy(yuzIsik.gameObject);
            if (yuzRT != null) { yuzRT.Release(); Destroy(yuzRT); }
            foreach (var t in leke3B) if (t != null) Destroy(t.gameObject);
            LekeTemizle();
            leke3B.Clear(); lekeOlcek.Clear(); yuzKam = null; yuzIsik = null; yuzRT = null;
            if (gizliBalon != null) { gizliBalon.SetActive(true); gizliBalon = null; }
            if (yuzAn != null) { yuzAn.updateMode = yuzAnMod; yuzAn = null; }
        }

        void SilKur()
        {
            Color ten = new(0.96f, 0.80f, 0.66f), sac = new(0.30f, 0.20f, 0.14f), koyu = new(0.22f, 0.15f, 0.11f);
            Vector2 ag = new(0, -100);
            var cerceve = Mekanik.Kece("YuzCerceve", alan, new Vector2(EkranG + 24f, EkranY + 24f), new Color(0.36f, 0.27f, 0.20f), 30, true, true);
            cerceve.anchoredPosition = new Vector2(0, -40);
            if (YuzFotoKur(cerceve, out ag))
            {
                mendil = Mekanik.Kece("Mendil", alan, new Vector2(130, 120), Color.white, 26, true, true);
                mendil.localEulerAngles = new Vector3(0, 0, -12f); mendil.gameObject.SetActive(false);
                return;
            }
            Destroy(cerceve.gameObject);
            var yuz = Mekanik.Kece("Yuz", alan, new Vector2(450, 450), ten, 225, false, true); yuz.anchoredPosition = new Vector2(0, -50);
            {
                var s = Mekanik.Kece("Sac", alan, new Vector2(500, 330), sac, 165, false, false); s.anchoredPosition = new Vector2(0, 60); s.SetAsFirstSibling();
                var perc = Mekanik.Kece("Perçem", alan, new Vector2(300, 90), sac, 45, false, false); perc.anchoredPosition = new Vector2(-30, 150); perc.localEulerAngles = new Vector3(0, 0, 8f);
                for (int i = -1; i <= 1; i += 2)
                {
                    var g = Mekanik.Kece("Goz", yuz, new Vector2(56, 68), koyu, 30, false, false); g.anchoredPosition = new Vector2(i * 88, 50);
                    var p = Mekanik.Kece("Parilti", g, new Vector2(18, 18), Color.white, 9, false, false); p.anchoredPosition = new Vector2(9, 14);
                    var y = Mekanik.Kece("Yanak", yuz, new Vector2(84, 52), new Color(0.95f, 0.55f, 0.52f, 0.55f), 26, false, false); y.anchoredPosition = new Vector2(i * 140, -40);
                }
                var agiz = Mekanik.Kece("Agiz", yuz, new Vector2(150, 74), new Color(0.62f, 0.20f, 0.20f), 37, false, false); agiz.anchoredPosition = new Vector2(0, -100);
                var dil = Mekanik.Kece("Dil", agiz, new Vector2(80, 34), new Color(0.92f, 0.45f, 0.45f), 17, false, false); dil.anchoredPosition = new Vector2(0, -14);
            }
            if (leke3B.Count > 0 || lekeKat != null)
            {
                mendil = Mekanik.Kece("Mendil", alan, new Vector2(130, 120), Color.white, 26, true, true);
                mendil.localEulerAngles = new Vector3(0, 0, -12f); mendil.gameObject.SetActive(false);
                return;
            }
            Vector2 kay = ag - new Vector2(0, -100); // lekeler ağzın çevresine (keçe yüzde ağız (0,-100))
            // çikolata lekeleri: ağzın çevresinde, düzensiz boy ve açı
            Vector4[] l = { new(-95, -95, 70, 46), new(88, -118, 78, 52), new(0, -165, 62, 40), new(-150, -40, 48, 34), new(150, -70, 54, 38), new(40, -60, 42, 30), new(-45, -170, 50, 34), new(120, -170, 36, 26) };
            for (int i = 0; i < l.Length; i++)
            {
                var k = Mekanik.Kece("Leke", yuz, new Vector2(l[i].z, l[i].w), new Color(0.38f, 0.22f, 0.12f, 0.95f), l[i].w * 0.5f, false, false);
                k.anchoredPosition = new Vector2(l[i].x, l[i].y) + kay; k.localEulerAngles = new Vector3(0, 0, i * 37f % 90f - 45f);
                var g = k.GetComponent<Kece>().Govde; if (g != null) { lekeler.Add(g); kir.Add(1f); }
            }
            mendil = Mekanik.Kece("Mendil", alan, new Vector2(130, 120), Color.white, 26, true, true);
            mendil.localEulerAngles = new Vector3(0, 0, -12f); mendil.gameObject.SetActive(false);
        }

        void Sil(Vector2 y)
        {
            if (!mendil.gameObject.activeSelf) mendil.gameObject.SetActive(true);
            mendil.anchoredPosition = y + new Vector2(0, 30);
            float yol = (y - silSon).magnitude; silSon = y;
            if (yol < 1.5f) return;
            bool silindi = false; int kalan = 0;
            if (lekeKat != null && yuzKam != null)
            {
                silindi = LekeSil(y, yol);
                float t4 = Time.unscaledTime;
                if (silindi && t4 - sonSes > 0.12f) { sonSes = t4; Ses.Cal(Ses.Tur.Sur, 0.35f, 1.5f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
                if (LekeBitti()) { mendil.gameObject.SetActive(false); Ses.Cal(Ses.Tur.Isilti, 0.5f, 1.4f); Basardi(); }
                return;
            }
            if (leke3B.Count > 0 && yuzKam != null)
            {
                for (int i = 0; i < leke3B.Count; i++)
                {
                    if (kir[i] <= 0f || leke3B[i] == null) continue;
                    var vp = yuzKam.WorldToViewportPoint(leke3B[i].position);
                    var ui = yuzKok.anchoredPosition + new Vector2((vp.x - 0.5f) * EkranG, (vp.y - 0.5f) * EkranY);
                    if ((ui - y).magnitude < 85f)
                    {
                        kir[i] = Mathf.Max(0f, kir[i] - yol * 0.0045f); silindi = true;
                        leke3B[i].localScale = Vector3.Scale(lekeOlcek[i], new Vector3(0.3f + 0.7f * kir[i], 0.3f + 0.7f * kir[i], kir[i]));
                        if (kir[i] <= 0.06f) { kir[i] = 0f; leke3B[i].gameObject.SetActive(false); Ses.Cal(Ses.Tur.Isilti, 0.4f, 1.4f); }
                    }
                    if (kir[i] > 0f) kalan++;
                }
                float t3 = Time.unscaledTime;
                if (silindi && t3 - sonSes > 0.12f) { sonSes = t3; Ses.Cal(Ses.Tur.Sur, 0.35f, 1.5f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
                if (kalan == 0) { mendil.gameObject.SetActive(false); Basardi(); }
                return;
            }
            var yuzYer = lekeler.Count > 0 ? ((RectTransform)lekeler[0].transform.parent.parent).anchoredPosition : Vector2.zero;
            for (int i = 0; i < lekeler.Count; i++)
            {
                if (kir[i] <= 0f) continue;
                var r = (RectTransform)lekeler[i].transform.parent;
                if ((r.anchoredPosition + yuzYer - y).magnitude < 70f + r.sizeDelta.x * 0.5f)
                {
                    kir[i] = Mathf.Max(0f, kir[i] - yol * 0.0045f); silindi = true;
                    var c = lekeler[i].color; c.a = 0.95f * kir[i]; lekeler[i].color = c;
                    if (kir[i] <= 0.06f) { kir[i] = 0f; r.gameObject.SetActive(false); Ses.Cal(Ses.Tur.Isilti, 0.4f, 1.4f); }
                }
                if (kir[i] > 0f) kalan++;
            }
            float t = Time.unscaledTime;
            if (silindi && t - sonSes > 0.12f) { sonSes = t; Ses.Cal(Ses.Tur.Sur, 0.35f, 1.5f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.3f); }
            if (kalan == 0) { mendil.gameObject.SetActive(false); Basardi(); }
        }

        void Kes(Vector2 y)
        {
            float t = Time.unscaledTime;
            makas.GetChild(0).localEulerAngles = new Vector3(0, 0, 14f * Mathf.Abs(Mathf.Sin(t * 14f)));
            makas.GetChild(1).localEulerAngles = new Vector3(0, 0, -14f * Mathf.Abs(Mathf.Sin(t * 14f)));
            if (y.x <= ilerleme || y.x > ilerleme + 140f || Mathf.Abs(y.y - KesY(y.x)) > 80f) return;
            ilerleme = Mathf.Min(y.x, Sag);
            makas.anchoredPosition = new Vector2(ilerleme, KesY(ilerleme));
            foreach (var k in kesikler) if (k.anchoredPosition.x < ilerleme) k.GetComponent<UnityEngine.UI.Image>().color = new Color(1, 1, 1, 0.15f);
            if (t - sonSes > 0.09f) { sonSes = t; Ses.Cal(Ses.Tur.Tik, 0.7f, 1.5f + UnityEngine.Random.Range(-0.1f, 0.1f)); Titresim.Cal(Titresim.Tur.Hafif, 0.6f); }
            if (ilerleme >= Sag - 4f) Basardi();
        }

        void Cevir(Vector2 y)
        {
            if (ayar.gizliHedef && !kadranTuttu) return; // gizli hedefte kadranın dışına dokunmak ayar seçmez
            var d = y - kadranMerkez; if (d.magnitude < 40f) return;
            float a = Mathf.Repeat(Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg, 360f);
            float onceki = ilerleme; ilerleme = a; kadranDondu = true;
            ibre.localEulerAngles = new Vector3(0, 0, -a);
            if (Mathf.FloorToInt(a / 45f) != Mathf.FloorToInt(onceki / 45f))
            {
                Ses.Cal(Ses.Tur.Tik, 0.6f, 1.1f); Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
                if (kadranRadyo) Dunya23Ses.Cal("radyo_parazit", Ses.Tur.Sur, 0.22f, 0.9f + UnityEngine.Random.Range(0f, 0.3f)); // istasyonlar arası cızırtı
            }
        }

        // ------------------------------------------------------------------ duvar saati (Seviye 34, 2026-12-27)
        // Kullanıcı isteği: saat kendiliğinden dönmesin, oyuncu kendisi çevirsin. Keçe saat kadranı: 12 rakam, hedef rakam yeşil.
        // Parmak yelkovanı daire çizerek döndürür (vana gibi birikimli açı; iki yöne), akrep yelkovanın 1/12'si kadar döner. Her
        // 5 dakikada tık + hafif titreşim, her saat başında tok tık. Hedef saate ±8° gelince kollar yerine oturur ve başarı; parmak
        // ±30° içinde kalkarsa yine oturur, uzaktaysa yelkovan hafifçe sallanır (yerinde kalır).
        bool saatKip; float saatOnceki = float.NaN, saatHedefAci; RectTransform akrepR;

        void SaatKur()
        {
            saatKip = true;
            var tabla = Mekanik.Kece("Tabla", alan, new Vector2(540, 540), new Color(0.93f, 0.89f, 0.80f), 270);
            tabla.anchoredPosition = new Vector2(0, -30); kadranMerkez = tabla.anchoredPosition;
            int bas = Mathf.Clamp(ayar.saatBas, 1, 12), hedef = Mathf.Clamp(ayar.saatHedef, 1, 12);
            for (int i = 0; i < 60; i++)
            {
                if (i % 5 == 0) continue;
                float a = i * 6f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                var c = Mekanik.Duz("Dakika", tabla, new Vector2(5, 14), new Color(0.45f, 0.36f, 0.28f, 0.55f));
                c.anchoredPosition = yon * 238f; c.localEulerAngles = new Vector3(0, 0, -a);
            }
            for (int h = 1; h <= 12; h++)
            {
                float a = h * 30f; var yon = new Vector2(Mathf.Sin(a * Mathf.Deg2Rad), Mathf.Cos(a * Mathf.Deg2Rad));
                bool hd = h == hedef;
                if (hd) { var k = Mekanik.Kece("Hedef", tabla, new Vector2(96, 96), Mekanik.KeceYesil, 48, true, false); k.anchoredPosition = yon * 192f; }
                var y = Mekanik.Yazi("Rakam", tabla, new Vector2(90, 70), yon * 192f, hd ? 50 : 42, hd ? Color.white : Mekanik.KeceKahve, h.ToString());
                y.raycastTarget = false;
            }
            akrepR = Mekanik.Duz("Akrep", tabla, new Vector2(28, 130), Mekanik.KeceKahve); akrepR.pivot = new Vector2(0.5f, 0.1f); akrepR.anchoredPosition = Vector2.zero;
            ibre = Mekanik.Duz("Yelkovan", tabla, new Vector2(18, 205), Mekanik.KeceKirmizi); ibre.pivot = new Vector2(0.5f, 0.08f); ibre.anchoredPosition = Vector2.zero;
            Mekanik.Kece("Gobek", tabla, new Vector2(64, 64), Mekanik.KeceKahve, 32);
            // hedefe en kısa yol (ileri ya da geri); oyuncu iki yöne de çevirebilir
            int fark = hedef - bas; if (fark > 6) fark -= 12; else if (fark < -6) fark += 12;
            saatHedefAci = fark * 360f;
            ilerleme = 0f; SaatKollari();
        }

        void SaatKollari()
        {
            ibre.localEulerAngles = new Vector3(0, 0, -ilerleme);
            akrepR.localEulerAngles = new Vector3(0, 0, -(Mathf.Clamp(ayar.saatBas, 1, 12) * 30f + ilerleme / 12f));
        }

        void SaatCevir(Vector2 y)
        {
            if (kapaniyor) return;
            var d = y - kadranMerkez; if (d.magnitude < 45f) { saatOnceki = float.NaN; return; }
            float a = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; // saat yönü artı
            if (float.IsNaN(saatOnceki)) { saatOnceki = a; return; }
            float fark = Mathf.DeltaAngle(saatOnceki, a); saatOnceki = a;
            float eski = ilerleme;
            ilerleme = Mathf.Clamp(ilerleme + fark, -6f * 360f, 6f * 360f);
            SaatKollari();
            if (Mathf.FloorToInt(ilerleme / 360f) != Mathf.FloorToInt(eski / 360f)) { Ses.Cal(Ses.Tur.Tik, 0.8f, 0.8f); Titresim.Cal(Titresim.Tur.Orta, 0.6f); }
            else if (Mathf.FloorToInt(ilerleme / 30f) != Mathf.FloorToInt(eski / 30f)) { Ses.Cal(Ses.Tur.Tik, 0.5f, 1.25f); Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
            if (Mathf.Abs(ilerleme - saatHedefAci) < 8f) SaatOtur();
        }

        void SaatBirakti()
        {
            saatOnceki = float.NaN;
            if (kapaniyor) return;
            if (Mathf.Abs(ilerleme - saatHedefAci) < 30f) SaatOtur();
            else if (ibre != null) Tween.ShakeLocalRotation(ibre, new Vector3(0, 0, 5f), 0.2f, 10, useUnscaledTime: true);
        }

        /// Kollar hedefe tık diye oturur (kısa yaylanma), çift tık + titreşim, sonra başarı.
        void SaatOtur()
        {
            if (kapaniyor) return;
            basili = false; ilerleme = saatHedefAci; SaatKollari();
            Tween.PunchScale(ibre, Vector3.one * 0.15f, 0.25f, 6, useUnscaledTime: true);
            Tween.PunchScale(akrepR, Vector3.one * 0.15f, 0.25f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.9f, 1.5f); Titresim.Cal(Titresim.Tur.Orta);
            Basardi();
        }

        /// Gizli hedefte parmak kalkınca: ibre en yakın dilime oturur; doğruysa başarı, yanlışsa kısa ret ve -1 (olay "tasti").
        void KadranGizliBirakti()
        {
            if (!kadranDondu || kapaniyor) return; // çevirmeden dokunup bırakmak ayar seçmek sayılmaz
            kadranDondu = false;
            int dilim = Mathf.RoundToInt(Mathf.Repeat(ilerleme, 360f) / 45f) % 8;
            float secilen = dilim * 45f;
            ibre.localEulerAngles = new Vector3(0, 0, -secilen);
            var dr = kadranDilim != null ? kadranDilim[dilim] : null;
            var kece = dr != null ? dr.GetComponent<Kece>() : null;
            if (Mathf.Abs(Mathf.DeltaAngle(secilen, hedefAci)) < 1f)
            {
                if (kece != null) kece.RenkAyarla(Mekanik.KeceYesil);
                Basardi(); return;
            }
            // yanlış ayar: tok tık + "olmaz" sesi, dilim kırmızı yanar, ibre sarsılır; kazayı bölüm verisi belirler (sert Kaza sesi yok)
            kapaniyor = true;
            if (kece != null) kece.RenkAyarla(Mekanik.KeceKirmizi);
            if (dr != null) Tween.PunchScale(dr, Vector3.one * 0.12f, 0.3f, 6, useUnscaledTime: true);
            Ses.Cal(Ses.Tur.Tik, 0.7f, 0.75f); Ses.Cal(Ses.Tur.Ret, 0.5f); Titresim.Cal(Titresim.Tur.Uyari);
            Tween.ShakeLocalRotation(ibre, new Vector3(0, 0, 8f), 0.3f, 10, useUnscaledTime: true);
            Tween.Delay(this, 0.6f, p => p.Kapat(-1), useUnscaledTime: true);
        }

        void Doldur()
        {
            dolum += Time.unscaledDeltaTime * 0.34f;
            dolu.sizeDelta = new Vector2(260, Mathf.Min(dolum, 1.02f) * 420f);
            makas.localScale = Vector3.one * 0.92f;
            if (makas.name == "Surahi") makas.localEulerAngles = new Vector3(0, 0, Mathf.MoveTowards(makas.localEulerAngles.z > 180f ? 0f : makas.localEulerAngles.z, 38f, Time.unscaledDeltaTime * 160f));
            float t = Time.unscaledTime;
            if (t - sonSes > 0.16f) { sonSes = t; Ses.Cal(Ses.Tur.Sur, 0.35f, 0.6f + dolum * 0.6f); }
            if (dolum >= 1f) { basili = false; Tasti(); }
        }

        void Birakti(Vector2 y)
        {
            if (YeniModMu) { YeniBirakti(y); return; }
            if (ElIsMi) { ElIsBirakti(); return; }
            if (mod == PopUpModu.Bant) { BantBirakti(); return; }
            if (mod == PopUpModu.Kadran && saatKip) { SaatBirakti(); return; }
            if (mod == PopUpModu.Kadran && zamanKip) { ZamanBirakti(); return; }
            if (vanaKolKip) { VanaKoluBirakti(); return; }
            if (mod == PopUpModu.Kadran)
            {
                if (ayar.gizliHedef) KadranGizliBirakti();
                else if (Mathf.Abs(Mathf.DeltaAngle(ilerleme, hedefAci)) < 22f) { ibre.localEulerAngles = new Vector3(0, 0, -hedefAci); Basardi(); }
                else Tween.ShakeLocalRotation(ibre, new Vector3(0, 0, 8f), 0.25f, 10, useUnscaledTime: true);
            }
            else if (mod == PopUpModu.Dolum)
            {
                makas.localScale = Vector3.one;
                if (makas.name == "Surahi") Tween.LocalRotation(makas, Vector3.zero, 0.2f, Ease.OutBack, useUnscaledTime: true);
                if (dolum >= bant.x && dolum <= bant.y) Basardi();
                else if (dolum > bant.y) Tasti();
            }
        }

        void Basardi()
        {
            if (kapaniyor) return;
            kapaniyor = true;
            Ses.Cal(Ses.Tur.Yildiz, 0.9f); Titresim.Cal(Titresim.Tur.Orta);
            Tween.PunchScale(panel, Vector3.one * 0.06f, 0.35f, 6, useUnscaledTime: true);
            Tween.Delay(this, 0.55f, p => p.Kapat(1), useUnscaledTime: true);
        }

        void Tasti()
        {
            if (kapaniyor) return;
            kapaniyor = true;
            Ses.Cal(Ses.Tur.Kaza, 0.7f); Titresim.Cal(Titresim.Tur.Orta);
            Tween.ShakeLocalPosition(panel, new Vector3(18, 0, 0), 0.4f, 12, useUnscaledTime: true);
            Tween.Delay(this, 0.6f, p => p.Kapat(-1), useUnscaledTime: true);
        }

        void Kapat(int sonuc)
        {
            kapaniyor = true;
            Time.timeScale = onceZaman > 0f ? onceZaman : 1f; Dokunma.Kilitli = onceKilit;
            etkin = null;
            var b = bitti; bitti = null;
            Destroy(gameObject);
            b?.Invoke(sonuc);
        }

        void OnDestroy() { YuzTemizle(); YeniTemizle(); BantTemizle(); if (etkin == this) { etkin = null; Time.timeScale = onceZaman > 0f ? onceZaman : 1f; Dokunma.Kilitli = onceKilit; } }

        /// Bölüm sökülürken açık pencereyi sonuçsuz kapatır.
        public static void Temizle() { if (etkin != null) { etkin.bitti = null; Destroy(etkin.gameObject); } }
    }
}
