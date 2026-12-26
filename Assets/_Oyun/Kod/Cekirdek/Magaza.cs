using System;
using PrimeTween;
using UnityEngine;

namespace Yaramaz
{
    /// <summary>
    /// Uygulama içi satın alma (kullanıcı kararı 2026-12-13): RevenueCat (Adena Baby ile aynı panel). Tek ürün
    /// "Reklamları kaldır" (ömür boyu). RevenueCat'te yetki (entitlement) "reklamsiz"; ürün mağazalarda
    /// <see cref="ReklamsizUrun"/> kimliğiyle. Geçiş reklamlarını kapatır; ödüllü reklam isteğe bağlı kalır.
    /// Durum cihazda da saklanır (çevrimdışı açılışta reklam dönmesin). Ayarlar'da "Satın alımları geri yükle" (Apple şartı).
    /// Anahtarlar RevenueCat'in herkese açık SDK anahtarlarıdır (gizli değildir); boşsa mağaza kapalı kalır.
    /// 2026-12-14 (kullanıcı kararı): ipucu paketleri (5/15/40, tüketilir) ve başlangıç paketi (Reklamsız + 10 ipucu, tek sefer;
    /// RevenueCat'te "reklamsiz" yetkisine de bağlanır). Ürünler mevcut teklifte (offering) paket olarak durur; paket kimliği ya da
    /// mağaza ürün kimliği <see cref="Urun"/> adıyla eşleşir (ör. "ipucu5" ↔ com.mekansuzgames.mischiefathome.ipucu5).
    /// Denetim 2026-12-14: (1) Ödenmiş ipucu kaybolmasın: her ürün için verilen alım sayısı cihazda tutulur; RevenueCat'in
    /// müşteri bilgisi (açılışta, alımda, geri yüklemede) her geldiğinde mağazadaki alım sayısıyla karşılaştırılır, eksik kalan
    /// alımın ipucusu verilir (uygulama alım sırasında kapansa da). Kimlik yerine sayı: alım sonucundaki işlem kimliği (mağazanın)
    /// ile müşteri bilgisindeki (RevenueCat'in) aynı olmayabilir. Cihazdaki ilk müşteri bilgisi taban sayılır (eski alımlar
    /// yeniden verilmez; yeni cihazda/yeniden kurulumda tüketilen ipuçları geri gelmez, mağazaların tüketilir ürün kuralı).
    /// Başlangıç paketi tüketilmez (tek sefer): ipucusu cihaz başına bir kez. (2) Reklamsız, çevrimiçi gelen müşteri bilgisinde
    /// yetki de reklamsız/başlangıç alımı da yoksa geri alınır (iade); bilgi alınamadıysa (çevrimdışı) dokunulmaz.
    /// 2026-12-20 (kullanıcı kararı): Meta Ev yıldız paketleri `yildiz_10`, `yildiz_30`, `yildiz_80` (tüketilir). Yıldızı bu sınıf
    /// verir (<see cref="Ev.YildizEkle"/>, kaynak "iap"); alım ekranı kapansa da yıldız kaybolmaz. Eksik kalan alım müşteri bilgisinden
    /// aynı sayaçla bulunur ve <see cref="YildizGeldi"/> ile bildirilir. Editörde mağaza yok: alım sahte başarıyla döner (deneme için).
    /// </summary>
    public static class Magaza
    {
        const string AnahtarApple = "appl_ofyqkytMGiZzYYjiVNspoGeYRks";
        const string AnahtarGoogle = "goog_vJjmYSQZCkNMHHwirerVZvoxHES";
        public const string ReklamsizUrun = "com.mekansuzgames.mischiefathome.reklamsiz";
        const string Yetki = "reklamsiz";
        const string KReklamsiz = "magaza.reklamsiz";

        public enum Urun { Ipucu5, Ipucu15, Ipucu40, Baslangic, Yildiz10, Yildiz30, Yildiz80 }
        public static int IpucuAdedi(Urun u) => u switch { Urun.Ipucu5 => 5, Urun.Ipucu15 => 15, Urun.Ipucu40 => 40, Urun.Baslangic => 10, _ => 0 };
        /// Meta Ev yıldız paketi mi (ipucu değil, harcanabilir yıldız verir).
        public static bool YildizUrunu(Urun u) => u == Urun.Yildiz10 || u == Urun.Yildiz30 || u == Urun.Yildiz80;
        public static int YildizAdedi(Urun u) => u switch { Urun.Yildiz10 => 10, Urun.Yildiz30 => 30, Urun.Yildiz80 => 80, _ => 0 };
        static string UrunAdi(Urun u) => u switch
        {
            Urun.Ipucu5 => "ipucu5", Urun.Ipucu15 => "ipucu15", Urun.Ipucu40 => "ipucu40",
            Urun.Yildiz10 => "yildiz_10", Urun.Yildiz30 => "yildiz_30", Urun.Yildiz80 => "yildiz_80", _ => "baslangic"
        };
        const string KayitBaslangic = "magaza.baslangic";
        /// Başlangıç paketi alındı (bir daha gösterilmez).
        public static bool BaslangicAlindi => Kayit.GetInt(KayitBaslangic, 0) == 1;

        const string KayitTaban = "magaza.taban", KayitVerilen = "magaza.verilen.";
        /// Müşteri bilgisinden çıkan, daha önce verilmemiş ipucu alımı (açılışta ya da geri yüklemede): oyun ipucuyu ekler.
        public static event Action<Urun, int> IpucuGeldi;
        /// Müşteri bilgisinden çıkan, daha önce verilmemiş yıldız alımı: yıldız zaten eklendi, oyun yalnız bildirir.
        public static event Action<Urun, int> YildizGeldi;

        static Purchases rc;
        static Purchases.Package paket;
        static readonly System.Collections.Generic.Dictionary<Urun, Purchases.Package> urunler = new();

        public static bool Reklamsiz => Kayit.GetInt(KReklamsiz, 0) == 1;
        /// Fiyat (mağazanın yerel yazımıyla, ör. "₺49,99"); hazır değilse boş.
        public static string Fiyat { get; private set; } = "";
        public static bool Hazir => rc != null && paket != null;
        /// Teklif (ürün ve fiyat listesi) durumu (2026-12-21, dükkânda yükleniyor/hata gösterimi): Kapali = mağaza yok (editör ya da
        /// anahtar yok), Yukleniyor = istek sürüyor, Hata = alınamadı (dükkân açılınca yeniden istenir).
        public enum Durum { Kapali, Yukleniyor, Hazir, Hata }
        public static Durum TeklifDurumu { get; private set; }
        /// Son UrunAl sonucu kullanıcı iptali miydi (iptalde hata yazısı gösterilmez).
        public static bool SonIptal { get; private set; }
        /// Reklamsız durumu ya da fiyat değişti (Ayarlar yazıları yenilensin).
        public static event Action Degisti;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Sifirla() { rc = null; paket = null; Fiyat = ""; Degisti = null; IpucuGeldi = null; YildizGeldi = null; urunler.Clear(); TeklifDurumu = Durum.Kapali; SonIptal = false; }

        static string Anahtar =>
#if UNITY_IOS
            AnahtarApple;
#else
            AnahtarGoogle;
#endif

        public static void Baslat()
        {
            if (rc != null || Application.isEditor || string.IsNullOrEmpty(Anahtar)) return; // editörde mağaza yok
            var go = new GameObject("RevenueCat"); // RevenueCat yanıtları bu nesnenin adına gelir: ad sabit, sahne değişse de kalır
            UnityEngine.Object.DontDestroyOnLoad(go);
            rc = go.AddComponent<Purchases>();
            rc.useRuntimeSetup = true;
            TeklifDurumu = Durum.Yukleniyor;
            // Purchases kendi Start'ında mağaza köprüsünü kurar; yapılandırma ondan sonra
            Tween.Delay(0.1f, () =>
            {
                rc.Configure(Purchases.PurchasesConfiguration.Builder.Init(Anahtar).Build());
                rc.GetCustomerInfo((bilgi, hata) => { if (hata == null) Isle(bilgi); });
                TeklifleriAl();
            }, useUnscaledTime: true);
        }

        /// Teklifleri (ürünler ve yerel fiyatlar) ister; sonuç Degisti ile bildirilir.
        static void TeklifleriAl()
        {
            if (rc == null) return;
            TeklifDurumu = Durum.Yukleniyor;
            rc.GetOfferings((teklifler, hata) =>
            {
                if (hata != null) { Debug.LogWarning("[Mağaza] teklifler alınamadı: " + hata.Message); TeklifDurumu = Durum.Hata; Degisti?.Invoke(); return; }
                var t = teklifler?.Current;
                paket = t?.Lifetime;
                urunler.Clear();
                if (t != null)
                    foreach (var p in t.AvailablePackages)
                        foreach (Urun u in Enum.GetValues(typeof(Urun)))
                        {
                            string ad = UrunAdi(u);
                            if (p.Identifier == ad || (p.StoreProduct?.Identifier ?? "").EndsWith("." + ad)) urunler[u] = p;
                        }
                if (paket == null && t != null)
                    foreach (var p in t.AvailablePackages)
                        if ((p.StoreProduct?.Identifier ?? "") == ReklamsizUrun) paket = p;
                Fiyat = paket?.StoreProduct.PriceString ?? "";
                TeklifDurumu = Durum.Hazir;
                Degisti?.Invoke();
            });
        }

        /// Teklifler alınamadıysa yeniden ister (dükkân açılınca ve alım bağlantı yüzünden olmayınca).
        public static void TeklifleriYenile()
        {
            if (rc == null || TeklifDurumu != Durum.Hata) return;
            TeklifleriAl(); Degisti?.Invoke();
        }

        /// Mağaza ürün kimliği hangi ürün (yoksa null).
        static Urun? UrunBul(string kimlik)
        {
            if (string.IsNullOrEmpty(kimlik)) return null;
            foreach (Urun u in Enum.GetValues(typeof(Urun)))
            {
                string ad = UrunAdi(u);
                if (kimlik == ad || kimlik.EndsWith("." + ad)) return u;
            }
            return null;
        }

        static int Verilen(Urun u) => Kayit.GetInt(KayitVerilen + UrunAdi(u), 0);
        static void VerilenYaz(Urun u, int n) => Kayit.SetInt(KayitVerilen + UrunAdi(u), n);

        /// Çevrimiçi gelen müşteri bilgisi (null değil): reklamsız durumu ve eksik verilmiş ipucu alımları.
        /// geriAlabilir: alım sonucunda false (yeni alım bilgiye henüz yansımamış olabilir; reklamsız yanlışlıkla geri alınmasın).
        static void Isle(Purchases.CustomerInfo bilgi, bool geriAlabilir = true)
        {
            if (bilgi == null) return;
            // ---- reklamsız: yetki ya da (yetkiye bağlanmamışsa diye) reklamsız/başlangıç alımı
            bool yetki = bilgi.Entitlements?.Active != null && bilgi.Entitlements.Active.ContainsKey(Yetki);
            if (!yetki && bilgi.AllPurchasedProductIdentifiers != null)
                foreach (var k in bilgi.AllPurchasedProductIdentifiers)
                    if (k == ReklamsizUrun || UrunBul(k) == Urun.Baslangic) { yetki = true; break; }
            if (yetki && !Reklamsiz) { Kayit.SetInt(KReklamsiz, 1); Kayit.Save(); Reklam.ReklamsizOldu(); Degisti?.Invoke(); }
            else if (!yetki && Reklamsiz && geriAlabilir) { Kayit.SetInt(KReklamsiz, 0); Kayit.Save(); Reklam.ReklamsizBitti(); Degisti?.Invoke(); } // iade

            // ---- ipucu alımları: mağazadaki sayı ile verilen sayı
            var sayi = new System.Collections.Generic.Dictionary<Urun, int>();
            if (bilgi.NonSubscriptionTransactions != null)
                foreach (var t in bilgi.NonSubscriptionTransactions)
                    if (t != null && UrunBul(t.ProductIdentifier) is Urun u) sayi[u] = (sayi.TryGetValue(u, out int x) ? x : 0) + 1;
            if (bilgi.AllPurchasedProductIdentifiers != null && !sayi.ContainsKey(Urun.Baslangic)) // tüketilmez ürün listede olmayabilir
                foreach (var k in bilgi.AllPurchasedProductIdentifiers) if (UrunBul(k) == Urun.Baslangic) { sayi[Urun.Baslangic] = 1; break; }
            if (sayi.TryGetValue(Urun.Baslangic, out int bs) && bs > 1) sayi[Urun.Baslangic] = 1; // tek sefer
            if (sayi.ContainsKey(Urun.Baslangic) && !BaslangicAlindi) Kayit.SetInt(KayitBaslangic, 1);
            bool taban = Kayit.GetInt(KayitTaban, 0) == 0;
            foreach (Urun u in Enum.GetValues(typeof(Urun)))
            {
                int magazada = sayi.TryGetValue(u, out int m) ? m : 0, verilen = Verilen(u);
                if (magazada <= verilen) continue;
                VerilenYaz(u, magazada);
                if (taban) continue;
                if (YildizUrunu(u)) { int y = (magazada - verilen) * YildizAdedi(u); Ev.YildizEkle(y, "iap"); YildizGeldi?.Invoke(u, y); }
                else
                {
                    int n = (magazada - verilen) * IpucuAdedi(u);
                    Kayit.BulutDisiEkle(Kayit.IpucuAnahtar, n); // O3: buluta gidene dek cihaz defterinde
                    IpucuGeldi?.Invoke(u, n); // önce kaydedilir: iki kez verilmez
                }
            }
            if (taban) Kayit.SetInt(KayitTaban, 1);
            Kayit.Save();
        }

        /// 13 yaş altında satın alma önce ebeveyn kapısından geçer (A3d yayın uyumluluğu, kullanıcı kararı 2026-12-22). Geçilmezse
        /// iptal sayılır (SonIptal: hata yazısı çıkmaz). 13+ için hemen 'devam'.
        static void EbeveynIzni(Action devam, Action<bool> sonuc)
        {
            if (!YasKapisi.Cocuk) { devam(); return; }
            EbeveynKapisi.Sor(gecti =>
            {
                Analiz.Olay("parent_gate", ("gecti", gecti));
                if (gecti) devam();
                else { SonIptal = true; sonuc?.Invoke(false); }
            });
        }

        /// "Reklamları kaldır" satın alımı (mağazanın kendi onay penceresi açılır); sonuç: alındı mı.
        public static void ReklamsiziAl(Action<bool> sonuc)
        {
            if (Reklamsiz) { sonuc?.Invoke(true); return; }
            if (!Hazir) { sonuc?.Invoke(false); return; }
            SonIptal = false;
            EbeveynIzni(() => ReklamsiziAlDogrudan(sonuc), sonuc);
        }

        static void ReklamsiziAlDogrudan(Action<bool> sonuc)
        {
            if (!Hazir) { sonuc?.Invoke(false); return; }
            Analiz.SatinAlmaDenendi("reklamsiz");
            rc.PurchasePackage(paket, s =>
            {
                Analiz.SatinAlmaBitti("reklamsiz", s.Error == null && !s.UserCancelled);
                SonIptal = s.UserCancelled; // S4: vazgeçmede hata yazısı çıkmaz, gerçek hatada çıkar
                if (s.Error != null && !s.UserCancelled) Debug.LogWarning("[Mağaza] alım olmadı: " + s.Error.Message);
                if (s.Error == null) Isle(s.CustomerInfo, false);
                sonuc?.Invoke(Reklamsiz);
            });
        }

        /// Ürünün yerel fiyatı (ör. "₺29,99"); mağaza hazır değilse boş.
        public static string UrunFiyati(Urun u) => urunler.TryGetValue(u, out var p) ? p.StoreProduct?.PriceString ?? "" : "";
        public static bool UrunHazir(Urun u) => (rc != null && urunler.ContainsKey(u)) || Application.isEditor;

        /// İpucu paketi, başlangıç paketi ya da yıldız paketi satın alımı; sonuç: alındı mı. İpucuyu çağıran ekler;
        /// yıldızı bu sınıf ekler (alım ekranı kapansa da kaybolmasın).
        public static void UrunAl(Urun u, Action<bool> sonuc)
        {
            SonIptal = false;
            if (!UrunHazir(u)) { sonuc?.Invoke(false); return; }
            EbeveynIzni(() => UrunAlDogrudan(u, sonuc), sonuc);
        }

        static void UrunAlDogrudan(Urun u, Action<bool> sonuc)
        {
            if (!UrunHazir(u)) { sonuc?.Invoke(false); return; }
            if (rc == null && Application.isEditor) // editörde mağaza yok: sahte başarı (yalnız deneme)
            {
                Analiz.SatinAlmaDenendi(UrunAdi(u));
                Analiz.SatinAlmaBitti(UrunAdi(u), true);
                Analiz.SatinAlindi(UrunAdi(u), YildizUrunu(u) ? "yildiz" : "ipucu", YildizUrunu(u) ? YildizAdedi(u) : IpucuAdedi(u), "editor");
                if (YildizUrunu(u)) Ev.YildizEkle(YildizAdedi(u), "iap");
                else Kayit.BulutDisiEkle(Kayit.IpucuAnahtar, IpucuAdedi(u));
                Degisti?.Invoke();
                sonuc?.Invoke(true);
                return;
            }
            Analiz.SatinAlmaDenendi(UrunAdi(u));
            rc.PurchasePackage(urunler[u], s =>
            {
                bool tamam = s.Error == null && !s.UserCancelled;
                SonIptal = s.UserCancelled;
                Analiz.SatinAlmaBitti(UrunAdi(u), tamam);
                if (s.Error != null && !s.UserCancelled) Debug.LogWarning("[Mağaza] alım olmadı: " + s.Error.Message);
                if (tamam)
                {
                    Analiz.SatinAlindi(UrunAdi(u), YildizUrunu(u) ? "yildiz" : "ipucu", YildizUrunu(u) ? YildizAdedi(u) : IpucuAdedi(u), UrunFiyati(u));
                    if (YildizUrunu(u)) Ev.YildizEkle(YildizAdedi(u), "iap"); // sayaçla birlikte: müşteri bilgisi ikinci kez vermez
                    else Kayit.BulutDisiEkle(Kayit.IpucuAnahtar, IpucuAdedi(u)); // O3: ipucuyu çağıran ekler; buluta gidene dek defterde
                    // bu alımın ipucusunu çağıran verir (kutu açılışıyla): sayaç önce ilerler, müşteri bilgisi ikinci kez vermez
                    VerilenYaz(u, Verilen(u) + 1);
                    if (u == Urun.Baslangic)
                    {
                        Kayit.SetInt(KayitBaslangic, 1);
                        Kayit.SetInt(KReklamsiz, 1); Reklam.ReklamsizOldu(); // paket reklamsızlığı da içerir
                    }
                    Kayit.Save();
                    Isle(s.CustomerInfo, false);
                }
                Degisti?.Invoke();
                sonuc?.Invoke(tamam);
            });
        }

        /// Önceki alımları geri yükler; sonuç: mağazaya ulaşıldı mı.
        public static void GeriYukle(Action<bool> sonuc)
        {
            if (rc == null) { sonuc?.Invoke(false); return; }
            rc.RestorePurchases((bilgi, hata) => { if (hata == null) Isle(bilgi); sonuc?.Invoke(hata == null); });
        }
    }
}
