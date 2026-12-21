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

# Dünya 2 — Büyük Kaçış (41–80)

## Seviye 41 — Annenin parfümüne koşuyor: makyaj masasından fıs fıs sıkacak!

*EN:* Heading for Mum's perfume: spritz, spritz all over the vanity!

- **Dünya / World:** 2 · **Kimlik:** `D2_41_SismeYatak` · **Tür:** Sirali
- **Oda / Room:** EbeveynOdasi · şekil A (dikdörtgen temel oda) · `EbeveynOdasi` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Minder şişti: çocuk parfümü unutup mindere zıpladı! / *The cushion is pumped up: the kid forgot the perfume and jumped onto it!*

![Seviye 41 kuşbakışı ve oyun kamerası](gorsel/Sv041.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `parfum` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `pompa` (dokun/al) «El pompasına dokun, minderi yeşil çizgiye kadar şişir!» | dokun `minder`→`sisirildi` ⇒ durum `zipla` | koy `uykuMaskesi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `minder` hedefine koşar; varınca başarı — plan: «Kocaman minder! Parfümü bırakıp ona koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `parfum` | Fıs fıs fıs: oda pembe parfüm bulutuna döndü! | Spritz spritz spritz: the room is a pink perfume cloud! |  |
| `patladi` | GÜM! Fazla pompaladın: şişme minder patladı! | BANG! Too much pumping: the inflatable cushion burst! |  |
| `kirildi` | Parfüm şişesi yere düştü, tuzla buz! | The perfume bottle hit the floor and shattered! | parfum |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `parfum` | SurukleEsya | çocuğun hedefi | 2.08 | 1.55 | 0.86 | görünür (%100) | evet | 57 |
| 1a | `pompa` | SurukleEsya | oyuncu adımı | 1.15 | -0.73 | 0.17 | görünür (%100) | hayır | 115 |
| 2 | `minder` | SurukleEsya | çocuğun hedefi | 0.56 | -0.35 | 0.03 | görünür (%100) | evet | 244 |
| G | `uykuMaskesi` | SurukleEsya | gizli çözüm | 0.12 | 2.19 | 0.48 | görünür (%100) | evet | 89 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.19 | ölçülmedi | - | - |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.30 | -0.90 | 0.09 | görünür (%100) | evet | 108 |
|  | `makyajCekmece` | Acilir | dikkat dağıtıcı / serbest | 1.96 | 1.55 | 0.63 | ölçülmedi | - | - |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | 1.40 | 0.20 | 0.06 | görünür (%100) | evet | 35 |

- **Çocuk başlangıcı:** x -1.90, z -1.15; bakış arka-sağ (55°); ilk hedefe açı 1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 38° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.3 m (kuş uçuşu 5.3 m)


---

## Seviye 42 — Balonlu şeker sepeti balkon masasında: çocuk hepsini kapacak!

*EN:* A balloon candy basket on the balcony table: the kid will grab it all!

- **Dünya / World:** 2 · **Kimlik:** `D2_42_BalkonSepeti` · **Tür:** Sirali
- **Oda / Room:** Balkon · şekil A (dikdörtgen temel oda) · `Balkon` · sınır x[-2.25, 2.25] z[-1.60, 1.60] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~4 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kurdele kesildi: sepet balonlarla tentenin altına uçtu! / *Ribbon cut: the basket floated up under the awning on its balloons!*

![Seviye 42 kuşbakışı ve oyun kamerası](gorsel/Sv042.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sepet` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `makas` (dokun/al) «Saksı rafındaki makasa dokun, sepeti tutan kurdeleyi kes!» | dokun `kurdele`→`kesildi` ⇒ BAŞARI | koy `firilak`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `devirdi` | Sepeti kaptı: çilekler ve şekerler balkona yağdı! | Grabbed the basket: strawberries and candy rained over the balcony! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `sepet` | Etkilesimli | çocuğun hedefi | 0.36 | 0.55 | 0.91 | görünür (%56) | evet | 771 |
| 1a | `makas` | SurukleEsya | oyuncu adımı | 2.06 | 0.10 | 1.31 | görünür (%100) | evet | 96 |
| G | `firilak` | SurukleEsya | gizli çözüm | -1.51 | 1.14 | 0.14 | görünür (%100) | hayır | 122 |
|  | `saksi1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.85 | 1.30 | 0.16 | görünür (%100) | evet | 92 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | -1.90 | -1.20 | 0.16 | görünür (%100) | hayır | 210 |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | -0.60 | -0.90 | 0.06 | görünür (%100) | evet | 63 |

- **Çocuk başlangıcı:** x -1.40, z -1.00; bakış arka-sağ (49°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.45, z -1.45; bakış 61° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.5 m (kuş uçuşu 1.5 m)


---

## Seviye 43 — Annenin tatil valizi açık: çocuk içine dalıp kıyafet fırlatacak!

*EN:* Mum's holiday suitcase is open: the kid will dive in and fling clothes!

- **Dünya / World:** 2 · **Kimlik:** `D2_43_TatilValizi` · **Tür:** Zincirleme
- **Oda / Room:** EbeveynOdasi · şekil B (L tipi (arka-sağ köşe 1,6 × 1,6 m içeri; pencere basamakta)) · `EbeveynOdasi_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~6 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Valiz kapandı ve kilitlendi: tatil kıyafetleri yerli yerinde! / *Suitcase zipped and locked: the holiday clothes stay put!*

![Seviye 43 kuşbakışı ve oyun kamerası](gorsel/Sv043.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `valiz` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `valiz` (dokun/al) «Valize dokun, fermuarı boydan boya çekip kapat.» | dokun `valiz`→`fermuarKapali` ⇒ durum `kilitle` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `valiz` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) — plan: «Fermuar kapandı ama geri açmaya çalışıyor!» | 2a: `anahtar` → `valizKilit` «Komodindeki küçük anahtarı valizin kilidine tak.» | koy `anahtar`→`valizKilit` ⇒ BAŞARI | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `corapYagmuru` | Çorap ve şapka yağmuru: yatak odası gardırop patlamasına döndü! | A rain of socks and hats: the bedroom looks like a wardrobe exploded! |  |
| `geriActi` | Fermuarı geri açtı: kıyafetler yine her yerde! | Unzipped it again: clothes everywhere once more! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2 | `valiz` | Etkilesimli | çocuğun hedefi | 0.55 | 0.34 | 0.24 | görünür (%100) | evet | 201 |
| 2a | `anahtar` | SurukleEsya | oyuncu adımı | 0.09 | 2.14 | 0.46 | görünür (%100) | hayır | 46 |
| G | `gozluk` | SurukleEsya | gizli çözüm | 1.30 | -1.35 | 0.05 | görünür (%100) | evet | 95 |
| →2a | `valizKilit` | Yuva | adımın yeri | 0.76 | 0.26 | 0.29 | görünür (%100) | evet | 65 |
|  | `kapak_Gardirop_0` | Acilir | dikkat dağıtıcı / serbest | 2.46 | -2.11 | 0.77 | ölçülmedi | - | - |
|  | `kapak_Gardirop_1` | Acilir | dikkat dağıtıcı / serbest | 2.46 | -1.69 | 0.77 | ölçülmedi | - | - |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.19 | ölçülmedi | - | - |
|  | `yastik` | SurukleEsya | dikkat dağıtıcı / serbest | -1.20 | -0.50 | 0.09 | görünür (%100) | hayır | 428 |

- **Çocuk başlangıcı:** x -1.00, z -2.20; bakış arka-sağ (31°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 63° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.2 m (kuş uçuşu 2.2 m)


---

## Seviye 44 — Kilerde musluk açık: çocuk leğende köpük havuzu kuracak!

*EN:* The pantry tap is running: the kid will make a foam pool in the tub!

- **Dünya / World:** 2 · **Kimlik:** `D2_44_KilerRuzgar` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Su kesildi, rüzgâr çanı çaldı: çocuk çanın sesine bayıldı! / *Water off, the wind chime rang: the kid loves the sound!*

![Seviye 44 kuşbakışı ve oyun kamerası](gorsel/Sv044.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `legen` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `vana` (dokun/al) «Duvardaki vana çarkına dokunup kiler suyunu kapat.» | dokun `vana`→`kapali` ⇒ durum `can` | koy `mandal`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `legen` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Su kesildi ama köpük için hâlâ leğende!» | 2a: `sacKurutma` (dokun/al) «Saç kurutma makinesini ütü masasındaki rüzgâr çanına tut.» | dokun `ruzgarCani`→`caldi` ⇒ durum `dinle` | koy `mandal`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `ruzgarCani` hedefine koşar; varınca başarı — plan: «Şıngır şıngır! Çanın sesine koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sel` | Yumuşatıcı ve su: kiler köpük seline döndü! | Fabric softener and water: the pantry became a foam flood! |  |
| `kopurdu` | Fışşş! Sıcak hava leğene değdi: kiler köpük dağına gömüldü! | Whoosh! Hot air hit the tub: the pantry is buried in a mountain of foam! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `legen` | SurukleEsya | çocuğun hedefi | 0.90 | 0.35 | 0.14 | görünür (%100) | evet | 115 |
| 1a | `vana` | DokunEsya | oyuncu adımı | -0.11 | 1.43 | 0.24 | görünür (%78) | evet | 114 |
| 2a | `sacKurutma` | SurukleEsya | oyuncu adımı | -0.87 | -0.73 | 0.14 | görünür (%100) | evet | 224 |
| 3 | `ruzgarCani` | Etkilesimli | çocuğun hedefi | 0.60 | 1.25 | 1.22 | görünür (%100) | hayır | 196 |
| G | `mandal` | SurukleEsya | gizli çözüm | 0.20 | -1.10 | 0.06 | görünür (%100) | hayır | 105 |
|  | `sampuan` | SurukleEsya | dikkat dağıtıcı / serbest | -0.75 | 1.22 | 0.82 | görünür (%100) | hayır | 111 |

- **Çocuk başlangıcı:** x -1.00, z -1.10; bakış arka-sağ (53°); ilk hedefe açı 0°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 38° yatay / 56° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.4 m (kuş uçuşu 2.4 m)


---

## Seviye 45 — Babanın maket gemisi sehpada: çocuk onunla deniz savaşı oynayacak!

*EN:* Dad's model ship is on the table: the kid wants a sea battle!

- **Dünya / World:** 2 · **Kimlik:** `D2_45_BalkonZili` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kuşlar balkona geldi: çocuk gemiyi bırakıp pencereye koştu! / *Birds came to the balcony: the kid left the ship and ran to the window!*

![Seviye 45 kuşbakışı ve oyun kamerası](gorsel/Sv045.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `gemi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `yem` → `yemlik` «KAM 2 düğmesiyle balkona geç, yemi kuş yemliğine dök.» | koy `yem`→`yemlik` ⇒ durum `kuslar` | koy `ayi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kanepe` hedefine koşar; varınca başarı — plan: «Cik cik! Balkondan kuş sesleri geliyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `gemi` | Fırtınaaa! Maket gemi sehpadan denize, yani halıya düştü! | Storm ahoy! The model ship fell off the table into the sea, er, the rug! | gemi |
| `kirildi` | Maket gemi kırıldı: direkler her yerde! | The model ship broke: masts everywhere! | gemi |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `gemi` | SurukleEsya | çocuğun hedefi | 0.55 | 0.35 | 0.92 | görünür (%100) | evet | 142 |
| 1a | `yem` | SurukleEsya | oyuncu adımı | 5.60 | 0.10 | 0.09 | görünür (%100) (KAM 2) | evet (KAM 2) | 96 |
| 2 | `kanepe` | Yuva | çocuğun hedefi | -0.60 | 1.75 | 0.35 | görünür (%100) | evet | 212 |
| G | `ayi` | SurukleEsya | gizli çözüm | 2.30 | -1.30 | 0.28 | dolap/çekmece içinde | hayır | 126 |
| →1a | `yemlik` | Yuva | adımın yeri | 6.70 | 1.00 | 0.36 | görünür (%100) (KAM 2) | evet (KAM 2) | 81 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | 2.25 | -1.30 | 0.47 | ölçülmedi | - | - |
|  | `saksi1` | SurukleEsya | dikkat dağıtıcı / serbest | 7.10 | -0.60 | 0.16 | görünür (%100) (KAM 2) | hayır (KAM 2) | 144 |

- **Çocuk başlangıcı:** x -2.05, z -1.00; bakış arka-sağ (62°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 33° yatay / 40° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (BALKON · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.2 m (kuş uçuşu 3.2 m)


---

## Seviye 46 — Çatıda kırmızı boya kutusu açık: çocuk fırçayı kapıp boyayacak!

*EN:* A red paint can is open in the attic: the kid will grab the brush and paint!

- **Dünya / World:** 2 · **Kimlik:** `D2_46_VidaliRobot` · **Tür:** Sirali
- **Oda / Room:** CatiGaraj · şekil A (dikdörtgen temel oda) · `CatiGaraj` · sınır x[-2.50, 2.50] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Robot pilini aldı, yürümeye başladı: çocuk peşine takıldı! / *The robot got its battery and started walking: the kid is following it!*

![Seviye 46 kuşbakışı ve oyun kamerası](gorsel/Sv046.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `boyaKutusu` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `robot` (dokun/al) «Robotun sırtındaki pil kapağına dokun, vidayı sola çevirip sök.» | dokun `robotKapak`→`vidaAcildi` ⇒ durum `pil` | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `boyaKutusu` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kapak açıldı ama robotun pili yok!» | 2a: `pil` → `robotPil` «Tezgâhtaki pili robotun pil yerine tak.» | koy `pil`→`robotPil` ⇒ durum `robotIzle` | koy `muzikKutusu`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `robot` hedefine koşar; varınca başarı — plan: «Bip bip! Robot uyandı!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `boyaFirtina` | Fırçayı salladı: çatı katı kırmızı puantiyeli oldu! | Waved the brush around: the attic is now red polka dots! |  |
| `kirildi` | Boya kutusu devrildi: yerde kırmızı göl! | The paint can tipped over: a red lake on the floor! | boyaKutusu |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `boyaKutusu` | SurukleEsya | çocuğun hedefi | -0.90 | 0.69 | 0.11 | görünür (%100) | evet | 80 |
| 1a,3 | `robot` | SurukleEsya | çocuğun hedefi | 0.35 | 1.73 | 1.06 | görünür (%100) | evet | 93 |
| 2a | `pil` | SurukleEsya | oyuncu adımı | 1.00 | 1.80 | 0.93 | görünür (%100) | evet | 39 |
| G | `muzikKutusu` | SurukleEsya | gizli çözüm | 1.90 | -0.30 | 0.07 | görünür (%100) | hayır | 74 |
| →2a | `robotPil` | Yuva | adımın yeri | 0.35 | 1.64 | 1.06 | görünür (%100) | evet | 62 |
|  | `kilim` | SurukleEsya | dikkat dağıtıcı / serbest | -0.30 | -0.20 | 0.01 | görünür (%100) | evet | 398 |
|  | `kup1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.40 | 0.60 | 0.09 | görünür (%100) | evet | 66 |
|  | `tezgahCekmece` | Acilir | dikkat dağıtıcı / serbest | 0.32 | 1.78 | 0.76 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 2.15, z 1.95; bakış sol (−x) (248°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.55, z -2.05; bakış 39° yatay / 28° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.0 m (kuş uçuşu 2.8 m)


---

## Seviye 47 — Masadaki yumurtaya koşuyor: una kırıp pasta yapacak!

*EN:* He's running at the egg on the table: he'll crack it into the flour and make a cake!

- **Dünya / World:** 2 · **Kimlik:** `D2_47_KurabiyeKoku` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil B (ada tezgâhlı (Yapi_MutfakAdasi bölümde boş yere)) · `Mutfak_B` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kurabiye kokusu yayıldı: çocuk burnunu kaldırıp masaya oturdu! / *The cookie smell spread: the kid sniffed the air and sat down at the table!*

![Seviye 47 kuşbakışı ve oyun kamerası](gorsel/Sv047.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `yumurta` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `sogan` → `dolapIci` «Önce soğan sepetini kapaklı dolaba kaldır: kötü koku vantilatöre karışmasın!» | koy `sogan`→`dolapIci` ⇒ durum `yumurta` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `koku`→`kokuCekti` ⇒ durum `kokuyaGit` |
| 2 | `yumurta` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) — plan: «Soğanlar dolapta! Ama çocuk hâlâ yumurtaya koşuyor.» | 2a: `kurabiyeTepsi` → `vantilatorOnu` «Ocaktaki sıcak kurabiye tepsisini vantilatörün önüne koy.» | dokun `koku`→`kokuCekti` ⇒ durum `kokuyaGit` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `vantilator` hedefine koşar; varınca başarı — plan: «Mmm, kurabiye kokusu! Burnunu izleyip geliyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 4

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `pasta` | Pasta zamanı! Yumurtayı una kırdı, mutfak bembeyaz! | Cake time! He cracked the egg into the flour, and the kitchen is snow-white! |  |
| `hapsu` | Soğan bulutu! HAPŞUUU: yumurta masadan zıpladı! | Onion cloud! ACHOOO: the egg jumped off the table! |  |
| `kirildi` | Yumurta masadan düştü: şap! | The egg fell off the table: splat! | yumurta |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `yumurta` | SurukleEsya | çocuğun hedefi | -1.35 | -0.10 | 0.81 | görünür (%100) | evet | 81 |
| 1a | `sogan` | SurukleEsya | oyuncu adımı | 1.85 | 1.15 | 0.98 | görünür (%100) | evet | 66 |
| 2a | `kurabiyeTepsi` | SurukleEsya | oyuncu adımı | -1.10 | 1.85 | 0.92 | görünür (%100) | hayır | 114 |
| 3 | `vantilator` | KokuBulutu | çocuğun hedefi | 1.60 | -0.91 | 0.17 | görünür (%100) | hayır | 114 |
| G | `elma` | SurukleEsya | gizli çözüm | 1.85 | 0.25 | 0.98 | görünür (%100) | hayır | 44 |
| →1a | `dolapIci` | Yuva | adımın yeri | -0.10 | 2.01 | 0.06 | dolap/çekmece içinde | evet | 81 |
| →2a | `vantilatorOnu` | Yuva | adımın yeri | 1.70 | -0.63 | 0.01 | görünür (%100) | hayır | 69 |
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

- **Çocuk başlangıcı:** x 1.00, z 0.30; bakış sol (−x) (261°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 38° yatay / 29° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.8 m (kuş uçuşu 3.7 m)


---

## Seviye 48 — Final! Makyaj çantası, valiz ve gardırop: çocuğun üç planı var!

*EN:* Finale! Makeup bag, suitcase and wardrobe: the kid has three plans!

- **Dünya / World:** 2 · **Kimlik:** `D2_48_MakyajFinal` · **Tür:** Zincirleme
- **Oda / Room:** EbeveynOdasi · şekil A (dikdörtgen temel oda) · `EbeveynOdasi` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Üç plan da suya düştü: çocuk robotla oynuyor, oda tertemiz! / *All three plans foiled: the kid is playing with the robot, the room is spotless!*

![Seviye 48 kuşbakışı ve oyun kamerası](gorsel/Sv048.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `makyajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `makyajCantasi` (dokun/al) «Makyaj çantasının fermuarını kapat.» | dokun `makyajCantasi`→`fermuarKapali` ⇒ durum `valiz` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `tatilValizi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Çanta kapandı: şimdi valize tırmanacak!» | 2a: `pompa` (dokun/al) «Pompayla şişme minderi şişir: valiz yerine ona zıplasın.» | dokun `minder`→`sisirildi` ⇒ durum `gardrop` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kapak_Gardirop_0` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Minderde zıpladı, şimdi gardıroptaki şapkalara uzanıyor!» | 3a: `robot` (dokun/al) «Komodindeki robotun pil kapağının vidasını sök.» | dokun `robotKapak`→`vidaAcildi` ⇒ durum `robotPil` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `kapak_Gardirop_0` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kapak açık: robota pil lazım!» | 4a: `pil` → `robotPil` «Yerdeki pili robota tak.» | koy `pil`→`robotPil` ⇒ durum `robotIzle` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 5 | `robot` hedefine koşar; varınca başarı — plan: «Robot yürüyor: şapkalar unutuldu!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `pudra` | Pof! Pembe pudra patlaması: çocuk pudra şekerine döndü! | Poof! A pink powder explosion: the kid looks like a sugar doughnut! |  |
| `valizDevrildi` | Valizin üstüne tırmandı: valiz devrildi, kıyafetler saçıldı! | Climbed onto the suitcase: it tipped over and clothes went flying! |  |
| `patladi` | GÜM! Şişme minder patladı! | BANG! The inflatable cushion burst! |  |
| `sapkaKulesi` | Şapka kulesi yıkıldı: çocuk şapkaların altında kaldı! | The hat tower collapsed: the kid is buried under hats! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `makyajCantasi` | Etkilesimli | çocuğun hedefi | 2.06 | 1.55 | 0.89 | görünür (%100) | evet | 67 |
| 2 | `tatilValizi` | Etkilesimli | çocuğun hedefi | 0.55 | 0.44 | 0.24 | görünür (%100) | evet | 198 |
| 2a | `pompa` | SurukleEsya | oyuncu adımı | -1.31 | -0.90 | 0.17 | görünür (%100) | evet | 177 |
| 3,4 | `kapak_Gardirop_0` | Acilir | çocuğun hedefi | 2.46 | -2.11 | 0.77 | görünür (%100) | hayır | 247 |
| 3a,5 | `robot` | SurukleEsya | çocuğun hedefi | 0.10 | 2.13 | 0.60 | görünür (%100) | evet | 84 |
| 4a | `pil` | SurukleEsya | oyuncu adımı | 1.50 | -1.10 | 0.02 | görünür (%100) | hayır | 43 |
| A | `minder` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -0.59 | -0.50 | 0.03 | görünür (%100) | evet | 281 |
| G | `gozluk` | SurukleEsya | gizli çözüm | -1.90 | -0.10 | 0.05 | görünür (%100) | hayır | 125 |
| →4a | `robotPil` | Yuva | adımın yeri | 0.10 | 2.04 | 0.60 | görünür (%100) | evet | 56 |
|  | `kapak_Gardirop_1` | Acilir | dikkat dağıtıcı / serbest | 2.46 | -1.69 | 0.77 | ölçülmedi | - | - |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.19 | ölçülmedi | - | - |
|  | `makyajCekmece` | Acilir | dikkat dağıtıcı / serbest | 1.96 | 1.55 | 0.63 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.90, z -1.15; bakış arka-sağ (55°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 38° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 10.1 m (kuş uçuşu 9.8 m)


---

## Seviye 49 — Bahçe hortumu çocuğun gözünde: balkonu su basacak!

*EN:* The kid has an eye on the garden hose: the balcony is about to flood!

- **Dünya / World:** 2 · **Kimlik:** `D2_49_SismeHavuz` · **Tür:** Sirali
- **Oda / Room:** Balkon · şekil A (dikdörtgen temel oda) · `Balkon` · sınır x[-2.25, 2.25] z[-1.60, 1.60] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Havuz şişti, doldu: küçük kaptan ördeğini yüzdürüyor! / *The pool is pumped up and full: the little captain is sailing the duck!*

![Seviye 49 kuşbakışı ve oyun kamerası](gorsel/Sv049.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `hortum` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `pompa` (dokun/al) «Önce pompayla balkondaki mini havuzu şişir.» | dokun `havuz`→`sisirildi` ⇒ durum `doldur` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `hortum` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Havuz şişti ama bomboş: hortuma koşuyor!» | 2a: `hortum` (dokun/al) «Hortumu tutup suyu şişen havuza doldur.» | dokun `havuz`→`doldu` ⇒ durum `yuz` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `havuz` hedefine koşar; varınca başarı — plan: «Havuz doldu! Kaptan iş başında!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 4

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sel` | Hortumu kaptı: saksılar, kapı, her yer sırılsıklam! | Grabbed the hose: planters, door, everything is soaked! |  |
| `tasti` | Sönük havuza su doldu: balkon göle döndü! | Water went into the flat pool: the balcony became a lake! |  |
| `kapi` | Su balkon kapısından salona aktı! | Water ran through the balcony door into the living room! |  |
| `patladi` | GÜM! Fazla şişen havuz patladı! | BANG! The overinflated pool burst! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2a | `hortum` | AkisKonisi | çocuğun hedefi | 0.79 | 0.72 | 0.19 | görünür (%100) | evet | 551 |
| 1a | `pompa` | SurukleEsya | oyuncu adımı | 0.94 | -0.37 | 0.17 | görünür (%100) | hayır | 131 |
| 3 | `havuz` | Etkilesimli | çocuğun hedefi | -0.40 | 0.35 | 0.04 | görünür (%100) | evet | 366 |
| G | `gozluk` | SurukleEsya | gizli çözüm | 1.60 | -0.40 | 0.05 | görünür (%100) | hayır | 81 |
|  | `ordek` | SurukleEsya | dikkat dağıtıcı / serbest | 0.70 | -0.90 | 0.08 | görünür (%100) | hayır | 82 |
|  | `saksi1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.90 | -1.25 | 0.16 | görünür (%100) | hayır | 106 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | -1.90 | 1.30 | 0.16 | görünür (%100) | hayır | 135 |

- **Çocuk başlangıcı:** x -1.60, z -0.30; bakış arka-sağ (64°); ilk hedefe açı 3°
- **Kamera:** x -2.05, y 2.45, z -1.45; bakış 40° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.8 m (kuş uçuşu 2.9 m)


---

## Seviye 50 — Bonus! Çocuk eski divanın üstünden oyuncakları fırlatıyor: hepsini sepetle yakala!

*EN:* Bonus! The kid is tossing toys from the old daybed: catch them all with the basket!

- **Dünya / World:** 2 · **Kimlik:** `D2_50_CatiBonus` · **Tür:** Sirali · Bonus
- **Oda / Room:** CatiGaraj · şekil A (dikdörtgen temel oda) · `CatiGaraj` · sınır x[-2.50, 2.50] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~4 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Beşi de sepette: çatı katı tertemiz, çocuk alkışlıyor! / *All five in the basket: the attic is spotless and the kid is clapping!*

![Seviye 50 kuşbakışı ve oyun kamerası](gorsel/Sv050.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `sepet` (dokun/al) «Hasır sepeti parmağınla kaydır, fırlatılan beş oyuncağı havada yakala!» | dokun `sepet`→`hepsiTutuldu` ⇒ BAŞARI | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `dustu` | Çat! Oyuncak yere düştü, babanın eski vazosu kırıldı! | Crash! A toy hit the floor and Dad's old vase broke! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a | `sepet` | SepetYakala | oyuncu adımı | -0.40 | 0.30 | 0.21 | görünür (%100) | evet | 297 |
|  | `ayi` | SurukleEsya | dikkat dağıtıcı / serbest | 1.01 | 1.95 | 0.57 | görünür (%100) | evet | 118 |
|  | `muzikKutusu` | SurukleEsya | dikkat dağıtıcı / serbest | 1.35 | 1.77 | 0.42 | görünür (%100) | evet | 67 |
|  | `ordek` | SurukleEsya | dikkat dağıtıcı / serbest | 1.41 | 1.02 | 0.43 | görünür (%100) | evet | 57 |
|  | `tezgahCekmece` | Acilir | dikkat dağıtıcı / serbest | -1.48 | 1.83 | 0.76 | ölçülmedi | - | - |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | 0.36 | 0.67 | 1.68 | görünür (%100) | evet | 79 |
|  | `vazo` | SurukleEsya | dikkat dağıtıcı / serbest | 1.05 | 1.57 | 0.58 | görünür (%100) | evet | 126 |

- **Çocuk başlangıcı:** x 1.05, z 1.17; bakış sol (−x) (280°); ilk hedefe açı -1°
- **Kamera:** x -2.30, y 2.55, z -2.05; bakış 43° yatay / 28° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 51 — Çamaşır makinesine tırmanıp raftaki köpük bombasına uzanacak!

*EN:* Climbing the washing machine to reach the bath bomb on the shelf!

- **Dünya / World:** 2 · **Kimlik:** `D2_51_BuharliAyna` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Makine kilitlendi: çocuk köpük bombasını unutup ördeğiyle oynuyor! / *Machine locked: the kid forgot the bath bomb and is playing with the duck!*

![Seviye 51 kuşbakışı ve oyun kamerası](gorsel/Sv051.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `buharliAyna` (dokun/al) «Buharlı aynayı parmağınla sil, altındaki kilit ayarını gör.» | dokun `buharliAyna`→`buharSilindi` ⇒ durum `kadran` | dokun `buharliAyna`→`buharTamSilindi` ⇒ BAŞARI [GİZLİ] |
| 2 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Ayna silindi ama çocuk makinenin kapağına tırmanıyor!» | 2a: `camasirMakinesi` (dokun/al) «Makinenin çocuk kilidi kadranını aynada gördüğün ayara çevir.» | dokun `makineKilit`→`kilitlendi` ⇒ durum `ordek` | - |
| 3 | `ordek` hedefine koşar; varınca başarı — plan: «Makine kilitli! Ördeğine koşuyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yanardag` | Köpük bombası makineye düştü: pembe köpük yanardağı! | The bath bomb fell into the machine: a pink foam volcano! |  |
| `yanlis` | Yanlış ayar! Makine çalıştı, banyo köpüğe boğuldu! | Wrong setting! The machine started and the bathroom drowned in foam! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2a | `camasirMakinesi` | Etkilesimli | çocuğun hedefi | 0.65 | 0.96 | 0.41 | görünür (%100) | evet | 393 |
| 1a,G | `buharliAyna` | Etkilesimli | gizli çözüm | -0.50 | 1.47 | 1.32 | görünür (%100) | hayır | 317 |
| 3 | `ordek` | SurukleEsya | çocuğun hedefi | -0.90 | -0.55 | 0.08 | görünür (%100) | evet | 121 |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.50 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -0.67 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `makineKapagi` | DokunEsya | dikkat dağıtıcı / serbest | 0.42 | 0.68 | 0.38 | görünür (%100) | evet | 170 |
|  | `paspas` | SurukleEsya | dikkat dağıtıcı / serbest | 0.20 | 0.15 | 0.02 | görünür (%100) | evet | 350 |

- **Çocuk başlangıcı:** x -0.40, z -1.00; bakış arka-sağ (26°); ilk hedefe açı 2°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 48° yatay / 46° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.7 m (kuş uçuşu 2.7 m)


---

## Seviye 52 — Maç yayını açık: çocuk radyonun sesini sonuna kadar açacak!

*EN:* The match is on: the kid will crank the radio all the way up!

- **Dünya / World:** 2 · **Kimlik:** `D2_52_DolasikKablo` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Radyonun fişi çekildi: çocuk kanepeye kurulup maçı izliyor! / *Radio unplugged: the kid curled up on the sofa to watch the match!*

![Seviye 52 kuşbakışı ve oyun kamerası](gorsel/Sv052.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `radyo` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `priz` (dokun/al) «Üçlü prize dokun, radyoya giden kabloyu takip edip fişini çek!» | dokun `priz`→`kabloCekildi` ⇒ durum `mac` | dokun `salter`→`kapali` ⇒ BAŞARI [BEDEL]<br>koy `kumanda`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kanepe` hedefine gider; varınca başarı — plan: «Radyo sustu: maçı izlemeye gidiyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `sagir` | Radyo sonuna kadar açıldı: babanın kulağı çınladı, maç duyulmuyor! | Radio at full blast: Dad's ears are ringing, nobody can hear the match! |  |
| `mac` | GOOOL... EYVAH! Yanlış fiş: maç yayını tam gol anında kesildi! | GOOOAL... OH NO! Wrong plug: the match cut out right at the goal! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `radyo` | SurukleEsya | çocuğun hedefi | 1.63 | 0.75 | 0.55 | görünür (%100) | evet | 66 |
| 1a | `priz` | Etkilesimli | oyuncu adımı | 0.55 | 2.21 | 0.05 | görünür (%100) | hayır | 70 |
| 2 | `kanepe` | Yuva | çocuğun hedefi | -1.78 | 0.35 | 0.35 | görünür (%100) | hayır | 300 |
| B | `salter` | DokunEsya | bedelli çözüm | 2.43 | -0.40 | 1.38 | dolap/çekmece içinde | evet | 40 |
| G | `kumanda` | SurukleEsya | gizli çözüm | -0.10 | -0.82 | 0.74 | görünür (%100) | evet | 103 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.55 | 0.75 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.55 | 0.75 | 0.19 | ölçülmedi | - | - |
|  | `sigortaKutusu` | Acilir | dikkat dağıtıcı / serbest | 2.43 | -0.40 | 1.45 | ölçülmedi | - | - |
|  | `top` | SurukleEsya | dikkat dağıtıcı / serbest | 0.75 | 0.10 | 0.09 | görünür (%78) | evet | 50 |
|  | `tvCekmece` | Acilir | dikkat dağıtıcı / serbest | -0.15 | 2.22 | 0.28 | ölçülmedi | - | - |
|  | `tvCekmeceSol` | Acilir | dikkat dağıtıcı / serbest | -0.75 | 2.22 | 0.28 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.00, z -2.20; bakış arka-sağ (42°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 65° yatay / 39° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 5.8 m (kuş uçuşu 5.3 m)


---

## Seviye 53 — Ters gün! Anneye çiçek hediye edecek: kurdeleyi kesip çiçeği sulamak istiyor.

*EN:* Opposite Day! A flower gift for Mum: the kid wants to cut the ribbon and water it.

- **Dünya / World:** 2 · **Kimlik:** `D2_53_BalkonCicek` · **Tür:** Sirali · TersGun
- **Oda / Room:** Balkon · şekil B (sağ kenarda demir korkuluk yerine sıvalı dolu parapet (saksılık ve raf aynı)) · `Balkon_B` · sınır x[-2.25, 2.25] z[-1.60, 1.60] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~15 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kurdele kesildi, çiçek sulandı: anne çocuğa sımsıkı sarıldı! / *Ribbon cut, flower watered: Mum gave the kid a big hug!*

![Seviye 53 kuşbakışı ve oyun kamerası](gorsel/Sv053.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `makas` (dokun/al) «Masadaki makasla hediye kurdelesini kes.» | dokun `kurdele`→`kesildi` ⇒ durum `su` | koy `firilak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kurdele tamam! Şimdi çiçeği sulamak istiyor.» | 2a: `bardak` → `muslukYuvasi` «Boş bardağı su sebilinin musluğunun altına koy.»<br>2b: `sebil` (dokun/al) «Sebile dokun, bardağı taşırmadan yeşil çizgiye kadar doldur.» | dokun `bardak`→`doldu` ⇒ durum `sula` | koy `firilak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `bardak` hedefine koşar; varınca başarı — plan: «Bardak doldu! Koşup alıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `disle` | Kurdeleyi dişiyle koparmaya çalıştı: saksı devrildi, toprak balkona saçıldı! | Tried to bite through the ribbon: the pot tipped and soil spilled across the balcony! |  |
| `kurudu` | Çiçeği hortumla sulamaya kalktı: balkon göle döndü! | Tried to water the flower with the hose: the balcony became a lake! |  |
| `tasti` | Bardak taştı: su sebilden balkona şırıl şırıl aktı! | The cup overflowed: water trickled from the dispenser all over the balcony! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `saksi` | SurukleEsya | çocuğun hedefi | 1.25 | -0.10 | 0.16 | görünür (%100) | evet | 114 |
| 1a | `makas` | SurukleEsya | oyuncu adımı | -0.06 | 0.36 | 0.73 | görünür (%100) | evet | 142 |
| 2a,3 | `bardak` | SurukleEsya | çocuğun hedefi | -1.40 | 1.15 | 0.09 | görünür (%100) | hayır | 71 |
| 2b | `sebil` | Etkilesimli | oyuncu adımı | 0.30 | 0.68 | 0.99 | görünür (%100) | evet | 218 |
| G | `firilak` | SurukleEsya | gizli çözüm | -1.61 | -1.01 | 0.14 | görünür (%100) | evet | 179 |
| →2a | `muslukYuvasi` | Yuva | adımın yeri | 0.30 | 0.85 | 0.80 | görünür (%100) | evet | 80 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | -1.90 | 1.30 | 0.16 | görünür (%100) | hayır | 135 |

- **Çocuk başlangıcı:** x -1.35, z -0.40; bakış sağ (+x) (82°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.45, z -1.45; bakış 54° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.0 m (kuş uçuşu 3.8 m)


---

## Seviye 54 — Taburesini rafa dayadı: koca çilek reçeli kavanozuna tırmanacak!

*EN:* Stool against the shelf: the kid will climb up to the big strawberry jam jar!

- **Dünya / World:** 2 · **Kimlik:** `D2_54_KilerRecel` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Poğaça kokusu mutfağı sardı: çocuk reçeli unutup sofraya oturdu! / *The smell of pastries filled the kitchen: the kid forgot the jam and sat down at the table!*

![Seviye 54 kuşbakışı ve oyun kamerası](gorsel/Sv054.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tabure` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `kurabiyeTepsi` → `vantilatorOnu` «KAM 2 ile kilere geç, poğaça tepsisini vantilatörün önüne koy.» | dokun `koku`→`kokuCekti` ⇒ durum `sofra` | dokun `recel`→`bantlandi` ⇒ BAŞARI [GİZLİ] |
| 2 | `masa` hedefine koşar; varınca başarı — plan: «Mmm, sıcak poğaça kokusu! Sofraya koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `recelGolu` | Kavanoz raftan kaydı: mutfakta çilek reçeli gölü! | The jar slid off the shelf: a strawberry jam lake in the kitchen! |  |
| `hapsu` | Soğan kokusu! HAPŞUUU: kavanoz raftan uçtu, her yer reçel! | Onion smell! ACHOOO: the jar flew off the shelf, jam everywhere! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `tabure` | SurukleEsya | çocuğun hedefi | 0.10 | 1.30 | 0.15 | görünür (%100) | evet | 147 |
| 1a | `kurabiyeTepsi` | SurukleEsya | oyuncu adımı | 5.40 | -0.20 | 0.01 | görünür (%100) (KAM 2) | evet (KAM 2) | 181 |
| 2 | `masa` | Etkilesimli | çocuğun hedefi | -0.70 | -0.40 | 0.38 | görünür (%100) | evet | 354 |
| G | `recel` | SurukleEsya | gizli çözüm | -0.35 | 1.92 | 1.35 | görünür (%100) | hayır | 101 |
| →1a | `vantilatorOnu` | Yuva | adımın yeri | 6.60 | 1.17 | 0.01 | görünür (%100) (KAM 2) | evet (KAM 2) | 83 |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `koliBandi` | SurukleEsya | dikkat dağıtıcı / serbest | 1.60 | -1.20 | 0.04 | görünür (%100) | hayır | 77 |
|  | `sogan` | SurukleEsya | dikkat dağıtıcı / serbest | 6.90 | -0.50 | 0.09 | görünür (%100) (KAM 2) | hayır (KAM 2) | 106 |
|  | `vantilator` | KokuBulutu | dikkat dağıtıcı / serbest | 6.50 | 0.89 | 0.17 | görünür (%100) (KAM 2) | evet (KAM 2) | 141 |

- **Çocuk başlangıcı:** x -0.90, z -1.50; bakış arka (+z) (18°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 45° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (KİLER · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.2 m (kuş uçuşu 2.7 m)


---

## Seviye 55 — Delilleri karart! Reçelli kırıntılar, camda el izi, ağzı reçel: anne 20 saniyede burada!

*EN:* Hide the evidence! Jammy crumbs, a handprint on the glass, a jammy mouth: Mum is here in 20 seconds!

- **Dünya / World:** 2 · **Kimlik:** `D2_55_RecelPanik` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil A (dikdörtgen temel oda) · `Mutfak` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** 30 sn (süre bitene kadar kaza olmazsa başarı) · **Hız hedefi (sıralama puanı):** 26 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~10 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Yerler süpürüldü, yüz silindi, cam parlıyor: anne hiçbir şey anlamadı! / *Floor swept, face wiped, glass shining: Mum suspects nothing!*

![Seviye 55 kuşbakışı ve oyun kamerası](gorsel/Sv055.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `supurge` (dokun/al) «Robot süpürgeye dokun, yerdeki kırıntıları süpür.»<br>1b: `firinCami` (dokun/al) «Dolabın üstündeki camda kalan reçelli el izini parmağınla sil.»<br>1c: `pecete` → `cocuk` «Masadaki peçeteyi çocuğa ver, reçelli ağzını sil.» | koy `pecete`→`cocuk` ⇒ durum `silYuz`<br>dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |
| 2 | `-` hedefine gider; varınca bekler — plan: «Peçeteyi aldı: reçelli yüzünü sil!» | 2a: `yuz` (dokun/al) «Açılan pencerede çocuğun reçelli yüzünü parmağınla sil.» | dokun `yuz`→`silindi` ⇒ durum `son`<br>dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |
| 3 | `-` hedefine gider; varınca bekler — plan: «Yüz tertemiz! Kalan delilleri kaldır.» | 3a: `supurge` (dokun/al) «Robot süpürgeye dokun, yerdeki kırıntıları süpür.»<br>3b: `firinCami` (dokun/al) «Dolabın üstündeki camda kalan reçelli el izini parmağınla sil.» | dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 3

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `anneGordu` | Anne kapıda: kırıntılar, el izi, reçelli bir surat… yakalandık! | Mum's at the door: crumbs, a handprint, a jammy face... busted! |  |
| `carpti` | Bam! Süpürge çocuğa çarptı: reçelli kırıntılar her yere saçıldı! | Bam! The vacuum bumped the kid: jammy crumbs flew everywhere! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a,3a,G | `supurge` | RobotSupurge | gizli çözüm | 1.75 | -1.60 | 0.06 | görünür (%100) | hayır | 159 |
| 1b,3b | `firinCami` | Etkilesimli | oyuncu adımı | -0.10 | 2.22 | 1.40 | görünür (%100) | evet | 202 |
| 1c | `pecete` | SurukleEsya | oyuncu adımı | -0.60 | -0.35 | 0.80 | görünür (%100) | evet | 121 |
| A | `kosul` | KosulBirlestir | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.00 | 0.00 | 0.00 | örtülü | evet | 0 |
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
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.60 | -0.60 | 0.16 | görünür (%100) | evet | 278 |
|  | `mtfCekmece1` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.69 | ölçülmedi | - | - |
|  | `mtfCekmece2` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.43 | ölçülmedi | - | - |
|  | `mtfCekmece3` | Acilir | dikkat dağıtıcı / serbest | 1.85 | 1.09 | 0.16 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.20, z 0.60; bakış arka-sol (300°); ilk hedefe açı -1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 31° yatay / 34° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.6, z -0.6)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 56 — Final! Atölyede üç plan: fişe takılı zımpara, kırmızı boya ve merdivenden atlayış!

*EN:* Finale! Three plans in the workshop: a plugged-in sander, red paint and a leap from the ladder!

- **Dünya / World:** 2 · **Kimlik:** `D2_56_AtolyeFinal` · **Tür:** Zincirleme
- **Oda / Room:** CatiGaraj · şekil B (sağ duvarın arka parçasında çatı cumbası (dışa açılan niş, küçük pencere + kaktüs)) · `CatiGaraj_B` · sınır x[-2.50, 2.50] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Fiş çekildi, cam silindi, minder şişti: çocuk güvenle zıplıyor! / *Unplugged, glass wiped, cushion pumped: the kid is bouncing safely!*

![Seviye 56 kuşbakışı ve oyun kamerası](gorsel/Sv056.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `priz` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `priz` (dokun/al) «Üçlü prizden zımpara makinesinin fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `boya` | koy `araba`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `boyaKutusu` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Fiş çekildi: şimdi kırmızı boyaya gidiyor!» | 2a: `buharliAyna` (dokun/al) «Tezgâhtaki tozlu camı sil: çocuk kendi yansımasına dalsın.» | dokun `buharliAyna`→`buharSilindi` ⇒ durum `merdiven`<br>dokun `buharliAyna`→`buharTamSilindi` ⇒ durum `merdiven` | koy `araba`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `minder` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Yansımasına güldü, şimdi çatı merdiveninden atlayacak!» | 3a: `pompa` (dokun/al) «Şişme minderi pompayla şişir: yumuşak iniş olsun.» | dokun `minder`→`sisirildi` ⇒ durum `zipla` | koy `araba`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `minder` hedefine koşar; varınca başarı — plan: «Minder kocaman! Güvenli zıplama zamanı!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `talas` | Zımpara çalıştı: çatı katı talaş fırtınasına döndü! | The sander started: the attic became a sawdust storm! |  |
| `karanlik` | Yanlış fiş: çatı katının ışıkları söndü, çocuk boya kutusuna bastı! | Wrong plug: the attic lights went out and the kid stepped in the paint can! |  |
| `boyaFirtina` | Fırçayı kaptı: atölye kırmızı puantiyeli oldu! | Grabbed the brush: the workshop is now red polka dots! |  |
| `atladi` | Sönük mindere atladı: POF! Toz bulutu yükseldi! | Jumped onto the flat cushion: POOF! A cloud of dust! |  |
| `patladi` | GÜM! Minder fazla şişti, patladı! | BANG! The cushion was overinflated and burst! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `priz` | Etkilesimli | çocuğun hedefi | -0.45 | 2.06 | 0.05 | görünür (%100) | evet | 80 |
| 2 | `boyaKutusu` | SurukleEsya | çocuğun hedefi | 1.55 | 0.09 | 0.11 | görünür (%100) | hayır | 62 |
| 2a | `buharliAyna` | Etkilesimli | oyuncu adımı | 0.35 | 2.02 | 1.22 | görünür (%100) | evet | 194 |
| 3,4 | `minder` | SurukleEsya | çocuğun hedefi | -0.84 | -0.35 | 0.00 | görünür (%100) | evet | 306 |
| 3a | `pompa` | SurukleEsya | oyuncu adımı | 0.29 | -1.15 | 0.17 | görünür (%100) | hayır | 141 |
| G | `araba` | SurukleEsya | gizli çözüm | 0.90 | -0.80 | 0.06 | görünür (%100) | hayır | 81 |
|  | `kilim` | SurukleEsya | dikkat dağıtıcı / serbest | -0.20 | 0.30 | 0.01 | görünür (%100) | evet | 367 |
|  | `tezgahCekmece` | Acilir | dikkat dağıtıcı / serbest | 0.32 | 1.78 | 0.76 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 2.15, z 1.95; bakış sol (−x) (272°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.55, z -2.05; bakış 37° yatay / 24° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 7.4 m (kuş uçuşu 6.1 m)


---

## Seviye 57 — Balon demetine tutunup dış kapıdan uçacak!

*EN:* Holding the balloon bunch, the kid wants to float out the front door!

- **Dünya / World:** 2 · **Kimlik:** `D2_57_KapiBalon` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil A (dikdörtgen temel oda) · `Koridor` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Balonlar tavanda, annenin çantası kapalı: çocuk balonlara el sallıyor! / *Balloons on the ceiling, Mum's bag zipped: the kid waves at the balloons!*

![Seviye 57 kuşbakışı ve oyun kamerası](gorsel/Sv057.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `balon` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `makas` (dokun/al) «Konsoldaki makasla balonları tutan ipi kes.» | dokun `ip`→`kesildi` ⇒ durum `canta` | koy `sapka`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `canta` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Balonlar uçtu! Şimdi annenin açık çantasına dalacak.» | 2a: `canta` (dokun/al) «Annenin çantasının fermuarını kapat.» | dokun `canta`→`fermuarKapali` ⇒ durum `bak` | koy `sapka`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `balon` hedefine gider; varınca başarı — plan: «Çanta kapandı: balonları seyre daldı.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `uctu` | Balonlara tutundu, kapıyı açtı: komşular uçan çocuğu alkışlıyor! | Held on to the balloons and opened the door: the neighbours are cheering the flying kid! |  |
| `pudra` | Çantadan pudra kutusunu kaptı: koridor pembe bulut! | Grabbed the powder compact from the bag: the hallway is a pink cloud! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,3 | `balon` | Etkilesimli | çocuğun hedefi | -0.59 | 2.30 | 0.19 | görünür (%56) | evet | 495 |
| 1a | `makas` | SurukleEsya | oyuncu adımı | 0.98 | 1.55 | 0.81 | görünür (%100) | evet | 89 |
| 2,2a | `canta` | Etkilesimli | çocuğun hedefi | -0.75 | 0.20 | 0.10 | görünür (%100) | evet | 125 |
| G | `sapka` | SurukleEsya | gizli çözüm | 0.85 | -1.61 | 0.09 | görünür (%100) | hayır | 175 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `terlik1` | SurukleEsya | dikkat dağıtıcı / serbest | -0.30 | 1.15 | 0.05 | görünür (%100) | evet | 87 |

- **Çocuk başlangıcı:** x -0.30, z -1.60; bakış arka (+z) (356°); ilk hedefe açı 0°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 16° yatay / 39° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.4 m (kuş uçuşu 4.3 m)


---

## Seviye 58 — Korkuluğun dibindeki kuş yemliğine uzanmak için saksılara tırmanacak!

*EN:* Climbing the planters to reach the bird feeder by the railing!

- **Dünya / World:** 2 · **Kimlik:** `D2_58_BisikletPompa` · **Tür:** Sirali
- **Oda / Room:** Balkon · şekil A (dikdörtgen temel oda) · `Balkon` · sınır x[-2.25, 2.25] z[-1.60, 1.60] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Minder tam kıvamında şişti: çocuk zıplaya zıplaya kuşlara el sallıyor! / *The cushion is pumped just right: the kid is bouncing and waving at the birds!*

![Seviye 58 kuşbakışı ve oyun kamerası](gorsel/Sv058.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kusYemligi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `pompa` (dokun/al) «Pompayla şişme minderi şişir: yeşil bant bu kez daha dar!» | dokun `minder`→`sisirildi` ⇒ durum `zipla` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `minder` hedefine koşar; varınca başarı — plan: «Şişme minder! Kuşları bırakıp zıplamaya koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `saksi` | Saksılara tırmandı: saksılar devrildi, kuşlar havalandı! | Climbed the planters: they toppled and the birds took off! |  |
| `patladi` | GÜM! Minder patladı: kuşlar korkup kaçtı! | BANG! The cushion burst: the birds flew off in fright! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `kusYemligi` | Etkilesimli | çocuğun hedefi | 1.85 | 1.15 | 0.17 | görünür (%100) | evet | 96 |
| 1a | `pompa` | SurukleEsya | oyuncu adımı | 0.34 | -0.77 | 0.17 | görünür (%100) | hayır | 152 |
| 2 | `minder` | SurukleEsya | çocuğun hedefi | -0.59 | 0.40 | 0.00 | görünür (%100) | evet | 290 |
| G | `top` | SurukleEsya | gizli çözüm | 1.25 | -0.25 | 0.13 | görünür (%100) | hayır | 115 |
|  | `saksi1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.30 | 1.30 | 0.16 | görünür (%100) | evet | 99 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | 2.00 | 0.50 | 0.16 | görünür (%100) | hayır | 96 |

- **Çocuk başlangıcı:** x -1.65, z -0.25; bakış arka-sağ (67°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.45, z -1.45; bakış 42° yatay / 42° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.4 m (kuş uçuşu 4.4 m)


---

## Seviye 59 — Kara tahtadaki hazine oku dolabı gösteriyor: çocuk üst raftaki şekerlere tırmanacak!

*EN:* The treasure arrow on the chalkboard points to the cupboard: the kid will climb up to the candy!

- **Dünya / World:** 2 · **Kimlik:** `D2_59_HazineOku` · **Tür:** Sirali
- **Oda / Room:** CocukOdasi · şekil A (dikdörtgen temel oda) · `CocukOdasi` · sınır x[-2.00, 2.00] z[-2.00, 2.00] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** evet (bölüm yeni bir mekaniği tanıtır)
- **Otomatik çözüm testi:** GEÇTİ · ~9 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ok sandığı gösterdi: çocuk hazine sandığına koşup oyuncakları buldu! / *The arrow pointed to the chest: the kid ran to the treasure chest and found the toys!*

![Seviye 59 kuşbakışı ve oyun kamerası](gorsel/Sv059.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kurabiye` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `tahta` (dokun/al) «Kara tahtaya dokun, eski oku sil, oyuncak sandığına yeni ok çiz!» | dokun `tahta`→`okSandik` ⇒ durum `sandik` | koy `sapka`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `oyuncakKutusu` hedefine koşar; varınca başarı — plan: «Hazine sandıkta! Ok yönünde koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `seker` | Tabureyle dolaba tırmandı: şeker yağmuru, yüzü tebeşir tozu! | Climbed the cupboard on a stool: a candy shower and a face full of chalk dust! |  |
| `pencere` | Ok pencereyi gösterdi: çocuk pencere pervazına tırmandı! | The arrow pointed to the window: the kid climbed onto the windowsill! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `kurabiye` | SurukleEsya | çocuğun hedefi | -1.60 | 1.00 | 1.01 | dolap/çekmece içinde | evet | 122 |
| 1a | `tahta` | Etkilesimli | oyuncu adımı | 0.30 | 1.95 | 1.27 | görünür (%100) | evet | 234 |
| 2 | `oyuncakKutusu` | DokunEsya | çocuğun hedefi | 0.75 | -0.95 | 0.17 | görünür (%100) | hayır | 260 |
| G | `sapka` | SurukleEsya | gizli çözüm | 1.40 | 0.39 | 0.44 | görünür (%100) | hayır | 128 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -1.62 | 1.00 | 0.47 | ölçülmedi | - | - |
|  | `tabure` | SurukleEsya | dikkat dağıtıcı / serbest | -0.92 | 0.40 | 0.17 | görünür (%100) | evet | 210 |

- **Çocuk başlangıcı:** x 0.40, z 1.45; bakış sol (−x) (257°); ilk hedefe açı 0°
- **Kamera:** x -1.80, y 2.45, z -1.80; bakış 19° yatay / 22° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.4 m (kuş uçuşu 3.4 m)


---

## Seviye 60 — Kilerde fişli ütü: çocuk ütünün buhar düğmesine basmaya koşuyor!

*EN:* A plugged-in iron in the pantry: the kid is running to press the steam button!

- **Dünya / World:** 2 · **Kimlik:** `D2_60_UtuFisi` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil C (kiler nişi (sağ duvar, raflar + kavanozlar)) · `Mutfak_C` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Fiş çekildi, arabası bulundu: çocuk ütüyü unutup araba yarışında! / *Unplugged and the car found: the kid forgot the iron and is racing the car!*

![Seviye 60 kuşbakışı ve oyun kamerası](gorsel/Sv060.jpg)

*Not: bölüm açılışta kamera kaydı (geri sarma) oynatır; görsel, kayıt kapatılıp canlı ana dönülerek çekildi.*

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `priz` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `priz` (dokun/al) «Üçlü prizde ütüye giden sarı kablonun fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `araba` | koy `robot`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `priz` hedefine gider; varınca bekler — plan: «Ütü sustu ama kurmalı arabasını arıyor: kedi nereye sakladı?» | 2a: `cizme` (dokun/al) «Kayıtta kedi arabayı sarı çizmeye düşürdü: çizmeye dokun.»<br>2b: `araba` → `cocuk` «Kurmalı arabayı çocuğa ver.» | koy `araba`→`cocuk` ⇒ BAŞARI | koy `robot`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `buhar` | Ütünün buhar düğmesine bastı: kiler sauna oldu! | Pressed the iron's steam button: the pantry turned into a sauna! |  |
| `makine` | Yanlış fiş: çamaşır makinesi durdu, köpük taştı! | Wrong plug: the washing machine stopped and foam spilled out! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2 | `priz` | Etkilesimli | çocuğun hedefi | 1.00 | 0.31 | 0.05 | görünür (%100) | evet | 91 |
| 2a | `cizme` | DokunEsya | oyuncu adımı | 1.31 | -0.77 | 0.14 | görünür (%100) | evet | 107 |
| 2b | `araba` | SurukleEsya | oyuncu adımı | 1.30 | -0.80 | 0.04 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| G | `robot` | SurukleEsya | gizli çözüm | -0.10 | 1.99 | 0.21 | dolap/çekmece içinde | hayır | 90 |
|  | `ayakkabiKutusu` | DokunEsya | dikkat dağıtıcı / serbest | -1.60 | 0.20 | 0.10 | görünür (%100) | hayır | 211 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.50 | -1.19 | 0.17 | görünür (%100) | evet | 304 |
|  | `makineKapagi` | DokunEsya | dikkat dağıtıcı / serbest | -1.28 | 1.43 | 0.38 | görünür (%100) | hayır | 136 |
|  | `sirtCantasi` | DokunEsya | dikkat dağıtıcı / serbest | 0.20 | -1.59 | 0.28 | görünür (%100) | evet | 254 |

- **Çocuk başlangıcı:** x -0.75, z -1.95; bakış arka-sağ (39°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 66° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.5, z -1.2)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.1 m (kuş uçuşu 2.1 m)


---

## Seviye 61 — Yere dökülen parlak simlere atlayıp sim meleği yapacak!

*EN:* Going to dive into the spilled glitter and make a glitter angel!

- **Dünya / World:** 2 · **Kimlik:** `D2_61_SimSupurge` · **Tür:** Sirali
- **Oda / Room:** EbeveynOdasi · şekil B (L tipi (arka-sağ köşe 1,6 × 1,6 m içeri; pencere basamakta)) · `EbeveynOdasi_B` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Simler süpürüldü, lavanta kokusu yayıldı: çocuk ayıcığına sarılıp uyukluyor! / *Glitter swept up, lavender in the air: the kid is dozing off hugging the teddy!*

![Seviye 61 kuşbakışı ve oyun kamerası](gorsel/Sv061.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sim2` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `supurge` (dokun/al) «Robot süpürgeye dokun, dört sim yığınını süpür!» | dokun `supurge`→`temizledi` ⇒ durum `uyku` | koy `uykuMaskesi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `ayi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Simler gitti! Şimdi simli ayaklarla yatağa zıplayacak!» | 2a: `lavanta` → `vantilatorOnu` «Komodindeki lavanta kesesini vantilatörün önüne koy.» | dokun `koku`→`kokuCekti` ⇒ durum `uyu` | koy `uykuMaskesi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `ayi` hedefine gider; varınca başarı — plan: «Mis gibi lavanta… Göz kapakları ağırlaşıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `simFirtina` | Simlere daldı: yatak odası pırıltılı bir kar fırtınası! | Dove into the glitter: the bedroom is a sparkly snowstorm! |  |
| `carpti` | Bam! Süpürge çocuğa çarptı: simler havaya uçtu! | Bam! The vacuum bumped the kid: glitter flew everywhere! |  |
| `yastik` | Simli ayaklarla yatağa zıpladı: yastıklar pırıl pırıl! | Jumped on the bed with glittery feet: the pillows are sparkling! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `sim2` | Etkilesimli | çocuğun hedefi | -0.36 | -0.01 | 0.06 | görünür (%100) | evet | 117 |
| 1a | `supurge` | RobotSupurge | oyuncu adımı | 1.60 | -1.60 | 0.06 | görünür (%100) | hayır | 155 |
| 2,3 | `ayi` | SurukleEsya | çocuğun hedefi | -0.99 | 1.03 | 0.93 | görünür (%100) | hayır | 168 |
| 2a | `lavanta` | SurukleEsya | oyuncu adımı | 0.10 | 2.20 | 0.54 | görünür (%100) | hayır | 51 |
| G | `uykuMaskesi` | SurukleEsya | gizli çözüm | -1.52 | 0.80 | 0.74 | görünür (%100) | hayır | 139 |
| →2a | `vantilatorOnu` | Yuva | adımın yeri | 0.70 | 1.67 | 0.01 | görünür (%100) | evet | 58 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | 1.50 | 0.65 | 0.16 | görünür (%100) | evet | 143 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.19 | ölçülmedi | - | - |
|  | `vantilator` | KokuBulutu | dikkat dağıtıcı / serbest | 0.60 | 1.39 | 0.17 | görünür (%100) | evet | 97 |

- **Çocuk başlangıcı:** x 2.15, z 0.50; bakış sol (−x) (259°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 53° yatay / 30° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x 1.5, z 0.7)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.6 m (kuş uçuşu 2.6 m)


---

## Seviye 62 — Bonus! Saksıdaki laleleri koparıp buket yapacak: üç yoldan biriyle oyala!

*EN:* Bonus! The kid wants to pick the tulips for a bouquet: distract them one of three ways!

- **Dünya / World:** 2 · **Kimlik:** `D2_62_BalkonBonus` · **Tür:** Sirali · Bonus
- **Oda / Room:** Balkon · şekil A (dikdörtgen temel oda) · `Balkon` · sınır x[-2.25, 2.25] z[-1.60, 1.60] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 15 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~5 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çocuk oyalandı: laleler saksısında güvende! / *The kid is distracted: the tulips are safe in their pot!*

![Seviye 62 kuşbakışı ve oyun kamerası](gorsel/Sv062.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `saksi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `pompa` (dokun/al) «Saç kurutma, hortum ya da pompa: üç yoldan biriyle çocuğu oyala!» | dokun `ruzgarCani`→`caldi` ⇒ BAŞARI<br>dokun `havuz`→`doldu` ⇒ BAŞARI<br>dokun `minder`→`sisirildi` ⇒ BAŞARI | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `buket` | Laleleri kökünden kopardı: balkona toprak yağdı! | Pulled the tulips out by the roots: soil rained on the balcony! |  |
| `sulandi` | Hortumu lalelere tuttun: saksı taştı, balkon çamur! | You sprayed the tulips: the pot overflowed, the balcony is mud! |  |
| `patladi` | GÜM! Minder patladı: çocuk korkup saksıya sarıldı! | BANG! The cushion burst: the kid got scared and hugged the pot! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `saksi` | SurukleEsya | çocuğun hedefi | 1.85 | 1.25 | 0.16 | görünür (%100) | evet | 92 |
| 1a | `pompa` | SurukleEsya | oyuncu adımı | -0.20 | -1.22 | 0.17 | görünür (%100) | evet | 174 |
| A | `havuz` | Etkilesimli | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 1.30 | 0.15 | 0.15 | görünür (%100) | evet | 359 |
| A | `minder` | SurukleEsya | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.61 | -1.00 | 0.00 | görünür (%100) | evet | 271 |
| A | `ruzgarCani` | Etkilesimli | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.30 | 0.75 | 0.96 | görünür (%100) | hayır | 188 |
|  | `sacKurutma` | SurukleEsya | dikkat dağıtıcı / serbest | -0.98 | 0.91 | 0.14 | görünür (%100) | hayır | 158 |

- **Çocuk başlangıcı:** x -1.50, z -0.90; bakış arka-sağ (57°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.45, z -1.45; bakış 66° yatay / 47° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.1 m (kuş uçuşu 2.1 m)


---

## Seviye 63 — Şampuanları küvete boşaltıp köpük dağı yapacak!

*EN:* Going to empty the shampoo into the tub and make a foam mountain!

- **Dünya / World:** 2 · **Kimlik:** `D2_63_DusAlarm` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Radyoda neşeli şarkı: çocuk şampuanı bırakıp dans ediyor! / *A cheerful song on the radio: the kid dropped the shampoo and is dancing!*

![Seviye 63 kuşbakışı ve oyun kamerası](gorsel/Sv063.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `sampuan` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `buharliAyna` (dokun/al) «Buharlı aynayı sil: altındaki müzik ayarını gör.» | dokun `buharliAyna`→`buharSilindi` ⇒ durum `radyo`<br>dokun `buharliAyna`→`buharTamSilindi` ⇒ durum `radyo` | koy `baget`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `sampuan` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Ayar göründü! Ama çocuk şampuan şişesini açıyor!» | 2a: `radyo` (dokun/al) «KAM 2 ile yatak odasına geç, radyonun kadranını aynadaki ayara çevir.» | dokun `radyo`→`caldi` ⇒ durum `dans` | koy `baget`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `ordek` hedefine gider; varınca başarı — plan: «Müzik başladı! Dans zamanı!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kopukDagi` | Bütün şampuanı küvete boşalttı: banyo köpük dağı! | Emptied all the shampoo into the tub: a mountain of foam! |  |
| `alarm` | Yanlış ayar: babanın iş alarmı öttü, çocuk şampuanı sıktı! | Wrong setting: Dad's work alarm went off and the kid squeezed the shampoo! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `sampuan` | SurukleEsya | çocuğun hedefi | 0.45 | 1.00 | 0.12 | görünür (%100) | evet | 91 |
| 1a | `buharliAyna` | Etkilesimli | oyuncu adımı | -0.50 | 1.47 | 1.32 | görünür (%100) | evet | 317 |
| 2a | `radyo` | Etkilesimli | oyuncu adımı | 6.30 | 1.24 | 0.64 | görünür (%100) (KAM 2) | evet (KAM 2) | 158 |
| 3 | `ordek` | SurukleEsya | çocuğun hedefi | -0.70 | -0.59 | 0.08 | görünür (%100) | evet | 120 |
| G | `baget` | SurukleEsya | gizli çözüm | -0.50 | 1.23 | 0.07 | dolap/çekmece içinde | evet | 134 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 6.30 | 1.25 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 6.30 | 1.25 | 0.19 | ölçülmedi | - | - |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.50 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -0.67 | 0.99 | 0.40 | ölçülmedi | - | - |
|  | `yastik` | SurukleEsya | dikkat dağıtıcı / serbest | 5.30 | 0.20 | 0.09 | görünür (%100) (KAM 2) | evet (KAM 2) | 486 |

- **Çocuk başlangıcı:** x -0.60, z -0.90; bakış arka-sağ (28°); ilk hedefe açı 1°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 29° yatay / 45° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (EBEVEYN ODASI · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.0 m (kuş uçuşu 2.0 m)


---

## Seviye 64 — Final! Fırtına öncesi balkon: çarşaf yelken, saksı kulesi ve kamp çadırı!

*EN:* Finale! Balcony before the storm: a sheet sail, a planter tower and a camping tent!

- **Dünya / World:** 2 · **Kimlik:** `D2_64_FirtinaFinal` · **Tür:** Zincirleme
- **Oda / Room:** Balkon · şekil B (sağ kenarda demir korkuluk yerine sıvalı dolu parapet (saksılık ve raf aynı)) · `Balkon_B` · sınır x[-2.25, 2.25] z[-1.60, 1.60] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çarşaf indi, minder şişti, çadır kapandı: fırtınaya hazırız! / *Sheet down, cushion pumped, tent zipped: ready for the storm!*

![Seviye 64 kuşbakışı ve oyun kamerası](gorsel/Sv064.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `carsaf` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `makas` (dokun/al) «Masadaki makasla çarşaf ipini kes.» | dokun `ip`→`kesildi` ⇒ durum `saksi` | dokun `bardak`→`doldu` ⇒ BAŞARI [GİZLİ] |
| 2 | `saksi1` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Çarşaf indi! Şimdi saksılardan kule yapıp tırmanacak!» | 2a: `pompa` (dokun/al) «Pompayla şişme minderi şişir: saksı yolunu kessin.» | dokun `minder`→`sisirildi` ⇒ durum `cadir` | dokun `bardak`→`doldu` ⇒ BAŞARI [GİZLİ] |
| 3 | `kampCadir` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Minderde zıpladı, şimdi açık çadıra hortum tutacak!» | 3a: `kampCadir` (dokun/al) «Kamp çadırının fermuarını kapat.» | dokun `kampCadir`→`fermuarKapali` ⇒ durum `son` | dokun `bardak`→`doldu` ⇒ BAŞARI [GİZLİ] |
| 4 | `minder` hedefine koşar; varınca başarı — plan: «Her şey yerli yerinde: minderde fırtınayı bekliyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `yelken` | Çarşafı yelken yaptı: rüzgâr çarşafı kedinin başına geçirdi! | Made a sail from the sheet: the wind threw it over the cat! |  |
| `kule` | Saksı kulesi yıkıldı: toprak, çiçek, çocuk iç içe! | The planter tower collapsed: soil, flowers and kid all in a heap! |  |
| `patladi` | GÜM! Minder fırtınadan önce patladı! | BANG! The cushion burst before the storm! |  |
| `cadirSu` | Açık çadırın içi suyla doldu: kamp havuzu! | The open tent filled with water: a camping pool! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `carsaf` | SurukleEsya | çocuğun hedefi | -1.35 | 1.04 | 1.40 | görünür (%100) | hayır | 441 |
| 1a | `makas` | SurukleEsya | oyuncu adımı | 0.49 | 0.52 | 0.73 | görünür (%100) | evet | 124 |
| 2 | `saksi1` | SurukleEsya | çocuğun hedefi | 2.00 | 0.95 | 0.16 | görünür (%56) | evet | 93 |
| 2a | `pompa` | SurukleEsya | oyuncu adımı | -0.00 | -0.87 | 0.17 | görünür (%100) | evet | 164 |
| 3,3a | `kampCadir` | Etkilesimli | çocuğun hedefi | -1.20 | -0.30 | 0.54 | görünür (%100) | evet | 903 |
| 4 | `minder` | SurukleEsya | çocuğun hedefi | 0.91 | -0.50 | 0.00 | görünür (%100) | evet | 249 |
| G | `bardak` | SurukleEsya | gizli çözüm | 0.30 | 0.75 | 0.81 | görünür (%100) | evet | 70 |
|  | `saksi2` | SurukleEsya | dikkat dağıtıcı / serbest | 1.90 | 0.30 | 0.16 | görünür (%100) | evet | 99 |

- **Çocuk başlangıcı:** x -0.30, z -1.10; bakış arka-sol (334°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.45, z -1.45; bakış 59° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 8.9 m (kuş uçuşu 6.7 m)


---

## Seviye 65 — Baloncuk mu arıyor? Hayır: makyaj çantasındaki parfüme gidiyor!

*EN:* Looking for bubbles? No: heading for the perfume in the makeup bag!

- **Dünya / World:** 2 · **Kimlik:** `D2_65_LavantaParfum` · **Tür:** Sirali
- **Oda / Room:** EbeveynOdasi · şekil A (dikdörtgen temel oda) · `EbeveynOdasi` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Lavanta kokusu yayıldı, çanta kapandı: parfüm güvende! / *Lavender in the air, bag zipped: the perfume is safe!*

![Seviye 65 kuşbakışı ve oyun kamerası](gorsel/Sv065.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `makyajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `lavanta` → `vantilatorOnu` «Komodindeki lavanta kesesini vantilatörün önüne koy.» | dokun `koku`→`kokuCekti` ⇒ durum `canta` | koy `sise`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `makyajCantasi`→`fermuarKapali` ⇒ durum `koku2` |
| 2 | `makyajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Lavanta güzel ama parfüm daha güzel kokuyor!» | 2a: `makyajCantasi` (dokun/al) «Makyaj çantasının fermuarını kapat.» | dokun `makyajCantasi`→`fermuarKapali` ⇒ durum `son` | koy `sise`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `vantilator` hedefine gider; varınca başarı — plan: «Mis gibi lavanta! Vantilatörün önüne oturdu.» | - | - | - |

**Ana yol dışındaki durumlar / Side states** (gizli/bedel/alternatif dallar; adım harfleri durum içinde)

| durum | Çocuk ne yapıyor | Oyuncu adımları | Geçişler (kaza hariç) |
|---|---|---|---|
| `koku2` | `makyajCantasi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Çanta kapandı ama fermuarı yeniden açmaya uğraşıyor!» | a: `lavanta` → `vantilatorOnu` «Lavanta kesesini vantilatörün önüne koy.» | koy `sise`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `koku`→`kokuCekti` ⇒ durum `son` |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `parfum` | Parfümü kaptı, fıs fıs: kedi hapşırarak kaçtı, oda pembe bulut! | Grabbed the perfume, spritz spritz: the cat sneezed and fled, the room is a pink cloud! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,2a | `makyajCantasi` | Etkilesimli | çocuğun hedefi | 2.05 | 1.55 | 0.89 | görünür (%100) | evet | 67 |
| 1a | `lavanta` | SurukleEsya | oyuncu adımı | 0.10 | 2.20 | 0.54 | görünür (%100) | hayır | 51 |
| 3 | `vantilator` | KokuBulutu | çocuğun hedefi | 1.00 | -0.21 | 0.20 | görünür (%100) | evet | 112 |
| G | `sise` | SurukleEsya | gizli çözüm | 0.50 | -0.90 | 0.09 | görünür (%100) | evet | 66 |
| →1a | `vantilatorOnu` | Yuva | adımın yeri | 1.10 | 0.07 | 0.03 | görünür (%100) | evet | 67 |
|  | `kapak_Gardirop_0` | Acilir | dikkat dağıtıcı / serbest | 2.46 | -2.11 | 0.77 | ölçülmedi | - | - |
|  | `kapak_Gardirop_1` | Acilir | dikkat dağıtıcı / serbest | 2.46 | -1.69 | 0.77 | ölçülmedi | - | - |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.19 | ölçülmedi | - | - |
|  | `makyajCekmece` | Acilir | dikkat dağıtıcı / serbest | 1.96 | 1.55 | 0.63 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x 1.68, z -1.27; bakış arka (+z) (8°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 62° yatay / 21° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.8 m (kuş uçuşu 2.8 m)


---

## Seviye 66 — Babanın antika müzik kutusu tezgâhta: çocuk kolunu çevirip kıracak!

*EN:* Dad's antique music box is on the workbench: the kid will crank it until it breaks!

- **Dünya / World:** 2 · **Kimlik:** `D2_66_CatiGramofon` · **Tür:** Sirali
- **Oda / Room:** CatiGaraj · şekil A (dikdörtgen temel oda) · `CatiGaraj` · sınır x[-2.50, 2.50] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Sandık açıldı: çocuk kendi oyuncaklarına daldı, antika güvende! / *The chest is open: the kid is lost in their own toys, the antique is safe!*

![Seviye 66 kuşbakışı ve oyun kamerası](gorsel/Sv066.jpg)

*Not: bölüm açılışta kamera kaydı (geri sarma) oynatır; görsel, kayıt kapatılıp canlı ana dönülerek çekildi.*

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `gramofon` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `buharliAyna` (dokun/al) «Tozlu camı sil: kedinin pati izleri nereye gitmiş?» | dokun `buharliAyna`→`buharSilindi` ⇒ durum `anahtar`<br>dokun `buharliAyna`→`buharTamSilindi` ⇒ durum `anahtar` | koy `yumak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `gramofon` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Pati izleri çizmeye gidiyor! Sandığın anahtarı orada mı?» | 2a: `cizme` (dokun/al) «Kayıtta kedi anahtarı sarı çizmeye düşürdü: çizmeye dokun.»<br>2b: `anahtar` → `sandikKilit` «Anahtarı oyuncak sandığının kilidine tak.» | dokun `sandikKilit`→`acildi` ⇒ durum `sandik` | koy `yumak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `oyuncakKutusu` hedefine koşar; varınca başarı — plan: «Sandık açıldı! Oyuncaklarına koşuyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `plak` | Kolu son hızla çevirdi: müzik kutusunun yayı fırladı, toz bulutu! | Cranked it at full speed: the music box spring shot out in a cloud of dust! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `gramofon` | SurukleEsya | çocuğun hedefi | 1.05 | 1.75 | 0.98 | görünür (%100) | evet | 72 |
| 1a | `buharliAyna` | Etkilesimli | oyuncu adımı | 0.30 | 2.02 | 1.22 | görünür (%100) | evet | 195 |
| 2a | `cizme` | DokunEsya | oyuncu adımı | 1.51 | -0.32 | 0.14 | görünür (%100) | evet | 95 |
| 2b | `anahtar` | SurukleEsya | oyuncu adımı | 1.50 | -0.36 | 0.00 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3 | `oyuncakKutusu` | DokunEsya | çocuğun hedefi | -0.90 | 0.90 | 0.17 | görünür (%100) | hayır | 221 |
| G | `yumak` | SurukleEsya | gizli çözüm | 0.37 | -0.23 | 0.07 | görünür (%100) | evet | 106 |
| →2b | `sandikKilit` | Yuva | adımın yeri | -0.96 | 0.74 | 0.24 | görünür (%100) | hayır | 77 |
|  | `ayakkabiKutusu` | DokunEsya | dikkat dağıtıcı / serbest | -0.20 | -0.80 | 0.07 | görünür (%100) | evet | 201 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.20 | -0.59 | 0.17 | görünür (%100) | evet | 258 |
|  | `sirtCantasi` | DokunEsya | dikkat dağıtıcı / serbest | 1.91 | 0.70 | 0.28 | görünür (%100) | evet | 147 |
|  | `tezgahCekmece` | Acilir | dikkat dağıtıcı / serbest | 0.32 | 1.78 | 0.76 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.15, z -1.65; bakış arka-sağ (33°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.55, z -2.05; bakış 47° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.2, z -0.6)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.3 m (kuş uçuşu 4.2 m)


---

## Seviye 67 — Çamurlu oyuncak kamyonla bahçe duvarına resim yapacak!

*EN:* Going to paint the garden wall with the muddy toy truck!

- **Dünya / World:** 2 · **Kimlik:** `D2_67_GarajYikama` · **Tür:** Sirali
- **Oda / Room:** Bahce · şekil C (taş teras + mini havuz (sağ çitin ardında)) · `Bahce_C` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Kamyon pırıl pırıl: çocuk temiz kamyonuyla yarışa başladı! / *The truck is sparkling: the kid is racing the clean truck!*

![Seviye 67 kuşbakışı ve oyun kamerası](gorsel/Sv067.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `kamyon` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `koliBandi` (dokun/al) «Önce koli bandıyla hortumdaki deliği bantla.» | dokun `hortumEki`→`bantlandi` ⇒ durum `yika` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `kamyon` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Hortum onarıldı! Ama çocuk çamurlu kamyonu kapmak üzere!» | 2a: `hortum` (dokun/al) «Hortumla çamurlu oyuncak kamyonu yıka.» | dokun `kamyon`→`yikandi` ⇒ durum `temiz` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kamyon` hedefine koşar; varınca başarı — plan: «Kamyon tertemiz! Koşup alıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `camur` | Çamurlu kamyonla duvara resim yaptı: duvar da çocuk da çamur! | Painted the wall with the muddy truck: wall and kid are both muddy! |  |
| `delik` | Delik hortum fışkırdı: çocuk tepeden tırnağa çamur oldu! | The leaky hose sprayed: the kid is muddy from head to toe! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3 | `kamyon` | SurukleEsya | çocuğun hedefi | 0.60 | 0.60 | 0.06 | görünür (%100) | evet | 75 |
| 1a | `koliBandi` | SurukleEsya | oyuncu adımı | -0.40 | 0.25 | 0.04 | görünür (%100) | evet | 86 |
| 2a | `hortum` | AkisKonisi | oyuncu adımı | 0.91 | 0.82 | 0.19 | görünür (%100) | evet | 536 |
| G | `top` | SurukleEsya | gizli çözüm | -1.00 | 1.00 | 0.13 | görünür (%100) | evet | 114 |
|  | `kapi` | DokunEsya | dikkat dağıtıcı / serbest | -1.36 | 3.25 | 1.02 | görünür (%100) | hayır | 516 |
|  | `kova` | SurukleEsya | dikkat dağıtıcı / serbest | 1.20 | -0.40 | 0.14 | görünür (%100) | hayır | 89 |
|  | `musluk` | DokunEsya | dikkat dağıtıcı / serbest | 0.15 | 2.43 | 0.53 | görünür (%100) | evet | 48 |

- **Çocuk başlangıcı:** x -2.05, z -1.00; bakış arka-sağ (59°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 31° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.6 m (kuş uçuşu 2.6 m)


---

## Seviye 68 — Masada annenin çizimleri var: çocuk vantilatörü son hıza açacak!

*EN:* Mum's drawings are on the table: the kid will turn the fan up to full speed!

- **Dünya / World:** 2 · **Kimlik:** `D2_68_VantilatorFis` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil D (köşesi kesik (arka-sağ köşe 1,8 m pah, panoramik pencere)) · `Salon_D` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Vantilatörün fişi çekildi: çizimler yerinde, çocuk kendi resmini çiziyor! / *Fan unplugged: the drawings stay put and the kid is drawing their own picture!*

![Seviye 68 kuşbakışı ve oyun kamerası](gorsel/Sv068.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `vantilator` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `tornavida` (dokun/al) «Tornavidaya dokun: priz kutusunun kapak vidasını sök.» | dokun `prizKapak`→`vidaAcildi` ⇒ durum `fis` | koy `boyaKalemi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `vantilator` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Kapak açıldı! Çocuk vantilatörün düğmesine uzanıyor!» | 2a: `priz` (dokun/al) «Vantilatöre giden kabloyu takip edip fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `ciz` | koy `boyaKalemi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `defter` hedefine gider; varınca başarı — plan: «Vantilatör durdu: annesi gibi çizim yapacak!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `kagit` | Vantilatör son hızda: annenin çizimleri salonda kâğıt fırtınası! | Fan at full speed: Mum's drawings became a paper storm! |  |
| `karanlik` | Yanlış fiş: salon lambası söndü, çocuk çizimlere bastı! | Wrong plug: the living room lamp went out and the kid stepped on the drawings! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `vantilator` | KokuBulutu | çocuğun hedefi | 0.79 | 0.79 | 0.20 | görünür (%100) | evet | 103 |
| 1a | `tornavida` | SurukleEsya | oyuncu adımı | -0.41 | 1.10 | 0.03 | görünür (%100) | evet | 101 |
| 2a | `priz` | Etkilesimli | oyuncu adımı | 1.15 | 1.86 | 0.05 | görünür (%100) | evet | 70 |
| 3 | `defter` | SurukleEsya | çocuğun hedefi | -0.20 | -0.50 | 0.75 | görünür (%100) | evet | 260 |
| G | `boyaKalemi` | SurukleEsya | gizli çözüm | -1.20 | -0.20 | 0.02 | görünür (%100) | evet | 100 |

- **Çocuk başlangıcı:** x -1.15, z -1.90; bakış arka-sağ (36°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 47° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.3 m (kuş uçuşu 2.7 m)


---

## Seviye 69 — Fındık ezmesi kavanozuna göz dikti; önce musluğu açıp şelale yapacak!

*EN:* Eyeing the hazelnut spread jar; first going to turn on the tap for a waterfall!

- **Dünya / World:** 2 · **Kimlik:** `D2_69_FindikEzmesi` · **Tür:** Zincirleme
- **Oda / Room:** Mutfak · şekil D (kahvaltı barlı (Yapi_KahvaltiBari duvara yaslı)) · `Mutfak_D` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~32 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Aradı, taradı, bulamadı: kavanoz sepette güvende! / *Searched high and low, found nothing: the jar is safe in the basket!*

![Seviye 69 kuşbakışı ve oyun kamerası](gorsel/Sv069.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tezgah` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `vana` (dokun/al) «Duvardaki vanayı çevirip kiler suyunu kapat.» | dokun `vana`→`kapali` ⇒ durum `bant` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `ezme` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Su kesildi! Şimdi fındık ezmesine dalacak!» | 2a: `koliBandi` (dokun/al) «Koli bandıyla kavanozun kapağını bantla.» | dokun `ezme`→`bantlandi` ⇒ durum `sakla` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `ezme` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kapak bantlı ama kavanoz hâlâ ortada!» | 3a: `ezme` → `sepet` «Kavanozu çamaşır sepetine sakla.» | koy `ezme`→`sepet` ⇒ durum `ara` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `-` hedefine gider; varınca bekler; saklambaç/arama durumu — plan: «Kavanoz kayboldu! Her yere bakıyor…» | 4a: `ezme` → `sepet` «Kavanoz sepette: çocuk aramayı bitirene kadar bekle.» | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `selale` | Musluğu sonuna kadar açtı: kiler şelaleye döndü! | Turned the tap all the way: the pantry became a waterfall! |  |
| `cikolata` | Kavanozu açtı: her yer fındık ezmesi, çocuk da! | Opened the jar: hazelnut spread everywhere, kid included! |  |
| `buldu` | Buldu! Kavanozu sepetten çıkarıp kaşıkladı! | Found it! Pulled the jar out of the basket and dug in with a spoon! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `tezgah` | Yuva | çocuğun hedefi | 1.45 | 1.93 | 0.90 | görünür (%100) | evet | 208 |
| 1a | `vana` | DokunEsya | oyuncu adımı | -0.96 | 2.18 | 0.24 | görünür (%100) | hayır | 86 |
| 2,3,3a,4a | `ezme` | SurukleEsya | çocuğun hedefi | -0.60 | -0.35 | 0.89 | görünür (%100) | evet | 164 |
| 2a | `koliBandi` | SurukleEsya | oyuncu adımı | 0.60 | -0.90 | 0.04 | görünür (%100) | evet | 91 |
| G | `elma` | SurukleEsya | gizli çözüm | 0.90 | 0.60 | 0.07 | görünür (%100) | evet | 42 |
| →3a,→4a | `sepet` | Yuva | adımın yeri | 0.56 | -0.36 | 0.47 | görünür (%100) | evet | 80 |
|  | `dolapKapagi` | Acilir | dikkat dağıtıcı / serbest | -0.10 | 2.01 | 0.47 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -0.30, z -1.50; bakış arka-sağ (28°); ilk hedefe açı 1°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 55° yatay / 32° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 6.6 m (kuş uçuşu 4.7 m)


---

## Seviye 70 — Ters gün! Babanın eski robotunu tamir edip hediye çantasına koymak istiyor.

*EN:* Opposite Day! The kid wants to fix Dad's old robot and put it in a gift bag.

- **Dünya / World:** 2 · **Kimlik:** `D2_70_TamirHediye` · **Tür:** Sirali · TersGun
- **Oda / Room:** CatiGaraj · şekil A (dikdörtgen temel oda) · `CatiGaraj` · sınır x[-2.50, 2.50] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~15 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Robot tamir edildi, hediye çantası kapandı: baba çok sevinecek! / *Robot fixed, gift bag zipped: Dad will be thrilled!*

![Seviye 70 kuşbakışı ve oyun kamerası](gorsel/Sv070.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `robot` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `robot` (dokun/al) «Robotun gevşek vidasını tornavidayla sağa çevirip sık.» | dokun `robotKapak`→`vidaSikildi` ⇒ durum `ver` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `-` hedefine gider; varınca bekler — plan: «Robot sapasağlam! Çocuk onu çantaya koymak için bekliyor.» | 2a: `robot` → `cocuk` «Tamir edilen robotu çocuğa ver.» | koy `robot`→`cocuk` ⇒ durum `canta` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `canta` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Robotu çantaya koydu ama fermuarı kapatamıyor!» | 3a: `canta` (dokun/al) «Hediye çantasının fermuarını kapat.» | dokun `canta`→`fermuarKapali` ⇒ durum `son` | koy `gozluk`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `canta` hedefine gider; varınca başarı — plan: «Hediye hazır! Babasını bekliyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `dagildi` | Çekiçle tamir etmeye kalktı: robotun parçaları dağıldı, ter içinde kaldı! | Tried to fix it with a hammer: robot parts everywhere, the kid is all sweaty! |  |
| `yamuk` | Robotu bantladın: kolu yamuldu, çocuk ağlamaklı! | You taped the robot: its arm got bent and the kid is close to tears! |  |
| `ter` | Fermuarla boğuştu: ter içinde kaldı, robot çantadan düştü! | Wrestled with the zip: all sweaty, and the robot fell out of the bag! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2a | `robot` | SurukleEsya | çocuğun hedefi | 0.35 | 1.73 | 1.06 | görünür (%100) | evet | 93 |
| 3,3a,4 | `canta` | Etkilesimli | çocuğun hedefi | -0.50 | 0.50 | 0.10 | görünür (%100) | evet | 115 |
| G | `gozluk` | SurukleEsya | gizli çözüm | 1.20 | -0.30 | 0.05 | görünür (%100) | hayır | 89 |
|  | `kilim` | SurukleEsya | dikkat dağıtıcı / serbest | -0.20 | 0.30 | 0.01 | görünür (%78) | evet | 367 |
|  | `koliBandi` | SurukleEsya | dikkat dağıtıcı / serbest | 1.10 | 1.80 | 0.94 | görünür (%100) | evet | 64 |
|  | `tezgahCekmece` | Acilir | dikkat dağıtıcı / serbest | 0.32 | 1.78 | 0.76 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.45, z -1.20; bakış arka-sağ (31°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.55, z -2.05; bakış 39° yatay / 38° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.2 m (kuş uçuşu 2.9 m)


---

## Seviye 71 — Çatı kapağı açık: çocuk tabureyle çatı merdivenine tırmanacak!

*EN:* The attic hatch is open: the kid will climb the attic ladder with a stool!

- **Dünya / World:** 2 · **Kimlik:** `D2_71_CatiMerdiven` · **Tür:** Sirali
- **Oda / Room:** Koridor · şekil B (merdivenli (Yapi_AhsapMerdiven duvara yaslı)) · `Koridor_B` · sınır x[-1.20, 1.20] z[-2.80, 2.80] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Çatı kapağı sürgülendi: çocuk merdiveni bırakıp kediyle oynuyor! / *Attic hatch bolted: the kid left the ladder and is playing with the cat!*

![Seviye 71 kuşbakışı ve oyun kamerası](gorsel/Sv071.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tabure` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `boyaKovasi` → `sandikIci` «KAM 2 ile çatıya geç, açık kapağın dibindeki boya kovasını oyuncak sandığına kaldır.» | koy `boyaKovasi`→`sandikIci` ⇒ durum `merdiven` | koy `yumak`→`cocuk` ⇒ BAŞARI [GİZLİ]<br>dokun `catiKapagi`→`kapali` ⇒ durum `kedi` |
| 2 | `tabure` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) — plan: «Kova sandıkta! Ama çocuk hâlâ tabureyle merdivene gidiyor: çatı kapağını kapat!» | 2a: `catiKapagi` (dokun/al) «KAM 2 ile çatıya geç, açık çatı kapağına dokunup kapat.» | dokun `catiKapagi`→`kapali` ⇒ durum `kedi` | koy `yumak`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kedi` hedefine gider; varınca başarı — plan: «Kapak kapandı! Kediyi sevmeye gidiyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `boya` | Tabureyle merdivene tırmandı: çatıdaki boya kovası koridora devrildi! | Climbed the ladder on the stool: the paint bucket in the attic tipped over into the hallway! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `tabure` | SurukleEsya | çocuğun hedefi | -0.60 | 1.60 | 0.15 | görünür (%100) | evet | 141 |
| 1a | `boyaKovasi` | SurukleEsya | oyuncu adımı | 6.90 | 0.90 | 0.14 | görünür (%100) (KAM 2) | evet (KAM 2) | 107 |
| 2a | `catiKapagi` | DokunEsya | oyuncu adımı | 6.00 | 1.18 | 1.00 | görünür (%100) (KAM 2) | evet (KAM 2) | 490 |
| 3 | `kedi` | Hayvan | çocuğun hedefi | 0.50 | -0.35 | 0.16 | görünür (%100) | evet | 216 |
| G | `yumak` | SurukleEsya | gizli çözüm | 1.02 | 1.72 | 0.50 | çoğu örtülü (%22) | evet | 83 |
| →1a | `sandikIci` | Yuva | adımın yeri | 7.00 | -0.60 | 0.06 | görünür (%100) (KAM 2) | hayır (KAM 2) | 128 |
|  | `konsolAlt` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.53 | 0.74 | ölçülmedi | - | - |
|  | `konsolUst` | Acilir | dikkat dağıtıcı / serbest | 0.89 | 1.97 | 0.74 | ölçülmedi | - | - |
|  | `sandik` | Acilir | dikkat dağıtıcı / serbest | 6.95 | -0.60 | 0.42 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -0.60, z -2.00; bakış arka (+z) (0°); ilk hedefe açı 0°
- **Kamera:** x -1.00, y 2.50, z -2.60; bakış 14° yatay / 50° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (ÇATI · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Kişiler / hayvanlar:** hayvan:Kedi (x 0.5, z -0.3)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.9 m (kuş uçuşu 3.9 m)


---

## Seviye 72 — Final! Hazine oku boya dolabını gösteriyor, pikap fişte, sandıktan atlayış sırada!

*EN:* Finale! The treasure arrow points at the paint box, the record player is plugged in, and a jump off the chest is next!

- **Dünya / World:** 2 · **Kimlik:** `D2_72_HazineFinal` · **Tür:** Zincirleme
- **Oda / Room:** CatiGaraj · şekil B (sağ duvarın arka parçasında çatı cumbası (dışa açılan niş, küçük pencere + kaktüs)) · `CatiGaraj_B` · sınır x[-2.50, 2.50] z[-2.25, 2.25] m
- **Zaman:** gündüz · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~14 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ok sandıkta, fiş çekili, minder şişik: hazine avı güvenle bitti! / *Arrow on the chest, plug pulled, cushion pumped: the treasure hunt ended safely!*

![Seviye 72 kuşbakışı ve oyun kamerası](gorsel/Sv072.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `boyaKutusu` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `tahta` (dokun/al) «Tahtadaki oku sil, oyuncak sandığına yeni ok çiz.» | dokun `tahta`→`okSandik` ⇒ durum `pikap` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `priz` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Ok sandığı gösterdi ama yolda pikabın fişi var!» | 2a: `priz` (dokun/al) «Pikaba giden kabloyu takip edip fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `atla` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `minder` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Fiş çekildi! Şimdi sandığın üstünden atlayacak!» | 3a: `pompa` (dokun/al) «Şişme minderi pompayla şişir: yumuşak iniş.» | dokun `minder`→`sisirildi` ⇒ durum `zipla` | koy `top`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `minder` hedefine koşar; varınca başarı — plan: «Minder hazır: hazine avcısı güvenle zıplıyor!» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 3

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `boya` | Boya dolabını hazine sandı: çatı katı kıpkırmızı! | Thought the paint box was the treasure: the attic is bright red! |  |
| `pencere` | Ok pencereyi gösterdi: çocuk çatı penceresine tırmandı! | The arrow pointed at the window: the kid climbed up to the attic window! |  |
| `disko` | Pikap son ses: çatı katı diskoya döndü, kablolar dolandı! | Record player at full blast: the attic became a disco and the cables got tangled! |  |
| `atladi` | Sönük mindere atladı: POF! Toz bulutu! | Jumped onto the flat cushion: POOF! A cloud of dust! |  |
| `patladi` | GÜM! Minder patladı! | BANG! The cushion burst! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `boyaKutusu` | SurukleEsya | çocuğun hedefi | 1.55 | 1.79 | 0.12 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 1a | `tahta` | Etkilesimli | oyuncu adımı | 0.55 | 2.13 | 1.62 | görünür (%100) | hayır | 203 |
| 2,2a | `priz` | Etkilesimli | çocuğun hedefi | -0.20 | 1.96 | 0.05 | görünür (%100) | hayır | 80 |
| 3,4 | `minder` | SurukleEsya | çocuğun hedefi | 0.61 | -0.60 | 0.00 | görünür (%100) | evet | 251 |
| 3a | `pompa` | SurukleEsya | oyuncu adımı | 0.19 | -0.10 | 0.17 | görünür (%100) | evet | 129 |
| G | `top` | SurukleEsya | gizli çözüm | -1.20 | 0.40 | 0.13 | görünür (%100) | hayır | 134 |
|  | `sandik` | Acilir | dikkat dağıtıcı / serbest | 1.55 | 0.00 | 0.42 | ölçülmedi | - | - |
|  | `tezgahCekmece` | Acilir | dikkat dağıtıcı / serbest | 0.32 | 1.78 | 0.76 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.00, z -1.80; bakış arka-sağ (33°); ilk hedefe açı -1°
- **Kamera:** x -2.30, y 2.55, z -2.05; bakış 57° yatay / 37° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.7 m (kuş uçuşu 4.7 m)


---

## Seviye 73 — Gece! Baba uyuyor: çocuk gıcırtılı ördeği sıkıp valizi karıştıracak!

*EN:* Night! Dad is asleep: the kid is going to squeeze the squeaky duck and rummage through the suitcase!

- **Dünya / World:** 2 · **Kimlik:** `D2_73_GeceEbeveyn` · **Tür:** Zincirleme
- **Oda / Room:** EbeveynOdasi · şekil A (dikdörtgen temel oda) · `EbeveynOdasi` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 36 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ördek sandıkta, valiz kapalı: baba mışıl mışıl, çocuk da esniyor! / *Duck in the chest, suitcase zipped: Dad is fast asleep and the kid is yawning too!*

![Seviye 73 kuşbakışı ve oyun kamerası](gorsel/Sv073.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `ordek` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `ordek` → `sandikIci` «Ördeği sürükle, yavaşça açık sandığa bırak.»<br>1b: `sandik` (dokun/al) «Sandığın kapağına dokun: kapansın, gıcırtı içeride kalsın.» | koy `ordek`→`sandikKapali` ⇒ durum `valiz` | - |
| 2 | `valiz` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Ördek sustu! Şimdi babanın valizini karıştıracak!» | 2a: `valiz` (dokun/al) «Valizin fermuarını yavaşça kapat: hızlı çekersen gıcırdar!» | dokun `valiz`→`fermuarKapali` ⇒ durum `uyku` | dokun `muzikKutusu`→`kuruldu` ⇒ BAŞARI [GİZLİ] |
| 3 | `yastik` hedefine gider; varınca başarı — plan: «Her şey sessiz… Minderde esniyor.» | 3a: `muzikKutusu` (dokun/al) «Çocuk mindere gidiyor; istersen komodindeki müzik kutusunu kurup ninni çal.» | - | dokun `muzikKutusu`→`kuruldu` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 6

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `babaUyandi` | Baba sıçradı: "Bu saatte kim o?" Gece bitti! | Dad jumped up: "Who's there at this hour?" The night is over! |  |
| `gicirti` | VIIIK! Ördeği sıktı: baba yataktan zıpladı! | SQUEAK! Squeezed the duck: Dad leapt out of bed! |  |
| `corap` | Valizdeki çorapları fırlattı: babanın yüzüne çorap yağmuru! | Threw the socks from the suitcase: a sock shower on Dad's face! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a | `ordek` | SurukleEsya | çocuğun hedefi | 0.40 | 0.11 | 0.11 | görünür (%100) | evet | 75 |
| 1b | `sandik` | Acilir | oyuncu adımı | 1.85 | 0.90 | 0.42 | görünür (%100) | hayır | 220 |
| 2,2a | `valiz` | Etkilesimli | çocuğun hedefi | 1.40 | -1.31 | 0.21 | görünür (%100) | hayır | 205 |
| 3 | `yastik` | SurukleEsya | çocuğun hedefi | 0.90 | -0.60 | 0.14 | görünür (%100) | hayır | 198 |
| 3a,G | `muzikKutusu` | SurukleEsya | gizli çözüm | 0.10 | 2.20 | 0.52 | görünür (%100) | evet | 70 |
| →1a | `sandikIci` | Yuva | adımın yeri | 1.90 | 0.90 | 0.06 | görünür (%100) | hayır | 74 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.19 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -2.05, z -1.00; bakış arka-sağ (66°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 33° yatay / 46° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 3.5 m (kuş uçuşu 3.5 m)


---

## Seviye 74 — Elektrik kesik! Karanlık balkonda ışıklı balona uzanmak için tabureye tırmanacak!

*EN:* Power cut! On the dark balcony the kid will climb a stool to reach the glowing balloon!

- **Dünya / World:** 2 · **Kimlik:** `D2_74_YildizBalkon` · **Tür:** Sirali
- **Oda / Room:** Balkon · şekil A (dikdörtgen temel oda) · `Balkon` · sınır x[-2.25, 2.25] z[-1.60, 1.60] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Balon yükseldi, balkon ışıl ışıl: çocuk yıldızları sayıyor! / *The balloon rose and the balcony is glowing: the kid is counting stars!*

![Seviye 74 kuşbakışı ve oyun kamerası](gorsel/Sv074.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `tabure` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `fener` (dokun/al) «Fenere dokun: karanlık balkon aydınlansın.» | dokun `fener`→`calisti` ⇒ durum `kes` | koy `ayYastigi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `tabure` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Işık geldi! Çocuk hâlâ tabureye gidiyor!» | 2a: `makas` (dokun/al) «Yerdeki makasla ışıklı balonun kurdelesini kes.» | dokun `kurdele`→`kesildi` ⇒ durum `yildiz` | koy `ayYastigi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `sepet` hedefine gider; varınca başarı — plan: «Balon yükseldi! Yıldızları izliyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 0

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `saksi` | Tabureden uzandı: saksı devrildi, karanlıkta çat! | Reached from the stool: the planter tipped over, crash in the dark! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `tabure` | SurukleEsya | çocuğun hedefi | 1.20 | 0.20 | 0.15 | görünür (%100) | evet | 158 |
| 1a | `fener` | SurukleEsya | oyuncu adımı | -1.31 | 0.89 | 0.04 | görünür (%100) | hayır | 114 |
| 2a | `makas` | SurukleEsya | oyuncu adımı | 0.42 | -0.61 | 0.01 | görünür (%100) | evet | 122 |
| 3 | `sepet` | Etkilesimli | çocuğun hedefi | 1.61 | 0.90 | 0.19 | görünür (%56) | evet | 549 |
| G | `ayYastigi` | SurukleEsya | gizli çözüm | -1.94 | 1.33 | 0.15 | görünür (%100) | hayır | 133 |
|  | `saksi1` | SurukleEsya | dikkat dağıtıcı / serbest | 1.90 | -0.60 | 0.16 | görünür (%100) | hayır | 104 |

- **Çocuk başlangıcı:** x -1.50, z -0.90; bakış sağ (+x) (68°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.45, z -1.45; bakış 53° yatay / 49° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.9 m (kuş uçuşu 2.9 m)


---

## Seviye 75 — Gece yarısı! Buzdolabındaki çikolatalı pastaya sinsi sinsi sokuluyor!

*EN:* Midnight! Sneaking up on the chocolate cake in the fridge!

- **Dünya / World:** 2 · **Kimlik:** `D2_75_TarcinSutu` · **Tür:** Sirali
- **Oda / Room:** Mutfak · şekil C (kiler nişi (sağ duvar, raflar + kavanozlar)) · `Mutfak_C` · sınır x[-2.25, 2.25] z[-2.25, 2.25] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~16 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Tarçınlı süt kokusu: çocuk kupasını alıp esneye esneye yatağa! / *The smell of cinnamon milk: the kid takes the mug and yawns off to bed!*

![Seviye 75 kuşbakışı ve oyun kamerası](gorsel/Sv075.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `buzdolabi` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `kupa` → `termosYeri` «Kupayı termosun ağzının altına koy.»<br>1b: `termos` (dokun/al) «Termosa dokun: tarçınlı sütü taşırmadan yeşil çizgiye kadar doldur.» | dokun `kupa`→`doldu` ⇒ durum `koku` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `buzdolabi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Süt hazır ama çocuk hâlâ buzdolabında!» | 2a: `kupa` → `vantilatorOnu` «Sıcak kupayı vantilatörün önüne koy: tarçın kokusu yayılsın.» | dokun `koku`→`kokuCekti` ⇒ durum `esne` | koy `elma`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `kupa` hedefine koşar; varınca başarı — plan: «Mmm, tarçın! Kupasını almaya geliyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `pasta` | Buzdolabını açtı: çikolatalı pasta yüzüne, dondurma yere! | Opened the fridge: chocolate cake on the face, ice cream on the floor! |  |
| `tasti` | Süt taştı: masa tarçınlı göl! | The milk spilled: the table is a cinnamon lake! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `buzdolabi` | Etkilesimli | çocuğun hedefi | -1.85 | 1.88 | 0.88 | görünür (%100) | evet | 611 |
| 1a,2a,3 | `kupa` | SurukleEsya | çocuğun hedefi | 0.90 | -0.20 | 0.09 | görünür (%100) | hayır | 60 |
| 1b | `termos` | Etkilesimli | oyuncu adımı | -0.57 | -0.25 | 0.90 | görünür (%100) | hayır | 180 |
| G | `elma` | SurukleEsya | gizli çözüm | -0.20 | -0.50 | 0.80 | görünür (%100) | hayır | 51 |
| →1a | `termosYeri` | Yuva | adımın yeri | -0.71 | -0.23 | 0.73 | görünür (%100) | hayır | 103 |
| →2a | `vantilatorOnu` | Yuva | adımın yeri | 1.40 | -0.73 | 0.01 | görünür (%100) | hayır | 73 |
|  | `kapak_MtfBuzdolabi_0` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 1.51 | ölçülmedi | - | - |
|  | `kapak_MtfBuzdolabi_1` | Acilir | dikkat dağıtıcı / serbest | -1.85 | 1.58 | 0.65 | ölçülmedi | - | - |
|  | `kapak_MtfOcak_0` | Acilir | dikkat dağıtıcı / serbest | -1.10 | 1.62 | 0.39 | ölçülmedi | - | - |
|  | `kapak_Mutfak_0` | Acilir | dikkat dağıtıcı / serbest | 0.85 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_1` | Acilir | dikkat dağıtıcı / serbest | 1.25 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_2` | Acilir | dikkat dağıtıcı / serbest | 1.65 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `kapak_Mutfak_3` | Acilir | dikkat dağıtıcı / serbest | 2.05 | 1.61 | 0.46 | ölçülmedi | - | - |
|  | `vantilator` | KokuBulutu | dikkat dağıtıcı / serbest | 1.30 | -1.01 | 0.17 | görünür (%100) | hayır | 121 |

- **Çocuk başlangıcı:** x -1.35, z -1.05; bakış arka (+z) (350°); ilk hedefe açı 0°
- **Kamera:** x -2.05, y 2.50, z -2.05; bakış 15° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.8 m (kuş uçuşu 4.7 m)


---

## Seviye 76 — Delilleri karart! Gece yarısı çizgi film açık, mısır dökülmüş, çocuk uyanık: anne 22 saniyede salonda!

*EN:* Cover the evidence! A cartoon is on at midnight, popcorn is spilled, the kid is awake: Mom is in the living room in 22 seconds!

- **Dünya / World:** 2 · **Kimlik:** `D2_76_GeceMisir` · **Tür:** Sirali
- **Oda / Room:** Salon · şekil A (dikdörtgen temel oda) · `Salon` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** 22 sn (süre bitene kadar kaza olmazsa başarı) · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~6 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** TV kapandı, mısırlar süpürüldü, minder battaniyeli: çocuk kıvrılıp uyudu, anne melek gibi bir çocuk buldu! / *The TV is off, the popcorn is swept up, and a cushion with a blanket: the kid curled up and fell asleep, and Mom found an angel of a child!*

![Seviye 76 kuşbakışı ve oyun kamerası](gorsel/Sv076.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `-` hedefine gider; varınca bekler | 1a: `kumanda` (dokun/al) «Kumandaya dokun: gece yarısı çizgi filmini kapat.»<br>1b: `supurge` (dokun/al) «Robot süpürgeye dokun, yerdeki mısırları süpür.»<br>1c: `ortu` (dokun/al) «Battaniyeyi kanepenin önündeki minderin üstüne ser: uyku köşesi hazır olsun.» | dokun `kosul`→`tamam` ⇒ BAŞARI | dokun `supurge`→`kaptanKedi` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `anneGordu` | Anne salonda: TV açık, mısırlar yerde, çocuk uyanık… yakalandık! | Mom is in the living room: TV on, popcorn on the floor, kid awake… we're caught! |  |
| `carpti` | Bam! Süpürge çocuğa çarptı: mısırlar havaya saçıldı! | Bam! The vacuum bumped the kid: popcorn flew everywhere! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1a | `kumanda` | SurukleEsya | oyuncu adımı | -1.40 | 0.85 | 0.02 | görünür (%100) | evet | 73 |
| 1b,G | `supurge` | RobotSupurge | gizli çözüm | 1.30 | -0.55 | 0.06 | görünür (%100) | hayır | 154 |
| 1c | `ortu` | Ortu | oyuncu adımı | 1.20 | 0.90 | 0.01 | görünür (%100) | hayır | 68 |
| A | `kosul` | KosulBirlestir | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | 0.00 | 0.00 | 0.00 | görünür (%100) | hayır | 0 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -1.60 | -0.50 | 0.16 | görünür (%100) | evet | 256 |
|  | `tvCekmece` | Acilir | dikkat dağıtıcı / serbest | 1.90 | 2.15 | 0.28 | ölçülmedi | - | - |
|  | `tvCekmeceSol` | Acilir | dikkat dağıtıcı / serbest | 1.30 | 2.15 | 0.28 | ölçülmedi | - | - |
|  | `yastik` | SurukleEsya | dikkat dağıtıcı / serbest | -0.55 | 1.15 | 0.14 | görünür (%100) | evet | 154 |

- **Çocuk başlangıcı:** x -1.25, z 0.55; bakış arka-sol (330°); ilk hedefe açı -1°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 18° yatay / 35° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Kişiler / hayvanlar:** hayvan:Kedi (x -1.6, z -0.5)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 0 m (kuş uçuşu 0 m)


---

## Seviye 77 — Gece kilerde çamaşır makinesini çalıştırıp spor ayakkabıları yıkayacak!

*EN:* At night the kid will start the washing machine in the pantry to wash the sneakers!

- **Dünya / World:** 2 · **Kimlik:** `D2_77_GeceCamasir` · **Tür:** Zincirleme
- **Oda / Room:** Banyo · şekil A (dikdörtgen temel oda) · `Banyo` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~11 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Makine kilitli, kurutucu fişten çekili: ev sessiz, çocuk uykuya! / *Machine locked, dryer unplugged: the house is quiet and the kid is off to sleep!*

![Seviye 77 kuşbakışı ve oyun kamerası](gorsel/Sv077.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `makineKapagi` (dokun/al) «Makinenin açık kapağına dokunup kapat.»<br>1b: `camasirMakinesi` (dokun/al) «Makinenin çocuk kilidi kadranını kilit ayarına çevir.» | dokun `makineKilit`→`kilitlendi` ⇒ durum `fis` | koy `terlik`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `camasirMakinesi` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Makine kilitli! Ama yan banyodaki kurutucuyu çalıştıracak!» | 2a: `priz` (dokun/al) «KAM 2 ile banyoya geç, kurutucunun fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `uyu` | dokun `salter`→`kapali` ⇒ BAŞARI [BEDEL]<br>koy `terlik`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `terlik` hedefine gider; varınca başarı — plan: «Ev sessiz… Terliklerini bulup yatmaya gidiyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `gumgum` | Makine çalıştı: spor ayakkabılar GÜM GÜM! Bütün ev uyandı! | The machine started: sneakers going THUD THUD! The whole house woke up! |  |
| `kurutucu` | Kurutucu gürledi: çocuk sıcak havada saçları dimdik! | The dryer roared: the kid's hair is standing straight up in the hot air! |  |
| `karanlik` | Gece lambasının fişini çektin: karanlıkta korkup ağladı! | You pulled the night light's plug: scared in the dark, the kid burst into tears! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1b,2 | `camasirMakinesi` | Etkilesimli | çocuğun hedefi | 0.60 | 0.96 | 0.41 | görünür (%100) | evet | 396 |
| 1a | `makineKapagi` | DokunEsya | oyuncu adımı | 0.37 | 0.68 | 0.38 | görünür (%100) | evet | 171 |
| 2a | `priz` | Etkilesimli | oyuncu adımı | 6.20 | 1.41 | 0.05 | görünür (%100) (KAM 2) | evet (KAM 2) | 106 |
| 3,G | `terlik` | SurukleEsya | gizli çözüm | 0.20 | -0.60 | 0.03 | görünür (%100) | evet | 135 |
| B | `salter` | DokunEsya | bedelli çözüm | 5.70 | 1.53 | 1.23 | dolap/çekmece içinde | hayır (KAM 2) | 64 |
|  | `sigortaKutusu` | Acilir | dikkat dağıtıcı / serbest | 5.70 | 1.53 | 1.30 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -0.60, z -1.00; bakış arka-sağ (29°); ilk hedefe açı 2°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 49° yatay / 51° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (BANYO · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 2.2 m (kuş uçuşu 2.2 m)


---

## Seviye 78 — Gece! Diş macunuyla buharlı aynaya macun canavarı çizecek; baba yan odada uyuyor!

*EN:* Night! He'll draw a toothpaste monster on the steamy mirror; Dad is sleeping in the next room!

- **Dünya / World:** 2 · **Kimlik:** `D2_78_GeceBuhar` · **Tür:** Sirali
- **Oda / Room:** Banyo · şekil B (spa platformlu (Yapi_SpaKuvetPlatform duvara yaslı)) · `Banyo_B` · sınır x[-1.50, 1.50] z[-1.50, 1.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 22 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~12 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Ayna silindi, fırça elinde: çocuk sessizce dişlerini fırçalayıp yatmaya gitti! / *The mirror is wiped, toothbrush in hand: the kid quietly brushed their teeth and went to bed!*

![Seviye 78 kuşbakışı ve oyun kamerası](gorsel/Sv078.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `macun` hedefine gider; varınca kaza (ağır çekim sayacı) (22 sn) | 1a: `buharliAyna` (dokun/al) «Buharlı aynayı sessizce sil: çizecek yer kalmasın.» | dokun `buharliAyna`→`buharSilindi` ⇒ durum `sabun`<br>dokun `buharliAyna`→`buharTamSilindi` ⇒ durum `sabun` | koy `sise`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `macun` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Ayna temiz ama diş macununa uzanıyor!» | 2a: `firca` → `cocuk` «Yıldızlı diş fırçasını çocuğa ver: dişlerini kendi fırçalasın.» | koy `firca`→`cocuk` ⇒ BAŞARI | koy `sise`→`cocuk` ⇒ BAŞARI [GİZLİ] |

*Yanlış hamleyle kaza veren geçiş sayısı:* 2

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `canavar` | Diş macununu sıktı: aynada macun canavarı, lavabo naneli! | Squeezed the toothpaste: a toothpaste monster on the mirror, minty sink! |  |
| `babaUyandi` | Bardak tangır tungur: baba uyandı, "Kim var orada?" | The cup clattered: Dad woke up, "Who's in there?" |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2 | `macun` | SurukleEsya | çocuğun hedefi | -0.29 | 1.25 | 0.84 | görünür (%78) | evet | 102 |
| 1a | `buharliAyna` | Etkilesimli | oyuncu adımı | -0.50 | 1.47 | 1.32 | görünür (%100) | evet | 317 |
| 2a | `firca` | SurukleEsya | oyuncu adımı | -0.61 | 1.15 | 0.08 | saklı (lavaboKapakSol/Kapak_Sol içinde/altında; açılınca/kaldırılınca görünür) | evet | 83 |
| G | `sise` | SurukleEsya | gizli çözüm | -0.50 | 1.22 | 0.15 | dolap/çekmece içinde | evet | 75 |
|  | `bardak` | SurukleEsya | dikkat dağıtıcı / serbest | 0.40 | 0.90 | 0.09 | görünür (%100) | evet | 70 |
|  | `havlu` | SurukleEsya | dikkat dağıtıcı / serbest | 0.90 | -0.41 | 0.04 | görünür (%100) | hayır | 177 |
|  | `lavaboDolabi` | Acilir | dikkat dağıtıcı / serbest | -0.50 | 1.22 | 0.48 | ölçülmedi | - | - |
|  | `lavaboKapakSol` | Acilir | dikkat dağıtıcı / serbest | -0.67 | 0.99 | 0.40 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -0.30, z -0.60; bakış arka (+z) (0°); ilk hedefe açı 0°
- **Kamera:** x -1.30, y 2.40, z -1.30; bakış 32° yatay / 39° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (EBEVEYN ODASI · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 1.1 m (kuş uçuşu 1.1 m)


---

## Seviye 79 — Elektrik kesik! Karanlık çatıda parti ışığının fişine tırmanıyor!

*EN:* Power cut! In the dark attic the kid is climbing to the party light's plug!

- **Dünya / World:** 2 · **Kimlik:** `D2_79_KaranlikCati` · **Tür:** Zincirleme
- **Oda / Room:** CatiGaraj · şekil A (dikdörtgen temel oda) · `CatiGaraj` · sınır x[-2.50, 2.50] z[-2.25, 2.25] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 29 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~13 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Fener yandı, priz açıldı, fiş çekildi: parti iptal, çocuk yıldız küresine daldı! / *Flashlight on, outlet opened, plug pulled: party cancelled, the kid is lost in the snow globe!*

![Seviye 79 kuşbakışı ve oyun kamerası](gorsel/Sv079.jpg)

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `priz` hedefine gider; varınca kaza (ağır çekim sayacı) (20 sn) | 1a: `fener` (dokun/al) «Fenere dokun: karanlık çatı aydınlansın.» | dokun `fener`→`calisti` ⇒ durum `vida` | koy `karKuresi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 2 | `priz` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) — plan: «Işık var! Ama priz kutusu vidalı, çocuk çoktan yolda!» | 2a: `tornavida` (dokun/al) «Tornavidaya dokun: priz kutusunun vidasını sök.» | dokun `prizKapak`→`vidaAcildi` ⇒ durum `fis` | koy `karKuresi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 3 | `priz` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Kapak açıldı: parti ışığının fişini çek!» | 3a: `priz` (dokun/al) «Parti ışığına giden kabloyu takip edip fişini çek.» | dokun `priz`→`kabloCekildi` ⇒ durum `son` | koy `karKuresi`→`cocuk` ⇒ BAŞARI [GİZLİ] |
| 4 | `karKuresi` hedefine gider; varınca başarı — plan: «Parti bitti! Kar küresine bakıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 1

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `disko` | Disko ışığı yandı: bütün ev uyandı, çatı katı dans pisti! | The disco light came on: the whole house woke up, the attic is a dance floor! |  |
| `karanlik` | Gece lambasını çektin: çatı zifiri karanlık, çocuk kablolara dolandı! | You pulled the night light: the attic is pitch dark and the kid got tangled in cables! |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,2,3,3a | `priz` | Etkilesimli | çocuğun hedefi | -0.20 | 1.96 | 0.05 | görünür (%100) | evet | 80 |
| 1a | `fener` | SurukleEsya | oyuncu adımı | -1.21 | 0.59 | 0.04 | görünür (%100) | evet | 103 |
| 2a | `tornavida` | SurukleEsya | oyuncu adımı | 1.20 | -0.30 | 0.16 | görünür (%100) | hayır | 102 |
| 4,G | `karKuresi` | SurukleEsya | gizli çözüm | 0.30 | -0.80 | 0.09 | görünür (%100) | hayır | 70 |
|  | `kilim` | SurukleEsya | dikkat dağıtıcı / serbest | -0.20 | 0.30 | 0.01 | görünür (%100) | evet | 367 |
|  | `tezgahCekmece` | Acilir | dikkat dağıtıcı / serbest | 0.32 | 1.78 | 0.76 | ölçülmedi | - | - |

- **Çocuk başlangıcı:** x -1.15, z -1.50; bakış arka (+z) (15°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.55, z -2.05; bakış 40° yatay / 44° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.5 m (kuş uçuşu 4.5 m)


---

## Seviye 80 — DÜNYA 2 FİNALİ! Gece yarısı büyük kaçış: valiz, balkon kapısı ve yatak!

*EN:* WORLD 2 FINALE! The great midnight escape: suitcase, balcony door and bed!

- **Dünya / World:** 2 · **Kimlik:** `D2_80_BuyukFinal` · **Tür:** Zincirleme
- **Oda / Room:** EbeveynOdasi · şekil A (dikdörtgen temel oda) · `EbeveynOdasi` · sınır x[-2.50, 2.50] z[-2.50, 2.50] m
- **Zaman:** GECE (kızılötesi gece görüşü) · **Anne sayacı:** yok · **Hız hedefi (sıralama puanı):** 50 sn
- **Yeni mekanik:** hayır
- **Otomatik çözüm testi:** GEÇTİ · ~19 sn (yükleme ve plan anı dahil; bot ipucu adımlarını sırayla yapar)
- **Bitiş yazısı:** Valiz kapalı, balkon kilitli, minder yumuşacık: çocuk lavanta kokusunda uyudu! / *Suitcase zipped, balcony locked, cushion soft: the kid fell asleep to the smell of lavender!*

![Seviye 80 kuşbakışı ve oyun kamerası](gorsel/Sv080.jpg)

*Not: bölüm açılışta kamera kaydı (geri sarma) oynatır; görsel, kayıt kapatılıp canlı ana dönülerek çekildi.*

### Adımlar (ana yol) / Steps

| # | Çocuk ne yapıyor (durum) | Oyuncu adımları | Doğru sonuç → | Alternatif / gizli / bedel / erken |
|---|---|---|---|---|
| 1 | `valiz` hedefine gider; varınca kaza (ağır çekim sayacı) (18 sn) | 1a: `valiz` (dokun/al) «Valizi sessizce fermuarla kapat.» | dokun `valiz`→`fermuarKapali` ⇒ durum `balkon` | - |
| 2 | `valiz` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Valiz kapandı! Şimdi balkona kaçacak: anahtar nerede?» | 2a: `cizme` (dokun/al) «Kayıtta kedi balkon anahtarını sarı çizmeye düşürdü: çizmeye dokun.»<br>2b: `buharliAyna` (dokun/al) «KAM 2 ile balkona geç, buğulu cam kapıyı sil.»<br>2c: `anahtar` → `kapiKilidi` «Anahtarı balkon kapısının kilidine tak.» | dokun `kapiKilidi`→`kapali` ⇒ durum `yatak` | - |
| 3 | `minder` hedefine gider; varınca kaza (ağır çekim sayacı) (16 sn) — plan: «Balkon kilitli! Son plan: yatağa zıplayacak!» | 3a: `pompa` (dokun/al) «Pompayla şişme minderi şişir.» | dokun `minder`→`sisirildi` ⇒ durum `lavanta` | koy `pil`→`saatPil` ⇒ BAŞARI [GİZLİ] |
| 4 | `minder` hedefine gider; varınca kaza (ağır çekim sayacı) (14 sn) — plan: «Minder yumuşacık! Ama çocuk hâlâ zıplamak istiyor.» | 4a: `lavanta` → `vantilatorOnu` «Lavanta kesesini vantilatörün önüne koy.» | dokun `koku`→`kokuCekti` ⇒ durum `son` | koy `pil`→`saatPil` ⇒ BAŞARI [GİZLİ] |
| 5 | `minder` hedefine gider; varınca başarı — plan: «Lavanta kokusu… Minderde uykuya dalıyor.» | - | - | - |

*Yanlış hamleyle kaza veren geçiş sayısı:* 5

### Kazalar / Accidents

| kimlik | ne olur (tr) | en | kırılan |
|---|---|---|---|
| `pelerin` | Valizden pelerin çıkardı: süper kahraman babanın üstüne atladı! | Pulled a cape out of the suitcase: the superhero jumped on Dad! |  |
| `balkonKacis` | Balkon kapısını açtı: gece yarısı balkonda pijama partisi! | Opened the balcony door: a midnight pajama party on the balcony! |  |
| `yatakZipla` | Yatakta zıpladı: baba havaya uçtu! | Bounced on the bed: Dad went flying! |  |
| `patladi` | GÜM! Minder patladı, baba uyandı! | BANG! The cushion burst and Dad woke up! |  |
| `babaUyandi` | Tangır! Baba sıçradı: "Bu saatte ne oluyor?" | Clatter! Dad jumped up: "What's going on at this hour?" |  |

### Etkileşimli eşyalar / Interactive items

No = görseldeki etiket (1,2… çocuğun durum hedefi; 1a,1b… oyuncu adımı; →1a adımın yeri; h1 hayvanın yönlendirileceği yer; G gizli; B bedel; A alternatif/ilerleme; boş = dikkat dağıtıcı). Görünürlük: oyun kamerasından (ve varsa 2. kameradan) 9 ışınla, görsel ağlara göre; «(KAM 2)» = ölçüm ve ilk kare ikinci kameraya göre. «ölçülmedi» / «-» = bu eşya için ölçüm yapılmadı (ör. dolap kapakları); «saklı» = kap/örtü/dolap içinde, bilerek saklı.

| No | kimlik | tür | rol | x | z | y (yükseklik) | kameradan | ilk karede | ekran boyu (px, 1080×1920) |
|---|---|---|---|---|---|---|---|---|---|
| 1,1a,2 | `valiz` | Etkilesimli | çocuğun hedefi | 1.51 | 0.91 | 0.21 | görünür (%100) | evet | 167 |
| 2a | `cizme` | DokunEsya | oyuncu adımı | 1.61 | -1.37 | 0.14 | görünür (%100) | hayır | 98 |
| 2b | `buharliAyna` | Etkilesimli | oyuncu adımı | 6.60 | 1.47 | 1.27 | görünür (%100) (KAM 2) | evet (KAM 2) | 275 |
| 2c | `anahtar` | SurukleEsya | oyuncu adımı | 1.60 | -1.41 | 0.00 | başlangıçta saklı/inaktif (etkileşimle ortaya çıkar) | - | - |
| 3,4,5 | `minder` | SurukleEsya | çocuğun hedefi | -0.19 | -0.40 | 0.03 | görünür (%100) | evet | 262 |
| 3a | `pompa` | SurukleEsya | oyuncu adımı | 0.70 | -1.22 | 0.17 | görünür (%100) | hayır | 130 |
| 4a | `lavanta` | SurukleEsya | oyuncu adımı | 0.24 | 2.20 | 0.54 | görünür (%100) | evet | 50 |
| A | `saatPil` | Yuva | alternatif / ilerleme eşyası (ana yol ipucunda yok, kaza dışı geçişte geçer) | -0.05 | 2.22 | 0.58 | görünür (%100) | evet | 55 |
| G | `pil` | SurukleEsya | gizli çözüm | -0.50 | 0.47 | -0.01 | örtülü | evet | 38 |
| →2c | `kapiKilidi` | Yuva | adımın yeri | 5.80 | 1.55 | 0.86 | görünür (%100) (KAM 2) | evet (KAM 2) | 86 |
| →4a | `vantilatorOnu` | Yuva | adımın yeri | 1.10 | 0.07 | 0.03 | görünür (%100) | evet | 67 |
|  | `ayakkabiKutusu` | DokunEsya | dikkat dağıtıcı / serbest | -1.60 | -0.60 | 0.10 | görünür (%100) | evet | 232 |
|  | `kedi` | Hayvan | dikkat dağıtıcı / serbest | -0.80 | -0.99 | 0.17 | görünür (%100) | evet | 252 |
|  | `komodinCekmece1` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.34 | ölçülmedi | - | - |
|  | `komodinCekmece2` | Acilir | dikkat dağıtıcı / serbest | 0.10 | 2.15 | 0.19 | ölçülmedi | - | - |
|  | `saksi1` | SurukleEsya | dikkat dağıtıcı / serbest | 7.10 | -0.60 | 0.16 | görünür (%100) (KAM 2) | hayır (KAM 2) | 144 |
|  | `vantilator` | KokuBulutu | dikkat dağıtıcı / serbest | 1.00 | -0.21 | 0.20 | görünür (%100) | hayır | 112 |

- **Çocuk başlangıcı:** x -1.93, z -1.02; bakış arka-sağ (61°); ilk hedefe açı 0°
- **Kamera:** x -2.30, y 2.50, z -2.30; bakış 37° yatay / 41° aşağı; görüş 33°×66° (dikey telefon); oyuncu ±55° çevirebilir, 2× yakınlaştırabilir; **ikinci kamera (KAM 2) var**
- **KAM 2 (BALKON · KAM 2):** x 4.70, y 2.40, z -1.30; ilk bakış 37° yatay / 40° aşağı (odağa); görüş 33°×66°; görselde 3. sütun
- **Kişiler / hayvanlar:** hayvan:Kedi (x -0.8, z -1.0)
- **Çocuğun rotası (ana yol hedefleri arası, yürünür zeminde):** 4.3 m (kuş uçuşu 4.1 m)

