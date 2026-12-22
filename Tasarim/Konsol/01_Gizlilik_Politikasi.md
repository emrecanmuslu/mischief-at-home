# 01 — Gizlilik politikası (tr + en)

**Durum:** Yayında **eski** bir sürüm var (2026-12-14): `https://emrecanmuslu.github.io/mischief-at-home-gizlilik/` (depo `emrecanmuslu/mischief-at-home-gizlilik`, son commit `01daaac`). O metin artık **koda uymuyor**:
- "Başka analiz aracı kullanmıyoruz" diyor → Firebase Analytics + Crashlytics eklendi (`Assets/_Oyun/Kod/Cekirdek/Analiz.cs`).
- "Oyun 13 yaş ve üzeri içindir" diyor → karar **karma kitle + yaş kapısı** (2026-12-22).
- "İlerleme yalnız cihazda" diyor → bulut kaydı var (Play Games kayıtlı oyun / iCloud, `Cekirdek/BulutKayit.cs`).
- Yıldız paketleri, ebeveyn kapısı, bildirimler, paylaşım, Play yaş sinyali, dil paketleri yok.

Aşağıdaki metin bu eski sayfanın **yerine geçecek güncel hâlidir**. Aynı içerik GitHub Pages'e doğrudan konabilecek biçimde `01_Gizlilik_Politikasi_index.html` dosyasında da var (eski `index.html`'in yerine geçer). **Yayına alma kullanıcı onayıyla** (Yayin_Listesi: "yayına alma onayı kullanıcıda").

**Yer tutucular (yayından önce doldurulacak):**
- `support@adenababy.com`: **KULLANICI KARARI.** Yayındaki eski sayfada `support@adenababy.com` yazıyor (kullanıcının kendi koyduğu adres). Aynı adres kalabilir ya da oyuna özel yeni bir adres açılabilir. Mağazalardaki "iletişim e-postası" ile aynı olmalı.
- `[YAYIN_TARIHI]`: sayfanın yayınlandığı gün.
- `2 ay`: Firebase konsolu → Analytics → Data retention ayarı (varsayılan **2 ay**, en çok 14 ay). **KULLANICI KARARI**; öneri 2 ay (az veri, az risk).

## Kanıt tablosu (metindeki her iddia koddan)

| İddia | Kanıt |
|---|---|
| Yaş kapısı: yalnız doğum yılı, ön seçimsiz; yıl cihazda kalır, analitiğe yalnız "13 altı mı" gider | `Arayuz/YasKapisi.cs:11-17, 24-32, 174-176`; `Cekirdek/Analiz.cs:139-147` |
| Yıl farkı 13 olan da çocuk sayılır | `Arayuz/YasKapisi.cs:16, 31` |
| Android'de Google Play yaş sinyali sorulur; sonuç cihazda saklanır | `Arayuz/YasKapisi.cs:18-20, 45-53`; `Cekirdek/YasSinyali.cs:52` (`yas.sinyal`); `Plugins/Android/mainTemplate.gradle:16` (age-signals 0.0.6) |
| Firebase yaş kapısından önce hiçbir şey göndermez (derlemede kapalı başlar) | `Cekirdek/Analiz.cs:17-20, 31-52`; `Editor/DerlemeAraci.cs:123-141` |
| 13 altı: reklam depolama/verisi/kişiselleştirme izni hep kapalı (reklam kimliği toplanmaz) | `Cekirdek/VeriIzni.cs:13-16, 65-76` |
| 13+ Avrupa: TCF izinlerine göre; izin gerekmeyen bölgede açık | `Cekirdek/VeriIzni.cs:68-75` |
| Crashlytics: çökme raporu, 13 altında da açık (iç işleyiş) | `Cekirdek/Analiz.cs:40-41` |
| Analitik olayları: seviye, kaza, ipucu, reklam teklifleri, dükkân, satın alma, sandık, takvim, Evim, bildirim, paylaşım; kişisel veri / kullanıcı kimliği yok | `Cekirdek/Analiz.cs:83-165`; kodda `SetUserId` yok (arama boş) |
| AdMob: 13 altı çocuk işareti + en çok G + kişiselleştirme kapalı; 13+ en çok T | `Cekirdek/ReklamAgi.cs:45-55` |
| UMP izin formu ve iOS ATT 1. seviye sonunda; 13 altına gösterilmez | `Cekirdek/Reklam.cs:66-96`; `Akis/OyunAkisi.IlkOturum.cs:39-53` |
| Ayarlar'da "Gizlilik politikası" ve (gerektiğinde) "Reklam izinleri" | `Akis/OyunAkisi.Panolar.cs:36-41, 189` |
| RevenueCat yaş kapısından sonra; anonim kimlik + satın alma geçmişi | `Akis/OyunAkisi.IlkOturum.cs:35-37`; `Cekirdek/Magaza.cs:82-97` (kullanıcı kimliği verilmiyor → anonim) |
| Ürünler: Reklamsız, ipucu 5/15/40, başlangıç paketi, yıldız 10/30/80 | `Cekirdek/Magaza.cs:31-44` |
| 13 altı satın alma ebeveyn kapısından geçer | `Cekirdek/Magaza.cs:186-229` |
| Sıralama + oyun servisi + Android bulut kaydı 13 altında ve yaş bilinmezken kapalı | `Cekirdek/Siralama.cs:90-102, 187`; `Cekirdek/BulutKayit.cs:44-46` |
| Sıralamada görünen ad ve puan başka oyunculara görünür | `Cekirdek/Siralama.cs:260-283` |
| Bulut kaydı: Android Play Games kayıtlı oyun, iOS iCloud anahtar-değer | `Cekirdek/BulutKayit.cs:16-19, 41-47`; `Editor/DerlemeAraci.cs:190` |
| Bildirimler yalnız yerel (sunucu yok), 13 altına sorulmaz | `Cekirdek/Bildirimler.cs:9-13, 79, 90, 98` |
| Paylaşım: sistem paylaşım menüsü, oyuncu başlatır; 13 altında kapalı | `Arayuz/PaylasimKarti.cs:50-65` |
| Kaza fotoğrafları (albüm) yalnız cihazda | `Akis/OyunAkisi.Album.cs:28` (`persistentDataPath/Album`) |
| Dil paketleri mağazadan indirilir (Play Asset Delivery / iOS On-Demand Resources) | `Cekirdek/DilFontu.cs:9-14` |
| Hesap yok, sohbet yok, kullanıcı içeriği yok | kod araması; yayin_uyumluluk.md V10 |

---

## TÜRKÇE METİN

# Mischief at Home — Gizlilik Politikası

Son güncelleme: [YAYIN_TARIHI]

Bu politika, Mekansuz Games ("biz") tarafından yayımlanan **Mischief at Home** mobil oyununun ("Oyun") hangi bilgileri işlediğini, kullandığı üçüncü taraf hizmetleri ve seçimlerinizi açıklar. Oyunda kullanıcı hesabı, sohbet ya da kullanıcıların birbirine içerik gönderdiği bir alan yoktur. Adınızı, e-posta adresinizi, telefon numaranızı ya da kesin konumunuzu istemeyiz.

## 1. Kısaca
- İlk açılışta oyun yalnızca **doğum yılınızı** sorar. Yıl cihazınızda kalır; bize ya da hizmet sağlayıcılara yalnızca "13 yaşından küçük mü" bilgisi gider.
- Yaşınız belli olmadan hiçbir analiz, çökme raporu ya da reklam verisi gönderilmez.
- **13 yaşından küçük oyuncular** kişiselleştirilmiş reklam görmez; reklam kimliği toplanmaz; satın almalar bir yetişkinin çözeceği bir sorudan geçer; paylaşım, sıralama ve oyun servisi girişi kapalıdır.
- Kişisel verilerinizi para karşılığı satmayız.

## 2. Yaş ekranı ve çocuklar
Oyun genel kitleye yöneliktir (çocuklara özel bir oyun değildir) ama çocuklar da oynayabilir. Bu yüzden ilk açılışta tarafsız bir yaş ekranı gösterilir: hiçbir yıl önceden seçili gelmez. Yalnız yıl sorulduğu için sınırda korumacı davranırız: bu yıldan doğum yılınız çıkarılınca 13 ya da daha az kalıyorsa 13 yaşından küçük sayılırsınız.

Android'de, Google Play destekliyorsa, Google Play'den cihazdaki hesap için bir **yaş aralığı sinyali** de istenebilir. Bu sinyal yalnızca yaş grubunu belirlemek için kullanılır ve cihazda saklanır. Yaş ekranı ile sinyal farklı derse küçük olan yaş esas alınır.

**13 yaşından küçük oyuncular için:**
- Reklamlar "çocuğa yönelik" işaretiyle ve kişiselleştirilmeden, yalnızca genel izleyiciye uygun (G) içerikle istenir. Reklam kimliği reklam ya da analiz için kullanılmaz. İzin formu ve iOS izleme izni penceresi gösterilmez.
- Satın almadan önce bir yetişkinin çözmesi gereken bir çarpma sorusu (ebeveyn kapısı) çıkar.
- Paylaşım, haftalık sıralama, oyun servisi girişi (Game Center / Play Oyunlar), Android bulut kaydı, süreli teklifler, kendiliğinden açılan reklam teklifleri ve bildirim izni kapalıdır.
- Toplanan veriler, oyunun çalışması için gereken kalıcı tanımlayıcılarla sınırlıdır (çökme raporu, oyunun nasıl çalıştığına dair kimliksiz istatistik, satın alma doğrulaması, reklam gösterim sıklığının sınırlanması). Bunlar davranışa dayalı reklam için kullanılmaz.

Bir çocuğun bilgilerinin bu politikaya aykırı biçimde işlendiğini düşünüyorsanız support@adenababy.com adresine yazın; inceleyip silinmesi için gereken adımları atarız.

## 3. Cihazınızda saklanan bilgiler
Oyun ilerlemeniz, yıldızlarınız, ipucu bakiyeniz, Evim düzeniniz, ayarlarınız, doğum yılınız ve kaza fotoğrafı albümünüz **cihazınızda** saklanır. Kendi sunucumuz yoktur. Oyunu kaldırmak bu verileri siler.

## 4. Bulut kaydı
İlerlemenizi cihazlar arasında korumak için bir yedek tutulur:
- **Android:** Google Play Oyunlar'a giriş yaptıysanız (13 yaş ve üstü), ilerleme paketi Play Oyunlar'ın "kayıtlı oyunlar" alanına yazılır.
- **iOS:** ilerleme paketi kendi iCloud hesabınızdaki anahtar-değer deposuna yazılır.

Yedekte yalnızca oyun ilerlemesi vardır (açık seviyeler, yıldızlar, ev düzeni gibi). Bu verilere biz erişmeyiz; Google ya da Apple tarafından kendi koşullarıyla saklanır.

## 5. Kullandığımız hizmetler ve işledikleri veriler

**Google Firebase Analytics (analiz).** Yaş ekranından sonra başlar. Oyunun nasıl oynandığını anlamak için olay gönderir: seviye başlangıcı ve bitişi, kaza, ipucu kullanımı, reklam tekliflerine verilen cevap, dükkânın açılması, satın alma denemesi ve sonucu, sandık, günlük hediye, Evim'deki eşya alımları, bildirim izni cevabı, paylaşım düğmesine basılması. Bunlarla birlikte uygulama örneği kimliği, cihaz modeli, işletim sistemi, dil, uygulama sürümü ve IP adresinden çıkarılan yaklaşık konum (ülke/şehir düzeyi) işlenir. Adınızı ya da bir kullanıcı kimliğinizi göndermeyiz. Reklam kimliği yalnızca 13 yaş ve üstünde, izin verilen durumlarda kullanılabilir. Olay verisi 2 ay saklanır.

**Google Firebase Crashlytics (çökme raporu).** Yaş ekranından sonra başlar. Oyun çökerse çökme izi, o anki oyun durumu (ör. hangi seviyede olduğunuz), cihaz modeli, işletim sistemi ve bir kurulum kimliği gönderilir. Amaç hataları düzeltmektir. Çökme raporları en çok 90 gün saklanır.

**Google AdMob ve Google Kullanıcı Mesajlaşma Platformu (reklam ve izin).** İlk açılışta 1. seviye bittikten sonra başlar. Reklam göstermek, ölçmek, gösterim sıklığını sınırlamak ve sahteciliği önlemek için şunları işleyebilir: reklam kimliği (Android Reklam Kimliği; iOS'ta IDFA yalnızca izlemeye izin verirseniz), uygulama kümesi kimliği, cihaz bilgileri, IP adresi ve ondan çıkarılan yaklaşık konum, reklam etkileşimleri (gösterim, tıklama, izleme) ve tanılama verileri. Avrupa Ekonomik Alanı, Birleşik Krallık ve İsviçre'de kişiselleştirilmiş reklam ve reklam ölçümü için onayınız Google'ın izin formuyla istenir. 13 yaşından küçük oyunculara reklamlar çocuğa yönelik işaretle ve kişiselleştirilmeden istenir. Ayrıntı: [Google Gizlilik Politikası](https://policies.google.com/privacy?hl=tr), [Google'ın, hizmetlerini kullanan uygulamalardaki bilgileri nasıl kullandığı](https://policies.google.com/technologies/partner-sites?hl=tr).

**RevenueCat (uygulama içi satın alma).** Yaş ekranından sonra başlar. Satın almaları (reklamları kaldırma, ipucu paketleri, başlangıç paketi, yıldız paketleri) doğrulamak ve geri yüklemek için rastgele üretilmiş anonim bir uygulama kullanıcı kimliği, satın alma geçmişi ve makbuzlar, cihaz ve uygulama bilgileri ile IP adresinden çıkarılan ülke bilgisini işler. Ödemeyi Apple ya da Google yapar; adınız ya da kart bilgileriniz bize veya RevenueCat'e gelmez. Ayrıntı: [RevenueCat Gizlilik Politikası](https://www.revenuecat.com/privacy).

**Apple Game Center (iOS) / Google Play Oyunlar (Android) (haftalık sıralama).** Yalnızca 13 yaş ve üstünde. Oyuncu kimliğiniz, oyuncu adınız ve haftalık puanınız sıralamaya gönderilir; adınız ve puanınız öbür oyuncular tarafından görülebilir. Görünürlüğü Game Center / Play Oyunlar profil ayarlarınızdan yönetirsiniz.

**Apple App Store / Google Play.** Ödemeleri, uygulama içi değerlendirme penceresini ve indirilebilir dil paketlerini (Japonca, Korece, Rusça, Çince yazı tipleri) kendi koşulları ve gizlilik politikalarıyla yürütür.

**Bildirimler.** Hatırlatma bildirimleri (ör. günlük hediye) cihazınızda planlanır; bunun için bir sunucuya veri gönderilmez. İzin yalnızca 13 yaş ve üstüne sorulur, Ayarlar'dan kapatılabilir.

**Paylaşım.** Paylaş düğmesine basarsanız oyun bir kart görseli hazırlar ve cihazınızın paylaşım menüsünü açar. Görseli nereye göndereceğinize siz karar verirsiniz; biz görmeyiz. 13 yaşından küçük oyunculara bu düğme gösterilmez.

## 6. Hukuki dayanaklar (Avrupa Ekonomik Alanı, Birleşik Krallık, İsviçre)
- **Onay:** kişiselleştirilmiş reklam, reklam ölçümü ve cihazda reklam amaçlı bilgi saklama.
- **Meşru menfaat:** çökme raporları, oyunun iyileştirilmesi için analiz, kişiselleştirilmemiş reklam, sahteciliğin önlenmesi.
- **Sözleşmenin ifası:** satın aldığınız içeriğin verilmesi ve geri yüklenmesi.
- **Yasal yükümlülük:** yaş ekranı ve çocuklara yönelik korumalar.

## 7. Seçimleriniz
- **Reklam izinleri (AEA/BK/İsviçre ve gerektiği yerlerde):** Oyun Ayarlar → **Reklam izinleri** satırından onayınızı istediğiniz zaman değiştirebilirsiniz.
- **iOS izleme izni:** Ayarlar → Gizlilik ve Güvenlik → İzleme'den değiştirebilirsiniz. Reddederseniz IDFA paylaşılmaz.
- **Android reklam kimliği:** cihazın Ayarlar → Gizlilik → Reklamlar (ya da Ayarlar → Google → Reklamlar) bölümünden sıfırlayabilir ya da silebilirsiniz.
- **Sıralama:** Game Center / Play Oyunlar oturumunu kapatarak puan göndermeyi durdurabilirsiniz.
- **Bildirimler:** Oyun Ayarlar → Bildirimler ya da cihaz ayarları.
- **Reklamları kaldır / Başlangıç paketi** satın alındığında geçiş reklamları kalkar; ödüllü reklamlar yalnızca siz isterseniz oynar.

## 8. Saklama ve silme
- Cihazdaki veriler oyunu kaldırana kadar kalır.
- Analiz olayları 2 ay, çökme raporları en çok 90 gün saklanır.
- Satın alma kayıtları, satın almaları geri yükleyebilmeniz ve yasal yükümlülükler için gerektiği sürece saklanır.
- Play Oyunlar verilerinizi Play Oyunlar profilinizden, iCloud verilerinizi iCloud depolama ayarlarınızdan silebilirsiniz.
- Silme talebi için support@adenababy.com adresine yazın. Hesap tutmadığımız için sizi tanıyamayabiliriz; talebinizi hizmet sağlayıcılara iletmemize yardımcı olacak bilgileri (ör. satın alma makbuzu) isteyebiliriz.

## 9. Haklarınız
Bulunduğunuz yere göre verilerinize erişme, düzeltme, silme, işlemeyi kısıtlama, itiraz etme, taşıma ve onayınızı geri çekme haklarınız olabilir. Avrupa'da bir veri koruma kurumuna şikâyet hakkınız vardır. Kaliforniya ve benzeri ABD eyaletlerinde: kişisel bilgileri para karşılığı satmayız; ancak reklam ortaklarımızın reklam kimliği gibi bilgileri işlemesi bazı eyalet yasalarında "paylaşım" sayılabilir. Bundan, cihazınızdaki reklam kimliğini silerek ya da sıfırlayarak ve gösteriliyorsa Oyun Ayarlar → Reklam izinleri'nden vazgeçebilirsiniz. Haklarınızı kullanmak için support@adenababy.com adresine yazın.

## 10. Uluslararası aktarım
Hizmet sağlayıcılarımız (Google, RevenueCat, Apple) verileri bulunduğunuz ülke dışında, ör. ABD'de işleyebilir. Bu aktarımlar sağlayıcıların standart sözleşme maddeleri gibi yasal güvenceleriyle yapılır.

## 11. Güvenlik
Oyunun ve kullandığı hizmetlerin gönderdiği veriler aktarım sırasında şifrelenir (HTTPS/TLS).

## 12. Değişiklikler
Bu politikayı güncelleyebiliriz. Yukarıdaki tarih son sürümü gösterir. Önemli değişikliklerde oyun içinde ya da mağaza sayfasında haber veririz.

## 13. İletişim
Mekansuz Games — support@adenababy.com

---

## ENGLISH TEXT

# Mischief at Home — Privacy Policy

Last updated: [YAYIN_TARIHI]

This policy explains what information the mobile game **Mischief at Home** ("the Game"), published by Mekansuz Games ("we", "us"), processes, which third-party services it uses, and the choices you have. The Game has no user accounts, no chat and no area where players send content to each other. We do not ask for your name, email address, phone number or precise location.

## 1. Summary
- On first launch the Game asks only for your **year of birth**. The year stays on your device; only whether you are under 13 is sent to us or our service providers.
- No analytics, crash reports or advertising data are sent before your age is known.
- **Players under 13** do not receive personalised ads, their advertising ID is not collected, purchases go through a question an adult has to answer, and sharing, leaderboards and game-service sign-in are turned off.
- We do not sell your personal information for money.

## 2. Age screen and children
The Game is made for a general audience (it is not a children's game), but children may play it too. On first launch we therefore show a neutral age screen: no year is pre-selected. Because we only ask for the year, we treat the boundary conservatively: if the current year minus your birth year is 13 or less, you are treated as under 13.

On Android, where Google Play supports it, the Game may also ask Google Play for an **age-range signal** for the account on the device. This signal is used only to determine your age group and is stored on your device. If the age screen and the signal disagree, the younger age applies.

**For players under 13:**
- Ads are requested as child-directed and non-personalised, limited to content suitable for general audiences (G). The advertising ID is not used for advertising or analytics. The consent form and the iOS tracking prompt are not shown.
- Before any purchase, a multiplication question that an adult needs to solve (parental gate) is shown.
- Sharing, the weekly leaderboard, game-service sign-in (Game Center / Play Games), Android cloud save, time-limited offers, automatic ad offers and the notification permission request are turned off.
- Data collected is limited to persistent identifiers needed to operate the Game (crash reports, non-identifying statistics about how the Game works, purchase validation, ad frequency capping). It is not used for behavioural advertising.

If you believe a child's information has been processed in a way that does not match this policy, contact us at support@adenababy.com and we will review it and take the steps needed to delete it.

## 3. Information stored on your device
Your game progress, stars, hint balance, home layout, settings, year of birth and accident photo album are stored **on your device**. We do not run our own servers. Uninstalling the Game deletes this data.

## 4. Cloud save
To keep your progress across devices, a backup is kept:
- **Android:** if you are signed in to Google Play Games (13 and over), your progress package is written to Play Games "saved games".
- **iOS:** your progress package is written to the key-value store in your own iCloud account.

The backup contains game progress only (such as unlocked levels, stars and home layout). We do not access it; Google or Apple stores it under their own terms.

## 5. Services we use and the data they process

**Google Firebase Analytics (analytics).** Starts after the age screen. Sends events to help us understand how the Game is played: level start and end, accidents, hint use, responses to ad offers, opening the shop, purchase attempts and results, chests, daily gifts, home item purchases, the notification-permission answer and taps on the share button. Along with these, an app-instance ID, device model, operating system, language, app version and approximate location derived from your IP address (country/city level) are processed. We do not send your name or any user ID. The advertising ID may be used only for players 13 and over, where permitted. Event data is kept for 2 ay.

**Google Firebase Crashlytics (crash reporting).** Starts after the age screen. If the Game crashes, the stack trace, the game state at that moment (for example which level you were on), device model, operating system and an installation ID are sent. The purpose is to fix bugs. Crash reports are kept for up to 90 days.

**Google AdMob and Google User Messaging Platform (ads and consent).** On first launch it starts after level 1 is completed. To show and measure ads, cap how often they appear and prevent fraud, it may process: the advertising ID (Android Advertising ID; on iOS the IDFA only if you allow tracking), app set ID, device information, IP address and approximate location derived from it, ad interactions (impressions, clicks, views) and diagnostic data. In the European Economic Area, the UK and Switzerland your consent for personalised ads and ad measurement is requested through Google's consent form. For players under 13, ads are requested as child-directed and non-personalised. More: [Google Privacy Policy](https://policies.google.com/privacy), [How Google uses information from apps that use its services](https://policies.google.com/technologies/partner-sites).

**RevenueCat (in-app purchases).** Starts after the age screen. To validate and restore purchases (remove ads, hint packs, starter pack, star packs) it processes a randomly generated anonymous app user ID, your purchase history and receipts, device and app information, and the country derived from your IP address. Payments are handled by Apple or Google; your name and card details are not sent to us or to RevenueCat. More: [RevenueCat Privacy Policy](https://www.revenuecat.com/privacy).

**Apple Game Center (iOS) / Google Play Games (Android) (weekly leaderboard).** Only for players 13 and over. Your player ID, player name and weekly score are submitted to the leaderboard; your name and score may be visible to other players. You control visibility in your Game Center / Play Games profile settings.

**Apple App Store / Google Play.** Handle payments, the in-app review prompt and downloadable language packs (Japanese, Korean, Russian and Chinese fonts) under their own terms and privacy policies.

**Notifications.** Reminder notifications (such as the daily gift) are scheduled on your device; no data is sent to a server for this. Permission is requested only from players 13 and over and can be turned off in Settings.

**Sharing.** If you tap Share, the Game creates a card image and opens your device's share menu. You decide where the image goes; we do not see it. The button is not shown to players under 13.

## 6. Legal bases (EEA, UK, Switzerland)
- **Consent:** personalised ads, ad measurement and storing advertising information on your device.
- **Legitimate interests:** crash reporting, analytics to improve the Game, non-personalised ads, fraud prevention.
- **Performance of a contract:** delivering and restoring content you purchase.
- **Legal obligation:** the age screen and protections for children.

## 7. Your choices
- **Ad consent (EEA/UK/Switzerland and where required):** change your choice at any time from the Game's Settings → **Ad consent** row.
- **iOS tracking:** Settings → Privacy & Security → Tracking. If you decline, the IDFA is not shared.
- **Android advertising ID:** reset or delete it in your device's Settings → Privacy → Ads (or Settings → Google → Ads).
- **Leaderboard:** sign out of Game Center / Play Games to stop submitting scores.
- **Notifications:** the Game's Settings → Notifications, or your device settings.
- Buying **Remove ads** or the **Starter pack** removes interstitial ads; rewarded ads play only when you choose.

## 8. Retention and deletion
- Data on your device stays until you uninstall the Game.
- Analytics events are kept for 2 ay; crash reports for up to 90 days.
- Purchase records are kept as long as needed to let you restore purchases and to meet legal obligations.
- You can delete Play Games data from your Play Games profile and iCloud data from your iCloud storage settings.
- To request deletion, email support@adenababy.com. Because we do not keep accounts, we may not be able to identify you; we may ask for information (such as a purchase receipt) that helps us pass your request to our service providers.

## 9. Your rights
Depending on where you live, you may have the right to access, correct, delete, restrict or object to the processing of your data, to data portability and to withdraw consent. In Europe you may lodge a complaint with a data protection authority. California and similar US states: we do not sell personal information for money; however, our ad partners' processing of information such as the advertising ID may count as "sharing" under some state laws. You can opt out by deleting or resetting the advertising ID on your device and, where shown, through the Game's Settings → Ad consent. To exercise your rights, email support@adenababy.com.

## 10. International transfers
Our service providers (Google, RevenueCat, Apple) may process data outside your country, for example in the United States. These transfers rely on legal safeguards such as the providers' standard contractual clauses.

## 11. Security
Data sent by the Game and the services it uses is encrypted in transit (HTTPS/TLS).

## 12. Changes
We may update this policy. The date above shows the latest version. For significant changes we will let you know in the Game or on the store page.

## 13. Contact
Mekansuz Games — support@adenababy.com

---

## Notlar (Türkçe, yayına girmez)
- **Ayarlar'daki satır adları** dil tablosundan alındı (`Assets/_Oyun/Resources/Dil/Arayuz.csv`): `ayarlar.reklamIzin` = "Reklam izinleri" / "Ad consent", `ayarlar.gizlilik` = "Gizlilik politikası" / "Privacy policy", bildirim satırı "Bildirimler" / "Notifications". Etiket değişirse metin de değişir.
- **AB'de 13–15 yaş — KARAR VERİLDİ, KODDA (2026-12-22):** AEA/BK/İsviçre'de sınır 16 (yayımlanan HTML'deki cümleyle aynı); `Arayuz/YasKapisi.cs` (`Sinir`, `Bolge16`: cihazın bölge ayarı, iOS `Plugins/iOS/Bolge.mm`), 16 altına 13 altı yollarının hepsi; UMP `TagForUnderAgeOfConsent` de bu bölgede 16 altında true. iOS iCloud bulut kaydı da artık sınır altında kapalı (D-2). Eski not: **AB'de 13–15 yaş (KULLANICI KARARI, risk):** GDPR'da dijital rıza yaşı ülkeye göre 13–16 (ör. Almanya, Hollanda, İrlanda 16). Kod sınırı her yerde 13 alıyor (`YasKapisi.cs:25`); yani AB'de 13–15 yaşındaki oyuncu UMP formunda kendi onayını veriyor. Seçenekler: (a) olduğu gibi kalsın (metin zaten "13 altı" diyor, yanlış iddia yok); (b) AEA/BK'da sınır 16 yapılsın (UMP `TagForUnderAgeOfConsent` 16 altında true, kişiselleştirilmiş reklam yok). (b) kod işi; bu belge kapsamında yapılmadı.
- **ABD eyalet "paylaşım" vazgeçme mesajı:** 9. bölümdeki "gösteriliyorsa Reklam izinleri" cümlesi, AdMob konsolunda **ABD eyaletleri mesajı** açılırsa geçerli olur (yayin_uyumluluk.md R14, konsol işi). Açılmazsa o yan cümleyi silmek gerekir.
- **iOS'ta Apple yaş aralığı** (Declared Age Range) henüz kapalı (`YARAMAZ_APPLE_YAS_ARALIGI`); metin bu yüzden yaş sinyalinden yalnız Android için söz ediyor. iOS'ta açılınca 2. bölüme "iOS'ta Apple'ın Declared Age Range özelliği" eklenir.
