using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Boya ayak izleri (sistem 11, Seviye 30 "Mavi Ayak İzleri", 2026-12-14): halının üstünde mavi izler (hazır) ve çocuk boyalı
    /// ayakla yürüdükçe iz alanı içinde 0,28 m'de bir sol-sağ yeni iz (havuzdan, yeni nesne yok). Havlu çocuğa verilince ayakları
    /// temizlenir, iz bırakmaz. Örtü (küçük halı) iz alanının yuvasına konunca izler gizlenir; örtü kalkarsa geri görünür.
    /// Update yalnız çocuk boyalıyken ve örtü yokken iş yapar.
    /// </summary>
    public class BoyaIzi : MonoBehaviour
    {
        [Tooltip("İz alanının yuvası (serbest; örtüyü kabul eder)")]
        public Yuva yuva;
        [Tooltip("Baştan görünen izler")]
        public Transform[] hazir;
        [Tooltip("Çocuğun yeni izleri için gizli havuz")]
        public Transform[] havuz;
        [Tooltip("İz alanı (yerel x, z; tam boy)")]
        public Vector2 alan = new(0.9f, 0.6f);
        public string havlu = "havlu", ortu = "kilim";
        public float aralik = 0.28f, yanPay = 0.065f;

        Cocuk cocuk; Vector3 son; bool boyali = true, ortuldu, sol; int sira;

        void Start()
        {
            cocuk = FindFirstObjectByType<Cocuk>();
            if (cocuk != null) { son = cocuk.transform.position; son.y = 0f; }
        }

        void OnEnable() => Olaylar.Oldu += OlayGeldi;
        void OnDisable() => Olaylar.Oldu -= OlayGeldi;

        void OlayGeldi(Olay o)
        {
            if (o.tur == OlayTuru.Konuldu && o.esya == havlu && o.yer == "cocuk") boyali = false;
            else if (yuva != null && o.esya == ortu)
            {
                if (o.tur == OlayTuru.Konuldu && o.yer == yuva.kimlik) Ort(true);
                else if (o.tur == OlayTuru.Alindi && ortuldu) Ort(false);
            }
        }

        void Ort(bool ac)
        {
            ortuldu = ac;
            foreach (var t in hazir) if (t != null) t.gameObject.SetActive(!ac);
            for (int i = 0; i < sira && i < havuz.Length; i++) if (havuz[i] != null) havuz[i].gameObject.SetActive(!ac);
        }

        void Update()
        {
            if (!boyali || ortuldu || cocuk == null || sira >= havuz.Length) return;
            var p = cocuk.transform.position; p.y = 0f;
            if ((p - son).sqrMagnitude < aralik * aralik) return;
            var ileri = p - son; son = p;
            var yerel = transform.InverseTransformPoint(p);
            if (Mathf.Abs(yerel.x) > alan.x * 0.5f || Mathf.Abs(yerel.z) > alan.y * 0.5f) return;
            // sol-sağ: yürüyüş yönüne dik küçük kayma, iz yürüyüş yönüne bakar
            ileri.y = 0f; if (ileri.sqrMagnitude < 0.0001f) ileri = cocuk.transform.forward;
            var yon = Quaternion.LookRotation(ileri.normalized, Vector3.up);
            sol = !sol;
            var iz = havuz[sira++];
            iz.SetPositionAndRotation(new Vector3(p.x, transform.position.y, p.z) + yon * Vector3.right * (sol ? -yanPay : yanPay), yon);
            iz.gameObject.SetActive(true);
            Tween.Scale(iz, Vector3.one * 0.6f, Vector3.one, 0.15f, Ease.OutBack); // iz modeli simetrik: ayna yok (ters ölçek gölgeyi bozar)
        }
    }
}
