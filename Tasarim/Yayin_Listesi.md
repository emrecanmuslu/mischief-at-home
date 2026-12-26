# Yayın listesi (mağaza incelemesi 2026-12-13)

## Yapıldı
- Paket kimliği `com.mekansuzgames.mischiefathome` (Android, iOS, PC); şirket **Mekansuz Games**; ad **Mischief at Home**.
- Yalnız dikey ekran; Unity açılış ekranı kapalı, yerine MEKANSUZ GAMES logo videosu.
- iOS build numarası 1; Android Minify (Release) açık; Unity Engine Diagnostics kapalı (veri toplanmıyor).
- Ayarlar, Mola, Emeği Geçenler (CC-BY atıfları oyunda), Gizlilik bağlantısı, ilerlemeyi sıfırlama, Android geri tuşu, arka planda mola.
- Hacim profilleri alt varlık olarak kaydediliyor (derlenmiş oyunda ağır çekim ve kamera efekti görünür).
- Hata düzeltmeleri: saydamlaştırıcı yeniden kurulumda bozulmuyor, temizlikte köpük patlamıyor, yol haritası verisi birikmiyor, çift başlatma yok.
- Yıldız kaydı seviye kimliğine bağlı (seviye sırası değişince kaymaz).

- Uygulama ikonu (2026-12-13, kullanıcının görseli "Yaramaz Minik ve Sihirli Vazo"): keçe çerçeveli oda, çocuk, raftaki vazo ve görünmez el (`Assets/_Oyun/Arayuz/Ikon/`, kaynak `Araclar/Ikon/kaynak_YaramazMinikVazo.png`, köşe temizleme `Araclar/Ikon/ikon_temizle.py`; eski üretici `ikon_yap.py`); Android uyarlanabilir/yuvarlak/eski ve iOS ikonları bağlı.
- Dil: Türkçe + İngilizce tablo (139 metin), cihaz diline göre seçim, Ayarlar'da Dil satırı.

- Oynanış düzeltmeleri: dünya hafızası, erken doğru eşya = şaşkınlık (S4, S6, S7), ipucu adım listesi + kapalı kap parlar (S3, S6, S9, S10), S6'da tabureyi yükseğe kaldırmak çözüm, S9 vana kapalı kalır ve erken hamleler sayılır, dokunma kazaları da bekler. Unity Localization paketi kaldırıldı.

- Performans: renkler paylaşılan malzeme eşleriyle (SRP Batcher uyumlu, MaterialPropertyBlock yok; akan renkler hariç), editör Update'leri oyunda yok, eşyalar dururken ucuz çarpışma kipi (tutulurken/fırlarken sürekli), mobil URP: gölge mesafesi 12 m, HDR kapalı.

- Reklam ve satın alma: AdMob (ödüllü ipucu + seyrek geçiş, Avrupa izin formu), RevenueCat "Reklamları kaldır" + geri yükle (Ayarlar). Gerçek AdMob kimlikleri yalnız sürüm (debug olmayan) derlemede; RevenueCat iki mağazaya bağlı (App Store yeşil), ürün `com.mekansuzgames.mischiefathome.reklamsiz` (2,99 $, tüketilmeyen), yetki `reklamsiz`.

## Kullanıcıda bekleyen
- **Android:** AAB derlemesi (Unity içinde takıldı, yeniden denenecek: `Yaramaz/Derle/Android AAB (imzalı, test derlemesi)`; mağaza: `Yaramaz/Derle/Mağaza (yayın)/Android AAB (imzalı)`), Play iç test yüklemesi, Play'de ürün açma; Play servis hesabı JSON'unu RevenueCat'e kullanıcı yükler. Play veri güvenliği formunda reklam kimliği beyan edilir.
- **Gizlilik sayfası:** GitHub Pages; metin hazırlanacak, yayına alma onayı kullanıcıda. Oyundaki adres: `Ayarlar.GizlilikAdresi`.
- **Android imza anahtarı (keystore):** kullanıcı oluşturur, parolası depoya girmez; Play App Signing.
- **Play hesabı:** kişisel yeni hesapsa üretimden önce 12 test kullanıcısıyla 14 gün kapalı test.
- **iOS (Mac'siz):** `Yaramaz/Derle/iOS Xcode projesi (test derlemesi)` (mağaza sürümü: `Yaramaz/Derle/Mağaza (yayın)/iOS Xcode projesi`) Windows'ta Xcode projesini üretir (Info.plist'e `ITSAppUsesNonExemptEncryption=false` eklenir) → zip, GitHub Release (`ios-xcode-N`) → `emrecanmuslu/mischief-at-home` deposunda **iOS TestFlight** iş akışı (macOS, bulutta imza, ASC API anahtarı gizli ayarlarda) TestFlight'a yükler. Satın alma ürünü ilk uygulama sürümüyle birlikte incelemeye gönderilmeli; inceleme ekran görüntüsü şimdilik ana ekran (satın alma ekranıyla değiştirilecek).
- **GÜNCEL hedef kitle kararı (kullanıcı, 2026-12-22; aşağıdaki 2026-12-14 maddesinin yerini alır):** **KARMA KİTLE + tarafsız yaş ekranı** (genel Bulmaca kategorisi; App Store'da Kids değil). Play Console hedef kitlesine 13 altı dilim de girer → Aileler kuralları geçerli. Derecelendirme cevabı: çizgi şiddet **seyrek ve hafif** (yapay 13+ yok). ABD ilk sürümde **açık** (eyalet yaş sinyali API'leri ilk sürüm öncesi). iOS ATT penceresi var (1. seviyeden sonra, 13 altına yok). Kod tarafı A3a + A3d'de yapıldı (aşağıda "Yayın uyumluluğu kodu").
- **Yaş/hedef kitle (2026-12-14 araştırma + kullanıcı kararı "önerilerle ilerle, reklam geliri düşmesin"; 2026-12-22'de karma kitleye geçildi):** iki ayrı ayar var.
  - **İçerik derecesi:** anket dürüstçe doldurulur (muhtemelen App Store 4+/9+, Google Play IARC "Everyone"). Yapay 13+ yapılmaz: kitleyi daraltır, geliri korumaz.
  - **Hedef kitle (gelir bunu belirler):** Google Play Console "Target audience" = **13–15, 16–17, 18+** (13 altı seçilmez); App Store'da **Kids kategorisi seçilmez**. Böylece kişiselleştirilmiş reklam ve tüm teklifçiler açık kalır.
  - **Oyunda:** AdMob `AgeRestrictedTreatment=Unspecified` (çocuk/genç işareti yok), `MaxAdContentRating=T` (yalnız yetişkin reklamlar kapalı; `Reklam.cs`).
  - **Mağaza sayfası:** mizah ebeveynlere/yetişkinlere seslenir ("ev kaosu", "ebeveyn hayatı"); "çocuklar için" gibi sözler ve oyuncak görünümlü ikon yok (Apple 5.1.4 / 2.3.8, Google Families kuralları).
  - **Google itiraz ederse (çocuklara hitap ediyor derse):** "karma kitle" + tarafsız yaş ekranı (doğum yılı); 13 altına kişiselleştirilmemiş reklam (sertifikalı SDK), öbürlerine tam reklam. Gelir büyük ölçüde korunur.
  - **Gizlilik politikası:** COPPA/GDPR ve "çocuklara yönelik değildir" cümlesi açıkça yazılır.

## Yayın uyumluluğu kodu (A3a + A3d, 2026-12-22; rapor scratchpad yayin_uyumluluk.md)
- **Yapıldı (A3a):** iki adımlı tarafsız yaş kapısı (ön seçim yok, yıl farkı 13 de çocuk), UMP/ATT 1. seviye sonunda ve 13 altına yok, sessiz Play Games girişi izinden sonra ve 13 altında yok, puan öncesi "sevdin mi" sorusu kalktı, bildirim izni 5. seviyede (13 altına yok).
- **Yapıldı (A3d):** Firebase (Analytics + Crashlytics) yaş kapısından SONRA başlar, derleme varsayılanları kapalı (Android launcher manifesti + iOS Info.plist, `DerlemeAraci`); izin kipi (`VeriIzni`): 13 altında reklam depolama/verisi/kişiselleştirme hep kapalı → Firebase Android reklam kimliği toplamaz; Avrupa'da TCF'ye göre. RevenueCat de yaş kapısından sonra. AdMob 13 altı: çocuk işareti + G + yayıncı kişiselleştirmesi kapalı. 13 altı: satın alma ebeveyn kapılı (`EbeveynKapisi`), paylaşım, sıralama/oyun servisi, 72 saatlik başlangıç fırsatı, kendiliğinden reklam teklifleri kapalı. Test düğmeleri ve FPS göstergesi yalnız test derlemesinde (A3e: `YARAMAZ_TEST_ARACLARI`, DerlemeAraci varsayılan menüleri = TestFlight/Play kapalı test; mağaza sürümü "Yaramaz/Derle/Mağaza (yayın)" menüsünden sembolsüz alınır). iOS izleme açıklaması 11 dil (`InfoPlist.strings`, `CFBundleLocalizations`). Mağaza yaş sinyali katmanı (`YasSinyali`) + çağrı noktası + yaş kapısıyla birleşim (küçük yaş kazanır).
- **Yaş sinyali:** Android `com.google.android.play:age-signals:0.0.6` (beta) **eklendi** (A3e, kullanıcı onayı 2026-12-22): EDM4U `PlayYasSinyaliDependencies.xml` → mainTemplate.gradle, `YARAMAZ_PLAY_YAS_SINYALI` Android'de açık; Java API (AgeSignalsManagerFactory.create / checkAgeSignals / ageLower-ageUpper) 0.0.6 AAR'ından doğrulandı. **Konsol işi:** Play Console → Policy → Age signals → özel yaş aralığı sınırı 13. **Bekleyen (kullanıcı/konsol):** iOS Declared Age Range sistem çatısıdır (paket değil), sembol `YARAMAZ_APPLE_YAS_ARALIGI` + Apple Developer'da App ID'ye "Declared Age Range" yeteneği + iOS 26 SDK (CI Xcode 26 ✓).
- **Cihazda doğrulanacak:** ilk açılışta kapıdan önce Firebase DebugView'da olay olmaması; 13 altı profilde `ad_storage` reddi ve AAID'siz istek; ebeveyn kapısı (her ürün, Reklamsız); TestFlight'ta ATT metninin Türkçe/İngilizce görünmesi.
- **Bağımsız inceleme düzeltmeleri (2026-12-22):** Y-1 iOS InfoPlist.strings ana hedefe ait ayrı varyant grubunda (Tests grubu kullanılmaz; tek "en"); O1 rıza formu/ATT zaman aşımından sonra oyun ortasında açılmaz (`Reklam.FormBekliyor`, sonraki Devam/Ev/Tekrar ya da menü dönüşü), sessiz giriş izin bitince; O2 oturum içi yaş sinyali değişiminde reklam yapılandırması, Firebase/UMP izinleri ve bulut kaydı hemen yenilenir; O3 bulut paketi satın alınmış yıldız/ipucuyu silmez (cihaz defteri `bulutdisi.*`); D-1 izin adımı Tekrar'da ve menü/harita dönüşünde de; D-2 iOS iCloud yaş kapısından sonra ve sınır altında kapalı; D-3 test derlemeleri Google test reklam birimlerinde (R12 kapandı); D-4 Evim köprüsü geri tuşuyla kaybolmaz; **AEA/BK/İsviçre'de yaş sınırı 16** (cihaz bölge ayarı); V3 fotoğraf izin metinleri 11 dil; V4 PrivacyInfo App Privacy ile birebir.
- ~~**Hâlâ açık (rapordan, bu işin dışında):** P4 iOS paylaşım bağlantısı, R9 geçiş reklamı dokunuş kilidi, S4 Reklamsız hata mesajı, T2 ön plan hizmeti beyanı, T5 sürüm 1.0.0, gizlilik metni ve destek adresi.~~
- **Yayın hazırlığı (2026-12-26):** P4 iOS paylaşım bağlantısı `apps.apple.com/app/id6846827587` (`PaylasimKarti.MagazaBaglantisi`); R9 geçiş reklamı açılırken ve kapandıktan 0,35 sn sonrasına dek `Dokunma.Kilitli` (`Reklam.GecisDene`); S4 Reklamsız alımı olmazsa `magaza.alimOlmadi` (vazgeçmede yazı yok); T5 sürüm 1.0.0 (Android versionCode 8); destek adresi `support@adenababy.com` kaldı, Ayarlar'da **Bize yaz** (mailto, konu: sürüm + cihaz + OS; 13 altı ebeveyn kapılı); Emeği geçenler: bütün CC-BY atıfları + Lisanslar (MIT, Apache 2.0); Android yerel semboller SymbolTable (AAB içinde); `google-services-desktop.json` mobil derlemeden çıkarılır. **iOS Declared Age Range AÇIK:** `YARAMAZ_APPLE_YAS_ARALIGI` iOS'ta; köprü iOS 26.2+ (`isEligibleForAgeFeatures` 26.2'de geldi); App Store Connect API'nin `CapabilityType` listesinde bu yetenek yok (OpenAPI 4.6.1) → yetenek Xcode otomatik imzalamasıyla (`-allowProvisioningUpdates`) ya da portaldan eklenir. Kalan: T2 ön plan hizmeti beyanı (Play Console), gizlilik sayfası metninin güncellenmesi.

## Mağazaya çıkınca (prod)
- Mağazaya (prod) çıkınca: GitHub deposu emrecanmuslu/mischief-at-home gizli yapılacak; eski ios-xcode-* sürümleri silinecek (kullanıcı kararı 2026-12-14).

## Sırada (Claude)
- Hedef API (Android 35/36) kurulu SDK'ya göre sabitlenmeli.
- Mağaza materyali: ekran görüntüleri, öne çıkan görsel, kısa/uzun açıklama (TR+EN).
- Dünya 1'in 40 seviyesi (`Tasarim/Dunya1_Plani.md`).
