using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kedinin pati kilidi (2026-12-21, "ayak yere tam basar"): Humanoid olmayan dört ayaklı iskelet için. Her bacak iki kemikli IK
    /// (arka: kalça → diz → parmak; ön: kol → önkol → parmak): basan pati zeminde kilitlenir (AyakKilidi), gövde dönerken ya da
    /// pati bacağın erişiminden çıkınca küçük bir adımla yeniden basar. Animatörden sonra (LateUpdate) kemiklere uygulanır.
    /// Yalnız kedi hareket ederken/dönerken açılır (Hayvan açar/kapatır); dururken hiç iş yapmaz.
    /// </summary>
    public class PatiKilidi : MonoBehaviour
    {
        class Bacak
        {
            public Transform a, b, e; public AyakKilidi kilit; public Bacak es;
        }

        Bacak[] bacaklar;
        Animator an;
        float kapanma; // kapatılınca kilitler yumuşakça bırakılır (sn)
        bool acik;

        /// Kilidi aç (hareket başlarken) ya da yerleştirip kapat (durunca): patiler küçük adımlarla duruş pozuna basar, sonra kilit kapanır.
        public void Ac(bool ac)
        {
            if (bacaklar == null) return;
            if (ac) { acik = true; enabled = true; kapanma = 0f; }
            else if (acik) { acik = false; kapanma = 3f; }
        }

        /// Hemen kapatır (bileşen kapanınca / kedi başka bir şeye bindirilince).
        public void Kapat()
        {
            acik = false; enabled = false;
            if (bacaklar != null) foreach (var b in bacaklar) b.kilit.Sifirla();
        }

        public void Kur(Animator animator)
        {
            an = animator;
            Transform Bul(string ad) { foreach (var t in animator.GetComponentsInChildren<Transform>()) if (t.name.EndsWith(ad)) return t; return null; }
            Bacak B(string a, string b, string e)
            {
                var k = new AyakKilidi { inis = 0.010f, kalkis = 0.018f, acik = 0.06f, aci = 35f, adimSure = 0.18f, adimBoy = 0.03f, birakSure = 0.06f, gevseme = 0.006f };
                return new Bacak { a = Bul(a), b = Bul(b), e = Bul(e), kilit = k };
            }
            var sa = B("_L_leg", "_L_knee", "_L_toe"); var sg = B("_R_leg", "_R_knee", "_R_toe");
            var oa = B("_L_arm", "_L_forearm", "_L_finger"); var og = B("_R_arm", "_R_forearm", "_R_finger");
            sa.es = sg; sg.es = sa; oa.es = og; og.es = oa;
            bacaklar = new[] { sa, sg, oa, og };
            foreach (var b in bacaklar) if (b.a == null || b.b == null || b.e == null) { bacaklar = null; break; }
            enabled = false;
        }

        void LateUpdate()
        {
            if (bacaklar == null || an == null) { enabled = false; return; }
            float dt = Time.deltaTime * Mathf.Abs(an.speed);
            if (!acik)
            {
                // yerleşme: kilitli patiler duruş pozundan ayrıksa adım atar; hepsi oturunca (ya da süre dolunca) kilit kapanır
                kapanma -= dt; // animasyon zamanıyla: ağır çekimde yerleşme adımları da yavaş, erken kesilip pati sıçramasın
                bool bitti = true;
                // (her pati yere basmış, duruş pozundaki yerinde ve geçiş bitmiş olmalı; havadaki pati önce basar)
                foreach (var b in bacaklar) if (!b.kilit.Kilitli || b.kilit.Adimda || b.kilit.Ayrilik > b.kilit.yerlesEsik) bitti = false;
                if (an.IsInTransition(0)) bitti = false;
                if (bitti || kapanma <= 0f) { Kapat(); return; }
            }
            float zeminY = transform.position.y, yaw = transform.eulerAngles.y;
            foreach (var b in bacaklar)
            {
                var p = b.e.position;
                b.kilit.yerles = !acik;
                if (!b.kilit.Hesapla(p, Quaternion.identity, zeminY, yaw, dt, true, b.es.kilit.AdimIlerleme < 0.5f, out var hedef, out _)) continue;
                if ((hedef - p).sqrMagnitude < 1e-8f) continue;
                IkiKemik(b.a, b.b, b.e, hedef);
            }
        }

        /// İki kemikli analitik IK: orta eklem (b) bükülüp a–e uzaklığını ayarlar, sonra kök (a) uca hedefe çevrilir.
        static void IkiKemik(Transform a, Transform b, Transform e, Vector3 hedef)
        {
            Vector3 pa = a.position, pb = b.position, pe = e.position;
            float lab = Vector3.Distance(pa, pb), lbe = Vector3.Distance(pb, pe);
            if (lab < 1e-5f || lbe < 1e-5f) return;
            float lat = Mathf.Clamp(Vector3.Distance(pa, hedef), Mathf.Abs(lab - lbe) + 1e-4f, lab + lbe - 1e-4f);
            Vector3 ba = pa - pb, be = pe - pb;
            var eksen = Vector3.Cross(be, ba);
            if (eksen.sqrMagnitude > 1e-10f)
            {
                eksen.Normalize();
                float simdi = Vector3.Angle(ba, be);
                float iste = Mathf.Acos(Mathf.Clamp((lab * lab + lbe * lbe - lat * lat) / (2f * lab * lbe), -1f, 1f)) * Mathf.Rad2Deg;
                b.rotation = Quaternion.AngleAxis(simdi - iste, eksen) * b.rotation;
            }
            var yeniE = e.position;
            a.rotation = Quaternion.FromToRotation(yeniE - pa, hedef - pa) * a.rotation;
        }
    }
}
