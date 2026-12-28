namespace Yaramaz
{
    /// <summary>
    /// Galibiyet serisi (kullanıcı kararı 2026-12-28): can sistemi yok; +10 sn reklamının kurtardığı şey görünür olsun.
    /// Bir seviye İLK KEZ kazasız bitince seri +1; daha önce bitirilmiş seviyeyi tekrar oynamak seriyi etkilemez (ne artar ne bozulur).
    /// İlk kez oynanan seviyede kaza kesinleşince (teklif reddedildi ya da hiç gelmedi) ya da Mola'dan çıkınca seri 0 olur; o seviye
    /// sonra bitse de seriyi başlatmaz ("yeni seri bir sonraki bölümde başlar"). +10 sn izlenip kazanılırsa seri korunur.
    /// Ödüller (seri başına, eşik bir kez): 5 ve 10'da +1 ipucu, 20'de (MAX) sandık (+3 ipucu, kutu açılışıyla), sonra her 10'da +1 ipucu.
    /// Kademeler: 1–2 kıvılcım, 3–4 alevlendi, 5–9 yanıyor, 10–19 harlı, 20+ MAX.
    /// </summary>
    public static class Seri
    {
        const string KSayi = "seri.sayi", KEnIyi = "seri.enIyi", KOdul = "seri.odul", KBozuldu = "seri.bozuldu";
        public const int Max = 20, SandikIpucu = 3;

        public static int Sayi => System.Math.Max(0, Kayit.GetInt(KSayi, 0));
        public static int EnIyi => System.Math.Max(Sayi, Kayit.GetInt(KEnIyi, 0));
        /// Bu seride verilmiş en yüksek ödül eşiği (0: yok).
        public static int AlinanOdul => Kayit.GetInt(KOdul, 0);

        /// Kademe: 0 yok, 1 kıvılcım (1–2), 2 alevlendi (3–4), 3 yanıyor (5–9), 4 harlı (10–19), 5 MAX (20+).
        public static int Kademe(int n) => n <= 0 ? 0 : n <= 2 ? 1 : n <= 4 ? 2 : n <= 9 ? 3 : n < Max ? 4 : 5;

        /// n'den büyük ilk ödül eşiği: 5, 10, 20, 30, 40…
        public static int SonrakiEsik(int n) => n < 5 ? 5 : n < 10 ? 10 : n < 20 ? 20 : (n / 10 + 1) * 10;
        /// n'e eşit ya da küçük son ödül eşiği (0: yok).
        public static int OncekiEsik(int n) => n < 5 ? 0 : n < 10 ? 5 : n < 20 ? 10 : n / 10 * 10;
        public static bool Esik(int n) => n == 5 || n == 10 || n == Max || (n > Max && n % 10 == 0);
        public static bool SandikEsigi(int n) => n == Max;

        /// Seviye ilk kez bitti. Kazasızsa seri +1 ve (eski, yeni, ödül eşiği ya da 0) döner; o seviyede seri bozulduysa artmaz.
        public static bool Arttir(string seviye, out int eski, out int yeni, out int odul)
        {
            eski = Sayi; yeni = eski; odul = 0;
            if (!string.IsNullOrEmpty(seviye) && Kayit.GetString(KBozuldu, "") == seviye)
            {
                Kayit.DeleteKey(KBozuldu); Kayit.Save();
                return false;
            }
            yeni = eski + 1;
            Kayit.SetInt(KSayi, yeni);
            if (yeni > Kayit.GetInt(KEnIyi, 0)) Kayit.SetInt(KEnIyi, yeni);
            if (Esik(yeni) && AlinanOdul < yeni) { odul = yeni; Kayit.SetInt(KOdul, yeni); }
            Kayit.Save();
            return true;
        }

        /// İlk kez oynanan seviyede seri bozuldu (kaza ya da moladan çıkış). Eski seriyi döndürür.
        public static int Boz(string seviye)
        {
            int eski = Sayi;
            if (eski > Kayit.GetInt(KEnIyi, 0)) Kayit.SetInt(KEnIyi, eski);
            Kayit.SetInt(KSayi, 0); Kayit.SetInt(KOdul, 0);
            if (!string.IsNullOrEmpty(seviye)) Kayit.SetString(KBozuldu, seviye);
            Kayit.Save();
            return eski;
        }

        /// Test kancası: seriyi verilen değere kurar (ödül eşiği de o değere kadar alınmış sayılır).
        public static void TestKur(int n, int enIyi = -1)
        {
            Kayit.SetInt(KSayi, n); Kayit.SetInt(KOdul, OncekiEsik(n));
            Kayit.SetInt(KEnIyi, System.Math.Max(n, enIyi)); Kayit.DeleteKey(KBozuldu); Kayit.Save();
        }
    }
}
