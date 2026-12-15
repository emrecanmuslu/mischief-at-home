using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kumaş örtü (Seviye 3, 2026-12-15, kullanıcı: "örtü gerçek fiziğe yakın olmalı, tahta gibi olmamalı"). Kendi verlet kumaşımız:
    /// N×N parçacık, yapısal + kesme + bükülme kısıtları, çevredeki çarpıştırıcılara (masa, sepet, sandalye, zemin) değer, üstlerine dökülür.
    /// Parmakla tutulan noktadan (en yakın parçacık) kalkar, sarkar, sallanır; bırakınca düşüp üstüne serilir.
    /// Performans: yalnız tutulurken ve oturana dek hesaplanır; durulunca uyur (Update hiçbir şey yapmaz), ağ güncellenmez.
    /// Örtü durulunca "hedef"in (sepet) üstünü kapatıyorsa bir kez "Konuldu ortu → hedef" yayınlanır.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class Ortu : Etkilesimli, ISuruklenir
    {
        [Tooltip("Kenar uzunluğu (m) ve kenar başına parçacık")] public float boy = 0.58f; public int n = 13;
        [Tooltip("Örttüğü sayılan nesnenin kimliği")] public string hedef = "sepet";
        public Color renk1 = new(0.86f, 0.36f, 0.32f), renk2 = new(0.98f, 0.95f, 0.88f);
        [Tooltip("Başta serildiği yer (dünya); örtü bunun üstünden bırakılıp oturtulur")] public Vector3 baslangicYeri;
        [Tooltip("Tutulan nokta yüzeyin bu kadar üstünde taşınır (m)")] public float kaldirma = 0.32f;
        [Tooltip("Taşırken tutulan noktanın en düşük yüksekliği (m): masa tablası + sarkma payı")] public float enAzTasima = 1.15f;

        const float Yercekimi = -9.81f, Sonum = 0.985f, Yaricap = 0.014f, Adim = 1f / 90f;
        const int Yineleme = 7;

        Vector3[] p, o; // konum, önceki konum (dünya)
        int[] ka, kb; float[] kl; int kSay;
        Mesh ag; Vector3[] kose; MeshFilter mf; BoxCollider tutamak;
        static readonly Collider[] tampon = new Collider[24]; Vector3[] bas;
        float birikim, sakinSure, serbestSure, carpanYenile, yayma, yaymaAci; Vector3 yaymaMerkez; bool uyuyor = true, ortuldu; int tutulan = -1; Vector3 tutHedef;
        Camera kam; Material m1, m2; PrimeTween.Tween vurguTw;

        /// İpucu parlaması: örtünün renkleri açılıp kapanır (dönüşüm ölçeklenmez: kumaş dünya konumunda hesaplanır).
        public override void Vurgu(bool acik)
        {
            vurguTw.Stop(); VurguRenk(0f);
            if (acik && m1 != null) vurguTw = PrimeTween.Tween.Custom(this, 0f, 1f, 0.55f, (t, v) => t.VurguRenk(v), PrimeTween.Ease.InOutSine, -1, PrimeTween.CycleMode.Yoyo);
        }

        void VurguRenk(float v)
        {
            if (m1 == null) return;
            m1.SetColor("_BaseColor", Color.Lerp(renk1, Color.white, v * 0.35f));
            m2.SetColor("_BaseColor", Color.Lerp(renk2, new Color(1f, 0.93f, 0.6f), v * 0.5f));
        }

        public bool Suruklenebilir => isActiveAndEnabled;

        void Start()
        {
            kam = Camera.main;
            mf = GetComponent<MeshFilter>();
            tutamak = GetComponent<BoxCollider>(); if (tutamak == null) tutamak = gameObject.AddComponent<BoxCollider>();
            tutamak.isTrigger = true;
            Kur();
            // başta: yerinin biraz üstünden bırakılır, görünmeden oturtulur (sandalyeye dökülür)
            Uyan();
            for (int i = 0; i < 260 && !uyuyor; i++) Adimla(Adim, true);
            AgGuncelle(); Uyut();
        }

        void Kur()
        {
            int N = n * n; p = new Vector3[N]; o = new Vector3[N];
            float a = boy / (n - 1);
            var bas = baslangicYeri == Vector3.zero ? transform.position : baslangicYeri;
            // altındaki yüzeyin (oturak) 3 cm üstünden başlar: yüksekten düşüp kaymasın
            if (Physics.Raycast(bas + Vector3.up * 0.6f, Vector3.down, out var alt, 2f, ~0, QueryTriggerInteraction.Ignore)) bas.y = alt.point.y + 0.03f;
            var don = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var q = bas + don * new Vector3((x - (n - 1) * 0.5f) * a, 0f, (y - (n - 1) * 0.5f) * a);
                    // hafif dalga: düz tahta gibi inmesin
                    q.y += Mathf.Sin(x * 0.9f) * 0.01f + Mathf.Cos(y * 1.3f) * 0.008f;
                    p[y * n + x] = o[y * n + x] = q;
                }
            var la = new List<int>(); var lb = new List<int>(); var ll = new List<float>();
            void K(int i, int j, float sert) { la.Add(i); lb.Add(j); ll.Add((p[i] - p[j]).magnitude * sert); }
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    int i = y * n + x;
                    if (x + 1 < n) K(i, i + 1, 1f);
                    if (y + 1 < n) K(i, i + n, 1f);
                    if (x + 1 < n && y + 1 < n) { K(i, i + n + 1, 1f); K(i + 1, i + n, 1f); }
                    if (x + 2 < n) K(i, i + 2, 1f); // bükülme (yumuşak: yalnız uzamayı sınırlar, aşağıda)
                    if (y + 2 < n) K(i, i + 2 * n, 1f);
                }
            ka = la.ToArray(); kb = lb.ToArray(); kl = ll.ToArray(); kSay = ka.Length;
            AgKur();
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
            var nor = new Vector3[N * 2];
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

        // ---- benzetim ----
        void Update()
        {
            if (uyuyor) return;
            birikim += Mathf.Min(Time.deltaTime, 0.05f);
            int s = 0;
            while (birikim >= Adim && s < 4) { Adimla(Adim, false); birikim -= Adim; s++; }
            AgGuncelle();
            if (uyuyor) Uyut();
        }

        void Adimla(float dt, bool hazirlik)
        {
            carpanYenile -= dt;
            if (carpanYenile <= 0f) { CarpanTopla(); carpanYenile = 0.25f; if (tutulan < 0 && yayma <= 0f && !hazirlik) OrtuyorMu(); } // düşerken de: durulmayı beklemeden
            int N = n * n; float g = Yercekimi * dt * dt; float enHiz = 0f;
            if (bas == null || bas.Length != N) bas = new Vector3[N];
            System.Array.Copy(p, bas, N);
            for (int i = 0; i < N; i++)
            {
                var v = (p[i] - o[i]) * Sonum; o[i] = p[i];
                p[i] += v; p[i].y += g;
                enHiz = Mathf.Max(enHiz, v.sqrMagnitude);
            }
            if (tutulan >= 0) { p[tutulan] = Vector3.MoveTowards(p[tutulan], Vector3.Lerp(p[tutulan], tutHedef, 0.35f), 3f * dt); } // en çok 3 m/sn: kumaş arkasından gelsin
            else if (yayma > 0f)
            {
                // silkeleyip serme: bırakılan yerin üstünde düz örtü biçimine doğru çekilir (konum itişi Verlet'te hıza döner: dışa açılır)
                yayma -= dt; float a = boy / (n - 1);
                var don = Quaternion.Euler(0f, yaymaAci, 0f);
                for (int y = 0; y < n; y++)
                    for (int x = 0; x < n; x++)
                    {
                        int i = y * n + x;
                        var hedefP = yaymaMerkez + don * new Vector3((x - (n - 1) * 0.5f) * a, 0f, (y - (n - 1) * 0.5f) * a);
                        p[i] += (hedefP - p[i]) * 0.14f;
                    }
            }
            for (int it = 0; it < Yineleme; it++)
            {
                for (int c = 0; c < kSay; c++)
                {
                    int i = ka[c], j = kb[c];
                    var d = p[j] - p[i]; float m = d.magnitude; if (m < 1e-6f) continue;
                    bool bukulme = (j - i == 2 || j - i == 2 * n);
                    if (bukulme && m < kl[c]) continue; // bükülme kısıtı yalnız gerilir: kumaş kolayca kıvrılır, sert durmaz
                    float f = (m - kl[c]) / m * 0.5f * (bukulme ? 0.3f : 1f);
                    var k = d * f;
                    bool ti = i == tutulan, tj = j == tutulan;
                    if (ti && tj) continue;
                    if (ti) p[j] -= k * 2f; else if (tj) p[i] += k * 2f; else { p[i] += k; p[j] -= k; }
                }
                if (it == Yineleme / 2 || it == Yineleme - 1) Carp(bas); // çarpışma adımda iki kez (ışın: pahalı)
            }
            if (tutulan < 0 && yayma <= 0f)
            {
                // en hızlı parçacık ~0,2 m/sn altı (yer çekimi her adımda ~0,11 m/sn katar, yüzey sıfırlar: eşik bunun üstünde olmalı)
                sakinSure = enHiz < (0.2f * dt) * (0.2f * dt) ? sakinSure + dt : 0f;
                serbestSure += dt;
                if (serbestSure > 6f) uyuyor = true; // üst sınır: titreşimde sonsuz hesap olmasın
                if (sakinSure > (hazirlik ? 0.25f : 0.6f)) uyuyor = true;
            }
        }

        void CarpanTopla()
        {
            izinli.Clear();
            var b = new Bounds(p[0], Vector3.zero); foreach (var q in p) b.Encapsulate(q);
            b.Expand(0.8f); // her yöne 0,4 m (Expand toplam boyuta ekler)
            int c = Physics.OverlapBoxNonAlloc(b.center, b.extents, tampon, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < c; i++)
            {
                var k = tampon[i];
                if (k.attachedRigidbody != null && !k.attachedRigidbody.isKinematic) continue; // oyuncak/eşya: örtü onları itmez
                if (k.GetComponentInParent<Cocuk>() != null) continue;
                izinli.Add(k);
            }
        }

        static readonly RaycastHit[] isinTampon = new RaycastHit[8];
        readonly HashSet<Collider> izinli = new();

        /// Çarpışma (2026-12-15): her parçacık önceki konumundan yeni konumuna ışın atar; bir yüzeyi geçtiyse yüzeyin üstüne konur.
        /// İnce oturak/masa tablası (içbükey ağlar dahil) kaçmaz. Yüzeyde: normal yönündeki hız silinir, kayma sürtünmeyle yavaşlar.
        void Carp(Vector3[] onceki)
        {
            int N = n * n;
            for (int i = 0; i < N; i++)
            {
                if (i == tutulan) continue;
                var a = onceki[i]; var q = p[i];
                var d = q - a; float m = d.magnitude;
                if (m > 1e-6f)
                {
                    var yon = d / m;
                    int c = Physics.RaycastNonAlloc(a - yon * Yaricap, yon, isinTampon, m + Yaricap * 2f, ~0, QueryTriggerInteraction.Ignore);
                    float en = float.MaxValue; int sec = -1;
                    // uzaklık 0: içeriden başlayan ışın (nokta geçersiz), atlanır
                    for (int h = 0; h < c; h++) if (isinTampon[h].distance > 0f && izinli.Contains(isinTampon[h].collider) && isinTampon[h].distance < en) { en = isinTampon[h].distance; sec = h; }
                    if (sec >= 0)
                    {
                        var hit = isinTampon[sec];
                        q = hit.point + hit.normal * Yaricap;
                        var v = q - o[i]; var vn = hit.normal * Vector3.Dot(v, hit.normal);
                        // normal hız yok; yanal hız: yavaşsa durgun sürtünme (tamamen durur: kumaş yüzeyde sürünüp kenardan akmaz), hızlıysa beşte bire
                        var vt = v - vn;
                        o[i] = vt.sqrMagnitude < 0.006f * 0.006f ? q : q - vt * 0.2f;
                    }
                }
                // dışbükey bir çarpıştırıcının içine girmişse (sepet kutusu): üstüne çıkar
                foreach (var k in izinli)
                {
                    if (k is MeshCollider mc && !mc.convex) continue;
                    var kb = k.bounds; if (!kb.Contains(q)) continue;
                    if ((k.ClosestPoint(q) - q).sqrMagnitude > 1e-8f) continue;
                    q.y = kb.max.y + Yaricap; o[i] = q;
                }
                if (q.y < Yaricap) { q.y = Yaricap; var vz = q - o[i]; o[i] = q - new Vector3(vz.x * 0.45f, 0f, vz.z * 0.45f); }
                p[i] = q;
            }
        }

        void Uyan() { uyuyor = false; sakinSure = 0f; serbestSure = 0f; birikim = 0f; carpanYenile = 0f; }

        void Uyut()
        {
            uyuyor = true;
            // tutma kutusu: örtünün kapladığı alan (yerel), en az 4 cm kalın
            var b = new Bounds(kose[0], Vector3.zero); for (int i = 0; i < n * n; i++) b.Encapsulate(kose[i]);
            tutamak.center = b.center; tutamak.size = Vector3.Max(b.size, new Vector3(0.04f, 0.04f, 0.04f));
            OrtuyorMu();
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
            var isin = kam.ScreenPointToRay(ekran);
            // ekranda parmağa en yakın parçacık tutulur
            float en = float.MaxValue; int sec = 0;
            for (int i = 0; i < n * n; i++)
            {
                var s = (Vector2)kam.WorldToScreenPoint(p[i]); float d = (s - ekran).sqrMagnitude;
                if (d < en) { en = d; sec = i; }
            }
            tutulan = sec; ortuldu = false;
            HedefHesapla(ekran);
            Uyan();
            Ses.Cal3B(Ses.Tur.Sur, p[sec], 0.45f, 1.3f, 6f);
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            Olaylar.Yayinla(OlayTuru.Alindi, kimlik, null);
        }

        public void Surukle(Vector2 ekran) { if (tutulan >= 0) HedefHesapla(ekran); }

        public void Birak(Vector2 ekran)
        {
            if (tutulan < 0) return;
            // bırakınca silkelenip açılır, düz inerek altındakini örter
            yaymaMerkez = p[tutulan]; yayma = 0.3f;
            yaymaAci = Camera.main != null ? Camera.main.transform.eulerAngles.y : 0f;
            tutulan = -1; sakinSure = 0f; serbestSure = 0f;
            Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.35f, 1.1f, 6f);
        }

        void HedefHesapla(Vector2 ekran)
        {
            // parmağın altındaki yüzey noktasının dikey üstü: bırakınca tam gösterilen yere iner
            var isin = kam.ScreenPointToRay(ekran);
            if (Physics.Raycast(isin, out var h, 30f, ~0, QueryTriggerInteraction.Ignore))
            {
                tutHedef = h.point + Vector3.up * kaldirma;
                tutHedef.y = Mathf.Max(tutHedef.y, enAzTasima); // sarkan kumaş masa kenarına takılıp altına çekilmesin
                return;
            }
            tutHedef = isin.origin + isin.direction * 3f;
        }

        protected override void OnDisable() { base.OnDisable(); tutulan = -1; vurguTw.Stop(); }

        void OnDestroy()
        {
            // kendi ürettiklerimiz: sızıntı olmasın
            if (ag != null) Destroy(ag);
            if (m1 != null) Destroy(m1);
            if (m2 != null) Destroy(m2);
        }
    }
}
