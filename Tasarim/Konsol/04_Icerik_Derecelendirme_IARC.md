# 04 — Google Play: İçerik derecelendirme anketi (IARC)

**Yer:** Play Console → **Politika ve programlar → Uygulama içeriği → İçerik derecelendirmesi** (Content rating) → Anketi başlat.
**Durum:** Daha önce kısa bir cevap tablosu vardı (`scratchpad/yayin_uyumluluk.md` §2.6); karar `Tasarim/Magaza/README.md:6` ve `Metinler/konumlandirma.md:24`: **"seyrek ve hafif çizgi şiddet", dürüst doldurulur, yapay 13+ yok.** Bu belge anketin tamamıdır.

> IARC anketinin soru metinleri zaman zaman değişir ve önceki cevaba göre alt sorular açılır. Aşağıdaki sıra Play'in oyun anketinin bölümleridir; soru metni birebir aynı olmayabilir. **İlke:** her bölümde soruyu oyunun gerçek içeriğiyle karşılaştır; aşağıdaki gerekçe hangi seçeneğin neden seçildiğini söylüyor.

## Oyunun içeriği (anket doldurulurken akılda tutulacak)
- Oyuncu, bebek/küçük çocuk karakterin evde yaramazlık yapmasını eşyaları yerleştirerek önler. Yanlış hamlede **komik bir ev kazası** olur: un patlaması, köpük taşması, eşyanın devrilip kırılması, prize çatal sokunca **saçların diken diken olması ve is** (elektrik çarpması esprisi), buhar, çamur, su. Kanıt: `Assets/_Oyun/Kod/Dunya/KazaHissi.cs:16-18` (kaza türleri), `Assets/_Oyun/Kod/Dunya/CocukIzi.cs` (çocuğun üstündeki komik iz), GDD §4 "Sınır: şiddet yok, çocuk asla gerçekten incinmez. Kaza komik ve sevimli kalır."
- Kazadan sonra anne gelir, kızgınca parmakla gösterir (`Dunya/AnneYakalar.cs`); vurma, ceza, bağırma sahnesi yok.
- Bazı bölümlerde tehlike izlenimi veren kurgular var (S111 priz + küvet, S81 dalış, S115 gece kaçış, S120 gece denizi; kullanıcı kararı 2026-12-22 "olduğu gibi kalır"). Bunlar da kan/yaralanma göstermeden, komik sonla biter.
- Kan, ölüm, silah, korku, küfür, cinsellik, alkol/tütün/uyuşturucu, kumar yok.

---

## Adım 1 — Başlangıç
| Soru | Cevap | Not |
|---|---|---|
| E-posta adresi (IARC sertifikası buraya gelir) | **support@adenababy.com** | Mağazadaki iletişim adresiyle aynı olabilir |
| Kategori | **Oyun** (*Game*) | — |
| IARC kullanım şartları | Kabul | — |

## Adım 2 — Anket

### Şiddet (*Violence*)
| Soru | Cevap | Gerekçe |
|---|---|---|
| Oyunda şiddet içeren içerik var mı? | **Evet** | Kullanıcı kararı: çizgi şiddet "seyrek ve hafif" olarak beyan edilir (komik kazalar, elektrik çarpması esprisi). |
| Şiddet gerçekçi mi / gerçekçi insan karakterlere mi? | **Hayır** — çizgi film / fantastik tarz | Keçe dokulu stilize karakterler, abartılı ve zararsız kazalar |
| Şiddet seyrek/hafif mi, yoğun mu? | **Seyrek ve hafif** (*mild / infrequent*) | Kaza yalnız yanlış hamlenin sonucu; kısa ve komik |
| Kan ya da vahşet (*blood, gore*) | **Hayır** | Yok |
| Ölüm ya da ciddi yaralanma gösteriliyor mu? | **Hayır** | "Çocuk asla gerçekten incinmez" (GDD §4) |
| Karakterler arası saldırı, dövüş, insan ya da hayvanlara şiddet | **Hayır** | Kimse kimseye vurmaz; hayvanlar (kedi, köpek, balık) zarar görmez |
| Silah | **Hayır** | Makas, çatal gibi ev eşyaları silah olarak kullanılmıyor |
| Cinsel şiddet | **Hayır** | — |

### Korku (*Fear*)
| Soru | Cevap | Gerekçe |
|---|---|---|
| Korkutucu, ürkütücü sahne ya da ses var mı? | **Hayır** | Kızgın anne ve gece bölümleri komik ton taşıyor; korku öğesi yok. (Küçük çocukları ürkütebilecek bir an düşünülüyorsa "hafif" seçeneği var; öneri: Hayır.) |

### Cinsellik (*Sexuality*)
| Çıplaklık, cinsel içerik, imalı içerik | **Hayır** | — |

### Dil (*Language*)
| Küfür, kaba dil, aşağılayıcı söz | **Hayır** | Metinler dil tablosunda (`Assets/_Oyun/Resources/Dil/Arayuz.csv`), küfür yok |

### Kontrollü maddeler (*Controlled substances*)
| Alkol, tütün, uyuşturucu gösterimi ya da sözü | **Hayır** | Mutfakta çay/kahve gibi ev eşyaları var; alkol/tütün yok |

### Kaba mizah (*Crude humor*)
| Bedensel işlevlerle ilgili kaba mizah | **Hayır** | Mizah ev dağınıklığı üzerine (un, köpük, tuvalet kâğıdı sargısı); kaba beden esprisi yok |

### Kumar (*Gambling*)
| Gerçek parayla kumar | **Hayır** | — |
| Kumar benzetimi (kart, slot, rulet) | **Hayır** | — |
| Rastgele içerikli satın alma (ganimet kutusu) | **Hayır** | Satılan her ürünün içeriği sabit (`Cekirdek/Magaza.cs:35-44`); yıldız sandığı ödülü sabit ve satılmıyor (yayin_uyumluluk.md S6) |

### Diğer (*Miscellaneous*)
| Soru | Cevap | Gerekçe |
|---|---|---|
| Kullanıcılar birbiriyle etkileşebiliyor ya da içerik alışverişi yapabiliyor mu? (sohbet, ses, mesaj, görsel paylaşımı) | **Hayır** | Sohbet ve mesaj yok. Haftalık sıralama yalnız Play Oyunlar adı ve puanı gösterir, oyuncular birbirine bir şey gönderemez (`Cekirdek/Siralama.cs:260-283`). Paylaş düğmesi görseli sistemin paylaşım menüsüne verir (oyun dışı, kullanıcı başlatır; 13 altında kapalı, `Arayuz/PaylasimKarti.cs:50`). **KULLANICI KARARI (korumacı):** "Kullanıcılar etkileşir"e Evet denirse IARC "Users Interact" notu ekler; öneri Hayır. |
| Kullanıcının kişisel bilgisini üçüncü taraflarla paylaşıyor mu? | **Hayır** | Ad, e-posta, telefon gibi kişisel bilgi alınmıyor. (Reklam kimliği bu sorunun kapsamında değil; veri güvenliği formunda beyan ediliyor.) |
| Kullanıcının güncel fiziksel konumunu başka kullanıcılarla paylaşıyor mu? | **Hayır** | Konum izni yok |
| Dijital ürün satın alma (*digital purchases*) | **Evet** | Reklamsız, ipucu paketleri, başlangıç paketi, yıldız paketleri (`Cekirdek/Magaza.cs:31-44`) |
| Kısıtsız internet erişimi / web tarayıcı | **Hayır** | Oyunda tarayıcı yok; yalnız gizlilik bağlantısı cihazın tarayıcısını açar (`Akis/OyunAkisi.Panolar.cs:39`) |
| Uygulama bir web tarayıcı ya da arama motoru mu? | **Hayır** | — |
| Nazi sembolleri vb. (Almanya için) | **Hayır** | — |
| (Sorulursa) Reklam içeriyor mu? | **Evet** | AdMob (reklam beyanı ayrıca Uygulama içeriği → Reklamlar'da) |

## Adım 3 — Sonuç
- Anketi gönderince Play bölgelere göre dereceleri gösterir. **Beklenen (tahmin):** IARC 3+ ya da 7+, PEGI 3 ya da PEGI 7 (çizgi şiddet işaretlenince PEGI 7 olabilir), ESRB "Everyone" (olası açıklama: *Mild Cartoon Violence*), USK 0 ya da 6. Kesin sonuç anketten çıkar; sonuç ne olursa olsun yapay olarak yükseltilmez.
- Dereceler **Uygula** (*Apply rating*) ile kaydedilir. Oyun içeriği değişirse anket yeniden doldurulur.
- Derece, hedef kitle beyanıyla (05 belgesi) çelişmemeli: hedef kitlede seçilen en küçük yaş grubu (öneri 9–12) derecenin altına düşmemeli. PEGI 7 çıkarsa 9–12 uyumludur.
