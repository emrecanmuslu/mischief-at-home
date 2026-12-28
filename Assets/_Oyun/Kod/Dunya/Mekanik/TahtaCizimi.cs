using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kara tahtanın dünyadaki tebeşir çizimi (S59, 2026-12-28; kullanıcı bulgusu: tahta sahnede boştu, ok yalnız pencerede vardı).
    /// TahtaCiz penceresindeki çizimin aynısı (hedef resimleri + başlangıç noktası + eski ok) tahtanın yüzüne küçük bir dokuyla
    /// çizilir; pencerede yeni ok çizilince ("okSandik" vb.) eski ok silinir, yeni ok tahtada tebeşirle çizilir (toz + tebeşir sesi).
    /// PopUpTetik (mod TahtaCiz) Start'ta ekler. Update yok; doku yalnız kurulumda ve sonuç anındaki kısa çizim tween'inde yazılır.
    /// </summary>
    public class TahtaCizimi : MonoBehaviour, IMekanikSonucu
    {
        // pencere (KecePopUp TahtaKur) ölçüleri: tahta 690x530, alan merkezine göre (0,-30); hedefler ve ok başlangıcı
        static readonly Vector2[] HedefYer = { new(-230, 150), new(0, 175), new(230, 150) };
        static readonly Vector2 OkBaslangic = new(0, -230);
        const float PW = 690f, PH = 530f, PY = -30f;
        const int TW = 384, TH = 295;

        PopUpTetik tetik; string[] hedefler; int okHedef;
        Texture2D doku; Material mal; Color32[] taban, piksel; Transform yuz;
        Tween cizim;

        void Start()
        {
            tetik = GetComponent<PopUpTetik>(); if (tetik == null) { enabled = false; return; }
            hedefler = (tetik.hedefler ?? "").Split(',');
            okHedef = Mathf.Clamp(tetik.okEski, 0, 2);
            if (!YuzKur()) return;
            TabanCiz();
            Bas(okHedef, 1f, 1f);
        }

        void OnDestroy() { cizim.Stop(); if (doku != null) Destroy(doku); if (mal != null) Destroy(mal); }

        /// Tahta yüzeyine (modelin "Tahta" parçası; kameraya bakan yüzü) ince bir dörtgen koyar.
        bool YuzKur()
        {
            MeshFilter tf = null;
            foreach (var mf in GetComponentsInChildren<MeshFilter>(true)) if (mf.name == "Tahta" && mf.sharedMesh != null) { tf = mf; break; }
            var ay = ArayuzAyarlari.Ornek;
            if (tf == null || ay == null || ay.izMalzemesi == null) { enabled = false; return false; }
            var b = tf.sharedMesh.bounds; var t = tf.transform;
            // ince eksen yüzün normali; hangi yüz odaya bakıyor: kameranın olduğu taraf
            var cam = Camera.main; Vector3 kamYerel = cam != null ? t.InverseTransformPoint(cam.transform.position) : b.center - Vector3.forward;
            float isaret = kamYerel.z >= b.center.z ? 1f : -1f;
            var n = new Vector3(0, 0, isaret);
            var g = new GameObject("TebesirCizimi"); g.layer = gameObject.layer; yuz = g.transform;
            yuz.SetParent(t, false); yuz.localPosition = b.center + n * (b.extents.z + 0.0015f); yuz.localRotation = Quaternion.LookRotation(-n, Vector3.up);
            float w = b.size.x * 0.97f, h = b.size.y * 0.97f;
            var m = new Mesh { name = "TebesirCizimi" };
            m.vertices = new[] { new Vector3(-w / 2, -h / 2, 0), new Vector3(w / 2, -h / 2, 0), new Vector3(-w / 2, h / 2, 0), new Vector3(w / 2, h / 2, 0) };
            m.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
            m.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            m.normals = new[] { -Vector3.forward, -Vector3.forward, -Vector3.forward, -Vector3.forward };
            m.RecalculateBounds();
            g.AddComponent<MeshFilter>().sharedMesh = m;
            var r = g.AddComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            doku = new Texture2D(TW, TH, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "TebesirDokusu" };
            mal = new Material(ay.izMalzemesi) { name = "Tebesir" };
            mal.SetTexture("_BaseMap", doku); mal.SetColor("_BaseColor", new Color(0.93f, 0.93f, 0.9f, 1f));
            r.sharedMaterial = mal;
            taban = new Color32[TW * TH]; piksel = new Color32[TW * TH];
            return true;
        }

        // ------------------------------------------------------------------ çizim (pencere koordinatı → doku pikseli)
        static Vector2 P(Vector2 p) => new((p.x + PW / 2f) / PW * TW, (p.y - PY + PH / 2f) / PH * TH);
        const float Olcek = TW / PW;

        static Color Tebesirle(Color c) => Color.Lerp(c, new Color(0.97f, 0.96f, 0.92f), 0.22f);

        /// Hedef resimleri ve ok başlangıç noktası (silinmez).
        void TabanCiz()
        {
            System.Array.Clear(taban, 0, taban.Length);
            for (int i = 0; i < 3; i++)
            {
                var o = HedefYer[i]; string ad = i < hedefler.Length ? hedefler[i].Trim() : "";
                switch (ad)
                {
                    case "pencere":
                        Dikdortgen(taban, o, new Vector2(120, 110), 10, Tebesirle(new Color(0.62f, 0.80f, 0.90f)));
                        Dikdortgen(taban, o, new Vector2(10, 110), 0, Tebesirle(new Color(0.96f, 0.94f, 0.86f)));
                        Dikdortgen(taban, o, new Vector2(120, 10), 0, Tebesirle(new Color(0.96f, 0.94f, 0.86f)));
                        break;
                    case "dolap":
                        Dikdortgen(taban, o, new Vector2(110, 130), 10, Tebesirle(new Color(0.70f, 0.48f, 0.30f)));
                        Dikdortgen(taban, o, new Vector2(6, 120), 0, new Color(0.40f, 0.26f, 0.16f));
                        Daire(taban, o + new Vector2(-14, 0), 7, Mekanik.KeceSari); Daire(taban, o + new Vector2(14, 0), 7, Mekanik.KeceSari);
                        break;
                    default:
                        Dikdortgen(taban, o + new Vector2(0, -12), new Vector2(140, 90), 12, Tebesirle(new Color(0.72f, 0.46f, 0.26f)));
                        Dikdortgen(taban, o + new Vector2(0, 40), new Vector2(150, 40), 18, Tebesirle(new Color(0.62f, 0.38f, 0.20f)));
                        Dikdortgen(taban, o + new Vector2(0, 14), new Vector2(26, 30), 6, Mekanik.KeceSari);
                        break;
                }
            }
            Daire(taban, OkBaslangic, 23, new Color(1f, 1f, 1f, 0.95f));
        }

        /// Tabanın üstüne hedefe giden oku çizer: gov (0..1) gövdenin çizilen kısmı, bas (0..1) ok başı.
        void Bas(int hedef, float gov, float bas, float silinen = 0f)
        {
            System.Array.Copy(taban, piksel, taban.Length);
            var son = HedefYer[Mathf.Clamp(hedef, 0, 2)] + new Vector2(0, -70);
            var yon = (son - OkBaslangic).normalized; var dik = new Vector2(-yon.y, yon.x);
            var renk = new Color(1f, 1f, 1f, 0.92f * (1f - silinen));
            if (gov > 0f) Cizgi(piksel, OkBaslangic, Vector2.Lerp(OkBaslangic, son, gov), 12f, renk);
            if (bas > 0f)
                for (int s = -1; s <= 1; s += 2) Cizgi(piksel, son, Vector2.Lerp(son, son - yon * 66f + dik * (s * 54f), bas), 11f, renk);
            doku.SetPixels32(piksel); doku.Apply(false);
        }

        static float Gurultu(int x, int y)
        {
            uint h = (uint)(x * 374761393 + y * 668265263); h = (h ^ (h >> 13)) * 1274126177u; h ^= h >> 16;
            return (h & 1023) / 1023f;
        }

        static void Yaz(Color32[] dizi, int x, int y, Color c, float a)
        {
            if (x < 0 || y < 0 || x >= TW || y >= TH || a <= 0f) return;
            a *= c.a * (0.72f + 0.28f * Gurultu(x, y)); // tebeşir pürüzü
            int i = y * TW + x; Color32 eski = dizi[i];
            float ea = eski.a / 255f, na = a + ea * (1f - a);
            if (na <= 0f) return;
            Color yeni = (c * a + (Color)eski * ea * (1f - a)) / na; yeni.a = na;
            dizi[i] = yeni;
        }

        static void Dikdortgen(Color32[] dizi, Vector2 merkez, Vector2 boyut, float kose, Color c)
        {
            var m = P(merkez); Vector2 h = boyut * 0.5f * Olcek; float r = Mathf.Min(kose * Olcek, Mathf.Min(h.x, h.y));
            for (int y = Mathf.FloorToInt(m.y - h.y - 1); y <= Mathf.CeilToInt(m.y + h.y + 1); y++)
                for (int x = Mathf.FloorToInt(m.x - h.x - 1); x <= Mathf.CeilToInt(m.x + h.x + 1); x++)
                {
                    var q = new Vector2(Mathf.Abs(x + 0.5f - m.x) - (h.x - r), Mathf.Abs(y + 0.5f - m.y) - (h.y - r));
                    float d = new Vector2(Mathf.Max(q.x, 0f), Mathf.Max(q.y, 0f)).magnitude + Mathf.Min(Mathf.Max(q.x, q.y), 0f) - r;
                    Yaz(dizi, x, y, c, Mathf.Clamp01(0.5f - d));
                }
        }

        static void Daire(Color32[] dizi, Vector2 merkez, float yaricap, Color c) => Cizgi(dizi, merkez, merkez, yaricap * 2f, c);

        /// Yuvarlak uçlu kalın tebeşir çizgisi (kalınlık pencere pikseliyle).
        static void Cizgi(Color32[] dizi, Vector2 a, Vector2 b, float kalinlik, Color c)
        {
            Vector2 pa = P(a), pb = P(b); float r = kalinlik * 0.5f * Olcek;
            int x0 = Mathf.FloorToInt(Mathf.Min(pa.x, pb.x) - r - 1), x1 = Mathf.CeilToInt(Mathf.Max(pa.x, pb.x) + r + 1);
            int y0 = Mathf.FloorToInt(Mathf.Min(pa.y, pb.y) - r - 1), y1 = Mathf.CeilToInt(Mathf.Max(pa.y, pb.y) + r + 1);
            var ab = pb - pa; float l2 = Mathf.Max(ab.sqrMagnitude, 1e-5f);
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    float t = Mathf.Clamp01(Vector2.Dot(p - pa, ab) / l2);
                    float d = (p - (pa + ab * t)).magnitude - r;
                    Yaz(dizi, x, y, c, Mathf.Clamp01(0.5f - d));
                }
        }

        // ------------------------------------------------------------------ pencere sonucu
        public void MekanikBitti(string olay)
        {
            if (doku == null || string.IsNullOrEmpty(olay) || olay.Length < 3 || !olay.StartsWith("ok")) return;
            string ad = char.ToLowerInvariant(olay[2]) + olay.Substring(3);
            int yeni = System.Array.FindIndex(hedefler, h => h.Trim() == ad);
            if (yeni < 0 || yeni == okHedef) return;
            int eski = okHedef; okHedef = yeni;
            cizim.Stop();
            // pencere kapanırken: eski ok silinir (0,3 sn), yeni ok tebeşirle çizilir (gövde 0,55 + baş 0,2 sn)
            cizim = Tween.Custom(this, 0f, 1.05f, 1.05f, (x, v) => x.Ciz(eski, v), Ease.Linear, useUnscaledTime: true);
            Tween.Delay(this, 0.3f, x => { Ses.Cal3B(Ses.Tur.Cizim, x.yuz.position, 0.6f, 1.1f, 6f); }, useUnscaledTime: true);
            Tween.Delay(this, 0.6f, x => { Ses.Cal3B(Ses.Tur.Cizim, x.yuz.position, 0.55f, 1.25f, 6f); }, useUnscaledTime: true);
            Tween.Delay(this, 0.95f, x => { Ses.Cal3B(Ses.Tur.Tik, x.yuz.position, 0.4f, 1.5f, 6f); x.Toz(); }, useUnscaledTime: true);
        }

        void Ciz(int eski, float v)
        {
            if (v < 0.3f) { Bas(eski, 1f, 1f, v / 0.3f); return; }
            float g = Mathf.Clamp01((v - 0.3f) / 0.55f), b = Mathf.Clamp01((v - 0.85f) / 0.2f);
            Bas(okHedef, g, b);
        }

        /// Ok ucunda tebeşir tozu.
        void Toz()
        {
            var son = HedefYer[okHedef] + new Vector2(0, -70); var p = P(son);
            var mf = yuz.GetComponent<MeshFilter>(); var bb = mf.sharedMesh.bounds;
            var yerel = new Vector3(Mathf.Lerp(bb.min.x, bb.max.x, p.x / TW), Mathf.Lerp(bb.min.y, bb.max.y, p.y / TH), 0f);
            var dunya = yuz.TransformPoint(yerel) - yuz.forward * 0.02f;
            Parcacik.Tutam(dunya, new Color(0.96f, 0.95f, 0.9f, 0.8f), 10, 0.15f, 0.12f, 0.025f, 0.7f);
        }
    }
}
