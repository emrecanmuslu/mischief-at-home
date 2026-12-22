# 06 — Ön plan hizmeti beyanı (FOREGROUND_SERVICE_DATA_SYNC) + video çekim adımları

**Ne zaman:** Kullanıcı kararı (2026-12-22): **12 günlük kapalı beta bitince**, Play kapalı test sürümüyle, Android telefonda. Beyan yapılmadan üretim sürümü gönderilemez (yayin_uyumluluk.md **T2**: "Yayın engeli").
**Yer:** Play Console → **Politika ve programlar → Uygulama içeriği** → **Ön plan hizmeti izinleri** (*Foreground service permissions*).
**Durum:** Daha önce beyan metni yoktu (A3_is.md: "Beyan metnini o zaman ben hazırlarım"). Bu belge onu karşılar.
**Kaynak:** [Google — Understanding foreground service requirements](https://support.google.com/googleplay/android-developer/answer/13392821).

## Neden bu izin var (kanıt)
- Dört dil paketi (Japonca, Korece, Rusça, Basitleştirilmiş Çince yazı tipleri, toplam ≈35 MB) oyunun içinde değil, **Play Asset Delivery isteğe bağlı (on-demand) paketlerinde**: `Assets/_Oyun/Kod/Cekirdek/DilFontu.cs:9-14`; Addressables grupları `Dil_ja/ko/ru/zh-Hans`, `m_AssetPackDeliveryType: 3` (isteğe bağlı) — `Assets/AddressableAssetsData/AssetGroups/Schemas/Dil_ja_PlayAssetDeliverySchema.asset:17`.
- Google'ın paket indirme kitaplığı indirmeyi/çıkarmayı bir ön plan hizmetiyle yapar: AAB 7 manifestinde `com.google.android.play.core.assetpacks.ExtractionForegroundService`, `foregroundServiceType="dataSync"`, izinler `FOREGROUND_SERVICE` + `FOREGROUND_SERVICE_DATA_SYNC` (`..\MischiefAtHome_Derleme\MischiefAtHome_7.aab` → `base/manifest/AndroidManifest.xml`). Bu izni biz eklemedik; kitaplık ekliyor.
- İndirme ne zaman başlar: dil bu dört dilden birine ayarlanınca (`DilFontu.Uygula` → `Yukle`, `Cekirdek/Dil.cs:79`). İki yol: (1) oyuncu **Ayarlar → dil satırına** dokunarak dili değiştirir (her dokunuş sıradaki dile geçer: Türkçe → English → Deutsch → Français → Español → Português → Bahasa Indonesia → **Русский** → **日本語** → **한국어** → **简体中文**; `Akis/OyunAkisi.Panolar.cs:35`, `Cekirdek/Dil.cs:17-19`), (2) cihaz dili bu dillerden biriyse ilk açılışta.
- Paket inene kadar yazılar ana yazı tipiyle çizilir; inince bütün yazılar yeniden çizilir (`DilFontu.cs:13`). İndirme başarısız olursa bir sonraki dil uygulamasında yeniden denenir (`DilFontu.cs` `yukleniyor = null`).

---

## Konsolda doldurulacaklar (kopyala-yapıştır, İngilizce)

**1. İzin:** `android.permission.FOREGROUND_SERVICE_DATA_SYNC` (*Data sync*)

**2. Kullanım durumu (Use case / task type):** **Network transfer: Upload or download** (*Ağ aktarımı: Yükleme veya indirme*)

**3. Functionality description (işlev açıklaması):**
```
Mischief at Home ships optional language packs (fonts for Japanese, Korean, Russian and Simplified Chinese, about 35 MB in total) as on-demand asset packs delivered by Google Play Asset Delivery, so players who do not need these languages do not download them. When the user selects one of these languages in Settings (or the device language is one of them), the game requests the matching asset pack from Google Play. Google's Play Asset Delivery library downloads and extracts the pack using its own foreground service (com.google.android.play.core.assetpacks.ExtractionForegroundService, type dataSync) and shows a system notification while the transfer runs, so the download can finish even if the user briefly leaves the app. The foreground service is used only for downloading these language packs; the game does not use it for anything else.
```

**4. User impact if the task is deferred or interrupted (ertelenirse/kesilirse kullanıcıya etkisi):**
```
If the system defers or interrupts the download, the selected language cannot be displayed correctly: Japanese, Korean, Russian or Chinese text appears with the default Latin font and characters may be missing until the pack is available. The game stays playable, but the user cannot read menus, level goals and hints in their chosen language. The download is retried the next time the language is applied (for example on the next app launch).
```

**5. Video link:** (aşağıdaki adımlarla çekilen videonun bağlantısı)

> Türkçe özet (yalnız senin için): Ön plan hizmeti yalnız dil paketi indirmesi için; Google'ın kitaplığı açıyor. Ertelenirse seçilen dildeki yazılar okunamaz, oyun oynanır ama dil kullanılamaz.

---

## Video çekim adımları (kapalı beta bitince)

**Gerekenler**
- Android telefon (Android 14 ya da üstü tercih; beyan Android 14+ hedefleyen uygulamalar için).
- Oyunun **Play'den yüklenmiş** kapalı test sürümü. Önemli: Play Asset Delivery yalnız Play'den (test kanalı ya da Dahili uygulama paylaşımı) kurulan sürümde çalışır; APK/AAB elle yüklenirse paket inmez.
- Telefonun dili **Türkçe ya da İngilizce** (cihaz dili Japonca vb. olursa paket ilk açılışta kendiliğinden iner, kullanıcının başlattığı an videoda görünmez).
- Paketin daha önce inmemiş olması: oyunu kaldırıp Play'den yeniden kur (ya da Ayarlar → Uygulamalar → Mischief at Home → Depolama → **Verileri temizle**).
- Ekran kaydı: Android'in yerleşik ekran kaydedicisi (Hızlı Ayarlar → Ekran kaydı). Mümkünse "dokunuşları göster" açık (Geliştirici seçenekleri → Dokunmaları göster) — Google videonun kullanıcı eylemini açıkça göstermesini istiyor.
- İndirme hızlı biterse bildirim görünmeyebilir. Bildirimi yakalamak için **mobil veri ya da yavaş bir Wi-Fi** kullan (≈35 MB'ın tamamı değil, tek dil ≈2–17 MB; en büyüğü Çince ≈17 MB — Çince ile çekmek en iyisi).

**Çekim sırası (30–60 sn yeter)**
1. Ekran kaydını başlat.
2. Oyunu aç (logo → oyun). Yaş ekranı çıkarsa bir yıl seç (ör. 1990'lar), TAMAM.
3. Ana menüye geç (ilk açılışta oyun doğrudan Seviye 1'e girer: 1. seviyeyi bitirip Ev/menüye dön, ya da önceden bir kez açılmış bir kurulum kullan).
4. **Ayarlar**'ı aç; dil satırını göster ("English" / "Türkçe" yazıyor).
5. Dil satırına art arda dokun: **简体中文** (ya da 日本語) görünene kadar. Son dokunuşu açıkça göster — bu, "kullanıcının başlattığı indirme" anıdır.
6. Hemen bildirim panelini aşağı çek: Google Play'in indirme/çıkarma bildirimi görünür. 2–3 sn tut.
7. Oyuna dön: yazıların yeni yazı tipiyle (Çince/Japonca karakterler düzgün) yeniden çizildiğini göster. Bir pano ya da Ayarlar başlığı okunaklı olsun.
8. Kaydı durdur.

**Yükleme**
- Videoyu YouTube'a **Liste dışı** (*Unlisted*) olarak yükle (ya da Google Drive'da "bağlantıya sahip herkes görüntüleyebilir"). Bağlantıyı konsolda **Video link** alanına yapıştır.
- Video başlığı önerisi: `Mischief at Home – language pack download (Play Asset Delivery, dataSync)`
- Video açıklaması (isteğe bağlı): `User selects Simplified Chinese in Settings → the Chinese font pack is downloaded via Play Asset Delivery (foreground service with notification) → the UI is redrawn in Chinese.`

**Sık ret sebepleri (önlem)**
- Videoda kullanıcı eylemi görünmüyor → 5. adımı yavaş ve net çek.
- Seçilen kullanım durumu videoyla uyuşmuyor → "Local processing: Other" seçme; doğru olan **Network transfer: Upload or download**.
- Bildirim hiç görünmüyor → yavaş ağda yeniden çek; olmuyorsa açıklamada "the notification may disappear quickly on fast networks" diye belirtilebilir, ama bildirimli video daha güvenli.

## Alternatif (beyandan kaçınmak, KULLANICI KARARI — 2026-12-22'de "izin kalır" seçildi)
Dört dil paketi kurulumla verilip izin manifestten çıkarılırsa (`tools:node="remove"`) beyan ve video gerekmez; indirme boyutu ≈35 MB büyür. Kullanıcı kararı izni tutmak yönünde; bilgi için yazıldı.

## Kontrol
- Kapalı betadaki yeni AAB'nin manifestinde `FOREGROUND_SERVICE_DATA_SYNC` hâlâ var mı, başka ön plan hizmeti türü (`mediaPlayback`, `location` vb.) eklenmiş mi bak. AAB 7 manifestinde `foregroundServiceType` yalnız bir kez geçiyor ve değeri `dataSync` (öbür türlerin hiçbiri yok). WorkManager'ın `SystemForegroundService`'i de manifestte, ama tür bildirmiyor.
