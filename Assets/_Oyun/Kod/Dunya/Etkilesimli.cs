using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Bölüm verisinin adıyla bulduğu dünya nesnesi (eşya, yuva, mobilya). Kimlik prefabda yazılıdır,
    /// bölüm yerleşiminde değiştirilebilir. Etkin olanlar kimliğe göre kayıtlıdır (Find yok).
    /// </summary>
    public class Etkilesimli : MonoBehaviour
    {
        public string kimlik;

        static readonly Dictionary<string, Etkilesimli> kayit = new();

        protected virtual void OnEnable() => Kaydet();
        protected virtual void OnDisable() => KayittanCik();

        void Kaydet() { if (!string.IsNullOrEmpty(kimlik)) kayit[kimlik] = this; }
        void KayittanCik() { if (!string.IsNullOrEmpty(kimlik) && kayit.TryGetValue(kimlik, out var e) && e == this) kayit.Remove(kimlik); }

        public void KimlikAyarla(string yeni)
        {
            if (string.IsNullOrEmpty(yeni) || yeni == kimlik) return;
            KayittanCik(); kimlik = yeni; if (isActiveAndEnabled) Kaydet();
        }

        public static Etkilesimli Bul(string k) => !string.IsNullOrEmpty(k) && kayit.TryGetValue(k, out var e) ? e : null;

        /// Kayıtlı (etkin) bütün nesneler; düşünce balonu bunların üstüne açılmamak için bakar.
        public static Dictionary<string, Etkilesimli>.ValueCollection Tumu => kayit.Values;

        static readonly List<Etkilesimli> onarTampon = new();

        /// Yerleşim bitince kaydı boş kalan kimlikleri onarır (Seviye 23 hatası, 2026-12-14): aynı prefabdan ikinci kopya önce
        /// prefabın kimliğiyle kaydolup birincinin kaydını ezer, sonra yeni kimliğe çevrilince o kaydı siler ("rulo" bulunamıyordu).
        /// Bölüm kurulurken bir kez çağrılır.
        public static void KayitOnar(Transform kok)
        {
            kok.GetComponentsInChildren(onarTampon);
            foreach (var e in onarTampon)
                if (e.isActiveAndEnabled && !string.IsNullOrEmpty(e.kimlik) && !kayit.ContainsKey(e.kimlik)) kayit[e.kimlik] = e;
            onarTampon.Clear();
        }

        /// İpucu parlaması.
        public virtual void Vurgu(bool acik) { }

        /// Çocuğun bu nesneye uzanmak için duracağı yer (yerde, nesnenin çocuğa bakan yanında).
        /// Yürüyen nesne (IVarisYeri, ör. pil takılınca yürüyen robot) duracağı yere göre hesaplanır.
        public virtual Vector3 Yaklasma(Vector3 kimden, float mesafe)
        {
            var p = TryGetComponent<IVarisYeri>(out var vy) ? vy.VarisYeri : transform.position; var d = kimden - p; d.y = 0;
            if (d.sqrMagnitude < 0.0001f) d = Vector3.back;
            return new Vector3(p.x, 0, p.z) + d.normalized * mesafe;
        }
    }
}
