# Mağaza ekran görüntüsü planı — Mischief at Home

Dikey (portre) oyun, 8 ekran görüntüsü. İlk 3 görüntü en önemlisi: mağazada çoğu kişi yalnız bunları görür, bu yüzden oyunun özü (yaramazlığı engelle + komik ağır çekim kaza) ilk üçte anlatılır.

## Ölçüler

**Cihaz desteği:** `ProjectSettings/ProjectSettings.asset` → `targetDevice: 2` = **iPhone + iPad**. Bu yüzden App Store'da iPad ekran görüntüleri de **zorunlu**.

| Mağaza | Ekran | Ölçü (dikey) | Not |
|---|---|---|---|
| App Store | iPhone 6.9" | **1320 × 2868** (ya da 1290 × 2796) | zorunlu; küçük iPhone'lar buradan ölçeklenir |
| App Store | iPad 13" | **2064 × 2752** (ya da 2048 × 2732) | zorunlu (iPad destekli). Oyun dikey; iPad'de de dikey çekilir, odanın daha geniş göründüğü kare seçilir |
| Google Play | Telefon | **1080 × 1920** (9:16); daha yüksek 1440 × 2560 önerilir | en az 2, en çok 8; kenar 320–3840 px, uzun kenar kısa kenarın en çok 2 katı |
| Google Play | 7" ve 10" tablet | 1200 × 1920 / 1600 × 2560 | zorunlu değil ama tablette "tablet için tasarlandı" görünürlüğü için önerilir; iPad görüntülerinden kırpılabilir |
| Google Play | Öne çıkan görsel | **1024 × 500**, JPG ya da 24 bit PNG (saydamlık yok) | zorunlu |

Biçim: PNG ya da JPG, saydamlık yok. Bir dil için çekilen görüntü öbür dillerde kullanılabilir; yalnız üstteki başlık yazısı dile göre değişir.

## Görüntü sırası

Her görüntü: üstte keçe şerit üzerinde kısa başlık (oyunun Baloo fontu, krem zemin, kahve yazı), altında oyun ekranı. Başlıklar 30 karakteri geçmez.

| # | Ekran / an | Ne görünür | Başlık EN | Başlık TR |
|---|---|---|---|---|
| 1 | Seviye 1 "Vazo", ağır çekim anı | Çocuk vazoya uzanıyor (balonda vazo + "!"), kenarlar kararmış; vazo parmakla rafa taşınıyor, altında gölgesi | Stop the mischief! | Yaramazlığı durdur! |
| 2 | Seviye 11 "Un Fırtınası", kaza anı | Un bulutu patlamış, keçe parçaları havada, çocuğun masum yüzü, üstte "Eyvah!" kartı | Wrong move? Slow-mo chaos! | Yanlış hamle? Ağır çekim kaos! |
| 3 | Seviye 3 "Kedinin Kuyruğu" | Yumak kedi kulesinin tepesinde, kedi sıçrarken; çocuk aşağıda el sallıyor | Outwit the kid, save the cat | Kediyi kurtar, çocuğu atlat |
| 4 | Seviye 8 "İki Priz" | Kanepe yastığı kalkmış, anahtar kilide giderken; çatallı çocuk prize yürüyor | Find keys, unlock secrets | Anahtarı bul, sırrı çöz |
| 5 | Seviye 16 "Kurabiye Operasyonu" | Kavanoz kalkmış, çocuk tabureye yöneliyor; balonda yeni plan, üstte plan kartı | Every fix sparks a new plan | Her çözüm yeni plan doğurur |
| 6 | Seviye 9 "Tıraş Köpüğü" | Baloncuk şişesi çocuğa veriliyor, "Ver!" rozeti; banyoda baloncuklar | Swap danger for fun | Tehlikeyi oyuncakla değiştir |
| 7 | Dünya haritası | Yamalı kumaş zemin, zikzak yol, yıldızlı seviye düğmeleri, bölüm madalyonları | 40 levels, hidden stars | 40 seviye, gizli yıldızlar |
| 8 | Günlük hediye takvimi + haftalık sıralama | Solda takvim (bugünün kutusu parlıyor), sağda "SIRAN 12" panosu (iki ekran yan yana, eğik) | Daily gifts, weekly rankings | Günlük hediye, haftalık sıra |

Başlıkların öbür 9 dile çevirisi görüntüler hazırlanırken yapılır (aynı 30 karakter sınırı).

## Çekim notları

- Unity Game görünümünde hedef çözünürlük (1320 × 2868) seçilip çekilir; arayüz ölçeği telefondakiyle aynı kalır.
- İpucu sayacı, yıldızlar ve "Teklif!" rozeti gibi para/fiyat izlenimi veren öğeler ilk görüntülerde görünmez. Fiyat hiçbir görüntüde yazmaz.
- Reklam görüntüsü, gerçek dışı sahne ya da oyunda olmayan efekt eklenmez (mağaza kuralı: görüntüler gerçek oynanışı göstermeli).
- 1. görüntü kısa bir uygulama önizleme videosuna (15–30 sn, App Store "App Preview" / Play YouTube videosu) da dönüştürülebilir: vazo → yanlış hamle → ağır çekim kaza → tekrar dene → doğru çözüm → yıldızlar.

## Öne çıkan görsel (Google Play, 1024 × 500) — konsept

- **Sahne:** salonun izometrik görünümü, sağ yarıda çocuk sinsi bakışla sehpadaki vazoya uzanmış (ağır çekim, kenarlar hafif kararmış); vazonun üstünde parlayan görünmez el izi (yumuşak ışık halkası) onu rafa kaldırıyor. Arkada kedi tüyleri kabarmış, havada birkaç keçe parçası ve un tozu.
- **Sol yarı:** keçe logo panosu "Mischief at Home" (ana menüdeki logo), altında hiçbir yazı yok ya da en çok kısa bir söz ("Stop the mischief!"). Google görselin üstüne oynat düğmesi koyabileceği için orta bölge sade bırakılır; önemli öğeler kenarlardan ~15% içeride.
- **Renk:** oyunun sıcak, keçe ve ahşap tonları; zemin krem, vurgu turuncu (OYNA düğmesinin rengi).
