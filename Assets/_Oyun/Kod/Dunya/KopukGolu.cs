using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yerdeki köpük gölü (Seviye 44): makine çalıştıkça yavaşça büyür (KopukMakinesi.Buyu/Dur). Saç kurutma makinesinin havası
    /// (aynı nesnedeki AkisHedefi) değince: makine hâlâ çalışıyorsa köpük her yere savrulur (tuzak; bölüm verisi kaza yazar),
    /// makine durmuşsa köpük üflenip söner: kabarcıklar uçuşur, göl küçülerek kaybolur, kapaktaki köpük de söner.
    /// Update yok; her şey tek tween ya da kısa dizi.
    /// </summary>
    public class KopukGolu : MonoBehaviour, IMekanikSonucu
    {
        [Tooltip("Büyüyen/küçülen göl (köpük topakları)")] public Transform gol;
        [Tooltip("Başlangıç boyu (tam boyun oranı) ve makine çalışırken tam boya varma süresi")] public float baslangic = 0.6f, buyumeSure = 45f;

        static readonly Color Beyaz = new(0.97f, 0.97f, 0.95f);
        Vector3 olcek; Tween buyu; bool bitti; AudioClip kabarcik;

        void Awake()
        {
            if (gol == null) gol = transform;
            olcek = gol.localScale; gol.localScale = olcek * baslangic;
        }

        void Start() { if (Object.FindAnyObjectByType<KopukMakinesi>() is KopukMakinesi m && m.Calisiyor) Buyu(); }

        public void Buyu() { if (!bitti && !buyu.isAlive) buyu = Tween.Scale(gol, olcek, buyumeSure, Ease.OutSine); }
        public void Dur() => buyu.Stop();

        public void MekanikBitti(string olay)
        {
            if (bitti) return;
            var m = Object.FindAnyObjectByType<KopukMakinesi>();
            if (m != null && m.Calisiyor) Savur(); else Son(m);
        }

        /// Makine durmadan köpük bitmez: hava köpüğü her yere savurur (topaklar dört yana uçar, göl kabarır).
        void Savur()
        {
            var p = transform.position + Vector3.up * 0.08f;
            KopukEfekti.Patlat(p, Beyaz, 14, 1.3f);
            Tween.Delay(this, 0.22f, g => KopukEfekti.Patlat(g.transform.position + Vector3.up * 0.1f, Beyaz, 10, 1.1f));
            Tween.PunchScale(gol, olcek * 0.18f, 0.5f, 6);
            Ses_(1f);
        }

        /// Makine durmuşken: köpük üflenip söner, kabarcıklar uçuşur, göl küçülerek kaybolur.
        void Son(KopukMakinesi m)
        {
            bitti = true; buyu.Stop();
            for (int i = 0; i < 6; i++)
                Tween.Delay(this, i * 0.2f, g =>
                {
                    var r = Random.insideUnitCircle * 0.3f * g.gol.localScale.x / Mathf.Max(0.01f, g.olcek.x);
                    var q = g.transform.position + new Vector3(r.x, 0.06f, r.y);
                    Baloncuk.Ufle(q, Vector3.up * 0.45f, 3, 0.3f, 0.03f, 0.07f, false);
                    Parcacik.Tutam(q, Beyaz, 2, 0.35f, 0.3f, 0.04f, 0.7f);
                });
            Tween.Scale(gol, Vector3.zero, 1.6f, Ease.InCubic, startDelay: 0.15f).OnComplete(this, g => g.gol.gameObject.SetActive(false));
            if (m != null) m.Sondur();
            Ses_(0.8f);
        }

        void Ses_(float gurluk)
        {
            kabarcik ??= Resources.Load<AudioClip>("Sesler/Kopuk/kabarcik_1");
            if (kabarcik != null) Ses.Klip3B(kabarcik, transform.position, gurluk, Random.Range(0.9f, 1.1f), 8f);
        }
    }
}
