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

        Cocuk cocuk;
        void Awake() { an = GetComponent<Animator>(); cocuk = GetComponentInParent<Cocuk>(); }

        public bool Etkin => esya != null && (agirlik > 0.001f || cokme > 0.001f || bakis > 0.001f);

        /// Eşyayı hedef al: yerel sınırları (çizilen parçalardan) bir kez ölçülür.
        public void Hedefle(Transform e, Tur t, Vector3 yon)
        {
            esya = e; tur = t; tasima = 0; yon.y = 0; yuz = yon.sqrMagnitude > 0.0001f ? yon.normalized : yuz;
            tutamak = e.Find("Tutamak");
            sinir = YerelSinir(e);
        }

        public void Birak() { esya = null; agirlik = 0; cokme = 0; bakis = 0; ayakKayitli = false; tasima = 0; uzanAgirlik = 0; }

        // ---- uzanma (revize 3, 2026-12-20): Uzan durumunda el eşyaya doğru uzanır; yetişmezse kol o yönde uzanık kalır.
        // Eşyaya yakın taraftaki el kullanılır. Ağırlığı Cocuk tweenler (Uzan açar, her yeni hareket bırakır).
        [Range(0, 1)] public float uzanAgirlik;
        Vector3 uzanNokta;
        public void Uzan(Vector3 p) { uzanNokta = p; }

        void UzanIK()
        {
            if (uzanAgirlik <= 0.001f) return;
            var ileri = transform.forward; var sagY = Vector3.Cross(Vector3.up, ileri);
            var gogusK = an.GetBoneTransform(HumanBodyBones.Chest);
            bool sag = gogusK == null || Vector3.Dot(uzanNokta - gogusK.position, sagY) >= -0.05f;
            var omuz = an.GetBoneTransform(sag ? HumanBodyBones.RightUpperArm : HumanBodyBones.LeftUpperArm);
            var dirsek = an.GetBoneTransform(sag ? HumanBodyBones.RightLowerArm : HumanBodyBones.LeftLowerArm);
            var el = an.GetBoneTransform(sag ? HumanBodyBones.RightHand : HumanBodyBones.LeftHand);
            if (omuz == null || dirsek == null || el == null) return;
            // hedef önde değilse kol uzanmaz (2026-12-21): dönüş sürerken ya da hedef arkada kalınca kol geriye doğru
            // hedefi işaret ediyordu. Önde (~60° içinde) tam, yana doğru azalır, ~84°'den geride hiç.
            var yatay = uzanNokta - omuz.position; yatay.y = 0f;
            float onde = yatay.sqrMagnitude > 1e-4f ? Vector3.Dot(yatay.normalized, ileri) : 1f;
            float w = uzanAgirlik * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.1f, 0.5f, onde));
            if (w <= 0.001f) return;
            float kol = (Vector3.Distance(omuz.position, dirsek.position) + Vector3.Distance(dirsek.position, el.position)) * 0.95f;
            var d = uzanNokta - omuz.position; float m = d.magnitude;
            var hedef = omuz.position + d / Mathf.Max(m, 0.0001f) * Mathf.Min(m - avucBoyu, kol);
            var g = sag ? AvatarIKGoal.RightHand : AvatarIKGoal.LeftHand;
            an.SetIKPositionWeight(g, w); an.SetIKPosition(g, hedef);
            an.SetIKHintPositionWeight(sag ? AvatarIKHint.RightElbow : AvatarIKHint.LeftElbow, w * 0.6f);
            an.SetIKHintPosition(sag ? AvatarIKHint.RightElbow : AvatarIKHint.LeftElbow, omuz.position + (sag ? sagY : -sagY) * 0.15f + Vector3.down * 0.2f);
        }

        // ---- ayak zemini (revize 3): ayak altındaki yüzey (basamak, eşik, tabure kenarı) kökün yüksekliğinden farklıysa ayak oraya oturur,
        // kalça inen ayak kadar iner. Işın seyrek (3 karede bir, ayak başına 1); düz zeminde fark 1 cm altı: IK hiç çalışmaz.
        int zeminSayac; float solFark, sagFark, solW, sagW;
        static readonly RaycastHit[] isinlar = new RaycastHit[4];

        // ayak kilidi (2026-12-21, "ayak yere tam basar"): basan ayak zeminde kaymaz; zemin IK'sının yüksekliğiyle birlikte kurulur
        readonly HumanoidAyakKilidi kilit = new();

        void AyakZemin()
        {
            float solY = 0f, sagY = 0f;
            if (cocuk != null && cocuk.profil.ayakZemin)
            {
                float kokY = transform.position.y;
                if (++zeminSayac >= 3)
                {
                    zeminSayac = 0;
                    solFark = Fark(an.GetIKPosition(AvatarIKGoal.LeftFoot), kokY);
                    sagFark = Fark(an.GetIKPosition(AvatarIKGoal.RightFoot), kokY);
                }
                float k = 1f - Mathf.Exp(-Time.deltaTime * 10f);
                solW = Mathf.Lerp(solW, Mathf.Abs(solFark) > 0.01f ? 1f : 0f, k);
                sagW = Mathf.Lerp(sagW, Mathf.Abs(sagFark) > 0.01f ? 1f : 0f, k);
                if (solW >= 0.01f || sagW >= 0.01f)
                {
                    float inis = Mathf.Min(0f, Mathf.Min(solFark * solW, sagFark * sagW)); // aşağıdaki ayağa kalça iner
                    an.bodyPosition += Vector3.up * inis;
                    solY = solFark * solW - inis; sagY = sagFark * sagW - inis;
                }
                else solW = sagW = 0f;
            }
            AyakKilit(solY, sagY);
        }

        /// Ayak hedefleri: zemin yüksekliği + kilit. Kilit kapalı ve zemin düzse ayak IK'sı hiç çalışmaz.
        void AyakKilit(float solY, float sagY)
        {
            bool acik = cocuk != null && cocuk.AyakKilitUygun;
            if (!kilit.Uygula(an, transform, solY, solW, sagY, sagW, acik, acik && cocuk.AyakYerles))
            {
                an.SetIKPositionWeight(AvatarIKGoal.LeftFoot, 0f); an.SetIKPositionWeight(AvatarIKGoal.RightFoot, 0f);
                an.SetIKRotationWeight(AvatarIKGoal.LeftFoot, 0f); an.SetIKRotationWeight(AvatarIKGoal.RightFoot, 0f);
            }
        }

        /// Ayağın altındaki yüzeyin kök yüksekliğine göre farkı (kendi gövdesi, tetikler ve serbest eşyalar sayılmaz). ±12 cm sınırlı.
        float Fark(Vector3 ayak, float kokY)
        {
            var bas = new Vector3(ayak.x, kokY + 0.3f, ayak.z);
            int n = Physics.RaycastNonAlloc(bas, Vector3.down, isinlar, 0.45f, ~0, QueryTriggerInteraction.Ignore);
            float en = float.NegativeInfinity;
            for (int i = 0; i < n; i++)
            {
                var c = isinlar[i].collider;
                if (c.attachedRigidbody != null && (!c.attachedRigidbody.isKinematic || c.transform.IsChildOf(cocuk.transform))) continue;
                if (isinlar[i].point.y > en) en = isinlar[i].point.y;
            }
            if (float.IsNegativeInfinity(en)) return 0f;
            return Mathf.Clamp(en - kokY, -0.12f, 0.12f);
        }

        // ---- ilgi bakışı (2026-12-14, canlılık): baş, Cocuk'un seyrek döngüsünün seçtiği noktaya yumuşakça döner (yalnız baş; gövde
        // ağırlığı 0: el ölçümünü bozmasın). Eşya alırken/kucakta 'bakis' (eşyaya) önceliklidir.
        Vector3 ilgiHedefP, ilgiP; float ilgiHedefW, ilgiW, ilgiHedefG, ilgiG; bool ilgiVar;

        /// Bakılacak nokta ve ağırlık (0: bakmaz; ağırlık yumuşakça iner).
        /// govde: gövdenin payı (revize 3: önce baş döner, gövde azıcık izler; 0: yalnız baş).
        public void Ilgi(Vector3 p, float w, float govde = 0f)
        {
            if (w > 0.001f) { ilgiHedefP = p; if (!ilgiVar) { ilgiP = p; ilgiVar = true; } }
            ilgiHedefW = w; ilgiHedefG = govde;
        }

        void IlgiBak()
        {
            float k = 1f - Mathf.Exp(-Time.deltaTime * 3.5f);
            ilgiW = Mathf.Lerp(ilgiW, ilgiHedefW, k);
            ilgiP = Vector3.Lerp(ilgiP, ilgiHedefP, k);
            ilgiG = Mathf.Lerp(ilgiG, ilgiHedefG, 1f - Mathf.Exp(-Time.deltaTime * 2f)); // gövde başın ardından, daha yavaş
            if (ilgiW > 0.01f) { an.SetLookAtWeight(ilgiW, ilgiG, 0.75f, 0f, 0.55f); an.SetLookAtPosition(ilgiP); }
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
                an.SetIKPositionWeight(AvatarIKGoal.LeftHand, 0f); an.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f);
                an.SetIKHintPositionWeight(AvatarIKHint.LeftElbow, 0f); an.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 0f);
                an.SetIKPositionWeight(AvatarIKGoal.LeftFoot, 0f); an.SetIKPositionWeight(AvatarIKGoal.RightFoot, 0f);
                an.SetIKRotationWeight(AvatarIKGoal.LeftFoot, 0f); an.SetIKRotationWeight(AvatarIKGoal.RightFoot, 0f);
                an.SetIKHintPositionWeight(AvatarIKHint.LeftKnee, 0f); an.SetIKHintPositionWeight(AvatarIKHint.RightKnee, 0f);
                UzanIK();
                AyakZemin();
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
                kilit.Sifirla();
            }
            else { ayakKayitli = false; AyakKilit(0f, 0f); }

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
