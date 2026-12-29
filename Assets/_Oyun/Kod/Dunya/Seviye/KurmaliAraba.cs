using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kurmalı teneke araba (Seviye 10, yeniden tasarım 2026-12-14, sistem 5). Kısa dokunuş (Yakından bak → Çevir) arkadaki
    /// kurma anahtarını çevirir: her tur 1 m yol, en çok 3 tur. Kurulu araba yere bırakılınca (ya da yerdeyken kurulunca)
    /// burnunun baktığı yöne düz gider; duvara/mobilyaya gelince dönüp devam eder, yolun sonunda yavaşlayıp durur.
    /// Yol yola çıkarken bir kez hesaplanır: durak noktası "arabaDuragi" işaretine konur (çocuk oraya koşar) ve
    /// "Dokunuldu araba → gitti" ya da durak ocağın dibindeyse "ocaga" yayınlanır. Update yalnız sürerken iş yapar.
    /// Sürerken oyuncu arabayı tutarsa araba durur (kurgu biter).
    /// Yön oku (2026-12-15): araba elde ya da yerdeyken (sepette değil) burnunun önünde sarı ok gidiş yönünü gösterir; sürerken söner.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class KurmaliAraba : MonoBehaviour, IDokunulur
    {
        public Transform anahtar;
        public Transform[] tekerlekler;
        [Tooltip("Bir tur kurmanın yolu (metre) ve en çok tur")] public float turBasinaYol = 1f; public int enCokTur = 3;
        [Tooltip("En yüksek hız (metre/sn)")] public float hiz = 1.1f;
        [Tooltip("Durak bu nesneye bu kadar yakınsa \"ocaga\" yayınlanır")] public string tehlike = "ocakDugmesi"; public float tehlikeMesafe = 1.3f;
        public string durakKimlik = "arabaDuragi";
        [Tooltip("Burnun önündeki yön oku (elde/yerdeyken görünür)")] public GameObject yonOku;
        bool yereKondu;

        SurukleEsya esya; int kurma, sira; bool suruyor, hopluyor; float yol, gidilen;
        readonly List<Vector3> nokta = new(); int hedefNo;
        Etkilesimli durak;
        static readonly Collider[] tampon = new Collider[12];

        void Awake() { esya = GetComponent<SurukleEsya>(); }
        void OnEnable() => SurukleEsya.Birakildi += Birakildi;
        void OnDisable() { SurukleEsya.Birakildi -= Birakildi; suruyor = hopluyor = false; }

        public bool Kurulu => kurma > 0;

        public void Dokun()
        {
            if (esya == null || esya.kirikMi || suruyor || hopluyor) return;
            if (esya.SakliKabi() != null) return; // kapalı kabın içinde (S60 çizmesi): kap açılmadan kurulmaz
            // 2026-12-27 (kullanıcı kuralı: fiziksel iş mini oyunla): anahtar keçe pencerede daire çizerek çevrilir; her tam tur bir tur
            // (en çok enCokTur), sayaç görünür. Parmak kalkınca o kadar turla biter (pencere ek = toplam tur).
            if (KecePopUp.Acik) return;
            var ayar = new PopUpAyar { kurma = "araba", kurmaBas = kurma, kurmaEnCok = enCokTur };
            KecePopUp.Ac(PopUpModu.Kurma, ayar, s =>
            {
                if (s <= 0 || this == null) return;
                int tur = int.TryParse(ayar.ek, out var n) ? n : kurma + 1; // ek yoksa (test) bir tur
                Kuruldu(Mathf.Clamp(tur, 1, enCokTur));
            });
        }

        /// Pencerede kurma bitti: tur sayısı yazılır, anahtar dünyada da döner, kısa bekleyip yerdeyse yola çıkar.
        void Kuruldu(int tur)
        {
            if (esya == null || esya.kirikMi || suruyor || hopluyor) return;
            int fark = Mathf.Max(1, tur - kurma);
            kurma = tur;
            if (anahtar != null) { var bas = anahtar.localRotation; Tween.Custom(anahtar, 0f, 360f * fark, 0.25f + 0.15f * fark, (k, v) => k.localRotation = bas * Quaternion.Euler(0f, 0f, v), Ease.OutCubic); }
            Ses.Cal3B(Ses.Tur.Kurma, transform.position, 0.8f, 0.95f + kurma * 0.06f, 6f); // yay gerilirken kurma tıkırtısı
            Tween.PunchScale(transform, transform.localScale * 0.05f, 0.2f, 6);
            Bekle(1.0f);
        }

        void Birakildi(SurukleEsya e)
        {
            if (e != esya) return;
            if (kurma > 0) Bekle(0.7f);
            yereKondu = false;
            Tween.Delay(this, 0.6f, a => { if (!a.esya.Tutuluyor) a.yereKondu = a.transform.position.y < 0.12f && !a.Kapta(); });
        }

        /// Kısa bekleyip yerdeyse yola çıkar (her yeni kurma/bırakma bekleyişi yeniler).
        void Bekle(float sure)
        {
            int s = ++sira;
            Tween.Delay(this, sure, a => { if (a.sira == s) a.Dene(0); });
        }

        void Dene(int tekrar)
        {
            if (kurma <= 0 || suruyor || hopluyor || esya.Tutuluyor || esya.kirikMi || !esya.isActiveAndEnabled) return;
            var rb = esya.Govde;
            bool duruk = rb == null || rb.linearVelocity.sqrMagnitude < 0.05f;
            bool yerde = transform.position.y < 0.12f && duruk;
            // alçak kabın (oyuncak sepeti) dibinde kuruldu: yerde sayılır ama duvarlar yolu kapar; hoplayıp kabın dışına iner
            if (yerde && Kapta()) { if (!esya.kilitli && ZeminBul(out var disari)) Hopla(disari); return; }
            if (!yerde)
            {
                if (!duruk || transform.position.y < 0.12f) { if (tekrar < 4) { int s = sira; Tween.Delay(this, 0.3f, a => { if (a.sira == s) a.Dene(tekrar + 1); }); } return; }
                // sepette/alçak bir yerde kuruldu (2026-12-14, Seviye 16): yay boşalınca araba kabından hoplayıp önündeki boş zemine iner, yola çıkar
                if (transform.position.y < 1.0f && !esya.kilitli && ZeminBul(out var iniş)) Hopla(iniş);
                return;
            }
            Basla();
        }

        static readonly RaycastHit[] asagi = new RaycastHit[6];
        /// Araba küçük bir kabın içinde mi (altındaki parçanın kardeşleri onu çevreleyip üstünden yükseliyor)?
        bool Kapta()
        {
            var p = transform.position;
            int k = Physics.RaycastNonAlloc(p + Vector3.up * 0.1f, Vector3.down, asagi, 0.3f, ~0, QueryTriggerInteraction.Ignore);
            Collider alt = null; float en = float.MaxValue;
            for (int i = 0; i < k; i++)
            {
                var c = asagi[i].collider;
                if (c.transform.IsChildOf(transform) || asagi[i].distance >= en) continue;
                en = asagi[i].distance; alt = c;
            }
            if (alt == null || alt.transform.parent == null) return false;
            var kok = alt.transform.parent;
            if (kok.GetComponentInParent<SurukleEsya>() != null) return false;
            bool ilk = true; Bounds b = default;
            foreach (var c in kok.GetComponentsInChildren<Collider>())
            {
                if (c.isTrigger) continue;
                if (ilk) { b = c.bounds; ilk = false; } else b.Encapsulate(c.bounds);
            }
            if (ilk || b.size.x > 1.2f || b.size.z > 1.2f || b.max.y < p.y + 0.1f) return false;
            return p.x > b.min.x && p.x < b.max.x && p.z > b.min.z && p.z < b.max.z;
        }

        /// Arabanın altındaki sepetten/kutudan dışarıda, burnunun baktığı yöne en yakın boş zemin (bulamazsa öbür yönler).
        bool ZeminBul(out Vector3 nokta)
        {
            var p = transform.position; p.y = 0.01f;
            var ileri = Duz(transform.forward); ileri = ileri.sqrMagnitude > 0.001f ? ileri.normalized : Vector3.back;
            for (int i = 0; i < 8; i++)
            {
                var yon = Quaternion.Euler(0f, (i + 1) / 2 * 45f * (i % 2 == 0 ? 1f : -1f), 0f) * ileri;
                for (float m = 0.15f; m <= 1.0f; m += 0.05f)
                {
                    var n = p + yon * m;
                    if (Bos(n) && Bos(n + yon * 0.12f) && Bos(n - yon * 0.12f)) { nokta = n; transform.rotation = Quaternion.LookRotation(yon, Vector3.up); return true; }
                }
            }
            nokta = default; return false;
        }

        /// Kavisli hopla (keçe "zıp"): kabın kenarından aşar, yere değince küçük bir sekme ve toz; sonra yola çıkar.
        void Hopla(Vector3 inis)
        {
            hopluyor = true; // hoplarken yeniden denenmesin
            var rb = esya.Govde; if (rb != null) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            var bas = transform.position; float tepe = Mathf.Max(Mathf.Max(bas.y, 0f) + 0.28f, 0.46f); // sepet ağzının (0,29 m) üstünden aşar
            Ses.Cal3B(Ses.Tur.Zipla, bas, 0.55f, 1.35f, 8f);
            Tween.Custom(this, 0f, 1f, 0.55f, (a, t) =>
            {
                if (a.esya.Tutuluyor) return; // oyuncu havada kaptı: elinde kalır
                var q = Vector3.Lerp(bas, inis, t);
                q.y = Mathf.Lerp(bas.y, inis.y, t) + Mathf.Sin(t * Mathf.PI) * (tepe - Mathf.Lerp(bas.y, inis.y, 0.5f));
                a.transform.position = q;
            }).OnComplete(this, a =>
            {
                Ses.Cal3B(Ses.Tur.CarpmaPlastik, inis, 0.6f, 1.2f, 8f);
                Parcacik.Sac(inis + Vector3.up * 0.05f, new Color(0.93f, 0.88f, 0.80f), 6, 0.35f);
                Tween.PunchScale(a.transform, new Vector3(0.08f, -0.12f, 0.08f) * a.transform.localScale.x, 0.3f, 6); // yere değince ezilip toparlanır
                a.yereKondu = true;
                Tween.Delay(a, 0.35f, b => { b.hopluyor = false; if (b.esya.Tutuluyor || b.esya.kirikMi) { var r = b.esya.Govde; if (r != null) r.isKinematic = false; return; } b.Basla(); });
            });
        }

        void Basla()
        {
            YolHesapla();
            if (nokta.Count < 2) { kurma = 0; return; }
            suruyor = true; hedefNo = 1; gidilen = 0f;
            var rb = esya.Govde; if (rb != null) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            var son = nokta[^1];
            if (durak == null)
            {
                var g = new GameObject("ArabaDuragi"); g.transform.SetParent(transform.parent, false);
                durak = g.AddComponent<Etkilesimli>(); durak.KimlikAyarla(durakKimlik);
            }
            durak.transform.position = son;
            Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.6f, 1.4f, 8f);
            var t = Etkilesimli.Bul(tehlike);
            bool ocaga = t != null && Duz(son - t.transform.position).magnitude < tehlikeMesafe;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, ocaga ? "ocaga" : "gitti");
            kurma = 0;
        }

        static Vector3 Duz(Vector3 v) { v.y = 0f; return v; }

        /// Yolu adım adım dener: oda sınırına ya da bir engele gelince sağa/sola (boş olana) döner, en çok 4 kez.
        void YolHesapla()
        {
            nokta.Clear();
            var p = transform.position; p.y = 0.01f;
            var yon = Duz(transform.forward); yon = yon.sqrMagnitude > 0.001f ? yon.normalized : Vector3.forward;
            yol = kurma * turBasinaYol;
            nokta.Add(p);
            float kalan = yol; int donus = 0; const float adim = 0.05f;
            while (kalan > 0f && donus <= 4)
            {
                var n = p + yon * adim;
                if (Bos(n)) { p = n; kalan -= adim; continue; }
                nokta.Add(p);
                var sag = Vector3.Cross(Vector3.up, yon);
                if (Bos(p + sag * 0.25f)) yon = sag;
                else if (Bos(p - sag * 0.25f)) yon = -sag;
                else yon = -yon;
                donus++;
            }
            nokta.Add(p);
            yol -= Mathf.Max(0f, kalan);
        }

        bool Bos(Vector3 n)
        {
            var s = esya.odaSiniri; const float pay = 0.12f;
            if (n.x < s.x + pay || n.x > s.y - pay || n.z < s.z + pay || n.z > s.w - pay) return false;
            int k = Physics.OverlapSphereNonAlloc(n + Vector3.up * 0.08f, 0.07f, tampon, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++)
            {
                var c = tampon[i];
                if (c.transform.IsChildOf(transform) || c.bounds.max.y < 0.06f) continue; // kendisi, zemin, halı
                if (c.GetComponentInParent<Cocuk>() != null) continue;
                return false;
            }
            return true;
        }

        void Update()
        {
            if (yonOku != null)
            {
                bool ok = !suruyor && !hopluyor && !esya.kirikMi && (esya.Tutuluyor || yereKondu);
                if (yonOku.activeSelf != ok) yonOku.SetActive(ok);
            }
            if (!suruyor) return;
            if (esya.Tutuluyor || esya.kirikMi) { suruyor = false; return; }
            // yay boşaldıkça yavaşlar: son %35'te hız düşer
            float oran = yol > 0f ? gidilen / yol : 1f;
            float v = hiz * Mathf.Lerp(1f, 0.25f, Mathf.InverseLerp(0.65f, 1f, oran));
            float d = v * Time.deltaTime;
            var hedef = nokta[hedefNo];
            var p = transform.position; var fark = Duz(hedef - p);
            if (fark.magnitude <= d)
            {
                transform.position = new Vector3(hedef.x, p.y, hedef.z); gidilen += fark.magnitude;
                if (++hedefNo >= nokta.Count) { Dur(); return; }
            }
            else
            {
                var yon = fark.normalized;
                transform.position = p + yon * d; gidilen += d;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(yon, Vector3.up), 540f * Time.deltaTime);
            }
            if (tekerlekler != null) foreach (var t in tekerlekler) if (t != null) t.Rotate(d / 0.025f * Mathf.Rad2Deg, 0f, 0f, Space.Self);
        }

        void Dur()
        {
            suruyor = false;
            var rb = esya.Govde; if (rb != null) { rb.position = transform.position; rb.isKinematic = false; }
            Tween.PunchScale(transform, transform.localScale * 0.06f, 0.25f, 6);
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.5f, 0.7f, 6f);
        }
    }
}
