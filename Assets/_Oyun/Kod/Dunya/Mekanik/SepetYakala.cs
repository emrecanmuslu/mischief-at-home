using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sepetle havada yakalama (Altın Bonus Seviye 12; 2026-12-15 kullanıcı kararıyla gerçek fiziğe geçti). Çocuk yatağın üstünde
    /// durur; sıradaki oyuncağı eline alıp yatağın yanındaki boş alana fırlatır: tavana değmeyen yay, ağır çekim düşüş, her seferinde
    /// farklı uzaklık (iniş yeri sepetten de uzakta). Oyuncu ekranın her yerinde parmağıyla hasır sepeti zeminde sürükler (kinematik gövde parmağı izler, yerdeki alana
    /// sınırlı). Oyuncak sepete düşüp ağzın altında kalınca tutulmuş sayılır ve sepete oturur (sepetle taşınır). Yere düşen kırılgan eşya
    /// kırılır ("Dokunuldu esya dustu" → kaza), kırılmayanı çocuk yeniden alıp atar. Hepsi sepette: "Dokunuldu kimlik hepsiTutuldu".
    /// FixedUpdate yalnız bölüm oynarken iş yapar (sepet + havadaki birkaç eşya).
    /// </summary>
    public class SepetYakala : Etkilesimli, IGirisYakalayici, ITestCozum, IBaslangicDurumu
    {
        public string[] atilacaklar;
        public float aralik = 2.4f, baslamaGecikme = 2.2f, sepetHizi = 5f;
        [Tooltip("Uçuşta yer çekimi (m/sn²): ağır çekim düşüş (2026-12-15 kullanıcı: eşyalar ağır çekimde düşsün)")]
        public float agirCekim = 3.2f;
        [Tooltip("Atışın tepe yüksekliği aralığı (m): tavana (2,8 m) değmez")]
        public Vector2 tepeAraligi = new(1.65f, 2.05f);
        [Tooltip("İnişin çocuğa yatay uzaklığı (m): yatağın dibine değil; her atış öncekinden en az 0,3 m farklı")]
        public Vector2 uzaklikAraligi = new(0.95f, 2.0f);
        [Tooltip("Sepet ağzının iç yarıçapı ve yüksekliği (m): içerde sayılma sınırı")]
        public float agizYaricap = 0.25f, agizYukseklik = 0.3f;
        [Tooltip("Sepetin gezebildiği ve oyuncakların indiği dış dikdörtgen (dünya x ve z). Bunun içinde yalnız kameranın gördüğü ve " +
            "mobilyasız (sepet sığan) yerler kullanılır (2026-12-15 kullanıcı: halı değil, görünen yerin tamamı)")]
        public Vector2 xAraligi = new(-1.2f, 0.4f), zAraligi = new(0.35f, 1.25f);
        [Tooltip("Sepetin dış yarıçapı (m): mobilyaya girmesin")] public float disYaricap = 0.38f;
        [Tooltip("Sepet modeli (yakalayınca esner)")] public Transform model;

        /// Yerleşim durumu (Dünya 2 bonus, 2026-12-19): "atilacaklar=plak,kure,kupa;x=-1.2,0.4;z=0.35,1.25;tepe=1.65,2.05".
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("atilacaklar", out var v)) atilacaklar = DurumMetni.Liste(v);
            Vector2 Ikili(string s, Vector2 vs) { var p = DurumMetni.Liste(s); return p.Length == 2 ? new Vector2(DurumMetni.Sayi(p[0]), DurumMetni.Sayi(p[1])) : vs; }
            if (d.TryGetValue("x", out v)) xAraligi = Ikili(v, xAraligi);
            if (d.TryGetValue("z", out v)) zAraligi = Ikili(v, zAraligi);
            if (d.TryGetValue("tepe", out v)) tepeAraligi = Ikili(v, tepeAraligi);
            if (d.TryGetValue("uzaklik", out v)) uzaklikAraligi = Ikili(v, uzaklikAraligi);
        }

        /// Test (oto oynatma): sepet havadaki ilk eşyanın iniş yerine kendiliğinden gider.
        [System.NonSerialized] public bool otoTest;
        Rigidbody govde; Vector3 hedef;
        int tutulan; bool basladi, bitti, zamanlandi, elde; float sonUzaklik = -9f;
        readonly Queue<SurukleEsya> sira = new();
        readonly List<SurukleEsya> ucan = new(), icerde = new();
        readonly Dictionary<SurukleEsya, float> icSure = new(), yerSure = new();
        // kullanılabilir alan: 10 cm'lik ızgara (görünür + boş); iniş yerleri ve sepetin gezebildiği yerler
        const float Hucre = 0.1f;
        bool[,] izin; int ix, iz; readonly List<Vector3> serbest = new();
        Transform golge; Vector3 golgeOlcek;

        void Start()
        {
            govde = GetComponent<Rigidbody>();
            hedef = transform.position;
            Dokunma.Yakalayici = this;
            Tween.Delay(this, baslamaGecikme, s => s.Basla());
        }

        protected override void OnDisable() { base.OnDisable(); if (Dokunma.Yakalayici == (IGirisYakalayici)this) Dokunma.Yakalayici = null; }

        bool Oynuyor => BolumYoneticisi.Etkin == null || BolumYoneticisi.Etkin.Aktif;
        Cocuk Cocuk => BolumYoneticisi.Etkin != null ? BolumYoneticisi.Etkin.cocuk : null;

        void Basla()
        {
            if (basladi) return; basladi = true;
            AlanKur(); GolgeKur();
            foreach (var k in atilacaklar) if (Etkilesimli.Bul(k) is SurukleEsya e) { e.kilitli = true; sira.Enqueue(e); }
            Siradaki();
        }

        void Zamanla(float bekle = -1f) { if (zamanlandi) return; zamanlandi = true; Tween.Delay(this, bekle < 0f ? aralik : bekle, s => { s.zamanlandi = false; s.Siradaki(); }); }

        void Siradaki()
        {
            if (bitti || sira.Count == 0) return;
            if (!Oynuyor) { Zamanla(); return; } // mola: sonra yeniden dener
            // önceki oyuncak hâlâ havadaysa çocuk bekler (aynı anda iki oyuncak olmaz; sepet birini kovalarken öbürüne çarpmasın)
            if (elde || ucan.Count > 0) { Zamanla(0.5f); return; }
            var e = sira.Dequeue();
            if (e == null || e.kirikMi) { Zamanla(); return; }
            // iniş yeri: alanın içinde; çocuğa uzaklığı 0,95-2 m arası ve öncekinden en az 0,3 m farklı (hep aynı yere düşmesin);
            // sepetten en az 0,55 m uzakta (oyuncu sepeti taşısın)
            var s = transform.position; var cp = Cocuk != null ? Cocuk.transform.position : new Vector3(1f, 0f, 0.8f);
            Vector3 inis = s; int deneme = 0;
            while (deneme++ < 30)
            {
                inis = serbest.Count > 0 ? serbest[Random.Range(0, serbest.Count)] + new Vector3(Random.Range(-0.04f, 0.04f), 0f, Random.Range(-0.04f, 0.04f))
                    : new Vector3(Random.Range(xAraligi.x, xAraligi.y), 0f, Random.Range(zAraligi.x, zAraligi.y));
                float u = new Vector2(inis.x - cp.x, inis.z - cp.z).magnitude;
                if (u < uzaklikAraligi.x || u > uzaklikAraligi.y || Mathf.Abs(u - sonUzaklik) < 0.3f) continue;
                if (new Vector2(inis.x - s.x, inis.z - s.z).magnitude < 0.55f) continue;
                sonUzaklik = u; break;
            }
            var c = Cocuk; elde = true;
            var rb = e.Govde; rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None;
            icSure.Remove(e); yerSure.Remove(e);
            // önce çocuğun eline gelir (yataktaysa uzanıp alır, yerdeyse çocuk "gel" der gibi havada eline süzülür), sonra fırlatılır
            Vector3 el = c != null ? c.transform.position + Vector3.up * 0.95f : e.transform.position + Vector3.up * 0.5f;
            if (c != null) { var yon = inis - c.transform.position; yon.y = 0f; el += yon.normalized * 0.22f; c.BakDon(inis); c.Kikir(); }
            float gel = Mathf.Clamp(Vector3.Distance(e.transform.position, el) * 0.35f, 0.25f, 0.6f);
            Tween.Position(e.transform, el, gel, Ease.OutQuad).OnComplete(this, y => y.Firlat(e, inis));
            Zamanla();
        }

        void Firlat(SurukleEsya e, Vector3 inis)
        {
            elde = false;
            if (bitti || e == null || !Oynuyor) { if (e != null && !bitti) { sira.Enqueue(e); Zamanla(); } return; }
            var c = Cocuk; if (c != null) c.Zipla(0.2f);
            var rb = e.Govde;
            rb.isKinematic = false; rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            // balistik, ağır çekim yer çekimiyle: tepe yüksekliği seçilir (tavana değmez), iniş süresi ve yatay hız ondan çıkar
            rb.useGravity = false;
            var p0 = rb.position; float yl = agizYukseklik + 0.04f;
            float H = Mathf.Max(p0.y + 0.3f, Random.Range(tepeAraligi.x, tepeAraligi.y));
            float vy = Mathf.Sqrt(2f * agirCekim * (H - p0.y));
            float T = (vy + Mathf.Sqrt(vy * vy + 2f * agirCekim * (p0.y - yl))) / agirCekim;
            var yatay = new Vector3(inis.x - p0.x, 0f, inis.z - p0.z) / T;
            rb.linearVelocity = yatay + Vector3.up * vy;
            rb.angularVelocity = Random.insideUnitSphere * 5f;
            Ses.Cal3B(Ses.Tur.Firlat, p0, 0.9f);
            ucan.Add(e);
        }

        void FixedUpdate()
        {
            if (govde == null) return;
            float dt = Time.fixedDeltaTime;
            var p = govde.position;
            if ((p - hedef).sqrMagnitude > 1e-6f)
            {
                // mobilyaya girmez: adım izinsiz yere düşerse yalnız x ya da yalnız z boyunca kayar (yatağın kenarında sürtünür gibi)
                var yeni = Vector3.MoveTowards(p, hedef, sepetHizi * dt);
                if (!Izinli(yeni)) { var ax = new Vector3(yeni.x, p.y, p.z); var az = new Vector3(p.x, p.y, yeni.z); yeni = Izinli(ax) ? ax : Izinli(az) ? az : p; }
                if (yeni != p) govde.MovePosition(yeni);
            }
            GolgeGuncelle();
            if (bitti || ucan.Count == 0) return;
            if (otoTest) OtoHedef();

            for (int i = ucan.Count - 1; i >= 0; i--)
            {
                var e = ucan[i];
                if (e == null) { ucan.RemoveAt(i); continue; }
                // ağır çekim: sepet ağzının üstündeyken hafif yer çekimi; ağız hizasına inince gerçek yer çekimi (sepette/yerde doğal oturur)
                var erb = e.Govde;
                if (!erb.useGravity)
                {
                    if (erb.position.y > agizYukseklik + 0.02f) erb.AddForce(Vector3.down * agirCekim, ForceMode.Acceleration);
                    else erb.useGravity = true;
                }
                if (e.kirikMi) { Kaza(e); return; }
                Huni(erb);
                // ağızdan giriş (kullanıcı isteği 2026-12-15: sepete giren sekmemeli): aşağı inerken ağız hizasına gelen ve ağzın
                // (kenar dahil) üstünde olan eşya o anda yakalanır ve sepete oturtulur; kenara çarpıp dışarı sekme olmaz
                var yl = transform.InverseTransformPoint(e.transform.position);
                if (erb.linearVelocity.y < 0.2f && yl.y < agizYukseklik + 0.16f && yl.y > -0.05f && new Vector2(yl.x, yl.z).magnitude < agizYaricap + 0.07f)
                { ucan.RemoveAt(i); Tutuldu(e); if (bitti) return; continue; }
                bool ic = Icinde(e.transform.position) && yl.y < agizYukseklik * 0.75f;
                if (ic)
                {
                    icSure[e] = (icSure.TryGetValue(e, out var t) ? t : 0f) + dt;
                    if (icSure[e] > 0.2f) { ucan.RemoveAt(i); Tutuldu(e); if (bitti) return; }
                    continue;
                }
                icSure[e] = 0f;
                // sepet dışında durdu (yerde ya da yatağa geri sekip): düştü sayılır
                if (!ic && e.Govde.linearVelocity.magnitude < 0.4f && erb.useGravity)
                {
                    yerSure[e] = (yerSure.TryGetValue(e, out var y) ? y : 0f) + dt;
                    if (yerSure[e] > 0.3f) { ucan.RemoveAt(i); Dustu(e); if (bitti) return; }
                }
                else yerSure[e] = 0f;
            }
        }

        /// Yakalama yardımı (game feel): ağzın çevresine (kenar + 14 cm) inen eşya yatayda yumuşakça ortaya çekilir (kenara çarpıp
        /// dışarı sekmesin); ağzın altına girince hasır sesi yutar gibi sönümlenir (top sekip dışarı fırlamasın).
        void Huni(Rigidbody rb)
        {
            var l = transform.InverseTransformPoint(rb.position); float r = new Vector2(l.x, l.z).magnitude;
            if (l.y < -0.05f || l.y > agizYukseklik + 0.3f || r > agizYaricap + 0.14f) return;
            var v = rb.linearVelocity;
            if (v.y < 0.5f)
            {
                var ice = transform.position - rb.position; ice.y = 0f;
                var yatay = Vector3.Lerp(new Vector3(v.x, 0f, v.z), ice * 5f, 0.3f);
                v = new Vector3(yatay.x, v.y, yatay.z);
            }
            if (l.y < agizYukseklik && r < agizYaricap)
            {
                if (v.y > 0f) v.y *= 0.3f; // tabandan sekme yutulur
                v = new Vector3(v.x * 0.85f, v.y, v.z * 0.85f);
                rb.angularVelocity *= 0.85f;
            }
            rb.linearVelocity = v;
        }

        void OtoHedef()
        {
            foreach (var e in ucan)
            {
                var rb = e.Govde; var p = rb.position; var v = rb.linearVelocity; float yl = agizYukseklik + 0.04f;
                if (rb.useGravity || p.y < yl) continue;
                float t = (v.y + Mathf.Sqrt(v.y * v.y + 2f * agirCekim * (p.y - yl))) / agirCekim;
                var L = p + new Vector3(v.x, 0f, v.z) * t;
                hedef = EnYakinIzinli(L); hedef.y = transform.position.y;
                return;
            }
        }

        bool Icinde(Vector3 dunya)
        {
            var l = transform.InverseTransformPoint(dunya);
            return new Vector2(l.x, l.z).magnitude < agizYaricap && l.y > -0.05f && l.y < agizYukseklik + 0.03f;
        }

        void Tutuldu(SurukleEsya e)
        {
            icerde.Add(e); tutulan++;
            // sepete oturur ve sepetle taşınır (sepet hızla taşınırken duvara çarpıp fırlamasın): kinematik, sepetin çocuğu,
            // ağzın içinde kalacak yere yumuşakça kayar; üst üste gelenler biraz yükselir
            var rb = e.Govde; rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
            rb.useGravity = true; rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None;
            foreach (var c in e.GetComponentsInChildren<Collider>()) if (!c.isTrigger) c.enabled = false; // yeni düşen ona çarpıp geri sekmesin
            Yerlestir(e, tutulan - 1);
            var m = model != null ? model : transform;
            Tween.StopAll(m); m.localScale = Vector3.one;
            Tween.PunchScale(m, new Vector3(0.12f, -0.1f, 0.12f), 0.35f, 6);
            Ses.Cal3B(Ses.Tur.Yildiz, transform.position, 0.7f, 1f + tutulan * 0.08f);
            Titresim.Cal(Titresim.Tur.Orta);
            Parcacik.Sac(transform.position + Vector3.up * 0.4f, new Color(1f, 0.86f, 0.45f), 6, 0.4f);
            if (tutulan >= atilacaklar.Length) { bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "hepsiTutuldu"); }
        }

        // sepetteki tercih yönleri (eşitlikte): ilk dördü dört çeyreğe, beşincisi ortaya; istif: yerleşen eşyaların izdüşümü ve üst yüksekliği
        readonly List<(Vector2 merkez, float yari, float ust)> istif = new();
        float IcYaricap => agizYaricap * 0.84f; // sepetin tabana yakın iç yarıçapı (duvar kalınlığı ve daralma düşülmüş)
        static readonly Vector3[] Yuvalar = { new(-0.11f, 0f, -0.09f), new(0.11f, 0f, 0.09f), new(0.11f, 0f, -0.1f), new(-0.1f, 0f, 0.1f), new(0f, 1f, 0f) };

        /// Tutulan eşyayı dik (yalnız yönü korunur) ve tabanı sepetin tabanına oturacak biçimde yuvasına kaydırır; sepetle taşınır.
        void Yerlestir(SurukleEsya e, int sira)
        {
            var t = e.transform;
            var eskiDon = t.rotation; var dik = Quaternion.Euler(0f, t.eulerAngles.y, 0f);
            t.rotation = dik; // dik dururken tabanı ölçülür
            var b = new Bounds(t.position, Vector3.zero); bool ilk = true;
            foreach (var r in e.GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            float taban = t.position.y - b.min.y; // pivotun tabana uzaklığı
            var merkezKay = new Vector3(t.position.x - b.center.x, 0f, t.position.z - b.center.z);
            t.rotation = eskiDon;
            t.SetParent(transform, true);
            // yer seçimi: ortası ve çevresindeki noktalar arasından en alçak (altında en az eşya olan) yer; eşit olanlarda sıranın yuvası
            // önce gelir. Yan yana sığan eşyalar tabana dizilir; sığmayan, altına denk gelenin üstüne oturur (iç içe girmez, havada durmaz)
            float yari = Mathf.Max(b.extents.x, b.extents.z);
            float rMax = Mathf.Max(0f, IcYaricap - yari);
            var tercih = Yuvalar[Mathf.Clamp(sira, 0, Yuvalar.Length - 1)]; var tercihYon = new Vector2(tercih.x, tercih.z).normalized;
            // puan: öbür eşyalardan uzaklık (yan yana dizilsinler); eşitlikte sıranın yuvası
            Vector2 yon = Vector2.zero; float kat = 0f, enIyi = float.MaxValue;
            for (int a = -1; a < 24; a++)
            {
                Vector2 aday = a < 0 ? Vector2.zero
                    : new Vector2(Mathf.Cos(a * Mathf.PI / 6f), Mathf.Sin(a * Mathf.PI / 6f)) * (a < 12 ? rMax : rMax * 0.55f);
                float enYakin = 1f;
                foreach (var o in istif)
                {
                    float uz = (o.merkez - aday).magnitude - (o.yari + yari) * 0.75f; // < 0: izdüşümler çakışıyor
                    enYakin = Mathf.Min(enYakin, uz);
                }
                float pay = aday.sqrMagnitude > 1e-6f ? -Vector2.Dot(aday.normalized, tercihYon) * 0.01f : 0f;
                // kullanıcı kararı 2026-12-15: tabanda biraz iç içe geçme sorun değil; istif (havada duran kule) yok, hepsi tabana oturur
                float puan = -Mathf.Clamp(enYakin, -1f, 0.3f) + pay;
                if (puan < enIyi) { enIyi = puan; yon = aday; }
            }
            istif.Add((yon, yari, kat + b.size.y));
            var dunya = transform.TransformPoint(new Vector3(yon.x, 0f, yon.y)) + merkezKay;
            dunya.y = transform.position.y + 0.03f + taban + kat;
            var hedefYer = transform.InverseTransformPoint(dunya);
            var hedefDon = Quaternion.Inverse(transform.rotation) * dik;
            Tween.LocalPosition(t, hedefYer, 0.22f, Ease.OutQuad);
            Tween.LocalRotation(t, hedefDon, 0.22f, Ease.OutQuad);
        }

        // ---------------- alan ----------------
        /// Bir kez (bölüm başlarken): dış dikdörtgende 10 cm'lik hücreler; sepet oraya konunca hem kendisi hem üstündeki iniş yayı
        /// ekranda görünüyorsa (üstte gösterge, altta düğmeler payı) ve sepet mobilyaya değmiyorsa izinli.
        void AlanKur()
        {
            ix = Mathf.Max(1, Mathf.RoundToInt((xAraligi.y - xAraligi.x) / Hucre) + 1);
            iz = Mathf.Max(1, Mathf.RoundToInt((zAraligi.y - zAraligi.x) / Hucre) + 1);
            izin = new bool[ix, iz]; serbest.Clear();
            var kam = Camera.main; var tampon = new Collider[16];
            for (int a = 0; a < ix; a++)
                for (int b = 0; b < iz; b++)
                {
                    var q = new Vector3(xAraligi.x + a * Hucre, 0f, zAraligi.x + b * Hucre);
                    if (kam != null && !(Gorunur(kam, q) && Gorunur(kam, q + Vector3.up * 0.6f) && Gorunur(kam, q + kam.transform.right * disYaricap) && Gorunur(kam, q - kam.transform.right * disYaricap))) continue;
                    int c = Physics.OverlapBoxNonAlloc(q + Vector3.up * 0.3f, new Vector3(disYaricap, 0.2f, disYaricap), tampon, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore);
                    bool bos = true;
                    for (int i = 0; i < c && bos; i++)
                    {
                        var k = tampon[i];
                        if (k.transform.IsChildOf(transform)) continue;                                      // sepetin kendisi
                        if (k.attachedRigidbody != null && !k.attachedRigidbody.isKinematic) continue;       // oyuncak: oynar, engel değil
                        if (k.GetComponentInParent<Cocuk>() != null) continue;
                        bos = false;
                    }
                    if (!bos) continue;
                    izin[a, b] = true; serbest.Add(q);
                }
        }

        static bool Gorunur(Camera k, Vector3 d)
        {
            var v = k.WorldToViewportPoint(d);
            return v.z > 0f && v.x > 0.08f && v.x < 0.92f && v.y > 0.1f && v.y < 0.82f;
        }

        bool Izinli(Vector3 d)
        {
            if (izin == null || serbest.Count == 0) return true;
            int a = Mathf.RoundToInt((d.x - xAraligi.x) / Hucre), b = Mathf.RoundToInt((d.z - zAraligi.x) / Hucre);
            return a >= 0 && b >= 0 && a < ix && b < iz && izin[a, b];
        }

        Vector3 EnYakinIzinli(Vector3 d)
        {
            d = new Vector3(Mathf.Clamp(d.x, xAraligi.x, xAraligi.y), 0f, Mathf.Clamp(d.z, zAraligi.x, zAraligi.y));
            if (Izinli(d)) return d;
            float en = float.MaxValue; var sec = d;
            foreach (var q in serbest) { float u = (q.x - d.x) * (q.x - d.x) + (q.z - d.z) * (q.z - d.z); if (u < en) { en = u; sec = q; } }
            return sec;
        }

        // ---------------- iniş gölgesi ----------------
        /// Kılavuz (2026-12-15 kullanıcı): havadaki oyuncağın sepet ağzına ineceği yerde yumuşak gölge; oyuncak alçaldıkça büyür, koyulaşır gibi.
        void GolgeKur()
        {
            var ay = ArayuzAyarlari.Ornek; if (ay == null || ay.izMalzemesi == null || golge != null) return;
            var g = GameObject.CreatePrimitive(PrimitiveType.Quad); g.name = "SepetIniGolgesi";
            DestroyImmediate(g.GetComponent<Collider>());
            golge = g.transform; golge.SetParent(transform.parent, false); golge.rotation = Quaternion.Euler(90, 0, 0);
            var r = g.GetComponent<MeshRenderer>(); r.sharedMaterial = ay.izMalzemesi;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            g.SetActive(false);
        }

        void GolgeGuncelle()
        {
            if (golge == null) return;
            SurukleEsya e = null;
            if (!bitti) foreach (var u in ucan) if (u != null && !u.Govde.useGravity) { e = u; break; }
            if (e == null) { if (golge.gameObject.activeSelf) golge.gameObject.SetActive(false); return; }
            var rb = e.Govde; var p = rb.position; var v = rb.linearVelocity; float yl = agizYukseklik + 0.04f;
            float t = (v.y + Mathf.Sqrt(Mathf.Max(0f, v.y * v.y + 2f * agirCekim * (p.y - yl)))) / agirCekim;
            var L = p + new Vector3(v.x, 0f, v.z) * t;
            // yüzey: sepet oradaysa ağzın içi (tabanı), değilse zemin/halı
            float y = 0.012f;
            if (Physics.Raycast(new Vector3(L.x, 2f, L.z), Vector3.down, out var h, 2.5f, ~0, QueryTriggerInteraction.Ignore) && h.rigidbody != rb && h.point.y < 1f) y = h.point.y + 0.012f;
            if (!golge.gameObject.activeSelf)
            {
                var b = new Bounds(p, Vector3.zero); foreach (var rr in e.GetComponentsInChildren<Renderer>()) b.Encapsulate(rr.bounds);
                golgeOlcek = Vector3.one * Mathf.Clamp(Mathf.Max(b.size.x, b.size.z) * 1.8f, 0.26f, 0.48f);
                golge.gameObject.SetActive(true);
            }
            golge.position = new Vector3(L.x, y, L.z);
            float yakin = Mathf.Clamp01(1f - (p.y - yl) / 1.6f); // yükseklerde küçük, inerken tam boy
            golge.localScale = golgeOlcek * Mathf.Lerp(0.7f, 1f, yakin);
        }

        void OnDestroy() { Tween.StopAll(this); if (golge != null) Destroy(golge.gameObject); } // bekleyen gecikmeler sessizce düşer (ana menü odası kapanınca uyarı vermesin)

        void Dustu(SurukleEsya e)
        {
            e.Govde.useGravity = true;
            if (e.kirilgan && e.transform.position.y < 0.25f) { e.Kir(); Kaza(e); return; }
            // kırılmaz: yerde biraz kalır, çocuk yeniden alıp atar
            sira.Enqueue(e); Zamanla();
        }

        void Kaza(SurukleEsya e)
        {
            bitti = true;
            foreach (var u in ucan) if (u != null && u.Govde != null) u.Govde.useGravity = true;
            ucan.Clear();
            Olaylar.Yayinla(OlayTuru.Dokunuldu, e.kimlik, "dustu");
        }

        public void TestCoz() { if (bitti) return; bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "hepsiTutuldu"); }

        public bool Bas(Vector2 ekran) { if (!Oynuyor || bitti) return false; Surukle(ekran); return true; }
        public void Surukle(Vector2 ekran)
        {
            if (!Oynuyor || bitti || !Mekanik.Duzlem(ekran, 0.15f, out var n)) return;
            hedef = EnYakinIzinli(n); hedef.y = transform.position.y;
        }
        public void Birak(Vector2 ekran) { }
    }
}
