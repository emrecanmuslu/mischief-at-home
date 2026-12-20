# Kuşbakışı denetimi ve level design değerlendirmesi (Revize 5, Revize 6 kararlarıyla)

Tarih: 2026-12-20 · 120 bölüm · araç: `Yaramaz/Denetim/Kuşbakışı sayfaları` (`Assets/_Oyun/Kod/Editor/KusBakisi.cs`), sayfa çizimi `Araclar/KusBakisi/sayfa.py`, ham sonuç `Loglar/KusBakisi.txt`.

## Nasıl ölçüldü
- **Tepe görüntüsü:** her bölüm kurulup ortografik kamerayla tepeden çekildi (tavan 2,3 m'de kesik). Üstüne: adım sırasıyla numaralı eşyalar (kırmızı = çocuğun hedefi, mavi = oyuncu adımı, turkuaz = bırakma yeri, mor = gizli, turuncu = bedelli), çocuk (pembe Ç + bakış oku), kamera ve görüş alanı (K, yan oda K2), NavMesh rotası (turkuaz çizgi), ulaşılamayan döşeme.
- **Otomatik denetim:** kameradan 9 ışınla görünürlük (görsel ağa göre), mobil dokunma boyu (1080×1920, zoom 1, 45 px altı uyarı), çocuğun başlangıçtan her hedefe NavMesh erişimi, iç içe geçme (>6 cm), havada/yerin altında eşya, açılışta düşen eşya (yüzeyin içine konmuş), çocuk başlangıcı (eşya/hayvan içinde mi, önü dolu mu, ilk karede mi, ilk hedefe dönük mü), kapı önü, çift kimlik, ipucu–geçiş tutarlılığı.
- **Puanlar (1–5):** Ok = okunabilirlik (hedef/adım eşyaları ilk karede ve görünür mü, dokunma boyu, adım yükü) · Ak = akış (rota uzunluğu / kuş uçuşu oranı, ulaşılabilirlik, çocuk başlangıcı) · Oda = oda kullanımı (önemli eşyaların odaya yayılımı, ölü alan, iç içe) · Me = merak/keşif (gizli eşya, bedelli yol, dikkat dağıtıcı sayısı, saklı eşya) · Bel = tasarım belgesine uygunluk (Bolumler_Detayli / Dunya2-3 planları; 1–40 için git'teki Dunya1_40Bolum_YeniPlan.md) · Zor = zorluk eğrisi (adım+durum+gece+anne sayacı yükünün dünya içinde önceki 5 bölüme göre sıçraması). Puanlar ölçümden hesaplandı, gerekli yerlerde elle düzeltildi (bulgular sütununda gerekçe).
- **"Saklı"** = eşya kapak/örtü/dolap arkasında, açılınca görünür (keşif öğesi, hata değil). **"Küçük"** = telefonda dokunma boyu 45 px altında.

## Sonuç (son hâl, düzeltmelerden sonra)
- Kuşbakışı denetimi: **45 → 28 hata** (kalan 28'in tamamı tasarım gereği saklı eşya ya da ölçüm yan etkisi: kova/küvet dibindeki anahtarlar, sepetteki yumak, yan oda eşyaları K1'den, kanepe oturak yuvası; ayrıntı aşağıda). Seviye denetimi 0 hata.
- **Etkileşimli eşyalar doğru yerde mi:** 18 bölümde gerçek yerleşim hatası bulundu ve düzeltildi (eşya mobilyanın içinde, yerin altında, yüzeyin içinden düşüyor, görünmez, ulaşılamaz). Öbür bölümlerde evet.
- **Çocuk doğru konumdan mı başlıyor:** 2 bölümde (60, 108) çocuk kedinin içinde başlıyordu → kurulum kodu düzeltildi (`BolumYoneticisi.BaslangicSec` hayvana 0,6 m'den yakın noktayı seçmiyor). Öbür bölümlerde evet; 6 bölümde çocuk açılış kadrajının kenarında/dışında (uyarı, oynanışı bozmuyor; tabloda yazılı).
- Görseller: `kusbakisi_d1a/b`, `d2a/b`, `d3a/b` (dünya sayfaları), `kusbakisi_duzeltme.png` (önce/sonra), bölüm başına görsel `Tasarim/LevelDesign_Rapor/gorsel/`.

## Dünya özeti (ortalama puan, 1–5)

| Dünya | Ok | Ak | Oda | Me | Bel | Zor | En zayıf 5 (neden) |
|---|---|---|---|---|---|---|---|
| 1 (1–40) | 4,5 | 4,8 | 4,0 | 3,5 | 4,9 | 4,6 | 15 (anne sayacı 23 sn, belgede 18; 4 adım tek odada sıkışık, merak düşük) · 31 (çocuk açılış kadrajının dışında, su kabı küçük) · 32 (5 durum / 12,6 m rota, dünya 1 için uzun; zorluk sıçraması) · 39 (gece, fener+pil dresuar içinde, pil telefonda küçük) · 28 (tek adım, merak düşük; yerleşim bu revizede onarıldı) |
| 2 (41–80) | 4,7 | 4,9 | 4,4 | 3,0 | 4,6 | 4,6 | 48 (final: 5 durum, pil küçük, belgeden gizli eşya farkı) · 64 (final: çocuk ilk karede değil, rota 8,5 m; çarşaf ipte değil) · 78 (gece, çocuk ilk karede değil, dikkat dağıtıcı az) · 80 (büyük final: 6 adım, pil ve kapı kilidi küçük) · 45 (belgedeki zil adımı ve bedelli perde yok) |
| 3 (81–120) | 4,6 | 4,9 | 4,6 | 3,0 | 4,8 | 4,6 | 117 (gece, 6 adım; belgedeki gizli eşya farklı) · 88 (final: 6 adım, önceki bölümlere göre zorluk sıçraması) · 94 (Ters Gün: rota 9,9 m dolambaçlı) · 95 (gizli eşya belgeden farklı, merak düşük) · 104 (anahtar kova dibinde, 4 durum) |

Genel: akış ve tasarım belgesine uygunluk güçlü; zayıf eksen **merak/keşif** (D2–D3 ortalaması ~3: çoğu bölümde yalnız 1 gizli eşya, dikkat dağıtıcı 0–2). Oda kullanımı D1'de daha zayıf (eşyalar odanın bir köşesinde toplanıyor).

## Düzeltilen bölümler (18)
3, 9, 22, 24, 27, 28, 32, 34, 44, 47, 59, 60, 64, 68, 82, 86, 107, 108 — ayrıntı tablonun son sütununda. Kod: `BolumYoneticisi.BaslangicSec` hayvana 0,6 m kuralı (60, 108). Önce/sonra: `kusbakisi_duzeltme.png`.

## Öneriler (kullanıcı kararı)
1. **64 (Fırtına finali):** belgede "ipteki çarşaf" yazıyor, bölümde çarşaf yerde dikili duruyor (ip yok). Balkona çamaşır ipi eklenip çarşaf asılsın mı?
2. **36 (Baba uyuyor):** kanepe (3. adım) bölmenin arkasında, açılış kadrajında görünmüyor. Bölme kısaltılsın mı, kanepe görünür tarafa mı alınsın?
3. **16, 19 (Mutfak_C/D):** odada iki "tezgah" kimliği var, ipucu yalnız birini gösteriyor. İkinci tezgaha ayrı kimlik verilsin mi?
4. **3 (Sepet):** belgedeki makas/balon açılır penceresi yerine örtüyle gizleme var (kodda kullanıcı kararı notu). Belge mi güncellensin, akış mı değişsin?
5. **15:** anne sayacı 23 sn, belgede 18 sn. Hangisi geçerli?
6. **45, 68, 98:** belgede olup bölümde olmayanlar — 45 zil adımı + bedelli perde, 68 bedelli şalter, 98 anahtar askısı adımı + şnorkel. Eklensin mi, belge mi düzeltilsin?
7. **Gizli eşya farkları (≈20 bölüm: 46–49, 53, 56–58, 66, 67, 69, 70, 91, 92, 95, 96, 99, 100, 108, 117):** bölümdeki gizli eşya belgedekinden farklı. Belge bölüme göre güncellensin mi?
8. **Merak/keşif:** D2–D3'te dikkat dağıtıcı ve gizli eşya az. Her bölüme 1–2 "boşa dokunma" eşyası (tepki veren, akışa girmeyen) eklensin mi?
9. **Küçük dokunma hedefleri (27 uyarı; anahtar, pil, kapı kilidi, su kabı):** telefonda 45 px altında. Küçük eşyaların dokunma alanı kodla büyütülsün mü?
10. **21 BosKutu ve 120 D3_AileAlbumu prefabları:** model çarpıştırıcıdan 7–9 cm aşağı taşıyor (zemine giriyor). Prefab düzeltmesi (elle prefab işi) yapılsın mı?
11. **28 (Uçurtma):** onarımda kitaplık ve gardırop yan yana kondu (Revize 4 öncesi düzen gibi), çocuk başlangıcı uzağa alındı. Görsel olarak onaylanmalı.
12. **6 bölümde çocuk açılış kadrajının kenarında/dışında (31, 64, 78, 86 vd.):** kamera açılışta çocuğu da kapsasın mı (Odakla ayarı)?

## Revize 6 — kararlar uygulandı (2026-12-20)
Kuşbakışı denetimi şimdi: **28 → 24 hata, 243 uyarı** (kalan hatalar tasarım gereği saklı eşya / yan oda ölçümü). Seviye denetimi 0 hata.
- **9 Küçük hedefler ✅:** görünüş aynı; dokunma alanı kodla büyüdü (`Dokunma.KucukHedefSec`: ekranda 48 px'ten küçük eşya en az ~48–56 px çaplı alanla seçilir; iki aday çakışırsa sıradaki adımın beklediği eşya, sonra yakın olan kazanır). Bırakırken yuva da ekranda 36 px yakınlıkta yakalanır. Denetimdeki "ekranda küçük" uyarısı görsel boyu ölçer, sayısı değişmez (26).
- **10 Gömülü modeller ✅:** BosKutu kapağı ters açıdaydı (prefab kurucuda düzeltildi, zemin 0); aile albümü koltuğun çarpıştırıcısına giriyordu, 30 cm sola alındı (120).
- **12 Açılış kamerası ✅:** `Odakla` çocuğu kadrajın %80'i içinde tutar ("çocuk ilk karede değil" 7 → 0). Bedeli: 10 bölümde ilk hedef açılış karesinin kenarında kalıyor (uyarı).
- **Kullanıcı bulgusu (bölüm başı) ✅:** plan anından ve giriş süzülmesinden sonra kamera çocuğu yürüdüğü sürece (en çok 10 sn) kadrajda tutar, yalnız döner (zoom değişmez); oyuncu kamerayı çevirince/eşya tutunca biter. Bırakma önceliği: eşyanın yere konması bekleniyor ve verilmesi beklenmiyorsa "Ver!" açılmaz; vermek de geçerliyken parmak beklenen yuvanın üstündeyse yuva kazanır; ipucu yolu ve yuva işareti çocuğun ardında da üstte çizilir. "Önüne koy" denetimi (`BolumYoneticisi.OnuneKoy`, kuşbakışında uyarı): böyle ilk durumda çocuk hedefe yandan/kameraya doğru yaklaşacak yerden başlar. Düzelen: **33, 94, 97** (rota 1°–27° → yandan). Kalan: **13** (dar koridor, kapı karşı duvarda; yandan yer yok, bırakma önceliği + üstte işaret yeter), **31** (2. durum; saksı zaten yere konmuş, yanlış alarm).
- **1 (64) ✅** balkona çamaşır ipi (mevcut `BahceCamasirIpi`), çarşaf ipte asılı; mekanik aynı. **2 (36) ✅** bölme alçaldı (0,75 m), kanepe açılışta görünür. **3 (16/19) ✅** iki tezgâh aynı anlamda (oda tezgâhı + kilitli çekmeceli tezgâh): ipucu ikisini birden parlatır, 16'nın ipucu metni "kilitli çekmeceli tezgâh" der (`yn16.ipucu.anahtar`); denetimde hata değil uyarı. **4–7 ✅** belgeler bölümlere göre güncellendi (`Bolumler_Detayli.md` gerçek sıra tablosu, `Asama6_Bolum_Paketleri.md`); 15'in anne sayacı 23 sn. **11 (28)** dokunulmadı. **8 (merak)** karar bekliyor.
- Görseller: `revize6_kamera_ver.png`, `revize6_bolumler.png` (önce/sonra: 16, 21, 33, 36, 64, 94, 97, 120).

## Riskler / ölçüm sınırları
- Görünürlük oyun kamerasının merkez bakışından ölçülür; oyuncu ±55° çevirebilir, 2× yakınlaştırabilir. Yan oda eşyaları K1'den ölçüldüğü için "örtülü" çıkar (K2 görüntüsünde görünür).
- "Saklı" eşyalar (dolap/çekmece/örtü/kova dibi) tasarım gereği; hata sayısında kalır (28 hatanın tamamı bu türden ya da ölçüm yan etkisi).
- Erken adım regresyonunda 64'te bir PrimeTween uyarısı (B4_Yagmur gecikmesinin geri çağrısı yok sayıldı) hata=1 sayıldı; bölüm GEÇTİ, oynanışı etkilemiyor.

## Bölüm tablosu
Puan sırası: **Ok / Ak / Oda / Me / Bel / Zor**.

### Dünya 1

| Bölüm | Puanlar (Ok/Ak/Oda/Me/Bel/Zor) | Bulgular | Yapılan düzeltme |
|---|---|---|---|
| 1 `Bolum01`<br>Salon | 5 / 5 / 3 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 1 durum/1 adım, rota 1.8 m | — |
| 2 `Bolum03`<br>CocukOdasi_C | 4 / 5 / 5 / 5 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (gizli fare oyuncak kutusunun içinde: tasarım gereği saklı). **Çocuk başlangıcı:** Evet. saklı (keşif): anahtar · 2 durum/1 adım, rota 1.4 m | — |
| 3 `Yp03_Sepet`<br>Mutfak | 5 / 5 / 5 / 3 / 3 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Belgedeki makas/balon açılır penceresi yok; örtüyle sepet gizleniyor (kodda kullanıcı kararı notu). · 2 durum/1 adım, rota 2.2 m · belge: büyük sapma (Makas/balon pop-up yok; örtüyle sepet gizleniyor (kodda kullanıcı kararı notu).) | Asılı örtü perdenin arkasında ve tezgahın içindeydi → pencerenin önüne (x 0,95→1,40; y 1,30→1,75; z 2,00→1,90). |
| 4 `Sv02`<br>Salon_C | 5 / 5 / 4 / 5 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 0,9 m² (merkez x1.5 z1.9) · 2 durum/2 adım, rota 5.3 m · belge: küçük sapma (Plan lamba kaldırılamaz der; uygulamada bedelli lamba yolu da var.) | — |
| 5 `Sv10`<br>Banyo | 5 / 5 / 5 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 3.0 m | — |
| 6 `Yp06_Supurge`<br>Mutfak_C | 5 / 5 / 3 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 1 durum/1 adım, rota 2.6 m | — |
| 7 `Bolum04`<br>Koridor | 5 / 5 / 3 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 1.5 m | — |
| 8 `Bolum02`<br>Salon | 3 / 5 / 4 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (anahtar yastığın altında, bölme sınırında: kaldırınca görünür, tasarım gereği). **Çocuk başlangıcı:** Evet. küçük: anahtar, prizA, prizB · 2 durum/3 adım, rota 5.9 m | — |
| 9 `Bolum07`<br>Bahce | 4 / 4 / 5 / 4 / 5 / 3 | **Eşyalar doğru yerde mi:** Evet (musluk kolu çamaşır sepetinde havlunun altında: belgedeki gibi saklı). Paspas düzeltildi. **Çocuk başlangıcı:** Evet. küçük: muslukKolu · çocuğun ulaşamadığı döşeme 0,8 m² (merkez x1.9 z-1.6) · 4 durum/4 adım, rota 10.2 m | Paspas bank minderinin içinde görünmüyordu → bankın önüne, yere (x 2,12→1,60; y 0,47→0,01). |
| 10 `Yp10_Kurutma`<br>Banyo | 5 / 5 / 3 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 1.6 m | — |
| 11 `Yn10_Araba`<br>Mutfak_D | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 2.3 m | — |
| 12 `Yp12_SepetBonus` (Bonus)<br>CocukOdasi | 5 / 5 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Bonus/özel: oyuncu yakalar ya da çocuk kısa yürür; 'ulaşılamayan döşeme' ölçüsü burada anlamsız. · çocuğun ulaşamadığı döşeme 7,5 m² (merkez x-0.3 z-0.3) · 1 durum/1 adım, rota 0.0 m | — |
| 13 `Yn13_Kapi`<br>Koridor_D | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/2 adım, rota 5.0 m | — |
| 14 `Yn12_Hediye`<br>CocukOdasi | 5 / 5 / 3 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/2 adım, rota 2.4 m | — |
| 15 `Yp15_Deliller`<br>Salon | 5 / 5 / 3 / 2 / 4 / 3 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/4 adım, rota 0.0 m · belge: küçük sapma (Anne sayacı 23 sn; plan 18 sn.) | — |
| 16 `Yp16_Bant`<br>Mutfak_C | 4 / 5 / 5 / 4 / 4 / 4 | **Eşyalar doğru yerde mi:** Evet (gizli kurabiye ekmek kutusunda). Not: odada iki 'tezgah' kimliği var, ipucu yalnız birini gösterir. **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 0,9 m² (merkez x1.2 z-1.6) · 4 durum/4 adım, rota 2.7 m · belge: küçük sapma (Sıra bant→tabure→ocak (plan tabure→bant→araba); gizli kar küresi yok.) | — |
| 17 `Sv18`<br>Salon | 5 / 5 / 4 / 4 / 4 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 0,6 m² (merkez x0.7 z1.6) · 4 durum/4 adım, rota 4.2 m · belge: küçük sapma (Şapka ilk zorunlu adım (planda gizli); gizli kup1.) | — |
| 18 `Yp18_Anahtar`<br>Koridor | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/3 adım, rota 4.2 m | — |
| 19 `Sv12`<br>Mutfak_D | 5 / 4 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. Not: odada iki 'tezgah' kimliği var, ipucu yalnız birini gösterir. **Çocuk başlangıcı:** Sorunlu: çocuk temizlikDolabi'e dönük başlıyor (36 cm). 2 durum/2 adım, rota 3.6 m | — |
| 20 `Bolum08`<br>Salon | 4 / 4 / 5 / 5 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Sorunlu: çocuk ilk karede değil. saklı (keşif): bolmeYesil · küçük: akvaryumIsigi · çocuğun ulaşamadığı döşeme 0,6 m² (merkez x-1.8 z1.8) · 3 durum/4 adım, rota 3.3 m | — |
| 21 `Yp21_Camasir`<br>Banyo_C | 5 / 5 / 3 / 5 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet (karton kutunun modeli çarpıştırıcısından 7 cm aşağı taşıyor; görsel ayrıntı, oynanışı etkilemez). **Çocuk başlangıcı:** Evet. saklı (keşif): suVanasi · 1 durum/2 adım, rota 1.2 m | — |
| 22 `Sv21`<br>Koridor_C | 5 / 5 / 3 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 1 durum/1 adım, rota 3.8 m | Kedili terlik dresuarın gövdesinin içindeydi (kameradan görünmüyordu) → dresuarın üstüne (y 0,63→0,82). |
| 23 `Sv23`<br>Salon_D | 5 / 5 / 3 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/2 adım, rota 3.5 m | — |
| 24 `Sv24`<br>Koridor_D | 4 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: interkom · 4 durum/3 adım, rota 5.6 m | Kedili terlik dresuarın gövdesinin içindeydi → dresuarın üstüne (y 0,63→0,82). |
| 25 `Sv26`<br>Bahce_B | 4 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (kum havuzu brandanın altında: branda kaldırılınca görünür, akışın kendisi). **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 5.2 m | — |
| 26 `Yp26_Kopuk` (Bonus)<br>Banyo | 5 / 5 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Bonus/özel: oyuncu yakalar ya da çocuk kısa yürür; 'ulaşılamayan döşeme' ölçüsü burada anlamsız. · 2 durum/1 adım, rota 0.7 m | — |
| 27 `Yp27_Hortum`<br>Bahce_C | 5 / 5 / 3 / 2 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 2.6 m | Süs büyük saksı köpek kulübesinin içindeydi → sağ arkaya (x −2,00→2,00; z 2,10→1,20). |
| 28 `Yn28_Ucurtma`<br>CocukOdasi_B | 5 / 5 / 2 / 2 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Uçurtma gardırobun tepesinde, zincir kitaplığın tepesinde (düzeltme sonrası). · çocuğun ulaşamadığı döşeme 2,4 m² (merkez x-0.7 z1.1) · 2 durum/1 adım, rota 1.9 m | Revize 4'te kitaplık ve gardırop taşınınca rampa+domino zinciri boşlukta, uçurtma açılışta yere düşüyordu → zincir kitaplığın tepesine, uçurtma gardırobun tepesine; kitaplık duvar köşesinden çıkarıldı (z 0,45→0,28), gardırop kitaplığın yanına (z −0,20→0,30). Kitaplık çocuğa yaklaşınca çocuk hedefin dibinde başlıyor ve zincir bitmeden kaza oluyordu (regresyon KAZA) → çocuk başlangıcı (0,20; −0,20)→(−0,50; −1,60). |
| 29 `Yp29_Sebil`<br>Mutfak_B | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/2 adım, rota 5.4 m | — |
| 30 `Yn30_Izler` (TersGun)<br>Salon_C | 5 / 5 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 3.4 m | — |
| 31 `Sv20`<br>Koridor_C | 2 / 4 / 3 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (ayakkabı noktası ayakkabılığın içinde; ayakkabılık açılınca görünür). **Çocuk başlangıcı:** Sorunlu: çocuk ilk karede değil. küçük: suKabi · 2 durum/2 adım, rota 4.2 m | — |
| 32 `Sv32`<br>Bahce_D | 5 / 4 / 4 / 2 / 5 / 3 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 2,5 m² (merkez x0.2 z3.5) · 5 durum/4 adım, rota 12.6 m | Paspas bank minderinin içindeydi → bankın önüne, yere (x 2,12→1,60; y 0,47→0,01). |
| 33 `Sv33`<br>CocukOdasi_C · gece | 5 / 5 / 4 / 2 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/3 adım, rota 2.4 m | — |
| 34 `Sv38`<br>Salon · gece | 4 / 4 / 5 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Kanepe oturak yuvası koltuğun içinde; çocuk koltuğun önüne kadar gidiyor (ölçüm yan etkisi, sorun değil). · küçük: akvaryumIsigi · çocuğun ulaşamadığı döşeme 0,8 m² (merkez x0.0 z-0.1) · hedef kanepe: çocuk ulaşamıyor (yol 1,0 m kala bitiyor) · 2 durum/1 adım, rota 6.9 m | Kumanda masanın yüzeyinin içinde doğup yere düşüyordu → masanın üstüne (y 0,725→0,77). |
| 35 `Sv34`<br>CocukOdasi · gece | 5 / 5 / 5 / 5 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. saklı (keşif): fener · 1 durum/1 adım, rota 1.9 m | — |
| 36 `Yp36_Baba`<br>Salon_B · gece | 3 / 5 / 5 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Kısmen: kanepe (3. adım) bölmenin arkasında, açılış kadrajında görünmüyor; kamera çevrilince görünür. **Çocuk başlangıcı:** Evet. Öneri: bölmeyi kısalt ya da kanepeyi görünür tarafa al. · çocuğun ulaşamadığı döşeme 0,6 m² (merkez x1.8 z1.8) · 3 durum/4 adım, rota 5.8 m | — |
| 37 `Yp37_Sut`<br>Mutfak · gece | 4 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet; 'odaYolu' yeri kamera çevirme sınırının dışında, ama yan geçiş yer olarak dokunulmuyor (bilgi). **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 6.6 m | — |
| 38 `Yp38_Gece`<br>Banyo_D · gece | 5 / 5 / 5 / 5 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. saklı (keşif): kopukYeri, anaVana · 3 durum/2 adım, rota 2.3 m | — |
| 39 `Sv39`<br>Koridor_D · gece | 2 / 4 / 5 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet (fener ve pil dresuarın içinde: çekmece açılınca görünür, tasarım gereği). **Çocuk başlangıcı:** Evet. küçük: pil · 3 durum/4 adım, rota 8.7 m | — |
| 40 `Yp40_Final`<br>CocukOdasi · gece | 4 / 4 / 5 / 5 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Sorunlu: çocuk ilk karede değil. saklı (keşif): fener, fenerPil, kurabiye · küçük: geceLambasi · 3 durum/5 adım, rota 4.5 m | — |

### Dünya 2

| Bölüm | Puanlar (Ok/Ak/Oda/Me/Bel/Zor) | Bulgular | Yapılan düzeltme |
|---|---|---|---|
| 41 `D2_41_SismeYatak`<br>EbeveynOdasi | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 5.1 m | — |
| 42 `D2_42_BalkonSepeti`<br>Balkon | 5 / 5 / 4 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 1 durum/1 adım, rota 1.5 m | — |
| 43 `D2_43_TatilValizi`<br>EbeveynOdasi_B | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 1,0 m² (merkez x1.1 z1.6) · 2 durum/2 adım, rota 2.0 m | — |
| 44 `D2_44_KilerRuzgar`<br>Banyo | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 2.4 m | Şampuan raf tahtasının içinde doğup düşüyordu → rafın üstüne (y 0,84→0,71). |
| 45 `D2_45_BalkonZili`<br>Salon | 4 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: yemlik, yem · çocuğun ulaşamadığı döşeme 0,6 m² (merkez x1.3 z1.8) · 2 durum/1 adım, rota 3.1 m · belge: küçük sapma (Zil adımı ve bedelli perde yolu görünmüyor; gizli ayı fazladan.) | — |
| 46 `D2_46_VidaliRobot`<br>CatiGaraj | 4 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: pil · 3 durum/2 adım, rota 3.0 m · belge: küçük sapma (Gizli muşamba yerine müzik kutusu.) | — |
| 47 `D2_47_KurabiyeKoku`<br>Mutfak_B | 4 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: elma · 2 durum/1 adım, rota 5.3 m · belge: küçük sapma (Gizli oyuncak yumurta yerine elma.) | Kurabiye tepsisi ocağın içinde doğuyordu → ocağın üstüne (y 0,98→0,91). |
| 48 `D2_48_MakyajFinal`<br>EbeveynOdasi | 4 / 4 / 5 / 3 / 4 / 3 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: pil · 5 durum/4 adım, rota 9.8 m · belge: küçük sapma (Gizli tarak seti yerine güneş gözlüğü.) | — |
| 49 `D2_49_SismeHavuz`<br>Balkon | 5 / 5 / 4 / 4 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 3.5 m · belge: küçük sapma (Gizli güneş şapkası yerine gözlük.) | — |
| 50 `D2_50_CatiBonus` (Bonus)<br>CatiGaraj | 5 / 5 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Bonus/özel: oyuncu yakalar ya da çocuk kısa yürür; 'ulaşılamayan döşeme' ölçüsü burada anlamsız. · çocuğun ulaşamadığı döşeme 10,7 m² (merkez x-0.2 z-0.5) · 1 durum/1 adım, rota 0.0 m | — |
| 51 `D2_51_BuharliAyna`<br>Banyo | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 2.4 m | — |
| 52 `D2_52_DolasikKablo`<br>Salon | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 5.5 m | — |
| 53 `D2_53_BalkonCicek` (TersGun)<br>Balkon_B | 5 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 3.8 m · belge: küçük sapma (Gizli kelebek yerine fırıldak.) | — |
| 54 `D2_54_KilerRecel`<br>Mutfak | 4 / 5 / 3 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: vantilatorOnu · 2 durum/1 adım, rota 2.9 m | — |
| 55 `D2_55_RecelPanik`<br>Mutfak | 5 / 5 / 5 / 3 / 5 / 2 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/6 adım, rota 0.0 m | — |
| 56 `D2_56_AtolyeFinal`<br>CatiGaraj_B | 5 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/3 adım, rota 7.3 m · belge: küçük sapma (Gizli çekiç yerine araba.) | — |
| 57 `D2_57_KapiBalon`<br>Koridor | 5 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 4.2 m · belge: küçük sapma (Gizli şemsiye yerine şapka.) | — |
| 58 `D2_58_BisikletPompa`<br>Balkon | 5 / 5 / 5 / 3 / 4 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 4.1 m · belge: küçük sapma (Gizli kuş yemliği yerine top.) | — |
| 59 `D2_59_HazineOku`<br>CocukOdasi | 4 / 4 / 5 / 4 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Sorunlu: çocuk ilk karede değil. saklı (keşif): kurabiye · 2 durum/1 adım, rota 3.3 m | Sihirli şapka yatağın içinde doğuyordu → yatağın üstüne (y 0,58→0,36). |
| 60 `D2_60_UtuFisi`<br>Mutfak_C | 5 / 5 / 4 / 2 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/3 adım, rota 2.0 m · belge: küçük sapma (Kayıtta araba belgeli; gizli ütü yok.) | Çocuk kedinin içinde başlıyordu → başlangıç seçimi (kurulum kodu) artık kedi/köpeğe 0,6 m'den yakın noktayı seçmiyor. |
| 61 `D2_61_SimSupurge`<br>EbeveynOdasi_B | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 0,6 m² (merkez x1.8 z1.8) · 3 durum/2 adım, rota 2.6 m | — |
| 62 `D2_62_BalkonBonus` (Bonus)<br>Balkon | 5 / 5 / 5 / 2 / 4 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 1 durum/1 adım, rota 2.1 m · belge: küçük sapma (Bonus; üç yoldan hortum/havuz yolu özetle görünmüyor.) | — |
| 63 `D2_63_DusAlarm`<br>Banyo | 5 / 5 / 4 / 2 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 2.0 m · belge: küçük sapma (Bedelli su vanası yok.) | — |
| 64 `D2_64_FirtinaFinal`<br>Balkon_B | 4 / 3 / 5 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Sorunlu: çocuk ilk karede değil. 4 durum/3 adım, rota 8.5 m | Çarşafın yarısı zeminin altındaydı (y 0→0,42); çocuk çarşafa ulaşamıyordu → masa takımı 0,3 m sağa; saksı1 masanın arkasında kalmasın diye (1,60; 0,90)→(2,00; 0,95). |
| 65 `D2_65_LavantaParfum`<br>EbeveynOdasi | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 4.6 m | — |
| 66 `D2_66_CatiGramofon`<br>CatiGaraj | 5 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 4.0 m · belge: küçük sapma (Gizli piyano+pil yerine yumak.) | — |
| 67 `D2_67_GarajYikama`<br>Bahce_C | 5 / 5 / 3 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 2.5 m · belge: küçük sapma (Gizli sünger/kova yerine top.) | — |
| 68 `D2_68_VantilatorFis`<br>Salon_D | 5 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 3.1 m · belge: küçük sapma (Bedelli şalter yok.) | Defter masanın içinden 13 cm düşüyordu (y 0,73→0,77); üçlü priz kanepenin arkasında görünmüyordu → (0,60; 1,95)→(1,15; 1,85). |
| 69 `D2_69_FindikEzmesi`<br>Mutfak_D | 4 / 5 / 5 / 3 / 4 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: elma · 4 durum/4 adım, rota 6.6 m · belge: küçük sapma (Gizli kuru üzüm yerine elma.) | — |
| 70 `D2_70_TamirHediye` (TersGun)<br>CatiGaraj | 5 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/3 adım, rota 3.2 m · belge: küçük sapma (Gizli pilot şapkası yerine gözlük.) | — |
| 71 `D2_71_CatiMerdiven`<br>Koridor_B | 5 / 5 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 3.3 m | — |
| 72 `D2_72_HazineFinal`<br>CatiGaraj_B | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/3 adım, rota 4.4 m | — |
| 73 `D2_73_GeceEbeveyn`<br>EbeveynOdasi · gece | 5 / 5 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/4 adım, rota 3.5 m | — |
| 74 `D2_74_YildizBalkon`<br>Balkon · gece | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 2.9 m | — |
| 75 `D2_75_TarcinSutu`<br>Mutfak_C · gece | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 4.6 m | — |
| 76 `D2_76_GeceMisir`<br>Salon · gece | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 1 durum/3 adım, rota 0.0 m | — |
| 77 `D2_77_GeceCamasir`<br>Banyo · gece | 5 / 5 / 3 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 2.2 m | — |
| 78 `D2_78_GeceBuhar`<br>Banyo_B · gece | 4 / 4 / 4 / 2 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Sorunlu: çocuk ilk karede değil. 2 durum/2 adım, rota 1.5 m | — |
| 79 `D2_79_KaranlikCati`<br>CatiGaraj · gece | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/3 adım, rota 4.3 m | — |
| 80 `D2_80_BuyukFinal`<br>EbeveynOdasi · gece | 3 / 5 / 5 / 3 / 5 / 3 | **Eşyalar doğru yerde mi:** Evet (gizli pil çift yatağın altında: keşif öğesi, tasarım gereği). **Çocuk başlangıcı:** Evet. küçük: pil, kapiKilidi · 5 durum/6 adım, rota 4.1 m | — |

### Dünya 3

| Bölüm | Puanlar (Ok/Ak/Oda/Me/Bel/Zor) | Bulgular | Yapılan düzeltme |
|---|---|---|---|
| 81 `D3_81_TipaAnahtar`<br>Banyo_D | 4 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (anahtar su kovasının dibinde: su kaldırma mekaniği gereği). **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 1.7 m | — |
| 82 `D3_82_LimonataTezgah`<br>Veranda | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 3.2 m | Makas masanın kenarının dışındaydı, açılışta yere düşüyordu → masanın üstüne (x −0,05→0,10; y 0,76→0,81). |
| 83 `D3_83_KumdakiDuduk`<br>PlajAvlu | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/2 adım, rota 4.5 m | — |
| 84 `D3_84_BuyukanneRadyo`<br>Mutfak | 5 / 5 / 3 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 3.1 m | — |
| 85 `D3_85_FincanKulesi`<br>Salon | 4 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (gizli yastık koltukta, koltuk minderinin altında: tasarım gereği saklı). **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 1,4 m² (merkez x1.5 z1.1) · 2 durum/1 adım, rota 3.0 m | — |
| 86 `D3_86_RanzaYelkenli`<br>CocukOdasi_D | 4 / 4 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Sorunlu: çocuk ilk karede değil. 3 durum/2 adım, rota 3.4 m | Sandalye ranzanın içine 20 cm girmişti → ranzaya dayalı ama dışında (x −0,60→−0,40). |
| 87 `D3_87_GunesAynasi`<br>Salon_B | 4 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (yumak çamaşır sepetinin içinde; çocuğun hedefi, sepete bakınca görünür). **Çocuk başlangıcı:** Evet. küçük: top · çocuğun ulaşamadığı döşeme 0,6 m² (merkez x1.8 z1.8) · 2 durum/1 adım, rota 4.4 m | — |
| 88 `D3_88_IlkGunFinal`<br>Veranda_B | 4 / 5 / 5 / 3 / 5 / 2 | **Eşyalar doğru yerde mi:** Evet (anahtar su kovasının dibinde: su kaldırma mekaniği gereği). **Çocuk başlangıcı:** Evet. 4 durum/6 adım, rota 5.7 m | — |
| 89 `D3_89_DarBoruYildiz`<br>PlajAvlu | 4 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: yildiz · 2 durum/2 adım, rota 3.7 m | — |
| 90 `D3_90_MeyveBonus` (Bonus)<br>Veranda | 5 / 5 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Bonus/özel: oyuncu yakalar ya da çocuk kısa yürür; 'ulaşılamayan döşeme' ölçüsü burada anlamsız. · çocuğun ulaşamadığı döşeme 15,2 m² (merkez x0.1 z-0.3) · 1 durum/1 adım, rota 0.0 m | — |
| 91 `D3_91_KumbaraLabirent`<br>CocukOdasi_B | 5 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 2.4 m · belge: küçük sapma (Gizli plastik para yok, küp var.) | — |
| 92 `D3_92_DortHediye`<br>Salon | 5 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 3.0 m · belge: küçük sapma (Gizli geri sar yerine müzik kutusu.) | — |
| 93 `D3_93_BorekVeranda`<br>Mutfak_B | 4 / 5 / 3 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. küçük: vantilatorOnu · 3 durum/2 adım, rota 1.6 m | — |
| 94 `D3_94_KumKalesi` (TersGun)<br>PlajAvlu_B | 5 / 3 / 4 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/4 adım, rota 9.9 m | — |
| 95 `D3_95_HamurPanik`<br>Mutfak | 5 / 5 / 5 / 3 / 4 / 2 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/6 adım, rota 0.0 m · belge: küçük sapma (Gizli aşçı şapkası yok, süpürge.) | — |
| 96 `D3_96_CaySaatiFinal`<br>Salon_B | 4 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet (yumak çamaşır sepetinin içinde; tasarım gereği). **Çocuk başlangıcı:** Evet. çocuğun ulaşamadığı döşeme 0,6 m² (merkez x1.8 z1.8) · 4 durum/3 adım, rota 5.2 m · belge: küçük sapma (Gizli keçe düğme yok.) | — |
| 97 `D3_97_TavsanGolge`<br>CocukOdasi | 5 / 5 / 5 / 3 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/1 adım, rota 5.6 m | — |
| 98 `D3_98_PlajCantasi`<br>Koridor | 5 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 4.2 m · belge: küçük sapma (Anahtarı askıya as adımı ve şnorkel yok.) | — |
| 99 `D3_99_SallananFanus`<br>Salon | 5 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 1.9 m · belge: küçük sapma (Gizli kurmalı balık yerine ördek.) | — |
| 100 `D3_100_TelsizYuz`<br>Veranda | 4 / 5 / 4 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet (telsiz yan odada; K2 kamerasında görünüyor — ölçüm K1'den yapıldığı için 'örtülü' çıktı). **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 4.0 m · belge: küçük sapma (Gizli parti düdüğü yerine kurabiye.) | — |
| 101 `D3_101_YuzenKilit`<br>Banyo | 4 / 5 / 5 / 4 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet (anahtar küvetin dibinde: su kaldırma mekaniği gereği). **Çocuk başlangıcı:** Evet. saklı (keşif): kilit · 4 durum/4 adım, rota 2.0 m | — |
| 102 `D3_102_SismeKablo`<br>PlajAvlu | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 4.2 m | — |
| 103 `D3_103_YastikDedektor`<br>CocukOdasi_B | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/3 adım, rota 4.2 m | — |
| 104 `D3_104_AvluFinal`<br>PlajAvlu_B | 4 / 5 / 4 / 3 / 5 / 3 | **Eşyalar doğru yerde mi:** Evet (anahtar su kovasının dibinde: su kaldırma mekaniği gereği). **Çocuk başlangıcı:** Evet. 4 durum/6 adım, rota 6.2 m | — |
| 105 `D3_105_RecelDenge`<br>Mutfak_B | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/2 adım, rota 2.2 m | — |
| 106 `D3_106_YazlikBonus` (Bonus)<br>Salon | 5 / 5 / 4 / 2 / 5 / 4 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. Bonus/özel: oyuncu yakalar ya da çocuk kısa yürür; 'ulaşılamayan döşeme' ölçüsü burada anlamsız. · 1 durum/1 adım, rota 4.2 m | — |
| 107 `D3_107_PlajKutuVana`<br>Veranda | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/3 adım, rota 4.8 m | Çarşafın yarısı zeminin altındaydı → y 0,04→0,46. |
| 108 `D3_108_KumsalKacagi`<br>Koridor | 5 / 5 / 5 / 3 / 4 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/3 adım, rota 5.0 m · belge: küçük sapma (Gizli dürbün yerine gözlük.) | Çocuk kedinin içinde başlıyordu (kurulum kodu, bkz. 60); güneş gözlüğü dresuarın içinde doğuyordu → üstüne (y 0,95→0,82). |
| 109 `D3_109_KusBanyosu`<br>PlajAvlu | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/2 adım, rota 3.3 m | — |
| 110 `D3_110_BuyukannePasta` (TersGun)<br>Mutfak | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/4 adım, rota 3.9 m | — |
| 111 `D3_111_KuvetKablo`<br>Banyo | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/4 adım, rota 1.5 m | — |
| 112 `D3_112_PanayirFinal`<br>Veranda_B | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/4 adım, rota 5.9 m | — |
| 113 `D3_113_GeceLabirent`<br>CocukOdasi · gece | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 2.9 m | — |
| 114 `D3_114_UyuyanBuyukanne`<br>Salon · gece | 5 / 5 / 4 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/3 adım, rota 2.0 m | — |
| 115 `D3_115_GeceBalina`<br>Veranda · gece | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 2 durum/2 adım, rota 2.3 m | — |
| 116 `D3_116_KaranlikKum`<br>PlajAvlu · gece | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/3 adım, rota 4.2 m | — |
| 117 `D3_117_GeceDondurma`<br>Salon · gece | 5 / 5 / 3 / 3 / 4 / 3 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 3 durum/6 adım, rota 0.0 m · belge: küçük sapma (Gizli battaniye/kâse yerine süpürge.) | — |
| 118 `D3_118_GeceSuKilit`<br>Mutfak · gece | 3 / 5 / 4 / 4 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet (anahtar su kovasının dibinde: su kaldırma mekaniği gereği). **Çocuk başlangıcı:** Evet. saklı (keşif): dolap · küçük: gider, anahtar, tipa · 4 durum/4 adım, rota 3.7 m | — |
| 119 `D3_119_GeceDenizalti`<br>Banyo_D · gece | 5 / 5 / 5 / 3 / 5 / 5 | **Eşyalar doğru yerde mi:** Evet. **Çocuk başlangıcı:** Evet. 4 durum/5 adım, rota 1.8 m | — |
| 120 `D3_120_TatilFinal`<br>Veranda · gece | 3 / 5 / 5 / 3 / 5 / 3 | **Eşyalar doğru yerde mi:** Evet (anahtar kova dibinde; lamba/balina/radyo yan odada, K2'de görünüyor; albüm saksının yanında, modeli zeminin 9 cm altına taşıyor — çarpıştırıcıya göre doğru duruyor). **Çocuk başlangıcı:** Evet. küçük: lambaOnu · 5 durum/7 adım, rota 6.5 m | — |
