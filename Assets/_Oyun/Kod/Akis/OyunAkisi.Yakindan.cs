using System.Collections.Generic;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// "Yakından bak" akışı (kullanıcı kararı 2026-12-14): bölüm oynanırken etkileşimli nesneye kısa dokunuş yakın bakışı açar,
    /// açıkken her şey durur (oyun zamanı 0: çocuk, ağır çekim sayacı, fizik; molanın yolu), kapanınca kaldığı yerden sürer.
    /// Çalışan bir nesneye (dolap, vana, düğme) bu seviyede bir kez bakıldıysa sonraki kısa dokunuş onu doğrudan çalıştırır
    /// (önce bak, sonra kullan; saat/şalter gibi art arda dokunulan nesnelerde akış bozulmaz). Sürüklenen eşyalar her dokunuşta açılır.
    /// Öğretici: 2. ve 3. seviyede (1. seviye yalnız sürüklemeyi öğretir, 2026-12-15), oyuncu yakın bakışı hiç açmadıysa bir eşyanın
    /// üstünde "Bir eşyaya dokun: yakından bak" balonu.
    /// </summary>
    public partial class OyunAkisi
    {
        [Header("Yakından bak (2026-12-14)")]
        public YakinBakis yakinBakis;

        readonly HashSet<Component> bakilanlar = new();
        float yakinEskiZaman = 1f; bool yakinAcik;
        const string KYakinOgrendi = "yakin.ogrendi", KYakinIpucu = "yakin.ipucuSayisi";

        void YakinBagla() { Dokunma.YakindanIstegi = YakindanIste; }
        void YakinBirak() { if (Dokunma.YakindanIstegi == (System.Func<Component, bool>)YakindanIste) Dokunma.YakindanIstegi = null; }

        /// Yeni seviye (ya da Tekrar): bakılan nesneler unutulur.
        void YakinSifirla() { bakilanlar.Clear(); }

        bool YakindanIste(Component c)
        {
            if (c == null || yakinBakis == null || yakinAcik || duraklatildi || Dokunma.Kilitli || bitisBekliyor
                || !bolumEkrani.gameObject.activeSelf || yonetici == null || !yonetici.Aktif || PanoAcikMi
                || Acik(kazaEkrani) || Acik(bitisEkrani)) return false;
            var d = c as IDokunulur ?? c.GetComponent<IDokunulur>();
            var dk = d as Component;
            if (d is Acilir) return false; // kapak/çekmece (2026-12-15, kullanıcı): yakın bakış açılmaz, dokununca doğrudan açılır/kapanır
            if (dk != null && bakilanlar.Contains(dk)) return false; // bakıldı: artık kullanılır
            if (dk != null) bakilanlar.Add(dk);

            yakinAcik = true;
            BildirimKapat();
            yakinEskiZaman = Time.timeScale; Time.timeScale = 0f;
            if (evKamerasi != null) evKamerasi.kontrol = false;
            yonetici.YakinIsik(true);
            if (VerRozeti.Ornek != null && VerRozeti.Ornek.IpucuAcik) VerRozeti.Ornek.Gizle();
            if (Kayit.GetInt(KYakinOgrendi, 0) == 0) { Kayit.SetInt(KYakinOgrendi, 1); Kayit.Save(); }
            yakinBakis.Ac(c, d, eylem => YakindanKapandi(d, eylem));
            return true;
        }

        void YakindanKapandi(IDokunulur d, bool eylem)
        {
            yakinAcik = false;
            if (yonetici != null) yonetici.YakinIsik(false);
            Time.timeScale = duraklatildi ? 0f : yakinEskiZaman;
            if (evKamerasi != null && !duraklatildi) evKamerasi.kontrol = true;
            // eylem düğmesi: kapanınca nesne dünyada çalışır (dolap açılır, vana döner)
            if (eylem && d != null && d is Component k && k != null && yonetici != null && yonetici.Aktif) d.Dokun();
        }

        /// Mola / geri tuşu / arka plan: yakın bakış açıksa kapanır (true).
        bool YakinKapat(bool hemen)
        {
            if (!yakinAcik || yakinBakis == null) return false;
            yakinBakis.Kapat(hemen);
            return true;
        }

        // ---------------- öğretici ----------------
        /// 2. ve 3. seviyede (oyuncu yakın bakışı hiç açmadıysa, en çok 3 kez) bölüm başlayınca bir eşyanın dibinde halka + alttaki bildirimde yazı.
        void YakinIpucuPlanla()
        {
            if (bolumNo < 1 || bolumNo > 2 || Kayit.GetInt(KYakinOgrendi, 0) != 0 || Kayit.GetInt(KYakinIpucu, 0) >= 3) return;
            Tween.Delay(this, 2.4f, a => a.YakinIpucuGoster()); // oyun zamanıyla: mola/yakın bakış sırasında beklemez
        }

        void YakinIpucuGoster()
        {
            if (VerRozeti.Ornek == null || yonetici == null || !yonetici.Aktif || yakinAcik || duraklatildi || Kayit.GetInt(KYakinOgrendi, 0) != 0) return;
            var kam = dunyaKamera != null ? dunyaKamera : Camera.main; if (kam == null) return;
            // ekranın ortasına en yakın, görünen, tutulabilir eşya (çocuğun hedefi değil: ona dikkat dağılmasın)
            SurukleEsya sec = null; float enIyi = float.MaxValue;
            foreach (var e in SurukleEsya.Etkinler)
            {
                if (e == null || !e.Suruklenebilir || e.Tutuluyor) continue;
                var v = kam.WorldToViewportPoint(e.TutmaNoktasi);
                if (v.z <= 0f || v.x < 0.15f || v.x > 0.85f || v.y < 0.2f || v.y > 0.75f) continue;
                float d = (v.x - 0.5f) * (v.x - 0.5f) + (v.y - 0.45f) * (v.y - 0.45f);
                if (d < enIyi) { enIyi = d; sec = e; }
            }
            if (sec == null) return;
            Kayit.SetInt(KYakinIpucu, Kayit.GetInt(KYakinIpucu, 0) + 1); Kayit.Save();
            // öğretici (2026-12-21): balon yok; eşyanın dibinde halka, yazı alttaki bildirimde
            VerRozeti.Ornek.Ipucu(sec.transform, Mathf.Clamp(sec.yaricap * 1.4f, 0.1f, 0.35f));
            Bildir(Dil.T("yakin.ipucu", "Bir eşyaya dokun: yakından bak"));
            Ses.Cal(Ses.Tur.Tik, 0.5f, 1.2f);
            Tween.Delay(this, 6f, a => { if (VerRozeti.Ornek != null && VerRozeti.Ornek.IpucuAcik) VerRozeti.Ornek.Gizle(); });
        }
    }
}
