using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Ayak kilidi (2026-12-21, "ayak yere tam basar" — en önemli kural): basan ayak zeminde kaymaz.
    /// Animasyonun ayağı yere indiği anda (yükseklik en alttaki temas seviyesine yakın) ayağın zemindeki yeri kilitlenir; gövde
    /// ilerlese/dönse de ayak o noktada kalır. Animasyonun ayağı kalkınca kilit kısa bir geçişle bırakılır.
    /// Gövde ayağın altından çok dönerse (yerinde dönüş) ya da ayak bacağın erişiminden uzaklaşırsa ayak yerinde sürünmez:
    /// küçük bir yay çizerek kaldırılıp yeni yerine basılır (iki ayak aynı anda kalkmaz).
    /// Yükseklik animasyondan (ve zemin IK'sından) gelir; yalnız yatay yer ve gövdeye göre ayak yönü kilitlenir. Update yok:
    /// sahibi her karede bir kez çağırır (OnAnimatorIK ya da LateUpdate); birkaç vektör işlemi, ışın yok.
    /// </summary>
    public sealed class AyakKilidi
    {
        /// Temas eşiği: ayak en alttaki seviyenin bu kadar içindeyse basıyor sayılır (m).
        public float inis = 0.015f;
        /// Kalkış eşiği: animasyonun ayağı en alttan bu kadar kalkınca kilit bırakılır (m).
        public float kalkis = 0.025f;
        /// Kilitli ayak animasyonun istediği yerden bu kadar uzaklaşırsa adım atar (m).
        public float acik = 0.12f;
        /// Gövde kilitli ayağın üstünde bu kadar dönerse ayak adım atar (derece).
        public float aci = 40f;
        /// Yeniden basma adımının süresi (animasyon zamanı, sn) ve kalkış yüksekliği (m).
        public float adimSure = 0.2f, adimBoy = 0.045f;
        /// Ayak kalkarken kilidin bırakılma süresi (animasyon zamanı, sn).
        public float birakSure = 0.08f;
        /// En alttaki temas seviyesinin yukarı gevşeme hızı (m/sn; bir durumdan ötekine geçişte temas seviyesi değişebilir).
        public float gevseme = 0.03f;
        /// Kalkış sayılması için ayağın en az bu hızla yükselmesi gerekir (m/sn, animasyon zamanı): duruş pozuna geçişte biraz yüksekte
        /// kalan ayak kilitten çıkıp zeminde sürünmesin.
        public float kalkisHizi = 0.05f;
        /// Topuk/parmak geçişi: kilitli bilek bu kadar kalkmaya başlayınca (parmak yerdeyse) kilit parmağa geçer; tersi de (m).
        public float gecis = 0.004f;
        /// Yerleşme: gövde durmuşken kilitli ayak animasyonun duruş yerinden ayrıksa küçük bir adımla oraya basar (sahibi her karede verir).
        public bool yerles;
        /// Yerleşmede adım atılacak en küçük ayrılık (m).
        public float yerlesEsik = 0.006f;
        /// Parmak ucu: bilekten parmak eklemine uzaklık, ayak yönü çerçevesinde (sıfır: yalnız bilek/pati). Bilek kalkıp parmak
        /// yerdeyken (topuk kalkışı, sinsi parmak ucu yürüyüşü) parmak noktası kilitlenir; parmak önce basarsa önce o kilitlenir.
        public Vector3 parmak;

        enum Mod { Yok, Bilek, Parmak }
        Mod mod; bool adimda;
        float w, tabanB = float.NaN, tabanP = float.NaN, adimT, kilitGovdeYaw, kilitYaw, adimYaw, oncekiB, oncekiP;
        Vector3 kilitP, adimBas, birakP;
        Quaternion birakR = Quaternion.identity;
        Vector3 sonCikP; Quaternion sonCikR = Quaternion.identity; bool sonVar;

        public bool Kilitli => mod != Mod.Yok;
        /// Kilitli noktanın animasyonun istediği yerden yatay ayrılığı (son karede, m).
        public float Ayrilik { get; private set; }
        public bool Adimda => adimda;
        /// Süren adımın ilerlemesi (0–1; adımda değilse 1). Öbür ayak, bu ayak adımın yarısını geçince kalkabilir.
        public float AdimIlerleme => adimda ? Mathf.Clamp01(adimT / Mathf.Max(0.01f, adimSure)) : 1f;
        public bool Etkin => mod != Mod.Yok || adimda || w > 0.001f;

        public void Sifirla() { mod = Mod.Yok; adimda = false; w = 0f; tabanB = tabanP = float.NaN; sonVar = false; Ayrilik = 0f; }

        /// hedef/r: animasyonun (zemin IK'sı dahil) istediği bilek yeri ve ayak yönü (dünya). zeminY: zeminin yüksekliği.
        /// govdeYaw: gövdenin yatay açısı (derece). dt: animasyon zamanı (oyun zamanı × animatör hızı). acikMi: kilit kullanılabilir mi.
        /// digerAdimda: öbür ayak şu an adım atıyor (iki ayak birden kalkmasın). Sonuç: bileğin çıkış yeri/yönü; dönen: değişti mi.
        public bool Hesapla(Vector3 hedef, Quaternion r, float zeminY, float govdeYaw, float dt, bool acikMi, bool digerAdimda,
            out Vector3 cikP, out Quaternion cikR)
        {
            bool parmakVar = parmak.sqrMagnitude > 1e-8f;
            var pt = hedef + r * parmak;
            float hB = hedef.y - zeminY, hP = pt.y - zeminY;
            if (float.IsNaN(tabanB)) { tabanB = oncekiB = hB; tabanP = oncekiP = hP; }
            tabanB = Mathf.Min(hB, tabanB + gevseme * dt);
            tabanP = Mathf.Min(hP, tabanP + gevseme * dt);
            bool bilekYerde = hB < tabanB + inis, parmakYerde = parmakVar && hP < tabanP + inis;
            float yukselme = dt > 1e-5f ? kalkisHizi * dt : float.MaxValue;
            bool yukseliyor = hB - oncekiB > yukselme || (parmakVar && hP - oncekiP > yukselme);
            bool bilekYuksek = hB > tabanB + kalkis, parmakYuksek = !parmakVar || hP > tabanP + kalkis;
            float oncekiB0 = oncekiB, oncekiP0 = oncekiP;
            oncekiB = hB; oncekiP = hP;

            // ışınlanma / yeni yerleşim: kilit anında düşer
            if ((mod != Mod.Yok || adimda) && Yatay(hedef - (sonVar ? sonCikP : hedef)).sqrMagnitude > 0.25f) { mod = Mod.Yok; adimda = false; w = 0f; }
            if (!acikMi && (mod != Mod.Yok || adimda)) { BirakBasla(); mod = Mod.Yok; adimda = false; }

            if (adimda)
            {
                adimT += dt;
                float s = Mathf.Clamp01(adimT / Mathf.Max(0.01f, adimSure));
                float e = s * s * (3f - 2f * s);
                var p = Vector3.Lerp(adimBas, hedef, e);
                p.y = hedef.y + Mathf.Sin(s * Mathf.PI) * adimBoy;
                cikP = p;
                cikR = YawAyarla(r, Mathf.LerpAngle(adimYaw, Yaw(r), e));
                if (s >= 1f) { adimda = false; w = 0f; }
                return Son(cikP, cikR, true);
            }

            if (mod != Mod.Yok)
            {
                var rL = YawAyarla(r, kilitYaw);
                // kilit noktası değişir: bilek kalktı ama parmak yerde (topuk kalkışı) ya da parmak kalktı ama bilek yerde (topuk basışı)
                // (topuk kalkmaya başlar başlamaz parmak tutar: bilek çevresinde dönen ayak parmağı geriye sürümesin)
                // yeni kilit noktası bir önceki karenin çıkışından alınır (A3b ayak ölçümü, 2026-12-22): koşudan duruşa geçişin ilk
                // karesinde topuk birden kalkıp ayak öne eğilince, yeni pozdan hesaplanan parmak noktası 5-6 cm geride kalıyordu
                if (mod == Mod.Bilek && parmakYerde && hB > tabanB + gecis && hB - oncekiB0 > 0f)
                { kilitP = sonVar ? Yatay(sonCikP + sonCikR * parmak) + Vector3.up * pt.y : Cikis(rL, hedef, pt) + rL * parmak; mod = Mod.Parmak; }
                else if (mod == Mod.Parmak && bilekYerde && hP > tabanP + gecis && hP - oncekiP0 > 0f)
                { kilitP = sonVar ? new Vector3(sonCikP.x, hedef.y, sonCikP.z) : Cikis(rL, hedef, pt); mod = Mod.Bilek; }
                bool kalkti = bilekYuksek && parmakYuksek && yukseliyor;
                float donus = Mathf.Abs(Mathf.DeltaAngle(govdeYaw, kilitGovdeYaw));
                float uzak = Yatay((mod == Mod.Bilek ? hedef : pt) - kilitP).magnitude; Ayrilik = uzak;
                float yawFark = Mathf.Abs(Mathf.DeltaAngle(Yaw(r), kilitYaw));
                if (kalkti) { BirakBasla(); mod = Mod.Yok; }
                else if ((uzak > acik || donus > aci || (yerles && (uzak > yerlesEsik || yawFark > 4f))) && !digerAdimda)
                {
                    // gövde döndü ya da ayak bacaktan uzak kaldı: sürünmez, kalkıp yeni yerine basar
                    adimBas = Cikis(rL, hedef, pt); adimYaw = kilitYaw;
                    mod = Mod.Yok; adimda = true; adimT = 0f;
                    cikP = adimBas; cikR = rL;
                    return Son(cikP, cikR, true);
                }
                else
                {
                    cikP = Cikis(rL, hedef, pt); cikR = rL;
                    return Son(cikP, cikR, true);
                }
            }
            Ayrilik = 0f;

            // kilit bırakılıyor: çıkış animasyona yumuşakça döner
            Vector3 suan = hedef; Quaternion suanR = r;
            if (w > 0.001f)
            {
                w = Mathf.Max(0f, w - dt / Mathf.Max(0.01f, birakSure));
                var bp = new Vector3(birakP.x, hedef.y, birakP.z);
                suan = Vector3.Lerp(hedef, bp, w); suanR = Quaternion.Slerp(r, birakR, w);
            }

            // yeni temas: ayağın şimdiki (çıkış) yerine kilitlenir; çıkış sürekli kalır
            if (acikMi && (bilekYerde || parmakYerde))
            {
                kilitYaw = Yaw(suanR); kilitGovdeYaw = govdeYaw; w = 0f;
                if (bilekYerde) { mod = Mod.Bilek; kilitP = suan; }
                else { mod = Mod.Parmak; kilitP = suan + suanR * parmak; }
                var rL = YawAyarla(r, kilitYaw);
                cikP = Cikis(rL, hedef, pt); cikR = rL;
                return Son(cikP, cikR, true);
            }
            cikP = suan; cikR = suanR;
            return Son(cikP, cikR, w > 0.001f);
        }

        /// Kilitli moddaki bilek çıkışı (yükseklik animasyondan).
        Vector3 Cikis(Quaternion rL, Vector3 hedef, Vector3 pt)
        {
            if (mod == Mod.Parmak)
            {
                var uc = new Vector3(kilitP.x, pt.y, kilitP.z);
                var b = uc - rL * parmak; b.y = hedef.y; return b;
            }
            return new Vector3(kilitP.x, hedef.y, kilitP.z);
        }

        bool Son(Vector3 p, Quaternion r, bool d) { sonCikP = p; sonCikR = r; sonVar = true; return d; }

        void BirakBasla()
        {
            if (!sonVar) return;
            birakP = sonCikP; birakR = sonCikR; w = 1f;
        }

        /// Ayak yönünün yatay açısı (derece): ileri ekseni (dikse yukarı ekseni) yere izdüşürülür.
        static float Yaw(Quaternion q)
        {
            var f = q * Vector3.forward; f.y = 0f;
            if (f.sqrMagnitude < 0.04f) { f = q * Vector3.up; f.y = 0f; }
            return f.sqrMagnitude < 1e-8f ? 0f : Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        }

        /// r'nin eğimini koruyup yatay açısını yaw yapar.
        static Quaternion YawAyarla(Quaternion r, float yaw) => Quaternion.AngleAxis(Mathf.DeltaAngle(Yaw(r), yaw), Vector3.up) * r;

        static Vector3 Yatay(Vector3 v) { v.y = 0f; return v; }
    }

    /// <summary>
    /// Humanoid iki ayak kilidi: OnAnimatorIK içinden çağrılır (çocuk: CocukElleri; yetişkinler: AyakKilidiIK).
    /// zeminSol/zeminSag: zemin IK'sının ayağı kaldırdığı/indirdiği yükseklik (m) ve ağırlığı ile birlikte verilir.
    /// </summary>
    public sealed class HumanoidAyakKilidi
    {
        public readonly AyakKilidi sol = new(), sag = new();

        public HumanoidAyakKilidi(float olcek = 1f)
        {
            foreach (var k in new[] { sol, sag })
            {
                k.inis *= olcek; k.kalkis *= olcek; k.acik *= olcek; k.adimBoy *= olcek; k.gevseme *= olcek; k.gecis *= olcek;
            }
        }

        public void Sifirla() { sol.Sifirla(); sag.Sifirla(); }

        /// Ayak hedeflerini kurar. acik: kilit kullanılsın mı (yürüyüş, dönüş, boşta duruş). Dönen: ayak IK'sı kullanıldı mı.
        public bool Uygula(Animator an, Transform kok, float solYukari, float solZW, float sagYukari, float sagZW, bool acik, bool yerles = false)
        {
            sol.yerles = sag.yerles = yerles;
            float dt = Time.deltaTime * Mathf.Abs(an.speed);
            float zeminY = kok.position.y, yaw = kok.eulerAngles.y;
            bool a = Tek(an, AvatarIKGoal.LeftFoot, sol, sag.AdimIlerleme < 0.5f, solYukari, solZW, zeminY, yaw, dt, acik);
            bool b = Tek(an, AvatarIKGoal.RightFoot, sag, sol.AdimIlerleme < 0.5f, sagYukari, sagZW, zeminY, yaw, dt, acik);
            return a || b;
        }

        bool Tek(Animator an, AvatarIKGoal g, AyakKilidi k, bool digerAdimda, float yukari, float zw, float zeminY, float yaw, float dt, bool acik)
        {
            var p = an.GetIKPosition(g); var r = an.GetIKRotation(g);
            // parmak eklemi ayak çerçevesinde sabittir: önceki karenin son pozundan (bizim kurduğumuz hedefle) bir kez ölçülür
            int i = g == AvatarIKGoal.LeftFoot ? 0 : 1;
            if (!parmakOlcul[i] && sonKuruldu[i])
            {
                var ayak = an.GetBoneTransform(i == 0 ? HumanBodyBones.LeftFoot : HumanBodyBones.RightFoot);
                var uc = an.GetBoneTransform(i == 0 ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes);
                if (ayak != null && uc != null && (ayak.position - sonP[i]).sqrMagnitude < 0.0025f)
                {
                    k.parmak = Quaternion.Inverse(sonR[i]) * (uc.position - sonP[i]);
                    parmakOlcul[i] = true;
                }
            }
            var hedef = p + Vector3.up * yukari;
            bool degisti = k.Hesapla(hedef, r, zeminY + yukari, yaw, dt, acik, digerAdimda, out var cp, out var cr);
            if (!degisti && zw < 0.01f) { sonKuruldu[i] = false; return false; }
            var sp = degisti ? cp : hedef; var sr = degisti ? cr : r;
            an.SetIKPositionWeight(g, 1f); an.SetIKPosition(g, sp);
            an.SetIKRotationWeight(g, 1f); an.SetIKRotation(g, sr);
            sonP[i] = sp; sonR[i] = sr; sonKuruldu[i] = true;
            return true;
        }

        readonly bool[] parmakOlcul = new bool[2], sonKuruldu = new bool[2];
        readonly Vector3[] sonP = new Vector3[2];
        readonly Quaternion[] sonR = { Quaternion.identity, Quaternion.identity };
    }

    /// <summary>
    /// Yetişkin karakterlerin (anne, baba) ayak kilidi: Animator'ün nesnesinde durur, IK geçişinde ayakları kilitler.
    /// Denetleyicinin taban katmanında IK Pass açık olmalı. Yalnız karakter görünür ve sahnedeyken çalışır.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class AyakKilidiIK : MonoBehaviour
    {
        Animator an; HumanoidAyakKilidi kilit; Vector3 sonP;
        static readonly int H_Bosta = Animator.StringToHash("Bosta");
        [Tooltip("Ayak kilidi açık (kapalıyken saf animasyon)")] public bool acik = true;

        void Awake() { an = GetComponent<Animator>(); kilit = new HumanoidAyakKilidi(Mathf.Max(0.5f, transform.lossyScale.y)); }
        void OnDisable() { kilit?.Sifirla(); }

        void OnAnimatorIK(int katman)
        {
            if (an == null || katman != 0) return;
            // dururken (Bosta, yerinde) ayaklar küçük adımlarla duruş pozuna yerleşir
            var st = an.GetCurrentAnimatorStateInfo(0);
            bool yerles = st.shortNameHash == H_Bosta && !an.IsInTransition(0) && (transform.position - sonP).sqrMagnitude < 1e-8f;
            sonP = transform.position;
            kilit.Uygula(an, transform, 0f, 0f, 0f, 0f, acik, yerles);
        }
    }
}
