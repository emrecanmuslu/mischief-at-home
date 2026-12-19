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
