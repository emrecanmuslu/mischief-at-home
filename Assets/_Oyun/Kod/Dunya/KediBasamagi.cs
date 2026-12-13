using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Kedinin yükseğe çıkarken ara sıçrama noktası (ör. kedi kulesinin alt katı). Konum: basamağın üst yüzeyi.
    /// Etkin olanlar listede tutulur (Find yok); Update yok.
    /// </summary>
    public class KediBasamagi : MonoBehaviour
    {
        public static readonly List<KediBasamagi> Etkinler = new();
        void OnEnable() => Etkinler.Add(this);
        void OnDisable() => Etkinler.Remove(this);
    }
}
