using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Evcil hayvan (kedi): boşta kuyruk sallar; ürkünce tüyleri kabarır, zıplar ve kaçar.
    /// Yerde yol bularak koşar; hedef yüksekteyse (yatak) son adımda üstüne sıçrar.
    /// Oyuncak peşinde (2026-12-13): oyuncu bir oyuncağı (yumak, fare) bir yere koyunca kedi ona koşar; oyuncak yüksekteyse
    /// sıçrar (tek sıçrayışta en çok 'sicrama' m; daha yükseğe ara basamaktan, ör. kedi kulesinin alt katı), varınca patiyle oynar.
    /// Hareketler tween (Update yok); Animator durumları: Bosta, Yuru (koşarken hızlanır). Yüzü yerel +z yönündedir.
    /// </summary>
    public class Hayvan : Etkilesimli, IBaslangicDurumu
    {
        public Animator animator;
        [Tooltip("Kaçma hızı (metre/sn)")]
        public float hiz = 2.6f;
        [Tooltip("Gövde (kabarma için ölçeklenir)")]
        public Transform govde;
        [Tooltip("Peşinden koştuğu oyuncaklar (kimlik)")]
        public string[] oyuncaklar = { "yumak", "fare" };
        [Tooltip("Tek sıçrayışta çıkabildiği yükseklik (metre)")]
        public float sicrama = 0.9f;

        static readonly int Bosta = Animator.StringToHash("Bosta"), Yuru = Animator.StringToHash("Yuru"), Kos = Animator.StringToHash("Kos"),
            Zipla = Animator.StringToHash("Zipla"), Pati = Animator.StringToHash("Pati"), Uyu = Animator.StringToHash("Uyu"), Oturuyor = Animator.StringToHash("Oturuyor"),
            OturHash = Animator.StringToHash("Otur"), Yalan = Animator.StringToHash("Yalan");
        Sequence hareket; readonly List<Vector3> noktalar = new();
        Vector3 govdeOlcek;

        // ayak kayması denetimi (2026-12-21, "ayak yere tam basar"): klipte basan patinin gövdeye göre hızı (m/sn; ölçüldü, arka patiler).
        // Yolda animasyon hızı her karede gerçek hıza eşlenir; kalan farkı ve dönüşleri pati kilidi (iki kemikli IK) alır.
        const float KosDogalHiz = 0.77f, YuruDogalHiz = 0.345f;
        PatiKilidi pati; int animDurum;

        void Awake()
        {
            if (govde != null) govdeOlcek = govde.localScale;
            if (animator != null) { pati = gameObject.AddComponent<PatiKilidi>(); pati.Kur(animator); }
            Oynat(Bosta, 1f);
        }

        // ---- ağır çekim (kullanıcı 2026-12-15: çocuk ağır çekimdeyken kedi normal hızda koşuyordu) ----
        // Ağır çekimde hayvanlar da yavaşlar: hareket dizisi ve animasyon aynı ölçekle (çocuğun ölçeği çok küçük olabildiği için sabit bir
        // "dramatik" ölçek kullanılır). Update yok: ölçek değişince çalışan diziye ve animatöre bir kez uygulanır.
        static readonly List<Hayvan> etkinler = new();
        float zamanOlcek = 1f, animHiz = 1f; Tween olcekTw;
        public const float AgirOlcek = 0.35f;

        public static void HepsiYavasla(float hedef, float sure)
        {
            foreach (var h in etkinler)
            {
                h.olcekTw.Stop();
                if (sure <= 0f) h.OlcekUygula(hedef);
                else h.olcekTw = Tween.Custom(h, h.zamanOlcek, hedef, sure, (x, v) => x.OlcekUygula(v), Ease.OutCubic);
            }
        }

        void OlcekUygula(float v)
        {
            zamanOlcek = v;
            if (hareket.isAlive) hareket.timeScale = v;
            if (yeme.isAlive) yeme.timeScale = v;
            if (bosAn.isAlive) bosAn.timeScale = v;
            if (animator != null) animator.speed = animHiz * v;
        }

        void Oynat(int durum, float hizCarpani)
        {
            if (animator == null) return;
            animHiz = hizCarpani; animDurum = durum;
            animator.speed = hizCarpani * zamanOlcek;
            animator.CrossFadeInFixedTime(durum, 0.15f, 0);
            // pati kilidi yalnız ayakta (dururken, yürürken, koşarken, sıçrarken); oturma/yatma/uyku kliplerinde patiler klibe kalır.
            // Bosta'da kilit bırakılırken patiler küçük adımlarla duruş pozuna yerleşir (kaymaz), sonra kilit kapanır.
            if (pati != null) pati.Ac(durum == Yuru || durum == Kos || durum == Zipla || durum == Pati);
            // (Bosta: Ac(false) → patiler yerleşme adımlarıyla duruş pozuna oturur, sonra kilit kapanır)
        }

        /// Uyuyor mu (2026-12-14): yerleşimde durum "uyuyor" verilir; ürkünce, kaçınca ya da oyuncak kovalayınca uyanır.
        public bool Uyuyor { get; private set; }

        /// Yerleşim başlangıç durumu: "uyuyor" (kıvrılıp uyur) ya da "oturuyor".
        public void BaslangicDurumu(string d)
        {
            BosAnDur();
            if (d == "uyuyor") { Uyuyor = true; Oynat(Uyu, 1f); }
            else if (d == "oturuyor") Oynat(Oturuyor, 1f);
        }

        /// Uyandırır (uyumuyorsa bir şey yapmaz).
        public void Uyan() { if (!Uyuyor) return; Uyuyor = false; Oynat(Bosta, 1f); }

        /// Ürker: tüyleri kabarır, zıplar, tıslar.
        public void Kabar()
        {
            BosAnDur();
            Uyan();
            if (govde != null)
            {
                Tween.StopAll(govde); govde.localScale = govdeOlcek;
                Tween.PunchScale(govde, govdeOlcek * 0.35f, 0.6f, 5);
            }
            Tween.PunchLocalPosition(transform, Vector3.up * 0.18f, 0.45f, 2);
            Ses.Cal3B(Ses.Tur.KediTisla, transform.position + Vector3.up * 0.2f, 0.9f, 1f, 12f);
        }

        /// Korkup havaya fırlar (2026-12-15, Seviye 7 "kedi tavana fırladı"): gövde ~0,9 m sıçrar, bir an asılı kalır, iner; birkaç tüy uçuşur.
        public void Firla(float boy = 0.9f)
        {
            var g = govde != null ? govde : transform;
            Tween.StopAll(g); if (govde != null) govde.localScale = govdeOlcek;
            var y0 = g.localPosition;
            float yukari = boy / Mathf.Max(0.01f, g.lossyScale.y / Mathf.Max(0.0001f, g.localScale.y));
            Sequence.Create()
                .Chain(Tween.LocalPositionY(g, y0.y + yukari, 0.28f, Ease.OutQuad))
                .Group(Tween.PunchScale(g, g.localScale * 0.3f, 0.5f, 4))
                .Chain(Tween.LocalPositionY(g, y0.y, 0.32f, Ease.InQuad, startDelay: 0.08f))
                .ChainCallback(this, h => { var gg = h.govde != null ? h.govde : h.transform; gg.localPosition = y0; Ses.Cal3B(Ses.Tur.Birak, h.transform.position, 0.6f, 1.3f, 10f); });
            Parcacik.Tutam(transform.position + Vector3.up * 0.3f, new Color(0.86f, 0.62f, 0.40f), 5, 0.5f, 0.3f, 0.035f, 1.2f);
        }

        /// Verilen noktaya kaçar (yüksekse üstüne sıçrar). Bitince boşta.
        public Sequence Kac(Vector3 nokta)
        {
            Uyuyor = false;
            if (pati != null) pati.Ac(true);
            hareket.Stop(); yeme.Stop();
            Kabar();
            var bas = transform.position;
            bool yuksek = nokta.y > bas.y + 0.15f;
            float uzunluk = YolBulucu.Bul(bas, nokta, noktalar);
            hareket = Sequence.Create().Chain(Tween.Delay(0.25f)); // önce ürker, sonra fırlar
            var onceki = bas;
            onceki = YolEkle(bas);
            if (yuksek)
            {
                // son adım: yatağın üstüne sıçrar
                hareket.ChainCallback(this, h => { h.Oynat(Zipla, 1.4f); Ses.Cal3B(Ses.Tur.Zipla, h.transform.position, 0.6f, 1.15f, 10f); });
                hareket.Chain(Tween.Custom(this, 0f, 1f, 0.35f, (h, t) =>
                {
                    var p = Vector3.Lerp(onceki, nokta, t); p.y += Mathf.Sin(t * Mathf.PI) * 0.35f;
                    h.transform.position = p;
                }));
            }
            hareket.ChainCallback(this, h => { h.Oynat(Bosta, 1f); h.BosAnBasla(); Ses.Cal3B(Ses.Tur.Kedi, h.transform.position + Vector3.up * 0.2f, 0.5f, 1.25f, 10f); });
            hareket.timeScale = zamanOlcek;
            return hareket;
        }

        // ---- doğal yürüyüş (kullanıcı 2026-12-15: dönüş ve duruş yapay) ----
        // Dönüş açıyla orantılı (yaklaşık 540°/sn), büyük açıda (>100°) önce yerinde döner; ilk parça hızlanarak, son parça yavaşlayarak;
        // köşede dönüş bir sonraki parçanın başına yayılır; dönerken gövde dönüş yönüne hafifçe yatar.
        Quaternion yolYonu;

        float DonusSuresi(Quaternion a, Quaternion b) => Mathf.Clamp(Quaternion.Angle(a, b) / 540f, 0.1f, 0.45f);

        Vector3 YolEkle(Vector3 bas)
        {
            BosAnDur();
            yolYonu = transform.rotation;
            var onceki = bas; int son = -1;
            for (int i = 0; i < noktalar.Count; i++) { var d = noktalar[i] - (i == 0 ? bas : noktalar[i - 1]); d.y = 0; if (d.magnitude >= 0.01f) son = i; }
            bool ilk = true;
            for (int i = 0; i < noktalar.Count; i++)
            {
                var n = noktalar[i];
                var d = n - onceki; d.y = 0; float m = d.magnitude;
                if (m < 0.01f) continue;
                var hedef = Quaternion.LookRotation(d);
                float aci = Quaternion.Angle(yolYonu, hedef), ds = DonusSuresi(yolYonu, hedef);
                float yonIsaret = Mathf.Sign(Vector3.Cross(yolYonu * Vector3.forward, d).y);
                if (ilk && aci > 100f)
                {
                    // arkasındaki yere gidecek: önce yerinde döner (yürüme adımıyla), sonra kalkar
                    hareket.ChainCallback(this, h => h.Oynat(Yuru, 1.2f));
                    hareket.Chain(Tween.Rotation(transform, hedef, ds, Ease.InOutSine));
                    ds = 0f;
                }
                bool sonParca = i == son;
                var kolay = ilk && sonParca ? Ease.InOutSine : ilk ? Ease.InSine : sonParca ? Ease.OutSine : Ease.Linear;
                float sure = m / hiz * (kolay == Ease.Linear ? 1f : kolay == Ease.InOutSine ? 1.35f : 1.18f);
                if (ilk) { var ilkHiz = m > 0.05f ? Kos : Yuru; hareket.ChainCallback(this, h => h.Oynat(ilkHiz, 1f)); }
                var a0 = onceki; var b0 = n;
                hareket.Chain(Tween.Custom(this, 0f, 1f, sure, (h, u) => h.YolKare(a0, b0, u), kolay));
                if (ds > 0f)
                {
                    hareket.Group(Tween.Rotation(transform, hedef, Mathf.Min(ds, sure * 0.8f), Ease.OutSine));
                    if (govde != null && aci > 25f) // gövde dönüşe yatar
                        hareket.Group(Tween.PunchLocalRotation(govde, new Vector3(0f, 0f, -yonIsaret * Mathf.Min(aci, 90f) * 0.09f), Mathf.Min(0.5f, sure), 1, asymmetryFactor: 0.6f));
                }
                yolYonu = hedef; onceki = n; ilk = false;
            }
            return onceki;
        }

        /// Yol parçasında bir kare: yer + adım hızı gerçek hıza eşlenir (kalkışta hızlanır, varışta yavaşlar; ağır çekimde de).
        void YolKare(Vector3 a, Vector3 b, float u)
        {
            var p = Vector3.LerpUnclamped(a, b, u);
            float dt = Time.deltaTime;
            if (animator != null && dt > 0f)
            {
                var d = p - transform.position; d.y = 0f; // yalnız yatay (ürküp zıplama sarsıntısı sayılmaz)
                float v = d.magnitude / dt;
                float dogal = animDurum == Yuru ? YuruDogalHiz : KosDogalHiz;
                // kare süresi oynaşmasın diye hafif yumuşatılır (kalan farkı pati kilidi alır)
                animator.speed = Mathf.Lerp(animator.speed, Mathf.Min(v / dogal, 4.5f), 1f - Mathf.Exp(-dt * 25f));
                animHiz = zamanOlcek > 0.0001f ? animator.speed / zamanOlcek : 1f;
            }
            transform.position = p;
        }

        // Boşta canlılık: varınca birkaç saniye sonra ara sıra yalanır ya da oturur; hareket başlayınca biter (Update yok, tek tween dizisi).
        Sequence bosAn;
        void BosAnDur() { if (bosAn.isAlive) bosAn.Stop(); }
        void BosAnBasla()
        {
            BosAnDur();
            if (animator == null || Uyuyor) return;
            float bekle = Random.Range(4f, 7f);
            bool otur = Random.value < 0.45f;
            bosAn = Sequence.Create()
                .ChainDelay(bekle)
                .ChainCallback(this, h => h.Oynat(otur ? OturHash : Yalan, 1f))
                .ChainDelay(otur ? 0.9f : Random.Range(2.5f, 3.5f))
                .ChainCallback(this, h => { if (otur) h.Oynat(Oturuyor, 1f); else { h.Oynat(Bosta, 1f); h.BosAnBasla(); } });
            bosAn.timeScale = zamanOlcek;
        }

        protected override void OnEnable() { base.OnEnable(); Olaylar.Oldu += OlayGeldi; etkinler.Add(this); }
        protected override void OnDisable() { base.OnDisable(); Olaylar.Oldu -= OlayGeldi; etkinler.Remove(this); hareket.Stop(); yeme.Stop(); BosAnDur(); olcekTw.Stop(); zamanOlcek = 1f; if (pati != null) pati.Kapat(); }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Konuldu || System.Array.IndexOf(oyuncaklar, o.esya) < 0) return;
            var e = Etkilesimli.Bul(o.esya);
            if (e != null && e.gameObject.activeInHierarchy) Kovala(e.transform);
        }

        /// Oyuncağa koşar; yüksekteyse dibinden (gerekirse ara basamaktan) sıçrar; varınca patiyle oynar.
        public Sequence Kovala(Transform oyuncak, bool oyna = true)
        {
            Uyuyor = false;
            if (pati != null) pati.Ac(true);
            hareket.Stop(); yeme.Stop();
            var o = oyuncak.position;
            var bas = transform.position;
            var yon = bas - o; yon.y = 0; if (yon.sqrMagnitude < 0.0001f) yon = Vector3.back; yon.Normalize();
            // oyuncağın durduğu yüzey; kedi aynı yüzeyde oyuncağın yanında durur (içine girmez).
            // Yan nokta yüzeyin dışına (ör. minderin kenarından aşağı) düşüyorsa daha yakın bir nokta denenir.
            float ys = Yuzey(o, o.y + 0.3f, oyuncak, out var destek);
            var dur = new Vector3(o.x, ys, o.z);
            bool yuksek = ys > 0.15f;
            // küçük yüksek yüzey (kule tepesi, komodin): kedi yüzeyin ortasına, uzun kenarı boyunca ve yüzü kameraya dönük konar
            // (gövdesi boşlukta kalmasın); oyuncağı patisiyle önüne, yüzeyin içine çeker
            bool ortala = false; Vector3 oyuncakYeri = o; Quaternion sonYon = transform.rotation;
            if (yuksek && destek != null && Mathf.Max(destek.bounds.extents.x, destek.bounds.extents.z) <= 0.45f)
            {
                var b = destek.bounds;
                var sc = new Vector3(b.center.x, ys, b.center.z);
                var f = b.extents.x >= b.extents.z ? Vector3.right : Vector3.forward;
                var kam = Camera.main;
                var kk = kam != null ? kam.transform.position - sc : -f; kk.y = 0;
                if (Vector3.Dot(f, kk) < 0f) f = -f;
                var yan = Vector3.Cross(Vector3.up, f); if (Vector3.Dot(yan, kk) < 0f) yan = -yan;
                float ux = Mathf.Max(b.extents.x, b.extents.z), uz = Mathf.Min(b.extents.x, b.extents.z);
                dur = sc - f * 0.04f - yan * 0.04f;
                oyuncakYeri = sc + f * Mathf.Clamp(ux - 0.13f, 0f, 0.18f) + yan * Mathf.Clamp(uz - 0.12f, 0f, 0.13f);
                oyuncakYeri.y = o.y;
                sonYon = Quaternion.LookRotation(f + yan * 0.35f);
                ortala = true;
            }
            else
            {
                foreach (var m in new[] { 0.2f, 0.13f, 0.07f })
                {
                    var c = o + yon * m;
                    if (Mathf.Abs(Yuzey(c, o.y + 0.3f, oyuncak, out _) - ys) < 0.06f) { dur = new Vector3(c.x, ys, c.z); break; }
                }
            }
            var zemin = yuksek ? new Vector3(o.x, 0, o.z) + yon * 0.45f : new Vector3(dur.x, 0, dur.z);
            float uzunluk = YolBulucu.Bul(bas, zemin, noktalar);
            hareket = Sequence.Create();
            var onceki = bas;
            onceki = YolEkle(bas);
            if (yuksek)
            {
                // çok yüksekse önce ara basamağa (mobil test 3: kulede sağdaki orta kat; en yüksek erişilebilen basamak seçilir,
                // eşitse hedefe en yakını)
                if (dur.y - onceki.y > sicrama)
                {
                    KediBasamagi ara = null; float enIyi = float.MaxValue;
                    foreach (var b in KediBasamagi.Etkinler)
                    {
                        var bp = b.transform.position; var y = bp - o; y.y = 0;
                        if (bp.y - onceki.y > sicrama || dur.y - bp.y > sicrama || y.magnitude > 0.9f) continue;
                        float puan = -bp.y * 4f + y.magnitude;
                        if (puan < enIyi) { enIyi = puan; ara = b; }
                    }
                    if (ara != null) { Sicra(onceki, ara.transform.position); onceki = ara.transform.position; }
                }
                Sicra(onceki, dur);
                onceki = dur;
            }
            else if (noktalar.Count == 0) hareket.Chain(Tween.Delay(0.05f));
            // patiyle oynar: oyuncağa döner (yüksekte: kameraya dönük durur, oyuncağı önüne çeker), hafifçe atılır, miyavlar
            if (ortala)
            {
                hareket.Chain(Tween.Rotation(transform, sonYon, 0.2f, Ease.OutQuad));
                var se = oyuncak.GetComponent<SurukleEsya>(); var orb = oyuncak.GetComponent<Rigidbody>();
                hareket.ChainCallback(this, h =>
                {
                    if (oyuncak == null || (se != null && se.Yerlesiyor) || orb == null) return;
                    orb.isKinematic = true;
                    Tween.Position(oyuncak, oyuncakYeri, 0.25f, Ease.OutQuad).OnComplete(orb, r =>
                    {
                        if (se != null && se.Yerlesiyor) return; // oyuncu bu arada tuttu
                        r.isKinematic = false; r.linearVelocity = Vector3.zero; r.angularVelocity = Vector3.zero;
                    });
                });
            }
            else
            {
                var bak = o - onceki; bak.y = 0;
                if (bak.sqrMagnitude > 0.0001f) hareket.Chain(Tween.Rotation(transform, Quaternion.LookRotation(bak), 0.15f, Ease.OutQuad));
            }
            if (yuksek && noktalar.Count == 0) Oynat(Kos, 1f);
            hareket.ChainCallback(this, h =>
            {
                h.Oynat(Bosta, 1f); h.BosAnBasla();
                Tween.PunchLocalPosition(h.transform, h.transform.forward * 0.06f + Vector3.up * 0.04f, 0.35f, 2);
                Ses.Cal3B(Ses.Tur.Kedi, h.transform.position + Vector3.up * 0.2f, 0.5f, 1.25f, 10f);
                // yerdeyse oyuncağı patiyle hafifçe iter
                if (oyna && !yuksek && oyuncak != null && oyuncak.TryGetComponent<Rigidbody>(out var rb) && !rb.isKinematic)
                {
                    h.Oynat(Pati, 1f);
                    rb.AddForce((h.transform.forward + Vector3.up * 0.3f) * 0.25f, ForceMode.VelocityChange);
                    Tween.Delay(h, 0.6f, x => { if (!x.hareket.isAlive) x.Oynat(Bosta, 1f); });
                }
            });
            hareket.timeScale = zamanOlcek;
            return hareket;
        }

        // ---------------- yemek (sistem 9, Bölüm 2, 2026-12-14) ----------------
        Sequence yeme;
        /// Mama kabına gider (oyuncağa gider gibi, ama itmez), varınca başını eğip yer; 'yerken' çağrılır. Yemek, Dur ya da yeni bir
        /// kovalama ile biter. Update yok: varış dizinin sonunda, yeme döngüsü tween.
        public void YemeGit(Transform kap, System.Action yerken = null)
        {
            yeme.Stop();
            Kovala(kap, oyna: false).ChainCallback(this, h => h.YemeBasla(kap, yerken));
        }

        void YemeBasla(Transform kap, System.Action yerken)
        {
            if (kap == null) return;
            BosAnDur();
            var bak = kap.position - transform.position; bak.y = 0f;
            yeme = Sequence.Create(-1);
            if (bak.sqrMagnitude > 0.0001f) yeme.Chain(Tween.Rotation(transform, Quaternion.LookRotation(bak), 0.2f, Ease.OutQuad));
            yeme.Chain(Tween.PunchLocalPosition(transform, Vector3.down * 0.03f + transform.forward * 0.02f, 0.45f, 2))
                .Chain(Tween.PunchLocalPosition(transform, Vector3.down * 0.03f + transform.forward * 0.02f, 0.45f, 2))
                .ChainCallback(this, h => Ses.Cal3B(Ses.Tur.Kedi, h.transform.position + Vector3.up * 0.15f, 0.3f, 1.35f, 8f))
                .ChainDelay(0.6f);
            yeme.timeScale = zamanOlcek;
            yerken?.Invoke();
        }

        /// Yer mi (kabın başında)?
        public bool Yiyor => yeme.isAlive;

        /// Yemeyi bırakır, oturur (kap elinden alındı).
        public void YemeyiBirak() { if (!yeme.isAlive) return; yeme.Stop(); Oynat(Oturuyor, 1f); }

        /// Sıçrayış: hafifçe çömelir, zıplama klibiyle (yukarı) ya da koşu klibiyle (aşağı) kavisle uçar, konunca yaylanır, koşuya döner.
        void Sicra(Vector3 a, Vector3 b)
        {
            var d = b - a; d.y = 0;
            // tepe: inişin ~16 cm üstü (yukarı sıçrayışta kedi hedefin biraz üstüne çıkıp patileriyle iner; mobil test 3 iki aşamalı
            // tırmanış: orta kattan tepeye çıkarken tepe tahtasının kenarını sıyırmaz), öbür sıçrayışlarda eskisi gibi 22 cm
            float yuk = Mathf.Max(a.y, b.y) + (b.y - a.y > 0.3f ? 0.16f : 0.22f);
            float sure = 0.3f + Mathf.Abs(b.y - a.y) * 0.25f;
            if (d.sqrMagnitude > 0.0001f) hareket.Chain(Tween.Rotation(transform, Quaternion.LookRotation(d), 0.12f, Ease.OutQuad));
            if (govde != null)
                hareket.Chain(Tween.Scale(govde, new Vector3(govdeOlcek.x * 1.03f, govdeOlcek.y * 0.92f, govdeOlcek.z), 0.1f, Ease.OutQuad));
            bool yukari = b.y > a.y + 0.05f;
            hareket.ChainCallback(this, h => { h.Oynat(yukari ? Zipla : Kos, yukari ? 1.4f : 1f); if (yukari) Ses.Cal3B(Ses.Tur.Zipla, h.transform.position, 0.55f, 1.2f, 10f); });
            hareket.Chain(Tween.Custom(this, 0f, 1f, sure, (h, t) =>
            {
                // ikinci dereceden eğri: a → tepe (yuk) → b
                var p = Vector3.Lerp(a, b, t);
                float u = 1f - t;
                p.y = u * u * a.y + 2f * u * t * (2f * yuk - 0.5f * (a.y + b.y)) + t * t * b.y;
                h.transform.position = p;
            }));
            if (govde != null)
            {
                hareket.Group(Tween.Scale(govde, govdeOlcek, sure * 0.4f, Ease.OutQuad));
                hareket.Chain(Tween.Scale(govde, new Vector3(govdeOlcek.x * 1.04f, govdeOlcek.y * 0.92f, govdeOlcek.z), 0.06f, Ease.OutQuad));
                hareket.Chain(Tween.Scale(govde, govdeOlcek, 0.2f, Ease.OutBack));
            }
            hareket.ChainCallback(this, h => h.Oynat(Kos, 1f));
            hareket.ChainCallback(this, h => Ses.Cal3B(Ses.Tur.Adim, h.transform.position, 0.35f, 1.4f, 6f));
        }

        /// Noktanın altındaki yüzeyin yüksekliği (tetikleyici ve oyuncaklar yok sayılır).
        static float Yuzey(Vector3 p, float ustten, Transform haric, out Collider destek)
        {
            destek = null;
            var hits = Physics.RaycastAll(new Vector3(p.x, ustten, p.z), Vector3.down, ustten + 0.5f, ~0, QueryTriggerInteraction.Ignore);
            float en = 0f; float enYakin = float.MaxValue;
            foreach (var h in hits)
            {
                if (haric != null && h.collider.transform.IsChildOf(haric)) continue; // oyuncağın kendisi
                if (h.rigidbody != null && !h.rigidbody.isKinematic) continue; // öbür oyuncak, eşya
                if (h.collider.GetComponentInParent<Hayvan>() != null || h.collider.GetComponentInParent<Cocuk>() != null) continue;
                if (h.distance < enYakin) { enYakin = h.distance; en = h.point.y; destek = h.collider; }
            }
            return en;
        }
    }
}
