# LevelDesign_Rapor — Kontrol Bulguları ve Düzeltme Önerileri

**Tarih:** 2026-12-21  
**Kontrol edilen klasör:** `Tasarim/LevelDesign_Rapor/`  
**İlgili üretici dosyalar:**
- `Assets/_Oyun/Kod/Editor/KusBakisi.cs`
- `Araclar/KusBakisi/sayfa.py`
- `Araclar/KusBakisi/rapor.py`
- `Loglar/OdaSekilleri.txt`

> Bu belge yalnızca denetim tespitlerini ve önerilen düzeltmeleri içerir; hiçbir kod veya paket dosyasına müdahale edilmemiştir.

---

## 1. Genel Paket Bütünlüğü (Sağlam Olanlar)

- **Dosya eksiksizliği:** 120/120 bölüm mevcut (`D1/Sv01.md`–`D3/Sv120.md`, 120 adet `gorsel/Sv##.jpg`, `tum_bolumler.json`, `d1_tek.md`, `d2_tek.md`, `d3_tek.md`, `tum_bolumler_tek_dosya.md`, `00_OKU_BENI.md`).
- **Bağlantı ve çeviri tutarlılığı:** Kırık görsel bağlantısı, boş dosya veya bilinmeyen eşya türü yok. 120 bölümün tamamında TR/EN görev, bitiş ve kaza metinleri dolu.
- **Otomatik regresyon:** `tum_bolumler.json` içinde 120/120 bölüm `GEÇTİ`.
- **Güncellik:** Git geçmişinde paket Revize 6 sonrasında (`4f24438`) yenilenmiş durumda.

---

## 2. Öncelik 1 — Kritik Veri ve Ölçüm Hataları

Bu maddeler oyunu hiç görmemiş bir dış değerlendiriciyi (insan veya YZ) doğrudan yanıltacak niteliktedir.

### 2.1. 450 eşyada yanlış `"kamera çeviremez"` ve `0 px` raporu
- **Kök neden:**
  - `KusBakisi.cs` (satır 268–271) görünürlük, `ilkKare`, `cevrilir` ve `ekranPx` ölçümünü yalnızca `x.rol != "diger" || x.e is SurukleEsya` için çalıştırıyor.
  - Ancak satır 491'de `Acilir`, `IDokunulur` (`DokunEsya`, `DedektorNokta`, `IsikYansima`, `KokuBulutu`) ve `Hayvan` türündeki `diger` eşyalarını da JSON'a varsayılan değerleriyle (`gorunur = -1`, `cevrilir = false`, `ilkKare = false`, `ekranPx = 0`) yazıyor.
  - `rapor.py` (satır 83–90) `gorunurluk()` fonksiyonunda `if not e["cevrilir"]:` kontrolünü `if g < 0:` kontrolünden **önce** yapıyor.
- **Etki:** Ölçülmemiş **450 eşya** (359 `Acilir`, 34 `DokunEsya`, 29 `DedektorNokta`, 18 `Hayvan`, 6 `KokuBulutu`, 4 `IsikYansima`) doğrudan kameranın önündeyken bile tabloda `kamera çeviremez | hayır | 0` görünüyor (ör. `Sv16`'da tezgâhtaki `ekmekKutusu`, `Sv60`'ta kadrajdaki `kedi`, `Sv120`'de `golgeLambasi`).
- **Öneri:**
  1. **Hızlı düzeltme (`rapor.py`):** `gorunurluk(e)` içinde `if e["gorunur"] < 0: return "ölçülmedi"` (veya `"-"`) kontrolünü `if not e["cevrilir"]:` satırının **üstüne** al; `gorunur < 0` iken `ilk karede` ve `ekran boyu` sütunlarını `hayır / 0` yerine `-` yaz.
  2. **Kalıcı düzeltme (`KusBakisi.cs`):** JSON'a yazılan tüm etkileşimli eşyalar için (en azından `DokunEsya`, `DedektorNokta`, `Hayvan`, `IsikYansima`, `KokuBulutu`) görünürlük ve `ekranPx` ölçümünü çalıştır; yalnız dolap kapakları (`Acilir`) hariç tutulacaksa JSON'da açıkça ölçülmediği belli olsun.

### 2.2. 28 oynanış/çözüm eşyasının `"dikkat dağıtıcı / serbest"` (`diger`) görünmesi ve 5 `salter` bedelli çözümünün tanınmaması
- **Kök neden:**
  - `KusBakisi.cs` (satır 195–203) ve `rapor.py` (satır 185) yalnızca `g.bedel` bayrağına bakıyor, `g.karartir` bayrağını dikkate almıyor.
  - Ayrıca `AnaYol` ipucu adımlarında geçmeyen ama kazanma/ilerleme geçişlerinde (`sonuc != Kaza`) kullanılan eşyalara hiç rol verilmiyor (`rol = "diger"` kalıyor).
- **Etki:**
  - `00_OKU_BENI.md`'de bedelli çözümün ana örneği olarak verilen **`salter`** (#8, #52, #77, #102, #111 — hepsinde `karartir = true, bedel = false`), Adımlar tablosunda `[BEDEL]` etiketi almıyor, görselde turuncu `B` rozeti almıyor ve Eşyalar tablosunda `dikkat dağıtıcı / serbest | kamera çeviremez | 0` görünüyor.
  - Aşağıdaki temel mekanik/alternatif çözüm eşyaları da `dikkat dağıtıcı / serbest` görünüyor (toplam 28 kayıt):
    - `salter`: #8, #52, #77, #102, #111
    - `golgeLambasi` (`IsikYansima`): #97, #106, #115, #120
    - Dedektör hedef noktaları (`tepe2/3`, `kutu2/3`): #83, #92, #103, #108, #112, #116
    - Alternatif/bonus/etkileşim eşyaları: `dugmeKapagi` (#11), `araba` (#16), `elma` (#23), `baloncukHalkasi` & `ordek` (#26), `kediKabi` (#29), `isik` & `kupa` (#37), `minder` (#48, #62), `tekne` (#86), `firilak` (#106), `kusBanyosu` (#109).
- **Öneri:**
  - `KusBakisi.cs` ve `rapor.py`'de `g.bedel || g.karartir` birlikte `BEDEL` (`B`) olarak işlensin.
  - `sonuc != Kaza` geçişlerinde geçen ve henüz rol almamış eşyalar için ayrı bir rol (ör. `"alternatif"` / `"mekanik"`, etiket `"A"` veya ilgili durum numarası) atansın ve görünürlükleri mutlaka ölçülsün.

### 2.3. 24 gece bölümünün tamamında oyun kamerası görüntüsünün gündüz ışığında çekilmesi
- **Etkilenen bölümler (24):** #33–#40, #73–#80, #113–#120.
- **Kök neden:** `KusBakisi.cs` (satır 716–739) kuşbakışı görüntü (`kb_###.png`) için `RenderSettings.ambientLight` ve `y.gunes` ayarlarını gündüze çekiyor; fakat bu ayarları eski gece hâline döndürmeden **önce** sağdaki `kam_###.png` oyun kamerasını render ediyor (satır 730–736). Ayrıca `tmpKusBakisiOyunKam` üzerinde `GeceGorusu` / karanlık görünümü yansıtılmıyor.
- **Etki:** `00_OKU_BENI.md` (satır 54) gündüze çekmenin yalnızca sol kuşbakışı için olduğunu söylüyor, ancak `Sv37.jpg`, `Sv39.jpg` ("Elektrik kesildi!"), `Sv120.jpg` gibi tüm gece bölümlerinde sağdaki "oyun kamerası" karesi parlak gündüz görünüyor. Gece/karanlık bölümlerde okunabilirlik değerlendirmesi yapılamıyor.
- **Öneri:** `KusBakisi.cs` `Cek()` içinde `RenderSettings` ve `y.gunes` geri yükleme bloğunu (satır 738–739) `kb_###.png` çekiminden hemen sonra, `kam_###.png` çekiminden **önceye** taşı. Mümkünse oyun kamerası çekiminde `GeceGorusu` post-processing/volume etkisini de koru (ya da gece görüşü uygulanamıyorsa `00_OKU_BENI.md` görsel notunda açıkça belirt).

### 2.4. Başlangıçta inaktif (gömülü / kumbara içi) 24 adım-hedef eşyasının tablo ve haritada olmaması
- **Kök neden:** `KusBakisi.cs` (satır 152) `kok.GetComponentsInChildren<Etkilesimli>()` çağrısını `includeInactive: true` parametresi olmadan yapıyor.
- **Etki:** Adımlar tablosunda zorunlu adım veya hedef olarak geçen 24 eşya (ayrıca `Sv08`'de `kapak1|kapak2` birleşik dizgesi) `Etkileşimli eşyalar` tablosunda ve haritada yer almıyor:
  - `anahtar`: #83, #91 (hedef + adım), #92, #103, #107, #108
  - `tipa`: #101, #120
  - `yuz` (çocuğun yüzü / sanal hedef): #55, #95, #117
  - `arabaDuragi` (koşu durağı): #11, #16, #26
  - Diğer: `boyaKutusu` (#72), `sacKurutma` (#86), `kurek` (#88), `kabuk` (#94, #104), `kumbara` (#103), `telsiz` (#112), `pil` (#113), `robot` (#116).
- **Öneri:** `GetComponentsInChildren<Etkilesimli>(true)` ile inaktif eşyaları da topla, JSON'a `"baslangictaAktif": false` alanı ekle. Görünürlük/çakışma/havada denetimlerini bu eşyalar için çalıştırma; raporda ve görselde *"başlangıçta saklı/inaktif (etkileşimle ortaya çıkar)"* şeklinde göster.

### 2.5. Yan oda (`KAM 2`) eşyalarında yanlış `ekranPx` ve yanlış `örtülü` (`oda/DuvarSol`) ölçümü
- **Kök neden:**
  1. `KusBakisi.cs` (satır 281): `float dist = Vector3.Distance(kamPos, x.b.center);` — yan odadaki (`YAN ODA`) eşyalar için bile kamera mesafesi **KAM 1 (`kamPos`)** konumundan (~8–9 m uzaktan) hesaplanıyor; `kam2` konumu kullanılmıyor.
  2. `KusBakisi.cs` (satır 276): `x.ilkKare = IlkKarede(x.b.center);` yalnızca KAM 1 ilk karesini kontrol ediyor.
  3. `#100` (`telsiz`) ve `#120` (`lambaOnu`, `balina`, `radyo`) yan oda eşyaları `Loglar/KusBakisi.txt`'de `kameradan tamamen örtülü (önünde: oda/DuvarSol)` hatası veriyor ve haritada kırmızı `X` alıyor.
- **Etki:** Yan odadaki eşyaların ekran boyu olduğundan 2–3× küçük raporlanıyor (ör. #45 `yemlik` 30 px / `yem` 32 px, #80 `kapiKilidi` 32 px, #118 `gider` 32 px / `anahtar` 27 px / `tipa` 34 px, #120 `lambaOnu` 33 px). #100 ve #120'de kritik adımlar "tamamen örtülü" + kırmızı `X` görünüyor.
- **Öneri:**
  - `YanOdada(v, x.b.center)` doğruysa `dist` ve `ilkKare` hesabında `kam2` (ve `kam2` merkez bakışı) kullanılsın; tabloda `ilk karede (KAM 2)` veya ayrı notla belirtilsin.
  - `#100` ve `#120`'de `kam2 = (4.7, 2.4, -1.3)` ile `YanOda` (`x = 6.0`, `DuvarSol` `x = 4.5`) arasındaki ışın temasını incele (`Pay = 0.6f` veya `YanOda` duvarının `Kutu3B`/static batch çarpıştırıcısı `kam2` ışınını kesiyor olabilir).

### 2.6. Görsellerde açıklanmamış kırmızı/sarı `"X hata · Y uyarı"` bandı ve yanlış alarm kırmızı `X` işaretleri
- **Kök neden:** `sayfa.py` (satır 145–148) iç denetim karoları için ürettiği `X hata · Y uyarı` başlığını doğrudan dış rapor paketi görsellerine (`bolum/kb_###.jpg` → `gorsel/Sv##.jpg`) de basıyor. Satır 136–138'de ise `gorunur == 0 && !icinde` olan her önemli eşyanın üstüne kalın kırmızı `X` çiziyor.
- **Etki:**
  - `00_OKU_BENI.md` "puan veya tasarımcı yorumu içermez" diyor ama **20 bölümde kırmızı hata bandı**, **112 bölümde uyarı bandı** var ve bu hataların açıklaması raporda yok.
  - Tasarım gereği kutu/kova/sepet/örtü içinde saklı eşyalar (`Sv16` `kurabiye`, `Sv02` `fare`, `Sv08` `anahtar`, `Sv09` `muslukKolu`, `Sv25` `kum`, `Sv39` `fener`/`fenerPil`, `Sv81/88/101/104/118/120` su kovası/küvet dibindeki `anahtar`, `Sv87/96` sepetteki `yumak`) ve yan oda eşyaları (`Sv100`, `Sv120`) kırmızı `X` ile kırık gibi görünüyor.
- **Öneri:**
  - `sayfa.py`'de `bolum/` (dış rapor paketi) çıktısı için üst banttaki `X hata · Y uyarı` kısmını kaldırıp sadece `rota X.X m` (ve varsa `KAM 2`, `GECE`, `anne X sn`) bırak (iç denetim için üretilen `karo/` ve `kusbakisi_d*.png` sayfalarında hata/uyarı bandı kalabilir).
  - Kırmızı `X` işaretini yalnızca gerçek "kamera çevirme sınırı dışında" veya tasarım gereği saklı olmayan örtülme durumları için çiz; kova/küvet/ekmek kutusu/sepet/branda içi eşyaları `icinde` (veya yeni bir `"sakli"` bayrağı) olarak sınıflandırıp farklı bir simge (ör. kesikli çerçeve / "saklı") kullan.

---

## 3. Öncelik 2 — Biçim, Eksik Veri ve Dokümantasyon Sorunları

### 3.1. Kırık Markdown tablosu (`Sv08.md` ve birleşik MD dosyaları)
- **Konum:** `D1/Sv08.md` satır 20–21 (ayrıca `d1_tek.md` ve `tum_bolumler_tek_dosya.md`).
- **Sorun:** `` 1b: `kapak1|kapak2` → `prizA` `` içindeki kaçışsız `|` karakteri Markdown tablosunu 5 sütun yerine 6 sütuna bölüyor.
- **Öneri:** `rapor.py` içinde tablo hücresine yazılan tüm metinlerde `|` karakterini `\|` olarak kaçışla (veya çoklu eşya ayırıcısı olarak `` `kapak1` / `kapak2` `` biçimini kullan).

### 3.2. `KAM 2` (15 bölüm) görüntü, görüş yelpazesi ve kamera bilgisi eksikliği
- **Etkilenen bölümler (15):** #5, #19, #23, #45, #54, #63, #71, #77, #78, #80, #93, #100, #108, #118, #120.
- **Sorun:**
  - Bu bölümlerde yalnızca KAM 1'in oyun kamerası görüntüsü ve sarı görüş yelpazesi var; KAM 2'nin ne gördüğü görselde yok.
  - `rapor.py` (satır 119) JSON ve MD'ye sadece `"ikinciKamera": true` yazıyor; KAM 2 konumu/açısı aktarılmıyor.
  - `00_OKU_BENI.md` (satır 13) KAM 2'yi yalnızca "(yan oda)" olarak tanımlıyor; oysa #5, #19, #23 ve #78'de KAM 2 aynı odada ikinci kamera açısı (`yan_items = 0`).
- **Öneri:**
  - `KusBakisi.cs`'te `k2` varsa `kam2_###.png` çekilsin ve `kamera2` konumu/yaw/pitch/frustumPx JSON'a eklensin.
  - `sayfa.py`'de KAM 2 bölümlerinde kuşbakışına turuncu K2 görüş yelpazesi ve sağ tarafa üst/alt (veya 3. sütun) küçük KAM 2 karesi eklensin.
  - `00_OKU_BENI.md` açıklamasını *"ikinci kameraya (yan oda veya aynı odada ikinci açı)"* şeklinde güncelle.

### 3.3. `KayitGeriSar` (kayıt/geri sarma) bölümlerinde görsellerde çocuğun görünmemesi
- **Etkilenen bölümler (6):** #18 (`Yp18_Anahtar`), #40 (`Yp40_Final`), #60 (`D2_60_UtuFisi`), #66 (`D2_66_CatiGramofon`), #80 (`D2_80_BuyukFinal`), #98 (`D3_98_PlajCantasi`).
- **Sorun:** `KusBakisi.cs` açılıştan 3.2 sn sonra fotoğraf çektiği için bu 6 bölümde kedi kaydı (`KayitGeriSar`) oynarken ekran görüntüsü alınıyor; haritada pembe `Ç` etiketi var ama hem kuşbakışında hem oyun kamerasında çocuğun 3B modeli görünmüyor.
- **Öneri:** `KusBakisi.cs` fotoğraf çekmeden önce `KayitGeriSar` aktifse kaydı atlayıp normal başlangıç anına geçsin (ya da bu 6 bölümde kayıt anı çekildiği için çocuğun karede olmadığını hem JSON'da hem `00_OKU_BENI.md`'de belirt).

### 3.4. 8 bölümde eksik oda şekli açıklaması (`şekil B (-)`)
- **Etkilenen bölümler:** `Balkon_B` (#53, #64), `CatiGaraj_B` (#56, #72), `Veranda_B` (#88, #112), `PlajAvlu_B` (#94, #104).
- **Kök neden:** `Loglar/OdaSekilleri.txt` bu 4 D2/D3 oda tipini `"oda tipi tanınmadı"` diye geçiyor; `rapor.py` (satır 53–61) açıklamayı yalnızca `OdaSekilleri.txt`'den okuduğu için boş kalıyor.
- **Öneri:** `OdaSekilleri.txt` üreticisine (veya `rapor.py` içinde yedek sözlüğe) `Balkon_B`, `CatiGaraj_B`, `Veranda_B`, `PlajAvlu_B` varyant açıklamalarını ekle.

### 3.5. Dosya adlandırma ve sıralama tutarsızlığı (`Sv01`–`Sv120`)
- **Sorun:** `rapor.py` yorum satırında `Sv###.jpg` yazsa da kodda `Sv{no:02d}` (2 haneli) kullanıyor. Bu nedenle `D3/` ve `gorsel/` klasörlerinde alfabetik sıralamada `Sv100`–`Sv120`, `Sv81`–`Sv99`'dan önce geliyor.
- **Öneri:** Dosya adlarını 3 haneli (`Sv001.md`–`Sv120.md` ve `Sv001.jpg`–`Sv120.jpg`) yap.

### 3.6. Markdown tablolarında kesilen gizli geçişler ve eksik yan durum detayları
- **Kesilen `[GİZLİ]` geçişler:** `rapor.py` (satır 187–192) `alt` sütununu 6 öğede kestiği ve 3'ten fazla normal geçişi de `alt`'a taşıdığı için `Sv16`'da (durum 1 ve 2) `[GİZLİ]` geçişlerden 3 tanesi `… +3` arkasında kesiliyor.
  - **Öneri:** `alt` listesini sıralarken `[GİZLİ]` ve `[BEDEL]` geçişlerini her zaman en başa al (asla kesilmesin); normal alternatif yuvaları (ör. `buzdolabi1/2`, `rafA1/2`, `yuksek`) tek satırda grupla (`koy kavanoz→rafA1/rafA2/yuksek`).
- **Yan durumlar (17 bölüm):** #5, #7, #8, #10, #15, #17, #20, #23, #26, #31, #36, #37, #38, #40, #65, #82, #109'da `Ana yol dışındaki durumlar` için yalnızca durum kimliği ve hedefi yazıyor; adım ve geçişleri (ör. #5 `sampuan`, #10 `sabun`, #17 `tepsiKaldi`) hiç gösterilmiyor.
  - **Öneri:** Adımı veya önemli geçişi olan yan durumları ayrı kısa bir alt tabloda (veya ana tablonun altında `Yan durum` satırları olarak) göster.

### 3.7. `00_OKU_BENI.md` tutarsızlıkları ve eksikleri
- **8'lik vs 10'luk final çelişkisi:** Satır 64'te *"5 bölüm × 8 seviye ... her 8'lik grubun sonu final"* yazarken satır 67'de *"Her 10'luk paketin sonu genelde 'Final'"* deniyor (EN kopyada satır 124'te de `Each 10-level pack`). Gerçek dağılım: D2 finalleri 48/56/64/72/80, D3 finalleri 88/96/104/112/120 (8'lik gruplar); D1'de kimlik/başlıkta yalnız 40 `Final`.
- **Eksik mekanik açıklamaları:**
  - Mekanik sözlüğünde `Akvaryum — Akvaryum / Aquarium` açıklamasız kalmış.
  - Birçok bölümde geçen mini oyun / pop-up ve etkileşim mekanikleri (`Kayıt/geri sarma` [6 bölüm], `koli bandı` [4], `makas` [8], `pompa` [10], `tornavida/vida` [5], `kablo/fiş` [9], `kumbara labirenti` [4], `denge kulesi` [7], `frekans ayarlama` [1+]) hiç anlatılmamış. Bu eksiklik yüzünden dış değerlendirici `1a: pompa (dokun/al)` adımının nasıl `dokun sisme→sisirildi` geçişini tetiklediğini çözmekte zorlanabilir.
- **Eksik lejant öğesi:** `Sv99`'da görünen `h2` (`1a,h2 yumak` — hayvan hedefi etiketi) görsel lejantında açıklanmamış.

### 3.8. `sayfa.py` görsel okunabilirlik ayrıntıları
- **Sağ üstteki `"oyun kamerası"` başlığı:** Beyaz metin arkasında koyu şerit/gölge olmadığı için açık renk duvar/gökyüzü olan bölümlerde (`Sv18`, `Sv39`, `Sv45`, `Sv100`) neredeyse okunmuyor. Sol taraftaki gibi koyu üst bar (`30 px`) sağ tarafı da kapsasın.
- **Mutfak etiket kalabalığı:** `Sv16`, `Sv37`, `Sv60` gibi mutfak bölümlerinde 8–12 adet `kapak...` / `mtfCe...` gri rozeti haritayı dolduruyor ve önemli etiketleri aşağı itiyor. Görevle ilgisiz `Acilir` mobilya kapakları (`kapak_*`, `mtfCekmece*`, `komodinCekmece*`) haritada gizlenebilir veya tek küçük ikonla gösterilebilir.
- **Oda cebi kırpılması:** `Mutfak_C` kiler nişi (`Sv16`, `Sv60`) `odaSiniri` dışına taştığı için kuşbakışı karesinin sağ kenarından hafif kırpılıyor (`Cek()` içindeki `x0/x1/z0/z1` hesabına cep/niş sınırları veya `Renderer` bounds eklenebilir).
- **Oyun kamerasında kalan kırmızı `!` işareti:** `Sv08`, `Sv16`, `Sv94`, `Sv108` oyun kamerası karelerinde dünya-içi kırmızı `!` uyarısı açık kalmış (`Cek()` satır 712 gizleme listesine eklenebilir).

---

## 4. Öncelik 3 — Paket Verisinden Çıkan Bölüm / Veri İnceleme Notları

Rapor aracından bağımsız olarak `tum_bolumler.json` taramasında dikkat çeken birkaç seviye verisi:

1. **Bot çözüm süresi > Hız hedefi (4 bölüm):**
   - `#23 Sv23`: bot ~33 sn, hız hedefi `22 sn`
   - `#28 Yn28_Ucurtma`: bot ~18 sn, hız hedefi `15 sn`
   - `#30 Yn30_Izler`: bot ~28 sn, hız hedefi `22 sn`
   - `#34 Sv38`: bot ~25 sn, hız hedefi `15 sn`
   - *(Bot süresine yükleme ve plan anı dahil olsa da bu 4 bölümün hız hedefinin gerçek oynanışla tekrar doğrulanması faydalı olur.)*
2. **Uzun/dolambaçlı rota:** `#94 D3_94_KumKalesi` yürünür rota `10.5 m` (kuş uçuşu `2.7 m`, 3.89× dolambaç oranı).
3. **Çok küçük görsel hedefler (<25 px, KAM 1):** `#24 Sv24` `interkom` (`4 px`), `#34 Sv38` `akvaryumIsigi` (`14 px`), `#08 Bolum02` `prizA` (`21 px`) ve `prizB` (`23 px`), `#20 Bolum08` `akvaryumIsigi` (`23 px`). *(Revize 6'da dokunma alanı büyütülmüş olsa da görsel okunabilirlik açısından `#24 interkom` 4 px çok küçük.)*
4. **Çift `mtfCekmece` kimlikleri (3 bölüm):** `#06 Yp06_Supurge`, `#11 Yn10_Araba`, `#37 Yp37_Sut` bölümlerinde `mtfCekmece1/2/3` kimlikleri 2'şer kez yer alıyor (bölümde kullanılmıyor ama tabloyu şişiriyor).
5. **Ana oda sınırı dışındaki bahçe kapısı (4 bölüm):** `#09`, `#25`, `#27`, `#67`'de `kapi` `z = 3.25` konumunda (`odaSiniri z[-2.5, 2.5]` dışında; `#09`'da doğrudan çocuk hedefi).
6. **Kameranın çevirme sınırı dışındaki hedef (1 bölüm):** `#37 Yp37_Sut` durum 2 hedefi `odaYolu` (`kamera çeviremez`, `0 px`). *(Sadece yürüme çıkış noktasıysa `00_OKU_BENI.md` veya eşya notunda belirtilmesi dış yorumcunun bunu hata saymasını önler.)*

---

## 5. Önerilen Uygulama Sırası

1. **Hızlı kazanım (Unity yeniden çekimi gerektirmeden, yalnızca Python):**
   - `rapor.py`: `gorunurluk()` sıralaması (`g < 0` önce), `|` tablo kaçışı, `karartir` → `[BEDEL]`, `alt` sıralamasında `[GİZLİ]/[BEDEL]` önceliği, yan durum özeti, `Balkon_B/CatiGaraj_B/Veranda_B/PlajAvlu_B` yedek açıklamaları, `00_OKU_BENI.md` düzeltmeleri, `Sv###` (3 haneli) adlandırma.
   - `sayfa.py`: dış rapor görsellerinde `hata/uyarı` bandının kaldırılması, sağ üst başlığa koyu bar, `kapak_*` etiket temizliği.
2. **Tam doğruluk (Unity `KusBakisi.cs` + 120 bölüm yeniden tarama):**
   - Gece ışığını `kam_###.png` çekiminden **önce** geri yükleme (+ gece görüşü).
   - `GetComponentsInChildren<Etkilesimli>(true)` + `baslangictaAktif` desteği.
   - `g.karartir` + `sonuc != Kaza` geçiş eşyalarının rol/ölçüm kapsamına alınması.
   - `KAM 2` eşyaları için `ekranPx`/`ilkKare` hesabının `kam2`'ye göre yapılması, `kam2_###.png` + K2 frustum eklenmesi ve `#100/#120` `oda/DuvarSol` ışın sorununun giderilmesi.
   - `KayitGeriSar` bölümlerinde (#18, #40, #60, #66, #80, #98) çocuğun görünür olduğu anın çekilmesi.
