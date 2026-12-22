using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD || YARAMAZ_TEST_ARACLARI
    // A3d yayın uyumluluğu (2026-12-22, C1) + A3e: bu dosya ve FpsGostergesi.cs editörde, geliştirme derlemesinde ve TEST derlemesinde
    // (YARAMAZ_TEST_ARACLARI: DerlemeAraci'nin varsayılan menüleri, TestFlight ve Play kapalı test) derlenir; mağaza (yayın)
    // derlemesinde ("Yaramaz/Derle/Mağaza (yayın)", sembolsüz) düğmeler ve gösterge yoktur.
    // GEÇİCİ — TestFlight testi için (2026-12-16, kullanıcı isteği): "Her şeyi sıfırla" düğmesi. Uygulamayı ilk kurulmuş gibi
    // yapar (bütün kayıt + ayarlar + albüm dosyaları + bulut kaydı silinir) ve kapatır. Mağazaya (prod) çıkmadan önce bu dosya
    // ve AyarlariAc içindeki TestSifirlaKur çağrısı kaldırılır; FPS düğmesiyle birlikte FpsGostergesi.cs de (GDD notu).
    public partial class OyunAkisi
    {
        RectTransform testSifirla; TMP_Text testSifirlaYazi; float testSifirlaOnay = -1f;
        // GEÇİCİ (mobil test 2, 2026-12-21): FPS göstergesi aç/kapa, sıfırla düğmesinin altında; mağazadan önce kalkar (FpsGostergesi.cs)
        RectTransform testFps; TMP_Text testFpsYazi;

        void TestSifirlaKur()
        {
            if (surumYazisi == null) return;
            if (testSifirla == null)
            {
                var ust = surumYazisi.rectTransform.parent;
                testSifirla = YeniKece("TestSifirla", ust, new Vector2(440f, 70f), new Color(0.72f, 0.30f, 0.22f), 22f);
                var sr = surumYazisi.rectTransform;
                testSifirla.anchorMin = testSifirla.anchorMax = sr.anchorMin;
                testSifirla.anchoredPosition = sr.anchoredPosition + new Vector2(0f, -72f);
                var d = testSifirla.gameObject.AddComponent<KeceDugme>(); d.tiklandi.AddListener(TestSifirla);
                testSifirlaYazi = YeniYazi("Yazi", testSifirla, new Vector2(410f, 60f), new Vector2(0f, 2f), 30f, Color.white);
                testSifirlaYazi.font = surumYazisi.font;
            }
            testSifirlaOnay = -1f; TestSifirlaYaz();
            if (testFps == null)
            {
                // sıfırla ile yan yana (alt alta panelin kenarından taşıyordu): ikisi de 380 px, ortanın iki yanında
                testSifirla.sizeDelta = new Vector2(380f, 70f); testSifirlaYazi.rectTransform.sizeDelta = new Vector2(350f, 60f);
                testSifirlaYazi.enableAutoSizing = true; testSifirlaYazi.fontSizeMin = 18f; testSifirlaYazi.fontSizeMax = 30f;
                var y0 = testSifirla.anchoredPosition; testSifirla.anchoredPosition = y0 + new Vector2(-196f, 0f);
                testFps = YeniKece("TestFps", testSifirla.parent, new Vector2(380f, 70f), new Color(0.33f, 0.42f, 0.52f), 22f);
                testFps.anchorMin = testFps.anchorMax = testSifirla.anchorMin;
                testFps.anchoredPosition = y0 + new Vector2(196f, 0f);
                var d = testFps.gameObject.AddComponent<KeceDugme>(); d.tiklandi.AddListener(() => { FpsGostergesi.Degistir(); TestFpsYaz(); });
                testFpsYazi = YeniYazi("Yazi", testFps, new Vector2(350f, 60f), new Vector2(0f, 2f), 30f, Color.white);
                testFpsYazi.font = surumYazisi.font; testFpsYazi.enableAutoSizing = true; testFpsYazi.fontSizeMin = 18f; testFpsYazi.fontSizeMax = 30f;
            }
            TestFpsYaz();
        }

        void TestFpsYaz() => testFpsYazi.text = FpsGostergesi.Acik
            ? Dil.T("ayarlar.testFpsAcik", "Test: FPS göstergesi açık")
            : Dil.T("ayarlar.testFpsKapali", "Test: FPS göstergesi kapalı");

        void TestSifirlaYaz() => testSifirlaYazi.text = testSifirlaOnay > 0f
            ? Dil.T("ayarlar.testSifirlaOnay", "Emin misin? Tekrar dokun")
            : Dil.T("ayarlar.testSifirla", "Test: her şeyi sıfırla");

        /// İlk dokunuş onay ister (3 sn); ikincisi her şeyi siler ve uygulamayı kapatır.
        void TestSifirla()
        {
            if (testSifirlaOnay < 0f || Time.unscaledTime - testSifirlaOnay > 3f)
            {
                testSifirlaOnay = Time.unscaledTime; TestSifirlaYaz(); Salla(testSifirla);
                return;
            }
            BulutKayit.TumunuSil();
            PlayerPrefs.DeleteAll(); PlayerPrefs.Save();
            try
            {
                foreach (var f in Directory.GetFiles(Application.persistentDataPath)) File.Delete(f);
                foreach (var k in Directory.GetDirectories(Application.persistentDataPath)) Directory.Delete(k, true);
            }
            catch (System.Exception e) { Debug.LogWarning("Test sıfırlama: dosyalar silinemedi: " + e.Message); }
            testSifirlaYazi.text = Dil.T("ayarlar.testSifirlandi", "Sıfırlandı. Uygulama kapanıyor...");
            // iCloud silmesinin eşitlenmesine kısa süre tanı, sonra kapat (iOS'ta Application.Quit uygulamayı sonlandırır)
            Tween.Delay(this, 1.2f, _ =>
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
                Application.Quit();
#endif
            }, useUnscaledTime: true);
        }
    }
#endif
}
