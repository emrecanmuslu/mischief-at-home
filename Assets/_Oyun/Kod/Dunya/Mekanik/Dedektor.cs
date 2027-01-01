using System.Collections.Generic;
using PrimeTween;
using TMPro;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Oyuncak metal dedektör (Dünya 3, M3-2, 2026-12-19): eldeyken en yakın açılmamış hedefe uzaklık ölçülür; yaklaştıkça bip sıklaşır,
    /// LED yeşil → sarı → kırmızı döner, halka nabız atar, hafif titreşir (sessiz oynanışta da okunur). Update yalnız elde iken iş yapar;
    /// raycast yok, 3–4 noktayla mesafe karşılaştırması. Noktalara dokunmak DedektorNokta'da.
    /// Sessiz telefon (kullanıcı kararı 2026-12-31, S83): ses kapalıyken de okunsun diye her bipte üç görsel işaret, hep açık:
    /// (1) zeminde sonar halkası (başın altından yayılır, yeşil → sarı → kırmızı, yaklaştıkça geniş ve kalın, söner),
    /// (2) başın üstünden seken keçe "bip!" yazısı (yaklaştıkça büyür), (3) hedefin hemen üstündeyken o noktada kum taneleri
    /// zıplar ve altın kırıntı parlar. Hepsi havuzlu; yalnız bip anında iş yapar (bip başına tek aşağı ışın: zemin yüksekliği).
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class Dedektor : MonoBehaviour, ITestCozum
    {
        public float algilamaMenzil = 1.35f, tamYakinlik = 0.38f;
        public Renderer ledIsik; public Transform halkaDalga;
        SurukleEsya esya; float sonraki; MaterialPropertyBlock mpb; Vector3 halkaOlcek;
        static readonly int Renk = Shader.PropertyToID("_BaseColor");
        const int HalkaSayi = 6, YaziSayi = 4;
        MeshRenderer[] halkalar; int halkaSira;
        TMP_Text[] yazilar; int yaziSira; float sonYazi = -1f;
        static readonly RaycastHit[] isinlar = new RaycastHit[8];
        static readonly Color KumRenk = new(0.93f, 0.83f, 0.60f), Altin = new(1f, 0.86f, 0.35f);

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
            var p = transform.position; float en = float.MaxValue; DedektorNokta enYakin = null;
            foreach (var n in DedektorNokta.Hepsi)
            {
                if (n.acildi || !n.hedef) continue;
                var d = n.transform.position - p; d.y = 0f;
                float m = d.magnitude; if (m < en) { en = m; enYakin = n; }
            }
            float yakin = en == float.MaxValue ? 0f : 1f - Mathf.Clamp01((en - tamYakinlik) / (algilamaMenzil - tamYakinlik));
            sonraki = Time.time + Mathf.Lerp(0.65f, 0.11f, yakin);
            if (yakin <= 0f) { Led(new Color(0.25f, 0.6f, 0.3f)); return; }
            Dunya23Ses.Cal3B("dedektor_bip", Ses.Tur.Tik, p, 0.35f + yakin * 0.4f, 0.9f + yakin * 0.9f, 8f);
            Titresim.Cal(Titresim.Tur.Hafif, 0.2f + yakin * 0.7f);
            var renk = yakin < 0.5f ? Color.Lerp(new Color(0.3f, 0.85f, 0.35f), new Color(1f, 0.85f, 0.2f), yakin * 2f) : Color.Lerp(new Color(1f, 0.85f, 0.2f), new Color(1f, 0.25f, 0.2f), (yakin - 0.5f) * 2f);
            Led(renk);
            var bas = halkaDalga != null ? halkaDalga.position : p;
            Sonar(bas, yakin, renk);
            BipYazisi(bas, yakin, renk);
            if (yakin >= 0.85f && enYakin != null) KumKipirdar(enYakin.transform.position);
            if (halkaDalga != null)
            {
                halkaDalga.gameObject.SetActive(true);
                Tween.StopAll(halkaDalga);
                Tween.Scale(halkaDalga, halkaOlcek * 0.4f, halkaOlcek * (1f + yakin), 0.3f, Ease.OutQuad).OnComplete(halkaDalga, h => h.gameObject.SetActive(false));
            }
        }

        /// Zeminde sonar halkası: başın altındaki yüzeyde (kum, halı, yatak) küçükten büyür ve söner. Saydam düz renk, gölgesiz.
        void Sonar(Vector3 bas, float yakin, Color renk)
        {
            if (halkalar == null)
            {
                var ay = ArayuzAyarlari.Ornek; if (ay == null) return;
                var kok = new GameObject("DedektorSonar").transform;
                halkalar = new MeshRenderer[HalkaSayi];
                var mesh = MeshUretici.Halka(1f, 0.03f, 360f);
                for (int i = 0; i < HalkaSayi; i++)
                {
                    var g = new GameObject("SonarHalka"); g.transform.SetParent(kok, false);
                    g.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = ay.duzSaydam;
                    mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
                    g.SetActive(false); halkalar[i] = mr;
                }
            }
            var h = halkalar[halkaSira]; halkaSira = (halkaSira + 1) % HalkaSayi;
            var t = h.transform;
            t.SetPositionAndRotation(new Vector3(bas.x, ZeminY(bas) + 0.008f, bas.z), Quaternion.Euler(90f, 0f, 0f));
            Tween.StopAll(t); Tween.StopAll(h);
            h.gameObject.SetActive(true);
            float son = 0.22f + yakin * 0.38f, sure = 0.55f;
            Tween.Scale(t, Vector3.one * 0.06f, Vector3.one * son, sure, Ease.OutQuad);
            Tween.Custom(h, 0.95f, 0f, sure, (r, a) => Parca.CanliBoya(r, new Color(renk.r, renk.g, renk.b, a)), Ease.InQuad)
                .OnComplete(h, r => r.gameObject.SetActive(false));
        }

        /// Başın altındaki ilk katı yüzeyin yüksekliği (dedektörün ve tutulan eşyanın kendi çarpıştırıcıları sayılmaz; yoksa 0).
        float ZeminY(Vector3 bas)
        {
            int n = Physics.RaycastNonAlloc(bas + Vector3.up * 0.05f, Vector3.down, isinlar, 3f, ~0, QueryTriggerInteraction.Ignore);
            float en = float.MaxValue, y = 0f;
            for (int i = 0; i < n; i++)
            {
                var c = isinlar[i].collider; if (c == null || c.transform.IsChildOf(transform)) continue;
                if (isinlar[i].distance < en) { en = isinlar[i].distance; y = isinlar[i].point.y; }
            }
            return y;
        }

        /// Başın üstünden seken "bip!" (keçe yazı, koyu kahve kenarlı): yaklaştıkça büyük ve sık. Mekanik katmanında, dokunuşu tutmaz.
        void BipYazisi(Vector3 bas, float yakin, Color renk)
        {
            if (Time.time - sonYazi < 0.3f) return; // sık bipte yazılar üst üste binmesin (ses/halka her bipte sürer)
            var kam = Mekanik.Kamera; if (kam == null) return;
            var e = kam.WorldToScreenPoint(bas + Vector3.up * 0.12f);
            if (e.z <= 0f) return;
            sonYazi = Time.time;
            if (yazilar == null)
            {
                yazilar = new TMP_Text[YaziSayi];
                for (int i = 0; i < YaziSayi; i++)
                {
                    var y = Mekanik.Yazi("BipYazisi", Mekanik.Katman, new Vector2(220, 90), Vector2.zero, 64, Color.white, "");
                    y.enableAutoSizing = false; y.textWrappingMode = TextWrappingModes.NoWrap; y.overflowMode = TextOverflowModes.Overflow;
                    y.outlineWidth = 0.22f; y.outlineColor = new Color32(90, 58, 36, 255);
                    y.gameObject.SetActive(false); yazilar[i] = y;
                }
            }
            var t = yazilar[yaziSira]; yaziSira = (yaziSira + 1) % YaziSayi;
            var rt = t.rectTransform;
            Tween.StopAll(rt); Tween.StopAll(t);
            t.text = Dil.T("dedektor.bip", "bip!");
            t.fontSize = 40f + yakin * 30f; t.color = renk; t.alpha = 1f;
            var yer = Mekanik.Yerel(e) + new Vector2(Random.Range(-55f, 55f), Random.Range(-10f, 25f));
            rt.anchoredPosition = yer; rt.localScale = Vector3.zero; rt.localEulerAngles = new Vector3(0f, 0f, Random.Range(-12f, 12f));
            rt.SetAsLastSibling(); t.gameObject.SetActive(true);
            Tween.Scale(rt, Vector3.one, 0.14f, Ease.OutBack);
            Tween.UIAnchoredPosition(rt, yer + new Vector2(0f, 70f), 0.55f, Ease.OutQuad);
            Tween.Alpha(t, 0f, 0.25f, startDelay: 0.3f).OnComplete(t, y => y.gameObject.SetActive(false));
        }

        /// Hedefin hemen üstünde: o noktada kum taneleri zıplar, iki altın kırıntı parlar ("burayı kaz").
        static void KumKipirdar(Vector3 nokta)
        {
            Parcacik.Tutam(nokta + Vector3.up * 0.04f, KumRenk, 3, 0.14f, 0.12f, 0.028f, 0.45f);
            Parcacik.Tutam(nokta + Vector3.up * 0.06f, Altin, 2, 0.2f, 0.08f, 0.02f, 0.5f);
        }

        void OnDestroy()
        {
            if (halkalar != null && halkalar.Length > 0 && halkalar[0] != null) Destroy(halkalar[0].transform.parent.gameObject);
            if (yazilar != null) foreach (var y in yazilar) if (y != null) Destroy(y.gameObject);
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
