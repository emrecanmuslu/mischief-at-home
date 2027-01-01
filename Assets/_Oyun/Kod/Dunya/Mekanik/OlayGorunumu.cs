using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Yazıda anlatılan olayın dünyadaki görünümü (2027-01-01 denetimi, 87–120: "kova doldu", "fırıldak döndü" yazıyor ama
    /// dünyada bir şey olmuyordu). Kendi dinleyicisi olmayan sıradan eşyalar için ortak tepki; Update yok, olay gelince çalışır:
    ///  • "Dokunuldu X doldu": X, Canak3B gövdeli bir kapsa (kova, kuş banyosu) içi yarı saydam suyla dolar (gövdenin iç
    ///    profilinden, ağzın biraz altına kadar), içindeki kum gizlenir; şırıltı, damlacıklar.
    ///  • "Dokunuldu X dondu": X'in "Kanat*" parçaları göbeğinin çevresinde vızır vızır döner, yavaşlayıp durur.
    /// </summary>
    public static class OlayGorunumu
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Kur() { Olaylar.Oldu -= Duy; Olaylar.Oldu += Duy; }

        static void Duy(Olay o)
        {
            if (o.tur != OlayTuru.Dokunuldu || string.IsNullOrEmpty(o.esya)) return;
            if (o.yer == "doldu") Doldur(Etkilesimli.Bul(o.esya));
            else if (o.yer == "dondu") Dondur(Etkilesimli.Bul(o.esya));
        }

        static void Doldur(Etkilesimli e)
        {
            if (e == null || e.transform.Find("KapSuyu") != null) return;
            // kendi suyu olanlar (bardak, şişme havuz, su kaldırma, havuz suyu) kendisi gösterir
            if (e.GetComponent<BardakDolu>() != null || e.GetComponent<SismeEsya>() != null || e.GetComponent<SuKaldirma>() != null || e.GetComponent<HavuzSuyu>() != null) return;
            var govde = e.transform.Find("Govde"); var c = govde != null ? govde.GetComponent<Canak3B>() : null;
            if (c == null || c.profil == null || c.profil.Length < 4) return;
            // iç duvar: en geniş noktadan (ağız) sonra gelen noktalar, yukarıdan aşağı
            int enGenis = 0; for (int i = 1; i < c.profil.Length; i++) if (c.profil[i].x > c.profil[enGenis].x) enGenis = i;
            float taban = c.profil[c.profil.Length - 1].y, agiz = c.profil[enGenis].y;
            float suY = Mathf.Lerp(taban, agiz, 0.78f), r = 0f;
            for (int i = enGenis; i < c.profil.Length - 1; i++)
            {
                Vector2 a = c.profil[i], b = c.profil[i + 1];
                if ((a.y - suY) * (b.y - suY) <= 0f && Mathf.Abs(a.y - b.y) > 1e-5f) { r = Mathf.Lerp(a.x, b.x, (suY - a.y) / (b.y - a.y)); break; }
            }
            if (r <= 0.01f) return;
            r -= 0.004f;
            var g = new GameObject("KapSuyu", typeof(MeshFilter), typeof(MeshRenderer)); g.SetActive(false);
            g.transform.SetParent(govde, false);
            var su = g.AddComponent<Canak3B>(); su.golgeVer = false; su.dilim = 24; su.saydam = true;
            float alt = taban + 0.004f, rAlt = Mathf.Max(0.01f, r * 0.8f);
            su.profil = new[] { new Vector2(0f, alt), new Vector2(rAlt, alt), new Vector2(r, suY), new Vector2(0.001f, suY) };
            su.renk = new Color(0.42f, 0.70f, 0.90f, 0.66f);
            g.SetActive(true);
            var kum = e.transform.Find("Kum"); if (kum != null) kum.gameObject.SetActive(false);
            // su yükselir: alttan yukarı büyür
            g.transform.localScale = new Vector3(1f, 0.05f, 1f);
            Tween.ScaleY(g.transform, 1f, 0.7f, Ease.OutQuad);
            var p = govde.TransformPoint(new Vector3(0f, suY, 0f));
            Parcacik.Sac(p + Vector3.up * 0.03f, new Color(0.62f, 0.84f, 0.98f), 8, 0.35f);
            Dunya23Ses.Cal3B("su_dolum", Ses.Tur.Sur, p, 0.7f, 1.1f, 10f);
        }

        static void Dondur(Etkilesimli e)
        {
            if (e == null || e.transform.Find("Model/Kanatlar") != null) return;
            var model = e.transform.Find("Model") ?? e.transform;
            Bounds b = default; bool ilk = true; Transform dugme = null;
            var kanatlar = new System.Collections.Generic.List<Transform>();
            foreach (Transform t in model)
            {
                if (t.name == "Dugme") dugme = t;
                if (!t.name.StartsWith("Kanat")) continue;
                kanatlar.Add(t);
                if (t.TryGetComponent<Renderer>(out var r)) { if (ilk) { b = r.bounds; ilk = false; } else b.Encapsulate(r.bounds); }
            }
            if (kanatlar.Count == 0 || ilk) return;
            var merkez = dugme != null && dugme.TryGetComponent<Renderer>(out var dr) ? dr.bounds.center : b.center;
            var pv = new GameObject("Kanatlar").transform; pv.SetParent(model, false); pv.position = merkez;
            foreach (var k in kanatlar) k.SetParent(pv, true);
            if (dugme != null) dugme.SetParent(pv, true);
            var bas = pv.localRotation;
            // kanatlar modelin önüne (yerel z) bakar: z çevresinde ~8 tur, hızlı başlar, yavaşlayıp durur
            Tween.Custom(pv, 0f, 360f * 8f, 3.2f, (t, a) => t.localRotation = bas * Quaternion.Euler(0f, 0f, a), Ease.OutCubic);
            Ses.Cal3B(Ses.Tur.Firlat, merkez, 0.6f, 1.6f, 10f);
            Titresim.Cal(Titresim.Tur.Hafif);
        }
    }
}
