# Konsol belgeleri — Google Play Console + App Store Connect

Hazırlanış: 2026-12-22. Cevaplar **bugünkü koda** göre (master `991210f7`; A3a + A3d + A3e yayın uyumluluğu dahil) ve kullanıcı kararlarına göre yazıldı: **karma kitle + tarafsız yaş kapısı, 13 altı ebeveyn kapısı, ATT 1. bölümden sonra ve 13 altına yok, Firebase yaş kapısından sonra, Play yaş sinyali, ön plan hizmeti izni dil paketleri için kalır, derecelendirme "seyrek ve hafif çizgi şiddet".** Her cevabın yanında kod dosyası:satır kanıtı var (yol kısaltması: `Cekirdek/…` = `Assets/_Oyun/Kod/Cekirdek/…`).

Açıklamalar Türkçe; mağazaya/konsola yapıştırılacak metinler istenen dilde (gizlilik politikası tr + en, ön plan hizmeti ve inceleme notları İngilizce).

## Belgeler

| Dosya | İçerik |
|---|---|
| `01_Gizlilik_Politikasi.md` | Gizlilik politikası tr + en (karma kitle, COPPA/GDPR-K dili) + kanıt tablosu |
| `01_Gizlilik_Politikasi_index.html` | Aynı metin, GitHub Pages'e doğrudan konacak sayfa (eski `index.html`'in yerine) |
| `02_Play_Veri_Guvenligi.md` | Play "Veri güvenliği" formu, soru soru |
| `03_AppStore_App_Privacy.md` | App Store "App Privacy" (gizlilik etiketi), tür tür |
| `04_Icerik_Derecelendirme_IARC.md` | Play içerik derecelendirme anketi (IARC) |
| `05_Hedef_Kitle_ve_Yas.md` | Play "Hedef kitle ve içerik" + App Store yaş derecelendirmesi + inceleme notu |
| `06_On_Plan_Hizmeti_Beyani.md` | `FOREGROUND_SERVICE_DATA_SYNC` beyan metni + video çekim adımları (kapalı beta bitince) |
| `07_Reklam_Kimligi_Beyani.md` | Play reklam kimliği beyanı |

## Doldurma sırası

**0. Önce (konsoldan önce)**
1. `support@adenababy.com` kararını ver (aşağıda "Kullanıcı kararları" 1). Bütün belgelerde aynı adres.
2. Gizlilik sayfasını güncelle: `01_Gizlilik_Politikasi_index.html` içindeki yer tutucuları doldur (`support@adenababy.com`, `[YAYIN_TARIHI]`, `2 ay`; e-postayı istersen `<a href="mailto:…">` yap) → `emrecanmuslu/mischief-at-home-gizlilik` deposunda `index.html` olarak değiştir → GitHub Pages yayınlar. Adres aynı kalır: `https://emrecanmuslu.github.io/mischief-at-home-gizlilik/` (oyundaki `Ayarlar.GizlilikAdresi`, `Cekirdek/Ayarlar.cs:14`). **Yayına alma senin onayınla**; ben depoya bir şey göndermedim.
3. Firebase konsolu → Analytics → Data retention: seçtiğin süre politikadaki `2 ay` ile aynı olsun.
4. AdMob konsolu → Gizlilik ve mesajlaşma: Avrupa izin mesajı, iOS IDFA (ATT) açıklama mesajı ve **ABD eyaletleri mesajı** yayında olsun (politika §9 buna dayanıyor; yayin_uyumluluk.md R14).

**A. Google Play Console** (Politika ve programlar → Uygulama içeriği; sıra önemli: derecelendirme → hedef kitle → veri formları)
1. Gizlilik politikası adresi.
2. Uygulama erişimi → "Tüm işlevler özel erişim olmadan kullanılabilir" (not metni `05` B bölümünün üstünde, "Play'de bağlantılı başka ayarlar").
3. Reklamlar → **Evet**.
4. **İçerik derecelendirmesi** → `04`.
5. **Hedef kitle ve içerik** → `05` A.
6. **Veri güvenliği** → `02`.
7. **Reklam kimliği** → `07`.
8. Haber / sağlık / finans / devlet / COVID beyanları → hepsi Hayır.
9. Politika → **Yaş sinyalleri** → özel yaş aralığı sınırı 13.
10. **Ön plan hizmeti izinleri** → `06` (12 günlük kapalı beta bitince, video ile). Üretim sürümü bu olmadan gönderilemez.
11. Mağaza girişi metinleri zaten hazır: `Tasarim/Magaza/Metinler/play_<dil>.md`. İletişim e-postası = `support@adenababy.com`.

**B. App Store Connect**
1. App Information → Privacy Policy URL; kategori Oyunlar → Bulmaca (Kids yok).
2. **Age Ratings** → `05` B (beklenen 9+).
3. **App Privacy** → `03`.
4. Sürüm sayfası → App Review Information → Notes: `05` B sonundaki İngilizce inceleme notu.
5. Mağaza metinleri zaten hazır: `Tasarim/Magaza/Metinler/appstore_<dil>.md`. Support URL = gizlilik sayfasıyla aynı site olabilir (ayrı destek sayfası yoksa).

## Ne zaten vardı, ne yeni

**Zaten vardı (tekrar yazılmadı, yalnız atıf yapıldı):**
- Mağaza ad/kategori/metin/görsel kararları ve 11 dilde mağaza metinleri: `Tasarim/Magaza/README.md`, `Tasarim/Magaza/Metinler/`.
- Derecelendirme kararı ("seyrek ve hafif çizgi şiddet"): `Tasarim/Magaza/README.md:6`, `Metinler/konumlandirma.md:24`.
- Uyumluluk denetimi ve konsol yapılacakları listesi: `scratchpad/yayin_uyumluluk.md` (§2.4 veri/etiket özeti, §2.6 derecelendirme tablosu, §6 konsol listesi) — bunlar özet öneriydi ve bir kısmı A3d'den önceki koda göreydi; bu klasördeki belgeler onların soru soru, güncel hâlidir.
- iOS ATT metni 11 dilde: kodda (`Editor/DerlemeAraci.cs:145-158`).

**Vardı ama güncel değildi → güncel hâli yazıldı:**
- **Gizlilik politikası** (yayında, 2026-12-14): "başka analiz aracı yok", "13 yaş ve üzeri içindir", "ilerleme yalnız cihazda" diyor; Firebase, karma kitle, bulut kaydı, yıldız paketleri, ebeveyn kapısı, bildirim, paylaşım, yaş sinyali eksik. Yerine `01`.
- **Yayin_Listesi'ndeki 2026-12-14 hedef kitle maddesi** ("13 altı seçilmez", "AgeRestrictedTreatment=Unspecified"): karma kitle kararıyla geçersiz; `05` buna göre. (Yayin_Listesi'nde maddenin üstünde "GÜNCEL" notu zaten var; dosyaya dokunmadım.)

**Yeni yazıldı:** 02, 03, 04 (tam anket), 05, 06, 07 ve 01'in güncel metni + HTML sayfası.

## KULLANICI KARARI gereken noktalar

1. **Destek e-postası** (`support@adenababy.com`): yayındaki eski sayfada `support@adenababy.com` var. Aynı mı kalsın, oyuna özel yeni adres mi? Mağazalarda görünecek iletişim adresiyle aynı olmalı.
2. **Analitik saklama süresi** (`2 ay`): Firebase'de 2 ay (varsayılan, öneri) ya da 14 ay.
3. **Play hedef yaş grupları** (`05` A): öneri **9–12, 13–15, 16–17, 18+**. 6–8 eklensin mi? (Derece PEGI 7 çıkarsa 6–8 çelişebilir.)
4. **App Store "kimliğe bağlı mı"** (`03`): öneri Hayır (hesap yok, rastgele kimlikler; `PrivacyInfo.xcprivacy` de böyle — 2026-12-22'de 8 türle beyana eşlendi, Linked=false). Korumacı seçenek Evet. Evet seçilirse `PrivacyInfo.xcprivacy`'de de Linked true yapılmalı.
5. **Play "Kullanıcı kimlikleri" paylaşım** (`02` 3.2) ve **IARC "kullanıcılar etkileşir"** (`04`): öneri ikisi de Hayır (sıralama yalnız Play Oyunlar adı + puanı); korumacı seçenek Evet.
6. **Play "Kişisel bilgiler → Diğer" (yaş bayrağı)** (`02` Adım 2): öneri işaretleme (yalnız "13 altı mı" olay parametresi gidiyor).
7. ~~AB'de 13–15 yaş~~ **KARAR VERİLDİ ve KODDA (2026-12-22):** AEA, Birleşik Krallık ve İsviçre'de sınır 16; bu bölgelerde 16 altı = 13 altı korumaları (`Arayuz/YasKapisi.cs` `Sinir`/`Bolge16`, cihaz bölge ayarı; yayımlanan politika metniyle aynı).
8. **Apple Age Assurance** (`05` B): şimdilik Hayır; iOS'ta Declared Age Range açılınca Evet.

## Kodda/başka yerde açık kalanlar (bu belgelerin işi değil; konsol cevaplarıyla tutarlılık için)
- ~~`PrivacyInfo.xcprivacy` (V4)~~ **yapıldı 2026-12-22:** App Privacy ile birebir (`03` sonu).
- ~~iOS fotoğraf izin açıklamaları (V3)~~ **yapıldı 2026-12-22:** oyuna özgü, çocuk dostu metin, 11 dilde `InfoPlist.strings` (`DerlemeAraci.FotoMetni`).
- **AdMob test birimleri (R12/D-3) yapıldı 2026-12-22:** TestFlight / Play kapalı test derlemeleri (`YARAMAZ_TEST_ARACLARI`) Google'ın resmî test birimlerini kullanır; gerçek birimler yalnız mağaza derlemesinde.
- **Gizlilik metninde küçük uyum (öneri):** iOS iCloud bulut kaydı da artık yaş sınırı altında kapalı (D-2, 2026-12-22); yayımlanan metin 13 altı listesinde yalnız "Android cloud save" diyor — yanlış değil (kod daha korumacı), istenirse "cloud save" yapılabilir.
- **Yeni AAB ile manifest kontrolü:** incelenen son AAB (kod 7, 2026-12-16) bugünkü koddan eski; age-signals/review sonradan eklendi. Veri güvenliği ve ön plan hizmeti cevapları yeni AAB'de bir kez daha doğrulanmalı.
- **Cihazda doğrulanacaklar** (Yayin_Listesi): yaş kapısından önce Firebase olayı yok; 13 altında `ad_storage` reddi ve AAID'siz reklam isteği; ATT metni dili.

## Kaynaklar
- Google: [Data safety rehberi (AdMob)](https://developers.google.com/admob/android/privacy/play-data-disclosure), [Analytics for Firebase veri beyanı](https://support.google.com/analytics/answer/11582702), [Firebase veri beyanı](https://firebase.google.com/docs/android/play-data-disclosure), [Play Games Services veri beyanı](https://developer.android.com/games/pgs/data-collection), [Ön plan hizmeti beyanı](https://support.google.com/googleplay/android-developer/answer/13392821), [Aileler politikası](https://support.google.com/googleplay/android-developer/answer/9893335).
- Apple: [App privacy details](https://developer.apple.com/app-store/app-privacy-details/), [Age ratings values and definitions](https://developer.apple.com/help/app-store-connect/reference/age-ratings-values-and-definitions/), [Set an app age rating](https://developer.apple.com/help/app-store-connect/manage-app-information/set-an-app-age-rating/).
- RevenueCat: [Google Play data safety](https://www.revenuecat.com/docs/platform-resources/google-platform-resources/google-plays-data-safety), [Apple App Privacy](https://www.revenuecat.com/docs/platform-resources/apple-platform-resources/apple-app-privacy).

Bu belgeler hukuki görüş değildir; konsol soru metinleri zamanla değişebilir, ilke her soruda oyunun gerçek davranışını dürüstçe beyan etmektir.
