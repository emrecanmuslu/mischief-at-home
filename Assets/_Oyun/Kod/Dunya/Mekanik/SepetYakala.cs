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
    public class SepetYakala : Etkilesimli, IGirisYakalayici, ITestCozum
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
        [Tooltip("Sepetin gezebildiği ve oyuncakların indiği alan (dünya x ve z)")]
        public Vector2 xAraligi = new(-1.2f, 0.4f), zAraligi = new(0.35f, 1.25f);
        [Tooltip("Sepet modeli (yakalayınca esner)")] public Transform model;

        /// Test (oto oynatma): sepet havadaki ilk eşyanın iniş yerine kendiliğinden gider.
        [System.NonSerialized] public bool otoTest;
        Rigidbody govde; Vector3 hedef;
        int tutulan; bool basladi, bitti, zamanlandi, elde; float sonUzaklik = -9f;
        readonly Queue<SurukleEsya> sira = new();
        readonly List<SurukleEsya> ucan = new(), icerde = new();
        readonly Dictionary<SurukleEsya, float> icSure = new(), yerSure = new();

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
                inis = new Vector3(Random.Range(xAraligi.x, xAraligi.y), 0f, Random.Range(zAraligi.x, zAraligi.y));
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
            if ((p - hedef).sqrMagnitude > 1e-6f) govde.MovePosition(Vector3.MoveTowards(p, hedef, sepetHizi * dt));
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
                // sepetin içinde, ağız hizasının epey altında 0,2 sn kaldıysa tutuldu (sepet taşınırken de sayılır)
                var yl = transform.InverseTransformPoint(e.transform.position);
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
                hedef = new Vector3(Mathf.Clamp(L.x, xAraligi.x, xAraligi.y), transform.position.y, Mathf.Clamp(L.z, zAraligi.x, zAraligi.y));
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
            var rb = e.Govde; rb.useGravity = true; rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None;
            e.transform.SetParent(transform, true);
            foreach (var c in e.GetComponentsInChildren<Collider>()) if (!c.isTrigger) c.enabled = false; // yeni düşen ona çarpıp geri sekmesin
            var l = e.transform.localPosition; var yatay = Vector2.ClampMagnitude(new Vector2(l.x, l.z), agizYaricap * 0.55f);
            Tween.LocalPosition(e.transform, new Vector3(yatay.x, Mathf.Clamp(l.y, 0.03f, 0.05f) + (tutulan - 1) * 0.04f, yatay.y), 0.18f, Ease.OutQuad);
            var m = model != null ? model : transform;
            Tween.StopAll(m); m.localScale = Vector3.one;
            Tween.PunchScale(m, new Vector3(0.12f, -0.1f, 0.12f), 0.35f, 6);
            Ses.Cal3B(Ses.Tur.Yildiz, transform.position, 0.7f, 1f + tutulan * 0.08f);
            Titresim.Cal(Titresim.Tur.Orta);
            Parcacik.Sac(transform.position + Vector3.up * 0.4f, new Color(1f, 0.86f, 0.45f), 6, 0.4f);
            if (tutulan >= atilacaklar.Length) { bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "hepsiTutuldu"); }
        }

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
            hedef = new Vector3(Mathf.Clamp(n.x, xAraligi.x, xAraligi.y), transform.position.y, Mathf.Clamp(n.z, zAraligi.x, zAraligi.y));
        }
        public void Birak(Vector2 ekran) { }
    }
}
