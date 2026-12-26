# Kullanılan paketler

Kod tekrarını önleyen, işi hızlandıran yardımcı paketler. Ücretsiz ve ticari kullanıma açık olanlar.

| Paket | Ne için | Lisans | Kaynak | Durum |
|---|---|---|---|---|
| Universal RP 17.3.0, Input System 1.20.2 | İşleme, dokunma girişi | Unity | Unity | Kurulu |
| MCP for Unity v10.3.0 | Claude'un Unity'yi yönetmesi | MIT | GitHub CoplayDev | Kurulu |
| PrimeTween 1.5.3 | Arayüz ve nesne animasyonları (yaylanma, sarsıntı, geçiş); çöp üretmez | Ücretsiz | npm / Asset Store | Kurulu |
| UniTask 2.5.12 | Sıralı akışlar (bölüm adımları, ekran geçişleri) bekleme/zamanlama | MIT | GitHub Cysharp | Kurulu |
| Cinemachine 3.1.8 | Kamera geçişleri (ana ekran → bölüm, yakınlaşma, sarsıntı) | Unity | Unity | Kurulu |
| Google Mobile Ads 11.8.0 (+ EDM4U) | AdMob reklamları, Avrupa izin formu (UMP) | Apache 2.0 | OpenUPM | Kurulu |
| RevenueCat Purchases 11.5.0 | "Reklamları kaldır" satın alımı | MIT | OpenUPM | Kurulu |
| TextMeshPro (uGUI içinde) | Keskin, kenarlı, gölgeli yazı | Unity | Unity | Kurulu |
| Nice Vibrations | Telefon titreşimi (haptik his) | MIT | GitHub Lofelt | Sonra |
| AI Navigation 2.0.17 | Çocuğun mobilyanın etrafından yol bulması (NavMeshSurface, yol sorgusu) | Unity | Unity | Kurulu |
| NaughtyAttributes 2.1.6 | Inspector kolaylıkları (bölüm verisi düzenleme) | MIT | GitHub dbrizov | Kurulu |
| Addressables 5.0.0 + Addressables for Android 1.1.2 | Bölüm/ev varlık paketleri, dil fontları (Play Asset Delivery) | Unity | Unity | Kurulu |
| Mobile Notifications 2.5.0 | Yerel geri çağırma bildirimleri | Unity | Unity | Kurulu |
| NativeShare v1.5.5 | Kaza kartı / oda paylaşımı | MIT | GitHub yasirkula | Kurulu |
| Firebase App/Analytics/Crashlytics 14.1.0 | Analitik, çökme raporu (Packages/ içinde gömülü) | Apache 2.0 | Google | Kurulu |
| Google Play Games 2.3.0 | Bulut kayıt, sıralama (Assets/GooglePlayGames) | Apache 2.0 | Google | Kurulu |
| Unity Version Control (collab-proxy) | — | Unity | Unity | Kaldırıldı 2026-12-26 (depo Git'te; kullanılmıyordu) |

## Güncelleme kaydı
- **2026-12-26 (güvenli güncelleme, yalnız küçük sürüm):** Google Mobile Ads 11.7.0 → 11.8.0 (GMA iOS 13.13, Android 25.6; iOS'ta AdError erişim çökmesi düzeltmesi), RevenueCat 11.3.0 → 11.5.0 (purchases-hybrid-common 21.7 → 21.12), Cinemachine 3.1.4 → 3.1.8, Input System 1.20.1 → 1.20.2, Rider 3.1.0 → 3.1.3, Visual Studio 2.0.26 → 2.0.31, UniTask 2.5.11 → 2.5.12 (etikete sabitlendi), NativeShare v1.5.5 ve NaughtyAttributes 2.1.6 sürüme/işleme sabitlendi (önceden dal başını izliyordu); collab-proxy kaldırıldı.
- Bekletilenler: RevenueCat 11.6.0 (purchases-hybrid-common 22.x büyük atlama + Amazon mağaza bağımlılığı eklendi), Firebase 14.3.0 (gömülü paket; elle indirip değiştirmek gerekir, ayrı iş), MCP for Unity zaten son sürüm (v10.3.0).
