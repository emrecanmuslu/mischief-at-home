# 02 — Google Play Console: "Veri güvenliği" (Data safety) formu

**Yer:** Play Console → uygulama → **Politika ve programlar → Uygulama içeriği** (App content) → **Veri güvenliği** → Başla.
**Durum:** Daha önce yalnız özet öneri vardı (`scratchpad/yayin_uyumluluk.md` §2.4, 2026-12-22 öncesi kod; Firebase kapıdan önce başlıyordu). Bu belge güncel kodla soru soru cevaptır.
**Kapsam:** Form uygulamanın **tamamı** için tek; 13 altı ve 13+ ayrı doldurulmaz. Bu yüzden herhangi bir yaş grubunda toplanan her veri burada yer alır.

Kaynaklar (SDK'ların kendi beyan rehberleri): [AdMob](https://developers.google.com/admob/android/privacy/play-data-disclosure), [Google Analytics for Firebase](https://support.google.com/analytics/answer/11582702), [Firebase Crashlytics/Installations/Sessions](https://firebase.google.com/docs/android/play-data-disclosure), [RevenueCat](https://www.revenuecat.com/docs/platform-resources/google-platform-resources/google-plays-data-safety), [Play Games Services](https://developer.android.com/games/pgs/data-collection).

Konsol arayüzü Türkçe açıksa seçenek adları Türkçe görünür; aşağıda ikisini birlikte yazdım (İngilizce adlar kesin, Türkçe karşılıklar konsoldaki çeviriye göre biraz farklı olabilir).

---

## Adım 1 — Veri toplama ve güvenlik (Data collection and security)

| Soru | Cevap | Gerekçe / kanıt |
|---|---|---|
| Uygulamanız gerekli kullanıcı veri türlerinden herhangi birini topluyor ya da paylaşıyor mu? (*Does your app collect or share any of the required user data types?*) | **Evet** | AdMob, Firebase, RevenueCat, Play Oyunlar veri gönderiyor (`Cekirdek/ReklamAgi.cs`, `Cekirdek/Analiz.cs`, `Cekirdek/Magaza.cs`, `Cekirdek/Siralama.cs`) |
| Uygulamanızın topladığı tüm kullanıcı verileri aktarım sırasında şifreleniyor mu? (*Is all of the user data collected by your app encrypted in transit?*) | **Evet** | Bütün SDK'lar TLS/HTTPS kullanıyor (yukarıdaki SDK sayfaları). Oyunun kendi sunucusu ve düz HTTP isteği yok |
| Uygulamanız hangi hesap oluşturma yöntemlerini destekliyor? (*Which of the following methods of account creation does your app support?*) | **Uygulamam kullanıcıların hesap oluşturmasına izin vermiyor** (*My app does not allow users to create an account*) | Oyunda hesap yok. Play Oyunlar girişi Google'ın kendi oyuncu profili; uygulamada hesap açılmıyor (yayin_uyumluluk.md V10) |
| (Varsa) Kullanıcıların verilerinin silinmesini isteyebileceği bir yol sunuyor musunuz? (*Do you provide a way for users to request that their data is deleted?*) | **Evet** — e-postayla: support@adenababy.com | Gizlilik politikası §8. RevenueCat müşteri kaydı panelden silinebilir; Firebase kullanıcı verisi silme API'si var |
| (Varsa) Bağımsız güvenlik incelemesi (*Independent security review*) | **Hayır / boş bırak** | İsteğe bağlı rozet; yapılmadı |
| (Aileler kapsamı nedeniyle sorarsa) Aileler Politikası'na uyuyor musunuz / taahhüt | **Evet** | Hedef kitlede 13 altı var (05 belgesi); 13 altı korumaları `VeriIzni.cs:65-76`, `ReklamAgi.cs:49-54` |

---

## Adım 2 — Veri türleri (Data types)

İşaretlenecekler (ötekiler **boş**): **Konum → Yaklaşık konum**, **Kişisel bilgiler → Kullanıcı kimlikleri**, **Finansal bilgiler → Satın alma geçmişi**, **Uygulama etkinliği → Uygulama etkileşimleri** ve **Diğer işlemler**, **Uygulama bilgileri ve performansı → Kilitlenme günlükleri** ve **Teşhis**, **Cihaz veya diğer kimlikler**.

**İşaretlenmeyecekler ve neden:**
- Kesin konum: yok (konum izni yok; AAB 7 manifestinde konum izni yok).
- Ad, e-posta, adres, telefon, ırk, din vb. kişisel bilgiler: sorulmuyor.
- Sağlık, mesajlar, kişiler, takvim, ses: yok.
- **Fotoğraflar ve videolar: yok.** Kaza fotoğrafı ve albüm yalnız cihazda (`Akis/OyunAkisi.Album.cs:28`). Paylaş düğmesi görseli sistemin paylaşım menüsüne verir; nereye gideceğini kullanıcı seçer, bize gelmez (`Arayuz/PaylasimKarti.cs:57-65`). Google'ın tanımında kullanıcının kendi başlattığı aktarım "paylaşım" sayılmaz.
- Dosyalar ve belgeler, web'de gezinme, yüklü uygulamalar, arama geçmişi: yok.
- Yaş: Doğum yılı cihazdan çıkmaz (`Arayuz/YasKapisi.cs:17, 174`). Analitiğe yalnız `age_gate(cocuk: evet/hayır)` gider (`Cekirdek/Analiz.cs:141-147`); bu bir oyun içi olay parametresi olarak "Uygulama etkileşimleri" kapsamında kalır. **KULLANICI KARARI (korumacı seçenek):** "Kişisel bilgiler → Diğer bilgiler" de işaretlenebilir (amaç: Uygulama işlevselliği, Analiz). Öneri: işaretleme; tam yaş ya da yıl gönderilmiyor.

---

## Adım 3 — Her veri türü için sorular

Her türde Play şu 4 soruyu sorar: **Toplanıyor mu / paylaşılıyor mu?**, **Geçici olarak mı işleniyor?** (*processed ephemerally*), **Zorunlu mu, isteğe bağlı mı?**, **Amaçlar** (toplama ve paylaşım için ayrı ayrı).

Amaç seçenekleri: Uygulama işlevselliği (*App functionality*), Analiz (*Analytics*), Geliştirici iletişimleri, Reklam veya pazarlama (*Advertising or marketing*), Sahtekârlığı önleme, güvenlik ve uygunluk (*Fraud prevention, security, and compliance*), Kişiselleştirme, Hesap yönetimi.

> "Paylaşılıyor" = verinin üçüncü tarafa aktarılması. Hizmet sağlayıcı olarak bizim adımıza işleyen (Firebase, RevenueCat, Play Oyunlar) paylaşım sayılmaz. AdMob, Google'ın kendi beyanına göre veriyi **toplar ve paylaşır**, bu yüzden AdMob'un dokunduğu türlerde "paylaşılıyor" da işaretlenir.

### 3.1 Konum → Yaklaşık konum (*Approximate location*)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Evet** |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **Zorunlu** (kullanıcı kapatamıyor) |
| Toplama amaçları | **Reklam veya pazarlama**, **Analiz**, **Sahtekârlığı önleme, güvenlik ve uygunluk**, **Uygulama işlevselliği** |
| Paylaşım amaçları | **Reklam veya pazarlama**, **Sahtekârlığı önleme, güvenlik ve uygunluk** |

Gerekçe: AdMob IP adresi işler (reklam/analiz/sahtekârlık); Firebase Analytics maskeli IP'den yaklaşık konum çıkarır; RevenueCat IP'den ülke çıkarır (fiyat/mağaza). Kanıt: SDK sayfaları; kodda konum API'si yok.

### 3.2 Kişisel bilgiler → Kullanıcı kimlikleri (*User IDs*)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Hayır** |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **İsteğe bağlı** (Play Oyunlar girişi olmadan oyun tamamen oynanır; 13 altında hiç yok) |
| Toplama amaçları | **Uygulama işlevselliği** |

Gerekçe: Play Oyunlar'a giriş yapan oyuncunun oyuncu kimliği ve oyuncu adı haftalık sıralamada ve kayıtlı oyunda kullanılır (`Cekirdek/Siralama.cs:187-193, 260-283`; `Cekirdek/BulutKayit.cs:44-46`). 13 altında ve yaş bilinmezken kapalı (`Siralama.cs:94`). Sıralamada başka oyunculara görünmesi, oyuncunun kendi Play Oyunlar görünürlük ayarına bağlı; Google'ın hizmeti üzerinden olduğu için "paylaşım" sayılmadı. **KULLANICI KARARI (korumacı seçenek):** "Paylaşılıyor: Evet, amaç Uygulama işlevselliği" de seçilebilir; öneri: Hayır.

### 3.3 Finansal bilgiler → Satın alma geçmişi (*Purchase history*)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Hayır** |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **Zorunlu** (RevenueCat'e göre kapatılamıyor; satın alma yapmayan oyuncuda içerik boş) |
| Toplama amaçları | **Uygulama işlevselliği**, **Analiz** |

Gerekçe: RevenueCat makbuz/alım geçmişini işler, Firebase Analytics uygulama içi satın alma olaylarını kendiliğinden kaydeder; ayrıca kendi `iap_purchase` olayımız (ürün, adet, mağaza fiyat yazısı) var (`Cekirdek/Analiz.cs:157-161`; `Cekirdek/Magaza.cs:82-97`). Kart bilgisi yok (Play Faturalandırma).

### 3.4 Uygulama etkinliği → Uygulama etkileşimleri (*App interactions*)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Evet** |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **Zorunlu** |
| Toplama amaçları | **Analiz**, **Reklam veya pazarlama**, **Sahtekârlığı önleme, güvenlik ve uygunluk** |
| Paylaşım amaçları | **Reklam veya pazarlama**, **Sahtekârlığı önleme, güvenlik ve uygunluk** |

Gerekçe: Firebase oturum/ekran ve oyun olayları (dükkân açma, reklam teklifine cevap, paylaş düğmesi, bildirim izni cevabı: `Cekirdek/Analiz.cs:150-165`, `Cekirdek/Bildirimler.cs:61,70,140`, `Arayuz/PaylasimKarti.cs:61,78`); AdMob reklam etkileşimleri (gösterim, dokunma, video izleme).

### 3.5 Uygulama etkinliği → Diğer işlemler (*Other actions* — "oynanış" bu türde)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Hayır** |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **Zorunlu** |
| Toplama amaçları | **Analiz**, **Uygulama işlevselliği** |

Gerekçe: oynanış olayları (`level_start`, `level_end`, `kaza`, `level_quit`, `hint_used`, `chest_open`, `daily_gift`, Evim olayları: `Cekirdek/Analiz.cs:83-165`, `Cekirdek/Ev.cs:42-269`); 13+ oyuncuda Play Oyunlar haftalık puanı ve kayıtlı oyun ilerlemesi (`Cekirdek/Siralama.cs:208`, `Cekirdek/BulutKayit.cs`). Puan ve kayıt "uygulama işlevselliği", olaylar "analiz".

### 3.6 Uygulama bilgileri ve performansı → Kilitlenme günlükleri (*Crash logs*)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Evet** (AdMob çökme günlüklerini de toplar/paylaşır) |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **Zorunlu** |
| Toplama amaçları | **Analiz**, **Uygulama işlevselliği** |
| Paylaşım amaçları | **Analiz**, **Reklam veya pazarlama** |

Gerekçe: Crashlytics (`Cekirdek/Analiz.cs:40-41, 168-173`), AdMob tanılama.

### 3.7 Uygulama bilgileri ve performansı → Teşhis (*Diagnostics*)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Evet** |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **Zorunlu** |
| Toplama amaçları | **Analiz**, **Uygulama işlevselliği** |
| Paylaşım amaçları | **Analiz**, **Reklam veya pazarlama** |

Gerekçe: Firebase Sessions (Crashlytics'in taşıdığı: oturum, cihaz/uygulama meta verisi), AdMob (açılış süresi, takılma oranı, enerji).

### 3.8 Cihaz veya diğer kimlikler (*Device or other IDs*)
| Soru | Cevap |
|---|---|
| Toplanıyor | **Evet** |
| Paylaşılıyor | **Evet** |
| Geçici işleniyor | **Hayır** |
| Zorunlu / isteğe bağlı | **Zorunlu** |
| Toplama amaçları | **Reklam veya pazarlama**, **Analiz**, **Sahtekârlığı önleme, güvenlik ve uygunluk**, **Uygulama işlevselliği** |
| Paylaşım amaçları | **Reklam veya pazarlama**, **Sahtekârlığı önleme, güvenlik ve uygunluk** |

Gerekçe: AdMob reklam kimliği (AAID) ve uygulama kümesi kimliği; Firebase uygulama örneği kimliği, kurulum kimliği (FID), Crashlytics kurulum UUID'si, 13+ ve izin varken AAID; RevenueCat anonim uygulama kullanıcı kimliği (`Magaza.cs`'te `logIn`/özel kimlik yok → anonim). 13 altında reklam kimliği reklam/analiz için kapalı (`VeriIzni.cs:67, 74`; `ReklamAgi.cs:51-53`) ama form uygulama geneli olduğu için "Evet".

---

## Adım 4 — Önizleme
Play'in oluşturduğu özet şuna benzemeli:
- **Üçüncü taraflarla paylaşılan veriler:** Konum, Uygulama etkinliği, Uygulama bilgileri ve performansı, Cihaz veya diğer kimlikler.
- **Toplanan veriler:** Konum, Kişisel bilgiler, Finansal bilgiler, Uygulama etkinliği, Uygulama bilgileri ve performansı, Cihaz veya diğer kimlikler.
- **Güvenlik uygulamaları:** Veriler aktarım sırasında şifrelenir; verilerin silinmesini isteyebilirsiniz.

## Kontrol listesi (göndermeden önce)
- Gizlilik politikası adresi (Uygulama içeriği → Gizlilik politikası): `https://emrecanmuslu.github.io/mischief-at-home-gizlilik/` — **güncel metin yayına alındıktan sonra** (01 belgesi). Eski sayfa "analiz aracı yok" dediği için bu formla çelişir.
- Bu form, 07'deki reklam kimliği beyanı ve 05'teki hedef kitleyle tutarlı olmalı (hepsi "reklam kimliği: evet").
- **Yeni AAB ile bir kez daha bak:** incelenen son AAB (sürüm kodu 7, 2026-12-16) bugünkü koddan eski; age-signals ve review kitaplıkları sonradan eklendi. İkisi de Google'ın kendi hizmeti, yeni veri türü getirmesi beklenmiyor; yine de yeni AAB'nin manifestinde yeni izin var mı bakılmalı.
