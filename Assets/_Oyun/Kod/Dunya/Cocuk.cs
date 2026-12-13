using System.Collections.Generic;
using PrimeTween;
using UnityEngine;
using UnityEngine.AI;

namespace Yaramaz
{
    /// <summary>
    /// Yaramaz çocuk: niyetini düşünce balonuyla gösterir, hedefe yürür, uzanır, şaşırır, kıkırdar.
    /// Kök yürür ve döner. Gerçek modelde hareketler Animator durumlarıyla oynar (Bosta, Yuru, Kos, Uzan, Zipla, Kikir, Saskin);
    /// yer tutucu bedende Canlilik tweenleri kullanılır. Yüzü yerel -z yönündedir.
    /// Yol bulma: mobilyanın etrafından dolaşır (NavMesh yolu, köşe köşe tween). Gövdesi kinematik:
    /// eşyalar içinden geçemez; yürürken çarptığı küçük eşyayı tekmeler. Update yok; her hareket bir tween.
    /// </summary>
    public class Cocuk : MonoBehaviour
    {
        public Canlilik beden;
        [Tooltip("Gerçek model: hareket durumları (Bosta, Yuru, Kos, Uzan, Zipla, Kikir, Saskin)")]
        public Animator animator;
        public Transform bas;
        [Tooltip("Bu hızın üstünde koşar (metre/sn)")]
        public float kosmaHizi = 1.6f;
        public Transform balon;
        public SpriteRenderer balonSimge;
        public GameObject unlem, soru;
        [Tooltip("Yürüme hızı (metre/sn)")]
        public float hiz = 1.1f;
        [Tooltip("Balondaki simgenin boyu (metre)")]
        public float simgeBoyu = 0.42f;
        [Tooltip("Yürürken çarptığı eşyaya verdiği tekme (metre/sn)")]
        public float tekme = 2.2f;

        Vector3 balonOlcek; Sequence hareket; Tween uzanma, donus;
        NavMeshPath yol; readonly List<Vector3> noktalar = new();
        /// Çocuk boyundaki yol haritasının ajan türü (bölüm yöneticisi ayarlar).
        public static int AjanTuru;

        void Awake()
        {
            balonOlcek = balon.localScale;
            balon.gameObject.SetActive(false);
            if (soru != null) soru.SetActive(false);
        }

        public void Yerles(Vector3 p, float aci)
        {
            Dur();
            transform.SetPositionAndRotation(p, Quaternion.Euler(0, aci, 0));
            BalonGizle(true);
        }

        /// Her hareketi keser, bedeni boşta sallanmaya döndürür.
        public void Dur()
        {
            hareket.Stop(); uzanma.Stop(); donus.Stop();
            if (beden != null) beden.Sifirla();
            Oynat("Bosta");
        }

        static readonly int[] Durumlar = { Animator.StringToHash("Bosta"), Animator.StringToHash("Yuru"), Animator.StringToHash("Kos"), Animator.StringToHash("Uzan"), Animator.StringToHash("Zipla"), Animator.StringToHash("Kikir"), Animator.StringToHash("Saskin") };
        static int Durum(string ad) => ad switch { "Bosta" => Durumlar[0], "Yuru" => Durumlar[1], "Kos" => Durumlar[2], "Uzan" => Durumlar[3], "Zipla" => Durumlar[4], "Kikir" => Durumlar[5], _ => Durumlar[6] };

        /// Animator durumuna yumuşak geçiş (aynı durumdaysa baştan başlatmaz).
        void Oynat(string ad, float gecis = 0.18f)
        {
            if (animator == null || !animator.isActiveAndEnabled) return;
            int h = Durum(ad);
            var su = animator.GetCurrentAnimatorStateInfo(0);
            if (su.shortNameHash == h && !animator.IsInTransition(0)) return;
            animator.CrossFadeInFixedTime(h, gecis, 0);
        }

        /// Sevinç/kaza zıplaması.
        public void Zipla(float boy = 0.5f)
        {
            if (animator != null) { Oynat("Zipla", 0.1f); return; }
            if (beden != null) beden.Zipla(boy);
        }

        // ---------------- balon ----------------
        public void Niyet(Sprite simge, Color renk)
        {
            if (balonSimge != null)
            {
                balonSimge.sprite = simge; balonSimge.color = renk;
                balonSimge.gameObject.SetActive(simge != null);
                if (simge != null) balonSimge.transform.localScale = Vector3.one * (simgeBoyu / Mathf.Max(0.01f, simge.bounds.size.y));
            }
            if (unlem != null) unlem.SetActive(true);
            if (soru != null) soru.SetActive(false);
            BalonAc();
        }

        void BalonAc()
        {
            Tween.StopAll(balon);
            balon.gameObject.SetActive(true); balon.localScale = Vector3.zero;
            Tween.Scale(balon, balonOlcek, 0.45f, Ease.OutBack);
        }

        public void BalonGizle(bool hemen = false)
        {
            Tween.StopAll(balon);
            if (hemen || !balon.gameObject.activeSelf) { balon.gameObject.SetActive(false); return; }
            Tween.Scale(balon, Vector3.zero, 0.25f, Ease.InBack).OnComplete(() => balon.gameObject.SetActive(false));
        }

        /// İpucu: balon dikkat çeksin diye zıplar.
        public void BalonSalla() { if (balon.gameObject.activeSelf) Tween.PunchScale(balon, balonOlcek * 0.3f, 0.5f, 8); }

        // ---------------- hareket ----------------
        Quaternion Yuzu(Vector3 nokta)
        {
            var d = nokta - transform.position; d.y = 0;
            return d.sqrMagnitude < 0.0001f ? transform.rotation : Quaternion.LookRotation(-d);
        }

        public void BakDon(Vector3 nokta) { donus.Stop(); donus = Tween.Rotation(transform, Yuzu(nokta), 0.3f, Ease.OutQuad); }

        /// Hedefe yürür; süre 0 ise normal hızla. Bitince geriye dönen dizi tamamlanır.
        public Sequence Yuru(Vector3 hedef, float sure = 0f)
        {
            Dur();
            var bas = transform.position;
            Yol(bas, hedef);
            float uzunluk = 0f; var onceki = bas;
            foreach (var n in noktalar) { uzunluk += Vector3.Distance(onceki, n); onceki = n; }
            if (sure <= 0f) sure = Mathf.Max(0.2f, uzunluk / hiz);
            hareket = Sequence.Create();
            onceki = bas;
            if (uzunluk < 0.02f) { hareket.Chain(Tween.Delay(0.05f)); return hareket; }
            foreach (var n in noktalar)
            {
                var d = n - onceki; d.y = 0; float m = d.magnitude;
                if (m < 0.01f) continue;
                hareket.Chain(Tween.Position(transform, n, sure * m / uzunluk, Ease.Linear))
                       .Group(Tween.Rotation(transform, Quaternion.LookRotation(-d), 0.22f, Ease.OutQuad));
                onceki = n;
            }
            bool kosu = uzunluk / sure > kosmaHizi;
            Oynat(kosu ? "Kos" : "Yuru");
            // ayak sesleri: yürüyüşte 0,42 sn, koşuda 0,3 sn arayla, çocuğun ayağından (3B)
            sonAdim = 0f; adimArasi = kosu ? 0.3f : 0.42f;
            hareket.Insert(0f, Tween.Custom(this, 0f, sure, sure, (c, v) => c.AdimSay(v)));
            hareket.ChainCallback(this, c => c.Oynat("Bosta"));
            return hareket;
        }

        float sonAdim, adimArasi = 0.42f;
        void AdimSay(float v)
        {
            if (v - sonAdim < adimArasi) return;
            sonAdim = v;
            Ses.Cal3B(Ses.Tur.Adim, transform.position, adimArasi < 0.35f ? 0.55f : 0.4f, 1.15f, 9f);
        }

        /// Yerdeki yolu bulur (mobilyanın etrafından); bulamazsa düz gider.
        void Yol(Vector3 bas, Vector3 hedef)
        {
            noktalar.Clear();
            yol ??= new NavMeshPath();
            var suzgec = new NavMeshQueryFilter { agentTypeID = AjanTuru, areaMask = NavMesh.AllAreas };
            if (NavMesh.SamplePosition(hedef, out var hh, 1.5f, suzgec)) hedef = hh.position;
            Vector3 b0 = NavMesh.SamplePosition(bas, out var bb, 1.5f, suzgec) ? bb.position : bas;
            if (NavMesh.CalculatePath(b0, hedef, suzgec, yol) && yol.status != NavMeshPathStatus.PathInvalid && yol.corners.Length > 1)
                for (int i = 1; i < yol.corners.Length; i++) noktalar.Add(new Vector3(yol.corners[i].x, bas.y, yol.corners[i].z));
            else noktalar.Add(new Vector3(hedef.x, bas.y, hedef.z));
        }

        /// Yürürken çarptığı serbest eşyayı tekmeler (tutulanı değil).
        void OnCollisionEnter(Collision c)
        {
            if (!hareket.isAlive) return;
            var r = c.rigidbody; if (r == null || r.isKinematic) return;
            if (r.TryGetComponent<SurukleEsya>(out var e) && e.Tutuluyor) return;
            var ileri = -transform.forward;
            r.AddForce(ileri * tekme + Vector3.up * tekme * 0.6f, ForceMode.VelocityChange);
            r.AddTorque(Random.onUnitSphere * 4f, ForceMode.VelocityChange);
            Tween.PunchLocalRotation(bas, new Vector3(0, 0, 10), 0.3f, 6);
            Ses.Cal3B(Ses.Tur.Firlat, r.position, 0.8f);
        }

        /// Hedefe uzanır (öne eğilip geri gelir, döngü).
        public void Uzan(Vector3 nokta)
        {
            uzanma.Stop();
            BakDon(nokta);
            if (animator != null) { Oynat("Uzan", 0.25f); return; }
            beden.enabled = false;
            uzanma = Tween.LocalEulerAngles(beden.transform, Vector3.zero, new Vector3(-16f, 0, 0), 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        /// Planı bozulunca: "?" balonu, küçük zıplama.
        public void Saskin()
        {
            Dur();
            if (unlem != null) unlem.SetActive(false);
            if (balonSimge != null) balonSimge.gameObject.SetActive(false);
            if (soru != null) soru.SetActive(true);
            if (!balon.gameObject.activeSelf) BalonAc(); else Tween.PunchScale(balon, balonOlcek * 0.25f, 0.4f, 8);
            if (animator != null) Oynat("Saskin", 0.12f); else beden.Zipla(0.3f);
            Ses.Cal(Ses.Tur.Tik); // arayüz bildirimi (balon)
        }

        /// Sevinç / kaza sonrası kıkırdama.
        public void Kikir()
        {
            Dur();
            BalonGizle();
            if (animator != null) { Oynat("Kikir", 0.15f); return; }
            beden.Zipla(0.4f);
            Tween.Delay(beden, 0.7f, b => b.Zipla(0.25f));
        }
    }
}
