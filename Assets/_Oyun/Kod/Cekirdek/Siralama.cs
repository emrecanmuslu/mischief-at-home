using System;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
using System.Collections.Generic;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
#endif

namespace Yaramaz
{
    /// <summary>
    /// Haftalık sıralama (kullanıcı kararı 2026-12-14, taslak tur8): iOS'ta Game Center'ın haftalık tekrarlayan tablosu, Android'de
    /// Google Play Games'in haftalık görünümü. Hafta iki platformda aynı: pazar 00:00 Pasifik saati (Play Games'in sabit sıfırlaması;
    /// Game Center tablosu pazar 08:00 UTC başlar). Puan = yıldız × 100 + ipucusuzsa 50 + hız payı (en çok 50; hedef süre bölümün zorluğuna göre: BolumVerisi.HizHedefi).
    /// Her bölüm haftanın yalnız en iyi puanıyla sayılır; haftalık toplam Game Center'a gönderilir (bağlantı yoksa bekletilir,
    /// sonra gönderilir). Editörde sahte verilerle çalışır.
    /// Denetim 2026-12-14: saklanan toplama güvenilmez; toplam her seferinde bölümlerin haftalık en iyilerinden (her biri 0..400'e
    /// kırpılır) toplanır, seviye sayısı × 400'ü geçemez. Kayıt yazıları bozuksa 0 sayılır.
    /// </summary>
    public static class Siralama
    {
        /// Game Center tablo kimliği (App Store Connect'te aynı adla açılır).
        public const string Kimlik = "haftalik_puan";
        /// Play Console'un verdiği tablo kimliği ("CgkI..."); boşsa Android'de sıralama kapalı kalır (rozet gizlenir).
        public const string AndroidKimlik = "CgkI4b3jmr8QEAIQAg";

        [Serializable] public class Satir { public int s; public string ad; public long p; public bool ben; }
        [Serializable] public class Durum { public int sira; public long puan; public int toplam; public double bitis; public Satir[] liste; }

        public static bool Girisli { get; private set; }
        public static bool Yukleniyor { get; private set; }
        /// Son yüklenen sıra bilgisi (yoksa null). Bağlantı hatasında eskisi kalır.
        public static Durum Son { get; private set; }
        public static bool SonHata { get; private set; }
        /// Durum değişti (giriş, gönderim, yükleme). Arayüz yeniler.
        public static event Action Degisti;

        const string KHafta = "siralama.hafta", KToplam = "siralama.toplam", KBolum = "siralama.b.", KBekleyen = "siralama.bekleyen",
            KSira = "siralama.sira", KGosterilen = "siralama.gosterilen";
        const int EnCokBolum = 300;
        /// Bir bölümün en yüksek puanı: 3 yıldız × 100 + ipucusuz 50 + hız payı 50.
        public const int BolumTavan = 3 * 100 + 50 + 50;
        /// Oyundaki seviye sayısı (Resources/BolumListesi); yüklenemezse üst sınır.
        static int BolumSayisi
        {
            get
            {
                var l = BolumListesi.Ornek;
                return l != null && l.bolumler != null && l.bolumler.Length > 0 ? Mathf.Min(l.bolumler.Length, EnCokBolum) : EnCokBolum;
            }
        }

        static long SimdiSn => DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        static TimeZoneInfo pasifik; static bool pasifikArandi;
        /// Pasifik saatiyle şimdi (yaz saati dahil); saat dilimi bulunamazsa UTC-8.
        static DateTime PasifikSimdi
        {
            get
            {
#if UNITY_IOS
                return DateTime.UtcNow.AddHours(-8); // Game Center tablosu sabit UTC'dir (pazar 08:00 UTC); yaz saati kayması olmasın
#endif
#pragma warning disable CS0162
                if (!pasifikArandi)
                {
                    pasifikArandi = true;
                    foreach (var id in new[] { "America/Los_Angeles", "Pacific Standard Time" })
                        try { pasifik = TimeZoneInfo.FindSystemTimeZoneById(id); break; } catch { }
                }
                return pasifik != null ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pasifik) : DateTime.UtcNow.AddHours(-8);
#pragma warning restore CS0162
            }
        }
        /// Hafta numarası: pazar 00:00 Pasifik'te değişir (1970-01-04 pazar).
        static int HaftaNo => (int)Math.Floor((PasifikSimdi - new DateTime(1970, 1, 4)).TotalDays / 7.0);
        public static long HaftaKalanSn
        {
            get
            {
                var p = PasifikSimdi; var sonraki = new DateTime(1970, 1, 4).AddDays((HaftaNo + 1) * 7.0);
                return Math.Max(0, (long)(sonraki - p).TotalSeconds);
            }
        }
        /// Bu cihazda sıralama açık mı (iOS her zaman; Android'de tablo kimliği ve Play Games uygulama kimliği girildiyse).
        /// A3d yayın uyumluluğu (2026-12-22): yaş bilinmeden ve 13 yaş altında oyun servisi girişi ve sıralama YOK (rozet, şerit,
        /// sessiz giriş, bulut kaydı girişi kapalı).
        public static bool Destekli
        {
            get
            {
                if (!YasKapisi.Soruldu || YasKapisi.Cocuk) return false;
#if UNITY_ANDROID && !UNITY_EDITOR
                var ayar = GooglePlayGames.PlayGamesSettings.LoadInstance();
                return !string.IsNullOrEmpty(AndroidKimlik) && ayar != null && !string.IsNullOrEmpty(ayar.AppId);
#else
                return true;
#endif
            }
        }

        /// Haftalık toplam: bölümlerin haftalık en iyilerinin toplamı (her biri 0..400), en çok seviye sayısı × 400.
        public static long Toplam
        {
            get
            {
                HaftaKontrol();
                int n = BolumSayisi; long t = 0;
                for (int i = 0; i < n; i++) t += Mathf.Clamp(Kayit.GetInt(KBolum + i, 0), 0, BolumTavan);
                return Math.Min(t, (long)n * BolumTavan);
            }
        }
        public static int BolumEnIyi(int no) { HaftaKontrol(); return Mathf.Clamp(Kayit.GetInt(KBolum + no, 0), 0, BolumTavan); }
        public static int SonSira => Kayit.GetInt(KSira, 0);
        /// Menü rozetinde en son gösterilen sıra (yükselince rozet zıplar).
        public static int GosterilenSira { get => Kayit.GetInt(KGosterilen, 0); set { Kayit.SetInt(KGosterilen, value); Kayit.Save(); } }
        public static bool Bekleyen => Kayit.GetInt(KBekleyen, 0) != 0;

        static void HaftaKontrol()
        {
            int h = HaftaNo;
            if (Kayit.GetInt(KHafta, -1) == h) return;
            int n = BolumSayisi;
            for (int i = 0; i < n; i++) Kayit.DeleteKey(KBolum + i);
            Kayit.DeleteKey(KToplam); Kayit.SetInt(KHafta, h); // eski sürümün saklanan toplamı artık kullanılmaz
            Kayit.SetInt(KSira, 0); Kayit.SetInt(KGosterilen, 0); Kayit.SetInt(KBekleyen, 0);
            Kayit.Save(); Son = null;
        }

        /// Bir bitişin puanı: yıldız × 100 + ipucusuzsa 50 + hız payı (hedefte ya da altında 50, iki katında 0).
        public static int Puan(int yildiz, bool ipucusuz, float sure, float hedef)
        {
            float h = Mathf.Max(5f, hedef);
            int hiz = Mathf.RoundToInt(50f * Mathf.Clamp01((2f * h - Mathf.Max(0f, sure)) / h));
            return Mathf.Clamp(Mathf.Clamp(yildiz, 0, 3) * 100 + (ipucusuz ? 50 : 0) + hiz, 0, BolumTavan);
        }

        /// Bitişi yazar; bölümün haftalık en iyisini geçtiyse toplam artar ve gönderim bekletilir.
        public static (long eski, long yeni, int enIyi) Kaydet(int no, int puan)
        {
            HaftaKontrol();
            long eski = Toplam;
            if (no < 0 || no >= BolumSayisi) return (eski, eski, 0);
            int enIyi = BolumEnIyi(no);
            puan = Mathf.Clamp(puan, 0, BolumTavan);
            if (puan <= enIyi) return (eski, eski, enIyi);
            Kayit.SetInt(KBolum + no, puan); Kayit.SetInt(KBekleyen, 1);
            Kayit.Save();
            return (eski, Toplam, puan);
        }

        // ---------------- Game Center ----------------
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] static extern void Siralama_Giris();
        [DllImport("__Internal")] [return: MarshalAs(UnmanagedType.U1)] static extern bool Siralama_Girisli(); // C++ bool 1 bayt
        [DllImport("__Internal")] static extern void Siralama_PuanGonder(string kimlik, long puan);
        [DllImport("__Internal")] static extern void Siralama_Yakin(string kimlik);
        [DllImport("__Internal")] static extern void Siralama_Goster(string kimlik);
#endif

        static SiralamaAlici alici;

        /// Giriş bu açılışta denendi mi (sessiz giriş bir kez).
        public static bool GirisDenendi { get; private set; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { GirisDenendi = false; }

        /// Açılış (ilk oturum, 2026-12-15): ilk açılışta izin formunun yanında Play Games / Game Center girişi açılmaz (giris = false);
        /// giriş ilk seviye bitince ya da sıralama açılınca sessizce yapılır (SessizGiris). Sonraki açılışlarda açılışta denenir.
        /// Giriş yokken puan bekletilir (Bekleyen), girişte gönderilir.
        public static void Baslat(bool giris)
        {
            HaftaKontrol();
            if (alici == null)
            {
                var go = new GameObject("SiralamaAlici"); UnityEngine.Object.DontDestroyOnLoad(go);
                alici = go.AddComponent<SiralamaAlici>();
            }
            if (giris) SessizGiris();
        }

        /// Sessiz giriş (bir kez): ilk seviye bitince, sıralama açılınca ya da sonraki açılışlarda.
        public static void SessizGiris()
        {
            if (GirisDenendi || alici == null || !Destekli) return;
            GirisDenendi = true;
#if UNITY_IOS && !UNITY_EDITOR
            Siralama_Giris();
#elif UNITY_ANDROID && !UNITY_EDITOR
            PlayGamesPlatform.Activate();
            PlayGamesPlatform.Instance.Authenticate(d => GirisGeldi(d == SignInStatus.Success ? "1" : "0"));
#elif UNITY_EDITOR
            GirisGeldi("1"); // editörde sahte giriş
#endif
        }

        /// Bekleyen haftalık toplamı gönderir (girişliyse); sonra sırayı yeniler.
        public static void Gonder()
        {
            if (!Girisli) return;
            if (!Bekleyen) { Yukle(); return; }
            Yukleniyor = true; Degisti?.Invoke();
#if UNITY_IOS && !UNITY_EDITOR
            Siralama_PuanGonder(Kimlik, Toplam);
#elif UNITY_ANDROID && !UNITY_EDITOR
            PlayGamesPlatform.Instance.ReportScore(Toplam, AndroidKimlik, ok => PuanGeldi(ok ? "1" : "0"));
#elif UNITY_EDITOR
            alici.Invoke(nameof(SiralamaAlici.SahteGonder), 0.6f);
#else
            PuanGeldi("0");
#endif
        }

        public static void Yukle()
        {
            if (!Girisli) { Degisti?.Invoke(); return; }
            Yukleniyor = true; Degisti?.Invoke();
#if UNITY_IOS && !UNITY_EDITOR
            Siralama_Yakin(Kimlik);
#elif UNITY_ANDROID && !UNITY_EDITOR
            AndroidYakin();
#elif UNITY_EDITOR
            alici.Invoke(nameof(SiralamaAlici.SahteYukle), 0.5f);
#else
            YakinGeldi("");
#endif
        }

        /// Apple'ın kendi sıralama penceresi ("Tümünü gör"); girişli değilse giriş ister.
        public static void Goster()
        {
#if UNITY_IOS && !UNITY_EDITOR
            if (!Siralama_Girisli()) { Siralama_Giris(); return; }
            Siralama_Goster(Kimlik);
#elif UNITY_ANDROID && !UNITY_EDITOR
            if (!Girisli) { GirisIste(); return; }
            PlayGamesPlatform.Instance.ShowLeaderboardUI(AndroidKimlik, LeaderboardTimeSpan.Weekly, null);
#else
            Debug.Log("[Sıralama] Game Center penceresi (editörde yok)");
#endif
        }

        /// Girişli değilken "Giriş yap": Game Center girişini yeniden ister (iOS kendi penceresini açar ya da Ayarlar'a yönlendirir).
        public static void GirisIste()
        {
            if (!GirisDenendi) { SessizGiris(); return; } // ilk kez: önce sessiz giriş (Play Games de etkinleşir)
#if UNITY_IOS && !UNITY_EDITOR
            Siralama_Giris();
#elif UNITY_ANDROID && !UNITY_EDITOR
            PlayGamesPlatform.Instance.ManuallyAuthenticate(d => GirisGeldi(d == SignInStatus.Success ? "1" : "0"));
#endif
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        /// Play Games: oyuncu merkezli 5 satır (haftalık, herkes); adlar ayrıca yüklenir. Sonuç Game Center'la aynı JSON biçimine çevrilir.
        static void AndroidYakin()
        {
            PlayGamesPlatform.Instance.LoadScores(AndroidKimlik, LeaderboardStart.PlayerCentered, 5, LeaderboardCollection.Public, LeaderboardTimeSpan.Weekly, veri =>
            {
                if (veri == null || !veri.Valid) { YakinGeldi(""); return; }
                var skorlar = veri.Scores ?? new UnityEngine.SocialPlatforms.IScore[0];
                var ben = veri.PlayerScore;
                var kimlikler = new List<string>(); foreach (var k in skorlar) kimlikler.Add(k.userID);
                string benimKimlik = PlayGamesPlatform.Instance.localUser.id;
                void Bitir(Dictionary<string, string> adlar)
                {
                    var liste = new Satir[skorlar.Length];
                    for (int i = 0; i < skorlar.Length; i++)
                    {
                        var k = skorlar[i];
                        liste[i] = new Satir { s = k.rank, p = k.value, ben = k.userID == benimKimlik, ad = adlar != null && adlar.TryGetValue(k.userID, out var a) ? a : "" };
                    }
                    var d = new Durum { sira = ben != null ? ben.rank : 0, puan = ben != null ? ben.value : 0, toplam = (int)veri.ApproximateCount,
                        bitis = SimdiSn + HaftaKalanSn, liste = liste };
                    YakinGeldi(JsonUtility.ToJson(d));
                }
                if (kimlikler.Count == 0) { Bitir(null); return; }
                PlayGamesPlatform.Instance.LoadUsers(kimlikler.ToArray(), profiller =>
                {
                    var adlar = new Dictionary<string, string>();
                    if (profiller != null) foreach (var pr in profiller) if (pr != null) adlar[pr.id] = pr.userName;
                    Bitir(adlar);
                });
            });
        }
#endif

        // ---------------- yerelden gelen sonuçlar ----------------
        internal static void GirisGeldi(string m)
        {
            Girisli = m == "1";
            Degisti?.Invoke();
            if (Girisli) Gonder();
        }

        internal static void PuanGeldi(string m)
        {
            if (m == "1") { Kayit.SetInt(KBekleyen, 0); Kayit.Save(); Yukle(); return; }
            // gönderim olmadı (puan bekletilir, sonra yeniden gönderilir): sıra yine yüklenir, pano boş kalmasın (2026-12-14)
            SonHata = true;
            Yukle();
        }

        /// Yerel eklentinin bildirdiği hata (Game Center NSError): günlüğe ve çökme izine yazılır (2026-12-14, TestFlight teşhisi).
        internal static void HataGeldi(string m)
        {
            Debug.Log("[Sıralama] hata: " + m);
            Analiz.Iz("siralama hata: " + m);
        }

        internal static void YakinGeldi(string m)
        {
            Yukleniyor = false;
            if (string.IsNullOrEmpty(m)) { SonHata = true; Degisti?.Invoke(); return; }
            try
            {
                var d = JsonUtility.FromJson<Durum>(m);
                Son = d; SonHata = false;
                if (d.sira > 0) { Kayit.SetInt(KSira, d.sira); Kayit.Save(); }
            }
            catch (Exception e) { Debug.LogWarning("[Sıralama] okunamadı: " + e.Message); SonHata = true; }
            Degisti?.Invoke();
        }

#if UNITY_EDITOR
        /// Editör: toplam puana göre makul bir sıra ve komşular üretir (arayüz denemesi için).
        internal static string SahteJson()
        {
            long t = Toplam;
            int sira = Mathf.Max(1, 60 - (int)(t / 250));
            string[] adlar = { "Dede42", "BalKabagi", "kedipatisi", "Selin", "YaramazCan", "Leylek", "minikMert", "Zeyno" };
            var liste = new Satir[5]; int bas = Mathf.Max(1, sira - 2);
            for (int i = 0; i < 5; i++)
            {
                int s = bas + i; bool ben = s == sira;
                liste[i] = new Satir { s = s, ad = ben ? "Pitircik" : adlar[(s * 3) % adlar.Length], p = ben ? t : Math.Max(0, t + (sira - s) * 240 + (s % 3) * 30), ben = ben };
            }
            return JsonUtility.ToJson(new Durum { sira = sira, puan = t, toplam = 340, bitis = SimdiSn + HaftaKalanSn, liste = liste });
        }
#endif
    }

    /// Yerel eklentiden gelen iletileri alır (nesne adı "SiralamaAlici" olmalı).
    public class SiralamaAlici : MonoBehaviour
    {
        public void Giris(string m) => Siralama.GirisGeldi(m);
        public void PuanSonuc(string m) => Siralama.PuanGeldi(m);
        public void Yakin(string m) => Siralama.YakinGeldi(m);
        public void Hata(string m) => Siralama.HataGeldi(m);
#if UNITY_EDITOR
        public void SahteGonder() => Siralama.PuanGeldi("1");
        public void SahteYukle() => Siralama.YakinGeldi(Siralama.SahteJson());
#else
        public void SahteGonder() { }
        public void SahteYukle() { }
#endif
        void OnApplicationPause(bool durdu) { if (!durdu && Siralama.Bekleyen) Siralama.Gonder(); }
    }
}
