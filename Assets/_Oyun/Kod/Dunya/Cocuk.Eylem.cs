using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Çocuğun eylemleri: tepkiler, eşya alma / taşıma / başa giyme, tırmanma, uzanma (bkz. Cocuk.cs).</summary>
    public partial class Cocuk
    {
        /// Plan adımı öncesi kısa düşünme ("şimdi ne yapsam?").
        public void Dusun()
        {
            if (animator == null || kucakta) return;
            Dur();
            Oynat(Durum("Dusun"), 0.25f, 0.5f);
        }

        /// Bir hareketi oynatır (Mixamo durum adı: Heyecan, Alkis, Sevinc, Somurt, EtrafaBak, Dusun, Egil...).
        public void Hareket(string ad, float gecis = 0.2f)
        {
            if (animator == null) { if (beden != null) beden.Zipla(0.3f); return; }
            Dur(); KollariUzat(false, 0.15f);
            Oynat(Durum(ad), gecis);
        }

        /// Görünür eylem (Bölüm 2, 2026-12-14): planın son adımını bedeniyle yapar; süresini (sn) döndürür. Bitince boşta durur.
        ///  Dans: müziğe sevinçle zıplar, alkışlar, adım atarak iki yarım tur döner (3 vuruş). Sev: hayvanın yanına çömelip okşar (eğilir, bir an kalır).
        ///  Ara: eğilip altına bakar. Öbürleri: o hareketi bir kez oynar.
        public float Eylem(string ad, Vector3 bak)
        {
            if (string.IsNullOrEmpty(ad)) return 0f;
            // "Ad:kimlik" (2026-12-27 gece denetimi): eylemin desteği/hedefi ayrı bir nesne (ör. "Yat:yatak" yatağa yatar)
            string arg = null; int ik = ad.IndexOf(':'); if (ik > 0) { arg = ad.Substring(ik + 1); ad = ad.Substring(0, ik); }
            BakDon(bak, adimli: false); // eylemlerin kendi zamanlaması var (dans, sevme, arama): hızlı dönüş
            BalonGizle();
            var c = transform.position + Vector3.up;
            switch (ad)
            {
                case "Dans":
                    {
                        Hareket("Heyecan", 0.15f);
                        int no = eylemNo; // kendi Hareket çağrıları sayacı artırır: ardından yeniden yazılır
                        Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.8f, 1f, 12f);
                        Tween.Delay(this, 0.9f, k => { if (k.eylemNo != no) return; k.Hareket("Alkis", 0.15f); k.eylemNo = no; k.Zipla(0.3f); });
                        Tween.Delay(this, 1.8f, k => { if (k.eylemNo != no) return; k.Hareket("Sevinc", 0.15f); k.eylemNo = no; k.DonAci(180f, 0.5f); });
                        Tween.Delay(this, 2.5f, k => { if (k.eylemNo != no) return; k.DonAci(180f, 0.5f); });
                        return 3.1f;
                    }
                case "Sev":
                case "Ara":
                    {
                        if (animator == null) { if (beden != null) beden.Zipla(0.2f); return 1.2f; }
                        // Egil: kalça en alçakta 0,25 (klip 9,57 sn); oraya iner, bir an kalır (okşar / altına bakar), sonra hızla kalkar
                        Dur(); KollariUzat(false, 0.1f);
                        int no = eylemNo;
                        const float boy = 9.57f, bas = 0.08f, dip = 0.25f, hizK = 1.7f;
                        animator.speed = hizK;
                        Oynat(Durum("Egil"), 0.15f, bas * boy);
                        float in_ = (dip - bas) * boy / hizK, kal = ad == "Sev" ? 1.6f : 1.1f;
                        Tween.Delay(this, in_, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 0.04f; if (ad == "Sev") Ses.Cal3B(Ses.Tur.Kedi, k.transform.position + Vector3.up * 0.3f, 0.45f, 0.8f, 8f); else Ses.Cal3B(Ses.Tur.Tepki, k.transform.position + Vector3.up * 0.5f, 0.5f, 1.2f, 9f); });
                        Tween.Delay(this, in_ + kal, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 2.2f; });
                        Tween.Delay(this, in_ + kal + 1.3f, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 1f; k.Oynat("Bosta", 0.3f); });
                        return in_ + kal + 1.4f;
                    }
                case "Uzan":
                    Uzan(bak);
                    Ses.Cal3B(Ses.Tur.Tepki, c, 0.5f, 1.2f, 9f);
                    return 1.3f;
                case "Sula":
                    return Sula(bak);
                case "Yat":
                    return Yat(bak, string.IsNullOrEmpty(arg) ? "kanepe" : arg);
                case "Ciz":
                    return Ciz(bak);
                case "Sil":
                    return AyakSil(bak);
                case "Ic":
                    return Ic();
                case "Surat":
                    return Surat(arg);
                case "Izle":
                    return Izle(arg);
                case "Kokla":
                    return Kokla();
                case "Ye":
                    return elindeki != null && string.IsNullOrEmpty(arg) ? YeElden() : Ye(bak);
                // ortak eylemler (2026-12-28, Cocuk.Ortak.cs)
                case "Uyu":
                    return Uyu(bak, arg);
                case "Esne":
                    return Esne();
                case "MinderdeZipla":
                    return MinderdeZipla(arg);
                case "Giy":
                    return Giy();
                case "Yuzdur":
                    return Yuzdur(arg);
                case "Firlat":
                    return Firlat(arg);
                case "Git":
                    return Git(arg);
                case "TvAc":
                    { float s = KumandaAc(); if (s > 0f) return s; Hareket("Sevinc", 0.15f); return 1.6f; }
                default:
                    Hareket(ad, 0.15f);
                    return 1.6f;
            }
        }

        /// "Git:kimlik" (2027-01-01, S84 "pencereye koşup cıvıltıyı dinliyor"): başarı eyleminden önce anlatılan yere koşar.
        /// Etkileşimli nesneyse önüne (~0,6 m), değilse adı tutan sahne nesnesinin (ör. odanın "Pencere"si) odaya bakan önüne.
        /// Bulamazsa ya da zaten yanındaysa yürümez. Varış süresini döndürür; zincirin sonraki adımları o yere bakarak oynar.
        float Git(string ad)
        {
            var ben = transform.position; Vector3 nokta;
            var e = Etkilesimli.Bul(ad);
            if (e != null) { nokta = e.Yaklasma(ben, 0.6f); GitYeri = e.transform.position; }
            else
            {
                var h = SahneNesnesi(ad); if (h == null) return 0f;
                var hp = h.position; hp.y = ben.y;
                var yon = ben - hp; yon = yon.sqrMagnitude < 1e-4f ? -h.forward : yon.normalized;
                nokta = hp + yon * 0.6f; GitYeri = h.position;
            }
            if ((new Vector2(nokta.x - ben.x, nokta.z - ben.z)).sqrMagnitude < 0.09f) return 0f;
            var s = Yuru(nokta, 0f, true);
            return s.isAlive ? s.durationTotal : 0.5f;
        }

        /// Son Git adımının gittiği nesnenin yeri (zincirin sonraki eylemleri oraya döner); bulunamadıysa boş.
        [System.NonSerialized] public Vector3? GitYeri;

        /// Adı verilen sahne nesnesi: önce DestekBul (etkileşimli / çarpıştırıcılı), sonra adı o sözcükle başlayan herhangi bir nesne
        /// (yalnız bölüm sonunda bir kez aranır). Büyük/küçük harf duyarsız.
        static Transform SahneNesnesi(string ad)
        {
            var t = DestekBul(ad); if (t != null) return t;
            foreach (var x in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))
                if (x.name.StartsWith(ad, System.StringComparison.OrdinalIgnoreCase)) return x;
            return null;
        }

        /// Kanepede oturup televizyon izleme (2026-12-28, Seviye 52 "kanepeye kurulup maçı izliyor": çocuk kanepenin yanında ayakta
        /// alkışlıyordu, TV kapalıydı). "Izle:tv" (varsayılan tv): kanepenin oturma yerine geri geri oturur (kanepenin önüne dönük,
        /// gövde TV'ye biraz döner), sırtı arkalıkta, başını televizyona çevirir; diz ön kenara yetişiyorsa bacakları sarkar, derin
        /// kanepede minderin üstünde öne uzanır. Üst beden klipten gelir (önce boşta, sonra TV'ye bakarak Alkis, sonra
        /// boşta izler). Avatarın kalça bükülme sınırı oturmaya yetmediği için bacaklar kemik dönüşüyle bükülür: animatör elle işletilir
        /// (enabled = false, her karede Update), kalça ve bacaklar klibin üstüne yazılır. Yalnız bu eylem sürerken (bölüm bitişi) iş
        /// yapar; yeni hareket animatörü geri açar (yatiyor). Kanepe/insansı beden yoksa yerinde alkışlar. Başarıya kadarki süreyi döndürür.
        float Izle(string ekran)
        {
            var kn = Etkilesimli.Bul("kanepe");
            var tvE = Etkilesimli.Bul(string.IsNullOrEmpty(ekran) ? "tv" : ekran);
            var an = animator;
            if (kn == null || an == null || !an.isHuman) { Hareket("Alkis", 0.15f); return 2f; }
            var kalca = an.GetBoneTransform(HumanBodyBones.Hips);
            var ulL = an.GetBoneTransform(HumanBodyBones.LeftUpperLeg); var ulR = an.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            var llL = an.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var llR = an.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            var ayL = an.GetBoneTransform(HumanBodyBones.LeftFoot); var ayR = an.GetBoneTransform(HumanBodyBones.RightFoot);
            if (kalca == null || ulL == null || ulR == null || llL == null || llR == null || ayL == null || ayR == null) { Hareket("Alkis", 0.15f); return 2f; }
            var T = kn.transform.parent != null ? kn.transform.parent : kn.transform;
            Vector3 tvP = tvE is Televizyon tv ? tv.EkranMerkezi : tvE != null ? tvE.transform.position : transform.position - transform.forward * 2f;
            var orta = kn.transform.position;
            // kanepenin önü: derinlik ekseninin çocuğun geldiği yanı (sırtlık arkada); gövde TV'ye en çok 25° döner, gerisini baş çevirir
            var derin = Vector3.ProjectOnPlane(T.forward, Vector3.up).normalized;
            var on = Vector3.Dot(transform.position - orta, derin) >= 0f ? derin : -derin;
            var tvYon = Vector3.ProjectOnPlane(tvP - orta, Vector3.up); tvYon = tvYon.sqrMagnitude < 1e-4f ? on : tvYon.normalized;
            var yuz = Vector3.RotateTowards(on, tvYon, 25f * Mathf.Deg2Rad, 0f);
            var basK = an.GetBoneTransform(HumanBodyBones.Head);
            var basYerel = basK != null ? Quaternion.Inverse(basK.rotation) * -transform.forward : Vector3.forward; // başın "önü" (kemik ekseninde; bedenin önü -forward, bkz. Yuzu)
            // oturma yüzeyi ve ön kenarı: kanepenin çarpıştırıcılarına yukarıdan ışın (içine geçmez, havada durmaz)
            var cars = T.GetComponentsInChildren<Collider>();
            float Yuzey(Vector3 p)
            {
                float y = float.NegativeInfinity; var r = new Ray(new Vector3(p.x, orta.y + 1.5f, p.z), Vector3.down);
                foreach (var c in cars) if (c.enabled && !c.isTrigger && c.Raycast(r, out var h, 3f)) y = Mathf.Max(y, h.point.y);
                return y;
            }
            float otur = Yuzey(orta); if (float.IsNegativeInfinity(otur)) otur = orta.y;
            var kenar = orta;
            for (int i = 1; i <= 25; i++) { var q = orta + on * (i * 0.025f); float y = Yuzey(q); if (float.IsNegativeInfinity(y) || y < otur - 0.06f) break; kenar = q; }
            Dur(); KollariUzat(false, 0.1f); BalonGizle(); donus.Stop();
            int no = eylemNo;
            float L1 = (llL.position - ulL.position).magnitude, kalcaUst = kalca.position.y - (ulL.position.y + ulR.position.y) * 0.5f;
            float kalcaKok = kalca.position.y - transform.position.y;
            // sırt arkalığa yaslanır: oturma yerinin arka sınırı (yüzey yükselince arkalık başlar); kalça arkalıktan bir sırt payı önde
            var arka = orta;
            for (int i = 1; i <= 30; i++) { var q = orta - on * (i * 0.02f); float y = Yuzey(q); if (float.IsNegativeInfinity(y) || y > otur + 0.07f) break; arka = q; }
            var kalcaHedef = arka + on * 0.075f;
            float dizPay = Vector3.Dot(kenar - kalcaHedef, on) - L1; // diz ön kenara yetişiyor mu (küçük çocukta derin kanepe)
            if (dizPay < 0.04f) { kalcaHedef = kenar - on * (L1 * 0.92f); dizPay = 0f; } // yetişiyorsa diz kenarda, baldır sarkar
            bool sarkar = dizPay <= 0f;
            kalcaHedef.y = otur + 0.045f + kalcaUst;
            var kokHedef = new Vector3(kalcaHedef.x, kalcaHedef.y - kalcaKok, kalcaHedef.z);
            var p0 = transform.position; var r0 = transform.rotation; var rHedef = Quaternion.LookRotation(-yuz, Vector3.up); // kökün -forward'ı bedenin önü (Yuzu)
            var sag = Vector3.Cross(Vector3.up, yuz);
            bool kok = an.applyRootMotion; an.applyRootMotion = false;
            an.enabled = false; tirmaniyor = true; yatiyor = true; // poz elle işler; bitiş tepkisi kaldırmaz, yeni hareket geri açar
            const float in_ = 0.75f, alkis = 0.85f, alkisBit = 3.4f;
            bool alkisladi = false, bostaDondu = false;
            an.CrossFadeInFixedTime(Durum("Bosta"), 0.2f, 0);
            Tween.Delay(this, in_ - 0.1f, u => { if (u.eylemNo == no) Ses.Cal3B(Ses.Tur.Birak, kokHedef + Vector3.up * 0.3f, 0.5f, 0.55f, 7f); }); // kanepeye "puf"
            Tween.Custom(this, 0f, 60f, 60f, (c, t) =>
            {
                if (c.eylemNo != no || c.animator == null) return;
                if (!alkisladi && t >= alkis)
                {
                    alkisladi = true; an.CrossFadeInFixedTime(Durum("Alkis"), 0.2f, 0);
                    Ses.Cal3B(Ses.Tur.Kikir, c.SesKonumu, 0.75f, 1.05f, 10f);
                }
                if (!bostaDondu && t >= alkisBit) { bostaDondu = true; an.CrossFadeInFixedTime(Durum("Bosta"), 0.4f, 0); }
                float v = Mathf.Clamp01(t / in_), w = v * v * (3f - 2f * v);
                var kp = Vector3.Lerp(p0, kokHedef, w); kp.y += Mathf.Sin(v * Mathf.PI) * 0.05f;
                c.transform.SetPositionAndRotation(kp, Quaternion.Slerp(r0, rHedef, Mathf.Clamp01(v * 1.6f)));
                an.Update(Time.deltaTime);
                c.transform.SetPositionAndRotation(kp, c.transform.rotation); // kök hareketi (varsa) yeri kaydırmasın
                var kh = kalcaHedef; kh.y += Mathf.Sin(v * Mathf.PI) * 0.05f;
                kalca.position = Vector3.Lerp(kalca.position, kh, w);
                // bacaklar: uyluk minderin üstünde öne (hafif dışa); diz ön kenara yetişiyorsa baldır kenardan sarkar, yetişmiyorsa
                // (derin kanepe) bacaklar minderin üstünde öne uzanır (küçük çocuk oturuşu)
                float ucY = sarkar ? 0.12f : 0.03f;
                IzleBacak(ulL, llL, (yuz * 0.97f - sag * 0.12f - Vector3.up * ucY).normalized, w);
                IzleBacak(ulR, llR, (yuz * 0.97f + sag * 0.12f - Vector3.up * ucY).normalized, w);
                var baldir = sarkar ? (Vector3.down + yuz * 0.18f).normalized : (yuz - Vector3.up * 0.1f).normalized;
                IzleBacak(llL, ayL, baldir, w); IzleBacak(llR, ayR, baldir, w);
                // baş televizyona döner (oturduktan sonra yumuşakça): klibin ve bakış IK'sının bıraktığı yerden ekranı görecek kadar
                if (basK != null)
                {
                    float bw = Mathf.Clamp01((t - in_ * 0.6f) / 0.5f); bw = bw * bw * (3f - 2f * bw);
                    var simdi = basK.rotation * basYerel; var ist = tvP - basK.position;
                    if (ist.sqrMagnitude > 1e-4f) basK.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(simdi, ist), bw) * basK.rotation;
                }
            }).OnComplete(this, c => { c.animator.applyRootMotion = kok; });
            return alkisBit - 0.4f;
        }

        /// Kemiği, çocuk kemiğine (uç) giden yön 'yon' olacak şekilde döndürür (w: klipten bu poza karışım).
        static void IzleBacak(Transform kemik, Transform uc, Vector3 yon, float w)
        {
            var simdi = uc.position - kemik.position;
            if (simdi.sqrMagnitude < 1e-6f) return;
            var hedef = Vector3.Slerp(simdi.normalized, yon, w);
            kemik.rotation = Quaternion.FromToRotation(simdi, hedef) * kemik.rotation;
        }

        /// Aynada surat yapma (2026-12-28, Seviye 51): buğulu aynaya çizilen komik yüzü görünce aynaya bakıp sırayla surat yapar
        /// (somurtur, şaşırır, kıkırdar, zıplar); "Surat:7" süre (sn, varsayılan 6). Süre boyunca döngü sürer, sonra boşta durur.
        float Surat(string arg)
        {
            float sure = 6f;
            if (!string.IsNullOrEmpty(arg)) float.TryParse(arg, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out sure);
            sure = Mathf.Max(1.5f, sure);
            string[] yuz = { "Somurt", "Kikir", "Saskin", "Heyecan" };
            Hareket(yuz[0], 0.15f);
            int no = eylemNo; // kendi Hareket çağrıları sayacı artırır: ardından yeniden yazılır
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.7f, 1.1f, 10f);
            int adim = Mathf.Max(1, Mathf.FloorToInt(sure / 1.3f));
            for (int i = 1; i < adim; i++)
            {
                int j = i;
                Tween.Delay(this, j * 1.3f, k =>
                {
                    if (k.eylemNo != no) return;
                    k.Hareket(yuz[j % yuz.Length], 0.15f); k.eylemNo = no;
                    if (j % 2 == 1) Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.6f + 0.1f * (j % 3), 1f + 0.08f * (j % 3), 10f);
                    if (j % yuz.Length == 3 && k.beden != null) k.beden.Zipla(0.12f);
                });
            }
            Tween.Delay(this, sure, k => { if (k.eylemNo == no) k.Oynat("Bosta", 0.3f); });
            return sure;
        }

        /// Kanepeye yatma (TestFlight, 2026-12-27, Seviye 34 "Saat": "uykusu geldi" deyip kanepenin yanında duruyordu): kanepenin
        /// oturma yerine tırmanır (Basamak), sonra yan yatıp kıvrılır: beden kanepenin uzun ekseni boyunca, yüzü odaya dönük, kalçadan
        /// hafif bükük (Egil klibinin bir karesi, dondurulur); kanepeye yumuşak "puf" sesi. Oturma yüksekliği kanepenin çarpıştırıcısına
        /// yukarıdan ışınla bulunur (içine geçmez). Kanepe bulunamazsa yalnız esner gibi durur. Süresini döndürür (bitiş ondan sonra).
        /// destek: kanepe (oturak yuvası) ya da başka bir yatılacak nesnenin kimliği (yatak, 2026-12-27 gece denetimi: Seviye 40
        /// "esneyerek yatağına gidiyor" deyip yatağın kenarında duruyordu). Kanepe dışındaki destekte eksenler ve orta nokta modelin
        /// çarpıştırıcı sınırından çıkar (uzun kenar boyunca yatar).
        float Yat(Vector3 bak, string destek = "kanepe", Transform destekT = null, float kivrim = 1f)
        {
            // kanepe: oturak yuvası (OturakYeri), kanepe modelinin çocuğu, oturma yüzeyinde; destekT: adla bulunan destek (Uyu, ranza)
            Transform kn = destekT != null ? destekT : Etkilesimli.Bul(destek) is Etkilesimli ke ? ke.transform : null;
            if (kn == null) { Hareket("Dusun", 0.2f); return 1.6f; }
            if (destekT != null) destek = "";
            var T = kn.transform.parent != null ? kn.transform.parent : kn.transform; // eksenler ve çarpıştırıcı kanepe modelinden
            Vector3 uzun = Vector3.ProjectOnPlane(T.right, Vector3.up).normalized, derin = Vector3.ProjectOnPlane(T.forward, Vector3.up).normalized;
            var ben = transform.position; var mrk = kn.transform.position;
            float isinY = float.PositiveInfinity;
            if (destek != "kanepe")
            {
                // yatak: kimlik çoğu zaman kök modelin kendisi ya da kenar işareti; destek modeli çarpıştırıcısı en büyük ata
                T = kn.transform; var sinir = new Bounds(); bool var_ = false;
                for (var a = kn.transform; a != null && a.parent != null; a = a.parent)
                {
                    bool bulundu = false; var b = new Bounds();
                    foreach (var c in a.GetComponentsInChildren<Collider>()) if (c.enabled && !c.isTrigger) { if (!bulundu) { b = c.bounds; bulundu = true; } else b.Encapsulate(c.bounds); }
                    if (bulundu && b.size.x * b.size.z > 0.5f) { T = a; sinir = b; var_ = true; break; }
                    if (a.parent.GetComponent<Etkilesimli>() == null && a != kn.transform) break;
                }
                if (!var_) foreach (var c in T.GetComponentsInChildren<Collider>()) if (c.enabled && !c.isTrigger) { if (!var_) { sinir = c.bounds; var_ = true; } else sinir.Encapsulate(c.bounds); }
                if (var_)
                {
                    uzun = sinir.size.x >= sinir.size.z ? Vector3.right : Vector3.forward; derin = Vector3.Cross(Vector3.up, uzun);
                    mrk = new Vector3(sinir.center.x, sinir.max.y, sinir.center.z);
                    isinY = sinir.min.y + 0.9f; // ranza: üst katın altından (alt yatağa) ışın; yatak başlığı ortada değil
                }
            }
            var on = Vector3.Dot(ben - mrk, derin) >= 0f ? derin : -derin; // oturma yeri çocuğun geldiği yanda (sırtlık arkada)
            var bas = Vector3.Dot(ben - mrk, uzun) >= 0f ? -uzun : uzun;    // baş çocuğun uzak ucunda: ayakları geldiği yanda
            // yatakta yastık varsa baş yastığa (2026-12-28, Uyu): modelin "Yastik" parçası uzun eksenin hangi ucundaysa
            Transform yastikP = destek != "kanepe" ? AltParca(T, "Yastik") : null;
            if (yastikP != null && yastikP.TryGetComponent<Renderer>(out var yr)) bas = Vector3.Dot(yr.bounds.center - mrk, uzun) >= 0f ? uzun : -uzun;
            var orta = mrk; // oturak yuvası oturma yerinin ortasında
            float oturma = float.NegativeInfinity;
            var isin = new Ray(new Vector3(orta.x, Mathf.Min(orta.y + 2f, isinY), orta.z), Vector3.down);
            foreach (var c in T.GetComponentsInChildren<Collider>())
                if (c.enabled && !c.isTrigger && c.Raycast(isin, out var h, 3f)) oturma = Mathf.Max(oturma, h.point.y);
            orta.y = float.IsNegativeInfinity(oturma) ? mrk.y : oturma;
            // yatak yüzeyi yuvası (D2_CiftYatak "Yatak": şiltenin 3 cm üstü): çarpıştırıcı yastığı da kapsadığından yüzey ondan
            if (destek != "kanepe" && kn.GetComponent<Yuva>() != null) orta.y = kn.position.y - 0.03f;
            float boy = 1.1f;
            var smr = GetComponentInChildren<SkinnedMeshRenderer>(); if (smr != null) boy = Mathf.Max(0.6f, smr.bounds.size.y);
            var tir = Tirman(orta - bas * 0.15f, orta + bas);
            float tSure = tir.isAlive ? tir.durationTotal : 0.9f;
            int no = eylemNo;
            // yan yatış: bedenin "yukarısı" başa, önü odaya; gövde ortası oturma yerinin ortasından biraz baş ucuna
            var yatR = Quaternion.LookRotation(on, bas);
            var yatP = orta - bas * (boy * (0.5f - YatBasPay)) - on * (boy * 0.03f);
            float yuzey = orta.y;
            Tween.Delay(this, tSure + 0.1f, k =>
            {
                if (k.eylemNo != no) return;
                k.tirmaniyor = true; k.yatiyor = true; // ayaklar klipten (yerde kilitlenmez); bitiş tepkisi kaldırmaz
                k.YatPozu(yatP, yatR, yuzey, no, bas, kivrim);
            });
            return tSure + 0.1f + YatSure + 1.3f;
        }

        // Yatış pozu ayarları (Humanoid kas değerleri, boştaki duruşa eklenir): kalça bükülmesi, diz, omurga, kol öne, dirsek; kalınlık:
        // en alttaki kemiğin oturma yüzeyinden yüksekliği (m, et payı); başPay: gövde ortasının yuva ortasından baş ucuna kayması (boy oranı).
        public static float YatKalca = 0.3f, YatDiz = -0.4f, YatOmurga = 0.1f, YatKol = 0.2f, YatDirsek = -0.25f, YatKalinlik = 0.06f, YatBasPay = 0.12f;
        const float YatSure = 0.8f;
        static readonly HumanBodyBones[] YatKemik =
        {
            HumanBodyBones.Hips, HumanBodyBones.Spine, HumanBodyBones.Chest, HumanBodyBones.Head, HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm,
            HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftUpperLeg,
            HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot,
        };

        static Transform AltParca(Transform kok, string ad)
        {
            foreach (var t in kok.GetComponentsInChildren<Transform>()) if (t.name == ad) return t;
            return null;
        }

        /// Kuru provada: en alttaki kemik oturma yüzeyinin YatKalinlik üstüne gelecek kadar bedeni (ve yatP'yi) dikey kaydırır.
        void YatOturt(Animator an, ref Vector3 yatP, float yuzey)
        {
            float alt = float.MaxValue;
            foreach (var b in YatKemik) { var t = an.GetBoneTransform(b); if (t != null) alt = Mathf.Min(alt, t.position.y); }
            if (alt == float.MaxValue) return;
            float dy = yuzey + YatKalinlik - alt; yatP.y += dy; transform.position = yatP;
        }

        /// Kanepede yan yatış (2026-12-27, kullanıcı: "eğilme karesi değil, düzgün uzansın"; yeni klip yok): animatör durur, Humanoid kas
        /// değerleriyle sabit bir poz kurulur (boştaki duruştan: kalça ve diz hafif bükük, sırt hafif kıvrık, kollar öne kıvrık; gövde
        /// düz yatay). Önce hedef poz bir kez kurulup en alttaki kemik ölçülür, beden oturma yüzeyine oturtulur (havada durmaz, içine
        /// geçmez); sonra 0,8 sn'de duruştan yatışa ara geçiş. Yeni hareket (YeniHareket) animatörü geri açar. Update yok.
        void YatPozu(Vector3 yatP, Quaternion yatR, float yuzey, int no, Vector3 basYon, float kivrim = 1f)
        {
            var an = animator;
            var p0 = transform.position; var r0 = transform.rotation;
            if (an == null || !an.isHuman || an.avatar == null)
            {
                Tween.Custom(this, 0f, 1f, YatSure, (c, v) => c.transform.SetPositionAndRotation(Vector3.Lerp(p0, yatP + Vector3.up * 0.1f, v), Quaternion.Slerp(r0, yatR, v)));
                return;
            }
            var hp = new HumanPoseHandler(an.avatar, an.transform);
            var bas0 = new HumanPose(); hp.GetHumanPose(ref bas0);
            an.enabled = false; // poz elle tutulur (animatör ezmesin)
            var hedef = bas0; hedef.muscles = (float[])bas0.muscles.Clone();
            void M(string ad, float ek) { int i = System.Array.IndexOf(HumanTrait.MuscleName, ad); if (i >= 0) hedef.muscles[i] = Mathf.Clamp(bas0.muscles[i] + ek, -1f, 1f); }
            foreach (var y in new[] { "Left", "Right" })
            {
                M(y + " Upper Leg Front-Back", YatKalca * kivrim); M(y + " Lower Leg Stretch", YatDiz * kivrim); // kivrim: uykuda daha kıvrık (Uyu)
                M(y + " Arm Front-Back", YatKol * kivrim); M(y + " Forearm Stretch", YatDirsek * kivrim);
            }
            M("Spine Front-Back", YatOmurga); M("Chest Front-Back", YatOmurga * 0.6f); M("Neck Nod Down-Up", 0.15f);
            // kuru prova: hedef pozda en alttaki kemiği ölç, yüzeye oturt; baş ucunda yastık/kolçak varsa beden kalçadan eğilip başı
            // onun üstüne koyar (başı yastığın içine girmez)
            transform.SetPositionAndRotation(yatP, yatR); hp.SetHumanPose(ref hedef);
            YatOturt(an, ref yatP, yuzey);
            var basK = an.GetBoneTransform(HumanBodyBones.Head); var kalca = an.GetBoneTransform(HumanBodyBones.Hips);
            if (basK != null && kalca != null)
            {
                float ust = float.NegativeInfinity; var bp = basK.position;
                foreach (var h in Physics.RaycastAll(new Ray(new Vector3(bp.x, yuzey + 1.2f, bp.z), Vector3.down), 1.4f, ~0, QueryTriggerInteraction.Ignore))
                    if (!h.transform.IsChildOf(transform) && h.point.y < yuzey + 0.45f) ust = Mathf.Max(ust, h.point.y);
                float gerek = ust + 0.085f - bp.y, L = (bp - kalca.position).magnitude;
                if (gerek > 0.01f && L > 0.1f)
                {
                    float aci = Mathf.Min(Mathf.Asin(Mathf.Clamp01(gerek / L)) * Mathf.Rad2Deg, 30f);
                    var eks = Vector3.Cross(basYon, Vector3.up).normalized; // baş yukarı kalkacak yön
                    var q = Quaternion.AngleAxis(-aci, eks);
                    if (Vector3.Dot(q * basYon, Vector3.up) < 0f) q = Quaternion.AngleAxis(aci, eks);
                    var piv = kalca.position;
                    yatP = piv + q * (yatP - piv); yatR = q * yatR;
                    transform.SetPositionAndRotation(yatP, yatR); hp.SetHumanPose(ref hedef);
                    YatOturt(an, ref yatP, yuzey);
                }
            }
            transform.SetPositionAndRotation(p0, r0); hp.SetHumanPose(ref bas0);
            var ara = bas0; ara.muscles = (float[])bas0.muscles.Clone();
            Tween.Custom(this, 0f, 1f, YatSure, (c, v) =>
            {
                if (c.eylemNo != no) return;
                float e = v * v * (3f - 2f * v);
                for (int i = 0; i < ara.muscles.Length; i++) ara.muscles[i] = Mathf.Lerp(bas0.muscles[i], hedef.muscles[i], e);
                var p = Vector3.Lerp(p0, yatP, e); p.y += Mathf.Sin(v * Mathf.PI) * 0.05f;
                c.transform.SetPositionAndRotation(p, Quaternion.Slerp(r0, yatR, e));
                hp.SetHumanPose(ref ara);
            });
            Tween.Delay(this, YatSure - 0.1f, u => { if (u.eylemNo == no) Ses.Cal3B(Ses.Tur.Birak, yatP, 0.5f, 0.55f, 7f); }); // kanepeye "puf"
            if (kucakta && elindeki != null) Tween.Delay(this, YatSure, u => { if (u.eylemNo == no) u.YatSaril(basYon); });
        }

        /// Kucaktaki eşyaya yatarken sarılır (2026-12-29, kullanıcı bulgusu S61: yatakta ayıcık çocuğun arkasında kalıyordu). Kucak
        /// ofseti ayakta duruşa göreydi; yatış pozunda kollar öne kıvrılınca eşya göğsün gerisine düşüyordu. Yatış bitince eşya iki
        /// elin arasına, göğsün önüne süzülür: dik ekseni başa doğru, yüzü dışarı (sarılmış görünür). Bir kez çalışır, Update yok.
        void YatSaril(Vector3 basYon)
        {
            var an = animator; var t = elindeki != null ? elindeki.transform : null;
            if (an == null || !an.isHuman || t == null) return;
            var gogus = an.GetBoneTransform(HumanBodyBones.UpperChest); if (gogus == null) gogus = an.GetBoneTransform(HumanBodyBones.Chest);
            var sol = an.GetBoneTransform(HumanBodyBones.LeftHand); var sag = an.GetBoneTransform(HumanBodyBones.RightHand);
            if (gogus == null || sol == null || sag == null) return;
            var eller = (sol.position + sag.position) * 0.5f;
            var dis = Vector3.ProjectOnPlane(eller - gogus.position, basYon);
            if (dis.sqrMagnitude < 0.0009f) dis = Vector3.ProjectOnPlane(-transform.forward, basYon); // yüz = kökün -z'si
            dis.Normalize();
            var sinir = CocukElleri.YerelSinir(t);
            float derinlik = sinir.size.z * t.lossyScale.z * 0.5f;
            // göğüs ile ellerin arası (baş ekseni boyunca), göğsün önünde eşyanın yarı derinliği kadar
            float basKay = Vector3.Dot(eller - gogus.position, basYon) * 0.5f;
            var merkez = gogus.position + basYon * basKay + dis * (derinlik + 0.05f);
            var hedefR = Quaternion.LookRotation(-dis, basYon); // eşyanın yüzü dışarı (ayakta kucaktaki gibi)
            var hedefP = merkez - hedefR * Vector3.Scale(sinir.center, t.lossyScale);
            var ust = t.parent; if (ust == null) return;
            Tween.LocalPosition(t, ust.InverseTransformPoint(hedefP), 0.45f, Ease.InOutSine);
            Tween.LocalRotation(t, Quaternion.Inverse(ust.rotation) * hedefR, 0.45f, Ease.InOutSine);
        }

        /// Çizim (2026-12-27 gece denetimi: Seviye 7 "Ruj" kâğıt yerde, Seviye 68 "Vantilatör" defter; çocuk varıp hiçbir şey yapmadan
        /// bölüm bitiyordu): kâğıdın başına çömelir, eli kâğıdın üstünde gidip gelir (uzanma IK'sı), her vuruşta karalama sesi ve
        /// kâğıda renkli çizgi parçacıkları; sonra kalkar. Elinde ruj varsa kırmızı, yoksa boya kalemi renkleri. Süresini döndürür.
        float Ciz(Vector3 bak)
        {
            if (animator == null) { if (beden != null) beden.Zipla(0.2f); return 1.2f; }
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            const float boy = 9.57f, bas = 0.08f, dip = 0.25f, hizK = 1.7f;
            bool masada = bak.y - transform.position.y > 0.35f; // kâğıt masadaysa ayakta çizer (çömelmez)
            float in_ = masada ? 0.25f : (dip - bas) * boy / hizK, kal = 2.4f;
            if (masada) Oynat("Bosta", 0.2f);
            else { animator.speed = hizK; Oynat(Durum("Egil"), 0.15f, bas * boy); }
            bool ruj = elindeki != null && elindeki.name.Contains("Ruj");
            Color[] renk = ruj ? new[] { new Color(0.83f, 0.16f, 0.2f) } : new[] { new Color(0.86f, 0.3f, 0.26f), new Color(0.27f, 0.52f, 0.85f), new Color(0.98f, 0.76f, 0.2f), new Color(0.35f, 0.7f, 0.36f) };
            var kagit = bak; kagit.y = Mathf.Max(bak.y, transform.position.y) + 0.03f;
            var sag = Vector3.Cross(Vector3.up, (kagit - transform.position).normalized);
            Tween.Delay(this, in_, k =>
            {
                if (k.eylemNo != no) return;
                if (k.animator != null && !masada) k.animator.speed = 0.04f;
                if (k.eller == null) return;
                k.eller.Uzan(kagit); k.uzanTw.Stop();
                k.uzanTw = Tween.Custom(k, 0f, 0.85f, 0.3f, (c, x) => c.eller.uzanAgirlik = x, Ease.OutSine);
            });
            for (int i = 0; i < 9; i++)
            {
                int n = i;
                Tween.Delay(this, in_ + 0.2f + n * 0.25f, k =>
                {
                    if (k.eylemNo != no) return;
                    var a = kagit + sag * ((n % 2 == 0 ? -1f : 1f) * 0.07f) + Vector3.ProjectOnPlane(Random.insideUnitSphere, Vector3.up) * 0.03f;
                    var b = kagit + sag * ((n % 2 == 0 ? 1f : -1f) * 0.07f) + Vector3.ProjectOnPlane(Random.insideUnitSphere, Vector3.up) * 0.03f;
                    if (k.eller != null) k.eller.Uzan(b);
                    Parcacik.Ucur(a, b, renk[n % renk.Length], 0.025f, 0.22f, 0.01f);
                    if (n % 2 == 0) Ses.Cal3B(Ses.Tur.Cizim, kagit, 0.45f, 1f + n * 0.02f, 8f);
                });
            }
            Tween.Delay(this, in_ + kal, k =>
            {
                if (k.eylemNo != no) return;
                k.UzanmaBirak();
                if (k.animator != null && !masada) k.animator.speed = 2.2f;
                Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.6f, 1.05f, 10f);
            });
            float kalk = masada ? 0.4f : 1.3f;
            Tween.Delay(this, in_ + kal + kalk, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 1f; k.Oynat("Bosta", 0.3f); });
            return in_ + kal + kalk + 0.1f;
        }

        /// Paspasta ayak silme (2026-12-27 gece denetimi, Seviye 9 "Çamur": "ayaklarını silecek" deyip paspasın yanında hiçbir şey
        /// yapmadan bitiyordu): paspasın üstünde üç kez tepinir (Zipla klibi: ayak yerde kaymaz, havaya kalkıp iner), her inişte
        /// paspastan toz/çamur kırıntısı ve paspas sesi. Süresini döndürür.
        float AyakSil(Vector3 bak)
        {
            // paspasın üstüne durumun yaklaşma payı (0,1 m) getirir; burada yürünmez (yeni yürüyüş eylem sayacını keser)
            Dur(); KollariUzat(false, 0.1f);
            const float yol = 0f; int no = eylemNo;
            for (int i = 0; i < 3; i++)
            {
                float t = yol + 0.15f + i * 0.75f;
                Tween.Delay(this, t, k => { if (k.eylemNo != no) return; k.Zipla(0.15f); k.eylemNo = no; });
                Tween.Delay(this, t + 0.42f, k =>
                {
                    if (k.eylemNo != no) return;
                    var ayak = k.transform.position + Vector3.up * 0.03f;
                    Parcacik.Sac(ayak, new Color(0.48f, 0.36f, 0.25f), 7, 0.35f);
                    Ses.Cal3B(Ses.Tur.Birak, ayak, 0.5f, 0.75f, 7f);
                });
            }
            Tween.Delay(this, yol + 2.45f, k => { if (k.eylemNo != no) return; k.Oynat("Bosta", 0.25f); Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.6f, 1f, 10f); });
            return yol + 2.9f;
        }

        /// İçme (2026-12-27 gece denetimi: süt/limonata kupasını alıp "yudumluyor" denirken yalnız sevinip bitiyordu): elindeki kabı
        /// ağzına götürür (uzanma IK'sı ağzın önüne), kabı kendine doğru eğer, üç yudum sesi; sonra kabı indirip sevinir. Elinde bir şey
        /// yoksa yalnız sevinir. Süresini döndürür.
        float Ic()
        {
            var kap = elindeki != null ? elindeki.transform : null;
            if (kap == null || animator == null) { Hareket("Sevinc", 0.15f); return 1.6f; }
            Dur(); Oynat("Bosta", 0.2f);
            int no = eylemNo;
            elEsya = null; // dik tutma düzeltmesi içerken kabı geri doğrultmasın
            var basK = animator.GetBoneTransform(HumanBodyBones.Head);
            var ilkR = kap.localRotation; var ilkP = kap.localPosition;
            Tween.Delay(this, 0.15f, k =>
            {
                if (k.eylemNo != no || k.eller == null) return;
                var bk = basK != null ? basK.position : k.transform.position + Vector3.up * 0.95f;
                var yuz = Vector3.ProjectOnPlane(-k.transform.forward, Vector3.up).normalized; // yüz = kökün -z'si
                k.eller.Uzan(bk + yuz * 0.16f - Vector3.up * 0.1f); k.uzanTw.Stop();
                k.uzanTw = Tween.Custom(k, 0f, 1f, 0.5f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine);
            });
            Tween.Delay(this, 0.6f, k =>
            {
                if (k.eylemNo != no || kap == null) return;
                var yuz = Vector3.ProjectOnPlane(-k.transform.forward, Vector3.up).normalized; // yüz = kökün -z'si
                var eksen = Vector3.Cross(Vector3.up, yuz);
                var hedefW = Quaternion.AngleAxis(-50f, eksen) * kap.rotation;
                var hedefL = Quaternion.Inverse(kap.parent.rotation) * hedefW; var basL = kap.localRotation;
                Tween.Custom(k, 0f, 1f, 0.4f, (c, v) => { if (kap != null) kap.localRotation = Quaternion.Slerp(basL, hedefL, v); }, Ease.InOutSine);
            });
            for (int i = 0; i < 3; i++)
                Tween.Delay(this, 1.0f + i * 0.4f, k => { if (k.eylemNo == no) Ses.Cal3B(Ses.Tur.Sur, k.SesKonumu, 0.35f, 0.55f, 6f); });
            Tween.Delay(this, 2.3f, k =>
            {
                if (k.eylemNo != no) return;
                if (kap != null) { var basL = kap.localRotation; var basP = kap.localPosition; Tween.Custom(k, 0f, 1f, 0.35f, (c, v) => { if (kap == null) return; kap.localRotation = Quaternion.Slerp(basL, ilkR, v); kap.localPosition = Vector3.Lerp(basP, ilkP, v); }, Ease.InOutSine); }
                k.UzanmaBirak();
                Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.6f, 1f, 10f);
            });
            return 2.8f;
        }

        /// Koku aldı (2026-12-28, Seviye 54 "kurabiye kokusunu duyar duymaz koşsun"): durur, burnu havaya kalkar, üç kısa koklama
        /// (baş hafifçe seğirir, burun soluğu), sonra kıkırdayıp heyecanlanır; ardından yola çıkılır. Baş eğimi LateUpdate'te
        /// animatörün üstüne eklenir (yalnız koklarken iş yapar). Yola çıkışa kadarki süreyi döndürür.
        float Kokla()
        {
            if (yatiyor) return 0.3f;
            Dur(); KollariUzat(false, 0.2f);
            if (animator != null) Oynat("Bosta", 0.2f); else if (beden != null) beden.Zipla(0.15f);
            koklaUzun = koklaSure = 1.15f;
            // bakış havaya (ilgi bakışı tepsiye/yere çekmesin): canlılık döngüsü bu sürede bakışı ezmez
            if (eller != null && bas != null)
            {
                var yuz = Vector3.ProjectOnPlane(-transform.forward, Vector3.up).normalized;
                eller.Ilgi(bas.position + yuz * 1f + Vector3.up * 0.4f, 0.9f, 0.1f); yolBakis = 1.2f;
            }
            int no = eylemNo;
            for (int i = 0; i < 3; i++)
                Tween.Delay(this, 0.3f + i * 0.2f, k => { if (k.eylemNo == no) Ses.Cal3B(Ses.Tur.Sur, k.SesKonumu, 0.22f, 1.7f, 4f); });
            Tween.Delay(this, 1.0f, k =>
            {
                if (k.eylemNo != no) return;
                Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.85f, 1.05f, 12f);
                if (k.animator != null) k.Oynat("Heyecan", 0.15f);
            });
            return 1.45f;
        }

        float koklaSure, koklaUzun;

        /// Koklama başı: burun yukarı (gövdenin yan ekseni çevresinde; görsel ön = kökün -z'si), üç küçük koklama seğirmesi.
        void KoklaBasi()
        {
            koklaSure -= Time.deltaTime;
            float t = koklaUzun - koklaSure, guc = Mathf.Clamp01(t / 0.25f) * Mathf.Clamp01(koklaSure / 0.3f);
            float u = Mathf.Clamp01((t - 0.28f) / 0.62f);
            float aci = (12f + Mathf.Abs(Mathf.Sin(u * Mathf.PI * 3f)) * 7f) * guc;
            var ek = Vector3.Cross(-transform.forward, transform.up);
            if (boyun != null && boyun != bas) { boyun.rotation = Quaternion.AngleAxis(aci * 0.4f, ek) * boyun.rotation; aci *= 0.6f; }
            bas.rotation = Quaternion.AngleAxis(aci, ek) * bas.rotation;
        }

        static readonly Color KurabiyeRengi = new(0.76f, 0.52f, 0.28f);

        /// Kurabiye yer (2026-12-28, Seviye 54): yerdeki tepsiye eğilip kapar (Sev/Ara gibi Egil klibi, hızlı), masadaki tepsiye
        /// eliyle uzanır; doğrulunca ağzına götürür, iki çıtır ısırık (kırıntılar ağzından dökülür), sonra kıkırdar. Başarı ilk
        /// ısırıkta gelir (bölüm bitişinin sevinci çiğnemenin ardından oynar); o ana kadarki süreyi döndürür.
        float Ye(Vector3 bak)
        {
            if (animator == null) { Hareket("Sevinc", 0.15f); return 1.2f; }
            Dur(); KollariUzat(false, 0.1f);
            int no = eylemNo;
            var basK = animator.GetBoneTransform(HumanBodyBones.Head);
            float isir;
            if (bak.y - transform.position.y < 0.45f)
            {
                const float klip = 9.57f, ilk = 0.08f, dip = 0.25f, hizK = 2.6f;
                animator.speed = hizK;
                Oynat(Durum("Egil"), 0.12f, ilk * klip);
                float in_ = (dip - ilk) * klip / hizK;
                Tween.Delay(this, in_, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 0.05f; Ses.Cal3B(Ses.Tur.Tik, bak + Vector3.up * 0.05f, 0.4f, 0.8f, 6f); });
                Tween.Delay(this, in_ + 0.25f, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 3f; });
                Tween.Delay(this, in_ + 0.95f, k => { if (k.eylemNo != no) return; if (k.animator != null) k.animator.speed = 1f; k.Oynat("Bosta", 0.25f); });
                isir = in_ + 1.05f;
            }
            else
            {
                Oynat("Bosta", 0.2f);
                eller.Uzan(bak + Vector3.up * 0.04f); uzanTw.Stop();
                uzanTw = Tween.Custom(this, 0f, 1f, 0.35f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine);
                Tween.Delay(this, 0.4f, k => { if (k.eylemNo == no) Ses.Cal3B(Ses.Tur.Tik, bak + Vector3.up * 0.05f, 0.4f, 0.8f, 6f); });
                isir = 0.85f;
            }
            // kurabiyeyi ağzına götürür (el IK), sonra iki ısırık
            Tween.Delay(this, isir - 0.35f, k =>
            {
                if (k.eylemNo != no || k.eller == null) return;
                var yuz = Vector3.ProjectOnPlane(-k.transform.forward, Vector3.up).normalized;
                var bk = basK != null ? basK.position : k.transform.position + Vector3.up * 0.95f;
                k.eller.Uzan(bk + yuz * 0.14f - Vector3.up * 0.08f); k.uzanTw.Stop();
                k.uzanTw = Tween.Custom(k, k.eller.uzanAgirlik, 1f, 0.3f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine);
            });
            for (int i = 0; i < 2; i++)
            {
                float g = i == 0 ? 1f : 0.7f;
                Tween.Delay(this, isir + i * 0.38f, k =>
                {
                    if (k.eylemNo != no) return;
                    var yuz = Vector3.ProjectOnPlane(-k.transform.forward, Vector3.up).normalized;
                    var agiz = (basK != null ? basK.position : k.transform.position + Vector3.up * 0.95f) + yuz * 0.1f - Vector3.up * 0.06f;
                    Ses.Cal3B(Ses.Tur.Tik, agiz, 0.55f * g, 0.65f + g * 0.1f, 6f); // çıtır ısırık
                    Parcacik.Tutam(agiz, KurabiyeRengi, Mathf.RoundToInt(6 * g), 0.15f, 0.12f, 0.022f, 0.6f);
                });
            }
            Tween.Delay(this, isir + 0.75f, k => { if (k.eylemNo != no) return; k.UzanmaBirak(); Ses.Cal3B(Ses.Tur.Kikir, k.SesKonumu, 0.6f, 1.1f, 10f); });
            return isir + 0.1f;
        }

        static readonly Color SulamaSuyu = new(0.52f, 0.70f, 0.82f);

        /// Sulama (TestFlight, 2026-12-27, Seviye 31 "Sulama Kabı": çiçeğe varınca hiçbir şey yapmadan bölüm bitiyordu): elindeki kapla
        /// hedefin üstüne uzanır, kabı emziği aşağı gelecek yönde eğer, emzikten hedefe su damlaları akar (şırıltı hedeften, 3B),
        /// sonra kabı doğrultup boşta durur. Elinde kap yoksa (yer tutucu) yalnız uzanır. Süresini döndürür (başarı ondan sonra gelir).
        float Sula(Vector3 bak)
        {
            var hedefUst = bak + Vector3.up * 0.38f;
            Uzan(hedefUst);
            int no = eylemNo;
            var kap = elindeki != null ? elindeki.transform : null;
            var uc = kap != null ? kap.Find("Suzgec") : null;
            var ilk = kap != null ? kap.localRotation : Quaternion.identity;
            var tut = kap != null ? kap.Find("Tutamak") : null;
            var ilkP = kap != null ? kap.localPosition : Vector3.zero;
            if (kap != null && uc != null)
            {
                // emzik aşağı: tutamaktan süzgece giden yön 45° aşağı döner; kap avuçtaki tutamak noktası çevresinde eğilir (elden kopmaz)
                Tween.Delay(this, 0.35f, k =>
                {
                    if (k.eylemNo != no || kap == null) return;
                    var ust = kap.parent; var p0 = tut != null ? tut.position : kap.position;
                    var yon = uc.position - p0; var asagi = Vector3.RotateTowards(yon, Vector3.down, 45f * Mathf.Deg2Rad, 0f);
                    var hedefR = Quaternion.Inverse(ust.rotation) * (Quaternion.FromToRotation(yon, asagi) * kap.rotation);
                    var basR = kap.localRotation; var basP = kap.localPosition;
                    Tween.Custom(k, 0f, 1f, 0.45f, (c, v) => c.KabiEg(kap, tut, basR, basP, hedefR, v), Ease.InOutSine);
                });
            }
            else if (kap != null)
            {
                // emziksiz kap (kova, bardak; 2026-12-27 gece denetimi): kabı hedefe doğru 70° eğer, su kabın ağzından akar
                elEsya = null; // dik tutma düzeltmesi eğilen kabı geri doğrultmasın
                Tween.Delay(this, 0.35f, k =>
                {
                    if (k.eylemNo != no || kap == null) return;
                    var yon = Vector3.ProjectOnPlane(hedefUst - kap.position, Vector3.up); if (yon.sqrMagnitude < 1e-4f) yon = -k.transform.forward;
                    var eksen = Vector3.Cross(Vector3.up, yon.normalized);
                    var hedefR = Quaternion.Inverse(kap.parent.rotation) * (Quaternion.AngleAxis(70f, eksen) * kap.rotation);
                    var basR = kap.localRotation;
                    Tween.Custom(k, 0f, 1f, 0.45f, (c, v) => { if (kap != null) kap.localRotation = Quaternion.Slerp(basR, hedefR, v); }, Ease.InOutSine);
                });
            }
            for (int i = 0; i < 34; i++)
            {
                int n = i;
                Tween.Delay(this, 0.8f + n * 0.05f, k =>
                {
                    if (k.eylemNo != no) return;
                    var a = uc != null ? uc.position : kap != null ? KapAgzi(kap) : k.SesKonumu;
                    var b = hedefUst + new Vector3(Random.Range(-0.04f, 0.04f), -0.28f, Random.Range(-0.04f, 0.04f));
                    Parcacik.Ucur(a, b, n % 2 == 0 ? SulamaSuyu : SulamaSuyu * 1.12f, 0.03f, 0.3f, 0.02f);
                    if (n % 6 == 0) Ses.Cal3B(Ses.Tur.Sur, b, 0.45f, 1.7f + n * 0.01f, 8f);
                });
            }
            Tween.Delay(this, 2.55f, k =>
            {
                if (k.eylemNo != no) return;
                if (kap == null) return;
                var basR = kap.localRotation; var basP = kap.localPosition;
                Tween.Custom(k, 0f, 1f, 0.35f, (c, v) => { if (kap == null) return; kap.localRotation = Quaternion.Slerp(basR, ilk, v); kap.localPosition = Vector3.Lerp(basP, ilkP, v); }, Ease.InOutSine);
                k.UzanmaBirak(); k.Oynat("Bosta", 0.3f);
            });
            return 2.95f;
        }

        /// Emziksiz kabın ağzı: görünür sınırının üst ortası (eğikken de en üst nokta yakını).
        static Vector3 KapAgzi(Transform kap)
        {
            bool var_ = false; var b = new Bounds(kap.position, Vector3.zero);
            foreach (var r in kap.GetComponentsInChildren<Renderer>()) if (r.enabled) { if (!var_) { b = r.bounds; var_ = true; } else b.Encapsulate(r.bounds); }
            return new Vector3(b.center.x, b.max.y, b.center.z);
        }

        /// Elindeki kabı v oranında hedef açıya döndürür; tutamak noktası ebeveyne göre yerinde kalır (dönme ekseni avuç).
        void KabiEg(Transform kap, Transform tut, Quaternion basR, Vector3 basP, Quaternion hedefR, float v)
        {
            if (kap == null) return;
            var ust = kap.parent;
            kap.localRotation = basR; kap.localPosition = basP;
            var sabit = tut != null ? ust.InverseTransformPoint(tut.position) : basP;
            kap.localRotation = Quaternion.Slerp(basR, hedefR, v);
            if (tut != null) kap.localPosition += sabit - ust.InverseTransformPoint(tut.position);
        }

        /// Planı bozuldu (oyuncu engelledi): "?" balonu ve tepki. uzgun: hedefi elinden alındı (somurtur, bazen kısacık ağlar);
        /// verildi: eline bir şey geçti (heyecanlanır); yoksa başını iki yana sallar ("ıh-ıh"). Sonraki plan bu tepkiyi keser.
        public void Bozuldu(bool uzgun, bool verildi)
        {
            Dur(); KollariUzat(false, 0.2f);
            BalonIcerik(simge: false, unlemVar: false, soruVar: true, sayacVar: false);
            if (!balon.gameObject.activeSelf) BalonAc(); else Tween.PunchScale(balon, balonOlcek * 0.25f, 0.4f, 8, useUnscaledTime: true);
            var sk = SesKonumu;
            if (animator == null) { beden.Zipla(0.3f); Ses.Cal3B(Ses.Tur.Sasir, sk, 0.8f, 1f, 10f); return; }
            if (verildi) { Oynat("Heyecan", 0.15f); Ses.Cal3B(Ses.Tur.Kikir, sk, 0.8f, 1f, 12f); return; }
            if (uzgun)
            {
                // kısa ve sevimli: ağlama nadir (üçte bir), sonraki plan 1,4 sn'de keser
                if (Random.value < 0.33f) Oynat(Durum("Agla"), 0.2f, 0.6f); else Oynat("Somurt", 0.2f);
                Ses.Cal3B(Ses.Tur.CocukRet, sk, 0.7f, 0.98f, 10f);
                return;
            }
            // "hayır": boşta duruşta baş iki yana döner (2026-12-26: KafaSalla klibi başı öne eğip yana yatırıyordu, onay gibi görünüyordu)
            Oynat(H_Bosta, 0.15f);
            BasSalla();
            Ses.Cal3B(Ses.Tur.CocukRet, sk, 0.8f, 1f, 10f);
        }

        /// Sevdiği eşya verildi: heyecanla zıplar gibi sevinir (kıkırdar).
        public void Heyecanlan()
        {
            Dur(); KollariUzat(false, 0.15f);
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.85f, 1f, 12f);
            if (animator != null) Oynat("Heyecan", 0.15f); else beden.Zipla(0.4f);
        }

        /// Bölüm kazanıldı, çocuk mutlu: sevinç (kucağında eşya varsa sarılıp kıkırdar).
        public void Sevin()
        {
            if (yatiyor) { Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.35f, 0.8f, 8f); return; } // uykusunda tatlı bir kıkırtı
            if (kucakta || animator == null) { Kikir(); return; }
            Dur(); KollariUzat(false, 0.2f);
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.9f, 1f, 12f);
            Oynat("Sevinc", 0.2f);
        }

        /// Yaramazlık oldu (kaza): alkışlar, heyecanla sallanır ya da kıkırdar (art arda aynısı değil).
        int sonKutlama = -1;
        public void Kutla()
        {
            if (kucakta || animator == null) { Kikir(); return; }
            int i = Random.Range(0, 2); if (i >= sonKutlama && sonKutlama >= 0) i++; if (i > 2) i = 0;
            sonKutlama = i;
            if (i == 2) { Kikir(); return; }
            Dur(); KollariUzat(false, 0.2f);
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.9f, 1f, 12f);
            Oynat(i == 0 ? "Alkis" : "Heyecan", 0.15f);
        }

        /// Sevinç/kaza zıplaması.
        public void Zipla(float boy = 0.5f)
        {
            Ses.Cal3B(Ses.Tur.Zipla, transform.position, 0.55f, 0.95f, 12f); // eğlenceli "boing" (kedi ve hoplayan eşya da kullanır)
            if (animator != null) { KollariUzat(false, 0.12f); Oynat("Zipla", 0.1f); return; }
            if (beden != null) beden.Zipla(boy);
        }

        // ---------------- elinde ----------------
        /// Eline bir şey alır (görsel; fizik yok).
        public void Tut(GameObject prefab)
        {
            ElindekiniAt(hemen: true);
            if (prefab == null) return;
            var ust = el != null ? el : transform;
            elindeki = Instantiate(prefab, ust, false);
            elindeki.transform.localPosition = tutmaVar ? tutmaKonum : Vector3.zero;
            elindeki.transform.localRotation = tutmaVar ? tutmaAci : Quaternion.identity;
            // eşyanın tutamak noktası (varsa) avuca oturur: sap yumruğun ortasından geçer
            var tutamak = elindeki.transform.Find("Tutamak");
            if (tutmaVar && tutamak != null) elindeki.transform.position += ust.TransformPoint(tutmaKonum) - tutamak.position;
            TutmaPozu(true);
            // kemik ölçeği ne olursa olsun gerçek boyunda kalsın
            var s = ust.lossyScale; elindeki.transform.localScale = new Vector3(1f / s.x, 1f / s.y, 1f / s.z);
            foreach (var c in elindeki.GetComponentsInChildren<Collider>()) c.enabled = false;
            if (!gorunur) Gizle(elindeki);
        }

        /// Dünyadaki bir eşyayı alır (2026-12-13): fiziği kapanır; küçükse eline (tutma pozu), büyükse (ayı) kollarını uzatıp göğsüne kucaklar.
        bool kucakta; Sequence alma; static int yerdenSira;
        [Tooltip("Kucaktaki eşyanın ortasının kökten yüksekliği (Box Idle el hizası)")] public float kucakBoyu = 0.52f;

        /// Dünyadaki bir eşyayı gerçekten alır (kullanıcı isteği 2026-12-13, her eşyada aynı mekanik).
        /// Gövde hareketi hazır Mixamo kliplerinden gelir; IK (CocukElleri) yalnız elleri o eşyanın kendi tutuş noktalarına oturtur:
        ///  - büyük eşya (Kucak: ayı, yastık): "AlIkiEl" (Picking Up) → kavrar → "Kucak" (Box Idle), eller eşyanın sırtını sarar;
        ///  - küçük eşya yerde: "Incele" (Lifting) → sağ elle alır, kaldırıp bakar; masada/yüksekte: "AlTekEl" (Picking Up Object).
        /// Klip, en alçak anı (kavrama) tam zamanında gelecek hızda çalar; eller o ana doğru IK ile eşyaya yapışır.
        /// Bitince 'bitti' çağrılır. Yer tutucu bedende (Animator yok) eşya doğrudan önüne kalkar.
        public void Al(SurukleEsya e, System.Action bitti = null, bool saril = true)
        {
            ElindekiniAt(hemen: true);
            PlanDurumu(out var q); // yürürken/dönerken çağrılırsa yaklaşma şimdiki hız ve adımdan sürer
            HareketKes(); YeniHareket(); KolAgirlik(0f);
            alma.Stop();
            var t = e.transform;
            if (t.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            e.Vurgu(false);
            var sinir = CocukElleri.YerelSinir(t);
            var merkez = t.TransformPoint(sinir.center);
            var yon = merkez - transform.position; yon.y = 0; yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : -transform.forward;
            bool buyuk = e.Tutus == SurukleEsya.TutusTuru.Kucak;
            kucakta = buyuk;
            elindeki = e.gameObject;
            elEsya = null;
            if (e.TryGetComponent<B5_FenerIsigi>(out var fenerIsigi)) fenerIsigi.Duzelt(); // ışığa çevrilmiş huzme gövdenin önüne döner
            var ik = animator != null ? eller : null;
            if (ik != null) ik.Hedefle(t, buyuk ? CocukElleri.Tur.Kucak : CocukElleri.Tur.TekEl, yon); // ağırlıklar 0: henüz etkisiz

            // 1) eşyaya döner ve kollarının yetişeceği yere (eşyanın dibine) yürür: tek plan (dönüş adımları ve yaklaşma adımı; ayak kaymaz)
            float derin = ik != null ? ik.YariBoy(yon) : 0.1f;
            var duzMerkez = new Vector3(merkez.x, transform.position.y, merkez.z);
            var durak = duzMerkez - yon * (derin + (buyuk ? 0.12f : 0.1f)); // küçük eşyada klibin eli ayağın hemen önüne iner
            durak = YolBulucu.Kirp(transform.position, durak); // eşya mobilyanın içinde/üstündeyse adım mobilyanın kenarında biter (iç içe geçme yok)
            float adim = Vector3.Distance(transform.position, durak);
            float yaklasma = Yaklas(q, durak, yon, adim);
            Oynat("Bosta", 0.15f);
            alma = Sequence.Create();
            if (yaklasma > 0f) alma.ChainDelay(yaklasma);

            // 2) alma klibi: en alçak an (kavrama) 'uzanma' sn sonra gelir
            float yer = merkez.y - transform.position.y;
            // yerdeki küçük eşya: bir "Lifting" (kaldırıp bakar), bir "Picking Up" (eğilip alır) — süs çeşitliliği (2026-12-14)
            string klip = buyuk ? "AlIkiEl" : (yer > 0.35f ? "AlTekEl" : (yerdenSira++ % 2 == 0 ? "Incele" : "Egil"));
            bool egil = klip == "Egil";
            float boy = buyuk || egil ? 9.57f : klip == "AlTekEl" ? 3.43f : 7.2f;      // klip süreleri (Mixamo)
            float dip = buyuk || egil ? 0.25f : klip == "AlTekEl" ? 0.8f : 0.2f;        // ellerin en alçak olduğu an (normalleştirilmiş; Egil: kalça en alçakta 0,25)
            float bas = buyuk || egil ? 0.08f : klip == "AlTekEl" ? 0.45f : 0.05f;      // klibin başından atlanan bekleme
            const float uzanma = 0.85f;
            float hizK = (dip - bas) * boy / uzanma;
            if (ik != null)
            {
                alma.ChainCallback(this, c =>
                {
                    c.eller.Hedefle(t, buyuk ? CocukElleri.Tur.Kucak : CocukElleri.Tur.TekEl, yon);
                    c.animator.speed = hizK;
                    c.Oynat(Durum(klip), 0.15f * hizK, bas * boy);
                });
                // kliple birlikte eğilir; son yarıda eller eşyaya yapışır (küçük eşya yerdeyse biraz da çömelir: klibin eli yere tam inmez)
                float cok = buyuk ? 0f : Mathf.Clamp(0.12f - yer, 0f, 0.07f);
                alma.Chain(Tween.Custom(this, 0f, 1f, uzanma, (c, x) =>
                {
                    float w = Mathf.InverseLerp(0.45f, 1f, x);
                    c.eller.agirlik = w * w * (3f - 2f * w); c.eller.bakis = Mathf.Min(1f, x * 1.5f) * 0.8f; c.eller.cokme = cok * Mathf.SmoothStep(0, 1, x);
                }));
            }
            else alma.ChainDelay(0.3f);

            // 3) kavra: fizik kapanır; büyük eşya göğse, küçük eşya sağ ele bağlanır (klibin eli artık eşyayı taşır)
            alma.ChainCallback(this, c =>
            {
                foreach (var col in e.GetComponentsInChildren<Collider>()) col.enabled = false;
                Ses.Cal3B(Ses.Tur.Sur, t.position, 0.7f);
                Transform ust = null;
                // büyük eşya çocuğun köküne bağlanır (eğik göğüs kemiğine bağlansa doğrulurken savrulur);
                // küçük eşya sağ elin tutma soketine (avuç) bağlanır ve hızla avuca oturur
                if (!buyuk) ust = c.el != null ? c.el : (c.animator != null ? c.animator.GetBoneTransform(HumanBodyBones.RightHand) : null);
                if (ust == null) ust = c.transform;
                var olcek = t.lossyScale; t.SetParent(ust, true);
                var us = ust.lossyScale; t.localScale = new Vector3(olcek.x / us.x, olcek.y / us.y, olcek.z / us.z);
                if (!c.gorunur) c.Gizle(t.gameObject);
                if (!buyuk && ust == c.el)
                {
                    var hedefP = c.tutmaVar ? c.tutmaKonum : Vector3.zero;
                    var hedefR = c.tutmaVar ? c.tutmaAci : Quaternion.identity;
                    // ışık tutan eşya (fener): huzmesi çocuğun baktığı yöne döner (telefon testi 2026-12-16: fener ters tutuluyordu)
                    var tutamak = t.Find("Tutamak");
                    bool isikli = HuzmeYonu(e, out var huzme);
                    if (isikli)
                    {
                        var istenen = Quaternion.Inverse(ust.rotation) * (-c.transform.forward - Vector3.up * 0.25f).normalized; // yüz = kökün -z'si (model kökte 180 derece dönük; eskiden +z: huzme sırta bakıyordu)
                        hedefR = Quaternion.FromToRotation(hedefR * huzme, istenen) * hedefR;
                    }
                    // kavrama eğik pozda bir kez hizalanır; doğrulup yürürken el döner: LateUpdate eşyayı düzgün tutar (ElEsyaTut)
                    c.elEsya = t; c.elIsikli = isikli; c.elIsikEksen = huzme; c.elEsyaSap = tutamak; c.elEsyaBas = Time.time + 0.22f;
                    if (tutamak != null) hedefP -= hedefR * Vector3.Scale(tutamak.localPosition, t.localScale); // sap avucun ortasından geçer
                    Tween.LocalPosition(t, hedefP, 0.2f, Ease.OutQuad);
                    Tween.LocalRotation(t, hedefR, 0.2f, Ease.OutQuad);
                }
                else Tween.PunchScale(t, t.localScale * 0.08f, 0.25f, 6);
                if (c.animator != null) c.animator.speed = buyuk ? 1.4f : egil ? 2f : 1.1f; // Egil'in doğrulması uzun: hızlı kalkar
            });

            // 4) kalk: büyük eşya kucağa (Box Idle), eller sırtını sarar; küçük eşyayı klibin eli kaldırır, IK bırakılır
            alma.ChainCallback(this, c =>
            {
                if (buyuk)
                {
                    // ayakta kucak hizası (Box Idle'da eller kökten ~0,6 m yukarıda): eşyanın ortası ellerin biraz altında, göğsün önünde.
                    // Eşya dik durur, yüzü çocuğa dönük değil dışarı (sarılınca yüzü görünür).
                    // derinlik dik duruşa göre (eşya yerde yatıyor olabilir): yerel z yarısı
                    float derinlik = sinir.size.z * t.lossyScale.z * 0.5f;
                    float yukseklik = sinir.size.y * t.lossyScale.y;
                    var hedefR = Quaternion.LookRotation(-yon, Vector3.up);
                    // ışıklı eşya kucaktaysa huzme dışarı (çocuğun önüne) bakar; eskiden cam göğse dönüyordu (A4 fener ters tutuluyordu)
                    if (HuzmeYonu(e, out var kucakHuzme)) hedefR = Quaternion.LookRotation(yon, Vector3.up) * Quaternion.Inverse(Quaternion.LookRotation(kucakHuzme, Vector3.up));
                    var hedefMerkez = c.transform.position + Vector3.up * (c.kucakBoyu - yukseklik * 0.15f) + yon * (0.03f + derinlik);
                    var hedefP = hedefMerkez - hedefR * Vector3.Scale(sinir.center, t.lossyScale);
                    var ust = t.parent;
                    Tween.LocalPosition(t, ust.InverseTransformPoint(hedefP), 0.7f, Ease.InOutSine);
                    Tween.LocalRotation(t, Quaternion.Inverse(ust.rotation) * hedefR, 0.7f, Ease.InOutSine);
                    c.Oynat("Kucak", 0.6f);
                    if (c.eller != null) Tween.Custom(c, 0f, 1f, 0.7f, (k, x) => { k.eller.tasima = x; k.eller.bakis = 0.8f * (1f - x); }, Ease.InOutSine);
                }
                else if (c.eller != null)
                    Tween.Custom(c, 1f, 0f, 0.4f, (k, x) => { k.eller.agirlik = x; k.eller.cokme *= x; k.eller.bakis = 0.8f * x; }, Ease.InOutSine);
            });
            alma.ChainDelay(buyuk ? 0.8f : 1.3f); // küçük eşyada klip eşyayı yüzüne kaldırıp bakar

            // 5) sarılma: büyük eşyayı iki kez sağa sola sallar (sevinç); küçük eşya tutma pozuna geçer
            alma.ChainCallback(this, c =>
            {
                if (c.animator != null) c.animator.speed = 1f;
                if (buyuk) { if (saril) Tween.LocalRotation(t, t.localRotation * Quaternion.Euler(0, 0, 8f), 0.3f, Ease.InOutSine, 4, CycleMode.Yoyo); }
                else
                {
                    c.eller?.Birak();
                    c.Oynat("Bosta", 0.3f); c.TutmaPozu(true);
                }
                bitti?.Invoke();
            });
        }

        /// Elindeki dünya eşyasını bırakmadan çözer (taşıdığı tabureyi yere koymadan önce, 2026-12-14): IK ve tutma pozu kapanır,
        /// eşyanın kendisine dokunulmaz (SurukleEsya.YereKoy yerine taşır).
        public void ElindekiniSal()
        {
            alma.Stop();
            if (animator != null) animator.speed = 1f;
            if (eller != null) eller.Birak();
            kucakta = false; TutmaPozu(false);
            Goster(elindeki);
            elindeki = null;
            Oynat("Bosta", 0.25f);
        }

        /// Önüne koyduğu taburenin/kutunun üstüne tırmanır (2026-12-14, Kaza.tasi): "Basamak" hareketiyle (Mixamo step up) çömelip
        /// adım atar, kavis çizerek üstüne çıkar, 'bak' noktasına döner ve orada durur. Hareket dizisi döner (bitince kaza oynar).
        /// Klibin kökü serbest (yeri tween sürer); çömelme 0,28–0,375, havada 0,375–0,675 (normalleştirilmiş, klip 2,87 sn).
        public Sequence Tirman(Vector3 ust, Vector3 bak)
        {
            PlanKes(); Dur(); KollariUzat(false, 0.1f);
            tirmaniyor = true; // tırmanışta ayaklar klipten (kök yukarı kavis çizer); bitince bulundukları yere basarlar
            var bas = transform.position;
            var don = Yuzu(bak);
            const float klip = 2.87f, hizB = 1.3f;
            float cokme = 0.12f, havada = 0.45f;
            if (animator != null)
            {
                animator.speed = animHiz = hizB;
                Oynat(Durum("Basamak"), 0.12f, 0.28f * klip);
                cokme = (0.375f - 0.28f) * klip / hizB; havada = (0.675f - 0.375f) * klip / hizB;
            }
            else Oynat("Zipla", 0.1f);
            Ses.Cal3B(Zemin.AdimSesi(transform.position), transform.position, 0.55f, 0.95f, AdimErisim);
            hareket = Sequence.Create()
                .ChainDelay(cokme) // çömelip güç alır
                .Chain(Tween.Custom(this, 0f, 1f, havada, (c, t) =>
                {
                    float e = t * t * (3f - 2f * t);
                    var p = Vector3.Lerp(bas, ust, e); p.y += Mathf.Sin(t * Mathf.PI) * 0.18f;
                    c.transform.position = p;
                    c.transform.rotation = Quaternion.Slerp(c.transform.rotation, don, 0.25f);
                }))
                .ChainCallback(this, c => { Ses.Cal3B(Ses.Tur.AdimAhsap, c.transform.position, 0.65f, 0.85f, AdimErisim); c.animHiz = 1f; if (c.animator != null) c.animator.speed = c.hizOlcek; c.tirmaniyor = false; c.Oynat("Bosta", 0.3f); });
            return hareket;
        }

        /// Elindekini bırakır: yere düşer (hemen: siler).
        GameObject basindaki;
        Transform basTepe;

        /// Başın tepesi (saçın içinde, şapka tabanının oturacağı yer). Baş kemiği boyun hizasında, saç tepesi ~25 cm yukarıda:
        /// başa konan/giyilen her şey buradan konumlanır (2026-12-21; eskiden kemik + 10–16 cm, kafanın içine gömülüyordu).
        public Vector3 BasTepesi
        {
            get
            {
                if (bas == null) return transform.position + Vector3.up * 1.05f * transform.lossyScale.y;
                if (basTepe == null) basTepe = TepeBul(bas);
                return basTepe != null
                    ? basTepe.position + (basTepe.position - bas.position).normalized * 0.01f * transform.lossyScale.y
                    : bas.position + Vector3.up * 0.21f * transform.lossyScale.y;
            }
        }

        static Transform TepeBul(Transform kok)
        {
            for (int i = 0; i < kok.childCount; i++)
            {
                var c = kok.GetChild(i);
                if (c.name == "HeadEnd_M") return c;
                var d = TepeBul(c); if (d != null) return d;
            }
            return null;
        }

        /// Elindeki eşyayı (şapka) başına giyer (2026-12-16, Seviye 17: şapka elde kalınca "almadı" sanılıyordu): eller serbest kalır,
        /// eşya başın üstüne kayıp oturur, başla birlikte hareket eder; yeni seviyede silinir.
        public void BasinaGiy(GameObject g, float olcek = 0.8f, float gom = 0f)
        {
            if (g == null || bas == null) return;
            if (elindeki == g)
            {
                alma.Stop();
                if (eller != null) eller.Birak();
                kucakta = false; TutmaPozu(false); elindeki = null;
            }
            if (basindaki != null && basindaki != g) Destroy(basindaki);
            basindaki = g;
            if (g.TryGetComponent<Rigidbody>(out var rb)) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
            var t = g.transform;
            Tween.StopAll(t);
            t.SetParent(bas, true);
            if (!gorunur) Gizle(g);
            // Baş kemiği boyun hizasında (saç tepesi ~25 cm yukarıda): şapka tabanı başın tepe kemiğinin (HeadEnd_M) 1 cm
            // üstüne oturur; eskiden kemiğin 10 cm üstüne konup kafanın içine gömülüyordu (2026-12-21).
            var hedefYer = bas.InverseTransformPoint(BasTepesi - (BasTepesi - bas.position).normalized * gom); // gom: geniş şapka başa biraz geçer (tepesi saçın üstünde)
            var hedefAci = Quaternion.Inverse(bas.rotation) * Quaternion.LookRotation(transform.forward, Vector3.up);
            var hedefOlcek = t.localScale * olcek;
            Tween.LocalPosition(t, hedefYer + Vector3.up * 0.25f, 0.2f, Ease.OutQuad)
                .Chain(Tween.LocalPosition(t, hedefYer, 0.22f, Ease.InQuad));
            Tween.LocalRotation(t, hedefAci, 0.35f, Ease.OutQuad);
            Tween.Scale(t, hedefOlcek, 0.42f, Ease.OutBack);
            Tween.Delay(this, 0.42f, c => { Ses.Cal3B(Ses.Tur.Tik, c.SesKonumu, 0.6f, 1.2f, 8f); Parcacik.Sac(c.SesKonumu + Vector3.up * 0.15f, new Color(0.62f, 0.45f, 0.86f), 6, 0.2f); });
        }

        public void ElindekiniAt(bool hemen = false)
        {
            if (elindeki == null) return;
            alma.Stop();
            if (animator != null) animator.speed = 1f;
            if (eller != null) eller.Birak();
            kucakta = false;
            TutmaPozu(false);
            var g = elindeki; elindeki = null;
            Goster(g);
            if (hemen) { g.SetActive(false); Destroy(g); return; } // yeni seviye / yeni eşya: elindeki silinir
            // dünya eşyası (aldığı kalem, baget...): silinmez, önüne yere konur (2026-12-14)
            if (g.TryGetComponent<SurukleEsya>(out var se))
            {
                var yer = transform.position + transform.forward * 0.3f + transform.right * 0.12f; yer.y = 0f;
                se.YereKoy(yer, 0.3f);
                return;
            }
            g.transform.SetParent(transform.parent, true);
            var olcek = g.transform.lossyScale; g.transform.localScale = olcek;
            foreach (var c in g.GetComponentsInChildren<Collider>()) c.enabled = true;
            if (!g.TryGetComponent<Rigidbody>(out var rb)) rb = g.AddComponent<Rigidbody>();
            rb.isKinematic = false; rb.mass = 0.05f;
            rb.linearVelocity = -transform.forward * 0.6f + Vector3.up * 0.8f; rb.angularVelocity = Random.onUnitSphere * 5f;
            Tween.Delay(g, 2.5f, o => { if (o != null) Destroy(o); });
        }

        /// Hedefe uzanır (öne eğilip geri gelir, döngü).
        public void Uzan(Vector3 nokta)
        {
            uzanma.Stop();
            BakDon(nokta);
            if (animator != null)
            {
                Oynat("Uzan", 0.25f);
                // eli eşyaya uzanır (IK; klibin öne eğilmesiyle birlikte, yetişemezse kolu o yöne uzanık)
                if (eller != null) { eller.Uzan(nokta); uzanTw.Stop(); uzanTw = Tween.Custom(this, eller.uzanAgirlik, profil.uzanmaAgirlik, 0.55f, (c, x) => c.eller.uzanAgirlik = x, Ease.InOutSine); }
                return;
            }
            beden.enabled = false;
            uzanma = Tween.LocalEulerAngles(beden.transform, Vector3.zero, new Vector3(-16f, 0, 0), 0.45f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }

        Tween uzanTw;
        /// Uzanma IK'sı yumuşakça bırakılır (her yeni hareket).
        void UzanmaBirak()
        {
            if (eller == null || eller.uzanAgirlik <= 0.001f) return;
            uzanTw.Stop();
            uzanTw = Tween.Custom(this, eller.uzanAgirlik, 0f, 0.25f, (c, x) => c.eller.uzanAgirlik = x, Ease.OutQuad);
        }

        /// Kaza sonu anne yakalayınca (2026-12-16): balonsuz irkilme (fotoğraf karesi temiz kalsın).
        public void Yakalandi()
        {
            Dur(); KollariUzat(false, 0.2f);
            BalonGizle(true);
            // Saskin'de baş ~90° yana döner (fotoğrafta profil kalır); suçlu surat asma yüzü anneye dönük tutar
            if (animator != null) Oynat("Somurt", 0.12f); else beden.Zipla(0.3f);
            Ses.Cal3B(Ses.Tur.Sasir, SesKonumu, 0.8f, 1f, 10f);
        }

        /// Planı bozulunca: "?" balonu, şaşırma.
        public void Saskin()
        {
            if (yatiyor) return; // kanepede uyuyor (Yat): bitiş tepkisi onu kaldırmaz
            Dur(); KollariUzat(false, 0.2f);
            BalonIcerik(simge: false, unlemVar: false, soruVar: true, sayacVar: false);
            if (!balon.gameObject.activeSelf) BalonAc(); else Tween.PunchScale(balon, balonOlcek * 0.25f, 0.4f, 8, useUnscaledTime: true);
            if (animator != null) Oynat("Saskin", 0.12f); else beden.Zipla(0.3f);
            Ses.Cal3B(Ses.Tur.Sasir, SesKonumu, 0.8f, 1f, 10f); // şaşırma: çocuğun kendi sesi (başından)
        }

        /// Sabırsızlanır (gece denetimi 2, 2026-12-28): zincirin ikinci ara adımında hedef yine değişmeyince "?" yerine "!" balonu,
        /// surat asma ve iki küçük ayak vuruşu; çocuğun "ıh-ıh" sesi. Sonra yeni planla yola çıkar.
        public void Sabirsiz()
        {
            if (yatiyor) return;
            Dur(); KollariUzat(false, 0.2f);
            BalonIcerik(simge: false, unlemVar: true, soruVar: false, sayacVar: false);
            if (!balon.gameObject.activeSelf) BalonAc(); else Tween.PunchScale(balon, balonOlcek * 0.25f, 0.4f, 8, useUnscaledTime: true);
            if (animator != null) Oynat("Somurt", 0.12f);
            if (beden != null) { beden.Zipla(0.12f); Tween.Delay(beden, 0.45f, b => b.Zipla(0.12f)); } // ayak vuruşu
            Tween.Delay(this, 0.1f, c => Ses.Cal3B(Ses.Tur.Adim, c.SesKonumu, 0.6f, 0.8f, 8f));
            Tween.Delay(this, 0.55f, c => Ses.Cal3B(Ses.Tur.Adim, c.SesKonumu, 0.6f, 0.8f, 8f));
            Ses.Cal3B(Ses.Tur.CocukRet, SesKonumu, 0.7f, 1.05f, 10f);
        }

        /// Yaramazlığa niyetlenir: hedefe bakar, kıkırdar (balon açık kalır).
        public void Niyetlen(Vector3 hedef)
        {
            Dur(); KollariUzat(false, 0f);
            BakDon(hedef);
            if (animator != null) Oynat("Kikir", 0.15f); else beden.Zipla(0.3f);
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.8f, 1f, 12f);
        }

        /// İstemediği eşya verildi (telefon testi 3, 2026-12-14): eşyaya bakar, "ıh-ıh" der, başını iki yana sallar.
        /// Yürüyorsa planını bozmaz (durmaz, dönmez); yalnız baş sallanır.
        public void Reddet(Vector3 esya, string kimlik = null)
        {
            int reddetOnce = animator != null && animator.isActiveAndEnabled ? animator.GetCurrentAnimatorStateInfo(0).shortNameHash : 0;
            float donSure = !hareket.isAlive ? BakDon(esya) : 0f;
            // eşyaya göre kendi tepkisi (2026-12-15, oda eşyaları): kitaba düşünüp vazgeçer, kaşığa/terliğe somurtur, topu iter
            string tepki = kimlik switch { "defter" => "Dusun", "kasik" => "Somurt", "babaTerlik" => "Somurt", _ => null }; // null: "hayır" baş sallaması
            // ses tek çocuk gibi kalsın (2026-12-17): eşyaya göre perde farkı yalnız ±%2 (Ses sıkıştırır), çeşit klip sayısından
            float perde = kimlik switch { "defter" => 0.98f, "kasik" => 1.02f, "babaTerlik" => 0.98f, "top" => 1.02f, _ => 1f };
            if (kimlik == "top") Itele();
            Ses.Cal3B(Ses.Tur.CocukRet, SesKonumu, 0.85f, perde, 10f);
            if (balon.gameObject.activeSelf) BalonSalla();
            // "hayır" (2026-12-26): duruş değişmez, baş gövdenin dikey ekseni çevresinde iki yana döner; dururken önce eşyaya dönülür
            if (tepki == null)
            {
                if (donSure > 0.05f) Tween.Delay(this, donSure, c => c.BasSalla()); else BasSalla();
                return;
            }
            // öbür tepkiler dururken bütün bedenle (Düşün, Somurt), sonra önceki duruşuna (uzanma/boşta) döner; yürürken yalnız baş sallanır
            if (!hareket.isAlive && !alma.isAlive && !kucakta && animator != null && animator.isActiveAndEnabled)
            {
                int once = reddetOnce;
                Oynat(tepki, 0.15f); // dönüyorsa dönerken oynar
                int th = Durum(tepki);
                Tween.Delay(this, donSure + 1.5f, c =>
                {
                    if (c.hareket.isAlive || c.alma.isAlive || c.animator.GetCurrentAnimatorStateInfo(0).shortNameHash != th) return;
                    c.Oynat(once == H_Uzan ? H_Uzan : H_Bosta, 0.3f);
                });
                return;
            }
            BasSalla();
        }

        /// İsteğine uyan ama şimdi işe yaramayan eşya verildi (ilgi etiketi, 2026-12-14): merakla bakar ("?"), reddetmez.
        /// Yürüyorsa planını bozmaz; yalnız balon sallanır.
        public void Ilgilen(Vector3 esya)
        {
            BalonSalla();
            if (hareket.isAlive || alma.isAlive) return;
            BakDon(esya);
            if (animator != null && !kucakta) Oynat("Dusun", 0.2f);
            Ses.Cal3B(Ses.Tur.Tepki, transform.position + Vector3.up, 0.6f, 1.15f, 10f);
        }

        /// İki eliyle önündekini iter (istemediği eşyayı fırlatırken).
        public void Itele()
        {
            if (kucakta) return;
            KollariUzat(true, 0.1f);
            Tween.Delay(this, 0.35f, c => { if (!c.kucakta) c.KollariUzat(false, 0.3f); });
        }

        /// Sevinç / kaza sonrası kıkırdama.
        public void Kikir()
        {
            Dur(); if (!kucakta) KollariUzat(false, 0.2f); // kucağında ayı varsa sarılmaya devam
            BalonGizle();
            Ses.Cal3B(Ses.Tur.Kikir, SesKonumu, 0.9f, 1f, 12f);
            if (animator != null) { Oynat("Kikir", 0.15f); return; }
            beden.Zipla(0.4f);
            Tween.Delay(beden, 0.7f, b => b.Zipla(0.25f));
        }

        // ---------------- elde eşya duruşu (A4, 2026-12-22) ----------------
        // Kullanıcı: "çocuğa verilen ya da eğilip aldığı her eşyayı elinde düzgün tutsun". Dünya eşyası ele tutma soketinin açısıyla
        // bağlanır; soket (avuç) ayakta ~40 derece yatık olduğundan bardak, şişe, tencere, kar küresi ağzı/yüzü yana devrik duruyordu.
        Transform elEsya, elEsyaSap; Vector3 elIsikEksen; bool elIsikli; float elEsyaBas;
        /// Tek elde tutulan eşyanın dikten en çok sapması (derece): biraz doğal eğim kalır, devrilme olmaz.
        const float ElDikPay = 15f;

        /// Tek elle tutulan dünya eşyası (Cocuk.Al) eldeyken her kare (animasyondan sonra): ışıklı eşyada (fener) huzme çocuğun önüne,
        /// hafif aşağı bakar; öbürlerinde eşyanın üstü (yerel +Y) dikten ElDikPay'dan çok sapmaz. Dönüş avuç (Tutamak ya da tutma
        /// noktası) çevresinde: eşya elden kopmaz. Yumuşak yaklaşır (sarsıntısız). Yalnız böyle bir eşya eldeyken iş yapar.
        void ElEsyaTut()
        {
            if (elEsya == null) return;
            if (elindeki != elEsya.gameObject || elEsya.parent == null || elEsya.parent != el) { elEsya = null; return; }
            if (Time.time < elEsyaBas) return; // kavrama tween'i sürüyor
            Quaternion fark;
            if (elIsikli)
            {
                var su = elEsya.rotation * elIsikEksen;
                var istenen = (-transform.forward - Vector3.up * 0.25f).normalized; // yüz = kökün -z'si
                fark = Quaternion.FromToRotation(su, istenen);
            }
            else
            {
                var ust = elEsya.up;
                if (Vector3.Angle(ust, Vector3.up) <= ElDikPay) return;
                fark = Quaternion.FromToRotation(ust, Vector3.RotateTowards(Vector3.up, ust, ElDikPay * Mathf.Deg2Rad, 0f));
            }
            float k = 1f - Mathf.Exp(-14f * Time.deltaTime);
            var don = Quaternion.Slerp(Quaternion.identity, fark, k);
            var pivot = elEsyaSap != null ? elEsyaSap.position : (tutmaVar ? el.TransformPoint(tutmaKonum) : elEsya.position);
            elEsya.rotation = don * elEsya.rotation;
            elEsya.position = pivot + don * (elEsya.position - pivot);
        }

        /// Eşyanın ışık yönü (kendi yerel ekseninde): fener bileşeninin gövde ekseni (Yonelt'le sapmış huzme değil), yoksa spot ışığının
        /// yönü, yoksa kimliği "fener" ise +Z (cam önde).
        static bool HuzmeYonu(Etkilesimli e, out Vector3 yon)
        {
            yon = Vector3.forward;
            if (e.TryGetComponent<B5_FenerIsigi>(out var fi) && fi.isik != null) { yon = fi.GovdeEkseni; return true; }
            foreach (var l in e.GetComponentsInChildren<Light>(true))
                if (l.type == LightType.Spot) { yon = Quaternion.Inverse(e.transform.rotation) * l.transform.forward; return true; }
            return e.kimlik != null && e.kimlik.Contains("fener");
        }
    }
}
