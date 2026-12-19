using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Dünya 2 ve 3 oda prefabları (2026-12-19; Tasarim/Dunya2_40Bolum_Plani.md §3.1, Tasarim/Dunya3_40Bolum_Plani.md §3.1):
    /// EbeveynOdasi, Balkon, CatiGaraj (Dünya 2), Veranda, PlajAvlu (Dünya 3) + her birine B şekli, KAM 2 yan oda kabuğu (Mobilya/D2_YanOda).
    /// Kalıp Salon/Bahçe ile aynı: Kutu3B mimari, adlar TemaUygula'nın beklediği gibi (DuvarArka/DuvarSag/.../Zemin/Supurgelik*/Kapi/Hali),
    /// kamera köşesindeki iki duvar (sol -x, ön -z) ve tavan gölge vermez; duvar süsleri yalnız görünen +x ve +z duvarlarında.
    /// Açık mekânlarda (Balkon, Veranda, PlajAvlu) Bahçe'deki gibi üç-dört yönde pastel manzara. Işık, animasyon, Update yok.
    /// Manzara PNG'leri Araclar/Sus/dunya23_manzara'dan, dekor FBX'leri Araclar/Blender/dunya3'ten gerekirse kopyalanır.
    /// Idempotent: her çalıştırmada prefablar baştan üretilir. B şekilleri: kapalı odalarda Aşama 4 yardımcılarıyla (DuvarAc/Cep),
    /// açık mekânlarda kurucunun kendi bayrağıyla (küçük mimari fark).
    /// </summary>
    public static partial class SahneKurucu
    {
        const string D23ManzaraKaynak = "Araclar/Sus/dunya23_manzara/";

        [MenuItem("Yaramaz/Entegrasyon/Dünya 2-3 odalarını kur")]
        public static string Dunya23OdalariKur()
        {
            var sb = new StringBuilder();
            sb.AppendLine("Dünya 2-3 odaları — " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
            Klasor(PrefabKok); Klasor(PrefabKok + "/Oda"); Klasor(PrefabKok + "/Mobilya"); Klasor(SusKlasor);
            sb.Append("Manzara:");
            foreach (var m in new[] { "Pencere_Ebeveyn", "Balkon_Arka", "Pencere_Cati", "Veranda_Arka", "Plaj_Arka" }) sb.Append(' ').Append(D23Png(m));
            sb.AppendLine();
            string semsiye = D23Fbx("dunya3", "D3_PlajSemsiyesi"), simit = D23Fbx("dunya3", "D3_CanSimidiDiregi");
            sb.AppendLine($"FBX: D3_PlajSemsiyesi {(semsiye != null ? "hazır" : "YOK")}, D3_CanSimidiDiregi {(simit != null ? "hazır" : "YOK")}");
            OdaSekilModelleriHazirla(); // B şekli dekorları (Modeller/OdaSekil)

            D23Kaydet(sb, EbeveynOdasiKur(), "Oda/EbeveynOdasi");
            sb.AppendLine(EbeveynOdasiBKur());
            D23Kaydet(sb, BalkonKur(false), "Oda/Balkon");
            D23Kaydet(sb, BalkonKur(true), "Oda/Balkon_B");
            D23Kaydet(sb, CatiGarajKur(), "Oda/CatiGaraj");
            sb.AppendLine(CatiGarajBKur());
            D23Kaydet(sb, VerandaKur(false), "Oda/Veranda");
            D23Kaydet(sb, VerandaKur(true), "Oda/Veranda_B");
            D23Kaydet(sb, PlajAvluKur(false, semsiye, simit), "Oda/PlajAvlu");
            D23Kaydet(sb, PlajAvluKur(true, semsiye, simit), "Oda/PlajAvlu_B");
            D23Kaydet(sb, YanOdaKur(), "Mobilya/D2_YanOda");
            AssetDatabase.SaveAssets();
            Debug.Log("[Dunya23] " + sb);
            return sb.ToString();
        }

        // ------------------------------------------------------------------ yardımcılar

        static void D23Kaydet(StringBuilder sb, Transform kok, string yol)
        {
            var p = Kaydet(kok, yol);
            sb.AppendLine(p != null ? $"{PrefabKok}/{yol}.prefab: kuruldu" : $"{yol}: HATA (kaydedilemedi)");
        }

        static Color D23Ton(Color c, float k) => new(Mathf.Clamp01(c.r * k), Mathf.Clamp01(c.g * k), Mathf.Clamp01(c.b * k), 1f);

        /// Manzara PNG'si Assets'te yoksa Araclar'dan kopyalanır (SusMalzeme içe aktarım ayarını kendisi verir).
        static string D23Png(string ad)
        {
            string hedef = $"{SusKlasor}/{ad}.png";
            if (File.Exists(hedef)) return ad + "(var)";
            string kaynak = D23ManzaraKaynak + ad + ".png";
            if (!File.Exists(kaynak)) { Debug.LogError("[Dunya23] manzara yok: " + kaynak); return ad + "(KAYNAK YOK)"; }
            File.Copy(kaynak, hedef);
            AssetDatabase.ImportAsset(hedef);
            return ad + "(kopyalandı)";
        }

        /// Dekor FBX'i Modeller/Esya'ya kopyalanır (yoksa); sade içe aktarım (animasyon/kamera/ışık yok, okunur ağ). Dönen: asset yolu ya da null.
        static string D23Fbx(string klasor, string ad)
        {
            string hedef = EsyaModelYolu + ad + ".fbx";
            if (!File.Exists(hedef))
            {
                string kaynak = $"Araclar/Blender/{klasor}/{ad}.fbx";
                if (!File.Exists(kaynak)) { Debug.LogError("[Dunya23] FBX yok: " + kaynak); return null; }
                File.Copy(kaynak, hedef);
                AssetDatabase.ImportAsset(hedef);
            }
            if (AssetImporter.GetAtPath(hedef) is ModelImporter imp
                && (imp.importAnimation || imp.animationType != ModelImporterAnimationType.None || imp.importCameras || imp.importLights || !imp.isReadable))
            {
                imp.importAnimation = false; imp.animationType = ModelImporterAnimationType.None; imp.importCameras = false; imp.importLights = false;
                imp.importBlendShapes = false; imp.isReadable = true;
                imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<GameObject>(hedef) != null ? hedef : null;
        }

        /// Statik model süsü (Aşama 4 SekilDekor ile): çarpışmasız, Ignore Raycast, renkler FBX malzemesinden. yer.y = taban yüksekliği.
        static Transform D23Dekor(Transform oda, string yol, Vector3 yer, float aci, float olcek = 1f)
        {
            if (yol == null) return null;
            var o = new OdaSekilKur { kok = oda };
            return SekilDekor(o, yol, new V2(yer.x, yer.z), aci, olcek, yer.y);
        }

        /// Pastel boya manzara dörtgeni (aydınlatmasız), önü oda tarafında.
        static void D23Manzara(Transform oda, string png, string ad, Vector3 yer, float aciY, Vector2 boy)
        {
            var t = Bos("Manzara_" + ad, oda, yer, 0); t.localEulerAngles = new Vector3(0f, aciY, 0f);
            Resim(t, png, Vector3.zero, boy, false);
        }

        static void D23Manzaralar(Transform oda, string png, float yan, float on, float arka, float yOrta, Vector2 boy)
        {
            D23Manzara(oda, png, "Arka", new Vector3(0f, yOrta, arka), 0f, new Vector2(boy.x + 2f, boy.y));
            D23Manzara(oda, png, "Sag", new Vector3(yan, yOrta, 0f), 90f, boy);
            D23Manzara(oda, png, "Sol", new Vector3(-yan, yOrta, 0f), -90f, boy);
            D23Manzara(oda, png, "On", new Vector3(0f, yOrta, -on), 180f, boy);
        }

        /// Görünmez yüksek sınır (Ignore Raycast: yol haritasına ve dokunuşa girmez); fırlatılan eşya alçak korkuluğu/duvarı aşmasın.
        static void D23Sinir(Transform oda, string ad, Vector3 merkez, Vector3 boyut)
        {
            var t = Bos(ad, oda, merkez, 2); t.gameObject.AddComponent<BoxCollider>().size = boyut;
        }

        static Yuva D23Yer(Transform oda, Vector2 alan)
        {
            var y = Ekle<Yuva>(oda, "Yer", Vector3.zero); y.kimlik = "yer"; y.serbest = true; y.alan = alan; return y;
        }

        /// Sağ duvar (+x) boyunca şerit (süpürgelik, kartonpiyer): iç yüze yaslı, z0..z1.
        static void D23SagSerit(Transform oda, string ad, float rx, float z0, float z1, float y, float h, float d, Color c, bool golge)
        {
            if (z1 - z0 < 0.02f) return;
            Kutu(oda, ad, new Vector3(d, h, z1 - z0), 0.05f, KM.Duz, c, new Vector3(rx - d / 2f, y, (z0 + z1) / 2f), golge);
        }

        /// İç oda kapısı (sağ duvar, AnneGelisi uyumlu "Kapi" levhası + "KapiKolu"), kasa ile.
        static void D23Kapi(Transform oda, float rx, float kz, Color kapi, Color kasa)
        {
            Kutu(oda, "KapiKasa", new Vector3(0.04f, 2.08f, 0.94f), 0.1f, KM.Duz, kasa, new Vector3(rx - 0.015f, 1.04f, kz), false);
            Kutu(oda, "Kapi", new Vector3(0.06f, 2.0f, 0.82f), 0.05f, KM.Duz, kapi, new Vector3(rx - 0.04f, 1.0f, kz), false);
            Kutu(oda, "KapiKolu", new Vector3(0.07f, 0.05f, 0.05f), 0.5f, KM.Plastik, Pirinc, new Vector3(rx - 0.09f, 1.0f, kz - 0.32f), false);
        }

        /// Kenar çalıları / kum setleri (sol -x ve ön -z, kameranın arka köşesi): yol haritası sınırı. Adlar Bahçe'yle aynı (CaliKucult uyumlu).
        static void D23KenarCali(Transform oda, Color renk, float boy)
        {
            BhcKati(Kutu(oda, "CaliSol", new Vector3(0.6f, boy, 5.3f), 0.45f, KM.Duz, renk, new Vector3(-2.85f, boy / 2f, -0.2f), false));
            BhcKati(Kutu(oda, "CaliOn", new Vector3(5.3f, boy, 0.6f), 0.45f, KM.Duz, renk, new Vector3(0.1f, boy / 2f, -2.85f), false));
            for (int i = 0; i < 5; i++)
            {
                Kutu(oda, "CaliSolTepe" + i, new Vector3(0.62f, boy * 0.45f, 0.8f), 0.5f, KM.Duz, D23Ton(renk, 1.06f), new Vector3(-2.85f, boy * 0.98f, -2.2f + i * 1.0f), false);
                Kutu(oda, "CaliOnTepe" + i, new Vector3(0.8f, boy * 0.45f, 0.62f), 0.5f, KM.Duz, D23Ton(renk, 1.06f), new Vector3(-2.2f + i * 1.05f, boy * 0.98f, -2.85f), false);
            }
        }

        /// Alçak beyaz taş avlu duvarı (+x kenarı, iç yüz x 2,5): gövde 0,75 m, taş başlık, iç yüzde taş kabartmaları.
        /// Çarpıştırıcı 1,2 m (Bahçe çiti gibi; eşya üstünden aşmasın, yol haritası sınırı).
        static void D23TasDuvar(Transform oda, float z0, float z1, int tohum)
        {
            Color tas = new(0.93f, 0.91f, 0.86f), bas = new(0.82f, 0.78f, 0.70f);
            var r = new System.Random(tohum);
            float L = z1 - z0, zm = (z0 + z1) / 2f;
            Kutu(oda, "TasDuvar", new Vector3(0.35f, 0.75f, L), 0.06f, KM.Duz, tas, new Vector3(2.675f, 0.375f, zm), true);
            Kutu(oda, "TasDuvarBas", new Vector3(0.42f, 0.06f, L + 0.04f), 0.2f, KM.Duz, bas, new Vector3(2.675f, 0.78f, zm), true);
            int n = Mathf.Max(1, Mathf.RoundToInt(L / 0.55f));
            for (int i = 0; i < n; i++)
            {
                float w = 0.2f + (float)r.NextDouble() * 0.14f, h = 0.12f + (float)r.NextDouble() * 0.1f;
                float z = z0 + (i + 0.5f) * L / n, y = 0.16f + (i % 2) * 0.3f;
                Kutu(oda, "TasDuvarTas", new Vector3(0.03f, h, w), 0.35f, KM.Duz, D23Ton(tas, 0.92f + (float)r.NextDouble() * 0.06f), new Vector3(2.49f, y, z), false);
            }
            KutuCarpisma(oda, "TasDuvarCarpisma", new Vector3(2.6f, 0.6f, zm), new Vector3(0.2f, 1.2f, L));
        }

        /// Pişmiş toprak saksı + yeşillik + birkaç çiçek (süs, çarpışmasız). yer: saksı tabanı.
        static void D23Saksi(Transform oda, Vector3 yer, Color cicek)
        {
            Color terakota = new(0.72f, 0.42f, 0.30f), yaprak = new(0.34f, 0.50f, 0.29f);
            Kutu(oda, "Saksi", new Vector3(0.24f, 0.22f, 0.24f), 0.3f, KM.Duz, terakota, yer + Vector3.up * 0.11f, true);
            Kutu(oda, "SaksiKenar", new Vector3(0.27f, 0.04f, 0.27f), 0.3f, KM.Duz, D23Ton(terakota, 0.9f), yer + Vector3.up * 0.21f, false);
            Kutu(oda, "SaksiBitki", new Vector3(0.3f, 0.24f, 0.28f), 0.5f, KM.Duz, yaprak, yer + Vector3.up * 0.34f, false);
            for (int k = 0; k < 3; k++)
                Kutu(oda, "SaksiCicek", new Vector3(0.08f, 0.06f, 0.08f), 0.5f, KM.Duz, cicek, yer + new Vector3(-0.08f + k * 0.08f, 0.45f + (k % 2) * 0.03f, (k - 1) * 0.06f), false);
        }

        /// Dışarıdan pencere (BhcPencere kalıbı, panjur rengi seçilir): kasa, cam, kayıt, iki yanda açık panjur kanatları.
        /// Panjur parçaları "Kanat" adını almaz (KapaklariAcilirYap dolap kapağı sanmasın).
        static void D23Pencere(Transform oda, string ad, Vector3 on, Vector2 boy, Color panjur)
        {
            Color beyaz = new(0.96f, 0.95f, 0.92f), cam = new(0.42f, 0.58f, 0.64f);
            Kutu(oda, ad + "Kasa", new Vector3(boy.x + 0.12f, boy.y + 0.12f, 0.04f), 0.1f, KM.Duz, beyaz, on + new Vector3(0, 0, -0.02f), false);
            Kutu(oda, ad + "Cam", new Vector3(boy.x, boy.y, 0.03f), 0.05f, KM.Plastik, cam, on + new Vector3(0, 0, -0.035f), false);
            Kutu(oda, ad + "Parilti", new Vector3(boy.x * 0.18f, boy.y * 0.7f, 0.01f), 0.3f, KM.Plastik, new Color(0.76f, 0.86f, 0.90f), on + new Vector3(-boy.x * 0.22f, boy.y * 0.05f, -0.052f), false)
                .transform.localEulerAngles = new Vector3(0, 0, -18f);
            Kutu(oda, ad + "KayitDik", new Vector3(0.05f, boy.y, 0.03f), 0.2f, KM.Duz, beyaz, on + new Vector3(0, 0, -0.055f), false);
            Kutu(oda, ad + "KayitYatay", new Vector3(boy.x, 0.05f, 0.03f), 0.2f, KM.Duz, beyaz, on + new Vector3(0, 0, -0.056f), false);
            foreach (int y in new[] { -1, 1 })
            {
                var k = Bos(y < 0 ? "PanjurSol" : "PanjurSag", oda, on + new Vector3(y * (boy.x * 0.75f + 0.06f), 0, -0.03f), 0);
                Kutu(k, "PanjurKanadi", new Vector3(boy.x * 0.5f, boy.y + 0.08f, 0.03f), 0.1f, KM.Duz, panjur, Vector3.zero, false);
                for (int i = 0; i < 5; i++)
                    Kutu(k, "PanjurCita" + i, new Vector3(boy.x * 0.42f, 0.03f, 0.012f), 0.3f, KM.Duz, D23Ton(panjur, 0.84f), new Vector3(0, (i - 2f) * boy.y * 0.19f, -0.018f), false);
            }
        }

        /// Kapı önü nokta yuvası (paspas), Bahçe'deki KapiOnu kalıbı (sarı halka işaret).
        static void D23KapiOnu(Transform oda, string ad, string kimlik, Vector3 yer)
        {
            var ko = Ekle<Yuva>(oda, ad, yer);
            ko.kimlik = kimlik; ko.yaricap = 0.45f; ko.kalici = true; ko.kabul = new[] { "paspas" };
            var isaret = new GameObject("Isaret").transform; isaret.SetParent(ko.transform, false);
            isaret.localPosition = new Vector3(0, 0.02f, 0); isaret.localEulerAngles = new Vector3(90f, 0, 0); isaret.localScale = Vector3.one * 0.8f;
            var sr = isaret.gameObject.AddComponent<SpriteRenderer>(); sr.sprite = Sprite_("Halka"); sr.color = new Color(1f, 0.84f, 0.42f);
            ko.isaret = isaret;
        }

        // ------------------------------------------------------------------ 1) Ebeveyn odası (Dünya 2, KAM 4)

        /// 5 x 5 m, tavan 2,7 m. Arka duvarda geniş çift kanatlı pencere (1,9 x 1,35) + yatak başı ahşap lambri (x -2,4..-0,2, 1,25 m);
        /// sağ duvarda kapı ve yanında boy aynası çerçevesi; tavan altında kartonpiyer şeridi (y 2,66). Halı, parke derzleri.
        static Transform EbeveynOdasiKur()
        {
            const float RX = 2.5f, RZ = 2.5f, H = 2.7f, KZ = -0.5f;
            Color zemin = new(0.74f, 0.56f, 0.40f), duvarA = new(0.94f, 0.85f, 0.82f), duvarB = new(0.88f, 0.77f, 0.75f);
            Color sup = new(0.50f, 0.33f, 0.24f), krem = new(0.96f, 0.93f, 0.87f), lambri = new(0.62f, 0.43f, 0.30f), lambriKoyu = new(0.50f, 0.34f, 0.23f);
            var oda = new GameObject("EbeveynOdasi").transform;
            Kutu(oda, "Zemin", new Vector3(2 * RX, 0.3f, 2 * RZ), 0.02f, KM.Duz, zemin, new Vector3(0f, -0.15f, 0f), true);
            for (int i = 1; i < 12; i++) // parke derzleri (x boyunca)
                Kutu(oda, "Derz", new Vector3(2 * RX, 0.004f, 0.01f), 0f, KM.Duz, D23Ton(zemin, 0.85f), new Vector3(0f, 0.002f, -RZ + i * 0.4167f), false);
            if (MobilyaModeli(oda, "Hali", new Vector3(-0.3f, 0.002f, 0.3f), 0) == null)
                Kutu(oda, "Hali", new Vector3(2.4f, 0.03f, 1.7f), 0.3f, KM.Duz, new Color(0.48f, 0.62f, 0.66f), new Vector3(-0.3f, 0.015f, 0.3f), true);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, H, 2 * RZ + 0.3f), 0.02f, KM.Duz, duvarB, new Vector3(RX + 0.15f, H / 2f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(2 * RX, H, 0.3f), 0.02f, KM.Duz, duvarA, new Vector3(0f, H / 2f, RZ + 0.15f), true);
            Kutu(oda, "DuvarSol", new Vector3(0.3f, H, 2 * RZ + 0.3f), 0.02f, KM.Duz, duvarB, new Vector3(-RX - 0.15f, H / 2f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(2 * RX, H, 0.3f), 0.02f, KM.Duz, duvarA, new Vector3(0f, H / 2f, -RZ - 0.15f), false);
            Kutu(oda, "Tavan", new Vector3(2 * RX + 0.6f, 0.2f, 2 * RZ + 0.6f), 0.02f, KM.Duz, new Color(0.97f, 0.94f, 0.90f), new Vector3(0f, H + 0.1f, 0f), false);

            // sağ duvar: kapı (ön tarafta) ve yanında boy aynası (B şeklinin açtığı arka parçaya [0,95..] girmez)
            D23Kapi(oda, RX, KZ, new Color(0.60f, 0.42f, 0.30f), krem);
            Kutu(oda, "AynaCerceve", new Vector3(0.05f, 1.55f, 0.6f), 0.15f, KM.Ahsap, lambri, new Vector3(RX - 0.025f, 1.02f, 0.42f), false);
            Kutu(oda, "AynaCam", new Vector3(0.02f, 1.41f, 0.46f), 0.05f, KM.Plastik, new Color(0.80f, 0.87f, 0.90f), new Vector3(RX - 0.055f, 1.02f, 0.42f), false);
            Kutu(oda, "AynaParilti", new Vector3(0.01f, 0.9f, 0.07f), 0.3f, KM.Plastik, new Color(0.90f, 0.94f, 0.95f), new Vector3(RX - 0.068f, 1.1f, 0.32f), false)
                .transform.localEulerAngles = new Vector3(16f, 0f, 0f);

            // süpürgelik (arka + sağ; kapının iki yanında) ve kartonpiyer (tavan altı, görünen iki duvar)
            Kutu(oda, "Supurgelik", new Vector3(2 * RX, 0.09f, 0.04f), 0.05f, KM.Duz, sup, new Vector3(0f, 0.045f, RZ - 0.02f), true);
            D23SagSerit(oda, "SupurgelikSag", RX, -RZ, KZ - 0.47f, 0.045f, 0.09f, 0.04f, sup, true);
            D23SagSerit(oda, "SupurgelikSag", RX, KZ + 0.47f, RZ, 0.045f, 0.09f, 0.04f, sup, true);
            Kutu(oda, "BordurKartonpiyerArka", new Vector3(2 * RX, 0.07f, 0.06f), 0.3f, KM.Duz, krem, new Vector3(0f, 2.655f, RZ - 0.03f), false);
            D23SagSerit(oda, "BordurKartonpiyerSag", RX, -RZ, RZ, 2.655f, 0.07f, 0.06f, krem, false);

            // yatak başı lambrisi (arka duvar, sol yarı)
            Kutu(oda, "LambriPanel", new Vector3(2.2f, 1.25f, 0.025f), 0.03f, KM.Ahsap, lambri, new Vector3(-1.3f, 0.625f, RZ - 0.0125f), false);
            Kutu(oda, "LambriUst", new Vector3(2.28f, 0.06f, 0.05f), 0.2f, KM.Ahsap, lambriKoyu, new Vector3(-1.3f, 1.25f, RZ - 0.025f), false);
            for (int i = 0; i < 6; i++)
                Kutu(oda, "LambriCita", new Vector3(0.05f, 1.06f, 0.015f), 0.2f, KM.Ahsap, lambriKoyu, new Vector3(-2.33f + i * 0.406f, 0.66f, RZ - 0.032f), false);

            // geniş çift kanatlı pencere (arka duvar, sağ yarı) + denizlik
            const float PX = 0.95f, PY = 1.525f;
            Kutu(oda, "Pencere", new Vector3(1.9f, 1.35f, 0.08f), 0.06f, KM.Duz, new Color(0.62f, 0.80f, 0.88f), new Vector3(PX, PY, RZ - 0.02f), false);
            Kutu(oda, "PencereCerceve", new Vector3(2.06f, 1.51f, 0.05f), 0.06f, KM.Duz, krem, new Vector3(PX, PY, RZ + 0.01f), false);
            Kutu(oda, "PencereDenizlik", new Vector3(2.1f, 0.04f, 0.16f), 0.2f, KM.Duz, krem, new Vector3(PX, PY - 0.695f, RZ - 0.08f), false);

            Carpisma(oda, "Pencere", "Derz", "Bordur", "Ayna", "Lambri");
            PencereSusu(oda, "Pencere_Ebeveyn", new Vector3(PX, PY, RZ - 0.06f), new Vector2(1.9f, 1.35f), new Color(0.72f, 0.50f, 0.46f));
            D23Yer(oda, new Vector2(2.4f, 2.4f));
            return oda;
        }

        /// Ebeveyn B: L biçimi — sağ duvarın arka parçası dışa açılır (okuma köşesi: saksı, puf, yuvarlak kilim). Aşama 4 yardımcılarıyla A'dan türetilir.
        static string EbeveynOdasiBKur()
        {
            string aYol = $"{PrefabKok}/Oda/EbeveynOdasi.prefab", hedef = $"{PrefabKok}/Oda/EbeveynOdasi_B.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(aYol) == null) return "EbeveynOdasi_B: A prefabı yok";
            var kok = PrefabUtility.LoadPrefabContents(aYol);
            try
            {
                var o = SekilBaslat(kok, "EbeveynOdasi", 'B');
                KornisKirp(o);
                if (!DuvarAc(o, 'S', 0.95f, 2.8f))
                {
                    if (File.Exists(hedef)) AssetDatabase.DeleteAsset(hedef);
                    return "EbeveynOdasi_B: KURULMADI — " + o.hata;
                }
                DuvarUzat(o, 'A', 3.4f);
                Cep(o, false, true, new V2(2.5f, 0.95f), new V2(3.4f, 1.61f), new V2(3.4f, 2.5f));
                SekilDekor(o, "Dekor_YuvarlakHali", new V2(2.95f, 1.95f), 0f, 0.6f);
                SekilDekor(o, "Dekor_SaksiMonstera", new V2(3.1f, 2.22f), 90f);
                SekilDekor(o, "Dekor_Puf", new V2(2.88f, 1.6f), 90f, 0.85f);
                PrefabUtility.SaveAsPrefabAsset(kok, hedef);
                return hedef + ": kuruldu (L niş, sağ duvar arka parçası +0,9 m)";
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        // ------------------------------------------------------------------ 2) Balkon (Dünya 2, KAM 5)

        /// 4,5 x 3,2 m yarı açık balkon. Arka (+z): evin dış cephesi, sürgülü cam balkon kapısı (ardında salonun sıcak silueti), aplik,
        /// duvar musluğu (x 1,45; y 0,55). Sağ/sol/ön: 1,05 m demir çubuklu korkuluk + ahşap küpeşte (çarpışmalı; çocuk geçemez), dışa
        /// asılı üç çiçek saksılığı, sağ korkulukta 1,30 m saksı rafı (yuva korkulukSaksi). Çizgili tente (y 2,6, kamera yüksekliğinin
        /// üstünde kalır). Terakota karo zemin. Aşağıda (y -3) avlu ve ağaç tepeleri, üç yönde Balkon_Arka manzarası.
        /// B: sağ kenarda korkuluk yerine sıvalı dolu parapet (saksılık ve raf aynı).
        static Transform BalkonKur(bool b)
        {
            const float RX = 2.25f, RZ = 1.6f;
            Color karo = new(0.78f, 0.52f, 0.38f), siva = new(0.96f, 0.91f, 0.81f), demir = new(0.26f, 0.26f, 0.27f), ahsap = new(0.55f, 0.36f, 0.24f);
            Color krem = new(0.93f, 0.91f, 0.86f), alu = new(0.90f, 0.89f, 0.86f), kiremit = new(0.74f, 0.40f, 0.30f), tenteKrem = new(0.93f, 0.88f, 0.78f);
            var oda = new GameObject("Balkon").transform;

            // zemin: terakota karo döşeme (balkon plağı) + derzler + plak alnı
            BhcKati(Kutu(oda, "Zemin", new Vector3(2 * RX, 0.3f, 2 * RZ), 0.02f, KM.Duz, karo, new Vector3(0f, -0.15f, 0f), true));
            for (int i = 1; i < 12; i++) Kutu(oda, "Derz", new Vector3(0.012f, 0.004f, 2 * RZ), 0f, KM.Duz, D23Ton(karo, 0.8f), new Vector3(-RX + i * 0.375f, 0.002f, 0f), false);
            for (int i = 1; i < 8; i++) Kutu(oda, "Derz", new Vector3(2 * RX, 0.004f, 0.012f), 0f, KM.Duz, D23Ton(karo, 0.8f), new Vector3(0f, 0.002f, -RZ + i * 0.4f), false);
            Kutu(oda, "PlakAlinSag", new Vector3(0.08f, 0.24f, 2 * RZ + 0.16f), 0.1f, KM.Duz, krem, new Vector3(RX + 0.04f, -0.14f, -0.08f), false);
            Kutu(oda, "PlakAlinSol", new Vector3(0.08f, 0.24f, 2 * RZ + 0.16f), 0.1f, KM.Duz, krem, new Vector3(-RX - 0.04f, -0.14f, -0.08f), false);
            Kutu(oda, "PlakAlinOn", new Vector3(2 * RX + 0.16f, 0.24f, 0.08f), 0.1f, KM.Duz, krem, new Vector3(0f, -0.14f, -RZ - 0.04f), false);

            // aşağıdaki avlu (görünür derinlik; çarpışmasız) ve ağaç tepeleri
            Kutu(oda, "AvluZemin", new Vector3(12f, 0.1f, 12f), 0.02f, KM.Duz, new Color(0.50f, 0.63f, 0.40f), new Vector3(0f, -3.05f, 0f), false);
            foreach (var (p, s) in new[] { (new Vector3(3.7f, -1.9f, -1.0f), 1.7f), (new Vector3(3.5f, -2.1f, 1.4f), 1.4f), (new Vector3(-3.6f, -2.0f, 0.4f), 1.5f) })
            {
                Kutu(oda, "AgacGovde", new Vector3(0.18f, p.y + 3f, 0.18f), 0.3f, KM.Duz, new Color(0.42f, 0.31f, 0.22f), new Vector3(p.x, (p.y - 3f) / 2f, p.z), false);
                Kutu(oda, "AgacTepe", new Vector3(s, s * 0.8f, s), 0.5f, KM.Duz, new Color(0.38f, 0.56f, 0.32f), p, true);
            }

            // arka: evin dış cephesi (y -3..3,3), sürgülü kapı boşluğu x -1,25..0,25, y 0..2,05
            const float KX0 = -1.25f, KX1 = 0.25f, KH = 2.05f, CY0 = -3f, CY1 = 3.3f, CX = 3.6f;
            float cz = RZ + 0.15f;
            BhcKati(Kutu(oda, "DuvarArka", new Vector3(KX0 + CX, CY1 - CY0, 0.3f), 0.02f, KM.Duz, siva, new Vector3((KX0 - CX) / 2f, (CY0 + CY1) / 2f, cz), true));
            BhcKati(Kutu(oda, "DuvarArka", new Vector3(CX - KX1, CY1 - CY0, 0.3f), 0.02f, KM.Duz, siva, new Vector3((KX1 + CX) / 2f, (CY0 + CY1) / 2f, cz), true));
            BhcKati(Kutu(oda, "DuvarArka", new Vector3(KX1 - KX0, CY1 - KH, 0.3f), 0.02f, KM.Duz, siva, new Vector3((KX0 + KX1) / 2f, (KH + CY1) / 2f, cz), true));
            Kutu(oda, "DuvarArka", new Vector3(KX1 - KX0, -CY0, 0.3f), 0.02f, KM.Duz, siva, new Vector3((KX0 + KX1) / 2f, CY0 / 2f, cz), true);
            // kapı kasası, eşik ve iki sürgülü cam kanat (biri önde biri arkada; çocuk geçemez)
            float kxm = (KX0 + KX1) / 2f;
            Kutu(oda, "SurguKasa", new Vector3(0.08f, KH, 0.12f), 0.1f, KM.Duz, alu, new Vector3(KX0 + 0.04f, KH / 2f, RZ + 0.06f), false);
            Kutu(oda, "SurguKasa", new Vector3(0.08f, KH, 0.12f), 0.1f, KM.Duz, alu, new Vector3(KX1 - 0.04f, KH / 2f, RZ + 0.06f), false);
            Kutu(oda, "SurguKasa", new Vector3(KX1 - KX0, 0.08f, 0.12f), 0.1f, KM.Duz, alu, new Vector3(kxm, KH - 0.04f, RZ + 0.06f), false);
            Kutu(oda, "SurguEsik", new Vector3(KX1 - KX0, 0.03f, 0.16f), 0.2f, KM.Duz, krem, new Vector3(kxm, 0.015f, RZ + 0.06f), false);
            foreach (var (x, z) in new[] { (kxm - 0.36f, RZ + 0.10f), (kxm + 0.36f, RZ + 0.04f) })
            {
                BhcSaydam(oda, "SurguCam", new Vector3(0.66f, 1.88f, 0.012f), new Color(0.72f, 0.85f, 0.88f, 0.32f), new Vector3(x, 1.0f, z));
                Kutu(oda, "SurguCerceve", new Vector3(0.045f, 1.97f, 0.035f), 0.2f, KM.Duz, alu, new Vector3(x - 0.35f, 1.0f, z), false);
                Kutu(oda, "SurguCerceve", new Vector3(0.045f, 1.97f, 0.035f), 0.2f, KM.Duz, alu, new Vector3(x + 0.35f, 1.0f, z), false);
                Kutu(oda, "SurguCerceve", new Vector3(0.7f, 0.05f, 0.035f), 0.2f, KM.Duz, alu, new Vector3(x, 1.96f, z), false);
                Kutu(oda, "SurguCerceve", new Vector3(0.7f, 0.07f, 0.035f), 0.2f, KM.Duz, alu, new Vector3(x, 0.07f, z), false);
            }
            Kutu(oda, "SurguKolu", new Vector3(0.025f, 0.18f, 0.03f), 0.4f, KM.Plastik, demir, new Vector3(kxm + 0.06f, 1.0f, RZ + 0.015f), false);
            KutuCarpisma(oda, "SurguCarpisma", new Vector3(kxm, KH / 2f, RZ + 0.07f), new Vector3(KX1 - KX0, KH, 0.12f));
            // camın ardında salonun sıcak silueti (kısa iç hacim, kanepe, ayaklı lamba, tablo)
            Color ic = new(0.86f, 0.74f, 0.60f), icKoyu = new(0.72f, 0.60f, 0.48f);
            Kutu(oda, "IcSol", new Vector3(0.1f, 2.4f, 1.6f), 0.02f, KM.Duz, ic, new Vector3(KX0 - 0.1f, 1.2f, RZ + 1.05f));
            Kutu(oda, "IcSag", new Vector3(0.1f, 2.4f, 1.6f), 0.02f, KM.Duz, ic, new Vector3(KX1 + 0.1f, 1.2f, RZ + 1.05f));
            Kutu(oda, "IcArka", new Vector3(1.8f, 2.4f, 0.1f), 0.02f, KM.Duz, icKoyu, new Vector3(kxm, 1.2f, RZ + 1.85f));
            Kutu(oda, "IcTavan", new Vector3(1.8f, 0.1f, 1.7f), 0.02f, KM.Duz, ic, new Vector3(kxm, 2.4f, RZ + 1.05f));
            Kutu(oda, "IcZemin", new Vector3(1.6f, 0.02f, 1.6f), 0.05f, KM.Duz, new Color(0.66f, 0.47f, 0.31f), new Vector3(kxm, 0.01f, RZ + 1.05f), true);
            Kutu(oda, "IcKanepe", new Vector3(1.1f, 0.42f, 0.45f), 0.35f, KM.Duz, new Color(0.70f, 0.40f, 0.32f), new Vector3(kxm - 0.1f, 0.23f, RZ + 1.5f), true);
            Kutu(oda, "IcKanepeArka", new Vector3(1.1f, 0.42f, 0.14f), 0.35f, KM.Duz, new Color(0.64f, 0.36f, 0.28f), new Vector3(kxm - 0.1f, 0.6f, RZ + 1.72f), true);
            Kutu(oda, "IcLambaAyak", new Vector3(0.03f, 1.4f, 0.03f), 0.4f, KM.Plastik, demir, new Vector3(kxm + 0.6f, 0.7f, RZ + 1.6f));
            Kutu(oda, "IcLambaSapka", new Vector3(0.3f, 0.24f, 0.3f), 0.35f, KM.Duz, new Color(0.96f, 0.86f, 0.62f), new Vector3(kxm + 0.6f, 1.48f, RZ + 1.6f));
            Kutu(oda, "IcTablo", new Vector3(0.5f, 0.36f, 0.03f), 0.1f, KM.Duz, new Color(0.46f, 0.58f, 0.62f), new Vector3(kxm - 0.15f, 1.45f, RZ + 1.79f));

            // aplik feneri ve dış duvar musluğu (süs)
            Kutu(oda, "Aplik", new Vector3(0.12f, 0.2f, 0.1f), 0.3f, KM.Plastik, new Color(0.30f, 0.28f, 0.26f), new Vector3(0.65f, 2.05f, RZ - 0.05f), false);
            Kutu(oda, "AplikCam", new Vector3(0.08f, 0.12f, 0.06f), 0.4f, KM.Plastik, new Color(1f, 0.90f, 0.62f), new Vector3(0.65f, 2.04f, RZ - 0.09f), false);
            Kutu(oda, "MuslukPlaka", new Vector3(0.12f, 0.12f, 0.015f), 0.3f, KM.Plastik, D23Ton(Pirinc, 0.85f), new Vector3(1.45f, 0.55f, RZ - 0.0075f), false);
            Kutu(oda, "MuslukGovde", new Vector3(0.06f, 0.06f, 0.08f), 0.4f, KM.Plastik, Pirinc, new Vector3(1.45f, 0.55f, RZ - 0.04f), false);
            Kutu(oda, "MuslukAgiz", new Vector3(0.03f, 0.08f, 0.03f), 0.4f, KM.Plastik, Pirinc, new Vector3(1.45f, 0.49f, RZ - 0.07f), false);
            Kutu(oda, "MuslukKol", new Vector3(0.09f, 0.02f, 0.02f), 0.4f, KM.Plastik, new Color(0.70f, 0.26f, 0.20f), new Vector3(1.45f, 0.6f, RZ - 0.05f), false);

            // çizgili keçe tente: arka duvardan öne 1,1 m, 6° eğim; ön ucu 2,48 m (kamera 2,45 m: zemini kesmez)
            var egim = Quaternion.Euler(-6f, 0f, 0f);
            Vector3 ileri = egim * Vector3.back, tenteKok = new(0f, 2.6f, RZ);
            for (int i = 0; i < 8; i++)
            {
                float x = -RX + 0.28125f + i * 0.5625f; var c = i % 2 == 0 ? kiremit : tenteKrem;
                Kutu(oda, "TenteSerit", new Vector3(0.5625f, 0.025f, 1.1f), 0.1f, KM.Duz, c, new Vector3(x, 0f, 0f) + tenteKok + ileri * 0.55f, true).transform.localRotation = egim;
                Kutu(oda, "TenteEtek", new Vector3(0.5625f, 0.05f, 0.012f), 0.2f, KM.Duz, c, new Vector3(x, -0.025f, 0f) + tenteKok + ileri * 1.1f, false);
            }
            foreach (float x in new[] { -1.9f, 1.9f })
            {
                Vector3 a = new(x, 2.2f, RZ), u = new Vector3(x, 0f, 0f) + tenteKok + ileri * 1.08f - new Vector3(0f, 0.02f, 0f);
                var d = u - a;
                Kutu(oda, "TenteKol", new Vector3(0.02f, 0.02f, d.magnitude), 0.4f, KM.Plastik, demir, (a + u) / 2f, false).transform.localRotation = Quaternion.LookRotation(d.normalized, Vector3.up);
            }

            // korkuluklar (1,05 m): demir çubuk + alt/üst lama + ahşap küpeşte; tek kutu çarpıştırıcı + görünmez yüksek sınır
            void Korkuluk(string ad, Vector3 a, Vector3 bNokta)
            {
                var d = bNokta - a; float L = d.magnitude; var u = d / L; bool xBoyu = Mathf.Abs(u.x) > 0.5f;
                Vector3 orta = (a + bNokta) / 2f;
                Vector3 Boy(float uzun, float h, float kal) => xBoyu ? new Vector3(uzun, h, kal) : new Vector3(kal, h, uzun);
                Kutu(oda, ad + "Alt", Boy(L, 0.04f, 0.04f), 0.2f, KM.Plastik, demir, orta + Vector3.up * 0.07f, false);
                Kutu(oda, ad + "UstLama", Boy(L, 0.035f, 0.04f), 0.2f, KM.Plastik, demir, orta + Vector3.up * 0.99f, false);
                Kutu(oda, "Kupeste" + ad, Boy(L + 0.09f, 0.05f, 0.09f), 0.3f, KM.Ahsap, ahsap, orta + Vector3.up * 1.03f, true);
                int n = Mathf.RoundToInt(L / 0.13f);
                for (int i = 1; i < n; i++) Kutu(oda, ad + "Cubuk", new Vector3(0.022f, 0.92f, 0.022f), 0.3f, KM.Plastik, demir, a + u * (L * i / n) + Vector3.up * 0.53f, false);
                KutuCarpisma(oda, ad + "Carpisma", orta + Vector3.up * 0.6f, Boy(L, 1.2f, 0.1f));
                D23Sinir(oda, ad + "Sinir", orta + Vector3.up * 1.6f, Boy(L, 3.2f, 0.1f));
            }
            Korkuluk("KorkulukSol", new Vector3(-RX, 0f, -RZ), new Vector3(-RX, 0f, RZ));
            Korkuluk("KorkulukOn", new Vector3(-RX, 0f, -RZ), new Vector3(RX, 0f, -RZ));
            foreach (var (x, z) in new[] { (-RX, -RZ), (RX, -RZ), (-RX, RZ - 0.03f), (RX, RZ - 0.03f) })
                if (!(b && x > 0f)) Kutu(oda, "KorkulukDirek", new Vector3(0.05f, 1.0f, 0.05f), 0.3f, KM.Plastik, demir, new Vector3(x, 0.5f, z), false);
            float saksiX, kancaX;
            if (b)
            {
                BhcKati(Kutu(oda, "Parapet", new Vector3(0.2f, 1.0f, 2 * RZ), 0.04f, KM.Duz, siva, new Vector3(RX + 0.1f, 0.5f, 0f), true));
                Kutu(oda, "ParapetBas", new Vector3(0.28f, 0.05f, 2 * RZ + 0.04f), 0.2f, KM.Duz, new Color(0.80f, 0.74f, 0.66f), new Vector3(RX + 0.1f, 1.025f, 0f), true);
                Kutu(oda, "ParapetKusak", new Vector3(0.012f, 0.06f, 2 * RZ), 0.2f, KM.Duz, D23Ton(karo, 0.95f), new Vector3(RX + 0.004f, 0.82f, 0f), false);
                D23Sinir(oda, "ParapetSinir", new Vector3(RX + 0.1f, 1.6f, 0f), new Vector3(0.2f, 3.2f, 2 * RZ));
                saksiX = RX + 0.35f; kancaX = RX + 0.25f;
            }
            else
            {
                Korkuluk("KorkulukSag", new Vector3(RX, 0f, -RZ), new Vector3(RX, 0f, RZ));
                saksiX = RX + 0.16f; kancaX = RX + 0.07f;
            }

            // dışa asılı üç uzun çiçek saksılığı (sağ kenar; çarpışmasız süs)
            Color[] cicekler = { new(0.72f, 0.20f, 0.20f), new(0.86f, 0.46f, 0.36f), new(0.94f, 0.92f, 0.86f) };
            for (int s = 0; s < 3; s++)
            {
                float z = -1.05f + s * 1.05f;
                Kutu(oda, "Saksilik", new Vector3(0.2f, 0.2f, 0.85f), 0.2f, KM.Duz, new Color(0.72f, 0.42f, 0.30f), new Vector3(saksiX, 0.92f, z), true);
                Kutu(oda, "SaksilikYaprak", new Vector3(0.2f, 0.1f, 0.82f), 0.5f, KM.Duz, new Color(0.36f, 0.52f, 0.30f), new Vector3(saksiX, 1.05f, z), false);
                foreach (float dz in new[] { -0.3f, 0.3f })
                    Kutu(oda, "SaksilikKanca", new Vector3(0.2f, 0.02f, 0.02f), 0.3f, KM.Plastik, demir, new Vector3(kancaX, 1.065f, z + dz), false);
                for (int k = 0; k < 5; k++)
                    Kutu(oda, "SaksilikCicek", new Vector3(0.1f, 0.08f, 0.1f), 0.5f, KM.Duz, cicekler[(s + k) % 3], new Vector3(saksiX + ((k % 2) * 2 - 1) * 0.04f, 1.12f, z - 0.32f + k * 0.16f), false);
            }

            // korkulukSaksi: sağ kenarda 1,30 m saksı rafı (çocuk 1,25 m'ye uzanır: yetişemez, güvenli raf)
            BhcKati(Kutu(oda, "SaksiRafi", new Vector3(0.2f, 0.04f, 1.0f), 0.15f, KM.Ahsap, ahsap, new Vector3(RX - 0.12f, 1.28f, 0.1f), true));
            foreach (float z in new[] { -0.32f, 0.52f })
                Kutu(oda, "SaksiRafiAyak", new Vector3(0.03f, 0.205f, 0.03f), 0.3f, KM.Plastik, demir, new Vector3(RX - 0.03f, 1.1575f, z), false);
            var ks = Ekle<Yuva>(oda, "KorkulukSaksi", new Vector3(RX - 0.12f, 1.30f, 0.1f));
            ks.kimlik = "korkulukSaksi"; ks.serbest = true; ks.alan = new Vector2(0.08f, 0.45f);

            D23Manzaralar(oda, "Balkon_Arka", 6f, 6f, 8f, 2.5f, new Vector2(20f, 14f));
            D23Yer(oda, new Vector2(2.1f, 1.5f));
            return oda;
        }

        // ------------------------------------------------------------------ 3) Çatı katı & baba atölyesi (Dünya 2, KAM 6)

        /// 5 x 4,5 m, tavan 2,8 m. Arka duvarda çatı eğimini veren iki kalın ahşap mertek (üçgen) + kuşak, sol-ortada eğimli çatı penceresi
        /// (1,3 x 1,1; yerde güneş lekesi); tavanda mahya ve iki kiriş. Sağ duvarda kapı ve delikli ahşap alet panosu (1,5 x 0,9; süs alet
        /// siluetleri). Sol ön köşede yere gömme çatı merdiveni kapağı. Geniş tahta döşeme (şaşırtmalı ek yerleri) + koyu ahşap süpürgelik.
        static Transform CatiGarajKur()
        {
            const float RX = 2.5f, RZ = 2.25f, H = 2.8f, KZ = -1.4f;
            Color zemin = new(0.62f, 0.45f, 0.30f), duvarA = new(0.86f, 0.76f, 0.62f), duvarB = new(0.76f, 0.65f, 0.52f), sup = new(0.38f, 0.25f, 0.17f);
            Color kiris = new(0.44f, 0.30f, 0.20f), krem = new(0.93f, 0.90f, 0.84f), metal = new(0.56f, 0.58f, 0.59f), sap = new(0.62f, 0.28f, 0.22f);
            var oda = new GameObject("CatiGaraj").transform;
            Kutu(oda, "Zemin", new Vector3(2 * RX, 0.3f, 2 * RZ), 0.02f, KM.Duz, zemin, new Vector3(0f, -0.15f, 0f), true);
            for (int i = 1; i < 16; i++) // geniş tahtalar (z boyunca) ve şaşırtmalı ek yerleri
                Kutu(oda, "Derz", new Vector3(0.012f, 0.004f, 2 * RZ), 0f, KM.Duz, D23Ton(zemin, 0.8f), new Vector3(-RX + i * 0.3125f, 0.002f, 0f), false);
            for (int i = 0; i < 16; i++)
                Kutu(oda, "Derz", new Vector3(0.3f, 0.004f, 0.012f), 0f, KM.Duz, D23Ton(zemin, 0.8f), new Vector3(-RX + (i + 0.5f) * 0.3125f, 0.002f, -1.8f + ((i * 37) % 9) * 0.45f), false);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, H, 2 * RZ + 0.3f), 0.02f, KM.Duz, duvarB, new Vector3(RX + 0.15f, H / 2f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(2 * RX, H, 0.3f), 0.02f, KM.Duz, duvarA, new Vector3(0f, H / 2f, RZ + 0.15f), true);
            Kutu(oda, "DuvarSol", new Vector3(0.3f, H, 2 * RZ + 0.3f), 0.02f, KM.Duz, duvarB, new Vector3(-RX - 0.15f, H / 2f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(2 * RX, H, 0.3f), 0.02f, KM.Duz, duvarA, new Vector3(0f, H / 2f, -RZ - 0.15f), false);
            Kutu(oda, "Tavan", new Vector3(2 * RX + 0.6f, 0.2f, 2 * RZ + 0.6f), 0.02f, KM.Duz, new Color(0.80f, 0.70f, 0.56f), new Vector3(0f, H + 0.1f, 0f), false);

            D23Kapi(oda, RX, KZ, new Color(0.56f, 0.40f, 0.28f), krem);
            Kutu(oda, "Supurgelik", new Vector3(2 * RX, 0.1f, 0.04f), 0.05f, KM.Duz, sup, new Vector3(0f, 0.05f, RZ - 0.02f), true);
            D23SagSerit(oda, "SupurgelikSag", RX, -RZ, KZ - 0.47f, 0.05f, 0.1f, 0.04f, sup, true);
            D23SagSerit(oda, "SupurgelikSag", RX, KZ + 0.47f, RZ, 0.05f, 0.1f, 0.04f, sup, true);

            // çatı merteği (arka duvarda üçgen), kuşak, mahya ve tavan kirişleri (hepsi kamera yüksekliğinin üstünde ya da duvarda)
            void Mertek(float x0, float y0, float x1, float y1)
            {
                var d = new Vector2(x1 - x0, y1 - y0);
                var k = Kutu(oda, "CatiMertegi", new Vector3(d.magnitude, 0.2f, 0.16f), 0.12f, KM.Ahsap, kiris, new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, RZ - 0.08f), true);
                k.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            }
            Mertek(-2.35f, 1.9f, 0f, 2.68f); Mertek(2.35f, 1.9f, 0f, 2.68f);
            Kutu(oda, "CatiKusak", new Vector3(2.3f, 0.14f, 0.12f), 0.12f, KM.Ahsap, kiris, new Vector3(0f, 2.3f, RZ - 0.07f), false);
            Kutu(oda, "Mahya", new Vector3(0.18f, 0.18f, 2 * RZ - 0.2f), 0.12f, KM.Ahsap, kiris, new Vector3(0f, 2.7f, 0.1f), false);
            foreach (float z in new[] { -0.8f, 0.7f })
                Kutu(oda, "TavanKirisi", new Vector3(2 * RX, 0.16f, 0.14f), 0.12f, KM.Ahsap, D23Ton(kiris, 1.08f), new Vector3(0f, 2.71f, z), false);

            // eğimli çatı penceresi (üstü odaya yatık) + yerde güneş lekesi
            var pg = Bos("CatiPenceresi", oda, new Vector3(-0.85f, 1.42f, RZ - 0.06f), 0); pg.localEulerAngles = new Vector3(-10f, 0f, 0f);
            Kutu(pg, "PencereCerceve", new Vector3(1.44f, 1.24f, 0.08f), 0.06f, KM.Ahsap, kiris, Vector3.zero, false);
            Kutu(pg, "Pencere", new Vector3(1.3f, 1.1f, 0.03f), 0.04f, KM.Duz, new Color(0.62f, 0.80f, 0.88f), new Vector3(0f, 0f, -0.03f), false);
            Resim(pg, "Pencere_Cati", new Vector3(0f, 0f, -0.047f), new Vector2(1.3f, 1.1f), false);
            Kutu(pg, "PencereKayitDik", new Vector3(0.05f, 1.1f, 0.03f), 0.2f, KM.Ahsap, kiris, new Vector3(0f, 0f, -0.065f), false);
            Kutu(pg, "PencereKayitYatay", new Vector3(1.3f, 0.05f, 0.03f), 0.2f, KM.Ahsap, kiris, new Vector3(0f, 0f, -0.066f), false);
            Kutu(pg, "PencereDenizlik", new Vector3(1.5f, 0.05f, 0.16f), 0.2f, KM.Ahsap, kiris, new Vector3(0f, -0.6f, -0.08f), false);
            Kutu(oda, "IsikLekesi", new Vector3(1.25f, 0.004f, 0.9f), 0.1f, KM.Duz, new Color(0.80f, 0.62f, 0.42f), new Vector3(-0.55f, 0.004f, 1.2f), false)
                .transform.localEulerAngles = new Vector3(0f, 8f, 0f);

            // alet panosu (pegboard): delikler + süs alet siluetleri (eşya değil)
            const float PZ = 0.2f, PY = 1.45f;
            Kutu(oda, "PegboardCerceve", new Vector3(0.04f, 0.98f, 1.58f), 0.05f, KM.Ahsap, kiris, new Vector3(RX - 0.005f, PY, PZ), false);
            Kutu(oda, "Pegboard", new Vector3(0.03f, 0.9f, 1.5f), 0.03f, KM.Ahsap, new Color(0.78f, 0.62f, 0.44f), new Vector3(RX - 0.015f, PY, PZ), false);
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 9; c++)
                    Kutu(oda, "Delik", new Vector3(0.004f, 0.018f, 0.018f), 0.5f, KM.Duz, new Color(0.30f, 0.22f, 0.16f), new Vector3(RX - 0.031f, PY - 0.33f + r * 0.22f, PZ - 0.64f + c * 0.16f), false);
            float ax = RX - 0.045f;
            Kutu(oda, "AletAnahtarSap", new Vector3(0.02f, 0.30f, 0.035f), 0.4f, KM.Plastik, metal, new Vector3(ax, PY + 0.02f, PZ - 0.5f), false);
            Kutu(oda, "AletAnahtarAgiz", new Vector3(0.02f, 0.06f, 0.09f), 0.3f, KM.Plastik, metal, new Vector3(ax, PY + 0.19f, PZ - 0.5f), false);
            Kutu(oda, "AletCekicSap", new Vector3(0.025f, 0.32f, 0.035f), 0.4f, KM.Ahsap, new Color(0.66f, 0.48f, 0.30f), new Vector3(ax, PY - 0.02f, PZ - 0.15f), false);
            Kutu(oda, "AletCekicBas", new Vector3(0.03f, 0.06f, 0.17f), 0.25f, KM.Plastik, metal, new Vector3(ax, PY + 0.16f, PZ - 0.15f), false);
            Kutu(oda, "AletTestere", new Vector3(0.015f, 0.12f, 0.42f), 0.1f, KM.Plastik, metal, new Vector3(ax, PY + 0.05f, PZ + 0.3f), false);
            Kutu(oda, "AletTestereSap", new Vector3(0.03f, 0.12f, 0.1f), 0.35f, KM.Plastik, sap, new Vector3(ax, PY + 0.05f, PZ + 0.56f), false);
            Kutu(oda, "AletTornavidaSap", new Vector3(0.03f, 0.1f, 0.03f), 0.45f, KM.Plastik, sap, new Vector3(ax, PY - 0.24f, PZ + 0.2f), false);
            Kutu(oda, "AletTornavidaUc", new Vector3(0.01f, 0.14f, 0.01f), 0.4f, KM.Plastik, metal, new Vector3(ax, PY - 0.36f, PZ + 0.2f), false);

            // sol ön köşede yere gömme çatı merdiveni kapağı (çerçeve + kapak + çekme kulpu)
            Vector3 mk = new(-1.75f, 0f, -1.5f);
            Kutu(oda, "MerdivenCerceve", new Vector3(1.08f, 0.02f, 0.06f), 0.2f, KM.Ahsap, kiris, new Vector3(mk.x, 0.01f, mk.z - 0.39f), false);
            Kutu(oda, "MerdivenCerceve", new Vector3(1.08f, 0.02f, 0.06f), 0.2f, KM.Ahsap, kiris, new Vector3(mk.x, 0.01f, mk.z + 0.39f), false);
            Kutu(oda, "MerdivenCerceve", new Vector3(0.06f, 0.02f, 0.72f), 0.2f, KM.Ahsap, kiris, new Vector3(mk.x - 0.51f, 0.01f, mk.z), false);
            Kutu(oda, "MerdivenCerceve", new Vector3(0.06f, 0.02f, 0.72f), 0.2f, KM.Ahsap, kiris, new Vector3(mk.x + 0.51f, 0.01f, mk.z), false);
            Kutu(oda, "MerdivenKapagi", new Vector3(0.96f, 0.012f, 0.72f), 0.05f, KM.Ahsap, D23Ton(zemin, 1.1f), new Vector3(mk.x, 0.006f, mk.z), false);
            foreach (float dz in new[] { -0.24f, 0.24f })
                Kutu(oda, "MerdivenKapagiCizgi", new Vector3(0.96f, 0.004f, 0.01f), 0f, KM.Duz, D23Ton(zemin, 0.85f), new Vector3(mk.x, 0.013f, mk.z + dz), false);
            Kutu(oda, "MerdivenKulp", new Vector3(0.14f, 0.02f, 0.035f), 0.4f, KM.Plastik, metal, new Vector3(mk.x + 0.3f, 0.02f, mk.z), false);

            Carpisma(oda, "Pencere", "Derz", "Pegboard", "Delik", "Alet", "Merdiven", "IsikLekesi", "CatiMertegi", "CatiKusak", "Mahya", "TavanKirisi");
            D23Yer(oda, new Vector2(2.4f, 2.15f));
            return oda;
        }

        /// Çatı B: sağ duvarın arka parçasında çatı cumbası (dışa açılan niş, küçük pencere + kaktüs). Aşama 4 yardımcılarıyla A'dan türetilir.
        static string CatiGarajBKur()
        {
            string aYol = $"{PrefabKok}/Oda/CatiGaraj.prefab", hedef = $"{PrefabKok}/Oda/CatiGaraj_B.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(aYol) == null) return "CatiGaraj_B: A prefabı yok";
            var kok = PrefabUtility.LoadPrefabContents(aYol);
            try
            {
                var o = SekilBaslat(kok, "CatiGaraj", 'B');
                if (!DuvarAc(o, 'S', 1.2f, 2.55f))
                {
                    if (File.Exists(hedef)) AssetDatabase.DeleteAsset(hedef);
                    return "CatiGaraj_B: KURULMADI — " + o.hata;
                }
                DuvarUzat(o, 'A', 3.25f);
                var c = new[] { new V2(2.5f, 1.2f), new V2(3.25f, 1.6f), new V2(3.25f, 2.25f) };
                Cep(o, false, true, c);
                CepPencere(o, c[1], c[2], 0.48f, 0.8f, 1.55f, "Pencere_Cati");
                SekilDekor(o, "Dekor_SaksiKaktus", new V2(3.0f, 1.92f), 90f);
                PrefabUtility.SaveAsPrefabAsset(kok, hedef);
                return hedef + ": kuruldu (çatı cumbası, sağ duvar arka parçası +0,75 m)";
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        // ------------------------------------------------------------------ 4) Veranda (Dünya 3, KAM 7)

        /// 5 x 5 m oynanır alan, 10 x 10 m çim. Evin önünde 3,8 x 3,4 m, +4 cm ahşap güverte (VerandaTahta; tahta aralıkları), önünde
        /// krem taş bahçe yolu (TasYol), sağ kenarda çakıl bordür. Arka (+z): badanalı Ege cephesi (DuvarArka), mavi ahşap kapı (kapalı),
        /// turkuaz panjurlu pencere + denizlik (1,355 m, yuva denizlik), pirinç musluk, duvar feneri, kiremit saçak. Sağ (+x): alçak taş
        /// avlu duvarı + saksılar, arka-sağda iki çardak direği ve begonvil kümeleri. Sol/ön: çalı (yol sınırı). Dört yönde Veranda_Arka.
        /// B: sağ duvarda ahşap bahçe kapısı (kapalı) ve çardağın üstünde hasır örtü.
        static Transform VerandaKur(bool b)
        {
            const float RZ = 2.5f;
            Color tahta = new(0.70f, 0.50f, 0.32f), siva = new(0.97f, 0.96f, 0.92f), mavi = new(0.22f, 0.45f, 0.58f), turkuaz = new(0.25f, 0.58f, 0.60f);
            Color tas = new(0.86f, 0.82f, 0.72f), cardak = new(0.56f, 0.40f, 0.27f), yaprak = new(0.32f, 0.48f, 0.28f);
            var oda = new GameObject("Veranda").transform;
            var r = new System.Random(23);
            float R(float a, float c) => a + (float)r.NextDouble() * (c - a);

            BhcKati(Kutu(oda, "CimZemin", new Vector3(10f, 0.3f, 10f), 0.02f, KM.Duz, BhcCim, new Vector3(0f, -0.15f, 0f), true));

            // ahşap güverte: x -2,5..1,3, z -0,9..2,48; tahtalar x boyunca, aralarında koyu derz
            const float GX0 = -2.5f, GX1 = 1.3f, GZ0 = -0.9f;
            float gxm = (GX0 + GX1) / 2f, gL = GX1 - GX0;
            var guverte = Bos("VerandaTahta", oda, Vector3.zero, 0);
            Kutu(guverte, "VerandaTaban", new Vector3(gL, 0.03f, 3.36f), 0.02f, KM.Duz, new Color(0.36f, 0.26f, 0.18f), new Vector3(gxm, 0.012f, GZ0 + 1.68f), false);
            for (int i = 0; i < 21; i++)
                Kutu(guverte, "Tahta" + i, new Vector3(gL, 0.04f, 0.145f), 0.12f, KM.Ahsap, D23Ton(tahta, 0.94f + (i % 3) * 0.04f), new Vector3(gxm, 0.02f, GZ0 + 0.0725f + i * 0.16f), true);
            Kutu(guverte, "VerandaKenarOn", new Vector3(gL + 0.06f, 0.06f, 0.07f), 0.2f, KM.Ahsap, D23Ton(tahta, 0.78f), new Vector3(gxm, 0.03f, GZ0 - 0.035f), true);
            Kutu(guverte, "VerandaKenarSag", new Vector3(0.07f, 0.06f, 3.38f), 0.2f, KM.Ahsap, D23Ton(tahta, 0.78f), new Vector3(GX1 + 0.035f, 0.03f, GZ0 + 1.69f), true);
            KutuCarpisma(oda, "VerandaCarpisma", new Vector3(gxm, 0.02f, GZ0 + 1.69f), new Vector3(gL, 0.04f, 3.38f));

            // taş bahçe yolu (güverte önünden sağ öne)
            var yol = Bos("TasYol", oda, Vector3.zero, 0);
            for (int i = 0; i < 6; i++)
            {
                float t = i / 5f; var p = Vector3.Lerp(new Vector3(0.1f, 0.012f, -1.2f), new Vector3(1.75f, 0.012f, -2.3f), t) + new Vector3(0.06f, 0f, 0.09f) * (i % 2 == 0 ? 1f : -1f);
                BhcDon(Kutu(yol, "Tas" + i, new Vector3(0.40f - (i % 2) * 0.05f, 0.035f, 0.32f), 0.45f, KM.Duz, D23Ton(tas, 0.95f + (i % 3) * 0.03f), p, true), new Vector3(0f, 10f + i * 27f, 0f));
            }
            // çakıl bordür (sağ duvar dibi) ve çim tutamları
            Kutu(oda, "CakilBordur", new Vector3(0.3f, 0.02f, 4.96f), 0.3f, KM.Duz, new Color(0.74f, 0.70f, 0.64f), new Vector3(2.33f, 0.01f, 0f), false);
            for (int i = 0; i < 12; i++)
                BhcDon(Kutu(oda, "Cakil" + i, new Vector3(R(0.04f, 0.07f), 0.03f, R(0.04f, 0.06f)), 0.5f, KM.Duz, D23Ton(new Color(0.70f, 0.67f, 0.62f), R(0.9f, 1.08f)), new Vector3(R(2.22f, 2.44f), 0.025f, R(-2.4f, 2.4f)), false), new Vector3(0f, R(0f, 180f), 0f));
            for (int i = 0, n = 0; i < 60 && n < 14; i++)
            {
                var p = new Vector3(R(-2.3f, 2.1f), 0.012f, R(-2.3f, 2.3f));
                if (p.x < GX1 + 0.15f && p.z > GZ0 - 0.15f) continue;                       // güverte
                if (new Vector2(p.x - 0.9f, p.z + 1.75f).magnitude < 0.75f) continue;     // taş yol
                BhcDon(Kutu(oda, "Tutam" + n, new Vector3(R(0.07f, 0.12f), 0.035f, R(0.06f, 0.1f)), 0.5f, KM.Duz, BhcCimKoyu, p, false), new Vector3(0f, R(0f, 180f), 0f));
                n++;
            }

            // arka cephe: badanalı duvar, mavi kapı boşluğu x -1,85..-0,95, y 0..2,1
            const float KX0 = -1.85f, KX1 = -0.95f, KH = 2.1f, CH = 3.5f, CX = 3.6f;
            float cz = RZ + 0.15f, kxm = (KX0 + KX1) / 2f;
            BhcKati(Kutu(oda, "DuvarArka", new Vector3(KX0 + CX, CH, 0.3f), 0.02f, KM.Duz, siva, new Vector3((KX0 - CX) / 2f, CH / 2f, cz), true));
            BhcKati(Kutu(oda, "DuvarArka", new Vector3(CX - KX1, CH, 0.3f), 0.02f, KM.Duz, siva, new Vector3((KX1 + CX) / 2f, CH / 2f, cz), true));
            BhcKati(Kutu(oda, "DuvarArka", new Vector3(KX1 - KX0, CH - KH, 0.3f), 0.02f, KM.Duz, siva, new Vector3(kxm, (KH + CH) / 2f, cz), true));
            Color bant = new(0.56f, 0.66f, 0.72f);
            Kutu(oda, "CepheBant", new Vector3(KX0 + 3.0f, 0.34f, 0.02f), 0.1f, KM.Duz, bant, new Vector3((KX0 - 3.0f) / 2f, 0.17f, RZ - 0.01f), false);
            Kutu(oda, "CepheBant", new Vector3(2.5f - KX1, 0.34f, 0.02f), 0.1f, KM.Duz, bant, new Vector3((KX1 + 2.5f) / 2f, 0.17f, RZ - 0.01f), false);
            // kapı: hafif içeride, panolu, pirinç kol; mavi boyalı ince pervaz; taş eşik
            Kutu(oda, "VerandaEsik", new Vector3(KX1 - KX0, 0.03f, 0.14f), 0.3f, KM.Duz, tas, new Vector3(kxm, 0.055f, RZ + 0.07f), false);
            BhcKati(Kutu(oda, "VerandaKapisi", new Vector3(KX1 - KX0, 2.03f, 0.05f), 0.06f, KM.Duz, mavi, new Vector3(kxm, 0.07f + 1.015f, RZ + 0.1f), true));
            foreach (var (dx, y, h) in new[] { (-0.2f, 1.5f, 0.75f), (0.2f, 1.5f, 0.75f), (-0.2f, 0.56f, 0.8f), (0.2f, 0.56f, 0.8f) })
                Kutu(oda, "VerandaKapiPano", new Vector3(0.3f, h, 0.02f), 0.2f, KM.Duz, D23Ton(mavi, 0.86f), new Vector3(kxm + dx, y, RZ + 0.07f), false);
            Kutu(oda, "VerandaKapiKolu", new Vector3(0.1f, 0.035f, 0.05f), 0.5f, KM.Plastik, Pirinc, new Vector3(KX1 - 0.12f, 1.0f, RZ + 0.05f), false);
            Kutu(oda, "VerandaPervaz", new Vector3(0.06f, KH, 0.02f), 0.2f, KM.Duz, mavi, new Vector3(KX0 - 0.03f, KH / 2f, RZ - 0.01f), false);
            Kutu(oda, "VerandaPervaz", new Vector3(0.06f, KH, 0.02f), 0.2f, KM.Duz, mavi, new Vector3(KX1 + 0.03f, KH / 2f, RZ - 0.01f), false);
            Kutu(oda, "VerandaPervaz", new Vector3(KX1 - KX0 + 0.12f, 0.06f, 0.02f), 0.2f, KM.Duz, mavi, new Vector3(kxm, KH + 0.03f, RZ - 0.01f), false);
            // pencere (turkuaz panjurlar açık) + denizlik (yüksek, çocuk yetişemez)
            D23Pencere(oda, "Pencere", new Vector3(0.9f, 1.85f, RZ), new Vector2(1.0f, 0.9f), turkuaz);
            BhcKati(Kutu(oda, "Denizlik", new Vector3(1.3f, 0.05f, 0.24f), 0.2f, KM.Duz, new Color(0.93f, 0.91f, 0.86f), new Vector3(0.9f, 1.33f, RZ - 0.12f), true));
            // pirinç bahçe musluğu, duvar feneri, saçak
            Kutu(oda, "DuvarMusluguPlaka", new Vector3(0.12f, 0.12f, 0.015f), 0.3f, KM.Plastik, D23Ton(Pirinc, 0.85f), new Vector3(1.95f, 0.55f, RZ - 0.0075f), false);
            Kutu(oda, "DuvarMusluguGovde", new Vector3(0.06f, 0.06f, 0.09f), 0.4f, KM.Plastik, Pirinc, new Vector3(1.95f, 0.55f, RZ - 0.045f), false);
            Kutu(oda, "DuvarMusluguAgiz", new Vector3(0.03f, 0.08f, 0.03f), 0.4f, KM.Plastik, Pirinc, new Vector3(1.95f, 0.49f, RZ - 0.08f), false);
            Kutu(oda, "DuvarMusluguKol", new Vector3(0.1f, 0.02f, 0.02f), 0.4f, KM.Plastik, Pirinc, new Vector3(1.95f, 0.6f, RZ - 0.06f), false);
            Kutu(oda, "DuvarFeneri", new Vector3(0.12f, 0.2f, 0.1f), 0.3f, KM.Plastik, new Color(0.30f, 0.28f, 0.26f), new Vector3(-0.55f, 2.25f, RZ - 0.05f), false);
            Kutu(oda, "DuvarFeneriCam", new Vector3(0.08f, 0.12f, 0.06f), 0.4f, KM.Plastik, new Color(1f, 0.90f, 0.62f), new Vector3(-0.55f, 2.24f, RZ - 0.09f), false);
            Kutu(oda, "Sacak", new Vector3(7.2f, 0.14f, 0.7f), 0.1f, KM.Duz, BhcCati, new Vector3(0f, CH + 0.07f, RZ - 0.05f), true);
            Kutu(oda, "SacakAlin", new Vector3(7.2f, 0.08f, 0.04f), 0.3f, KM.Duz, siva, new Vector3(0f, CH + 0.02f, RZ - 0.4f), false);

            // sağ: alçak taş avlu duvarı (+ B: ahşap bahçe kapısı) ve üstünde saksılar
            Color[] cicek = { new(0.78f, 0.22f, 0.24f), new(0.94f, 0.92f, 0.86f), new(0.70f, 0.24f, 0.46f) };
            float[] saksiZ;
            if (b)
            {
                D23TasDuvar(oda, -2.5f, -1.7f, 7); D23TasDuvar(oda, -0.7f, 2.5f, 8);
                foreach (float z in new[] { -1.63f, -0.77f })
                    BhcKati(Kutu(oda, "BahceKapisiDirek", new Vector3(0.16f, 0.95f, 0.14f), 0.15f, KM.Duz, new Color(0.82f, 0.78f, 0.70f), new Vector3(2.675f, 0.475f, z), true));
                for (int i = 0; i < 5; i++)
                    Kutu(oda, "BahceKapisiTahta", new Vector3(0.04f, 0.72f, 0.11f), 0.2f, KM.Duz, turkuaz, new Vector3(2.62f, 0.44f, -1.48f + i * 0.14f), true);
                foreach (float y in new[] { 0.2f, 0.66f })
                    Kutu(oda, "BahceKapisiKusak", new Vector3(0.03f, 0.06f, 0.7f), 0.2f, KM.Duz, D23Ton(turkuaz, 0.85f), new Vector3(2.655f, y, -1.2f), false);
                KutuCarpisma(oda, "BahceKapisiCarpisma", new Vector3(2.6f, 0.6f, -1.2f), new Vector3(0.2f, 1.2f, 1.0f));
                saksiZ = new[] { -2.1f, 0.0f, 1.0f };
            }
            else
            {
                D23TasDuvar(oda, -2.5f, 2.5f, 7);
                saksiZ = new[] { -1.6f, -0.4f, 1.0f };
            }
            for (int i = 0; i < saksiZ.Length; i++) D23Saksi(oda, new Vector3(2.68f, 0.81f, saksiZ[i]), cicek[i % cicek.Length]);

            // çardak (arka-sağ): iki direk, kiriş, çıtalar (kamera yüksekliğinin üstünde) + begonvil
            foreach (float z in new[] { 0.3f, 2.25f })
                BhcKati(Kutu(oda, "CardakDirek", new Vector3(0.12f, 2.72f, 0.12f), 0.15f, KM.Ahsap, cardak, new Vector3(2.3f, 1.36f, z), true));
            Kutu(oda, "CardakKiris", new Vector3(0.14f, 0.16f, 2.6f), 0.15f, KM.Ahsap, cardak, new Vector3(2.3f, 2.8f, 1.2f), true);
            for (int i = 0; i < 6; i++)
                Kutu(oda, "CardakCita", new Vector3(1.1f, 0.06f, 0.08f), 0.2f, KM.Ahsap, D23Ton(cardak, 1.08f), new Vector3(2.4f, 2.91f, 0.15f + i * 0.43f), false);
            if (b) Kutu(oda, "HasirOrtu", new Vector3(1.1f, 0.03f, 2.3f), 0.2f, KM.Duz, new Color(0.80f, 0.68f, 0.46f), new Vector3(2.4f, 2.955f, 1.2f), true);
            Color[] beg = { new(0.70f, 0.22f, 0.46f), new(0.80f, 0.34f, 0.54f), new(0.62f, 0.20f, 0.42f) };
            for (int i = 0; i < 9; i++)
            {
                float s = R(0.26f, 0.42f);
                Kutu(oda, "Begonvil", new Vector3(s, s * 0.7f, s), 0.5f, KM.Duz, beg[i % 3], new Vector3(2.4f + R(-0.25f, 0.35f), 3.0f + R(0f, 0.1f), 0.1f + i * 0.28f), false);
            }
            for (int i = 0; i < 6; i++)
                Kutu(oda, "BegonvilYaprak", new Vector3(0.3f, 0.18f, 0.26f), 0.5f, KM.Duz, yaprak, new Vector3(2.5f + R(-0.2f, 0.3f), 2.96f, 0.3f + i * 0.4f), false);
            for (int i = 0; i < 5; i++) // arka direğe sarılan dal
                Kutu(oda, "Begonvil", new Vector3(0.2f, 0.18f, 0.16f), 0.5f, KM.Duz, beg[(i + 1) % 3], new Vector3(2.4f + (i % 2) * 0.04f, 0.9f + i * 0.38f, 2.36f), false);

            D23KenarCali(oda, new Color(0.40f, 0.53f, 0.33f), 0.9f);

            // yuvalar: yer, kapı önü (paspas), pencere denizliği (yüksek, güvenli)
            D23Yer(oda, new Vector2(2.4f, 2.4f));
            D23KapiOnu(oda, "VerandaKapiOnu", "verandaKapiOnu", new Vector3(kxm, 0.04f, 2.1f));
            var dz = Ekle<Yuva>(oda, "DenizlikYeri", new Vector3(0.9f, 1.355f, RZ - 0.13f)); dz.kimlik = "denizlik"; dz.serbest = true; dz.alan = new Vector2(0.6f, 0.1f);

            D23Manzaralar(oda, "Veranda_Arka", 5f, 5f, 7.5f, 4.5f, new Vector2(18f, 10f));
            return oda;
        }

        // ------------------------------------------------------------------ 5) Plaj avlusu (Dünya 3, KAM 8)

        /// 5 x 5 m oynanır alan, 10 x 10 m kum (Zemin). Sol arkadan sağ öne dört yıpranmış iskele tahtası (IskeleTahta0..3).
        /// Arka (+z): 1,05 m mavi-beyaz çizgili sahil çiti + plaj kapısı payandası; arka sol köşede plaj şemsiyesi (FBX), arka sağda açık
        /// hava duşu (boru, başlık, musluk, ızgara) ve dar su borusu. Sağ (+x): alçak taş duvar, üstünde can simidi asılı iskele direği
        /// (FBX), hasır gölgelik. Sol/ön: kum setleri ve sahil otu (yol sınırı). Deniz yıldızı ve çakıl süsleri. Dört yönde Plaj_Arka.
        /// B: iskele tahtaları sağda düz (arkadan öne), arka sınır çit yerine alçak beyaz taş set.
        static Transform PlajAvluKur(bool b, string semsiyeYol, string simitYol)
        {
            const float RZ = 2.5f;
            Color kum = new(0.93f, 0.83f, 0.60f), tahta = new(0.66f, 0.56f, 0.44f), tahtaKoyu = new(0.48f, 0.38f, 0.28f);
            Color mavi = new(0.30f, 0.50f, 0.64f), beyaz = new(0.94f, 0.93f, 0.89f), metal = new(0.62f, 0.64f, 0.64f), hasir = new(0.80f, 0.68f, 0.46f);
            var oda = new GameObject("PlajAvlu").transform;
            var r = new System.Random(41);
            float R(float a, float c) => a + (float)r.NextDouble() * (c - a);

            BhcKati(Kutu(oda, "Zemin", new Vector3(10f, 0.3f, 10f), 0.02f, KM.Duz, kum, new Vector3(0f, -0.15f, 0f), true));

            // iskele tahtaları: her biri iki alt kiriş + yedi çapraz çıta; tek kutu çarpıştırıcı
            var merkezler = new Vector3[4]; float boy, aci;
            if (!b)
            {
                Vector3 s = new(-0.95f, 0f, 1.8f), d = new(0.85f, 0f, -1.15f);
                for (int i = 0; i < 4; i++) merkezler[i] = s + d * i;
                boy = 1.3f; aci = Mathf.Atan2(-d.z, d.x) * Mathf.Rad2Deg;
            }
            else
            {
                for (int i = 0; i < 4; i++) merkezler[i] = new Vector3(1.45f, 0f, 1.8f - i * 1.2f);
                boy = 1.1f; aci = 90f;
            }
            for (int i = 0; i < 4; i++)
            {
                var t = Bos("IskeleTahta" + i, oda, merkezler[i], 0); t.localEulerAngles = new Vector3(0f, aci, 0f);
                foreach (float z in new[] { -0.2f, 0.2f })
                    Kutu(t, "IskeleKiris", new Vector3(boy, 0.03f, 0.06f), 0.2f, KM.Ahsap, tahtaKoyu, new Vector3(0f, 0.015f, z), false);
                for (int k = 0; k < 7; k++)
                    Kutu(t, "IskeleCita", new Vector3(0.15f, 0.03f, 0.55f), 0.15f, KM.Ahsap, D23Ton(tahta, 0.9f + ((i * 7 + k) % 3) * 0.06f),
                        new Vector3(-boy / 2f + 0.075f + k * (boy - 0.15f) / 6f, 0.045f, 0f), true);
                KutuCarpisma(t, "IskeleCarpisma", new Vector3(0f, 0.03f, 0f), new Vector3(boy, 0.06f, 0.55f));
            }

            // kum dalgacıkları (alçak, çarpışmasız), deniz yıldızları ve çakıllar
            for (int i = 0, n = 0; i < 60 && n < 12; i++)
            {
                var p = new Vector3(R(-2.3f, 2.3f), 0.006f, R(-2.3f, 2.2f));
                bool yakin = false; foreach (var m in merkezler) if (new Vector2(p.x - m.x, p.z - m.z).magnitude < 0.85f) yakin = true;
                if (yakin) continue;
                BhcDon(Kutu(oda, "KumDalga" + n, new Vector3(R(0.5f, 0.9f), 0.025f, R(0.12f, 0.2f)), 0.5f, KM.Duz, D23Ton(kum, R(0.93f, 1.04f)), p, false), new Vector3(0f, R(-30f, 30f), 0f));
                n++;
            }
            foreach (var p in new[] { new Vector3(-2.0f, 0.008f, -0.9f), new Vector3(0.6f, 0.008f, 2.0f), new Vector3(2.1f, 0.008f, -2.0f) })
            {
                var y = Bos("DenizYildizi", oda, p, 0); y.localEulerAngles = new Vector3(0f, R(0f, 72f), 0f);
                for (int k = 0; k < 5; k++)
                {
                    var kol = Kutu(y, "Kol", new Vector3(0.035f, 0.015f, 0.11f), 0.5f, KM.Duz, new Color(0.82f, 0.46f, 0.32f), Quaternion.Euler(0f, k * 72f, 0f) * new Vector3(0f, 0f, 0.05f), false);
                    kol.transform.localEulerAngles = new Vector3(0f, k * 72f, 0f);
                }
            }
            foreach (var p in new[] { new Vector3(-1.9f, 0f, -2.1f), new Vector3(-1.75f, 0f, -2.2f), new Vector3(0.2f, 0f, -2.25f), new Vector3(2.2f, 0f, 0.9f), new Vector3(-2.2f, 0f, 0.3f), new Vector3(-0.3f, 0f, 2.25f) })
                BhcDon(Kutu(oda, "Cakil", new Vector3(R(0.05f, 0.09f), 0.035f, R(0.04f, 0.07f)), 0.5f, KM.Duz, D23Ton(new Color(0.66f, 0.64f, 0.60f), R(0.85f, 1.1f)), p + Vector3.up * 0.017f, false), new Vector3(0f, R(0f, 180f), 0f));

            // arka sınır: A çizgili sahil çiti (+ plaj kapısı payandası), B alçak taş set
            if (!b)
            {
                for (int i = 0; i < 31; i++)
                {
                    float x = -2.4f + i * 0.16f; var c = i % 2 == 0 ? mavi : beyaz;
                    Kutu(oda, "CitTahta" + i, new Vector3(0.12f, 0.96f, 0.025f), 0.15f, KM.Duz, c, new Vector3(x, 0.48f, RZ), true);
                    BhcDon(Kutu(oda, "CitUc" + i, new Vector3(0.085f, 0.085f, 0.025f), 0.1f, KM.Duz, c, new Vector3(x, 0.96f, RZ), true), new Vector3(0f, 0f, 45f));
                }
                foreach (float y in new[] { 0.3f, 0.75f })
                    Kutu(oda, "CitKusak", new Vector3(4.9f, 0.07f, 0.03f), 0.2f, KM.Duz, D23Ton(mavi, 0.85f), new Vector3(0f, y, RZ + 0.03f), true);
                var pay = Kutu(oda, "PlajKapisiPayanda", new Vector3(0.95f, 0.06f, 0.025f), 0.2f, KM.Duz, D23Ton(mavi, 0.85f), new Vector3(0.72f, 0.52f, RZ + 0.05f), false);
                pay.transform.localEulerAngles = new Vector3(0f, 0f, 30f);
                foreach (float y in new[] { 0.3f, 0.75f })
                    Kutu(oda, "PlajKapisiMentese", new Vector3(0.06f, 0.05f, 0.02f), 0.3f, KM.Plastik, new Color(0.30f, 0.28f, 0.26f), new Vector3(0.24f, y, RZ - 0.02f), false);
                KutuCarpisma(oda, "CitCarpisma", new Vector3(0f, 0.6f, RZ + 0.06f), new Vector3(5.0f, 1.2f, 0.1f));
            }
            else
            {
                Kutu(oda, "TasSet", new Vector3(5.0f, 0.8f, 0.3f), 0.06f, KM.Duz, new Color(0.93f, 0.91f, 0.86f), new Vector3(0f, 0.4f, RZ + 0.15f), true);
                Kutu(oda, "TasSetBas", new Vector3(5.0f, 0.06f, 0.38f), 0.2f, KM.Duz, new Color(0.34f, 0.54f, 0.66f), new Vector3(0f, 0.83f, RZ + 0.15f), true);
                KutuCarpisma(oda, "TasSetCarpisma", new Vector3(0f, 0.6f, RZ + 0.1f), new Vector3(5.0f, 1.2f, 0.2f));
            }
            D23Sinir(oda, "SinirArka", new Vector3(0f, 1.8f, RZ + 0.12f), new Vector3(5.2f, 3.6f, 0.1f));

            // arka sol köşe: plaj şemsiyesi (gölge verir; direğine görünmez çarpıştırıcı)
            if (D23Dekor(oda, semsiyeYol, new Vector3(-1.85f, 0f, 1.75f), 0f) != null)
                KutuCarpisma(oda, "SemsiyeCarpisma", new Vector3(-1.85f, 1.0f, 1.75f), new Vector3(0.3f, 2.0f, 0.3f));

            // arka sağ: açık hava duşu + ızgara + dar su borusu (taş duvara girer)
            Kutu(oda, "DusBoru", new Vector3(0.05f, 2.1f, 0.05f), 0.4f, KM.Plastik, metal, new Vector3(2.05f, 1.05f, 2.42f), true);
            Kutu(oda, "DusKol", new Vector3(0.04f, 0.04f, 0.32f), 0.4f, KM.Plastik, metal, new Vector3(2.05f, 2.08f, 2.26f), false);
            Kutu(oda, "DusBasligi", new Vector3(0.16f, 0.05f, 0.16f), 0.45f, KM.Plastik, metal, new Vector3(2.05f, 2.04f, 2.1f), false);
            Kutu(oda, "DusMusluk", new Vector3(0.07f, 0.07f, 0.07f), 0.4f, KM.Plastik, Pirinc, new Vector3(2.05f, 0.95f, 2.36f), false);
            Kutu(oda, "DusMuslukKol", new Vector3(0.1f, 0.02f, 0.02f), 0.4f, KM.Plastik, new Color(0.70f, 0.26f, 0.20f), new Vector3(2.05f, 1.0f, 2.33f), false);
            for (int i = 0; i < 5; i++)
                Kutu(oda, "DusIzgara", new Vector3(0.62f, 0.03f, 0.09f), 0.2f, KM.Ahsap, D23Ton(tahta, 0.95f), new Vector3(2.05f, 0.015f, 1.88f + i * 0.11f), false);
            Kutu(oda, "SuBorusu", new Vector3(0.45f, 0.04f, 0.04f), 0.45f, KM.Plastik, metal, new Vector3(2.27f, 0.05f, 2.42f), false);
            KutuCarpisma(oda, "DusCarpisma", new Vector3(2.05f, 1.05f, 2.42f), new Vector3(0.14f, 2.1f, 0.14f));

            // sağ: alçak taş duvar, üstünde can simidi direği (FBX), hasır gölgelik (direkleri duvarın dışında)
            D23TasDuvar(oda, -2.5f, 2.5f, 9);
            D23Sinir(oda, "SinirSag", new Vector3(2.62f, 1.8f, 0f), new Vector3(0.1f, 3.6f, 5.2f));
            D23Dekor(oda, simitYol, new Vector3(2.675f, 0.81f, 0.2f), 90f);
            foreach (float z in new[] { 0.95f, 2.2f })
                Kutu(oda, "HasirDirek", new Vector3(0.1f, 2.4f, 0.1f), 0.2f, KM.Ahsap, tahtaKoyu, new Vector3(3.1f, 1.2f, z), true);
            Kutu(oda, "HasirGolgelik", new Vector3(1.3f, 0.06f, 1.45f), 0.3f, KM.Duz, hasir, new Vector3(2.55f, 2.43f, 1.58f), true);
            Kutu(oda, "HasirSacak", new Vector3(0.05f, 0.14f, 1.45f), 0.3f, KM.Duz, D23Ton(hasir, 0.92f), new Vector3(1.92f, 2.35f, 1.58f), false);

            // sol / ön: kum setleri + sahil otu (yol sınırı)
            D23KenarCali(oda, D23Ton(kum, 0.9f), 0.7f);
            for (int i = 0; i < 8; i++)
            {
                Kutu(oda, "CaliSolOt" + i, new Vector3(0.04f, 0.3f, 0.04f), 0.4f, KM.Duz, new Color(0.58f, 0.62f, 0.38f), new Vector3(-2.75f + R(-0.1f, 0.1f), 0.82f, -2.2f + i * 0.6f), false)
                    .transform.localEulerAngles = new Vector3(R(-15f, 15f), 0f, R(-15f, 15f));
                Kutu(oda, "CaliOnOt" + i, new Vector3(0.04f, 0.3f, 0.04f), 0.4f, KM.Duz, new Color(0.58f, 0.62f, 0.38f), new Vector3(-2.2f + i * 0.62f, 0.82f, -2.75f + R(-0.1f, 0.1f)), false)
                    .transform.localEulerAngles = new Vector3(R(-15f, 15f), 0f, R(-15f, 15f));
            }

            D23Yer(oda, new Vector2(2.4f, 2.4f));
            D23Manzaralar(oda, "Plaj_Arka", 5f, 5f, 7.5f, 4.5f, new Vector2(18f, 10f));
            return oda;
        }

        // ------------------------------------------------------------------ 6) KAM 2 yan oda kabuğu (Dünya 2 Desen B)

        /// 3,2 x 3,2 m, tavan 2,7 m kompakt mini oda; bölümde Yerlesim olarak konum (6, 0, 0)'a konur, kamera2 (4,7; 2,4; -1,3) yerel
        /// (-1,3; 2,4; -1,3) köşesinden bakar (ana odayla aynı düzen: görünen duvarlar +x ve +z). Kök adı "YanOda" içerir (denetim istisnası).
        /// Kendi serbest yuvası "yanOdaYer" (ana odanın "yer"iyle karışmasın).
        static Transform YanOdaKur()
        {
            const float R = 1.6f, H = 2.7f;
            Color zemin = new(0.72f, 0.54f, 0.38f), duvarA = new(0.90f, 0.82f, 0.70f), duvarB = new(0.84f, 0.75f, 0.64f), sup = new(0.48f, 0.32f, 0.22f);
            var oda = new GameObject("D2_YanOda").transform;
            Kutu(oda, "Zemin", new Vector3(2 * R, 0.3f, 2 * R), 0.02f, KM.Duz, zemin, new Vector3(0f, -0.15f, 0f), true);
            for (int i = 1; i < 8; i++)
                Kutu(oda, "Derz", new Vector3(2 * R, 0.004f, 0.01f), 0f, KM.Duz, D23Ton(zemin, 0.85f), new Vector3(0f, 0.002f, -R + i * 0.4f), false);
            Kutu(oda, "DuvarSag", new Vector3(0.3f, H, 2 * R + 0.3f), 0.02f, KM.Duz, duvarB, new Vector3(R + 0.15f, H / 2f, 0.15f), true);
            Kutu(oda, "DuvarArka", new Vector3(2 * R, H, 0.3f), 0.02f, KM.Duz, duvarA, new Vector3(0f, H / 2f, R + 0.15f), true);
            Kutu(oda, "DuvarSol", new Vector3(0.3f, H, 2 * R + 0.3f), 0.02f, KM.Duz, duvarB, new Vector3(-R - 0.15f, H / 2f, -0.15f), false);
            Kutu(oda, "DuvarOn", new Vector3(2 * R, H, 0.3f), 0.02f, KM.Duz, duvarA, new Vector3(0f, H / 2f, -R - 0.15f), false);
            Kutu(oda, "Tavan", new Vector3(2 * R + 0.6f, 0.2f, 2 * R + 0.6f), 0.02f, KM.Duz, new Color(0.97f, 0.94f, 0.88f), new Vector3(0f, H + 0.1f, 0f), false);
            Kutu(oda, "Supurgelik", new Vector3(2 * R, 0.09f, 0.04f), 0.05f, KM.Duz, sup, new Vector3(0f, 0.045f, R - 0.02f), true);
            D23SagSerit(oda, "SupurgelikSag", R, -R, R, 0.045f, 0.09f, 0.04f, sup, true);
            Kutu(oda, "Pencere", new Vector3(0.9f, 0.8f, 0.08f), 0.08f, KM.Duz, new Color(0.62f, 0.80f, 0.88f), new Vector3(0.55f, 1.55f, R - 0.02f), false);
            Kutu(oda, "PencereCerceve", new Vector3(1.04f, 0.94f, 0.05f), 0.06f, KM.Duz, Color.white, new Vector3(0.55f, 1.55f, R + 0.01f), false);
            YanOdaDekor(oda, R);
            Carpisma(oda, "Pencere", "Derz", "Dekor");
            PencereSusu(oda, "Pencere_Cati", new Vector3(0.55f, 1.55f, R - 0.06f), new Vector2(0.9f, 0.8f), new Color(0.66f, 0.54f, 0.40f));
            var y = Ekle<Yuva>(oda, "YanOdaYer", Vector3.zero); y.kimlik = "yanOdaYer"; y.serbest = true; y.alan = new Vector2(1.4f, 1.4f);
            return oda;
        }

        /// Yan oda duvar dekoru (Aşama 6 Dünya 3, 2026-12-19: KAM 2 görüntüleri çıplaktı). Yalnız görünen duvarlarda, 1,2 m'nin
        /// üstünde (yerdeki seviye eşyalarına ve "yanOdaYer"e değmez): arka duvarda kavanozlu, kitaplı raf; sağ duvarda deniz manzaralı
        /// çerçeveli resim ve askıda hasır şapka + havlu. Statik, çarpışmasız ("Dekor" adlı parçalar Carpisma'dan hariç).
        static void YanOdaDekor(Transform oda, float R)
        {
            Color ahsap = new(0.56f, 0.40f, 0.28f), cerceve = new(0.92f, 0.89f, 0.82f);
            // arka duvar rafı (pencerenin solu)
            float rz = R - 0.12f;
            Kutu(oda, "DekorRaf", new Vector3(0.8f, 0.04f, 0.22f), 0.1f, KM.Ahsap, ahsap, new Vector3(-0.85f, 1.72f, rz), true);
            foreach (float x in new[] { -1.15f, -0.55f })
                Kutu(oda, "DekorRafAyak", new Vector3(0.03f, 0.14f, 0.16f), 0.1f, KM.Ahsap, D23Ton(ahsap, 0.85f), new Vector3(x, 1.63f, rz + 0.02f), false);
            Color[] kav = { new(0.86f, 0.52f, 0.36f), new(0.62f, 0.74f, 0.52f), new(0.92f, 0.78f, 0.42f) };
            for (int i = 0; i < 3; i++)
            {
                float h = 0.14f + i % 2 * 0.04f;
                Kutu(oda, "DekorKavanoz", new Vector3(0.1f, h, 0.1f), 0.45f, KM.Duz, kav[i], new Vector3(-1.12f + i * 0.14f, 1.74f + h / 2f, rz), false);
                Kutu(oda, "DekorKavanozKapak", new Vector3(0.105f, 0.03f, 0.105f), 0.3f, KM.Duz, new Color(0.88f, 0.86f, 0.80f), new Vector3(-1.12f + i * 0.14f, 1.755f + h, rz), false);
            }
            Color[] kitap = { new(0.36f, 0.50f, 0.62f), new(0.72f, 0.36f, 0.32f), new(0.82f, 0.70f, 0.46f) };
            for (int i = 0; i < 3; i++)
                Kutu(oda, "DekorKitap", new Vector3(0.05f, 0.22f - i * 0.02f, 0.16f), 0.1f, KM.Duz, kitap[i], new Vector3(-0.68f + i * 0.055f, 1.74f + (0.22f - i * 0.02f) / 2f, rz), false);
            // sağ duvar: çerçeveli deniz resmi
            float rx = R - 0.03f;
            Kutu(oda, "DekorCerceve", new Vector3(0.04f, 0.5f, 0.66f), 0.1f, KM.Ahsap, cerceve, new Vector3(rx, 1.62f, -0.45f), false);
            Kutu(oda, "DekorResimGok", new Vector3(0.02f, 0.2f, 0.56f), 0.05f, KM.Duz, new Color(0.70f, 0.84f, 0.90f), new Vector3(rx - 0.02f, 1.71f, -0.45f), false);
            Kutu(oda, "DekorResimDeniz", new Vector3(0.02f, 0.14f, 0.56f), 0.05f, KM.Duz, new Color(0.30f, 0.56f, 0.66f), new Vector3(rx - 0.02f, 1.54f, -0.45f), false);
            Kutu(oda, "DekorResimKum", new Vector3(0.02f, 0.06f, 0.56f), 0.05f, KM.Duz, new Color(0.90f, 0.80f, 0.58f), new Vector3(rx - 0.02f, 1.44f, -0.45f), false);
            Kutu(oda, "DekorResimYelken", new Vector3(0.02f, 0.1f, 0.06f), 0.3f, KM.Duz, Color.white, new Vector3(rx - 0.03f, 1.66f, -0.3f), false);
            // sağ duvar: askı, hasır şapka ve havlu
            Kutu(oda, "DekorAski", new Vector3(0.04f, 0.06f, 0.6f), 0.1f, KM.Ahsap, ahsap, new Vector3(rx, 1.5f, 0.75f), false);
            foreach (float z in new[] { 0.55f, 0.95f })
                Kutu(oda, "DekorAskiCivi", new Vector3(0.08f, 0.03f, 0.03f), 0.3f, KM.Duz, D23Ton(ahsap, 0.8f), new Vector3(rx - 0.05f, 1.5f, z), false);
            Kutu(oda, "DekorSapkaKenar", new Vector3(0.03f, 0.34f, 0.34f), 0.5f, KM.Duz, new Color(0.84f, 0.72f, 0.48f), new Vector3(rx - 0.06f, 1.38f, 0.55f), false);
            Kutu(oda, "DekorSapkaTepe", new Vector3(0.08f, 0.16f, 0.16f), 0.5f, KM.Duz, new Color(0.80f, 0.66f, 0.42f), new Vector3(rx - 0.1f, 1.4f, 0.55f), false);
            Kutu(oda, "DekorSapkaBant", new Vector3(0.085f, 0.04f, 0.165f), 0.4f, KM.Duz, new Color(0.30f, 0.52f, 0.62f), new Vector3(rx - 0.1f, 1.36f, 0.55f), false);
            Kutu(oda, "DekorHavlu", new Vector3(0.03f, 0.42f, 0.24f), 0.2f, KM.Duz, new Color(0.88f, 0.50f, 0.42f), new Vector3(rx - 0.05f, 1.29f, 0.95f), false);
            for (int i = 0; i < 3; i++)
                Kutu(oda, "DekorHavluCizgi", new Vector3(0.032f, 0.03f, 0.245f), 0.2f, KM.Duz, Color.white, new Vector3(rx - 0.05f, 1.16f + i * 0.08f, 0.95f), false);
        }

        [MenuItem("Yaramaz/Entegrasyon/Dünya 2-3 yan odasını kur")]
        public static string Dunya23YanOdaKur()
        {
            var sb = new StringBuilder();
            D23Kaydet(sb, YanOdaKur(), "Mobilya/D2_YanOda");
            AssetDatabase.SaveAssets();
            return sb.ToString();
        }
    }
}
