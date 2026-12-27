# Gece denetimi — Seviye 38–120 (+ Bolum04, Bolum07), 2026-12-27

Kullanıcının 1–37'de bulup düzelttiği 12 hata türü 38–120'de tek tek arandı:

1. ipucu zinciri
2. varışta hareketsizlik
3. dokunuş engeli
4. açılış/vurgu uyumsuzluğu
5. eksik eşya
6. fizik/yerleşim
7. yer tutucu model
8. ağır çekimin dokunuşu kesmesi
9. kamera
10. yüksek döngü sesi
11. oyuncunun işini nesnenin kendisinin yapması
12. görsel hata

Arama dört yoldan yapıldı:
- veri taraması (bütün durum/geçiş/ipucu metinleri, `SeviyeMetinleri/*.json`)
- her seviye için oyun kamerasından açılış karesi, iki kameralı bölümlerde KAM 2 karesi de alındı (86 seviye, `Captures/2026-12-27_GeceDenetim/`)
- otomatik fizik/malzeme/ses denetimi (düşen, iç içe, gömülü eşya, kırık malzeme, gür döngü sesi)
- `SeviyeTest.Regresyon` (gerçek dokunuş denetimi dahil)

**Başlangıç durumu:** 38–120 regresyonu 83/83 GEÇTİ, hata=0, ipucuHata=0, ama **dokunusHata=16** (11 bölümde gerçek engel, gerisi test kör noktası).

**Bitiş:** 1–120 regresyonu 120/120 GEÇTİ, üç sayaç da 0.

## Seviye seviye

Commit `859d8231` = grup 1, `348e99fe` = grup 2, `13bb0a21` = grup 3.

| Seviye | Sorun | Tür | Düzeltme | Commit |
|---|---|---|---|---|
| 5 Sv10 (radyo) | Tam 1–120 regresyonunda çıktı: radyo, kamera ile klozet köşesi arasındaki bölmenin ardında. Bölme saydamlaşınca radyo görünüyor ama bölmenin çarpıştırıcısı her basışı yutuyordu (radyo yolu oynanamıyordu) | 3 | Saydamlaşmış duvar/bölme artık dokunuşu yutmuyor (genel kural, `Dokunma.Gecirgen`) | 13bb0a21 |
| 7 Bolum04 (kagitYer) | Çocuk kâğıda varınca hiçbir şey yapmadan bölüm kazanılıyordu ("rujla resim yapacak") | 2 | Yeni varış hareketi `Ciz`: kâğıt yerdeyse eğilir, masadaysa ayakta; el kâğıdın üstünde gidip gelir, ruj kırmızısı (boya kalemiyse 4 renk) çizgiler uçar, çizim sesi, kıkırdama | 859d8231 |
| 9 Bolum07 (silin) | Paspasa varınca hiçbir şey yapmadan kazanılıyordu | 2 | Yeni `Sil`: paspasta üç kez zıplayıp ayak siler, her inişte toz ve ses; yaklaşma 0,1 (paspasın üstünde durur) | 859d8231 |
| 16 Yp16_Bant | Regresyon "çekmeceye ulaşamıyor" diyordu | — | Gerçek engel yok: test, çekmecenin içindeki koli bandının penceresini çekmecenin kendisi sanıyordu; test düzeltildi | 13bb0a21 |
| 37 Yp37_Sut (kupa) | "Süt içecek" adımında içme yoktu | 2 | Yeni `Ic`: kupayı ağzına götürüp eğer, üç yudum sesi, kıkırdar | 859d8231 |
| 38 Yp38_Gece (kuru, kuruKlozet) | Varışta hareket boştu | 2 | `Uzan` | 859d8231 |
| 39 Sv39 (uyku) | Varışta hareket boştu | 2 | `Dusun` (esneme klibi yok) | 859d8231 |
| 40 Yp40_Final (uyku) | "Yatağına gidiyor" adımında yatmıyordu | 2 | `Yat:yatak` (Sv34 kas pozu kalıbı, yatağın üst yüzeyine ölçülür) | 859d8231 |
| 46, 48, 70 (robot pil kapağı) | Robotun sürükleme çarpıştırıcısı pil kapağının önünü örtüyordu: kapağa basınca "pilsiz" tıkı çalıyor, vida penceresi açılamıyordu (bölüm oyuncu için geçilemezdi) | 3 | Kapak kapalı ve pil yokken robota dokunuş kapağın vida penceresini açar (`Kumanda.Dokun` → `PopUpTetik`; `PopUpTetik.Bitti`). Kapak açıldıktan sonra eski pilsiz tepkisi sürer | 859d8231 |
| 47 D2_47 (soğan) | Soğan yalnız dolabın içine konunca sayılıyordu | 1 | Dolap üstü de kabul (S37 kurabiye kalıbı) | 859d8231 |
| 53 D2_53 (sula) | Bardağı alıp "sulayacak" ama sevinip duruyordu | 2 | `Sula:saksi`: bardağı alır, saksıya yürür, bardağı eğip sular (emziksiz kap desteği) | 859d8231 |
| 67 D2_67 (temiz) | Plan "Koşup alıyor" ama kamyonu almıyordu | 2 | `varincaAl = kamyon` | 348e99fe |
| 68 D2_68 (ciz) | "Duvara çizecek" adımında düşünüp duruyordu | 2 | `Ciz` | 859d8231 |
| 72 D2_72 (ok) | Boya kutusu tezgahın en kenarındaydı (x 1,3 = tezgah sınırı), düşüp kayboluyordu; ilk durumun hedefi yok olunca çocuk **hiç yola çıkmıyordu**, açılış yazısı boşa düşüyordu | 6, 5 | Boya kutusu tezgahın üstüne (x 0,95) | 859d8231 |
| 74, 115, 116 (karanlık) | Fener ışık alanının (KaranlikOda, 1,35 m) dışındaydı (1,43–1,61 m): karanlıktaki eşya ne tutulur ne dokunulur, **ilk adım yapılamıyordu** | 3 | Fener ışık alanının içine (~1,2 m) | 859d8231 |
| 75 D2_75 (esne) | Tarçınlı süt alınıp düşünülüyordu | 2 | `Ic` | 859d8231 |
| 79 D2_79 (fis) | Priz karanlıktaydı (merkezden 1,96 m), fener ters yöne (duvara) bakıyordu: fener yansa da priz dokunulamıyordu | 3 | Fener prize bakar (açı 250° → 36,5°), yanınca konisi prizi aydınlatır | 859d8231 |
| 80 D2_80 (son) | "Minderde uykuya dalıyor" ama düşünüp duruyordu | 2 | `Yat:minder` | 348e99fe |
| 82 D3_82 (ic) | Limonata içmek yerine sevinme | 2 | `Ic` | 859d8231 |
| 94 D3_94 (ver) | Kova verilince bölüm hemen bitiyordu, kale hiç ıslatılmıyordu | 2 | Yeni "islat" adımı: çocuk kovayı alır, kaleye gider, kovayı eğip ıslatır. Plan yazısı `d3_94.plan.islat` 11 dilde | 859d8231 |
| 96 D3_96 (son) | "Kanepede esniyor" ama düşünüyordu | 2 | `Yat` (kanepe) | 859d8231 |
| 118 D3_118 (uyku) | Su içip yatacak adımında düşünme | 2 | `Ic` | 859d8231 |
| 63, 71, 77, 80, 100, 118, 120 | Regresyon "parmak ulaşamıyor" diyordu | — | Gerçek engel yok: hedef KAM 2'den açıkça görülüyor. Test artık öbür kameradan da dener | 859d8231 |
| 40 (fener), 69 (koli bandı) | Regresyon "ulaşamıyor" diyordu | — | Gerçek engel yok: fener yastığın altında (ipucu "yastığın altındaki fener" diyor), bant kapalı dolapta. Test artık örten taşınır eşyayı kaldırıp, kapalı kabı oyuncu gibi açıp dener | 859d8231 |

Taranıp sorun bulunmayan türler:
- **Tür 8 (ağır çekim dokunuşu):** regresyonda ağır çekimli adımlar dahil dokunuş hatası kalmadı.
- **Tür 11 (oyuncunun işi):** "çevir/kur/doldur" metinli adımların hepsi mevcut mini oyunlara (Vana, Kadran, Dolum, Frekans, Vida, Pompa) bağlı.
- **Tür 12 (görsel):** 98 karede pembe/kırık malzeme yok; otomatik malzeme denetimi temiz.

## Karar gerekiyor

1. **Büyükanne modeli (S114, S120 ve D3 büyükanneli bölümler):** `D3_UyuyanBuyukanne` keçe/blob gövdeli; projede gerçek büyükanne karakteri yok (Karakterler'de yalnız Anne ve Baba var). Seçenekler:
   - Anne modelinden yaşlandırılmış bir varyant
   - Ücretsiz bir büyükanne modeli aranması
   - Böyle kalması
2. **S110 "krema makinesi":** metin krema makinesi diyor, sahnede sebil (`YnSebil`) kullanılıyor. Seçenekler:
   - Metni "sebil/limonata"ya çevirmek
   - Basit bir krema makinesi modeli yapmak
3. **S45 bitiş yazısı:** "çocuk gemiyi bırakıp pencereye koştu" diyor ama çocuk kanepeye gidip etrafa bakıyor. Seçenekler:
   - Yazıyı "kanepeye çıkıp balkona baktı" yapmak
   - Çocuğun hedefini balkon kapısına almak
4. **S88, S108 veranda güvertesinde kum tepecikleri:** "kumdaki küreği bul" ahşap güvertenin üstünde geçiyor. S108'de hikâyeye uyuyor ("kumsal kaçağı": kum içeri taşınmış), S88'de garip duruyor. Seçenekler:
   - Tepecikleri avlu kumuna almak
   - Böyle bırakmak
5. **S112, S120 dedektör:** veranda güvertesinin kenarında (x −1,8) duruyor; açılışta çocuk yanından geçerken itip güverteden düşürebiliyor (112'de ~1 m kaydı). Yer değiştirmek bulmacanın dengesini etkileyebilir, bu yüzden dokunulmadı.

6. **S5 radyo yeri:** radyo klozet köşesinde, açılış kamerasından bölmenin ardında kalıyor (yalnız bölme saydamken görünür). Seçenekler:
   - Radyoyu kameradan görünen bir rafa almak
   - İkincil gizli yol olarak bırakmak

## Telefonda / editörde bakılacaklar

- Yeni varış hareketlerinin görünüşü:
  - `Ciz` (S7, S68)
  - `Sil` (S9)
  - `Ic` (S37, S75, S82, S118)
  - kovalı/bardaklı `Sula` (S53, S94)
  - `Yat` (S40 yatak, S80 minder, S96 kanepe)

  Hepsi regresyonda hatasız oynadı. S7'nin karelerinde karalama çizgileri görüldü; diğerlerinin elle bakılması iyi olur (el/kap eğimi, yüz yönü).
- Robot (S46/48/70): robota dokununca vida penceresi açılmalı; kapak açıldıktan sonra robota dokununca pil yuvası yanıp sönmeli.
- Karanlık bölümler (S74/79/115/116): fener başta ışık halkasının içinde görünmeli; S79'da fener yanınca ışık prize düşmeli.
- S72: çocuk açılışta tezgahtaki boya kutusuna yürümeli.
- S5: radyo yalnız bölme saydamken (çocuk bölmenin ardındayken) görünüyor; bölme opakken oyuncu radyoyu hiç görmüyor. Radyo yolu ikincil bir çözüm. Görünür bir yere alınması tasarım kararı (Karar gerekiyor 6).
- Gece görüşü açılışları (S39, S73–S80, S113–S120) çok karanlık; S33'teki bilinçli karanlık açılış kalıbıyla aynı mı, bakılmalı.
- Ortam döngüsü (bahçe/balkon kuşları) S42, S58, S82, S112'de 0,55–0,65 gürlükte; 2026-12-22'de ölçülerek ayarlanmış, uzak kaynak. Telefonda yüksek gelirse `OrtamSesi` gürlüğü düşürülebilir.
- S60: kurmalı araba sarı çizmenin içinde, S70: koli bandı tezgah çekmecesinin içinde. İkisi de bilinçli saklama (kayıt/kedi, tuzak eşya); yalnız çekmece/çizme içinden taşma görünüyor mu, bakılmalı.

## Not

- Denetim sırasında Unity bir kez GPU aygıtı düştüğü için çöktü (D3D12 "device removed", S112 karesinde) ve yeniden açıldı. Sahne yedeği Unity'nin önerisiyle `Assets/_Recovery/0.unity`'ye kopyalandı (commit edilmedi). Kaydedilmemiş sahne değişikliği yoktu, silinebilir.
- Geçici denetim aracı (`GeceDenetimAraci.cs`) iş sonunda silindi.

## Regresyon (1–120)

`SeviyeTest.Regresyon(1, 120)` son kod üzerinde: **120/120 GEÇTİ, hata=0, ipucuHata=0, dokunusHata=0.**
Dosya: `MischiefAtHome_Derleme/Kontrol/regresyon_2026-12-27_GeceDenetim.txt`.
