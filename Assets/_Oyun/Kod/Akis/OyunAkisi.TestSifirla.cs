using System.IO;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    // GEÇİCİ — TestFlight testi için (2026-12-16, kullanıcı isteği): "Her şeyi sıfırla" düğmesi. Uygulamayı ilk kurulmuş gibi
    // yapar (bütün kayıt + ayarlar + albüm dosyaları + bulut kaydı silinir) ve kapatır. Mağazaya (prod) çıkmadan önce bu dosya
    // ve AyarlariAc içindeki TestSifirlaKur çağrısı kaldırılır (GDD notu).
    public partial class OyunAkisi
    {
        RectTransform testSifirla; TMP_Text testSifirlaYazi; float testSifirlaOnay = -1f;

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
        }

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
}
