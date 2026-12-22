using UnityEngine;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// KecePopUp parçası (mobil test 3, 2026-12-22; Seviye 15): yüzdeki çikolata lekesi doku katmanı.
    /// Kullanıcı: "yüzdeki çikolata parça parça kahve yapışmış gibi duruyor; yüz dokusuna leke konsun, peçeteyle kademeli silinsin."
    /// Eski 3B yumrular yerine çocuğun ten alt ağı ikinci kez, saydam katla çizilir (CikolataLeke.shader); leke yüzün UV'sindeki
    /// 256² maske dokusunda durur. Açılışta ağzın çevresine düzensiz lekeler damgalanır; peçetenin altındaki maske sürtüldükçe
    /// azalır (yumuşak fırça), kenarlar bulaşık kalıp söner. Hepsi pencere açıkken; Update yok, doku en çok 20 kez/sn yüklenir.
    public partial class KecePopUp
    {
        const int LekeN = 256;
        static Shader lekeShader;
        SkinnedMeshRenderer lekeKat; Material lekeKatMat, lekeBosMat; Texture2D lekeMaske; byte[] lekePiksel;
        MeshCollider yuzCarp; Mesh yuzBake; float lekeUvM, lekeIlk, lekeKalan, lekeYukle, lekeBoy, lekePxM; Vector2 lekeOrg; bool lekeKirli; int lekeEsik;
        /// Maske yüz UV'sinin tamamını değil, ağzı ortalayan 14 cm'lik bir pencereyi kaplar (UV'de yüz küçük: 256² bütün UV'de 1 cm ≈ 3 piksel kalıyordu).
        const float LekePencereM = 0.14f;

        /// Leke katı kurulabildiyse true (yoksa eski 3B lekeler). mc: yüzün o anki biçiminden pişirilmiş ışın çarpıştırıcısı (pencere
        /// boyunca kalır, silerken de kullanılır). l: ağza göre leke yerleri ve boyları (görüntü pikseli), pm: piksel → metre.
        bool LekeKatKur(SkinnedMeshRenderer smr, MeshCollider mc, Mesh bm, Vector3 agizD, Vector4[] l, float pm, float o)
        {
            if (lekeShader == null) lekeShader = Shader.Find("Yaramaz/CikolataLeke");
            var mesh = smr.sharedMesh;
            if (lekeShader == null || mesh == null || !mesh.HasVertexAttribute(VertexAttribute.TexCoord0)) return false;
            var kam = yuzKam.transform.position;
            Ray Isin(Vector3 p) => new Ray(kam, (p - kam).normalized);
            // ağız çevresinde UV yoğunluğu (UV birimi / metre): ağızdan 1 cm sağa ve yukarı iki ışın
            if (!mc.Raycast(Isin(agizD), out var h0, 3f)) return false;
            float uvM = 0f; int n = 0;
            foreach (var d in new[] { yuzKam.transform.right, yuzKam.transform.up })
                if (mc.Raycast(Isin(agizD + d * (0.01f * o)), out var h1, 3f)) { uvM += (h1.textureCoord - h0.textureCoord).magnitude / (0.01f * o); n++; }
            if (n == 0 || uvM / n < 0.3f) return false;
            lekeUvM = uvM / n;
            lekeBoy = LekePencereM * o * lekeUvM; lekeOrg = h0.textureCoord - Vector2.one * (lekeBoy * 0.5f); lekePxM = LekeN / (LekePencereM * o);
            // ağzın bulunduğu alt ağ: yalnız o çizilir (öbür alt ağların UV'si aynı maskeyi okumasın)
            int alt = AltAg(mesh, h0.triangleIndex); if (alt < 0) return false;

            lekePiksel = new byte[LekeN * LekeN];
            // ağzın çevresinde ince bulaşık (yarı yoğun, düzensiz), üstüne kalın lekeler: kopuk benekler değil, sürülmüş çikolata
            Damga(UvPx(h0.textureCoord), 0.024f * o * lekePxM, 0.021f * o * lekePxM, 0.3f, 11.3f, 0.55f);
            for (int i = 0; i < l.Length; i++)
            {
                var hedef = agizD + (yuzKam.transform.right * l[i].x + yuzKam.transform.up * l[i].y) * (pm * o);
                if (!mc.Raycast(Isin(hedef), out var hit, 3f) || (hit.point - agizD).magnitude > 0.075f * o) continue;
                if (AltAg(mesh, hit.triangleIndex) != alt) continue; // dudak/diş/göz alt ağına düşen leke atlanır
                float rx = l[i].z * pm * 0.5f * o * 1.9f * lekePxM, ry = l[i].w * pm * 0.5f * o * 1.9f * lekePxM;
                Damga(UvPx(hit.textureCoord), rx, ry, i * 47f * Mathf.Deg2Rad, i * 3.7f);
            }
            lekeIlk = lekeKalan = Toplam();
            if (lekeIlk < 255f * 200f) { lekePiksel = null; return false; }
            lekeMaske = new Texture2D(LekeN, LekeN, TextureFormat.R8, false, true) { name = "CikolataMaske", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            lekeMaske.SetPixelData(lekePiksel, 0); lekeMaske.Apply(false, false);

            var go = new GameObject("CikolataKati");
            go.transform.SetParent(smr.transform.parent, false);
            go.transform.SetLocalPositionAndRotation(smr.transform.localPosition, smr.transform.localRotation); go.transform.localScale = smr.transform.localScale;
            var r = go.AddComponent<SkinnedMeshRenderer>();
            r.sharedMesh = mesh; r.bones = smr.bones; r.rootBone = smr.rootBone; r.localBounds = smr.localBounds;
            r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.updateWhenOffscreen = false;
            lekeKatMat = new Material(lekeShader) { name = "CikolataLeke" };
            lekeKatMat.SetTexture("_Maske", lekeMaske);
            lekeKatMat.SetVector("_Pencere", new Vector4(lekeOrg.x, lekeOrg.y, 1f / lekeBoy, 1f / lekeBoy));
            var mats = new Material[alt + 1];
            if (alt > 0) { lekeBosMat = new Material(lekeShader) { name = "CikolataBos" }; lekeBosMat.SetFloat("_Yogunluk", 0f); for (int i = 0; i < alt; i++) mats[i] = lekeBosMat; }
            mats[alt] = lekeKatMat;
            r.sharedMaterials = mats;
            lekeKat = r; yuzCarp = mc; yuzBake = bm; lekeEsik = 3;
            // çarpıştırıcı kafa kemiğine bağlanır: pencere açıkken çocuk kıpırdasa da (soluma, baş sallama) peçetenin değdiği
            // nokta görüntüdeki yüzle aynı kalır (yoksa açılış pozundan kayan yerdeki leke silinemiyordu)
            var anim = smr.GetComponentInParent<Animator>();
            var basK = anim != null && anim.isHuman ? anim.GetBoneTransform(HumanBodyBones.Head) : null;
            if (basK != null) mc.transform.SetParent(basK, true);
            mc.gameObject.layer = 2; // Ignore Raycast: pencere boyunca kalan yüz çarpıştırıcısı oyunun ışınlarına girmesin (Collider.Raycast yine çalışır)
            // belirme: leke 0,25 sn'de koyulaşır (pencere açılırken)
            lekeKatMat.SetFloat("_Yogunluk", 0f);
            PrimeTween.Tween.Custom(lekeKatMat, 0f, 1f, 0.25f, (m, a) => m.SetFloat("_Yogunluk", a), useUnscaledTime: true);
            return true;
        }

        static int AltAg(Mesh m, int ucgen)
        {
            int ix = ucgen * 3;
            for (int k = 0; k < m.subMeshCount; k++) { var s = m.GetSubMesh(k); if (s.topology == MeshTopology.Triangles && ix >= s.indexStart && ix < s.indexStart + s.indexCount) return k; }
            return -1;
        }

        Vector2 UvPx(Vector2 uv) => (uv - lekeOrg) / lekeBoy * LekeN;

        float Toplam() { float t = 0f; foreach (var b in lekePiksel) t += b; return t; }

        /// Maske pikselinde düzensiz kenarlı, döndürülmüş elips leke (kenar Perlin gürültüsüyle girintili; disk değil). Kenar pikselleri boş kalır.
        void Damga(Vector2 px, float Rx, float Ry, float aci, float tohum, float guc = 1f)
        {
            float cx = px.x, cy = px.y;
            int R = Mathf.CeilToInt(Mathf.Max(Rx, Ry) * 1.2f) + 1;
            float ca = Mathf.Cos(aci), sa = Mathf.Sin(aci);
 
            for (int y = Mathf.Max(1, (int)cy - R); y <= Mathf.Min(LekeN - 2, (int)cy + R); y++)
                for (int x = Mathf.Max(1, (int)cx - R); x <= Mathf.Min(LekeN - 2, (int)cx + R); x++)
                {
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                    float u = (dx * ca + dy * sa) / Rx, v = (-dx * sa + dy * ca) / Ry;
                    float aT = Mathf.Atan2(v, u);
                    float kenar = 0.8f + 0.35f * Mathf.PerlinNoise(tohum + Mathf.Cos(aT) * 1.6f, tohum + Mathf.Sin(aT) * 1.6f);
                    float e = Mathf.Sqrt(u * u + v * v) / kenar;
                    if (e >= 1f) continue;
                    float ic = 0.75f + 0.25f * Mathf.PerlinNoise(x * 0.09f + tohum, y * 0.09f); // kalınlık dalgası
                    float m = (1f - Mathf.SmoothStep(0.35f, 1f, e)) * ic * guc;
                    int i = y * LekeN + x; byte b = (byte)Mathf.Clamp(Mathf.RoundToInt(m * 255f), 0, 255);
                    if (b > lekePiksel[i]) lekePiksel[i] = b;
                }
        }

        /// Peçete parmağın altında: yüzde değdiği noktanın çevresindeki leke 'yol' (piksel) kadar sürtmeyle azalır. Silindiyse true.
        bool LekeSil(Vector2 y, float yol)
        {
            if (lekeKat == null || yuzCarp == null || lekePiksel == null) return false;
            var vp = new Vector3((y.x - yuzKok.anchoredPosition.x) / EkranG + 0.5f, (y.y - yuzKok.anchoredPosition.y) / EkranY + 0.5f, 0f);
            if (vp.x < 0f || vp.x > 1f || vp.y < 0f || vp.y > 1f) return false;
            if (!yuzCarp.Raycast(yuzKam.ViewportPointToRay(vp), out var hit, 3f)) return false;
            float r = 0.017f * lekePxM; // peçetenin değdiği yer ~1,7 cm
            var c0 = UvPx(hit.textureCoord); float cx = c0.x, cy = c0.y;
            int R = Mathf.CeilToInt(r) + 1; float azal = Mathf.Min(1f, yol * 0.02f) * 255f; float once = lekeKalan;
            for (int yy = Mathf.Max(0, (int)cy - R); yy <= Mathf.Min(LekeN - 1, (int)cy + R); yy++)
                for (int x = Mathf.Max(0, (int)cx - R); x <= Mathf.Min(LekeN - 1, (int)cx + R); x++)
                {
                    int i = yy * LekeN + x; if (lekePiksel[i] == 0) continue;
                    float dx = x + 0.5f - cx, dy = yy + 0.5f - cy; float d = Mathf.Sqrt(dx * dx + dy * dy) / r;
                    if (d >= 1f) continue;
                    float a = azal * (1f - d * d);
                    int yeni = Mathf.Max(0, Mathf.RoundToInt(lekePiksel[i] - a));
                    lekeKalan -= lekePiksel[i] - yeni; lekePiksel[i] = (byte)yeni;
                }
            if (lekeKalan >= once) return false;
            lekeKirli = true;
            float t = Time.unscaledTime;
            if (t - lekeYukle > 0.05f) LekeYukle();
            // her çeyrekte küçük ışıltı (ilerleme hissi)
            int esik = Mathf.FloorToInt(lekeKalan / lekeIlk * 4f);
            if (esik < lekeEsik) { lekeEsik = esik; Ses.Cal(Ses.Tur.Isilti, 0.35f, 1.3f + (3 - esik) * 0.08f); }
            return true;
        }

        void LekeYukle() { if (!lekeKirli || lekeMaske == null) return; lekeMaske.SetPixelData(lekePiksel, 0); lekeMaske.Apply(false, false); lekeKirli = false; lekeYukle = Time.unscaledTime; }

        /// Kalan leke ilk lekenin %7'sinden azsa: son izler 0,3 sn'de söner, true.
        bool LekeBitti()
        {
            if (lekeKat == null || lekeKalan > lekeIlk * 0.07f) return false;
            LekeYukle();
            if (lekeKatMat != null) PrimeTween.Tween.Custom(lekeKatMat, lekeKatMat.GetFloat("_Yogunluk"), 0f, 0.3f, (m, a) => m.SetFloat("_Yogunluk", a), useUnscaledTime: true);
            return true;
        }

        void LekeTemizle()
        {
            if (lekeKat != null) Destroy(lekeKat.gameObject);
            if (lekeKatMat != null) Destroy(lekeKatMat);
            if (lekeBosMat != null) Destroy(lekeBosMat);
            if (lekeMaske != null) Destroy(lekeMaske);
            if (yuzCarp != null) Destroy(yuzCarp.gameObject);
            if (yuzBake != null) Destroy(yuzBake);
            lekeKat = null; lekeKatMat = lekeBosMat = null; lekeMaske = null; yuzCarp = null; yuzBake = null; lekePiksel = null;
        }
    }
}
