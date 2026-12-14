# Mischief at Home — Kullanıcı Kazanma (UA) ve Gelir Notları

*Hazırlanma: 2026-12-14. Kaynaklar bölüm 6'da. Sayılar sektör ortalamasıdır, bizim oyunun gerçek değeri değildir; asıl hedefleri kendi verimiz belirler. Belirsiz ya da eski veri **[belirsiz]** / **[eski]** diye işaretlendi.*

Bağlam: iPhone önce (App Store), Google Play ~3 hafta sonra (14 günlük kapalı test zorunlu). 40 bölüm, yıldız, ipucu, günlük hediye, haftalık lider tablosu, çevrimdışı. 13+, 11 dil. Gelir: AdMob ödüllü + geçiş reklamı; IAP: reklamsız $2,99, ipucu paketleri $0,99/$1,99/$3,99, başlangıç paketi $1,99 (72 saat). Şu an analiz/attribution SDK'sı yok. Bütçe küçük (birkaç yüz – birkaç bin $).

---

## Özet — 10 madde (öneri sırasıyla)

1. **Önce ölçüm, sonra para.** Lansmandan önce Firebase Analytics + Crashlytics eklenir, AdMob ile Firebase bağlanır (reklam geliri otomatik `ad_impression` olarak gelir), RevenueCat → Firebase entegrasyonu açılır. Bunlar ücretsiz. MMP (AppsFlyer vb.) şimdilik gerekmez.
2. **İlk ücretli kanal: Apple Ads (Search Results, Advanced).** Asgari harcama yok, ATT'den etkilenmez (Apple kendi AdServices atıfını verir), RevenueCat bu atıfı otomatik toplar. Önce **marka + kategori** anahtar kelimeleri, ucuz ülkelerde.
3. **ASO lansmandan önce bitmiş olmalı:** başlık/altbaşlık/anahtar kelime alanı 11 dilde ayrı ayrı, ilk 3 ekran görüntüsü "bebeğin planını boz" fikrini 1 saniyede anlatmalı, 15–30 sn önizleme videosu.
4. **Bedava görünürlük kanalları:** App Store **Featuring Nomination** (lansmandan 6–8 hafta önce, "App Launch" türü), **ön sipariş (pre-order)**, haftalık lider tablosunu **In-App Event** olarak açmak. Hepsi ücretsiz.
5. **Organik kısa video (TikTok/Reels/Shorts) ana büyüme motoru olmalı.** Oyun "bebeğin tuhaf planı / ebeveynin son saniye kurtarışı / komik başarısızlık" kliplerine çok uygun. Haftada 3–5 klip, en iyi çalışanı sonra **Spark Ads** ile paraya çevir.
6. **Adena Baby ile çapraz tanıtım** (aynı geliştirici, aynı kitle: ebeveynler). Ücretsiz, en hedefli kanal. Adena Baby'de kendi "evdeki yaramaz" kartı + iki uygulamaya da Custom Product Page bağlantısı.
7. **Yumuşak lansman (soft launch) 3–4 hafta, ucuz ülkelerde:** Türkiye + Filipinler + Endonezya/Brezilya (ucuz kurulum, dil desteğimiz var) ve ölçüm için bir pahalı İngilizce pazar (Kanada veya Avustralya, düşük bütçe). Hedef: D1 ≥ %35, D7 ≥ %12, D30 ≥ %4, ilk oturum tamamlama ≥ %80.
8. **Gelir: AdMob mediation'a bidding ağları ekle** (AppLovin, Unity/ironSource, Meta, Mintegral, Liftoff). Ayrı AppLovin MAX'e geçmek şimdilik gereksiz; önce AdMob bidding ile eCPM artışını ölç.
9. **IAP düzeni:** reklamsız fiyatını **$3,99–4,99**'a çıkarmayı ve "Reklamsız + 10 ipucu" paketini ($4,99–5,99) A/B denemeyi düşün; başlangıç paketi kalsın ama **ilk takılma anında** (aynı bölümde 2. başarısızlık) gösterilsin. Banner yok.
10. **Ücretli ağlarda (Meta, TikTok, Google App Campaigns, AppLovin) ölçeklendirme ancak D7 ROAS ve geri kazanım (payback) görüldükten sonra.** Bu kanalların asgari bütçesi küçük bütçeyi hızla eritir ve iOS'ta ölçüm (SKAdNetwork/AdAttributionKit) gecikmeli ve kabadır.

---

## 1. Ölçüm önce

### 1.1 Neden şart
Bugün oyunda yalnız AdMob, RevenueCat ve Game Center/Play Games var. Bu hâliyle **kimin kaldığını, hangi bölümde bıraktığını, bir kullanıcının ne kadar kazandırdığını (LTV) bilemeyiz.** LTV bilinmeden bir kuruşluk reklam bile "kâr mı zarar mı" diye değerlendirilemez.

### 1.2 Seçenekler

| Araç | Maliyet | Ne verir | Not |
|---|---|---|---|
| **Firebase Analytics (GA4)** | Ücretsiz | Olaylar, tutma (retention), huniler, kitleler, **AdMob gelirinin otomatik bağlanması**, Google Ads / App Campaigns için dönüşüm, iOS'ta SKAdNetwork dönüşüm değeri şeması | **Önerilen ana araç.** Unity SDK var. |
| **Firebase Crashlytics** | Ücretsiz | Çökme raporu | Zorunlu sayılmalı. |
| **Firebase Remote Config + A/B Testing** | Ücretsiz | Reklam sıklığı, fiyat, ipucu sayısı, başlangıç paketi süresini güncelleme olmadan değiştirme ve deneme | Gelir optimizasyonunun motoru. |
| **GameAnalytics** | Ücretsiz | Oyun odaklı hazır panolar (ilerleme, kaynak akışı, bölüm başarısızlığı), sektör kıyası | İyi ama Firebase ile çakışır. İsteğe bağlı ikinci araç; bölüm zorluğu analizi için pratik. |
| **Unity Analytics (UGS)** | Ücretsiz katman var | Unity içi | Firebase varken gereksiz. |
| **AppsFlyer / Adjust / Singular / Tenjin (MMP)** | Free/küçük katmanlar var, ücretli ağlara geçince maliyetli **[belirsiz: güncel ücretsiz kota her firmada değişti, kayıt öncesi bakılmalı]** | Ağlar arası atıf, SKAN/AAK şema yönetimi, ROAS panosu | **Şimdilik gerekmez.** Meta/TikTok/AppLovin'e ayda birkaç bin $ harcanmaya başlanınca eklenir. |
| **RevenueCat** (zaten var) | Ücretsiz (aylık gelir eşiğine kadar) | IAP geliri, deneme/abonelik; **Apple Ads (AdServices) atıfını otomatik toplar**, Firebase'e satın alma olaylarını gönderebilir | Mevcut altyapıyı kullan; "Apple Search Ads attribution" ayarını aç. |

### 1.3 iOS ölçüm gerçekleri (ATT, SKAdNetwork, AdAttributionKit)
- **ATT izni:** iOS'ta kullanıcıların çoğu izin vermez; reklam ağları kullanıcı bazında atıf yapamaz. ATT penceresi gösterilecekse **1–2 bölüm sonra, açıklama ekranıyla** gösterilsin (ilk açılışta değil). Hiç göstermemek de bir seçenek: o zaman yalnız SKAN/AAK ve Apple Ads atıfı olur.
- **Apple Ads:** ATT'den bağımsız, AdServices API ile kesin atıf verir. Küçük bütçeli iOS'ta en şeffaf kanal budur.
- **SKAdNetwork / AdAttributionKit (AAK):** Apple'ın gizlilik dostu atıfı. Meta, TikTok, Google, AppLovin bununla ölçer. AAK, SKAN'ın üzerine kurulu; iki API birlikte çağrılırsa SKAN güncellemeleri AAK'a da yansır (Apple belgesi). Dönüşüm değerleri ancak gizlilik eşiği aşılınca gelir — **küçük hacimde veri çok kaba/gecikmeli kalır.**
- **Önerilen basit dönüşüm değeri şeması** (Firebase/GA4 konsolundan): ilk 24–48 saatte (a) eğitimi bitirdi, (b) 5. bölümü geçti, (c) 10. bölümü geçti, (d) ödüllü reklam izledi, (e) herhangi bir satın alma. Kaba değer (coarse): low = eğitimi bitirdi, medium = 10. bölüm, high = satın alma.
- **Google Ads:** Google'ın bir yardım sayfası AAK'yı henüz atıf için desteklemediğini söylüyor **[belirsiz: sayfa eski olabilir]**; Firebase SKAN şeması yeterli.

### 1.4 Olay listesi (minimum)
`tutorial_complete`, `level_start`, `level_complete` (bölüm no, yıldız, süre, ipucu sayısı), `level_fail` (bölüm no, sebep), `hint_used` (kaynak: stok/reklam/satın alma), `rewarded_offer_shown` / `rewarded_watched`, `interstitial_shown`, `iap_offer_shown` (hangi teklif, nerede), `purchase` (RevenueCat'ten), `daily_gift_claim` (gün), `leaderboard_open`, `ad_impression` (AdMob'dan otomatik, gelirli).

### 1.5 Temel KPI'lar ve kıyas değerleri

| KPI | Sektör değeri (kaynaklı) | Bizim hedef (öneri) |
|---|---|---|
| D1 tutma | Tüm mobil oyun medyanı ~%22, en iyi %10 ~%40 (GameAnalytics 2025). Bulmaca: ~%32 (Mistplay verisi, Segwise aktarımı); casual/puzzle Android %28–32 **[eski: AppsFlyer 2022]** | ≥ %35 (ölçeklemek için), %40+ çok iyi |
| D7 tutma | Medyan %3,4–3,9, en iyi %10 ~%11–12 (GameAnalytics 2025). Bulmaca ~%12 (Mistplay) | ≥ %12 |
| D30 tutma | Medyan ~%0,7, en iyi %10 ~%4 (GameAnalytics). Bulmaca ~%5 (Mistplay) | ≥ %4. **Not:** 40 bölümlük sınırlı içerik D30'u doğal olarak düşürür; içerik ~1–2 haftada biterse D30 hedefi tutmaz → bölüm ekleme/haftalık etkinlik planı önemli. |
| Oturum süresi | Casual bulmaca tipik 6–10 dk, günde 2–4 oturum **[belirsiz: kaynaksız sektör söylencesi]** | Kendi verimize bakılır |
| ARPDAU | Hybrid-casual bulmacada genelde $0,05–0,20 **[belirsiz]** | iOS Tier-1'de $0,10+ |
| CPI (iOS) | Casual oyun ortalaması iOS **$1,41**, Android **$0,14** (Liftoff+Singular, Şub 2024–Şub 2025). iOS bulmaca CPI: ABD $9,48, Kanada $5,37, Avustralya $6,04, İngiltere $4,71, Almanya $4,23, Fransa $2,85 (AppsFlyer kıyas tablosu) **[belirsiz: yöntem doğrulanamadı]** | Ucuz pazarlarda < $1, Tier-1'de < $4 |
| D30 ROAS | Casual oyun iOS **%47**, Android %15 (Liftoff+Singular 2025) | D7 ROAS ≥ %15–20 ve D30 ≥ %40 görülmeden ölçekleme yok |

### 1.6 LTV hesabı (basit)
- **LTV ≈ ARPDAU × kullanıcı başına ortalama aktif gün sayısı.** Ortalama aktif gün ≈ 1 + D1 + D2 + … + D90 tutmaların toplamı (pratikte D1, D7, D30'dan eğri çizilir).
- Örnek: D1 %35, D7 %12, D30 %4 için 90 günlük ortalama aktif gün ≈ 4–5. ARPDAU $0,10 ise LTV ≈ $0,45; $0,20 ise ≈ $0,90.
- **Sonuç:** ABD'de $5–9'luk bulmaca CPI'ı bizim gibi 40 bölümlük, düşük fiyatlı bir oyunda neredeyse kesin zarardır. Ücretli UA ancak ucuz pazarlarda / Apple Ads marka kelimelerinde / organik kliplerin Spark Ads'e dönüştüğü durumda mantıklı.
- Kural: **CPI < 90 günlük LTV × 0,7** (mağaza payı ve vergiden sonra net) olmadan bir kanalı büyütme. Apple'ın Small Business Program'ı (yıllık $1M altı) IAP payını %15'e indirir; kayıtlı değilse kaydol.

---

## 2. Kanallar

| Kanal | Maliyet seviyesi | En az bütçe | Bize uygunluk | Not |
|---|---|---|---|---|
| **ASO (mağaza sayfası)** | Bedava (emek) | 0 | ★★★★★ | Her şeyin temeli; bölüm 3. |
| **Featuring Nomination (App Store Connect)** | Bedava | 0 | ★★★★★ | "App Launch" adaylığı lansmandan 6–8 hafta önce; güncellemelerde "New Content"/"App Enhancements" tekrar. Bağımsız geliştiriciler de öne çıkarılabilir (Apple). 11 dil + Game Center + erişilebilirlik vurgulanmalı. |
| **App Store ön sipariş (pre-order)** | Bedava | 0 | ★★★★ | Lansmandan önce en fazla ~180 gün açılabilir **[belirsiz: süre Apple sayfasından teyit]**; lansman günü tüm ön siparişler aynı anda indirir → ilk gün sıralama sıçraması. Önerilen süre 2–4 hafta. |
| **In-App Events** | Bedava | 0 | ★★★★ | Haftalık lider tablosu, "Anneler Günü yaramazlıkları" gibi sezonluk bölüm paketleri. Arama sonuçlarında ve Bugün sekmesinde kart olarak görünür; Featuring adaylığına iliştirilebilir. |
| **Custom Product Pages (CPP) + Product Page Optimization (A/B)** | Bedava | 0 | ★★★★ | Her trafik kaynağına ayrı sayfa (Adena Baby'den gelen, TikTok'tan gelen, Apple Ads "ebeveyn" kelimeleri). Haziran 2026'da Apple "Creative Assets" ve Asset Library ekledi; CPP ve PPO ile birlikte çalışıyor. |
| **Apple Ads – Search Results (Advanced)** | Orta | Asgari yok; pratikte günde $5–20 | ★★★★★ | ATT'den etkilenmez, kesin atıf. ABD Oyun kategorisi: CPT $2,03, CPI $4,63, TTR %9,3, CR %61,8 (AppTweak, 2025). Marka kampanyası CPI $3,73, genel kelime $7,84, rakip $8,69, **Discovery (keşif) $1,34** (ABD). Ülke medyan CPI (tüm kategoriler): **Filipinler $0,73, Hindistan $0,89, Endonezya $0,95, Türkiye $1,02, Brezilya $1,05, Meksika $1,10** (AppTweak 2025). Casual oyun CPT $0,40–0,90, CPI $0,60–1,60 (Admiral Media, ABD/UK/AU ağırlıklı). |
| **Apple Ads Basic** | Düşük-orta | Aylık bütçe, yalnız kurulum başına ödeme | ★★★ | Kelime seçimi yok, otomatik. Hızlı başlangıç için olur ama öğrenme sağlamaz. 2025'te Apple Search Ads → "Apple Ads" adını aldı, Basic hâlâ var **[belirsiz: aylık tavan $10.000 mı sınırsız mı kaynaklar çelişiyor]**. Advanced önerilir. |
| **Organik TikTok / Reels / Shorts** | Bedava (emek) | 0 | ★★★★★ | Oyunun özü "bebek komik bir şey planlıyor → ebeveyn son anda engelliyor / engelleyemiyor" kısa klip formatına birebir uyar. Dikey, ilk 1 sn'de bebek eylemde, metin üstte ("Bebeğin planını 3 saniyede boz"), başarısızlık anları da paylaşılır. Haftada 3–5 klip, en az 4–6 hafta düzenli. |
| **TikTok Spark Ads** | Orta | Kampanya ≥ **$50/gün**, reklam grubu ≥ **$20/gün** (TikTok resmî); yükleme kampanyasında önerilen ≥ 20×CPA veya $200 | ★★★ | Yalnız organikte iyi çalışan bir klip varsa. iOS'ta SKAN/AAK ile ölçülür → küçük hacimde kör uçuş. Önce Android'de (Play çıkınca) denemek daha mantıklı. |
| **Meta (Facebook/Instagram) App Ads** | Orta | Resmî asgari düşük, ama uygulama yükleme için pratikte reklam seti başına **~$40+/gün** öneriliyor (üçüncü taraf) **[belirsiz]** | ★★★ | Ebeveyn kitlesi (25–45) Facebook/Instagram'da güçlü. iOS'ta SKAN/AAK ile ölçüm; öğrenme fazı için haftada ~50 dönüşüm gerekir → küçük bütçeyle zor. Android'de daha verimli. |
| **Google App Campaigns (iOS)** | Orta | Günlük bütçe serbest, ama öğrenme için hedef CPI'ın 50 katı/gün öneriliyor **[belirsiz: Google'ın eski en iyi uygulama önerisi]** | ★★ (iOS) / ★★★★ (Android) | iOS'ta Firebase + SKAN şeması gerekir, sonuçlar zayıf. Android'de Google'ın asıl gücü; Play lansmanından sonra düşünülür. |
| **AppLovin / Unity / Mintegral / ironSource (reklam ağları)** | Yüksek | Asgari tutarlar resmî sayfalarda bulunamadı **[belirsiz]**; AppLovin AppDiscovery yönetimli hizmet, self-serve "AppLovin Ads" 2025'te açıldı; pratikte günde $100+ ve MMP gerekir | ★ (şimdilik) | Bulmaca oyunları için en büyük hacim burada ama ROAS optimizasyonu için MMP + yüksek bütçe şart. Ölçeklenme aşamasına kadar ertele. |
| **Reddit / X** | Düşük | Reddit reklamı ~$5/gün **[belirsiz]**; organik bedava | ★★ | r/parenting gibi topluluklarda reklam kokan paylaşım ters teper. r/IndieGaming, r/iosgaming, r/AndroidGaming'de "geliştirme günlüğü / GIF" paylaşımı uygun. X'te #indiedev, #screenshotsaturday. |
| **Influencer / UGC** | Düşük-orta | Mikro içerik üreticisi (10–100 bin) klip başı $50–300 **[belirsiz]**; ürün karşılığı/bedava kod | ★★★★ | Ebeveyn içerik üreticileri ("mom/dad tok") — oyunu kendi çocuk hikâyeleriyle eşleştiren 15 sn'lik videolar. Türkiye, Brezilya, Endonezya'da çok daha ucuz. Satın alınan UGC'yi Spark Ads'e bağla. |
| **Adena Baby çapraz tanıtım** | Bedava | 0 | ★★★★★ | Aynı geliştirici, aynı kitle. Adena Baby'de nazik bir kart ("Bebek uyuyunca biraz da siz oynayın"), App Store'da "Bu geliştiriciden" bölümü otomatik. Adena Baby'nin ebeveyn güvenini bozmayacak, reklam gibi değil öneri gibi. CPP bağlantısıyla ölç. |
| **Basın / YouTuber** | Bedava-düşük | 0 | ★★★ | Pocket Gamer, TouchArcade (forum), 148Apps, Türkiye'de oyun siteleri; mobil oyun YouTuber'larına basın kiti + promosyon kodu. Getirisi düşük ama Featuring için de yararlı. |
| **Product Hunt / indie toplulukları** | Bedava | 0 | ★★ | Oyunlar için Product Hunt etkisi sınırlı; bir günlük görünürlük. Asıl değeri basın kiti/backlink. |
| **Google Play ön kayıt (pre-registration)** | Bedava | 0 | ★★★ | Yeni kişisel hesapta önce kapalı test şartı (12 test kullanıcısı, 14 gün kesintisiz) geçilmeli; üretim erişimi alınmadan ön kayıt açılamayabilir **[belirsiz]**. iOS lansmanında Play'e ön kayıt sayfası hazır olursa iOS kliplerinden gelen Android'li kullanıcı kaybolmaz. |

### 2.1 Yerelleştirmenin UA'ya etkisi
- 11 dil, ucuz ve kalabalık pazarlarda (Türkiye, Brezilya, Endonezya, Filipinler İngilizce, Meksika/Latin Amerika İspanyolca) **mağaza sayfası dönüşümünü artırır ve CPI'ı düşürür.** Apple Ads medyan CPI'ları bu ülkelerde $0,73–1,10 (yukarıda).
- Ama gelir de düşer: reklam eCPM'i Latin Amerika'da iOS ödüllü ~$3,4, Kuzey Amerika'da ~$13,6 (Appodeal Q4 2024). Yani ucuz pazar "öğrenme ve sıralama" için, pahalı pazar "gelir" için.
- Japonca, Korece, Almanca, Fransızca: yüksek eCPM'li pazarlar (Kore iOS ödüllü ~$21). Bu dillerde ASO'yu gerçek anadil kontrolüyle yapmak değerli.

---

## 3. ASO (Mağaza optimizasyonu)

**App Store alanları** (her dil için ayrı):
- **Başlık (30 karakter):** "Mischief at Home: Baby Puzzle" gibi; marka + en güçlü kelime. Türkçe: "Mischief at Home: Bebek Bulmaca" (yerel adı ayrıca düşünülebilir, ör. "Evde Yaramazlık").
- **Altbaşlık (30):** fayda + ikinci kelime: "Stop the toddler's tricks!" / "Bebeğin planını boz!".
- **Anahtar kelime alanı (100 karakter):** virgülle, boşluksuz; başlıkta geçen kelimeyi tekrar etme; tekil yaz. Aday kelimeler: baby, toddler, parent, mom, dad, prank, trick, house, home, family, brain, logic, escape, funny, mischief, kid, puzzle (başlıkta yoksa). Rakiplerle aynı tür kelimeler: "brain test", "save the", "stop", "draw" (yalnız gerçekten ilgiliyse).
- **Hile:** App Store bazı ülkelerde ikinci bir dilin anahtar kelime alanını da dizinler (ör. ABD'de İspanyolca-Meksika; İngiltere'de İngilizce-ABD vb. **[belirsiz: güncel eşleşme listesi Apple/AppTweak'ten kontrol]**). Bu sayede ABD için 200 karakter kelime yazılabilir.
- **Ekran görüntüleri:** ilk 3'ü belirleyici (arama sonucunda görünenler). Her biri tek fikir + büyük kısa yazı: 1) "Bebeğin planı: …" (komik durum), 2) "Engelle!" (oyuncu eylemi), 3) "40 komik ev kazası", 4) günlük hediye/lider tablosu, 5) çevrimdışı oynanır. Dikey, yerelleştirilmiş yazı.
- **Önizleme videosu (15–30 sn):** ilk 3 saniye sessiz izlenir; bebek eylemde açılmalı, logo sona. Videonun poster karesi de ayrı seçilir.
- **Simge:** bebeğin yaramaz yüz ifadesi, açık zemin; PPO ile 2–3 simge A/B denenir.
- **Product Page Optimization:** aynı anda en fazla 3 varyant, en az ~2 hafta veya yeterli gösterim. Önce simge, sonra ilk ekran görüntüsü.
- **Custom Product Pages:** Adena Baby kaynağı, TikTok kaynağı, Apple Ads "baby/toddler" kelimeleri, Apple Ads "brain/puzzle" kelimeleri için ayrı sayfa.
- **Puan/yorum:** `SKStoreReviewController` yılda en fazla 3 kez gösterir; 5. veya 10. bölümü 3 yıldızla geçtikten sonra iste, başarısızlıktan sonra asla.
- **Google Play:** başlık 30, kısa açıklama 80, uzun açıklama 4000 karakter — Play **açıklamayı dizinler**, kelimeleri doğal cümlelerle 3–5 kez geçir. Store listing experiments ile A/B. Play'de ayrıca "custom store listings" (ülkeye/kaynağa göre).

---

## 4. Gelir optimizasyonu

### 4.1 Reklam ağları ve mediation
- **Şu an:** yalnız AdMob. AdMob tek başına teklif rekabeti zayıf olabilir.
- **Öneri 1 (kolay, hemen):** AdMob mediation'da **bidding** ağları ekle: AppLovin, Unity Ads (ironSource/LevelPlay), Meta Audience Network, Mintegral, Liftoff (Vungle), Pangle, InMobi. Her biri bir adapter + hesap demek; Unity'de "Google Mobile Ads Mediation" adapter paketleri var. Paket eklemeden önce **onay** gerekir.
- **Öneri 2 (sonra):** AppLovin MAX'e geçiş. MAX mediation pazarının yarısından fazlasını tutuyor ve Tier-1 tam ekran eCPM'de önde olduğu söyleniyor, ama bu iddialar çoğunlukla rakip satıcı bloglarından; bağımsız, küçük oyun için ölçülmüş bir artış bulunamadı. AdMob Net 21, MAX Net 15 gün ödüyor. **Önce AdMob bidding ile 4–6 hafta ölç; eCPM beklenenden çok düşükse MAX'i dene.**
- **Unutma:** `app-ads.txt` dosyası geliştirici sitesinde olmalı (yoksa eCPM ciddi düşer); her eklenen ağın satırı da eklenmeli.

### 4.2 eCPM kıyas değerleri (USD, 1000 gösterim)

| Bölge / ülke | Ödüllü iOS | Ödüllü Android | Geçiş iOS | Geçiş Android | Kaynak |
|---|---|---|---|---|---|
| ABD | 24,39 | 30,25 | 23,17 | 16,15 | Tenjin×CAS, Q2 2024 **[eski]** |
| Güney Kore | 20,94 | 22,01 | 17,80 | – | Tenjin×CAS, Q2 2024 **[eski]** |
| Kuzey Amerika | ~13,6 | ~9,0 | ~10,4 | ~9,6 | Appodeal Q4 2024 (tüm uygulamalar) |
| Avrupa | ~8,9 | ~5,1 | ~5,3 | ~3,6 | Appodeal Q4 2024 |
| Asya-Pasifik | ~7,5 | ~8,2 | ~5,3 | ~5,5 | Appodeal Q4 2024 |
| Orta Doğu | ~8,4 | ~2,4 | ~3,3 | ~1,6 | Appodeal Q4 2024 |
| Latin Amerika | ~3,4 | ~1,8 | ~2,2 | ~1,3 | Appodeal Q4 2024 |
| Küresel (OS ayrımsız) | 8–18 | | 2,5–5 | | Playwire 2025 **[belirsiz yöntem]**; banner 0,2–0,8 |

TopOn 2025 H1: iOS ödüllü eCPM yıllık ~%18 arttı. Türkiye, Endonezya, Brezilya için ayrı güncel değer bulunamadı; tahminen Latin Amerika/Orta Doğu bandında **[belirsiz]**.

### 4.3 Reklam yerleşimi
- **Ödüllü (ana gelir):** ipucu (mevcut), "son şans / zamanı geri al" (başarısızlık anında — hybridcasual bulmacalarda "fail offer" ilk satın almanın ana kaynağı, AppMagic), günlük hediyeyi **2 katına çıkar**, yıldızı tamamlamak için tek seferlik "3. yıldız" denemesi. Ödüllü reklam her zaman isteğe bağlı ve değerli olmalı.
- **Geçiş (interstitial):** mevcut kural (4. bölümden sonra, en çok 3 bölümde bir / 2 dakikada bir) makul ve muhafazakâr. Remote Config ile **2 bölüm / 90 sn** varyantını A/B dene; D1/D7 tutma düşüyorsa geri al. Kural: ödüllü reklam izleyen oyuncuya o oturumda bir sonraki geçiş reklamını atla (iyi niyet).
- **Banner:** **Yok.** eCPM'i çok düşük ($0,2–1), portrait bulmacada ekranı daraltır, "reklamsız" satın alma motivasyonunu ucuzlatır.
- **Uygulama açılış reklamı (App Open):** önerilmez; ebeveyn kitlesinde rahatsız eder, ilk izlenimi bozar.

### 4.4 IAP fiyat ve paketler
- IAP'a dönüşen oyuncu genelde %2–5 (Unity rehberi). Küçük bulmacada gelirin büyük kısmı reklamdan gelir; IAP "üst kısım".
- **Reklamsız:** $2,99 düşük. Rakip örnek: Coin Sort reklamsızı $6,99, para ve atlama kartıyla paketli. Öneri: **$3,99** tek başına + **"Reklamsız + 10 ipucu" paketi $5,99** (ödüllü reklamlar kalır, isteğe bağlı olduğu için). Fiyatı Remote Config / RevenueCat Offerings ile A/B dene.
- **İpucu paketleri:** $0,99/5, $1,99/15, $3,99/40 iyi bir merdiven (orta paket "en çok tercih" etiketi). Bir ödüllü reklamın ipucu değeriyle tutarlı tut.
- **Başlangıç paketi ($1,99, 72 saat):** kalsın; ama tetikleyici **ilk gerçek takılma anı** olsun (aynı bölümde 2. başarısızlık veya ipucu stoku biterken), sadece ilk açılış değil. İçerik: 10 ipucu + 24 saat reklamsız veya kalıcı reklamsız indirim kuponu.
- **Haftalık etkinlik / lider tablosu ödülleri:** ilk 10 / ilk %10'a ipucu veya kozmetik (bebek kostümü, ev teması). Para ödülü yok.
- **Battle pass-lite:** 40 bölümlük oyun için erken; içerik (yeni bölüm paketleri) gelince "haftalık yaramazlık kartı" (ücretsiz + $2,99 premium yol, ödül: ipucu + kozmetik) düşünülebilir. Color Block Jam gibi büyük hybridcasual bulmacalarda battle pass ortalama sepeti büyütüyor (AppMagic).
- **Abonelik (VIP):** küçük, içeriği sınırlı bulmacada genelde iş yapmaz; ancak sürekli içerik gelirse "haftalık $1,99: reklamsız + günlük 3 ipucu" denenebilir. Şimdilik **önerilmez**.
- **Apple Small Business Program'a kayıt:** IAP komisyonu %30 → %15.

---

## 5. Lansman planı (hafta hafta)

Varsayım: L = iOS küresel lansman günü. Bütçe ~$1.000–3.000.

| Zaman | Yapılacaklar |
|---|---|
| **L−8 hafta** | Firebase (Analytics, Crashlytics, Remote Config, A/B), AdMob↔Firebase bağlama, RevenueCat→Firebase + Apple Ads atıfı, SKAN şeması. `app-ads.txt`. Olay listesini kodla. App Store Connect'te **Featuring Nomination (App Launch)** gönder. Basın kiti (GIF'ler, ekran görüntüleri, kısa tanıtım). |
| **L−7…−5 hafta** | TikTok/Instagram/YouTube hesapları aç, haftada 3–5 klip başlat (geliştirme + komik bölüm anları). Google Play: kapalı test kanalını aç, **12+ test kullanıcısını** topla (aile/arkadaş/Adena Baby kullanıcıları) — 14 gün kesintisiz kalmalı; düşen olursa saat sıfırlanır. |
| **L−5…−2 hafta — Soft launch (iOS)** | Yalnız seçili ülkelerde yayınla: **Türkiye, Filipinler, Endonezya** (ucuz, dil desteği var) + ölçüm için **Kanada veya Avustralya** (pahalı ama İngilizce Tier-1 davranışı). Klasik Kanada/Avustralya giderek pahalılaşıyor; bazı sektör sesleri "geleneksel test pazarlarını unutun, gelir modeline benzeyen pazarı seçin" diyor. Apple Ads Advanced: günlük $10–20, marka dışı kategori kelimeleri + Discovery. Toplam ~$300–600. **Hedef: en az 1.000–2.000 kurulum** ki tutma anlamlı olsun. |
| Soft launch kontrol eşikleri | D1 ≥ %35, D7 ≥ %12, eğitim tamamlama ≥ %85, 1. oturumda 3+ bölüm, çökmesiz kullanıcı ≥ %99,5, ödüllü reklam izleme oranı (DAU içinde) ≥ %30, ARPDAU (Tier-1) ≥ $0,08. Eşik tutmazsa: bölüm 1–5 zorluk eğrisi, eğitim, ipucu akışı düzeltilir; lansman kaydırılır. |
| **L−2 hafta** | Soft launch bulgularıyla güncelleme. App Store **ön siparişi** küresel aç (önceki soft launch ülkeleri hariç). Play **ön kayıt** sayfası (mümkünse). In-App Event hazırla ("İlk haftalık lider tablosu"). |
| **L (Hafta 1)** | Küresel iOS lansmanı. Adena Baby'de çapraz tanıtım kartı (CPP bağlantılı). Basına/YouTuber'lara mail. Reddit/X geliştirici paylaşımları. Apple Ads: **marka kampanyası** (kendi adımız — rakiplerin almaması için) + ucuz ülkelerde kategori kampanyası, günde $20–40. Günlük çökme ve yorum takibi. |
| **Hafta 2** | İlk PPO denemesi (simge). Organik kliplerden en iyi 1–2 tanesi belirlenir. Geçiş reklam sıklığı A/B testi başlar. AdMob bidding ağları eklenmişse eCPM'leri ülke bazında izle. |
| **Hafta 3** | Play kapalı test bitti → üretim erişimi başvurusu (Google incelemesi birkaç gün sürebilir). iOS'tan gelen ilk D7 kohortları: ROAS hesabı. Apple Ads'te D7 ROAS ≥ %15 olan ülke/kelimeler büyütülür, kötüler kapatılır. |
| **Hafta 4 — Android lansmanı** | Google Play küresel yayın. Android için ASO (açıklama dizinleme). Android'de CPI çok düşük (casual ort. $0,14) — **Google App Campaigns** veya **TikTok/Meta** küçük testi ($20–50/gün, 1 hafta) burada daha mantıklı, çünkü Android'de ölçüm daha net. |
| **Hafta 5–6** | İlk içerik güncellemesi (yeni bölümler) + Featuring Nomination "New Content". IAP fiyat testi (reklamsız $2,99 vs $3,99). En iyi organik klibi Spark Ads ile tek pazarda dene (≥ $50/gün, 5–7 gün). |
| **Hafta 7–8** | Karar noktası: D30 kohortu ve 30 günlük LTV hesaplanır. **CPI < net LTV × 0,7** olan kanal/ülke varsa bütçe orada artırılır; yoksa ücretli UA durdurulur, organik + ASO + içerik güncellemesiyle devam. Ücretli harcama ayda $3–5 bin'i geçecekse MMP (AppsFlyer/Adjust/Tenjin) eklenir. |

Not: Moloco verisine göre ABD hedefli oyunların medyan soft launch süresi 2022'de 60 günden 2025'te 108 güne çıkmış. Bizim 3–4 haftalık plan küçük bir tek oyunculuk bulmaca için yeterli, ama eşikler tutmazsa uzatmaktan çekinilmemeli.

---

## 6. Kaynaklar

**Apple Ads / ASO / App Store**
- AppTweak — Apple Ads benchmarks 2026 (2025 verisi, ABD Oyun CPT/CPI, ülke CPT/CPI): https://www.apptweak.com/aso-blog/apple-ads-benchmarks
- Admiral Media — Apple Search Ads benchmarks (casual oyun CPT/CPI aralıkları): https://admiral.media/apple-search-ads-benchmarks/
- SplitMetrics — Apple Ads Search Results Benchmarks 2026 (ülke verisi form arkasında): https://splitmetrics.com/apple-ads-search-results-benchmarks-2026/benchmarks-by-markets
- AppDeveloperMagazine — Apple Ads Search Results Benchmarks 2025: https://appdevelopermagazine.com/apple-ads-search-results-benchmarks-report-2025/
- Apple — Apple Ads çözümlerini karşılaştır: https://ads.apple.com/app-store/help/apple-ads-basic/0001-compare-apple-ads-solutions
- Apple — Apple Search Ads Advanced (asgari harcama yok): https://searchads.apple.com/advanced
- Search Engine Land — Apple Ads (ad değişikliği, 2025): https://searchengineland.com/apple-ads-what-to-know-463194
- Apple — Getting featured on the App Store: https://developer.apple.com/app-store/getting-featured
- Apple — Featuring nomination (App Store Connect Yardım): https://developer.apple.com/help/app-store-connect/manage-featuring-nominations/nominate-your-app-for-featuring/
- Apple Newsroom (Haziran 2026) — yeni App Store özellikleri (Creative Assets, Asset Library): https://www.apple.com/newsroom/2026/06/apple-expands-app-store-capabilities-to-help-developers-grow-and-reach-new-users/

**Ölçüm / atıf**
- Apple — AdAttributionKit ile ölçüm: https://developer.apple.com/app-store/ad-attribution
- Apple — AdAttributionKit / SKAdNetwork birlikte çalışma: https://developer.apple.com/documentation/adattributionkit/adattributionkit-skadnetwork-interoperability
- Google — iOS App Campaigns en iyi uygulamalar: https://support.google.com/google-ads/answer/10384955
- Google Analytics — Advertising and attribution (SKAN şeması): https://support.google.com/analytics/answer/13165271
- Unity — SKAdNetwork dönüşüm değerleri: https://docs.unity.com/acquire/en-us/manual/skadnetwork-conversion-values
- Adjust — WWDC25 AdAttributionKit değişiklikleri: https://www.adjust.com/blog/wwdc-adattributionkit-2025/

**Tutma / CPI / ROAS**
- GameDev Reports — GameAnalytics Mobile Gaming Benchmarks 2025: https://gamedevreports.substack.com/p/gameanalytics-mobile-gaming-benchmarks
- GameAnalytics 2025 benchmarks PDF: https://investgame.net/wp-content/uploads/2025/02/2025-GameAnalytics-Mobile-Gaming-Benchmarks.pdf
- Segwise — tür bazında tutma (Mistplay verisi): https://segwise.ai/blog/mobile-gaming-app-user-retention-strategies.md
- Game Growth Advisor — KPI benchmarks 2026: https://gamegrowthadvisor.com/blog/2026-03-17-mobile-game-kpis-benchmarks-2026/
- RocketShip HQ — Liftoff/Singular Casual Gaming Apps Report 2025 özeti: https://www.rocketshiphq.com/unity-liftoff-mobile-gaming-report-2025-summary/
- Liftoff — 2025 Casual Gaming Apps Report: https://liftoff.ai/?p=34267
- AppsFlyer — Gaming app benchmarks (ülke bazında bulmaca CPI): https://www.appsflyer.com/?p=549948

**Reklam geliri / mediation / IAP**
- Playio — Mobile game eCPM benchmarks 2026 (Tenjin×CAS, Appodeal, Playwire aktarımı): https://blog.playio.co/mobile-game-ecpm-benchmarks-2026
- Appodeal — Mobile eCPM Report Q4 2024: https://appodeal.com/the-mobile-ecpm-report-updated-q4-2024-view
- TopOn — Global Mobile Games Monetization Report 2025 H1: https://mores.toponad.com/reports/TopOn%20Global%20Mobile%20Games%20Monetization%20Report%20_%202025%20H1.pdf
- Tenjin — Ad monetization gaming 2026: https://tenjin.com/tr/blog/ad-mon-gaming-2026/
- PocketGamer.biz — Mediation alanında 9 gerçek (2025): https://www.pocketgamer.biz/nine-facts-about-the-mediation-space-in-2025
- Gamigion — Mediation savaşları 2026: https://www.gamigion.com/are-ad-mediation-platform-wars-back-in-2026/
- CAS.AI — En iyi reklam ağları 2025 (satıcı kaynağı): https://cas.ai/blog/the-best-mobile-ad-networks/
- Unity — Mobile game monetization guide (%2–5 IAP dönüşümü): https://unity.com/resources/mobile-game-monetization-guide
- AppMagic — Hybridcasual bulmacalar, başarısızlık teklifleri: https://appmagic.rocks/blog/fail-offers
- AppMagic — Hybridcasual Q2 2025 (Color Block Jam battle pass / No Ads): https://appmagic.rocks/blog/q2hybridcasual-2025

**Ücretli sosyal / ağlar**
- TikTok Ads Manager — bütçe kuralları: https://ads.tiktok.com/help/article/budget
- TikTok — bütçe en iyi uygulamaları: https://ads.tiktok.com/help/article/budget-best-practices
- RocketShip HQ — Meta app install test bütçesi: https://www.rocketshiphq.com/ideal-meta-campaign-budget-app-install-testing/
- Meta Ads asgari bütçe 2026 (üçüncü taraf): https://www.tryvizup.com/blog/meta-ads-minimum-budget-requirements-2026
- AppLovin — AppLovin Ads herkese açık: https://www.applovin.com/en/blog/applovin-ads-now-open

**Lansman / Google Play**
- Google Play — kişisel hesaplar için test şartı (12 kişi, 14 gün): https://support.google.com/googleplay/android-developer/answer/14151465
- Android Authority — 20'den 12 test kullanıcısına iniş: https://www.androidauthority.com/google-play-app-testing-requirement-3510580
- PocketGamer.biz — Soft launch 2026'da değişiyor: https://www.pocketgamer.biz/soft-launch-is-changing-in-2026-how-and-where-should-you-release-your-game
- GameDev Reports — Moloco: soft launch süreleri: https://gamedevreports.substack.com/p/moloco-how-the-best-mobile-games
- Adjust — Soft launch stratejileri: https://www.adjust.com/blog/soft-launch-strategies-to-boost-user-acquisition/
- GameAnalytics — Soft launch rehberi: https://www.gameanalytics.com/blog/soft-launch-guide
