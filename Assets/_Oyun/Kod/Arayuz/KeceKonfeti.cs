using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Keçe kırpıntısı konfeti: ortadan patlar, dönerek ve sallanarak yağar. Parçalar bir kez üretilir, yeniden kullanılır.
    /// Yalnız patlamadan sonraki birkaç saniye çalışır (Update kendini kapatır).
    /// </summary>
    public class KeceKonfeti : MonoBehaviour
    {
        public int adet = 90;
        public float sure = 3.2f;
        public Color[] renkler =
        {
            new(0.78f, 0.38f, 0.29f), new(0.37f, 0.58f, 0.53f), new(0.49f, 0.42f, 0.66f),
            new(0.89f, 0.64f, 0.25f), new(0.85f, 0.44f, 0.31f), new(0.98f, 0.95f, 0.89f)
        };

        RectTransform[] parca; Vector2[] hiz; float[] donus, salinim, faz, aci; float zaman, buSure; int etkin;

        void Awake() { enabled = false; }

        void Hazirla()
        {
            var ay = ArayuzAyarlari.Ornek;
            int n = adet * 2; // bol patlama için iki kat (parçalar bir kez oluşur, yeniden kullanılır)
            parca = new RectTransform[n]; hiz = new Vector2[n]; donus = new float[n]; salinim = new float[n]; faz = new float[n]; aci = new float[n];
            for (int i = 0; i < n; i++)
            {
                var go = new GameObject("k", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                var rt = go.GetComponent<RectTransform>(); rt.SetParent(transform, false);
                var im = go.GetComponent<Image>(); im.sprite = ay.keceSprite; im.type = Image.Type.Simple; im.raycastTarget = false;
                im.color = renkler[i % renkler.Length];
                bool yuvarlak = i % 3 == 0;
                rt.sizeDelta = yuvarlak ? new Vector2(30, 30) : new Vector2(Random.Range(22f, 30f), Random.Range(36f, 50f));
                parca[i] = rt; go.SetActive(false);
            }
        }

        /// bol (bonus seviye, 2026-12-14): iki kat parça; ortadakine ek olarak alt köşelerden içeri doğru iki konfeti topu.
        public void Patlat(bool bol = false)
        {
            if (parca == null) Hazirla();
            etkin = bol ? adet * 2 : adet; buSure = bol ? sure + 1f : sure;
            for (int i = etkin; i < parca.Length; i++) parca[i].gameObject.SetActive(false);
            for (int i = 0; i < etkin; i++)
            {
                var rt = parca[i]; rt.gameObject.SetActive(true);
                int kaynak = bol ? i % 3 : 0; // 0 orta, 1 sol alt, 2 sağ alt
                float yon = kaynak == 1 ? 1f : kaynak == 2 ? -1f : 0f;
                rt.anchoredPosition = kaynak == 0 ? new Vector2(Random.Range(-60f, 60f), Random.Range(-40f, 40f))
                                                  : new Vector2(-yon * 560f + Random.Range(-30f, 30f), -900f + Random.Range(-30f, 30f));
                float a = (kaynak == 0 ? Random.Range(-70f, 70f) : yon * Random.Range(12f, 38f)) * Mathf.Deg2Rad;
                float h = kaynak == 0 ? Random.Range(1300f, 2500f) : Random.Range(2300f, 3300f);
                hiz[i] = new Vector2(Mathf.Sin(a) * h, Mathf.Cos(a) * h);
                donus[i] = Random.Range(-540f, 540f);
                salinim[i] = Random.Range(2f, 5f); faz[i] = Random.Range(0f, 6.3f);
                aci[i] = Random.Range(0f, 360f);
                rt.localScale = Vector3.one;
            }
            zaman = 0; enabled = true;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime; zaman += dt;
            float surt = Mathf.Exp(-2.6f * dt);
            for (int i = 0; i < etkin; i++)
            {
                var rt = parca[i];
                hiz[i] = new Vector2(hiz[i].x * surt, hiz[i].y * surt - 2600f * dt);
                if (hiz[i].y < -420f) hiz[i].y = -420f; // keçe yavaş düşer
                var p = rt.anchoredPosition + hiz[i] * dt;
                p.x += Mathf.Sin(zaman * salinim[i] + faz[i]) * 90f * dt;
                rt.anchoredPosition = p;
                aci[i] += donus[i] * dt;
                rt.localRotation = Quaternion.Euler(Mathf.Sin(zaman * salinim[i] + faz[i]) * 60f, 0, aci[i]);
                float son = Mathf.Clamp01((buSure - zaman) / 0.6f);
                rt.localScale = Vector3.one * son;
            }
            if (zaman >= buSure) { foreach (var rt in parca) rt.gameObject.SetActive(false); enabled = false; }
        }
    }
}
