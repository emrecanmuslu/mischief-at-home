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

        /// Bırakma mıknatısı (kullanıcı 2026-12-13): yüksekteki bir yuvaya (kule tepesi, raf, dolap üstü) yakın bırakılan eşya,
        /// aşağı ışın kenardan kaçıp yere düşse bile o yuvaya çekilir. Eşya yuvanın biraz altında ile 0,8 m üstü arasında,
        /// yatayda en çok 0,3 m uzakta olmalı. Serbest yuvada nokta alanın içine kıstırılır.
        public static Yuva Miknatis(SurukleEsya e, Vector3 pos, out Vector3 nokta)
        {
            Yuva en = null; nokta = pos; float enUz = float.MaxValue;
            if (e == null) return null;
            foreach (var y in Hepsi)
            {
                if (y.duvar || !y.Kabul(e.kimlik) || (!y.serbest && y.dolu != null && y.dolu != e)) continue;
                var p = y.transform.position;
                if (p.y < 0.2f || pos.y < p.y - 0.15f || pos.y > p.y + 0.8f) continue;
                Vector3 h;
                if (y.serbest)
                {
                    var yerel = y.transform.InverseTransformPoint(pos);
                    h = y.transform.TransformPoint(new Vector3(Mathf.Clamp(yerel.x, -y.alan.x * 0.7f, y.alan.x * 0.7f), 0f, Mathf.Clamp(yerel.z, -y.alan.y * 0.7f, y.alan.y * 0.7f)));
                }
                else h = p;
                float uz = new Vector2(pos.x - h.x, pos.z - h.z).magnitude;
                if (uz > 0.3f || uz >= enUz) continue;
                enUz = uz; en = y; nokta = h;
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
