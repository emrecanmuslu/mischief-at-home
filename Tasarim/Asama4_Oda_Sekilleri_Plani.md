# Aşama 4 — Oda Şekilleri Uygulama Planı (2026-12-19)

> Kaynak tasarım: `Tasarim/Oda_Sekilleri_ve_Yerlesim_Sistemi.md` (A/B/C/D, %0 kör nokta, 3 katman). Bu belge onun **1–40 bölüme nasıl uygulanacağını** anlatır.
> Kullanıcı kararı (2026-12-19): kalan aşamalar Claude'un inisiyatifiyle yapılır, kullanıcı sonda toplu kontrol eder. Bu plandaki tasarım sapması sonda kullanıcıya sorulacak (§6).

## 1. Ölçüm: içe kesen şekiller 1–40'ı bozar
Her bölümün yerleşimi tarandı (`BolumListesi`, odaSiniri'ne göre normalize; B = arka-sağ 1/3 köşe, C = arka iki köşe 1/6, D = arka-sağ köşegen):

- B (L, arka-sağ köşe içe basamak): **35/40 bölümde** o köşede eşya var (kanepe, yatak, konsol, küvet, klozet, tezgâh eşyası…). Arka-sağ köşe, kamera (`KAM 1`, sol-ön) onu en iyi gördüğü için bölüm tasarımlarının asıl sahnesi.
- D (köşe kesik): 30/40 bölümde çakışma. C (cumba köşeleri): 30/40.
- Odaların boyutu 5×5 değil: Salon 5×5, Bahçe 5×5 (Sv32 5×6,2), Mutfak 4,5×4,5 (Sv12 2,4×4,5), Çocuk 4×4, Banyo 3×3, Koridor 2,4×5,6.

Sonuç: eşyaları taşımak 35 bulmacayı yeniden tasarlamak demek (risk çok büyük, kullanıcı kararı "40 bölüm bozulmaz" ile çelişir).

## 2. Karar: şekil dışa açılır, oyun alanı aynı kalır
- `odaSiniri`, eşya konumları, kamera yeri **hiç değişmez**. Şekil yalnız **görünen iki duvarda (arka +Z, sağ +X)** dışarı doğru mimari olarak uygulanır:
  - **A — Klasik:** bugünkü oda.
  - **B — L / niş:** arka-sağ köşede duvar dışarı çekilir (sağ duvarın arka parçası +X'e ~0,9 m); oluşan niş kameraya dönük, %0 kör nokta. İçine çarpışmasız dekor (bitki/lambader/puf) konur; eşya oraya bırakılamaz (sınır aynı) ama dolu göründüğü için "boş zemin" hissi yok.
  - **C — Cumba:** arka duvarın ortası 45° trapez cumba olarak dışarı açılır (derinlik ~0,7 m), pencere + sedir. Yan yüzler 45° olduğu için kamera iki ucunu da görür.
  - **D — Panoramik köşe:** arka-sağ köşe 45° pah, iki duvar parçası yerine büyük köşe penceresi (dış manzara). Pah dışa doğru (köşe noktası sınırın dışında), oyun alanı kesilmez.
- Uygunluk denetimi (kodda, bölüm başına): değiştirilen duvar parçasının önünde **duvara asılı / duvara yaslı yüksek** eşya varsa (konum duvar çizgisine ≤0,35 m, y > 0,3 m ya da kapı/pencere/raf/tablo/saat) o şekil o bölüm için **yasak**. Yerdeki eşyalar serbest.

## 2b. Öbür yapay zekânın 24 tasarımıyla eşleme (`Araclar/Blender/oda_sekilleri/onizleme/*.png` incelendi)
| Oda | A | B | C | D | 1–40'ta uygulanış |
|---|---|---|---|---|---|
| Salon | kare | L (içe) | cumba (dışa) | köşe kesik (içe) | B ve D dışa açılan niş / panoramik köşe olarak; C aynen |
| Çocuk | kare | L + çadır köşesi (içe) | cumba (dışa) | köşe kesik + ranza (içe) | B/D dışa; çadır ve ranza yalnız boş alanda |
| Koridor | dar uzun | merdiven sahanlığı | sekizgen (köşeler içe) | ahşap kemer | B merdiven yalnız boş alanda; C köşe pahları dışa; D kemer duvar süsü (alan kesmez) |
| Mutfak | L tezgâh | ada tezgâh | kiler nişi (dışa) | uzun galeri + bar | B ada ve D bar yalnız boş alanda; C aynen |
| Banyo | kare | spa platformu | cam duşakabin | çamaşır nişi (dışa) | B/C yalnız boş alanda; D aynen |
| Bahçe | çitli çim | pergola | taş teras + havuz | patika + sebze tarhı | yapılar oyun alanında eşya olmayan yere ya da çit hattına |
- "Boş alan" denetimi: yapının taban izi bölümdeki hiçbir yerleşime ≤0,4 m yaklaşmamalı ve kameradan bölüm eşyalarını kapatmamalı; olmuyorsa o şekil o bölümde seçilmez.
- Meta Ev (Aşama 5) tasarımların **asıl** hâllerini kullanır (içe kesen L/kesik dahil), çünkü orada bulmaca yok.

## 3. Bölüm–şekil dağıtımı
- Her oda tipi için A/B/C/D, bölüm sırasına göre **ardışık iki bölüm aynı oda+şekil olmayacak**, her oda tipinde dört şekil de en az bir kez görünecek biçimde dağıtılır.
- Sabit tohum: dağıtım kod içinde tablo (`OdaSekilTablosu`); "rastgele" görünür ama her kurulumda aynı (oynanış tutarlı).
- Uygunluk denetimi yasak dediği şekil seçilmez; seçilecek şekil kalmazsa A.
- Tablo kurulumdan sonra `Loglar/OdaSekilleri.txt`'ye yazılır (bölüm, oda, şekil, gerekçe).

## 4. Çeşitlilik katmanları (oyunu bozmadan)
1. **Şekil** (A/B/C/D, yukarıda).
2. **Renk:** bölümün `tema`'sı (RenkTemasi) zaten var; duvar/zemin/lambri renkleri oda başına 4 paletten seçilir (sıcak toprak + keçe paleti, neon/soğuk gri yok).
3. **Katman 2 dekor (statik, çarpışmasız, StaticBatching):** lambri + süpürgelik (görünen duvarlarda), nişe/cumbaya/köşeye `meta_ev_dekor` FBX'leri (Monstera, Lambader, Puf, KitaplıkMini, DuvarSaati…). Dekor yalnız oyun alanının **dışına** (niş, cumba) ya da duvar üstüne, oynanış eşyasından ≥0,4 m uzağa konur; asla tıklanabilir değildir, ışını engellemez (Ignore Raycast).

## 4b. Odaların bugünkü duvar düzeni (ölçüm)
- Görünen duvarlar `DuvarArka` (+Z) ve `DuvarSag` (+X); duvarlar oyun sınırının ~0,15 m dışında (Salon 2,65; Mutfak 2,40; Çocuk 2,15; Banyo 1,65; Koridor sağ 1,35 / arka 2,95 ve arkada kapı boşluğu).
- Duvar süsleri odaya gömülü: Salon pencere+korniş+kapı; Mutfak arka/sağ fayans, saat, tezgâh+lavabo+dolaplar, baharat rafı; Çocuk pencere+yıldızlar; Banyo karo/bordür/derz, pencere, kapı; Koridor dış kapı, interkom, ayna, sahanlık; Bahçe ev cephesi, çit, çalılar (duvarsız).
- Bu yüzden varyant kurucu **duvar parçasını yalnız süssüz bir aralıkta** değiştirir; süsün olduğu aralıktaki şekil o oda için seçilmez. Bahçede şekil = arka çit hattının dışına konan yapı (B pergola/çardak, C taş teras + mini havuz, D taş patika + sebze tarhı; `oda_yapilari` FBX'leri), oyun alanına girmez.

## 5. Teknik
- `SahneKurucu.OdaSekilleri.cs` (yeni): mevcut 6 oda kurucusunun duvar parçalarını şekle göre üretir → `Prefablar/Oda/<Oda>_<B|C|D>.prefab` (A = bugünkü prefab). Kutu3B duvarlar (bugünkü dil), pencere/sedir/pah parçaları da Kutu3B; dekor FBX.
- `OdaSekilleriniUygula()`: kurulum hattına (`IcerikKur`, `YeniPlanKur`, `BolumleriYenidenKur`) bölümler kurulduktan sonra; her `BolumVerisi.oda`'yı tabloya göre varyanta bağlar. Idempotent.
- Performans: varyant başına ek çizim ≤ 6 (statik birleştirme), ek ışık yok, dekor mobil üçgen sınırında.
- Meta Ev (Aşama 5) aynı varyant prefablarını kullanır (B=10★, C=15★, D=20★).

## 6. Doğrulama
- Her varyant prefab: kamera yerinden ekran görüntüsü (kör nokta yok, duvar kamerayı kesmiyor).
- 40 bölüm: `SeviyeTest.Regresyon(1, 40)` (Aşama 2 + 4 sonrası **tek** regresyon) + her bölümün açılış kadrajı görüntüsü, onay sayfası.
- Kullanıcıya sonda sorulacak: "Şekiller içe değil dışa açıldı (bölümler bozulmasın diye); Meta Ev'de de böyle mi kalsın?"

## 7. Uygulama sonucu (2026-12-19)
Kod: `Assets/_Oyun/Kod/Editor/SahneKurucu.OdaSekilleri.cs` — menü `Yaramaz/Entegrasyon/Oda şekillerini uygula`; `İçeriği Kur`, `Yeni Plan · 40 bölümü kur` ve `Bölümleri Kur` hatlarında bölümler kurulduktan sonra çalışır (idempotent: varyantlar her seferinde A'dan yeniden üretilir). Çıktı `Prefablar/Oda/<Oda>_B|C|D.prefab` (18 prefab) ve `Loglar/OdaSekilleri.txt`.

**Varyantlar (hepsi dışa; odaSiniri, eşyalar, kamera aynı):**
| Oda | B | C | D |
|---|---|---|---|
| Salon | L niş (sağ duvar arka parçası; bitki, puf, raf) | cumba (sağ duvar ön parçası; 3 pencere + sedir) | panoramik köşe pahı (büyük pencere + bitki) |
| Mutfak | niş (sağ duvar; küçük kitaplık, baharatlık, çay takımı, saat) | kiler nişi (sağ duvar; iki raf, kavanozlar) | kahvaltı cumbası (pencere + sedir + çay takımı) |
| Çocuk | L oyun köşesi (arka-sağ köşe; kilim, sandık, tren, puf, bayrak) | köşe cumbası (2 pencere + L sedir + gece lambası) | köşe pahı (panoramik pencere + denizlik) |
| Koridor | antre nişi (ayaklı portmanto) | fuaye cumbası (pencere + sedir) | ahşap kemer (dış kapı önü, alan kesmez) |
| Banyo | bank nişi (arka duvar; ahşap bank, bitki, raf) | pencereli köşe pahı (sağ duvar arka parçası) | havlu nişi (raf dolabı + bitki) |
| Bahçe | pergola/çardak | taş teras + mini havuz | taş patika + 2 sebze tarhı |
- Açılan duvar aralığına görünmez sınır çarpıştırıcısı (`SekilSinir`, Ignore Raycast) konur: eşyalar ve çocuk nişe giremez, NavMesh de görür. Cep duvarları aynı Kutu3B dili ve tema adıyla (`DuvarArka`/`DuvarSag`) kurulur, süpürgelik / karo + bordür cebe uzar, zemin cebin altına 3 mm alçak uzar (titreşme yok). Tavan uzatılmadı (A'nın tavanı alttan görünmüyor; uzantının yan yüzü duvar üstünde yüzer görünüyordu).
- Dekor `SekilDekor` altında: çarpışmasız, Ignore Raycast, BatchingStatic, renk FBX malzemesinden (`ModelRengi`), yalnız ana gövde gölge verir; `BolumYoneticisi.OdaBirlestir` dekoru da odanın birleşik ağına katar (ek Update/ışık yok). FBX'ler `Modeller/OdaSekil/` (17 dosya, sade içe aktarım).

**Plandan sapmalar ve gerekçe:**
1. Uygunluk kuralı "orta" yapıldı: değiştirilen aralığın ≤0,35 m önünde **asılı** (y > 0,95 ya da Tablo/Saat/Çizelge/Askı/Ayna/Sigorta/Düğme/Raf/Pencere/Kapı/Portmanto adlı) ya da **1,2 m'den yüksek** eşya veya bölme varsa yasak (aralık ±0,1 m payla). Plandaki "y > 0,3 m" kuralı hemen her bölümde her şekli yasaklıyordu.
2. Kör nokta denetimi eklendi: cep tabanının %85'i bölüm kamerasından (`kameraYeri`) açılan aralıktan ve **bölmelerin** (olcek'li kutular) arkasında kalmadan görünmeli. Bölmeli bölümlerde (ör. Yn12, Sv34, Yp36'nın B'si) şekil bu yüzden düştü.
3. Şekiller arka değil çoğunlukla **sağ duvarda**: arka duvarların süssüz aralığı az (pencere, tezgâh, fayans, buzdolabı). Mutfak C kileri arka sol yerine sağ duvarda (arka solun önünde buzdolabı/raf). Banyo C (cam duşakabin) ve B (spa platformu) nişe ancak oyuncak boyunda sığdığı için yerine pencereli pah ve bank nişi; çamaşır nişi de bölüm 21'in kendi çamaşır makinesiyle çift makine olmasın diye havlu nişi oldu.
4. Yapıların oyun alanı içine konmadı: Mutfak adası, kahvaltı barı, Koridor merdiveni, cam duşakabin ve spa platformu **Meta Ev'e** (Aşama 5) bırakıldı (1–40'ta boş zemin yok). Bahçe yapıları sağ çitin ardında.
5. Çocuk B/C/D aralığı x 1,45'ten başlar (1,2'de tablo/uyku çizelgesi kenarı vardı); Koridor B/C aralığı z −2,30…−1,25 (portmantonun kenarı).

**Dağıtım (sabit tablo, `Loglar/OdaSekilleri.txt`):** Salon 1A 4C 8A 15D 17A 20A 23C 30B 34A 36C · Çocuk 2C 12D 14A 28A 33B 35A 40A · Mutfak 3A 6B 11D 16C 19B 29D 37A · Banyo 5A 10A 21D 26B 38C · Koridor 7A 13D 18B 22C 24D 31A 39D · Bahçe 9A 25B 27C 32D. Her oda tipinde dört şekil de var; aynı oda tipinin ardışık iki bölümü aynı (A dışı) şekli almaz. 24/40 bölüm şekilli.

**Doğrulama:** derleme temiz, konsolda bu işten hata yok. 18 varyant ve 40 bölüm play modda açılıp bölüm kamerasından görüntülendi; bulunup düzeltilenler: tek kenarlı pahta duvar ve pencere içe dönüyordu (yön oda merkezine göre), Çocuk köşesinde kesilmeyen duvar ucu pah önünde sütun gibi duruyordu (köşe de kesildi), Salon B/D penceresi köşe aralığında süs sayılıyordu (öbür duvarın süsü ayrıldı), tavan uzantısı yüzüyordu (kaldırıldı), pergola çite biniyordu ve FBX pivotları ortada değildi (dekor ayak izine göre ortalanır), Yn12'de cep bölmelerin arkasında kalıyordu (bölme örtmesi denetime eklendi). Onay sayfası: 40 küçük resim (bölüm adı + şekil).
**Regresyon (tek, 2026-12-19):** `SeviyeTest.Regresyon(1, 40)` → **40/40 GEÇTİ**. Seviye 11 ve 33'te "hata=1" yalnız DOTween uyarısı (önceki bölümün `BaloncukBulutu`/`B4_Yagmur` gecikme tween'i bölüm değişirken öldürülüyor; şekille ilgisiz). Seviye 31 (Sv20) bu koşuda 30'dan sonra sorunsuz geçti; "saksı kırıldı" kazası yeniden çıkmadı, kök neden bulunamadı (açık kalıyor, ara sıra).
**Kullanıcıya sorulacak:** "Şekiller içe değil dışa açıldı (bölümler bozulmasın diye); Meta Ev'de de böyle mi kalsın?" ve "Banyo B/C ile Mutfak ada/bar, Koridor merdiveni yalnız Meta Ev'de — uygun mu?"

## 8. Revizyon: şekiller içe (kullanıcı kararı 2026-12-20, §2'nin yerine geçer)
- **İçe kesik (tür I):** Salon B (L 1,6 m), Salon D (pah 1,8 m + cep pencere), Çocuk B (L 1,2), Çocuk D (pah 1,4 + pencere), Ebeveyn B (L 1,6), Koridor C (sekizgen: arka-sağ ve ön-sağ köşeler 0,45 m pah; diafon sağ duvara alındı). Kesik hep arka-sağ köşede (Meta Ev önizlemeleriyle aynı). Pencere/tablo L basamağının yüzüne taşınır, duvarlar `DuvarKes` ile kırpılır, yeni iç duvarlar çarpışmalı (NavMesh) ve süpürgelikli.
- **Bölüm yerleşimi:** `BolumSekilleriniBagla` kesikte kalan eşyaları bölüm varlığında taşır (duvara yaslı olan L basamağına ya da duvar boyunca, öbürleri içeri; üstündekiler ve üstünde başlayan çocuk birlikte; asılılar kendi duvarında ya da basamak yüzünde). Taşınacak yer yoksa o şekil yasak, sıradaki uygun şekle ya da A'ya düşer.
- **Yapı şekilleri (tür Y):** Mutfak B ada, Mutfak D kahvaltı barı, Koridor B ahşap merdiven, Banyo B spa platformu, Banyo C cam duşakabin. Oda A'nın kopyası; yapı `SekilYapi_*` prefabı olarak (Meta Ev FBX'i, çarpışmalı) bölüme `sekilYapi` kimlikli yerleşimle eklenir. Yer ızgara aramasıyla bulunur: kapı önü, kamera yanı, dar geçit (0,2–0,6 m), asılı eşya önü ve kameradan eşya/çocuk örtme yasak; gerekirse küçük eşyalar (≤ 0,8 m, ≤ 0,9 m yükseklik) en çok 1 m (banyoda 1,6 m) kaydırılır.
- **Dışa kalanlar (mantığına göre):** cumba (Salon C, Çocuk C), kiler nişi (Mutfak C), kemer (Koridor D), havlu/çamaşır nişi (Banyo D), bahçe çeşitleri.
- Dağılım ve gerekçeler `Loglar/OdaSekilleri.txt`'de; her oda tipinde dört şekil en az bir kez (Ebeveyn yalnız A/B).
