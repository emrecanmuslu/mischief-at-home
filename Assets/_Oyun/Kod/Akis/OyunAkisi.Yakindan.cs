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
    /// Öğretici: 2. ve 3. seviyede (1. seviye yalnız sürüklemeyi öğretir, 2026-12-15), oyuncu yakın bakışı hiç açmadıysa çözümde
    /// işe yarayan bir eşyanın dibinde halka + "Bir eşyaya dokun: yakından bak" bildirimi (mobil test 3: süs eşyası seçilmez).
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

        void YakinIpucuGoster() => YakinIpucuDene(3);

        /// Öğretici yalnız bölümün çözümünde gerçekten işe yarayan bir eşyada açılır (mobil test 3, 2026-12-22): eskiden ekranın
        /// ortasına en yakın eşya seçiliyordu; Seviye 2'de bu yerdeki resim defteriydi ve oyuncu onu kullanması gerektiğini sandı.
        /// İşe yarar = bölüm verisinde ipucu adımlarında ya da kazasız (çözen) geçişlerde adı geçen eşya (ör. kedi bölümünde yumak/fare).
        /// O an ekranda işe yarar eşya yoksa birkaç saniye sonra yeniden bakılır; yine yoksa bu bölümde öğretici çıkmaz (sayılmaz).
        void YakinIpucuDene(int kalan)
        {
            if (VerRozeti.Ornek == null || yonetici == null || !yonetici.Aktif || Kayit.GetInt(KYakinOgrendi, 0) != 0) return;
            if (yakinAcik || duraklatildi) { if (kalan > 0) Tween.Delay(this, 3f, a => a.YakinIpucuDene(kalan - 1)); return; }
            var kam = dunyaKamera != null ? dunyaKamera : Camera.main; if (kam == null) return;
            YarayanlariTopla(Veri, yarayanlar);
            SurukleEsya sec = null; float enIyi = float.MaxValue;
            foreach (var e in SurukleEsya.Etkinler)
            {
                if (e == null || !e.Suruklenebilir || e.Tutuluyor || !yarayanlar.Contains(e.kimlik)) continue;
                var v = kam.WorldToViewportPoint(e.TutmaNoktasi);
                if (v.z <= 0f || v.x < 0.1f || v.x > 0.9f || v.y < 0.15f || v.y > 0.8f) continue;
                float d = (v.x - 0.5f) * (v.x - 0.5f) + (v.y - 0.45f) * (v.y - 0.45f);
                if (d < enIyi) { enIyi = d; sec = e; }
            }
            if (sec == null) { if (kalan > 0) Tween.Delay(this, 3f, a => a.YakinIpucuDene(kalan - 1)); return; }
            Kayit.SetInt(KYakinIpucu, Kayit.GetInt(KYakinIpucu, 0) + 1); Kayit.Save();
            // öğretici (2026-12-21): balon yok; eşyanın dibinde halka, yazı alttaki bildirimde
            VerRozeti.Ornek.Ipucu(sec.transform, Mathf.Clamp(sec.yaricap * 1.4f, 0.1f, 0.35f));
            Bildir(Dil.T("yakin.ipucu", "Bir eşyaya dokun: yakından bak"));
            Ses.Cal(Ses.Tur.Tik, 0.5f, 1.2f);
            Tween.Delay(this, 6f, a => { if (VerRozeti.Ornek != null && VerRozeti.Ornek.IpucuAcik) VerRozeti.Ornek.Gizle(); });
        }

        readonly HashSet<string> yarayanlar = new();

        /// Bölümün çözümünde adı geçen eşya kimlikleri: ipucu adımları ve kazasız geçişler ('|' seçenekleri ayrı ayrı).
        public static void YarayanlariTopla(BolumVerisi v, HashSet<string> sonuc)
        {
            sonuc.Clear();
            if (v == null || v.durumlar == null) return;
            foreach (var d in v.durumlar)
            {
                if (d == null) continue;
                if (d.ipucuAdimlari != null) foreach (var a in d.ipucuAdimlari) if (a != null) Ekle(a.esya);
                if (d.gecisler != null) foreach (var g in d.gecisler) if (g != null && g.sonuc != Sonuc.Kaza && string.IsNullOrEmpty(g.kaza)) Ekle(g.esya);
            }
            void Ekle(string s)
            {
                if (string.IsNullOrEmpty(s)) return;
                foreach (var p in s.Split('|')) if (p.Length > 0) sonuc.Add(p);
            }
        }
    }
}
