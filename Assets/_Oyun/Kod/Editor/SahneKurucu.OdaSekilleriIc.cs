using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;
using KM = Yaramaz.Kutu3B.Malzeme;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Oda şekilleri revizyonu (kullanıcı kararı 2026-12-20, Entegrasyon_Is_Plani "Kullanıcı kararları" 3 ve 4):
    /// (1) İÇE açılan şekiller: L (köşe basamak gibi içeri girer) ve köşesi kesik (45° pah) odanın kendisini değiştirir; Koridor C
    ///     sekizgen (üç köşe pahı). Kesilen köşedeki duvar süsü (pencere, yıldız, interkom) yeni duvara taşınır ya da pah penceresiyle
    ///     değişir. Bölümde kesilen alana düşen eşyalar bağlama sırasında (BolumSekilleriniBagla) en yakın boş yere kaydırılır: üstündekiler
    ///     ve üstünde başlayan çocuk birlikte; duvara asılı olanlar duvar boyunca kayar ya da L basamağının yeni duvarına geçer. Taşınamazsa
    ///     (bölme, yer yok) o şekil o bölümde seçilmez.
    /// (2) Meta Ev'in yapılı şekilleri (Mutfak ada / kahvaltı barı, Koridor merdiven, Banyo spa platformu / cam duşakabin) bölüme
    ///     yerleşim olarak konur (kimlik "sekilYapi"): oda prefabı A ile aynıdır, yapının yeri bölümün eşyalarına göre ızgarada aranır
    ///     (duvara yaslı ya da serbest, çevresinde 0,6 m yürüme payı, kapı önü, kamera dibi ve eşya örtmesi yok). Yer yoksa şekil seçilmez.
    /// Bağlama idempotent: "sekilYapi" her seferinde silinip yeniden konur; kaydırılmış eşyalar ikinci çalıştırmada kesikte olmadığı için yerinde kalır.
    /// </summary>
    public static partial class SahneKurucu
    {
        /// İçe kesik: köşe noktası (iç yüzlerin kesişimi), köşe yönü (+1/-1), bacak uzunlukları; pah = 45° kesik, değilse L basamağı.
        struct Kesik { public Vector2 kose, sgn; public float kx, kz; public bool pah; }

        /// Yapı şekli tanımı: prefab, ölçek (FBX'e göre), duvara yaslanan yerel yön (sıfır = serbest), tercih edilen yer (oda içinde
        /// -1..1 normalize), izinli dönüşler, yükseklik (örtme denetimi).
        class YapiTanim { public string ad, prefabYol; public Vector3 olcek; public Vector3 duvarYonu; public Vector2 tercih; public float[] acilar; public bool kose; }

        static readonly Dictionary<string, YapiTanim> YapiTanimlari = new()
        {
            ["MutfakB"] = new YapiTanim { ad = "Yapi_MutfakAdasi", olcek = new Vector3(0.72f, 1f, 0.72f), duvarYonu = Vector3.zero, tercih = new Vector2(0.05f, -0.1f), acilar = new[] { 0f, 90f } },
            ["MutfakD"] = new YapiTanim { ad = "Yapi_KahvaltiBari", olcek = new Vector3(0.5f, 1f, 0.75f), duvarYonu = Vector3.back, tercih = new Vector2(0.9f, -0.3f), acilar = new[] { 0f, 90f, 180f, 270f } },
            ["KoridorB"] = new YapiTanim { ad = "Yapi_AhsapMerdiven", olcek = new Vector3(0.62f, 0.8f, 0.6f), duvarYonu = Vector3.left, tercih = new Vector2(0.9f, -0.6f), acilar = new[] { 0f, 90f, 180f, 270f } },
            ["BanyoB"] = new YapiTanim { ad = "Yapi_SpaKuvetPlatform", olcek = new Vector3(0.45f, 0.85f, 0.6f), duvarYonu = Vector3.back, tercih = new Vector2(0.4f, 1f), acilar = new[] { 0f, 90f, 180f, 270f } },
            ["BanyoC"] = new YapiTanim { ad = "Yapi_CamDusKabin", olcek = new Vector3(0.58f, 1f, 0.58f), duvarYonu = Vector3.left, tercih = new Vector2(-1f, 1f), acilar = new[] { 0f, 90f, 180f, 270f }, kose = true },
        };

        // ------------------------------------------------------------------ yapı prefabları

        /// Yapı FBX'lerinden çarpışmalı statik prefab (Prefablar/Mobilya/SekilYapi_*). Parça başına kutu çarpıştırıcı (çocuk etrafından
        /// dolaşır, NavMesh görür; ada tezgâhının mermeri eşya bırakılacak yüzey olur). Renkler FBX malzemesinden (ModelRengi), Update yok.
        static void YapiPrefablariKur(StringBuilder sb)
        {
            Klasor(PrefabKok + "/Mobilya");
            foreach (var kv in YapiTanimlari)
            {
                var t = kv.Value; t.prefabYol = $"{PrefabKok}/Mobilya/Sekil{t.ad}.prefab";
                var kok = new GameObject("Sekil" + t.ad);
                try
                {
                    var o = new OdaSekilKur { kok = kok.transform };
                    var m = SekilDekor(o, t.ad, new V2(0f, 0f), -180f, 1f, 0f); // -180: FBX yönü korunur
                    if (m == null) { sb.AppendLine($"{t.ad}: FBX yok"); continue; }
                    m.name = "Model"; m.SetParent(kok.transform, true); Object.DestroyImmediate(kok.transform.Find("SekilDekor").gameObject);
                    m.localScale = t.olcek;
                    foreach (var tr in m.GetComponentsInChildren<Transform>(true))
                    {
                        tr.gameObject.layer = 0;
                        if (!tr.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null) continue;
                        var b = mf.sharedMesh.bounds; if (b.size.y < 0.04f && b.size.x * b.size.z < 0.02f) continue;
                        if (tr.name.EndsWith("Kulp") || tr.name.Contains("Musluk") || tr.name == "Su") continue;
                        var bc = tr.gameObject.AddComponent<BoxCollider>(); bc.center = b.center; bc.size = b.size;
                    }
                    PrefabUtility.SaveAsPrefabAsset(kok, t.prefabYol);
                }
                finally { Object.DestroyImmediate(kok); }
            }
        }

        /// Prefabın yerel ayak izi (xz) ve yüksekliği.
        static Bounds YapiSiniri(GameObject pre)
        {
            bool ilk = true; Bounds b = default; var ters = pre.transform.worldToLocalMatrix;
            foreach (var mf in pre.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                var m = ters * mf.transform.localToWorldMatrix; var bb = mf.sharedMesh.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var k = m.MultiplyPoint3x4(bb.center + Vector3.Scale(bb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                    if (ilk) { b = new Bounds(k, Vector3.zero); ilk = false; } else b.Encapsulate(k);
                }
            }
            return b;
        }

        // ------------------------------------------------------------------ içe kesik mimarisi

        /// Görünen ya da görünmeyen duvarda [a,b] aralığını keser (S +x, L -x, A +z, O -z). Süs varsa hata döner (o şekil kurulmaz).
        static bool DuvarKes(OdaSekilKur o, char d, float a, float b, HashSet<Transform> haric = null)
        {
            bool boyZ = d == 'S' || d == 'L'; float sg = d == 'S' || d == 'A' ? 1f : -1f;
            float R = d == 'S' ? o.rx : d == 'A' ? o.rz : d == 'L' ? o.rxL : o.rzO;
            string duvarAdi = d == 'S' ? "DuvarSag" : d == 'A' ? "DuvarArka" : d == 'L' ? "DuvarSol" : "DuvarOn";
            var sil = new List<GameObject>(); var kes = new List<Kutu3B>();
            foreach (Transform c in o.kok)
            {
                string ad = c.name;
                if (haric != null && haric.Contains(c)) continue;
                if (ad == "Zemin" || ad == "Tavan" || ad == "Yer" || ad.StartsWith("Sekil") || ad.Contains("Hali") || ad.StartsWith("Manzara") || ad.StartsWith("Sahanlik") || ad == "Paspas" || ad == "Yolluk") continue;
                var bb = SkSinir(c);
                float n1 = sg > 0 ? (boyZ ? bb.max.x : bb.max.z) : -(boyZ ? bb.min.x : bb.min.z);
                float s0 = boyZ ? bb.min.z : bb.min.x, s1 = boyZ ? bb.max.z : bb.max.x;
                if (n1 < R - 0.30f) continue;
                if (s1 <= a + 0.005f || s0 >= b - 0.005f) continue;
                bool buDuvar = ad == duvarAdi;
                if (ad.StartsWith("Duvar") && !buDuvar) continue;
                if (SeritAdi(ad) && c.childCount == 0 && c.GetComponent<Kutu3B>() != null)
                {
                    var sz = bb.size; bool boyunca = boyZ ? sz.z >= sz.x : sz.x >= sz.z;
                    if (!boyunca && (boyZ ? sz.x : sz.z) > 0.3f) continue;
                    if (!boyunca) { if ((boyZ ? sz.z : sz.x) < 0.5f) sil.Add(c.gameObject); continue; }
                    if (Mathf.Max(sz.x, sz.z) > 0.5f) kes.Add(c.GetComponent<Kutu3B>()); else sil.Add(c.gameObject);
                    continue;
                }
                if (buDuvar) { kes.Add(c.GetComponent<Kutu3B>()); continue; }
                if (bb.max.y < 0.06f) continue;
                o.hata = $"'{ad}' süsü {d}[{a:F2},{b:F2}] aralığında"; return false;
            }
            foreach (var g in sil) Object.DestroyImmediate(g);
            foreach (var k in kes) KutuKes(k, boyZ, a, b);
            return true;
        }

        /// Duvarın [a,b] aralığındaki süsleri (pencere grubu, yıldız, interkom...) toplar; korniş ve perde silinir (dar duvara sığmaz).
        static List<Transform> DuvarSusleri(OdaSekilKur o, char d, float a, float b, bool perdeSil)
        {
            bool boyZ = d == 'S' || d == 'L'; float sg = d == 'S' || d == 'A' ? 1f : -1f;
            float R = d == 'S' ? o.rx : d == 'A' ? o.rz : d == 'L' ? o.rxL : o.rzO;
            var sonuc = new List<Transform>(); var sil = new List<GameObject>();
            foreach (Transform c in o.kok)
            {
                string ad = c.name;
                if (ad.StartsWith("Duvar") || ad == "Zemin" || ad == "Tavan" || SeritAdi(ad) || ad.StartsWith("Kapi") || ad.StartsWith("Sekil") || ad.Contains("Hali") || ad.StartsWith("Sahanlik") || ad.StartsWith("Lambri") || ad.StartsWith("DisKapi")) continue;
                var bb = SkSinir(c);
                float n1 = sg > 0 ? (boyZ ? bb.max.x : bb.max.z) : -(boyZ ? bb.min.x : bb.min.z);
                float s0 = boyZ ? bb.min.z : bb.min.x, s1 = boyZ ? bb.max.z : bb.max.x;
                if (n1 < R - 0.30f || bb.max.y < 0.06f) continue;
                if (s1 <= a + 0.005f || s0 >= b - 0.005f) continue;
                if (perdeSil && (ad.StartsWith("Kornis") || ad.StartsWith("Perde") && !ad.StartsWith("PencereD"))) { sil.Add(c.gameObject); continue; }
                sonuc.Add(c);
            }
            foreach (var g in sil) Object.DestroyImmediate(g);
            return sonuc;
        }

        /// Pencere grubunu L basamağının yeni duvarına taşır (sığmazsa duvar boyunca daraltır). boyZ: süs sağ duvardaysa true.
        static void SusTasi(List<Transform> grup, bool boyZ, float kayma, float h0, float h1)
        {
            if (grup.Count == 0) return;
            float g0 = float.MaxValue, g1 = float.MinValue;
            foreach (var t in grup) { var bb = SkSinir(t); g0 = Mathf.Min(g0, boyZ ? bb.min.z : bb.min.x); g1 = Mathf.Max(g1, boyZ ? bb.max.z : bb.max.x); }
            float gm = (g0 + g1) / 2f, f = Mathf.Min(1f, (h1 - h0 - 0.24f) / Mathf.Max(0.01f, g1 - g0)), hm = (h0 + h1) / 2f;
            foreach (var t in grup)
            {
                var p = t.localPosition;
                if (boyZ) { p.z = hm + (p.z - gm) * f; p.x -= kayma; } else { p.x = hm + (p.x - gm) * f; p.z -= kayma; }
                t.localPosition = p;
                if (f < 0.999f)
                {
                    if (t.TryGetComponent<Kutu3B>(out var k)) { var s = k.boyut; if (boyZ) s.z *= f; else s.x *= f; k.boyut = s; k.Kur(); }
                    else { var s = t.localScale; s.x *= f; t.localScale = s; }
                }
            }
        }

        /// İçe duvar parçası: p→q iç yüz çizgisi, kalınlık 'katı' noktası tarafına. Uçlar e0/e1 kadar uzar (komşu duvara girer).
        /// Kutu çarpışmalı (eşya ve çocuk geçmez, NavMesh görür); süpürgelik / kartonpiyer odanın kendi şeritleriyle aynı renkte.
        static void IcDuvar(OdaSekilKur o, Vector2 p, Vector2 q, Vector2 kati, float e0, float e1)
        {
            const float T = 0.2f;
            var dv = q - p; float L = dv.magnitude; var u = dv / L;
            var dis = new Vector2(-u.y, u.x); if (Vector2.Dot(dis, kati - (p + q) / 2f) < 0f) dis = -dis;
            bool arkaAdi = Mathf.Abs(u.x) >= Mathf.Abs(u.y) - 0.01f;
            var mid = (p + q) / 2f + u * (e1 - e0) / 2f + dis * (T / 2f);
            var rot = SkYon(dis);
            var w = Kutu(o.kok, arkaAdi ? "DuvarArka" : "DuvarSag", new Vector3(L + e0 + e1, o.h, T), 0.02f, KM.Duz, arkaAdi ? o.renkA : o.renkS, new Vector3(mid.x, o.h / 2f, mid.y), true);
            w.transform.localRotation = rot; w.carpisma = true; w.Kur();
            var ic = (p + q) / 2f;
            if (o.supVar)
            {
                var sp = ic - dis * 0.02f;
                Kutu(o.kok, "Supurgelik", new Vector3(L, 0.09f, 0.04f), 0.05f, KM.Duz, o.supRenk, new Vector3(sp.x, 0.045f, sp.y), true).transform.localRotation = rot;
            }
            if (o.kartonpiyer)
            {
                var kp = ic - dis * 0.03f;
                Kutu(o.kok, arkaAdi ? "BordurKartonpiyerArka" : "BordurKartonpiyerSag", new Vector3(L, 0.07f, 0.06f), 0.2f, KM.Duz, o.kartonpiyerRenk, new Vector3(kp.x, o.h - 0.045f, kp.y), false).transform.localRotation = rot;
            }
        }

        /// L şekli (Meta Ev "L tipi"): arka-sağ köşede kx × kz basamak içeri girer. Köşedeki pencere basamağın yeni (arka) yüzüne,
        /// sağ duvar süsleri yeni (sağ) yüzüne taşınır.
        static bool IceL(OdaSekilKur o, float kx, float kz)
        {
            float x0 = o.rx - kx, z0 = o.rz - kz;
            var arka = DuvarSusleri(o, 'A', x0, o.rx + 0.3f, true);
            var sag = DuvarSusleri(o, 'S', z0, o.rz + 0.3f, true);
            // pencere tamamen kesikte değilse de bütün grup taşınır (yarım pencere kalmasın)
            SusTasi(arka, false, kz, x0, o.rx);
            SusTasi(sag, true, kx, z0, o.rz);
            var tasinan = new HashSet<Transform>(arka); tasinan.UnionWith(sag);
            if (!DuvarKes(o, 'A', x0, o.rx + 0.3f, tasinan) || !DuvarKes(o, 'S', z0, o.rz + 0.3f, tasinan)) return false;
            var kose = new Vector2(o.rx + 0.5f, o.rz + 0.5f);
            IcDuvar(o, new Vector2(o.rx, z0), new Vector2(x0, z0), kose, 0.2f, 0.2f);
            IcDuvar(o, new Vector2(x0, z0), new Vector2(x0, o.rz), kose, 0.2f, 0.2f);
            o.tur = 'I';
            o.kesikler.Add(new Kesik { kose = new Vector2(o.rx, o.rz), sgn = Vector2.one, kx = kx, kz = kz });
            return true;
        }

        /// Köşe pahı (Meta Ev "Köşesi kesik"): köşe k bacakla 45° içeri alınır; kesilen duvarlardaki süs silinir, pah boydan pencere alır.
        /// sx/sz: köşenin yönü (+1 sağ/arka). pencere: pah yüzüne pencere + denizlik.
        static bool IcePah(OdaSekilKur o, int sx, int sz, float k, bool pencere, string manzara)
        {
            float Rx = sx > 0 ? o.rx : -o.rxL, Rz = sz > 0 ? o.rz : -o.rzO;
            char dx = sx > 0 ? 'S' : 'L', dz = sz > 0 ? 'A' : 'O';
            // duvar aralıkları (yerel eksen değeri, küçükten büyüğe)
            float za = sz > 0 ? Rz - k : Rz - 0.3f, zb = sz > 0 ? Rz + 0.3f : Rz + k;
            float xa = sx > 0 ? Rx - k : Rx - 0.3f, xb = sx > 0 ? Rx + 0.3f : Rx + k;
            foreach (var t in DuvarSusleri(o, dx, za, zb, true)) Object.DestroyImmediate(t.gameObject);
            foreach (var t in DuvarSusleri(o, dz, xa, xb, true)) Object.DestroyImmediate(t.gameObject);
            if (!DuvarKes(o, dx, za, zb) || !DuvarKes(o, dz, xa, xb)) return false;
            var p = new Vector2(Rx, Rz - sz * k); var q = new Vector2(Rx - sx * k, Rz); var kose = new Vector2(Rx + sx, Rz + sz);
            IcDuvar(o, p, q, kose, 0.2f, 0.2f);
            if (pencere)
            {
                var u = (q - p).normalized; o.ccw = Vector2.Dot(new Vector2(u.y, -u.x), kose - (p + q) / 2f) > 0f;
                float L = (q - p).magnitude, gen = Mathf.Min(1.5f, L - 0.6f);
                CepPencere(o, new V2(p.x, p.y), new V2(q.x, q.y), gen, Mathf.Min(1.6f, o.h - 1.05f), 0.85f + Mathf.Min(1.6f, o.h - 1.05f) / 2f, manzara, kayit: true);
                Denizlik(o, new V2(p.x, p.y), new V2(q.x, q.y), 0.82f);
            }
            o.tur = 'I';
            o.kesikler.Add(new Kesik { kose = new Vector2(Rx, Rz), sgn = new Vector2(sx, sz), kx = k, kz = k, pah = true });
            return true;
        }

        // ------------------------------------------------------------------ bölüm uyarlaması: eşya kutuları

        class EsyaKutu { public int i; public Rect r; public float y0, y1; public bool asili, duz, bolme, sifir, disarida; public char duvar; }

        static List<EsyaKutu> EsyaKutulari(BolumVerisi b, Dictionary<GameObject, Bounds> onbellek)
        {
            var l = new List<EsyaKutu>(); var s = b.odaSiniri;
            if (b.yerlesimler == null) return l;
            for (int i = 0; i < b.yerlesimler.Length; i++)
            {
                var y = b.yerlesimler[i]; if (y.prefab == null) continue;
                Bounds yerel;
                if (y.olcek != Vector3.zero) yerel = new Bounds(Vector3.zero, y.olcek);
                else if (!onbellek.TryGetValue(y.prefab, out yerel)) onbellek[y.prefab] = yerel = PrefabSiniri(y.prefab);
                float r = y.aci * Mathf.Deg2Rad, cs = Mathf.Cos(r), sn = Mathf.Sin(r);
                float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
                for (int k = 0; k < 4; k++)
                {
                    float x = (k & 1) == 0 ? yerel.min.x : yerel.max.x, z = (k & 2) == 0 ? yerel.min.z : yerel.max.z;
                    float wx = x * cs + z * sn, wz = -x * sn + z * cs;
                    minX = Mathf.Min(minX, wx); maxX = Mathf.Max(maxX, wx); minZ = Mathf.Min(minZ, wz); maxZ = Mathf.Max(maxZ, wz);
                }
                var e = new EsyaKutu { i = i, r = Rect.MinMaxRect(minX + y.konum.x, minZ + y.konum.z, maxX + y.konum.x, maxZ + y.konum.z), y0 = y.konum.y + yerel.min.y, y1 = y.konum.y + yerel.max.y };
                e.bolme = y.olcek != Vector3.zero;
                e.sifir = e.r.width < 0.01f && e.r.height < 0.01f;
                e.duz = !e.bolme && e.y1 - e.y0 < 0.06f && e.y0 < 0.05f;
                var c = e.r.center;
                e.disarida = c.x < s.x - 0.3f || c.x > s.y + 0.3f || c.y < s.z - 0.3f || c.y > s.w + 0.3f;
                // duvara asılı: yüksekte ya da adı duvar eşyası, ve bir duvara 0,35 m'den yakın
                bool adAsili = false; foreach (var a in AsiliAdlar) if (y.prefab.name.Contains(a)) adAsili = true;
                if (!e.bolme && (y.konum.y > 0.95f || adAsili))
                {
                    float dS = s.y - e.r.xMax, dL = e.r.xMin - s.x, dA = s.w - e.r.yMax, dO = e.r.yMin - s.z, en = Mathf.Min(Mathf.Min(dS, dL), Mathf.Min(dA, dO));
                    if (en <= 0.35f) { e.asili = true; e.duvar = en == dS ? 'S' : en == dA ? 'A' : en == dL ? 'L' : 'O'; }
                }
                l.Add(e);
            }
            return l;
        }

        static bool KesikteMi(Kesik k, Rect r, float pay)
        {
            float dx = k.sgn.x > 0 ? k.kose.x - (r.xMax + pay) : (r.xMin - pay) - k.kose.x;
            float dz = k.sgn.y > 0 ? k.kose.y - (r.yMax + pay) : (r.yMin - pay) - k.kose.y;
            dx = Mathf.Max(0f, dx); dz = Mathf.Max(0f, dz);
            return k.pah ? dx + dz < k.kx : dx < k.kx && dz < k.kz;
        }

        static bool KesiklerdeMi(List<Kesik> l, Rect r, float pay) { foreach (var k in l) if (KesikteMi(k, r, pay)) return true; return false; }

        static Rect Genislet(Rect r, float m) => Rect.MinMaxRect(r.xMin - m, r.yMin - m, r.xMax + m, r.yMax + m);
        static bool Kesisir(Rect a, Rect b, float m) => a.xMin < b.xMax + m && a.xMax > b.xMin - m && a.yMin < b.yMax + m && a.yMax > b.yMin - m;
        static float RectUzaklik(Rect a, Rect b)
        {
            float dx = Mathf.Max(0f, Mathf.Max(a.xMin - b.xMax, b.xMin - a.xMax)), dz = Mathf.Max(0f, Mathf.Max(a.yMin - b.yMax, b.yMin - a.yMax));
            return Mathf.Sqrt(dx * dx + dz * dz);
        }
        static float NoktaRect(Vector2 p, Rect r) => RectUzaklik(new Rect(p, Vector2.zero), r);

        /// Oda prefabının sabit engelleri (tezgâh, köşe dolgusu...) ve kapı önleri (kapının 0,6 m önü).
        static void OdaEngelleri(GameObject oda, List<Rect> engeller, List<Rect> kapilar, List<(Rect r, float y0, float y1, char d)> susler, OdaSekilKur bi)
        {
            if (oda == null) return;
            var kok = PrefabUtility.LoadPrefabContents(AssetDatabase.GetAssetPath(oda));
            try
            {
                foreach (Transform c in kok.transform)
                {
                    string ad = c.name;
                    if (ad == "Zemin" || ad == "Tavan" || ad.StartsWith("Duvar") || ad.Contains("Hali") || SeritAdi(ad) || ad.StartsWith("Sekil") || ad.StartsWith("Sahanlik") || ad == "Paspas" || ad == "Yolluk" || ad.StartsWith("Seritt") || ad.StartsWith("Puskul") || ad.StartsWith("Manzara")) continue;
                    var bb = SkSinir(c); var r = Rect.MinMaxRect(bb.min.x, bb.min.z, bb.max.x, bb.max.z);
                    if (ad == "Kapi" || ad == "DisKapiKanat")
                    {
                        // kapının oda tarafına 0,6 m
                        if (bb.size.x < bb.size.z) kapilar.Add(bb.center.x > 0 ? Rect.MinMaxRect(r.xMin - 0.6f, r.yMin, r.xMax, r.yMax) : Rect.MinMaxRect(r.xMin, r.yMin, r.xMax + 0.6f, r.yMax));
                        else kapilar.Add(bb.center.z > 0 ? Rect.MinMaxRect(r.xMin, r.yMin - 0.6f, r.xMax, r.yMax) : Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, r.yMax + 0.6f));
                        continue;
                    }
                    if (bb.max.y < 0.06f) continue;
                    if (bb.min.y < 0.5f && bb.size.x > 0.1f && bb.size.z > 0.1f) { engeller.Add(r); continue; }
                    // duvar süsü
                    if (ad.StartsWith("Kapi") || ad.StartsWith("DisKapi")) r = Rect.MinMaxRect(r.xMin, r.yMin, r.xMax, r.yMax); // kapı boşluğu: aşağıya kadar
                    float sy0 = ad.StartsWith("Kapi") || ad.StartsWith("DisKapi") ? 0f : bb.min.y;
                    char d = bb.max.x >= bi.rx - 0.05f ? 'S' : bb.max.z >= bi.rz - 0.05f ? 'A' : bb.min.x <= -bi.rxL + 0.05f ? 'L' : bb.min.z <= -bi.rzO + 0.05f ? 'O' : ' ';
                    if (d != ' ') susler.Add((r, sy0, bb.max.y, d));
                }
            }
            finally { PrefabUtility.UnloadPrefabContents(kok); }
        }

        // ------------------------------------------------------------------ içe kesik: yerleşim planı

        class IcPlan { public readonly List<(int i, Vector3 kayma)> esya = new(); public bool cocuk; public Vector3 cocukKayma; public int tasinan; public string ozet = ""; }

        /// İçe şekil bu bölüme uyuyor mu; uyuyorsa eşya kaydırma planı. Hata: gerekçe.
        static IcPlan IcPlanla(BolumVerisi b, OdaSekilKur bi, Dictionary<GameObject, Bounds> onbellek, out string hata)
        {
            hata = null; var plan = new IcPlan();
            var kutular = EsyaKutulari(b, onbellek);
            var s = b.odaSiniri; var oda = Rect.MinMaxRect(s.x, s.z, s.y, s.w);
            var engel = new List<Rect>(); var kapilar = new List<Rect>(); var susler = new List<(Rect r, float y0, float y1, char d)>();
            OdaEngelleri(AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabKok}/Oda/{bi.oda}_{bi.sekil}.prefab"), engel, kapilar, susler, bi);
            var tasinacak = new HashSet<int>(); var gruplar = new List<List<EsyaKutu>>(); var asililar = new List<EsyaKutu>();
            var ciz = new Vector2(b.cocukYeri.x, b.cocukYeri.z); bool cocukUstte = b.cocukYeri.y > 0.05f;
            // 1) kesiğe giren eşyalar
            foreach (var e in kutular)
            {
                if (e.disarida || e.sifir && !KesiklerdeMi(bi.kesikler, e.r, 0.02f)) continue;
                if (!KesiklerdeMi(bi.kesikler, e.r, 0.03f)) continue;
                if (e.bolme) { hata = $"bölme ({b.yerlesimler[e.i].prefab.name}) kesikte"; return null; }
                if (e.asili) { asililar.Add(e); continue; }
                if (e.y0 > 0.05f && !e.duz) continue; // üstte duran: altındaki taşınınca birlikte gider (aşağıda)
                tasinacak.Add(e.i);
                var g = new List<EsyaKutu> { e }; gruplar.Add(g);
            }
            // üstte duranlar: merkezi taşınacak bir eşyanın ayak izindeyse onunla gider; değilse kendisi kesikteyse tek başına
            foreach (var e in kutular)
            {
                if (e.disarida || e.asili || e.bolme || tasinacak.Contains(e.i) || e.y0 <= 0.05f) continue;
                List<EsyaKutu> sahip = null;
                foreach (var g in gruplar) if (Genislet(g[0].r, 0.08f).Contains(e.r.center) && e.y0 >= g[0].y0 + 0.05f) { sahip = g; break; }
                if (sahip != null) { sahip.Add(e); tasinacak.Add(e.i); }
                else if (KesiklerdeMi(bi.kesikler, e.r, 0.03f)) { tasinacak.Add(e.i); gruplar.Add(new List<EsyaKutu> { e }); }
            }
            // sabit kalanlar: engel
            var sabit = new List<Rect>(engel);
            foreach (var e in kutular) if (!e.disarida && !e.asili && !e.duz && !e.sifir && !tasinacak.Contains(e.i) && e.y0 <= 0.05f) sabit.Add(e.r);
            bool cocukGrupta = false;
            // 2) grupları kaydır (en büyük önce)
            gruplar.Sort((p, q) => (q[0].r.width * q[0].r.height).CompareTo(p[0].r.width * p[0].r.height));
            foreach (var g in gruplar)
            {
                bool cocukla = cocukUstte && Genislet(g[0].r, 0.05f).Contains(ciz) && !cocukGrupta;
                bool duz = g[0].duz || g[0].sifir;
                if (!Kaydir(g, bi, oda, sabit, kapilar, cocukla || cocukGrupta ? (Vector2?)null : ciz, duz, out var kayma))
                { hata = $"{b.yerlesimler[g[0].i].prefab.name} kesikten taşınacak yer yok"; return null; }
                foreach (var e in g) { plan.esya.Add((e.i, kayma)); if (!duz) sabit.Add(new Rect(e.r.position + new Vector2(kayma.x, kayma.z), e.r.size)); }
                if (cocukla) { cocukGrupta = true; plan.cocuk = true; plan.cocukKayma = kayma; }
                plan.tasinan++; plan.ozet += $" {b.yerlesimler[g[0].i].prefab.name}{(g.Count > 1 ? "+" + (g.Count - 1) : "")}→({kayma.x:F2},{kayma.z:F2})";
            }
            // 3) asılılar: duvar boyunca kesikten çıkar ya da L basamağının yeni yüzüne geç
            foreach (var e in asililar)
            {
                if (!AsiliKaydir(e, kutular, susler, bi, oda, out var kayma)) { hata = $"asılı {b.yerlesimler[e.i].prefab.name} kesikte, yer yok"; return null; }
                plan.esya.Add((e.i, kayma)); plan.tasinan++; plan.ozet += $" {b.yerlesimler[e.i].prefab.name}(asılı)→({kayma.x:F2},{kayma.z:F2})";
            }
            // 4) çocuk başlangıcı yerde ve kesikteyse
            if (!cocukGrupta && KesiklerdeMi(bi.kesikler, new Rect(ciz - Vector2.one * 0.3f, Vector2.one * 0.6f), 0f))
            {
                var g = new List<EsyaKutu> { new() { r = new Rect(ciz - Vector2.one * 0.3f, Vector2.one * 0.6f) } };
                if (!Kaydir(g, bi, oda, sabit, kapilar, null, false, out var kayma)) { hata = "çocuk başlangıcı kesikte, yer yok"; return null; }
                plan.cocuk = true; plan.cocukKayma = kayma; plan.ozet += $" çocuk→({kayma.x:F2},{kayma.z:F2})";
            }
            return plan;
        }

        /// Grubu kesikten uzaklaştıran en kısa kaydırma (köşeden içeri yönlerde 5 cm adım).
        static bool Kaydir(List<EsyaKutu> g, OdaSekilKur bi, Rect oda, List<Rect> sabit, List<Rect> kapilar, Vector2? cocuk, bool duz, out Vector3 kayma)
        {
            var yonler = new List<Vector2>(); var once = new List<Vector2>();
            var r0 = g[0].r;
            foreach (var k in bi.kesikler)
            {
                if (!KesikteMi(k, r0, 0.03f)) continue;
                var ic = -k.sgn;
                // duvara yaslı eşya duvarda kalır: L'de basamağın yeni yüzüne geçer ya da duvar boyunca kayar
                bool zDuvar = k.sgn.y > 0 ? r0.yMax >= k.kose.y - 0.15f : r0.yMin <= k.kose.y + 0.15f;
                bool xDuvar = k.sgn.x > 0 ? r0.xMax >= k.kose.x - 0.15f : r0.xMin <= k.kose.x + 0.15f;
                if (!duz && (zDuvar || xDuvar))
                {
                    if (!k.pah && zDuvar) once.Add(new Vector2(0f, ic.y * (k.kz + 0.05f)));
                    if (!k.pah && xDuvar) once.Add(new Vector2(ic.x * (k.kx + 0.05f), 0f));
                    if (zDuvar) yonler.Add(new Vector2(ic.x, 0f));
                    if (xDuvar) yonler.Add(new Vector2(0f, ic.y));
                    continue;
                }
                yonler.Add(new Vector2(ic.x, 0f)); yonler.Add(new Vector2(0f, ic.y)); yonler.Add(ic.normalized);
                yonler.Add(new Vector2(ic.x, ic.y * 0.5f).normalized); yonler.Add(new Vector2(ic.x * 0.5f, ic.y).normalized);
                yonler.Add(new Vector2(ic.x, -ic.y * 0.4f).normalized); yonler.Add(new Vector2(-ic.x * 0.4f, ic.y).normalized);
            }
            if (yonler.Count == 0 && once.Count == 0) { yonler.Add(Vector2.left); yonler.Add(Vector2.down); yonler.Add(new Vector2(-1, -1).normalized); }
            return KaydirGenel(g, yonler, oda, sabit, kapilar, cocuk, duz, r => KesiklerdeMi(bi.kesikler, r, 0.04f), out kayma, 2.0f, once);
        }

        /// Grubu verilen yönlerde en kısa kaydırmayla 'yasak' bölgeden, sabit eşyalardan, kapı önünden ve çocuktan uzak bir yere taşır.
        static bool KaydirGenel(List<EsyaKutu> g, List<Vector2> yonler, Rect oda, List<Rect> sabit, List<Rect> kapilar, Vector2? cocuk, bool duz, System.Func<Rect, bool> yasak, out Vector3 kayma, float enCok = 3.5f, List<Vector2> once = null)
        {
            kayma = Vector3.zero;
            var adaylar = new List<Vector2>();
            if (once != null) adaylar.AddRange(once);
            for (float d = 0.05f; d <= enCok + 0.001f; d += 0.05f) foreach (var y in yonler) adaylar.Add(y * d);
            foreach (var v in adaylar)
                {
                    bool tamam = true;
                    foreach (var e in g)
                    {
                        var r = new Rect(e.r.position + v, e.r.size);
                        if (r.xMin < oda.xMin + 0.02f || r.xMax > oda.xMax - 0.02f || r.yMin < oda.yMin + 0.02f || r.yMax > oda.yMax - 0.02f) { tamam = false; break; }
                        if (yasak(r)) { tamam = false; break; }
                        if (e != g[0] && e.y0 > 0.05f) continue; // üsttekiler yalnız sınır/yasak denetimi
                        if (!duz) { foreach (var sr in sabit) if (Kesisir(r, sr, 0.04f)) { tamam = false; break; } }
                        if (!tamam) break;
                        foreach (var kr in kapilar) if (Kesisir(r, kr, 0f)) { tamam = false; break; }
                        if (!tamam) break;
                        if (cocuk.HasValue && !duz && NoktaRect(cocuk.Value, r) < 0.32f) { tamam = false; break; }
                    }
                    if (tamam) { kayma = new Vector3(v.x, 0f, v.y); return true; }
                }
            return false;
        }

        /// Asılı eşya: önce kendi duvarında kesikten çıkacak en kısa kayma; L basamağında yeni yüze geçiş de aday. Öbür asılılar ve oda
        /// süsleriyle (pencere, ayna...) çakışmaz.
        static bool AsiliKaydir(EsyaKutu e, List<EsyaKutu> kutular, List<(Rect r, float y0, float y1, char d)> susler, OdaSekilKur bi, Rect oda, out Vector3 kayma)
        {
            kayma = Vector3.zero;
            bool boyZ = e.duvar == 'S' || e.duvar == 'L';
            var adaylar = new List<Vector2>();
            for (float d = 0.05f; d <= 3f; d += 0.05f) { adaylar.Add(boyZ ? new Vector2(0, -d) : new Vector2(-d, 0)); adaylar.Add(boyZ ? new Vector2(0, d) : new Vector2(d, 0)); }
            // L basamağının yeni yüzü: duvar normalinde kz/kx kadar içeri
            foreach (var k in bi.kesikler) if (!k.pah) adaylar.Insert(0, e.duvar == 'A' ? new Vector2(0, -k.kz) : e.duvar == 'S' ? new Vector2(-k.kx, 0) : Vector2.zero);
            foreach (var v in adaylar)
            {
                if (v == Vector2.zero) continue;
                var r = new Rect(e.r.position + v, e.r.size);
                if (r.xMin < oda.xMin - 0.4f || r.xMax > oda.xMax + 0.4f || r.yMin < oda.yMin - 0.4f || r.yMax > oda.yMax + 0.4f) continue;
                // duvar boyunca: kesik dışında ve oda içinde kalmalı
                float s0 = boyZ ? r.yMin : r.xMin, s1 = boyZ ? r.yMax : r.xMax, o0 = boyZ ? oda.yMin : oda.xMin, o1 = boyZ ? oda.yMax : oda.xMax;
                if (s0 < o0 + 0.05f || s1 > o1 - 0.05f) continue;
                bool yeniYuz = boyZ ? Mathf.Abs(v.x) > 0.01f : Mathf.Abs(v.y) > 0.01f;
                if (yeniYuz)
                {
                    // L basamağı: eşyanın tamamı basamak yüzünde (kesiğin genişliği içinde) ve kesiğe girmiyor
                    bool sigar = false;
                    foreach (var k in bi.kesikler)
                        if (!k.pah && (boyZ ? r.yMin >= k.kose.y - k.kz + 0.05f && r.yMax <= k.kose.y - 0.05f : r.xMin >= k.kose.x - k.kx + 0.05f && r.xMax <= k.kose.x - 0.05f)) sigar = true;
                    if (!sigar || KesiklerdeMi(bi.kesikler, r, 0.0f)) continue;
                }
                else if (KesiklerdeMi(bi.kesikler, r, 0.03f)) continue;
                bool cakisir = false;
                foreach (var o in kutular)
                    if (o != e && o.asili && o.duvar == e.duvar && Kesisir(r, o.r, 0.05f) && o.y1 > e.y0 - 0.05f && o.y0 < e.y1 + 0.05f) { cakisir = true; break; }
                if (!cakisir && !yeniYuz)
                    foreach (var su in susler)
                        if (su.d == e.duvar && Kesisir(r, su.r, 0.05f) && su.y1 > e.y0 - 0.05f && su.y0 < e.y1 + 0.05f) { cakisir = true; break; }
                if (cakisir) continue;
                kayma = new Vector3(v.x, 0f, v.y); return true;
            }
            return false;
        }

        static void IcPlanUygula(BolumVerisi b, IcPlan p)
        {
            foreach (var (i, k) in p.esya) b.yerlesimler[i].konum += k;
            if (p.cocuk) b.cocukYeri += p.cocukKayma;
            EditorUtility.SetDirty(b);
        }

        // ------------------------------------------------------------------ yapı şekli: yer arama

        class YapiYer { public Vector3 konum; public float aci; public Rect r; public IcPlan plan; }

        /// Yapının yeri: önce hiçbir eşyaya dokunmadan (0,6 m yürüme payı); bulunamazsa tercih edilen yere en yakın adaylarda küçük
        /// eşyalar (en uzun kenarı < 1 m, bölme ve asılı değil) yapının payından dışarı kaydırılır (üstündekiler ve çocuk başlangıcı birlikte).
        static YapiYer YapiYeriBul(BolumVerisi b, OdaSekilKur bi, YapiTanim t, Dictionary<GameObject, Bounds> onbellek, out string hata)
        {
            hata = null;
            var pre = AssetDatabase.LoadAssetAtPath<GameObject>(t.prefabYol);
            if (pre == null) { hata = "yapı prefabı yok"; return null; }
            var yb = YapiSiniri(pre); float boy = yb.max.y;
            var kutular = EsyaKutulari(b, onbellek);
            var s = b.odaSiniri; var oda = Rect.MinMaxRect(s.x, s.z, s.y, s.w);
            var engel = new List<Rect>(); var kapilar = new List<Rect>(); var susler = new List<(Rect r, float y0, float y1, char d)>();
            OdaEngelleri(AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabKok}/Oda/{bi.oda}.prefab"), engel, kapilar, susler, bi);
            var kam = new Vector2(b.kameraYeri.x, b.kameraYeri.z); var ciz = new Vector2(b.cocukYeri.x, b.cocukYeri.z);
            var tercih = new Vector2(Mathf.Lerp(oda.xMin, oda.xMax, (t.tercih.x + 1f) / 2f), Mathf.Lerp(oda.yMin, oda.yMax, (t.tercih.y + 1f) / 2f));
            static bool DarAralik(float u) => u > 0.2f && u < 0.6f; // 0,2'den dar: bitişik sayılır; 0,6'dan geniş: çocuk geçer
            var adaylar = new List<(float skor, Vector3 merkez, float aci, Rect r)>();
            string sonHata = "yer yok";
            foreach (var aci in t.acilar)
            {
                var rot = Quaternion.Euler(0f, aci, 0f);
                float minX = float.MaxValue, maxX = float.MinValue, minZ = float.MaxValue, maxZ = float.MinValue;
                for (int k = 0; k < 4; k++)
                {
                    var w = rot * new Vector3((k & 1) == 0 ? yb.min.x : yb.max.x, 0f, (k & 2) == 0 ? yb.min.z : yb.max.z);
                    minX = Mathf.Min(minX, w.x); maxX = Mathf.Max(maxX, w.x); minZ = Mathf.Min(minZ, w.z); maxZ = Mathf.Max(maxZ, w.z);
                }
                var duvar = rot * t.duvarYonu;
                if (duvar.z < -0.5f) continue; // kameraya bakan ön duvara yaslanmaz
                for (float x = oda.xMin - minX; x <= oda.xMax - maxX + 0.001f; x += 0.05f)
                    for (float z = oda.yMin - minZ; z <= oda.yMax - maxZ + 0.001f; z += 0.05f)
                    {
                        var r = Rect.MinMaxRect(x + minX, z + minZ, x + maxX, z + maxZ);
                        if (t.duvarYonu != Vector3.zero)
                        {
                            bool yasli = duvar.x > 0.5f ? r.xMax >= oda.xMax - 0.06f : duvar.x < -0.5f ? r.xMin <= oda.xMin + 0.06f : duvar.z > 0.5f && r.yMax >= oda.yMax - 0.06f;
                            if (!yasli) continue;
                            if (t.kose && !(Mathf.Abs(duvar.x) > 0.5f ? r.yMax >= oda.yMax - 0.06f || r.yMin <= oda.yMin + 0.06f : r.xMax >= oda.xMax - 0.06f || r.xMin <= oda.xMin + 0.06f)) continue;
                        }
                        float[] dd = { r.xMin - oda.xMin, oda.xMax - r.xMax, r.yMin - oda.yMin, oda.yMax - r.yMax };
                        bool dar = false; foreach (var v in dd) if (DarAralik(v)) dar = true;
                        if (dar) continue;
                        if (NoktaRect(kam, r) < 1.2f) continue;
                        bool kotu = false;
                        foreach (var kr in kapilar) if (Kesisir(r, kr, 0f)) { kotu = true; break; }
                        if (kotu) { sonHata = "kapı önü"; continue; }
                        foreach (var er in engel) { float u = RectUzaklik(r, er); if (Kesisir(r, er, -0.005f) || DarAralik(u)) { kotu = true; break; } }
                        if (kotu) { sonHata = "oda mobilyasına yakın"; continue; }
                        foreach (var e in kutular)
                            if (!e.disarida && !e.sifir && e.asili && boy > e.y0 - 0.1f && Kesisir(r, e.r, 0.15f)) { kotu = true; break; }
                        if (kotu) { sonHata = "asılı eşyanın önü"; continue; }
                        adaylar.Add(((r.center - tercih).magnitude, new Vector3(x, 0f, z), aci, r));
                    }
            }
            adaylar.Sort((p, q) => p.skor.CompareTo(q.skor));
            // 1) dokunmadan; 2) küçük eşyaları kaydırarak (ilk 60 aday)
            for (int tur = 0; tur < 2; tur++)
            {
                int n = 0;
                foreach (var a in adaylar)
                {
                    if (tur == 1 && n >= 60) break;
                    var r = a.r; var bolge = Genislet(r, 0.6f);
                    var cakisan = new List<EsyaKutu>(); bool olmaz = false;
                    foreach (var e in kutular)
                    {
                        if (e.disarida || e.sifir || e.asili) continue;
                        if (e.y0 > 0.05f && !e.duz) continue;
                        bool carp = e.duz ? Kesisir(r, e.r, 0.02f) : DarAralik(RectUzaklik(r, e.r)) || Kesisir(r, e.r, -0.005f);
                        if (!carp) continue;
                        if (tur == 0 || e.bolme || Mathf.Max(e.r.width, e.r.height) > 0.8f || e.y1 > 0.9f) { olmaz = true; sonHata = tur == 0 ? "eşyalara yakın" : $"{b.yerlesimler[e.i].prefab.name} büyük, kaymaz"; break; }
                        cakisan.Add(e);
                    }
                    if (olmaz) continue;
                    if (tur == 1) n++; // yalnız kaydırılabilir adaylar sayılır
                    bool cocukCakisir = NoktaRect(ciz, r) < 0.6f && b.cocukYeri.y <= 0.05f;
                    if (tur == 0 && cocukCakisir) { sonHata = "çocuk başlangıcına yakın"; continue; }
                    // kaydırma planı
                    var plan = new IcPlan();
                    if (cakisan.Count > 0 || cocukCakisir)
                    {
                        var sabit = new List<Rect>(engel) { r };
                        var tas = new HashSet<int>(); foreach (var e in cakisan) tas.Add(e.i);
                        foreach (var e in kutular) if (!e.disarida && !e.asili && !e.duz && !e.sifir && !tas.Contains(e.i) && e.y0 <= 0.05f) sabit.Add(e.r);
                        var merkez = r.center; bool basari = true;
                        bool Yasak(Rect q) => Kesisir(q, bolge, 0f) || Orter(kam, b.kameraYeri.y, q.center, 0.3f, r, boy);
                        foreach (var e in cakisan)
                        {
                            var g = new List<EsyaKutu> { e };
                            foreach (var u in kutular) if (!u.disarida && !u.asili && u.y0 > 0.05f && !u.duz && Genislet(e.r, 0.08f).Contains(u.r.center)) g.Add(u);
                            var dis = (e.r.center - merkez); if (dis.sqrMagnitude < 1e-4f) dis = Vector2.left;
                            var yon = new List<Vector2> { dis.normalized, new Vector2(Mathf.Sign(dis.x), 0f), new Vector2(0f, Mathf.Sign(dis.y)), new Vector2(-Mathf.Sign(dis.x), 0f), new Vector2(0f, -Mathf.Sign(dis.y)) };
                            bool cocukla = b.cocukYeri.y > 0.05f && Genislet(e.r, 0.05f).Contains(ciz);
                            if (!KaydirGenel(g, yon, oda, sabit, kapilar, cocukla ? (Vector2?)null : ciz, e.duz, Yasak, out var kay, oda.width < 3.5f ? 1.6f : 1.0f)) { basari = false; sonHata = $"{b.yerlesimler[e.i].prefab.name} için yer yok"; break; }
                            foreach (var u in g) plan.esya.Add((u.i, kay));
                            if (!e.duz) sabit.Add(new Rect(e.r.position + new Vector2(kay.x, kay.z), e.r.size));
                            if (cocukla) { plan.cocuk = true; plan.cocukKayma = kay; }
                            plan.tasinan++; plan.ozet += $" {b.yerlesimler[e.i].prefab.name}{(g.Count > 1 ? "+" + (g.Count - 1) : "")}→({kay.x:F2},{kay.z:F2})";
                        }
                        if (basari && cocukCakisir && !plan.cocuk)
                        {
                            var g = new List<EsyaKutu> { new() { r = new Rect(ciz - Vector2.one * 0.3f, Vector2.one * 0.6f) } };
                            var dis = (ciz - merkez).normalized;
                            if (!KaydirGenel(g, new List<Vector2> { dis, new Vector2(Mathf.Sign(dis.x), 0), new Vector2(0, Mathf.Sign(dis.y)) }, oda, sabit, kapilar, null, false, Yasak, out var kay, 1.5f)) { basari = false; sonHata = "çocuk için yer yok"; }
                            else { plan.cocuk = true; plan.cocukKayma = kay; plan.ozet += $" çocuk→({kay.x:F2},{kay.z:F2})"; }
                        }
                        if (!basari) continue;
                    }
                    // örtme: kameradan eşyalara (kaydırılmış yerleriyle) ve çocuğa
                    bool orter = false;
                    foreach (var e in kutular)
                    {
                        if (e.disarida || e.sifir || e.asili) continue; // asılılar: aynı duvarda önünü kapatma denetimi yukarıda
                        var c = e.r.center; foreach (var (i, k) in plan.esya) if (i == e.i) c += new Vector2(k.x, k.z);
                        if (Orter(kam, b.kameraYeri.y, c, (e.y0 + e.y1) / 2f, r, boy)) { orter = true; break; }
                    }
                    var cc = ciz + (plan.cocuk ? new Vector2(plan.cocukKayma.x, plan.cocukKayma.z) : Vector2.zero);
                    if (orter || Orter(kam, b.kameraYeri.y, cc, 0.45f, r, boy)) { sonHata = "kameradan eşya örtüyor"; continue; }
                    return new YapiYer { konum = a.merkez, aci = a.aci, r = r, plan = plan.tasinan > 0 || plan.cocuk ? plan : null };
                }
            }
            hata = sonHata;
            return null;
        }

        /// kam (yükseklik ky) → hedef (yükseklik hy) ışını dikdörtgenin içinden yapı boyunun altında geçiyor mu.
        static bool Orter(Vector2 kam, float ky, Vector2 hedef, float hy, Rect r, float boy)
        {
            if (r.Contains(hedef)) return false;
            var d = hedef - kam; float t0 = 0f, t1 = 1f;
            for (int e = 0; e < 2; e++)
            {
                float p = e == 0 ? kam.x : kam.y, dd = e == 0 ? d.x : d.y, lo = e == 0 ? r.xMin : r.yMin, hi = e == 0 ? r.xMax : r.yMax;
                if (Mathf.Abs(dd) < 1e-6f) { if (p < lo || p > hi) return false; continue; }
                float u0 = (lo - p) / dd, u1 = (hi - p) / dd; if (u0 > u1) { var x = u0; u0 = u1; u1 = x; }
                t0 = Mathf.Max(t0, u0); t1 = Mathf.Min(t1, u1); if (t0 > t1) return false;
            }
            float hCik = Mathf.Lerp(ky, hy, t1); // ışının yapıdan çıktığı yerdeki yüksekliği (en alçak)
            return hCik < boy - 0.02f;
        }

        static void YapiUygula(BolumVerisi b, YapiTanim t, YapiYer y)
        {
            var pre = AssetDatabase.LoadAssetAtPath<GameObject>(t.prefabYol);
            var l = new List<Yerlesim>(b.yerlesimler ?? new Yerlesim[0]);
            l.Add(new Yerlesim { prefab = pre, kimlik = "sekilYapi", konum = y.konum, aci = y.aci });
            b.yerlesimler = l.ToArray(); EditorUtility.SetDirty(b);
        }

        static void YapiSil(BolumVerisi b)
        {
            if (b.yerlesimler == null) return;
            var l = new List<Yerlesim>(b.yerlesimler); int n = l.RemoveAll(y => y != null && y.kimlik == "sekilYapi");
            if (n > 0) { b.yerlesimler = l.ToArray(); EditorUtility.SetDirty(b); }
        }
    }
}
