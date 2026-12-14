using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sv32 "Yağmur Geliyor" (2026-12-14): bahçeye yağmur iner. Gün yavaş yavaş kararır ve maviye döner (güneş + ortam ışığı),
    /// uzakta gök gürler (kısa şimşek parlaması + uzak, kalın gümbürtü; dünyada uzak bir noktadan 3B), damlalar giderek
    /// çoğalır (önceden kurulmuş havuz: yeni nesne üretilmez), yerde küçük sıçramalar olur.
    /// Işık tek bir döngüyle yazılır (karartma + şimşek); bölüm kapanınca ışık eski haline döner.
    /// Update yok: PrimeTween döngüleri yalnız bu bileşen etkinken çalışır.
    /// </summary>
    public class B4_Yagmur : MonoBehaviour
    {
        [Tooltip("Damla havuzu: altındaki her parça bir damla (başta kapalı)")]
        public Transform damlalar;
        [Tooltip("Tam kararma süresi (sn)")]
        public float koyulasma = 26f;
        [Range(0.2f, 1f)] public float enKoyu = 0.5f;
        [Tooltip("Yağmurun düştüğü alan (dünya: x min, x max, z min, z max)")]
        public Vector4 alan = new(-2.3f, 2.3f, -2.3f, 2.25f);
        public float tepe = 3.4f;
        public Color suRengi = new(0.62f, 0.78f, 0.95f);
        [Tooltip("Gök gürültüsünün geldiği uzak nokta (dünya)")]
        public Vector3 gokYeri = new(3f, 9f, 14f);

        Light gunes; float g0; Color a0, a1, a2; bool kayitli; float bas, simsek;
        Tween isik; Sequence gok, sicrama; Tween[] dusus; // damla başına tek canlı tween (düşüş ya da bekleme): bölüm kapanınca hepsi durur
        static readonly Color Mavi = new(0.80f, 0.88f, 1f);

        void Start()
        {
            var y = BolumYoneticisi.Etkin;
            gunes = y != null ? y.gunes : null;
            if (gunes != null) g0 = gunes.intensity;
            a0 = RenderSettings.ambientSkyColor; a1 = RenderSettings.ambientEquatorColor; a2 = RenderSettings.ambientGroundColor;
            kayitli = true; bas = Time.time;
            isik = Tween.Custom(this, 0f, 1f, 1f, (k, _) => k.Isik(), Ease.Linear, -1);
            gok = Sequence.Create(-1).ChainDelay(6f).ChainCallback(this, k => k.Gurle()).ChainDelay(5f);
            sicrama = Sequence.Create(-1).ChainDelay(0.3f).ChainCallback(this, k => k.Sicra());
            if (damlalar == null) return;
            // damlalar sırayla devreye girer: yağmur çiseleyerek başlar, ~koyulaşma süresinde bastırır
            int n = damlalar.childCount;
            dusus = new Tween[n];
            for (int i = 0; i < n; i++)
            {
                var d = damlalar.GetChild(i);
                d.gameObject.SetActive(false);
                float gec = (i < 6 ? i * 0.4f : 2f + (float)i / n * koyulasma * 0.8f) + Random.value * 0.5f;
                dusus[i] = Tween.Delay(d, gec, x => Dus(x));
            }
        }

        void OnDisable()
        {
            isik.Stop(); gok.Stop(); sicrama.Stop();
            if (dusus != null) foreach (var t in dusus) t.Stop();
            if (!kayitli) return;
            if (gunes != null) gunes.intensity = g0;
            RenderSettings.ambientSkyColor = a0; RenderSettings.ambientEquatorColor = a1; RenderSettings.ambientGroundColor = a2;
        }

        float Koyuluk => Mathf.Clamp01((Time.time - bas) / Mathf.Max(1f, koyulasma));

        /// Karartma + şimşek: güneş ve ortam ışığı tek yerden yazılır.
        void Isik()
        {
            float u = Mathf.SmoothStep(0f, 1f, Koyuluk);
            simsek = Mathf.MoveTowards(simsek, 0f, Time.deltaTime * 3.5f);
            float k = Mathf.Lerp(1f, enKoyu, u);
            if (gunes != null) gunes.intensity = g0 * (k + simsek * 0.8f);
            var renk = Color.Lerp(Color.white, Mavi, u) * (Mathf.Lerp(1f, 0.68f, u) + simsek * 0.45f);
            RenderSettings.ambientSkyColor = a0 * renk; RenderSettings.ambientEquatorColor = a1 * renk; RenderSettings.ambientGroundColor = a2 * renk;
        }

        /// Uzakta şimşek ve gök gürültüsü: önce ışık, ışık hızından sonra ses (1,2 sn gecikmeli, kalın ve kısık).
        void Gurle()
        {
            simsek = 0.5f + 0.5f * Koyuluk;
            Tween.Delay(this, 1.2f, k => Ses.Cal3B(Ses.Tur.Kaza, k.gokYeri, 0.35f + 0.25f * k.Koyuluk, 0.35f, 60f));
        }

        /// Bir damla: tepeden yere düşer, yerde sıçrar, başka bir yerden yine düşer (döngü).
        void Dus(Transform d)
        {
            if (d == null || !isActiveAndEnabled) return;
            var p = new Vector3(Random.Range(alan.x, alan.y), tepe, Random.Range(alan.z, alan.w));
            // kameranın dibindeki köşeye düşmesin (göze iri görünür)
            if (p.x < -1.7f && p.z < -1.7f) p.x += 1.2f;
            d.position = p;
            d.gameObject.SetActive(true);
            float sure = 0.5f + Random.value * 0.12f;
            var t = Tween.Custom(d, tepe, 0f, sure, (x, y) => { var q = x.position; q.y = y; x.position = q; }, Ease.InQuad)
                .OnComplete(this, k => k.Dus(d));
            // eski kayıt temizliği bekleyen ilk damlaların gecikmelerini de listeden atıyordu: bölüm kapanınca durmuyor,
            // sonraki seviyede silinmiş damlaya düşüp konsola hata yazıyordu (Seviye 33, 2026-12-15)
            int i = d.GetSiblingIndex();
            if (dusus != null && i < dusus.Length) dusus[i] = t;
        }

        void Sicra()
        {
            float u = Koyuluk;
            if (Random.value > 0.35f + u * 0.6f) return;
            var p = new Vector3(Random.Range(alan.x, alan.y), 0.03f, Random.Range(alan.z, alan.w));
            Parcacik.Sac(p, suRengi, 2, 0.18f);
        }
    }
}
