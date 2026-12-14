using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çocuğun eşya alma / taşıma / sarılma IK'sı (kullanıcı isteği 2026-12-13: her eşyada çalışan ortak mekanik).
    /// Unity Humanoid IK (OnAnimatorIK; kontrolcünün taban katmanında IK Pass açık). İlke: eşya sürülür, eller ona yapışır.
    /// - Tutuş noktaları her karede eşyanın gerçek sınırlarından, çocuğun bakış yönüne göre hesaplanır:
    ///   Kucak (büyük eşya): iki el eşyanın iki yanında, biraz arkasında (sarar); dirsekler dışa-aşağı.
    ///   TekEl (küçük eşya): sağ el eşyanın tutamağına ya da üst ortasına; sol el serbest.
    /// - Çömelme: kalça 'cokme' kadar iner, ayaklar o anki yerlerine sabitlenir, dizler öne bükülür.
    /// - Baş tutulan eşyaya bakar. Çalışmadığı zaman (ağırlıklar 0) hiçbir şey yapmaz.
    /// Animator'ün bulunduğu nesnede durur (OnAnimatorIK oraya gelir).
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class CocukElleri : MonoBehaviour
    {
        public enum Tur { TekEl, Kucak }
        [Range(0, 1)] public float agirlik;   // el IK
        public float cokme;                    // kalçanın inişi (metre)
        [Range(0, 1)] public float bakis;      // baş eşyaya
        public Tur tur;
        public Transform esya;
        public Vector3 yuz = Vector3.forward;  // çocuğun baktığı yön (dünya, yatay)
        [Tooltip("Eşya kaldırıldı: kucakta eller eşyanın sırtını sarar (yerden alırken iki yanını kavrar)")]
        [Range(0, 1)] public float tasima;
        [Tooltip("Bilekten avuç ortasına uzaklık (m)")] public float avucBoyu = 0.05f;

        Animator an; Bounds sinir; Transform tutamak;
        bool ayakKayitli; Vector3 solAyak, sagAyak; Quaternion solAyakA, sagAyakA;

        void Awake() { an = GetComponent<Animator>(); }

        public bool Etkin => esya != null && (agirlik > 0.001f || cokme > 0.001f || bakis > 0.001f);

        /// Eşyayı hedef al: yerel sınırları (çizilen parçalardan) bir kez ölçülür.
        public void Hedefle(Transform e, Tur t, Vector3 yon)
        {
            esya = e; tur = t; tasima = 0; yon.y = 0; yuz = yon.sqrMagnitude > 0.0001f ? yon.normalized : yuz;
            tutamak = e.Find("Tutamak");
            sinir = YerelSinir(e);
        }

        public void Birak() { esya = null; agirlik = 0; cokme = 0; bakis = 0; ayakKayitli = false; tasima = 0; }

        // ---- ilgi bakışı (2026-12-14, canlılık): baş, Cocuk'un seyrek döngüsünün seçtiği noktaya yumuşakça döner (yalnız baş; gövde
        // ağırlığı 0: el ölçümünü bozmasın). Eşya alırken/kucakta 'bakis' (eşyaya) önceliklidir.
        Vector3 ilgiHedefP, ilgiP; float ilgiHedefW, ilgiW; bool ilgiVar;

        /// Bakılacak nokta ve ağırlık (0: bakmaz; ağırlık yumuşakça iner).
        public void Ilgi(Vector3 p, float w)
        {
            if (w > 0.001f) { ilgiHedefP = p; if (!ilgiVar) { ilgiP = p; ilgiVar = true; } }
            ilgiHedefW = w;
        }

        void IlgiBak()
        {
            float k = 1f - Mathf.Exp(-Time.deltaTime * 3.5f);
            ilgiW = Mathf.Lerp(ilgiW, ilgiHedefW, k);
            ilgiP = Vector3.Lerp(ilgiP, ilgiHedefP, k);
            if (ilgiW > 0.01f) { an.SetLookAtWeight(ilgiW, 0f, 0.75f, 0f, 0.55f); an.SetLookAtPosition(ilgiP); }
            else an.SetLookAtWeight(0f);
        }

        /// Eşyanın kendi uzayındaki sınırları (çizilen tüm parçalar).
        public static Bounds YerelSinir(Transform e)
        {
            bool ilk = true; var b = new Bounds();
            foreach (var r in e.GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer || !r.enabled) continue;
                var lb = r.localBounds; var m = e.worldToLocalMatrix * r.transform.localToWorldMatrix;
                for (int i = 0; i < 8; i++)
                {
                    var p = m.MultiplyPoint3x4(lb.center + Vector3.Scale(lb.extents, new Vector3((i & 1) == 0 ? -1 : 1, (i & 2) == 0 ? -1 : 1, (i & 4) == 0 ? -1 : 1)));
                    if (ilk) { b = new Bounds(p, Vector3.zero); ilk = false; } else b.Encapsulate(p);
                }
            }
            return b;
        }

        /// Eşyanın dünya merkezi ve verilen yöndeki yarı genişliği.
        public Vector3 Merkez => esya.TransformPoint(sinir.center);
        public float YariBoy(Vector3 yon)
        {
            var e = sinir.extents;
            return Mathf.Abs(Vector3.Dot(esya.TransformVector(new Vector3(e.x, 0, 0)), yon))
                 + Mathf.Abs(Vector3.Dot(esya.TransformVector(new Vector3(0, e.y, 0)), yon))
                 + Mathf.Abs(Vector3.Dot(esya.TransformVector(new Vector3(0, 0, e.z)), yon));
        }

        /// Ellerin hedefleri (dünya).
        public void Tutuslar(out Vector3 sol, out Vector3 sag)
        {
            var c = Merkez; var sagY = Vector3.Cross(Vector3.up, yuz);
            if (tur == Tur.Kucak)
            {
                float w = YariBoy(sagY), h = YariBoy(Vector3.up), d = YariBoy(yuz);
                // yerden alırken: iki yanının ortası (kavrar). Kucakta: iki yanı, ortanın biraz üstü, hafif önde (kollar eşyayı sarar; eller göğüsten uzağa uzanmaz)
                var ust = Vector3.Lerp(Vector3.up * h * 0.1f, Vector3.up * h * 0.05f + yuz * d * 0.15f, tasima);
                float yan = Mathf.Lerp(0.95f, 0.8f, tasima);
                sol = c - sagY * w * yan + ust;
                sag = c + sagY * w * yan + ust;
            }
            else
            {
                // IK bileği sürer (bu modelde el kemiği bilekte): avuç eşyaya otursun diye bilek eşyanın biraz üstünde ve gerisinde
                var tut = tutamak != null ? tutamak.position : c + Vector3.up * YariBoy(Vector3.up) * 0.5f;
                sag = tut + Vector3.up * avucBoyu - yuz * avucBoyu * 0.4f;
                sol = sag;
            }
        }

        void OnAnimatorIK(int katman)
        {
            if (an == null) return;
            // kucaktayken eşya çocukla birlikte döner (ör. kameraya döner): yön çocuğun o anki bakışıdır (model ileri = yüz)
            if (esya != null && tasima > 0.001f) yuz = Yatay(transform.forward);
            if (!Etkin)
            {
                ayakKayitli = false;
                // IK kapalı: kemikler saf animasyon pozunda → el eksenleri burada ölçülür (bir kez)
                if (!elOlcul[0]) ElOlc(0, AvatarIKGoal.LeftHand, HumanBodyBones.LeftHand, HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftLittleProximal, false);
                if (!elOlcul[1]) ElOlc(1, AvatarIKGoal.RightHand, HumanBodyBones.RightHand, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightIndexProximal, HumanBodyBones.RightLittleProximal, true);
                IlgiBak();
                return;
            }
            var sagY = Vector3.Cross(Vector3.up, yuz);
            // çömelme: ayaklar sabit, kalça iner, dizler öne
            if (cokme > 0.001f)
            {
                if (!ayakKayitli)
                {
                    solAyak = an.GetIKPosition(AvatarIKGoal.LeftFoot); sagAyak = an.GetIKPosition(AvatarIKGoal.RightFoot);
                    solAyakA = an.GetIKRotation(AvatarIKGoal.LeftFoot); sagAyakA = an.GetIKRotation(AvatarIKGoal.RightFoot);
                    ayakKayitli = true;
                }
                // gerçek çömelme: kalça iner ve biraz geri gider, gövde öne eğilir (denge); en çok ~40°
                an.bodyPosition += Vector3.down * cokme - yuz * cokme * 0.15f;
                // öne eğilme klipten gelir (Mixamo alma klipleri); burada yalnız dizler bükülüp kalça iner
                float w = Mathf.Clamp01(cokme * 8f);
                Ayak(AvatarIKGoal.LeftFoot, AvatarIKHint.LeftKnee, solAyak, solAyakA, w);
                Ayak(AvatarIKGoal.RightFoot, AvatarIKHint.RightKnee, sagAyak, sagAyakA, w);
            }
            else ayakKayitli = false;

            if (agirlik > 0.001f && esya != null)
            {
                Tutuslar(out var sol, out var sag);
                an.SetIKPositionWeight(AvatarIKGoal.RightHand, agirlik); an.SetIKPosition(AvatarIKGoal.RightHand, sag);
                var c = Merkez;
                if (tur == Tur.Kucak)
                {
                    an.SetIKPositionWeight(AvatarIKGoal.LeftHand, agirlik); an.SetIKPosition(AvatarIKGoal.LeftHand, sol);
                    // avuçlar eşyaya dönük, parmaklar sırtına doğru
                    ElDondur(AvatarIKGoal.LeftHand, HumanBodyBones.LeftHand, HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftLittleProximal, false,
                        (yuz + sagY * 0.4f).normalized, Yatay(c - sol));
                    ElDondur(AvatarIKGoal.RightHand, HumanBodyBones.RightHand, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightIndexProximal, HumanBodyBones.RightLittleProximal, true,
                        (yuz - sagY * 0.4f).normalized, Yatay(c - sag));
                    // dirsekler dışa ve aşağı: kollar eşyayı sarar
                    Dirsek(AvatarIKHint.LeftElbow, HumanBodyBones.LeftUpperArm, -sagY);
                    Dirsek(AvatarIKHint.RightElbow, HumanBodyBones.RightUpperArm, sagY);
                }
                else
                {
                    an.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0f); an.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0f);
                    // tek el: avuç aşağı, parmaklar öne (eşyayı üstten kavrar)
                    ElDondur(AvatarIKGoal.RightHand, HumanBodyBones.RightHand, HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightIndexProximal, HumanBodyBones.RightLittleProximal, true,
                        (yuz - Vector3.up * 0.3f).normalized, Vector3.down);
                    Dirsek(AvatarIKHint.RightElbow, HumanBodyBones.RightUpperArm, sagY);
                }
            }
            else
            {
                an.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0f); an.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f);
                an.SetIKRotationWeight(AvatarIKGoal.LeftHand, 0f); an.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);
            }

            if (bakis > 0.001f && esya != null) { an.SetLookAtWeight(bakis, 0.15f, 0.8f, 0f, 0.6f); an.SetLookAtPosition(Merkez); ilgiW = 0f; }
            else IlgiBak();
        }

        static Vector3 Yatay(Vector3 v) { v.y = 0; return v.sqrMagnitude > 0.0001f ? v.normalized : Vector3.forward; }

        /// El IK dönüşü: avucun ve parmakların istenen yöne bakması. Elin kemik uzayındaki parmak/avuç eksenleri ve
        /// kemik dönüşü ile IK hedef dönüşü arasındaki sabit fark, IK kapalıyken (saf animasyon pozu) bir kez ölçülür;
        /// böylece önceki karenin IK pozu ölçümü bozmaz (titreme yok). Avuç normali: sağ elde parmak × başparmak yönü, solda tersi.
        readonly Quaternion[] elFark = new Quaternion[2], elEksen = new Quaternion[2];
        readonly bool[] elOlcul = new bool[2];

        void ElOlc(int n, AvatarIKGoal hedef, HumanBodyBones el, HumanBodyBones orta, HumanBodyBones isaret, HumanBodyBones serce, bool sag)
        {
            var e = an.GetBoneTransform(el); var o = an.GetBoneTransform(orta); var i = an.GetBoneTransform(isaret); var k = an.GetBoneTransform(serce);
            if (e == null || o == null || i == null || k == null) return;
            var parmak = (o.position - e.position).normalized;
            var avuc = Vector3.Cross(parmak, (i.position - k.position).normalized).normalized; if (!sag) avuc = -avuc;
            var inv = Quaternion.Inverse(e.rotation);
            elEksen[n] = Quaternion.LookRotation(inv * parmak, inv * avuc);          // kemik uzayında parmak/avuç çerçevesi
            elFark[n] = Quaternion.Inverse(e.rotation) * an.GetIKRotation(hedef);   // kemik → IK hedef dönüşü
            elOlcul[n] = true;
        }

        void ElDondur(AvatarIKGoal hedef, HumanBodyBones el, HumanBodyBones orta, HumanBodyBones isaret, HumanBodyBones serce, bool sag, Vector3 parmakW, Vector3 avucW)
        {
            int n = sag ? 1 : 0;
            if (!elOlcul[n]) { an.SetIKRotationWeight(hedef, 0f); return; }
            var kemik = Quaternion.LookRotation(parmakW, avucW) * Quaternion.Inverse(elEksen[n]);
            an.SetIKRotationWeight(hedef, agirlik); an.SetIKRotation(hedef, kemik * elFark[n]);
        }

        void Ayak(AvatarIKGoal ayak, AvatarIKHint diz, Vector3 p, Quaternion r, float w)
        {
            an.SetIKPositionWeight(ayak, w); an.SetIKPosition(ayak, p);
            an.SetIKRotationWeight(ayak, w); an.SetIKRotation(ayak, r);
            an.SetIKHintPositionWeight(diz, w); an.SetIKHintPosition(diz, p + Vector3.up * 0.25f + yuz * 0.3f);
        }

        void Dirsek(AvatarIKHint h, HumanBodyBones omuz, Vector3 dis)
        {
            var o = an.GetBoneTransform(omuz); if (o == null) return;
            an.SetIKHintPositionWeight(h, agirlik);
            an.SetIKHintPosition(h, o.position + dis * 0.22f + Vector3.down * 0.18f - yuz * 0.02f);
        }
    }
}
