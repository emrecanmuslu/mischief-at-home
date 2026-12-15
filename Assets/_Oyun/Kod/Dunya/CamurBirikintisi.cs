using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Bahçedeki çamur birikintisi (Seviye 9, 2026-12-14): kazanın "önce" uğrağı. Çocuk zıplayınca ayakları çamurlanır
    /// (BahceSuyu.Bulan) ve kahverengi damlalar sıçrar. Update yok.
    /// </summary>
    public class CamurBirikintisi : Etkilesimli, IVarisTepkisi
    {
        public Color camurRengi = new(0.42f, 0.29f, 0.18f);

        public void CocukVardi()
        {
            Parcacik.Sac(transform.position + Vector3.up * 0.08f, camurRengi, 14, 0.7f);
            Ses.Cal3B(Ses.Tur.Camur, transform.position, 0.9f, Random.Range(0.92f, 1.08f), 10f); // şapırtı
            var s = GetComponentInParent<BahceSuyu>();
            if (s != null) s.Bulan();
        }
    }
}
