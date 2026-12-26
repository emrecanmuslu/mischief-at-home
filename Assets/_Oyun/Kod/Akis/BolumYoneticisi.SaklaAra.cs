using System;
using System.Collections.Generic;
using PrimeTween;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace Yaramaz
{
    /// BolumYoneticisi parçası (2026-12-16 mimari ayrıştırma): sakla-ara.
    public partial class BolumYoneticisi
    {
        // ---------------- sakla-ara (sistem 7, Bölüm 2, 2026-12-14) ----------------
        // Çocuk arama yerlerini sırayla gezer: her yerde balonda o yerin simgesi, hareketi (eğilip altına bakar, uzanır); eşya o yerin
        // yakınındaysa bulur (bulunca kazası). Liste bitince etrafına bakar: eşya açıktaysa (kapalı kapta / aklına gelmeyen yerde değil,
        // oyuncunun elinde değil) görür ve alır (yüksekteyse tabureyle tırmanır); yoksa vazgeçer, somurtur: başarı.
        // Oyuncu arama sürerken eşyayı başka yere (ör. az önce bakılan yere) taşıyabilir: her yerde o anki konum yoklanır.
        void AramaAdimi(Durum d, int i)
        {
            if (!aktif || durum != d) return;
            if (i >= d.arama.Length) { AramaSonu(d); return; }
            var a = d.arama[i];
            var yer = Etkilesimli.Bul(a.yer);
            if (yer == null) { AramaAdimi(d, i + 1); return; }
            cocuk.Niyet(a.simge != null ? a.simge : d.niyetSimge, d.niyetRenk);
            cocuk.ilgiHedef = yer.transform;
            var nokta = yer.Yaklasma(cocuk.transform.position, a.yaklasma);
            cocuk.Yuru(nokta, 0f, d.kosar, d.hizCarpani).ChainCallback(this, t =>
            {
                if (!t.aktif || t.durum != d) return;
                float s = t.cocuk.Eylem(a.hareket, yer.transform.position);
                Tween.Delay(t, Mathf.Max(0.9f, s * 0.6f), u =>
                {
                    if (!u.aktif || u.durum != d) return;
                    if (u.AramadaBuldu(d, a, yer.transform.position)) { u.AramaBuldu(d); return; }
                    Tween.Delay(u, Mathf.Max(0.3f, s * 0.4f), w => w.AramaAdimi(d, i + 1));
                });
            });
        }

        /// Aranan eşya gizli mi (aklına gelmeyen yerde, kapalı kapta ya da oyuncunun elinde)?
        bool Gizlide(Durum d, SurukleEsya e)
        {
            if (e == null || e.kirikMi || !e.gameObject.activeInHierarchy || e.Tutuluyor || e.kilitli) return true;
            return d.saklanma != null && sonYer.TryGetValue(d.aranan, out var y) && System.Array.IndexOf(d.saklanma, y) >= 0;
        }

        bool AramadaBuldu(Durum d, AramaAdim a, Vector3 yer)
        {
            var e = Etkilesimli.Bul(d.aranan) as SurukleEsya;
            if (Gizlide(d, e)) return false;
            var f = e.transform.position - yer; f.y = 0f;
            return f.magnitude <= a.yaricap;
        }

        void AramaBuldu(Durum d)
        {
            var e = Etkilesimli.Bul(d.aranan) as SurukleEsya;
            bool yuksek = e != null && e.transform.position.y >= SurukleEsya.YetismeYuksekligi - 0.2f && !string.IsNullOrEmpty(d.buluncaYuksek);
            cocuk.Heyecanlan();
            var k = yuksek ? d.buluncaYuksek : d.bulunca;
            Tween.Delay(this, 0.7f, t => { if (t.aktif && t.durum == d) t.KazaYap(k); });
        }

        /// Liste bitti: son kez etrafına bakar; görürse alır, göremezse vazgeçer (başarı).
        void AramaSonu(Durum d)
        {
            cocuk.ilgiHedef = null;
            cocuk.Hareket("EtrafaBak", 0.2f);
            Tween.Delay(this, 1.6f, t =>
            {
                if (!t.aktif || t.durum != d) return;
                var e = Etkilesimli.Bul(d.aranan) as SurukleEsya;
                if (!t.Gizlide(d, e)) { t.AramaBuldu(d); return; }
                // anne geliyorsa: bulamadı, somurtup kanepede bekler; başarıyı annenin gelişi verir
                if (t.anneAktif)
                {
                    t.cocuk.BalonGizle(); t.cocuk.Hareket("Somurt", 0.2f);
                    Ses.Cal3B(Ses.Tur.CocukRet, t.cocuk.SesKonumu, 0.7f, 0.98f, 10f);
                    return;
                }
                // bulamadı: somurtur, omuz silker; bölüm biter
                t.aktif = false; t.durum = null; t.Kilitle(); t.IpucuKapat(); t.sonucSuruyor = true;
                if (t.evKamerasi != null) t.evKamerasi.SonucOdak(true);
                t.cocuk.BalonGizle();
                t.cocuk.Hareket("Somurt", 0.2f);
                Ses.Cal3B(Ses.Tur.CocukRet, t.cocuk.SesKonumu, 0.7f, 0.98f, 10f);
                if (d.bitis != null && !string.IsNullOrEmpty(d.bitis.turkce)) t.BasariYazisi = d.bitis;
                Tween.Delay(t, 1.8f, u => u.Kutlayip());
            });
        }
    }
}
