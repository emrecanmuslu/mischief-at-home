using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Baloncuk şişesi (Seviye 6, birleştirme kalıbı): üfleme çubuğu şişenin ağzına (çubuk yuvası) bırakılınca çubuk şişeye
    /// takılır; şişe "hazır" olur ve kimliği hazirKimlik'e döner (bölüm verisi çubuksuz şişeyi "sise", hazırını "baloncuk" diye tanır).
    /// Kısa dokunuş: hazırsa baloncuk üfler ("Dokunuldu baloncuk → ufuruldu"), değilse boş sallanır ("cubuksuz").
    /// Şişe aynı zamanda sürüklenebilir eşyadır. Update yok; olayla çalışır.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class BaloncukSisesi : MonoBehaviour, IDokunulur
    {
        [Tooltip("Çubuğun bırakıldığı yer (şişenin ağzı; nokta yuva, yalnız çubuğu kabul eder)")]
        public Yuva cubukYuva;
        [Tooltip("Takılınca görünen çubuk (şişenin kendi parçası, başta gizli)")]
        public GameObject takiliCubuk;
        public string cubuk = "cubuk";
        [Tooltip("Çubuk takılınca şişenin yeni kimliği")]
        public string hazirKimlik = "baloncuk";
        public bool hazir;
        [Tooltip("İki üfleme arası en az süre (sn): baloncuk yağmuru olmasın")]
        public float bekleme = 0.8f;

        SurukleEsya esya; float sonUfleme = -10f;

        void Awake()
        {
            esya = GetComponent<SurukleEsya>();
            if (takiliCubuk != null) takiliCubuk.SetActive(hazir);
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            if (hazir || o.tur != OlayTuru.Konuldu || cubukYuva == null || o.yer != cubukYuva.kimlik || o.esya != cubuk) return;
            hazir = true;
            if (Etkilesimli.Bul(cubuk) is SurukleEsya c)
            {
                // yuvaya oturma (0,2 sn + yaylanma) bitsin; çubuk şişenin ağzına kayıp kaybolur, şişenin kendi çubuğu belirir
                c.kilitli = true;
                var t = c.transform;
                Sequence.Create()
                    .ChainDelay(0.5f)
                    .Chain(Tween.Position(t, cubukYuva.transform.position, 0.12f, Ease.InQuad))
                    .Group(Tween.Scale(t, Vector3.zero, 0.15f, Ease.InBack))
                    .ChainCallback(t, x => x.gameObject.SetActive(false))
                    .ChainCallback(this, b => b.Takildi());
            }
            else Takildi();
        }

        void Takildi()
        {
            if (takiliCubuk != null)
            {
                takiliCubuk.SetActive(true);
                var o = takiliCubuk.transform.localScale;
                Tween.PunchScale(takiliCubuk.transform, o * 0.35f, 0.35f, 6);
            }
            Tween.PunchScale(transform, transform.localScale * 0.1f, 0.3f, 6);
            Ses.Cal3B(Ses.Tur.Kapak, transform.position, 0.8f, 1.5f, 8f);
            KopukEfekti.Ufle(Agiz(), 3); // takılır takılmaz minik baloncuklar: "çalışıyor" der
            esya.KimlikAyarla(hazirKimlik);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, hazirKimlik, "hazir");
        }

        /// Baloncukların çıktığı yer: takılı çubuğun halkası (yoksa şişenin ağzı).
        Vector3 Agiz() => takiliCubuk != null && takiliCubuk.activeSelf ? takiliCubuk.transform.position + Vector3.up * 0.15f
                                                                         : transform.position + Vector3.up * (esya.boy + 0.05f);

        public void Dokun()
        {
            if (esya == null || esya.kilitli || esya.kirikMi) return; // kapalı dolapta ya da çocuğun elinde
            if (!hazir)
            {
                Tween.ShakeLocalRotation(transform, new Vector3(0, 0, 14f), 0.3f, 12);
                Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.8f, 0.8f, 8f);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "cubuksuz");
                return;
            }
            if (Time.time - sonUfleme < bekleme) return;
            sonUfleme = Time.time;
            KopukEfekti.Ufle(Agiz(), 9);
            Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.7f, 1.6f, 10f); // üfleme
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "ufuruldu");
        }
    }
}
