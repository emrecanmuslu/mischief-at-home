using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Kuşbakışı bölüm denetimi (Revize 5, 2026-12-20): Play'de her bölümü sırayla kurar, odayı tepeden ortografik çeker
    /// (kb_###.png) ve oyun kamerasından dikey telefon karesi alır (kam_###.png); etkileşimli eşyaları adım sırasıyla, çocuğun
    /// başlangıcını, kişileri/hayvanları, kamera görüş alanını, NavMesh'i ve çocuğun rotasını kb_###.json'a yazar.
    /// Aynı anda otomatik denetim yapar (görünürlük, erişim, çakışma, havada/yer altı, çocuk başlangıcı, kapı önü,
    /// ulaşılamayan zemin, çift kimlik, ipucu-geçiş tutarlılığı): Loglar/KusBakisi.txt.
    /// Sayfalar ve rapor paketi Python ile üretilir: Araclar/KusBakisi/sayfa.py, rapor.py.
    /// Kullanım: menü Yaramaz/Denetim/Kuşbakışı sayfaları (1–120) ya da MCP: KusBakisi.Baslat(3, 17, 42).
    /// </summary>
    public static class KusBakisi
    {
        public const string Klasor = "C:/Users/User/Desktop/development/MischiefAtHome_Derleme/Kontrol/kusbakisi/";
        const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        const int Boy = 768;                 // tepe görüntüsü (kare)
        const int KamW = 360, KamH = 780;    // oyun kamerası karesi (dikey telefon 9:19,5)
        const float Oran = 9f / 19.5f;       // en dar yaygın telefon: yatay görüş en dar
        const float EkranBoy = 1920f;        // dokunma boyu ölçüsü (1080×1920 ekran, piksel)
        const string Anahtar = "KusBakisi_Liste";
        static readonly HashSet<string> Genel = new() { "yer", "yuksek", "alcak", "cocuk" };

        [MenuItem("Yaramaz/Denetim/Kuşbakışı sayfaları")]
        static void Menu()
        {
            var l = new List<int>(); for (int i = 1; i <= 120; i++) l.Add(i);
            if (EditorApplication.isPlaying) { Baslat(l.ToArray()); return; }
            SessionState.SetString(Anahtar, string.Join(",", l));
            EditorApplication.EnterPlaymode();
        }

        [InitializeOnLoadMethod]
        static void Kaydol()
        {
            EditorApplication.playModeStateChanged -= Durum; EditorApplication.playModeStateChanged += Durum;
        }
        static void Durum(PlayModeStateChange s)
        {
            if (s != PlayModeStateChange.EnteredPlayMode) return;
            var l = SessionState.GetString(Anahtar, ""); if (l == "") return;
            SessionState.EraseString(Anahtar);
            var nos = new List<int>(); foreach (var p in l.Split(',')) nos.Add(int.Parse(p));
            Baslat(nos.ToArray());
        }

        // ---------------- tarama döngüsü ----------------
        static int[] liste; static int sira; static double zaman, menuZamani; static bool acildi, hazir;
        static StringBuilder log; static int topHata, topUyari;
        public static bool Suruyor { get; private set; }
        public static string Ozet => log == null ? "" : $"{sira}/{(liste != null ? liste.Length : 0)} hata={topHata} uyarı={topUyari}";

        public static string Baslat(params int[] nos)
        {
            if (!Application.isPlaying) return "Play değil";
            Application.runInBackground = true;
            System.IO.Directory.CreateDirectory(Klasor);
            liste = nos; sira = 0; acildi = false; hazir = BolumYoneticisi.Etkin != null && BolumYoneticisi.Etkin.Veri != null; // bölüm açıksa menü beklenmez menuZamani = 0; Suruyor = true; topHata = topUyari = 0;
            log = new StringBuilder();
            EditorApplication.update -= Adim; EditorApplication.update += Adim;
            return "başladı " + nos.Length;
        }

        static OyunAkisi OA => Object.FindFirstObjectByType<OyunAkisi>();

        static void Adim()
        {
            if (!EditorApplication.isPlaying || liste == null) { EditorApplication.update -= Adim; Suruyor = false; return; }
            EditorApplication.QueuePlayerLoopUpdate();
            double t = EditorApplication.timeSinceStartup;
            if (!hazir)
            {
                var oa0 = OA;
                if (oa0 == null || Object.FindFirstObjectByType<StudyoAcilisi>() != null || !oa0.anaEkran.gameObject.activeSelf) { menuZamani = 0; return; }
                if (menuZamani == 0) menuZamani = t;
                if (t - menuZamani < 1.6) return;
                hazir = true; zaman = t;
            }
            if (sira >= liste.Length) { Bitir(); return; }
            int no = liste[sira];
            if (!acildi)
            {
                if (t - zaman < 0.4) return;
                try { SeviyeTest.Ac(no); } catch (System.Exception e) { Debug.LogException(e); }
                acildi = true; zaman = t; return;
            }
            var y = BolumYoneticisi.Etkin; var v = BolumListesi.Ornek.bolumler[no - 1];
            if (t - zaman < 3.2 || y == null || y.Veri != v) { if (t - zaman > 20) { log.AppendLine($"#{no} AÇILMADI"); topHata++; sira++; acildi = false; zaman = t; } return; }
            try { Topla(no, v, y); }
            catch (System.Exception e) { log.AppendLine($"#{no} {v.name}: İSTİSNA {e.Message}"); topHata++; Debug.LogException(e); }
            sira++; acildi = false; zaman = t;
        }

        static void Bitir()
        {
            EditorApplication.update -= Adim; Suruyor = false;
            System.IO.Directory.CreateDirectory("Loglar");
            // kısmi taramada eski satırlar korunur (bölüm numarasına göre birleştirilir); başlıktaki sayılar birleşik dosyanınkidir
            var satirlar = new SortedDictionary<int, string>();
            if (liste.Length < 120 && System.IO.File.Exists("Loglar/KusBakisi.txt")) Oku(System.IO.File.ReadAllText("Loglar/KusBakisi.txt"), satirlar);
            Oku(log.ToString(), satirlar);
            int h = 0, u = 0;
            foreach (var s in satirlar.Values) foreach (var sat in s.Split('\n')) { var t = sat.TrimStart(); if (t.StartsWith("HATA")) h++; else if (t.StartsWith("uyarı")) u++; }
            var bas = $"Kuşbakışı denetimi — {System.DateTime.Now:yyyy-MM-dd HH:mm} — {satirlar.Count} bölüm, {h} hata, {u} uyarı (son taranan: {liste.Length})\n" +
                      "Ölçüler: görünürlük = kamera konumundan 9 ışın (görsel ağlara göre); dokunma boyu 1080×1920 ekranda zoom 1'de piksel; " +
                      "yatay görüş 9:19,5 telefona göre; çakışma > 6 cm iç içe; havada > 12 cm boşluk.\n";
            var sb = new StringBuilder(bas);
            foreach (var s in satirlar.Values) sb.Append(s);
            System.IO.File.WriteAllText("Loglar/KusBakisi.txt", sb.ToString(), new UTF8Encoding(false));
            Debug.Log("Kuşbakışı bitti: " + Ozet);
        }

        static void Oku(string metin, SortedDictionary<int, string> d)
        {
            int no = -1; var cur = new StringBuilder();
            foreach (var sat in metin.Split('\n'))
            {
                if (sat.StartsWith("#"))
                {
                    if (no >= 0) d[no] = cur.ToString();
                    cur.Clear(); int bos = sat.IndexOf(' ');
                    no = int.TryParse(sat.Substring(1, (bos > 0 ? bos : sat.Length) - 1), out var n) ? n : -1;
                }
                if (no >= 0 && sat.Length > 0) cur.Append(sat.TrimEnd('\r')).Append('\n');
            }
            if (no >= 0) d[no] = cur.ToString();
        }

        // ---------------- bir bölümün toplanması ----------------
        class Esya
        {
            public Etkilesimli e; public string kimlik, tur; public Bounds b;
            public List<string> etiket = new(); public string rol = "diger";
            public float gorunur = -1f, ekranPx; public bool ilkKare, cevrilir, icinde; public string ortu = "";
        }

        static void Topla(int no, BolumVerisi v, BolumYoneticisi y)
        {
            var H = new List<string>(); var U = new List<string>();
            var kok = y.bolumKok; var oa = OA; var kamera = oa.dunyaKamera; var ek = y.evKamerasi;
            Physics.SyncTransforms();

            // --- eşyalar ---
            var esyalar = new List<Esya>(); var kimlikSay = new Dictionary<string, int>();
            foreach (var e in kok.GetComponentsInChildren<Etkilesimli>())
            {
                if (string.IsNullOrEmpty(e.kimlik)) continue;
                if (!Genel.Contains(e.kimlik)) kimlikSay[e.kimlik] = kimlikSay.TryGetValue(e.kimlik, out var n) ? n + 1 : 1;
                var bx = Sinir(e.transform);
                if (bx.size.sqrMagnitude < 0.0004f && e is Yuva yv) bx = new Bounds(e.transform.position, new Vector3(Mathf.Max(0.2f, yv.serbest ? yv.alan.x : yv.yaricap), 0.05f, Mathf.Max(0.2f, yv.serbest ? yv.alan.y : yv.yaricap)));
                esyalar.Add(new Esya { e = e, kimlik = e.kimlik, tur = e.GetType().Name, b = bx });
            }
            var anilan = new HashSet<string>();
            foreach (var d in v.durumlar)
            {
                anilan.Add(d.hedef ?? ""); anilan.Add(d.hayvanHedef ?? ""); anilan.Add(d.bedelEsya ?? "");
                foreach (var g in d.gecisler ?? new Gecis[0]) { foreach (var e1 in (g.esya ?? "").Split('|')) anilan.Add(e1); anilan.Add(g.yer ?? ""); }
                foreach (var a in Adimlar(d)) { foreach (var e1 in (a.esya ?? "").Split('|')) anilan.Add(e1); anilan.Add(a.yer ?? ""); }
            }
            // aynı kimlik: hepsi yüzey yuvasıysa (odanın tezgâhı + bölümün tezgâhı) aynı anlamdadır, ipucu hepsini parlatır (Revize 6) → uyarı
            bool HepsiYuva(string k) { foreach (var e in kok.GetComponentsInChildren<Etkilesimli>()) if (e.kimlik == k && !(e is Yuva)) return false; return true; }
            foreach (var kv in kimlikSay) if (kv.Value > 1) (anilan.Contains(kv.Key) && !HepsiYuva(kv.Key) ? H : U).Add($"aynı kimlik {kv.Value} kez: {kv.Key}{(anilan.Contains(kv.Key) ? (HepsiYuva(kv.Key) ? " (yüzey yuvaları, ipucu hepsini gösterir)" : " (bölümde kullanılıyor)") : " (bölümde kullanılmıyor)")}");
            Esya Bul(string k) { foreach (var x in esyalar) if (x.kimlik == k) return x; return null; }

            // --- ana yol: durum sırası ve adım numaraları ---
            var sira = AnaYol(v);
            void Etiketle(string k, string et, string rol)
            {
                if (string.IsNullOrEmpty(k) || Genel.Contains(k)) return;
                var x = Bul(k); if (x == null) return;
                if (!x.etiket.Contains(et)) x.etiket.Add(et);
                int Oncelik(string r) => r switch { "gizli" => 5, "bedel" => 4, "hedef" => 3, "adim" => 2, "yer" => 1, _ => 0 };
                if (Oncelik(rol) > Oncelik(x.rol)) x.rol = rol;
            }
            for (int i = 0; i < sira.Count; i++)
            {
                var d = sira[i]; int k = i + 1;
                Etiketle(d.hedef, k.ToString(), "hedef");
                var ad = Adimlar(d);
                for (int q = 0; q < ad.Length; q++)
                {
                    string et = k + ((char)('a' + q)).ToString();
                    foreach (var alt in (ad[q].esya ?? "").Split('|')) Etiketle(alt, et, "adim");
                    Etiketle(ad[q].yer, "→" + et, "yer");
                }
                if (!string.IsNullOrEmpty(d.hayvanHedef)) Etiketle(d.hayvanHedef, "h" + k, "yer");
            }
            foreach (var d in v.durumlar)
            {
                if (d.bedel) Etiketle(d.bedelEsya, "B", "bedel");
                foreach (var g in d.gecisler ?? new Gecis[0])
                {
                    if (g.gizli) foreach (var alt in (g.esya ?? "").Split('|')) Etiketle(alt, "G", "gizli");
                    if (g.bedel) Etiketle(!string.IsNullOrEmpty(g.bedelEsya) ? g.bedelEsya : (g.esya ?? "").Split('|')[0], "B", "bedel");
                }
            }

            // --- kamera ---
            var kamPos = kamera.transform.position;
            float vfov = ek != null ? ek.bolumFov : kamera.fieldOfView;
            float hfov = 2f * Mathf.Atan(Mathf.Tan(vfov * 0.5f * Mathf.Deg2Rad) * Oran) * Mathf.Rad2Deg;
            float mYaw = ek != null ? ek.merkezYaw : kamera.transform.eulerAngles.y, mPitch = ek != null ? ek.merkezPitch : kamera.transform.eulerAngles.x;
            float yawAr = ek != null ? ek.yawAralik : 55f; Vector2 pAr = ek != null ? ek.pitchAralik : new Vector2(8, 62);
            var mRot = Quaternion.Euler(mPitch, mYaw, 0f);
            bool IlkKarede(Vector3 p)
            {
                var l = Quaternion.Inverse(mRot) * (p - kamPos); if (l.z <= 0.05f) return false;
                return Mathf.Abs(Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg) <= hfov * 0.5f && Mathf.Abs(Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg) <= vfov * 0.5f;
            }
            // ikinci kamera (KAM 2): merkez bakışı odağına; aynı çevirme sınırları
            bool k2 = v.kamera2Yeri != Vector3.zero; var kam2 = v.kamera2Yeri;
            float m2Yaw = 0f; if (k2) { var d2 = v.kamera2Odak - kam2; m2Yaw = Mathf.Atan2(d2.x, d2.z) * Mathf.Rad2Deg; }
            bool Cevrilir(Vector3 p, Vector3 kp_, float my)
            {
                var d = p - kp_; float yatay = new Vector2(d.x, d.z).magnitude;
                float yw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, pt = Mathf.Atan2(-d.y, Mathf.Max(0.05f, yatay)) * Mathf.Rad2Deg;
                return Mathf.Abs(Mathf.DeltaAngle(my, yw)) <= yawAr + hfov * 0.5f - 2f && pt >= pAr.x - vfov * 0.5f + 2f && pt <= pAr.y + vfov * 0.5f - 2f;
            }
            var cocukT = y.cocuk.transform;
            // görünürlük görsel ağlara göre (çarpıştırıcılar kaba kutular: küvetin içindeki tıpa, sepetteki eşya "örtülü" sanılıyordu):
            // her opak MeshRenderer'a boş bir katmanda geçici MeshCollider takılır, ışınlar yalnız o katmana atılır
            int katman = 31; for (int i = 31; i > 8; i--) if (string.IsNullOrEmpty(LayerMask.LayerToName(i))) { katman = i; break; }
            var gecici = new List<GameObject>(); var gSahip = new Dictionary<Collider, Transform>();
            foreach (var mr in kok.GetComponentsInChildren<MeshRenderer>())
            {
                if (!mr.enabled || !mr.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null) continue;
                var mt = mr.sharedMaterial; if (mt != null && mt.renderQueue >= 3000) continue; // cam, su, perde tülü: arkası görünür
                var g0 = new GameObject("tmpGorus") { hideFlags = HideFlags.DontSave, layer = katman };
                g0.transform.SetParent(mr.transform, false);
                Collider gc;
                if (mr.isPartOfStaticBatch) // statik birleşik ağ (oda duvarları): sharedMesh bütün odanın ağı; Kutu3B kutusu kullanılır
                {
                    if (!mr.TryGetComponent<Kutu3B>(out var kb3)) { Object.DestroyImmediate(g0); continue; }
                    var bc = g0.AddComponent<BoxCollider>(); bc.center = Vector3.zero; bc.size = kb3.boyut; gc = bc;
                }
                else { var mc = g0.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh; gc = mc; }
                gecici.Add(g0); gSahip[gc] = mr.transform;
            }
            Physics.SyncTransforms();
            var ortuSay = new Dictionary<string, int>(); int sakliSay = 0;
            float Gorunurluk(Transform kok_, Bounds b, Vector3 kp_)
            {
                int gor = 0, top = 0;
                var c = b.center; var e = b.extents * 0.6f;
                var noktalar = new List<Vector3> { c };
                for (int i = 0; i < 8; i++) noktalar.Add(c + Vector3.Scale(e, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                foreach (var p in noktalar)
                {
                    top++; var d = p - kp_; float l = d.magnitude; const float Pay = 0.6f; // kameranın kendi gövdesi ve dibindeki duvar kenarı (KAM 2 duvara bitişik) sayılmasın
                    if (l <= Pay + 0.05f || !Physics.Raycast(kp_ + d / l * Pay, d / l, out var hit, l - Pay - 0.02f, 1 << katman, QueryTriggerInteraction.Collide)) { gor++; continue; }
                    var ht = gSahip.TryGetValue(hit.collider, out var sh) ? sh : hit.transform;
                    // aynı yerleşimin parçası (klozet gövdesi ↔ kapağı, gardırop gövdesi ↔ kanadı) ve su yüzeyi örtmez
                    if (ht.IsChildOf(kok_) || ht.IsChildOf(cocukT) || (hit.point - p).magnitude < 0.06f || ht.name == "Su" || Ust(ht, kok) == Ust(kok_, kok)) gor++;
                    else {
                        var oe = ht.GetComponentInParent<Etkilesimli>();
                        if (oe != null && (oe is Acilir || oe is SurukleEsya || oe is Ortu || ht.GetComponentInParent<Acilir>() != null)) sakliSay++; var on = Ad(ht, kok); if (!on.EndsWith(ht.name)) on += "/" + ht.name; ortuSay[on] = ortuSay.TryGetValue(on, out var n0) ? n0 + 1 : 1; }
                }
                return gor / (float)top;
            }

            foreach (var x in esyalar)
            {
                bool ilgili = x.rol != "diger" || x.e is SurukleEsya;
                if (!ilgili || Genel.Contains(x.kimlik)) continue;
                var ac = x.e.GetComponentInParent<Acilir>();
                x.icinde = ac != null && ac.gameObject != x.e.gameObject && !ac.acik; // kapalı dolap/çekmece/kutu içinde (bilerek saklı)
                if (x.e is SurukleEsya se0 && !x.icinde) foreach (var a in kok.GetComponentsInChildren<Acilir>()) if (a.Iceriyor(se0)) x.icinde = true;
                ortuSay.Clear(); sakliSay = 0;
                x.ilkKare = IlkKarede(x.b.center);
                bool c1 = Cevrilir(x.b.center, kamPos, mYaw), c2 = k2 && Cevrilir(x.b.center, kam2, m2Yaw);
                x.cevrilir = c1 || c2;
                x.gorunur = Mathf.Max(c1 ? Gorunurluk(x.e.transform, x.b, kamPos) : 0f, c2 ? Gorunurluk(x.e.transform, x.b, kam2) : 0f);
                { int en0 = 0; foreach (var kv in ortuSay) if (kv.Value > en0) { en0 = kv.Value; x.ortu = kv.Key; } }
                float dist = Vector3.Distance(kamPos, x.b.center);
                float boyut = Mathf.Max(x.b.size.x, Mathf.Max(x.b.size.y, x.b.size.z));
                x.ekranPx = boyut / (2f * dist * Mathf.Tan(vfov * 0.5f * Mathf.Deg2Rad)) * EkranBoy;
                string ad = $"{x.kimlik}({string.Join(",", x.etiket)})";
                bool onemli = x.rol != "diger";
                if (!x.cevrilir) (onemli ? H : U).Add($"{ad} kamerayla görülemez (çevirme sınırı dışında)");
                else if (x.icinde) { if (x.rol == "hedef") U.Add($"{ad} kapalı dolap/çekmece içinde"); }
                else if (x.gorunur <= 0f && sakliSay > 0 && sakliSay * 2 >= Toplam(ortuSay)) { x.icinde = true; U.Add($"{ad} saklı: {x.ortu} açılınca/kaldırılınca görünür"); }
                else if (x.gorunur <= 0f) (onemli ? H : U).Add($"{ad} kameradan tamamen örtülü (önünde: {x.ortu}; yol: {Yol(x.e.transform, kok)})");
                else if (x.gorunur < 0.34f && onemli) U.Add($"{ad} kameradan çoğu örtülü (%{Mathf.RoundToInt(x.gorunur * 100)}; önünde: {x.ortu})");
                if (onemli && x.ekranPx < 45f && x.ekranPx > 1f && !x.icinde) U.Add($"{ad} ekranda küçük ({x.ekranPx:F0} px)");
            }
            foreach (var g0 in gecici) Object.DestroyImmediate(g0);
            Physics.SyncTransforms();
            var ilkD = v.DurumBul(v.ilkDurum); var ilkH = ilkD != null ? Bul(ilkD.hedef) : null;
            string Aci(Vector3 p) { var l = Quaternion.Inverse(mRot) * (p - kamPos); return $"{Mathf.Atan2(l.x, l.z) * Mathf.Rad2Deg:F0}°/{Mathf.Atan2(l.y, l.z) * Mathf.Rad2Deg:F0}°"; }
            // ilk adımın aracı (dış inceleme 2026-12-21): ilk karede değilse bilgi satırı (uyarı sayılmaz; kadraja sığmayan bölümler raporu)
            var ilkArac = BolumYoneticisi.IlkArac(ilkD, ilkH != null ? ilkH.e : null);
            string aracBilgi = null;
            if (ilkArac != null) { var ab = Sinir(ilkArac.transform); if (!IlkKarede(ab.center)) aracBilgi = $"ilk adım aracı {ilkArac.kimlik} ilk karede değil ({Aci(ab.center)}; yarı görüş {hfov * 0.5f:F0}°)"; }
            if (ilkH != null && !ilkH.ilkKare) U.Add($"ilk hedef {ilkH.kimlik} ilk karede değil (hedef {Aci(ilkH.b.center)}, çocuk {Aci(cocukT.position + Vector3.up * 0.6f)}; yarı görüş {hfov * 0.5f:F0}°/{vfov * 0.5f:F0}°)");

            // --- NavMesh: erişim ve rota ---
            var filtre = new NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = NavMesh.AllAreas };
            var cp = cocukT.position; var cN = cp;
            if (NavMesh.SamplePosition(cp, out var cnh, 0.6f, filtre)) cN = cnh.position; else (v.sabitBaslangic ? U : H).Add(v.sabitBaslangic ? "çocuk sabit başlangıçta yürünür zeminde değil (hikâye gereği yüksekte)" : "çocuk başlangıcı NavMesh üstünde değil");
            var yol = new NavMeshPath();
            var hedefYol = new Dictionary<string, float>();
            foreach (var d in v.durumlar)
            {
                if (string.IsNullOrEmpty(d.hedef) || Genel.Contains(d.hedef) || hedefYol.ContainsKey(d.hedef)) continue;
                var h = Bul(d.hedef); if (h == null) continue;
                if (YanOdada(v, h.b.center)) { hedefYol[d.hedef] = 0f; continue; } // KAM 2 yan odası: çocuk oraya yürümez (ayrı kutu)
                var a = h.e.Yaklasma(cp, d.yaklasma); a.y = 0f;
                if (!NavMesh.SamplePosition(a, out var ah, 1.2f, filtre)) { H.Add($"hedef {d.hedef}: yanında yürünür zemin yok"); hedefYol[d.hedef] = -1; continue; }
                bool hesap = NavMesh.CalculatePath(cN, ah.position, filtre, yol);
                if (!hesap || yol.status == NavMeshPathStatus.PathInvalid || yol.corners.Length == 0) { H.Add($"hedef {d.hedef}: çocuk ulaşamıyor (yol yok)"); hedefYol[d.hedef] = -1; continue; }
                if (yol.status == NavMeshPathStatus.PathPartial)
                {
                    var son = yol.corners[yol.corners.Length - 1]; var hb = h.b.ClosestPoint(son); float kalan = new Vector2(hb.x - son.x, hb.z - son.z).magnitude;
                    if (kalan > d.yaklasma + 0.25f) { H.Add($"hedef {d.hedef}: çocuk ulaşamıyor (yol {kalan:F1} m kala bitiyor)"); hedefYol[d.hedef] = -1; continue; }
                    U.Add($"hedef {d.hedef}: yol kısmi ama hedefe {kalan:F2} m yaklaşıyor");
                }
                hedefYol[d.hedef] = Uzun(yol.corners);
                if (new Vector2(ah.position.x - a.x, ah.position.z - a.z).magnitude > 0.7f) U.Add($"hedef {d.hedef}: yaklaşma noktası yürünür zeminden {(ah.position - a).magnitude:F1} m uzak");
            }
            // rota: başlangıç → sıradaki durum hedefleri
            var rota = new List<Vector3> { cN }; var simdi = cN; float rotaUzun = 0f, kusUzun = 0f;
            var onune = new List<string>(); var onuneJ = new List<float[]>();
            var kamIleri = new Vector3(Mathf.Sin(mYaw * Mathf.Deg2Rad), 0f, Mathf.Cos(mYaw * Mathf.Deg2Rad));
            foreach (var d in sira)
            {
                var h = Bul(d.hedef); if (h == null || Genel.Contains(d.hedef)) continue;
                var a = h.e.Yaklasma(simdi, d.yaklasma); a.y = 0f;
                if (!NavMesh.SamplePosition(a, out var ah, 1.2f, filtre)) continue;
                if (!NavMesh.CalculatePath(simdi, ah.position, filtre, yol) || yol.status == NavMeshPathStatus.PathInvalid || yol.corners.Length == 0) continue;
                OnuneKoyDenetle(d, yol.corners, kamPos, kamIleri, onune, onuneJ, Bul);
                for (int i = 1; i < yol.corners.Length; i++) rota.Add(yol.corners[i]);
                rotaUzun += Uzun(yol.corners); kusUzun += Vector3.Distance(simdi, yol.corners[yol.corners.Length - 1]); simdi = yol.corners[yol.corners.Length - 1];
            }
            foreach (var o in onune) U.Add(o);
            // NavMesh üçgenleri + ulaşılamayan döşeme
            var tri = NavMesh.CalculateTriangulation();
            var s = v.odaSiniri; float kopuk = 0f; Vector3 kopukMerkez = Vector3.zero;
            var kopukYol = new NavMeshPath();
            for (int i = 0; i + 2 < tri.indices.Length; i += 3)
            {
                Vector3 a = tri.vertices[tri.indices[i]], b2 = tri.vertices[tri.indices[i + 1]], c2 = tri.vertices[tri.indices[i + 2]];
                var m = (a + b2 + c2) / 3f; if (m.y > 0.15f) continue;
                if (m.x < s.x || m.x > s.y || m.z < s.z || m.z > s.w) continue;
                float alan = Vector3.Cross(b2 - a, c2 - a).magnitude * 0.5f; if (alan < 0.01f) continue;
                if (!NavMesh.CalculatePath(cN, m, filtre, kopukYol) || kopukYol.status != NavMeshPathStatus.PathComplete) { kopuk += alan; kopukMerkez += m * alan; }
            }
            if (kopuk > 0.4f) U.Add($"çocuğun ulaşamadığı döşeme {kopuk:F1} m² (merkez {Fmt(kopukMerkez / kopuk)})");

            // --- çakışma (iç içe) ---
            var cakisma = Cakismalar(kok, y);
            foreach (var c in cakisma) (c.Item3 > 0.15f ? H : U).Add($"iç içe: {c.Item1} ↔ {c.Item2} ({c.Item3 * 100:F0} cm)");

            // --- havada / yer altında ---
            foreach (var x in esyalar)
            {
                if (!(x.e is SurukleEsya se) || x.icinde) continue;
                if (x.b.size == Vector3.zero) continue;
                if (x.b.min.y < -0.05f) H.Add($"{x.kimlik} yerin altında ({x.b.min.y:F2} m)");
                var alt = new Vector3(x.b.center.x, x.b.min.y + 0.02f, x.b.center.z);
                float bosluk = 9f;
                foreach (var h in Physics.RaycastAll(alt, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore))
                    if (!h.transform.IsChildOf(se.transform) && !h.transform.IsChildOf(cocukT)) bosluk = Mathf.Min(bosluk, h.distance - 0.02f);
                bool asili = (se.Bulundugu != null && se.Bulundugu.duvar) || se.transform.parent != kok || se.name.Contains("Asi") || se.name.Contains("Tablo") || se.name.Contains("Saat");
                if (bosluk > 0.12f && bosluk < 9f && !asili) U.Add($"{x.kimlik} havada ({bosluk * 100:F0} cm boşluk)");
            }

            // --- başlangıçta düşen/gömülen eşya: yerleşim yüksekliğinden belirgin aşağıda (yüzeyin içine konmuş, içinden düşmüş) ---
            foreach (var x in esyalar)
            {
                if (!(x.e is SurukleEsya se2) || se2.transform.parent != kok) continue;
                var pn = se2.name.Replace("(Clone)", ""); var sp = se2.transform.position;
                foreach (var yr in v.yerlesimler)
                {
                    if (yr.prefab == null || yr.prefab.name != pn) continue;
                    if (new Vector2(yr.konum.x - sp.x, yr.konum.z - sp.z).magnitude > 0.15f) continue;
                    float dus = yr.konum.y - sp.y;
                    if (dus > 0.08f && yr.konum.y > 0.1f) U.Add($"{x.kimlik} başlangıçta {dus * 100:F0} cm düştü (konum y {yr.konum.y:F2} → {sp.y:F2}; yüzeyin içine konmuş olabilir)");
                    break;
                }
            }

            // --- çocuk başlangıcı ---
            var anim = y.cocuk.GetComponentInChildren<Animator>();
            var cocukIleri = anim != null ? anim.transform.forward : cocukT.forward; cocukIleri.y = 0f; cocukIleri.Normalize();
            var ust = cp + Vector3.up * 0.95f;
            foreach (var c in Physics.OverlapCapsule(cp + Vector3.up * 0.35f, ust, 0.17f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (c.transform.IsChildOf(cocukT) || c.bounds.max.y < 0.1f) continue;
                H.Add($"çocuk başlangıçta {Ad(c.transform, kok)} içinde"); break;
            }
            if (Physics.Raycast(cp + Vector3.up * 0.6f, cocukIleri, out var onH, 0.45f, ~0, QueryTriggerInteraction.Ignore) && !onH.transform.IsChildOf(cocukT))
                U.Add($"çocuk {Ad(onH.transform, kok)}'e dönük başlıyor ({onH.distance * 100:F0} cm)");
            if (!IlkKarede(cp + Vector3.up * 0.6f)) U.Add("çocuk ilk karede değil");
            {
                var hd = cp + Vector3.up * 0.9f - kamPos;
                if (Physics.Raycast(kamPos, hd.normalized, out var kh, hd.magnitude - 0.05f, ~0, QueryTriggerInteraction.Ignore) && !kh.transform.IsChildOf(cocukT))
                    U.Add($"çocuğun başı kameradan örtülü ({Ad(kh.transform, kok)})");
            }
            float hedefAci = -1f;
            if (ilkH != null) { var hd = ilkH.b.center - cp; hd.y = 0; hedefAci = Vector3.Angle(cocukIleri, hd); if (hedefAci > 75f) U.Add($"çocuk ilk hedefe sırtı dönük başlıyor ({hedefAci:F0}°)"); }

            // --- kapı önü ---
            foreach (var t in kok.GetComponentsInChildren<Transform>())
            {
                if (t.name != "Kapi" || !t.gameObject.activeInHierarchy) continue;
                var p = t.position; if (p.x < s.x - 0.6f || p.x > s.y + 0.6f || p.z < s.z - 0.6f || p.z > s.w + 0.6f) continue;
                float[] uz = { Mathf.Abs(p.x - s.x), Mathf.Abs(p.x - s.y), Mathf.Abs(p.z - s.z), Mathf.Abs(p.z - s.w) };
                int en = 0; for (int i = 1; i < 4; i++) if (uz[i] < uz[en]) en = i;
                var n = en == 0 ? Vector3.right : en == 1 ? Vector3.left : en == 2 ? Vector3.forward : Vector3.back;
                var duvarP = en < 2 ? new Vector3(en == 0 ? s.x : s.y, 0, p.z) : new Vector3(p.x, 0, en == 2 ? s.z : s.w);
                var orta = duvarP + n * 0.45f + Vector3.up * 0.55f;
                var yari = (en < 2 ? new Vector3(0.3f, 0.4f, 0.35f) : new Vector3(0.35f, 0.4f, 0.3f));
                var tikayan = new List<string>();
                foreach (var c in Physics.OverlapBox(orta, yari, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (c.transform.IsChildOf(cocukT) || c.bounds.max.y < 0.12f) continue;
                    var cn = c.name; if (cn.StartsWith("Duvar") || cn.StartsWith("Kapi") || cn.Contains("Supurgelik") || cn.Contains("Zemin") || cn.Contains("Pervaz")) continue;
                    var a = Ad(c.transform, kok); if (!tikayan.Contains(a)) tikayan.Add(a);
                }
                if (tikayan.Count > 0) U.Add($"kapı önü dolu ({Fmt(duvarP)}): {string.Join(", ", tikayan)}");
            }

            // --- ipucu ↔ geçiş tutarlılığı ---
            foreach (var d in v.durumlar)
            {
                var ad = Adimlar(d); if (ad.Length == 0) continue;
                var son = ad[ad.Length - 1]; bool uyar = false;
                foreach (var g in d.gecisler ?? new Gecis[0])
                {
                    if (g.sonuc == Sonuc.Kaza) continue;
                    bool esyaUy = false; foreach (var e1 in (son.esya ?? "").Split('|')) foreach (var e2 in (g.esya ?? "").Split('|')) if (e1 != "" && e1 == e2) esyaUy = true;
                    if (string.IsNullOrEmpty(g.esya)) esyaUy = true;
                    if (esyaUy && (string.IsNullOrEmpty(son.yer) || string.IsNullOrEmpty(g.yer) || son.yer == g.yer || (son.yer ?? "").Contains(g.yer))) { uyar = true; break; }
                }
                if (!uyar && d.gecisler != null && d.gecisler.Length > 0) U.Add($"durum {d.kimlik}: son ipucu adımı ({son.esya}→{son.yer}) hiçbir geçişle eşleşmiyor");
            }

            // --- kişiler / hayvanlar ---
            var kisiler = new List<(string, Vector3, Vector3)>();
            foreach (var t in kok.GetComponentsInChildren<Transform>())
            {
                var n = t.name;
                bool hayvan = t.GetComponent<Hayvan>() != null;
                bool kisi = (n.Contains("Anne") || n.Contains("Baba") || n.Contains("Buyuk") || n.Contains("Dede") || n.Contains("Kardes") || n.Contains("Bebek")) && t.GetComponentInChildren<Animator>() != null && t.parent != null && t.parent.GetComponentInParent<Animator>() == null;
                if (!hayvan && !kisi) continue;
                if (kisi && t.parent != kok && t.parent.name.Contains(n)) continue;
                kisiler.Add((hayvan ? "hayvan:" + n.Replace("(Clone)", "") : "kişi:" + n.Replace("(Clone)", ""), t.position, t.forward));
            }

            // --- görüntüler ---
            var ust_ = Cek(no, v, y, kamera, out var merkez, out float olcek);
            int px(float wx) => Mathf.RoundToInt((wx - merkez.x) / (2f * olcek) * Boy + Boy * 0.5f);
            int pz(float wz) => Mathf.RoundToInt(Boy * 0.5f - (wz - merkez.z) / (2f * olcek) * Boy);

            // --- JSON ---
            var j = new J();
            j.Ac();
            j.S("no", no); j.S("ad", v.name); j.S("dunya", no <= 40 ? 1 : no <= 80 ? 2 : 3);
            j.S("gorev", v.gorev?.turkce); j.S("gorevAnahtar", v.gorev?.anahtar); j.S("bitis", v.bitisYazisi?.turkce); j.S("bitisAnahtar", v.bitisYazisi?.anahtar);
            j.S("oda", v.oda != null ? v.oda.name : ""); j.S("gece", v.gece); j.S("tur", v.tur.ToString()); j.S("ozel", v.ozel.ToString());
            j.S("anneSure", v.anneSure); j.S("hizHedef", v.HizHedefi); j.S("yeniMekanik", v.yeniMekanik); j.S("sabitBaslangic", v.sabitBaslangic);
            j.S("ogretEsya", v.ogretEsya); j.S("ogretYer", v.ogretYer); j.S("odaDurumu", v.odaDurumu);
            j.S("olcek", olcek); j.S("merkezX", merkez.x); j.S("merkezZ", merkez.z); j.S("boy", Boy);
            j.S("odaSiniri", new[] { s.x, s.y, s.z, s.w }); j.S("odaPx", new[] { px(s.x), pz(s.w), px(s.y), pz(s.z) });
            j.S("anneYeri", v.anneSure > 0 ? new[] { v.anneYeri.x, v.anneYeri.z } : null);
            j.S("anneYeriPx", v.anneSure > 0 ? new float[] { px(v.anneYeri.x), pz(v.anneYeri.z) } : null);
            // yan oda
            var yanlar = new List<float[]>();
            foreach (var yr in v.yerlesimler) if (yr.prefab != null && yr.prefab.name.Contains("YanOda")) yanlar.Add(new float[] { px(yr.konum.x - 1.5f), pz(yr.konum.z + 1.5f), px(yr.konum.x + 1.5f), pz(yr.konum.z - 1.5f) });
            j.Dizi("yanOdaPx", yanlar);
            // kamera
            j.Nesne("kamera"); j.S("x", kamPos.x); j.S("y", kamPos.y); j.S("z", kamPos.z); j.S("px", new float[] { px(kamPos.x), pz(kamPos.z) });
            j.S("yaw", mYaw); j.S("pitch", mPitch); j.S("hfov", hfov); j.S("vfov", vfov); j.S("yawAralik", yawAr);
            j.S("frustumPx", Frustum(kamPos, mRot, hfov, vfov, px, pz));
            if (v.kamera2Yeri != Vector3.zero) { j.S("k2px", new float[] { px(v.kamera2Yeri.x), pz(v.kamera2Yeri.z) }); j.S("k2odakPx", new float[] { px(v.kamera2Odak.x), pz(v.kamera2Odak.z) }); }
            j.Kapa();
            // çocuk
            var fw2 = cocukIleri;
            j.Nesne("cocuk"); j.S("x", cp.x); j.S("z", cp.z); j.S("px", new float[] { px(cp.x), pz(cp.z) }); j.S("yon", new[] { fw2.x, fw2.z });
            j.S("veriX", v.cocukYeri.x); j.S("veriZ", v.cocukYeri.z); j.S("hedefAci", hedefAci); j.S("elinde", v.cocukElinde != null ? v.cocukElinde.name : ""); j.Kapa();
            j.DiziAc("kisiler");
            foreach (var k in kisiler) { j.Ac(); j.S("ad", k.Item1); j.S("x", k.Item2.x); j.S("z", k.Item2.z); j.S("px", new float[] { px(k.Item2.x), pz(k.Item2.z) }); var f = k.Item3; f.y = 0; f.Normalize(); j.S("yon", new[] { f.x, f.z }); j.Kapa(); }
            j.DiziKapa();
            // eşyalar
            j.DiziAc("esyalar");
            foreach (var x in esyalar)
            {
                if (Genel.Contains(x.kimlik) && x.rol == "diger") continue;
                if (x.rol == "diger" && !(x.e is SurukleEsya) && !(x.e is Acilir) && !(x.e is IDokunulur) && !(x.e is Hayvan)) continue;
                j.Ac(); j.S("k", x.kimlik); j.S("tur", x.tur); j.S("ad", x.e.name.Replace("(Clone)", "")); j.S("rol", x.rol); j.S("etiket", x.etiket.ToArray());
                j.S("x", x.b.center.x); j.S("y", x.b.center.y); j.S("z", x.b.center.z); j.S("boyut", new[] { x.b.size.x, x.b.size.y, x.b.size.z });
                j.S("px", new float[] { px(x.b.center.x), pz(x.b.center.z) });
                j.S("kutuPx", new float[] { px(x.b.min.x), pz(x.b.max.z), px(x.b.max.x), pz(x.b.min.z) });
                j.S("gorunur", x.gorunur); j.S("ekranPx", x.ekranPx); j.S("ilkKare", x.ilkKare); j.S("cevrilir", x.cevrilir); j.S("icinde", x.icinde); j.S("ortu", x.ortu);
                j.S("yol", hedefYol.TryGetValue(x.kimlik, out var yl) ? yl : 0f);
                j.Kapa();
            }
            j.DiziKapa();
            // rota, NavMesh
            var rp = new List<float[]>(); foreach (var r in rota) rp.Add(new float[] { px(r.x), pz(r.z) });
            j.Dizi("rotaPx", rp); j.S("onuneKoy", onuneJ.ToArray()); j.S("rotaUzun", rotaUzun); j.S("kusUzun", kusUzun); j.S("kopukAlan", kopuk);
            var nm = new List<float[]>();
            for (int i = 0; i + 2 < tri.indices.Length; i += 3)
            {
                Vector3 a = tri.vertices[tri.indices[i]], b2 = tri.vertices[tri.indices[i + 1]], c2 = tri.vertices[tri.indices[i + 2]];
                if ((a.y + b2.y + c2.y) / 3f > 0.15f) continue;
                nm.Add(new float[] { px(a.x), pz(a.z), px(b2.x), pz(b2.z), px(c2.x), pz(c2.z) });
            }
            j.Dizi("navPx", nm);
            // durumlar (rapor paketi için tam veri)
            j.DiziAc("anaYol"); foreach (var d in sira) j.Deger(d.kimlik); j.DiziKapa();
            j.DiziAc("durumlar");
            foreach (var d in v.durumlar)
            {
                j.Ac(); j.S("kimlik", d.kimlik); j.S("hedef", d.hedef); j.S("varinca", d.varinca.ToString()); j.S("kosar", d.kosar); j.S("sure", d.sure); j.S("sureDolunca", d.sureDolunca);
                j.S("agirCekim", d.agirCekim); j.S("hayvan", d.hayvan); j.S("hayvanHedef", d.hayvanHedef); j.S("bedel", d.bedel); j.S("bedelEsya", d.bedelEsya);
                j.S("plan", d.planYazisi?.turkce); j.S("planAnahtar", d.planYazisi?.anahtar); j.S("ipucu", d.ipucuYazisi?.turkce);
                j.S("arama", d.arama != null && d.arama.Length > 0); j.S("aranan", d.aranan);
                j.DiziAc("adimlar");
                foreach (var a in Adimlar(d)) { j.Ac(); j.S("esya", a.esya); j.S("yer", a.yer); j.S("yazi", a.yazi?.turkce); j.S("anahtar", a.yazi?.anahtar); j.Kapa(); }
                j.DiziKapa();
                j.DiziAc("gecisler");
                foreach (var g in d.gecisler ?? new Gecis[0])
                {
                    j.Ac(); j.S("olay", g.olay.ToString()); j.S("esya", g.esya); j.S("yer", g.yer); j.S("sonuc", g.sonuc.ToString()); j.S("sonraki", g.sonraki); j.S("kaza", g.kaza);
                    j.S("gizli", g.gizli); j.S("erken", g.erken); j.S("bedel", g.bedel); j.S("hemen", g.hemen); j.S("karartir", g.karartir); j.S("bitis", g.bitis?.turkce); j.Kapa();
                }
                j.DiziKapa();
                j.Kapa();
            }
            j.DiziKapa();
            j.DiziAc("kazalar");
            foreach (var k in v.kazalar ?? new Kaza[0]) { j.Ac(); j.S("kimlik", k.kimlik); j.S("yazi", k.yazi?.turkce); j.S("anahtar", k.yazi?.anahtar); j.S("kirilan", k.kirilan); j.S("nereye", k.nereye); j.S("efekt", k.efekt.ToString()); j.Kapa(); }
            j.DiziKapa();
            j.Dizi("hatalar", H); j.Dizi("uyarilar", U);
            j.Kapa();
            System.IO.File.WriteAllText(Klasor + $"kb_{no:000}.json", j.ToString(), new UTF8Encoding(false));

            topHata += H.Count; topUyari += U.Count;
            log.AppendLine($"#{no} {v.name} ({v.gorev?.turkce}): {H.Count} hata, {U.Count} uyarı · rota {rotaUzun:F1} m");
            foreach (var h in H) log.AppendLine("   HATA  " + h);
            foreach (var u in U) log.AppendLine("   uyarı " + u);
            if (aracBilgi != null) log.AppendLine("   bilgi " + aracBilgi);
        }

        /// "Çocuğun önüne/yoluna koy" denetimi (Revize 6, kullanıcı bulgusu 2026-12-20): durumun çözümü eşyayı bir YERE koymaksa
        /// (yer, alçak yüzey ya da çocuğun yolundaki bir yuva; çocuğa vermek değil) ve çocuk o duruma koşarken yolu kameradan
        /// uzağa gidiyorsa (rota yönü ile kamera bakışı arası açı < 50°) çocuk konacak yeri kameradan örter; oyuncu "önüne"
        /// koymaya çalışırken parmak çocuğun gövdesine gelir. Rotanın en uzun parçası ölçülür; örtülme: rota ortasının 0,6 m
        /// önündeki nokta kameradan bakınca çocuğun gövde genişliği (~0,25 m) içinde mi.
        static void OnuneKoyDenetle(Durum d, Vector3[] yolK, Vector3 kamPos, Vector3 kamIleri, List<string> U, List<float[]> J, System.Func<string, Esya> bul)
        {
            if (yolK.Length < 2) return;
            // kural oyundakiyle aynı (BolumYoneticisi.OnuneKoy): bas → hedef düz yolu üstünde alçak yuva ya da yer/alçak yüzey
            var hb = bul(d.hedef); if (hb == null) return;
            var hp = hb.b.center; hp.y = 0f;
            if (!BolumYoneticisi.OnuneKoy(d, yolK[0], hp)) return;
            bool ver = false;
            foreach (var g in d.gecisler ?? new Gecis[0]) if (g.olay == OlayTuru.Konuldu && g.sonuc != Sonuc.Kaza && g.yer == "cocuk") ver = true;
            var yon = hp - yolK[0]; yon.y = 0; float enUz = yon.magnitude; if (enUz < 0.8f) return; yon /= enUz;
            int en = yolK.Length - 1;
            float aci = Vector3.Angle(yon, kamIleri);
            var orta = (yolK[en] + yolK[en - 1]) * 0.5f; var on = orta + yon * 0.6f;
            var kc = orta + Vector3.up * 0.6f - kamPos; var ko = on + Vector3.up * 0.1f - kamPos;
            float gArasi = Vector3.Cross(kc.normalized, ko.normalized).magnitude * kc.magnitude; // önündeki noktanın çocuk ekseninden kamera görüşünde uzaklığı
            bool ortulu = aci < 40f && ko.magnitude > kc.magnitude && gArasi < 0.25f;
            J.Add(new float[] { aci, ortulu ? 1 : 0, ver ? 1 : 0, enUz });
            if (aci < 40f) U.Add($"önüne koy: durum {d.kimlik} rotası kameradan uzağa ({aci:F0}°, {enUz:F1} m){(ortulu ? ", konacak yer çocuğun arkasında" : "")}{(ver ? " (vermek de geçerli)" : "")}");
        }

        static float UzaklikDogru(Vector3 p, Vector3 a, Vector3 b)
        {
            p.y = a.y = b.y = 0; var ab = b - a; float t = ab.sqrMagnitude < 1e-5f ? 0f : Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude);
            return Vector3.Distance(p, a + ab * t);
        }

        // ---------------- yardımcılar ----------------
        static List<Durum> AnaYol(BolumVerisi v)
        {
            var sira = new List<Durum>(); var gor = new HashSet<string>();
            var d = v.DurumBul(v.ilkDurum);
            while (d != null && gor.Add(d.kimlik))
            {
                sira.Add(d);
                var ad = Adimlar(d); string son = ad.Length > 0 ? (ad[ad.Length - 1].esya ?? "").Split('|')[0] : null;
                Gecis sec = null;
                foreach (var g in d.gecisler ?? new Gecis[0])
                {
                    if (g.sonuc != Sonuc.SonrakiDurum || g.gizli || string.IsNullOrEmpty(g.sonraki)) continue;
                    if (sec == null) sec = g;
                    if (son != null && System.Array.IndexOf((g.esya ?? "").Split('|'), son) >= 0) { sec = g; break; }
                }
                d = sec != null ? v.DurumBul(sec.sonraki) : null;
            }
            return sira;
        }

        public static IpucuAdim[] Adimlar(Durum d) => d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0 ? d.ipucuAdimlari
            : (!string.IsNullOrEmpty(d.ipucuEsya) ? new[] { new IpucuAdim(d.ipucuEsya, d.ipucuYer) } : new IpucuAdim[0]);

        static Bounds Sinir(Transform t)
        {
            bool ilk = true; var b = new Bounds(t.position, Vector3.zero);
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled || r is ParticleSystemRenderer || r is SpriteRenderer || r is LineRenderer) continue;
                if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds);
            }
            if (ilk) foreach (var c in t.GetComponentsInChildren<Collider>()) { if (ilk) { b = c.bounds; ilk = false; } else b.Encapsulate(c.bounds); }
            return b;
        }

        static float Uzun(Vector3[] c) { float l = 0; for (int i = 1; i < c.Length; i++) l += Vector3.Distance(c[i - 1], c[i]); return l; }
        static string Fmt(Vector3 p) => $"x{p.x.ToString("F1", CultureInfo.InvariantCulture)} z{p.z.ToString("F1", CultureInfo.InvariantCulture)}";

        /// Çakışmayı raporlarken okunur ad: en yakın eşya kökü ya da bölüm kökünün doğrudan çocuğu (oda için "oda/<parça>").
        static string Ad(Transform t, Transform kok)
        {
            var e = t.GetComponentInParent<Etkilesimli>(); if (e != null && !string.IsNullOrEmpty(e.kimlik) && !Genel.Contains(e.kimlik)) return e.kimlik;
            var x = t; while (x.parent != null && x.parent != kok) x = x.parent;
            string n = x.name.Replace("(Clone)", "");
            if (x.GetComponentInChildren<Kutu3B>() != null && x.childCount > 10) return "oda/" + t.name;
            return n;
        }

        static int Toplam(Dictionary<string, int> d) { int n = 0; foreach (var v in d.Values) n += v; return n; }
        static Transform Ust(Transform t, Transform kok) { var x = t; while (x.parent != null && x.parent != kok) x = x.parent; return x; }
        static bool YanOdada(BolumVerisi b, Vector3 p)
        {
            foreach (var y in b.yerlesimler)
                if (y.prefab != null && y.prefab.name.Contains("YanOda") && Mathf.Abs(p.x - y.konum.x) <= 1.75f && Mathf.Abs(p.z - y.konum.z) <= 1.75f) return true;
            return false;
        }

        static string Yol(Transform t, Transform kok)
        {
            var l = new List<string>(); for (var x = t; x != null && x != kok; x = x.parent) l.Insert(0, x.name.Replace("(Clone)", ""));
            return string.Join("/", l);
        }

        static Transform Sahip(Transform t, Transform kok)
        {
            var se = t.GetComponentInParent<SurukleEsya>(); if (se != null) return se.transform;
            var x = t; while (x.parent != null && x.parent != kok) x = x.parent;
            return x;
        }

        static List<(string, string, float)> Cakismalar(Transform kok, BolumYoneticisi y)
        {
            var cl = new List<Collider>();
            foreach (var c in kok.GetComponentsInChildren<Collider>()) if (c.enabled && !c.isTrigger && c.gameObject.activeInHierarchy) cl.Add(c);
            var sahip = new Dictionary<Collider, Transform>(); foreach (var c in cl) sahip[c] = Sahip(c.transform, kok);
            var en = new Dictionary<string, float>();
            for (int i = 0; i < cl.Count; i++)
                for (int k = i + 1; k < cl.Count; k++)
                {
                    Collider a = cl[i], b = cl[k]; var sa = sahip[a]; var sb = sahip[b];
                    if (sa == sb || sa.IsChildOf(sb) || sb.IsChildOf(sa)) continue;
                    if (!a.bounds.Intersects(b.bounds)) continue;
                    if (a is MeshCollider ma && !ma.convex && b is MeshCollider mb && !mb.convex) continue;
                    if (a.bounds.size.y < 0.04f || b.bounds.size.y < 0.04f) continue; // halı/paspas: üstündeki eşya hafif gömülür
                    if (sa.name.Contains("YanOda") || sb.name.Contains("YanOda") || a.name.Contains("Tavan") || b.name.Contains("Tavan")) continue;
                    // yuvadaki eşya taşıyıcısına yaslanır (kendi yerinde)
                    var ea = sa.GetComponent<SurukleEsya>(); var eb = sb.GetComponent<SurukleEsya>();
                    if (ea != null && ea.Bulundugu != null && ea.Bulundugu.transform.IsChildOf(sb)) continue;
                    if (eb != null && eb.Bulundugu != null && eb.Bulundugu.transform.IsChildOf(sa)) continue;
                    if (!Physics.ComputePenetration(a, a.transform.position, a.transform.rotation, b, b.transform.position, b.transform.rotation, out _, out float derin)) continue;
                    if (derin < 0.06f) continue;
                    // üstüne konmuş eşya (kanepedeki yastık, sehpadaki kâse): yumuşak/kaba çarpıştırıcıya biraz gömülür, iç içe sayılmaz
                    if (derin < 0.2f && ((ea != null && eb == null && a.bounds.center.y > b.bounds.center.y) || (eb != null && ea == null && b.bounds.center.y > a.bounds.center.y))) continue;
                    string na = Ad(a.transform, kok), nb = Ad(b.transform, kok);
                    if (string.CompareOrdinal(na, nb) > 0) (na, nb) = (nb, na);
                    if (na == nb) continue;
                    var key = na + "\u0001" + nb;
                    if (!en.TryGetValue(key, out var d0) || derin > d0) en[key] = derin;
                }
            var l = new List<(string, string, float)>();
            foreach (var kv in en) { var p = kv.Key.Split('\u0001'); l.Add((p[0], p[1], kv.Value)); }
            return l;
        }

        static float[][] Frustum(Vector3 kam, Quaternion rot, float hfov, float vfov, System.Func<float, int> px, System.Func<float, int> pz)
        {
            // görüş alanının döşemeye (y=0) izdüşümü: 4 köşe ışını; ufka bakan ışın 8 m'de kesilir
            var l = new List<float[]> { new float[] { px(kam.x), pz(kam.z) } };
            float th = Mathf.Tan(hfov * 0.5f * Mathf.Deg2Rad), tv = Mathf.Tan(vfov * 0.5f * Mathf.Deg2Rad);
            foreach (var (sx, sy) in new[] { (-1, 1), (1, 1), (1, -1), (-1, -1) })
            {
                var d = rot * new Vector3(sx * th, sy * tv, 1f).normalized;
                Vector3 p = d.y < -0.01f ? kam + d * Mathf.Min(-kam.y / d.y, 8f) : kam + new Vector3(d.x, 0, d.z).normalized * 8f;
                l.Add(new float[] { px(p.x), pz(p.z) });
            }
            return l.ToArray();
        }

        /// Tepe görüntüsü (ortografik, tavan 2,3 m'de kesilir) ve oyun kamerası karesi. Gece bölümünde ışık geçici olarak gündüze çekilir.
        static string Cek(int no, BolumVerisi v, BolumYoneticisi y, Camera oyunKam, out Vector3 merkez, out float olcek)
        {
            var s = v.odaSiniri;
            float x0 = s.x, x1 = s.y, z0 = s.z, z1 = s.w;
            foreach (var yr in v.yerlesimler)
                if (yr.prefab != null && yr.prefab.name.Contains("YanOda")) { x0 = Mathf.Min(x0, yr.konum.x - 1.6f); x1 = Mathf.Max(x1, yr.konum.x + 1.6f); z0 = Mathf.Min(z0, yr.konum.z - 1.6f); z1 = Mathf.Max(z1, yr.konum.z + 1.6f); }
            var kp = oyunKam.transform.position; x0 = Mathf.Min(x0, kp.x); x1 = Mathf.Max(x1, kp.x); z0 = Mathf.Min(z0, kp.z); z1 = Mathf.Max(z1, kp.z);
            merkez = new Vector3((x0 + x1) * 0.5f, 0f, (z0 + z1) * 0.5f);
            olcek = Mathf.Max(x1 - x0, z1 - z0) * 0.5f + 0.45f;

            // geçici gizlemeler: dünya balonları, düşünce bulutu, ışık
            var gizli = new List<Behaviour>();
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.enabled && c.renderMode == RenderMode.WorldSpace) { c.enabled = false; gizli.Add(c); }
            var gizliR = new List<Renderer>();
            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)) if (sr.enabled && (sr.name == "Bulut" || sr.name == "Simge")) { sr.enabled = false; gizliR.Add(sr); }
            var amb = RenderSettings.ambientMode; var ambR = RenderSettings.ambientLight; bool sis = RenderSettings.fog;
            float gunesG = y.gunes != null ? y.gunes.intensity : 0f; Color gunesR = y.gunes != null ? y.gunes.color : Color.white;
            RenderSettings.fog = false;
            if (v.gece)
            {
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.75f, 0.74f, 0.72f);
                if (y.gunes != null) { y.gunes.intensity = 1.1f; y.gunes.color = Color.white; }
            }
            var g = new GameObject("tmpKusBakisiKam") { hideFlags = HideFlags.DontSave }; var k = g.AddComponent<Camera>();
            k.orthographic = true; k.orthographicSize = olcek; k.transform.position = merkez + Vector3.up * 12f; k.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            k.nearClipPlane = 12f - 2.3f; k.farClipPlane = 12.5f; k.clearFlags = CameraClearFlags.SolidColor; k.backgroundColor = new Color(0.16f, 0.16f, 0.18f);
            k.cullingMask = oyunKam.cullingMask == 0 ? ~0 : oyunKam.cullingMask;
            var rt = new RenderTexture(Boy, Boy, 24) { antiAliasing = 4 }; k.targetTexture = rt; k.aspect = 1f; k.Render();
            Yaz(rt, Klasor + $"kb_{no:000}.png");
            k.targetTexture = null; rt.Release(); Object.DestroyImmediate(rt); Object.DestroyImmediate(g);

            // oyun kamerası (merkez bakış, bölüm görüş açısı)
            var g2 = new GameObject("tmpKusBakisiOyunKam") { hideFlags = HideFlags.DontSave }; var k2 = g2.AddComponent<Camera>();
            k2.CopyFrom(oyunKam); k2.transform.position = oyunKam.transform.position;
            if (y.evKamerasi != null) { k2.transform.rotation = Quaternion.Euler(y.evKamerasi.merkezPitch, y.evKamerasi.merkezYaw, 0f); k2.fieldOfView = y.evKamerasi.bolumFov; }
            if (k2.cullingMask == 0) k2.cullingMask = ~0;
            var rt2 = new RenderTexture(KamW, KamH, 24) { antiAliasing = 4 }; k2.targetTexture = rt2; k2.aspect = (float)KamW / KamH; k2.Render();
            Yaz(rt2, Klasor + $"kam_{no:000}.png");
            k2.targetTexture = null; rt2.Release(); Object.DestroyImmediate(rt2); Object.DestroyImmediate(g2);

            RenderSettings.ambientMode = amb; RenderSettings.ambientLight = ambR; RenderSettings.fog = sis;
            if (y.gunes != null) { y.gunes.intensity = gunesG; y.gunes.color = gunesR; }
            foreach (var c in gizli) c.enabled = true;
            foreach (var r in gizliR) r.enabled = true;
            return Klasor + $"kb_{no:000}.png";
        }

        static void Yaz(RenderTexture rt, string yol)
        {
            var a = RenderTexture.active; RenderTexture.active = rt;
            var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply();
            RenderTexture.active = a;
            System.IO.File.WriteAllBytes(yol, t.EncodeToPNG()); Object.DestroyImmediate(t);
        }

        /// Küçük JSON yazıcı (iç içe nesne/dizi; virgülleri kendisi koyar).
        class J
        {
            readonly StringBuilder sb = new(); readonly Stack<bool> ilk = new();
            void Virgul() { if (ilk.Count > 0) { if (!ilk.Peek()) sb.Append(','); ilk.Pop(); ilk.Push(false); } }
            void Anah(string a) { Virgul(); sb.Append('"').Append(a).Append("\":"); }
            public void Ac() { Virgul(); sb.Append('{'); ilk.Push(true); }
            public void Nesne(string a) { Anah(a); sb.Append('{'); ilk.Push(true); }
            public void Kapa() { sb.Append('}'); ilk.Pop(); }
            public void DiziAc(string a) { Anah(a); sb.Append('['); ilk.Push(true); }
            public void DiziKapa() { sb.Append(']'); ilk.Pop(); }
            public void Deger(string v) { Virgul(); Str(v); }
            void Str(string v)
            {
                if (v == null) { sb.Append("null"); return; }
                sb.Append('"');
                foreach (var ch in v) { if (ch == '"' || ch == '\\') sb.Append('\\').Append(ch); else if (ch == '\n') sb.Append("\\n"); else if (ch < ' ') sb.Append(' '); else sb.Append(ch); }
                sb.Append('"');
            }
            static string N(float f) => float.IsNaN(f) || float.IsInfinity(f) ? "0" : f.ToString("0.###", CultureInfo.InvariantCulture);
            public void S(string a, string v) { Anah(a); Str(v); }
            public void S(string a, float v) { Anah(a); sb.Append(N(v)); }
            public void S(string a, int v) { Anah(a); sb.Append(v); }
            public void S(string a, bool v) { Anah(a); sb.Append(v ? "true" : "false"); }
            public void S(string a, float[] v) { Anah(a); if (v == null) { sb.Append("null"); return; } sb.Append('['); for (int i = 0; i < v.Length; i++) { if (i > 0) sb.Append(','); sb.Append(N(v[i])); } sb.Append(']'); }
            public void S(string a, int[] v) { Anah(a); sb.Append('['); for (int i = 0; i < v.Length; i++) { if (i > 0) sb.Append(','); sb.Append(v[i]); } sb.Append(']'); }
            public void S(string a, string[] v) { Anah(a); sb.Append('['); for (int i = 0; i < v.Length; i++) { if (i > 0) sb.Append(','); Str(v[i]); } sb.Append(']'); }
            public void S(string a, float[][] v) { Anah(a); sb.Append('['); for (int i = 0; i < v.Length; i++) { if (i > 0) sb.Append(','); sb.Append('['); for (int q = 0; q < v[i].Length; q++) { if (q > 0) sb.Append(','); sb.Append(N(v[i][q])); } sb.Append(']'); } sb.Append(']'); }
            public void Dizi(string a, List<float[]> v) => S(a, v.ToArray());
            public void Dizi(string a, List<string> v) => S(a, v.ToArray());
            public override string ToString() => sb.ToString();
        }
    }
}
