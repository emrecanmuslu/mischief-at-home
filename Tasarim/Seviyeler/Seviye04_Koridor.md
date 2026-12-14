# Seviye 4 — Koridor: "Ruj sanatçısı"

> **2026-12-14 yeniden tasarım (kullanıcı kararı: "tek adım, sade"):** test oyuncusu iki çanta ve "defteri duvara as" adımında takıldı. Artık tek adım var: konsolun üstünde açıkta duran boya kalemlerini çocuğa ver. Sırt çantası ve resim defteri bu seviyeden çıktı. Topuklu (gizli), el çantası ve anahtar (kaza) aynı. Aşağıdaki eski iki adımlı anlatım geçmiş içindir.

Kod: `Assets/_Oyun/Kod/Editor/SahneKurucu.Seviye04.cs` (prefablar + veri), `Assets/_Oyun/Kod/Dunya/Karalama.cs` (yeni, kazada duvara çizim).
Simge: `Assets/_Oyun/Arayuz/Doku/Simgeler/ruj.png` (beyaz siluet; Hazırlık menüsü sprite yapar).
Tür: Sıralı, 2 adım. Zorluk: orta-kolay (öğreticiden sonraki ilk iki adımlı bölüm). Öğrettiği: **değiştirme (takas) + sıra**.

## 1. Yaramazlık ve güdü

Çocuk annesinin rujunu bulmuş, elinde tutuyor; koridorun bembeyaz duvarına resim yapmaya gidiyor.
Güdü: **sanat** (çizmek istiyor) + **taklit** (annesinin eşyası). Balon: ruj simgesi (koyu kırmızı).

**Bölümün kuralı (her hamlede aynı):** çocuk çizecek. Çizdiği yer kâğıt değilse duvar boyanır. Elindeki ruju ancak
daha çekici, *güvenli* bir şey alırsa bırakır.

## 2. Oyuncu deneyimi akışı

1. Açılış: kamera koridorun ön-sol tavan köşesinde; koridor boyunca bakar. Çocuk ruju tutup duvara bakar, kıkırdar, yürür.
   Çizim yerine (sağ duvar, 0,62 m) yaklaştıkça 20 sn ağır çekim başlar (mesafe 2,5 m: hemen hemen açılışta).
2. **Adım 1 — duvarı kâğıtla ört:** oyuncu konsolun çekmecelerini kurcalar. Üst çekmece **boş** (boşluk da bilgi),
   alt çekmecede **resim defteri** (A3'ten biraz büyük, spiralli). Defter havaya kalkar; oyuncu onu çocuğun çizeceği
   duvara sürükler → defter duvara asılır (spiral yukarıda, sayfa odaya dönük; kalıcı).
   Çocuk "?" der, sonra kâğıda yönelir. **Yeni 20 sn ağır çekim** (çocuk ilk adımda duvara 1 m'de durduğu için yolu kalır).
3. **Adım 2 — takas:** elinde hâlâ ruj var. Oyuncu portmantodaki **sırt çantasının** kapağına dokunur; içinden **boya kalemi
   kutusu** çıkar. Kutuyu çocuğa (ayağının dibine) verir → çocuk ruju bırakır (yere düşer), kalemleri alır, kameraya dönüp
   kıkırdar. **Başarı.**
4. Gizli: ayakkabılığın üstündeki gül kurusu **ayakkabı kutusunda** annenin kırmızı topukluları. Çocuğa verilirse ruju
   bırakıp topuklulara koşar, sarılır ("annem gibi"). Her iki adımda da geçerli. **3. yıldız.**

## 3. Sonuçlar

| Hamle | Durum | Sonuç |
|---|---|---|
| Defteri çizim yerine (duvara) as | 1 | → 2. adım (kâğıda yönelir, yeni 20 sn) |
| Boya kalemini çocuğa ver | 2 | **Başarı** (kalemleri alır) |
| Boya kalemini çocuğa ver | 1 | **Kaza, hemen** `kalemDuvar`: kâğıt yok → duvar rengârenk (ruj + kalem); kalem kutusu da duvar dibine seker |
| Topukluları çocuğa ver | 1, 2 | **Gizli başarı** (topuklulara sarılır) |
| El çantasını çocuğa ver | 1, 2 | **Kaza, hemen** `elCantasi`: pudra bulutu, çocuk palyaço |
| Ev anahtarını çocuğa ver | 1, 2 | **Kaza, hemen** `evAnahtari`: dış kapıya koşar |
| Hiçbir şey (20 sn biter) | 1 | **Kaza** `duvar`: duvara kırmızı güneş + çöp adam |
| Hiçbir şey (20 sn biter) | 2 | **Kaza** `rujKagit`: duvar kurtuldu ama ruj kâğıtta ezildi |

**Ters köşe:** doğru çözümün kendisi "kuralı tersine çevir" kalıbı: çocuğu çizmekten alıkoymaya çalışmak yerine ona çizecek
yer açılır (duvarı kâğıtla ört). Gizli çözüm de güdünün öbür yarısını (taklit) güvenli eşyayla doyurur.

### Eşya × yer tablosu (her hücre kurala göre doğrulandı)

| Eşya \ Yer | çizim yeri (duvar) | çocuğa ver | yer / alçak / yüksek |
|---|---|---|---|
| Resim defteri | 1→2. adım (2'de zaten asılı, alınamaz) | olay yok: çocuk duvarı istiyor, ayağındaki kâğıda bakmaz (tekmeleyebilir) | olay yok |
| Boya kalemi | kabul etmez | 1: kaza `kalemDuvar` · 2: başarı | olay yok (çocuk görmez) |
| Topuklular | kabul etmez | gizli başarı | olay yok (bilinçli "ver" hamlesi şart) |
| El çantası | kabul etmez | kaza `elCantasi` | olay yok |
| Ev anahtarı | kabul etmez | kaza `evAnahtari` | olay yok |
| Terlik, küp | kabul etmez | olay yok | olay yok (fizik oyuncağı) |

Tehlikeli eşya (ruj) oyuncunun elinde değil, çocuğun elinde: erişim kuralı ("1,2 m üstü güvende") bu bölümde yalnız süs
eşyalarına değer, sonucu değiştirmez.

## 4. Keşif / bulmaca katmanı (mantık çerçevesi)

- **Konsol çekmeceleri (aç):** resim defteri koridor konsolunun çekmecesinde durur (evde kâğıt/defter çekmecede). Üst çekmece boş.
- **Sırt çantası (aç):** boya kalemleri çocuğun okul çantasında; çanta portmantoda asılı (anne asmış, çocuk unutmuş).
- **Ayakkabı kutusu (aç, gizli):** annenin "özel gün" topukluları kutusunda, ayakkabılığın üstünde.
- Kilit/kod yok: koridorda kilitlenecek mantıklı bir şey yok (kural: kilit yalnız gerçekten kilitlenen şeyde). Bu bölümün
  çeşidi "arama + sıra + takas"; önceki bölümlerin anahtar-kilit ve birleştirme kalıplarından farklı.

## 5. Oda yerleşimi (metre; oda kökü 0,0,0; yerel -z mobilyanın önü)

Oda 2,4 x 5,6 m, tavan 2,7 m. İç duvarlar: x = ±1,2, z = ±2,8. `odaSiniri = (-1,2; 1,2; -2,8; 2,8)`.
Kamera `(-1,0; 2,5; -2,6)` (ön-sol tavan köşesi), adı "KORİDOR · KAM 3". Görünen duvarlar: **sağ (+x)** ve **arka (+z)**; duvar öğeleri yalnız bunlarda.
Çocuk `(-0,35; 0; -1,2)`, açı 38° (çizim yerine bakar), elinde `Esya/KrdRuj`.

| Öğe | Konum | Açı | Not |
|---|---|---|---|
| Ayakkabılık `Mobilya/KrdAyakkabilik` | (1,0; 0; -1,75) | 90 | 80x55x32, açık raflı, süs ayakkabılar |
| Ayakkabı kutusu `Esya/KrdAyakkabiKutusu` | (1,0; 0,55; -1,75) | 90 | dokun → kapak arkaya dikilir |
| Topuklular `Esya/KrdTopuklu` | (1,0; 0,565; -1,75) | 0 | kutuda, kilitli; çift tek eşya, 20x27 cm |
| Portmanto `Mobilya/KrdPortmanto` | (1,2; 0; -0,6) | 90 | 1,66 m'de tahta; mont, şemsiye |
| Sırt çantası `Esya/KrdSirtCantasi` | (1,10; 1,05; -0,75) | 90 | 1,05–1,41 m'de asılı |
| Boya kalemi `Esya/KrdBoyaKalemi` | (1,10; 1,072; -0,75) | 90 | çantada, kilitli; 20x12 cm |
| Çizim yeri (oda içinde) | yuva (1,19; 0,62; 0,75) | duvar | yalnız "defter"; kalıcı; ipucu: sarı çerçeve |
| Karalama (oda içinde) | (1,2; 0,62; 0,75) | duvar | kazada çizgiler belirir |
| Konsol `Mobilya/KrdKonsol` | (0,94; 0; 1,75) | 90 | 90x80x44; çekmeceler `konsolUst` (boş), `konsolAlt` |
| Resim defteri `Esya/KrdResimDefteri` | (0,955; 0,448; 1,75) | 0 | alt çekmecede; 34x48 cm |
| El çantası `Esya/KrdElCantasi` | (0,93; 0,8; 1,47) | 100 | konsol üstünde |
| Ev anahtarı (`Esya/Anahtar`, kimlik `evAnahtari`) | (0,94; 0,818; 1,94) | 30 | konsolun anahtar tepsisinde |
| Kaktüs `Mobilya/Kaktus` | (0,94; 0,8; 2,12) | 0 | süs |
| Ayna (oda içinde) | (1,16; 1,6; 1,75) | duvar | konsolun üstünde, süs |
| Dış kapı (oda içinde) | (0,1; 1,0; 2,77) | arka duvar | `disKapi` noktası; paspas önünde |
| Interkom, ışık düğmesi (oda içinde) | (0,95; 1,45) / (-0,62; 1,1) | arka duvar | süs |
| Çocuğun kedi resmi `Mobilya/KucukTablo` | (-0,85; 1,5; 2,77) | 0 | arka duvar, süs |
| Terlik x2 `Esya/KrdTerlik` | (-0,35; 0; 1,0), (-0,18; 0; 1,12) | 15 / -10 | fizik eşyası |
| Küp `Oyuncak/Kup` | (-0,7; 0,09; 1,9) | 20 | fizik eşyası |
| Yolluk, paspas (oda içinde) | yolluk (-0,05; z -2,2..1,4), paspas (0,1; 2,45) | — | ince, üstünden geçilir |

Çocuğun duruşları: 1. adımda çizim yerinin **1,0 m** önü (uzanır; varırsa kaza), 2. adımda **0,42 m** önü, kazada 0,38 m.
Yol haritası: mont ve konsol arasında çizim yerinin önü serbest (montun yanından 0,28 m pay).

## 6. Kazalar (metinler komik, kısa, çocuk dostu)

| Kimlik | Anahtar | Metin | Çocuk nereye |
|---|---|---|---|
| duvar | kaza.rujDuvar | Ruj duvarla buluştu: koridorda kocaman kırmızı bir güneş doğdu! | karalama |
| rujKagit | kaza.rujKagit | Duvar kurtuldu ama annenin ruju kâğıtta ezilip kütük oldu! | karalama |
| kalemDuvar | kaza.kalemDuvar | Kâğıt yoktu, kalemler vardı: duvar rengârenk bir sergi oldu! | karalama |
| elCantasi | kaza.elCantasi | Annenin çantasından pudra fışkırdı: koridor pembe bulut, çocuk palyaço! | el çantası |
| evAnahtari | kaza.evAnahtari | Anahtarları kapıp dış kapıya koştu: kilide bile ruj sürdü! | dış kapı |

Kimse incinmez; kırılan eşya yok (Temiz ev yalnız kaza sayısına bağlı).

## 7. İpucu (kademeli)

- 1. adım: eşya = alt çekmece (`konsolAlt` parlar) → yer = çizim yerindeki sarı çerçeve → çekmeceden duvara noktalı yol.
- 2. adım: eşya = sırt çantası (açıldıysa içinden çıkan kalem kutusu) → yer = çocuk → yol.

## 8. Yeni mekanik: Karalama (`Dunya/Karalama.cs`)

Kazanın "nereye" nesnesi. Bölüm yöneticisi kazada çocuğu oraya koştururken `Yaklasma`'yı bir kez çağırır; bileşen varış
süresini (uzaklık / kaza hızı 2,4 m/sn) hesaplar ve çocuk varınca duvar düzlemindeki çizgileri ucundan uzatarak tek tek gösterir
(ruj: güneş + çöp adam; kalem verildiyse üç renkli gökkuşağı yayı). Defter asılıysa çizgiler kâğıdın önüne alınır.
Kalem verildiyse kalem kutusu çocukla birlikte duvar dibine seker. Update yok; olay + tween. Ses: duvardan 3B sürtme.
Paylaşılan koda dokunmadan kazaya görüntü ekler (yeni KazaEfekti gerekmedi).

## 9. Bilinen riskler (ilk testte bakılacak)

- Defterin duvara asılma dönüşü (yuva `LookRotation(up, left)`): sayfa odaya, spiral yukarı bakmalı.
- 1. adımda çocuk duvara 1 m'de durup uzanıyor; varış anı zaten 20 sn sonu (kaza), göze batmamalı.
- Koridorda pencere yok: güneş ışığının açısına göre oda karanlık kalabilir (ışık ayarı gerekebilir).
- Kaza koşu hızı sahnede 2,4'ten farklıysa `Karalama.kazaHizi` aynı yapılmalı (çizim varıştan önce/sonra başlar).
