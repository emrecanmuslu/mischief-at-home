# Reklam ve Deneme Yayını Stratejisi

Durum: **beklemede**. Önce mevcut bölümler kullanıcı tarafından test edilip geri bildirim verilecek, yeni mekanikler ve yeni bölümler ona göre eklenecek. Zamanı gelince bu dosyadan devam edilir.

Son güncelleme: 2026-12-14

## Kararlar
- Bütçe kısıtlı. Önce **yalnız Android**'de test edilecek; iOS'ta yükleme başı maliyet birkaç kat daha yüksek.
- iOS'a ücretli reklam yok. iOS yayını eksikler giderilince, reklamsız (organik) yapılabilir.
- Android'de üretime çıkış şartı: kapalı testte **en az 12 testçi, 14 gün** kesintisiz katılım ("Korcan Ekip" listesi). Kapalı test bağlantısı: https://play.google.com/apps/testing/com.mekansuzgames.mischiefathome
- Bekleme süresinde yapılacaklar: eksik tespiti (kullanıcı testi + Firebase verisi), yeni mekanik fikirleri, yeni bölümler, kaza videoları.

## Piyasa verisi (2026)
**Trafik kaynakları:** AppsFlyer Performance Index 2026, 27,2 milyar yükleme verisi.
- Android oyunda sıralama:
  1. Google Ads
  2. AppLovin
  3. Meta
  4. Mintegral
  6. Unity Ads
- iOS oyunda AppLovin birinci.
- TikTok, ücretli Android oyun sıralamasının üst sıralarında yok. Gücü organik kısa videoda.
- "Play + YouTube" tek kanaldır: **Google Ads uygulama kampanyası**. Play Store, YouTube, Arama ve AdMob ağında birlikte yayınlanır.

**Android bulmaca oyunlarında yükleme başı maliyet** (AppsFlyer, 2026 3. çeyrek):

| Ülke | Yükleme başı maliyet |
|---|---|
| Endonezya | ~0,26 $ |
| Filipinler | ~0,29 $ |
| Brezilya | ~0,49 $ |
| İngiltere (karşılaştırma) | ~3,45 $ |
| Türkiye | veri bulunamadı |

Kaynaklar ülke rakamlarında birbirini tutmayabiliyor. Gerçek maliyet ilk 2–3 günün harcamasından okunur.

## Aşamalar
### Aşama 0: Organik video (bedava, 2–3 hafta)
- Platformlar: TikTok, Instagram Reels, YouTube Shorts.
- İçerik: kaza anlarından 10–15 sn'lik dikey videolar, telefon ekranı kaydı tarzında, gösterişsiz. Bu kanallarda fragman tarzından daha iyi tutuyor.
- Hangi kazanın/bölümün daha çok izlendiği kaydedilir. Ücretli reklamın videoları bunlardan seçilir.
- Videoları Claude hazırlar, paylaşımı kullanıcı yapar.
- 14 günlük kapalı test süresiyle aynı anda yürür, vakit kaybı olmaz.

### Aşama 1: Ücretli test (~100–150 $, ~2 hafta)
- Kanal: yalnız **Google Ads uygulama kampanyası**.
- Platform: yalnız Android.
- Ülkeler: **Filipinler** (İngilizce, ABD davranışına ucuz benzer) ve **Endonezya** (Endonezce çevirimiz var).
- Beklenen: ~400–500 yükleme. 1. ve 7. gün dönüş oranını ölçmeye yeter.
- Reklamı kullanıcı açar ve öder. Claude videoları, metinleri ve hedefleme ayarlarını hazırlar.

### Aşama 2: Büyütme (yalnız sonuçlar iyiyse)
- Brezilya eklenir (Portekizce çeviri var).
- Meta'da video karşılaştırma testi yapılır.
- Sonra iOS ve pahalı ülkeler.

## Karar ölçütleri
| Ölçü | Hedef |
|---|---|
| 1. gün dönüş (D1) | ≥ %35 → büyüt · %25–35 → takılma noktalarını düzelt, yeniden ölç · < %25 → kanca/ilk bölümler yeniden düşünülür |
| 7. gün dönüş (D7) | iyi: ~%15 |
| Yükleme başı maliyet | tabloya yakın ya da altı → ilgi var |

## Bilinçli olarak dışarıda bırakılanlar
- **AppLovin:** oyunlarda çok güçlü, ama genelde büyük bütçeyle verimli (kesin alt sınır doğrulanmadı). Küçük testte Google daha uygun.
- **Ücretli TikTok reklamı:** bu aşamada gerekmiyor, TikTok organik kullanılacak.
- **iOS ücretli reklam:** maliyet yüksek, Android sonuçlarından sonra.

## Yayın öncesi yapılacaklar
- [ ] İlk 10 bölüm iyileştirmeleri (A/B/C grupları)
- [ ] Kullanıcı testi ve geri bildirimi, ardından düzeltmeler
- [ ] Yeni mekanik fikirleri ve yeni bölümler (40 → 60+; içerik süresi en büyük risk)
- [ ] Firebase olayları doğrulanacak: bölüm başladı/bitti, kaza, ipucu, reklam, oturum
- [ ] İlk 5 kaza videosu (Aşama 0)
- [ ] 14 gün dolunca Android üretim yayını, sonra Aşama 1

## Kaynaklar
- [AppsFlyer Performance Index 2026](https://www.appsflyer.com/blog/measurement-analytics/best-mobile-ad-networks/)
- [AppsFlyer Gaming Benchmarks Q3 2026](https://www.appsflyer.com/blog/measurement-analytics/gaming-app-market-benchmarks-q3/)
- [Tenjin: Ad Monetization in Mobile Games 2026](https://tenjin.com/blog/ad-mon-gaming-2026/)
- [FoxData CPI benchmarks 2026](https://foxdata.com/en/blogs/2026-mobile-game-user-acquisition-cost-benchmarks-how-much-should-you-spend/)
- [AppSamurai: How to market test a mobile game](https://appsamurai.com/blog/how-to-market-test-a-mobile-game/)
- [PocketGamer.biz: Soft launch is changing in 2026](https://www.pocketgamer.biz/soft-launch-is-changing-in-2026-how-and-where-should-you-release-your-game)
