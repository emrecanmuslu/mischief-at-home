# Pazarlama ve büyüme: çalışma şekli

**Kullanıcı kararı (2026-12-14):** Reklam ve kullanıcı kazanma tarafında yönlendirme Claude'da. Bütçe çok az; önce ölçüm, sonra çok küçük bütçeli deneme, sonuç iyiyse kademeli artış.

## Kurallar
- **Güncel bilgi:** Her karar öncesi güncel bilgi araştırılır (reklam maliyetleri, mağaza kuralları, AdMob/Apple/Google değişiklikleri). Bu klasördeki notlar güncellenir ve tarih yazılır.
- **Onay:** Para harcanacak her adım önce kullanıcıya sorulur: tutar, kanal, süre, beklenen sonuç, durma ölçütü.
- **Ölçüm önce gelir:** Ölçüm kurulmadan ücretli reklam başlamaz (Firebase Analytics + Crashlytics + Remote Config, AdMob ve RevenueCat bağlantısı).
- **Sıra:**
  - iOS önce yayımlanır.
  - Apple Ads (Advanced) ucuz ülkelerde küçük deneme.
  - Organik kısa video (TikTok/Reels) ve Adena Baby çapraz tanıtımı.
  - Android, kapalı test (12 kişi, 14 gün) bitince yayımlanır.
- **Büyütme eşikleri:**
  - Tutma oranları: 1. gün ≥ %35, 7. gün ≥ %12, 30. gün ≥ %4.
  - Kurulum başı maliyet, net kullanıcı değerinin (LTV) %70'inin altında olmalı.

## Belgeler
- `Kullanici_Kazanma_ve_Gelir.md` — ilk araştırma (2026-12-14): kanallar, maliyetler, ASO, gelir optimizasyonu, lansman planı, kaynaklar.

## Bekleyen (reklam zamanı gelince)
- Firebase (Analytics, Crashlytics, Remote Config) eklenir; paket kurulumu için kullanıcı onayı gerekir.
- AdMob'a teklifli (bidding) ağlar eklenir: AppLovin, Unity, Meta, Mintegral, Liftoff.
- `app-ads.txt` yayımlanır.
- App Store "App Launch" öne çıkarılma adaylığı, lansmandan 6–8 hafta önce yapılır.
- Ön sipariş açılır.
- In-App Event (haftalık sıralama) hazırlanır.
- Apple Small Business Program'a kayıt yapılır (komisyon %15).
