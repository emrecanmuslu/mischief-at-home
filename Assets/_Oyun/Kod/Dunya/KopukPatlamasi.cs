using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Köpük ve baloncuk görüntüsü (Seviye 6, banyo): havuzdan alınan yumuşak keçe toplar.
    /// Patlat: köpük topakları dışa savrulur, yavaşça yere süzülür, bir süre kalıp söner.
    /// Ufle: baloncuklar ağızdan çıkıp salınarak yükselir ve "pıt" diye söner.
    /// Update yok; her top tek tween dizisi. Tek ağ (0,1 m top), boy ölçekle verilir: ağ önbelleği büyümez.
    /// </summary>
    public static class KopukEfekti
    {
        static readonly List<Kutu3B> havuz = new();
        static Transform kok;
        const float Taban = 0.1f;

        /// Köpük patlaması: 'adet' topak merkezden savrulur, yere süzülür, ~2 sn kalır, söner.
        public static void Patlat(Vector3 merkez, Color renk, int adet = 9, float guc = 1f)
        {
            for (int i = 0; i < adet; i++)
            {
                var k = Al(renk, Kutu3B.Malzeme.Duz);
                var t = k.transform;
                float boy = Random.Range(0.9f, 2.1f) * guc; // 9–21 cm topak
                var yon = Random.insideUnitCircle.normalized * Random.Range(0.25f, 0.75f) * guc;
                var tepe = merkez + new Vector3(yon.x, Random.Range(0.15f, 0.45f) * guc, yon.y);
                var son = new Vector3(tepe.x + yon.x * 0.25f, Taban * boy * 0.35f, tepe.z + yon.y * 0.25f);
                t.position = merkez; t.rotation = Random.rotation; t.localScale = Vector3.one * boy * 0.2f;
                k.gameObject.SetActive(true);
                Sequence.Create()
                    .Chain(Tween.Position(t, tepe, 0.22f, Ease.OutQuad))
                    .Group(Tween.Scale(t, Vector3.one * boy, 0.3f, Ease.OutBack))
                    .Chain(Tween.Position(t, son, Random.Range(0.7f, 1.1f), Ease.InOutSine)) // köpük hafif: süzülerek iner
                    .Chain(Tween.Scale(t, new Vector3(boy * 1.1f, boy * 0.8f, boy * 1.1f), 0.25f, Ease.OutQuad)) // yere yayılır
                    .Chain(Tween.Scale(t, Vector3.zero, 0.5f, Ease.InBack, startDelay: Random.Range(1.4f, 2.2f)))
                    .ChainCallback(() => k.gameObject.SetActive(false));
            }
        }

        /// Baloncuk üfleme: 'adet' baloncuk ağızdan çıkar, yana salınarak yükselir, söner.
        public static void Ufle(Vector3 agiz, int adet = 8) => Baloncuk.Ufle(agiz, Vector3.up * 0.35f, adet, 0.3f); // gerçek sabun baloncuğu (2026-12-15)

        static Kutu3B Al(Color renk, Kutu3B.Malzeme m)
        {
            if (kok == null) { kok = new GameObject("KopukBaloncuk").transform; havuz.Clear(); }
            Kutu3B sec = null;
            foreach (var k in havuz) if (k != null && !k.gameObject.activeSelf) { sec = k; break; }
            if (sec == null)
            {
                var g = new GameObject("Top", typeof(MeshFilter), typeof(MeshRenderer));
                g.transform.SetParent(kok, false); g.SetActive(false);
                sec = g.AddComponent<Kutu3B>(); sec.boyut = Vector3.one * Taban; sec.kose = 0.5f; sec.golgeVer = false;
                havuz.Add(sec);
            }
            sec.malzeme = m; sec.renk = renk; // OnEnable'da Kur() ağı önbellekten alır, rengi işler
            return sec;
        }
    }

    /// <summary>
    /// Köpüklü eşya (tıraş köpüğü, baloncuk şişesi): kazada fırlayıp kırılınca (SurukleEsya.Kir → pasif olur)
    /// köpük topakları saçılır, "fışşş" sesi gelir. Bölüm temizlenirken (kırılmadan pasif olunca) bir şey olmaz. Update yok.
    /// </summary>
    [RequireComponent(typeof(SurukleEsya))]
    public class KopukPatlamasi : MonoBehaviour
    {
        public Color renk = new(0.97f, 0.97f, 0.95f);
        public int adet = 9;
        public float guc = 1f;
        SurukleEsya esya;

        void Awake() => esya = GetComponent<SurukleEsya>();

        void OnDisable()
        {
            if (!Application.isPlaying || BolumYoneticisi.Temizleniyor || esya == null || !esya.kirikMi) return;
            var p = transform.position + Vector3.up * esya.boy * 0.5f;
            KopukEfekti.Patlat(p, renk, adet, guc);
            Ses.Cal3B(Ses.Tur.Firlat, p, 1f, 0.55f, 14f); // fışşş (kalın perdeli savrulma)
        }
    }
}
