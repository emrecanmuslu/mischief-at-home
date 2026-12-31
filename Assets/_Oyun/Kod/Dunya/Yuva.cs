using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Eşyanın bırakılabileceği yer (raf, kanepe, yer). Nokta yuva: eşya tam yerine oturur.
    /// Serbest yuva: eşya bırakıldığı noktada kalır (yer, kanepe oturağı). Eşya bırakılınca "Konuldu" yayınlanır.
    /// </summary>
    public class Yuva : Etkilesimli, IBaslangicDurumu
    {
        /// Yerleşim durumu (2026-12-29, S69): "gom=1" — konan eşya kabın içine (çamaşırın altına) gömülür, görünmez (YuvayaGom).
        public void BaslangicDurumu(string durum)
        {
            if (string.IsNullOrEmpty(durum) || (!durum.Contains("gom=") && !durum.Contains("miknatis="))) return;
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("gom", out var v) && DurumMetni.Evet(v) && GetComponent<YuvayaGom>() == null) gameObject.AddComponent<YuvayaGom>();
            if (d.TryGetValue("miknatis", out v)) miknatis = DurumMetni.Sayi(v, 0.4f);
        }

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
        [Tooltip("Takma yeri (pil yuvası): eşya üstüne gelince çocuğa verir gibi \"Tak!\" balonu çıkar; doğru eşya takılır, yanlışında çarpı (kullanıcı isteği 2026-12-14)")]
        public bool verBalonu;
        [Tooltip("İpucunda parlayan işaret (yoksa gizli)")]
        public Transform isaret;
        [Tooltip("Alçak kabın mıknatısı (2026-12-29, kullanıcı bulgusu S71: kova sandığın içine konamıyordu): >0 ise eşya kabın üstüne bu\n" +
            "yatay uzaklıkta (m) bırakılınca kabın ortasına çekilip içine oturur (kenara takılmaz). Durumda \"miknatis=\"")]
        public float miknatis;

        /// Oturan eşyanın açısı (mobil test 3, S20 ve bütün yuvalar). Otomatik: nokta yuvada eşya yuvanın yönüne döner ('donusAdimi'
        /// 360 = tek doğru açı: eşyanın önü mobilyanın önüne bakar; 180 = önü/arkası fark etmez; eşyanın şimdiki yönüne en yakın adım
        /// seçilir); takma yerinde (verBalonu: pil) doğduğu açı. Serbest yuvada (raf, sepet; yer değil) durunca yuvanın eksenlerine
        /// en yakın 90° adıma kısaca döner. Dogdugu = bölüm başındaki açı (eski davranış). Serbest = yalnız dikleşir, yön değişmez.
        /// Duvar yuvası her zaman kendi yönünü verir.
        public enum AciKipi { Otomatik, Dogdugu, Serbest }
        [Tooltip("Oturan eşyanın açısı: Otomatik = yuvanın yönüne döner (serbest yuvada en yakın 90°); takma yerinde doğduğu açı")]
        public AciKipi aciKipi;
        [Tooltip("Nokta yuvada hizalama adımı (derece): 360 = tek doğru açı, 180 = iki yön, 90 = dört yön")]
        public float donusAdimi = 360f;

        public Quaternion HedefAci(SurukleEsya e, Quaternion simdi, Quaternion dik)
        {
            if (duvar) return transform.rotation;
            if (aciKipi == AciKipi.Dogdugu || (aciKipi == AciKipi.Otomatik && verBalonu)) return dik;
            var de = dik.eulerAngles; float yaw = simdi.eulerAngles.y;
            float adim = serbest ? 90f : donusAdimi;
            if (aciKipi == AciKipi.Otomatik && adim > 0f)
            {
                float baz = transform.eulerAngles.y + (e != null ? e.yuvaAciOfseti : 0f);
                yaw = baz + Mathf.Round(Mathf.DeltaAngle(baz, yaw) / adim) * adim;
            }
            return Quaternion.Euler(de.x, yaw, de.z);
        }

        [System.NonSerialized] public SurukleEsya dolu;
        public static readonly List<Yuva> Hepsi = new();
        Vector3 isaretOlcek; Tween vurguTw;

        Vector3 duvarNormali; bool normalVar;

        void Awake() { if (isaret != null) { isaretOlcek = isaret.localScale; isaret.gameObject.SetActive(false); } }

        /// Modelin yalnız görüntüsü kullanılırken (Evim kopyası, katalog resmi, boyut ölçümü) Yuva işaret halkaları gizlenir:
        /// oyun bileşenleri sökülünce Awake çalışmaz, halka açık kalır ve boyut hesabına girer. Yuva bileşenleri sökülmeden önce çağrılır.
        public static void IsaretleriGizle(GameObject kok)
        {
            if (kok == null) return;
            foreach (var y in kok.GetComponentsInChildren<Yuva>(true))
                if (y.isaret != null && !y.transform.IsChildOf(y.isaret)) y.isaret.gameObject.SetActive(false);
        }

        /// Duvar yuvasının durduğu yüzeyin normali (odaya bakan): bir kez, yakındaki dik yüzeye dört yatay ışınla bulunur.
        Vector3 DuvarNormali()
        {
            if (normalVar) return duvarNormali;
            normalVar = true;
            float enYakin = 0.35f; var p = transform.position;
            foreach (var y in new[] { Vector3.right, Vector3.left, Vector3.forward, Vector3.back })
                foreach (var h in Physics.RaycastAll(p - y * 0.1f, y, 0.45f, ~0, QueryTriggerInteraction.Ignore))
                {
                    if (Mathf.Abs(h.normal.y) > 0.3f || Vector3.Dot(h.normal, y) > -0.5f) continue;
                    if (h.rigidbody != null && !h.rigidbody.isKinematic) continue; // sürüklenen eşya değil
                    float d = h.distance - 0.1f; if (Mathf.Abs(d) >= enYakin) continue;
                    enYakin = Mathf.Abs(d); duvarNormali = h.normal;
                }
            return duvarNormali;
        }
        protected override void OnEnable() { base.OnEnable(); Hepsi.Add(this); }
        protected override void OnDisable() { base.OnDisable(); Hepsi.Remove(this); dolu = null; }

        public bool Kabul(string esya) => kabul == null || kabul.Length == 0 || System.Array.IndexOf(kabul, esya) >= 0;

        /// Eşya buraya konabilir mi; konarsa nereye oturur.
        public bool Uygun(SurukleEsya e, Vector3 yer, out Vector3 oturma)
        {
            oturma = yer;
            if (!Kabul(e.kimlik) || (!serbest && dolu != null && dolu != e)) return false;
            var p = transform.position;
            if (duvar)
            {
                oturma = p;
                // eşya duvara dayanınca oda sınırı ve parmak ışını onu duvarın biraz önünde tutar: derinlik sayılmaz,
                // yalnız duvar yüzeyi boyunca uzaklık (eşyanın ortası) bakılır (2026-12-13, Seviye 4 defter yapışmıyordu)
                var n = DuvarNormali();
                if (n == Vector3.zero) return Vector3.Distance(e.transform.position, p) < yaricap;
                var d = e.transform.position + Vector3.up * (e.boy * 0.5f) - p;
                float derin = Vector3.Dot(d, n);
                return derin > -0.15f && derin < 0.75f && (d - n * derin).magnitude < yaricap;
            }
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
                bool kap = y.miknatis > 0f; // alçak kap (sandık): yerden de çeker, ortasına oturtur
                if ((!kap && p.y < 0.2f) || pos.y < p.y - 0.15f || pos.y > p.y + (kap ? 1.4f : 0.8f)) continue;
                Vector3 h;
                if (kap) h = p;
                else if (y.serbest)
                {
                    var yerel = y.transform.InverseTransformPoint(pos);
                    h = y.transform.TransformPoint(new Vector3(Mathf.Clamp(yerel.x, -y.alan.x * 0.7f, y.alan.x * 0.7f), 0f, Mathf.Clamp(yerel.z, -y.alan.y * 0.7f, y.alan.y * 0.7f)));
                }
                else h = p;
                float uz = new Vector2(pos.x - h.x, pos.z - h.z).magnitude;
                if (uz > (kap ? y.miknatis : 0.3f) || uz >= enUz) continue;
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
            // Revize 6: işaret çocuğun/mobilyanın arkasında kalsa da örtülen kısmı yarı saydam görünür (bir kez eklenir)
            if (acik) UstteCizim.Ekle(isaret, new Color(1f, 0.84f, 0.42f, 0.55f));
            if (acik) vurguTw = Tween.Scale(isaret, isaretOlcek * 1.25f, 0.5f, Ease.InOutSine, -1, CycleMode.Yoyo, useUnscaledTime: true);
        }
    }
}
