using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kurmalı teneke araba (Seviye 10, yeniden tasarım 2026-12-14, sistem 5). Kısa dokunuş (Yakından bak → Çevir) arkadaki
    /// kurma anahtarını çevirir: her tur 1 m yol, en çok 3 tur. Kurulu araba yere bırakılınca (ya da yerdeyken kurulunca)
    /// burnunun baktığı yöne düz gider; duvara/mobilyaya gelince dönüp devam eder, yolun sonunda yavaşlayıp durur.
    /// Yol yola çıkarken bir kez hesaplanır: durak noktası "arabaDuragi" işaretine konur (çocuk oraya koşar) ve
    /// "Dokunuldu araba → gitti" ya da durak ocağın dibindeyse "ocaga" yayınlanır. Update yalnız sürerken iş yapar.
    /// Sürerken oyuncu arabayı tutarsa araba durur (kurgu biter).
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class KurmaliAraba : MonoBehaviour, IDokunulur
    {
        public Transform anahtar;
        public Transform[] tekerlekler;
        [Tooltip("Bir tur kurmanın yolu (metre) ve en çok tur")] public float turBasinaYol = 1f; public int enCokTur = 3;
        [Tooltip("En yüksek hız (metre/sn)")] public float hiz = 1.1f;
        [Tooltip("Durak bu nesneye bu kadar yakınsa \"ocaga\" yayınlanır")] public string tehlike = "ocakDugmesi"; public float tehlikeMesafe = 1.3f;
        public string durakKimlik = "arabaDuragi";

        SurukleEsya esya; int kurma, sira; bool suruyor; float yol, gidilen;
        readonly List<Vector3> nokta = new(); int hedefNo;
        Etkilesimli durak;
        static readonly Collider[] tampon = new Collider[12];

        void Awake() { esya = GetComponent<SurukleEsya>(); }
        void OnEnable() => SurukleEsya.Birakildi += Birakildi;
        void OnDisable() { SurukleEsya.Birakildi -= Birakildi; suruyor = false; }

        public bool Kurulu => kurma > 0;

        public void Dokun()
        {
            if (esya == null || esya.kirikMi || suruyor) return;
            if (kurma < enCokTur) kurma++;
            if (anahtar != null) Tween.LocalRotation(anahtar, anahtar.localRotation * Quaternion.Euler(0f, 0f, 120f), 0.3f, Ease.OutBack);
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.8f, 0.8f + kurma * 0.12f, 6f); // yay gerilirken tıkırtı
            Tween.PunchScale(transform, transform.localScale * 0.05f, 0.2f, 6);
            Bekle(1.0f);
        }

        void Birakildi(SurukleEsya e) { if (e == esya && kurma > 0) Bekle(0.7f); }

        /// Kısa bekleyip yerdeyse yola çıkar (her yeni kurma/bırakma bekleyişi yeniler).
        void Bekle(float sure)
        {
            int s = ++sira;
            Tween.Delay(this, sure, a => { if (a.sira == s) a.Dene(0); });
        }

        void Dene(int tekrar)
        {
            if (kurma <= 0 || suruyor || esya.Tutuluyor || esya.kirikMi || !esya.isActiveAndEnabled) return;
            var rb = esya.Govde;
            bool yerde = transform.position.y < 0.12f && (rb == null || rb.linearVelocity.sqrMagnitude < 0.05f);
            if (!yerde) { if (tekrar < 4 && transform.position.y < 0.12f) { int s = sira; Tween.Delay(this, 0.3f, a => { if (a.sira == s) a.Dene(tekrar + 1); }); } return; }
            Basla();
        }

        void Basla()
        {
            YolHesapla();
            if (nokta.Count < 2) { kurma = 0; return; }
            suruyor = true; hedefNo = 1; gidilen = 0f;
            var rb = esya.Govde; if (rb != null) { rb.isKinematic = true; rb.interpolation = RigidbodyInterpolation.None; }
            var son = nokta[^1];
            if (durak == null)
            {
                var g = new GameObject("ArabaDuragi"); g.transform.SetParent(transform.parent, false);
                durak = g.AddComponent<Etkilesimli>(); durak.KimlikAyarla(durakKimlik);
            }
            durak.transform.position = son;
            Ses.Cal3B(Ses.Tur.Sur, transform.position, 0.6f, 1.4f, 8f);
            var t = Etkilesimli.Bul(tehlike);
            bool ocaga = t != null && Duz(son - t.transform.position).magnitude < tehlikeMesafe;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, esya.kimlik, ocaga ? "ocaga" : "gitti");
            kurma = 0;
        }

        static Vector3 Duz(Vector3 v) { v.y = 0f; return v; }

        /// Yolu adım adım dener: oda sınırına ya da bir engele gelince sağa/sola (boş olana) döner, en çok 4 kez.
        void YolHesapla()
        {
            nokta.Clear();
            var p = transform.position; p.y = 0.01f;
            var yon = Duz(transform.forward); yon = yon.sqrMagnitude > 0.001f ? yon.normalized : Vector3.forward;
            yol = kurma * turBasinaYol;
            nokta.Add(p);
            float kalan = yol; int donus = 0; const float adim = 0.05f;
            while (kalan > 0f && donus <= 4)
            {
                var n = p + yon * adim;
                if (Bos(n)) { p = n; kalan -= adim; continue; }
                nokta.Add(p);
                var sag = Vector3.Cross(Vector3.up, yon);
                if (Bos(p + sag * 0.25f)) yon = sag;
                else if (Bos(p - sag * 0.25f)) yon = -sag;
                else yon = -yon;
                donus++;
            }
            nokta.Add(p);
            yol -= Mathf.Max(0f, kalan);
        }

        bool Bos(Vector3 n)
        {
            var s = esya.odaSiniri; const float pay = 0.12f;
            if (n.x < s.x + pay || n.x > s.y - pay || n.z < s.z + pay || n.z > s.w - pay) return false;
            int k = Physics.OverlapSphereNonAlloc(n + Vector3.up * 0.08f, 0.07f, tampon, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < k; i++)
            {
                var c = tampon[i];
                if (c.transform.IsChildOf(transform) || c.bounds.max.y < 0.06f) continue; // kendisi, zemin, halı
                if (c.GetComponentInParent<Cocuk>() != null) continue;
                return false;
            }
            return true;
        }

        void Update()
        {
            if (!suruyor) return;
            if (esya.Tutuluyor || esya.kirikMi) { suruyor = false; return; }
            // yay boşaldıkça yavaşlar: son %35'te hız düşer
            float oran = yol > 0f ? gidilen / yol : 1f;
            float v = hiz * Mathf.Lerp(1f, 0.25f, Mathf.InverseLerp(0.65f, 1f, oran));
            float d = v * Time.deltaTime;
            var hedef = nokta[hedefNo];
            var p = transform.position; var fark = Duz(hedef - p);
            if (fark.magnitude <= d)
            {
                transform.position = new Vector3(hedef.x, p.y, hedef.z); gidilen += fark.magnitude;
                if (++hedefNo >= nokta.Count) { Dur(); return; }
            }
            else
            {
                var yon = fark.normalized;
                transform.position = p + yon * d; gidilen += d;
                transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(yon, Vector3.up), 540f * Time.deltaTime);
            }
            if (tekerlekler != null) foreach (var t in tekerlekler) if (t != null) t.Rotate(d / 0.025f * Mathf.Rad2Deg, 0f, 0f, Space.Self);
        }

        void Dur()
        {
            suruyor = false;
            var rb = esya.Govde; if (rb != null) { rb.position = transform.position; rb.isKinematic = false; }
            Tween.PunchScale(transform, transform.localScale * 0.06f, 0.25f, 6);
            Ses.Cal3B(Ses.Tur.Tik, transform.position, 0.5f, 0.7f, 6f);
        }
    }
}
