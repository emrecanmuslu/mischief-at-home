using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// KAM 2 yan odasının temaları (A3b, 2026-12-22). Yan oda (Mobilya/D2_YanOda) tek prefab; her tema bir grup ("Tema_balkon"...):
    /// zemin, görünen iki duvar (arka +z, sağ +x) ve o odaya özgü süsler. Bölüm yerleşiminin durumu "tema=ad" ile seçilir (YanOdaTema).
    /// Ortak: sol duvar (ana odaya açılan kapı), ön duvar, tavan. Süsler duvarda ve bölüm eşyalarının sınırlarının dışında durur
    /// (her bölümün yan oda eşyaları ölçülerek yerleştirildi); çarpışmasız süslerin adı "Dekor" ile başlar. Işık, Update yok.
    /// Temalar: oda (varsayılan), balkon, veranda, cati, kiler, banyo, yatak, mutfak, salon.
    /// </summary>
    public static partial class SahneKurucu
    {
        const float YOR = 1.6f, YOH = 2.7f;

        static Transform[] YanOdaTemalari(Transform oda) => new[]
        {
            YTOda(oda), YTBalkon(oda), YTVeranda(oda), YTCati(oda), YTKiler(oda), YTBanyo(oda), YTYatak(oda), YTMutfak(oda), YTSalon(oda)
        };

        // ------------------------------------------------------------------ yardımcılar

        static Transform YTGrup(Transform oda, string ad) => Bos("Tema_" + ad, oda, Vector3.zero, oda.gameObject.layer);

        /// Zemin + derzler (zAralik: z boyunca sıralı çizgiler, x'e paralel; xAralik: x boyunca sıralı, z'ye paralel).
        static void YTZemin(Transform g, Color c, KM m, float zAralik, float xAralik)
        {
            Kutu(g, "Zemin", new Vector3(2 * YOR, 0.3f, 2 * YOR), 0.02f, m, c, new Vector3(0f, -0.15f, 0f), true);
            var d = D23Ton(c, 0.78f);
            if (zAralik > 0f)
                for (int i = 1; -YOR + i * zAralik < YOR - 0.05f; i++)
                    Kutu(g, "Derz", new Vector3(2 * YOR, 0.004f, 0.012f), 0f, KM.Duz, d, new Vector3(0f, 0.002f, -YOR + i * zAralik), false);
            if (xAralik > 0f)
                for (int i = 1; -YOR + i * xAralik < YOR - 0.05f; i++)
                    Kutu(g, "Derz", new Vector3(0.012f, 0.004f, 2 * YOR), 0f, KM.Duz, d, new Vector3(-YOR + i * xAralik, 0.002f, 0f), false);
        }

        static void YTDuvarlar(Transform g, Color arka, Color sag, Color sup, float sagYuk = YOH)
        {
            Kutu(g, "DuvarArka", new Vector3(2 * YOR, YOH, 0.3f), 0.02f, KM.Duz, arka, new Vector3(0f, YOH / 2f, YOR + 0.15f), true);
            Kutu(g, "DuvarSag", new Vector3(0.3f, sagYuk, 2 * YOR + 0.3f), 0.02f, KM.Duz, sag, new Vector3(YOR + 0.15f, sagYuk / 2f, 0.15f), true);
            if (sup.a > 0f)
            {
                Kutu(g, "Supurgelik", new Vector3(2 * YOR, 0.09f, 0.04f), 0.05f, KM.Duz, sup, new Vector3(0f, 0.045f, YOR - 0.02f), true);
                D23SagSerit(g, "SupurgelikSag", YOR, -YOR, YOR - 0.04f, 0.045f, 0.09f, 0.04f, sup, true);
            }
        }

        /// Sağ duvar yüzü: arka duvar gibi düşünülür (yerel x = -dünya z, yerel z = dünya x; duvar yerel z = 1,6'da).
        static Transform YTSagYuz(Transform g)
        {
            var t = Bos("SagYuz", g, Vector3.zero, g.gameObject.layer); t.localRotation = Quaternion.Euler(0f, 90f, 0f); return t;
        }

        /// Duvar penceresi (u yüzünde, x boyunca, y merkez): kasa, cam, denizlik, manzara + perde. Perde rengi manzara PNG'sinin
        /// başka odalardaki rengiyle aynı verilmeli (perde malzemesi PNG adına göre paylaşılır).
        static void YTPencere(Transform u, string png, float x, float y, Vector2 boy, Color perde)
        {
            var beyaz = new Color(0.95f, 0.94f, 0.90f);
            Kutu(u, "PencereCerceve", new Vector3(boy.x + 0.14f, boy.y + 0.14f, 0.05f), 0.06f, KM.Duz, beyaz, new Vector3(x, y, YOR + 0.01f), false);
            Kutu(u, "Pencere", new Vector3(boy.x, boy.y, 0.08f), 0.08f, KM.Duz, new Color(0.62f, 0.80f, 0.88f), new Vector3(x, y, YOR - 0.02f), false);
            Kutu(u, "PencereEsik", new Vector3(boy.x + 0.22f, 0.04f, 0.1f), 0.2f, KM.Duz, beyaz, new Vector3(x, y - boy.y / 2f - 0.07f, YOR - 0.05f), false);
            PencereSusu(u, png, new Vector3(x, y, YOR - 0.06f), boy, perde);
        }

        /// Çerçeveli resim (u yüzünde): dış çerçeve + iki ya da üç renk bandı (manzara/portre izlenimi).
        static void YTResim(Transform u, float x, float y, Vector2 boy, Color cerceve, params Color[] bantlar)
        {
            Kutu(u, "DekorCerceve", new Vector3(boy.x, boy.y, 0.035f), 0.1f, KM.Ahsap, cerceve, new Vector3(x, y, YOR - 0.0175f), false);
            float ic = boy.y - 0.1f, h = ic / bantlar.Length;
            for (int i = 0; i < bantlar.Length; i++)
                Kutu(u, "DekorTuval", new Vector3(boy.x - 0.1f, h, 0.01f), 0.02f, KM.Duz, bantlar[i], new Vector3(x, y + ic / 2f - h * (i + 0.5f), YOR - 0.038f), false);
        }

        /// Kavanoz (kapaklı), raf üstünde: taban y.
        static void YTKavanoz(Transform u, float x, float taban, float z, float h, Color ic)
        {
            Kutu(u, "DekorKavanoz", new Vector3(0.1f, h, 0.1f), 0.45f, KM.Duz, ic, new Vector3(x, taban + h / 2f, z), false);
            Kutu(u, "DekorKavanozKapak", new Vector3(0.105f, 0.03f, 0.105f), 0.3f, KM.Duz, new Color(0.86f, 0.84f, 0.78f), new Vector3(x, taban + h + 0.015f, z), false);
        }

        /// Duvar rafı (u yüzünde, x0..x1, üst yüz y), konsollarıyla; derinlik d.
        static void YTRaf(Transform u, float x0, float x1, float y, float d, Color ahsap)
        {
            Kutu(u, "DekorRaf", new Vector3(x1 - x0, 0.035f, d), 0.1f, KM.Ahsap, ahsap, new Vector3((x0 + x1) / 2f, y - 0.0175f, YOR - d / 2f), true);
            int n = x1 - x0 > 1.2f ? 3 : 2;
            for (int i = 0; i < n; i++)
            {
                float x = Mathf.Lerp(x0 + 0.12f, x1 - 0.12f, n == 1 ? 0.5f : i / (float)(n - 1));
                Kutu(u, "DekorRafKonsol", new Vector3(0.03f, 0.13f, d - 0.06f), 0.1f, KM.Ahsap, D23Ton(ahsap, 0.82f), new Vector3(x, y - 0.1f, YOR - (d - 0.06f) / 2f), false);
            }
        }

        // ------------------------------------------------------------------ oda (varsayılan; eski genel yan oda, plaj süsü yok)

        static Transform YTOda(Transform oda)
        {
            Color zemin = new(0.72f, 0.54f, 0.38f), duvarA = new(0.90f, 0.82f, 0.70f), duvarB = new(0.84f, 0.75f, 0.64f), sup = new(0.48f, 0.32f, 0.22f);
            Color ahsap = new(0.56f, 0.40f, 0.28f);
            var g = YTGrup(oda, "oda");
            YTZemin(g, zemin, KM.Duz, 0.4f, 0f);
            YTDuvarlar(g, duvarA, duvarB, sup);
            YTPencere(g, "Pencere_Cati", 0.55f, 1.55f, new Vector2(0.9f, 0.8f), new Color(0.66f, 0.54f, 0.40f));
            YTRaf(g, -1.25f, -0.45f, 1.72f, 0.22f, ahsap);
            Color[] kav = { new(0.86f, 0.52f, 0.36f), new(0.62f, 0.74f, 0.52f), new(0.92f, 0.78f, 0.42f) };
            for (int i = 0; i < 3; i++) YTKavanoz(g, -1.12f + i * 0.14f, 1.72f, YOR - 0.12f, 0.14f + i % 2 * 0.04f, kav[i]);
            Color[] kitap = { new(0.36f, 0.50f, 0.62f), new(0.72f, 0.36f, 0.32f), new(0.82f, 0.70f, 0.46f) };
            for (int i = 0; i < 3; i++)
                Kutu(g, "DekorKitap", new Vector3(0.05f, 0.22f - i * 0.02f, 0.16f), 0.1f, KM.Duz, kitap[i], new Vector3(-0.68f + i * 0.055f, 1.72f + (0.22f - i * 0.02f) / 2f, YOR - 0.12f), false);
            var s = YTSagYuz(g);
            YTResim(s, 0.45f, 1.62f, new Vector2(0.66f, 0.5f), new Color(0.92f, 0.89f, 0.82f),
                new Color(0.72f, 0.82f, 0.86f), new Color(0.50f, 0.64f, 0.42f), new Color(0.66f, 0.58f, 0.36f));
            return g;
        }

        // ------------------------------------------------------------------ balkon (45, 80)

        /// Terakota karo; arka: evin dış cephesi (sağa ve aşağı uzar), alüminyum balkon kapısı (cam üst + vasistas; S80'in buğulu camı
        /// ve kilidi tam bu kapıya oturur: cam x 0,27..0,93, y 1,0..1,55; kilit kasanın solunda), aplik, duvar saksısı. Sağ: demir
        /// korkuluk + ahşap küpeşte, dışa asılı saksılıklar; aşağıda avlu ve ağaç tepeleri, Balkon_Arka manzarası.
        static Transform YTBalkon(Transform oda)
        {
            Color karo = new(0.78f, 0.52f, 0.38f), siva = new(0.94f, 0.89f, 0.79f), demir = new(0.26f, 0.26f, 0.27f), ahsap = new(0.55f, 0.36f, 0.24f);
            Color alu = new(0.90f, 0.89f, 0.86f), krem = new(0.93f, 0.91f, 0.86f), icKoyu = new(0.30f, 0.24f, 0.20f);
            var g = YTGrup(oda, "balkon");
            YTZemin(g, karo, KM.Duz, 0.4f, 0.4f);
            Kutu(g, "DekorPlakAlin", new Vector3(0.08f, 0.26f, 2 * YOR), 0.1f, KM.Duz, krem, new Vector3(YOR + 0.04f, -0.13f, 0f), false);
            // cephe: x -1,6..2,8; y -3..2,7
            Kutu(g, "DuvarArka", new Vector3(2 * YOR + 1.2f, YOH + 3f, 0.3f), 0.02f, KM.Duz, siva, new Vector3(0.6f, (YOH - 3f) / 2f, YOR + 0.15f), true);
            Kutu(g, "DekorKusak", new Vector3(2 * YOR + 1.2f, 0.07f, 0.04f), 0.2f, KM.Duz, krem, new Vector3(0.6f, 2.38f, YOR - 0.02f), false);
            Kutu(g, "DekorKusakAlt", new Vector3(1.2f, 0.07f, 0.04f), 0.2f, KM.Duz, krem, new Vector3(2.2f, -0.06f, YOR - 0.02f), false);
            Kutu(g, "Supurgelik", new Vector3(2 * YOR, 0.07f, 0.03f), 0.05f, KM.Duz, D23Ton(karo, 0.85f), new Vector3(0f, 0.035f, YOR - 0.015f), true);
            // balkon kapısı: kasa (x 0,08..1,12), koyu iç, kanat kayıtları, alt dolu panel, camlar
            Kutu(g, "DekorKasa", new Vector3(0.1f, 2.1f, 0.06f), 0.1f, KM.Duz, alu, new Vector3(0.13f, 1.05f, YOR - 0.03f), false);
            Kutu(g, "DekorKasa", new Vector3(0.1f, 2.1f, 0.06f), 0.1f, KM.Duz, alu, new Vector3(1.07f, 1.05f, YOR - 0.03f), false);
            Kutu(g, "DekorKasa", new Vector3(1.04f, 0.08f, 0.06f), 0.1f, KM.Duz, alu, new Vector3(0.6f, 2.07f, YOR - 0.03f), false);
            Kutu(g, "DekorKapiIc", new Vector3(0.84f, 2.01f, 0.01f), 0.02f, KM.Duz, icKoyu, new Vector3(0.6f, 1.025f, YOR - 0.005f), false);
            foreach (float x in new[] { 0.225f, 0.975f })
                Kutu(g, "DekorKanat", new Vector3(0.09f, 2.01f, 0.04f), 0.15f, KM.Duz, alu, new Vector3(x, 1.025f, YOR - 0.025f), false);
            Kutu(g, "DekorKanatPanel", new Vector3(0.66f, 0.93f, 0.03f), 0.08f, KM.Duz, alu, new Vector3(0.6f, 0.485f, YOR - 0.02f), false);
            foreach (var (y, h) in new[] { (0.975f, 0.05f), (1.575f, 0.05f), (1.99f, 0.08f) })
                Kutu(g, "DekorKanat", new Vector3(0.66f, h, 0.04f), 0.15f, KM.Duz, alu, new Vector3(0.6f, y, YOR - 0.025f), false);
            BhcSaydam(g, "DekorCam", new Vector3(0.66f, 0.55f, 0.008f), new Color(0.72f, 0.85f, 0.88f, 0.30f), new Vector3(0.6f, 1.275f, YOR - 0.012f));
            BhcSaydam(g, "DekorCam", new Vector3(0.66f, 0.34f, 0.008f), new Color(0.72f, 0.85f, 0.88f, 0.30f), new Vector3(0.6f, 1.78f, YOR - 0.012f));
            Kutu(g, "DekorKapiKolu", new Vector3(0.025f, 0.16f, 0.03f), 0.4f, KM.Plastik, demir, new Vector3(0.225f, 1.0f, YOR - 0.06f), false);
            // aplik ve duvar saksısı
            Kutu(g, "DekorAplik", new Vector3(0.12f, 0.2f, 0.1f), 0.3f, KM.Plastik, new Color(0.30f, 0.28f, 0.26f), new Vector3(-0.7f, 2.0f, YOR - 0.05f), false);
            Kutu(g, "DekorAplikCam", new Vector3(0.08f, 0.12f, 0.06f), 0.4f, KM.Plastik, new Color(1f, 0.90f, 0.62f), new Vector3(-0.7f, 1.99f, YOR - 0.09f), false);
            Kutu(g, "DekorSaksi", new Vector3(0.36f, 0.16f, 0.14f), 0.25f, KM.Duz, new Color(0.72f, 0.42f, 0.30f), new Vector3(-1.15f, 1.32f, YOR - 0.07f), false);
            Kutu(g, "DekorSaksiYaprak", new Vector3(0.36f, 0.1f, 0.13f), 0.5f, KM.Duz, new Color(0.36f, 0.52f, 0.30f), new Vector3(-1.15f, 1.44f, YOR - 0.07f), false);
            Color[] cicek = { new(0.72f, 0.20f, 0.20f), new(0.94f, 0.92f, 0.86f), new(0.86f, 0.46f, 0.36f) };
            for (int k = 0; k < 4; k++)
                Kutu(g, "DekorCicek", new Vector3(0.07f, 0.06f, 0.07f), 0.5f, KM.Duz, cicek[k % 3], new Vector3(-1.27f + k * 0.08f, 1.5f, YOR - 0.07f + (k % 2) * 0.03f - 0.015f), false);
            // sağ: korkuluk (x 1,56; z -1,6..1,58)
            float kx = YOR - 0.04f, z0 = -YOR, z1 = YOR - 0.02f, L = z1 - z0, zo = (z0 + z1) / 2f;
            Kutu(g, "DekorKorkulukAlt", new Vector3(0.04f, 0.04f, L), 0.2f, KM.Plastik, demir, new Vector3(kx, 0.07f, zo), false);
            Kutu(g, "DekorKorkulukUst", new Vector3(0.04f, 0.035f, L), 0.2f, KM.Plastik, demir, new Vector3(kx, 0.99f, zo), false);
            Kutu(g, "DekorKupeste", new Vector3(0.09f, 0.05f, L), 0.3f, KM.Ahsap, ahsap, new Vector3(kx, 1.035f, zo), true);
            int n = Mathf.RoundToInt(L / 0.13f);
            for (int i = 1; i < n; i++) Kutu(g, "DekorKorkulukCubuk", new Vector3(0.022f, 0.92f, 0.022f), 0.3f, KM.Plastik, demir, new Vector3(kx, 0.53f, z0 + L * i / n), false);
            Kutu(g, "DekorKorkulukDirek", new Vector3(0.05f, 1.0f, 0.05f), 0.3f, KM.Plastik, demir, new Vector3(kx, 0.5f, z0 + 0.025f), false);
            KutuCarpisma(g, "KorkulukCarpisma", new Vector3(kx, 0.6f, zo), new Vector3(0.1f, 1.2f, L));
            D23Sinir(g, "KorkulukSinir", new Vector3(kx, 1.6f, zo), new Vector3(0.1f, 3.2f, L));
            // dışa asılı saksılıklar
            for (int s = 0; s < 3; s++)
            {
                float z = -1.05f + s * 1.05f, sx = YOR + 0.13f;
                Kutu(g, "DekorSaksilik", new Vector3(0.18f, 0.18f, 0.8f), 0.2f, KM.Duz, new Color(0.72f, 0.42f, 0.30f), new Vector3(sx, 0.9f, z), true);
                Kutu(g, "DekorSaksilikYaprak", new Vector3(0.18f, 0.09f, 0.78f), 0.5f, KM.Duz, new Color(0.36f, 0.52f, 0.30f), new Vector3(sx, 1.02f, z), false);
                foreach (float dz in new[] { -0.28f, 0.28f })
                    Kutu(g, "DekorSaksilikKanca", new Vector3(0.12f, 0.02f, 0.02f), 0.3f, KM.Plastik, demir, new Vector3(YOR + 0.04f, 1.068f, z + dz), false);
                for (int k = 0; k < 5; k++)
                    Kutu(g, "DekorSaksilikCicek", new Vector3(0.09f, 0.07f, 0.09f), 0.5f, KM.Duz, cicek[(s + k) % 3], new Vector3(sx + ((k % 2) * 2 - 1) * 0.035f, 1.08f, z - 0.3f + k * 0.15f), false);
            }
            // aşağıda avlu, ağaç tepeleri; manzara
            Kutu(g, "DekorAvlu", new Vector3(9f, 0.1f, 10f), 0.02f, KM.Duz, new Color(0.50f, 0.63f, 0.40f), new Vector3(6f, -3.05f, -0.5f), false);
            foreach (var (p, s) in new[] { (new Vector3(3.4f, -1.7f, -1.1f), 1.6f), (new Vector3(3.1f, -2.0f, 0.5f), 1.3f), (new Vector3(4.6f, -2.2f, -2.6f), 1.4f) })
            {
                Kutu(g, "DekorAgacGovde", new Vector3(0.18f, p.y + 3f, 0.18f), 0.3f, KM.Duz, new Color(0.42f, 0.31f, 0.22f), new Vector3(p.x, (p.y - 3f) / 2f, p.z), false);
                Kutu(g, "DekorAgacTepe", new Vector3(s, s * 0.8f, s), 0.5f, KM.Duz, new Color(0.38f, 0.56f, 0.32f), p, true);
            }
            D23Manzara(g, "Balkon_Arka", "Sag", new Vector3(8f, 1.5f, -0.5f), 90f, new Vector2(20f, 13f));
            D23Manzara(g, "Balkon_Arka", "On", new Vector3(3f, 1.5f, -6f), 180f, new Vector2(16f, 13f));
            return g;
        }

        // ------------------------------------------------------------------ veranda (93, 108, 118)

        /// Ahşap güverte; arka: evin bindirme tahtalı dış cephesi, kepenkli pencere, fener, asma saksı. Sağ: ahşap çıtalı korkuluk,
        /// ötede çimen, çalılar ve Veranda_Arka manzarası. (Şezlong x ≤ 1,52; korkuluk direkleri x ≥ 1,535.)
        static Transform YTVeranda(Transform oda)
        {
            Color guverte = new(0.62f, 0.45f, 0.31f), cephe = new(0.84f, 0.82f, 0.74f), beyaz = new(0.94f, 0.93f, 0.88f);
            Color kepenk = new(0.33f, 0.46f, 0.44f), cit = new(0.74f, 0.60f, 0.44f), metal = new(0.24f, 0.24f, 0.25f);
            var g = YTGrup(oda, "veranda");
            YTZemin(g, guverte, KM.Ahsap, 0.2f, 0f);
            Kutu(g, "DekorAlin", new Vector3(0.06f, 0.45f, 2 * YOR), 0.1f, KM.Ahsap, D23Ton(guverte, 0.8f), new Vector3(YOR + 0.03f, -0.225f, 0f), false);
            // cephe: x -1,6..2,6; y -0,45..2,7; bindirme çizgileri
            Kutu(g, "DuvarArka", new Vector3(2 * YOR + 1f, YOH + 0.45f, 0.3f), 0.02f, KM.Duz, cephe, new Vector3(0.5f, (YOH - 0.45f) / 2f, YOR + 0.15f), true);
            // pencere (x -0,85; y 1,45; 0,7 x 0,8) + kepenkler; bindirme çizgileri pencere boşluğunda kesilir
            const float PX = -0.85f, PY = 1.45f, PW = 0.7f, PH = 0.8f;
            float bx0 = PX - PW / 2f - 0.09f, bx1 = PX + PW / 2f + 0.09f, cx0 = -YOR + 0.1f, cx1 = 2 * YOR + 1f - YOR;
            for (int i = 0; i < 13; i++)
            {
                float y = 0.2f * (i + 1);
                bool kes = y > PY - PH / 2f - 0.1f && y < PY + PH / 2f + 0.1f;
                foreach (var (a, b) in kes ? new[] { (cx0, bx0), (bx1, cx1) } : new[] { (cx0, cx1) })
                    Kutu(g, "DekorBindirme", new Vector3(b - a, 0.02f, 0.012f), 0.1f, KM.Duz, D23Ton(cephe, 0.86f), new Vector3((a + b) / 2f, y, YOR - 0.006f), false);
            }
            Kutu(g, "DekorKoseTahta", new Vector3(0.1f, YOH, 0.03f), 0.1f, KM.Duz, beyaz, new Vector3(-YOR + 0.05f, YOH / 2f, YOR - 0.015f), false);
            Kutu(g, "Supurgelik", new Vector3(2 * YOR, 0.08f, 0.03f), 0.05f, KM.Duz, beyaz, new Vector3(0f, 0.04f, YOR - 0.015f), true);
            Kutu(g, "DekorPencereIc", new Vector3(PW, PH, 0.01f), 0.02f, KM.Duz, new Color(0.34f, 0.29f, 0.25f), new Vector3(PX, PY, YOR - 0.005f), false);
            Kutu(g, "DekorPerdeIc", new Vector3(PW * 0.3f, PH - 0.06f, 0.006f), 0.1f, KM.Duz, new Color(0.86f, 0.80f, 0.66f), new Vector3(PX - PW * 0.33f, PY, YOR - 0.012f), false);
            Kutu(g, "DekorPerdeIc", new Vector3(PW * 0.3f, PH - 0.06f, 0.006f), 0.1f, KM.Duz, new Color(0.86f, 0.80f, 0.66f), new Vector3(PX + PW * 0.33f, PY, YOR - 0.012f), false);
            BhcSaydam(g, "DekorCam", new Vector3(PW, PH, 0.008f), new Color(0.72f, 0.85f, 0.88f, 0.28f), new Vector3(PX, PY, YOR - 0.02f));
            Kutu(g, "DekorPencereKayit", new Vector3(0.04f, PH, 0.03f), 0.2f, KM.Duz, beyaz, new Vector3(PX, PY, YOR - 0.03f), false);
            Kutu(g, "DekorPencereKayit", new Vector3(PW, 0.04f, 0.03f), 0.2f, KM.Duz, beyaz, new Vector3(PX, PY + 0.1f, YOR - 0.03f), false);
            foreach (var (x, y, w, h) in new[] { (PX, PY + PH / 2f + 0.04f, PW + 0.16f, 0.08f), (PX, PY - PH / 2f - 0.04f, PW + 0.2f, 0.08f), (PX - PW / 2f - 0.04f, PY, 0.08f, PH), (PX + PW / 2f + 0.04f, PY, 0.08f, PH) })
                Kutu(g, "DekorPencereKasa", new Vector3(w, h, 0.05f), 0.15f, KM.Duz, beyaz, new Vector3(x, y, YOR - 0.025f), false);
            foreach (int yon in new[] { -1, 1 })
            {
                float kx = PX + yon * (PW / 2f + 0.08f + 0.17f);
                Kutu(g, "DekorKepenk", new Vector3(0.32f, PH + 0.06f, 0.03f), 0.12f, KM.Duz, kepenk, new Vector3(kx, PY, YOR - 0.015f), false);
                for (int i = 0; i < 6; i++)
                    Kutu(g, "DekorKepenkCita", new Vector3(0.26f, 0.025f, 0.012f), 0.2f, KM.Duz, D23Ton(kepenk, 0.8f), new Vector3(kx, PY - 0.3f + i * 0.12f, YOR - 0.036f), false);
            }
            // fener ve asma saksı
            Kutu(g, "DekorFenerKol", new Vector3(0.03f, 0.03f, 0.16f), 0.3f, KM.Plastik, metal, new Vector3(0.55f, 2.12f, YOR - 0.08f), false);
            Kutu(g, "DekorFener", new Vector3(0.14f, 0.2f, 0.14f), 0.2f, KM.Plastik, metal, new Vector3(0.55f, 1.98f, YOR - 0.16f), false);
            Kutu(g, "DekorFenerCam", new Vector3(0.1f, 0.13f, 0.15f), 0.3f, KM.Plastik, new Color(1f, 0.88f, 0.58f), new Vector3(0.55f, 1.98f, YOR - 0.16f), false);
            Kutu(g, "DekorFenerCam", new Vector3(0.15f, 0.13f, 0.1f), 0.3f, KM.Plastik, new Color(1f, 0.88f, 0.58f), new Vector3(0.55f, 1.98f, YOR - 0.16f), false);
            Kutu(g, "DekorSaksiKol", new Vector3(0.03f, 0.03f, 0.3f), 0.3f, KM.Plastik, metal, new Vector3(1.25f, 2.2f, YOR - 0.15f), false);
            Kutu(g, "DekorSaksiIp", new Vector3(0.01f, 0.36f, 0.01f), 0f, KM.Duz, new Color(0.62f, 0.52f, 0.38f), new Vector3(1.25f, 2.02f, YOR - 0.28f), false);
            Kutu(g, "DekorAsmaSaksi", new Vector3(0.2f, 0.16f, 0.2f), 0.4f, KM.Duz, new Color(0.70f, 0.42f, 0.30f), new Vector3(1.25f, 1.78f, YOR - 0.28f), false);
            Kutu(g, "DekorAsmaYaprak", new Vector3(0.3f, 0.14f, 0.3f), 0.5f, KM.Duz, new Color(0.36f, 0.54f, 0.32f), new Vector3(1.25f, 1.88f, YOR - 0.28f), false);
            for (int i = 0; i < 4; i++) // sarkan sarmaşık yaprakları
                Kutu(g, "DekorAsmaYaprak", new Vector3(0.07f, 0.05f, 0.07f), 0.5f, KM.Duz, new Color(0.40f, 0.58f, 0.34f), new Vector3(1.13f + (i % 2) * 0.03f, 1.74f - i * 0.065f, YOR - 0.2f - (i % 2) * 0.04f), false);
            // sağ: ahşap korkuluk (x 1,57)
            float kxk = YOR - 0.03f, z0 = -YOR + 0.035f, z1 = YOR - 0.035f, L = z1 - z0, zo = (z0 + z1) / 2f;
            foreach (float z in new[] { z0, -0.52f, 0.52f, z1 })
                Kutu(g, "DekorDirek", new Vector3(0.07f, 1.0f, 0.07f), 0.15f, KM.Ahsap, cit, new Vector3(kxk, 0.5f, z), true);
            Kutu(g, "DekorTirabzan", new Vector3(0.1f, 0.05f, L + 0.07f), 0.3f, KM.Ahsap, D23Ton(cit, 0.92f), new Vector3(kxk, 1.02f, zo), true);
            Kutu(g, "DekorAltKusak", new Vector3(0.05f, 0.05f, L), 0.2f, KM.Ahsap, cit, new Vector3(kxk, 0.12f, zo), false);
            for (int i = 0; i < 20; i++)
            {
                float z = z0 + 0.08f + i * (L - 0.16f) / 19f;
                if (Mathf.Abs(z + 0.52f) < 0.06f || Mathf.Abs(z - 0.52f) < 0.06f) continue;
                Kutu(g, "DekorCita", new Vector3(0.025f, 0.85f, 0.06f), 0.2f, KM.Ahsap, cit, new Vector3(kxk, 0.57f, z), false);
            }
            KutuCarpisma(g, "KorkulukCarpisma", new Vector3(kxk, 0.6f, zo), new Vector3(0.1f, 1.2f, L));
            D23Sinir(g, "KorkulukSinir", new Vector3(kxk, 1.6f, zo), new Vector3(0.1f, 3.2f, L));
            // ötesi: çimen, çalılar, manzara
            Kutu(g, "DekorCimen", new Vector3(8f, 0.1f, 10f), 0.02f, KM.Duz, new Color(0.52f, 0.62f, 0.38f), new Vector3(5.6f, -0.5f, -0.5f), false);
            foreach (var (p, s) in new[] { (new Vector3(2.1f, -0.2f, -1.2f), 0.7f), (new Vector3(2.3f, -0.25f, 0.2f), 0.6f), (new Vector3(2.0f, -0.2f, 1.05f), 0.6f), (new Vector3(3.6f, 0.1f, -0.6f), 1.2f) })
                Kutu(g, "DekorCali", new Vector3(s, s * 0.85f, s), 0.5f, KM.Duz, new Color(0.36f, 0.52f, 0.30f), p, true);
            D23Manzara(g, "Veranda_Arka", "Sag", new Vector3(7f, 2.6f, -0.5f), 90f, new Vector2(18f, 10f));
            D23Manzara(g, "Veranda_Arka", "On", new Vector3(3f, 2.6f, -6f), 180f, new Vector2(16f, 10f));
            return g;
        }

        // ------------------------------------------------------------------ çatı katı (71)

        /// Geniş tahta döşeme; sağda 1,5 m diz duvarı ve ondan yükselen eğik çatı (ahşap kaplama, üç mertek, aşık), eğimde çatı penceresi;
        /// diz duvarında küçük dolap kapağı; arka-sağ köşede üst üste iki koli (çarpışmalı; S71 kovası ve sandığından uzak).
        static Transform YTCati(Transform oda)
        {
            Color zemin = new(0.60f, 0.44f, 0.30f), duvar = new(0.86f, 0.78f, 0.64f), diz = new(0.80f, 0.71f, 0.58f), sup = new(0.38f, 0.25f, 0.17f);
            Color mertek = new(0.44f, 0.30f, 0.20f), kaplama = new(0.68f, 0.52f, 0.37f), karton = new(0.70f, 0.56f, 0.40f);
            var g = YTGrup(oda, "cati");
            YTZemin(g, zemin, KM.Ahsap, 0f, 0.32f);
            YTDuvarlar(g, duvar, diz, sup, 1.5f);
            // eğim: (1,6; 1,5) → (-0,3; 2,77)
            Vector2 p0 = new(YOR, 1.5f), p1 = new(-0.3f, 2.77f);
            var d = (p1 - p0); float uz = d.magnitude; d /= uz;
            float aci = Mathf.Atan2(d.y, -d.x) * Mathf.Rad2Deg; // +x ucu aşağıda
            var don = Quaternion.Euler(0f, 0f, -aci);
            var disNormal = new Vector3(d.y, -d.x, 0f); if (disNormal.y < 0f) disNormal = -disNormal; // eğimin dış (yukarı) normali
            Vector3 Nokta(float s) => new(p0.x + d.x * s, p0.y + d.y * s, 0f);
            var orta = Nokta(uz / 2f);
            Kutu(g, "CatiEgim", new Vector3(uz + 0.2f, 0.08f, 2 * YOR + 0.3f), 0.02f, KM.Ahsap, kaplama, orta + disNormal * 0.04f, true).transform.localRotation = don;
            foreach (float z in new[] { -1.05f, -0.05f, 0.95f })
            {
                var m = Kutu(g, "DekorMertek", new Vector3(uz + 0.1f, 0.12f, 0.09f), 0.1f, KM.Ahsap, mertek, orta - disNormal * 0.06f + new Vector3(0f, 0f, z), true);
                m.transform.localRotation = don;
            }
            Kutu(g, "DekorAsik", new Vector3(0.1f, 0.1f, 2 * YOR), 0.1f, KM.Ahsap, D23Ton(mertek, 0.9f), Nokta(uz * 0.62f) - disNormal * 0.17f, true).transform.localRotation = don;
            // arka duvarda dikmeler ve kuşak: eğimin altında kalır (eğim y'si x'te: 1,5 + (1,6 - x) * 0,668)
            Kutu(g, "DekorDikme", new Vector3(0.12f, YOH, 0.05f), 0.08f, KM.Ahsap, mertek, new Vector3(-1.05f, YOH / 2f, YOR - 0.025f), false);
            Kutu(g, "DekorDikme", new Vector3(0.12f, 1.78f, 0.05f), 0.08f, KM.Ahsap, mertek, new Vector3(1.2f, 0.89f, YOR - 0.025f), false);
            Kutu(g, "DekorKusakArka", new Vector3(1.9f, 0.1f, 0.05f), 0.08f, KM.Ahsap, mertek, new Vector3(-0.65f, 2.3f, YOR - 0.025f), false);
            Kutu(g, "DekorKusakAlt", new Vector3(0.4f, 0.08f, 0.05f), 0.08f, KM.Ahsap, mertek, new Vector3(-1.4f, 1.25f, YOR - 0.025f), false);
            Kutu(g, "DekorDizKusak", new Vector3(0.06f, 0.05f, 2 * YOR - 0.04f), 0.1f, KM.Ahsap, mertek, new Vector3(YOR - 0.03f, 1.5f, -0.02f), false);
            // çatı penceresi (eğimde, iki mertek arasında)
            var pt = Bos("DekorCatiPencere", g, Nokta(uz * 0.35f) - disNormal * 0.003f, g.gameObject.layer);
            pt.localRotation = Quaternion.LookRotation(disNormal, Vector3.forward);
            pt.localPosition += new Vector3(0f, 0f, 0.45f);
            Resim(pt, "Pencere_Cati", Vector3.zero, new Vector2(0.62f, 0.5f), false);
            foreach (var (x, y, w, h) in new[] { (0f, 0.28f, 0.74f, 0.06f), (0f, -0.28f, 0.74f, 0.06f), (0.34f, 0f, 0.06f, 0.5f), (-0.34f, 0f, 0.06f, 0.5f), (0f, 0f, 0.03f, 0.5f) })
                Kutu(pt, "DekorCatiPencereKasa", new Vector3(w, h, 0.05f), 0.2f, KM.Ahsap, new Color(0.90f, 0.88f, 0.82f), new Vector3(x, y, -0.02f), false);
            // diz duvarında dolap kapağı (dünya z 0,1..0,6)
            var s = YTSagYuz(g);
            Kutu(s, "DekorDizKapak", new Vector3(0.5f, 0.6f, 0.025f), 0.1f, KM.Ahsap, new Color(0.62f, 0.46f, 0.32f), new Vector3(-0.35f, 0.52f, YOR - 0.0125f), false);
            Kutu(s, "DekorDizKapakKasa", new Vector3(0.58f, 0.68f, 0.012f), 0.1f, KM.Ahsap, mertek, new Vector3(-0.35f, 0.52f, YOR - 0.006f), false);
            Kutu(s, "DekorDizKapakTopuz", new Vector3(0.04f, 0.04f, 0.03f), 0.5f, KM.Plastik, Pirinc, new Vector3(-0.15f, 0.52f, YOR - 0.04f), false);
            // arka-sağ köşede koliler (x 1,08..1,52; z 1,13..1,53)
            Kutu(g, "Koli", new Vector3(0.44f, 0.38f, 0.4f), 0.06f, KM.Duz, karton, new Vector3(1.3f, 0.19f, 1.33f), true);
            Kutu(g, "DekorKoliBant", new Vector3(0.445f, 0.005f, 0.06f), 0f, KM.Duz, new Color(0.82f, 0.74f, 0.56f), new Vector3(1.3f, 0.3825f, 1.33f), false);
            var ust = Kutu(g, "Koli", new Vector3(0.34f, 0.26f, 0.3f), 0.06f, KM.Duz, D23Ton(karton, 0.92f), new Vector3(1.31f, 0.51f, 1.32f), true);
            ust.transform.localRotation = Quaternion.Euler(0f, 8f, 0f);
            return g;
        }

        // ------------------------------------------------------------------ kiler (54)

        /// Taş karo; kireç badanalı duvarlar. Arkada iki raf (reçel, turşu, bal kavanozları; şişeler, teneke), yüksekte parmaklıklı küçük
        /// kiler penceresi. Sağda çuvallı raf, asılı sarımsak ve kuru biber dizileri.
        static Transform YTKiler(Transform oda)
        {
            Color zemin = new(0.60f, 0.57f, 0.52f), duvarA = new(0.88f, 0.85f, 0.77f), duvarB = new(0.82f, 0.79f, 0.71f), sup = new(0.50f, 0.46f, 0.40f);
            Color ahsap = new(0.52f, 0.38f, 0.27f), demir = new(0.26f, 0.26f, 0.27f);
            var g = YTGrup(oda, "kiler");
            YTZemin(g, zemin, KM.Duz, 0.4f, 0.4f);
            YTDuvarlar(g, duvarA, duvarB, sup);
            YTRaf(g, -1.55f, 0.35f, 1.32f, 0.26f, ahsap);
            YTRaf(g, -1.55f, 0.35f, 1.78f, 0.26f, ahsap);
            Color[] kav = { new(0.62f, 0.16f, 0.16f), new(0.52f, 0.60f, 0.30f), new(0.82f, 0.56f, 0.20f), new(0.70f, 0.24f, 0.30f), new(0.60f, 0.66f, 0.36f), new(0.84f, 0.66f, 0.30f) };
            for (int i = 0; i < 6; i++) YTKavanoz(g, -1.42f + i * 0.2f + (i > 2 ? 0.12f : 0f), 1.32f, YOR - 0.13f, 0.15f + (i % 3) * 0.03f, kav[i]);
            for (int i = 0; i < 3; i++)
            {
                var c = i == 1 ? new Color(0.42f, 0.30f, 0.18f) : new Color(0.26f, 0.40f, 0.28f);
                Kutu(g, "DekorSise", new Vector3(0.07f, 0.24f, 0.07f), 0.45f, KM.Plastik, c, new Vector3(-1.42f + i * 0.11f, 1.78f + 0.12f, YOR - 0.13f), false);
                Kutu(g, "DekorSiseBoyun", new Vector3(0.03f, 0.07f, 0.03f), 0.45f, KM.Plastik, c, new Vector3(-1.42f + i * 0.11f, 1.78f + 0.275f, YOR - 0.13f), false);
            }
            Kutu(g, "DekorTeneke", new Vector3(0.2f, 0.22f, 0.16f), 0.1f, KM.Plastik, new Color(0.66f, 0.30f, 0.24f), new Vector3(-0.8f, 1.78f + 0.11f, YOR - 0.12f), false);
            Kutu(g, "DekorTenekeEtiket", new Vector3(0.14f, 0.1f, 0.005f), 0.05f, KM.Duz, new Color(0.90f, 0.82f, 0.56f), new Vector3(-0.8f, 1.9f, YOR - 0.2025f), false);
            Kutu(g, "DekorSepet", new Vector3(0.34f, 0.16f, 0.22f), 0.2f, KM.Ahsap, new Color(0.70f, 0.54f, 0.34f), new Vector3(-0.3f, 1.78f + 0.08f, YOR - 0.13f), false);
            for (int i = 0; i < 3; i++)
                Kutu(g, "DekorSepetElma", new Vector3(0.08f, 0.07f, 0.08f), 0.5f, KM.Duz, new Color(0.70f, 0.24f, 0.20f), new Vector3(-0.4f + i * 0.1f, 1.95f, YOR - 0.13f), false);
            Kutu(g, "DekorKavanozBuyuk", new Vector3(0.18f, 0.26f, 0.18f), 0.45f, KM.Duz, new Color(0.56f, 0.14f, 0.16f), new Vector3(0.15f, 1.78f + 0.13f, YOR - 0.13f), false);
            Kutu(g, "DekorKavanozKapak", new Vector3(0.185f, 0.04f, 0.185f), 0.3f, KM.Duz, new Color(0.86f, 0.84f, 0.78f), new Vector3(0.15f, 1.78f + 0.28f, YOR - 0.13f), false);
            // parmaklıklı kiler penceresi
            Resim(g, "Pencere_Cati", new Vector3(1.0f, 2.08f, YOR - 0.012f), new Vector2(0.5f, 0.32f), false);
            foreach (var (x, y, w, h) in new[] { (1.0f, 2.27f, 0.62f, 0.06f), (1.0f, 1.89f, 0.66f, 0.06f), (0.72f, 2.08f, 0.06f, 0.32f), (1.28f, 2.08f, 0.06f, 0.32f) })
                Kutu(g, "DekorPencereKasa", new Vector3(w, h, 0.05f), 0.15f, KM.Ahsap, ahsap, new Vector3(x, y, YOR - 0.025f), false);
            for (int i = 0; i < 4; i++)
                Kutu(g, "DekorParmaklik", new Vector3(0.016f, 0.32f, 0.016f), 0.4f, KM.Plastik, demir, new Vector3(0.82f + i * 0.12f, 2.08f, YOR - 0.04f), false);
            // sağ duvar: çuvallı raf (dünya z -1,45..0,3) ve asılı diziler (z 1,0 / 1,25)
            var s = YTSagYuz(g);
            YTRaf(s, -0.3f, 1.45f, 1.5f, 0.26f, ahsap);
            Kutu(s, "DekorCuval", new Vector3(0.32f, 0.34f, 0.2f), 0.35f, KM.Duz, new Color(0.78f, 0.70f, 0.54f), new Vector3(1.15f, 1.67f, YOR - 0.13f), false);
            Kutu(s, "DekorCuvalBag", new Vector3(0.12f, 0.06f, 0.1f), 0.4f, KM.Duz, new Color(0.66f, 0.58f, 0.42f), new Vector3(1.15f, 1.86f, YOR - 0.13f), false);
            Kutu(s, "DekorCuval", new Vector3(0.28f, 0.28f, 0.2f), 0.35f, KM.Duz, new Color(0.74f, 0.66f, 0.50f), new Vector3(0.8f, 1.64f, YOR - 0.13f), false);
            Kutu(s, "DekorKasa", new Vector3(0.4f, 0.2f, 0.22f), 0.1f, KM.Ahsap, new Color(0.62f, 0.48f, 0.32f), new Vector3(0.25f, 1.6f, YOR - 0.13f), false);
            for (int i = 0; i < 3; i++)
                Kutu(s, "DekorPatates", new Vector3(0.08f, 0.06f, 0.07f), 0.5f, KM.Duz, new Color(0.70f, 0.56f, 0.36f), new Vector3(0.14f + i * 0.11f, 1.72f, YOR - 0.13f), false);
            foreach (var (z, c, sarimsak) in new[] { (-1.0f, new Color(0.92f, 0.90f, 0.82f), true), (-1.28f, new Color(0.62f, 0.18f, 0.14f), false) })
            {
                Kutu(s, "DekorCivi", new Vector3(0.03f, 0.03f, 0.06f), 0.3f, KM.Plastik, demir, new Vector3(z, 2.16f, YOR - 0.03f), false);
                Kutu(s, "DekorIp", new Vector3(0.012f, 0.66f, 0.012f), 0f, KM.Duz, new Color(0.62f, 0.52f, 0.38f), new Vector3(z, 1.82f, YOR - 0.06f), false);
                for (int i = 0; i < 6; i++)
                {
                    var b = sarimsak ? new Vector3(0.08f, 0.08f, 0.08f) : new Vector3(0.04f, 0.12f, 0.04f);
                    Kutu(s, "DekorDizi", b, 0.5f, KM.Duz, c, new Vector3(z + (i % 2 == 0 ? -0.035f : 0.035f), 2.06f - i * 0.1f, YOR - 0.07f), false);
                }
            }
            return g;
        }

        // ------------------------------------------------------------------ banyo (77)

        /// Kare fayans zemin; duvarlarda 1,05 m'ye kadar fayans (derzli, beyaz bordür), üstü açık yeşilimsi boya. Arkada dolaplı ayna,
        /// altında bardak rafı, üstünde aplik; sağda havluluk ve havlular, yüksekte buzlu camlı küçük pencere.
        static Transform YTBanyo(Transform oda)
        {
            Color zemin = new(0.84f, 0.82f, 0.76f), duvarA = new(0.80f, 0.85f, 0.83f), duvarB = new(0.76f, 0.81f, 0.79f);
            Color fayans = new(0.64f, 0.75f, 0.77f), derz = new(0.88f, 0.90f, 0.88f), beyaz = new(0.95f, 0.95f, 0.92f);
            var g = YTGrup(oda, "banyo");
            YTZemin(g, zemin, KM.Duz, 0.3f, 0.3f);
            YTDuvarlar(g, duvarA, duvarB, Color.clear);
            var s = YTSagYuz(g);
            foreach (var u in new[] { g, s })
            {
                float x0 = u == g ? -YOR : -YOR + 0.012f, x1 = YOR - (u == g ? 0f : 0.012f);
                Kutu(u, "DekorFayans", new Vector3(x1 - x0, 1.05f, 0.012f), 0.02f, KM.Plastik, fayans, new Vector3((x0 + x1) / 2f, 0.525f, YOR - 0.006f), false);
                Kutu(u, "DekorBordur", new Vector3(x1 - x0, 0.04f, 0.025f), 0.2f, KM.Duz, beyaz, new Vector3((x0 + x1) / 2f, 1.07f, YOR - 0.0125f), false);
                for (int i = 1; i < 7; i++)
                    Kutu(u, "DekorDerz", new Vector3(x1 - x0, 0.008f, 0.004f), 0f, KM.Duz, derz, new Vector3((x0 + x1) / 2f, i * 0.15f, YOR - 0.013f), false);
                for (float x = x0 + 0.3f; x < x1 - 0.05f; x += 0.3f)
                    Kutu(u, "DekorDerz", new Vector3(0.008f, 1.05f, 0.004f), 0f, KM.Duz, derz, new Vector3(x, 0.525f, YOR - 0.013f), false);
            }
            // dolaplı ayna (x 0,75; y 1,55), bardak rafı, aplik
            Kutu(g, "DekorAynaDolap", new Vector3(0.5f, 0.6f, 0.12f), 0.08f, KM.Duz, beyaz, new Vector3(0.75f, 1.58f, YOR - 0.06f), false);
            Kutu(g, "DekorAyna", new Vector3(0.42f, 0.52f, 0.01f), 0.05f, KM.Plastik, new Color(0.62f, 0.74f, 0.80f), new Vector3(0.75f, 1.58f, YOR - 0.125f), false);
            foreach (var (dx, w) in new[] { (-0.06f, 0.05f), (0.06f, 0.025f) }) // yansıma çizgileri
                Kutu(g, "DekorAynaParlak", new Vector3(w, 0.42f, 0.004f), 0f, KM.Duz, new Color(0.90f, 0.95f, 0.97f), new Vector3(0.75f + dx, 1.58f, YOR - 0.132f), false).transform.localRotation = Quaternion.Euler(0f, 0f, -28f);
            Kutu(g, "DekorBardakRaf", new Vector3(0.5f, 0.025f, 0.1f), 0.2f, KM.Duz, beyaz, new Vector3(0.75f, 1.2f, YOR - 0.05f), false);
            Kutu(g, "DekorBardak", new Vector3(0.06f, 0.09f, 0.06f), 0.45f, KM.Plastik, new Color(0.56f, 0.70f, 0.66f), new Vector3(0.62f, 1.2575f, YOR - 0.05f), false);
            Kutu(g, "DekorFirca", new Vector3(0.012f, 0.13f, 0.012f), 0.4f, KM.Plastik, new Color(0.74f, 0.34f, 0.30f), new Vector3(0.61f, 1.31f, YOR - 0.05f), false);
            Kutu(g, "DekorFirca", new Vector3(0.012f, 0.13f, 0.012f), 0.4f, KM.Plastik, new Color(0.34f, 0.48f, 0.62f), new Vector3(0.635f, 1.31f, YOR - 0.055f), false);
            Kutu(g, "DekorSabun", new Vector3(0.09f, 0.035f, 0.06f), 0.45f, KM.Duz, new Color(0.92f, 0.86f, 0.70f), new Vector3(0.88f, 1.23f, YOR - 0.05f), false);
            Kutu(g, "DekorAplik", new Vector3(0.3f, 0.05f, 0.08f), 0.3f, KM.Plastik, new Color(0.97f, 0.94f, 0.84f), new Vector3(0.75f, 1.97f, YOR - 0.06f), false);
            // sağ: havluluk (dünya z -1,05) ve havlular; buzlu pencere (z 0,75; y 1,95)
            Kutu(s, "DekorHavluluk", new Vector3(0.62f, 0.025f, 0.025f), 0.4f, KM.Plastik, new Color(0.72f, 0.72f, 0.70f), new Vector3(1.05f, 1.45f, YOR - 0.07f), false);
            foreach (float x in new[] { 0.76f, 1.34f })
                Kutu(s, "DekorHavlulukAyak", new Vector3(0.02f, 0.02f, 0.07f), 0.4f, KM.Plastik, new Color(0.72f, 0.72f, 0.70f), new Vector3(x, 1.45f, YOR - 0.035f), false);
            Kutu(s, "DekorHavlu", new Vector3(0.32f, 0.5f, 0.03f), 0.2f, KM.Duz, new Color(0.70f, 0.42f, 0.36f), new Vector3(0.92f, 1.21f, YOR - 0.07f), false);
            for (int i = 0; i < 2; i++)
                Kutu(s, "DekorHavluCizgi", new Vector3(0.322f, 0.03f, 0.032f), 0.2f, KM.Duz, beyaz, new Vector3(0.92f, 1.04f + i * 0.06f, YOR - 0.07f), false);
            Kutu(s, "DekorHavlu", new Vector3(0.24f, 0.4f, 0.03f), 0.2f, KM.Duz, new Color(0.88f, 0.84f, 0.72f), new Vector3(1.22f, 1.26f, YOR - 0.075f), false);
            Kutu(s, "DekorPencereKasa", new Vector3(0.62f, 0.52f, 0.05f), 0.1f, KM.Duz, beyaz, new Vector3(-0.75f, 1.95f, YOR - 0.025f), false);
            Kutu(s, "DekorBuzluCam", new Vector3(0.5f, 0.4f, 0.02f), 0.05f, KM.Plastik, new Color(0.86f, 0.90f, 0.90f), new Vector3(-0.75f, 1.95f, YOR - 0.055f), false);
            Kutu(s, "DekorPencereKayit", new Vector3(0.03f, 0.4f, 0.03f), 0.2f, KM.Duz, beyaz, new Vector3(-0.75f, 1.95f, YOR - 0.065f), false);
            Kutu(s, "DekorPencereEsik", new Vector3(0.7f, 0.035f, 0.09f), 0.2f, KM.Duz, beyaz, new Vector3(-0.75f, 1.68f, YOR - 0.045f), false);
            return g;
        }

        // ------------------------------------------------------------------ yatak odası (63, 78)

        /// Ahşap döşeme; gül kurusu boya. Arkada yatağın üstünde manzara tablosu ve iki aplik; sağda lambri (0,9 m) ve perdeli pencere.
        static Transform YTYatak(Transform oda)
        {
            Color zemin = new(0.64f, 0.47f, 0.33f), duvarA = new(0.80f, 0.67f, 0.60f), duvarB = new(0.76f, 0.63f, 0.56f), sup = new(0.45f, 0.30f, 0.22f);
            Color lambri = new(0.58f, 0.42f, 0.30f);
            var g = YTGrup(oda, "yatak");
            YTZemin(g, zemin, KM.Ahsap, 0f, 0.2f);
            YTDuvarlar(g, duvarA, duvarB, sup);
            YTResim(g, 0f, 1.92f, new Vector2(0.74f, 0.5f), new Color(0.40f, 0.28f, 0.20f),
                new Color(0.74f, 0.80f, 0.80f), new Color(0.56f, 0.64f, 0.48f), new Color(0.44f, 0.54f, 0.38f));
            foreach (float x in new[] { -0.62f, 0.62f })
            {
                Kutu(g, "DekorAplikTaban", new Vector3(0.07f, 0.12f, 0.02f), 0.3f, KM.Plastik, Pirinc, new Vector3(x, 1.62f, YOR - 0.01f), false);
                Kutu(g, "DekorAplikKol", new Vector3(0.025f, 0.025f, 0.12f), 0.3f, KM.Plastik, Pirinc, new Vector3(x, 1.62f, YOR - 0.08f), false);
                Kutu(g, "DekorAplikKol", new Vector3(0.025f, 0.08f, 0.025f), 0.3f, KM.Plastik, Pirinc, new Vector3(x, 1.66f, YOR - 0.14f), false);
                Kutu(g, "DekorAplik", new Vector3(0.12f, 0.06f, 0.12f), 0.3f, KM.Duz, new Color(0.96f, 0.88f, 0.70f), new Vector3(x, 1.75f, YOR - 0.14f), false);
                Kutu(g, "DekorAplik", new Vector3(0.17f, 0.08f, 0.17f), 0.3f, KM.Duz, new Color(0.96f, 0.88f, 0.70f), new Vector3(x, 1.69f, YOR - 0.14f), false);
            }
            var s = YTSagYuz(g);
            Kutu(s, "DekorLambri", new Vector3(2 * YOR - 0.04f, 0.9f, 0.02f), 0.02f, KM.Ahsap, lambri, new Vector3(0.02f, 0.45f, YOR - 0.01f), false);
            Kutu(s, "DekorLambriKusak", new Vector3(2 * YOR - 0.04f, 0.04f, 0.04f), 0.2f, KM.Ahsap, D23Ton(lambri, 0.85f), new Vector3(0.02f, 0.92f, YOR - 0.02f), false);
            for (float x = -YOR + 0.42f; x < YOR - 0.1f; x += 0.4f)
                Kutu(s, "DekorLambriCizgi", new Vector3(0.012f, 0.8f, 0.006f), 0f, KM.Duz, D23Ton(lambri, 0.78f), new Vector3(x, 0.5f, YOR - 0.022f), false);
            YTPencere(s, "Pencere_Ebeveyn", 0.45f, 1.62f, new Vector2(0.8f, 0.75f), new Color(0.72f, 0.50f, 0.46f));
            return g;
        }

        // ------------------------------------------------------------------ mutfak (100)

        /// Damalı karo zemin; krem duvarlar. Arkada fincanlı, demlikli raf ve kare duvar saati; sağda fayans kuşağı, kepçe askısı
        /// (kepçe, kevgir, cezve) ve duvar takvimi. (S100'ün duvar rafı x 0,4..1,4 boş kalır.)
        static Transform YTMutfak(Transform oda)
        {
            Color zemin = new(0.88f, 0.84f, 0.74f), kare = new(0.70f, 0.42f, 0.32f), duvarA = new(0.93f, 0.88f, 0.76f), duvarB = new(0.88f, 0.83f, 0.71f);
            Color sup = new(0.52f, 0.38f, 0.27f), ahsap = new(0.56f, 0.40f, 0.28f), metal = new(0.66f, 0.66f, 0.64f), fayans = new(0.74f, 0.80f, 0.72f);
            var g = YTGrup(oda, "mutfak");
            Kutu(g, "Zemin", new Vector3(2 * YOR, 0.3f, 2 * YOR), 0.02f, KM.Duz, zemin, new Vector3(0f, -0.15f, 0f), true);
            for (int i = 0; i < 8; i++)
                for (int j = 0; j < 8; j++)
                    if ((i + j) % 2 == 0)
                        Kutu(g, "DerzKare", new Vector3(0.398f, 0.004f, 0.398f), 0f, KM.Duz, kare, new Vector3(-YOR + 0.2f + i * 0.4f, 0.002f, -YOR + 0.2f + j * 0.4f), false);
            YTDuvarlar(g, duvarA, duvarB, sup);
            // arka: raf (x -1,3..-0,4) iki kat; saat
            YTRaf(g, -1.3f, -0.4f, 1.5f, 0.22f, ahsap);
            YTRaf(g, -1.3f, -0.4f, 1.92f, 0.22f, ahsap);
            Color[] fincan = { new(0.82f, 0.30f, 0.26f), new(0.90f, 0.86f, 0.76f), new(0.36f, 0.50f, 0.58f) };
            for (int i = 0; i < 3; i++)
            {
                Kutu(g, "DekorFincan", new Vector3(0.08f, 0.07f, 0.08f), 0.4f, KM.Plastik, fincan[i], new Vector3(-1.18f + i * 0.13f, 1.535f, YOR - 0.11f), false);
                Kutu(g, "DekorFincanKulp", new Vector3(0.02f, 0.04f, 0.015f), 0.4f, KM.Plastik, fincan[i], new Vector3(-1.13f + i * 0.13f, 1.54f, YOR - 0.11f), false);
            }
            Kutu(g, "DekorDemlik", new Vector3(0.14f, 0.16f, 0.14f), 0.4f, KM.Plastik, new Color(0.80f, 0.46f, 0.30f), new Vector3(-0.6f, 1.58f, YOR - 0.11f), false);
            Kutu(g, "DekorDemlikUst", new Vector3(0.09f, 0.09f, 0.09f), 0.45f, KM.Plastik, new Color(0.80f, 0.46f, 0.30f), new Vector3(-0.6f, 1.7f, YOR - 0.11f), false);
            Kutu(g, "DekorDemlikAgiz", new Vector3(0.07f, 0.03f, 0.03f), 0.4f, KM.Plastik, new Color(0.80f, 0.46f, 0.30f), new Vector3(-0.5f, 1.6f, YOR - 0.11f), false);
            Color[] kav = { new(0.92f, 0.84f, 0.62f), new(0.62f, 0.44f, 0.30f), new(0.90f, 0.90f, 0.86f) };
            for (int i = 0; i < 3; i++) YTKavanoz(g, -1.15f + i * 0.2f, 1.92f, YOR - 0.11f, 0.16f, kav[i]);
            Kutu(g, "DekorSaat", new Vector3(0.28f, 0.28f, 0.05f), 0.25f, KM.Ahsap, ahsap, new Vector3(0.05f, 1.95f, YOR - 0.025f), false);
            Kutu(g, "DekorSaatYuz", new Vector3(0.22f, 0.22f, 0.01f), 0.3f, KM.Duz, new Color(0.96f, 0.93f, 0.84f), new Vector3(0.05f, 1.95f, YOR - 0.055f), false);
            Kutu(g, "DekorSaatAkrep", new Vector3(0.015f, 0.07f, 0.006f), 0f, KM.Duz, new Color(0.2f, 0.2f, 0.2f), new Vector3(0.05f, 1.985f, YOR - 0.062f), false);
            Kutu(g, "DekorSaatYelkovan", new Vector3(0.08f, 0.012f, 0.006f), 0f, KM.Duz, new Color(0.2f, 0.2f, 0.2f), new Vector3(0.09f, 1.95f, YOR - 0.064f), false);
            // sağ: fayans kuşağı (y 0,9..1,5)
            var s = YTSagYuz(g);
            Kutu(s, "DekorFayans", new Vector3(2 * YOR - 0.024f, 0.6f, 0.012f), 0.02f, KM.Plastik, fayans, new Vector3(0f, 1.2f, YOR - 0.006f), false);
            foreach (float y in new[] { 1.0f, 1.2f, 1.4f })
                Kutu(s, "DekorDerz", new Vector3(2 * YOR - 0.024f, 0.008f, 0.004f), 0f, KM.Duz, Color.white * 0.94f, new Vector3(0f, y, YOR - 0.013f), false);
            for (float x = -YOR + 0.3f; x < YOR - 0.05f; x += 0.3f)
                Kutu(s, "DekorDerz", new Vector3(0.008f, 0.6f, 0.004f), 0f, KM.Duz, Color.white * 0.94f, new Vector3(x, 1.2f, YOR - 0.013f), false);
            // kepçe askısı (dünya z -1,3..-0,1)
            Kutu(s, "DekorAski", new Vector3(1.2f, 0.025f, 0.025f), 0.4f, KM.Plastik, metal, new Vector3(0.7f, 1.68f, YOR - 0.05f), false);
            Kutu(s, "DekorKepceSap", new Vector3(0.02f, 0.3f, 0.012f), 0.4f, KM.Plastik, metal, new Vector3(0.3f, 1.53f, YOR - 0.06f), false);
            Kutu(s, "DekorKepce", new Vector3(0.09f, 0.05f, 0.08f), 0.45f, KM.Plastik, metal, new Vector3(0.3f, 1.37f, YOR - 0.07f), false);
            Kutu(s, "DekorKevgirSap", new Vector3(0.02f, 0.26f, 0.012f), 0.4f, KM.Plastik, metal, new Vector3(0.62f, 1.55f, YOR - 0.06f), false);
            Kutu(s, "DekorKevgir", new Vector3(0.12f, 0.12f, 0.02f), 0.45f, KM.Plastik, metal, new Vector3(0.62f, 1.38f, YOR - 0.06f), false);
            Kutu(s, "DekorCezve", new Vector3(0.09f, 0.11f, 0.09f), 0.3f, KM.Plastik, new Color(0.72f, 0.50f, 0.28f), new Vector3(1.0f, 1.5f, YOR - 0.08f), false);
            Kutu(s, "DekorCezveSap", new Vector3(0.02f, 0.16f, 0.015f), 0.4f, KM.Ahsap, new Color(0.30f, 0.20f, 0.14f), new Vector3(1.0f, 1.62f, YOR - 0.06f), false);
            // takvim (dünya z 0,9)
            Kutu(s, "DekorTakvim", new Vector3(0.28f, 0.38f, 0.01f), 0.05f, KM.Duz, new Color(0.96f, 0.95f, 0.90f), new Vector3(-0.9f, 1.85f, YOR - 0.005f), false);
            Kutu(s, "DekorTakvimUst", new Vector3(0.28f, 0.08f, 0.012f), 0.05f, KM.Duz, new Color(0.72f, 0.26f, 0.22f), new Vector3(-0.9f, 2.0f, YOR - 0.007f), false);
            for (int i = 0; i < 4; i++)
                Kutu(s, "DekorTakvimSatir", new Vector3(0.2f, 0.015f, 0.004f), 0f, KM.Duz, new Color(0.55f, 0.55f, 0.52f), new Vector3(-0.9f, 1.88f - i * 0.06f, YOR - 0.012f), false);
            return g;
        }

        // ------------------------------------------------------------------ salon (120)

        /// Parke; sıcak boya, tablo çıtası. Arkada perdeli pencere (sol) ve sarkaçlı duvar saati; sağda üç çerçeveli resim (koltuğun üstünde).
        static Transform YTSalon(Transform oda)
        {
            Color zemin = new(0.58f, 0.40f, 0.27f), duvarA = new(0.84f, 0.72f, 0.58f), duvarB = new(0.79f, 0.67f, 0.54f), sup = new(0.40f, 0.27f, 0.19f);
            Color koyu = new(0.36f, 0.24f, 0.16f);
            var g = YTGrup(oda, "salon");
            YTZemin(g, zemin, KM.Ahsap, 0.18f, 0f);
            YTDuvarlar(g, duvarA, duvarB, sup);
            var s = YTSagYuz(g);
            Kutu(g, "DekorCita", new Vector3(2 * YOR, 0.03f, 0.03f), 0.2f, KM.Ahsap, koyu, new Vector3(0f, 2.25f, YOR - 0.015f), false);
            Kutu(s, "DekorCita", new Vector3(2 * YOR - 0.03f, 0.03f, 0.03f), 0.2f, KM.Ahsap, koyu, new Vector3(0.015f, 2.25f, YOR - 0.015f), false);
            YTPencere(g, "Pencere_Salon", -0.75f, 1.68f, new Vector2(0.8f, 0.8f), new Color(0.76f, 0.47f, 0.36f));
            // sarkaçlı saat (x 0,85)
            Kutu(g, "DekorSaatKasa", new Vector3(0.3f, 0.62f, 0.1f), 0.12f, KM.Ahsap, koyu, new Vector3(0.85f, 1.86f, YOR - 0.05f), false);
            Kutu(g, "DekorSaatTepe", new Vector3(0.36f, 0.06f, 0.12f), 0.2f, KM.Ahsap, D23Ton(koyu, 0.85f), new Vector3(0.85f, 2.2f, YOR - 0.06f), false);
            Kutu(g, "DekorSaatYuz", new Vector3(0.2f, 0.2f, 0.01f), 0.3f, KM.Duz, new Color(0.94f, 0.90f, 0.78f), new Vector3(0.85f, 2.02f, YOR - 0.105f), false);
            Kutu(g, "DekorSaatAkrep", new Vector3(0.012f, 0.06f, 0.005f), 0f, KM.Duz, new Color(0.18f, 0.16f, 0.14f), new Vector3(0.85f, 2.045f, YOR - 0.112f), false);
            Kutu(g, "DekorSaatYelkovan", new Vector3(0.07f, 0.01f, 0.005f), 0f, KM.Duz, new Color(0.18f, 0.16f, 0.14f), new Vector3(0.88f, 2.02f, YOR - 0.114f), false);
            BhcSaydam(g, "DekorSaatCam", new Vector3(0.16f, 0.28f, 0.006f), new Color(0.80f, 0.86f, 0.86f, 0.25f), new Vector3(0.85f, 1.72f, YOR - 0.104f));
            Kutu(g, "DekorSaatSarkacCubuk", new Vector3(0.012f, 0.18f, 0.006f), 0f, KM.Plastik, Pirinc, new Vector3(0.85f, 1.77f, YOR - 0.09f), false);
            Kutu(g, "DekorSaatSarkac", new Vector3(0.07f, 0.07f, 0.012f), 0.45f, KM.Plastik, Pirinc, new Vector3(0.85f, 1.66f, YOR - 0.09f), false);
            // sağ: üç resim (dünya z -1,3..-0,25)
            Color yaldiz = new(0.64f, 0.50f, 0.30f);
            YTResim(s, 1.05f, 1.5f, new Vector2(0.34f, 0.44f), yaldiz, new Color(0.74f, 0.64f, 0.50f), new Color(0.56f, 0.44f, 0.34f));
            YTResim(s, 0.55f, 1.68f, new Vector2(0.42f, 0.32f), koyu, new Color(0.70f, 0.80f, 0.82f), new Color(0.48f, 0.60f, 0.42f));
            YTResim(s, 0.6f, 1.33f, new Vector2(0.3f, 0.26f), yaldiz, new Color(0.84f, 0.76f, 0.60f), new Color(0.70f, 0.52f, 0.40f));
            return g;
        }
    }
}
