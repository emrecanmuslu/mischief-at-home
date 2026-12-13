using Unity.Cinemachine;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Tavan köşesine asılı ev kamerası. Oyuncu boş yeri sürükleyerek sağa-sola ve aşağı-yukarı çevirir;
    /// hareket motor gecikmesiyle yumuşar (istenen açıya kısa gecikmeyle yetişir), bırakınca kayıp yavaşça durur, sınırda yumuşakça geri yaylanır. Eşya taşırken ekran kenarına gelinirse
    /// kendiliğinden o yöne döner. Ana ekranda güvenlik kamerası gibi kendi kendine yavaşça gezinir.
    /// Bir kamera = bir CinemachineCamera; ileride odalar arası KAM geçişi için birden çok örnek kurulabilir.
    /// </summary>
    public class EvKamerasi : MonoBehaviour
    {
        public CinemachineCamera cm;
        [Header("Açı (derece)")]
        public float merkezYaw = 55f;
        public float yawAralik = 55f;
        public float merkezPitch = 26f;
        public Vector2 pitchAralik = new(8f, 62f);
        [Header("His")]
        [Tooltip("Ekran genişliği kadar sürükleme kaç derece döndürür")]
        public float hassasiyet = 95f;
        public float kenarHizi = 70f;
        public float anaFov = 74f, bolumFov = 66f;
        [Tooltip("Motor gecikmesi: kamera istenen açıya bu sürede yumuşakça yetişir (sn). Gerçek ev kamerası hissi.")]
        public float gecikme = 0.3f;
        [Tooltip("Hareket ederken hafif yatma (derece/hız); durunca düzelir")]
        public float yatma = 0.015f;

        /// Oyuncu çevirebilir mi (bölüm içinde açık).
        public bool kontrol;
        /// Kendi kendine gezinsin mi (ana ekranda açık).
        public bool gezin = true;
        public string kameraAdi = "SALON · KAM 1";

        float yaw, pitch, hizYaw, hizPitch, gezinZaman, fov;
        float gYaw, gPitch, gHizYaw, gHizPitch, gYatma; // gerçek (gecikmeli) açı
        bool tutuluyor;

        void Awake() { yaw = gYaw = merkezYaw; pitch = gPitch = merkezPitch; fov = anaFov; Uygula(); }

        public void Surukle(Vector2 deltaPiksel)
        {
            if (!kontrol) return;
            tutuluyor = true;
            float k = hassasiyet / Mathf.Max(1, Screen.width);
            float dy = -deltaPiksel.x * k, dp = deltaPiksel.y * k;
            // sınır dışında dirençli (lastik bant)
            dy *= Direnc(yaw - merkezYaw, yawAralik, dy);
            dp *= Direnc(pitch - Orta(pitchAralik), (pitchAralik.y - pitchAralik.x) / 2f, dp);
            yaw += dy; pitch += dp;
            float dt = Mathf.Max(Time.unscaledDeltaTime, 0.001f);
            hizYaw = Mathf.Lerp(hizYaw, dy / dt, 0.5f); hizPitch = Mathf.Lerp(hizPitch, dp / dt, 0.5f);
        }

        public void Birak() { tutuluyor = false; }

        /// Eşya taşırken ekran kenarı itmesi: yon -1..1 (x: sağa, y: yukarı bak).
        public void KenarIt(Vector2 yon)
        {
            if (!kontrol) return;
            float dt = Time.unscaledDeltaTime; // ağır çekimde de kamera normal hızda döner
            yaw = Mathf.Clamp(yaw + yon.x * kenarHizi * dt, merkezYaw - yawAralik, merkezYaw + yawAralik);
            pitch = Mathf.Clamp(pitch - yon.y * kenarHizi * 0.6f * dt, pitchAralik.x, pitchAralik.y);
        }

        public void Ortala() { hizYaw = hizPitch = 0; }

        /// Bölüm başında kamerayı verilen noktaların ortasına çevirir (çocuk ile hedefi aynı karede gösterir); gezinme sınırı da oraya taşınır.
        public void Odakla(params Vector3[] noktalar)
        {
            if (noktalar == null || noktalar.Length == 0) return;
            Vector3 k = transform.position; float sx = 0, sz = 0, sp = 0;
            foreach (var n in noktalar)
            {
                var d = n - k; float yatay = new Vector2(d.x, d.z).magnitude;
                var y = new Vector2(d.x, d.z).normalized; sx += y.x; sz += y.y;
                sp += Mathf.Atan2(-d.y, Mathf.Max(0.1f, yatay)) * Mathf.Rad2Deg;
            }
            merkezYaw = Mathf.Atan2(sx, sz) * Mathf.Rad2Deg;
            merkezPitch = Mathf.Clamp(sp / noktalar.Length, pitchAralik.x + 4f, pitchAralik.y - 6f);
            yaw = gYaw = merkezYaw; pitch = gPitch = merkezPitch; hizYaw = hizPitch = gHizYaw = gHizPitch = 0; gezinZaman = 0;
            Uygula();
        }

        /// Odak açısına (merkez) döner: ani ise hemen, değilse motor gecikmesiyle yumuşakça çevrilir.
        /// Ana ekrandaki gezinmeden bölüme geçerken kullanılır (kamera gezindiği yerde kalmasın).
        public void MerkezeDon(bool ani = false)
        {
            yaw = merkezYaw; pitch = merkezPitch; hizYaw = hizPitch = 0; gezinZaman = 0; tutuluyor = false;
            if (!ani) return;
            gYaw = yaw; gPitch = pitch; gHizYaw = gHizPitch = 0; gYatma = 0;
            Uygula();
        }

        static float Orta(Vector2 a) => (a.x + a.y) / 2f;
        static float Direnc(float sapma, float aralik, float yon)
        {
            float tasma = Mathf.Abs(sapma) - aralik;
            if (tasma <= 0 || Mathf.Sign(sapma) != Mathf.Sign(yon)) return 1f;
            return 1f / (1f + tasma * 0.35f);
        }

        void LateUpdate()
        {
            float dt = Time.unscaledDeltaTime; // ağır çekimde de kamera normal hızda döner
            if (gezin && !kontrol)
            {
                gezinZaman += dt;
                float hedefYaw = merkezYaw + Mathf.Sin(gezinZaman * 0.18f) * yawAralik * 0.45f;
                yaw = Mathf.Lerp(yaw, hedefYaw, 1f - Mathf.Exp(-1.5f * dt));
                pitch = Mathf.Lerp(pitch, merkezPitch, 1f - Mathf.Exp(-1.5f * dt));
            }
            else if (!tutuluyor)
            {
                // kayma + sınıra yaylanma
                yaw += hizYaw * dt; pitch += hizPitch * dt;
                float sur = Mathf.Exp(-5f * dt); hizYaw *= sur; hizPitch *= sur;
                float yMin = merkezYaw - yawAralik, yMax = merkezYaw + yawAralik;
                if (yaw < yMin || yaw > yMax) { yaw = Mathf.Lerp(yaw, Mathf.Clamp(yaw, yMin, yMax), 1f - Mathf.Exp(-10f * dt)); hizYaw *= 0.5f; }
                if (pitch < pitchAralik.x || pitch > pitchAralik.y) { pitch = Mathf.Lerp(pitch, Mathf.Clamp(pitch, pitchAralik.x, pitchAralik.y), 1f - Mathf.Exp(-10f * dt)); hizPitch *= 0.5f; }
            }
            fov = Mathf.Lerp(fov, kontrol ? bolumFov : anaFov, 1f - Mathf.Exp(-3f * dt));
            // motor gecikmesi: istenen açıya yumuşak yetişme (başlarken ivmelenir, varırken yavaşlar)
            gYaw = Mathf.SmoothDampAngle(gYaw, yaw, ref gHizYaw, gecikme, Mathf.Infinity, dt);
            gPitch = Mathf.SmoothDampAngle(gPitch, pitch, ref gHizPitch, gecikme, Mathf.Infinity, dt);
            gYatma = Mathf.Lerp(gYatma, Mathf.Clamp(-gHizYaw * yatma, -2.5f, 2.5f), 1f - Mathf.Exp(-6f * dt));
            Uygula();
        }

        void Uygula()
        {
            if (cm == null) return;
            cm.transform.rotation = Quaternion.Euler(gPitch, gYaw, gYatma);
            var l = cm.Lens; l.FieldOfView = fov; cm.Lens = l;
        }
    }
}
