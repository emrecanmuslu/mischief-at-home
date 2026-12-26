using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (A3b, 2026-12-22, kullanıcı kararı "iki oda"): Dünya 2/3'ün KAM 2 yan odası artık yalnız bir kamera
    /// değil, ikinci bir oda. Odaların sürükleme kutuları burada tutulur (0 = ana oda, 1.. = yan odalar); KAM düğmesine sürüklenen
    /// eşya öbür odanın kutusuna devredilir (KameraDegistirici), çocuk kapıdan öbür odaya yürür (gecit, BolumYoneticisi.Gecit.cs).
    public partial class BolumYoneticisi
    {
        readonly List<Vector4> odaKutulari = new();
        /// Yan odanın sürükleme kutusu yarı genişliği (iç duvar yüzü 1,6 m; eşya duvara 10 cm payla yaklaşır).
        public const float YanOdaYari = 1.5f;

        /// Odaların sürükleme kutuları (x en az/en çok, z en az/en çok): 0 ana oda, sonrakiler yan odalar.
        public IReadOnlyList<Vector4> OdaKutulari => odaKutulari;

        void OdalariKur(BolumVerisi v, List<Vector3> yanOdalar)
        {
            odaKutulari.Clear();
            odaKutulari.Add(v.odaSiniri);
            foreach (var k in yanOdalar) odaKutulari.Add(new Vector4(k.x - YanOdaYari, k.x + YanOdaYari, k.z - YanOdaYari, k.z + YanOdaYari));
        }

        static bool KutuIcinde(Vector4 b, Vector3 p, float pay) => p.x >= b.x - pay && p.x <= b.y + pay && p.z >= b.z - pay && p.z <= b.w + pay;

        /// Noktanın bulunduğu oda (yan odalar önce; hiçbirinde değilse ana oda, 0). Geçitli bölümde kapı eşiğinin payı çocuğun
        /// görünürlüğüyle aynıdır (GecitteMi): eşikte görünen çocuk o odada sayılır, kamera boş odaya dönmez.
        public int OdaNo(Vector3 p)
        {
            for (int i = 1; i < odaKutulari.Count; i++)
                if (KutuIcinde(odaKutulari[i], p, gecitVar && i < gecitKapi.Length && gecitKapi[i] != null ? gecitKapi[i].pay : 0.12f)) return i;
            return 0;
        }

        /// Nokta hiçbir odanın içinde değil (iki oda arasındaki geçit boşluğu; duvar yüzünden 'pay' kadar dışarıda).
        public bool OdaDisinda(Vector3 p, float pay = 0.08f)
        {
            if (odaKutulari.Count == 0) return false;
            if (KutuIcinde(odaKutulari[0], p, pay)) return false;
            for (int i = 1; i < odaKutulari.Count; i++) if (KutuIcinde(odaKutulari[i], p, 0.1f + pay)) return false;
            return true;
        }

        public Vector4 OdaKutusu(int no) => no >= 0 && no < odaKutulari.Count ? odaKutulari[no] : (Veri != null ? Veri.odaSiniri : new Vector4(-2.5f, 2.5f, -2.5f, 2.5f));

        /// Kameranın gösterdiği oda: odağı (yoksa kendi yeri) hangi odadaysa.
        public int KameraOdasi(Vector3 yer, Vector3 odak) => OdaNo(odak != Vector3.zero ? odak : yer);

        /// Sıradaki ipucu adımı bir eşyayı öbür odadaki bir yere koymaksa o eşya (ve yerin odası); değilse null.
        public SurukleEsya OdalarArasiAdim(out int hedefOda)
        {
            hedefOda = -1;
            if (!aktif || durum == null || odaKutulari.Count < 2) return null;
            var adimlar = Adimlar(durum); if (adimlar.Length == 0) return null;
            int si = SiradakiAdim(adimlar); if (si < 0) return null;
            var a = adimlar[si];
            if (string.IsNullOrEmpty(a.yer) || AdimTamam(a)) return null;
            if (IpucuEsyasi(a.esya) is not SurukleEsya e || !e.Suruklenebilir) return null;
            var y = a.yer == "cocuk" ? (cocuk != null ? cocuk.transform : null) : Etkilesimli.Bul(a.yer)?.transform;
            if (y == null) return null;
            hedefOda = OdaNo(y.position);
            return hedefOda != EsyaOdasi(e) ? e : null;
        }

        /// Eşyanın sürükleme kutusu hangi odanın (kutusu eşleşmiyorsa bulunduğu yere göre).
        public int EsyaOdasi(SurukleEsya e)
        {
            for (int i = 0; i < odaKutulari.Count; i++) if (odaKutulari[i] == e.odaSiniri) return i;
            return OdaNo(e.transform.position);
        }
    }
}
