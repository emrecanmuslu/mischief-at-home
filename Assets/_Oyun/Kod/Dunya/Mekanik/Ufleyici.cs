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
        AudioSource motor; AudioClip dongu, ac, kapa; Tween motorTw;

        const int CizgiSayisi = 6, Nokta = 14;
        class Cizgi { public Mesh mesh; public MeshRenderer mr; public float t, omur, yan, dalga, hiz, kivrim; public Vector3[] v = new Vector3[Nokta * 2]; }
        Cizgi[] cizgiler; int etkinCizgi; float sonCizgi;
        static readonly int[] Ucgenler = Ucgen();

        void Awake() { esya = GetComponent<SurukleEsya>(); yaw = transform.eulerAngles.y; }

        void Update()
        {
            bool olmali = esya.Tutuluyor && (BolumYoneticisi.Etkin == null || BolumYoneticisi.Etkin.Aktif);
            if (olmali != calisiyor) { if (olmali) Ac(); else Kapa(); }
            if (calisiyor) Calis(Time.deltaTime);
            if (etkinCizgi > 0) CizgileriOynat(Time.deltaTime);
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
                if (Time.time - sonTitresim > 0.25f) { sonTitresim = Time.time; Titresim.Cal(Titresim.Tur.Hafif, 0.4f); }
                if (h.Biriktir(dt)) { Titresim.Cal(Titresim.Tur.Orta); break; }
            }

            // çizgi film rüzgârı
            if (Time.time - sonCizgi > 0.11f) { sonCizgi = Time.time; CizgiDogur(); }
            if (motor != null) motor.transform.position = a0;
        }

        Vector3 Agiz => uc != null ? uc.position : transform.position + transform.forward * 0.15f;
        Vector3 Yon { get { var f = uc != null ? uc.forward : transform.forward; f.y = 0f; return f.sqrMagnitude > 0.0001f ? f.normalized : Vector3.forward; } }

        // ---------------- rüzgâr çizgileri: ağızdan çıkan, dalgalanarak ilerleyen, ucu kıvrılan ince şeritler (saydam düz malzeme) ----------------
        void CizgiDogur()
        {
            if (cizgiler == null) CizgileriKur();
            Cizgi c = null; foreach (var x in cizgiler) if (x.t >= x.omur) { c = x; break; }
            if (c == null) return;
            c.t = 0f; c.omur = Random.Range(0.55f, 0.75f); c.yan = Random.Range(-1f, 1f); c.dalga = Random.Range(0f, 6.28f);
            c.hiz = Random.Range(0.85f, 1.15f); c.kivrim = Random.value < 0.5f ? -1f : 1f;
            c.mr.enabled = true; etkinCizgi++;
            c.mr.transform.SetPositionAndRotation(Agiz, Quaternion.LookRotation(Yon));
        }

        void CizgileriKur()
        {
            var ay = ArayuzAyarlari.Ornek;
            cizgiler = new Cizgi[CizgiSayisi];
            for (int i = 0; i < CizgiSayisi; i++)
            {
                var g = new GameObject("RuzgarCizgisi"); g.transform.SetParent(transform.parent, false);
                var c = new Cizgi { mesh = new Mesh { name = "Ruzgar" }, t = 1f, omur = 1f };
                c.mesh.MarkDynamic(); c.mesh.vertices = c.v; c.mesh.triangles = Ucgenler;
                g.AddComponent<MeshFilter>().sharedMesh = c.mesh;
                c.mr = g.AddComponent<MeshRenderer>(); c.mr.sharedMaterial = ay != null ? ay.duzSaydam : null;
                c.mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; c.mr.receiveShadows = false; c.mr.enabled = false;
                cizgiler[i] = c;
            }
        }

        void CizgileriOynat(float dt)
        {
            etkinCizgi = 0;
            var kam = Camera.main;
            foreach (var c in cizgiler)
            {
                if (c.t >= c.omur) continue;
                c.t += dt; float u = c.t / c.omur;
                if (u >= 1f) { c.mr.enabled = false; continue; }
                etkinCizgi++;
                // baş ilerler, kuyruk geriden gelir; yol yerel +z boyunca dalgalı, sonunda küçük bir kıvrım (çizgi film rüzgârı)
                float bas = Mathf.Min(1f, u * 1.6f) * menzil * 0.85f * c.hiz, kuyruk = Mathf.Max(0f, (u - 0.25f) / 0.75f) * bas;
                var t = c.mr.transform; var gozYon = kam != null ? t.InverseTransformDirection(kam.transform.forward) : Vector3.up;
                for (int i = 0; i < Nokta; i++)
                {
                    float s = i / (Nokta - 1f), z = Mathf.Lerp(kuyruk, bas, s);
                    float genis = 0.03f + z * 0.08f;
                    var m = new Vector3(c.yan * genis + Mathf.Sin(z * 9f + c.dalga + c.t * 6f) * 0.025f, Mathf.Sin(z * 7f + c.dalga) * 0.02f, z);
                    if (s > 0.75f) { float k = (s - 0.75f) / 0.25f * Mathf.PI * 1.3f; m += new Vector3(c.kivrim * (1f - Mathf.Cos(k)) * 0.05f, Mathf.Sin(k) * 0.05f, -Mathf.Sin(k) * 0.02f); }
                    float kal = 0.017f * Mathf.Sin(s * Mathf.PI) + 0.003f;
                    var yan = Vector3.Cross(gozYon, Vector3.forward).normalized * kal;
                    c.v[i * 2] = m - yan; c.v[i * 2 + 1] = m + yan;
                }
                c.mesh.vertices = c.v; c.mesh.RecalculateBounds();
                float alfa = Mathf.Min(1f, Mathf.Sin(u * Mathf.PI) * 1.3f);
                Parca.CanliBoya(c.mr, new Color(0.80f, 0.91f, 1f, alfa)); // açık gök mavisi: beyaz fayansta da okunur
            }
        }

        static int[] Ucgen()
        {
            var u = new int[(Nokta - 1) * 12]; int k = 0;
            for (int i = 0; i < Nokta - 1; i++)
            {
                int a = i * 2, b = a + 1, c = a + 2, d = a + 3;
                u[k++] = a; u[k++] = c; u[k++] = b; u[k++] = b; u[k++] = c; u[k++] = d; // iki yüzlü
                u[k++] = a; u[k++] = b; u[k++] = c; u[k++] = b; u[k++] = d; u[k++] = c;
            }
            return u;
        }

        // ---------------- motor sesi: aç (tık + hızlanma), döngü (uğultu), kapa (yavaşlama); ağızdan 3B ----------------
        void MotorAc()
        {
            if (!Ayarlar.Ses) return;
            if (motor == null)
            {
                dongu = Resources.Load<AudioClip>(sesKlasoru + "/Dongu"); ac = Resources.Load<AudioClip>(sesKlasoru + "/Ac"); kapa = Resources.Load<AudioClip>(sesKlasoru + "/Kapa");
                if (dongu == null) return;
                var g = new GameObject("MotorSesi"); g.transform.SetParent(transform, false);
                motor = g.AddComponent<AudioSource>(); motor.clip = dongu; motor.loop = true; motor.playOnAwake = false;
                motor.spatialBlend = 1f; motor.rolloffMode = AudioRolloffMode.Logarithmic; motor.minDistance = 0.9f; motor.maxDistance = 9f; motor.dopplerLevel = 0f;
            }
            motorTw.Stop();
            if (ac != null) motor.PlayOneShot(ac, 0.8f);
            motor.volume = 0f; motor.pitch = 0.7f; motor.time = Random.Range(0f, dongu.length * 0.9f); motor.Play();
            motorTw = Tween.Custom(this, 0f, 1f, 0.35f, (u, x) => { u.motor.volume = 0.55f * x; u.motor.pitch = Mathf.Lerp(0.7f, 1f, x); }, Ease.OutQuad);
        }

        void MotorKapa()
        {
            if (motor == null || !motor.isPlaying) return;
            motorTw.Stop();
            if (kapa != null) motor.PlayOneShot(kapa, 0.7f);
            float v0 = motor.volume;
            motorTw = Tween.Custom(this, 1f, 0f, 0.4f, (u, x) => { u.motor.volume = v0 * x; u.motor.pitch = Mathf.Lerp(0.6f, 1f, x); }, Ease.InQuad)
                .OnComplete(this, u => u.motor.Stop());
        }

        void OnDisable()
        {
            if (calisiyor) { calisiyor = false; if (motor != null) motor.Stop(); }
            if (cizgiler != null) foreach (var c in cizgiler) { c.t = c.omur; if (c.mr != null) c.mr.enabled = false; }
            etkinCizgi = 0;
        }

        void OnDestroy()
        {
            if (cizgiler == null) return;
            foreach (var c in cizgiler) { if (c.mesh != null) Destroy(c.mesh); if (c.mr != null) Destroy(c.mr.gameObject); }
        }
    
        /// Oto test: ilk etkin hava hedefini doğrudan tamamlar.
        public void TestCoz()
        {
            foreach (var a in AkisHedefi.Hepsi) if (a.etkin && !a.bitti && !a.tuzak && a.hava) { a.Biriktir(a.sure + 1f); return; }
        }
    }
}
