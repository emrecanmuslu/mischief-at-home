using System.Collections.Generic;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Toplama sayacı (Dünya 1 · Sv33 "Yastık Adası", 2026-12-14): birkaç eşyanın hepsi "toplanmış" yerlerden birine konunca
    /// tek bir olay yayınlar: "Dokunuldu kimlik → toplandi" (ör. üç küp oyuncak sepetinde / yüksekte → "kupler toplandi").
    /// Biri yeniden alınır ya da başka yere konursa "Dokunuldu kimlik → dagildi". Bölüm verisi bunu tek bir geçişle karşılar.
    /// Görünmez; sahnede bir kez durur. Update yok: yalnız olay dinler.
    /// </summary>
    public class B5_Toplayici : Etkilesimli
    {
        [Tooltip("Toplanacak eşyaların kimlikleri")]
        public string[] esyalar = { "kup1", "kup2", "kup3" };
        [Tooltip("Toplanmış sayılan yerler (yuva kimlikleri ya da 'yuksek')")]
        public string[] yerler = { "oyuncakSepeti" };

        readonly HashSet<string> toplanan = new();
        bool tamam;

        protected override void OnEnable()
        {
            base.OnEnable();
            toplanan.Clear(); tamam = false;
            Olaylar.Oldu += OlayGeldi;
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Olaylar.Oldu -= OlayGeldi;
        }

        void OlayGeldi(Olay o)
        {
            if (o.tur != OlayTuru.Konuldu && o.tur != OlayTuru.Alindi && o.tur != OlayTuru.Kirildi) return;
            if (string.IsNullOrEmpty(o.esya) || System.Array.IndexOf(esyalar, o.esya) < 0) return;
            bool icinde = o.tur == OlayTuru.Konuldu && System.Array.IndexOf(yerler, o.yer) >= 0;
            if (icinde) toplanan.Add(o.esya); else toplanan.Remove(o.esya);
            bool simdi = toplanan.Count >= esyalar.Length;
            if (simdi == tamam) return;
            tamam = simdi;
            if (tamam)
            {
                // son eşya da yerinde: küçük bir sevinç (ışıltı), sonra olay
                var son = Bul(o.esya);
                if (son != null)
                {
                    Ses.Cal3B(Ses.Tur.Isilti, son.transform.position, 0.6f, 1.1f, 8f);
                    Parcacik.Sac(son.transform.position + Vector3.up * 0.15f, new Color(1f, 0.88f, 0.55f), 6, 0.3f);
                }
                Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "toplandi");
            }
            else Olaylar.Yayinla(OlayTuru.Dokunuldu, kimlik, "dagildi");
        }
    }
}
