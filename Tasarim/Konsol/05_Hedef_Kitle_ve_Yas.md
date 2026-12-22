# 05 — Hedef kitle ve içerik (Play) + Yaş derecelendirmesi (App Store)

**Güncel karar (kullanıcı, 2026-12-22):** **karma kitle + tarafsız yaş ekranı**, genel Bulmaca kategorisi; App Store'da Kids kategorisi **yok**; ABD ilk sürümde açık; derecelendirme "seyrek ve hafif çizgi şiddet". Kaynak: `Tasarim/Yayin_Listesi.md` ("GÜNCEL hedef kitle kararı"), `Tasarim/Magaza/README.md`, GDD §9 "Yaş ve veri".

> **Eski bilgi uyarısı:** `Tasarim/Yayin_Listesi.md`'deki 2026-12-14 maddesi "Play Console hedef kitlesi = 13–15, 16–17, 18+ (13 altı seçilmez)" ve "AdMob AgeRestrictedTreatment=Unspecified" diyor. Bu madde **geçersiz** (2026-12-22'de karma kitleye geçildi; kod da 13 altına çocuk işareti veriyor: `Cekirdek/ReklamAgi.cs:51`). Konsol doldurulurken bu belge esas alınır.

---

# A. Google Play — Hedef kitle ve içerik (Target audience and content)

**Yer:** Play Console → **Politika ve programlar → Uygulama içeriği → Hedef kitle ve içerik**.
**Önce:** İçerik derecelendirmesi (04) tamamlanmış olmalı; Play hedef yaşı dereceyle karşılaştırır.

### Adım 1 — Hedef yaş grupları
| Seçenek | Seç? | Gerekçe |
|---|---|---|
| 5 yaş ve altı | Hayır | Oyun okuma (görev metni) ve ince sürükleme istiyor; okul öncesi için yapılmadı |
| 6–8 | **KULLANICI KARARI** (öneri: Hayır) | Keçe/bebek teması bu yaşı da çekebilir; ama derece PEGI 7 çıkarsa 6 yaşla çelişir. Google itiraz ederse eklenebilir |
| **9–12** | **Evet** | Karma kitle kararı: çocuklar da oynayabilir. Kod 13 altını buna göre koruyor |
| **13–15** | **Evet** | — |
| **16–17** | **Evet** | — |
| **18 ve üstü** | **Evet** | Asıl oyuncu 18–45 (GDD:23) |

Gerekçe: Karma kitle = en az bir 13 altı grup + 13+ gruplar. 13 altı grup seçilince Play **Aileler politikası** geçerli olur; kodda gereken korumalar var:
- Tarafsız yaş ekranı, ön seçim yok: `Arayuz/YasKapisi.cs:11-17`
- Yaşı bilinmeyen ve 13 altı kullanıcıdan reklam kimliği iletilmez: Firebase izin kipi `Cekirdek/VeriIzni.cs:65-76` (yaş bilinmezken hepsi kapalı, 13 altında reklam izinleri kapalı); Firebase kapıdan önce başlamaz `Cekirdek/Analiz.cs:17-20`; AdMob çocuk işareti + G + kişiselleştirme kapalı `Cekirdek/ReklamAgi.cs:49-54`
- **AEA (AB + İzlanda, Lihtenştayn, Norveç), Birleşik Krallık ve İsviçre'de sınır 16** (kullanıcı kararı 2026-12-22, gizlilik politikasıyla aynı): bu bölgelerde 16 altına 13 altı korumalarının hepsi uygulanır. Bölge = cihazın bölge ayarı (izin/IP yok), `Arayuz/YasKapisi.cs` (`Sinir`, `Bolge16`), `Plugins/iOS/Bolge.mm`
- 13 altında: ebeveyn kapısı `Cekirdek/Magaza.cs:186-229`; paylaşım, sıralama, oyun servisi kapalı `Arayuz/PaylasimKarti.cs:50`, `Cekirdek/Siralama.cs:94`; kendiliğinden teklifler kapalı `Akis/OyunAkisi.Gunluk.cs:757`; bildirim izni yok `Cekirdek/Bildirimler.cs:79`

### Adım 2 — (13 altı seçildiği için çıkan) Aileler politikası soruları
Konsol bu adımda Aileler koşullarını gösterir ve onay ister. Sorulabilecekler ve cevapları:

| Soru | Cevap | Gerekçe |
|---|---|---|
| Aileler politikası koşullarını okudum, uygulamam uyuyor | **Onay** | Yukarıdaki korumalar |
| Uygulamanız reklam gösteriyor mu? | **Evet** | AdMob |
| Çocuklara reklam gösterirken yalnız **Aileler için kendi beyanını vermiş reklam SDK'larını** kullanıyor musunuz? | **Evet** | Tek ağ AdMob; `play-services-ads:25.5.0` (Aileler listesi 19.0.0+ istiyor, `Plugins/Android/mainTemplate.gradle:13`). Aracılık (mediation) eklenince 13 altına yalnız listedeki ağlar (yayin_uyumluluk.md R11) |
| (Sorulursa) Yaşı nasıl belirliyorsunuz / tarafsız yaş ekranı var mı? | **Evet, tarafsız yaş ekranı** (doğum yılı, ön seçimsiz) + Android'de Google Play yaş sinyali | `YasKapisi.cs`, `Cekirdek/YasSinyali.cs` |
| (Sorulursa) Uygulama kullanıcı konumunu, kişisel bilgisini çocuklardan topluyor mu? | **Hayır** (yalnız iç işleyiş için kalıcı tanımlayıcı: çökme raporu, satın alma doğrulaması, kimliksiz ölçüm) | 02 belgesi |
| **Teacher Approved** (Öğretmen Onaylı) programına katılmak ister misiniz? | **Hayır** | Gelir düzeni (reklam, teklif) bu programa uygun değil (yayin_uyumluluk.md §2.1) |

### Adım 3 — Mağaza varlığı
| Soru | Cevap | Gerekçe |
|---|---|---|
| (13 altı seçilmeseydi çıkardı) "Mağaza girişiniz yanlışlıkla çocuklara hitap ediyor mu?" | — (karma kitlede sorulmaz) | — |
| Mağaza girişi çocuklara hitap eden öğe içeriyor mu? | Dürüst cevap: **Evet olabilir** (keçe tarz, bebek karakter) — karma kitle seçimi bunu zaten kapsıyor | Mağaza metinlerinde "çocuklar için" sözü yok, anahtar sözcüklerde çocuk/bebek yok (`Tasarim/Magaza/README.md`) |

### Adım 4 — Kaydet ve özet
Play özette "Hedef kitle: 9–12, 13–15, 16–17, 18+; Aileler politikası geçerli" göstermeli. Bu beyan **02 Veri güvenliği** ve **07 Reklam kimliği** ile birlikte incelenir.

### Play'de bağlantılı başka ayarlar (aynı oturumda)
- **Uygulama içeriği → Reklamlar:** "Uygulamanız reklam içeriyor mu?" → **Evet**.
- **Uygulama içeriği → Uygulama erişimi:** "Tüm işlevler özel erişim olmadan kullanılabilir" → **Evet** (hesap/giriş yok; yaş ekranı ve ebeveyn kapısı herkesin geçebileceği adımlar). İsteğe bağlı not (İngilizce, inceleme ekibi için): *"No login required. On first launch the game shows a neutral year-of-birth screen; choosing a year 13+ years ago unlocks all features. Under-13 players get a parental gate (multiplication question) before purchases."*
- **Politika → Yaş sinyalleri (Age signals):** özel yaş aralığı sınırı **13** (Yayin_Listesi "Konsol işi"; kod `YARAMAZ_PLAY_YAS_SINYALI` Android'de açık, `Cekirdek/YasSinyali.cs`). Konsol izin verirse **16 sınırı da** eklenmesi önerilir (AEA/BK/İsviçre'de 16–17'yi 13–15'ten ayırır; eklenmezse kod bu bölgelerde 13–17 aralığını korumacı olarak 16 altı sayar).
- **Haber uygulaması, sağlık, finans özellikleri, devlet uygulaması, COVID:** hepsi **Hayır**.

---

# B. App Store Connect — Yaş derecelendirmesi (Age Rating)

**Yer:** App Store Connect → Uygulama → **App Information** (Genel) → **Age Ratings** → **Set Up Age Ratings** (yeni anket, 2025 sürümü: 4+, 9+, 13+, 16+, 18+).
**Kaynak:** [Apple — Age ratings values and definitions](https://developer.apple.com/help/app-store-connect/reference/age-ratings-values-and-definitions/), [Set an app age rating](https://developer.apple.com/help/app-store-connect/manage-app-information/set-an-app-age-rating/).

### Adım 1 — In-App Controls (uygulama içi denetimler)
| Madde | Seç? | Gerekçe |
|---|---|---|
| **Parental Controls** (ebeveynin çocuğun erişimini izlediği/kısıtladığı ayarlar) | **Hayır** | 13 altı ebeveyn kapısı yalnız satın almadan önce bir sorudur; ebeveynin yönettiği bir ayar paneli yok |
| **Age Assurance** (yaşı doğrulayan mekanizma: Declared Age Range API, yaş tahmini, kimlik) | **Hayır** (şimdilik) | Yaş ekranı kendi beyanıdır; iOS'ta Declared Age Range kapalı (`YARAMAZ_APPLE_YAS_ARALIGI` kapalı, GDD §9). **Apple yaş aralığı açılınca Evet yapılır.** |

### Adım 2 — Capabilities (yetenekler)
| Madde | Cevap | Gerekçe |
|---|---|---|
| Unrestricted Web Access (kısıtsız web erişimi) | **Hayır** | Oyun içi tarayıcı yok; gizlilik bağlantısı Safari'yi açar |
| User-Generated Content (kullanıcı içeriği) | **Hayır** | Yok |
| Messaging and Chat | **Hayır** | Yok |
| Social Media / sosyal özellikler | **Hayır** | Game Center sıralaması Apple'ın; oyuncular birbirine mesaj gönderemez |
| Shared Location (konum paylaşımı) | **Hayır** | Konum yok |
| **Advertising** (reklam) | **Evet** | AdMob |

### Adım 3 — Content (içerik soruları; her biri None / Infrequent / Frequent)
| Bölüm / madde | Cevap | Gerekçe |
|---|---|---|
| Mature Themes → Profanity or Crude Humor | **None** | Küfür yok, kaba beden esprisi yok |
| Mature Themes → Horror/Fear Themes | **None** | Korku öğesi yok |
| Mature Themes → Alcohol, Tobacco, or Drug Use or References | **None** | — |
| Mature Themes → Mature or Suggestive Themes | **None** | — |
| Medical or Wellness → Medical or Treatment Information | **None** | — |
| Medical or Wellness → Health or Wellness Topics | **No** | — |
| Sexuality or Nudity (tümü) | **None** | — |
| Violence → **Cartoon or Fantasy Violence** | **Infrequent** (seyrek) | Kullanıcı kararı "seyrek ve hafif çizgi şiddet"; komik ev kazaları (04 belgesi). Apple tablosunda bu **9+** demek |
| Violence → Realistic Violence | **None** | Stilize keçe tarz |
| Violence → Prolonged Graphic or Sadistic Realistic Violence | **None** | — |
| Violence → Guns or Other Weapons | **None** | Silah yok |
| Chance-Based Activities → Simulated Gambling | **None** | — |
| Chance-Based Activities → Contests (yarışmalar) | **None** | Haftalık sıralama ödüllü bir yarışma değil; ödül/çekiliş yok |
| Chance-Based Activities → Gambling | **No** | — |
| Chance-Based Activities → Loot Boxes | **No** | Satılan ürünlerin içeriği sabit (`Cekirdek/Magaza.cs:35-44`) |

### Adım 4 — Age Categories and Override
| Seçenek | Cevap | Gerekçe |
|---|---|---|
| Not Applicable / Made for Kids / Override to Higher Age Rating | **Not Applicable** | Kids kategorisi **seçilmez** (karar; AdMob + ATT + Firebase düzeni Kids kurallarına uymaz, yayin_uyumluluk.md §2.1). Yükseltme (override) yapılmaz: yapay derece yok |
| Age Suitability URL (isteğe bağlı) | Boş | — |

### Adım 5 — Sonuç
- **Beklenen hesaplanan derece: 9+** (tek etkileyen madde: seyrek çizgi şiddet). Çizgi şiddet "None" deseydik 4+ olurdu; kullanıcı kararı dürüst beyan (9+).
- 9+ olması uygulamayı Kids kategorisine sokmaz; App Store'da genel "Oyunlar → Bulmaca" kategorisinde kalır.
- **App Store'da hedef kitle ayrıca beyan edilmez**; karma kitle, Kids kategorisini seçmeyerek ve mağaza metninde "çocuklar için" dememekle sağlanır (Apple 5.1.4 / 2.3.8). Uygulama incelemesine not (İngilizce, App Review Information → Notes):

  *"The game is for a general audience (not the Kids category). On first launch a neutral year-of-birth screen is shown to meet legal requirements: players under 13 get non-personalised, child-directed ads, no ATT prompt and no consent form, a parental gate before purchases, and no sharing/leaderboard. For players 13+, Google's consent form and the App Tracking Transparency prompt appear after Level 1 is completed (tap Continue on the level-complete panel). To test: choose any birth year in the 1990s."*
