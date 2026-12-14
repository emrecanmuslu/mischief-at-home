using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>Başarı anında bitiş panosundan önce oynayan kutlama (sistem 17): oynar, kaç saniye beklenmesi gerektiğini döner.</summary>
    public interface IBasariKutlamasi { float Kutla(Cocuk cocuk); }

    /// <summary>
    /// Dünya 1 büyük finali (Seviye 40, 2026-12-14): başarı anında çocuk alkışlar ve sevinir, odada altın yıldız parıltıları dalga
    /// dalga yükselir, ışıltı sesi beş yükselen notayla odanın ortasından (3B) çalar. Sonra bitiş panosu gelir.
    /// Update yok; yalnız başarı anında birkaç zamanlanmış çağrı.
    /// </summary>
    public class FinalKutlama : MonoBehaviour, IBasariKutlamasi
    {
        [Tooltip("Parıltıların çıktığı noktalar (odanın köşeleri ve ortası; yerel)")]
        public Vector3[] noktalar = { new(-1.2f, 0.4f, 1.2f), new(1.2f, 0.4f, 1.2f), new(0f, 0.6f, 0f), new(-1.2f, 0.4f, -1.0f), new(1.2f, 0.4f, -1.0f) };
        public Color renk = new(1f, 0.84f, 0.42f);
        public float sure = 2.4f;

        public float Kutla(Cocuk cocuk)
        {
            if (cocuk != null)
            {
                cocuk.Hareket("Alkis", 0.15f);
                Tween.Delay(cocuk, 1.1f, c => { c.Hareket("Sevinc", 0.15f); c.Zipla(0.25f); });
            }
            for (int i = 0; i < noktalar.Length; i++)
            {
                int n = i;
                Tween.Delay(this, 0.15f + i * 0.32f, k =>
                {
                    var p = k.transform.TransformPoint(k.noktalar[n]);
                    Parcacik.Sac(p, k.renk, 10, 0.55f);
                    Parcacik.Sac(p + Vector3.up * 0.6f, Color.Lerp(k.renk, Color.white, 0.4f), 6, 0.4f);
                    Ses.Cal3B(Ses.Tur.Isilti, k.transform.position + Vector3.up * 1.2f, 0.6f, 0.9f + n * 0.12f, 14f);
                });
            }
            return sure;
        }
    }
}
