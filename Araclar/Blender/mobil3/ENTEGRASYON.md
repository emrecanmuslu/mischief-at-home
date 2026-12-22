# mobil3 — Unity entegrasyon notu (2026-12-22)

Bu klasördeki modeller **Assets'e konmadı**. Unity ajanı FBX'leri `Assets/_Oyun/Modeller/Esya/` altına kopyalayıp aşağıdaki satırları günceller.
Üretim: `blender -b --factory-startup --python Araclar/Blender/mobil3/uret_*.py` (ortak yardımcılar `ortak.py`). Önizlemeler `onizleme/`.

**Ortak eksen sözleşmesi** (bütün FBX'ler; `acilir_yardimci` ile aynı, `bake_space_transform=False`):
- Blender'da ön **-Y**, taban z = 0. `ModelEkle` kökü 180° döndürdüğü için Unity'de modelin yerel önü **-z**, Blender +X → Unity +x, Blender +Z → Unity +y.
- Renk yuvası = nesne adı (ilk `.`'ya kadar), nesne başına tek malzeme. `.001` ekli adlar aynı yuvadır (ör. çift kanatlı veranda).
- Hiçbir parçada açık kenar ya da ters normal yok (`ortak.denetle`). Çakışma denetimi `ortak.cakisma` ile yapıldı; kalan temaslar yalnız bilerek yapılmış bağlantılar (kol/rozet, düğme/kumaş vb.).

---

## 1. Kapılar — `Kapi_Ic_082.fbx`, `Kapi_Ic_085.fbx`, `Kapi_Dis_095.fbx`, `Kapi_Dis_088_Bahce.fbx`, `Kapi_Veranda_150.fbx`

| FBX | Yerine geçtiği | Kod satırı | Üçgen |
|---|---|---|---|
| Kapi_Ic_082 | iç kapı levhası `Kapi` 0,06×2,0×0,82 + `KapiKasa` 0,04×2,08×0,94 + `KapiKolu` | `SahneKurucu.Banyo.cs:79-81` (Oda/Banyo), `Dunya23Oda.cs:137-141` (D23Kapi), `SahneKurucu.Icerik.cs:94` (Oda/Salon) | 3180 |
| Kapi_Ic_085 | aynı, kanat 0,85 | `SahneKurucu.Bolumler.cs:246` (Oda/CocukOdasi), `SahneKurucu.Mutfak.cs:85` (Oda/Mutfak) | 3180 |
| Kapi_Dis_095 | `DisKapiKanat` > `DisKapi` 0,95×2,05 + `KapiPanoUst/Alt`, `KapiKolu`, `KapiDurbunu`, `KapiKasaSol/Sag/Ust` | `SahneKurucu.Seviye04.cs:53-77` (Oda/Koridor) | 4252 |
| Kapi_Dis_088_Bahce | bahçe kapısı `Kanat` 0,88×2,03 (KapiKapali/KapiAcik, DokunEsya) | `SahneKurucu.Bahce.cs:210-223` | 3444 |
| Kapi_Veranda_150 | `VerandaKapisi` 1,5×2,03 (KX0 -1,25 … KX1 0,25) | `Dunya23Oda.cs:608` | 5544 (iki kanat; sınırın biraz üstünde) |

**Kök / pivot:** zeminde, kapı boşluğunun **ortası**, **duvarın orta düzlemi** (Unity yerel z = 0). Kasa derinliği = duvar kalınlığı 0,30 m (z −0,15…+0,15; pervazlarla ±0,177).
**Duvarda gerçek boşluk gerekir:** kaba boşluk = `kanat genişliği + 2×0,028` × `kanat yüksekliği + 0,028` (iç 0,82 → 0,876×2,028; 0,85 → 0,906×2,028; dış 0,95 → 1,006×2,078; bahçe 0,88 → 0,936×2,058; veranda 1,50 → 1,556×2,058). Eski kapılar dolu duvarın yüzüne yapışık levhaydı; yeni kasayı dolu duvara koyarsanız kanat duvarın içine girer. Koridor'da (Seviye04) boşluk şu an 0,95×2,05 (x −0,375…0,575): duvar parçalarını 1,006×2,078'e açın; kök (0,1; 0; 2,95).

**Nesneler (FBX'te):**
- `KapiKasa`: kasa, kapı pervazı (stop) ve iki yüzdeki pervazlar (alt köşe takozu + üst taç). Statik.
- `Menteseler`: menteşe boğumları, mentese ekseninde, statik. Renk: mat metal (0,78; 0,74; 0,66).
- `Kapi` (veranda: `KapiSol` + `KapiSag`): **kanat**. **Orijini mentese ekseninde, zeminde.** Kanadın alt boşluğu 8 mm, yan/üst boşluk 3 mm.
  Çocukları (kanatla döner): `KapiPano` (gömme pano yüzeyi, kanat renginin ×0,9'u), `KapiCam` (bahçe/veranda; **saydam malzeme**, α≈0,35), `KapiKolu` (iki yüzde kol + rozet, pirinç), `KapiKilit` (koyu: anahtar deliği/silindir/dürbün camı), dış kapıda ayrıca `KapiDurbunu` (pirinç) ve `KapiTekmelik` (pirinç tekme sacı).
- Unity yerel mentese noktaları (köke göre, x, y, z): Ic_082 (−0,4115; 0; −0,148), Ic_085 (−0,4265; 0; −0,148), Dis_095 (−0,4765; 0; −0,148), Bahce (−0,4415; 0; +0,148), Veranda Sol (−0,753; 0; +0,148), Sağ (+0,753; 0; +0,148).

**Mentese ve açılma yönü:**
- Menteşe **solda (−x)**. Sağdan menteşeli kapı gerekiyorsa kökü `scale.x = −1` ile aynalayın (kol da yer değiştirir).
- İç kapılar ve dış kapı (Kapi_Dis_095): kanat **ön yüzde (−z)** durur, **−z yönüne** açılır. Unity'de yerel +y dönüşü kanadı −z'ye çevirir → **pozitif açı**.
- **"Evin dış kapıları her zaman içeriye doğru açılır."** Modeli, ön yüzü (−z) **evin içine** bakacak şekilde yerleştirin. Koridor'da (oda içi z < 2,8, sahanlık z > 3,1) kök açısı 0 iken ön yüz odaya bakar. `KapiKanadi` işaretleri **pozitife** dönmeli: `kk.aralik = 24f; kk.acik = 82f;` (şu an −24/−82 ve sahanlığa, yani dışarı açılıyor; `Seviye04.cs:58`). Eğitim ve ipucu metninde "dışarı açılır" geçiyorsa o da düzeltilmeli.
- Bahçe ve veranda: kanatlar **arka yüzde (+z)** durur ve **+z yönüne** açılır (negatif y açısı; veranda sağ kanadı pozitif). Ön yüz (−z) **bahçeye/verandaya** bakacak şekilde yerleştirin; böylece kanatlar evin içine açılır.
- `KapiKanadi` `kapali * Euler(0, açı, 0)` ile **yerel Y** etrafında döner. FBX içe aktarımında `Kapi` bir eksen dönüşü taşıyabilir. Bu yüzden güvenli yol: mentese noktasında dönüşsüz boş bir `DisKapiKanat` oluşturun, `Kapi`'yi (çocuklarıyla) onun altına alın, `KapiKanadi`'yi o boş nesneye ekleyin (eski düzenle aynı).

**AnneGelisi (`Assets/_Oyun/Kod/Dunya/AnneGelisi.cs:27-50`):** `"Kapi"` adlı en yakın Transform'u bulup `kapi.position`'u kapı ortası sayıyor ve `KapiKolu`'yu bu noktaya 0,6 m içinde arıyor. Yeni kanatta `kapi.position` **mentese**. Kapı ortası olarak `kapi.GetComponent<Renderer>().bounds.center` kullanılmalı; KapiKolu araması da bounds.center'a göre yapılmalı (kol menteseden ~0,7 m uzakta). Genişlik/kalınlık zaten `r.bounds` üzerinden okunuyor (kanat 0,04–0,06 kalın, değişmiyor). AnneGelisi kendi menteşesini ve maske dörtgenini kuruyor; duvarda gerçek boşluk açılınca maske dörtgeni gerekmeyebilir, kontrol edilmeli.

**Renkler (öneri):** kasa/pervaz krem (0,95; 0,92; 0,86); iç kanat (0,95; 0,93; 0,88); dış kanat ceviz (0,56; 0,34; 0,22); bahçe (0,36; 0,55; 0,60); veranda (0,42; 0,58; 0,72); kol/rozet pirinç (0,86; 0,68; 0,32); `KapiKilit` koyu (0,22; 0,18; 0,16).

---

## 2. Seviye 15 kavanoz — `Kavanoz.fbx` (dik) ve `Kavanoz_Devrik.fbx` (yerde, devrilmiş)

- **Yerine geçtiği:** `Assets/_Oyun/Modeller/Esya/Kavanoz.fbx`. `SahneKurucu.Mutfak.cs:313-327` (`MtfKavanoz`, `ModelEkle(... "Kavanoz" ...)`). Seviye 15: `YeniPlanBolum.cs:240` `YpY("Esya/MtfKavanoz", (-1.0, 0.08, 0.05), 0, null, kilitli: true)`.
- **Eski sorun:** 4260 üçgen (bütçe 2500 üstü). Cam tek kat, dişsiz boyun, ince taban. S15'te y = 0,08'de havada duruyor.
- **Kavanoz (dik):** 2492 üçgen; Ø0,184 × 0,302 m (cam ağzı 0,267, kapak tepesi 0,302). Kök: zemin, merkez. Etiket önde (−z).
  Nesneler/yuvalar: `Cam` (**saydam**, iç+dış kabuk, 1–1,6 cm kalın taban, dibe basık ve sarmal dişli boyun; renk (0,80; 0,90; 0,90), α≈0,35), `Kurabiye` (5 kurabiye, düşürme çözücüsüyle camın içine oturtuldu), `Cikolata` (damla; (0,32; 0,20; 0,14)), `Etiket` (kavisli krem (0,96; 0,90; 0,75)), `EtiketResim` (kurabiye amblemi; kurabiye rengi), `EtiketNokta` (amblemin damlaları; çikolata rengi).
  `Kapak` (kırmızı (0,82; 0,30; 0,25); **orijini (0; 0,236 Unity y; 0)**, ağız hizası; dişleri saran etek), çocukları `Dis` (14 tırtıl; kırmızı×0,88) ve `Tepe` (tutamak topu).
  Eski yuvalar (Cam, Kurabiye, Kapak, Dis, Tepe, Etiket) aynı adla duruyor; `EtiketResim`, `EtiketNokta` ve `Cikolata` yeni yuvalar, renk listesine eklenmeli. Kapsül çarpıştırıcı (h 0,3, r 0,095) uyuyor.
- **Kavanoz_Devrik (S15 için öneri):** 2684 üçgen (sınırın biraz üstünde; kavanoz + kapak + 4 kurabiye + kırıntı tek sahne). Kavanoz yan yatmış, etiketi yukarı-öne bakıyor; kapak 0,33 m ötede, iki kurabiye camın içinde, üç kurabiye + ısırılmış yarım kurabiye + kırıntılar yerde. Kök: zemin, kavanoz dip merkezinin altı. Kaplama ~0,57 × 0,38 m.
  Yuvalar: `Cam`, `Kurabiye`, `Etiket`, `EtiketResim`, `EtiketNokta`, `Kapak` (> `Dis`, `Tepe`), `KurabiyeDis`, `CikolataDis`, `Kirinti` (kurabiye rengi ×0,9).
  Havada duran `MtfKavanoz` (y 0,08) yerine bu kullanılırsa `YpY` y değeri **0** olmalı. Çarpıştırıcı: yatık kapsül (r 0,095, h 0,3; ekseni yatay, X ekseninden ~28° döndürülmüş — Blender dosyasındaki Cam sınırına göre ayarlayın) + kapak için küçük kutu.

## 3. Seviye 16 kavanoz + koli bandı — `Kavanoz.fbx`, `KoliBandi.fbx`, `BantSeridi.fbx`

- Kavanoz: yukarıdaki dik `Kavanoz.fbx` (yakın plan için kapak dişi, tırtıl, etiket amblemi var). Bantlı görünüm önizlemesi: `onizleme/Kavanoz_Bantli_*.png` (A tipi çarpı bantlama, tur13/bantlama.html).
- **KoliBandi** yerine geçtiği: `Assets/_Oyun/Modeller/Esya/KoliBandi.fbx`. `SahneKurucu.YeniPlan.cs:135-142` (`YnKoliBandi`, `ModelEkle(... "KoliBandi" ...)`, KucukEsya çarpıştırıcı 0,12×0,05×0,12).
  - Eski sorun: `Bant` torna kabuğunda 96 açık kenar (yanlardan içi görünür).
  - Yeni: 1548 üçgen. Rulo Ø0,117 × 0,054 m. Kök: zemin, rulo merkezi; rulo yatık (ekseni Unity y).
  - Yuvalar: `Karton` (karton göbek (0,72; 0,58; 0,40)), `Bant` (**kahverengi koli bandı** (0,66; 0,45; 0,24), parlakça; eskiden YpTuruncu idi, kahveye çevrilmeli), `Uc` (rulodan sarkan bant ucu, dişli kesik uç; Bant rengi), `Kesici` (plastik kesici kol + koruyucu; turuncu (0,96; 0,58; 0,22)), `KesiciDis` (metal testere dişi; (0,78; 0,78; 0,80) metalik).
  - Eski yuvalar Karton/Bant/Uc aynı. `Kesici` ve `KesiciDis` yeni yuvalar.
- **BantSeridi** (yeni, bantlama mekaniği için): 1712 üçgen. 0,32 × 0,048 m, kalınlık 0,5 mm, iki ucu 3,5 mm dişli kesik.
  - Kök: şeridin ortası, normal Unity +y.
  - 33 × 13 köşe ızgarası: uzunluk boyunca 33 halka. **U uzunluk boyunca (0→1), V enine.** Şerit kod ile bükülecekse köşeler U'ya göre bir eğri üzerine dizilir (kapağın üstünden aşıp yanından inen bant; `uret_kavanoz_bant.py` `bantli_serit()` örnek). Sabit görünüm yeterliyse `Kavanoz_Bantli` önizlemesindeki gibi iki çarpı şerit.
  - Yuva `BantSeridi` (Bant rengi, hafif saydam α≈0,85 isteğe bağlı). Arka yüz kırpılmamalı ya da çift yüzlü malzeme kullanılmalı (tek kat ince levha).

## 4. Seviye 8 / Seviye 20 haftalık yemlik — `YemlikTepsi.fbx`

- **Yerine geçtiği:** `Assets/_Oyun/Modeller/Esya/YemlikTepsi.fbx`. `SahneKurucu.Seviye08_10.cs:146-177` (`Sv8YemlikKur`).
- **Eski sorun:** dolu kutu (bölmeler yalnız üst çizgi), 952 üçgen. Kapaklar Unity'de Kutu3B levha.
- **Yeni:** 2488 üçgen. 0,50 × 0,113 × 0,051 m (kapak tırnağıyla derinlik 0,122). Kök: zemin, merkez. Ön (−z) kırmızı noktalı yüz.
  Beş gerçek oyuk bölme: duvar 4,5 mm, taban 5 mm, bölme merkezleri x = −0,2 + 0,1·i (eskiyle aynı).
- **Yuvalar:**
  - `Tepsi`: beyaz gövde + aradaki menteşe boğumları, beyaz (0,95; 0,94; 0,90).
  - `Ara`: dört ara duvar, beyaz × 0,92.
  - `Nokta`: önde gün noktaları, Sv8Kirmizi.
  - `Yem0`…`Yem4`: bölme içinde düzensiz yem tepeciği + iki tane, YemRengi (0,93; 0,60; 0,25). Boş günler için kapatılır (`Bos`/`Yem` mantığı).
  - `Kapak0`…`Kapak4`: ayrı nesne, renk sırası mavi, kırmızı, mor, yeşil, sarı (Sv8Mavi/Kirmizi/Mor/Yesil/Sari).
- **Kapak pivotu = arka mentese ekseni.** Unity yerel konumları: (x_i; 0,0482; **+0,0556**), x_i = −0,2 + 0,1·i. Kapak 0,094 genişlik, kapalıyken üst yüz y 0,051; önde tutma tırnağı.
- **Açma:** ön kenarın yukarı kalktığı yön. Model yerel çerçevesinde yerel X etrafında **+100°** (`localEulerAngles.x`; FBX'in taşıdığı ilk dönüş varsa onun üstüne). Eski `Acik/Mentese` −100° X ile aynı görünüm hedeflenir, işareti sahnede bir kez kontrol edin.
  Güvenli yol: `Bolme{i}/Acik/Mentese` boşunu (0; 0,0482; 0,0556) noktasına taşıyıp `Kapak{i}`'yi onun altına almak. `KapakKapali`/`Acik` yerine tek kapak + dönüş de olur.
- Eski çocuk adları (`Bolme{i}`, `KapakKapali`, `Acik`, `Mentese`, `Kapak`, `Bos`, `Yem`) kodda kurulmaya devam edebilir. FBX'teki `Kapak{i}` ve `Yem{i}` bu boşların altına taşınırsa adları korunur: `Kapak{i}` → `Bolme{i}/Acik/Mentese/Kapak` ve `KapakKapali` (kapalı hal = dönüş 0), `Yem{i}` → `Bolme{i}/Yem`.
- Kök BoxCollider 0,5 × 0,06 × 0,11 aynı kalabilir. Akvaryumda `YemlikYeri` y 1,25.

## 5. Seviye 7 / Seviye 18 duvar askılığı — `Yapi_DuvarPortmanto.fbx`

- **Yerine geçtiği:** `Assets/_Oyun/Modeller/Esya/Yapi_DuvarPortmanto.fbx`. Kurulum: `SahneKurucu.Seviye04.cs:216-240` (`KrdPortmanto`, Seviye 7 = Bolum04). Dönüştürme: `ModelDonustur.cs:22` (`"KrdPortmanto","acilir_mobilyalar_revize","Yapi_DuvarPortmanto",0, oturt: true`). Seviye 18: `Yp18_Anahtar`, KrdPortmanto (1,2; 0; −0,55) açı 90.
- **Eski modelin sorunları** (FBX incelemesi + arka yüz kırpmalı render, `onizleme/Eski_Kanca_Yakin_*.png`):
  1. `Kancalar`: J kanca boruları uçları açık (64 açık kenar). Normal yeniden hesaplanınca 4 kanca adası **içe dönük** kaldı. Unity'de Cull Back ile kancalar içi boş, yarı görünmez görünür. **Ana sorun bu.**
  2. `MontYaka` askı halkası 12 açık kenar, `SemsiyeSap` J sapı 16 açık kenar (aynı türden delik).
  3. Şemsiye sapı kanca çubuğunun içinden geçiyor (Kancalar↔SemsiyeSap 43 kesişen üçgen); mont askısı da kancaya gömülü (Kancalar↔MontYaka 56).
  4. Şemsiye en geniş yeri tepede (gerçekte uca yakın 1/3'te).
  5. `Tahta` raf tacı 0,98 m, eski Kutu sınırı 0,9 m. `Donustur(oturt: true)` modeli eksen eksen eski sınırlara gerdiği için orantısız uzar/sıkışır.
  6. Ölçek 1, pivotlar doğru (kök zeminde, arka y = 0). Ölçek/pivot sorunu yok.
- **Yeni:** 4420 üçgen. Kaplama x −0,555…+0,49, derinlik 0…−0,166 (Unity z), yükseklik 0,905…1,76.
  Aynı sözleşme: kök zeminde, arka yüz duvarda (z = 0), ön −z. Tahta 0,94 × 0,14 pano, merkez y 1,66; üst raf 0,98 × 0,096. Kancalar x = −0,30 / −0,02 / +0,15 / +0,38.
- **Aynı adlar ve hiyerarşi:** `Tahta`, `Kancalar`, `Mont` (> `MontYaka`, `MontDugme`), `Semsiye` (> `SemsiyeSap`, `SemsiyeKlips`).
  Aynı pivotlar (Blender → Unity): `Mont` (−0,30; −0,10; 1,62) → Unity (−0,30; 1,62; −0,10); `Semsiye` (0,38; −0,10; 1,63) → (0,38; 1,63; −0,10); Tahta/Kancalar kökte.
- **Düzeltmeler:**
  - Kancalar kapalı borular, uçlarında top, duvar rozeti ve üstte kısa ikinci diş var.
  - Mont askı halkası kancanın beşiğine oturan simit; kancaya değmez, yakaya bantla bağlı.
  - Şemsiye sapının kıvrımı kanca beşiğini sarar ama içinden geçmez.
  - Şemsiye en geniş yeri alttan 1/3'te; kayışı ve klipsi var.
  - Kalan temaslar yalnız bağlantılar: Tahta↔Kancalar rozeti, Mont↔MontYaka yaka dikişi, Semsiye↔Sap/Klips.
- **Yuvalar/renk (öneri):** Tahta ceviz (0,62; 0,42; 0,28); Kancalar pirinç (0,88; 0,70; 0,26) metalik; Mont (0,38; 0,46; 0,56); MontYaka (0,30; 0,37; 0,46); MontDugme (0,24; 0,20; 0,18); Semsiye (0,56; 0,34; 0,46); SemsiyeSap koyu ceviz (0,46; 0,30; 0,20); SemsiyeKlips pirinç.
- **Not:** `ModelDonustur` `oturt: true` yeni modeli de eski Kutu sınırlarına gerer. Yeni FBX doğru ölçekte olduğu için **`oturt: false`** önerilir; ya da eski sınırlar yenisiyle aynı olacak şekilde güncellenmeli. Seviye 7 portmanto için 2026-12-22'de `ModelEkle`'ye eklenen "FBX köküne göre dönüşüm" düzeltmesi bu hiyerarşiyle de çalışır (Mont/Semsiye çocukları ebeveyn ilişkisiyle dışa aktarıldı; FBX gidiş-dönüş denetiyle doğrulandı).
