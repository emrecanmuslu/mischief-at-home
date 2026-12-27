using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Pilli alet (birleştirme kalıbı, 2026-12-13): pil eşyası aletin pil yuvasına bırakılınca içine girer.
    /// Alete kısa dokununca: pilliyse çalışır (TV açılır, "Dokunuldu alet → calisti"; TV açıksa kapanır, "tvKapatti"), pilsizse boş tık ("pilsiz").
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
        SurukleEsya esya; Renderer pilKapagi; Color kapakRenk; Tween kapakTw; PopUpTetik kapakTetik;
        /// Vidalı pil kapağının açılma penceresi (robot; yoksa null).
        public PopUpTetik KapakTetik => kapakTetik;

        void Awake()
        {
            esya = GetComponent<SurukleEsya>();
            foreach (var pt in GetComponentsInChildren<PopUpTetik>(true)) if (pt.name == "PilKapagi") { kapakTetik = pt; break; }
            // pil kapağı: eski kutu parça (Kutu3B) ya da hazır modelin parçası (ModelRengi), hangi derinlikte olursa (2026-12-15)
            foreach (var t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name != "PilKapagi") continue;
                if (t.TryGetComponent<Kutu3B>(out var kb)) kapakRenk = kb.renk; else if (t.TryGetComponent<ModelRengi>(out var mr)) kapakRenk = mr.renk; else continue;
                pilKapagi = t.GetComponent<Renderer>(); break;
            }
        }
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

        /// Pilsiz dokunuş (2026-12-15, Seviye 4): boş pil yuvası üç kez sarı yanıp söner, "boş" bir ret sesi (kumandadan, 3B).
        void PilYokGoster()
        {
            Ses.Cal3B(Ses.Tur.Ret, transform.position, 0.6f, 0.8f, 8f);
            if (pilKapagi == null) return;
            kapakTw.Stop();
            var sari = new Color(1f, 0.82f, 0.25f);
            kapakTw = Tween.Custom(this, 0f, 1f, 0.28f, (a, x) => Parca.CanliBoya(a.pilKapagi, Color.Lerp(a.kapakRenk, sari, x)), Ease.InOutSine, 6, CycleMode.Yoyo)
                .OnComplete(this, a => Parca.Boya(a.pilKapagi, a.kapakRenk));
            Parcacik.Sac(pilKapagi.transform.position + Vector3.up * 0.03f, sari, 3, 0.1f);
        }

        public void Dokun()
        {
            // vidalı pil kapağı (robot; gece denetimi 2026-12-27): sürükleme çarpıştırıcısı kapağın önünü örttüğü için parmak hep robota değiyordu
            // ve "pilsiz" tıkı çalıyordu, kapak açılamıyordu. Kapak açılmadıysa robota dokunuş kapağın vida penceresini açar.
            if (!pilli && kapakTetik != null && !kapakTetik.Bitti && kapakTetik.isActiveAndEnabled) { kapakTetik.Dokun(); return; }
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.9f, pilli ? 1.2f : 0.8f, 8f);
            if (!pilli)
            {
                Tween.ShakeLocalRotation(transform, new Vector3(0, 12f, 0), 0.3f, 12);
                PilYokGoster();
                Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "pilsiz");
                return;
            }
            // açık televizyonu kapatır (Seviye 76, 2026-12-20: gece çizgi filmi "delil"), kapalıysa açar
            if (Etkilesimli.Bul(televizyon) is Televizyon tv && tv.acik) { tv.Kapat(); Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "tvKapatti"); return; }
            // kamera televizyona döner (kadrajda değilse), açılışı görülür, sonra geri gelir (mobil test 3, 2026-12-22)
            if (Etkilesimli.Bul(televizyon) is Televizyon tv2)
            {
                var kam = EvKamerasi.Etkin;
                if (kam != null && kam.UzakEtkiGoster(tv2.EkranMerkezi, 1.9f))
                {
                    Tween.Delay(this, 0.5f, k => { tv2.Ac(); Olaylar.Yayinla(OlayTuru.Dokunuldu, k.esya.kimlik, "calisti"); });
                    return;
                }
                tv2.Ac();
            }
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, "calisti");
        }
    }
}
