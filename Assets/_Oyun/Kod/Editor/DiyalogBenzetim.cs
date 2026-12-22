using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Yaramaz.Editor
{
    /// <summary>
    /// Ortak pencere sırasının (DiyalogSirasi) editör benzetimi (mobil test 3, 2026-12-22). Gerçek DiyalogSirasi kodu, sahte saat
    /// ve bellekteki kayıtla binlerce rastgele oyuncu geçmişinde koşturulur; fırsatlar oyundaki yerleriyle aynı sırada sorulur
    /// (bölüm içinde +süre teklifi, bitişte sandık 2 katı, DEVAM'da bildirim izni, sakin menüde takvim → puan → takvim → teklif).
    /// Denetlenenler:
    ///  D1 ara: iki pencere arasında en az bir bölüm başlangıcı ya da 60 sn;
    ///  D2 oturum sınırı: oturumda en çok 3 pencere;
    ///  D3 hiç çıkmama yok: her kalıcı istek (bildirim, puan, teklif, takvim), fırsatı sürdükçe, sınırlı oturumda gösterilir;
    ///  D4 anlık teklifler (+süre, sandık) kalıcı bekleyen varken de tümden aç kalmaz.
    /// Sonuç: Loglar/DiyalogBenzetim.txt. Oyun bu kodu kullanmaz.
    /// </summary>
    public static class DiyalogBenzetim
    {
        class Depo : DiyalogSirasi.IDepo
        {
            public readonly Dictionary<string, int> d = new();
            public int Al(string k) => d.TryGetValue(k, out var v) ? v : 0;
            public void Yaz(string k, int v) => d[k] = v;
        }

        /// Bir kalıcı istek en geç bu kadar kendi fırsatında gösterilmeli (oturum sınırı 3 ve 4 kalıcı tür: ~4 oturumluk fırsat).
        const int FirsatSiniri = 12;

        [MenuItem("Yaramaz/Denetim/Diyalog sırası benzetimi")]
        static void Menu() => Debug.Log(Kos());

        public static string Kos(int oyuncu = 3000, int oturum = 30, int tohum = 12345)
        {
            var eskiDepo = DiyalogSirasi.Depo; var eskiSaat = DiyalogSirasi.Saat;
            var rs = new System.Random(tohum);
            var rapor = new StringBuilder();
            int hataAra = 0, hataOturum = 0, cozulmeyen = 0, gosterim = 0, anlikGosterim = 0, anlikFirsat = 0, anlikAc = 0;
            int enUzunBekleme = 0, enCokFirsat = 0; long toplamBekleme = 0; int beklemeSay = 0, enUzunAnlikAclik = 0;
            var turSay = new Dictionary<DiyalogSirasi.Tur, int>();
            string ilkHata = null;
            try
            {
                for (int o = 0; o < oyuncu; o++)
                {
                    // oyuncu tipi: menüye dönme olasılığı (0: hiç dönmez), bölüm başına süre, reklam hazır olasılığı
                    double menuP = o % 5 == 0 ? 0.0 : 0.1 + rs.NextDouble() * 0.5;
                    double ekP = 0.15 + rs.NextDouble() * 0.5, sandikP = 0.05 + rs.NextDouble() * 0.3;
                    var depo = new Depo(); float saat = 0f;
                    DiyalogSirasi.Depo = depo; DiyalogSirasi.Saat = () => saat;
                    int acik = 0, puanVerildi = 0, teklifGosterildi = 0, bildirimSorulmali = 0, bildirimTekrarGun = -1, takvimGun = -1;
                    var istekOturum = new Dictionary<DiyalogSirasi.Tur, int>();
                    var firsatSay = new Dictionary<DiyalogSirasi.Tur, int>(); // istekten beri bu türün sorulduğu fırsat sayısı
                    void Firsat(DiyalogSirasi.Tur t) { if (istekOturum.ContainsKey(t)) firsatSay[t] = (firsatSay.TryGetValue(t, out var f) ? f : 0) + 1; }
                    int anlikAclik = 0;
                    // gösterilenlerin zaman/bölüm izi (bağımsız denetim)
                    float sonZ = -1000f; int sonB = -1000, bolumSayaci = 0, oturumGos = 0;

                    void Kaydet(DiyalogSirasi.Tur t, int gun)
                    {
                        // D1, D2 bağımsız denetim
                        if (bolumSayaci - sonB < 1 && saat - sonZ < DiyalogSirasi.AraSaniye) { hataAra++; ilkHata ??= $"ara: oyuncu {o} gün {gun} {t}"; }
                        if (++oturumGos > DiyalogSirasi.OturumSinir) { hataOturum++; ilkHata ??= $"oturum: oyuncu {o} gün {gun} {t}"; }
                        sonZ = saat; sonB = bolumSayaci; gosterim++;
                        turSay[t] = turSay.TryGetValue(t, out var n) ? n + 1 : 1;
                        if (istekOturum.TryGetValue(t, out var ist)) { int b = gun - ist; enUzunBekleme = Mathf.Max(enUzunBekleme, b); toplamBekleme += b; beklemeSay++; istekOturum.Remove(t);
                            int f = firsatSay.TryGetValue(t, out var ff) ? ff : 0; enCokFirsat = Mathf.Max(enCokFirsat, f); firsatSay.Remove(t); }
                    }
                    bool Sor(DiyalogSirasi.Tur t, int gun)
                    {
                        if (DiyalogSirasi.Kalici(t) && !istekOturum.ContainsKey(t)) istekOturum[t] = gun;
                        if (!DiyalogSirasi.Izin(t)) return false;
                        DiyalogSirasi.Gosterildi(t); Kaydet(t, gun); return true;
                    }
                    bool Anlik(DiyalogSirasi.Tur t, int gun)
                    {
                        anlikFirsat++;
                        if (!DiyalogSirasi.Izin(t)) { anlikAclik++; enUzunAnlikAclik = Mathf.Max(enUzunAnlikAclik, anlikAclik); return false; }
                        DiyalogSirasi.Gosterildi(t); Kaydet(t, gun); anlikGosterim++; anlikAclik = 0; return true;
                    }
                    void Menu(bool ilk, int gun)
                    {
                        bool takvim = takvimGun < gun;
                        bool teklifEtkin = acik >= 8 && teklifGosterildi == 0;
                        if (!takvim) { DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.Takvim); istekOturum.Remove(DiyalogSirasi.Tur.Takvim); }
                        if (!teklifEtkin) { DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.Teklif); istekOturum.Remove(DiyalogSirasi.Tur.Teklif); }
                        // OyunAkisi.MenuOtomatikPano ile aynı: adaylar, en çok ertelenen önce, menü başına bir deneme
                        var ad = new List<DiyalogSirasi.Tur>();
                        if (ilk && takvim) ad.Add(DiyalogSirasi.Tur.Takvim);
                        if (DiyalogSirasi.Istendi(DiyalogSirasi.Tur.Puan)) ad.Add(DiyalogSirasi.Tur.Puan);
                        if (takvim && !ad.Contains(DiyalogSirasi.Tur.Takvim)) ad.Add(DiyalogSirasi.Tur.Takvim);
                        if (teklifEtkin) ad.Add(DiyalogSirasi.Tur.Teklif);
                        foreach (var t in ad) Firsat(t);
                        if (ad.Count == 0) return;
                        switch (DiyalogSirasi.Sec(ad[0], ad.ToArray()))
                        {
                            case DiyalogSirasi.Tur.Takvim: if (Sor(DiyalogSirasi.Tur.Takvim, gun)) takvimGun = gun; break;
                            case DiyalogSirasi.Tur.Puan:
                                if (puanVerildi != 0) { DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.Puan); break; }
                                if (Sor(DiyalogSirasi.Tur.Puan, gun)) puanVerildi = 1; break;
                            case DiyalogSirasi.Tur.Teklif: if (Sor(DiyalogSirasi.Tur.Teklif, gun)) teklifGosterildi = 1; break;
                        }
                    }

                    for (int g = 0; g < oturum; g++)
                    {
                        DiyalogSirasi.OturumBasla(); oturumGos = 0; sonZ = -1000f; sonB = -1000; bolumSayaci = 0;
                        saat = 0f;
                        if (bildirimTekrarGun >= 0 && g >= bildirimTekrarGun) { bildirimSorulmali = 1; bildirimTekrarGun = -1; }
                        if (acik >= 1) Menu(true, g);
                        int bolum = 1 + rs.Next(8);
                        for (int b = 0; b < bolum; b++)
                        {
                            saat += 2f + (float)rs.NextDouble() * 10f;
                            DiyalogSirasi.SeviyeBasladi(); bolumSayaci++;
                            saat += 20f + (float)rs.NextDouble() * 70f;
                            if (acik >= 3 && rs.NextDouble() < ekP) Anlik(DiyalogSirasi.Tur.EkSure, g);
                            saat += (float)rs.NextDouble() * 15f;
                            acik++;
                            if (acik == 3) bildirimSorulmali = 1;
                            if (acik >= 8 && g >= 2 && rs.NextDouble() < 0.5) DiyalogSirasi.Iste(DiyalogSirasi.Tur.Puan);
                            if (rs.NextDouble() < sandikP) Anlik(DiyalogSirasi.Tur.SandikIkiKat, g);
                            saat += 1f + (float)rs.NextDouble() * 4f;
                            // DEVAM: bildirim izni (OyunAkisi.BildirimIzniSor)
                            if (bildirimSorulmali == 0) DiyalogSirasi.Vazgec(DiyalogSirasi.Tur.BildirimIzni);
                            else
                            {
                                Firsat(DiyalogSirasi.Tur.BildirimIzni);
                                if (Sor(DiyalogSirasi.Tur.BildirimIzni, g))
                                {
                                    bildirimSorulmali = 0;
                                    if (rs.NextDouble() < 0.5 && bildirimTekrarGun == -1) bildirimTekrarGun = g + 7; // reddetti: 7 gün sonra bir kez daha
                                }
                            }
                            if (rs.NextDouble() < menuP) { saat += 3f; Menu(false, g); }
                        }
                    }
                    // oyuncu sonu: istekten beri kendi fırsatı (o pencerenin sorulduğu an) 'FirsatSiniri' kez geldiği hâlde hâlâ
                    // gösterilmemiş istek = hiç çıkmama. Fırsatı hiç gelmeyen (menüye dönmeyen oyuncuda puan) sayılmaz.
                    foreach (var kv in istekOturum)
                    {
                        int f = firsatSay.TryGetValue(kv.Key, out var ff) ? ff : 0;
                        enCokFirsat = Mathf.Max(enCokFirsat, f);
                        if (f >= FirsatSiniri) { cozulmeyen++; ilkHata ??= $"çözülmedi: oyuncu {o} {kv.Key} istek günü {kv.Value}, {f} fırsat, menuP={menuP:0.00}"; }
                    }
                }
            }
            finally { DiyalogSirasi.Depo = eskiDepo; DiyalogSirasi.Saat = eskiSaat; DiyalogSirasi.OturumBasla(); }

            rapor.AppendLine($"Diyalog sırası benzetimi ({System.DateTime.Now:yyyy-MM-dd HH:mm}) — {oyuncu} oyuncu × {oturum} oturum, tohum {tohum}");
            rapor.AppendLine($"kurallar: ara {DiyalogSirasi.AraSaniye} sn ya da 1 bölüm, oturumda en çok {DiyalogSirasi.OturumSinir}");
            rapor.AppendLine($"gösterim {gosterim} (anlık {anlikGosterim}/{anlikFirsat} fırsat)");
            foreach (var kv in turSay) rapor.AppendLine($"  {kv.Key}: {kv.Value}");
            rapor.AppendLine($"D1 ara ihlali: {hataAra}");
            rapor.AppendLine($"D2 oturum sınırı ihlali: {hataOturum}");
            rapor.AppendLine($"D3 çözülmeyen kalıcı istek (hiç çıkmama): {cozulmeyen}; en uzun bekleme {enUzunBekleme} oturum, ortalama {(beklemeSay > 0 ? (float)toplamBekleme / beklemeSay : 0f):0.00} oturum; gösterilene dek en çok {enCokFirsat} fırsat (sınır {FirsatSiniri})");
            rapor.AppendLine($"D4 anlık teklif en uzun üst üste atlanma: {enUzunAnlikAclik} fırsat");
            bool gecti = hataAra == 0 && hataOturum == 0 && cozulmeyen == 0 && anlikGosterim > 0;
            rapor.AppendLine(gecti ? "SONUÇ: GEÇTİ" : "SONUÇ: KALDI — " + ilkHata);
            var yol = System.IO.Path.Combine(System.IO.Directory.GetCurrentDirectory(), "Loglar", "DiyalogBenzetim.txt");
            System.IO.File.WriteAllText(yol, rapor.ToString());
            return rapor.ToString();
        }
    }
}
