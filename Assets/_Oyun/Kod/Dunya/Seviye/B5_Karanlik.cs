using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Elektrik kesik koridor (Dünya 1 · Sv39 "Elektrik Kesildi", 2026-12-14). Bölüm başında gece ışığını iyice kısar (ev zifiri
    /// karanlık, yalnız ay ışığı) ve sigorta kutusunu "görünmez" yapar: kutu karanlıkta seçilemez, dokunulamaz (çarpıştırıcıları
    /// kapalı). Fener yanınca kutu fenerin ışığında belirir: dokunulabilir olur, kısa bir parıltı verir, huzme ona döner.
    /// Şalter kalkınca ("Dokunuldu salter → acik") ev ışıkları yanar (BolumYoneticisi.IsiklariAc; ortak kuralla gece görüşü de
    /// parlamayla kapanır, 2026-12-27), ampul çıtırtısı ve parıltı.
    /// Işıklar bölüm yeniden kurulunca BolumYoneticisi tarafından zaten sıfırlanır. Update yok: olay dinler.
    /// </summary>
    public class B5_Karanlik : MonoBehaviour
    {
        [Tooltip("Ana güneş/ay ışığının gece değerine çarpanı")]
        [Range(0f, 1f)] public float gunesCarpan = 0.3f;
        [Tooltip("Ortam ışığının gece değerine çarpanı")]
        [Range(0f, 1f)] public float ortamCarpan = 0.45f;
        public string fener = "fener", kutu = "sigortaKutusu", salter = "salter";

        Collider[] kutuCarpisma; bool gorundu, yandi;

        void OnEnable() { Olaylar.Oldu += OlayGeldi; gorundu = yandi = false; }
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; Tween.StopAll(this); }

        void Start()
        {
            // gece ışığı Kur'da kuruldu (GeceYap): üstüne kararır (elektrik yok)
            var by = BolumYoneticisi.Etkin;
            if (by != null && by.gunes != null) by.gunes.intensity *= gunesCarpan;
            RenderSettings.ambientSkyColor *= ortamCarpan; RenderSettings.ambientEquatorColor *= ortamCarpan; RenderSettings.ambientGroundColor *= ortamCarpan;
            GeceGorusu.Yenile(); // gece görüşü karanlığı güçlendirir: görünüş öbür gece bölümleriyle aynı
            // kutu karanlıkta seçilemez
            var k = Etkilesimli.Bul(kutu);
            if (k != null) { kutuCarpisma = k.GetComponentsInChildren<Collider>(true); foreach (var c in kutuCarpisma) c.enabled = false; }
        }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu) return;
            if (!gorundu && o.esya == fener && o.yer == "calisti") Tween.Delay(this, 0.35f, t => t.KutuGorunsun());
            else if (!yandi && o.esya == salter && o.yer == "acik") IsiklarGeldi();
        }

        /// Fenerin ışığında kutu belirir: dokunulabilir olur, parlar.
        void KutuGorunsun()
        {
            if (gorundu) return;
            gorundu = true;
            if (kutuCarpisma != null) foreach (var c in kutuCarpisma) if (c != null) c.enabled = true;
            var k = Etkilesimli.Bul(kutu);
            if (k == null) return;
            var p = k.transform.position;
            if (Etkilesimli.Bul(fener) is Etkilesimli f && f.TryGetComponent<B5_FenerIsigi>(out var fi)) fi.Yonelt(p);
            Parcacik.Sac(p + k.transform.forward * -0.08f, new Color(1f, 0.90f, 0.55f), 6, 0.25f);
            Ses.Cal3B(Ses.Tur.Isilti, p, 0.5f, 1.2f, 8f);
            Tween.PunchScale(k.transform, Vector3.one * 0.05f, 0.35f, 6);
        }

        /// Şalter kalktı: ampuller çıtırdar, ev aydınlanır.
        void IsiklarGeldi()
        {
            yandi = true;
            var k = Etkilesimli.Bul(kutu);
            var p = k != null ? k.transform.position : transform.position;
            Ses.Cal3B(Ses.Tur.Tik, p, 1f, 0.7f, 14f);
            Parcacik.Sac(p, new Color(1f, 0.86f, 0.45f), 8, 0.35f);
            // ampuller iki kez göz kırpar, sonra yanar
            var by = BolumYoneticisi.Etkin;
            if (by == null) return;
            Tween.Delay(this, 0.25f, t => { if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.IsiklariAc(); });
            Tween.Delay(this, 0.4f, t => t.Kis());
            Tween.Delay(this, 0.55f, t => { if (BolumYoneticisi.Etkin != null) BolumYoneticisi.Etkin.IsiklariAc(); Ses.Cal3B(Ses.Tur.Isilti, t.transform.position + Vector3.up * 2.4f, 0.6f, 1f, 14f); });
        }

        /// Göz kırpma: bir anlığına yine karanlık.
        void Kis()
        {
            var by = BolumYoneticisi.Etkin;
            if (by != null && by.gunes != null) by.gunes.intensity *= 0.2f;
            RenderSettings.ambientSkyColor *= 0.3f; RenderSettings.ambientEquatorColor *= 0.3f; RenderSettings.ambientGroundColor *= 0.3f;
        }
    }
}
