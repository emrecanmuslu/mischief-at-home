using PrimeTween;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Yaramaz
{
    /// <summary>
    /// Kaza sonu "anne yakalar" (2026-12-16, kullanıcı onaylı): kazadan hemen sonra anne kadraj kenarından girer, şaşırır ya da
    /// kızgınca parmakla gösterir; çocuk ona döner, yakalanmış gibi irkilir. Bu an güvenlik kamerasından değil, göz hizasındaki
    /// sinematik bir kameradan çekilir (iki kişilik çekim: anne önde kenarda, çocuk ve dağınıklık arkada) — kaza fotoğrafı ve albüm karesi budur.
    /// Anne ve kamera bolumKok altında kurulur: seviye temizlenince kendiliğinden gider; Update yok, prefab ilk kazada yüklenir.
    /// </summary>
    public static class AnneYakalar
    {
        static GameObject prefab, anne;
        static Camera kam;
        static Animator anim;

        /// Sinematik kamera (açıksa); fotoğraf bundan çekilir.
        public static Camera Kamera => kam != null && kam.enabled ? kam : null;

        /// Anneyi ve kamerayı yerleştirir (henüz görünmez). false: uygun yer yok, eski yakın plan kullanılır.
        public static bool Hazirla(Transform kok, Cocuk c)
        {
            Kaldir();
            var ana = Camera.main;
            if (ana == null || c == null || kok == null) return false;
            if (prefab == null) prefab = Resources.Load<GameObject>("Karakter/AnneYakalar");
            if (prefab == null) return false;

            var cp = c.transform.position;
            var kamYon = ana.transform.position - cp; kamYon.y = 0f;
            kamYon = kamYon.sqrMagnitude > 0.01f ? kamYon.normalized : Vector3.back;

            // annenin yeri: çocuktan 1,1–1,5 m; oyuncunun baktığı yana yakın, arada engel olmayan boş bir nokta
            Vector3 en = Vector3.zero; float enPuan = float.MinValue; bool bulundu = false;
            foreach (float d in new[] { 1.45f, 1.15f })
                for (int i = 0; i < 16; i++)
                {
                    var yon = Quaternion.Euler(0f, i * 22.5f, 0f) * kamYon;
                    var p = cp + yon * d;
                    if (!Bos(cp, yon, d)) continue;
                    float puan = Vector3.Dot(yon, kamYon) + d * 0.3f;
                    if (puan > enPuan) { enPuan = puan; en = p; bulundu = true; }
                }
            if (!bulundu) return false;

            // omuz çekimi: kamera annenin omzunun arkasında ve yanında, göz hizasında; anne kadrajın kenarında, çocuğun yüzü karşıda
            var eksen = en - cp; float uz = eksen.magnitude; eksen /= uz;
            var yan = Vector3.Cross(Vector3.up, eksen);
            if (Vector3.Dot(yan, kamYon) < 0f) yan = -yan; // oyuncunun bildiği yandan
            var hedef = Vector3.Lerp(cp, en, 0.38f) + Vector3.up * 0.92f;
            Vector3 kamYer = Vector3.zero; bool kamVar = false;
            foreach (float geri in new[] { 1.25f, 0.95f, 0.65f, 0.35f })
            {
                foreach (float s in new[] { 1f, -1f })
                    foreach (float y in new[] { 0.8f, 0.55f })
                    {
                        var p = en + eksen * geri + yan * s * y + Vector3.up * 1.42f;
                        var fark = p - hedef;
                        if (Physics.CheckSphere(p, 0.15f, ~0, QueryTriggerInteraction.Ignore)) continue;
                        if (Physics.SphereCast(hedef, 0.1f, fark.normalized, out _, fark.magnitude, ~0, QueryTriggerInteraction.Ignore)) continue;
                        kamYer = p; kamVar = true; break;
                    }
                if (kamVar) break;
            }
            if (!kamVar) return false;

            anne = Object.Instantiate(prefab, kok);
            anne.name = "AnneYakalar";
            anne.transform.position = new Vector3(en.x, cp.y, en.z);
            // film hilesi: çocuğa dönük ama yüzü kameraya biraz açık (3/4)
            var bak = Quaternion.LookRotation(new Vector3(-eksen.x, 0f, -eksen.z));
            var kameraya = Quaternion.LookRotation(Vector3.ProjectOnPlane(kamYer - en, Vector3.up));
            anne.transform.rotation = Quaternion.Slerp(bak, kameraya, 0.3f);
            anim = anne.GetComponentInChildren<Animator>();
            anne.SetActive(false);

            var kg = new GameObject("SinematikKamera");
            kg.transform.SetParent(kok, true);
            kam = kg.AddComponent<Camera>();
            kam.CopyFrom(ana);
            kam.depth = ana.depth + 1f; kam.fieldOfView = 46f; kam.nearClipPlane = 0.05f;
            var anaVeri = ana.GetUniversalAdditionalCameraData(); var veri = kam.GetUniversalAdditionalCameraData();
            if (anaVeri != null && veri != null) { veri.renderPostProcessing = anaVeri.renderPostProcessing; veri.antialiasing = anaVeri.antialiasing; }
            kam.transform.position = kamYer;
            kam.transform.LookAt(hedef);
            kam.enabled = false;
            return true;
        }

        /// Anne kadraja girer, kamera kesme yapar; çocuk anneye döner ve irkilir.
        public static void Gir(Cocuk c, KazaHissi.Tur tur)
        {
            if (anne == null || kam == null) return;
            anne.SetActive(true);
            kam.enabled = true;
            if (anim != null) anim.Play(Random.value < 0.5f ? "Sasir" : "Gosterir", 0, 0.05f);
            var bas = anne.transform.position + Vector3.up * 1.55f;
            Ses.Cal3B(Ses.Tur.AnneKizgin, bas, 1f, 1f, 18f);
            // kamera hafifçe içeri kayar (yaşayan çekim)
            Tween.Position(kam.transform, kam.transform.position, kam.transform.position + kam.transform.forward * 0.12f, 1.2f, Ease.OutSine);
            if (c != null)
            {
                c.Dur();
                c.BalonGizle(true); // düşünce balonu fotoğrafa girmesin
                c.BakDon(anne.transform.position, false);
                Tween.Delay(c, 0.25f, k => k.Yakalandi());
            }
        }

        /// Anneyi ve kamerayı kaldırır (pano kapanınca ya da yeni kazada).
        public static void Kaldir()
        {
            if (anne != null) Object.Destroy(anne);
            if (kam != null) Object.Destroy(kam.gameObject);
            anne = null; kam = null; anim = null;
        }

        /// Çocuktan yöne doğru d metrede durulacak yer boş mu: arada engel yok, ayakta durulacak hacim boş, altında zemin var.
        static bool Bos(Vector3 cocuk, Vector3 yon, float d)
        {
            var bel = cocuk + Vector3.up * 0.7f;
            if (Physics.SphereCast(bel, 0.18f, yon, out _, d + 0.25f, ~0, QueryTriggerInteraction.Ignore)) return false;
            var p = cocuk + yon * d;
            if (Physics.CheckCapsule(p + Vector3.up * 0.35f, p + Vector3.up * 1.6f, 0.24f, ~0, QueryTriggerInteraction.Ignore)) return false;
            if (!Physics.Raycast(p + Vector3.up * 0.3f, Vector3.down, out var h, 0.6f, ~0, QueryTriggerInteraction.Ignore)) return false;
            return Mathf.Abs(h.point.y - cocuk.y) < 0.15f;
        }
    }
}
