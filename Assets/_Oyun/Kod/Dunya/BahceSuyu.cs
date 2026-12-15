using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Bahçe suyu (Seviye 7, 2026-12-13): çocuk çamur birikintisinden çıkmış; bölüm başında ayaklarına ve dizlerine
    /// çamur topakları takılır. Musluk açılınca ("Dokunuldu musluk → acik") fıskiye döner ve su saçar; çocuk suyun içinde
    /// zıplayıp oynar, çamuru akar ve "Dokunuldu fiskiye → oynadi" yayınlanır (bölüm verisi bununla "ıslak" duruma geçer).
    /// Islakken çocuktan su damlar; paspasa basınca damlama biter. Kapı kapatılırsa çocuk yanına gelince kapıyı açar
    /// (kapı kolu tam boyunda). Update yok: seyrek döngüler (0,12–0,45 sn); bölüm kapanınca her şey temizlenir.
    /// </summary>
    public class BahceSuyu : MonoBehaviour, IBaslangicDurumu
    {
        [Header("Kimlikler")]
        public string musluk = "musluk";
        public string fiskiye = "fiskiye", kapi = "kapi", paspas = "paspas";
        [Header("Fıskiye")]
        [Tooltip("Dönen fıskiye başı (su yayları bunun altında)")]
        public Transform fiskiyeBasi;
        [Tooltip("Su yayları: musluk açılınca görünür")]
        public GameObject suGorunum;
        public Color suRengi = new(0.58f, 0.80f, 0.96f);
        public Color camurRengi = new(0.42f, 0.29f, 0.18f);
        [Tooltip("Çocuk suyun içinde bu kadar oynayınca çamuru akar (sn)")]
        public float oyunSuresi = 3.2f;

        Cocuk cocuk; BolumYoneticisi yonetici;
        readonly List<Transform> camurlar = new();
        Tween donme; Sequence damla, takip, kapiTakip, islakTw;
        bool acik, oynadi; float yakinSure, acikSure, kapiBaslangic;
        DonguSesi fiskiyeSesi;

        bool Oynaniyor => yonetici == null || yonetici.Oynaniyor;

        Vector3 FiskiyeYeri
        {
            get
            {
                if (fiskiyeBasi != null) return fiskiyeBasi.position;
                var f = Etkilesimli.Bul(fiskiye);
                return f != null ? f.transform.position : transform.position;
            }
        }

        void Start()
        {
            // seyrek: bölüm kurulunca bir kez
            cocuk = FindAnyObjectByType<Cocuk>();
            yonetici = FindAnyObjectByType<BolumYoneticisi>();
            if (suGorunum != null) suGorunum.SetActive(false);
            if (!temizBasla) Camurla();
        }

        /// Seviye 9 (yeniden tasarım 2026-12-14): oda durumu "temiz" → çocuk çamursuz başlar; çamura kazada zıplayınca bulanır.
        bool temizBasla;
        public void BaslangicDurumu(string d) { temizBasla = d == "temiz"; }

        /// Çocuk çamura zıpladı (CamurBirikintisi): ayakları çamurlanır.
        public void Bulan() { if (cocuk == null) cocuk = FindAnyObjectByType<Cocuk>(); Camurla(); }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;

        void OnDisable()
        {
            Olaylar.Oldu -= OlayGeldi;
            donme.Stop(); damla.Stop(); takip.Stop(); kapiTakip.Stop(); islakTw.Stop(); fiskiyeSesi?.Durdur();
            CamuruSil();
        }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu) return;
            if (o.esya == musluk && o.yer == "acik") SuyuAc();
            else if (o.esya == kapi && o.yer == "kapali") KapiyiBekle();
        }

        // ---------------- çamurlu ayaklar ----------------
        /// Çocuğun ayak bileklerine, ayak üstüne ve dizlerine çamur topakları (kemiğe bağlı: yürürken onunla gider).
        void Camurla()
        {
            CamuruSil();
            if (cocuk == null) return;
            var an = cocuk.animator;
            var ileri = cocuk.transform.forward;
            if (an != null && an.isHuman)
            {
                foreach (var (ayak, diz) in new[] { (HumanBodyBones.LeftFoot, HumanBodyBones.LeftLowerLeg), (HumanBodyBones.RightFoot, HumanBodyBones.RightLowerLeg) })
                {
                    var a = an.GetBoneTransform(ayak); var d = an.GetBoneTransform(diz);
                    if (a != null)
                    {
                        var p = a.position; p.y = Mathf.Max(0.03f, p.y * 0.5f);
                        Topak(a, p, new Vector3(0.075f, 0.04f, 0.065f));
                        Topak(a, p + ileri * 0.06f + Vector3.down * 0.01f, new Vector3(0.06f, 0.035f, 0.05f));
                        Topak(a, a.position + Vector3.up * 0.04f, new Vector3(0.055f, 0.05f, 0.045f));
                    }
                    if (d != null) Topak(d, d.position + ileri * 0.03f, new Vector3(0.06f, 0.05f, 0.035f));
                }
            }
            else
            {
                // yer tutucu beden: kökün dibine
                var t = cocuk.transform;
                foreach (float x in new[] { -0.09f, 0.09f }) Topak(t, t.position + t.right * x + Vector3.up * 0.04f, new Vector3(0.09f, 0.05f, 0.08f));
            }
        }

        void Topak(Transform kemik, Vector3 dunya, Vector3 boyut)
        {
            var g = new GameObject("Camur", typeof(MeshFilter), typeof(MeshRenderer));
            g.SetActive(false); g.layer = 2;
            var t = g.transform; t.SetParent(kemik, false);
            float s = Mathf.Max(0.0001f, kemik.lossyScale.x);
            t.localScale = Vector3.one / s; // kemik ölçeği (FBX cm) ne olursa olsun topak gerçek boyunda
            t.position = dunya;
            t.rotation = Quaternion.Euler(Random.Range(-20f, 20f), Random.Range(0f, 360f), Random.Range(-20f, 20f));
            var k = g.AddComponent<Kutu3B>();
            k.boyut = boyut; k.kose = 0.45f; k.malzeme = Kutu3B.Malzeme.Duz; k.golgeVer = false;
            k.renk = Color.Lerp(camurRengi, Color.black, Random.Range(0f, 0.15f));
            g.SetActive(true); // OnEnable kurar
            camurlar.Add(t);
        }

        void CamuruSil()
        {
            foreach (var c in camurlar) if (c != null) { Tween.StopAll(c); Destroy(c.gameObject); }
            camurlar.Clear();
        }

        // ---------------- fıskiye ----------------
        void SuyuAc()
        {
            if (acik) return;
            acik = true; acikSure = 0f; yakinSure = 0f;
            if (suGorunum != null)
            {
                suGorunum.SetActive(true);
                var s = suGorunum.transform.localScale; suGorunum.transform.localScale = Vector3.zero;
                Tween.Scale(suGorunum.transform, s, 0.5f, Ease.OutBack);
            }
            if (fiskiyeBasi != null)
                donme = Tween.Custom(this, 0f, 360f, 1.4f, (t, a) => t.fiskiyeBasi.localRotation = Quaternion.Euler(0f, a, 0f), Ease.Linear, -1);
            var p = FiskiyeYeri;
            Parcacik.Sac(p + Vector3.up * 0.2f, suRengi, 8, 0.7f);
            Ses.Cal3B(Ses.Tur.SuSicrama, p, 0.8f, 1f, 10f); // su fışkırması
            fiskiyeSesi ??= new DonguSesi(transform, "Sesler/Fiskiye", 0.45f, 1f, 11f); fiskiyeSesi.Ac(0.6f); fiskiyeSesi.Konum(p); // akan su, fıskiyeden 3B
            damla = Sequence.Create(-1).ChainDelay(0.3f).ChainCallback(this, t => t.Sac());
            takip = Sequence.Create(-1).ChainDelay(0.2f).ChainCallback(this, t => t.OyunIzle(0.2f));
        }

        /// Fıskiyenin çevresine su damlaları (havuzlu parçacık; süs, rastgele).
        void Sac()
        {
            var p = FiskiyeYeri; var r = Random.insideUnitCircle * 0.7f;
            Parcacik.Sac(new Vector3(p.x + r.x, p.y + 0.35f, p.z + r.y), suRengi, 3, 0.45f);
        }

        /// Çocuk suyun yanında durdukça oynar (zıplar, kıkırdar); süre dolunca çamuru akar, ıslak kalır.
        void OyunIzle(float dt)
        {
            if (oynadi || cocuk == null) return;
            acikSure += dt;
            if (!Oynaniyor) return;
            var f = cocuk.transform.position - FiskiyeYeri; f.y = 0f;
            if (f.magnitude < 0.95f && !cocuk.Yuruyor)
            {
                float once = yakinSure; yakinSure += dt;
                if (once < 0.6f && yakinSure >= 0.6f) { cocuk.Zipla(0.3f); Parcacik.Sac(cocuk.transform.position + Vector3.up * 0.05f, suRengi, 6, 0.45f); }
                if (once < 1.8f && yakinSure >= 1.8f) { cocuk.Kikir(); Parcacik.Sac(cocuk.transform.position + Vector3.up * 0.1f, suRengi, 6, 0.5f); }
            }
            // emniyet: çocuk bir yere takılıp suya varamazsa da bir süre sonra oyun biter
            if (yakinSure >= oyunSuresi || acikSure >= oyunSuresi + 6f) Yikandi();
        }

        void Yikandi()
        {
            oynadi = true; takip.Stop();
            foreach (var c in camurlar)
            {
                if (c == null) continue;
                Parcacik.Sac(c.position, camurRengi, 2, 0.3f);
                Tween.Scale(c, Vector3.zero, 0.5f, Ease.InBack).OnComplete(c, x => x.gameObject.SetActive(false));
            }
            if (cocuk != null)
            {
                Parcacik.Sac(cocuk.transform.position + Vector3.up * 0.3f, suRengi, 10, 0.7f);
                cocuk.Zipla(0.35f);
            }
            islakTw = Sequence.Create(-1).ChainDelay(0.45f).ChainCallback(this, t => t.Damlat());
            Tween.Delay(this, 0.7f, t => { if (t.Oynaniyor) Olaylar.Yayinla(OlayTuru.Dokunuldu, t.fiskiye, "oynadi"); });
        }

        /// Islak çocuktan su damlar; paspasa basınca son damlalar paspasa iner ve damlama biter.
        void Damlat()
        {
            if (cocuk == null || !Oynaniyor) { islakTw.Stop(); return; }
            var pp = Etkilesimli.Bul(paspas);
            if (pp != null)
            {
                var f = cocuk.transform.position - pp.transform.position; f.y = 0f;
                if (f.magnitude < 0.4f) { Parcacik.Sac(pp.transform.position + Vector3.up * 0.05f, suRengi, 5, 0.25f); islakTw.Stop(); return; }
            }
            Parcacik.Sac(cocuk.transform.position + Vector3.up * 0.12f, suRengi, 2, 0.12f);
        }

        // ---------------- kapı ----------------
        /// Kapı kapatıldı: çocuk yanına gelince kolu tutup açar (kapı kolu 1 m: tam boyunda).
        void KapiyiBekle()
        {
            kapiTakip.Stop();
            kapiBaslangic = Time.time;
            kapiTakip = Sequence.Create(-1).ChainDelay(0.12f).ChainCallback(this, t => t.KapiIzle());
        }

        void KapiIzle()
        {
            var k = Etkilesimli.Bul(kapi) as DokunEsya;
            if (k == null || k.acik || cocuk == null || Time.time - kapiBaslangic > 12f) { kapiTakip.Stop(); return; }
            var f = cocuk.transform.position - k.transform.position; f.y = 0f;
            if (f.magnitude < 0.85f) { k.Dokun(); kapiTakip.Stop(); }
        }
    }
}
