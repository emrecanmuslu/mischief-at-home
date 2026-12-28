using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Balkon korkuluğuna takılı açık kuş yemliği (Seviye 45 bitişi, kullanıcı kararı 2026-12-27). Oyuncu masadaki yem kabını yemliğin
    /// yuvasına bırakınca kap yemliğin üstüne kalkar, eğilip sallanır, taneler akıp tepsiyi doldurur (dökülme sesi 3B); kap korkuluğun önünde yere iner.
    /// Ardından serçeler korkuluğun dışından (gelisYonu) kanat çırparak gelip yemliğe konar ve gagalamaya başlar; ilk kuş konunca "Dokunuldu <kimlik>
    /// kuslar" olayı yayınlanır. Döküm ve uçuş boyunca kamera çocuğa kaçmaz (KameraDegistirici.UzakEngel). Update yok: her şey tween/dizi;
    /// gagalama dizileri yalnız bölüm oynanırken ya da sonuç anında (kuşlar görünürken) çalışır, sınırlı sayıda tekrar eder.
    /// </summary>
    public class KusYemligiAkisi : Etkilesimli
    {
        [Tooltip("Yem yuvası (kimliği bölüm verisindeki Konuldu olayının yeri)")] public Yuva yuva;
        [Tooltip("Tepsideki yem yığını ve tohumlar (başta gizli)")] public Transform yem, tohum;
        [Tooltip("Kuşların kökleri (başta gizli; +z kuşun önü) ve konacakları yerler")] public Transform[] kuslar, konmaYeri;
        [Tooltip("Kanat menteşeleri: her kuş için [eksi x, artı x]")] public Transform[] kanatlar;
        [Tooltip("Kuşların geldiği yön (dünya; yan odanın korkuluğu +x'te: dışarısı)")] public Vector3 gelisYonu = new(1f, 0f, -0.4f);

        static readonly Color Tane = new(0.88f, 0.72f, 0.40f);
        Vector3 yemOlcek, tohumOlcek; bool basladi; AudioClip dokulme, kanat; AudioClip[] cik;

        void Awake()
        {
            if (yem != null) { yemOlcek = yem.localScale; yem.localScale = new Vector3(yemOlcek.x * 0.5f, 0f, yemOlcek.z * 0.5f); yem.gameObject.SetActive(false); }
            if (tohum != null) { tohumOlcek = tohum.localScale; tohum.gameObject.SetActive(false); }
            if (kuslar != null) foreach (var k in kuslar) if (k != null) k.gameObject.SetActive(false);
        }

        bool kondu;
        bool KameraKalsin() => this != null && yuva != null && yuva.dolu != null && !kondu;

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += Geldi; KameraDegistirici.UzakEngel = KameraKalsin; }
        protected override void OnDisable() { base.OnDisable(); Tween.StopAll(onTarget: this); Olaylar.Oldu -= Geldi; if (KameraDegistirici.UzakEngel == (System.Func<bool>)KameraKalsin) KameraDegistirici.UzakEngel = null; }

        /// Çocuk öbür odadan (geçitten) geliyorsa yemliğe kapının girdiği yandan yaklaşır: durduğu yerde yüzü yemliğe (kuşlara) dönük
        /// kalır (varışta yürüyüş yönüyle durur; eski hesap salondaki konumundan yaptığı için duvara bakıyordu).
        public override Vector3 Yaklasma(Vector3 kimden, float mesafe)
        {
            var y = BolumYoneticisi.Etkin;
            if (y != null && y.GecitUclari(out var a, out var b))
            {
                var p = transform.position; p.y = 0f;
                var uc = (a - p).sqrMagnitude < (b - p).sqrMagnitude ? a : b; uc.y = 0f;
                var k = kimden; k.y = 0f;
                if ((k - p).sqrMagnitude > (uc - p).sqrMagnitude) kimden = uc;
            }
            var nokta = base.Yaklasma(kimden, mesafe);
            Izlet(nokta);
            return nokta;
        }

        /// Çocuk durma yerine varınca yüzünü yemliğe (kuşlara) çevirir: varış anında yürüyüş dizisi henüz sürdüğü için eylemin kendi
        /// dönüşü işlemez (Cocuk.BakDon yürürken dönmez). Seyrek denetim (0,1 sn; en çok 30 sn), Update yok.
        Cocuk izleyen; Sequence izleDongu; bool dondu;
        void Izlet(Vector3 nokta)
        {
            if (izleyen == null) izleyen = FindAnyObjectByType<Cocuk>();
            if (izleyen == null) return;
            izleDongu.Stop(); dondu = false;
            izleDongu = Sequence.Create(300).ChainDelay(0.1f).ChainCallback(this, a =>
            {
                var c = a.izleyen; if (c == null || a.dondu) return;
                var f = c.transform.position - nokta; f.y = 0f;
                if (c.Yuruyor || f.sqrMagnitude > 0.35f * 0.35f) return;
                c.BakDon(a.transform.position, adimli: false);
                a.dondu = true;
            });
        }

        void Geldi(Olay o)
        {
            if (basladi || o.tur != OlayTuru.Konuldu || yuva == null || o.yer != yuva.kimlik) return;
            basladi = true;
            var e = Etkilesimli.Bul(o.esya) as SurukleEsya;
            Tween.Delay(this, 0.8f, a => a.Dok(e)); // yuvaya oturma (SurukleEsya.Oturt, ~0,72 sn; sonunda fiziği açar) bitsin
        }

        /// Kap tepsinin üstüne kalkar, eğilir ve sallanır; taneler akar, yığın büyür; kap doğrulur, korkuluktan içeri çekilip yemliğin önüne, yere iner.
        void Dok(SurukleEsya e)
        {
            var sag = -transform.right; var ust = Vector3.up; // kap tepsinin sol ucunda kalkar, sağa doğru döker; sonunda sağ yana iner
            var tepsi = transform.position + Vector3.up * 0.05f - transform.forward * 0.03f;
            if (e == null) { Doldur(tepsi); Tween.Delay(this, 1.2f, a => a.KuslariGetir()); return; }
            e.kilitli = true;
            var rb = e.Govde; if (rb != null) { rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero; rb.isKinematic = true; }
            var t = e.transform;
            var dik = Quaternion.LookRotation(-transform.forward, Vector3.up);
            var kalk = tepsi + sag * 0.13f + ust * 0.2f;
            var egik = Quaternion.FromToRotation(Vector3.up, (-sag - ust * 0.75f).normalized) * dik; // ağzı tepsinin ortasına bakar
            var ic = kalk - transform.forward * 0.3f; // önce korkuluktan içeri çekilir (demirin içinden geçmez)
            var yer = transform.position - transform.forward * 0.3f + transform.right * 0.2f; // yemliğin önünde, balkon zemininde dik durur
            if (Physics.Raycast(yer + Vector3.up * 0.2f, Vector3.down, out var zemin, 3f, ~0, QueryTriggerInteraction.Ignore)) yer = zemin.point;
            else yer.y = 0f;
            Sequence.Create()
                .Chain(Tween.Position(t, kalk, 0.35f, Ease.OutQuad)).Group(Tween.Rotation(t, dik, 0.35f))
                .Chain(Tween.Rotation(t, egik, 0.3f, Ease.InOutSine))
                .ChainCallback(this, a => a.Doldur(tepsi))
                .Chain(Tween.Custom(t, 0f, 1f, 1.5f, (x, v) => x.rotation = egik * Quaternion.AngleAxis(Mathf.Sin(v * Mathf.PI * 10f) * 9f, Vector3.right)))
                .Chain(Tween.Rotation(t, dik, 0.3f, Ease.InOutSine))
                .Chain(Tween.Position(t, ic, 0.3f, Ease.InOutSine))
                .Chain(Tween.Position(t, yer, 0.5f, Ease.InQuad))
                .ChainCallback(this, a => a.KuslariGetir());
            // taneler: kabın ağzından tepsiye akan tane tane parçacıklar (dökülme boyunca seyrek)
            Tween.Delay(this, 0.65f, a => Sequence.Create(22).ChainDelay(0.068f).ChainCallback(a, m => m.Tane1(t, tepsi)));
        }

        void Tane1(Transform t, Vector3 tepsi)
        {
            if (t == null) return;
            var agiz = t.position + t.up * 0.17f;
            var hedef = tepsi + transform.right * Random.Range(-0.1f, 0.12f) + transform.forward * Random.Range(-0.07f, 0.05f);
            Parcacik.Ucur(agiz, hedef, Tane * Random.Range(0.85f, 1.05f), 0.014f, 0.32f, 0.02f);
        }

        /// Tepsi dolar: yığın yayılarak kabarır, üstüne tohumlar düşer; dökülme sesi yemlikten gelir.
        void Doldur(Vector3 tepsi)
        {
            dokulme ??= Resources.Load<AudioClip>("Sesler/KumDokulme/kum_dokulme_1");
            if (dokulme != null) Ses.Klip3B(dokulme, tepsi, 0.9f, 1.15f, 9f);
            if (yem != null) { yem.gameObject.SetActive(true); Tween.Scale(yem, yemOlcek, 1.6f, Ease.OutSine, startDelay: 0.15f); }
            if (tohum != null) { tohum.localScale = Vector3.zero; tohum.gameObject.SetActive(true); Tween.Scale(tohum, tohumOlcek, 0.5f, Ease.OutBack, startDelay: 1.3f); }
        }

        /// Serçeler balkonun dışından (korkuluğun ötesi, yukarıdan) kanat çırparak süzülür, konar, kanatlarını toplar ve gagalar.
        void KuslariGetir()
        {
            if (kuslar == null) return;
            for (int i = 0; i < kuslar.Length && i < konmaYeri.Length; i++)
            {
                var k = kuslar[i]; if (k == null || konmaYeri[i] == null) continue;
                int no = i;
                Tween.Delay(this, i * 0.7f, a => a.Uc(no));
            }
        }

        void Uc(int i)
        {
            var k = kuslar[i]; var hedef = konmaYeri[i];
            var disari = gelisYonu.sqrMagnitude > 0.01f ? gelisYonu.normalized : transform.forward; // korkuluğun dışı (evin duvarından geçmez)
            var yan = Vector3.Cross(Vector3.up, disari).normalized;
            var bas = hedef.position + disari * 2.2f + Vector3.up * (0.9f + i * 0.25f) + yan * (i == 0 ? -0.5f : 0.5f);
            var orta = (bas + hedef.position) * 0.5f + Vector3.up * 0.45f;
            k.position = bas; k.gameObject.SetActive(true);
            var sol = KanatSol(i); var sag = KanatSag(i);
            kanat ??= Resources.Load<AudioClip>("Sesler/Kus/kanat_1");
            if (kanat != null) Ses.Klip3B(kanat, hedef.position + disari * 0.5f + Vector3.up * 0.3f, 0.55f, Random.Range(0.95f, 1.15f), 9f);
            var cirp = Tween.Custom(this, 0f, 1f, 0.09f, (m, v) => m.Kanat(sol, sag, Mathf.Lerp(-15f, 70f, v)), Ease.InOutSine, -1, CycleMode.Yoyo);
            Vector3 onceki = bas;
            Sequence.Create()
                .Chain(Tween.Custom(this, 0f, 1f, 1.7f, (m, u) =>
                {
                    var p = (1 - u) * (1 - u) * bas + 2 * (1 - u) * u * orta + u * u * hedef.position;
                    var d = p - onceki; d.y = 0f; onceki = p;
                    k.position = p;
                    if (d.sqrMagnitude > 1e-7f) k.rotation = Quaternion.Slerp(k.rotation, Quaternion.LookRotation(d.normalized, Vector3.up) * Quaternion.Euler(-12f, 0f, 0f), 0.25f);
                }, Ease.OutSine))
                .ChainCallback(this, m =>
                {
                    cirp.Stop();
                    m.Kanat(sol, sag, 0f);
                    k.rotation = hedef.rotation;
                    Tween.PunchLocalPosition(k, new Vector3(0f, 0.025f, 0f), 0.3f, 3);
                    m.Cik(k);
                    // ilk kuş konunca çocuk sesleri duyar (bölüm verisi: Dokunuldu <kimlik> "kuslar" → balkona koşar)
                    if (!m.kondu) { m.kondu = true; Olaylar.Yayinla(OlayTuru.Dokunuldu, m.kimlik, "kuslar"); }
                    m.Gagala(i, 0);
                });
        }

        Transform KanatSol(int i) => kanatlar != null && i * 2 < kanatlar.Length ? kanatlar[i * 2] : null;
        Transform KanatSag(int i) => kanatlar != null && i * 2 + 1 < kanatlar.Length ? kanatlar[i * 2 + 1] : null;
        void Kanat(Transform sol, Transform sag, float a)
        {
            if (sol != null) sol.localRotation = Quaternion.AngleAxis(-a, Vector3.forward);
            if (sag != null) sag.localRotation = Quaternion.AngleAxis(a, Vector3.forward);
        }

        /// Gagalama: kısa bekleme, iki hızlı öne eğilme (tane kırıntısı sıçrar); arada bir yerinde döner ya da kanat silker.
        void Gagala(int i, int tur)
        {
            if (tur > 40 || this == null) return;
            var k = kuslar[i]; var dur = konmaYeri[i].rotation;
            float bekle = Random.Range(0.35f, 1.1f);
            var s = Sequence.Create().ChainDelay(bekle);
            float r = Random.value;
            if (tur % 3 == 2 && Random.value < 0.7f) s.ChainCallback(this, m => m.Cik(k));
            if (r < 0.2f)
            {
                var yeni = dur * Quaternion.Euler(0f, Random.Range(-35f, 35f), 0f);
                s.Chain(Tween.Rotation(k, yeni, 0.12f)).Group(Tween.PunchLocalPosition(k, new Vector3(0f, 0.02f, 0f), 0.2f, 2))
                 .Chain(Tween.Rotation(k, dur, 0.15f, startDelay: 0.5f));
            }
            else if (r < 0.3f)
            {
                var sol = KanatSol(i); var sag = KanatSag(i);
                s.Chain(Tween.Custom(this, 0f, 1f, 0.08f, (m, v) => m.Kanat(sol, sag, v * 45f), Ease.InOutSine, 4, CycleMode.Yoyo));
            }
            else
            {
                var egik = dur * Quaternion.Euler(38f, 0f, 0f);
                for (int n = 0; n < 2; n++)
                    s.Chain(Tween.Rotation(k, egik, 0.07f, Ease.OutQuad)).ChainCallback(this, m => m.Kirinti(k)).Chain(Tween.Rotation(k, dur, 0.09f, Ease.InQuad));
            }
            s.ChainCallback(this, m => m.Gagala(i, tur + 1));
        }

        /// Cıvıltı: kuşun kendisinden (3B), perdesi hafif değişken; dört kısa serçe sesinden biri.
        void Cik(Transform k)
        {
            cik ??= new[] { Resources.Load<AudioClip>("Sesler/Kus/cik_1"), Resources.Load<AudioClip>("Sesler/Kus/cik_2"), Resources.Load<AudioClip>("Sesler/Kus/cik_3"), Resources.Load<AudioClip>("Sesler/Kus/cik_4") };
            var c = cik[Random.Range(0, cik.Length)];
            if (c != null && k != null) Ses.Klip3B(c, k.position, 0.6f, Random.Range(0.95f, 1.12f), 10f);
        }

        void Kirinti(Transform k) => Parcacik.Tutam(k.position + k.forward * 0.07f + Vector3.up * 0.01f, Tane, 1, 0.12f, 0.08f, 0.012f, 0.35f);
    }
}
