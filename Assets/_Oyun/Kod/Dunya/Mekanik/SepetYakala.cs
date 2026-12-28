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
    /// Balonlu atış (Seviye 50, 2026-12-27): "balonlu" listesindekiler S42 balonuna bağlı yükselip yana kayar; balona dokununca patlar,
    /// oyuncak hızla düşer. Patlatılmazsa tavana yapışır ya da kadrajdan çıkar: "Dokunuldu esya kacti" (oyuncak kayıp → kaza).
    /// Rüzgârlı atış (Seviye 90 rüzgâr remiksi, gece denetimi 2, 2026-12-28): "ruzgarli" listesindekiler atılmadan önce bahçe
    /// yanından bir esinti gelir — rüzgâr çanı çınlayıp sallanır, rüzgâr çizgileri ve yapraklar geçer, uğultu yükselir; oyuncak
    /// uçarken yana savrulur (iniş gölgesi de kayar). Oyuncu işareti görüp sepeti rüzgârın gittiği yana taşır.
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
        [Tooltip("Balona bağlı atılanlar (Seviye 50 balon remiksi, 2026-12-27): yavaşça yükselip yana kayar; balona dokununca patlar, " +
            "oyuncak hızla düşer. Patlatılmadan tavana ya da kadraj dışına kaçarsa \"Dokunuldu esya kacti\" (kaza)")]
        public string[] balonlu = new string[0];
        [Tooltip("Rüzgârlı atılanlar (Seviye 90 rüzgâr remiksi, 2026-12-28): atıştan önce esinti haber verir, uçarken yana savrulur")]
        public string[] ruzgarli = new string[0];
        [Tooltip("Esintiyi haber veren rüzgâr çanının kimliği (boş = çansız)")] public string ruzgarCani = "";
        [Tooltip("Savrulma (m): rüzgâr oyuncağı atıldığı yerden bu kadar yana iter")] public Vector2 savrulma = new(0.55f, 0.75f);
        // balonun yükselme ve yana kayma hızı (m/sn; üst arayüz bandına ~7 sn), patlayınca düşüşteki yer çekimi (m/sn²; ağır çekimden hızlı)
        const float BalonYukselme = 0.06f, BalonKayma = 0.1f, PatlakCekim = 6.5f;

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
            if (d.TryGetValue("balonlu", out v)) balonlu = DurumMetni.Liste(v);
            if (d.TryGetValue("ruzgarli", out v)) ruzgarli = DurumMetni.Liste(v);
            if (d.TryGetValue("can", out v)) ruzgarCani = v;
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
        // balonlu atış: havadaki balon (model oyuncağın tepesini izler), patlatılınca hızlı düşenler, henüz balonla atılmamışlar
        class Balon { public Transform model; public Vector3 kayma; public Color renk; public float ust, t, faz, tavan, bant; public bool kacti; }
        readonly Dictionary<SurukleEsya, Balon> balonlar = new();
        readonly HashSet<SurukleEsya> hizli = new();
        readonly HashSet<string> balonBekleyen = new();
        int balonSayisi;
        Vector3 modelOlcek; // sepet modelinin asıl ölçeği (esneme sonrası buna döner)
        bool patlatti; // bu dokunuş balon patlattı: parmak kalkana dek sepet sürüklenmez (kullanıcı testi 2026-12-28: sepet dokunulan yere kaçıyordu)
        const float IpBoyu = 0.16f; // S42 balonu: ip + düğüm + 20 x 24 cm balon (merkez ipin ucundan 12,5 cm yukarıda)
        static float BalonMerkez => IpBoyu + 0.125f;
        float G(SurukleEsya e) => hizli.Contains(e) ? PatlakCekim : agirCekim;
        // rüzgârlı atış: uçan oyuncağın yatay rüzgâr ivmesi; esinti görselleri (çizgi havuzu, uğultu) ilk esintide kurulur
        readonly Dictionary<SurukleEsya, Vector3> ruzgarIvme = new();
        RuzgarCizgileri ruzgarCizgi; DonguSesi ruzgarSes; float esintiBitis, cizgiSayac; Vector3 ruzgarYon; bool sesAcik;
        Vector3 Ruzgar(SurukleEsya e) => ruzgarIvme.TryGetValue(e, out var a) ? a : Vector3.zero;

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
            foreach (var b in balonlu) balonBekleyen.Add(b);
            if (ruzgarli.Length > 0)
            {
                // rüzgâr ekranın sağından (bahçe yanı) sola eser: yandan savrulma telefonda en iyi okunur
                var kam = Camera.main; ruzgarYon = kam != null ? -kam.transform.right : Vector3.left; ruzgarYon.y = 0f; ruzgarYon.Normalize();
            }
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
            bool rz = ruzgarYon != Vector3.zero && System.Array.IndexOf(ruzgarli, e.kimlik) >= 0; var kamR = Camera.main;
            while (deneme++ < 30)
            {
                inis = serbest.Count > 0 ? serbest[Random.Range(0, serbest.Count)] + new Vector3(Random.Range(-0.04f, 0.04f), 0f, Random.Range(-0.04f, 0.04f))
                    : new Vector3(Random.Range(xAraligi.x, xAraligi.y), 0f, Random.Range(zAraligi.x, zAraligi.y));
                float u = new Vector2(inis.x - cp.x, inis.z - cp.z).magnitude;
                if (u < uzaklikAraligi.x || u > uzaklikAraligi.y || Mathf.Abs(u - sonUzaklik) < 0.3f) continue;
                if (new Vector2(inis.x - s.x, inis.z - s.z).magnitude < 0.55f) continue;
                // rüzgârlı: atıldığı yer (rüzgârın gerisi) de ekranda kalsın, savrulma görülsün
                if (rz && kamR != null && deneme < 24 && !Gorunur(kamR, inis - ruzgarYon * savrulma.y + Vector3.up * 1.2f)) continue;
                sonUzaklik = u; break;
            }
            var c = Cocuk; elde = true;
            var rb = e.Govde; rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None;
            icSure.Remove(e); yerSure.Remove(e);
            // önce çocuğun eline gelir (yataktaysa uzanıp alır, yerdeyse çocuk "gel" der gibi havada eline süzülür), sonra fırlatılır
            Vector3 el = c != null ? c.transform.position + Vector3.up * 0.95f : e.transform.position + Vector3.up * 0.5f;
            if (c != null) { var yon = inis - c.transform.position; yon.y = 0f; el += yon.normalized * 0.22f; c.BakDon(inis); c.Kikir(); }
            float gel = Mathf.Clamp(Vector3.Distance(e.transform.position, el) * 0.35f, 0.25f, 0.6f);
            if (System.Array.IndexOf(ruzgarli, e.kimlik) >= 0)
            {
                // önce esinti haber verir (çan, çizgiler, uğultu), çocuk rüzgâra bakar; ~1 sn sonra oyuncağı alıp atar
                Esinti(2.6f);
                Tween.Delay(this, 0.9f, y => { if (y.bitti || e == null) { y.elde = false; return; } Tween.Position(e.transform, el, gel, Ease.OutQuad).OnComplete(y, z => z.Firlat(e, inis)); });
                Zamanla(aralik + 0.9f);
                return;
            }
            Tween.Position(e.transform, el, gel, Ease.OutQuad).OnComplete(this, y => y.Firlat(e, inis));
            Zamanla();
        }

        void Firlat(SurukleEsya e, Vector3 inis)
        {
            elde = false;
            if (bitti || e == null || !Oynuyor) { if (e != null && !bitti) { sira.Enqueue(e); Zamanla(); } return; }
            hizli.Remove(e);
            if (balonBekleyen.Remove(e.kimlik)) { BalonluFirlat(e, inis); return; }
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
            // rüzgârlı: oyuncak inişin rüzgâr gerisine atılır, rüzgâr onu inişe taşır (yer değiştirme ½·a·T²; iniş yeri görünür alanda)
            ruzgarIvme.Remove(e);
            if (System.Array.IndexOf(ruzgarli, e.kimlik) >= 0 && ruzgarYon != Vector3.zero)
            {
                float kay = Random.Range(savrulma.x, savrulma.y);
                var a = ruzgarYon * (2f * kay / (T * T));
                ruzgarIvme[e] = a; inis -= ruzgarYon * kay;
                if (esintiBitis < Time.time + T + 0.3f) Esinti(T + 0.4f);
            }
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
                if (balonlar.TryGetValue(e, out var bl)) { BalonUcur(e, bl, dt); if (bitti) return; continue; }
                // ağır çekim: sepet ağzının üstündeyken hafif yer çekimi; ağız hizasına inince gerçek yer çekimi (sepette/yerde doğal oturur)
                var erb = e.Govde;
                if (!erb.useGravity)
                {
                    if (erb.position.y > agizYukseklik + 0.02f) erb.AddForce(Vector3.down * G(e) + Ruzgar(e), ForceMode.Acceleration);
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
                if (balonlar.ContainsKey(e)) continue;
                var rb = e.Govde; var p = rb.position; var v = rb.linearVelocity; float yl = agizYukseklik + 0.04f, g = G(e);
                if (rb.useGravity || p.y < yl) continue;
                float t = (v.y + Mathf.Sqrt(v.y * v.y + 2f * g * (p.y - yl))) / g;
                var L = p + new Vector3(v.x, 0f, v.z) * t + Ruzgar(e) * (0.5f * t * t);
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
            // kullanıcı testi 2026-12-28: model ölçeği 1 değilse (S50 hasır sepet) ilk yakalamada 1'e inip ufalıyordu → asıl ölçek saklanır
            if (modelOlcek == Vector3.zero) modelOlcek = m.localScale;
            Tween.StopAll(m); m.localScale = modelOlcek;
            Tween.PunchScale(m, Vector3.Scale(new Vector3(0.12f, -0.1f, 0.12f), modelOlcek), 0.35f, 6);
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
            if (!bitti) foreach (var u in ucan) if (u != null && !u.Govde.useGravity && !balonlar.ContainsKey(u)) { e = u; break; }
            if (e == null) { if (golge.gameObject.activeSelf) golge.gameObject.SetActive(false); return; }
            var rb = e.Govde; var p = rb.position; var v = rb.linearVelocity; float yl = agizYukseklik + 0.04f, g = G(e);
            float t = (v.y + Mathf.Sqrt(Mathf.Max(0f, v.y * v.y + 2f * g * (p.y - yl)))) / g;
            var L = p + new Vector3(v.x, 0f, v.z) * t + Ruzgar(e) * (0.5f * t * t); // rüzgârlıda gölge de savrulmayla kayar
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

        void OnDestroy()
        {
            Tween.StopAll(this); if (golge != null) Destroy(golge.gameObject);
            if (ruzgarSes != null) ruzgarSes.Durdur();
            foreach (var b in balonlar.Values) if (b.model != null) Destroy(b.model.gameObject);
            balonlar.Clear();
        } // bekleyen gecikmeler sessizce düşer (ana menü odası kapanınca uyarı vermesin)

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

        // ---------------- rüzgârlı atış (Seviye 90 rüzgâr remiksi, 2026-12-28) ----------------
        /// Esinti: rüzgâr çanı çınlayıp sallanır, uğultu yükselir, rüzgâr çizgileri ve yapraklar sağdan sola geçer (süre sn).
        void Esinti(float sure)
        {
            bool yeni = esintiBitis < Time.time;
            esintiBitis = Mathf.Max(esintiBitis, Time.time + sure);
            if (ruzgarCizgi == null) ruzgarCizgi = new RuzgarCizgileri(transform.parent, 2.4f, 10, new Color(0.56f, 0.76f, 0.96f, 1f));
            if (ruzgarSes == null) ruzgarSes = new DonguSesi(transform, "Sesler/Fiskiye", 0.32f, 1.5f, 12f);
            if (!yeni) return;
            var c = Cocuk; if (c != null) c.BakDon(c.transform.position - ruzgarYon * 2f); // çocuk rüzgârın geldiği yana bakar
            var kaynak = transform.position - ruzgarYon * 1.6f + Vector3.up * 1.2f;
            ruzgarSes.Perde(0.5f); ruzgarSes.Ac(0.6f); ruzgarSes.Konum(kaynak); sesAcik = true; // fıskiye hışırtısı alçak perdede: kabaran esinti uğultusu
            Titresim.Cal(Titresim.Tur.Hafif);
            if (!string.IsNullOrEmpty(ruzgarCani) && Etkilesimli.Bul(ruzgarCani) is Etkilesimli can) CanSalla(can.transform);
        }

        void CanSalla(Transform can)
        {
            var m = can.childCount > 0 ? can.GetChild(0) : can;
            var eksen = Vector3.Cross(Vector3.up, ruzgarYon).normalized; // rüzgâr yönünde salınır
            var ilk = m.localRotation; var pos = can.position + Vector3.up * 0.35f;
            Tween.StopAll(m);
            Tween.Custom(m, 0f, 1f, 1.8f, (t, u) => t.localRotation = ilk * Quaternion.AngleAxis(Mathf.Sin(u * 18f) * 16f * (1f - u) + 6f * (1f - u), t.parent != null ? t.parent.InverseTransformDirection(eksen) : eksen))
                .OnComplete(m, t => t.localRotation = ilk);
            // çınlama: ışıltı sesi üç tını (tik tik tın), çanın kendi yerinden
            Ses.Cal3B(Ses.Tur.Isilti, pos, 0.45f, 1.35f, 10f);
            Tween.Delay(this, 0.22f, s => Ses.Cal3B(Ses.Tur.Isilti, pos, 0.35f, 1.6f, 10f));
            Tween.Delay(this, 0.5f, s => Ses.Cal3B(Ses.Tur.Isilti, pos, 0.3f, 1.2f, 10f));
        }

        /// Esinti görselleri: yalnız esinti sürerken ya da çizgi havadayken iş yapar (öbür zamanlar tek karşılaştırma).
        void Update()
        {
            if (ruzgarCizgi == null) return;
            float dt = Time.deltaTime;
            if (Time.time < esintiBitis && Oynuyor)
            {
                cizgiSayac -= dt;
                if (cizgiSayac <= 0f)
                {
                    cizgiSayac = 0.09f;
                    // çizgiler oyun alanının sağ kenarından doğar, sola uzanır (yükseklik 0,4-2 m)
                    var sag = -ruzgarYon; var ileri = Vector3.Cross(sag, Vector3.up);
                    var o = new Vector3((xAraligi.x + xAraligi.y) * 0.5f, 0f, (zAraligi.x + zAraligi.y) * 0.5f);
                    var bas = o + sag * 1.5f + ileri * Random.Range(-1.1f, 1.1f) + Vector3.up * Random.Range(0.4f, 2f);
                    ruzgarCizgi.Dogur(bas, ruzgarYon + Vector3.up * Random.Range(-0.05f, 0.05f));
                    if (Random.value < 0.18f) Parcacik.Sac(bas + ruzgarYon * 0.6f, new Color(0.45f, 0.62f, 0.30f), 3, 0.5f); // savrulan yaprak
                }
            }
            else if (sesAcik && Time.time >= esintiBitis) { sesAcik = false; ruzgarSes.Kapa(0.7f); }
            ruzgarCizgi.Oynat(dt);
        }

        // ---------------- balonlu atış (Seviye 50 balon remiksi, 2026-12-27) ----------------
        static readonly Color[] BalonRenkleri = { new(0.88f, 0.30f, 0.26f), new(0.40f, 0.62f, 0.88f), new(0.98f, 0.80f, 0.30f) };

        /// Çocuk oyuncağı balona bağlayıp önündeki boşluğa doğru hafifçe bırakır: balon şişerek belirir, oyuncak yavaşça yükselir ve
        /// ekranın geniş kalan yanına (biraz da izleyene doğru) kayar.
        void BalonluFirlat(SurukleEsya e, Vector3 inis)
        {
            var c = Cocuk; if (c != null) { c.Zipla(0.15f); c.Kikir(); }
            var rb = e.Govde;
            rb.isKinematic = false; rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            rb.useGravity = false;
            var p0 = rb.position;
            // önce önündeki boşluğa (kameraya doğru, alçalarak) bırakılır: ekranda aşağı iner, balon yukarıda arayüze girmeden yükselmeye başlar
            var kam = Camera.main;
            var sag = kam != null ? kam.transform.right : Vector3.right; sag.y = 0f; sag.Normalize();
            var ileri = kam != null ? kam.transform.forward : Vector3.forward; ileri.y = 0f; ileri.Normalize();
            // kullanıcı testi 2026-12-28: ayının balonu bırakıldığı an üst banda değip "kaçtı" sayılıyordu; oyuncak önce belirgin biçimde
            // öne ve aşağı süzülür (~0,7 m), balon ekranın ortasından yükselmeye başlar
            rb.linearVelocity = -ileri * 1.2f + Vector3.down * 0.7f;
            // iri oyuncak (ayı) elden bırakılırken çocuğun gövdesine gömülü başlar: çarpışma onu yerinde tutuyordu, balon hiç
            // inmeden üst banda değip "kaçtı" sayılıyordu (kullanıcı testi 2026-12-28) → balonlu oyuncak çocuğa çarpmaz
            if (c != null) foreach (var cc in c.GetComponentsInChildren<Collider>()) foreach (var ec in e.GetComponentsInChildren<Collider>()) Physics.IgnoreCollision(cc, ec, true);
            rb.angularVelocity = Vector3.zero;
            float yon = kam != null && kam.WorldToViewportPoint(p0).x > 0.5f ? -1f : 1f;
            var bl = new Balon { renk = BalonRenkleri[balonSayisi++ % BalonRenkleri.Length], faz = Random.value * 6f };
            bl.kayma = (sag * yon - ileri * 0.5f).normalized * BalonKayma; // yana ve biraz izleyene doğru
            var b = new Bounds(p0, Vector3.zero); bool ilk = true;
            foreach (var r in e.GetComponentsInChildren<Renderer>()) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            bl.ust = b.max.y - p0.y;
            // tavan: oyuncağın üstündeki ilk yüzey (çatı katında eğik çatı / kiriş); bulunmazsa 2,6 m
            bl.tavan = Physics.Raycast(p0 + Vector3.up * (bl.ust + 0.05f), Vector3.up, out var h, 3f, ~0, QueryTriggerInteraction.Ignore) ? h.point.y : 2.6f;
            bl.bant = UstBantAlti() - Screen.height * 0.01f; // balon üst arayüz bandına (duraklat, hız, görev yıldızı) hiç girmez
            bl.model = BalonModeli(bl.renk);
            bl.model.position = p0 + Vector3.up * bl.ust;
            bl.model.localScale = Vector3.one * 0.05f;
            Tween.Scale(bl.model, Vector3.one, 0.35f, Ease.OutBack);
            balonlar[e] = bl;
            Ses.Cal3B(Ses.Tur.Firlat, p0, 0.6f, 1.2f);
            ucan.Add(e);
        }

        /// S42 balonunun aynısı (YnSekerSepeti'ndeki balonlar: 20 x 24 cm yuvarlak plastik balon, beyaz ip, düğüm); çalışma anında kurulur
        /// (Kutu3B önbellekli mesh), başka varlık yüklemez. Kök: ipin alt ucu (oyuncağın tepesine bağlı).
        Transform BalonModeli(Color renk)
        {
            var kok = new GameObject("SepetBalonu"); kok.SetActive(false); // parçalar doğru ölçüyle kurulsun (Kutu3B açılışta bir kez kurar)
            var t = kok.transform; t.SetParent(transform.parent, false);
            void Parca(string ad, Vector3 boyut, Kutu3B.Malzeme m, Color r, Vector3 yer, bool golgeli)
            {
                var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
                g.transform.SetParent(t, false); g.transform.localPosition = yer;
                var k = g.AddComponent<Kutu3B>(); k.boyut = boyut; k.kose = 0.5f; k.malzeme = m; k.renk = r; k.golgeVer = golgeli;
            }
            Parca("Ip", new Vector3(0.004f, IpBoyu + 0.025f, 0.004f), Kutu3B.Malzeme.Duz, new Color(0.95f, 0.95f, 0.95f), Vector3.up * ((IpBoyu + 0.025f) * 0.5f), false);
            Parca("Balon", new Vector3(0.2f, 0.24f, 0.2f), Kutu3B.Malzeme.Plastik, renk, Vector3.up * BalonMerkez, true);
            Parca("Dugum", new Vector3(0.03f, 0.03f, 0.03f), Kutu3B.Malzeme.Plastik, renk * 0.85f, Vector3.up * IpBoyu, false);
            kok.SetActive(true);
            return t;
        }

        /// Balonlu oyuncağın uçuşu (FixedUpdate): hız yumuşakça "yüksel + yana kay"a döner, oyuncak dikleşir; balonun tepesi üst arayüz
        /// bandının alt kenarına ya da tavana değerse veya oyuncak yandan kadrajdan çıkarsa kaçmış sayılır (balon düğmelerin altına girmez,
        /// dokunuş hiçbir zaman düğmeye gitmez).
        void BalonUcur(SurukleEsya e, Balon bl, float dt)
        {
            var rb = e.Govde;
            if (!Oynuyor) { rb.linearVelocity = Vector3.zero; return; } // mola: balon havada durur
            bl.t += dt;
            var hedefV = bl.kayma + Vector3.up * BalonYukselme * (1f + 0.25f * Mathf.Sin(bl.t * 2.1f + bl.faz));
            rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, hedefV, 1.5f * dt);
            rb.angularVelocity *= 0.9f;
            rb.MoveRotation(Quaternion.Slerp(rb.rotation, Quaternion.Euler(0f, rb.rotation.eulerAngles.y, 0f), 3f * dt));
            if (otoTest && bl.t > 1.4f) { BalonPatlat(e); return; }
            var p = rb.position; var tepe = p + Vector3.up * (bl.ust + BalonMerkez + 0.12f);
            bool kacti = tepe.y >= bl.tavan;
            var kam = Camera.main;
            if (!kacti && kam != null)
            {
                var ts = kam.WorldToScreenPoint(tepe);
                var v = kam.WorldToViewportPoint(p);
                kacti = ts.z <= 0f || (bl.t > 1f && (ts.y >= bl.bant || v.x < 0.02f || v.x > 0.98f)); // üst banda değdi ya da yandan çıktı
            }
            if (kacti) Kacti(e, bl);
        }

        /// Balonun ekrandaki yerine (balonun görünen boyundan bir parça cömert) dokunulduysa en yakınını patlatır.
        bool BalonaDokun(Vector2 ekran)
        {
            if (balonlar.Count == 0) return false;
            var kam = Camera.main; if (kam == null) return false;
            SurukleEsya sec = null; float en = float.MaxValue;
            if (ekran.y >= UstBantAlti()) return false; // üst bant düğmelerindir
            foreach (var kv in balonlar)
            {
                var bl = kv.Value; if (bl.kacti || bl.model == null) continue;
                var m = bl.model.position + Vector3.up * BalonMerkez;
                var s = kam.WorldToScreenPoint(m); if (s.z <= 0f) continue;
                float r = Vector2.Distance(s, kam.WorldToScreenPoint(m + kam.transform.right * 0.12f));
                float d = Vector2.Distance(ekran, s);
                if (d < Mathf.Max(r * 1.5f, Screen.height * 0.035f) && d < en) { en = d; sec = kv.Key; }
            }
            if (sec == null) return false;
            BalonPatlat(sec);
            return true;
        }

        /// Patlama: lastik parçaları, patlama sesi, hafif titreşim; oyuncak hızla düşer (gölgesi çıkar, sepetle yakalanır).
        void BalonPatlat(SurukleEsya e)
        {
            if (!balonlar.TryGetValue(e, out var bl)) return;
            balonlar.Remove(e);
            var bp = bl.model.position + Vector3.up * BalonMerkez;
            Dunya23Ses.Cal3B("pompa_patla", Ses.Tur.Tepki, bp, 0.7f, 1.5f, 10f);
            Titresim.Cal(Titresim.Tur.Hafif);
            Parcacik.Sac(bp, bl.renk, 12, 0.6f);
            Parcacik.Tutam(bp, bl.renk * 0.9f, 6, 0.25f, 0.3f, 0.05f, 0.7f);
            Tween.StopAll(bl.model); Destroy(bl.model.gameObject);
            var rb = e.Govde; hizli.Add(e); rb.useGravity = false;
            var v = rb.linearVelocity; rb.linearVelocity = new Vector3(v.x * 0.3f, -0.8f, v.z * 0.3f);
            rb.angularVelocity = Random.insideUnitSphere * 3f;
            var c = Cocuk; if (c != null) c.BakDon(e.transform.position);
        }

        /// Patlatılmadan kaçtı: oyuncak balonla yukarıda asılı kalır (çocuk yetişemez) → "Dokunuldu esya kacti" (bölüm verisinde kaza).
        void Kacti(SurukleEsya e, Balon bl)
        {
            bitti = true; bl.kacti = true;
            ucan.Clear();
            var rb = e.Govde; rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None;
            // üst banda girmez: yükselmez, yalnız biraz daha yana süzülüp asılı kalır
            Tween.Position(e.transform, rb.position + bl.kayma * 1.2f, 1.6f, Ease.OutSine);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, e.kimlik, "kacti");
        }

        /// Üst arayüz bandının alt kenarı (ekran pikseli, alttan): görünümün üst kesimindeki etkin düğmelerin (duraklat, hız, görev
        /// yıldızı) en alt kenarı; bulunmazsa ekranın %82'si. Yalnız balon atılırken ve balona dokunulunca bakılır.
        static float UstBantAlti()
        {
            float alt = Screen.height; bool bulundu = false;
            var koseler = new Vector3[4];
            foreach (var d in FindObjectsByType<UnityEngine.UI.Selectable>(FindObjectsSortMode.None))
            {
                if (!d.isActiveAndEnabled || !(d.transform is RectTransform rt)) continue;
                var c = d.GetComponentInParent<Canvas>(); if (c == null || c.renderMode == RenderMode.WorldSpace) continue;
                var k = c.renderMode == RenderMode.ScreenSpaceOverlay ? null : c.worldCamera;
                rt.GetWorldCorners(koseler);
                float y0 = RectTransformUtility.WorldToScreenPoint(k, koseler[0]).y, y1 = RectTransformUtility.WorldToScreenPoint(k, koseler[1]).y;
                if ((y0 + y1) * 0.5f < Screen.height * 0.7f || y0 >= Screen.height) continue; // yalnız üst bant (ekran dışındakiler sayılmaz)
                alt = Mathf.Min(alt, y0); bulundu = true;
            }
            return bulundu ? alt : Screen.height * 0.82f;
        }

        /// Balonlar oyuncağın tepesini izler (yorumlanmış konum; titremesin), hafifçe sallanır ve gidişe ters yatar.
        void LateUpdate()
        {
            if (balonlar.Count == 0) return;
            float zaman = Time.time;
            foreach (var kv in balonlar)
            {
                var e = kv.Key; var bl = kv.Value; if (e == null || bl.model == null) continue;
                bl.model.position = e.transform.position + Vector3.up * bl.ust;
                var yat = bl.kacti ? Vector3.zero : -bl.kayma * 25f;
                bl.model.rotation = Quaternion.Euler(Mathf.Sin(zaman * 1.7f + bl.faz) * 6f + yat.z, 0f, Mathf.Sin(zaman * 1.3f + bl.faz) * 7f - yat.x);
            }
        }

        public void TestCoz() { if (bitti) return; bitti = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "hepsiTutuldu"); }

        public bool Bas(Vector2 ekran) { if (!Oynuyor || bitti) return false; patlatti = BalonaDokun(ekran); if (patlatti) return true; Surukle(ekran); return true; }
        public void Surukle(Vector2 ekran)
        {
            if (patlatti || !Oynuyor || bitti || !Mekanik.Duzlem(ekran, 0.15f, out var n)) return;
            hedef = EnYakinIzinli(n); hedef.y = transform.position.y;
        }
        public void Birak(Vector2 ekran) { patlatti = false; }
    }
}
