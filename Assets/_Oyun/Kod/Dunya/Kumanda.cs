using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Pilli alet (birleştirme kalıbı, 2026-12-13): pil eşyası aletin pil yuvasına bırakılınca içine girer.
    /// Alete kısa dokununca: pilliyse çalışır (TV açılır, "Dokunuldu alet → calisti"), pilsizse boş tık ("pilsiz").
    /// Alet aynı zamanda sürüklenebilir eşyadır (taşınır). Update yok; olayla çalışır.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class Kumanda : MonoBehaviour, IDokunulur, IBaslangicDurumu
    {
        [Tooltip("Pilin bırakıldığı yer (aletin çocuğu, nokta yuva; yalnız pili kabul eder)")]
        public Yuva pilYuva;
        public string pil = "pil";
        public bool pilli;
        [Tooltip("Çalışınca açılan televizyon (kimlik)")]
        public string televizyon = "tv";
        SurukleEsya esya;

        void Awake() { esya = GetComponent<SurukleEsya>(); }
        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            if (pilli || o.tur != OlayTuru.Konuldu || pilYuva == null || o.yer != pilYuva.kimlik || o.esya != pil) return;
            pilli = true;
            if (Etkilesimli.Bul(pil) is SurukleEsya p)
            {
                // pil kapağın içine kayar ve kaybolur; alet kısa zıplar
                p.kilitli = true;
                var t = p.transform;
                Sequence.Create()
                    .Chain(Tween.Position(t, pilYuva.transform.position - Vector3.up * 0.01f, 0.15f, Ease.InQuad))
                    .Group(Tween.Scale(t, Vector3.zero, 0.18f, Ease.InBack))
                    .ChainCallback(t, x => x.gameObject.SetActive(false));
            }
            Tween.PunchScale(transform, Vector3.one * 0.08f, 0.3f, 6);
            Ses.Cal3B(Ses.Tur.Kapak, transform.position, 0.8f, 1.5f, 8f);
            Parcacik.Sac(transform.position + Vector3.up * 0.04f, new Color(1f, 0.86f, 0.45f), 4, 0.15f);
        }

        /// Başlangıç durumu "pilli" (Seviye 34, 2026-12-14): kumanda pilli başlar (tuzak: dokununca çizgi film başlar).
        public void BaslangicDurumu(string durum)
        {
            if (durum != "pilli") return;
            pilli = true;
            if (pilYuva != null) pilYuva.gameObject.SetActive(false);
        }

        public void Dokun()
        {
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.9f, pilli ? 1.2f : 0.8f, 8f);
            if (!pilli)
            {
                Tween.ShakeLocalRotation(transform, new Vector3(0, 12f, 0), 0.3f, 12);
                Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "pilsiz");
                return;
            }
            if (Etkilesimli.Bul(televizyon) is Televizyon tv) tv.Ac();
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "calisti");
        }
    }
}
