using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Duvar musluğundan kaba akan su (Seviye 44, kullanıcı kararı 2026-12-27: "musluk görünmüyor, suyun aktığını görmüyoruz").
    /// Musluk açıkken (DokunEsya.degisti) ağızdan altındaki kabın suyuna ince yarı saydam bir su şeridi iner, şerit hafifçe
    /// titrer, su yüzeyine damlacık sıçrar, akan su sesi ağızdan (3B) gelir ve kabın "Kopuk" parçası yavaşça kabarır.
    /// Kapanınca şerit incelip kaybolur, son damlalar düşer, köpük olduğu yerde kalır, çark döner.
    /// Update yok: sıçrama 0,2 sn'lik seyrek döngü (yalnız bölüm oynanırken), titreme ve kabarma tek tween.
    /// </summary>
    public class AkanMusluk : MonoBehaviour
    {
        [Tooltip("Suyun çıktığı nokta")] public Transform agiz;
        [Tooltip("Su şeridinin kökü (ağızda; çocuğu yerel y 0..-1 arası, boyu ölçekle ayarlanır)")] public Transform akis;
        [Tooltip("Musluk çarkı (kapanınca döner)")] public Transform cark;
        [Tooltip("Altındaki kabın kimliği (içinde 'Su' ve 'Kopuk' parçaları)")] public string kabKimlik = "legen";
        [Tooltip("Köpüğün açık suyla ulaşacağı ölçek çarpanı ve süresi")] public float kabarma = 1.35f, kabarmaSure = 30f;

        static readonly Color Su = new(0.66f, 0.84f, 0.96f), KopukRengi = new(0.97f, 0.97f, 0.95f);
        DokunEsya musluk; Transform kopuk; Vector3 kopukOlcek; float suY;
        Sequence dongu; Tween titre, kabar; DonguSesi ses; bool acik, kurulu;

        void Start()
        {
            musluk = GetComponent<DokunEsya>();
            if (musluk == null || agiz == null || akis == null) return;
            if (Etkilesimli.Bul(kabKimlik) is Etkilesimli kab)
            {
                kopuk = kab.transform.Find("Kopuk");
                var su = kab.transform.Find("Su");
                suY = su != null ? su.position.y : kab.transform.position.y + 0.1f;
            }
            else suY = Physics.Raycast(agiz.position, Vector3.down, out var h, 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ? h.point.y : 0f;
            if (kopuk != null) kopukOlcek = kopuk.localScale;
            float boy = Mathf.Max(0.05f, agiz.position.y - suY);
            akis.position = agiz.position;
            akis.localScale = new Vector3(1f, boy / Mathf.Max(0.01f, akis.parent.lossyScale.y), 1f);
            musluk.degisti.AddListener(a => Ayarla(a, false));
            kurulu = true;
            Ayarla(musluk.acik, true);
        }

        void Ayarla(bool ac, bool ilk)
        {
            if (!kurulu || (!ilk && ac == acik)) return;
            acik = ac;
            titre.Stop(); kabar.Stop(); dongu.Stop();
            if (ac)
            {
                akis.gameObject.SetActive(true);
                titre = Tween.Custom(this, 1f, 0.78f, 0.22f, (m, v) => m.akis.localScale = new Vector3(v, m.akis.localScale.y, v), Ease.InOutSine, -1, CycleMode.Yoyo);
                if (kopuk != null)
                {
                    if (ilk) kopuk.localScale = kopukOlcek * 0.75f;
                    kabar = Tween.Scale(kopuk, kopukOlcek * kabarma, kabarmaSure, Ease.OutSine);
                }
                dongu = Sequence.Create(-1).ChainDelay(0.2f).ChainCallback(this, m => m.Sicrat());
                ses ??= new DonguSesi(transform, "Sesler/Fiskiye", 0.32f, 0.8f, 8f);
                ses.Konum(agiz.position); ses.Ac(ilk ? 0.8f : 0.3f);
                return;
            }
            ses?.Kapa(0.5f);
            if (ilk) { akis.gameObject.SetActive(false); return; }
            // şerit incelip kesilir, son damlalar düşer, çark döner
            float y0 = akis.localScale.y;
            Tween.Custom(this, akis.localScale.x, 0f, 0.35f, (m, v) => m.akis.localScale = new Vector3(v, y0, v), Ease.InQuad)
                .OnComplete(this, m => { if (!m.acik) m.akis.gameObject.SetActive(false); });
            for (int i = 0; i < 3; i++) Tween.Delay(this, 0.25f + i * 0.3f, m => Parcacik.Ucur(m.agiz.position, new Vector3(m.agiz.position.x, m.suY, m.agiz.position.z), Su, 0.02f, 0.35f));
            if (cark != null) { var bas = cark.localRotation; Tween.Custom(cark, 0f, 540f, 0.7f, (t, v) => t.localRotation = bas * Quaternion.AngleAxis(v, Vector3.up), Ease.OutCubic); }
        }

        void Sicrat()
        {
            var y = BolumYoneticisi.Etkin;
            if (y != null && !y.Oynaniyor) return;
            var p = new Vector3(agiz.position.x, suY + 0.01f, agiz.position.z);
            Parcacik.Tutam(p, Su, 2, 0.28f, 0.22f, 0.022f, 0.45f);
            if (kopuk != null && Random.value < 0.35f) Parcacik.Tutam(p + Vector3.up * 0.02f, KopukRengi, 1, 0.18f, 0.25f, 0.03f, 0.8f);
        }

        void OnDestroy() { titre.Stop(); kabar.Stop(); dongu.Stop(); ses?.Durdur(); }
    }
}
