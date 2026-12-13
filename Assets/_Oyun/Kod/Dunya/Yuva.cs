using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Eşyanın bırakılabileceği yer (raf, kanepe, yer). Nokta yuva: eşya tam yerine oturur.
    /// Serbest yuva: eşya bırakıldığı noktada kalır (yer, kanepe oturağı). Eşya bırakılınca "Konuldu" yayınlanır.
    /// </summary>
    public class Yuva : Etkilesimli
    {
        [Tooltip("Kabul ettiği eşya kimlikleri; boş = hepsi")]
        public string[] kabul;
        [Tooltip("Nokta yuva: konacak nokta bu yarıçap içindeyse oturur (metre)")]
        public float yaricap = 0.5f;
        [Tooltip("Serbest yuva: bırakıldığı yerde kalır; alan yarı genişlik (x, z)")]
        public bool serbest;
        public Vector2 alan = new(1, 1);
        [Tooltip("Buraya konan eşya bir daha alınamaz")]
        public bool kalici;
        [Tooltip("Duvardaki yuva (priz): eşyanın kendisi bu yarıçap içine getirilince oturur; yuvanın yönünü alır")]
        public bool duvar;
        [Tooltip("İpucunda parlayan işaret (yoksa gizli)")]
        public Transform isaret;

        [System.NonSerialized] public SurukleEsya dolu;
        public static readonly List<Yuva> Hepsi = new();
        Vector3 isaretOlcek; Tween vurguTw;

        void Awake() { if (isaret != null) { isaretOlcek = isaret.localScale; isaret.gameObject.SetActive(false); } }
        protected override void OnEnable() { base.OnEnable(); Hepsi.Add(this); }
        protected override void OnDisable() { base.OnDisable(); Hepsi.Remove(this); dolu = null; }

        public bool Kabul(string esya) => kabul == null || kabul.Length == 0 || System.Array.IndexOf(kabul, esya) >= 0;

        /// Eşya buraya konabilir mi; konarsa nereye oturur.
        public bool Uygun(SurukleEsya e, Vector3 yer, out Vector3 oturma)
        {
            oturma = yer;
            if (!Kabul(e.kimlik) || (!serbest && dolu != null && dolu != e)) return false;
            var p = transform.position;
            if (duvar) { oturma = p; return Vector3.Distance(e.transform.position, p) < yaricap; }
            if (Mathf.Abs(yer.y - p.y) > 0.25f) return false;
            if (serbest)
            {
                var yerel = transform.InverseTransformPoint(yer);
                return Mathf.Abs(yerel.x) <= alan.x && Mathf.Abs(yerel.z) <= alan.y;
            }
            oturma = p;
            return new Vector2(yer.x - p.x, yer.z - p.z).magnitude < yaricap;
        }

        /// Bırakılan noktaya en uygun yuva: nokta yuvalar serbestlerden önce gelir.
        public static Yuva Bul(SurukleEsya e, Vector3 yer, out Vector3 oturma)
        {
            // nokta yuvalar serbestlerden önce; serbestler arasında küçük alan (halı) büyükten (yer) önce
            Yuva en = null; oturma = yer;
            if (e == null) return null;
            foreach (var y in Hepsi)
            {
                if (!y.Uygun(e, yer, out var o)) continue;
                if (en == null || Once(y, en)) { en = y; oturma = o; }
            }
            return en;
        }

        static bool Once(Yuva a, Yuva b)
        {
            if (a.serbest != b.serbest) return !a.serbest;
            return a.serbest && a.alan.x * a.alan.y < b.alan.x * b.alan.y;
        }

        public override void Vurgu(bool acik)
        {
            if (isaret == null) return;
            vurguTw.Stop(); isaret.localScale = isaretOlcek;
            isaret.gameObject.SetActive(acik);
            if (acik) vurguTw = Tween.Scale(isaret, isaretOlcek * 1.25f, 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo);
        }
    }
}
