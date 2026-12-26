# Mischief at Home — 120 Bölüm Bağımsız Level Design İncelemesi

**Tarih:** 2026-12-21  
**Kaynak:** `Tasarim/LevelDesign_Rapor/` (120 bölümün tamamı; her bölümün Markdown verisi + kuşbakışı ve oyun kamerası görseli tek tek incelendi)  
**Kapsam:** Yalnızca seviye tasarımı değerlendirmesi ve düzeltme önerileridir; hiçbir kod, prefab veya bölüm dosyasına müdahale edilmemiştir.

> **Metodoloji notu:** Rapor üreticisindeki bilinen ölçüm kusurları (ölçülmemiş `diger` eşyalardaki yanlış `kamera çeviremez` etiketleri, gece bölümlerinin gündüz ışığında çekilmesi, `KayitGeriSar` kayıt anında çocuğun görünmemesi, `KAM 2` `ekranPx`/duvar ölçüm hatası, saklı eşyalardaki kırmızı `X` ve üstteki `hata/uyarı` bandı — ayrıntı için bkz. `Tasarim/LevelDesign_Rapor_Kontrol.md`) filtrelenerek yalnızca **gerçek oynanış ve seviye tasarımı** puanlanmıştır.

**Puanlama ölçeği (1–5):** `5` çok güçlü / cilalı · `4` iyi, 1 küçük iyileştirme fırsatı · `3` orta, belirgin tasarım zayıflığı · `2` zayıf, oyuncuyu zorlayan yapısal sorun · `1` kırık/ciddi sorunlu.

## 1. Yönetici Özeti ve Ortalama Puanlar

### Dünya Ortalamaları

| Kapsam | Okunabilirlik | Akış | Oda Kullanımı | Merak | Zorluk | Genel Ort. |
|---|---|---|---|---|---|---|
| **Genel (1–120)** | 3,22 | 3,72 | 3,59 | 3,61 | 3,84 | **3,60** |
| Dünya 1 — Ev Macerası (1–40) | 3,20 | 3,73 | 3,42 | 3,65 | 3,55 | **3,51** |
| Dünya 2 — Büyük Kaçış (41–80) | 3,27 | 3,75 | 3,55 | 3,55 | 3,88 | **3,60** |
| Dünya 3 — Kumsal Firarı (81–120) | 3,17 | 3,67 | 3,80 | 3,62 | 4,10 | **3,67** |

### 8'lik Paket Bazında Özet (15 Paket)

| Paket | Okunabilirlik | Akış | Oda Kullanımı | Merak | Zorluk | Ort. |
|---|---|---|---|---|---|---|
| D1 (Seviye 1–8) | 3,25 | 3,88 | 3,62 | 4,12 | 3,62 | **3,70** |
| D1 (Seviye 9–16) | 3,50 | 3,88 | 3,38 | 3,75 | 3,62 | **3,62** |
| D1 (Seviye 17–24) | 3,25 | 3,75 | 3,12 | 3,25 | 3,38 | **3,35** |
| D1 (Seviye 25–32) | 3,12 | 3,75 | 3,38 | 3,25 | 3,50 | **3,40** |
| D1 (Seviye 33–40) | 2,88 | 3,38 | 3,62 | 3,88 | 3,62 | **3,47** |
| D2 (Seviye 41–48) | 3,12 | 3,50 | 3,75 | 3,12 | 3,88 | **3,48** |
| D2 (Seviye 49–56) | 3,38 | 3,88 | 3,88 | 4,00 | 3,88 | **3,80** |
| D2 (Seviye 57–64) | 3,12 | 3,88 | 3,50 | 3,50 | 4,00 | **3,60** |
| D2 (Seviye 65–72) | 3,50 | 3,75 | 3,38 | 3,38 | 4,00 | **3,60** |
| D2 (Seviye 73–80) | 3,25 | 3,75 | 3,25 | 3,75 | 3,62 | **3,52** |
| D3 (Seviye 81–88) | 3,00 | 3,62 | 3,50 | 3,00 | 3,75 | **3,38** |
| D3 (Seviye 89–96) | 3,12 | 3,25 | 4,12 | 3,75 | 4,12 | **3,67** |
| D3 (Seviye 97–104) | 3,25 | 4,00 | 3,75 | 3,62 | 4,25 | **3,78** |
| D3 (Seviye 105–112) | 3,25 | 3,88 | 3,62 | 3,88 | 4,50 | **3,83** |
| D3 (Seviye 113–120) | 3,25 | 3,62 | 4,00 | 3,88 | 3,88 | **3,73** |

### Temel Tablo Okuması
- **Genel kalite güçlü ve istikrarlı (3,60 / 5):** Dünya 1'den Dünya 3'e doğru oda kullanımı (`3,42 → 3,80`) ve zorluk kurgusu (`3,55 → 4,10`) istikrarlı biçimde yükseliyor. Komik kaza fikirleri, yaratıcı gizli bitişler ve 8'lik final sentezleri oyunun en güçlü omurgası.
- **En zayıf eksen açık ara `Okunabilirlik` (3,22 / 5):** 120 bölümün **23'ünde `okunabilirlik ≤ 2`**, **54'ünde `3`**. Temel sebep mekaniklerin karmaşık olması değil, **açılış kamerasının dikey telefon kadrajında (`33°` yatay FOV) ilk hedefi veya `1a` aracını dışarıda bırakması**.
- **En güçlü referans bölümler (`≥ 23/25`):** **#1** (`Bolum01`), **#4** (`Sv02`), **#16** (`Yp16_Bant`), **#36** (`Yp36_Baba`), **#38** (`Yp38_Gece`), **#66** (`D2_66_CatiGramofon`), **#70** (`D2_70_TamirHediye`), **#96** (`D3_96_CaySaatiFinal`), **#107** (`D3_107_PlajKutuVana`).

## 2. Sistematik / Tekrarlayan Tasarım Sorunları (Yüksek Kaldıraçlı Eylem Listesi)

Tek tek bölümlere girmeden önce tüm oyunda tekrar eden şu **6 yapısal kalıbı** ele almak en yüksek etkiyi verir:

1. **Açılış kamerası kadrajı (En büyük kazanım — 23 bölümde `Ok ≤ 2`):**
   - **Özellikle kritik olanlar:** Panik/anne sayaçlı bölümler (`#15`, `#55`, `#95`, `#117`), yeni mekanik tanıtımları (`#6`, `#41`, `#42`, `#52`, `#81`, `#86`) ve gece/karanlık bölümleri (`#35`, `#37`, `#40`, `#74`, `#75`, `#78`, `#113`, `#115`, `#116`).
   - **Kural önerisi:** Çocuğu ilk karede tutarken **ilk hedef + ilk adım (`1a`)** nesnesinin de mümkün olduğunca ilk kadraja (veya hemen kenarına) gireceği bir `kameraYeri`/`merkezYaw`/`merkezPitch` ayarı yapılmalı; `Sv78`, `Sv15`, `Sv55`, `Sv75` ve `Sv113` (ranza ekranın %85'ini kapatıyor) ilk öncelik olmalı.
2. **Zorluk eğrisinde ani çukurlar ve erken sıçramalar (13 bölümde `Zor ≤ 2`):**
   - **Erken sıçrama:** `#5 Sv10` (öğretim kuşağında öğretimsiz `KAM 2` + 24 kaza geçişi; 9–10 bandına taşınması veya tek kameraya indirilmesi önerilir) ve `#9 Bolum07` (4 durumlu sert sıçramanın ardından `#10–#12` fazla hafifliyor).
   - **Final öncesi ani düşüşler:** `#21–#22` (peş peşe tek durumlu iki kolay bölüm), `#31` (`#32` final öncesi), `#35` ve `#37` (`#36` sonrası 1 adım), `#42`, `#47` (`#48` final öncesi), `#71` (KAM 2'de tek tıkla biten `#72` öncesi), `#74`, `#78` (`#80` büyük final öncesi), `#87` (sıfır kaza riskli `#88` final öncesi), `#115` (gece bloğunda tek adımlı düşüş).
   - **Süre / hız hedefi tutarsızlıkları:** `#15` (anne 23 sn vs hız hedefi), `#23` (anne 25 sn vs hız 22 sn), `#55` (anne 20 sn panikte 3 paralel mini oyun vs 50 sn hız hedefi).
3. **Gizli çözüm dengesi, tekrarı ve eksikliği (13 bölümde `Mer ≤ 2`):**
   - **Gizli çözüm/dikkat dağıtıcı boşluğu:** `#11`, `#15`, `#22`, `#27`, `#33`, `#37`, `#60`, `#63`, `#78`, `#85`, `#87`, `#99`, `#109` bölümlerinde gizli çözüm yok veya oda neredeyse hiç dikkat dağıtıcı içermiyor.
   - **Fazla açık duran gizli eşyalar (ana bulmacayı kazara atlatma riski):** `#45` (ayı ilk karede), `#71` (yumak çocuğun ayağının dibinde), `#73`–`#74`, `#81` (tekne ana bulmacadan daha görünür), `#86`/`#104` (şapka açıkta), `#97` (dinozor), `#98`/`#101` (ördek).
   - **Arka arkaya tekrar eden gizli eşyalar:** Dünya 3'te güneş şapkası (`#82`, `#86`, `#88`) ve ördek (`#98`, `#99`, `#101`) peş peşe tekrarlanıyor; farklı tematik eşyalarla çeşitlendirilmeli.
4. **Özel oda şekilleri ve `KAM 2` yan odalarının atıl kalması (10 bölümde `Oda ≤ 2`):**
   - Oda varyantlarının (C/D cumba, kiler nişi, kahvaltı barı `#11`/`#19`/`#69`, duşakabin `#21`, pergola/havuz `#27`/`#67`, merdiven `#71`) ve bazı `KAM 2` yan odalarının (`#63`, `#71`, `#78`, `#100`) oynanışa katılmayıp boş bırakılması.
   - `#105`, `#110`, `#111` gibi bölümlerde mobilya/dolaplar boşken etkileşimli ve gizli eşyaların çıplak zemine bırakılması.
5. **Görsel hedef boyutu ve metin–3B nesne kopuklukları:**
   - **Aşırı küçük görsel hedefler:** `#24` `interkom` (4 px), `#34` `akvaryumIsigi` (14 px), `#8` `prizA/B` (21–23 px) ve `kapak1/2` (25 px), `#20` `akvaryumIsigi` (23 px), `#39` `pil` (30 px), `#40` `geceLambasi` (32 px), `#46`/`#48` `pil` (31–34 px). *(Dokunma alanı kodla büyütülmüş olsa da görsel okunabilirlik için model ölçeği veya konumu iyileştirilmeli.)*
   - **Görsel–anlatı uyumsuzlukları:** `#27` (kullanılabilir hortum çocuğun arkasında kalıp dekoratif hortuma karışıyor), `#93` (börek tepsisi/fincan kulesi görseli), `#115`–`#116` (hedef metni–saksı eşleşmesi), `#118` (kapısız duvarda kilit), `#119` (çamaşır makinesi/dolap), `#120` (plan metni kumsal kapısı derken çocuk `tepe3`'e yürüyor).
6. **Akış, sürükleme mesafesi ve sıkışık rotalar (`Ak ≤ 2`):**
   - `#37` (süt ile çocuk aynı 33° FOV'a sığmıyor, `odaYolu` kadraj dışı), `#47` (tepsi→vantilatör uzun sürükleme), `#55` (20 sn'de 3 paralel mini-oyun sıkışıklığı), `#94` (`10,5 m` dolambaçlı rota — kuş uçuşu `2,7 m`).

## 3. Öncelikli Düzeltme Listesi

### 3.1. Birinci Öncelik — En Düşük Puanlı 25 Bölüm (Toplam ≤ 15/25)

| Sıra | Bölüm | Kimlik | Oda | Ok/Ak/Oda/Mer/Zor | Toplam | Somut Düzeltme Önerisi |
|---|---|---|---|---|---|---|
| 1 | **78** | `D2_78_GeceBuhar` | `Banyo_B` | 2/3/2/2/2 | **11/25** | Kamera yatay açısını 63°'den ~25°'ye çevirip ayna, macun ve fırçayı ilk kareye al; gizli çözüm ve KAM 2'de uyuyan babayla bağlantılı bir etkileşim ekleyip fırçayı lavabo üstüne taşı. |
| 2 | **27** | `Yp27_Hortum` | `Bahce_C` | 2/3/2/2/3 | **12/25** | Kamerayı biraz yukarı (~38° aşağı eğime) kaldırarak daldaki `top`u ilk kareye al; `hortum`u çocuğun arkasından sol-orta çime çekip dekoratif hortumdan görsel olarak ayrıştır. |
| 3 | **37** | `Yp37_Sut` | `Mutfak` | 2/2/3/3/2 | **12/25** | Kamerayı ~35° yataya çevirip sütü adanın sol kenarına çekerek çocuk ve sütü aynı kadraja sığdır; alternatif çözümlerden birini (ışık kapatma/kupa) gizli bitiş yapıp sütü hazırlamaya yönelik bir ön adım ekle. |
| 4 | **71** | `D2_71_CatiMerdiven` | `Koridor_B` | 3/3/2/2/2 | **12/25** | KAM 2 çatı odasına 2. bir adım ekle (ör. boya kovasını çekip kapağı sürgüle) ve tabureyi merdiven önüne taşı; yumağı çocuğun önünden konsol yakınına gizle. |
| 5 | **15** | `Yp15_Deliller` | `Salon` | 2/3/2/2/4 | **13/25** | Kamerayı sağa (~40°) çevirip süpürge ile peçeteyi ilk kareye al ve çocuğu kameraya döndür; hız hedefini 23 sn'lik anne sayacıyla tutarlı (~18–20 sn) yapıp salona 2–3 etkileşimli eşya/gizli detay ekle. |
| 6 | **87** | `D3_87_GunesAynasi` | `Salon_B` | 3/3/3/2/2 | **13/25** | Kamera yatay açısını ~35° sola çekip ayna ile kediyi ilk kareye al ve gizli topu (44 px) büyüt; 88 Final öncesi geçişi güçlendirmek için bir ön adım (ör. perdeyi açma) ve 1–2 dikkat dağıtıcı ekle. |
| 7 | **99** | `D3_99_SallananFanus` | `Salon` | 3/3/2/2/3 | **13/25** | yumak'ı çocuğun yürüme çizgisinden biraz sola çek ve kedi'yi sehpanın üstünde/kenarında görünür kıl; boş sağ tarafa 2 dikkat dağıtıcı ekleyip gizli ordek'i bunların arasına gizle |
| 8 | **22** | `Sv21` | `Koridor_C` | 3/4/3/2/2 | **14/25** | Duvardaki ipucu tablosunu kameraya yaklaştırıp büyüt ve kedi terliğini daha seçilir yap; ayakkabı kutusunu orta koridora alıp gizli çözüm ya da 2. bir adım ekleyerek zorluğu Sv22'ye uygun hâle getir. |
| 9 | **35** | `Sv34` | `CocukOdasi` | 2/3/3/4/2 | **14/25** | Kamerayı ~45° yataya çekerek kapı, çocuk ve yatağı aynı ilk kadraja al; fenerin ucunu yastık altından hafifçe görünür yapıp ek bir ön adım ekleyerek 35. seviye derinliğini artır. |
| 10 | **90** | `D3_90_MeyveBonus` | `Veranda` | 2/3/3/2/4 | **14/25** | Kamerayı ~10° aşağı ve sağa çevirerek sepeti ilk kareye tam oturt; fırlatılacak elma ve reçeli başlangıçta hamak hizasında topla. |
| 11 | **109** | `D3_109_KusBanyosu` | `PlajAvlu` | 3/3/2/3/3 | **14/25** | Aynayı çocuğun dibinden alıp avlunun sağ-orta veya şemsiye kenarına taşı; kuş banyosunu daha belirgin büyük bir çanak yapıp avluya 2–3 dikkat dağıtıcı eşya ekle |
| 12 | **5** | `Sv10` | `Banyo` | 2/3/4/4/2 | **15/25** | Bölümü 9–10. seviye bandına kaydırıp KAM 2 öğretimi ekle ya da radyoyu tek kameradan görünecek/döndürülebilecek bir rafa alarak KAM 2 ihtiyacını kaldır; sabunu büyüt ve aşırı yanlış hamle kaza sayısını hafiflet. |
| 13 | **11** | `Yn10_Araba` | `Mutfak_D` | 4/4/2/2/3 | **15/25** | Arabayı sol-alt ekran köşesinden biraz içeri alıp ipucu metnini konumuyla eşleştir; kahvaltı barı veya sağ tezgâha bağlanan bir gizli çözüm ya da ek adım ekle. |
| 14 | **23** | `Sv23` | `Salon_D` | 2/3/3/3/4 | **15/25** | KAM 1'i sağa (~15°) çevirip kanepeyi biraz kaydırarak dolap ve elmayı görünür kıl (boş sol duvarı kadrajdan çıkar); hız hedefini 25 sn anne sayacıyla uyumlu olacak şekilde (~28 sn) güncelle. |
| 15 | **31** | `Sv20` | `Koridor_C` | 2/4/3/4/2 | **15/25** | `ayakkabilar`ı kameranın engelsiz görebileceği bir konuma taşıyıp `suKabi`nı büyüt; Seviye 31 temposuna uyması için `saksi`ya ulaşmadan önce ikinci bir adım (ör. kapalı dolap/engel açma) ekle. |
| 16 | **33** | `Sv33` | `CocukOdasi_C` | 4/3/3/2/3 | **15/25** | Oyuncak sepetini ilk kadraja tam girecek şekilde hafif sola-öne çekip çocuğu sol-öne (daha uzağa) başlat; cumbalı sedire veya komodine gizli bir uyku oyuncağı ekle. |
| 17 | **39** | `Sv39` | `Koridor_D` | 2/3/3/3/4 | **15/25** | Konsolu koridorun ortasına doğru (z≈0.3–0.6 m) çekerek pilin boyutunu büyüt ve boş orta alanı doldur; terlikler dışında etkileşimli bir dikkat dağıtıcı/tuzak nesnesi ekle. |
| 18 | **42** | `D2_42_BalkonSepeti` | `Balkon` | 3/3/4/3/2 | **15/25** | Makası masaya daha yakın ve ilk kareye girecek bir kenara al; çocuğun yürüyüşünü uzatacak veya kurdele öncesi kilit/engel ekleyecek ikinci bir adım ekle. |
| 19 | **47** | `D2_47_KurabiyeKoku` | `Mutfak_B` | 3/2/4/3/3 | **15/25** | Vantilatörü mutfak adasının hemen önüne veya sola yaklaştırıp ilk karede görünür kıl (sürükleme mesafesini kısalt); elmayı (32 px) büyütüp final öncesi akışı güçlendirecek ikinci bir adım (ör. vantilatörü açma) ekle. |
| 20 | **55** | `D2_55_RecelPanik` | `Mutfak` | 2/2/4/5/2 | **15/25** | Kamerayı ~38° sağa çevirip `pecete`, kırıntılar ve `supurge`yi ilk kadraja al (çocuğu da odaya döndür); Anne sayacını 32–35 sn bandına çıkarıp hız hedefini buna göre hizala. |
| 21 | **63** | `D2_63_DusAlarm` | `Banyo` | 2/4/2/3/4 | **15/25** | KAM 1 kamera eğimini azaltıp (~38°–42°) buharlı aynanın alt kısmını ilk kareye al; KAM 2 yan odasına yatak/dekor ve küçük bir gizli çözüm ekle. |
| 22 | **74** | `D2_74_YildizBalkon` | `Balkon` | 3/4/3/3/2 | **15/25** | Feneri ilk karede görünecek şekilde öne-sağa yaklaştır; ay yastığını ilk kadraj dışına alıp balkona çevre eşyası ile bir yanlış hamle/ek adım ekle. |
| 23 | **81** | `D3_81_TipaAnahtar` | `Banyo_D` | 2/3/3/3/4 | **15/25** | Kamerayı ~25° sola ve biraz yukarı çevirip kova ile musluğu ilk kareye al; gizli tekneyi lavabo dolabına veya sağ nişteki rafa sakla. |
| 24 | **85** | `D3_85_FincanKulesi` | `Salon` | 4/4/2/2/3 | **15/25** | Gizli yastığı koltuk kolçağının arkasından çıkarıp görünen ön kenara veya yan sehpaya al; salona 2–3 tematik dikkat dağıtıcı (çaydanlık, pasta tabağı, vitrin kapağı) ekle. |
| 25 | **86** | `D3_86_RanzaYelkenli` | `CocukOdasi_D` | 2/3/4/2/4 | **15/25** | Kamera yatay açısını ~35° civarına çekip ranza/maket ve plaj çantasını ilk kareye al; açıkta duran güneş şapkası yerine odaya özgü saklı bir gizli eşya ve 1–2 dikkat dağıtıcı ekle. |

### 3.2. İkinci Öncelik — Herhangi Bir Eksende `≤ 2` Alan Diğer 14 Bölüm

| Bölüm | Kimlik | Oda | Ok/Ak/Oda/Mer/Zor | Düşük Eksen(ler) | Somut Düzeltme Önerisi |
|---|---|---|---|---|---|
| **8** | `Bolum02` | `Salon` | 2/3/5/5/4 | Okunabilirlik(2) | Prizlerin ve güvenlik kapaklarının görsel/dokunma boyutunu belirgin biçimde büyüt (en az ~55–65 px) ve yastık altındaki anahtardan ufak bir parıltı ucu göster; kilitli çekmeceyi arka ortaya yaklaştırarak prizA'ya tek kadrajda sürüklenmesini sağla. |
| **19** | `Sv12` | `Mutfak_D` | 4/4/2/4/3 | Oda(2) | Elma suyunu veya gizli tencereyi sağdaki kahvaltı barına taşıyarak Mutfak_D şeklini ve KAM 2'yi anlamlı kullan; yeşil deterjan ile elma suyu şişelerinin renk/silüet ayrımını belirginleştir. |
| **20** | `Bolum08` | `Salon` | 2/3/3/4/4 | Okunabilirlik(2) | Başlangıç kamerasını sola (~35°) çevirip akvaryum ile yemi ilk kareye al (veya yemliği akvaryuma daha yakın bir rafa taşı); yemlik bölmeleri ile akvaryum ışığı düğmesinin tıklanabilir boyutunu büyüt. |
| **21** | `Yp21_Camasir` | `Banyo_C` | 5/4/3/4/2 | Zorluk(2) | Sağdaki çamaşır sepetini etkileşimli yapıp kırmızı kazağı ayırma veya 2. bir durum ekleyerek zorluğu Sv21 düzeyine çıkar; çocuğu kapı/sağ-alt köşeye yakın başlatıp yürüyüş rotasını ~2 m'ye uzat. |
| **40** | `Yp40_Final` | `CocukOdasi` | 2/4/3/5/5 | Okunabilirlik(2) | Kamerayı başlangıçta ~35–40° yataya çekerek kurabiye, pencere, kule ve çocuğu aynı ilk kadraja al; arka-sol yığılmayı dağıtmak için pili veya kuleyi yan duvara/komodine taşıyıp gece lambası ile pili büyüt. |
| **44** | `D2_44_KilerRuzgar` | `Banyo` | 2/3/4/3/5 | Okunabilirlik(2) | Kamera eğimini 56°'den ~40°'ye kaldırıp vana ile rüzgâr çanını ilk kareye al; saç kurutma makinesini çocuğun ayağından kaldırıp sol dolap üstüne koy ve 1–2 kiler dikkat dağıtıcısı ekle. |
| **45** | `D2_45_BalkonZili` | `Salon` | 4/5/3/2/3 | Merak(2) | Gizli çözüm ayıyı ilk kareden çıkarıp salonda kadraj dışına veya KAM 2'ye taşı; salona 2 dikkat dağıtıcı ve yan balkona basit mobilya ekleyip KAM 2'ye yönlendiren görsel ipucu ver. |
| **52** | `D2_52_DolasikKablo` | `Salon` | 2/3/4/4/3 | Okunabilirlik(2) | `priz`i radyo duvarına yaklaştırıp (veya kamerayı sola çevirerek) ilk kadraja al ve görsel ölçeğini büyüt; `kumanda`yı sehpa üstünden alıp `tvCekmece` veya kanepe kenarına taşı. |
| **62** | `D2_62_BalkonBonus` | `Balkon` | 2/3/4/4/4 | Okunabilirlik(2) | Saç kurutma makinesini masanın yakınına ve pompayı orta-alta çekerek en az iki aracı ilk karede görünür yap; havuzu biraz sağa kaydırıp masa-havuz arasındaki geçişi aç. |
| **75** | `D2_75_TarcinSutu` | `Mutfak_C` | 2/4/3/4/4 | Okunabilirlik(2) | Kamera yatay açısını ~11°'den ~38°'ye çevirip masa, termos ve kupayı ilk kareye al; kupayı yerden kaldırıp Mutfak_C kiler nişine veya tezgâha koy. |
| **94** | `D3_94_KumKalesi` | `PlajAvlu_B` | 4/2/4/5/4 | Akış(2) | Hortum ve dedektörü kum havuzunun kenarından açıp çocuğun başlangıcını hafif öne/sağa alarak 10,5 m'lik dolaşmayı ~3–4 m doğrudan rotaya indir; kum havuzundaki dekoratif kırmızı kalıbı kaldırıp kovayı kadraj kenarına yaklaştır. |
| **95** | `D3_95_HamurPanik` | `Mutfak` | 2/3/5/5/3 | Okunabilirlik(2) | Kamera yatay açısını ~35–40° sağa çevirip peçete, hamur kırıntıları ve süpürgeyi ilk kareye yaklaştır; büyükanne sayacını 25–28 sn'ye çıkarıp çocuğu kameraya dönük başlat. |
| **113** | `D3_113_GeceLabirent` | `CocukOdasi` | 2/3/3/3/4 | Okunabilirlik(2) | Kamerayı ~35° sağa çevirip ranzanın kadrajı kapatmasını önle (kumbara ve fener ilk kareye girsin); feneri arka duvardan halı kenarına alıp kabuğa küçük bir görsel ipucu ekle. |
| **115** | `D3_115_GeceBalina` | `Veranda` | 3/3/4/4/2 | Zorluk(2) | Kamerayı sola (~45° yatay) çevirip fener ve gölge lambasını ilk kareye al; seviye 115 temposu için 3. bir adım ekleyip saksı yerine görünür bir çit kapısı hedefi kullan. |

## 4. Tüm 120 Bölümün Değerlendirme Tablosu (`00_OKU_BENI.md` Biçimi)

### Dünya 1 — Ev Macerası (Seviye 1–40)

#### D1 (Seviye 1–8) · Ort: 3,70 (Ok 3,25 / Ak 3,88 / Oda 3,62 / Mer 4,12 / Zor 3,62)

D1 öğretim paketi komik kaza senaryoları, zekice gizli çözümleri (papatya-bardak, abajur-kova, Kaptan Kedi, çatal-tencere) ve özellikle Seviye 1, 4 ve 8'deki güçlü temel fikirleriyle yüksek potansiyele sahip. En belirgin tasarım sorunu zorluk ve kamera okunabilirliği dalgalanması: Seviye 2'de kadraj dışı ve görüş açısını aşan sürükleme, Seviye 5'te (eski Sv10) tek banyoda öğretimsiz KAM 2 ve 24 kaza tuzağı erken sıçrama yaratırken, Seviye 3 ve 7 belirgin düşüş gösteriyor. İkinci ortak tema ise görsel/mekânsal cilalar: Seviye 3'te örtünün perdeye karışması, Seviye 6'da ilk kez çıkan süpürgenin kadraj dışında kalması, Seviye 8'de 21–25 px boyutlu mikroskopik priz/kapaklar ve C-tipi oda niş/cumbalarının (Sv02, Sv04, Sv06) etkileşimsiz boş kalması öncelikli iyileştirme alanları.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 1 (`Bolum01`) | 5 | 5 | 4 | 5 | 5 | Düzeltme gerekmez; istenirse sağ üst köşedeki rafı (65 px) biraz büyütüp üst kenardan az aşağı almak mobil arayüz rahatlığını artırır. |
| 2 (`Bolum03`) | 3 | 3 | 3 | 4 | 3 | Yumağı yatağın ucuna veya halı kenarına taşıyıp ilk karede kuleyle aynı 33° görüş içine al; CocukOdasi_C cumbası yatakla kapandığı için oda şeklini A'ya çevir veya oyuncak kutusunu kadraja yaklaştır. |
| 3 (`Yp03_Sepet`) | 3 | 4 | 3 | 3 | 3 | Örtüyü perdeden ayırıp tezgâh/sandalye üstü veya açık bir duvar askısında %100 görünür ve belirgin desenli yap; gizli elmanın çekmecesine küçük bir görsel ipucu (aralık çekmece/meyve kâsesi) ve 1–2 komik yanlış hamle tepkisi ekle. |
| 4 (`Sv02`) | 4 | 5 | 4 | 5 | 5 | Pilin görsel/dokunma boyutunu biraz büyüt; başlangıç kamerasını ~10° sola çevirerek TV köşesini kadraja yaklaştır ve sağ ön cumbaya küçük bir etkileşim/ipucu detayı ekle. |
| 5 (`Sv10`) | 2 | 3 | 4 | 4 | 2 | Bölümü 9–10. seviye bandına kaydırıp KAM 2 öğretimi ekle ya da radyoyu tek kameradan görünecek/döndürülebilecek bir rafa alarak KAM 2 ihtiyacını kaldır; sabunu büyüt ve aşırı yanlış hamle kaza sayısını hafiflet. |
| 6 (`Yp06_Supurge`) | 3 | 4 | 3 | 4 | 4 | Robot süpürgeyi kadrajın içine (adaya daha yakın) alıp yeni mekanik/joystick ipucu işaretle ve çocuğu adanın biraz önüne çek; sağdaki kiler nişine 1–2 etkileşimli dikkat dağıtıcı kavanoz ekle. |
| 7 (`Bolum04`) | 4 | 4 | 3 | 3 | 3 | Duvara belirgin bir sarı çizim çerçevesi koyup kadraj kenarından hafifçe içe al ve sol duvara/koridor sonuna da bağlı bir gizli çözüm ekle; 36 sn hız hedefini ~22 sn'ye çekip boya kalemi adımını daha belirgin bir ikinci hedefe bağla. |
| 8 (`Bolum02`) | 2 | 3 | 5 | 5 | 4 | Prizlerin ve güvenlik kapaklarının görsel/dokunma boyutunu belirgin biçimde büyüt (en az ~55–65 px) ve yastık altındaki anahtardan ufak bir parıltı ucu göster; kilitli çekmeceyi arka ortaya yaklaştırarak prizA'ya tek kadrajda sürüklenmesini sağla. |

#### D1 (Seviye 9–16) · Ort: 3,62 (Ok 3,50 / Ak 3,88 / Oda 3,38 / Mer 3,75 / Zor 3,62)

D1 (Seviye 9–16) paketi yüksek yaratıcılığa ve çok güçlü bir kapanışa sahip: özellikle Seviye 9, 10, 14 ve 16'daki zekice gizli çözümler (havlu, çubuk+şişe baloncuk, sahte hediye, ekmek kutusundaki kurabiye ve gaz vanası) ile çoklu yol özgürlüğü paketin en parlak yönü. Ancak zorluk eğrisi dalgalı: Seviye 9'da 4 durumlu sert bir sıçramanın ardından 10–12 arasında fazla hafif bir vadi oluşuyor, tempo ancak 13'ten itibaren toparlanıp 15–16'da ideal doruğa ulaşıyor. Paket genelindeki en belirgin iki tasarım sorunu, kritik ilk adım araçlarının kamera başlangıç kadrajının dışında kalması (Sv09 `muslukKolu`, Sv10 `sacKurutma`, Sv13 `kediKabi`, Sv15 `supurge` ve `pecete`) ile Sv11 ve Sv15'te geniş odaların büyük bölümünün pasif bırakılması.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 9 (`Bolum07`) | 3 | 4 | 4 | 5 | 3 | Çamaşır sepetini ilk kadraja girecek şekilde hafifçe sola/arkaya çekip musluk kolunun ucunu havlu altından sezdir; musluğu ve yuvasını görsel olarak büyüt. |
| 10 (`Yp10_Kurutma`) | 3 | 4 | 4 | 5 | 3 | Saç kurutma makinesini yerden alıp lavabo kenarına taşı (veya kamerayı ~30° sola çevirerek ilk kadraja sok); köpük öncesi küçük bir ek engel ekleyerek 9 sonrası zorluk düşüşünü yumuşat. |
| 11 (`Yn10_Araba`) | 4 | 4 | 2 | 2 | 3 | Arabayı sol-alt ekran köşesinden biraz içeri alıp ipucu metnini konumuyla eşleştir; kahvaltı barı veya sağ tezgâha bağlanan bir gizli çözüm ya da ek adım ekle. |
| 12 (`Yp12_SepetBonus`) | 5 | 5 | 3 | 3 | 4 | Yakalama alanını bozmadan arka ve sol duvara dekoratif raf/mobilya ekleyerek odanın çıplak görünümünü gider. |
| 13 (`Yn13_Kapi`) | 3 | 4 | 3 | 3 | 4 | Kamerayı ~15° sola çevirerek kedi ile kedi kabını ilk kadraja al; koridorun orta bölümüne 1–2 dikkat dağıtıcı eşya yerleştir. |
| 14 (`Yn12_Hediye`) | 4 | 3 | 4 | 5 | 3 | Çamaşır sepetini komodinin dibinden odanın sağ-arka/dolap yakınına taşıyıp saklama kararını anlamlı kıl; kamerayı hafifçe sağa çevir ve hız hedefini ~28–30 sn'ye esnet. |
| 15 (`Yp15_Deliller`) | 2 | 3 | 2 | 2 | 4 | Kamerayı sağa (~40°) çevirip süpürge ile peçeteyi ilk kareye al ve çocuğu kameraya döndür; hız hedefini 23 sn'lik anne sayacıyla tutarlı (~18–20 sn) yapıp salona 2–3 etkileşimli eşya/gizli detay ekle. |
| 16 (`Yp16_Bant`) | 4 | 4 | 5 | 5 | 5 | Koli bandı ve mıknatıs kilidini görsel olarak biraz büyüt; bant sonrası tetiklenen 2. durum metnini kavanozun masada bantlı olduğu duruma da uyumlu hâle getir. |

#### D1 (Seviye 17–24) · Ort: 3,35 (Ok 3,25 / Ak 3,75 / Oda 3,12 / Mer 3,25 / Zor 3,38)

D1 (17–24) paketi; kedi kaydıyla iz sürme (Sv18), akvaryum çizelgesi ve saksı tepkisi (Sv20), anne sayacıyla pasta saklama (Sv23) ve rujlu karşılama finali (Sv24) gibi yaratıcı ve komik senaryolarla güçlü bir hikâye omurgasına sahip. Buna karşın zorluk eğrisi ortada sert kırılıyor: 17–20 arasındaki çok adımlı temponun ardından 21 ve 22. seviyelerde arka arkaya iki tek-durumlu bölümle (1d/2a ve 1d/1a) belirgin bir düşüş yaşanıyor. En yaygın teknik/tasarım pürüzleri açılış kamerasının ana hedefi veya çözüm araçlarını dışarıda/örtülü bırakması (Sv17, Sv20, Sv23), mobilde aşırı küçük tıklama hedefleri (Sv20'de 23–28 px, Sv24'te 4 px interkom) ve Sv23'teki 25 sn anne sayacı–22 sn hız hedefi çelişkisi. Ayrıca Mutfak_D kahvaltı barı + KAM 2 (Sv19), Banyo_C duşakabin/sepet (Sv21) ve ön koridor (Sv22, Sv24) gibi oda bölgeleri atıl bırakılmış; paketin yarısında ve özellikle final Sv24'te gizli çözüm bulunmaması keşif derinliğini sınırlıyor.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 17 (`Sv18`) | 3 | 4 | 4 | 3 | 4 | Kamerayı ~12–15° sola çevirerek orta masayı, rafı ve sağ dolabı ilk kareye birlikte al; gizli çözüm küpüne sihirbaz temalı görsel ipucu ekle veya masanın önüne yaklaştır. |
| 18 (`Yp18_Anahtar`) | 4 | 4 | 4 | 3 | 4 | Anahtar askısını sağ duvarda kapıya biraz yaklaştırarak (z≈0.7) ilk kareye al; kediyle veya terlikle oyalama gibi bir gizli çözüm ekle. |
| 19 (`Sv12`) | 4 | 4 | 2 | 4 | 3 | Elma suyunu veya gizli tencereyi sağdaki kahvaltı barına taşıyarak Mutfak_D şeklini ve KAM 2'yi anlamlı kullan; yeşil deterjan ile elma suyu şişelerinin renk/silüet ayrımını belirginleştir. |
| 20 (`Bolum08`) | 2 | 3 | 3 | 4 | 4 | Başlangıç kamerasını sola (~35°) çevirip akvaryum ile yemi ilk kareye al (veya yemliği akvaryuma daha yakın bir rafa taşı); yemlik bölmeleri ile akvaryum ışığı düğmesinin tıklanabilir boyutunu büyüt. |
| 21 (`Yp21_Camasir`) | 5 | 4 | 3 | 4 | 2 | Sağdaki çamaşır sepetini etkileşimli yapıp kırmızı kazağı ayırma veya 2. bir durum ekleyerek zorluğu Sv21 düzeyine çıkar; çocuğu kapı/sağ-alt köşeye yakın başlatıp yürüyüş rotasını ~2 m'ye uzat. |
| 22 (`Sv21`) | 3 | 4 | 3 | 2 | 2 | Duvardaki ipucu tablosunu kameraya yaklaştırıp büyüt ve kedi terliğini daha seçilir yap; ayakkabı kutusunu orta koridora alıp gizli çözüm ya da 2. bir adım ekleyerek zorluğu Sv22'ye uygun hâle getir. |
| 23 (`Sv23`) | 2 | 3 | 3 | 3 | 4 | KAM 1'i sağa (~15°) çevirip kanepeyi biraz kaydırarak dolap ve elmayı görünür kıl (boş sol duvarı kadrajdan çıkar); hız hedefini 25 sn anne sayacıyla uyumlu olacak şekilde (~28 sn) güncelle. |
| 24 (`Sv24`) | 3 | 4 | 3 | 3 | 4 | İnterkomun görsel boyutunu ve tıklanabilir alanını büyütüp belirginleştir; koridorun ön yarısına bir etkileşim ve paket finaline yakışacak bir gizli çözüm ekle. |

#### D1 (Seviye 25–32) · Ort: 3,40 (Ok 3,12 / Ak 3,75 / Oda 3,38 / Mer 3,25 / Zor 3,50)

D1 (Seviye 25–32) paketi; mutfak adasında hassas doldurma (#29), Ters Gün + anne sayacı gerilimi (#30) ve tüm bahçeyi kullanan 4 adımlı yağmur zinciri finali (#32) ile güçlü zirveler üretiyor. Buna karşın paketin ortasında (#26–#28) üst üste üç tek adımlı/15 sn bölüm ve final öncesi #31'de (eski `Sv20`) belirgin bir zorluk düşüşü yaşanarak tempo dalgalanıyor. En yaygın tasarım sorunu ilk kamera kadrajı: #26'da küvet ve araba, #27'de daldaki top, #28'de rampa, #30'da mavi izler ile havlu ve #31'de hedef ayakkabılar açılış karesinde görünmüyor; ayrıca #25, #27 ve #28'de oda varyantlarının geniş bölümleri boş kalıyor. Son olarak #27, #28, #30 ve final #32'de gizli çözüm bulunmaması (ve #29'daki gizli çözümün kamera altına sıkışması) paketin keşif derinliğini sınırlıyor.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 25 (`Sv26`) | 4 | 4 | 3 | 3 | 4 | `kova`yı ilk kadraja tam girecek şekilde hafifçe sağa al ve çocuk başlangıcını çamur dışına çek; sağ bahçeye 1–2 bahçe oyuncağı/dikkat dağıtıcı ekle. |
| 26 (`Yp26_Kopuk`) | 3 | 3 | 3 | 4 | 3 | Kamera yatay açısını sola (~50°'ye) çevirerek küveti ve `araba` sepetini ilk kareye al; `baloncukHalkasi`nı ön plandan daha keşfedilebilir bir noktaya, `yumak`ı klozet önündeki açık zemine taşı. |
| 27 (`Yp27_Hortum`) | 2 | 3 | 2 | 2 | 3 | Kamerayı biraz yukarı (~38° aşağı eğime) kaldırarak daldaki `top`u ilk kareye al; `hortum`u çocuğun arkasından sol-orta çime çekip dekoratif hortumdan görsel olarak ayrıştır. |
| 28 (`Yn28_Ucurtma`) | 3 | 4 | 3 | 3 | 3 | Kamera yatay açısını sola (~48°'ye) çevirerek kitaplık üstündeki `rampa`yı ilk kareye al ve `top`u daha görünür büyüt; hız hedefini 18–20 sn'ye çekip sol alana ek bir etkileşim/gizli çözüm yerleştir. |
| 29 (`Yp29_Sebil`) | 4 | 5 | 4 | 3 | 4 | `bardak`ı biraz büyüt veya adaya yaklaştırarak tutmayı kolaylaştır; gizli çözümün fark edilebilmesi için `kedi` ve `kediKabi`nı kamera altından çıkarıp görünür sol-orta zemine taşı. |
| 30 (`Yn30_Izler`) | 3 | 4 | 4 | 4 | 5 | Başlangıç kamera yatay açısını sağa (~38°'ye) çevirerek halıdaki mavi izleri (`izYeri`) ve `havlu`yu ilk bakışta görünür yap; `havlu`yu biraz büyüt veya daha erişilebilir bir yüzeye al. |
| 31 (`Sv20`) | 2 | 4 | 3 | 4 | 2 | `ayakkabilar`ı kameranın engelsiz görebileceği bir konuma taşıyıp `suKabi`nı büyüt; Seviye 31 temposuna uyması için `saksi`ya ulaşmadan önce ikinci bir adım (ör. kapalı dolap/engel açma) ekle. |
| 32 (`Sv32`) | 4 | 3 | 5 | 3 | 4 | `yumak`ı banktan kapı tarafına (ör. çit dibine/orta bahçeye) yaklaştırarak `evIci` ile aynı kadrajda sürüklenebilir kıl; finale yakışan bir gizli çözüm (ör. yağmurluk/şemsiye veya kova etkileşimi) ekle. |

#### D1 (Seviye 33–40) · Ort: 3,47 (Ok 2,88 / Ak 3,38 / Oda 3,62 / Mer 3,88 / Zor 3,62)

Dünya 1'in kızılötesi gece kuşağı olan 33–40 paketi, özellikle #36 (uyuyan baba), #38 (banyo tesisatı) ve #40 (Büyük Final) ile yaratıcı bulmacalar, çoklu çözümler ve güçlü gizli bitişler sunuyor. Buna karşın pakette iki belirgin yapısal sorun öne çıkıyor: başlangıç kamera kadrajlarının #35, #37 ve #40'ta ana hedefleri tamamen dışarıda bırakması (üstelik #37'de süt ile çocuğun 33° yatay FOV'a sığmaması) ve #34 (14 px), #39 (30 px), #40 (32–37 px) gibi bölümlerde mobil için aşırı küçük etkileşim hedefleri. Ayrıca zorluk eğrisi #33, #35 ve özellikle #36'dan hemen sonra gelen tek adımlı #37'de fazla aşağı düşüyor ve #33 ile #37'de gizli bitiş ödülü eksik kalıyor. Başlangıç kamera açılarının düzeltilmesi, uzak/küçük hedeflerin büyütülmesi ve #33/#35/#37'nin birer adım veya gizli çözümle beslenmesi paketi baştan sona kusursuz bir final kuşağına dönüştürecektir.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 33 (`Sv33`) | 4 | 3 | 3 | 2 | 3 | Oyuncak sepetini ilk kadraja tam girecek şekilde hafif sola-öne çekip çocuğu sol-öne (daha uzağa) başlat; cumbalı sedire veya komodine gizli bir uyku oyuncağı ekle. |
| 34 (`Sv38`) | 3 | 3 | 4 | 4 | 4 | Akvaryumu ilk kadraja tam girecek şekilde sağa kaydırıp ışık düğmesinin etkileşim boyutunu büyüt (14 px çok küçük); 15 sn hız hedefini geri dönüş rotasına uygun (~25–30 sn) artır. |
| 35 (`Sv34`) | 2 | 3 | 3 | 4 | 2 | Kamerayı ~45° yataya çekerek kapı, çocuk ve yatağı aynı ilk kadraja al; fenerin ucunu yastık altından hafifçe görünür yapıp ek bir ön adım ekleyerek 35. seviye derinliğini artır. |
| 36 (`Yp36_Baba`) | 4 | 4 | 5 | 5 | 5 | Ördeği hafifçe büyüt veya gece görüşü kontrastını artır; ikinci oyuncak için sağdaki dolabın da alternatif saklama yeri olduğunu görsel olarak biraz daha belirginleştir. |
| 37 (`Yp37_Sut`) | 2 | 2 | 3 | 3 | 2 | Kamerayı ~35° yataya çevirip sütü adanın sol kenarına çekerek çocuk ve sütü aynı kadraja sığdır; alternatif çözümlerden birini (ışık kapatma/kupa) gizli bitiş yapıp sütü hazırlamaya yönelik bir ön adım ekle. |
| 38 (`Yp38_Gece`) | 4 | 5 | 5 | 5 | 4 | Klozet vanasını ilk kadrajda kesilmeyecek biçimde hafifçe öne-sola al (veya kamerayı ~5° sağa döndür); Adım 1–2 için kısa ipucu metinlerini ekle. |
| 39 (`Sv39`) | 2 | 3 | 3 | 3 | 4 | Konsolu koridorun ortasına doğru (z≈0.3–0.6 m) çekerek pilin boyutunu büyüt ve boş orta alanı doldur; terlikler dışında etkileşimli bir dikkat dağıtıcı/tuzak nesnesi ekle. |
| 40 (`Yp40_Final`) | 2 | 4 | 3 | 5 | 5 | Kamerayı başlangıçta ~35–40° yataya çekerek kurabiye, pencere, kule ve çocuğu aynı ilk kadraja al; arka-sol yığılmayı dağıtmak için pili veya kuleyi yan duvara/komodine taşıyıp gece lambası ile pili büyüt. |

### Dünya 2 — Büyük Kaçış (Seviye 41–80)

#### D2 (Seviye 41–48) · Ort: 3,48 (Ok 3,12 / Ak 3,50 / Oda 3,75 / Mer 3,12 / Zor 3,88)

D2 (Seviye 41–48) paketi yeni odaları (Ebeveyn Odası, Balkon, Çatı/Garaj, Ada Mutfak) ve pompa, makas, fermuar, KAM 2, vidalı robot, koku bulutu gibi yaratıcı mekanikleri tanıtarak 48. seviyedeki çoklu-plan finaliyle güzel bir bütünlük kuruyor. En güçlü yanları sezgisel neden-sonuç ilişkileri, komik kaza tasarımları (köpük dağı, soğan hapşırığı, minder patlaması) ve Sv44, Sv46 ile Sv48'deki katmanlı bulmaca kurgusu. Buna karşın paket genelinde üç belirgin sorun öne çıkıyor: (1) ilk adım ya da yeni mekanik nesnelerinin ilk kare dışında kalması (Sv41, Sv42, Sv44, Sv47) ve pil/elma/anahtar gibi küçük eşyaların 31–46 px'te mobilde okunmasının zorlaşması, (2) hiçbir bölümde bedelli çözüm bulunmaması ve dikkat dağıtıcı sayısının çoğunlukla 0–1'de kalması (özellikle Sv45'te ilk karedeki gizli ayı ve Sv48'de tekrarlanan gözlük), (3) Sv42, Sv45 ve final öncesi Sv47'de tek adımlı yapıların zorluk eğrisinde ani düşüş-çıkış yaratması.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 41 (`D2_41_SismeYatak`) | 3 | 4 | 4 | 4 | 5 | Pompayı minderin soluna (ilk kareye) çek; parfüm şişesini hafif büyütüp alt-sağ köşeye küçük bir dekor/oyuncak ekle. |
| 42 (`D2_42_BalkonSepeti`) | 3 | 3 | 4 | 3 | 2 | Makası masaya daha yakın ve ilk kareye girecek bir kenara al; çocuğun yürüyüşünü uzatacak veya kurdele öncesi kilit/engel ekleyecek ikinci bir adım ekle. |
| 43 (`D2_43_TatilValizi`) | 4 | 4 | 3 | 3 | 4 | Yastığı çocuğun yürüme hattından kenara çekip komodindeki anahtarı (46 px) büyüt; gözlüğü yerden kaldırıp gardırop/raf üzerine koyarak alt-sağ bölgeye 1–2 tatil eşyası ekle. |
| 44 (`D2_44_KilerRuzgar`) | 2 | 3 | 4 | 3 | 5 | Kamera eğimini 56°'den ~40°'ye kaldırıp vana ile rüzgâr çanını ilk kareye al; saç kurutma makinesini çocuğun ayağından kaldırıp sol dolap üstüne koy ve 1–2 kiler dikkat dağıtıcısı ekle. |
| 45 (`D2_45_BalkonZili`) | 4 | 5 | 3 | 2 | 3 | Gizli çözüm ayıyı ilk kareden çıkarıp salonda kadraj dışına veya KAM 2'ye taşı; salona 2 dikkat dağıtıcı ve yan balkona basit mobilya ekleyip KAM 2'ye yönlendiren görsel ipucu ver. |
| 46 (`D2_46_VidaliRobot`) | 3 | 4 | 3 | 4 | 5 | Tezgâhtaki pili (31 px) belirgin biçimde büyütüp parlak renklendir; çocuğun başlangıcını arka-sağ köşeden biraz öne çekip odanın boş alt yarısına çatı kutuları/eşyaları ekle. |
| 47 (`D2_47_KurabiyeKoku`) | 3 | 2 | 4 | 3 | 3 | Vantilatörü mutfak adasının hemen önüne veya sola yaklaştırıp ilk karede görünür kıl (sürükleme mesafesini kısalt); elmayı (32 px) büyütüp final öncesi akışı güçlendirecek ikinci bir adım (ör. vantilatörü açma) ekle. |
| 48 (`D2_48_MakyajFinal`) | 3 | 3 | 5 | 3 | 4 | Pili (34 px) büyütüp gardırop yanındaki bir rafa/daha yakın yüzeye taşı ve pompayı çocuğun görüş hattından hafif sola çek; Sv43'ten tekrarlanan gözlük yerine özgün bir gizli çözüm ile 1–2 dikkat dağıtıcı veya bedelli yol ekle. |

#### D2 (Seviye 49–56) · Ort: 3,80 (Ok 3,38 / Ak 3,88 / Oda 3,88 / Mer 4,00 / Zor 3,88)

D2 (Seviye 49–56) paketi; yeni mekanikleri (51 buharlı ayna, 52 dolaşık kablo/priz) Bonus (50), Ters Gün (53), KAM 2 (54) ve Anne Panik (55) çeşitliliğiyle örüp 56 Atölye Finali'nde 49+51+52 mekaniklerini tek zincirde başarıyla sentezliyor. Paketin en güçlü yönü, 51 (tam ayna silme), 54 (kavanozu koli bandıyla bantlama ve soğan tuzağı) ve 55 (Kaptan Kedi) gibi son derece yaratıcı gizli çözümler ile komik kaza çeşitliliği. En belirgin tasarım kusuru ise kritik oyuncu adımlarının başlangıç kamera kadrajı dışında kalmasıdır (49'da pompa, 52'de yeni mekanik priz, 53'te bardak, 55'te süpürge/peçete/kırıntılar). Ayrıca 54 (tek adımlı kolay KAM 2) ile 55 (20 sn Anne sayacında 3 paralel mini-oyun) arasındaki keskin zorluk sıçraması ve 55'teki 20 sn / 50 sn süre çelişkisi giderildiğinde paket çok daha dengeli akacaktır.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 49 (`D2_49_SismeHavuz`) | 3 | 4 | 3 | 4 | 5 | `pompa`yı ilk kamera kadrajına girecek şekilde havuzun sağına yaklaştır; sağ öndeki çıplak zemine küçük bir balkon taburesi/havlusu ekleyip `gozluk` ve `ordek`i görsel bağlama oturt. |
| 50 (`D2_50_CatiBonus`) | 5 | 5 | 4 | 3 | 4 | Kadraj dışındaki işlevsiz `tezgahCekmece` etkileşimini kaldır; 50. bölüm bonusu için yakalanmaması gereken 1 şaşırtıcı eşya veya gizli bonus eşyası ekle. |
| 51 (`D2_51_BuharliAyna`) | 4 | 4 | 4 | 5 | 5 | `buharliAyna`yı 10 cm aşağı al (veya kamerayı hafif yukarı eğ) ve makine üstüne köpük bombası görseli ekle; `ordek`i çocuğun arkasından sağ ön sepet yakınına taşı. |
| 52 (`D2_52_DolasikKablo`) | 2 | 3 | 4 | 4 | 3 | `priz`i radyo duvarına yaklaştırıp (veya kamerayı sola çevirerek) ilk kadraja al ve görsel ölçeğini büyüt; `kumanda`yı sehpa üstünden alıp `tvCekmece` veya kanepe kenarına taşı. |
| 53 (`D2_53_BalkonCicek`) | 3 | 4 | 4 | 3 | 4 | `bardak`ı sol arka köşeden alıp masanın kenarına/kadraj içine taşı ve `muslukYuvasi`nı sebilin kameraya bakan yüzüne çevir; balkona 1–2 tematik dikkat dağıtıcı ekle. |
| 54 (`D2_54_KilerRecel`) | 4 | 5 | 3 | 5 | 3 | Kilerdeki `kurabiyeTepsi` ve `sogan`ı çıplak yerden alıp bir kiler tezgâhına/rafına yerleştir ve mutfak kadrajında `recel`i köşeden içeri çek; kilerde vantilatörü açma veya kapak açma gibi 1 kısa ara adım ekle. |
| 55 (`D2_55_RecelPanik`) | 2 | 2 | 4 | 5 | 2 | Kamerayı ~38° sağa çevirip `pecete`, kırıntılar ve `supurge`yi ilk kadraja al (çocuğu da odaya döndür); Anne sayacını 32–35 sn bandına çıkarıp hız hedefini buna göre hizala. |
| 56 (`D2_56_AtolyeFinal`) | 4 | 4 | 5 | 3 | 5 | `boyaKutusu`nun görünür boyutunu büyüt ve 2. adımda tozlu camla çocuğun dikkati arasına görsel ipucu ekle; `araba` yerine atölye temalı daha yaratıcı bir gizli çözüm veya 1–2 ek dikkat dağıtıcı ekle. |

#### D2 (Seviye 57–64) · Ort: 3,60 (Ok 3,12 / Ak 3,88 / Oda 3,50 / Mer 3,50 / Zor 4,00)

D2 (Seviye 57–64) paketi hafif bir açılışın (#57–58) ve taze kara tahta yeni mekaniğinin (#59) ardından priz+geri sarma (#60), süpürge+lavanta (#61), üç yollu Bonus (#62), çapraz odalı KAM 2 bulmacası (#63) ve mekanikleri harmanlayan fırtına finaliyle (#64) tatmin edici bir zorluk eğrisi çiziyor. Paketteki en belirgin tasarım sorunu başlangıç kamera kadrajı: #57 dışındaki neredeyse tüm bölümlerde ilk adım aracı ya da çocuğun ilk hedefi ilk karenin dışında bırakılmış (özellikle #62 ve #63'te okunabilirliği ciddi zedeliyor). Ayrıca Balkon odasının 8 bölümde üç kez tekrarlanması (#58, #62, #64) ve #63'teki KAM 2 yan odasının yataksız/boş bırakılması mekân çeşitliliğini zayıflatırken, #60 ve #63'e gizli çözüm eklenmesi paketin keşif değerini belirgin biçimde yükseltecektir.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 57 (`D2_57_KapiBalon`) | 5 | 4 | 3 | 3 | 3 | Çantayı yerden alıp küçük bir tabureye koy ve alt koridora ufak bir eşya ekle; 2. adıma yanlış hamle/kaza riski ekle. |
| 58 (`D2_58_BisikletPompa`) | 3 | 4 | 3 | 3 | 3 | Pompayı biraz sola-ileri çekip ilk kareye al; sol-üstteki boş alana etkileşimli bir dikkat dağıtıcı ekle. |
| 59 (`D2_59_HazineOku`) | 3 | 4 | 4 | 4 | 4 | Kamerayı biraz sola-aşağı çevirerek veya dolabı yaklaştırarak ilk hedefi ilk kareye al; perdeyi kara tahtanın sol kenarından biraz uzaklaştır. |
| 60 (`D2_60_UtuFisi`) | 4 | 4 | 4 | 3 | 5 | Kamerayı hafif sola alarak ütü masasını tam kadraja sok ve prizi biraz büyüt; sağdaki kiler nişine gizli çözüm eşyası veya ek saklama noktası yerleştir. |
| 61 (`D2_61_SimSupurge`) | 3 | 4 | 4 | 4 | 4 | Robot süpürgeyi biraz sola-yukarı çekip ilk kareye yaklaştır; lavanta kesesi ve vantilatör yuvasını büyütüp vantilatörün ön tarafına al. |
| 62 (`D2_62_BalkonBonus`) | 2 | 3 | 4 | 4 | 4 | Saç kurutma makinesini masanın yakınına ve pompayı orta-alta çekerek en az iki aracı ilk karede görünür yap; havuzu biraz sağa kaydırıp masa-havuz arasındaki geçişi aç. |
| 63 (`D2_63_DusAlarm`) | 2 | 4 | 2 | 3 | 4 | KAM 1 kamera eğimini azaltıp (~38°–42°) buharlı aynanın alt kısmını ilk kareye al; KAM 2 yan odasına yatak/dekor ve küçük bir gizli çözüm ekle. |
| 64 (`D2_64_FirtinaFinal`) | 3 | 4 | 4 | 4 | 5 | Kamerayı ~15° sola (~50° yatay) çevirerek ilk hedef çarşafı ilk kareye al; kamp çadırını biraz küçültüp sola-öne yaslayarak orta geçiş koridorunu rahatlat. |

#### D2 (Seviye 65–72) · Ort: 3,60 (Ok 3,50 / Ak 3,75 / Oda 3,38 / Mer 3,38 / Zor 4,00)

D2 (Seviye 65–72) paketi, özellikle Sv66 (kedi kaydı ve dedektiflik), Sv70 (Ters Gün ve bant tuzağı) ile Sv72 (3 mekanikli, 3 kazalı Hazine Finali) sayesinde yaratıcı kurgu ve mekanik çeşitliliği açısından güçlü bir omurga sunuyor. Buna karşın pakette üç belirgin tasarım teması öne çıkıyor: (1) Sv65, Sv68, Sv69 ve Sv72'de ilk veya ikinci ana adım eşyalarının ilk kamera karesi dışında kalması gereksiz pan sürtünmesi yaratıyor; (2) finalin hemen öncesindeki Sv71'in KAM 2'de tek dokunuşla biten 1 adımlı yapısı (ve Sv67'nin tek sabit hedefli 2 adımı) zorluk eğrisinde sert düşüşler oluşturuyor; (3) Bahce_C havuzu (Sv67), Mutfak_D kahvaltı barı (Sv69) ve Koridor_B merdiveni ile boş KAM 2 odası (Sv71) gibi özel oda şekilleri oynanışa yeterince katılmamış, sürüklenir dikkat dağıtıcı ve bedelli çözüm çeşitliliği sınırlı kalmış.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 65 (`D2_65_LavantaParfum`) | 3 | 4 | 3 | 3 | 4 | Çocuğu merkeze yaklaştırıp kamera yatay açısını ~50°'ye çekerek lavantayı ilk kareye al; yatak/komodin tarafına 1-2 sürüklenir dikkat dağıtıcı ekle. |
| 66 (`D2_66_CatiGramofon`) | 4 | 4 | 5 | 5 | 5 | Kamera yatay açısını ~38°'ye çekerek oyuncak sandığını ve aynanın tamamını ilk kareye al; çizme ile sandık arası çapraz sürükleme mesafesini kısalt. |
| 67 (`D2_67_GarajYikama`) | 4 | 3 | 3 | 3 | 3 | Çocuğu çamur birikintisinin kenarına al ve kamyonu hortum ucundan ~0.6 m ayır; mini havuz/kulübe tarafına ek bir dikkat dağıtıcı veya ikinci hazırlık adımı ekle. |
| 68 (`D2_68_VantilatorFis`) | 3 | 4 | 3 | 3 | 4 | Tornavidayı ilk kareye girecek biçimde koltuk-sehpa arasına çekip priz kablosunu belirginleştir; salona 2-3 sürüklenir dikkat dağıtıcı ekle. |
| 69 (`D2_69_FindikEzmesi`) | 3 | 3 | 3 | 3 | 4 | Sepeti kahvaltı barı yanına taşıyıp çocuğun tezgâha düz yolunu aç ve elmayı büyütüp bar üstüne koy; vanayı ilk kareye yaklaştırıp hız hedefini ~42 sn yap. |
| 70 (`D2_70_TamirHediye`) | 5 | 5 | 4 | 4 | 5 | Çatı/garajın boş yan şeritlerine 1-2 tematik dikkat dağıtıcı ekle; gizli gözlük çözümüne küçük bir görsel ipucu bağlantısı güçlendir. |
| 71 (`D2_71_CatiMerdiven`) | 3 | 3 | 2 | 2 | 2 | KAM 2 çatı odasına 2. bir adım ekle (ör. boya kovasını çekip kapağı sürgüle) ve tabureyi merdiven önüne taşı; yumağı çocuğun önünden konsol yakınına gizle. |
| 72 (`D2_72_HazineFinal`) | 3 | 4 | 4 | 4 | 5 | Kamera açısını ~38°'ye çekerek tahtanın tamamını, prizi ve boya dolabını ilk kareye al; gizli topu hazine temasına uygun özgün bir eşyayla değiştir. |

#### D2 (Seviye 73–80) · Ort: 3,52 (Ok 3,25 / Ak 3,75 / Oda 3,25 / Mer 3,75 / Zor 3,62)

D2 Gece paketi (73–80), uyuyan baba gürültü gerilimi, elektrik kesintisi, anne sayacı, KAM 2 ve kedi kaydı mekaniklerini gece temasında harmanlayıp 80. seviyedeki çok katmanlı Dünya 2 finaline güçlü biçimde ulaşıyor; Sv73, Sv76'nın Kaptan Kedi kurgusu, Sv79 ve Sv80 paketin öne çıkan bölümleri. En belirgin yapısal sorun, dört bölümde (Sv74, Sv75, Sv76, Sv78) ilk kamera açısının temel adım eşyalarını kadraj dışında bırakması; özellikle Sv75 ve Sv78'de ilk karede hiçbir çözüm nesnesi görünmüyor. İkinci tema ise zorluk ve oda yoğunluğundaki dalgalanma: Sv74 ve gizli çözümü olmayan, KAM 2 yan odası etkileşimsiz kalan Sv78 paketin temposunu keskin biçimde düşürüyor. İlk kamera açılarının düzeltilmesi, boş kalan oda varyantlarının/yan odaların (Mutfak_C nişi, Banyo_B küveti, Balkon, KAM 2) değerlendirilmesi ve erken karede fazla açık duran gizli eşyaların (Sv73, Sv74, Sv77) dengelenmesi paketi çok daha tutarlı hâle getirecektir.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 73 (`D2_73_GeceEbeveyn`) | 4 | 4 | 4 | 4 | 4 | Valizi ilk kareye yaklaşacak şekilde hafif sola/öne al; gizli müzik kutusunu 1. durum yerine 2. veya 3. durumda açılır yap. |
| 74 (`D2_74_YildizBalkon`) | 3 | 4 | 3 | 3 | 2 | Feneri ilk karede görünecek şekilde öne-sağa yaklaştır; ay yastığını ilk kadraj dışına alıp balkona çevre eşyası ile bir yanlış hamle/ek adım ekle. |
| 75 (`D2_75_TarcinSutu`) | 2 | 4 | 3 | 4 | 4 | Kamera yatay açısını ~11°'den ~38°'ye çevirip masa, termos ve kupayı ilk kareye al; kupayı yerden kaldırıp Mutfak_C kiler nişine veya tezgâha koy. |
| 76 (`D2_76_GeceMisir`) | 3 | 3 | 4 | 5 | 4 | Kamera yatay açısını ~20°'den ~40°'ye çevirip süpürge, örtü ve TV'yi ilk kareye sok; çocuğu TV'ye döndür ve hız hedefini 22 sn anne sayacıyla uyumlu hâle getir. |
| 77 (`D2_77_GeceCamasir`) | 4 | 4 | 3 | 4 | 4 | Gizli terliği çocuğun önünden alıp çamaşır sepeti yanına/kenara çek; KAM 2 yan odasına etkileşimli bir detay ekleyip kiler/banyo metin uyumsuzluğunu gider. |
| 78 (`D2_78_GeceBuhar`) | 2 | 3 | 2 | 2 | 2 | Kamera yatay açısını 63°'den ~25°'ye çevirip ayna, macun ve fırçayı ilk kareye al; gizli çözüm ve KAM 2'de uyuyan babayla bağlantılı bir etkileşim ekleyip fırçayı lavabo üstüne taşı. |
| 79 (`D2_79_KaranlikCati`) | 4 | 4 | 3 | 4 | 4 | Tornavidayı boş zemin yerine çalışma tezgâhının üstüne, kar küresini de bir kutu/raf kenarına yerleştir; kablo ipucunu belirginleştirip 'tırmanıyor' metnini yerdeki prize uyarla. |
| 80 (`D2_80_BuyukFinal`) | 4 | 4 | 4 | 4 | 5 | Lavanta kesesini (50 px) büyütüp komodinde daha seçilir yap; yatak/halı altında örtülü 38 px gizli pile görsel bir ipucu (aralanmış halı ucu veya saat parıltısı) ekle. |

### Dünya 3 — Kumsal Firarı (Seviye 81–120)

#### D3 (Seviye 81–88) · Ort: 3,38 (Ok 3,00 / Ak 3,62 / Oda 3,50 / Mer 3,00 / Zor 3,75)

Dünya 3'ün açılış paketi yazlık ev, veranda ve plaj atmosferiyle taze mekanikler (su kaldırma, metal dedektörü, radyo frekansı, denge kulesi, güneş aynası) sunuyor; özellikle Seviye 82'nin temiz akışı, Seviye 83'ün güçlü mekân kullanımı, Seviye 84'ün gizli frekans fikri ve Seviye 88'in üç mekaniği birleştiren final kurgusu öne çıkıyor. Ancak paketin en belirgin üç zayıflığı şunlar: (1) 8 bölümün 6'sında (#81, #83, #84, #86, #87, #88) ana hedef veya ilk adım başlangıç kamerasının dışında kalıyor (hatta #81 ve #86'da gizli eşya ana bulmacadan daha görünür). (2) 8 bölümde 5 yeni mekanik tanıtılıp 3'ünün (#84, #85, #87) tek adımlık 15 sn bölümlere düşmesi — özellikle sıfır kaza riskli #87'nin hemen ardından 6 adımlık #88 Final'in gelmesi — zorluk eğrisini dalgalandırıyor. (3) Paketin ikinci yarısında (#85–88) serbest dikkat dağıtıcıların tükenmesi ve aynı güneş şapkası gizli çözümünün 3 kez (#82, #86, #88) tekrarlanması keşif merakını zayıflatıyor.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 81 (`D3_81_TipaAnahtar`) | 2 | 3 | 3 | 3 | 4 | Kamerayı ~25° sola ve biraz yukarı çevirip kova ile musluğu ilk kareye al; gizli tekneyi lavabo dolabına veya sağ nişteki rafa sakla. |
| 82 (`D3_82_LimonataTezgah`) | 4 | 5 | 4 | 4 | 5 | Bardağı biraz büyütüp musluk yuvasını kameraya bakan ön yüze al; hamak tarafına 1 dikkat dağıtıcı eşya ekle. |
| 83 (`D3_83_KumdakiDuduk`) | 3 | 4 | 5 | 4 | 4 | Metal dedektörünü çocuğun biraz sağ-önüne çekip ilk kareye al; hedef saksıyı yanındaki ikinci saksıdan belirgin renk veya boyutla ayır. |
| 84 (`D3_84_BuyukanneRadyo`) | 3 | 4 | 3 | 4 | 4 | Kamera yatay açısını ~20° sola çekip radyoyu ilk kareye al (veya radyoyu sağ-arka görünür tezgâha taşı); hız hedefini 18–20 sn bandına gevşet. |
| 85 (`D3_85_FincanKulesi`) | 4 | 4 | 2 | 2 | 3 | Gizli yastığı koltuk kolçağının arkasından çıkarıp görünen ön kenara veya yan sehpaya al; salona 2–3 tematik dikkat dağıtıcı (çaydanlık, pasta tabağı, vitrin kapağı) ekle. |
| 86 (`D3_86_RanzaYelkenli`) | 2 | 3 | 4 | 2 | 4 | Kamera yatay açısını ~35° civarına çekip ranza/maket ve plaj çantasını ilk kareye al; açıkta duran güneş şapkası yerine odaya özgü saklı bir gizli eşya ve 1–2 dikkat dağıtıcı ekle. |
| 87 (`D3_87_GunesAynasi`) | 3 | 3 | 3 | 2 | 2 | Kamera yatay açısını ~35° sola çekip ayna ile kediyi ilk kareye al ve gizli topu (44 px) büyüt; 88 Final öncesi geçişi güçlendirmek için bir ön adım (ör. perdeyi açma) ve 1–2 dikkat dağıtıcı ekle. |
| 88 (`D3_88_IlkGunFinal`) | 3 | 3 | 4 | 3 | 4 | Tıpayı ilk kareye yaklaştırıp kova/kilit ölçeğini biraz büyüt ve radyo masasını hafif sola çekerek hamak kenarını aç; güneş şapkası yerine finale özel bir gizli çözüm (ör. gizli radyo frekansı) kullan. |

#### D3 (Seviye 89–96) · Ort: 3,67 (Ok 3,12 / Ak 3,25 / Oda 4,12 / Mer 3,75 / Zor 4,12)

D3 (89–96) paketi ritim açısından çok iyi kurulmuş: 88. final sonrası su kaldırma molası (#89) ve refleks bonusuyla (#90) açılıp yeni kumbara labirentini (#91) temiz biçimde öğretiyor, ardından dedektör (#92), çift odalı koku (#93), Ters Gün (#94) ve panik bölümüyle (#95) tırmanıp üç mekanikli güçlü bir Çay Saati Finaliyle (#96) kapanıyor. İkinci yarıda (#93–#96) oda şekillerinin kullanımı, yaratıcı gizli çözümler (Kaptan Kedi, minder+pompa, çift gizli final) ve komik kazalar belirgin biçimde parlıyor. En belirgin üç iyileştirme alanı: #90 ve #95 başta olmak üzere kritik araçların ilk kamera kadrajı dışında kalması, #94'teki 10,5 m'lik sıkışık rota ile #92/#93'teki sürükleme-hareket aksaklıkları ve ilk yarıdaki (#89–#92) sınırlı dikkat dağıtıcı çeşitliliği ile birkaç görsel-anlatı uyumsuzluğu (#93 fincan kulesi/börek tepsisi, #92 benzer kutular).

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 89 (`D3_89_DarBoruYildiz`) | 3 | 4 | 4 | 3 | 4 | Tıpayı çocuğun baş hizasından ayırıp ön-sağ kuma al ve çocuğun ayağındaki süs deniz yıldızını kaldır; sağ tarafa 1–2 etkileşimli plaj dikkat dağıtıcısı ekle. |
| 90 (`D3_90_MeyveBonus`) | 2 | 3 | 3 | 2 | 4 | Kamerayı ~10° aşağı ve sağa çevirerek sepeti ilk kareye tam oturt; fırlatılacak elma ve reçeli başlangıçta hamak hizasında topla. |
| 91 (`D3_91_KumbaraLabirent`) | 4 | 4 | 4 | 3 | 5 | Kapı kilidini ranza direğinin hizasından kurtarıp ilk kadrajdan/panla daha rahat seçilecek şekilde büyüt; çocuk odasına 1–2 serbest oyuncak dikkat dağıtıcı ekle. |
| 92 (`D3_92_DortHediye`) | 3 | 3 | 4 | 3 | 4 | Oyuncak sandığını hafif ortaya çekerek kutu3→sandikKilit sürükleme açısını daralt ve hediye kutularını görsel olarak sandıktan ayrıştır; gizli müzik kutusunu kanepenin ortası yerine keşif gerektiren bir köşeye al. |
| 93 (`D3_93_BorekVeranda`) | 3 | 3 | 4 | 4 | 4 | 3. durum hedefini masa yerine veranda yönündeki pencere/kapı önüne taşıyıp çocuk başlangıcını biraz geri çek; tepsiye fincan kulesi yerine gerçek börek tepsisi modeli koy. |
| 94 (`D3_94_KumKalesi`) | 4 | 2 | 4 | 5 | 4 | Hortum ve dedektörü kum havuzunun kenarından açıp çocuğun başlangıcını hafif öne/sağa alarak 10,5 m'lik dolaşmayı ~3–4 m doğrudan rotaya indir; kum havuzundaki dekoratif kırmızı kalıbı kaldırıp kovayı kadraj kenarına yaklaştır. |
| 95 (`D3_95_HamurPanik`) | 2 | 3 | 5 | 5 | 3 | Kamera yatay açısını ~35–40° sağa çevirip peçete, hamur kırıntıları ve süpürgeyi ilk kareye yaklaştır; büyükanne sayacını 25–28 sn'ye çıkarıp çocuğu kameraya dönük başlat. |
| 96 (`D3_96_CaySaatiFinal`) | 4 | 4 | 5 | 5 | 5 | Kamerayı 3–5° sola çevirerek aynayı sol kenar kırpılmasından kurtar; yumak sepetini biraz ön-merkeze kaydırarak 2→3. durum arasına kısa bir yürüyüş payı bırak. |

#### D3 (Seviye 97–104) · Ort: 3,78 (Ok 3,25 / Ak 4,00 / Oda 3,75 / Mer 3,62 / Zor 4,25)

D3 (Seviye 97–104) paketi, gölge tiyatrosu girişiyle (#97) sakin başlayıp finalde (#104) ayna, su kaldırma ve dedektör mekaniklerini tek avluda birleştiren sağlam bir zorluk eğrisi kuruyor; özellikle #102, #103 ve #104 mekanik çeşitlilik ve alan kullanımıyla öne çıkıyor. Paket genelindeki en belirgin iki tasarım sürtünmesi, birden fazla bölümde (#97, #98, #100, #101, #103) ilk adım eşyalarının başlangıç kadrajının dışında kalması ve gizli çözüm eşyalarının (#97 dinozor, #98/#101 ördek, #104 şapka) ilk karede çocuğun hemen yanında açıkta durarak ana bulmacayı erken atlatma riski oluşturmasıdır. Ayrıca #99 (boş salon, örtülü yumak/kedi), #100 (boş KAM 2 yan oda) ve #98/#99/#101'de tekrar eden ördek gizli çözümü ufak dokunuşlarla belirgin biçimde güçlendirilebilir.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 97 (`D3_97_TavsanGolge`) | 3 | 4 | 3 | 4 | 4 | tavsan ile dinozor'un yerlerini değiştir (tavsan ilk karede, gizli dinozor kenarda olsun); balina'yı ranza direğinin arkasından görünür bir noktaya çek |
| 98 (`D3_98_PlajCantasi`) | 3 | 4 | 4 | 4 | 4 | cizme'yi biraz ileri (+z) çekip kapiKilidi ve anahtarın görsel/dokunma boyutunu büyüt; gizli ordek'i koridor ortasından ayakkabiKutusu veya konsol yakınına sakla |
| 99 (`D3_99_SallananFanus`) | 3 | 3 | 2 | 2 | 3 | yumak'ı çocuğun yürüme çizgisinden biraz sola çek ve kedi'yi sehpanın üstünde/kenarında görünür kıl; boş sağ tarafa 2 dikkat dağıtıcı ekleyip gizli ordek'i bunların arasına gizle |
| 100 (`D3_100_TelsizYuz`) | 3 | 4 | 3 | 4 | 4 | KAM 1 başlangıç açısını hafifçe genişletip/çevirip hortum ve çiçek saksılarını ilk kareye yaklaştır; KAM 2 yan odaya (mutfak) mutfak detayı/büyükanne figürü ve 1–2 dikkat dağıtıcı ekle |
| 101 (`D3_101_YuzenKilit`) | 3 | 4 | 4 | 3 | 4 | Başlangıç kamerasını sola (~25–30° yatay, ~40° aşağı) çevirerek kilit ve buharliAyna'yı ilk kareye al; gizli ordek'i açık zeminden lavaboDolabi veya çekmece içine sakla |
| 102 (`D3_102_SismeKablo`) | 4 | 5 | 4 | 4 | 5 | priz'i biraz öne (-z) çekerek dokunmayı kolaylaştır; boş alt-sağ kuma 1–2 plaj dikkat dağıtıcısı ekleyip gizli gozluk'ü şemsiye gölgesine biraz daha gizle |
| 103 (`D3_103_YastikDedektor`) | 3 | 4 | 5 | 4 | 5 | dedektor'ü kameranın hemen altından ileri-sağa (halı kenarına, ilk kareye) taşı; kutu1'i çocuğun önünden biraz sola çekerek başlangıç yürüyüşünü aç |
| 104 (`D3_104_AvluFinal`) | 4 | 4 | 5 | 4 | 5 | gizli gunesSapkasi'nı başlangıç noktasından uzaklaştırıp şemsiye veya tepe1 yakınına al; 4. durumdaki 'duvara resim' hedefini sus yerine arka duvara yakın bir noktaya bağla |

#### D3 (Seviye 105–112) · Ort: 3,83 (Ok 3,25 / Ak 3,88 / Oda 3,62 / Mer 3,88 / Zor 4,50)

D3 (Seviye 105–112) paketi, gece bölümleri öncesi son gündüz bloğu olarak mekanik çeşitliliği çok yüksek bir akış sunuyor; özellikle #107 (Veranda), #108 (KAM 2) ve #110–#112 final üçlemesi güçlü ritim, gerilim ve oda kullanımıyla öne çıkıyor. Paketteki en belirgin yapısal sorun, 8 bölümün yarısında (#106, #110, #111, #112) kamera açısı yüzünden ilk adım (1a) eşyasının ilk kare dışında kalması ve #105'te turtanın dolap arkasında gizlenmesi nedeniyle ilk bakış okunabilirliğinin düşmesi. İkinci belirgin tema, #105–#106'daki yumuşak girişin ardından #109'da 2 adımlı boş bir odaya ani zorluk/doluluk çukuru yaşanması; üçüncüsü ise #105, #110 ve #111'de etkileşimli ve gizli eşyaların mobilya/dolaplar boşken doğrudan çıplak zemine bırakılmasıdır.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 105 (`D3_105_RecelDenge`) | 3 | 4 | 3 | 3 | 4 | Turtayı arka dolaptan çıkarıp boş duran ada tezgâhının üstüne koy; gizli elmayı yerden alıp mutfak dolaplarından birinin içine sakla |
| 106 (`D3_106_YazlikBonus`) | 3 | 4 | 3 | 4 | 4 | Kamera yatay açısını ~35°'ye çevirerek tavşanı ve en az bir alternatif eşyayı ilk kareye al; yerdeki tavşan, fırıldak ve saç kurutmayı kanepe/sehpa çevresine anlamlı yerleştir |
| 107 (`D3_107_PlajKutuVana`) | 4 | 5 | 5 | 4 | 5 | Kilit yuvasını görsel olarak biraz büyütüp belirginleştir; verandaya 1–2 serbest dikkat dağıtıcı plaj/bahçe eşyası ekle |
| 108 (`D3_108_KumsalKacagi`) | 4 | 4 | 4 | 5 | 5 | Kapı kilidi yuvasını büyütüp görünürlüğünü artır; KAM 2'deki arama noktalarını metinle uyumlu olacak şekilde saksı/toprak görünümüne yaklaştır |
| 109 (`D3_109_KusBanyosu`) | 3 | 3 | 2 | 3 | 3 | Aynayı çocuğun dibinden alıp avlunun sağ-orta veya şemsiye kenarına taşı; kuş banyosunu daha belirgin büyük bir çanak yapıp avluya 2–3 dikkat dağıtıcı eşya ekle |
| 110 (`D3_110_BuyukannePasta`) | 3 | 3 | 3 | 3 | 5 | Bardağı yerden alıp sebilin masasına veya tezgâh kenarına (ilk kareye) koy; çocuğun başlangıcını sol-ön/orta alana çekerek pasta masasının arkasında gizlenmesini ve etrafından dolaşmasını gider |
| 111 (`D3_111_KuvetKablo`) | 3 | 4 | 4 | 4 | 5 | Kamera yatay açısını ~48°'ye çekerek ilk adım priz, saç kurutma ve musluğu ilk kareye al; gizli ördeği yerden kaldırıp lavabo dolabının içine sakla |
| 112 (`D3_112_PanayirFinal`) | 3 | 4 | 5 | 5 | 5 | Kamera açısını ~35° sağa çekerek (veya makası fener yakınına alarak) 1a makası ilk kareye dahil et; 3a dedektörü çocuğun yürüme yolundan alıp tepe2 yakınına orta-güneye taşı |

#### D3 (Seviye 113–120) · Ort: 3,73 (Ok 3,25 / Ak 3,62 / Oda 4,00 / Mer 3,88 / Zor 3,88)

Dünya 3'ün gece kapanış paketi, özellikle #119 ve #120'de dünyanın tüm mekaniklerini (denge, dedektör, su kaldırma, gölge tiyatrosu, gürültü barı, radyo ve KAM 2) birleştiren tatmin edici bir final yükselişi sunuyor; #115'teki tırmık gölgesi tuzağı, #116'daki gömülü pusula, #117'deki Kaptan Kedi ve #120'deki fotoğraf albümü paketin en keyifli merak anları. Buna karşılık üç ortak tasarım teması öne çıkıyor: (1) açılış kamera kadrajı sorunları (#113'te ranzanın ekranı kapatması, karanlık bölümler #115 ve #116'da ilk adım fenerin kadraj dışı kalması, #117'de 22 sn sayaçlı görevlerin dışarıda kalması), (2) hedef metni ile 3B nesne arasındaki eşleşme kopuklukları (#115–116'da saksı, #118'de kapısız duvardaki kilit, #119'da çamaşır makinesi/dolap, #120'de tepe3) ve (3) #115'te fazla düşüp #117'de 22 sn ile sert sıçrayan orta paket zorluk dengesizliği. Bu açılış kadrajları ve görsel-metin eşleşmeleri düzeltildiğinde paket Dünya 3'e çok güçlü bir kapanış yapacaktır.

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 113 (`D3_113_GeceLabirent`) | 2 | 3 | 3 | 3 | 4 | Kamerayı ~35° sağa çevirip ranzanın kadrajı kapatmasını önle (kumbara ve fener ilk kareye girsin); feneri arka duvardan halı kenarına alıp kabuğa küçük bir görsel ipucu ekle. |
| 114 (`D3_114_UyuyanBuyukanne`) | 4 | 4 | 4 | 4 | 4 | Kamerayı biraz sola (~40° yatay) çekip oyuncak sandığının kenarını ilk kareye sok; gizli ay yastığı #115 ile çakıştığından farklı bir uyku oyuncağıyla değiştir. |
| 115 (`D3_115_GeceBalina`) | 3 | 3 | 4 | 4 | 2 | Kamerayı sola (~45° yatay) çevirip fener ve gölge lambasını ilk kareye al; seviye 115 temposu için 3. bir adım ekleyip saksı yerine görünür bir çit kapısı hedefi kullan. |
| 116 (`D3_116_KaranlikKum`) | 3 | 4 | 5 | 4 | 4 | Feneri ilk karede görünecek şekilde orta-ön kuma al; hedef saksıyı hikâyeyle uyumlu cam fener görseliyle değiştirip hız hedefini ~35 sn'ye çıkar. |
| 117 (`D3_117_GeceDondurma`) | 3 | 3 | 4 | 4 | 3 | Kamerayı ~38° sağa çevirip tepsi, kırıntılar ve robot süpürgeyi ilk kareye al; 3 mini oyun için anne sayacını ~28 sn'ye çıkarıp hız hedefini bununla uyumlu yap. |
| 118 (`D3_118_GeceSuKilit`) | 3 | 4 | 4 | 3 | 4 | Kapı kilidini lavabo duvarından gerçek bir veranda kapısı görseline taşı; gizli radyoyu ana hedef dolabın üstünden yan tezgâha veya dolap içine al ki ilk saniyede bölüm yanlışlıkla atlanmasın. |
| 119 (`D3_119_GeceDenizalti`) | 4 | 4 | 4 | 4 | 5 | Tıpayı sağ-arka Banyo_D nişindeki rafa taşıyıp nişi değerlendir ve dolap/çamaşır makinesi metnini görselle eşitle; musluğu duvardan biraz öne alarak görünürlüğünü artır. |
| 120 (`D3_120_TatilFinal`) | 4 | 4 | 4 | 5 | 5 | tepe1'i çocuğun kavanoz rotasından biraz sola kaydırıp başlangıçtaki dolambaçlı yürüyüşü düzelt; tepe3 yerine gerçek bir kumsal kapısı hedefi kullanıp KAM 2'deki albümün görüşünü aç. |
