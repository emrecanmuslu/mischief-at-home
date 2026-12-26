using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kamera ile hedefler (çocuk, tutulan eşya) ve otomatik kamera odağı (EvKamerasi.OtoOdak: anne gelişi, uzaktan etki, yakın bakış)
    /// arasına giren duvar/mobilyayı yumuşakça yarı saydam yapar.
    /// Saydamken malzeme saydam eşine geçer, renk MaterialPropertyBlock ile; çıkınca eski haline döner.
    /// Işın sorgusu saniyede 10 kez yapılır (her kare değil).
    /// </summary>
    public class Saydamlastirici : MonoBehaviour
    {
        public Camera kamera;
        public Transform[] hedefler;
        /// Şu an parmakla tutulan eşya (o da hedef sayılır).
        public static Transform Tutulan;
        /// Bu noktadaki hedef için hiçbir şey saydamlaşmaz (iki oda, A3b: geçitteki ya da öbür odadaki çocuk duvarı açmasın).
        public static System.Func<Vector3, bool> Atla;
        [Range(0.05f, 1f)] public float saydamlik = 0.28f;
        public LayerMask katman = ~0;

        class Durum { public Renderer r; public Material asil; public Color renk; public float a = 1f; public bool istenen; }
        readonly Dictionary<Renderer, Durum> durumlar = new();
        readonly List<Renderer> silinecek = new();
        readonly RaycastHit[] isabet = new RaycastHit[16];
        static MaterialPropertyBlock mpb;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        float sayac;
        static Saydamlastirici ornek;
        void OnEnable() => ornek = this;

        /// Şu an saydamlaştırılmış çizicinin asıl (opak) malzemesi; saydam değilse null (yakından bakış kopyası opak görünsün).
        public static Material AsilMalzeme(Renderer r) => ornek != null && r != null && ornek.durumlar.TryGetValue(r, out var d) ? d.asil : null;

        void LateUpdate()
        {
            if (kamera == null) return;
            sayac -= Time.unscaledDeltaTime;
            if (sayac <= 0f) { sayac = 0.1f; Tara(); }
            float dt = Time.unscaledDeltaTime;
            silinecek.Clear();
            foreach (var d in durumlar.Values)
            {
                if (d.r == null) { silinecek.Add(d.r); continue; } // seviye yeniden kuruldu: nesne yok edildi
                float hedefA = d.istenen ? saydamlik : 1f;
                d.a = Mathf.MoveTowards(d.a, hedefA, dt * 4f);
                Uygula(d);
                if (!d.istenen && d.a >= 1f) silinecek.Add(d.r);
            }
            foreach (var r in silinecek) { var d = durumlar[r]; if (d.r == null) { durumlar.Remove(r); continue; } d.r.sharedMaterial = d.asil; d.r.SetPropertyBlock(null); durumlar.Remove(r); } // asıl (renk eşi) malzeme rengi taşır
        }

        void Tara()
        {
            foreach (var d in durumlar.Values) d.istenen = false;
            Vector3 k = kamera.transform.position;
            for (int hi = 0; hi <= hedefler.Length; hi++)
            {
                var h = hi < hedefler.Length ? hedefler[hi] : Tutulan;
                if (h == null || !h.gameObject.activeInHierarchy || (Atla != null && Atla(h.position))) continue;
                Isin(k, h.position, h, 0.12f);
            }
            // otomatik kamera dönüşü (TestFlight 1.0.0 (32) bulgusu, 2026-12-27, Seviye 23 KAM 2: anne gelince kamera ona döndü ama
            // arada bölme duvarı vardı, oyuncu duvarı gördü). Genel kural: kamera kendiliğinden bir odağa döndüğünde (anne gelişi,
            // uzaktan etki, yakın bakış) kamera ile odak arasındaki her şey saydamlaşır; dönüş bitince eski haline yumuşakça döner.
            // Sorgu yalnız odak sürerken ve yine saniyede 10 kez yapılır; odak kişiyse (anne) gövdesi boyunca iki ışın.
            var ek = EvKamerasi.Etkin;
            if (ek != null && ek.OtoOdak(out var p, out var sahip, out bool kisi))
            {
                if (kisi) { Isin(k, p + Vector3.up * 1.35f, sahip, 0.18f); Isin(k, p + Vector3.up * 0.6f, sahip, 0.18f); }
                else Isin(k, p, sahip, 0.12f);
            }
        }

        /// Kameradan hedef noktaya küre taraması: aradaki çiziciler saydam istenir (hedefin kendisi ve onu taşıyan atlanır).
        void Isin(Vector3 k, Vector3 hedef, Transform h, float yaricap)
        {
            Vector3 yon = hedef - k; float mesafe = yon.magnitude - 0.35f;
            if (mesafe <= 0) return;
            int n = Physics.SphereCastNonAlloc(k, yaricap, yon.normalized, isabet, mesafe, katman, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = isabet[i].collider;
                if (h != null && (c.transform.IsChildOf(h) || h.IsChildOf(c.transform))) continue;
                var r = c.GetComponent<Renderer>(); if (r == null) continue;
                if (!durumlar.TryGetValue(r, out var d))
                {
                    var saydam = SaydamEsi(Parca.Esas(r.sharedMaterial)); if (saydam == null) continue;
                    var kutu = c.GetComponent<Kutu3B>();
                    var asil = r.sharedMaterial;
                    var renk = kutu != null ? kutu.renk : asil.HasProperty(BaseColor) ? asil.GetColor(BaseColor) : Color.white;
                    d = new Durum { r = r, asil = asil, renk = renk };
                    r.sharedMaterial = saydam;
                    durumlar[r] = d;
                }
                d.istenen = true;
            }
        }

        static bool Ayni(Material m, Material a) => m == a || (a != null && m.name == a.name);

        /// Malzemenin yarı saydam eşi (ortak keçe malzemeleri hazır eşine, dokulu URP/Lit bir kez üretilen önbellekli eşine; yoksa null).
        /// Evim önizlemesi de kullanır (EvDuzenle.Saydam). Renk eşi verilirse önce Parca.Esas ile asıl malzemeye çevrilmeli.
        public static Material SaydamEsi(Material m)
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null || m == null) return null;
            // bölüm eşyaları Addressables paketinden gelir (Revize 4): ortak malzemenin paket kopyası da adından tanınır
            if (Ayni(m, ay.plastik)) return ay.plastikSaydam;
            if (Ayni(m, ay.duzRenk)) return ay.duzSaydam;
            if (Ayni(m, ay.ahsap)) return ay.ahsapSaydam;
            // dokulu model malzemesi (KayKit vb.): saydam eşi bir kez üretilir, önbellekte durur
            if (m.shader != null && (m.shader.name == "Universal Render Pipeline/Lit" || m.shader.name == "Yaramaz/DuvarDesen") && m.GetFloat("_Surface") < 0.5f) // duvar deseni (2026-12-21): desen saydamken de görünür
            {
                if (!ekler.TryGetValue(m, out var e))
                {
                    e = new Material(m) { name = m.name + "_Saydam" };
                    e.SetFloat("_Surface", 1f); e.SetFloat("_Blend", 0f); e.SetFloat("_ZWrite", 0f);
                    e.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); e.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                    e.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); e.SetOverrideTag("RenderType", "Transparent");
                    e.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
                    ekler[m] = e;
                }
                return e;
            }
            return null;
        }
        static readonly System.Collections.Generic.Dictionary<Material, Material> ekler = new();

        /// Asıl malzemesi yok olmuş (bırakılan Addressables paketinden gelen) saydam eşleri yok eder (bölüm geçişinde; performans paketi 2).
        public static void OnbellekTemizle()
        {
            System.Collections.Generic.List<Material> sil = null;
            foreach (var kv in ekler) if (kv.Key == null || kv.Value == null) (sil ??= new()).Add(kv.Key);
            if (sil == null) return;
            foreach (var k in sil) { var e = ekler[k]; ekler.Remove(k); if (e != null) Object.Destroy(e); }
        }

        static void Uygula(Durum d) { var c = d.renk; c.a = d.a; Boya(d.r, c); }

        static void Boya(Renderer r, Color c)
        {
            mpb ??= new MaterialPropertyBlock();
            r.GetPropertyBlock(mpb); mpb.SetColor(BaseColor, c); r.SetPropertyBlock(mpb);
        }
    }
}
