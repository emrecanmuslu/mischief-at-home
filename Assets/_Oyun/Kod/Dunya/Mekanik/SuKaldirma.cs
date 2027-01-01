using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Su kaldırma kuvveti (Dünya 3, M3-1, 2026-12-19): kova/lavabo/boru dibinde elin yetişmediği eşya. Önce tıpa giderin yuvasına
    /// takılır, sonra su açılır (musluk "acik" ya da hortum olayı) → su yüzeyi 1,6 sn'de yükselir, dipteki eşya salınarak yüzeye çıkar,
    /// kilidi açılır: "yuzdu". Tıpasız su açılırsa giderden fokurdar, baloncuk çıkar: "bosAkar". Update yok.
    /// </summary>
    public class SuKaldirma : Etkilesimli, ITestCozum, IBaslangicDurumu
    {
        public string tipaKimlik = "tipa", tipaYuva = "gider", suTetikEsya = "musluk", suTetikYer = "acik";
        [Tooltip("Dipteki eşya (başta kilitli)")] public string yuzenEsya = "anahtar";
        [Tooltip("Yarı saydam su yüzeyi (yerel y altY → ustY)")] public Transform suYuzeyi;
        public float altY = 0.05f, ustY = 0.42f;
        [Tooltip("Yüzen eşya yüzeye varınca kabın dışına (önüne) fırlar (dar boru)")] public bool firlat;
        bool tipali, doldu, suAcik;
        /// Tıpa giderde ve kova henüz dolmadı (T2 seviye penceresi bunu sorar: tıpasız su doğrudan gidere akar).
        public bool SeviyeAcilir => tipali && !doldu;

        /// T2 seviye penceresi taştı (2026-12-28): kovanın kenarından su taşar (sıçrama, şapırtı), "taşti" yayınlanır; kova dolmaz,
        /// oyuncu musluğu yeniden açıp dener.
        public void Tasti()
        {
            var p = transform.position + Vector3.up * (ustY + 0.05f);
            for (int i = 0; i < 8; i++) Tween.Delay(this, i * 0.06f, k => Parcacik.Ucur(p + Random.insideUnitSphere * 0.12f, p + Random.insideUnitSphere * 0.3f + Vector3.down * 0.4f, new Color(0.62f, 0.84f, 0.98f, 0.9f), 0.035f, 0.5f));
            Ses.Cal3B(Ses.Tur.SuSicrama, p, 0.8f, 1f, 10f);
            Titresim.Cal(Titresim.Tur.Orta);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "tasti");
        }

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Dinle; }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= Dinle; }

        void Start()
        {
            if (suYuzeyi != null && !doldu) { var p = suYuzeyi.localPosition; p.y = altY; suYuzeyi.localPosition = p; }
            if (!doldu && Bul(yuzenEsya) is SurukleEsya s) s.kilitli = true;
            // hortumla dolan kap (2027-01-01, S89 bulgusu): su yayı kabın ağzına iner, hortum tutuldukça su yükselir
            if (TryGetComponent(out akis))
            {
                akis.merkezYerel = new Vector3(0f, ustY + 0.06f, 0f);
                akis.Ilerledi += HortumIlerledi;
            }
            YanGiderKur();
            if (akis != null) YuvarlakSu();
        }

        /// Dar boru yuvarlak: kutu biçimli su yüzeyi gizlenir, yerine borunun iç çapında yassı silindir (aynı malzeme) konur.
        void YuvarlakSu()
        {
            if (suYuzeyi == null || kapYaricap <= 0f || !suYuzeyi.TryGetComponent<Renderer>(out var kr)) return;
            var s = GameObject.CreatePrimitive(PrimitiveType.Cylinder); s.name = "SuYuvarlak";
            Destroy(s.GetComponent<Collider>());
            s.transform.SetParent(suYuzeyi, false);
            var ls = suYuzeyi.lossyScale; float cap = kapYaricap * 1.55f;
            s.transform.localScale = new Vector3(cap / Mathf.Max(0.001f, ls.x), 0.012f / Mathf.Max(0.001f, ls.y), cap / Mathf.Max(0.001f, ls.z));
            var mr = s.GetComponent<MeshRenderer>(); mr.sharedMaterial = kr.sharedMaterial; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            kr.enabled = false;
            suYuvarlak = s; s.SetActive(false); // boru aşağıda daralır: su dipteyken disk duvardan taşmasın, yükselince görünür
            SuGorunur(); // bölüm devamında (dolu=1) su zaten üstte
        }
        GameObject suYuvarlak;

        void SuGorunur() { if (suYuvarlak != null && suYuzeyi != null) suYuvarlak.SetActive(suYuzeyi.localPosition.y > altY + (ustY - altY) * 0.45f); }

        // ---------------- hortum (AkisHedefi) ----------------
        AkisHedefi akis; float sonSizinti;

        void HortumIlerledi(float oran)
        {
            if (doldu) return;
            if (tipali) { if (suYuzeyi != null) { var p = suYuzeyi.localPosition; p.y = Mathf.Max(p.y, Mathf.Lerp(altY, ustY, oran * 0.85f)); suYuzeyi.localPosition = p; SuGorunur(); } return; }
            // tıpasız: su giderden dışarı sızar (oyuncu deliği görsün)
            if (Time.time - sonSizinti < 0.12f) return;
            sonSizinti = Time.time;
            var (a, disa) = GiderAgzi();
            Parcacik.Ucur(a, a + disa * 0.3f + Vector3.down * a.y, new Color(0.62f, 0.84f, 0.98f, 0.9f), 0.03f, 0.35f);
        }

        // ---------------- yan gider (dar boru): tıpa yana yatıp deliğe girer ----------------
        Yuva gider; bool yanGider; Vector3 giderYerel, tipaOlcek; float kapYaricap, kapUst;

        void YanGiderKur()
        {
            foreach (var y in GetComponentsInChildren<Yuva>(true)) if (y.kimlik == tipaYuva || y.name == "Gider") { gider = y; break; }
            var model = transform.Find("Model"); if (gider == null || model == null) return;
            var b = new Bounds(transform.position, Vector3.zero); bool bulundu = false;
            foreach (var r in model.GetComponentsInChildren<Renderer>()) { if (!bulundu) { b = r.bounds; bulundu = true; } else b.Encapsulate(r.bounds); }
            if (!bulundu) return;
            kapYaricap = Mathf.Min(b.extents.x, b.extents.z); kapUst = b.max.y;
            var o = gider.transform.position - transform.position; o.y = 0f;
            if (o.magnitude < kapYaricap * 0.8f) return; // gider kabın içinde (kova, lavabo): tıpa düz oturur
            yanGider = true;
            var disa = o.normalized;
            // delik: kabın dış yüzünde, yerden tıpa sığacak yükseklikte; koyu bir ağız görünür
            var agiz = transform.position + disa * kapYaricap + Vector3.up * 0.075f;
            giderYerel = transform.InverseTransformPoint(agiz);
            var d = GameObject.CreatePrimitive(PrimitiveType.Cylinder); d.name = "GiderAgzi";
            Destroy(d.GetComponent<Collider>());
            d.transform.SetParent(transform, true);
            d.transform.SetPositionAndRotation(agiz + disa * 0.002f, Quaternion.FromToRotation(Vector3.up, disa));
            d.transform.localScale = new Vector3(0.05f, 0.004f, 0.05f);
            var mr = d.GetComponent<MeshRenderer>(); var kaynak = model.GetComponentInChildren<Renderer>();
            if (kaynak != null) { mr.sharedMaterial = kaynak.sharedMaterial; var mpb = new MaterialPropertyBlock(); mpb.SetColor("_BaseColor", new Color(0.12f, 0.08f, 0.06f)); mr.SetPropertyBlock(mpb); }
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        (Vector3 agiz, Vector3 disa) GiderAgzi()
        {
            if (yanGider) { var a = transform.TransformPoint(giderYerel); var o = a - transform.position; o.y = 0f; return (a, o.normalized); }
            var p = transform.position + Vector3.up * (altY + 0.04f);
            return (p, Vector3.up);
        }

        /// Tıpa yan gidere takıldı: küçülür, ucu deliğe bakacak biçimde yatar ve ağza itilir.
        void TipayiOturt()
        {
            if (!yanGider || !(Bul(tipaKimlik) is SurukleEsya e)) return;
            Tween.Delay(this, 0.25f, k =>
            {
                if (!k.tipali || e == null) return;
                var t = e.transform;
                e.Vurgu(false); e.OturmaDurdur(); // ipucu parlaması ve yuvaya oturma esnemesi boyutu eskiye yazmasın; tıpa delikte sabit
                if (k.tipaOlcek == Vector3.zero) k.tipaOlcek = t.localScale;
                var b = new Bounds(t.position, Vector3.zero); bool bulundu = false;
                foreach (var r in e.GetComponentsInChildren<Renderer>()) { if (!bulundu) { b = r.bounds; bulundu = true; } else b.Encapsulate(r.bounds); }
                float genis = bulundu ? Mathf.Max(b.size.x, b.size.z) : 0.14f, boy = bulundu ? b.size.y : 0.06f;
                float s = Mathf.Min(1f, 0.05f / Mathf.Max(0.01f, genis));
                var (a, disa) = k.GiderAgzi();
                var rot = Quaternion.FromToRotation(Vector3.up, disa);
                var hedef = a + disa * (boy * s * 0.12f);
                Tween.Scale(t, k.tipaOlcek * s, 0.25f, Ease.OutQuad).OnComplete(e, x => x.OlcekYenile()); // vurgu/esneme yeni boyuttan
                Tween.Rotation(t, rot, 0.25f, Ease.OutQuad);
                Tween.Position(t, hedef + disa * 0.05f, 0.18f, Ease.OutQuad).OnComplete(t, x => Tween.Position(x, hedef, 0.12f, Ease.InQuad));
                Tween.Delay(k, 0.32f, () => { Ses.Cal3B(Ses.Tur.Tik, a, 0.9f, 0.8f, 8f); Titresim.Cal(Titresim.Tur.Hafif); });
            });
        }

        void Dinle(Olay o)
        {
            if (doldu) return;
            if (o.tur == OlayTuru.Konuldu && o.esya == tipaKimlik && o.yer == tipaYuva)
            {
                tipali = true;
                TipayiOturt();
                // musluk tıpasız açılıp açık kaldıysa (2026-12-31, S81 test: "vana zaten açık, bölüm devam etmiyor"): tıpa takılınca kova dolar;
                // seviye penceresine bağlı musluk ise geri kapanır, oyuncu pencereyle yeniden açar
                if (suAcik)
                {
                    if (Bul(suTetikEsya) is DokunEsya d && d.Seviyeli) { suAcik = false; Tween.Delay(this, 0.4f, k => d.Kapat()); }
                    else Tween.Delay(this, 0.3f, k => { if (!k.doldu) k.Doldur(false); });
                }
                return;
            }
            if (o.tur == OlayTuru.Dokunuldu && o.esya == suTetikEsya && o.yer == "kapali") { suAcik = false; return; }
            if (o.tur == OlayTuru.Alindi && o.esya == tipaKimlik)
            {
                tipali = false;
                if (yanGider && tipaOlcek != Vector3.zero && Bul(tipaKimlik) is SurukleEsya e) { e.transform.localScale = tipaOlcek; e.OlcekYenile(); }
                return;
            }
            bool su = (o.tur == OlayTuru.Dokunuldu && o.esya == suTetikEsya && o.yer == suTetikYer)
                   || (o.tur == OlayTuru.Dokunuldu && o.esya == kimlik && o.yer == "su"); // hortum (AkisHedefi)
            if (!su) return;
            if (o.esya == suTetikEsya) suAcik = true;
            if (tipali) Doldur(false); else BosAkar();
        }

        /// Suyun aktığı ağız: kabın kendi musluğu (küvet) ya da su açan eşyanın "MuslukAgzi" (duvar musluğu).
        Transform Agiz()
        {
            var a = transform.Find("MuslukAgzi");
            if (a == null && Bul(suTetikEsya) is Etkilesimli m) a = m.transform.Find("MuslukAgzi");
            return a;
        }

        /// Ağızdan su yüzeyine düşen damla sırası (adet x 0,11 sn).
        void Akit(int adet)
        {
            var agiz = Agiz();
            if (agiz == null) return;
            for (int i = 0; i < adet; i++)
                Tween.Delay(this, i * 0.11f, k => { if (agiz == null) return; var a = agiz.position; var h = new Vector3(a.x, k.transform.position.y + (k.suYuzeyi != null ? k.suYuzeyi.localPosition.y : k.altY), a.z - 0.03f);
                    Parcacik.Ucur(a, h, new Color(0.62f, 0.82f, 0.98f, 0.9f), 0.03f, 0.25f); });
        }

        void BosAkar()
        {
            Akit(10);
            var (p, disa) = GiderAgzi();
            if (yanGider) for (int i = 0; i < 10; i++) Tween.Delay(this, i * 0.08f, k => Parcacik.Ucur(p, p + disa * 0.35f + Vector3.down * p.y, new Color(0.62f, 0.84f, 0.98f, 0.9f), 0.035f, 0.35f));
            else for (int i = 0; i < 6; i++) Tween.Delay(this, i * 0.12f, k => Parcacik.Ucur(p + Random.insideUnitSphere * 0.05f, p + Vector3.up * 0.25f, new Color(0.80f, 0.92f, 1f, 0.8f), 0.03f, 0.5f));
            // hortum hedefi yeniden açılır (2027-01-01, S89: tıpasız tutulunca hedef "bitti" kalıyor, tıpa takılınca boru bir daha dolmuyordu)
            if (akis != null) Tween.Delay(this, 0.8f, k => { if (!k.doldu && k.akis != null) { k.akis.bitti = false; k.akis.birikim = 0f; } });
            Ses.Cal3B(Ses.Tur.Sur, p, 0.7f, 0.55f, 10f);
            Titresim.Cal(Titresim.Tur.Hafif, 0.5f);
            Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "bosAkar");
        }

        void Doldur(bool hemen)
        {
            doldu = true;
            var esya = Bul(yuzenEsya) as SurukleEsya;
            if (hemen)
            {
                if (suYuzeyi != null) { var p = suYuzeyi.localPosition; p.y = ustY; suYuzeyi.localPosition = p; SuGorunur(); }
                if (esya != null) esya.kilitli = false;
                return;
            }
            if (suYuzeyi != null) Tween.LocalPositionY(suYuzeyi, ustY, akis != null ? 0.6f : 1.6f, Ease.InOutSine).OnUpdate(this, (k, _) => k.SuGorunur()); // hortumda su zaten yükseldi
            // musluk ağzı varsa (küvet bataryası 2026-12-28, duvar musluğu 2026-12-31): su ağızdan yüzeye damla damla akar (1,6 sn)
            Akit(14);
            Dunya23Ses.Cal3B("su_dolum", Ses.Tur.Sur, transform.position, 0.8f, 1f, 10f);
            if (esya != null)
            {
                var t = esya.transform;
                float yuzey = suYuzeyi != null ? suYuzeyi.parent.TransformPoint(new Vector3(0, ustY, 0)).y : transform.position.y + ustY;
                var hedef = new Vector3(t.position.x, yuzey + 0.02f, t.position.z);
                Tween.Delay(this, 0.5f, k =>
                {
                    // suyla birlikte salınarak yükselir
                    Sequence.Create()
                        .Chain(Tween.Position(t, hedef, 1.1f, Ease.OutSine))
                        .Group(Tween.Rotation(t, t.rotation * Quaternion.Euler(0, 40f, 8f), 1.1f, Ease.InOutSine))
                        .ChainCallback(() =>
                        {
                            Dunya23Ses.Cal3B("su_yuzdu", Ses.Tur.Tepki, hedef, 0.9f, 1f, 12f);
                            Titresim.Cal(Titresim.Tur.Orta);
                            Parcacik.Sac(hedef, new Color(0.62f, 0.84f, 0.98f), 8, 0.5f);
                            if (k.firlat)
                            {
                                // borunun çarpışma kutusuna takılmasın (yıldız tepede kalıyordu): önce ağzın üstüne çıkar, sonra kameraya doğru
                                if (k.kapUst > 0f && esya.Govde != null) { var u = esya.transform.position; u.y = Mathf.Max(u.y, k.kapUst + 0.08f); esya.Govde.position = u; esya.transform.position = u; }
                                esya.Hopla(k.FirlamaYeri());
                            }
                            else esya.Havada(hedef + Vector3.up * 0.08f, 0.3f);
                            Olaylar.Yayinla(OlayTuru.Dokunuldu, k.kimlik, "yuzdu");
                        });
                });
            }
            else Tween.Delay(this, 1.6f, k => Olaylar.Yayinla(OlayTuru.Dokunuldu, k.kimlik, "yuzdu"));
        }

        /// Yüzen eşyanın fırladığı yer (2027-01-01, S89: borunun önü çite bakıyordu, yıldız çite çarpıp havada kalıyordu): kameraya doğru
        /// 0,6 m, yerde.
        Vector3 FirlamaYeri()
        {
            var yon = Camera.main != null ? Camera.main.transform.position - transform.position : -transform.forward;
            yon.y = 0f; yon = yon.sqrMagnitude > 0.001f ? yon.normalized : transform.forward;
            var p = transform.position + yon * 0.6f; p.y = 0f;
            return p;
        }

        /// Yerleşim durumu: "yuzen=yildiz" (dipteki eşya), "tipa=…", "musluk=…" (su açan eşya), "dolu=1" (bölüm devamı) su dolu, eşya alınabilir başlar.
        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum)) return;
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("yuzen", out var y)) yuzenEsya = y;
            if (d.TryGetValue("tipa", out var t)) tipaKimlik = t;
            if (d.TryGetValue("musluk", out var m)) suTetikEsya = m;
            if (durum.Contains("dolu=1") || durum.Contains("yuzdu")) Doldur(true);
        }

        public void TestCoz() { tipali = true; Doldur(false); }
    }
}
