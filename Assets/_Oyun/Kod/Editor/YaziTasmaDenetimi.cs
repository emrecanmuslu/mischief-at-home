using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Yaramaz.Editor
{
    /// <summary>
    /// 11 dilde arayüz yazısı taşması taraması (2026-12-22). Kural: arayüzde hiçbir yazı kart/panel dışına taşmaz.
    /// Play modunda (oyun ana menüdeyken) çağrılır: YaziTasmaDenetimi.Baslat(). EditorApplication.update ile kare kare ilerler:
    /// her dil için Dil.Ayarla(kod) → 3 kare bekle → tara (bir karede bir dil). Bitince Loglar/YaziTasmasi.txt yazılır, dil başa döner.
    /// Tarama:
    ///  1) Sahne: ekran tuvalindeki bütün TMP yazıları (DontDestroyOnLoad ve etkin olmayanlar dahil; etkin olmayan dallar ölçüm
    ///     süresince aynı karede açılıp kapatılır, RectTransform'lar geri konur).
    ///  2) Dinamik: bölüm verisinden gelen metinler (görev/plan kartı, bitiş, fatura, kaza panosu, ipucu balonu, eşya adı, yükleme cümlesi)
    ///     o dildeki en uzun 5 metinle, oyunun kendi boyutlama koduyla (yansıma) ölçülür; sonra eski metin ve boyut geri konur.
    /// Ölçütler: a = yazı kendi kutusunun dışına taşıyor ya da kesilmiş (üç nokta/kırpma), b = yazı en yakın kart/panelin (Kece ya da
    /// Image'lı ata) dışına taşıyor, c = otomatik boyut en küçük puntoya dayandı, yine sığmıyor. Eşik 2 birim (kök tuval birimi ≈ referans px).
    /// </summary>
    public static class YaziTasmaDenetimi
    {
        const float Esik = 2f;
        const int BekleKare = 3, EnUzun = 5;
        const double DilZamanAsimi = 6.0; // kare ilerlemezse (editör duraklatılmış vb.) bu kadar saniye sonra yine taranır
        const string RaporAdi = "YaziTasmasi.txt";
        const BindingFlags OzelI = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        const BindingFlags OzelS = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        public static bool Suruyor { get; private set; }
        public static string Ozet { get; private set; } = "";
        public static string Durum { get; private set; } = "";

        // ---------------- durum ----------------
        class Bulgu { public string dil, yol, metin, olcut, kaynak, grup, ek; public float px; }
        class DilSayim
        {
            public int taranan, dinamik, bos, saydam, ekranDisi, olculemedi, dunya3B, dunyaTuval, kapali;
            public readonly List<string> notlar = new();
            public readonly List<string> olculemeyen = new();
        }

        static readonly List<Bulgu> bulgular = new();
        static readonly List<string> hatalar = new();
        static readonly Dictionary<string, DilSayim> sayimlar = new();
        static Dictionary<string, List<(string anahtar, string metin)>> tablo;
        static string baslangicDil;
        static int dilSira, evre, hedefKare;
        static double evreZamani;

        // ---------------- anahtar türleri (Arayuz.csv) ----------------
        const string Sv = @"(d\d+_\d+|sv\d+|yn\d+[a-z]*|ruj|kavanoz)";
        static readonly Regex ReGorev = new(@"^" + Sv + @"\.gorev$");
        static readonly Regex RePlan = new(@"^(" + Sv + @"\.plan(\..+)?|plan\..+)$");
        static readonly Regex ReBitis = new(@"^(" + Sv + @"\.bitis(\..+)?|bitis\.(?!(baslik|bonus|final|devam|hasar|temiz|bedel|bedelGenel|bedelKaranlik|bolumTamam|bonusIpucu)$).+)$");
        static readonly Regex ReFatura = new(@"^bitis\.(bedel|bedelGenel|bedelKaranlik|hasar|temiz)$");
        static readonly Regex ReKaza = new(@"^(" + Sv + @"\.kaza(\..+)?|kaza\.(?!(album|atla|baslik|bedavaIpucu|paylas|tekrar|yeni)$).+)$");
        static readonly Regex ReIpucu = new(@"^(" + Sv + @"\.ipucu(\..+)?|ipucu\..+)$");
        static readonly Regex ReEsya = new(@"^esya\..+$");
        static readonly Regex ReYukleme = new(@"^yukleme\.c\d+$");
        static readonly Regex YerTutucu = new(@"\{\d+(:[^}]*)?\}");
        static readonly Regex Etiket = new(@"<[^>]+>");

        // ---------------- giriş ----------------
        [MenuItem("Yaramaz/Denetim/Yazı taşması (11 dil, Play'de)")]
        static void Menu() => Debug.Log("[YaziTasmaDenetimi] " + Baslat());

        /// Play modunda, oyun ana menüdeyken çağrılır. Hemen döner; tarama kare kare sürer (Suruyor / Durum / Ozet).
        public static string Baslat()
        {
            if (Suruyor) return "zaten sürüyor: " + Durum;
            if (!EditorApplication.isPlaying) return "Play modunda değil: önce Play'e gir (oyun ana menüdeyken), sonra yeniden çağır";
            bulgular.Clear(); hatalar.Clear(); sayimlar.Clear();
            try { tablo = TabloOku(); }
            catch (Exception e) { tablo = new(); hatalar.Add("Arayuz.csv okunamadı: " + e.Message); }
            baslangicDil = Dil.Kod;
            dilSira = 0; evre = 0; Suruyor = true; Ozet = "sürüyor";
            Durum = $"0/{Dil.Diller.Length}";
            Application.runInBackground = true;
            EditorApplication.update -= Adim; EditorApplication.update += Adim;
            var oa = Object.FindFirstObjectByType<OyunAkisi>(FindObjectsInactive.Include);
            string uyari = oa != null && oa.anaEkran != null && !oa.anaEkran.gameObject.activeInHierarchy ? " (uyarı: ana menü açık görünmüyor)" : "";
            return $"başladı: {Dil.Diller.Length} dil, başlangıç dili {baslangicDil}{uyari}";
        }

        /// Taramayı yarıda keser (dil başa döner, o ana dek bulunanlar yazılır).
        public static string Durdur()
        {
            if (!Suruyor) return "sürmüyor";
            Bitir("elle durduruldu");
            return Ozet;
        }

        static void Adim()
        {
            if (!Suruyor) { EditorApplication.update -= Adim; return; }
            if (!EditorApplication.isPlaying) { Bitir("Play kapandı"); return; }
            EditorApplication.QueuePlayerLoopUpdate();
            string kod = Dil.Diller[dilSira];
            if (evre == 0)
            {
                try { Dil.Ayarla(kod); }
                catch (Exception e) { Hata(kod, "Dil.Ayarla", e); }
                hedefKare = Time.frameCount + BekleKare; evreZamani = EditorApplication.timeSinceStartup; evre = 1;
                Durum = $"{dilSira + 1}/{Dil.Diller.Length} {kod}: dil değişti, bekleniyor";
                return;
            }
            if (Time.frameCount < hedefKare && EditorApplication.timeSinceStartup - evreZamani < DilZamanAsimi) return;
            var s = new DilSayim(); sayimlar[kod] = s;
            if (Dil.Kod != kod) s.notlar.Add($"Dil.Kod '{Dil.Kod}' (istenen '{kod}'): dil değişmedi");
            if (Time.frameCount < hedefKare) s.notlar.Add("kare ilerlemedi (editör duraklatılmış olabilir): beklemeden tarandı");
            try { SahneTara(kod, s); } catch (Exception e) { Hata(kod, "sahne taraması", e); }
            try { DinamikTara(kod, s); } catch (Exception e) { Hata(kod, "dinamik tarama", e); }
            dilSira++; evre = 0;
            Durum = $"{dilSira}/{Dil.Diller.Length} bitti";
            if (dilSira >= Dil.Diller.Length) Bitir(null);
        }

        static void Bitir(string kesinti)
        {
            EditorApplication.update -= Adim;
            if (!Suruyor) return;
            Suruyor = false;
            if (!string.IsNullOrEmpty(baslangicDil))
            {
                try
                {
                    if (EditorApplication.isPlaying) Dil.Ayarla(baslangicDil);
                    else { PlayerPrefs.SetString("ayar.dil", baslangicDil); PlayerPrefs.Save(); }
                }
                catch (Exception e) { hatalar.Add("başlangıç dili geri alınamadı: " + e.Message); }
            }
            string yol = "";
            try { yol = RaporYaz(kesinti); }
            catch (Exception e) { hatalar.Add("rapor yazılamadı: " + e.Message); Debug.LogException(e); }
            int a = bulgular.Count(b => b.olcut.StartsWith("a")), bb = bulgular.Count(b => b.olcut == "b"), c = bulgular.Count(b => b.olcut == "c");
            var dilBasi = string.Join(", ", Dil.Diller.Where(sayimlar.ContainsKey).Select(d => d + ":" + bulgular.Count(x => x.dil == d)));
            Ozet = (kesinti != null ? $"YARIM ({kesinti}) — " : "") +
                   $"{sayimlar.Count}/{Dil.Diller.Length} dil tarandı; {bulgular.Count} bulgu (a:{a}, b:{bb}, c:{c}); dil başına {dilBasi}" +
                   (hatalar.Count > 0 ? $"; {hatalar.Count} hata" : "") + $"; rapor: {yol}";
            Durum = "bitti";
            Debug.Log("[YaziTasmaDenetimi] " + Ozet);
        }

        // ---------------- 1) sahne taraması ----------------
        static void SahneTara(string kod, DilSayim s)
        {
            var hepsi = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            var adaylar = new List<(TMP_Text t, RectTransform kok)>();
            var kokler = new HashSet<RectTransform>();
            foreach (var t in hepsi)
            {
                if (t == null) continue;
                if (!(t is TextMeshProUGUI)) { s.dunya3B++; continue; }
                var tuval = KokTuval(t.transform);
                if (tuval == null) { s.dunyaTuval++; continue; }
                if (tuval.renderMode == RenderMode.WorldSpace) { s.dunyaTuval++; continue; }
                if (!t.enabled) { s.kapali++; continue; }
                var kok = (RectTransform)tuval.transform;
                adaylar.Add((t, kok)); kokler.Add(kok);
            }
            var rtYedek = new Dictionary<RectTransform, RtDurum>();
            foreach (var k in kokler) RtAltEkle(rtYedek, k);
            List<GameObject> acilan = null;
            try
            {
                acilan = Etkinlestir(adaylar.Select(x => x.t.transform));
                foreach (var (t, kok) in adaylar) if (t != null) SifirOlcekAc(t.transform, kok);
                Canvas.ForceUpdateCanvases();
                foreach (var k in kokler) if (k != null) LayoutRebuilder.ForceRebuildLayoutImmediate(k);
                foreach (var (t, kok) in adaylar)
                {
                    try
                    {
                        if (t == null) continue;
                        string m = t.text;
                        if (string.IsNullOrWhiteSpace(Etiket.Replace(m ?? "", ""))) { s.bos++; continue; }
                        if (t.color.a < 0.02f) { s.saydam++; continue; }
                        var o = Olc(t, kok, true);
                        if (o == null) { s.olculemedi++; if (s.olculemeyen.Count < 25) s.olculemeyen.Add(Yol(t.transform)); continue; }
                        if (o.ekranDisi) { s.ekranDisi++; continue; }
                        s.taranan++;
                        Kaydet(kod, t, o, "sahne", null, m);
                    }
                    catch (Exception e) { Hata(kod, "sahne: " + (t != null ? Yol(t.transform) : "?"), e); }
                }
            }
            finally
            {
                RtGeriKoy(rtYedek);
                Kapat(acilan);
            }
        }

        // ---------------- 2) dinamik metinler ----------------
        static void DinamikTara(string kod, DilSayim s)
        {
            var tip = typeof(OyunAkisi);
            var oa = Object.FindFirstObjectByType<OyunAkisi>(FindObjectsInactive.Include);
            if (oa == null) s.notlar.Add("OyunAkisi bulunamadı: görev/plan/bitiş/fatura/kaza/ipucu atlandı");
            else
            {
                // görev ve plan kartı: OyunAkisi.GorevOlc() + GorevDuzen(1) (kart yazıya göre daralır/uzar), simgeli hâl (en dar)
                if (oa.gorevKarti != null && oa.gorevYazisi != null)
                {
                    var olc = Metot(tip, "GorevOlc"); var duzen = Metot(tip, "GorevDuzen", typeof(float));
                    if (olc == null || duzen == null) s.notlar.Add("OyunAkisi.GorevOlc/GorevDuzen bulunamadı: görev kartı kod boyutlaması olmadan ölçüldü");
                    var kart = (RectTransform)oa.gorevKarti.transform;
                    var alan = Alanlar(oa, "gorevGenis", "gorevBoy", "gorevSimgeX", "gorevOran");
                    Action hz = () => { if (oa.gorevSimge != null) oa.gorevSimge.enabled = true; };
                    Action<string, string> uy = (a, m) =>
                    {
                        oa.gorevYazisi.text = m;
                        olc?.Invoke(oa, null);
                        duzen?.Invoke(oa, new object[] { 1f });
                    };
                    Dinamik(kod, "gorev", s, oa.gorevYazisi, kart, Sec(kod, ReGorev), hz, uy, null, alan, oa.gorevSimge);
                    Dinamik(kod, "plan", s, oa.gorevYazisi, kart, Sec(kod, RePlan), hz, uy, null, alan, oa.gorevSimge);
                }
                else s.notlar.Add("OyunAkisi.gorevKarti/gorevYazisi boş: görev/plan atlandı");

                // bitiş yazısı (BitisiGoster: fontSizeMin en çok 26, pano ortada)
                if (oa.bitisYazisi != null && oa.bitisPaneli != null)
                {
                    var p = oa.bitisPaneli; var y = oa.bitisYazisi; var bd0 = Metot(tip, "BitisDuzen", typeof(bool));
                    // A4: BitisDuzen uzun yazıda yazı kutusunu uzatır (OyunAkisi.Bitis); oyundaki sırayla: önce yazı, sonra düzen
                    Dinamik(kod, "bitis", s, y, p, Sec(kod, ReBitis),
                        () => { p.anchoredPosition = Vector2.zero; y.fontSizeMin = Mathf.Min(y.fontSizeMin, 26f); },
                        (a, m) => { y.text = m; bd0?.Invoke(oa, new object[] { false }); }, null, Alanlar(oa, "bitisIlk", "bitisIlkBoy", "faturaIlkBoy", "faturaIlkPunto", "bitisYaziIlkBoy"));
                }
                else s.notlar.Add("OyunAkisi.bitisYazisi/bitisPaneli boş: bitiş atlandı");

                // fatura satırı (BitisDuzen(uzun): bedelli çözümde pano uzar); bitis.bedel {0} = o dildeki en uzun eşya adı
                if (oa.faturaYazisi != null && oa.bitisPaneli != null)
                {
                    var bd = Metot(tip, "BitisDuzen", typeof(bool)); var p = oa.bitisPaneli; var y = oa.faturaYazisi;
                    var esya = Sec(kod, ReEsya, 1);
                    string esyaAd = esya.Count > 0 ? esya[0].metin : "Eşya";
                    Dinamik(kod, "fatura", s, y, p, Sec(kod, ReFatura, EnUzun, a => a.StartsWith("bitis.bedel") ? esyaAd : "99"),
                        () => p.anchoredPosition = Vector2.zero,
                        (a, m) => { bd?.Invoke(oa, new object[] { a.StartsWith("bitis.bedel") }); y.text = m; },
                        null, Alanlar(oa, "bitisIlk", "bitisIlkBoy", "faturaIlkBoy", "faturaIlkPunto", "bitisYaziIlkBoy"));
                }

                // kaza panosu yazısı (KazaDuzen(false): fotoğraflı pano düzeni)
                if (oa.kazaYazisi != null && oa.kazaPaneli != null)
                {
                    var kd = Metot(tip, "KazaDuzen", typeof(bool)); var y = oa.kazaYazisi;
                    Dinamik(kod, "kaza", s, y, oa.kazaPaneli, Sec(kod, ReKaza),
                        () => kd?.Invoke(oa, new object[] { false }),
                        (a, m) => { y.text = m; kd?.Invoke(oa, new object[] { false }); }, null, null); // A4: düzen yazıya göre uzar (KazaYaziEk)
                }
                else s.notlar.Add("OyunAkisi.kazaYazisi/kazaPaneli boş: kaza atlandı");

                // ipucu balonu: gerçek OyunAkisi.Bildir(metin) (balon yazıya göre uzar), animasyonu hemen durdurulur
                if (oa.bildirim != null && oa.bildirimYazi != null)
                {
                    var bm = Metot(tip, "Bildir", typeof(string)); var b = oa.bildirim; var y = oa.bildirimYazi;
                    if (bm == null) s.notlar.Add("OyunAkisi.Bildir bulunamadı: ipucu balonu boyutlanmadan ölçüldü");
                    var alan = new List<AlanKayit>();
                    var kokAlan = tip.GetField("bildirimKok", OzelS);
                    if (kokAlan != null) alan.Add(new AlanKayit(kokAlan, null));
                    Dinamik(kod, "ipucu", s, y, b, Sec(kod, ReIpucu), null,
                        (a, m) =>
                        {
                            if (bm != null) { bm.Invoke(oa, new object[] { m }); PrimeTween.Tween.StopAll(b); b.localScale = Vector3.one; }
                            else y.text = m;
                        },
                        () => PrimeTween.Tween.StopAll(b), alan);
                }
                else s.notlar.Add("OyunAkisi.bildirim/bildirimYazi boş: ipucu atlandı");
            }

            // eşya adı (yakından bakış: EsyaBilgisi.Ad → YakinBakis.adYazi)
            var yb = Object.FindFirstObjectByType<YakinBakis>(FindObjectsInactive.Include);
            if (yb != null && yb.adYazi != null)
            {
                var tuval = KokTuval(yb.adYazi.transform);
                var kart = KartBul(yb.adYazi, tuval != null ? (RectTransform)tuval.transform : null, out _) ?? yb.adYazi.rectTransform.parent as RectTransform;
                var y = yb.adYazi;
                Dinamik(kod, "esya", s, y, kart, Sec(kod, ReEsya), null, (a, m) => y.text = m, null, null);
            }
            else s.notlar.Add("YakinBakis.adYazi bulunamadı: eşya adları atlandı");

            // yükleme ekranı cümlesi (ekran ilk bölüme girişte kurulur)
            var yt = typeof(YuklemeEkrani);
            var orn = yt.GetField("ornek", OzelS)?.GetValue(null) as YuklemeEkrani;
            if (orn != null)
            {
                var cy = yt.GetField("cumleYazi", OzelI)?.GetValue(orn) as TMP_Text;
                var kr = yt.GetField("kart", OzelI)?.GetValue(orn) as RectTransform;
                if (cy != null) Dinamik(kod, "yukleme", s, cy, kr, Sec(kod, ReYukleme), null, (a, m) => cy.text = m, null, null);
            }
            else s.notlar.Add("Yükleme ekranı henüz kurulmamış (bir seviyeye girilince kurulur): yukleme.c* atlandı");
        }

        /// Bir dinamik yazı alanını verilen metinlerle sırayla doldurur, oyunun boyutlamasını çalıştırır, ölçer; sonra her şeyi geri koyar.
        static void Dinamik(string kod, string hedef, DilSayim s, TMP_Text y, RectTransform kok, List<(string anahtar, string metin)> liste,
            Action hazirla, Action<string, string> uygula, Action temizle, List<AlanKayit> alanlar, params Behaviour[] durumlar)
        {
            if (y == null) { s.notlar.Add(hedef + ": yazı alanı yok"); return; }
            if (liste == null || liste.Count == 0) { s.notlar.Add(hedef + ": tabloda bu türde metin yok"); return; }
            if (kok == null) kok = y.rectTransform;
            var tuval = KokTuval(y.transform);
            if (tuval == null) { s.notlar.Add(hedef + ": tuval yok"); return; }
            var kokTuval = (RectTransform)tuval.transform;

            // yedekler: RectTransform'lar (kök altı + iki ata zinciri), etkinlik durumları, yazı özellikleri, özel alanlar
            var rtYedek = new Dictionary<RectTransform, RtDurum>();
            RtAltEkle(rtYedek, kok); RtZincirEkle(rtYedek, y.transform); RtZincirEkle(rtYedek, kok);
            var etkinlik = kok.GetComponentsInChildren<Transform>(true).Select(t => (t.gameObject, t.gameObject.activeSelf)).ToList();
            var yazi = YaziDurum.Al(y);
            if (alanlar != null) foreach (var a in alanlar) a.Al();
            var beh = (durumlar ?? Array.Empty<Behaviour>()).Where(b => b != null).Select(b => (b, b.enabled)).ToList();
            var ust = kok.parent; int sira = kok.GetSiblingIndex();
            List<GameObject> acilan = null;
            try
            {
                acilan = Etkinlestir(new[] { y.transform, kok });
                if (!y.gameObject.activeInHierarchy) acilan.AddRange(Etkinlestir(new[] { y.transform })); // Awake kendini kapattıysa
                hazirla?.Invoke();
                foreach (var (anahtar, metin) in liste)
                {
                    try
                    {
                        uygula(anahtar, metin);
                        SifirOlcekAc(y.transform, kokTuval);
                        LayoutRebuilder.ForceRebuildLayoutImmediate(kok);
                        var o = Olc(y, kokTuval, false);
                        s.dinamik++;
                        if (o == null) { s.olculemedi++; if (s.olculemeyen.Count < 25) s.olculemeyen.Add(hedef + ":" + anahtar); continue; }
                        Kaydet(kod, y, o, "dinamik:" + hedef, anahtar, metin);
                    }
                    catch (Exception e) { Hata(kod, $"dinamik {hedef}:{anahtar}", e); }
                }
            }
            catch (Exception e) { Hata(kod, "dinamik " + hedef, e); }
            finally
            {
                try { temizle?.Invoke(); } catch (Exception e) { Hata(kod, hedef + " temizlik", e); }
                try
                {
                    if (alanlar != null) foreach (var a in alanlar) a.Koy();
                    yazi.Koy(y);
                    foreach (var (b, e) in beh) if (b != null) b.enabled = e;
                    RtGeriKoy(rtYedek);
                    if (kok != null && kok.parent == ust && ust != null && kok.GetSiblingIndex() != sira) kok.SetSiblingIndex(sira);
                    foreach (var (g, e) in etkinlik) if (g != null && g.activeSelf != e) g.SetActive(e);
                }
                catch (Exception e) { Hata(kod, hedef + " geri koyma", e); }
                Kapat(acilan);
            }
        }

        // ---------------- ölçüm ----------------
        class Olcum
        {
            public float a, b;
            public bool kesik, c, ekranDisi;
            public string kart;
            public float punto, puntoMin;
        }

        static readonly FieldInfo TmpKanvas = typeof(TextMeshProUGUI).GetField("m_canvas", BindingFlags.Instance | BindingFlags.NonPublic);
        static readonly FieldInfo TmpUyanik = typeof(TMP_Text).GetField("m_isAwake", BindingFlags.Instance | BindingFlags.NonPublic);

        static Olcum Olc(TMP_Text t, RectTransform kok, bool ekranKontrol)
        {
            if (TmpUyanik != null && !(bool)TmpUyanik.GetValue(t)) return null; // hiç Awake almamış: ölçülemez
            if (TmpKanvas != null && TmpKanvas.GetValue(t) == null) TmpKanvas.SetValue(t, t.GetComponentInParent<Canvas>(true));
            t.ForceMeshUpdate(true, true);
            var ti = t.textInfo;
            if (ti == null || ti.characterInfo == null || ti.characterCount == 0) return null;

            // görünen mürekkep sınırı (karakter dörtgeni, SDF dolgusu çıkarılır), yazının yerel uzayında
            float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue; int n = 0;
            int adet = Mathf.Min(ti.characterCount, ti.characterInfo.Length);
            for (int i = 0; i < adet; i++)
            {
                var ci = ti.characterInfo[i];
                if (!ci.isVisible) continue;
                Vector3 bl = ci.bottomLeft, tr = ci.topRight;
                float px = 0f, py = 0f;
                var g = ci.textElement != null ? ci.textElement.glyph : null;
                if (g != null && ci.scale > 0f)
                {
                    px = Mathf.Max(0f, ((tr.x - bl.x) - g.metrics.width * ci.scale) * 0.5f);
                    py = Mathf.Max(0f, ((tr.y - bl.y) - g.metrics.height * ci.scale) * 0.5f);
                }
                x0 = Mathf.Min(x0, bl.x + px); x1 = Mathf.Max(x1, tr.x - px);
                y0 = Mathf.Min(y0, bl.y + py); y1 = Mathf.Max(y1, tr.y - py);
                n++;
            }
            if (n == 0) return null;

            var o = new Olcum { punto = t.fontSize, puntoMin = t.fontSizeMin };
            var kokS = kok.lossyScale;
            float ksx = Mathf.Abs(kokS.x) > 1e-6f ? Mathf.Abs(kokS.x) : 1f, ksy = Mathf.Abs(kokS.y) > 1e-6f ? Mathf.Abs(kokS.y) : 1f;

            // a) kendi kutusu
            var r = t.rectTransform.rect; var ts = t.rectTransform.lossyScale;
            float ax = Mathf.Max(r.xMin - x0, x1 - r.xMax) * Mathf.Abs(ts.x) / ksx;
            float ay = Mathf.Max(r.yMin - y0, y1 - r.yMax) * Mathf.Abs(ts.y) / ksy;
            o.a = Mathf.Max(0f, Mathf.Max(ax, ay));
            o.kesik = t.isTextTruncated || (t.isTextOverflowing && (t.overflowMode == TextOverflowModes.Ellipsis || t.overflowMode == TextOverflowModes.Truncate));
            // c) otomatik boyut en küçükte, yine sığmıyor
            o.c = t.enableAutoSizing && t.fontSize <= t.fontSizeMin + 0.05f && (o.a > Esik || o.kesik || t.isTextOverflowing);

            // b) en yakın kart/panel
            var kart = KartBul(t, kok, out bool kaydirma);
            if (kart != null)
            {
                float kx0 = float.MaxValue, kx1 = float.MinValue, ky0 = float.MaxValue, ky1 = float.MinValue; bool gecerli = true;
                foreach (var p in new[] { new Vector3(x0, y0), new Vector3(x0, y1), new Vector3(x1, y0), new Vector3(x1, y1) })
                {
                    var l = kart.InverseTransformPoint(t.transform.TransformPoint(p));
                    if (float.IsNaN(l.x) || float.IsNaN(l.y) || float.IsInfinity(l.x) || float.IsInfinity(l.y)) { gecerli = false; break; }
                    kx0 = Mathf.Min(kx0, l.x); kx1 = Mathf.Max(kx1, l.x); ky0 = Mathf.Min(ky0, l.y); ky1 = Mathf.Max(ky1, l.y);
                }
                var kr = kart.rect; var kS = kart.lossyScale;
                if (gecerli && kr.width > 0.5f && kr.height > 0.5f)
                {
                    float bx = Mathf.Max(kr.xMin - kx0, kx1 - kr.xMax) * Mathf.Abs(kS.x) / ksx;
                    float by = Mathf.Max(kr.yMin - ky0, ky1 - kr.yMax) * Mathf.Abs(kS.y) / ksy;
                    o.b = Mathf.Max(0f, Mathf.Max(bx, by));
                }
                o.kart = kart.name;
            }
            else o.kart = kaydirma ? "(kaydırma alanı)" : "(kart yok)";

            // ekran dışı (yalnız sahne taraması): yazı kutusu kök tuvalin tamamen dışında
            if (ekranKontrol)
            {
                var c = new Vector3[4]; t.rectTransform.GetWorldCorners(c);
                float mx0 = float.MaxValue, mx1 = float.MinValue, my0 = float.MaxValue, my1 = float.MinValue;
                foreach (var w in c) { var l = kok.InverseTransformPoint(w); mx0 = Mathf.Min(mx0, l.x); mx1 = Mathf.Max(mx1, l.x); my0 = Mathf.Min(my0, l.y); my1 = Mathf.Max(my1, l.y); }
                var kr = kok.rect;
                if (!float.IsNaN(mx0) && (mx1 < kr.xMin || mx0 > kr.xMax || my1 < kr.yMin || my0 > kr.yMax)) o.ekranDisi = true;
            }
            return o;
        }

        /// Yazının en yakın kart/panel atası: Kece bileşeni ya da görünür Image'lı ata. Kaydırma alanı içindeki (maskeli + ScrollRect) yazı için null.
        static RectTransform KartBul(TMP_Text t, RectTransform kok, out bool kaydirma)
        {
            kaydirma = false;
            for (var p = t.transform.parent; p != null && p != kok; p = p.parent)
            {
                bool maske = p.GetComponent<RectMask2D>() != null || p.GetComponent<Mask>() != null;
                if (maske && p.GetComponentInParent<ScrollRect>(true) != null) { kaydirma = true; return null; }
                if (p.GetComponent<Kece>() != null) return p as RectTransform;
                var im = p.GetComponent<Image>();
                if (im != null && im.enabled && im.color.a > 0.02f) return p as RectTransform;
                if (maske) return p as RectTransform;
            }
            return null;
        }

        static void Kaydet(string kod, TMP_Text t, Olcum o, string grup, string anahtar, string metin)
        {
            string yol = Yol(t.transform);
            string kaynak = anahtar == null ? grup : grup + ":" + anahtar;
            string ek = $"kart={o.kart} punto={o.punto:0.#}" + (t.enableAutoSizing ? $"(oto, en az {o.puntoMin:0.#})" : "");
            void Ekle(string olcut, float px) => bulgular.Add(new Bulgu { dil = kod, yol = yol, metin = Kisa(metin), px = px, olcut = olcut, kaynak = kaynak, grup = grup, ek = ek });
            if (o.a > Esik) Ekle("a", o.a);
            if (o.kesik) Ekle("a-kesik", o.a);
            if (o.b > Esik) Ekle("b", o.b);
            if (o.c) Ekle("c", Mathf.Max(o.a, o.b));
        }

        // ---------------- etkinleştirme, yedekleme ----------------
        /// Etkin olmayan ataları (ve kendini) aynı karede açar; açılanları üstten alta sırayla döndürür (Kapat ile geri kapanır).
        static List<GameObject> Etkinlestir(IEnumerable<Transform> hedefler)
        {
            var acilan = new List<GameObject>(); var set = new HashSet<GameObject>();
            foreach (var h in hedefler)
                for (var p = h; p != null; p = p.parent)
                    if (!p.gameObject.activeSelf && set.Add(p.gameObject)) acilan.Add(p.gameObject);
            acilan.Sort((a, b) => Derinlik(a.transform).CompareTo(Derinlik(b.transform)));
            foreach (var g in acilan) { try { if (g != null) g.SetActive(true); } catch (Exception e) { hatalar.Add("etkinleştirme " + g.name + ": " + e.Message); } }
            return acilan;
        }

        static void Kapat(List<GameObject> acilan)
        {
            if (acilan == null) return;
            for (int i = acilan.Count - 1; i >= 0; i--)
            {
                try { if (acilan[i] != null && acilan[i].activeSelf) acilan[i].SetActive(false); }
                catch (Exception e) { hatalar.Add("kapatma: " + e.Message); }
            }
        }

        static int Derinlik(Transform t) { int d = 0; for (var p = t.parent; p != null; p = p.parent) d++; return d; }

        /// Sıfır ölçekli (gizlenmiş) ataları ölçüm için 1'e açar (geri koyma RtDurum yedeğinden).
        static void SifirOlcekAc(Transform t, Transform kok)
        {
            for (var p = t; p != null; p = p.parent)
            {
                var s = p.localScale;
                if (Mathf.Abs(s.x) < 1e-3f || Mathf.Abs(s.y) < 1e-3f) p.localScale = Vector3.one;
                if (p == kok) break;
            }
        }

        struct RtDurum
        {
            public Vector2 amin, amax, piv, boy; public Vector3 yer, olcek; public Quaternion don;
            public static RtDurum Al(RectTransform r) => new RtDurum { amin = r.anchorMin, amax = r.anchorMax, piv = r.pivot, boy = r.sizeDelta, yer = r.anchoredPosition3D, olcek = r.localScale, don = r.localRotation };
            public void Koy(RectTransform r)
            {
                r.anchorMin = amin; r.anchorMax = amax; r.pivot = piv; r.sizeDelta = boy; r.anchoredPosition3D = yer; r.localScale = olcek; r.localRotation = don;
            }
        }

        static void RtAltEkle(Dictionary<RectTransform, RtDurum> d, RectTransform kok)
        {
            if (kok == null) return;
            foreach (var r in kok.GetComponentsInChildren<RectTransform>(true)) if (!d.ContainsKey(r)) d[r] = RtDurum.Al(r);
        }

        static void RtZincirEkle(Dictionary<RectTransform, RtDurum> d, Transform t)
        {
            for (var p = t; p != null; p = p.parent) if (p is RectTransform r && !d.ContainsKey(r)) d[r] = RtDurum.Al(r);
        }

        static void RtGeriKoy(Dictionary<RectTransform, RtDurum> d)
        {
            foreach (var kv in d)
            {
                try { if (kv.Key != null) kv.Value.Koy(kv.Key); }
                catch (Exception e) { hatalar.Add("RectTransform geri konamadı: " + e.Message); }
            }
        }

        class YaziDurum
        {
            string metin; float punto, enAz, enCok, satirArasi; bool oto; TextWrappingModes sarma; TextOverflowModes tasma; TextAlignmentOptions hiza; Color renk;
            public static YaziDurum Al(TMP_Text t) => new YaziDurum
            {
                metin = t.text, punto = t.fontSize, enAz = t.fontSizeMin, enCok = t.fontSizeMax, oto = t.enableAutoSizing, sarma = t.textWrappingMode,
                tasma = t.overflowMode, hiza = t.alignment, satirArasi = t.lineSpacing, renk = t.color
            };
            public void Koy(TMP_Text t)
            {
                if (t == null) return;
                t.enableAutoSizing = oto; t.fontSizeMin = enAz; t.fontSizeMax = enCok; t.fontSize = punto;
                t.textWrappingMode = sarma; t.overflowMode = tasma; t.alignment = hiza; t.lineSpacing = satirArasi; t.color = renk;
                t.text = metin;
            }
        }

        class AlanKayit
        {
            readonly FieldInfo f; readonly object sahip; object deger;
            public AlanKayit(FieldInfo f, object sahip) { this.f = f; this.sahip = sahip; }
            public void Al() => deger = f.GetValue(sahip);
            public void Koy() => f.SetValue(sahip, deger);
        }

        static List<AlanKayit> Alanlar(object sahip, params string[] adlar)
        {
            var l = new List<AlanKayit>();
            foreach (var ad in adlar)
            {
                var f = sahip.GetType().GetField(ad, OzelI);
                if (f != null) l.Add(new AlanKayit(f, sahip));
            }
            return l;
        }

        static MethodInfo Metot(Type t, string ad, params Type[] p) => t.GetMethod(ad, OzelI, null, p ?? Type.EmptyTypes, null);

        // ---------------- dil tablosu ----------------
        static Dictionary<string, List<(string, string)>> TabloOku()
        {
            var yol = Path.Combine(Application.dataPath, "_Oyun", "Resources", "Dil", "Arayuz.csv");
            var satirlar = CsvAyristir(File.ReadAllText(yol, new UTF8Encoding(false)));
            var sonuc = new Dictionary<string, List<(string, string)>>();
            if (satirlar.Count == 0) return sonuc;
            var baslik = satirlar[0].Select(h => h.Trim('\uFEFF', ' ')).ToList();
            int trS = baslik.IndexOf("tr");
            foreach (var dil in Dil.Diller)
            {
                int j = baslik.IndexOf(dil);
                var l = new List<(string, string)>();
                for (int i = 1; i < satirlar.Count; i++)
                {
                    var s = satirlar[i];
                    if (s.Count == 0 || string.IsNullOrEmpty(s[0])) continue;
                    string m = j >= 0 && j < s.Count ? s[j] : null;
                    if (string.IsNullOrEmpty(m) && trS >= 0 && trS < s.Count) m = s[trS]; // Dil.T gibi: karşılık yoksa Türkçe
                    if (!string.IsNullOrEmpty(m)) l.Add((s[0], m));
                }
                sonuc[dil] = l;
            }
            return sonuc;
        }

        static List<List<string>> CsvAyristir(string m)
        {
            var satirlar = new List<List<string>>(); var satir = new List<string>(); var alan = new StringBuilder(); bool tirnak = false;
            for (int i = 0; i < m.Length; i++)
            {
                char c = m[i];
                if (tirnak)
                {
                    if (c == '"') { if (i + 1 < m.Length && m[i + 1] == '"') { alan.Append('"'); i++; } else tirnak = false; }
                    else alan.Append(c);
                }
                else if (c == '"') tirnak = true;
                else if (c == ',') { satir.Add(alan.ToString()); alan.Clear(); }
                else if (c == '\n' || c == '\r')
                {
                    if (c == '\r' && i + 1 < m.Length && m[i + 1] == '\n') i++;
                    satir.Add(alan.ToString()); alan.Clear(); satirlar.Add(satir); satir = new List<string>();
                }
                else if (c != '\uFEFF') alan.Append(c);
            }
            if (alan.Length > 0 || satir.Count > 0) { satir.Add(alan.ToString()); satirlar.Add(satir); }
            return satirlar;
        }

        /// O dilde anahtarı desene uyan en uzun n metin (etiketsiz karakter sayısı; {0} yer tutucuları doldurulur).
        static List<(string anahtar, string metin)> Sec(string kod, Regex re, int n = EnUzun, Func<string, string> yer = null)
        {
            if (tablo == null || !tablo.TryGetValue(kod, out var l)) return new List<(string, string)>();
            return l.Where(x => re.IsMatch(x.Item1))
                .Select(x => { string r = yer != null ? yer(x.Item1) : "99"; string m = YerTutucu.Replace(x.Item2, _ => r); return (a: x.Item1, m, u: Uzunluk(m)); })
                .OrderByDescending(x => x.u).ThenBy(x => x.a, StringComparer.Ordinal)
                .Take(n).Select(x => (x.a, x.m)).ToList();
        }

        static int Uzunluk(string s) => new StringInfo(Etiket.Replace(s ?? "", "")).LengthInTextElements;

        // ---------------- yardımcılar ----------------
        static Canvas KokTuval(Transform t)
        {
            Canvas ust = null;
            for (var p = t; p != null; p = p.parent) if (p.TryGetComponent<Canvas>(out var c)) ust = c;
            return ust;
        }

        static string Yol(Transform t)
        {
            var l = new List<string>();
            for (var p = t; p != null; p = p.parent) l.Add(p.name);
            l.Reverse();
            return string.Join("/", l);
        }

        static string Kisa(string m)
        {
            if (m == null) return "";
            m = m.Replace("\r", "").Replace("\n", " ⏎ ");
            var si = new StringInfo(m);
            return si.LengthInTextElements > 60 ? si.SubstringByTextElements(0, 60) + "…" : m;
        }

        static void Hata(string kod, string yer, Exception e)
        {
            if (e is TargetInvocationException ti && ti.InnerException != null) e = ti.InnerException;
            hatalar.Add($"[{kod}] {yer}: {e.GetType().Name}: {e.Message}");
            Debug.LogWarning($"[YaziTasmaDenetimi] {kod} {yer}: {e}");
        }

        // ---------------- rapor ----------------
        static string RaporYaz(string kesinti)
        {
            var sb = new StringBuilder();
            var ci = CultureInfo.InvariantCulture;
            sb.AppendLine("Yazı taşması denetimi — " + DateTime.Now.ToString("yyyy-MM-dd HH:mm", ci) + (kesinti != null ? $"  [YARIM: {kesinti}]" : ""));
            sb.AppendLine($"Sahne: {SceneManager.GetActiveScene().name} · ekran {Screen.width}×{Screen.height} · eşik {Esik} birim (kök tuval birimi, 1080×1920 referans ≈ px)");
            sb.AppendLine("Ölçütler: a = yazı kendi kutusunun dışına taşıyor · a-kesik = üç nokta/kırpma ile kesilmiş · b = en yakın kart/panelin (Kece ya da Image'lı ata) dışına taşıyor · c = otomatik boyut en küçük puntoda, yine sığmıyor");
            sb.AppendLine("Kaynak: sahne = o dilde sahnede duran yazı · dinamik:<tür>:<anahtar> = o dilin en uzun 5 metni oyunun boyutlama koduyla denendi");
            sb.AppendLine();

            foreach (var dil in Dil.Diller)
            {
                if (!sayimlar.TryGetValue(dil, out var s)) continue;
                var l = bulgular.Where(b => b.dil == dil).OrderByDescending(b => b.px).ThenBy(b => b.yol, StringComparer.Ordinal).ToList();
                sb.AppendLine($"== {dil} == ({l.Count} bulgu)");
                foreach (var b in l)
                    sb.AppendLine($"  [{b.olcut}] {b.px.ToString("0.0", ci)} | {b.yol} | \"{b.metin}\" | {b.kaynak} | {b.ek}");
                foreach (var n in s.notlar) sb.AppendLine("  not: " + n);
                if (s.olculemeyen.Count > 0) sb.AppendLine("  ölçülemeyen: " + string.Join("; ", s.olculemeyen));
                sb.AppendLine();
            }

            sb.AppendLine("== Dil başına özet ==");
            sb.AppendLine("dil      bulgu  a   kesik b   c   | sahne-ölçülen dinamik-deneme | atlanan: boş saydam ekran-dışı ölçülemedi 3B dünya-tuvali kapalı");
            foreach (var dil in Dil.Diller)
            {
                if (!sayimlar.TryGetValue(dil, out var s)) { sb.AppendLine($"{dil,-8} (taranmadı)"); continue; }
                var l = bulgular.Where(b => b.dil == dil).ToList();
                sb.AppendLine($"{dil,-8} {l.Count,5}  {l.Count(b => b.olcut == "a"),-3} {l.Count(b => b.olcut == "a-kesik"),-5} {l.Count(b => b.olcut == "b"),-3} {l.Count(b => b.olcut == "c"),-3} | {s.taranan,13} {s.dinamik,15} | {s.bos} {s.saydam} {s.ekranDisi} {s.olculemedi} {s.dunya3B} {s.dunyaTuval} {s.kapali}");
            }
            sb.AppendLine();

            sb.AppendLine("== En çok taşan nesneler (birden çok dilde) ==");
            var gruplar = bulgular.GroupBy(b => b.yol + "|" + b.grup)
                .Select(g => new
                {
                    yol = g.First().yol, grup = g.First().grup,
                    diller = g.Select(b => b.dil).Distinct().ToList(),
                    enCok = g.Max(b => b.px),
                    olcutler = string.Join(",", g.Select(b => b.olcut).Distinct().OrderBy(x => x, StringComparer.Ordinal)),
                    ornek = g.OrderByDescending(b => b.px).First()
                })
                .Where(g => g.diller.Count >= 2)
                .OrderByDescending(g => g.diller.Count).ThenByDescending(g => g.enCok).ToList();
            if (gruplar.Count == 0) sb.AppendLine("  (yok)");
            foreach (var g in gruplar.Take(60))
                sb.AppendLine($"  {g.diller.Count} dil [{string.Join(" ", g.diller)}] · en çok {g.enCok.ToString("0.0", ci)} ({g.ornek.dil}, {g.ornek.kaynak}) · {g.olcutler} · {g.grup} · {g.yol}");
            sb.AppendLine();

            if (hatalar.Count > 0)
            {
                sb.AppendLine("== Hatalar ==");
                foreach (var h in hatalar) sb.AppendLine("  " + h);
            }

            var klasor = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Loglar");
            Directory.CreateDirectory(klasor);
            var yol = Path.Combine(klasor, RaporAdi);
            File.WriteAllText(yol, sb.ToString(), new UTF8Encoding(false));
            return "Loglar/" + RaporAdi;
        }
    }
}
