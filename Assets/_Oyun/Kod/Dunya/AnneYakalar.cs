using System.Collections.Generic;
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
        static Cocuk cocuk;
        // sinematik kamera tüm ekranı kaplarken altındaki ana kamera boşuna çizmesin (performans paketi 1, 2026-12-21)
        static Camera anaKam; static int anaMaske; static bool anaSonIslem, anaGolge, anaKapali;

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

            // annenin yeri: çocuktan 1,15–1,45 m; oyuncunun baktığı yana yakın, arada engel olmayan boş noktalar (puana göre sıralı)
            var yerler = new List<(float puan, Vector3 p)>();
            foreach (float d in new[] { 1.45f, 1.15f })
                for (int i = 0; i < 16; i++)
                {
                    var yon = Quaternion.Euler(0f, i * 22.5f, 0f) * kamYon;
                    if (!Bos(cp, yon, d, out var ayak)) continue;
                    yerler.Add((Vector3.Dot(yon, kamYon) + d * 0.3f - Mathf.Abs(ayak.y - cp.y) * 0.5f, ayak));
                }
            if (yerler.Count == 0) return false;
            yerler.Sort((a, b) => b.puan.CompareTo(a.puan));

            // kadraj kuralı (2026-12-16, kullanıcı): ikisi hep aynı karede, baş kesilmez — iki başın tepesi ve iki gövde payla
            // sığmalı (ekran dikeyse de); yetmezse kamera geri çekilir / yükselir / anne başka yere; hiç olmazsa eski yakın plan
            float cBoy = c.SesKonumu.y - cp.y + 0.17f;           // çocuğun başının tepesi
            const float ABoy = 1.72f;                             // annenin başının tepesi (ölçek 0,9, saç dahil)
            float oran = Mathf.Min(512f / 350f, ana.targetTexture != null ? (float)ana.targetTexture.width / ana.targetTexture.height : ana.aspect);
            Vector3 en = Vector3.zero, eksen = Vector3.forward, kamYer = Vector3.zero, hedef = Vector3.zero; float fov = 0f; bool kamVar = false;
            int n1 = 0, n2 = 0, n3 = 0; float enKucuk = 999f;
            foreach (var yer in yerler)
            {
                en = yer.p;
                eksen = en - cp; eksen.y = 0f; eksen.Normalize();
                var yan = Vector3.Cross(Vector3.up, eksen);
                if (Vector3.Dot(yan, kamYon) < 0f) yan = -yan; // oyuncunun bildiği yandan
                var noktalar = new[] { cp + Vector3.up * (cBoy * 0.45f), cp + Vector3.up * (cBoy + 0.07f), en + Vector3.up * 1.0f, en + Vector3.up * (ABoy + 0.08f) };
                foreach (float boy in new[] { 1.42f, 1.7f })
                {
                    foreach (float geri in new[] { 1.25f, 1.6f, 0.95f, 2.0f })
                    {
                        foreach (float s in new[] { 1f, -1f })
                            foreach (float y in new[] { 0.55f, 0.8f, 1.05f })
                            {
                                var p = en + eksen * geri + yan * s * y + Vector3.up * boy;
                                if (Physics.CheckSphere(p, 0.15f, ~0, QueryTriggerInteraction.Ignore)) { n1++; continue; }
                                // anne çocuğu örtmesin: kameradan bakınca ikisinin arası yatayda en az 13°
                                var ac = Vector3.ProjectOnPlane(cp - p, Vector3.up); var aa = Vector3.ProjectOnPlane(en - p, Vector3.up);
                                if (Vector3.Angle(ac, aa) < 13f) { n3++; continue; }
                                if (!Sigdir(p, noktalar, oran, out var h, out var f)) { n2++; enKucuk = Mathf.Min(enKucuk, f); continue; }
                                // çocuğun başı ve göğsü görünmeli (arada mobilya yok)
                                if (Engel(p, cp + Vector3.up * cBoy, c.transform) || Engel(p, cp + Vector3.up * cBoy * 0.6f, c.transform)) { n3++; continue; }
                                kamYer = p; hedef = h; fov = f; kamVar = true; break;
                            }
                        if (kamVar) break;
                    }
                    if (kamVar) break;
                }
                if (kamVar) break;
            }
            cocuk = c;
            if (!kamVar) { Debug.Log("AnneYakalar: kadraj bulunamadı (yer " + yerler.Count + ", oran " + oran.ToString("0.00") + ", dolu " + n1 + ", sigmaz " + n2 + " enkucuk " + enKucuk + ", engel " + n3 + ", cBoy " + cBoy + ")"); return false; }

            anne = Object.Instantiate(prefab, kok);
            anne.name = "AnneYakalar";
            anne.transform.position = en;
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
            kam.depth = ana.depth + 1f; kam.fieldOfView = fov; kam.nearClipPlane = 0.05f;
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
            AnaKapat();
            if (anim != null) anim.Play(Random.value < 0.5f ? "Sasir" : "Gosterir", 0, 0.05f);
            var bas = anne.transform.position + Vector3.up * 1.55f;
            Ses.Cal3B(Ses.Tur.AnneKizgin, bas, 1f, 1f, 18f);
            // kamera hafifçe içeri kayar (yaşayan çekim)
            Tween.Custom(kam, kam.fieldOfView, kam.fieldOfView * 0.97f, 1.2f, (k, f) => k.fieldOfView = f, Ease.OutSine); // yaşayan çekim: hafif yaklaşma (pay içinde)
            if (c != null)
            {
                c.Dur();
                c.BalonGizle(true); // düşünce balonu fotoğrafa girmesin
                // anneye dön: hızlı dönüş 0,3 sn; Yakalandi'deki Dur dönüşü kesmesin diye ardından çağrılır
                c.BakDon(anne.transform.position, false);
                Tween.Delay(c, 0.34f, k => k.Yakalandi());
            }
        }

        /// Sinematik çekim tam ekran ve opak: ana kamera hiçbir katmanı çizmez, gölge ve son işlem yapmaz (Camera.main bozulmasın diye kapatılmaz).
        static void AnaKapat()
        {
            if (anaKapali) return;
            anaKam = Camera.main; if (anaKam == null || anaKam == kam) { anaKam = null; return; }
            var v = anaKam.GetUniversalAdditionalCameraData();
            anaMaske = anaKam.cullingMask; anaSonIslem = v != null && v.renderPostProcessing; anaGolge = v != null && v.renderShadows;
            if (anaMaske == 0) { anaKam = null; return; } // zaten çizmiyor (menü kipi)
            anaKam.cullingMask = 0; if (v != null) { v.renderPostProcessing = false; v.renderShadows = false; }
            anaKapali = true;
        }

        /// Ana kamerayı geri açar; arada başka biri (menü kipi) değiştirdiyse dokunmaz.
        static void AnaAc()
        {
            if (!anaKapali) return;
            anaKapali = false;
            if (anaKam == null) return;
            var v = anaKam.GetUniversalAdditionalCameraData();
            if (anaKam.cullingMask == 0) anaKam.cullingMask = anaMaske;
            if (v != null) { if (!v.renderPostProcessing) v.renderPostProcessing = anaSonIslem; if (!v.renderShadows) v.renderShadows = anaGolge; }
            anaKam = null;
        }

        /// Anneyi ve kamerayı kaldırır (pano kapanınca ya da yeni kazada).
        public static void Kaldir()
        {
            AnaAc();
            if (anne != null) Object.Destroy(anne);
            if (kam != null) Object.Destroy(kam.gameObject);
            anne = null; kam = null; anim = null;
        }

        /// Fotoğraf anı: iki başın tepesi ve iki gövde canlı kemik konumlarından alınıp verilen orana sığdırılır.
        public static void FotoKadraji(Camera k, float oran)
        {
            if (anne == null || cocuk == null || k == null) return;
            var ca = cocuk.GetComponentInChildren<Animator>(); if (ca == null || anim == null || !ca.isHuman || !anim.isHuman) return;
            Vector3 B(Animator a, HumanBodyBones b) => a.GetBoneTransform(b).position;
            var n = new[] { B(ca, HumanBodyBones.Head) + Vector3.up * 0.24f, B(ca, HumanBodyBones.Hips) - Vector3.up * 0.15f,
                            B(anim, HumanBodyBones.Head) + Vector3.up * 0.24f, B(anim, HumanBodyBones.Hips) };
            if (!Sigdir(k.transform.position, n, oran, out var h, out var f)) return;
            k.transform.rotation = Quaternion.LookRotation(h - k.transform.position);
            k.fieldOfView = f;
        }

        /// Noktaları kareye sığdıran bakış ve dikey açı; en çok 62°. Pay: her yanda ~%8.
        static bool Sigdir(Vector3 kamYer, Vector3[] n, float oran, out Vector3 hedef, out float fov)
        {
            var b = new Bounds(n[0], Vector3.zero); foreach (var p in n) b.Encapsulate(p);
            hedef = b.center; fov = 0f;
            var don = Quaternion.LookRotation(hedef - kamYer);
            var ters = Quaternion.Inverse(don);
            float yari = 0f;
            foreach (var p in n)
            {
                var l = ters * (p - kamYer);
                if (l.z < 0.35f) { fov = 999f; return false; }
                float dik = Mathf.Atan2(Mathf.Abs(l.y), l.z);
                float yatay = Mathf.Atan(Mathf.Tan(Mathf.Atan2(Mathf.Abs(l.x), l.z)) / oran);
                yari = Mathf.Max(yari, Mathf.Max(dik, yatay));
            }
            fov = Mathf.Max(34f, yari * 2f * Mathf.Rad2Deg * 1.16f);
            return fov <= 78f;
        }

        static readonly RaycastHit[] vuruslar = new RaycastHit[16];
        static bool Engel(Vector3 a, Vector3 b, Transform haric)
        {
            var f = b - a; float d = f.magnitude;
            int n = Physics.SphereCastNonAlloc(a, 0.05f, f / d, vuruslar, d, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (!vuruslar[i].transform.IsChildOf(haric)) return true;
            return false;
        }

        /// Çocuktan yöne doğru d metrede durulacak yer boş mu: arada engel yok, ayakta durulacak hacim boş, altında zemin var.
        static bool Bos(Vector3 cocuk, Vector3 yon, float d, out Vector3 ayak)
        {
            ayak = Vector3.zero;
            var bel = cocuk + Vector3.up * 0.7f;
            if (Physics.SphereCast(bel, 0.18f, yon, out _, d + 0.25f, ~0, QueryTriggerInteraction.Ignore)) return false;
            var p = cocuk + yon * d;
            // zemin: çocukla aynı düzlem ya da çocuk yüksekteyse (yatak, sandalye) altındaki yer — en çok 1 m aşağı
            if (!Physics.Raycast(p + Vector3.up * 0.3f, Vector3.down, out var h, 1.35f, ~0, QueryTriggerInteraction.Ignore)) return false;
            if (h.point.y > cocuk.y + 0.15f) return false;
            ayak = h.point;
            return !Physics.CheckCapsule(ayak + Vector3.up * 0.35f, ayak + Vector3.up * 1.6f, 0.24f, ~0, QueryTriggerInteraction.Ignore);
        }
    }
}
