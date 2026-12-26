using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Oyuncak metal dedektör (Dünya 3, M3-2, 2026-12-19): eldeyken en yakın açılmamış hedefe uzaklık ölçülür; yaklaştıkça bip sıklaşır,
    /// LED yeşil → sarı → kırmızı döner, halka nabız atar, hafif titreşir (sessiz oynanışta da okunur). Update yalnız elde iken iş yapar;
    /// raycast yok, 3–4 noktayla mesafe karşılaştırması. Noktalara dokunmak DedektorNokta'da.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class Dedektor : MonoBehaviour, ITestCozum
    {
        public float algilamaMenzil = 1.35f, tamYakinlik = 0.38f;
        public Renderer ledIsik; public Transform halkaDalga;
        SurukleEsya esya; float sonraki; MaterialPropertyBlock mpb; Vector3 halkaOlcek;
        static readonly int Renk = Shader.PropertyToID("_BaseColor");

        void Awake()
        {
            esya = GetComponent<SurukleEsya>(); mpb = new MaterialPropertyBlock();
            if (halkaDalga != null) { halkaOlcek = halkaDalga.localScale; halkaDalga.gameObject.SetActive(false); }
            Led(new Color(0.3f, 0.35f, 0.3f));
        }

        void Led(Color c) { if (ledIsik == null) return; ledIsik.GetPropertyBlock(mpb); mpb.SetColor(Renk, c); ledIsik.SetPropertyBlock(mpb); }

        void Update()
        {
            if (!esya.Tutuluyor) { if (sonraki > 0f) { sonraki = 0f; Led(new Color(0.3f, 0.35f, 0.3f)); } return; }
            if (Time.time < sonraki) return;
            var p = transform.position; float en = float.MaxValue;
            foreach (var n in DedektorNokta.Hepsi)
            {
                if (n.acildi || !n.hedef) continue;
                var d = n.transform.position - p; d.y = 0f;
                en = Mathf.Min(en, d.magnitude);
            }
            float yakin = en == float.MaxValue ? 0f : 1f - Mathf.Clamp01((en - tamYakinlik) / (algilamaMenzil - tamYakinlik));
            sonraki = Time.time + Mathf.Lerp(0.65f, 0.11f, yakin);
            if (yakin <= 0f) { Led(new Color(0.25f, 0.6f, 0.3f)); return; }
            Dunya23Ses.Cal3B("dedektor_bip", Ses.Tur.Tik, p, 0.35f + yakin * 0.4f, 0.9f + yakin * 0.9f, 8f);
            Titresim.Cal(Titresim.Tur.Hafif, 0.2f + yakin * 0.7f);
            Led(yakin < 0.5f ? Color.Lerp(new Color(0.3f, 0.85f, 0.35f), new Color(1f, 0.85f, 0.2f), yakin * 2f) : Color.Lerp(new Color(1f, 0.85f, 0.2f), new Color(1f, 0.25f, 0.2f), (yakin - 0.5f) * 2f));
            if (halkaDalga != null)
            {
                halkaDalga.gameObject.SetActive(true);
                Tween.StopAll(halkaDalga);
                Tween.Scale(halkaDalga, halkaOlcek * 0.4f, halkaOlcek * (1f + yakin), 0.3f, Ease.OutQuad).OnComplete(halkaDalga, h => h.gameObject.SetActive(false));
            }
        }

        /// Otomatik test: önce şu anki durumun asıl geçişini açan hedef (Seviye 116: robotlu tepe3; pusulalı tepe2 gizli bitiştir),
        /// yoksa ilk açılmamış hedef. Eskiden listedeki ilk hedef açılıyordu: gizli bitiş noktası açılınca adım "yapıldı ama tamam
        /// sayılmıyor" görünüyordu (ipucu denetimi, 2026-12-26).
        public void TestCoz()
        {
            var y = BolumYoneticisi.Etkin; var l = new List<DedektorNokta>(DedektorNokta.Hepsi);
            if (y != null) foreach (var n in l) if (n.hedef && !n.acildi && y.AsilGecis(n.kimlik, "bulundu")) { n.Ac(); return; }
            foreach (var n in l) if (n.hedef && !n.acildi) { n.Ac(); return; }
        }
    }
}
