using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Taşınır hava üfleyici (Seviye 10/26 saç kurutma, 2026-12-15 telefon testi: duvarda sabit nişan aleti taşınamıyordu, köpük
    /// topçuğu gibi görünüyordu). Eşya (SurukleEsya) tutulduğu sürece çalışır: ağzı taşındığı yöne döner (menzildeki hava hedefine
    /// hafifçe kilitlenir), önünden çizgi film rüzgârı (dalgalı, uçları kıvrılan çizgiler) akar, motor sesi ağzından 3B gelir.
    /// Ağzının önündeki koni içinde kalan AkisHedefi birikir ve tetiklenir. Update yalnız tutulurken ve çizgiler sönerken iş yapar.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class Ufleyici : MonoBehaviour, ITestCozum
    {
        [Tooltip("Havanın çıktığı uç (ağız); +z yönü üfleme yönü")] public Transform uc;
        public float menzil = 2.2f, koniAcisi = 16f;
        public string sesKlasoru = "Sesler/SacKurutma";

        SurukleEsya esya;
        bool calisiyor; float yaw, sonTitresim, sonPuf;
        Vector3 oncekiKonum;
        DonguSesi motor;

        RuzgarCizgileri ruzgar; float sonCizgi; // çizgi film rüzgârı (ortak sistem)

        void Awake() { esya = GetComponent<SurukleEsya>(); yaw = transform.eulerAngles.y; }

        void Update()
        {
            bool olmali = esya.Tutuluyor && (BolumYoneticisi.Etkin == null || BolumYoneticisi.Etkin.Aktif);
            if (olmali != calisiyor) { if (olmali) Ac(); else Kapa(); }
            if (calisiyor) Calis(Time.deltaTime);
            ruzgar?.Oynat(Time.deltaTime);
        }

        void Ac()
        {
            calisiyor = true; oncekiKonum = transform.position; yaw = transform.eulerAngles.y;
            Titresim.Cal(Titresim.Tur.Orta, 0.6f);
            MotorAc();
        }

        void Kapa()
        {
            calisiyor = false;
            foreach (var h in AkisHedefi.Hepsi) if (h.hava && !h.bitti) h.birikim = Mathf.Min(h.birikim, h.sure * 0.6f);
            MotorKapa();
        }

        void Calis(float dt)
        {
            // yön (2026-12-15 kullanıcı kararı: kendiliğinden nişan): menzildeki en yakın hava hedefine ağız kendiliğinden döner;
            // oyuncu yalnız makineyi yaklaştırır. Menzilde hedef yoksa taşındığı yöne bakar. Tuzak hedefe nişan alınmaz.
            var p = transform.position; var hiz = (p - oncekiKonum) / Mathf.Max(0.0001f, dt); hiz.y = 0f; oncekiKonum = p;
            float istenen = yaw;
            if (hiz.magnitude > 0.25f) istenen = Mathf.Atan2(hiz.x, hiz.z) * Mathf.Rad2Deg;
            AkisHedefi kilit = null; float enYakin = menzil;
            foreach (var h in AkisHedefi.Hepsi)
            {
                if (!h.etkin || h.bitti || !h.hava || h.tuzak) continue;
                var d = h.Merkez - Agiz; d.y = 0f; float m = d.magnitude;
                if (m < enYakin) { enYakin = m; kilit = h; }
            }
            if (kilit != null) { var d = kilit.Merkez - Agiz; istenen = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
            yaw = Mathf.LerpAngle(yaw, istenen, 1f - Mathf.Exp(-(kilit != null ? 7f : 10f) * dt));
            esya.DikAci = Quaternion.Euler(0, yaw, 0);

            // motor titreşimi (kullanıcı 2026-12-15): çalıştığı sürece elde hafif vızıltı; hedefe değince daha sık/güçlü (aşağıda)
            if (Time.time - sonTitresim > 0.45f) { sonTitresim = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.2f); }

            // üfleme: koni içindeki hedef birikir
            var yon = Yon; var a0 = Agiz;
            foreach (var h in AkisHedefi.Hepsi)
            {
                if (!h.etkin || h.bitti || !h.hava) continue;
                var d = h.Merkez - a0; d.y = 0f;
                float ileri = Vector3.Dot(d, yon), yanUzak = (d - yon * ileri).magnitude;
                if (ileri <= 0f || ileri > menzil || yanUzak > h.yaricap + ileri * Mathf.Tan(koniAcisi * Mathf.Deg2Rad)) { h.Sogut(dt); continue; }
                if (h.TryGetComponent<BaloncukBulutu>(out var bb))
                {
                    // halkaya hava değdikçe halkadan tek tük baloncuk çıkar: "doğru yere üflüyorum" hissi
                    if (Time.time - sonPuf > 0.22f) { sonPuf = Time.time; Baloncuk.Ufle(bb.Agiz, uc.forward * 0.7f + Vector3.up * 0.1f, 1, 0.15f, 0.03f, 0.06f, false); }
                }
                else if (Time.time - sonPuf > 0.12f) { sonPuf = Time.time; Parcacik.Tutam(h.Merkez + Vector3.up * 0.25f, new Color(0.96f, 0.98f, 1f), 1, 0.4f, 0.2f, 0.035f, 0.5f); }
                if (Time.time - sonTitresim > 0.25f) { sonTitresim = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.45f); }
                if (h.Biriktir(dt)) { Titresim.Cal(Titresim.Tur.Orta); break; }
            }

            // çizgi film rüzgârı
            if (Time.time - sonCizgi > 0.11f) { sonCizgi = Time.time; ruzgar ??= new RuzgarCizgileri(transform.parent, menzil); ruzgar.Dogur(Agiz, Yon); }
            motor?.Konum(a0);
        }

        Vector3 Agiz => uc != null ? uc.position : transform.position + transform.forward * 0.15f;
        Vector3 Yon { get { var f = uc != null ? uc.forward : transform.forward; f.y = 0f; return f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward; } }

        // ---------------- motor sesi: aç (tık + hızlanma), döngü (uğultu), kapa (yavaşlama); ağızdan 3B (ortak DonguSesi) ----------------
        void MotorAc() { motor ??= new DonguSesi(transform, sesKlasoru); motor.Ac(); }

        void MotorKapa() => motor?.Kapa();

        void OnDisable()
        {
            if (calisiyor) { calisiyor = false; motor?.Durdur(); }
            ruzgar?.Gizle();
        }

        void OnDestroy() => ruzgar?.Yok();
    
        /// Oto test: ilk etkin hava hedefini doğrudan tamamlar.
        public void TestCoz()
        {
            foreach (var a in AkisHedefi.Hepsi) if (a.etkin && !a.bitti && !a.tuzak && a.hava) { a.Biriktir(a.sure + 1f); return; }
        }
    }
}
