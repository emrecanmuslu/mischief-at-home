using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Seviye 8 (Salon, akvaryum) ve Seviye 10 (Çocuk odası, final: uyku vakti) prefabları ve bölüm verileri (2026-12-13).
    /// Tasarım: Tasarim/Seviyeler/Seviye08_Salon.md, Seviye10_Final.md. Ölçüler gerçek dünyadan (1 birim = 1 m).
    /// Mobilyanın önü yerel -z; duvar öğeleri yalnız görünen duvarlarda (sağ +x, arka +z).
    /// </summary>
    public static partial class SahneKurucu
    {
        static readonly Color Sv8Kirmizi = new(0.85f, 0.32f, 0.26f), Sv8Sari = new(0.95f, 0.78f, 0.30f), Sv8Yesil = new(0.40f, 0.70f, 0.40f),
            Sv8Mavi = new(0.33f, 0.55f, 0.85f), Sv8Mor = new(0.56f, 0.42f, 0.75f), Sv8YemRengi = new(0.93f, 0.60f, 0.25f),
            Sv8Koyu = new(0.20f, 0.18f, 0.17f), Sv8Krem = new(0.98f, 0.95f, 0.88f), Sv8IsaretRengi = new(1f, 0.84f, 0.42f);

        // ================================================================ prefablar
        static void Seviye08_10Prefablari()
        {
            Sv8SimgeleriAyarla();
            // Seviye 8
            Sv8AkvaryumKur(); Sv8BalikYemiKur(); Sv8YemlikKur(); Sv8YemCizelgesiKur(); Sv8SaksiKur();
            // Seviye 10
            Sv8KurabiyeKutusuKur(); Sv8GeceLambasiKur(); Sv8FenerKur(); Sv8DuvarSaatiKur(); Sv8UykuCizelgesiKur(); Sv8PencereKoluKur(); Sv8IsaretKur();
        }

        /// Yeni balon simgeleri (Araclar/Arayuz/seviye08_10_simge.py üretir): sprite olarak içe alınır.
        static void Sv8SimgeleriAyarla()
        {
            foreach (var ad in new[] { "balik", "ay" })
            {
                string yol = $"{Kok}/Arayuz/Doku/Simgeler/{ad}.png";
                if (!System.IO.File.Exists(yol)) { Debug.LogWarning("[Kurucu] simge yok: " + yol); continue; }
                AssetDatabase.ImportAsset(yol);
                SpriteAyarlaYol(yol);
            }
        }

        static Sprite Sv8Simge(string ad) => Sprite_("Simgeler/" + ad) ?? Sprite_("Simgeler/kalp");

        static IpucuAdim[] YemIpucu()
        {
            var m = new Metin("ipucu.yemlik", "Sağdaki dolaptan haftalık yemliği akvaryumun kapağına koy, sonra çizelgede bugünün rengindeki bölmeyi aç.");
            return new[] { new IpucuAdim("yemlik", "yemlikYeri", m), new IpucuAdim("bolmeYesil", null, m) };
        }

        /// İpucu halkası (duvardaki yuva için; ipucunda parlar).
        static Transform Sv8Halka(Transform ust, Vector3 yer, float olcek)
        {
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(ust, false); isaret.localPosition = yer;
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = Sv8IsaretRengi;
            isaret.localScale = Vector3.one * olcek;
            return isaret;
        }

        // ---------------------------------------------------------------- Seviye 8: akvaryum
        /// Akvaryum (sehpa 90 x 70 x 40 cm + tank 66 x 48 x 32 cm, ışıklı kapak üstü 1,25 m: çocuk yetişemez).
        /// Uzun eksen yerel x, önü -z. Tank sehpanın bir ucunda; öbür ucunda yem kutusuna yer kalır.
        /// Kapağın üstünde haftalık yemliğin yeri (nokta yuva "yemlikYeri", kalıcı); kapağın önünde ışık düğmesi ("akvaryumIsigi").
        /// Su saydam; içinde çakıl, taş, bitki, üç balık ve (gizli) yem taneleri. Akvaryum bileşeni balıkları yüzdürür.
        static void Sv8AkvaryumKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            var k = new GameObject("Sv8Akvaryum").transform;
            Color koyu = new(0.20f, 0.22f, 0.24f);
            Kutu(k, "Sehpa", new Vector3(0.9f, 0.68f, 0.4f), 0.05f, Kutu3B.Malzeme.Duz, KoyuAhsap * 1.1f, new Vector3(0, 0.34f, 0), true);
            Kutu(k, "SehpaUst", new Vector3(0.92f, 0.03f, 0.42f), 0.15f, Kutu3B.Malzeme.Duz, Mobilya, new Vector3(0, 0.695f, 0), true);
            foreach (float x in new[] { -0.215f, 0.215f })
            {
                Kutu(k, "SehpaKapak", new Vector3(0.4f, 0.5f, 0.015f), 0.15f, Kutu3B.Malzeme.Duz, Mobilya * 0.95f, new Vector3(x, 0.36f, -0.205f));
                Kutu(k, "SehpaKulp", new Vector3(0.025f, 0.08f, 0.02f), 0.5f, Kutu3B.Malzeme.Plastik, Kulp, new Vector3(x + (x < 0 ? 0.15f : -0.15f), 0.42f, -0.222f));
            }
            const float tx = -0.1f, taban = 0.71f;
            Kutu(k, "TankTaban", new Vector3(0.66f, 0.03f, 0.32f), 0.2f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(tx, taban + 0.015f, 0), true);
            var su = Kutu(k, "Su", new Vector3(0.64f, 0.44f, 0.30f), 0.04f, Kutu3B.Malzeme.Ozel, new Color(0.45f, 0.75f, 0.82f, 0.38f), new Vector3(tx, taban + 0.03f + 0.22f, 0));
            su.ozelMalzeme = ay != null ? ay.plastikSaydam : null;
            if (su.ozelMalzeme == null) su.malzeme = Kutu3B.Malzeme.Plastik;
            su.Kur();
            foreach (var (x, z) in new[] { (-0.32f, -0.15f), (0.32f, -0.15f), (-0.32f, 0.15f), (0.32f, 0.15f) })
                Kutu(k, "Cerceve", new Vector3(0.02f, 0.46f, 0.02f), 0.3f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(tx + x, taban + 0.25f, z));
            foreach (float z in new[] { -0.15f, 0.15f })
                Kutu(k, "CerceveUst", new Vector3(0.66f, 0.02f, 0.02f), 0.3f, Kutu3B.Malzeme.Plastik, koyu, new Vector3(tx, taban + 0.47f, z));
            // ışıklı kapak (üstü 1,25 m)
            Kutu(k, "Kapak", new Vector3(0.68f, 0.06f, 0.34f), 0.2f, Kutu3B.Malzeme.Plastik, koyu * 1.15f, new Vector3(tx, 1.22f, 0), true);
            var isikAcik = Kutu(k, "IsikAcik", new Vector3(0.56f, 0.012f, 0.05f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(1f, 0.96f, 0.78f), new Vector3(tx, 1.183f, -0.1f));
            var isikKapali = Kutu(k, "IsikKapali", new Vector3(0.56f, 0.012f, 0.05f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.45f, 0.45f, 0.47f), new Vector3(tx, 1.183f, -0.1f));
            Carpisma(k, "SehpaKapak", "SehpaKulp", "Cerceve", "Isik");
            // ışık düğmesi (kapağın önünde, sağda): ayrı küçük tetikleyici; kapağa yanlışlıkla dokunmak ışığı kapatmaz
            var dugme = Bos("IsikDugmesi", k, new Vector3(tx + 0.27f, 1.22f, -0.177f), 0);
            Kutu(dugme, "Dugme", new Vector3(0.05f, 0.03f, 0.014f), 0.4f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.85f, 0.45f), Vector3.zero);
            var dc = dugme.gameObject.AddComponent<SphereCollider>(); dc.isTrigger = true; dc.radius = 0.06f;
            var de = dugme.gameObject.AddComponent<DokunEsya>(); de.kimlik = "akvaryumIsigi"; de.acik = true;
            de.acikGorunum = isikAcik.gameObject; de.kapaliGorunum = isikKapali.gameObject;

            // suyun içi (taban yüksekliğinde kök; balıklar bu uzayda yüzer)
            var ic = Bos("SuIc", k, new Vector3(tx, taban + 0.03f, 0), 0);
            Kutu(ic, "Cakil", new Vector3(0.62f, 0.05f, 0.28f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.86f, 0.76f, 0.55f), new Vector3(0, 0.025f, 0));
            Kutu(ic, "Tas", new Vector3(0.09f, 0.07f, 0.08f), 0.45f, Kutu3B.Malzeme.Duz, new Color(0.55f, 0.55f, 0.58f), new Vector3(0.2f, 0.075f, 0.06f));
            var bitkiRengi = new Color(0.30f, 0.62f, 0.36f);
            foreach (var (x, z, boy, egim) in new[] { (-0.26f, 0.07f, 0.26f, 8f), (-0.22f, 0.09f, 0.32f, -10f), (-0.17f, 0.06f, 0.2f, 14f), (0.25f, 0.09f, 0.22f, -6f) })
            {
                var bt = Kutu(ic, "Bitki", new Vector3(0.03f, boy, 0.02f), 0.5f, Kutu3B.Malzeme.Duz, bitkiRengi, new Vector3(x, 0.05f + boy * 0.5f, z)).transform;
                bt.localEulerAngles = new Vector3(0, 0, egim);
            }
            Transform Balik(int i, Vector3 yer, Color renk)
            {
                var b = Bos("Balik" + i, ic, yer, 0); // başı yerel +z
                Kutu(b, "BalikGovde", new Vector3(0.035f, 0.05f, 0.085f), 0.5f, Kutu3B.Malzeme.Plastik, renk, Vector3.zero);
                Kutu(b, "BalikKuyruk", new Vector3(0.008f, 0.05f, 0.035f), 0.5f, Kutu3B.Malzeme.Plastik, renk * 0.9f, new Vector3(0, 0, -0.055f));
                Kutu(b, "BalikYuzgec", new Vector3(0.006f, 0.022f, 0.03f), 0.5f, Kutu3B.Malzeme.Plastik, renk * 0.9f, new Vector3(0, 0.028f, -0.005f));
                foreach (float gx in new[] { -0.0175f, 0.0175f })
                    Kutu(b, "BalikGoz", new Vector3(0.006f, 0.01f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, Sv8Koyu, new Vector3(gx, 0.008f, 0.025f));
                b.localRotation = Quaternion.LookRotation(Vector3.right);
                return b;
            }
            var baliklar = new[]
            {
                Balik(0, new Vector3(-0.22f, 0.27f, -0.04f), new Color(0.98f, 0.55f, 0.18f)),
                Balik(1, new Vector3(-0.2f, 0.17f, 0.05f), new Color(0.98f, 0.86f, 0.58f)),
                Balik(2, new Vector3(-0.15f, 0.33f, 0.03f), new Color(0.90f, 0.36f, 0.22f)),
            };
            var taneler = new List<Transform>();
            for (int i = 0; i < 12; i++)
            {
                float x = -0.22f + (i % 6) * 0.07f + (i / 6) * 0.03f, z = (i % 3 - 1) * 0.06f;
                taneler.Add(Kutu(ic, "YemTane" + i, new Vector3(0.014f, 0.005f, 0.012f), 0.4f, Kutu3B.Malzeme.Duz, Sv8YemRengi, new Vector3(x, 0.415f, z)).transform);
            }
            // haftalık yemliğin yeri: kapağın üstü (nokta yuva, kalıcı: konunca bölmelerine dokunulabilir)
            var yy = Ekle<Yuva>(k, "YemlikYeri", new Vector3(tx, 1.25f, 0.02f));
            yy.kimlik = "yemlikYeri"; yy.kalici = true; yy.yaricap = 0.24f; yy.kabul = new[] { "yemlik" };
            yy.isaret = Kutu(yy.transform, "Isaret", new Vector3(0.5f, 0.008f, 0.13f), 0.5f, Kutu3B.Malzeme.Plastik, Sv8IsaretRengi, new Vector3(0, 0.004f, 0)).transform;

            var a = k.gameObject.AddComponent<Akvaryum>();
            a.kimlik = "akvaryum"; a.su = su; a.baliklar = baliklar;
            a.menzil = new[] { 0.36f, 0.3f, 0.26f }; a.sure = new[] { 3.2f, 4.0f, 2.7f };
            a.yemTaneleri = taneler.ToArray(); a.suUstY = 0.40f; a.dipY = 0.09f;
            a.yemlikYuvasi = yy; a.dogruBolme = "bolmeYesil"; a.isik = "akvaryumIsigi";
            Kaydet(k, "Mobilya/Sv8Akvaryum");
        }

        /// Balık yemi kutusu (büyük boy: 12 x 18 cm). Çocuğun hedefi: bütününü akvaryuma boşaltacak.
        static void Sv8BalikYemiKur()
        {
            var k = new GameObject("Sv8BalikYemi").transform;
            Kutu(k, "Kutu", new Vector3(0.09f, 0.12f, 0.09f), 0.45f, Kutu3B.Malzeme.Plastik, new Color(0.95f, 0.72f, 0.28f), new Vector3(0, 0.06f, 0), true);
            Kutu(k, "Etiket", new Vector3(0.093f, 0.055f, 0.093f), 0.45f, Kutu3B.Malzeme.Plastik, Sv8Mavi, new Vector3(0, 0.06f, 0));
            Kutu(k, "EtiketBalik", new Vector3(0.04f, 0.022f, 0.004f), 0.5f, Kutu3B.Malzeme.Plastik, new Color(0.98f, 0.55f, 0.18f), new Vector3(0, 0.06f, -0.047f));
            Kutu(k, "Kapak", new Vector3(0.096f, 0.022f, 0.096f), 0.45f, Kutu3B.Malzeme.Plastik, Sv8Kirmizi, new Vector3(0, 0.129f, 0), true);
            KucukEsya(k, "yem", new Vector3(0, 0.07f, 0), new Vector3(0.096f, 0.14f, 0.096f), 0.11f, 0.12f, FizikMalzemesi("Plastik", 0.35f, 0.5f), Sv8YemRengi);
            Buyut(k, 1.3f, 0.16f);
            Kaydet(k, "Esya/Sv8BalikYemi");
        }

        /// Haftalık (tatil) yemliği: 50 x 11 cm, beş renkli kapaklı bölme. Kırmızı ve sarı bölme açık ve boş (o günler verildi);
        /// mavi, mor, yeşil kapalı. Sıra (soldan): mavi, kırmızı, mor, yeşil, sarı. Bugün = yeşil (yem çizelgesinde ilk tiksiz kare).
        /// Bölmeler yalnız yemlik akvaryumun kapağına oturunca (kalıcı) dokunulabilir; öncesinde tutmak sürükler.
        /// Kök yalnız kutu çarpıştırıcı (tutma küresi yok: küre bölmelere giden ışını keserdi).
        static void Sv8YemlikKur()
        {
            var k = new GameObject("Sv8Yemlik").transform;
            Color beyaz = new(0.95f, 0.94f, 0.90f);
            Kutu(k, "Tepsi", new Vector3(0.5f, 0.045f, 0.11f), 0.2f, Kutu3B.Malzeme.Plastik, beyaz, new Vector3(0, 0.0225f, 0), true);
            var bolmeler = new (string kimlik, Color renk, bool acik)[]
            {
                ("bolmeMavi", Sv8Mavi, false), ("bolmeKirmizi", Sv8Kirmizi, true), ("bolmeMor", Sv8Mor, false), ("bolmeYesil", Sv8Yesil, false), ("bolmeSari", Sv8Sari, true),
            };
            for (int i = 0; i < bolmeler.Length; i++)
            {
                var (kim, renk, acik) = bolmeler[i];
                var b = Bos("Bolme" + i, k, new Vector3(-0.2f + i * 0.1f, 0.045f, 0), 0);
                var kapali = Kutu(b, "KapakKapali", new Vector3(0.088f, 0.012f, 0.1f), 0.3f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0.006f, 0));
                var acikG = Bos("Acik", b, Vector3.zero, 0);
                var mentese = Bos("Mentese", acikG, new Vector3(0, 0.006f, 0.05f), 0); mentese.localEulerAngles = new Vector3(-100f, 0, 0);
                Kutu(mentese, "Kapak", new Vector3(0.088f, 0.012f, 0.1f), 0.3f, Kutu3B.Malzeme.Plastik, renk, new Vector3(0, 0, -0.05f));
                // açılmamış bölmede bir tutam yem; açılmış (verilmiş) bölme boş
                if (acik) Kutu(acikG, "Bos", new Vector3(0.07f, 0.004f, 0.08f), 0.3f, Kutu3B.Malzeme.Duz, beyaz * 0.85f, new Vector3(0, -0.004f, 0));
                else Kutu(acikG, "Yem", new Vector3(0.07f, 0.006f, 0.08f), 0.4f, Kutu3B.Malzeme.Duz, Sv8YemRengi, new Vector3(0, -0.003f, 0));
                var bc = b.gameObject.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = new Vector3(0.092f, 0.03f, 0.105f); bc.center = new Vector3(0, 0.012f, 0);
                var d = b.gameObject.AddComponent<DokunEsya>(); d.kimlik = kim; d.acik = acik; d.tekSefer = true;
                d.acikGorunum = acikG.gameObject; d.kapaliGorunum = kapali.gameObject;
            }
            var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.03f, 0); col.size = new Vector3(0.5f, 0.06f, 0.11f);
            col.sharedMaterial = FizikMalzemesi("Plastik", 0.35f, 0.5f);
            Govde(k, 0.3f);
            var s = k.gameObject.AddComponent<SurukleEsya>(); s.kimlik = "yemlik"; s.yaricap = 0.25f; s.boy = 0.06f; s.izBoyu = 0.55f; s.kaldirma = 0.05f;
            s.parcaRengi = Sv8YemRengi;
            Kaydet(k, "Esya/Sv8Yemlik");
        }

        /// Yem çizelgesi (duvarda, 44 x 30 cm, mıknatıslı pano): beş renkli kare (kırmızı, sarı, yeşil, mavi, mor);
        /// verilen günler tikli (kırmızı, sarı). İlk tiksiz kare = bugün (yeşil). Dil bağımsız ipucu.
        static void Sv8YemCizelgesiKur()
        {
            var k = new GameObject("Sv8YemCizelgesi").transform;
            Kutu(k, "Pano", new Vector3(0.44f, 0.3f, 0.012f), 0.15f, Kutu3B.Malzeme.Duz, Sv8Krem, Vector3.zero);
            Kutu(k, "Miknatis", new Vector3(0.05f, 0.03f, 0.015f), 0.4f, Kutu3B.Malzeme.Plastik, Sv8Kirmizi, new Vector3(0, 0.15f, -0.01f));
            // köşede balık resmi
            Kutu(k, "ResimBalik", new Vector3(0.08f, 0.045f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, new Color(0.98f, 0.55f, 0.18f), new Vector3(-0.12f, 0.075f, -0.008f));
            Kutu(k, "ResimKuyruk", new Vector3(0.035f, 0.035f, 0.004f), 0.2f, Kutu3B.Malzeme.Duz, new Color(0.98f, 0.55f, 0.18f), new Vector3(-0.17f, 0.075f, -0.008f)).transform.localEulerAngles = new Vector3(0, 0, 45);
            Kutu(k, "ResimGoz", new Vector3(0.008f, 0.008f, 0.003f), 0.5f, Kutu3B.Malzeme.Duz, Sv8Koyu, new Vector3(-0.095f, 0.082f, -0.011f));
            var renkler = new[] { Sv8Kirmizi, Sv8Sari, Sv8Yesil, Sv8Mavi, Sv8Mor };
            var tikRengi = new Color(0.16f, 0.40f, 0.22f);
            for (int i = 0; i < renkler.Length; i++)
            {
                float x = -0.16f + i * 0.08f, y = -0.04f;
                Kutu(k, "Gun" + i, new Vector3(0.06f, 0.06f, 0.004f), 0.25f, Kutu3B.Malzeme.Duz, renkler[i], new Vector3(x, y, -0.008f));
                if (i >= 2) continue;
                // tik: kısa sol çizgi "\" + uzun sağ çizgi "/"
                Kutu(k, "TikKisa" + i, new Vector3(0.011f, 0.026f, 0.003f), 0.4f, Kutu3B.Malzeme.Duz, tikRengi, new Vector3(x - 0.012f, y - 0.006f, -0.012f)).transform.localEulerAngles = new Vector3(0, 0, 40);
                Kutu(k, "TikUzun" + i, new Vector3(0.011f, 0.05f, 0.003f), 0.4f, Kutu3B.Malzeme.Duz, tikRengi, new Vector3(x + 0.009f, y + 0.004f, -0.012f)).transform.localEulerAngles = new Vector3(0, 0, -35);
            }
            Kaydet(k, "Mobilya/Sv8YemCizelgesi");
        }

        /// Büyük saksı bitkisi (saksı 42 cm, bitkiyle ~1,1 m): çocuk toprağına uzanır (balıklara "solucan").
        static void Sv8SaksiKur()
        {
            var k = new GameObject("Sv8Saksi").transform;
            Color saksi = new(0.78f, 0.45f, 0.32f), toprak = new(0.36f, 0.25f, 0.17f);
            Kutu(k, "Saksi", new Vector3(0.42f, 0.38f, 0.42f), 0.3f, Kutu3B.Malzeme.Duz, saksi, new Vector3(0, 0.19f, 0), true);
            Kutu(k, "SaksiAgiz", new Vector3(0.46f, 0.06f, 0.46f), 0.4f, Kutu3B.Malzeme.Duz, saksi * 1.05f, new Vector3(0, 0.38f, 0), true);
            Kutu(k, "Toprak", new Vector3(0.38f, 0.03f, 0.38f), 0.3f, Kutu3B.Malzeme.Duz, toprak, new Vector3(0, 0.4f, 0));
            Kutu(k, "Govde", new Vector3(0.05f, 0.55f, 0.05f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.45f, 0.32f, 0.20f), new Vector3(0, 0.67f, 0), true);
            for (int i = 0; i < 7; i++)
            {
                float a = i * 51f + 10f, h = 0.72f + (i % 3) * 0.13f;
                var yon = Quaternion.Euler(0, a, 0) * Vector3.right;
                var y = Kutu(k, "Yaprak" + i, new Vector3(0.3f, 0.035f, 0.14f), 0.5f, Kutu3B.Malzeme.Duz,
                    Color.Lerp(new Color(0.30f, 0.55f, 0.28f), new Color(0.45f, 0.66f, 0.34f), (i % 3) / 2f), yon * 0.16f + Vector3.up * h, true).transform;
                y.localEulerAngles = new Vector3(0, a, -15f - (i % 2) * 10f);
            }
            Carpisma(k, "Yaprak", "Govde", "Toprak");
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "saksi";
            Kaydet(k, "Mobilya/Sv8Saksi");
        }

        // ---------------------------------------------------------------- Seviye 10: uyku vakti
        /// Kurabiye kutusu (teneke, 21 x 12 cm): annenin "yarına" diye bıraktığı. Kırılmaz; kazada kapağı fırlar (keçe kırıntılar).
        static void Sv8KurabiyeKutusuKur()
        {
            var k = new GameObject("Sv8KurabiyeKutusu").transform;
            Color teneke = new(0.30f, 0.46f, 0.66f), altin = new(0.90f, 0.74f, 0.38f), kurabiye = new(0.85f, 0.64f, 0.40f);
            Kutu(k, "Govde", new Vector3(0.2f, 0.09f, 0.2f), 0.45f, Kutu3B.Malzeme.Plastik, teneke, new Vector3(0, 0.045f, 0), true);
            Kutu(k, "Serit", new Vector3(0.204f, 0.015f, 0.204f), 0.45f, Kutu3B.Malzeme.Plastik, altin, new Vector3(0, 0.07f, 0));
            Kutu(k, "Kapak", new Vector3(0.21f, 0.03f, 0.21f), 0.45f, Kutu3B.Malzeme.Plastik, teneke * 0.92f, new Vector3(0, 0.1f, 0), true);
            foreach (var (x, z) in new[] { (-0.045f, -0.03f), (0.04f, -0.04f), (0f, 0.045f) })
                Kutu(k, "Resim", new Vector3(0.05f, 0.008f, 0.05f), 0.5f, Kutu3B.Malzeme.Duz, kurabiye, new Vector3(x, 0.118f, z));
            KucukEsya(k, "kurabiye", new Vector3(0, 0.058f, 0), new Vector3(0.21f, 0.116f, 0.21f), 0.16f, 0.35f, FizikMalzemesi("Metal", 0.2f, 0.5f), kurabiye);
            Kaydet(k, "Esya/Sv8KurabiyeKutusu");
        }

        /// Prize takılı bulut gece lambası (yerden 0,3 m, arka duvar). Çocuğun 3. planı: söküp yatağa götürmek.
        /// Önü yerel -z. Yalnız hedef (dokunulmaz): söndürmek çözüm değildir.
        static void Sv8GeceLambasiKur()
        {
            var k = new GameObject("Sv8GeceLambasi").transform;
            Kutu(k, "Plaka", new Vector3(0.082f, 0.082f, 0.014f), 0.3f, Kutu3B.Malzeme.Plastik, PrizBeyaz, Vector3.zero);
            Color isik = new(1f, 0.90f, 0.60f);
            Kutu(k, "Bulut1", new Vector3(0.075f, 0.055f, 0.035f), 0.5f, Kutu3B.Malzeme.Plastik, isik, new Vector3(-0.022f, -0.008f, -0.026f));
            Kutu(k, "Bulut2", new Vector3(0.065f, 0.065f, 0.035f), 0.5f, Kutu3B.Malzeme.Plastik, isik, new Vector3(0.018f, 0.008f, -0.026f));
            Kutu(k, "Bulut3", new Vector3(0.05f, 0.045f, 0.035f), 0.5f, Kutu3B.Malzeme.Plastik, isik, new Vector3(0.045f, -0.012f, -0.026f));
            foreach (float x in new[] { -0.012f, 0.02f })
                Kutu(k, "Goz", new Vector3(0.008f, 0.004f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, Sv8Koyu, new Vector3(x, 0f, -0.045f));
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "geceLambasi";
            Kaydet(k, "Esya/Sv8GeceLambasi");
        }

        /// Çocuk el feneri (büyük boy: ~24 cm, renkli ışık modlu): pil yeri açık, pili yok. Pil arka uca bırakılınca girer (Kumanda);
        /// pilliyken kısa dokunuş yakar: camı renk renk yanar (Televizyon bileşeni, "fenerIsigi") ve "Dokunuldu fener → calisti".
        /// Uzun ekseni yerel +z (cam önde).
        static void Sv8FenerKur()
        {
            var k = new GameObject("Sv8Fener").transform;
            Kutu(k, "Govde", new Vector3(0.045f, 0.045f, 0.15f), 0.45f, Kutu3B.Malzeme.Plastik, Sv8Kirmizi, new Vector3(0, 0.0225f, -0.01f), true);
            Kutu(k, "Bas", new Vector3(0.065f, 0.065f, 0.05f), 0.4f, Kutu3B.Malzeme.Plastik, Sv8Sari, new Vector3(0, 0.0325f, 0.085f), true);
            var cam = Kutu(k, "Cam", new Vector3(0.05f, 0.05f, 0.008f), 0.45f, Kutu3B.Malzeme.Plastik, new Color(0.82f, 0.84f, 0.80f), new Vector3(0, 0.0325f, 0.112f));
            Kutu(k, "Dugme", new Vector3(0.018f, 0.008f, 0.025f), 0.4f, Kutu3B.Malzeme.Plastik, Sv8Koyu, new Vector3(0, 0.047f, 0.02f));
            Kutu(k, "PilYuvasi", new Vector3(0.032f, 0.004f, 0.05f), 0.3f, Kutu3B.Malzeme.Duz, Sv8Koyu, new Vector3(0, 0.046f, -0.05f));
            KucukEsya(k, "fener", new Vector3(0, 0.033f, 0.02f), new Vector3(0.066f, 0.066f, 0.2f), 0.12f, 0.15f, FizikMalzemesi("Plastik", 0.35f, 0.5f), Sv8Kirmizi);
            var py = Ekle<Yuva>(k, "PilYeri", new Vector3(0, 0.05f, -0.05f));
            py.kimlik = "fenerPil"; py.yaricap = 0.14f; py.kalici = true; py.kabul = new[] { "pil" }; py.verBalonu = true;
            py.isaret = Kutu(py.transform, "Isaret", new Vector3(0.05f, 0.004f, 0.07f), 0.5f, Kutu3B.Malzeme.Plastik, Sv8IsaretRengi, new Vector3(0, 0.003f, 0)).transform;
            var tv = cam.gameObject.AddComponent<Televizyon>(); tv.kimlik = "fenerIsigi"; tv.ekran = cam; tv.kapaliRenk = new Color(0.82f, 0.84f, 0.80f);
            var ku = k.gameObject.AddComponent<Kumanda>(); ku.pilYuva = py; ku.televizyon = "fenerIsigi";
            Buyut(k, 1.2f, 0.18f);
            Kaydet(k, "Esya/Sv8Fener");
        }

        /// Pilli duvar saati (30 cm, arka duvarda 1,6 m: çocuk yetişemez). Pili bitmiş, 7'de durmuş; altında açık pil kutusu (duvar yuvası "saatPil").
        /// Kadranda 9'un yerinde küçük sarı ay (uyku çizelgesindeki saatle aynı işaret). Önü yerel -z.
        static void Sv8DuvarSaatiKur()
        {
            var k = new GameObject("Sv8DuvarSaati").transform;
            Color ahsap = new(0.70f, 0.46f, 0.28f);
            Kutu(k, "Kasa", new Vector3(0.3f, 0.3f, 0.05f), 0.5f, Kutu3B.Malzeme.Duz, ahsap, Vector3.zero);
            Kutu(k, "Kadran", new Vector3(0.26f, 0.26f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, Sv8Krem, new Vector3(0, 0, -0.026f));
            for (int h = 1; h <= 12; h++)
            {
                var p = Quaternion.Euler(0, 0, -h * 30f) * Vector3.up * 0.1f + new Vector3(0, 0, -0.032f);
                if (h == 9) { Kutu(k, "Ay9", new Vector3(0.026f, 0.026f, 0.005f), 0.5f, Kutu3B.Malzeme.Plastik, Sv8Sari, p); continue; }
                var t = Kutu(k, "Cizgi" + h, new Vector3(0.008f, h % 3 == 0 ? 0.024f : 0.013f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, Sv8Koyu, p).transform;
                t.localEulerAngles = new Vector3(0, 0, -h * 30f);
            }
            var akrep = Bos("Akrep", k, new Vector3(0, 0, -0.036f), 0);
            Kutu(akrep, "AkrepKol", new Vector3(0.014f, 0.07f, 0.004f), 0.4f, Kutu3B.Malzeme.Plastik, Sv8Koyu, new Vector3(0, 0.03f, 0));
            var yelkovan = Bos("Yelkovan", k, new Vector3(0, 0, -0.04f), 0);
            Kutu(yelkovan, "YelkovanKol", new Vector3(0.009f, 0.1f, 0.004f), 0.4f, Kutu3B.Malzeme.Plastik, Sv8Koyu, new Vector3(0, 0.045f, 0));
            var saniye = Bos("Saniye", k, new Vector3(0, 0, -0.044f), 0);
            Kutu(saniye, "SaniyeKol", new Vector3(0.004f, 0.105f, 0.003f), 0.3f, Kutu3B.Malzeme.Plastik, Sv8Kirmizi, new Vector3(0, 0.04f, 0));
            Kutu(k, "Gobek", new Vector3(0.022f, 0.022f, 0.012f), 0.5f, Kutu3B.Malzeme.Plastik, Sv8Koyu, new Vector3(0, 0, -0.048f));
            // saatin altında açık pil kutusu (kapağı sarkık): pil buraya
            Kutu(k, "PilKutusu", new Vector3(0.09f, 0.035f, 0.03f), 0.3f, Kutu3B.Malzeme.Plastik, Sv8Koyu * 1.4f, new Vector3(0, -0.172f, -0.005f));
            Kutu(k, "PilKapagi", new Vector3(0.09f, 0.03f, 0.004f), 0.3f, Kutu3B.Malzeme.Plastik, Sv8Koyu * 1.4f, new Vector3(0, -0.2f, -0.03f)).transform.localEulerAngles = new Vector3(-60f, 0, 0);
            var py = Ekle<Yuva>(k, "PilYeri", new Vector3(0, -0.172f, -0.03f));
            py.kimlik = "saatPil"; py.duvar = true; py.kalici = true; py.yaricap = 0.18f; py.kabul = new[] { "pil" }; py.verBalonu = true;
            py.isaret = Sv8Halka(py.transform, new Vector3(0, 0, -0.01f), 0.3f);
            var col = k.gameObject.AddComponent<BoxCollider>(); col.size = new Vector3(0.3f, 0.3f, 0.06f); col.center = new Vector3(0, 0, -0.01f);
            var ds = k.gameObject.AddComponent<DuvarSaati>();
            ds.kimlik = "saat"; ds.akrep = akrep; ds.yelkovan = yelkovan; ds.saniye = saniye; ds.pilYuva = py; ds.saat = 7; ds.calma = 9;
            Kaydet(k, "Esya/Sv8DuvarSaati");
        }

        /// Uyku çizelgesi (duvar posteri, 38 x 48 cm): lacivert gece, hilal ay, yıldızlar, saat 9:00 (9'da küçük ay) ve yatakta uyuyan çocuk.
        /// Dil bağımsız ipucu: "saat 9 = uyku". Önü yerel -z.
        static void Sv8UykuCizelgesiKur()
        {
            var k = new GameObject("Sv8UykuCizelgesi").transform;
            Color lacivert = new(0.22f, 0.27f, 0.45f), cerceve = new(0.85f, 0.70f, 0.45f);
            Kutu(k, "Cerceve", new Vector3(0.38f, 0.48f, 0.012f), 0.1f, Kutu3B.Malzeme.Duz, cerceve, Vector3.zero);
            Kutu(k, "Zemin", new Vector3(0.34f, 0.44f, 0.006f), 0.05f, Kutu3B.Malzeme.Duz, lacivert, new Vector3(0, 0, -0.008f));
            // hilal: sarı yuvarlak + üstüne lacivert yuvarlak
            Kutu(k, "Ay", new Vector3(0.075f, 0.075f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, Sv8Sari, new Vector3(-0.1f, 0.16f, -0.012f));
            Kutu(k, "AyGolge", new Vector3(0.062f, 0.062f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, lacivert, new Vector3(-0.078f, 0.176f, -0.014f));
            foreach (var (x, y) in new[] { (0.05f, 0.18f), (0.12f, 0.14f), (-0.03f, 0.12f), (0.13f, 0.19f) })
                Kutu(k, "Yildiz", new Vector3(0.016f, 0.016f, 0.004f), 0.2f, Kutu3B.Malzeme.Duz, Sv8Sari, new Vector3(x, y, -0.012f)).transform.localEulerAngles = new Vector3(0, 0, 45);
            // saat yüzü 9:00 (akrep sola, yelkovan yukarı), 9'da küçük ay
            var sm = new Vector3(0.02f, 0.01f, -0.012f);
            Kutu(k, "SaatYuzu", new Vector3(0.15f, 0.15f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, Sv8Krem, sm);
            foreach (int h in new[] { 12, 3, 6 })
                Kutu(k, "SaatCizgi" + h, new Vector3(0.006f, 0.016f, 0.003f), 0.3f, Kutu3B.Malzeme.Duz, Sv8Koyu, sm + Quaternion.Euler(0, 0, -h * 30f) * Vector3.up * 0.058f + new Vector3(0, 0, -0.003f))
                    .transform.localEulerAngles = new Vector3(0, 0, -h * 30f);
            Kutu(k, "SaatAy9", new Vector3(0.018f, 0.018f, 0.003f), 0.5f, Kutu3B.Malzeme.Duz, Sv8Sari, sm + new Vector3(-0.058f, 0, -0.003f));
            Kutu(k, "SaatAkrep", new Vector3(0.012f, 0.04f, 0.003f), 0.4f, Kutu3B.Malzeme.Duz, Sv8Koyu, sm + new Vector3(-0.018f, 0, -0.005f)).transform.localEulerAngles = new Vector3(0, 0, 90f);
            Kutu(k, "SaatYelkovan", new Vector3(0.008f, 0.055f, 0.003f), 0.4f, Kutu3B.Malzeme.Duz, Sv8Koyu, sm + new Vector3(0, 0.026f, -0.005f));
            // yatakta uyuyan çocuk
            Kutu(k, "Yatak", new Vector3(0.24f, 0.05f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, new Color(0.55f, 0.70f, 0.85f), new Vector3(0, -0.16f, -0.012f));
            Kutu(k, "Yorgan", new Vector3(0.15f, 0.04f, 0.004f), 0.4f, Kutu3B.Malzeme.Duz, new Color(0.90f, 0.55f, 0.45f), new Vector3(0.04f, -0.125f, -0.014f));
            Kutu(k, "Yastik", new Vector3(0.06f, 0.032f, 0.004f), 0.4f, Kutu3B.Malzeme.Duz, Sv8Krem, new Vector3(-0.085f, -0.122f, -0.014f));
            Kutu(k, "Bas", new Vector3(0.045f, 0.045f, 0.004f), 0.5f, Kutu3B.Malzeme.Duz, new Color(1f, 0.82f, 0.66f), new Vector3(-0.07f, -0.1f, -0.016f));
            Kaydet(k, "Mobilya/Sv8UykuCizelgesi");
        }

        /// Pencere kolu ve emniyet kilidi (pencerenin ortasında, 1,45 m). Anahtar kilit deliğine bırakılınca kilitlenir
        /// (duvar yuvası "pencereKilidi", kalıcı): çocuk pencereyi açamaz. Önü yerel -z.
        static void Sv8PencereKoluKur()
        {
            var k = new GameObject("Sv8PencereKolu").transform;
            Color beyaz = new(0.96f, 0.95f, 0.92f);
            Kutu(k, "Taban", new Vector3(0.05f, 0.1f, 0.02f), 0.4f, Kutu3B.Malzeme.Plastik, beyaz, Vector3.zero);
            Kutu(k, "Kol", new Vector3(0.025f, 0.13f, 0.025f), 0.45f, Kutu3B.Malzeme.Plastik, beyaz, new Vector3(0, -0.05f, -0.025f));
            Kutu(k, "KilitGobek", new Vector3(0.026f, 0.026f, 0.01f), 0.5f, Kutu3B.Malzeme.Plastik, Pirinc, new Vector3(0, 0.03f, -0.014f));
            Kutu(k, "KilitDelik", new Vector3(0.004f, 0.012f, 0.004f), 0.3f, Kutu3B.Malzeme.Duz, Sv8Koyu, new Vector3(0, 0.03f, -0.02f));
            var y = Ekle<Yuva>(k, "AnahtarDeligi", new Vector3(0, 0.03f, -0.025f));
            y.kimlik = "pencereKilidi"; y.duvar = true; y.kalici = true; y.yaricap = 0.2f; y.kabul = new[] { "anahtar" }; y.verBalonu = true; // takma yeri: "Tak!" balonu (2026-12-14)
            y.isaret = Sv8Halka(y.transform, new Vector3(0, 0, -0.01f), 0.3f);
            Kaydet(k, "Esya/Sv8PencereKolu");
        }

        /// Görünmez hedef noktası (çocuğun yöneldiği yer: pencerenin altındaki dolap vb.). Kimliği bölümde verilir.
        static void Sv8IsaretKur()
        {
            var k = new GameObject("Sv8Isaret").transform;
            k.gameObject.AddComponent<Etkilesimli>().kimlik = "isaret";
            Kaydet(k, "Esya/Sv8Isaret");
        }

        // ================================================================ Seviye 8: Salon — balıklar acıktı mı?
        /// Güdü: yardım etme isteği. Çocuk balıkları beslemeye kararlı: akvaryum sehpasındaki koca yem kutusunu suya boşaltacak.
        /// Kural: çocuk elinin yettiği "yemi" akvaryuma döker; yem yoksa başka yem arar (saksıdan solucan). Tek kalıcı çözüm:
        /// balıklara bugünün öğününü vermek. Doğru: kapaklı dolapta duran haftalık yemliği akvaryumun kapağına koy, yem çizelgesine
        /// bakıp bugünün (yeşil) bölmesini aç → bir tutam yem, balıklar yer, çocuk koşup izler. Mantıklı ama eksik: yem kutusunu
        /// yükseğe/kapalı dolaba kaldırmak → çocuk saksıya yönelir (zincir, yeni 20 sn). Yanlış: yanlış bölme (çift öğün, su bulanır),
        /// kutuyu alçağa koymak, yemliği çocuğa vermek. Gizli (ters köşe): akvaryumun ışığını söndür → balıklar uyur, çocuk "şşş".
        static void Seviye08(BolumVerisi b)
        {
            var balik = Sv8Simge("balik"); var kalp = Sprite_("Simgeler/kalp"); var ay = Sv8Simge("ay");
            Color balikRengi = new(0.98f, 0.55f, 0.18f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("oyun.gorev.akvaryum", "Çocuk balıkları beslemeye kararlı!");
            b.gorevSimge = balik;
            b.bitisYazisi = new Metin("bitis.akvaryum", "Balıklar doydu, akvaryum pırıl pırıl!");
            b.oda = Prefab("Oda/Salon");
            b.kameraYeri = new Vector3(-2.3f, 2.5f, -2.3f); b.kameraAdi = new Metin("kam.salon", "SALON · KAM 1"); b.odaSiniri = OdaSiniri;
            b.cocukElinde = null;
            // Salon B (Bölüm 2 · Seviye 17, 2026-12-14): L oda, sol arka köşe kapalı (iki bölme); akvaryum bölmenin önünde, köşenin
            // içinde, yem çizelgesi bölmede akvaryumun üstünde. Dolap ve raf sağ duvarda, oturma köşesi sağ arkada. T3.
            b.tema = T3;
            b.yerlesimler = new[]
            {
                Bolme(new Vector3(-2.5f, 0, 1.0f), new Vector3(-1.0f, 0, 1.0f)),
                Bolme(new Vector3(-1.0f, 0, 1.0f), new Vector3(-1.0f, 0, 2.5f)),
                new Yerlesim { prefab = Prefab("Mobilya/Raf"), konum = new Vector3(2.35f, 1.4f, 0.5f) },
                // akvaryum bölmenin önünde (önü odaya); yem kutusu sehpanın açık ucunda (0,71 m: çocuk yetişir)
                new Yerlesim { prefab = Prefab("Mobilya/Sv8Akvaryum"), konum = new Vector3(-1.75f, 0, 0.69f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8BalikYemi"), konum = new Vector3(-1.42f, 0.712f, 0.67f) },
                new Yerlesim { prefab = Prefab("Mobilya/Sv8YemCizelgesi"), konum = new Vector3(-1.75f, 1.62f, 0.93f) },
                new Yerlesim { prefab = Prefab("Mobilya/Sv8Saksi"), konum = new Vector3(-0.55f, 0, 1.4f), aci = 20 },
                // kapaklı dolap (çocuk kilitli kapak): içinde haftalık yemlik (tatil için alınmış, henüz kurulmamış)
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(2.27f, 0, -1.3f), aci = 90 },
                new Yerlesim { prefab = Prefab("Esya/Sv8Yemlik"), konum = new Vector3(2.27f, 0.065f, -1.3f), aci = 90 },
                new Yerlesim { prefab = Prefab("Mobilya/Kanepe"), konum = new Vector3(0.75f, 0, 1.9f) },
                Minder("KanepeMinderiSol", "yastik1", new Vector3(0.75f, 0, 1.9f)),
                Minder("KanepeMinderiSag", "yastik2", new Vector3(0.75f, 0, 1.9f)),
                new Yerlesim { prefab = Prefab("Mobilya/Tablo"), konum = new Vector3(-0.2f, 1.5f, 2.45f) },
                new Yerlesim { prefab = Prefab("Mobilya/Lamba"), konum = new Vector3(2.18f, 0, 1.72f) },
                new Yerlesim { prefab = Prefab("Mobilya/Masa"), konum = new Vector3(0.45f, 0, -0.55f) },
                // çözümü değiştirmeyen fizik oyuncakları
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.45f, 0.81f, -0.55f), aci = 15 },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup2", konum = new Vector3(-0.4f, 0.09f, -0.1f), aci = 30, renk = new Color(0.30f, 0.75f, 0.63f, 1f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Ayi"), konum = new Vector3(0.25f, 0.42f, 1.72f), aci = 30 },
            };
            b.cocukYeri = new Vector3(0.2f, 0, -1.6f); b.cocukAci = 320f;
            b.ilkDurum = "yem";

            // her durumda geçerli: bugünün öğünü (doğru), yanlış bölme, ışığı söndürmek (gizli), yemliği çocuğa vermek
            Gecis[] Ortak() => new[]
            {
                new Gecis { olay = OlayTuru.Dokunuldu, esya = "akvaryum", yer = "doydu", sonuc = Sonuc.SonrakiDurum, sonraki = "doydu" },
                new Gecis { olay = OlayTuru.Dokunuldu, esya = "akvaryum", yer = "fazlaYem", sonuc = Sonuc.Kaza, kaza = "fazlaYem", hemen = true }, // geri alınamaz: hemen
                new Gecis { olay = OlayTuru.Dokunuldu, esya = "akvaryumIsigi", yer = "kapali", sonuc = Sonuc.SonrakiDurum, sonraki = "uyuyor", gizli = true },
                new Gecis { olay = OlayTuru.Konuldu, esya = "yemlik", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "yemlikVer", hemen = true },
            };
            var yemGecis = new List<Gecis>();
            // mantıklı ama eksik: kutu yükseğe ya da kapalı dolaba → çocuk yem yerine saksıya yönelir (zincir)
            foreach (var y in new[] { "raf", "yuksek", "dolapKapali" })
                yemGecis.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "yem", yer = y, sonuc = Sonuc.SonrakiDurum, sonraki = "saksi" });
            // yanlış yer (erişim kuralı): çocuk yetişir, kutuya yönelir; düzeltilmezse varınca kaza
            foreach (var y in new[] { "yer", "kanepe", "alcak", "dolap", "dolapIci" })
                yemGecis.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "yem", yer = y, sonuc = Sonuc.Kaza, kaza = "yemAlcak" });
            yemGecis.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "yem", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "yemAlcak", hemen = true });
            yemGecis.AddRange(Ortak());

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "yem", niyetSimge = balik, niyetRenk = balikRengi, hedef = "yem", yaklasma = 0.45f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "yemDoldu",
                    gecisler = yemGecis.ToArray(),
                    ipucuEsya = "yemlik", ipucuYer = "yemlikYeri", ipucuYazisi = new Metin("ipucu.yemlik", "Sağdaki dolaptan haftalık yemliği akvaryumun kapağına koy, sonra çizelgede bugünün rengindeki bölmeyi aç."),
                    ipucuAdimlari = YemIpucu(), // iki adım (2026-12-15): yemlik kapağa, sonra yeşil bölme (tek adımda ikinci hamle hiç parlamıyordu)
                    istek = new[] { "balik" },
                },
                new Durum
                {
                    // yem kutusu ortadan kalktı: "balıklar solucan da yer!" — saksının toprağına
                    planYazisi = new Metin("plan.akvaryumSaksi", "Yem kutusu yok: saksıda solucan arayacak!"), kimlik = "saksi", niyetSimge = Sv8Simge("saksi"), niyetRenk = balikRengi, hedef = "saksi", yaklasma = 0.45f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "toprak",
                    gecisler = Ortak(),
                    ipucuEsya = "yemlik", ipucuYer = "yemlikYeri", ipucuYazisi = new Metin("ipucu.yemlik", "Sağdaki dolaptan haftalık yemliği akvaryumun kapağına koy, sonra çizelgede bugünün rengindeki bölmeyi aç."),
                    ipucuAdimlari = YemIpucu(), // iki adım (2026-12-15): yemlik kapağa, sonra yeşil bölme (tek adımda ikinci hamle hiç parlamıyordu)
                },
                new Durum
                {
                    // bugünün öğünü verildi: çocuk akvaryuma koşar, balıkların yemesini izler
                    planYazisi = new Metin("plan.akvaryumDoydu", "Yem verildi: balıkları izlemeye koşuyor!"), kimlik = "doydu", niyetSimge = kalp, niyetRenk = new Color(0.90f, 0.48f, 0.55f), hedef = "akvaryum", yaklasma = 0.75f, kosar = true,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
                new Durum
                {
                    // ışık söndü, balıklar dibe inip uyudu: çocuk parmak ucunda yaklaşır, "şşş"
                    planYazisi = new Metin("plan.akvaryumUyuyor", "Balıklar uyudu: parmak ucunda yaklaşıyor."), kimlik = "uyuyor", niyetSimge = ay, niyetRenk = new Color(0.42f, 0.48f, 0.72f), hedef = "akvaryum", yaklasma = 0.8f, hizCarpani = 0.55f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "yemDoldu", yazi = new Metin("kaza.yemDoldu", "Bütün kutuyu akvaryuma boşalttı: balıklar yem bulutunda kayboldu!"), kirilan = "yem", yaklasma = 0.45f },
                new Kaza { kimlik = "yemAlcak", yazi = new Metin("kaza.yemAlcak", "Kutuyu buldu, kapak fırladı: halıya yem yağdı!"), kirilan = "yem", yaklasma = 0.4f },
                new Kaza { kimlik = "toprak", yazi = new Metin("kaza.toprak", "Balıklara solucan aradı: saksının toprağı salona yayıldı!"), nereye = "saksi", yaklasma = 0.45f },
                new Kaza { kimlik = "fazlaYem", yazi = new Metin("kaza.fazlaYem", "Yanlış gün! İki öğün birden: akvaryum çorbaya döndü."), nereye = "akvaryum", yaklasma = 0.7f },
                new Kaza { kimlik = "yemlikVer", yazi = new Metin("kaza.yemlikVer", "Haftalık yemlik çocuğun elinde: bir haftanın yemi bir dakikada suda!"), kirilan = "yemlik", yaklasma = 0.4f },
            };
        }

        // ================================================================ Seviye 10: Çocuk odası — uyku vakti firarı (final)
        /// Uyku vakti, çocuğun üç planı var (zincirleme, her plan bozulunca sıradakine geçer; her planda yeni 20 sn ağır çekim):
        ///  1) Kurabiye (dolabın üstündeki teneke kutu, 0,95 m: annem "yetişemez" sandı): kule tepesine ya da kapalı dolaba kaldır.
        ///  2) Pencere (dolaba tırmanıp yıldızlara bakmak için pencereyi açacak): kedi kulesinin tepesindeki pencere anahtarını
        ///     pencere kolunun kilidine tak.
        ///  3) Gece lambası (prizden söküp yatağa götürecek): yastığın altındaki fenere dolaptaki pili tak, fenere dokun (yanar) → çocuk
        ///     koşup feneri alır, sarılır.
        /// Gizli (ters köşe, "zamanı kullan"): duvar saatinin pili bitmiş (7'de durmuş). Tek pil var: saate takıp saati 9'a getir
        /// (uyku çizelgesi: saat 9 = uyku) → çocuk esner, yatağa gider. Pil ya fenere ya saate: oyuncu seçer.
        static void Seviye10(BolumVerisi b)
        {
            var kurabiye = Sprite_("Simgeler/kurabiye"); var yildiz = Sprite_("Simgeler/yildiz3B"); var ampul = Sprite_("Simgeler/ampul"); var ay = Sv8Simge("ay");
            Color gece = new(0.42f, 0.48f, 0.72f);
            b.tur = BolumTuru.Zincirleme;
            b.gorev = new Metin("oyun.gorev.uyku", "Uyku vakti! Ama çocuğun aklında üç plan var...");
            b.gorevSimge = ay;
            b.bitisYazisi = new Metin("bitis.uyku", "İyi geceler! Bütün planlar suya düştü.");
            b.oda = Prefab("Oda/CocukOdasi");
            b.kameraYeri = new Vector3(-1.8f, 2.45f, -1.8f); b.kameraAdi = new Metin("kam.cocukOdasi", "ÇOCUK ODASI · KAM 2"); b.odaSiniri = CocukOdasiSiniri;
            b.cocukElinde = null;
            // Seviye 40F (2026-12-14, §3e): Dünya 1 büyük finali. Gece (T3 karartılmış), gerçek ışıklı fener (B5_Fener), başarıda
            // panodan önce final kutlaması (FinalKutlama: alkış, yükselen altın parıltılar, beş notalık ışıltı)
            b.gece = true; b.tema = T3;
            b.yerlesimler = new[]
            {
                new Yerlesim { prefab = Prefab("Esya/FinalKutlama"), konum = Vector3.zero },
                new Yerlesim { prefab = Prefab("Mobilya/Yatak"), konum = new Vector3(1.38f, 0, 0.88f) },
                // yastığın altında çocuğun gizli feneri (pilsiz; yanınca sıcak huzme)
                new Yerlesim { prefab = Prefab("Esya/B5_Fener"), konum = new Vector3(1.38f, 0.37f, 1.34f), aci = 70 },
                Minder("YatakYastigi", "yatakYastigi", new Vector3(1.38f, 0, 0.88f), 0f, 0.07f),
                new Yerlesim { prefab = Prefab("Mobilya/OvalHali"), konum = new Vector3(-0.3f, 0.002f, 0.4f) },
                // kedi kulesi; tepesinde (1,5 m) pencere anahtarı: annem yüksekte saklıyor
                new Yerlesim { prefab = Prefab("Mobilya/KediKulesi"), konum = new Vector3(-0.2f, 0, 1.7f) },
                new Yerlesim { prefab = Prefab("Esya/Anahtar"), konum = new Vector3(-0.1f, 1.51f, 1.68f), aci = 40 },
                // pencerenin altında kapaklı dolap (0,95 m): üstünde kurabiye kutusu ve masa lambası, içinde yedek pil
                new Yerlesim { prefab = Prefab("Mobilya/KapakliDolap"), konum = new Vector3(-1.05f, 0, 1.78f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8KurabiyeKutusu"), konum = new Vector3(-1.2f, 0.95f, 1.76f), aci = 15 },
                new Yerlesim { prefab = Prefab("Esya/MasaLambasi"), konum = new Vector3(-0.86f, 0.95f, 1.84f) }, // kırılabilir (Temiz ev)
                new Yerlesim { prefab = Prefab("Esya/Pil"), konum = new Vector3(-0.92f, 0.075f, 1.72f), aci = 30 },
                new Yerlesim { prefab = Prefab("Esya/Sv8PencereKolu"), konum = new Vector3(-0.7f, 1.45f, 1.9f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8Isaret"), kimlik = "pencere", konum = new Vector3(-1.05f, 0.95f, 1.6f) },
                // arka duvar: gece lambası (prizde, 0,3 m), uyku çizelgesi ve duvar saati yatağın başında
                new Yerlesim { prefab = Prefab("Esya/Sv8GeceLambasi"), konum = new Vector3(0.55f, 0.3f, 1.985f) },
                new Yerlesim { prefab = Prefab("Mobilya/Sv8UykuCizelgesi"), konum = new Vector3(1.12f, 1.5f, 1.985f) },
                new Yerlesim { prefab = Prefab("Esya/Sv8DuvarSaati"), konum = new Vector3(1.68f, 1.62f, 1.97f) },
                // canlılık: halının kenarında uyuklayan kedi, yumak ve küp (çözümü değiştirmez)
                new Yerlesim { prefab = Prefab("Karakter/Kedi"), konum = new Vector3(-1.3f, 0.01f, -0.3f), aci = 60 },
                new Yerlesim { prefab = Prefab("Oyuncak/Yumak"), konum = new Vector3(-0.85f, 0.075f, -0.8f) },
                new Yerlesim { prefab = Prefab("Oyuncak/Kup"), kimlik = "kup1", konum = new Vector3(0.1f, 0.09f, -0.2f), aci = 20 },
            };
            b.cocukYeri = new Vector3(0.9f, 0, -1.2f); b.cocukAci = 325f;
            b.ilkDurum = "kurabiye";

            // gizli, her planda: saat 9 olunca çocuk esner, yatağa gider
            Gecis Saat() => new Gecis { olay = OlayTuru.Dokunuldu, esya = "saat", yer = "9", sonuc = Sonuc.SonrakiDurum, sonraki = "uyku", gizli = true };

            var kurabiyeGecis = new List<Gecis>();
            foreach (var y in new[] { "kule", "yuksek", "dolapKapali" })
                kurabiyeGecis.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "kurabiye", yer = y, sonuc = Sonuc.SonrakiDurum, sonraki = "pencere" });
            foreach (var y in new[] { "yer", "hali", "alcak", "dolap", "dolapIci" })
                kurabiyeGecis.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "kurabiye", yer = y, sonuc = Sonuc.Kaza, kaza = "kurabiyeAlcak" });
            kurabiyeGecis.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "kurabiye", yer = "yatak", sonuc = Sonuc.Kaza, kaza = "kurabiyeYatak" });
            kurabiyeGecis.Add(new Gecis { olay = OlayTuru.Konuldu, esya = "kurabiye", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "kurabiyeAlcak", hemen = true });
            kurabiyeGecis.Add(Saat());

            b.durumlar = new[]
            {
                new Durum
                {
                    kimlik = "kurabiye", niyetSimge = kurabiye, niyetRenk = new Color(0.85f, 0.60f, 0.35f), hedef = "kurabiye", yaklasma = 0.5f, hizCarpani = 0.7f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "kurabiye",
                    gecisler = kurabiyeGecis.ToArray(),
                    ipucuEsya = "kurabiye", ipucuYer = "kule", ipucuYazisi = new Metin("ipucu.kurabiye10", "Kurabiye kutusunu kedi kulesinin tepesine kaldır."),
                },
                new Durum
                {
                    planYazisi = new Metin("plan.uykuPencere", "Kurabiye yok: pencereden yıldızlara bakacak!"), kimlik = "pencere", niyetSimge = yildiz, niyetRenk = new Color(0.95f, 0.78f, 0.30f), hedef = "pencere", yaklasma = 0.5f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "pencere",
                    gecisler = new[]
                    {
                        new Gecis { olay = OlayTuru.Konuldu, esya = "anahtar", yer = "pencereKilidi", sonuc = Sonuc.SonrakiDurum, sonraki = "lamba" },
                        new Gecis { olay = OlayTuru.Konuldu, esya = "anahtar", yer = "cocuk", sonuc = Sonuc.Kaza, kaza = "anahtarVer", hemen = true },
                        Saat(),
                    },
                    ipucuEsya = "anahtar", ipucuYer = "pencereKilidi", ipucuYazisi = new Metin("ipucu.pencere", "Kedi kulesinin tepesindeki anahtarı pencere kolunun kilidine tak."),
                },
                new Durum
                {
                    planYazisi = new Metin("plan.uykuLamba", "Şimdi gece lambasına gidiyor!"), kimlik = "lamba", niyetSimge = ampul, niyetRenk = new Color(0.98f, 0.82f, 0.40f), hedef = "geceLambasi", yaklasma = 0.42f, hizCarpani = 0.8f,
                    agirCekim = 20f, agirCekimMesafe = 2.5f, varinca = Varis.Kaza, sureDolunca = "lambaSokuldu",
                    gecisler = new[]
                    {
                        // pilli fener yandı: çocuk lambayı bırakır, fenere koşar, alır, sarılır
                        new Gecis { olay = OlayTuru.Dokunuldu, esya = "fener", yer = "calisti", sonuc = Sonuc.Basari, alir = true },
                        Saat(),
                    },
                    ipucuEsya = "pil", ipucuYer = "fenerPil",
                    ipucuAdimlari = new[] { new IpucuAdim("pil", "fenerPil", new Metin("ipucu.pil", "Dolaptaki pili yastığın altındaki fenere tak.")), new IpucuAdim("fener", null, new Metin("ipucu.fener", "Fenere dokunup yak.")) },
                },
                new Durum
                {
                    // saat 9: çocuk esner, ağır ağır yatağına gider
                    planYazisi = new Metin("plan.uykuYatak", "Saat dokuz: esneyerek yatağına gidiyor."), kimlik = "uyku", niyetSimge = ay, niyetRenk = gece, hedef = "yatakKenari", yaklasma = 0.6f, hizCarpani = 0.6f,
                    varinca = Varis.Basari, gecisler = new Gecis[0],
                },
            };
            b.kazalar = new[]
            {
                new Kaza { kimlik = "kurabiye", yazi = new Metin("kaza.kurabiye", "Kutuya uzandı, kapak fırladı: kurabiye yağmuru!"), kirilan = "kurabiye", yaklasma = 0.45f },
                new Kaza { kimlik = "kurabiyeAlcak", yazi = new Metin("kaza.kurabiyeAlcak", "Kutu yetişilecek yerdeydi: halı kırıntı tarlası oldu!"), kirilan = "kurabiye", yaklasma = 0.4f },
                new Kaza { kimlik = "kurabiyeYatak", yazi = new Metin("kaza.kurabiyeYatak", "Yatakta kurabiye partisi: çarşaf kırıntı denizi!"), kirilan = "kurabiye", nereye = "yatakKenari", yaklasma = 0.7f },
                new Kaza { kimlik = "pencere", yazi = new Metin("kaza.pencere", "Dolaba tırmandı, pencereyi ardına kadar açtı: rüzgâr perdeleri uçurdu!"), nereye = "pencere", yaklasma = 0.45f },
                new Kaza { kimlik = "anahtarVer", yazi = new Metin("kaza.anahtarVer", "Anahtar çocukta: kilidi kendisi açtı, terlikler bahçeye uçtu!"), nereye = "pencere", yaklasma = 0.45f },
                new Kaza { kimlik = "lambaSokuldu", yazi = new Metin("kaza.lambaSokuldu", "Pıt! Gece lambasını prizden çekerken sigorta attı: oda zifiri karanlık!"), nereye = "geceLambasi", yaklasma = 0.38f, efekt = KazaEfekti.Sigorta },
            };
        }
    }
}
