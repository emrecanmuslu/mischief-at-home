using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Köpük taşıran çamaşır makinesi (Seviye 44, kullanıcı kararı 2026-12-27): vana açıkken makine hafifçe titrer, motor uğultusu
    /// makineden (3B) gelir, kapağından taşan köpük kabarıp iner, yerdeki köpük gölü (KopukGolu) büyür. Vana (makinenin yanındaki
    /// duvar vanası, hortumla bağlı; DokunEsya kolluVana) kapanınca makine durur: titreme ve ses kesilir, taşma söner, göl büyümez.
    /// Update yok: titreme ve kabarma tek tween, damla döngüsü 0,5 sn'lik seyrek dizi (yalnız bölüm oynanırken).
    /// </summary>
    public class KopukMakinesi : MonoBehaviour
    {
        [Tooltip("Titreyen gövde (model parçaları)")] public Transform makine;
        [Tooltip("Kapaktan taşan köpük")] public Transform tasma;
        [Tooltip("Makineyi besleyen vana (kapanınca makine durur)")] public DokunEsya vana;

        static readonly Color Beyaz = new(0.97f, 0.97f, 0.95f);
        bool calisiyor, kurulu; Tween titre, kabar; Sequence dongu; DonguSesi ses; Vector3 makineYer, tasmaOlcek;
        public bool Calisiyor => calisiyor;

        void Start()
        {
            if (vana == null) vana = GetComponentInChildren<DokunEsya>();
            if (makine == null || tasma == null || vana == null) return;
            makineYer = makine.localPosition; tasmaOlcek = tasma.localScale; kurulu = true;
            vana.degisti.AddListener(a => { if (a) Calis(); else Durdur(); });
            if (vana.acik) Calis();
        }

        void Calis()
        {
            if (!kurulu || calisiyor) return;
            calisiyor = true;
            tasma.gameObject.SetActive(true);
            // sıkma titreşimi: iki ayrı frekansta milimetrik sallantı (tek tween, 1 sn'de bir başa sarar)
            titre = Tween.Custom(this, 0f, 1f, 1f, (m, v) => m.makine.localPosition = m.makineYer + new Vector3(Mathf.Sin(v * Mathf.PI * 28f) * 0.0032f, Mathf.Abs(Mathf.Sin(v * Mathf.PI * 14f)) * 0.0012f, Mathf.Sin(v * Mathf.PI * 18f) * 0.0018f), Ease.Linear, -1);
            kabar = Tween.Scale(tasma, tasmaOlcek * 1.08f, 0.9f, Ease.InOutSine, -1, CycleMode.Yoyo);
            dongu = Sequence.Create(-1).ChainDelay(0.5f).ChainCallback(this, m => m.Damla());
            ses ??= new DonguSesi(transform, "Sesler/RobotSupurge", 0.42f, 0.9f, 8f);
            ses.Perde(0.55f); // süpürge motorundan kalın, boğuk bir makine uğultusu
            ses.Konum(makine.position + Vector3.up * 0.4f); ses.Ac(0.6f);
            Object.FindAnyObjectByType<KopukGolu>()?.Buyu();
        }

        void Durdur()
        {
            if (!kurulu || !calisiyor) return;
            calisiyor = false;
            titre.Stop(); kabar.Stop(); dongu.Stop();
            ses?.Kapa(0.9f);
            // motor durur: gövde son bir kez sarsılıp yerine oturur, taşan köpük biraz söner (yerinde kalır)
            makine.localPosition = makineYer;
            Tween.PunchLocalPosition(makine, new Vector3(0.006f, 0f, 0f), 0.35f, 8);
            Tween.Scale(tasma, tasmaOlcek * 0.85f, 0.8f, Ease.OutSine);
            Object.FindAnyObjectByType<KopukGolu>()?.Dur();
        }

        /// Köpük gölü üflenip bitince kapaktaki köpük de söner.
        public void Sondur()
        {
            if (!kurulu) return;
            kabar.Stop();
            Tween.Scale(tasma, Vector3.zero, 1.1f, Ease.InBack).OnComplete(this, m => m.tasma.gameObject.SetActive(false));
        }

        void Damla()
        {
            var y = BolumYoneticisi.Etkin;
            if (y != null && !y.Oynaniyor) return;
            Parcacik.Tutam(tasma.position + new Vector3(Random.Range(-0.06f, 0.06f), 0.05f, -0.03f), Beyaz, 1, 0.12f, 0.18f, 0.035f, 0.9f);
        }

        void OnDestroy() { titre.Stop(); kabar.Stop(); dongu.Stop(); ses?.Durdur(); }
    }
}
