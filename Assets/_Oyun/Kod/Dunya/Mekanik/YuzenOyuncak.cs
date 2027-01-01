using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Suda yüzen oyuncak (gece denetimi 2, 2026-12-28, Seviye 112 tekne): yerleşim durumu "yuzer=1" ise eşya taşınmaz olur,
    /// fiziği uyur ve suyun üstünde hafifçe iner-kalkar, yalpalar (tek sonsuz tween; Update yok). "tetik=telsiz" (varsayılan) olayı
    /// "frekansTuttu" gelince (ya da "tetik=…;tetikYer=…" olayı, S86 rüzgâr) tekne suyun içinde sekiz çizerek tur atar: köpük, su sesi, hafif titreşim.
    /// </summary>
    public class YuzenOyuncak : MonoBehaviour, IBaslangicDurumu
    {
        public string tetikEsya = "telsiz", tetikYer = "frekansTuttu";
        public float turYaricapi = 0.2f;
        bool yuzuyor, turda; Vector3 merkez; float aci; Tween salinim, tur;

        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (!d.TryGetValue("yuzer", out var v) || !DurumMetni.Evet(v)) return;
            if (d.TryGetValue("tetik", out v)) tetikEsya = v;
            if (d.TryGetValue("tetikYer", out v)) tetikYer = v; // S86: saç kurutmanın rüzgârı "tekne yuzdu"
            if (d.TryGetValue("yaricap", out v)) turYaricapi = DurumMetni.Sayi(v, turYaricapi);
            Yuz();
        }

        /// Çocuk oyuncağı suya bıraktı (Cocuk.Yuzdur, 2026-12-28): bulunduğu yerde yüzmeye başlar.
        public void SuyaBirak() { if (!yuzuyor) Yuz(); }

        void Yuz()
        {
            yuzuyor = true;
            if (TryGetComponent<SurukleEsya>(out var se)) { se.sabit = true; se.kilitli = true; if (se.Govde != null) { se.Govde.isKinematic = true; se.Govde.useGravity = false; } }
            merkez = transform.position; aci = transform.eulerAngles.y;
            salinim = Tween.Custom(this, 0f, Mathf.PI * 2f, 3.4f, (a, t) => a.Salla(t), Ease.Linear, -1);
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() { Olaylar.Oldu -= OlayGeldi; salinim.Stop(); tur.Stop(); }

        // iner-kalkar (y), yalpa (x/z eğimi); turdayken yön tur tween'inden gelir
        void Salla(float t)
        {
            var p = transform.position; p.y = merkez.y + Mathf.Sin(t) * 0.006f; transform.position = p;
            transform.rotation = Quaternion.Euler(Mathf.Sin(t * 2f) * 2.5f, aci, Mathf.Cos(t) * 3.5f);
        }

        void OlayGeldi(Olay o)
        {
            if (!yuzuyor || turda || o.tur != OlayTuru.Dokunuldu || o.esya != tetikEsya || o.yer != tetikYer) return;
            turda = true;
            Dunya23Ses.Cal3B("su_yuzdu", Ses.Tur.Tepki, merkez, 0.8f, 1.15f, 12f);
            Titresim.Cal(Titresim.Tur.Hafif);
            float bas = aci;
            tur = Tween.Custom(this, 0f, Mathf.PI * 4f, 5f, (a, s) => a.TurKare(s, bas), Ease.InOutSine)
                .OnComplete(this, a => a.turda = false);
        }

        /// Plastik teknenin burnu modelde -Z yönünde (gövde orada sivri): gidiş yönüne burun baksın diye 180° eklenir, köpük +Z'de (kıç).
        const float BurunFarki = 180f;

        // sekiz (lemniskat): merkezden çıkar, merkeze döner; burun gidiş yönüne bakar, arkada köpük
        void TurKare(float s, float bas)
        {
            var o = new Vector3(Mathf.Sin(s), 0f, Mathf.Sin(s) * Mathf.Cos(s)) * turYaricapi;
            var hiz = new Vector3(Mathf.Cos(s), 0f, Mathf.Cos(2f * s));
            var p = transform.position; p.x = merkez.x + o.x; p.z = merkez.z + o.z; transform.position = p;
            if (hiz.sqrMagnitude > 0.0001f) aci = Mathf.LerpAngle(aci, Mathf.Atan2(hiz.x, hiz.z) * Mathf.Rad2Deg + BurunFarki, 0.2f);
            if (Random.value < 0.12f) Parcacik.Sac(p + transform.forward * 0.1f + Vector3.up * 0.02f, new Color(0.92f, 0.97f, 1f), 2, 0.12f);
            if (s >= Mathf.PI * 4f - 0.01f) aci = Mathf.LerpAngle(aci, bas, 1f);
        }
    }
}
