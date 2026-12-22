using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Odanın ortam sesi (ses entegrasyonu 2026-12-22): gündüz bahçe, balkon ve verandada uzaktan çocuk oyun sesleri (döngü, odanın
    /// arkasındaki manzaradan); plaj avlusunda ara ara kıyıya vuran dalga (4 çeşit, art arda aynısı değil), denize uzaktan bakan
    /// verandada aynı dalgalar kısık ve seyrek. Ses kaynağı arka manzara resminin (Manzara_Arka) önünde, deniz/bahçe ufku hizasındadır.
    /// Bölüm kökünün çocuğudur, bölümle silinir; Esc'te AudioListener ve zaman ölçeğiyle durur. Update yok (döngü DonguSesi,
    /// dalgalar Tween.Delay zinciri).
    /// </summary>
    public sealed class OrtamSesi : MonoBehaviour
    {
        DonguSesi dongu; Tween dalgaTw; float dalgaSes, aralikAlt, aralikUst;

        public static void Kur(Transform bolumKok, GameObject oda, bool gece)
        {
            if (bolumKok == null || oda == null) return;
            string ad = oda.name;
            bool plaj = ad.StartsWith("PlajAvlu");
            bool veranda = ad.StartsWith("Veranda");
            // karar 2026-12-22: bahçe sesi Bahçe + Balkon + Veranda'da, yalnız gündüz; dalga denize bakan plaj avlusu ve verandada
            bool bahce = !gece && (ad.StartsWith("Bahce") || ad.StartsWith("Balkon") || veranda);
            bool dalga = plaj || veranda;
            if (!bahce && !dalga) return;

            var g = new GameObject("OrtamSesi");
            g.transform.SetParent(bolumKok, false);
            // kaynak: arka manzara yönünde, yer hizasından biraz yukarı (resimde deniz/bahçe ufku orada). Bahçe ve veranda: resmin yarım metre
            // önü (uzak); plaj: kıyı çizgisi avlunun hemen arkasında, odanın ortasından 4 m (dalgalar yakından gelir). Manzara yoksa +z.
            var oda0 = oda.transform.position;
            var manzara = oda.transform.Find("Manzara_Arka");
            Vector3 yon = manzara != null ? manzara.position - oda0 : oda.transform.forward; yon.y = 0f;
            yon = yon.sqrMagnitude > 0.01f ? yon.normalized : Vector3.forward;
            float uzak = plaj ? 4f : manzara != null ? Mathf.Max(1f, new Vector2(manzara.position.x - oda0.x, manzara.position.z - oda0.z).magnitude - 0.5f) : 6f;
            g.transform.position = oda0 + yon * uzak + Vector3.up * 1.2f;

            var o = g.AddComponent<OrtamSesi>();
            if (bahce) { o.dongu = new DonguSesi(g.transform, "Sesler/OrtamBahce", veranda ? 0.65f : 0.85f, 8f, 40f); o.dongu.Ac(2f, false); }
            if (dalga)
            {
                // plaj: kıyı birkaç metrede, dalgalar sık ve dolgun; veranda: deniz ağaçların ardında, seyrek ve kısık
                o.dalgaSes = 0.6f; o.aralikAlt = plaj ? 3.5f : 6f; o.aralikUst = plaj ? 6f : 10f; // ölçüldü 2026-12-22: plaj ≈ −30, veranda (uzak kaynak) ≈ −37
                o.Dalga(Random.Range(0.5f, 1.5f));
            }
        }

        void Dalga(float sn)
        {
            dalgaTw.Stop();
            dalgaTw = Tween.Delay(this, sn, o =>
            {
                if (!o.isActiveAndEnabled) return;
                Ses.Cal3B(Ses.Tur.Dalga, o.transform.position + new Vector3(Random.Range(-2f, 2f), 0f, 0f), o.dalgaSes, Random.Range(0.95f, 1.05f), 40f);
                o.Dalga(Random.Range(o.aralikAlt, o.aralikUst));
            });
        }

        void OnDisable() { dalgaTw.Stop(); dongu?.Durdur(); }
    }
}
