using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Aletin değeceği tam nokta (2026-12-29, kullanıcı bulgusu S68/S70: hangi vidanın söküldüğü anlaşılmıyordu). Alet şartlı pencere
    /// (PopUpTetik alet=) başlarken kendi nesnesine eklenir: sürüklenen alet bu noktaya yaklaşınca yeşil alet simgesi tam vidanın
    /// üstünde çıkar ve yalnız o parça parlar (bütün nesne değil). Update yok.
    /// </summary>
    public class AletNoktasi : MonoBehaviour, IKesimHedefi
    {
        [Tooltip("Parlayacak parçaların adı (ör. robotun sırtı: Govde); boş: nesnenin bütün görselleri")]
        public string parcaAdi = "";

        public Vector3 KesimNoktasi => transform.position;

        public void KesimParcalari(List<Renderer> liste)
        {
            liste.Clear();
            var kok = GetComponentInParent<Etkilesimli>() is Etkilesimli e ? e.transform : transform;
            foreach (var r in kok.GetComponentsInChildren<Renderer>())
                if (string.IsNullOrEmpty(parcaAdi) || r.name == parcaAdi) liste.Add(r);
            if (liste.Count == 0) kok.GetComponentsInChildren(liste);
        }
    }
}
