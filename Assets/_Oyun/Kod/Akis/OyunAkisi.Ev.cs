using UnityEngine;

namespace Yaramaz
{
    /// OyunAkisi parçası (meta ev faz 2, kullanıcı kararları 2026-12-16): ana sayfada ailenin evi 3B diorama olarak görünür.
    /// Yalnız menü odası (son düzenlenen) kurulur; kendi kamerası ekrana çizer, gölge/son işlem yok, yavaşça "nefes alır". Çocuk (görüntü kopyası) odada durur, en son konan eşyaya bakar. Menüden çıkınca oda ve kamera kaldırılır.
    /// Henüz ev içeriği yoksa pencere eskisi gibi seviyenin odasını gösterir.
    public partial class OyunAkisi
    {
        EvOda menuEv; Camera evKam; Transform evCocuk; float evNefes;
        readonly System.Collections.Generic.List<Transform> evBulutlar = new(); Transform evGok;

        /// Ana sayfada ev (kullanıcı isteği 2026-12-16, "Sims gibi"): pencere değil, menünün arkasında tam ekran 3B diorama.
        /// Oda (zemin + arka ve sol duvar, ön duvarlar kesik) 45° açıdan, yukarıdan görünür; menü düğmeleri üstünde durur.
        /// Oda, eski pencerenin ekrandaki yerine ortalanır. Ev yoksa false (eski canlı seviye penceresi).
        bool EvSahneAc()
        {
            var oda = Ev.MenuOdasi; if (oda == null) return false;
            if (menuEv == null || menuEv.Oda != oda) { EvPencereKaldir(); menuEv = EvOda.Kur(oda); EvCocukKur(); EvDekorKur(); }
            if (evKam == null)
            {
                evKam = new GameObject("EvKamerasi").AddComponent<Camera>();
                evKam.clearFlags = CameraClearFlags.SolidColor; evKam.backgroundColor = new Color(0.95f, 0.90f, 0.81f);
                evKam.fieldOfView = 30f; evKam.nearClipPlane = 0.3f; evKam.farClipPlane = 40f;
                var ek = evKam.GetComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>() ?? evKam.gameObject.AddComponent<UnityEngine.Rendering.Universal.UniversalAdditionalCameraData>();
                ek.renderShadows = false; ek.renderPostProcessing = false;
            }
            evKam.targetTexture = null; evKam.enabled = true;
            evKam.depth = (dunyaKamera != null ? dunyaKamera.depth : 0f) + 1f; // dünya kamerası menüde hiçbir şey çizmez; ev onun üstünde
            if (pencereResim != null) pencereResim.transform.parent.gameObject.SetActive(false);
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(false);
            FiltreGoster(false); // duvar kâğıdı kalkınca ev kamerasının kadraj çizgileri (KAYIT, köşeler) görünmesin
            evNefes = 0f; EvKameraUygula();
            return true;
        }

        /// Oda pencerenin eski yerine (ekran oranı) oturur; hafif nefes: birkaç derece yana salınır.
        void EvKameraUygula()
        {
            if (evKam == null || menuEv == null) return;
            var hedef = menuEv.transform.position + new Vector3(menuEv.En * 0.5f, 0.55f, menuEv.Derin * 0.5f);
            float yaw = -45f + Mathf.Sin(evNefes * 0.3f) * 3f, pitch = 34f + Mathf.Sin(evNefes * 0.21f + 1f) * 1f;
            var yon = Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
            float ae = menuEv.En + 2.4f, ad = menuEv.Derin + 2.4f; // bahçe adası dahil
            float r = Mathf.Sqrt(ae * ae + ad * ad) * 0.5f * 0.8f; // adanın yarıçapı (köşeler hafif taşabilir: ev büyük görünsün)
            float oran = 0.5f;            // oda ekran yüksekliğinin yaklaşık yarısını kaplar
            float py = 0.5f;              // odanın ekrandaki dikey merkezi (0 alt, 1 üst)
            var pr = pencereResim != null ? (RectTransform)pencereResim.transform.parent : null;
            if (pr != null)
            {
                var k = new Vector3[4]; pr.GetWorldCorners(k);
                oran = Mathf.Clamp((k[1].y - k[0].y) / Mathf.Max(1f, Screen.height), 0.3f, 0.7f);
                py = Mathf.Clamp01((k[0].y + k[1].y) * 0.5f / Mathf.Max(1f, Screen.height));
            }
            float yarim = evKam.fieldOfView * 0.5f * Mathf.Deg2Rad * oran;
            float yatay = Mathf.Atan(Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad) * evKam.aspect) * 0.95f; // dar ekranda yana sığsın
            float d = r / Mathf.Sin(Mathf.Min(yarim, yatay));
            evKam.transform.SetPositionAndRotation(hedef - yon * d, Quaternion.LookRotation(yon));
            evKam.ResetProjectionMatrix();
            var m = evKam.projectionMatrix; m[1, 2] = -(2f * py - 1f); evKam.projectionMatrix = m; // odayı pencerenin yerine kaydır
            if (evGok != null)
            {
                float uz = evKam.farClipPlane * 0.9f, yuk = 2f * uz * Mathf.Tan(evKam.fieldOfView * 0.5f * Mathf.Deg2Rad) * 2.2f;
                evGok.SetPositionAndRotation(evKam.transform.position + evKam.transform.forward * uz, evKam.transform.rotation);
                evGok.localScale = new Vector3(yuk * evKam.aspect, yuk, 1f);
            }
        }

        void EvPencereKaldir()
        {
            if (evKam != null) { evKam.enabled = false; evKam.ResetProjectionMatrix(); }
            if (menuEv != null) { Destroy(menuEv.gameObject); menuEv = null; evCocuk = null; evBulutlar.Clear(); }
            if (evGok != null) evGok.gameObject.SetActive(false);
            if (pencereResim != null) pencereResim.transform.parent.gameObject.SetActive(true);
            if (menuArkaPlan != null) menuArkaPlan.gameObject.SetActive(kameraMenude);
            FiltreGoster(true);
        }

        void FiltreGoster(bool ac)
        {
            var c = kameraFiltresi != null ? kameraFiltresi.GetComponentInParent<Canvas>() : null;
            if (c != null) c.rootCanvas.enabled = ac;
        }

        /// Çocuğun görüntü kopyası (seviyedeki çocuktan; oyun bileşenleri sökülür, animasyonu boşta döner).
        void EvCocukKur()
        {
            var c = yonetici != null ? yonetici.cocuk : null; if (c == null || menuEv == null) return;
            var an = c.GetComponentInChildren<Animator>(); if (an == null) return;
            var tut = new GameObject("Cocuk"); tut.SetActive(false); tut.transform.SetParent(menuEv.transform, false);
            var g = Instantiate(an.gameObject, tut.transform); g.transform.localPosition = Vector3.zero; g.transform.localRotation = Quaternion.identity;
            foreach (var m in g.GetComponentsInChildren<MonoBehaviour>(true)) DestroyImmediate(m);
            foreach (var col in g.GetComponentsInChildren<Collider>(true)) DestroyImmediate(col);
            foreach (var r in g.GetComponentsInChildren<Renderer>(true)) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; }
            var a2 = g.GetComponent<Animator>(); if (a2 != null) { a2.applyRootMotion = false; a2.cullingMode = AnimatorCullingMode.CullCompletely; }
            var bos = menuEv.BosHucre(new Vector2Int(menuEv.Oda.boyut.x / 2 + 1, menuEv.Oda.boyut.y / 3), new Vector2Int(2, 2));
            tut.transform.localPosition = new Vector3((bos.x + 1) * EvOda.H, 0f, (bos.y + 1) * EvOda.H);
            tut.transform.localRotation = Quaternion.Euler(0f, 200f, 0f);
            tut.SetActive(true);
            evCocuk = tut.transform;
        }

        void EvMenuGuncelle()
        {
            if (evKam == null || !evKam.enabled) return;
            float dt = Time.unscaledDeltaTime;
            evNefes += dt; EvKameraUygula();
            // bulutlar arkada yavaşça soldan sağa kayar, kenara varınca öbür uca döner
            foreach (var b in evBulutlar)
            {
                if (b == null) continue;
                var p = b.localPosition; p.x += dt * 0.12f * (0.7f + (b.GetSiblingIndex() % 3) * 0.2f);
                if (p.x > 9f) p.x = -6f; b.localPosition = p;
            }
        }

        // ---- ana sayfa arka planı (kullanıcı isteği 2026-12-16: "arka plan boş kalmasın"): ev, çimenli bir bahçe adasının
        // üstünde durur (altında toprak katmanı), çevresinde yuvarlak keçe çalılar, birkaç basamak taşı; gökyüzü yumuşak renk
        // geçişi, arkada yavaş kayan keçe bulutlar. Hepsi Kutu3B (seviye odalarıyla aynı keçe), gölgesiz; ~30 parça.
        void EvDekorKur()
        {
            if (menuEv == null) return;
            var kok = new GameObject("Dekor").transform; kok.SetParent(menuEv.transform, false);
            float en = menuEv.En, de = menuEv.Derin;
            Color cim = new(0.56f, 0.72f, 0.44f), cimKoyu = new(0.44f, 0.62f, 0.36f), toprak = new(0.55f, 0.40f, 0.29f), tas = new(0.80f, 0.76f, 0.70f);
            DekorKutu(kok, new Vector3(en * 0.5f, -0.33f, de * 0.5f), new Vector3(en + 2.4f, 0.28f, de + 2.4f), cim, 0.12f);
            DekorKutu(kok, new Vector3(en * 0.5f, -0.75f, de * 0.5f), new Vector3(en + 2.2f, 0.6f, de + 2.2f), toprak, 0.08f);
            DekorKutu(kok, new Vector3(en * 0.5f, -1.15f, de * 0.5f), new Vector3(en + 1.6f, 0.3f, de + 1.6f), toprak * 0.85f, 0.2f);
            // çalılar: odanın arkasında ve yanlarında (kameradan görünen kenarlarda değil, oda ön yüzünü kapatmasın)
            Vector4[] cali = { new(-0.7f, 0.3f, de + 0.6f, 0.62f), new(-0.75f, 0.25f, de * 0.4f, 0.5f), new(en * 0.35f, 0.28f, de + 0.75f, 0.56f),
                               new(en + 0.7f, 0.3f, de + 0.6f, 0.66f), new(en + 0.8f, 0.22f, de * 0.2f, 0.44f), new(-0.6f, 0.2f, -0.7f, 0.4f), new(en * 0.75f, 0.24f, de + 0.8f, 0.48f) };
            foreach (var c in cali)
            {
                DekorKutu(kok, new Vector3(c.x, c.y - 0.2f, c.z), Vector3.one * c.w, cimKoyu, 0.5f);
                DekorKutu(kok, new Vector3(c.x + c.w * 0.35f, c.y - 0.25f, c.z - c.w * 0.2f), Vector3.one * c.w * 0.7f, cim * 1.05f, 0.5f);
            }
            // basamak taşları: odanın önünden bahçe kenarına
            for (int i = 0; i < 4; i++) DekorKutu(kok, new Vector3(en * 0.6f + i * 0.05f, -0.17f, -0.35f - i * 0.32f), new Vector3(0.32f, 0.06f, 0.22f), tas, 0.4f);
            // gökyüzü: kameranın arkasında değil, uzakta kameraya bakan renk geçişli düzlem
            if (evGok == null)
            {
                var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "EvGok";
                var t = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                for (int y = 0; y < 64; y++) t.SetPixel(0, y, Color.Lerp(new Color(0.96f, 0.90f, 0.80f), new Color(0.70f, 0.84f, 0.92f), Mathf.SmoothStep(0f, 1f, y / 63f)));
                t.Apply(false, true);
                var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", Color.white);
                q.GetComponent<MeshRenderer>().sharedMaterial = m; q.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                evGok = q.transform;
            }
            evGok.gameObject.SetActive(true);
            // bulutlar: odanın arkasında, yukarıda
            for (int i = 0; i < 5; i++)
            {
                var b = new GameObject("Bulut").transform; b.SetParent(kok, false);
                b.localPosition = new Vector3(-5f + i * 3.1f, 3.2f + (i % 2) * 0.8f, de + 5f + (i % 3) * 1.5f);
                float o = 0.8f + (i % 3) * 0.25f;
                DekorKutu(b, Vector3.zero, new Vector3(1.1f, 0.5f, 0.5f) * o, Color.white, 0.5f);
                DekorKutu(b, new Vector3(0.35f, 0.18f, 0f) * o, new Vector3(0.7f, 0.6f, 0.5f) * o, Color.white, 0.5f);
                DekorKutu(b, new Vector3(-0.38f, 0.08f, 0.05f) * o, new Vector3(0.55f, 0.45f, 0.45f) * o, new Color(0.97f, 0.97f, 0.98f), 0.5f);
                evBulutlar.Add(b);
            }
        }

        static void DekorKutu(Transform ust, Vector3 yer, Vector3 boy, Color renk, float kose)
        {
            var g = new GameObject("Parca", typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(ust, false); g.transform.localPosition = yer;
            var k = g.AddComponent<Kutu3B>(); k.boyut = boy; k.kose = kose; k.malzeme = Kutu3B.Malzeme.Duz; k.renk = renk;
            g.SetActive(true);
        }
    }
}
