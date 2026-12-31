using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Sebilin içindeki içecek (2026-12-31, kullanıcı: "su sebili yazıyor ama mini oyunda sarı içecek; S82'de limon sıkıyoruz sonra
    /// sebilden limonata dolduruyoruz"). Tek sebil modeli üç içecekle kullanılır: su (S53), meyve suyu (Yp29, S110), limonata (S82).
    /// İçecek; cam haznedeki sıvının ve dilimlerin rengini, eşyanın adını ("Su sebili" / "Meyve suyu sebili" / "Limonata sebili"),
    /// dolum penceresinin başlığını ve sıvı rengini, bardağa dolan sıvının rengini belirler.
    /// Yerleşim durumu: "icecek=su|meyveSuyu|limonata"; dönüşüm (S82): "donus=limonata;donusOlay=limon:sikildi;donusKaynak=sikacak"
    /// → olay gelince kaynaktan (limon sıkacağı) haznenin ağzına sarı damlalar akar, hazne sudan limonataya döner. Update yok.
    /// </summary>
    public class SebilIcecek : MonoBehaviour, IBaslangicDurumu
    {
        public string icecek = "meyveSuyu";
        string donus, donusEsya, donusYer, donusKaynak;
        bool kuruldu;

        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum)) return;
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("icecek", out var i)) icecek = i;
            if (d.TryGetValue("donus", out var dn)) donus = dn;
            if (d.TryGetValue("donusKaynak", out var dk)) donusKaynak = dk;
            if (d.TryGetValue("donusOlay", out var o)) { int n = o.IndexOf(':'); if (n > 0) { donusEsya = o.Substring(0, n); donusYer = o.Substring(n + 1); } }
            if (kuruldu) Uygula(icecek);
        }

        void OnEnable() => Olaylar.Oldu += Dinle;
        void OnDisable() => Olaylar.Oldu -= Dinle;
        void Start() { kuruldu = true; Uygula(icecek); }

        /// Bölümdeki sebilin adı (yakından bakış kartı); sebil yoksa su sebili.
        public static string Ad()
        {
            var s = Etkilesimli.Bul("sebil"); var si = s != null ? s.GetComponent<SebilIcecek>() : null;
            return (si != null ? si.icecek : "su") switch
            {
                "meyveSuyu" => Dil.T("esya.meyveSuyuSebili", "Meyve suyu sebili"),
                "limonata" => Dil.T("esya.limonataSebili", "Limonata sebili"),
                _ => Dil.T("esya.sebil", "Su sebili"),
            };
        }

        /// Dolum penceresinin başlığı.
        public string DolumBaslik => icecek switch
        {
            "meyveSuyu" => Dil.T("popup.dolumMeyveSuyu", "Basılı tut, meyve suyunu yeşil çizgiye kadar doldur!"),
            "limonata" => Dil.T("popup.dolumLimonata", "Basılı tut, limonatayı yeşil çizgiye kadar doldur!"),
            _ => Dil.T("popup.dolumSu", "Basılı tut, suyu yeşil çizgiye kadar doldur!"),
        };

        public static Color SiviRengi(string ic) => ic switch
        {
            "meyveSuyu" => new Color(0.98f, 0.62f, 0.22f),
            "limonata" => new Color(0.98f, 0.88f, 0.36f),
            _ => new Color(0.55f, 0.80f, 0.98f),
        };

        static (Color hazne, Color yuzey, Color dilim) HazneRengi(string ic) => ic switch
        {
            "meyveSuyu" => (new Color(0.98f, 0.62f, 0.22f), new Color(0.98f, 0.66f, 0.26f), new Color(0.98f, 0.75f, 0.30f)),
            "limonata" => (new Color(0.95f, 0.80f, 0.26f), new Color(0.97f, 0.86f, 0.34f), new Color(0.99f, 0.93f, 0.55f)),
            _ => (new Color(0.62f, 0.84f, 0.97f), new Color(0.72f, 0.89f, 0.99f), new Color(0.72f, 0.89f, 0.99f)),
        };

        void Uygula(string ic)
        {
            icecek = ic;
            var (h, y, dl) = HazneRengi(ic);
            var musluk = transform.Find("Musluk");
            foreach (var mr in GetComponentsInChildren<ModelRengi>(true))
            {
                if (musluk != null && mr.transform.IsChildOf(musluk)) continue;
                string ad = mr.name; int n = ad.IndexOf('.'); if (n >= 0) ad = ad.Substring(0, n);
                Color? c = ad switch { "Meyve" => h, "Yuzey" => y, "Dilim" => dl, _ => null };
                if (!c.HasValue) continue;
                mr.renk = c.Value;
                if (mr.TryGetComponent<MeshRenderer>(out var r)) Parca.Boya(r, c.Value);
                if (ad == "Dilim") mr.gameObject.SetActive(ic != "su"); // suda meyve dilimi yok
            }
            var sivi = SiviRengi(ic);
            if (TryGetComponent<PopUpTetik>(out var pt))
            {
                pt.sivi = sivi;
                var b = Etkilesimli.Bul(pt.etkiKimlik);
                if (b != null && b.TryGetComponent<BardakDolu>(out var bd)) bd.Renk(sivi);
            }
        }

        void Dinle(Olay o)
        {
            if (string.IsNullOrEmpty(donus) || o.tur != OlayTuru.Dokunuldu || o.esya != donusEsya || o.yer != donusYer) return;
            string hedef = donus; donus = null;
            // kaynaktan (limon sıkacağı) haznenin ağzına sarı damlalar, sonra hazne rengi yumuşakça döner
            var agiz = transform.position + Vector3.up * 0.58f;
            var k = Etkilesimli.Bul(donusKaynak);
            var renk = SiviRengi(hedef);
            if (k != null)
            {
                var bas = k.transform.position + Vector3.up * 0.12f;
                for (int i = 0; i < 10; i++)
                    Tween.Delay(this, 0.3f + i * 0.08f, s => Parcacik.Ucur(bas, agiz + Random.insideUnitSphere * 0.03f, renk, 0.028f, 0.45f));
            }
            Tween.Delay(this, 0.9f, s =>
            {
                Ses.Cal3B(Ses.Tur.Sur, s.transform.position + Vector3.up * 0.4f, 0.6f, 1.1f, 10f);
                Parcacik.Sac(agiz, renk, 8, 0.3f);
                s.Uygula(hedef);
                Tween.PunchScale(s.transform, Vector3.one * 0.04f, 0.35f, 6);
            });
        }
    }
}
