using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

namespace Yaramaz
{
    /// <summary>
    /// Makasla kesilecek dünya nesnesi (Kes yeniden, 2026-12-28): makas ona sürüklenir. Kesim noktası (makasın yaklaşacağı yer,
    /// yeşil kesme simgesinin durduğu yer) ve yaklaşınca parlayan parçalar (kurdele, ip) buradan alınır. Uygulamayan hedefte
    /// nesnenin ortası ve bütün görselleri kullanılır.
    /// </summary>
    public interface IKesimHedefi
    {
        Vector3 KesimNoktasi { get; }
        void KesimParcalari(List<Renderer> liste);
    }

    /// <summary>
    /// Makas hedefe yaklaşırken dünyadaki işaret (Kes yeniden, 2026-12-28): makas tutulunca hedefin kesilecek parçaları hafifçe
    /// nabız gibi parlar (yolu gösterir); makas yeterince yaklaşınca parlama güçlenir ve kesim noktasının üstünde yeşil keçe
    /// "kesme" simgesi (makas çizimi) belirir: bırakınca pencere açılır. Dokununca (sürüklemeden) kısa "makası … sürükle"
    /// balonu. Tek işaret, yeniden kullanılır; yalnız makas tutulurken PopUpTetik her kare Guncelle çağırır (kendi Update'i yok).
    /// </summary>
    public static class KesimIsareti
    {
        static readonly List<Renderer> parcalar = new();
        static readonly List<Color> renkler = new();
        static readonly List<bool> bloklu = new();
        static Etkilesimli hedef;
        static RectTransform simge, balon; static TMPro.TMP_Text balonYazi;
        static bool yakin;
        // alet simgeleri (2026-12-29: sürükle-bırak kalıbı tornavida ve koli bandına da genellendi): makas, tornavida, bant
        static readonly Dictionary<string, RectTransform> simgeler = new();
        static string alet = "makas";
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        static readonly Color Parlak = new(1f, 0.95f, 0.62f);

        /// Hedefin kesim noktası (IKesimHedefi; yoksa görsellerin ortası).
        public static Vector3 Nokta(Etkilesimli e)
        {
            if (e == null) return Vector3.zero;
            var kh = e.GetComponentInChildren<IKesimHedefi>();
            if (kh != null) return kh.KesimNoktasi;
            var rs = e.GetComponentsInChildren<Renderer>();
            if (rs.Length == 0) return e.transform.position;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            return b.center;
        }

        static void ParcalariAl(Etkilesimli e)
        {
            Birak();
            hedef = e; if (e == null) return;
            var kh = e.GetComponentInChildren<IKesimHedefi>();
            if (kh != null) kh.KesimParcalari(parcalar); else e.GetComponentsInChildren(parcalar);
            for (int i = parcalar.Count - 1; i >= 0; i--)
                if (parcalar[i] == null || !parcalar[i].enabled || parcalar[i].sharedMaterial == null || !parcalar[i].sharedMaterial.HasProperty(BaseColor)) parcalar.RemoveAt(i);
            foreach (var r in parcalar) { renkler.Add(r.sharedMaterial.GetColor(BaseColor)); bloklu.Add(r.HasPropertyBlock()); }
        }

        /// Makas tutuluyor: hedef parlar; yakınsa güçlü parlama + yeşil kesme simgesi.
        public static void Guncelle(Etkilesimli e, bool yakinMi, string aletAdi = "makas")
        {
            if (aletAdi != alet) { SimgeKapat(); yakin = false; alet = aletAdi; simge = simgeler.TryGetValue(alet, out var sm) ? sm : null; }
            if (e != hedef) ParcalariAl(e);
            if (e == null) return;
            float t = Time.unscaledTime;
            float nabiz = 0.5f + 0.5f * Mathf.Sin(t * (yakinMi ? 9f : 4.5f));
            float guc = yakinMi ? 0.35f + 0.45f * nabiz : 0.12f + 0.2f * nabiz;
            for (int i = 0; i < parcalar.Count; i++)
                if (parcalar[i] != null) Parca.CanliBoya(parcalar[i], Color.Lerp(renkler[i], Parlak, guc));
            if (yakinMi != yakin)
            {
                yakin = yakinMi;
                if (yakinMi) SimgeAc(); else SimgeKapat();
            }
            if (yakin && simge != null)
            {
                var kam = Mekanik.Kamera; if (kam == null) return;
                var ep = kam.WorldToScreenPoint(Nokta(e));
                if (ep.z > 0f)
                {
                    // ekranın kenarındaki hedefte simge ekranın içinde kalır (üst çubuğun altında)
                    var tv = Mekanik.TuvalBoyu(Mekanik.Katman); var y = Mekanik.Yerel(ep) + new Vector2(0f, 120f);
                    y.x = Mathf.Clamp(y.x, -tv.x * 0.5f + 90f, tv.x * 0.5f - 90f); y.y = Mathf.Clamp(y.y, -tv.y * 0.5f + 260f, tv.y * 0.5f - 330f);
                    simge.anchoredPosition = y;
                }
            }
        }

        static void SimgeAc()
        {
            if (simge == null)
            {
                simge = Mekanik.Kece("AletSimgesi_" + alet, Mekanik.Katman, new Vector2(132, 132), Mekanik.KeceYesil, 66);
                simgeler[alet] = simge;
                var m = new GameObject("Alet", typeof(RectTransform)).GetComponent<RectTransform>();
                m.SetParent(simge, false); m.sizeDelta = Vector2.zero; m.localEulerAngles = new Vector3(0, 0, -40f);
                if (alet == "tornavida")
                {
                    // keçe tornavida: kırmızı sap, gümüş mil, düz uç (aşağı-sola bakar: vidaya değiyor)
                    Mekanik.Kece("Sap", m, new Vector2(34, 58), new Color(0.84f, 0.30f, 0.26f), 14, false, false).anchoredPosition = new Vector2(0, 30);
                    Mekanik.Duz("Mil", m, new Vector2(10, 50), new Color(0.86f, 0.87f, 0.90f)).anchoredPosition = new Vector2(0, -22);
                    Mekanik.Duz("Uc", m, new Vector2(18, 8), new Color(0.70f, 0.71f, 0.75f)).anchoredPosition = new Vector2(0, -48);
                }
                else
                {
                    // makas: pencerenin makası (iki yarı + vida); bant: koli bandı rulosu
                    var adlar = alet == "bant" ? new[] { "bant_Rulo" } : new[] { "makas_A", "makas_B", "makas_Vida" };
                    if (alet == "bant") m.localEulerAngles = Vector3.zero;
                    foreach (var ad in adlar)
                    {
                        var sp = Resources.Load<Sprite>("Popup/" + ad); if (sp == null) continue;
                        var r = new GameObject(ad, typeof(RectTransform), typeof(Image)).GetComponent<RectTransform>();
                        r.SetParent(m, false); r.sizeDelta = new Vector2(alet == "bant" ? 100 : 118, alet == "bant" ? 100 : 118);
                        var im = r.GetComponent<Image>(); im.sprite = sp; im.preserveAspect = true; im.raycastTarget = false;
                    }
                }
                // altında küçük üçgen kuyruk: kesim noktasını gösterir
                var k = Mekanik.Duz("Kuyruk", simge, new Vector2(30, 30), Mekanik.KeceYesil); k.anchoredPosition = new Vector2(0, -66); k.localEulerAngles = new Vector3(0, 0, 45f);
                k.SetAsFirstSibling();
            }
            Tween.StopAll(simge);
            simge.gameObject.SetActive(true); simge.SetAsLastSibling();
            simge.localScale = Vector3.one * 0.3f;
            Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Scale(simge, Vector3.one, 0.22f, Ease.OutBack, useUnscaledTime: true))
                .Chain(Tween.Scale(simge, Vector3.one * 1.08f, 0.35f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true));
        }

        static void SimgeKapat()
        {
            if (simge == null || !simge.gameObject.activeSelf) return;
            Tween.StopAll(simge);
            Tween.Scale(simge, Vector3.zero, 0.15f, Ease.InBack, useUnscaledTime: true).OnComplete(simge, s => s.gameObject.SetActive(false));
        }

        static void Birak()
        {
            for (int i = 0; i < parcalar.Count; i++)
            {
                var r = parcalar[i]; if (r == null) continue;
                if (bloklu[i]) Parca.CanliBoya(r, renkler[i]); else r.SetPropertyBlock(null);
            }
            parcalar.Clear(); renkler.Clear(); bloklu.Clear(); hedef = null;
        }

        /// Makas bırakıldı / pencere açıldı: parlama ve simge söner.
        public static void Kapat()
        {
            Birak();
            yakin = false;
            foreach (var sm in simgeler.Values) if (sm != null) { Tween.StopAll(sm); sm.gameObject.SetActive(false); }
        }

        /// Makasa dokunuldu ama sürüklenmedi: hedef iki kez parlar, makasın üstünde kısa yönerge balonu.
        public static void Yonerge(Etkilesimli e, Vector3 makas, string metin)
        {
            ParcalariAl(e);
            var ps = new List<Renderer>(parcalar); var rk = new List<Color>(renkler); var bl = new List<bool>(bloklu);
            parcalar.Clear(); renkler.Clear(); bloklu.Clear(); hedef = null;
            if (ps.Count > 0)
            {
                var g = ps[0];
                Tween.Custom(g, 0f, 1f, 1.2f, (x, v) =>
                {
                    float p = Mathf.Abs(Mathf.Sin(v * Mathf.PI * 2f));
                    for (int i = 0; i < ps.Count; i++) if (ps[i] != null) Parca.CanliBoya(ps[i], Color.Lerp(rk[i], Parlak, p * 0.75f));
                }, useUnscaledTime: true).OnComplete(g, x => { for (int i = 0; i < ps.Count; i++) if (ps[i] != null) { if (bl[i]) Parca.CanliBoya(ps[i], rk[i]); else ps[i].SetPropertyBlock(null); } });
            }
            if (balon == null)
            {
                balon = Mekanik.Kece("KesYonerge", Mekanik.Katman, new Vector2(560, 104), Mekanik.KeceKrem, 40);
                balonYazi = Mekanik.Yazi("Yazi", balon, new Vector2(520, 88), Vector2.zero, 40, Mekanik.KeceKahve, "");
                var cg = balon.gameObject.AddComponent<CanvasGroup>(); cg.blocksRaycasts = false; cg.interactable = false;
            }
            balonYazi.text = metin;
            // yazıya göre genişler (taşmaz), ekranın içinde kalır
            balonYazi.enableAutoSizing = false; balonYazi.fontSize = 40;
            float gen = Mathf.Clamp(balonYazi.GetPreferredValues(metin, 900f, 80f).x + 60f, 300f, 940f);
            balon.sizeDelta = new Vector2(gen, 104); balonYazi.rectTransform.sizeDelta = new Vector2(gen - 40f, 88f);
            var kam = Mekanik.Kamera; var yer = new Vector2(0f, -500f);
            if (kam != null) { var ep = kam.WorldToScreenPoint(makas); if (ep.z > 0f) yer = Mekanik.Yerel(ep) + new Vector2(0f, 170f); }
            var tuval = Mekanik.TuvalBoyu(Mekanik.Katman);
            float yx = tuval.x * 0.5f - gen * 0.5f - 20f; yer.x = Mathf.Clamp(yer.x, -yx, yx);
            yer.y = Mathf.Clamp(yer.y, -tuval.y * 0.5f + 200f, tuval.y * 0.5f - 260f);
            Tween.StopAll(balon); var grp = balon.GetComponent<CanvasGroup>(); Tween.StopAll(grp);
            balon.gameObject.SetActive(true); balon.SetAsLastSibling(); balon.anchoredPosition = yer; balon.localScale = Vector3.one * 0.5f; grp.alpha = 1f;
            Sequence.Create(useUnscaledTime: true)
                .Chain(Tween.Scale(balon, Vector3.one, 0.22f, Ease.OutBack, useUnscaledTime: true))
                .ChainDelay(1.6f)
                .Chain(Tween.Alpha(grp, 0f, 0.35f, useUnscaledTime: true))
                .ChainCallback(() => { if (balon != null) balon.gameObject.SetActive(false); });
        }

    }

    /// <summary>
    /// Kesilen ip/kurdelenin dünyadaki sonucu (Kes yeniden, 2026-12-28): ince uzun parça kesim noktasından iki parçaya ayrılır
    /// (aynı ağ ve malzeme; asıl gizlenir). Her parça kendi ucundaki bir mil (pivot) nesnesinin çocuğudur: çağıran mili döndürüp
    /// parçayı sarkıtır/savurur. Update yok.
    /// </summary>
    public static class KesimSonucu
    {
        /// Parçayı ayırır. a/b: iki ucun milleri (a ağın eksi ucunda), c: kesim noktası (uçlar arasına sıkıştırılmış).
        public static bool Ayir(Transform parca, Vector3 nokta, out Transform a, out Transform b, out Vector3 c)
        {
            a = b = null; c = nokta;
            if (parca == null || !parca.TryGetComponent<MeshFilter>(out var mf) || mf.sharedMesh == null || !parca.TryGetComponent<MeshRenderer>(out var mr)) return false;
            var bnd = mf.sharedMesh.bounds; var ls = parca.lossyScale;
            int k = 0; float en = 0f;
            for (int i = 0; i < 3; i++) { float v = bnd.size[i] * Mathf.Abs(ls[i]); if (v > en) { en = v; k = i; } }
            var ek = Vector3.zero; ek[k] = bnd.extents[k];
            Vector3 A = parca.TransformPoint(bnd.center - ek), B = parca.TransformPoint(bnd.center + ek);
            float t = Mathf.Clamp(Vector3.Dot(nokta - A, B - A) / Mathf.Max(1e-6f, (B - A).sqrMagnitude), 0.15f, 0.85f);
            c = Vector3.Lerp(A, B, t);
            a = Yarim(parca, mf, mr, bnd, k, A, c, t);
            b = Yarim(parca, mf, mr, bnd, k, B, c, 1f - t);
            parca.gameObject.SetActive(false);
            return true;
        }

        static Transform Yarim(Transform p, MeshFilter mf, MeshRenderer mr, Bounds bnd, int k, Vector3 uc, Vector3 kesim, float oran)
        {
            var mil = new GameObject(p.name + "Mil").transform;
            mil.SetParent(p.parent, false); mil.position = uc; mil.rotation = p.rotation;
            var g = new GameObject(p.name + "Parca", typeof(MeshFilter), typeof(MeshRenderer)); g.layer = p.gameObject.layer;
            var t = g.transform; t.SetParent(mil, false);
            var s = p.localScale; s[k] *= oran; t.localScale = s;
            g.GetComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterials = mr.sharedMaterials; r.shadowCastingMode = mr.shadowCastingMode; r.receiveShadows = mr.receiveShadows;
            if (mr.HasPropertyBlock()) { var bl = new MaterialPropertyBlock(); mr.GetPropertyBlock(bl); r.SetPropertyBlock(bl); }
            t.position = (uc + kesim) * 0.5f - t.TransformVector(bnd.center);
            return mil;
        }

        /// İki uç arası ince ip (yuvarlak köşeli kutu, kaynak malzemesiyle); kökü a ucundaki mil.
        public static Transform Ip(Transform ust, Vector3 a, Vector3 b, float kalinlik, Material malzeme, Color renk, int katman)
        {
            var mil = new GameObject("IpMil").transform; mil.SetParent(ust, false);
            mil.position = a; mil.rotation = Quaternion.LookRotation(b - a, Vector3.up);
            var g = new GameObject("Ip", typeof(MeshFilter), typeof(MeshRenderer)); g.layer = katman;
            var t = g.transform; t.SetParent(mil, false);
            float boy = (b - a).magnitude;
            t.localPosition = new Vector3(0, 0, boy * 0.5f);
            g.GetComponent<MeshFilter>().sharedMesh = MeshUretici.YuvarlakKutu(new Vector3(kalinlik, kalinlik, boy), kalinlik * 0.45f, 2);
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = malzeme; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            Parca.Boya(r, renk);
            return mil;
        }

        /// Milin çocuğundaki parçanın ucu (milden kesim noktasına) verilen yöne dönsün diye mili savurur (aşmalı, sönümlü).
        public static void Sarkit(Transform mil, Vector3 kesim, Vector3 yon, float sure = 0.9f, float gecikme = 0f)
        {
            if (mil == null) return;
            var d = kesim - mil.position; if (d.sqrMagnitude < 1e-6f) return;
            var hedef = Quaternion.FromToRotation(d, yon) * mil.rotation;
            Tween.Rotation(mil, hedef, sure, Ease.OutElastic, startDelay: gecikme);
        }
    }
}
