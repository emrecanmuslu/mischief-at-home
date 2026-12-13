# Seviye Envanteri (yeni 30 seviye için)

Kaynak: `Assets/_Oyun/Kod/` (çalışma zamanı) ve `Assets/_Oyun/Kod/Editor/SahneKurucu.*.cs` (prefab ve bölüm üreticileri). Değerler koddan alındı (2026-12-14). Koddan okunamayanlar **belirsiz** diye işaretlendi.
Birimler: 1 birim = 1 m. Mobilya ve eşyalarda ön yüz yerel **-z**, kök noktası tabanın ortasıdır. Duvar öğeleri yalnız kameranın gördüğü iki duvara konur: sağ (+x) ve arka (+z).

---

## 0. Kısa sözlük (yer kimlikleri ve olaylar)

| Terim | Anlamı |
|---|---|
| `Konuldu esya → yer` | Eşya bir yuvaya bırakıldı. Ayrıca kapalı kapta kalan eşya için kapanışta da yayınlanır (`kapaliYer`). |
| `Alindi esya (eskiYer)` | Eşya tutuldu ya da kap açıldı. |
| `Dokunuldu esya → durum` | Tıklandı. Durum: `acik`, `kapali`, `kilitli`, `acildi`, `calisti`, `pilsiz`, `doydu`, `fazlaYem`, `hazir`, `ufuruldu`, `cubuksuz`, `oynadi`, saat sayısı (`"9"`). |
| `Kirildi esya` | Kırılgan eşya sert çarptı. |
| `yuksek` / `alcak` | Yuvasız yere bırakılan eşya. Çarpıştırıcısının alt yüzü 1,2 m ve üstündeyse `yuksek`, altındaysa `alcak` yayınlanır. |
| `cocuk` | Çocuğun önündeki "ver" yuvası (serbest, alan 0,4×0,4). |
| `yer` | Odanın zemini (serbest yuva). |

---

## 1. Odalar

Kamera: Cinemachine `CM_EvKamerasi`, FOV 74. Konum her bölümde `kameraYeri` ile verilir (varsayılan (-2,3; 2,5; -2,3)).

### 1.1 Salon — `Prefablar/Oda/Salon`
| Özellik | Değer |
|---|---|
| Ölçü | 5 × 5 m, tavan 2,7 m |
| odaSiniri | `OdaSiniri` = (-2,5; 2,5; -2,5; 2,5) |
| Sabit parçalar | Kapı 0,06×2,0×0,82, konum (2,47; 1,0; -0,36); kapı kolu (2,42; 1,0; -0,68). Pencere 1,4×1,2, konum (1,5; 1,5; 2,48). Süpürgelik. Halı modeli (0,2; 0,002; 0,1). |
| Yuvalar | `yer`: serbest, alan (2,4; 2,4) |
| Hazır mobilya | Yok. Mobilya yerleşimle gelir. |
| Kamera | (-2,3; 2,5; -2,3), "SALON · KAM 1" (`kam.salon`). Kullanan bölümler: S1, S3 (priz), S8. |

### 1.2 CocukOdasi — `Prefablar/Oda/CocukOdasi`
| Özellik | Değer |
|---|---|
| Ölçü | 4 × 4 m (tavan yüksekliği belirsiz) |
| odaSiniri | `CocukOdasiSiniri` = (-2; 2; -2; 2) |
| Sabit parçalar | Kapı (1,97; 1,0; -1,48). Pencere 1,1×1,1, konum (-0,7; 1,55; 1,98). Duvarda yıldız çıkartmaları. |
| Yuvalar | `yer`: alan (2; 2) |
| Kamera | (-1,8; 2,45; -1,8), "ÇOCUK ODASI · KAM 2" (`kam.cocukOdasi`). Kullanan bölümler: S2 (kedi), S10. |

### 1.3 Koridor — `Prefablar/Oda/Koridor`
| Özellik | Değer |
|---|---|
| Ölçü | 2,4 × 5,6 m, tavan 2,7 m |
| odaSiniri | `S04Sinir` = (-1,2; 1,2; -2,8; 2,8) |
| Sabit parçalar | Dış kapı 0,95×2,05, konum (0,1; 1,025; 2,77), kasa ve pirinç kol ile. Paspas 0,85×0,5, konum (0,1; 0,01; 2,45). Yolluk 0,8×3,6, konum (-0,05; ; -0,4). Interkom (0,95; 1,45; 2,78). Işık düğmesi (-0,62; 1,1; 2,79), yalnız süs. Ayna (1,18; 1,6; 1,75). Süpürgelik. |
| Etkileşimli | `disKapi`: (0,1; 1,0; 2,7) noktası. Anahtar kazasında çocuk buraya koşar. |
| Yuvalar | `cizimYeri`: duvar yuvası, konum (1,19; 0,62; 0,75), kalıcı, yarıçap 0,45, kabul {defter}. Sarı çerçeve işareti vardır. `yer`: alan (1,2; 2,8). |
| Karalama | `karalama` (1,2; 0,62; 0,75). Ruj çizgileri (güneş ve çöp adam) ile renkli gökkuşağı burada belirir. `kagitYuvasi` = cizimYeri. |
| Kamera | (-1,0; 2,5; -2,6), "KORİDOR · KAM 3" (`kam.koridor`). Kullanan bölüm: S4. |

### 1.4 Mutfak — `Prefablar/Oda/Mutfak`
| Özellik | Değer |
|---|---|
| Ölçü | 4,5 × 4,5 m, tavan 2,7 m |
| odaSiniri | `MtfSinir` = (-2,25; 2,25; -2,25; 2,25) |
| Sabit parçalar | Arka tezgâh: lavabolu, x 0,65..2,25 aralığında, kök (1,45; 0; 1,93), 1,6×0,86 gövde ve 0,04 tezgâh tahtası (üstü 0,90 m). Köşe dolgusu (1,95; ; 1,49). Baharat rafı: sağ duvarda, (2,15; 1,435; 0,75), 0,2×0,9; yuvası yoktur, üstü `yuksek` sayılır. Fayans şeridi 0,90–1,45 m. Kapı: sağ duvar (2,22; 1,0; -1,72). Pencere (1,45; 1,62; 2,23). Duvar saati: yalnız süs, (-0,1; 2,15; 2,23). Oval halı (-0,7; 0,002; -0,4). |
| Yuvalar | `tezgah`: arka tezgâhta (y 0,90), serbest, alan (0,78; 0,28). `yer`: alan (2,25; 2,25). |
| Kamera | `MtfKamera` (-2,05; 2,5; -2,05), "MUTFAK · KAM 3" (`kam.mutfak`). Kullanan bölümler: S5, S9. |
| Ortak yerleşim | `MtfOrtakYerlesim(tezgah)`. Buzdolabı (-1,85; 0; 1,9). Ocak (-1,1; 0; 1,93). KapakliDolap (-0,1; 0; 2,03). MtfDuvarRafi (-0,1; 1,55; 2,125). Tezgâh `MtfTezgahYeri` (1,95; 0; 0,75), açı 90. Masa (-0,7; 0; -0,4). Sandalye (-0,7; 0; -0,98) açı 180. Sandalye (-1,28; 0; -0,4) açı 270. |
| Yer grupları | Güvenli: buzdolabi1, buzdolabi2, rafA1, rafA2, yuksek, dolapKapali. Alçak: tezgah, dolap, alcak, yer, ocakUstu. Ver yerleri: cocuk, yer, alcak, tezgah, dolap. |

### 1.5 Banyo — `Prefablar/Oda/Banyo`
| Özellik | Değer |
|---|---|
| Ölçü | 3 × 3 m, tavan 2,6 m |
| odaSiniri | `BnySinir` = (-1,5; 1,5; -1,5; 1,5) |
| Sabit parçalar | 50 cm zemin karosu. Görünen duvarların alt 1,2 m'si fayans, üstünde bordür. Kapı: sağ duvarın ön ucu (1,46; 1,0; -0,85). Buzlu pencere (1,05; 1,85; 1,49). Tavan lambası, yalnız süs. |
| Yuvalar | `yer`: alan (1,5; 1,5) |
| Kamera | (-1,3; 2,4; -1,3), "BANYO · KAM 3" (`kam.banyo`). Kullanan bölüm: S6. |

### 1.6 Bahce — `Prefablar/Oda/Bahce` (dış mekân)
| Özellik | Değer |
|---|---|
| Ölçü | 5 × 5 m oynanır. Çim zemin 10 × 10 m. |
| odaSiniri | `BhcSinir` = (-2,5; 2,5; -2,5; 2,5) |
| Sabit parçalar | Evin arka cephesi (+z, iç yüz z 2,5) ve taş temel. Kapı deliği x -1,35..-0,45. Kapı `BhcKapiYeri` (-0,9; 0; 2,5), kolu 1 m'de. Pencere (1,35; 1,8; 2,5). Denizlik üstü 1,355 m. Çatı. Holde halı. Sağda tahta çit (x 2,5), solda ve önde çalılar. Çiçek tarhı (1,4; 0; 2,25). Çamur birikintisi `BhcCamurYeri` (-1,3; 0; -1,2). Musluk `BhcMuslukYeri` (0,15; 0,55; 2,5). Hortum. Fıskiye `BhcFiskiyeYeri` (0,55; 0; 0,35). Köpek kulübesi (-2,0; 0; 1,8), yalnız süs. Mama kabı. Dört yönde boyama manzara. |
| Etkileşimli | `evHalisi` (-0,9; 0; 3,4). `fiskiye`. `kapi`: DokunEsya, açık başlar. `musluk`: DokunEsya ve Kilit; anahtarı muslukKolu, tekSefer. |
| Yuvalar | `yer`: alan (2,4; 2,4). `kapiOnu`: (-0,9; 0; 2,12), yarıçap 0,45, kalıcı, kabul {paspas}. `denizlik`: serbest, (1,35; 1,355; 2,37), alan (0,6; 0,1). `muslukYeri`: duvar yuvası, kalıcı, yarıçap 0,22, kabul {muslukKolu}. |
| Davranış | `BahceSuyu` bileşeni. Ayrıntısı 4.6'da. |
| Kamera | (-2,3; 2,5; -2,3), "BAHÇE · KAM 3" (`kam.bahce`). Kullanan bölüm: S7. |

---

## 2. Prefablar (`Assets/_Oyun/Prefablar/...`)

Kısaltmalar:
- **S** = SurukleEsya (sürüklenebilir). **D** = DokunEsya. **A** = Acilir.
- **Kır.** = kirilgan (kırılabilir).
- Ölçüler, `Buyut` ile büyütülmeden önceki gerçek ölçülerdir. Büyütme oranı ayrıca yazılmıştır.
- `KucukEsya` ile kurulan eşyalarda yaricap = max(x, z)/2, boy = y, izBoyu = max(x, z)×1,2 ve kaldirma = 0,05'tir. Görünen yüzü 11 cm'den küçük olan eşya en çok 1,5 kat büyütülür; tutma küresi en az 13 cm'dir.

### 2.1 Esya

| Prefab | Varsayılan kimlik | Tür | Boyut | Alt yuva / kapak | Kır. | Özel davranış | Yayınladığı olaylar | Kullanıldığı bölüm |
|---|---|---|---|---|---|---|---|---|
| Vazo | `vazo` | S | 0,35 m; yaricap 0,11, boy 0,45; kütle 0,8 | – | Evet | Canak3B profil; Seramik fizik (0,08 / 0,6); renk VazoMavi | Alindi / Konuldu / Kirildi | S1, S3 |
| Anahtar | `anahtar` | S | 15 cm; Buyut 1,4 | – | Hayır | Metal fizik; Kilit deliği açar | Konuldu → delik | S3 (çekmece kilidi), S4 (`evAnahtari`), S10 (pencere kilidi) |
| Pil | `pil` | S | 8 cm; Buyut 1,4 | – | Hayır | Kumanda, fener ya da duvar saatine girer | Konuldu → kumandaPil / fenerPil / saatPil | S1, S10 |
| Kasik | `kasik` | S | 17 cm; Buyut 1,3 | – | Hayır | Takas eşyası (prize girmez) | Konuldu → cocuk | S3 |
| Catal | belirsiz (yalnız elde) | Görsel | – | Tutamak noktası | – | `cocukElinde` olarak verilir | – | S3 |
| Kumanda | `kumanda` | S + Kumanda | Buyut 1,25, kütle 0,15 | `kumandaPil` (yarıçap 0,14, kalıcı, kabul pil) | Hayır | Pilliyken dokunulunca TV açılır | Dokunuldu kumanda → pilsiz / calisti | S1 |
| SigortaKutusu | `sigortaKutusu` (A Kapak) | A + Yakindan (zoom 2) | 0,3 × 0,4 × 0,1 | İçinde `salter` (D, acik = true) | – | Kapak 115° açılır; kamera yaklaşır | sigortaKutusu acik / kapali; salter acik / kapali | S3 |
| Priz | kendisi bir yuva: `priz` (yerleşimde prizA / prizB) | Duvar yuvası | Plaka 0,082; yerden 0,3 m | – | – | Kalıcı, yarıçap 0,2, kabul {kapak1, kapak2}, halka işareti | Konuldu kapakX → prizA | S3 |
| PrizKapagi | `kapak` (yerleşimde kapak1 / kapak2) | S | 0,055; Buyut 1,55, kütle 0,04; yaricap 0,04, boy 0,06, hoplama 1,6 | – | Hayır | – | Konuldu → prizX | S3 |
| KapakKutusu | `kapakKutusu` | D | 0,24 × 0,16 | icindekiler {kapak1, kapak2}, tekSefer | – | Açılınca içindekiler havaya süzülür | Dokunuldu acik | belirsiz (S3 yerleşiminde yok) |
| MasaLambasi | `lamba` | S | yaricap 0,17, boy 0,39 | – | Evet | Komodin kazasında kırılan eşya | Kirildi | S2, S10 |
| KanepeMinderiSol / Sag, KoltukMinderi, YatakYastigi | `yastik` (yerleşimde yastik1/2/3, yatakYastigi) | S | yerindeSabit; kütle 0,3 (yatak 0,45) | – | Hayır | Altına eşya saklanabilir | Alindi / Konuldu | S1, S3, S8, S2, S10 |
| KrdRuj | yok (görsel) | Elde | 13 cm | Tutamak | – | `cocukElinde` | – | S4 |
| KrdBoyaKalemi | `boyaKalemi` | S | 0,15 × 0,032 × 0,09; Buyut 1,35 | – | Hayır | Sırt çantasının içinde | Konuldu → cocuk | S4 |
| KrdResimDefteri | `defter` | S | 0,34 × 0,014 × 0,48 | – | Hayır | Kâğıt fiziği; duvar yuvasına dik asılır | Konuldu → cizimYeri | S4 |
| KrdSirtCantasi | `sirtCantasi` | D | 0,32 × 0,36 × 0,18 | icindekiler {boyaKalemi}, tekSefer | – | Kapak duvara doğru kalkar | Dokunuldu acik | S4 |
| KrdAyakkabiKutusu | `ayakkabiKutusu` | D | 0,42 × 0,15 × 0,28 | icindekiler {topuklu}, tekSefer | – | – | Dokunuldu acik | S4 |
| KrdTopuklu | `topuklu` | S | yaricap 0,12, boy 0,1; Buyut 1,15, kütle 0,4 | – | Hayır | – | Konuldu → cocuk | S4 |
| KrdElCantasi | `elCantasi` | S | 0,3 × 0,2 × 0,12; yaricap 0,15, boy 0,29 | – | Hayır | Kazada pudra bulutu çıkar | Konuldu → cocuk | S4 |
| KrdTerlik | `terlik` (yerleşimde terlik1 / terlik2) | S | 27 cm; yaricap 0,13, boy 0,05, hoplama 2,2 | – | Hayır | Fizik eşyası; çocuk koşarken tekmeler | – | S4 |
| MtfTabure | `tabure` | S | 0,38 × 0,3 × 0,3; kütle 1,2 | – | Hayır | Çocuğun tırmanma aracı | Konuldu → … | S5, S9 |
| MtfUnPaketi | `un` | S | 0,2 × 0,3 × 0,11; kütle 1,0 | – | Evet | Patlarsa "kar" olur | Konuldu / Kirildi | S5 |
| MtfZamanlayici | `zamanlayici` | D | 0,09 × 0,08; tekSefer | – | – | Kurulunca zil çalar | Dokunuldu zamanlayici acik | S5 |
| MtfKavanoz | `kavanoz` | S | Canak3B, 0,26 m; yaricap 0,1, boy 0,3; kütle 1,0 | – | Evet | Seramik fizik | Konuldu / Kirildi | S9 |
| MtfKurabiye | `kurabiye` | S | 0,115 × 0,022 × 0,16; Buyut 1,2; hoplama 1,6 | – | Hayır | Ekmek kutusunun içinde | Konuldu → ver yerleri | S9 |
| MtfEkmekKutusu | `ekmekKutusu` | D | 0,36 × 0,22 × 0,24 | icindekiler {kurabiye}, tekSefer | – | – | Dokunuldu acik | S9 |
| MtfDugmeKapagi | `dugmeKapagi` | S | 0,5 × 0,09 × 0,045; izBoyu 0,5 | – | Hayır | Ocak düğmelerine takılır | Konuldu → ocakDugmesi | S9 |
| MtfMiknatis | `miknatis` | S | 0,06 × 0,08 × 0,016; Buyut 1,4; yerindeSabit | – | Hayır | Mıknatıslı kilidin anahtarı | Konuldu → miknatisKilit | S9 |
| MtfVana | `vana` | D | acik = true, tekSefer | – | – | Kapandıktan sonra açılmaz | Dokunuldu vana kapali | S9 |
| MtfTencere | `tencere` | S | 0,24 × 0,17; kütle 1,0 | – | Hayır | Metal; takırdar | Konuldu → ocakUstu (S9'da kaza) | S5, S9 |
| MtfTahtaKasik | `tahtaKasik` | S | 0,3 m | – | Hayır | Boş arama ödülü | – | S5, S9 |
| MtfElma | `elma` | S | 10 cm; Buyut 1,25; hoplama 2 | – | Hayır | – | – | S5, S9 |
| IsikDugmesi | `isik` | D | 0,085 × 0,12; acik = true | – | – | Ters köşe çözüm: ev kararır | Dokunuldu isik kapali | S6 |
| TirasKopugu | `kopuk` | S + KopukPatlamasi | 0,07 × 0,21; Buyut 1,15; TekEl | – | Hayır | Kazada köpük saçılır | Konuldu / Alindi | S6 |
| BanyoPaspasi | `paspas` | S | 0,5 × 0,018 × 0,75; yerindeSabit, Kucak | – | Hayır | Altında çubuk saklıdır | Alindi | S6 |
| Tabure (banyo) | `tabure` | S | 0,38 × 0,22 × 0,28; kütle 0,8; Kucak | – | Hayır | – | Konuldu → … | S6 |
| Sabun | `sabun` | S | 0,09 × 0,035 × 0,06; Buyut 1,2 | – | Hayır | Kaygan (sürtünme 0,02) | – | S6 |
| TuvaletKagidi | `rulo` (rulo2 / rulo3) | S | 0,11 × 0,1 | – | Hayır | Fizik eşyası | – | S6 |
| BahcePaspas | `paspas` | S | 0,6 × 0,025 × 0,4; izBoyu 0,7 | – | Hayır | – | Konuldu → kapiOnu / cocuk | S7 |
| BahceHavlu | `havlu` | S | 0,32 × 0,075 × 0,24 | – | Hayır | – | Konuldu → cocuk | S7 |
| BahceMuslukKolu | `muslukKolu` | S | 0,13 × 0,022 × 0,09 | – | Hayır | Musluğun Kilit anahtarı | Konuldu → muslukYeri; musluk acik | S7 |
| BahceSaksi1 / 2 | `saksi` (saksi1 / saksi2) | S | yaricap 0,1, boy 0,32; yerindeSabit | – | Evet | Canak3B | Alindi / Kirildi | S7 |
| Sv8BalikYemi | `yem` | S | 0,096 × 0,14; Buyut 1,3 | – | Hayır | – | Konuldu | S8 |
| Sv8Yemlik | `yemlik` | S | 0,5 × 0,06 × 0,11; yaricap 0,25 | Beş bölme (D, tekSefer): bolmeMavi, bolmeKirmizi (açık), bolmeMor, bolmeYesil, bolmeSari (açık) | Hayır | Bölmeler yalnız yemlik yuvadayken anlamlıdır | Dokunuldu bolmeX acik | S8 |
| Sv8KurabiyeKutusu | `kurabiye` | S | 0,21 × 0,116; Metal | – | Hayır | Kazada kapağı fırlar | Konuldu | S10 |
| Sv8GeceLambasi | `geceLambasi` | Etkilesimli (hedef) | 0,082 plaka, yerden 0,3 m | – | – | Dokunulmaz | – | S10 |
| Sv8Fener | `fener` | S + Kumanda | 0,066 × 0,2; Buyut 1,2 | `fenerPil` (yarıçap 0,14, kalıcı, kabul pil) | Hayır | Cam: Televizyon bileşeni `fenerIsigi` | Dokunuldu fener calisti / pilsiz | S10 |
| Sv8DuvarSaati | `saat` | DuvarSaati | 0,3 × 0,3; 7'de durmuş, calma 9 | `saatPil` (duvar yuvası, kalıcı, yarıçap 0,18) | – | Her dokunuş saati +1 ilerletir | Dokunuldu saat "8", "9", … | S10 |
| Sv8PencereKolu | – | Duvar yuvası | 0,05 × 0,1 | `pencereKilidi` (kalıcı, yarıçap 0,2, kabul anahtar) | – | – | Konuldu anahtar → pencereKilidi | S10 |
| Sv8Isaret | `isaret` (yerleşimde verilir, ör. `pencere`) | Görünmez Etkilesimli | – | – | – | Hedef noktası | – | S10 |

### 2.2 Mobilya

| Prefab | Kimlik | Ölçü / yükseklik | Yuvalar ve kapaklar | Not | Bölüm |
|---|---|---|---|---|---|
| Raf | – | Tahta 0,28 × 0,04 × 0,8 | `raf`: kalıcı, yarıçap 0,24, (0; 0,06; -0,17), işaretli | Duvara 1,4 m'ye asılır | S1, S3, S8 |
| Masa | `masa` (Etkilesimli) | KayKit, 0,72 m (yedekte üst 0,695) | – | – | S1, S3, S5, S8, S9 |
| Kanepe | – | KayKit | `kanepe`: serbest, alan (0,7; 0,25) (yedekte (0,82; 0,32), y 0,42) | – | S1, S3, S8 |
| Koltuk, Lamba, Tablo, Kaktus, Dolap | – | KayKit modeli (`MobilyaModeli`) | – | Süs | çeşitli |
| DolapSaksisiz | – | KayKit | `dolap`: serbest, (0,3; 0,5; 0), alan (0,18; 0,2) | – | belirsiz |
| KapakliDolap | `dolapKapagi` (A Kapak, 110°) | 0,7 × 0,95 × 0,42 | `dolapIci`: serbest, alan (0,28; 0,17). `dolap` (üstü, y 0,95): alan (0,33; 0,19). kapaliYer `dolapKapali` | Kapakta çocuk kilidi var; çocuk açamaz | S1, S8, S5, S9, S10 |
| CekmeceliDolap | cekmece1 (üst, `kilit`), cekmece2, cekmece3 (A Çekmece) | 0,8 × 0,78 × 0,42 | Üst çekmecede anahtar deliği `kilit` | Üstü alçak sayılır | S3 |
| Televizyon | `tv` (Televizyon) ve `tvCekmece` (A) | Sehpa 0,9 × 0,45 × 0,42; üstünde tüplü TV | – | Kumandayla ekran renk döngüsüne girer | S1 |
| KediKulesi | `kuleAlti` (Etkilesimli) | 1,5 m; alt kat 0,72, tepe 1,45 | `kule`: serbest, (0,08; 1,5; 0), alan (0,31; 0,25). KediBasamagi (-0,14; 0,74; -0,02) | – | S2, S10 |
| KucukDolap | – | – | `komodin`: serbest, alan (0,2; 0,2) | – | S2 |
| Yatak | `yatakKenari` (Etkilesimli) | – | `yatak`: serbest, alan (0,45; 0,75) | – | S2, S10 |
| OvalHali | – | – | `hali`: y 0,02, alan (0,85; 0,55) | – | S2, S10 |
| MasaLambasi (mobilya), Sandalye, KucukTablo, Yastik | – | KayKit | – | Süs | S2, S4, S5, S9 |
| KrdAyakkabilik | – | 0,8 × 0,55 × 0,32 | Yuva yok; üstü alçak sayılır | Raflarında süs ayakkabılar | S4 |
| KrdPortmanto | – | Tahta 1,66 m, dört kanca | – | Mont ve şemsiye asılı | S4 |
| KrdKonsol | `konsolAlt`, `konsolUst` (A Çekmece) | 0,9 × 0,8 × 0,44 | – | Üstünde anahtar tepsisi | S4 |
| MtfBuzdolabi | `buzdolabi` | 0,7 × 1,75 × 0,62 | `buzdolabi1` (-0,17; 1,75), `buzdolabi2` (0,17; 1,75): nokta yuva, yarıçap 0,18 | Çocuk tabureyle bile yetişemez | S5, S9 |
| MtfOcak | – | 0,6 × 0,9 × 0,6 | `ocakDugmesi`: duvar yuvası, (0; 0,82; -0,335), kalıcı, yarıçap 0,22, kabul {dugmeKapagi}. `ocakUstu`: serbest, alan (0,27; 0,27) | – | S5, S9 |
| MtfDuvarRafi | – | 1,0 × 0,25 tahta (1,55 m'ye asılır) | `rafA1` (-0,22), `rafA2` (0,18): yarıçap 0,19 | Tabure ve dolap üstünden yetişilir | S5, S9 |
| MtfTezgahCekmeceli / MtfTezgahKilitli | mtfCekmece1 (üst), mtfCekmece2, mtfCekmece3 (A) | 1,2 × 0,9 × 0,6 | `tezgah`: alan (0,56; 0,28). Kilitli türde üst çekmecede `miknatisKilit` (anahtar = miknatis) | İç nokta `MtfCekmeceIci(tezgah, aci, 0..2)` ile bulunur | S5 / S9 |
| Lavabo | `lavaboDolabi` (A Kapak) | 0,7 × 0,82 × 0,46 | `lavaboIci`, kapaliYer `lavaboKapali`. `kopukYeri`: nokta, yarıçap 0,13, kabul {kopuk, sise, baloncuk} | Çocuk kilidi yok; çocuk açar | S6 |
| AynaDolabi | `aynaDolabi` (A Kapak) + Yakindan 1,6 | 0,56 × 0,6 × 0,16; altı 1,25 m | `aynaIci` (alan (0,22; 0,05)), kapaliYer `aynaKapali` | Çocuk yetişemez | S6 |
| Kuvet | – | 0,75 × 0,55 × 1,6 | `kuvet`: serbest | Çocuk uzanınca yetişir | S6 |
| Klozet | – | Kapak üstü 0,405 m | `klozet`: alan (0,13; 0,17) | – | S6 |
| CamasirSepeti | – | 0,42 × 0,5 × 0,34 | `sepet`: y 0,47, alan (0,14; 0,1) | – | S6 |
| HavluAskisi | – | Çubuk 0,5 | – | Süs | S6 |
| BanyoRafi | – | 1,55 m'ye asılır | `banyoRafi`: alan (0,06; 0,17) | Çocuk yetişemez | S6 |
| BahceBanki | – | 1,2 m; oturak 0,44 | – | – | S7 |
| BahceKumHavuzu | – | 1,1 × 1,0 × 0,2 | `kum`: alan (0,45; 0,4) | – | S7 |
| BahceCamasirSepeti | – | 0,55 × 0,3 × 0,38 | Yuva yok (havlu için çarpıştırıcı) | – | S7 |
| BahceCamasirIpi | – | 2 m, ip 1,78 m | – | Süs | S7 |
| Sv8Akvaryum | `akvaryum` (Akvaryum) | Sehpa 0,9 × 0,7 × 0,4; kapak üstü 1,25 m | `yemlikYeri`: nokta, (−0,1; 1,25; 0,02), kalıcı, yarıçap 0,24, kabul {yemlik}. Işık düğmesi `akvaryumIsigi` (D, acik = true) | Doğru bölme bolmeYesil | S8 |
| Sv8YemCizelgesi | – | 0,44 × 0,3 | – | Kırmızı ve sarı tikli; bugün = yeşil | S8 |
| Sv8Saksi | `saksi` (Etkilesimli) | Bitkiyle 1,1 m | – | – | S8 |
| Sv8UykuCizelgesi | – | 0,38 × 0,48 | – | İpucu: saat 9 = uyku | S10 |

### 2.3 Oyuncak

| Prefab | Kimlik | Ölçü | Not | Bölüm |
|---|---|---|---|---|
| Kup | `kup` (kup1 / kup2) | 0,18 m; kütle 0,15; Plastik (0,35 / 0,5) | Fizik eşyası | S1, S3, S2, S4, S5, S8, S9, S10 |
| Ayi | `ayi` | yaricap 0,09, boy 0,28; Buyut 1,6; Kumaş | S3'te gizli takas | S3, S8 |
| Yumak | `yumak` | Buyut 1,5; hoplama 2 | Kedi kovalar | S2, S10 |
| Fare | `fare` | Buyut 1,5 | Kedi kovalar | S2 |
| OyuncakKutusu | `oyuncakKutusu` (D, tekSefer) | – | İçinde {fare}; kilidi `sandikKilit`, (0; 0,24; -0,162) | S2 |
| MtfKarKuresi | `karKuresi` | 0,12 × 0,14; Buyut 1,3 | – | S5 |
| BaloncukSisesi | `sise`; çubuk takılınca `baloncuk` | 0,062 × 0,14; Buyut 1,3 | `siseAgzi` (kabul cubuk); KopukPatlamasi (adet 7, güç 0,8) | S6 |
| BaloncukCubugu | `cubuk` | 0,05 × 0,16; Buyut 1,4 | – | S6 |
| LastikOrdek | `ordek` | 0,1 × 0,12 × 0,13; Buyut 1,3; hoplama 2,6 | – | S6 |
| BahceTopu | `top` | 0,26; hoplama 3,2 | – | S7 |
| BahceKova | `kova` | 0,2 × 0,26 | – | S7 |
| BahceKurek | `kurek` | 0,33 | – | S7 |

### 2.4 Karakter
| Prefab | Not |
|---|---|
| Cocuk | Kapsül yüksekliği 1,06, yarıçap 0,24, katman 2. Balon y 1,42'de. Ver yuvası `cocuk`. |
| Kedi | Hayvan `kedi`. BoxCollider 0,2 × 0,4 × 0,5, boy 0,45. Bölümlerde S2'de (hayvan) ve S10'da (süs) kullanılır. |

---

## 3. Çocuk ve kedi

### 3.1 Cocuk (`Cocuk.cs`)
- **Hızlar:** kosmaHizi 1,6, hiz 1,1, kosu 2,3, tekme 2,2. Kaza koşusunun hızı 2,4'tür.
- **Boyutlar:** simgeBoyu 0,2, kucakBoyu 0,52.
- **Yüz yönü:** -z.
- **Erişim:** 1,2 m üstü güvenlidir (`YetismeYuksekligi`). Taburesi olan çocuk tezgâh ya da dolap üstünden 1,55 m'ye kadar çıkar; bu her bölümün geçiş tablosuyla belirlenir.
- **Hareket ve duruş:** `Yerles`, `Dur`, `Yuru(hedef, sure, kosarak, hizCarpani)`, `KalanYol`, `HareketHizi`, `Yavasla`, `KalanSure`, `BakDon`.
- **Kol ve el:** `KollariUzat` (katman 1), `TutmaPozu` (katman 2), `Uzan`.
- **Eşya:** `Tut(prefab)`, `Al(e, bitti)` (y > 0,35 ise AlTekEl, değilse AlIkiEl ya da Incele; ardından Kucak), `ElindekiniAt`.
- **Tepkiler:**
  - `Zipla`: Zipla sesi.
  - `Saskin`: "?" balonu ve Tepki sesi.
  - `Niyetlen`: Kikir.
  - `Reddet`: Ret sesi, baş sallar.
  - `Itele`, `Kikir`.
- **Balon:** `Niyet`, `BalonGizle`, `BalonSalla`, `GeriSayim`.
- **Yürürken:** çarptığı eşyayı tekmeler.
- **Animator durumları:** Bosta, Yuru, Kos, Uzan, Zipla, Kikir, Saskin, AlIkiEl, AlTekEl, Kucak, Incele. Döngüde çalanlar: Bosta, Yuru, Kos, Uzan, Kucak.
- **Klipler** (`Modeller/Cocuk/Animasyonlar/`):
  - Cocuk@AlIkiEl (Mixamo Picking Up)
  - Cocuk@AlTekEl (Picking Up Object)
  - Cocuk@Bosta
  - Cocuk@Incele (Lifting)
  - Cocuk@Kikir
  - Cocuk@Kos
  - Cocuk@Kucak (Box Idle)
  - Cocuk@Saskin
  - Cocuk@Uzan
  - Cocuk@Yuru
  - Cocuk@Zipla
  - KolUzat.anim: katman 1 "Kollar"
  - Tut.anim: katman 2, sağ el

### 3.2 Kedi (`Hayvan.cs`)
- **Alanlar:** hiz 2,6, oyuncaklar {yumak, fare}, sicrama 0,9.
- **Animator durumları:** Bosta, Yuru, Kos, Zipla, Pati.
- **Model klipleri:** Bosta, Yuru, Kos, Zipla, Pati, Otur, Oturuyor, Yalan, Uyu.
- **Yöntemler:**
  - `Kabar()`: KediTisla sesi.
  - `Kac(nokta)`: durumda `hayvan` / `hayvanHedef` verilince çağrılır.
  - `Kovala`: bir oyuncak "Konuldu" olunca o oyuncağın peşine düşer.
- **Kurallar:** y > 0,15 yüksek sayılır. Küçük yüzeyde (extents ≤ 0,45) ortalanır. Ara sıçrama noktası `KediBasamagi`'dır.

---

## 4. Seviye motoru kuralları (`BolumYoneticisi` ve bileşenler)

### 4.1 Kurulum
1. Kamera yerleşir.
2. Oda ve yerleşimler kurulur. Her yerleşimde kimlik, renk (alfa 0 ise prefab rengi kalır) ve `kilitli` uygulanır.
3. `odaSiniri` eşyalara verilir.
4. NavMesh kurulur: yarıçap 0,28, boy 1,2, tırmanma 0,12, eğim 30, voksel 0,05.
5. Çocuk yerleşir; `cocukElinde` varsa `Tut` ile eline verilir.

### 4.2 BolumVerisi alanları
- **Genel:** tur (Sirali / Zamanli / Zincirleme), gorev, gorevSimge, bitisYazisi, oda.
- **Kamera ve sınır:** kameraYeri, kameraAdi, odaSiniri.
- **Yerleşim ve başlangıç:** yerlesimler[], cocukYeri, cocukAci, cocukElinde, ilkDurum.
- **Akış:** durumlar[], kazalar[].

**Durum:**
- Hedef ve hareket: kimlik, niyetSimge, niyetRenk (varsayılan (0,85; 0,44; 0,31)), hedef, yaklasma (0,75), kosar, hizCarpani (1).
- Varış: varinca (Bekle / Basari / Kaza).
- Ağır çekim: agirCekim (saniye; hep 20 kullanılıyor), agirCekimMesafe (1,4).
- Hayvan: hayvan, hayvanHedef.
- Süre: sure (Zamanli), sureDolunca.
- Geçişler: gecisler[].
- İpucu: ipucuEsya, ipucuYer, ipucuAdimlari[], ipucuYazisi. `IpucuAdim(esya, yer, yazi)`; esya alanına "a|b" biçiminde seçenek yazılabilir.
- Plan: planYazisi.

**Gecis:**
- Eşleşme: olay, esya, yer (boşsa herhangi bir yer).
- Sonuç: sonuc (SonrakiDurum / Basari / Kaza), sonraki, kaza.
- Bayraklar: gizli, hemen, karartir, alir, erken.

**Kaza:** kimlik, yazi, kirilan, nereye (boşsa kirilan kullanılır), yaklasma (0,55), efekt (Yok / Sigorta / KediKabarir / Cizim).

### 4.3 Akış
- **DurumaGir:**
  - Önce hazır geçişlere bakılır (0,6 sn gecikmeyle).
  - `hayvan` varsa `Kac` çağrılır.
  - Niyet balonu gösterilir; `planYazisi` varsa plan bildirimi çıkar.
  - Çocuk Niyetlen yapar, 1,4 sn sonra yola çıkar.
- **Yola:** Çocuk hedefin `Yaklasma` noktasına yürür (nesnenin çocuğa bakan yanında, yerde).
- **Ağır çekim:** Hedefe `agirCekimMesafe` kadar yaklaşınca başlar. Son 5 sn geri sayılır; süre dolunca `sureDolunca` kazası olur. Hedef kırılgansa çocuğun kolları uzanır.
- **Vardi:**
  - Önce Uzan oynar.
  - Bekleyen kaza varsa 0,6 sn sonra gerçekleşir.
  - `Basari` ise 0,5 sn sonra.
  - `Kaza` ise ya da `sure > 0` ise `sureDolunca` kazası.
- **Yanlış yer kazası:** `hemen` ise ya da ağır çekim sırasındaysa 0,9 sn içinde olur; değilse çocuk varınca olur. Oyuncu eşyayı geri alarak ya da yeniden dokunarak düzeltebilir.
- **erken:** Çocuk şaşırır (Saskin), 1,3 sn sonra yoluna devam eder. Durum başına bir kez çalışır. Eşya yerinde kalırsa sonraki durumda sayılır.
- **Hedef taşınırsa:** Çocuk hedefin yeni yerine yönelir.
- **Kirildi:** İlgili eşya için bir "kirildi" kazası varsa o kaza olur; yoksa yalnız Hasar sayılır.
- **Uygula:**
  - SonrakiDurum: Saskin, 1 sn sonra yeni durum.
  - Basari + `alir`: çocuk gidip eşyayı alır.
  - Basari: Saskin, ElindekiniAt, 0,9 sn sonra Kikir.
  - Kaza: KazaYap.
- **KazaYap:** Çocuk 2,4 hızla koşar, Zipla yapar, efekt oynar. `kirilan` varsa o eşya fırlar; yoksa toz çıkar.
  - Sigorta efekti: kıvılcım ve karartma.
  - KediKabarir efekti: kedi kabarır.
  - Cizim: sarsıntı yoktur; `Karalama` çizer.
- **Kalıcı durumlar:** "acik", "kapali", "acildi", "doydu". Motor `sonYer` / `sonDurum` dünya hafızasını tutar.
- **CocukTepkisi:** Geçerli durumda `yer == "cocuk"` olan bir Konuldu geçişi varsa çocuk eşyayı alır ("Aldı!"). Yoksa reddeder: başını sallar, eşyayı yana fırlatır, eşya kırılmaz.
- **Yıldız (en çok 3):**
  - 1 yıldız temel.
  - +1 ipucu kullanılmadıysa.
  - +1 temiz ev (kaza 0, hasar 0, bedel yok); `karartir` geçişi bunu alır.
  - +1 gizli çözüm.
- **İpucu:** Tek basışta eşya ve yer parlar, noktalı yol çizilir. Eşya kapalı bir kaptaysa önce kap parlar. Adımlı ipucunda her adım tamamlanınca (`AdimTamam`) sonrakine geçilir.

### 4.4 SurukleEsya kuralları
- **Varsayılanlar:** kaldirma 0,12, yaricap 0,24, boy 0,8, izBoyu 0,8, yercekimi 1, enCokFirlatma 9, hoplama 2,6, kirilmaHizi 3,6.
- **Olay yayımı:**
  - Başlangıç yerine 0,3 m'den yakın bırakılırsa olay yayınlanmaz.
  - `Alindi` tutulunca yayınlanır (eski yuvanın kimliğiyle ya da yer boş).
  - `Konuldu` yuvaya oturunca yayınlanır.
  - `Kirildi` kırılgan eşya `kirilmaHizi` üstünde çarpınca yayınlanır. Koruma süresi içinde ve itilmede kırılma olmaz.
- **Yakalama:** Kabul eden bir nokta yuva ekranda parmağa yaklaşık 1,1 cm yakınsa eşya oraya kayar.
- **Kapak bekleme:** Eşya kapalı bir Acilir üstünde 0,5 sn tutulursa kap kendiliğinden açılır.
- **Tutuş:** `TutusTuru` Otomatik / TekEl / Kucak. Otomatikte boy > 0,2 ya da yaricap > 0,12 ise kucakta taşınır.
- **Sesler:** Kırılgan eşya CarpmaSeramik, öbürleri CarpmaPlastik çalar. Kırılınca Kaza sesi çalar (erişim 22).

### 4.5 Yuva kuralları
- **Alanlar:** kabul[] (boşsa hepsi), yaricap 0,5, serbest, alan (1; 1), kalici, duvar, isaret.
- **Nokta yuva:** Eşya ile yuva arasındaki y farkı 0,25'ten fazlaysa kabul etmez.
- **Öncelik:** Nokta yuva serbestten önce gelir; serbestler arasında küçük alan önce gelir.
- **Mıknatıs:** Yuva y ≥ 0,2 olmalı. Eşya yuvanın 0,15 altı ile 0,8 üstü arasında, yatayda en çok 0,3 uzakta olmalı.
- **Duvar yuvası:** Derinlik -0,15..0,75 arasında, yüzey boyunca uzaklık yaricap'tan az olmalı.

### 4.6 Etkileşim bileşenleri
- **DokunEsya:** acik, acikGorunum / kapaliGorunum, tekSefer, icindekiler[] (cikisMesafe 0,16, cikisAraligi 0,12). Dokununca "acik" / "kapali" yayınlar; Kilit kapalıysa "kilitli". Açılınca içindekiler havada süzülür. Ses: içindekiler varsa Kapak, yoksa Tik.
- **Acilir:**
  - Alanlar: Cekmece / Kapak, acikKayma (0; 0; 0,22), acikDonus (0; -105; 0), icMerkez, icBoyut (0,3; 0,15; 0,3), icYuva, kapaliYer, sure 0,35.
  - Kapanınca içindeki her eşya için `Konuldu e → kapaliYer` yayınlanır; açılınca `Alindi e kapaliYer`.
  - Çekmece açılınca içindekiler havaya kalkar ve kamera yakın bakar.
  - Menteşe kameraya göre seçilir.
- **Kilit:** anahtar ("anahtar"), delik (Yuva), kapali = true. Anahtar deliğe konunca `Dokunuldu delik.kimlik "acildi"` yayınlanır ve kilit takırdar. Kurulum: `KilitTak(sahip, on, yer, delikKimlik)` (delik yarıçapı 0,16, duvar yuvası, kalıcı).
- **Kumanda:** pilYuva, pil, pilli, televizyon. Dokununca pilsizse "pilsiz", pilliyse "calisti" yayınlar ve hedef Televizyon'u açar.
- **Televizyon:** `ekran` Kutu3B. `Ac()` ile renk döngüsüne girer.
- **Akvaryum:**
  - Yemlik yuvadayken bir "bolme*" açılırsa: doğru bölme "doydu", yanlış bölme "fazlaYem" yayınlar (su bulanır).
  - Işık kapalıyken balıklar uyur.
- **DuvarSaati:** Pilliyken her dokunuş saati +1 yapar ve saat sayısını yayınlar; pilsizse "pilsiz".
- **BahceSuyu:**
  - Çocuk çamurlu başlar.
  - `musluk acik` gelince fıskiye döner.
  - Çocuk fıskiyeye 0,95 m'den yakın durursa 3,2 sn oynar, sonra `fiskiye "oynadi"` yayınlanır.
  - Islakken damlar; paspasa 0,4 m'den yakın olunca damlama durur.
  - Kapı kapatılırsa çocuk 0,85 m'ye gelince açar (en çok 12 sn izlenir).
- **BaloncukSisesi:** cubukYuva, cubuk, hazirKimlik "baloncuk", bekleme 0,8.
  - Çubuk takılınca kimlik "baloncuk" olur ve "hazir" yayınlanır.
  - Dokununca "ufuruldu" yayınlanır; çubuk yoksa "cubuksuz".
- **Karalama:** kagitYuvasi, kalem "boyaKalemi", kazaHizi 2,4. Kazada `nereye` olarak seçilince çizer; kalem çocuğa verilmişse renkli çizgiler de çıkar.
- **Yakindan:** bakis, zoom 2. Açılınca kamera yaklaşır.
- **KopukPatlamasi:** renk (0,97; 0,97; 0,95), adet 9, guc 1. Kazada köpük saçar ve Firlat sesini perde 0,55 ile çalar.

---

## 5. Mevcut 10 seviye

Listedeki sıra: `{ b1, b3, b2, b4, b5, b6, b7, b8, b9, b10 }`. Bu yüzden Bolum03 (kedi) 2. sırada, Bolum02 (priz) 3. sırada oynanır.
Harita grupları (`VarsayilanGruplar`):

| Grup | Ad | Seviye sayısı | Renk |
|---|---|---|---|
| 1 | "Yaramazlık Başlıyor" | 5 | turuncu |
| 2 | "Evin Her Köşesi" | 5 | çamgöbeği |
| 3 | "Büyük Plan" | 5 | mor |

| Sıra | Kurucu | Oda | Tür | Görev simgesi | Özet (doğru / gizli / ters köşe) | Durumlar |
|---|---|---|---|---|---|---|
| 1 | Bolum01 | Salon | belirsiz (tek durum) | vazo | Vazoyu rafa ya da yükseğe kaldır. Kapalı dolaba da konabilir. Gizli: kumandaya pil tak, TV'yi aç; çocuk çizgi filme koşar. | vazo → cizgifilm |
| 2 | Bolum03 | CocukOdasi | Sirali | kedi | Yumağı ya da fareyi kule tepesine koy; kedi yukarı çıkar. Gizli: kilitli oyuncak kutusundaki fareyi çocuğa ver. Kedi `Kac` ile kaçar. | kedi → yukarida |
| 3 | Bolum02 | Salon | Zincirleme | priz | Elinde çatal var. Prize kapak tak; çocuk öbür prize yönelir, ona da tak. Ters köşe: şalteri kapat (ev kararır). Gizli: ayıyı ver ya da kaşıkla takas et. İpucu adımları: anahtar → kilit, sonra kapak1\|kapak2 → prizA. | prizA → prizB |
| 4 | Seviye04 | Koridor | Sirali | ruj | Defteri çizim yerine as, sonra boya kalemini ver. Gizli: topukluları ver. Kaza: el çantası ya da ev anahtarı vermek. | duvar → kagit |
| 5 | Seviye05 | Mutfak | Zamanli (sure 9) | un | Tabureyi güvenli yere kaldır. Alternatif: unu buzdolabına ya da kapalı dolaba kaldır. Gizli: kar küresini ver; zamanlayıcıyı kur (masum). | tabure → yetisemedi / masum |
| 6 | Seviye06 | Banyo | Zincirleme | kopuk | Köpüğü aynalı dolaba ya da rafa kaldır, sonra çubuğu şişeye takıp baloncuğu ver. Gizli: baloncuk üfle. Ters köşe: ışığı söndür (karartir). | kopuk → tabure → kovala |
| 7 | Seviye07 | Bahce | Sirali | ev | Musluk kolunu tak, sonra paspası kapının önüne koy. Gizli: ıslak çocuğa havluyu ver. Kaza: kapıyı kapatmak. | eve → su → islak → silin |
| 8 | Seviye08 | Salon | Zincirleme | balik | Yemliği kapağa koy, yeşil bölmeyi aç. Ara adım: yem kutusunu yükseğe kaldır (saksı durumuna geçer). Gizli: akvaryum ışığını söndür. | yem → saksi → doydu / uyuyor |
| 9 | Seviye09 | Mutfak | Zincirleme (3 adım) | kurabiye | Kavanozu yükseğe kaldır, tabureyi kaldır, düğme kapağını tak (mıknatıslı kilit). Ters köşe: vanayı kapat. Gizli: kurabiyeyi ver. Dal: kavanoz kapalı dolaba konursa doğrudan ocak adımına geçilir. | kavanoz → tabure → ocak |
| 10 | Seviye10 | CocukOdasi | Zincirleme (final) | ay | Kurabiye kutusunu kuleye kaldır, anahtarı pencere kilidine tak, pili fenere takıp feneri yak. Gizli: pili saate tak, saati 9'a getir. | kurabiye → pencere → lamba / uyku |

Ayrıntılı çocuk ve kamera konumları:

| Sıra | Kamera | Çocuk konumu / açısı | Elinde |
|---|---|---|---|
| 1 | (-2,3; 2,5; -2,3) | (0,05; 0; 1,05) / 150 | – |
| 2 | (-1,8; 2,45; -1,8) | (-1,2; 0; -0,6) / 30 | – |
| 3 | Salon varsayılanı | (-0,9; 0; 1,1) / 110 | Catal |
| 4 | (-1,0; 2,5; -2,6) | (-0,35; 0; -1,2) / 38 | KrdRuj |
| 5 | (-2,05; 2,5; -2,05) | (0,7; 0; -1,4) / 166 | – |
| 6 | (-1,3; 2,4; -1,3) | (0,9; 0; -0,7) / 331 | – |
| 7 | (-2,3; 2,5; -2,3) | (-1,3; 0; -1,2) / 8 | – |
| 8 | (-2,3; 2,5; -2,3) | (-1,1; 0; -0,7) / 59 | – |
| 9 | (-2,05; 2,5; -2,05) | (0,8; 0; -1,5) / 124 | – |
| 10 | (-1,8; 2,45; -1,8) | (0,9; 0; -1,2) / 325 | – |

Ağır çekim hep 20 sn'dir. `agirCekimMesafe` çoğunlukla 2,5'tir; istisnalar: S5 1,3, S6 kopuk 2,0, S6 tabure 1,2.

### 5.1 Simgeler
**Kullanım:** `Sprite_("Simgeler/<ad>")` yolu `Assets/_Oyun/Arayuz/Doku/Simgeler/<ad>.png` dosyasını yükler. Yeni simge önce sprite olarak içe alınmalıdır (`SpriteAyarlaYol`).

**`Simgeler/` klasöründeki png'ler (34):** ampul, asagi, ay, balik, baloncuk, bilgi, cark, dil, dur, el, ev, harita, kalkan, kalp, kapat, kedi, kilit, kopuk, kurabiye, muzik, ok, oynat, priz, ruj, saksi, ses, sessiz, tabure, tekrar, titresim, un, vazo, yildiz, yumak.

**Bölümlerde kullanılanlar:**
- Görev simgesi ya da niyet balonu: vazo, kalp, priz, kedi, ruj, un, kurabiye, kopuk, baloncuk, tabure, ev, balik, saksi, ay, yildiz, ampul.
- Arayüzde: kalp, yildiz, harita, cark, dur, vazo, ampul, tekrar, ev, asagi.
- Yedek simge: `MtfSimge` için kurabiye, `Sv8Simge` için kalp.

**Bölümlerde henüz kullanılmayanlar:** bilgi, dil, el, kalkan, kapat, kilit, muzik, ok, oynat, ses, sessiz, titresim, yumak (bir kısmı arayüzde kullanılıyor olabilir).

---

## 6. Ses, efekt ve editör yardımcıları

### 6.1 Ses (`Ses.cs`)
- **Türler** (`Ses.Tur`): Bas, Tik, Yildiz, Odul, Basari, Kaza, Firlat, Sur, Birak, CarpmaSeramik, CarpmaPlastik, Adim, Kikir, Kedi, KediTisla, Sigorta, AgirCekim, GeriSayim, Kapak, Konfeti, Isilti, Zipla, Ret, Tepki.
- **Klipler:** `Resources/Sesler/<Tur>/` klasöründedir. Birden çok klip varsa rastgele seçilir; aynısı art arda çalmaz. Kaynak: Kenney (CC0).
- **İmzalar:**
  - `Ses.Cal(Tur tur, float ses = 1, float perde = 1)`: 2B.
  - `Ses.Cal3B(Tur tur, Vector3 konum, float ses = 1, float perde = 1, float erisim = 14f)`: havuzda 10 kaynak, Logarithmic, minDistance 1,2. Ağır çekimde perde düşer.

### 6.2 Efekt
- `Parcacik.Sac(Vector3 merkez, Color renk, int adet = 12, float guc = 1f)`: havuzlu Kutu3B parçaları.
- `KopukEfekti.Patlat(Vector3 merkez, Color renk, int adet = 9, float guc = 1)`.
- `KopukEfekti.Ufle(Transform/Vector3 agiz, int adet = 8)`: parametre tipi belirsiz.
- `KopukPatlamasi` (bileşen): bkz. 4.6.
- `Canak3B`: profil döndürmeyle mesh üretir. Alanlar: `profil` Vector2[] (x yarıçap, y yükseklik), dilim 28, renk, golgeVer; ardından `Kur()`.
- `MeshUretici.Kabart(cevre, merkez, kalinlik, kenar, adim)`: organik leke üretir (çamur gibi; disk değil).

### 6.3 Editör yardımcıları (`Yaramaz.Editor.SahneKurucu`, partial)

| İmza | İş |
|---|---|
| `const string Kok = "Assets/_Oyun"`, `PrefabKok = Kok + "/Prefablar"` | Kök yollar |
| `static Transform Bos(string ad, Transform ust, Vector3 yer, int katman)` | Boş çocuk nesne |
| `static Kutu3B Kutu(Transform ust, string ad, Vector3 boyut, float kose, Kutu3B.Malzeme m, Color renk, Vector3 yer, bool golge = false)` | Yuvarlak köşeli kutu. Malzeme: Plastik / Ahsap / Duz / Ozel. Çarpışma için `carpisma = true; Kur()`. |
| `static Sprite Sprite_(string ad)` | `{Kok}/Arayuz/Doku/{ad}.png` |
| `static GameObject Prefab(string yol)` | `{PrefabKok}/{yol}.prefab` yükler |
| `static GameObject Kaydet(Transform kok, string yol)` | Prefab olarak kaydeder |
| `static void Carpisma(Transform kok, params string[] haric)` | Ad ön ekiyle hariç tutulanlar dışındaki her Kutu3B'yi çarpıştırıcı yapar |
| `static Rigidbody Govde(Transform t, float kutle)` | linearDamping 0,1, angularDamping 0,6, NavMeshModifier ignore |
| `static void Govde(Transform k, float w, float h, float d, Color renk, params float[] aralar)` | İçi boş dolap gövdesi |
| `static PhysicsMaterial FizikMalzemesi(string ad, float sekme, float surtunme)` | Kullanılanlar: Seramik (0,08 / 0,6), Plastik (0,35 / 0,5), Metal (0,2 / 0,5), Kumas (0,05 / 0,9), Kagit (0,05 / 0,8), Lastik (0,55 / 0,6), Sabun (0,1 / 0,02), MtfAhsap (0,1 / 0,7) |
| `static T Ekle<T>(Transform kok, string ad, Vector3 yer)` | Bileşenli çocuk nesne (Yuva, Etkilesimli…) |
| `static SurukleEsya KucukEsya(Transform k, string kimlik, Vector3 merkez, Vector3 boyut, float tutma, float kutle, PhysicsMaterial fizik, Color parca)` | Küçük sürüklenebilir eşya. Kutu çarpıştırıcı, tutma küresi ve Rigidbody ekler. |
| `Buyut(Transform k, float f, float kutle)` | Kökü ve sürükleme ölçülerini aynı oranda büyütür |
| `static Acilir Cekmece(Transform k, string kimlik, float w, float d, float y0, float h, Color renk)` | Çekmece |
| `static Kilit KilitTak(GameObject sahip, Transform on, Vector3 yer, string delikKimlik)` | Anahtar deliği |
| `BnyKapak(k, w, h, d, alt, renk, kimlik, kapaliYer, icKimlik, icY, icAlan, icMerkez, icBoyut)` | Menteşeli kapak, iç yuvasıyla |
| `MobilyaModeli(Transform ust, string ad, Vector3 yer, float aci, bool statik = true)` | KayKit `Modeller/Mobilya/{ad}.fbx`, MeshCollider ile |
| `Minder(string ad, string kimlik, Vector3 mobilya, float aci = 0, float kalk = 0)` → Yerlesim | Minder yerleşimi |
| `MtfCekmeceIci(tezgah, aci, cekmece, x, z, yEk)` | Tezgâh çekmecesinin içindeki dünya noktası |
| `MtfG(esya, yer, sonuc, sonraki, kaza, hemen, gizli, alir)`, `MtfHepsi(liste, esya, yerler[], …)`, `BnyKoy(esya, yer, kaza, hemen)` | Geçiş kısayolları |
| `Resim(ust, ad, yer, boy, isik)`, `PencereSusu(oda, manzara, on, boy, perde)` | Süs resimleri |
| `Sv8Halka(ust, yer, olcek)`, `MtfIsaret(yuva, boy)` | İpucu işaretleri (halka sprite / sarı plaka) |

**Kurulum sırası** (`IcerikKur`):
1. SalonKur, RafKur, MasaKur, KanepeKur, VazoKur, KupKur, CocukKur, SusleriKur
2. YeniPrefablariKur (içinde KesifPrefablariKur var)
3. Seviye04Prefablari, MutfakPrefablari, BanyoPrefablari, BahcePrefablari, Seviye08_10Prefablari
4. BolumleriKur

### 6.4 Tam eşya üretici örneği (`S04TerlikKur`)
```csharp
static void S04TerlikKur()
{
    var k = new GameObject("Terlik").transform;
    Kutu(k, "Taban", new Vector3(0.1f, 0.025f, 0.27f), 0.4f, KM.Duz, new Color(0.80f, 0.74f, 0.62f), new Vector3(0, 0.0125f, 0), true);
    Kutu(k, "Bant", new Vector3(0.108f, 0.04f, 0.09f), 0.45f, KM.Duz, new Color(0.42f, 0.55f, 0.66f), new Vector3(0, 0.035f, -0.06f), true);
    var col = k.gameObject.AddComponent<BoxCollider>(); col.center = new Vector3(0, 0.025f, 0); col.size = new Vector3(0.1f, 0.05f, 0.27f);
    col.sharedMaterial = FizikMalzemesi("Kumas", 0.05f, 0.9f);
    var tut = k.gameObject.AddComponent<SphereCollider>(); tut.isTrigger = true; tut.center = new Vector3(0, 0.03f, 0); tut.radius = 0.15f;
    Govde(k, 0.15f);
    var su = k.gameObject.AddComponent<SurukleEsya>(); su.kimlik = "terlik"; su.yaricap = 0.13f; su.boy = 0.05f; su.izBoyu = 0.3f; su.kaldirma = 0.05f;
    su.parcaRengi = new Color(0.42f, 0.55f, 0.66f); su.hoplama = 2.2f; su.odaSiniri = S04Sinir;
    Kaydet(k, "Esya/KrdTerlik");
}
```
Daha kısa yol `KucukEsya` ile: `var s = KucukEsya(k, "kimlik", merkez, boyut, tutma, kutle, FizikMalzemesi(...), renk); Buyut(k, 1.3f, kutle); Kaydet(k, "Esya/Ad");`

### 6.5 Yeni seviye ekleme notları
- Prefab adları çakışmasın diye ön ek kullanılır: Krd, Mtf, Bny, Bhc, Sv8.
- Bölüm verisi `BolumleriKur` içinde `liste.bolumler` dizisine eklenir.
- Ekranda görünen her metin `new Metin("anahtar", "Türkçe")` ile yazılır.
- Kırılgan hedefe her zaman bir `kirildi` kazası eklenir.
- Yanlış yerler için hem nokta yuva kimliği hem `alcak` / `yuksek` ele alınır.
- Doğru eşya erken gelebiliyorsa geçişe `erken = true` konur.
