# 03 — App Store Connect: "App Privacy" (gizlilik besin etiketi)

**Yer:** App Store Connect → Uygulamalar → Mischief at Home → **App Privacy** (sol menü, "Trust & Safety" altında) → **Get Started**. Ayrıca aynı sayfada **Privacy Policy URL**.
**Durum:** Daha önce yalnız tek satırlık öneri vardı (`scratchpad/yayin_uyumluluk.md` §2.4). Bu belge soru soru cevaptır.
**Kural:** Apple, Apple'ın kendi topladığı veriyi (Game Center, iCloud, StoreKit) beyan etmenizi istemez ("You are not responsible for disclosing data collected by Apple", [App privacy details](https://developer.apple.com/app-store/app-privacy-details/)). Üçüncü taraf SDK'ların (AdMob, Firebase, RevenueCat) topladığı veriler beyan edilir.

---

## Adım 0 — Gizlilik politikası adresi
- **Privacy Policy URL:** `https://emrecanmuslu.github.io/mischief-at-home-gizlilik/` (güncel metin 01 belgesinden yayına alındıktan sonra).
- **User Privacy Choices URL (isteğe bağlı):** boş bırak (oyunun kendi web tabanlı seçim sayfası yok; seçimler oyun içinde Ayarlar → Reklam izinleri).

## Adım 1 — Veri toplama
| Soru | Cevap | Gerekçe |
|---|---|---|
| Do you or your third-party partners collect data from this app? (Siz ya da üçüncü taraf ortaklarınız bu uygulamadan veri topluyor musunuz?) | **Yes, we collect data from this app** | AdMob, Firebase Analytics + Crashlytics, RevenueCat |

## Adım 2 — Veri türleri (işaretlenecekler)
- **Location → Coarse Location**
- **Identifiers → Device ID**
- **Purchases → Purchase History**
- **Usage Data → Product Interaction**, **Advertising Data**
- **Diagnostics → Crash Data**, **Performance Data**, **Other Diagnostic Data**

**İşaretlenmeyecekler:**
- Contact Info, Health & Fitness, Financial Info (kart yok), Sensitive Info, Contacts, Browsing/Search History, Precise Location: yok.
- **User Content → Photos or Videos:** yok (albüm cihazda; paylaşım kullanıcının seçtiği uygulamaya gider, bize gelmez — `Arayuz/PaylasimKarti.cs:57-65`).
- **User Content → Gameplay Content:** yok. Bulut kaydı iCloud anahtar-değer deposunda (Apple'ın hizmeti; `Plugins/iOS/BulutKayit.mm`, `Editor/DerlemeAraci.cs:190`), sıralama Game Center'da (`Plugins/iOS/Siralama.mm`). İkisi de Apple'ın topladığı veri; bizim erişimimiz yok.
- **Identifiers → User ID:** yok. RevenueCat anonim kimlikle çalışıyor (`Cekirdek/Magaza.cs:93`, `logIn`/özel kimlik yok); RevenueCat belgesi anonim kimlikte User ID gerekmediğini söylüyor ([RevenueCat Apple App Privacy](https://www.revenuecat.com/docs/platform-resources/apple-platform-resources/apple-app-privacy)). Game Center oyuncu kimliği Apple'ın.
- **Other Data → yaş/doğum yılı:** yıl cihazdan çıkmaz (`Arayuz/YasKapisi.cs:17, 174`); yalnız "13 altı mı" bayrağı analitik olayının parametresi (`Cekirdek/Analiz.cs:141-147`) — Product Interaction kapsamında.

## Adım 3 — Her tür için üç soru
Her tür için Apple sırayla sorar: **amaçlar** (Third-Party Advertising, Developer's Advertising or Marketing, Analytics, Product Personalization, App Functionality, Other Purposes), **kimliğe bağlı mı** (*Is linked to the user's identity?*), **izleme için kullanılıyor mu** (*Used for tracking purposes?*).

| Veri türü | Amaçlar | Kimliğe bağlı mı | İzleme için mi | Kaynak (SDK) / kanıt |
|---|---|---|---|---|
| **Coarse Location** | Third-Party Advertising, Analytics | Hayır (*) | **Evet** | AdMob (IP'den), Firebase (maskeli IP), RevenueCat (ülke). Kodda konum API'si yok |
| **Device ID** | Third-Party Advertising, Analytics, App Functionality | Hayır (*) | **Evet** | AdMob IDFA (yalnız ATT izni varsa) ve uygulama kimlikleri; Firebase uygulama örneği kimliği, IDFA (13+ ve izinle; `FirebaseAnalytics` Swift paketi, `Packages/com.google.firebase.analytics/Firebase/Editor/AnalyticsDependencies.xml`); Crashlytics kurulum kimliği; RevenueCat anonim kimlik |
| **Purchase History** | App Functionality, Analytics | **Hayır** | Hayır | RevenueCat (anonim kimlik → "No", RevenueCat belgesi); Firebase satın alma olayları; `Cekirdek/Analiz.cs:157-161` |
| **Product Interaction** | Analytics, Third-Party Advertising | Hayır (*) | **Evet** | Firebase oyun olayları (`Cekirdek/Analiz.cs:83-165`); AdMob etkileşimleri |
| **Advertising Data** | Third-Party Advertising, Analytics | Hayır (*) | **Evet** | AdMob (görülen reklamlar); ödüllü/geçiş olaylarımız (`Analiz.cs:153-155`) |
| **Crash Data** | App Functionality, Analytics | Hayır | Hayır | Crashlytics (`Analiz.cs:40-41`); AdMob çökme günlükleri |
| **Performance Data** | App Functionality, Analytics, Third-Party Advertising | Hayır | Hayır | AdMob (açılış süresi, takılma, enerji — Google'a göre reklam amaçlı da); Firebase Sessions |
| **Other Diagnostic Data** | App Functionality, Analytics | Hayır | Hayır | Crashlytics oyun durumu izi (`Analiz.cs:168-173`), cihaz meta verisi |

**(*) KULLANICI KARARI — "kimliğe bağlı mı":** Apple'ın tanımı "hesap, **cihaz** ya da başka ayrıntı yoluyla kimliğe bağlanan" veriyi bağlı sayıyor. Oyunda hesap, ad, e-posta yok; kimlikler rastgele ve sıfırlanabilir. Öneri: **Hayır** (projedeki `Assets/Plugins/iOS/PrivacyInfo.xcprivacy` da `Linked=false` diyor; ikisinin aynı olması gerekir). Korumacı seçenek: Device ID, Product Interaction, Advertising Data, Coarse Location için **Evet** — mağaza sayfasında "Size bağlı veriler" başlığı çıkar ama yanlış beyan riski sıfırlanır. Hangisi seçilirse `PrivacyInfo.xcprivacy` aynı yapılmalı (kod işi).

**İzleme (tracking):** AdMob + ATT olduğu için **Evet** (iOS ATT penceresi 1. seviye sonunda, 13 altına yok: `Cekirdek/Reklam.cs:66-96`, `Akis/OyunAkisi.IlkOturum.cs:39-53`). Apple'ın tanımına göre izleme, verinin başka şirketlerin verisiyle reklam için birleştirilmesi; kişiselleştirilmiş AdMob reklamı bunu yapar. "İzleme: Evet" verilen her tür mağazada "Sizi izlemek için kullanılabilecek veriler" başlığında görünür.

## Adım 4 — Önizleme (beklenen mağaza görünümü)
- **Data Used to Track You:** Location, Identifiers, Usage Data
- **Data Not Linked to You:** Location, Identifiers, Purchases, Usage Data, Diagnostics
(korumacı seçenekte "Data Linked to You" altında Location, Identifiers, Usage Data görünür)

**Publish** düğmesiyle yayınlanır; uygulama incelemesinden bağımsızdır ama ilk gönderimden önce dolu olmalı.

---

## Uyum için kodda yapılması gerekenler — **YAPILDI (2026-12-22)**
`Assets/Plugins/iOS/PrivacyInfo.xcprivacy` artık yukarıdaki tabloyla birebir: 8 tür (CoarseLocation, DeviceID, PurchaseHistory, ProductInteraction, AdvertisingData, CrashData, PerformanceData, OtherDiagnosticData), amaçlar tablodaki gibi (Analytics eklendi), izleme (Tracking) Coarse Location / Device ID / Product Interaction / Advertising Data'da **true**, öbürlerinde false; **Linked hepsinde false** (öneri "Hayır" uygulandı — kullanıcı "Evet" seçerse dosyada da `NSPrivacyCollectedDataTypeLinked` true yapılmalı). `NSPrivacyTracking` true; `NSPrivacyTrackingDomains` boş (oyunun kendi kodu izleme alanına bağlanmaz; Google SDK'ları kendi bildirimlerinde taşır). Gerekçeli API'ler Unity motorunun kendi bildirimiyle aynı: UserDefaults CA92.1, FileTimestamp C617.1, SystemBootTime 35F9.1, DiskSpace E174.1. Unity 6 dosyayı UnityFramework bildirimiyle de birleştirir (`UnityFramework/ApplePrivacyManifestsMerge.txt`); `DerlemeAraci.IosGizlilikBildirimi` ana uygulama hedefine de koyar. Fotoğraf izin açıklamaları (V3) oyuna özgü metinle 11 dilde (`DerlemeAraci.FotoMetni`). Doğrulama: Xcode → Product → Archive → Generate Privacy Report.

Eski not (tarihçe): `Assets/Plugins/iOS/PrivacyInfo.xcprivacy` o gün yalnız 5 tür içeriyordu (DeviceID, AdvertisingData, ProductInteraction, CoarseLocation: amaç yalnız ThirdPartyAdvertising; PurchaseHistory: AppFunctionality) — yayin_uyumluluk.md **V4 hâlâ açık**. App Privacy ile aynı olması için:
1. Amaçlara **Analytics** (`NSPrivacyCollectedDataTypePurposeAnalytics`) eklenmeli (DeviceID, ProductInteraction, AdvertisingData, CoarseLocation, PurchaseHistory).
2. Yeni türler: **CrashData**, **PerformanceData**, **OtherDiagnosticData** (amaç AppFunctionality + Analytics, tracking false, linked false).
3. "Linked" kararı (yukarıdaki *) buraya da yansıtılmalı.
4. `NSPrivacyTrackingDomains` boş; Apple, izleme yapan alan adlarının listelenmesini istiyor. AdMob/Google kendi SDK manifestlerinde alan adlarını taşıyor; uygulama manifestinde boş kalması genelde sorun çıkarmıyor ama Xcode "Privacy Report" ile kontrol edilmesi önerilir.
5. Ayrıca açık: **V3** — `NSPhotoLibraryUsageDescription` / `NSPhotoLibraryAddUsageDescription` paylaşım eklentisinin genel İngilizce metni ("The app requires access to Photos to save media to it."); oyun fotoğraf kütüphanesini okumuyor. İnceleme riski; kod işi.
