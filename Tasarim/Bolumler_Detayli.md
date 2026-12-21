# Mischief at Home — 40 Bölüm Detaylı Tasarım (yapay zeka için)

Tarih: 2026-12-15. Bu dosya, oyunu hiç görmemiş bir yapay zekanın 40 bölümü canlandırabilmesi/yeniden kurabilmesi için tek başına okunacak özet kaynaktır. Bölümlerin ayrıntılı tanımı `Bolum_Yeniden_Tasarim.md`'den derlendi; uygulamadaki sapmalar en sondaki "Uygulama durumu ve sapmalar" bölümünde yazılı (oradaki not, tanımdan önce gelir).

> 2026-12-20 Revize 6: belge bölümlere göre güncellendi (kuşbakışı denetimi). Oyundaki gerçek 40'lık sıra, gizli çözümler ve anne sayaçları en sondaki **"Revize 6 — gerçek sıra"** tablosunda; numara ya da gizli eşya çelişirse o tablo geçerlidir.

## Oyunun özü
- **Tür:** dikey (portre) mobil, fizik tabanlı bulmaca. Kamera bir **ev güvenlik kamerası** gibi odaya yukarıdan, köşeden bakar (ince krem köşe çerçeveleri, "● KAYIT" ve "ODA · KAM n" rozetleri; renkler canlı, sis/pus yok).
- **Kahraman:** 2–3 yaşında afacan bir erkek çocuk (yeşil, karpuz desenli pijama/tulum, kahverengi saç). Her bölümde başının üstündeki **düşünce balonu** ve üstteki **plan kartı** ile bir yaramazlık planını gösterir (ör. vazoyu tekmelemek, kedinin kuyruğunu çekmek, unu dökmek).
- **Oyuncu:** çocuğa dokunmaz; ev eşyalarını **sürükler, bırakır, dokunarak çalıştırır, açar/kapatır, çevirir**. Amaç kazayı önlemek: tehlikeli eşyayı kaldırmak, yolu kesmek, çocuğa asıl istediği şeyi vermek (ilgi etiketi uyarsa kabul eder, uymazsa reddeder), hayvanı yönlendirmek.
- **Akış:** kısa yükleme ekranı (Revize 4b) → bölüm başında kısa "plan anı" (çocuk kameraya bakıp kıkırdar, hedefi gösterir; hedef parlar, plan kartı açılır; dokununca geçilir, bitirilmiş bölümde kısa) → çocuk hedefe yürür/koşar/sinsice gider; hedefe yaklaşınca **ağır çekim** sayacı (genelde 20 sn, 2,5 m) başlar → oyuncu çözerse çocuk sevinir ve kısa bir oyun anı oynar; çözemezse **komik kaza** (efekt, yakın plan, donmuş kare, kaza panosu ve kaza yazısı).
- **3 yıldız:** (1) kazayı önle/çöz, (2) **Temiz ev** — hiç kaza/bedel yok, (3) **gizli çözüm** — çocuğun asıl isteğini bulmak (bonus). "Bedel"li çözüm bölümü bitirir ama Temiz ev yıldızını götürür.
- **Yardımlar:** ipucu düğmesi (adım adım), ilk kazada bir kez bedava ipucu; "Yakından bak": eşyaya dokununca büyük önizleme, adı ve yetenekleri (açılır, çevrilir, basılır…) gösterilir ve oyun durur.
- **Gece bölümleri (33–40):** ev kamerası gri **kızılötesi gece görüşüne** geçer; karanlık bölümlerde (35, 39) yalnız ışığın aydınlattığı yer görünür/dokunulur.
- **Görsel dil:** her şey **keçe (felt)** dokulu, yumuşak, el yapımı oyuncak hissi; doğal, kırık renkler (neon yok); hiçbir nesne yassı disk olarak modellenmez. Sesler akustik, dünyada 3B; adım sesi zemine göre (ahşap/fayans/halı/çim).
- **Koordinatlar:** metre; x sağ, y yukarı, z derinlik (arka duvar +z). Oda yarı genişlikleri: Salon ±2,5 · Çocuk odası ±2 · Mutfak ±2,25 · Banyo ±1,5 · Bahçe ±2,5. Duvar öğeleri sağ (+x) ve arka (+z) duvarda.
- **Bölüm sırası notu:** 2026-12-15'ten beri 5. ve 6. seviyelerin yeri değişti (5 = Koridor/Ruj, 6 = Banyo/Köpük); başlıklarda doğru sıra yazar.

---

## Tasarım ilkeleri, renk temaları ve yerleşim kodları

## 1. İlkeler (çeşitlilik kuralları)

1. **Aynı oda arka arkaya gelmez.** Aynı oda bir bölümde (8 seviye) en çok 3 kez gelir. Her gelişte **yerleşim** farklıdır (bkz. 1.1).
2. **Bir eşya türü en çok 2 seviyede çözüm olur.** "Çözüm" doğru, alternatif ve gizli yolun hepsini kapsar. **Finaller muaf**: final, öğrenilen araçların birleşimidir. Ayıcık Dünya 1'de yalnız 1 kez çözüm olur.
3. **Verilen eşya plana bağlı olmalı.** Çocuk yalnız isteğiyle ilgili eşyayı alır. Öbürünü başını sallayıp geri fırlatır (`Reddet`). Örnek: şapka istiyor → kova; kar istiyor → kar küresi; elma suyu istiyor → gerçek elma suyu. Bu kural kodda **ilgi etiketi** ile otomatik işler (sistem 2). Her seviyede "neden bu eşya?" sorusunun bir cümlelik cevabı tabloda yazılıdır.
4. **Yazılan her eylem görünür.** Çocuk balonda ne planlıyorsa ekranda onu adım adım yapar: alır, taşır, koyar, tırmanır, arar, sever, çeker. Plan yazısı ancak eylem animasyonu varsa yazılır (sistem 1).
5. **Yeni mekanik takvimi:**
   - 1–8: temel fiiller, neredeyse her seviyede bir yeni fiil (öğretim).
   - 9'dan sonra: her 3–5 seviyede bir **yeni mekanik**, ardından 1–2 seviye içinde **remiks** (aynı mekanik başka odada ya da başka amaçla).
   - Finaller (8, 16, 24, 32, 40): o bölümün fiillerinden 3 adımlı plan, her adımda yeni ağır çekim. "Her 10 seviyede boss" fikri 5×8 yapıya uyarlandı: boss = bölüm finali.
6. **Zorluk eğrisi testere dişi:** bölüm içinde yükselir, finalde tepe yapar, yeni bölüm bir "nefes" seviyesiyle başlar. Ters Gün ve Bonus seviyeleri azaltıldı (2 Bonus, 1 Ters Gün). Hiçbiri kaynak seviyenin hemen arkasına gelmez.
7. **Her seviyenin bir "aha!"sı vardır.** Bu, kısa ve şaşırtan doğru fikirdir; tabloda yazılıdır. Aha'sı "eşyayı yükseğe koy" olan seviye Dünya 1'de en çok 3 tanedir.
8. **Yanlış hamleler komik kazayla biter.** Çocuk incinmez. Her yanlışın gerekçesi vardır (alçak yer = çocuk yetişir). Envanter §4–5 kuralları aynen geçerlidir.

### 1.1 Yerleşim ve renk çeşitleri (kodlar)

Mobilyalar aynı kalabilir ama **plan ve dizilim** her seviyede değişir. İlk aşamada mevcut kare odaların içine **ara duvar (Bölme)** konarak yeni şekiller elde edilir (ucuz yol, sistem 3a).

| Kod | Şekil | Tarif |
|---|---|---|
| **A** | Kare (mevcut) | Mevcut oda; mobilya dizilimi seviyeye göre değişir |
| **B** | L | Arka-sağ çeyrek bir bölmeyle kapatılır (gömme dolap/kiler çıkıntısı); oda L olur, köşe arkası görünmez |
| **C** | Dar uzun | Sol ya da ön şerit bölmeyle kapanır (ör. Salon 5×3, Mutfak galeri 4,5×2,2) |
| **D** | Köşe | Ana mobilya çapraz köşeye; halı 45°; oda ortası boş "sahne" |
| **E** | İki oda | Ortadan kapı aralıklı bölme; ikinci oda (yemek köşesi, hol, çocuk odası girişi); kamera çocuğu izler |

| Tema | Duvar A / B | Zemin | Halı / vurgu | Kullanım |
|---|---|---|---|---|
| T1 Krem-Kiremit (mevcut) | krem / bej | bal rengi tahta | mavi | gündüz salon |
| T2 Adaçayı | açık adaçayı / zeytin | açık meşe | hardal | çocuk odası, salon |
| T3 Gök-Gri | buz mavisi / gri mavi | ceviz | kiremit | koridor, salon |
| T4 Hardal | hardal / krem | kızıl tahta | yeşil | mutfak, çocuk odası |
| T5 Gül kurusu | gül kurusu / toz pembe-bej | açık gri tahta | lacivert | salon, çocuk odası |
| T6 Nane fayans | nane / beyaz | beyaz karo | sarı | banyo |
| T7 Gece | lacivert ton (aynı temanın gece hali) | koyu | sıcak sarı ışık | uyku bölümü (`gece = true` ile) |
| T8 Bahar / Yaz / Yağmur | manzara ve çim tonu | çim | çiçek rengi | bahçe |

---


---
## 40 bölümün listesi (bölümler ve tablo)

## 2. 40 seviyenin yeni listesi

Sütunlar: Oda + yerleşim (şekil · dizilim · tema) | Çocuğun planı (görünür adımlar) | Çözüm(ler) ve neden mantıklı | Mekanik (YENİ = ilk geliş) | Z (zorluk 1–10) | Kaynak (koru / değiştir / yeni · eski ad).

### Bölüm 1 · Günaydın (öğretim)

| # | Oda + yerleşim | Plan (görünür adımlar) | Çözüm · neden | Mekanik | Z | Kaynak |
|---|---|---|---|---|---|---|
| 1 | Salon A · masa sağ önde, raf sağ duvarda · T1 | Elinde papatyalar, annenin vazosuna koyacak: masaya yürür, vazoyu iki eliyle kaldırır → kayar, çat | Vazoyu rafa ya da kapaklı dolaba (kapağı kapat). **Gizli:** plastik bardağı ver → çiçekleri bardağa koyar (istediği bir kap) | YENİ: Kaldır | 1 | değiştir · Bolum01 |
| 2 | Çocuk odası A · yatak sağda, kule arkada · T2 | Kediye parmak ucunda sokulur, çömelir, kuyruğa uzanır | Yumağı/fareyi kule tepesine → kedi tırmanır. **Gizli:** kilitli sandıktaki fareyi ver → kediyle fare oyunu (anahtar yastık altında) | YENİ: Hayvanı yönlendir | 2 | koru · Bolum03 |
| 3 | Mutfak A · sepet masada, örtü sağ duvardaki baharat rafında · T4 | Şeker sepetine koşar, kapar, devirir → şekerler mutfağa yağar | Raftaki kareli örtüyü sepetin üstüne bırak → sepet "kaybolur", çocuk şaşırır, küple oynar (göremediği şekere koşamaz). **Gizli:** çekmecedeki elmayı ver → şekeri unutup kemirir (istediği tatlı/meyve) | YENİ: Ört / gizle | 3 | yeni · `Yp03_Sepet` (eski Seviye05 "Kar Yağacak" yerine) |
| 4 | Salon B (L) · TV arka-sol, komodin sağ bölmenin dibinde · T3 | Abajuru şapka yapacak: komodine yürür, abajuru kaldırır, başına geçirir | Pili kumandaya tak, kumandaya dokun → çizgi filme koşar (çocuklar TV'ye koşar). Lambayı kaldırmak eksik: ayaklı lambaya döner. **Gizli:** kovayı ver ("şapkam bu!") | YENİ: Birleştir-çalıştır (pil + cihaz) | 3 | değiştir · Sv02 |
| 5 | Banyo A · lavabo sağ, küvet arka · T6 | Babanın köpüğüyle sakal: lavaboya yürür, kutuyu alır, sıkar → köpük her yer | **Aha:** paspas altındaki çubuğu baloncuk şişesine tak, şişeyi ver (köpük yerine güvenli köpük-baloncuk). Uzun yol: köpüğü aynalı dolaba → sabunu köpürtmeye döner → baloncuk. **Gizli:** hazır şişeye dokun (üfle), baloncuk kovalar | YENİ: Birleştir (iki parça → yeni eşya) | 4 | değiştir · Seviye06 (tabure adımı çıkar) |
| 6 | Koridor A (dar) · konsol önde, portmanto arkada · T5 | Annenin rujuyla duvara güneş: duvara yürür, kapağı açar, çizer | Defteri **ver** ya da sarı çerçeveye **as** → kâğıda çizer (duvar kurtulur). **3. yıldız:** rujla boya kalemini takas et (ruj da kurtulur). Kalem tek başına yetmez: kalemle de duvara çizer (mantık: sorun yüzey) | YENİ: Takas + yüzey ver | 3 | değiştir · Seviye04 + Sv06 (Sv06 ayrı seviye olarak kalkar) |
| 7 | Çocuk odası D (köşe) · yatak sol arkada, davul halının ortasında, kedi yanında · T4 | Bagetleri alır, davula çömelir, GÜM | Yatağın yastığını davulun üstüne → "pof pof", kedi uyur. Yumak tuzak (kedi uyanır). **Gizli:** müzik kutusunu kur (2 dokunuş) ve ver → ninni dinler (istediği müzik, sessizi) | YENİ: Zararsız kıl (sesi boğ) | 3 | değiştir · Sv04 (ayı gizlisi kalkar) |
| 8F | Salon B (L, bölmenin iki yanında iki priz) · T5 | Çatalla prize: prize yürür, çömelir, çatalı uzatır. Biri kapanınca öbürüne koşar | Minder altındaki anahtar → kilitli çekmece → kapakları önce gittiği prize, sonra öbürüne (sıra). Ters köşe: şalter (ev kararır). **Gizli:** tencereyi ver → çatalla "yemek yapar" (çatalın işi olur) | Koruma + sıra (final) | 5 | değiştir · Bolum02 (ayı ve kaşık gizlisi kalkar) |

### Bölüm 2 · Öğle Telaşı

| # | Oda + yerleşim | Plan | Çözüm · neden | Mekanik | Z | Kaynak |
|---|---|---|---|---|---|---|
| 9 | Bahçe A · çamur ön solda · T8 bahar | Temiz başlar; çamura koşup zıplayacak, sonra çamurlu ayakla halıya | 1) Musluk kolunu tak → fıskiye döner, çocuk çamuru unutup suya koşar (daha eğlenceli su). 2) Islak, eve koşar → paspası kapı önüne (ayak siler). **Gizli (2. adım):** havluyu ver | YENİ: Kaynağı aç / ortamı değiştir | 4 | değiştir · Seviye07 |
| 10 | Mutfak B (L tezgâh + orta ada) · T5 | Ocak düğmelerini çevirecek: ocağa yürür, uzanır, çevirir (tencere fokurdar, buhar) | **Aha:** kurmalı arabayı kur (3 dokunuş), yere koy, **ocaktan uzağa** çevir → çocuk arabayı kovalar. Ocağa doğru gönderirsen ocağın önünde yakalar, kaza. Alternatif: düğme kapağı (mıknatıslı çekmecede) | YENİ: Kurmalı araba (hareketli yem) | 4 | yeni (Mtf prefabları) |
| 11 | Banyo C (dar: küvet arka boyunca) · T6 sarı | Sabunu yere sürter, kayar | Radyoyu aç → müziğe koşar, dans eder. Uzun yol: sabun + şampuan yükseğe. **Gizli:** yün çorap ver (kuru kaydırak, istediği kayma) | YENİ: Sesle çek | 4 | değiştir · Sv10 (yerleşim) |
| 12 | Çocuk odası B (L: gardırop çıkıntısı) · T5 | Doğum günü hediyesini erken açacak: masaya yürür, kucaklar, kurdeleyi çeker | Hediyeyi **sakla**; çocuk sırayla arar (yatak altı → oyuncak sandığı → kule tepesi; balonda aradığı yer simgesi). Aklına gelmeyen yere sakla: kirli çamaşır sepeti ya da çocuk kilitli dolap. **Gizli:** boş ayakkabı kutusuna küp koyup ver → "hediye" açar | YENİ: Sakla-ara | 5 | yeni |
| 13 | Koridor B (L) · dış kapı aralık, kargo paketi paspasta · T3 | Kapıdan sokağa: kapıya yürür, kolu çeker, aralar | Mamayı kedi kabına koy, kabı kapının önüne sürükle → kedi gelir, yer; çocuk kediyi sevmeye çöker, anne kapıyı kapatır. **Gizli:** kargo paketini ver (merak ettiği şey) → oturup açar | YENİ: Hayvanı besle → yolu kessin | 5 | yeni (B4_KediKabi, B4_MamaPaketi) |
| 14 | Salon A (masa ortada, sandalyeler çevrede) · T2 | Sihirbaz örtü numarası: örtüyü kavrar, çeker | Önce şapkayı ver (sihir başlar) → **önce sen yap:** tepsiyi ve vazoyu kaldır → boş masada numara başarılı. **Gizli:** küpü ver → şapkaya koyar, "Tavşan oldu!" (oyunda seviye 17) | YENİ: Önce sen yap | 4 | koru · Sv18 (yerleşim değişir) |
| 15 | Banyo D (köşe klozet) · T6 | Ördeği sifonla "denize": klozete yürür, ördeği atar, sifona uzanır | Ara vanayı kapat → lavaboya döner → ana vanayı kapat. **Gizli:** baştan ana vana | Kaynağı kapat (remiks) | 5 | koru · Sv13 |
| 16F | Mutfak A (yeniden dizilmiş) · T1 | Kurabiye: kavanoza → tabureyi taşıyıp tırmanır → ocak | Kavanozu kaldır → tabureyi kaldır (görünür taşıma başlamadan) → düğme kapağı ya da kurmalı araba | Final: kaldır + aracı al + koruma/araba | 6 | değiştir · Bolum09 |

### Bölüm 3 · Misafir Geliyor

| # | Oda + yerleşim | Plan | Çözüm · neden | Mekanik | Z | Kaynak |
|---|---|---|---|---|---|---|
| 17 | Salon B (akvaryum L köşesinde) · T3 | Balıkları beslemeye: yemi alır, kapağa uzanır | Yemliği kapağa koy, çizelgedeki bugünün rengi olan bölmeyi aç. **Gizli:** akvaryum ışığını söndür → balıklar uyur (oyunda seviye 20) | YENİ: Gözlem / kod | 5 | koru · Bolum08 |
| 18 | Koridor A · T4 | Yalınayak dışarı: kapıya yürür | Duvardaki kedi resminden anla: kedili terlik onun → ver. Yanlış terlik "benim değil", fırlatır (ret) | Gözlem + ret (remiks) | 5 | değiştir · Sv21 (kilit gizlisi kalkar) |
| 19 | Mutfak C (dar galeri) · T5 | Balon "elma suyu" gösterir ama yeşil bulaşık deterjanına yürür | **Aha:** yanıltıcı balon. Buzdolabındaki gerçek elma suyunu ver (istediğinin güvenlisi) + açık temizlik dolabını kapat (yoksa "iksir"e döner) | YENİ: Yanıltıcı balon + takas | 6 | değiştir · Sv12 |
| 20 | Salon E (iki oda: salon + yemek köşesi) · T1 | Pastanın kremasına parmak: yemek köşesine yürür, uzanır | **Anne geliyor** (25 sn, ayak sesi + kapı): zaman kazan. Pastayı kapaklı dolaba sakla (çocuk arar = süre) ya da elmayı ver (acıkmış, oturup yer). Kurabiye vermek yanlış (iştahı artar) | YENİ: Anne geliyor sayacı | 5 | değiştir · Sv23 (Bonus → zamanlı) |
| 21 | Bahçe B (yan bahçe, dar şerit) · T8 yaz | Saksıları üst üste dizip denizlikteki kediye tırmanır (görünür) | Yumağı çime at → kedi iner. **Gizli:** pencereye dokun, kedi içeri | Hayvanı yönlendir (remiks) | 5 | koru · Sv27 |
| 22 | Koridor E (koridor + çocuk odası kapısı) · T3 | Pijamalı kaçak: dış kapıya | Anahtarı kilide tak → kilitteki anahtara yönelir → askıya as (sıra) | Kilit + sıra | 6 | değiştir · Sv19 (yumak gizlisi kalkar) |
| 23 | Banyo A · T6 | Bonus: tuvalet kâğıdıyla mumya müzesi | Biri yeter: radyo, baloncuk, ördek küvete (bildiğin üç oyalayıcı) | Bonus (remiks) | 3 | değiştir · Sv15 (havlu gizlisi kalkar) |
| 24F | Koridor B (L) · T5 | Zil çaldı: yalınayak, elinde ruj, kapıya | 1) Kedili terlik → 2) defteri as (rujla "Hoş geldiniz" kâğıda) → 3) interkoma dokun → misafirle konuşmaya koşar | Final: gözlem + yüzey + sesle çek | 7 | değiştir · Sv24 (anahtar adımları çıkar) |

### Bölüm 4 · Bahçe Günü

| # | Oda + yerleşim | Plan | Çözüm · neden | Mekanik | Z | Kaynak |
|---|---|---|---|---|---|---|
| 25 | Bahçe A · T8 bahar | Kürekle papatyaları kazacak | Brandaya dokun (kum açılır) → kovayı kuma koy → kale kurar (kazmanın güvenli yeri) | YENİ: Güvenli versiyonunu kur | 5 | koru · Sv26 (top gizlisi kalır) |
| 26 | Banyo C (dar) · T6 | Bonus: kediyi küvette yıkayacak | Biri yeter: kurmalı arabayı kediye gönder (kedi kovalar, kapıdan çıkar) ya da ördeği küvete at (ördekle oynar) | Bonus: araba + ördek (remiks) | 4 | değiştir · Sv31 |
| 27 | Bahçe C (ön bahçe, kapı sağda) · T8 yaz | Hortumla içeriyi sulayacak | Musluğa dokun → kolu sök → denizliğe sakla (sıra). Su açıkken kolu sökmek kaza | Kaynağı kapat + sıra (remiks) | 6 | değiştir · Sv28 (kova gizlisi kalkar) |
| 28 | Çocuk odası B (L) · T2 | Dolabın tepesinde sıkışmış uçurtma: kitaplığın raflarına basarak tırmanır (görünür) | **Aha:** topu rampaya bırak → yuvarlanır → domino kitaplar → son kitap uçurtmayı iter → süzülüp çocuğun önüne düşer, alır. Uçurtma sıkışık, elle çekilmez | YENİ: Zincirleme tepki | 6 | yeni |
| 29 | Bahçe B · T8 yaz | Kedi mamasını "balıklı kurabiye" sanıp yiyecek | Paketi kedinin kabına boşalt → kedi koşar, çocuk izler | Hayvanı besle (remiks) | 5 | değiştir · Sv29 (elma gizlisi kalkar) |
| 30 | Salon A (halı ortada) · T5 | Ters Gün: bahçede boyayla oynamış, mavi ayak izleri halıda; anne 20 sn'de geliyor | Yardım et: paspası/küçük halıyı izlerin üstüne çek, havluyu ver (ayağını siler, yeni iz bırakmaz). Anne gelince "ne güzel!" | YENİ: İzleri ört (Ters Gün + sayaç) | 5 | yeni (BahceSuyu çamur kodu boya izi olur) |
| 31 | Koridor A · T4 | Oyuncak sulama kabıyla ayakkabıları "büyüsünler" diye sular | Raftaki gerçek saksıyı yoluna koy → çiçeği sular. **Gizli:** kedinin boş su kabını koy, doldurur | Güvenli hedef koy (remiks) | 4 | koru · Sv20 |
| 32F | Bahçe C + hol (iki oda, kamera izler) · T8 yağmur | 1) Çarşafı pelerin yapacak → 2) çamurlu ayakla eve → 3) yağmurdaki kediyi kovalayıp çamura | Çarşafı sepete → paspası kapıya → yumağı hole at (kedi de çocuk da içeri) | Final + YENİ: iki oda takibi | 8 | değiştir · Sv32 (havlu gizlisi kalkar) |

### Bölüm 5 · Uyku Vakti (gece)

| # | Oda + yerleşim | Plan | Çözüm · neden | Mekanik | Z | Kaynak |
|---|---|---|---|---|---|---|
| 33 | Çocuk odası A · T7 | "Yer lav!": yataktan küp adalarına atlayacak | Üç küpü hasır sepete topla (ada kalmaz, esner) | Topla (kaldır remiksi) | 5 | değiştir · Sv33 (yastık ve ayı yolu kalkar) |
| 34 | Salon B · T7 | "Daha saat yedi!": TV'ye gider | Duvar saati durmuş (pili var): iki dokunuşla 9'a getir, çizelgedeki ay → esner. Tuzak: kumanda (çizgi film maratonu) | Gözlem tersi | 5 | değiştir · Sv38 (pil adımı kalkar) |
| 35 | Çocuk odası C (dar) · T7 karanlık | Karanlıktan korkuyor: parmak ucunda kapıya | **Karanlık:** yalnız gece lambasının çevresi görünür. Yastık altındaki feneri bul, yak, ver → sarılır. **Gizli:** ayıcık (korkuya arkadaş; Dünya 1'deki tek ayıcık çözümü) | YENİ: Karanlık + ışık konisi | 6 | değiştir · Sv34 (fener pilli başlar) |
| 36 | Mutfak B · T7 | Gece buzdolabından pastaya kaşık: yürür, kapağı açar, uzanır | Tezgâhtaki ılık süt bardağını ver → içer, esner, yatağa (açlığına uygun). Alternatif: mutfak ışığını söndür → "uyku vakti" der, gider | YENİ: Işık = uyku işareti | 5 | yeni (Mtf + IsikDugmesi) |
| 37 | Salon E (iki oda) · T7 | Kedi uyuyor; gıcırtılı oyuncaklarla oynayacak (ördek → tavuk) | Oyuncakları sessizce sandığa koy, kapağı kapat; atmak/düşürmek "VİİİK". **Gizli:** müzik kutusunu kur ve ver (sessiz oyuncak) | YENİ: Sessizlik | 6 | değiştir · Sv35 (ayı gizlisi → müzik kutusu) |
| 38 | Çocuk odası B (L) · T7 | Yatakta hop hop: lamba başucunda, altı sert | Lambayı kaldır → yastığı iniş yerine (sıra serbest, yastık önce erken) | Kaldır + yumuşat (remiks) | 6 | değiştir · Sv37 (ayı gizlisi kalkar) |
| 39 | Koridor B · T7 karanlık | Elektrik kesik, komşunun ziline gidiyor | Fenere pil tak, yak → sigorta kutusu görünür → şalteri kaldır | Işık konisi + kaynak | 7 | koru · Sv39 |
| 40F | Çocuk odası A · T7 | Üç plan: kurabiye → pencere → uyku firarı | Kurabiye kutusu kuleye → pencere kilidi → tek pil: fener mi saat mi | Final (hepsi) | 9 | koru · Bolum10 |

### 2.1 Oda dağılımı ve eşya sayımı

- **Oda dağılımı:** Salon 9 (A×3, B×4, E×2), Çocuk odası 8, Koridor 7, Bahçe 6, Mutfak 5, Banyo 5. Hiçbir oda arka arkaya gelmez. Aynı şekil+tema ikilisi tekrar etmez (gece temaları hariç).
- **Çözüm eşyası sayımı (finaller hariç):**
  - 2 kez çözüm olanlar: yumak (2, 21), kova (4, 25), baloncuk (5, 23), yastık (7, 38), müzik kutusu (7, 37), musluk kolu (9, 27), havlu (9, 30), paspas (9, 30), kurmalı araba (10, 26), radyo (11, 23), mama (13, 29), ördek (23, 26), fener (35, 39).
  - 1 kez çözüm olanlar: ayıcık (35), anahtar (22), elma (20), tabure (3).
- **Yedeğe alınanlar (Dünya 2 havuzu):**
  - Sv06: Ters Gün Resim, seviye 6'ya gömüldü.
  - Sv07: Bonus Trambolin.
  - Sv14: Ters Gün Kek. Tabure-yardım fikri olarak Dünya 2'de kullanılır.
  - Sv22: Akvaryum Gecesi.
  - Sv30: Ters Gün Çiçek.
  - Sv36: Ay Işığı.
  - Bu seviyelerin varlıkları silinmez.
- **Dünya 2'ye ertelenen fikirler:**
  - İkiz çocuklar.
  - Göz kaçır (bakış konisiyle sahte vazo takası).
  - Mevsimler (kar teması).
  - Köpek (yeni hayvan modeli).

---


---
## Bölümlerin ayrıntılı tanımı

## 3. İlk 10 seviye — ayrıntılı tasarım

Ortak notlar:
- Koordinatlar envanterdeki oda ölçülerine göredir: Salon ±2,5; Çocuk odası ±2; Mutfak ±2,25; Banyo ±1,5; Bahçe ±2,5. Duvar öğeleri yalnız sağ (+x) ve arka (+z) duvara konur.
- Ağır çekim her yerde 20 sn, `agirCekimMesafe` 2,5. Bunun dışındaki değer ayrıca yazılır.
- "Görünür eylem" adımları sistem 1'in (`Eylem` dizisi) kullanımını gösterir. Sistem bitmeden önceki geçici yol da yazılır.
- Her seviyede çocuğun ilgi etiketi (`istek`) verilir. Çocuk, verilen eşyada bu etiket yoksa eşyayı reddeder (sistem 2).

### 3a. İlk oturum ve zorluk eğrisi düzeltmeleri (2026-12-15, uygulandı)
Amaç: ilk oturumda oyuncuyu kaybetmemek. 1–10 arası öğretim bölgesidir: hata affedilir, yardım kendiliğinden gelir.
- **Sıra:** 5 ile 6 yer değiştirdi (önce Koridor "Duvar Değil, Kâğıt", sonra Banyo "Köpük Sakal"). Yıldızlar varlık adına bağlı, kayıt bozulmaz.
- **Seviye 1:** sürükleme öğreticisi (`BolumVerisi.ogretEsya/ogretYer`, `SurukleOgretici`): vazodan rafa sürükleyen el + "Vazoyu rafa sürükle". İlk sürüklemede kaybolur. O ana dek çocuk ağır çekim mesafesinde durup bekler, sayaç başlamaz. Yakından bak balonu S1'de yok, S2'de. Plastik bardak 1,9 kat ve canlı kırmızı.
- **Seviye 2:** yanlış yerler artık hemen kaza değil (`Gecis.bekler`): balon sallanır, oyuncak geri alınırsa kurtulur.
- **Seviye 3 (eski Kar Yağacak; Revize 6'da yerine örtülü şeker sepeti geldi):** tabure açıkta (sandalyelerden uzak), `agirCekimMesafe` 2,5, ilk balon tabure simgesi (yanıltıcı balon S19'un).
- **Seviye 4:** ayaklı lamba çıkmazı kalktı; masa lambası yukarı / kapalı dolaba = başarı (kendi bitiş yazısı). Pilsiz kumandaya dokununca pil kapağı sarı yanıp söner + ret sesi.
- **Seviye 5 (Koridor):** boya kalemleri yerde açıkta. Bedelli yol (kâğıda rujla çizim) bitişte "Annenin ruju harcandı, Temiz ev yıldızı gitti. Daha iyisi var!" + sönük yıldızda ruj rozeti (`Durum/Gecis.bedelEsya, bedelSimge`).
- **Seviye 6 (Banyo):** ışık düğmesi yolu kalktı; üfleme çubuğu paspasın altında değil, yerde açıkta. Gizli eşya ilk kez Seviye 8'de.
- **Seviye 8F:** sigorta kutusu kadrajın sol kenarında (göze batmasın; şalter yolu bedelli, ampul rozeti). Yanlış sıra hemen kaza değil: "prizAKos" durumu, çocuk kendi prizine koşar, ağır çekim yeniden başlar; o prize de kapak takılırsa başarı.
- **Seviye 10:** yerdeki arabanın önünde yön oku; Yakından bak'ta kurma anahtarı döner; çocuk ön ortada başlar (sepeti örtmez).
- **Takılma yardımı (1–10):** ilk kazada kaza panosunda bir kez "Bedava ipucu" düğmesi (ipucu hakkı düşmez, yıldız için ipucu sayılır). İkinci kazada ipucu yazısı kendiliğinden çıkar. Kazadan sonra Tekrar dene Temiz ev kaybını sıfırlar.

### Seviye 1 — Çiçekler Vazoya (Salon A · T1) · kaynak `Bolum01`
- **Aha:** "Vazoyu ondan uzaklaştır." Gizli yıldızın fikri ise "onun asıl isteği bir kap".
- **Yerleşim:**
  - Bolum01'deki gibi: Raf (2,35; 1,4; 0,5), Masa (0,9; 0; -0,6), Vazo masada, KapakliDolap (2,27; 0; -1,3) aci 90, Kanepe + minderler, Koltuk, Lamba, Tablo.
  - **Çıkanlar:** Televizyon, Pil, Kumanda. TV seviye 4'ün aha'sıdır; burada açık etmeyelim.
  - **Eklenen:** `PlastikBardak`, KapakliDolap'ın üstünde (0,95 m; çocuğun yetiştiği yer, ama dolap kapalıysa bardak üstte durur).
- **Başlangıç:** çocuk (0,05; 0; 1,05), aci 150, `cocukElinde = PapatyaDemeti`.
- **Durum "vazo":**
  - Hedef `vazo`, yaklaşma 0,5, varınca Kaza ("vazo"). İstek: `kap`, `cicek`.
  - Görünür adımlar: masaya yürür → `KollariUzat` → `AlIkiEl` ile vazoyu kaldırır → vazo kayar (`Firlat`). Mevcut kaza akışı yeterli.
- **Geçişler:**
  - Doğru: vazo → raf / yuksek / dolapKapali = Basari.
  - Yanlış: vazo → yer / alcak / kanepe / dolap = Kaza. Çocuk yetişir; kanepede trambolin.
  - **Gizli:** bardak → cocuk = Basari, `alir`. Çocuk papatyaları bardağa koyar, kıkırdar.
  - Küp ya da başka eşya → otomatik ret.
- **İpucu:** "Vazoyu duvardaki rafa kaldır."
- **Eksik varlıklar:**
  - `Esya/PlastikBardak`: Canak3B profil, 9 cm, büyütme 1,4; parlak plastik renk; kimlik `bardak`, etiket `kap`.
  - `Esya/PapatyaDemeti`: elde tutulan görsel, Tutamak'lı. B4 tarh çiçeklerinin modeli varsa ondan üretilir.

### Seviye 2 — Kedinin Kuyruğu (Çocuk odası A · T2) · kaynak `Bolum03`
- **Aha:** "Kediyi kaçır, oyuncağı onun gideceği yere koy."
- **Yerleşim:** Bolum03'ün aynısı. Yalnız tema T2 (duvarlar adaçayı) uygulanır.
- **Görünür adımlar:**
  - Çocuk `hizCarpani` 0,6 ile parmak ucunda yürür, kedinin dibinde çömelir (`Uzan`).
  - Kaza: kedi kabarır (`KediKabarir`).
  - Doğru çözümde kedi kuleye çıkar (`Kac`). Çocuk kulenin dibine gelir, yukarı bakar, `Saskin` → `Kikir`.
- **Geçişler:**
  - Değişmez: yumak / fare → kule = Basari.
  - Gizli: fare → cocuk, `alir`. Anahtar yastıkta, sandık kilidinde. İstek: `kedi`, `oyuncakHayvan`.
- **Eksik:** yok. Yalnız tema sistemi gerekir.

### Seviye 3 — Şeker Sepeti ve Örtü (Mutfak A · T4) · kaynak `Yp03_Sepet` (Revize 6; eski Seviye05 "Kar Yağacak" yerine)
- **Aha:** "Göremediği şekere koşamaz: sepeti ört." (Kullanıcı kararı 2026-12-15: makas/balon açılır penceresi başka seviyeye taşındı; bu seviyede örtüyle gizleme.)
- **Yerleşim:** MtfOrtakYerlesim (çekmeceli tezgâh). Balonsuz şeker sepeti (`YnSekerSepetiSade`) masada (-0,7; 0,725; -0,4). Kareli örtü (`YnOrtu`) sağ duvardaki baharat rafında, kavanozların yanında katlı (2,13; 1,47; 0,95; 90°) — mobil test 2 (2026-12-21): askıdaki örtü pencere resminin arkasında kalıp görünmüyordu. Duvar rafı tencere ve un paketiyle dolu (sepeti koyacak yer yok). Elma tezgâh çekmecesinde. Oyuncak küp (`kup1`) yerde (0,3; 0,09; -0,6).
- **Başlangıç:** çocuk sağ arkada (1,3; 0; 1,3), masaya bakar.
- **Durumlar:**
  1. **"sepet":** sepete yürür (yaklaşma 0,55; örtüyü taşımaya vakit kalsın). Ağır çekim 20 sn / 2,5 m. Varınca ya da süre dolunca kaza "sekerSacti": sepeti kapar, devirir, şekerler mutfağa yağar.
     - ortu → sepet = SonrakiDurum "sasirdi".
     - **Gizli:** elma → cocuk = Basari, `alir` ("Şekeri unuttu, elmayı kıtır kıtır kemiriyor!").
  2. **"sasirdi":** "Sepet nereye kayboldu? Neyse, küple oynar!" Küpe yürür → Basari ("Hop, sepet kayboldu! Şekerler örtünün altında güvende.").
- **İstek:** `tatli`, `meyve`.
- **İpucu:** "Raftaki örtüyü tut, sepetin üstüne bırak: göremediği şekere koşamaz!"

### Seviye 4 — Çizgi Film Saati (Salon B · T3) · kaynak `Sv02`
- **Aha:** "Pil + kumanda = TV; çocuk her şeyi bırakır."
- **Yerleşim (L):**
  - Bölme 1: (1,1; 0; 1,1)–(2,5; 0; 1,1). Bölme 2: (1,1; 0; 1,1)–(1,1; 0; 2,5). Arka-sağ çeyrek kiler olur; pencere kapanır, sorun değil.
  - Komodin + masa lambası bölmenin önünde (1,6; 0; 0,75), raf sağ duvarda (2,35; 1,4; -0,2).
  - TV arka duvarın sol yarısında (-0,6; 0; 2,27). Kanepe sol duvara dik (-2,0; 0; 0,4), aci 90.
  - Ayaklı lamba ön-sol köşede değil, TV'nin yanında (-1,6; 0; 2,15).
  - Masa ön-ortada, üstünde pil + kumanda. Kova kilerin kapısının önünde (0,9; 0; 1,4).
- **Durumlar:** Sv02 akışı aynen: lamba → (kaldırılırsa) ayakli → cizgifilm.
- **Görünür:** kazada abajuru başına geçirir. `Al(lamba)` tek el + başa taşıma pozu: AlTekEl + Tut klibi yeterli; abajur baş kemiğine bağlanır.
- **Gizli:** kova → cocuk (istek `sapka`, kova etiketi `sapka`, `kap`).
- **Ret:** küp ve minder. Sv02'deki küp kalır, ret alır.
- **Eksik:** Bölme prefabı (sistem 3a), tema.

### Seviye 6 — Köpük Sakal (Banyo A · T6) · kaynak `Seviye06` (2026-12-15'ten beri 6.; ışık yolu yok, çubuk açıkta — §3a)
- **Aha:** "Çubuk + şişe = baloncuk: köpük isteğine güvenli köpük."
- **Yerleşim:** Seviye06'nın banyosu. **Tabure çıkar.** Paspas (altında çubuk) lavabonun önünde. Baloncuk şişesi küvet kenarında (yerden 0,55 m, açıkta). Tıraş köpüğü lavabonun üstünde (`kopukYeri`).
- **Durumlar:**
  1. **"kopuk":**
     - Lavaboya yürür, köpüğü alır (`AlTekEl`), sıkar (kaza: `KopukPatlamasi`).
     - Geçişler:
       - baloncuk (birleşmiş) → cocuk = Basari, `alir`.
       - Dokunuldu baloncuk "ufuruldu" = Basari, **gizli**. Baloncuklar uçar, çocuk kovalar.
       - kopuk → aynaIci / banyoRafi / yuksek = SonrakiDurum "sabun".
       - Işık düğmesi kapali = Basari, `karartir`.
  2. **"sabun"** ("Köpük yok mu? Sabunu köpürtecek!"):
     - Lavaboya döner, sabunu alır, ellerini köpürtür. Kaza: lavabo taşar, köpük.
     - Geçişler: baloncuk → cocuk = Basari; sabun → yuksek / banyoRafi = Basari.
- **Ret:** ördek, rulo.
- **İpucu (2 adım):** çubuğu şişeye tak → şişeyi çocuğa ver.
- **Eksik:** yok. Seviye06'dan tabure durumu silinir.

### Seviye 5 — Duvar Değil, Kâğıt (Koridor A · T5) · kaynak `Seviye04` + `Sv06` (2026-12-15'ten beri 5.; kalemler yerde — §3a)
- **Aha:** "Sorun ruj değil, duvar: ona kâğıt ver."
- **Yerleşim:** Seviye04 koridoru. Resim defteri **açıkta**, konsolun üstünde. Boya kalemleri sırt çantasında (portmanto). Yanlış hediyeler kalır: topuklu, el çantası, ev anahtarı.
- **Başlangıç:** `cocukElinde = KrdRuj`.
- **Durumlar:**
  1. **"duvar":**
     - Duvara yürür, ruj kapağını açar, uzanır, çizer (`Karalama`).
     - Geçişler:
       - defter → cizimYeri = SonrakiDurum "kagit".
       - defter → cocuk = SonrakiDurum "kagit". Çocuk defteri alır, yere açar.
       - boyaKalemi → cocuk = SonrakiDurum "kalemVar" (takas, ruj yere düşer).
  2. **"kalemVar":** kalemle yine duvara gider. Defteri verince → "resim" (Basari, 3 yıldız yolu).
  3. **"kagit":**
     - Kâğıda rujla çizer → Basari. Ama `Bedel`: ruj harcandı, Temiz ev yıldızı gider.
     - Bu sürede kalem verilirse → takas, bedelsiz "resim".
- **Neden mantıklı:** Kalem tek başına yetmez, çünkü çocuk kalemle de duvara çizer. Asıl ihtiyaç yüzeydir. Üçüncü yıldız ise annenin rujunu da kurtarmaktır.
- **İpucu:** "Defteri çocuğa ver ya da sarı çerçeveye as."
- **Eksik:** `Gecis.bedel` bayrağı (S). `karartir` genelleştirilir: "yarı doğru çözüm, Temiz ev gider".
- **Liste değişikliği:** Sv06 listeden çıkar.

### Seviye 7 — Uykucu Kedi (Çocuk odası D · T4) · kaynak `Sv04`
- **Aha:** "Davulu kaldıramazsın, sesini boğarsın."
- **Yerleşim (köşe):**
  - Yatak sol-arka köşede (-1,3; 0; 1,3), aci 90. Kedi kulesi sağ-arka köşede. Halı 45° döndürülmüş, ortada.
  - Davul halının ortasında, kedi davulun sağında uyuyor.
  - Komodin + yumak (tuzak) ön sağda. Müzik kutusu kulenin alt katında (0,72 m).
- **Görünür adımlar:**
  - Yerdeki bagetleri alır (`AlTekEl`; bagetler ayrı küçük eşya olur, süs değil). Davulun önünde çömelir, vurur.
  - "pofpof" durumunda: aynı hareket, boğuk ses.
- **Geçişler:**
  - Sv04 aynen: yastık → davulUstu; küp yanlış; yumak tuzak.
  - **Ayı çıkar.**
  - Gizli: Dokunuldu muzikKutusu "kuruldu" (2 dokunuş) **ve** muzikKutusu → cocuk / yer (çocuğun yanında) = Basari, `alir`. Çocuk kutuyu dinler, sallanır.
  - İstek: `muzik`.
- **Eksik:** `Oyuncak/MuzikKutusu`. Model (tahta kutu, kurma kolu, kapak açılınca dönen balerin yerine dönen ay) ve bileşen (B2_Radyo'nun kısık ve kısa sürümü: 2 dokunuşla kurulur, 12 sn ninni, 3B ses). Zorluk S–M.

### Seviye 8F — İki Priz (Salon B · T5) · kaynak `Bolum02`
- **Aha:** "Önce onun gittiği priz; yoksa öbürüne koşar."
- **Yerleşim (L):**
  - Seviye 4'ten farklı olarak tek, kısa bölme arka duvardan öne uzanır: (0,3; 0; 2,5)–(0,3; 0; 1,2). Salon sağ ve sol iki "cep"e ayrılır (L'nin ters hali). Böylece arka duvar iki girintiye bölünür.
  - prizA sağ duvarda (2,47; 0,3; 0,4). prizB bölmenin **sol yüzünde**, sol cepte. Çocuk bölmenin ucundan dolanır, kamera döner.
  - Kanepe sağ duvara dik. Çekmeceli dolap arka duvarda.
- **Durumlar:** Bolum02 aynen (anahtar → kilit → kapak1|kapak2 → prizA → prizB). Ters köşe: şalter `karartir`.
- **Gizli:**
  - **Ayı ve kaşık çıkar.**
  - Mutfak tenceresi (MtfTencere) kanepenin yanındaki oyuncak sepetinde.
  - tencere → cocuk = Basari, `alir`. Çocuk tencereyi yere koyar, çatalla "yemek yapar".
  - İstek: `catal-oyunu` (tencere etiketi).
- **Eksik:** Bölme. Oyuncak sepeti (B5_OyuncakSepeti) var.

### Seviye 9 — Çamur mu, Fıskiye mi? (Bahçe A · T8 bahar) · kaynak `Seviye07`
- **Aha:** "Ona daha eğlenceli bir su ver."
- **Yerleşim:** Seviye07 bahçesi. Musluk kolu çamaşır sepetinin içinde (havlunun altında). Paspas bankın üstünde. Çamur birikintisi `BhcCamurYeri`.
- **Başlangıç:** çocuk **temiz** başlar. Gerekiyor: `BahceSuyu.camurluBasla = false` (S).
- **Durumlar:**
  1. **"camur":**
     - Birikintiye koşar, zıplar (`Zipla` + çamur sıçraması parçacığı). Kaza: çamura bular, eve koşar, halıya.
     - Geçişler: musluk "acik" → SonrakiDurum "fiskiye"; kapı kapali → yanlış (çocuk açar).
  2. **"fiskiye":** çocuk fıskiyeye koşar, 3,2 sn oynar (mevcut BahceSuyu). Sonra "islak".
  3. **"islak":**
     - Damlayarak eve koşar.
     - Geçişler: paspas → kapiOnu = Basari; havlu → cocuk = Basari, **gizli**, `alir`.
- **Ret:** kova, top.
- **Eksik:** `camurluBasla` bayrağı. Çamura zıplayınca `Camurla()` çağrısı (kazada).

### Seviye 10 — Kurmalı Araba (Mutfak B · T5) · kaynak yeni
- **Aha:** "Arabayı kur ve **ocaktan uzağa** çevir: çocuk peşinden gider."
- **Yerleşim (L tezgâh + ada):**
  - MtfOrtakYerlesim, ama masa yerine orta ada kullanılır: alçak tezgâh 0,9 m, MtfTezgahCekmeceli (0,2; 0; 0,2), aci 0.
  - Ocak arka duvarda. MtfTezgahKilitli sağ duvarda, mıknatıslı kilitli; içinde düğme kapağı. Mıknatıs buzdolabı kapağında (1,2 m).
  - Oyuncak sepeti sol önde; içinde kurmalı araba ve iki küp (küpler ret).
- **Başlangıç:** çocuk sol önde (-1,5; 0; -1,5), ocağa bakar.
- **Durumlar:**
  1. **"ocak":**
     - Ocağa yürür (0,85 hız), düğmelere uzanır (`Uzan`).
     - Kaza: "çık çık çık" çakmak sesi, tencere fokurdar, buhar. Ateş yok, komik ıslık.
     - Geçişler:
       - Dokunuldu araba "gitti" + araba yönü ocaktan uzak → SonrakiDurum "kovala". Araba bileşeni hedef noktayı yayınlar.
       - Araba ocağa doğru → "kovala-ocak": çocuk arabayı ocağın önünde yakalar, yine düğmeye bakar. Kaza, `hemen = false`.
       - dugmeKapagi → ocakDugmesi = Basari (alternatif, uzun yol).
  2. **"kovala":**
     - Çocuk koşar (`kosar`), araba durunca çömelir, alır (`Al`), kıkırdar → Basari.
     - Araba duvara çarparsa döner (sistem 5). Çocuk arabanın gittiği yere gider.
- **Ret:** küp, kaşık.
- **Gizli:** yok. Seviye yeni mekaniği öğretir; 3. yıldız temiz ev + ipucusuz.
- **İpucu (2 adım):** "Sepetteki arabaya üç kez dokun: kurulsun." → "Arabayı yere koy, burnunu ocaktan uzağa çevir."
- **Eksik:**
  - `Oyuncak/KurmaliAraba` modeli: tahta/teneke, 14 cm, büyütme 1,4, kırmızı.
  - `KurmaliAraba` bileşeni (sistem 5).
  - Orta ada için MtfTezgahCekmeceli yeterli; yeni model gerekmez.


## 3b. Seviye 11–18 — ayrıntılı tasarım (uygulandı)

### Seviye 11 — Dans Pisti (Banyo C · T6) · kaynak `Sv10`
- **Aha:** "Radyoyu aç: müzik çalınca sabunu unutur, dansa kalkar."
- **Yerleşim:**
  - Kamera sol önde (-0,62; 2,4; -1,35).
  - Bölme x = -0,8, z -1,5…0,1: klozet köşesini ayırır.
  - Küvet arka duvar boyunca (0,55; 0; 1,12), aci -90.
  - Lavabo ve aynalı dolap sağ duvarda.
  - Klozet sol arkada, radyo üstünde.
  - Banyo rafı sağ duvarda, 1,55 m.
  - Sepet sol önde, paspas küvet önünde.
- **Başlangıç:** çocuk sağ önde (0,45; 0; -0,95), lavaboya bakar.
- **Durumlar:**
  1. **"sabun":** lavaboya yürür, sabunu alır (`Kaza.alip`), yere sürter → kaydırak kazası.
     - Radyo açılırsa → "dans".
  2. **"dans":** radyoya koşar, `varisHareketi = "Dans"` (heyecan, alkış, zıplama, iki dönüş; 3,1 sn) → Basari.
- **Uzun yol:** sabun ve şampuan yükseğe.
- **Gizli:** yün çorap ver.
- **Ret:** ördek, havlu.

### Seviye 12 — Saklambaç Hediyesi (Çocuk odası B · T5) · kaynak yeni `Yn12_Hediye`
- **Aha:** "Hediyeyi çocuğun aklına gelmeyen yere sakla: sırayla arar, bulamazsa vazgeçer."
- **Yerleşim:**
  - L oda: bölmeler (0,8; 0; 0,8)–(2; 0; 0,8) ve (0,8; 0; 0,8)–(0,8; 0; 2) gardırop çıkıntısını oluşturur.
  - Yatak sol duvarda.
  - Masa arkada, üstünde hediye ve masa lambası.
  - Çamaşır sepeti bölmenin dibinde.
  - Kedi kulesi sağ arkada.
  - Kapaklı dolap + raf sağ duvarda.
  - Oval halı ortada, oyuncak sepeti (içinde küp) üstünde.
  - Boş ayakkabı kutusu sol önde, tabure sol önde.
- **Başlangıç:** çocuk sağ önde (0,85; 0; -1,35).
- **Durumlar:**
  1. **"hediye":** masaya yürür. Ağır çekim 20 sn / 2,5 m. Varınca kurdeleyi çeker → "acti" kazası.
     - Kazada kapak uçar, konfeti, içinden tren çıkar (`PaketAcilir`).
     - Hediye herhangi bir yere konulursa → "ara".
     - Hediyeyi çocuğa vermek → "verdin" kazası (hemen açar).
     - **Gizli:** küp boş kutuya konur → kapak kapanır, kurdele çıkar (`KutuDoldur`, kimlik `sahteHediye`). Sahte hediyeyi ver → açar, küp çıkar, güler.
  2. **"ara":** "Hediye kayboldu" der, düşünür. Sırayla üç yere bakar, balonda yer simgesi:
     - yatak kenarı (Ara, 1,05 m)
     - oyuncak sepeti (Ara, 0,5 m)
     - kule altı (Uzan, 0,5 m)
     - Hediye bu yerlerden birindeyse bulur: "buldu" kazası. Kule tepesindeyse tabureyi taşır, tırmanır, açar: "kule" kazası.
     - Çamaşır sepeti ya da kapalı dolap (`saklanma`) aranmaz.
     - Başka yerde ama görünürse etrafa bakarken görür → "buldu".
     - Bulamazsa somurtur → Basari ("saklandı" yazısı).
- **Ret:** küp, ayı.

### Seviye 13 — Kapıdaki Kedi (Koridor B · T3) · kaynak yeni `Yn13_Kapi`
- **Aha:** "Kediyi kapının önünde besle: çocuk kediyi sevmeye çöker, anne kapıyı kapatır."
- **Yerleşim:**
  - `B3Koridor`; bölmeler (0,5; 0; -2,8)–(0,5; 0; -0,8) ve (0,5; 0; -0,8)–(1,2; 0; -0,8) ile L.
  - Dış kapı **aralık** (`odaDurumu = "kapiAralik"`, `KapiKanadi` dışa açılır). Dışarıda loş merdiven sahanlığı.
  - Ayakkabılık sağda; üstünde mama paketi ve anahtar.
  - Portmanto sağ duvarda.
  - Kedi sol önde oturur, kedi kabı yanında.
  - Kapı önü yuvası paspasın önünde. Kargo paketi kapının yanında.
- **Başlangıç:** çocuk dipte (-0,35; 0; -2,1).
- **Durumlar:**
  1. **"kapi":** kapıya yürür, kapı ardına kadar açılır, sokağa çıkar → "sokak" kazası.
     - Mama kaba konursa: mama dökülür, boş paket yere iner, kedi kaba gider, yer (`KediKabi.Doldur`, `Hayvan.YemeGit`).
     - Kap kapı önü yuvasında ve kedi yiyorsa → `Dokunuldu kediKabi yolKesti` → "sev".
     - **Gizli:** kargo paketini ver → oturup açar.
     - Ret / kaza: anahtarı vermek (kapıyı açar), mamayı vermek (paketi yırtar).
  2. **"sev":** kediye yürür, `varisHareketi = "Sev"` (çömelir, okşar, mırıltı) → Basari. Anne kapıyı kapatır.
- **İpucu (2 adım):** "Mamayı kedinin kabına koy." → "Kabı kapının önüne sürükle."

### Seviye 14 — Örtü Numarası (Salon A · T2) · kaynak `Sv18`
- **Yerleşim:** örtülü masa ortada, tepsi ve vazo üstünde; iki sandalye çevrede; kanepe sol duvarda.
- **İstek:** `sapka`, `sihir`. Sihirbaz şapkası artık 1. adım (çocuğa ver → "sihir"). **Gizli (Revize 6):** küp → cocuk: şapkaya koyar, "Tavşan oldu!", örtü numarası yarına kalır. Oyunda seviye 17.
- **Çözüm:** önce tepsiyi ve vazoyu kaldır → boş masada numara başarılı.

### Seviye 15 — Ördek Denize (Banyo D · T6) · kaynak `Sv13`
- **Yerleşim:** klozet sağ arka köşede 45°. Küvet sol arkada. Lavabo ve ayna sağ duvarda. Ara vana klozetin yanında, ana vana lavabo altında. Tabure önde.
- **Çözüm:** ara vana → çocuk lavaboya döner → ana vana.
- **Gizli:** baştan ana vana.
- **Ret:** sabun.

### Seviye 16F — Kurabiye Operasyonu (Mutfak A yeniden · T1) · kaynak `Bolum09`
- **Yerleşim:**
  - Buzdolabı, kapaklı dolap + duvar rafı, ocak arka duvarda.
  - Kilitli tezgâh sağda.
  - Masa sağ önde, kavanoz üstünde; iki sandalye.
  - Tabure ocak önünde.
  - Oyuncak sepeti sol önde, içinde kurmalı araba ve küp.
- **Durumlar:** kavanoz → tabure → ocak (eski zincir).
  - Ocakta araba ocaktan uzağa giderse → "kovala" (arabayı alır, Basari).
  - Araba ocağa giderse → "arabaOcak" kazası.

### Seviye 17 — Akvaryum Çizelgesi (Salon B · T3) · kaynak `Bolum08`
- **Yerleşim:**
  - Akvaryum sol arka girintide, bölmeler arasında; çizelge bölmede.
  - Saksı girintinin ağzında.
  - Kanepe arka duvarda (minderleriyle); tablo pencerenin solunda; lamba sağ köşede.
  - Orta masa, küpler, ayı.
  - Dolap ve yemlik sağ duvarda.
- **İstek:** `balik`.
- **Gizli (Revize 6):** akvaryum ışığını söndür (`Dokunuldu akvaryumIsigi kapali`) → balıklar uyur; ışık yeniden yanarsa çocuk yeme döner. Oyunda seviye 20.

### Seviye 18 — Kimin Terliği? (Koridor A · T4) · kaynak `Sv21`
- **Yerleşim:** konsol + kaktüs. Kedili terlik konsol çekmecesinde. Ördekli terlik koridorda, babanınki paspasta. Topuklu ayakkabı kutusunda. Kedi resmi duvarda.
- **Kilit/anahtar gizlisi kaldırıldı.** Tek konu terlikler.
- Ördekli terliğin geçişi ve isteği yok → ret.
- Kazalarda dış kapı ardına kadar açılır (`tetik = "kapiKanadi"`).

### 3b.1 Bu seviyelerle gelen ortak sistemler
- **Sakla-ara (sistem 7):** `Durum.arama[]` (`AramaAdim`: yer, simge, hareket, yarıçap, yaklaşma), `aranan`, `saklanma[]`, `bulunca`, `buluncaYuksek`.
  - Eşya şu durumlarda gizli sayılır: etkin değil, kırık, elde, kilitli, ya da son yeri `saklanma`da.
  - Arama bitince eşya görünürse bulunur. Görünmezse çocuk somurtur, seviye `bitis` yazısıyla başarılır.
- **Hayvanı besle → yol kes (sistem 9):**
  - `Hayvan.YemeGit/YemeyiBirak/Yiyor`.
  - `KediKabi` (sürüklenir kap, mama yuvası): kap belli yuvadayken kedi yiyorsa `Dokunuldu <kap> yolKesti` yayınlar.
  - `KaliciDurum`a "doldu" ve "yolKesti" eklendi.
- **Varış hareketi:** `Durum.varisHareketi` + `Cocuk.Eylem(ad, bak)`:
  - Dans: heyecan → alkış + zıplama → sevinç.
  - Sev / Ara: Egil klibinden yarım çömelme.
  - Uzan.
  - Ayrıca `Cocuk.Hareket(ad)`.
- **`Kaza.tetik`:** kaza anında bir nesnenin `IVarisTepkisi.CocukVardi()` çağrılır (kapı açılır, paket açılır).
- **`KapiKanadi`:** dış kapı menteşeli kanat: "kapiAralik" başlangıcı, varışta ardına kadar açılma (gıcırtı), Basari'da annenin kapatması (çarpma). `S04KoridorKur` dış kapı boşluğu ve sahanlığı kurar.
- **`PaketAcilir`:** kurdele gizlenir, kapak uçar, kâğıt parçaları, içerik görünür.
- **`KutuDoldur`:** yuvaya konan küp kutuya girer, kapak kapanır, kurdele çıkar, kimlik değişir.

## 3c. Seviye 19–26 (Bölüm 3 ve Bölüm 4 başı) — ayrıntılı tasarım (uygulandı)

Ortak: ağır çekim 20 sn / 2,5 m (başka değer ayrıca yazılır). Bölüm 3'ün sırası 17–24; 25–26 Bölüm 4'ün ilk iki seviyesidir.
Seviyeler eski varlık adlarını korur (yıldızlar ada bağlı): `Sv12, Sv23, Sv27, Sv19, Sv15, Sv24, Sv26, Sv31`. Liste değişmez (40).

### Seviye 19 — Elma Suyu Değil! (Mutfak C · dar galeri · T5) · kaynak `Sv12`
- **Aha:** "Balon yalan söylüyor: çocuk yeşil şişeyi elma suyu sanıyor. Ona gerçeğini ver."
- **Yerleşim (C, galeri):**
  - Bölme x = −0,25 boyunca: sol şerit kapanır, oda 2,5 × 4,5 galeri olur (portre ekrana uygun). Kamera önde (−0,05; 2,45; −2,1), galerinin boyunca bakar.
  - Bölmeye dayalı, önleri sağa dönük: buzdolabı (üstünde **elma suyu kutusu**, `buzdolabi1`), ocak, **açık temizlik dolabı** (içinde toz deterjan; üstünde tencere).
  - Yeşil bulaşık deterjanı arka tezgâhta, lavabonun solunda. Sağ duvarda çekmeceli tezgâh. Masa, sandalyeler ve duvar rafı çıkar.
- **Başlangıç:** çocuk önde (1,25; 0; −1,6), tezgâha bakar.
- **Durumlar:**
  1. **"deterjan"** (yeni sistem 14, yanıltıcı balon): balonda **elma suyu** simgesi (`Durum.sanilan`). Çocuk şişeye sokulur.
     Ağır çekim başlayınca balon titrer, simge **deterjana** döner (çocuk da oyuncu da yanlışı o an görür).
     - elma suyu → çocuk = takas: kutuyu gidip alır → "iksir".
     - deterjan → buzdolabı üstü / raf / yüksek / temizlik dolabı (kapalı) → "iksir" (uzun yol).
     - Yanlış: deterjan alçağa ya da çocuğa; toz deterjan alçağa ya da çocuğa.
  2. **"iksir"** ("Elma suyu elinde ama temizlik dolabı açık: iksir yapacak!"): dolaba yürür.
     - Temizlik dolabını kapat = Basari. Kapak önceden kapandıysa adım hemen başarıyla biter (plan kartı açılmaz).
     - **Gizli:** tencereyi ver → "iksir kazanı" (alır).
     - Yetişirse kaza "iksir".
- **İstek:** `icecek`. Etiketler: elma suyu `icecek`.
- **İpucu:** 1) "Buzdolabının üstündeki gerçek elma suyunu ona ver." 2) "Temizlik dolabının kapağını kapat."
- **Yeni varlık:** `Esya/MeyveSuyuKutusu` (8 × 5 × 13 cm karton kutu, büyütme 1,4; açık yeşil, kırmızı elma resmi, kâğıt pipet). Kimlik `meyveSuyu`.
- **Sapma:** buzdolabının kapağı açılmadığı için elma suyu buzdolabının **üstündedir** (annenin sakladığı yer).

### Seviye 20 — Anne Geliyor! (Salon E · iki oda · T1) · kaynak `Sv23` (Bonus → normal, zamanlı)
- **Aha:** "Annenin gelmesine 25 saniye var: pastayı koruma, **zaman kazan**."
- **Yerleşim (E):**
  - Bölme z = 0,55, iki parça: x −2,5…−0,45 ve 0,55…2,5. Aradaki 1 m kapı aralığı salonu (önde) yemek köşesinden (arkada) ayırır.
  - Yemek köşesi: masa (0,9; 0; 1,5), üstünde pasta (`kek`); iki sandalye; tablo arka duvarda.
  - Salon: kanepe sol duvara dik (minderli), koltuk sağ önde (minderli), kapaklı dolap sağ duvarda; dolabın üstünde elma ve kurabiye.
  - Oyuncak sepeti halının üstünde. Yüksek raf yok (kolay "yükseğe koy" çözümü yok).
- **Anne sayacı (yeni sistem 8):** `BolumVerisi.anneSure = 25`, `anneYeri` salon kapısı.
  - Ekranda kamera rozetinin altında "Anne geliyor: 25" sayacı; son 5 saniye tık sesi.
  - Süre bitince kapıda ayak sesleri ve kapı sesi duyulur. Kaza yoksa Basari (o anki durumun `bitis` yazısıyla).
- **Durumlar:**
  1. **"pasta":** yemek köşesine sinsi yürür. Ağır çekim **14 sn** (anneden önce yetişsin), varınca kaza "krema".
     - Pasta herhangi bir yere kondu → "ara".
     - elma → çocuk = takas → "elma".
     - Yanlış: kurabiye → çocuk (iştahı açılır, pastaya koşar), pasta → çocuk.
  2. **"ara"** (sakla-ara): kanepe → oyuncak sepeti → koltuk.
     - Kapaklı dolabın içi (kapalı) aklına gelmez: bulamazsa somurtup bekler, anne gelince Basari ("Aradı, bulamadı…").
     - Görünür yerdeyse bulur: kaza "buldu".
  3. **"elma":** elmayı alıp kanepeye gider, sevinçle bekler (`varisHareketi` artık Bekle varışında da oynar). Anne gelince Basari.
- **İstek:** `yiyecek` (elma, kurabiye etiketi).
- **Gizli:** yok (ipucusuz + temiz = 3 yıldız). Seviye artık Bonus değil.

### Seviye 21 — Denizlikteki Kedi (Bahçe B · yan bahçe, dar şerit) · kaynak `Sv27` (koru)
- **Yerleşim (dar):**
  - Bölme x = −0,7 boyunca (komşu evin duvarı). Bahçe 3,2 m'lik şerit olur. Kamera şeridin ön-solunda (−0,5; 2,5; −2,3).
  - Pencere + denizlikte kedi, tarh, büyük saksı kulesi, bank (yumak), kum havuzu (kova), çamaşır ipi şeritte kalır.
  - **Eklenen:** ters çevrilmiş büyük boş saksı (`Esya/BosSaksi`, taşınır, kimlik `bosSaksi`), kulenin önünde.
- **Görünür eylem:** çocuk saksıya yürür. Yetişirse saksıyı kucaklar, pencerenin altına taşır, bırakır, üstüne tırmanır, kediye uzanır → kaza (`Kaza.tasi`).
- **Geçişler:** Sv27 aynen (yumak yere/çime/kuma/tarha → kedi iner; gizli: pencereye dokun).
- **Yeni varlık:** `Esya/BosSaksi` (kiremit toprak saksı, 34 cm, ters; üstü düz basamak).
- **Sapma:** bahçede renk teması (T8) yok; bahçe kendi renginde.

### Seviye 22 — Pijamalı Kaçak (Koridor E · koridor + çocuk odası kapısı · T3) · kaynak `Sv19`
- **Yerleşim (E):**
  - Önde (kamera tarafında) çocuğun köşesi: oyuncak sepeti, tabure. Çocuk oradan koridor boyunca kapıya koşar.
  - *Sapma:* planlanan bölme (z = −1,4, kapı aralıklı) kaldırıldı: kameraya çok yakındı, saydamlaşınca ekranın yarısını örtüyordu.
  - Koridor: konsol (anahtar), kapı kilidi, anahtar askısı sağ duvarda, portmanto. Kedi resmi duvarda.
  - **Kedi ve yumak çıkar** (yumak gizlisi kalktı).
- **Başlangıç:** çocuk odada (−0,3; 0; −2,2).
- **Durumlar:** Sv19 aynen. Anahtarı kilide tak → kilitteki anahtara yönelir → askıya as (sıra).
  - Kaçış kazalarında dış kapı ardına kadar açılır (`tetik = "kapiKanadi"`).

### Seviye 23 — Mumya Müzesi (Banyo A · T6, Bonus) · kaynak `Sv15`
- **Yerleşim:** Sv15 banyosu, tema T6. Çamaşır sepeti odanın ortasında, kameraya yakın (içinde ördek), baloncuk şişesi rafta, çubuk paspasın yanında, radyo lavaboda.
- **Değişen:** havlu gizlisi kalkar. Üç oyalayıcı (radyo, baloncuk, ördek küvete) aynen; biri yeter.
- **Açık hata:** `Etkilesimli.Bul("rulo")` boş dönüyordu.
  - Neden: ikinci ve üçüncü rulo prefabdan "rulo" kimliğiyle doğup kaydı ezer, sonra "rulo2/rulo3"e çevrilirken kaydı siler.
  - Düzeltme: yerleşim bitince boş kalan kimlikler yeniden kaydedilir (`Etkilesimli.KayitOnar`).

### Seviye 24F — Hoş Geldiniz! (Koridor B · L · T5) · kaynak `Sv24`
- **Yerleşim (L):**
  - Sağ ön köşe iki bölmeyle kapalı: (0,5; −2,8)–(0,5; −0,8) ve (0,5; −0,8)–(1,2; −0,8).
  - Konsol sağ duvarda: üst çekmecede kedili terlik, alt çekmecede defter, üstünde el çantası.
  - İnterkom kapının sağında, zil kapının solunda. Yanlış terlikler koridorda.
  - Kilit, anahtar, askı **çıkar**.
- **Durumlar:**
  1. "terlik": kedili terliği ver.
  2. "duvar": defteri duvara as → rujla "Hoş geldiniz" kâğıda.
  3. "kapi": kapıya koşar. İnterkoma dokun → "interkom": koşar, misafirle konuşur (`varisHareketi = "Heyecan"`) → Basari.
     - Yetişirse kapıyı ardına kadar açar (kaza, `tetik = kapiKanadi`).
- **İpucu (3. adım):** "Kapının yanındaki interkoma bas: misafirle oradan konuşsun."

### Seviye 25 — Kum Kalesi (Bahçe A · bahar) · kaynak `Sv26` (koru)
- Sv26 aynen (branda → kova kuma; gizli plaj topu).
- **Görünür:** kalede çocuk kumun başına çömelir, kazar (`varisHareketi = "Ara"`), sonra başarı.

### Seviye 26 — Islak Kedi (Banyo C · dar · T6, Bonus) · kaynak `Sv31`
- **Yerleşim (C):**
  - Bölme x = 0,75, z −1,5…−0,35: sağ ön köşe (çamaşır dolabı çıkıntısı) kapanır.
  - Küvet arka duvar boyunca. Lavabo + aynalı dolap sol duvarda. Klozet sol önde. Banyo rafı arka duvarda.
  - Kedi ortada oturur. Oyuncak sepeti solda (içinde kurmalı araba). Lastik ördek rafta. Yumak sepetin yanında (tuzak). Sabun lavaboda.
- **Durumlar:**
  1. **"kedi":** sinsi yürür (0,6), ağır çekim 20 sn / 1,2 m.
     - Arabayı kur ve sür (`Dokunuldu araba gitti`) → "kovala": kedi arabanın durağına koşar, çocuk peşlerinden koşar, alkışlar → Basari.
     - Ördek → küvet → "ordek" (oynamaya koşar). Ördek → çocuk = Basari (alır).
     - Yanlış: yumak yere/sepete/küvete/çocuğa (kedi yumağa koşar, çocuk yakalar), sabun → çocuk.
- **Yeni küçük sistem:** `Durum.hayvanKovalar`: durumun hayvanı hedefe kaçmaz, **kovalar** (kabarmadan, oynayarak).
- **Kalkanlar:** baloncuk gizlisi ve "yumağı ver" yolu (bu eşyalar Dünya 1'de iki kez çözüm oldu).
- **Sapma:** kedi kapıdan çıkmaz; arabanın durduğu yere koşup onunla oynar.

## 3d. Seviye 27–34 (Bölüm 4 sonu ve Bölüm 5 başı) — ayrıntılı tasarım

Ortak: ağır çekim 20 sn / 2,5 m (başka değer ayrıca yazılır). Bölüm 4'ün sırası 25–32 (32F final); 33–34 Bölüm 5'in (gece) ilk iki seviyesi.
Varlık adları: yerinde kalan seviyeler eski adını korur (`Sv28, Sv29, Sv20, Sv32, Sv33, Sv38`). Yeni yuvalar yeni ad alır: 28 `Yn28_Ucurtma`, 30 `Yn30_Izler`.
Geçici dolgular `Sv22` (Akvaryum Gecesi) ve `Sv30` (Ters Gün Çiçek) listeden çıkar, Dünya 2 yedeği olarak kurulmaya devam eder. Liste 40 kalır.
Gece teması (T7): odanın gündüz temasının (T2/T3) `gece = true` ile karartılmış hali.

### Seviye 27 — Hortum Saldırısı (Bahçe C · ön bahçe · yaz) · kaynak `Sv28`
- **Aha:** "Önce suyu kes, sonra kolu sakla: sıra önemli."
- **Yerleşim (C, ön bahçe):** kamera evin önünden, kapıya ve musluğa karşıdan bakar (−0,9; 2,5; −2,45). Kum havuzu ve kova **çıkar**.
  - Musluk kolu milinde (su açık başlar). Bank sağda, üstünde paspas. Çamaşır ipi sağ önde. Kapının iki yanında iki saksı (süs).
  - Çocuk hortumun ucunda, elinde hortum tabancası, yüzü açık kapıya.
- **Durumlar:** Sv28 aynen (sula → musluk → kol).
  - Doğru: musluğa dokun (su kesilir) → çocuk musluğu açmaya gider → kolu sök → kolu denizliğe ya da yükseğe sakla.
  - Yanlış: su açıkken kolu sökmek (hemen kaza), kapıyı kapatmak, kolu çocuğa vermek.
- **Gizli:** yok (kova gizlisi kalktı; ipucusuz + temiz = 3 yıldız). Kova sahnede yok.
- **Sapma:** kapı odanın kalıbında sabit (evin sol yarısı); "kapı sağda" yerine ön cepheye karşıdan bakış.

### Seviye 28 — Uçurtma Kurtarma (Çocuk odası B · L · T2) · kaynak yeni `Yn28_Ucurtma`
- **Aha:** "Elle çekilmeyen uçurtmayı zincirleme düşür: top rampadan iner, kitaplar domino gibi devrilir, son kitap uçurtmayı iter."
- **Yerleşim (L):**
  - Bölmeler (0,8; 0; 0,8)–(2; 0; 0,8) ve (0,8; 0; 0,8)–(0,8; 0; 2): sağ arka çeyrek gardırop çıkıntısı.
  - Arka duvarda solda **kitaplık** (`Mobilya/Kitaplik`, 0,8 × 1,45 m; altta 0,38 m boyunda, 0,5 m derin çıkıntılı dolap = basamak), sağında
    **alçak gardırop** (`Mobilya/Gardirop`, 0,9 × 1,45 × 0,5 m). İkisinin tepesi aynı boyda.
  - Kitaplığın tepesinde **zincir** (`Esya/UcurtmaZinciri`): solda tahta rampa (üst ucu topu bekleyen yuva `rampa`), sağa doğru dizili 5 dik kitap.
  - Gardırobun tepesinde, kitapların bittiği yerde **sıkışık uçurtma** (`Esya/Ucurtma`, kilitli: elle alınmaz).
  - Oyuncak sepeti halıda, içinde **küçük top** (`Oyuncak/KucukTop`, 12 cm, kimlik `top`) ve küp. Yatak sol duvarda, tabure sol önde.
- **Başlangıç:** çocuk sağ önde (0,9; 0; −1,4), uçurtmaya bakar.
- **Durumlar:**
  1. **"ucurtma":** kitaplığa yürür. Yetişirse kitaplığın alt çıkıntısına tırmanır (`Kaza.tirmanYeri`, Basamak klibi), uçurtmaya uzanır
     → kaza "kitapYagmuru" (raflar sallanır, kitaplar yağar).
     - top → `rampa` = zincir başlar (sistem 10): top rampadan yuvarlanır, kitaplar sırayla devrilir (tık tık), son kitap uçurtmayı iter;
       uçurtma gardıroptan kayar, sallanarak süzülür, odanın ortasına iner. `Dokunuldu ucurtma dustu` → "al".
     - Yanlış: tabureyi çocuğa vermek (kitaplığa dayar, tırmanır: kaza "tabure").
     - Ret (istek `ucurtma`): top, küp.
  2. **"al":** "Uçurtma süzüldü!" Uçurtmaya koşar, alır (`varincaAl`), sevinir (`Sevinc`) → Basari.
- **İpucu:** "Sepetteki küçük topu kitaplığın tepesindeki rampanın üst ucuna koy."
- **Gizli:** yok (yeni mekanik).
- **Yeni sistem 10 (`Zincir`):** rampa yuvasına top konunca deterministik dizi (Tween): top yolu → kitap devrilmeleri (her biri ön alt kenarından,
  0,12 sn arayla) → uçurtma itilir, kayar, süzülür → iniş noktası. Update yok; bölüm yeniden kurulunca sıfırlanır.
- **Yeni küçük sistem:** `Kaza.tirmanYeri` (dünya noktası, y = basamak üstü): kaza yerine vardıktan sonra çocuk oraya tırmanır, sonra kaza oynar.
- **Yeni varlıklar:** Kitaplik, Gardirop, UcurtmaZinciri, Ucurtma (baklava çıta + keçe yelken + fiyonklu kuyruk), KucukTop.

### Seviye 29 — Balıklı Kurabiye (Bahçe B · yan bahçe, dar şerit · yaz) · kaynak `Sv29`
- **Aha:** "Mamanın sahibi kedi: paketi kabına boşalt, çocuk kediyi izlemeye gitsin."
- **Yerleşim (B, dar):** bölme x = −0,7 (komşu duvarı), kamera (−0,5; 2,5; −2,3). Seviye 21'den farklı dizilim:
  - Bank sağ duvarda, üstünde mama paketi. Kedi kabı evin dibinde ortada (0,3; 0; 1,95), kedi yanında bekler.
  - Büyük saksı şeridin solunda; çamaşır ipi sağ önde. Kum havuzu, pencere kedisi, kule yok.
- **Başlangıç:** çocuk önde (0,2; 0; −1,6), banka bakar.
- **Durumlar:** Sv29 aynen. Mama → kedi kabı = "izle" (kedi yemeye koşar, çocuk yanına gider, `Sev`: çömelip seyreder) → Basari.
  - Yanlış: mamayı çocuğa vermek, denizliğe / yükseğe saklamak (kedi sıçrar, devirir).
- **Gizli:** yok (elma gizlisi kalktı).

### Seviye 30 — Mavi Ayak İzleri (Salon A · T5, Ters Gün) · kaynak yeni `Yn30_Izler`
- **Aha:** "Ters Gün: ona yardım et. İzleri ört, ayaklarını sil: anne gelince 'ne güzel!' desin."
- **Yerleşim (A):** halı ortada (yerdeki mavi boya izleri halının üstünde, iz alanı 0,9 × 0,6 m). Kanepe arka duvarda (minderli),
  koltuk sağda, kapaklı dolap sağ önde (üstünde havlu), küçük halı (`Esya/KucukHali`, kimlik `kilim`) sol önde, oyuncak sepeti (küp) solda.
- **Başlangıç:** çocuk halının üstünde, ayakları mavi boyalı (bahçede boyayla oynamış).
- **Anne sayacı:** 20 sn, anne salon kapısından (sağ duvar).
- **Durumlar:**
  1. **"iz":** boyalı ayakla kanepeye gider (hızı 0,55). Yürüdükçe halıya yeni iz bırakır (sistem 11, `BoyaIzi`). Ağır çekim 12 sn.
     Varırsa kaza "kanepe" (kanepe mavi). Anne gelirse kaza "anneGordu" (`Durum.anneKaza`).
     - havlu → çocuk = "temiz" (alır, ayaklarını siler: `Ara` ile çömelir; yeni iz bırakmaz).
     - kilim → `izYeri` = erken (iz alanı örtülür; sırası gelince sayılır).
     - Yanlış: kanepe minderini iz alanına koymak (minder mavi: hemen kaza "minder").
  2. **"temiz":** "Ayaklar temiz! Ama halıdaki izler ortada." Kanepeye oturup bekler. Anne gelirse kaza "anneGordu".
     - kilim → `izYeri` = "hazir".
  3. **"hazir":** "İzler örtüldü, ayaklar temiz: anneyi bekliyor." Kanepede sevinçle bekler (`Heyecan`). Anne gelince Basari ("Ne güzel!").
- **Ret:** küp. Etiket: havlu `kurulan`, kilim `ort`.
- **İpucu:** 1) "Kapaklı dolabın üstündeki havluyu ona ver: ayaklarını silsin." 2) "Küçük halıyı mavi izlerin üstüne ser."
- **Yeni sistemler:** 11 `BoyaIzi` (ayak izi havuzu, iz alanı içinde 0,28 m'de bir sol-sağ iz; örtülünce izler gizlenir; Update yalnız boyalıyken),
  `Durum.anneKaza` (anne bu durumda gelirse başarı yerine kaza).
- **Yeni varlıklar:** KucukHali (kilim desenli, 0,95 × 0,65 m), BoyaIzleri (ayak tabanı + dört parmak kabartması; disk değil).

### Seviye 31 — Sulama Kabı (Koridor A · T4) · kaynak `Sv20` (koru)
- Sv20 aynen; tema T4 uygulanır. Doğru: raftaki gerçek saksıyı indir, yoluna koy. Gizli: kedinin boş su kabı.

### Seviye 32F — Yağmur Geliyor (Bahçe C + hol · yağmur, Bölüm 4 finali) · kaynak `Sv32`
- **Yerleşim:** Seviye 27'nin ön bahçe kamerası (C); hol kapının içinde, kamera çocuğu izler (sistem 13: takip).
- **Durumlar:** Sv32 aynen: çarşafı sepete → paspası kapının önüne → yumağı hole at.
- **Değişen:** havlu gizlisi kalkar. Havlu sepette kalır; 2. adımda çocuğa vermek kaza ("havluCamur"), 3. adımda ret.

### Seviye 33 — Yer Lav! (Çocuk odası A · T7 gece) · kaynak `Sv33`
- **Aha:** "Adaları topla: ada yoksa lav oyunu da yok."
- **Yerleşim:** Sv33 odası, tema T2 gece. Yatak sağ arkada, üç küp halıda yataktan sola doğru; hasır sepet sol arka köşede.
  **Çıkanlar:** iniş yeri, ayıcık (ayıcık yalnız 35'te çözüm).
- **Durumlar:**
  1. **"ada":** yatağa gider; yetişirse yatağa tırmanır (`Kaza.tirmanYeri`), küp adasına atlar → kaza "ada".
     - Üç küp hasır sepete (ya da kule tepesine / yükseğe) = "uyku" (esner, yatağa).
     - Yanlış: küpü yatağa koymak ("tramplen"), yastığı çocuğa vermek (yastık savaşı).
  2. **"uyku":** esneyerek yatağa → Basari.
- **İpucu:** "Halıdaki üç küpü hasır sepete topla."

### Seviye 34 — Saat Dokuz (Salon B · L · T7 gece) · kaynak `Sv38`
- **Aha:** "Durmuş saat yalan söylüyor: iki dokunuşla dokuza getir, çizelgedeki ay uyku vaktini gösterir."
- **Yerleşim (L):** bölmeler (1,1; 0; 1,1)–(2,5; 0; 1,1) ve (1,1; 0; 1,1)–(1,1; 0; 2,5). TV arka duvarın ortasında, duvar saati ve uyku
  çizelgesi arka duvarın solunda, kanepe sol duvarda, akvaryum sağ duvarda, masa ortada (kumanda). Tema T3 gece.
- **Değişen:** pil adımı kalkar: saat **pilli** başlar (7'de, saniye kolu döner; `DuvarSaati` başlangıç durumu "pilli"). Kumanda da pilli (tuzak).
- **Durumlar:** "tv": saate iki dokunuş → 9 → "uyku" (esner, kanepeye kıvrılır).
  - Tuzak: kumandaya dokunmak (çizgi film maratonu), kumandayı vermek.
  - **Gizli:** akvaryumun ışığını söndür (kalır).
- **İpucu:** "Duvar saatine dokunarak ilerlet: uyku çizelgesindeki saate getir."

## 3e. Seviye 35–40 (Bölüm 5 sonu, Dünya 1 büyük finali) — ayrıntılı tasarım

Ortak: ağır çekim 20 sn / 2,5 m (başka değer ayrıca yazılır). Hepsi gece (`gece = true`, T7 = odanın gündüz temasının karartılmış hali).
Varlık adları: yerinde düzenlenen seviyeler eski adını korur (`Sv34, Sv35, Sv37, Sv39, Bolum10`). Yeni yuva 36 yeni ad alır: `Yn36_Sut`.
Geçici dolgu `Sv36` (Ay Işığı) listeden çıkar, Dünya 2 yedeği olarak kurulmaya devam eder. Liste 40 kalır.

### Seviye 35 — Karanlıkta Fener (Çocuk odası C · dar · T2 gece, karanlık) · kaynak `Sv34`
- **Aha:** "Karanlıkta yalnız gece lambasının çevresi elinin altında: yastığı kaldır, altındaki feneri bul, yak."
- **Yerleşim (C, dar):**
  - Bölme x = 1,05, z 0,05…2: sağ arka şerit gömme dolap olur; oda arkada 3 m'ye daralır. Kapı (sağ duvar, önde) açıkta kalır.
  - Yatak (0,35; 0; 0,88), başı arka duvarda. Yastığın altında **pilli** fener (`durum = "pilli"`).
  - Gece lambası arka duvardaki prizde (−0,35; 0,3; 1,985), yanında sıcak ışık (0,9 m'de, menzil 1,9).
  - Pencerenin altında yerde ayıcık (gizli), yanında küp (ret). İkisi de lambanın ışığında.
  - Karanlıkta kalanlar: kedi kulesi sol duvarda, komodin + masa lambası sağ önde, oval halı.
- **Karanlık + ışık konisi (sistem 12, `KaranlikOda`):** ay ışığı × 0,35, ortam × 0,45. Yalnız ışık alanındaki eşyalar tutulur/dokunulur:
  gece lambasının 1,35 m yarıçapı ve yanan fenerin konisi. Karanlıktaki eşyaya dokununca boş, kısık bir tık; eşya yerinden oynamaz.
- **Başlangıç:** çocuk yatağın önünde (−0,45; 0; 0,35), kapıya bakar.
- **Durum "korku":** parmak ucunda (0,7, Sinsi) kapıya. Varırsa kaza "kapi".
  - Fenere dokun ("calisti") = Basari, `alir`: fenere koşar, alır, sarılır.
  - Sönük feneri vermek = erken (sallar, yanmıyor, yoluna devam).
  - **Gizli:** ayıcık → çocuk (Dünya 1'deki tek ayıcık çözümü).
  - Ret: küp, yastık.
- **İpucu:** "Yastığı kaldır, altındaki fenere dokun: ışık yansın, korku kaçsın!"
- **Değişen:** pil adımı kalktı (fener pilli). Pil ve çekmeceli dolap çıktı.

### Seviye 36 — Gece Sütü (Mutfak B · ada · T5 gece) · kaynak yeni `Yn36_Sut`
- **Aha:** "Gece acıkmış: pastanın yerine ona ılık süt ver. Ya da mutfağın ışığını söndür: ışık sönünce uyku vakti."
- **Yerleşim (B):** ortak mutfak (buzdolabı, ocak, kapaklı dolap + raf, sağ duvarda çekmeceli tezgâh); masa yerine orta ada (0,85; 0; −0,25).
  - Adada **ılık süt bardağı** (`Esya/SutBardagi`, kimlik `sut`, buğusu tüter) ve elma. Tezgâhta kurabiye. Yerde küp.
  - Işık düğmesi sağ duvarda kapının yanında (1,1 m). Tavanda sıcak mutfak lambası (`OdaLambasi`).
  - Çocuğun odasına dönüş yolu kapının önünde (`odaYolu`).
- **Başlangıç:** çocuk kapıdan girmiş (1,55; 0; −1,55), elinde çatal.
- **Durumlar:**
  1. **"pasta":** sinsi yürür (0,7) buzdolabına. Varırsa kaza "pasta" (kapağı açar, çatalı pastaya daldırır).
     - süt → çocuk = takas: çatalı bırakır, bardağı alır → "sut".
     - Işık düğmesi ("isik" kapali) → "uyku": mutfak kararır, "uyku vakti" der.
     - Yanlış: kurabiye → çocuk (şeker uykuyu kaçırır, pastaya koşar; hemen).
     - Ret: elma, küp (istek `icecek`).
  2. **"sut":** bardakla odasının yoluna yürür, varınca sevinir → Basari ("Sütü içti, bıyıkları bembeyaz").
  3. **"uyku":** esneyerek odasına → Basari ("Işık söndü, uyku vakti").
- **İpucu:** "Adadaki ılık süt bardağını ona ver."
- **Gizli:** yok (iki doğru yol öğretilir; 3. yıldız ipucusuz + temiz).
- **Yeni varlık:** `Esya/SutBardagi` (11 cm cam bardak, içinde süt, üstünde üç buğu kıvrımı; etiket `icecek`).
- **Yeni küçük sistem:** `OdaLambasi` (tavan ışığı; "isik" düğmesiyle söner/yanar, ortam ışığı yumuşakça kısılır).

### Seviye 37 — Sessiz Gece (Salon E · iki oda · T5 gece) · kaynak `Sv35`
- **Aha:** "Gıcırtı kediyi uyandırır: oyuncakları sessizce sandığa koy, kapağı kapat."
- **Yerleşim (E):** bölme z = 0,55, iki parça: x −2,5…−0,45 ve 0,55…2,5 (1 m kapı aralığı).
  - Arka oda: kanepe arka duvarın solunda (uyku yeri), kedi aralığın arkasında halıda uyur, burnunun dibinde gıcırtılı ördek. Lamba sol köşede.
  - Ön oda: masa (üstünde lastik tavuk), açık oyuncak sandığı sol duvarda, kapaklı dolap sağ önde (üstünde müzik kutusu).
  - Kamera çocuğu izler (sistem 13).
- **Durumlar:** Sv35 aynen (ördek → tavuk → uyku). Atmak/düşürmek "VİİİK" (hemen kaza).
- **Gizli (değişti):** ayıcık yerine müzik kutusu. Kur (iki dokunuş) → "ninni": çocuk kutuya gider, alır, dinler. Ya da kutuyu ver.
- **Ret:** ayıcık yok; küp yok. Etiket: müzik kutusu `muzik` (istek `muzik`).

### Seviye 38 — Yatak Trambolini (Çocuk odası B · L · T4 gece) · kaynak `Sv37`
- **Aha:** "Önce lambayı kaldır, sonra iniş yerine yastık: sıra serbest, yastık erken gelirse sayılır."
- **Yerleşim (L):** bölmeler (0,8; 0; 0,8)–(2; 0; 0,8) ve (0,8; 0; 0,8)–(0,8; 0; 2): sağ arka çeyrek gardırop çıkıntısı.
  - Yatak sol duvar boyunca (−1,4; 0; 0), başı arkada. Başucunda komodin + masa lambası (−0,5; 0; 0,85).
  - İniş yeri yatağın sağında (−0,45; 0; −0,3). Kedi kulesi arka duvarda bölmenin solunda (tepesi lambanın güvenli yeri).
  - Gece lambası pencerenin altında. Halı önde, küp (ret).
- **Durumlar:** Sv37 aynen ("lamba" → "inis" → "uyku").
- **Değişen:** ayıcık gizlisi kalktı (ayıcık ve kapaklı dolap çıktı). Gizli yol yok; 3. yıldız ipucusuz + temiz.

### Seviye 39 — Elektrik Kesildi (Koridor B · karanlık) · kaynak `Sv39` (koru)
- Sv39 aynen: fenere pil → yak → sigorta kutusu görünür → şalteri kaldır. Gizli: yanan feneri ver.

### Seviye 40F — İyi Geceler! (Çocuk odası A · T3 gece · Dünya 1 büyük finali) · kaynak `Bolum10`
- **Aha:** "Üç plan, öğrendiğin üç araç: kaldır, kilitle, pili seç."
- **Yerleşim:** Bolum10'un odası; gece teması T3. Sönük fener yerine gerçek ışıklı `B5_Fener` (yanınca sıcak huzme).
- **Durumlar (zincirleme, her planda yeni ağır çekim):**
  1. **"kurabiye":** kutuyu kule tepesine / yükseğe / kapalı dolaba kaldır (Bölüm 1: kaldır).
  2. **"pencere":** kulenin tepesindeki anahtarı pencere kolunun kilidine tak (Bölüm 3: kilit).
  3. **"lamba":** tek pil dolapta: fenere tak, yak → çocuk koşar, feneri alır, sarılır (Bölüm 5: pil + ışık).
  - **Gizli (her planda):** pili duvar saatine tak, saati 9'a getir → esneyip yatağa (Bölüm 5: saat gözlemi). Pil ya fenere ya saate.
- **Final kutlaması (sistem 17, `FinalKutlama`):** başarı anında panodan önce 2,4 sn: çocuk alkışlar ve sevinir, odada altın
  yıldız parıltıları dalga dalga yükselir, ışıltı sesleri yükselen beş notayla (3B, odanın ortasından) çalar.
  Bitiş panosu son seviyede "Büyük final!" başlığı, altın şerit ve iki dalga konfeti gösterir.
- **Sonrası:** Devam → harita; bütün seviyeler yıldızlıysa ana menüde "Hepsi bitti!", Oyna haritayı açar; haritanın son grubu "Yakında…".

### Seviye 30 düzeltmesi (2026-12-14)
- Ayak izleri ekranda küçük okunuyordu: izler 1,35 kat büyüdü (taban 20 cm), boya daha koyu ve doygun lacivert-mavi.
- Halı lacivert olduğu için izle karışıyordu: Seviye 30'da halı krem-bej (T5 halı rengi bu seviyede değişti).

---


---
## Ortak sistemler ve varlıklar

## 4. Gereken yeni sistemler

| # | Sistem | Ne yapar | Mevcut dayanak | Boyut | Gerektiği seviyeler |
|---|---|---|---|---|---|
| 1 | **Görünür eylem zinciri** | `Durum.eylemler[]`: Yuru, Al, Tasi(nokta), Birak, Tirman(yukseklik), In, Ara(yer), Sev(hayvan), Cek(esya), Dans, Esne. Durum hedefe tek yürüyüş yerine bu dizi ile ilerler; ağır çekim herhangi bir adımın başına bağlanabilir. Oyuncu taşınan eşyayı çocuğun kucağından alamaz. | `Cocuk.Al/Yuru/Uzan`, Kucak klibi, CocukElleri IK | **L** | 3, 12, 13, 14, 16, 21, 28, 36… |
| 1a | Yeni çocuk klipleri | Tirman/In (basamak), Ara (çömelip bakma), Sev, Cek, Dans, Esne, Otur | Mixamo, Humanoid | M | aynı |
| 2 | **İlgi etiketi + otomatik ret** | `SurukleEsya.etiketler[]` (kap, sapka, kar, muzik, yiyecek, ses, cizim, kedi…), `Durum.istek[]`. `CocukTepkisi`: Konuldu→cocuk geçişi yoksa, etiket uyuşmuyorsa `Reddet`. Seviye yazarı her eşya için ret geçişi yazmaz. Uyuşan ama geçişi olmayan eşyada çocuk "?" der, bakar, bırakır (ipucu değeri). | `CocukTepkisi`, `Reddet` | S | hepsi |
| 3a | **Bölme (ara duvar)** | `Mobilya/Bolme` (Kutu3B, 0,12 × 2,7 × L; kapı aralıklı sürümü 0,85 m boşluklu). L, dar, iki oda şekilleri mevcut kare odalarda kurulur. NavMesh kendiliğinden uyar. Saydamlaştırıcı kameranın önündeki bölmeyi saydamlaştırır. | Kutu3B, NavMesh kurulumu | S | 4, 8, 12, 13, 17, 19, 20, 22, 24, 28, 37, 38… |
| 3b | Oda planı (sonra) | `OdaPlani` SO: duvar parçaları listesi, çokgen `odaSiniri`, pencere/kapı yerleri, kamera köşesi. Oda prefabı yerine çalışma anında kurulur. | SalonKur benzeri kod | L | Dünya 2 |
| 4 | **Renk teması** | `RenkTemasi` SO (duvarA, duvarB, zemin, süpürgelik, kapı, halı, mobilya ton çarpanı). Kurulumda ada göre (`DuvarSag`, `DuvarArka`, `Zemin`, `Supurgelik`, `Kapi`) `Kutu3B.RenkAyarla`. KayKit mobilyalara MaterialPropertyBlock ile `_BaseColor` ton çarpanı. `gece` bayrağı temayı koyulaştırır. | `Yerlesim.renk` → `RenkAyarla` zaten var | S (mobilya tonu M) | hepsi |
| 5 | **Kurmalı araba** | Dokunuşla kurulur (1–3 tur = 1–3 m yol). Sürüklenirken burnu parmağın hareket yönüne döner; bırakınca düz gider, duvarda döner, yavaşlar. Yolu ve durduğu noktayı yayınlar (`Dokunuldu araba gitti`, varış noktası). Çocuğun "kovala" durumu ve kedi (`Hayvan.Kovala`) onu izler. | SurukleEsya, Hayvan.Kovala, YolBulucu | M | 10, 16, 26 |
| 6 | **Ortak ses yemi** | `SesYemi` bileşeni: radyo, zil, interkom, telefon, müzik kutusu aynı arayüzden "çalıyor" yayınlar; çekim yarıçapı ve süre. Çocuğun bir durumu ses kaynağına yönelir. | B2_Radyo, B3_Zil | S | 7, 11, 23, 24, 37 |
| 7 | **Sakla-ara** | Durumda `aramaYerleri[]` (sırayla, her biri X sn; çocuk gider, `Ara` klibi, balonda "?" + yer simgesi). Eşya o yerdeyse bulur (kaza ya da devam). Listede olmayan yere saklanan eşyayı bulamaz, vazgeçer (Basari). | Acilir, kapaliYer olayları, sonYer hafızası | M | 12, 20 |
| 8 | **Anne geliyor sayacı** | Zamanlı türe "anne" bitişi: ekranda kapı simgesi + geri sayım, sonda ayak sesi ve kapı açılır. Süre bitince kaza yoksa Basari. Oyalama hamleleri çocuğun hedefini geciktirir. | BolumTuru.Zamanli, Ses.Cal3B | S–M | 20, 30 |
| 9 | **Hayvanı besle → yol kes** | `Hayvan.YemeGit(kap)`: kabın yanına gider, yer, oturur. Çocuk yakınından geçerken durur, sever (Sev klibi). | Hayvan.Kovala/Kac, Pati/Otur klipleri | M | 13, 29 |
| 10 | **Zincirleme tepki** | `Zincir` bileşeni: tetik bölgesi (top girer) → önceden sıralanmış parçalar (kitap devrilmesi: Tween + fizik dürtüsü). Deterministik, aynı sonucu verir. Son parça bir olay yayınlar. | Tween, Rigidbody | M | 28 |
| 11 | **Boya/çamur izi** | Çocuk yürüdükçe belli aralıkla iz bırakır (`MeshUretici.Kabart`, disk değil). Halı/paspas üstüne konunca altındaki izler gizlenir. Kalan iz sayısı sayılır. | BahceSuyu.Camurla | M | 30 |
| 12 | **Karanlık + ışık konisi** | Karanlıkta eşyalar dokunulamaz/sürüklenemez; yalnız ışık (gece lambası, fener konisi) içindekiler etkileşimli. | B5_Karanlik, B5_FenerIsigi | S | 35, 39 |
| 13 | **İki oda kamera takibi** | Bölmeli iki odada kamera çocuğu izler; iki köşe noktası arasında yumuşak geçiş. | EvKamerasi.takip | M | 20, 22, 32, 37 |
| 14 | **Yanıltıcı / iki aşamalı balon** | Balonda araç → hedef sırası (ruj → duvar) ya da "sandığı" → "gerçeği" (elma suyu → deterjan şişesi, yaklaşınca balon titreyip değişir). | Cocuk.Niyet, planYazisi | S | 6, 19, 24 |
| 15 | **Bedel bayrağı** | `Gecis.bedel`: çözer ama Temiz ev yıldızını alır (karartir'ın genellemesi). | Yildiz(), karartir | S | 6, 8, 20 |
| 16 | Küçük bayraklar | `BahceSuyu.camurluBasla`, DuvarSaati pilli başlama, uçurtma "sıkışık" (sürüklenmez, zincirle düşer). | ilgili bileşenler | S | 9, 28, 34 |

### 4.1 Yeni varlıklar (model/prop)

| Varlık | Seviye | Boyut |
|---|---|---|
| PlastikBardak | 1 | S |
| PapatyaDemeti (elde) | 1 | S |
| MuzikKutusu | 7, 37 | S–M |
| KurmaliAraba | 10, 26 | M |
| Bolme (düz + kapı aralıklı) | 4, 8, … | S |
| HediyeKutusu | 12 | S |
| KargoPaketi | 13 | S |
| MeyveSuyuKutusu | 19 | S |
| Pasta (B3_Kek büyük sürüm) | 20 | S |
| Kitaplık + domino kitaplar + rampa + uçurtma | 28 | M |
| SutBardagi | 36 | S |
| Ayrı bagetler (davul süsünden eşya) | 7 | S |

### 4.2 Önerilen uygulama sırası
1. Sistem 2 (ilgi etiketi), 4 (tema), 3a (bölme), 15 (bedel), 16. Bunlar küçük işlerdir ve seviye 1, 2, 4, 5, 6, 8, 9 hemen yapılabilir.
2. Müzik kutusu ve sistem 6 → seviye 7.
3. Sistem 1 + 1a (görünür eylem; en büyük iş) → seviye 3 (geçici yolla önce de açılabilir).
4. Sistem 5 (kurmalı araba) → seviye 10.
5. Bölüm 2–5 için sistemler 7, 8, 9, 13, 14 → 10, 12, 11, 14.

---


---
## Uygulama durumu ve sapmalar (tanımdan önce gelir)

## 5. Uygulama durumu (2026-12-14)

**Bitti: Seviye 1–10** (`BolumListesi` yeni sırada: Bolum01, Bolum03, Bolum05, Sv02, Bolum04, Bolum06, Sv04, Bolum02, Bolum07, Yn10_Araba; 5↔6 2026-12-15).

**İlk oturum düzeltmeleri (2026-12-15, ayrıntı §3a):**
- Seviye değişiklikleri §3a'da. Yeni alanlar: `BolumVerisi.ogretEsya/ogretYer`, `Gecis.bekler/bedelEsya/bedelSimge`, `Durum.bedelEsya/bedelSimge`; `BolumYoneticisi.OgretimBekliyor`, `IpucuMetni()`.
- **Reklam:** ilk geçiş reklamı 9. seviye bitince; kurulum gününde en az 6 seviye ve 180 sn arayla (`Reklam.KurulumGunu`, `KuralUyar`).
- **Sandık:** eşikler 6, 21, sonra her 15 yıldız (`SandikEsikleri`); rekor tekdüze, eski kayıtta kalan yıldız 0..eşik arasında. Bitiş panosunda sandık çubuğu ("12/15"), sandık hazırsa pano üstünde açılır.
- **Bitiş panosu:** 1340 yüksek; bedel satırı (iki satıra kadar) + sönük yıldızda eşya rozeti.
- **Takvim:** hediye bekliyorsa günde bir kez seviye bitişi ile sonraki seviye arasında açılır. 10. seviye bitince bir kez "yarın" kancası (yarının kutusu "Yarın", nabız atar). Dönüş gününde menüde önce takvim, sonra teklif.
- **Başlangıç teklifi:** 8 seviye bitmeden ve kurulum gününde çıkmaz; 72 sa sayacı ilk gösterimde başlar.
- **Oyun hizmetleri:** ilk açılışta giriş yok; ilk seviye bitince (ya da sıralama açılınca) sessiz giriş, sonraki açılışlarda başta. Skor girişe dek kuyrukta.
- **Harita:** sıradaki kilitli seviyenin yanında görev simgeli önizleme balonu (kilit rozetli, hafif sallanır).
- **Değerlendirme:** projede Play In-App Review eklentisi yok; Android'de eski `market://` yolu kaldı (paket kurulmadı).
Kurulum: menü *Yaramaz/Bölümleri Kur (yeni tasarım varlıkları + bölümler)* (`SahneKurucu.YeniTasarim.cs`); tam kurulumda da çağrılır.

Eklenen sistemler:
- **İlgi etiketi + otomatik ret** (sistem 2): etiketler prefab alanı yerine kimliğe bağlı kod tablosunda (`Veri/IlgiEtiketleri.cs`). `Durum.istek[]`. Etiketi uyuşan ama geçişi olmayan eşyada çocuk ilgilenir, bakar, bırakır (`Cocuk.Ilgilen`, CocukTepkisi = 2).
- **Renk teması** (sistem 4): `BolumVerisi.tema` (`RenkTemasi`, SO değil, bölüm içinde). Duvar, zemin, süpürgelik, kapı, halı, fayans, bölme renkleri; mobilya ton çarpanı yok.
- **Bölme** (3a): `Mobilya/Bolme` + `Yerlesim.olcek`. Kapı aralıklı sürüm yok.
- **Bedel** (15): `Gecis.bedel`, `Durum.bedel`.
- **Görünür eylem — geçici, genel uzantılar** (sistem 1'in yerine): `Kaza.alip` (önce eşyayı alır), `Kaza.once` (önce bir yere uğrar: çamur), `Kaza.basina` (eşyayı kafasına geçirir), `Durum.varincaAl` / `varincaTetik` / `bitis`, takas (`SonrakiDurum` + `alir`). Tam `Eylem` dizisi ve yeni klipler (1a) yapılmadı.
- **Kurmalı araba** (5): `KurmaliAraba` (1–3 tur, duvar/engelde döner, varış noktası `arabaDuragi`, `Dokunuldu araba gitti|ocaga`). Kedi takibi yok.
- **Müzik kutusu**: `MuzikKutusu` (iki kurma → kapak açılır, ay döner, ninni 3B çalar, `Dokunuldu muzikKutusu kuruldu`). Ortak ses yemi (sistem 6) ayrı yapılmadı.
- 16 küçük bayraklar: bahçede `odaDurumu = "temiz"` (çocuk temiz başlar) + `CamurBirikintisi`.

Sapmalar:
- **Seviye 3** (eski Kar Yağacak; artık `Yp03_Sepet`, Revize 6): geçici yol (eski `Kaza.tasi` taşı + tırman); ikinci "taşıma" durumu yok.
- **Seviye 6**: Sv06 bu seviyeye gömüldü; `Sv06` varlığı listede değil, "Dünya 2 yedeği" olarak duruyor.
- **Seviye 8**: tablo pencereyle çakıştığı için kaldırıldı.
- **Seviye 10**: Mutfak B'de bölme yok (pencereyi ve tezgâhları kesiyordu); oda orta adayla bölünüyor. İpucu tek adım (arabayı kur + yönle).
- **Seviye 1**: papatya demeti bardağa konmuyor; çocuk bardağı alıp sarılıyor.
- Liste 40'ta kalsın diye henüz yapılmayan yeni yuvalar (28, 30, 36) geçici olarak eski seviyelerle dolu (Sv22, Sv30, Sv36); 19–40 arası eski seviyeler plandaki yerlerinde.
- Bitiş panosu: uzun yol yazıları iki satıra sığsın diye en küçük yazı boyu 26.

**Bitti: Seviye 11–18** (ayrıntı §3b). Liste: Sv10, Yn12_Hediye, Yn13_Kapi, Sv18, Sv13, Bolum09, Bolum08, Sv21.
- 12 ve 13 yuvalarındaki eski `Sv07` ve `Sv14` listeden çıktı. Varlıkları silinmedi, yedek olarak kuruluyor (yıldızlar varlık adına bağlı olduğu için yeni seviyeler yeni adla).
- Eklenen sistemler: sakla-ara (7), hayvanı besle → yol kes (9), `Durum.varisHareketi` + `Cocuk.Eylem` (Dans / Sev / Ara / Uzan), `Kaza.tetik`, `KapiKanadi` (Koridor odasında gerçek dış kapı boşluğu + sahanlık), `PaketAcilir`, `KutuDoldur`.
- Yeni prefablar: `Esya/HediyeKutusu`, `BosKutu`, `KargoPaketi`, `KediKabiTasinir`, `KapiOnu`.

Sapmalar (11–18):
- **Seviye 11**: dans tek klip değil; heyecan + alkış + zıplama + sevinç birleşimi.
- **Seviye 12**: arama hareketleri Egil klibinin yarım çömelmesi ("Ara" klibi yok). Sakla yerleri çamaşır sepeti ve kapalı dolap (kilitli dolap yok).
- **Seviye 13**: anne görünmez. Kapı Basari'da kendiliğinden kapanır (annenin kapattığı ses ve hareketle anlatılır).
- **Seviye 16F**: kurmalı araba yalnız "ocak" adımında işe yarar. Sepetteyken kurulursa araba sepetten hoplayıp yere iner, oradan yola çıkar (yere koymak gerekmez).
- **Seviye 17**: kanepe arka duvara alındı; tablo pencerenin soluna, lamba sağ köşeye.
- **Seviye 18**: anahtar/kilit gizlisi ve terlik isteği kaldırıldı. Ördekli terlik reddedilir.

**Bitti: Seviye 19–26** (ayrıntı §3c). Liste değişmedi (40): Sv12, Sv23, Sv27, Sv19, Sv15, Sv24, Sv26, Sv31. Varlık adları korundu (yıldızlar ada bağlı); 19, 20, 22, 24F ve 26 `SahneKurucu.Bolum3.cs`'de baştan kuruldu, 21, 23 ve 25 yerinde düzenlendi.
- Eklenen sistemler: anne sayacı (8: `anneSure`/`anneYeri`, ekranın sol altında "Anne geliyor" rozeti, son 5 sn kırmızı ve tik sesi, anne kapıda adım + kapı sesiyle gelir), yanıltıcı balon (`Durum.sanilan`: çocuğun sandığı simge, ağır çekimde gerçeğine döner, `Cocuk.SimgeDegis`), `Durum.hayvanKovalar` (kedi kaçmak yerine hedefi kovalar), `Varis.Bekle` + `varisHareketi` (bekleyen çocuk da görünür eylem yapar), anne beklerken arama bitince çocuk somurtup bekler.
- Yeni prefablar: `Esya/MeyveSuyuKutusu`, `Esya/BosSaksi`; simge `b3ElmaSuyu`. Yakından bak adları: elma suyu, boş saksı, kapı kilidi, anahtar askısı.
- Hata düzeltmesi: `Etkilesimli.Bul("rulo")` boş dönüyordu. Aynı kimlikli ikinci kopya kaydı ezip yeniden adlanınca ilk kaydı da siliyordu; `Etkilesimli.KayitOnar` bölüm kurulunca eksik kayıtları onarır.

Sapmalar (19–26):
- **Seviye 19**: buzdolabı açılmadığı için gerçek elma suyu buzdolabının üstünde. Galeri yan çevrildi (bölme x = −0,25, kamera önde): portre ekranda tezgâh ve dolap birlikte görünsün.
- **Seviye 20**: ağır çekim 14 sn (anne 25 sn'de gelir; çocuk pastaya anneden önce varabilsin). Pastayı açık dolapta bırakmak yetmez, kapağı kapatılmalı.
- **Seviye 21**: boş saksı hortumun üstüne gelmesin diye (1,0; 0; 0,7)'de.
- **Seviye 22**: bölme kaldırıldı (kameraya çok yakındı, saydamlaşınca ekranın yarısını örtüyordu).
- **Seviye 23**: çamaşır sepeti (ördekle) odanın ortasına, kameraya yakın alındı.
- **Seviye 25**: Bahçe odasında T8 teması yok; mevcut bahçe renkleri kaldı.
- **Seviye 26**: kedi kapıdan çıkmaz, arabanın durduğu yeri (`arabaDuragi`) kovalar.

- **Seviye 25 (düzeltme, 2026-12-14)**: kum havuzu (0,05; 0; −0,3)'e alındı; çocuk koşarken havuz portre kadrajda kalıyor.

**Bitti: Seviye 27–34** (ayrıntı §3d). Liste 40: … Sv26, Sv31, Sv28, **Yn28_Ucurtma**, Sv29, **Yn30_Izler**, Sv20, Sv32, Sv33, Sv38 …
`Sv22` ve `Sv30` listeden çıktı, yedek olarak kuruluyor (Sv30 Ters Gün türünü koruyor). 28 ve 30 `SahneKurucu.Bolum4.cs`'de; 27, 29, 32F
(`Dunya1_B4`), 31 (`Dunya1_B3`), 33 ve 34 (`Dunya1_B5`) yerinde düzenlendi.
- Eklenen sistemler: zincirleme tepki (10: `Zincir`), boya izi (11: `BoyaIzi`, ayak izi havuzu; Update yalnız boyalıyken),
  `Kaza.tirmanYeri` (çocuk kaza yerine tırmanır, Basamak klibi), `Durum.anneKaza` (anne bu durumda gelirse kaza),
  `DuvarSaati` / `Kumanda` başlangıç durumu "pilli".
- Yeni prefablar: `Mobilya/Kitaplik`, `Mobilya/Gardirop`, `Esya/Ucurtma`, `Esya/UcurtmaZinciri`, `Oyuncak/KucukTop`, `Esya/KucukHali`,
  `Esya/BoyaIzleri` (ayak izi ağları `Modeller/Bahce/B45_Iz*`). Simgeler `b4Ucurtma`, `b4Ayak` (`Araclar/Arayuz/b45_simge.py`).
  Yakından bak adları: uçurtma, küçük halı, kitaplık. Etiketler: uçurtma `ucurtma`, kilim `ort`.
- Geliştirici aracı: `Kod/Editor/SeviyeTest.cs` (Play'de seviye açar, hamleleri taklit eder, ekran görüntüsü alır).

Sapmalar (27–34):
- **Seviye 27**: kapının sağında saksı yok (sağda tarh var); tek büyük saksı kapının solunda.
- **Seviye 28**: L bölmesi kalktı (arka duvarın solunda pencere ve perdeler, sağ önde kapı). Kitaplık ve gardırop 1,25 m (1,45 m'de tepeleri
  kadraja girmiyordu), pencerenin sağında; tabure pencerenin önünde. Kamera varsayılan.
- **Seviye 29**: kedi kabı (1,0; 0; 1,6), kedi yanında (tarhın önü).
- **Seviye 30**: salonun kendi halısı kullanıldı (oval halı yok). Kapaklı dolap sağ arka köşede (sağ önde kadraj dışındaydı), küçük halı
  halının solunda, sepet önünde. Kanepe pencere perdesine değmesin diye sola kaydı. İz alanı minder de kabul eder (yanlış hamle görünür olsun).
- **Seviye 32F**: kamera köşede kaldı; ön bahçe kamerasında sağ öndeki çamaşır ipi kadraj dışında kalıyordu.
- **Seviye 33**: hasır sepet halının önünde (sol arka köşede kadraj dışındaydı); kedi kulesi sol duvarda (pencereyi kesiyordu).
- **Seviye 34**: L çeyreği sağ önde (arka sağ köşe kameranın baktığı yer). Arka duvarın sağı pencere olduğu için televizyon, üstündeki saat ve
  uyku çizelgesi sağ duvarda; akvaryum arka duvarda pencerenin solunda; masa kanepenin önünde.

**Bitti: Seviye 35–40** (ayrıntı §3e). Liste 40: … Sv33, Sv38, Sv34, **Yn36_Sut**, Sv35, Sv37, Sv39, Bolum10. `Sv36` listeden çıktı,
yedek olarak kuruluyor. 35–38 `SahneKurucu.Bolum5.cs`'de (eski Sv34/Sv35/Sv37 gövdeleri buraya taşındı, varlık adları aynı); 39 değişmedi;
40 (`Bolum10`) yerinde: gece + T3, fener `B5_Fener`, final kutlaması.
- Eklenen sistemler: karanlık oda (12: `KaranlikOda`; `Dokunma.Gorunur` kapısı, ışık alanı + yanan fenerin konisi dışındaki nesneye
  dokunulmaz), `OdaLambasi` (ışık düğmesi tavan lambasını söndürür), başarı kutlaması (`IBasariKutlamasi` / `FinalKutlama`: bitiş panosu
  kutlama bitince açılır), son seviyede "Büyük final!" başlığı (bonus görünümü, ipucu ödülü yalnız bonus seviyede).
- **Gece görüşü** (2026-12-14, `Kamera/GeceGorusu`): gece seviyelerinde (33–40) ev kamerası IR kipine geçer: renk solar (hafif serin gri),
  bebek kamerası gibi aydınlık ve yumuşak (pozlama + gölge gaması, 2026-12-15), kenarda yuvarlak karartı, kumlanma yok, lambalar parlar; 0,4 sn geçiş + tık. Karanlık seviyelerde (35, 39) menzil kısa.
  Düşünce balonu efektsiz üst kamerada çizilir (renkli kalır). Sol altta ay simgeli "Gece görüşü" rozeti. Bölümden çıkınca kapanır.
- Yeni prefablar: `Esya/SutBardagi`, `Esya/KaranlikOda`, `Esya/OdaLambasi`, `Esya/FinalKutlama`. Etiket: süt `icecek`. Yakından bak: süt bardağı.

Sapmalar (35–40):
- **Seviye 36**: buzdolabı açılmıyor; pasta kazası yazı + çocuğun buzdolabına yaklaşmasıyla anlatılıyor.
- **Seviye 38**: ayıcık gizli çözümü kaldırıldı (L odada yer yoktu); komodin yanlış yer kaydı da kalktı.
- **Seviye 30 düzeltmesi**: ayak izleri 1,3 kat, boya koyu mavi, halı açık ton (izler okunur).

Sıradaki: §4.2 adım 3 (tam görünür eylem zinciri).

---
## Revize 6 — gerçek sıra (2026-12-20, kuşbakışı denetimi)

2026-12-20 Revize 6: belge bölümlere göre güncellendi (kuşbakışı denetimi). Kaynak: `Tasarim/LevelDesign_Rapor/tum_bolumler.json` (oyundaki `BolumListesi`, yeni plan 2026-12-15). Yukarıdaki § numaraları eski plan sırasıdır; oyundaki sıra ve gizli çözüm bu tablodadır. "Benzeri": konu aynı, bölüm yeni varlıkla yeniden kuruldu.

| # | Varlık | Konu | Gizli çözüm (bölümde) | Belgedeki tanım |
|---|---|---|---|---|
| 1 | `Bolum01` | Vazo | plastik bardak | §1 |
| 2 | `Bolum03` | Kedinin kuyruğu | kilitli sandıktaki fare | §2 |
| 3 | `Yp03_Sepet` | Şeker sepeti (örtü) | elma | §3 (Revize 6) |
| 4 | `Sv02` | Abajur şapka | kova | §4 |
| 5 | `Sv10` | Sabun kaydırak (radyo/dans) | yün çorap (bedelli: sabun + şampuan yükseğe) | §11 |
| 6 | `Yp06_Supurge` | Un yığınları (robot süpürge) | Kaptan Kedi (süpürgeye dokun) | yok (yeni plan) |
| 7 | `Bolum04` | Ruj / duvar | yok | §5 |
| 8 | `Bolum02` | İki priz | tencere | §8F |
| 9 | `Bolum07` | Çamur / halı | havlu | §9 |
| 10 | `Yp10_Kurutma` | Tıraş köpüğü (saç kurutma + baloncuk) | baloncuk şişesini ver ya da üfle | §6 benzeri |
| 11 | `Yn10_Araba` | Ocak düğmeleri (kurmalı araba) | yok | §10 |
| 12 | `Yp12_SepetBonus` | Bonus: oyuncak yağmuru | yok (bonus) | yok (yeni plan) |
| 13 | `Yn13_Kapi` | Aralık dış kapı | kargo paketi | §13 |
| 14 | `Yn12_Hediye` | Doğum günü hediyesi | sahte hediye (küplü kutu) | §12 |
| 15 | `Yp15_Deliller` | Delilleri karart (kavanoz) · **anne 23 sn** | yok | yok (yeni plan) |
| 16 | `Yp16_Bant` | Kurabiye operasyonu (koli bandı) | kurabiye adam; ya da gaz vanasını kapat | §16F (yeni sürüm) |
| 17 | `Sv18` | Sihirbaz şapkası + örtü | küp (şapkaya koyar) | §14 |
| 18 | `Yp18_Anahtar` | Pijamalı kaçak (anahtar kayıp) | yok | §22 benzeri |
| 19 | `Sv12` | Elma suyu değil | tencere | §19 |
| 20 | `Bolum08` | Akvaryum | akvaryum ışığını söndür | §17 |
| 21 | `Yp21_Camasir` | Kırmızı kazak (çamaşır) | karton kutu (bedelli: su vanası) | yok (yeni plan) |
| 22 | `Sv21` | Kimin terliği? | yok | §18 |
| 23 | `Sv23` | Pasta kreması · **anne 25 sn** | yok | §20 |
| 24 | `Sv24` | Zil çaldı (final) | yok | §24F |
| 25 | `Sv26` | Kürekle papatya | plaj topu | §25 |
| 26 | `Yp26_Kopuk` | Bonus: kedi yıkama | yok (bonus) | §26 benzeri |
| 27 | `Yp27_Hortum` | Daldaki top (hortum) | yok | yok (yeni plan) |
| 28 | `Yn28_Ucurtma` | Uçurtma | yok | §28 |
| 29 | `Yp29_Sebil` | Meyve suyu sebili | mamayı kedi kabına koy | yok (yeni plan) |
| 30 | `Yn30_Izler` | Ters Gün: mavi izler · **anne 20 sn** | yok | §30 |
| 31 | `Sv20` | Ayakkabı sulama | kedinin boş su kabı | §31 |
| 32 | `Sv32` | Yağmur (final) | yok | §32F |
| 33 | `Sv33` | Yer lav | yok | §33 |
| 34 | `Sv38` | Saat dokuz | akvaryum ışığını söndür | §34 |
| 35 | `Sv34` | Karanlıkta fener | ayıcık | §35 |
| 36 | `Yp36_Baba` | Baba uyuyor: gıcırtılı oyuncaklar | müzik kutusunu kur ve ver | §37 benzeri |
| 37 | `Yp37_Sut` | Gece pastası (süt) | yok | §36 benzeri |
| 38 | `Yp38_Gece` | Gece ördek denizaltı | ana vanayı kapat; ya da havlu | §15 benzeri |
| 39 | `Sv39` | Elektrik kesildi | yanan fener | §39 |
| 40 | `Yp40_Final` | İyi geceler (final) | saati 9'a getir | §40F |
