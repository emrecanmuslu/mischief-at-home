using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Hediye fiyonku (Kes yeniden, 2026-12-28; Seviye 53 "Ters gün" saksısı): makasın hedefi "cizim=fiyonk" ise ve hedefte
    /// kesilecek görünür bir parça yoksa PopUpTetik hedefe bunu ekler. Saksının (en büyük Canak3B) gövdesine, ağzının biraz altına
    /// bir kurdele bandı sarılır; kameraya bakan yanında iki halkalı, iki uçlu fiyonk durur. Kesilince ("kesildi") bant açılıp
    /// aşağı kayarak söner, halkalar ve uçlar savrulup yere düşer, kısa süre sonra küçülüp kaybolur. Çalışma anında bir kez kurulur,
    /// çarpıştırıcısı yok; Update yok.
    /// </summary>
    public class KesikFiyonk : MonoBehaviour, IKesimHedefi, IMekanikSonucu
    {
        public Color renk = new(0.80f, 0.20f, 0.24f);
        Transform kok, bant, dugum; readonly List<Transform> parcalar = new();
        readonly List<Renderer> gorseller = new();
        bool kesildi;

        public Vector3 KesimNoktasi => dugum != null ? dugum.position : transform.position + Vector3.up * 0.1f;
        public void KesimParcalari(List<Renderer> liste) { liste.Clear(); liste.AddRange(gorseller); }

        void Start() => Kur();

        void Kur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null || kok != null) return;
            // saksı gövdesi: en yüksek Canak3B (toprak değil)
            Canak3B canak = null; float enUst = -1f;
            foreach (var c in GetComponentsInChildren<Canak3B>())
            {
                if (c.profil == null || c.profil.Length < 2) continue;
                float ust = 0f; foreach (var p in c.profil) ust = Mathf.Max(ust, p.y);
                float r = 0f; foreach (var p in c.profil) r = Mathf.Max(r, p.x);
                if (r > enUst) { enUst = r; canak = c; }
            }
            float boy = 0.17f, yb, rb, rt;
            if (canak != null)
            {
                boy = 0f; foreach (var p in canak.profil) boy = Mathf.Max(boy, p.y);
                yb = boy * 0.58f; // ağzın altındaki gövde
                rb = Yaricap(canak.profil, yb - 0.012f) + 0.0035f; rt = Yaricap(canak.profil, yb + 0.012f) + 0.0035f;
            }
            else { yb = 0.1f; rb = rt = 0.09f; }
            var ust0 = canak != null ? canak.transform : transform;
            kok = new GameObject("Fiyonk").transform; kok.SetParent(ust0, false);
            var mat = ay.plastik;
            // bant: döndürülmüş ince profil (alt, dış, üst yüz)
            var bg = new GameObject("Bant", typeof(MeshFilter), typeof(MeshRenderer)); bant = bg.transform; bant.SetParent(kok, false);
            bg.GetComponent<MeshFilter>().sharedMesh = MeshUretici.Canak(new[] { new Vector2(rb - 0.004f, yb - 0.012f), new Vector2(rb, yb - 0.012f), new Vector2(rt, yb + 0.012f), new Vector2(rt - 0.004f, yb + 0.012f) }, 32);
            Boya(bg.GetComponent<MeshRenderer>(), mat, renk);
            // fiyonk kameraya bakan yanda
            var yon = Vector3.back;
            var kam = Camera.main;
            if (kam != null) { var ky = ust0.InverseTransformDirection(kam.transform.position - ust0.position); ky.y = 0f; if (ky.sqrMagnitude > 0.01f) yon = ky.normalized; }
            float rm = (rb + rt) * 0.5f;
            var f = new GameObject("Dugum").transform; dugum = f; f.SetParent(kok, false);
            f.localPosition = new Vector3(yon.x * (rm + 0.006f), yb, yon.z * (rm + 0.006f));
            f.localRotation = Quaternion.LookRotation(-yon, Vector3.up); // +z saksıya doğru, x yana
            Kutu(f, "Bag", new Vector3(0.026f, 0.028f, 0.016f), Vector3.zero, Vector3.zero, 0.45f);
            var koyu = renk * 0.82f; koyu.a = 1f;
            for (int i = -1; i <= 1; i += 2)
            {
                // halka: yassı halka (torus), yana ve hafif yukarı açık
                var h = new GameObject(i < 0 ? "HalkaSol" : "HalkaSag", typeof(MeshFilter), typeof(MeshRenderer)).transform; h.SetParent(f, false);
                h.GetComponent<MeshFilter>().sharedMesh = MeshUretici.Halka(0.021f, 0.0065f, 360f, 20, 6);
                h.localPosition = new Vector3(i * 0.036f, 0.007f, 0.003f);
                h.localRotation = Quaternion.Euler(0f, 0f, i * 14f); // halka XY düzleminde: yüzü kameraya
                h.localScale = new Vector3(1.2f, 0.8f, 0.7f);
                Boya(h.GetComponent<MeshRenderer>(), mat, renk); parcalar.Add(h);
                // uç: aşağı sarkan şerit, ucu çatallı görünümlü iki küçük parça
                var u = Kutu(f, i < 0 ? "UcSol" : "UcSag", new Vector3(0.016f, 0.055f, 0.004f), new Vector3(i * 0.016f, -0.032f, -0.002f), new Vector3(0f, 0f, i * 18f), 0.3f, koyu);
                parcalar.Add(u);
            }
            parcalar.Add(f.Find("Bag"));
            gorseller.Clear(); kok.GetComponentsInChildren(gorseller);
        }

        static float Yaricap(Vector2[] profil, float y)
        {
            // dış yüzey: profilin ilk yükselen kısmı (gövde), y'ye en yakın aralıkta doğrusal
            for (int i = 0; i < profil.Length - 1; i++)
            {
                var a = profil[i]; var b = profil[i + 1];
                if (b.y > a.y && y >= a.y && y <= b.y) return Mathf.Lerp(a.x, b.x, (y - a.y) / (b.y - a.y));
            }
            float r = 0f; foreach (var p in profil) r = Mathf.Max(r, p.x); return r;
        }

        Transform Kutu(Transform ust, string ad, Vector3 boyut, Vector3 yer, Vector3 aci, float kose, Color? c = null)
        {
            var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer)); var t = g.transform; t.SetParent(ust, false);
            t.localPosition = yer; t.localEulerAngles = aci;
            g.GetComponent<MeshFilter>().sharedMesh = MeshUretici.YuvarlakKutu(boyut, Mathf.Min(boyut.x, Mathf.Min(boyut.y, boyut.z)) * kose, 3);
            Boya(g.GetComponent<MeshRenderer>(), ArayuzAyarlari.Ornek.plastik, c ?? renk);
            return t;
        }

        static void Boya(MeshRenderer r, Material m, Color c)
        {
            r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = true;
            Parca.Boya(r, c);
        }

        public void MekanikBitti(string olay)
        {
            if (kesildi || olay != "kesildi" || kok == null) return;
            kesildi = true;
            var merkez = KesimNoktasi;
            Parcacik.Tutam(merkez, renk, 5, 0.25f, 0.12f, 0.025f, 0.7f);
            Ses.Cal3B(Ses.Tur.Kapak, merkez, 0.55f, 1.5f, 6f);
            Titresim.Cal(Titresim.Tur.Hafif);
            // bant: hafifçe genişleyip aşağı kayar ve söner
            if (bant != null)
                Sequence.Create()
                    .Chain(Tween.Scale(bant, new Vector3(1.12f, 1f, 1.12f), 0.15f, Ease.OutQuad))
                    .Chain(Tween.LocalPositionY(bant, -0.06f, 0.4f, Ease.InQuad))
                    .Group(Tween.Scale(bant, new Vector3(1.15f, 0.2f, 1.15f), 0.4f, Ease.InQuad))
                    .ChainCallback(bant, b => b.gameObject.SetActive(false));
            // halkalar, uçlar, bağ: dünyada serbest, savrulup saksının dibine düşer
            float zemin = transform.position.y + 0.012f;
            int i = 0;
            foreach (var p in parcalar)
            {
                if (p == null) continue;
                p.SetParent(transform.parent, true);
                float yan = (i++ % 2 == 0) ? -1f : 1f;
                var dis = (p.position - transform.position); dis.y = 0f; dis = dis.sqrMagnitude > 1e-4f ? dis.normalized : Vector3.back;
                var tepe = p.position + dis * 0.05f + Vector3.up * 0.04f;
                var son = new Vector3(p.position.x, zemin, p.position.z) + dis * (0.09f + 0.03f * i) + Vector3.Cross(Vector3.up, dis) * yan * 0.03f;
                var aci = Quaternion.Euler(Random.Range(60f, 100f) * yan, Random.Range(-60f, 60f), Random.Range(30f, 80f) * yan) * p.rotation;
                Sequence.Create()
                    .Chain(Tween.Position(p, tepe, 0.16f, Ease.OutQuad))
                    .Chain(Tween.Position(p, son, 0.42f, Ease.InQuad))
                    .Group(Tween.Rotation(p, aci, 0.5f, Ease.OutQuad))
                    .ChainDelay(1.6f)
                    .Chain(Tween.Scale(p, Vector3.zero, 0.35f, Ease.InBack))
                    .ChainCallback(p, x => Destroy(x.gameObject));
            }
            parcalar.Clear();
        }

    }
}
