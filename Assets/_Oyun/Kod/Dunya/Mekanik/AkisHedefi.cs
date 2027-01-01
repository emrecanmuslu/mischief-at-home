using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Akışın (hava/su) hedefi: nişan noktası "yaricap" içinde "sure" kadar tutulunca "Dokunuldu olayEsya olayYer" yayınlanır,
    /// aynı nesnedeki IMekanikSonucu'lara haber verilir; "sonraki" hedef (kimlik, aynı türden) o an etkinleşir. Kaza hedefi de
    /// olabilir (açık kapı: "sulandi"). Kendi Etkilesimli'si yoksa adıyla anılır.
    /// </summary>
    public class AkisHedefi : MonoBehaviour, IBaslangicDurumu
    {
        public static readonly List<AkisHedefi> Hepsi = new();
        public bool hava = true, su = true;
        public float sure = 1f, yaricap = 0.35f;
        public string olayEsya, olayYer = "ufuruldu";
        [Tooltip("Başta kapalı: önceki hedef bitince açılır")]
        public bool etkin = true;
        [Tooltip("Tuzak hedef (ör. açık kapı): otomatik test buna su tutmaz")] public bool tuzak;
        public string sonraki;
        [Tooltip("Tekrar tetiklenebilir (kaza hedefleri değil; bir kez)")]
        public bool bitti;
        [System.NonSerialized] public float birikim;
        /// Dolma oranı 0..1 (2026-12-29: havuzun suyu yükselir; HavuzSuyu). Yalnız akış değerken çağrılır.
        public event System.Action<float> Ilerledi;
        void OnEnable() => Hepsi.Add(this);
        void OnDisable() => Hepsi.Remove(this);
        /// Nişan noktası (yerel): varsayılan kökü; dar boruda (SuKaldirma) borunun ağzı, su yayı oraya iner (2027-01-01, S89).
        [System.NonSerialized] public Vector3 merkezYerel;
        public Vector3 Merkez => transform.TransformPoint(merkezYerel);

        /// Akış bu hedefin üstünde: birikir; süre dolunca tetiklenir (olay, IMekanikSonucu, sonraki hedef). Tetiklendiyse true.
        public bool Biriktir(float dt)
        {
            if (!etkin || bitti) return false;
            birikim += dt;
            Ilerledi?.Invoke(Mathf.Clamp01(birikim / Mathf.Max(0.01f, sure)));
            if (birikim < sure) return false;
            bitti = true;
            foreach (var m in GetComponentsInChildren<IMekanikSonucu>()) m.MekanikBitti(olayYer);
            if (!string.IsNullOrEmpty(sonraki))
                foreach (var s in Hepsi) if (s.name == sonraki || (s.GetComponent<Etkilesimli>() is Etkilesimli e && e.kimlik == sonraki)) s.etkin = true;
            Olaylar.Yayinla(OlayTuru.Dokunuldu, string.IsNullOrEmpty(olayEsya) ? name : olayEsya, olayYer);
            return true;
        }

        /// Yerleşim durumu (2026-12-19): "etkin=0;tuzak=1;olayEsya=..;olayYer=..;sonraki=..;sure=1.2".
        public void BaslangicDurumu(string durum)
        {
            var d = DurumMetni.Ayir(durum);
            if (d.TryGetValue("etkin", out var v)) etkin = DurumMetni.Evet(v);
            if (d.TryGetValue("tuzak", out v)) tuzak = DurumMetni.Evet(v);
            if (d.TryGetValue("olayEsya", out v)) olayEsya = v;
            if (d.TryGetValue("olayYer", out v)) olayYer = v;
            if (d.TryGetValue("sonraki", out v)) sonraki = v;
            if (d.TryGetValue("sure", out v)) sure = DurumMetni.Sayi(v, sure);
            if (d.TryGetValue("hava", out v)) hava = DurumMetni.Evet(v);
            if (d.TryGetValue("su", out v)) su = DurumMetni.Evet(v);
            if (d.TryGetValue("asili", out v) && GetComponent<AsiliIp>() == null) gameObject.AddComponent<AsiliIp>().Kur(DurumMetni.Sayi(v, 2.4f));
            if (d.TryGetValue("suSeviye", out v) && DurumMetni.Evet(v) && GetComponent<HavuzSuyu>() == null) gameObject.AddComponent<HavuzSuyu>().Kur(this);
        }

        /// Akış üstünden çekildi: birikim yavaşça söner.
        public void Sogut(float dt) => birikim = Mathf.Max(0f, birikim - dt * 0.5f);
    }
}
