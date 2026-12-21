# Mischief at Home — Level Design Rapor Paketi

Bu klasör, oyunu hiç görmemiş bir değerlendiricinin (insan ya da yapay zekâ) 120 bölümün **level design**'ını yorumlayabilmesi için hazırlandı. Puan veya tasarımcı yorumu içermez; yalnız oyunun kuralları ve her bölümün ölçülmüş verisi vardır.

**Yeniden üretme** (bölümler değişince, proje kökünden):
1. Unity'de menü **Yaramaz → Denetim → Kuşbakışı sayfaları** (Play'e girer, 120 bölümü kurar, `MischiefAtHome_Derleme/Kontrol/kusbakisi/` altına `kb_###.json/png`, `kam_###.png` (KAM 2'li bölümlerde `kam2_###.png`) yazar; denetim: `Loglar/KusBakisi.txt`).
2. `python -I Araclar/KusBakisi/sayfa.py <kusbakisi_klasoru> <cikis_klasoru>` (çizimli görseller ve dünya sayfaları).
3. `python -I Araclar/KusBakisi/rapor.py <kusbakisi_klasoru> <cikis_klasoru> [regresyon.txt…]` (bu klasör).

## Oyun nedir
- **Mobil (dikey ekran), fizik tabanlı bulmaca.** 2–3 yaşında afacan bir çocuk her bölümde bir **yaramazlık planı** kurar (vazoyu devirmek, unu dökmek, prize çatal sokmak…). Başının üstündeki düşünce balonu ve üstteki plan kartı planı gösterir.
- **Oyuncu çocuğa dokunmaz.** Evdeki eşyaları kullanarak çocuğu yönlendirir, dikkatini dağıtır ya da tehlikeyi kaldırır; amaç **kazayı önleyip yaramazlık planını zararsız bitirmek**.
- **Kamera:** odanın üst köşesindeki **sabit ev güvenlik kamerası**. Oyuncu kamerayı yatayda ±55° (bölüme göre) ve dikeyde 8–62° arasında çevirebilir, 2×'e kadar yakınlaştırabilir; konumu değişmez. Bazı bölümlerde **KAM 2** düğmesiyle ikinci kameraya geçilir: yan odaya bakan kamera ya da aynı odada ikinci bir açı (ör. Seviye 5, 19, 23, 78). Gece bölümlerinde görüntü gri **kızılötesi gece görüşüdür**; karanlık bölümlerde yalnız ışıklı yer görünür/dokunulur.
- **Kontroller:** dokun (çalıştır, aç/kapat, bas), basılı tutup **sürükle-bırak** (eşyayı taşı; yuvaya, çocuğa ya da yere bırak), iki parmakla **yakınlaştır**, sürükleyerek kamerayı çevir. Uzun dokunuş "Yakından bak": eşyanın adı ve yetenekleri gösterilir, oyun durur.

## Bölüm akışı ve kurallar
- **Akış:** yükleme ekranı → **plan anı** (çocuk kameraya bakıp hedefi gösterir; dokununca geçilir) → çocuk hedefine yürür/koşar/sinsice gider → hedefe yaklaşınca **ağır çekim sayacı** (genelde ~20 sn) başlar → oyuncu doğru hamleyi yaparsa çocuk planını değiştirir (sonraki **durum**) ya da sevinip bölüm biter; yapamazsa **komik kaza** (kaza panosu, "Yeniden dene").
- **Durum / adım sistemi:** bölüm, sıralı **durumlardan** oluşur. Her durumda çocuğun bir **hedefi** vardır; durumun **geçişleri** hangi oyuncu hamlesinin (eşya + yer + olay: koy/al/dokun/kır) neye yol açtığını söyler: sonraki durum, başarı ya da kaza. Yanlış yere koymak, kırmak ya da çocuğa uygunsuz eşya vermek kaza olabilir.
- **Erken adım kuralı:** sırası gelmemiş bir adım önceden yapılmışsa, sırası gelince yapılmış sayılır (oyuncu sırayı bozmakla cezalandırılmaz).
- **İpucu:** ipucu düğmesi sıradaki eksik adımı adım adım gösterir (eşya parlar, yeri gösterilir). İpucu kullanmak bir yıldız götürür; ilk kazadan sonra bir kez bedava ipucu.
- **Kaza:** çocuk hedefine varıp sayaç biterse ya da yanlış hamle yapılırsa olur. Çözümle ilgisiz bir eşya kırılırsa bölüm sürer ama "Temiz ev" yıldızı gider.
- **Anne sayacı (bazı bölümlerde):** anne/büyükanne gelene kadar süre vardır; süre kaza olmadan biterse başarı. Kapıdan girer.
- **Gizli bitiş:** çocuğun **asıl isteğini** bulmak (ör. ona uygun bir oyuncak vermek) bölümü ayrı, daha iyi bir yoldan bitirir ve bonus yıldız verir.
- **Bedelli çözüm (ör. şalteri indirmek):** bölümü bitirir ama "Temiz ev" yıldızını götürür (ev karanlıkta kalır, eşya harcanır).
- **Yıldızlar (en çok 3):** bitirmek 1 + ipucusuz +1 + **Temiz ev** (kaza yok, kırık yok, bedel yok) +1 + gizli çözüm +1; toplam 3'te sınırlanır. Sıralama puanı ayrıca **hız hedefine** (bölüm başına sn) göre hız payı verir.
- **Bölüm türleri:** Sıralı (adımlar sırayla), Zamanlı (bekleme süreleri), Zincirleme. Özel: **Ters Gün** (çocuğa yardım edilir), **Bonus** (kısa, farklı mekanik: ör. sepetle yakala).
- **Öğretim:** ilk bölümlerde bir eşya→yer adımı elle gösterilir.

## Mekanik sözlüğü (etkileşimli eşya türleri)
- **Acilir** — Açılır: kapak/kapı/çekmece; dokununca açılır-kapanır, içine eşya konabilir / *Openable: lid/door/drawer; tap to open-close, items can be stored inside*
- **AkisKonisi** — Basılı tut ve nişan al (saç kurutma makinesi, hortum) / *Hold and aim (hair dryer, hose)*
- **Akvaryum** — Akvaryum: balıklar yüzer; haftalık yemlik kapaktaki yerindeyken doğru renkli bölmesi açılınca balıklar beslenir (yanlış bölme = fazla yem, su bulanır); akvaryum ışığı kapanınca balıklar uyur; çocuğun hedefi olabilir / *Aquarium: fish swim; with the weekly feeder seated on the lid, opening today's colour compartment feeds them (wrong one = overfeeding, cloudy water); switching the tank light off puts the fish to sleep; can be the child's target*
- **B5_Toplayici** — - / *-*
- **CamurBirikintisi** — Çamur birikintisi (çocuğun hedefi) / *Mud puddle (child's target)*
- **DedektorNokta** — Dedektör noktası: metal dedektörüyle taranır, dokununca açılır / *Detector spot: scanned with the metal detector, tap to dig/open*
- **DokunEsya** — Dokunulur eşya: dokununca çalışır (radyo, lamba, priz, vana…) / *Tap item: tap to operate (radio, lamp, socket, valve…)*
- **DuvarSaati** — Duvar saati: kolları çevrilir / *Wall clock: hands can be turned*
- **Etkilesimli** — Etkileşimli nokta: çocuğun hedefi ya da adı geçen sabit eşya / *Interactive spot: the child's target or a named fixed object*
- **GurultuBari** — Gürültü barı: uyuyan kişi uyanmasın diye ses sınırı / *Noise bar: keep noise below the limit so the sleeper doesn't wake*
- **Hayvan** — Hayvan (kedi/köpek): oyuncağa ya da mamaya yönlendirilir / *Animal (cat/dog): can be lured with a toy or food*
- **IsikYansima** — Işık yansıması / gölge tiyatrosu / *Light reflection / shadow theatre*
- **KokuBulutu** — Koku bulutu: koku kaynağı vantilatör önüne konunca oluşur / *Smell cloud: appears when a smell source is put in front of a fan*
- **KosulBirlestir** — - / *-*
- **Ortu** — Örtü: çekilir/serilir / *Cloth/cover: can be pulled/spread*
- **RobotSupurge** — Robot süpürge: dokununca joystick ile sürülür / *Robot vacuum: tap, then drive with a joystick*
- **SepetYakala** — Sepetle yakala (bonus): düşen eşyalar sepetle tutulur / *Catch with a basket (bonus): catch falling items*
- **SuKaldirma** — Su kaldırma: tıpa tak, su doldur; dipteki eşya yüzer / *Buoyancy: plug the drain, fill with water; the item at the bottom floats up*
- **SurukleEsya** — Sürüklenir eşya: tutup taşınır, yuvaya/çocuğa/yere bırakılır / *Draggable item: pick up, carry, drop into a slot / onto the child / the floor*
- **Televizyon** — Televizyon: açılır, kanal değişir / *TV: switch on, change channel*
- **Yuva** — Yuva: eşyanın bırakılacağı yer (raf, sepet, masa üstü) / *Slot: a place where an item can be dropped (shelf, basket, table top)*

### Yakın-plan pencereler (mini oyunlar) ve özel mekanikler
- **Yakın-plan (keçe) pencere:** bazı eşyalara dokununca oyun durur, ekranın ortasında yakın-plan pencere açılır ve parmak hareketiyle küçük bir iş yapılır. Başarınca bölüm verisindeki **«dokun `eşya`→`olay`»** geçişi tetiklenir (ör. adım `1a: pompa (dokun/al)` → pompa penceresi başarıyla bitince `dokun sisme→sisirildi` geçişi). Ön koşulu sağlanmamışsa (ör. bardak musluğun altında değil) eşya sallanır, bir şey olmaz. Taşırma/devirme gibi başarısızlık ayrı olay verir (ör. `tasti`, `devrildi`). Adım tablosunda yeri yazmayan adım **(dokun/al)** = o eşyaya dokun (pencere açılır) ya da eşyayı al.
- Pencere türleri: **makas** (kesikli çizgi boyunca parmakla kes), **koli bandı** (bandı soldan sağa çek), **kadran** (ibreyi kilit dilimine çevir), **dolum** (basılı tut, sıvı yeşil banda gelince bırak; taşarsa başarısız), **vana / silme**, **pompa** (basıncı yeşil bantta tutarak şişir), **fermuar** (gece bölümlerinde yavaş çekilmezse gürültü yapar), **tornavida / vida** (sola çevirerek sök, sağa çevirerek sık), **kablo / fiş** (karışık kablolardan parlayan cihazın fişini çek), **buğu silme** (camdaki buğuyu sil, altındaki ipucu görünür), **tahtaya çizme** (ok çizerek yön göster), **frekans ayarlama** (radyo/telsiz kadranını hedef kanala getir; gizli kanal ve tuzak kanal olabilir), **denge kulesi** (telefonu eğerek ya da parmakla kuleyi süre dolana kadar devirmeden tut), **denge labirenti / kumbara labirenti** (2B labirent kutuyu eğerek eşyayı çıkışa götür; tuzak bilye gürültü yapar).
- **Kamera kaydı / geri sarma (6 bölüm):** bölüm başında 4 sn önceki kayıt kendiliğinden oynar (ör. kedi anahtarı bir yere saklar); bant sürüklenerek ileri-geri sarılır, **CANLI** ile oyuna dönülür, sol alttaki «KAYDI İZLE» ile yeniden izlenir. Kayıt sırasında çocuk görünmez (geçmişte orada değildi). Doğru saklanma yerine dokununca eşya çıkar; boş yerler yalnız zaman kaybettirir.
- **Gürültü barı:** uyuyan kişinin yanında ses sınırı; hızlı/gürültülü hamle barı doldurur, dolarsa kişi uyanır.

## Oda şekilleri
Her oda tipinin (Salon, Mutfak, Çocuk odası, Koridor, Banyo, Bahçe, Ebeveyn odası; Dünya 2/3'te kiler, balkon, veranda, plaj vb. de) dört şekli vardır: **A** dikdörtgen temel; **B/C/D** varyantlar — L tipi (köşe içeri girer), köşesi kesik (pah), cumba/niş/kiler (dışa cep), ada tezgâh, kahvaltı barı, merdiven, cam duşakabin, spa platformu, pergola gibi. L ve kesik şekiller içe açılır (oda köşesi içeri girer). Her bölüm dosyasında şeklin açıklaması yazar. Koordinatlar metre: **x sağ, z arka duvara doğru (+z arka), y yukarı.**

## Görsel lejantı (her bölümde tek görsel: solda kuşbakışı, sağda oyun kamerası)
- Sol: odanın tepeden ortografik görüntüsü (tavan 2,3 m'de kesilir). Gece bölümlerinde yalnız bu sol görüntü için ışık gündüze çekilir; sağdaki oyun kamerası karesi gece ışığında ve gece görüşü efektiyle çekilir. Üst bantta bölüm, oda, rota uzunluğu (ve varsa KAM 2, GECE, anne süresi).
- **Kırmızı rozet 1, 2, 3…** = ana yoldaki **durum hedefi** (çocuğun sırayla gittiği yer).
- **Mavi rozet 1a, 1b…** = oyuncunun o durumda yapacağı **adımlar** (eşya); **yeşil-turkuaz →1a** = o adımın **yeri** (eşyanın bırakılacağı/kullanılacağı yer); **yeşil-turkuaz h1, h2…** = o durumda **hayvanın yönlendirileceği yer** (ör. `1a,h2 yumak`: yumak 1. durumun adımı, 2. durumda da hayvanın hedefi).
- **Mor G** = gizli çözüm eşyası; **turuncu B** = bedelli çözüm eşyası (bedel ya da ışığı kesen çözüm, ör. şalter); **sarı A** = alternatif / ilerleme eşyası (ana yol ipucunda yok ama kaza dışı bir geçişte geçer); **gri** = dikkat dağıtıcı / serbest eşya; **küçük gri nokta** = görevle ilgisiz dolap kapağı/çekmece (etiketsiz).
- **Pembe Ç + ok** = çocuğun başlangıcı ve bakış yönü. **Kahve kare** = hayvan, **mor kare** = kişi (ok = bakış).
- **Mavi çizgi** = çocuğun yürüme rotası (başlangıç → sırayla durum hedefleri, yürünür zeminde).
- **Sarı yelpaze** = KAM 1'in ilk görüş alanının zemine izdüşümü, **turuncu yelpaze** = KAM 2'ninki; **K** kamera, **K2** ikinci kamera. **Soluk yeşil** = çocuğun yürüyebildiği zemin. **Kırmızı X** = kameradan görünmüyor (ölçüm). **Beyaz kesikli halka + "saklı"** = kap/örtü/dolap içinde bilerek saklı ya da başlangıçta görünmez (etkileşimle ortaya çıkar). **Turuncu kesik çizgi** = yan oda. **ANNE** = annenin gireceği kapı. Sol altta 1 m ölçek çubuğu.
- Sağ: oyun kamerasının bölüm başındaki görüntüsü (dikey telefon, 9:19,5); KAM 2'li bölümlerde üçüncü sütunda KAM 2'nin ilk görüntüsü.

## Dünyalar ve zorluk eğrisi
- **Dünya 1 "Ev Macerası" (Seviye 1–40):** tek ev, 5 bölüm × 8 seviye; 1–10 öğretim bölgesi (tek adımdan 2–3 adıma), gece bölümleri sonda (33–40), her 8'lik grubun sonu final.
- **Dünya 2 "Büyük Kaçış" (41–80):** yeni odalar (balkon, kiler, ebeveyn odası, çatı…), iki odalı bölümler (KAM 2), yeni mekanikler (koku bulutu, kablo, priz, vana…), 3–4 adımlı zincirler.
- **Dünya 3 "Kumsal Firarı" (81–120):** yazlık ev, veranda, plaj; su kaldırma, dedektör, ışık yansıması; en uzun zincirler ve gece finalleri.
- Her dünya 5 bölüm × 8 seviyedir; **her 8'lik grubun sonu genelde "Final"** (birden çok durum): Dünya 2'de 48, 56, 64, 72, 80; Dünya 3'te 88, 96, 104, 112, 120 (Dünya 1'de kimlik/başlıkta yalnız 40 "Final" adını taşır). Aralarda Bonus ve Ters Gün bölümleri.

## Değerlendirene sorular
Her bölüm için görsele ve tabloya bakarak:
1. **Okunabilirlik:** Çocuğun hedefi ve oyuncunun yapacağı adım ilk bakışta anlaşılır mı? Hedef ve adım eşyaları kameradan görünür, yeterince büyük mü?
2. **Akış:** Adımlar arası yürüme/sürükleme mantıklı mı? Gereksiz uzun yol, geri dönüş, ters yön var mı? Çocuğun başlangıcı mantıklı mı (hedefe dönük, kadrajda, ne çok yakın ne çok uzak)?
3. **Oda kullanımı:** Eşyalar tek köşeye mi yığılmış? Boş alan, oda şeklinin anlamlı kullanımı?
4. **Merak / keşif:** Gizli çözüm ve dikkat dağıtıcı eşyalar ilgi çekici mi, adil mi?
5. **Zorluk:** Dünya içindeki yerine uygun mu (önceki/sonraki bölümlere göre)?
6. **Öneri:** En fazla 2 somut düzeltme (eşyayı nereye taşı, başlangıcı nereye al, hangi adımı kısalt).

**Beklenen cevap biçimi** (bölüm başına bir satır; puanlar 1–5):

| bölüm | okunabilirlik | akış | oda kullanımı | merak | zorluk | öneri |
|---|---|---|---|---|---|---|
| 12 | 4 | 3 | 4 | 2 | 3 | kepçeyi tezgâhın soluna al; gizli çözüme bir ipucu nesnesi ekle |

## Dosyalar
- `D1/Sv001.md … D3/Sv120.md` — bölüm başına tam veri; `gorsel/Sv###.jpg` — bölüm görseli (adlar 3 haneli: alfabetik sıra = bölüm sırası).
- `tum_bolumler.json` — aynı veri makine okunur.
- `tum_bolumler_tek_dosya.md` — bu dosya + 120 bölüm tek dosyada; `d1_tek.md`, `d2_tek.md`, `d3_tek.md` — dünya başına.

---

# Mischief at Home — Level Design Report Pack (English copy)

This folder lets a reviewer who has never seen the game (human or AI) assess the **level design** of all 120 levels. It contains no scores or designer opinions — only the game rules and measured data per level. Per-level files are written in Turkish; field names are explained here.

**Regenerate** (from the project root): Unity menu **Yaramaz → Denetim → Kuşbakışı sayfaları**, then `python -I Araclar/KusBakisi/sayfa.py <kb_dir> <out_dir>` and `python -I Araclar/KusBakisi/rapor.py <kb_dir> <out_dir> [regression.txt…]`.

## The game
- **Mobile (portrait) physics puzzle.** A 2–3 year-old toddler hatches a **mischief plan** each level (knock over a vase, spill flour, poke a fork into a socket…), shown by a thought bubble and a plan card.
- **The player never touches the child.** They use household items to redirect, distract or remove the danger; the goal is to **prevent the accident and end the plan harmlessly**.
- **Camera:** a **fixed home security camera** in the room's upper corner. The player can pan about ±55° horizontally and 8–62° vertically, zoom up to 2×; the camera never moves. Some levels have a **CAM 2** button: a second camera looking into a side room, or a second angle of the same room (e.g. levels 5, 19, 23, 78). Night levels use grey **infrared night vision**; in dark levels only lit areas are visible/touchable.
- **Controls:** tap (operate, open/close, press), press-and-**drag & drop** (carry an item into a slot, onto the child or onto the floor), pinch to **zoom**, drag to pan. Long press = "Look closer" (name and abilities, game pauses).

## Level flow and rules
- **Flow:** loading screen → **plan moment** (child shows the target; tap to skip) → child walks/runs/sneaks to the target → near the target a **slow-motion timer** (~20 s) starts → the right move changes the child's plan (next **state**) or ends the level happily; otherwise a **comic accident** happens ("Try again").
- **State / step system:** a level is a chain of **states**. In each state the child has a **target**; the state's **transitions** say which player move (item + place + event: put/take/tap/break) leads to the next state, success, or an accident.
- **Early-step rule:** a step done before its turn counts when its turn comes.
- **Hint:** shows the next missing step (item glows, place is shown). Using a hint costs a star; one free hint after the first accident.
- **Accident:** the timer runs out at the target, or a wrong move. Breaking an unrelated item doesn't end the level but loses the "Clean house" star.
- **Mom timer (some levels):** survive until mom/grandma arrives through the door; no accident until then = success.
- **Secret ending:** finding the child's **real wish** (e.g. a suitable toy) ends the level via a better path and gives a bonus star.
- **Costly solution (e.g. flipping the breaker):** ends the level but loses the "Clean house" star.
- **Stars (max 3):** finish 1 + no hint +1 + **Clean house** (no accident, nothing broken, no cost) +1 + secret +1, capped at 3. Leaderboard score adds a speed bonus against a per-level **speed target** (s).
- **Level types:** Sequential, Timed, Chained. Special: **Reverse Day** (help the child), **Bonus** (short, different mechanic).

### Close-up windows (mini-games) and special mechanics
- **Close-up (felt) window:** tapping some items pauses the game and opens a close-up window with a small finger task. Success fires the level's **"tap `item`→`event`"** transition (e.g. step `1a: pompa (dokun/al)` = tap the pump; finishing the pump window fires `dokun sisme→sisirildi`). If a precondition is missing the item just wobbles. Failures emit their own events (e.g. `tasti` overflowed, `devrildi` toppled). A step with no destination, **(dokun/al)**, means tap the item (opens the window) or pick it up.
- Window types: **scissors** (cut along the dashed line), **packing tape** (pull left to right), **dial** (turn to the lock slice), **fill** (hold, release in the green band; overflow fails), **valve / wipe**, **pump** (keep pressure in the green band), **zipper** (noisy at night unless pulled slowly), **screwdriver / screw** (left to loosen, right to tighten), **cable / plug** (unplug the glowing device from a tangle), **steam wipe** (wipe fog, a clue appears), **board drawing** (draw an arrow), **frequency tuning** (tune the radio/walkie-talkie to the target channel; secret and trap channels may exist), **balance tower** (tilt the phone or drag to keep the tower up until time runs out), **balance / piggy-bank maze** (tilt a 2D maze box to bring the item out; a trap marble makes noise).
- **Camera recording / rewind (6 levels):** at start a 4-second recording plays (e.g. the cat hides the key); scrub the tape, tap **LIVE** to return, replay via "WATCH RECORDING". The child is hidden during playback. Tapping the right hiding place reveals the item; empty places only cost time.
- **Noise bar:** next to a sleeping person; fast/noisy moves fill it; if full, the person wakes up.

## Legend (one image per level: top view left, game camera right; CAM 2 levels add a third column)
- Top view: on night levels the light is raised to daylight for this left view only; the game-camera frame on the right is rendered with the night lighting and night-vision effect.
- **Red 1, 2, 3…** = state targets on the main path (where the child goes, in order). **Blue 1a, 1b…** = player steps (items) in that state; **teal →1a** = the step's destination; **teal h1, h2…** = where the animal is to be lured in that state (e.g. `1a,h2 yumak`). **Purple G** = secret-solution item; **orange B** = costly-solution item (cost or cuts the lights, e.g. the breaker); **yellow A** = alternative/progress item (not in the main-path hint but used by a non-accident transition); **grey** = distractor/free item; **small grey dot** = unrelated cabinet door/drawer (unlabelled).
- **Pink Ç + arrow** = child start and facing. **Brown square** = animal, **purple square** = person. **Blue line** = child's walking route through the targets. **Yellow fan** = CAM 1 initial view projected on the floor, **orange fan** = CAM 2's; **K** camera, **K2** second camera. **Faint green** = walkable floor. **Red X** = not visible from the camera (measured). **White dashed ring + "saklı"** = deliberately hidden inside a container/cover/cabinet or inactive at start (revealed by interaction). **Orange dashed** = side room. **ANNE** = the door mom enters. Bottom-left: 1 m scale bar.
- Coordinates in metres: **x right, z towards the back wall (+z back), y up.**

## Per-level file fields
Header (world, room + shape A–D, day/night, mom timer, speed target, new mechanic, automated solve time) · goal text TR/EN · **Steps table** (state #, what the child does, player steps with hint text, correct result, alternative/secret/cost/early transitions; [GİZLİ]/[BEDEL] first, alternatives grouped) · **Side states** (states off the main path with their steps and transitions) · **Accidents** · **Interactive items** (label = image label, id, type, role, x/z/y, visibility from the camera measured with 9 rays against visual meshes, in first frame, on-screen size in px at 1080×1920; "(KAM 2)" = measured from the second camera; "ölçülmedi" / "-" = not measured, e.g. cabinet doors; "saklı" = deliberately hidden; "başlangıçta saklı/inaktif" = appears through interaction) · child start and facing · camera (+ CAM 2 position/view) · people/animals · child's route length.

## World structure and difficulty curve
World 1 "House Adventure" (1–40, onboarding 1–10, night levels 33–40), World 2 "Great Escape" (41–80, new rooms, two-room levels, 3–4 step chains), World 3 "Beach Getaway" (81–120, summer house/beach, buoyancy, detector, light reflection; longest chains). Each world is 5 chapters × 8 levels; **each 8-level group usually ends with a "Final"** (World 2: 48, 56, 64, 72, 80; World 3: 88, 96, 104, 112, 120; in World 1 only level 40 carries "Final" in its id/title). Bonus and Reverse Day levels are mixed in. Files: `D1/Sv001.md … D3/Sv120.md`, images `gorsel/Sv###.jpg` (3-digit names).

## Questions for the reviewer
For each level: (1) **Readability** — are the child's target and the player's step clear at a glance, visible and big enough? (2) **Flow** — is walking/dragging between steps sensible, any needless long paths or backtracking; is the child's start sensible? (3) **Room use** — items piled in one corner, empty space, meaningful use of the room shape? (4) **Curiosity** — are secret solutions and distractors interesting and fair? (5) **Difficulty** — right for its place in the world? (6) **Suggestion** — at most 2 concrete fixes.

**Expected answer format** (one row per level, scores 1–5):

| level | readability | flow | room use | curiosity | difficulty | suggestion |
|---|---|---|---|---|---|---|
| 12 | 4 | 3 | 4 | 2 | 3 | move the ladle to the left of the counter; add a hint object for the secret |


---

# Dünya 1 — Ev Macerası (1–40)

## Seviye 1 — Çocuk vazoya gözünü dikti!

*EN:* The kid has an eye on the vase!

- **Dünya / World:** 1 · **Kimlik:** `Bolum01` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır · **Öğretim:** vazo → raf
- **Otomatik çözüm testi:** GEÇTİ · ~7 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Vazo kurtarıldı! / *The vase is saved!*

![Seviye 1 kuşbakışı ve oyun kamerası](gorsel/Sv001.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `vazo` hedefine koşar; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `vazo` → `raf` | koy `vazo`→`raf` ⇒ BAŞARI<br>koy `vazo`→`yuksek` ⇒ BAŞARI<br>koy `vazo`→`dolapKapali` ⇒ BAŞARI | koy `bardak`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 5

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kanepe` | Kanepe trambolin oldu, vazo uçtu! | The sofa became a trampoline, and the vase took off! | vazo |
| `yer` | Vazo top oldu: gol! | The vase became a ball: goal! | vazo |
| `alcak` | Çocuk uzanıp vazoyu kaptı, sevinçten havaya kaldırdı: çat! | The kid reached the vase and lifted it up in joy: crash! | vazo |
| `dolap` | Boyu yetti! Vazo dolaptan kapıldı, çat! | Tall enough! The vase got snatched from the cabinet. Crash! | vazo |
| `kirildi` | Çat! Vazo paramparça oldu. | Crash! The vase is in pieces. | vazo |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `vazo` | SurukleEsya | çocuğun hedefi | 0.90 | -0.60 | 0.97 | görünür (%100) | evet | 170 |
| G | `bardak` | SurukleEsya | gizli çözüm | 0.29 | -0.38 | 0.11 | görünür (%100) | evet | 87 |
| →1a | `raf` | Yuva | adımın yeri | 2.35 | 0.33 | 1.46 | görünür (%100) | evet | 65 |
|  | `defter` | SurukleEsya | dikkat dağıtıcı / serbest | -0.26 | -1.35 | 0.01 | görünür (%100) | evet | 258 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 2.25 | -1.30 | 0.47 | ölçülmedi | - | - |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | 0.42 | 0.30 | 0.09 | görünür (%100) | evet | 40 |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | -1.24 | 1.90 | 0.50 | görünür (%78) | hayır | 144 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | 0.02 | 1.90 | 0.51 | görünür (%100) | hayır | 134 |
|  | `yastik3` | SurukleEsya | dikkat dağıtıcı / serbest | 1.85 | 1.35 | 0.47 | çoğu örtülü (%33) | evet | 118 |

- **Çocuk başlangıcı:** x 0.80, z 2.15; bakış ön (−z) (178°); ilk hedefe açı 0°; elinde `PapatyaDemeti`
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 48° yatay / 22° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.1 m (kuş uçuşu 2.1 m)


---

## Seviye 2 — Kedi keyif yapıyor, çocuk sinsi sinsi yaklaşıyor!

*EN:* The cat is relaxing, the kid is sneaking up!

- **Dünya / World:** 1 · **Kimlik:** `Bolum03` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil C (köşe cumbası (2 pencere + L sedir)) · `CocukOdasi_C` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kedinin kuyruğu kurtuldu! / *The cat's tail is safe!*

![Seviye 2 kuşbakışı ve oyun kamerası](gorsel/Sv002.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kedi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `yumak` → `kule` | koy `yumak`→`kule` ⇒ durum `yukarida`<br>koy `yumak`→`yuksek` ⇒ durum `yukarida`<br>koy `fare`→`kule` ⇒ durum `yukarida` | koy `fare`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `fare`→`yuksek` ⇒ durum `yukarida` |
| 2 | `kedi` hedefine koşar; varınca başarı — plan: «Kedi yukarıda: yine de uzanmaya gidiyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 11

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yerde` | Kedi oyuncağa, çocuk kediye atladı: üçü birden yumak oldu! | The cat jumped at the toy, the kid at the cat: all three became one big ball of yarn! |  |
| `hali` | Yumak, kedi ve çocuk birbirine dolandı! | Yarn, cat and kid all tangled up! |  |
| `yatak` | Kedi yorganın altına daldı, çocuk da peşinden: yatak savaş alanı! | The cat dove under the blanket, the kid followed: the bed is a battlefield! |  |
| `komodin` | Kedi komodine sıçradı, çocuk da uzandı: lamba yere! | The cat jumped on the nightstand, the kid reached too: lamp down! | lamba |
| `kuyruk` | Çocuk kedinin kuyruğunu yakaladı: kedi tısladı, kaçtı, çocuk popo üstü oturdu! | The kid grabbed the cat's tail: hiss, the cat ran off, and the kid landed bottom-first! |  |
| `alcak` | Kedi oyuncağın peşinden sıçradı, çocuk da kedinin: yakalandı! | The cat leapt after the toy, the kid after the cat: caught! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `kedi` | Hayvan | çocuğun hedefi | -0.25 | 0.85 | 0.16 | görünür (%100) | evet | 195 |
| 1a | `yumak` | SurukleEsya | oyuncu adımı | 1.67 | -0.69 | 0.53 | görünür (%100) | hayır | 104 |
| G | `fare` | SurukleEsya | gizli çözüm | -1.53 | 1.59 | 0.08 | saklı (oyuncakKutusu/DuvarOn içinde/altında; açılınca/kaldırılınca görünür) | hayır | 80 |
| →1a | `kule` | Yuva | adımın yeri | 0.30 | 1.70 | 1.50 | görünür (%100) | hayır | 109 |
|  | `anahtar` | SurukleEsya | dikkat dağıtıcı / serbest | 1.37 | 1.33 | 0.36 | saklı (yatakYastigi/Model içinde/altında; açılınca/kaldırılınca görünür) | evet | 49 |
|  | `defter` | SurukleEsya | dikkat dağıtıcı / serbest | -0.91 | -1.00 | 0.01 | görünür (%100) | evet | 313 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.65 | -0.50 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | -0.50 | 0.19 | ölçülmedi | - | - |
|  | `lamba` | SurukleEsya | dikkat dağıtıcı / serbest | 1.78 | -0.38 | 0.64 | görünür (%100) | hayır | 135 |
|  | `oyuncakKutusu` | DokunEsya | dikkat dağıtıcı / serbest | -1.55 | 1.55 | 0.17 | görünür (%100) | hayır | 226 |
|  | `yatakYastigi` | SurukleEsya | dikkat dağıtıcı / serbest | 1.38 | 1.37 | 0.47 | görünür (%100) | evet | 240 |

- **Çocuk başlangıcı:** x -0.65, z -1.40; bakış arka (+z) (11°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 47° yatay / 48° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -0.2, z 0.8)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.9 m (kuş uçuşu 1.9 m)


---

## Seviye 3 — Şeker sepeti masada: çocuk ona koşuyor!

*EN:* The candy basket is on the table: the kid is heading for it!

- **Dünya / World:** 1 · **Kimlik:** `Yp03_Sepet` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Hop, sepet kayboldu! Şekerler örtünün altında güvende. / *Poof, the basket vanished! The candy is safe under the cloth.*

![Seviye 3 kuşbakışı ve oyun kamerası](gorsel/Sv003.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sepet` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `ortu` → `sepet` «Duvardaki örtüyü tut, sepetin üstüne bırak: göremediği şekere koşamaz!» | koy `ortu`→`sepet` ⇒ durum `sasirdi` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kup1` hedefine gider; varınca başarı — plan: «Sepet nereye kayboldu? Neyse, küple oynar!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sekerSacti` | Sepeti kaptı, devirdi: şekerler mutfağa yağdı! | He grabbed the basket and tipped it: candy rained all over the kitchen! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,→1a | `sepet` | Etkilesimli | çocuğun hedefi | -0.70 | -0.40 | 0.87 | görünür (%100) | evet | 193 |
| 1a | `ortu` | Ortu | oyuncu adımı | 1.40 | 2.22 | 1.48 | görünür (%56) | evet | 141 |
| 2 | `kup1` | SurukleEsya | çocuğun hedefi | 0.30 | -0.60 | 0.09 | görünür (%100) | evet | 97 |
| G | `elma` | SurukleEsya | gizli çözüm | 1.97 | 1.09 | 0.40 | dolap/çekmece içinde | evet | 27 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_0` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.68 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_1` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.35 | 0.43 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |
|  | `tencere` | SurukleEsya | dikkat dağıtıcı / serbest | -0.35 | 2.12 | 1.64 | görünür (%100) | hayır | 103 |
|  | `un` | SurukleEsya | dikkat dağıtıcı / serbest | 0.12 | 2.11 | 1.70 | görünür (%100) | hayır | 94 |

- **Çocuk başlangıcı:** x 1.93, z -0.60; bakış sol (−x) (274°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 55° yatay / 23° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.0 m (kuş uçuşu 2.0 m)


---

## Seviye 4 — Gözü masa lambasında: abajuru şapka yapacak!

*EN:* Eyes on the desk lamp: the shade's going to be a hat!

- **Dünya / World:** 1 · **Kimlik:** `Sv02` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil C (cumba (sağ duvar ön parçası, 3 pencere + sedir)) · `Salon_C` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çizgi film kazandı, lamba kurtuldu! / *Cartoon wins, lamp survives!*

![Seviye 4 kuşbakışı ve oyun kamerası](gorsel/Sv004.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `lamba` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `pil` → `kumandaPil` «Masadaki pili kumandanın arkasına tak.»<br>1b: `kumanda` (dokun/al) «Kumandaya dokun: çizgi film başlasın!» | dokun `kumanda`→`calisti` ⇒ durum `cizgifilm` | koy `lamba`→`raf` ⇒ BAŞARI [BEDEL]<br>koy `lamba`→`yuksek` ⇒ BAŞARI [BEDEL]<br>koy `lamba`→`dolapKapali` ⇒ BAŞARI [BEDEL]<br>koy `kova`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `tv` hedefine koşar; varınca başarı — plan: «Çizgi film başladı: lamba unutuldu!» | «Çizgi film başladı: arkana yaslan, izle!» | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 7

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `lamba` | Abajuru kafasına geçirdi: "Şapkam!" Lamba yere, çat! | Shade on their head: "My hat!" Lamp hits the floor, crash! | lamba |
| `alcak` | Lamba eline yetti: abajur şapka oldu, gövdesi yere uçtu! | Lamp in reach: shade became a hat, base hit the floor! | lamba |
| `kanepe` | Lambalı kanepe trambolini: hop hop, lamba uçtu! | Lamp-couch trampoline: hop hop, lamp flew! | lamba |
| `kirildi` | Çat! Masa lambası paramparça. | Crack! Desk lamp smashed to pieces. | lamba |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,B | `lamba` | SurukleEsya | bedelli çözüm | 1.68 | 0.84 | 0.64 | görünür (%100) | evet | 106 |
| 1a | `pil` | SurukleEsya | oyuncu adımı | 0.38 | -0.98 | 0.74 | görünür (%100) | evet | 58 |
| 1b | `kumanda` | SurukleEsya | oyuncu adımı | -0.10 | -0.82 | 0.74 | görünür (%100) | evet | 103 |
| 2 | `tv` | Televizyon | çocuğun hedefi | -0.45 | 2.26 | 0.58 | görünür (%100) | hayır | 323 |
| A | `raf` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 2.35 | 0.33 | 1.46 | görünür (%100) | evet | 65 |
| G | `kova` | SurukleEsya | gizli çözüm | 0.26 | 1.49 | 0.14 | görünür (%100) | hayır | 86 |
| →1a | `kumandaPil` | Yuva | adımın yeri | -0.04 | -0.80 | 0.75 | görünür (%100) | evet | 92 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 2.25 | -1.40 | 0.47 | ölçülmedi | - | - |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.55 | 0.75 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.55 | 0.75 | 0.19 | ölçülmedi | - | - |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | 0.75 | 0.10 | 0.09 | görünür (%78) | evet | 50 |
|  | `tvCekmece` | Acilir | dikkat dağıtıcı / serbest | -0.15 | 2.22 | 0.28 | ölçülmedi | - | - |
|  | `tvCekmeceSol` | Acilir | dikkat dağıtıcı / serbest | -0.75 | 2.22 | 0.28 | ölçülmedi | - | - |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | -1.93 | -0.29 | 0.50 | görünür (%56) | hayır | 241 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | -1.93 | 0.97 | 0.47 | görünür (%89) | hayır | 180 |

- **Çocuk başlangıcı:** x -1.00, z -2.20; bakış arka-sağ (42°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 65° yatay / 39° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.5 m (kuş uçuşu 4.9 m)


---

## Seviye 5 — Çocuk sabunla banyoyu kaydırak yapacak!

*EN:* The kid is turning the bathroom into a slide with soap!

- **Dünya / World:** 1 · **Kimlik:** `Sv10` · **Tür:** Zincirleme
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Pist kupkuru, dans kralı sahnede! / *Floor bone-dry, dance king on stage!*

![Seviye 5 kuşbakışı ve oyun kamerası](gorsel/Sv005.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sabun` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `radyo` (dokun/al) | dokun `radyo`→`calisti` ⇒ durum `dans` | koy `corap`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `corap`→`yer` ⇒ BAŞARI [GİZLİ]<br>koy `sabun`→`aynaIci`/`aynaKapali`/`banyoRafi`/`yuksek` ⇒ durum `sampuan` |
| 2 | `radyo` hedefine koşar; varınca başarı — plan: «Müzik başladı: banyo dans pisti oldu!» | «Dans başladı: arkana yaslan, izle!» | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `sampuan` | `sampuan` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Sabun yukarıda: şimdi küvetteki şampuana gidiyor!» | a: `radyo` (dokun/al) | koy `sampuan`→`aynaIci` ⇒ BAŞARI [BEDEL]<br>koy `sampuan`→`aynaKapali` ⇒ BAŞARI [BEDEL]<br>koy `sampuan`→`banyoRafi` ⇒ BAŞARI [BEDEL]<br>koy `sampuan`→`yuksek` ⇒ BAŞARI [BEDEL]<br>koy `corap`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `corap`→`yer` ⇒ BAŞARI [GİZLİ]<br>dokun `radyo`→`calisti` ⇒ durum `dans` |

*Yanlış hamleyle kaza veren geçiş sayısı:* 24

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kaydirak` | Sabunu yere sürttü: banyo buz pisti oldu, popo üstü vınnn! | Rubbed the soap on the floor: bathroom turned ice rink, bottom-first vroom! |  |
| `sampuanKaydirak` | Şampuanı yere boşalttı: köpüklü kaydırak açıldı, bal kokulu vınnn! | Emptied the shampoo on the floor: foamy slide, honey-scented vroom! | sampuan |
| `sepet` | Sabun sepette: çoraplarla ayakkabı cilası yaptı, yer pırıl pırıl kaygan! | Soap in the basket: polished the floor with socks, now it's shiny and slippery! |  |
| `kuvet` | Sabun küvette: küvet kaydırak oldu, kıyafetle içine daldı! | Soap in the tub: tub became a slide, dove in fully clothed! |  |
| `klozet` | Sabun klozet kapağında: kapak kızak oldu, sabun suya cup! | Soap on the toilet lid: lid became a sled, soap plop into the water! |  |
| `lavabo` | Lavabo dolabında çocuk kilidi yok: kapak açıldı, sabun piste çıktı! | No child lock on the sink cabinet: door popped open, soap hit the rink! |  |
| `alcak` | Sabun tam boyunda: kaptı, sürttü, kendi kendine paten kaydı! | Soap in reach: grabbed, rubbed, and skated right off! |  |
| `cocuk` | Sabunu eline verdin: teşekkür edip yeri cilaladı, sonra kaydı! | You gave them the soap: they thanked you, polished the floor, then slipped! |  |
| `sampuanAlcak` | Şampuanı kaptı, sıktı: köpükten pist, bal kokulu kaydırak! | Grabbed and squeezed the shampoo: foam rink, honey-scented slide! | sampuan |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `sabun` | SurukleEsya | çocuğun hedefi | 1.36 | -0.17 | 0.85 | görünür (%100) | evet | 65 |
| 1a,2 | `radyo` | SurukleEsya | çocuğun hedefi | -1.12 | 1.36 | 0.90 | görünür (%100) | hayır | 113 |
| A | `aynaIci` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.37 | 0.05 | 1.31 | dolap/çekmece içinde | evet | 122 |
| A | `banyoRafi` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.35 | 0.95 | 1.56 | görünür (%100) | evet | 94 |
| B | `sampuan` | SurukleEsya | bedelli çözüm | 0.05 | 1.20 | 0.22 | görünür (%56) | hayır | 98 |
| G | `corap` | SurukleEsya | gizli çözüm | -1.18 | 0.59 | 0.52 | görünür (%100) | hayır | 154 |
|  | `aynaDolabi` | Acilir | dikkat dağıtıcı / serbest | 1.37 | 0.05 | 1.55 | ölçülmedi | - | - |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | 1.22 | 0.05 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | 0.99 | 0.21 | 0.40 | ölçülmedi | - | - |
|  | `ordek` | SurukleEsya | dikkat dağıtıcı / serbest | 1.10 | 1.08 | 0.18 | saklı (Kuvet içinde/altında; açılınca/kaldırılınca görünür) | evet | 77 |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | 0.50 | 0.42 | 0.02 | görünür (%100) | evet | 350 |

- **Çocuk başlangıcı:** x 0.00, z -1.05; bakış arka-sağ (57°); ilk hedefe açı 0°
- **Kamera:** x -0.62, y 2.40, z -1.35; bakış 46° yatay / 47° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.0 m (kuş uçuşu 3.0 m)


---

## Seviye 6 — Yerde un yığınları: çocuk içine yuvarlanacak!

*EN:* Flour piles on the floor: the kid wants to roll in them!

- **Dünya / World:** 1 · **Kimlik:** `Yp06_Supurge` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil C (kiler nişi (sağ duvar, raflar + kavanozlar)) · `Mutfak_C` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~4 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Hüüüp! Robot süpürge unları yuttu, fayans pırıl pırıl! / *Whoosh! The robot vacuum gobbled up the flour, the floor is sparkling!*

![Seviye 6 kuşbakışı ve oyun kamerası](gorsel/Sv006.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `un2` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `supurge` (dokun/al) «Köşedeki robot süpürgeye dokun, ekranın altına basıp sürerek unları süpür!» | dokun `supurge`→`temizledi` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `unFirtinasi` | Pufff! Una daldı: mutfak kar fırtınası, çocuk kardan adam! | Poof! Dove into the flour: a kitchen blizzard, the kid is a snowman! |  |
| `carpti` | Bam! Süpürge çocuğa çarptı, un bulutu havaya uçtu! | Bam! The vacuum bumped the kid, a flour cloud went flying! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `un2` | Etkilesimli | çocuğun hedefi | -0.46 | -0.77 | 0.06 | görünür (%100) | evet | 150 |
| 1a,G | `supurge` | RobotSupurge | gizli çözüm | 1.75 | -1.75 | 0.06 | görünür (%100) | evet | 160 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_0` | Acilir | dikkat dağıtıcı / serbest | 0.92 | -0.57 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | -0.57 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_0` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.68 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_1` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.35 | 0.43 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.60 | -1.49 | 0.16 | görünür (%100) | hayır | 313 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.16 | ölçülmedi | - | - |
|  | `un` | SurukleEsya | dikkat dağıtıcı / serbest | -0.30 | 0.85 | 0.15 | görünür (%100) | hayır | 109 |

- **Çocuk başlangıcı:** x 1.95, z -0.20; bakış sol (−x) (257°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 70° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.6, z -1.5)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.6 m (kuş uçuşu 2.1 m)


---

## Seviye 7 — Annenin ruju elinde, gözü bembeyaz duvarda!

*EN:* Mom's lipstick in hand, eyes on the white wall!

- **Dünya / World:** 1 · **Kimlik:** `Bolum04` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil A (dikdörtgen temel oda) · `Koridor` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 24 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~17 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Duvar tertemiz, küçük ressam mutlu! / *Clean wall, happy little artist!*

![Seviye 7 kuşbakışı ve oyun kamerası](gorsel/Sv007.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `cizimYeri` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Ruj elinde: bembeyaz duvara resim yapacak!» | 1a: `defter` → `cizimYeri` «Defteri çocuğa ver ya da sarı çerçeveye as.» | koy `defter`→`cizimYeri` ⇒ durum `kagit` | koy `defter`→`cocuk` ⇒ durum `kagitYer`<br>koy `boyaKalemi`→`cocuk` ⇒ durum `kalemVar` |
| 2 | `cizimYeri` hedefine gider; varınca başarı (20 sn) — plan: «Kâğıt asılı: rujla resim yapacak!» | 2a: `boyaKalemi` → `cocuk` «Yerdeki boya kalemlerini çocuğa ver: ruj da kurtulsun.» | koy `boyaKalemi`→`cocuk` ⇒ durum `resim` | - |
| 3 | `cizimYeri` hedefine koşar; varınca başarı — plan: «Kâğıt ve kalem hazır: resim yapıyor!» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `kalemVar` | `cizimYeri` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kalemler elinde: yine duvara çizecek!» | a: `defter` → `cizimYeri` «Defteri çocuğa ver ya da sarı çerçeveye as.» | koy `defter`→`cocuk` ⇒ BAŞARI<br>koy `defter`→`cizimYeri` ⇒ durum `resim` |
| `kagitYer` | `defter` hedefine gider; varınca başarı (20 sn) — plan: «Defteri yere açtı: rujla resim yapacak!» | a: `boyaKalemi` → `cocuk` «Yerdeki boya kalemlerini çocuğa ver: ruj da kurtulsun.» | koy `boyaKalemi`→`cocuk` ⇒ BAŞARI |

*Yanlış hamleyle kaza veren geçiş sayısı:* 4

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `duvar` | Ruj duvarla buluştu: koridorda kocaman kırmızı bir güneş doğdu! | Lipstick met the wall: a giant red sun rose in the hallway! |  |
| `duvarKalem` | Boya kalemleri elinde, kâğıt yok: duvar gökkuşağı oldu! | Crayons in hand, no paper: the wall turned into a rainbow! |  |
| `elCantasi` | Annenin çantasından pudra fışkırdı: koridor pembe bulut, çocuk palyaço! | Powder burst from Mom's bag: a pink cloud in the hallway and a little clown! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,→1a,2,3 | `cizimYeri` | Yuva | çocuğun hedefi | 1.19 | 0.75 | 0.62 | görünür (%100) | evet | 170 |
| 1a | `defter` | SurukleEsya | oyuncu adımı | 0.94 | 1.86 | 0.82 | görünür (%100) | hayır | 155 |
| 2a | `boyaKalemi` | SurukleEsya | oyuncu adımı | 0.78 | -0.35 | 0.02 | görünür (%100) | evet | 104 |
|  | `ayakkabiKutusu` | DokunEsya | dikkat dağıtıcı / serbest | 1.00 | -1.75 | 0.62 | görünür (%100) | hayır | 252 |
|  | `babaTerlik` | SurukleEsya | dikkat dağıtıcı / serbest | -0.71 | 1.90 | 0.06 | görünür (%100) | hayır | 113 |
|  | `elCantasi` | SurukleEsya | dikkat dağıtıcı / serbest | 0.93 | 1.42 | 0.95 | görünür (%100) | hayır | 111 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `sirtCantasi` | DokunEsya | dikkat dağıtıcı / serbest | 1.08 | -0.75 | 1.32 | görünür (%89) | evet | 320 |
|  | `terlik1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.35 | 1.00 | 0.05 | görünür (%100) | hayır | 100 |
|  | `terlik2` | SurukleEsya | dikkat dağıtıcı / serbest | -0.18 | 1.12 | 0.05 | görünür (%100) | hayır | 96 |
|  | `topuklu` | SurukleEsya | dikkat dağıtıcı / serbest | 1.00 | -1.76 | 0.62 | görünür (%44) | hayır | 157 |

- **Çocuk başlangıcı:** x 0.45, z -1.75; bakış arka (+z) (16°); ilk hedefe açı 0°; elinde `KrdRuj`
- **Kamera:** x -0.75, y 2.40, z -2.15; bakış 49° yatay / 42° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.6 m (kuş uçuşu 1.6 m)


---

## Seviye 8 — Elinde çatal, gözü prizde!

*EN:* Fork in hand, eyes on the socket!

- **Dünya / World:** 1 · **Kimlik:** `Bolum02` · **Tür:** Zincirleme
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Prizler güvende! / *The sockets are safe!*

![Seviye 8 kuşbakışı ve oyun kamerası](gorsel/Sv008.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `prizA` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `anahtar` → `kilit` «Kanepe yastığının altındaki anahtarı dolabın kilitli üst çekmecesine götür.»<br>1b: `kapak1\|kapak2` → `prizA` «Çekmecedeki priz kapağını çocuğun gittiği prize tak.» | koy `*`→`prizA` ⇒ durum `prizB` | koy `tencere`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `salter`→`kapali` ⇒ BAŞARI [BEDEL]<br>koy `*`→`prizB` ⇒ durum `prizAKos` |
| 2 | `prizB` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Şimdi öbür prize gidiyor!» | 2a: `kapak1\|kapak2` → `prizB` «Öbür kapağı da diğer prize tak.» | koy `*`→`prizB` ⇒ BAŞARI | koy `tencere`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `salter`→`kapali` ⇒ BAŞARI [BEDEL] |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `prizAKos` | `prizA` hedefine koşar; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Öbür priz kapandı: kendi prizine koşuyor!» | a: `kapak1\|kapak2` → `prizA` «Öbür kapağı da çocuğun koştuğu prize tak.» | koy `*`→`prizA` ⇒ BAŞARI<br>koy `tencere`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `salter`→`kapali` ⇒ BAŞARI [BEDEL] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sigortaA` | Pıt! Sigorta attı, bütün ev karanlıkta kaldı. | Pop! The fuse tripped and the whole house went dark. |  |
| `sigortaB` | Pıt! Sigorta attı, bütün ev karanlıkta kaldı. | Pop! The fuse tripped and the whole house went dark. |  |
| `sigortaHizli` | Öbür prizin kapandığını gören çocuk kendi prizine koştu: pıt! Sigorta attı, ev karardı. | Seeing the other socket covered, the kid ran to the free one: pop! The fuse tripped, lights out. |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,→1b | `prizA` | Yuva | çocuğun hedefi | 2.48 | 0.30 | 0.30 | görünür (%100) | evet | 27 |
| 1a | `anahtar` | SurukleEsya | oyuncu adımı | 0.80 | 1.90 | 0.36 | örtülü | evet | 44 |
| 1b,2a | `kapak1` | SurukleEsya | oyuncu adımı | -1.10 | 2.24 | 0.60 | dolap/çekmece içinde | hayır | 32 |
| 1b,2a | `kapak2` | SurukleEsya | oyuncu adımı | -0.90 | 2.24 | 0.60 | dolap/çekmece içinde | hayır | 32 |
| 2,→2a | `prizB` | Yuva | çocuğun hedefi | 0.23 | 1.75 | 0.30 | görünür (%100) | evet | 30 |
| B | `salter` | DokunEsya | bedelli çözüm | 2.43 | 1.55 | 1.78 | dolap/çekmece içinde | hayır | 34 |
| G | `tencere` | SurukleEsya | gizli çözüm | 2.15 | 1.00 | 0.10 | çoğu örtülü (%22) | evet | 79 |
| →1a | `kilit` | Yuva | adımın yeri | -1.00 | 2.05 | 0.59 | dolap/çekmece içinde | hayır | 60 |
|  | `cekmece1` | Acilir | dikkat dağıtıcı / serbest | -1.00 | 2.22 | 0.62 | ölçülmedi | - | - |
|  | `cekmece2` | Acilir | dikkat dağıtıcı / serbest | -1.00 | 2.22 | 0.41 | ölçülmedi | - | - |
|  | `cekmece3` | Acilir | dikkat dağıtıcı / serbest | -1.00 | 2.22 | 0.21 | ölçülmedi | - | - |
|  | `sigortaKutusu` | Acilir | dikkat dağıtıcı / serbest | 2.43 | 1.55 | 1.85 | ölçülmedi | - | - |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | 0.81 | 1.95 | 0.53 | çoğu örtülü (%22) | evet | 123 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | 2.07 | 1.95 | 0.47 | görünür (%100) | evet | 109 |
|  | `yastik3` | SurukleEsya | dikkat dağıtıcı / serbest | -1.95 | -0.35 | 0.47 | görünür (%89) | hayır | 246 |

- **Çocuk başlangıcı:** x -1.45, z -1.50; bakış arka-sağ (66°); ilk hedefe açı 0°; elinde `Catal`
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 49° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.9 m (kuş uçuşu 5.7 m)


---

## Seviye 9 — Gözü çamur birikintisinde: hop, sonra doğruca halıya!

*EN:* His eye is on the mud puddle: splash, then straight onto the rug!

- **Dünya / World:** 1 · **Kimlik:** `Bolum07` · **Tür:** Sirali
- **Oda / Room:** Bahce · şekil A (dikdörtgen temel oda) · `Bahce` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~23 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Halı tertemiz kaldı! / *The rug stayed spotless!*

![Seviye 9 kuşbakışı ve oyun kamerası](gorsel/Sv009.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `camurBirikintisi` hedefine koşar; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `muslukKolu` → `muslukYeri` «Çamaşır sepetindeki havlunun altında musluk kolu var: musluğa tak.»<br>1b: `musluk` (dokun/al) «Musluğa dokun, çarkı sola çevir: su açılsın!» | dokun `musluk`→`acik` ⇒ durum `su` | koy `paspas`→`kapiOnu` ⇒ durum `` [erken] |
| 2 | `fiskiye` hedefine koşar; varınca bekler — plan: «Fıskiyeyi gördü: su oyununa koşuyor!» | 2a: `paspas` → `kapiOnu` | dokun `fiskiye`→`oynadi` ⇒ durum `islak` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kapi` hedefine koşar; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Üşüdü: ıslak ayaklarla eve koşuyor!» | 3a: `paspas` → `kapiOnu` | koy `paspas`→`kapiOnu` ⇒ durum `silin`<br>koy `paspas`→`cocuk` ⇒ durum `silin` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `paspas` hedefine gider; varınca başarı — plan: «Paspası gördü: ayaklarını silecek!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 3

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `camur` | Hop! Çamura daldı, sonra doğruca içeri: halı benek benek oldu! | Splash! He dove into the mud, then straight inside: the rug is all spotty! |  |
| `camurHali` | Çamurlu ayaklar halıya bastı: halı benek benek oldu! | Muddy feet on the rug: now it's polka-dotted! |  |
| `kizak` | Yeni paspas! Çocuk çamurlu ayaklarla üstüne atladı, paspas kızak oldu: vınn, halıya! | A new doormat! The kid jumped on it with muddy feet and it became a sled: whoosh, onto the rug! |  |
| `havluCamur` | Bembeyaz havlu çamur rengi oldu, ayaklar hâlâ çamurlu: halıya! | The white towel turned mud-brown, the feet are still muddy: onto the rug! |  |
| `kapiCamur` | Kapı kolu tam boyuna göre: açtı, çamurla içeri daldı! | The door handle is just the right height: open, and in went the kid, mud and all! |  |
| `kapiIslak` | Kapı kolu tam boyuna göre: açtı, sırılsıklam içeri daldı! | The door handle is just the right height: open, and in went the kid, soaking wet! |  |
| `islakHali` | Şıpır şıpır! Halıda küçük bir göl oldu. | Drip drip! A tiny lake on the rug. |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `camurBirikintisi` | CamurBirikintisi | çocuğun hedefi | -1.25 | -1.22 | 0.01 | görünür (%100) | evet | 768 |
| 1a | `muslukKolu` | SurukleEsya | oyuncu adımı | 1.58 | -0.46 | 0.06 | saklı (BahceCamasirSepeti/Hasir içinde/altında; açılınca/kaldırılınca görünür) | evet | 44 |
| 1b | `musluk` | DokunEsya | oyuncu adımı | 0.15 | 2.43 | 0.53 | görünür (%100) | hayır | 48 |
| 2 | `fiskiye` | Etkilesimli | çocuğun hedefi | 0.55 | 0.35 | 0.09 | görünür (%100) | evet | 104 |
| 2a,3a,4 | `paspas` | SurukleEsya | çocuğun hedefi | 1.60 | 1.05 | 0.01 | görünür (%100) | evet | 156 |
| 3 | `kapi` | DokunEsya | çocuğun hedefi | -1.36 | 3.25 | 1.02 | görünür (%100) | hayır | 516 |
| G | `havlu` | SurukleEsya | gizli çözüm | 1.60 | -0.46 | 0.34 | görünür (%100) | evet | 114 |
| →1a | `muslukYeri` | Yuva | adımın yeri | 0.15 | 2.38 | 0.66 | görünür (%100) | hayır | 58 |
| →2a,→3a | `kapiOnu` | Yuva | adımın yeri | -0.90 | 2.12 | 0.00 | görünür (%100) | hayır | 126 |
|  | `kova` | SurukleEsya | dikkat dağıtıcı / serbest | 0.48 | -1.55 | 0.25 | görünür (%89) | evet | 112 |
|  | `kurek` | SurukleEsya | dikkat dağıtıcı / serbest | 0.96 | -1.82 | 0.12 | görünür (%44) | hayır | 134 |
|  | `saksi1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.08 | 2.37 | 1.52 | görünür (%100) | hayır | 83 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | 1.62 | 2.37 | 1.52 | görünür (%100) | evet | 78 |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | -0.80 | 0.62 | 0.13 | görünür (%100) | hayır | 120 |

- **Çocuk başlangıcı:** x 1.65, z 1.70; bakış ön-sol (226°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 54° yatay / 39° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 10.2 m (kuş uçuşu 10.2 m)


---

## Seviye 10 — Babanın tıraş köpüğü çocuğa göz kırpıyor!

*EN:* Dad's shaving foam is winking at the kid!

- **Dünya / World:** 1 · **Kimlik:** `Yp10_Kurutma` · **Tür:** Zincirleme
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~8 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Vııın! Baloncuk bulutu: köpük unutuldu, ayna tertemiz! / *Vrrrm! A bubble cloud: the foam is forgotten, the mirror is spotless!*

![Seviye 10 kuşbakışı ve oyun kamerası](gorsel/Sv010.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kopuk` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `sacKurutma` → `baloncukHalkasi` «Saç kurutma makinesini tut ve baloncuk halkasına yaklaştır; ağzını kendisi halkaya çevirir!» | dokun `baloncukHalkasi`→`ufuruldu` ⇒ durum `kovala` | koy `baloncuk`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `baloncuk`→`ufuruldu` ⇒ durum `kovala` [GİZLİ] |
| 2 | `baloncukHalkasi` hedefine koşar; varınca başarı — plan: «Baloncukların peşine düştü!» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `sabun` | `sabun` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Köpük yok mu? Sabunu köpürtecek!» | a: `sacKurutma` → `baloncukHalkasi` «Saç kurutma makinesini tut ve baloncuk halkasına yaklaştır; ağzını kendisi halkaya çevirir!» | koy `baloncuk`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `baloncuk`→`ufuruldu` ⇒ durum `kovala` [GİZLİ]<br>dokun `baloncukHalkasi`→`ufuruldu` ⇒ durum `kovala` |

*Yanlış hamleyle kaza veren geçiş sayısı:* 36

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `aynaKopuk` | Fışşş! Babası gibi tıraş oldu: ayna, lavabo, kendisi... hepsi köpük! | Pssshh! A shave just like Dad's: mirror, sink, kid... all foam! | kopuk |
| `sabun` | Sabunu avuçlarında köpürttü, köpürttü: lavabo taştı, banyo köpük denizi! | He lathered the soap again and again: the sink overflowed, the bathroom is a sea of foam! |  |
| `sepet` | Köpük sepetten çıktı: çoraplar köpükten kardan adam oldu! | Foam out of the basket: the socks became foam snowmen! | kopuk |
| `kuvet` | Küvetteki köpüğü kaptı: banyo köpük denizine döndü! | The kid grabbed the foam by the tub: the bathroom turned into a sea of bubbles! | kopuk |
| `klozet` | Klozet kapağı berber koltuğu oldu: köpükten sakal bıraktı! | The toilet lid became a barber's chair: hello, foam beard! | kopuk |
| `lavabo` | Lavabo dolabında çocuk kilidi yoktu: kapak açıldı, köpük fışkırdı! | No child lock on the sink cabinet: the door opened and foam burst out! | kopuk |
| `yer` | Yerdeki kutuya bastı: fışşş! Banyo kaydırak oldu! | The kid stepped on the can on the floor: pssshh! The bathroom became a slide! | kopuk |
| `alcak` | Uzandı, köpüğü kaptı: fışşş! Ayna bembeyaz! | A quick reach and a grab: pssshh! The mirror is all white! | kopuk |
| `ikiKopuk` | Bir elinde baloncuk, bir elinde köpük: banyo köpük şenliğine döndü! | Bubbles in one hand, foam in the other: a bathroom foam party! | kopuk |
| `sise` | Çubuksuz şişeyi başına dikti: baloncuk suyu tepeden aktı, saçlar köpük! | The kid tipped the bottle without the wand: bubble soap all over that little head! | sise |
| `tirmandi` | Lavabonun kenarına tırmandı, raftan köpüğü kaptı: fışşş, köpük sakal! | He climbed onto the sink, grabbed the foam from the shelf: pssst, a foam beard! | kopuk |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `kopuk` | SurukleEsya | çocuğun hedefi | -0.14 | 1.16 | 0.93 | görünür (%100) | evet | 109 |
| 1a | `sacKurutma` | SurukleEsya | oyuncu adımı | -0.78 | 0.76 | 0.14 | görünür (%100) | evet | 176 |
| →1a,2 | `baloncukHalkasi` | SurukleEsya | çocuğun hedefi | -0.55 | -0.35 | 0.26 | görünür (%100) | evet | 317 |
|  | `aynaDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.35 | 1.37 | 1.55 | ölçülmedi | - | - |
|  | `cubuk` | SurukleEsya | dikkat dağıtıcı / serbest | 0.50 | 0.25 | 0.01 | görünür (%100) | evet | 97 |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.35 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -0.52 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `ordek` | SurukleEsya | dikkat dağıtıcı / serbest | 1.10 | 0.06 | 0.18 | saklı (Kuvet içinde/altında; açılınca/kaldırılınca görünür) | hayır | 82 |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | -0.35 | 0.60 | 0.02 | görünür (%100) | evet | 348 |
|  | `rulo` | SurukleEsya | dikkat dağıtıcı / serbest | -1.12 | 1.37 | 0.85 | görünür (%100) | hayır | 59 |
|  | `rulo2` | SurukleEsya | dikkat dağıtıcı / serbest | -0.50 | 1.21 | 0.11 | dolap/çekmece içinde | evet | 52 |
|  | `rulo3` | SurukleEsya | dikkat dağıtıcı / serbest | -0.30 | 1.24 | 0.11 | dolap/çekmece içinde | evet | 66 |
|  | `sabun` | SurukleEsya | dikkat dağıtıcı / serbest | -0.13 | 1.36 | 0.85 | görünür (%78) | evet | 55 |
|  | `sise` | SurukleEsya | dikkat dağıtıcı / serbest | 0.76 | 0.20 | 0.64 | görünür (%100) | hayır | 84 |

- **Çocuk başlangıcı:** x -0.30, z -0.60; bakış arka (+z) (5°); ilk hedefe açı 0°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 33° yatay / 43° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.8 m (kuş uçuşu 1.8 m)


---

## Seviye 11 — Ocağın düğmeleri parlıyor: çocuk çevirmeye gidiyor!

*EN:* The stove knobs are shining: the kid is going to turn them!

- **Dünya / World:** 1 · **Kimlik:** `Yn10_Araba` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil D (kahvaltı barlı (Yapi_KahvaltiBari duvara yaslı)) · `Mutfak_D` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Araba kovalamacası: ocak unutuldu! / *Car chase: the stove is forgotten!*

![Seviye 11 kuşbakışı ve oyun kamerası](gorsel/Sv011.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `ocakDugmesi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `araba` (dokun/al) «Sepetteki arabaya dokunup üç kez kur, sonra yere koy: burnu ocaktan uzağa baksın.» | dokun `araba`→`gitti` ⇒ durum `kovala`<br>koy `dugmeKapagi`→`ocakDugmesi` ⇒ BAŞARI | koy `tencere`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `arabaDuragi` hedefine koşar; varınca başarı — plan: «Araba kaçıyor: peşinden koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `ocak` | Tık tık tık! Çakmak öttü, tencere fokurdadı: anne mutfağa uçarak geldi! | Click click click! The igniter clicked, the pot bubbled: Mom came flying into the kitchen! |  |
| `arabaOcak` | Araba ocağın dibinde durdu: çocuk arabayı aldı, gözü yine düğmede. Tık tık tık! | The car stopped right by the stove: the kid grabbed it, but his eye is back on the knobs. Click click click! |  |
| `kapakCocuk` | Kapağı oyuncak sandı, fırlattı, düğmeye uzandı: tık tık tık! | The lid looked like a toy: tossed it, then reached for the knob: click click click! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `ocakDugmesi` | Yuva | çocuğun hedefi | -1.10 | 1.59 | 0.82 | görünür (%100) | evet | 79 |
| 1a | `araba` | SurukleEsya | oyuncu adımı | -2.05 | -1.10 | 0.06 | görünür (%100) | evet | 133 |
| A | `dugmeKapagi` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.97 | 1.06 | 0.66 | dolap/çekmece içinde | hayır | 137 |
| G | `tencere` | SurukleEsya | gizli çözüm | -0.10 | 2.01 | 0.14 | dolap/çekmece içinde | evet | 93 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_0` | Acilir | dikkat dağıtıcı / serbest | 0.92 | -0.57 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | -0.57 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_0` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.68 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_1` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.35 | 0.43 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kasik` | SurukleEsya | dikkat dağıtıcı / serbest | -1.77 | -0.35 | 0.01 | görünür (%56) | evet | 91 |
|  | `miknatis` | SurukleEsya | dikkat dağıtıcı / serbest | -1.72 | 1.69 | 1.76 | görünür (%100) | hayır | 66 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.91 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.16 | ölçülmedi | - | - |
|  | `tahtaKasik` | SurukleEsya | dikkat dağıtıcı / serbest | 1.95 | 1.09 | 0.35 | dolap/çekmece içinde | hayır | 75 |

- **Çocuk başlangıcı:** x -1.20, z -1.20; bakış arka (+z) (2°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 25° yatay / 47° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.4 m (kuş uçuşu 2.4 m)


---

## Seviye 12 — Bonus! Yataktan oyuncak yağmuru: sepetle hepsini tut!

*EN:* Bonus! A toy shower from the bed: catch them all with the basket!

- **Dünya / World:** 1 · **Kimlik:** `Yp12_SepetBonus` · **Tür:** Sirali · Bonus
- **Oda / Room:** CocukOdasi · şekil A (dikdörtgen temel oda) · `CocukOdasi` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~4 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Beşte beş! Hiçbir şey kırılmadı! / *Five out of five! Nothing broke!*

![Seviye 12 kuşbakışı ve oyun kamerası](gorsel/Sv012.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `sepet` (dokun/al) «Hasır sepeti parmağınla sürükle, çocuğun attığı oyuncakları içine düşür!» | dokun `sepet`→`hepsiTutuldu` ⇒ BAŞARI | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `dustu` | Eyvah, yere düştü! Çat! | Oh no, it hit the floor! Crash! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a | `sepet` | SepetYakala | oyuncu adımı | -0.30 | 0.80 | 0.23 | görünür (%100) | evet | 285 |
|  | `araba` | SurukleEsya | dikkat dağıtıcı / serbest | 1.35 | 1.34 | 0.41 | görünür (%100) | evet | 68 |
|  | `ayi` | SurukleEsya | dikkat dağıtıcı / serbest | 1.01 | 1.53 | 0.57 | görünür (%100) | evet | 131 |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.40 | 0.60 | 0.44 | görünür (%100) | evet | 75 |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | 0.57 | 0.46 | 1.82 | görünür (%100) | evet | 83 |
|  | `vazo` | SurukleEsya | dikkat dağıtıcı / serbest | 1.05 | 1.15 | 0.58 | görünür (%100) | evet | 140 |

- **Çocuk başlangıcı:** x 1.05, z 0.75; bakış ön (−z) (192°); ilk hedefe açı -1°
- **Kamera:** x -1.95, y 2.60, z -1.95; bakış 40° yatay / 29° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 13 — Dış kapı aralık kalmış: çocuk sokağa çıkacak!

*EN:* The front door is ajar: he is going out into the street!

- **Dünya / World:** 1 · **Kimlik:** `Yn13_Kapi` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil D (ahşap kemer (arka kapı önü)) · `Koridor_D` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kedi yolu kesti, çocuk kediyi sevdi, kapı kapandı! / *The cat blocked the way, he stopped to pet it, and the door closed!*

![Seviye 13 kuşbakışı ve oyun kamerası](gorsel/Sv013.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `disKapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `mama` → `kediKabiYeri` «Ayakkabılıktaki mama paketini kedinin kabına koy.»<br>1b: `kediKabi` → `kapiOnu` «Kabı kapının önündeki yere çek: kedi yolun ortasında yesin.» | dokun `kediKabi`→`yolKesti` ⇒ durum `sev` | koy `kargo`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kedi` hedefine gider; varınca başarı — plan: «Kedi yolun ortasında yemek yiyor: çocuk onu sevmeye gidiyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sokak` | Kolu çekti, kapı ardına kadar açıldı: merdivenlerden aşağı, sokağa! | He pulled the handle, the door swung wide open: down the stairs and out into the street! |  |
| `anahtar` | Anahtarı verdin: kapıyı kendisi açtı, el sallayıp sokağa çıktı! | You gave him the key: he opened the door himself, waved goodbye and went out! |  |
| `mama` | Mama paketini salladı: koridora mama yağdı, kedi de kapıdan fırladı! | He shook the food packet: kibble rained over the hallway, and the cat shot out the door! | mama |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `disKapi` | Etkilesimli | çocuğun hedefi | 0.10 | 2.70 | 1.00 | görünür (%100) | evet | 0 |
| 1a | `mama` | SurukleEsya | oyuncu adımı | 1.00 | 0.85 | 0.67 | görünür (%100) | evet | 78 |
| 1b | `kediKabi` | SurukleEsya | oyuncu adımı | -0.85 | 1.30 | 0.03 | görünür (%100) | hayır | 61 |
| 2 | `kedi` | Hayvan | çocuğun hedefi | -0.87 | 0.77 | 0.20 | görünür (%100) | hayır | 200 |
| G | `kargo` | SurukleEsya | gizli çözüm | 0.69 | 2.38 | 0.13 | görünür (%100) | evet | 99 |
| →1a | `kediKabiYeri` | Yuva | adımın yeri | -0.85 | 1.30 | 0.06 | görünür (%100) | hayır | 96 |
| →1b | `kapiOnu` | Yuva | adımın yeri | 0.10 | 1.70 | 0.00 | görünür (%100) | evet | 174 |
|  | `anahtar` | SurukleEsya | dikkat dağıtıcı / serbest | 0.99 | 1.19 | 0.56 | görünür (%100) | evet | 53 |

- **Çocuk başlangıcı:** x -0.15, z -1.75; bakış arka (+z) (3°); ilk hedefe açı 0°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 24° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -0.8, z 0.8)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.3 m (kuş uçuşu 5.3 m)


---

## Seviye 14 — Doğum günü hediyesi masada: çocuk erkenden açacak!

*EN:* The birthday present is on the desk: he is going to open it early!

- **Dünya / World:** 1 · **Kimlik:** `Yn12_Hediye` · **Tür:** Zincirleme
- **Oda / Room:** CocukOdasi · şekil A (dikdörtgen temel oda) · `CocukOdasi` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~22 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Hediye saklandı: sürpriz doğum gününe kaldı! / *Present hidden: the surprise waits for the birthday!*

![Seviye 14 kuşbakışı ve oyun kamerası](gorsel/Sv014.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `hediye` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `hediye` → `sepet` «Hediyeyi aklına gelmeyecek bir yere sakla: kirli çamaşır sepeti ya da kilitli dolap.» | koy `hediye` ⇒ durum `ara` | koy `sahteHediye`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `-` hedefine gider; varınca bekler; saklambaç/arama durumu — plan: «Hediye kayboldu: her yeri arayacak!» | 2a: `hediye` → `sepet` «Bakmadığı yere sakla: çamaşır sepetinin içi ya da dolabın içi (kapağı kapat).» | - | koy `sahteHediye`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `acti` | Kurdeleyi çekti, kâğıdı yırttı: doğum günü daha gelmeden sürpriz bitti! | He pulled the ribbon and tore the paper: the surprise is over before the birthday! |  |
| `verdin` | Hediyeyi eline verdin: teşekkür bile etmeden açtı! | You handed him the present: he opened it without even saying thank you! |  |
| `buldu` | Buldum! Hediyeyi saklandığı yerden kaptı, kurdeleyi çekti: sürpriz bitti! | Found it! He grabbed the present from its hiding place and pulled the ribbon: surprise over! |  |
| `kule` | Kulenin tepesinde gördü: tabureyi çekti, tırmandı, kaptı, açtı! | He spotted it on top of the cat tower: dragged the stool over, climbed up, grabbed it and opened it! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2a | `hediye` | SurukleEsya | çocuğun hedefi | 0.05 | 1.55 | 0.86 | görünür (%100) | evet | 112 |
| →1a,→2a | `sepet` | Yuva | adımın yeri | 0.55 | 1.50 | 0.47 | görünür (%100) | evet | 66 |
|  | `bosKutu` | SurukleEsya | dikkat dağıtıcı / serbest | -0.74 | -0.74 | 0.17 | görünür (%100) | evet | 204 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 1.75 | -0.62 | 0.47 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | 0.12 | -0.05 | 0.13 | görünür (%67) | evet | 98 |
|  | `kup2` | SurukleEsya | dikkat dağıtıcı / serbest | 0.65 | -0.76 | 0.11 | görünür (%100) | evet | 109 |
|  | `lamba` | SurukleEsya | dikkat dağıtıcı / serbest | -0.33 | 1.75 | 0.91 | görünür (%100) | hayır | 139 |
|  | `tabure` | SurukleEsya | dikkat dağıtıcı / serbest | -1.45 | -1.25 | 0.15 | görünür (%100) | hayır | 292 |

- **Çocuk başlangıcı:** x 0.77, z -0.40; bakış arka (+z) (340°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 46° yatay / 28° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.9 m (kuş uçuşu 1.4 m)


---

## Seviye 15 — Kavanoz çoktan kırıldı ve anne geliyor! Delilleri karart!

*EN:* The jar is already broken and Mom is coming! Hide the evidence!

- **Dünya / World:** 1 · **Kimlik:** `Yp15_Deliller` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** 23 sn (süre bitene kadar kaza olmazsa başarı) · **Hız hedefi (sıralama puanı):** 19 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Anne kapıda: "Aferin benim uslu çocuğuma!" / *Mom at the door: "Well done, my good kid!"*

![Seviye 15 kuşbakışı ve oyun kamerası](gorsel/Sv015.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `supurge` (dokun/al) «Robot süpürgeyle kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!»<br>1b: `pecete` → `cocuk` «Robot süpürgeyle kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!» | koy `pecete`→`cocuk` ⇒ durum `silA` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `supurge`→`temizledi` ⇒ durum `yuz` |
| 2 | `-` hedefine gider; varınca bekler — plan: «Peçeteyi aldı: çikolatalı yüzünü sil!» | - | dokun `yuz`→`silindi` ⇒ durum `hali` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `-` hedefine gider; varınca bekler — plan: «Yüzü silindi! Kırıntılar hâlâ halıda...» | 3a: `supurge` (dokun/al) «Robot süpürgeyle kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!»<br>3b: `pecete` → `cocuk` «Robot süpürgeyle kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!» | dokun `supurge`→`temizledi` ⇒ BAŞARI | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `yuz` | `-` hedefine gider; varınca bekler — plan: «Halı tertemiz! Ama ağzı hâlâ çikolata...» | a: `supurge` (dokun/al) «Robot süpürgeyle kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!»<br>b: `pecete` → `cocuk` «Robot süpürgeyle kırıntıları temizle ve sehpadaki peçeteyi çocuğa ver!» | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `pecete`→`cocuk` ⇒ durum `silB` |
| `silB` | `-` hedefine gider; varınca bekler — plan: «Peçeteyi aldı: çikolatalı yüzünü sil!» | - | dokun `yuz`→`silindi` ⇒ BAŞARI<br>koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `anneGordu` | Anne kapıda: kırıntılar ve çikolatalı bir gülümseme... Yakalandık! | Mom at the door: crumbs and a chocolate smile... Busted! |  |
| `carpti` | Bam! Süpürge çocuğa çarptı, kırıntılar havaya uçtu! | Bam! The vacuum bumped the kid, crumbs went flying! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a,3a | `supurge` | RobotSupurge | oyuncu adımı | 1.90 | -1.90 | 0.06 | görünür (%100) | hayır | 148 |
| 1b,3b | `pecete` | SurukleEsya | oyuncu adımı | 1.00 | -0.90 | 0.78 | görünür (%100) | hayır | 86 |
| G | `havlu` | SurukleEsya | gizli çözüm | 2.28 | -1.30 | 0.10 | dolap/çekmece içinde | hayır | 90 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 2.25 | -1.30 | 0.47 | ölçülmedi | - | - |
|  | `kavanoz` | SurukleEsya | dikkat dağıtıcı / serbest | -1.00 | 0.05 | 0.17 | görünür (%100) | evet | 127 |

- **Çocuk başlangıcı:** x -1.10, z 0.75; bakış arka-sol (330°); ilk hedefe açı -1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 34° yatay / 30° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 16 — Kurabiye kavanozu masada, çocuk plan kuruyor!

*EN:* Cookie jar on the counter, the kid is making plans!

- **Dünya / World:** 1 · **Kimlik:** `Yp16_Bant` · **Tür:** Zincirleme
- **Oda / Room:** Mutfak · şekil C (kiler nişi (sağ duvar, raflar + kavanozlar)) · `Mutfak_C` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kurabiye operasyonu suya düştü! / *Operation Cookie: foiled!*

![Seviye 16 kuşbakışı ve oyun kamerası](gorsel/Sv016.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kavanoz` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `koliBandi` (dokun/al) «Koli bandına dokun ve kurabiye kavanozunu boydan boya bantla!» | dokun `kurabiyeKutusu`→`bantlandi` ⇒ durum `tabure`<br>koy `kavanoz`→`buzdolabi1` ⇒ durum `tabure`<br>koy `kavanoz`→`buzdolabi2` ⇒ durum `tabure` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`yer` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`alcak` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`tezgah` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`dolap` ⇒ BAŞARI [GİZLİ]<br>koy `kavanoz`→`rafA1`/`rafA2`/`yuksek` ⇒ durum `tabure`<br>koy `kavanoz`→`dolapKapali` ⇒ durum `ocak` |
| 2 | `tabure` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kavanoz yukarıda: tabureyi almaya gidiyor!» | 2a: `tabure` → `buzdolabi2` | koy `tabure`→`buzdolabi1` ⇒ durum `ocak`<br>koy `tabure`→`buzdolabi2` ⇒ durum `ocak`<br>koy `tabure`→`rafA1` ⇒ durum `ocak` | koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`yer` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`alcak` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`tezgah` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`dolap` ⇒ BAŞARI [GİZLİ]<br>koy `tabure`→`rafA2`/`yuksek`/`dolapKapali` ⇒ durum `ocak`<br>koy `kavanoz`→`dolapKapali` ⇒ durum `ocak` |
| 3 | `ocakDugmesi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Şimdi ocağın düğmesine gidiyor!» | 3a: `miknatis` → `miknatisKilit` «Buzdolabının üstündeki anahtarı, kilitli çekmeceli tezgâhın üst çekmecesindeki kilide götür.»<br>3b: `dugmeKapagi` → `ocakDugmesi` «Çekmecedeki düğme kapağını ocak düğmelerine tak.» | koy `dugmeKapagi`→`ocakDugmesi` ⇒ BAŞARI<br>dokun `araba`→`gitti` ⇒ durum `kovala` | dokun `vana`→`kapali` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`yer` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`alcak` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`tezgah` ⇒ BAŞARI [GİZLİ]<br>koy `kurabiye`→`dolap` ⇒ BAŞARI [GİZLİ] |
| 4 | `arabaDuragi` hedefine koşar; varınca başarı — plan: «Araba kaçıyor: peşinden koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 31

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kavanozKapti` | Kavanozu kaptı, kapağı açamadı, salladı: çat! Kurabiye yağmuru! | The kid grabbed the jar, couldn't open it, shook it: crash! Cookie rain! | kavanoz |
| `kavanozAlcak` | Kavanoz tam boyunda: kucakladı, sevinçten zıpladı, çat! | The jar was within reach: a big hug, a happy jump... crash! | kavanoz |
| `kavanozCocuk` | Bütün kavanozu ona verdin: kurabiye bayramı! Çat! | You handed over the whole jar: cookie party! Crash! | kavanoz |
| `tirmandi` | Tabureden tezgâha, tezgâhtan kavanoza: tepetaklak, çat! | Stool to counter, counter to jar: head over heels, crash! | kavanoz |
| `tabureAlcak` | Tabure hâlâ boyunda: hop hop yukarı, kavanoz aşağı, çat! | The stool was still within reach: up, up, the jar comes down... crash! | kavanoz |
| `tabureCocuk` | Taburesini eline verdin: dayadı, tırmandı, çat! | You handed over the stool: set it up, climbed, crash! | kavanoz |
| `ocak` | Tık tık tık! Düğmeyi çevirdi, çakmak öttü: anne mutfağa uçarak geldi! | Click click click! The knob turned, the igniter clicked: Mom came flying into the kitchen! |  |
| `tencere` | Tencere ocakta, aşçı hazır: "Kurabiye pişiriyorum!" Tık tık tık, anne koşarak geldi! | Pot on the stove, chef ready: "I'm baking cookies!" Click click click, Mom came running! |  |
| `arabaOcak` | Araba ocağın dibinde durdu: çocuk arabayı aldı, gözü yine düğmede. Tık tık tık! | The car stopped right by the stove: the kid grabbed it, but his eye is back on the knobs. Click click click! |  |
| `kapakCocuk` | Kapağı oyuncak sandı, fırlattı, düğmeye uzandı: tık tık tık! | The lid looked like a toy: tossed it, then reached for the knob: click click click! |  |
| `kirildi` | Çat! Kurabiye kavanozu paramparça, kırıntılar her yerde. | Crash! The cookie jar is in pieces, crumbs everywhere. | kavanoz |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `kavanoz` | SurukleEsya | çocuğun hedefi | 0.62 | -0.60 | 0.87 | görünür (%100) | evet | 131 |
| 1a | `koliBandi` | SurukleEsya | oyuncu adımı | 1.85 | 0.15 | 0.94 | görünür (%100) | evet | 54 |
| 2,2a | `tabure` | SurukleEsya | çocuğun hedefi | 0.30 | 1.55 | 0.15 | görünür (%100) | evet | 134 |
| 3,→3b | `ocakDugmesi` | Yuva | çocuğun hedefi | -0.35 | 1.59 | 0.82 | görünür (%100) | hayır | 75 |
| 3a | `miknatis` | SurukleEsya | oyuncu adımı | -1.72 | 1.69 | 1.76 | görünür (%100) | hayır | 66 |
| 3b | `dugmeKapagi` | SurukleEsya | oyuncu adımı | 1.97 | 1.06 | 0.66 | dolap/çekmece içinde | evet | 137 |
| A | `araba` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -0.70 | -1.40 | 0.07 | görünür (%44) | evet | 122 |
| A | `buzdolabi1` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -2.02 | 1.92 | 1.75 | görünür (%100) | hayır | 73 |
| A | `dolap` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -1.10 | 2.03 | 0.95 | dolap/çekmece içinde | hayır | 109 |
| A | `rafA1` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -1.32 | 2.12 | 1.55 | görünür (%100) | hayır | 68 |
| A | `rafA2` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -0.92 | 2.12 | 1.55 | görünür (%100) | hayır | 67 |
| A | `tezgah` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.45 | 1.93 | 0.90 | görünür (%78) | evet | 208 |
| G | `kurabiye` | SurukleEsya | gizli çözüm | 0.98 | 1.98 | 0.94 | saklı (ekmekKutusu/Duvar içinde/altında; açılınca/kaldırılınca görünür) | evet | 50 |
| G | `vana` | DokunEsya | gizli çözüm | -0.72 | 2.21 | 1.30 | görünür (%89) | hayır | 160 |
| →2a | `buzdolabi2` | Yuva | adımın yeri | -1.68 | 1.92 | 1.75 | görünür (%100) | hayır | 73 |
| →3a | `miknatisKilit` | Yuva | adımın yeri | 1.64 | 1.09 | 0.65 | dolap/çekmece içinde | evet | 57 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `ekmekKutusu` | DokunEsya | dikkat dağıtıcı / serbest | 0.98 | 1.98 | 1.01 | görünür (%100) | evet | 104 |
|  | `elma` | SurukleEsya | dikkat dağıtıcı / serbest | 0.95 | -0.40 | 0.79 | görünür (%100) | evet | 51 |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -0.35 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_0` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.68 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_1` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.35 | 0.43 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.43 | -1.40 | 0.11 | görünür (%100) | evet | 131 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.91 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |
|  | `tahtaKasik` | SurukleEsya | dikkat dağıtıcı / serbest | 1.95 | 1.09 | 0.35 | dolap/çekmece içinde | evet | 75 |
|  | `tencere` | SurukleEsya | dikkat dağıtıcı / serbest | 1.95 | 1.95 | 0.98 | görünür (%100) | evet | 81 |

- **Çocuk başlangıcı:** x -1.50, z -0.90; bakış sağ (+x) (82°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 47° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.7 m (kuş uçuşu 3.7 m)


---

## Seviye 17 — Küçük sihirbaz gösteriye hazırlanıyor: önce şapka, sonra örtü numarası!

*EN:* The little magician is getting ready: first the hat, then the tablecloth trick!

- **Dünya / World:** 1 · **Kimlik:** `Sv18` · **Tür:** Zincirleme
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 43 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Abrakadabra! Örtü uçtu, tek bardak bile kırılmadı. / *Abracadabra! The cloth flew off, and not a single cup broke.*

![Seviye 17 kuşbakışı ve oyun kamerası](gorsel/Sv017.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `dolapKapagi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `sapka` → `cocuk` «Sağdaki dolabı aç, sihirbaz şapkasını çocuğa ver.» | koy `sapka`→`cocuk` ⇒ durum `sihir` | - |
| 2 | `ortu` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Şapka tamam! Sıradaki numara örtü, ama masa dolu: tepsiyi dolaba, vazoyu rafa!» | 2a: `vazo` → `raf` «Vazoyu duvardaki rafa kaldır.»<br>2b: `tepsi` → `dolapIci` «Çay tepsisini sağdaki dolaba koy, kapağını kapat.» | koy `tepsi`→`raf` ⇒ durum `vazoKaldi`<br>koy `tepsi`→`yuksek` ⇒ durum `vazoKaldi`<br>koy `tepsi`→`dolapKapali` ⇒ durum `vazoKaldi` | koy `kup1`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `vazo`→`raf`/`yuksek`/`dolapKapali` ⇒ durum `tepsiKaldi` |
| 3 | `ortu` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Tepsi kurtuldu! Vazo hâlâ örtünün üstünde.» | 3a: `vazo` → `raf` «Vazoyu duvardaki rafa kaldır.» | koy `vazo`→`raf` ⇒ durum `gosteri`<br>koy `vazo`→`yuksek` ⇒ durum `gosteri`<br>koy `vazo`→`dolapKapali` ⇒ durum `gosteri` | koy `kup1`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `ortu` hedefine koşar; varınca başarı — plan: «Masa bomboş: sihirbaz sahnede, örtüye koşuyor!» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `tepsiKaldi` | `ortu` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Vazo kurtuldu! Çay tepsisi hâlâ örtünün üstünde.» | a: `tepsi` → `dolapIci` «Çay tepsisini sağdaki dolaba koy, kapağını kapat.» | koy `kup1`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `tepsi`→`raf`/`yuksek`/`dolapKapali` ⇒ durum `gosteri` |

*Yanlış hamleyle kaza veren geçiş sayısı:* 26

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `ortuCek` | Abrakadabra! Örtü geldi, tepsi ile vazo halıya uçtu: şıngır mıngır! | Abracadabra! The cloth pulled, and the tray and vase flew onto the rug: crash-clatter! | vazo |
| `ortuVazo` | Tepsi kurtuldu ama vazo örtüyle birlikte uçtu: alkış yerine çat! | The tray is safe, but the vase flew off with the cloth: instead of applause, CRACK! | vazo |
| `ortuTepsi` | Vazo kurtuldu ama tepsi takla attı: dört bardak, dört parça! | The vase is safe, but the tray did a somersault: four cups, four pieces! | tepsi |
| `tepsiAlcak` | Tepsiyi buldu: 'Garson oldum!' İki adım attı, çaylar halıya döküldü. | Grabbed the tray: 'I'm a waiter!' Two steps later, the tea spilled on the rug. | tepsi |
| `vazoAlcak` | Vazoyu sihir şapkası sandı: ters çevirdi, tavşan yerine su çıktı, sonra çat! | Thought the vase was a magic hat: turned it over, water came out instead of a bunny, then CRASH! | vazo |
| `tepsiVer` | 'Şimdi tepsiyi yok edeceğim!' Havaya attı… gerçekten yok oldu: paramparça. | 'Now I'll make the tray vanish!' Tossed it in the air... and it really vanished: smashed to bits. | tepsi |
| `vazoVer` | Vazoyu sihirli değnek yaptı, salladı, salladı: büyü tuttu, vazo uçtu! | Made the vase a magic wand, waved and waved: the spell worked, and the vase flew! | vazo |
| `dolapZorla` | Şapka için dolabı zorladı: kapak açıldı, raftaki her şey halıya döküldü! | Forced the cupboard for the hat: the door flew open and everything on the shelf spilled onto the rug! |  |
| `kirildi` | Şıngır! Misafir gelmeden ilk kırık çıktı. | Crash! The first break before the guests arrive. |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `dolapKapagi` | Acilir | çocuğun hedefi | 2.25 | -1.30 | 0.47 | görünür (%100) | evet | 277 |
| 1a | `sapka` | SurukleEsya | oyuncu adımı | 2.25 | -1.30 | 0.15 | dolap/çekmece içinde | evet | 89 |
| 2,3,4 | `ortu` | Yuva | çocuğun hedefi | 0.20 | 0.10 | 0.76 | görünür (%100) | hayır | 198 |
| 2a,3a | `vazo` | SurukleEsya | oyuncu adımı | 0.52 | 0.20 | 0.98 | görünür (%100) | evet | 164 |
| 2b | `tepsi` | SurukleEsya | oyuncu adımı | -0.02 | 0.08 | 0.80 | görünür (%100) | hayır | 191 |
| G | `kup1` | SurukleEsya | gizli çözüm | -0.40 | 0.75 | 0.12 | görünür (%100) | hayır | 83 |
| →2a,→3a | `raf` | Yuva | adımın yeri | 2.35 | 0.33 | 1.46 | görünür (%100) | evet | 65 |
| →2b | `dolapIci` | Yuva | adımın yeri | 2.25 | -1.30 | 0.06 | dolap/çekmece içinde | evet | 79 |
|  | `ayi` | SurukleEsya | dikkat dağıtıcı / serbest | -1.49 | 1.56 | 0.57 | görünür (%100) | hayır | 149 |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | -1.64 | 1.90 | 0.50 | görünür (%100) | hayır | 147 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | -0.38 | 1.90 | 0.47 | görünür (%100) | hayır | 138 |
|  | `yastik3` | SurukleEsya | dikkat dağıtıcı / serbest | 1.85 | 1.35 | 0.47 | çoğu örtülü (%33) | hayır | 118 |

- **Çocuk başlangıcı:** x -1.45, z -1.45; bakış sağ (+x) (89°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 65° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.4 m (kuş uçuşu 4.4 m)


---

## Seviye 18 — Pijamalı kaçak kapıya gidiyor ama anahtar kayıp!

*EN:* The pajama runaway is heading for the door, but the key is missing!

- **Dünya / World:** 1 · **Kimlik:** `Yp18_Anahtar` · **Tür:** Zincirleme
- **Oda / Room:** Koridor · şekil A (dikdörtgen temel oda) · `Koridor` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~8 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kapı kilitli, anahtar askıda: kaçak evde kaldı! / *Door locked, key on the hook: the escape artist stayed home!*

![Seviye 18 kuşbakışı ve oyun kamerası](gorsel/Sv018.jpg)

*Not: bölüm açılışta kamera kaydı (geri sarma) oynatır; görsel, kayıt kapatılıp canlı ana dönülerek çekildi.*

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `disKapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `cizme` (dokun/al) «Kayıtta kedi anahtarı sarı çizmeye düşürdü: çizmeye dokun!»<br>1b: `anahtar` → `kapiKilidi` «Anahtarı kapının kilidine tak.» | dokun `kapiKilidi`→`kapali` ⇒ durum `anahtar` | - |
| 2 | `anahtar` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kapı kilitli! Ama anahtar kilitte: çevirmeye gidiyor.» | 2a: `anahtar` → `anahtarAskisi` «Anahtarı kilitten çıkar, sağ duvardaki askıya as.» | koy `anahtar`→`anahtarAskisi` ⇒ BAŞARI<br>koy `anahtar`→`yuksek` ⇒ BAŞARI | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 6

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kacti` | Kapı açıktı: pijamalı kaçak merdivende, terlikler koridorda kaldı! | The door was open: pajama escapee on the stairs, slippers left in the hall! |  |
| `acikKapi` | Anahtar askıda, kapı ardına kadar açık: kaçak çoktan bahçede! | Key on the hook, door wide open: the escapee is already in the yard! |  |
| `kilitActi` | Anahtar kilitteydi: çocuk çevirdi, kapı açıldı, pijamalı kaçak merdivende! | The key was in the lock: he turned it, the door opened, the pajama runaway is on the stairs! |  |
| `anahtarYerde` | Anahtarı yerde buldu: 'Ben açarım!' Kilit çat, kapı ardına kadar açık. | He found the key on the floor: 'I'll open it!' Click, the door is wide open. |  |
| `anahtarVer` | Anahtarı eline verdin: doğru kapıya, kilidi açıp merdivenlere koştu! | You handed him the key: straight to the door, unlocked it and ran for the stairs! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `disKapi` | Etkilesimli | çocuğun hedefi | 0.10 | 2.70 | 1.00 | görünür (%100) | evet | 0 |
| 1a | `cizme` | DokunEsya | oyuncu adımı | 0.56 | 1.03 | 0.14 | görünür (%100) | evet | 100 |
| 1b,2,2a | `anahtar` | SurukleEsya | çocuğun hedefi | 0.78 | 0.89 | 0.01 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| →1b | `kapiKilidi` | Yuva | adımın yeri | 0.47 | 2.71 | 0.86 | görünür (%100) | evet | 51 |
| →2a | `anahtarAskisi` | Yuva | adımın yeri | 1.17 | 0.20 | 1.50 | görünür (%78) | evet | 88 |
|  | `ayakkabiKutusu` | DokunEsya | dikkat dağıtıcı / serbest | -0.95 | 0.30 | 0.07 | görünür (%100) | hayır | 185 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -0.74 | -0.89 | 0.17 | görünür (%100) | evet | 267 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | 0.70 | -2.35 | 0.11 | görünür (%100) | hayır | 121 |
|  | `sirtCantasi` | DokunEsya | dikkat dağıtıcı / serbest | -0.90 | 1.46 | 0.28 | görünür (%100) | hayır | 176 |
|  | `tabure` | SurukleEsya | dikkat dağıtıcı / serbest | -0.85 | -2.30 | 0.15 | görünür (%100) | hayır | 294 |
|  | `terlik1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.30 | 1.15 | 0.05 | görünür (%100) | evet | 87 |
|  | `terlik2` | SurukleEsya | dikkat dağıtıcı / serbest | -0.12 | 1.27 | 0.05 | görünür (%100) | evet | 84 |

- **Çocuk başlangıcı:** x -0.15, z -1.75; bakış arka (+z) (3°); ilk hedefe açı 0°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 24° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -0.8, z -0.9)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.0 m (kuş uçuşu 4.0 m)


---

## Seviye 19 — Çocuk susadı: tezgâhtaki yeşil şişeyi elma suyu sandı!

*EN:* Thirsty kid: he thinks the green bottle on the counter is apple juice!

- **Dünya / World:** 1 · **Kimlik:** `Sv12` · **Tür:** Zincirleme
- **Oda / Room:** Mutfak · şekil D (kahvaltı barlı (Yapi_KahvaltiBari duvara yaslı)) · `Mutfak_D` · sınır x[-0.17, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Gerçek elma suyu elinde, temizlik dolabı kilitli: iksir dükkânı kapandı! / *Real apple juice in hand, cleaning cupboard shut: the potion shop is closed!*

![Seviye 19 kuşbakışı ve oyun kamerası](gorsel/Sv019.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `deterjan` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `meyveSuyu` → `cocuk` «Yeşil şişe deterjan! Buzdolabının üstündeki gerçek elma suyunu ona ver.» | koy `meyveSuyu`→`cocuk` ⇒ durum `iksir`<br>koy `deterjan`→`buzdolabi1` ⇒ durum `iksir`<br>koy `deterjan`→`buzdolabi2` ⇒ durum `iksir` | koy `deterjan`→`yuksek`/`temizlikKapali` ⇒ durum `iksir` |
| 2 | `temizlikDolabi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Temizlik dolabı hâlâ açık: içindekilerle iksir yapacak!» | 2a: `temizlikDolabi` (dokun/al) «Şimdi dolabın kapağını kapat: çocuk kilidi tık!» | dokun `temizlikDolabi`→`kapali` ⇒ BAŞARI<br>koy `deterjan`→`temizlikKapali` ⇒ BAŞARI | koy `tencere`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 24

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `iksir` | Dolaptaki şişeleri karıştırdı: "İksir hazır!" Mutfak köpük bulutuna döndü! | Mixed the bottles from the cabinet: "Potion's ready!" Kitchen turned into a foam cloud! |  |
| `elmaSuyu` | Elma suyu sandı, kapağını açtı: fokur fokur köpük, mutfak baloncuk dolu! | Thought it was apple juice, opened the cap: bubbling foam, kitchen full of bubbles! | deterjan |
| `deterjanAlcak` | Yeşil şişe tam boyunda: kaptı, sıktı, masaya köpükten dağ kurdu! | Green bottle in reach: grabbed, squeezed, built a foam mountain on the table! | deterjan |
| `deterjanCocuk` | Şişeyi eline verdin: fışş! Çocuk yürüyen baloncuk makinesi oldu! | You handed them the bottle: fizz! The kid became a walking bubble machine! | deterjan |
| `toz` | Toz deterjanı serpti: mutfakta kar yağdı, yerde kardan melek! | Sprinkled powder detergent: snow in the kitchen, snow angel on the floor! | tozDeterjan |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `deterjan` | SurukleEsya | çocuğun hedefi | 0.85 | 1.98 | 1.03 | görünür (%100) | evet | 87 |
| 1a | `meyveSuyu` | SurukleEsya | oyuncu adımı | 0.14 | 1.90 | 1.88 | görünür (%100) | hayır | 97 |
| 2,2a | `temizlikDolabi` | Acilir | çocuğun hedefi | 0.36 | -0.09 | 0.47 | görünür (%100) | evet | 552 |
| A | `buzdolabi1` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.14 | 1.58 | 1.75 | görünür (%100) | hayır | 79 |
| A | `buzdolabi2` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.14 | 1.92 | 1.75 | görünür (%100) | hayır | 72 |
| G | `tencere` | SurukleEsya | gizli çözüm | 0.04 | -0.05 | 1.03 | görünür (%100) | evet | 190 |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | 0.48 | 1.75 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | 0.48 | 1.75 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | 0.45 | 0.85 | 0.39 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_0` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.68 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_1` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.35 | 0.43 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.10 | -0.90 | 0.09 | görünür (%100) | evet | 134 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |
|  | `tozDeterjan` | SurukleEsya | dikkat dağıtıcı / serbest | 0.05 | -0.32 | 0.18 | görünür (%100) (KAM 2) | evet (KAM 2) | 110 |

- **Çocuk başlangıcı:** x 0.50, z -1.60; bakış arka (+z) (6°); ilk hedefe açı 0°
- **Kamera:** x -0.05, y 2.45, z -2.10; bakış 22° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (MUTFAK · KAM 4):** x 2.15, y 2.45, z -1.00; ilk bakış -67° yatay / 41° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.0 m (kuş uçuşu 3.9 m)


---

## Seviye 20 — Çocuk balıkları beslemeye kararlı!

*EN:* The kid is determined to feed the fish!

- **Dünya / World:** 1 · **Kimlik:** `Bolum08` · **Tür:** Zincirleme
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~8 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Balıklar doydu, akvaryum pırıl pırıl! / *The fish are fed and the tank is sparkling!*

![Seviye 20 kuşbakışı ve oyun kamerası](gorsel/Sv020.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `yem` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `yemlik` → `yemlikYeri` «Sağdaki dolaptan haftalık yemliği akvaryumun kapağına koy, sonra çizelgede bugünün rengindeki bölmeyi aç.»<br>1b: `bolmeYesil` (dokun/al) «Sağdaki dolaptan haftalık yemliği akvaryumun kapağına koy, sonra çizelgede bugünün rengindeki bölmeyi aç.» | koy `yem`→`raf` ⇒ durum `saksi`<br>koy `yem`→`yuksek` ⇒ durum `saksi`<br>koy `yem`→`dolapKapali` ⇒ durum `saksi` | dokun `akvaryumIsigi`→`kapali` ⇒ durum `uyuyor` [GİZLİ]<br>dokun `akvaryum`→`doydu` ⇒ durum `doydu` |
| 2 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Yem kutusu yok: saksıda solucan arayacak!» | 2a: `yemlik` → `yemlikYeri` «Sağdaki dolaptan haftalık yemliği akvaryumun kapağına koy, sonra çizelgede bugünün rengindeki bölmeyi aç.»<br>2b: `bolmeYesil` (dokun/al) «Sağdaki dolaptan haftalık yemliği akvaryumun kapağına koy, sonra çizelgede bugünün rengindeki bölmeyi aç.» | dokun `akvaryum`→`doydu` ⇒ durum `doydu` | dokun `akvaryumIsigi`→`kapali` ⇒ durum `uyuyor` [GİZLİ] |
| 3 | `akvaryum` hedefine koşar; varınca başarı — plan: «Yem verildi: balıkları izlemeye koşuyor!» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `uyuyor` | `akvaryum` hedefine gider; varınca başarı — plan: «Balıklar uyudu, uyuyan balık yem yemez: yemi sabaha bırakıp iyi geceler diyecek.» | - | dokun `akvaryumIsigi`→`acik` ⇒ durum `yem`<br>dokun `akvaryum`→`doydu` ⇒ durum `doydu` |

*Yanlış hamleyle kaza veren geçiş sayısı:* 12

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yemDoldu` | Bütün kutuyu akvaryuma boşalttı: balıklar yem bulutunda kayboldu! | The whole box went into the tank: the fish vanished in a food cloud! | yem |
| `yemAlcak` | Kutuyu buldu, kapak fırladı: halıya yem yağdı! | The kid found the box, the lid flew off: fish food rained on the rug! | yem |
| `toprak` | Balıklara solucan aradı: saksının toprağı salona yayıldı! | Digging for worms for the fish: potting soil all over the living room! |  |
| `fazlaYem` | Yanlış gün! İki öğün birden: akvaryum çorbaya döndü. | Wrong day! Two meals at once: the fish tank turned into soup. |  |
| `yemlikVer` | Haftalık yemlik çocuğun elinde: bir haftanın yemi bir dakikada suda! | The weekly feeder in the kid's hands: a week of food in the water in one minute! | yemlik |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `yem` | SurukleEsya | çocuğun hedefi | -1.42 | 0.67 | 0.80 | görünür (%100) | evet | 77 |
| 1a,2a | `yemlik` | SurukleEsya | oyuncu adımı | 2.28 | -1.30 | 0.07 | dolap/çekmece içinde | hayır | 142 |
| 1b,2b | `bolmeYesil` | DokunEsya | oyuncu adımı | 2.27 | -1.40 | 0.12 | saklı (dolapKapagi/Kapak içinde/altında; açılınca/kaldırılınca görünür) | hayır | 28 |
| 2 | `saksi` | Etkilesimli | çocuğun hedefi | -0.55 | 1.38 | 0.53 | görünür (%78) | evet | 345 |
| 3 | `akvaryum` | Akvaryum | çocuğun hedefi | -1.75 | 0.68 | 0.63 | görünür (%100) | hayır | 523 |
| A | `raf` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 2.35 | 0.33 | 1.46 | görünür (%100) | hayır | 65 |
| G | `akvaryumIsigi` | DokunEsya | gizli çözüm | -1.58 | 0.51 | 1.22 | görünür (%100) | evet | 47 |
| →1a,→2a | `yemlikYeri` | Yuva | adımın yeri | -1.85 | 0.71 | 1.25 | görünür (%100) | hayır | 108 |
|  | `ayi` | SurukleEsya | dikkat dağıtıcı / serbest | 0.28 | 1.52 | 0.57 | görünür (%100) | evet | 131 |
|  | `bolmeKirmizi` | DokunEsya | dikkat dağıtıcı / serbest | 2.29 | -1.20 | 0.07 | saklı (dolapKapagi/Kapak içinde/altında; açılınca/kaldırılınca görünür) | hayır | 32 |
|  | `bolmeMavi` | DokunEsya | dikkat dağıtıcı / serbest | 2.27 | -1.10 | 0.12 | saklı (dolapKapagi/Kapak içinde/altında; açılınca/kaldırılınca görünür) | hayır | 28 |
|  | `bolmeMor` | DokunEsya | dikkat dağıtıcı / serbest | 2.27 | -1.30 | 0.12 | saklı (dolapKapagi/Kapak içinde/altında; açılınca/kaldırılınca görünür) | hayır | 28 |
|  | `bolmeSari` | DokunEsya | dikkat dağıtıcı / serbest | 2.29 | -1.50 | 0.07 | saklı (dolapKapagi/Kapak içinde/altında; açılınca/kaldırılınca görünür) | hayır | 32 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 2.25 | -1.30 | 0.47 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | 0.45 | -0.55 | 0.84 | görünür (%100) | hayır | 93 |
|  | `kup2` | SurukleEsya | dikkat dağıtıcı / serbest | -0.40 | -0.10 | 0.12 | görünür (%100) | evet | 101 |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | 0.11 | 1.90 | 0.50 | görünür (%56) | evet | 132 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | 1.37 | 1.90 | 0.47 | görünür (%100) | evet | 117 |

- **Çocuk başlangıcı:** x 1.25, z 1.03; bakış sol (−x) (263°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 33° yatay / 26° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.7 m (kuş uçuşu 2.7 m)


---

## Seviye 21 — Babanın kırmızı kazağı beyazların arasına gidiyor!

*EN:* Dad's red sweater is heading in with the whites!

- **Dünya / World:** 1 · **Kimlik:** `Yp21_Camasir` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil C (cam duşakabinli (Yapi_CamDusKabin köşede; pencere arka duvarın ortasına alındı)) · `Banyo_C` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~6 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Bip bip! Çocuk kilidi: beyazlar beyaz kaldı! / *Beep beep! Child lock on: the whites stayed white!*

![Seviye 21 kuşbakışı ve oyun kamerası](gorsel/Sv021.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `makineKapagi` (dokun/al) «Önce çamaşır makinesinin kapağına dokunup kapat.» | dokun `makineKapagi`→`kapali` ⇒ durum `makine`<br>dokun `camasirMakinesi`→`kilitlendi` ⇒ BAŞARI | dokun `suVanasi`→`kapali` ⇒ BAŞARI [BEDEL]<br>koy `kartonKutu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kapak kapandı! Ama çocuk düğmelere uzanıyor: kadranı kilitle!» | 2a: `camasirMakinesi` (dokun/al) «Sonra üst paneline dokun ve kadranı kilit simgesine çevir.» | dokun `camasirMakinesi`→`kilitlendi` ⇒ BAŞARI | dokun `suVanasi`→`kapali` ⇒ BAŞARI [BEDEL]<br>koy `kartonKutu`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `pembe` | Kazağı tıktı, düğmeye bastı: bütün çamaşırlar pembe, banyo köpük! | Stuffed the sweater in, pressed the button: all the laundry is pink, the bathroom is foam! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2a | `camasirMakinesi` | Etkilesimli | çocuğun hedefi | 0.40 | 0.96 | 0.41 | görünür (%100) | evet | 407 |
| 1a | `makineKapagi` | DokunEsya | oyuncu adımı | 0.17 | 0.68 | 0.38 | görünür (%100) | evet | 177 |
| B | `suVanasi` | DokunEsya | bedelli çözüm | -0.61 | 1.43 | 0.24 | saklı (lavaboKapakSol/Kapak_Sol içinde/altında; açılınca/kaldırılınca görünür) | hayır | 119 |
| G | `kartonKutu` | SurukleEsya | gizli çözüm | -0.79 | -0.86 | 0.16 | görünür (%100) | evet | 243 |
|  | `aynaDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.50 | 1.37 | 1.55 | ölçülmedi | - | - |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.50 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -0.67 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | 0.30 | 0.30 | 0.02 | görünür (%100) | evet | 338 |

- **Çocuk başlangıcı:** x -0.15, z -0.90; bakış arka (+z) (15°); ilk hedefe açı 1°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 51° yatay / 47° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.5 m (kuş uçuşu 1.5 m)


---

## Seviye 22 — Yalınayak dışarı çıkacak! Hangi terlik onun?

*EN:* Going out barefoot! Which slippers are theirs?

- **Dünya / World:** 1 · **Kimlik:** `Sv21` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil C (sekizgen (sağ iki köşe 0,45 m pah; sol-arka köşe bölümlerin asılı tablosu için düz)) · `Koridor_C` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kedili terlikler ayağında: miyav! / *Cat slippers on the feet: meow!*

![Seviye 22 kuşbakışı ve oyun kamerası](gorsel/Sv022.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `disKapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `anahtar` → `kapiKilidi` «Önce konsoldaki anahtarı dış kapının kilidine tak: kapı açılmasın!» | dokun `kapiKilidi`→`kapali` ⇒ durum `terlik`<br>koy `anahtar`→`kapiKilidi` ⇒ durum `terlik`<br>koy `kediTerlik`→`cocuk` ⇒ BAŞARI | koy `corap`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `disKapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kapı kilitli! Ama yalınayak kapıyı zorluyor: hangi terlik onun?» | 2a: `kediTerlik` → `cocuk` «Duvardaki resme bak: kedili terlikler onun. Konsolun üst çekmecesinde.» | koy `kediTerlik`→`cocuk` ⇒ BAŞARI | koy `corap`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 4

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yalinayak` | Yalınayak kapının önünde: soğuk mermer, 'Buz pateni!' diye kaydı. | Barefoot at the door: cold marble, 'Ice skating!' they slid. |  |
| `babaTerlik` | Babasının terliklerini giydi: iki adımda kayak yaptı, kapıya kadar kaydı! | Put on Dad's slippers: slid two steps and skated right to the door! |  |
| `topuklu` | Annesinin topukluları! Tak tak tak, kapıdan çıkıp merdivende defile. | Mom's high heels! Clack clack clack, out the door and down the stairs in a runway strut. |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `disKapi` | Etkilesimli | çocuğun hedefi | 0.10 | 2.70 | 1.00 | görünür (%100) | evet | 0 |
| 1a | `anahtar` | SurukleEsya | oyuncu adımı | 0.94 | 1.44 | 0.81 | görünür (%100) | evet | 52 |
| 2a | `kediTerlik` | SurukleEsya | oyuncu adımı | 0.95 | 1.75 | 0.84 | görünür (%100) | evet | 49 |
| G | `corap` | SurukleEsya | gizli çözüm | 1.02 | 1.70 | 0.43 | görünür (%56) | evet | 71 |
| →1a | `kapiKilidi` | Yuva | adımın yeri | 0.40 | 2.74 | 0.90 | görünür (%56) | evet | 51 |
|  | `ayakkabiKutusu` | DokunEsya | dikkat dağıtıcı / serbest | 1.00 | -1.75 | 0.62 | görünür (%100) | hayır | 222 |
|  | `babaTerlik` | SurukleEsya | dikkat dağıtıcı / serbest | -0.71 | 2.40 | 0.06 | görünür (%100) | hayır | 87 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `ordekTerlik` | SurukleEsya | dikkat dağıtıcı / serbest | -0.56 | 1.20 | 0.04 | görünür (%100) | evet | 68 |
|  | `topuklu` | SurukleEsya | dikkat dağıtıcı / serbest | 1.00 | -1.76 | 0.62 | görünür (%44) | hayır | 138 |

- **Çocuk başlangıcı:** x -0.15, z -1.75; bakış arka (+z) (4°); ilk hedefe açı 0°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 24° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.0 m (kuş uçuşu 4.0 m)


---

## Seviye 23 — Anne birazdan gelecek: çocuk pastanın kremasına parmak daldıracak!

*EN:* Mom will be home soon: the kid is about to dip a finger in the cake's frosting!

- **Dünya / World:** 1 · **Kimlik:** `Sv23` · **Tür:** Zamanli
- **Oda / Room:** Salon · şekil D (köşesi kesik (arka-sağ köşe 1,8 m pah, panoramik pencere)) · `Salon_D` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** 25 sn (süre bitene kadar kaza olmazsa başarı) · **Hız hedefi (sıralama puanı):** 28 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~32 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Anne geldi: pasta bütün, krema yerli yerinde! / *Mom's home: the cake is whole, the frosting untouched!*

![Seviye 23 kuşbakışı ve oyun kamerası](gorsel/Sv023.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kek` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) | 1a: `kek` → `dolapIci` «Zaman kazan: pastayı kapaklı dolaba sakla ve kapağını kapat. Elma da işe yarar!» | koy `kek` ⇒ durum `ara` | koy `elma`→`cocuk` ⇒ durum `elma` |
| 2 | `-` hedefine gider; varınca bekler; saklambaç/arama durumu — plan: «Pasta kayboldu: her yeri arayacak!» | 2a: `kek` → `dolapIci` «Bakmadığı yere sakla: kapaklı dolabın içi (kapağı kapat).» | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `elma` | `kanepe` hedefine gider; varınca bekler — plan: «Elmayı kaptı: kanepede kıtır kıtır yiyecek!» | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 5

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `krema` | Parmağı kremaya daldırdı: pastanın tepesinde koca bir oyuk, annenin sesi kapıda! | He dipped his finger in the frosting: a big hole on top of the cake, and Mom's voice at the door! | kek |
| `kekVer` | Pastayı kucağına verdin: anneye kalan, tabakta tek bir çilek! | You handed him the cake: all that's left for Mom is one strawberry on the plate! | kek |
| `kurabiye` | Kurabiye iştahını açtı: tatlının üstüne tatlı, pastaya daldı! | The cookie whetted his appetite: sweets on top of sweets, he dove into the cake! | kek |
| `buldu` | Buldum! Pastayı saklandığı yerden kaptı: krema her yerde! | Found it! He grabbed the cake from its hiding spot: frosting everywhere! | kek |
| `kirildi` | Pasta yere kapaklandı: anneye "ters pasta" ikram edilecek! | The cake flipped onto the floor: Mom will be served an upside-down cake! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2a | `kek` | SurukleEsya | çocuğun hedefi | 0.62 | 1.66 | 0.86 | görünür (%100) | evet | 81 |
| A | `elma` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -2.27 | 1.62 | 1.02 | örtülü | hayır | 47 |
| →1a,→2a | `dolapIci` | Yuva | adımın yeri | -2.25 | 1.30 | 0.06 | dolap/çekmece içinde | hayır | 95 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -2.25 | 1.30 | 0.47 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.50 | -1.55 | 0.11 | görünür (%89) | hayır | 110 |
|  | `kurabiye` | SurukleEsya | dikkat dağıtıcı / serbest | -2.27 | 0.98 | 0.96 | örtülü | hayır | 79 |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.86 | 0.08 | 0.50 | çoğu örtülü (%22) | evet | 201 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | -2.12 | 0.08 | 0.51 | çoğu örtülü (%22) | evet | 224 |

- **Çocuk başlangıcı:** x -2.20, z -1.00; bakış arka-sağ (46°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 24° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (YEMEK ODASI · KAM 2):** x 2.30, y 2.45, z 2.30; ilk bakış -107° yatay / 33° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.1 m (kuş uçuşu 3.2 m)


---

## Seviye 24 — Zil çaldı! Yalınayak, elinde rujla kapıya koşuyor!

*EN:* Doorbell rang! Barefoot, lipstick in hand, rushing to the door!

- **Dünya / World:** 1 · **Kimlik:** `Sv24` · **Tür:** Zincirleme
- **Oda / Room:** Koridor · şekil D (ahşap kemer (arka kapı önü)) · `Koridor_D` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Terlikler ayakta, kart kâğıtta, misafir interkomda: hoş geldiniz! / *Slippers on, card on paper, guest on the intercom: welcome!*

![Seviye 24 kuşbakışı ve oyun kamerası](gorsel/Sv024.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `disKapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `kediTerlik` → `cocuk` «Önce terlik: kedili terlikler konsolun üst çekmecesinde.» | koy `kediTerlik`→`cocuk` ⇒ durum `duvar` | - |
| 2 | `cizimYeri` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Terlikler ayakta! Şimdi rujla duvara 'Hoş geldiniz' yazacak.» | 2a: `defter` → `cizimYeri` «Konsolun alt çekmecesindeki resim defterini duvara as: kart ona yazılsın.» | koy `defter`→`cizimYeri` ⇒ durum `kapi` | - |
| 3 | `disKapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kâğıda kocaman bir 'Hoş geldiniz' yazdı! Şimdi kapıyı açmaya koşuyor.» | 3a: `interkom` (dokun/al) «Kapının yanındaki interkoma bas: misafirle oradan konuşsun.» | dokun `interkom`→`acik` ⇒ durum `interkom` | - |
| 4 | `interkom` hedefine koşar; varınca başarı — plan: «İnterkom vızıldadı! Koşup misafirle konuşacak.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 4

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yalinayak` | Yalınayak kapıyı açtı: misafir önce çocuğun çamurlu ayaklarıyla tanıştı! | Barefoot, opened the door: the guest's first meeting was with the kid's muddy feet! |  |
| `babaTerlik` | Babasının terlikleriyle kapıya kaydı: misafiri paspasla karşıladı! | Slid to the door in Dad's slippers and greeted the guest with the doormat! |  |
| `elCantasi` | Annenin çantasından pudra fışkırdı: misafiri pembe bir bulut karşılayacak! | Powder burst out of Mom's purse: the guest will be greeted by a pink cloud! |  |
| `duvar` | Duvara kocaman kırmızı 'HOŞGELDİNİZ' yazdı. Biraz eğri ama çok samimi! | Wrote a giant red 'WELCOME' on the wall. A bit wobbly, but very sincere! |  |
| `kapiActi` | Kapıyı ardına kadar açtı: misafir yerine komşunun kedisi içeri daldı! | Threw the door wide open: instead of the guest, the neighbor's cat dashed in! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,3 | `disKapi` | Etkilesimli | çocuğun hedefi | 0.10 | 2.70 | 1.00 | görünür (%100) | evet | 0 |
| 1a | `kediTerlik` | SurukleEsya | oyuncu adımı | 0.95 | 1.75 | 0.84 | görünür (%100) | evet | 49 |
| 2,→2a | `cizimYeri` | Yuva | çocuğun hedefi | 1.19 | 0.75 | 0.62 | görünür (%100) | evet | 150 |
| 2a | `defter` | SurukleEsya | oyuncu adımı | 0.95 | 1.75 | 0.43 | görünür (%67) | evet | 138 |
| 3a,4 | `interkom` | DokunEsya | çocuğun hedefi | 1.02 | 2.75 | 1.63 | görünür (%100) | hayır | 8 |
|  | `babaTerlik` | SurukleEsya | dikkat dağıtıcı / serbest | -0.29 | 2.45 | 0.08 | görünür (%100) | evet | 86 |
|  | `elCantasi` | SurukleEsya | dikkat dağıtıcı / serbest | 0.93 | 1.47 | 0.95 | görünür (%100) | evet | 98 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `ordekTerlik` | SurukleEsya | dikkat dağıtıcı / serbest | -0.56 | 0.90 | 0.04 | görünür (%100) | evet | 72 |

- **Çocuk başlangıcı:** x -0.35, z -2.10; bakış arka (+z) (5°); ilk hedefe açı 0°; elinde `KrdRuj`
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 23° yatay / 43° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 6.2 m (kuş uçuşu 6.2 m)


---

## Seviye 25 — Elinde kürek, gözü papatyalarda: tarhı kazacak!

*EN:* Shovel in hand, eyes on the daisies: about to dig up the flower bed!

- **Dünya / World:** 1 · **Kimlik:** `Sv26` · **Tür:** Sirali
- **Oda / Room:** Bahce · şekil B (pergola/çardak (sağ çitin ardında)) · `Bahce_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kum kalesi yükseldi, papatyalar yerinde! / *The sand castle rose, daisies still in place!*

![Seviye 25 kuşbakışı ve oyun kamerası](gorsel/Sv025.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tarh` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `ortu` (dokun/al) | dokun `ortu`→`acik` ⇒ durum `kum` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kum` hedefine koşar; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kum açıldı! Havuza koşuyor... ama kovasız kale olmaz.» | 2a: `kova` → `kum` | koy `kova`→`kum` ⇒ durum `kale` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kum` hedefine koşar; varınca başarı — plan: «Kova kumda: kale yapmaya koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 5

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `tarhKazdi` | Kürek iş başında: tarh kazı alanına döndü, papatyalar havada uçuştu! | Shovel at work: back to digging the flower bed, daisies flying everywhere! |  |
| `kovaTarh` | Kovayı kaptı, çiçek toprağıyla doldurdu: tarhın ortasında çamurdan kale! | Grabbed the bucket and filled it with flower soil: a mud castle in the middle of the flower bed! |  |
| `ortuKova` | Kova brandanın üstünde, kum altında: kovayı kaptı, kumu bulamadı, tarha koştu! | The bucket is on the tarp, under the sand: grabbed the bucket, couldn't find sand, ran to the flower bed! |  |
| `kovaYok` | Kum var, kova yok: kürekle kumu tarha taşıdı, papatyalar kuma gömüldü! | There's sand but no bucket: carried the sand to the flower bed with the shovel, and the daisies got buried! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `tarh` | Yuva | çocuğun hedefi | 1.40 | 2.25 | 0.13 | görünür (%78) | evet | 192 |
| 1a | `ortu` | DokunEsya | oyuncu adımı | 0.04 | -0.31 | 0.25 | görünür (%100) | evet | 462 |
| 2,→2a,3 | `kum` | Yuva | çocuğun hedefi | 0.05 | -0.30 | 0.11 | örtülü | evet | 170 |
| 2a | `kova` | SurukleEsya | oyuncu adımı | -1.30 | 1.55 | 0.14 | görünür (%100) | hayır | 90 |
| G | `top` | SurukleEsya | gizli çözüm | -2.20 | 0.95 | 0.13 | görünür (%100) | hayır | 120 |
|  | `kapi` | DokunEsya | dikkat dağıtıcı / serbest | -1.36 | 3.25 | 1.02 | görünür (%100) | hayır | 516 |
|  | `musluk` | DokunEsya | dikkat dağıtıcı / serbest | 0.15 | 2.43 | 0.53 | görünür (%100) | evet | 48 |

- **Çocuk başlangıcı:** x -1.55, z -0.90; bakış arka-sağ (43°); ilk hedefe açı 0°; elinde `B4_ElKuregi`
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 40° yatay / 36° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.2 m (kuş uçuşu 5.1 m)


---

## Seviye 26 — Bonus! Kediyi yıkayacak: çocuğu oyala, biri yeter!

*EN:* Bonus! Cat's bath: distract the child, any one works!

- **Dünya / World:** 1 · **Kimlik:** `Yp26_Kopuk` · **Tür:** Sirali · Bonus
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kedi kupkuru, banyo da öyle! / *Cat bone dry, and so is the bath!*

![Seviye 26 kuşbakışı ve oyun kamerası](gorsel/Sv026.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kedi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `araba` (dokun/al) «Sepetteki kurmalı arabaya üç kez dokun: kedi peşine düşsün. Ördek de işe yarar!» | dokun `araba`→`gitti` ⇒ durum `kovala`<br>koy `ordek`→`cocuk` ⇒ BAŞARI<br>dokun `baloncukHalkasi`→`ufuruldu` ⇒ BAŞARI | koy `ordek`→`kuvet` ⇒ durum `ordek` |
| 2 | `arabaDuragi` hedefine koşar; varınca başarı; hayvan `kedi` → `arabaDuragi` — plan: «Araba vınladı, kedi peşinde! Çocuk da yarışı izlemeye koşuyor.» | - | dokun `baloncukHalkasi`→`ufuruldu` ⇒ BAŞARI | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `ordek` | `ordek` hedefine koşar; varınca başarı — plan: «Ördek küvette! Kedi unutuldu, ördekle oynamaya koşuyor.» | - | dokun `baloncukHalkasi`→`ufuruldu` ⇒ BAŞARI |

*Yanlış hamleyle kaza veren geçiş sayısı:* 7

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kediBanyo` | Kediyi kaptı, küvete daldırdı: tıss! Kedi havluluğa tırmandı, banyo sırılsıklam! | Grabbed the cat and dunked it in the tub: hiss! The cat climbed onto the towels, the bathroom is soaked! |  |
| `yakalandi` | Kedi yumağa dalınca yakalandı: hop küvete! Köpükten bir tüy topu çıktı! | Dove into the yarn after the cat and got caught: splash into the tub! A foam fluff ball came out! |  |
| `islakKedi` | Yumak küvete düştü, kedi de peşinden: sırılsıklam bir kedi, çok mutlu bir çocuk! | Yarn fell into the tub, the cat followed: a soaking wet cat, a very happy kid! |  |
| `kopukKedi` | Sabunu kaptı: kedi köpükten bir buluta döndü, tıslayarak kaçtı! | Grabbed the soap: the cat turned into a foam cloud and hissed off! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `kedi` | Hayvan | çocuğun hedefi | 0.47 | -0.16 | 0.20 | görünür (%100) | evet | 259 |
| 1a | `araba` | SurukleEsya | oyuncu adımı | -0.96 | 0.75 | 0.07 | görünür (%44) | hayır | 115 |
| A | `baloncukHalkasi` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -0.35 | -0.55 | 0.26 | görünür (%100) | evet | 307 |
| A | `kuvet` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.62 | 1.12 | 0.10 | görünür (%100) | evet | 252 |
| A | `ordek` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.35 | 0.75 | 1.64 | görünür (%100) | hayır | 88 |
|  | `aynaDolabi` | Acilir | dikkat dağıtıcı / serbest | 1.37 | 0.20 | 1.55 | ölçülmedi | - | - |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | 1.22 | 0.20 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | 0.99 | 0.36 | 0.40 | ölçülmedi | - | - |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | 0.45 | 0.50 | 0.02 | görünür (%100) | evet | 313 |
|  | `sabun` | SurukleEsya | dikkat dağıtıcı / serbest | 1.39 | 0.41 | 0.10 | saklı (lavaboDolabi/Kapak_Sag içinde/altında; açılınca/kaldırılınca görünür) | evet | 46 |
|  | `sacKurutma` | SurukleEsya | dikkat dağıtıcı / serbest | -1.26 | -0.42 | 0.09 | görünür (%100) | evet | 235 |
|  | `yumak` | SurukleEsya | dikkat dağıtıcı / serbest | 0.22 | -0.68 | 0.07 | çoğu örtülü (%11) | evet | 147 |

- **Çocuk başlangıcı:** x -1.05, z -0.15; bakış sağ (+x) (90°); ilk hedefe açı 0°
- **Kamera:** x -1.35, y 2.45, z -1.35; bakış 38° yatay / 53° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x 0.5, z -0.1)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.1 m (kuş uçuşu 1.1 m)


---

## Seviye 27 — Topu dalda kaldı: çürük saksılara tırmanacak!

*EN:* The ball is stuck in the tree: the kid will climb the wobbly pots!

- **Dünya / World:** 1 · **Kimlik:** `Yp27_Hortum` · **Tür:** Sirali
- **Oda / Room:** Bahce · şekil C (taş teras + mini havuz (sağ çitin ardında)) · `Bahce_C` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Fışşş! Top daldan indi, çamuru yıkandı, oyun başladı! / *Splash! The ball came down from the branch, the mud washed off, game on!*

![Seviye 27 kuşbakışı ve oyun kamerası](gorsel/Sv027.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `saksi1` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `hortum` (dokun/al) «Hortuma basılı tut: suyu önce daldaki topa, sonra çamura düşen topa tut!» | dokun `top`→`temizlendi` ⇒ durum `oyna` | koy `yedekTop`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `top` hedefine koşar; varınca başarı — plan: «Top tertemiz önüne geldi!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `saksi` | Saksılara tırmandı: kule devrildi, toprak her yerde! | Climbed the pots: the tower toppled, soil everywhere! |  |
| `salonGol` | Su açık kapıdan içeri: salon göl oldu! | Water through the open door: the living room is a lake! |  |
| `islandi` | Fışşş! Çocuk sırılsıklam, çamura oturdu! | Splash! The kid is soaked and sat down in the mud! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `saksi1` | SurukleEsya | çocuğun hedefi | 1.00 | 0.25 | 0.16 | görünür (%89) | evet | 120 |
| 1a | `hortum` | AkisKonisi | oyuncu adımı | -0.89 | -0.05 | 0.19 | görünür (%100) | evet | 789 |
| 2 | `top` | Etkilesimli | çocuğun hedefi | 0.90 | 0.78 | 1.68 | görünür (%100) | hayır | 90 |
| G | `yedekTop` | SurukleEsya | gizli çözüm | 2.22 | 1.52 | 0.06 | görünür (%44) | hayır | 32 |
|  | `kapi` | DokunEsya | dikkat dağıtıcı / serbest | -1.36 | 3.25 | 1.02 | görünür (%100) | hayır | 508 |
|  | `musluk` | DokunEsya | dikkat dağıtıcı / serbest | 0.15 | 2.43 | 0.53 | görünür (%100) | evet | 51 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | 1.00 | 0.25 | 0.48 | görünür (%89) | evet | 125 |
|  | `saksi3` | SurukleEsya | dikkat dağıtıcı / serbest | 1.00 | 0.25 | 0.78 | görünür (%100) | evet | 130 |

- **Çocuk başlangıcı:** x -1.00, z -1.15; bakış arka-sağ (55°); ilk hedefe açı 0°
- **Kamera:** x -0.90, y 2.50, z -2.45; bakış 19° yatay / 47° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.4 m (kuş uçuşu 2.4 m)


---

## Seviye 28 — Uçurtma dolabın tepesinde sıkıştı: çocuk kitaplığa tırmanacak!

*EN:* The kite is stuck on top of the wardrobe: the kid is going to climb the bookcase!

- **Dünya / World:** 1 · **Kimlik:** `Yn28_Ucurtma` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil B (L tipi (arka-sağ köşe 1,2 × 1,2 m içeri)) · `CocukOdasi_B` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~17 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Top yuvarlandı, kitaplar devrildi, uçurtma süzüldü: çocuk yerden aldı! / *The ball rolled, the books toppled, the kite glided down: the kid picked it up!*

![Seviye 28 kuşbakışı ve oyun kamerası](gorsel/Sv028.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kitaplik` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `top` → `rampa` «Sepetteki küçük topu kitaplığın tepesindeki rampanın üst ucuna koy.» | dokun `ucurtma`→`dustu` ⇒ durum `al` | - |
| 2 | `ucurtma` hedefine koşar; varınca başarı — plan: «Uçurtma süzülüp yere indi! Kapmaya koşuyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kitapYagmuru` | Kitaplığın dolabına çıktı, uçurtmaya uzandı: raflar sallandı, kitaplar yağmur gibi yağdı! | Climbed onto the bookcase cupboard and reached for the kite: the shelves shook and books rained down! |  |
| `tabure` | Tabureyi kitaplığa dayadı, üstüne çıktı: uçurtmayı çekti, kitaplar da peşinden geldi! | Leaned the stool against the bookcase and climbed up: pulled the kite, and the books came along too! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `kitaplik` | Etkilesimli | çocuğun hedefi | 0.55 | 0.27 | 0.65 | görünür (%100) | evet | 512 |
| 1a | `top` | SurukleEsya | oyuncu adımı | -0.38 | -0.55 | 0.10 | görünür (%56) | evet | 60 |
| 2 | `ucurtma` | SurukleEsya | çocuğun hedefi | 1.56 | 0.30 | 1.26 | görünür (%100) | evet | 276 |
| →1a | `rampa` | Yuva | adımın yeri | 0.22 | 0.44 | 1.51 | görünür (%100) | hayır | 140 |
|  | `kapak_Gardirop_0` | Acilir | dikkat dağıtıcı / serbest | 1.22 | 0.04 | 0.77 | ölçülmedi | - | - |
|  | `kapak_Gardirop_1` | Acilir | dikkat dağıtıcı / serbest | 1.64 | 0.04 | 0.77 | ölçülmedi | - | - |
|  | `kapak_Kitaplik_0` | Acilir | dikkat dağıtıcı / serbest | 0.37 | -0.01 | 0.27 | ölçülmedi | - | - |
|  | `kapak_Kitaplik_1` | Acilir | dikkat dağıtıcı / serbest | 0.73 | -0.01 | 0.27 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.12 | -0.52 | 0.13 | görünür (%100) | evet | 114 |
|  | `tabure` | SurukleEsya | dikkat dağıtıcı / serbest | -0.35 | 1.00 | 0.15 | görünür (%100) | hayır | 174 |

- **Çocuk başlangıcı:** x -0.50, z -1.70; bakış arka-sağ (28°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 64° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.3 m (kuş uçuşu 2.2 m)


---

## Seviye 29 — Dev meyve suyu sebili: kucaklayıp içecek!

*EN:* A giant juice dispenser: the kid wants to hug it and drink!

- **Dünya / World:** 1 · **Kimlik:** `Yp29_Sebil` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil B (ada tezgâhlı (Yapi_MutfakAdasi bölümde boş yere)) · `Mutfak_B` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Tam çizgisinde bir bardak: afiyet olsun! / *A glass filled right to the line: enjoy!*

![Seviye 29 kuşbakışı ve oyun kamerası](gorsel/Sv029.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sebil` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `bardak` → `muslukYuvasi` «Boş bardağı sebilin musluğunun altına koy.»<br>1b: `sebil` (dokun/al) «Sebile dokun, basılı tutarak yeşil çizgiye kadar doldur.» | dokun `bardak`→`doldu` ⇒ durum `ic` | koy `mama`→`kediKabi` ⇒ BAŞARI [GİZLİ] |
| 2 | `bardak` hedefine koşar; varınca başarı — plan: «Bardak doldu! Koşup alıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sel` | Sebili kucakladı, devirdi: mutfak turuncu göl! | Hugged the dispenser and tipped it over: the kitchen is an orange lake! |  |
| `tasti` | Bardak taştı: meyve suyu şelalesi tezgâhtan yere! | The glass overflowed: a juice waterfall from the counter to the floor! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1b | `sebil` | Etkilesimli | çocuğun hedefi | -0.70 | -0.22 | 0.98 | görünür (%100) | evet | 279 |
| 1a,2 | `bardak` | SurukleEsya | çocuğun hedefi | 1.85 | 0.20 | 0.99 | görünür (%100) | evet | 53 |
| A | `kediKabi` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -1.50 | -1.40 | 0.03 | görünür (%100) | hayır | 107 |
| G | `mama` | SurukleEsya | gizli çözüm | 0.10 | 2.12 | 1.67 | görünür (%100) | hayır | 72 |
| →1a | `muslukYuvasi` | Yuva | adımın yeri | -0.70 | -0.05 | 0.80 | görünür (%100) | evet | 100 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_0` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.68 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_1` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.35 | 0.43 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.75 | -1.74 | 0.16 | görünür (%100) | hayır | 311 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 1.35, z 0.00; bakış sol (−x) (263°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 49° yatay / 26° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.8, z -1.8)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.5 m (kuş uçuşu 4.0 m)


---

## Seviye 30 — Ters Gün! Bahçeden mavi ayaklarla geldi, anne geliyor: ona yardım et!

*EN:* Opposite Day! He came in from the garden with blue feet, and Mom is coming: help him!

- **Dünya / World:** 1 · **Kimlik:** `Yn30_Izler` · **Tür:** Zamanli · TersGun
- **Oda / Room:** Salon · şekil C (cumba (sağ duvar ön parçası, 3 pencere + sedir)) · `Salon_C` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** 20 sn (süre bitene kadar kaza olmazsa başarı) · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~27 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Anne geldi: "Ne güzel, halı da kanepe de tertemiz!" / *Mom came in: "How lovely, the rug and the sofa are spotless!"*

![Seviye 30 kuşbakışı ve oyun kamerası](gorsel/Sv030.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kanepe` hedefine gider; varınca kaza (ağır çekim sayacı) (12 sn) | 1a: `havlu` → `cocuk` «Kapaklı dolabın üstündeki havluyu ona ver: ayaklarını silsin.» | koy `havlu`→`cocuk` ⇒ durum `temiz` | koy `kilim`→`izYeri` ⇒ durum `` [erken] |
| 2 | `kanepe` hedefine gider; varınca bekler — plan: «Havluyla ayaklarını silecek! Ama halıdaki mavi izler hâlâ ortada: anne görecek!» | 2a: `kilim` → `izYeri` «Küçük halıyı mavi izlerin üstüne ser.» | koy `kilim`→`izYeri` ⇒ durum `hazir` | - |
| 3 | `kanepe` hedefine gider; varınca bekler — plan: «İzler halının altında, ayaklar temiz: anneyi bekliyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 9

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kanepe` | Boyalı ayaklarla kanepeye zıpladı: krem kanepe şimdi mavi benekli! | Jumped onto the sofa with painted feet: the cream sofa is now dotted with blue! |  |
| `anneGordu` | Anne kapıda durdu: "Bu mavi ayak izleri de kimin?" Çocuk ıslık çalmaya başladı. | Mom stopped in the doorway: "And whose blue footprints are these?" The kid started whistling. |  |
| `minder` | İzleri minderle örttü: boya mindere geçti, şimdi minder de mavi! | Covered the prints with a cushion: the paint soaked into it, now the cushion is blue too! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3 | `kanepe` | Yuva | çocuğun hedefi | -0.55 | 1.75 | 0.35 | görünür (%100) | evet | 211 |
| 1a | `havlu` | SurukleEsya | oyuncu adımı | 1.55 | 2.12 | 0.99 | görünür (%100) | evet | 78 |
| 2a | `kilim` | SurukleEsya | oyuncu adımı | -1.65 | 0.35 | 0.01 | görünür (%100) | evet | 402 |
| →2a | `izYeri` | Yuva | adımın yeri | 0.23 | 0.17 | 0.03 | görünür (%100) | hayır | 317 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 1.55 | 2.13 | 0.47 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -1.55 | -0.60 | 0.11 | görünür (%78) | evet | 106 |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | -1.19 | 1.90 | 0.50 | görünür (%78) | evet | 144 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | 0.07 | 1.90 | 0.51 | görünür (%100) | evet | 134 |
|  | `yastik3` | SurukleEsya | dikkat dağıtıcı / serbest | 1.85 | 0.80 | 0.47 | çoğu örtülü (%33) | hayır | 125 |

- **Çocuk başlangıcı:** x -2.20, z -0.85; bakış arka-sağ (32°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 25° yatay / 35° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.4 m (kuş uçuşu 2.1 m)


---

## Seviye 31 — Küçük bahçıvan ayakkabıları sulamaya gidiyor!

*EN:* The little gardener is off to water the shoes!

- **Dünya / World:** 1 · **Kimlik:** `Sv20` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil C (sekizgen (sağ iki köşe 0,45 m pah; sol-arka köşe bölümlerin asılı tablosu için düz)) · `Koridor_C` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~8 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çiçek suyunu içti, ayakkabılar kupkuru! / *The flower drank the water, shoes bone dry!*

![Seviye 31 kuşbakışı ve oyun kamerası](gorsel/Sv031.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `ayakkabilar` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `saksi` → `yer` «Asıl susayan raftaki çiçek: saksıyı indir, çocuğun yoluna koy.» | koy `saksi`→`yer` ⇒ durum `cicek`<br>koy `saksi`→`alcak` ⇒ durum `cicek`<br>koy `saksi`→`cocuk` ⇒ durum `cicek` | koy `suKabi`→`yer` ⇒ durum `kap` [GİZLİ]<br>koy `suKabi`→`alcak` ⇒ durum `kap` [GİZLİ]<br>koy `suKabi`→`cocuk` ⇒ durum `kap` [GİZLİ] |
| 2 | `saksi` hedefine gider; varınca başarı — plan: «Gerçek bir çiçek! Ayakkabıları bırakıp onu sulayacak.» | 2a: `saksi` → `yer` | - | koy `saksi`→`raf`/`yuksek` ⇒ durum `ayakkabi` |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `kap` | `suKabi` hedefine koşar; varınca başarı — plan: «Kedinin su kabı bomboş! Doldurmaya koşuyor.» | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 5

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `ayakkabi` | 'Büyüsünler diye!' Babanın ayakkabıları şimdi iki küçük havuz. | 'So they grow big!' Dad's shoes are now two little ponds. |  |
| `vazoSulandi` | Plastik çiçeği suladı, suladı… vazo taştı, kaydı: çat! | Watered the plastic flower and watered it... the vase overflowed and slipped: CRASH! | vazo |
| `terlikSulandi` | Terliği saksı sandı: ağzına kadar doldurdu, sonra giydi. Şıpıdık şıpıdık! | Thought the slipper was a pot: filled it to the brim, then put it on. Squish squash! |  |
| `kirildi` | Saksı düştü: toprak koridorda, çiçek paspasın üstünde! | The pot fell: soil in the hall, the flower on the doormat! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `ayakkabilar` | Etkilesimli | çocuğun hedefi | 0.95 | -1.75 | 0.30 | saklı (KrdAyakkabilik/Ahsap içinde/altında; açılınca/kaldırılınca görünür) | evet | 0 |
| 1a,2,2a | `saksi` | SurukleEsya | çocuğun hedefi | 1.06 | 0.28 | 1.62 | görünür (%100) | evet | 133 |
| A | `raf` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.06 | 0.28 | 1.46 | görünür (%67) | evet | 96 |
| G | `suKabi` | SurukleEsya | gizli çözüm | 0.94 | 2.12 | 0.83 | görünür (%100) | hayır | 43 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `terlik1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.45 | 0.60 | 0.04 | görünür (%100) | hayır | 97 |
|  | `terlik2` | SurukleEsya | dikkat dağıtıcı / serbest | -0.27 | 0.72 | 0.05 | görünür (%100) | hayır | 93 |
|  | `vazo` | SurukleEsya | dikkat dağıtıcı / serbest | 0.94 | 1.50 | 1.03 | görünür (%100) | hayır | 140 |

- **Çocuk başlangıcı:** x 0.90, z 0.35; bakış ön (−z) (179°); ilk hedefe açı 0°; elinde `B3_SulamaKabi`
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 48° yatay / 31° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.3 m (kuş uçuşu 2.2 m)


---

## Seviye 32 — Yağmur geliyor! Çocuk çamura dalmak için fırsat kolluyor.

*EN:* Rain is coming! The kid is looking for a chance to jump into the mud.

- **Dünya / World:** 1 · **Kimlik:** `Sv32` · **Tür:** Zincirleme
- **Oda / Room:** Bahce · şekil D (taş patika + sebze tarhları (sağ çitin ardında)) · `Bahce_D` · sınır x[-2.50, 2.50] z[-2.50, 3.70] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çarşaf kuru, halı temiz, kedi içeride: yağmur dışarıda kaldı! / *Sheets dry, rug clean, cat indoors: the rain stays outside!*

![Seviye 32 kuşbakışı ve oyun kamerası](gorsel/Sv032.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `carsaf` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `carsaf` → `sepet` | koy `carsaf`→`sepet` ⇒ durum `eve`<br>koy `carsaf`→`evIci` ⇒ durum `eve` | koy `paspas`→`kapiOnu` ⇒ durum `` [erken]<br>koy `yumak`→`evIci` ⇒ durum `` [erken] |
| 2 | `kapi` hedefine koşar; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Yağmur bastırdı! Çamurlu ayaklarla eve koşuyor.» | 2a: `paspas` → `kapiOnu` | koy `paspas`→`kapiOnu` ⇒ durum `silin`<br>koy `paspas`→`cocuk` ⇒ durum `silin` | koy `yumak`→`evIci` ⇒ durum `` [erken] |
| 3 | `paspas` hedefine gider; varınca bekler — plan: «Paspas! Ayaklarını silip öyle girecek.» | 3a: `paspas` (dokun/al) | dokun `paspas`→`silindi` ⇒ durum `kedi` | - |
| 4 | `kedi` hedefine koşar; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Ayaklar temiz. Ama kedi yağmurda: onu kovalayıp çamura dalacak!» | 4a: `yumak` → `evIci` | koy `yumak`→`evIci` ⇒ durum `icerde` | - |
| 5 | `kedi` hedefine koşar; varınca başarı — plan: «Kedi içeri daldı! Çocuk da peşinden, kupkuru.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 15

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `pelerin` | Çarşafı ipten çekti, pelerin yaptı: süper kahraman çamura uçtu! | Pulled the sheet off the line and made a cape: a superhero flew into the mud! |  |
| `carsafCamur` | Çarşaf yerde, yağmur yağıyor: üstüne bastı, çarşaf çamur kızağı oldu! | Sheet on the ground, rain falling: stepped on it, the sheet became a mud slide! |  |
| `hayalet` | Islak çarşaf denizlikten kaydı, çocuğun başına düştü: çamurdaki hayalet! | Wet sheet slipped off the line onto the kid's head: a ghost made of mud! |  |
| `camurHali` | Çamurlu ayaklar halıya bastı: halıda yağmur sonrası patika! | Muddy feet stepped on the rug: a post-rain trail on the carpet! |  |
| `havluCamur` | Havlu çamur rengi oldu, ayaklar hâlâ çamurlu: doğru halıya! | The towel turned mud-colored, feet still muddy: straight onto the rug! |  |
| `kapiCamur` | Kapı kolu tam boyuna göre: açtı, çamurla içeri daldı! | The door handle is just the right height: opened it, rushed in with mud! |  |
| `kediCamur` | Kediyi kovaladı, ikisi birden çamura daldı: iki çamur topu! | Chased the cat, both dove into the mud: two mud balls! |  |
| `yumakCamur` | Yumak dışarıda kaldı: kedi yumağın, çocuk kedinin peşinde, hepsi çamurda! | Yarn left outside: the cat chasing the yarn, the kid chasing the cat, all in the mud! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `carsaf` | SurukleEsya | çocuğun hedefi | 2.03 | -0.30 | 1.41 | görünür (%100) | evet | 252 |
| 2 | `kapi` | DokunEsya | çocuğun hedefi | -1.36 | 3.25 | 1.02 | görünür (%100) | hayır | 516 |
| 2a,3,3a | `paspas` | SurukleEsya | çocuğun hedefi | 1.60 | 0.95 | 0.01 | görünür (%56) | evet | 157 |
| 4,5 | `kedi` | Hayvan | çocuğun hedefi | -1.74 | 0.75 | 0.16 | görünür (%100) | hayır | 196 |
| 4a | `yumak` | SurukleEsya | oyuncu adımı | 2.19 | 1.45 | 0.52 | görünür (%100) | evet | 70 |
| →1a | `sepet` | Yuva | adımın yeri | 1.20 | 0.35 | 0.30 | görünür (%100) | evet | 66 |
| →2a | `kapiOnu` | Yuva | adımın yeri | -0.90 | 2.12 | 0.00 | görünür (%100) | hayır | 126 |
| →4a | `evIci` | Yuva | adımın yeri | -0.90 | 3.30 | 0.02 | görünür (%100) | hayır | 118 |
|  | `havlu` | SurukleEsya | dikkat dağıtıcı / serbest | 1.20 | 0.34 | 0.34 | görünür (%100) | evet | 108 |
|  | `kova` | SurukleEsya | dikkat dağıtıcı / serbest | 0.48 | -1.55 | 0.25 | görünür (%89) | hayır | 112 |
|  | `musluk` | DokunEsya | dikkat dağıtıcı / serbest | 0.15 | 2.43 | 0.53 | görünür (%100) | hayır | 48 |

- **Çocuk başlangıcı:** x 1.65, z 1.70; bakış ön (−z) (168°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 55° yatay / 16° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.8, z 0.8)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 12.6 m (kuş uçuşu 10.1 m)


---

## Seviye 33 — Yer lav oldu! Yataktan küp adalarına atlayacak.

*EN:* The floor is lava! Jumping from the bed onto the cube islands.

- **Dünya / World:** 1 · **Kimlik:** `Sv33` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil C (köşe cumbası (2 pencere + L sedir)) · `CocukOdasi_C` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Lav söndü, kahraman uyudu. / *Lava cooled, the hero fell asleep.*

![Seviye 33 kuşbakışı ve oyun kamerası](gorsel/Sv033.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `yatakKenari` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `kup1` → `oyuncakSepeti` «Halıdaki üç küpü hasır sepete topla.»<br>1b: `kup2` → `oyuncakSepeti` «Halıdaki üç küpü hasır sepete topla.»<br>1c: `kup3` → `oyuncakSepeti` «Halıdaki üç küpü hasır sepete topla.» | dokun `kupler`→`toplandi` ⇒ durum `uyku` | koy `fare`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `yatakKenari` hedefine gider; varınca başarı — plan: «Adalar toplandı, lav kurudu: esneyerek yatağa!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 4

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `ada` | Yatağa tırmandı, küp adasına atladı: ada kaydı, popo üstü pat! | Climbed onto the bed, jumped onto a cube island: the island slid, bottom first, thud! |  |
| `kupYatak` | Yataktaki küp tramplen oldu: küp tavana, çocuk yorganın altına! | The cube on the bed became a trampoline: cube to the ceiling, kid under the blanket! |  |
| `yastikSavasi` | Yastığı kaptı: yastık savaşı! Oda kuş tüyü kar küresi oldu. | Grabbed the pillow: pillow fight! The room became a snow globe of feathers. | yatakYastigi |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `yatakKenari` | Etkilesimli | çocuğun hedefi | 1.38 | 0.88 | 0.35 | görünür (%89) | evet | 666 |
| 1a | `kup1` | SurukleEsya | oyuncu adımı | 0.35 | 0.70 | 0.11 | görünür (%100) | evet | 84 |
| 1b | `kup2` | SurukleEsya | oyuncu adımı | -0.10 | 0.42 | 0.11 | görünür (%100) | evet | 107 |
| 1c | `kup3` | SurukleEsya | oyuncu adımı | -0.55 | 0.15 | 0.11 | görünür (%100) | evet | 108 |
| A | `kupler` | B5_Toplayici | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.00 | 0.00 | 0.00 | görünür (%100) | evet | 0 |
| G | `fare` | SurukleEsya | gizli çözüm | 1.70 | -0.50 | 0.32 | saklı (KucukDolap/AhsapTabla içinde/altında; açılınca/kaldırılınca görünür) | hayır | 88 |
| →1a,→1b,→1c | `oyuncakSepeti` | Yuva | adımın yeri | 0.40 | -0.60 | 0.02 | görünür (%100) | hayır | 112 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.65 | -0.50 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | -0.50 | 0.19 | ölçülmedi | - | - |
|  | `yatakYastigi` | SurukleEsya | dikkat dağıtıcı / serbest | 1.38 | 1.37 | 0.44 | görünür (%100) | evet | 240 |

- **Çocuk başlangıcı:** x -0.80, z 1.00; bakış sağ (+x) (93°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 35° yatay / 32° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.4 m (kuş uçuşu 1.4 m)


---

## Seviye 34 — "Daha saat yedi!" Televizyonu açmaya gidiyor.

*EN:* "It's only seven!" Heading off to turn on the TV.

- **Dünya / World:** 1 · **Kimlik:** `Sv38` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 26 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~26 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Saat dokuz oldu, uyku da tam vaktinde geldi. / *It's nine o'clock, and sleep arrived right on time.*

![Seviye 34 kuşbakışı ve oyun kamerası](gorsel/Sv034.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tv` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `saat` (dokun/al) «Duvar saatine dokunarak ilerlet: uyku çizelgesindeki saate getir.» | dokun `saat`→`9` ⇒ durum `uyku` | dokun `akvaryumIsigi`→`kapali` ⇒ durum `uyku` [GİZLİ] |
| 2 | `kanepe` hedefine gider; varınca başarı — plan: «Saat dokuz olmuş! Esneyerek kanepeye kıvrıldı.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `tvKendi` | Televizyonu kendisi açtı: ses sonuna kadar, bütün apartman uyandı! | Turned the TV on by themselves: volume all the way up, the whole building woke up! |  |
| `tv` | Kumanda çalıştı, çizgi film başladı: gece yarısı maratonu! | The remote worked, a cartoon started: a midnight marathon! |  |
| `kumandaVer` | Kumandayı kaptı: "Bir bölüm daha!" Kanal kanal gezdi, uyku kaçtı. | Grabbed the remote: "One more episode!" Flipped channel after channel, sleep ran away. |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `tv` | Televizyon | çocuğun hedefi | 2.26 | 1.40 | 0.58 | görünür (%100) | evet | 276 |
| 1a | `saat` | DuvarSaati | oyuncu adımı | 2.46 | 1.40 | 1.52 | görünür (%100) | evet | 88 |
| 2 | `kanepe` | Yuva | çocuğun hedefi | -1.77 | 0.15 | 0.35 | görünür (%100) | hayır | 313 |
| G | `akvaryumIsigi` | DokunEsya | gizli çözüm | 0.12 | 2.08 | 1.22 | görünür (%100) | evet | 29 |
|  | `kumanda` | SurukleEsya | dikkat dağıtıcı / serbest | -0.95 | -0.20 | 0.76 | görünür (%100) | evet | 107 |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.30 | 0.92 | 0.11 | çoğu örtülü (%22) | evet | 89 |
|  | `tvCekmece` | Acilir | dikkat dağıtıcı / serbest | 2.22 | 1.10 | 0.28 | ölçülmedi | - | - |
|  | `tvCekmeceSol` | Acilir | dikkat dağıtıcı / serbest | 2.22 | 1.70 | 0.28 | ölçülmedi | - | - |
|  | `yastik1` | SurukleEsya | dikkat dağıtıcı / serbest | -1.92 | -0.49 | 0.50 | görünür (%56) | hayır | 253 |
|  | `yastik2` | SurukleEsya | dikkat dağıtıcı / serbest | -1.92 | 0.77 | 0.47 | görünür (%89) | hayır | 188 |

- **Çocuk başlangıcı:** x -1.90, z -1.25; bakış arka-sağ (57°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 41° yatay / 35° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 7.1 m (kuş uçuşu 7.0 m)


---

## Seviye 35 — Zifiri karanlık! Çocuk korkuyla kapıya gidiyor.

*EN:* Pitch dark! The child is scared and heading for the door.

- **Dünya / World:** 1 · **Kimlik:** `Sv34` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil A (dikdörtgen temel oda) · `CocukOdasi` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Fener yandı, canavarlar kaçtı, uyku geldi. / *Flashlight on, monsters gone, sleep arrives.*

![Seviye 35 kuşbakışı ve oyun kamerası](gorsel/Sv035.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Karanlıktan korktu: parmak uçlarında kapıya gidiyor!» | 1a: `fener` (dokun/al) «Yastığı kaldır, altındaki fenere dokun: ışık yansın, korku kaçsın!» | dokun `fener`→`calisti` ⇒ BAŞARI | koy `ayi`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `fener`→`cocuk` ⇒ durum `` [erken] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kapi` | Kapıyı açıp anne-babanın yatağına daldı: babanın horlaması bitti, kimse uyuyamadı! | Opened the door and dove onto Mom and Dad's bed: Dad's snoring stopped, nobody could sleep! |  |
| `kirildi` | Çat! Lamba kırıldı, oda daha da karardı. | Crack! The lamp broke, the room got even darker. | lamba |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `kapi` | Etkilesimli | çocuğun hedefi | 1.50 | -1.48 | 0.00 | görünür (%100) | evet | 0 |
| 1a | `fener` | SurukleEsya | oyuncu adımı | 0.34 | 1.33 | 0.39 | saklı (yatakYastigi/Model içinde/altında; açılınca/kaldırılınca görünür) | hayır | 91 |
| G | `ayi` | SurukleEsya | gizli çözüm | -0.96 | 1.58 | 0.22 | görünür (%100) | hayır | 158 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.65 | -0.45 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | -0.45 | 0.19 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.62 | 1.12 | 0.09 | görünür (%100) | hayır | 94 |
|  | `lamba` | SurukleEsya | dikkat dağıtıcı / serbest | 1.78 | -0.33 | 0.64 | görünür (%100) | evet | 134 |
|  | `yatakYastigi` | SurukleEsya | dikkat dağıtıcı / serbest | 0.35 | 1.37 | 0.51 | görünür (%100) | hayır | 275 |

- **Çocuk başlangıcı:** x -0.95, z -0.95; bakış sağ (+x) (103°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 68° yatay / 48° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.2 m (kuş uçuşu 2.2 m)


---

## Seviye 36 — Baba kanepede uyuyor: gıcırtılı oyuncaklara basmasın!

*EN:* Dad is asleep on the sofa: don't let the kid step on the squeaky toys!

- **Dünya / World:** 1 · **Kimlik:** `Yp36_Baba` · **Tür:** Zincirleme
- **Oda / Room:** Salon · şekil B (L tipi (arka-sağ köşe 1,6 × 1,6 m içeri; pencere basamakta)) · `Salon_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Tek gıcırtı yok: baba da çocuk da horul horul. / *Not a single squeak: Dad and the kid are both snoring away.*

![Seviye 36 kuşbakışı ve oyun kamerası](gorsel/Sv036.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `ordek` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `ordek` → `sandikIci` «Oyuncağı sürükle, yavaşça açık sandığa bırak: atma, hoplatma!»<br>1b: `sandik` (dokun/al) «Sandığın kapağına dokun: kapansın, gıcırtı içeride kalsın.» | koy `ordek`→`sandikKapali` ⇒ durum `tavuk`<br>koy `ordek`→`dolapKapali` ⇒ durum `tavuk` | dokun `muzikKutusu`→`kuruldu` ⇒ durum `ninni` [GİZLİ]<br>koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>koy `tavuk`→`sandikKapali`/`dolapKapali` ⇒ durum `` [erken] |
| 2 | `tavuk` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Ördek sustu! Şimdi gözü lastik tavukta.» | 2a: `tavuk` → `sandikIci` «Oyuncağı sürükle, yavaşça açık sandığa bırak: atma, hoplatma!»<br>2b: `sandik` (dokun/al) «Sandığın kapağına dokun: kapansın, gıcırtı içeride kalsın.» | koy `tavuk`→`sandikKapali` ⇒ durum `uyku`<br>koy `tavuk`→`dolapKapali` ⇒ durum `uyku` | dokun `muzikKutusu`→`kuruldu` ⇒ durum `ninni` [GİZLİ]<br>koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kanepe` hedefine gider; varınca başarı — plan: «Oyuncaklar sandıkta, kedi rüyada: çocuk kanepede esniyor.» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `ninni` | `muzikKutusu` hedefine koşar; varınca başarı — plan: «Müzik kutusu çalıyor: ninniyi dinlemeye gidiyor!» | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 12

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `ordek` | Ördeği sıktı: VİİİK! Kedi tavana yapıştı. | Squeezed the duck: SQUEEEAK! The cat stuck to the ceiling. |  |
| `tavuk` | Lastik tavuk öttü: VAAAK! Kedi kanepenin arkasına ışınlandı. | Rubber chicken squawked: SKWAAAK! The cat teleported behind the couch. |  |
| `gicirti` | Oyuncak yere çarpıp öttü: VİİİK! Uyuyan kedi füze gibi kalktı. | Toy hit the floor and squeaked: SQUEEEAK! The sleeping cat shot up like a rocket. |  |
| `acikKalmis` | Kapak açık kalmış: oyuncağı kaptı, sıktı, VİİİK! | The lid was left open: grabbed the toy, squeezed it, SQUEEEAK! |  |
| `kanepe` | Kanepeye zıpladı, altındaki oyuncak bağırdı: VİİİK! | Jumped on the couch, the toy underneath shrieked: SQUEEEAK! |  |
| `verdin` | Oyuncağı eline verdin: ilk iş sıktı. Kedi tavanda! | You handed over the toy: first thing, squeezed it. The cat is on the ceiling! |  |
| `babaUyandi` | TANGIR! Baba kanepeden sıçradı: "Bu saatte bu ne gürültü?!" | CRASH! Dad jumped off the sofa: "What is all this noise at this hour?!" |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `ordek` | SurukleEsya | çocuğun hedefi | 0.15 | 1.01 | 0.08 | görünür (%100) | evet | 68 |
| 1b,2b | `sandik` | Acilir | oyuncu adımı | -2.25 | -0.60 | 0.42 | görünür (%100) | hayır | 461 |
| 2,2a | `tavuk` | SurukleEsya | çocuğun hedefi | 0.56 | -0.96 | 0.87 | görünür (%100) | evet | 123 |
| 3 | `kanepe` | Yuva | çocuğun hedefi | -1.20 | 1.75 | 0.35 | görünür (%78) | hayır | 219 |
| G | `muzikKutusu` | SurukleEsya | gizli çözüm | 2.27 | -1.59 | 1.02 | dolap/çekmece içinde | hayır | 74 |
| →1a,→2a | `sandikIci` | Yuva | adımın yeri | -2.20 | -0.60 | 0.06 | görünür (%100) | hayır | 144 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 2.25 | -1.60 | 0.47 | ölçülmedi | - | - |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | 0.49 | 1.32 | 0.10 | görünür (%100) | evet | 167 |
|  | `minder` | SurukleEsya | dikkat dağıtıcı / serbest | 1.60 | -0.30 | 0.14 | çoğu örtülü (%22) | evet | 172 |

- **Çocuk başlangıcı:** x -1.15, z -1.90; bakış arka-sağ (24°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 50° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x 0.6, z 1.4)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.8 m (kuş uçuşu 5.6 m)


---

## Seviye 37 — Gece yarısı acıktı: çatalla buzdolabındaki pastaya gidiyor!

*EN:* Midnight hunger: fork in hand, off to the cake in the fridge!

- **Dünya / World:** 1 · **Kimlik:** `Yp37_Sut` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~17 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Pasta sabaha kaldı, çocuk uykuya daldı. / *The cake waits for morning, the child drifts off to sleep.*

![Seviye 37 kuşbakışı ve oyun kamerası](gorsel/Sv037.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `buzdolabi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `kurabiye` → `dolapIci` «Önce tezgâhtaki kurabiyeyi kapaklı dolaba kaldır: şeker uykusunu kaçırmasın!» | koy `kurabiye`→`dolapIci` ⇒ durum `pasta` | dokun `isik`→`kapali` ⇒ BAŞARI [GİZLİ]<br>dokun `kupa`→`doldu` ⇒ durum `kupa`<br>koy `sut`→`cocuk` ⇒ durum `sut` |
| 2 | `buzdolabi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kurabiye dolapta! Ama çocuk hâlâ buzdolabındaki pastaya gidiyor.» | 2a: `sut` → `cocuk` «Adadaki ılık süt bardağını ona ver.» | koy `sut`→`cocuk` ⇒ durum `sut` | dokun `isik`→`kapali` ⇒ BAŞARI [GİZLİ]<br>dokun `kupa`→`doldu` ⇒ durum `kupa` |
| 3 | `odaYolu` hedefine gider; varınca başarı — plan: «Ilık süt! Çatalı bıraktı, bardağı aldı: içip yatağına gidecek.» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `kupa` | `kupa` hedefine koşar; varınca başarı — plan: «Ilık süt hazır! Kupaya koşuyor.» | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 4

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `pasta` | Buzdolabını açtı, çatalı pastaya daldırdı: gece yarısı krema şöleni, burnu bembeyaz! | Fridge open, fork in the cake: a midnight cream feast and a snow-white nose! |  |
| `seker` | Kurabiye şekeri uykusunu kaçırdı: pastaya koşar adım gitti! | Cookie sugar chased the sleep away: off to the cake at a run! |  |
| `sutTasti` | Süt taştı: ada bembeyaz göl, çocuk kaşıkla yüzüyor! | The milk overflowed: the island is a white lake, the kid is swimming with a spoon! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `buzdolabi` | Etkilesimli | çocuğun hedefi | -1.85 | 1.88 | 0.88 | görünür (%100) | evet | 611 |
| 1a | `kurabiye` | SurukleEsya | oyuncu adımı | 1.95 | 0.46 | 0.92 | görünür (%100) | hayır | 53 |
| 2a | `sut` | SurukleEsya | oyuncu adımı | 0.62 | -0.22 | 0.99 | görünür (%100) | hayır | 72 |
| 3 | `odaYolu` | Etkilesimli | çocuğun hedefi | 1.75 | -1.75 | 0.00 | kamera çeviremez | hayır | 0 |
| A | `kupa` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.45 | -0.40 | 0.99 | görünür (%100) | hayır | 75 |
| G | `isik` | DokunEsya | gizli çözüm | 2.21 | -0.95 | 1.10 | görünür (%100) | hayır | 38 |
| →1a | `dolapIci` | Yuva | adımın yeri | -0.10 | 2.01 | 0.06 | dolap/çekmece içinde | evet | 81 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `elma` | SurukleEsya | dikkat dağıtıcı / serbest | 1.12 | -0.30 | 0.97 | görünür (%100) | hayır | 50 |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_0` | Acilir | dikkat dağıtıcı / serbest | 0.92 | -0.57 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahCekmeceli_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | -0.57 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_0` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.68 | 0.43 | ölçülmedi | - | - |
|  | `kapak_MtfTezgahKilitli_1` | Acilir | dikkat dağıtıcı / serbest | 1.63 | 0.35 | 0.43 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.41 | -1.11 | 0.10 | görünür (%100) | hayır | 129 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 0.51 | -0.35 | 0.16 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.35, z -1.05; bakış arka (+z) (350°); ilk hedefe açı 0°; elinde `Catal`
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 15° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 6.8 m (kuş uçuşu 6.7 m)


---

## Seviye 38 — Gece banyoda: ördek denizaltı olacak!

*EN:* Night in the bathroom: the duck is about to become a submarine!

- **Dünya / World:** 1 · **Kimlik:** `Yp38_Gece` · **Tür:** Zincirleme
- **Oda / Room:** Banyo · şekil D (çamaşır/havlu nişi (sağ duvar arka parçası dışa, raf dolabı + bitki)) · `Banyo_D` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ördek evde kaldı, tesisat kurtuldu! / *Duck stayed home, plumbing survived!*

![Seviye 38 kuşbakışı ve oyun kamerası](gorsel/Sv038.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `klozet` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `klozetVanasi` (dokun/al) | dokun `klozetVanasi`→`kapali` ⇒ durum `lavabo` | dokun `anaVana`→`kapali` ⇒ durum `kuruKlozet` [GİZLİ]<br>koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kopukYeri` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Sifon boşa bastı: ördeği lavabodan gönderecek!» | 2a: `lavaboDolabi` → `anaVana` | dokun `anaVana`→`kapali` ⇒ durum `kuru` | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kopukYeri` hedefine gider; varınca başarı — plan: «Musluk kupkuru: ördek lavaboda kuru kuru yüzüyor!» | «Su yok, macera yok: ördek güvende!» | - | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `kuruKlozet` | `klozet` hedefine gider; varınca başarı — plan: «Ana vana kapandı: sifon da musluk da kupkuru!» | «Su yok, macera yok: ördek güvende!» | koy `havlu`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 5

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sifon` | Gurul gurul! Ördek sifondan denize açıldı: vak... vak... gitti! | Gurgle gurgle! Duck sailed off down the flush to sea: quack... quack... gone! |  |
| `lavaboTasti` | Ördeği gidere tıktı, musluğu sonuna kadar açtı: lavabo taştı, banyo havuz! | Stuffed the duck in the drain, faucet full blast: sink overflowed, bathroom became a pool! |  |
| `rulo` | Ruloyu kaptı: ördeğe kâğıttan sal yaptı, sal da ördek de sifona! | Grabbed the roll: made the duck a paper raft, raft and duck into the toilet! | rulo |
| `tabure` | Tabureye çıktı, sifona tepeden bastı: ördek kaptan köprüsünden el salladı! | Climbed on the stool, pressed the flush from above: duck waved from the captain's bridge! |  |
| `tabureLavabo` | Tabureyi lavaboya dayadı: musluk sonuna kadar, lavabo şelale oldu! | Leaned the stool on the sink: faucet full blast, sink became a waterfall! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `klozet` | Yuva | çocuğun hedefi | 1.03 | 1.03 | 0.41 | görünür (%100) | evet | 77 |
| 1a | `klozetVanasi` | DokunEsya | oyuncu adımı | 1.44 | 0.66 | 0.24 | görünür (%56) | evet | 105 |
| 2,3 | `kopukYeri` | Yuva | çocuğun hedefi | 1.16 | -0.21 | 0.82 | dolap/çekmece içinde | hayır | 95 |
| 2a | `lavaboDolabi` | Acilir | oyuncu adımı | 1.22 | 0.00 | 0.48 | görünür (%100) | hayır | 416 |
| G | `havlu` | SurukleEsya | gizli çözüm | -1.00 | -0.61 | 0.04 | görünür (%100) | evet | 239 |
| →2a,G | `anaVana` | DokunEsya | gizli çözüm | 1.40 | -0.16 | 0.40 | saklı (lavaboDolabi/Lavabo içinde/altında; açılınca/kaldırılınca görünür) | hayır | 250 |
|  | `aynaDolabi` | Acilir | dikkat dağıtıcı / serbest | 1.37 | 0.00 | 1.55 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | 0.99 | 0.17 | 0.40 | ölçülmedi | - | - |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | -0.55 | 0.45 | 0.02 | görünür (%100) | evet | 364 |
|  | `rulo` | SurukleEsya | dikkat dağıtıcı / serbest | 1.23 | 1.23 | 0.85 | görünür (%100) | evet | 61 |
|  | `rulo2` | SurukleEsya | dikkat dağıtıcı / serbest | 1.21 | 0.17 | 0.11 | dolap/çekmece içinde | evet | 49 |
|  | `sabun` | SurukleEsya | dikkat dağıtıcı / serbest | 1.36 | -0.22 | 0.85 | görünür (%100) | hayır | 56 |
|  | `tabure` | SurukleEsya | dikkat dağıtıcı / serbest | -0.35 | -1.10 | 0.11 | görünür (%100) | evet | 261 |

- **Çocuk başlangıcı:** x -0.90, z -0.20; bakış arka-sağ (57°); ilk hedefe açı 0°; elinde `B2_OrdekGorsel`
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 41° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.5 m (kuş uçuşu 2.4 m)


---

## Seviye 39 — Elektrik kesildi! Çocuk karanlıkta dış kapıya gidiyor.

*EN:* Power is out! The kid heads for the front door in the dark.

- **Dünya / World:** 1 · **Kimlik:** `Sv39` · **Tür:** Zincirleme
- **Oda / Room:** Koridor · şekil D (ahşap kemer (arka kapı önü)) · `Koridor_D` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Işıklar geldi, korku gitti, uyku geldi. / *Lights are back, fear is gone, sleep arrives.*

![Seviye 39 kuşbakışı ve oyun kamerası](gorsel/Sv039.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `disKapi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `pil` → `fenerPil` «Konsolun alt çekmecesindeki pili üst çekmecedeki fenere tak.»<br>1b: `fener` (dokun/al) «Fenere dokun: karanlıkta sigorta kutusunu bul!» | dokun `fener`→`calisti` ⇒ durum `salter` | koy `fener`→`cocuk` ⇒ durum `` [erken] |
| 2 | `sigortaKutusu` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Fener yandı, sigorta kutusu göründü! Ama şalteri kendisi kaldıracak!» | 2a: `sigortaKutusu` (dokun/al) «Sigorta kutusunu aç, kırmızı şalteri kaldır: ışıklar gelsin!»<br>2b: `salter` (dokun/al) «Sigorta kutusunu aç, kırmızı şalteri kaldır: ışıklar gelsin!» | dokun `salter`→`acik` ⇒ durum `uyku` | koy `fener`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `odaYolu` hedefine gider; varınca başarı — plan: «Işıklar geldi! Esneyerek odasına gidiyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kapi` | Karanlıkta dış kapıyı açtı: pijamayla komşunun zilini çaldı, ding dong! | Opened the front door in the dark: rang the neighbor's bell in pajamas, ding dong! |  |
| `pilVer` | Pili cebine attı: "Bu benim uğurlu taşım!" Karanlıkta kapıya koştu. | Stuffed the battery in a pocket: "This is my lucky charm!" Ran to the door in the dark. |  |
| `tirmanma` | Ayakkabılığa tırmandı, şaltere uzandı: ayakkabılar şelale gibi döküldü! | Climbed onto the shoe rack to reach the switch: shoes poured out like a waterfall! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `disKapi` | Etkilesimli | çocuğun hedefi | 0.10 | 2.70 | 1.00 | görünür (%100) | evet | 0 |
| 1a | `pil` | SurukleEsya | oyuncu adımı | 0.95 | 1.95 | 0.45 | görünür (%44) | evet | 38 |
| 1b,G | `fener` | SurukleEsya | gizli çözüm | 0.95 | 1.70 | 0.65 | saklı (KrdKonsol/Dresuar içinde/altında; açılınca/kaldırılınca görünür) | evet | 78 |
| 2,2a | `sigortaKutusu` | Acilir | çocuğun hedefi | 1.13 | -1.75 | 1.55 | görünür (%100) | hayır | 245 |
| 2b | `salter` | DokunEsya | oyuncu adımı | 1.15 | -1.75 | 1.48 | dolap/çekmece içinde | hayır | 82 |
| 3 | `odaYolu` | Etkilesimli | çocuğun hedefi | -0.55 | -2.20 | 0.00 | görünür (%100) | hayır | 0 |
| →1a | `fenerPil` | Yuva | adımın yeri | 0.95 | 1.64 | 0.67 | saklı (KrdKonsol/Dresuar içinde/altında; açılınca/kaldırılınca görünür) | evet | 59 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `terlik1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.35 | 0.90 | 0.05 | görünür (%100) | evet | 92 |
|  | `terlik2` | SurukleEsya | dikkat dağıtıcı / serbest | -0.18 | 1.02 | 0.05 | görünür (%100) | evet | 88 |

- **Çocuk başlangıcı:** x -0.15, z -1.75; bakış arka (+z) (4°); ilk hedefe açı 1°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 24° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 8.9 m (kuş uçuşu 8.8 m)


---

## Seviye 40 — Uyku vakti! Ama çocuğun aklında üç plan var...

*EN:* Bedtime! But the kid has three plans...

- **Dünya / World:** 1 · **Kimlik:** `Yp40_Final` · **Tür:** Zincirleme
- **Oda / Room:** CocukOdasi · şekil A (dikdörtgen temel oda) · `CocukOdasi` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 43 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** İyi geceler! Bütün planlar suya düştü. / *Good night! Every plan foiled.*

![Seviye 40 kuşbakışı ve oyun kamerası](gorsel/Sv040.jpg)

*Not: bölüm açılışta kamera kaydı (geri sarma) oynatır; görsel, kayıt kapatılıp canlı ana dönülerek çekildi.*

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kurabiye` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `kurabiye` → `kule` | dokun `kurabiyeKutusu`→`bantlandi` ⇒ durum `pencere`<br>koy `kurabiye`→`kule` ⇒ durum `pencere`<br>koy `kurabiye`→`yuksek` ⇒ durum `pencere` | dokun `saat`→`9` ⇒ durum `uyku` [GİZLİ]<br>koy `kurabiye`→`dolapKapali` ⇒ durum `pencere` |
| 2 | `pencere` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Kurabiye yok: pencereden yıldızlara bakacak!» | 2a: `cizme` (dokun/al) «Kayıtta kedi anahtarı sarı çizmeye düşürdü: çizmeye dokun!»<br>2b: `anahtar` → `pencereKilidi` «Anahtarı pencerenin kilidine tak.» | koy `anahtar`→`pencereKilidi` ⇒ durum `lamba` | dokun `saat`→`9` ⇒ durum `uyku` [GİZLİ] |
| 3 | `geceLambasi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Şimdi gece lambasına gidiyor!» | 3a: `pil` → `fenerPil` «Dolaptaki pili yastığın altındaki fenere tak.»<br>3b: `fener` (dokun/al) «Fenere dokunup yak.» | dokun `fener`→`calisti` ⇒ BAŞARI | dokun `saat`→`9` ⇒ durum `uyku` [GİZLİ] |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `uyku` | `yatakKenari` hedefine gider; varınca başarı — plan: «Saat dokuz: esneyerek yatağına gidiyor.» | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 8

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kurabiye` | Kutuya uzandı, kapak fırladı: kurabiye yağmuru! | A reach for the box, the lid flew off: cookie rain! | kurabiye |
| `kurabiyeAlcak` | Kutu yetişilecek yerdeydi: halı kırıntı tarlası oldu! | The box was within reach: the rug became a crumb field! | kurabiye |
| `kurabiyeYatak` | Yatakta kurabiye partisi: çarşaf kırıntı denizi! | Cookie party in bed: the sheets are a sea of crumbs! | kurabiye |
| `pencere` | Dolaba tırmandı, pencereyi ardına kadar açtı: rüzgâr perdeleri uçurdu! | Up the dresser and the window flung wide open: the wind sent the curtains flying! |  |
| `anahtarVer` | Anahtar çocukta: kilidi kendisi açtı, terlikler bahçeye uçtu! | The kid got the key: unlocked the door all alone, and the slippers flew into the garden! |  |
| `lambaSokuldu` | Pıt! Gece lambasını prizden çekerken sigorta attı: oda zifiri karanlık! | Pop! Pulling the night light from the socket tripped the fuse: pitch dark! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `kurabiye` | SurukleEsya | çocuğun hedefi | -1.20 | 1.76 | 1.01 | dolap/çekmece içinde | evet | 99 |
| 2 | `pencere` | Etkilesimli | çocuğun hedefi | -1.05 | 1.60 | 0.95 | görünür (%100) | evet | 0 |
| 2a | `cizme` | DokunEsya | oyuncu adımı | -1.62 | -1.22 | 0.14 | görünür (%100) | hayır | 206 |
| 2b | `anahtar` | SurukleEsya | oyuncu adımı | -1.47 | -1.12 | 0.01 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3 | `geceLambasi` | Etkilesimli | çocuğun hedefi | 0.56 | 1.95 | 0.30 | görünür (%100) | evet | 51 |
| 3a | `pil` | SurukleEsya | oyuncu adımı | -0.92 | 1.72 | 0.10 | dolap/çekmece içinde | evet | 46 |
| 3b | `fener` | SurukleEsya | oyuncu adımı | 1.39 | 1.35 | 0.39 | saklı (yatakYastigi/Model içinde/altında; açılınca/kaldırılınca görünür) | hayır | 79 |
| G | `saat` | DuvarSaati | gizli çözüm | 1.68 | 1.96 | 1.59 | görünür (%100) | hayır | 104 |
| →1a | `kule` | Yuva | adımın yeri | -0.12 | 1.70 | 1.50 | görünür (%100) | evet | 115 |
| →2b | `pencereKilidi` | Yuva | adımın yeri | -0.70 | 1.88 | 1.48 | görünür (%100) | evet | 75 |
| →3a | `fenerPil` | Yuva | adımın yeri | 1.32 | 1.32 | 0.41 | saklı (yatakYastigi/Model içinde/altında; açılınca/kaldırılınca görünür) | hayır | 61 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -1.05 | 1.76 | 0.47 | ölçülmedi | - | - |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.29 | -0.29 | 0.17 | görünür (%100) | evet | 278 |
|  | `koliBandi` | SurukleEsya | dikkat dağıtıcı / serbest | 0.30 | -0.60 | 0.04 | görünür (%100) | hayır | 101 |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | 0.10 | -0.22 | 0.11 | görünür (%100) | hayır | 116 |
|  | `lamba` | SurukleEsya | dikkat dağıtıcı / serbest | -0.86 | 1.79 | 1.14 | dolap/çekmece içinde | evet | 146 |
|  | `yatakYastigi` | SurukleEsya | dikkat dağıtıcı / serbest | 1.38 | 1.37 | 0.51 | görünür (%100) | hayır | 241 |
|  | `yumak` | SurukleEsya | dikkat dağıtıcı / serbest | -0.75 | -0.77 | 0.07 | görünür (%100) | evet | 157 |

- **Çocuk başlangıcı:** x -0.95, z -0.95; bakış arka (+z) (354°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 23° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.3, z -0.3)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.0 m (kuş uçuşu 3.8 m)

