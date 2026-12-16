using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Taşınabilir kedi mama kabı (sistem 9 "hayvanı besle → yolu kessin", Bölüm 2 · Seviye 13, 2026-12-14; sonraki bölümler de kullanır).
    /// Kabın içindeki yuvaya mama paketi konunca paket kabın üstünde eğilip dökülür, kapta mama belirir ("Dokunuldu kap doldu");
    /// kedi kaba gelir, başını eğip yer. Kap oyuncu tarafından taşınırsa kedi yemeyi bırakır, kap yeniden konunca peşinden gelir.
    /// Kap 'yolYuvasi' yuvasındayken kedi yemeye başlarsa "Dokunuldu kap yolKesti" yayınlanır: kedi yolun ortasında yiyor
    /// (çocuk geçerken durup onu sever). Update yok: olaylar + kedinin varış geri çağrısı.
    /// </summary>
    public class KediKabi : MonoBehaviour
    {
        [Tooltip("Kabın içindeki mama yuvası (yalnız mama paketi)")]
        public Yuva yuva;
        [Tooltip("Kapta beliren mama taneleri (başta kapalı)")]
        public GameObject mama;
        public string paket = "mama", kedi = "kedi";
        [Tooltip("Kedi bu yuvadaki kapta yerse yolu keser (boş = yok)")]
        public string yolYuvasi = "kapiOnu";
        [Tooltip("Çocuğun gittiği yer: kap yuvada olmasa da çocukla bu hedef arasındaki yolun üstündeyse yol kesilmiş sayılır (2026-12-16, " +
                 "Seviye 13: çocuk kameradan uzaklaşarak yürüdüğü için kabı tam halkaya koymak zordu)")]
        public string yolHedef = "disKapi";
        [Tooltip("Kabın yola en çok bu kadar yanda (m) olması yeter")] public float yolGenisligi = 0.6f;
        public Color taneRengi = new(0.60f, 0.40f, 0.24f);

        SurukleEsya esya; Sequence dizi; bool doldu, kesti;

        void Awake() => esya = GetComponent<SurukleEsya>();
        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; dizi.Stop(); }

        string Kimlik => esya != null ? esya.kimlik : "kediKabi";

        void OlayGeldi(Olay o)
        {
            if (!doldu && o.tur == OlayTuru.Konuldu && yuva != null && o.yer == yuva.kimlik && o.esya == paket) { Doldur(); return; }
            if (!doldu || o.esya != Kimlik) return;
            var hv = Etkilesimli.Bul(kedi) as Hayvan;
            if (hv == null) return;
            // kap elden kaldırıldı: kedi yemeyi bırakır, oturup bekler; kap konunca yine gelir
            if (o.tur == OlayTuru.Alindi) hv.YemeyiBirak();
            else if (o.tur == OlayTuru.Konuldu) Tween.Delay(this, 0.4f, k => k.KediGelsin());
        }

        void Doldur()
        {
            if (!(Etkilesimli.Bul(paket) is SurukleEsya e)) return;
            doldu = true;
            e.kilitli = true; // döküldü: paket artık alınmaz
            var t = e.transform;
            var kab = transform.position;
            var yan = kab + transform.right * 0.22f; yan.y = 0f;
            dizi = Sequence.Create()
                .ChainDelay(0.35f)
                .Chain(Tween.Position(t, kab + Vector3.up * 0.22f, 0.2f, Ease.OutQuad))
                .Chain(Tween.Rotation(t, Quaternion.LookRotation(transform.forward, Vector3.up) * Quaternion.Euler(0f, 0f, 115f), 0.3f, Ease.OutQuad))
                .ChainCallback(this, k =>
                {
                    Parcacik.Sac(k.transform.position + Vector3.up * 0.12f, k.taneRengi, 10, 0.35f);
                    Ses.Cal3B(Ses.Tur.Sur, k.transform.position, 0.5f, 1.4f, 8f);
                    if (k.mama != null)
                    {
                        k.mama.SetActive(true);
                        var s = k.mama.transform.localScale; k.mama.transform.localScale = new Vector3(s.x, s.y * 0.2f, s.z);
                        Tween.Scale(k.mama.transform, s, 0.45f, Ease.OutBack);
                    }
                })
                .Chain(Tween.ShakeLocalRotation(t, new Vector3(0f, 0f, 12f), 0.5f, 10))
                .ChainCallback(this, k =>
                {
                    // boş paket kabın yanına yatar (dizinin dışında: YereKoy paketin iç içe tween'lerini durdurur)
                    Tween.Delay(e, 0.05f, p => p.YereKoy(yan, 0.3f));
                    Olaylar.Yayinla(OlayTuru.Dokunuldu, k.Kimlik, "doldu");
                    Ses.Cal3B(Ses.Tur.Kedi, k.transform.position + Vector3.up * 0.2f, 0.6f, 1.1f, 12f);
                    // boş paket yere insin: kedi onu basamak sanıp üstüne sıçramasın
                    Tween.Delay(k, 0.45f, kk => kk.KediGelsin());
                });
        }

        void KediGelsin()
        {
            if (esya != null && esya.Tutuluyor) return;
            if (!(Etkilesimli.Bul(kedi) is Hayvan hv) || !hv.gameObject.activeInHierarchy) return;
            hv.YemeGit(transform, Yiyor);
        }

        /// Kap çocuğun önünde, hedefe giden yolun üstünde mi (yatay; çocuğun arkasında kalan sayılmaz).
        bool YolUstunde()
        {
            if (string.IsNullOrEmpty(yolHedef) || !(Etkilesimli.Bul(yolHedef) is Etkilesimli h)) return false;
            var c = FindAnyObjectByType<Cocuk>(); if (c == null) return false;
            Vector2 a = new(c.transform.position.x, c.transform.position.z), z = new(h.transform.position.x, h.transform.position.z),
                    p = new(transform.position.x, transform.position.z);
            Vector2 d = z - a; float boy2 = d.sqrMagnitude; if (boy2 < 0.01f) return false;
            float t = Vector2.Dot(p - a, d) / boy2;
            if (t < 0.05f || t > 1.05f) return false;
            return Vector2.Distance(p, a + d * Mathf.Clamp01(t)) <= yolGenisligi;
        }

        /// Kedi kabın başında yemeye başladı: kap yolun üstündeyse yolu kesti.
        void Yiyor()
        {
            if (kesti || string.IsNullOrEmpty(yolYuvasi) || esya == null) return;
            var b = esya.Bulundugu;
            if ((b == null || b.kimlik != yolYuvasi) && !YolUstunde()) return;
            kesti = true;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, Kimlik, "yolKesti");
        }
    }
}
