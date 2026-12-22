using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// KAM 2 yan odasının teması (A3b, 2026-12-22). Yan oda prefabında (Mobilya/D2_YanOda) her tema ayrı bir grup ("Tema_balkon",
    /// "Tema_kiler"...): zemin, görünen iki duvar ve o odaya özgü süsler. Yerleşim durumu "tema=ad" ise o grup açılır, öbürleri
    /// kapatılıp yok edilir. Kapalı grup hiç ağ üretmez (Kutu3B ağını OnEnable'da kurar), yani seçilmeyen temalar yük getirmez.
    /// Tema verilmezse prefabdaki varsayılan grup ("Tema_oda") kalır. Update yok.
    /// </summary>
    public class YanOdaTema : MonoBehaviour, IBaslangicDurumu
    {
        [Tooltip("Tema grupları (adları \"Tema_<ad>\")")]
        public Transform[] temalar;

        public void BaslangicDurumu(string durum)
        {
            if (DurumMetni.Ayir(durum).TryGetValue("tema", out var ad) && !string.IsNullOrEmpty(ad)) Sec(ad);
        }

        /// Verilen temayı açar, öbürlerini kapatır (oyunda yok eder). Bilinmeyen ad: hiçbir şey değişmez.
        public void Sec(string ad)
        {
            if (temalar == null) return;
            Transform secilen = null;
            foreach (var t in temalar) if (t != null && t.name == "Tema_" + ad) secilen = t;
            if (secilen == null) { Debug.LogWarning("[YanOdaTema] bilinmeyen tema: " + ad); return; }
            foreach (var t in temalar)
            {
                if (t == null) continue;
                bool ac = t == secilen;
                t.gameObject.SetActive(ac);
                if (!ac && Application.isPlaying) Destroy(t.gameObject);
            }
        }
    }
}
