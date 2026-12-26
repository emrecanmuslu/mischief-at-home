using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Meta ev odasının 3B görünümü (Tasarim/Meta_Ev_Plani.md, Aşama 5): seçili şeklin çokgen konturuna göre keçe zemin ve
    /// duvarlar (Kutu3B, seviye odalarıyla aynı dil), şekle özel yapılar (ada, bar, merdiven, duşakabin, platform, kemer) ve
    /// yerleştirilmiş eşyalar (modellerin yalnız görüntüsü). Açık oda Sims kesiti: kameraya bakan duvarlar alçak. Kilitli oda
    /// dört yanı kapalı, keçe çatılı (Ev_Kilitli_Cati), üstünde asma kilit (Ev_Asma_Kilit). Modeller EvVarliklari'ndan (Addressables).
    /// Izgara hücresi 0,25 m; zemin hücresi (x, y) = (sağa, içeri). Duvar eşyası: yon = duvar sırası (Duvarlar), x = duvar
    /// boyunca hücre, y = yükseklik hücresi.
    /// </summary>
    public class EvOda : MonoBehaviour
    {
        public const float H = 0.25f;
        public static readonly Vector3 Kok = new(300f, 0f, 300f);
        /// Ev kamerası odaya bu yönden bakar (yaw −45°): bu yöne bakan duvarlar alçak çizilir.
        static readonly Vector2 KameraYonu = new(0.7071f, -0.7071f);

        public EvOdasi Oda { get; private set; }
        public bool AcikOda { get; private set; }
        /// Seçili şeklin sınırı (oda yerelinde, m).
        public Rect Sinir2 { get; private set; }
        public float En => Sinir2.width;
        public float Derin => Sinir2.height;
        public float Yuksek => Oda.duvarYukseklik * H;
        public Vector3 Merkez => transform.TransformPoint(new Vector3(Sinir2.center.x, 0f, Sinir2.center.y));
        /// Kilitli odanın asma kilidi (Evim ekranı sallar).
        public Transform KilitT { get; private set; }

        /// Eşya asılabilen duvarlar (tam yükseklik): a → b oda yerelinde (m), n içeri bakan normal.
        public struct Duvar { public Vector2 a, b, n; public float uzun; public int hucre; }
        public readonly List<Duvar> Duvarlar = new();
        /// İç duvar parçaları (duvar deseni boyaması için; asıl renk ve yan duvar mı).
        readonly List<(Kutu3B k, Color renk, bool yan)> duvarKutulari = new();

        /// Kurulan eşyalar (kimlik → nesne).
        public readonly Dictionary<string, GameObject> nesneler = new();
        readonly Dictionary<string, Bounds> sinirlar = new(); // eşyanın kendi (dönmemiş) sınırı, taban-orta noktasına göre
        readonly List<GameObject> isiklar = new();

        public static EvOda Kur(EvOdasi oda, Transform ust, bool acik, bool kalici = true)
        {
            var g = new GameObject("Oda_" + oda.kimlik); g.transform.SetParent(ust, false);
            g.transform.localPosition = new Vector3(oda.konum.x * H, 0f, oda.konum.y * H);
            var e = g.AddComponent<EvOda>(); e.Oda = oda; e.AcikOda = acik;
            oda.MaskeSifirla();
            e.Yapi();
            if (acik) e.Dogrula(kalici);
            return e;
        }

        /// Son Dogrula'da envantere dönen / yakın bir yere taşınan eşya sayısı (Evim açılınca oyuncuya bildirilir).
        public int Donen { get; private set; }
        public int Tasinan { get; private set; }

        /// Kayıttaki eşyaları kurar. Kayıtlı yer artık uygun değilse (model/boyut/yüzey kuralı değişti, eski kayıt) önce aynı
        /// yüzeyde en yakın uygun yere taşınır; hiç yer yoksa envantere döner (bedava; Evim bildirir — sessiz kayıp yok).
        /// kalici = false (şekil önizlemesi): sığmayan yalnız gösterilmez, kayıt değişmez. Dönüş: envantere dönen eşya sayısı.
        public int Dogrula(bool kalici = true)
        {
            int donen = 0, tasinan = 0;
            var liste = new List<Ev.Yer>(); foreach (var y in Ev.Esyalar(Oda)) if (y.konuldu) liste.Add(y);
            // önce zemin, sonra duvar, en son üst yüzey (ev sahibi önce kurulsun)
            liste.Sort((p, q) => Sira(p.yuzey).CompareTo(Sira(q.yuzey)));
            foreach (var y in liste)
            {
                var e = Esya(y.e); if (e == null) continue;
                var g = Gorsel(e); nesneler[y.e] = g; g.SetActive(false);
                if (Uygun(e, y.x, y.y, y.yon, (EvYuzey)y.yuzey, out float h, y.e, false)) // kayıtlı düzen: yapı denetimi yeni kurala göre eşyayı düşürmesin
                {
                    if ((EvYuzey)y.yuzey == EvYuzey.Ust && kalici && Mathf.Abs(h - y.h) > 0.005f) Ev.Koy(Oda, y.e, y.x, y.y, y.yon, EvYuzey.Ust, h); // yüzey yüksekliği yeni ölçüme göre
                    Yerlestir(g.transform, e, y.x, y.y, y.yon, (EvYuzey)y.yuzey, (EvYuzey)y.yuzey == EvYuzey.Ust ? h : 0f);
                    g.SetActive(true);
                }
                else if (kalici && YakinYer(e, y, out int nx, out int ny, out int nyon, out float nh))
                {
                    Ev.Koy(Oda, y.e, nx, ny, nyon, (EvYuzey)y.yuzey, nh);
                    Yerlestir(g.transform, e, nx, ny, nyon, (EvYuzey)y.yuzey, nh);
                    g.SetActive(true); tasinan++;
                }
                else { EsyaSil(y.e); if (kalici) Ev.Kaldir(Oda, y.e); donen++; }
            }
            Donen = donen; Tasinan = tasinan;
            return donen;
            static int Sira(int yz) => yz == (int)EvYuzey.Zemin ? 0 : yz == (int)EvYuzey.Duvar ? 1 : 2;
        }

        /// Kayıtlı yeri geçersiz kalan eşya için aynı yüzeyde en yakın uygun yer (önce kayıtlı yön, sonra öbürleri; duvarda önce aynı duvar).
        bool YakinYer(EvEsyasi e, Ev.Yer y, out int x, out int yy, out int yon, out float h)
        {
            x = yy = yon = 0; h = 0f; var yz = (EvYuzey)y.yuzey; float en = float.MaxValue; bool oldu = false;
            if ((e.yuzey & yz) == 0) return false;
            if (yz == EvYuzey.Duvar)
            {
                for (int w = 0; w < Duvarlar.Count; w++)
                    for (int j = 1; j + e.iz.y <= Oda.duvarYukseklik; j++)
                        for (int i = 0; i + e.iz.x <= Duvarlar[w].hucre; i++)
                        {
                            float u = (w == y.yon ? 0f : 1000f) + (i - y.x) * (i - y.x) + (j - y.y) * (j - y.y) * 4f; if (u >= en) continue;
                            if (!Uygun(e, i, j, w, yz, out _, y.e)) continue;
                            en = u; x = i; yy = j; yon = w; oldu = true;
                        }
                return oldu;
            }
            for (int r = 0; r < 4; r++)
            {
                int ry = (y.yon + r) % 4;
                for (int i = 0; i < Oda.boyut.x; i++)
                    for (int j = 0; j < Oda.boyut.y; j++)
                    {
                        float u = r * 0.5f + (i - y.x) * (i - y.x) + (j - y.y) * (j - y.y); if (u >= en) continue;
                        if (!Uygun(e, i, j, ry, yz, out float hh, y.e)) continue;
                        en = u; x = i; yy = j; yon = ry; h = yz == EvYuzey.Ust ? hh : 0f; oldu = true;
                    }
            }
            return oldu;
        }

        // ================= yapı =================
        void Yapi()
        {
            var k = EvOdasi.Ayikla(Oda.Kontur); int n = k.Length; // ardışık aynı nokta zemin kabartmasını bozar (Cumba 14×14)
            var mn = k[0]; var mx = k[0]; foreach (var v in k) { mn = Vector2.Min(mn, v); mx = Vector2.Max(mx, v); }
            Sinir2 = Rect.MinMaxRect(mn.x * H, mn.y * H, mx.x * H, mx.y * H);
            // saat yönünün tersi mi (alan > 0)
            float alan = 0f; for (int i = 0; i < n; i++) { var a = k[i]; var b = k[(i + 1) % n]; alan += a.x * b.y - b.x * a.y; }
            bool ters = alan < 0f;
            // zemin: konturun kabartması (önbellekli ağ)
            var cevre = new List<Vector2>(n); for (int i = 0; i < n; i++) cevre.Add(k[ters ? n - 1 - i : i] * H);
            var ay = ArayuzAyarlari.Ornek;
            var zm = MeshUretici.KabartOnbellekli("evzemin_" + Oda.kimlik + "_" + Oda.SekilNo, cevre, 0.2f, 0.03f);
            if (ay != null) Parca.Mesh(transform, "Zemin", zm, ay.duzRenk, Oda.zemin, new Vector3(0f, -0.1f, 0f), new Vector3(90f, 0f, 0f));
            // duvarlar: kenar başına bir parça; kameraya bakan kenarlar alçak (Sims kesiti)
            float alcak = 0.3f, t = 0.12f;
            Color ic = Oda.duvar, icSol = Oda.duvar * 0.94f, dis = new(0.90f, 0.84f, 0.74f); ic.a = icSol.a = 1f;
            Duvarlar.Clear(); duvarKutulari.Clear();
            for (int i = 0; i < n; i++)
            {
                Vector2 a = cevre[i], b = cevre[(i + 1) % n], d = b - a; float uz = d.magnitude; if (uz < 0.01f) continue;
                var yon = d / uz; var disN = new Vector2(yon.y, -yon.x); // saat yönünün tersinde dış normal sağda
                bool kameraya = Vector2.Dot(disN, KameraYonu) > 0.25f;
                float h = AcikOda && kameraya ? alcak : Yuksek;
                var orta = (a + b) * 0.5f + disN * (t * 0.5f);
                float aci = Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg;
                Color renk = AcikOda ? (Mathf.Abs(disN.x) > Mathf.Abs(disN.y) ? icSol : ic) : dis * (Mathf.Abs(disN.x) > Mathf.Abs(disN.y) ? 0.93f : 1f); renk.a = 1f;
                var dk = Kutu(kameraya ? "DuvarOn" : "DuvarArka", new Vector3(orta.x, h * 0.5f, orta.y), new Vector3(uz + t * 2f, h, t), renk, null, 0.02f, -aci);
                if (AcikOda && !kameraya) duvarKutulari.Add((dk.GetComponent<Kutu3B>(), renk, Mathf.Abs(disN.x) > Mathf.Abs(disN.y))); // alçak ön kesit desensiz (odanın kendi rengi)
                if (AcikOda && !kameraya) Duvarlar.Add(new Duvar { a = a, b = b, n = -disN, uzun = uz, hucre = Mathf.FloorToInt(uz / H + 0.01f) });
            }
            var sk = Oda.Sekil;
            if (sk?.yapilar != null) foreach (var y in sk.yapilar) if (y != null) YapiKur(y);
            if (!AcikOda) { Cati(); Kilit(); }
            else DesenBoya(Oda.Desen);
        }

        /// Duvar deseni (2026-12-21): iç duvarlar desen malzemesine geçer (boş kimlik: odanın kendi rengi). Kâğıt sekmesinde
        /// denerken oda yeniden kurulmaz, yalnız bu çağrılır. Kilitli odanın dış duvarı desensiz kalır.
        public void DesenBoya(string kimlik)
        {
            if (!AcikOda) return;
            var m = string.IsNullOrEmpty(kimlik) ? null : EvVarliklari.Desen(kimlik);
            foreach (var (k, renk, yan) in duvarKutulari)
            {
                if (k == null) continue;
                if (m != null) { k.malzeme = Kutu3B.Malzeme.Ozel; k.ozelMalzeme = m; k.renk = yan ? new Color(0.94f, 0.94f, 0.94f, 1f) : Color.white; }
                else { k.malzeme = Kutu3B.Malzeme.Duz; k.ozelMalzeme = null; k.renk = renk; }
                k.Kur();
            }
        }

        /// Kilitli odanın çatısı: Ev_Kilitli_Cati modeli şeklin sınırına ölçeklenir; model yoksa basamaklı keçe çatı.
        void Cati()
        {
            var m = EvVarliklari.Model("Ev_Kilitli_Cati");
            if (m != null)
            {
                var c = Instantiate(m, transform); c.name = "Cati";
                c.transform.localPosition = new Vector3(Sinir2.center.x, Yuksek, Sinir2.center.y);
                c.transform.localScale = new Vector3((En + 0.35f) / 4.4f, 1f, (Derin + 0.35f) / 3.8f);
                return;
            }
            float w = En, d = Derin;
            for (int k = 0; k < 3; k++)
            {
                float ic = k * Mathf.Min(w, d) * 0.16f, sac = k == 0 ? 0.18f : 0f;
                var c = Oda.cati * (1f - k * 0.06f); c.a = 1f;
                Kutu("Cati", new Vector3(Sinir2.center.x, Yuksek + 0.09f + k * 0.17f, Sinir2.center.y), new Vector3(Mathf.Max(0.2f, w - ic * 2f + sac * 2f), 0.18f, Mathf.Max(0.2f, d - ic * 2f + sac * 2f)), c);
            }
        }

        /// Çatının üstünde keçe asma kilit (kameraya dönük; Evim ekranı hafifçe sallar).
        void Kilit()
        {
            var tut = new GameObject("Kilit").transform; tut.SetParent(transform, false);
            // çatının kameraya bakan saçağının önünde asılı (çatının arkasında kalmasın); kamera (+x, -z) yönünde
            var one = new Vector3(0.707f, 0f, -0.707f) * (Mathf.Min(En, Derin) * 0.5f + 0.25f);
            tut.localPosition = new Vector3(Sinir2.center.x, Yuksek + 1.55f, Sinir2.center.y) + one; tut.localRotation = Quaternion.Euler(0f, -45f, 0f);
            var m = EvVarliklari.Model("Ev_Asma_Kilit");
            if (m != null)
            {
                var k = Instantiate(m, tut); k.transform.localPosition = new Vector3(0f, -0.65f * 2f, 0f); k.transform.localScale = Vector3.one * 2f; // asılma noktası üstte
            }
            else
            {
                var sari = new Color(0.95f, 0.75f, 0.30f); var koyu = new Color(0.55f, 0.42f, 0.30f);
                tut.localScale = Vector3.one * 2.2f;
                Kutu("Govde", new Vector3(0f, -0.6f, 0f), new Vector3(0.55f, 0.45f, 0.2f), sari, tut, 0.25f);
                Kutu("KulpUst", new Vector3(0f, -0.13f, 0f), new Vector3(0.42f, 0.08f, 0.08f), koyu, tut, 0.4f);
            }
            KilitT = tut;
        }

        // ---------------- şekil yapıları ----------------
        void YapiKur(EvYapi y)
        {
            var iz = y.yon % 2 == 0 ? y.iz : new Vector2Int(y.iz.y, y.iz.x);
            var m = new Vector3((y.hucre.x + iz.x * 0.5f) * H, 0f, (y.hucre.y + iz.y * 0.5f) * H);
            var kok = new GameObject("Yapi_" + y.tur).transform; kok.SetParent(transform, false); kok.localPosition = m;
            kok.localRotation = Quaternion.Euler(0f, 180f + y.yon * 90f, 0f);
            float w = y.iz.x * H, d = y.iz.y * H; // dönmemiş (yapının kendi) en/derin
            Color ahsap = new(0.72f, 0.52f, 0.36f), beyaz = new(0.95f, 0.94f, 0.92f), metal = new(0.62f, 0.63f, 0.66f);
            var ym = EvVarliklari.Model(y.model);
            if (ym != null)
            {
                var g = GorselKopya(ym, kok, Vector3.zero, 1f, out _);
                g.name = "Model";
                return;
            }
            switch (y.tur)
            {
                case "merdiven": // kameradan uzağa (yapının arkasına, -z yerelde ön) doğru çıkan ahşap merdiven + korkuluk
                    {
                        int adim = 7; float yuk = 0.21f;
                        for (int i = 0; i < adim; i++)
                        {
                            float z = d * 0.5f - (i + 0.5f) * d / adim, h = (i + 1) * yuk;
                            Kutu("Basamak", new Vector3(0f, h * 0.5f, z), new Vector3(w, h, d / adim + 0.005f), ahsap * (i % 2 == 0 ? 1f : 0.94f), kok, 0.06f);
                        }
                        // korkuluk açık tarafta: yapının yerel +x'i oda ortasına bakıyorsa +x kenarı, yoksa -x kenarı (duvar tarafı korkuluksuz)
                        var yanD = kok.localRotation * Vector3.right; var ortaY = new Vector3(Sinir2.center.x, 0f, Sinir2.center.y) - m;
                        float yx = (Vector3.Dot(yanD, ortaY) >= 0f ? 1f : -1f) * (w * 0.5f - 0.04f);
                        for (int i = 0; i <= adim; i += 2)
                        {
                            float z = d * 0.5f - i * d / adim, h = i * yuk + 0.75f;
                            Kutu("Dikme", new Vector3(yx, h * 0.5f, z), new Vector3(0.06f, h, 0.06f), ahsap * 0.8f, kok, 0.3f);
                        }
                        float tepe = adim * yuk;
                        var kup = Kutu("Tirabzan", new Vector3(yx, tepe * 0.5f + 0.78f, 0f), new Vector3(0.07f, 0.07f, Mathf.Sqrt(d * d + tepe * tepe)), ahsap * 0.75f, kok, 0.4f);
                        kup.localRotation = Quaternion.Euler(Mathf.Atan2(tepe, d) * Mathf.Rad2Deg, 0f, 0f);
                        break;
                    }
                case "dus": // cam duşakabin: beyaz tekne, iki cam yüz, duş başlığı
                    {
                        Kutu("Tekne", new Vector3(0f, 0.04f, 0f), new Vector3(w, 0.08f, d), beyaz, kok, 0.25f);
                        var cam = new Color(0.78f, 0.90f, 0.95f, 0.30f);
                        Cam("CamOn", new Vector3(0f, 1.0f, d * 0.5f - 0.02f), new Vector3(w, 1.85f, 0.03f), cam, kok);
                        Cam("CamYan", new Vector3(-w * 0.5f + 0.02f, 1.0f, 0f), new Vector3(0.03f, 1.85f, d), cam, kok);
                        Kutu("Cerceve", new Vector3(-w * 0.5f + 0.02f, 1.93f, d * 0.5f - 0.02f), new Vector3(0.05f, 0.05f, 0.05f), metal, kok, 0.3f);
                        Kutu("Boru", new Vector3(w * 0.25f, 1.45f, -d * 0.5f + 0.05f), new Vector3(0.04f, 0.9f, 0.04f), metal, kok, 0.4f);
                        Kutu("Baslik", new Vector3(w * 0.25f, 1.88f, -d * 0.5f + 0.14f), new Vector3(0.16f, 0.04f, 0.16f), metal, kok, 0.4f);
                        break;
                    }
                case "platform": // spa platformu: tahta döşemeli yükselti + önde basamak
                    {
                        Kutu("Doseme", new Vector3(0f, 0.09f, -0.06f), new Vector3(w, 0.18f, d - 0.12f), ahsap, kok, 0.08f);
                        for (int i = 1; i < 6; i++) Kutu("Cita", new Vector3(-w * 0.5f + i * w / 6f, 0.182f, -0.06f), new Vector3(0.015f, 0.01f, d - 0.16f), ahsap * 0.8f, kok, 0.2f);
                        Kutu("Basamak", new Vector3(0f, 0.045f, d * 0.5f - 0.07f), new Vector3(w * 0.6f, 0.09f, 0.16f), ahsap * 0.9f, kok, 0.1f);
                        break;
                    }
                case "kemer": // ahşap kemer: duvara yaslı iki dikme ve kavisli üst (alan kesmez)
                    {
                        float kw = Mathf.Max(w, 1f);
                        Kutu("DikmeSol", new Vector3(-kw * 0.5f, 1.0f, 0.1f), new Vector3(0.14f, 2.0f, 0.16f), ahsap, kok, 0.15f);
                        Kutu("DikmeSag", new Vector3(kw * 0.5f, 1.0f, 0.1f), new Vector3(0.14f, 2.0f, 0.16f), ahsap, kok, 0.15f);
                        for (int i = 0; i < 5; i++)
                        {
                            float a0 = Mathf.PI * (i + 0.5f) / 5f;
                            var p = new Vector3(-Mathf.Cos(a0) * kw * 0.5f, 2.0f + Mathf.Sin(a0) * 0.32f, 0.1f);
                            var parca = Kutu("Yay", p, new Vector3(kw * 0.5f * Mathf.PI / 5f + 0.05f, 0.14f, 0.16f), ahsap * 0.95f, kok, 0.15f);
                            parca.localRotation = Quaternion.Euler(0f, 0f, (a0 - Mathf.PI * 0.5f) * Mathf.Rad2Deg);
                        }
                        break;
                    }
            }
        }

        void Cam(string ad, Vector3 yer, Vector3 boy, Color renk, Transform ust)
        {
            var ay = ArayuzAyarlari.Ornek;
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(ust, false); g.transform.localPosition = yer;
            var k = g.AddComponent<Kutu3B>(); k.boyut = boy; k.kose = 0.02f; k.malzeme = ay != null && ay.plastikSaydam != null ? Kutu3B.Malzeme.Ozel : Kutu3B.Malzeme.Duz;
            k.ozelMalzeme = ay != null ? ay.plastikSaydam : null; k.renk = renk;
            g.SetActive(true);
        }

        Transform Kutu(string ad, Vector3 yer, Vector3 boy, Color renk, Transform ust = null, float kose = 0.02f, float yaw = 0f)
        {
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(ust != null ? ust : transform, false); g.transform.localPosition = yer; g.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            var k = g.AddComponent<Kutu3B>(); k.boyut = boy; k.kose = kose; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk;
            g.SetActive(true);
            return g.transform;
        }

        // ================= eşya görüntüsü =================
        /// Eşyanın yalnız görüntüsü: model pasif bir tutucuda kopyalanır, görüntü dışı bileşenler (oyun, fizik, çarpışma) sökülür,
        /// sonra açılır. Taban-orta noktası sarmalayıcının merkezine oturur.
        public GameObject Gorsel(EvEsyasi e)
        {
            var g = GorselKopya(EvVarliklari.Model(e.model), transform, e.donus, e.olcek, out var b);
            g.name = e.kimlik;
            sinirlar[e.kimlik] = b;
            return g;
        }

        static GameObject GorselKopya(GameObject model, Transform ust, Vector3 donus, float olcek, out Bounds sinir)
        {
            var sar = new GameObject("Gorsel"); sar.SetActive(false);
            sar.transform.SetParent(ust, false);
            if (model == null) { sar.SetActive(true); sinir = new Bounds(new Vector3(0f, H * 0.5f, 0f), Vector3.one * H); return sar; } // model yüklenemedi: boş tutucu (kayıt bozulmaz)
            var m = Instantiate(model, sar.transform); m.transform.localPosition = Vector3.zero; m.transform.localRotation = Quaternion.Euler(donus);
            m.transform.localScale = model.transform.localScale * (olcek > 0f ? olcek : 1f);
            Yuva.IsaretleriGizle(m); // bölüm bulmacasının sarı hedef halkaları (Yuva.Awake çalışmayacak): görünmez ve boyuta girmez
            var silinecek = new List<Component>();
            foreach (var c in m.GetComponentsInChildren<Component>(true))
            {
                // görüntü bileşenleri ve şeklini çalışma zamanında kuran ağ üreticileri (Kutu3B, Canak3B, Sekil3B) kalır
                if (c is Transform || c is MeshFilter || c is Renderer || c is Kutu3B || c is Canak3B || c is Sekil3B || c is ModelRengi) continue;
                silinecek.Add(c);
            }
            foreach (var c in silinecek) if (c is MonoBehaviour) DestroyImmediate(c);
            foreach (var c in silinecek) if (c != null && !(c is Rigidbody)) DestroyImmediate(c);
            foreach (var c in silinecek) if (c != null) DestroyImmediate(c);
            var once = sar.transform.rotation; sar.transform.rotation = Quaternion.identity; // sınır dönmemişken
            sar.SetActive(true); // ağ üreticileri (OnEnable) burada kendi renderer'ını kurar; gölge ayarı ondan sonra
            foreach (var r in m.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            var b = new Bounds(sar.transform.position, Vector3.zero); bool ilk = true;
            foreach (var r in m.GetComponentsInChildren<Renderer>()) { if (!r.enabled || r is ParticleSystemRenderer) continue; if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            var alt = new Vector3(b.center.x, b.min.y, b.center.z) - sar.transform.position;
            m.transform.position -= alt;
            sar.transform.rotation = once;
            var ls = sar.transform.lossyScale; var boy = new Vector3(b.size.x / Mathf.Max(1e-4f, ls.x), b.size.y / Mathf.Max(1e-4f, ls.y), b.size.z / Mathf.Max(1e-4f, ls.z));
            sinir = new Bounds(new Vector3(0f, boy.y * 0.5f, 0f), boy);
            return sar;
        }

        public Bounds Sinir(string kimlik) => sinirlar.TryGetValue(kimlik, out var b) ? b : new Bounds(new Vector3(0f, H * 0.5f, 0f), Vector3.one * H);

        public EvEsyasi Esya(string kimlik)
        {
            if (Oda.esyalar != null) foreach (var e in Oda.esyalar) if (e != null && e.kimlik == kimlik) return e;
            return null;
        }

        /// Kayıttaki yerine kurar (yoksa yeni görüntü üretir).
        public GameObject EsyaKur(Ev.Yer y)
        {
            var e = Esya(y.e); if (e == null) return null;
            if (!nesneler.TryGetValue(y.e, out var g) || g == null) { g = Gorsel(e); nesneler[y.e] = g; }
            g.SetActive(true);
            Yerlestir(g.transform, e, y.x, y.y, y.yon, (EvYuzey)y.yuzey, y.h);
            return g;
        }

        public void EsyaSil(string kimlik)
        {
            if (nesneler.TryGetValue(kimlik, out var g) && g != null) Destroy(g);
            nesneler.Remove(kimlik);
        }

        // ================= ızgara =================
        /// Zemin doluluğu (şeklin dışı, yapılar ve zemine konmuş eşyaların izleri). haric: taşınan eşya.
        /// Zemin doluluğu. Halılar (kategori Zemin) ayrı katmandır: mobilya halının üstüne konur, halı mobilyanın altına girer;
        /// hali=true yalnız halıları, false yalnız öbür zemin eşyalarını sayar.
        /// yukselti=true: spa platformunun döşemesi (yükseltilmiş zemin) boş sayılır; üstündeki eşyalar yine doldurur.
        public bool[,] ZeminDolu(string haric = null, bool hali = false, bool yukselti = false)
        {
            var d = new bool[Oda.boyut.x, Oda.boyut.y];
            for (int i = 0; i < Oda.boyut.x; i++) for (int j = 0; j < Oda.boyut.y; j++) d[i, j] = !Oda.Hucre(i, j) && !(yukselti && Yukseltide(i, j));
            foreach (var y in Ev.Esyalar(Oda))
            {
                if (!y.konuldu || y.e == haric || y.yuzey != (int)EvYuzey.Zemin) continue;
                if (!nesneler.ContainsKey(y.e)) continue; // henüz kurulmamış (doğrulama sırasında)
                var e = Esya(y.e); if (e == null || (e.kategori == EvKategori.Zemin) != hali) continue; var iz = Iz(e, y.yon, EvYuzey.Zemin);
                for (int i = y.x; i < y.x + iz.x; i++) for (int j = y.y; j < y.y + iz.y; j++) if (i >= 0 && j >= 0 && i < Oda.boyut.x && j < Oda.boyut.y) d[i, j] = true;
            }
            return d;
        }

        /// İstenen yere en yakın boş zemin alanı (boy kadar hücre).
        public Vector2Int BosHucre(Vector2Int istek, Vector2Int boy)
        {
            var d = ZeminDolu(); Vector2Int en = istek; float enU = float.MaxValue;
            for (int x = 0; x <= Oda.boyut.x - boy.x; x++)
                for (int y = 0; y <= Oda.boyut.y - boy.y; y++)
                {
                    bool bos = true;
                    for (int i = 0; i < boy.x && bos; i++) for (int j = 0; j < boy.y && bos; j++) if (d[x + i, y + j]) bos = false;
                    if (!bos) continue;
                    float u = (new Vector2(x, y) - istek).sqrMagnitude; if (u < enU) { enU = u; en = new Vector2Int(x, y); }
                }
            return en;
        }

        /// Izgara izi (yöne göre en/derin yer değiştirir).
        public static Vector2Int Iz(EvEsyasi e, int yon, EvYuzey yuzey) => yuzey == EvYuzey.Duvar || yon % 2 == 0 ? e.iz : new Vector2Int(e.iz.y, e.iz.x);

        /// Yerel konum ve dönüş (oda kökünde). Duvar eşyası: yon = duvar sırası.
        public void Yerlestir(Transform t, EvEsyasi e, int x, int y, int yon, EvYuzey yuzey, float h)
        {
            var iz = Iz(e, yon, yuzey); var b = Sinir(e.kimlik);
            if (yuzey == EvYuzey.Duvar)
            {
                if (yon < 0 || yon >= Duvarlar.Count) { t.localPosition = Vector3.zero; return; }
                var w = Duvarlar[yon]; var dir = (w.b - w.a) / w.uzun;
                var p = w.a + dir * ((x + iz.x * 0.5f) * H) + w.n * (b.size.z * 0.5f);
                t.localPosition = new Vector3(p.x, y * H, p.y);
                t.localRotation = Quaternion.LookRotation(new Vector3(-w.n.x, 0f, -w.n.y));
                ParlamaCevir(t);
                return;
            }
            if (yuzey == EvYuzey.Zemin) h = ZeminY(e, x, y, yon); // zemin eşyası: spa platformunun üstündeyse döşeme yüksekliğinde
            t.localPosition = new Vector3((x + iz.x * 0.5f) * H, h, (y + iz.y * 0.5f) * H);
            // yön standardı (2026-12-26): modelin ön yüzü -Z (duvar eşyaları ve eski seviye modelleriyle aynı); yon 0 → ön yüz odanın önüne (kameraya)
            t.localRotation = Quaternion.Euler(0f, yon * 90f, 0f);
            ParlamaCevir(t);
        }

        // ================= geçerlilik (iç içe geçme yok) =================
        /// Aday yer uygun mu (h: Ust yüzeyinde ev sahibinin tepe yüksekliği). haric: taşınan eşyanın kendisi.
        public bool Uygun(EvEsyasi e, int x, int y, int yon, EvYuzey yz, out float h, string haric, bool yapiDenetle = true)
        {
            h = 0f;
            if ((e.yuzey & yz) == 0) return false;
            var o = Oda;
            if (yz == EvYuzey.Zemin)
            {
                var iz = Iz(e, yon, yz); var d = ZeminDolu(haric, e.kategori == EvKategori.Zemin, true); int yk = 0;
                for (int i = x; i < x + iz.x; i++) for (int j = y; j < y + iz.y; j++)
                {
                    if (i < 0 || j < 0 || i >= o.boyut.x || j >= o.boyut.y || d[i, j]) return false;
                    if (Yukseltide(i, j)) yk++;
                }
                if (yk > 0 && yk < iz.x * iz.y) return false; // yarısı platformda yarısı yerde olmaz (platform sınırları içinde)
            }
            else if (yz == EvYuzey.Duvar)
            {
                if (yon < 0 || yon >= Duvarlar.Count) return false;
                if (x < 0 || y < 1 || x + e.iz.x > Duvarlar[yon].hucre || y + e.iz.y > o.duvarYukseklik) return false;
            }
            string ev = null;
            if (yz == EvYuzey.Ust && !UstYeri(e, x, y, yon, haric, out h, out ev)) return false;
            // şekil yapıları (kemer, duşakabin, merdiven, tezgâh…) eşyayla iç içe geçmez (zemin ve duvar eşyası; kayıtlı düzende denetlenmez)
            if (yapiDenetle && yz != EvYuzey.Ust && e.kategori != EvKategori.Zemin)
            {
                var yk = AdayKutu(e, x, y, yon, yz, 0f);
                foreach (var yb in YapiKutulari) if (yb.Intersects(yk)) return false;
            }
            // kutu çakışması: adayın kutusu başka hiçbir eşyanınkine girmez (üstüne konduğu ev sahibi hariç: yüzeye oturur)
            var ak = AdayKutu(e, x, y, yon, yz, h);
            foreach (var k in Ev.Esyalar(o))
            {
                if (!k.konuldu || k.e == haric || k.e == e.kimlik || k.e == ev) continue;
                var ke = Esya(k.e); if (ke != null && (ke.kategori == EvKategori.Zemin) != (e.kategori == EvKategori.Zemin)) continue; // halı katmanı ayrı
                var b = KutuYerel(k.e); if (b.size == Vector3.zero) continue;
                if (Daralt(b, 0.03f).Intersects(ak)) return false;
            }
            return true;
        }

        /// Üst yüzey yeri: adayın gerçek kutusu (dönmüş) bir ev sahibinin kullanılabilir üst yüzey dikdörtgeninin içinde mi
        /// (ev sahibinin kendi ekseninde, ±4,5 cm pay). h: yüzeyin oda yerelindeki yüksekliği; ev: ev sahibi kimliği.
        public bool UstYeri(EvEsyasi e, int x, int y, int yon, string haric, out float h, out string ev)
        {
            h = 0f; ev = null; const float Pay = 0.045f; // 4,5 cm taşma payı (yaprakları sınır kutusunu büyüten saksı TV ünitesine sığsın, 2026-12-26)
            var ak = AdayKutu(e, x, y, yon, EvYuzey.Ust, 0f, false);
            foreach (var k in Ev.Esyalar(Oda))
            {
                if (!k.konuldu || k.e == haric || k.e == e.kimlik) continue; var he = Esya(k.e); if (he == null || !he.ustuneKonur) continue;
                if (!nesneler.TryGetValue(k.e, out var hg) || hg == null || !hg.activeSelf) continue;
                var ht = hg.transform; var alan = UstAlan(he); var ters = Quaternion.Inverse(ht.localRotation);
                var c = ters * (ak.center - ht.localPosition); var ex = DonmusBoy(ters, ak.extents);
                if (c.x - ex.x < alan.xMin - Pay || c.x + ex.x > alan.xMax + Pay || c.z - ex.z < alan.yMin - Pay || c.z + ex.z > alan.yMax + Pay) continue;
                h = ht.localPosition.y + UstY(he); ev = k.e; return true;
            }
            return false;
        }

        /// Ev sahibinin kullanılabilir üst yüzeyi (kendi ekseninde x/z, m). Editör ölçmediyse sınır kutusunun tepesi.
        public Rect UstAlan(EvEsyasi he)
        {
            if (he.ustAlan.width > 0.01f && he.ustAlan.height > 0.01f) return he.ustAlan;
            var b = Sinir(he.kimlik); return new Rect(-b.extents.x, -b.extents.z, b.size.x, b.size.z);
        }
        /// Üst yüzeyin tabandan yüksekliği (editör ölçümü; yoksa sınır kutusunun tepesi).
        public float UstY(EvEsyasi he) => he.ustAlan.width > 0.01f && he.ustAlan.height > 0.01f ? he.ustYukseklik : Sinir(he.kimlik).size.y;

        /// Kutuyu her eksende en çok m kadar (ama boyunun yarısından fazla değil) daraltır: ince eşyanın (flama) kalınlığı eksiye düşmez.
        public static Bounds Daralt(Bounds b, float m)
        {
            var ex = b.extents; ex = new Vector3(ex.x - Mathf.Min(m, ex.x * 0.5f), ex.y - Mathf.Min(m, ex.y * 0.5f), ex.z - Mathf.Min(m, ex.z * 0.5f));
            return new Bounds(b.center, ex * 2f);
        }
        /// Dönmüş kutunun eksen hizalı boyu (mutlak döndürme matrisi; 45° duvarda da doğru).
        public static Vector3 DonmusBoy(Quaternion r, Vector3 s)
        {
            var m = Matrix4x4.Rotate(r);
            return new Vector3(Mathf.Abs(m.m00) * s.x + Mathf.Abs(m.m01) * s.y + Mathf.Abs(m.m02) * s.z,
                               Mathf.Abs(m.m10) * s.x + Mathf.Abs(m.m11) * s.y + Mathf.Abs(m.m12) * s.z,
                               Mathf.Abs(m.m20) * s.x + Mathf.Abs(m.m21) * s.y + Mathf.Abs(m.m22) * s.z);
        }

        List<Bounds> yapiKutulari;
        /// Şekil yapılarının kutuları (oda yerelinde, ilk sorguda bir kez hesaplanır; şekil değişince oda yeniden kurulur).
        List<Bounds> YapiKutulari
        {
            get
            {
                if (yapiKutulari != null) return yapiKutulari;
                yapiKutulari = new List<Bounds>();
                foreach (Transform c in transform)
                {
                    if (!c.name.StartsWith("Yapi_")) continue;
                    bool ilk = true; var b = new Bounds();
                    foreach (var r in c.GetComponentsInChildren<Renderer>())
                    {
                        var w = r.bounds; var mn = transform.InverseTransformPoint(w.min); var mx = transform.InverseTransformPoint(w.max);
                        var yb = new Bounds((mn + mx) * 0.5f, new Vector3(Mathf.Abs(mx.x - mn.x), Mathf.Abs(mx.y - mn.y), Mathf.Abs(mx.z - mn.z)));
                        if (ilk) { b = yb; ilk = false; } else b.Encapsulate(yb);
                    }
                    if (!ilk) yapiKutulari.Add(Daralt(b, 0.03f));
                }
                return yapiKutulari;
            }
        }

        /// Konulmuş eşyanın kutusu (oda yerelinde). Kurulmamışsa boş.
        public Bounds KutuYerel(string kimlik)
        {
            if (!nesneler.TryGetValue(kimlik, out var g) || g == null || !g.activeSelf) return new Bounds();
            var b = Sinir(kimlik); var t = g.transform;
            return new Bounds(t.localPosition + t.localRotation * b.center, DonmusBoy(t.localRotation, b.size));
        }

        // ================= yükseltilmiş zemin (spa platformu, kullanıcı kararı 2026-12-26) =================
        /// Platform döşemesinin üst yüksekliği (YapiKur "platform": döşeme 0,18 m).
        public const float PlatformY = 0.18f;
        bool[,] yukselti; bool yukseltiVar;
        /// Hücre platform döşemesinin tamamen içinde mi (önündeki basamak satırı hariç). Şekil değişince oda yeniden kurulur.
        public bool Yukseltide(int i, int j)
        {
            if (yukselti == null) YukseltiKur();
            return yukseltiVar && i >= 0 && j >= 0 && i < Oda.boyut.x && j < Oda.boyut.y && yukselti[i, j];
        }
        public bool YukseltiVar { get { if (yukselti == null) YukseltiKur(); return yukseltiVar; } }

        void YukseltiKur()
        {
            yukselti = new bool[Oda.boyut.x, Oda.boyut.y]; yukseltiVar = false;
            var sk = Oda.Sekil; if (sk?.yapilar == null) return;
            const float P = 0.01f;
            foreach (var y in sk.yapilar)
            {
                if (y == null || y.tur != "platform" || !PrefabRef.Bos(y.model)) continue; // hazır modelli yapının döşemesi bilinmez
                var iz = y.yon % 2 == 0 ? y.iz : new Vector2Int(y.iz.y, y.iz.x);
                var m = new Vector3((y.hucre.x + iz.x * 0.5f) * H, 0f, (y.hucre.y + iz.y * 0.5f) * H);
                var ters = Quaternion.Inverse(Quaternion.Euler(0f, 180f + y.yon * 90f, 0f));
                float w = y.iz.x * H, d = y.iz.y * H;
                for (int i = y.hucre.x; i < y.hucre.x + iz.x; i++)
                    for (int j = y.hucre.y; j < y.hucre.y + iz.y; j++)
                    {
                        if (i < 0 || j < 0 || i >= Oda.boyut.x || j >= Oda.boyut.y) continue;
                        var l = ters * (new Vector3((i + 0.5f) * H, 0f, (j + 0.5f) * H) - m);
                        // döşeme yerelde x: ±w/2, z: -d/2 … d/2 - 0,12 (önde basamak)
                        if (Mathf.Abs(l.x) + H * 0.5f <= w * 0.5f + P && l.z - H * 0.5f >= -d * 0.5f - P && l.z + H * 0.5f <= d * 0.5f - 0.12f + P)
                        { yukselti[i, j] = true; yukseltiVar = true; }
                    }
            }
        }

        /// Zemin eşyasının taban yüksekliği: izi tamamen platformdaysa döşeme, değilse yer (0).
        public float ZeminY(EvEsyasi e, int x, int y, int yon)
        {
            if (!YukseltiVar) return 0f;
            var iz = Iz(e, yon, EvYuzey.Zemin);
            for (int i = x; i < x + iz.x; i++) for (int j = y; j < y + iz.y; j++) if (!Yukseltide(i, j)) return 0f;
            return PlatformY;
        }

        Transform gecici;
        /// Adayın kutusu (oda yerelinde). daralt: çakışma denetimi için 3 cm pay (ince eşyada güvenli).
        public Bounds AdayKutu(EvEsyasi e, int x, int y, int yon, EvYuzey yz, float h, bool daralt = true)
        {
            var b = Sinir(e.kimlik);
            if (gecici == null) { gecici = new GameObject("Aday").transform; gecici.SetParent(transform, false); }
            Yerlestir(gecici, e, x, y, yon, yz, yz == EvYuzey.Ust ? h : 0f);
            var rot = gecici.localRotation;
            var sonuc = new Bounds(gecici.localPosition + rot * b.center, DonmusBoy(rot, b.size));
            return daralt ? Daralt(sonuc, 0.03f) : sonuc;
        }

        // ================= akşam/gece parıltısı =================
        static Sprite parilti; Quaternion parlamaYonu = Quaternion.identity;
        /// Işıklı eşyaların (lamba, TV, gece lambası) üstünde sıcak keçe parıltısı: gerçek ışık değil, kameraya dönük yarı saydam leke.
        public void Isiklar(bool ac, Quaternion kamera)
        {
            foreach (var g in isiklar) if (g != null) Destroy(g);
            isiklar.Clear(); parlamaYonu = kamera;
            if (!ac || !AcikOda) return;
            if (parilti == null)
            {
                const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "EvParilti" };
                for (int i = 0; i < N; i++) for (int j = 0; j < N; j++)
                {
                    float r = new Vector2(i - N * 0.5f + 0.5f, j - N * 0.5f + 0.5f).magnitude / (N * 0.5f);
                    t.SetPixel(i, j, new Color(1f, 1f, 1f, Mathf.Pow(Mathf.Clamp01(1f - r), 2f)));
                }
                t.Apply(false, true);
                parilti = Sprite.Create(t, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f), N);
            }
            foreach (var kv in nesneler)
            {
                var e = Esya(kv.Key); if (e == null || !e.isik || kv.Value == null || !kv.Value.activeSelf) continue;
                var g = new GameObject("Parilti"); g.transform.SetParent(kv.Value.transform, false);
                g.transform.localPosition = new Vector3(0f, e.isikYukseklik, 0f); g.transform.rotation = kamera; g.transform.localScale = Vector3.one * 1.6f;
                var sr = g.AddComponent<SpriteRenderer>(); sr.sprite = parilti; sr.color = new Color(1f, 0.78f, 0.45f, 0.55f);
                isiklar.Add(g);
            }
        }

        /// Eşya döndürülünce/taşınınca parıltısı yeniden kameraya döner (alt nesne olduğundan lambayla dönüyordu).
        void ParlamaCevir(Transform t)
        {
            if (isiklar.Count == 0 || t.childCount == 0) return;
            var p = t.Find("Parilti"); if (p != null) p.rotation = parlamaYonu;
        }
    }
}
