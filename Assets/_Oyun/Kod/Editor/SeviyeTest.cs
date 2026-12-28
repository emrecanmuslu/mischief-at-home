using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Play modunda seviye doğrulama yardımcısı (geliştirici aracı, 2026-12-14): seviyeyi doğrudan açar, oyuncu hamlelerini
    /// (yuvaya koy, çocuğa ver, yere bırak, dokun, eşyayı al) gerçek kod yollarıyla taklit eder, durumu okur, ekran görüntüsü alır.
    /// MCP execute_code ile çağrılır; oyunun kendisi kullanmaz.
    /// </summary>
    public static class SeviyeTest
    {
        const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
        const string Klasor = "C:/Users/User/Desktop/development/MischiefAtHome_Derleme/Kontrol/";

        static OyunAkisi OA => Object.FindFirstObjectByType<OyunAkisi>();
        static BolumYoneticisi Y => BolumYoneticisi.Etkin;

        /// Seviyeyi (1'den başlayan numara) açar; ana menü ve harita gizlenir.
        public static string Ac(int no)
        {
            var oa = OA; if (oa == null) return "OyunAkisi yok (Play?)";
            typeof(OyunAkisi).GetField("acik", F).SetValue(oa, Mathf.Max(39, (BolumListesi.Ornek != null && BolumListesi.Ornek.bolumler != null ? BolumListesi.Ornek.bolumler.Length : 40) - 1)); // Dünya 2/3 seviyeleri de açık (2026-12-19)
            PanolariKapat(oa);
            Dokunma.Kilitli = false;
            oa.kazaEkrani.gameObject.SetActive(false); oa.bitisEkrani.gameObject.SetActive(false); // önceki seviyenin sonucu kalmasın
            var liste = BolumListesi.Ornek; // Revize 4: varlıklar önce eşzamanlı yüklenir, seçim hemen kurulsun (test akışı aynı kalsın)
            if (liste != null && no - 1 < liste.bolumler.Length) BolumVarliklari.HazirlaBekle(liste.bolumler[no - 1]);
            typeof(OyunAkisi).GetMethod("SeviyeSec", F).Invoke(oa, new object[] { no - 1 });
            EditorApplication.QueuePlayerLoopUpdate();
            // Revize 4b: bölüm yükleme ekranının arkasında (~0,25 sn sonra) kurulur; ad listeden
            return "açıldı " + no + " " + (liste != null && no - 1 < liste.bolumler.Length ? liste.bolumler[no - 1].name : "?");
        }

        /// Seviyeler arası akış panoları (sandık açılışı, takvim, teklif, puan, dükkân, sıralama) test akışını kesmesin (2026-12-15):
        /// açık olanlar kapanır, bitiş panosunda bekleyen sandık açılışı iptal edilir.
        static void PanolariKapat(OyunAkisi oa)
        {
            typeof(OyunAkisi).GetField("sandikBitisteAcilacak", F)?.SetValue(oa, false);
            if (KutuAcilisi.Ornek != null && KutuAcilisi.Ornek.Acik) KutuAcilisi.Ornek.Kapat();
            foreach (var f in typeof(OyunAkisi).GetFields(F))
                if (f.FieldType == typeof(PanoRef) && f.GetValue(oa) is PanoRef p && p.Acik) p.ekran.gameObject.SetActive(false);
            if (oa.duraklatEkrani != null && oa.duraklatEkrani.gameObject.activeSelf) typeof(OyunAkisi).GetMethod("DevamEt", F).Invoke(oa, null);
        }

        /// Denetim karesi (2026-12-16; bölüm geçişi kartpostalı 2026-12-22'de kaldırıldı): açık seviyenin oyun kamerasından (geniş) ya da
        /// çocuğun yüzüne yakından (yakin) 4:3 kare çeker, Kontrol/<dosya>.png'ye yazar. yon: yakın çekimde yüze göre yatay açı (derece).
        public static string KartCek(string dosya, bool yakin, float yon = 20f, float uzak = 1.1f, bool varlik = true)
        {
            var oa = OA; if (oa == null || oa.dunyaKamera == null) return "Play?";
            const int w = 768, h = 576;
            Camera kam = oa.dunyaKamera; GameObject gecici = null;
            if (yakin)
            {
                var an = Y.cocuk.GetComponentInChildren<Animator>(); var bas = an != null ? an.GetBoneTransform(HumanBodyBones.Head) : null;
                var merkez = bas != null ? bas.position + Vector3.down * 0.08f : Y.cocuk.transform.position + Vector3.up * 1.1f;
                var ileri = Vector3.ProjectOnPlane(an != null ? an.transform.forward : Y.cocuk.transform.forward, Vector3.up).normalized;
                var bak = Quaternion.Euler(0f, yon, 0f) * ileri;
                gecici = new GameObject("tmpKartKam"); kam = gecici.AddComponent<Camera>();
                kam.CopyFrom(oa.dunyaKamera); kam.fieldOfView = 34f; kam.nearClipPlane = 0.05f;
                kam.transform.position = merkez + bak * uzak + Vector3.up * 0.12f; kam.transform.LookAt(merkez);
            }
            var gizli = new System.Collections.Generic.List<Canvas>(); // dünyadaki ipucu balonları karede görünmesin
            foreach (var c in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) if (c.enabled && c.renderMode == RenderMode.WorldSpace) { c.enabled = false; gizli.Add(c); }
            var gizliS = new System.Collections.Generic.List<SpriteRenderer>(); // çocuğun düşünce balonu (Bulut + Simge)
            foreach (var sr in Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)) if (sr.enabled && (sr.name == "Bulut" || sr.name == "Simge")) { sr.enabled = false; gizliS.Add(sr); }
            // balonun tamamı ("!" ve "?" dahil; 2026-12-16 uzman notu: "!" balonsuz havada kalıyordu)
            var balon = Y.cocuk != null ? Y.cocuk.balon : null; bool balonAcik = balon != null && balon.gameObject.activeSelf;
            if (balonAcik) balon.gameObject.SetActive(false);
            var rt = new RenderTexture(w, h, 24) { antiAliasing = 4 };
            var eskiHedef = kam.targetTexture; float eskiOran = kam.aspect;
            kam.targetTexture = rt; kam.aspect = (float)w / h; kam.Render(); kam.targetTexture = eskiHedef; kam.ResetAspect();
            RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null; rt.Release();
            if (gecici != null) Object.DestroyImmediate(gecici);
            foreach (var c in gizli) c.enabled = true;
            foreach (var sr in gizliS) sr.enabled = true;
            if (balonAcik) balon.gameObject.SetActive(true);
            var yol = Klasor + dosya + ".png";
            System.IO.File.WriteAllBytes(yol, t.EncodeToPNG());
            return yol;
        }

        /// Kadraj testi (2026-12-16): açık seviyede ilk kazanın sonunu oynatır; 2,3 sn sonra kaza fotoğrafını Kontrol/kadraj_<seviye>.png'ye yazar.
        public static string KadrajTest()
        {
            if (Y == null || Y.cocuk == null) return "Play?";
            Time.timeScale = 1f;
            foreach (var x in Y.cocuk.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (x.name == "Cocuk_Govde") x.enabled = true;
            var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic;
            var v = (BolumVerisi)Y.GetType().GetProperty("Veri", bf).GetValue(Y);
            if (v == null || v.kazalar == null || v.kazalar.Length == 0) return "kaza yok";
            Y.GetType().GetMethod("KazaSonu", bf).Invoke(Y, new object[] { v.kazalar[0] });
            string ad = v.name;
            PrimeTween.Tween.Delay(2.3f, () =>
            {
                if (!(KazaHissi.Foto is RenderTexture rt)) return;
                var a = RenderTexture.active; RenderTexture.active = rt;
                var t = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0); t.Apply(); RenderTexture.active = a;
                System.IO.File.WriteAllBytes(Klasor + "kadraj_" + ad + ".png", t.EncodeToPNG());
                Object.DestroyImmediate(t);
            }, useUnscaledTime: true);
            return ad;
        }

        /// Kaza izi onayı (2026-12-16): çocuğa izi uygular, ~0,6 sn sonra yakın plan kare çeker (Kontrol/iz_<tur>.png).
        public static string IzCek(string tur, float yon = 20f, float uzak = 1.0f)
        {
            if (Y == null || Y.cocuk == null) return "Play?";
            foreach (var x in Y.cocuk.GetComponentsInChildren<SkinnedMeshRenderer>(true)) if (x.name == "Cocuk_Govde") x.enabled = true;
            var t = (KazaHissi.Tur)System.Enum.Parse(typeof(KazaHissi.Tur), tur);
            Y.cocuk.BalonGizle(true);
            CocukIzi.Uygula(Y.cocuk, t, Color.clear);
            PrimeTween.Tween.Delay(0.6f, () => KartCek("iz_" + tur, true, yon, uzak, false), useUnscaledTime: true);
            return "ok";
        }

        public static string Durum()
        {
            var y = Y; if (y == null) return "yönetici yok";
            var d = typeof(BolumYoneticisi).GetField("durum", F).GetValue(y) as Durum;
            bool aktif = (bool)typeof(BolumYoneticisi).GetField("aktif", F).GetValue(y);
            var oa = OA;
            bool kaza = oa.kazaEkrani.gameObject.activeSelf, bitis = oa.bitisEkrani.gameObject.activeSelf;
            string yazi = kaza && oa.kazaYazisi != null ? " «" + oa.kazaYazisi.text + "»" : "";
            EditorApplication.QueuePlayerLoopUpdate();
            return $"t={Time.time:F1} durum={(d == null ? "-" : d.kimlik)} aktif={aktif} kaza={kaza}{yazi} bitis={bitis} hasar={y.kazaSayisi}";
        }

        static SurukleEsya Esya(string k) => Etkilesimli.Bul(k) as SurukleEsya;

        static Yuva YuvaBul(string k)
        {
            if (Etkilesimli.Bul(k) is Yuva y) return y;
            foreach (var h in Yuva.Hepsi) if (h != null && h.kimlik == k) return h;
            return null;
        }

        // ---- fiziksel erişim (A3b, 2026-12-22; D2-43, D3-54, D1-24): bot eşyayı yuvaya ışınlarken oyuncunun yapamayacağı şeyi
        // yapıyordu (kabul etmeyen yuvaya koyma, oda kutusunun dışına taşıma, kilitli kaptan alma). Artık koymadan önce
        // (1) yuva eşyayı kabul ediyor mu, (2) eşya kilitliyse kabı açılabilir mi (açılabiliyorsa oyuncu gibi açar ve bekler),
        // (3) yuva eşyanın sürükleme kutusunda mı; değilse oyunun KAM taşıması (KameraDegistirici) ile öbür odaya geçebilir mi.
        // Yapılamıyorsa "ERİŞİLEMEZ …" döner; gerileme testi bölümü "KALDI erişim" sayar. Ayrıca her duruma girişte çocuğun
        // hedefine yürüyebildiği (yol haritasında tam yol) denetlenir.
        public const string Erisilemez = "ERİŞİLEMEZ ";
        public const string Bekle = "BEKLE ";

        // kapsız kilit (su dolunca yüzen anahtar, açılan çizmeden fırlayan eşya): mekanik birkaç saniyede çözer; o kadar beklenir
        static string kilitBekEsya; static double kilitBekBas;
        // kap açıldı ama eşya kilitli kaldı (B9 notu, 2026-12-22): sonsuz "BEKLE kap açılıyor" 75 sn sonra "SÜRE AŞIMI" yazıyordu;
        // kap açıkken bu kadar beklenir, sonra doğru etiket "KALDI erişim" olur
        static string kapBekEsya; static double kapBekBas, kapBekSon;
        const double KapBekleEnCok = 4.0;
        static string KilitDenetle(SurukleEsya e)
        {
            if (!e.kilitli) { if (kilitBekEsya == e.kimlik) kilitBekEsya = null; if (kapBekEsya == e.kimlik) kapBekEsya = null; return null; }
            Acilir kap = null;
            foreach (var a in Object.FindObjectsByType<Acilir>(FindObjectsSortMode.None)) if (a.Iceriyor(e) || e.transform.IsChildOf(a.transform)) { kap = a; break; }
            if (kap == null)
            {
                double t = EditorApplication.timeSinceStartup;
                if (kilitBekEsya != e.kimlik) { kilitBekEsya = e.kimlik; kilitBekBas = t; }
                if (t - kilitBekBas < 3.0) { EditorApplication.QueuePlayerLoopUpdate(); return Bekle + "kilit çözülüyor " + e.kimlik; }
                kilitBekEsya = null;
                return Erisilemez + "kilitli: '" + e.kimlik + "' alınamıyor (açılacak kap yok)";
            }
            if (kap.Kilitli) return Erisilemez + "kilitli: '" + e.kimlik + "' kilitli kapta (" + kap.kimlik + ")";
            if (!kap.acik) { kap.Dokun(); EditorApplication.QueuePlayerLoopUpdate(); return Bekle + "kap açıldı " + kap.kimlik; }
            double ta = EditorApplication.timeSinceStartup;
            if (kapBekEsya != e.kimlik || ta - kapBekSon > 2.0) { kapBekEsya = e.kimlik; kapBekBas = ta; } // ara verildiyse (başka bölüm) baştan
            kapBekSon = ta;
            if (ta - kapBekBas < KapBekleEnCok) return Bekle + "kap açılıyor " + kap.kimlik;
            kapBekEsya = null;
            return Erisilemez + "kilitli: '" + e.kimlik + "' kap (" + kap.kimlik + ") açık ama eşya kilitli kaldı";
        }

        static string OdaDenetle(SurukleEsya e, Vector3 hedef)
        {
            var y = Y; if (y == null || y.OdaKutulari.Count < 2) return null;
            int ho = y.OdaNo(hedef), eo = y.EsyaOdasi(e);
            if (ho == eo) return null;
            var kd = KameraDegistirici.Etkin;
            if (kd == null || !kd.OdayaTasiyabilir(ho)) return Erisilemez + "oda: '" + e.kimlik + "' oda " + eo + " kutusunda, hedef oda " + ho + "; KAM ile taşınamaz";
            kd.TestTasi(e, ho);
            if (rRapor != null) rRapor.AppendLine($"   {rNo:00} [KAM taşıma] {e.kimlik}: oda {eo} → {ho}");
            return null;
        }

        /// Çocuk durumun hedefine yürüyebiliyor mu (tam yol). Hedefsiz/belirsizse null.
        public static string CocukYoluDenetle(Durum d)
        {
            var y = Y; if (y == null || d == null || string.IsNullOrEmpty(d.hedef) || y.cocuk == null) return null;
            var h = Etkilesimli.Bul(d.hedef); if (h == null) return null;
            var f = new UnityEngine.AI.NavMeshQueryFilter { agentTypeID = Cocuk.AjanTuru, areaMask = UnityEngine.AI.NavMesh.AllAreas };
            var c = y.cocuk.transform.position;
            if (!UnityEngine.AI.NavMesh.SamplePosition(c, out var ch, 1.2f, f)) return null;
            var yak = h.Yaklasma(c, d.yaklasma); yak.y = 0f;
            if (!UnityEngine.AI.NavMesh.SamplePosition(yak, out var yh, 1.2f, f)) return null;
            var yol = new UnityEngine.AI.NavMeshPath();
            if (UnityEngine.AI.NavMesh.CalculatePath(ch.position, yh.position, f, yol) && yol.status == UnityEngine.AI.NavMeshPathStatus.PathComplete) return null;
            // yaklaşma noktası mobilyanın üstüne düşebilir (kanepe oturağı ayrı bir yol adası; S52): yolun sonu hedefin
            // çarpıştırıcısına 0,6 m'den yakınsa çocuk hedefin dibine varır, erişilebilir sayılır
            if (yol.status == UnityEngine.AI.NavMeshPathStatus.PathPartial && yol.corners.Length > 0)
            {
                var son = yol.corners[yol.corners.Length - 1];
                var kok = h.transform; while (kok.parent != null && kok.parent != y.bolumKok) kok = kok.parent; // yerleşimin kökü (kanepe → OturakYeri alt nesne)
                foreach (var col in kok.GetComponentsInChildren<Collider>())
                {
                    if (col.isTrigger || !col.enabled) continue;
                    // içbükey MeshCollider'da ClosestPoint desteklenmez (noktayı aynen döndürür, uzaklık 0 çıkar): kutusuna ölçülür (B9)
                    var en = col is MeshCollider mc && !mc.convex ? col.bounds.ClosestPoint(son) : col.ClosestPoint(son); en.y = son.y = 0f;
                    if ((en - son).sqrMagnitude <= 0.36f) return null;
                }
            }
            return Erisilemez + "çocuk '" + d.hedef + "' hedefine yürüyemez (durum " + d.kimlik + ", yol " + yol.status + ")";
        }

        /// Eşyayı yuvaya koyar (yuvanın merkezine; serbest yuvada verilen kaymayla).
        public static string Koy(string esya, string yuva, float dx = 0f, float dz = 0f)
        {
            var e = Esya(esya); if (e == null) return "eşya yok: " + esya;
            var y = YuvaBul(yuva); if (y == null) return "yuva yok: " + yuva;
            if (yuva != "cocuk" && !y.Kabul(e.kimlik)) return Erisilemez + "kabul: '" + yuva + "' yuvası '" + e.kimlik + "' eşyasını kabul etmiyor";
            var kd = KilitDenetle(e); if (kd != null) return kd;
            var od = OdaDenetle(e, y.transform.position + new Vector3(dx, 0f, dz)); if (od != null) return od;
            // dolabın/çekmecenin iç yuvası (2026-12-15): oyuncu gibi önce açar, koyar, kapatır (kapalı yer = güvende/saklı)
            Acilir kap = null;
            foreach (var a in Object.FindObjectsByType<Acilir>(FindObjectsSortMode.None)) if (a.icYuva == y) { kap = a; break; }
            if (kap != null && !kap.acik) kap.Dokun();
            Al(e);
            var p = y.transform.position + new Vector3(dx, 0.02f, dz);
            Tasi(e, p);
            typeof(SurukleEsya).GetMethod("Oturt", F).Invoke(e, new object[] { y, p, true });
            if (kap != null && !string.IsNullOrEmpty(kap.kapaliYer) && kap.acik) kap.Dokun();
            EditorApplication.QueuePlayerLoopUpdate();
            return "kondu " + esya + " → " + yuva + (kap != null ? " (kapak kapandı)" : "");
        }

        /// Çocuğa verir (oyuncunun çocuğun üstüne bırakması: tepki + ayağının dibine iniş).
        public static string Ver(string esya)
        {
            var e = Esya(esya); if (e == null) return "eşya yok: " + esya;
            int tepki = Y.CocukTepkisi(esya);
            if (tepki < 0) { EditorApplication.QueuePlayerLoopUpdate(); return "ret " + esya; }
            return Koy(esya, "cocuk") + " tepki=" + tepki;
        }

        /// Yere/yüzeye bırakır (yuvasız): yüksekliğe göre alcak/yuksek ya da altındaki serbest yuva.
        public static string Birak(string esya, float x, float y, float z)
        {
            var e = Esya(esya); if (e == null) return "eşya yok: " + esya;
            Al(e);
            Tasi(e, new Vector3(x, y, z));
            typeof(SurukleEsya).GetMethod("Yerlesti", F).Invoke(e, null);
            EditorApplication.QueuePlayerLoopUpdate();
            return "bırakıldı " + esya;
        }

        /// Eşyayı tutar gibi yerinden alır (Alindi olayı).
        public static string Kaldir(string esya)
        {
            var e = Esya(esya); if (e == null) return "eşya yok: " + esya;
            Al(e); EditorApplication.QueuePlayerLoopUpdate(); return "alındı " + esya;
        }

        static void Al(SurukleEsya e)
        {
            var b = e.Bulundugu;
            if (b != null) { b.dolu = null; typeof(SurukleEsya).GetField("bulundugu", F).SetValue(e, null); Olaylar.Yayinla(OlayTuru.Alindi, e.kimlik, b.kimlik); }
            else Olaylar.Yayinla(OlayTuru.Alindi, e.kimlik);
        }

        static void Tasi(SurukleEsya e, Vector3 p)
        {
            if (e.transform.parent != null && e.transform.parent.GetComponentInParent<SurukleEsya>() == null && e.transform.parent.GetComponentInParent<Acilir>() != null)
                e.transform.SetParent(Y.bolumKok, true);
            e.kilitli = false;
            if (e.Govde != null) { e.Govde.isKinematic = true; e.Govde.position = p; }
            e.transform.position = p;
        }

        public static string Dokun(string kimlik)
        {
            var e = Etkilesimli.Bul(kimlik); if (e == null) return "yok: " + kimlik;
            foreach (var c in e.GetComponentsInChildren<MonoBehaviour>()) if (c is ITestCozum tc) { tc.TestCoz(); EditorApplication.QueuePlayerLoopUpdate(); return "çözüldü " + kimlik; }
            if (e is IDokunulur d) { d.Dokun(); EditorApplication.QueuePlayerLoopUpdate(); return "dokunuldu " + kimlik; }
            foreach (var c in e.GetComponentsInChildren<MonoBehaviour>()) if (c is IDokunulur dd) { dd.Dokun(); EditorApplication.QueuePlayerLoopUpdate(); return "dokunuldu* " + kimlik; }
            return "dokunulamaz: " + kimlik;
        }

        /// Oyun penceresinin çözünürlüğünü ayarlar (duyarlılık denetimi: SE 750x1334, Pro Max 1290x2796, Android 1080x2400, iPad 1536x2048).
        public static string Ekran(int w, int h)
        {
            var asm = typeof(EditorWindow).Assembly;
            var sizesT = asm.GetType("UnityEditor.GameViewSizes");
            var single = typeof(ScriptableSingleton<>).MakeGenericType(sizesT).GetProperty("instance").GetValue(null);
            var grup = sizesT.GetProperty("currentGroup").GetValue(single);
            var grupT = grup.GetType();
            int adet = (int)grupT.GetMethod("GetTotalCount").Invoke(grup, null), bulunan = -1;
            string ad = "Test " + w + "x" + h;
            for (int i = 0; i < adet; i++)
            {
                var sz = grupT.GetMethod("GetGameViewSize").Invoke(grup, new object[] { i });
                if ((string)sz.GetType().GetProperty("baseText").GetValue(sz) == ad) { bulunan = i; break; }
            }
            if (bulunan < 0)
            {
                var sizeT = asm.GetType("UnityEditor.GameViewSize"); var turT = asm.GetType("UnityEditor.GameViewSizeType");
                grupT.GetMethod("AddCustomSize").Invoke(grup, new[] { System.Activator.CreateInstance(sizeT, System.Enum.Parse(turT, "FixedResolution"), w, h, ad) });
                bulunan = adet;
            }
            var gvT = asm.GetType("UnityEditor.GameView"); var gv = EditorWindow.GetWindow(gvT);
            gvT.GetMethod("SizeSelectionCallback", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.Invoke(gv, new object[] { bulunan, null });
            EditorApplication.QueuePlayerLoopUpdate();
            return "ekran " + ad;
        }

        public static string Foto(string ad)
        {
            var oa = OA;
            if (oa != null && oa.anaEkran.gameObject.activeSelf && Y.Veri != null && oa.bolumEkrani.gameObject.activeSelf) oa.anaEkran.gameObject.SetActive(false);
            ScreenCapture.CaptureScreenshot(Klasor + ad + ".png");
            EditorApplication.QueuePlayerLoopUpdate();
            return "foto " + ad;
        }

        // ---- Dünya 2/3 keçe pencere denemesi (Aşama 6, 2026-12-19): geçici tetikle pencere açılır, parmak hareketi taklit edilir.
        static GameObject popUpTetik; static string popUpOlay;
        public static string PopUpAc(string durum)
        {
            if (Y == null) return "önce SeviyeTest.Ac";
            if (popUpTetik != null) Object.Destroy(popUpTetik);
            popUpTetik = new GameObject("tmpPopUpTetik"); popUpTetik.transform.SetParent(Y.transform, false);
            var p = popUpTetik.AddComponent<PopUpTetik>(); p.olayEsya = "test"; p.BaslangicDurumu(durum);
            popUpOlay = null; Olaylar.Oldu -= PopUpDinle; Olaylar.Oldu += PopUpDinle;
            p.Dokun();
            EditorApplication.QueuePlayerLoopUpdate();
            return KecePopUp.Acik ? "açık" : "açılmadı";
        }
        static void PopUpDinle(Olay o) { if (o.esya == "test") popUpOlay = o.yer; }
        static object PopUpCagir(string ad, params object[] a)
        {
            var p = Object.FindFirstObjectByType<KecePopUp>(); if (p == null) return null;
            return typeof(KecePopUp).GetMethod(ad, F).Invoke(p, a);
        }
        /// Parmak: bas (x,y alan yerel), tekrar kare boyunca (x,y)'ye doğru sürükle, isteğe bağlı bırak.
        public static string PopUpSur(float x0, float y0, float x1, float y1, int kare, bool birak)
        {
            if (Object.FindFirstObjectByType<KecePopUp>() == null) return "pencere yok; olay=" + popUpOlay;
            var p = Object.FindFirstObjectByType<KecePopUp>();
            typeof(KecePopUp).GetField("basili", F).SetValue(p, true);
            typeof(KecePopUp).GetField("silSon", F).SetValue(p, new Vector2(x0, y0));
            PopUpCagir("YeniBasti", new Vector2(x0, y0));
            for (int i = 1; i <= kare && Object.FindFirstObjectByType<KecePopUp>() != null; i++)
            {
                var y = Vector2.Lerp(new Vector2(x0, y0), new Vector2(x1, y1), i / (float)kare);
                bool bas = (bool)typeof(KecePopUp).GetField("basili", F).GetValue(p);
                PopUpCagir("YeniKare", y, bas);
            }
            if (birak && Object.FindFirstObjectByType<KecePopUp>() != null) { typeof(KecePopUp).GetField("basili", F).SetValue(p, false); PopUpCagir("YeniBirakti", new Vector2(x1, y1)); }
            EditorApplication.QueuePlayerLoopUpdate();
            return PopUpDurum();
        }
        public static string PopUpDurum()
        {
            var p = Object.FindFirstObjectByType<KecePopUp>();
            var ayar = p != null ? typeof(KecePopUp).GetField("ayar", F).GetValue(p) as PopUpAyar : null;
            return (p == null ? "kapalı" : "açık kapaniyor=" + typeof(KecePopUp).GetField("kapaniyor", F).GetValue(p) + " ek=" + (ayar != null ? ayar.ek : "")) + " olay=" + popUpOlay;
        }

        // ---- onay sayfası kareleri (Aşama 6 Dünya 2, 2026-12-19): seviyeleri sırayla açar, ~3,5 sn sonra bölüm kamerasından
        // (ve varsa KAM 2'den) kare çeker: Kontrol/onay_<no>.png, onay_<no>_k2.png. Bitince OnaySuruyor false.
        static int[] oListe; static int oSira; static double oZaman; static bool oAcildi;
        public static bool OnaySuruyor { get; private set; }
        public static string OnayCek(params int[] liste)
        {
            if (!Application.isPlaying) return "Play değil";
            oListe = liste; oSira = 0; oAcildi = false; OnaySuruyor = true; oZaman = EditorApplication.timeSinceStartup;
            EditorApplication.update -= OnayAdim; EditorApplication.update += OnayAdim;
            return "başladı";
        }
        static void OnayAdim()
        {
            if (!EditorApplication.isPlaying || oListe == null || oSira >= oListe.Length) { EditorApplication.update -= OnayAdim; OnaySuruyor = false; return; }
            EditorApplication.QueuePlayerLoopUpdate();
            double t = EditorApplication.timeSinceStartup;
            int no = oListe[oSira];
            if (!oAcildi) { if (t - oZaman < 0.5) return; try { Ac(no); } catch (System.Exception e) { Debug.LogException(e); } oAcildi = true; oZaman = t; return; }
            if (t - oZaman < 3.8) return;
            if (KecePopUp.Acik) KecePopUp.Temizle();
            KartCek("onay_" + no, false, 20f, 1.1f, false);
            var v = Y != null ? Y.Veri : null;
            if (v != null && v.kamera2Yeri != Vector3.zero)
            {
                var oa = OA; var g = new GameObject("tmpOnayKam"); var k = g.AddComponent<Camera>(); k.CopyFrom(oa.dunyaKamera);
                k.transform.position = v.kamera2Yeri; k.transform.LookAt(v.kamera2Odak);
                var perde = GameObject.Find("Manzara_Sag"); // açık hava odasında yan manzara resmi yan odanın önüne düşer (oyunda KameraDegistirici gizler)
                if (perde != null) perde.SetActive(false);
                var rt = new RenderTexture(768, 576, 24) { antiAliasing = 4 }; k.targetTexture = rt; k.aspect = 768f / 576f; k.Render();
                if (perde != null) perde.SetActive(true);
                RenderTexture.active = rt; var tx = new Texture2D(768, 576, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 768, 576), 0, 0); tx.Apply(); RenderTexture.active = null;
                k.targetTexture = null; rt.Release(); Object.DestroyImmediate(g);
                System.IO.File.WriteAllBytes(Klasor + "onay_" + no + "_k2.png", tx.EncodeToPNG());
            }
            oSira++; oAcildi = false; oZaman = t;
        }

        public static string Ilerlet() { EditorApplication.QueuePlayerLoopUpdate(); return Durum(); }

        // ---------------- otomatik gerileme testi (2026-12-14) ----------------
        // Her seviyeyi açar, her durumda ipucu adımlarını (asıl çözüm) uygular; bitiş panosu = geçti, kaza / süre aşımı / hata = kaldı.
        // Sonuç Kontrol/regresyon.txt'ye yazılır. Play'de: SeviyeTest.Regresyon(1, 40).
        static int rNo, rSon, rHata; static double rBas, rAdimZamani, rDurumZamani; static string rDurum; static int rAdim, rDeneme;
        static System.Text.StringBuilder rRapor;
        public static bool RegresyonSuruyor { get; private set; }
        public static string RegresyonRaporu => rRapor == null ? "" : rRapor.ToString();

        static int[] rListe; static int rSira; static bool rBekliyor;
        /// Yalnız verilen seviyeler (ör. kalanları yeniden denemek için).
        public static string Regresyon(params int[] liste)
        {
            rListe = liste; rSira = 0; rErken = false;
            return Regresyon(liste[0], liste[0], true);
        }

        public static string Regresyon(int bas, int son) { rListe = null; rErken = false; return Regresyon(bas, son, true); }

        /// Erken adım senaryosu (kullanıcı kararı 1, 2026-12-20): seviye açılınca ileriki durumların ipucu adımlarından ilk durumla
        /// ilgisiz olanlar (ilk durumun hiçbir geçişinde/hedefinde geçmeyen eşya ve yer) sırası gelmeden yapılır; sonra normal çözüm
        /// sürer. Beklenen: sırası gelen adım yapılmış sayılır, akış takılmaz, kaza olmaz (GEÇTİ). Raporda "[erken]" satırları.
        public static string RegresyonErken(params int[] liste) { var r = Regresyon(liste); rErken = true; return r; }
        static bool rErken, rErkenYapildi;

        static void ErkenAdimlar()
        {
            var y = Y; var v = y != null ? y.Veri : null; if (v == null) return;
            var ilk = v.DurumBul(v.ilkDurum); if (ilk == null) return;
            var ilgili = new System.Collections.Generic.HashSet<string> { "cocuk" };
            if (!string.IsNullOrEmpty(ilk.hedef)) ilgili.Add(ilk.hedef);
            foreach (var g in ilk.gecisler) { if (!string.IsNullOrEmpty(g.esya)) ilgili.Add(g.esya); if (!string.IsNullOrEmpty(g.yer)) ilgili.Add(g.yer); }
            foreach (var ia in Adimlar(ilk)) { foreach (var e in (ia.esya ?? "").Split('|')) if (e != "") ilgili.Add(e); if (!string.IsNullOrEmpty(ia.yer)) ilgili.Add(ia.yer); }
            int n = 0;
            foreach (var d in v.durumlar)
            {
                if (d == ilk) continue;
                foreach (var a in Adimlar(d))
                {
                    string esya = (a.esya ?? "").Split('|')[0];
                    if (esya == "" || ilgili.Contains(esya) || (!string.IsNullOrEmpty(a.yer) && ilgili.Contains(a.yer))) continue;
                    if (y.AdimTamam(a)) continue;
                    string sonuc;
                    try
                    {
                        if (string.IsNullOrEmpty(a.yer)) sonuc = Dokun(esya);
                        else if (YuvaBul(a.yer) != null) sonuc = Koy(esya, a.yer);
                        else continue;
                    }
                    catch (System.Exception e) { sonuc = "istisna " + e.Message; }
                    rRapor.AppendLine($"   {rNo:00} [erken {d.kimlik}] {esya}→{a.yer}: {sonuc} tamam={y.AdimTamam(a)}");
                    n++;
                }
            }
            if (n == 0) rRapor.AppendLine($"   {rNo:00} [erken] uygun adım yok");
        }

        static IpucuAdim[] Adimlar(Durum d) => d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0 ? d.ipucuAdimlari
            : (!string.IsNullOrEmpty(d.ipucuEsya) ? new[] { new IpucuAdim(d.ipucuEsya, d.ipucuYer) } : new IpucuAdim[0]);

        static string Regresyon(int bas, int son, bool _)
        {
            if (!Application.isPlaying) return "Play değil";
            Application.runInBackground = true;
            rNo = bas; rSon = son; rRapor = new System.Text.StringBuilder(); RegresyonSuruyor = true; rIpucuHataTop = 0; rDokunusHataTop = 0;
            Application.logMessageReceived -= HataSay; Application.logMessageReceived += HataSay;
            EditorApplication.update -= RegAdim; EditorApplication.update += RegAdim;
            rHazir = false; rMenuZamani = 0; rBekliyor = true;
            return "başladı";
        }

        static void HataSay(string m, string st, LogType t) { if (t == LogType.Exception || t == LogType.Error) { if (m.Contains("immutable folder")) return; rHata++; if (rRapor != null) rRapor.AppendLine("   ! " + m.Split('\n')[0]); } }

        // oyun açılışı (stüdyo videosu → ana menü) bitmeden seviye açılmaz: açılışın sonunda ana menü kendi odasını kurup
        // açık seviyenin üstüne yazıyordu (2026-12-15: Seviye 2 bu yüzden 40'ın odasında takılıyordu)
        static bool rHazir; static double rMenuZamani;
        static bool AcilisBitti(double t)
        {
            if (rHazir) return true;
            var oa = OA;
            if (oa == null || Object.FindFirstObjectByType<StudyoAcilisi>() != null || !oa.anaEkran.gameObject.activeSelf) { rMenuZamani = 0; return false; }
            if (rMenuZamani == 0) rMenuZamani = t;
            if (t - rMenuZamani < 1.6) return false; // menünün kendiliğinden açtığı panolar (takvim) da gelsin
            rHazir = true; return true;
        }

        static void SeviyeyiBaslat()
        {
            rHata = 0; rDurum = null; rAdim = 0; rDeneme = 0; rErkenYapildi = false;
            rIpucuHata = 0; rYapilan = null; rBekleDurum = null; rDokunusHata = 0;
            rBas = EditorApplication.timeSinceStartup; rAdimZamani = rBas + 1.0;
            try { Ac(rNo); } catch (System.Exception e) { rRapor.AppendLine($"{rNo:00} AÇILMADI {e.Message}"); Sonraki(); }
        }

        static void Sonraki()
        {
            if (rListe != null) { rSira++; if (rSira < rListe.Length) { rNo = rListe[rSira]; rSon = rNo; } else rNo = int.MaxValue; }
            else rNo++;
            if (rNo > rSon)
            {
                RegresyonSuruyor = false;
                EditorApplication.update -= RegAdim; Application.logMessageReceived -= HataSay;
                rRapor.Insert(0, $"İPUCU DENETİMİ: toplam ipucuHata={rIpucuHataTop}\nDOKUNUŞ DENETİMİ: toplam dokunusHata={rDokunusHataTop}\n");
                System.IO.File.WriteAllText(Klasor + "regresyon.txt", rRapor.ToString());
                return;
            }
            SeviyeyiBaslat();
        }

        static void Bitir(string sonuc)
        {
            var y = Y;
            rRapor.AppendLine($"{rNo:00} {(y != null && y.Veri != null ? y.Veri.name : "?")} {sonuc} hata={rHata} ipucuHata={rIpucuHata} dokunusHata={rDokunusHata} sure={EditorApplication.timeSinceStartup - rBas:F0}s");
            rIpucuHataTop += rIpucuHata; rDokunusHataTop += rDokunusHata;
            Sonraki();
        }

        static void RegAdim()
        {
            if (!EditorApplication.isPlaying) { EditorApplication.update -= RegAdim; RegresyonSuruyor = false; return; }
            EditorApplication.QueuePlayerLoopUpdate();
            double t = EditorApplication.timeSinceStartup;
            if (rBekliyor) { if (!AcilisBitti(t)) return; rBekliyor = false; SeviyeyiBaslat(); return; }
            if (t < rAdimZamani) return;
            rAdimZamani = t + 0.7;
            var y = Y; var oa = OA; if (y == null || oa == null) return;
            if (oa.bitisEkrani.gameObject.activeSelf) { Bitir("GEÇTİ"); return; }
            if (oa.kazaEkrani.gameObject.activeSelf) { Bitir("KAZA «" + (oa.kazaYazisi != null ? oa.kazaYazisi.text : "") + "»"); return; }
            if (t - rBas > 75) { Bitir("SÜRE AŞIMI durum=" + rDurum); return; }
            if (oa.duraklatEkrani != null && oa.duraklatEkrani.gameObject.activeSelf)
                typeof(OyunAkisi).GetMethod("DevamEt", F).Invoke(oa, null);
            // keçe mekanik penceresi (kadran, silme, vana…): oyuncunun işini yapılmış say (2026-12-16: Seviye 15 yüz silme bekliyordu)
            if (KecePopUp.Acik)
            {
                var kp = typeof(KecePopUp).GetField("etkin", F | BindingFlags.Static).GetValue(null);
                typeof(KecePopUp).GetMethod("Basardi", F).Invoke(kp, null);
                rRapor.AppendLine($"   {rNo:00} [pencere] başarıldı");
                return;
            }
            // kayıt izleme açık kalır (2026-12-16: kendiliğinden kapanmıyor): oyuncu gibi CANLI'ya basılır
            var kayit = Object.FindFirstObjectByType<KayitGeriSar>();
            if (kayit != null && kayit.Oynuyor) { kayit.TestCoz(); rRapor.AppendLine($"   {rNo:00} [kayit] canlıya dönüldü"); return; }
            bool aktif = (bool)typeof(BolumYoneticisi).GetField("aktif", F).GetValue(y);
            // plan anı (Revize 4b): oyuncu gibi dokunarak geçilir (atlama yolu da sınanır, süre kısalır)
            if (!aktif && (bool)typeof(OyunAkisi).GetField("planSuruyor", F).GetValue(oa)) { typeof(OyunAkisi).GetMethod("PlanAtla", F).Invoke(oa, null); return; }
            if (!aktif) return;
            var d = typeof(BolumYoneticisi).GetField("durum", F).GetValue(y) as Durum;
            if (d == null) return;
            if (rErken && !rErkenYapildi) { rErkenYapildi = true; ErkenAdimlar(); return; }
            if (d.kimlik != rDurum)
            {
                rDurum = d.kimlik; rAdim = 0; rDeneme = 0; rDurumZamani = t;
                var yol = CocukYoluDenetle(d); // çocuk bu durumun hedefine yürüyebiliyor mu (A3b)
                if (yol != null) { rRapor.AppendLine($"   {rNo:00} [{d.kimlik}] {yol}"); Bitir("KALDI erişim: " + yol.Substring(Erisilemez.Length)); return; }
            }
            var adimlar = d.ipucuAdimlari != null && d.ipucuAdimlari.Length > 0 ? d.ipucuAdimlari
                : (!string.IsNullOrEmpty(d.ipucuEsya) ? new[] { new IpucuAdim(d.ipucuEsya, d.ipucuYer) } : null);
            if (adimlar == null) return; // bekleme durumu (süre, arama)
            while (rAdim < adimlar.Length && y.AdimTamam(adimlar[rAdim])) rAdim++; // yapılmış adım yinelenmez (Seviye 31: saksıyı yeniden kaldırıyordu)
            IpucuDenetle(y, d, adimlar, t);
            if (rAdim >= adimlar.Length)
            {
                if (t - rDurumZamani > 14 && rDeneme < 1) { rDeneme++; rAdim = 0; rDurumZamani = t; } // durum değişmediyse bir kez daha
                return;
            }
            var a = adimlar[rAdim++];
            string esya = (a.esya ?? "").Split('|')[0];
            foreach (var alt in (a.esya ?? "").Split('|'))
                if (!string.IsNullOrEmpty(a.yer) && !y.AdimTamam(new IpucuAdim(alt, a.yer))) { esya = alt; break; }
            if (string.IsNullOrEmpty(a.yer) && Etkilesimli.Bul(esya) is AkisKonisi ak) AracAraDenetle(y, d, ak);
            string sonuc;
            try
            {
                if (string.IsNullOrEmpty(a.yer) && Etkilesimli.Bul(esya) is Acilir kp && !kp.acik && kp.icYuva != null && kp.icYuva.dolu != null)
                    sonuc = "zaten kapalı " + esya; // eşyayı koyarken kapatıldı (Koy)
                else if (string.IsNullOrEmpty(a.yer) && Esya(esya) is SurukleEsya kke && KilitDenetle(kke) is string kb && kb.StartsWith(Bekle))
                    sonuc = kb; // kapalı kaptaki eşyaya dokunmadan önce oyuncu gibi kabı açar (gece denetimi 2026-12-27, S69 koli bandı dolapta)
                else if (string.IsNullOrEmpty(a.yer)) { DokunusDenetle(d, esya); sonuc = Dokun(esya); if (sonuc.StartsWith("dokunulamaz") && Esya(esya) != null) sonuc = Kaldir(esya); }
                else if (a.yer == "cocuk") sonuc = Koy(esya, "cocuk");
                // sürükle-kes (2026-12-28): adım "makas → kesilecek nesne"; çözücü makası kesim penceresiyle bitirir (TestCoz)
                else if (Etkilesimli.Bul(esya) is Etkilesimli ke && ke.GetComponentInChildren<PopUpTetik>() is PopUpTetik kpt && kpt.mod == PopUpModu.Kes && kpt.kesHedef == a.yer) sonuc = Dokun(esya);
                else if (YuvaBul(a.yer) != null) sonuc = Koy(esya, a.yer);
                else { sonuc = Dokun(esya); if (Etkilesimli.Bul(a.yer) != null) sonuc += " / " + Dokun(a.yer); }
            }
            catch (System.Exception e) { sonuc = "istisna " + e.Message; }
            rRapor.AppendLine($"   {rNo:00} [{d.kimlik}] {esya}→{a.yer}: {sonuc}");
            if (sonuc.StartsWith(Bekle)) { rAdim--; return; } // kap açılıyor: aynı adım bir sonraki turda
            rYapilan = a; rYapilanDurum = d.kimlik; rYapilanZaman = t;
            if (sonuc.StartsWith(Erisilemez)) { Bitir("KALDI erişim: " + sonuc.Substring(Erisilemez.Length)); return; }
        }

        // ---------------- gerçek dokunuş denetimi (TestFlight 1.0.0 (34), 2026-12-27) ----------------
        // Seviye 29: yeni sebilin arkası kameraya dönüktü, oyuncu musluğa basamıyordu; regresyon yine GEÇTİ diyordu, çünkü çözücü
        // dokunma adımını eşyanın metoduyla (TestCoz/Dokun) doğrudan çağırıyor, eşyanın ekranda parmakla erişilebilir olup olmadığını
        // hiç sınamıyordu. Artık dokunmadan önce çözücünün çağıracağı bileşenin çarpıştırıcısı oyun kamerasından ekrana izdüşürülür ve
        // oyuncunun basışıyla AYNI hedef seçimi (Dokunma.HedefBul: ışın, karanlık, küçük hedef, parmak mıknatısı) koşulur. Hiçbir
        // noktadan o bileşene ulaşılamıyorsa "DOKUNUŞ" satırı ve dokunusHata sayacı (rapor başında toplam).
        static int rDokunusHata, rDokunusHataTop;
        static Component CozumBileseni(Etkilesimli e)
        {
            // içindeki başka eşyanın bileşeni sayılmaz (S16: çekmecenin içindeki koli bandının penceresi çekmece sanılıyordu)
            foreach (var c in e.GetComponentsInChildren<MonoBehaviour>()) if (c is ITestCozum && c.GetComponentInParent<Etkilesimli>() == e) return c;
            if (e is IDokunulur) return e;
            foreach (var c in e.GetComponentsInChildren<MonoBehaviour>()) if (c is IDokunulur && c.GetComponentInParent<Etkilesimli>() == e) return c;
            return null;
        }
        static void DokunusDenetle(Durum d, string kimlik)
        {
            var e = Etkilesimli.Bul(kimlik); if (e == null) return;
            var hedef = CozumBileseni(e);
            if (hedef == null || !(hedef is IDokunulur || hedef is ISuruklenir)) return; // pencere/yakalayıcı gibi başka yolla kullanılanlar sınanmaz
            var dk = Object.FindFirstObjectByType<Dokunma>(); if (dk == null || dk.dunyaKamera == null) return;
            if (ParmakNoktasi(dk, e, hedef, out _, out _, out int denenen)) return;
            // kamera o an çocuğu izliyor olabilir: oyuncu gibi kamerayı eşyaya çevirip bir kez daha denenir (aynı karede geri alınır)
            var kt = dk.dunyaKamera.transform; var eski = kt.rotation;
            kt.LookAt(hedef.GetComponentInChildren<Collider>() is Collider hc ? hc.bounds.center : hedef.transform.position);
            bool cevrilince = ParmakNoktasi(dk, e, hedef, out _, out _, out int denenen2);
            kt.rotation = eski;
            if (cevrilince) return;
            denenen += denenen2;
            // iki kameralı bölüm (yan oda, KAM 2; gece denetimi 2026-12-27): oyuncu öbür kameraya geçip basar; öbür kameradan da denenir
            var kd = KameraDegistirici.Etkin;
            if (kd != null)
            {
                var esle = typeof(KameraDegistirici).GetMethod("KameraEsle", F);
                kd.Gec(); esle?.Invoke(kd, null);
                var eski2 = kt.rotation;
                bool ikinci = ParmakNoktasi(dk, e, hedef, out _, out _, out int denenen3);
                if (!ikinci) { kt.LookAt(hedef.GetComponentInChildren<Collider>() is Collider hc2 ? hc2.bounds.center : hedef.transform.position); ikinci = ParmakNoktasi(dk, e, hedef, out _, out _, out int d4); denenen3 += d4; }
                kt.rotation = eski2;
                kd.Gec(); esle?.Invoke(kd, null);
                if (ikinci) return;
                denenen += denenen3;
            }
            // önünü taşınır bir eşya örtüyorsa (ör. S40 fener yastığın altında: "yastığın altındaki fener") oyuncu onu kenara çeker:
            // örten taşınır eşyaların çarpıştırıcıları bir an kapatılıp yeniden denenir
            {
                var hc3 = hedef.GetComponentInChildren<Collider>(); var orten = new System.Collections.Generic.List<Collider>();
                if (hc3 != null)
                    foreach (var h in Physics.RaycastAll(dk.dunyaKamera.transform.position, (hc3.bounds.center - dk.dunyaKamera.transform.position).normalized, 100f, dk.dunyaKatmani, QueryTriggerInteraction.Collide))
                        if (h.collider.GetComponentInParent<SurukleEsya>() is SurukleEsya oe && oe != e && !oe.kilitli && oe.GetComponentInParent<Etkilesimli>() != e)
                            foreach (var oc in oe.GetComponentsInChildren<Collider>()) if (oc.enabled && !orten.Contains(oc)) orten.Add(oc);
                if (orten.Count > 0)
                {
                    foreach (var oc in orten) oc.enabled = false;
                    bool kenar = ParmakNoktasi(dk, e, hedef, out _, out _, out int d5);
                    foreach (var oc in orten) oc.enabled = true;
                    if (kenar) return;
                    denenen += d5;
                }
            }
            rDokunusHata++;
            rRapor.AppendLine($"   {rNo:00} DOKUNUŞ [{d.kimlik}] {kimlik}: oyun kamerasından {dk.dunyaKamera.transform.position.ToString("F2")} parmak {hedef.name} ({hedef.GetType().Name}) bileşenine ulaşamıyor ({denenen} ekran noktası denendi)");
        }
        /// Hedef bileşenin çarpıştırıcılarından ekrana izdüşen noktalar sırayla denenir; oyuncunun basışı (HedefBul) o bileşeni seçiyorsa nokta döner.
        static bool ParmakNoktasi(Dokunma dk, Etkilesimli e, Component hedef, out Vector2 nokta, out IDokunulur secilen, out int denenen)
        {
            nokta = default; secilen = null; denenen = 0;
            var kam = dk.dunyaKamera;
            var cs = hedef.GetComponentsInChildren<Collider>(); if (cs.Length == 0) cs = e.GetComponentsInChildren<Collider>();
            foreach (var c in cs)
            {
                if (!c.enabled || !c.gameObject.activeInHierarchy) continue;
                var b = c.bounds;
                for (int i = 0; i < 9; i++)
                {
                    var o = i == 0 ? Vector3.zero : Vector3.Scale(b.extents * 0.6f, new Vector3((i & 1) != 0 ? 1 : -1, (i & 2) != 0 ? 1 : -1, (i & 4) != 0 ? 1 : -1));
                    var sp = kam.WorldToScreenPoint(b.center + o);
                    if (sp.z <= 0f || sp.x < 0f || sp.y < 0f || sp.x > Screen.width || sp.y > Screen.height) continue;
                    denenen++;
                    dk.HedefBul(sp, out var s, out var dd);
                    if (Ulasir(hedef, e, s, dd)) { nokta = sp; secilen = dd; return true; }
                }
            }
            return false;
        }
        /// Gerçek dokunuş (2026-12-27): eşyaya oyuncu gibi ekrandan basılır; parmağın seçtiği hedefin Dokun'u çağrılır (bırakış gibi).
        public static string GercekDokun(string kimlik)
        {
            var e = Etkilesimli.Bul(kimlik); if (e == null) return "yok: " + kimlik;
            var hedef = CozumBileseni(e); if (hedef == null) return "dokunulamaz: " + kimlik;
            var dk = Object.FindFirstObjectByType<Dokunma>(); if (dk == null || dk.dunyaKamera == null) return "Dokunma yok";
            if (!ParmakNoktasi(dk, e, hedef, out var n, out var secilen, out int denenen)) return $"ULAŞILAMIYOR {kimlik} ({denenen} nokta, kamera {dk.dunyaKamera.transform.position.ToString("F2")})";
            if (secilen == null) return $"sürüklenir eşya parmakta: {kimlik} @ {n}";
            secilen.Dokun(); EditorApplication.QueuePlayerLoopUpdate();
            return $"gerçek dokunuş {kimlik} @ ekran {n.ToString("F0")} → {((Component)secilen).name}";
        }
        static bool Ulasir(Component hedef, Etkilesimli e, ISuruklenir s, IDokunulur dd)
        {
            var dc = dd as Component;
            if (dd is Kumanda ku && ku.KapakTetik == hedef) return s == null || (s is Component ks && ks.gameObject == ku.gameObject); // robota dokunuş kapalı pil kapağının penceresini açar (Kumanda.Dokun)
            if (dc != null && (dc == hedef || dc.gameObject == hedef.gameObject))
                return s == null || !s.Suruklenebilir || (s is Component sc && sc.gameObject == dc.gameObject); // başka eşya tutulursa dokunuş düşer
            return dc == null && s is Component sk && s.Suruklenebilir && hedef is ISuruklenir && sk.GetComponentInParent<Etkilesimli>() == e;
        }

        // ---------------- ipucu denetimi (2026-12-26, kullanıcı bildirimi: yapılmış adımın ipucu yeniden gösteriliyordu) ----------------
        // Her turda gerçek ipucu yolu (BolumYoneticisi.IpucuVer) çağrılır: (1) gösterilen adım yapılmamış olmalı ve yazısı o adımın
        // yazısı olmalı; (2) uygulanan adım ~1,5 sn sonra (durum değişmediyse) yapılmış sayılmalı; (3) bütün adımlar yapılıp durum
        // sürüyorsa ipucu "bekle" demeli (-1), yapılmış adımı göstermemeli. Her ihlal "İPUCU" satırı ve ipucuHata sayacı.
        static int rIpucuHata, rIpucuHataTop; static IpucuAdim rYapilan; static string rYapilanDurum, rBekleDurum; static double rYapilanZaman;
        static void IpucuHata(string m) { rIpucuHata++; rRapor.AppendLine($"   {rNo:00} İPUCU {m}"); }

        // Nişan aleti ara durumları (2026-12-27, TestFlight 32, Seviye 27: top daldan düşünce ipucu "bekle" dedi, oyuncu kaybetti).
        // Çözücü aleti tek hamlede (TestCoz) bitirdiği için ara durum hiç görülmüyordu. Artık önce oyuncunun yapacağı ara hamleler
        // taklit edilir: (1) alete basmak ("calisti"), (2) zincirli hedeflerde yalnız ilk hedefi vurmak. Durum sürüyorsa ipucu
        // "bekle" dememeli (kalan adım var); derse ipucuHata.
        static bool DurumAyni(BolumYoneticisi y, Durum d) => y.Aktif && typeof(BolumYoneticisi).GetField("durum", F).GetValue(y) == d;
        static void AracAraDenetle(BolumYoneticisi y, Durum d, AkisKonisi ak)
        {
            Olaylar.Yayinla(OlayTuru.Dokunuldu, ak.kimlik, "calisti");
            if (DurumAyni(y, d) && y.IpucuSiradakiIndeks() == -1) IpucuHata($"[{d.kimlik}] alet ({ak.kimlik}) yalnız çalıştırıldı, ipucu 'bekle' dedi");
            AkisHedefi ilk = null;
            foreach (var h in AkisHedefi.Hepsi) if (h != null && h.etkin && !h.bitti && !h.tuzak && (ak.suModu ? h.su : h.hava)) { ilk = h; break; }
            if (ilk == null || string.IsNullOrEmpty(ilk.sonraki)) return; // tek hedef: ara durum yok
            ilk.Biriktir(ilk.sure + 0.01f);
            if (!DurumAyni(y, d)) return;
            if (y.IpucuSiradakiIndeks() == -1) IpucuHata($"[{d.kimlik}] zincirin ilk hedefi ({ilk.name}) vuruldu, kalan hedef varken ipucu 'bekle' dedi");
            else rRapor.AppendLine($"   {rNo:00} [{d.kimlik}] ara: {ilk.name} vuruldu, ipucu kalan adımı gösteriyor");
        }

        static void IpucuDenetle(BolumYoneticisi y, Durum d, IpucuAdim[] adimlar, double t)
        {
            if (rYapilan != null && t - rYapilanZaman >= 1.5)
            {
                if (rYapilanDurum == d.kimlik && !y.AdimTamam(rYapilan))
                {
                    // geçişi nesnenin belli bir durumunu bekleyen dokunma adımı: çok dokunuşlu (Sv38 saati 7→8→9) ya da anlık tepki
                    // (D2-73 müzik kutusu "kuruldu", gizli bitiş) bir dokunuşla kalıcı "yapıldı" olmaz, ipucu yine onu gösterir; hata değil
                    bool sayac = false;
                    if (string.IsNullOrEmpty(rYapilan.yer)) foreach (var g in d.gecisler) if (g.olay == OlayTuru.Dokunuldu && g.sonuc != Sonuc.Kaza && g.esya == rYapilan.esya && !string.IsNullOrEmpty(g.yer)) sayac = true;
                    if (sayac) rRapor.AppendLine($"   {rNo:00} [{d.kimlik}] ipucu: dokunma adımı sürüyor ({rYapilan.esya})");
                    else IpucuHata($"[{d.kimlik}] adım yapıldı ama tamam sayılmıyor: {rYapilan.esya}→{rYapilan.yer}");
                }
                rYapilan = null;
            }
            int i = y.IpucuSiradakiIndeks();
            bool verildi;
            try { verildi = y.IpucuVer(); } catch (System.Exception e) { IpucuHata($"[{d.kimlik}] IpucuVer istisna {e.Message}"); return; }
            if (i == -2) return;
            if (i == -1)
            {
                if (rAdim < adimlar.Length) IpucuHata($"[{d.kimlik}] ipucu 'bekle' dedi ama {adimlar[rAdim].esya}→{adimlar[rAdim].yer} yapılmamış");
                else if (verildi) IpucuHata($"[{d.kimlik}] hepsi yapılmışken ipucu yine adım gösterdi");
                else if (rBekleDurum != d.kimlik) { rBekleDurum = d.kimlik; rRapor.AppendLine($"   {rNo:00} [{d.kimlik}] ipucu bekle: «{y.IpucuYazisi}»"); }
                return;
            }
            var a = adimlar[i];
            if (y.AdimTamam(a)) { IpucuHata($"[{d.kimlik}] ipucu yapılmış adımı gösteriyor: {a.esya}→{a.yer}"); return; }
            var bek = a.yazi != null && !string.IsNullOrEmpty(a.yazi.turkce) ? a.yazi.ToString() : null;
            if (bek != null && y.IpucuYazisi != bek) IpucuHata($"[{d.kimlik}] ipucu yazısı adımın yazısı değil: «{y.IpucuYazisi}»");
            if (i != rAdim && rAdim < adimlar.Length) rRapor.AppendLine($"   {rNo:00} [{d.kimlik}] ipucu adım {i} (çözücü {rAdim})");
        }
    }
}
