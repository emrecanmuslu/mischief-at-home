using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kumaş örtü (Seviye 3, 2026-12-15). Gerçek kumaş benzetimi yerine "fizikli hissettiren" biçimler (kullanıcı 2026-12-15:
    /// eski verlet örtü titriyor, lastik gibi uzuyor, takılıyordu): hiçbir an kısıt/çarpışma çözülmez, uzama ve titreme olamaz.
    ///  - Duruyor: altındaki yüzeylere serilmiş biçim (bir kez ölçülür: ortası yüzeyde düz, kenardan aşağı sarkar, yere yayılır).
    ///  - Tutuluyor: parmaktaki noktadan kıvrımlı sarkar; taşınırken etek arkadan gelir (yay), yüzeye değen kısım üstüne yayılır.
    ///  - Bırakıldı: ortası önce iner, kenarlar dalgalanarak en son açılır; hedefe (sepet) yakın bırakılırsa üstüne oturur.
    /// Performans: yalnız tutulurken ve iniş canlandırmasında hesap var; durunca Update boş döner.
    /// Örtü indiğinde "hedef"in üstünü kapatıyorsa bir kez "Konuldu ortu → hedef" yayınlanır.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class Ortu : Etkilesimli, ISuruklenir, ITestCozum, IBaslangicDurumu
    {
        /// Yerleşim durumu (Dünya 2, 2026-12-19): "hedef=kanepe" örtünün örttüğü sayılan nesne.
        public void BaslangicDurumu(string durum)
        {
            if (DurumMetni.Ayir(durum).TryGetValue("hedef", out var v)) hedef = v;
        }

        [Tooltip("Kenar uzunluğu (m) ve kenar başına nokta")] public float boy = 0.58f; public int n = 13;
        [Tooltip("Örttüğü sayılan nesnenin kimliği")] public string hedef = "sepet";
        public Color renk1 = new(0.86f, 0.36f, 0.32f), renk2 = new(0.98f, 0.95f, 0.88f);
        [Tooltip("Başta serildiği yer (dünya)")] public Vector3 baslangicYeri;
        [Tooltip("Tutulan nokta yüzeyin bu kadar üstünde taşınır (m)")] public float kaldirma = 0.32f;
        [Tooltip("Taşırken tutulan noktanın en düşük yüksekliği (m)")] public float enAzTasima = 1.15f;
        [Tooltip("Hedefin bu kadar yakınına (m, yatay) bırakılırsa örtü hedefin tam üstüne oturur")] public float miknatis = 0.3f;
        [Tooltip("Başta katlanmış durur (kenar oranı; 1 = açık serili). Katlı örtü sandalye/minder kenarından sarkmaz, içine geçmez (2026-12-15)")]
        [Range(0.2f, 1f)] public float katli = 0.36f;
        [Tooltip("Başta duvarda askıda durur (2026-12-16, kullanıcı: sandalyede oturağın içine giriyordu). Nesnenin ileri yönündeki duvara, " +
                 "konumu askının (üst kenarın ortası) yeri olur; örtü kıvrımlı sarkar.")] public bool asili;

        const float Kalinlik = 0.008f, SarkmaAcik = 0.2f, InisSure = 0.42f, Gecikme = 0.16f;

        enum Hal { Duruyor, Tutuluyor, Iniyor }
        Hal hal = Hal.Duruyor;
        Vector3[] p, bas, hedefP; Vector2[] duz; // anlık, inişin başı, serilmiş biçim; düz ızgara konumu (yerel, ortadan)
        float[] inisGec; float inisT, gecisT, enUzak, aci; bool inisSesi, ortuldu;
        int tutulan = -1; Vector3 tut, tutHiz, tutHedef, salinim, salinimHiz;
        Mesh ag; Vector3[] kose; Vector3[] nor; MeshFilter mf; BoxCollider tutamak;
        Camera kam; Material m1, m2; PrimeTween.Tween vurguTw;
        static readonly RaycastHit[] isin = new RaycastHit[12];

        /// İpucu parlaması: örtünün renkleri açılıp kapanır (dönüşüm ölçeklenmez: kumaş dünya konumunda hesaplanır).
        public override void Vurgu(bool acik)
        {
            vurguTw.Stop(); VurguRenk(0f);
            if (acik && m1 != null) vurguTw = PrimeTween.Tween.Custom(this, 0f, 1f, 0.55f, (t, v) => t.VurguRenk(v), PrimeTween.Ease.InOutSine, -1, PrimeTween.CycleMode.Yoyo, useUnscaledTime: true);
        }

        void VurguRenk(float v)
        {
            if (m1 == null) return;
            m1.SetColor("_BaseColor", Color.Lerp(renk1, Color.white, v * 0.35f));
            m2.SetColor("_BaseColor", Color.Lerp(renk2, new Color(1f, 0.93f, 0.6f), v * 0.5f));
        }

        [Tooltip("Oyuncu tutamaz; yalnız koddan sürülür (Seviye 17 masa örtüsü: çocuk çeker)")] public bool oyuncuTutamaz;
        public bool Suruklenebilir => isActiveAndEnabled && !oyuncuTutamaz;
        [System.NonSerialized] public Transform takip; // tutulurken tutulan nokta bunu izler (çocuğun eli)

        bool hazir;
        void Start() => Hazirla();

        /// Ağı ve başlangıç biçimini kurar (Start'tan önce koddan da çağrılabilir; bir kez).
        public void Hazirla()
        {
            if (hazir) return;
            hazir = true;
            kam = Camera.main;
            mf = GetComponent<MeshFilter>();
            tutamak = GetComponent<BoxCollider>(); if (tutamak == null) tutamak = gameObject.AddComponent<BoxCollider>();
            tutamak.isTrigger = true;
            int N = n * n; p = new Vector3[N]; bas = new Vector3[N]; hedefP = new Vector3[N]; duz = new Vector2[N]; inisGec = new float[N];
            float a = boy / (n - 1);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++) duz[y * n + x] = new Vector2((x - (n - 1) * 0.5f) * a, (y - (n - 1) * 0.5f) * a);
            AgKur();
            aci = transform.eulerAngles.y;
            var b = baslangicYeri == Vector3.zero ? transform.position : baslangicYeri;
            if (asili) As(b, hedefP); else Ser(b, aci, hedefP, katli);
            System.Array.Copy(hedefP, p, N);
            AgGuncelle(); TutamakGuncelle();
        }

        // ---- yüzey ölçümü ----
        static bool Gecerli(Collider k)
        {
            if (k.attachedRigidbody != null && !k.attachedRigidbody.isKinematic) return false; // oyuncak/eşya: örtü onları itmez
            if (k.GetComponentInParent<Cocuk>() != null || k.GetComponentInParent<Ortu>() != null) return false;
            return true;
        }

        /// (x, z) noktasında, "ust" yüksekliğinden aşağıdaki ilk geçerli yüzeyin yüksekliği (yoksa zemin 0).
        static float Yuzey(float x, float z, float ust)
        {
            // ters yüzler de sayılır (2026-12-15): sandalye modelinde minderin üst yüzü ters yönlü, ışın içinden geçip örtüyü minderin altına seriyordu
            bool arka = Physics.queriesHitBackfaces; Physics.queriesHitBackfaces = true;
            int c = Physics.RaycastNonAlloc(new Vector3(x, ust, z), Vector3.down, isin, ust + 0.5f, ~0, QueryTriggerInteraction.Ignore);
            Physics.queriesHitBackfaces = arka;
            float en = 0f, uz = float.MaxValue;
            for (int i = 0; i < c; i++)
            {
                var h = isin[i]; if (h.distance <= 0f || h.distance >= uz || !Gecerli(h.collider)) continue;
                uz = h.distance; en = h.point.y;
            }
            return Mathf.Max(en, 0f);
        }

        /// Serilmiş biçim: merkezden her noktaya doğru yüzey boyunca yürünür; kumaş boyu korunur (basamaktan sarkar, sonra yayılır).
        /// Duvarda askı: üst kenar askıda toplanır, kumaş kıvrımlarla (yan yana dalga) aşağı sarkar, alt kenar hafifçe açılır.
        /// Duvar, askı noktasından nesnenin ileri yönüne atılan ışınla bulunur (bulunmazsa askı noktası duvar sayılır).
        void As(Vector3 aski, Vector3[] cikti)
        {
            Vector3 ileri = transform.forward; ileri.y = 0f; ileri.Normalize();
            Vector3 sag = Vector3.Cross(Vector3.up, ileri);
            Vector3 duvar = aski;
            if (Physics.Raycast(aski - ileri * 0.3f, ileri, out var h, 1f, ~0, QueryTriggerInteraction.Ignore)) duvar = h.point;
            float yarim = boy * 0.5f;
            // kanca (mobil test 3, 2026-12-22): askı noktası duvarın önündeyse üst kenar kancada toplanır, kumaş aşağı doğru duvara yaslanır
            float uzak = Mathf.Clamp(Vector3.Dot(duvar - aski, ileri), 0f, 0.12f);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int i = y * n + x;
                    float u = duz[i].x / yarim;               // -1..1 yatay
                    float v = (duz[i].y + yarim) / boy;      // 0 üst .. 1 alt
                    float gen = uzak > 0.005f ? Mathf.Lerp(0.12f, 0.62f, Mathf.Sqrt(v)) : Mathf.Lerp(0.38f, 0.62f, v); // üstte toplu, aşağıda açılır
                    float kivrim = Mathf.Sin(u * Mathf.PI * 2.5f) * 0.5f + 0.5f;
                    float derin = 0.012f + kivrim * Mathf.Lerp(0.012f, 0.035f, v);
                    float yasla = 1f - Mathf.Clamp01(v * 2.5f); yasla *= yasla; // kancadan duvara iniş
                    cikti[i] = duvar - ileri * (derin + uzak * yasla) + sag * (duz[i].x * gen) + Vector3.down * (v * boy * 0.92f);
                }
        }

        void Ser(Vector3 merkez, float yon, Vector3[] cikti, float olcek = 1f)
        {
            var don = Quaternion.Euler(0f, yon, 0f);
            float ust = merkez.y + 0.6f;
            float my = Yuzey(merkez.x, merkez.z, ust) + Kalinlik + (olcek < 0.999f ? 0.012f : 0f); // katlı örtü kalın: yüzeyle çakışmasın
            const float ds = 0.02f;
            for (int i = 0; i < n * n; i++)
            {
                var o = don * new Vector3(duz[i].x, 0f, duz[i].y) * olcek;
                float r = o.magnitude;
                var q = new Vector3(merkez.x, my, merkez.z);
                if (r > 1e-5f)
                {
                    var d = o / r; float kalan = r;
                    while (kalan > 1e-4f)
                    {
                        float adim = Mathf.Min(ds, kalan);
                        float nx = q.x + d.x * adim, nz = q.z + d.z * adim;
                        float h = Yuzey(nx, nz, ust) + Kalinlik;
                        if (h > q.y + 0.12f)
                        {
                            // yüksek engel (sandalye arkalığı, duvar): kumaş dibinde yığılır, artanı engele biraz yaslanır
                            q.x -= d.x * 0.006f; q.z -= d.z * 0.006f;
                            if (olcek > 0.999f) q.y += Mathf.Min(kalan * 0.5f, h - q.y - 0.02f); // katlıyken engele tırmanmaz
                            break;
                        }
                        q.x = nx; q.z = nz; kalan -= adim;
                        if (h > q.y) q.y = h; // alçak yükselti (sepet kulpu, küçük basamak): üstünden geçer
                        else if (h < q.y - 0.004f) { float dy = Mathf.Min(kalan, q.y - h); q.y -= dy; kalan -= dy; } // kenar: aşağı sarkar
                    }
                }
                cikti[i] = q;
            }
        }

        // ---- güncelleme ----
        void Update()
        {
            if (hal == Hal.Duruyor) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            if (hal == Hal.Tutuluyor) Sark(dt);
            else Inis(dt);
            AgGuncelle();
        }

        /// Tutulan noktadan sarkma: halka halka iner, kıvrımlar dalgalı; hareket yönünün tersine etek savrulur (yay-sönüm).
        void Sark(float dt)
        {
            var once = tut;
            if (takip != null) tutHedef = takip.position;
            tut = Vector3.SmoothDamp(tut, tutHedef, ref tutHiz, 0.07f, 3.5f, dt);
            var hiz = (tut - once) / Mathf.Max(dt, 1e-4f);
            // salınım: yay hedefi hızın tersi; kritikaltı sönüm (bir iki kez sallanıp durur)
            var hedefSal = Vector3.ClampMagnitude(-hiz * 0.09f, 0.22f); hedefSal.y = 0f;
            salinimHiz += ((hedefSal - salinim) * 120f - salinimHiz * 9f) * dt;
            salinim += salinimHiz * dt;
            gecisT = Mathf.Min(1f, gecisT + dt / 0.28f);
            float g = 1f - (1f - gecisT) * (1f - gecisT);
            var don = Quaternion.Euler(0f, aci, 0f);
            var merkez = duz[tutulan];
            float zaman = Time.time;
            // önce ağırlık merkezi parmağın altına gelsin: yatay sapmaların ortalaması düşülür
            Vector3 ort = Vector3.zero; int N = n * n;
            for (int i = 0; i < N; i++) { hedefP[i] = SarkNokta(i, merkez, don, zaman); ort += hedefP[i]; }
            ort /= N; ort.y = 0f;
            float ust = tut.y + 0.05f;
            // kararlılık (mobil test 3, 2026-12-22; kullanıcı: "örtünün fiziği çok bozuluyor, tutunca da bozuluyor"): yüzey ölçümü
            // her karede her noktada yeniden yapılır; nokta bir masa/tezgâh kenarının üstünde gidip gelince yüzey yüksekliği iki değer
            // arasında atlıyor, kumaş karede bir sıçrıyor, kenarda yırtılmış gibi görünüyordu. Artık her nokta hedefine yumuşakça
            // yaklaşır (kenar sıçraması ~0,06 sn'de söner) ve yüzeye yayılma payı sınırlı (en çok 12 cm dışa).
            float yumus = 1f - Mathf.Exp(-dt * 16f);
            for (int i = 0; i < N; i++)
            {
                var q = hedefP[i] - ort;
                float oran = enUzak > 0f ? (duz[i] - merkez).magnitude / enUzak : 0f;
                q += salinim * oran + tut; q.y += salinim.magnitude * oran * 0.35f;
                // yüzeye değen kısım: altına girmez, üstüne yayılır (dışa doğru itilir)
                float h = Yuzey(q.x, q.z, ust) + Kalinlik;
                if (q.y < h)
                {
                    var yan = q - tut; yan.y = 0f; float m = yan.magnitude;
                    if (m > 1e-4f) q += yan / m * Mathf.Min((h - q.y) * 0.7f, 0.12f);
                    q.y = h;
                }
                var hedefNokta = Vector3.Lerp(bas[i], q, g);
                p[i] = gecisT < 1f ? hedefNokta : Vector3.Lerp(p[i], hedefNokta, yumus);
            }
            p[tutulan] = Vector3.Lerp(bas[tutulan], tut, g);
        }

        Vector3 SarkNokta(int i, Vector2 merkez, Quaternion don, float zaman)
        {
            var d = duz[i] - merkez; float r = d.magnitude;
            if (r < 1e-5f) return Vector3.zero;
            float t = Mathf.Atan2(d.y, d.x);
            float kivrim = 1f + 0.45f * Mathf.Sin(t * 5f + r * 6f) + 0.04f * Mathf.Sin(zaman * 2.1f + r * 9f); // dikey kıvrımlar, hafif esinti
            float yat = r * SarkmaAcik * kivrim;
            var yon = don * new Vector3(Mathf.Cos(t), 0f, Mathf.Sin(t));
            return yon * yat + Vector3.down * Mathf.Sqrt(Mathf.Max(0f, r * r - yat * yat)); // boy korunur: uzama yok
        }

        /// İniş: ortası önce, kenarlar gecikmeli; yatayda hızlı açılır, dikeyde ivmelenerek düşer, altında hava kabarır.
        void Inis(float dt)
        {
            inisT += dt; bool bitti = true;
            for (int i = 0; i < n * n; i++)
            {
                float u = Mathf.Clamp01((inisT - inisGec[i]) / InisSure); if (u < 1f) bitti = false;
                float yat = 1f - (1f - u) * (1f - u), dik = u * u;
                var q = new Vector3(Mathf.Lerp(bas[i].x, hedefP[i].x, yat), Mathf.Lerp(bas[i].y, hedefP[i].y, dik), Mathf.Lerp(bas[i].z, hedefP[i].z, yat));
                q.y += Mathf.Sin(u * Mathf.PI) * 0.05f * (inisGec[i] / Gecikme); // kenarlar havada kabarır
                float k = Mathf.Clamp01((inisT - inisGec[i] - InisSure) / 0.3f); // oturunca küçük dalga, söner
                if (k > 0f && k < 1f) q.y += Mathf.Sin(k * Mathf.PI * 2f) * 0.006f * (1f - k) * (inisGec[i] / Gecikme);
                p[i] = q;
            }
            if (!inisSesi && inisT >= InisSure * 0.8f)
            {
                inisSesi = true;
                Ses.Cal3B(Ses.Tur.Birak, hedefP[(n * n) / 2], 0.45f, 0.75f, 8f); // kumaşın tok, yumuşak oturuşu
            }
            if (bitti && inisT > Gecikme + InisSure + 0.3f)
            {
                System.Array.Copy(hedefP, p, n * n);
                hal = Hal.Duruyor; TutamakGuncelle(); OrtuyorMu();
            }
        }

        void TutamakGuncelle()
        {
            // tutma kutusu: örtünün kapladığı alan (yerel), en az 4 cm kalın
            var b = new Bounds(kose[0], Vector3.zero); for (int i = 0; i < n * n; i++) b.Encapsulate(kose[i]);
            tutamak.center = b.center; tutamak.size = Vector3.Max(b.size, new Vector3(0.04f, 0.04f, 0.04f));
        }

        // ---- ağ: iki yüzlü, kareli (iki alt ağ: iki renk) ----
        void AgKur()
        {
            int N = n * n;
            ag = new Mesh { name = "Ortu" }; ag.MarkDynamic();
            kose = new Vector3[N * 2];
            var uv = new Vector2[N * 2];
            for (int i = 0; i < N; i++) { uv[i] = uv[i + N] = new Vector2(i % n / (float)(n - 1), i / n / (float)(n - 1)); }
            var t1 = new List<int>(); var t2 = new List<int>();
            for (int y = 0; y < n - 1; y++)
                for (int x = 0; x < n - 1; x++)
                {
                    int i = y * n + x; var t = ((x / 2) + (y / 2)) % 2 == 0 ? t1 : t2; // 2×2 hücrelik kareler
                    t.AddRange(new[] { i, i + n, i + 1, i + 1, i + n, i + n + 1 });           // üst yüz
                    t.AddRange(new[] { N + i, N + i + 1, N + i + n, N + i + 1, N + i + n + 1, N + i + n }); // alt yüz
                }
            ag.vertices = kose; ag.uv = uv; ag.subMeshCount = 2; ag.SetTriangles(t1, 0); ag.SetTriangles(t2, 1);
            mf.sharedMesh = ag;
            var mr = GetComponent<MeshRenderer>();
            var ay = ArayuzAyarlari.Ornek;
            if (ay != null && ay.duzRenk != null)
            {
                m1 = new Material(ay.duzRenk); m2 = new Material(ay.duzRenk);
                m1.SetColor("_BaseColor", renk1); m2.SetColor("_BaseColor", renk2);
                mr.sharedMaterials = new[] { m1, m2 };
            }
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
        }

        void AgGuncelle()
        {
            int N = n * n;
            var ters = transform.worldToLocalMatrix;
            if (nor == null || nor.Length != N * 2) nor = new Vector3[N * 2];
            for (int i = 0; i < N; i++) { kose[i] = ters.MultiplyPoint3x4(p[i]); }
            // normaller: komşu farklarından (iki yüz: biri ters, alt yüz biraz içeride: z-çakışması olmasın)
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int i = y * n + x;
                    var dx = kose[y * n + Mathf.Min(x + 1, n - 1)] - kose[y * n + Mathf.Max(x - 1, 0)];
                    var dy = kose[Mathf.Min(y + 1, n - 1) * n + x] - kose[Mathf.Max(y - 1, 0) * n + x];
                    var nn = Vector3.Cross(dy, dx).normalized; if (nn.sqrMagnitude < 0.5f) nn = Vector3.up;
                    nor[i] = nn; nor[i + N] = -nn; kose[i + N] = kose[i] - nn * 0.002f;
                }
            ag.vertices = kose; ag.normals = nor; ag.RecalculateBounds();
        }

        void OrtuyorMu()
        {
            if (ortuldu || string.IsNullOrEmpty(hedef) || !(Bul(hedef) is Etkilesimli h)) return;
            var hb = new Bounds(h.transform.position, Vector3.zero); bool var_ = false;
            foreach (var r in h.GetComponentsInChildren<Renderer>()) { if (!var_) { hb = r.bounds; var_ = true; } else hb.Encapsulate(r.bounds); }
            if (!var_) return;
            // sepetin üst yüzünde beş nokta: her birinin üstünde (yakınında, daha yüksekte) örtü parçacığı varsa örtülü
            Vector3[] nok = { hb.center, hb.center + new Vector3(hb.extents.x * 0.7f, 0, 0), hb.center - new Vector3(hb.extents.x * 0.7f, 0, 0), hb.center + new Vector3(0, 0, hb.extents.z * 0.7f), hb.center - new Vector3(0, 0, hb.extents.z * 0.7f) };
            float ara = boy / (n - 1) * 1.1f; int ortulu = 0;
            foreach (var k in nok)
            {
                foreach (var q in p)
                {
                    var d = q - k; d.y = 0f;
                    if (d.sqrMagnitude <= ara * ara && q.y >= hb.max.y - 0.06f && q.y <= hb.max.y + 0.08f) { ortulu++; break; } // havada değil, üstüne inmiş
                }
            }
            if (ortulu >= 4)
            {
                ortuldu = true;
                Ses.Cal3B(Ses.Tur.Birak, hb.center, 0.5f, 0.7f, 8f); // kumaşın tok, yumuşak oturuşu
                Titresim.Cal(Titresim.Tur.Orta, 0.6f);
                Olaylar.Yayinla(OlayTuru.Konuldu, kimlik, hedef);
            }
        }

        // ---- parmak ----
        public void Basla(Vector2 ekran)
        {
            if (kam == null) kam = Camera.main;
            // ekranda parmağa en yakın nokta tutulur
            float en = float.MaxValue; int sec = 0;
            for (int i = 0; i < n * n; i++)
            {
                var s = (Vector2)kam.WorldToScreenPoint(p[i]); float d = (s - ekran).sqrMagnitude;
                if (d < en) { en = d; sec = i; }
            }
            tutulan = sec; ortuldu = false; hal = Hal.Tutuluyor;
            System.Array.Copy(p, bas, n * n); gecisT = 0f;
            tut = p[sec]; tutHiz = Vector3.zero; salinim = salinimHiz = Vector3.zero;
            enUzak = 0f; for (int i = 0; i < n * n; i++) enUzak = Mathf.Max(enUzak, (duz[i] - duz[sec]).magnitude);
            if (kam != null) aci = kam.transform.eulerAngles.y; // kıvrımlar ekrana göre dizilsin
            HedefHesapla(ekran);
            Ses.Cal3B(Ses.Tur.Sur, p[sec], 0.45f, 1.3f, 6f);
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            Olaylar.Yayinla(OlayTuru.Alindi, kimlik, null);
        }

        public void Surukle(Vector2 ekran) { if (tutulan >= 0) HedefHesapla(ekran); }

        public void Birak(Vector2 ekran)
        {
            if (tutulan < 0) return;
            // bırakılan yer: parmağın altı; hedefe yakınsa hedefin tam üstü (mıknatıs: dokunmatikte nişan kolay)
            var merkez = new Vector3(tut.x, tut.y, tut.z);
            if (!string.IsNullOrEmpty(hedef) && Bul(hedef) is Etkilesimli h)
            {
                var hp = h.transform.position; var fark = hp - merkez; fark.y = 0f;
                if (fark.magnitude < miknatis) { merkez.x = hp.x; merkez.z = hp.z; }
            }
            if (kam != null) aci = kam.transform.eulerAngles.y;
            System.Array.Copy(p, bas, n * n);
            Ser(merkez, aci, hedefP);
            // gecikme: merkezden uzaklıkla (ortası önce iner)
            float enR = boy * 0.7072f;
            for (int i = 0; i < n * n; i++) inisGec[i] = duz[i].magnitude / enR * Gecikme;
            tutulan = -1; hal = Hal.Iniyor; inisT = 0f; inisSesi = false;
            Ses.Cal3B(Ses.Tur.Sur, merkez, 0.35f, 1.1f, 6f);
        }

        // ---- koddan sürme (çocuk çeker, 2026-12-16) ----
        /// Dünya noktasına en yakın kumaş noktasından tutar; sonra Cek/takip ile taşınır.
        public void KoddanTut(Vector3 dunya)
        {
            Hazirla();
            float en = float.MaxValue; int sec = 0;
            for (int i = 0; i < n * n; i++) { float d = (p[i] - dunya).sqrMagnitude; if (d < en) { en = d; sec = i; } }
            tutulan = sec; ortuldu = false; hal = Hal.Tutuluyor;
            System.Array.Copy(p, bas, n * n); gecisT = 0f;
            tut = p[sec]; tutHiz = Vector3.zero; salinim = salinimHiz = Vector3.zero; tutHedef = tut;
            enUzak = 0f; for (int i = 0; i < n * n; i++) enUzak = Mathf.Max(enUzak, (duz[i] - duz[sec]).magnitude);
            if (kam == null) kam = Camera.main;
            if (kam != null) aci = kam.transform.eulerAngles.y;
        }

        /// Tutulan noktanın gideceği yer (dünya).
        public void Cek(Vector3 hedefNokta) { takip = null; tutHedef = hedefNokta; }

        /// Bırakır: kumaş verilen yere toplu (katlı oranla) iner.
        public void KoddanBirak(Vector3 merkez, float toplu = 0.55f)
        {
            if (tutulan < 0) return;
            takip = null;
            System.Array.Copy(p, bas, n * n);
            Ser(merkez, aci, hedefP, toplu);
            float enR = boy * 0.7072f;
            for (int i = 0; i < n * n; i++) inisGec[i] = duz[i].magnitude / enR * Gecikme;
            tutulan = -1; hal = Hal.Iniyor; inisT = 0f; inisSesi = false;
        }

        /// Gerileme testi (SeviyeTest): örtüyü tutup hedefin tam üstüne bırakır.
        public void TestCoz()
        {
            if (kam == null) kam = Camera.main;
            if (kam == null || string.IsNullOrEmpty(hedef) || !(Bul(hedef) is Etkilesimli h)) return;
            Basla(kam.WorldToScreenPoint(transform.position));
            tut = h.transform.position + Vector3.up * kaldirma;
            Birak(kam.WorldToScreenPoint(h.transform.position));
        }

        void HedefHesapla(Vector2 ekran)
        {
            // parmağın altındaki yüzey noktasının dikey üstü: bırakınca tam gösterilen yere iner
            var isn = kam.ScreenPointToRay(ekran);
            if (Physics.Raycast(isn, out var h, 30f, ~0, QueryTriggerInteraction.Ignore))
            {
                tutHedef = h.point + Vector3.up * kaldirma;
                tutHedef.y = Mathf.Max(tutHedef.y, enAzTasima);
                return;
            }
            tutHedef = isn.origin + isn.direction * 3f;
        }

        protected override void OnDisable()
        {
            base.OnDisable(); vurguTw.Stop();
            if (hal == Hal.Iniyor && hedefP != null) System.Array.Copy(hedefP, p, n * n); // inerken kapanırsa: serilmiş hâliyle kalır
            if (hal != Hal.Duruyor) { tutulan = -1; hal = Hal.Duruyor; if (kose != null) { AgGuncelle(); TutamakGuncelle(); } }
        }

        void OnDestroy()
        {
            // kendi ürettiklerimiz: sızıntı olmasın
            if (ag != null) Destroy(ag);
            if (m1 != null) Destroy(m1);
            if (m2 != null) Destroy(m2);
        }
    }
}
