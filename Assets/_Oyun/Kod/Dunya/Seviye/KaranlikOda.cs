using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Karanlık + ışık konisi (sistem 12, Seviye 35, 2026-12-14). Bölüm başında gece ışığı iyice kısılır; yalnız ışık alanındaki
    /// eşyalar tutulur ve dokunulur: bu nesnenin çevresi (gece lambası, yarıçap) ve yanan fenerin konisi. Karanlıktaki eşyaya
    /// basınca kısık, boş bir tık çalar (eşya yerinden oynamaz). Denetim Dokunma.Gorunur ile yapılır: yalnız basışta çalışır,
    /// Update yok. Fener yanınca (Dokunuldu fener → calisti) koni etkinleşir.
    /// </summary>
    public class KaranlikOda : MonoBehaviour
    {
        [Tooltip("Ana ay ışığının gece değerine çarpanı")]
        [Range(0f, 1f)] public float gunesCarpan = 0.35f;
        [Tooltip("Ortam ışığının gece değerine çarpanı")]
        [Range(0f, 1f)] public float ortamCarpan = 0.45f;
        [Tooltip("Bu nesnenin çevresinde (yatay, metre) eşyalar görünür ve elle tutulur")]
        public float yaricap = 1.35f;
        [Tooltip("Lambanın sıcak ışığı (görüntü için; alan yarıçapla ölçülür)")]
        public Light isik;
        [Tooltip("Konisi ışık alanı sayılan fener (kimlik)")]
        public string fener = "fener";

        Light fenerIsigi; bool fenerYandi;

        void OnEnable()
        {
            Dokunma.Gorunur = Gorunur; Dokunma.KaranlikDokunus = BosTik;
            Olaylar.Oldu += OlayGeldi;
        }

        void OnDisable()
        {
            if (Dokunma.Gorunur == (System.Func<Component, bool>)Gorunur) Dokunma.Gorunur = null;
            if (Dokunma.KaranlikDokunus == (System.Action<Vector3>)BosTik) Dokunma.KaranlikDokunus = null;
            Olaylar.Oldu -= OlayGeldi;
            if (isik != null) Tween.StopAll(isik);
        }

        void Start()
        {
            var by = BolumYoneticisi.Etkin;
            if (by != null && by.gunes != null) by.gunes.intensity *= gunesCarpan;
            RenderSettings.ambientSkyColor *= ortamCarpan; RenderSettings.ambientEquatorColor *= ortamCarpan; RenderSettings.ambientGroundColor *= ortamCarpan;
            GeceGorusu.Yenile(); // gece görüşü karanlığı güçlendirir: görünüş öbür gece bölümleriyle aynı
            KaynakGoster();
            if (isik != null) { float g = isik.intensity; isik.intensity = 0f; Tween.LightIntensity(isik, g, 0.8f, Ease.OutQuad); }
        }

        /// TestFlight (2026-12-27, Seviye 35, kullanıcı: "yatağın yanındaki ışık parlaması ne?"): ışık havada (0,9 m) asılı, kaynağı
        /// prizdeki küçük gece lambası görünmüyordu. Işık lambanın önüne iner, lambanın bulutu sıcak ışıyarak yanar: parıltının gece
        /// lambası olduğu (ve çevresinin aydınlık, elle tutulur alan olduğu) okunur.
        void KaynakGoster()
        {
            var lamba = Etkilesimli.Bul("geceLambasi");
            if (lamba == null) return;
            var lt = lamba.transform;
            if (isik != null)
            {
                var disa = transform.position - lt.position; disa.y = 0f; // lambadan odaya doğru
                disa = disa.sqrMagnitude > 0.0001f ? disa.normalized : -lt.forward;
                isik.transform.position = lt.position + disa * 0.4f + Vector3.up * 0.25f; // duvardan uzak: duvarda yanık leke olmasın, lamba seçilsin
            }
            var renk = isik != null ? isik.color : new Color(1f, 0.80f, 0.52f);
            foreach (var r in lamba.GetComponentsInChildren<Renderer>())
            {
                if (r.name != "Bulut") continue;
                var m = r.material; // yalnız bu bölümün lambası: örnek malzeme
                m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
                m.SetColor("_EmissionColor", renk * 1.6f);
            }
        }

        void OlayGeldi(Olay o)
        {
            if (fenerYandi || o.tur != OlayTuru.Dokunuldu || o.esya != fener || o.yer != "calisti") return;
            fenerYandi = true;
            if (Etkilesimli.Bul(fener) is Etkilesimli f) fenerIsigi = f.GetComponentInChildren<Light>(true);
        }

        bool Gorunur(Component c)
        {
            if (c == null) return false;
            var p = c.transform.position;
            var d = p - transform.position; d.y = 0f;
            if (d.sqrMagnitude <= yaricap * yaricap) return true;
            if (fenerYandi && fenerIsigi != null && fenerIsigi.enabled)
            {
                var t = fenerIsigi.transform; var v = p - t.position;
                if (v.sqrMagnitude <= fenerIsigi.range * fenerIsigi.range && Vector3.Angle(t.forward, v) <= fenerIsigi.spotAngle * 0.5f) return true;
            }
            return false;
        }

        void BosTik(Vector3 p) => Ses.Cal3B(Ses.Tur.Tik, p, 0.35f, 0.6f, 6f);
    }
}
