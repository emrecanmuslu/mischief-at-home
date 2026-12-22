# Mischief at Home: mağaza adı ve alt başlık araştırması (2026-12-22)

Bu yalnız bir araştırma. Hiçbir panele girilmedi, proje dosyalarına dokunulmadı, commit atılmadı. Ölçümler 2026-12-22'de şu kaynaklardan alındı:
- App Store ABD ve 11 ülke vitrininin **otomatik tamamlama önerileri** (Apple'ın herkese açık arama ipucu servisi)
- **Google Play otomatik tamamlama** (play.google.com'un kendi öneri isteği)
- **iTunes Search API**: bir aramada ilk 10'da çıkan uygulamalar ve puan sayıları
- App Store **Bulmaca listeleri**: ABD ve TR, ilk 100 ücretsiz ve ilk 100 hasılat
- ASO blogları ve Apple/Google kural sayfaları (bağlantılar en altta)

**Önemli sınır.** Hiçbir ücretsiz kaynak gerçek arama hacmi vermiyor. Raporda "hacim" diye geçen her şey **tahmin**. Dayandığı iki sinyal var:
1. Terim otomatik tamamlamada çıkıyor mu, kaçıncı sırada çıkıyor?
2. Arama sonuçlarının ilk 10'unda kaç dev uygulama var? Dev: 100 binden çok puanı olan uygulama.

Rekabet ölçüsü de kabadır.

---

## 1. Kısa sonuç

| | Öneri |
|---|---|
| **en ad** | `Mischief at Home: Brain Puzzle` (30/30) |
| **en alt başlık** | `Funny & tricky: stop the kid!` (29/30) |
| **en anahtar sözcük (100)** | `teaser,riddle,logic,physics,cozy,iq,test,mind,escape,room,prank,3d,decor,house,cat,family,offline` (97) |
| **tr ad** | `Mischief at Home: Zeka Oyunu` (28/30) |
| **tr alt başlık** | `Komik bulmaca: yaramazı durdur` (30/30) |
| **tr anahtar sözcük (100)** | `mantık,beyin,akıl,bilmece,fizik,kaçış,odası,yaramaz,şaka,eğlenceli,test,ev,dekorasyon,internetsiz` (97) |
| **Google Play başlığı (en)** | App Store'daki adın aynısı: `Mischief at Home: Brain Puzzle` |
| **Ek kazanım** | **en-GB yerelleştirmesi** eklenmeli. Türkiye, Almanya, Fransa, Meksika, Brezilya, Endonezya, Rusya, Kore ve Singapur vitrinlerinde İngilizce aramalar için ikinci bir 160 karakterlik alan açar. Bkz. §5.3 |

**Gerekçe:**
- "brain" ve "puzzle" iki mağazada da en çok tamamlanan oyun kökleri. "brain puzzle", Google Play'de "brain" yazınca çıkan ikinci öneri.
- ABD'de "brain puzzle" aramasının ilk 10'unda yalnız 2 dev uygulama var. Yeni bir oyun için "brain game" ya da "brain teaser" aramasından çok daha erişilebilir (orada 9 ve 6 dev var).
- Ad tek başına şu birleşimleri kapsar: "brain puzzle", "home puzzle", "mischief". Alt başlık şunları ekler: "tricky puzzle", "funny puzzle", "funny brain", "tricky brain".
- Anahtar sözcük alanı da şunları ekler: "brain teaser", "cozy puzzle", "physics puzzle", "logic puzzle", "home decor", "escape room".
- Kısacası "Cozy Puzzle" adını bırakmıyoruz. **"cozy puzzle" eşleşmesi gizli alandan zaten geliyor.** Görünür yere ise trafiği çok daha büyük olan "Brain" konuyor.

---

## 2. Benzer oyunların ad kalıpları

Adlar ve alt başlıklar ABD App Store sayfalarından alındı. Puan sayıları 2026-12-22 tarihlidir.

| Oyun | Ad | Alt başlık | Puan sayısı | Kalıp |
|---|---|---|---|---|
| Brain Test | Brain Test: Tricky Puzzles | Can you solve them all? | 1,50 M | marka + tür; alt başlık meydan okur |
| Braindom | Braindom: Brain Games Test Out | Solve Tricky Easy Mind Puzzles | 168 B | marka + tür yığını; alt başlık anahtar sözcük dizisi |
| Brain Who? | Brain Who? Tricky Riddle Tests | Who is? Game & Logic Puzzles | 182 B | aynı |
| Brain Out | Brain Out -Tricky riddle games | Can you pass it? | 249 B | marka + tür; alt başlık meydan okur |
| Brain Puzzle: Tricky Quest | Brain Puzzle: Tricky Quest | A Creative Brainstorming Game | 29 B | adın tamamı tür sözcüğü |
| Tricky Prank | Tricky Prank: Annoying Quest | From tiny clue to smart logic. | 12 B (2025) | tür + konu |
| Think Outside | Think Outside: Prank Puzzle | Solve annoying tricky puzzles | 0,75 B (2025) | marka + konu + tür |
| DOP | DOP: Draw One Part | Find the lost part & draw it! | 236 B | marka + mekanik; alt başlık nasıl oynandığını söyler |
| Save The Girl! | Save The Girl! | Can you help her escape? | 313 B | yalnız konu; alt başlık meydan okur |
| Love Balls | Love Balls | Draw lines and bump the balls! | 556 B | yalnız marka; alt başlık mekaniği söyler |
| Hide 'N Seek! | Hide 'N Seek! | Find or be found. Up to you! | 562 B | yalnız marka |
| A Little to the Left | A Little to the Left | Sort, Stack, Organize & Relax! | 6 B | yalnız marka; alt başlık fiil dizisi + "relax" |
| Parenting Choices | Parenting Choices | How to raise a baby right | 16 B | konu; 12+ |
| Baby Prank | Where's Your Daddy: Baby Prank | Daddy Escape 3d Hide n Seek | 1,4 B | konu + anahtar sözcük dizisi |
| Dodge the Prank! (JP: いたずらを避けろ！) | Dodge the Prank! | Brain out game | JP'de 9 B, 4+ | **konsepte en yakın oyun**: "yaramazlığı engelle" + "brain" sözcüğü |

Çıkarımlar:
1. **2018–2020'nin dev hiper-gündelik oyunları** (Love Balls, Hide 'N Seek, Save The Girl) **yalnız marka** adıyla büyüdü. Trafikleri reklam alımından geldi, mağaza aramasından değil. Bütçesiz organik çıkışta bu kalıp işe yaramaz. **(tahmin: o yıllardaki UA ekonomisine dayanıyor)**
2. **Arama trafiği alan "zekâ" oyunları** hep şu kalıbı kullanıyor: `Marka: Tricky / Brain + Puzzle / Riddle`. Kalıp ABD ve TR listelerinde hâlâ duruyor. Brain Test: Tricky Puzzles TR'de Bulmaca ilk 100'de 35. sırada.
3. **2026'nın yükselen bulmacaları ev temalı ve rahatlatıcı.** ABD ilk 100 ücretsiz Bulmaca listesinin ilk üç sırasında Tidy Room!, Meowdoku! ve Tidy House: Clean Room Sort var; ikisi ev temalı. Ad sözcüklerinde ilk sırada açık farkla "puzzle" geliyor (100 adın 30'unda). Bu, "ev + bulmaca" konusunun güncel olduğunu gösteriyor.
4. **Alt başlıklar iki türe ayrılıyor:**
   - meydan okuma ("Can you solve them all?", "Can you pass it?"): dönüşüm odaklı
   - anahtar sözcük dizisi ("Solve Tricky Easy Mind Puzzles"): trafik odaklı

   Önerimiz ikisinin karışımı: iki anahtar sözcük ve bir kanca.

---

## 3. Sözcük sözcük rekabet ve "hacim" değerlendirmesi (ABD)

"Hacim" sütunu **tahmin**dir: otomatik tamamlamada ne kadar erken ve ne kadar çok varyasyonla çıktığına bakıldı. "Dev" sütunu, iTunes Search API'deki ilk 10 sonuçta 100 binden çok puanı olan uygulama sayısıdır.

| Sözcük / öbek | Hacim (tahmin) | Dev (ilk 10) | Niyet uyumu | Not |
|---|---|---|---|---|
| brain game(s) | çok yüksek | 9 | iyi | Brain Test, Impulse ve Elevate'in alanı; yeni oyun bu aramada öne çıkamaz |
| brain teaser | yüksek | 6 | çok iyi | yine devler; anahtar sözcük alanında "teaser" olarak durur, ada "Brain" girince birleşir |
| **brain puzzle** | yüksek (Play'de "brain"den sonra 2. öneri) | **2** | çok iyi | **en iyi trafik/rekabet oranı**; ilk 10'daki öbür oyunlar 20–40 bin puanlık orta boy |
| tricky puzzle | orta-yüksek | **0** | çok iyi | rekabet zayıf; alt başlıktaki "tricky" + addaki "puzzle" birleşir |
| funny puzzle / funny brain | orta | 2 / **0** | iyi | Play'de "funny brain game", "funny puzzle games offline" önerileri var |
| riddle | orta-yüksek | 3 | orta | sözcük bilmecesi beklentisi var; oyunumuz fizik |
| cozy | yüksek ("cozy games") | — | orta | "cozy" kitlesi rahatlama bekler (ASMR, sıralama, dekorasyon). **Seviyelerde zaman baskısı varsa beklenti çelişir. (tahmin)** |
| cozy puzzle | düşük-orta | **0** | orta | sıradan bir "X: Cozy Puzzle" kalıbı. Otomatik tamamlamada 8 ayrı oyun "…: Cozy Puzzle(s)" adını taşıyor (Pofu Cats, Arrow Bloom, Gift Swap…); ad olarak ayırt edicilik sağlamaz |
| physics puzzle | orta | 2 | çok iyi | Play'de "physics puzzle games offline / for adults" önerileri var |
| logic puzzle | orta | — | iyi | "logic puzzles for adults" önde |
| escape room | yüksek | 0 | orta | oyunda "büyük kaçış" dünyası var; anahtar sözcük alanında durması yeterli |
| prank | yüksek | 3 | **zayıf** | ABD'de neredeyse tamamı şaka-arama/ses uygulaması. Yalnız "prank game(s)" uyuyor. Anahtar sözcükte ucuz (5 harf), adda olmaz |
| naughty | yüksek | — | **kötü** | ABD otomatik tamamlamasında yetişkin içerikli öneriler var ("naughty couples" vb.). **Kullanılmamalı** |
| mischief | çok düşük | 0 | marka | Büyük bir "Mischief" markası yok. Benzer adlı oyunlar küçük: Mischief & Motive: Logic Grid (2026-12-09, 0 puan), Mythic Mischief. Marka çakışması riski düşük. **Ticari marka taraması yapılmadı** |
| home | çok yüksek ama uygulama adları (Home Depot, Homescapes) | — | zayıf | adda marka parçası olarak duruyor; "home decor", "home puzzle" birleşimleri bedava |
| home decor / house decor game | yüksek | 4 (decor) | orta | Evim özelliği için; "decor" anahtar sözcük alanına |
| mom | yüksek ama uygulama adları (Momcozy, Momo) | — | zayıf | "mom simulator" ayrı ve 17+ ağırlıklı bir alt tür; değmez |
| kid / kids | çok yüksek ama **çocuk niyetli** | — | **riskli** | "kids games", "funny brain games for kids". §4'e bakın |
| baby / toddler | çok yüksek ama **ebeveyn takip uygulaması ve bebek oyunu** niyetli | 4 | **kötü + riskli** | "toddler games for 2 year olds" vb.; mevcut taslaktaki `toddler,baby` **çıkarılmalı** |
| iq, test | yüksek ("iq test") | — | iyi | genel sözcükler; "brain test" birleşimi de oluşur (marka adı değil, iki genel sözcük) |
| offline | yüksek | — | iyi | Play'de hemen her bulmaca aramasının sonuna "offline" ekleniyor |

---

## 4. "kid / baby / toddler" sözcükleri ve çocuk kategorisi riski

- **Apple 2.3.8:** "For Kids" ve "For Children" ifadeleri Kids kategorisine ayrılmış. 5.1.4 de genel kategorideki bir uygulamanın, adında, alt başlığında ya da açıklamasında çocuğu **asıl kitle** gibi gösteren ifade kullanamayacağını söylüyor. "stop the kid" oyundaki karakteri anlatır, kitleyi değil. **Düşük risk (tahmin).** Yine de "kid" sözcüğü bir kez, alt başlıkta geçsin; "kids" (çoğul, çocuk niyetli) hiç geçmesin.
- **Google Play Families politikası:** Konsolda ne seçilirse seçilsin, mağaza metnindeki **görsel ve terimler çocuğu hedefliyorsa** Google hedef kitle değerlendirmesini değiştirebilir. Ayrıca "çocuk hedeflenmiyorsa istemeden çekmediğinden emin ol, pazarlamanı kontrol edeceğiz" diyor. Bu yüzden Play başlığında ve kısa açıklamasında **kid/baby/toddler kullanılmamalı.** Önerilen Play kısa açıklaması "troublemaker" sözcüğünü kullanıyor.
- **Arama niyeti riski:** Apple'ın gizli anahtar sözcük alanında "toddler" ya da "baby" olursa oyun "toddler games for 2 year olds" gibi aramalarda çıkabilir.
  - Bu aramaları yapanlar ya ebeveyn ya da çocuk. İndirme dönüşümü düşük olur. **(tahmin)**
  - Gerçek çocuk oyuncu oranı artar. Bu, reklam/SDK açısından "karma kitle" yükümlülüklerini (COPPA, Families) gündeme getirebilir.
  - Öneri: **çıkarılsın.**
- **Öbür dillerdeki karşılıklar:**
  - tr "çocuk": otomatik tamamlamada "çocuk oyunları 3 4 yaş" çıkıyor. Anahtar sözcük alanına konmamalı.
  - zh "熊孩子" ve "益智": Singapur/Tayvan otomatik tamamlamasında yalnız okul öncesi eğitim uygulamaları çıkıyor.
  - ko "장난": "장난감" (oyuncak) önerisini getiriyor.
- **Yetişkin çağrışımı da var:**
  - tr "yaramaz": App Store TR aramasında ilk 10'da iki 18+ çift oyunu çıkıyor.
  - pt-BR "travessuras": öneri "jogo sem vergonha" ("utanmaz oyun").
  - en "naughty": §3'e bakın.

  Bu sözcükler **adda** kullanılmamalı. "yaramaz" Türkçede konuyu en iyi anlatan sözcük olduğu için tr'de yalnız alt başlıkta ("yaramazı") ve anahtar sözcük alanında duruyor.

---

## 5. Öneri: İngilizce

### 5.1 Üç seçenek

| | A. En çok trafik | **B. Önerilen (denge)** | C. En iyi dönüşüm |
|---|---|---|---|
| Ad | `Mischief at Home: Brain Puzzle` (30) | `Mischief at Home: Brain Puzzle` (30) | `Mischief at Home: Cozy Puzzle` (29) |
| Alt başlık | `Tricky teasers & funny riddles` (30) | `Funny & tricky: stop the kid!` (29) | `Outsmart the kid, save the day` (30) |
| Ad + alt başlıkta yakalanan aramalar | brain puzzle, brain teaser, brain riddle, tricky puzzle, tricky riddle, funny puzzle, funny riddle, home puzzle | brain puzzle, tricky puzzle, funny puzzle, funny brain, tricky brain, home puzzle (teaser, riddle ve cozy gizli alandan gelir) | cozy puzzle, home puzzle (brain, tricky ve funny gizli alana kalır) |
| Arama sonucunda kullanıcı ne görür? | yüzlerce benzerinden biri; konu görünmüyor | tür + ton + kanca: "zor ve komik, çocuğu durdur" | kanca çok net, sıcak; ama türü ("zekâ bulmacası") söylemiyor |
| Trafik (tahmin) | en yüksek | yükseğe yakın (A'dan yalnız alt başlıktaki teaser/riddle eksik, onlar da gizli alanda) | en düşük; "cozy puzzle" küçük bir arama, "Cozy Puzzle" adı da 8+ oyunda var |
| Dönüşüm (tahmin) | en düşük; "riddle" sözcük bilmecesi beklentisi doğurur | iyi | en iyi; görseller keçe/sıcak olduğu için ad ve ekran görüntüleri aynı şeyi söyler |
| Risk | yok | "kid": düşük (§4) | "cozy" beklentisi ile zaman baskısı çelişebilir; "kid": düşük |

**Tek öneri: B.**
- B, trafiğin büyük kısmını A ile aynı şekilde addaki "Brain Puzzle"dan alır.
- Alt başlığı hem anahtar sözcük (funny, tricky) hem kanca (stop the kid) olarak kullanır.
- A'daki "teaser/riddle" ve C'deki "cozy" sözcüklerini gizli alana koyar. Apple, ad, alt başlık ve anahtar sözcük alanındaki sözcükleri **aynı yerelleştirme içinde** kendisi birleştirir; bu yüzden "brain teaser" ve "cozy puzzle" eşleşmeleri korunur, yalnız ağırlıkları biraz düşer.

**Yayından sonra deneme:**
- Apple'ın Ürün Sayfası Optimizasyonu adı ve alt başlığı **sınamaz**; yalnız simge, ekran görüntüsü ve önizlemeyi sınar.
- Bu yüzden adı ilk sürümde doğru seçmek önemli.
- İlk 3–4 haftada App Store Connect › Analytics'te "App Store Search" kaynaklı gösterim ve dönüşüm izlenir. Dönüşüm zayıfsa sonraki sürümde alt başlık C'ninkiyle değiştirilir.

### 5.2 App Store anahtar sözcük alanı (en-US)

```
teaser,riddle,logic,physics,cozy,iq,test,mind,escape,room,prank,3d,decor,house,cat,family,offline
```
97/100. Kurallar:
- Virgülden sonra boşluk yok.
- Ad ve alt başlıktaki sözcükler yinelenmiyor (mischief, at, home, brain, puzzle, funny, tricky, stop, the, kid).
- Çoğul ekli biçim yok; Apple İngilizce çoğulu kendisi eşler.
- "game" ve "games" yok; kategori adı bedava indekslenir.
- Rakip markası yok.

Bu alanla oluşan başlıca birleşimler (tahmin):
- brain teaser
- cozy puzzle
- physics puzzle
- logic puzzle
- tricky riddle
- mind puzzle
- iq test, brain test
- escape room puzzle
- home decor, house puzzle
- 3d puzzle
- family puzzle
- offline puzzle
- prank puzzle
- cat puzzle

Taslaktan çıkarılanlar ve nedenleri:
- `toddler,baby`: çocuk niyeti ve risk (§4)
- `mom`: niyet uyumsuz
- `funny,brain,tricky`: artık ad ya da alt başlıkta geçiyor

### 5.3 Ek kazanım: en-GB yerelleştirmesi (ikinci İngilizce anahtar sözcük alanı)

AppTweak'in 2023 testlerine göre Apple, birçok vitrinde yerel dilin yanında **English (UK)** yerelleştirmesini de indeksliyor: Türkiye, Almanya, Fransa, Meksika, Brezilya, Endonezya, Rusya, Kore, Singapur, Tayvan. Türkiye ayrıca Fransızcayı da indeksliyor. **Liste 2023 tarihli; güncelliği doğrulanmalı (tahmin).**

Bizim paketimizde en-GB yok. Bu ülkelerde İngilizce arama yaygın; TR Bulmaca ilk 100'ün büyük kısmının adı İngilizce. Bir en-GB yerelleştirmesi eklenirse çeviri maliyeti olmadan şu alanlar kazanılır:

- Ad: `Mischief at Home: Brain Puzzle`
- Alt başlık: `Tricky teasers & funny riddles` (A seçeneğinin trafik alt başlığı; burada dönüşümden çok kapsam önemli)
- Anahtar sözcük:
  ```
  logic,physics,cozy,iq,test,mind,escape,room,prank,3d,decor,house,cat,family,offline,story,quest,mom
  ```
  99/100

Not: en-GB Birleşik Krallık'ta asıl dil olarak **görünür**. Açıklama en-US'tan kopyalanır.

### 5.4 ABD vitrini ve öbür dillerimiz

Aynı kaynağa göre ABD vitrini şu yerelleştirmeleri de indeksliyor: es-MX, ru, zh-Hans, fr, pt-BR, ko (ayrıca ar, zh-Hant, vi). Yani bizim es (Latin Amerika = es-MX) yerelleştirmemizin adı ve anahtar sözcükleri **ABD'de İspanyolca aramalarda da** çalışır. §7'deki es önerisi bunu gözetiyor.

Sözcükler yerelleştirmeler arasında **birleşmez**. Örneğin en-US'taki "cozy" ile es-MX'teki "puzzle" birleşip "cozy puzzle" eşleşmesi oluşturmaz.

### 5.5 Google Play (en)

- **Başlık:** `Mischief at Home: Brain Puzzle` (30). Play'de başlık en ağır alan.
- **Kısa açıklama:**
  ```
  Funny brain teasers & tricky physics puzzles: outsmart a tiny troublemaker!
  ```
  75/80. Play otomatik tamamlamasındaki "funny brain teasers", "tricky brain puzzles" ve "physics puzzle" önerilerini doğal cümlede topluyor. Çocuk terimi yok.
- **Uzun açıklama:** Play'de gizli anahtar sözcük alanı yok; aramaya uzun açıklama girer.
  - AppTweak, bir anahtar sözcüğün metindeki oranının %2,5–3 civarında tutulmasını öneriyor. **(üretici tavsiyesi, tahmin)**
  - Mevcut `play_en.md` kapanış paragrafında şu öbekler doğal cümlelerle birer ikişer kez geçmeli: "brain puzzle", "brain teasers", "tricky puzzles", "physics puzzle", "logic", "escape room", "cozy", "offline", "home decor".
  - Play'de en çok tamamlanan son ek "offline". Açıklamada "play offline" bir kez açıkça geçsin; oyun bunu gerçekten destekliyorsa.

---

## 6. Öneri: Türkçe

| Alan | Öneri | Gerekçe |
|---|---|---|
| Ad | `Mischief at Home: Zeka Oyunu` (28) | "zeka oyunu" iki mağazada da çok varyasyonla tamamlanıyor ("zeka oyunu internetsiz", "zeka oyunları büyükler için"). TR'de Brain Test bu aramada 1. sırada. **"zekâ" değil "zeka":** kullanıcılar şapkasız yazıyor. Apple'ın şapkayı eşleyip eşlemediği belgeli değil (tahmin), güvenli olan şapkasız yazmak |
| Alt başlık | `Komik bulmaca: yaramazı durdur` (30) | "bulmaca" TR'nin en büyük bulmaca kökü. "komik" ile "oyunu" birleşir ("komik oyun"). Kanca açık. **"Yaramaz Ev" adının neden bırakıldığı:** "yaramaz" otomatik tamamlamada yalnız "yaramaz kedi / bebek / çocuk" diye tamamlanıyor, aramada 18+ uygulamalar çıkıyor, "yaramaz ev" diye bir arama yok |
| Anahtar sözcük | `mantık,beyin,akıl,bilmece,fizik,kaçış,odası,yaramaz,şaka,eğlenceli,test,ev,dekorasyon,internetsiz` (97) | Birleşimler (tahmin): mantık oyunu, beyin oyunu, akıl oyunu, bilmece oyunu, fizik bulmaca, kaçış odası, kaçış oyunu, yaramaz…, şaka oyunu, eğlenceli oyun, beyin testi (ek eşlenirse), ev dekorasyon, internetsiz oyun. Türkçe ekleri Apple'ın kökle eşleyip eşlemediği belgeli değil; bu yüzden en çok aranan biçimler seçildi |
| Play başlığı | `Mischief at Home: Zeka Oyunu` | aynı |
| Play kısa açıklama | `Komik zeka oyunu ve fizik bulmacaları: yaramazın planını boz, evini döşe!` (73) | Play önerileri: "zeka oyunu", "bulmaca oyunları", "fizik bulmaca oyunları" |

Taslaktaki `çocuk,bebek,anne,baba,aile` sözcükleri çıkarıldı. "çocuk" ve "bebek" çocuk/bebek niyeti taşıyor (§4); "anne" ve "baba" aramalarında takip uygulamaları çıkıyor.

---

## 7. Öbür 9 dil: ad eki ve yerel arama sözcüğü

Mantık her dilde aynı:
- Marka başta Latin harfleriyle kalır, iki noktadan sonra **o dilde en çok aranan tür sözcüğü** gelir.
- Konu ve kanca alt başlığa, öbür kökler anahtar sözcük alanına gider.
- Kanıt: o ülkenin App Store ve Play otomatik tamamlaması (2026-12-22).
- Karakter sayıları ölçüldü.
- **Ana dili konuşan birine okutulması önerilir.**

| Dil | Önerilen ad (karakter) | Taslaktaki ek | Neden değişti / kaldı | Alt başlık önerisi | Anahtar sözcük alanına |
|---|---|---|---|---|---|
| de | `Mischief at Home: Denkspiel` (27) | Rätselspiel | "denkspiele" en zengin tamamlanan kök (kostenlos, offline, für Erwachsene). Almanca bileşik sözcük tek parça indekslenebilir; "Rätselspiel" yazılırsa "Rätsel" aramasına eşlenmeyebilir (tahmin). "Rätsel" alt başlıkta ayrı sözcük olarak durmalı | `Knifflige Rätsel, Logik & Spaß` (30) | knobeln, gehirnjogging, logikrätsel, physik, escape, lustig, offline |
| fr | `Mischief at Home: Casse-tête` (28) | Casse-tête | kalsın. "casse tete" en çok tamamlanan kök. Apple "-" işaretini boşluk sayar; aksanı eşlemesi beklenir (tahmin) | `Énigmes et jeu de réflexion` (27) | logique, cerveau, physique, évasion, drôle, maison, déco, hors-ligne |
| es (MX) | `Mischief at Home: Acertijos` (27) | Travesuras | "travesuras" yalnız "travesuras del elfo" diye tamamlanıyor; "acertijos" güçlü ("acertijos sin internet", "acertijos engañosos"). **es-MX ABD'de de indekslenir** | `Juego de ingenio y lógica` (25) | mentales, rompecabezas, física, escape, divertido, casa, decoración, sin, internet |
| pt-BR | `Mischief at Home: Enigmas` (25) | Travessuras | "travessuras" önerisi yetişkin çağrışımlı ("jogo sem vergonha"). "Quebra-Cabeça" sığmıyor (31). "enigma(s)" tamamlanıyor | `Jogo de lógica e raciocínio` (27) | quebra, cabeça, desafio, física, fuga, engraçado, casa, decoração, offline |
| id | `Mischief at Home: Asah Otak` (27) | Teka-Teki | "asah otak" en güçlü kök ("game asah otak offline", "asah otak kocak"). "teka teki" alt başlığa geçer | `Teka-teki lucu, game offline` (28) | logika, puzzle, fisika, kabur, rumah, dekorasi, kocak |
| ru | `Mischief at Home: Головоломка` (29) | Головоломка | kalsın. En çok tamamlanan kök ("головоломки без интернета", "для взрослых") | `Загадки на логику и квесты` (26) | без, интернета, физика, побег, смешные, дом, дизайн, iq |
| ja | `Mischief at Home: いたずら謎解き` (25) | いたずらパズル | "謎解き" en büyük kök (謎解きゲーム, 謎解き脱出). "いたずら" konuyu söylüyor ve aranıyor: "いたずらゲーム" var, konsepte en yakın rakip "いたずらを避けろ！" 9 bin puanlı ve 4+ | `ひらめき脳トレパズル` (10) | 脳トレ, 脱出, ひらめき, 物理, 暇つぶし, おうち, 模様替え, オフライン |
| ko | `Mischief at Home: 두뇌 퍼즐` (23) | 장난꾸러기 퍼즐 | "두뇌 게임" ve "두뇌퍼즐" önde; "장난" ise 장난전화 ve 장난감 (oyuncak) diye tamamlanıyor: çocuk ve şaka-uygulama niyeti | `방탈출 넌센스 두뇌 게임` (13) | 방탈출, 넌센스, 킬링타임, 집꾸미기, 물리, 오프라인 |
| zh-Hans | `Mischief at Home: 烧脑解谜` (22) | 熊孩子在家 | "熊孩子" Singapur/Tayvan'da yalnız okul öncesi uygulamaları getiriyor, oyun araması yok (Çin anakarasında yayın yok). "烧脑" ve "解谜" tamamlanıyor. zh-Hans ABD'de de indekslenir | `脑洞大开的趣味小游戏` | 益智 (dikkat: SG'de okul öncesi çağrışımı var), 密室逃脱, 物理, 脑洞, 装修 |

Japonca, Korece ve Çincede alt başlık 30 karakterin çok altında kalıyor. Bu dillerde boş kalan yer anahtar sözcüklerle doldurulabilir. Japon mağazasında alt başlığın sözcük dizisi gibi yazılması olağan.

---

## 8. Ekran görüntüleri için not (ad işiyle bağlantılı)

Appfigures, Haziran 2025'ten beri Apple'ın **ekran görüntüsü üst yazılarındaki metni de indekslediğini** bildiriyor. Phiture ve Yellowhead de aynısını yazıyor. **Apple bunu resmî olarak doğrulamadı (tahmin).**

`ekran_goruntusu_plani.md`'deki üst yazılarda "brain puzzle", "tricky", "physics" ve "cozy home" gibi sözcükler doğal cümle içinde birer kez geçerse, ad ve alt başlığın ağırlığını destekler. Sözcük dizisi gibi yazılmamalı.

---

## 9. Doğrulanacaklar / açık kalanlar

1. **Ticari marka:** "Mischief at Home" için USPTO, EUIPO ve TÜRKPATENT taraması yapılmadı. Mağazada çakışan büyük marka görülmedi.
2. **Gerçek arama hacmi:** Ücretsiz kaynaklarda yok. Hacmi en ucuz yoldan ölçmenin iki yolu var; ikisi de kullanıcı hesabı ister, bu çalışmada açılmadı:
   - **Apple Search Ads** hesabı, ücretsiz açılır; her terim için 5–100 arası "popularity" puanı verir.
   - Yayından sonra **Play Console › Store analysis › Search terms** raporu.
3. **Zaman baskısı:** "Birkaç saniyen var" ve "cozy" beklentisi bir arada duruyor. Seviyelerde gerçek bir süre baskısı varsa "cozy" sözcüğü yalnız gizli alanda kalmalı; öneri zaten böyle.
4. **en-GB ve ABD ikincil dil listeleri** 2023 tarihli üretici testlerine dayanıyor. App Store Connect'te deneme sözcüğüyle doğrulanabilir.
5. **Türkçe ek ve şapka eşlemesi:** "zekâ"/"zeka", "yaramaz"/"yaramazı" belgeli değil. Yayından sonra arama sırası kontrol edilmeli.
6. **Hesaplar:** Hiçbir hesaba girilmedi, hiçbir şey indirilmedi. Ölçümler herkese açık arama ve liste servislerine yapılan sorgular.

---

## 10. Kaynaklar

**Kurallar**
- Apple App Review Guidelines (2.3.7 ad 30 karakter ve anahtar sözcük kuralı; 2.3.8 "For Kids"; 1.3 Kids kategorisi; 5.1.4): https://developer.apple.com/app-store/review/guidelines/
- Apple, App Store araması (anahtar sözcük 100 karakter): https://developer.apple.com/app-store/search
- Apple Developer Forums, anahtar sözcük sınırının karakterle sayılması: https://developer.apple.com/forums/thread/705360
- Google Play meta veri politikası: https://support.google.com/googleplay/android-developer/answer/9898842
- Google Play mağaza girişi en iyi uygulamalar: https://support.google.com/googleplay/android-developer/answer/13393723
- Google Play Families politikası (çocuğu hedefleyen terim ve görseller): https://support.google.com/googleplay/android-developer/answer/9893335

**ASO yöntemleri (üretici blogları; kesin algoritma bilgisi değil)**
- AppTweak, iOS anahtar sözcük alanı (birleşim, çoğul, yineleme, bedava sözcükler): https://www.apptweak.com/en/aso-blog/how-to-optimize-your-ios-keyword-field
- AppTweak, App Store sıralama etkenleri: https://www.apptweak.com/en/aso-blog/app-store-ranking-factors
- AppTweak, çapraz yerelleştirme ve ülke başına indekslenen diller: https://www.apptweak.com/en/aso-blog/how-to-benefit-from-cross-localization-on-the-app-store
- Mobile Action, çapraz yerelleştirme: https://www.mobileaction.co/blog/app-store-cross-localization/
- Appfigures, ikincil yerelleştirmelerle anahtar sözcük listesini büyütmek: https://appfigures.com/resources/aso/extend-keyword-list
- AppTweak, Google Play ASO rehberi (başlık ağırlığı, kısa açıklama, %2,5–3 oran): https://www.apptweak.com/en/aso-blog/aso-for-google-play-app-store-optimization-guide-for-android
- AppTweak, Google Play sıralama etkenleri: https://www.apptweak.com/en/aso-blog/google-play-ranking-factors
- Appfigures, 2025 App Store algoritma değişikliği (ekran görüntüsü yazıları): https://appfigures.com/resources/guides/app-store-algorithm-update-2025
- SplitMetrics, App Store sıralama etkenleri (Eyl 2025): https://splitmetrics.com/blog/apple-app-store-ranking-factors/

**Pazar ve eğilim**
- PC Gamer, "cozy" etiketinin Steam'de 2024'ten beri %250+ büyümesi (PC; mobil için dolaylı): https://www.pcgamer.com/games/life-sim/are-we-in-the-cozy-gaming-gold-rush-era-cozy-has-grown-over-250-percent-on-steam-and-200-percent-in-my-inbox-since-2024/
- Naavik, niş alt türlerin mobil bulmaca pazarını değiştirmesi (2025: 9,7 milyar indirme): https://naavik.co/digest/how-niche-subgenres-are-reshaping-the-mobile-puzzle-market/
- Sensor Tower, State of Gaming 2026 özeti: https://gamedevreports.substack.com/p/sensor-tower-state-of-gaming-2026

**Rakip mağaza sayfaları (ABD)**
- Brain Test: Tricky Puzzles: https://apps.apple.com/us/app/id1486214495
- Braindom: https://apps.apple.com/us/app/id1513009813
- Brain Who?: https://apps.apple.com/us/app/id1526842079
- Brain Out: https://apps.apple.com/us/app/id1477841973
- Brain Puzzle: Tricky Quest: https://apps.apple.com/us/app/id6670789598
- Tricky Prank: Annoying Quest: https://apps.apple.com/us/app/id6746737173
- Think Outside: Prank Puzzle: https://apps.apple.com/us/app/id6754263225
- DOP: Draw One Part: https://apps.apple.com/us/app/id1504434984
- Save The Girl!: https://apps.apple.com/us/app/id1490384223
- Love Balls: https://apps.apple.com/us/app/id1348173937
- Hide 'N Seek!: https://apps.apple.com/us/app/id1491654968
- A Little to the Left: https://apps.apple.com/us/app/id1613352146
- Parenting Choices: https://apps.apple.com/us/app/id1523366362
- Where's Your Daddy: Baby Prank: https://apps.apple.com/us/app/id6497952672
- Dodge the Prank! / いたずらを避けろ！: https://apps.apple.com/jp/app/id1500882160
- Mischief & Motive: Logic Grid (ad benzerliği kontrolü): https://apps.apple.com/us/app/id6836890571
- Brain Test indirme/sıralama tahmini (AppGoblin, Similarweb; üçüncü taraf tahmini): https://appgoblin.info/apps/1486214495/keywords , https://www.similarweb.com/app/apple/1486214495

**Ham veri servisleri (2026-12-22 sorguları)**
- App Store otomatik tamamlama: `https://search.itunes.apple.com/WebObjects/MZSearchHints.woa/wa/hints?clientApplication=Software&term=…`. Vitrin, `X-Apple-Store-Front` başlığıyla seçildi: US, TR, DE, FR, MX, BR, ID, RU, JP, KR, SG, TW.
- Google Play otomatik tamamlama: `play.google.com/_/PlayStoreUi/data/batchexecute`, rpc `teXCtc`, hl/gl ülkeye göre.
- iTunes Search API (ilk 10'daki uygulamalar ve puan sayıları): https://itunes.apple.com/search?entity=software&country=us&term=…
- App Store Bulmaca listeleri (tür 7012): https://itunes.apple.com/us/rss/topfreeapplications/limit=200/genre=7012/json (ayrıca `topgrossingapplications` ve `/tr/`)
