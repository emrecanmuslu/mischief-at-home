using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Projeksiyonlu çalar saat (Seviye 80 gizlisi, 2026-12-20): pil saatin pil yuvasına bırakılınca içine kayar, mercek döner ve
    /// tavana yıldızlar yansır (saatten tavana süzülen ışık noktaları, sonsuz yumuşak döngü). Update yok; olayla çalışır.
    /// </summary>
    public class ProjeksiyonSaati : MonoBehaviour
    {
        public string pil = "pil", pilYuva = "saatPil";
        public Transform mercek;
        [Tooltip("Tavanın yüksekliği (dünya y)")] public float tavanY = 2.6f;
        bool calisti; Sequence galaksi; Tween don;
        static readonly Color[] Yildiz = { new(1f, 0.92f, 0.62f), new(0.72f, 0.82f, 1f), new(0.98f, 0.78f, 0.86f) };

        void OnEnable() => Olaylar.Oldu += Dinle;
        void OnDisable() { Olaylar.Oldu -= Dinle; galaksi.Stop(); don.Stop(); }

        void Dinle(Olay o)
        {
            if (calisti || o.tur != OlayTuru.Konuldu || o.esya != pil || o.yer != pilYuva) return;
            calisti = true;
            if (Etkilesimli.Bul(pil) is SurukleEsya p)
            {
                p.kilitli = true; var t = p.transform;
                Sequence.Create()
                    .Chain(Tween.Position(t, transform.position + Vector3.up * 0.05f, 0.15f, Ease.InQuad))
                    .Group(Tween.Scale(t, Vector3.zero, 0.18f, Ease.InBack))
                    .ChainCallback(t, x => x.gameObject.SetActive(false));
            }
            Tween.PunchScale(transform, Vector3.one * 0.1f, 0.3f, 6);
            Ses.Cal3B(Ses.Tur.Isilti, transform.position, 0.8f, 1f, 10f);
            Titresim.Cal(Titresim.Tur.Hafif);
            if (mercek != null) don = Tween.LocalRotation(mercek, mercek.localRotation * Quaternion.Euler(0, 180f, 0), 4f, Ease.Linear, -1, CycleMode.Incremental);
            // yıldızlar: mercekten tavana süzülür, tavanda bir an parlar
            galaksi = Sequence.Create(-1).ChainDelay(0.22f).ChainCallback(this, s => s.Yildizla());
        }

        void Yildizla()
        {
            var bas = (mercek != null ? mercek.position : transform.position) + Vector3.up * 0.06f;
            var r = Random.insideUnitCircle * 1.6f;
            var hedef = new Vector3(transform.position.x + r.x, tavanY, transform.position.z + r.y - 0.8f);
            Parcacik.Ucur(bas, hedef, Yildiz[Random.Range(0, Yildiz.Length)], 0.035f, 0.9f);
        }
    }
}
