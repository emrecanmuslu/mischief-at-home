using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Çocuğun ayakları (2026-12-22, hareket sistemi sıfırdan). İki ayak her karede IK ile yerleştirilir (ağırlık hep 1): yere basan
    /// ayak dünyadaki yerinde ve yönünde çivili kalır, yalnız havadaki ayak yer değiştirir. Böylece ayak hiçbir koşulda yerde kaymaz
    /// ve burulmaz (hız değişimi, dönüş, ağır çekim, klipler arası geçiş).
    ///  - Planlıyken (yürüyüş, yerinde dönüş, fren): yer ve yön plandan (YuruyusPlani.Ayak). Ayağın dönüşü sıfırdan kurulur (yön + eğim).
    ///    Eğim klipten gelir, basışın evresine göre sınırlanır: bastığında topuk, kalkarken parmak kökü yerde kalır (ayak o eksende
    ///    döner, bilek yükselir). Geride kalan ayağa bacak yetişmiyorsa topuk gerektiği kadar kalkar (adımın sonu), o da yetmezse kalça iner.
    ///  - Plansızken (boşta, tepkiler, eşya alma): ayak son bastığı yerde durur. Klip ayağı kaldırırsa (zıplama, tepinme) klibi izler,
    ///    yakına iniyorsa eski izine basar. Klibin duruşu izden uzaklaşır ya da dönerse (başka harekete geçiş) ayak küçük bir adımla
    ///    yerini düzeltir (iki ayak sırayla).
    ///  - Yerinde dönüş planında klip ayağı havadaysa (zıplarken dönme) ayak klipte kalır.
    /// OnAnimatorIK içinden çağrılır (CocukElleri → Cocuk.AyakIK). Zemin ışını yok (kök yüksekliği zemindir); çöp üretmez.
    /// </summary>
    public sealed class CocukAyak
    {
        /// Bilekten parmak kökü eklemine ve topuğa yatay uzaklık; parmak kökü ekleminin yerden yüksekliği (m; modelde ölçüldü).
        const float Parmak = 0.066f, Topuk = 0.028f, ParmakY = 0.016f;
        /// Basışta topuk üstünde gelme (derece, eksi: parmak havada), kalkışta topuğun en çok kalkması, eğimin en çok değişme hızı (derece/sn).
        const float TopukEgim = -15f, EgimEnCok = 70f, EgimHizi = 600f;
        /// Bacak yetişmeyince kalçanın en çok inmesi (m).
        const float InisEnCok = 0.08f;
        /// Basan ayak geride kalırken topuk kalkmadan önce kalçanın sarkaç gibi inebileceği pay (m).
        const float Sarkac = 0.025f;
        /// Klip ayağı yerden bu kadar kaldırınca iz bırakılmaya başlar / tümüyle bırakılır (m); bırakma ve yeniden basma süresi (sn).
        const float Kalk0 = 0.02f, Kalk1 = 0.06f, IzSure = 0.08f;
        /// Klibin duruşu izden bu kadar uzaklaşınca düzeltme adımı (m, derece); havadan inen ayak bundan uzağa iniyorsa yeni iz (m).
        const float Hosgoru = 0.045f, HosgoruAci = 25f, UzakIz = 0.06f;
        const float AdimBosluk = 0.03f;

        struct Ayak
        {
            // iz: ayak düz basarken bileğin yerdeki izdüşümü (yükseklik köktür) ve ayağın yönü (kök açısı ölçüsünde derece, açıklığıyla)
            public Vector3 yer; public float yaw; public bool kayitli;
            // izin ağırlığı (1: çivili, 0: klipte/havada)
            public float w;
            // plansız adım (düzeltme ya da plandan yarım kalan salınım)
            public bool adimda, izle; public YuruyusPlani.Adim adim; public float u, sure, bosluk, sonAdim;
            // plan girdisi
            public Vector3 planYer; public float planYaw, planU, planS;
            // son kare (yeni planın başlangıcı, geçiş yumuşatma)
            public Vector3 sonYer; public float sonYaw, sonYuk, ekY; public bool gecis;
            // klip ayağının köke göre yönü (derece), planlıyken iz yönüne göre açıklığı, son uygulanan eğim ve klibe göre farkı
            public float klipYaw, disAci, egim, egimFark;
            public Quaternion sonRot, rotFark; public float rotW; public bool rotVar;
        }

        readonly Ayak[] a = new Ayak[2];
        readonly Transform[] ustBacak = new Transform[2];
        readonly Vector3[] kalcaFark = new Vector3[2];
        Animator an; Transform kok;
        Vector3 govde; bool kalcaOlculu, govdeVar, planli, klibeUy;
        float bacak = 0.34f, taban = 0.045f, inis, serbestW, planBosluk = 0.03f, zaman;

        public bool Planli => planli;

        public void Kur(Animator animator, Transform kokT)
        {
            an = animator; kok = kokT;
            ustBacak[0] = an.GetBoneTransform(HumanBodyBones.LeftUpperLeg); ustBacak[1] = an.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            var diz = an.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var bilek = an.GetBoneTransform(HumanBodyBones.LeftFoot);
            if (ustBacak[0] != null && diz != null && bilek != null)
                bacak = Vector3.Distance(ustBacak[0].position, diz.position) + Vector3.Distance(diz.position, bilek.position);
            taban = an.leftFeetBottomHeight;
        }

        /// Işınlama: izler klibin o anki duruşundan yeniden alınır.
        public void Sifirla()
        {
            planli = false; inis = 0f; serbestW = 0f; kalcaOlculu = false; govdeVar = false;
            for (int k = 0; k < 2; k++)
            {
                ref var A = ref a[k];
                A.kayitli = false; A.adimda = false; A.ekY = 0f; A.gecis = false; A.rotW = 0f; A.rotVar = false;
                A.klipYaw = 0f; A.disAci = 0f; A.egimFark = 0f; A.w = 1f;
            }
        }

        // ---------------- plan ----------------
        /// Plan karesi: ayağın düz taban yeri, kök açısı, salınım payı (basılıyken -1) ve basış payı. klibeUyar: yerinde dönüş (bacaklar
        /// alttaki klipte): klip ayağı havaya kaldırırsa ayak klibi izler.
        public void PlanGir(int k, Vector3 yer, float yaw, float u, float s, float bosluk, bool klibeUyar)
        {
            if (!planli) { planli = true; a[0].gecis = a[1].gecis = true; }
            planBosluk = bosluk; klibeUy = klibeUyar;
            ref var A = ref a[k];
            A.planYer = yer; A.planYaw = yaw; A.planU = u; A.planS = s;
        }

        /// Plan tamamlandı: ayaklar son izlerinde kalır (klibin duruşu farklıysa düzeltme adımı beklemeden başlar).
        public void PlanBitti()
        {
            if (!planli) return;
            planli = false;
            for (int k = 0; k < 2; k++)
            {
                ref var A = ref a[k];
                A.yer = A.planYer; A.yaw = A.planYaw + A.disAci; A.kayitli = true; A.adimda = false; A.gecis = true; A.sonAdim = zaman - 1f;
            }
        }

        /// Plan yarıda bırakıldı: havadaki ayak salınımını aynı eğriyle bitirir (izine iner), yerdeki olduğu yerde kalır.
        public void PlandanCik(YuruyusPlani plan, float t)
        {
            if (!planli) return;
            PlanBitti();
            for (int k = 0; k < 2; k++)
            {
                ref var A = ref a[k];
                if (A.planU < 0f || !plan.SimdikiAdim(k, t, out var ad)) continue;
                ad.yawNereden += A.disAci; ad.yawNereye += A.disAci;
                A.adimda = true; A.izle = false; A.adim = ad; A.u = A.planU; A.bosluk = planBosluk;
                A.sure = (ad.tBas - ad.tKalk) / Mathf.Max(0.05f, 1f - ad.u0);
                YuruyusPlani.Salinim(ad, A.u, out A.yer, out A.yaw);
            }
        }

        /// Ayağın şimdiki durumu (yeni planın başlangıcı). Planda ayağın yönü kök açısıdır; klibin açıklığı ayrı tutulur.
        public AyakBas Durum(int k)
        {
            ref var A = ref a[k];
            if (!A.kayitli)
            {
                var r = kok.rotation;
                A.disAci = 0f;
                return new AyakBas { yer = kok.position + r * new Vector3(k == 0 ? YuruyusPlani.Yan : -YuruyusPlani.Yan, 0f, YuruyusPlani.Geri), yaw = r.eulerAngles.y };
            }
            A.disAci = Mathf.Clamp(A.klipYaw, -20f, 20f);
            var d = new AyakBas { yer = A.sonYer, yaw = A.sonYaw - A.disAci };
            d.yer.y = kok.position.y;
            if (A.adimda)
            {
                d.havada = true; d.u = A.u; d.hedef = A.adim.nereye; d.hedefYaw = A.adim.yawNereye - A.disAci;
                YuruyusPlani.Salinim(A.adim, Mathf.Min(1f, A.u + YuruyusPlani.Dt / A.sure), out var p2, out _);
                d.hiz = (p2 - A.sonYer) / YuruyusPlani.Dt; d.hiz.y = 0f;
            }
            return d;
        }

        // ---------------- her kare (OnAnimatorIK) ----------------
        // IK hedefi bilektir (düz basışta yerden 'taban' kadar yukarıda). Ayak eğilince (derece; +: topuk kalkık) yerde kalan eksenin
        // çevresinde döner: topuk kalkarken parmak kökü eklemi (kemik yerinde kalır), parmak kalkarken topuğun yere değdiği nokta.
        // Bileğin düz duruşa göre yükselmesi ve ileri kayması:
        float EgimYuksek(float derece)
        {
            float r = derece * Mathf.Deg2Rad, c = 1f - Mathf.Cos(r);
            return derece >= 0f ? Parmak * Mathf.Sin(r) - (taban - ParmakY) * c : -Topuk * Mathf.Sin(r) - taban * c;
        }

        float EgimIleri(float derece)
        {
            float r = derece * Mathf.Deg2Rad, c = 1f - Mathf.Cos(r);
            return derece >= 0f ? Parmak * c + (taban - ParmakY) * Mathf.Sin(r) : -Topuk * c + taban * Mathf.Sin(r);
        }

        /// Geride kalan basılı ayak: bacak yetişmiyorsa topuğun kalkması gereken en küçük açı (parmak ucunda yükselen bilek kalçaya
        /// yaklaşır). İnsan adımının sonu böyledir; kalça çökmeden adım uzar.
        float GerekenEgim(Vector3 P, Vector3 F, Vector3 kalca, float kokY, float L)
        {
            var d = P - kalca;
            if (d.x * F.x + d.z * F.z >= 0f) return 0f; // ayak kalçanın önünde: topuk kaldırmak uzaklaştırır
            float lo = 0f, hi = EgimEnCok;
            if (Uzak2(P, F, kalca, kokY, lo) <= L * L) return 0f;
            if (Uzak2(P, F, kalca, kokY, hi) > L * L) return hi;
            for (int i = 0; i < 6; i++)
            {
                float m = 0.5f * (lo + hi);
                if (Uzak2(P, F, kalca, kokY, m) > L * L) lo = m; else hi = m;
            }
            return hi;
        }

        float Uzak2(Vector3 P, Vector3 F, Vector3 kalca, float kokY, float derece)
        {
            float il = EgimIleri(derece);
            float x = P.x + F.x * il - kalca.x, z = P.z + F.z * il - kalca.z, y = kokY + taban + EgimYuksek(derece) - kalca.y;
            return x * x + y * y + z * z;
        }

        /// dt: çocuğun zamanı (ağır çekimde yavaş). serbest: ayaklar klipte (tırmanma); bitince bulundukları yere basarlar.
        public void Uygula(float dt, bool serbest)
        {
            zaman += dt;
            var kokRot = kok.rotation;
            var yuzRot = kokRot * Quaternion.Euler(0f, 180f, 0f);                 // ileri = yüz yönü
            var yuzTers = Quaternion.Inverse(yuzRot);
            float kokYaw = kokRot.eulerAngles.y, kokY = kok.position.y, gercekDt = Time.deltaTime;
            serbestW = Mathf.MoveTowards(serbestW, serbest && !planli ? 1f : 0f, gercekDt / 0.12f);
            float gerek = 0f, L = bacak * 0.97f;
            for (int k = 0; k < 2; k++)
            {
                var hedef = k == 0 ? AvatarIKGoal.LeftFoot : AvatarIKGoal.RightFoot;
                var Ga = an.GetIKPosition(hedef); var Ra = an.GetIKRotation(hedef);
                ref var A = ref a[k];
                // klip ayağının köke göre yönü ve eğimi (+: topuk kalkık, parmak ucu aşağı; koşuda geride 90°'yi aşar). Yön yalnız
                // ayak yataya yakınken okunur: dik eğimde yatay izdüşüm belirsizdir (son güvenilir değer kalır).
                var f = Ra * Vector3.forward; var fy = yuzTers * f;
                if (fy.z > 0.4f) A.klipYaw = Mathf.Atan2(fy.x, fy.z) * Mathf.Rad2Deg;
                var F = yuzRot * (Quaternion.Euler(0f, A.klipYaw, 0f) * Vector3.forward);
                float egim = Mathf.Atan2(-f.y, f.x * F.x + f.z * F.z) * Mathf.Rad2Deg;
                float ham = Ga.y - kokY - taban - EgimYuksek(egim);              // klipte parmağın/topuğun yerden boşluğu
                float izW = 1f - Mathf.SmoothStep(0f, 1f, (ham - Kalk0) / (Kalk1 - Kalk0));
                var kalca = an.bodyPosition + kokRot * kalcaFark[k];
                Vector3 G; float pOut, yuk, yerde; Quaternion Rout;
                if (planli)
                {
                    var P = A.planYer;
                    float yon = A.planYaw + A.disAci;
                    var Ry = Quaternion.Euler(0f, yon + 180f, 0f);
                    var Fo = Ry * Vector3.forward;
                    float alt, ust, bos = 0f, hedefEgim;
                    if (A.planU < 0f)
                    {
                        // basılı: bastığında topuk üstünde (parmak havada), kalkmaya yakın parmak ucunda (topuk kalkık); arada düz
                        alt = TopukEgim * (1f - Mathf.SmoothStep(0f, 1f, A.planS / 0.2f));
                        ust = EgimEnCok * Mathf.SmoothStep(0f, 1f, (A.planS - 0.45f) / 0.55f);
                        hedefEgim = Mathf.Clamp(egim, alt, ust);
                        if (kalcaOlculu)
                        {
                            // kalça önce sarkaç gibi biraz iner (düz basan ayağın üstünde bacak gergin; uzaklaştıkça alçalır), yetmeyince
                            // topuk kalkar: klibin kalçası bu kısa bacaklara yüksek gelse de çocuk parmak ucunda yürümez
                            var kd = kalca; kd.y = Mathf.Min(kd.y, kokY + taban + L) - Sarkac;
                            hedefEgim = Mathf.Max(hedefEgim, GerekenEgim(P, Fo, kd, kokY, L));
                        }
                        yerde = 1f;
                    }
                    else
                    {
                        alt = TopukEgim; ust = EgimEnCok * (1f - Mathf.SmoothStep(0f, 1f, (A.planU - 0.75f) / 0.25f));
                        hedefEgim = Mathf.Clamp(egim, alt, ust);
                        bos = Mathf.Clamp(ham, planBosluk, 0.12f) * YuruyusPlani.Kalkma(A.planU); // klibin kendi kaldırışı (koşuda yüksek)
                        yerde = Mathf.SmoothStep(0f, 1f, (A.planU - 0.6f) / 0.4f);                // inmek üzere: kalça önceden hazırlanır
                        // havadayken ayağın açıklığı klibinkine yaklaşır
                        A.disAci = Mathf.MoveTowards(A.disAci, Mathf.Clamp(A.klipYaw, -12f, 12f), 90f * dt);
                    }
                    A.egim = A.gecis ? hedefEgim : Mathf.MoveTowards(A.egim, hedefEgim, EgimHizi * dt);
                    pOut = A.egim;
                    yuk = taban + EgimYuksek(pOut) + bos;
                    Rout = Ry * Quaternion.AngleAxis(pOut, Vector3.right);
                    G = P + Fo * EgimIleri(pOut);
                    A.yer = P; A.yaw = yon; A.kayitli = true;
                    A.sonYer = P; A.sonYaw = yon;
                    // yerinde dönüşte klip ayağı havaya kaldırdıysa (zıplarken dönme) ayak klipte kalır
                    A.w = klibeUy ? Mathf.MoveTowards(A.w, izW, dt / IzSure) : 1f;
                    if (A.w < 0.999f)
                    {
                        G = Vector3.Lerp(Ga, G, A.w); yuk = Mathf.Lerp(Ga.y - kokY, yuk, A.w);
                        Rout = Quaternion.Slerp(Ra, Rout, A.w); yerde *= A.w;
                    }
                }
                else
                {
                    float klipYon = kokYaw + A.klipYaw;                       // klip ayağının yönü (kök açısı ölçüsünde)
                    var Pa = Ga - F * EgimIleri(egim); Pa.y = kokY;           // klibin düz taban referansı
                    // serbestken (tırmanma) ayak, klip onu yerden kaldırana dek izinde kalır; kalkınca bitene dek kliptedir
                    float hedefW = serbestW > 0f ? (ham > Kalk0 || A.w < 0.5f ? 0f : 1f) : izW;
                    if (!A.kayitli) { A.yer = Pa; A.yaw = klipYon; A.kayitli = true; A.adimda = false; A.sonAdim = zaman; A.egimFark = 0f; A.w = hedefW; }
                    // plandan çıkış: topuğu kalkık kalan ayak klibe yumuşakça döner
                    else if (A.gecis) A.egimFark = Mathf.Clamp(A.egim - egim, -EgimEnCok, EgimEnCok);
                    if (!A.gecis)
                    {
                        A.w = Mathf.MoveTowards(A.w, hedefW, dt / IzSure);
                        // plandan yeni çıkan ayak (yükseklik farkı erirken) yerden kalkmadan izinden yatayda ayrılmaz
                        if (A.ekY < 0f) A.w = Mathf.Max(A.w, 1f - Mathf.SmoothStep(0f, 1f, (ham + A.ekY) / Kalk1));
                    }
                    float w = A.w;
                    if (w < 0.05f)
                    {
                        // ayak klipte havada (ya da serbest): uzağa iniyorsa iz oraya taşınır, yakınsa eski izine döner
                        if (serbestW > 0.5f || Yatay2(A.yer - Pa) > UzakIz * UzakIz) { A.yer = Pa; A.yaw = klipYon; }
                        A.adimda = false;
                    }
                    else if (!A.adimda && w > 0.95f && hedefW > 0.95f && !a[1 - k].adimda && zaman - A.sonAdim > 0.12f && zaman - a[1 - k].sonAdim > 0.05f)
                    {
                        // klibin duruşu izden uzaklaştı ya da döndü: küçük bir adımla düzeltir (yerde kaymaz, burulmaz)
                        float uzak = Mathf.Sqrt(Yatay2(A.yer - Pa));
                        if (uzak > Hosgoru || Mathf.Abs(Mathf.DeltaAngle(A.yaw, klipYon)) > HosgoruAci)
                        {
                            A.adimda = true; A.izle = true; A.u = 0f; A.bosluk = AdimBosluk; A.sure = Mathf.Clamp(0.16f + uzak * 0.8f, 0.18f, 0.3f);
                            A.adim = new YuruyusPlani.Adim { nereden = A.yer, nereye = Pa, yawNereden = A.yaw, yawNereye = klipYon, yawFark = Mathf.DeltaAngle(A.yaw, klipYon) };
                        }
                    }
                    var Pk = A.yer; float yawK = A.yaw, adimBos = 0f;
                    if (A.adimda)
                    {
                        A.u += dt / A.sure;
                        if (A.izle) { A.adim.nereye = Pa; A.adim.yawNereye = klipYon; A.adim.yawFark = Mathf.DeltaAngle(A.adim.yawNereden, klipYon); }
                        if (A.u >= 1f) { A.adimda = false; A.yer = A.adim.nereye; A.yaw = A.adim.yawNereye; A.sonAdim = zaman; Pk = A.yer; yawK = A.yaw; }
                        else { YuruyusPlani.Salinim(A.adim, A.u, out Pk, out yawK); adimBos = A.bosluk * YuruyusPlani.Kalkma(A.u); }
                    }
                    var P = Vector3.LerpUnclamped(Pa, Pk, w); P.y = kokY;
                    float dYaw = Mathf.DeltaAngle(klipYon, yawK) * w;          // klibin yönünden izin yönüne
                    var don = Quaternion.AngleAxis(dYaw, Vector3.up);
                    A.egimFark = Mathf.MoveTowards(A.egimFark, 0f, (A.adimda ? 400f : 120f) * dt);
                    pOut = egim + A.egimFark; A.egim = pOut;
                    yuk = Ga.y - kokY + adimBos + EgimYuksek(pOut) - EgimYuksek(egim);
                    Rout = don * (A.egimFark != 0f ? Quaternion.AngleAxis(A.egimFark, Vector3.Cross(Vector3.up, F)) * Ra : Ra);
                    G = P + don * F * EgimIleri(pOut);
                    yerde = w * (A.adimda ? 0.5f : 1f);
                    A.sonYer = P; A.sonYaw = klipYon + dYaw;
                }
                // kip değişiminde (plan ↔ plansız) yükseklik ve dönüş sıçramasın: fark kısa sürede erir
                if (A.gecis)
                {
                    A.gecis = false;
                    A.ekY = Mathf.Clamp(A.sonYuk - yuk, -0.1f, 0.1f);
                    if (A.rotVar) { A.rotFark = A.sonRot * Quaternion.Inverse(Rout); A.rotW = 1f; }
                }
                A.sonYuk = yuk + A.ekY;
                A.ekY = Mathf.MoveTowards(A.ekY, 0f, gercekDt * 0.5f);
                if (A.rotW > 0f) { Rout = Quaternion.Slerp(Quaternion.identity, A.rotFark, Mathf.SmoothStep(0f, 1f, A.rotW)) * Rout; A.rotW = Mathf.MoveTowards(A.rotW, 0f, gercekDt / 0.15f); }
                A.sonRot = Rout; A.rotVar = true;

                G.y = kokY + A.sonYuk;
                an.SetIKPositionWeight(hedef, 1f); an.SetIKPosition(hedef, G);
                an.SetIKRotationWeight(hedef, 1f); an.SetIKRotation(hedef, Rout);

                // yerdeki ayağa bacak yetişiyor mu? Yetişmiyorsa kalça iner (kalçanın yeri: gövde + geçen karede ölçülen fark)
                if (kalcaOlculu && yerde > 0.01f)
                {
                    var d = G - kalca;
                    float yatay2 = Mathf.Min(d.x * d.x + d.z * d.z, L * L * 0.85f);
                    gerek = Mathf.Max(gerek, (-d.y - Mathf.Sqrt(L * L - yatay2)) * yerde);
                }
            }
            // kalça çabuk iner, yumuşak kalkar (ani inmez: kare arası sıçrama olmasın)
            gerek = Mathf.Clamp(gerek, 0f, InisEnCok);
            inis = Mathf.Lerp(inis, gerek, 1f - Mathf.Exp(-gercekDt * (gerek > inis ? 30f : 9f)));
            if (inis > 0.0005f) an.bodyPosition += Vector3.down * inis;
            govde = an.bodyPosition; govdeVar = true;
        }

        /// Kare sonu (LateUpdate, kemikler yerleşti): kalça eklemlerinin gövdeye göre yeri (bir sonraki karenin erişim hesabı için).
        public void KareSonu()
        {
            if (!govdeVar || ustBacak[0] == null || ustBacak[1] == null) return;
            var ters = Quaternion.Inverse(kok.rotation);
            kalcaFark[0] = ters * (ustBacak[0].position - govde);
            kalcaFark[1] = ters * (ustBacak[1].position - govde);
            kalcaOlculu = true;
        }

        static float Yatay2(Vector3 v) => v.x * v.x + v.z * v.z;
    }
}
