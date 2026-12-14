using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Zincirleme tepki (sistem 10, Seviye 28 "Uçurtma Kurtarma", 2026-12-14): rampanın üst ucundaki yuvaya top konunca deterministik
    /// bir dizi oynar: top rampadan yuvarlanıp ilk kitaba çarpar → kitaplar ön alt kenarlarından sırayla devrilir (domino) → son kitap
    /// sıkışık uçurtmayı iter → uçurtma kenardan kayar, sallanarak süzülüp iniş noktasına konar (artık alınabilir) ve
    /// "Dokunuldu &lt;uçurtma&gt; → dustu" yayınlanır. Hep aynı sonuç (fizik yok, Tween). Update yok; bölüm yeniden kurulunca sıfırlanır.
    /// </summary>
    public class Zincir : MonoBehaviour
    {
        [Tooltip("Rampanın üst ucundaki yuva (yalnız topu kabul eder, kalıcı)")]
        public Yuva rampa;
        public string top = "top";
        [Tooltip("Topun yolu: rampanın üstü, rampanın dibi, ilk kitabın önü")]
        public Transform[] yol;
        [Tooltip("Kitapların menteşeleri (her kitap ön alt kenarındaki menteşenin çocuğu); sırayla devrilir")]
        public Transform[] kitaplar;
        [Tooltip("Devrilme açısı (menteşenin yerel z'si): son kitap daha çok yatar")]
        public float devrik = -58f, sonDevrik = -84f;
        [Tooltip("İtilen eşya (kimlik): yerinde kilitli bekler")]
        public string itilen = "ucurtma";
        [Tooltip("İtilen eşyanın kenardan kayacağı nokta ve süzülüp ineceği nokta (yerde)")]
        public Transform kenar, inis;
        [Tooltip("Süzülürken yana salınım genliği (m)")]
        public float salinim = 0.22f;

        bool basladi;

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            if (basladi || rampa == null || o.tur != OlayTuru.Konuldu || o.esya != top || o.yer != rampa.kimlik) return;
            basladi = true;
            Tween.Delay(this, 0.45f, z => z.Basla()); // yuvaya oturma (kayma + yaylanma) bitsin
        }

        void Basla()
        {
            var t = Etkilesimli.Bul(top) as SurukleEsya;
            if (t == null) return;
            t.kilitli = true; t.Suruklenebilir = false;
            if (t.Govde != null) t.Govde.isKinematic = true;
            var tt = t.transform;
            var s = Sequence.Create();
            // top: rampadan iner (yerçekimi gibi hızlanır), yuvarlanır, ilk kitaba çarpar
            for (int i = 0; i < yol.Length; i++)
            {
                if (yol[i] == null) continue;
                var p = yol[i].position;
                float sure = i == 0 ? 0.12f : i == 1 ? 0.55f : 0.3f;
                s.Chain(Tween.Position(tt, p, sure, i == 1 ? Ease.InQuad : Ease.OutQuad));
                s.Group(Tween.Rotation(tt, tt.rotation * Quaternion.Euler(0f, 0f, -200f * sure / 0.3f), sure));
            }
            s.ChainCallback(this, z => Ses.Cal3B(Ses.Tur.CarpmaPlastik, z.yol.Length > 0 ? z.yol[^1].position : z.transform.position, 0.7f, 1.3f, 9f));
            // domino: her kitap bir öncekinin değmesiyle devrilir (çakışan zamanlama)
            for (int i = 0; i < kitaplar.Length; i++)
            {
                var k = kitaplar[i]; if (k == null) continue;
                bool son = i == kitaplar.Length - 1;
                var hedef = Quaternion.Euler(0f, 0f, son ? sonDevrik : devrik);
                s.Chain(Tween.LocalRotation(k, hedef, son ? 0.26f : 0.18f, Ease.InQuad));
                int n = i;
                s.ChainCallback(this, z => Ses.Cal3B(Ses.Tur.Tik, z.kitaplar[n].position, 0.8f, 0.9f + n * 0.06f, 8f));
            }
            s.ChainCallback(this, z => z.It());
        }

        /// Son kitap değdi: uçurtma kenara kayar, düşer, süzülür, iner.
        void It()
        {
            var e = Etkilesimli.Bul(itilen) as SurukleEsya;
            if (e == null || kenar == null || inis == null) return;
            if (e.Govde != null) e.Govde.isKinematic = true;
            var t = e.transform;
            Vector3 bas = t.position, k = kenar.position, son = inis.position;
            var basAci = t.rotation;
            Ses.Cal3B(Ses.Tur.Sur, bas, 0.7f, 1.1f, 9f);
            var yan = Vector3.Cross(Vector3.up, (son - k).normalized);
            Sequence.Create()
                .Chain(Tween.Position(t, k, 0.35f, Ease.InQuad))
                .Group(Tween.Rotation(t, basAci * Quaternion.Euler(0f, 0f, -14f), 0.35f))
                .ChainCallback(this, z => Ses.Cal3B(Ses.Tur.Firlat, z.kenar.position, 0.6f, 1.25f, 10f))
                // süzülüş: kavisli iniş, yana salınım, yaprak gibi sallanma
                .Chain(Tween.Custom(this, 0f, 1f, 1.9f, (z, u) =>
                {
                    float e2 = 1f - (1f - u) * (1f - u);
                    var p = Vector3.Lerp(k, son, u);
                    p.y = Mathf.Lerp(k.y, son.y, e2);
                    p += yan * Mathf.Sin(u * Mathf.PI * 2.5f) * z.salinim * (1f - u);
                    t.position = p;
                    t.rotation = basAci * Quaternion.Euler(Mathf.Sin(u * Mathf.PI * 3f) * 18f * (1f - u), 0f, Mathf.Cos(u * Mathf.PI * 2.5f) * 22f * (1f - u));
                }))
                .ChainCallback(this, z => z.Indi(e));
        }

        void Indi(SurukleEsya e)
        {
            var p = e.transform.position;
            Parcacik.Sac(p + Vector3.up * 0.05f, new Color(0.93f, 0.88f, 0.80f), 8, 0.4f);
            Ses.Cal3B(Ses.Tur.Birak, p, 0.8f, 0.9f, 10f);
            Tween.PunchScale(e.transform, e.transform.localScale * 0.12f, 0.3f, 6);
            e.kilitli = false;
            if (e.Govde != null) e.Govde.isKinematic = false;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, e.kimlik, "dustu");
        }
    }
}
