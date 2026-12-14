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
            typeof(OyunAkisi).GetField("acik", F).SetValue(oa, 39);
            Dokunma.Kilitli = false;
            oa.kazaEkrani.gameObject.SetActive(false); oa.bitisEkrani.gameObject.SetActive(false); // önceki seviyenin sonucu kalmasın
            typeof(OyunAkisi).GetMethod("SeviyeSec", F).Invoke(oa, new object[] { no - 1 });
            EditorApplication.QueuePlayerLoopUpdate();
            return "açıldı " + no + " " + Y.Veri.name;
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

        /// Eşyayı yuvaya koyar (yuvanın merkezine; serbest yuvada verilen kaymayla).
        public static string Koy(string esya, string yuva, float dx = 0f, float dz = 0f)
        {
            var e = Esya(esya); if (e == null) return "eşya yok: " + esya;
            var y = YuvaBul(yuva); if (y == null) return "yuva yok: " + yuva;
            Al(e);
            var p = y.transform.position + new Vector3(dx, 0.02f, dz);
            Tasi(e, p);
            typeof(SurukleEsya).GetMethod("Oturt", F).Invoke(e, new object[] { y, p, true });
            EditorApplication.QueuePlayerLoopUpdate();
            return "kondu " + esya + " → " + yuva;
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
            if (e is IDokunulur d) { d.Dokun(); EditorApplication.QueuePlayerLoopUpdate(); return "dokunuldu " + kimlik; }
            foreach (var c in e.GetComponentsInChildren<MonoBehaviour>()) if (c is IDokunulur dd) { dd.Dokun(); EditorApplication.QueuePlayerLoopUpdate(); return "dokunuldu* " + kimlik; }
            return "dokunulamaz: " + kimlik;
        }

        public static string Foto(string ad)
        {
            var oa = OA;
            if (oa != null && oa.anaEkran.gameObject.activeSelf && Y.Veri != null && oa.bolumEkrani.gameObject.activeSelf) oa.anaEkran.gameObject.SetActive(false);
            ScreenCapture.CaptureScreenshot(Klasor + ad + ".png");
            EditorApplication.QueuePlayerLoopUpdate();
            return "foto " + ad;
        }

        public static string Ilerlet() { EditorApplication.QueuePlayerLoopUpdate(); return Durum(); }
    }
}
